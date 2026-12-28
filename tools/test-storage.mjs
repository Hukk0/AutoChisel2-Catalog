import fs from 'node:fs';
import assert from 'node:assert/strict';
import { storeModel } from '../web/page/storage.js';
import { readChisel } from './chisel.mjs';

const wasm = fs.readFileSync(new URL('../web/page/storage.wasm', import.meta.url));
globalThis.fetch = async () => new Response(wasm);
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
  assert.equal(file[7],1);
  const cells=[];
  const result=readChisel(file,{cells:4,rawBytes:65536,side:48},(x,y,z,full,c,indices,colours)=>{
    cells.push([x,y,z]);
    if (x===1) { assert.deepEqual([...indices],[0,4095]); assert.deepEqual([...colours],[1,2]); }
    if (x===2) { assert.equal(indices.length,4096); assert(colours.every(c=>c===3)); }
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
assert.equal(w.length(),526);
assert.equal(new Uint8Array(w.memory.buffer,262144+525,1)[0],7);
console.log('Colour plane above 4 GiB OK');
import { inflateRawSync } from 'node:zlib';

// Exercise complete groups, changed coordinates, a 255 colour index, and
// an incomplete last group. The output must be standard raw DEFLATE.
for (const n of [293, 1024, 8191, 65536]) {
  const src = Buffer.from(w.memory.buffer, 262144, 14*n);
  for(let i=0;i<n;i++){
    src.writeInt32LE(-1,i*14);
    src.writeInt32LE(i>>10,i*14+4);
    src.writeInt32LE((i&1023)-512,i*14+8);
    src.writeUInt16LE(0xff00,i*14+12);
  }
  const size = w.packRuns(262144n,src.length,1310720n);
  if (n===293) { assert.equal(size,0); continue; } // header overhead outweighs the match savings
  assert(size>0);
  const packed = new Uint8Array(w.memory.buffer,1310720,size);
  assert.deepEqual(inflateRawSync(packed),src);
  for(let i=0;i<n;i++)src.writeInt32LE(i,i*14);
  assert.equal(w.packRuns(262144n,src.length,1310720n),0);
}
console.log('Solid group deflate OK');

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

// Short colour runs, changes at the 255/256 Z boundary and new XY rows.
{
  const n=65536, src=Buffer.from(w.memory.buffer,262144,n*14);
  for(let i=0;i<n;i++){
    src.writeInt32LE(-10,i*14);
    src.writeInt32LE(i>>10,i*14+4);
    src.writeInt32LE(i&1023,i*14+8);
    src.writeUInt16LE((1+Math.floor(i/18)%255)<<8,i*14+12);
  }
  const size=w.packRuns(262144n,src.length,1310720n);
  assert(size>0);
  assert.deepEqual(inflateRawSync(new Uint8Array(w.memory.buffer,1310720,size)),src);
  console.log('Colour runs OK');
}
