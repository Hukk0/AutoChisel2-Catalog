import { compressGroup } from './brotli.js';
// Keep original cell runs and colour planes in a separate wasm64 memory.
// The C# generator still runs in wasm32. No model or file is expanded into a JS array.
const ROWS = 2 ** 21, OUT = 2 ** 18;
let compiled;
async function storageModule() {
  try {
    return await WebAssembly.compile(await (await fetch('./storage.wasm')).arrayBuffer());
  } catch { return null; } // older browser
}

export async function storeModel(api, info, rows, part) {
  const module = await (compiled ??= storageModule());
  if (!module || !api.FileMetadata) return null;
  const meta = Uint8Array.from(api.FileMetadata());
  if (!meta.length) return null;
  const cells = ROWS + rows.byteLength, bytes = cells + 4096 * info.detailed;
  let w;
  try {
    w = new WebAssembly.Instance(module).exports;
    w.memory.grow(BigInt(Math.ceil(bytes / 65536) - w.memory.buffer.byteLength / 65536));
  } catch { return null; }
  const buffer = w.memory.buffer;
  new Int32Array(buffer, ROWS, rows.length).set(rows);
  for (let i = 0; i < info.detailed; i += part) {
    const n = Math.min(part, info.detailed - i);
    new Uint8Array(buffer, cells + i * 4096, n * 4096).set(api.Cells(i, n));
  }
  api.ReleaseShape();
  info.memory64 = bytes;
  const count = rows.length / 5;
  return {
    rows: new Int32Array(buffer, ROWS, count * 5),
    read: i => new Uint8Array(buffer, cells + i * 4096, Math.min(part, info.detailed - i) * 4096),
    save: progress => save(w, count, cells, meta, info, progress)
  };
}

async function save(w, count, cells, meta, info, progress) {
  const table = [], chunks = [], buffer = w.memory.buffer;
  let total = 0, completed = 0, percent = 0;
  // Keep the compression queue bounded even when a large model mixes
  // solid groups and detailed groups. Only start workers on demand.
  const workers = [];
  const cores = globalThis.navigator?.hardwareConcurrency || 2;
  const limit = globalThis.navigator?.deviceMemory <= 4 ? 6 : 20;
  const width = typeof Worker === 'function' ? Math.min(limit, Math.max(1, cores - 1)) : 1;
  let stopped = false;
  let serial = width === 1;
  async function compress(input, slot) {
    if (!serial) {
      try {
        const worker = workers[slot] ??= new Worker('./compress.js', {type:'module'});
        let timer;
        return await new Promise((resolve, reject) => {
          // If a nested worker stalls, retry this group locally from its retained input.
          timer = setTimeout(() => reject(Error('Compression worker stalled')), 4000);
          worker.onmessage = ({data}) => data.error ? reject(Error(data.error)) : resolve(data);
          worker.onerror = worker.onmessageerror = reject;
          // Keep a copy for the local fallback if nested workers are blocked.
          worker.postMessage(input);
        }).finally(() => clearTimeout(timer));
      } catch { workers[slot]?.terminate(); serial = true; }
    }
    return compressGroup(input);
  }

  // Assign the next group to each free worker without waiting for slower
  // groups. Bound out-of-order results and flush them in CHSL table order.
  w.reset();
  try {
    while (total < info.cells) {
      const pending = [];
      let reserved = 0;
      async function pump(slot) {
        while (total < info.cells && reserved < 32 * 1024 * 1024) {
          const n = w.encode(BigInt(ROWS), count, BigInt(cells), BigInt(OUT));
          if (!n || total + n > info.cells) throw Error('Invalid cell count');
          const raw = w.length(), hash = w.checksum(BigInt(OUT), raw);
          const index = pending.length;
          pending.push(null);
          const entry = { n, first: total, raw, hash };
          table.push(entry);
          total += n;
          reserved += raw;
          const packed = await compress(buffer.slice(OUT, OUT + raw), slot);
          if (stopped) return;
          pending[index] = packed;
          entry.size = packed.byteLength;
          completed += n;
          const next = Math.floor(100 * completed / info.cells);
          if (next > percent) { percent = next; progress?.(percent); }
        }
      }
      await Promise.all(Array.from({ length: width }, (_, slot) => pump(slot)));
      chunks.push(new Blob(pending));
    }
  } finally {
    stopped = true;
    for (const worker of workers) worker?.terminate();
  }
  const head = new Uint8Array(1081 + table.length * 32), h = new DataView(head.buffer);
  head.set([67,72,83,76,1,0,2,meta[0]]);
  h.setBigInt64(8, BigInt(info.voxels), true);
  h.setInt32(16, total, true); h.setInt32(20, table.length, true);
  info.box.forEach((v,i) => h.setInt32(24 + 4*i, v, true));
  head.set(meta.subarray(1,1025),48);
  h.setInt32(1072,5,true); head.set(new TextEncoder().encode('shape'),1076);
  let pos = head.length;
  table.forEach(({n,first,raw,hash,size}, i) => {
    const p = 1081 + 32*i;
    h.setBigInt64(p,BigInt(pos),true);
    [size,raw,first,n].forEach((v,j) => h.setInt32(p+8+4*j,v,true));
    h.setBigUint64(p+24,hash,true); pos += size;
  });
  const body = meta.subarray(1025), tail = new DataView(new ArrayBuffer(16));
  if (body.length > ROWS-OUT) throw Error('Materials too large');
  new Uint8Array(buffer,OUT,body.length).set(body);
  const hash = BigInt.asUintN(64,w.checksum(BigInt(OUT),body.length) ^ (BigInt(pos)*0x9E3779B97F4A7C15n));
  tail.setBigInt64(0,BigInt(pos),true);
  tail.setUint32(8,Number((hash ^ (hash>>32n)) & 0xffffffffn),true);
  tail.setUint32(12,0x58534843,true);
  return new Blob([head,...chunks,body,tail],{type:'application/octet-stream'});
}

// Browser .NET can write legacy Deflate groups but cannot encode Brotli.
// Keep its alignment, table, palette and materials, replacing only group payloads.
export async function repackModel(file, progress) {
  const h = new DataView(file.buffer, file.byteOffset, file.byteLength);
  if (file[6] === 2) return file;
  if (file[6] !== 1) throw Error('Unknown CHSL compression');
  const groups = h.getUint32(20, true), table = 1076 + h.getUint32(1072, true);
  const tail = file.length - 16, oldEnd = h.getBigUint64(tail, true);
  let pos = table + 32 * groups, percent = 0;
  const parts = [file.subarray(0, pos)];
  file[6] = 2;
  for (let i = 0; i < groups; i++) {
    const p = table + 32*i, offset = Number(h.getBigUint64(p, true));
    const source = new Blob([file.subarray(offset, offset + h.getUint32(p+8, true))]);
    const raw = await new Response(source.stream().pipeThrough(new DecompressionStream('deflate-raw'))).arrayBuffer();
    if (raw.byteLength !== h.getUint32(p+12, true)) throw Error('Invalid CHSL group');
    const packed = await compressGroup(raw);
    h.setBigUint64(p, BigInt(pos), true);
    h.setUint32(p+8, packed.byteLength, true);
    parts.push(packed);
    pos += packed.byteLength;
    const next = Math.floor((i+1)*100/groups);
    if (next > percent) { percent = next; progress?.(percent); }
  }
  // TailChecksum XORs the unchanged material hash with a folded offset.
  const delta = BigInt.asUintN(64, (oldEnd * 0x9E3779B97F4A7C15n) ^ (BigInt(pos) * 0x9E3779B97F4A7C15n));
  h.setBigUint64(tail, BigInt(pos), true);
  h.setUint32(tail+8, h.getUint32(tail+8, true) ^ Number((delta ^ (delta>>32n)) & 0xffffffffn), true);
  parts.push(file.subarray(Number(oldEnd)));
  return new Blob(parts, {type:'application/octet-stream'});
}
