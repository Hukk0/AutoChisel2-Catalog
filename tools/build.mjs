// node tools/build.mjs          checks every model and generator and builds site/ (what GitHub Pages serves)
// node tools/build.mjs --check  only checks
//   --against <folder>  with earlier models/ and generators/: what has not changed since is not checked again
//   --skip-bad          a bad one is left out and named instead of stopping everything
import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import { fileURLToPath } from 'node:url';
import { readChisel } from './chisel.mjs';
import { checkMeta } from './meta.mjs';
import { Grid, drawPreview } from './preview.mjs';

const MAX_FILE = 5 << 20;
const MAX_SCRIPT = 256 << 10;
const LIMITS = { cells: 2_000_000, rawBytes: 256 << 20, side: 16384 };

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const checkOnly = process.argv.includes('--check');
const skipBad = process.argv.includes('--skip-bad');
const against = process.argv.includes('--against') ? path.resolve(process.argv[process.argv.indexOf('--against') + 1]) : null;
const sha = b => crypto.createHash('sha256').update(b).digest('hex');
const errors = [];

// A generator is a script with an example of what it makes: the example gives the picture and the size.
const KINDS = {
  models: { json: 'model.json', main: 'model.chisel', chisel: 'model.chisel', ext: '.chisel' },
  generators: { json: 'generator.json', main: 'generator.cs', chisel: 'example.chisel', ext: '.cs' },
};
const filesOf = kind => [...new Set([kind.json, kind.main, kind.chisel])];

/** Only the text is looked at. What the script may do is checked by the mod, every time before it runs one from the catalog. */
function checkScript(data) {
  if (data.length > MAX_SCRIPT) throw new Error(`generator.cs is larger than ${MAX_SCRIPT >> 10} KB`);
  const text = new TextDecoder('utf-8', { fatal: true }).decode(data);
  // Characters that make a text look other than it is.
  if (/[^\P{Cc}\t\r\n]|[\p{Cf}\p{Zl}\p{Zp}]/u.test(text)) throw new Error('generator.cs has invisible characters');
  if (!/\bIShapeGenerator\b/.test(text)) throw new Error('generator.cs has no generator');
}

function readEntry(folder, id) {
  const kind = KINDS[folder];
  const dir = path.join(root, folder, id);
  if (!/^[a-z0-9][a-z0-9-]{0,63}$/.test(id)) throw new Error('folder names are small latin letters, digits and "-", up to 64');
  const extra = fs.readdirSync(dir).filter(f => !filesOf(kind).includes(f));
  if (extra.length) throw new Error('unexpected files: ' + extra.join(', '));
  const m = JSON.parse(fs.readFileSync(path.join(dir, kind.json), 'utf8'));
  const { turn = 0, ...said } = checkMeta(m);
  const entry = { id, ...said };
  if (!/^\d{4}-\d\d-\d\d$/.test(m.added ?? '') || Number.isNaN(Date.parse(m.added))) throw new Error('added: a date like 2026-12-23');
  entry.added = m.added;

  const file = path.join(dir, kind.chisel);
  const bytes = fs.statSync(file).size;
  if (bytes > MAX_FILE) throw new Error(`${kind.chisel} is larger than ${MAX_FILE >> 20} MB`);
  const data = fs.readFileSync(file);
  let grid = null;
  if (!checkOnly || against) {   // the picture of a new model is tried too: it must not fail after the merge
    const min = [24, 28, 32].map(o => data.readInt32LE(o));
    const size = [36, 40, 44].map((o, i) => data.readInt32LE(o) - min[i] + 1);
    readChisel(data, LIMITS);   // everything is checked before the picture's grid is made
    grid = new Grid(min, size);
  }
  const info = readChisel(data, LIMITS, grid && ((...cell) => grid.add(...cell)));
  const main = kind.main === kind.chisel ? data : fs.readFileSync(path.join(dir, kind.main));
  if (folder === 'generators') checkScript(main);
  Object.assign(entry, { size: info.size, voxels: info.voxels, materials: info.materials, bytes: main.length, sha256: sha(main) });
  return { entry, folder, data: main, preview: grid && drawPreview(grid, info.palette, turn) };
}

/** The hash of the model or script when all its files are as they were in the earlier folder, else null. */
function unchanged(folder, id) {
  const same = f => {
    const [now, was] = [path.join(root, folder, id, f), path.join(against, folder, id, f)];
    return fs.existsSync(now) && fs.existsSync(was) && fs.readFileSync(now).equals(fs.readFileSync(was));
  };
  return against && filesOf(KINDS[folder]).every(same) ? sha(fs.readFileSync(path.join(root, folder, id, KINDS[folder].main))) : null;
}

const entries = [];
const bySha = new Map();
const ids = new Map();
const folders = Object.keys(KINDS).flatMap(folder => !fs.existsSync(path.join(root, folder)) ? []
  : fs.readdirSync(path.join(root, folder), { withFileTypes: true }).filter(d => !d.name.startsWith('.')).map(d => ({ d, folder, name: d.name })));
for (const { folder, name } of folders) {
  if (ids.has(name)) errors.push(`${folder}/${name}: the id is taken in ${ids.get(name)}/`);
  else ids.set(name, folder);
}
const changed = folders.filter(({ d, folder, name }) => {
  const was = d.isDirectory() && unchanged(folder, name);
  if (was) bySha.set(was, name);
  return !was;
});
for (const { d, folder, name } of changed) {
  if (ids.get(name) !== folder) continue;
  try {
    if (!d.isDirectory()) throw new Error(`only folders belong in ${folder}/`);
    const m = readEntry(folder, name);
    const twin = bySha.get(m.entry.sha256);
    if (twin) throw new Error('the same file as ' + twin);
    bySha.set(m.entry.sha256, name);
    entries.push(m);
  } catch (e) {
    errors.push(`${folder}/${name}: ${e.message}`);
  }
}
if (errors.length) {
  for (const e of errors) console.error((process.env.GITHUB_ACTIONS ? '::error::' : '') + e.replace(/[\r\n]+/g, ' '));
  if (!skipBad) process.exit(1);
}
if (!checkOnly) {
  const site = path.join(root, 'site');
  fs.rmSync(site, { recursive: true, force: true });
  for (const d of ['models', 'generators', 'previews']) fs.mkdirSync(path.join(site, d), { recursive: true });
  for (const { entry, folder, data, preview } of entries) {
    entry.preview = sha(preview);
    fs.writeFileSync(path.join(site, folder, entry.id + KINDS[folder].ext), data);
    fs.writeFileSync(path.join(site, 'previews', entry.id + '.png'), preview);
  }
  const list = of => entries.filter(m => m.folder === of).map(m => m.entry).sort((a, b) => b.added.localeCompare(a.added) || a.id.localeCompare(b.id));
  fs.writeFileSync(path.join(site, 'index.json'), JSON.stringify({ format: 1, models: list('models'), generators: list('generators') }));
}
console.log(`${entries.length} are fine` + (against ? `, ${folders.length - changed.length} have not changed` : '') + (checkOnly ? '' : ', site/ is built'));
