# The page of the catalog

https://hukk0.github.io/AutoChisel2-Catalog/ shows the catalog in a browser. A generator runs on the visitor's computer:
it is the same `generator.cs`, compiled to .NET and run as WebAssembly together with the part of the mod that makes models.

- `page/`: the page. `engine.js` works in the background (generators, surface of the model), `view.js` draws, `tags.js` has the tags in Russian (a tag that is not there is shown as it is), `app.js` is everything else.
- `core/`: that part of the mod, built from its sources in `../AutoChisel` beside this repository, with stand-ins for what belongs to the game.
- `engine/`: what the page calls.
- `fast/`: the same engine with the generators compiled ahead (three to four times as quick, up to 4 GB of memory instead of 2), in four groups so that a visitor does not load all of them.
- `ready/`: all of it compiled. Publishing the catalog only copies it, and compiles generators that are new or changed.

## Parallel Christmas Tree generation

For trees with at least 384 working layers, the web generator records branch strokes in seeded order. Up to six workers each draw a separate height band using `page/growth.wasm`. The engine merges the coloured rows over the trunk before placing snow and ornaments. If worker startup or processing fails the engine discards the partial tree and reruns the ordinary generator. The mod still uses its own C# drawing code.

Keep the stroke format and rasterizer in `growth.c` in sync with `ChristmasTreeGenerator.Stroke` and `Oval`. Rebuild with the clang command at the top of the C file from this directory. Run `node tools/test-growth.mjs` from the repository root to check boundary clipping and row packing.

## Large models

The page passes the game maximum of 4,398,046,511,104 voxels to both engines. The actual size that fits depends on the generator, the distribution of materials and the available memory. The wasm32 heap can grow to 4 GB in the fast engine or 2 GB in the plain engine. The browser may run out earlier.

Above 100,000 detailed cells or 1,000,000 total cells the worker reduces preview resolution. The worker preserves the full model for .chisel export. On browsers with Memory64, it copies the original runs and detailed cells to a separate wasm64 memory, then releases the C# shape. The 16 GiB maximum on that memory is a ceiling. Allocation grows to fit each model. Generation still has to fit in the .NET heap.

The worker uses the mod writer for small models, free shapes that need to be cut again from a non-aligned corner, and when the storage module is unavailable. Otherwise storage.c follows the same 8192-cell and 1 MiB planning limits as CompactModelFile. Available workers take the next group independently, with up to 20 workers and a 32 MiB input window. Each group uses Brotli quality 5 and window 22. When workers are blocked, the engine uses the same encoder locally. The page preserves group order and assembles the download from Blob parts. The file still needs browser storage and export can fail even if preview succeeds.

Rebuild the storage module from the repository root with Clang and wasm-ld (the ones supplied by wasm-tools work). The compiled file is checked in. Node with Memory64 can check mixed cells, repeated export and addresses above 4 GiB.

```
clang --target=wasm64 -O3 -nostdlib -fno-builtin "-Wl,--no-entry,--export=encode,--export=checksum,--export=reset,--export=length,--export-memory,--max-memory=17179869184,--strip-all" web/storage.c -o web/page/storage.wasm
# LIB is the Emscripten sysroot/lib/wasm32-emscripten directory.
# BR is runtimes/browser-wasm/native in the .NET browser runtime pack.
clang --target=wasm32 -O3 -nostdlib "-Wl,--no-entry,--export=pack,--export=input,--export=output,--export-memory,--initial-memory=33554432,-z,stack-size=1048576,--strip-all" web/brotli.c -L"$LIB" -L"$BR" -lbrotlienc -lbrotlicommon -ldlmalloc -lc -lcompiler_rt -o web/page/brotli.wasm
node tools/test-storage.mjs
```

## Parallel previews

For large simplified previews the mesh worker divides X-sorted cells between up to six workers. For whole blocks at preview scales 4 and 8, the worker accumulates colours in a single X plane and expands only nonuniform cells. Each mesh slice carries one neighbouring layer on either side. Workers use a common origin, and results are concatenated in the original order. Run `node tools/test-mesh.mjs` to compare the parallel and serial paths with and without a cut.

The browser compiler defines `AUTOCHISEL_WEB`. For the Christmas tree, when all voxel edges align with block faces, `web/core/BlockGrid.cs` converts the scaled rows directly into block runs. The game and other sizes use the regular FillRows path. Both paths batch overlapping strokes of the same colour.

## Rebuilding

After a change in the mod that concerns generators:

```
cd web/engine
dotnet publish -c Release -o ../../engine.out
```

then `engine.out/wwwroot/_framework` replaces `ready/framework`, and `core/bin/Release/net10.0/AutoChisel.dll` replaces the one in `ready/`.

The generators of `fast/` are compiled apart. That needs a .NET SDK with the workload `wasm-tools` (`dotnet workload install wasm-tools`, about 340 MB):

```
node tools/fast.mjs <path to dotnet> [group..]
```

Run it after a change in the engine or in the generators. Until then a new or changed generator runs on the plain engine: slower, otherwise the same.

`node tools/build.mjs`, `node tools/scripts.mjs`, `node tools/page.mjs` make the whole site in `site/`.
