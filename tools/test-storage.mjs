import fs from 'node:fs';
import assert from 'node:assert/strict';
import { brotliDecompressSync, deflateRawSync } from 'node:zlib';
import { storeModel, repackModel } from '../web/page/storage.js';
import { readChisel } from './chisel.mjs';

const wasm = fs.readFileSync(new URL('../web/page/storage.wasm', import.meta.url));
const brotli = fs.readFileSync(new URL('../web/page/brotli.wasm', import.meta.url));
globalThis.fetch = async url => new Response(url.endsWith('brotli.wasm') ? brotli : wasm);
const voxels = new Uint8Array(8192);
voxels[0] = 1; voxels[4095] = 2; voxels.fill(3, 4096, 8192);
const rows = Int32Array.of(0,0,0,2,1, 1,0,0,1,-1, 2,0,0,1,-2);
const info = { cells:4, detailed:2, voxels:12290, box:[0,0,0,47,15,31] };
const meta = new Uint8Array(1025);
meta[0]=1; meta.set([255,128,64,255],5);
const api = { FileMetadata:()=>meta, Cells:(i,n)=>voxels.slice(i*4096,(i+n)*4096), ReleaseShape(){ this.released=true; } };
const model = await storeModel(api,info,rows,1);
assert(api.released);
assert.deepEqual(model.rows,rows);
for(let pass=0; pass<2; pass++){
  const file=Buffer.from(await (await model.save()).arrayBuffer());
  assert.equal(file[6],2);
  assert.equal(file[7],1);
  const cells=[];
  const result=readChisel(file,{cells:4,rawBytes:65536,side:48},(x,y,z,full,c,indices,colours)=>{
    cells.push([x,y,z]);
    if (x===1) { assert.deepEqual([...indices],[0,4095]); assert.deepEqual([...colours],[1,2]); }
    if (x===2) { assert(full); assert.equal(c,3); }
  });
  assert.deepEqual(cells,[[0,0,0],[0,0,1],[1,0,0],[2,0,0]]);
  assert.equal(result.voxels,info.voxels);
  assert.deepEqual([...result.palette.subarray(4,8)],[255,128,64,255]);
}
console.log('Memory64 round trip OK');
// Check the encoder itself with a colour plane beyond the wasm32 address range.
// Only the written pages need physical RAM.
const w = new WebAssembly.Instance(new WebAssembly.Module(wasm)).exports;
const upper = 2 ** 32 + 2097152;
w.memory.grow(BigInt((upper+65536-w.memory.buffer.byteLength)/65536));
new Int32Array(w.memory.buffer,2097152,5).set([2,3,4,1,-1]);
new Uint8Array(w.memory.buffer,upper,4096).fill(7);
w.reset();
assert.equal(w.encode(2097152n,1,BigInt(upper),262144n),1);
assert.equal(w.length(),14);
assert.equal(new Uint8Array(w.memory.buffer,262144+13,1)[0],7);
console.log('Colour plane above 4 GiB OK');
// Match the game writer's group boundary even inside a long run.
const run = await storeModel(api,{ ...info, cells:8193, detailed:0, voxels:8193*4096,
  box:[0,0,0,15,15,8193*16-1] }, Int32Array.of(0,0,0,8193,1),1);
const groupFile=Buffer.from(await (await run.save()).arrayBuffer());
assert.equal(groupFile.readInt32LE(20),2);
assert.equal(groupFile.readInt32LE(1081+20),8192);
assert.equal(groupFile.readInt32LE(1081+32+20),1);
console.log('Brotli group boundaries OK');

// Recreate a two-group .NET export and verify both offsets and the extras checksum.
const header = Buffer.from(groupFile.subarray(0,1081+64)), pieces = [header];
header[6] = 1;
let end = header.length;
for (const p of [1081,1113]) {
  const start = Number(groupFile.readBigUInt64LE(p));
  const packed = deflateRawSync(brotliDecompressSync(groupFile.subarray(start,start+groupFile.readUInt32LE(p+8))));
  header.writeBigUInt64LE(BigInt(end),p);
  header.writeUInt32LE(packed.length,p+8);
  pieces.push(packed);
  end += packed.length;
}
const tail = Buffer.from(groupFile.subarray(-16));
tail.writeBigUInt64LE(BigInt(end));
const sum = BigInt.asUintN(64,w.checksum(0n,0) ^ (BigInt(end)*0x9E3779B97F4A7C15n));
tail.writeUInt32LE(Number((sum ^ (sum>>32n)) & 0xffffffffn),8);
const repacked = await repackModel(Buffer.concat([...pieces,tail]));
assert.deepEqual(Buffer.from(await repacked.arrayBuffer()),groupFile);
console.log('Mod writer repack OK');

// A browser may block nested workers, or a worker may silently stop replying.
// The local retry must keep the same data and terminate the abandoned worker.
let terminated=0;
globalThis.Worker = class {
  postMessage() {}
  terminate(){ terminated++; }
};
const originalSetTimeout=globalThis.setTimeout;
globalThis.setTimeout=(callback,ms,...args)=>originalSetTimeout(callback,ms===4000?5:ms,...args);
try {
  const file=Buffer.from(await (await model.save()).arrayBuffer());
  const result=readChisel(file,{cells:4,rawBytes:65536,side:48});
  assert.equal(result.voxels,info.voxels);
  if(navigator.hardwareConcurrency>2)assert(terminated>0);
} finally {
  globalThis.setTimeout=originalSetTimeout;
  delete globalThis.Worker;
}
console.log('Compression worker fallback OK');

// Complete group zero last. Faster workers must keep taking new groups
// while that group is outstanding, without changing a byte in the file.
if (navigator.hardwareConcurrency > 2) {
  const { compressGroup } = await import('../web/page/brotli.js');
  const cells = 8192 * 24 + 1;
  const large = await storeModel(api, { ...info, cells, detailed:0, voxels:cells*4096,
    box:[0,0,0,15,15,cells*16-1] }, Int32Array.of(0,0,0,cells,1),1);
  const reference = Buffer.from(await (await large.save()).arrayBuffer());
  let next = 0, release;
  const progress = [];
  globalThis.Worker = class {
    async postMessage(input) {
      const index = next++;
      const data = await compressGroup(input);
      if (index === 0) await new Promise(resolve => { release = resolve; });
      this.onmessage({data});
      if (index === 24) release();
    }
    terminate() {}
  };
  try {
    const result = await large.save(p => progress.push(p));
    assert.equal(next,25);
    assert.equal(progress.at(-1),100);
    assert(progress.every((p,i) => !i || p > progress[i-1]));
    assert.deepEqual(Buffer.from(await result.arrayBuffer()), reference);
    console.log('Out-of-order compression matches serial export');
  } finally { delete globalThis.Worker; }
}
