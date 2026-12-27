// Takes a model or a generator from the mod and opens a pull request with it. .github/workflows/catalog.yml checks it
// there and publishes a model by itself; a generator waits for the owner.
//
// POST /models, Content-Type: application/octet-stream
//   int32 LE  length of the JSON
//   JSON      { name, author, description?, tags?, turn?, rights: true }, UTF-8
//   the rest  the .chisel file
// POST /generators, the same with the script before the example of what it makes:
//   int32 LE  length of the JSON, JSON
//   int32 LE  length of the script, the script (C#, UTF-8)
//   the rest  the .chisel file of the example
// Answer: { ok: true, id } or { ok: false, error, field? }
//   error: closed, method, type, size, json, meta, rights, format, busy, full, sent, there, github
import { Buffer } from 'node:buffer';
import { checkMeta, MetaError } from '../../tools/meta.mjs';

const MAX_MODEL = 2 << 20;    // 10 ms of processor time on the free plan
const MAX_JSON = 8 << 10;
const MAX_SCRIPT = 256 << 10;
const MAX_GENERATORS = 20;   // generators waiting for the owner; the models have the rest of MAX_WAITING
const MAX_WAITING = 50;       // pull requests that did not get through
const MAX_DAY = 60;           // models in 24 hours, from everyone together: nobody looks at them before they are published
const WHO = { name: 'Auto Chisel 2 catalog', email: '66970843+Hukk0@users.noreply.github.com' };

const answer = (status, body) => Response.json(body, { status, headers: { 'Cache-Control': 'no-store' } });

class Refusal extends Error {
  constructor(status, error, field) {
    super(error);
    this.status = status;
    this.field = field;
  }
}

export default {
  async fetch(request, env) {
    try {
      const { pathname } = new URL(request.url);
      const open = env.UPLOADS === 'on' && !!env.GITHUB_TOKEN;
      if (pathname === '/' && request.method === 'GET') return answer(200, { ok: true, open, maxBytes: MAX_MODEL });
      if (pathname !== '/models' && pathname !== '/generators') throw new Refusal(404, 'method');
      if (request.method !== 'POST') throw new Refusal(405, 'method');
      if (!open) throw new Refusal(503, 'closed');
      return answer(200, { ok: true, id: await take(request, env, pathname === '/generators') });
    } catch (e) {
      if (e instanceof Refusal) return answer(e.status, { ok: false, error: e.message, field: e.field });
      console.error(e.message);
      return answer(502, { ok: false, error: 'github' });
    }
  },
};

async function take(request, env, generator) {
  // This type can't be sent by a page of another site without asking first, and nobody answers that question.
  if (request.headers.get('Content-Type') !== 'application/octet-stream') throw new Refusal(415, 'type');
  const length = Number(request.headers.get('Content-Length'));
  if (!(length > 4) || length > 4 + MAX_JSON + MAX_MODEL + (generator ? 4 + MAX_SCRIPT : 0)) throw new Refusal(413, 'size');
  if (!(await env.LIMIT.limit({ key: network(request.headers.get('CF-Connecting-IP') ?? '') })).success) throw new Refusal(429, 'busy');

  const body = Buffer.from(await request.arrayBuffer());
  if (body.length <= 4) throw new Refusal(413, 'size');
  const jsonLength = body.readInt32LE(0);
  if (jsonLength < 2 || jsonLength > MAX_JSON || 4 + jsonLength > body.length) throw new Refusal(400, 'json');
  const { meta, rights } = readMeta(body.subarray(4, 4 + jsonLength));
  if (rights !== true) throw new Refusal(400, 'rights');
  let model = body.subarray(4 + jsonLength);
  let script;
  if (generator) {
    const n = model.length > 4 ? model.readInt32LE(0) : 0;
    if (n < 1 || 4 + n > model.length) throw new Refusal(400, 'format');
    if (n > MAX_SCRIPT) throw new Refusal(413, 'size');
    script = model.subarray(4, 4 + n);
    model = model.subarray(4 + n);
    if (!script.includes('IShapeGenerator')) throw new Refusal(400, 'format');
  }
  if (model.length > MAX_MODEL) throw new Refusal(413, 'size');
  // Only the start is looked at here; the whole file is checked by tools/build.mjs in the pull request.
  if (model.length < 1080) throw new Refusal(400, 'format');
  // "ACM1" is the same layout from the oldest versions of the mod, which can't be read since 1.3.0.
  if (model.toString('latin1', 0, 4) === 'ACM1') model.write('CHSL', 0, 'latin1');
  if (model.toString('latin1', 0, 4) !== 'CHSL') throw new Refusal(400, 'format');

  const sha = Buffer.from(await crypto.subtle.digest('SHA-256', script ?? model)).toString('hex');
  const id = slug(meta.name.en) + '-' + sha.slice(0, 6);
  const branch = 'upload/' + (generator ? 'gen-' : '') + sha.slice(0, 24);
  const github = (method, path, data, missing) => call(env, method, path, data, missing);

  const dayAgo = new Date(Date.now() - 24 * 3600 * 1000).toISOString().slice(0, 19) + 'Z';
  const [waiting, today, sent, main, there, scripts] = await Promise.all([
    github('GET', `/pulls?state=open&per_page=1&page=${MAX_WAITING}`),
    github('GET', `/commits?sha=main&since=${dayAgo}&per_page=1&page=${MAX_DAY}`),
    github('GET', `/git/ref/heads/${branch}`, undefined, true),
    github('GET', '/git/ref/heads/main'),
    published(env, sha),
    generator ? github('GET', '/git/matching-refs/heads/upload/gen-') : [],
  ]);
  if (there) throw new Refusal(409, 'there');
  if (sent) throw new Refusal(409, 'sent');
  if (waiting.length || today.length || scripts.length >= MAX_GENERATORS) throw new Refusal(503, 'full');

  const json = JSON.stringify({ ...meta, added: new Date().toISOString().slice(0, 10) }, null, 2) + '\n';
  const parent = main.object.sha;
  const [blob, code, base] = await Promise.all([
    github('POST', '/git/blobs', { encoding: 'base64', content: model.toString('base64') }),
    script && github('POST', '/git/blobs', { encoding: 'base64', content: script.toString('base64') }),
    github('GET', `/git/commits/${parent}`),
  ]);
  const file = (name, what) => ({ path: `${generator ? 'generators' : 'models'}/${id}/${name}`, mode: '100644', type: 'blob', ...what });
  const tree = await github('POST', '/git/trees', {
    base_tree: base.tree.sha,
    tree: generator
      ? [file('generator.json', { content: json }), file('generator.cs', { sha: code.sha }), file('example.chisel', { sha: blob.sha })]
      : [file('model.json', { content: json }), file('model.chisel', { sha: blob.sha })],
  });
  const commit = await github('POST', '/git/commits', { message: `Add ${id}`, tree: tree.sha, parents: [parent], author: WHO, committer: WHO });
  await github('POST', '/git/refs', { ref: 'refs/heads/' + branch, sha: commit.sha });
  try {
    // The sender's words stand only inside the code block: no links, no mentions. They have no line breaks, so they can't end it.
    await github('POST', '/pulls', {
      title: `${generator ? 'Generator' : 'Model'}: ${id}`, head: branch, base: 'main', maintainer_can_modify: false,
      body: 'Sent from the mod. ' + (generator ? 'It waits for the owner: a generator is a program, read it before merging.' : 'It is merged by itself when the check passes.') + '\n\n~~~~json\n' + json + '~~~~\n',
    });
  } catch (e) {
    await github('DELETE', `/git/refs/heads/${branch}`, undefined, true);   // or the next try would be told it was sent
    throw e;
  }
  return id;
}

function readMeta(bytes) {
  let said;
  try {
    said = JSON.parse(new TextDecoder('utf-8', { fatal: true }).decode(bytes));
  } catch {
    throw new Refusal(400, 'json');
  }
  if (!said || typeof said !== 'object' || Array.isArray(said) || 'added' in said) throw new Refusal(400, 'json');
  const { rights, ...rest } = said;
  try {
    return { meta: checkMeta(rest), rights };
  } catch (e) {
    if (e instanceof MetaError) throw new Refusal(400, 'meta', e.field);
    throw e;
  }
}

/** The same file is in the published list. When the list can't be read, the check of the pull request finds it. */
async function published(env, sha) {
  try {
    const r = await fetch(env.SITE + 'index.json', { headers: { 'User-Agent': 'AutoChisel2-Catalog' } });
    return r.ok && (await r.text()).includes(sha);
  } catch {
    return false;
  }
}

async function call(env, method, path, data, missing) {
  const r = await fetch(`${env.GITHUB_API ?? 'https://api.github.com'}/repos/${env.REPO}${path}`, {
    method,
    headers: {
      Authorization: 'Bearer ' + env.GITHUB_TOKEN,
      Accept: 'application/vnd.github+json',
      'X-GitHub-Api-Version': '2022-11-28',
      'User-Agent': 'AutoChisel2-Catalog',
    },
    body: data && JSON.stringify(data),
  });
  if (missing && r.status === 404) return null;
  if (!r.ok) throw new Error(`GitHub ${method} ${path.split('?')[0]}: ${r.status}`);
  return r.status === 204 ? null : r.json();
}

/** One home network: an IPv6 one has 2^64 addresses. */
function network(ip) {
  if (!ip.includes(':')) return ip;
  const [head, tail] = ip.split('::');
  const a = head ? head.split(':') : [];
  if (tail !== undefined) while (a.length < 4) a.push('0');
  return a.slice(0, 4).join(':');
}

const RU = { а: 'a', б: 'b', в: 'v', г: 'g', д: 'd', е: 'e', ё: 'e', ж: 'zh', з: 'z', и: 'i', й: 'y', к: 'k', л: 'l', м: 'm', н: 'n', о: 'o', п: 'p', р: 'r', с: 's', т: 't', у: 'u', ф: 'f', х: 'h', ц: 'ts', ч: 'ch', ш: 'sh', щ: 'sch', ъ: '', ы: 'y', ь: '', э: 'e', ю: 'yu', я: 'ya' };

function slug(name) {
  const latin = name.toLowerCase().replace(/[а-яё]/g, c => RU[c]).normalize('NFKD').replace(/\p{M}/gu, '');
  return latin.replace(/[^a-z0-9]+/g, '-').slice(0, 40).replace(/^-+|-+$/g, '') || 'model';
}
