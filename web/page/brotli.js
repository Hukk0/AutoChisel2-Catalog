// One encoder per worker. Link the same Brotli implementation as .NET.
let encoder;
export async function compressGroup(input) {
  const w = await (encoder ??= load());
  if (input.byteLength > 1048576 + 8192) throw Error('Oversized CHSL group');
  new Uint8Array(w.memory.buffer, w.input, input.byteLength).set(new Uint8Array(input));
  const size = w.pack(input.byteLength);
  if (!size) throw Error('Brotli compression failed');
  return w.memory.buffer.slice(+w.output, +w.output + size);
}

async function load() {
  const response = await fetch('./brotli.wasm');
  if (!response.ok) throw Error('Brotli HTTP ' + response.status);
  const {instance} = await WebAssembly.instantiate(await response.arrayBuffer(), {
    env: {
      emscripten_memcpy_js(dst, src, n) {
        new Uint8Array(instance.exports.memory.buffer).copyWithin(dst, src, src+n);
        return dst;
      },
      emscripten_resize_heap() { return 0; }
    }
  });
  return instance.exports;
}
