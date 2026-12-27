// Reads a .chisel model and checks all of it: header, group table, checksums, every cell, the materials.
// Format: https://github.com/Hukk0/AutoChisel2/blob/main/docs/chisel-format.md
import zlib from 'node:zlib';

const MASK = (1n << 64n) - 1n;
const MUL = 0x9E3779B97F4A7C15n;

function hash(data) {
  let h = 0xCBF29CE484222325n ^ BigInt(data.length);
  const view = new DataView(data.buffer, data.byteOffset, data.length);
  let i = 0;
  for (; i + 8 <= data.length; i += 8) {
    h = ((h ^ view.getBigUint64(i, true)) * MUL) & MASK;
    h = ((h << 29n) | (h >> 35n)) & MASK;
  }
  for (; i < data.length; i++) h = ((h ^ BigInt(data[i])) * 0x100000001B3n) & MASK;
  h ^= h >> 32n;
  return (h * 0xD6E8FEB86659FD93n) & MASK;
}

function decompress(packed, rawSize, compression) {
  const limit = { maxOutputLength: Math.max(1, rawSize) };
  switch (compression) {
    case 0: return packed;
    case 1: return zlib.inflateRawSync(packed, limit);
    case 2: return zlib.brotliDecompressSync(packed, limit);
    default: throw new Error('unknown compression');
  }
}

/** Materials section: how many colours have a block. Null when the tail is missing or damaged. */
function readMaterials(f, dataEnd) {
  if (f.length < dataEnd + 16 || f.readUInt32LE(f.length - 4) !== 0x58534843) return null;
  const start = Number(f.readBigInt64LE(f.length - 16));
  if (start !== dataEnd) return null;
  const body = f.subarray(start, f.length - 16);
  const h = hash(body) ^ ((BigInt(start) * MUL) & MASK);
  if (Number((h ^ (h >> 32n)) & 0xFFFFFFFFn) !== f.readUInt32LE(f.length - 8)) return null;
  let materials = 0;
  for (let p = 0; p < body.length;) {
    if (p + 8 > body.length) return null;
    const tag = body.readUInt32LE(p), len = body.readInt32LE(p + 4);
    if (len < 0 || p + 8 + len > body.length) return null;
    if (tag === 0x5354414D) {
      if (len < 6) return null;
      materials = body.readUInt16LE(p + 12);
    }
    p += 8 + len;
  }
  return materials;
}

/**
 * Throws when anything is wrong with the file. `limits`: { cells, rawBytes, side }.
 * `onCell(cx, cy, cz, full, colour, indices, colours)`: indices and colours only when the cell is not one full colour.
 */
export function readChisel(f, limits, onCell) {
  if (f.length < 1076) throw new Error('too short to be a .chisel file');
  // Only "CHSL": the mod can't read "ACM1" of its oldest versions since 1.3.0, though the layout is the same.
  if (f.readUInt32LE(0) !== 0x4C534843) throw new Error('not a .chisel file');
  if (f.readUInt16LE(4) !== 1) throw new Error('unknown .chisel version');
  const compression = f[6];
  const voxelCount = Number(f.readBigInt64LE(8));
  const cellCount = f.readInt32LE(16), groupCount = f.readInt32LE(20);
  const min = [24, 28, 32].map(o => f.readInt32LE(o)), max = [36, 40, 44].map(o => f.readInt32LE(o));
  const size = max.map((v, i) => v - min[i] + 1);
  const noteLength = f.readInt32LE(1072);
  if (voxelCount <= 0) throw new Error('the model is empty');
  if (size.some(v => v <= 0)) throw new Error('damaged header (bounds)');
  if (size.some(v => v > limits.side)) throw new Error(`the model is larger than ${limits.side} voxels a side`);
  if (cellCount <= 0 || cellCount > limits.cells) throw new Error(`more than ${limits.cells} cells`);
  if (noteLength < 0 || noteLength > 1 << 20 || groupCount <= 0) throw new Error('damaged header');
  const table = 1076 + noteLength, data = table + groupCount * 32;
  if (data > f.length) throw new Error('the file is cut short');

  let nextCell = 0, dataEnd = data, rawTotal = 0, voxels = 0;
  const lo = [Infinity, Infinity, Infinity], hi = [-Infinity, -Infinity, -Infinity];
  const seen = new Set();
  const indices = new Uint16Array(4096), colours = new Uint8Array(4096);
  for (let g = 0; g < groupCount; g++) {
    const e = table + g * 32;
    const offset = Number(f.readBigInt64LE(e)), packed = f.readInt32LE(e + 8), rawSize = f.readInt32LE(e + 12);
    const firstCell = f.readInt32LE(e + 16), cells = f.readInt32LE(e + 20);
    if (offset < data || packed < 0 || rawSize < 0 || offset + packed > f.length || firstCell !== nextCell || cells < 0 || cells * 14 > rawSize)
      throw new Error('damaged group table');
    rawTotal += rawSize;
    if (rawTotal > limits.rawBytes) throw new Error('the model unpacks to too much data');
    nextCell += cells;
    dataEnd = Math.max(dataEnd, offset + packed);
    const r = decompress(f.subarray(offset, offset + packed), rawSize, compression);
    if (r.length !== rawSize || hash(r) !== f.readBigUInt64LE(e + 24)) throw new Error('a group does not match its checksum');
    let p = 0;
    for (let c = 0; c < cells; c++) {
      if (p + 14 > r.length) throw new Error('damaged cell');
      const cell = [r.readInt32LE(p), r.readInt32LE(p + 4), r.readInt32LE(p + 8)];
      const tag = r[p + 12], shape = tag & 3, many = (tag & 4) !== 0;
      p += 13;
      if (tag > 7 || shape === 3) throw new Error('damaged cell');
      const key = cell.join();
      if (seen.has(key)) throw new Error('the same cell is there twice');
      seen.add(key);
      let n = 4096;
      if (shape === 0) {
        if (many) for (let i = 0; i < 4096; i++) indices[i] = i;
      } else if (shape === 1) {
        if (p + 512 > r.length) throw new Error('damaged cell');
        n = 0;
        for (let i = 0; i < 4096; i++) if (r[p + (i >> 3)] >> (i & 7) & 1) indices[n++] = i;
        p += 512;
      } else {
        if (p + 2 > r.length) throw new Error('damaged cell');
        n = r.readUInt16LE(p);
        p += 2;
        if (n > 4096 || p + n * 2 > r.length) throw new Error('damaged cell');
        for (let i = 0; i < n; i++, p += 2) {
          indices[i] = r.readUInt16LE(p);
          if (indices[i] > 4095 || (i > 0 && indices[i] <= indices[i - 1])) throw new Error('damaged cell');
        }
      }
      if (n === 0) throw new Error('an empty cell');
      if (p + (many ? n : 1) > r.length) throw new Error('damaged cell');
      const one = many ? 0 : r[p];
      if (many) { for (let i = 0; i < n; i++) colours[i] = r[p + i]; p += n; } else p++;
      if (many ? colours.subarray(0, n).includes(0) : one === 0) throw new Error('a voxel without a colour');
      const full = shape === 0 && !many;
      voxels += n;
      if (full) {
        for (let a = 0; a < 3; a++) {
          lo[a] = Math.min(lo[a], cell[a] * 16);
          hi[a] = Math.max(hi[a], cell[a] * 16 + 15);
        }
      } else {
        if (!many) colours.fill(one, 0, n);
        for (let i = 0; i < n; i++) {
          const v = indices[i], at = [v >> 8, v >> 4 & 15, v & 15];
          for (let a = 0; a < 3; a++) {
            const w = cell[a] * 16 + at[a];
            if (w < lo[a]) lo[a] = w;
            if (w > hi[a]) hi[a] = w;
          }
        }
      }
      onCell?.(cell[0], cell[1], cell[2], full, one, full ? null : indices.subarray(0, n), full ? null : colours.subarray(0, n));
    }
    if (p !== r.length) throw new Error('damaged group (size)');
  }
  if (nextCell !== cellCount) throw new Error('damaged file (cell count)');
  if (voxels !== voxelCount) throw new Error('damaged file (voxel count)');
  if (lo.some((v, i) => v !== min[i]) || hi.some((v, i) => v !== max[i])) throw new Error('damaged file (bounds)');
  const materials = dataEnd === f.length ? 0 : readMaterials(f, dataEnd);
  if (materials === null) throw new Error('the materials at the end of the file are damaged');
  return { min, max, size, voxels, materials, palette: f.subarray(48, 1072) };
}
