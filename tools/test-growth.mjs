// node tools/test-growth.mjs
// Exercise worker band clipping, midpoint rounding, draw order, and buffer reuse.
import assert from 'node:assert/strict';
import fs from 'node:fs';
const {instance} = await WebAssembly.instantiate(fs.readFileSync(new URL('../web/page/growth.wasm', import.meta.url)));
const {memory, draw} = instance.exports;
const side = 17, height = 19, base = 131072;
const strokes = [
  [-9, 0, 0, 9, 18, 0, 2, 2, 4, .85],
  [0, 14, -7, 1, 2, 8, 3, 3, .25, 1],
  [-2.5, 7.5, 2.5, -2.5, 7.5, 2.5, 4, 0, 0, 1],
  [8, -1, -8, 8, -1, -8, 5, 2, 2, 1]
];
memory.grow(1);
const cells = base + strokes.length * 80, out = cells + side * side * height;
new Float64Array(memory.buffer, base, strokes.length * 10).set(strokes.flat());

function render(step) {
  const rows = new Uint8Array(side * side * height);
  for (let lo = 0; lo < height; lo += step) {
    const hi = Math.min(height, lo + step);
    const size = draw(base, strokes.length, side, lo, hi, cells, out);
    const packed = new DataView(memory.buffer, out, size);
    for (let p = 0; p < size;) {
      const index = packed.getUint32(p, true), start = packed.getUint16(p+4, true), n = packed.getUint16(p+6, true);
      assert(index >= lo * side && index < hi * side && start + n <= side);
      rows.set(new Uint8Array(memory.buffer, out+p+8, n), index*side+start);
      p += 8+n;
    }
  }
  return rows;
}
const all = render(height);
assert.equal(all[(8*side+6)*side+10], 4);
assert.equal(all[16*side], 5);
for (const step of [1, 2, 7, 16]) assert.deepEqual(render(step), all);
console.log('Tree bands match across all splits');
