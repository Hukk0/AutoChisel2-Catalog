# Auto Chisel 2 — catalog of models

Models for the **Catalog** tab of the [Auto Chisel 2](https://github.com/Hukk0/AutoChisel2) mod for Vintage Story.

## Adding a model

One folder in `models/`, named with small latin letters, digits and `-` (this is the model's id, it never changes):

```
models/japanese-house/
  model.chisel    the file from VintagestoryData/autochisel/models, at most 5 MB
  model.json      what the catalog says about it
```

```json
{
  "name": { "en": "Japanese house", "ru": "Японский дом" },
  "author": "Hukko",
  "description": { "en": "A house with a veranda.", "ru": "Дом с верандой." },
  "tags": ["building", "japanese"],
  "added": "2026-12-23",
  "turn": 180
}
```

- `name` (up to 60 characters) and `description` (up to 300) are a text, or one per language; `en` is required then.
- `description`, `tags` (up to 8) and `turn` may be left out. `turn` (0, 90, 180, 270) turns the model in its picture, when its front looks away.
- Add only models you made yourself or may share. Adding a model lets every player download it and build it in their worlds.

The picture, the size and the number of materials are worked out from the model itself.

## How it works

`node tools/build.mjs --check` checks every model down to the last voxel; `node tools/build.mjs` also draws the pictures and builds `site/`. Node.js 20 or newer, nothing to install.

GitHub checks every pull request and publishes `main` to GitHub Pages (Settings → Pages → Source: GitHub Actions). The mod reads from there:

| Address | What |
|---|---|
| `index.json` | the list, with the size and SHA-256 of every file |
| `models/<id>.chisel` | the model |
| `previews/<id>.png` | its picture, 256 × 256 |

`worker/` is a Cloudflare Worker that takes a model from the mod (at most 2 MB) and opens a pull request with it. When the check passes, the model is merged and published by itself in a minute or two; a bad file is closed. Pull requests made by people wait for a review.

To take a model out, delete its folder in `models/`. To stop taking models from the mod, set `UPLOADS = "off"` in `worker/wrangler.toml` and run `worker/deploy.ps1`.

To try the catalog in the game before publishing it, build `site/` and put its full path into `CatalogUrl` in `VintagestoryData/autochisel/settings.json`.

---

# Каталог моделей Auto Chisel 2 (по-русски)

Чтобы добавить модель, создайте в `models/` папку с именем из маленьких латинских букв, цифр и `-` и положите туда `model.chisel` (файл из `VintagestoryData/autochisel/models`, до 5 МБ) и `model.json` по образцу выше. Картинка, размеры и число материалов определяются по самой модели.

Добавляйте только свои модели или те, которыми вам разрешили делиться: любой игрок сможет скачать модель и построить её в своём мире.
