# The page of the catalog

https://hukk0.github.io/AutoChisel2-Catalog/ shows the catalog in a browser. A generator runs on the visitor's computer:
it is the same `generator.cs`, compiled to .NET and run as WebAssembly together with the part of the mod that makes models.

- `page/`: the page. `engine.js` works in the background (generators, surface of the model), `view.js` draws, `tags.js` has the tags in Russian (a tag that is not there is shown as it is), `app.js` is everything else.
- `core/`: that part of the mod, built from its sources in `../AutoChisel` beside this repository, with stand-ins for what belongs to the game.
- `engine/`: what the page calls.
- `ready/`: all of it compiled. Publishing the catalog only copies it, and compiles generators that are new or changed.

After a change in the mod that concerns generators:

```
cd web/engine
dotnet publish -c Release -o ../../engine.out
```

then `engine.out/wwwroot/_framework` replaces `ready/framework`, and `core/bin/Release/net10.0/AutoChisel.dll` replaces the one in `ready/`.

`node tools/build.mjs`, `node tools/scripts.mjs`, `node tools/page.mjs` make the whole site in `site/`.
