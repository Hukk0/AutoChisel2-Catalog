// One independent CHSL group at a time. The parent preserves group order.
self.onmessage = async ({ data }) => {
  try {
    const stream = new CompressionStream('deflate-raw');
    const writer = stream.writable.getWriter();
    const result = new Response(stream.readable).arrayBuffer();
    await writer.write(data);
    await writer.close();
    const packed = await result;
    self.postMessage(packed, [packed]);
  } catch (error) { self.postMessage({ error: String(error) }); }
};
