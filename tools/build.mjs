// node tools/build.mjs          checks every model and builds site/ (what GitHub Pages serves)
// node tools/build.mjs --check  only checks
import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import { fileURLToPath } from 'node:url';
import { readChisel } from './chisel.mjs';
import { checkMeta } from './meta.mjs';
import { Grid, drawPreview } from './preview.mjs';

const MAX_FILE = 5 << 20;
const LIMITS = { cells: 2_000_000, rawBytes: 256 << 20, side: 16384 };

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const checkOnly = process.argv.includes('--check');
const sha = b => crypto.createHash('sha256').update(b).digest('hex');
const errors = [];

function readModel(id) {
  const dir = path.join(root, 'models', id);
  if (!/^[a-z0-9][a-z0-9-]{0,63}$/.test(id)) throw new Error('folder names are small latin letters, digits and "-", up to 64');
  const extra = fs.readdirSync(dir).filter(f => f !== 'model.json' && f !== 'model.chisel');
  if (extra.length) throw new Error('unexpected files: ' + extra.join(', '));
  const m = JSON.parse(fs.readFileSync(path.join(dir, 'model.json'), 'utf8'));
  const { turn = 0, ...said } = checkMeta(m);
  const entry = { id, ...said };
  if (!/^\d{4}-\d\d-\d\d$/.test(m.added ?? '') || Number.isNaN(Date.parse(m.added))) throw new Error('added: a date like 2026-12-23');
  entry.added = m.added;

  const file = path.join(dir, 'model.chisel');
  const bytes = fs.statSync(file).size;
  if (bytes > MAX_FILE) throw new Error(`model.chisel is larger than ${MAX_FILE >> 20} MB`);
  const data = fs.readFileSync(file);
  let grid = null;
  if (!checkOnly) {
    const min = [24, 28, 32].map(o => data.readInt32LE(o));
    const size = [36, 40, 44].map((o, i) => data.readInt32LE(o) - min[i] + 1);
    readChisel(data, LIMITS);   // everything is checked before the picture's grid is made
    grid = new Grid(min, size);
  }
  const info = readChisel(data, LIMITS, grid && ((...cell) => grid.add(...cell)));
  Object.assign(entry, { size: info.size, voxels: info.voxels, materials: info.materials, bytes, sha256: sha(data) });
  return { entry, data, preview: grid && drawPreview(grid, info.palette, turn) };
}

const models = [];
const bySha = new Map();
for (const d of fs.readdirSync(path.join(root, 'models'), { withFileTypes: true })) {
  if (d.name.startsWith('.')) continue;
  try {
    if (!d.isDirectory()) throw new Error('only folders belong in models/');
    const m = readModel(d.name);
    const twin = bySha.get(m.entry.sha256);
    if (twin) throw new Error('the same file as ' + twin);
    bySha.set(m.entry.sha256, d.name);
    models.push(m);
  } catch (e) {
    errors.push(`models/${d.name}: ${e.message}`);
  }
}
if (errors.length) {
  for (const e of errors) console.error(process.env.GITHUB_ACTIONS ? '::error::' + e : e);
  process.exit(1);
}
if (!checkOnly) {
  const site = path.join(root, 'site');
  fs.rmSync(site, { recursive: true, force: true });
  for (const d of ['models', 'previews']) fs.mkdirSync(path.join(site, d), { recursive: true });
  for (const { entry, data, preview } of models) {
    entry.preview = sha(preview);
    fs.writeFileSync(path.join(site, 'models', entry.id + '.chisel'), data);
    fs.writeFileSync(path.join(site, 'previews', entry.id + '.png'), preview);
  }
  const list = models.map(m => m.entry).sort((a, b) => b.added.localeCompare(a.added) || a.id.localeCompare(b.id));
  fs.writeFileSync(path.join(site, 'index.json'), JSON.stringify({ format: 1, models: list }));
}
console.log(`${models.length} models are fine` + (checkOnly ? '' : ', site/ is built'));
