using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class FloatingIslandGenerator : IShapeGenerator
{
    public string Name => "Floating Island";
    public string DisplayName => Lang.L("Floating island", "Летающий остров");
    public string Description => Lang.L(
        "An island in the sky: hollow layered rock with spikes below, meadow, pond with a waterfall, paths, trees and a building on top, or a flat place for a house of your own. Every seed gives another island.",
        "Остров в небе: полая слоистая скала с шипами снизу, луг, пруд с водопадом, тропинки, деревья и постройка наверху — или ровное место под свой дом. Каждое зерно даёт новый остров.");

    static readonly string[] Themes = { "Meadow|Green meadow|Зелёный луг", "Autumn|Autumn|Осень", "Snow|Snow and ice|Снег и лёд", "Desert|Desert with palms|Пустыня с пальмами", "Volcano|Black rock and lava|Чёрная скала и лава", "Sakura|Cherry blossom|Цветущая сакура", "Crystal|Crystals|Кристаллы", "Mushroom|Giant mushrooms|Гигантские грибы" };
    static readonly string[] Shapes = { "Oval|Oval|Овальный", "Wild|Ragged|Изрезанный", "Crescent|Crescent with a bay|Полумесяц с бухтой", "Ring|Ring with a hole|Кольцо с провалом", "Square|Rounded square|Скруглённый квадрат" };
    static readonly string[] Belows = { "Spikes|Many spikes|Много шипов", "Cone|One long cone|Один длинный конус", "Bowl|Rounded bowl|Округлая чаша", "Plates|Stepped plates|Плиты уступами" };
    static readonly string[] Reliefs = { "Hills|Low hills|Невысокие холмы", "Flat|Flat, for building|Ровный, под застройку", "Terraces|Terraces|Террасы", "Mountain|Mountain at the back|Гора сзади" };
    static readonly string[] Tops = { "Cottage|Cottage|Домик", "None|Nothing|Ничего", "Ruins|Ruined temple|Руины храма", "Lighthouse|Lighthouse|Маяк", "Gate|Torii gate|Ворота-тории", "Giant|One giant tree|Одно огромное дерево", "Circle|Stone circle|Каменный круг", "Tower|Watchtower|Сторожевая башня" };
    static readonly string[] Waters = { "Fall|Pond with a waterfall|Пруд с водопадом", "Pond|Pond|Пруд", "None|None|Нет" };

    public ShapeParameter[] Parameters => new[] {
        Menu("theme", "Look", "Вид", Themes), Menu("shape", "Outline", "Очертания", Shapes), Menu("below", "Underside", "Снизу", Belows), Menu("relief", "Surface", "Поверхность", Reliefs),
        Slider("length", "Length, voxels", "Длина, вокс.", 112, 24, 960), Slider("width", "Width, % of the length", "Ширина, % длины", 80, 40, 100), Slider("depth", "Depth below, % of the length", "Глубина вниз, % длины", 65, 15, 150),
        Slider("step", "Steps of the rock, voxels", "Ступени скалы, вокс.", 3, 1, 16), Menu("top", "On the island", "На острове", Tops), Slider("things", "Size of trees and buildings, %", "Размер деревьев и построек, %", 100, 40, 200),
        Slider("trees", "Trees", "Деревьев", 7, 0, 60), Menu("water", "Water", "Вода", Waters), Check("path", "Path from the edge", "Тропинка от края", true), Slider("stones", "Boulders and flowers", "Камней и цветов", 10, 0, 60),
        Check("vines", "Hanging roots and vines", "Свисающие корни и лозы", true), Slider("islets", "Small islets around", "Островков вокруг", 3, 0, 9), Slider("seed", "Seed", "Зерно", 5, 1, 9999) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Sky(new Args(p, Parameters)).Build();

    sealed class Sky
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int seed, theme; readonly double u;
        byte grass, grass2, soil, soil2, path, water, water2, foam, trunk, vine; byte[] rock, leaf, leaf2, flowers;
        public Sky(Args a) { this.a = a; seed = a["seed"]; theme = a["theme"]; u = Min(3, a["length"] / 144.0) * a["things"] / 100.0; }
        double Rnd(int i) => Hash(i, 31, seed);
        int R(double v) => Max(1, (int)Round(v * u));

        public GeneratedShape Build()
        {
            // grass, light grass, soil, dark soil, three rocks, path, water, light water, trunk, two sorts of leaves (middle, light, dark)
            int[][] c = {
                new[] { 0x6d8d3e, 0x7d9d48, 0x7b5737, 0x65462c, 0x8a877e, 0x757268, 0x9c998f, 0xb59b72, 0x4f8fb0, 0x74b0c8, 0x6a4a30, 0x55803a, 0x6f9a48, 0x3f652d, 0x3c6142, 0x4f7a52, 0x2c4a33 },
                new[] { 0x9a8d42, 0xaa9b4c, 0x7b5737, 0x65462c, 0x877f73, 0x716a60, 0x9a9184, 0xb59b72, 0x4d859c, 0x74a9b8, 0x5b3f2a, 0xc0672a, 0xdc8b36, 0x9a4a24, 0xb03c2a, 0xcf5a34, 0x84291f },
                new[] { 0xe6edf1, 0xf4f7f9, 0x75665a, 0x5f5249, 0x7f8890, 0x6a737b, 0x99a2a9, 0xb9c4cb, 0x9fcfe0, 0xc4e4ee, 0x5a4233, 0x3f6656, 0xe9f0f3, 0x2f4d43, 0x4a7360, 0xe9f0f3, 0x345245 },
                new[] { 0xd8bd84, 0xe3cb95, 0xc6a267, 0xb08b54, 0xc29762, 0xa97e4d, 0xd6ad76, 0xb98f58, 0x3f9c9c, 0x6dbdb8, 0x8a6540, 0x5d8a3e, 0x7aa64c, 0x7b5a35, 0x5a8248, 0x79a05c, 0x46683a },
                new[] { 0x4a464a, 0x565156, 0x37343a, 0x2b292e, 0x3c3a40, 0x2d2b30, 0x504d54, 0x6a6268, 0xe2601c, 0xf79a2e, 0x2f2826, 0x4a464a, 0x565156, 0x37343a, 0x4a464a, 0x565156, 0x37343a },
                new[] { 0x7b9a48, 0x8caa55, 0x7b5737, 0x65462c, 0x8d8b86, 0x787671, 0xa19f99, 0xc7bba0, 0x5795ac, 0x82b8c6, 0x54382b, 0xe39bb0, 0xf2bccb, 0xc67690, 0xeec3cf, 0xf8dde4, 0xd799aa },
                new[] { 0x4f8a84, 0x62a199, 0x4d3f63, 0x3f3353, 0x5d4f7d, 0x4b3f68, 0x72639a, 0x9c90bd, 0x57c3cf, 0x8fe3e6, 0x4c4060, 0x55b7b5, 0x86dcd4, 0x3c8a90, 0xa86fd0, 0xcb9cea, 0x7f4fa8 },
                new[] { 0x7a7590, 0x8b86a2, 0x6b5248, 0x57433b, 0x7e7a80, 0x6a666c, 0x949096, 0xb7a58f, 0x5f9c8a, 0x8cc2ac, 0xd9cdb8, 0xb5402f, 0xe8dfcc, 0xe2d8c4, 0x7d5aa0, 0xe8dfcc, 0xe2d8c4 } };
            var q = c[theme]; grass = g.C(q[0]); grass2 = g.C(q[1]); soil = g.C(q[2]); soil2 = g.C(q[3]); rock = new[] { g.C(q[4]), g.C(q[5]), g.C(q[6]) }; path = g.C(q[7]); water = g.C(q[8]); water2 = g.C(q[9]); foam = g.C(theme == 4 ? 0xffd36a : 0xe4f1f4);
            trunk = g.C(q[10]); leaf = new[] { trunk, g.C(q[11]), g.C(q[12]), g.C(q[13]) }; leaf2 = new[] { trunk, g.C(q[14]), g.C(q[15]), g.C(q[16]) }; vine = theme == 4 ? rock[1] : leaf[3];
            flowers = new[] { g.C(0xd8453a), g.C(0xf0d24a), g.C(0xe9e4f0) };
            double len = a["length"], wid = len * a["width"] / 100, deep = len * a["depth"] / 100;
            GeneratorTools.CheckVoxelBudget((long)(len * wid * 0.78 * 8));
            var main = new Land(this, 0, 0, 0, len / 2, wid / 2, deep, a["shape"], a["below"], a["relief"], seed); main.Water(a["water"]); main.Draw(true); main.Dress();
            int n = a["islets"];
            for (int i = 0; i < n; i++)
            {
                double b = 2 * PI * (i + 0.3 * Rnd(50 + i)) / n + Rnd(60) * 6, r = Max(6, len * (0.05 + 0.055 * Rnd(70 + i))), far = 1.06 + 0.1 * Rnd(80 + i);
                int x = (int)(Cos(b) * (len / 2 * far + r * 1.2)), z = (int)(Sin(b) * (wid / 2 * far + r * 1.2)), y = (int)(-len * 0.30 * Rnd(90 + i) + len * 0.05);
                var s = new Land(this, x, y, z, r, r * (0.75 + 0.25 * Rnd(95 + i)), r * (1.3 + Rnd(96 + i)), 0, 1, 1, seed + i * 17 + 5); s.Draw(false);
                if (r > 8 && a["trees"] > 0 && theme != 4) s.Grow(0, 0, (r * 1.1 + 5) * Min(1.4, a["things"] / 100.0), i);
            }
            Crumbs(g.S, 4, 60);
            GeneratorTools.CheckVoxelBudget(g.S.CountSolid());
            return g.S;
        }

        // One piece of land: height and depth of every column.
        sealed class Land
        {
            readonly Sky s; readonly Pen g; readonly int nx, nz, x0, z0, shape, below, relief, seed; readonly double ra, rb, deep; readonly int[] top, bot; readonly byte[] skin; readonly int soilDeep;
            double px, pz, pr, homeX, homeZ, homeR; int waterY = int.MinValue; bool fall; double fallX, fallZ;
            public Land(Sky s, int cx, int cy, int cz, double ra, double rb, double deep, int shape, int below, int relief, int seed)
            {
                this.s = s; g = s.g.At(cx, cy, cz); this.ra = ra; this.rb = rb; this.deep = deep; this.shape = shape; this.below = below; this.relief = relief; this.seed = seed;
                x0 = -(int)(ra * 1.25) - 2; z0 = -(int)(rb * 1.25) - 2; nx = -2 * x0; nz = -2 * z0; top = new int[nx * nz]; bot = new int[nx * nz]; skin = new byte[nx * nz];
                double k = Min(ra, rb); soilDeep = Max(2, (int)Min(9, k * 0.085)); homeR = Min(k * 0.36, s.u * (s.a["top"] == 5 ? 12 : 19)); homeX = -ra * 0.12; homeZ = rb * (relief == 3 ? -0.05 : 0.14);
                if (shape == 2) { homeX = 0; homeZ = rb * 0.42; } if (shape == 3) { homeX = -ra * 0.62; homeZ = 0; homeR = Min(homeR, k * 0.24); }
                double E = k; int step = Max(1, s.a["step"]); if (below == 3) step = Max(step, (int)(deep * 0.11));
                // where the layers of rock end
                var levels = new List<int> { 0 }; for (int y = 0, i = 0; y < deep * 1.4 + 20; i++) { y += Max(1, (int)Round(step * (0.7 + 0.75 * Hash(i, 3, seed)))); levels.Add(y); }
                int spikes = below == 0 ? 7 + (int)(ra / 26) : 0; var sp = new double[spikes, 4];
                for (int i = 0; i < spikes; i++) { double b = Hash(i, 4, seed) * 2 * PI, d = Sqrt(Hash(i, 5, seed)) * 0.72; sp[i, 0] = Cos(b) * d * ra; sp[i, 1] = Sin(b) * d * rb; sp[i, 2] = deep * (0.45 + 0.55 * Hash(i, 6, seed)) * (1.05 - d * 0.75); sp[i, 3] = k * (0.17 + 0.16 * Hash(i, 7, seed)); }
                for (int i = 0; i < nx; i++)
                    for (int j = 0; j < nz; j++)
                    {
                        double x = i + x0 + 0.5, z = j + z0 + 0.5, e = Edge(x, z); int n = i * nz + j;
                        if (e <= 0) { top[n] = int.MinValue; continue; }
                        double f = Min(1, e), rough = Rough(x / k * 2.6, z / k * 2.6, seed + 2);
                        double d = below == 1 || below == 0 && ra < 20 ? deep * Pow(f, 1.15) * (0.72 + 0.5 * rough) : below == 2 ? deep * Sqrt(f * (2 - f)) * (0.85 + 0.25 * rough) : below == 3 ? deep * Pow(f, 0.8) * (0.8 + 0.35 * rough) : deep * 0.42 * Pow(f, 0.6) * (0.65 + 0.7 * rough);
                        for (int q = 0; q < spikes; q++) { double t = 1 - Sqrt(Sq(x - sp[q, 0]) + Sq(z - sp[q, 1])) / (sp[q, 3] * (0.75 + 0.5 * Noise(x / k * 7, z / k * 7, seed + 9))); if (t > 0) d = Max(d, Min(deep * 0.42 * Pow(f, 0.6), sp[q, 2] * 0.5) + sp[q, 2] * 0.75 * Pow(t, 1.1)); }
                        int lev = 0; while (lev + 1 < levels.Count && levels[lev + 1] <= d) lev++;
                        bot[n] = -soilDeep - levels[lev] - (e * E < 1.6 ? 0 : 1); top[n] = Height(x, z, e);
                    }
            }
            /// <summary>0 at the edge, 1 in the middle.</summary>
            double Edge(double x, double z)
            {
                double b = Atan2(z / rb, x / ra), q = Sqrt(Sq(x / ra) + Sq(z / rb)), wob = shape == 1 ? 0.62 : 0.26, f = shape == 1 ? 2.1 : 1.35;
                if (shape == 4) q = Pow(Pow(Abs(x / ra), 4.5) + Pow(Abs(z / rb), 4.5), 1 / 4.5);
                q /= 1 - wob / 2 + wob * Rough(Cos(b) * f + 9, Sin(b) * f + 9, seed) * 1.25 - wob * 0.12; double e = 1 - q;
                if (shape == 2) e = Min(e * 1.5, (Sqrt(Sq(x / ra) + Sq((z + rb * 0.62) / rb)) - 0.62) * 1.1);
                if (shape == 3) e = Min(e * 1.7, (Sqrt(Sq(x / ra) + Sq(z / rb)) - 0.30 - 0.08 * Noise(Cos(b) * 2 + 5, Sin(b) * 2 + 5, seed)) * 1.7);
                return e;
            }
            int Height(double x, double z, double e)
            {
                double k = Min(ra, rb), n = Rough(x / k * 1.7 + 3, z / k * 1.7 + 3, seed + 21), h = 0;
                if (relief == 0) h = n * k * 0.17 * Min(1, e * 3);
                if (relief == 2) { double t = Max(2, k * 0.085); h = Floor(Max(0, (z / rb * 0.55 + n * 1.15 - 0.42) * 4.2)) * t * (e > 0.05 ? 1 : 0); }
                if (relief == 3) { double m = 1 - Sqrt(Sq((x - ra * 0.18) / (ra * 0.62)) + Sq((z - rb * 0.42) / (rb * 0.5))); h = n * k * 0.1 * Min(1, e * 3); if (m > 0) h += Min(m, 0.86 + m * 0.06) * k * 0.98 * (0.5 + 0.85 * (1 - Abs(2 * Rough(x / k * 2.4, z / k * 2.4, seed + 33) - 1))) * Min(1, e * 6); }
                double d = Sqrt(Sq(x - homeX) + Sq(z - homeZ)) / homeR, flat = relief == 2 ? 1 : 0.02 * k;     // level ground under the building
                if (d < 1.6 && relief != 2) { double c = Rough(homeX / k * 1.7 + 3, homeZ / k * 1.7 + 3, seed + 21) * k * (relief == 0 ? 0.17 : relief == 3 ? 0.1 : 0), t = Clamp((d - 1) / 0.6, 0, 1); h = c + (h - c) * t * t * (3 - 2 * t); }
                return (int)Floor(h) + 1;
            }
            int Idx(int x, int z) => x < x0 || z < z0 || x >= x0 + nx || z >= z0 + nz ? -1 : (x - x0) * nz + z - z0;
            int TopAt(double x, double z) { int i = Idx((int)Floor(x), (int)Floor(z)); return i < 0 ? int.MinValue : top[i]; }

            public void Water(int kind)
            {
                if (kind == 2) return; double k = Min(ra, rb), best = -1; pr = Max(4, k * 0.23);
                for (int i = 0; i < 40; i++)      // the best free place away from the building, low and near the front
                {
                    double x = (Hash(i, 41, seed) * 2 - 1) * ra * 0.8, z = (Hash(i, 42, seed) * 2 - 1) * rb * 0.8, e = Edge(x, z) * k; if (e < pr * (kind == 0 ? 0.95 : 1.1)) continue;
                    double far = Sqrt(Sq(x - homeX) + Sq(z - homeZ)); if (far < homeR * 1.25 + pr) continue;
                    double q = 1 + Min(far, k) / k - z / rb * 0.5 - (kind == 0 ? Abs(e - pr * 1.15) / k * 3 : 0) - TopAt(x, z) / k; if (q > best) { best = q; px = x; pz = z; }
                }
                if (best <= 0) return; double b0 = 0, far0 = 1e9; fall = kind == 0;
                int low = int.MaxValue; for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { double x = i + x0 + 0.5, z = j + z0 + 0.5; if (InPond(x, z, 1.25) && top[i * nz + j] > int.MinValue) low = Min(low, top[i * nz + j]); }
                waterY = low;
                if (fall)      // the nearest edge
                    for (int i = 0; i < 72; i++) { double b = i * PI / 36; for (double d = 1; d < far0; d++) if (Edge(px + Cos(b) * d, pz + Sin(b) * d) <= 0) { far0 = d; b0 = b; break; } }
                fallX = Cos(b0); fallZ = Sin(b0);
                for (int i = 0; i < nx; i++)
                    for (int j = 0; j < nz; j++)
                    {
                        int n = i * nz + j; if (top[n] == int.MinValue) continue; double x = i + x0 + 0.5, z = j + z0 + 0.5; bool wet = InPond(x, z, 1) || fall && Stream(x, z, Max(1.6, pr * 0.24));
                        if (wet) { top[n] = waterY; skin[n] = 2; } else if (InPond(x, z, 1.45) || fall && Stream(x, z, Max(1.6, pr * 0.24) + 1 + pr * 0.25)) { top[n] = Min(top[n], waterY + 1 + (int)(pr * 0.12)); if (InPond(x, z, 1.16)) skin[n] = 3; }
                    }
            }
            bool InPond(double x, double z, double k) { double b = Atan2(z - pz, x - px); return waterY != int.MinValue + 1 && pr > 0 && Sqrt(Sq(x - px) + Sq(z - pz)) < pr * k * (0.82 + 0.4 * Noise(Cos(b) * 1.4 + 4, Sin(b) * 1.4 + 4, seed + 51)); }
            bool Stream(double x, double z, double w) { double t = (x - px) * fallX + (z - pz) * fallZ, side = Abs(-(x - px) * fallZ + (z - pz) * fallX + Sin(t * 0.13) * pr * 0.1); return t > 0 && side < w; }

            public void Draw(bool main)
            {
                if (main && s.a.On("path")) Path();
                double k = Min(ra, rb); int shell = 3;
                for (int i = 0; i < nx; i++)
                    for (int j = 0; j < nz; j++)
                    {
                        int n = i * nz + j; if (top[n] == int.MinValue) continue; int x = i + x0, z = j + z0, t = top[n], b = bot[n], up = b + shell, down = t - shell - soilDeep / 2;
                        foreach (var (dx, dz) in new[] { (2, 0), (-2, 0), (0, 2), (0, -2), (1, 1), (-1, -1), (1, -1), (-1, 1) })
                        {
                            int m = Idx(x + dx, z + dz); if (m < 0 || top[m] == int.MinValue) { up = t; continue; }
                            up = Max(up, bot[m] + 2); down = Min(down, top[m] - 2);
                        }
                        double e = Edge(x + 0.5, z + 0.5) * k; int lip = -soilDeep + (int)(Noise(x * 0.17, z * 0.17, seed + 5) * 3) - 1;      // soil ends in a ragged line
                        double stony = relief == 3 ? t - k * 0.42 - Noise(x * 0.09, z * 0.09, seed) * k * 0.18 : -1;
                        for (int y = b; y < t; y++)
                        {
                            if (y >= up && y < down) { y = down - 1; continue; }
                            byte c;
                            if (stony > 0 && y >= 0) c = stony > k * 0.42 && y >= t - 2 ? s.g.C(0xeef2f4) : rock3(y);
                            else if (y >= t - 1) c = skin[n] == 1 ? s.path : skin[n] == 2 ? s.water : skin[n] == 3 ? s.path : Noise(x * 0.05, z * 0.05, seed + 8) > 0.55 ? s.grass2 : s.grass;
                            else if (y >= t - 3 && e < 3 && skin[n] != 2) c = y >= t - 1 - (int)(Noise(x * 0.3, z * 0.3, seed + 6) * 3.4) ? s.grass : s.soil;
                            else if (y > lip) c = y > -soilDeep / 2 ? s.soil : s.soil2;
                            else c = rock3(y);
                            g.Set(x, y, z, c);
                        }
                    }
                if (fall && main) Fall(k);
                if (s.a.On("vines")) Vines(main);
                byte rock3(int y) => s.rock[(int)(Hash((int)Floor((y + 4096) / (double)Max(2, s.a["step"] * 1.6)), 8, seed) * 2.99)];
            }

            void Fall(double k)
            {
                double w = Max(1.6, pr * 0.24); int len = (int)(deep * 0.62);
                double d = 0; while (Edge(px + fallX * d, pz + fallZ * d) > 0) d += 0.5;
                for (int i = 0; i < nx + 8; i++) for (int j = 0; j < nz + 8; j++)
                    {
                        int x = i + x0 - 4, z = j + z0 - 4; double t = (x + 0.5 - px) * fallX + (z + 0.5 - pz) * fallZ, side = -(x + 0.5 - px) * fallZ + (z + 0.5 - pz) * fallX + Sin(t * 0.13) * pr * 0.1;
                        if (t < d - 6 || t > d + 2.6 || Abs(side) > w + 0.5) continue; int m = Idx(x, z); bool land = m >= 0 && top[m] != int.MinValue; if (land) continue;
                        int v = (int)Floor(side + 50); int end = -(int)(len * (0.72 + 0.5 * Hash(v, 77, seed)) * (1 - 0.35 * Abs(side) / (w + 1)));
                        for (int y = end; y < waterY; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, y < end + 3 || y > waterY - 2 ? s.foam : (v & 1) == 0 ? s.water2 : s.water);
                    }
            }

            void Vines(bool main)
            {
                int n = main ? 14 + (int)(ra / 8) : 4;
                for (int i = 0; i < n; i++)
                {
                    double b = Hash(i, 61, seed) * 2 * PI, d = Max(ra, rb) * 1.4; int x = 0, z = 0, m = -1;
                    for (; d > 0; d -= 0.5) { x = (int)Floor(Cos(b) * d); z = (int)Floor(Sin(b) * d); m = Idx(x, z); if (m >= 0 && top[m] != int.MinValue) break; }
                    if (m < 0 || skin[m] == 2) continue; int ox = Abs(Cos(b)) > Abs(Sin(b)) ? Sign(Cos(b)) : 0, oz = ox == 0 ? Sign(Sin(b)) : 0; if (g.Get(x + ox, 0, z + oz) != 0) continue;
                    int l = (int)(deep * (0.12 + 0.4 * Hash(i, 62, seed))) + 2; bool root = i % 3 == 0; int t = root ? -soilDeep / 2 : top[m];
                    for (int y = t - l; y < t; y++) { g.Set(x + ox, y, z + oz, root ? s.trunk : s.vine); if (!root && ((y + i) % 5 == 0)) { int sx = oz != 0 ? 1 : 0, sz = ox != 0 ? 1 : 0, w = (y / 5 & 1) == 0 ? 1 : -1; if (g.Get(x + ox + sx * w, y, z + oz + sz * w) == 0) g.Set(x + ox + sx * w, y, z + oz + sz * w, s.leaf[2]); } }
                }
            }

            // a winding path from the front edge to the building
            void Path()
            {
                double w = Max(1.5, 2.6 * s.u), sx = homeX + ra * 0.18, sz = -rb * 1.2; while (Edge(sx, sz) < 0.01 && sz < rb) sz += 1; if (shape == 2) { sx = homeX; sz = homeZ - rb * 0.3; while (Edge(sx, sz) < 0.01 && sz < rb) sz += 1; }
                double x1 = homeX, z1 = homeZ - homeR * 0.75; if (shape == 3) { sx = homeX; sz = -rb * 0.1; while (Edge(sx, sz) > 0.02) sz -= 1; }
                for (int i = 0; i <= 200; i++)
                {
                    double t = i / 200.0, m = t * t * (3 - 2 * t), x = sx + (x1 - sx) * m + Sin(t * PI * 2) * ra * 0.05, z = sz + (z1 - sz) * t;
                    for (int dx = -(int)w - 1; dx <= w + 1; dx++) for (int dz = -(int)w - 1; dz <= w + 1; dz++)
                            if (dx * dx + dz * dz <= w * w) { int n = Idx((int)Floor(x + dx), (int)Floor(z + dz)); if (n >= 0 && top[n] != int.MinValue && skin[n] != 2) skin[n] = 1; }
                }
            }

            public void Grow(double x, double z, double h, int i)
            {
                int y = TopAt(x, z); if (y == int.MinValue) return; int kind = s.theme switch { 2 => 1, 3 => i % 3 == 2 ? 6 : 3, 4 => 4, 5 => 0, 6 => -1, 7 => 7, _ => i % 5 < 3 ? 0 : i % 5 == 3 ? 1 : 2 };
                if (kind == -1) { Crystal(x, y, z, h, i); return; }
                if (kind == 6) h *= 0.55; Tree(g, x, y, z, h, kind, seed + i * 31, kind == 1 && s.theme < 2 ? s.leaf2 : i % 2 == 0 ? s.leaf : s.leaf2);
            }
            void Crystal(double x, double y, double z, double h, int i)
            {
                int n = 4; var c = i % 2 == 0 ? s.leaf2 : s.leaf;
                for (int k = 0; k < n; k++)
                {
                    double b = k * 2.1 + i, l = h * (k == 0 ? 0.8 : 0.3 + 0.25 * Hash(i, k, seed)), lean = k == 0 ? 0.08 : 0.42, r = Max(1.2, l * 0.13), ex = x + Cos(b) * l * lean, ez = z + Sin(b) * l * lean;
                    g.Fill(Min(x, ex) - r, y - 1, Min(z, ez) - r, Max(x, ex) + r, y + l, Max(z, ez) + r, (px, py, pz) =>
                    {
                        double t = (py - y) / l, dx = Abs(px - x - (ex - x) * t), dz = Abs(pz - z - (ez - z) * t), w = r * (t < 0.72 ? 1 : (1 - t) / 0.28); double q = Max(dx, Max(dz, (dx + dz) * 0.72)); if (q > w) return 0;
                        return px - x - (ex - x) * t < -w * 0.3 ? c[2] : pz - z - (ez - z) * t > w * 0.3 ? c[3] : c[1];
                    });
                }
            }

            // ---- things on the ground ----
            public void Dress()
            {
                int kind = s.a["top"], y = TopAt(homeX, homeZ); double u = s.u; if (y == int.MinValue) y = 1;
                var h = g.At((int)Round(homeX), y, (int)Round(homeZ));
                if (kind == 0) Cottage(h, u); if (kind == 2) Ruins(h, u); if (kind == 3) Lighthouse(h, u); if (kind == 4) Gate(h, u); if (kind == 5) Tree(g, homeX, y, homeZ, 62 * u, s.theme == 1 ? 0 : s.theme == 2 ? 1 : s.theme == 3 ? 3 : s.theme == 4 ? 4 : s.theme == 7 ? 7 : 0, seed, s.leaf); if (kind == 6) Circle(h, u); if (kind == 7) Tower(h, u);
                var taken = new List<double[]> { new[] { homeX, homeZ, kind == 1 ? 0 : homeR * 0.95 } }; double k = Min(ra, rb);
                int trees = s.a["trees"], made = 0;
                for (int i = 0; i < trees * 30 && made < trees; i++)
                {
                    double x = (Hash(i, 71, seed) * 2 - 1) * ra, z = (Hash(i, 72, seed) * 2 - 1) * rb, th = (22 + 16 * Hash(i, 73, seed)) * u; if (Edge(x, z) * k < 4 * u + 2) continue; int n = Idx((int)Floor(x), (int)Floor(z)); if (n < 0 || skin[n] != 0) continue;
                    if (relief == 3 && top[n] > k * 0.55) continue; bool ok = !InPond(x, z, 1.3); foreach (var t in taken) if (Sq(x - t[0]) + Sq(z - t[1]) < Sq(t[2] + th * 0.2)) ok = false; if (!ok || Near(x, z, 2.5 * u)) continue;
                    if (z < homeZ && Abs(x - homeX) < homeR * 0.85) continue;           // keeps the front of the building in sight
                    Grow(x, z, th, made); taken.Add(new[] { x, z, th * 0.22 }); made++;
                }
                int stones = s.a["stones"]; made = 0;
                for (int i = 0; i < stones * 20 && made < stones; i++)
                {
                    double x = (Hash(i, 81, seed) * 2 - 1) * ra, z = (Hash(i, 82, seed) * 2 - 1) * rb; if (Edge(x, z) * k < 3) continue; int n = Idx((int)Floor(x), (int)Floor(z)); if (n < 0 || skin[n] == 1 || skin[n] == 2 || Sq(x - homeX) + Sq(z - homeZ) < Sq(homeR * 0.9)) continue;
                    int t = top[n]; double r = (1.5 + 2.6 * Hash(i, 83, seed)) * Max(0.7, u); made++;
                    if (i % 2 == 0 || s.theme == 4) { Ball(g, x, t + r * 0.2, z, r * 1.25, r * 0.9, r, s.rock[0]); Ball(g, x + r, t, z + r * 0.6, r * 0.7, r * 0.6, r * 0.7, s.rock[2]); }
                    else if (s.theme != 2 && s.theme != 3) for (int q = 0; q < 5; q++) { int fx = (int)Floor(x + (Hash(q, i, seed) - 0.5) * 7 * u), fz = (int)Floor(z + (Hash(i, q, seed + 1) - 0.5) * 7 * u), m = Idx(fx, fz); if (m < 0 || top[m] == int.MinValue || skin[m] != 0 || g.Get(fx, top[m], fz) != 0) continue; g.Set(fx, top[m], fz, s.vine); g.Set(fx, top[m] + 1, fz, s.flowers[i % 3]); }
                    else if (s.theme == 2) Ball(g, x, t, z, r * 1.6, r * 0.7, r * 1.4, s.grass2);
                    else Tree(g, x, t, z, 9 * u, 6, i, s.leaf2);
                }
            }
            bool Near(double x, double z, double d) { foreach (var (dx, dz) in new[] { (d, 0.0), (-d, 0.0), (0.0, d), (0.0, -d) }) { int n = Idx((int)Floor(x + dx), (int)Floor(z + dz)); if (n < 0 || top[n] == int.MinValue || skin[n] == 1 || skin[n] == 2) return true; } return false; }

            void Cottage(Pen h, double u)
            {
                int U(double v) => Max(1, (int)Round(v * u)); int w = U(13), d = U(10), t = U(16); byte plaster = h.C(0xded2b8), wood = h.C(0x5b3d28), wood2 = h.C(0x744f34), roof = h.C(new[] { 0x8e4a34, 0x6e5a45, 0xe9eff2, 0xb5683f, 0x4c3a4a, 0x43606e, 0x5a4a86, 0x7a4b8c }[s.theme]), roof2 = h.C(new[] { 0x75392a, 0x5a4937, 0xd3dde3, 0x99552f, 0x3c2d3b, 0x344d59, 0x483a6e, 0x643b74 }[s.theme]), glass = h.C(0xf2d27c), stone = s.rock[1];
                h.Box(-w - 1, -U(3), -d - 1, w + 1, U(2), d + 1, stone); h.Box(-w, U(2), -d, w, t, d, plaster); h.Box(-w + U(2), U(2), -d + U(2), w - U(2), t, d - U(2), 0);
                foreach (int x in new[] { -w, w - U(2), -U(5) - U(2), U(5) }) { h.Box(x, U(2), -d - 1, x + U(2), t, -d, wood); h.Box(x, U(2), d, x + U(2), t, d + 1, wood); }
                foreach (int z in new[] { -d, d - U(2), -U(1) }) { h.Box(-w - 1, U(2), z, -w, t, z + U(2), wood); h.Box(w, U(2), z, w + 1, t, z + U(2), wood); }
                h.Box(-w - 1, t - U(2), -d - 1, w + 1, t, d + 1, wood2); h.Box(-w + 2, t - U(2), -d + 2, w - 2, t, d - 2, 0);
                h.Box(-U(3), U(2), -d - 1, U(3), U(12), -d + U(2), wood); h.Box(-U(2), U(2), -d, U(2), U(11), -d + U(2), wood2); h.Set(U(1), U(6), -d - 1, glass);
                foreach (int x in new[] { -w + U(2), w - U(2) - U(4) }) { h.Box(x - 1, U(5), -d - 1, x + U(4) + 1, U(11), -d + 1, wood); h.Box(x, U(6), -d - 1, x + U(4), U(10), -d + 1, glass); h.Box(x + U(2), U(6), -d - 1, x + U(2) + 1, U(10), -d, wood); }
                foreach (int sd in new[] { -1, 1 }) { int x = sd < 0 ? -w - 1 : w - 1; h.Box(x, U(5), U(2), x + 2, U(11), U(2) + U(5), wood); h.Box(x, U(6), U(3), x + 2, U(10), U(2) + U(4), glass); }
                int o = U(3), half = d + o; for (int i = 0; i < half; i++) { int y = t - o + i + (i * 2 / 5); byte c = i / U(2) % 2 == 0 ? roof : roof2; int th = Max(3, U(3)); h.Box(-w - o, y, -half + i, w + o, y + th, -half + i + 1, c); h.Box(-w - o, y, half - i - 1, w + o, y + th, half - i, c); if (i > o) { h.Box(-w, t, -half + i, -w + U(2), y, half - i, plaster); h.Box(w - U(2), t, -half + i, w, y, half - i, plaster); } }
                int ry = t - o + half + half * 2 / 5; h.Box(-w - o - 1, ry, -1, w + o + 1, ry + U(3) + 1, 1, wood2);
                h.Box(w - U(8), t, U(3), w - U(4), ry + U(5), U(7), stone); h.Box(w - U(8) - 1, ry + U(5), U(3) - 1, w - U(4) + 1, ry + U(6), U(7) + 1, s.rock[2]);
            }
            void Ruins(Pen h, double u)
            {
                int U(double v) => Max(1, (int)Round(v * u)); byte m = h.C(0xcfc9b8), m2 = h.C(0xb7b09d); int w = U(17), d = U(13);
                for (int i = 0; i < 3; i++) h.Box(-w - U(4) + i * U(2), i * U(2) - U(2), -d - U(4) + i * U(2), w + U(4) - i * U(2), (i + 1) * U(2) - U(2), d + U(4) - i * U(2), i % 2 == 0 ? m2 : m);
                int y0 = U(4); int n = 0; double r = Max(1.5, 2.6 * u);
                foreach (int z in new[] { -d, d }) for (int i = 0; i < 4; i++)
                    {
                        double x = -w + i * 2.0 * w / 3, high = new[] { 30, 30, 30, 12, 30, 30, 19, 30 }[n++] * u; h.Box((int)(x - r - 1), y0 - 1, (int)(z - r - 1), (int)(x + r + 1), y0 + U(2), (int)(z + r + 1), m2);
                        bool whole = high > 25 * u; Lathe(h, x, z, new[] { y0 + U(2), r, y0 + high, r * 0.86 }, m, 0, (y, t) => Abs(t * 8 / PI - Round(t * 8 / PI)) < 0.22 && r > 2.2 ? m2 : m);
                        if (whole) h.Box((int)(x - r - 1), (int)(y0 + high), (int)(z - r - 1), (int)(x + r + 1), (int)(y0 + high) + U(3), (int)(z + r + 1), m2);
                        else { Ball(h, x + 6 * u, y0 + 1, z * 0.6, r * 1.1, r, r, m); }
                    }
                int top = (int)(y0 + 30 * u) + U(3); h.Box((int)(-w - r - 1), top, (int)(-d - r - 1), (int)(-w + 4.0 * w / 3 + r + 1), top + U(4), (int)(-d + r + 1), m); h.Box((int)(-w - r - 1), top, (int)(d - r - 1), (int)(-w + 2.0 * w / 3 + r + 1), top + U(4), (int)(d + r + 1), m); h.Box((int)(-w - r - 1), top, (int)(-d - r - 1), (int)(-w + r + 1), top + U(4), (int)(d + r + 1), m);
                h.Box(-U(5), y0, -U(3), U(5), y0 + U(6), U(3), m2); h.Box(-U(6), y0 + U(6), -U(4), U(6), y0 + U(8), U(4), m); Rod(h, U(11), y0 + r, -U(2), U(14), y0 + r, U(9), r, r, m, true);
            }
            void Lighthouse(Pen h, double u)
            {
                byte white = h.C(0xe8e4da), red = h.C(0xb23a30), iron = h.C(0x34373a), light = h.C(0xffe08a), stone = s.rock[0]; double H = 62 * u, r = 9 * u;
                Lathe(h, 0, 0, new[] { -3 * u, r * 1.5, 4 * u, r * 1.45, 4 * u, r * 1.15 }, stone); Lathe(h, 0, 0, new[] { 4 * u, r, H * 0.72, r * 0.66 }, white, 0, (y, t) => (int)(y / (H * 0.12)) % 2 == 0 ? red : Cos(t * 1 + PI / 2 + (int)(y / (H * 0.24)) * 1.2) > 0.96 && y % (H * 0.24) > H * 0.15 ? iron : white);
                Lathe(h, 0, 0, new[] { H * 0.72, r * 0.95, H * 0.75, r * 1.0, H * 0.75, r * 0.5, H * 0.88, r * 0.5 }, iron, 0, (y, t) => y > H * 0.755 ? Abs(t * 3 / PI - Round(t * 3 / PI)) < 0.16 ? iron : light : iron);
                for (int i = 0; i < 10; i++) { double b = i * PI / 5; Rod(h, Cos(b) * r * 0.88, H * 0.74, Sin(b) * r * 0.88, Cos(b) * r * 0.88, H * 0.81, Sin(b) * r * 0.88, 0.6, 0.6, iron); }
                h.Fill(-r, H * 0.805, -r, r, H * 0.805 + 1, r, (x, y, z) => { double q = Sqrt(x * x + z * z); return q < r * 0.98 && q > r * 0.98 - 1.6 ? iron : 0; });
                Lathe(h, 0, 0, new[] { H * 0.88, r * 0.78, H * 0.90, r * 0.72, H * 0.98, r * 0.12, H * 1.03, 0.8 }, red); int dw = Max(1, (int)(2 * u)), dh = (int)(9 * u); h.Box(-dw, (int)(4 * u), (int)(-r * 1.1), dw, (int)(4 * u) + dh, (int)(-r * 0.7), iron);
            }
            void Gate(Pen h, double u)
            {
                int U(double v) => Max(1, (int)Round(v * u)); byte red = h.C(0xb8392b), black = h.C(0x2b2a2c), stone = s.rock[2]; double w = 15 * u, r = Max(1.2, 1.9 * u); int hh = U(36);
                foreach (int k in new[] { -1, 1 }) { Rod(h, k * w * 1.06, U(1), 0, k * w * 0.94, hh, 0, r, r * 0.9, red, true); Lathe(h, k * w * 1.06, 0, new[] { -2.0, r + 2, U(3), r + 1.4 }, stone); }
                h.Box(-(int)(w * 1.12), U(26), -U(1), (int)(w * 1.12), U(29), U(1), red); h.Box(-U(1.5), U(29), -U(1), U(1.5), hh, U(1), red); h.Box(-U(3), U(28), -U(1) - 1, U(3), hh - 1, -U(1), h.C(0xc9a24a));
                for (int x = -(int)(w * 1.5); x < w * 1.5; x++) { int c = (int)(Sq(x / (w * 1.5)) * 5 * u); h.Box(x, hh - 1 + (c > 0 ? c - 1 : 0), -U(2), x + 1, hh + U(3) + c, U(2), red); h.Box(x, hh + U(3) + c, -U(2.6), x + 1, hh + U(5) + c, U(2.6), black); }
                for (int i = 0; i < 5; i++) h.Box(-U(4), -1, -U(14) + i * U(7) - U(2), U(4), 1, -U(14) + i * U(7) + U(2), stone);
                foreach (int k in new[] { -1, 1 }) { double x = k * w * 1.25; int z = -U(11); Lathe(h, x, z, new[] { -1.0, 2.6 * u, 2 * u, 2.6 * u, 2 * u, 1.3 * u, 7 * u, 1.3 * u, 7 * u, 2.4 * u, 8.5 * u, 2.4 * u, 8.5 * u, 1.7 * u, 11 * u, 1.7 * u, 11 * u, 3.4 * u, 12.6 * u, 2.4 * u, 14.6 * u, 0.7 }, stone, 0, (y, t) => y > 8.5 * u && y < 11 * u ? h.C(0xf4cf74) : stone); }
            }
            void Circle(Pen h, double u)
            {
                double R = 16 * u; int n = 9;
                for (int i = 0; i < n; i++) { double b = 2 * PI * i / n, x = Cos(b) * R, z = Sin(b) * R, w = 3.2 * u, high = (15 + 5 * Hash(i, 91, seed)) * u; h.Fill(x - w * 1.5, -2, z - w * 1.5, x + w * 1.5, high, z + w * 1.5, (px, py, pz) => { double t = -(px - x) * Sin(b) + (pz - z) * Cos(b), d = (px - x) * Cos(b) + (pz - z) * Sin(b); return Abs(t) < w * (1.05 - 0.2 * py / high) && Abs(d) < w * 0.55 ? s.rock[py > high - 2 ? 2 : i % 2] : 0; }); }
                int U(double v) => Max(1, (int)Round(v * u)); h.Box(-U(7), 0, -U(4), U(7), U(4), U(4), s.rock[1]); h.Box(-U(8), U(4), -U(5), U(8), U(6), U(5), s.rock[2]); byte rune = h.C(0x7fe0e8); for (int i = -U(6); i < U(6); i += 3) h.Box(i, U(1), -U(4) - 0, i + 1, U(3), -U(4) + 1, rune);
            }
            void Tower(Pen h, double u)
            {
                double r = 9 * u, H = 46 * u; byte st = s.rock[0], st2 = s.rock[2], dark = h.C(0x26262a), roof = h.C(0x6b3f33), wood = h.C(0x6a4a30); int row = Max(2, (int)(3 * u));
                Lathe(h, 0, 0, new[] { -2.0, r * 1.18, 5 * u, r * 1.12, 5 * u, r, H * 0.8, r * 0.94, H * 0.82, r * 1.2, H * 0.92, r * 1.2 }, st, 0, (y, t) => { double b = (t + PI) / (2 * PI) * 10 + ((int)(y / row) & 1) * 0.5; return b - Floor(b) < 0.1 && r > 6 ? st2 : (int)(y / row) % 4 == 0 ? st2 : st; });
                for (int i = 0; i < 8; i++) { double b = i * PI / 4 + 0.39; h.Fill(Cos(b) * r - 3 * u, H * 0.92, Sin(b) * r - 3 * u, Cos(b) * r + 3 * u, H, Sin(b) * r + 3 * u, (x, y, z) => { double q = Sqrt(x * x + z * z), t = Atan2(z, x) - b; return q < r * 1.2 && q > r * 0.9 && Abs(Atan2(Sin(t), Cos(t))) < 0.24 ? st2 : 0; }); }
                int dw = Max(1, (int)Round(2.4 * u)); h.Box(-dw, 0, (int)(-r * 1.2), dw, (int)(11 * u), (int)(-r * 0.75), dark); foreach (double b in new[] { 0.45, 0.62 }) h.Box(-Max(1, dw / 2), (int)(H * b), (int)(-r * 1.02) - 1, Max(1, dw / 2), (int)(H * b + 5 * u), (int)(-r * 0.8), dark);
                Rod(h, 0, H * 0.9, 0, 0, H * 1.35, 0, Max(0.8, 0.8 * u), Max(0.8, 0.7 * u), wood); h.Box(1, (int)(H * 1.18), 0, (int)(10 * u) + 1, (int)(H * 1.32), 1, h.C(0xb23a30));
            }
        }
    }

    // ---- settings ----
    // Items of a menu are written "Value|English|Русский".
    static ShapeParameter Menu(string id, string en, string ru, string[] items, int def = 0)
    {
        string[] Part(int k) => Array.ConvertAll(items, s => s.Split('|')[k]);
        return new ShapeParameter { Id = id, Label = Lang.L(en, ru), Type = ParameterType.Dropdown, Default = Part(0)[def],
            DropdownValues = Part(0), DropdownLabels = Lang.L(Part(1), Part(2)) };
    }
    static ShapeParameter Slider(string id, string en, string ru, int def, int min, int max) =>
        new ShapeParameter { Id = id, Label = Lang.L(en, ru), Default = def, Min = min, Max = max };
    static ShapeParameter Check(string id, string en, string ru, bool def) =>
        new ShapeParameter { Id = id, Label = Lang.L(en, ru), Type = ParameterType.Checkbox, Default = def };

    // What the player chose: a number, the place in a menu or 0/1, kept within the limits of the setting.
    sealed class Args
    {
        readonly Dictionary<string, object> p;
        readonly Dictionary<string, ShapeParameter> all = new Dictionary<string, ShapeParameter>();
        public Args(Dictionary<string, object> p, ShapeParameter[] list) { this.p = p; foreach (var d in list) all[d.Id] = d; }
        public int this[string id]
        {
            get
            {
                var d = all[id];
                if (d.Type == ParameterType.Checkbox) return p.GetBool(id, (bool)d.Default) ? 1 : 0;
                if (d.Type != ParameterType.Dropdown) return Clamp(p.GetInt(id, (int)d.Default), d.Min, d.Max);
                int i = Array.IndexOf(d.DropdownValues, p.GetString(id, (string)d.Default));
                return i >= 0 ? i : Array.IndexOf(d.DropdownValues, (string)d.Default);
            }
        }
        /// <summary>A size in voxels; 0 takes the life size of the chosen kind from the table.</summary>
        public int Life(string id, int least, int[] table, string kind = "kind") => this[id] > 0 ? Max(least, this[id]) : table[this[kind]];
        public bool On(string id) => this[id] != 0;
        public string Text(string id) => (p.GetString(id, (string)all[id].Default) ?? "").Trim();
    }
    // ---- drawing ----
    // A pen draws in its own coordinates; At() gives one that is moved, turned and mirrored. The front looks to -z.
    sealed class Pen
    {
        public readonly GeneratedShape S = GeneratedShape.Sparse();
        readonly Dictionary<int, byte> ids = new Dictionary<int, byte>(), same = new Dictionary<int, byte>(); // same: colours drawn as another one
        /// <summary>How far two colours may be apart (red + green + blue) and still be drawn as one; 0: every colour is its own.</summary>
        public readonly int[] Near = { 0 };
        /// <summary>Nothing is drawn or emptied below this height of the model.</summary>
        public readonly int[] Least = { int.MinValue };
        readonly int ox, oy, oz, xx = 1, xz, zx, zz = 1;
        public Pen() { }
        Pen(Pen p, int x, int y, int z, int turn, bool flip)
        {
            S = p.S; ids = p.ids; same = p.same; Near = p.Near; Least = p.Least;
            ox = p.ox + p.xx * x + p.xz * z; oy = p.oy + y; oz = p.oz + p.zx * x + p.zz * z;
            turn &= 3; int f = flip ? -1 : 1;
            int a = turn == 0 ? f : turn == 2 ? -f : 0, b = turn == 1 ? 1 : turn == 3 ? -1 : 0;
            int c = turn == 1 ? -f : turn == 3 ? f : 0, d = turn == 0 ? 1 : turn == 2 ? -1 : 0;
            xx = p.xx * a + p.xz * c; xz = p.xx * b + p.xz * d; zx = p.zx * a + p.zz * c; zz = p.zx * b + p.zz * d;
        }
        /// <summary>turn: the front of what is drawn looks to -z (0), -x (1), +z (2), +x (3).</summary>
        public Pen At(int x, int y, int z, int turn = 0, bool flip = false) => new Pen(this, x, y, z, turn, flip);
        public Pen Mirror() => new Pen(this, 0, 0, 0, 0, true);

        public byte C(int rgb)
        {
            if (ids.TryGetValue(rgb, out byte i) || same.TryGetValue(rgb, out i)) return i;
            if (Near.Length > 0 && Near[0] > 0 || ids.Count >= 250)
            {
                // a colour that is close to one already used becomes that one: fewer materials
                int best = int.MaxValue; byte one = 0; foreach (var p in ids) { int dr = (p.Key >> 16 & 255) - (rgb >> 16 & 255), dg = (p.Key >> 8 & 255) - (rgb >> 8 & 255), db = (p.Key & 255) - (rgb & 255), d = Abs(dr) + Abs(dg) + Abs(db); if (d < best) { best = d; one = p.Value; } }
                if (one != 0 && (best <= Near[0] || ids.Count >= 250)) return same[rgb] = one;
            }
            ids[rgb] = i = (byte)(ids.Count + 1);
            S.Palette[i] = new byte[] { (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255 };
            return i;
        }
        int WX(int x, int z) => ox + (xx > 0 ? x : xx < 0 ? -x - 1 : xz > 0 ? z : -z - 1);
        int WZ(int x, int z) => oz + (zz > 0 ? z : zz < 0 ? -z - 1 : zx > 0 ? x : -x - 1);
        /// <summary>The place of a column in the model.</summary>
        public void Where(int x, int z, out int wx, out int wz) { wx = WX(x, z); wz = WZ(x, z); }
        public void Set(int x, int y, int z, byte c) { if (oy + y >= Least[0]) S.Set(WX(x, z), oy + y, WZ(x, z), c); }
        public int Level => oy;
        public byte Get(int x, int y, int z) => S.Get(WX(x, z), oy + y, WZ(x, z));
        /// <summary>Box up to (not including) x1, y1, z1. Colour 0 empties it.</summary>
        public void Box(int x0, int y0, int z0, int x1, int y1, int z1, byte c)
        {
            if (oy + y0 < Least[0]) y0 = Least[0] - oy; if (x1 <= x0 || y1 <= y0 || z1 <= z0) return;
            int a = WX(x0, z0), b = WX(x1 - 1, z1 - 1), e = WZ(x0, z0), f = WZ(x1 - 1, z1 - 1);
            S.FillBox(Min(a, b), oy + y0, Min(e, f), Max(a, b) + 1, oy + y1, Max(e, f) + 1, c);
        }
        /// <summary>Timber: one of three colours by the way the grain runs, along the longest side of the box.</summary>
        public void Beam(int x0, int y0, int z0, int x1, int y1, int z1, byte[] wood)
        {
            int dx = x1 - x0, dy = y1 - y0, dz = z1 - z0;
            bool alongX = dx >= dz; if (xx == 0) alongX = !alongX;
            Box(x0, y0, z0, x1, y1, z1, dy >= dx && dy >= dz ? wood[0] : alongX ? wood[1] : wood[2]);
        }
        public byte[] Wood(int rgb) => new[] { C(rgb), C(Tint(rgb, 1.09)), C(Tint(rgb, 0.92)) };
        /// <summary>Every voxel of the box by a formula of its middle: a colour, 0 leaves what is there, -1 empties.</summary>
        public void Fill(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f)
        {
            int ax = (int)Floor(x0), ay = (int)Floor(y0), az = (int)Floor(z0), bx = (int)Ceiling(x1), by = (int)Ceiling(y1), bz = (int)Ceiling(z1);
            for (int x = ax; x < bx; x++) for (int y = ay; y < by; y++) for (int z = az; z < bz; z++)
                    {
                        int c = f(x + 0.5, y + 0.5, z + 0.5);
                        if (c != 0) Set(x, y, z, c < 0 ? (byte)0 : (byte)c);
                    }
        }
    }
    static int Tint(int rgb, double k)
    {
        int Ch(int s) => Clamp((int)Round(((rgb >> s) & 255) * k), 0, 255) << s;
        return Ch(16) | Ch(8) | Ch(0);
    }
    static double Sq(double v) => v * v;
    // ---- round and slanted shapes ----
    /// <summary>Radius at the height y of a turned profile { y0, r0, y1, r1, ... }; below or above it 0.</summary>
    static double Radius(double[] p, double y)
    {
        if (y < p[0] || y > p[p.Length - 2]) return 0;
        for (int i = 0; i + 3 < p.Length; i += 2)
            if (y <= p[i + 2] && p[i + 2] > p[i]) return p[i + 1] + (p[i + 3] - p[i + 1]) * (y - p[i]) / (p[i + 2] - p[i]);
        return p[p.Length - 1];
    }
    /// <summary>Turned body about the vertical through (cx, cz); hollow leaves walls of that thickness, open above.</summary>
    static void Lathe(Pen g, double cx, double cz, double[] prof, byte c, double hollow = 0, Func<double, double, byte> paint = null)
    {
        double r = 0; for (int i = 1; i < prof.Length; i += 2) r = Max(r, prof[i]);
        g.Fill(cx - r, prof[0], cz - r, cx + r, prof[prof.Length - 2], cz + r, (x, y, z) =>
        {
            double q = Sqrt(Sq(x - cx) + Sq(z - cz)), m = Radius(prof, y);
            if (q > m && !(m > 0.4 && Abs(x - cx) <= 0.51 && Abs(z - cz) <= 0.51) || hollow > 0 && y > prof[0] + hollow && q < m - hollow) return 0;
            return paint == null ? c : paint(y, Atan2(z - cz, x - cx));
        });
    }
    static void Ball(Pen g, double cx, double cy, double cz, double rx, double ry, double rz, byte c) =>
        g.Fill(cx - rx, cy - ry, cz - rz, cx + rx, cy + ry, cz + rz, (x, y, z) => Sq((x - cx) / rx) + Sq((y - cy) / ry) + Sq((z - cz) / rz) <= 1 ? c : 0);
    /// <summary>Round bar between two points, its radius goes from r0 to r1; flat cuts it square at the ends.</summary>
    static void Rod(Pen g, double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false)
    {
        if (Max(r0, r1) < 0.88) { Line(g, (int)Floor(x0), (int)Floor(y0), (int)Floor(z0), (int)Floor(x1), (int)Floor(y1), (int)Floor(z1), c); return; }
        double dx = x1 - x0, dy = y1 - y0, dz = z1 - z0, l = Max(1e-9, dx * dx + dy * dy + dz * dz), r = Max(r0, r1);
        g.Fill(Min(x0, x1) - r, Min(y0, y1) - r, Min(z0, z1) - r, Max(x0, x1) + r, Max(y0, y1) + r, Max(z0, z1) + r, (x, y, z) =>
        {
            double t = ((x - x0) * dx + (y - y0) * dy + (z - z0) * dz) / l;
            if (flat && (t < 0 || t > 1)) return 0;
            t = Clamp(t, 0, 1);
            return Sq(x - x0 - dx * t) + Sq(y - y0 - dy * t) + Sq(z - z0 - dz * t) <= Sq(r0 + (r1 - r0) * t) ? c : 0;
        });
    }
    /// <summary>Line one voxel thick that never touches itself only by a corner.</summary>
    static void Line(Pen g, int x0, int y0, int z0, int x1, int y1, int z1, byte c)
    {
        int dx = Abs(x1 - x0), dy = Abs(y1 - y0), dz = Abs(z1 - z0), n = Max(dx, Max(dy, dz)), px = x0, py = y0, pz = z0;
        g.Set(x0, y0, z0, c);
        for (int i = 1; i <= n; i++)
        {
            int x = x0 + (int)Round((x1 - x0) * i / (double)n), y = y0 + (int)Round((y1 - y0) * i / (double)n), z = z0 + (int)Round((z1 - z0) * i / (double)n);
            if (x != px) { px = x; g.Set(px, py, pz, c); }
            if (y != py) { py = y; g.Set(px, py, pz, c); }
            if (z != pz) { pz = z; g.Set(px, py, pz, c); }
        }
    }
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
    }
    /// <summary>Soft random hills between 0 and 1, about one hill per unit.</summary>
    static double Noise(double x, double y, int seed)
    {
        int i = (int)Floor(x), j = (int)Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
        double a = Hash(i, j, seed), b = Hash(i + 1, j, seed), c = Hash(i, j + 1, seed), d = Hash(i + 1, j + 1, seed);
        return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
    }
    static double Rough(double x, double y, int seed) => Noise(x, y, seed) * 0.57 + Noise(x * 2.1, y * 2.1, seed + 7) * 0.29 + Noise(x * 4.3, y * 4.3, seed + 13) * 0.14;
    // ---- trees ----
    /// <summary>A tree h voxels high. Kind: 0 round, 1 fir, 2 poplar, 3 palm, 4 bare, 5 pine with flat clouds, 6 cactus, 7 mushroom, 8 bush. c: trunk, leaves, light leaves, dark leaves.</summary>
    static void Tree(Pen g, double x, double y, double z, double h, int kind, int seed, byte[] c)
    {
        double R(int i) => Hash(seed, i, 99); double t = Max(0.75, h * 0.045);
        void Leaves(double cx, double cy, double cz, double r, double flat)
        {
            r = Max(1.2, r); double ry = Max(1, r * flat);
            g.Fill(cx - r, cy - ry, cz - r, cx + r, cy + ry, cz + r, (px, py, pz) =>
            {
                double dy = (py - cy) / ry, q = Sq((px - cx) / r) + dy * dy + Sq((pz - cz) / r); if (q > 1 || r > 10 && q < Sq(1 - 4 / r)) return 0;
                return dy > 0.45 ? c[2] : dy < -0.35 ? c[3] : c[1];
            });
        }
        double lean = (R(0) - 0.5) * h * 0.12, tx = x + lean, tz = z + (R(1) - 0.5) * h * 0.1;
        switch (kind)
        {
            case 0:
                Rod(g, x, y - 1, z, tx, y + h * 0.62, tz, t * 1.25, t * 0.7, c[0]);
                if (h < 12) { Leaves(tx, y + h * 0.68, tz, h * 0.32, 1); break; }
                Leaves(tx, y + h * 0.74, tz, h * 0.27, 0.92);
                int n = 4 + (int)(R(2) * 2);
                for (int i = 0; i < n; i++)
                {
                    double a = 2 * PI * (i + R(3)) / n, d = h * (0.19 + 0.06 * R(10 + i)), by = y + h * (0.53 + 0.13 * R(20 + i));
                    Rod(g, x + lean * 0.5, y + h * 0.36, z, tx + Cos(a) * d, by, tz + Sin(a) * d, t * 0.7, t * 0.45, c[0]);
                    Leaves(tx + Cos(a) * d, by, tz + Sin(a) * d, h * (0.17 + 0.05 * R(30 + i)), 0.85);
                }
                break;
            case 1:
                Rod(g, x, y - 1, z, x, y + h * 0.8, z, t, t * 0.6, c[0]);
                int tiers = Clamp((int)(h / 6), 3, 9); double low = y + h * 0.14, all = h * 0.86;
                for (int i = 0; i < tiers; i++)
                {
                    double y0 = low + all * i / tiers * 0.92, r = h * 0.235 * (1 - i / (tiers + 0.4)) + 0.6, th = all / tiers * 1.45;
                    g.Fill(x - r, y0, z - r, x + r, Min(y + h, y0 + th), z + r, (px, py, pz) => { double k = (py - y0) / th, q = Sqrt(Sq(px - x) + Sq(pz - z)); return q <= r * (1 - k * 0.8) + 0.2 ? k < 0.22 ? c[3] : k > 0.62 || q < r * 0.3 ? c[1] : c[2] : 0; });
                }
                Rod(g, x, y + h * 0.9, z, x, y + h, z, 0.7, 0.5, c[2]);
                break;
            case 2:
                Rod(g, x, y - 1, z, x, y + h * 0.3, z, t, t, c[0]); Leaves(x, y + h * 0.56, z, Max(1.5, h * 0.13), h * 0.44 / Max(1.5, h * 0.13));
                break;
            case 3:
                double px0 = x, py0 = y - 1, pz0 = z, bend = h * 0.22; double ang = R(0) * 2 * PI;
                for (int i = 1; i <= 6; i++) { double k = i / 6.0, qx = x + Cos(ang) * bend * k * k, qz = z + Sin(ang) * bend * k * k, qy = y + h * 0.8 * k; Rod(g, px0, py0, pz0, qx, qy, qz, t * 1.1, t * 0.9, c[0]); px0 = qx; py0 = qy; pz0 = qz; }
                for (int i = 0; i < 7; i++)
                {
                    double a = 2 * PI * i / 7 + R(1), l = h * 0.36; double ax = px0, ay = py0, az = pz0;
                    for (int k = 1; k <= 5; k++) { double s = k / 5.0, bx = px0 + Cos(a) * l * s, bz = pz0 + Sin(a) * l * s, by = py0 + h * 0.13 * Sin(s * 2.4) * 1.4 - s * s * h * 0.12; Rod(g, ax, ay, az, bx, by, bz, Max(0.8, h * 0.035 * (1.2 - s)), Max(0.7, h * 0.03 * (1.1 - s)), i % 2 == 0 ? c[1] : c[2]); ax = bx; ay = by; az = bz; }
                }
                Ball(g, px0, py0 - 0.5, pz0, Max(1, h * 0.05), Max(1, h * 0.05), Max(1, h * 0.05), c[3]);
                break;
            case 4:
                Rod(g, x, y - 1, z, tx, y + h * 0.62, tz, t * 1.25, t * 0.7, c[0]);
                for (int i = 0; i < 6; i++)
                {
                    double a = 2.4 * i + R(4), s = 0.32 + 0.07 * i, l = h * (0.34 - 0.03 * i), bx = x + lean * s * 1.4, by = y + h * s, ex = bx + Cos(a) * l * 0.7, ey = by + l * 0.8, ez = z + Sin(a) * l * 0.7;
                    Rod(g, bx, by, z, ex, ey, ez, t * 0.7, Max(0.7, t * 0.4), c[0]); if (h > 14) Rod(g, (bx + ex) / 2, (by + ey) / 2, (z + ez) / 2, (bx + ex) / 2 + Cos(a + 1) * l * 0.35, ey, (z + ez) / 2 + Sin(a + 1) * l * 0.35, Max(0.7, t * 0.45), 0.7, c[0]);
                }
                break;
            case 5:
                double qx0 = x, qy0 = y - 1, qz0 = z; double dir = R(5) * 2 * PI;
                for (int i = 1; i <= 4; i++) { double k = i / 4.0, nx = x + Cos(dir + i * 1.9) * h * 0.09 * (i < 4 ? 1 : 0.3), nz = z + Sin(dir + i * 1.9) * h * 0.09, ny = y + h * 0.82 * k; Rod(g, qx0, qy0, qz0, nx, ny, nz, t * (1.5 - k * 0.6), t * (1.2 - k * 0.6), c[0]); double a = dir + i * 1.9, d = i == 4 ? 0 : h * 0.26; if (i > 1) { Rod(g, nx, ny, nz, nx + Cos(a) * d, ny + h * 0.04, nz + Sin(a) * d, t * 0.7, t * 0.6, c[0]); Leaves(nx + Cos(a) * d, ny + h * 0.08, nz + Sin(a) * d, h * (0.25 - 0.02 * i), 0.38); } else { Rod(g, nx, ny, nz, nx - Cos(a) * h * 0.26, ny + h * 0.12, nz - Sin(a) * h * 0.26, t * 0.7, t * 0.6, c[0]); Leaves(nx - Cos(a) * h * 0.26, ny + h * 0.16, nz - Sin(a) * h * 0.26, h * 0.18, 0.4); } qx0 = nx; qy0 = ny; qz0 = nz; }
                break;
            case 6:
                double w = Max(1, h * 0.1); Rod(g, x, y - 1, z, x, y + h - w, z, w, w, c[1]);
                foreach (int s in new[] { -1, 1 }) { double ay = y + h * (s < 0 ? 0.42 : 0.55), ax = x + s * h * 0.24; Rod(g, x, ay, z, ax, ay, z, w * 0.75, w * 0.75, c[1]); Rod(g, ax, ay, z, ax, ay + h * 0.26, z, w * 0.75, w * 0.75, c[2]); }
                break;
            case 7:
                Rod(g, x, y - 1, z, tx, y + h * 0.72, z, t * 2, t * 1.4, c[3]); double cr = h * 0.36;
                g.Fill(tx - cr, y + h * 0.62, z - cr, tx + cr, y + h, z + cr, (px, py, pz) => { double k = (py - y - h * 0.62) / (h * 0.38), q = Sqrt(Sq(px - tx) + Sq(pz - z)) / cr; if (q * q + k * k > 1 || k < 0.12 && q < 0.8 && k >= 0) return k < 0.12 && q < 0.8 ? c[3] : 0; double a = Atan2(pz - z, px - tx) * 5 / PI; return Sq(a - Round(a)) * 12 + Sq((q - 0.62) * 5) < 0.6 || q < 0.2 ? c[3] : c[1]; });
                break;
            default:
                Leaves(x, y + h * 0.35, z, h * 0.6, 0.8);
                break;
        }
    }
    /// <summary>
    /// Nothing hangs in the air: crumbs (up to max voxels that touch nothing by a face) go away; bigger loose pieces, up to
    /// tie voxels, are tied when they touch the rest by an edge or a corner or stand one voxel away, and else fall on what is below.
    /// </summary>
    static void Crumbs(GeneratedShape s, int max = 6, int tie = 1600, bool fall = true)
    {
        int[] dx = { 1, -1, 0, 0, 0, 0 }, dy = { 0, 0, 1, -1, 0, 0 }, dz = { 0, 0, 0, 0, 1, -1 };
        var thin = new List<(int x, int y, int z)>();       // a small piece always has a voxel with two neighbours or fewer
        int low = int.MaxValue;
        s.Visit((x, y, z, c) =>
        {
            if (y < low) low = y; int n = 0; for (int i = 0; i < 6 && n < 3; i++) if (s.Get(x + dx[i], y + dy[i], z + dz[i]) != 0) n++;
            if (n < 3) thin.Add((x, y, z));
        });
        if (thin.Count > 1000000) tie = max;
        static long Key(int x, int y, int z) => ((long)(x + 100000) << 40) + ((long)(y + 100000) << 20) + z + 100000;
        var body = new HashSet<long>(); var mine = new HashSet<long>(); var piece = new List<(int x, int y, int z)>(); var links = new List<(int x, int y, int z, byte c)>();
        for (int pass = 0; pass < 8; pass++)
        {
            body.Clear(); links.Clear(); bool fell = false; int seeds = thin.Count;
            for (int t = 0; t < seeds; t++)
            {
                var v = thin[t]; if (s.Get(v.x, v.y, v.z) == 0 || body.Contains(Key(v.x, v.y, v.z))) continue;
                piece.Clear(); mine.Clear(); piece.Add(v); mine.Add(Key(v.x, v.y, v.z)); bool loose = true;
                for (int q = 0; q < piece.Count && loose; q++)
                    for (int i = 0; i < 6 && loose; i++)
                    {
                        int x = piece[q].x + dx[i], y = piece[q].y + dy[i], z = piece[q].z + dz[i];
                        if (s.Get(x, y, z) == 0 || !mine.Add(Key(x, y, z))) continue;
                        loose = !body.Contains(Key(x, y, z)) && piece.Count < Math.Max(max, tie); piece.Add((x, y, z));
                    }
                if (loose && piece.Count <= max) { foreach (var (x, y, z) in piece) s.Set(x, y, z, 0); continue; }
                if (loose && !piece.Exists(w => w.y <= low + 1) && !Link() && fall && Fall()) { fell = true; thin.Add(piece[0]); }      // what stands on the ground may stay apart
                foreach (var (x, y, z) in piece) body.Add(Key(x, y, z));
            }
            foreach (var (x, y, z, c) in links) s.Set(x, y, z, c);
            if (links.Count == 0 && !fell) break;
        }
        bool Link()
        {
            for (int far = 2; far <= 3; far++)
                foreach (var (x, y, z) in piece)
                {
                    byte c = s.Get(x, y, z);
                    for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) for (int k = -1; k <= 1; k++)
                            {
                                if (i * i + j * j + k * k != far || s.Get(x + i, y + j, z + k) == 0 || mine.Contains(Key(x + i, y + j, z + k))) continue;
                                if (j != 0) links.Add((x, y + j, z, c)); else links.Add((x + i, y, z, c));
                                if (far == 3) links.Add((x + i, y + j, z, c));
                                return true;
                            }
                }
            foreach (var (x, y, z) in piece)
                for (int i = 0; i < 6; i++)
                    if (s.Get(x + 2 * dx[i], y + 2 * dy[i], z + 2 * dz[i]) != 0 && !mine.Contains(Key(x + 2 * dx[i], y + 2 * dy[i], z + 2 * dz[i]))) { links.Add((x + dx[i], y + dy[i], z + dz[i], s.Get(x, y, z))); return true; }
            return false;
        }
        bool Fall()
        {
            int far = 48, down = far, foot = int.MaxValue; foreach (var w in piece) foot = Math.Min(foot, w.y);
            foreach (var (x, y, z) in piece)
                for (int i = 1; i < down; i++) if (s.Get(x, y - i, z) != 0 && !mine.Contains(Key(x, y - i, z))) { down = i; break; }
            down = Math.Min(down, foot - low + 1); if (down >= far || down < 2) return false;
            var was = new List<byte>(); foreach (var (x, y, z) in piece) { was.Add(s.Get(x, y, z)); s.Set(x, y, z, 0); }
            for (int i = 0; i < piece.Count; i++) { var (x, y, z) = piece[i]; piece[i] = (x, y - down + 1, z); s.Set(x, y - down + 1, z, was[i]); }
            return true;
        }
    }
}
