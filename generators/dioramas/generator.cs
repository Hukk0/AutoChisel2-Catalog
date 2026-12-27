using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class DioramaGenerator : IShapeGenerator
{
    public string Name => "Diorama";
    public string DisplayName => Lang.L("Miniature world, diorama", "Миниатюрный мир, диорама");
    public string Description => Lang.L(
        "A small land on a tray: a castle on the lake, a harbour, a winter village, a desert with pyramids, Japan, a Greek island, a jungle with a volcano, autumn. Houses stand along the roads. Size is the side in voxels, 16 per block.",
        "Маленькая страна на подставке: замок на озере, порт, зимняя деревня, пустыня с пирамидами, Япония, греческий остров, джунгли с вулканом, осень. Дома стоят вдоль дорог. Размер — сторона в вокселях, 16 на блок.");

    static readonly string[] Themes = { "Castle|Castle on the lake|Замок на озере", "Harbour|Harbour with a lighthouse|Порт с маяком", "Winter|Winter village|Зимняя деревня", "Desert|Oasis and pyramids|Оазис и пирамиды", "Japan|Japan, spring|Япония весной", "Greece|Greek island|Греческий остров", "Jungle|Jungle and volcano|Джунгли и вулкан", "Autumn|Autumn with an abbey|Осень и аббатство" };
    static readonly string[] Bases = { "Cut|Cut out of the ground|Срез земли", "Tray|Wooden tray|Деревянный поддон", "Stone|Stone plinth|Каменный постамент" };

    public ShapeParameter[] Parameters => new[] {
        Menu("theme", "Land", "Местность", Themes), Slider("size", "Side, voxels", "Сторона, вокс.", 64, 32, 384), Menu("shape", "Outline", "Форма", new[] { "Square|Square|Квадрат", "Round|Round|Круг", "Hexagon|Hexagon|Шестиугольник" }), Menu("base", "Base", "Основание", Bases, 1), Slider("mountain", "Mountain, %", "Гора, %", 100, 0, 200), Slider("houses", "Houses", "Дома", 11, 0, 40), Slider("trees", "Trees", "Деревья", 60, 0, 250),
        Check("landmark", "Castle, temple, pyramid", "Замок, храм, пирамида", true), Check("fields", "Fields and flocks", "Поля и стада", true), Check("ships", "Ships and boats", "Корабли и лодки", true), Check("mill", "Windmill", "Мельница", true), Slider("seed", "Variant", "Вариант", 1, 1, 999) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Land(new Args(p, Parameters)).Build();

    // One unit is 1/128 of the side; the land reaches from -64 to 64, the front is at -64, the ground lies about 8 units high.
    sealed class Land
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int N, theme, seed, shape; readonly double u, mir; double[,] h; byte[,] kind; bool[,] busy; const double Water = 6;
        // grass, second grass, soil, rock, second rock, top of the mountain, shore, water, foam, road
        static readonly int[][] Colours = {
            new[] { 0x7fa24a, 0x8fb056, 0x7a5637, 0x74726f, 0x8a8783, 0xf1f3f4, 0xcdb883, 0x4f93c4, 0xbfe0ee, 0xb09a72 }, new[] { 0x7fa653, 0x90b562, 0x7a5c3f, 0x7e7a74, 0x949088, 0xa5b56a, 0xe2cd95, 0x2f7fae, 0xc9e8ef, 0xa9a196 }, new[] { 0xeef2f5, 0xdfe7ee, 0x6d5643, 0x6f7580, 0x8a909a, 0xffffff, 0xd3dfe8, 0xa9d2e8, 0xe6f5fb, 0xb9b0a4 }, new[] { 0xe0c17f, 0xd6b36d, 0xc09a5c, 0xb58c56, 0xc7a06a, 0xe8cd92, 0x8fa850, 0x3f9fae, 0xbfe6e2, 0xc6a568 },
            new[] { 0x88b05a, 0x9abf6a, 0x74553c, 0x6e7383, 0x838899, 0xf6f7fa, 0xd9c9a0, 0x4c8fb5, 0xc6e4ec, 0xc9b58c }, new[] { 0xa9ab5f, 0xbab66e, 0xa98a5f, 0xb8a98c, 0xcabd9f, 0xc9c08a, 0xeadcb0, 0x2a86b8, 0xd2eff2, 0xd9cdb0 }, new[] { 0x4f8a3e, 0x5f9b48, 0x6a4a30, 0x54494a, 0x695b58, 0x54494a, 0xc9b27a, 0x3f9a8e, 0xc4ead9, 0xa3835a }, new[] { 0xb79a4a, 0xc7a955, 0x74502f, 0x7b7672, 0x908b86, 0xeef0f0, 0xbda878, 0x4a83a8, 0xc4dde8, 0x9f8a68 } };
        static readonly double[][] Peaks = { new[] { 32.0, 40, 42, 46 }, new[] { 6.0, 56, 52, 22 }, new[] { 32.0, 40, 44, 42 }, new[] { 0.0, 0, 1, 0 }, new[] { 8.0, 48, 59, 50 }, new[] { 6.0, 20, 46, 22 }, new[] { 28.0, 36, 46, 42 }, new[] { 32.0, 40, 44, 38 } };
        static readonly double[] None = new double[0];
        // roads of the lands: points x, z
        static readonly double[][][] Roads = {
            new[] { new[] { -70.0, -40, -36, -39, -10, -40, 26, -40, 70, -36 }, new[] { -10.0, -40, -10, -14 }, new[] { 30.0, -40, 32, -16, 44, 0, 70, 4 }, new[] { 10.0, -40, 12, -70 } }, new[] { new[] { -70.0, 6, -20, 4, 24, 6, 70, 12 }, new[] { -2.0, 5, -4, 26, -12, 40, -14, 70 }, new[] { 34.0, 7, 36, 26, 52, 34, 70, 36 } }, null, new[] { new[] { -70.0, -42, -16, -42, 40, -44, 70, -46 }, new[] { -18.0, -42, -18, -6 }, new[] { 38.0, -44, 40, -8, 44, 14, 70, 20 } },
            new[] { new[] { 70.0, -48, 24, -46, 22, -14, 34, -2 }, new[] { 22.0, -14, 10, 6, -30, 10, -70, 8 }, new[] { 22.0, -24, -16, -24 } }, new[] { new[] { -40.0, -20, -14, -34, 20, -32, 40, -14 }, new[] { -6.0, -34, -4, -14, 6, -2, 6, 8 }, new[] { -4.0, -14, -34, 4 } }, new[] { new[] { -70.0, -40, -28, -38, 20, -40, 70, -36 }, new[] { -28.0, -38, -28, -10 }, new[] { 34.0, -39, 36, -70 } }, null };
        static readonly double[][] Fields = { new[] { 47.0, -53, 20, 15, -50, 24, 22, 22, -28, -55, 22, 14 }, new[] { 48.0, 50, 20, 16, -44, 30, 24, 18 }, new[] { -50.0, 24, 20, 20 }, new[] { 50.0, -22, 14, 18 }, new[] { 48.0, -24, 20, 18, -44, 28, 26, 18, -40, 50, 20, 12 }, new[] { 26.0, -18, 12, 9 }, new[] { 48.0, -54, 18, 14 }, new[] { 47.0, -53, 20, 15, -50, 24, 22, 22, -28, -55, 22, 14 } };
        double[] peak, spot; double spotR, snow; byte[] col = new byte[10]; byte white, dark, wood, wood2, stone, stone2, glow, red, blue, gold, black;

        public Land(Args a)
        {
            this.a = a; theme = a["theme"]; N = a["size"]; u = N / 128.0; seed = a["seed"]; shape = a["shape"]; mir = seed % 2 == 0 ? -1 : 1; for (int i = 0; i < 10; i++) col[i] = g.C(Colours[theme][i]); white = g.C(0xf0ede4); dark = g.C(0x3b322f); wood = g.C(0x7d5636); wood2 = g.C(0x96693f); stone = g.C(0x8f8b84); stone2 = g.C(0xa5a199); glow = g.C(0xf0c75a); red = g.C(0xb03a30); blue = g.C(0x3f6fb0); gold = g.C(0xd6ab45); black = g.C(0x2a2729);
            peak = Peaks[theme]; double[][] at = { new[] { -10.0, 0 }, new[] { 46.0, -32 }, new[] { -10.0, 0 }, new[] { -18.0, 20 }, new[] { 38.0, 8 }, new[] { 6.0, 20 }, new[] { -28.0, 8 }, new[] { -10.0, 0 } }; spot = at[theme]; spotR = new[] { 15.5, 9, 15, 27, 9, 14, 18, 15.5 }[theme]; snow = theme == 4 ? 34 : theme == 2 ? 12 : theme == 7 ? 32 : 28;
        }
        static int I(double v) => (int)Round(v);
        int Q(double v) => (int)Round(v * u);
        int Q1(double v) => Max(1, (int)Round(v * u));
        double Edge(double x, double z) => shape == 0 ? Max(Abs(x), Abs(z)) - 64 : shape == 1 ? Sqrt(x * x + z * z) - 64 : Max(Abs(z), Abs(z) * 0.5 + Abs(x) * 0.866) - 60;
        int Cell(double v) => (int)Floor(v * u + N / 2.0);
        bool Has(int i, int j) => i >= 0 && j >= 0 && i < N && j < N;
        double High(double x, double z) { int i = Clamp(Cell(x), 0, N - 1), j = Clamp(Cell(z), 0, N - 1); return h[i, j]; }
        byte Kind(double x, double z) { int i = Cell(x), j = Cell(z); return Has(i, j) ? kind[i, j] : (byte)9; }
        static double Way(double[] p, double x, double z, double m) { double best = 1e9; for (int i = 0; i + 3 < p.Length; i += 2) { double ax = p[i] * m, az = p[i + 1], bx = p[i + 2] * m - ax, bz = p[i + 3] - az, t = Clamp(((x - ax) * bx + (z - az) * bz) / (bx * bx + bz * bz + 1e-9), 0, 1); best = Min(best, Sq(x - ax - bx * t) + Sq(z - az - bz * t)); } return Sqrt(best); }
        double[][] MyRoads => Roads[theme] ?? Roads[0];
        bool Islet => theme == 0 || theme == 2 || theme == 7;

        // below zero in the water, otherwise the distance to it
        double Shore(double x, double z)
        {
            double m = mir * x, w = 1.2 * Sin(x * 0.23 + seed) + 1.0 * Sin(z * 0.31 + 2), d = 1e9; double Lake(double cx, double cz, double rx, double rz) => (Sqrt(Sq((m - cx) / rx) + Sq((z - cz) / rz)) - 1) * Min(rx, rz) + w; double River(double width, params double[] p) => Way(p, m, z, 1) - width / 2 + w * 0.5;
            switch (theme)
            {
                case 1: d = z + 13 - 6 * Sin(m * 0.06 + 1) + w; d = Max(d, 11.5 - Sqrt(Sq(m - 46) + Sq(z + 32)) + w); d = Max(d, 5 - Way(new[] { 46.0, -32, 50, -4 }, m, z, 1) + w); break;
                case 3: d = Lake(12, -22, 17, 11); break;
                case 4: d = Min(Lake(-18, -26, 32, 24), River(9, -20, -44, -26, -70)); d = Max(d, 8 - Sqrt(Sq(m + 22) + Sq(z + 24))); break;
                case 5: d = 51 + 5 * Sin(Atan2(z, m) * 3 + seed) + 3 * Sin(Atan2(z, m) * 7) - Sqrt(m * m * 0.95 + z * z * 1.06); break;
                case 6: d = River(8, 16, 14, 4, -6, 10, -30, -4, -70); break;
                default: d = Min(Lake(-10, 0, 33, 27), Min(River(6, 25, 24, 20, 12, 8, 6), River(9, -30, -6, -46, -10, -70, -18))); d = Max(d, spotR + 1.4 - Sqrt(Sq(m - spot[0]) + Sq(z - spot[1]))); break;
            }
            return d;
        }
        void Terrain()
        {
            h = new double[N, N]; kind = new byte[N, N]; busy = new bool[N, N]; double big = a["mountain"] / 100.0, M = peak[3] * big; for (int i = 0; i < N; i++) for (int j = 0; j < N; j++)
                {
                    double x = (i + 0.5 - N / 2.0) / u, z = (j + 0.5 - N / 2.0) / u, m = x * mir; if (Edge(x, z) > 0) { kind[i, j] = 9; continue; } double y = 7.6 + 3.4 * Noise(x / 26 + 5, z / 26, seed) * (theme == 5 ? 0.4 : 1), d = Sqrt(Sq(m - peak[0]) + Sq(z - peak[1])) / peak[2]; bool rock = false;
                    if (theme == 3) { double r = Abs(Sin(x * 0.07 + 1.4 * Noise(x / 22, z / 22, seed) * 2 + z * 0.045)); y = 7.6 + 6.5 * Pow(r, 1.6) * Clamp((z + 20) / 50, 0.25, 1) * Max(0.2, big); }
                    if (d < 1 && M > 0)
                    {
                        double k = 1 - d, up; if (theme == 4) up = M * Pow(k, 1.75); else if (theme == 6) { up = M * Pow(k, 1.45); double rim = M * 0.70; if (up > rim) up = rim - Min(6, (up - rim) * 1.3); } else if (theme == 5) up = M * Pow(k, 0.85); else if (theme == 1) up = M * k * k * (3 - 2 * k) * (0.7 + 0.6 * Noise(x / 16, z / 16, seed + 3)); else { double ridge = 1 - Abs(Rough(x / 15, z / 15, seed + 4) * 2 - 1); up = M * Pow(k, 1.12) * (0.62 + 0.50 * ridge); }
                        if (theme == 4 || theme == 6) up *= 1 + 0.10 * Sin(Atan2(z - peak[1], m - peak[0]) * 9) * k * (1 - k) * 3; y += up; rock = up > (theme == 4 ? 9 : theme == 1 || theme == 5 ? 99 : 6);
                    }
                    if (theme == 5) y = Floor(y / 3.4) * 3.4 + 0.6; double s = Shore(x, z); byte t = 0; if (s < 0) { y = Max(3, Water - 1.4 + s * 0.4); t = 1; } else { double low = Water + 1.1 + s * (rock ? 1.4 : 0.55); if (y > low) y = low; if (s < (theme == 5 ? 3 : 2.0) && y < Water + 3) t = 4; } if (t == 0 && rock) t = 5; if (theme == 1 && Sqrt(Sq(m - 46) + Sq(z + 32)) < 13 && t != 1) { y = Max(y, 13 - Sqrt(Sq(m - 46) + Sq(z + 32)) * 0.35 + 2 * Noise(x / 4, z / 4, seed)); t = 5; }
                    h[i, j] = y; kind[i, j] = t;
                }
        }
        // makes the ground even for a building
        void Even(double x, double z, double r, double level) { int R = (int)((r + 5) * u) + 1, ci = Cell(x), cj = Cell(z); for (int i = ci - R; i <= ci + R; i++) for (int j = cj - R; j <= cj + R; j++) if (Has(i, j) && kind[i, j] != 9 && kind[i, j] != 1) { double d = Sqrt(Sq(i - ci) + Sq(j - cj)) / u, k = Clamp((d - r) / 5, 0, 1); h[i, j] = level + (h[i, j] - level) * k; } }
        void Take(double x, double z, double w, double d) { int i0 = Cell(x - w), i1 = Cell(x + w), j0 = Cell(z - d), j1 = Cell(z + d); for (int i = i0; i <= i1; i++) for (int j = j0; j <= j1; j++) if (Has(i, j)) busy[i, j] = true; }
        bool Free(double x, double z, double w, double d, bool dry = true) { int i0 = Cell(x - w), i1 = Cell(x + w), j0 = Cell(z - d), j1 = Cell(z + d); int step = Max(1, (int)(u)); for (int i = i0; i <= i1; i += step) for (int j = j0; j <= j1; j += step) if (!Has(i, j) || busy[i, j] || kind[i, j] == 9 || dry && (kind[i, j] == 1 || kind[i, j] == 2)) return false; return true; }

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)(N * (double)N * 7 * u)); Terrain(); bool mark = a.On("landmark"); double sx = spot[0] * mir, sz = spot[1]; var jobs = new List<Action>();
            if (mark || Islet) { double level = Islet ? 8.8 : theme == 1 ? 15 : theme == 4 ? 13 : Max(9, Floor(High(sx, sz))); if (theme == 5) level = High(sx, sz); Even(sx, sz, spotR, level); if (mark) { Take(sx, sz, spotR, spotR); jobs.Add(() => Landmark(On(sx, sz, 0))); } }
            // roads
            foreach (var r in MyRoads) for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) if (kind[i, j] != 9 && kind[i, j] != 1) { double x = (i + 0.5 - N / 2.0) / u, z = (j + 0.5 - N / 2.0) / u; if (Way(r, x, z, mir) < 1.7) { kind[i, j] = 2; } }
            foreach (var r in MyRoads) Bridges(r, jobs); if (theme == 1) { foreach (double px in new[] { -30.0, 6 }) { double x = px * mir; var line = new[] { px, -8.0, px, -46 }; Pier(line, jobs); } }
            if (a.On("mill") && theme != 2 && theme != 3 && theme != 4 && theme != 6) foreach (var p in theme == 5 ? new[] { new[] { 37.0, 6 }, new[] { 32.0, 22 } } : theme == 1 ? new[] { new[] { -46.0, 26 } } : new[] { new[] { 52.0, -16 } }) { double x = p[0] * mir, z = p[1]; if (Edge(x, z) > -6 || !Free(x, z, 4, 4)) continue; double y = Max(High(x, z), 11); Even(x, z, 4.4, y); Take(x, z, 6, 6); jobs.Add(() => Mill(On(x, z, 0))); }
            if (theme == 5) { double x = -26 * mir, z = -4; if (Free(x, z, 5, 6)) { Even(x, z, 6, High(x, z)); Take(x, z, 6, 7); jobs.Add(() => Dome(On(x, z, 0))); } } if (theme == 1) { double x = -10 * mir - 9 * mir, z = 34; if (Free(x, z, 6, 8)) { Even(x, z, 8, High(x, z)); Take(x, z, 6, 9); jobs.Add(() => Church(On(x, z, 0), 0.62, false)); } }
            if (a.On("fields")) { var f = Fields[theme]; for (int i = 0; i + 3 < f.Length; i += 4) Field(f[i] * mir, f[i + 1], f[i + 2] / 2, f[i + 3] / 2, i / 4, jobs); } Village(jobs); Draw(); Frame(); foreach (var job in jobs) job(); if (a.On("ships")) Fleet(); if (theme == 4) Shrine(); Woods(); Crumbs(g.S, 5); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        Pen On(double x, double z, int turn) => g.At(I(x * u), I(High(x, z) * u), I(z * u), turn);

        // ---- ground ----
        void Draw()
        {
            int o = -N / 2; int soil = Q1(2.4); double M = peak[3] * a["mountain"] / 100.0; byte lava = g.C(0xe86a24), lava2 = g.C(0xf6b03c), crop0 = g.C(theme == 7 ? 0xb87f35 : theme == 4 ? 0x6fa8c0 : theme == 2 ? 0xd3dbe2 : 0xd8b545), crop1 = g.C(theme == 4 ? 0x7dba57 : theme == 2 ? 0xb9a58c : 0x5f8f3f);
            for (int i = 0; i < N; i++) for (int j = 0; j < N; j++)
                {
                    byte k = kind[i, j]; if (k == 9) continue; double x = (i + 0.5 - N / 2.0) / u, z = (j + 0.5 - N / 2.0) / u, m = x * mir; int top = Max(1, I(h[i, j] * u)); byte c, under = col[2]; int deep = soil;
                    if (k == 1) { g.Box(o + i, 0, o + j, o + i + 1, top, o + j + 1, theme == 5 || theme == 1 || theme == 3 ? col[6] : col[2]); double s = -Shore(x, z); bool foam = s < 0.9 && (theme == 1 || theme == 5) || theme != 2 && Sin(x * 0.35 + Sin(z * 0.2) * 1.5) + Sin(z * 0.55) > 1.86; int w = I(Water * u); g.Box(o + i, top, o + j, o + i + 1, w, o + j + 1, col[7]); if (foam) g.Set(o + i, w - 1, o + j, col[8]); continue; }
                    bool patch = Noise(x / 11, z / 11, seed + 9) > 0.56; if (k == 5)
                    {
                        double y = h[i, j]; under = col[3]; double cap = snow + 4 * Sin(Atan2(z - peak[1], m - peak[0]) * 7) + 4 * Noise(x / 5, z / 5, seed + 2); bool face = Noise(x / 6, z / 6 + y / 7, seed + 5) > 0.55; c = y > cap && theme != 6 && theme != 1 ? col[5] : face ? col[4] : col[3]; if (theme == 6) { double d = Sqrt(Sq(m - peak[0]) + Sq(z - peak[1])); if (d < peak[2] * 0.24 && M > 12 && y < 9 + M * 0.68) c = under = d < peak[2] * 0.12 ? lava2 : lava; else { double ang = Abs(Sq(m - peak[0] + (peak[1] - z) * (0.55 + 0.10 * Sin(z * 0.3)))); if (z < peak[1] && ang < 3 && y > 9 + M * 0.16) c = under = ang < 0.7 ? lava2 : lava; else if (y < 9 + M * 0.24) c = patch ? col[1] : col[0]; } }
                        else if (y < 17 && theme != 1 && !face) c = patch ? col[1] : col[0]; if (Islet && M > 14 && y > 11) { double t = Clamp((peak[1] - z) / (peak[1] - 20), 0, 1), px = peak[0] + (25 - peak[0]) * t + 1.4 * Sin(z * 0.5); if (Abs(m - px) < 1.9 + t * 1.6 && z < peak[1] - 6 && z > 18) { c = Abs(m - px) < 0.7 + t * 0.6 ? col[8] : col[7]; under = c; busy[i, j] = true; } }
                    }
                    else c = k == 2 ? col[9] : k == 4 ? col[6] : k == 6 ? crop0 : k == 7 ? crop1 : k == 8 ? col[2] : patch ? col[1] : col[0]; g.Box(o + i, 0, o + j, o + i + 1, Max(0, top - deep), o + j + 1, col[3]); g.Box(o + i, Max(0, top - deep), o + j, o + i + 1, top, o + j + 1, under); g.Set(o + i, top - 1, o + j, c); if (k == 5 && c == col[5]) g.Box(o + i, Max(0, top - Q1(2.4)), o + j, o + i + 1, top, o + j + 1, c);
                }
        }
        void Frame()
        {
            int b = a["base"]; if (b == 0) return; double wide = b == 1 ? 3 : 4.4; int R = N / 2 + I(wide * u) + 1; byte f0 = b == 1 ? g.C(0x5f3b26) : g.C(0x8b8780), f1 = b == 1 ? g.C(0x774c31) : g.C(0xa4a099); int bottom = -Q1(b == 1 ? 1.6 : 6), lip = I(8.6 * u);
            for (int i = -R; i < R; i++) for (int j = -R; j < R; j++) { double e = Edge((i + 0.5) / u, (j + 0.5) / u); if (e > wide) continue; if (b == 1) { if (e <= 0) g.Box(i, bottom, j, i + 1, 0, j + 1, f0); else g.Box(i, bottom, j, i + 1, e > wide - 1 ? lip - Q1(1) : lip, j + 1, e > wide - 1 ? f0 : f1); } else { if (e < 2.2) g.Box(i, -Q1(3), j, i + 1, 0, j + 1, f1); g.Box(i, bottom, j, i + 1, -Q1(3), j + 1, f0); } }
            if (b == 1) { int z = I(-(shape == 2 ? 60 : 64) * u - wide * u); int w = Q(11), y0 = Q(1.6), y1 = Q(6); g.Box(-w, y0, z - Q1(0.8), w, y1, z + 1, gold); if (y1 - y0 > 3) for (int x = -w + 2; x < w - 2; x++) if (Hash(x, 3, seed) < 0.7) g.Set(x, (y0 + y1) / 2, z - Q1(0.8), dark); }
        }
        void Field(double x, double z, double w, double d, int n, List<Action> jobs)
        {
            if (!Free(x, z, w, d) || Edge(x - w, z - d) > -1 || Edge(x + w, z + d) > -1 || Edge(x - w, z + d) > -1 || Edge(x + w, z - d) > -1) return; double level = Round(High(x, z)); bool flock = n == 1 && theme != 4; Even(x, z, Max(w, d) + 1, level); Take(x, z, w + 1, d + 1); int i0 = Cell(x - w), i1 = Cell(x + w), j0 = Cell(z - d), j1 = Cell(z + d); for (int i = i0; i < i1; i++) for (int j = j0; j < j1; j++) { h[i, j] = level; if (!flock) kind[i, j] = (byte)((n % 2 == 0 ? j - j0 : i - i0) / Q1(1.6) % 2 == 0 ? 8 : theme == 4 ? (n == 0 ? 6 : 7) : i < (i0 + i1) / 2 ? 6 : 7); if (theme == 4 && (i - i0 < Q1(1) || j - j0 < Q1(1) || i1 - i <= Q1(1) || j1 - j <= Q1(1) || Abs(i - (i0 + i1) / 2) < Q1(0.6))) kind[i, j] = 8; }
            if (theme == 4) return; jobs.Add(() =>
            {
                int y = I(level * u), o = -N / 2; int step = Q1(2.6), hh = Q1(1.8); for (int i = i0; i <= i1; i++) foreach (int j in new[] { j0, j1 }) { if (i > (i0 + i1) / 2 - Q1(1.4) && i < (i0 + i1) / 2 + Q1(1.4) && j == j0) continue; g.Box(o + i, y + hh - Q1(0.8), o + j, o + i + 1, y + hh, o + j + 1, wood2); if ((i - i0) % step == 0) g.Box(o + i, y - 1, o + j, o + i + 1, y + hh, o + j + 1, wood); } for (int j = j0; j <= j1; j++) foreach (int i in new[] { i0, i1 }) { g.Box(o + i, y + hh - Q1(0.8), o + j, o + i + 1, y + hh, o + j + 1, wood2); if ((j - j0) % step == 0) g.Box(o + i, y - 1, o + j, o + i + 1, y + hh, o + j + 1, wood); }
                if (flock) for (int s = 0; s < 9; s++) { double sx = x + (Hash(s, 1, seed) - 0.5) * w * 1.6, sz = z + (Hash(s, 2, seed) - 0.5) * d * 1.6; var p = g.At(I(sx * u), y, I(sz * u), s & 3); p.Box(-Q1(0.7), Q1(0.6), -Q1(1), Q1(0.7), Q1(0.6) + Q1(1.3), Q1(1), white); p.Box(-Q1(0.7), 0, -Q1(0.6), Q1(0.7), Q1(0.6), Q1(0.6), dark); p.Box(-Q1(0.4), Q1(1.2), -Q1(1) - Q1(0.7), Q1(0.4), Q1(1.2) + Q1(0.9), -Q1(1), dark); }
                else if (theme != 2) for (int s = 0; s < 3; s++) { double sx = x + (Hash(s, 5, seed) - 0.5) * w * 1.4, sz = z + (Hash(s, 6, seed) - 0.5) * d * 1.4; Lathe(g, I(sx * u) + 0.5, I(sz * u) + 0.5, Smooth(new[] { y, 1.4 * u, y + 1.6 * u, 1.5 * u, y + 3.2 * u, 0.5 * u }, 3), g.C(0xd9b65a)); }
            });
        }

        // ---- roads over the water ----
        void Bridges(double[] r, List<Action> jobs)
        {
            var pts = new List<double[]>(); for (int i = 0; i + 3 < r.Length; i += 2) { double x0 = r[i] * mir, z0 = r[i + 1], x1 = r[i + 2] * mir, z1 = r[i + 3], l = Sqrt(Sq(x1 - x0) + Sq(z1 - z0)); int n = Max(1, (int)(l / 0.4)); for (int k = 0; k < n; k++) pts.Add(new[] { x0 + (x1 - x0) * k / n, z0 + (z1 - z0) * k / n, (x1 - x0) / l, (z1 - z0) / l }); }
            int s = -1; for (int i = 0; i <= pts.Count; i++) { bool wet = i < pts.Count && Kind(pts[i][0], pts[i][1]) == 1; if (wet && s < 0) s = i; if (!wet && s >= 0) { int from = Max(0, s - 7), to = Min(pts.Count - 1, i + 7); if (i - s > 3) { var part = pts.GetRange(from, to - from + 1); jobs.Add(() => Bridge(part, false)); } s = -1; } }
        }
        void Pier(double[] r, List<Action> jobs) { var pts = new List<double[]>(); for (double z = r[1]; z > r[3]; z -= 0.4) pts.Add(new[] { r[0] * mir, z, 0.0, -1.0 }); jobs.Add(() => Bridge(pts, true)); }
        void Bridge(List<double[]> p, bool flat)
        {
            byte deck = theme == 4 ? red : theme == 7 || theme == 0 || theme == 5 ? stone2 : wood2, rail = theme == 4 ? g.C(0x8f2c26) : theme == 7 || theme == 0 || theme == 5 ? stone : wood; double y0 = High(p[0][0], p[0][1]), y1 = High(p[p.Count - 1][0], p[p.Count - 1][1]); if (flat) { y0 = Water + 2.4; y1 = y0; } double len = p.Count * 0.4, rise = flat ? 0 : Min(4.4, len * (theme == 4 ? 0.20 : 0.10)); int step = Max(1, I(len / Max(2, Round(len / (flat ? 5 : 7))) / 0.4));
            for (int i = 0; i < p.Count; i++)
            {
                double t = i / (double)Max(1, p.Count - 1), y = y0 + (y1 - y0) * t + rise * Sin(PI * t); int iy = I(y * u); bool pillar = i % step == 0 && i > 3 && i < p.Count - 3 || flat && i == p.Count - 1; for (double q = -2.1; q <= 2.1; q += 0.4 / Max(1, u)) for (double e = 0; e < 0.4; e += 0.4 / Max(1, u)) { int x = (int)Floor((p[i][0] + p[i][2] * e - p[i][3] * q) * u), z = (int)Floor((p[i][1] + p[i][3] * e + p[i][2] * q) * u); if (Edge((x + 0.5) / u, (z + 0.5) / u) > 0) continue; bool side = Abs(q) > 1.7; g.Box(x, iy - Q1(1) - (rise > 1 ? 1 : 0), z, x + 1, iy, z + 1, deck); if (side && !flat) g.Box(x, iy, z, x + 1, iy + Q1(1), z + 1, rail); if (pillar && (deck == stone2 || side)) { g.Box(x, Q(2), z, x + 1, iy - 1, z + 1, rail); if (side && flat) g.Box(x, iy, z, x + 1, iy + Q1(1), z + 1, rail); } }
            }
        }

        // ---- houses along the roads ----
        void Village(List<Action> jobs)
        {
            var spots = new List<double[]>(); int n = a["houses"], key = 0; foreach (var r in MyRoads) for (int i = 0; i + 3 < r.Length; i += 2) { double x0 = r[i] * mir, z0 = r[i + 1], x1 = r[i + 2] * mir, z1 = r[i + 3], l = Sqrt(Sq(x1 - x0) + Sq(z1 - z0)), dx = (x1 - x0) / l, dz = (z1 - z0) / l; for (double t = 3; t < l; t += 4.5) foreach (int s in new[] { -1, 1 }) spots.Add(new[] { x0 + dx * t, z0 + dz * t, -dz * s, dx * s, Hash(key++, 11, seed) }); }
            spots.Sort((p, q) => p[4].CompareTo(q[4])); int done = 0; foreach (var s in spots)
            {
                if (done >= n) break; double w = 3.6 + 1.0 * Hash(done, 1, seed), d = 4.4 + 1.8 * Hash(done, 2, seed); if (theme == 5 || theme == 3) { w = 3.4 + 1.4 * Hash(done, 1, seed); d = w; } bool side = Abs(s[2]) > Abs(s[3]); double x = 0, z = 0, hx = side ? d : w, hz = side ? w : d; bool fits = false; for (double off = 2.4 + d; off < 9 + d && !fits; off += 1.5) { x = s[0] + s[2] * off; z = s[1] + s[3] * off; fits = Edge(x - hx, z - hz) < -1.6 && Edge(x + hx, z + hz) < -1.6 && Edge(x - hx, z + hz) < -1.6 && Edge(x + hx, z - hz) < -1.6 && Free(x, z, hx + 0.6, hz + 0.6); } if (!fits) continue; double low = 1e9, high = 0; foreach (double qx in new[] { -hx, 0, hx }) foreach (double qz in new[] { -hz, 0, hz }) { double y = High(x + qx, z + qz); low = Min(low, y); high = Max(high, y); } if (high - low > (theme == 5 ? 8 : 5)) continue;
                double level = Round((low + high) / 2); Even(x, z, Max(hx, hz) + 0.5, level); Take(x, z, hx + 1.2, hz + 1.2); int turn = side ? s[2] > 0 ? 1 : 3 : s[3] > 0 ? 0 : 2, id = done; jobs.Add(() => House(On(x, z, turn), w, d, id)); done++;
            }
        }
        static readonly int[][] Walls = { new[] { 0xe8dfc8, 0xddd0b2, 0xb7b1a5 }, new[] { 0xe9e4d6, 0xc9785e, 0xdac48f }, new[] { 0x8a5f3c, 0x7a5233, 0x966a44 }, new[] { 0xd3a86a, 0xc7975a, 0xddb77c }, new[] { 0xece6d8, 0xe2d8c2, 0xb5895c }, new[] { 0xf4f3ee, 0xeceae2, 0xf4f3ee }, new[] { 0xb98f58, 0xa57c4a, 0xc49c66 }, new[] { 0xe3d6b8, 0xa9a298, 0xd9c9a4 } };
        static readonly int[][] Tops = { new[] { 0xa2452f, 0x8c6b40, 0x5a5660 }, new[] { 0xb4512f, 0x5e6e80, 0xb4512f }, new[] { 0xf2f5f8, 0xf2f5f8, 0xe6edf3 }, new[] { 0xb98a50, 0xb98a50, 0xb98a50 }, new[] { 0x4d5664, 0x7e6747, 0x4d5664 }, new[] { 0x3a72b4, 0xf4f3ee, 0xc9603c }, new[] { 0xc2a04e, 0xb08f42, 0xc2a04e }, new[] { 0x8f3f2c, 0x5a4a48, 0x9a6634 } };
        void House(Pen p, double w, double d, int id)
        {
            int pick = (int)(Hash(id, 3, seed) * 3), rgb = Walls[theme][pick], X = Q1(w), D = Q1(d); byte wall = g.C(rgb), roof = g.C(Tops[theme][pick]), roof2 = g.C(Tint(Tops[theme][pick], 0.84)), beam = g.C(theme == 2 ? 0x5a3c27 : theme == 4 ? 0x5a4030 : 0x5f4230); int one = Q1(0.9), H = Q1(theme == 3 || theme == 5 ? 5 + 2.4 * Hash(id, 4, seed) : theme == 1 || theme == 7 ? 6.4 : 4.8); bool high = pick != 1 && id % 3 == 0 && theme != 6; if (high) H = Q1(8); byte shine = g.C(theme == 2 ? 0xf5c451 : 0x4a5a68); byte door = theme == 5 ? blue : beam;
            p.Box(-X, -Q1(3), -D, X, 0, D, theme == 2 ? wood : stone); p.Box(-X, 0, -D, X, H, D, wall); if (theme != 3 && theme != 5 && theme != 6) p.Box(-X, 0, -D, X, one, D, stone);
            void Window(Pen q, int x, int y, int face) => q.Box(x, y, -face, x + one, y + Max(one, Q1(1.5)), -face + 1, shine);
            if (theme == 3 || theme == 5)
            {
                if (theme == 5 && pick == 0) { double r = X * 0.86; Ball(p, 0, H, 0, r, r * 0.86, r, roof); p.Box(-X, H, -D, X, H + 1, D, wall); } else { p.Box(-X, H, -D, X, H + one, D, wall); p.Box(-X + one, H, -D + one, X - one, H + one, D - one, g.C(Tint(rgb, 0.86))); if (id % 2 == 0) { int e = Max(1, X - Q1(1.6)), h2 = Q1(3.4); p.Box(-X, H, D - 2 * e, -X + 2 * e, H + h2, D, wall); p.Box(-X + one, H + h2 - 1, D - 2 * e + one, -X + 2 * e - one, H + h2, D - one, g.C(Tint(rgb, 0.86))); p.Box(-X + e - one / 2, H, D - 2 * e, -X + e - one / 2 + one, H + Q1(2.2), D - 2 * e + 1, door); } } if (theme == 3) for (int i = -X + one; i < X - 1; i += Max(2, 2 * one)) p.Box(i, H - Q1(1.6), -D - one, i + one, H - Q1(1.6) + one, -D, beam);
            }
            else
            {
                bool hip = theme == 4 || theme == 6 || pick == 2 && theme != 1 && theme != 7; double slope = theme == 7 || theme == 1 ? 1.25 : 1.0; int over = Q1(theme == 4 ? 1.8 : 1.0), rows = I((X + over) * slope); for (int i = 0; i <= rows; i++) { int e = X + over - (int)(i / slope), z = hip ? D + over - (int)(i / slope) : D + over; if (e < 1) { e = 1; if (i > rows - 1) break; } byte c = i / Q1(1.4) % 2 == 0 || theme == 2 ? roof : roof2; if (z < 1) break; if (hip) { p.Box(-e, H + i, -z, e, H + i + 1, z, c); continue; } int inn = Max(0, e - over); p.Box(-inn, H + i, -D, inn, H + i + 1, D, wall); int t = Max(1, Min(e, over + (slope > 1 ? 0 : 0))); p.Box(-e, H + i, -z, -e + t, H + i + 1, z, c); p.Box(e - t, H + i, -z, e, H + i + 1, z, c); if (inn == 0) p.Box(-e, H + i, -z, e, H + i + 1, z, c); if (theme == 2) { p.Box(-e, H + i, -z, -e + t, H + i + 1, -z + 1, beam); p.Box(e - t, H + i, -z, e, H + i + 1, -z + 1, beam); p.Box(-e, H + i, z - 1, -e + t, H + i + 1, z, beam); p.Box(e - t, H + i, z - 1, e, H + i + 1, z, beam); } }
                if (theme != 4 && theme != 6) { int cx = X / 2, cz = D / 3; p.Box(cx, H, cz, cx + Q1(1.5), H + rows + Q1(1.6), cz + Q1(1.5), theme == 1 ? red : stone); if (theme == 2) p.Box(cx, H + rows + Q1(1.6), cz, cx + Q1(1.5), H + rows + Q1(1.6) + 1, cz + Q1(1.5), white); } if (theme == 0 || theme == 4 || theme == 7 && pick != 1) { foreach (int s in new[] { 0, 1 }) { int x = s == 0 ? -X : X - one; p.Box(x, 0, -D, x + one, H, -D + one, beam); p.Box(x, 0, D - one, x + one, H, D, beam); } p.Box(-X, H - one, -D, X, H, -D + one, beam); p.Box(-X, H - one, D - one, X, H, D, beam); if (high) { p.Box(-X, H / 2, -D, X, H / 2 + one, -D + one, beam); } } if (theme == 2) for (int y = one; y < H; y += Max(2, 2 * one)) p.Box(-X, y, -D, X, y + one, D, beam); if (hip && theme == 4) p.Box(-X / 2, H + rows - 1, -Max(1, D - X), X / 2, H + rows, Max(1, D - X), dark);
            }
            int dw = Q1(1.2), dh = Q1(3); p.Box(-dw, 0, -D, dw, dh, -D + 1, door); int wy = Q1(1.9), up = Q1(5.4); foreach (int s in new[] { -1, 1 }) { int x = s < 0 ? -X + (X - dw) / 2 - one / 2 : X - (X - dw) / 2 - one + one / 2; if (X - dw > one + 1) Window(p, x, wy, D); if (high || theme == 1 || theme == 7) Window(p, x, up, D); } foreach (int q in new[] { 1, 3 }) { var side = p.At(0, 0, 0, q); foreach (int s in new[] { -1, 1 }) { int x = s * D / 2 - one / 2; Window(side, x, wy, X); if (high || theme == 1 || theme == 7) Window(side, x, up, X); } }
        }

        // ---- the great buildings ----
        void Bx(Pen p, double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); p.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void Rnd(Pen p, double x, double z, byte c, params double[] v) { for (int i = 0; i < v.Length; i++) v[i] *= u; Lathe(p, x * u, z * u, v, c); }
        void Spire(Pen p, double w, double d, double y, double slope, double over, byte c, byte c2) { int X = I((w + over) * u), D = I((d + over) * u), Y = I(y * u); for (int i = 0; ; i++) { int s = (int)(i / slope); if (X - s < 1 || D - s < 1) break; p.Box(-X + s, Y + i, -D + s, X - s, Y + i + 1, D - s, i / Q1(1.6) % 2 == 0 ? c : c2); } }
        void Teeth(Pen p, double w, double d, double y, byte c) { int X = I(w * u), D = I(d * u), Y = I(y * u), s = Q1(1); for (int q = 0; q < 4; q++) { var f = p.At(0, 0, 0, q); int e = q % 2 == 0 ? X : D, z = q % 2 == 0 ? D : X; for (int x = -e; x < e; x++) if ((x + e) / s % 2 == 0) f.Box(x, Y, -z, x + 1, Y + s, -z + s, c); } }
        void Flag(Pen p, double x, double y, double z, byte c) { Rod(p, x * u, y * u, z * u, x * u, (y + 5) * u, z * u, 0.5, 0.5, dark); Bx(p, x - 3.4, y + 3, z, x, y + 5, z + 0.4, c); }
        void Landmark(Pen p) { switch (theme) { case 0: Castle(p); break; case 1: Lighthouse(p); break; case 2: Onion(p); break; case 3: Pyramids(p); break; case 4: Pagoda(p, 5, 6.6); break; case 5: Temple(p); break; case 6: Steps(p); break; default: Church(p, 1, true); break; } }
        void Castle(Pen p)
        {
            byte w = g.C(0xa19c90), w2 = g.C(0x8b867b), rf = g.C(0x47597c), rf2 = g.C(0x3b4a68); Bx(p, -11, -3, -11, 11, 0, 11, stone); Bx(p, -11, 0, -11, 11, 8, 11, w); Bx(p, -9.4, 0, -9.4, 9.4, 9, 9.4, 0); Bx(p, -9.4, -1, -9.4, 9.4, 0, 9.4, col[9]); Teeth(p, 11, 11, 8, w2); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { double cx = x * 11, cz = z * 11; Rnd(p, cx, cz, w, -3, 3.6, 12, 3.4, 12, 4.2, 14, 4.2); Rnd(p, cx, cz, rf, 14, 4.8, 21, 0.4); Bx(p, cx - 0.4, 9, cz + z * 3.1 - 0.4, cx + 0.4, 11, cz + z * 3.1 + 0.4, black); } Flag(p, 11, 20, -11, red); Flag(p, -11, 20, -11, red);
            Bx(p, -4.6, 0, -12.6, 4.6, 11, -8, w2); Teeth(p.At(0, 0, I(-10.3 * u)), 4.6, 2.3, 11, w); Bx(p, -2, 0, -12.6, 2, 5, -8, 0); Bx(p, -1.2, 5, -12.6, 1.2, 6, -8, 0); for (double x = -1.8; x < 2; x += 1.6) Bx(p, x, 0, -10, x + 0.5, 5, -9.6, dark); Bx(p, -4.4, 0, 0.4, 4.4, 15, 8.4, w); foreach (int s in new[] { -1, 1 }) foreach (double y in new[] { 5.0, 10 }) Bx(p, s * 2 - 0.5, y, 0.4, s * 2 + 0.5, y + 2, 0.8, glow); Spire(p.At(0, 0, I(4.4 * u)), 4.4, 4, 15, 1.3, 1, rf, rf2); Flag(p, 0, 20.6, 4.4, gold); Bx(p, -8.8, 0, -2, -5.4, 4, 7, wood2); for (int i = 0; i < 3; i++) Bx(p, -8.8 + i * 0.9, 4 + i * 0.9, -2.4, -5 - i * 0.6, 5 + i * 0.9, 7.4, red);
        }
        void Lighthouse(Pen p)
        {
            Rnd(p, 0, 0, stone, -4, 6, 1, 5.4); int n = 6; for (int i = 0; i < n; i++) Rnd(p, 0, 0, i % 2 == 0 ? white : red, 1 + i * 4, 3.8 - i * 0.24, 5 + i * 4, 3.56 - i * 0.24); Rnd(p, 0, 0, dark, 25, 3.8, 26, 3.8); Rnd(p, 0, 0, glow, 26, 1.8, 29.4, 1.8); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Bx(p, x * 1.7 - 0.35, 26, z * 1.7 - 0.35, x * 1.7 + 0.35, 29.4, z * 1.7 + 0.35, dark); Rnd(p, 0, 0, red, 29.4, 2.9, 32.6, 0.5); Bx(p, -0.8, 1, -4, 0.8, 4, -3, dark); foreach (double y in new[] { 9.0, 17 }) Bx(p, -0.5, y, -3.8, 0.5, y + 1.6, -2, black); Bx(p, 3, 0, -2, 7.6, 4, 3, white); for (int i = 0; i < 3; i++) Bx(p, 2.6 + i, 4 + i, -2.6, 8 - i, 5 + i, 3.6, red);
        }
        void Bulb(Pen p, double x, double y, double z, double r, byte drum, byte c) { Rnd(p, x, z, drum, y, r * 0.72, y + r * 1.3, r * 0.72); var v = Smooth(new[] { y + r * 1.3, r * 0.72, y + r * 1.75, r * 1.08, y + r * 2.3, r * 0.92, y + r * 2.9, r * 0.36, y + r * 3.4, 0.12 }, 4); Rnd(p, x, z, c, v); double t = y + r * 3.3; Rod(p, x * u, t * u, z * u, x * u, (t + r * 0.9) * u, z * u, 0.5, 0.5, gold); Bx(p, x - r * 0.28 - 0.1, t + r * 0.45, z, x + r * 0.28 + 0.4 / u + 0.3, t + r * 0.45 + 0.5, z + 0.5, gold); }
        void Onion(Pen p)
        {
            byte log = g.C(0x8f633e), log2 = g.C(0x775031), dome = g.C(0x3f8a72), dome2 = g.C(0x3f6fb0); void Logs(double x0, double y0, double z0, double x1, double y1, double z1) { int one = Q1(1); for (int y = I(y0 * u), k = 0; y < I(y1 * u); y += one, k++) p.Box(I(x0 * u), y, I(z0 * u), I(x1 * u), Min(y + one, I(y1 * u)), I(z1 * u), k % 2 == 0 ? log : log2); }
            Bx(p, -7.4, -3, -12, 7.4, 1, 10, stone); Logs(-6, 1, -4, 6, 12, 8); for (int q = 0; q < 4; q++) { var f = p.At(0, 0, I(2 * u), q); for (int i = 0; i < 8; i++) { double e = 6.6 * Sqrt(1 - Sq(i / 8.0)); Bx(f, -e, 12 + i * 0.75, -6.6, e, 12.9 + i * 0.75, 0, i % 2 == 0 ? white : g.C(0xdbe5ee)); } } Bulb(p, 0, 17, 2, 3.8, log, dome); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Bulb(p, x * 4.4, 14, 2 + z * 4.4, 1.9, log2, dome2); Logs(-3, 1, -9, 3, 8, -4); Spire(p.At(0, 0, I(-6.5 * u)), 3, 2.6, 8, 1, 0.8, white, g.C(0xdbe5ee)); Bx(p, -1.2, 1, -9.2, 1.2, 4.6, -8.8, dark); foreach (int s in new[] { -1, 1 }) { Bx(p, s * 4.4 - 0.6, 5, -4.2, s * 4.4 + 0.6, 8, -3.8, glow); foreach (double z in new[] { -1.0, 4.6 }) Bx(p, s * 6 - 0.3, 5, z, s * 6 + 0.3, 8, z + 1.3, glow); }
            Logs(8, 0, 2, 12.4, 13, 6.4); Spire(p.At(I(10.2 * u), 0, I(4.2 * u)), 2.2, 2.2, 13, 1.9, 0.9, white, g.C(0xdbe5ee)); Bx(p, 8, 9.4, 3, 12.4, 12, 5.4, 0); Bx(p, 9.5, 10, 3.6, 10.9, 11.8, 4.8, gold); foreach (double z in new[] { 2.0, 5.4 }) foreach (double x in new[] { 8.0, 11.4 }) Bx(p, x, 9, z, x + 1, 13, z + 1, log);
        }
        void Pyramids(Pen p)
        {
            byte s0 = g.C(0xd9b46e), s1 = g.C(0xc9a25c), s2 = g.C(0xe9cb8b); void Pyr(double x, double z, double w) { int W = I(w * u), st = Q1(1.1), o = 0; for (int y = -Q1(3); W > 0; y += st, W -= Q1(1.25), o++) p.Box(I(x * u) - W, y, I(z * u) - W, I(x * u) + W, y + st, I(z * u) + W, W < Q(3) ? gold : o % 2 == 0 ? s0 : s1); }
            Pyr(-2, 6, 20); Pyr(20, 14, 11); Bx(p, -4, 0, -15, 0, 5, -8, s2); Bx(p, -3, 0, -15.2, -1, 3.6, -10, black);
            // sphinx
            Bx(p, 10, -1, -12, 16, 3, 0, s1); Bx(p, 10, 0, -17, 11.6, 2, -12, s0); Bx(p, 14.4, 0, -17, 16, 2, -12, s0); Bx(p, 10.8, 3, -12, 15.2, 5, -6, s0); Bx(p, 11.2, 5, -13, 14.8, 9.4, -9.4, s0); Bx(p, 10.4, 5, -11, 15.6, 9, -8.6, g.C(0x3f6f9a)); Bx(p, 11.0, 9.4, -12.4, 15, 10.2, -9, gold); Bx(p, 11.8, 7.4, -13.2, 12.4, 8, -12.8, black); Bx(p, 13.6, 7.4, -13.2, 14.2, 8, -12.8, black); foreach (double x in new[] { -10.0, 6 }) { for (int i = 0; i < 9; i++) Bx(p, x - 0.9 + i * 0.05, i, -18, x + 0.9 - i * 0.05, i + 1, -16.4, s2); Bx(p, x - 0.4, 9, -17.6, x + 0.4, 10, -16.8, gold); }
        }
        void Pagoda(Pen p, int tiers, double w)
        {
            byte rf = g.C(0x46505f), rf2 = g.C(0x5a6677), rd = g.C(0xb5402f); Bx(p, -w - 2, -3, -w - 2, w + 2, 1, w + 2, stone2); Bx(p, -2, 0, -w - 4, 2, 0.6, -w - 2, stone); double y = 1; for (int i = 0; i < tiers; i++)
            {
                double e = w * (1 - i * 0.13), hh = 4.2 - i * 0.25; Bx(p, -e + 1, y, -e + 1, e - 1, y + hh, e - 1, white); for (int q = 0; q < 4; q++) { var f = p.At(0, 0, 0, q); foreach (double x in new[] { -e + 1, -(e - 1) / 3, (e - 1) / 3 - 0.8, e - 1.9 }) Bx(f, x, y, -e + 1, x + 0.9, y + hh, -e + 1.6, rd); if (i == 0 || i % 2 == 0) Bx(f, -0.9, y, -e + 1, 0.9, y + hh - 1, -e + 1.4, i == 0 ? dark : glow); } y += hh; int R = I((e + 1.6) * u); for (int k = 0; k < Q1(2.2); k++) { int s = k * 2; if (R - s < 1) break; p.Box(-R + s, I(y * u) + k, -R + s, R - s, I(y * u) + k + 1, R - s, k % 2 == 0 ? rf : rf2); } foreach (int sx in new[] { 0, 1 }) foreach (int sz in new[] { 0, 1 }) p.Box(sx == 0 ? -R - 1 : R - 1, I(y * u) + 1, sz == 0 ? -R - 1 : R - 1, sx == 0 ? -R + 1 : R + 1, I(y * u) + 2, sz == 0 ? -R + 1 : R + 1, gold); y += 2.2 * 0.8;
            }
            Rnd(p, 0, 0, gold, y - 1, 0.8, y + 6, 0.6); foreach (double t in new[] { 1.2, 2.6, 4.0 }) Rnd(p, 0, 0, gold, y + t, 1.4, y + t + 0.7, 1.4);
        }
        void Temple(Pen p)
        {
            byte m = g.C(0xeee8d8), m2 = g.C(0xd9d0ba), tile = g.C(0xc0643f); for (int i = 0; i < 3; i++) Bx(p, -13 + i, -3 + (i > 0 ? 2 + i : 0), -10 + i, 13 - i, i + 1, 10 - i, i % 2 == 0 ? m2 : m); Bx(p, -7.4, 3, -4.6, 7.4, 11, 5, m2); Bx(p, -1.6, 3, -4.8, 1.6, 8.4, -4.4, dark); int n = 7; for (int i = 0; i < n; i++) foreach (int z in new[] { -1, 1 }) Rnd(p, (i - 3) * 3.3, z * 7, m, 3, 1.15, 10.6, 0.9, 10.6, 1.4, 11.4, 1.4); for (int i = 1; i < 4; i++) foreach (int x in new[] { -1, 1 }) Rnd(p, x * 9.9, -7 + i * 3.5, m, 3, 1.15, 10.6, 0.9, 10.6, 1.4, 11.4, 1.4); Bx(p, -11.4, 11.4, -8.4, 11.4, 13.2, 8.4, m); for (double x = -11; x < 11; x += 2.2) foreach (int z in new[] { -1, 1 }) Bx(p, x, 12, z * 8.4 - 0.3, x + 0.8, 13.2, z * 8.4 + 0.3, blue);
            int rows = Q1(5); for (int i = 0; i < rows; i++) { double e = 9.2 * (1 - i / (double)rows); Bx(p, -12, 13.2 + i / u, -e, 12, 14.3 + i / u, e, tile); Bx(p, -11, 13.2 + i / u, -Max(0.4, e - 1.6), 11, 14.2 + i / u, Max(0.4, e - 1.6), m); foreach (int s in new[] { -1, 1 }) Bx(p, s > 0 ? 11 : -11.4, 13.2 + i / u, -Max(0.4, e - 1.4), s > 0 ? 11.4 : -11, 14.2 + i / u, Max(0.4, e - 1.4), i > 0 && e > 3 ? blue : m); } Bx(p, -12, 18, -0.6, 12, 19, 0.6, tile);
        }
        void Steps(Pen p)
        {
            byte s0 = g.C(0x9a9582), s1 = g.C(0x84806e), moss = g.C(0x5f8a45), rd = g.C(0xa8493a); int n = 6; for (int i = 0; i < n; i++) { double e = 16.5 - i * 2.1; Bx(p, -e, i == 0 ? -3 : i * 2.8, -e, e, (i + 1) * 2.8, e, i % 2 == 0 ? s0 : s1); Bx(p, -e, (i + 1) * 2.8 - 0.8, -e, e, (i + 1) * 2.8, e, s0); if (i > 0) for (int k = 0; k < 5; k++) { double x = (Hash(i, k, seed) - 0.5) * 2 * e, z = Hash(i, k, seed + 1) < 0.5 ? -e : e; Bx(p, x, (i + 1) * 2.8 - 2.4, z < 0 ? z - 0.4 : z, x + 1.4, (i + 1) * 2.8 + 0.4, z < 0 ? z : z + 0.4, moss); } }
            double H = n * 2.8; for (int i = 0; i < Q1(H); i++) { double y = i / u, z = -18.8 + y * (18.8 - 5.8) / H; Bx(p, -3, y - 1, z, 3, y + 1 / u, -4, s0); foreach (int s in new[] { -1, 1 }) Bx(p, s > 0 ? 3 : -4, y - 1, z, s > 0 ? 4 : -3, y + 1.4, -4, s1); } Bx(p, -4.4, H, -3.4, 4.4, H + 5, 4.4, s0); Bx(p, -5, H + 5, -4, 5, H + 6.4, 5, rd); foreach (double x in new[] { -2.6, 0, 2.6 }) Bx(p, x - 0.7, H, -3.6, x + 0.7, H + 3.6, -2, black); Bx(p, -3.6, H + 6.4, 0, 3.6, H + 10, 1.4, s1); foreach (double x in new[] { -2.4, 0, 2.4 }) Bx(p, x - 0.5, H + 7.4, 0, x + 0.5, H + 9, 1.4, 0); foreach (int s in new[] { -1, 1 }) { Bx(p, s * 5 - 0.7, -1, -20, s * 5 + 0.7, 5, -18.6, s1); Bx(p, s * 5 - 0.9, 5, -20.2, s * 5 + 0.9, 6.6, -18.4, rd); }
        }
        void Church(Pen p, double k, bool abbey)
        {
            byte w = g.C(abbey ? 0xb9ac93 : 0xefece2), w2 = g.C(abbey ? 0xa39780 : 0xd9d5c8), rf = g.C(abbey ? 0x5b5f6b : 0xb4512f), rf2 = g.C(abbey ? 0x4b4f5a : 0x9c4427); double keep = u; void B(double x0, double y0, double z0, double x1, double y1, double z1, byte c) => Bx(p, x0 * k, y0 * k, z0 * k, x1 * k, y1 * k, z1 * k, c); if (keep < 0) return;
            void Gable(double cx, double cz, double e, double l, double y, bool along) { int n = Max(1, I((e + 0.8) * k * u * 1.3)); for (int i = 0; i < n; i++) { double q = (e + 0.8) * (1 - i / (double)n), y0 = y + i / (k * u); double q2 = Max(0, q - 1.4); if (along) { B(cx - q, y0, cz - l - 0.8, cx + q, y0 + 1 / (k * u), cz + l + 0.8, i / Q1(1.6) % 2 == 0 ? rf : rf2); if (q2 > 0.2) { B(cx - q2, y0, cz - l - 0.8, cx + q2, y0 + 1 / (k * u), cz - l + 0.6, w); B(cx - q2, y0, cz + l - 0.6, cx + q2, y0 + 1 / (k * u), cz + l + 0.8, w); } } else { B(cx - l - 0.8, y0, cz - q, cx + l + 0.8, y0 + 1 / (k * u), cz + q, i / Q1(1.6) % 2 == 0 ? rf : rf2); if (q2 > 0.2) { B(cx - l - 0.8, y0, cz - q2, cx - l + 0.6, y0 + 1 / (k * u), cz + q2, w); B(cx + l - 0.6, y0, cz - q2, cx + l + 0.8, y0 + 1 / (k * u), cz + q2, w); } } } }
            B(-5, -4, -9, 5, 10, 11, w); if (abbey) { B(-10, -4, 0, 10, 9, 7, w); Gable(0, 3.5, 3.5, 10, 9, false); } Gable(0, 1, 5, 10, 10, true); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) { double z = -7 + i * 4.6; if (abbey && z > -2 && z < 8) continue; B(s * 5 - 0.35, 3, z, s * 5 + 0.35, 7.6, z + 1.5, glow); B(s > 0 ? 5 : -6.2, -3, z - 1.9, s > 0 ? 6.2 : -5, 6, z - 0.7, w2); } if (abbey) foreach (int s in new[] { -1, 1 }) B(s * 10 - 0.35, 3, 2.6, s * 10 + 0.35, 8, 4.4, glow);
            B(-3.6, -4, -14, 3.6, 19, -7, w); B(-4, 9, -14.4, 4, 10, -6.6, w2); B(-4, 18, -14.4, 4, 19.4, -6.6, w2); B(-1.3, 0, -14.3, 1.3, 4.4, -13.7, dark); B(-1.4, 5.8, -14.3, 1.4, 8.6, -13.7, glow); for (int q = 0; q < 4; q++) { var f = p.At(0, 0, I(-10.5 * k * u), q); foreach (int s in new[] { -1, 1 }) Bx(f, (s * 1.4 - 0.6) * k, 12.4 * k, -3.9 * k, (s * 1.4 + 0.6) * k, 16.4 * k, -3.2 * k, dark); } { var t = p.At(0, 0, I(-10.5 * k * u)); Spire(t, 3.6 * k, 3.6 * k, 19.4 * k, abbey ? 3.2 : 2.4, 0.2, rf, rf2); double top = 19.4 * k + 3.7 * k * (abbey ? 3.2 : 2.4); Rod(t, 0, (top - 1) * u, 0, 0, (top + 3 * k) * u, 0, 0.5, 0.5, gold); Bx(t, -0.8, top + 1.4 * k, -0.2, 0.9, top + 1.9 * k, 0.3, gold); }
        }
        void Dome(Pen p) { byte w = g.C(0xf4f3ee); Bx(p, -4.4, -3, -4.4, 4.4, 7, 5.4, w); Rnd(p, 0, 0.6, w, 7, 3.7, 8.6, 3.7); g.C(0x3a72b4); Rnd(p, 0, 0.6, g.C(0x3a72b4), Smooth(new[] { 8.6, 3.9, 10.4, 3.5, 12, 2.0, 12.8, 0.4 }, 4)); Rod(p, 0, 12 * u, 0.6 * u, 0, 15.4 * u, 0.6 * u, 0.5, 0.5, w); Bx(p, -0.8, 13.8, 0.4, 0.9, 14.4, 0.9, w); Bx(p, -1.2, 0, -4.7, 1.2, 4, -4.2, g.C(0x3a72b4)); Bx(p, -4.4, 7, -4.4, -0.0, 8, -3.4, w); Bx(p, -4.4, 7, -4.4, -3.4, 12, -3.2, w); Bx(p, -1.2, 7, -4.4, -0.2, 12, -3.2, w); Bx(p, -4.4, 12, -4.4, -0.2, 13.2, -3.2, w); Bx(p, -2.8, 10, -4.0, -1.8, 11.4, -3.5, gold); }
        void Mill(Pen p)
        {
            byte w = g.C(theme == 7 ? 0xb5ad9c : 0xf0ece0), cap = g.C(theme == 5 ? 0xb08a4a : 0x6a4a36); Rnd(p, 0, 0, w, -3, 3.9, 12, 2.7); Rnd(p, 0, 0, cap, 12, 3.4, 13, 3.4, 16.4, 0.4); Bx(p, -0.9, 0, -4.2, 0.9, 3, -2.6, dark); Bx(p, -0.5, 7, -3.6, 0.5, 8.6, -2.4, dark); Rod(p, 0, 12.6 * u, -2 * u, 0, 12.6 * u, -5 * u, Max(0.9, 0.7 * u), Max(0.9, 0.7 * u), dark, true); double t0 = 0.45 + Hash(1, 1, seed); byte cloth = g.C(0xe7dfc9); int z = I(-4.6 * u); p.Fill(-10 * u, 2 * u, z, 10 * u, 23 * u, z + Q1(0.6), (x, y, zz) => { double dx = x / u, dy = y / u - 12.6, q = Sqrt(dx * dx + dy * dy); if (q > 9.6) return 0; double t = Atan2(dy, dx) - t0; t -= Round(t / (PI / 2)) * PI / 2; double al = q * Cos(t), s = q * Sin(t); double thin = Max(0.36, 0.55 / u); if (Abs(s) < thin) return dark; if (al < 2.2 || s < 0 || s > 2.8) return 0; return u >= 1.6 && (s > 2.4 - 2 * thin || Abs(al - 9) < thin || Abs(al / 2.3 - Round(al / 2.3)) * 2.3 < thin * 0.8) ? wood2 : cloth; });
        }

        // ---- water things ----
        void Shrine() { double x = -22 * mir, z = -24; if (Kind(x, z) == 1 || Kind(x, z) == 9) return; Pagoda(On(x, z, mir > 0 ? 3 : 1), 1, 4.2); double tx = -36 * mir, tz = -38; if (Kind(tx, tz) != 1) return; var p = g.At(I(tx * u), I(Water * u), I(tz * u)); byte r = g.C(0xc8402f); foreach (int s in new[] { -1, 1 }) { Bx(p, s * 4 - 0.8, -3, -0.8, s * 4 + 0.8, 10, 0.8, r); Bx(p, s * 4 - 1.1, -1, -1.1, s * 4 + 1.1, 0.6, 1.1, dark); } Bx(p, -5, 7, -0.4, 5, 8.2, 0.5, r); Bx(p, -6.4, 10, -0.9, 6.4, 11.2, 0.9, r); Bx(p, -7.2, 11.2, -1.2, 7.2, 12.2, 1.2, dark); foreach (int s in new[] { -1, 1 }) Bx(p, s > 0 ? 6 : -8, 12, -1.2, s > 0 ? 8 : -6, 13, 1.2, dark); }
        void Fleet()
        {
            double[][] at = { new[] { -34.0, -1, 0, 1 }, new[] { -14.0, -42, 1, 1, 34, -52, 3, 0.6, -46, -34, 1, 0.5 }, new[] { 0.0 }, new[] { 10.0, -21, 1, 0.45 }, new[] { -38.0, -20, 0, 0.5, -10, -40, 1, 0.5 }, new[] { -50.0, -50, 1, 0.9, 52, -48, 3, 0.5, 54, 40, 0, 0.5 }, new[] { 8.0, -28, 0, 0.45 }, new[] { -34.0, -1, 0, 0.6 } }; var f = at[theme]; for (int i = 0; i + 3 < f.Length; i += 4) { double x = f[i] * mir, z = f[i + 1], k = f[i + 3]; bool side = f[i + 2] % 2 == 1; double l = 7.5 * k, w = 3 * k; if (Edge(x + (side ? l : w), z + (side ? w : l)) > -1 || Edge(x - (side ? l : w), z - (side ? w : l)) > -1 || Kind(x, z) != 1 || Kind(x + (side ? l : 0), z + (side ? 0 : l)) != 1 || Kind(x - (side ? l : 0), z - (side ? 0 : l)) != 1) continue; Ship(g.At(I(x * u), I(Water * u), I(z * u), (int)f[i + 2]), k); }
        }
        void Ship(Pen p, double k)
        {
            double l = 7.5 * k, w = 2.7 * k, hh = (k > 0.7 ? 3 : 2.2) * k; byte hull = g.C(0x6d4629), hull2 = g.C(0x8a5c38); p.Fill(-w * u - 1, -1.5 * k * u, -l * u, w * u + 1, (hh + 2.6 * k) * u, l * u, (x, y, z) => { double t = z / (l * u), v = y / u, deck = hh + 2.0 * k * Pow(Abs(t), 2.6) + (t > 0.45 && k > 0.7 ? 1.6 * k : 0), e = w * Pow(Max(0, 1 - Pow(Abs(t), t < 0 ? 2.0 : 3.4)), 0.7) * (0.62 + 0.38 * Clamp((v + 1.5 * k) / (hh + 1.5 * k), 0, 1)); double ax = Abs(x) / u; if (v > deck || ax > Max(0.5 / u, e)) return 0; if (v > deck - 0.9 * k && ax < e - Max(1.0 / u, 0.5 * k) && k > 0.7) return 0; if (k <= 0.7 && v > hh - 1.0 * k && ax < e - Max(1.0 / u, 0.4)) return 0; return v > deck - 1.0 * k || Abs(v - hh * 0.4) < 0.4 * k ? hull2 : hull; });
            byte sail = g.C(theme == 4 ? 0xc9b07a : 0xf3efe2); if (k > 0.7) { foreach (var m in new[] { new[] { -3.0, 13.0, 4.0 }, new[] { 2.0, 15.0, 4.6 } }) { double z = m[0] * k, t = m[1] * k, s = m[2] * k; Rod(p, 0, 0, z * u, 0, t * u, z * u, Max(0.5, 0.35 * u), 0.5, wood); foreach (int q in new[] { 0, 1 }) { double y0 = (q == 0 ? hh + 1.6 * k : hh + 6.2 * k), y1 = q == 0 ? hh + 5.6 * k : t - 1.2 * k, e = s * (q == 0 ? 1 : 0.76); p.Fill(-e * u, y0 * u, (z - 2) * u, e * u, y1 * u, (z + 0.6) * u, (x, y, zz) => { double v = (y / u - y0) / (y1 - y0), b = z - 0.5 - 1.3 * k * Sin(v * PI) * (1 - 0.4 * Sq(x / (e * u))); return Abs(zz / u - b) < Max(0.5 / u, 0.3) + 0.0001 ? sail : 0; }); Bx(p, -e, y1, z - 0.7, e, y1 + 0.5, z - 0.1, wood); } Bx(p, -2.4 * k, t - 0.4, z, 0, t + 1.0, z + 0.4, red); } Rod(p, 0, (hh + 1.6 * k) * u, -l * u, 0, (hh + 4 * k) * u, -(l + 3 * k) * u, 0.5, 0.5, wood); } else if (theme != 3 && theme != 6) { double t = 12 * k; Rod(p, 0, 0, 0, 0, t * u, 0, 0.5, 0.5, wood); p.Fill(-1, hh * u + 1, 0, 1, (t - 1 * k) * u, l * u, (x, y, z) => { double v = (y / u - hh) / (t - hh); return x < 0 && x > -1 && z / u < l * 0.95 * (1 - v) ? sail : 0; }); }
        }

        // ---- trees ----
        void Woods()
        {
            int n = a["trees"]; if (n == 0) return; int[] rgb = theme switch { 2 => new[] { 0x5a4030, 0x3f6650, 0xeef3f6, 0x2f5040 }, 3 => new[] { 0x8a6238, 0x5f9440, 0x78ab4f, 0x4d7a34 }, 4 => new[] { 0x5c4034, 0xeba9c0, 0xf7cfdd, 0xd98aa8 }, 5 => new[] { 0x7a5c40, 0x7d8f55, 0x95a668, 0x64763f }, 6 => new[] { 0x6f4f33, 0x3f8436, 0x57a044, 0x2e6529 }, 7 => new[] { 0x5a3f2c, 0xc9702c, 0xe39a3a, 0xa04a24 }, _ => new[] { 0x5e4430, 0x4f8a3c, 0x67a24a, 0x3c6e30 } }; byte[] c = { g.C(rgb[0]), g.C(rgb[1]), g.C(rgb[2]), g.C(rgb[3]) }, fir = { g.C(0x57402f), g.C(theme == 2 ? 0x3f6650 : 0x3c6b46), g.C(theme == 2 ? 0xeef3f6 : 0x4c7f53), g.C(theme == 2 ? 0x2f5040 : 0x2d5437) }, other = { g.C(0x5a3f2c), g.C(0xd9a83a), g.C(0xecc555), g.C(0xb0812a) };
            int done = 0; for (int i = 0; i < n * 30 && done < n; i++)
            {
                double x = (Hash(i, 21, seed) - 0.5) * 124, z = (Hash(i, 22, seed) - 0.5) * 124; if (Edge(x, z) > -3.4) continue; byte k = Kind(x, z); if (k != 0 && k != 5 && !(k == 4 && (theme == 3 || theme == 6))) continue; double y = High(x, z); bool mountain = k == 5; if (mountain && (theme == 1 || theme == 6 && y > 22 || y > snow - 3)) continue; double shore = Shore(x, z); if (theme == 3 && shore > 16 && Hash(i, 24, seed) < 0.93) continue; if (!mountain && theme != 3 && Noise(x / 14, z / 14, seed + 17) < 0.42 && Hash(i, 23, seed) < 0.85) continue; if (!Free(x, z, 1.7, 1.7)) continue; Take(x, z, 1.6, 1.6);
                double hh = 6.5 + 5 * Hash(i, 25, seed); int kindOf = theme == 2 || mountain ? 1 : theme == 3 ? 3 : theme == 6 ? Hash(i, 26, seed) < 0.55 ? 3 : 0 : theme == 5 ? Hash(i, 26, seed) < 0.4 ? 2 : 8 : theme == 4 ? 0 : Hash(i, 26, seed) < 0.22 ? 1 : 0; if (kindOf == 8) hh = 4.6; if (kindOf == 2) hh *= 1.1; if (theme == 6) hh *= 1.25; var paint = kindOf == 1 ? fir : theme == 7 && Hash(i, 27, seed) < 0.35 ? other : theme == 5 && kindOf == 2 ? new[] { c[0], g.C(0x3f6a44), g.C(0x4f7d50), g.C(0x305236) } : c; Tree(g, I(x * u) + 0.5, I(y * u), I(z * u) + 0.5, Max(4, hh * u), kindOf, i + seed * 1000, paint); done++;
            }
            if (theme == 3 || theme == 1) return; for (int i = 0; i < 60; i++) { double x = (Hash(i, 41, seed) - 0.5) * 120, z = (Hash(i, 42, seed) - 0.5) * 120; if (Edge(x, z) > -2 || Kind(x, z) != 0 || !Free(x, z, 0.8, 0.8)) continue; int y = I(High(x, z) * u), s = Q1(0.9); int cx = I(x * u), cz = I(z * u); byte q = i % 3 == 0 ? stone : theme == 2 ? stone2 : theme == 4 ? c[2] : i % 3 == 1 ? c[1] : theme == 7 ? other[1] : red; g.Box(cx, y - 1, cz, cx + s, y + (i % 3 == 0 ? s : Q1(0.8)), cz + s, q); }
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
    /// <summary>A soft line through the points of a profile.</summary>
    static double[] Smooth(double[] p, int steps = 6)
    {
        int n = p.Length / 2; var o = new List<double>();
        double Y(int i) => p[Clamp(i, 0, n - 1) * 2]; double R(int i) => p[Clamp(i, 0, n - 1) * 2 + 1];
        for (int i = 0; i + 1 < n; i++)
            for (int k = 0; k < steps; k++)
            {
                double t = k / (double)steps, m0 = (R(i + 1) - R(i - 1)) / Max(1e-6, Y(i + 1) - Y(i - 1)) * (Y(i + 1) - Y(i)), m1 = (R(i + 2) - R(i)) / Max(1e-6, Y(i + 2) - Y(i)) * (Y(i + 1) - Y(i));
                double a = t * t * t, b = t * t;
                o.Add(Y(i) + (Y(i + 1) - Y(i)) * t); o.Add(Max(0, (2 * a - 3 * b + 1) * R(i) + (a - 2 * b + t) * m0 + (3 * b - 2 * a) * R(i + 1) + (a - b) * m1));
            }
        o.Add(Y(n - 1)); o.Add(R(n - 1));
        return o.ToArray();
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
