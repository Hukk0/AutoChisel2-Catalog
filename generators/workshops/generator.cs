using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class WorkshopGenerator : IShapeGenerator
{
    public string Name => "Workshops";
    public string DisplayName => Lang.L("Workshops and machines", "Мастерские и механизмы");
    public string Description => Lang.L(
        "Forge, anvil, grindstone, carpenter's bench, pole lathe, loom, spinning wheels, potter's wheel, bottle kiln, printing press, water wheels, trip hammer, sawmill, millstones, beam engine, tannery, bloomery, dye works, cooper's shop, treadwheel crane, water screw, metal lathe, drill press and sewing machine. Wood, metal, stone and paint, a roof over the place, the ground, a sign. 100 % is life size, 16 voxels per block.",
        "Кузница, наковальня, точило, верстак, токарный станок, ткацкий станок, прялки, гончарный круг, бутылочная печь, печатный станок, водяные колёса, водяной молот, пилорама, жернова, паровая машина, кожевня, сыродутная печь, красильня, бондарня, кран с колесом, водоподъёмный винт, токарный станок по металлу, сверлильный станок и швейная машина. Дерево, металл, камень и краска, навес, земля, вывеска. 100 % — настоящий размер, 16 вокселей на блок.");

    static readonly string[] Kinds = {
        "Forge|Blacksmith's forge|Кузница", "Anvil|Anvil on a stump|Наковальня на пне", "Grindstone|Grindstone|Точило", "Bench|Carpenter's bench|Верстак столяра", "Lathe|Pole lathe|Токарный станок с жердью", "Loom|Loom|Ткацкий станок", "Saxony|Spinning wheel|Самопрялка", "GreatWheel|Great spinning wheel|Большая прялка",
        "Potter|Potter's wheel|Гончарный круг", "Kiln|Bottle kiln|Бутылочная печь", "Press|Printing press|Печатный станок", "Overshot|Water wheel, water from above|Водяное колесо, вода сверху", "Undershot|Water wheel, water from below|Водяное колесо, вода снизу", "TripHammer|Trip hammer|Водяной молот", "Sawmill|Sawmill|Пилорама", "Millstones|Millstones|Жернова",
        "Steam|Beam engine|Паровая машина", "Tannery|Tannery|Кожевня", "Bloomery|Bloomery furnace|Сыродутная печь", "Dyer|Dye works|Красильня", "Cooper|Cooper's shop|Бондарня", "Crane|Treadwheel crane|Кран с колесом", "Screw|Water screw|Водоподъёмный винт",
        "Engine|Metal lathe|Токарный станок по металлу", "Drill|Drill press|Сверлильный станок", "Sewing|Sewing machine|Швейная машина" };
    //                                    forge anvil grind bench lathe loom saxon great pott  kiln press over  under trip  saw   mill  steam tann  bloom dyer  coop  crane screw engin drill sew
    static readonly double[] LifeSize = { 1.00, 0.80, 0.80, 0.95, 0.90, 0.95, 0.62, 0.55, 0.75, 1.10, 0.75, 1.10, 1.10, 0.95, 0.85, 0.80, 1.20, 0.85, 0.90, 0.85, 0.90, 1.60, 0.90, 0.85, 0.75, 0.80 };
    static readonly int[] Natural = { 50, 76, 64, 78, 70, 80, 62, 76, 70, 46, 66, 52, 54, 60, 62, 64, 52, 70, 62, 60, 66, 44, 60, 56, 60, 64 };   // life size: a table is a block high
    static readonly string[] Woods = { "Oak|Oak|Дуб", "Dark|Dark oak|Тёмный дуб", "Pine|Pine|Сосна", "Red|Red wood|Красное дерево", "Grey|Old grey wood|Старое серое дерево", "White|Whitewashed|Белёное" };
    static readonly int[] WoodRgb = { 0x9c6f40, 0x674a33, 0xc29b62, 0x86472f, 0x8d8579, 0xd8cfbd };
    static readonly string[] Metals = { "Iron|Black iron|Чёрное железо", "Steel|Steel|Сталь", "Bronze|Bronze|Бронза", "Brass|Brass|Латунь", "Copper|Copper|Медь", "Rust|Rusty iron|Ржавое железо" };
    static readonly int[] MetalRgb = { 0x4b4d55, 0x8c949e, 0x8a6a3c, 0xc79a3e, 0xb06a42, 0x8a5237 };
    static readonly string[] Stones = { "Auto|Auto|Авто", "Grey|Grey stone|Серый камень", "Sand|Sandstone|Песчаник", "Brick|Red brick|Красный кирпич", "Basalt|Basalt|Базальт", "White|White limestone|Белый известняк", "Clay|Clay|Глина" };
    static readonly int[] StoneRgb = { 0x8f8f8d, 0xc4a878, 0xa6533c, 0x565860, 0xd6d0c2, 0xb98258 };
    static readonly string[] Accents = { "Auto|Auto|Авто", "Red|Red|Красный", "Blue|Blue|Синий", "Green|Green|Зелёный", "Yellow|Yellow|Жёлтый", "Violet|Violet|Фиолетовый", "Orange|Orange|Оранжевый", "White|White|Белый", "Black|Black|Чёрный" };
    static readonly int[] AccentRgb = { 0xa93a32, 0x35639c, 0x3f7a4c, 0xd9a93a, 0x75508f, 0xcf7431, 0xe7e1d3, 0x3a3a42 };
    static readonly string[] Shelters = { "None|None|Нет", "LeanTo|Lean-to roof|Односкатный навес", "Gable|Gabled roof|Двускатный навес", "Hip|Hipped roof|Четырёхскатный навес", "Awning|Striped awning|Полосатый тент" };
    static readonly string[] Roofs = { "Shingles|Shingles|Дранка", "Thatch|Thatch|Солома", "Clay|Clay tiles|Черепица", "Slate|Slate|Сланец", "Boards|Boards|Доски" };
    static readonly int[] RoofRgb = { 0x7d6248, 0xcaa655, 0xb0553a, 0x59636f, 0x94704a };
    static readonly string[] Grounds = { "Auto|Auto|Авто", "None|None|Нет", "Planks|Planks|Доски", "Flags|Flagstones|Плиты", "Cobbles|Cobbles|Булыжник", "Grass|Grass|Трава", "Earth|Trodden earth|Утоптанная земля" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("size", "Size, % (100: as in life)", "Размер, % (100: как в жизни)", 100, 40, 800), Menu("wood", "Wood", "Дерево", Woods), Menu("metal", "Metal", "Металл", Metals), Menu("stone", "Stone", "Камень", Stones), Menu("accent", "Paint, cloth, glaze", "Краска, ткань, глазурь", Accents),
        Menu("shelter", "Roof over it", "Навес", Shelters), Menu("roof", "Roofing", "Кровля", Roofs), Menu("ground", "Ground", "Земля", Grounds, 1), Check("live", "Fire burns, water flows", "Огонь горит, вода течёт", true), Check("tools", "Tools and goods around", "Инструменты и товары вокруг", true),
        new ShapeParameter { Id = "text", Label = Lang.L("Sign", "Вывеска"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" }, Slider("seed", "Random seed", "Случайное число", 1, 1, 9999) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Works(new Args(p, Parameters)).Build();

    sealed class Works
    {
        readonly Args a; Pen g = new Pen(); readonly int kind, seed, stone; readonly double u; readonly bool live, tools, brick; double room = -1, flueX, flueZ; Action<double> flue;
        readonly byte[] W, D, P; readonly byte i0, i1, i2, s0, s1, s2, sj, c0, c1, c2, rope, hide0, hide1, clay, clay1, coal, ember, flame, wat0, wat1, foam, paper, ink, straw, straw1, bark, steel, steel1, cream, dark, flour, grass, grass1, earth;
        readonly byte[] many;
        public Works(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; u = a["size"] / 100.0 * Natural[kind] / 100.0 * LifeSize[kind]; live = a.On("live"); tools = a.On("tools");
            int w = WoodRgb[a["wood"]]; W = g.Wood(w); D = g.Wood(Tint(w, a["wood"] == 1 ? 0.78 : 0.70)); P = g.Wood(0xdcb67c);
            int m = MetalRgb[a["metal"]]; i0 = g.C(m); i1 = g.C(Tint(m, a["metal"] == 0 ? 1.55 : 1.2)); i2 = g.C(Tint(m, 0.72)); steel = g.C(0xb4bcc6); steel1 = g.C(0x858e99);
            stone = a["stone"] == 0 ? new[] { 1, 1, 2, 1, 1, 1, 1, 1, 1, 3, 1, 1, 1, 1, 1, 2, 1, 1, 6, 3, 1, 1, 1, 1, 1, 1 }[kind] : a["stone"]; brick = stone == 3; int s = StoneRgb[stone - 1]; s0 = g.C(s); s1 = g.C(Tint(s, 1.1)); s2 = g.C(Tint(s, 0.88)); sj = g.C(Tint(s, brick ? 0.76 : 0.78));
            int c = a["accent"] == 0 ? new[] { 1, 1, 1, 1, 1, 2, 1, 2, 2, 2, 1, 3, 3, 1, 1, 1, 3, 1, 1, 2, 1, 1, 1, 3, 2, 1 }[kind] : a["accent"]; int r = AccentRgb[c - 1]; c0 = g.C(r); c1 = g.C(Tint(r, 1.2)); c2 = g.C(Tint(r, 0.74));
            rope = g.C(0xb89a62); hide0 = g.C(0x9a6740); hide1 = g.C(0x74492c); clay = g.C(0xb8694a); clay1 = g.C(0xc98062); coal = g.C(0x2b2a2e); ember = g.C(0xf0641e); flame = g.C(0xffb930); wat0 = g.C(0x4682a8); wat1 = g.C(0x6aa6c4); foam = g.C(0xdfeef2);
            paper = g.C(0xf1e9d3); ink = g.C(0x33291f); straw = g.C(0xd4b056); straw1 = g.C(0xb8923f); bark = g.C(0x5f4836); cream = g.C(0xe9dfc6); dark = g.C(0x232226); flour = g.C(0xf3efe4); grass = g.C(0x6f9447); grass1 = g.C(0x84a856); earth = g.C(0x86684a);
            many = new byte[8]; for (int i = 0; i < 8; i++) many[i] = i == 0 ? c0 : g.C(AccentRgb[(c - 1 + i * 3) % 8]);
        }
        static int I(double v) => (int)Round(v);
        static int Mod(int v, int m) => (v % m + m) % m;
        static double Frac(double v) => v - Floor(v);
        static double Mix(double p, double q, double t) => p + (q - p) * t;
        double Px => 1 / u;                                                         // one voxel in units
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void Bm(double x0, double y0, double z0, double x1, double y1, double z1, byte[] w) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Beam(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), w); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void St(double x0, double y0, double z0, double x1, double y1, double z1, double t, byte[] w, double flat = 1) => Strut(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(1.05, t * u), w, flat);
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c, double ry = 0, double rz = 0) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, (ry > 0 ? ry : r) * u), Max(0.8, (rz > 0 ? rz : r) * u), c);
        void L(double x, double y, double z, double[] prof, byte c, double hollow = 0, Func<double, double, byte> paint = null) { var q = (double[])prof.Clone(); for (int i = 0; i < q.Length; i++) q[i] = i % 2 == 1 ? q[i] <= 0 ? 0 : Max(0.7, q[i] * u) : (q[i] + y) * u; Lathe(g, x * u, z * u, q, c, hollow <= 0 ? 0 : Max(1, hollow * u), paint == null ? null : (h, t) => paint(h / u - y, t)); }
        // a round body along an axis (0: x, 1: y, 2: z), its radius by the place along the axis; f gets the way from the middle, the angle, the place
        void Spin(int axis, double x, double y, double z, double from, double to, double r, Func<double, double> rad, Func<double, double, double, int> f)
        {
            double mid = (from + to) / 2, half = Max((to - from) / 2, 0.5 / u);
            int Do(double p, double q, double d) { if (Abs(d - mid) > half) return 0; double w = Sqrt(p * p + q * q), m = rad == null ? r : rad(d); return w <= m || m > 0 && w <= 0.72 / u ? f(w, Atan2(q, p), d) : 0; }
            double k = r + 1 / u, lo = mid - half, hi = mid + half; if (axis == 0) F(x + lo, y - k, z - k, x + hi, y + k, z + k, (px, py, pz) => Do(pz - z, py - y, px - x)); else if (axis == 1) F(x - k, y + lo, z - k, x + k, y + hi, z + k, (px, py, pz) => Do(px - x, pz - z, py - y)); else F(x - k, y - k, z + lo, x + k, y + k, z + hi, (px, py, pz) => Do(px - x, py - y, pz - z));
        }
        void Turn(double x, double y, double z, int turn, Action draw, bool flip = false) { var was = g; g = was.At(I(x * u), I(y * u), I(z * u), turn, flip); draw(); g = was; }
        // stone in courses; along and up in voxels
        byte Masonry(double t, double y) { int ch = Max(brick ? 2 : 3, I((brick ? 2.6 : 4.4) * u)), bl = Max(5, I((brick ? 5.4 : 8.6) * u)), v = (int)Floor(y), row = (int)Floor(v / (double)ch), k = (int)Floor(t) + (row & 1) * (bl / 2); if (Mod(v, ch) == 0 || Mod(k, bl) == 0) return sj; double r = Hash((int)Floor(k / (double)bl), row, seed); return r < 0.2 ? s1 : r > 0.8 ? s2 : s0; }
        byte Stone(double x, double y, double z) => stone == 6 ? s0 : Masonry((x + z) * u, y * u);
        void Wall(double x0, double y0, double z0, double x1, double y1, double z1) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u), bx = I(x1 * u), by = I(y1 * u), bz = I(z1 * u); for (int x = ax; x < bx; x++) for (int y = ay; y < by; y++) for (int z = az; z < bz; z++) g.Set(x, y, z, stone == 6 ? s0 : Masonry(x + z + 0.5, y + 0.5)); }
        // an opening with a round head from z0 to z1; inside: the colour of its back
        void Arch(double x, double y0, double z0, double z1, double hw, double h, double rise, byte back, byte rim) { double e = Max(1.6, 1.05 / u); F(x - hw - e, y0, z0, x + hw + e, y0 + h + rise + e, z1, (px, py, pz) => { double ax = Abs(px - x), yy = py - y0; bool In(double q) => yy < h ? ax < hw + q : Sq(ax / (hw + q)) + Sq((yy - h) / (rise + q)) < 1; if (In(0)) return pz > z1 - Max(1, 1.01 / u) && back > 0 ? back : -1; return rim > 0 && In(e) && pz < z0 + Max(1.6, 1.01 / u) ? rim : 0; }); }
        void Pic(double x, double y, double z, double cell, double depth, string[] rows, Func<char, byte> color) { int n = rows.Length, m = rows[0].Length, ax = I((x - m * cell / 2) * u), ay = I(y * u), w = Max(m, I(m * cell * u)), h = Max(n, I(n * cell * u)), d = Max(1, I(depth * u)), az = I(z * u); for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) { char c = rows[n - 1 - j * n / h][m - 1 - i * m / w]; if (c != '.') for (int k = 0; k < d; k++) g.Set(ax + i, ay + j, az + k, color(c)); } }
        byte Ink(char c) => c switch { 'i' => i0, 'j' => i1, 'w' => D[0], 'v' => W[0], 's' => steel, 't' => steel1, 'c' => c0, 'r' => rope, 'k' => dark, _ => i0 };
        static readonly string[] HammerPic = { "iiiiii", "iiiiii", "..ww..", "..ww..", "..ww..", "..ww..", "..ww..", "..ww.." }, TongsPic = { "i..i", "i..i", ".ii.", ".ii.", "i..i", "i..i", "i..i", "i..i", "i..i" }, ShoePic = { ".iii.", "ii.ii", "i...i", "i...i", "ii.ii" }, AxePic = { "ss.w.", "ssssw", "ssssw", "ss.w.", "...w.", "...w.", "...w.", "...w.", "...w." }, SickPic = { ".sss..", "s...s.", ".....s", ".....s", "....s.", "...w..", "...w.." },
            SawPic = { "sssssssss.ww.", "ssssssssswwww", ".ssssssssw..w", "...sssssswwww", "......sss.ww." }, SquarePic = { "s.......", "s.......", "s.......", "s.......", "wwwwwwww", "wwwwwwww" }, ChiselPic = { "ww", "ww", "ww", "ss", "ss", "ss" }, FilePic = { "w", "w", "s", "s", "s", "s" }, KnifePic = { "w....w", "wssssw", ".ssss." }, CompassPic = { "..i..", "..i..", ".i.i.", ".i.i.", "i...i", "i...i" };
        void Hang(double x, double y, double z, double cell, string[] pic) { double h = pic.Length * cell; Bx(x - 0.5, y - 0.6, z, x + 0.5, y + 0.6, z + 1.2, i2); Pic(x, y - h, z, cell, 1, pic, Ink); }
        void Flames(double x, double y, double z, double r, double h, int n, int salt = 0) { if (!live) return; for (int i = 0; i < n; i++) { double b = i * 2.4 + salt, q = i == 0 ? 0 : r * 0.62 * Sqrt(i / (double)n), hh = h * (i == 0 ? 1 : 0.45 + 0.35 * Hash(i, salt, seed)), rr = Max(1.05 / u, r * (i == 0 ? 0.42 : 0.30)), px = x + q * Cos(b), pz = z + q * Sin(b); L(px, y, pz, new[] { 0, rr * 0.8, hh * 0.22, rr, hh * 0.6, rr * 0.55, hh, 0 }, i % 2 == 0 ? flame : ember); } }
        void Coals(double x, double y, double z, double rx, double h, double rz) => F(x - rx, y, z - rz, x + rx, y + h, z + rz, (px, py, pz) => { double q = Sq((px - x) / rx) + Sq((pz - z) / rz) + Sq((py - y) / h); if (q > 1) return 0; return live && Noise(px * 0.55 + 40, pz * 0.55 + 40, seed + 5) > 0.5 && Sq((px - x) / rx) + Sq((pz - z) / rz) < 0.6 ? ember : coal; });
        void Log(double x0, double y0, double z0, double x1, double y1, double z1, double r) { double dx = x1 - x0, dy = y1 - y0, dz = z1 - z0, k = 1.01 / u / Sqrt(dx * dx + dy * dy + dz * dz); R(x0, y0, z0, x1, y1, z1, r, r, P[0], true); R(x0 + dx * k, y0 + dy * k, z0 + dz * k, x1 - dx * k, y1 - dy * k, z1 - dz * k, r, r, bark, true); }
        void Stump(double x, double z, double r, double h, bool band = false) { Spin(1, x, 0, z, 0, h, r * 1.18, y => r * (y < h * 0.2 ? 1.18 - 0.9 * y / h : 1), (q, t, y) => y > h - 1.01 / u ? q > r - Max(0.9, 1.01 / u) ? bark : Mod((int)(q * u / Max(1.6, 1.6 * u)), 2) == 0 ? P[0] : P[2] : band && Abs(y - h * 0.72) < Max(0.9, 0.5 / u) ? i0 : bark); }
        void Barrel(double x, double y, double z, double r, double h, byte fill = 0) { int n = Max(8, (int)(r * u * 1.5)); double hoop = Max(1, 1.01 / u); Spin(1, x, y, z, 0, h, r, d => r * (0.84 + 0.16 * Sin(PI * Clamp(d / h, 0, 1))), (q, t, d) => { double m = r * (0.84 + 0.16 * Sin(PI * Clamp(d / h, 0, 1))); if (q < m - Max(1.1, 1.05 / u)) return d > h - Max(1.4, 1.05 / u) ? 0 : d > h - Max(2.8, 2.1 / u) ? fill > 0 ? fill : W[(int)Floor((q * Cos(t) + 99) / Max(2, 2 / u)) % 2 + 1] : W[2]; foreach (double k in new[] { 0.06, 0.28, 0.72, 0.94 }) if (Abs(d - h * k) < hoop / 2) return i0; return W[(int)Floor((t + PI) / (2 * PI) * n) % 2]; }); }
        void Tub(double x, double y, double z, double r, double h, byte fill, bool handle = false) { int n = Max(8, (int)(r * u * 1.5)); Spin(1, x, y, z, 0, h, r, d => r * (0.84 + 0.16 * d / h), (q, t, d) => { double m = r * (0.84 + 0.16 * d / h); if (q < m - Max(0.9, 1.05 / u)) return d > h - Max(1.2, 1.05 / u) ? 0 : fill > 0 ? fill : d < 1.2 ? W[2] : 0; return Abs(d - h * 0.22) < Max(0.45, 0.5 / u) || Abs(d - h * 0.78) < Max(0.45, 0.5 / u) ? i0 : W[(int)Floor((t + PI) / (2 * PI) * n) % 2]; }); if (handle) for (int i = 0; i < 8; i++) { double t0 = PI * i / 8, t1 = PI * (i + 1) / 8; R(x + r * 0.95 * Cos(t0), y + h + r * 0.75 * Sin(t0) - 0.5, z, x + r * 0.95 * Cos(t1), y + h + r * 0.75 * Sin(t1) - 0.5, z, 0.35, 0.35, i0); } }
        void Basket(double x, double y, double z, double r, double h, Action<double> goods = null) { double cell = Max(1.1, 1.01 / u); Spin(1, x, y, z, 0, h, r, d => r * (0.8 + 0.2 * d / h), (q, t, d) => q < r * (0.8 + 0.2 * d / h) - Max(0.9, 1.05 / u) && d > cell ? 0 : d > h - cell ? straw1 : ((int)Floor((t + PI) * r / cell / 1.4) + (int)Floor(d / cell)) % 2 == 0 ? straw : straw1); goods?.Invoke(y + h * 0.55); }
        void Balls(double x, double y, double z, double r, double s, int n, params byte[] c) { for (int i = 0; i < n; i++) { double b = i * 2.4 + 0.4, q = i == 0 ? 0 : r; O(x + q * Cos(b), y + (i == 0 ? s * 0.8 : 0), z + q * Sin(b), s, c[i % c.Length]); } }
        void Sack(double x, double y, double z, double s, byte c, byte open = 0) { L(x, y, z, Smooth(new[] { 0, s * 0.86, s * 0.5, s, s * 1.3, s * 0.95, s * 1.9, s * 0.62, s * 2.2, s * 0.40 }), c); if (open > 0) L(x, y + s * 1.75, z, new[] { 0, s * 0.78, s * 0.35, s * 0.86, s * 0.36, s * 0.5, s * 0.6, 0 }, open); else { L(x, y + s * 2.1, z, new[] { 0, s * 0.42, s * 0.14, s * 0.42, s * 0.2, s * 0.6, s * 0.5, s * 0.7 }, c); Spin(1, x, y + s * 2.1, z, -0.4, 0.4, s * 0.5, null, (q, t, d) => rope); } }
        void Heap(double x, double z, double r, double h, byte c, byte d, int salt = 0) => F(x - r, 0, z - r, x + r, h, z + r, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(pz - z)) / r, m = h * (1 - q * q) * (0.75 + 0.5 * Noise(px / 2.2 + salt, pz / 2.2 + 50, seed + salt)); return q < 1 && py < m ? Hash((int)Floor(px / 1.7), (int)Floor(pz / 1.7) + (int)Floor(py / 1.7) * 31, seed + salt) > 0.6 ? d : c : 0; });
        void Shavings(double x, double z, double r) { Heap(x, z, r, r * 0.35, P[0], P[2], 9); }
        // curls of planed wood
        void Curl(double x, double y, double z, double r) => Spin(2, x, y + r - 0.6 / u, z, 0, r * 1.2, r, null, (q, t, d) => q > r - Max(0.7, 1.05 / u) && !(t > 0.2 && t < 1.2) ? P[1] : 0);
        void Lantern(double x, double y, double z, double s) { Bx(x - s, y, z - s, x + s, y + s * 0.5, z + s, i0); Bx(x - s * 0.7, y + s * 0.5, z - s * 0.7, x + s * 0.7, y + s * 2.4, z + s * 0.7, live ? flame : cream); foreach (int p in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) Bx(x + p * s * 0.75 - 0.4, y, z + q * s * 0.75 - 0.4, x + p * s * 0.75 + 0.4, y + s * 2.4, z + q * s * 0.75 + 0.4, i0); L(x, y + s * 2.4, z, new[] { 0, s * 1.2, s * 0.9, 0.3 }, i0); }
        void Legs(double x0, double z0, double x1, double z1, double h, double t, byte[] w, double splay = 0) { foreach (int p in new[] { 0, 1 }) foreach (int q in new[] { 0, 1 }) { double x = p == 0 ? x0 + t / 2 : x1 - t / 2, z = q == 0 ? z0 + t / 2 : z1 - t / 2; if (splay == 0) Bm(x - t / 2, 0, z - t / 2, x + t / 2, h, z + t / 2, w); else St(x, h, z, x + (p == 0 ? -splay : splay), 0, z + (q == 0 ? -splay : splay), t, w); } }
        void Stool(double x, double z, double r, double h) { for (int i = 0; i < 3; i++) { double b = i * 2 * PI / 3 + 0.6; R(x + r * 0.5 * Cos(b), h - 1, z + r * 0.5 * Sin(b), x + r * 0.95 * Cos(b), 0, z + r * 0.95 * Sin(b), 0.7, 0.6, D[0]); } Spin(1, x, h, z, -1.5, 0, r, null, (q, t, d) => W[1]); }
        // teardrop bellows; the nose looks to -z
        void Bellows(double len, double wide, double open, double nose)
        {
            double Half(double t) => t < 0.62 ? wide / 2 * (0.24 + 0.76 * Pow(t / 0.62, 0.85)) : wide / 2 * Sqrt(Max(0, 1 - Sq((t - 0.62) / 0.40))); double bt = Max(1.4, 1.05 / u);
            F(-wide / 2, 0, 0, wide / 2, bt * 2 + open + 2, len, (x, y, z) => { double t = z / len, w = Half(t), top = bt + 1 + open * t; if (Abs(x) > w || y > top + bt) return 0; if (y < bt || y > top) return W[2]; int k = (int)Floor((y - bt) / Max(1.3, 1.05 / u)); return Abs(x) > w - (k % 2 == 0 ? 0 : Max(0.9, 1.05 / u)) ? k % 2 == 0 ? hide0 : 0 : k % 2 == 0 ? hide0 : hide1; });
            Bm(-0.9, bt + 1 + open, len - 1, 0.9, bt * 2 + 1 + open, len + 5, D); R(0, bt, 0.6, 0, bt, -nose, 1.3, 0.8, i0);
        }
        // London pattern anvil, the horn looks to +x
        void AnvilAt(double x, double y, double z, double len)
        {
            double h = len * 0.46, hw = len * 0.135;
            F(x - len / 2, y, z - hw * 1.6, x + len / 2, y + h, z + hw * 1.6, (px, py, pz) =>
            {
                double X = (px - x) / len, Y = (py - y) / h, Z = Abs(pz - z) / hw;
                if (Y < 0.24) return Abs(X + 0.05) < 0.28 && Z < 1.5 && !(Y < 0.11 && Abs(X + 0.05) < 0.13) ? i0 : 0; if (Y < 0.36) return Abs(X + 0.05) < 0.205 && Z < 1.05 ? i0 : 0; if (Y < 0.56) return Abs(X + 0.05) < 0.15 && Z < 0.74 ? i2 : 0;
                double low = 0.56 + (X < -0.18 ? (-0.18 - X) * 0.9 : 0); if (X >= -0.42 && X <= 0.13) return Y > low && Z < 1 ? Y > 0.88 ? i1 : i0 : 0; if (X > 0.13 && X <= 0.19) return Y > low && Y < 0.88 && Z < 0.95 ? i0 : 0;
                if (X > 0.19) { double t = (X - 0.19) / 0.31, r = Max(0.02, 1 - Pow(t, 1.5)); return Sq((Y - (0.70 + 0.14 * t)) / (0.26 * r + 0.01)) + Sq(Z / (0.92 * r + 0.01)) <= 1 ? i0 : 0; } return 0;
            });
            Bx(x - len * 0.36, y + h - 1.01 / u, z - len * 0.02, x - len * 0.32, y + h, z + len * 0.02, dark);
        }
        void HammerAt(double x, double y, double z, double s) { Bm(x - s * 0.12, y, z - s, x + s * 0.12, y + s * 0.24, z + s * 0.6, W); Bx(x - s * 0.42, y, z + s * 0.6, x + s * 0.42, y + s * 0.36, z + s * 0.95, i1); }
        // pots of the potter: vase, jug, bowl, bottle, amphora, jar with a lid
        void Pot(double x, double y, double z, double h, int shape, byte c, byte band)
        {
            double[] q = (shape % 6) switch { 0 => new[] { 0, 0.20, 0.10, 0.24, 0.42, 0.36, 0.72, 0.22, 0.86, 0.15, 1.0, 0.24 }, 1 => new[] { 0, 0.24, 0.30, 0.36, 0.60, 0.30, 0.82, 0.20, 1.0, 0.25 }, 2 => new[] { 0, 0.20, 0.08, 0.20, 0.30, 0.46, 0.55, 0.56 }, 3 => new[] { 0, 0.24, 0.44, 0.27, 0.62, 0.12, 0.92, 0.10, 1.0, 0.14 }, 4 => new[] { 0, 0.10, 0.20, 0.22, 0.55, 0.34, 0.78, 0.16, 0.92, 0.15, 1.0, 0.21 }, _ => new[] { 0, 0.26, 0.40, 0.38, 0.70, 0.34, 0.78, 0.40, 0.84, 0.30, 0.93, 0.08, 1.0, 0.12 } };
            for (int i = 0; i < q.Length; i++) q[i] *= h; L(x, y, z, Smooth(q, 4), c, 0, (py, t) => band != c && (Abs(py - h * 0.34) < Max(h * 0.05, 0.5 / u)) ? band : c); if (shape % 6 == 1 || shape % 6 == 4) foreach (int s in shape % 6 == 4 ? new[] { -1, 1 } : new[] { 1 }) { R(x + s * h * 0.18, y + h * 0.86, z, x + s * h * 0.46, y + h * 0.78, z, h * 0.04, h * 0.04, c); R(x + s * h * 0.46, y + h * 0.78, z, x + s * h * 0.32, y + h * 0.46, z, h * 0.04, h * 0.04, c); }
            if (shape % 6 != 5) Spin(1, x, y + (shape % 6 == 2 ? h * 0.55 : h), z, -1.01 / u, 0, q[q.Length - 1] * 0.6, null, (r, t, d) => dark);
        }

        public GeneratedShape Build()
        {
            switch (kind) { case 0: Forge(); break; case 1: AnvilStump(); break; case 2: Grindstone(); break; case 3: Bench(); break; case 4: PoleLathe(); break; case 5: Loom(); break; case 6: Saxony(); break; case 7: GreatWheel(); break; case 8: Potter(); break; case 9: Kiln(); break; case 10: Press(); break; case 11: Overshot(); break; case 12: Undershot(); break; case 13: TripHammer(); break; case 14: Sawmill(); break; case 15: Millstones(); break; case 16: Steam(); break; case 17: Tannery(); break; case 18: Bloomery(); break; case 19: Dyer(); break; case 20: Cooper(); break; case 21: Crane(); break; case 22: Screw(); break; case 23: EngineLathe(); break; case 24: Drill(); break; default: Sewing(); break; }
            Level(g.S); Crumbs(g.S, 5); Join(g.S, Max(1, (int)Ceiling(u / 2))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); Shelter(); Paving(); return Done();
        }
        GeneratedShape Done() { GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S; }

        void Forge()
        {
            Wall(-19, 0, -8, 19, 15, 14); Arch(0, 0, -8, 4, 8, 5, 6, dark, s1); foreach (double x in new[] { -5.0, 0, 5 }) Log(x, 2.2, -6, x, 2.2, 3, 2.1); Log(-2.4, 5.8, -5, -2.4, 5.8, 3, 1.9); Log(2.6, 5.8, -6, 2.6, 5.8, 3, 1.9);
            Bx(-21, 15, -10, 21, 17.5, 14, s1); Bx(-11, 16, -5, 11, 17.5, 9, 0); Coals(0, 15.6, 2, 11, 5, 6.6); Flames(0, 19, 2, 6, 13, 6);
            foreach (int s in new[] { -1, 1 }) { Bx(s < 0 ? -19 : 16, 17.5, -8, s < 0 ? -16 : 19, 33, -5, s0); Wall(s < 0 ? -19 : 16, 17.5, 8, s < 0 ? -16 : 19, 33, 14); } Wall(-19, 17.5, 11, 19, 36, 14); Bm(-21.5, 32, -10, 21.5, 36, -6, D); foreach (int s in new[] { -1, 1 }) Bm(s < 0 ? -21.5 : 17.5, 32, -6, s < 0 ? -17.5 : 21.5, 36, 14, D);
            F(-20, 36, -9, 20, 56, 14, (x, y, z) => { double t = (y - 36) / 20, e = Pow(t, 0.8), hw = Mix(20, 7.5, e), zf = Mix(-9, 2, e); if (Abs(x) > hw || z < zf) return 0; return y < 50 && Abs(x) < hw - 3 && z > zf + 3 && z < 11 ? 0 : Stone(x, y, z); }); flue = top => { Bx(-9, 74, 0.5, 9, 78, 15.5, 0); Wall(-7.5, 56, 2, 7.5, top, 14); Bx(-9, top - 4, 0.5, 9, top - 1, 15.5, s1); Bx(-5, top - 4, 4.5, 5, top, 11.5, dark); }; flue(78); flueZ = 8; room = 60;
            R(-3, 19, 0, -15, 20, -11, 0.8, 0.8, i1); if (live) R(-1, 18.6, 1, -4, 19.2, -1.5, 1, 1, ember);
            // two bellows on one rocking pole
            foreach (int q in new[] { 0, 1 }) Turn(23, 17, q == 0 ? -3 : 9.6, 1, () => Bellows(25, 11, q == 0 ? 9 : 2, 5)); foreach (double x in new[] { 25.0, 45 }) { Bm(x - 1.6, 0, -11, x + 1.6, 36, -8, D); Bm(x - 1.6, 0, 16, x + 1.6, 36, 19, D); Bm(x - 1.6, 13, -8, x + 1.6, 16.6, 16, D); Bm(x - 1.6, 33, -8, x + 1.6, 36, 16, W); } foreach (double z in new[] { -11.0, 16 }) Bm(26.6, 33.4, z + 0.4, 43.4, 35.6, z + 2.6, W);
            St(45, 40, -9, 45, 36.6, 17, 2.2, W); R(45, 39, -3, 51, 30, -3, 0.4, 0.4, i0); R(45, 37, 9.6, 51, 24, 9.6, 0.4, 0.4, i0); Bm(43.6, 36, 2.4, 46.4, 41, 5.4, D);
            if (!tools) return; Stump(-6, -27, 6.4, 9, true); AnvilAt(-6, 9, -27, 19); Turn(-6, 9 + 19 * 0.46, -27, 0, () => HammerAt(-4, 0, 0, 4.4)); Hang(-13, 32.5, -11, 0.95, TongsPic); Hang(-7.5, 32.5, -11, 0.95, HammerPic); Hang(9, 32.5, -11, 0.95, ShoePic); Hang(14, 32.5, -11, 0.95, TongsPic);
            Bm(10, 0, -30, 26, 8, -21, D); Bm(11.4, 2, -28.6, 24.6, 8, -22.4, D); Bx(11.4, 6, -28.6, 24.6, 7, -22.4, wat0); Bx(11.4, 7, -28.6, 24.6, 8, -22.4, 0); Bx(13, 0, -30.6, 14.2, 8, -20.4, i0); Bx(21.8, 0, -30.6, 23, 8, -20.4, i0); Heap(-28, -2, 8, 6, coal, dark, 3); R(-24, 5, -4, -32, 14, -9, 0.6, 0.6, W[0]);
        }
        void AnvilStump() { Stump(0, 0, 9, 13, true); AnvilAt(0, 13, 0, 30); double top = 13 + 30 * 0.46; HammerAt(-6, top, 0.5, 6.4); if (live) Bx(0.5, top, -1, 9, top + 1.2, 1, ember); if (!tools) return; Turn(0, 0, 0, 0, () => { Bx(-1, 10.8, -10.2, 1, 12, -8, i0); Pic(0, 3.4, -9.9, 0.95, 1.4, TongsPic, Ink); }); Tub(18, 0, -6, 6, 9, wat0, true); foreach (double x in new[] { -17.0, -13, -9 }) Bx(x - 1.5, 0, -13, x + 1.5, 2, -4, i1); Bx(-15.4, 2, -13, -12, 4, -4, i1); }
        void Grindstone()
        {
            foreach (int s in new[] { -1, 1 }) { Bm(-21, 14, s < 0 ? -7 : 4.4, 21, 17, s < 0 ? -4.4 : 7, W); foreach (int t in new[] { -1, 1 }) St(t * 15, 15, s * 5.7, t * 20, 0, s * 10, 2.6, D); St(-18.4, 5, s * 8.6, 18.4, 5, s * 8.6, 1.6, W); } foreach (int t in new[] { -1, 1 }) Bm(t < 0 ? -20 : 17, 14.4, -4.4, t < 0 ? -17 : 20, 16.6, 4.4, W);
            Bm(-10, 3, -4.2, 10, 9, 4.2, D); Bx(-8.8, 4, -3.2, 8.8, 7.6, 3.2, wat0); Bx(-8.8, 7.6, -3.2, 8.8, 9, 3.2, 0); double rim = Max(1, 1.05 / u); Spin(2, 0, 18, 0, -2.8, 2.8, 12, null, (q, t, d) => q < 1.9 ? D[0] : q > 12 - rim ? s1 : Abs(q - 7) < 0.6 ? s2 : s0); R(0, 18, -9, 0, 18, 9, 1, 1, i0, true); foreach (int s in new[] { -1, 1 }) Bm(-2, 17, s < 0 ? -7 : 4.4, 2, 20, s < 0 ? -4.4 : 7, D);
            Bx(-0.8, 13, -10, 0.8, 18.8, -8.8, i0); R(0, 13.6, -12.4, 0, 13.6, -8.8, 0.7, 0.7, i0); R(0, 13.6, -11.6, 0, 2, -12, 0.5, 0.5, D[0]); Bm(-2.4, 1, -15, 2.4, 2.4, 9, W); Bm(-6, 0, 8, 6, 1.6, 10, D);
            Bm(-19.4, 17, -1.2, -17, 40, 1.2, D); Bm(-19.4, 38, -1, 1.4, 40, 1, W); St(-17.4, 31, 0, -10, 38.4, 0, 1.3, W); L(0, 31.5, 0, new[] { 0, 0.5, 1.4, 2.6, 5, 2.8 }, i1); R(0, 36, 0, 0, 38, 0, 0.4, 0.4, rope); if (live) R(0, 30, 0, 0, 31.4, 0, 0.35, 0.35, wat1);
            if (!tools) return; Bx(3, 30.2, -0.5, 25, 31.4, 0.5, steel); Bx(3, 31.4, -0.5, 23, 32.2, 0.5, steel1); Bx(25, 29.4, -0.9, 26.4, 33, 0.9, i0); Bx(26.4, 30.4, -0.6, 31, 32, 0.6, hide1); O(31.8, 31.2, 0, 1.2, i0); Bm(24, 17, -1, 26, 30.2, 1, D); Bm(19, 14.4, -1.6, 28, 17, 1.6, W); Tub(24, 0, -8, 4.4, 7, wat0, true); Turn(-24, 0, -5, 0, () => { Bx(-4, 0, -4, 4, 6, 4, W[1]); R(0, 6, 0, 0, 9, 0, 0.6, 0.6, W[0]); Pic(0, 6, 0, 1, 1, AxePic, Ink); });
        }
        void Bench()
        {
            Bm(-25, 14, -9, 25, 17, 3, W); Bm(-25, 14, 3, 25, 15.4, 8, D); Bm(-25, 14, 8, 25, 17, 9.4, W); Legs(-22, -7.6, 22, 8, 14, 3.6, D); Bm(-22, 3, -6, 22, 5, 6.6, W); foreach (int s in new[] { -1, 1 }) Bm(s < 0 ? -21.6 : 18.6, 10, -4, s < 0 ? -18.6 : 21.6, 12.6, 5, D); Bm(-18.6, 11, -7, 18.6, 14, -5.4, D);
            Bm(9, 5, -13, 21, 16.6, -10.6, W); R(15, 11, -10, 15, 11, -18, 1.3, 1.3, i0); R(11, 11, -18, 19, 11, -18, 0.7, 0.7, D[1]); Bm(24, 11, -9, 28, 17, -2, W); R(28, 13.6, -5.4, 33, 13.6, -5.4, 1, 1, i0); R(32.6, 10, -5.4, 32.6, 17.4, -5.4, 0.6, 0.6, D[0]);
            Bx(-22, 17, -7, 14, 18.4, 0, P[1]); Bm(-10, 18.4, -5.4, 3, 21, -1.6, D); Bx(-5, 21, -4.2, -3.8, 23.4, -2.8, steel); Bm(-9, 21, -4.2, -7, 24, -2.8, D); Bx(1, 21, -4.2, 2.4, 23, -2.8, W[0]); Curl(-1.5, 21, -4.4, 1.6); Curl(8, 18.4, -5, 1.3); Curl(17, 17, -4, 1.5);
            foreach (int s in new[] { -1, 1 }) Bm(s < 0 ? -25 : 22.6, 0, 9.4, s < 0 ? -22.6 : 25, 48, 11.6, D); Bm(-25, 23, 10, 25, 45, 11.4, W); for (double y = 27.4; y < 45; y += 4.4) Bx(-22.6, y, 10, 22.6, y + Max(0.5, 1.01 / u), 10 + 1.01 / u, W[2]); Bm(-26, 45, 9, 26, 47, 12.4, D); Bm(-22, 17, 8.4, 22, 19.4, 9.4, D);
            if (!tools) return; Hang(-14, 43, 8.8, 1.15, SawPic); Hang(2, 43.6, 8.8, 1.05, HammerPic); Hang(9.5, 43.6, 8.8, 1.05, AxePic); Hang(18.4, 43, 8.8, 1.05, CompassPic); Hang(-15, 33, 8.8, 1.05, SquarePic); for (int i = 0; i < 6; i++) Hang(-2 + i * 3.6, 33.4, 8.8, 0.95, i % 2 == 0 ? ChiselPic : FilePic);
            Bm(-19, 5, -4, -8, 10, 4, D); Bx(-18, 9, -3, -9, 10, 3, i1); for (int i = 0; i < 3; i++) Bx(-4, 5 + i * 1.6, -4 + i * 0.6, 16, 6.6 + i * 1.6, 4 - i * 0.6, P[i % 3]); Turn(-6, 17, 5, 0, () => { Bm(-3, 0, -1.2, 3, 3.4, 1.2, D); Bm(-0.6, 0.8, -6, 0.6, 2, -1.2, W); });
            for (int i = 0; i < 4; i++) St(27.5 + i * 1.5, 0, 6 - i * 1.4, 27.5 + i * 0.3, 52 - i * 5, 11.4 - i * 0.4, 1.7, P, 1.0); Shavings(-6, -15, 7); Shavings(6, -13, 4.5); Curl(-14, 0, -13, 1.8); Curl(0, 0, -19, 1.6);
        }
        void PoleLathe()
        {
            foreach (int s in new[] { -1, 1 }) { double x = s * 18; Bm(x - 1.8, 0, -1.8, x + 1.8, 24, 1.8, D); St(x, 17, 0, x, 0, -10, 2.2, D); St(x, 17, 0, x, 0, 10, 2.2, D); Bm(-20, 16, s < 0 ? -4.4 : 1.8, 20, 19.4, s < 0 ? -1.8 : 4.4, W); Bm(s * 11 - 1.8, 11, -1.7, s * 11 + 1.8, 26, 1.7, D); Bm(s * 11 - 1.2, 14, -5, s * 11 + 1.2, 15.6, 5, W); R(s * 9.4, 23.4, 0, s * 7.6, 23.4, 0, 0.8, 0.4, i0); }
            Spin(0, 0, 23.4, 0, -8.4, 8.4, 3.4, d => { double t = d / 8.4; return t < -0.8 ? 1.5 : t < -0.62 ? 2.6 : t < -0.5 ? 1.6 : t < 0.05 ? 1.7 + 1.7 * Sin((t + 0.5) / 0.55 * PI) : t < 0.2 ? 1.6 : t < 0.34 ? 2.9 : t < 0.5 ? 1.7 : t < 0.8 ? 2.3 : 1.5; }, (q, t, d) => P[0]); Spin(0, 0, 23.4, 0, 1, 2.6, 2.4, null, (q, t, d) => rope);
            Bm(-13, 19.4, -6, 13, 21, -4.8, W); foreach (int s in new[] { -1, 1 }) Bm(s * 12 - 0.8, 17, -6, s * 12 + 0.8, 20, -3.6, D); R(-3, 21.6, -5, -5, 20.6, -15, 0.7, 0.8, D[0]); R(-3, 21.6, -5, -2.6, 22.6, -2.8, 0.6, 0.5, steel);
            Bm(-23, 0, 16, -19.4, 44, 19.6, D); St(-21, 28, 17, -21, 0, 28, 2, D); double px = -21, py = 43, pz = 18; for (int i = 1; i <= 10; i++) { double t = i / 10.0, x = Mix(-21, 1.8, t), z = Mix(18, 0, t), y = 43 + 9 * Sin(t * 1.9) - 2 * t; R(px, py, pz, x, y, z, 1.5 - 0.8 * t, 1.4 - 0.8 * t, D[1]); px = x; py = y; pz = z; } R(-27, 41, 22.8, -21, 43, 18, 1.5, 1.5, D[1]); R(1.8, py, 0, 1.8, 25, 0, 0.35, 0.35, rope); R(1.8, 22, -1.6, 1.4, 3, -7, 0.35, 0.35, rope); Bm(-1, 1.4, -15, 3.6, 2.8, 8, W); Bm(-8, 0, 7, 10, 1.6, 9.4, D);
            if (!tools) return; Shavings(0, -13, 6); Shavings(7, -8, 4); Bm(26, 0, -4, 28.4, 34, 8, D); Bm(44, 0, -4, 46.4, 34, 8, D); foreach (double y in new[] { 3.0, 14, 25 }) Bm(28.4, y, -4, 44, y + 1.6, 8, W); for (int i = 0; i < 3; i++) { L(32 + i * 5.4, 4.6, 2, new[] { 0, 1.6, 1.4, 1.6, 2, 0.8, 4, 1.6, 6, 0.9, 7.4, 1.5 }, P[i % 2]); L(31.4 + i * 5, 26.6, 2, new[] { 0, 1.2, 0.8, 1.2, 3, 2.4, 3.2, 2.4 }, P[(i + 1) % 2]); } L(33, 15.6, 2, new[] { 0, 1.6, 1, 1.6, 4, 4, 4.4, 4 }, P[0], 1); L(40.4, 15.6, 2, new[] { 0, 1.4, 1, 1.4, 5, 2.8, 5.4, 2.6 }, P[2]); Log(-34, 2.4, -8, -34, 2.4, 10, 2.4); Log(-29, 2.4, -7, -29, 2.4, 9, 2.4); Log(-31.4, 6.4, -8, -31.4, 6.4, 8, 2.2);
        }
        void Loom()
        {
            foreach (int s in new[] { -1, 1 }) { double x = s * 18; Bm(x - 1.7, 0, -13, x + 1.7, 36, -9.6, D); Bm(x - 1.7, 0, 11, x + 1.7, 36, 14.4, D); Bm(x - 1.5, 34, -15, x + 1.5, 37.4, 17, W); Bm(x - 1.4, 13, -19, x + 1.4, 16, 19, W); Bm(x - 1.4, 2, -9.6, x + 1.4, 4.4, 11, W); St(x, 26, -10, x, 34.6, -2, 1.6, W); St(x, 26, 12, x, 34.6, 4, 1.6, W); Bm(x - 1.5, 0, -19, x + 1.5, 13, -16.4, D); Bm(x - 1.5, 0, 17, x + 1.5, 13, 19.4, D); }
            foreach (double z in new[] { -11.4, 12.6 }) Bm(-16.4, 34.4, z - 1.4, 16.4, 37, z + 1.4, W); Bm(-17, 34.6, 1, 17, 37, 4.4, D); R(-19, 17.4, -18, 19, 17.4, -18, 1.3, 1.3, W[1], true); R(-19, 17.4, 18, 19, 17.4, 18, 1.3, 1.3, W[1], true); R(-20, 8, -14.6, 20, 8, -14.6, 1.4, 1.4, W[1], true); R(-20, 9, 14, 20, 9, 14, 1.4, 1.4, W[1], true); Spin(0, 0, 8, -14.6, -13, 13, 2.8, null, (q, t, d) => Weave(d, t * 2.6)); Spin(0, 0, 9, 14, -13, 13, 3.6, null, (q, t, d) => Yarn(d)); foreach (int s in new[] { -1, 1 }) Spin(0, 0, 9, 14, s * 14 - 0.6, s * 14 + 0.6, 5, null, (q, t, d) => D[0]);
            // the cloth, the reed, the threads
            double cy = 18.6; int hx = I(13 * u), z0 = I(-18.6 * u), z1 = I(-5 * u), zr = I(-4 * u), zb = I(18.4 * u), y0 = I(cy * u); for (int x = -hx; x < hx; x++) { double X = (x + 0.5) / u; for (int z = z0; z < z1; z++) g.Set(x, y0, z, Weave(X, z / u)); double yy = 9.6, n = Max(1, (cy - yy) * u); for (int y = I(yy * u); y <= y0; y++) g.Set(x, y, I(Mix(-17.2, -19.6, (y - yy * u) / n) * u), Weave(X, y / u + 7)); bool up = Mod(x, 2) == 0; if (u > 1.1 && Mod(x, 2) == 1 && Mod((x - 1) / 2, 1) != 0) continue; int zs = I(5 * u), ys = y0 + (up ? 1 : -1) * Max(1, I(2 * u)); Line(g, x, y0, z1, x, ys, zs, Yarn(X)); Line(g, x, ys, zs, x, y0, zb, Yarn(X)); Line(g, x, y0, zb, x, I(10 * u), I(17.4 * u), Yarn(X)); }
            foreach (int s in new[] { -1, 1 }) Bm(s * 15 - 0.8, 14, -4.4, s * 15 + 0.8, 35, -2.6, W); Bm(-15.4, 14, -5, 15.4, 17.4, -2.4, D); Bm(-15.4, 22, -5, 15.4, 24.4, -2.4, D); for (int x = -hx; x < hx; x += 2) for (int y = I(17.4 * u); y < I(22 * u); y++) g.Set(x, y, zr, steel1); Bm(-16.4, 33.6, -4.8, 16.4, 35.2, -2.4, W);
            for (int k = 0; k < 4; k++) { double z = 0.4 + k * 2.6, d = k % 2 == 0 ? 1.4 : -1.4; Bm(-14.4, 23.4 + d, z, 14.4, 24.8 + d, z + 1.1, W); Bm(-14.4, 11.4 + d, z, 14.4, 12.8 + d, z + 1.1, W); for (int x = -hx + k % 2; x < hx; x += 2) for (int y = I((12.8 + d) * u); y < I((23.4 + d) * u); y++) if (g.Get(x, y, I((z + 0.4) * u)) == 0) g.Set(x, y, I((z + 0.4) * u), cream); foreach (int s in new[] { -1, 1 }) { R(s * 10, 24.6 + d, z + 0.5, s * 10, 32, 2.8, 0.35, 0.35, rope); R(s * 6, 11.6 + d, z + 0.5, (k - 1.5) * 3.4, 3 + (d > 0 ? 2 : 0), z, 0.35, 0.35, rope); } } foreach (int s in new[] { -1, 1 }) Spin(2, s * 10, 32.6, 2.8, -1.4, 1.4, 1.9, null, (q, t, d) => D[0]); for (int k = 0; k < 4; k++) St((k - 1.5) * 3.4, 1.4 + (k % 2 == 0 ? 2 : 0), -12, (k - 1.5) * 3.4, 1.4, 10, 1.7, W, 0.7); Bm(-8, 0, 9, 8, 2.4, 11, D);
            if (!tools) return; Bm(-13, 11, -31, 13, 13, -24.4, W); foreach (int s in new[] { -1, 1 }) Bm(s * 11 - 1, 0, -31, s * 11 + 1, 11, -24.4, D); Bx(-3, 19.4, -9, 4, 21, -7, D[0]); Bx(-1.6, 20, -8.8, 2.4, 21, -7.2, c1); Basket(26, 0, -9, 5.4, 6.4, y => Balls(26, y + 1.4, -9, 3, 2.1, 5, c0, cream, many[1], many[2], many[3])); Turn(26, 0, 6, 0, () => { Bm(-5, 0, -1, -3.4, 34, 1, D); Bm(3.4, 0, -1, 5, 34, 1, D); Bm(-6, 0, -5, -2.6, 2, 5, D); Bm(2.6, 0, -5, 6, 2, 5, D); Bm(-6, 31, -0.8, 6, 32.6, 0.8, W); for (double y = 10; y < 30.5; y += 1.01 / u) Bx(-3.6, y, -1.8, 3.6, y + 1.01 / u, -0.8, Weave(y - 20, 3)); Bm(-6, 9, -1.4, 6, 10.4, 1, W); });
        }
        byte Yarn(double x) { int k = Mod((int)Floor((x + 60) / 2.6), 5); return k == 0 ? c0 : k == 2 ? c2 : cream; }
        byte Weave(double x, double v) { double q = Mod((int)Floor(v * u + 5000), Max(1, I(12 * u))) / u, w = Abs((x + 60) % 6 - 3); if (q < 1.4) return c0; if (q < 2.4) return cream; if (q < 3.4) return c2; double t = Abs(q - 7.7); return w + t < 2.2 ? c1 : w + t < 3.4 ? cream : Abs(x) > 11.6 ? c0 : c2; }
        // a spoked wheel, its axle along z
        void Spokes(double x, double y, double z, double r, double half, double rim, double hub, int n, double bar, byte[] w, byte tyre = 0) => Spin(2, x, y, z, -half, half, r, null, (q, t, d) => { if (q > r - Max(rim, 1.3 / u)) return tyre > 0 && q > r - Max(0.8, 1.05 / u) ? tyre : Mod((int)Floor((t + PI) / (PI / 3)), 2) == 0 ? w[1] : w[2]; if (q < hub) return w[0]; if (Abs(d) > Max(half * 0.55, 0.51 / u)) return 0; double b = 2 * PI / n, e = t - Round(t / b) * b; return Abs(Sin(e) * q) < Max(bar * (0.85 + 0.35 * Sin(q / r * 9)), 0.72 / u) ? w[0] : 0; });
        void Saxony()
        {
            St(-19, 19, 0, 19, 11, 0, 7, W, 0.34); foreach (int s in new[] { -1, 1 }) R(14, 11, s * 2, 18, 0, s * 10, 1.1, 0.8, D[0]); R(-14, 17, 0, -20, 0, 0, 1.2, 0.8, D[0]); Spokes(9, 29, 0, 14, 1.3, 2.4, 2.2, 12, 0.8, W); foreach (int s in new[] { -1, 1 }) { L(9, 12, s * 3.6, new[] { 0, 1.2, 2, 1.5, 4, 0.9, 8, 1.3, 12, 0.8, 16, 1.2, 18.6, 1.0, 19.4, 0.6 }, D[0]); } R(9, 29, -4.4, 9, 29, 4.4, 0.7, 0.7, i0, true);
            Bm(-15.4, 20, -5.4, -12, 21.8, 5.4, D); foreach (int s in new[] { -1, 1 }) L(-13.6, 21.6, s * 4.6, new[] { 0, 0.9, 1.4, 1.2, 3, 0.7, 7, 1.1, 10, 0.8, 11, 1.1, 12, 0.5 }, D[0]); R(-13.6, 29.6, -5.4, -13.6, 29.6, 5.4, 0.55, 0.55, i0, true); Spin(2, -13.6, 29.6, 0, -2.4, 3, 2.2, d => 1.4 + 0.8 * Sin((d + 2.4) / 5.4 * PI), (q, t, d) => c0); Spin(2, -13.6, 29.6, 0, -0.5, 0.5, 2.6, null, (q, t, d) => D[1]); foreach (int s in new[] { -1, 1 }) { Bm(-13.6 + s * 3 - 0.4, 28.8, -4, -13.6 + s * 3 + 0.4, 30.2, 3, D); Bm(Min(-13.6, -13.6 + s * 3), 28.8, 3, Max(-13.6, -13.6 + s * 3), 30.2, 4, D); }
            R(9, 43, 0, -13.6, 32, 0, 0.3, 0.3, cream); R(9, 15, 0, -13.6, 27.2, 0, 0.3, 0.3, cream); R(-19, 19, 0, -25, 20.4, 0, 0.8, 0.9, D[0]); O(-25.4, 20.4, 0, 1.4, D[1]);
            L(-5, 15, -4.4, new[] { 0, 0.9, 3, 1.1, 5, 0.6, 30, 0.6, 38, 0.6 }, D[0]); Bm(-6, 14.6, -5.4, -4, 16, 3, D); L(-5, 35, -4.4, Smooth(new[] { 0, 1.2, 3, 3.6, 8, 3.8, 13, 2.2, 17, 0.6 }), cream); Spin(1, -5, 42, -4.4, -0.6, 0.6, 4.2, null, (q, t, d) => c0); Spin(1, -5, 48, -4.4, -0.5, 0.5, 2.8, null, (q, t, d) => c0); R(-6, 36, -5, -13.6, 29.8, -5.6, 0.3, 0.3, cream);
            R(9, 26, -5.4, 9, 26, -4, 0.6, 0.6, i0); R(9, 26, -5, 4, 3, -6, 0.4, 0.4, D[0]); Bm(-2, 1.4, -9, 10, 2.8, -4, W); R(-17, 1.8, 0, 17, 1.8, -8, 0.6, 0.6, D[0]);
            if (!tools) return; Stool(-2, 19, 6.4, 12); Basket(-24, 0, -12, 5.4, 6, y => Balls(-24, y + 1.6, -12, 2.9, 2.1, 5, cream, c0, cream, c2, many[1])); Turn(24, 0, -13, 0, () => { O(0, 3, 0, 5, cream, 3.4, 4); O(5, 2, 1, 3, cream, 2.4, 3); });
        }
        void GreatWheel()
        {
            St(-36, 17, 0, 26, 11, 0, 7, W, 0.34); foreach (int s in new[] { -1, 1 }) R(-30, 16, s * 2, -35, 0, s * 9, 1.2, 0.9, D[0]); R(20, 11, 0, 27, 0, 0, 1.3, 0.9, D[0]); L(13, 11, 4.4, new[] { 0, 2, 3, 2.2, 6, 1.4, 16, 1.8, 24, 1.3, 30, 1.6, 32, 1 }, D[0]); Bm(11.6, 11.6, -1, 14.4, 13.6, 6, D); R(13, 40, -2.4, 13, 40, 6, 0.9, 0.9, i0, true); Spokes(13, 40, 0, 25, 1.7, 1.5, 2.6, 12, 0.7, W);
            L(-29, 16, 0, new[] { 0, 1.8, 3, 1.2, 9, 1.6, 14, 1 }, D[0]); Bm(-30.4, 29, -5, -27.6, 31.4, 5, D); foreach (int s in new[] { -1, 1 }) Bm(-29.8, 31.4, s * 4 - 0.7, -28.2, 37, s * 4 + 0.7, D); R(-29, 35, -14, -29, 35, 5.4, 0.4, 0.4, steel); Spin(2, -29, 35, 0, -1, 1, 1.9, null, (q, t, d) => D[1]); Spin(2, -29, 35, 0, -11, -5.6, 3, d => 0.6 + 2.2 * (d + 11) / 5.4, (q, t, d) => c0); R(13, 65, 0, -29, 36.8, 0, 0.3, 0.3, cream); R(13, 15, 0, -29, 33, 0, 0.3, 0.3, cream);
            if (!tools) return; Basket(-14, 0, -13, 6, 7, y => { O(-14, y + 2, -13, 4.4, cream, 3, 4.4); O(-12, y + 4, -12, 2.6, cream); }); Turn(-6, 14, 0, 0, () => { for (int i = 0; i < 3; i++) R(-6 + i * 1.6, 1.6, -3, -4 + i * 1.6, 1.6, 3, 0.8, 0.8, cream); }); Turn(38, 0, -4, 0, () => { Bm(-1, 0, -1, 1, 22, 1, D); Bm(-5, 0, -1, 5, 1.6, 1, D); Bm(-1, 0, -5, 1, 1.6, 5, D); for (int i = 0; i < 4; i++) { double b = i * PI / 2 + 0.4; R(0, 21, 0, 9 * Cos(b), 21, 9 * Sin(b), 0.6, 0.6, W[1]); R(9 * Cos(b), 17, 9 * Sin(b), 9 * Cos(b), 23, 9 * Sin(b), 0.6, 0.6, W[0]); double e = b + PI / 2; for (int k = 0; k < 3; k++) R(9 * Cos(b), 19 + k, 9 * Sin(b), 9 * Cos(e), 19 + k, 9 * Sin(e), 0.35, 0.35, k == 1 ? c1 : c0); } });
        }
        void Potter()
        {
            Spin(1, 0, 0, 0, 3, 6.4, 14, null, (q, t, d) => q > 14 - Max(1, 1.05 / u) ? i0 : Mod((int)Floor((t + PI) / (PI / 4)), 2) == 0 ? W[1] : W[2]); R(0, 0, 0, 0, 23, 0, 1.4, 1.2, D[0], true); Spin(1, 0, 0, 0, 23, 24.8, 6.2, null, (q, t, d) => D[1]); Bx(-3, 0, -3, 3, 1.6, 3, s0);
            Pot(0, 24.8, 0, 13, 1, clay, clay1); Legs(-18, -13, 18, 13, 24, 3, D); foreach (int s in new[] { -1, 1 }) { Bm(s < 0 ? -18 : 15, 8, -10, s < 0 ? -15 : 18, 10.4, 10, W); Bm(s < 0 ? -18 : 15.4, 21, -13, s < 0 ? -15.4 : 18, 24, 13, W); } Bm(-18, 21, 10.4, 18, 24, 13, W); Bm(-18, 24, -13.6, -8, 25.6, 13.6, W); Bm(-18, 0.4, 10.4, 18, 3, 12.4, W); Bm(-8, 24, 8, 18, 25.6, 13.6, W); Bm(8, 24, -13.6, 18, 25.6, 8, W); Bm(-9, 26.6, 12, 9, 28.4, 21, W); foreach (int s in new[] { -1, 1 }) Bm(s * 7 - 1.2, 0, 18, s * 7 + 1.2, 26.6, 20.4, D);
            L(-13, 25.6, -5, new[] { 0, 1.8, 0.8, 1.8, 3.4, 3.4 }, clay1, 0.9); Spin(1, -13, 25.6, -5, 0.9, 2.4, 2.4, null, (q, t, d) => wat0); O(-13, 27, 4, 3, clay, 2.4); O(-13, 29.4, 4.6, 1.8, clay1); Bx(11, 25.6, -8, 15, 26.4, -7, P[0]); Bx(11, 25.6, -5, 15.6, 26.4, -4.2, steel); Pot(13, 25.6, 3, 7, 2, clay, clay);
            if (!tools) return; foreach (int s in new[] { -1, 1 }) Bm(s < 0 ? -27 : 24.4, 0, 25, s < 0 ? -24.4 : 27, 62, 33, D); Bm(-24.4, 0, 31.8, 24.4, 60, 33, D); foreach (double y in new[] { 4.0, 19, 33, 47 }) Bm(-24.4, y, 25, 24.4, y + 1.6, 32, W); Bm(-28, 61, 24, 28, 63.4, 34, W); int n = 0; foreach (double y in new[] { 5.6, 20.6, 34.6, 48.6 }) for (double x = -19; x < 21; x += 7.6) { int k = n++ * 5 + seed; int sh = Mod(k, 6); byte c = Mod(k, 7) switch { 0 or 3 => c0, 1 => clay, 2 => cream, 4 => c1, 5 => c2, _ => clay1 }; Pot(x, y, 28.6, sh == 2 ? 6.6 : 8.4 + Mod(k, 3), sh, c, c == clay ? cream : c == cream ? c0 : c); }
            Bm(-34, 0, -12, -23, 1.6, 6, W); Pot(-28, 1.6, -7, 13, 4, c0, cream); Pot(-28, 1.6, 2, 9, 0, clay, cream); Heap(28, -8, 6, 6, clay, clay1, 4);
        }
        void Kiln()
        {
            var prof = new[] { 0, 31, 5, 31, 22, 30.4, 36, 27.8, 50, 22.2, 64, 15.4, 78, 11, 90, 9.4, 98, 9.2, 98.2, 10.8, 102, 10.8 }; room = 44; double band = Max(0.7, 0.52 / u);
            L(0, 0, 0, prof, s0, 3.6, (y, t) => { foreach (double q in new[] { 13.0, 27, 40, 53 }) if (Abs(y - q) < band) return i0; return y > 98.1 ? s2 : y > 90 ? sj : stone == 6 ? s0 : Masonry(t * 25 * u + 9000, y * u); });
            F(-9, 3.6, -32, 9, 26, -20, (x, y, z) => { double ax = Abs(x), yy = y - 3.6; bool In(double q) => yy < 13 ? ax < 6.6 + q : Sq(ax / (6.6 + q)) + Sq((yy - 13) / (6.4 + q)) < 1; double r = Sqrt(x * x + z * z); return In(0) ? -1 : In(1.8) && r > 29 && r < 32 ? s1 : 0; }); foreach (var (x, z) in new[] { (-3.7, -22.0), (3.7, -22.0), (0.0, -15.6) }) for (int i = 0; i < 4; i++) Spin(1, x, 3.6 + i * 4.6, z, 0, 4.6, 3.5, null, (q, t, d) => d > 3.9 ? clay1 : live && Hash(i, (int)(x * 3), seed) > 0.55 ? ember : clay); Bx(-9, 0, -37, 9, 1.8, -30, s1); Bx(-7, 1.8, -34, 7, 3.6, -29, s1);
            foreach (double b in new[] { -1.9, -1.2, -0.62, 0.62, 1.2, 1.9 }) { double cx = 31 * Sin(b), cz = -31 * Cos(b), nx = Sin(b), nz = -Cos(b); F(cx - 7, 0, cz - 7, cx + 7, 11, cz + 7, (x, y, z) => { double q = x * nx + z * nz, s = Abs(-x * nz + z * nx), yy = y - 1.4; if (q < 26 || q > 32.6) return 0; bool In(double e) => yy > 0 && (yy < 4 ? s < 2.6 + e : Sq(s / (2.6 + e)) + Sq((yy - 4) / (2.6 + e)) < 1); return In(0) ? q > 28.6 ? -1 : live ? y < 4.6 ? ember : flame : coal : In(1.4) && q > 28 && q < 31.6 ? i0 : 0; }); if (tools && Abs(b) > 0.7 && Abs(b) < 1.5) Heap(nx * 38, nz * 38, 5, 3.6, coal, dark, (int)(b * 10) + 40); }
            if (!tools) return; Turn(-46, 0, -20, 0, () => { foreach (int s in new[] { -1, 1 }) Bm(s * 11 - 1, 0, -3.4, s * 11 + 1, 26, 3.4, D); int n = 0; foreach (double y in new[] { 3.0, 13, 23 }) { Bm(-13, y, -4, 13, y + 1.4, 4, W); for (double x = -9; x < 11; x += 6.2) { int k = n++ * 7 + seed, h = Mod(k, 6); byte c = Mod(k, 5) switch { 0 => c0, 1 => cream, 2 => c1, _ => clay }; Pot(x, y + 1.4, 0, h == 2 ? 6 : 7.4, h, c, c == clay ? cream : c0); } } });
            St(40, 1, -30, 50, 25, -24, 1.5, W); Bx(37, 0, -33, 42.6, 1.4, -27, i1); Turn(44, 0, 8, 0, () => { for (int i = 0; i < 6; i++) Log(-7 + (i < 3 ? i * 6 : 3 + (i - 3) * 6) - (i == 5 ? 9 : 0), 2.8 + (i < 3 ? 0 : i < 5 ? 5 : 9.8), -10, -7 + (i < 3 ? i * 6 : 3 + (i - 3) * 6) - (i == 5 ? 9 : 0), 2.8 + (i < 3 ? 0 : i < 5 ? 5 : 9.8), 12, 2.9); });
        }
        void Press()
        {
            foreach (int s in new[] { -1, 1 }) { double x = s * 15; Bm(x - 2.6, 0, -4, x + 2.6, 54, 4, W); Bm(x - 3.4, 0, -15, x + 3.4, 4, 15, D); St(x, 14, -3, x, 3, -12, 2.4, D); St(x, 14, 3, x, 3, 12, 2.4, D); Bx(x - 3, 47, -4.4, x + 3, 48.4, 4.4, i0); } Bm(-19, 54, -5, 19, 58, 5, D); Bm(-20.4, 58, -6, 20.4, 60, 6, W); Bm(-12.4, 40, -3.4, 12.4, 45.4, 3.4, D); Bm(-12.4, 10, -3.6, 12.4, 14.6, 3.6, D); R(0, 26, 0, 0, 45, 0, 2, 2, i1, true); for (double y = 36; y < 40; y += Max(1.4, 2.02 / u)) Spin(1, 0, y, 0, 0, Max(0.6, 1.01 / u), 2.7, null, (q, t, d) => i0); Bm(-12.4, 30, -3, 12.4, 32, 3, W); Bm(-4, 26, -3.4, 4, 35, 3.4, D); Spin(1, 0, 35, 0, 0, 1.4, 3.2, null, (q, t, d) => i0);
            R(0, 37, 0, 19, 37, -14, 0.8, 0.8, i0); R(14, 37, -10.4, 23, 37, -17, 1.4, 1.2, D[0]); Bm(-9, 22.4, -7, 9, 26, 7, D); Bx(-9, 21.4, -7, 9, 22.4, 7, i1); foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) R(s * 8, 26, t * 5.4, s * 3.4, 31, t * 2.6, 0.35, 0.35, rope);
            foreach (int s in new[] { -1, 1 }) { Bm(s * 8 - 1.2, 14.6, -36, s * 8 + 1.2, 16.8, 18, W); Bm(s * 8 - 1.4, 0, -35, s * 8 + 1.4, 14.6, -32, D); Bm(s * 8 - 1.4, 0, 14.6, s * 8 + 1.4, 14.6, 17.4, D); } Bm(-9.4, 3, -34.4, 9.4, 5, -32.6, W); Bm(-9.4, 12.4, -34.4, 9.4, 14.6, -32.6, W); R(-13, 13, -10, 11, 13, -10, 1.3, 1.3, D[0]); R(11, 13, -10, 12.6, 9, -10, 0.6, 0.6, i0); R(12.6, 9, -10, 15.6, 9, -10, 0.8, 0.8, W[0]);
            // the carriage is out: type in the coffin, the tympan with a sheet stands open
            Bm(-9.6, 16.8, -31, 9.6, 18.4, -8, W); Bm(-9.6, 18.4, -31, 9.6, 20.4, -9, D); Bx(-7.6, 18.4, -29, 7.6, 20.4, -11, steel1); for (double z = -28; z < -12; z += Max(1.6, 2.01 / u)) for (int c = 0; c < 2; c++) for (int x = I((c == 0 ? -7 : 0.8) * u); x < I((c == 0 ? -0.6 : 7) * u); x++) if (Hash(x, I(z * u), seed) > 0.24) g.Set(x, I(20.4 * u) - 1, I(z * u), ink);
            double tl = 20, ta = 1.05; F(-9.6, 20, -44, 9.6, 41, -30, (x, y, z) => { double Y = y - 20.4, Z = z + 31, al = Y * Sin(ta) - Z * Cos(ta), ac = Y * Cos(ta) + Z * Sin(ta); if (al < 0 || al > tl || Abs(ac) > Max(0.9, 0.72 / u)) return 0; if (Abs(x) > 8 || al < 1.6 || al > tl - 1.6) return D[0]; if (Abs(x) > 6.6 || al < 3 || al > tl - 3) return cream; int row = (int)Floor(al / Max(1.5, 1.5 / u)); return row % 2 == 0 && Abs(x) > 0.7 && Abs(x) < 5.8 && Hash((int)Floor(x * u), row, seed) > 0.25 ? ink : paper; });
            if (!tools) return; foreach (int s in new[] { -1, 1 }) { double x = 19.4 + s * 3; R(x, 34, -2, x, 40, -2, 0.7, 0.7, D[0]); Ball(g, x * u, 33 * u, -2 * u, Max(1, 2.8 * u), Max(1, 2.2 * u), Max(1, 2.8 * u), ink); } Bm(17.6, 38, -4, 25, 39.6, 0, W);
            Turn(38, 0, 2, 0, () => { Legs(-11, -7, 11, 7, 19, 2.2, D); for (int i = 0; i < I(24 * u); i++) for (int k = 0; k < I(16 * u); k++) { int h = I((19 + 0.45 * (k / u)) * u), cx = Mod(i, Max(3, I(4 * u))), cz = Mod(k, Max(3, I(4 * u))); for (int y = I(17 * u); y <= h; y++) g.Set(i - I(12 * u), y, k - I(8 * u), y < h ? W[1] : D[1]); if (cx > 0 && cz > 0) g.Set(i - I(12 * u), h, k - I(8 * u), Hash(i, k, seed) > 0.45 ? steel1 : dark); } });
            Turn(-34, 0, 0, 0, () => { Bm(-9, 13, -7, 9, 15, 7, W); Legs(-8, -6, 8, 6, 13, 2, D); Bx(-7, 15, -5, 2, 21, 5, paper); for (double y = 16; y < 21; y += Max(1, 2.01 / u)) Bx(-7, y, -5.1, 2, y + 0.5, 5.1, cream); Bx(3.6, 15, -4, 8, 18, 3, c0); Bx(4, 15.4, -4.4, 8.4, 17.6, -4, paper); L(5.6, 18, 0, new[] { 0, 1.8, 2.6, 1.8, 3, 1 }, ink); }); foreach (int s in new[] { -1, 1 }) Bm(s * 34 - 1, 0, 19, s * 34 + 1, 56, 21, D); R(-34, 53.4, 20, 34, 53.4, 20, 0.4, 0.4, rope); for (int i = 0; i < 6; i++) { double x = -27 + i * 10.8; Bx(x - 4, 41 + i % 2, 19.4, x + 4, 53.4, 20.4, paper); for (double y = 43 + i % 2; y < 52; y += Max(1.4, 2.01 / u)) for (int k = I((x - 3) * u); k < I((x + 3) * u); k++) if (Hash(k, I(y * u), seed + i) > 0.25) g.Set(k, I(y * u), I(19.4 * u), y > 50.4 ? c0 : ink); }
        }
        // a wooden water wheel: closed buckets or flat paddles; the water stands in the buckets that go down on the -x side
        void MillWheel(double x, double y, double z, double r, double half, int n, bool buckets)
        {
            double deep = r * 0.19, b = 2 * PI / n, th = Max(1.0, 1.05 / u);
            Spin(2, x, y, z, -half, half, buckets ? r : r + 1, null, (q, t, d) =>
            {
                double ad = Abs(d); bool side = ad > half - Max(1.5, 1.05 / u); var w = q * Sin(t) < -r * 0.55 ? D : W;
                if (buckets) { if (side && q > r - deep) return q > r - th ? D[0] : w[Mod((int)Floor((t + PI) / b / 2), 2) + 1]; if (q > r - deep - th && q <= r - deep) return D[2]; if (q > r - deep) { double e = (t + PI + (q - r + deep) / deep * b * 0.8) / b; e -= Floor(e); if (e * b * q < th) return w[0]; double deg = t < 0 ? t + 2 * PI : t; return live && deg > 1.75 && deg < 3.75 && q < r - 0.8 ? (int)(deg * 9) % 3 == 0 ? wat1 : wat0 : 0; } }
                else { if (side && q > r - deep - 1.6 && q < r - deep + 1.2) return w[Mod((int)Floor((t + PI) / b / 2), 2) + 1]; double e = t - Round(t / b) * b; if (q > r - deep * 1.5 && Abs(Sin(e) * q) < th * 0.6) return w[0]; if (q > r - deep + 1.2) return 0; }
                if (q < r * 0.10) return D[1]; if (q < r * 0.17) return ad > half - 2.6 ? W[2] : 0; if (ad < half - 3.2 || ad > half - 0.7) return 0; double s = PI / 4, f = t - Round(t / s) * s; return Abs(Sin(f) * q) < Max(1.15, 0.6 / u) ? w[0] : 0;
            });
        }
        void Trough(double x0, double x1, double y, double z, double hw, double h, bool wet) { Bm(x0, y, z - hw, x1, y + 1.4, z + hw, D); foreach (int s in new[] { -1, 1 }) Bm(x0, y, s < 0 ? z - hw - 1.4 : z + hw, x1, y + h, s < 0 ? z - hw : z + hw + 1.4, W); for (double x = x0 + 5; x < x1; x += 13) foreach (int s in new[] { -1, 1 }) Bm(x, y - 1.2, s < 0 ? z - hw - 2.4 : z + hw + 1.4, x + 1.6, y + h + 0.6, s < 0 ? z - hw - 1.4 : z + hw + 2.4, D); if (wet && live) F(x0, y + 1.4, z - hw, x1, y + h - 1.6, z + hw, (px, py, pz) => g.Get((int)Floor(px * u), (int)Floor(py * u), (int)Floor(pz * u)) != 0 ? 0 : Noise(px / 7, pz / 2, seed) > 0.62 ? wat1 : wat0); }
        // a stone channel along x with water up to a height that depends on the place
        void Race(double x0, double x1, double hw, double wall, Func<double, double> level, Func<double, double, double> foamAt) { Bx(x0, 0, -hw - 5, x1, 1.6, hw + 5, s2); foreach (int s in new[] { -1, 1 }) { Wall(x0, 1.6, s < 0 ? -hw - 5 : hw, x1, wall, s < 0 ? -hw : hw + 5); Bx(x0 - 0.6, wall, s < 0 ? -hw - 5.6 : hw - 0.6, x1 + 0.6, wall + 1.6, s < 0 ? -hw + 0.6 : hw + 5.6, s1); } F(x0, 1.6, -hw, x1, wall, hw, (x, y, z) => { double top = level(x) + 0.7 * Noise(x / 5, z / 3, seed); if (y > top) return 0; if (g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) != 0) return 0; return y > top - 1.6 && Noise(x / 2.4, z / 2.1, seed + 9) < foamAt(x, z) ? foam : Noise(x / 6, z / 2.2, seed + 3) > 0.6 ? wat1 : wat0; }); }
        void Overshot()
        {
            double r = 30, cy = 34, hz = 6.4; MillWheel(0, cy, 0, r, hz, 28, true); R(0, cy, -14, 0, cy, 18, 2.4, 2.4, D[0], true); R(0, cy, -14.4, 0, cy, -12, 3, 3, i0, true); if (live) Race(-52, 40, 9.4, 6.6, x => 4.6, (x, z) => x < -6 && x > -34 ? 0.66 : x < -34 ? 0.3 : 0.1); else Race(-52, 40, 9.4, 6.6, x => 0, (x, z) => 0);
            Wall(-24, 0, 14.4, 52, cy + 10, 23); Arch(-12, 0, 14, 23.4, 7, 14, 7, 0, s1); Arch(34, 8, 14, 20, 6, 10, 6, dark, s1); Bx(-25.4, cy + 10, 13, 53.4, cy + 12.6, 24.4, s1); Bx(-6, cy - 5, 12.4, 6, cy + 6, 14.6, s1); room = cy + 14;
            foreach (int s in new[] { -1, 1 }) St(s * 13, 6, -12, s * 1.6, cy - 2, -12, 3.4, D); Bm(-8.4, 18, -13.4, 8.4, 20.8, -10.6, W); Bm(-4, cy - 4.4, -14, 4, cy - 1.6, -10, D);
            double fy = cy + r + 3; Trough(-3, 60, fy, 0, 5, 7, true); foreach (double x in new[] { 22.0, 46 }) { foreach (int s in new[] { -1, 1 }) St(x, fy - 1.2, s * 5, x, s < 0 ? 8 : cy + 12, s < 0 ? -12 : 17, 2.6, D); Bm(x - 1.4, fy - 2.6, -8, x + 1.4, fy, 8, D); } if (live) F(-13, fy - 5, -4.8, -2.6, fy + 5.4, 4.8, (x, y, z) => { double t = (-3 - x) / 9, top = fy + 5 - 9.6 * t * t; return y < top && y > top - 3 && t >= 0 ? Noise(z / 1.6, y / 5, seed) > 0.6 ? foam : wat1 : 0; });
            if (tools) { Sack(30, cy + 12.6, 18.6, 3.4, cream); Sack(38, cy + 12.6, 18.4, 3.2, cream); Barrel(-18, cy + 12.6, 18.6, 4.4, 10); }
        }
        void Undershot()
        {
            double r = 27, cy = 31, hz = 7; MillWheel(0, cy, 0, r, hz, 16, false); R(0, cy, -19, 0, cy, 19, 2.4, 2.4, D[0], true); foreach (int s in new[] { -1, 1 }) R(0, cy, s * 19.4, 0, cy, s * 16.6, 3, 3, i0, true);
            if (live) Race(-56, 60, 10, 13, x => x > 34 ? 11.4 : x > 4 ? 11.4 - (34 - x) * 0.14 : 6.6, (x, z) => x < 6 && x > -34 ? 0.72 : x > 28 && x < 36 ? 0.5 : x < -34 ? 0.32 : 0.12); else Race(-56, 60, 10, 13, x => 0, (x, z) => 0);
            foreach (int s in new[] { -1, 1 }) { foreach (int t in new[] { -1, 1 }) St(t * 14, 14.6, s * 13, t * 1.8, cy - 2, s * 13, 3.6, D); Bm(-9.4, 20, s * 13 - 1.4, 9.4, 23, s * 13 + 1.4, W); Bm(-4.4, cy - 4.6, s * 13 - 2.2, 4.4, cy - 1.8, s * 13 + 2.2, D); Bm(33, 13, s * 11.6 - 1.6, 36.4, 40, s * 11.6 + 1.6, D); Bm(-46, 14.6, s < 0 ? -15 : 10, 56, 15.6, s < 0 ? -10 : 15, s < 0 ? W : D); }
            Bm(33, 37, -15, 36.4, 40.4, 15, W); Bm(33.8, 8.6, -10, 35.6, 27, 10, W); foreach (double y in new[] { 13.0, 21 }) Bx(33.4, y, -10, 33.8 + 1.01 / u, y + 1.2, 10, i0); foreach (int s in new[] { -1, 1 }) Bm(34, 27, s * 4 - 0.8, 35.4, 47, s * 4 + 0.8, D); R(34.7, 41.8, -12, 34.7, 41.8, 12, 1, 1, i0); R(34.7, 41.8, -12.4, 34.7, 46, -15, 0.6, 0.6, i0);
            if (tools) { Bm(-52, 14.6, -9, -46, 16, 9, W); Barrel(46, 15.6, 12.4, 3, 7); Sack(-20, 15.6, -12.6, 2.6, cream); Sack(-26, 15.6, -12.4, 2.6, cream); }
        }
        void TripHammer()
        {
            Bm(-30, 0, -9, 26, 3, 9, D); foreach (int s in new[] { -1, 1 }) { Bm(3, 3, s * 6.4 - 2, 8, 38, s * 6.4 + 2, W); St(16, 3, s * 6.4, 8, 22, s * 6.4, 2.6, D); St(-5, 3, s * 6.4, 3, 22, s * 6.4, 2.6, D); Bx(2.6, 20, s < 0 ? -9 : 4.2, 8.4, 25, s < 0 ? -4.2 : 9, i0); } Bm(1, 38, -9.4, 10, 41.4, 9.4, D); Bm(-19, 21, -2.2, 21, 25, 2.2, W); foreach (double x in new[] { -13.0, -6, 13, 19 }) Bx(x, 20.6, -2.6, x + 1.6, 25.4, 2.6, i0); R(5.5, 23, -7, 5.5, 23, 7, 1.4, 1.4, i1, true); Bm(-24, 39, -1.6, 5, 41, 1.6, W);
            Bx(-27, 18.6, -4, -18.6, 30, 4, i0); Prism(g, 2, -3.4 * u, 3.4 * u, new[] { -27 * u, 18.6 * u, -18.6 * u, 18.6 * u, -20 * u, 14.4 * u, -25.6 * u, 14.4 * u }, i1); Bm(-30, 3, -7, -15.6, 9, 7, W); Bx(-30.6, 5, -7.6, -15, 6.6, 7.6, i0); Bx(-27, 9, -4.6, -18.6, 13, 4.6, i0); if (live) { Bx(-26, 13, -5, -19.6, 14.4, 2, ember); Bx(-24.4, 13.2, -13, -23, 14.2, -5, i1); } else Bx(-26, 13, -5, -19.6, 14.4, 2, i1); R(-23.7, 13.6, -13, -23, 13, -24, 0.7, 0.7, i0);
            // the shaft with cams and the wheel behind
            double sx = 27, sy = 21; R(sx, sy, -9, sx, sy, 38, 2.8, 2.8, D[1], true); for (int i = 0; i < 4; i++) { double b = i * PI / 2 + 0.55; St(sx, sy, 0, sx + 8.2 * Cos(b), sy + 8.2 * Sin(b), 0, 2.4, W); } foreach (double z in new[] { -4.4, 4, 14 }) Spin(2, sx, sy, z, -0.7, 0.7, 3.5, null, (q, t, d) => i0); foreach (double z in new[] { -9.0, 14 }) { Bm(sx - 4, 0, z - 1, sx + 4, 18.2, z + 2, D); } MillWheel(sx, sy + 1, 28, 20, 5, 22, true); foreach (double x in new[] { sx - 14, sx + 14 }) St(x, 0, 38, x < sx ? sx - 1 : sx + 1, sy - 2, 38, 2.6, D);
            Trough(sx - 3, sx + 40, sy + 23, 28, 4, 5.6, true); foreach (double x in new[] { sx + 24, sx + 37 }) foreach (int s in new[] { -1, 1 }) Bm(x - 1.2, 0, 28 + s * 5 - 1.2, x + 1.2, sy + 23, 28 + s * 5 + 1.2, D); if (live) F(sx - 10, sy + 18, 24.4, sx - 2.6, sy + 28, 31.6, (x, y, z) => { double t = (sx - 3 - x) / 6.4, top = sy + 27 - 7 * t * t; return t >= 0 && y < top && y > top - 2.4 ? wat1 : 0; });
            if (!tools) return; Tub(-38, 0, -10, 5.4, 8, wat0, true); for (int i = 0; i < 5; i++) Bx(-42 + (i % 3) * 5, i < 3 ? 0 : 2.4, 2, -38 + (i % 3) * 5, i < 3 ? 2.4 : 4.8, 11, i1); Stool(-24, -26, 4.4, 8); Turn(-8, 0, -14, 0, () => { Heap(0, 0, 6, 3.6, coal, live ? ember : dark, 2); });
        }
        void Sawmill()
        {
            foreach (int s in new[] { -1, 1 }) { double x = s * 19; Bm(x - 2.6, 0, -3.4, x + 2.6, 64, 3.4, D); St(x, 34, 2, x, 0, 18, 3, D); St(x, 34, -2, x, 0, -18, 3, D); St(x, 48, 0, s * 9, 60, 0, 2.4, W); } Bm(-24, 60, -4.4, 24, 65, 4.4, W); Bm(-16.4, 9, -2.4, 16.4, 12, 2.4, W);
            foreach (int s in new[] { -1, 1 }) Bm(s * 13.6 - 1.3, 14, -1.5, s * 13.6 + 1.3, 52, 1.5, W); Bm(-15, 50, -2, 15, 53.4, 2, W); Bm(-15, 13.4, -2, 15, 16.4, 2, W); foreach (double x in new[] { -4.6, 0, 4.6 }) { F(x - 0.5, 16.4, -2, x + 0.5, 50, 2, (px, py, pz) => pz < -1.0 && Mod((int)Floor(py * u), Max(2, I(2 * u))) == 0 ? 0 : steel); Bx(x - 0.9, 49, -1.4, x + 0.9, 51.6, 1.4, i0); }
            // the carriage and the log: what has passed the saws is already in planks
            foreach (int s in new[] { -1, 1 }) { Bm(s * 8 - 1.4, 3, -46, s * 8 + 1.4, 5, 46, D); foreach (double z in new[] { -42.0, -22, 22, 42 }) { Bm(s * 8 - 1.8, 0, z - 1.8, s * 8 + 1.8, 3, z + 1.8, D); } Bm(s * 8 - 1.2, 6.8, -38, s * 8 + 1.2, 9.4, 36, W); foreach (double z in new[] { -32.0, -10, 10, 30 }) Spin(0, s * 8, 6, z, -1, 1, 1.4, null, (q, t, d) => i0); } foreach (double z in new[] { -36.0, -14, 12, 34 }) Bm(-9.4, 9.4, z - 1.6, 9.4, 12, z + 1.6, D);
            F(-9.4, 12, -40, 9.4, 31, 39, (x, y, z) => { double q = Sqrt(Sq(x) + Sq(y - 21.2)), m = 9.2 - 0.02 * z; if (q > m) return 0; if (z < 0.5) foreach (double k in new[] { -4.6, 0, 4.6 }) if (Abs(x - k) < Max(0.45, 0.51 / u)) return 0; if (q > m - Max(1, 1.05 / u)) return bark; return z < -40 + 1.05 / u || z > 39 - 1.05 / u ? Mod((int)(q / Max(1.7, 1.7 / u)), 2) == 0 ? P[0] : P[2] : P[1]; }); foreach (double z in new[] { -30.0, 28 }) foreach (int s in new[] { -1, 1 }) { R(s * 9.6, 11, z, s * 9.2, 24, z, 0.6, 0.6, i0); R(s * 9.2, 24, z, s * 6.4, 27, z, 0.6, 0.5, i0); }
            // the crank below the frame
            Spokes(30, 14, 0, 13, 1.7, 2.4, 2.6, 6, 1.1, W, i0); R(20, 14, 0, 38, 14, 0, 0.1, 0.1, D[0]); R(30, 14, -5, 30, 14, 7, 1.4, 1.4, i0, true); Bm(27.6, 0, 3, 32.4, 12.4, 7, D); R(30, 21, -3, 14, 33, -3, 0.9, 0.9, i1); R(30, 21, -3.4, 30, 21, 1, 1, 1, i0, true); R(14.4, 33, -3.4, 14.4, 33, 1, 1, 1, i0, true);
            if (!tools) return; for (int i = 0; i < 5; i++) for (int k = 0; k < 3; k++) Bm(-40 + k * 4.6, 2 + i * 2.6, -34, -36 + k * 4.6, 3.6 + i * 2.6, 8, P); for (int i = 0; i < 6; i++) foreach (double z in new[] { -28.0, -13, 2 }) Bx(-40.4, i == 0 ? 0 : 1 + i * 2.6 - 0.4, z, -26.4, 2 + i * 2.6, z + 1.6, D[1]); Heap(0, -5, 8, 5, P[0], P[2], 6); Heap(13, 9, 5, 3, P[0], P[2], 7); Log(36, 5, 18, 36, 5, 56, 5); Log(47, 5, 16, 47, 5, 54, 5); Log(41.4, 12.9, 17, 41.4, 12.9, 52, 4.8); Turn(26, 0, -24, 0, () => { Stump(0, 0, 5, 8); Bm(-0.7, 9, -2, 0.7, 10.4, 11, W); Bx(-1, 7, -5, 1, 13, -2, i1); });
        }
        // millstone face with furrows in ten harps
        byte Harp(double q, double t) { double s = PI / 5, e = t - Floor(t / s) * s, w = q * Sin(e); return w - Floor(w / 3.1) * 3.1 < Max(0.8, 1.01 / u) ? s2 : s1; }
        void Millstones()
        {
            foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) { Bm(s * 19 - 2, 0, t * 15 - 2, s * 19 + 2, 24, t * 15 + 2, D); St(s * 17, 15, t * 15, s * 9, 23.4, t * 15, 2, W); } foreach (int t in new[] { -1, 1 }) Bm(-22, 21, t * 15 - 2, 22, 24, t * 15 + 2, D); for (int k = 0; k < 6; k++) Bm(-22, 24, -18 + k * 6, 22, 26.4, -12 + k * 6, k % 2 == 0 ? W : new[] { W[0], W[2], W[1] }); foreach (int s in new[] { -1, 1 }) Bm(s * 19 - 1.6, 4, -13, s * 19 + 1.6, 7, 13, W);
            R(-10, 0, 3, -10, 24, 3, 2, 2, D[0], true); Spin(1, -10, 9, 3, 0, 3, 11, null, (q, t, d) => { if (q > 9.4) { double e = Mod((int)Floor((t + PI) / (2 * PI) * 48), 2); return e == 0 ? P[0] : 0; } if (q > 7.2) return W[1]; if (q < 2.6) return D[0]; double f = t - Round(t / (PI / 2)) * PI / 2; return Abs(Sin(f) * q) < 1.4 ? W[0] : 0; }); R(4, 2, 3, 4, 26, 3, 0.9, 0.9, i1, true); foreach (double y in new[] { 7.0, 13 }) Spin(1, 4, y, 3, 0, 1.4, 3.6, null, (q, t, d) => D[1]); for (int i = 0; i < 8; i++) R(4 + 2.6 * Cos(i * PI / 4), 8, 3 + 2.6 * Sin(i * PI / 4), 4 + 2.6 * Cos(i * PI / 4), 13.6, 3 + 2.6 * Sin(i * PI / 4), 0.6, 0.6, P[0]); Bm(-14, 0, -1, 12, 2.4, 7, D);
            double by = 26.4, cx = 4; Spin(1, cx, by, 0, 0, 4.4, 14, null, (q, t, d) => q > 14 - Max(1, 1.05 / u) && Mod((int)Floor((t + PI) * 14 / 5), 2) == 0 ? s2 : s0); Spin(1, cx, by + 4.4, 0, 0, Max(0.6, 1.01 / u), 13.4, null, (q, t, d) => flour); Spin(1, cx, by + 5.2, 0, 0, 5, 13.6, null, (q, t, d) => q < 2.6 ? d > 4 ? i0 : straw : d > 5 - 1.05 / u ? Harp(q, t) : q > 13.6 - 1.05 / u && d > 1.6 && d < 3 ? i0 : s1);
            Spin(1, cx, by, 0, 0, 12.4, 17.4, null, (q, t, d) => { if (Abs(t + PI / 2) < 0.95) return 0; if (d > 11.2) return q > 12.4 ? W[2] : 0; return q > 15.8 ? Abs(d - 2) < 0.6 || Abs(d - 9.6) < 0.6 ? i0 : W[Mod((int)Floor((t + PI) * 17 / 3), 2)] : 0; }); for (int i = 0; i < 9; i++) { double b = -PI / 2 + (i - 4) * 0.22; O(cx + 15.4 * Cos(b), by + 0.6, 15.4 * Sin(b), 1.5, flour); }
            double hy = by + 12.4; foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) Bm(cx + s * 9.4 - 0.9, hy, (t < 0 ? -8.4 : 9) - 0.9, cx + s * 9.4 + 0.9, hy + 10, (t < 0 ? -8.4 : 9) + 0.9, D); foreach (int t in new[] { -1, 1 }) { double z = t < 0 ? -8.4 : 9; Bm(cx - 11.4, hy + 8, z - 1.1, cx + 11.4, hy + 10, z + 1.1, W); Bm(cx + t * 9.4 - 1, hy + 8, -8.4, cx + t * 9.4 + 1, hy + 10, 9, W); } Bm(cx - 11, by + 11.2, -9.6, cx - 8, hy, 10, D); Bm(cx + 8, by + 11.2, -9.6, cx + 11, hy, 10, D); Bm(cx - 11, by + 9.6, -10, cx + 11, by + 11.8, -7.4, D);
            F(cx - 12, hy + 5, -12, cx + 12, hy + 22, 12.6, (x, y, z) => { double e = Mix(3, 11.4, (y - hy - 5) / 17), m = Max(Abs(x - cx), Abs(z - 0.3)); if (m > e) return 0; if (m > e - Max(1.2, 1.4 / u)) return W[y > hy + 20.6 ? 1 : 0]; return y < hy + 18.4 + 2.4 * (1 - Sq(m / e)) ? Hash((int)Floor(x * u / Max(1, 1.4 * u)), (int)Floor(z * u / Max(1, 1.4 * u)), seed) > 0.7 ? straw1 : straw : 0; }); St(cx, hy + 4, -3, cx, hy + 1.6, 5, 3.6, D, 0.5); R(cx, by + 9, 0, cx, hy + 4, 0, 0.7, 0.7, i1);
            St(-13, 25, -17, -13, 13, -25, 5, W, 0.6); Bm(-20, 0, -33, -6, 10, -21, D); Bx(-18.4, 1.6, -31.4, -7.6, 10, -22.6, 0); Heap(-13, -27, 5.6, 9.4, flour, cream, 5); Bx(-18.4, 1.6, -31.4, -7.6, 5, -22.6, flour);
            if (!tools) return; Bm(27, 0, 8, 31, 72, 12, D); St(29, 48, 10, 40, 66, 4, 2.4, W); St(29, 68, 10, 47, 68, 0, 3.4, W); double mx = 44, mz = 1.6; R(mx, 67, mz, mx, 41, mz, 1, 1, i1); for (int i = 0; i < 12; i++) { double b0 = PI * i / 12, b1 = PI * (i + 1) / 12; R(mx + 15.6 * Cos(b0), 25 + 15.6 * Sin(b0), mz, mx + 15.6 * Cos(b1), 25 + 15.6 * Sin(b1), mz, 0.8, 0.8, i0); } Spin(2, mx, 25, mz, -2.2, 2.2, 14, null, (q, t, d) => q < 2.6 ? 0 : d < -2.2 + 1.05 / u ? Harp(q, t) : s0); foreach (int s in new[] { -1, 1 }) R(mx + s * 13, 25, mz, mx + s * 16.4, 25, mz, 1, 1, i0); Sack(28, 0, -14, 5, cream, straw); Sack(-32, 0, -20, 5, cream); Sack(-32, 0, -8, 5, cream); Sack(-24, 0, 24, 5, cream);
        }
        void Steam()
        {
            byte g0 = g.C(0xcfa347), g1 = g.C(0xe2bd68); Wall(-48, 0, -14, 46, 6, 14); Bx(-49, 6, -15, 47, 8, 15, s1); double by = 58, th = -0.12, hl = 33;
            L(-32, 8, 0, new[] { 0, 9.4, 2, 9.4, 2.1, 7.8, 24, 7.8, 24.1, 9.4, 26, 9.4, 26.1, 4.4, 29, 4, 29.1, 2.4, 31, 2.4 }, c0, 0, (y, t) => y < 2 || y > 24 && y < 26 ? i0 : y > 26 ? g0 : Abs(y - 7) < 0.6 || Abs(y - 19) < 0.6 ? g0 : Mod((int)Floor((t + PI) * 7.8 / 2.2), 2) == 0 ? c0 : c2); for (int i = 0; i < 10; i++) foreach (double y in new[] { 10.0, 34 }) O(-32 + 8.5 * Cos(i * PI / 5), y + 0.2, 8.5 * Sin(i * PI / 5), 0.7, i1); Bx(-23.6, 13, -4, -17.4, 31, 4, c2); Bx(-24, 12, -4.6, -17, 13.6, 4.6, i0); Bx(-24, 30.4, -4.6, -17, 32, 4.6, i0); R(-20.4, 22, 4, -20.4, 22, 12, 2, 2, g0); R(-20.4, 22, 12, -20.4, 8, 12, 2, 2, g0); R(-20, 32, 0, -20, 41, 0, 0.7, 0.7, steel); foreach (double y in new[] { 17.0, 27 }) R(-26, y, 0, -20, y, 0, 1.6, 1.6, i0);
            foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) L(s * 8.4, 8, t * 9.6, new[] { 0, 3.4, 1.6, 3.4, 1.7, 2.7, 3.4, 2.7, 3.5, 2.2, 32, 1.8, 32.1, 2.5, 33, 2.5, 35.4, 3.6, 37, 3.6 }, c0, 0, (y, q) => y < 3.4 || y > 32 ? g0 : Mod((int)Floor((q + PI) * 2 / 0.9), 2) == 0 ? c0 : c1); Bx(-13, 45, -14, 13, 49, 14, c0); Bx(-14.4, 49, -15.4, 14.4, 51, 15.4, g0); Bx(-12, 46, -14.4, 12, 48, -14, c1); foreach (int s in new[] { -1, 1 }) Prism(g, 2, (s < 0 ? -8 : 4) * u, (s < 0 ? -4 : 8) * u, new[] { -6 * u, 51 * u, 6 * u, 51 * u, 2.8 * u, (by + 2.6) * u, -2.8 * u, (by + 2.6) * u }, i0); R(0, by, -9, 0, by, 9, 1.7, 1.7, steel, true);
            F(-hl - 2, by - 12, -3, hl + 2, by + 12, 3, (x, y, z) => { double al = x * Cos(th) + (y - by) * Sin(th), ac = -x * Sin(th) + (y - by) * Cos(th), hd = 1.9 + 5 * (1 - Sq(al / hl)); if (Abs(al) > hl + 1.4 || Abs(ac) > hd) return 0; bool rim = Abs(ac) > hd - Max(1.3, 1.05 / u) || Abs(al) < 3.4 || Abs(al) > hl - 2.4; if (Abs(z) > (rim ? 2.7 : 1.4)) return 0; return Abs(ac) > hd - Max(1.3, 1.05 / u) ? g0 : rim ? c0 : c1; });
            double lx = -hl * Cos(th), ly = by - hl * Sin(th), rx = -lx, ry = by + hl * Sin(th); R(lx, ly, -4.4, lx, ly, 4.4, 1.1, 1.1, steel, true); R(rx, ry, -4.4, rx, ry, 4.4, 1.1, 1.1, steel, true); double hy = ly - 7; R(-32, 38, 0, -32, hy, 0, 1, 1, steel); Bx(-33.4, hy - 1.2, -4, -30.6, hy + 1.2, 4, g0); foreach (int s in new[] { -1, 1 }) { R(lx, ly, s * 3.6, -32, hy, s * 3.6, 0.7, 0.7, i1); R(-32, hy, s * 3.6, -17, hy - 1.6, s * 3.6, 0.6, 0.6, i1); R(-17, hy - 1.6, s * 3.6, -16.6, by + 2, s * 3.6, 0.6, 0.6, i1); R(-17, hy - 1.6, s * 3.6, -8, 51, s * 5, 0.6, 0.6, i1); }
            double sx = 31, sy = 25, px = sx + 2, py = sy - 9; R(rx, ry, 0, px, py, 0, 1.3, 1.6, g0); O((rx + px) / 2, (ry + py) / 2, 0, 2, g0, 6); R(px, py, -2.4, px, py, 4.4, 1.2, 1.2, steel, true); St(sx, sy + 3, 3.4, px, py - 1.6, 3.4, 3.4, new[] { i1, i1, i1 }, 1); R(sx, sy, 2.4, sx, sy, 29, 1.8, 1.8, steel, true); Spin(2, sx, sy, 20, -2, 2, 23, null, (q, t, d) => { if (q > 19.6) return Abs(d) > 1.1 && q > 22 ? 0 : q > 22 ? i1 : i0; if (q < 4) return g0; if (Abs(d) > 1) return 0; double f = t - Round(t / (PI / 4)) * PI / 4; return Abs(Sin(f) * q) < 0.7 + 0.5 * q / 20 ? c0 : 0; }); foreach (double z in new[] { 9.0, 25 }) { if (z > 20) Wall(sx - 6, 0, z - 1.6, sx + 6, 14, z + 5); Bx(sx - 4.4, z > 20 ? 14 : 8, z - 0.6, sx + 4.4, sy - 1.6, z + 3.6, i0); Spin(2, sx, sy, z + 1.5, -2.2, 2.2, 3.4, null, (q, t, d) => g0); }
            // the governor
            double gx = 20, gz = -9; Bx(gx - 3, 8, gz - 3, gx + 3, 11, gz + 3, i0); R(gx, 11, gz, gx, 36, gz, 0.8, 0.8, steel, true); O(gx, 36.6, gz, 1.4, g0); foreach (int s in new[] { -1, 1 }) { R(gx, 34.6, gz, gx + s * 6.4, 26, gz, 0.6, 0.6, i1); R(gx + s * 5.4, 27, gz, gx, 20.4, gz, 0.5, 0.5, i1); O(gx + s * 6.8, 25.4, gz, 2.5, g0); } Spin(1, gx, 19, gz, 0, 2.4, 1.9, null, (q, t, d) => g1); Spin(1, gx, 13, gz, 0, 1.6, 3, null, (q, t, d) => W[0]); R(gx + 2, 14, gz, sx, sy, 6, 0.4, 0.4, hide1);
            if (!tools) return; for (int i = 0; i <= 7; i++) { double x = -47.6 + i * 13.3; L(x, 8, -13.6, new[] { 0, 1.2, 1, 1.2, 1.2, 0.6, 9, 0.6, 9.2, 1.2, 10.6, 1.2, 11, 0.4 }, g0); if (i < 7) foreach (double y in new[] { 13.0, 17.6 }) R(x, y, -13.6, x + 13.3, y, -13.6, 0.4, 0.4, g1); } L(-42, 8, -8, new[] { 0, 1.6, 2.4, 1.6, 4, 0.5, 6, 0.3 }, g0);
        }
        // a stretched hide in a frame, laced all round
        void Hide(double w, double h, byte c, byte spot, int salt)
        {
            foreach (int s in new[] { -1, 1 }) { Bm(s * w - 1.3, 0, -1.3, s * w + 1.3, h, 1.3, D); St(s * w, h * 0.62, 1, s * w, 0, 11, 1.8, D); } foreach (double y in new[] { 3.0, h - 4 }) Bm(-w - 2.6, y - 1.2, -1.6, w + 2.6, y + 1.2, 1.6, W); double cy = (h - 1) / 2, hh = (h - 7) / 2 * 0.84, ww = w * 0.80;
            double Half(double v) => Abs(v) > 1 ? 0 : v > 0.84 ? ww * 0.30 : ww * Min(1, 0.58 + 0.40 * Exp(-Sq((v - 0.62) / 0.15)) + 0.42 * Exp(-Sq((v + 0.70) / 0.15)) - (v < -0.86 ? 0.35 : 0)); double th = Max(0.5, 0.52 / u); F(-ww, cy - hh, -th, ww, cy + hh, th, (x, y, z) => Abs(x) <= Half((y - cy) / hh) && Abs(z) <= th ? spot > 0 && Noise(x / 5 + salt, y / 5 + 70, seed + salt) > 0.55 ? spot : c : 0);
            for (int i = 0; i < 9; i++) { double v = -0.9 + i * 0.225; foreach (int s in new[] { -1, 1 }) R(s * Half(v), cy + v * hh, 0, s * (w - 1), cy + v * hh * 1.05, 0, 0.3, 0.3, rope); } foreach (double x in new[] { -0.8, -0.45, -0.15, 0.15, 0.45, 0.8 }) { R(x * ww * 0.3 / 0.8, cy + hh - 1, 0, x * w * 0.7, h - 5, 0, 0.3, 0.3, rope); R(x * ww * 0.9, cy - hh * 0.7, 0, x * w, 4, 0, 0.3, 0.3, rope); }
        }
        void Tannery()
        {
            byte t0 = g.C(0xc8955c), t1 = g.C(0x8c5a34), liq = g.C(0x5a3820); Turn(-19, 0, 6, 0, () => Hide(15, 42, t0, 0, 3)); Turn(17, 0, 6, 0, () => Hide(15, 42, cream, t1, 8)); if (tools) Turn(50, 0, 10, 0, () => Hide(13, 36, hide0, 0, 5));
            // the beam for scraping
            F(-34, 0, -30, -4, 20, -14, (x, y, z) => { double t = (x + 32) / 26; if (t < 0 || t > 1) return 0; double cy = 3 + 11 * t, q = Sqrt(Sq(y - cy) + Sq(z + 22)); if (q > 6 || y < cy - 0.4) return 0; return q > 5 && t > 0.18 && t < 0.86 && Abs(z + 22) < 6 ? cream : P[t > 1 - 0.05 ? 0 : 1]; }); foreach (int s in new[] { -1, 1 }) St(-8, 13.6, -22 + s * 3, -6, 0, -22 + s * 7, 2, D); Bx(-33, 0, -25, -30, 3.4, -19, D[0]); Bx(-20.6, 13.4, -28, -19.4, 15, -16, steel); foreach (int s in new[] { -1, 1 }) R(-20, 14.4, -22 + s * 6, -20, 14.4, -22 + s * 9.6, 0.8, 0.8, D[0]);
            Tub(20, 0, -20, 11, 13, liq); R(16, 9, -20, 27, 28, -14, 0.8, 0.8, W[0]); F(8, 4, -26, 11.6, 14.4, -15, (x, y, z) => x > 9 - 0.2 * (13 - y) && x < 10.4 - 0.2 * (13 - y) || y > 13 && x > 8.6 ? t0 : 0);
            if (!tools) return; byte[] st = { t0, hide0, t1, hide1, c0 }; for (int i = 0; i < 5; i++) Bx(40 - i % 2, i * 2, -24 + i % 2, 56 - i % 2, i * 2 + 2, -10 - i % 3, st[i]); Heap(-46, -12, 8, 6, bark, hide1, 4); Tub(-42, 0, -28, 4.6, 7, wat0, true); Turn(-46, 0, 9, 0, () => { Bm(-10, 0, -1, -8, 40, 1, D); Bm(8, 0, -1, 10, 40, 1, D); Bm(-12, 38, -1, 12, 40, 1, W); byte[] cc = { hide0, c0, t0 }; for (int i = 0; i < 3; i++) Bx(-7.4 + i * 5.2, 14 + i * 2, -1.4, -3.4 + i * 5.2, 40.6, -1.4 + Max(0.8, 1.01 / u), cc[i]); });
        }
        void Bloomery()
        {
            var pr = new[] { 0, 16, 3, 15.6, 5, 13.4, 20, 11.6, 36, 8.8, 40, 8.6, 41, 9.8, 44, 9.6 }; L(0, 0, 6, pr, s0, 4, (y, t) => Abs(y - 14) < 0.7 || Abs(y - 28) < 0.7 ? rope : y > 41 ? sj : stone == 6 ? Noise(t * 5 + 20, y / 5, seed) > 0.62 ? s1 : s0 : Masonry(t * 13 * u + 900, y * u)); room = 58; F(-7, 1, -11, 7, 15, 2, (x, y, z) => { bool In(double q) => y < 6 ? Abs(x) < 5 + q : Sq(x / (5 + q)) + Sq((y - 6) / (6 + q)) < 1; return In(0) ? z > -2 ? live ? y < 5 ? flame : ember : coal : -1 : In(1.6) && z > -10.4 && z < -5 ? s2 : 0; }); Coals(0, 40, 6, 6.4, 3, 6.4); Flames(0, 41, 6, 6, 15, 6, 2);
            // the slag runs into a pit
            byte crust = g.C(0x4a3a36); F(-14, 0, -40, 14, 2.4, 0, (x, y, z) => { double t = -z / 34, mid = 4 * Sin(t * 4), w = 2 + 5.4 * Clamp((t - 0.55) / 0.35, 0, 1); if (t > 1) w *= Sqrt(Max(0, 1 - Sq((t - 1) / 0.16))); double d = Abs(x - mid) / w; if (d > 1.35) return 0; if (d > 1) return y < 2.2 ? crust : 0; return y < 1.4 ? live && Noise(x / 2.6 + 30, z / 2.6 + 30, seed + 2) > 0.36 ? Noise(x / 2 + 9, z / 2 + 90, seed) > 0.62 ? flame : ember : crust : 0; });
            Turn(17, 5, 6, 1, () => Bellows(24, 13, 9, 5)); Bm(20, 0, 0, 36, 4.6, 12, D); Stump(26, 12 + 8, 5, 5);
            if (!tools) return; Basket(-24, 0, -8, 7.4, 8, y => Coals(-24, y, -8, 6, 5, 6)); Heap(-26, 12, 9, 7, g.C(0x8a4a34), g.C(0xa65f42), 6); Stump(24, -22, 5.4, 8, true); Bx(20, 8, -26, 28, 9.4, -18, i0); O(24, 11.4, -22, 3, live ? ember : i1, 2.2); R(21, 11.4, -23, 10, 9.4, -31, 0.7, 0.7, i0); HammerAt(33, 0, -24, 5); St(-11, 0, 24, -5, 40, 14, 1.8, D); St(-3, 0, 24, 1, 40, 14, 1.8, D); for (int i = 0; i < 6; i++) { double t = (i + 0.7) / 6.4; R(Mix(-11, -5, t), 40 * t, Mix(24, 14, t), Mix(-3, 1, t), 40 * t, Mix(24, 14, t), 0.7, 0.7, W[0]); }
        }
        void Cloth(double x0, double x1, double top, double len, double z, byte c, byte stripe, int salt) { int ax = I(x0 * u), bx = I(x1 * u); for (int x = ax; x < bx; x++) { double X = x / u, w = 0.9 * Sin(X * 1.3 + salt) + 0.5 * Sin(X * 2.3 + salt * 2); int low = I((top - len + 0.7 * Sin(X * 0.8 + salt)) * u); for (int y = low; y < I(top * u); y++) { double t = (top - y / u) / len; int zz = I((z + w * Min(1, t * 2)) * u); byte q = stripe > 0 && y - low < Max(2, I(3 * u)) && y - low >= Max(1, I(1.4 * u)) ? stripe : c; g.Set(x, y, zz, q); int zn = I((z + (0.9 * Sin((X + 1 / u) * 1.3 + salt) + 0.5 * Sin((X + 1 / u) * 2.3 + salt * 2)) * Min(1, t * 2)) * u); for (int k = Min(zz, zn); k <= Max(zz, zn); k++) g.Set(x, y, k, q); } } }
        void Dyer()
        {
            L(-26, 0, 0, new[] { 0, 13, 10.4, 12.4 }, s0, 0, (y, t) => stone == 6 ? s0 : Masonry(t * 12.6 * u + 900, y * u)); Arch(-26, 0, -14, -4, 5, 3, 4, live ? ember : coal, s1); Log(-28, 1.8, -13, -28, 1.8, -5, 1.5); Log(-24, 1.8, -12, -24, 1.8, -5, 1.5); byte cu = g.C(0xb8713f), cu1 = g.C(0xcf8b55); L(-26, 10.4, 0, new[] { 0, 9.4, 1.4, 11.4, 9, 12, 10, 13.4, 11.4, 13.4 }, cu, 1.3, (y, t) => y > 9.8 ? cu1 : cu); Spin(1, -26, 13, 0, 0, 6, 10.2, null, (q, t, d) => c0); R(-30, 14, 2, -14, 40, -4, 0.9, 0.9, W[0]);
            double[] tx = { 2, 24, 45 }; for (int i = 0; i < 3; i++) { Tub(tx[i], 0, -2 - i % 2 * 3, 9.6, 12, many[i + 1]); byte c = many[i + 1]; if (i != 1) R(tx[i] - 3, 9, -2, tx[i] + 6, 30, 3, 0.8, 0.8, W[0]); else { R(tx[i] - 13, 20.4, -5, tx[i] + 13, 20.4, -5, 0.9, 0.9, W[1]); foreach (int s in new[] { -1, 1 }) Bm(tx[i] + s * 11.6 - 0.8, 0, -5.8, tx[i] + s * 11.6 + 0.8, 21, -4.2, D); for (int k = -1; k < 2; k++) F(tx[i] + k * 5 - 1.7, 9, -6.6, tx[i] + k * 5 + 1.7, 21.6, -3.4, (x, y, z) => Abs(x - tx[i] - k * 5) < 1.6 && Abs(Abs(z + 5) - 1) < Max(0.6, 0.52 / u) || y > 20.6 && Abs(z + 5) < 1.5 && Abs(x - tx[i] - k * 5) < 1.6 ? y < 12.4 ? 0 : c : 0); } }
            foreach (double z in new[] { 20.0, 31 }) { foreach (double x in new[] { -40.0, 6, 54 }) Bm(x - 1.4, 0, z - 1.4, x + 1.4, z > 25 ? 62 : 50, z + 1.4, D); Bm(-42, z > 25 ? 60 : 48, z - 1, 56, z > 25 ? 62 : 50, z + 1, W); } foreach (double x in new[] { -40.0, 6, 54 }) St(x, 34, 21, x, 34, 30, 1.8, W);
            int n = 0; foreach (var (x0, x1, z) in new[] { (-37.0, -24.0, 0), (-22.0, -10.0, 0), (-8.0, 3.0, 0), (9.0, 21.0, 0), (23.0, 36.0, 0), (38.0, 51.0, 0), (-35.0, -18.0, 1), (-14.0, 2.0, 1), (10.0, 28.0, 1), (32.0, 50.0, 1) }) { int i = n++; double top = z == 0 ? 50.8 : 62.8, zz = z == 0 ? 18.6 : 29.6; Cloth(x0, x1, top, z == 0 ? 26 + 8 * Hash(i, 5, seed) : 46, zz, many[(i * 3 + seed) % 7], i % 2 == 0 ? cream : (byte)0, i); Bx(x0, top - 0.8, zz, x1, top, zz + 2.6, many[(i * 3 + seed) % 7]); }
            if (!tools) return; Turn(-52, 0, -4, 0, () => { Bm(-8, 11, -12, 8, 13, 12, W); Legs(-7, -11, 7, 11, 11, 2, D); for (int i = 0; i < 6; i++) { double x = i % 2 == 0 ? -3.6 : 3.6, z = -8 + (i / 2) * 8; L(x, 13, z, new[] { 0, 1.8, 2.4, 3.2 }, clay); L(x, 14.6, z, new[] { 0, 2.6, 2.4, 0.4 }, many[i]); } }); Basket(4, 0, -22, 6, 6, y => Balls(4, y + 1.6, -22, 3.2, 2.3, 5, cream, many[1], cream, c0, many[2])); Tub(30, 0, -20, 4.4, 7, wat0, true);
        }
        void Cooper()
        {
            // a barrel in the making: the staves stand in the hoops, open below, a fire burns inside
            int n = 22; for (int i = 0; i < n; i++) { double b = 2 * PI * (i + 0.5) / n; for (int k = 0; k < 6; k++) { double t0 = k / 6.0, t1 = (k + 1) / 6.0, r0 = 13.6 - 4.4 * Pow(t0, 0.8), r1 = 13.6 - 4.4 * Pow(t1, 0.8); R(r0 * Cos(b), 1 + 29 * t0, r0 * Sin(b), r1 * Cos(b), 1 + 29 * t1, r1 * Sin(b), 1.15, 1.15, i % 3 == 0 ? P[2] : P[i % 2]); } } foreach (var (y, c) in new[] { (28.0, i0), (23.0, i0), (17.0, bark) }) { double r = 13.6 - 4.4 * Pow((y - 1) / 29, 0.8) + 1.3; Spin(1, 0, y, 0, 0, 1.7, r + 0.8, null, (q, t, d) => q > r - 1.2 ? c : 0); }
            Spin(1, 0, 0, 0, 0, 5, 5, null, (q, t, d) => q > 3.8 || d < 1.2 ? Mod((int)Floor((t + PI) * 5 / 2), 2) == 0 || d < 1.2 || d > 4 ? i0 : 0 : live ? ember : coal); Flames(0, 5, 0, 4.4, 15, 5, 1);
            Barrel(36, 0, -2, 9, 26); Barrel(36, 0, 18, 9, 26); Spin(2, 58, 8.8, 4, -13, 13, 9.4, d => 9.4 * (0.84 + 0.16 * Cos(d / 13 * PI / 2)), (q, t, d) => { double m = 9.4 * (0.84 + 0.16 * Cos(d / 13 * PI / 2)); if (q < m - 1.3) return Abs(d) > 11.4 ? 0 : Abs(d) > 10 ? W[(int)Floor((q * Cos(t) + 99) / 3) % 2 + 1] : 0; foreach (double k in new[] { 5.6, 11.8 }) if (Abs(Abs(d) - k) < 0.8) return i0; return W[(int)Floor((t + PI) / (2 * PI) * 16) % 2]; });
            // the shaving horse
            Turn(-34, 0, -8, 0, () => { St(-16, 11, 0, 16, 12.6, 0, 6, W, 0.42); foreach (int s in new[] { -1, 1 }) { R(-13, 10.6, s * 1.6, -16, 0, s * 6, 1.1, 0.9, D[0]); } R(14, 11.4, 0, 17, 0, 0, 1.2, 0.9, D[0]); St(15, 13.4, 0, -2, 20, 0, 5, W, 0.35); Bm(-1.4, 13, -2, 0.8, 19, 2, D); Bm(2, 3, -1, 4.2, 24, 1, D); Bm(1, 21, -3.4, 5.4, 25, 3.4, D); Bm(1.4, 2.4, -5, 4.8, 4, 5, D); St(16, 14.8, 0, -7, 23.6, 0, 2.8, P, 0.4); Bx(-6.6, 23.6, -6, -5.4, 24.8, 6, steel); foreach (int s in new[] { -1, 1 }) R(-6, 24.2, s * 6, -9, 24.6, s * 6, 0.7, 0.7, D[0]); }); if (!tools) return;
            foreach (int s in new[] { -1, 1 }) Bm(s * 26 - 1.6, 0, 25, s * 26 + 1.6, 50, 28.2, D); Bm(-29, 46, 24.6, 29, 49, 28.6, W); Bm(-24.4, 24, 25.4, 24.4, 26, 27.6, W); for (int i = 0; i < 5; i++) { double x = -20 + i * 10, r = 6.8 - i * 0.6; Bx(x - 0.6, 42, 23, x + 0.6, 43.6, 27, i1); Spin(2, x, 43.4 - r, 23.6 + 0.2, -0.7, 0.7, r, null, (q, t, d) => q > r - Max(1, 1.2 / u) ? i % 2 == 0 ? i0 : bark : 0); } Bm(-24.4, 42, 25.6, 24.4, 44, 27.4, W); Hang(-16, 25, 24, 1.05, SawPic); Hang(-4, 25, 24, 1.05, AxePic); Hang(5, 25, 24, 1.05, HammerPic); Hang(15, 24.4, 24, 1.3, KnifePic);
            for (int i = 0; i < 7; i++) for (int k = 0; k < 4; k++) if (i % 2 == 0) Bm(-46 + k * 6, i * 1.7, 14, -42.6 + k * 6, i * 1.7 + 1.6, 34, P); else Bm(-48, i * 1.7, 15 + k * 5, -22, i * 1.7 + 1.6, 18.4 + k * 5, P); Shavings(-20, -20, 6); Shavings(2, -22, 4); Stump(16, -22, 5.6, 8); Bm(15.2, 8.8, -22, 16.8, 10.4, -10, W); Bx(14.8, 7, -26, 17.2, 14, -22, i1);
        }
        void Crane()
        {
            foreach (int s in new[] { -1, 1 }) Bm(-34, 0, s * 13 - 2.4, 52, 5, s * 13 + 2.4, D); foreach (double x in new[] { -30.0, 2, 30, 46 }) Bm(x - 2.4, 5, -17, x + 2.4, 9, 17, W); Bm(-3, 5, -3, 3, 92, 3, W); foreach (double y in new[] { 24.0, 48, 72, 88 }) Bx(-3.5, y, -3.5, 3.5, y + 1.8, 3.5, i0); St(-28, 9, 0, -2, 44, 0, 3.6, D); foreach (int s in new[] { -1, 1 }) St(0, 9, s * 15, 0, 44, s * 2, 3.4, D); room = 58;
            // the wheel a man walks in
            double wx = 30, wy = 31, wr = 21; Spin(2, wx, wy, 0, -7.4, 7.4, wr, null, (q, t, d) => { bool side = Abs(d) > 5.6; if (q > wr - 2.4) return q > wr - 1.2 && side ? D[1] : side ? W[Mod((int)Floor((t + PI) / (PI / 6)), 2) + 1] : q < wr - 1.2 && Mod((int)Floor((t + PI) * wr / 4.6), 2) == 0 ? D[0] : q >= wr - 1.2 ? W[Mod((int)Floor((t + PI) * wr / 3), 2)] : 0; if (!side) return 0; if (q < 3) return D[0]; double x = q * Cos(t), y = q * Sin(t); return Abs(Abs(x) - 4.4) < 1.15 || Abs(Abs(y) - 4.4) < 1.15 ? W[Abs(Abs(x) - 4.4) < 1.15 ? 0 : 1] : 0; });
            R(wx, wy, -17, wx, wy, 17, 2.4, 2.4, D[0], true); foreach (int s in new[] { -1, 1 }) { St(wx - 15, 8, s * 13, wx - 1.4, wy - 1, s * 13, 3.4, D); St(wx + 15, 8, s * 13, wx + 1.4, wy - 1, s * 13, 3.4, D); Bm(wx - 10, 17, s * 13 - 1.4, wx + 10, 20, s * 13 + 1.4, W); Bx(wx - 3.4, wy - 3.4, s * 13 - 2, wx + 3.4, wy + 3, s * 13 + 2, i0); } Spin(2, wx, wy, -11, -3, 2.6, 3.6, null, (q, t, d) => Mod((int)Floor(d * u), 2) == 0 ? rope : straw1);
            // the jib and its load
            St(14, 86, 0, -50, 106, 0, 5, W); St(-2, 58, 0, -32, 99, 0, 3.4, D); St(2, 70, 0, 12, 86, 0, 3, D); foreach (var (x, y) in new[] { (-48.0, 105.0), (2.0, 96.0) }) { Spin(2, x, y + 1, 0, -1.2, 1.2, 4.4, null, (q, t, d) => q < 1.2 ? i0 : W[1]); foreach (int s in new[] { -1, 1 }) Bx(x - 2.4, y - 4, s < 0 ? -3.4 : 2.2, x + 2.4, y + 3.4, s < 0 ? -2.2 : 3.4, i0); } R(wx + 3, wy + 2, -11, 4, 100, -1, 0.7, 0.7, rope); R(2, 101, 0, -48, 110.4, 0, 0.7, 0.7, rope); R(-52.4, 106, 0, -52.4, 48, 0, 0.7, 0.7, rope);
            double lx = -52.4; Spin(2, lx, 46, 0, -1.4, 1.4, 3, null, (q, t, d) => i0); R(lx, 43, 0, lx, 39, 0, 0.8, 0.8, i0); foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) R(lx, 39, 0, lx + s * 8.4, 31, t * 6, 0.6, 0.6, rope); Bx(lx - 9, 19, -7, lx + 9, 31, 7, s0); Bx(lx - 9, 19, -7, lx + 9, 20, 7, s2); foreach (int s in new[] { -1, 1 }) { Bx(lx + s * 5 - 0.6, 18.4, -7.6, lx + s * 5 + 0.6, 31.4, 7.6, rope); }
            if (!tools) return; Wall(lx - 14, 0, -8, lx + 12, 10, 8); Wall(lx - 14, 10, -8, lx - 4, 15, 8); for (int i = 0; i < 3; i++) Bx(-24 + i * 1.4, i * 6, -36 + i, -8 - i * 1.4, i * 6 + 5.8, -24 - i, i == 1 ? s1 : s0); St(3.6, 9, -5, 3.6, 86, -5, 1.2, W); St(3.6, 9, 5, 3.6, 86, 5, 1.2, W); for (double y = 12; y < 86; y += 5) R(3.6, y, -5, 3.6, y, 5, 0.6, 0.6, D[0]); Barrel(14, 0, -28, 6, 15); Barrel(28, 0, -27, 6, 15); Sack(0, 0, -30, 4.6, cream);
        }
        void Screw()
        {
            double ax = -32, ay = 8, bx = 26, by = 48, len = Sqrt(Sq(bx - ax) + Sq(by - ay)), dx = (bx - ax) / len, dy = (by - ay) / len, r = 9, turns = 6.5, th = Max(1.2, 1.25 / u);
            F(ax - 14, 0, -r - 3, bx + 14, by + 14, r + 3, (x, y, z) =>
            {
                double s = (x - ax) * dx + (y - ay) * dy, p = -(x - ax) * dy + (y - ay) * dx, q = Sqrt(p * p + z * z); if (s < 0 || s > len || q > r + 2.4) return 0; double t = Atan2(p, z), hoop = s / len * 6; if (q > r) return p > 2 || q > r + 1.5 && Abs(hoop - Round(hoop)) * len / 6 > 1.1 ? 0 : q > r + 1.5 ? i0 : W[Mod((int)Floor((t + PI) * r / 3), 2)];
                if (q < 2) return D[0]; double e = s / len * turns + t / (2 * PI); e -= Floor(e); if (e * len / turns < th) return P[q > r - 1.4 ? 2 : 0]; return live && p < -r * 0.22 && y < ay + (Floor(s / len * turns + 0.25) + 0.55) / turns * len * dy ? Noise(x / 3, z / 2, seed) > 0.62 ? wat1 : wat0 : 0;
            });
            R(bx, by, 0, bx + 9 * dx, by + 9 * dy, 0, 1.2, 1.2, i0); double hx = bx + 8 * dx, hy = by + 8 * dy; R(hx, hy, 0, hx - 8 * dy, hy + 8 * dx, 0, 1, 1, i0); R(hx - 8 * dy, hy + 8 * dx, 0, hx - 8 * dy + 8 * dx, hy + 8 * dx + 8 * dy, 0, 1.2, 1.2, D[0]);
            foreach (var (x, wide) in new[] { (22.0, 12.0), (-4.0, 12.0) }) { double yy = ay + (x - ax) / dx * dy - r / dx - 1.6; foreach (int s in new[] { -1, 1 }) St(x, yy + 6, s * wide, x, 0, s * (wide + 5), 2.8, D); Bm(x - 1.4, yy - 1.6, -wide - 1, x + 1.4, yy + 1.4, wide + 1, D); }
            // pool below, trough above
            Bx(-54, 0, -17, -14, 1.6, 17, s2); foreach (int s in new[] { -1, 1 }) Wall(-54, 1.6, s < 0 ? -17 : 13, -14, 11, s < 0 ? -13 : 17); Wall(-54, 1.6, -13, -50, 11, 13); Wall(-18, 1.6, -13, -14, 5, 13); foreach (int s in new[] { -1, 1 }) Bx(-55, 11, s < 0 ? -18 : 12.4, -13, 12.6, s < 0 ? -12.4 : 18, s1); Bx(-55, 11, -13, -49.4, 12.6, 13, s1); if (live) F(-50, 1.6, -13, -18, 9, 13, (x, y, z) => g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) != 0 ? 0 : x > -18.4 && y > 5 ? 0 : Noise(x / 6, z / 2.4, seed) > 0.6 ? wat1 : wat0); Wall(-18, 5, -13, -14, 11, -11.4); Wall(-18, 5, 11.4, -14, 11, 13);
            double ty = by - 14; Trough(24, 62, ty, 0, 9, 7.4, true); foreach (double x in new[] { 36.0, 56 }) foreach (int s in new[] { -1, 1 }) { Bm(x - 1.4, 0, s * 9 - 1.4, x + 1.4, ty, s * 9 + 1.4, D); } if (live) F(20, ty + 2, -6, 30, by - 1, 6, (x, y, z) => { double t = (x - 23) / 5, top = by - 5 - 5 * t; return t > 0 && t < 1.2 && y < top && y > top - 5 && g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) == 0 ? foam : 0; });
            Tub(70, 0, 0, 11, 14, wat0); if (live) F(61, 8, -7, 74, ty + 6, 7, (x, y, z) => { double t = (x - 61) / 9, top = ty + 5.6 - (ty - 7) * t * t; return t > 0 && t < 1.05 && y < top && y > top - 3.4 - 9 * t ? Noise(z / 1.4, y / 6, seed) > 0.6 ? foam : wat1 : 0; });
            if (tools) { Tub(46, 0, -20, 4.4, 7, wat0, true); Tub(56, 0, -19, 4.4, 7, 0, true); }
        }

        // ---- the place: roof, sign, ground ----
        void Words(string s, double xc, double top, double z, double width, int most, byte c) { var lines = Layout(s, width, most, out int size); int yy = I(top); foreach (var q in lines) { int tw = q[0].Length * size; for (int j = 0; j < tw; j++) for (int i = 0; i < q.Length * size; i++) if (q[i / size][j / size] == '#') g.Set(I(xc) + tw / 2 - j - 1, yy - i - 1, I(z), c); yy -= q.Length * size + size; } }
        // a board with the words hung below yTop (all in voxels)
        void Board(int xc, int yTop, int z, string s, bool hung = true) { int most = Max(1, I(u * (hung ? 0.8 : 1.1))); var lines = Layout(s, Max(40, 46 * u), most, out int size); int w = 0, h = 0; foreach (var q in lines) { w = Max(w, q[0].Length * size); h += q.Length * size + size; } int m = Max(2, 2 * size), hw = w / 2 + m, hh = h - size + 2 * m, y1 = hung ? yTop - Max(2, I(2.4 * u)) : yTop + hh / 2; if (!hung) z -= Max(2, I(1.6 * u)); g.Box(xc - hw, y1 - hh, z, xc + hw, y1, z + Max(2, I(1.6 * u)), W[1]); g.Box(xc - hw, y1 - hh, z - 1, xc + hw, y1 - hh + 1, z + 1, D[1]); g.Box(xc - hw, y1 - 1, z - 1, xc + hw, y1, z + 1, D[1]); g.Box(xc - hw, y1 - hh, z - 1, xc - hw + 1, y1, z + 1, D[0]); g.Box(xc + hw - 1, y1 - hh, z - 1, xc + hw, y1, z + 1, D[0]); if (hung) foreach (int q in new[] { -1, 1 }) g.Box(xc + q * hw * 2 / 3, y1, z, xc + q * hw * 2 / 3 + 1, yTop, z + 1, i0); Words(s, xc, y1 - m, z - 1, Max(40, 46 * u), most, cream); }
        void Shelter()
        {
            int sh = a["shelter"]; string text = a.Text("text").Trim(); if (!g.S.TryGetBounds(out int x0, out _, out int z0, out int x1, out int y1, out int z1)) return; int t = Max(2, I(3 * u)), m = I(3 * u) + 1; byte[] big = D;
            if (sh == 0) { if (text.Length == 0) return; int px = x1 + m, py = Max(24, I(38 * u)), arm = Max(24, I(28 * u)); g.Beam(px, 0, z0, px + t, py, z0 + t, big); g.Beam(px - arm, py - 2 * t, z0, px + t + t, py - t, z0 + t, big); Strut(g, px, py - 2 * t - arm / 3.0, z0 + t / 2.0, px - arm / 3.0, py - 1.5 * t, z0 + t / 2.0, Max(1.1, t * 0.7), W); g.Box(px - 1, 0, z0 - 1, px + t + 1, Max(2, t), z0 + t + 1, s0); Board(px - arm / 2 - t, py - 2 * t, z0 + t / 2 - 1, text); return; }
            int head = Max(room > 0 ? I(room * u) : y1 + 1, I(30 * u)) + I(2 * u), H = head + t, X0 = x0 - m - t, X1 = x1 + 1 + m + t, Z0 = z0 - m - t, Z1 = z1 + 1 + m + t, over = Max(2, I(5 * u)); double slope = sh == 1 ? 0.34 : sh == 4 ? 0.36 : a["roof"] == 1 ? 0.95 : 0.72, run = Z1 - Z0; int back = H, front = H + (sh == 1 ? I(slope * run) : 0); if (sh == 4) { front = H; back = H + I(slope * run); }
            int spans = Max(1, (int)Round((X1 - X0) / (52 * u))); for (int i = 0; i <= spans; i++) { int x = X0 + (X1 - X0 - t) * i / spans; foreach (bool f in new[] { true, false }) { int z = f ? Z0 : Z1 - t, top = (f ? front : back) - t; if (Free(x, z, t, top)) { g.Beam(x, 0, z, x + t, top, z + t, big); g.Box(x - 1, 0, z - 1, x + t + 1, Max(2, I(2.4 * u)), z + t + 1, s0); double k = Min(9 * u, (X1 - X0) / 5.0); foreach (int q in new[] { -1, 1 }) if (i + q >= 0 && i + q <= spans) Strut(g, x + t / 2.0, top - k, z + t / 2.0, x + t / 2.0 + q * k, top + t / 2.0, z + t / 2.0, Max(1.1, t * 0.6), W); } } }
            bool Free(int x, int z, int w, int top) { for (int y = 0; y < top; y += 2) for (int i = 0; i < w; i++) for (int k = 0; k < w; k++) if (g.Get(x + i, y, z + k) != 0) return false; return true; }
            void Lay(int ax, int ay, int az, int bx, int by, int bz, byte c) { for (int x = ax; x < bx; x++) for (int y = ay; y < by; y++) for (int z = az; z < bz; z++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, c); }
            int ext = sh == 3 ? 0 : t, sink = sh == 1 || sh == 4 ? I(slope * t) + 1 : 1; front -= sink; back -= sink; Lay(X0 - ext, front - t, Z0, X1 + ext, front, Z0 + t, big[1]); Lay(X0 - ext, back - t, Z1 - t, X1 + ext, back, Z1, big[1]); if (sh == 2 || sh == 3) for (int i = 0; i <= spans; i++) { int x = X0 + (X1 - X0 - t) * i / spans; Lay(x, H - t, Z0, x + t, H, Z1, big[2]); } else for (int i = 0; i <= spans; i++) { int x = X0 + (X1 - X0 - t) * i / spans; Strut(g, x + t / 2.0, front - t * 0.8, Z0 + t / 2.0, x + t / 2.0, back - t * 0.8, Z1 - t / 2.0, Max(1.1, t * 0.8), big); }
            int rf = a["roof"]; if (sh == 4) rf = 5; int rgb = rf < 5 ? RoofRgb[rf] : 0; byte r0 = rf < 5 ? g.C(rgb) : c0, r1 = rf < 5 ? g.C(Tint(rgb, 1.12)) : cream, r2 = rf < 5 ? g.C(Tint(rgb, 0.86)) : c2; int thick = rf == 1 ? Max(3, I(3.6 * u)) : rf == 5 ? 1 : Max(2, I(1.8 * u)), cl = Max(3, I((rf == 1 ? 7 : 4) * u)), tw = Max(3, I((rf == 2 ? 3.2 : rf == 4 ? 4.4 : 3.6) * u)); double zc = (Z0 + Z1) / 2.0, half = (Z1 - Z0) / 2.0 + over; int XA = X0 - over, XB = X1 + over, ZA = Z0 - over, ZB = Z1 + over;
            double Way(int x, int z) => sh == 1 ? ZB - z - 0.5 : sh == 4 ? z + 0.5 - ZA : sh == 2 ? half - Abs(z + 0.5 - zc) : Min(half - Abs(z + 0.5 - zc), Min(x + 0.5 - XA, XB - x - 0.5)); double low = H - slope * over; if (flue != null) { int fx = I(flueX * u), fz = I(flueZ * u); double need = (low + slope * Way(fx, fz)) / u + 11; if (need > 78) flue(need); }
            for (int x = XA; x < XB; x++) for (int z = ZA; z < ZB; z++)
                {
                    double d = Way(x, z); int y = I(low + slope * d), row = (int)Floor(d / cl); bool endHip = sh == 3 && half - Abs(z + 0.5 - zc) > Min(x + 0.5 - XA, XB - x - 0.5); int along = endHip ? z + 5000 : x + 5000; byte c; int lift = 0;
                    if (rf == 5) c = Mod(I(Floor(along / Max(4, 6 * u))), 2) == 0 ? c0 : cream; else if (rf == 1) { c = Mod((int)d, cl) < 1 ? r2 : Hash(along, row, seed) > 0.7 ? r1 : Hash(along, row, seed) < 0.15 ? r2 : r0; } else if (rf == 4) { int k = along / tw; c = Mod(along, tw) == 0 ? r2 : k % 2 == 0 ? r0 : r1; } else { int k = (along + (row % 2) * (tw / 2)) / tw; double q = Hash(k, row, seed); c = q > 0.78 ? r1 : q < 0.22 ? r2 : r0; if (Mod((int)d, cl) < Max(1, cl / 2) && rf != 2) lift = 1; if (rf == 2) { lift = Mod(along, tw) < tw / 2 + 1 ? 1 : 0; if (Mod((int)d, cl) == 0) c = r2; } }
                    for (int k = -thick; k < lift; k++) if (g.Get(x, y + k, z) == 0) g.Set(x, y + k, z, k < -1 && rf != 1 && rf != 5 ? W[2] : c);
                    if (rf == 5 && (z == ZA || x == XA || x == XB - 1 || z == ZB - 1)) { int al = z == ZA || z == ZB - 1 ? x : z, dl = Max(2, I(3 * u)), w = Max(4, I(6 * u)); double e = Mod(al + 5000, w) + 0.5 - w / 2.0; int drop = I(dl * (0.6 + 0.6 * Sqrt(Max(0, 1 - Sq(e / (w / 2.0)))))); for (int k = 1; k <= drop; k++) if (g.Get(x, y - k, z) == 0) g.Set(x, y - k, z, k == drop ? c2 : c); }
                }
            if (sh == 2) { int ry = I(low + slope * half); byte rc = rf == 1 ? straw1 : r2; Lay(XA, ry - 1, I(zc) - Max(1, I(1.5 * u)), XB, ry + Max(1, I(1.4 * u)), I(zc) + Max(1, I(1.5 * u)), rc); foreach (int x in new[] { X0 + 1, X1 - 2 }) for (int z = Z0 + 1; z < Z1 - 1; z++) for (int y = H; y < I(low + slope * Way(x, z)) - thick; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, Mod(z, Max(3, I(4 * u))) == 0 ? W[2] : W[0]); }
            if (sh == 1 || sh == 4) foreach (int x in new[] { X0, X1 - t }) for (int z = Z0; z < Z1; z++) { int y = I(low + slope * Way(x, z)) - thick; for (int k = 1; k <= t && g.Get(x, y - k, z) == 0; k++) for (int q = 0; q < t; q++) g.Set(x + q, y - k, z, big[2]); }
            if (text.Length > 0) Board((X0 + X1) / 2, I(low + slope * Way((X0 + X1) / 2, ZA)), ZA, text, false); if (tools) { var was = kind; foreach (int s in new[] { -1, 1 }) { double lx = (s < 0 ? X0 + 2.0 * t : X1 - 2.0 * t) / u, ly = (front - t) / u; R(lx, ly, (Z0 + t / 2.0) / u, lx, ly - 3, (Z0 + t / 2.0) / u, 0.4, 0.4, i0); Lantern(lx, ly - 10.4, (Z0 + t / 2.0) / u, 2.4); } }
        }
        // a wheel with a rim, spokes and a handle, seen from the front (axis 2) or from the side (axis 0)
        void Handwheel(int axis, double x, double y, double z, double r, byte rim, byte hub, int spokes = 4, double thick = 1.1)
        {
            Spin(axis, x, y, z, -thick / 2, thick / 2, r, null, (q, t, d) => q > r - Max(1.0, 1.05 / u) ? rim : q < Max(1.1, 1.05 / u) ? hub : Abs(Frac(t / (2 * PI) * spokes + 0.25) - 0.5) * 2 * PI / spokes * q < 0.55 + 0.2 / u ? rim : 0);
            if (axis == 2) R(x + r * 0.62, y + r * 0.62, z - 0.4, x + r * 0.62, y + r * 0.62, z - 3, 0.6, 0.7, dark); else R(x, y + r * 0.62, z - r * 0.62, x - 3, y + r * 0.62, z - r * 0.62, 0.6, 0.7, dark);
        }
        void EngineLathe()
        {
            // two cast iron cabinets with doors, a tray for the chips and the bed
            foreach (var (x0, x1) in new[] { (12.0, 28.0), (-29.0, -17.0) })
            {
                Bx(x0 - 1.4, 0, -8.4, x1 + 1.4, 2, 8.4, c2); Bx(x0, 2, -7, x1, 17, 7, c0);
                foreach (int s in new[] { -1, 1 }) { double z = s < 0 ? -7 : 7 - Px; Bx(x0 + 2, 4, z, x1 - 2, 15, z + Px, c1); Bx(x0 + 3, 5, z, x1 - 3, 14, z + Px, c0); }
                Bx(x0 + 3.6, 9, -7.8, x0 + 5, 11, -7, i1);
            }
            Bx(-31, 17, -10, 30, 18.4, 10, c2); Bx(-31, 18.4, -10, 30, 19.6, 10, c0); Bx(-30, 18.4, -9, 29, 19.6, 9, 0); Bx(-30, 18.4 - Px, -9, 29, 18.4, 9, i1);
            foreach (double x in new[] { -25.0, -9, 7 }) Bx(x - 2.4, 18.4, -4, x + 2.4, 21, 4, c0);
            Bx(-28, 21, -5, 13, 26, 5, c0); Bx(-27, 22.4, -5 - Px, 12, 24.8, -5, c1); Bx(-28, 24, -1.6, 13, 27, 1.6, 0); Bx(-28, 21, -1.6, 13, 22, 1.6, i0); foreach (int s in new[] { -1, 1 }) { Bx(-28, 26, s < 0 ? -5 : 1.6, 13, 27, s < 0 ? -1.6 : 5, steel1); R(-28, 27, s * 3.3, 13, 27, s * 3.3, 0.8, 0.8, steel, true); }
            // the headstock: a rounded box, dials, levers with balls, the cover of the gears
            F(12, 19, -7.4, 29, 43, 7.4, (x, y, z) => { double az = Abs(z), top = 42.4 - Sq(Max(0, az - 4.2)) * 0.45; if (y > top || az > 7.2) return 0; return x < 13 || x > 28 ? c2 : z < -7.2 + Px + 0.01 && x > 14 && x < 27 && y > 23 && y < 40 ? c1 : c0; });
            F(29, 20, -8, 32, 42, 8, (x, y, z) => { double q = Sq(z / 7.6) + Sq((y - 31) / 11); return q > 1 ? 0 : x > 31 && Abs(Frac(y / 2.4) - 0.5) < 0.2 && q < 0.6 ? dark : c2; });
            for (int i = 0; i < 3; i++) { double x = 17 + i * 3.8, y = 36; Spin(2, x, y, 0, -8, -7, 1.7, null, (q, t, d) => q < 0.8 ? i0 : steel); double lean = (i - 1) * 1.4 + 0.6; R(x, y, -8, x + lean, y - 4.4, -9.4, 0.55, 0.5, steel1); O(x + lean, y - 4.8, -9.5, 1.0, dark); }
            Bx(16, 25, -8, 25, 29.6, -7, cream); for (int i = 0; i < 3; i++) Bx(17, 25.8 + i * 1.3, -8 - 0.01, 24, 26.4 + i * 1.3, -8 + Px, ink); O(14.6, 27.8, -7.6, 0.9, g.C(0xc23a30)); O(14.6, 25.2, -7.6, 0.9, g.C(0x3f9a4c));
            // chuck with three jaws and the bar that is being turned
            double ay = 34; Spin(0, 0, ay, 0, 7.6, 12, 5.8, d => d < 8.4 ? 5.2 : 5.8, (q, t, d) => d > 9.6 && d < 10.6 ? steel1 : steel); for (int i = 0; i < 3; i++) { double t = i * 2 * PI / 3 + PI / 2; F(5, ay - 6, -6, 8, ay + 6, 6, (x, y, z) => { double p = (y - ay) * Sin(t) + z * Cos(t), o = Abs((y - ay) * Cos(t) - z * Sin(t)), q = Sqrt(Sq(y - ay) + z * z); return p > 1.4 && q < 4.8 && o < 1.1 ? steel1 : 0; }); }
            byte bar = i0 == g.C(MetalRgb[0]) ? g.C(0xc79a3e) : i1, bar1 = g.C(0xe2bd62); Spin(0, 0, ay, 0, -13.6, 7.6, 2.4, d => d > 1 ? 2.3 : d > -4 ? 1.7 : d > -5 ? 2.2 : d > -10 ? 1.7 - 0.10 * (d + 4) * 0.6 : 1.3, (q, t, d) => d > 1 ? bar : bar1);
            // the carriage: saddle, apron with a wheel, cross slide, tool post
            Bx(-7, 27, -7, 4, 29, 7, c2); Bx(-7, 17.6, -9, 4, 28, -5.6, c0); Bx(-6, 18.8, -9 - Px, 3, 26.8, -9, c1); Handwheel(2, 1, 22.4, -10.4, 3.4, steel, i0); R(1, 22.4, -10.4, 1, 22.4, -9, 0.7, 0.7, i0); R(-4.4, 23.6, -9, -4.4, 20, -11.6, 0.5, 0.5, steel1); O(-4.4, 19.6, -11.8, 0.9, dark);
            Bx(-4.4, 29, -8, 1.2, 30.6, 5, steel1); Bx(-3.8, 30.6, -7, 0.6, 32, 0.6, steel); R(-1.6, 30, -8, -1.6, 30, -10.6, 0.6, 0.6, steel1); R(-3.4, 28.6, -10.8, 0.2, 31.4, -10.8, 0.5, 0.5, steel); O(0.4, 31.6, -10.8, 0.8, dark);
            Bx(-3.6, 32, -6.4, 0.4, 36, -2.8, i0); Bx(-3.8, 33, -6.6, 0.6, 34.6, -2.6, i2); R(-1.6, 36, -4.6, -1.6, 37.4, -4.6, 0.8, 0.8, steel1); R(-1.6, 37.2, -4.6, -5, 39.6, -6.6, 0.5, 0.5, steel1); O(-5.2, 39.8, -6.8, 0.9, dark); Bx(-1.0, 33.2, -4, 0.2, 34.4, -1.4, steel);
            // the tailstock with its wheel
            Bx(-26, 27, -5.4, -17, 29, 5.4, c2); F(-26, 29, -4, -17, 39, 4, (x, y, z) => { double w = 4 - Max(0, 32 - y) * 0.35, top = 38.6 - Sq(Max(0, Abs(z) - 1.6)) * 0.5; return Abs(z) < Max(2.6, w) && y < top ? x > -18 || x < -25 ? c2 : c0 : 0; }); R(-17, ay, 0, -14.6, ay, 0, 1.7, 1.7, steel, true); R(-15, ay, 0, -12.6, ay, 0, 1.3, 0.4, steel1); R(-28.4, ay, 0, -26, ay, 0, 0.8, 0.8, steel1); Handwheel(0, -29, ay, 0, 4.2, steel, i0); R(-22, 38.4, -1.4, -19.6, 42, -3, 0.5, 0.5, steel1); O(-19.4, 42.4, -3.2, 0.9, dark);
            // the lead screw, the feed rod, a lamp
            F(-28, 23, -7.4, 13, 25, -5, (x, y, z) => { double q = Sqrt(Sq(y - 24.2) + Sq(z + 6.2)); return q < Max(0.8, 0.8 / u) ? Mod((int)Floor(x * u), 2) == 0 ? steel : steel1 : 0; }); R(-28, 21.6, -6.2, 13, 21.6, -6.2, 0.6, 0.6, steel); Bx(-29, 20.4, -7.4, -27.4, 25.6, -5, c2);
            R(24, 42, 4, 23, 50, 4.4, 0.6, 0.6, i0); R(23, 50, 4.4, 12, 55, 0, 0.6, 0.6, i0); F(6, 47, -5, 14, 56, 5, (x, y, z) => { double v = (55 - y) / 6.4, q = Sqrt(Sq(x - 10.4 + (55 - y) * 0.1) + z * z); if (v < 0 || v > 1) return 0; double w = 1.2 + 3.4 * v; return q > w ? 0 : q > w - Max(0.9, 1.05 / u) || v < 0.35 ? c0 : v < 0.9 ? live ? flame : cream : 0; });
            if (live) { for (int i = 0; i < 5; i++) Turn(-14 + i * 5.4, 18.4, i % 2 == 0 ? -5 : 4, i, () => { Spin(2, 0, 1.3, 0, 0, 1.6, 1.5, null, (q, t, d) => q > 1.5 - Max(0.7, 1.05 / u) && t < 1.4 ? bar1 : 0); }); R(-0.4, 34.6, -1.8, -0.8, 31, -1.0, 0.45, 0.45, bar1); }
            if (!tools) return;
            for (int i = 0; i < 6; i++) Bx(-18 + i * 4.6, 0, -24, -14.4 + i * 4.6, 1.4, -13, W[i % 3]); foreach (double z in new[] { -22.6, -15.6 }) Bx(-18.4, 0, z, 9, 0.7, z + 1.2, D[1]);
            Turn(38, 0, -2, 0, () => { Bm(-5, 0, -5, 5, 1.4, 5, D); foreach (int s in new[] { -1, 1 }) { Bm(s < 0 ? -5 : 3.8, 0, -5, s < 0 ? -3.8 : 5, 17, -3.8, D); Bm(s < 0 ? -5 : 3.8, 0, 3.8, s < 0 ? -3.8 : 5, 17, 5, D); } Bm(-5, 15, -5, 5, 16.6, 5, W); Bx(-3.8, 15, -3.8, 3.8, 16.6, 3.8, 0); for (int i = 0; i < 7; i++) { double x = -2.6 + (i % 3) * 2.6, z = -2.4 + i / 3 * 2.4; R(x, 1.4, z, x, 24 + 9 * Hash(i, 4, seed), z, 0.9, 0.9, i % 3 == 0 ? bar : i % 3 == 1 ? steel : i1, true); } });
            Turn(-40, 0, -4, 0, () => { Bm(-6, 0, -6, 6, 9, 6, W); Bx(-5, 8, -5, 5, 9, 5, 0); Bx(-6.2, 2, -6.4, 6.2, 3.2, -6, i0); for (int i = 0; i < 5; i++) Spin(1, -2.8 + i % 3 * 2.8, 8 + i / 3 * 1.6, -2.4 + i / 3 * 4, 0, 1.6, 2.4, null, (q, t, d) => q < 0.8 ? 0 : q > 1.7 && Frac(t / (2 * PI) * 8) < 0.4 ? 0 : i % 2 == 0 ? bar1 : steel); });
            Bx(19, 42.4, -4, 25, 43.4, 1, i1); L(21, 43.4, -1.6, new[] { 0, 1.7, 2.4, 1.5, 3.6, 0.6, 6, 0.35 }, g.C(0xb06a42)); Bx(16, 42.4, -2.4, 17.2, 43.4, 3.4, steel); Bx(14.2, 42.4, 2.2, 17.2, 43.4, 3.4, steel);
        }
        void Drill()
        {
            // a heavy foot with slots, the column, the table on it
            Bx(-12, 0, -13, 12, 3, 10, c2); Bx(-10.4, 3, -11.4, 10.4, 4.4, 8.4, c0); foreach (int s in new[] { -1, 1 }) Bx(s * 4 - 0.7, 3.4, -10, s * 4 + 0.7, 4.4, 1, dark); L(0, 4.4, 4, new[] { 0, 5, 2, 4.4, 3.4, 3.2 }, c0); R(0, 4, 4, 0, 66, 4, 2.3, 2.3, steel, true);
            L(0, 24, 4, new[] { 0, 3.8, 6, 3.8 }, c0); Bx(-1.6, 25, -6, 1.6, 28.6, 2, c0); Spin(1, 0, 29, -7, -0.8, 1.4, 9, null, (q, t, d) => q < 1.2 ? 0 : d > 0.4 && Abs(q - 6) < 0.6 ? dark : q > 8 ? steel1 : steel); R(3.6, 26.6, 4, 7, 26.6, 4, 0.7, 0.7, steel1); R(7, 24, 4, 7, 29.4, 4, 0.5, 0.5, dark);
            // a rack beside the column, the head, the pulleys under a hood, the motor behind
            F(2, 8, 3.2, 3.4, 60, 4.8, (x, y, z) => Mod((int)Floor(y * u), 2) == 0 ? i1 : i0); F(-6, 48, -13, 6, 63, 8, (x, y, z) => { double ax = Abs(x), n = z < -7 ? 5.4 - Sq(Max(0, -z - 7)) * 0.10 : 5.4; return ax > n || y > 62.6 - Max(0, ax - 4) ? 0 : ax > 5.4 - Px - 0.01 && y > 51 && y < 60 && z > -7 && z < 5 ? c1 : c0; });
            Bx(-3, 56, -13.6, 3, 60.4, -12, cream); Spin(2, 0, 58.2, 0, -14.4, -13.5, 1.6, null, (q, t, d) => q < 0.7 ? g.C(0xc23a30) : i0); F(-6.6, 63, -13, 6.6, 70, 16, (x, y, z) => { double ez = Max(0, Max(-z - 7, z - 10)), q = Sqrt(x * x * 0.9 + ez * ez); return q > 6.2 || y > 69.6 - Max(0, q - 4.6) ? 0 : y < 64 ? i0 : c0; }); Spin(1, 0, 52, 13, -3, 11, 5, null, (q, t, d) => Frac(t / (2 * PI) * 14) < 0.5 && q > 4.2 && d > -1 && d < 9 ? i2 : i0); Bx(-2, 54, 7, 2, 60, 9, c2);
            // spindle, chuck, drill; the handles that pull it down
            R(0, 42, -7, 0, 48, -7, 1.9, 1.9, steel, true); L(0, 36.4, -7, new[] { 0, 1.3, 2, 2.3, 5.4, 2.3, 6.4, 1.5 }, i0, 0, (y, t) => y > 3 && y < 4.4 ? steel1 : i0); F(-1.2, 31, -8.2, 1.2, 37, -5.8, (x, y, z) => Sqrt(x * x + Sq(z + 7)) < Max(0.6, 0.75 / u) ? Mod((int)Floor(y * u), 3) == 0 ? steel1 : steel : 0);
            R(-5, 53, -4, -8, 53, -4, 1.3, 1.3, steel1); for (int i = 0; i < 3; i++) { double t = i * 2 * PI / 3 + 0.5, y = 53 + Sin(t) * 8, z = -4 + Cos(t) * 8; R(-7.6, 53, -4, -8.6, y, z, 0.55, 0.55, steel); O(-8.6, y, z, 1.2, dark); }
            // the vice with a plate in it
            Bx(-7, 30.4, -9.6, 7, 32, -4.4, i0); Bx(-7, 32, -9.6, -5, 34.4, -4.4, i0); Bx(4, 32, -9.6, 6, 34.4, -4.4, i0); R(6, 33, -7, 11, 33, -7, 0.7, 0.7, steel1); R(11, 31, -7, 11, 35, -7, 0.5, 0.5, dark); Bx(-5, 32, -9.2, 4, 33.6, -4.8, i0 == g.C(MetalRgb[0]) ? g.C(0xc79a3e) : i1); if (live) foreach (int s in new[] { -1, 1 }) R(s * 0.8, 33.8, -7.6, s * 2.6, 34.6, -9, 0.45, 0.45, g.C(0xe2bd62));
            if (!tools) return;
            Turn(24, 0, -2, 0, () => { Bm(-7, 13, -7, 7, 15, 7, W); Legs(-6, -6, 6, 6, 13, 2, D); Bm(-6, 4, -6, 6, 5.4, 6, W); Bm(-5, 5.4, -4, 5, 11, 4, D); Bx(-4, 15, 1, 5, 17, 5, W[1]); for (int i = 0; i < 6; i++) R(-3 + i * 1.5, 17, 3, -3 + i * 1.5, 19.4 + i * 0.7, 3, 0.4, 0.4, steel, true); L(3.4, 15, -3, new[] { 0, 1.8, 2.6, 1.6, 3.8, 0.6, 7, 0.35 }, g.C(0xb06a42)); Bx(-5, 15, -5, -0.6, 16, -1, i1); });
            Turn(-22, 0, 0, 0, () => { Bm(-6, 0, -6, 6, 8, 6, W); Bx(-5, 7, -5, 5, 8, 5, 0); for (int i = 0; i < 4; i++) Bx(-4, 7 + i, -4 + i * 0.6, 4, 8 + i, 3 - i * 0.6, i % 2 == 0 ? steel : i1); });
        }
        void Sewing()
        {
            byte black = g.C(0x26262b), gold = g.C(0xd2a544), red = c0;
            // cast iron sides with scrolls, the pedal, the big wheel with its belt
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * 14; Bx(x - 1, 0, -8.6, x + 1, 1.6, 8.6, black); Bx(x - 1, 21.4, -7.4, x + 1, 23, 7.4, black);
                F(x - 1, 1, -9, x + 1, 22, 9, (px, y, z) => { double v = (y - 1) / 21, w = 4.2 + 3.4 * Sq(2 * v - 1), az = Abs(z), t = Max(1.0, 1.05 / u); if (Abs(az - w) < t * 0.75) return black; double q = Sqrt(Sq(az - 0.4) + Sq(y - 11.4)); return Abs(q - 3.2) < t * 0.6 || az < t * 0.55 || Abs(Sqrt(Sq(az - 4.4) + Sq(y - 4.4)) - 1.9) < t * 0.5 || Abs(Sqrt(Sq(az - 4.4) + Sq(y - 18.4)) - 1.9) < t * 0.5 ? black : 0; });
                O(x, 11.4, 0, 1.3, gold);
            }
            Bx(-13, 1, 3.6, 13, 2.4, 5, black); Bx(-13, 10.6, 5.4, 13, 12.2, 6.6, black); for (int i = 0; i < 9; i++) Bx(-6 + i * 1.6, 3.4, -6, -5.2 + i * 1.6, 4.4, 5, black); foreach (double z in new[] { -6.0, -0.5, 4.2 }) Bx(-6.6, 3.4, z, 8, 4.4, z + 1, black); R(-13, 3.9, 0, 13, 3.9, 0, 0.6, 0.6, black); R(-7.6, 4, 3.6, -9.6, 12, 1, 0.5, 0.5, i1);
            Spin(0, -10.6, 12, 0, -0.9, 0.9, 7.4, null, (q, t, d) => q > 6 ? black : q < 1.4 ? gold : Abs(Frac(t / (2 * PI) * 6) - 0.5) * 2 * PI / 6 * q < 0.6 ? black : 0); R(-13, 12, 0, -9, 12, 0, 0.7, 0.7, i1);
            // the table with drawers
            Bm(-19, 23, -8.6, 19, 25, 8.6, W); Bx(-19, 23, -8.6 - Px, 19, 23.8, -8.6, D[1]); foreach (int s in new[] { -1, 1 }) { double x0 = s < 0 ? -19 : 15.4, x1 = s < 0 ? -15.4 : 19; Bm(x0 - (s < 0 ? 1 : 0), 13, -7.6, x1 + (s > 0 ? 1 : 0), 23, 7.6, D); for (int i = 0; i < 2; i++) { Bx(x0 - (s < 0 ? 0.4 : -0.6), 13.8 + i * 4.6, -8.2, x1 + (s > 0 ? 0.4 : -0.6), 17.6 + i * 4.6, -7.6, W[1]); O((x0 + x1) / 2, 15.7 + i * 4.6, -8.8, 0.7, gold); } }
            // the machine: the wheel on the right hand of the one who sews, the needle on the left
            double b = 25; Bx(-11, b, -4, 11, b + 2, 4, black); Bx(-11, b + 2 - Px, -4, 11, b + 2, 4, gold); Bx(-10, b + 2 - Px, -3, 10, b + 2, 3, black); foreach (double z in new[] { -4 - Px, 4 }) Bx(-10, b + 0.6, z, 10, b + 1.2, z + Px, gold);
            F(-10, b + 2, -2.6, 9, b + 15, 2.6, (x, y, z) =>
            {
                double v = y - b - 2, az = Abs(z), low = x > 4.4 ? 5.2 : 7.6 - Sq(Clamp((x + 1) / 8, -1, 1)) * 0.4, top = 11.6 + (x < -2 ? (-2 - x) * 0.10 : 0); bool pillar = x < -4.6 + Max(0, v - 5) * 0.7 && x > -9.6, arm = v > low && x > -9.6 && x < 8.6; if (!pillar && !arm || v > top || az > 2.4 - Max(0, v - top + 1.6) * 0.8) return 0;
                bool front = az > 2.4 - Px - 0.02 && v < top - 1.6; if (!front) return black; double p = Abs(Frac((x + 20) / 3.6) - 0.5) * 3.6, o = Abs(v - 9.4); return arm && v > low + 0.6 && x < 4 && p * 0.9 + o < 1.25 ? gold : pillar && v < 7 && Abs(x + 7) + Abs(v - 3.6) * 0.8 < 1.8 ? gold : x > 5 && v > 6 && Abs(x - 6.6) < 1.1 ? steel : black;
            });
            R(6.6, b + 3, 0, 6.6, b + 8, 0, 0.55, 0.55, steel, true); Bx(5.6, b + 2.4, -1.2, 7.8, b + 3, 1.2, steel); R(6.6, b + 4, 0, 6.6, b + 6, 0, 1.0, 1.0, steel1, true); Bx(4.8, b + 2, -2, 8.6, b + 2.4, 2, steel);
            Spin(0, 0, b + 11, 0, -12, -10.4, 3.8, null, (q, t, d) => q > 2.6 ? steel : q < 1.2 ? gold : black); R(-10.6, b + 11, 0, -9, b + 11, 0, 1, 1, steel1); foreach (int s in new[] { -1, 1 }) R(-10.9, 12, s * 6.8, -10.9, b + 11, s * 3.2, 0.45, 0.45, hide1);
            R(-2, b + 13.4, 0, -2, b + 18.4, 0, 0.4, 0.4, steel, true); Spin(1, -2, b + 14, 0, 0, 3.6, 1.5, d => d < 0.6 || d > 3 ? 1.6 : 1.25, (q, t, d) => d < 0.6 || d > 3 ? W[1] : c1); R(-2, b + 16, 0, 6.6, b + 14.4, 0, 0.3, 0.3, c1); R(6.6, b + 14.4, 0, 6.6, b + 13, 0, 0.3, 0.3, c1);
            // cloth under the needle, falling over the edge
            F(2, b, -10.4, 19.6, b + 4.2, 6, (x, y, z) => { double under = x > 11.6 ? b : b + 2, fold = 0.7 * Sin(z * 1.1) * Clamp((x - 11) / 5, 0, 1), h = under + 0.7 + Max(0, fold); if (z < -8.8) return 0; return y > under && y < Max(h, under + 1.05 / u) && z > -6.4 + 1.2 * Sin(x * 0.5) ? Abs(Frac(x / 3.0) - 0.5) < 0.17 ^ Abs(Frac(z / 3.0) - 0.5) < 0.17 ? c1 : red : 0; });
            F(12, 9, -10.6, 20.4, b + 1.4, 5, (x, y, z) => { double w = 19.4 + 0.5 * Sin(z * 1.2), edge = 11 + 1.6 * Sin(z * 0.8); return Abs(x - w) < Max(0.6, 0.55 / u) && y > edge && z > -6 && z < 5 ? Abs(Frac(y / 3.0) - 0.5) < 0.17 ^ Abs(Frac(z / 3.0) - 0.5) < 0.17 ? c1 : red : 0; });
            if (!tools) return;
            Bx(-18, b, -6.4, -13, b + 0.8, -5.6, steel1); foreach (int s in new[] { -1, 1 }) R(-13, b + 0.4, -6, -10.6, b + 0.4, -6 + s * 1.4, 0.6, 0.6, i0); for (int i = 0; i < 3; i++) Spin(1, -17 + i * 2.4, b, 5.6, 0, 3, 1.1, d => d < 0.6 || d > 2.4 ? 1.1 : 0.9, (q, t, d) => d < 0.6 || d > 2.4 ? W[1] : many[(i * 2 + 1) % 8]);
            Stool(0, -21, 5, 14); Basket(26, 0, -12, 5, 6); for (int i = 0; i < 4; i++) O(24 + i % 2 * 3.6, 6.4, -13.6 + i / 2 * 3.4, 2.2, many[(i * 3 + 2) % 8]);
        }
        void Paving()
        {
            int f = a["ground"]; if (f == 0) f = new[] { 3, 3, 4, 2, 6, 2, 2, 2, 2, 4, 2, 5, 5, 4, 6, 2, 3, 5, 6, 4, 3, 4, 5, 3, 3, 2 }[kind]; if (f == 1 || !g.S.TryGetBounds(out int x0, out _, out int z0, out int x1, out _, out int z1)) return;
            int m = I((f >= 5 ? 6 : 3) * u) + 1, t = Max(2, I((f >= 5 ? 3 : 2) * u)); x0 -= m; z0 -= m; x1 += m + 1; z1 += m + 1; byte e2 = g.C(0x6d5139), e3 = g.C(0x98795a), g2 = g.C(0x5d803c), f0 = g.C(0x9a9890), f1 = g.C(0xa9a79e), f2 = g.C(0x8b8982), fj = g.C(0x716f6a); int cell = Max(4, I(6 * u)), pl = Max(3, I(5 * u));
            for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++)
                {
                    int edge = Min(Min(x - x0, x1 - 1 - x), Min(z - z0, z1 - 1 - z)); byte c, under;
                    if (f >= 5) { double cx = Max(0, Max(x0 + 3 * m - x, x - x1 + 3 * m)), cz = Max(0, Max(z0 + 3 * m - z, z - z1 + 3 * m)), q = Sqrt(cx * cx + cz * cz) / (3.0 * m) + 0.42 * Noise(x / (9 * u) + 50, z / (9 * u) + 50, seed) * (edge < 2 * m ? 1 : 0); if (q > 1.02 && g.Get(x, 0, z) == 0) continue; double n = Noise(x / (7 * u) + 40, z / (7 * u) + 40, seed + 21); bool worn = f == 6 && q < 0.92; c = worn ? n > 0.62 ? e3 : earth : n > 0.6 ? grass1 : n < 0.3 ? g2 : grass; under = e2; if (!worn && g.Get(x, 0, z) == 0 && Hash(x, z, seed) > 0.985) g.Set(x, 0, z, grass1); }
                    else if (f == 2) { int k = (int)Floor(z / (double)pl); under = D[1]; c = Mod(z, pl) == 0 ? D[1] : Mod(x + Mod(k * 37, 53) * pl / 3, 11 * pl) == 0 ? D[1] : W[Mod(k * 7, 3)]; if (edge < Max(1, I(1.6 * u))) c = D[1]; }
                    else if (f == 3) { int s = 2 * cell, row = (int)Floor(z / (double)s), xx = x + (Mod(row, 2) == 0 ? 0 : s / 2 + 1), w = s + Mod(row * 5, 3) * 2, k = (int)Floor(xx / (double)w); under = fj; c = Mod(z, s) == 0 || Mod(xx, w) == 0 ? fj : Hash(k, row, seed) > 0.7 ? f1 : Hash(k, row, seed) < 0.25 ? f2 : f0; }
                    else { int ci = (int)Floor(x / (double)cell), cj = (int)Floor(z / (double)cell); double d1 = 1e9, d2 = 1e9; int id = 0; for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) { double px = (ci + i + 0.2 + 0.6 * Hash(ci + i, cj + j, seed)) * cell, pz = (cj + j + 0.2 + 0.6 * Hash(ci + i, cj + j, seed + 5)) * cell, q = Sqrt(Sq(x + 0.5 - px) + Sq(z + 0.5 - pz)); if (q < d1) { d2 = d1; d1 = q; id = (ci + i) * 31 + (cj + j) * 17; } else if (q < d2) d2 = q; } under = fj; c = d2 - d1 < 1.1 ? fj : Mod(id, 5) switch { 0 => f1, 1 => f2, _ => f0 }; }
                    for (int y = -t; y < 0; y++) g.Set(x, y, z, y == -1 ? c : under);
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
    /// <summary>Flat outline { a0, b0, a1, b1, ... } pulled along an axis from one place to another: axis 0 (z, y), 1 (x, z), 2 (x, y).</summary>
    static void Prism(Pen g, int axis, double from, double to, double[] p, byte c)
    {
        double a0 = double.MaxValue, a1 = double.MinValue, b0 = a0, b1 = a1;
        for (int i = 0; i < p.Length; i += 2) { a0 = Min(a0, p[i]); a1 = Max(a1, p[i]); b0 = Min(b0, p[i + 1]); b1 = Max(b1, p[i + 1]); }
        bool In(double a, double b)
        {
            bool o = false;
            for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
                if (p[i + 1] > b != p[j + 1] > b && a < (p[j] - p[i]) * (b - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) o = !o;
            return o;
        }
        if (axis == 0) g.Fill(from, b0, a0, to, b1, a1, (x, y, z) => In(z, y) ? c : 0);
        else if (axis == 1) g.Fill(a0, from, b0, a1, to, b1, (x, y, z) => In(x, z) ? c : 0);
        else g.Fill(a0, b0, from, a1, b1, to, (x, y, z) => In(x, y) ? c : 0);
    }
    // ---- carpentry ----
    /// <summary>Square beam w thick between two points; wood: colours for upright, along x, along z.</summary>
    static void Strut(Pen g, double x0, double y0, double z0, double x1, double y1, double z1, double w, byte[] wood, double flat = 1)
    {
        double dx = x1 - x0, dy = y1 - y0, dz = z1 - z0, l = Max(1e-6, Sqrt(dx * dx + dy * dy + dz * dz)), h = Sqrt(dx * dx + dz * dz), r = w / 2, rv = r * flat; dx /= l; dy /= l; dz /= l; h /= l;
        double hx = h < 1e-6 ? 1 : -dz / h, hz = h < 1e-6 ? 0 : dx / h, ux = dy * hz, uy = dz * hx - dx * hz, uz = -dy * hx, m = r * 1.5 + 1;
        byte c = Abs(dy) > 0.75 ? wood[0] : Abs(dx) >= Abs(dz) ? wood[1] : wood[2];
        g.Fill(Min(x0, x1) - m, Min(y0, y1) - m, Min(z0, z1) - m, Max(x0, x1) + m, Max(y0, y1) + m, Max(z0, z1) + m, (x, y, z) =>
        {
            x -= x0; y -= y0; z -= z0; double t = x * dx + y * dy + z * dz; if (t < 0 || t > l) return 0;
            return Abs(x * hx + z * hz) <= r && Abs(x * ux + y * uy + z * uz) <= rv ? c : 0;
        });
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
