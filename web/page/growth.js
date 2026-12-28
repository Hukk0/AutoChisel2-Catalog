// One private WASM memory per worker. Keep the plan and reuse the two band buffers.
const base = 131072;
let wasm, count, width, cells;
self.onmessage = async ({data: {plan, lo, hi}}) => {
  try {
    if (plan) {
      const {instance} = await WebAssembly.instantiateStreaming(fetch('./growth.wasm'));
      wasm = instance.exports;
      width = plan[0];
      count = (plan.length - 2) / 10;
      cells = base + count * 80;
    }
    const rows = width * (hi - lo), out = cells + rows * width;
    const needed = out + rows * (width + 8);
    const {memory} = wasm;
    if (needed > memory.buffer.byteLength)
      memory.grow(Math.ceil((needed - memory.buffer.byteLength) / 65536));
    if (plan) new Float64Array(memory.buffer, base, count * 10).set(plan.subarray(2));
    const size = wasm.draw(base, count, width, lo, hi, cells, out);
    const band = memory.buffer.slice(out, out + size);
    self.postMessage({band}, [band]);
  } catch (e) {
    self.postMessage({error: String(e)});
  }
};
