using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class MonumentGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 48, 32, 32, 28, 56, 32, 32, 40, 32, 40, 56, 32, 24, 40, 32, 32 };
    public string Name => "Monument";
    public string DisplayName => Lang.L("Monuments and memorials", "Монументы и памятники");
    public string Description => Lang.L(
        "Obelisks, rune stones, steles, a victory column, a sword in the stone, stone circles, totem poles, an Easter Island head, winged pillars, banner poles, an eternal flame, an anchor, hands that hold a gear, a globe or a dragon egg, carved idols. Height is in voxels, 16 per block.",
        "Обелиски, рунные камни, стелы, колонна победы, меч в камне, каменные круги, тотемные столбы, голова с острова Пасхи, крылатый столп, знамёна, вечный огонь, якорь, руки с шестернёй, земным шаром или драконьим яйцом, резные идолы. Высота в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Obelisk|Egyptian obelisk|Египетский обелиск", "Runes|Rune stone|Рунный камень", "Monolith|Black monolith|Чёрный монолит", "Stele|Stele with a scene|Стела с рельефом", "Column|Victory column|Колонна победы", "Sword|Sword in the stone|Меч в камне", "Circle|Stone circle|Каменный круг", "Totem|Totem pole|Тотемный столб",
        "Head|Easter Island head|Голова с острова Пасхи", "Wings|Winged pillar|Крылатый столп", "Banners|Banner poles|Знамёна", "Flame|Eternal flame|Вечный огонь", "Anchor|Anchor|Якорь", "Star|Star on a pillar|Звезда на столпе",
        "Hands|Hands holding something|Руки, что-то держащие", "Idol|Carved wooden idols|Резные идолы" };
    static readonly string[] Holds = { "Auto|By the variant|По варианту", "Gear|Gear|Шестерня", "Globe|Globe|Земной шар", "Crystal|Crystals|Кристаллы", "Heart|Heart|Сердце", "Flame|Bowl of fire|Чаша с огнём", "Tree|Young tree|Деревце", "Star|Star|Звезда", "Egg|Dragon egg|Драконье яйцо", "Orb|Ball of runes|Рунный шар", "Hourglass|Hourglass|Песочные часы", "None|Nothing|Ничего" };
    static readonly string[] Stones = { "Auto|Auto|Авто", "Granite|Grey granite|Серый гранит", "Red|Red granite|Красный гранит", "Black|Black stone|Чёрный камень", "Marble|White marble|Белый мрамор", "Sand|Sandstone|Песчаник", "Slate|Blue slate|Синий сланец", "Bronze|Bronze|Бронза", "Wood|Wood|Дерево" };
    static readonly int[] StoneRgb = { 0x8f8d88, 0xa06a58, 0x35343a, 0xdedad0, 0xc9ab78, 0x5f6b7a, 0x86683c, 0x8a6240 };
    static readonly string[] Glows = { "Gold|Gold|Золото", "Teal|Teal glow|Бирюзовое свечение", "Purple|Purple glow|Фиолетовое свечение", "Red|Red paint|Красная краска", "Blue|Blue glow|Синее свечение", "None|Carved only|Только резьба" };
    static readonly int[] GlowRgb = { 0xd8ad45, 0x46d0c0, 0xa765e0, 0xb8382e, 0x5a97f0, 0 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("height", "Height, voxels (0: as in life)", "Высота, вокс. (0: как в жизни)", 0, 0, 384), Slider("wide", "Thickness, %", "Толщина, %", 100, 60, 180), Menu("stone", "Material", "Материал", Stones), Menu("glow", "Signs, trim", "Знаки, отделка", Glows), Slider("steps", "Steps of the base", "Ступени основания", 2, 0, 6), Text2("text", "Inscription", "Надпись", ""),
        Slider("count", "Stones, faces, banners, hands, idols", "Камней, лиц, знамён, рук, идолов", 5, 1, 16), Menu("hold", "In the hands", "В руках", Holds), Check("moss", "Moss", "Мох", false), Slider("worn", "Worn by time, %", "Разрушение, %", 0, 0, 100), Slider("seed", "Variant", "Вариант", 1, 1, 99) };
    static ShapeParameter Text2(string id, string en, string ru, string def) => new ShapeParameter { Id = id, Label = Lang.L(en, ru), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = def };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Maker(new Args(p, Parameters)).Build();

    sealed class Maker
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, seed, n; readonly double u, w; readonly int rgb; readonly byte st, lit, dim, joint, sign, sign2, gold, black, moss, moss2; readonly bool carved;
        public Maker(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; n = a["count"]; double[] unit = { 80, 56, 64, 56, 96, 64, 56, 80, 64, 72, 72, 48, 56, 80, 80, 80 }; u = a.Life("height", 14, LifeSize) / unit[kind]; w = a["wide"] / 100.0; int s = a["stone"]; if (s == 0) s = new[] { 2, 1, 3, 1, 4, 1, 1, 8, 6, 3, 1, 2, 1, 4, 4, 8 }[kind]; rgb = StoneRgb[s - 1]; st = g.C(rgb); lit = g.C(Tint(rgb, s == 3 ? 1.40 : 1.14)); dim = g.C(Tint(rgb, 0.80)); joint = g.C(Tint(rgb, 0.62)); int l = a["glow"]; carved = l == 5; sign = carved ? joint : g.C(GlowRgb[l]); sign2 = carved ? joint : g.C(Tint(GlowRgb[l], 0.68)); gold = g.C(0xd3a743); black = g.C(0x232226); moss = g.C(0x5f8240); moss2 = g.C(0x78994c);
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));
        static double Frac(double v) => v - Floor(v);
        void Bx(Pen p, double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); p.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, r * u), Max(0.8, r * u), c);
        void L(byte c, Func<double, double, byte> paint, params double[] v) { for (int i = 0; i < v.Length; i++) v[i] *= u; Lathe(g, 0, 0, v, c, 0, paint); }
        void Soft(byte c, Func<double, double, byte> paint, params double[] v) { for (int i = 0; i < v.Length; i++) v[i] *= u; Lathe(g, 0, 0, Smooth(v, 6), c, 0, paint); }
        // square steps below the ground of the thing
        void Steps(double half, double deep, double tall = 2.2, double wide = 2.4) { int m = a["steps"]; for (int i = 0; i < m; i++) { double e = (m - i) * wide; Bx(g, -half - e, -(m - i) * tall, -deep - e, half + e, -(m - i - 1) * tall, deep + e, i % 2 == 0 ? dim : st); } }
        // a rune on the first thing that stands behind the plane z
        void Put(Pen p, int x, int y, double z, int id, int k, byte c, int deep = 1) { int at = I(z * u) - 2, to = at + I(8 * u) + 4; while (at < to && p.Get(x + k + k / 2, y + 2 * k + k / 2, at) == 0) at++; if (at < to) Rune(p, x, y, at, id, k, c, deep); }
        // carves a line of text on the front face at the height y, no wider than the given width
        void Words(double cx, double y, double z, double width, byte c, string text = null)
        {
            text ??= a.Text("text"); if (text.Length == 0) return; var lines = Layout(text, width * u, U(1.4), out int size); int y0 = I(y * u); foreach (var rows in lines) { int tw = rows[0].Length, x0 = I(cx * u + tw * size / 2.0); for (int r = 0; r < rows.Length * size; r++) for (int q = 0; q < tw * size; q++) if (rows[r / size][q / size] == '#') { int px = x0 - 1 - q, py = y0 - 1 - r, pz = I(z * u) - 1, to = pz + I(6 * u) + 3; while (pz < to && g.Get(px, py, pz) == 0) pz++; if (pz < to) g.Set(px, py, pz, c); } y0 -= (rows.Length + 2) * size; }
        }

        public GeneratedShape Build()
        {
            double H = a.Life("height", 14, LifeSize); GeneratorTools.CheckVoxelBudget((long)(H * H * w * H * w * (kind == 6 ? 0.35 : 0.05))); switch (kind) { case 0: Obelisk(); break; case 1: RuneStone(); break; case 2: Monolith(); break; case 3: Stele(); break; case 4: Column(); break; case 5: Sword(); break; case 6: Circle(); break; case 7: Totem(); break; case 8: Head(); break; case 9: Wings(); break; case 10: Banners(); break; case 11: Flame(); break; case 12: Anchor(); break; case 13: Star(); break; case 14: Hands(); break; default: Idols(); break; }
            if (a["worn"] > 0) Wear(); if (a.On("moss")) Overgrow(g, u, seed, moss, moss2, c => c == sign || c == gold); Level(g.S); Crumbs(g.S, a["worn"] > 0 ? 10 + I(24 * u * u) : 10); Join(g.S, Max(1, (int)Ceiling(u))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        // the edges crumble and a corner of the top breaks off
        void Wear()
        {
            double k = a["worn"] / 100.0; Erode(g, u, k, seed, c => false); if (k <= 0.35 || !g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; double cut = (k - 0.35) * 0.5 * (y1 - y0), s = seed % 2 == 0 ? 1 : -1; for (int x = x0; x <= x1; x++) for (int z = z0; z <= z1; z++) { double t = (x - (x0 + x1) / 2.0) / Max(1, x1 - x0) * s; int top = y1 - I(cut * Clamp(0.5 + t * 1.6 + 0.25 * Noise(x / (3.0 * u) + 9, z / (3.0 * u) + 9, seed), 0, 1.3)); for (int y = top; y <= y1; y++) g.Set(x, y, z, 0); }
        }

        void Obelisk()
        {
            double b = 5.2 * w, t = 3.6 * w; Steps(b + 3.4, b + 3.4); Bx(g, -b - 3.4, 0, -b - 3.4, b + 3.4, 6, b + 3.4, st); Bx(g, -b - 4, 0, -b - 4, b + 4, 1.4, b + 4, dim); Bx(g, -b - 4, 5, -b - 4, b + 4, 6.2, b + 4, lit); double y0 = 6.2, y1 = 72, top = 80; F(-b, y0, -b, b, top, b, (x, y, z) => { double e = y < y1 ? b + (t - b) * (y - y0) / (y1 - y0) : t * (top - y) / (top - y1); return Max(Abs(x), Abs(z)) > e ? 0 : y > y1 - 0.4 ? carved ? lit : gold : Max(Abs(x), Abs(z)) > e - 1 / u && Min(Abs(x), Abs(z)) > e - 1.4 / u ? lit : st; });
            // columns of signs: birds, suns, waves and strokes
            string[][] pic = { new[] { ".###.", "#...#", "#.#.#", "#...#", ".###." }, new[] { "##...", "###..", ".####", "..##.", "..#.." }, new[] { ".....", "#.#.#", ".#.#.", ".....", "#####" }, new[] { ".###.", ".#.#.", ".###.", "..#..", ".###." }, new[] { "..#..", ".###.", "#.#.#", "..#..", "..#.." }, new[] { "#####", "#...#", "#.#..", "#....", "#...." }, new[] { "..##.", ".#..#", ".#...", "..##.", "...##" }, new[] { "#...#", "##.##", ".###.", "..#..", "..#.." }, new[] { ".....", ".###.", "#####", "#.#.#", "....." } };
            int k = Max(1, I(t * 1.2 * u / 5)); for (int side = 0; side < 4; side++) { var p = g.At(0, 0, 0, side); int i = side; for (double y = 11; y + 5.0 * k / u < y1 - 2; y += (5.0 * k + Max(2, 1.6 * u)) / u, i++) { double e = b + (t - b) * (y - y0) / (y1 - y0); int z0 = -I(e * u) - 1; var rows = pic[(i * 5 + side * 2 + seed) % pic.Length]; for (int r = 0; r < 5 * k; r++) for (int q = 0; q < 5 * k; q++) if (rows[r / k][q / k] == '#') { int x = I(2.5 * k) - 1 - q, yy = I(y * u) + 5 * k - 1 - r, z = z0; while (z < 0 && p.Get(x, yy, z) == 0) z++; if (carved && k > 1) p.Set(x, yy, z, 0); else p.Set(x, yy, z, sign); } } } Words(0, 5, -b - 5, 2 * b + 5, sign);
        }
        void RuneStone()
        {
            double hw = 14 * w, d = 5.4 * Sqrt(w); Steps(hw, d + 2); F(-hw - 2, -1, -d - 1, hw + 2, 56, d + 1, (x, y, z) => { double v = y / 56, lean = 1.6 * Sin(v * 2 + seed), e = hw * (v < 0.55 ? 1 - 0.06 * Sin(v * 5) : 1 - Pow((v - 0.55) / 0.45, 2.6) * 0.86) + 0.9 * Sin(y * 0.22 + seed), dd = d * (1 - Pow(v, 3) * 0.5); double ax = Abs(x - lean) / e, az = Abs(z) / dd; if (ax > 1 || az > 1 || ax > 0.82 && az > 0.60 + (1 - ax) * 2.2) return 0; double m = Noise(x / 7 + 30, y / 7 + z / 5 + 30, seed); return m > 0.70 ? lit : m < 0.24 ? dim : st; });
            // a band with runes goes round, a knot in the middle
            foreach (int side in new[] { 0, 2 })
            {
                var p = g.At(0, 0, 0, side); void Dot(double x, double y, byte c, int deep) { int ix = (int)Floor(x * u), iy = (int)Floor(y * u), z = I(-(d + 1) * u) - 1; while (z < 0 && p.Get(ix, iy, z) == 0) z++; if (z < 0) for (int q = 0; q < deep; q++) p.Set(ix, iy, z + q, c); } double Ex(double y) => hw * (y / 56 < 0.55 ? 1 : 1 - Pow((y / 56 - 0.55) / 0.45, 2.6) * 0.86); double inn = 6.6, step = 0.6 / u; for (double y = 6; y < 50; y += step) for (double x = -hw; x < hw; x += step) { double e1 = Min(Ex(y) - Abs(x), (51 - y) * 0.9); double lx = Abs(x) * 1.0, r = Sqrt(Sq(lx) + Sq(y - 27)); if (Abs(e1 - 1.7) < 0.35 || Abs(e1 - inn - 0.6) < 0.35) Dot(x, y, carved ? joint : sign2, 1); double t8 = Atan2(y - 27, x) / (PI / 4); t8 = (t8 - Round(t8)) * PI / 4; double al = r * Cos(t8), o = Abs(r * Sin(t8)), th = Max(0.36, 0.5 / u); if (r < 6.6 * Min(1, w) + 0.6 && (r < 1.3 || Abs(r - 2.8) < th || r > 2.8 && o < th || o < 1.5 && (Abs(al - 4.9) < th * 0.9 || Abs(al - 6.6) < th * 0.9))) Dot(x, y, sign, 1); } int k = Max(1, U(0.85)); int i = seed; for (double y = 9; y < 40; y += 6.0 * k / u + 0.6) foreach (int s in new[] { -1, 1 }) { double x = s * (Ex(y + 2.5) - 4.4); int xx = I(x * u - 1.5 * k), yy = I(y * u), z = I(-(d + 1) * u) - 1; while (z < 0 && p.Get(xx + k, yy + 2 * k, z) == 0) z++; if (z < 0) Rune(p, xx, yy, z, i += 3, k, sign, Max(1, U(0.7))); } for (double x = -5.4; x < 5.5; x += 3.6 * k / u + 0.8) { int z = I(-(d + 1) * u) - 1, xx = I(x * u - 1.5 * k), yy = I(43.4 * u); while (z < 0 && p.Get(xx + k, yy + 2 * k, z) == 0) z++; if (z < 0) Rune(p, xx, yy, z, i += 5, k, sign, Max(1, U(0.9))); }
            }
            for (int q = 0; q < 7; q++) { double t = q * 0.9 + 0.3, x = Cos(t) * (hw + 1), z = Sin(t) * (d + 2.4), r = 2 + 1.4 * Hash(q, 1, seed); Ball(g, x * u, 0.4 * u, z * u, r * u, r * 0.8 * u, r * u, q % 2 == 0 ? dim : st); }
        }
        void Monolith()
        {
            double hw = 11 * w, d = 5 * w; Steps(hw + 2, d + 2); F(-hw, 0, -d, hw, 64, d, (x, y, z) => { double ax = Abs(x), az = Abs(z), cut = Max(1 / u, 1.2); if (ax > hw - cut && az > d - cut && ax - hw + az - d > -cut) return 0; double slope = 64 - Abs(x + hw) * 0.22; if (y > slope) return 0; bool rim = ax > hw - 1.4 && az > d - 1 / u - 0.2 || y > slope - 1.2; return rim ? lit : st; }); int k = Max(1, I(hw * 2 * u / 26)); double tall = 7.0 * k / u; for (int side = 0; side < 4; side++) { var p = g.At(0, 0, 0, side); double e = side % 2 == 0 ? hw : d, depth = side % 2 == 0 ? d : hw; int cols = Max(1, (int)((2 * e * u - 3 * k) / (4.6 * k))); int id = side * 7 + seed; for (double y = 5; y + tall < 57; y += tall) for (int c = 0; c < cols; c++) { id++; if (Hash(id, 3, seed) < 0.10) continue; int x = I((c - (cols - 1) / 2.0) * 4.6 * k - 1.5 * k); Put(p, x, I(y * u), -depth, id * 5 + (int)(Hash(id, 1, seed) * 9), k, Hash(id, 2, seed) < 0.30 ? sign2 : sign); } }
            foreach (int q in new[] { 0, 1, 2, 3 }) { var p = g.At(0, 0, 0, q); double e = q % 2 == 0 ? hw : d, depth = q % 2 == 0 ? d : hw; Bx(p, -e - 1.4, 0, -depth - 1.4, e + 1.4, 3, -depth + 1, dim); }
        }
        void Stele()
        {
            double hw = 15 * w, d = 3.4; Steps(hw + 2, d + 2.4); Bx(g, -hw - 2, 0, -d - 2.4, hw + 2, 5, d + 2.4, dim); Bx(g, -hw - 1, 5, -d - 1.2, hw + 1, 6.4, d + 1.2, lit); double spring = 56 - hw; bool In(double x, double y, double b) => Abs(x) < hw - b && (y < spring || Sqrt(x * x + Sq(y - spring)) < hw - b); F(-hw, 6.4, -d, hw, 56, d, (x, y, z) => !In(x, y, 0) ? 0 : In(x, y, 2) && z < -d + 1.2 ? -1 : In(x, y, 1) ? st : lit); double zz = -d + 1.2; F(-hw, 6.4, zz, hw, 56, zz + 1 / u + 0.01, (x, y, z) => !In(x, y, 2) ? 0 : st);
            // sun with rays over a king on a throne and a guest
            void Flat(double x0, double y0, double x1, double y1, byte c) => Bx(g, x0, y0, zz - 1.0, x1, y1, zz + 0.4, c); byte fig = lit; F(-hw, 40, zz - 1, hw, 56, zz, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 47.4)), t = Atan2(y - 47.4, x); if (!In(x, y, 2.4)) return 0; if (q < 3.0) return sign; if (q < 3.9) return 0; return y < 50 && q < 7.4 && Frac(t / (2 * PI) * 14) < 0.42 ? sign : Abs(y - 47.4 - (Abs(x) - 4) * 0.14) < 1.5 - (Abs(x) - 4) * 0.10 && Abs(x) > 3.8 && Abs(x) < 11.5 ? fig : 0; });
            void Man(double x, int s, bool sits, bool crown) { if (sits) { Flat(x - 2.4, 25, x + 2.4, 26.2, dim); Flat(x + (s > 0 ? -3.4 : 2.0), 25, x + (s > 0 ? -2.0 : 3.4), 35, dim); Flat(x + (s > 0 ? -2 : -1.4), 26.2, x + (s > 0 ? 1.4 : 2), 32, fig); Flat(Min(x, x + s * 4), 29, Max(x, x + s * 4), 30.6, fig); Flat(x + (s > 0 ? 2.8 : -4.2), 25, x + (s > 0 ? 4.2 : -2.8), 30, fig); } else { Flat(x - 1.6, 25, x + 1.6, 33.4, fig); Flat(x - 2.2, 25, x + 2.2, 27.4, fig); } double y = sits ? 32 : 33.4; Flat(Min(x, x + s * 4.4), y - 2.4, Max(x, x + s * 4.4), y - 1.2, fig); Flat(x - 1.3, y + 0.6, x + 1.3, y + 3.4, fig); if (crown) { Flat(x - 1.5, y + 3.4, x + 1.5, y + 4.6, sign); Flat(x - 0.5, y + 4.6, x + 0.5, y + 6, sign); } else Flat(x - 1.7, y + 2.4, x + 1.7, y + 3.8, dim); } Man(6.4 * Min(1, w), -1, true, true); Man(-6.6 * Min(1, w), 1, false, false); Flat(-1.2, 27, 1.2, 28, dim); Flat(-0.5, 25, 0.5, 27, dim); Flat(-0.8, 28, 0.8, 30, sign);
            if (a.Text("text").Length > 0) Words(0, 21, -d, hw * 2 - 5, sign); else { int k = Max(1, U(0.62)); int id = seed; for (double y = 20; y > 8; y -= (5.0 * k + 2) / u) for (double x = -hw + 3; x < hw - 3; x += 4.0 * k / u) { id++; if (Hash(id, 1, seed) < 0.12) continue; Put(g, I(x * u), I((y - 5.0 * k / u + 1) * u), zz - 1, id * 3, k, carved ? joint : sign); } }
        }
        void Column()
        {
            double r = 6.4 * w; Steps(r + 6, r + 6); Bx(g, -r - 6, 0, -r - 6, r + 6, 2, r + 6, dim); Bx(g, -r - 4.6, 2, -r - 4.6, r + 4.6, 15, r + 4.6, st); Bx(g, -r - 6, 15, -r - 6, r + 6, 17, r + 6, lit); for (int q = 0; q < 4; q++) { var p = g.At(0, 0, 0, q); Bx(p, -r - 2.6, 4.4, -r - 4.6, r + 2.6, 13, -r - 3.8, 0); Bx(p, -r - 2.6, 4.4, -r - 3.8, r + 2.6, 13, -r - 3, dim); if (q == 0 && a.Text("text").Length > 0) { Words(0, 10.4, -r - 4.6, 2 * r + 4, sign); continue; } p.Fill(-6 * u, 4.4 * u, (-r - 4.6) * u, 6 * u, 13 * u, (-r - 3.8) * u, (x, y, z) => { double dx = Abs(x / u), dy = y / u - 8.7, e = Sqrt(dx * dx * 0.7 + dy * dy); return e < 3.6 && e > 2.5 && Frac(Atan2(dy, dx) * 3) < 0.7 ? sign : e < 1.3 ? sign : 0; }); }
            Soft(lit, null, 17, r + 2.4, 18.4, r + 2.4, 19.6, r + 0.6, 20.4, r + 1.6, 21.4, r); double y0 = 21.4, y1 = 74; L(st, (y, t) => { double v = (y / u - y0) / 6.2 - t / (2 * PI), f = Frac(v); if (f < 0.16) return lit; int i = (int)Floor(v); double s = Frac(t / (2 * PI) * 9 + i * 0.37 + i * 0.5); int id = (int)Floor(t / (2 * PI) * 9 + i * 0.37 + i * 0.5) + i * 9; double h = 0.48 + 0.34 * Hash(id, 1, seed); return f < h && s > 0.26 && s < 0.66 || f < h + 0.12 && s > 0.36 && s < 0.56 ? dim : st; }, y0, r, y1, r * 0.86); F(-r - 1, y0, -r - 1, r + 1, y1, r + 1, (x, y, z) => { double q = Sqrt(x * x + z * z), rr = r * (1 - 0.14 * (y - y0) / (y1 - y0)); if (q < rr || q > rr + 0.9) return 0; return Frac((y - y0) / 6.2 - Atan2(z, x) / (2 * PI)) < 0.16 ? lit : 0; });
            Soft(lit, null, 74, r * 0.95, 75, r * 1.1, 76.4, r * 0.95, 78, r * 1.5); Bx(g, -r * 1.7, 78, -r * 1.7, r * 1.7, 80, r * 1.7, lit); L(st, null, 80, r * 0.7, 83, r * 0.7);
            // winged victory made of simple shapes
            byte m = carved ? lit : sign, m2 = carved ? st : sign2; Soft(m, null, 83, 3.4, 86, 2.9, 90, 1.8, 92, 2.0, 94, 1.0); O(0, 95.4, 0, 1.6, m); foreach (int s in new[] { -1, 1 }) { F(Min(0, s * 9), 86, 0.4, Max(0, s * 9), 101, 2.4, (x, y, z) => { double ax = Abs(x), top = 92 + ax * 1.0 - Sq(Max(0, ax - 6)) * 0.5, low = 87.4 + ax * 0.75 + 1.2 * Abs(Sin(ax * 1.3)); return ax > 0.8 && y < top && y > low ? (int)(ax * 0.8 + y * 0.2) % 2 == 0 ? m : m2 : 0; }); } R(-1.6, 91.6, -0.4, -4.4, 96, -1.6, 0.8, 0.7, m); R(1.4, 91.4, -0.4, 2.8, 89.4, -2.4, 0.8, 0.7, m); F(-6.6, 95, -2.6, -2.6, 99, -1, (x, y, z) => { double q = Sqrt(Sq(x + 4.6) + Sq(y - 97)); return q < 2.0 && q > 1.0 ? m : 0; });
        }
        void Sword()
        {
            double r = 17 * w; Steps(r, r * 0.8); F(-r - 1, 0, -r, r + 1, 27, r, (x, y, z) => { double q = Sqrt(Sq(x / r) + Sq(z / (r * 0.82))), t = Atan2(z, x), e = 1 + 0.10 * Sin(t * 3 + seed) + 0.06 * Sin(t * 7), top = 25 * Pow(Max(0, 1 - Pow(q / e, 1.7)), 0.55); top = Floor(top / 4.2) * 4.2 + Min(4.2, (top - Floor(top / 4.2) * 4.2) * 2.4); if (y > top) return 0; double m = Noise(x / 6 + z / 9 + 30, y / 5 + 30, seed); return m > 0.68 ? lit : m < 0.27 ? dim : st; }); byte steel = g.C(0xc3c8cf), steel2 = g.C(0x9aa1ab), lea = g.C(0x6a3b28); double y0 = 14, guard = 47; F(-3, y0, -1.2, 3, guard, 1.2, (x, y, z) => { double ax = Abs(x), e = 2.7 * Min(1.2, w); return ax > e || Abs(z) > 1.1 - ax * 0.30 + 0.45 / u ? 0 : ax < Max(0.45, 0.5 / u) ? steel2 : steel; }); if (!carved) { int k = Max(1, U(0.42)); for (int i = 0; i < 3; i++) foreach (int side in new[] { 0, 2 }) { var p = g.At(0, 0, 0, side); int yy = I((29 + i * 5) * u), z = I(-2 * u); while (z < 0 && p.Get(0, yy, z) == 0) z++; Rune(p, -I(1.5 * k), yy, z, i * 4 + seed, k, sign); } }
            F(-8, guard, -1.6, 8, guard + 4, 1.6, (x, y, z) => { double ax = Abs(x) / 7.4, mid = guard + 1.6 + ax * ax * 1.4; return ax < 1 && Abs(y - mid) < 1.25 ? gold : 0; }); foreach (int s in new[] { -1, 1 }) O(s * 7.4, guard + 3, 0, 1.6, gold); R(0, guard + 2.6, 0, 0, guard + 12.4, 0, 1.25, 1.1, lea, true); for (double y = guard + 3.6; y < guard + 12; y += 2) R(0, y, 0, 0, y + 0.6, 0, 1.5, 1.5, gold, true); O(0, guard + 14.2, 0, 2.5, gold); O(0, guard + 14.2, -1.9, 1.2, carved ? g.C(0xb8322c) : sign); O(0, guard + 14.2, 1.9, 1.2, carved ? g.C(0xb8322c) : sign); byte leaf = g.C(0x5b8a43), fl = g.C(0xe9e4d6); for (int i = 0; i < 16; i++) { double t = i * 0.42 + 0.2, q = r * (1.02 + 0.10 * Hash(i, 1, seed)), x = Cos(t) * q, z = Sin(t) * q * 0.82; Bx(g, x - 0.7, 0, z - 0.7, x + 0.7, 2 + 2 * Hash(i, 2, seed), z + 0.7, leaf); if (i % 3 == 0) Bx(g, x - 0.8, 3.4, z - 0.8, x + 0.8, 5, z + 0.8, fl); }
        }
        void Circle()
        {
            int m = Max(3, n + 3); double R0 = Max(26, m * 5.4) * 1.0; int stp = a["steps"]; if (stp > 0) L(g.C(0x7a9a52), (y, t) => y > -1.2 * u ? g.C(0x7a9a52) : g.C(0x755a40), -1 - stp * 1.0, R0 + 9, 0, R0 + 8); void Stone(double x, double z, double t, double hw, double hh, double d, int id) { double co = Cos(t), si = Sin(t), e = hw + d; F(x - e, -2, z - e, x + e, hh, z + e, (px, py, pz) => { double dx = px - x, dz = pz - z, lx = dx * co + dz * si, lz = -dx * si + dz * co, v = py / hh, w1 = hw * (1.06 - 0.16 * v + 0.05 * Sin(py * 0.5 + id)), d1 = d * (1.05 - 0.18 * v); if (Abs(lx) > w1 || Abs(lz) > d1 || Abs(lx) > w1 - 1 && Abs(lz) > d1 - 1) return 0; double q = Noise(lx / 4 + id * 7 + 20, py / 5 + lz / 6 + 20, seed); return q > 0.70 ? lit : q < 0.26 ? dim : st; }); if (!carved && hw > 3) { int k = Max(1, U(0.75)); for (int i = 0; i < 2; i++) { int cx = I((x - Sin(-t) * 0) * u), yy = I((hh * 0.42 + i * 6.4 * k / u) * u); double nx = si * -1, nz = co * 1; double sgn = x * nx + z * nz > 0 ? -1 : 1; for (int r = 0; r < 5 * k; r++) for (int q = 0; q < 3 * k; q++) { var rows = Signs[(id * 3 + i * 5) % Signs.Length].Split(','); if (rows[r / k][q / k] != '#') continue; double lx = (q - 1.5 * k + 0.5) / u; for (double o = d + 1; o > 0; o -= 0.5 / u) { int ax = (int)Floor((x + co * lx + nx * sgn * o) * u), az = (int)Floor((z + si * lx + nz * sgn * o) * u); if (g.Get(ax, yy - r, az) != 0) { g.Set(ax, yy - r, az, sign); break; } } } } } }
            for (int i = 0; i < m; i++) { double t = i * 2 * PI / m + PI / 2 + PI / m, x = Cos(t) * R0, z = Sin(t) * R0; bool fallen = a["worn"] > 30 && Hash(i, 9, seed) < a["worn"] / 250.0; if (fallen) { F(x - 9, -1, z - 5, x + 9, 4.6, z + 5, (px, py, pz) => Abs(px - x) < 8.4 - Abs(pz - z) * 0.2 && Abs(pz - z) < 3.6 && py < 4.2 ? Noise(px / 4 + 20, pz / 4 + 20, i) > 0.6 ? lit : st : 0); continue; } Stone(x, z, t + PI / 2, 4.4 * w, 23 + 2.4 * Hash(i, 2, seed) * (a["worn"] > 0 ? 2 : 0), 2.9 * w, i); }
            // stones laid across the tops, a larger gate in the middle and an altar
            if (a["worn"] < 70) for (int i = 0; i < m; i++) { if (Hash(i, 5, seed) < a["worn"] / 100.0 || a["worn"] > 0 && i % 3 == 1) continue; double t0 = i * 2 * PI / m + PI / 2 + PI / m, t1 = t0 + 2 * PI / m, x0 = Cos(t0) * R0, z0 = Sin(t0) * R0, x1 = Cos(t1) * R0, z1 = Sin(t1) * R0, l = Sqrt(Sq(x1 - x0) + Sq(z1 - z0)), dx = (x1 - x0) / l, dz = (z1 - z0) / l; F(Min(x0, x1) - 6, 22.4, Min(z0, z1) - 6, Max(x0, x1) + 6, 28, Max(z0, z1) + 6, (px, py, pz) => { double al = (px - x0) * dx + (pz - z0) * dz, o = Abs(-(px - x0) * dz + (pz - z0) * dx); if (al < -0.3 || al > l + 0.3 || o > 3.2 * w || o > 3.2 * w - 0.8 && py > 27) return 0; return Noise(al / 6 + i * 5 + 20, py / 5 + 20, seed) > 0.66 ? lit : al < 0.5 || al > l - 0.5 ? joint : st; }); }
            foreach (int s in new[] { -1, 1 }) Stone(s * 8.4, 8, 0, 4.4 * w, 32, 3.4 * w, 40 + s); Bx(g, -14.6, 31.4, 8 - 3.8 * w, 14.6, 37, 8 + 3.8 * w, st); Bx(g, -14.6, 36, 8 - 3.8 * w, 14.6, 37, 8 + 3.8 * w, lit); Bx(g, -8, 0, -11, 8, 1.4, -3, dim); Bx(g, -6, 1.4, -10, -3, 5, -4, st); Bx(g, 3, 1.4, -10, 6, 5, -4, st); Bx(g, -8.4, 5, -11.4, 8.4, 7.4, -2.6, lit); if (!carved) { O(0, 9, -7, 1.9, sign); }
        }
        void Totem()
        {
            int m = Clamp(n, 1, 8); double tall = 76.0 / m, r = 8 * Min(1.3, w); Steps(r + 1, r + 1); byte red = g.C(0xb23a2c), teal = g.C(0x2f8c88), cream = g.C(0xefe2c2), dark = g.C(0x2f2a2a), yel = g.C(0xd9a23a); L(st, null, 0, r * 0.9, 77, r * 0.82); for (int i = 0; i < m; i++)
            {
                double y0 = 1 + i * tall, h = tall - 0.6, cy = y0 + h * 0.5; int type = (i + seed) % 4; byte skin = type == 0 ? st : type == 1 ? teal : type == 2 ? red : lit; double k = h / 15.2; F(-r, y0, -r - 1, r, y0 + h, r, (x, y, z) => { double q = Sqrt(x * x + z * z), v = (y - y0) / h, rr = r * (0.90 + 0.10 * Sin(v * PI)); return q < rr ? v < 0.05 || v > 0.95 ? dark : z > r * 0.35 ? st : skin : 0; });
                double Face(double x) => -Sqrt(Max(0, r * r - x * x)) * 0.97; void P(double x0, double yy0, double x1, double yy1, double outw, byte c) { for (int px = I(x0 * u); px < Max(I(x0 * u) + 1, I(x1 * u)); px++) { double f = Face((px + 0.5) / u); g.Box(px, I((y0 + yy0 * k) * u), I((f - outw) * u), px + 1, Max(I((y0 + yy0 * k) * u) + 1, I((y0 + yy1 * k) * u)), I((f + 1.6) * u), c); } }
                foreach (int s in new[] { -1, 1 }) { double a0 = s > 0 ? 1.0 : -5.4, b0 = a0 + 4.4; P(a0, 8.2, b0, 12.2, 0.6, cream); P(a0 + 1.2, 9, b0 - 1.2, 11.4, 1.0, dark); P(a0 - 0.4, 12.2, b0 + 0.4, 13.6, 1.2, dark); }
                if (type == 0) { F(-2, y0 + 5 * k, -r - 7, 2, y0 + 9.4 * k, -r + 2, (x, y, z) => { double v = (-z - r + 2) / 9, top = 9.4 - v * v * 5.4, low = 5.4 - v * 0.6; double yy = (y - y0) / k; return Abs(x) < 1.9 - v * 1.1 && yy < top && yy > low ? yel : 0; }); P(-4.4, 2.4, 4.4, 4.6, 0.3, red); } else if (type == 1) { P(-1.4, 5.6, 1.4, 8.6, 1.6, teal); P(-4.8, 1.6, 4.8, 5, 0.8, red); for (int q = -2; q <= 2; q++) P(q * 1.9 - 0.7, 3.4, q * 1.9 + 0.7, 5, 1.1, cream); foreach (int q in new[] { -1, 1 }) P(q * 3.2 - 0.6, 1.6, q * 3.2 + 0.6, 3.6, 1.1, cream); } else if (type == 2) { P(-2.2, 5, 2.2, 8.4, 2.2, yel); P(-1.4, 5.4, -0.4, 6.4, 2.4, dark); P(0.4, 5.4, 1.4, 6.4, 2.4, dark); P(-4, 1.4, 4, 3.6, 0.6, cream); P(-4, 2.2, 4, 2.9, 0.9, dark); } else { P(-1.2, 5.4, 1.2, 8.4, 1.4, dark); P(-3.6, 1.8, 3.6, 4.4, 0.8, cream); P(-2.8, 2.4, 2.8, 3.8, 1.1, red); foreach (int s in new[] { -1, 1 }) P(s * 4.6 - 0.9, 4.6, s * 4.6 + 0.9, 7.4, 0.5, teal); } foreach (int s in new[] { -1, 1 }) F(s > 0 ? r * 0.55 : -r * 1.3, y0 + 11 * k, -2.4, s > 0 ? r * 1.3 : -r * 0.55, y0 + 16.4 * k, 1.4, (x, y, z) => { double yy = (y - y0) / k; return type % 2 == 0 && Sq((Abs(x) - r * 0.9) / 2.4) + Sq((yy - 13.4) / 2.7) < 1 ? z < -1.2 ? dark : skin : 0; });
            }
            // wings of the topmost bird
            foreach (int s in new[] { -1, 1 }) F(s > 0 ? r * 0.7 : -r * 0.7 - 17, 58, -1.6, s > 0 ? r * 0.7 + 17 : -r * 0.7, 76, 1.2, (x, y, z) => { double ax = Abs(x) - r * 0.7, v = ax / 17, top = 70 + 4.6 * Sin(v * 2.4), low = 64 + v * 3.4 + 2 * Abs(Sin(ax * 0.62)); if (y > top || y < low) return 0; double f = Frac(ax / 5.07); return y > top - 1.4 ? dark : y > top - 3.4 ? red : f < 0.22 ? dark : y < low + 2.4 ? cream : teal; }); Bx(g, -r * 0.7, 77, -r * 0.7, r * 0.7, 80, r * 0.7, dark); if (a.Text("text").Length > 0) { Bx(g, -r - 3, 0, -r - 3, r + 3, 6, -r + 2, st); Words(0, 5, -r - 3.4, 2 * r + 4, cream); }
        }
        void Head()
        {
            double W = 11 * w, D = 9.4 * w; Steps(W + 3, D + 4); Bx(g, -W - 3, 0, -D - 4, W + 3, 4, D + 4, dim); double S(double a0, double b0, double k) { double h = Max(0, k - Abs(a0 - b0)) / k; return Min(a0, b0) - h * h * k * 0.25; } F(-W - 5, 3, -D - 7, W + 5, 64, D + 3, (x, y, z) =>
            {
                double v = (y - 20) / 44, ax = Abs(x); double hw = W * (y < 20 ? 0.92 + (20 - y) * 0.016 : 0.86 + 0.14 * Sin(Clamp(v * 1.5, 0, 1) * PI)) * (y > 58 ? 1 - Sq((y - 58) / 9) : 1), back = D * (y < 20 ? 0.92 : 0.78 + 0.3 * Clamp(v, 0, 1)), front = y < 20 ? D * 0.80 : D * (0.86 + 0.16 * (1 - v)); double body = Max(ax - hw, z > 0 ? z - back : -z - front); body = Max(body, (ax - hw + (z > 0 ? z - back : -z - front)) * 0.72 + 1.6); body = Max(body, y - 63.4); double brow = Max(Max(ax - W * 0.92, Abs(y - 50.4) - 1.9), Max(z + 2, -z - D - 2.2)); double nose = Max(Max(ax - 1.8 * w - (50 - y) * 0.09 * w, Max(y - 50, 33 - y)), Max(z + 2, -z - D - 1.6 - (50 - y) * 0.15)); double lips = Max(Max(ax - 5.0 * w, Abs(y - 28.4) - 1.9), Max(z + 2, -z - D - 1.7)); double chin = Max(Max(ax - 6 * w, Abs(y - 22.4) - 2.4), Max(z + 2, -z - D - 1.6)); double ear = Max(Max(Abs(ax - W - 0.4) - 1.3, Abs(y - 41) - 9), Abs(z - 0.6) - 2.2); double d = S(S(S(S(S(body, brow, 1.6), nose, 1.2), lips, 0.8), chin, 1.6), ear, 0.6); if (y < 20) { double sh = Max(Max(ax - W - 3.4 + Max(0, y - 12) * 0.45, Abs(z) - D), y - 19); d = Min(d, sh); }
                double eye = Max(Max(Abs(ax - 5.4 * w) - 3.1 * w, Abs(y - 45.4) - 2.6), -z - D * 1.4); if (eye < 0 && z < -D * 0.66) return carved ? -1 : z < -D * 0.74 ? -1 : Sqrt(Sq(ax - 5.2 * w) + Sq(y - 45.4)) < 1.5 ? black : g.C(0xeae5d6); if (Abs(y - 28.4) < 0.45 && ax < 4.6 * w && z < -D - 0.4) return 0; if (d > 0) return 0; double q = Noise(x / 6 + 30, y / 6 + z / 6 + 30, seed); return q > 0.72 ? lit : q < 0.25 ? dim : st;
            }); if (!carved) { byte topk = g.C(0x9a4a3a); L(topk, (y, t) => y > 70 * u ? g.C(0x7f3b2f) : topk, 62.6, 8.4 * w, 64, 9.4 * w, 70, 9.4 * w, 70, 5 * w, 73, 5 * w); } Words(0, 3.2, -D - 5, 2 * W + 4, sign);
        }
        void Wings()
        {
            double b = 5.4 * w; Steps(b + 5, b + 5); Bx(g, -b - 5, 0, -b - 5, b + 5, 3, b + 5, dim); Bx(g, -b - 3, 3, -b - 3, b + 3, 12, b + 3, st); Bx(g, -b - 4, 12, -b - 4, b + 4, 14, b + 4, lit); F(-b, 14, -b, b, 46, b, (x, y, z) => { double e = b * (1 - (y - 14) * 0.007); double ax = Abs(x), az = Abs(z); return ax > e || az > e || ax + az > e * 1.62 ? 0 : ax + az > e * 1.5 ? lit : st; }); Bx(g, -b - 1.6, 46, -b - 1.6, b + 1.6, 49, b + 1.6, lit); int k = Max(1, U(1.0)); for (int side = 0; side < 4; side++) for (int i = 0; i < 4; i++) { var p = g.At(0, 0, 0, side); int yy = I((17 + i * 7) * u), z = I(-b * u) - 1; while (z < 0 && p.Get(0, yy + 2 * k, z) == 0) z++; Rune(p, -I(1.5 * k), yy, z, side * 4 + i * 3 + seed, k, sign); }
            O(0, 54, 0, 5.4, carved ? lit : sign); L(gold, null, 48.6, 4, 49.8, 4); byte f0 = lit, f1 = st, f2 = dim; foreach (int s in new[] { -1, 1 }) F(s > 0 ? 3 : -32, 34, -1.5, s > 0 ? 32 : -3, 74, 1.5, (x, y, z) => { double ax = Abs(x) - 3, yy = y - 50; double t = Atan2(yy + 6, ax + 2), q = Sqrt(Sq(ax + 2) + Sq(yy + 6)); if (t < -0.75 || t > 1.28) return 0; double fe = (t + 0.75) / 2.03 * 9; int i = (int)Floor(fe); double len = 12 + 19 * Sin(Clamp((i + 0.8) / 9.0, 0, 1) * 1.7) * 0.98; double tip = len - Sq(Frac(fe) - 0.5) * 9; if (q > tip) return 0; double layer = q / len; if (Abs(z) > 1.4 * (1 - layer * 0.62) + 0.4 / u) return 0; if (layer < 0.42) return (int)(q * 0.8 + Frac(fe * 1.4)) % 2 == 0 ? f0 : f1; return Frac(fe) < 0.16 ? f2 : layer > 0.93 && !carved ? sign2 : layer < 0.70 ? f1 : f0; }); Words(0, 9, -b - 3.6, 2 * b + 4, sign);
        }
        void Banners()
        {
            int m = Clamp(n, 1, 9); byte pole = g.C(0x5b4030), red = g.C(0xa8332c), blue = g.C(0x31588f), cream = g.C(0xe9dfc4); int[] cloth = { 0xa8332c, 0x31588f, 0x3f7348, 0x7b4a92, 0xc78a2c }; double gap = 19 * Max(1, w); Steps((m - 1) * gap / 2 + 6, 6); if (m > 1 || a["steps"] > 0) Bx(g, -(m - 1) * gap / 2 - 6, 0, -6, (m - 1) * gap / 2 + 6, 1.6, 6, st); for (int i = 0; i < m; i++)
            {
                double x = (i - (m - 1) / 2.0) * gap; Bx(g, x - 4, 0, -4, x + 4, 5, 4, dim); Bx(g, x - 3, 5, -3, x + 3, 7, 3, lit); R(x, 6, 0, x, 68, 0, 1.0, 0.9, pole, true); F(x - 2, 66, -1, x + 2, 73, 1, (px, y, z) => { double v = (y - 66) / 7; return Abs(px - x) < 1.9 * Sin(Pow(v, 0.7) * PI) + 0.3 ? gold : 0; }); R(x - 7.4, 62, -1.6, x + 7.4, 62, -1.6, 0.8, 0.8, pole, true); foreach (int s in new[] { -1, 1 }) O(x + s * 7.8, 62, -1.6, 1.3, gold); int c = cloth[(i % 2 == 0 ? seed : seed + 1) % 5]; byte c0 = g.C(c), c1 = g.C(Tint(c, 0.78)); int kindOf = (seed + i / 2) % 4; F(x - 6.4, 24, -4.2, x + 6.4, 62, 0, (px, y, z) => { double dx = px - x, v = (61.6 - y) / 36, bot = 26 + (1 - Abs(dx) / 6.4) * 7; if (y < bot || Abs(dx) > 6.2) return 0; double fold = -2.0 - 0.8 * Sin(v * 5 + dx * 0.25) * v; if (Abs(z - fold) > Max(0.5 / u, 0.45) + 0.0001) return 0; double e = Min(6.2 - Abs(dx), y - bot + 0.0); if (e < 1.2) return carved ? cream : gold; double cy = y - 47, q = Sqrt(dx * dx + cy * cy); bool mark; switch (kindOf) { case 0: mark = Abs(dx) < 1.1 && Abs(cy) < 6 || Abs(cy - 1.4) < 1.1 && Abs(dx) < 3.8; break; case 1: mark = q < 4.4 && q > 3.0 || q < 1.6; break; case 2: { double t = Atan2(cy, dx) + PI / 2; mark = q < 4.6 * (0.55 + 0.45 * Abs(Cos(t * 2.5))); break; } default: mark = Abs(dx) + Abs(cy) * 0.7 < 4.4 && Abs(dx) + Abs(cy) * 0.7 > 2.4 || Abs(dx) + Abs(cy) * 0.7 < 1.2; break; } if (mark) return cream; return y < 36 && Abs(Frac((y - Abs(dx) * 0.8) / 5) - 0.5) < 0.12 ? cream : Sin(v * 5 + dx * 0.25) > 0.55 ? c1 : c0; });
            }
        }
        void Flame()
        {
            double r = 15 * w; byte fire = g.C(0xe2622b), f1 = g.C(0xf2a532), f2 = g.C(0xfbe07a); Steps(r + 7, r + 7); Bx(g, -r - 7, 0, -r - 7, r + 7, 3, r + 7, dim); Bx(g, -r - 6, 2, -r - 6, r + 6, 3, r + 6, st); F(-r - 3, 3, -r - 3, r + 3, 11, r + 3, (x, y, z) => { double q = Sqrt(x * x + z * z), t = Atan2(z, x) + PI / 2, f = Abs(((t / (2 * PI) * 5 + 10) % 1) - 0.5) * 2; double e = (r + 2) * (0.42 + 0.58 * Pow(f, 1.25)); if (q > e) return 0; double top = 4 + 6 * (1 - q / e) + 0.6; double side = ((t / (2 * PI) * 5 + 10) % 1) < 0.5 ? 1 : 0; return y < top + 1 ? side > 0 ? carved ? lit : gold : carved ? st : g.C(0x9c7430) : 0; }); L(dim, null, 9, 4.4, 12, 4.4); L(black, null, 12, 3.4, 12.6, 3.4); F(-6, 12, -6, 6, 34, 6, (x, y, z) => { double v = (y - 12) / 21, t = Atan2(z, x), q = Sqrt(Sq(x - 0.9 * Sin(v * 5)) + Sq(z - 0.7 * Cos(v * 4))), e = 4.8 * Pow(Max(0, 1 - v), 0.75) * (v < 0.15 ? 0.7 + v * 2 : 1) * (0.80 + 0.20 * Cos(t * 5 + v * 5)); return q > e ? 0 : q < e * 0.4 && v < 0.6 ? f2 : q < e * 0.74 ? f1 : fire; });
            Bx(g, -r - 3, 3, r + 1, r + 3, 40, r + 6, st); Bx(g, -r - 4, 38, r + 0.4, r + 4, 41, r + 6.6, lit); Bx(g, -r - 1, 6, r + 1, r + 1, 36, r + 1.6, 0); Bx(g, -r - 1, 6, r + 1.6, r + 1, 36, r + 2.4, dim); if (a.Text("text").Length > 0) Words(0, 31, r + 0.9, 2 * r, sign); else { int k = Max(1, U(0.62)); for (int row = 0; row < 4; row++) { int ry = Min(I(29 * u), I(37 * u) - 5 * k) - row * (5 * k + 3); if (ry < I(5 * u)) break; for (double x = -r + 1; x < r - 1; x += 4.0 * k / u) if (Hash((int)(x * 3), row, seed) > 0.16) Rune(g, I(x * u), ry, I((r + 1.6) * u), (int)(x * 7) + row * 5 + 90, k, sign); } } foreach (int s in new[] { -1, 1 }) { double x = s * (r + 3.6); L(st, null, 0, 0.1, 0.2, 0.1); for (int i = 0; i < 3; i++) O(x, 5.4, -r - 1 + i * 0.1, 2.2, lit); Bx(g, x - 2.4, 3, -r - 3.4, x + 2.4, 4.4, -r + 1.4, dim); }
        }
        void Anchor()
        {
            byte iron = g.C(0x55595f), iron2 = g.C(0x6c7178), rope = g.C(0xb89a68), rope2 = g.C(0x9a7d4e); double r = 13 * w; Steps(r + 4, 9); Bx(g, -r - 4, 0, -9, r + 4, 3, 9, dim); F(-r - 2, 3, -7, r + 2, 9, 7, (x, y, z) => { double t = (y - 3) * 0.5; return Abs(x) < r + 2 - t && Abs(z) < 7 - t ? st : 0; }); double cy = 26, R0 = 15; F(-R0 - 4, cy - R0 - 3, -2, R0 + 4, cy + 4, 2, (x, y, z) => { double q = Sqrt(x * x + Sq(y - cy)), t = Atan2(y - cy, x); if (y > cy - 2.4) return 0; double e = 2.2 * (1 - 0.35 * Abs(x) / R0) + (Abs(x) < 3 ? 1.0 : 0); return Abs(q - R0) < e && Abs(z) < 1.9 ? iron : 0; }); foreach (int s in new[] { -1, 1 }) F(s > 0 ? 7 : -20, cy - 10, -2.6, s > 0 ? 20 : -7, cy + 6, 2.6, (x, y, z) => { double ax = Abs(x), al = (ax - 14.6) * -0.30 + (y - cy + 3) * 0.95, o = (ax - 14.6) * 0.95 + (y - cy + 3) * 0.30; return al > -4 && al < 6.4 && Abs(o) < (6.4 - al) * 0.52 && Abs(z) < 2.4 - al * 0.15 ? iron2 : 0; });
            R(0, cy - R0, 0, 0, 48, 0, 2.2, 1.6, iron, true); R(-11, 42, 0, 11, 42, 0, 1.5, 1.5, g.C(0x7d5636), true); foreach (int s in new[] { -1, 1 }) { O(s * 11.4, 42, 0, 2.1, iron2); R(s * 4, 42, 0, s * 5.4, 42, 0, 1.9, 1.9, iron2, true); } F(-5, 46, -1.4, 5, 57, 1.4, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 51)); return q < 4.6 && q > 2.6 ? iron2 : 0; }); double px = 0, py = 51, pz = 0; for (int i = 1; i <= 60 && u > 0.36; i++) { double v = i / 60.0, t = v * 9.4 + 0.4, x = Sin(t) * (4.4 + v * 4.6), z = -Cos(t) * (3.6 + v * 3.6), y = 51 - v * 42.4; R(px, py, pz, x, y, z, 0.95, 0.95, i / 2 % 2 == 0 ? rope : rope2); px = x; py = y; pz = z; } if (a.Text("text").Length > 0) { Bx(g, -r, 3, -9.4, r, 9, -6, lit); Words(0, 7.6, -9.8, 2 * r - 2, sign); }
        }
        void Star()
        {
            double b = 5 * w; Steps(b + 6, b + 6); Bx(g, -b - 6, 0, -b - 6, b + 6, 3, b + 6, dim); Bx(g, -b - 3.4, 3, -b - 3.4, b + 3.4, 12, b + 3.4, st); Bx(g, -b - 4.4, 12, -b - 4.4, b + 4.4, 14, b + 4.4, lit); F(-b, 14, -b, b, 58, b, (x, y, z) => { double e = b * (1 - (y - 14) * 0.009), m = Max(Abs(x), Abs(z)); return m > e ? 0 : Abs(x) < e * 0.45 && Abs(z) > e - 0.9 || Abs(z) < e * 0.45 && Abs(x) > e - 0.9 ? y > 17 && y < 54 ? dim : st : st; }); Bx(g, -b, 58, -b, b, 60, b, lit); byte s0 = carved ? lit : gold, s1 = g.C(carved ? Tint(rgb, 0.92) : 0xb08a34); double cy = 70, R0 = 11 * Min(1.3, w); F(-R0, cy - R0, -3.4, R0, cy + R0, 3.4, (x, y, z) => { double dx = x, dy = y - cy, q = Sqrt(dx * dx + dy * dy), t = Atan2(dx, dy) / (2 * PI) * 5 + 5, f = Frac(t + 0.5) - 0.5, an = Abs(f) * 2 * PI / 5; double e = R0 * 0.382 * Sin(PI / 5) / 1.0; double ox = q * Sin(an), oy = q * Cos(an); double ix = R0 * 0.382 * Sin(PI / 5), iy = R0 * 0.382 * Cos(PI / 5); double lim = (R0 - oy) * ix / (R0 - iy); if (oy < iy) lim = oy * ix / iy; double inside = (R0 - oy) * ix - ox * (R0 - iy); if (inside < 0) return 0; double dist = inside / Sqrt(ix * ix + Sq(R0 - iy)); return Abs(z) < 0.7 + dist * 0.75 ? f > 0 ? s0 : s1 : 0; }); R(0, 59, 0, 0, cy - 3, 0, 1.2, 1.2, s1); Words(0, 9, -b - 4, 2 * b + 5, sign); for (int q = 0; q < 4; q++) { var p = g.At(0, 0, 0, q); if (q == 0 && a.Text("text").Length > 0) continue; p.Fill(-5 * u, 3 * u, (-b - 4.4) * u, 5 * u, 12 * u, (-b - 3.4) * u, (x, y, z) => { double dx = Abs(x / u), dy = y / u - 7.4, e = Sqrt(dx * dx + dy * dy); return e < 3.6 && e > 2.4 && dy < 2.4 ? s0 : 0; }); }
        }

        // ---- hands that hold something ----
        // place across the palm, height of the knuckle, lengths of the three joints, how far they lean out in degrees, thickness
        static readonly double[][] Fingers = {
            new[] { -5.3, 37.0, 8.2, 6.0, 4.8, 12, -12, -34, 1.95 }, new[] { -1.8, 38.0, 9.0, 6.6, 5.0, 9, -17, -42, 2.0 },
            new[] { 1.7, 37.4, 8.6, 6.2, 4.8, 6, -21, -46, 1.9 }, new[] { 4.9, 35.4, 6.8, 4.8, 4.2, 2, -22, -42, 1.65 } };

        /// <summary>Distance to a round bone { x0, y0, z0, x1, y1, z1, r0, r1 }.</summary>
        static double Bone(double[] b, double x, double y, double z)
        {
            double dx = b[3] - b[0], dy = b[4] - b[1], dz = b[5] - b[2];
            double t = Clamp(((x - b[0]) * dx + (y - b[1]) * dy + (z - b[2]) * dz) / Max(1e-9, dx * dx + dy * dy + dz * dz), 0, 1);
            return Sqrt(Sq(x - b[0] - dx * t) + Sq(y - b[1] - dy * t) + Sq(z - b[2] - dz * t)) - (b[6] + (b[7] - b[6]) * t);
        }
        /// <summary>Two bodies flow into each other.</summary>
        static double Melt(double p, double q, double k) { double h = Max(k - Abs(p - q), 0) / k; return Min(p, q) - h * h * k * 0.25; }

        /// <summary>Fills everything closer than 0 by a formula of the distance; whole cells far from the surface are done at once.</summary>
        void Body(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, double> far, byte c)
        {
            const int s = 6; double half = s * 0.9 / u;
            int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u), bx = I(x1 * u), by = I(y1 * u), bz = I(z1 * u);
            for (int x = ax; x < bx; x += s) for (int y = ay; y < by; y += s) for (int z = az; z < bz; z += s)
                    {
                        double d = far((x + s / 2.0) / u, (y + s / 2.0) / u, (z + s / 2.0) / u);
                        if (d > half) continue;
                        if (d < -half) { g.Box(x, y, z, x + s, y + s, z + s, c); continue; }
                        for (int i = x; i < x + s; i++) for (int j = y; j < y + s; j++) for (int k = z; k < z + s; k++)
                                    if (far((i + 0.5) / u, (j + 0.5) / u, (k + 0.5) / u) < 0) g.Set(i, j, k, c);
                    }
        }

        /// <summary>One hand in its own place: q is the way from the middle of the monument, y the height, e across the palm with the thumb at the lower end.</summary>
        static Func<double, double, double, double> Cupped()
        {
            var bones = new List<double[]>();
            foreach (var f in Fingers)
            {
                double q = 18.0, y = f[1], e = f[0], r = f[8];
                for (int j = 0; j < 3; j++)
                {
                    double t = f[5 + j] * PI / 180, q1 = q + Sin(t) * f[2 + j], y1 = y + Cos(t) * f[2 + j], e1 = e * (1 + 0.05 * (j == 0 ? 1 : 0)), r1 = r * (j == 2 ? 0.80 : 0.93);
                    bones.Add(new[] { q, y, e, q1, y1, e1, r, r1 }); q = q1; y = y1; e = e1; r = r1;
                }
            }
            double[] arm = { 8.4, 0, 0, 10.6, 22, 0, 5.4, 3.9 }, heel = { 12.6, 25, -2.6, 12.0, 33, -7.4, 3.5, 2.9 }, thumb1 = { 12.0, 33, -7.4, 9.8, 40.4, -10.4, 2.7, 2.2 }, thumb2 = { 9.8, 40.4, -10.4, 7.4, 45.4, -10.8, 2.2, 1.6 };
            double along = Sqrt(Sq(7.4) + Sq(15.4)), dq = 7.4 / along, dy = 15.4 / along;
            return (q, y, e) =>
            {
                double l = (q - 10.6) * dq + (y - 22) * dy, o = (q - 10.6) * dy - (y - 22) * dq, v = Clamp(l / along, 0, 1), half = 4.0 + 3.4 * v * (2 - v), thick = 2.9 - 0.8 * v;
                double bend = o + 0.020 * e * e, px = Max(Abs(bend) - thick + 1.8, 0), py = Max(Abs(e) - half + 1.8, 0), pl = Max(Abs(l - along / 2) - along / 2 + 0.6, 0);
                double palm = Sqrt(px * px + py * py + pl * pl) - 1.8, body = Melt(palm, Bone(arm, q, y, e), 5);
                body = Melt(body, Bone(heel, q, y, e), 3.4); body = Min(body, Melt(body, Min(Bone(thumb1, q, y, e), Bone(thumb2, q, y, e)), 1.8));
                double all = body;
                for (int i = 0; i < 4; i++) { double f = Min(Bone(bones[i * 3], q, y, e), Min(Bone(bones[i * 3 + 1], q, y, e), Bone(bones[i * 3 + 2], q, y, e))); all = Min(all, Melt(body, f, 2.0)); }
                return all;
            };
        }
        /// <summary>One raised hand with the fingers spread like a claw; the thumb looks to the viewer.</summary>
        static Func<double, double, double, double> Raised()
        {
            var bones = new List<double[]>(); double[] turn = { 34, 72, 108, 146, 262 }, high = { 0, 1.4, 1.0, -0.6, -4.4 };
            for (int i = 0; i < 5; i++)
            {
                double t = turn[i] * PI / 180, c = Cos(t), s = Sin(t), h = high[i], th = i == 4 ? 2.4 : i == 3 ? 1.75 : 2.0; double[] q = { i == 4 ? 4.4 : 5.2, 12.4, 15.0, 13.4 }, y = { 34 + h, 41.4 + h, 48.6 + h, 54.4 + h };
                for (int j = 0; j < 3; j++) bones.Add(new[] { c * q[j], y[j], s * q[j], c * q[j + 1], y[j + 1], s * q[j + 1], th * (1 - 0.08 * j), th * (0.93 - 0.08 * j - (j == 2 ? 0.08 : 0)) });
            }
            double[] arm = { 0, 0, 0, 0, 23, 0, 5.6, 3.9 };
            return (x, y, z) =>
            {
                double v = Clamp((y - 23) / 13, 0, 1), rx = 4.2 + 3.2 * v, rz = 3.2 + 1.6 * v, q = Sqrt(Sq(x / rx) + Sq((z - 0.6 * v) / rz)), palm = Max((q - 1) * Min(rx, rz) * 0.92, Abs(y - 29.4) - 7);
                double body = Melt(palm, Bone(arm, x, y, z), 4), all = body;
                for (int i = 0; i < 5; i++) { double f = Min(Bone(bones[i * 3], x, y, z), Min(Bone(bones[i * 3 + 1], x, y, z), Bone(bones[i * 3 + 2], x, y, z))); all = Min(all, Melt(body, f, 2.4)); }
                return all;
            };
        }

        void Hands()
        {
            int m = n == 1 ? 1 : n == 3 ? 3 : n == 4 ? 4 : 2; double top = 7, hx = m == 1 ? 11 : m == 2 ? 18.5 : 17, hz = m == 1 ? 11 : m == 2 ? 11 : 17, bulk = Sqrt(w);
            Steps(hx + 1.4, hz + 1.4); Bx(g, -hx - 1.4, 0, -hz - 1.4, hx + 1.4, 1.6, hz + 1.4, dim); Bx(g, -hx, 1.6, -hz, hx, top - 1.4, hz, st); Bx(g, -hx - 0.9, top - 1.4, -hz - 0.9, hx + 0.9, top, hz + 0.9, lit);
            Words(0, top - 1.8, -hz, 2 * hx - 3, sign);
            if (m == 1) { var one = Raised(); Body(-20, top - 1, -20, 20, 68, 20, (x, y, z) => one(x / bulk, y - top, z / bulk), st); }
            else
            {
                var hand = Cupped();
                for (int i = 0; i < m; i++)
                {
                    double t = i * 2 * PI / m, c = Cos(t), s = Sin(t), flip = m == 2 && i == 1 ? -1 : 1, x0 = c * 14, z0 = s * 14, e = 17;
                    Body(x0 - e, top - 1, z0 - e, x0 + e, 70, z0 + e, (x, y, z) => { double q = x * c + z * s; return q < 0.6 ? 9 : hand((q - 12) / bulk + 12, y - top, (-x * s + z * c) * flip / bulk); }, st);
                }
            }
            Held(m == 1 ? top + 50 : top + 54.4, 12.9);
        }

        /// <summary>The thing between the fingers: they touch it at the distance r from the middle.</summary>
        void Held(double cy, double r)
        {
            int what = a["hold"]; if (what == 0) what = 1 + (seed - 1) % 10; byte c1 = carved ? lit : sign, c2 = carved ? dim : sign2, green = g.C(0x6a9a48), green2 = g.C(0x587f3c), soil = g.C(0x6b4c33);
            switch (what)
            {
                case 1: // a gear, turned a little to the side
                    {
                        double b = 0.46, k = 0.20, cb = Cos(b), sb = Sin(b), ck = Cos(k), sk = Sin(k);
                        F(-r - 3, cy - r - 3, -r - 3, r + 3, cy + r + 3, r + 3, (x, y, z) =>
                        {
                            double xx = x * cb + z * sb, z1 = -x * sb + z * cb, yy = (y - cy) * ck - z1 * sk, zz = (y - cy) * sk + z1 * ck, q = Sqrt(xx * xx + yy * yy), f = Abs(Frac(Atan2(yy, xx) / (2 * PI) * 10) - 0.5);
                            if (Abs(zz) > 2.5 || q < 4.4 || q > r + 1.4 || q > r - 2.2 && f > 0.27 - (q - r) * 0.02) return 0;
                            return q < 6 ? c1 : q < r - 4 ? Abs(zz) > 1.5 ? 0 : c2 : c1;
                        });
                        break;
                    }
                case 2: // the globe
                    F(-r - 1, cy - r - 1, -r - 1, r + 1, cy + r + 1, r + 1, (x, y, z) =>
                    {
                        double q = Sqrt(x * x + Sq(y - cy) + z * z); if (q > r + 0.9) return 0;
                        double lat = Asin(Clamp((y - cy) / q, -1, 1)) * 180 / PI, lon = (Atan2(x, -z) * 180 / PI + 200 + seed * 40) % 360; int row = (int)((88 - lat) / 9), col = (int)(lon / 10) % 36;
                        bool land = row >= 0 && row < World.Length && World[row][col] == '#'; return land ? c1 : q > r ? 0 : c2;
                    });
                    break;
                case 3: // crystals
                    {
                        void Shard(double x0, double z0, double tx, double tz, double low, double len, double rr, double turn)
                        {
                            double l = Sqrt(1 + tx * tx + tz * tz), ux = tx / l, uy = 1 / l, uz = tz / l; double e = rr + 1;
                            F(Min(x0, x0 + ux * len) - e, cy + low - e, Min(z0, z0 + uz * len) - e, Max(x0, x0 + ux * len) + e, cy + low + uy * len + e, Max(z0, z0 + uz * len) + e, (x, y, z) =>
                            {
                                double px = x - x0, py = y - cy - low, pz = z - z0, t = px * ux + py * uy + pz * uz; if (t < 0 || t > len) return 0; double ox = px - ux * t, oz = pz - uz * t, q = Sqrt(ox * ox + oz * oz + Sq(py - uy * t)), an = Atan2(oz, ox) + turn;
                                double side = Floor(an / (PI / 3)), hex = q * Cos(an - (side + 0.5) * PI / 3), lim = rr * Min(1, Min((len - t) / (rr * 1.9), 0.55 + t / (rr * 1.6))); return hex < lim ? ((int)side & 1) == 0 ? c1 : c2 : 0;
                            });
                        }
                        Shard(0, 0, 0, 0, -13, 32, 5.2, 0.3); Shard(0, 0, 0.62, -0.10, -8, 21, 3.6, 0.8); Shard(0, 0, -0.66, 0.06, -9, 22, 3.8, 0.1); Shard(0, -1, 0.14, -0.62, -9, 17, 3.0, 0.5); Shard(0, 1, -0.18, 0.60, -8, 18, 3.2, 0.9); Shard(0, 0, 2.3, 0.2, -4, 17.5, 2.8, 0.2); Shard(0, 0, -2.3, -0.2, -4, 17.5, 2.8, 0.6);
                        break;
                    }
                case 4: // a heart
                    {
                        double s = r / 1.10; F(-r - 2, cy - r - 2, -r, r + 2, cy + r + 4, r, (x, y, z) => { double p = x / s, q = (y - cy) / s + 0.06, o = z / s * 1.12, v = p * p + 2.25 * o * o + q * q - 1; return v * v * v - (p * p + 0.1125 * o * o) * q * q * q < 0 ? p * 0.7 + o * 1.1 - q * 0.5 > 0.5 ? c2 : c1 : 0; });
                        break;
                    }
                case 5: // fire in a bowl
                    {
                        byte red = g.C(0xd8542a), orange = g.C(0xf08a2c), yellow = g.C(0xf8cf55); Lathe(g, 0, 0, Scale(Smooth(new[] { cy - 9, 2, cy - 7, 7, cy - 2, 11.4, cy + 1.6, r }, 5)), st); L(lit, null, cy + 1.6, r + 0.8, cy + 3.2, r + 0.8);
                        double[][] tongue = { new[] { 0, 0, 6.6, 25.0 }, new[] { 5.6, 1.2, 4.6, 16 }, new[] { -5.4, -1.6, 4.8, 18.5 }, new[] { 1.2, 5.8, 4.4, 14 }, new[] { -0.8, -6.0, 4.4, 14.5 } };
                        F(-r, cy + 3, -r, r, cy + 28, r, (x, y, z) =>
                        {
                            double best = 9, high = 0;
                            for (int i = 0; i < tongue.Length; i++)
                            {
                                double[] f = tongue[i]; double v = (y - cy - 3) / f[3]; if (v >= 1) continue; double sway = Sin(v * 4.4 + seed + i * 2) * 1.9 * v, rr = f[2] * Pow(1 - v, 0.80) * (0.86 + 0.62 * v), e = Sqrt(Sq(x - f[0] * (1 - 0.25 * v) - sway) + Sq(z - f[1] * (1 - 0.25 * v))) / rr; if (e < best) { best = e; high = v; }
                            }
                            return best > 1 ? 0 : best < 0.42 && high < 0.75 ? yellow : high > 0.62 || best > 0.86 && high > 0.3 ? red : orange;
                        });
                        break;
                    }
                case 6: // a young tree in a lump of soil
                    {
                        F(-r, cy - r * 0.8, -r, r, cy + 2.6, r, (x, y, z) => { double q = Sqrt(x * x + z * z + Sq((y - cy - 1) * (y < cy + 1 ? 1.25 : 5))); return q > r * (0.94 + 0.06 * Noise(x / 2 + 40, z / 2 + y / 3 + 40, seed)) ? 0 : y > cy - 0.4 + 1.6 * Noise(x / 2 + 9, z / 2 + 9, seed) ? green : Noise(x / 3 + 20, y / 2 + z / 3 + 20, seed) > 0.66 ? g.C(0x7d5b3e) : soil; });
                        byte bark = g.C(0x7a5636); R(0, cy + 1, 0, 0.8, cy + 12, 0, 1.5, 1.0, bark); R(0.5, cy + 7, 0, 5, cy + 12, -1.6, 0.9, 0.7, bark); R(0.5, cy + 8, 0, -4.4, cy + 13, 1.4, 0.9, 0.7, bark);
                        double[][] tuft = { new[] { 0.8, 17.4, 0, 6.2 }, new[] { 5.4, 13.4, -1.8, 4.4 }, new[] { -5, 14, 1.6, 4.6 }, new[] { 0.6, 13.6, 4.4, 3.8 }, new[] { 0.4, 14.2, -4.4, 4 } };
                        foreach (var v in tuft) F(v[0] - v[3], cy + v[1] - v[3], v[2] - v[3], v[0] + v[3], cy + v[1] + v[3], v[2] + v[3], (x, y, z) => { double q = Sqrt(Sq(x - v[0]) + Sq((y - cy - v[1]) * 1.12) + Sq(z - v[2])); return q < v[3] * (0.90 + 0.16 * Noise(x / 1.6 + 60, y / 1.6 + z / 1.7 + 60, seed)) ? y - cy - v[1] < -v[3] * 0.25 ? green2 : green : 0; });
                        break;
                    }
                case 7: // a star
                    {
                        double R0 = r + 1.4, ix = R0 * 0.44 * Sin(PI / 5), iy = R0 * 0.44 * Cos(PI / 5);
                        F(-R0, cy - R0, -5, R0, cy + R0, 5, (x, y, z) =>
                        {
                            double dy = y - cy, q = Sqrt(x * x + dy * dy), f = Frac(Atan2(x, dy) / (2 * PI) * 5 + 5.5) - 0.5, an = Abs(f) * 2 * PI / 5, ox = q * Sin(an), oy = q * Cos(an), inside = (R0 - oy) * ix - ox * (R0 - iy); if (inside < 0) return 0;
                            return Abs(z) < 0.9 + inside / Sqrt(ix * ix + Sq(R0 - iy)) * 0.80 ? f > 0 ? c1 : c2 : 0;
                        });
                        break;
                    }
                case 8: // a dragon's egg in scales
                    F(-r - 1, cy - 14, -r - 1, r + 1, cy + 20, r + 1, (x, y, z) =>
                    {
                        double v = (y - cy) / (y > cy ? 18.5 : 13), q = Sqrt(x * x + z * z), rr = r * Sqrt(Max(0, 1 - v * v)), t = Atan2(z, x); if (q > rr + 0.9) return 0;
                        double row = (y - cy) / 3.4 + 40; int line = (int)Floor(row); double fy = row - line, fx = Frac(t / (2 * PI) * 14 + (line & 1) * 0.5) - 0.5; bool scale = Abs(fx) < 0.50 * Sqrt(Max(0, fy + 0.08)); return q > rr ? scale && fy > 0.22 && fy < 0.62 ? c1 : 0 : scale ? c1 : c2;
                    });
                    break;
                case 9: // a ball of runes
                    {
                        byte body = carved ? st : g.C(0x34363d); F(-r, cy - r, -r, r, cy + r, r, (x, y, z) => { double q = Sqrt(x * x + Sq(y - cy) + z * z), yy = Abs(y - cy); return q > r ? 0 : yy > 7.4 && yy < 8.4 || yy > r - 1.6 ? c2 : body; });
                        int k = Max(1, U(1.05)), cols = Max(5, (int)(2 * PI * r * u / (5.0 * k)));
                        for (int i = 0; i < cols; i++)
                        {
                            double t = i * 2 * PI / cols; var rows = Signs[(i * 5 + seed) % Signs.Length].Split(',');
                            for (int p = 0; p < 5 * k; p++) for (int q = 0; q < 3 * k; q++)
                                {
                                    if (rows[p / k][q / k] != '#') continue; double yy = (2.5 * k - p - 0.5) / u * 1.0, tt = t - (q - 1.5 * k + 0.5) / u / r, rr = Sqrt(Max(0, r * r - yy * yy));
                                    for (double o = rr + 0.6; o > rr - 2; o -= 0.4 / u) { int ax = (int)Floor(Cos(tt) * o * u), ay = (int)Floor((cy + yy) * u), az = (int)Floor(Sin(tt) * o * u); if (g.Get(ax, ay, az) != 0) { g.Set(ax, ay, az, c1); break; } }
                                }
                        }
                        break;
                    }
                case 10: // an hourglass
                    {
                        byte glass = g.C(0xcfe3ea), sand = g.C(0xe2c26a), wood = carved ? st : c2; double hh = 15; foreach (int s in new[] { -1, 1 }) { double y = cy + s * hh; L(c1, null, Min(y, y + s * 2.6), r + 0.7, Max(y, y + s * 2.6), r + 0.7); L(wood, null, Min(y + s * 2.6, y + s * 4), r - 1.4, Max(y + s * 2.6, y + s * 4), r - 1.4); }
                        for (int i = 0; i < 4; i++) { double t = i * PI / 2, x = Cos(t) * (r - 1.2), z = Sin(t) * (r - 1.2); R(x, cy - hh, z, x, cy + hh, z, 1.5, 1.5, wood, true); foreach (double y in new[] { -hh * 0.62, 0, hh * 0.62 }) R(x, cy + y - 0.9, z, x, cy + y + 0.9, z, 2.1, 2.1, c1, true); }
                        double[] bulb = Scale(Smooth(new[] { cy - hh, 7.0, cy - 10.5, 9.0, cy - 5, 7.4, cy, 1.7, cy + 5, 7.4, cy + 10.5, 9.0, cy + hh, 7.0 }, 6)); Lathe(g, 0, 0, bulb, glass, 0, (y, t) => { double v = y / u - cy; return v < -7.5 || v > 1.4 && v < 7 || Abs(v) <= 1.4 ? sand : glass; });
                        break;
                    }
            }
        }
        double[] Scale(double[] v) { for (int i = 0; i < v.Length; i++) v[i] *= u; return v; }
        // rough outlines of the continents, one letter is 10 degrees wide and high
        static readonly string[] World = {
            "....................................",
            "......#####.####...........###......",
            ".####.#########....##.#############.",
            ".##############...##################",
            "..#########.#...#.#################.",
            "...#######.......##################.",
            "....#######.....#####.#############.",
            ".....####......#######.#########.#..",
            "......###.#....########.##.####.....",
            ".......##......#########...#.##.#...",
            ".........###....########.....#.##...",
            "..........#####...#####......##.###.",
            "..........#####...#####.........#...",
            "...........####...####.#......####..",
            "...........###.....###.......######.",
            "...........##......##........##.##..",
            "...........##...................#..#",
            "...........#........................",
            "....................................",
            ".....######..#######################"
        };

        // ---- idols: faces, arms and signs carved in thick posts ----
        void Idols()
        {
            int m = Clamp(n, 1, 9), side = m / 2; double r = 8 * Clamp(w, 0.7, 1.5), step = r * 2.35, half = side * step + r + 5; int stp = a["steps"]; string text = a.Text("text"); double board = text.Length == 0 ? 0 : Clamp(Letters(text)[0].Length / u / 2 + 1.6, 13, Max(13, half - 1));
            if (stp > 0) // a low mound with a ring of boulders
            {
                byte grass = g.C(0x7a9a52), earth = g.C(0x755a40); double deep = m == 1 ? half : r + 7 + side * 5.0, front = m > 2 ? 10 : 0;
                F(-half - 4, -1 - stp * 1.2, -deep - front - 6, half + 4, 0, deep + 4, (x, y, z) => { double e = Sq(x / (half + 2 - y * 0.6)) + Sq((z + front / 2) / (deep + front / 2 + 1 - y * 0.6)); return e > 1 ? 0 : y > -1.2 ? grass : earth; });
                int ring = m == 1 ? 9 : 10 + side * 4; for (int i = 0; i < ring; i++) { double t = i * 2 * PI / ring + 0.17, x = Cos(t) * (half + 0.4), z = Sin(t) * (deep + front / 2 - 0.4) - front / 2, q = 1.9 + 1.3 * Hash(i, 3, seed); if (board > 0 && z < 0 && Abs(x) < board + 3) continue; Ball(g, x * u, 0.6 * u, z * u, q * 1.2 * u, q * u, q * 1.1 * u, g.C(i % 3 == 0 ? 0x8f8d88 : i % 3 == 1 ? 0x7e7c78 : 0x9b9890)); }
            }
            for (int i = m - 1; i >= 0; i--)
            {
                int s = i % 2 == 1 ? -1 : 1, j = (i + 1) / 2; double tall = i == 0 ? 76 : 68 - j * 6 - 3 * Hash(i, 5, seed); Idol(s * j * step + (m % 2 == 0 ? step / 2 : 0), -j * 5.0, r, tall, i == 0 ? (seed - 1) % 6 : (seed + i * (seed % 2 == 0 ? 1 : 5)) % 6, i);
            }
            if (m > 2) // a fire in front of them
            {
                double z = -r - 9; for (int i = 0; i < 9; i++) { double t = i * 2 * PI / 9; Ball(g, Cos(t) * 5 * u, 0.6 * u, (z + Sin(t) * 5) * u, 1.6 * u, 1.5 * u, 1.6 * u, g.C(i % 2 == 0 ? 0x8f8d88 : 0x7e7c78)); }
                byte red = g.C(0xd8542a), orange = g.C(0xf08a2c), yellow = g.C(0xf8cf55), log = g.C(0x5a4030); L2(0, z, log, 0, 4, 0.8, 4); for (int i = 0; i < 4; i++) { double t = i * PI / 2 + 0.5; R(Cos(t) * 4, 0.8, z + Sin(t) * 4, -Cos(t) * 0.4, 4.4, z - Sin(t) * 0.4, 0.9, 0.8, log); }
                F(-3.6, 0.8, z - 3.6, 3.6, 11, z + 3.6, (x, y, zz) => { double v = Clamp((y - 0.8) / 10, 0, 1), q = Sqrt(Sq(x - Sin(v * 6) * 0.7 * v) + Sq(zz - z)), rr = 3.4 * Pow(1 - v, 0.75) * (0.75 + 0.6 * v); return v >= 1 || q > rr ? 0 : q < rr * 0.45 && v < 0.6 ? yellow : v > 0.6 ? red : orange; });
            }
            if (a.Text("text").Length > 0) { double z = m > 2 ? -r - 17 - Max(0, side - 1) * 4 : -r - 6; double b = board; var rows = Layout(text, (2 * b - 2) * u, U(1.4), out int size); double up = 0.6; foreach (var l in rows) up += (l.Length + 2) * size / u; up = Max(8, up); Bx(g, -b, stp > 0 ? -0.6 : 0, z, b, up, z + 3, dim); Bx(g, -b - 1, up, z - 0.6, b + 1, up + 1.6, z + 3.6, lit); Words(0, up - 0.8, z, 2 * b - 2, sign); }
        }
        void L2(double cx, double cz, byte c, params double[] v) { Scale(v); Lathe(g, cx * u, cz * u, v, c); }

        /// <summary>A post at (cx, cz) with the height T: everything is drawn on its unrolled side, s goes round it (0 in front) and Y up, and pushed out or in.</summary>
        void Idol(double cx, double cz, double r, double T, int type, int id)
        {
            bool paint = !carved; double q8 = r / 8; bool woman = type == 5;
            byte hair = g.C(Tint(rgb, 0.60)), hair2 = g.C(Tint(rgb, 0.46)), white = g.C(paint ? 0xe9e2cf : Tint(rgb, 1.25)), eye = g.C(0x2a2624), mouth = g.C(paint ? 0x8f3328 : Tint(rgb, 0.42)), c1 = paint ? sign : lit, c2 = paint ? sign2 : dim; byte must = type == 0 && paint ? sign : hair;
            double chin = T - 25;
            // the way out from the surface of the post at a place of its side
            double Relief(double s, double Y, out byte c)
            {
                double f = Y - chin, ax = Abs(s), h = 0; c = Noise(s * 1.1 + 40 + id * 9, Y * 0.12 + 40, seed) > 0.70 ? lit : Noise(s * 1.3 + 80 + id * 9, Y * 0.10 + 80, seed) < 0.24 ? dim : st;
                if (f > 0 && f < 17)
                {
                    bool face = Sq(s / 6.6) + Sq((f - 7.6) / 10.5) < 1;
                    if (!face) { bool gap = Frac(s / 2.4 + 0.1 * Sin(f * 0.6)) < 0.28; if (type != 2) { h = gap ? 0.1 : 0.7; c = woman ? paint ? white : lit : gap ? hair2 : hair; } }
                    else
                    {
                        h = -1.0; c = lit;
                        if (Sq((ax - 3.5) / 2.0) + Sq((f - 6.2) / 1.7) < 1) h = -0.3;
                        if (Sq((ax - 3.1) / 1.75) + Sq((f - 9.5) / 1.0) < 1) { c = white; h = -1.2; if (Abs(ax - 2.9) < 0.75) { c = eye; h = -1.2; } }
                        double brow = 11.7 + (woman ? 0.4 - 0.10 * Sq(ax - 2.4) : 0.16 * ax); if (ax > 0.6 && ax < 5.8 && Abs(f - brow) < (woman ? 0.55 : 0.95)) { h = woman ? -0.5 : 0.7; c = hair; }
                        if (ax < 1.0 + (11.8 - f) * 0.10 && f > 5.0 && f < 12.2) { h = 0.1 + (12 - f) * 0.20; c = st; }
                        if (ax < (woman ? 1.6 : 2.0) && Abs(f - 2.7) < 0.75) { h = -1.5; c = mouth; }
                    }
                }
                if (!woman)
                {
                    double end = type == 1 ? -14 : type == 2 ? -4 : type == 3 ? -7 : -11, wide = type == 2 ? 4.6 : 6.2, line = f > -1 ? wide : wide * Sqrt(Max(0, 1 - Sq((f + 1) / (end + 1))));
                    bool beard = f < 2.4 && f > end && ax < line || f >= 2.0 && f < 8 && ax < 7 && ax > 5.0 - (f - 2) * 0.05;
                    if (beard && !(ax < 1.8 && f > 1.8)) { bool gap = Frac((s + 0.8 * Sin(f * 0.5) * Sign(s)) / 2.3 + 0.5) < 0.26; h = gap ? 0.3 : 1.2; c = gap ? hair2 : hair; }
                    double mid = 4.5 - 0.05 * s * s - (type == 2 ? 0.07 * s * s : 0); if (ax < 5.8 && ax > 0.3 && Abs(f - mid) < 1.35 * (1 - ax / 8.5)) { h = 1.6; c = must; }
                }
                else if (f < 4 && f > -15) { double b = Abs(ax - 6.6); if (b < 1.5) { bool gap = Frac((f + (s > 0 ? 1 : 0)) / 3.0) < 0.3; h = gap ? 0.3 : 1.2; c = gap ? hair2 : f < -12.6 ? c1 : hair; } if (f < -0.6 && f > -3.4 && ax < 5) { h = 0.5; c = Frac(s / 1.8) < 0.6 ? c1 : c2; } }
                // arms folded on the belly
                double Part(double s0, double y0, double s1, double y1, double t0) { double dx = s1 - s0, dy = y1 - y0, v = Clamp(((s - s0) * dx + (f - y0) * dy) / (dx * dx + dy * dy), 0, 1); return Sqrt(Sq(s - s0 - dx * v) + Sq(f - y0 - dy * v)) / t0; }
                double arm = Min(Min(Part(10.6, -3, 11, -16, 1.7), Part(11, -16, -1.4, -14.8, 1.55)), Min(Part(-10.6, -3, -11, -19.6, 1.7), Part(-11, -19.6, 1.6, -18.6, 1.55))), palm = Min(Part(-1.4, -14.8, -3.0, -14.4, 1.9), Part(1.6, -18.6, 3.2, -18.2, 1.9));
                if (Min(arm, palm) < 1) { double k = Min(arm, palm), o = 0.5 + 1.1 * Sqrt(1 - k * k); if (o > h) { h = o; c = palm < 1 ? lit : st; } }
                else if (Min(arm, palm) < 1.35 && h < 0.3) { h = -0.5; c = joint; }
                // belt, a round sign, a field of diamonds, waves at the foot
                double g0 = f + 23.4; if (Abs(g0) < 1.5) { h = 0.7; c = Abs(Frac(s / 4.0) - 0.5) * 4.0 + Abs(g0) * 1.2 < 1.5 ? c1 : c2; if (carved) c = Abs(Frac(s / 4.0) - 0.5) * 4.0 + Abs(g0) * 1.2 < 1.5 ? joint : lit; }
                byte cut = carved ? joint : c1; double deep = carved ? -0.9 : -0.05, low = f + 31.6;
                bool room = chin > 46; if (room) { double q = Sqrt(s * s + low * low), t = Atan2(s, low), n3 = type % 3 == 0 ? 6 : type % 3 == 1 ? 8 : 4; if (q < 5.2 && q > 4.2 || q < 3.7 && Abs(Frac(t / (2 * PI) * n3 + 0.5) - 0.5) * 2 * PI / n3 * q < (type % 3 == 2 ? 0.55 : 0.75) || q < 1.2) { h = deep; c = cut; } }
                if (room && ax > 7.4 && ax < 22 && Abs(low) < 5) { double p = Abs(Frac(s / 5.0) - 0.5) * 5.0, o = Abs(Frac(low / 5.0 + 0.5) - 0.5) * 5.0, d = p + o; if (Abs(d - 2.1) < 0.45 || d < 0.75) { h = deep; c = cut; } }
                if (Y > 3 && Y < 8.6 && chin > 34) { double wave = Abs(Frac(s / 4.19) - 0.5) * 5.2, yy = Y - 4.4; if (Abs(yy - wave) < 0.75) { h = deep; c = cut; } }
                return h * q8;
            }
            double neck = T - 26.4;
            F(cx - r * 1.5, 0, cz - r * 1.5, cx + r * 1.5, T - 8, cz + r * 1.5, (x, y, z) =>
            {
                double px = x - cx, pz = z - cz, rad = Sqrt(px * px + pz * pz); if (rad < r - 2.6 * q8) return st; double s = Atan2(px, -pz) * 8, R0 = r * (y > neck ? 0.94 : 1.0 - 0.02 * Sin(y * 0.2)), h = Relief(s, y, out byte c); return rad < R0 + h ? c : 0;
            });
            // what is worn on the head
            double hb = T - 9.6; void Turned(byte c, Func<double, double, byte> how, params double[] v) { for (int i = 0; i < v.Length; i += 2) { v[i] = (hb + v[i]) * u; v[i + 1] *= q8 * u; } Lathe(g, cx * u, cz * u, Smooth(v, 5), c, 0, how); }
            byte fur = g.C(Tint(rgb, 0.66)), fur2 = g.C(Tint(rgb, 0.52));
            switch (type)
            {
                case 0: Turned(c2, (y, t) => Frac(t / (2 * PI) * 8) < 0.12 ? c1 : c2, 3, 8.0, 7, 7.4, 10.4, 4.6, 12, 1.0); Turned(fur, (y, t) => Hash((int)(t * 9 + 40), (int)(y / u), id) < 0.4 ? fur2 : fur, 0, 8.4, 1.2, 9.6, 3.2, 9.6, 4.4, 8.4); O(cx, hb + 12.4, cz, 1.3 * q8, c1); break;
                case 1: Turned(hair, (y, t) => Frac(t / (2 * PI) * 22) < 0.30 ? hair2 : hair, 0, 8.3, 3, 8.4, 6.4, 7.0, 9.0, 3.6, 10.2, 0.8); break;
                case 2: Turned(st, (y, t) => { double v = y / u - hb; return v > 0.4 && v < 4.4 ? Abs(v - 2.4 - (Abs(Frac(t / (2 * PI) * 9) - 0.5) - 0.25) * 6) < 0.8 ? c1 : c2 : lit; }, 0, 8.6, 4.8, 8.8, 5.6, 8.0, 9.6, 7.8); break;
                case 3: Turned(c1, (y, t) => y / u < hb + 2.2 || Frac(t / (2 * PI) * 6) < 0.10 ? c2 : c1, 0, 8.8, 2.2, 8.8, 5, 7.6, 9, 4.6, 12.6, 1.6, 15, 0.8); F(cx - 0.9 * q8, chin + 6.4, cz - r - 1.2, cx + 0.9 * q8, hb + 1, cz - r + 1.6, (x, y, z) => c2); break;
                case 4:
                    Turned(hair, (y, t) => Frac(t / (2 * PI) * 22) < 0.30 ? hair2 : hair, 0, 8.4, 3, 8.4, 6, 6.8, 8.2, 3.4, 9, 0.8); foreach (int s in new[] { -1, 1 }) { double px = cx + s * 6 * q8, py = hb + 3; for (int i = 1; i <= 9; i++) { double t = i / 9.0, x = cx + s * (6 + 6.4 * Sin(t * PI * 0.62)) * q8, y = hb + 3 + 10.4 * t * t + 2 * t; R(px, py, cz, x, y, cz, (2.3 - 1.5 * (t - 0.11)) * q8, (2.3 - 1.5 * t) * q8, i % 3 == 0 ? g.C(0xb9a57c) : g.C(0xddcfa8)); px = x; py = y; } } break;
                default:
                    Turned(paint ? white : lit, null, 0, 8.4, 3, 8.2, 6.4, 6.0, 8, 0.8); F(cx - 12 * q8, hb, cz - r * 0.98, cx + 12 * q8, hb + 12, cz - r * 0.98 + 2.6 * q8, (x, y, z) => { double p = (x - cx) / q8, v = (y - hb) / q8, e = Sqrt(Sq(p / 10.4) + Sq((v + 1) / 11.4)); if (e > 1) return 0; return e > 0.88 ? c1 : z > cz - r * 0.98 + 1.0 / u ? c2 : Sqrt(Sq(p) + Sq(v - 4.6)) is double d && d < 2.6 ? d < 1.1 ? c2 : c1 : Frac(Atan2(p, v + 1) / PI * 9 + 0.5) < 0.30 && e > 0.55 ? c1 : c2; }); break;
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
    // ---- signs ----
    static readonly string[] Signs = { "#.#,##.,#.#,##.,#..", ".#.,#.#,#.#,#.#,#.#", "#..,##.,#.#,##.,#..", "##.,#.#,##.,#.#,#.#", "..#,.#.,#..,.#.,..#", "#.#,#.#,.#.,#.#,#.#", "##.,#.#,##.,#..,#..", "#.#,###,#.#,###,#.#", ".#.,.##,##.,.#.,.#.", ".#.,###,#.#,.#.,.#.", "#..,##.,.##,..#,..#", "#.#,###,###,#.#,#.#", ".#.,#.#,.#.,#.#,#.#", "###,#..,##.,#..,###" };
    /// <summary>A rune 3 by 5 dots with its lower right corner (seen from the front) at x, y; it is drawn on what is already there.</summary>
    static void Rune(Pen g, int x, int y, int z, int which, int size, byte c, int deep = 1)
    {
        var rows = Signs[((which % Signs.Length) + Signs.Length) % Signs.Length].Split(',');
        for (int r = 0; r < 5; r++) for (int q = 0; q < 3; q++) if (rows[r][q] == '#') g.Box(x + (2 - q) * size, y + (4 - r) * size, z, x + (3 - q) * size, y + (5 - r) * size, z + deep, c);
    }
    // Letters 5 x 7: the letter and its seven rows, five dots each as one digit 0..V.
    const string Font = "AEHHVHHH BUHHUHHU CEHGGGHE DUHHHHHU EVGGUGGV FVGGUGGG GEHGNHHF HHHHVHHH IE44444E J72222IC KHIKOKIH LGGGGGGV MHRLLHHH NHHPLJHH OEHHHHHE PUHHUGGG QEHHHLID RUHHUKIH SFGGE11U TV444444 UHHHHHHE VHHHHHA4 WHHHLLLA XHHA4AHH YHHHA444 ZV1248GV "
        + "0EHJLPHE 14C4444E 2EH1248V 3V2421HE 426AIV22 5VGU11HE 668GUHHE 7V124888 8EHHEHHE 9EHHF12C .00000CC ,0000C48 !4444404 ?EH12404 -000V000 '4480000 :0CC0CC0 &CIK8LID +044V440 /01248G0 (2488842 )8422248 "
        + "АEHHVHHH БVGGUHHU ВUHHUHHU ГVGGGGGG Д6AAAAVH ЕVGGUGGV ЁAVGUGGV ЖLLE4ELL ЗEH161HE ИHHJLPHH ЙA4HJLPH КHIKOKIH Л799999H МHRLLHHH НHHHVHHH ОEHHHHHE ПVHHHHHH РUHHUGGG СEHGGGHE ТV444444 УHHHF11E Ф4ELLLE4 ХHHA4AHH ЦIIIIIV1 ЧHHHF111 ШLLLLLLV ЩLLLLLV1 ЪO88E99E ЫHHHPLLP ЬGGGUHHU ЭEH171HE ЮILLTLLI ЯFHHF59H %OP248J3 ";
    /// <summary>One line of text as rows of '#', letters it does not know are left out.</summary>
    static string[] Letters(string text)
    {
        var rows = new string[7];
        foreach (char ch in (text ?? "").ToUpperInvariant())
        {
            int at = ch == ' ' ? -1 : 0;
            for (; at >= 0 && at < Font.Length && Font[at] != ch; at += 9) { }
            if (at >= Font.Length) continue;
            for (int r = 0; r < 7; r++)
            {
                int bits = at < 0 ? 0 : "0123456789ABCDEFGHIJKLMNOPQRSTUV".IndexOf(Font[at + 1 + r]);
                if (rows[r]?.Length > 0) rows[r] += ".";
                for (int b = at < 0 ? 2 : 4; b >= 0; b--) rows[r] += (bits >> b & 1) != 0 ? '#' : '.';
            }
        }
        for (int r = 0; r < 7; r++) rows[r] = rows[r] ?? "";
        return rows;
    }
    // Small letters 5 high: the letter, its width and its five rows, the dots of a row as one digit 0..V.
    const string TinyFont = "A325755 B365656 C334443 D365556 E374647 F374644 G334553 H355755 I111111 J311152 K355655 L344447 M5HRLHH N49DB99 O325552 P365644 Q469967 R365655 S334216 T372222 U355557 V355552 W5HHLLA X355255 Y355222 Z371247 "
        + "0375557 1326227 2361247 3361216 4355711 5374616 6334652 7371222 8325252 9325316 .100001 ,200012 !111101 ?361202 -300700 '111000 :101010 +302720 &44A4A5 (212221 )221112 "
        + "А325755 Б374656 В365656 Г374444 Д566AVH Е374647 Ё374647 Ж5LELLL З361216 И499BD9 Й499BD9 К355655 Л437999 М5HRLHH Н355755 О325552 П375555 Р365644 С334443 Т372222 У355316 Ф5ELLE4 Х355255 Ц4999F1 Ч355711 Ш5LLLLV Щ5LLLLV Ъ466232 Ы5HHTLT Ь344656 Э361316 Ю5INLNI"
        + " Я335355 %351245 ";
    /// <summary>One line of small text as five rows of '#'.</summary>
    static string[] TinyLetters(string text)
    {
        var rows = new string[5];
        foreach (char ch in (text ?? "").ToUpperInvariant())
        {
            string bits = ch == ' ' ? "200000" : null;
            foreach (string s in TinyFont.Split(' ')) if (bits == null && s.Length > 6 && s[0] == ch) bits = s.Substring(1);
            if (bits == null) continue;
            int w = bits[0] - '0';
            for (int r = 0; r < 5; r++)
            {
                int v = "0123456789ABCDEFGHIJKLMNOPQRSTUV".IndexOf(bits[1 + r]);
                if (rows[r]?.Length > 0) rows[r] += ".";
                for (int b = w - 1; b >= 0; b--) rows[r] += (v >> b & 1) != 0 ? '#' : '.';
            }
        }
        for (int r = 0; r < 5; r++) rows[r] = rows[r] ?? "";
        return rows;
    }
    /// <summary>Lines of text (a slash begins a new one) in the largest letters that fit the width, cut off when even the small ones do not.</summary>
    static List<string[]> Layout(string text, double width, int most, out int size)
    {
        var parts = (text ?? "").Split('/', '\n'); size = 1;
        foreach (bool small in new[] { false, true })
        {
            var all = new List<string[]>(); int wide = 1;
            var lines = new List<string>();
            foreach (var s in parts)
            {
                string now = "";
                if (small) foreach (var word in s.Trim().Split(' ')) { string next = now.Length == 0 ? word : now + " " + word; if (now.Length > 0 && TinyLetters(next)[0].Length > width) { lines.Add(now); next = word; } now = next; }
                lines.Add(small ? now : s.Trim());
            }
            foreach (var s in lines)
            {
                var line = s; var rows = small ? TinyLetters(line) : Letters(line);
                while (small && rows[0].Length > width && line.Length > 1) { line = line.Substring(0, line.Length - 1); rows = TinyLetters(line); }
                wide = Max(wide, rows[0].Length); all.Add(rows);
            }
            if (wide > width && !small) continue;
            size = Clamp((int)(width / wide), 1, most); return all;
        }
        return new List<string[]>();
    }
    /// <summary>Edges crumble: k 0..1 how much, u the size of a unit in voxels, keep(colour) stays whole.</summary>
    static void Erode(Pen g, double u, double k, int seed, Func<byte, bool> keep, int from = int.MinValue)
    {
        if (k <= 0 || !g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return;
        int rounds = Max(1, (int)Round(k * 2.6 * u)); double limit = 0.87 - k * 0.48; y0 = Max(y0, from);
        for (int q = 0; q < rounds; q++)
        {
            var gone = new List<(int, int)>[x1 - x0 + 1];
            System.Threading.Tasks.Parallel.For(x0, x1 + 1, x =>
            {
                var list = new List<(int, int)>();
                for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++)
                {
                    byte c = g.Get(x, y, z); if (c == 0) continue;
                    int open = g.Get(x - 1, y, z) == 0 || g.Get(x + 1, y, z) == 0 ? 1 : 0; if (g.Get(x, y + 1, z) == 0) open++; if (open == 0) continue; if (g.Get(x, y, z - 1) == 0 || g.Get(x, y, z + 1) == 0) open++;
                    if (open > 1 && !keep(c) && Noise(x / (4.6 * u) + 60, y / (4.2 * u) + z / (5.4 * u) + 60, seed + 3) > limit) list.Add((y, z));
                }
                gone[x - x0] = list;
            });
            for (int x = x0; x <= x1; x++) foreach (var v in gone[x - x0]) g.Set(x, v.Item1, v.Item2, 0);
        }
    }
    /// <summary>Moss on top faces and low on the sides.</summary>
    static void Overgrow(Pen g, double u, int seed, byte a, byte b, Func<byte, bool> keep, int from = int.MinValue)
    {
        if (!g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; y0 = Max(y0, from);
        System.Threading.Tasks.Parallel.For(x0, x1 + 1, x =>
        {
            for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++)
            {
                byte c = g.Get(x, y, z); if (c == 0) continue; bool top = g.Get(x, y + 1, z) == 0;
                if (!top && g.Get(x - 1, y, z) != 0 && g.Get(x + 1, y, z) != 0 && g.Get(x, y, z - 1) != 0 && g.Get(x, y, z + 1) != 0 || keep(c)) continue;
                double m = Noise(x / (4.4 * u) + 80, y / (4.4 * u) + z / (4.8 * u) + 80, seed + 11);
                if (m > (top ? 0.52 : 0.59 + 0.28 * (y - y0) / Max(1.0, y1 - y0))) g.Set(x, y, z, top && m > 0.7 ? b : a);
            }
        });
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
    /// <summary>What stands on the ground (y = 0) stands flat: when only a few ends stick out a little under it, they are cut off.</summary>
    static void Level(GeneratedShape s, int deep = 3)
    {
        var wide = new int[deep + 3]; int low = 0; var ends = new List<(int x, int y, int z)>();
        s.Visit((x, y, z, c) => { if (y < low) low = y; if (y >= -deep && y < 3) wide[y + deep]++; if (y < 0 && y >= -deep) ends.Add((x, y, z)); });
        int under = 0, on = 0; for (int i = 0; i < wide.Length; i++) if (i < deep) under = Math.Max(under, wide[i]); else on = Math.Max(on, wide[i]);
        if (low < 0 && low >= -deep && under * 2 < on) foreach (var (x, y, z) in ends) s.Set(x, y, z, 0);
    }
    // ---- nothing hangs in the air by a hair ----
    /// <summary>Pieces which touch nothing (not even by an edge) and do not stand on the ground are drawn on down to the ground or up to their neighbour when it is at most far voxels away; what is further away hangs there on purpose, only crumbs of no more voxels than that are taken away.</summary>
    static void Join(GeneratedShape s, int far, int crumbs = 0)
    {
        int[] dx = { 1, -1, 0, 0, 0, 0 }, dy = { 0, 0, 1, -1, 0, 0 }, dz = { 0, 0, 0, 0, 1, -1 };
        for (int pass = 0; pass < 3; pass++)
        {
            int x0 = int.MaxValue, y0 = x0, z0 = x0, x1 = int.MinValue, y1 = x1, z1 = x1; long n = 0; s.Visit((x, y, z, c) => { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; if (z < z0) z0 = z; if (z > z1) z1 = z; n++; });
            if (n < 2 || n > 4000000) return; x0--; y0--; z0--; long W = x1 - x0 + 2, H = y1 - y0 + 2, D = z1 - z0 + 2; if (W * H * D > 50000000) return; int w = (int)W, wh = (int)(W * H);
            // the pieces, touching by an edge or a corner is enough
            var id = new ushort[W * H * D]; s.Visit((x, y, z, c) => id[x - x0 + (y - y0) * w + (z - z0) * wh] = ushort.MaxValue); var near = new List<int>(); for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) for (int c = -1; c <= 1; c++) if (a != 0 || b != 0 || c != 0) near.Add(a + b * w + c * wh);
            var all = new int[n]; int m = 0; var from = new List<int> { 0 }; var low = new List<int> { 0 }; var step = near.ToArray(); for (int i = 0; i < id.Length; i++) { if (id[i] != ushort.MaxValue) continue; if (from.Count > 60000) return; ushort k = (ushort)from.Count; int st = m, lo = int.MaxValue; id[i] = k; all[m++] = i; for (int j = st; j < m; j++) { int q = all[j]; lo = Min(lo, q / w % (int)H); foreach (int t in step) if (id[q + t] == ushort.MaxValue) { id[q + t] = k; all[m++] = q + t; } } from.Add(st); low.Add(lo + y0); }
            if (from.Count <= 2) return; int ground = y0 + 1 < -3 ? y0 + 1 : Max(y0 + 1, 0); bool changed = false; from.Add(m);
            for (int k = 1; k < from.Count - 1; k++)
            {
                if (low[k] <= ground) continue; int best = far + 1; int X(int q) => q % w; int Y(int q) => q / w % (int)H; int Z(int q) => q / wh; ushort At(int x, int y, int z) => x < 0 || y < 0 || z < 0 || x >= w || y >= H || z >= D ? (ushort)0 : id[x + y * w + z * wh];
                // a hair above the ground: down
                int drop = low[k] - ground; if (drop <= Min(far, 2)) { for (int j = from[k]; j < from[k + 1]; j++) if (Y(all[j]) + y0 == low[k]) for (int t = 1; t <= drop; t++) s.Set(X(all[j]) + x0, low[k] - t, Z(all[j]) + z0, s.Get(X(all[j]) + x0, low[k], Z(all[j]) + z0)); changed = true; continue; }
                // straight on, wherever the neighbour is nearest
                for (int go = 0; go < 2; go++) { for (int j = from[k]; j < from[k + 1]; j++) { int q = all[j], x = X(q), y = Y(q), z = Z(q); for (int d = 0; d < 6; d++) for (int r = 1; r <= best + go; r++) { ushort o = At(x + dx[d] * r, y + dy[d] * r, z + dz[d] * r); if (o == 0) continue; if (o != k && r > 1) { if (go == 0) best = r - 1; else if (r - 1 == best) { byte c = s.Get(x + x0, y + y0, z + z0); for (int t = 1; t < r; t++) s.Set(x + dx[d] * t + x0, y + dy[d] * t + y0, z + dz[d] * t + z0, c); changed = true; } } break; } } if (best > far) break; }
                if (best <= far) continue;
                // or aslant from the nearest place
                int R = far + 1; if ((long)(from[k + 1] - from[k]) * (2 * R + 1) * (2 * R + 1) * (2 * R + 1) > 40000000) continue; int bd = R + 1, bq = 0, ba = 0, bb = 0, bc = 0; for (int j = from[k]; j < from[k + 1]; j++) { int q = all[j], x = X(q), y = Y(q), z = Z(q); for (int a = -R; a <= R; a++) for (int b = -R; b <= R; b++) for (int c = -R; c <= R; c++) { int e = Max(Abs(a), Max(Abs(b), Abs(c))); if (e >= bd) continue; ushort o = At(x + a, y + b, z + c); if (o != 0 && o != k) { bd = e; bq = q; ba = a; bb = b; bc = c; } } }
                if (bd <= R) { byte c = s.Get(X(bq) + x0, Y(bq) + y0, Z(bq) + z0); for (int t = 1; t < bd; t++) s.Set(X(bq) + x0 + (int)Round(ba * t / (double)bd), Y(bq) + y0 + (int)Round(bb * t / (double)bd), Z(bq) + z0 + (int)Round(bc * t / (double)bd), c); changed = true; }
                else if (from[k + 1] - from[k] <= crumbs) for (int j = from[k]; j < from[k + 1]; j++) s.Set(X(all[j]) + x0, Y(all[j]) + y0, Z(all[j]) + z0, 0);
            }
            if (!changed) return;
        }
    }
}
