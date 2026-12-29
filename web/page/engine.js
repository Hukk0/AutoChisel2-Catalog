// Runs off the page's own thread: the generators (the mod's own code) and the surface of the model that is drawn.
// Messages: {n, do, ...} -> {n, ok|error}.
import { storeModel, repackModel } from './storage.js';
let stored = null;
let api = null, where = null, data = null, level = 0;   // level: the cells are 2^level times as coarse as the model
const PART = 2048;   // cells taken from the engine at a time: 8 MB
// Which .NET: the plain one takes any generator, the others have theirs compiled ahead (catalog.json tells, app.js chooses).
const start = from => ready ??= (async () => { const { dotnet } = await import(from), { getAssemblyExports, runMain } = await dotnet.create(); await runMain('Engine', []); api = (await getAssemblyExports('Engine.dll')).Engine; })();
let ready = null;

async function growBranches() {
  const count = Math.min(6, (globalThis.navigator?.hardwareConcurrency || 1) - 1);
  if (count < 2 || !api.BeginGrowth || typeof Worker === 'undefined') return 0;
  const workers = [];
  let timer;
  try {
    const bytes = api.BeginGrowth();
    if (!bytes.length) return 0;
    const plan = new Float64Array(bytes.buffer, bytes.byteOffset, bytes.length / 8);
    const [side, height] = plan;
    const step = Math.max(1, Math.min(32, Math.floor(16 * 1024 * 1024 / (side * side))));
    let next = 0;
    await new Promise((resolve, reject) => {
      let idle = 0;
      function schedule(worker, first) {
        if (next >= height) {
          if (++idle === count) resolve();
          return;
        }
        const lo = next;
        next = Math.min(height, lo + step);
        worker.postMessage({lo, hi: next, plan: first ? plan : undefined});
        clearTimeout(timer);
        timer = setTimeout(() => reject(Error('Branch worker timeout')), 30000);
      }
      for (let i = 0; i < count; i++) {
        const worker = new Worker('./growth.js', {type:'module'});
        workers.push(worker);
        worker.onerror = reject;
        worker.onmessage = ({data}) => {
          if (data.error) return reject(Error(data.error));
          try {
            api.GrowthBand(new Uint8Array(data.band));
            schedule(worker, false);
          } catch (e) { reject(e); }
        };
        schedule(worker, true);
      }
    });
    return count;
  } catch (e) {
    api.CancelGrowth();
    console.warn('Retrying tree generation on one thread', e);
    return 0;
  } finally {
    clearTimeout(timer);
    for (const w of workers) w.terminate();
  }
}


const work = {
  async setup(m) { await start(m.from); api.Setup(m.russian, m.max); },
  async load(m) { if (m.built) return JSON.parse(api.LoadBuilt(m.built)); const r = await fetch(m.url); if (!r.ok) throw new Error('HTTP ' + r.status); return JSON.parse(api.Load(new Uint8Array(await r.arrayBuffer()))); },
  describe: () => JSON.parse(api.Describe()),
  set(m) { for (const [id, v] of Object.entries(m.values)) typeof v === 'boolean' ? api.SetBool(id, v) : typeof v === 'number' ? api.SetInt(id, v) : api.SetText(id, v); },
  async run() {
    stored = null;
    where = data = null; level = 0;
    const t = performance.now();
    const growthWorkers = await growBranches(), growthMs = performance.now() - t;
    const info = JSON.parse(api.Run());
    if (growthWorkers) Object.assign(info, {growthWorkers, growthMs});
    info.ms = performance.now() - t;
    if (!info.empty && !info.error) await take(info);
    return info;
  },
  // A ready model: the same cells, unpacked from a file made with the page.
  async model(m) {
    stored = null;
    const r = await fetch(m.url); if (!r.ok) throw new Error('HTTP ' + r.status);
    const b = await new Response(r.body.pipeThrough(new DecompressionStream('gzip'))).arrayBuffer(), n = new DataView(b).getUint32(0, true);
    where = new Int32Array(b, 4, n * 4); data = new Uint8Array(b, 4 + n * 16); level = 0;
  },
  mesh: m => mesh(m.cut),
  slab: m => surface(m.rows,m.cells,null,m.origin,m.scale,m.lo,m.hi),
  chisel(m) {
    const report = progress => postMessage({ n: m.n, progress });
    return stored ? stored.save(report) : repackModel(Uint8Array.from(api.Chisel()), report);
  },
};

// ------------------------------------------------------------------ cells
const FINE = 100000, WHOLE = 1e6;   // cells shown as they are: with voxels of several colours (400 MB), all

/** The cells of the model just made. One too big for full detail is shown coarser, as in the game: only the picture, the file has every voxel. */
async function take(info) {
  while (level < 4 && (info.detailed / 4 ** level > FINE || info.cells / 8 ** level > WHOLE)) level++;
  info.level = level;
  let rows = api.Where();
  if (level) stored = await storeModel(api, info, rows, PART);
  if (stored) rows = stored.rows;
  if (level) {
    if (info.detailed || !solidPreview(rows, info.box)) coarse(rows);
    return;
  }
  where = new Int32Array(info.cells * 4);
  for (let i = 0, n = 0; i < rows.length; i += 5) for (let r = 0; r < rows[i + 3]; r++) { where[n++] = rows[i]; where[n++] = rows[i + 1]; where[n++] = rows[i + 2] + r; where[n++] = rows[i + 4]; }
  data = new Uint8Array(info.detailed * 4096);
  for (let i = 0; i < info.detailed; i += PART) data.set(api.Cells(i, PART).subarray(0, data.length - i * 4096), i * 4096);
}

function oneColour(v) { const c = v[0]; for (let i = 1; i < 4096; i++) if (v[i] !== c) return false; return true; }
/** A coarse cell: parts of one colour are only listed; it gets its voxels when there is something else in it, or a gap at the end. */
class Coarse {
  constructor(y, z) { this.y = y; this.z = z; this.v = null; this.c = 0; this.n = 0; this.parts = []; }
  add(ox, oy, a, b, S, c) {
    if (this.v === null && (this.n === 0 || this.c === c)) { this.c = c; this.n += S * S * (b - a); this.parts.push(ox, oy, a, b); } else fillPart(this.voxels(S), ox, oy, a, b, S, c);
  }
  voxels(S) {
    if (this.v === null) { this.v = new Uint8Array(4096); const p = this.parts; for (let i = 0; i < p.length; i += 4) fillPart(this.v, p[i], p[i + 1], p[i + 2], p[i + 3], S, this.c); this.parts = null; }
    return this.v;
  }
}
function fillPart(v, ox, oy, a, b, S, c) { for (let e = ox; e < ox + S; e++) for (let f = oy; f < oy + S; f++) for (let k = e << 8 | f << 4 | a, end = k + b - a; k < end; k++) v[k] = c; }
function shrink(from, start, to, o, level) {
  for (let y = 0; y < 16; y++) for (let x = 0; x < 16; x++) {
    const f = start + (x << 8 | y << 4), k = o + (x >> level << 8 | y >> level << 4);
    for (let z = 0; z < 16; z++) { const q = from[f + z]; if (q !== 0) to[k + (z >> level)] = q; }
  }
}

// For whole blocks keep just one byte per input block until we know
// which preview cells need individual colours. Index a single X slice
// directly. Very sparse, wide models still use the map below.
function solidPreview(rows, box) {
  if (!box || (level !== 2 && level !== 3)) return false;
  const d = 1 << level, mask = d-1, volume = d*d*d, shift = level+4;
  const y0 = box[1] >> shift, z0 = box[2] >> shift;
  const depth = (box[5] >> shift)-z0+1, area = ((box[4] >> shift)-y0+1)*depth;
  if (area <= 0 || area*volume > 16777216) return false;
  const plane = new Uint8Array(area*volume), seen = new Uint8Array(area);
  const order = new Int32Array(area), w = [], kept = [];
  let x = rows[0] >> level, used = 0;
  function finish() {
    for (let j=0; j<used; j++) {
      const key = order[j], off = key*volume, c = plane[off];
      const y = y0 + Math.floor(key/depth), z = z0 + key%depth;
      let k=1;
      if (c) while (k<volume && plane[off+k]===c) k++;
      if (k===volume) w.push(x,y,z,c);
      else { w.push(x,y,z,-1-kept.length); kept.push(plane.slice(off,off+volume)); }
      seen[key] = 0;
      plane.fill(0,off,off+volume);
    }
    used = 0;
  }
  for (let i=0;i<rows.length;i+=5) {
    const cx=rows[i], cy=rows[i+1], z=rows[i+2], limit=z+rows[i+3], c=rows[i+4];
    if (cx >> level !== x) { finish(); x=cx >> level; }
    const base=((cy >> level)-y0)*depth-z0, start=((cx&mask)*d+(cy&mask))*d;
    for(let q=z;q<limit;) {
      const cz=q >> level, key=base+cz, end=Math.min(limit,(cz+1)*d);
      if (!seen[key]) { seen[key]=1; order[used++]=key; }
      let off=key*volume+start+(q&mask);
      while(q<end) { plane[off++]=c; q++; }
    }
  }
  finish();
  where = Int32Array.from(w);
  data = new Uint8Array(kept.length*4096);
  // Replicate each colour along Z with a single word store.
  const out = d===8 ? new Uint16Array(data.buffer) : new Uint32Array(data.buffer);
  const repeat = d===8 ? 257 : 16843009, down = 4-level;
  let at=0;
  for(const cell of kept) for(let x=0;x<16;x++) for(let y=0;y<16;y++) {
    const start=((x >> down)*d+(y >> down))*d;
    for(let z=0;z<d;z++) out[at++]=cell[start+z]*repeat;
  }
  return true;
}

/** Cells of voxels 2^level wide. Of the colours in one the upper stays. The rows come in the order of X: a slice of cells is finished before the next. */
function coarse(rows) {
  const w = [], kept = [], S = 16 >> level, low = (1 << level) - 1;
  let slice = new Map(), now = null, part = null, first = -1;
  const cell = (y, z) => { const k = (y + 2048) * 4096 + z + 2048; let c = slice.get(k); if (!c) slice.set(k, c = new Coarse(y, z)); return c; };
  const finish = () => { for (const one of slice.values()) { const { y, z } = one; if (one.v === null && one.n === 4096) { w.push(now, y, z, one.c); continue; } const v = one.voxels(S), c = v[0]; if (c && oneColour(v)) w.push(now, y, z, c); else { w.push(now, y, z, -1 - kept.length); kept.push(v); } } slice = new Map(); };
  for (let i = 0; i < rows.length; i += 5) {
    const x = rows[i], y = rows[i + 1], z = rows[i + 2], run = rows[i + 3], c = rows[i + 4], ox = (x & low) * S, oy = (y & low) * S;
    if (x >> level !== now) { if (now !== null) finish(); now = x >> level; }
    if (c >= 0) for (let q = z; q < z + run;) {
      const cz = q >> level, end = Math.min(z + run, (cz + 1) << level), a = (q & low) * S;
      cell(y >> level, cz).add(ox, oy, a, a + (end - q) * S, S, c);
      q = end;
    } else {
      const d = -1 - c; if (first < 0 || d >= first + PART) { first = d; part = stored ? stored.read(first) : api.Cells(first, PART); }
      shrink(part, (d - first) * 4096, cell(y >> level, z >> level).voxels(S), ox << 8 | oy << 4 | (z & low) * S, level);
    }
  }
  if (now !== null) finish();
  where = Int32Array.from(w); data = new Uint8Array(kept.length * 4096); kept.forEach((v, i) => data.set(v, i * 4096));
}

// ------------------------------------------------------------------ surface

const N = 16, P = 18, key = (x, y, z) => ((x + 2048) * 4096 + (y + 2048)) * 4096 + (z + 2048);
// Per side: step to the voxel in front, steps along the two edges; axis of the normal and of both edges.
const at = (x, y, z) => (x * P + y) * P + z, SX = P * P, SY = P, SZ = 1;
const SIDES = [[SX, SY, SZ, 0, 1, 2], [-SX, SY, SZ, 0, 1, 2], [SY, SX, SZ, 1, 0, 2], [-SY, SX, SZ, 1, 0, 2], [SZ, SX, SY, 2, 0, 1], [-SZ, SX, SY, 2, 0, 1]];

/** Only the voxels inside the box: whole cells stay, those on its border are copied with the rest left out (their numbers go on after those of the data). */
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
  const d = new Uint8Array(more.length * 4096); more.forEach((c, i) => d.set(c, i * 4096));
  return [Int32Array.from(w), d];
}

// Divide a large X-sorted model into slabs. Each task gets one extra
// layer on both sides for neighbour tests and ambient occlusion. The
// common origin and reduction in slab order keep the mesh byte-identical.
async function mesh(cut) {
  if (!where) return { count: 0, quads: new Uint16Array(0) };
  const [W, E] = cut ? cutCells(cut.map(v => v >> level)) : [where, null];
  const D = data, scale = level, n = W.length / 4;
  let ox = Infinity, oy = Infinity, oz = Infinity, sorted = true;
  for (let i = 0; i < W.length; i += 4) {
    if (i && W[i] < W[i-4]) sorted = false;
    ox = Math.min(ox,W[i]); oy = Math.min(oy,W[i+1]); oz = Math.min(oz,W[i+2]);
  }
  const origin = [ox,oy,oz];
  const serial = () => surface(W,D,E,origin,scale,0,n);
  const jobs = Math.min(6, (navigator.hardwareConcurrency || 2)-1, Math.floor(n/6000));
  if (!sorted || jobs < 2 || !scale || typeof Worker !== 'function') return serial();
  const workers = [], tasks = [];

  try {
    let start = 0;
    for (let job = 1; job <= jobs && start < n; job++) {
      let end = Math.max(start+1,Math.floor(n*job/jobs));
      while (end < n && W[end*4] === W[end*4-4]) end++;
      if (!start && end === n) return serial();
      let a = start, b = end;
      while (a && W[4*a-4] >= W[4*start]-1) a--;
      while (b < n && W[4*b] <= W[4*end-4]+1) b++;
      const rows = W.slice(4*a,4*b);
      let bytes = 0;
      for (let i=3;i<rows.length;i+=4) if (rows[i]<0) bytes+=4096;
      const cells = new Uint8Array(bytes);
      let at = 0;
      for (let i=3;i<rows.length;i+=4) if (rows[i]<0) {
        const off = (-1-rows[i])*4096;
        const src = off<D.length ? D : E, from = off<D.length ? off : off-D.length;
        cells.set(src.subarray(from,from+4096),at);
        rows[i]=-1-at/4096; at+=4096;
      }
      const worker = new Worker(import.meta.url,{type:'module'});
      workers.push(worker);
      tasks.push(new Promise((resolve,reject) => {
        worker.onmessage = ({data}) => data.error ? reject(Error(data.error)) : resolve(data.ok);
        worker.onerror = reject;
        worker.postMessage({do:'slab',rows,cells,origin,scale,lo:start-a,hi:end-a},[rows.buffer,cells.buffer]);
      }));
      start = end;
    }
    const parts = await Promise.all(tasks);
    const count = parts.reduce((sum,p) => sum+p.count,0);
    const quads = new Uint16Array(count*6);
    let at=0;
    for(const part of parts){ quads.set(part.quads,at); at+=part.quads.length; }
    return { count, quads, origin:parts[0].origin, size:1<<scale };
  } catch {
    // The browser may disallow nested workers. Release them before retrying.
  } finally { for (const worker of workers) worker.terminate(); }
  return serial();
}

function surface(W,data,E,[ox,oy,oz],level,lo,hi) {
  const L = data.length, index = new Map(), n = W.length / 4;
  for (let i = 0; i < n; i++) index.set(key(W[i * 4], W[i * 4 + 1], W[i * 4 + 2]), i);
  let out = new Uint16Array(6 * 65536), q = 0;
  const pad = new Uint8Array(P * P * P), mask = new Uint16Array(256), near = new Int32Array(27), bits = new Int32Array(P * P), rowZ = new Int32Array(N * N);
  for (let i = lo; i < hi; i++) {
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
        if (s === 0x7fffffff || s >= 0) { const c = s === 0x7fffffff ? 0 : s; for (let z = row + z0; z < row + z1; z++) pad[z] = c; }
        else { let D = data, f = (-1 - s) * 4096 + (lx << 8 | ly << 4); if (f >= L) { D = E; f -= L; } if (nz === 1) for (let z = 0; z < 16; z++) pad[row + 1 + z] = D[f + z]; else pad[row + z0] = D[f + (nz === 0 ? 15 : 0)]; }
      }
    }
    // Every row along z as bits. A side of a voxel is open where the voxel is there and the one in front is not: only those are looked at.
    for (let i = 0, p = 0; i < P * P; i++) { let m = 0; for (let z = 0; z < P; z++, p++) if (pad[p] !== 0) m |= 1 << z; bits[i] = m; }
    for (let side = 0; side < 6; side++) {
      const [f, su, sv, an, au, av] = SIDES[side], sn = an === 0 ? SX : an === 1 ? SY : SZ;
      const paint = (a, b, p) => {
        const g = p + f, l = pad[g - su] ? 1 : 0, r = pad[g + su] ? 1 : 0, d = pad[g - sv] ? 1 : 0, t = pad[g + sv] ? 1 : 0;
        const a0 = l & d ? 0 : 3 - l - d - (pad[g - su - sv] ? 1 : 0), a1 = r & d ? 0 : 3 - r - d - (pad[g + su - sv] ? 1 : 0), a2 = l & t ? 0 : 3 - l - t - (pad[g - su + sv] ? 1 : 0), a3 = r & t ? 0 : 3 - r - t - (pad[g + su + sv] ? 1 : 0);
        mask[b * N + a] = pad[p] | (a0 | a1 << 2 | a2 << 4 | a3 << 6) << 8;
      };
      if (an === 2) {   // open sides along the row itself: sorted into slices first
        rowZ.fill(0);
        for (let x = 0; x < N; x++) for (let y = 0; y < N; y++) { const m = bits[(x + 1) * P + y + 1]; for (let w = (m & ~(side === 4 ? m >> 1 : m << 1)) >> 1 & 0xffff; w !== 0; w &= w - 1) rowZ[(31 - Math.clz32(w & -w)) * N + y] |= 1 << x; }
      }
      for (let s = 0; s < N; s++) {
        let used = 0; const base = at(1, 1, 1) + s * sn;   // used: rows of the mask with something in them
        if (an === 2) { for (let b = 0; b < N; b++) { let w = rowZ[s * N + b]; if (w !== 0) used |= 1 << b; for (; w !== 0; w &= w - 1) { const a = 31 - Math.clz32(w & -w); paint(a, b, base + b * sv + a * su); } } }
        else for (let a = 0; a < N; a++) {
          const i = an === 0 ? (s + 1) * P + a + 1 : (a + 1) * P + s + 1, front = i + (side & 1 ? -1 : 1) * (an === 0 ? P : 1);
          let w = (bits[i] & ~bits[front]) >> 1 & 0xffff; used |= w;
          for (; w !== 0; w &= w - 1) { const b = 31 - Math.clz32(w & -w); paint(a, b, base + b * sv + a * su); }
        }
        if (used === 0) continue;
        for (let b = 0; b < N; b++) if (used >> b & 1) for (let a = 0; a < N;) {
          const m = mask[b * N + a]; if (!m) { a++; continue; }
          const ao = m >> 8, evenU = (ao & 3) === (ao >> 2 & 3) && (ao >> 4 & 3) === (ao >> 6), evenV = (ao & 3) === (ao >> 4 & 3) && (ao >> 2 & 3) === (ao >> 6);
          let w = 1, h = 1;
          if (evenU) while (a + w < N && mask[b * N + a + w] === m) w++;
          if (evenV) grow: while (b + h < N) { for (let k = 0; k < w; k++) if (mask[(b + h) * N + a + k] !== m) break grow; h++; }
          for (let y = b; y < b + h; y++) for (let k = y * N + a, end = k + w; k < end; k++) mask[k] = 0;
          if (q * 6 + 6 > out.length) { const more = new Uint16Array(out.length * 2); more.set(out); out = more; }
          const o = q++ * 6;
          out[o] = (cx - ox) * N; out[o + 1] = (cy - oy) * N; out[o + 2] = (cz - oz) * N; out[o + an] += s; out[o + au] += a; out[o + av] += b; out[o + 3] = (w - 1) | (h - 1) << 4 | side << 8; out[o + 4] = m;
          a += w;
        }
      }
    }
  }
  return { count: q, quads: out.slice(0, q * 6), origin: [ox * N, oy * N, oz * N], size: 1 << level };
}

// (not onmessage: .NET, loaded later, would take this for a thread of its own and wait for ever)
addEventListener('message', async e => {
  const m = e.data;
  try { const ok = await work[m.do](m); postMessage({ n: m.n, ok }, ok?.quads ? [ok.quads.buffer] : ok instanceof Uint8Array ? [ok.buffer] : []); }
  catch (x) { postMessage({ n: m.n, error: String(x?.message || x).split('\n')[0] }); }
});
