import { compressGroup } from './brotli.js';
self.onmessage = async ({ data }) => {
  try {
    const packed = await compressGroup(data);
    self.postMessage(packed, [packed]);
  } catch (error) { self.postMessage({ error: String(error) }); }
};
