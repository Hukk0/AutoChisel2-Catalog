using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class MusicGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 40, 28, 48, 28, 14, 22, 18, 18, 15, 14, 12, 28, 20, 26, 16, 28 };
    public string Name => "Music";
    public string DisplayName => Lang.L("Musical instruments", "Музыкальные инструменты");
    public string Description => Lang.L(
        "Grand and upright piano, pipe organ, harp, violin, cello, guitars, lute, balalaika, accordion, drums, gong, gramophone and jukebox. Wood, metal and accent colours, lid, stool, sheet music, stand and an inscription. The size is the largest side in voxels, 16 per block.",
        "Рояль, пианино, орган, арфа, скрипка, виолончель, гитары, лютня, балалайка, гармонь, барабаны, гонг, граммофон и музыкальный автомат. Дерево, металл и цвет отделки, крышка, стул, ноты, подставка и надпись. Размер — наибольшая сторона в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Grand|Grand piano|Рояль", "Upright|Upright piano|Пианино", "Organ|Pipe organ|Орган", "Harp|Harp|Арфа", "Violin|Violin|Скрипка", "Cello|Cello|Виолончель", "Guitar|Guitar|Гитара", "Electric|Electric guitar|Электрогитара", "Lute|Lute|Лютня", "Balalaika|Balalaika|Балалайка", "Accordion|Accordion|Гармонь", "Drums|Drum kit|Барабанная установка", "Taiko|Taiko drum|Барабан тайко", "Gong|Gong|Гонг", "Gramophone|Gramophone|Граммофон", "Jukebox|Jukebox|Музыкальный автомат" };
    static readonly string[] Woods = { "Auto|Auto|Авто", "Walnut|Walnut|Орех", "Oak|Oak|Дуб", "Maple|Maple|Клён", "Mahogany|Mahogany|Красное дерево", "Black|Black lacquer|Чёрный лак", "White|White lacquer|Белый лак", "Red|Red lacquer|Красный лак", "Blue|Blue lacquer|Синий лак", "Green|Green lacquer|Зелёный лак" };
    static readonly int[] WoodRgb = { 0x6b452b, 0x9a7042, 0xc8935a, 0x7d3826, 0x2b2a30, 0xebe7de, 0xa32d28, 0x2f5286, 0x2f6a4a };
    static readonly string[] Metals = { "Brass|Brass|Латунь", "Silver|Silver|Серебро", "Copper|Copper|Медь", "Iron|Black iron|Чёрное железо" };
    static readonly int[] MetalRgb = { 0xd2a344, 0xc3c8cf, 0xc07a4c, 0x55575e };
    static readonly string[] Accents = { "Auto|Auto|Авто", "Red|Red|Красный", "Blue|Blue|Синий", "Green|Green|Зелёный", "Violet|Violet|Фиолетовый", "Orange|Orange|Оранжевый", "Black|Black|Чёрный", "White|White|Белый" };
    static readonly int[] AccentRgb = { 0xa8302c, 0x33609a, 0x3a7a52, 0x70489a, 0xd67a2c, 0x33313a, 0xe9e5dc };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("size", "Largest side, voxels (0: as in life)", "Наибольшая сторона, вокс. (0: как в жизни)", 0, 0, 320), Menu("wood", "Wood", "Дерево", Woods), Menu("metal", "Metal", "Металл", Metals), Menu("accent", "Accent", "Цвет отделки", Accents),
        Check("open", "Open lid, bellows", "Крышка, мехи открыты", true), Check("seat", "Stool", "Стул", true), Check("extra", "Sheet music, bow, sticks", "Ноты, смычок, палочки", true), Check("stand", "Stand", "Подставка", true), Check("ornament", "Ornament", "Орнамент", true), Check("candles", "Candles", "Свечи", false), new ShapeParameter { Id = "text", Label = Lang.L("Inscription", "Надпись"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" } };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Shop(new Args(p, Parameters)).Build();

    sealed class Shop
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind; readonly double u; readonly byte w0, w1, w2, m0, m1, m2, c0, c1, c2, ivory, ebony, cream, paper, felt, str, fretC, dark, flame, spruce, spruce1; readonly bool orn;
        static readonly double[] Largest = { 184, 150, 256, 186, 62, 130, 104, 104, 84, 74, 62, 164, 112, 136, 92, 152 };
        public Shop(Args a)
        {
            this.a = a; kind = a["kind"]; u = a.Life("size", 10, LifeSize) / Largest[kind]; orn = a.On("ornament"); int w = a["wood"]; if (w == 0) w = new[] { 5, 1, 2, 2, 4, 4, 3, 7, 3, 3, 1, 1, 7, 1, 1, 1 }[kind]; int rgb = WoodRgb[w - 1]; double hi = w == 5 ? 1.5 : 1.14; w0 = g.C(rgb); w1 = g.C(Tint(rgb, hi)); w2 = g.C(Tint(rgb, 0.72)); int m = MetalRgb[a["metal"]]; m0 = g.C(m); m1 = g.C(Tint(m, a["metal"] == 3 ? 1.35 : 1.18)); m2 = g.C(Tint(m, 0.74)); int c = a["accent"]; if (c == 0) c = new[] { 1, 1, 1, 1, 1, 1, 1, 7, 1, 1, 1, 2, 6, 1, 3, 5 }[kind]; int ar = AccentRgb[c - 1]; c0 = g.C(ar); c1 = g.C(Tint(ar, c == 6 ? 1.5 : c == 7 ? 0.9 : 1.22)); c2 = g.C(Tint(ar, 0.74));
            ivory = g.C(0xf1ecdf); ebony = g.C(0x27252b); cream = g.C(0xe8d9b4); paper = g.C(0xf6f3ea); felt = g.C(0x8e2a2c); str = g.C(0xbcc1c8); fretC = g.C(0x8d9298); dark = g.C(0x1c1b20); flame = g.C(0xffb02e); spruce = g.C(0xd9ab66); spruce1 = g.C(0xe6be7d);
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));
        static double Frac(double v) => v - Floor(v);
        double Px => 1 / u;                                           // one voxel in units
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, r * u), Max(0.8, r * u), c);
        void L(double x, double z, double[] prof, byte c, double hollow = 0, Func<double, double, byte> paint = null) { var q = (double[])prof.Clone(); for (int i = 0; i < q.Length; i++) q[i] = i % 2 == 1 ? Max(0.7, q[i] * u) : q[i] * u; Lathe(g, x * u, z * u, q, c, hollow <= 0 ? 0 : Max(1, hollow * u), paint == null ? null : (y, t) => paint(y / u, t)); }
        void Cylinder(double x, double y, double z0, double z1, double r, Func<double, double, double, double, int> f) => F(x - r, y - r, z0, x + r, y + r, z1, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(py - y)); return q < r ? f(q, Atan2(py - y, px - x), px - x, pz) : 0; });
        // a smooth line through the points
        static List<double> Curve(params double[] p) { var o = new List<double>(); int n = p.Length / 2; for (int i = 0; i < n - 1; i++) for (int k = 0; k < 7; k++) { double t = k / 7.0; for (int q = 0; q < 2; q++) { double a = p[Max(0, i - 1) * 2 + q], b = p[i * 2 + q], c = p[(i + 1) * 2 + q], d = p[Min(n - 1, i + 2) * 2 + q]; o.Add(b + 0.5 * t * (c - a + t * (2 * a - 5 * b + 4 * c - d + t * (3 * (b - c) + d - a)))); } } o.Add(p[2 * n - 2]); o.Add(p[2 * n - 1]); return o; }
        static List<double> Both(List<double> half) { var o = new List<double>(half); for (int i = half.Count - 2; i >= 0; i -= 2) { o.Add(-half[i]); o.Add(half[i + 1]); } return o; }
        static double Edge(List<double> o, double x, double y) { bool inside = false; double best = 1e9; int n = o.Count / 2; for (int i = 0, j = n - 1; i < n; j = i++) { double ax = o[2 * i], ay = o[2 * i + 1], bx = o[2 * j], by = o[2 * j + 1]; if (ay > y != by > y && x < (bx - ax) * (y - ay) / (by - ay) + ax) inside = !inside; double dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy, t = l < 1e-9 ? 0 : Clamp(((x - ax) * dx + (y - ay) * dy) / l, 0, 1); best = Min(best, Sq(x - ax - t * dx) + Sq(y - ay - t * dy)); } return inside ? Sqrt(best) : -Sqrt(best); }
        // a flat plate with a drawn outline: lying (x, z) or upright (x, y); f gets the two places, the depth and the way to the edge
        void Plate(List<double> o, double h0, double h1, bool lying, Func<double, double, double, double, int> f)
        {
            double ax = 1e9, ay = 1e9, bx = -1e9, by = -1e9; for (int i = 0; i < o.Count; i += 2) { ax = Min(ax, o[i]); bx = Max(bx, o[i]); ay = Min(ay, o[i + 1]); by = Max(by, o[i + 1]); } int lo = I(h0 * u), up = Max(lo + 1, I(h1 * u)); for (int i = (int)Floor(ax * u); i <= bx * u; i++) for (int j = (int)Floor(ay * u); j <= by * u; j++) { double x = (i + 0.5) / u, y = (j + 0.5) / u, e = Edge(o, x, y); if (e < 0) continue; for (int k = lo; k < up; k++) { int c = f(x, y, (k + 0.5) / u, e); if (c > 0) { if (lying) g.Set(i, k, j, (byte)c); else g.Set(i, j, k, (byte)c); } } }
        }
        void Words(string s, double x, double y, double z, double width, double tall, byte c) { if (s.Trim().Length == 0) return; var lines = Layout(s, width * u, Max(1, I(tall * u / 7)), out int size); int yy = I(y * u), pz = I(z * u); foreach (var q in lines) { int tw = q[0].Length * size; for (int j = 0; j < tw; j++) for (int i = 0; i < q.Length * size; i++) if (q[i / size][j / size] == '#') g.Set(I(x * u) + tw / 2 - j - 1, yy - i, pz, c); yy -= q.Length * size + 2; } }
        void Candle(double x, double y, double z, double h) { R(x, y, z, x, y + h, z, 1.5, 1.4, ivory, true); O(x, y + h + 2, z, 1.4, flame); }
        // strings: as many as fit with a gap between them
        void Strings(int n, double xTop, double xLow, double yLow, double zLow, double yTop, double zTop, byte c, double yEnd) { int fit = Min(n, (int)Floor(Min(xTop, xLow) * u + 1.001)); if (fit < 3) { double t = (yEnd - yLow) / (yTop - yLow); xTop = xLow + (xTop - xLow) * t; zTop = zLow + (zTop - zLow) * t; yTop = yEnd; fit = Min(n, (int)Floor(xLow * u + 1.001)); } if (fit % 2 == 1 && u < 2) fit = Max(2, fit - 1); for (int i = 0; i < fit; i++) { double t = fit == 1 ? 0.5 : i / (double)(fit - 1); Line(g, (int)Floor((xLow * (2 * t - 1)) * u), (int)Floor(yLow * u), (int)Floor(zLow * u), (int)Floor((xTop * (2 * t - 1)) * u), (int)Floor(yTop * u), (int)Floor(zTop * u), c); } }
        // the keys: a black and white pattern of twelve to the octave
        void Keys(double x0, double x1, double y, double z0, double z1) { int ax = I(x0 * u), bx = I(x1 * u), ay = I(y * u), az = I(z0 * u), bz = Max(az + 2, I(z1 * u)), n = bx - ax; int half = az + Max(1, (int)Round((bz - az) * 0.42)); double cell = Max(1, (x1 - x0) * u / 88); int kh = Max(1, I(2.6 * u)); for (int x = ax; x < bx; x++) { int k = (int)((bx - 1 - x) / cell); bool bl = (k % 12) is 1 or 3 or 6 or 8 or 10; for (int z = az; z < bz; z++) for (int h = 0; h < kh; h++) g.Set(x, ay + h, z, ivory); if (bl) for (int z = half; z < bz; z++) for (int h = 0; h < Max(1, I(1.8 * u)); h++) g.Set(x, ay + kh + h - (kh == 1 && u < 0.6 ? 1 : 0), z, ebony); else if (cell >= 2.4 && (bx - 1 - x) % (int)cell == 0) for (int z = az; z < bz; z++) g.Set(x, ay + kh - 1, z, cream); } }
        void Sheet(double x, double y, double z, double hw, double h, double lean) { if (!a.On("extra")) return; int n = Max(3, U(h)); for (int j = 0; j < n; j++) { double yy = y + (j + 0.5) * h / n, zz = z + lean * j / n; for (int s = -1; s <= 1; s += 2) { double q = s * hw; Bx(x + Min(0, q), yy - 0.5 * h / n, zz, x + Max(0, q), yy + 0.5 * h / n, zz + 0.8, paper); if (n > 5 && j % 3 == 1) for (int i = I((x + Min(0, q)) * u) + 1; i < I((x + Max(0, q)) * u) - 1; i++) if ((i * 7 + j * 3) % 5 != 0) g.Set(i, I((yy - 0.5 * h / n) * u), I(zz * u), g.C(0x77747a)); } } }
        void Stool(double z, double hw, double hd, double h) { if (!a.On("seat")) return; Bx(-hw, h - 9, z - hd, hw, h - 4, z + hd, w0); Bx(-hw + 1, h - 4, z - hd + 1, hw - 1, h, z + hd - 1, c0); for (double x = -hw + 6; x < hw - 3 && u > 0.5; x += 9) for (double q = -hd + 6; q < hd - 3; q += 9) Bx(x, h - 1, z + q, x + 1, h, z + q + 1, c2); foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) L(s * (hw - 4), z + t * (hd - 4), new[] { 0, 1.8, 4, 2.4, h * 0.5, 3.0, h - 9, 3.6 }, w1); R(-hw + 4, h * 0.3, z, hw - 4, h * 0.3, z, 1.3, 1.3, w2, true); foreach (int s in new[] { -1, 1 }) R(s * (hw - 4), h * 0.3, z - hd + 4, s * (hw - 4), h * 0.3, z + hd - 4, 1.3, 1.3, w2, true); }
        // a scroll and leaf inlay on a flat panel
        int Inlay(double x, double y, double hw, double hh) { if (!orn) return 0; double nx = Abs(x) / hw, ny = y / hh; double q = Sqrt(Sq(x) + Sq(y)), r = Min(hw, hh); if (q < r * 0.24) return m1; if (q < r * 0.52 && Abs(Sin(Atan2(y, x) * 4)) > 0.45) return m0; double w = Max(0.09, 0.62 * Px / hh); if (nx > 0.16 && nx < 0.86 && Abs(ny - 0.42 * Sin(nx * 9)) < w) return m0; if (nx > 0.2 && nx < 0.84 && Abs(Frac(nx * 2.86 + 0.25) - 0.5) < 0.13 && Abs(ny + 0.30 * Sign(Sin(nx * 9))) < 0.22) return m1; return 0; }

        // Small string instruments are pictures drawn by hand: how high, the row where the body begins, how deep, how the body is cut, and the rows from the top.
        static readonly string[][] Little = {
            new[] { "14 6 2", "..NN../..kk../..kk../..kk../..kk../..kk../.1kk1./112211/1k22k1/.1hh1./.1221./1k22k1/112211/.1kk1." },
            null,
            new[] { "18 9 3", "..1331../..k11k../..1331../...nn.../...nn.../...nn.../...nn.../...nn.../...nn.../.22nn22./222nn222/222kk222/.22kk22./.222222./22222222/22NNNN22/22222222/.222222." },
            new[] { "18 8 2", "...455../...55k../...55.../...55.../...55.../...55.../...55.../...55.../4..55..4/44.55.44/.445544./.4hkkh4./.4hhhh4./44hkkh44/444hhh44/44446644/.444444./..4444.." },
            new[] { "15 6 3", ".NNN..../...nn.../...nn.../...nn.../...nn.../...nn.../..2nn2../.222222./.22kk22./22k22k22/222kk222/22222222/222NN222/.222222./..2222.." },
            new[] { "14 6 2", "....55..../....kk..../....kk..../....kk..../....kk..../....kk..../....kk..../...4kk4.../...2222.../..22kk22../..222222../.22222222./.222NN222./4444444444" } };
        bool Small()
        {
            int H = a.Life("size", 10, LifeSize); bool ex = a.On("extra"), st = a.On("stand"); var h = new Hand(g).Set('1', Rgb(w0)).Set('2', Rgb(w1)).Set('3', Rgb(w2)).Set('4', Rgb(c0)).Set('7', Rgb(c2)).Set('5', Rgb(m0)).Set('6', Rgb(m2));
            if (kind == 10 && H <= 20)
            {
                h = new Hand(h, H / 14.0); h.Draw(14, 6, "0 0 0 4 10 6 1;10 0 0 4 10 6 1;0 9 0 4 1 6 5;10 9 0 4 1 6 5;0 0 0 4 1 6 5;10 0 0 4 1 6 5;4 1 1 6 8 4 7;4 0 0 1 9 6 4;6 0 0 1 9 6 4;8 0 0 1 9 6 4;1 1 -1 2 8 1 h;1 2 -1 1 1 1 k;1 4 -1 1 1 1 k;1 6 -1 1 1 1 k;11 2 -1 1 1 1 h;11 4 -1 1 1 1 h;11 6 -1 1 1 1 h;12 3 -1 1 1 1 h;12 5 -1 1 1 1 h;12 7 -1 1 1 1 h"); return true;
            }
            if (kind < 4 || kind > 9 || Little[kind - 4] == null) return false; var n = Array.ConvertAll(Little[kind - 4][0].Split(' '), int.Parse); if (H > n[0] * 1.7) return false;
            h = new Hand(h, H / (double)n[0]); var rows = Little[kind - 4][1].Split('/'); int w = rows[0].Length; var body = new string[rows.Length]; for (int i = 0; i < rows.Length; i++) body[i] = i < n[1] ? "" : new string(Array.ConvertAll(rows[i].ToCharArray(), c => c == '.' ? c : kind == 7 ? '7' : '3'));
            int up = st ? 1 : 0; h.Picture(-w / 2, up, 0, 1, Little[kind - 4][1]); body[0] = new string('.', w); h.Picture(-w / 2, up, 1, n[2] - 1, string.Join("/", body));
            if (st) h.Draw(w, 2, "0 0 -1 1 2 1 6m;0 0 0 1 1 5 6m;1 0 4 " + (w - 2) + " 1 1 6;" + (w / 2 - 1) + " 0 4 2 8 1 6;" + (w / 2 - 1) + " 7 3 2 1 1 6", false);
            if (ex && kind == 4) h.Draw(w, 2, "-2 0 0 1 14 1 3;-3 1 0 1 11 1 h;-3 0 0 1 1 1 k"); return true;
        }
        int Rgb(byte c) { var p = g.S.Palette[c]; return p[0] << 16 | p[1] << 8 | p[2]; }

        public GeneratedShape Build()
        {
            if (Small()) return g.S;
            GeneratorTools.CheckVoxelBudget((long)(Pow(a.Life("size", 10, LifeSize), 3) * 0.05)); switch (kind) { case 0: Grand(); break; case 1: Upright(); break; case 2: Organ(); break; case 3: Harp(); break; case 4: Fiddle(false); break; case 5: Fiddle(true); break; case 6: Guitar(); break; case 7: Electric(); break; case 8: Lute(); break; case 9: Balalaika(); break; case 10: Accordion(); break; case 11: Drums(); break; case 12: Taiko(); break; case 13: GongFrame(); break; case 14: Gramophone(); break; default: Jukebox(); break; }
            Crumbs(g.S, 5); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }

        void Grand()
        {
            var o = Curve(-75, 62, -73, 80, -62, 98, -40, 114, -20, 131, -8, 152, 6, 170, 30, 180, 56, 177, 72, 162, 75, 138); o.AddRange(new[] { 75.0, 2, -75, 2 }); bool open = a.On("open");
            Plate(o, 62, 98, true, (x, z, y, e) => { if (z < 24) return y < 70 ? w0 : Abs(x) > 66 ? y < 90 - (z < 8 ? 6 : 0) ? w0 : 0 : 0; if (z < 28) return y > 95 ? w1 : w0; if (e < Max(4.4, 1.1 * Px)) return y > 96 - Px * 0.4 ? w1 : w0; if (y < 66) return w2; if (y > 82 && y < Max(86, 82 + 1.2 * Px)) return spruce; if (y > 86 && y < 86 + Max(2, Px)) { double v = Frac((x - z * 0.12) / 21 + 0.3); if (e < 10 || z < 40 || v < Max(0.16, 0.055 * Px)) return m0; return Frac((x - z * 0.10) * u / 2) < 0.5 ? str : 0; } return 0; });
            Keys(-65, 65, 70, 3, 19); Bx(-65, 74, 19, 65, 75, 21, felt); Words(a.Text("text"), 0, 90, 23, 90, 9, m1); Bx(-22, 100, 30, 22, 102, 40, w1);
            double[] leg = { 0, 2.6, 3, 2.6, 4, 3.0, 34, 5.2, 46, 6.4, 50, 4.8, 54, 7.0, 62, 7.6 }; foreach (var (x, z) in new[] { (-62.0, 18.0), (62.0, 18.0), (36.0, 152.0) }) { L(x, z, leg, w0, 0, (y, t) => y < 3.4 ? m0 : y > 46 && y < 50 ? w1 : w0); } foreach (int s in new[] { -1, 1 }) R(s * 5, 14, 44, s * 9, 62, 44, 1.6, 1.8, w0, true); Bx(-12, 8, 38, 12, 14, 50, w0); for (int i = -1; i <= 1; i++) Bx(i * 7 - 2, 8, 28, i * 7 + 2, 8 + Max(1.4, Px), 40, m0);
            Bx(-34, 94, 24, 34, 98, 38, w1); if (open) { Slab(32, 24, 26, w0); Sheet(0, 103, 35, 17, 21, 4); double th = Max(3.6, 1.7 * Px); var lid = new List<double>(o); F(-62, 98, 58, 76, 170 + th, 181, (x, y, z) => { double s = (75 - x) * 1.118, v = y - 98 - (75 - x) * 0.5; if (s < 0 || z < 60) return 0; double extra = z < 92 && s < 146 ? Max(2.4, Px) : 0; if (v <= 0 || v >= th + extra) return 0; double e = Edge(o, 75 - s, z); return e >= 0 ? v < th * 0.5 && e < 4 ? w1 : v > th ? w1 : w0 : 0; }); R(-67, 92, 88, -52, 162, 88, 1.0, 1.0, w1); }
            else { Plate(o, 98, 98 + Max(3, Px), true, (x, z, y, e) => z < 22 ? 0 : z > 58 && z < 58 + Px || e < Max(2, Px) ? w1 : w0); Slab(32, 24, 26, w0); Sheet(0, 104, 35, 17, 21, 4); if (a.On("candles")) { double cy = 98 + Max(3, Px); L(24, 104, new[] { cy, 7.0, cy + 2, 6, cy + 3, 1.6, cy + 20, 1.6 }, m0); R(8, cy + 18, 104, 40, cy + 18, 104, 1, 1, m0, true); foreach (double x in new[] { 9.0, 24, 39 }) { L(x, 104, new[] { cy + 18, 1.2, cy + 21, 3 }, m1); Candle(x, cy + 21, 104, 13); } } }
            Stool(-34, 30, 15, 48);
        }
        // the music desk of a piano: a board that leans back
        void Slab(double hw, double h, double z, byte c) { int n = Max(3, U(h)); for (int j = 0; j < n; j++) { double yy = 98 + j * h / n; double half = hw * (j > n * 0.72 ? 0.86 : 1); Bx(-half, yy, z + 10 + 4.0 * j / n + 0.8, half, yy + h / n, z + 10 + 4.0 * j / n + 0.8 + Max(2, Px), c); } }

        void Upright()
        {
            Bx(-75, 0, 26, 75, 124, 62, w0); Bx(-77, 124, 23, 77, 128, 63, w1); Bx(-76, 0, 24, 76, 6, 63, w2); double pd = Max(1.2, Px); F(-68, 84, 25.9, 68, 121, 25.9 + pd, (x, y, z) => { double px = Abs(x) > 24 ? Abs(x) - 46 : x; double hw = Abs(x) > 24 ? 18 : 22; double e = Min(hw - Abs(px), 17 - Abs(y - 102.5)); return e > 0 ? e < Px * 1.05 ? w1 : Inlay(px, y - 102.5, hw - 3, 13) is var i && i != 0 ? i : w2 : 0; });
            F(-66, 12, 25.9, 66, 58, 25.9 + pd, (x, y, z) => { double e = Min(66 - Abs(x), 23 - Abs(y - 35)); return e > 0 ? e < Px * 1.05 ? w1 : Inlay(x, y - 35, 60, 18) is var i && i != 0 ? i : w2 : 0; });
            Bx(-75, 62, 0, 75, 70, 26, w0); Bx(-75, 60, 1, 75, 62, 26, w2); Keys(-66, 66, 70, 2, 17); Bx(-66, 70, 17, 66, 84, 26, w0); Bx(-66, 73, 16.4, 66, 75, 17.4, felt); foreach (int s in new[] { -1, 1 }) { Bx(s > 0 ? 66 : -75, 70, 1, s > 0 ? 75 : -66, 80, 26, w0); Bx(s > 0 ? 66 : -75, 80, 8, s > 0 ? 75 : -66, 84, 26, w1); L(s * 69, 7, new[] { 0, 4.4, 5, 4.4, 6, 3.0, 12, 3.6, 22, 5.0, 40, 3.8, 50, 3.0, 53, 4.6, 62, 5 }, w0, 0, (y, t) => y < 5 || y > 53 ? w1 : y > 20 && y < 24 ? w1 : w0); Bx(s > 0 ? 65 : -73, 0, 2, s > 0 ? 73 : -65, 5, 26, w2); }
            Words(a.Text("text"), 0, 82, 16.4, 80, 7, m1); Bx(-26, 86, 20, 26, 88, 26, w1); Sheet(0, 88, 20, 18, 22, 3.4); foreach (double x in new[] { -7.0, 7 }) { Bx(x - 2.4, 4, 14, x + 2.4, 4 + Max(1.4, Px), 26, m0); } if (a.On("candles")) foreach (int s in new[] { -1, 1 }) { R(s * 46, 102, 26, s * 46, 100, 18, 1, 1, m0); L(s * 46, 17, new[] { 99, 1.2, 102, 4.0, 103, 4.0 }, m1); Candle(s * 46, 103, 17, 13); } Stool(-30, 26, 15, 48);
        }

        void Organ()
        {
            byte s0 = g.C(0xc9cdd3), s1 = g.C(0xe6e9ec), s2 = g.C(0x8f949c); Bx(-82, 0, 22, 82, 96, 64, w0); Bx(-86, 0, 20, 86, 7, 66, w2); Bx(-90, 96, 14, 90, 100, 66, w1); Bx(-93, 100, 12, 93, 106, 66, orn ? m0 : w1); Bx(-90, 106, 20, 90, 236, 66, 0); Bx(-90, 106, 56, 90, 176, 66, w2); double pd = Max(1.4, Px);
            for (int i = 0; i < 4; i++) { double x = (i < 2 ? -1 : 1) * (i % 2 == 0 ? 66 : 47); F(x - 8, 12, 21.9, x + 8, 90, 21.9 + pd, (px, y, z) => { double e = Min(8 - Abs(px - x), Min(y - 12, 90 - y)); return e < Px * 1.05 ? w1 : Inlay(y - 51, px - x, 34, 6.4) is var q && q != 0 ? q : w2; }); }
            // console
            Bx(-36, 62, 0, 36, 68, 22, w0); Bx(-36, 68, 13, 36, 92, 22, w0); Bx(-37, 92, 10, 37, 95, 22, w1); Keys(-28, 28, 68, 1, 8); Bx(-28, 68, 8, 28, 73, 14, w2); Keys(-28, 28, 73, 7, 13); foreach (int s in new[] { -1, 1 }) { Bx(s > 0 ? 28 : -36, 68, 1, s > 0 ? 36 : -28, 78, 14, w0); for (int i = 0; i < 4; i++) Bx(s * 32 - 0.9, 79 + i * 3.4, 12, s * 32 + 0.9, 80.6 + i * 3.4, 13.4, i % 2 == 0 ? ivory : m1); L(s * 32, 4, new[] { 0, 3.4, 5, 3.4, 6, 2.4, 30, 3.2, 54, 2.4, 57, 3.6, 65, 3.6 }, w1); } Bx(-26, 3, 2, 26, 5, 22, w2); for (double x = -24; x < 25; x += Max(4, 2.01 * Px)) Bx(x - 1, 5, 2, x + 1, 6.5, 22, w1); Sheet(0, 78, 11, 13, 14, 1.6); Words(a.Text("text"), 0, 90, 12.4, 60, 6, m1);
            // pipes: three round towers and two flats
            void Pipe(double x, double z, double r, double y0, double top, double mouth) { int cx = (int)Floor(x * u), cz = (int)Floor(z * u); double rr = Max(0.98, r * u); for (int i = -(int)rr - 1; i <= rr + 1; i++) for (int k = -(int)rr - 1; k <= rr + 1; k++) { if (rr < 1.4 ? i < 0 || i > 1 || k < 0 || k > 1 : Sqrt(i * i + k * k) > rr) continue; byte c = rr < 1.4 ? i == 1 ? s1 : s0 : i > rr * 0.35 ? s1 : i < -rr * 0.45 ? s2 : s0; for (int y = I(y0 * u); y < I(top * u); y++) { bool m = k <= 0 && Abs(y - I(mouth * u)) <= (rr < 1.4 ? 0 : (rr - Abs(i)) * 0.9); g.Set(cx + i, y, cz + k, m ? dark : y > I(top * u) - 2 ? s2 : y == I(mouth * u) - Max(1, I(3 * u)) - 1 && k <= 0 ? m0 : c); } } }
            double pitch = Max(8.6, 3.0 * Px); foreach (int s in new[] { -1, 1 }) { int n = (int)(38 / pitch); for (int i = 0; i < n; i++) { double x = s * (22 + (i + 0.5) * 38 / n), t = (i + 0.5) / n; Pipe(x, 40, 3.7, 106, 176 - 34 * Sin(t * PI) + 14 * (1 - t), 118 + 9 * Abs(t - 0.5) * 2); } Bx(s > 0 ? 22 : -60, 196, 34, s > 0 ? 60 : -22, 200, 58, orn ? m0 : w1); F(s > 0 ? 21 : -61, 176, 35, s > 0 ? 61 : -21, 197, 38, (x, y, z) => { double t = (Abs(x) - 22) / 38; double low = 196 - 6 - 13 * Pow(Abs(2 * t - 1), 1.6); return y > low ? orn && Frac((x + y) / 7) < 0.3 ? m1 : orn ? m0 : w1 : 0; }); }
            void Tower(double x, double r, double top, int n) { for (int i = 0; i < n; i++) { double t = n == 1 ? 0 : (i / (double)(n - 1) - 0.5) * 2, q = t * 1.35; Pipe(x + Sin(q) * r * 0.80, 40 - Cos(q) * r * 0.80 + 4, 4.0, 106, top - Abs(t) * 16, 122 - Abs(t) * 6); } F(x - r - 3, 106, 38 - r, x + r + 3, 108, 60, (px, y, z) => Sqrt(Sq(px - x) + Sq(Min(0, z - 44))) < r + 2 ? w1 : 0); F(x - r - 5, top + 1, 36 - r, x + r + 5, top + 14, 62, (px, y, z) => { double q = Sqrt(Sq(px - x) + Sq(Min(0, z - 44))), v = y - top - 1; return q < r + (v < 3 ? 0.5 : v < 7 ? 2 : 3.6) ? v > 3 && v < 7 ? orn ? m0 : w0 : v > 10 ? w1 : w0 : 0; }); foreach (int s in new[] { -1, 1 }) Bx(x + s * (r + 1) - 1.6, 106, 42, x + s * (r + 1) + 1.6, top + 2, 60, w0); L(x, 44, new[] { top + 14, r * 0.9, top + 17, r * 0.5, top + 19, 1.8, top + 21, 2.6, top + 24, 3.4, top + 27, 2.4, top + 32, 0.8 }, orn ? m0 : w1); }
            Tower(0, 20, 214, 7); Tower(-74, 14, 192, 5); Tower(74, 14, 192, 5); Bx(-88, 106, 57, 88, 196, 62, w2); if (a.On("candles")) foreach (int s in new[] { -1, 1 }) { L(s * 32, 6, new[] { 78, 2.8, 80, 2.0, 81, 1.0, 83, 3.0 }, m1); Candle(s * 32, 83, 6, 9); } Stool(-24, 28, 10, 44);
        }

        void Harp()
        {
            byte p = orn ? m0 : w0, p1 = orn ? m1 : w1; double cx = -46; L(cx, 0, new[] { 10, 7.0, 16, 7.4, 18, 4.6, 24, 5.4, 60, 4.4, 128, 4.2, 146, 5.0, 150, 6.6, 153, 5.0, 158, 7.6, 164, 7.4, 167, 5.0, 170, 3.0, 175, 4.0, 179, 1.0 }, w0, 0, (y, t) => y < 18 || y > 146 ? y > 150 && y < 153 ? p1 : p : y > 18 && y < 40 || y > 126 ? Frac(t / (2 * PI) * 6 + y / 26) < 0.36 ? p : w0 : Frac(t / (2 * PI) * 8) < 0.30 ? w1 : w0);
            for (int i = 0; i <= 80; i++) { double t = i / 80.0, x = -40 + 88 * t, y = 12 + 124 * t, hz = 15 - 8.5 * t, hx = 6.2 - 2.2 * t; Ball(g, x * u, y * u, 0, Max(1, hx * u), Max(1, hx * u), Max(1, hz * u), w0); } F(-50, 8, -16, 56, 146, 16, (x, y, z) => { double d = (124 * (x + 40) - 88 * (y - 12)) / 152.05, t = ((x + 40) * 88 + (y - 12) * 124) / (152.05 * 152.05); if (t < 0.03 || t > 1 || d > -1.2 || d < -6.6) return 0; byte old = g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)); return old == 0 ? 0 : orn && Abs(z) > (15 - 8.5 * t) * 0.62 && Frac(t * 13) < 0.5 ? m0 : spruce; });
            double[] nk = { -46, 163, -30, 166, -14, 160, 4, 146, 22, 137, 38, 139, 50, 146 }; var c = Curve(nk); for (int i = 0; i + 3 < c.Count; i += 2) { R(c[i], c[i + 1], 0, c[i + 2], c[i + 3], 0, 5.4, 5.4, w0, true); R(c[i], c[i + 1] + 4.4, 0, c[i + 2], c[i + 3] + 4.4, 0, 2.2, 2.2, p, true); } L(50, 0, new[] { 134, 4.0, 142, 6.0, 148, 6.6, 152, 4 }, p); double step = Max(2, Round(5.6 * u)) * Px; if (step * u < 2.5 && u < 0.5) step = 3 * Px; int k = 0; for (double x = 40; x > -38; x -= step, k++) { double yb = 12 + 124 * (x + 40) / 88 + 4, yt = 150; for (int i = 0; i + 3 < c.Count; i += 2) if ((c[i] - x) * (c[i + 2] - x) <= 0) yt = (c[i + 1] + c[i + 3]) / 2; if (yt - yb < 6) continue; byte sc = k % 7 == 0 ? c0 : k % 7 == 3 ? g.C(0x3b4a78) : str; g.Box((int)Floor(x * u), I(yb * u), 0, (int)Floor(x * u) + 1, I(yt * u), 1, sc); Bx(x - 0.7, yt - 1, -6.4, x + 0.7, yt + 0.6, -5, m1); }
            F(-60, 0, -18, 0, 12, 18, (x, y, z) => { double q = Pow(Abs((x + 32) / 26), 3) + Pow(Abs(z / 17), 3), e = y < 3 ? 1 : y < 9 ? 0.82 : 0.66; return q < e ? y < 3 || y > 9 ? p : orn && y > 4.6 && y < 7.4 && Frac((x + z) / 6) < 0.4 ? m1 : w0 : 0; }); for (int i = -1; i <= 1; i++) R(-52, 3, i * 7, -64, 2, i * 8, 1.2, 1.4, m0, true); if (a.On("extra")) { } Stoolside();
        }
        void Stoolside() { if (!a.On("seat")) return; double x = 84, h = 46; L(x, 0, new[] { h - 8, 15.0, h - 4, 15, h - 3, 14, h - 1, 14, h, 12 }, c0, 0, (y, t) => y < h - 4 ? w0 : c0); for (int i = 0; i < 4; i++) { double q = i * PI / 2 + PI / 4; R(x + Cos(q) * 15, 0, Sin(q) * 15, x + Cos(q) * 10, h - 7, Sin(q) * 10, 1.6, 2.2, w1); } }

        // violin, or a cello when big: front to -z, the body from y = 0
        void Fiddle(bool cello)
        {
            double k = cello ? 2.04 : 1, y0 = cello ? 17 : 3.4, D = cello ? 11.5 : 4.4; double[] h = { 0, 0, 5, 0.3, 8.6, 2.4, 10.3, 6.4, 9.6, 10.6, 7.8, 13.2, 8.6, 14.2, 6.2, 15.6, 5.4, 18.4, 5.9, 21.2, 7.6, 22.6, 7.0, 23.6, 8.1, 26.6, 8.2, 30, 7.0, 33.6, 4.2, 35.5, 0, 36 }; for (int i = 0; i < h.Length; i++) h[i] *= k; var o = Both(Curve(h)); double by = 17.4 * k; byte v0 = w0;
            Plate(o.ConvertAll(v => v), 0, 1, false, (x, y, z, e) => 0); for (int pass = 0; pass < 1; pass++) { var q = new List<double>(o); for (int i = 1; i < q.Count; i += 2) q[i] += y0; Plate(q, -D * 0.5 - 1.6 * k, D * 0.5 + 1.2 * k, false, (x, y, z, e) => { double arch = Min(1.6 * k, (e - 0.4 * k) * 0.42), f = -D * 0.5 - arch, b = D * 0.5 + arch * 0.7; if (z < f || z > b) return 0; if (Abs(z) < D * 0.5 && e > 1.0 * k + Px * 0.5 && Abs(z) < D * 0.5 - Px) return e > 3 * k ? 0 : w2; if (e < Max(0.5 * k, 0.8 * Px)) return w1; if (z > D * 0.3) return w0; double ly = y - y0, ax = Abs(x); double fx = (3.0 + 1.0 * Sin((ly - by) / (3.6 * k) * 1.5)) * k; bool hole = Abs(ly - by) < 4.0 * k && Abs(ax - fx) < Max(0.42 * k, 0.56 * Px) && z < -D * 0.3; if (hole) return dark; return ax < 2.6 * k || Frac(x / (3.4 * k) + 0.5) < 0.5 ? w0 : w0; }); }
            double zf = -D * 0.5 - 1.6 * k, nt = y0 + 49.5 * k; F(-1.5 * k, y0 + 23 * k, zf - 1.6 * k, 1.5 * k, nt, zf + 0.4 * k, (x, y, z) => { double t = (y - y0 - 23 * k) / (26.5 * k), hw = (1.45 - 0.35 * t) * k; double z1 = zf - 1.0 * k + 2.0 * k * Max(0, t - 0.2) * 0.4; return Abs(x) < Max(hw, Px) && z > z1 - Max(0.8 * k, Px) && z < z1 + 0.6 * k ? ebony : 0; }); R(0, y0 + 34 * k, -D * 0.30, 0, nt, -D * 0.5 - 0.2 * k, 1.5 * k, 1.05 * k, w0, true);
            // peg box and scroll
            F(-1.4 * k, nt - 0.6 * k, zf - 1.4 * k, 1.4 * k, nt + 9.6 * k, zf + 7 * k, (x, y, z) => { double t = (y - nt) / (5.6 * k), zc = zf + 1.2 * k + t * 1.5 * k; double q = Sqrt(Sq(y - nt - 6.6 * k) + Sq(z - zf - 2.6 * k)); if (q < 2.4 * k) return Abs(x) < 1.35 * k ? q < 0.9 * k ? w1 : Abs(q - 1.6 * k) < 0.35 * k && Abs(x) > 0.6 * k ? w2 : w0 : 0; return t >= -0.1 && t < 1.0 && Abs(z - zc) < 1.3 * k && Abs(x) < 1.1 * k ? w0 : 0; }); for (int i = 0; i < 4; i++) { int s = i % 2 == 0 ? 1 : -1; double y = nt + (0.9 + i * 1.15) * k; R(0, y, zf + 1.4 * k, s * 3.2 * k, y, zf + 1.4 * k, 0.42 * k, 0.42 * k, ebony, true); O(s * 3.5 * k, y, zf + 1.4 * k, 0.75 * k, ebony); }
            // bridge, tail piece, chin rest, strings
            double brz = zf - 2.6 * k; Bx(-1.9 * k, y0 + by - 0.3 * k, brz, 1.9 * k, y0 + by + 0.5 * k, zf + 0.6 * k, spruce1); F(-1.7 * k, y0 + 1.2 * k, zf - 1.7 * k, 1.7 * k, y0 + 11.6 * k, zf + 0.6 * k, (x, y, z) => { double t = (y - y0 - 1.2 * k) / (10.4 * k); return Abs(x) < (0.7 + 0.9 * t) * k && z < zf - 1.4 * k * t + 1.0 * k && z > zf - 0.3 * k - 1.4 * k * t ? ebony : 0; }); Bx(-0.6 * k, y0 - 0.8 * k, -0.8 * k, 0.6 * k, y0 + 1.2 * k, 0.6 * k, ebony); if (!cello) F(-7.4, y0 + 0.6, zf - 1.0, -1.6, y0 + 5.4, zf + 1.4, (x, y, z) => Sq((x + 4.6) / 2.7) + Sq((y - y0 - 2.8) / 2.3) < 1 ? ebony : 0); Strings(4, 0.8 * k, 1.3 * k, y0 + 11.4 * k, brz - 0.01, nt, zf - 1.0 * k - Px * 0.9, str, y0 + 23.4 * k);
            if (cello) { R(0, 0, 0, 0, y0 + 1, 0, 0.7, 0.9, m0, true); O(0, 1, 0, 1.0, m1); }
            if (a.On("extra")) { double bx = 13.5 * k + (cello ? 6 : 1), top = cello ? 78 : 60, zb = cello ? 0 : 0; R(bx, 1, zb, bx - (cello ? 5 : 1.5), top, zb, 0.5 * k, 0.4 * k, w2); Bx(bx - 1.9 * k, 3 * k, zb - 0.5 * k, bx + 0.4 * k, 6 * k, zb + 0.5 * k, ebony); Line(g, (int)Floor((bx - 1.7 * k) * u), I(6 * k * u), (int)Floor(zb * u), (int)Floor((bx - (cello ? 5 : 1.5) - 1.0 * k) * u), I((top - 1.6 * k) * u), (int)Floor(zb * u), ivory); Bx(bx - (cello ? 5 : 1.5) - 1.4 * k, top - 1.8 * k, zb - 0.4 * k, bx - (cello ? 5 : 1.5) + 0.4 * k, top, zb + 0.4 * k, w2); }
            if (!a.On("stand")) return; if (cello) { foreach (int s in new[] { -1, 1 }) { R(s * 20, 0, 6, s * 2, 44, D * 0.5 + 2.4, 1.0, 1.0, m2); R(s * 14, 13, -8, s * 6, 26, 7, 0.9, 0.9, m2); R(s * 14, 13, -8, s * 14.6, 16, -9, 0.9, 0.9, m2); } R(0, 0, 24, 0, 60, D * 0.5 + 2.4, 1.0, 1.0, m2); R(-13, 20, 4, 13, 20, 4, 1.0, 1.0, m2, true); R(30, 1, 0, 14, 20, 4, 0.8, 0.8, m2); Bx(29.6, 0, -2.4, 37, 2.6, 2.4, m2); return; }
            Bx(-11, 0, -7, 17, 1.6, 8, w2); Bx(-10, 1.6, -6, 16, 2.6, 7, w1); R(0, 2, 5.4, 0, y0 + 41, 5.4, 0.8, 0.7, m0, true); foreach (int s in new[] { -1, 1 }) { R(s * 2.2, y0 + 41, 5.4, s * 2.2, y0 + 41, -3.4, 0.5, 0.5, m0, true); O(s * 2.2, y0 + 41, -3.6, 0.8, m1); } Bx(-2.2, y0 + 40.5, 4.8, 2.2, y0 + 41.5, 6, m0); Bx(-3, 2.6, -4, 3, 4.0, 5.6, c0);
        }

        // neck, head and pegs shared by the plucked instruments
        void Neck(double y0, double y1, double hw0, double hw1, double z, double depth, byte wood, byte board, double fret, bool dots) { fret = Max(fret, 4.2 * Px); F(-hw0 - 1, y0, z - 2, hw0 + 1, y1, z + depth, (x, y, zz) => { double t = (y - y0) / (y1 - y0), h = Max(1.05 * Px, hw0 + (hw1 - hw0) * t); if (Abs(x) > h || zz > z + depth * (1 - Sq(x / h) * 0.6)) return 0; if (zz < z + Max(0.9, Px)) { double f = (y1 - y) / fret; double n = f * (1 + 0.35 * t); bool line = Frac(n) < Px / fret * 1.02; if (line && u > 0.45) return fretC; if (dots && (int)n is 2 or 4 or 6 or 8 or 11 && Abs(Frac(n) - 0.55) < 0.62 * Px / fret + 0.06 && Abs(x) < Max(0.6, 0.55 * Px)) return ivory; return board; } return wood; }); }
        void Guitar()
        {
            double y0 = a.On("stand") ? 9 : 0; double[] h = { 0, 0, 10, 0.2, 16.6, 3.4, 19.4, 10, 18.6, 17, 14.6, 23, 12.2, 28, 13.0, 33, 14.4, 38, 13.6, 43.4, 9.6, 47.2, 4, 48.6, 0, 48.8 }; var o = Both(Curve(h)); for (int i = 1; i < o.Count; i += 2) o[i] += y0; double D = 5.2, hy = y0 + 32, zf = -D;
            Plate(o, -D, D, false, (x, y, z, e) => { bool front = z < -D + Max(1, Px), back = z > D - Max(1, Px); if (!front && !back) return e < Max(1.4, 1.1 * Px) ? w2 : 0; if (e < Max(0.9, 0.9 * Px)) return front ? orn ? ivory : w1 : w1; if (back) return w0; double q = Sqrt(x * x + Sq(y - hy)); if (q < 5) return 0; if (q < 5 + Max(1, Px)) return dark; if (orn && q < 5 + Max(1, Px) * 2) return c0; if (x < -4.4 && x > -11.4 && y < hy + 1 && y > hy - 11 && Sq((x + 6) / 5.6) + Sq((y - hy + 4.6) / 6.4) < 1) return g.C(0x5e2e1e); return Abs(x) < 0.55 * Px ? spruce1 : spruce; });
            Plate(o, D - Max(1.2, Px) * 2, D - Max(1.2, Px), false, (x, y, z, e) => Sqrt(x * x + Sq(y - hy)) < 7 && e > 1.5 ? dark : 0); Neck(hy + 5, y0 + 80, 2.9, 2.4, zf - 1.2, 4.0, w2, ebony, 3.4, true); F(-4, y0 + 79, zf - 0.8, 4, y0 + 95, zf + 2.4, (x, y, z) => { double t = (y - y0 - 79) / 16, w = 3.0 + 0.8 * t; double zz = zf + t * 1.6; return Abs(x) < w && z > zz - 0.6 && z < zz + Max(1.4, Px) && !(t > 0.93 && Abs(x) < 1) ? t < 0.06 ? ivory : w2 : 0; }); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) { double y = y0 + 82.6 + i * 4.4; R(s * 3.4, y, zf + 1, s * 5.4, y, zf + 1, 0.6, 0.6, m0, true); O(s * 6.0, y, zf + 1, 1.05, m1); Bx(s * 1.9 - 0.5, y - 0.5, zf - 1, s * 1.9 + 0.5, y + 0.5, zf + 0.4, m1); }
            Bx(-7, y0 + 13, zf - 1, 7, y0 + 15.4, zf, ebony); Bx(-4.4, y0 + 15.4, zf - 1.4, 4.4, y0 + 16.2, zf, ivory); Strings(6, 1.9, 2.6, y0 + 15, zf - 1.7, y0 + 79, zf - 1.3 - Px * 0.7, str, hy + 6); GuitarStand(y0, D);
        }
        void GuitarStand(double y0, double D) { if (!a.On("stand")) return; foreach (int s in new[] { -1, 1 }) { R(s * 15, 0, -8, s * 7, y0 + 3, D + 2, 1.0, 1.0, m2); R(s * 7, y0 + 3, D + 2, s * 2, y0 + 34, D + 3, 1.0, 1.0, m2); R(s * 8, y0 - 1.6, D + 2.4, s * 8, y0 - 1.6, -D - 2.6, 1.0, 1.0, m2, true); R(s * 8, y0 - 1.6, -D - 2.6, s * 8, y0 + 2, -D - 2.6, 1.0, 1.0, c0, true); } R(0, 0, D + 20, 0, y0 + 33, D + 3, 1.0, 1.0, m2); R(-8, y0 - 1.6, D + 2.4, 8, y0 - 1.6, D + 2.4, 1.0, 1.0, m2, true); }
        void Electric()
        {
            double y0 = a.On("stand") ? 9 : 0; var o = Curve(-1, 0.6, -9, 0, -16.4, 3.4, -18, 10, -14.6, 18, -12.0, 24, -12.4, 30, -15.4, 38, -14.6, 43.6, -11, 42, -7.4, 36.6, -4, 34.4, 4, 34.4, 7.6, 38, 10, 45, 13.4, 49.6, 16.4, 46.6, 15.4, 38, 12.8, 30, 12.4, 23, 15.6, 16, 17.4, 9, 15, 2.6, 8, 0.2, -1, 0.6); for (int i = 1; i < o.Count; i += 2) o[i] += y0; double D = 2.4, zf = -D; var guard = Curve(-2, 7, -11, 6, -12.6, 12, -9, 20, -8.4, 28, -9.6, 34, -5.6, 33, 5, 33, 9.4, 37, 9.4, 29, 6.6, 20, 4.4, 12, -2, 7); for (int i = 1; i < guard.Count; i += 2) guard[i] += y0;
            Plate(o, -D, D, false, (x, y, z, e) => { if (Abs(z) > D - Max(0.6, 0.5 * Px) && e < Max(0.9, 0.7 * Px) && u > 0.9) return 0; double t = Min(1, e / 9.0); return z < 0 && orn && e < Max(2.0, 1.3 * Px) ? w2 : orn && e < 5 ? w0 : orn && z < 0 ? w1 : w0; }); Plate(guard, -D - Max(0.6, Px), -D, false, (x, y, z, e) => c0); foreach (double y in new[] { 14.0, 20.4, 27 }) { Bx(-4.4, y0 + y - 1.2, zf - 1.6, 4.4, y0 + y + 1.4, zf - 0.4, c0 == ivory ? ebony : ebony); for (int i = 0; i < 3; i++) Bx(-3 + i * 2.6, y0 + y - 0.4, zf - 2, -2.2 + i * 2.6, y0 + y + 0.5, zf - 1.4, m1); } foreach (var (x, y) in new[] { (-7.4, 15.4), (-10.0, 10.6), (-6.6, 9.0) }) O(x, y0 + y, zf - 1, 1.2, m0); Bx(-4, y0 + 8.4, zf - 1.8, 4, y0 + 11, zf, m1); R(-4, y0 + 9, zf - 2, -11, y0 + 16, zf - 3, 0.5, 0.5, m1);
            Neck(y0 + 30, y0 + 80, 2.8, 2.3, zf - 1.2, 3.2, spruce1, a["accent"] == 0 ? spruce : ebony, 3.4, true); var head = Curve(-2.2, 79, -2.8, 83, -3.0, 97, -1.4, 99.6, 1.8, 98.4, 4.6, 95, 3.4, 90, 2.8, 84, 2.2, 79); for (int i = 1; i < head.Count; i += 2) head[i] += y0; Plate(head, zf - 0.4, zf + Max(1.4, Px), false, (x, y, z, e) => spruce1); for (int i = 0; i < 6; i++) { double y = y0 + 82.4 + i * 2.6; if (u < 0.75 && i % 2 == 1) continue; R(-2.4, y, zf + 0.4, -4.4, y, zf + 0.4, 0.5, 0.5, m0, true); O(-4.8, y, zf + 0.4, 0.8, m1); } Words(a.Text("text"), 0, y0 + 95, zf - 0.6, 6, 5, ebony); Strings(6, 1.8, 2.6, y0 + 10, zf - 2.0, y0 + 80, zf - 1.3 - Px * 0.7, str, y0 + 31); GuitarStand(y0, D);
        }
        void Lute()
        {
            double y0 = a.On("stand") ? 7 : 0; double[] h = { 0, 0, 8, 0.6, 14.4, 4.6, 17.2, 11, 17.0, 18, 14.4, 26, 10.4, 34, 6.4, 41, 3.4, 46, 0, 46.4 }; var o = Both(Curve(h)); for (int i = 1; i < o.Count; i += 2) o[i] += y0; double hy = y0 + 25, zf = 0;
            Plate(o, zf, zf + 17, false, (x, y, z, e) => { double hw = Radius2(h, y - y0), d = 15.0 * Sqrt(Max(0, 1 - Sq(x / Max(0.1, hw)))) * Pow(hw / 17.2, 0.8); double v = z - zf; if (v > Max(d, Px)) return 0; if (v < Max(0.9, Px)) { double q = Sqrt(x * x + Sq(y - hy)); if (e < Max(0.8, 0.9 * Px)) return w2; if (q < 5.4) { double t = Atan2(y - hy, x); return q > 5.4 - Px ? w2 : orn && (Abs(Sin(t * 3)) < 0.32 || Abs(q - 2.6) < 0.5 * Px + 0.1) ? spruce1 : dark; } return Frac(x / 9) < 0.5 ? spruce : spruce1; } if (v < d - Max(1.6, 1.4 * Px)) return 0; double rib = Atan2(x, v + 4) / PI * 11 + 30; return (int)Floor(rib) % 2 == 0 ? w0 : w2; });
            Neck(y0 + 42, y0 + 66, 3.6, 2.9, zf - 0.8, 4.4, w0, ebony, 4.2, false); F(-3, y0 + 64, zf - 1, 3, y0 + 69, zf + 16, (x, y, z) => { double t = (z - zf) / 15; return Abs(x) < 2.6 - t * 0.6 && y > y0 + 65 - t * 2 && y < y0 + 68 - t * 1.4 ? y > y0 + 66.6 - t * 1.4 ? ebony : w0 : 0; }); for (int i = 0; i < 5; i++) foreach (int s in new[] { -1, 1 }) { double z = zf + 2.6 + i * 2.7; if (u < 0.7 && i % 2 == 1) continue; R(s * 2, y0 + 66.4 - i * 0.3, z, s * 5, y0 + 66.4 - i * 0.3, z, 0.55, 0.7, ebony, true); O(s * 5.4, y0 + 66.4 - i * 0.3, z, 0.9, w1); } Bx(-6.4, y0 + 8.6, zf - 1.2, 6.4, y0 + 10.4, zf, w2); Strings(6, 2.2, 4.4, y0 + 10, zf - 1.3, y0 + 65.6, zf - 0.9 - Px * 0.8, str, y0 + 43); if (!a.On("stand")) return; Bx(-15, 0, -7, 15, 1.8, 18, w2); Bx(-14, 1.8, -6, 14, 3, 17, w1); foreach (int s in new[] { -1, 1 }) { Bx(s * 7 - 1.3, 3, 1, s * 7 + 1.3, y0 + 2.4, 5, w2); Bx(s * 7 - 1.3, 3, -3.4, s * 7 + 1.3, y0 - 0.2, 5, w2); Bx(s * 7 - 1.3, y0 - 1.2, -3.4, s * 7 + 1.3, y0 + 2.4, -2, w2); } R(0, 3, 16, 0, y0 + 40, 12, 1.2, 1.0, w2); R(0, y0 + 40, 12, 0, y0 + 42, 3, 1.0, 1.0, w2);
        }
        static double Radius2(double[] h, double y) { for (int i = 3; i < h.Length; i += 2) if (y <= h[i]) { double t = (y - h[i - 2]) / Max(1e-6, h[i] - h[i - 2]); return h[i - 3] + (h[i - 1] - h[i - 3]) * Clamp(t, 0, 1); } return 0.1; }
        void Balalaika()
        {
            double y0 = a.On("stand") ? 6 : 0; var o = new List<double> { -20.6, y0 + 0.6, 20.6, y0 + 0.6, 21, y0 + 2.2, 3, y0 + 28.6, 2, y0 + 30, -2, y0 + 30, -3, y0 + 28.6, -21, y0 + 2.2 }; Plate(o, 0, 9, false, (x, y, z, e) => { double d = 2.6 + 6.0 * Min(1, e / 7) * (1 - (y - y0) / 44); if (z > d) return 0; if (z < Max(0.9, Px)) { double q = Sqrt(x * x + Sq(y - y0 - 14.4)); if (q < 2.0 + Px * 0.2) return dark; if (orn && q < 6.2 && q > 2.4 && Abs(Sin(Atan2(y - y0 - 14.4, x) * 4)) > 0.55) return c0; if (e < Max(1.6, 1.4 * Px)) return orn && Frac((x + y * 0.7) / Max(3.2, 3 * Px)) < 0.5 ? c0 : w2; if (orn && Abs(x) > 6 && y < y0 + 9 && y > y0 + 3 && Sq((Abs(x) - 11) / 3.2) + Sq((y - y0 - 6) / 2.2) < 1) return Sq((Abs(x) - 11) / 1.4) + Sq((y - y0 - 6) / 1.0) < 1 ? flame : c0; return spruce1; } if (z < d - Max(1.4, 1.2 * Px) && z > Max(0.9, Px) && e > 1.6) return 0; return (int)Floor(Atan2(x, z + 3) / PI * 7 + 20) % 2 == 0 ? w0 : w1; });
            Neck(y0 + 21, y0 + 62, 1.8, 1.5, -0.9, 3.2, w0, ebony, 3.6, true); F(-3, y0 + 61, -0.6, 3, y0 + 70, 2, (x, y, z) => { double t = (y - y0 - 61) / 9; return Abs(x) < (t < 0.8 ? 1.7 + 0.9 * t : 2.4 - (t - 0.8) * 6) && z < Max(1.4, Px) ? t < 0.1 ? ivory : w2 : 0; }); for (int i = 0; i < 3; i++) { int s = i == 1 ? 1 : -1; double y = y0 + 63.6 + i * 2; R(s * 2, y, 0.6, s * 3.8, y, 0.6, 0.5, 0.5, m0, true); O(s * 4.2, y, 0.6, 0.85, ivory); } Bx(-2.6, y0 + 7.2, -1.4, 2.6, y0 + 8.2, 0, w2); Strings(3, 1.0, 1.6, y0 + 1.6, -1.5, y0 + 62, -1.0 - Px * 0.8, str, y0 + 22); if (!a.On("stand")) return; Bx(-14, 0, -5, 14, 1.8, 14, w2); foreach (int s in new[] { -1, 1 }) { Bx(s * 9 - 1.2, 1.8, -3, s * 9 + 1.2, y0 + 0.8, 11, w1); Bx(s * 9 - 1.2, y0 + 0.4, -3, s * 9 + 1.2, y0 + 2.6, -1.6, w1); } R(0, 1.8, 12, 0, y0 + 24, 8, 1.0, 0.9, w1);
        }

        void Accordion()
        {
            bool open = a.On("open"); double bw = open ? 15 : 7, H = 38, hz = 9; double fan = open ? 0.028 : 0; byte b0 = c0, b1 = c2, pearl = g.C(0xefe6d8);
            // the bellows bend a little: every fold is a slice that turns with x
            int folds = open ? 11 : 9; F(-bw - 1, 0, -hz - 1, bw + 1, H + 6, hz + 1, (x, y, z) => { if (Abs(x) > bw) return 0; double lift = fan * (bw * bw - x * x), yy = y - lift - 1.4; double f = Abs(Frac((x + bw) / (2 * bw) * folds) - 0.5) * 2; double inset = f * 1.6; if (yy < inset || yy > H - 3 - inset || Abs(z) > hz - 0.8 - inset) return 0; bool edge = f < 0.40; bool corner = yy < 3.4 + inset || yy > H - 6.4 - inset; return yy > 4 && yy < H - 7 && Abs(z) < hz - 4 - inset ? 0 : edge ? corner ? m0 : b0 : b1; });
            foreach (int s in new[] { -1, 1 }) { double x0 = s > 0 ? bw : -bw - 12; F(x0, 0, -hz, x0 + 12, H, hz, (x, y, z) => { double ax = Abs(x) - bw; double cut = Max(0, Abs(z) - hz + 2) + Max(0, y - H + 2.6) + Max(0, 2.6 - y); if (cut > 2.6) return 0; if (ax < Max(1.1, Px)) return m0; if (z < -hz + Max(1, Px) && orn) { double q = Inlay(x - s * (bw + 6.4), 0, 1, 1); double px = ax - 6.2, py = y - H / 2; if (Abs(px) > 4.6 || Abs(py) > H / 2 - 2.6) return w1; double r = Sqrt(px * px + Sq(Abs(py) - 8.6)); return r < 3.4 ? r < 1.3 ? flame : Abs(Sin(Atan2(Abs(py) - 8.6, px) * 3)) > 0.4 ? pearl : m0 : Abs(px * 0.8 - 2.2 * Sin(py * 0.55)) < Max(0.5, 0.55 * Px) ? m0 : w0; } return ax > 11 ? w1 : w0; }); }
            // right hand: a fretboard with buttons; left hand: rows of buttons and the strap
            double fx = -bw - 12; Bx(fx - 5, 3, -hz + 1, fx, H - 3, -hz + 6, w2); for (int r = 0; r < 2; r++) for (double y = 5.4; y < H - 5; y += Max(2.7, 2.01 * Px)) O(fx - 1.4 - r * Max(2.2, 2.01 * Px), y + r * 1.2, -hz + 0.6, 0.85, r == 0 ? pearl : m1); double lx = bw + 12; for (int r = 0; r < 3; r++) for (double y = 6; y < H - 6; y += Max(2.7, 2.01 * Px)) O(lx + 0.4, y, -hz + 4 + r * Max(2.6, 2.01 * Px), 0.8, r == 1 ? c0 : pearl); foreach (var (x, y0, y1) in new[] { (lx + 3.6, 3.0, H - 3.0) }) { R(lx, y0, hz - 3, x, y0 + 5, hz - 3, 1.0, 1.0, w2); R(x, y0 + 5, hz - 3, x, y1 - 5, hz - 3, 1.0, 1.0, w2, true); R(x, y1 - 5, hz - 3, lx, y1, hz - 3, 1.0, 1.0, w2); }
            if (a.Text("text").Trim().Length > 0) { Bx(-Max(bw, 13), H * 0.42, -hz - 0.6, Max(bw, 13), H * 0.42 + 11, -hz + 1.4, m0); Bx(-Max(bw, 13) + 1, H * 0.42 + 1, -hz - 0.7, Max(bw, 13) - 1, H * 0.42 + 10, -hz + 0.4, w2); Words(a.Text("text"), 0, H * 0.42 + 8.4, -hz - 0.7, Max(bw, 13) * 1.8, 7, m1); } if (!a.On("stand")) return; Bx(-bw - 15, -3.4, -hz - 2, bw + 15, -1.2, hz + 2, w2); Bx(-bw - 13.4, -1.2, -hz - 0.8, bw + 13.4, 0, hz + 0.8, w1); Bx(-bw, 0, -hz + 2, bw, 1.6, hz - 2, w1);
        }

        // a drum with an upright axis
        void Drum(double x, double y, double z, double r, double h) => F(x - r - 1, y, z - r - 1, x + r + 1, y + h, z + r + 1, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(pz - z)), v = (py - y) / h, t = Atan2(pz - z, px - x); if (py > y + h - Max(1.2, Px)) return q < r - Max(0.6, 0.7 * Px) ? ivory : q < r + 0.8 ? m1 : 0; if (py < y + Max(1.6, Px)) return q < r + 0.8 ? m1 : 0; bool lug = Frac(t / (2 * PI) * 6 + 0.04) < 0.07 && v > 0.3 && v < 0.7; return q < r ? q > r - Max(1.6, 1.4 * Px) ? lug ? m1 : py > y + h * 0.5 - Px * 0.5 && py < y + h * 0.5 + Px * 0.5 ? c2 : c0 : 0 : lug && q < r + 1.2 ? m1 : 0; });
        void Tripod(double x, double z, double top, double r) { R(x, 0.6, z, x, top, z, 1.0, 1.0, m2, true); for (int i = 0; i < 3; i++) { double t = i * 2 * PI / 3 + 0.5; R(x, r * 0.8, z, x + Cos(t) * r, 0.6, z + Sin(t) * r, 0.9, 0.9, m2); } }
        void Cymbal(double x, double y, double z, double r, double tilt) => F(x - r, y - 6, z - r, x + r, y + 8, z + r, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(pz - z)); if (q > r) return 0; double s = y + (pz - z) * tilt + Max(0, 1 - q / (r * 0.24)) * 3 - q / r * 1.0; return Abs(py - s) < Max(0.8, 0.62 * Px) + Abs(tilt) * 0.5 * Px ? q < r * 0.24 ? m1 : Abs(q / r - 0.62) < 0.5 * Px / r + 0.02 ? m2 : q > r - Px ? m1 : m0 : 0; });
        void Drums()
        {
            Cylinder(0, 30, 0, 42, 29, (q, t, x, z) => { bool hoop = z < Max(4, Px) || z > 42 - Max(4, Px); if (z > Px * 0.9 && z < Px * 2.0 || z > 38 && z < 40) return q < 27 ? ivory : c1; if (hoop) return q > 26.5 ? c1 : 0; bool lug = Frac(t / (2 * PI) * 8 + 0.03) < 0.05 && Abs(z - 21) < 14; return q > 26 - 0.5 * Px && q < 28 ? lug ? m1 : c0 : q >= 28 && lug ? m1 : 0; }); if (a.Text("text").Trim().Length > 0) Words(a.Text("text"), 0, 35, Px * 0.9, 44, 12, ebony); else if (orn) F(-13, 17, 0, 13, 43, Px * 1.9, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 30)), t = (Atan2(x, y - 30) / (2 * PI) * 5 + 10.5) % 1 - 0.5; return q < 13 * (0.42 + 0.58 * Sq(1 - Abs(t) * 2)) && z > Px * 0.9 ? c0 : 0; }); foreach (int s in new[] { -1, 1 }) { R(s * 24, 16, 8, s * 36, 0.6, 2, 0.9, 0.9, m1); R(s * 14, 56, 20, s * 14, 64, 20, 1, 1, m1, true); Drum(s * 16, 62, 20, 14.4, 17); } R(-16, 58, 20, 16, 58, 20, 1.0, 1.0, m1, true);
            Drum(-52, 14, 46, 19, 32); for (int i = 0; i < 3; i++) { double t = i * 2 * PI / 3 + 0.4; R(-52 + Cos(t) * 20, 0, 46 + Sin(t) * 20, -52 + Cos(t) * 20, 26, 46 + Sin(t) * 20, 0.8, 0.8, m1, true); } Tripod(44, 48, 44, 13); Drum(44, 44, 48, 16, 11); Tripod(68, 34, 76, 13); Cymbal(68, 71, 34, 15, 0); Cymbal(68, 74.6, 34, 15, 0); Tripod(46, 10, 108, 15); Cymbal(46, 106, 10, 20, 0.22); Tripod(-46, 6, 104, 15); Cymbal(-46, 102, 6, 23, 0.22);
            if (a.On("seat")) { Tripod(0, 84, 40, 14); L(0, 84, new[] { 40, 14.0, 42, 15.6, 46, 15.6, 48, 14 }, c0, 0, (y, t) => y < 42 ? m2 : ebony); } if (a.On("extra")) foreach (int s in new[] { -1, 1 }) R(44 + s * 4 - 10, 55.8, 36, 44 + s * 3 + 6, 55.8, 60, 0.8, 0.6, spruce1, true);
        }

        void Taiko()
        {
            double y = 62, L0 = 82; F(-46, y - 46, 0, 46, y + 46, L0, (x, py, z) => { double q = Sqrt(x * x + Sq(py - y)), v = (z - L0 / 2) / (L0 / 2), r = 35.6 + 8.4 * (1 - v * v), t = Atan2(py - y, x); if (q > r) return 0; double end = Min(z, L0 - z); if (end < Max(1.6, Px)) { if (q > 34.6) return cream; double front = q / 34.6; if (!orn) return ivory; double an = (t / (2 * PI) * 3 + 3 + front * 0.62) % 1; return front < 0.62 && front > 0.08 && an < 0.62 * (1 - Pow(front / 0.62, 5)) + 0.0 ? ebony : ivory; } if (end < 8) { bool stud = Abs(end - 5) < Max(1.2, 0.62 * Px) && Frac(t / (2 * PI) * 30) < 0.5; return q > r - Max(2.4, 1.6 * Px) ? stud ? dark : cream : 0; } if (q < r - Max(3, 1.6 * Px)) return 0; double f = Frac(t / (2 * PI) * 16); return f < 0.08 ? w2 : (int)Floor(t / (2 * PI) * 16 + 32) % 2 == 0 ? w0 : w1; });
            foreach (int s in new[] { -1, 1 }) { O(s * 44, y + 4, L0 / 2, 3, m0); F(s > 0 ? 42 : -52, y - 10, L0 / 2 - 8, s > 0 ? 52 : -42, y + 6, L0 / 2 + 8, (x, py, z) => { double q = Sqrt(Sq(py - y + 2) + Sq(z - L0 / 2)); return Abs(q - 5.6) < Max(1.2, 0.7 * Px) && Abs(Abs(x) - 46.4) < Max(1.2, 0.6 * Px) ? m0 : 0; }); }
            foreach (double z in new[] { 14.0, L0 - 14 }) { F(-48, 6, z - 4, 48, y, z + 4, (x, py, pz) => { double q = Sqrt(x * x + Sq(py - y)), ax = Abs(x); double edge = 30 + 14 * Sq((py - 30) / 32); return q > 41.4 && ax < edge && ax > (py < 14 ? 0 : 6) && (py < 26 || ax > edge - 11) && py < y - 13 ? Abs(pz - z) > 3 && u > 0.7 ? c1 : c0 : 0; }); } foreach (int s in new[] { -1, 1 }) { Bx(s * 36 - 6, 0, 2, s * 36 + 6, 7, L0 - 2, c0); Bx(s * 36 - 7, 0, 0, s * 36 + 7, 5, 8, c1); Bx(s * 36 - 7, 0, L0 - 8, s * 36 + 7, 5, L0, c1); } Bx(-36, 8, L0 / 2 - 3, 36, 13, L0 / 2 + 3, c0); Bx(-3, 8, 12, 3, 13, L0 - 12, c0); if (a.On("extra")) foreach (int s in new[] { -1, 1 }) { R(s * 5, y + 45.4, 24, s * 9, y + 45.4, 60, 1.6, 2.0, spruce1, true); } if (a.On("stand") && false) Bx(-48, -3, -4, 48, 0, L0 + 4, w2);
        }

        void GongFrame()
        {
            bool name = a.Text("text").Trim().Length > 0; double y = name ? 61.5 : 66, r = name ? 40 : 42; foreach (int s in new[] { -1, 1 }) { Bx(s * 56 - 3.4, 6, -3.4, s * 56 + 3.4, 125.6, 3.4, w0); Bx(s * 56 - 5, 0, -26, s * 56 + 5, 7, 26, w2); Bx(s * 56 - 4, 7, -12, s * 56 + 4, 13, 12, w0); foreach (int t in new[] { -1, 1 }) for (int i = 0; i < 4; i++) Bx(s * 56 - 2.6, 13 + i * 5, t > 0 ? 2 : -12 + i * 2.6, s * 56 + 2.6, 18 + i * 5, t > 0 ? 12 - i * 2.6 : -2, w0); Bx(s * 56 - 4.4, 100, -4.4, s * 56 + 4.4, 104, 4.4, m0); } Bx(-56, 12, -3, 56, 19, 3, w0); Bx(-56, 16, -3.6, 56, 18, 3.6, w1); F(-76, 118, -5 - Px, 76, 136 + Px, 5 + Px, (x, py, z) => { double lift = Pow(Abs(x) / 76, 3) * 9; return py > 119 + lift && py < 119 + lift + Max(7, Px * 1.01) && Abs(z) < Max(4 - (py > 124 + lift ? 0 : 0.8), Px * 0.51) ? py > 124.4 + lift - Px * 0.4 ? c1 : c0 : 0; }); foreach (int s in new[] { -1, 1 }) O(s * 75, 131, 0, 2.6, m0);
            bool thin = Px > 2.6; double front = thin ? -Px : -1.4, rear = thin ? 0 : 1.4; /* never thinner than a voxel */ F(-r - 1, y - r - 1, -6 - Px, r + 1, y + r + 1, 4, (x, py, z) => { double q = Sqrt(x * x + Sq(py - y)); if (q > r) return 0; double boss = q < 11 ? 3.4 * Sqrt(1 - Sq(q / 11)) : 0; double rim = q > r - 4 ? 1.8 : 0; if (z < front - boss - rim * 0.2 || z > rear + rim) return 0; double t = Atan2(py - y, x); if (q < 11) return q < 5 ? m1 : m0; if (Abs(q - 14) < 0.5 * Px + 0.4 || Abs(q - 31) < 0.5 * Px + 0.4) return m2; if (orn && q > 17 && q < 29) { double n = Frac(t / (2 * PI) * 8), v = (q - 17) / 12; bool cloud = Abs(v - 0.5 - 0.32 * Sin(n * 2 * PI)) < 0.12 + 0.35 * Px / 12 || Sq((n - 0.5) * 5) + Sq((v - 0.5) * 3) < 0.4; return cloud ? m2 : m0; } return q > r - 4 ? m1 : m0; });
            foreach (int s in new[] { -1, 1 }) { R(s * 22, y + 34, 0, s * 24, 120, 0, 1.2, 1.2, orn ? c1 : felt); O(s * 24, 116, 0, 2.6, m0); } if (a.On("extra")) { R(64, 30, -6, 62, 76, -5, 1.2, 1.2, w1); L(64, -6, new[] { 24, 3.0, 25, 4.8, 32, 4.8, 33, 3 }, felt); R(60, 76, -5, 60, 76, 0, 1.0, 1.0, m0, true); } if (a.Text("text").Trim().Length > 0) { Bx(-30, 104, -2, 30, 116, 2, w2); Words(a.Text("text"), 0, 113, -2.6, 54, 8, m1); Bx(-26, 115, -1, -24, 121, 1, m0); Bx(24, 115, -1, 26, 121, 1, m0); }
        }

        void Gramophone()
        {
            Bx(-21, 0, -21, 21, 3, 21, w2); Bx(-19, 3, -19, 19, 17, 19, w0); Bx(-21, 17, -21, 21, 20, 21, w1); if (orn) foreach (int s in new[] { 0, 1, 2, 3 }) { var gg = g.At(0, 0, 0, s); int z = I(-19 * u) - (s == 1 || s == 2 ? 0 : 0); for (int x = I(-15 * u); x < I(15 * u); x++) for (int y = I(5.4 * u); y < I(15 * u); y++) { double px = (x + 0.5) / u, py = (y + 0.5) / u - 10.2, e = Min(15 - Abs(px), 4.8 - Abs(py)); int c = e < Px * 1.05 ? w1 : Inlay(px, py, 13, 3.8); if (c != 0) gg.Set(x, y, z, (byte)c); } }
            foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) O(s * 18, 0.6, t * 18, 2.4, m0); L(0, -2, new[] { 20, 15.0, 21.4, 15, 21.5, 14.6, 23, 14.6 }, m0, 0, (y, t) => y < 21.6 ? m2 : ebony); byte lab = c0; F(-14.6, 21, -17, 14.6, 25, 13, (x, y, z) => { double q = Sqrt(x * x + Sq(z + 2)); if (y < 22 || q > 14.4 || y > 22 + Max(1, Px)) return y < 26 && q < Max(0.8, 0.7 * Px) ? m1 : 0; return q < Max(0.8, 0.7 * Px) ? m1 : q < 4.6 ? lab : Frac(q / Max(2.6, 2 * Px)) < 0.5 ? ebony : g.C(0x3d3b43); });
            R(18, 11, 0, 26, 11, 0, 1.0, 1.0, m0, true); R(26, 11, 0, 26, 5, 5, 1.0, 1.0, m0); R(26, 5, 5, 30, 5, 5, 1.6, 1.6, w2, true); // crank
            // the neck rises behind the box and the bell opens to the front
            R(0, 24, 18, 0, 34, 20, 2.4, 2.2, m2, true); R(0, 20, 18, 0, 25, 18, 3.4, 3.0, m0, true); R(0, 26, 17, -3, 27.4, 5, 1.6, 1.4, m1); R(-3, 27.4, 5, -5, 26, -7, 1.4, 1.4, m1); Cyl(-5, 24.6, -9, 3.0, m1); double bx = 0, by = 50, bz = 14, dy = 0.42, dz = -0.9075; R(0, 34, 20, 0, 43, 20, 2.3, 2.6, m0, true); R(0, 43, 20, bx, by, bz, 2.8, 3.8, m0); double len = 36, R1 = 27; F(-32, 28, -36, 32, 92, 22, (x, y, z) => { double sx = x - bx, sy = y - by, sz = z - bz, s = sy * dy + sz * dz; if (s < -2 || s > len + 4) return 0; double ry = sy - s * dy, rz = sz - s * dz, q = Sqrt(sx * sx + ry * ry + rz * rz), t = Atan2(ry * 0.9 + rz * 0.42, sx) / (2 * PI) * 9; double k = Clamp(s / len, 0, 1.2), r = 3.6 + (R1 - 3.6) * Pow(k, 2.0) , slope = (R1 - 3.6) * 2.0 * k / len; double pet = Abs(Frac(t) - 0.5) * 2; if (s > len - 3.4 * pet * pet) return 0; double th = Max(1.0, 1.05 * Px) * Sqrt(1 + slope * slope) * 0.62; if (Abs(q - r) > th) return 0; return s > len - 3.4 * pet * pet - Max(1.4, 1.3 * Px) ? m1 : pet > 0.80 ? m2 : orn && a["accent"] != 0 ? q > r ? c0 : c1 : m0; });
            if (a.On("stand")) { Bx(-26, -5, -26, 26, -3, 26, w2); Bx(-24, -3, -24, 24, 0, 24, w0); }
        }
        void Cyl(double x, double y, double z, double r, byte c) => L(x, z, new[] { y - 1.4, r, y + 1.6, r }, c);

        void Jukebox()
        {
            byte ye = g.C(0xffd34d), or = g.C(0xf79a2e), pi = g.C(0xf06a4a), wn = g.C(0x2a1f2c), glass = g.C(0x8fd0d8), lit = g.C(0xfff0b8); double D = 50; double W = 40, cy = 104; double Arch(double x, double y, double w) => y < cy ? w - Abs(x) : w - Sqrt(x * x + Sq(y - cy));
            F(-W, 0, 0, W, cy + W, D, (x, y, z) => { double e = Arch(x, y, W); if (e < 0) return 0; double cut = Max(0, 3 - z) + Max(0, 3 - (D - z)); if (e < cut * 0.7) return 0; if (z < 14) { if (y < 10) return z < 2 && y > 7 ? m1 : w2; double band = e / Max(1, 1); if (z < 4 && e > 3 && e < 10) { double al = y < cy ? y : cy + Atan2(y - cy, Abs(x)) / (PI / 2) * 55; int part = (int)Floor(al / 17); byte b = part % 3 == 0 ? c0 : part % 3 == 1 ? or : ye; bool bub = Hash(I(x * u * 0.7), I(y * u * 0.7), 3) > 0.86; return bub ? lit : e < 4.4 || e > 8.6 ? b : e < 7 ? c1 : b; } if (e >= 10 && e < 10 + Max(1.6, 1.1 * Px) && z < 5) return m1; if (e >= 10 && z < 8) return 0; } if (e < 3 || z > 8) return e < Max(1.6, 1.1 * Px) && z < 6 ? w1 : z > 14 && z < D - 4 && e > 4 && y > 4 ? 0 : w0; return w0; });
            // record chamber behind the glass
            F(-29, 84, 3, 29, cy + 29, 9, (x, y, z) => { double e = Arch(x, y, 40); if (e < 11.4) return 0; return z > 7 ? wn : 0; }); if (a.Text("text").Trim().Length > 0) Words(a.Text("text"), 0, 99, 6.4, 54, 12, lit); else for (int i = 0; i < 9; i++) { double x = -20 + i * 5; Bx(x - Max(0.8, 0.5 * Px), 90, 5, x + Max(0.8, 0.5 * Px), 100 + (i % 2) * 2, 8, i % 3 == 0 ? ye : i % 3 == 1 ? c0 : ivory); } Cylinder(0, 116, 5.4, 5.4 + Max(1.4, Px), 13.4, (q, t, x, z) => q < 1.2 ? m1 : q < 4.6 ? c0 : Frac(q / Max(3, 2 * Px)) < 0.5 ? ebony : g.C(0x3d3b43)); R(16, 128, 5.4, 9, 112, 4.6, 1.2, 1.0, m1); Bx(-29, 81, 1, 29, 85, 9, m1);
            // titles and buttons
            F(-29, 58, 1.4, 29, 81, 9, (x, y, z) => { if (z > 4 + (y - 58) * 0.10) return y > 0 ? w1 : 0; if (z < 2 + (y - 58) * 0.10) return 0; double row = (y - 60) / Max(3.4, 3 * Px); if (y < 60 || y > 79.4 || Abs(x) > 27) return m0; if (Abs(x) < Max(0.8, 0.5 * Px)) return m1; double f = Frac(row); return f < 0.34 ? c0 : f < 0.44 ? cream : Frac(x / 9 + row * 0.13) < 0.12 && u > 0.8 ? cream : ivory; }); Bx(-29, 52, -0.6, 29, 58, 9, m0); for (double x = -26; x < 27; x += Max(4, 2.01 * Px)) Bx(x, 54, -1.6, x + Max(1.8, Px), 56, -0.4, (int)((x + 26) / Max(4, 2.01 * Px)) % 2 == 0 ? ivory : c0);
            // grille
            F(-29, 11, 3, 29, 52, 9, (x, y, z) => { double e = Arch(x, y, 40); if (e < 11.2) return 0; double q = Sqrt(x * x + Sq(y - 14)), t = Atan2(y - 14, x) / PI * 9; if (z > 6.4) return y < 60 ? wn : 0; if (z < 5) return q > 30 && q < 30 + Max(2, 1.1 * Px) || Abs(x) < Max(1.4, 0.6 * Px) ? m1 : q < 30 && Frac(t) < 0.24 ? m1 : q < 9 ? m0 : 0; return q < 30 ? (int)Floor(t) % 2 == 0 ? or : c0 : Frac(x / Max(5, 2.01 * Px)) < 0.5 ? c1 : c0; }); Bx(-W - 1, 0, -1, W + 1, 5, D, w2); L(0, 4, new[] { cy + 34, 1.0, cy + 36, 6.0, cy + 42, 6.4, cy + 45, 3 }, m1); if (a.On("extra")) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) O(s * 34.6, 26 + i * 22, 0, 2.2, m1);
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
    // ---- things built by hand, voxel by voxel ----
    /// <summary>
    /// A thing as a person builds it in life size: 16 voxels are a metre, a table is 16 high, the player 32. Draw() takes a list of parts "x y z w h d c" with ";"
    /// between them: the corner (low, front) and the size in voxels, then a letter of the colour (0 cuts out). Before x may stand the shape: o ball, d dome, b bowl,
    /// i upright bar, x and z bars lying along these axes, c cone, n and u bars that get narrow above or below, a and j gables with the ridge along x or z,
    /// s a slope that rises to the back, r, e and f rings seen from the front, the side and above, l a line to the point w h d,
    /// g paints every second of 12 gores (seen from above) of what is already there.
    /// After the colour: m the same on the other side, k the same at the back, q in all four corners, p only paints what is already there,
    /// and ">x,y,z*n": n times, each moved by x, y, z.
    /// "!x y z deep face rows" is a picture of letters, see Picture(). "{a~b~c}" takes one of them by the variant, the colour * is any bright one,
    /// a part that starts with + is left out when bare is set.
    /// </summary>
    sealed class Hand
    {
        public readonly Pen g; public readonly double u;
        readonly Dictionary<char, byte> ink;
        /// <summary>How much wider everything is drawn than it is written.</summary>
        public double wide = 1;
        /// <summary>What the variant picks, and whether the loose things (parts with +) are left out.</summary>
        public int seed = 1; public bool bare;
        // wood, stone, metal, cloth: the common colours; digits and other signs are given by the generator
        const string Letters = "wWlkKgGsShHrRoOyYeEtTbBcCvVpPfFnNaAzZ";
        static readonly int[] Rgb = { 0x9a6a3f, 0x5f3d26, 0xc99a62, 0x26262a, 0x484a50, 0x8d9096, 0xc3c6ca, 0xaab1b9, 0x6d747d, 0xf2efe8, 0xe6d7b4, 0xb5342e, 0x7d221f, 0xdb7a2b, 0xb06a43, 0xe9c03f, 0xcf9f35,
            0x5c9440, 0x35602f, 0x2f8f8c, 0x1e5a5c, 0x2f62a8, 0x24365f, 0xa9d3df, 0x6fa9c4, 0x7a4b9a, 0x4a2d63, 0xe59aa8, 0xc25576, 0xe7b994, 0xb98261, 0x7a5232, 0x4a3020, 0x94b85a, 0x6f8238, 0xffe9a0, 0xffb347 };
        public Hand(Pen g, double u = 1) { this.g = g; this.u = u; ink = new Dictionary<char, byte>(); }
        Hand(Hand h, Pen p) { g = p; u = h.u; wide = h.wide; ink = h.ink; seed = h.seed; bare = h.bare; }
        public Hand(Hand h, double u) { g = h.g; this.u = u; ink = h.ink; seed = h.seed; bare = h.bare; }
        /// <summary>The same hand at another place (in voxels of life size), turned like a pen.</summary>
        public Hand At(double x, double y, double z, int turn = 0, bool flip = false) => new Hand(this, g.At(I(x * u * wide), I(y * u), I(z * u), turn, flip));
        public Hand Set(char c, int rgb) { ink[c] = g.C(rgb); return this; }
        /// <summary>A colour with its light and dark shades: Set3('1', '2', '3', rgb).</summary>
        public Hand Set3(char c, char light, char dark, int rgb) => Set(c, rgb).Set(light, Tint(rgb, 1.17)).Set(dark, Tint(rgb, 0.76));
        public byte C(char c)
        {
            if (c == '0' || c == '.') return 0;
            if (!ink.TryGetValue(c, out byte b)) { int i = Letters.IndexOf(c); ink[c] = b = g.C(i < 0 ? 0xff00ff : Rgb[i]); }
            return b;
        }
        static int I(double v) => (int)Floor(v + 0.5);
        static double N(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        /// <summary>The thing is w wide and d deep; its middle stands at the zero of the pen (with corner: its corner does).</summary>
        public void Draw(double w, double d, string parts, bool corner = false)
        {
            double v = u * wide; int W = I(w * v), D = I(d * u), ox = corner ? 0 : -(W / 2), oz = corner ? 0 : -(D / 2), lot = 0;
            for (int e; (e = parts.IndexOf('}')) > 0;)
            {
                int b = parts.LastIndexOf('{', e); var some = parts.Substring(b + 1, e - b - 1).Split('~');
                parts = parts.Substring(0, b) + some[(int)(Dice(lot++, 11) * some.Length)] + parts.Substring(e + 1);
            }
            // a part that empties what is under the ground: nothing of this thing is drawn there (a floor under it stays whole)
            int least = g.Least[0]; foreach (string s in parts.Split(';')) { var q = s.Trim().Split(' '); if (q.Length == 7 && q[6][0] == '0' && s.Trim()[0] != '!' && N(q[1]) < 0 && N(q[1]) + N(q[4]) <= 0) g.Least[0] = Max(least, g.Level); }
            foreach (string s in parts.Split(';'))
            {
                string t = s.Trim(); lot++; if (t.Length == 0) continue;
                if (t[0] == '+') { if (bare) continue; t = t.Substring(1); }
                char shape = t[0] == '!' || char.IsLetter(t[0]) ? t[0] : ' '; if (shape != ' ') t = t.Substring(1);
                var q = t.Split(' '); double x = N(q[0]), y = N(q[1]), z = N(q[2]);
                if (shape == '!') { Picture(x, y, z, N(q[3]), q[5], (int)N(q[4]), ox, oz); continue; }
                double a = N(q[3]), b = N(q[4]), c = N(q[5]), dx = 0, dy = 0, dz = 0; int times = 1, more = q[6].IndexOf('>'); string mark = more < 0 ? q[6] : q[6].Substring(0, more);
                if (more > 0) { var r = q[6].Substring(more + 1).Split('*'); var p = r[0].Split(','); dx = N(p[0]); dy = N(p[1]); dz = N(p[2]); times = (int)N(r[1]); }
                bool m = mark.IndexOf('m', 1) > 0 || mark.IndexOf('q', 1) > 0, back = mark.IndexOf('k', 1) > 0 || mark.IndexOf('q', 1) > 0, paint = shape == 'g' || mark.IndexOf('p', 1) > 0;
                for (int n = 0; n < times; n++, x += dx, y += dy, z += dz)
                {
                    byte k = mark[0] == '*' ? C(Bright[(int)(Dice(lot * 31 + n, 7) * Bright.Length)]) : C(mark[0]);
                    for (int i = 0; i < (m ? 2 : 1); i++) for (int j = 0; j < (back ? 2 : 1); j++)
                        {
                            if (shape == 'l') { Bar(x, y, z, a + n * dx, b + n * dy, c + n * dz, k, i > 0, j > 0, W, D, ox, oz); continue; }
                            int x0 = I(x * v), y0 = I(y * u), z0 = I(z * u), x1 = Max(x0 + 1, I((x + a) * v)), y1 = Max(y0 + 1, I((y + b) * u)), z1 = Max(z0 + 1, I((z + c) * u));
                            if (i > 0) { int e = W - x1; x1 = W - x0; x0 = e; }
                            if (j > 0) { int e = D - z1; z1 = D - z0; z0 = e; }
                            Part(shape, x0 + ox, y0, z0 + oz, x1 + ox, y1, z1 + oz, k, paint);
                        }
                }
            }
            g.Least[0] = least;
        }
        const string Bright = "rRoOyYeEtTbBvVpPhH";
        double Dice(int i, int salt) { uint n = (uint)(i * 374761393 + seed * 668265263 + salt * 2147483629); n = (n ^ n >> 13) * 1274126177u; n ^= n >> 16; n *= 2246822519u; n ^= n >> 13; return (n & 0xffffff) / 16777216.0; }
        void Bar(double x, double y, double z, double a, double b, double c, byte k, bool m, bool back, int W, int D, int ox, int oz)
        {
            double X(double v) => (m ? W - (v + 0.5) * u * wide : (v + 0.5) * u * wide) + ox; double Z(double v) => (back ? D - (v + 0.5) * u : (v + 0.5) * u) + oz;
            Rod(g, X(x), (y + 0.5) * u, Z(z), X(a), (b + 0.5) * u, Z(c), 0.5 * u, 0.5 * u, k);
        }
        void Part(char shape, int x0, int y0, int z0, int x1, int y1, int z1, byte c, bool paint)
        {
            if (shape == ' ' && !paint) { g.Box(x0, y0, z0, x1, y1, z1, c); return; }
            double cx = (x0 + x1) / 2.0, cy = (y0 + y1) / 2.0, cz = (z0 + z1) / 2.0, rx = (x1 - x0) / 2.0, ry = (y1 - y0) / 2.0, rz = (z1 - z0) / 2.0, h = y1 - y0, wall = Max(1, u) + 0.01;
            int put = c == 0 ? -1 : c;
            bool Round2(double p, double q, double r, double s) => r > 0 && s > 0 && Sq(p / r) + Sq(q / s) <= 1;
            bool Ring(double p, double q, double r, double s) => Round2(p, q, r, s) && !Round2(p, q, r - wall, s - wall);
            g.Fill(x0, y0, z0, x1, y1, z1, (x, y, z) =>
            {
                double p = x - cx, q = y - cy, r = z - cz, t = (y - y0) / h; bool on;
                switch (shape)
                {
                    case 'o': on = Sq(p / rx) + Sq(q / ry) + Sq(r / rz) <= 1; break;
                    case 'd': on = Sq(p / rx) + Sq((y - y0) / h) + Sq(r / rz) <= 1; break;
                    case 'b': on = Sq(p / rx) + Sq((y1 - y) / h) + Sq(r / rz) <= 1; break;
                    case 'i': on = Round2(p, r, rx, rz); break;
                    case 'x': on = Round2(q, r, ry, rz); break;
                    case 'z': on = Round2(p, q, rx, ry); break;
                    case 'c': on = Round2(p, r, Max(0.75, rx * (1 - t)), Max(0.75, rz * (1 - t))); break;
                    case 'n': on = Round2(p, r, Max(0.75, rx * (1 - 0.4 * t)), Max(0.75, rz * (1 - 0.4 * t))); break;
                    case 'u': on = Round2(p, r, Max(0.75, rx * (0.6 + 0.4 * t)), Max(0.75, rz * (0.6 + 0.4 * t))); break;
                    case 'a': on = Abs(r) <= Max(0.5 + (z1 - z0 & 1) * 0.5, rz * (1 - t) + 0.25); break;
                    case 'j': on = Abs(p) <= Max(0.5 + (x1 - x0 & 1) * 0.5, rx * (1 - t) + 0.25); break;
                    case 's': on = (z - z0) / (z1 - z0) >= t - 0.5 / h; break;
                    case 'r': on = Ring(p, q, rx, ry); break;
                    case 'e': on = Ring(r, q, rz, ry); break;
                    case 'f': on = Ring(p, r, rx, rz); break;
                    case 'g': on = ((int)Floor(Atan2(p, -r) / PI * 6 + 12.5) & 1) == 0; break;
                    default: on = true; break;
                }
                return on && (!paint || g.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) != 0) ? put : 0;
            });
        }
        /// <summary>
        /// A picture of letters, rows from the top with "/" between them, "." is empty. face 0: seen from the front (the first letter is on the left of the
        /// viewer), 1: lying, the last row in front, 2: seen from the side, the first letter in front. x, y, z – its low corner, deep – how thick it is.
        /// Bigger sizes get smooth slants instead of big squares.
        /// </summary>
        public void Picture(double x, double y, double z, double deep, string rows, int face = 0, int dx = 0, int dz = 0)
        {
            var r = rows.Split('/'); int h = r.Length, w = 0; foreach (var s in r) w = Max(w, s.Length);
            var m = new char[w, h]; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) m[i, h - 1 - j] = i < r[j].Length ? r[j][i] : '.';
            int k = 1; if (u > 1.3) for (; k < 8 && k < u; k *= 2) m = Twice(m);
            int W = Max(1, I(w * u)), H = Max(1, I(h * u)), T = Max(1, I(deep * u)), ox = I(x * u) + dx, oy = I(y * u), oz = I(z * u) + dz;
            for (int i = 0; i < W; i++) for (int j = 0; j < H; j++)
                {
                    char ch = m[Min(w * k - 1, (int)((i + 0.5) * w * k / W)), Min(h * k - 1, (int)((j + 0.5) * h * k / H))]; if (ch == '.' || ch == ' ') continue; byte c = C(ch);
                    if (face == 0) g.Box(ox + W - 1 - i, oy + j, oz, ox + W - i, oy + j + 1, oz + T, c); else if (face == 1) g.Box(ox + W - 1 - i, oy, oz + j, ox + W - i, oy + T, oz + j + 1, c); else g.Box(ox, oy + j, oz + i, ox + T, oy + j + 1, oz + i + 1, c);
                }
        }
        /// <summary>A small clock face, n voxels wide, its low corner at x, y and its front at z, with a rim round it.</summary>
        public void Dial(double x, double y, double z, int n, char rim, char face, char hand, double hour = 10, double minute = 10)
        {
            int N = Max(3, I(n * u)), ox = I(x * u), oy = I(y * u), oz = I(z * u); double c = N / 2.0;
            for (int i = -1; i <= N; i++) for (int j = -1; j <= N; j++)
                {
                    double q = Sqrt(Sq(i + 0.5 - c) + Sq(j + 0.5 - c)); bool inside = i >= 0 && j >= 0 && i < N && j < N, corner = (i < 0 || i >= N) && (j < 0 || j >= N);
                    if (N > 4 ? q <= c + 0.05 : inside) g.Set(ox + i, oy + j, oz, C(face)); else if (N > 4 ? q <= c + 1.05 : !corner) g.Set(ox + i, oy + j, oz, C(rim));
                }
            void Pointer(double turn, double len) { if (N < 8) turn = Round(turn / PI * 4) * PI / 4; for (double t = 0.4; t < len; t += 0.4) g.Set(ox + (int)Floor(c - Sin(turn) * t), oy + (int)Floor(c + Cos(turn) * t), oz, C(hand)); }
            Pointer((hour % 12 + minute / 60) / 12 * 2 * PI, Max(1.2, c * 0.62)); Pointer(minute / 60 * 2 * PI, c * 0.95);
        }
        // twice as big, slants stay slants
        public static char[,] Twice(char[,] m)
        {
            int w = m.GetLength(0), h = m.GetLength(1); var o = new char[w * 2, h * 2]; char At(int i, int j) => i < 0 || j < 0 || i >= w || j >= h ? '.' : m[i, j];
            for (int i = 0; i < w; i++) for (int j = 0; j < h; j++)
                {
                    char p = m[i, j], a = At(i, j + 1), b = At(i + 1, j), c = At(i - 1, j), d = At(i, j - 1);
                    o[2 * i, 2 * j + 1] = c == a && c != d && a != b ? a : p; o[2 * i + 1, 2 * j + 1] = a == b && a != c && b != d ? b : p;
                    o[2 * i, 2 * j] = d == c && d != b && c != a ? c : p; o[2 * i + 1, 2 * j] = b == d && b != a && d != c ? d : p;
                }
            return o;
        }
    }
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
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
