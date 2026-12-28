// Keep original cell runs and colour planes in a separate wasm64 memory.
// The C# generator still runs in wasm32. No model or file is expanded into a JS array.
const ROWS = 2 ** 21, OUT = 2 ** 18, PACKED = OUT + 1048576;
let compiled;
async function storageModule() {
  try {
    new CompressionStream('deflate-raw');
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
  let pending = [], bytes = 0, total = 0, percent = 0;
  // Keep the compression queue bounded even when a large model mixes
  // fast solid groups and slow detailed groups. Only start workers on demand.
  const workers = [];
  const width = typeof Worker === 'function' ? Math.min(6, Math.max(1, (navigator.hardwareConcurrency || 2) - 1)) : 1;
  let serial = width === 1;
  async function compress(input, slot) {
    if (!serial) {
      try {
        const worker = workers[slot] ??= new Worker('./deflate.js');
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
    const stream = new CompressionStream('deflate-raw');
    const writer = stream.writable.getWriter();
    const result = new Response(stream.readable).arrayBuffer();
    await writer.write(input);
    await writer.close();
    return result;
  }

  w.reset();
  try {
    while (total < info.cells) {
      const batch = [];
      let slot = 0;
      for (let i = 0; i < width && total < info.cells; i++) {
        const n = w.encode(BigInt(ROWS), count, BigInt(cells), BigInt(OUT));
        if (!n || total + n > info.cells) throw Error('Invalid cell count');
        const raw = w.length(), hash = w.checksum(BigInt(OUT), raw);
        const length = raw === n * 14 ? w.packRuns(BigInt(OUT), raw, BigInt(PACKED)) : 0;
        batch.push(length ? buffer.slice(PACKED, PACKED + length)
          : compress(buffer.slice(OUT, OUT + raw), slot++));
        table.push({ n, first: total, raw, hash });
        total += n;
      }
      const results = slot ? await Promise.all(batch) : batch;
      for (let i = 0; i < results.length; i++) {
        const packed = results[i];
        table[table.length - results.length + i].size = packed.byteLength;
        pending.push(packed); bytes += packed.byteLength;
      }
      const next = Math.floor(100 * total / info.cells);
      if (next > percent) { percent = next; progress?.(percent); }
      if (bytes >= 8388608 || total === info.cells) {
        chunks.push(new Blob(pending)); pending = []; bytes = 0;
      }
    }
  } finally { for (const worker of workers) worker.terminate(); }
  const head = new Uint8Array(1081 + table.length * 32), h = new DataView(head.buffer);
  head.set([67,72,83,76,1,0,1,meta[0]]);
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
