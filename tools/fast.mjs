// node tools/fast.mjs <dotnet with the wasm-tools workload> [group..]   compiles the generators ahead into web/ready/fast: three to six times
// as quick as on the plain engine. Not needed to publish: a generator that is new or changed since runs on the plain engine meanwhile.
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import crypto from 'node:crypto';
import { spawn } from 'node:child_process';

const [dotnet, ...only] = process.argv.slice(2), root = path.resolve(import.meta.dirname, '..'), ready = path.join(root, 'web/ready'), fast = path.join(ready, 'fast');
if (!dotnet || !fs.existsSync(dotnet)) throw new Error('node tools/fast.mjs <path to dotnet> [group..]');
const groups = JSON.parse(fs.readFileSync(path.join(root, 'web/fast/groups.json'), 'utf8')), named = new Set(Object.values(groups).flat());
const all = fs.readdirSync(path.join(ready, 'generators')).filter(f => f.endsWith('.bin')).map(f => f.slice(0, -4));
for (const id of named) if (!all.includes(id)) throw new Error('groups.json: there is no ' + id);
groups.things.push(...all.filter(id => !named.has(id)));

async function build(group) {
  // (short names: the tools do not like long paths)
  const work = fs.mkdtempSync(path.join(os.tmpdir(), 'fast-')), ids = groups[group], sums = {};
  try {
    fs.mkdirSync(path.join(work, 'g'));
    fs.copyFileSync(path.join(root, 'web/fast/Fast.csproj'), path.join(work, 'Fast.csproj'));
    for (const id of ids) {
      const data = fs.readFileSync(path.join(ready, 'generators', id + '.bin'));
      fs.writeFileSync(path.join(work, 'g', id + '.dll'), data);
      sums[id] = crypto.createHash('sha1').update(data).digest('hex').slice(0, 8);
    }
    const from = Date.now(), args = ['publish', 'Fast.csproj', '-c', 'Release', '-o', 'out', '-p:Generators=' + path.join(work, 'g'), '-p:Core=' + path.join(ready, 'AutoChisel.dll'), '-p:Program=' + path.join(root, 'web/engine/Program.cs')];
    const log = await new Promise((ok, bad) => {
      const p = spawn(dotnet, args, { cwd: work, env: { ...process.env, DOTNET_ROOT: path.dirname(dotnet), DOTNET_MULTILEVEL_LOOKUP: '0', DOTNET_CLI_TELEMETRY_OPTOUT: '1', DOTNET_CLI_UI_LANGUAGE: 'en', MSBUILDDISABLENODEREUSE: '1' } });
      let text = '';
      p.stdout.on('data', d => text += d);
      p.stderr.on('data', d => text += d);
      p.on('close', code => code ? bad(new Error(group + ':\n' + (text.match(/.*\berror\b.*/g) || [text.slice(-2000)]).slice(0, 5).join('\n'))) : ok(text));
    });
    // The generators stay in it: code they share with .NET is tied to them, and the engine does not start without them.
    const made = path.join(work, 'out/wwwroot/_framework');
    const to = path.join(fast, group);
    fs.rmSync(to, { recursive: true, force: true });
    fs.cpSync(made, to, { recursive: true });
    fs.writeFileSync(path.join(to, 'generators.json'), JSON.stringify(sums, null, 1) + '\n');
    console.log(`${group}: ${ids.length} generators, ${Math.round((Date.now() - from) / 1000)} s`);
  } finally { fs.rmSync(work, { recursive: true, force: true }); }
}
fs.mkdirSync(fast, { recursive: true });
const done = await Promise.allSettled((only.length ? only : Object.keys(groups)).map(build));
for (const d of done) if (d.status === 'rejected') { console.error(d.reason.message); process.exitCode = 1; }
