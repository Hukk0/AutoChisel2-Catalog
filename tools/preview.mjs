// Draws a model's picture for the catalog: seen from the front right and above, on a transparent background.
import zlib from 'node:zlib';

const GRID = 256;   // a larger model is drawn at a coarser grid
const OUT = 256;    // picture side, pixels
const OVER = 2;     // rays per pixel and side

/** The model on a dense grid of palette indices, filled cell by cell by the reader's onCell. */
export class Grid {
  constructor(min, size) {
    this.min = min;
    this.f = Math.ceil(Math.max(...size) / GRID);
    this.n = size.map(v => Math.ceil(v / this.f));
    this.v = new Uint8Array(this.n[0] * this.n[1] * this.n[2]);
  }

  at(x, y, z) { return (x * this.n[1] + y) * this.n[2] + z; }

  add(cx, cy, cz, full, one, indices, colours) {
    const { f, min } = this, ox = cx * 16 - min[0], oy = cy * 16 - min[1], oz = cz * 16 - min[2];
    if (full) {
      const to = o => Math.floor((o + 15) / f), from = o => Math.floor(o / f);
      for (let x = from(ox); x <= to(ox); x++)
        for (let y = from(oy); y <= to(oy); y++)
          this.v.fill(one, this.at(x, y, from(oz)), this.at(x, y, to(oz)) + 1);
      return;
    }
    for (let i = 0; i < indices.length; i++) {
      const v = indices[i];
      this.v[this.at(Math.floor((ox + (v >> 8)) / f), Math.floor((oy + (v >> 4 & 15)) / f), Math.floor((oz + (v & 15)) / f))] = colours[i];
    }
  }
}

/** Yaw and pitch in degrees; a flat picture is seen head-on. */
function camera(n, turn) {
  const long = Math.max(...n);
  if (n[2] * 12 <= long) return [turn === 180 ? 180 : 0, 0];
  if (n[0] * 12 <= long) return [turn === 180 ? 270 : 90, 0];
  if (n[1] * 12 <= long) return [turn, 89.9];
  return [35 + turn, 27];
}

export function drawPreview(grid, palette, turn = 0) {
  const n = grid.n, side = OUT * OVER;
  const [yawDeg, pitchDeg] = camera(n, turn);
  const yaw = yawDeg * Math.PI / 180, pitch = pitchDeg * Math.PI / 180;
  // From the model towards the eye, then the picture's right and up.
  const eye = [Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)];
  const right = [Math.cos(yaw), 0, -Math.sin(yaw)];
  const up = [-Math.sin(yaw) * Math.sin(pitch), Math.cos(pitch), -Math.cos(yaw) * Math.sin(pitch)];
  const c = n.map(v => v / 2);
  const reach = axis => Math.abs(axis[0]) * c[0] + Math.abs(axis[1]) * c[1] + Math.abs(axis[2]) * c[2];
  const scale = Math.max(reach(right), reach(up)) * 2 * 1.04 / side;
  const far = reach(eye) + 1;
  const dir = eye.map(v => Math.abs(v) < 1e-9 ? -1e-9 : -v);
  const light = [0.8, 1, 0.9];
  const big = new Float32Array(side * side * 4);
  for (let py = 0; py < side; py++) {
    for (let px = 0; px < side; px++) {
      const u = (px + 0.5 - side / 2) * scale, w = (side / 2 - py - 0.5) * scale;
      const o = [0, 1, 2].map(a => c[a] + right[a] * u + up[a] * w + eye[a] * far);
      let t0 = 0, t1 = far * 2, axis = 1;
      for (let a = 0; a < 3; a++) {
        const near = ((dir[a] > 0 ? 0 : n[a]) - o[a]) / dir[a], away = ((dir[a] > 0 ? n[a] : 0) - o[a]) / dir[a];
        if (near > t0) { t0 = near; axis = a; }
        if (away < t1) t1 = away;
      }
      if (t0 >= t1) continue;
      const p = [0, 1, 2].map(a => Math.min(n[a] - 1, Math.max(0, Math.floor(o[a] + dir[a] * (t0 + 1e-6)))));
      const step = dir.map(Math.sign), delta = dir.map(d => Math.abs(1 / d));
      const next = [0, 1, 2].map(a => (p[a] + (step[a] > 0 ? 1 : 0) - o[a]) / dir[a]);
      for (;;) {
        const m = grid.v[(p[0] * n[1] + p[1]) * n[2] + p[2]];
        if (m) {
          const i = (py * side + px) * 4, l = light[axis];
          big[i] = palette[m * 4] * l;
          big[i + 1] = palette[m * 4 + 1] * l;
          big[i + 2] = palette[m * 4 + 2] * l;
          big[i + 3] = 1;
          break;
        }
        axis = next[0] < next[1] ? (next[0] < next[2] ? 0 : 2) : (next[1] < next[2] ? 1 : 2);
        p[axis] += step[axis];
        if (p[axis] < 0 || p[axis] >= n[axis]) break;
        next[axis] += delta[axis];
      }
    }
  }
  const rows = Buffer.alloc(OUT * (1 + OUT * 4));
  for (let y = 0; y < OUT; y++) {
    for (let x = 0; x < OUT; x++) {
      let r = 0, g = 0, b = 0, a = 0;
      for (let j = 0; j < OVER; j++) for (let i = 0; i < OVER; i++) {
        const k = ((y * OVER + j) * side + x * OVER + i) * 4;
        r += big[k]; g += big[k + 1]; b += big[k + 2]; a += big[k + 3];
      }
      if (!a) continue;
      const q = y * (1 + OUT * 4) + 1 + x * 4;
      rows[q] = Math.round(r / a); rows[q + 1] = Math.round(g / a); rows[q + 2] = Math.round(b / a);
      rows[q + 3] = Math.round(a / (OVER * OVER) * 255);
    }
  }
  return png(rows, OUT, OUT);
}

const CRC = Array.from({ length: 256 }, (_, n) => { for (let k = 0; k < 8; k++) n = n & 1 ? 0xEDB88320 ^ (n >>> 1) : n >>> 1; return n >>> 0; });

function chunk(type, data) {
  const b = Buffer.alloc(12 + data.length);
  b.writeUInt32BE(data.length, 0);
  b.write(type, 4, 'latin1');
  data.copy(b, 8);
  let c = 0xFFFFFFFF;
  for (let i = 4; i < 8 + data.length; i++) c = CRC[(c ^ b[i]) & 255] ^ (c >>> 8);
  b.writeUInt32BE((c ^ 0xFFFFFFFF) >>> 0, 8 + data.length);
  return b;
}

function png(rows, w, h) {
  const head = Buffer.alloc(13);
  head.writeUInt32BE(w, 0);
  head.writeUInt32BE(h, 4);
  head[8] = 8;   // bits
  head[9] = 6;   // RGBA
  return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', head), chunk('IDAT', zlib.deflateSync(rows, { level: 9 })), chunk('IEND', Buffer.alloc(0))]);
}
