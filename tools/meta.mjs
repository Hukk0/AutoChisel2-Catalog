// What model.json may say. Used by tools/build.mjs and by the Worker that takes models from the mod.
export const FIELDS = ['name', 'author', 'description', 'tags', 'added', 'turn'];

/** An error of one field: `field` tells which. */
export class MetaError extends Error {
  constructor(field, message) {
    super(message);
    this.field = field;
  }
}

/** A line of text; with `both` also { "en": …, "ru": … }. Returns { en, ru } or the string. */
function text(field, value, what, max, both) {
  const one = v => {
    if (typeof v !== 'string' || !v.trim()) throw new MetaError(field, `${what} is missing`);
    if (v.length > max) throw new MetaError(field, `${what} is longer than ${max} characters`);
    if (/[\p{Cc}\p{Cf}\p{Cs}\p{Zl}\p{Zp}]/u.test(v)) throw new MetaError(field, `${what} has invisible characters`);
    return v.trim();
  };
  if (!both) return one(value);
  if (typeof value === 'string') return { en: one(value) };
  if (!value || typeof value !== 'object') throw new MetaError(field, `${what} is missing`);
  const r = { en: one(value.en) };
  if (value.ru !== undefined) r.ru = one(value.ru);
  return r;
}

/** Checks everything but the date. Returns { name, author, description, tags, turn }, absent fields left out. */
export function checkMeta(m) {
  if (!m || typeof m !== 'object' || Array.isArray(m)) throw new MetaError('json', 'model.json is not an object');
  const unknown = Object.keys(m).filter(k => !FIELDS.includes(k));
  if (unknown.length) throw new MetaError('json', 'unknown fields in model.json: ' + unknown.join(', '));
  const r = { name: text('name', m.name, 'name', 60, true), author: text('author', m.author, 'author', 40) };
  if (m.description !== undefined) r.description = text('description', m.description, 'description', 300, true);
  if (m.tags !== undefined) {
    if (!Array.isArray(m.tags) || m.tags.length > 8) throw new MetaError('tags', 'tags: a list of at most 8');
    r.tags = m.tags.map(t => text('tags', t, 'a tag', 24));
  }
  if (m.turn !== undefined) {
    if (![0, 90, 180, 270].includes(m.turn)) throw new MetaError('turn', 'turn: 0, 90, 180 or 270');
    r.turn = m.turn;
  }
  return r;
}
