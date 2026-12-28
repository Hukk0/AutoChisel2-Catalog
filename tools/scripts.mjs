// node tools/scripts.mjs   compiles the generators whose generator.cs has changed into web/ready/generators (the .NET SDK is needed only then)
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import crypto from 'node:crypto';
import { spawn, execFileSync } from 'node:child_process';

const root = path.resolve(import.meta.dirname, '..'), out = path.join(root, 'web/ready/generators'), stamps = path.join(out, 'stamps.json');
const was = fs.existsSync(stamps) ? JSON.parse(fs.readFileSync(stamps, 'utf8')) : {}, now = {}, jobs = [];
for (const id of fs.readdirSync(path.join(root, 'generators'))) {
  const src = path.join(root, 'generators', id, 'generator.cs'), dll = path.join(out, id + '.bin');
  if (!fs.existsSync(src)) continue;
  // Line ends differ between a checkout on Windows and one on Linux.
  now[id] = crypto.createHash('sha1').update(fs.readFileSync(src, 'utf8').replace(/\r\n/g, '\n')).digest('hex');
  if (was[id] !== now[id] || !fs.existsSync(dll)) jobs.push([id, src, dll]);
}
for (const f of fs.readdirSync(out)) if (f.endsWith('.bin') && !now[f.slice(0, -4)]) fs.unlinkSync(path.join(out, f));
let bad = 0;
if (jobs.length) {
  const newest = list => list.filter(v => v.startsWith('10.')).sort((a, b) => a.localeCompare(b, 'en', { numeric: true })).pop();
  const sdks = Object.fromEntries(execFileSync('dotnet', ['--list-sdks'], { encoding: 'utf8' }).trim().split(/\r?\n/).map(l => l.match(/^(\S+) \[(.+)\]/).slice(1)));
  const sdk = newest(Object.keys(sdks));
  if (!sdk) throw new Error('.NET SDK 10 is needed, there is ' + Object.keys(sdks).join(', '));
  const packs = path.join(path.dirname(sdks[sdk]), 'packs/Microsoft.NETCore.App.Ref'), ref = path.join(packs, newest(fs.readdirSync(packs)), 'ref/net10.0');
  // Nothing else is there for a generator: no files, no network, no page.
  const refs = [path.join(root, 'web/ready/AutoChisel.dll'), ...['System.Runtime', 'System.Collections', 'System.Linq', 'System.Console', 'System.Memory', 'System.Threading', 'System.Threading.Tasks.Parallel'].map(n => path.join(ref, n + '.dll'))].map(r => '-r:' + r);
  const one = ([id, src, dll]) => new Promise(done => {
    const p = spawn('dotnet', [path.join(sdks[sdk], sdk, 'Roslyn/bincore/csc.dll'), '-nologo', '-noconfig', '-target:library', '-optimize+', '-unsafe', '-debug-', '-deterministic+', '-langversion:latest', '-define:AUTOCHISEL_WEB', '-nullable:disable', '-warn:0', '-out:' + dll, ...refs, src]);
    let text = '';
    p.stdout.on('data', d => text += d);
    p.on('close', code => {
      if (code) { bad++; delete now[id]; fs.rmSync(dll, { force: true }); console.error((process.env.GITHUB_ACTIONS ? '::warning::' : '') + `${id} is not on the page: ${text.split('\n')[0]}`); }
      done();
    });
  });
  await Promise.all(Array.from({ length: Math.max(2, os.cpus().length >> 1) }, async () => { while (jobs.length) await one(jobs.shift()); }));
}
const before = Object.keys(was).filter(id => was[id] === now[id]).length;
fs.writeFileSync(stamps, JSON.stringify(Object.fromEntries(Object.entries(now).sort()), null, 1) + '\n');
console.log(`${Object.keys(now).length} generators for the page, ${Object.keys(now).length - before} compiled now, ${bad} failed`);
