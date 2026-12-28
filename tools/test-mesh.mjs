// Run the real worker handlers with synthetic X-sorted cell rows and compare
// the complete output, including ambient occlusion and a cut through slabs.
import assert from 'node:assert/strict';
let listener, result; const parts=new Map();
globalThis.addEventListener = (_, cb) => { listener = cb; };
globalThis.postMessage = msg => { if (msg.error) throw Error(msg.error); if(msg.n) parts.set(msg.n,msg.ok); else result = msg.ok; };
await import('../web/page/engine.js');
async function send(op, args = {}) {
  await listener({data:{do:op,...args}});
  return result;
}
const source = `
const api = {
  Setup(){},
  Run(){ return JSON.stringify(globalThis.previewInfo ?? { cells:1048576, detailed:0 }); },
  Where() {
    const rows=[];
    for(let x=-32;x<32;x++)
    for(let y=0;y<64;y++)
      rows.push(x,y,x===-8 || x===7 ? 1 : 0,256,1+((x+32)>>3));
    return Int32Array.from(rows);
  }
};
export const dotnet={create:async()=>({runMain(){},getAssemblyExports:()=>({Engine:api})})};`;
await send('setup',{from:'data:text/javascript,'+encodeURIComponent(source)});
await send('run');
let slabs=0;
class LocalWorker {
  postMessage(msg,transfer) {
    slabs++;
    const data=structuredClone(msg,{transfer});
    const n=slabs; queueMicrotask(async()=>{await listener({data:{...data,n}});this.onmessage({data:{ok:parts.get(n)}});parts.delete(n);});
  }
  terminate(){}
}
Object.defineProperty(globalThis,'navigator',{value:{hardwareConcurrency:6}});
for(const cut of [null,[-481,5,37,475,1001,4030]]) {
  globalThis.Worker=undefined;
  const expected=await send('mesh',{cut});
  slabs=0; globalThis.Worker=LocalWorker;
  const actual=await send('mesh',{cut});
  assert(slabs>=2);
  assert.equal(actual.count,expected.count);
  assert.deepEqual(actual.origin,expected.origin);
  assert.equal(actual.size,expected.size);
  assert(Buffer.from(actual.quads.buffer).equals(Buffer.from(expected.quads.buffer)));
  console.log(slabs,'slabs matched',actual.count,'quads');
}

// Exercise both word sizes. Omit bounds to force the original map path,
// then compare against direct indexing with identical inputs.
globalThis.Worker=undefined;
for (const cells of [9e6,65e6]) {
  globalThis.previewInfo = {cells,detailed:0};
  await send('run');
  const expected=await send('mesh',{cut:null});
  globalThis.previewInfo.box=[-512,0,0,511,1023,4111];
  await send('run');
  const actual=await send('mesh',{cut:null});
  assert.equal(actual.count,expected.count);
  assert.deepEqual(actual.origin,expected.origin);
  assert(Buffer.from(actual.quads.buffer).equals(Buffer.from(expected.quads.buffer)));
  console.log('Solid preview matched at scale',actual.size);
}
