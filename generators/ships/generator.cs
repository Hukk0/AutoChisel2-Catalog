using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ShipGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 32, 32, 32, 32, 32, 32, 32, 32, 32, 32, 40 };
    public string Name => "Ship";
    public string DisplayName => Lang.L("Ships and boats", "Корабли и лодки");
    public string Description => Lang.L(
        "Sailing ships from the longship to the galleon, a junk, a sloop, a rowing boat, a gondola and an airship. Sails, flags, guns, rigging, name on the stern, water or a stand below. From a model for the shelf to a real ship: the length of the hull is in voxels, 16 per block.",
        "Парусники от драккара до галеона, джонка, шлюп, шлюпка, гондола и летучий корабль. Паруса, флаги, пушки, снасти, имя на корме, вода или подставка внизу. От модели на полку до настоящего корабля: длина корпуса в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Galleon|Galleon|Галеон", "Carrack|Carrack|Каракка", "Caravel|Caravel|Каравелла", "Cog|Cog|Ког", "Longship|Longship|Драккар", "Brig|Pirate brig|Пиратский бриг", "Junk|Chinese junk|Китайская джонка", "Sloop|Sloop|Шлюп", "Airship|Airship|Летучий корабль", "Boat|Rowing boat|Шлюпка", "Gondola|Gondola|Гондола" };
    static readonly string[] Woods = { "Auto|Auto|Авто", "Oak|Oak|Дуб", "Dark|Dark oak|Тёмный дуб", "Black|Black|Чёрный", "Red|Mahogany|Красное дерево", "Pine|Pine|Сосна", "Grey|Old grey wood|Старое серое дерево", "White|White|Белый", "Blue|Blue|Синий", "Green|Green|Зелёный" };
    static readonly int[] WoodRgb = { 0x8a6238, 0x5e4128, 0x38333a, 0x824030, 0xb98f58, 0x86807a, 0xe2ded4, 0x3a5f86, 0x47705a };
    static readonly string[] Cloths = { "Auto|Auto|Авто", "Cream|Cream|Кремовые", "White|White|Белые", "Black|Black|Чёрные", "Red|Red|Красные", "RedStripes|Red stripes|Красные полосы", "BlueStripes|Blue stripes|Синие полосы", "Ochre|Ochre|Охристые", "Blue|Blue|Синие", "Violet|Violet|Фиолетовые" };
    static readonly int[] ClothRgb = { 0xe6dabc, 0xf2efe8, 0x36343b, 0xa8372e, 0xe9dfc8, 0xe9e4d8, 0xc08a44, 0x40659c, 0x6d4a93 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("length", "Hull length, voxels (0: as in life)", "Длина корпуса, вокс. (0: как в жизни)", 0, 0, 480), Slider("wide", "Width, %", "Ширина, %", 100, 75, 150), Menu("hull", "Hull", "Корпус", Woods), Menu("sails", "Sails", "Паруса", new[] { "Set|Set|Поставлены", "Furled|Furled|Свёрнуты", "None|None|Нет" }), Menu("cloth", "Colour of sails", "Цвет парусов", Cloths),
        Menu("sign", "Sign on the sail", "Знак на парусе", new[] { "Auto|Auto|Авто", "None|None|Нет", "Cross|Cross|Крест", "Skull|Skull|Череп", "Sun|Sun|Солнце", "Raven|Raven|Ворон", "Anchor|Anchor|Якорь", "Star|Star|Звезда" }), new ShapeParameter { Id = "text", Label = Lang.L("Name of the ship", "Имя корабля"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" },
        Check("guns", "Guns", "Пушки", true), Check("ropes", "Rigging", "Снасти", true), Check("flags", "Flags and lanterns", "Флаги и фонари", true), Slider("wind", "Wind in the sails", "Ветер в парусах", 5, 0, 10), Menu("base", "Below", "Внизу", new[] { "Stand|Stand|Подставка", "Water|Water|Вода", "None|Nothing|Ничего" }), Slider("wreck", "Wrecked, %", "Разбит, %", 0, 0, 100), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Yard(new Args(p, Parameters)).Build();

    // The hull lies along x: the bow at +x, the stern at -x, 120 units long; y is counted from the keel.
    sealed class Yard
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, seed; readonly double u, w; readonly byte h0, h1, h2, dk0, dk1, trim, trim1, bottom, black, rope, iron, glass, red, wh; readonly byte s0, s1, s2; readonly byte[] mast; readonly int cloth, sign;
        double B, D, bow, stern, tr, pb, ps, ns, tumble, rake, rakeS, riseB, riseS, water, wall = 4; int[] fore = { }, aft = { }; int foreX = 999, aftX = -999, aftX2 = -999; double foreH, aftH, aftH2; const double X = 60;
        public Yard(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; u = a.Life("length", 16, LifeSize) / 120.0; w = a["wide"] / 100.0; int h = a["hull"]; if (h == 0) h = new[] { 2, 1, 5, 1, 2, 3, 4, 7, 4, 1, 3 }[kind]; int rgb = WoodRgb[h - 1]; h0 = g.C(rgb); h1 = g.C(Tint(rgb, h == 3 ? 1.35 : 1.13)); h2 = g.C(Tint(rgb, 0.74)); dk0 = g.C(0xb8935f); dk1 = g.C(0xa88250); trim = g.C(kind == 5 ? 0x8f2f2a : kind == 4 ? 0x9c3a2c : 0xd0a03c); trim1 = g.C(kind == 5 ? 0xd0a03c : 0xe6bd62); bottom = g.C(kind == 7 ? 0x9c3a30 : h == 3 ? 0x54443c : Tint(rgb, 0.60)); black = g.C(0x242228); rope = g.C(0xb09a70); iron = g.C(0x4a4c52); glass = g.C(0xf5c95e); red = g.C(0xa8322a); wh = g.C(0xf2ede0); mast = g.Wood(0x94693c);
            cloth = a["cloth"]; if (cloth == 0) cloth = new[] { 1, 1, 2, 5, 5, 3, 4, 2, 1, 1, 1 }[kind]; int c = ClothRgb[cloth - 1]; s0 = g.C(c); s1 = g.C(Tint(c, cloth == 3 ? 1.3 : 0.92)); s2 = g.C(cloth == 5 ? 0xa8372e : cloth == 6 ? 0x40659c : Tint(c, cloth == 3 ? 1.6 : 0.82)); sign = a["sign"]; if (sign == 0) sign = new[] { 2, 2, 2, 1, 5, 3, 1, 1, 4, 1, 1 }[kind];
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));
        static double Frac(double v) => v - Floor(v);
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, r * u), Max(0.8, r * u), c);
        void Cord(double x0, double y0, double z0, double x1, double y1, double z1) { if (a.On("ropes") && (u > 0.34 || Abs(z0) + Abs(z1) < 0.1)) Line(g, (int)Floor(x0 * u), (int)Floor(y0 * u), (int)Floor(z0 * u), (int)Floor(x1 * u), (int)Floor(y1 * u), (int)Floor(z1 * u), rope); }

        // ---- the form of the hull ----
        double Keel(double x) { double t = x / X; return t > 0 ? riseB * Pow(t, 3) : riseS * Pow(-t, 3); }
        double Sheer(double x) { double t = x / X; return D + (t > 0 ? bow * t * t : stern * t * t); }
        double Top(double x) => Sheer(x) + (x > foreX ? foreH : x < aftX2 ? aftH + aftH2 : x < aftX ? aftH : 0) + wall;
        double Deck(double x) => Sheer(x) + (x > foreX ? foreH : x < aftX2 ? aftH + aftH2 : x < aftX ? aftH : 0);
        /// Half breadth at a place, below 0 outside of the hull.
        double Half(double x, double y)
        {
            double k = Keel(x), s = Sheer(x), v = (y - k) / (s - k); if (v < 0) return -1; double vv = Min(1, v), len = x > 0 ? X - rake * Pow(1 - vv, 1.4) : X - rakeS * Pow(1 - vv, 1.4), t = Abs(x) / len; if (t > 1) return -1; double plan = x > 0 ? Pow(Max(0, 1 - Pow(t, pb)), 0.72) : tr + (1 - tr) * Pow(Max(0, 1 - Pow(t, ps)), 0.72); double sec = Pow(Max(0, 1 - Pow(1 - vv, ns)), 1 / ns); if (x < 0 && tr > 0) sec *= 1 - 0.55 * Pow(t, 6) * Pow(1 - vv, 1.2); double tum = v > 0.72 ? 1 - tumble * Sq((v - 0.72) / 0.5) : 1; return B * w * plan * sec * Max(0.4, tum);
        }
        float[,] tab; int tabX, tabY;
        /// The same by a table with one entry for a column and a row of voxels, for the loops over every voxel.
        double H(double x, double y)
        {
            int ix = (int)Floor(x * u) + tabX, iy = (int)Floor(y * u) + tabY; if (tab == null) { tabX = I((X + 24) * u) + 2; tabY = I(12 * u) + 2; double m = 0; for (double q = -X; q <= X; q += 2) m = Max(m, Top(q)); tab = new float[tabX * 2 + 2, tabY + I((m + 8) * u) + 4]; Array.Clear(tab, 0, tab.Length); ix = (int)Floor(x * u) + tabX; iy = (int)Floor(y * u) + tabY; }
            if (ix < 0 || iy < 0 || ix >= tab.GetLength(0) || iy >= tab.GetLength(1)) return Half(x, y); float v = tab[ix, iy]; if (v == 0) { v = (float)Half((ix - tabX + 0.5) / u, (iy - tabY + 0.5) / u); if (v == 0) v = 1e-6f; tab[ix, iy] = v; } return v;
        }
        void Hull(int rows, bool clinker, bool closed = true)
        {
            double th = Max(1.6, 1.3 / u), max = 0; for (double x = -X; x <= X; x += 2) max = Max(max, Top(x)); double Bw = B * w + 2, dt = Max(1.2, 1.0 / u); int band = kind == 0 || kind == 5 ? 1 : 0; double lx = 1e9, lt = 0, ls = 0, lk = 0, ld = 0; F(-X - 1, 0, -Bw, X + 1, max + 1, Bw, (x, y, z) =>
            {
                if (x != lx) { lx = x; lt = Top(x); ls = Sheer(x); lk = Keel(x); ld = Deck(x); } double top = lt; if (y > top) return 0; double h = H(x, y), az = Abs(z); if (h < 0) return 0; double s = ls, k = lk; double strake = (y - k) / (s - k) * rows; int row = (int)Floor(strake); double f = strake - row; bool wale = !clinker && (row == rows - 3 || row == rows - 1); double hh = h + (wale ? 0.9 / Max(1, u * 0.7) : clinker ? (1 - f) * 0.7 - 0.35 : 0); if (az > hh) return 0; double inner = h - th; double dk = ld; bool shell = az > inner || y < k + th || h < th * 1.3 && x > 0 || H(x + th, y) < az || H(x - th, y) < az || y < Half2(x, y, th); if (!shell) { if (!closed) return 0; return y < dk && y > dk - dt ? Frac(z / 3.4 + 40.5) < 0.24 && u > 0.75 ? dk1 : dk0 : 0; }
                if (az <= inner && y < dk && y > dk - dt) return dk0; if (y > top - Max(1.1, 1 / u)) return trim1 == 0 ? h1 : kind == 4 || kind == 9 || kind == 3 ? h1 : trim; if (y > s) return band == 1 && Frac(y / 3.2) < 0.34 ? trim : (int)Floor(y / 2.4) % 2 == 0 ? h0 : h1; if (y < water - 0.5) return bottom; if (wale) return h2; if (clinker) return f < 0.30 ? h2 : row % 2 == 0 ? h0 : h1; if (kind == 0 && row == rows - 2) return trim; return row % 2 == 0 ? h0 : h1;
            });
        }
        double Half2(double x, double y, double th) => H(x, y - th) < 0 ? y + 1 : -1;
        // walls across the ship where the deck changes its height
        void Bulkhead(double x, double y0, double y1, bool door) { double b = 0; for (double z = 0; z < B * w; z += 0.5) if (Half(x, y1) > z) b = z; F(x - 1.2, y0, -b - 1, x + 0.4, y1, b + 1, (px, y, z) => Abs(z) < H(px, y) ? door && Abs(z) < 2.6 && y < y0 + 7.4 && y1 - y0 > 6 ? Abs(z) > 1.9 || y > y0 + 6.7 ? h2 : px > x - 0.4 ? h1 : black : Frac(z / 2.6 + 40.5) < 0.2 ? h2 : h0 : 0); if (door && y1 - y0 > 6) foreach (int s in new[] { -1, 1 }) Bx(x - 0.6, y0 + 3.2, s * 6 - 1.4, x + 0.6, y0 + 6, s * 6 + 1.4, glass); }
        void Rail(double x0, double x1, double step) { for (double x = x0; x <= x1; x += step) foreach (int s in new[] { -1, 1 }) { double y = Top(x), h = Half(x, y); if (h < 1.6) continue; Bx(x - 0.4, y, s * (h - 0.9) - 0.4, x + 0.4, y + 3, s * (h - 0.9) + 0.4, trim1); } for (double x = x0 - 0.4; x <= x1 + 0.4; x += 0.5 / u) foreach (int s in new[] { -1, 1 }) { double y = Top(x), h = Half(x, y); if (h < 1.6) continue; Bx(x, y + 3, s * (h - 0.9) - 0.6, x + 0.5, y + 4, s * (h - 0.9) + 0.6, trim); } }
        // a flat stern with windows, the name, lanterns
        void Transom(double y0, double y1, int rows, bool gallery)
        {
            double x = -X; if (gallery) { for (int r = 0; r < rows; r++) { double y = y0 + (y1 - y0) * (r + 0.15) / rows, hh = (y1 - y0) / rows * 0.58, b = Half(x + 1, y + hh * 0.5) - 1.6; if (b < 3) continue; Bx(x - 1.8, y - 1.6, -b - 1.4, x + 0.6, y - 0.4, b + 1.4, trim); int n = Max(2, I(b * 2 / 4.6)); for (int i = 0; i < n; i++) { double z = -b + (i + 0.5) * 2 * b / n, hw = b / n - 0.7; Bx(x - 0.7, y, z - hw, x + 1, y + hh, z + hw, glass); if (hw * u > 1.4) Bx(x - 0.8, y, z - 0.3, x, y + hh, z + 0.3, h2); if (hh * u > 3) Bx(x - 0.8, y + hh * 0.5 - 0.3, z - hw, x, y + hh * 0.5 + 0.3, z + hw, h2); } } Bx(x - 1.4, y1 - 0.6, -Half(x + 1, y1) - 0.6, x + 0.8, y1 + 0.8, Half(x + 1, y1) + 0.6, trim); }
        }
        // the name on a board that is nailed to the stern
        void ShipName(double y, double width)
        {
            if (a.Text("text").Trim().Length == 0) return; var lines = Layout(a.Text("text"), Max(width * 2, B * w * 2) * u, U(1.1), out int size); int tall = lines.Count * (lines[0].Length * size + 1) + 1, wide = 1, top = I(y * u), front = 9999; foreach (var q in lines) wide = Max(wide, q[0].Length * size + 2); int zl = -(wide / 2), zr = zl + wide; for (int yy = top - tall; yy < top; yy++) for (int z = zl; z < zr; z++) for (int x = I((-X - 7) * u); x < I(-X * 0.75 * u); x++) if (g.Get(x, yy, z) != 0) { front = Min(front, x); break; }
            if (front == 9999) return; for (int yy = top - tall; yy < top; yy++) for (int z = zl; z < zr; z++) for (int x = front - 1; x < front + Max(3, U(5)); x++) if (x < front + 1 || g.Get(x, yy, z) == 0 && x < front + Max(2, U(3))) g.Set(x, yy, z, yy == top - 1 || yy == top - tall ? trim : h2);
            int at = top - 2; foreach (var q in lines) { int tw = q[0].Length * size, th = q.Length * size; for (int j = 0; j < tw; j++) for (int i = 0; i < th; i++) if (q[i / size][j / size] == '#') g.Set(front - 1, at - i, j - tw / 2, trim1); at -= th + 1; }
        }
        double Named => a.Text("text").Trim().Length > 0 ? 8.4 / Min(u, 1.2) : 0;
        void Rudder(double y1) { F(-X - 6, 0.4, -0.9, -X * 0.86, y1, 0.9, (x, y, z) => { double e = -X + rakeS * Pow(1 - Clamp((y - Keel(-X)) / (Sheer(-X) - Keel(-X)), 0, 1), 1.4); double back = 6.4 - (y / y1) * 4.4; return x < e + 0.6 && x > e - back && Half(x, y) < 0 && y > 0.6 ? Frac(y / 5) < 0.14 ? iron : h2 : 0; }); }
        void Stem(double thick) { for (double y = 0; y < Top(X * 0.98) + 1; y += 0.4 / u) { double x = X * 0.4; while (x < X + 1 && Half(x, y) >= 0) x += 0.4 / u; Bx(x - 2.4, y, -thick, x + 0.8, y + 0.5, thick, h2); } double kt = Max(1, 1 / u); for (double x = -X * 0.9; x < X * 0.9; x += 0.5 / u) { double y = Keel(x); if (Half(x, y + 0.8) < 0) continue; Bx(x, y - 1.2, -thick, x + 0.6, y + 0.4, thick, h2); } }
        // open gun ports along the sides
        void Ports(double y, double x0, double x1, int n, bool guns)
        {
            for (int i = 0; i < n; i++) { double x = x0 + (x1 - x0) * i / Max(1, n - 1), yy = y + (Sheer(x) - D); foreach (int s in new[] { -1, 1 }) { double h = Half(x, yy + 1.4); if (h < 4) continue; F(x - 1.7, yy, s > 0 ? h - 1.4 : -h - 1.8, x + 1.7, yy + 3.4, s > 0 ? h + 1.8 : -h + 1.4, (px, py, pz) => g.Get((int)Floor(px * u), (int)Floor(py * u), (int)Floor(pz * u)) != 0 ? black : 0); Bx(x - 1.9, yy + 3.4, s > 0 ? h - 0.6 : -h - 2.4, x + 1.9, yy + 4.3, s > 0 ? h + 2.4 : -h + 0.6, red); if (guns) R(x, yy + 1.6, s * (h - 2), x, yy + 1.8, s * (h + 3.6), 1.05, 0.85, iron, true); } }
        }
        void Hatch(double x, double hx, double hz) { double y = Deck(x); Bx(x - hx, y - 0.4, -hz, x + hx, y + 1.4, hz, h2); F(x - hx + 0.8, y + 0.4, -hz + 0.8, x + hx - 0.8, y + 1.6, hz - 0.8, (px, py, pz) => Frac(px / 2.2) < 0.45 && Frac(pz / 2.2) < 0.45 ? black : dk1); }
        void Stairs(double x, double y0, double y1, double z) { int n = Max(1, I((y1 - y0) / 1.8)); for (int i = 0; i < n; i++) Bx(x + (n - i - 1) * 1.5, y0, z - 2, x + (n - i) * 1.5, y0 + (y1 - y0) * (i + 1) / n, z + 2, i % 2 == 0 ? dk1 : h1); }
        void Lantern(double x, double y, double z) { if (!a.On("flags")) return; Bx(x - 0.5, y - 4, z - 0.5, x + 0.5, y, z + 0.5, trim); int lx = I(x * u), ly = I((y - 4) * u), lz = I((z - 0.5) * u), ld = x < 0 ? 1 : -1, lk = 1; while (lk < 9 * u && g.Get(lx + ld * lk, ly, lz) == 0) lk++; if (lk < 9 * u) for (int i = 0; i < lk; i++) g.Set(lx + ld * i, ly, lz, trim); Bx(x - 1.3, y, z - 1.3, x + 1.3, y + 0.8, z + 1.3, trim); Bx(x - 1.1, y + 0.8, z - 1.1, x + 1.1, y + 3.4, z + 1.1, glass); Bx(x - 1.3, y + 3.4, z - 1.3, x + 1.3, y + 4.2, z + 1.3, trim); O(x, y + 4.8, z, 0.7, trim1); }

        // ---- masts and sails ----
        bool Torn(double p, double q) { double k = a["wreck"] / 100.0; return k > 0 && Noise(p / 4 + 60, q / 5 + 60, seed) < k * 0.62; }
        byte Panel(double z, double y) { if (cloth == 5 || cloth == 6) return Frac(z / 7.2 + 0.25) < 0.5 ? s2 : s0; return Frac(z / 5.2 + 0.46) < 0.09 ? s1 : s0; }
        // square sail that hangs from a yard; wind blows towards the bow
        void Square(double x, double yTop, double yLow, double wTop, double wLow, bool main)
        {
            double wind = a["wind"] / 5.0; double yr = Max(0.7, 0.6 / u); R(x + 1.6, yTop, -wTop - 2, x + 1.6, yTop, wTop + 2, 1.0, 1.0, mast[1], true); if (a["sails"] == 2) return; if (a["sails"] == 1) { for (double z = -wTop; z < wTop; z += 1) { double b = 1.5 + 0.5 * Sin(z * 1.1); Bx(x + 0.4, yTop - 1.4 - b * 0.7, z, x + 1.6 + b, yTop - 0.4, z + 1.2, Frac(z / 5) < 0.2 ? rope : s0); } return; }
            double cy = (yTop + yLow) / 2, hh = yTop - yLow; F(x, yLow - 2, -Max(wTop, wLow) - 1, x + 6 + hh * 0.34 * wind, yTop, Max(wTop, wLow) + 1, (px, y, z) => { double v = (yTop - y) / hh, e = wTop + (wLow - wTop) * v - 0.7 * Sin(v * PI); double foot = 1.6 * Sq(z / wLow); if (v < 0 || y < yLow + 1.4 - foot || Abs(z) > e) return 0; double bulge = 1.2 + hh * 0.24 * wind * Sin(Clamp(v * 1.12, 0, 1) * PI * 0.82) * (1 - 0.55 * Sq(z / e)); if (Abs(px - x - 0.8 - bulge) > Max(0.72, 0.62 / u) + 0.3 * Abs(Cos(v * PI)) * wind * 0.6) return 0; if (Torn(z, y)) return 0; if (main) { byte m = Emblem(z / wLow, (y - cy) / wLow, hh / wLow); if (m != 0) return m; } return Abs(z) > e - Max(0.5, 0.7 / u) ? s1 : Panel(z, y); });
            if (yLow < D + wall + 26) foreach (int s in new[] { -1, 1 }) Cord(x + 1.8 + hh * 0.057 * wind, yLow + 0.6, s * (wLow - 0.6), x - 6, Top(x - 6) - 0.6, s * (Half(x - 6, Top(x - 6) - 0.4) - 0.6));
        }
        byte Emblem(double x, double y, double ratio)
        {
            double k = Min(1, ratio * 0.52); x /= k; y /= k; double q = Sqrt(x * x + y * y), ax = Abs(x); byte r = cloth == 3 ? wh : cloth == 4 || cloth == 5 ? black : red; switch (sign)
            {
                case 2: return Max(ax, Abs(y)) < 0.74 && (ax < 0.13 + 0.12 * Abs(y) || Abs(y) < 0.13 + 0.12 * ax) ? r : (byte)0;
                case 3: { r = cloth == 3 ? wh : black; double yy = y - 0.18; bool skull = Sqrt(x * x + yy * yy) < 0.44 || ax < 0.25 && y > -0.42 && y < 0; bool hole = Sqrt(Sq(ax - 0.19) + Sq(yy + 0.02)) < 0.13 || ax < 0.06 && Abs(y + 0.08) < 0.07 || y < -0.24 && Frac(x * 6 + 0.25) < 0.34 && y > -0.44; bool bone = Abs(Abs(y + 0.56) - 0.0 - ax * 0.42 + 0.14) < 0.08 && ax < 0.74 && y < -0.32; return skull ? hole ? (byte)0 : r : bone ? r : (byte)0; }
                case 4: { double t = Atan2(y, x); byte c = cloth == 3 || cloth == 4 ? trim1 : g.C(0xd98a2b); return q < 0.36 ? c : q > 0.44 && q < 0.44 + 0.30 * Abs(Cos(t * 4)) ? c : (byte)0; }
                case 5: { r = cloth == 3 ? wh : black; double body = Sq((x + 0.02) / 0.24) + Sq((y + 0.12) / 0.34); bool wing = y > -0.18 + ax * 0.18 && y < 0.34 + ax * 0.42 - Sq(Max(0, ax - 0.52)) * 5 && ax > 0.12 && ax < 0.86 && y > 0.02 + 0.20 * Abs(Sin(ax * 11)) - 0.2; bool hd = Sqrt(Sq(x - 0.04) + Sq(y - 0.38)) < 0.15 || y > 0.30 && y < 0.42 && x > 0.1 && x < 0.36 - Abs(y - 0.37) * 2; bool tail = y < -0.36 && y > -0.74 && ax < 0.08 + (-0.36 - y) * 0.34; return body < 1 || wing || hd || tail ? r : (byte)0; }
                case 6: { r = cloth == 3 ? wh : g.C(0x33507a); bool sh = ax < 0.075 && y > -0.56 && y < 0.44, ring = Abs(Sqrt(x * x + Sq(y - 0.56)) - 0.13) < 0.055, bar = Abs(y - 0.26) < 0.06 && ax < 0.30, arm = Abs(Sqrt(x * x + Sq(y + 0.10)) - 0.50) < 0.075 && y < -0.24, tip = ax > 0.34 && ax < 0.62 && y < -0.10 && y > -0.36 && Abs(ax - 0.48) < (-0.10 - y) * 0.55; return sh || ring || bar || arm || tip ? r : (byte)0; }
                case 7: { double t = (Atan2(x, y) / (2 * PI) * 5 + 10.5) % 1 - 0.5; return q < 0.72 * (0.42 + 0.58 * Sq(1 - Abs(t) * 2)) ? r : (byte)0; }
            }
            return 0;
        }
        // three-cornered sail on a slanting yard along the ship
        void Lateen(double x, double yMast, double len, double tilt, double low)
        {
            double wind = a["wind"] / 5.0, c = Cos(tilt), s = Sin(tilt); double ax = x + c * len * 0.42, ay = yMast - s * len * 0.42, bx = x - c * len * 0.58, by = yMast + s * len * 0.58; R(ax, ay, 1.4, bx, by, 1.4, 1.0, 0.6, mast[1]); double tx = x - c * len * 0.66, ty = low; if (a["sails"] == 2) return; if (a["sails"] == 1) { for (double t = 0.03; t < 0.96; t += 0.02) O(ax + (bx - ax) * t, ay + (by - ay) * t - 1.4, 1.4, 1.5 + 0.3 * Sin(t * 60), Frac(t * 8) < 0.2 ? rope : s0); return; }
            F(Min(tx, bx) - 1, Min(ty, ay) - 1, -1, ax + 1, by, 4 + len * 0.10 * wind, (px, y, z) => { double d = (bx - ax) * (ty - ay) - (tx - ax) * (by - ay); double p = ((px - ax) * (ty - ay) - (tx - ax) * (y - ay)) / d, q = ((bx - ax) * (y - ay) - (px - ax) * (by - ay)) / d; if (p < 0 || q < 0 || p + q > 1 + 0.0) return 0; double b = 1.4 + len * 0.42 * 0.24 * wind * 27 * p * q * (1 - p - q) * 0.62; if (Abs(z - b) > Max(0.7, 0.62 / u) + 0.35 * wind * 0.4) return 0; return Torn(px, y) ? 0 : p + q > 1 - 0.02 ? s1 : cloth == 5 || cloth == 6 ? Frac((q - p * 0.2) * 5) < 0.5 ? s2 : s0 : Frac((q + p * 0.1) * 6) < 0.09 ? s1 : s0; }); Cord(tx, ty, 1.4, tx - 6, Max(Deck(Max(-X + 1, tx - 6)) + 2, 0), 0);
        }
        // sail between a stay and its lower corner
        void Jib(double x0, double y0, double x1, double y1, double cx, double cy) { Cord(x0, y0, 0, x1, y1, 0); if (a["sails"] != 0) return; double wind = a["wind"] / 5.0; double ax = x0 + (x1 - x0) * 0.08, ay = y0 + (y1 - y0) * 0.08, bx = x0 + (x1 - x0) * 0.86, by = y0 + (y1 - y0) * 0.86; F(Min(cx, bx) - 1, Min(ay, cy) - 1, -1, Max(ax, cx) + 1, by + 1, 6, (px, y, z) => { double d = (bx - ax) * (cy - ay) - (cx - ax) * (by - ay); double p = ((px - ax) * (cy - ay) - (cx - ax) * (y - ay)) / d, q = ((bx - ax) * (y - ay) - (px - ax) * (by - ay)) / d; if (p < 0 || q < 0 || p + q > 1) return 0; double b = 0.4 + 3.4 * wind * 27 * p * q * (1 - p - q) * 0.6; return Abs(z - b) > Max(0.75, 0.62 / u) + 0.3 ? 0 : Torn(px + 40, y) ? 0 : Frac(q * 4) < 0.1 ? s1 : s0; }); }
        void Mast(double x, double top, double r, double lean = 0) { double y = Max(2, Deck(x) - 3); R(x, y, 0, x - lean, top, 0, r, r * 0.5, mast[0]); }
        void Nest(double x, double y, double r) => F(x - r, y, -r, x + r, y + 4, r, (px, py, z) => { double q = Sqrt(Sq(px - x) + z * z), e = r * (0.78 + (py - y) * 0.055); return q < e && (q > e - Max(0.9, 1 / u) || py < y + 1) ? py > y + 3.2 ? trim : h1 : 0; });
        void Shrouds(double x, double y, double z0) { foreach (int s in new[] { -1, 1 }) { double yb = Top(x); double h = Max(z0, Half(x, yb)); int n = u < 1.2 ? 2 : u < 2.2 ? 3 : 5; double wide = 8; h = Half(x - 4, Top(x - 4) - 0.5); for (int i = 0; i < n; i++) Cord(x + 1 - i * wide / (n - 1), Top(x) - 0.6, s * (h - 0.3), x, y, s * 0.8); if (u > 1.3) for (double v = 0.10; v < 0.80; v += Max(3.0, 3.4 / u) / (y - yb)) Cord(x + 1 - v, yb + (y - yb) * v, s * (h - 0.3 + (1.1 - h) * v), x + 1 - wide + (wide - 1) * v, yb + (y - yb) * v, s * (h - 0.3 + (1.1 - h) * v)); } }
        void Flag(double x, double y, double len, double tall, byte c, byte c2, bool split, double foot = 2) { if (!a.On("flags")) return; R(x, y - foot, 0, x, y + tall + 1, 0, 0.5, 0.5, mast[0]); O(x, y + tall + 1.6, 0, 0.7, trim1); F(x, y, -3, x + len, y + tall, 3, (px, py, z) => { double t = (px - x) / len, v = (py - y - tall / 2) / (tall / 2); if (split && Abs(v) < (t - 0.7) * 3) return 0; if (!split && Abs(v) > 1 - t * 0.9) return 0; double f = 1.3 * Sin(t * 6.4) * t; if (Abs(z - f) > Max(0.7, 0.62 / u)) return 0; if (kind == 5) { double q = Sqrt(Sq((px - x - len * 0.36) / tall) + Sq((py - y) / tall - 0.5)); return q < 0.24 ? wh : c; } return Abs(v) < 0.34 ? c2 : c; }); }

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)(Pow(a.Life("length", 16, LifeSize), 3) * 0.020 * w)); switch (kind) { case 0: Galleon(); break; case 1: Carrack(); break; case 2: Caravel(); break; case 3: Cog(); break; case 4: Longship(); break; case 5: Brig(); break; case 6: Junk(); break; case 7: Sloop(); break; case 8: Airship(); break; case 9: Boat(); break; default: Gondola(); break; }
            if (a["wreck"] > 0) Wreck(a["wreck"] / 100.0); Below(); Crumbs(g.S, a["wreck"] > 0 ? 60 : 8); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        void Set(double b, double d, double bw, double st, double transom, double p, double q, double n, double tum, double rk, double rks, double rb, double rs, double wl, double bulwark) { B = b; D = d; bow = bw; stern = st; tr = transom; pb = p; ps = q; ns = n; tumble = tum; rake = rk; rakeS = rks; riseB = rb; riseS = rs; water = wl; wall = bulwark; }

        void Galleon()
        {
            Set(15, 25, 4, 6, 0.62, 2.6, 5, 2.6, 0.30, 15, 7, 3, 8, 11, 4); foreX = 34; foreH = 7; aftX = -20; aftH = 8; aftX2 = -40; aftH2 = 7; Hull(11, false); Stem(1.1); Bulkhead(foreX, Deck(foreX - 1), Deck(foreX + 1), true); Bulkhead(aftX2, Deck(aftX - 5), Deck(aftX2 - 1), false); Bow(aftX, false); Bulkhead(aftX, Deck(0), Deck(aftX - 1), true); Transom(17, Top(-X) - 1.5 - Named, Named > 0 ? 2 : 3, true); ShipName(Top(-X) + 0.4, 9); Rudder(20); Ports(15.4, -40, 34, 9, a.On("guns")); Ports(20.8, -46, 26, 8, a.On("guns")); Beak(true); foreach (int s in new[] { -1, 1 }) { Stairs(aftX, Deck(-10), Deck(aftX - 1), s * 8.4); Lantern(-X - 1, Top(-X) + 1, s * 7); } Lantern(-X - 1, Top(-X) + 2.4, 0); Rail(-58, -42, 2.6); Rail(-38, -23, 2.6); Rail(36, 50, 2.6); Hatch(6, 6, 4); Hatch(20, 4, 3.4); Capstan(-8); Wheel(-26);
            Mast(28, 100, 1.9); Mast(-2, 114, 2.2); Mast(-32, 86, 1.6); Shrouds(28, 66, 0); Shrouds(-2, 74, 0); Shrouds(-32, 64, 0); Nest(28, 66, 4); Nest(-2, 74, 4.6); Square(28, 62, 38, 18, 20, false); Square(28, 92, 69, 11, 16, false); Square(-2, 69, 36, 21, 23, true); Square(-2, 105, 78, 13, 19, false); Lateen(-32, 66, 46, 0.85, 44); Sprit(38, 0.55); Jib(X + 24, 52, 28, 90, 34, 44); Flag(28, 101, 12, 5, red, trim1, false); Flag(-2, 115, 16, 6, red, trim1, true); Flag(-32, 87, 11, 5, red, trim1, false); Flag(-X + 1, Top(-X) + 9, 14, 9, red, trim1, true, 14);
        }
        // the bow side of a raised deck: nothing to draw when the step is a wall
        void Bow(double x, bool door) { }
        void Beak(bool lion) { double y = Sheer(X) - 3; for (int i = 0; i < 26; i++) { double t = i / 25.0, x = X - 6 + t * 24, yy = y - 5 + t * t * 9, hz = 5.4 * (1 - t) + 0.9; Bx(x, yy - Max(1.6, 2.2 / u), -hz, x + 1.4, yy + 0.2, hz, i % 3 == 0 ? trim : h1); if (i % 3 == 0) foreach (int s in new[] { -1, 1 }) Bx(x, yy, s * hz - 0.5, x + 0.8, yy + 3.4 * (1 - t) + 0.6, s * hz + 0.5, trim); } if (!lion) return; double fx = X + 19, fy = y + 5; O(fx, fy + 1.6, 0, 2.6, trim1); O(fx + 1.4, fy + 3.6, 0, 1.9, trim1); R(fx, fy + 1, 0, fx - 4, fy - 4, 0, 1.6, 1.0, trim1); foreach (int s in new[] { -1, 1 }) R(fx, fy, s * 1.6, fx + 3, fy - 1.6, s * 1.4, 0.8, 0.7, trim1); }
        void Sprit(double len, double tilt) { double x = X - 8, y = Deck(X - 9) + 1; R(x, y, 0, x + len * Cos(tilt), y + len * Sin(tilt), 0, 1.5, 0.8, mast[1]); Cord(x + len * Cos(tilt) * 0.9, y + len * Sin(tilt) * 0.9, 0, X - 2, water + 4, 0); }
        void Capstan(double x) { double y = Deck(x); R(x, y, 0, x, y + 4, 0, 1.5, 2.0, h2, true); R(x, y + 4, 0, x, y + 5.2, 0, 2.6, 2.6, h1, true); for (int i = 0; i < 4; i++) { double t = i * PI / 4; R(x - Cos(t) * 4.6, y + 4.6, -Sin(t) * 4.6, x + Cos(t) * 4.6, y + 4.6, Sin(t) * 4.6, 0.5, 0.5, mast[1]); } }
        void Wheel(double x) { double y = Deck(x) + 4.6; F(x - 0.8, y - 4, -4, x + 0.8, y + 4, 4, (px, py, z) => { double q = Sqrt(z * z + Sq(py - y)), t = Atan2(py - y, z); if (u < 1.4) return q < 3.9 && (q > 2.6 || Abs(z) < 0.6 / u || Abs(py - y) < 0.6 / u) ? q > 2.6 ? h1 : h2 : 0; return q < 0.9 || q > 2.2 && q < 3.0 || q < 3.9 && Abs(Sin(t * 4)) < 0.24 / Max(0.5, q * 0.36) ? q > 2.2 && q < 3 ? h1 : h2 : 0; }); Bx(x - 0.6, y - 4.6, -0.7, x + 0.6, y, 0.7, h2); }

        void Carrack()
        {
            Set(17, 24, 5, 6, 0.55, 2.2, 3.4, 2.1, 0.34, 13, 9, 3, 9, 12, 4); foreX = 30; foreH = 13; aftX = -18; aftH = 9; aftX2 = -38; aftH2 = 9; Hull(11, false); Stem(1.1); Bulkhead(foreX, Deck(foreX - 1), Deck(foreX + 1), true); Bulkhead(aftX, Deck(0), Deck(aftX - 1), true); Bulkhead(aftX2, Deck(aftX - 5), Deck(aftX2 - 1), true); Transom(19, Top(-X) - 2 - Named, Named > 0 ? 2 : 3, true); ShipName(Top(-X) + 0.2, 7); Rudder(19); Ports(17, -36, 24, 6, a.On("guns")); foreach (int s in new[] { -1, 1 }) Stairs(aftX, Deck(-10), Deck(aftX - 1), s * 9); Rail(-58, -40, 2.8); Rail(-36, -21, 2.8); Rail(32, 52, 2.8); Lantern(-X - 1, Top(-X) + 1, 0); Hatch(8, 6, 4.4); Capstan(-8); for (double x = 32; x < 50; x += 3.2) foreach (int s in new[] { -1, 1 }) { double y = Sheer(x) + 5, h = Half(x, y); if (h > 3) Bx(x, y, s * h - 0.8, x + 1.4, y + 7, s * h + 0.8, h2); }
            Mast(34, 84, 1.7); Mast(-2, 108, 2.4); Mast(-34, 80, 1.5); Shrouds(34, 62, 0); Shrouds(-2, 78, 0); Shrouds(-34, 62, 0); Nest(-2, 78, 5); Nest(34, 63, 3.8); Square(34, 60, 44, 13, 15, false); Square(-2, 73, 36, 24, 27, true); Square(-2, 101, 84, 10, 15, false); Lateen(-34, 62, 42, 0.82, 46); Sprit(34, 0.62); Jib(X + 18, 58, 34, 74, 42, 52); Flag(34, 85, 13, 5, red, wh, false); Flag(-2, 109, 18, 6, red, wh, true); Flag(-34, 81, 11, 5, red, wh, false);
        }
        void Caravel()
        {
            Set(14, 21, 5, 7, 0.50, 2.1, 3.2, 2.1, 0.22, 14, 8, 3, 8, 10, 3.4); aftX = -26; aftH = 8; Hull(9, false); Stem(1); Bulkhead(aftX, Deck(0), Deck(aftX - 1), true); Transom(19, Top(-X) - 2 - Named, 1, true); ShipName(Top(-X) + 0.2, 7); Rudder(18); Ports(17, -20, 22, 4, a.On("guns")); Stairs(aftX, Deck(-10), Deck(aftX - 1), 7); Rail(-58, -29, 2.8); Lantern(-X - 1, Top(-X) + 1, 0); Hatch(10, 5, 3.4); Capstan(26); Mast(20, 84, 1.7); Mast(-10, 74, 1.5); Mast(-42, 62, 1.2); Shrouds(20, 68, 0); Shrouds(-10, 60, 0); Lateen(20, 68, 66, 0.80, 28); Lateen(-10, 60, 52, 0.80, 28); Lateen(-42, 52, 34, 0.80, 36); Flag(20, 85, 13, 5, red, wh, false); Flag(-10, 75, 11, 4.6, red, wh, false); Flag(-42, 63, 9, 4, red, wh, false); Cord(20, 82, 0, X - 1, Top(X - 3), 0);
        }
        void Cog()
        {
            Set(17, 26, 5, 5, 0.0, 2.4, 2.4, 2.2, 0.0, 17, 14, 2, 2, 12, 3); Hull(10, true); Stem(1.3); for (double y = 0; y < Top(-X) + 1; y += 0.4 / u) { double x = -X * 0.4; while (x > -X - 1 && Half(x, y) >= 0) x -= 0.4 / u; Bx(x - 0.8, y, -1.2, x + 2.4, y + 0.5, 1.2, h2); } Rudder(26); Castle(-X + 5, -26, 14.5, Sheer(-44) + 9); Castle(42, X + 4, 8.6, Sheer(52) + 9); Hatch(12, 6, 5); Barrels(-10); Mast(0, 98, 2.3); Shrouds(0, 80, 0); Nest(0, 82, 5.4); Square(0, 76, 38, 25, 27, true); Flag(0, 99, 18, 6, red, wh, true); ShipName(Sheer(-44) + 16.4, 9); Cord(0, 90, 0, X - 2, Top(X - 4), 0); Cord(0, 90, 0, -X + 6, Sheer(-44) + 14, 0); Lantern(-X + 5, Sheer(-44) + 15, 0); foreach (int s in new[] { -1, 1 }) for (double x = -34; x < 40; x += 12) { double y = Sheer(x) - 3.4; Bx(x - 0.9, y, s * (Half(x, y) + 0.2) - 1.0, x + 0.9, y + 1.8, s * (Half(x, y) + 0.2) + 1.0, h2); }
        }
        // a fighting platform with battlements on posts
        void Castle(double x0, double x1, double hz, double y) { hz *= w; foreach (int s in new[] { -1, 1 }) for (double x = x0 + 1; x <= x1; x += (x1 - x0 - 2) / 3) R(x, Sheer(Clamp(x, -X + 2, X - 2)) - 1, s * Min(hz - 1, Max(1, Half(Clamp(x, -X + 2, X - 2), Sheer(x) - 1) - 1)), x, y, s * (hz - 1), 0.9, 0.9, h2); Bx(x0, y, -hz, x1, y + 1.4, hz, dk0); F(x0, y + 1.4, -hz, x1, y + 8, hz, (x, py, z) => { bool e = x < x0 + 1.3 || x > x1 - 1.3 || Abs(z) > hz - 1.3; if (!e) return 0; double al = Abs(z) > hz - 1.3 ? x - x0 : z + hz; double t = Frac(al / 5.2 + 0.02); if (py > y + 5 && t > 0.56) return 0; return py < y + 2.4 || py > y + 7 ? trim : Frac(al / 5.2 + 0.24) < 0.5 && py > y + 2.8 && py < y + 4.6 ? red : h1; }); }
        void Barrels(double x) { double y = Deck(x); for (int i = 0; i < 4; i++) { double px = x + (i % 2) * 4.6, z = 6.4 * w + (i / 2) * 4.4 - 2; Lathe(g, px * u, z * u, new[] { y * u, 1.6 * u, (y + 2.4) * u, 2.1 * u, (y + 4.8) * u, 1.6 * u }, h1, 0, (yy, t) => Abs(yy / u - y - 1) < 0.5 || Abs(yy / u - y - 3.8) < 0.5 ? iron : h1); } }
        void Longship()
        {
            Set(11, 11, 14, 14, 0.0, 2.1, 2.1, 1.9, 0.0, 9, 9, 9, 9, 5.4, 1.4); Hull(8, true); double yb = Top(X); foreach (int s in new[] { 1, -1 }) { double px = s * (X - 2), py = Keel(X) + 3; for (int i = 0; i <= 30; i++) { double t = i / 30.0, x = s * (X - 3 + 9 * Sin(t * 1.9)), y = Keel(X) + 3 + t * (yb - Keel(X) + (s > 0 ? 17 : 14)); R(px, py, 0, x, y, 0, 1.8 - t * 0.5, 1.8 - t * 0.5, i % 6 == 0 ? trim : h2); px = x; py = y; } if (s > 0) { O(px + 0.6, py + 0.6, 0, 2.7, h1); R(px + 1, py + 0.8, 0, px + 7, py - 0.4, 0, 2.0, 1.3, h1); R(px + 2, py - 1.2, 0, px + 6, py - 2.6, 0, 1.0, 0.7, h2); R(px + 4, py - 0.9, 0, px + 9, py - 2.4, 0, 0.5, 0.5, red); foreach (int q in new[] { -1, 1 }) { O(px + 2.4, py + 2.0, q * 1.7, 0.8, trim1); R(px - 0.4, py + 2, q * 1.4, px - 4, py + 5, q * 2.2, 0.8, 0.4, trim1); } for (int i = 0; i < 5; i++) R(px - 1.6 - i * 0.3, py - i * 2.4, 0, px - 4.6 - i * 0.2, py + 0.6 - i * 2.4, 0, 0.8, 0.4, trim); } else for (int i = 0; i < 40; i++) { double t = i / 39.0 * 7.4, r = 4.0 * (1 - i / 48.0); O(px + 3.4 - Cos(t) * r, py + Sin(t) * r + 0.4, 0, 1.1, i % 5 == 0 ? trim : h1); } }
            for (int i = -5; i <= 5; i++) { double x = i * 7.6; double h = Half(x, D - 2); Bx(x - 0.9, 7.4, -h + 1, x + 0.9, 8.6, h - 1, h1); } int[] sc = { 0xa8372e, 0xd6a63a, 0x2f5586, 0xe9e2d0 }; byte boss = g.C(0xb9bdc4); for (int i = 0; i < 13; i++) foreach (int s in new[] { -1, 1 }) { double x = -43 + i * 7.2, y = Sheer(x) + 0.6, h = Half(x, y) + 1.0; byte c = g.C(sc[(i + (s > 0 ? 1 : 0)) % 4]), c2 = g.C(sc[(i + 2 + (s > 0 ? 1 : 0)) % 4]); F(x - 3.8, y - 3.8, s > 0 ? h - 0.8 : -h - 1.6, x + 3.8, y + 3.8, s > 0 ? h + 1.6 : -h + 0.8, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(py - y)), o = Abs(pz) - h; if (q > 3.6 || o < -0.5 || o > (q < 1.1 ? 1.5 : 0.7)) return 0; return q < 1.1 ? boss : q > 3.0 ? h2 : i % 2 == 0 ? c : (px > x) == (py > y) ? c : c2; }); if (a.On("ropes") && i > 0 && i < 12 && a["sails"] != 2) { R(x + 3.6, 9.4, s * (Half(x + 3.6, 9.4) - 1.6), x + 1.4, 2.0, s * (h + 15), 0.55, 0.55, mast[1]); R(x + 1.4, 2.0, s * (h + 15), x + 1.0, 0.7, s * (h + 20), 1.0, 0.9, mast[2]); } } R(-46, 14, -Half(-46, 14) - 0.6, -48, 0.6, -Half(-46, 14) - 1.8, 0.9, 0.9, h2); Bx(-49.4, 0.4, -Half(-46, 14) - 2.4, -45.6, 7, -Half(-46, 14) - 1.4, h2);
            Mast(0, 76, 1.9); Bx(-6, 5, -2.4, 6, 8, 2.4, h2); Square(0, 66, 26, 27, 29, true); foreach (int s in new[] { -1, 1 }) { Cord(0, 72, s * 0.6, -10, Top(-10), s * Half(-10, Top(-10) - 0.4)); Cord(0, 72, s * 0.6, -16, Top(-16), s * Half(-16, Top(-16) - 0.4)); } Cord(0, 74, 0, X + 2, yb + 5, 0); Cord(0, 74, 0, -X - 2, yb + 5, 0); if (a.On("flags")) { O(0, 77, 0, 1.4, trim1); F(-7, 77, -1, 0, 81, 1, (x, y, z) => Sqrt(Sq(x + 1) + Sq(y - 77)) < 6 && y > 77 && Abs(z) < Max(0.6, 0.55 / u) ? trim1 : 0); }
        }
        void Brig()
        {
            Set(13.4, 22, 4, 4, 0.60, 2.5, 5, 2.4, 0.20, 13, 6, 3, 8, 11, 4); aftX = -34; aftH = 5; foreX = 44; foreH = 3; Hull(10, false); Stem(1); Bulkhead(aftX, Deck(0), Deck(aftX - 1), false); Transom(17, Top(-X) - 1.6 - Named, 1, true); ShipName(Top(-X) + 0.2, 8); Rudder(17); Ports(17.4, -34, 34, 9, a.On("guns")); Beak(false); double y0 = Sheer(X) - 1; Ball(g, (X + 18) * u, (y0 + 4) * u, 0, 2.4 * u, 2.6 * u, 2.2 * u, wh); Bx(X + 17, y0 + 0.4, -1.4, X + 19.6, y0 + 2.4, 1.4, wh); foreach (int s in new[] { -1, 1 }) O(X + 19.8, y0 + 4.4, s * 1.0, 0.8, black); Rail(-58, -37, 2.8); Lantern(-X - 1, Top(-X) + 1, 6); Lantern(-X - 1, Top(-X) + 1, -6); Stairs(aftX, Deck(-10), Deck(aftX - 1), 6); Hatch(4, 6, 3.6); Capstan(30); Wheel(-42); Barrels(-24); Mast(24, 100, 1.8); Mast(-14, 106, 1.9); Shrouds(24, 62, 0); Shrouds(-14, 64, 0); Nest(24, 62, 4); Nest(-14, 64, 4.2); Square(24, 58, 34, 18, 20, false); Square(24, 80, 63, 14, 17, false); Square(24, 95, 83, 9, 13, false); Square(-14, 60, 35, 19, 21, false); Square(-14, 85, 65, 15, 18, true); Square(-14, 101, 88, 10, 14, false); Gaff(-16, 50, 32, 28); Sprit(42, 0.42); Jib(X + 30, 44, 24, 88, 36, 40); Jib(X + 16, 38, 24, 70, 32, 36); byte bl = g.C(0x2a282e); Flag(-14, 107, 18, 9, bl, wh, true); Flag(24, 101, 12, 5, bl, red, false);
        }
        // the fore-and-aft sail behind the last mast
        void Gaff(double x, double y1, double y0, double len) { R(x, y0, 0, x - len, y0 + 1, 0, 0.9, 0.7, mast[1]); R(x, y1, 0, x - len * 0.72, y1 + len * 0.42, 0, 0.8, 0.6, mast[1]); if (a["sails"] == 2) return; double wind = a["wind"] / 5.0; if (a["sails"] == 1) { for (double t = 0; t < 1; t += 0.03) O(x - len * t, y0 + 1.6 + t, 0, 1.4, Frac(t * 7) < 0.2 ? rope : s0); return; } F(x - len, y0, -1, x, y1 + len * 0.42, 6, (px, y, z) => { double t = (x - px) / len, top = y1 + t / 0.72 * len * 0.42; double e = 1 - (y - y0) / (y1 - y0 + len * 0.42) * 0.28; if (t > e || y > top || y < y0 + 1 + t) return 0; double b = 3.0 * wind * Sin(Clamp(t / e, 0, 1) * PI) * Sin(Clamp((y - y0) / (top - y0), 0, 1) * PI * 0.9 + 0.2); return Abs(z - b) > Max(0.75, 0.62 / u) + 0.3 ? 0 : Torn(px, y) ? 0 : Frac(t * 5) < 0.09 ? s1 : s0; }); }
        void Sloop()
        {
            Set(12, 18, 5, 2, 0.58, 1.9, 4, 1.9, 0.08, 13, 8, 4, 8, 9, 2.4); Hull(9, false); Stem(0.9); ShipName(Top(-X) - 2.4, 6); Rudder(15); double y = Deck(-10); Bx(-28, y - 1, -6.4 * w, 6, y + 5.4, 6.4 * w, wh); Bx(-29, y + 5.4, -7.2 * w, 7, y + 6.6, 7.2 * w, mast[1]); for (double x = -24; x < 4; x += 7) foreach (int s in new[] { -1, 1 }) F(x - 1.8, y + 1, s > 0 ? 6.0 * w : -6.8 * w, x + 1.8, y + 4.6, s > 0 ? 6.8 * w : -6.0 * w, (px, py, z) => { double q = Sqrt(Sq(px - x) + Sq(py - y - 2.8)); return q < 1.7 ? q > 1.0 ? trim : glass : 0; }); Bx(-28.6, y, -2, -27.6, y + 5, 2, h1); Hatch(26, 3.4, 3); Wheel(-38); Bx(-56, y - 1, -8 * w, -50, y + 2, 8 * w, h1); Mast(14, 104, 1.6); Shrouds(14, 78, 0); Gaff(12, 62, 28, 58); if (a["sails"] == 0) F(-24, 64, -1, 13, 98, 5, (px, py, z) => { double t = (13 - px) / 36; double lo = 64 + t * 22, hi = 96 - t * 9; return t > 0 && py > lo && py < hi && t < 1 && Abs(z - 1.6 * Sin(t * PI) * a["wind"] / 5.0) < Max(0.75, 0.62 / u) + 0.2 ? s0 : 0; }); Sprit(26, 0.22); Jib(X + 16, 30, 14, 94, 20, 28); Jib(X + 2, 27, 14, 74, 16, 27); Flag(14, 105, 13, 5, g.C(0x3a5f96), wh, false); Flag(-X + 1, Top(-X) + 5, 11, 7, g.C(0x3a5f96), wh, true, 7); foreach (int s in new[] { -1, 1 }) { double h = Half(30, Top(30) - 1); F(26, 20, s > 0 ? h : -h - 1.6, 34, 28, s > 0 ? h + 1.6 : -h, (px, py, z) => { double q = Sqrt(Sq(px - 30) + Sq(py - 23.4)); return q < 3.2 && q > 1.7 ? Frac(Atan2(py - 23.4, px - 30) / (PI / 2) + 0.25) < 0.4 ? red : wh : 0; }); } Rail(-58, -30, 3.4); Rail(20, 48, 3.4);
        }
        void Junk()
        {
            Set(16, 21, 7, 13, 0.80, 5, 6, 2.6, 0.0, 12, 8, 7, 9, 10, 3.4); aftX = -26; aftH = 8; aftX2 = -46; aftH2 = 6; foreX = 46; foreH = 3; Hull(9, false); Bulkhead(aftX, Deck(0), Deck(aftX - 1), true); Bulkhead(aftX2, Deck(aftX - 5), Deck(aftX2 - 1), true); Transom(20, Top(-X) - 2 - Named, 2, true); ShipName(Top(-X) + 0.2, 9); Rudder(22); Rail(-58, -48, 2.8); Rail(-44, -28, 2.8); foreach (int s in new[] { -1, 1 }) { double h = Half(46, 24); F(41, 20, s > 0 ? h - 2 : -h - 2, 51, 30, s > 0 ? h + 2 : -h + 2, (x, y, z) => { double q = Sqrt(Sq(x - 46) + Sq(y - 24.6)); double hh = Half(x, y); return hh > 0 && Abs(Abs(z) - hh) < 1.0 && z * s > 0 && q < 3.6 ? q < 1.7 ? black : wh : 0; }); Lantern(-X, Top(-X) + 1, s * 8); } Hatch(8, 6, 4.4); Barrels(24); Mast(34, 78, 1.5); Mast(2, 104, 2.1); Mast(-36, 76, 1.4); Batten(34, 72, 34, 12, 16); Batten(2, 98, 32, 19, 24); Batten(-36, 72, 44, 11, 14); Flag(2, 105, 15, 6, trim1, red, true); Flag(34, 79, 10, 4.6, trim1, red, true); Flag(-36, 77, 9, 4.4, trim1, red, true);
        }
        // fan-like sail with battens; ahead of the mast it is short, behind long
        void Batten(double x, double top, double low, double front, double back) { if (a["sails"] == 2) return; if (a["sails"] == 1) { for (int i = 0; i < 6; i++) R(x + front * 0.6, low + i * 1.5, 1.6, x - back, low + i * 1.5 + 1, 1.6, 0.9, 0.9, i % 2 == 0 ? s0 : mast[1]); return; } double wind = a["wind"] / 5.0; F(x - back - 6, low, -2, x + front, top + 4, 8, (px, y, z) => { double t = (x + front * 0.7 - px) / (front * 0.7 + back + 4); if (t < 0 || t > 1) return 0; double lift = y - t * 7 * (1 - (y - low) / (top - low) * -0.6), v = (lift - low) / (top - low - 4); if (v < 0 || v > 1) return 0; double lead = 0.06 + 0.10 * v * v, tail = 0.80 + 0.20 * Sin(Min(1, v * 1.2) * PI * 0.62) - Max(0, v - 0.8) * 1.6; if (t < lead || t > tail) return 0; double k = v * 6, f = Frac(k); double b = 1.8 + 3.2 * wind * Sin(Clamp((t - lead) / (tail - lead), 0, 1) * PI) + 0.7 * Sin(f * PI); if (Abs(z - b) > Max(0.75, 0.62 / u) + 0.25) return f < 0.12 && z > b && z < b + 1.6 ? mast[1] : 0; return Torn(px, y) ? 0 : f < 0.14 ? mast[1] : t > tail - 0.03 ? s2 : (int)k % 2 == 0 ? s0 : s1; }); double tm = front * 0.7 / (front * 0.7 + back + 4); for (int i = 0; i < 6; i++) { double v = (i + 0.07) / 6, yy = low + v * (top - low - 4) + tm * 7 * (1 + 0.6 * v), lead = 0.06 + 0.10 * v * v, b = 2.0 + 3.2 * wind * Sin(Clamp((tm - lead) / (0.96 - lead), 0, 1) * PI); Bx(x - 0.8, yy, 0, x + 0.8, yy + 1, b + 0.8, mast[1]); } }
        void Airship()
        {
            Set(13, 21, 5, 6, 0.6, 2.4, 4.6, 2.2, 0.16, 15, 8, 4, 8, -5, 4); aftX = -26; aftH = 7; Hull(10, false); Stem(1); Bulkhead(aftX, Deck(0), Deck(aftX - 1), true); Transom(17, Top(-X) - 2 - Named, 2, true); ShipName(Top(-X) + 0.2, 7); Rail(-58, -29, 2.8); Rail(26, 48, 2.8); Stairs(aftX, Deck(-10), Deck(aftX - 1), 6); Wheel(-36); Hatch(8, 6, 4); Ports(16, -14, 28, 4, a.On("guns")); Beak(false); Lantern(-X - 1, Top(-X) + 1, 0); Lantern(X + 16, Sheer(X) + 4, 0); double cy = 74, rx = 66, r0 = 23 * Sqrt(w); F(-rx, cy - r0, -r0, rx, cy + r0, r0, (x, y, z) => { double t = x / rx, r = r0 * Sqrt(Max(0, 1 - Pow(Abs(t), 2.4))) * (x > 0 ? 1 : 1 - 0.10 * t * t), q = Sqrt(Sq(y - cy) + z * z); double th = Max(1.7, 1.5 / u), ta = (Abs(x) + th) / rx, rb = ta >= 1 ? 0 : r0 * Sqrt(1 - Pow(ta, 2.4)) * (x > 0 ? 1 : 1 - 0.10 * ta * ta); if (q > r || q < Min(r - th, rb)) return 0; if (Torn(x, y + z)) return 0; double an = Atan2(z, y - cy) / (2 * PI) * 12; bool rib = Abs(Frac(x / 14.6 + 0.5) - 0.5) < Max(0.05, 0.035 / u); double e = Sqrt(Sq((x - 4) / (r0 * 0.62)) + Sq((y - cy) / (r0 * 0.62))); if (e < 1.2) { byte m = Emblem((z > 0 ? -1 : 1) * (x - 4) / (r0 * 0.62), (y - cy) / (r0 * 0.62), 1.9); if (m != 0) return m; } return rib ? trim : Frac(an) < 0.07 ? s1 : Abs(t) > 0.80 ? s2 : (int)Floor(an + 24) % 2 == 0 ? s0 : s1; });
            R(rx - 3, cy, 0, rx + 5, cy, 0, 1.6, 0.7, trim1); foreach (int s in new[] { -1, 1 }) { F(-rx - 7, cy - 1.0, s > 0 ? 1 : -28, -34, cy + 1.0, s > 0 ? 28 : -1, (x, y, z) => { double az = Abs(z), t = (-34 - x) / (rx - 27); return az < 8 + t * 20 && x < -40 - (az - 10) * 0.42 && Abs(y - cy) < Max(0.7, 0.6 / u) ? Frac(az / 4.6) < 0.18 ? trim : s2 : 0; }); } F(-rx - 7, cy - 26, -1, -34, cy + 28, 1, (x, y, z) => { double ay = Abs(y - cy), t = (-34 - x) / (rx - 27); return ay > 1 && ay < 8 + t * 20 && x < -40 - (ay - 10) * 0.42 && Abs(z) < Max(0.7, 0.6 / u) ? Frac(ay / 4.6) < 0.18 ? trim : s2 : 0; }); foreach (double x in new[] { -46.0, -30, -14, 2, 18, 34, 48 }) foreach (int s in new[] { -1, 1 }) { double t = x / rx, r = r0 * Sqrt(Max(0, 1 - Pow(Abs(t), 2.4))); double yb = Top(x) - 1, h = Half(x, yb); if (h < 1.6) h = 1.6; Line(g, I(x * u), I(yb * u), I(s * (h - 0.6) * u), I(x * u), I((cy - r * 0.62) * u), I(s * r * 0.72 * u), rope); }
            // propellers on both sides and one behind
            foreach (int s in new[] { -1, 1 }) { double h = Half(-40, 16); R(-40, 16, s * (h - 1), -40, 16, s * (h + 9), 1.0, 1.0, mast[1]); R(-36, 16, s * (h + 9), -45, 16, s * (h + 9), 2.0, 1.5, trim, true); Prop(-46, 16, s * (h + 9), 8.4); } if (a.On("flags")) Flag(-X + 1, Top(-X) + 5, 12, 7, red, trim1, true, 9);
        }
        void Prop(double x, double y, double z, double r) => F(x - 1.2, y - r, z - r, x + 1.2, y + r, z + r, (px, py, pz) => { double q = Sqrt(Sq(py - y) + Sq(pz - z)), t = Atan2(py - y, pz - z); if (q < 1.6) return trim1; if (q > r) return 0; double f = t / (PI / 2); f = (f - Round(f)) * (PI / 2) * q; return Abs(f) < Max(0.75 / u, 0.7 + 1.3 * q / r) && Abs(px - x - f * 0.3) < Max(0.8, 0.7 / u) ? q > r - 1.6 ? trim : mast[1] : 0; });
        void Boat()
        {
            Set(20, 20, 7, 4, 0.62, 2.2, 5, 1.9, 0.0, 12, 5, 4, 4, 7, 0.4); wall = 0.2; Hull(8, true, false); Stem(1.4); foreach (double x in new[] { -46.0, -20, 8, 36 }) { double h = Half(x, 13); Bx(x - 4, 12.4, -h + 0.6, x + 4, 14, h - 0.6, dk0); if (x > -40) Bx(x - 1.2, 3, -1.2, x + 1.2, 12.4, 1.2, h2); } F(-50, 2, -10, 44, 4.6, 10, (x, y, z) => Half(x, 4) > Abs(z) + 1.4 && Frac(z / 5.4 + 0.5) > 0.16 && y > 3.0 ? dk1 : 0); for (double x = -40; x < 48; x += 11) for (double y = Keel(x) + 2; y < Sheer(x) - 0.6; y += 0.4 / u) { double h = Half(x, y); if (h > 1) foreach (int s in new[] { -1, 1 }) Bx(x - 0.9, y, s * (h - 2.2) - 0.8, x + 0.9, y + 0.5, s * (h - 2.2) + 0.8, h2); } ShipName(Top(-X) - 3, 9); foreach (int s in new[] { -1, 1 }) { double x = -4, h = Half(x, 19); O(x, Sheer(x) + 1, s * (h - 1), 1.3, iron); if (a["sails"] == 1) { R(-44, 15.6, s * 5, 34, 15.6, s * 3.4, 1.1, 1.0, mast[1]); R(34, 15.6, s * 3.4, 52, 16.4, s * 2.4, 2.2, 1.8, mast[2]); } else { R(x + 6, 19, s * 3, x - 6, 14.4, s * (h + 24), 1.2, 1.1, mast[1]); R(x - 6, 14.4, s * (h + 24), x - 11, 12.4, s * (h + 38), 2.2, 2.6, mast[2]); } } if (a.On("flags")) { Lathe(g, 48 * u, 0, new[] { Keel(46) * u + 6 * u, 3 * u, Keel(46) * u + 12 * u, 3 * u }, h1); Lantern(37, 17, 0); }
        }
        void Gondola()
        {
            Set(7.4, 10, 13, 18, 0.0, 1.7, 1.7, 1.8, 0.0, 10, 10, 10, 13, 4, 0.8); Hull(7, false); byte gold = trim1, pil = red, pil1 = g.C(0xc04a3c); foreach (int s in new[] { -1, 1 }) for (double x = -X + 6; x < X - 6; x += 0.5 / u) { double y = Top(x), h = Half(x, y - 0.4); if (h > 0) Bx(x, y - 1.0, s * h - 0.6, x + 0.6, y + 0.2, s * h + 0.6, gold); } double tx = X - 2, ty = Top(X) - 3; F(X - 8, ty - 6, -0.9, X + 7, ty + 13, 0.9, (x, y, z) => { double v = (y - ty) / 12; double cx = X - 1 + 3.4 * Sin(v * 2.2); if (v < -0.4) return 0; if (v < 0.74 && Abs(x - cx) < 1.5) return iron == 0 ? iron : g.C(0xb9bdc4); if (v > 0.70 && Sqrt(Sq(x - X - 0.2) + Sq(y - ty - 10.4)) < 3.2 && x < X + 3) return g.C(0xb9bdc4); return v > 0.06 && v < 0.66 && x > cx && x < cx + 4.4 && Frac(v * 9) < 0.5 ? g.C(0xb9bdc4) : 0; }); for (int i = 0; i < 26; i++) { double t = i / 25.0 * 5; O(-X + 1 - 3 * Sin(t * 0.7) * (1 - i / 40.0), Top(-X) - 1 + i * 0.36, 0, 1.0, gold); } Bx(-12, 8, -6 * w, -5, 11, 6 * w, pil); Bx(-15, 8, -6 * w, -12, 18, 6 * w, pil1); Bx(-15.6, 17.4, -5 * w, -11.8, 19, 5 * w, gold); foreach (int s in new[] { -1, 1 }) { Bx(4, 8, s * 4 * w - 1.4, 8, 10.6, s * 4 * w + 1.4, pil); Bx(3, 10.6, s * 4 * w - 1.4, 4.2, 15, s * 4 * w + 1.4, pil1); } R(-30, Top(-30) - 1.4, -Half(-30, Top(-30) - 0.6) + 0.8, -29.4, 20.6, -7.6, 0.9, 0.9, mast[1]); R(-36, 34, -4, -20, 1, -13, 0.7, 0.7, mast[1]); R(-20, 1, -13, -17, -3, -14.6, 1.4, 1.3, mast[2]); Lantern(22, Deck(22), 0); if (a["sails"] == 0) { foreach (double x in new[] { -18.0, 2 }) foreach (int s in new[] { -1, 1 }) R(x, Deck(x), s * 6 * w, x, 26, s * 6 * w, 0.6, 0.6, gold); F(-20, 25, -7.4 * w, 4, 32, 7.4 * w, (x, y, z) => { double t = z / (7.4 * w), top = 31 - t * t * 5; return y < top && y > top - Max(1.1, 1.1 / u) - 1.4 * Abs(t) || Abs(z) > 7.4 * w - 1 && y > 24 && y < 27 && Frac(x / 3) < 0.6 ? Frac(x / 6) < 0.5 ? s0 : s2 : 0; }); }
        }

        void Wreck(double k)
        {
            if (!g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++) { byte c = g.Get(x, y, z); if (c == 0 || c == s0 || c == s1 || c == s2 || c == mast[0] || c == mast[1] || c == rope) continue; double n = Noise(x / (6.5 * u) + 90, y / (5.0 * u) + z / (7.0 * u) + 90, seed + 4), v = y / (u * 40.0); if (n < k * 0.42 * (0.6 + 0.6 * Min(1, v))) g.Set(x, y, z, 0); else if (n < k * 0.42 + 0.10 && c != trim && c != trim1) g.Set(x, y, z, h2); }
        }
        void Below()
        {
            int b = a["base"]; if (b == 2) return; if (b == 0) { byte p0 = g.C(0x5a3d27), p1 = g.C(0x6e4c31); double ground = -5; if (kind == 8) { Bx(-40, -20, -14, 40, -17, 14, p0); Bx(-38, -17, -12, 38, -16, 12, p1); foreach (int s in new[] { -1, 1 }) R(s * 22, -16, 0, s * 22, Keel(s * 22) + 1, 0, 1.6, 1.3, trim, true); return; } double L = kind == 4 || kind == 10 ? 34 : 40, W = Max(9, B * w * 0.9); if (kind == 4 || kind == 10) ground = -7; Bx(-L - 6, ground - 3, -W, L + 6, ground, W, p0); Bx(-L - 4, ground, -W + 2, L + 4, ground + 1, W - 2, p1); foreach (int s in new[] { -1, 1 }) { double x = s * L * 0.66; F(x - 2, ground + 1, -W + 2, x + 2, 9, W - 2, (px, y, z) => { double h = H(px, y); if (h >= 0 && Abs(z) < h + 0.2) return 0; double lim = Half(px, Min(8.4, y + 1.0)); return y < 0.6 || Abs(z) < (lim < 0 ? 3 : lim + 3.0) && Abs(z) < W - 2 && y < 8.4 ? Abs(px - x) > 1.2 ? p1 : p0 : 0; }); } return; }
            byte w0 = g.C(0x3f7ca8), w1 = g.C(0x5a97bf), w2 = g.C(0x2f658f), fo = g.C(0xdfeaf0); if (kind == 8) { byte c0 = g.C(0xf0f3f6), c1 = g.C(0xd9e2ea); for (int i = 0; i < 15; i++) { double x = -56 + 8 * i + 4 * Hash(i, 1, seed), z = 22 * (Hash(i, 2, seed) - 0.5) * 2, r = 9 + 6 * Hash(i, 3, seed); F(x - r, -16, z - r, x + r, -4 + r * 0.5, z + r, (px, y, pz) => Sq((px - x) / r) + Sq((y + 10) / (r * 0.62)) + Sq((pz - z) / r) < 1 && H(px, y) < Abs(pz) ? y < -11 ? c1 : c0 : 0); } R(0, -9, 0, 0, 1, 0, 2, 2, c0); return; }
            double hx = X + 14, hz = B * w + (kind == 4 ? 30 : 16), wl = Max(2, water); F(-hx, wl - 6, -hz, hx, wl + 3, hz, (x, y, z) => { double e = Pow(Abs(x / hx), 4) + Pow(Abs(z / hz), 4); if (e > 1) return 0; double h = H(x, y); double q = wl + 1.0 * Sin(x * 0.18 + z * 0.10 + seed) + 0.8 * Sin(z * 0.30 - x * 0.07); if (y > q) return 0; if (h >= 0 && Abs(z) < h - 0.6) return 0; double hw = H(x, wl), side = Abs(z) - Max(0, hw); bool foam = y > q - Max(1.1, 1.1 / u) && (hw >= 0 && side < 1.6 + (x > 40 ? 2.4 : 0) || x < -X + 6 && Abs(z) < 10 && Noise(x / 3 + 60, z / 2 + 60, seed) > 0.55 || q > wl + 1.35); return foam ? fo : y < q - 2.4 ? w2 : Noise(x / 7 + 60, z / 4 + 60, seed) > 0.60 ? w1 : w0; }); g.Fill(-hx * u, (wl - 6) * u, -4 * u, hx * u, (wl - 5) * u, 4 * u, (x, y, z) => Pow(Abs(x / u / hx), 4) < 0.98 && g.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) == 0 ? w2 : 0);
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
