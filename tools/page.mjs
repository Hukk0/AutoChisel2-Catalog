// node tools/page.mjs   puts the page of the catalog into site/, after tools/build.mjs and tools/scripts.mjs
import fs from 'node:fs';
import path from 'node:path';
import zlib from 'node:zlib';
import crypto from 'node:crypto';
import { readChisel } from './chisel.mjs';

const root = path.resolve(import.meta.dirname, '..'), site = path.join(root, 'site'), ready = path.join(root, 'web/ready'), made = path.join(root, 'site.page');
const index = JSON.parse(fs.readFileSync(path.join(site, 'index.json'), 'utf8')), of = (folder, id, name) => JSON.parse(fs.readFileSync(path.join(root, folder, id, name), 'utf8'));
// Made aside first: a page that can't be made must not leave half of itself in what the game reads.
fs.rmSync(made, { recursive: true, force: true });
for (const d of ['g', 'm']) fs.mkdirSync(path.join(made, d), { recursive: true });
fs.cpSync(path.join(root, 'web/page'), made, { recursive: true });
fs.cpSync(path.join(ready, 'framework'), path.join(made, '_framework'), { recursive: true });
// Engines with their generators compiled ahead. One that has changed since then runs on the plain engine until tools/fast.mjs is run again.
const sum = data => crypto.createHash('sha1').update(data).digest('hex').slice(0, 8), quick = {};
// (dotnet.js names the engine's other files with their sums: a new address for it is enough)
const engines = { plain: './_framework/dotnet.js?v=' + sum(fs.readFileSync(path.join(made, '_framework/dotnet.js'))) };
for (const group of fs.existsSync(path.join(ready, 'fast')) ? fs.readdirSync(path.join(ready, 'fast')) : []) {
  const from = path.join(ready, 'fast', group), to = path.join(made, 'fast', group);
  fs.cpSync(from, to, { recursive: true, filter: f => path.basename(f) !== 'generators.json' });
  for (const [id, was] of Object.entries(JSON.parse(fs.readFileSync(path.join(from, 'generators.json'), 'utf8')))) quick[id] = [group, was];
  engines[group] = `./fast/${group}/dotnet.js?v=` + sum(fs.readFileSync(path.join(to, 'dotnet.js')));
}

const said = ({ id, name, author, description, tags }) => ({ id, name, author, description, tags });
const generators = index.generators.flatMap(g => {
  const file = path.join(ready, 'generators', g.id + '.bin');
  if (!fs.existsSync(file)) return [];
  const data = fs.readFileSync(file);
  fs.writeFileSync(path.join(made, 'g', g.id + '.bin'), data);
  return [{ ...said(g), turn: of('generators', g.id, 'generator.json').turn || 0, build: sum(data), ...(quick[g.id]?.[1] === sum(data) ? { fast: quick[g.id][0] } : {}) }];
});
// The browser has no Brotli to unpack a .chisel with: the cells go in a file of their own, the .chisel is only downloaded.
const models = index.models.map(m => {
  const where = [], cells = [];
  const r = readChisel(fs.readFileSync(path.join(site, 'models', m.id + '.chisel')), { cells: 2_000_000, rawBytes: 256 << 20, side: 16384 }, (x, y, z, full, colour, at, colours) => {
    if (full) { where.push(x, y, z, colour); return; }
    const cell = Buffer.alloc(4096);
    for (let i = 0; i < at.length; i++) cell[at[i]] = colours[i];
    where.push(x, y, z, -1 - cells.length);
    cells.push(cell);
  });
  const head = Buffer.alloc(4);
  head.writeUInt32LE(where.length / 4);
  fs.writeFileSync(path.join(made, 'm', m.id + '.bin'), zlib.gzipSync(Buffer.concat([head, Buffer.from(Int32Array.from(where).buffer), ...cells]), { level: 9 }));
  const p = r.palette;
  return { ...said(m), turn: of('models', m.id, 'model.json').turn || 0, voxels: r.voxels, box: [...r.min, ...r.max], palette: Array.from({ length: 256 }, (_, i) => p[i * 4] << 16 | p[i * 4 + 1] << 8 | p[i * 4 + 2]) };
});
// A changed file gets a new address: browsers keep the old one for a while otherwise, and old and new parts would meet.
const stamp = { 'brotli.wasm': sum(fs.readFileSync(path.join(made, 'brotli.wasm'))), 'growth.wasm': sum(fs.readFileSync(path.join(made, 'growth.wasm'))), 'storage.wasm': sum(fs.readFileSync(path.join(made, 'storage.wasm'))) };
for (const [file, inside] of [['style.css', []], ['view.js', []], ['tags.js', []], ['brotli.js', ['./brotli.wasm']], ['compress.js', ['./brotli.js']], ['storage.js', ['./storage.wasm', './brotli.js', './compress.js']], ['growth.js', ['./growth.wasm']], ['engine.js', ['./storage.js', './growth.js']], ['app.js', ['./view.js', './tags.js', 'engine.js']], ['index.html', ['style.css', 'app.js']]]) {
  const p = path.join(made, file);
  let text = fs.readFileSync(p, 'utf8');
  for (const name of inside) {
    const parts = text.split(new RegExp(`(["'])${name.replace(/\./g, '\\.')}\\1`));
    if (parts.length !== 3) throw new Error(`${file} should name ${name} once`);
    text = parts[0] + parts[1] + name + '?v=' + stamp[path.basename(name)] + parts[1] + parts[2];
  }
  fs.writeFileSync(p, text);
  stamp[file] = crypto.createHash('sha1').update(text).digest('hex').slice(0, 8);
}
fs.writeFileSync(path.join(made, 'catalog.json'), JSON.stringify({ engines, generators, models }));
for (const f of fs.readdirSync(made)) if (fs.existsSync(path.join(site, f))) throw new Error('taken in site/: ' + f);
for (const f of fs.readdirSync(made)) fs.cpSync(path.join(made, f), path.join(site, f), { recursive: true });
fs.rmSync(made, { recursive: true, force: true });
console.log(`the page is in site/: ${generators.length} of ${index.generators.length} generators (${generators.filter(g => g.fast).length} compiled ahead), ${models.length} models`);
