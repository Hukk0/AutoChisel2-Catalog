import { View } from './view.js';
import { key, russian } from './tags.js';
const $ = s => document.querySelector(s), root = document.documentElement, L = (en, ru) => root.lang === 'ru' ? ru : en, T = o => o ? (root.lang === 'ru' && o.ru) || o.en || '' : '';
const num = n => Math.round(n).toLocaleString(root.lang === 'ru' ? 'ru-RU' : 'en-US'), el = (t, p = {}, ...k) => { const e = Object.assign(document.createElement(t), p); e.append(...k); return e; };
const OFTEN = 14;   // tags shown before the whole list is asked for
const MOST = 4398046511104;   // voxels: the largest limit there is in the game. What stops a model before is the memory
const room = () => now?.it.fast ? 4 : 2;   // GB of memory an engine can have

// ------------------------------------------------------------------ the engine in the background
class Engine {
  constructor() { this.n = 0; this.from = null; this.wait = new Map(); this.w = new Worker('engine.js', { type: 'module' }); this.w.onmessage = e => { const p = this.wait.get(e.data.n); if (e.data.progress != null) { p?.[2]?.(e.data.progress); return; } this.wait.delete(e.data.n); if (p) e.data.error ? p[1](new Error(e.data.error)) : p[0](e.data.ok); }; this.w.onerror = e => { for (const p of this.wait.values()) p[1](new Error(e.message || 'worker')); this.wait.clear(); }; }
  do(what, m = {}, progress) { return new Promise((a, b) => { this.wait.set(++this.n, [a, b, progress]); this.w.postMessage({ n: this.n, do: what, ...m }); }); }
  /** The first call starts .NET: `from` tells which one. */
  setup(from) { return this.do('setup', { from: this.from ??= from, russian: root.lang === 'ru', max: MOST }); }
  stop() { this.w.terminate(); for (const p of this.wait.values()) p[1](new Error('stopped')); this.wait.clear(); }
}
let engine = null, view = null, index = null, now = null, part = 'generators', tag = '', allTags = false;

// ------------------------------------------------------------------ list
// Two parts, as in the mod: models of the players, generators. The address keeps the part: #/models, #/generators.
const PARTS = { models: ['Models', 'Модели'], generators: ['Generators', 'Генераторы'] };
const tagName = t => (root.lang === 'ru' && russian(t)) || t, place = (p, t) => '#/' + p + (t ? '?tag=' + encodeURIComponent(t) : '');
const tagLink = (p, t, more = {}) => el('a', { className: 'tag', href: place(p, key(t)), textContent: '#' + tagName(t), ...more });
function tiles() {
  const q = $('.search input').value.toLowerCase().replaceAll('#', ' ').trim().split(/\s+/).filter(Boolean), found = {};
  for (const p in PARTS) found[p] = index[p].filter(g => q.every(w => [g.id, g.author, g.name.en, g.name.ru, g.description?.en, g.description?.ru, ...(g.tags || []).flatMap(t => [t, russian(t)])].join(' ').toLowerCase().includes(w)));
  $('.parts').replaceChildren(...Object.entries(PARTS).map(([p, t]) => { const l = el('a', { href: place(p) }, L(...t), el('span', { textContent: num(found[p].length) })); if (p === part) l.setAttribute('aria-current', 'page'); return l; }));
  tagList(found[part]);
  const show = found[part].filter(g => !tag || g.tags?.some(t => key(t) === tag)).sort((a, b) => T(a.name).localeCompare(T(b.name), root.lang));
  $('.tiles').replaceChildren(...show.map(g => el('div', { className: 'tile' }, el('img', { src: `previews/${g.id}.png`, alt: '', loading: 'lazy', width: 256, height: 256 }), el('a', { className: 'name', href: '#' + g.id, textContent: T(g.name) }), ...(part === 'models' ? [el('small', { textContent: L('By ', 'Автор: ') + g.author })] : []), el('div', { className: 'tags' }, ...(g.tags || []).map(t => tagLink(part, t))))));
  const none = $('.none'), other = part === 'models' ? 'generators' : 'models'; none.hidden = show.length > 0;
  if (!show.length) none.replaceChildren(L('Nothing found here. ', 'Здесь ничего не нашлось. '), ...(tag && found[part].length ? [el('a', { href: place(part), textContent: L('Search all tags', 'Искать по всем тегам') })] : found[other].length ? [el('a', { href: place(other), textContent: L('In the other part: ', 'В другом разделе: ') + num(found[other].length) })] : [L('Try another word.', 'Попробуйте другое слово.')]));
}
/** The tags of what is found, the most used first; the whole list in the order of the alphabet. */
function tagList(items) {
  const count = new Map(); for (const g of items) for (const t of new Set((g.tags || []).map(key))) count.set(t, (count.get(t) || 0) + 1);
  if (tag && !count.has(tag)) count.set(tag, 0);
  const abc = (a, b) => tagName(a).localeCompare(tagName(b), root.lang), often = [...count.keys()].sort((a, b) => count.get(b) - count.get(a) || abc(a, b)), few = often.length <= OFTEN + 3;
  let list = few ? often : allTags ? [...often].sort(abc) : often.slice(0, OFTEN); if (tag && !list.includes(tag)) list = [tag, ...list];
  const chip = (t, text, n) => { const l = el('a', { href: place(part, t) }, text, ...(n === undefined ? [] : [el('span', { textContent: num(n) })])); if (t === tag) l.setAttribute('aria-current', 'true'); return l; };
  $('.chips').hidden = !count.size; $('.chips').classList.toggle('all', allTags && !few);
  const more = few ? [] : [el('button', { type: 'button', textContent: allTags ? L('Fewer tags', 'Свернуть теги') : L('All tags: ', 'Все теги: ') + num(count.size), onclick: () => { allTags = !allTags; tiles(); } })], chips = list.map(t => chip(t, '#' + tagName(t), count.get(t)));
  $('.chips').replaceChildren(chip('', L('All', 'Все')), ...(allTags ? [...more, ...chips] : [...chips, ...more]));
}
function words() {
  document.title = L('Auto Chisel 2: catalog', 'Auto Chisel 2: каталог');
  document.querySelectorAll('.lang button').forEach(b => b.setAttribute('aria-pressed', b.dataset.l === root.lang));
  const q = $('.search input'); q.placeholder = L('Search the catalog', 'Поиск по каталогу'); q.setAttribute('aria-label', q.placeholder);
  $('.guide').textContent = L('Guide', 'Руководство'); $('.guide').href = 'https://hukk0.github.io/AutoChisel2/?lang=' + root.lang;
  $('#list h1').textContent = L('Catalog', 'Каталог');
  $('#list .lead').textContent = part === 'models' ? L('Ready models by players. Turn one around and download it for the game.', 'Готовые модели игроков. Покрутите и скачайте для игры.') : L('Pick a generator, turn it, change its settings and download the model for the game. Everything is worked out on your computer.', 'Выберите генератор, покрутите, поменяйте параметры и скачайте готовую модель для игры. Всё считается на вашем компьютере.');
  $('.back').textContent = '← ' + L(...PARTS[part]); $('.back').href = place(part, tag); $('.cutbtn').textContent = L('Slice', 'Срез'); $('.home').textContent = L('Reset view', 'Сбросить вид'); $('.get').textContent = L('Download .chisel', 'Скачать .chisel');
  $('canvas').setAttribute('aria-label', L('3D preview. Drag to turn, right button to move, wheel to zoom.', '3D-просмотр. Тяните, чтобы вращать, правой кнопкой двигать, колесом менять масштаб.'));
}

// ------------------------------------------------------------------ one model
function say(text, busy = false, button = null) { const m = $('.msg'); m.hidden = !text; m.classList.toggle('busy', busy); m.replaceChildren(el('span', { textContent: text || '' }), ...(button ? [button] : [])); }
const same = o => now === o;

function address() {
  const parts = now.params ? now.params.filter(p => now.values[p.id] !== p.value).map(p => encodeURIComponent(p.id) + '=' + encodeURIComponent(now.values[p.id])) : [];
  history.replaceState(null, '', '#' + now.id + (parts.length ? '?' + parts.join('&') : ''));
}

function row(p) {
  const v = now.values[p.id], set = x => { now.values[p.id] = x; wrap.classList.toggle('changed', x !== p.value); now.reset.disabled = false; address(); run(); };
  let wrap;
  if (p.type === 'Checkbox') { wrap = el('label', { className: 'check' }, el('input', { type: 'checkbox', checked: v, onchange: e => set(e.target.checked) }), el('span', { textContent: p.label })); }
  else {
    const head = el('span', { className: 't' }, el('span', { textContent: p.label }));
    wrap = el('label', {}, head);
    if (p.type === 'Slider') {
      const n = el('input', { type: 'number', min: p.min, max: p.max, value: v }), r = el('input', { type: 'range', min: p.min, max: p.max, value: v });
      const put = x => { x = Math.max(p.min, Math.min(p.max, Math.round(+x || 0))); r.value = x; if (document.activeElement !== n) n.value = x; if (x !== now.values[p.id]) set(x); };
      n.setAttribute('aria-label', p.label); r.oninput = () => { n.value = r.value; put(r.value); }; n.oninput = () => n.value !== '' && +n.value >= p.min && put(n.value); n.onblur = () => n.value = now.values[p.id];
      head.append(n); wrap.append(r);
    } else if (p.type === 'Dropdown') { const s = el('select', { onchange: () => set(s.value) }, ...p.values.map((x, i) => el('option', { value: x, textContent: p.labels[i] ?? x, selected: x === v }))); wrap.append(s); }
    else wrap.append(el('input', { type: 'text', value: v, maxLength: p.maxLength || 256, placeholder: p.placeholder || '', oninput: e => set(e.target.value) }));
  }
  wrap.classList.toggle('changed', v !== p.value);
  return wrap;
}
function form() {
  const f = $('.params'); f.onsubmit = e => e.preventDefault();
  now.reset = el('button', { type: 'button', className: 'btn', textContent: L('Reset settings', 'Сбросить параметры'), disabled: !now.params.some(p => now.values[p.id] !== p.value), onclick: () => { for (const p of now.params) now.values[p.id] = p.value; form(); address(); run(); } });
  f.replaceChildren(...now.params.map(row), now.reset);
}

let timer = 0, running = false, again = false, began = 0;
function run() { if (now.saving) { now.saving = false; restart(now)?.catch(() => {}); } $('.get').disabled = true; clearTimeout(timer); timer = setTimeout(go, 140); }
async function go() {
  // A long work is dropped when a setting changes, a short one is let finish.
  if (running) { again = true; if (now.params && performance.now() - began > 1500) { began = Infinity; $('.get').disabled = true; restart(now)?.catch(() => { }); } return; }
  running = true; const me = now, from = began = performance.now(); let slow = setTimeout(() => { if (!same(me)) return; say(L('Working it out…', 'Считаю…'), true, el('button', { type: 'button', className: 'btn', textContent: L('Stop', 'Остановить'), onclick: stop })); slow = setInterval(() => { const s = Math.round((performance.now() - from) / 1000), t = $('.msg.busy span'); if (t && s > 2 && same(me)) t.textContent = L('Working it out… ', 'Считаю… ') + s + L(' s', ' с'); }, 1000); }, 350);
  try {
    await boot; if (!same(me)) return;
    if (me.params) await engine.do('set', { values: me.values });
    const info = me.params ? await engine.do('run') : me.info;
    if (!same(me)) return;
    if (info.error) { $('.get').disabled = true; say(info.error); return; }
    if (info.empty) { view.clear(); $('.get').disabled = true; say(L('Nothing is left of the model with these settings.', 'С такими параметрами от модели ничего не остаётся.')); return; }
    const whole = !me.info || me.fresh; const old = me.cut && me.info && !whole ? me.cut.map((v, i) => { const b = me.info.box, a = i % 3; return (v - b[a]) / Math.max(1, b[a + 3] - b[a]); }) : null; me.info = info; me.fresh = me.lost = false; me.cut = [...info.box]; if (old) old.forEach((f, i) => { const b = info.box, a = i % 3; me.cut[i] = Math.round(b[a] + f * (b[a + 3] - b[a])); });
    const m = await engine.do('mesh', { cut: me.cut.some((v, i) => v !== info.box[i]) ? me.cut : null }); if (!same(me)) return;
    view.box = info.box; view.palette(info.palette); if (whole) view.home(view.turn); else view.resized(); view.mesh(m); $('.ghost').hidden = true; $('.get').disabled = false; say('');
    facts(); cuts();
  } catch (e) { if (same(me) && e.message !== 'stopped') { forget(); say(full(e) ? tooBig() : L('Something went wrong: ', 'Не получилось: ') + e.message); await restart(me); } }
  finally { clearTimeout(slow); clearInterval(slow); running = false; if (again) { again = false; go(); } }
}
/** The browser says it in many ways; the engine is of no use after that. */
const full = e => /memory|unreachable|out of bounds|terminated|alloc|array length|maximum size/i.test(e.message);
const tooBig = () => L(`Not enough memory: the engine can use up to ${room()} GB, and less may be available. Make it smaller here, or make it in the game.`, `Не хватило памяти: движку доступно до ${room()} ГБ, иногда меньше. Сделайте её поменьше или постройте в игре.`);
/** The model is gone from the engine: nothing to download or to cut. */
function forget() { $('.get').disabled = true; $('.facts').textContent = ''; view.clear(); if (now) now.fresh = now.lost = true; }
let boot = null;   // a new engine getting ready
function restart(me) { engine.stop(); engine = new Engine(); return boot = me.params ? (async () => { await engine.setup(me.from); if (same(me)) await engine.do('load', me.file); })() : null; }
async function stop() { clearTimeout(timer); const me = now; again = false; forget(); await restart(me); say(L('Stopped. Change a setting to try again.', 'Остановлено. Измените параметр, чтобы посчитать снова.')); }
function facts() { const b = now.info.box, s = [b[3] - b[0] + 1, b[4] - b[1] + 1, b[5] - b[2] + 1]; $('.facts').textContent = s.map(x => num(Math.ceil(x / 16))).join(' × ') + L(' blocks', ' блоков') + ' · ' + num(now.info.voxels) + L(' voxels', ' вокселей') + (now.info.level ? L(' · simplified view', ' · просмотр упрощён') : ''); $('.facts').title = now.info.level ? L('The model is too large to show every voxel. The file has all of them.', 'Модель слишком большая, чтобы показать каждый воксель. В файле они все.') : ''; }

// Slice: only the picture changes, the model stays whole.
async function cut() {
  const me = now;
  if (!me?.info || me.lost) return;
  if (me.cutting) { me.cutAgain = true; return; }
  me.cutting = true;
  if (me.cutError?.parentNode === $('.msg')) say('');
  me.cutError = null;
  // Keep a single indicator while dragging. Only clear our own status message.
  let indicator;
  const slow = setTimeout(() => {
    if (!same(me) || me.lost || running || me.saving || !$('.msg').hidden) return;
    say(L('Updating slice…', 'Обновляю срез…'), true);
    indicator = $('.msg').firstChild;
  }, 250);
  try {
    do {
      me.cutAgain = false;
      const b = me.info.box, c = me.cut || b;
      const m = await engine.do('mesh', { cut: c.some((v, i) => v !== b[i]) ? c : null });
      if (!same(me) || me.lost) return;
      view.mesh(m);
    } while (me.cutAgain);
  } catch (e) {
    if (same(me) && !me.lost && !running && !me.saving && e.message !== 'stopped' && ($('.msg').hidden || indicator?.parentNode === $('.msg'))) {
      say(L('Could not update the slice. ', 'Не удалось обновить срез. ') + e.message);
      me.cutError = $('.msg').firstChild;
    }
  } finally {
    clearTimeout(slow);
    me.cutting = false;
    if (indicator?.parentNode === $('.msg')) say('');
  }
}
function cuts() {
  const b = now.info.box, c = now.cut;
  $('.cutbox').replaceChildren(...['X', 'Y', 'Z'].map((n, a) => {
    const lo = el('input', { type: 'range', min: b[a], max: b[a + 3], value: c[a] }), hi = el('input', { type: 'range', min: b[a], max: b[a + 3], value: c[a + 3] }), box = el('div', {}, lo, hi);
    const show = () => { const w = Math.max(1, b[a + 3] - b[a]); box.style.setProperty('--a', (now.cut[a] - b[a]) / w * 100 + '%'); box.style.setProperty('--b', (now.cut[a + 3] - b[a]) / w * 100 + '%'); };
    lo.setAttribute('aria-label', n + ' ' + L('from', 'от')); hi.setAttribute('aria-label', n + ' ' + L('to', 'до'));
    lo.oninput = () => { lo.value = Math.min(+lo.value, +hi.value); now.cut[a] = +lo.value; show(); cut(); }; hi.oninput = () => { hi.value = Math.max(+lo.value, +hi.value); now.cut[a + 3] = +hi.value; show(); cut(); }; show();
    return el('div', { className: 'two' }, n, box);
  }));
}

function itemTags() { $('#one .tags').replaceChildren(...(now.it.tags || []).map(t => tagLink(part, t))); }
async function open(id, query) {
  const g = index.generators.find(x => x.id === id), m = index.models.find(x => x.id === id), it = g || m; if (!it) { location.hash = ''; return; }
  const its = g ? 'generators' : 'models'; if (its !== part) tag = ''; part = its; words();
  const me = now = { id, it, fresh: true };
  $('#list').hidden = true; $('#one').hidden = false; scrollTo(0, 0); $('#one').classList.toggle('plain', !g);
  $('#one h1').textContent = T(it.name); $('.about').textContent = T(it.description) || (m ? L('By ', 'Автор: ') + it.author : ''); itemTags(); $('.params').replaceChildren(); $('.facts').textContent = ''; $('.get').disabled = true; $('.cutbox').hidden = true; $('.cutbtn').setAttribute('aria-expanded', 'false');
  try { view ||= new View($('canvas')); } catch { say(L('This browser cannot show 3D (WebGL 2 is needed).', 'Этот браузер не умеет показывать 3D (нужен WebGL 2).')); return; }
  view.clear(); view.turn = it.turn ?? (g ? 180 : 0); const ghost = $('.ghost'); ghost.src = `previews/${id}.png`; ghost.hidden = false; say(L('Loading…', 'Загружаю…'), true);
  try {
    if (running) { engine.stop(); engine = null; running = false; }
    boot = null;
    if (g) me.from = index.engines[g.fast || 'plain'];
    if (g && engine?.from && engine.from !== me.from) { engine.stop(); engine = null; }
    if (!engine) engine = new Engine();
    if (g) {
      await engine.setup(me.from); if (!same(me)) return;
      me.file = g.fast ? { built: id } : { url: `g/${id}.bin?${g.build}` }; const d = await engine.do('load', me.file); if (!same(me)) return;
      me.params = d.params; me.values = Object.fromEntries(d.params.map(p => [p.id, p.value]));
      for (const [k, v] of new URLSearchParams(query)) { const p = d.params.find(x => x.id === k); if (!p) continue; if (p.type === 'Checkbox') me.values[k] = v === 'true'; else if (p.type === 'Slider') me.values[k] = Math.max(p.min, Math.min(p.max, parseInt(v) || 0)); else if (p.type !== 'Dropdown' || p.values.includes(v)) me.values[k] = v; }
      form();
    } else { await engine.do('model', { url: `m/${id}.bin` }); if (!same(me)) return; me.info = m; me.fresh = true; }
    await go();
  } catch (e) { if (same(me) && e.message !== 'stopped') say(L('Could not load: ', 'Не удалось загрузить: ') + e.message); }
}
async function download() {
  const me = now, b = $('.get'); b.disabled = true; me.saving = !!me.params;
  const show = percent => { if (same(me) && !running) say(L('Making the file…', 'Готовлю файл…') + (percent ? ' ' + percent + '%' : ''), true); };
  const slow = setTimeout(() => show(0), 350), quiet = () => { clearTimeout(slow); if (same(me) && !running && $('.msg').classList.contains('busy')) say(''); };
  try {
    const name = me.params ? [me.id, me.values.kind].filter(Boolean).join('-').toLowerCase().replace(/[^a-z0-9-]+/g, '_') : me.id;
    const data = me.params ? await engine.do('chisel', {}, p => { clearTimeout(slow); show(p); }) : await (await fetch(`models/${me.id}.chisel`)).arrayBuffer(); me.saving = false; quiet(); if (!same(me)) return;
    const a = el('a', { href: URL.createObjectURL(data instanceof Blob ? data : new Blob([data], { type: 'application/octet-stream' })), download: name + '.chisel' }); document.body.append(a); a.click(); a.remove(); setTimeout(() => URL.revokeObjectURL(a.href), 60000);
    let seen; try { seen = localStorage.getItem('how'); localStorage.setItem('how', '1'); } catch { }
    if (!seen) { $('.how h2').textContent = L('The model is downloaded', 'Модель скачана'); $('.how p').textContent = L('In the game press Shift + Z, then the folder button next to the gear on the Models tab, and put the file into the folder that opens. The model appears in the list.', 'В игре нажмите Shift + Z, на вкладке «Модели» нажмите кнопку с папкой рядом с шестерёнкой и положите файл в открывшуюся папку. Модель появится в списке.'); $('.how button').textContent = L('Got it', 'Понятно'); $('.how').showModal(); }
  } catch (e) {
    clearTimeout(slow); if (!same(me) || e.message === 'stopped') return; me.saving = false;
    say(full(e) ? L(`Not enough memory for the file: the browser could not finish exporting this model. Make the model smaller here, or make it in the game.`, `На файл не хватило памяти: браузеру не удалось завершить экспорт. Сделайте модель поменьше или постройте её в игре.`) : L('Could not make the file: ', 'Не удалось сделать файл: ') + e.message);
    if (me.params) { me.lost = true; await restart(me); return; }   // (the button stays off until the model is made again)
  }
  b.disabled = !same(me) ? $('.get').disabled : false;
}
function route() { const [id, q] = location.hash.slice(1).split('?'); if (now?.saving && id !== now.id) { engine.stop(); engine = null; boot = null; } if (id && id[0] !== '/') { if (now?.id !== id) { clearTimeout(timer); again = false; open(id, q); } } else { clearTimeout(timer); now = null; if (running) { engine.stop(); engine = null; running = again = false; } if (id && PARTS[id.slice(1)]) part = id.slice(1); tag = key(new URLSearchParams(q || '').get('tag') || ''); words(); tiles(); $('#one').hidden = true; $('#list').hidden = false; } }

$('.get').onclick = download; $('.home').onclick = () => view.home(view.turn); $('.cutbtn').onclick = e => { const b = $('.cutbox'); b.hidden = !b.hidden; e.currentTarget.setAttribute('aria-expanded', !b.hidden); };
$('.search input').oninput = () => { if (now) { history.pushState(null, '', place(part)); route(); } else tiles(); };
document.querySelectorAll('.lang button').forEach(b => b.onclick = async () => {
  root.lang = b.dataset.l; try { localStorage.setItem('lang', root.lang); } catch { } words(); tiles();
  if (now) { const me = now; $('#one h1').textContent = T(me.it.name); $('.about').textContent = T(me.it.description) || $('.about').textContent; itemTags(); if (me.info) facts(); if (me.params) { await engine.setup(me.from); const d = await engine.do('describe'); if (same(me)) { d.params.forEach((p, i) => { me.params[i].label = p.label; me.params[i].labels = p.labels; me.params[i].placeholder = p.placeholder; }); form(); } } }
});
index = await (await fetch('catalog.json', { cache: 'no-cache' })).json(); words(); addEventListener('hashchange', route); route(); tiles();
