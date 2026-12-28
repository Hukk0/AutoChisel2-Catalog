// Runs off the page's own thread: the generators (the mod's own code) and the surface of the model that is drawn.
// Messages: {n, do, ...} -> {n, ok|error}.
import { dotnet } from './_framework/dotnet.js';

let api = null, where = null, data = null;
const start = () => ready ??= (async () => { const { getAssemblyExports, runMain } = await dotnet.create(); await runMain('Engine', []); api = (await getAssemblyExports('Engine.dll')).Engine; })();
let ready = null;

const work = {
  async setup(m) { await start(); api.Setup(m.russian, m.max); },
  async load(m) { await start(); const r = await fetch(m.url); if (!r.ok) throw new Error('HTTP ' + r.status); return JSON.parse(api.Load(new Uint8Array(await r.arrayBuffer()))); },
  describe: () => JSON.parse(api.Describe()),
  set(m) { for (const [id, v] of Object.entries(m.values)) typeof v === 'boolean' ? api.SetBool(id, v) : typeof v === 'number' ? api.SetInt(id, v) : api.SetText(id, v); },
  run() {
    where = data = null;
    const t = performance.now(), info = JSON.parse(api.Run());
    info.ms = performance.now() - t;
    if (!info.empty && !info.error) { where = Int32Array.from(api.Where()); data = Uint8Array.from(api.Cells()); }
    return info;
  },
  // A ready model: the same cells, unpacked from a file made with the page.
  async model(m) {
    const r = await fetch(m.url); if (!r.ok) throw new Error('HTTP ' + r.status);
    const b = await new Response(r.body.pipeThrough(new DecompressionStream('gzip'))).arrayBuffer(), n = new DataView(b).getUint32(0, true);
    where = new Int32Array(b, 4, n * 4); data = new Uint8Array(b, 4 + n * 16);
  },
  mesh: m => mesh(m.cut),
  chisel: () => Uint8Array.from(api.Chisel()),
};

// ------------------------------------------------------------------ surface

const N = 16, P = 18, key = (x, y, z) => ((x + 2048) * 4096 + (y + 2048)) * 4096 + (z + 2048);
// Per side: step to the voxel in front, steps along the two edges; axis of the normal and of both edges.
const at = (x, y, z) => (x * P + y) * P + z, SX = P * P, SY = P, SZ = 1;
const SIDES = [[SX, SY, SZ, 0, 1, 2], [-SX, SY, SZ, 0, 1, 2], [SY, SX, SZ, 1, 0, 2], [-SY, SX, SZ, 1, 0, 2], [SZ, SX, SY, 2, 0, 1], [-SZ, SX, SY, 2, 0, 1]];

/** Only the voxels inside the box: whole cells stay, those on its border are copied with the rest left out. */
function cutCells([x0, y0, z0, x1, y1, z1]) {
  const w = [], more = []; let extra = data.length >> 12;
  for (let i = 0; i < where.length; i += 4) {
    const cx = where[i] * N, cy = where[i + 1] * N, cz = where[i + 2] * N, c = where[i + 3];
    const ax = Math.max(0, x0 - cx), ay = Math.max(0, y0 - cy), az = Math.max(0, z0 - cz), bx = Math.min(15, x1 - cx), by = Math.min(15, y1 - cy), bz = Math.min(15, z1 - cz);
    if (ax > bx || ay > by || az > bz) continue;
    if (!ax && !ay && !az && bx === 15 && by === 15 && bz === 15) { w.push(where[i], where[i + 1], where[i + 2], c); continue; }
    const cell = new Uint8Array(4096), from = c < 0 ? (-1 - c) * 4096 : 0;
    for (let x = ax; x <= bx; x++) for (let y = ay; y <= by; y++) for (let z = az, k = x << 8 | y << 4; z <= bz; z++) cell[k | z] = c < 0 ? data[from + (k | z)] : c;
    more.push(cell); w.push(where[i], where[i + 1], where[i + 2], -1 - extra++);
  }
  const d = new Uint8Array(data.length + more.length * 4096); d.set(data); more.forEach((c, i) => d.set(c, data.length + i * 4096));
  return [Int32Array.from(w), d];
}

function mesh(cut) {
  if (!where) return { count: 0, quads: new Uint16Array(0) };
  const [W, D] = cut ? cutCells(cut) : [where, data], index = new Map(), n = W.length >> 2;
  for (let i = 0; i < n; i++) index.set(key(W[i * 4], W[i * 4 + 1], W[i * 4 + 2]), i);
  // Coordinates in the buffer count from the lowest cell.
  let ox = Infinity, oy = Infinity, oz = Infinity;
  for (let i = 0; i < W.length; i += 4) { if (W[i] < ox) ox = W[i]; if (W[i + 1] < oy) oy = W[i + 1]; if (W[i + 2] < oz) oz = W[i + 2]; }
  let out = new Uint16Array(6 * 65536), q = 0;
  const pad = new Uint8Array(P * P * P), mask = new Uint16Array(256), near = new Int32Array(27);
  for (let i = 0; i < n; i++) {
    const cx = W[i * 4], cy = W[i * 4 + 1], cz = W[i * 4 + 2], c = W[i * 4 + 3];
    let hidden = c >= 0;
    if (hidden) for (const [dx, dy, dz] of [[1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]]) { const j = index.get(key(cx + dx, cy + dy, cz + dz)); if (j === undefined || W[j * 4 + 3] < 0) { hidden = false; break; } }
    if (hidden) continue;
    for (let a = 0, k = 0; a < 3; a++) for (let b = 0; b < 3; b++) for (let e = 0; e < 3; e++, k++) { const j = k === 13 ? i : index.get(key(cx + a - 1, cy + b - 1, cz + e - 1)); near[k] = j === undefined ? 0x7fffffff : W[j * 4 + 3]; }
    // The cell and one voxel around it.
    for (let x = 0; x < P; x++) for (let y = 0; y < P; y++) {
      const nx = x === 0 ? 0 : x === 17 ? 2 : 1, ny = y === 0 ? 0 : y === 17 ? 2 : 1, lx = (x + 15) & 15, ly = (y + 15) & 15, row = at(x, y, 0);
      for (let nz = 0; nz < 3; nz++) {
        const s = near[(nx * 3 + ny) * 3 + nz], z0 = nz === 0 ? 0 : nz === 1 ? 1 : 17, z1 = nz === 0 ? 1 : nz === 1 ? 17 : 18;
        if (s === 0x7fffffff) pad.fill(0, row + z0, row + z1);
        else if (s >= 0) pad.fill(s, row + z0, row + z1);
        else { const f = (-1 - s) * 4096 + (lx << 8 | ly << 4); if (nz === 1) for (let z = 0; z < 16; z++) pad[row + 1 + z] = D[f + z]; else pad[row + z0] = D[f + (nz === 0 ? 15 : 0)]; }
      }
    }
    for (let side = 0; side < 6; side++) {
      const [f, u, v, an, au, av] = SIDES[side];
      const su = u, sv = v, sn = an === 0 ? SX : an === 1 ? SY : SZ;
      for (let s = 0; s < N; s++) {
        let any = false; const base = at(1, 1, 1) + s * sn;
        for (let b = 0, k = 0; b < N; b++) for (let a = 0, p = base + b * sv; a < N; a++, k++, p += su) {
          const col = pad[p];
          if (!col || pad[p + f]) { mask[k] = 0; continue; }
          const g = p + f, l = pad[g - su] ? 1 : 0, r = pad[g + su] ? 1 : 0, d = pad[g - sv] ? 1 : 0, t = pad[g + sv] ? 1 : 0;
          const a0 = l & d ? 0 : 3 - l - d - (pad[g - su - sv] ? 1 : 0), a1 = r & d ? 0 : 3 - r - d - (pad[g + su - sv] ? 1 : 0), a2 = l & t ? 0 : 3 - l - t - (pad[g - su + sv] ? 1 : 0), a3 = r & t ? 0 : 3 - r - t - (pad[g + su + sv] ? 1 : 0);
          mask[k] = col | (a0 | a1 << 2 | a2 << 4 | a3 << 6) << 8; any = true;
        }
        if (!any) continue;
        for (let b = 0; b < N; b++) for (let a = 0; a < N;) {
          const m = mask[b * N + a]; if (!m) { a++; continue; }
          const ao = m >> 8, evenU = (ao & 3) === (ao >> 2 & 3) && (ao >> 4 & 3) === (ao >> 6), evenV = (ao & 3) === (ao >> 4 & 3) && (ao >> 2 & 3) === (ao >> 6);
          let w = 1, h = 1;
          if (evenU) while (a + w < N && mask[b * N + a + w] === m) w++;
          if (evenV) grow: while (b + h < N) { for (let k = 0; k < w; k++) if (mask[(b + h) * N + a + k] !== m) break grow; h++; }
          for (let y = 0; y < h; y++) mask.fill(0, (b + y) * N + a, (b + y) * N + a + w);
          if (q * 6 + 6 > out.length) { const more = new Uint16Array(out.length * 2); more.set(out); out = more; }
          const c3 = [0, 0, 0]; c3[an] = s; c3[au] = a; c3[av] = b;
          const o = q++ * 6;
          out[o] = (cx - ox) * N + c3[0]; out[o + 1] = (cy - oy) * N + c3[1]; out[o + 2] = (cz - oz) * N + c3[2]; out[o + 3] = (w - 1) | (h - 1) << 4 | side << 8; out[o + 4] = m; 
          a += w;
        }
      }
    }
  }
  return { count: q, quads: out.slice(0, q * 6), origin: [ox * N, oy * N, oz * N] };
}

onmessage = async e => {
  const m = e.data;
  try { const ok = await work[m.do](m); postMessage({ n: m.n, ok }, ok?.quads ? [ok.quads.buffer] : []); }
  catch (x) { postMessage({ n: m.n, error: String(x?.message || x).split('\n')[0] }); }
};
