using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CellarGenerator : IShapeGenerator
{
    public string Name => "Cellar";
    public string DisplayName => Lang.L("Cellar and stores", "Погреб, бочки и припасы");
    public string Description => Lang.L(
        "Barrels in a pyramid, on racks or standing, a giant tun, racks for bottles, crates and sacks with goods, a wine press, a larder with cheeses and hams, amphorae, a tavern bar and a whole vaulted wine cellar. Rows, tiers, size of the barrels, wood, hoops, goods and a brand on the lids.",
        "Бочки пирамидой, на стеллажах и стоячие, огромная бочка, стеллажи для бутылок, ящики и мешки с товаром, винный пресс, кладовая с сырами и окороками, амфоры, стойка таверны и целый сводчатый винный погреб. Ряды, ярусы, размер бочек, дерево, обручи, товар и клеймо на крышках.");

    static readonly string[] Kinds = { "Pyramid|Pyramid of barrels|Пирамида бочек", "Rack|Rack with barrels|Стеллаж с бочками", "Standing|Standing barrels|Стоячие бочки", "Tun|Giant tun|Огромная бочка", "Bottles|Bottle rack|Стеллаж для бутылок", "Diamond|Diamond bins|Ромбы с бутылками", "Crates|Crates|Ящики", "Sacks|Sacks|Мешки", "Press|Wine press|Винный пресс", "Larder|Larder|Кладовая", "Amphorae|Amphorae|Амфоры", "Bar|Tavern bar|Стойка таверны", "Vault|Vaulted cellar|Сводчатый погреб" };
    static readonly string[] Woods = { "Oak|Oak|Дуб", "Dark|Dark oak|Тёмный дуб", "Pine|Pine|Сосна", "Red|Mahogany|Красное дерево", "Grey|Old grey wood|Старое серое дерево" };
    static readonly int[] WoodRgb = { 0x9a6c3c, 0x62452e, 0xc09a62, 0x864432, 0x8b8378 };
    static readonly string[] Hoops = { "Iron|Iron|Железо", "Brass|Brass|Латунь", "Copper|Copper|Медь", "Willow|Willow|Лоза" };
    static readonly int[] HoopRgb = { 0x45474e, 0xcfa14a, 0xb9704a, 0xc9ae74 };
    static readonly string[] Goods = { "Mixed|Mixed|Разное", "Apples|Apples|Яблоки", "Vegetables|Vegetables|Овощи", "Grain|Grain, flour|Зерно, мука", "Fish|Fish|Рыба", "Bottles|Bottles|Бутылки", "Ore|Ore, coal|Руда, уголь", "Gold|Treasure|Сокровища", "Empty|Closed, empty|Закрыто, пусто" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("row", "In a row", "В ряду", 4, 1, 16), Slider("tiers", "Tiers", "Ярусов", 3, 1, 8), Slider("size", "Barrel, crate, voxels", "Бочка, ящик, вокс.", 14, 6, 48), Slider("deep", "Depth, %", "Глубина, %", 100, 60, 200), Menu("wood", "Wood", "Дерево", Woods), Menu("hoops", "Hoops, iron", "Обручи, металл", Hoops), Menu("goods", "Goods", "Товар", Goods), new ShapeParameter { Id = "text", Label = Lang.L("Brand on the lids", "Клеймо на крышках"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" },
        Check("taps", "Taps", "Краны", true), Check("light", "Candles, lantern", "Свечи, фонарь", true), Check("extra", "Small things around", "Мелочи вокруг", true), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Store(new Args(p, Parameters)).Build();

    sealed class Store
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, n, tiers, B, seed, goods; readonly double deep; readonly byte w0, w1, w2, h0, h1, dark, cork, wax, flame, glass0, glass1, glass2, paper, burlap, burlap1, burlap2, rope, wine, stone0, stone1, stone2, red, green, green1, gold, gold1, iron, iron1, cream; int roll;
        public Store(Args a)
        {
            this.a = a; kind = a["kind"]; n = a["row"]; tiers = a["tiers"]; B = a["size"]; seed = a["seed"]; goods = a["goods"]; deep = a["deep"] / 100.0; int w = WoodRgb[a["wood"]]; w0 = g.C(w); w1 = g.C(Tint(w, 1.13)); w2 = g.C(Tint(w, 0.76)); int h = HoopRgb[a["hoops"]]; h0 = g.C(h); h1 = g.C(Tint(h, 1.2)); dark = g.C(0x2a2320); cork = g.C(0xc99c63); wax = g.C(0xf2ecd8); flame = g.C(0xffb032); glass0 = g.C(0x2f5238); glass1 = g.C(0x47744c); glass2 = g.C(0x5b3a26); paper = g.C(0xece2c4); burlap = g.C(0xbf9f6c); burlap1 = g.C(0xcfb27f); burlap2 = g.C(0xa18455); rope = g.C(0x8a6b42); wine = g.C(0x7a1f33); stone0 = g.C(0x9a948a); stone1 = g.C(0xaca69b); stone2 = g.C(0x7f7a72); red = g.C(0xb8322c); green = g.C(0x5f8c42); green1 = g.C(0x86b05a); gold = g.C(0xe0ae3c); gold1 = g.C(0xf5cf62); iron = g.C(0x3a3b41); iron1 = g.C(0x55575f); cream = g.C(0xe9d79c); roll = seed * 977;
        }
        int Next(int k) { roll++; return (int)(Hash(roll, 31, seed) * k) % Max(1, k); }
        double Rnd() { roll++; return Hash(roll, 57, seed); }
        static int I(double v) => (int)Round(v);

        // a barrel: along 0 lies with the lid to -z, 1 stands; c0..c0+len along, the middle of the round at (p, q)
        void Barrel(Pen p, int along, double x, double y, double c0, double R, double len, int open = 0, bool tap = true, bool brand = true)
        {
            double r0 = R * 0.84; int rim = Max(1, I(R / 9)); int L0 = I(c0), L1 = I(c0 + len); int hoopW = Max(1, I(R / 7)); double[] at = R < 5.6 ? new[] { 0.22, 0.78 } : R < 6.6 ? new[] { 0, 0.30, 0.70, 1 } : new[] { 0, 0.20, 0.36, 0.64, 0.80, 1 }; int Rr = (int)Ceiling(R) + 1; double seg = Max(8, Floor(2 * PI * R / 4.2)); var hoop = new bool[L1 - L0]; foreach (double q in at) { int s = I(q * (len - hoopW)); for (int i = 0; i < hoopW; i++) if (s + i >= 0 && s + i < hoop.Length) hoop[s + i] = true; }
            for (int i = L0; i < L1; i++) { double t = (i + 0.5 - c0) / len * 2 - 1, r = r0 + (R - r0) * (1 - t * t); int fromLow = i - L0, fromTop = L1 - 1 - i; for (int da = -Rr; da < Rr; da++) for (int db = -Rr; db < Rr; db++) { double ax = I(x) + da + 0.5 - x, by = I(y) + db + 0.5 - y, q = Sqrt(ax * ax + by * by); if (q > r) continue; bool shell = q > r - Max(1.45, R / 9.0); byte c; if (shell) { int st = (int)Floor((Atan2(by, ax) / (2 * PI) + 1) * seg); c = hoop[fromLow] ? h0 : st % 3 == 0 ? w1 : st % 3 == 1 ? w0 : w2; } else if (along == 0 ? fromLow == rim || fromTop == rim : fromLow == rim || open == 0 && fromTop == rim) { int st = (int)Floor(((along == 0 ? ax : ax) + 200) / Max(3, R / 3)); c = st % 2 == 0 ? w1 : w0; } else if (along == 1 && open > 0 && fromTop == rim + 1 + (open == 2 ? 1 : 0)) c = Fill(I(x) + da, I(y) + db, open); else continue; if (along == 0) p.Set(I(x) + da, I(y) + db, i, c); else p.Set(I(x) + da, i, I(y) + db, c); } }
            if (along == 0) { if (tap && a.On("taps") && R >= 6) { int tx = I(x), ty = I(y - r0 * 0.62); p.Box(tx - 1, ty, L0 - 2, tx + 1, ty + 1 + (R > 14 ? 1 : 0), L0 + rim, h1); p.Box(tx - 1, ty - 1, L0 - 3, tx + 1, ty, L0 - 2, h1); p.Box(tx - 1, ty + 1, L0 - 2, tx + 1, ty + 3, L0 - 1, w2); } if (brand && a.Text("text").Trim().Length > 0) { var ls = Layout(a.Text("text"), r0 * 1.7, Max(1, I(R / 12)), out int size); int tall = 0; foreach (var q in ls) tall += q.Length * size + 1; int yy = I(y + tall / 2.0); foreach (var q in ls) { int tw = q[0].Length * size; for (int j = 0; j < tw; j++) for (int k = 0; k < q.Length * size; k++) if (q[k / size][j / size] == '#') p.Set(I(x) + tw / 2 - j - 1, yy - k - 1, L0 + rim, dark); yy -= q.Length * size + 1; } } }
        }
        byte Fill(int x, int y, int open) { double r = Hash(x * 3 + y, y * 5, seed); int k = goods == 0 ? (open * 7 + seed) % 5 : goods - 1; switch (k) { case 0: return r > 0.8 ? green1 : r > 0.4 ? red : g.C(0xd0483a); case 1: return r > 0.6 ? green1 : r > 0.3 ? green : g.C(0xd9772e); case 2: return r > 0.6 ? gold1 : g.C(0xd8b56a); case 3: return r > 0.6 ? g.C(0xbfc8cf) : r > 0.3 ? g.C(0x8c99a3) : g.C(0x6b7883); case 4: return wine; case 5: return r > 0.7 ? iron1 : dark; default: return r > 0.7 ? gold1 : gold; } }
        void Bottle(Pen p, int x, int y, int z, int len, bool butt) { byte c = new[] { glass0, glass1, glass2 }[Next(3)]; p.Box(x - 1, y - 1, z, x + 1, y + 1, z + len, c); if (butt) return; p.Box(x - 1, y - 1, z - 1, x + 1, y + 1, z, Next(3) == 0 ? gold : wine); }
        void StandBottle(Pen p, int x, int y, int z, int h) { byte c = new[] { glass0, glass1, glass2, g.C(0x3f5f7a) }[Next(4)]; p.Box(x - 1, y, z - 1, x + 1, y + h * 2 / 3, z + 1, c); p.Box(x - 1, y + h / 5, z - 2 + 1, x + 1, y + h / 2, z, paper); p.Set(x - 1, y + h * 2 / 3, z - 1, c); p.Box(x - 1, y + h * 2 / 3, z - 1, x, y + h, z, c); p.Set(x - 1, y + h, z - 1, cork); }
        void Candle(Pen p, int x, int y, int z, int h) { if (!a.On("light")) return; p.Box(x - 2, y, z - 2, x + 2, y + 1, z + 2, h1); p.Box(x - 1, y + 1, z - 1, x + 1, y + 1 + h, z + 1, wax); p.Box(x - 1, y + 1 + h, z - 1, x, y + 3 + h, z, flame); }
        void Lantern(Pen p, int x, int y, int z) { if (!a.On("light")) return; p.Box(x - 3, y, z - 3, x + 3, y + 1, z + 3, iron); p.Box(x - 2, y + 1, z - 2, x + 2, y + 6, z + 2, gold1); foreach (int s in new[] { -3, 2 }) foreach (int t in new[] { -3, 2 }) p.Box(x + s, y, z + t, x + s + 1, y + 7, z + t + 1, iron); p.Box(x - 3, y + 6, z - 3, x + 3, y + 7, z + 3, iron); p.Box(x - 2, y + 7, z - 2, x + 2, y + 8, z + 2, iron1); p.Box(x - 1, y + 8, z - 1, x + 1, y + 10, z + 1, iron); }
        void Mug(Pen p, int x, int y, int z) { p.Box(x, y, z, x + 4, y + 5, z + 4, w1); p.Box(x, y + 1, z, x + 4, y + 2, z + 4, h0); p.Box(x + 4, y + 1, z + 1, x + 5, y + 4, z + 3, w2); p.Box(x + 4, y + 2, z + 1, x + 5, y + 3, z + 3, 0); p.Box(x, y + 5, z, x + 4, y + 6, z + 4, wax); p.Box(x + 1, y + 6, z + 1, x + 3, y + 7, z + 3, wax); }

        // ---- barrels ----
        double Long => B * 1.45 * deep;
        void Pyramid(Pen p, int count, int rows, double z0, bool lie = true)
        {
            double R = B / 2.0, up = Round(R * 1.74); int bw = Max(2, I(B / 8.0)); for (int r = 0; r < rows; r++) { int m = count - r; if (m < 1) break; for (int i = 0; i < m; i++) Barrel(p, 0, R + i * B + r * R, bw + R + r * up, z0, R, Long); } foreach (double q in new[] { 0.18, 0.72 }) { int z = I(z0 + q * Long), t = Max(3, I(B / 5.0)); p.Box(-2, 0, z, I(count * B) + 2, bw, z + t, w2); for (int i = 0; i <= count; i++) { int cx = I(i * B); for (int k = 0; k < B / 4; k++) p.Box(cx - Max(1, B / 5 - k), bw + k, z, cx + Max(1, B / 5 - k), bw + k + 1, z + t, i == 0 || i == count ? w0 : w0); } }
        }
        void RackBarrels(Pen p)
        {
            double R = B / 2.0; int post = Max(3, B / 6), cell = B + 2, h = B + post + 2, len = I(Long), W = n * cell + post; for (int t = 0; t < tiers; t++) { int y = t * h + 3; foreach (int z in new[] { 1, len - post - 1 }) { p.Box(0, y, z, W, y + post, z + post, w1); } for (int i = 0; i < n; i++) { double cx = post / 2.0 + (i + 0.5) * cell; Barrel(p, 0, cx, y + post + R - 1, 0, R, len); foreach (int z0 in new[] { 1, len - post - 1 }) for (int z = z0; z < z0 + post; z++) for (int x = I(cx - R * 0.6); x < cx + R * 0.6; x++) for (int yy = y + post; yy < y + post + R * 0.5 && p.Get(x, yy, z) == 0; yy++) p.Set(x, yy, z, w0); foreach (int z in new[] { 1, len - post - 1 }) foreach (int s in new[] { -1, 1 }) for (int k = 0; k < B / 5; k++) p.Box(I(cx + s * (R - k * 0.6)) - 1, y + post + k, z, I(cx + s * (R - k * 0.6)) + 1, y + post + k + 1, z + post, w0); } }
            int H = tiers * h + 3; int step = Max(1, n / 3); for (int i = 0; ; i += step) { int x = Min(i, n) * cell; foreach (int z in new[] { -2, len - post + 2 }) p.Box(x, 0, z, x + post, H + 2, z + post, w2); foreach (int t in new[] { 0, tiers }) p.Box(x, t * h + (t == 0 ? 3 : 0), 0, x + post, t * h + (t == 0 ? 3 : 0) + post, len, w2); if (i >= n) break; if (i + step > n) i = n - step; } p.Box(-1, H, -3, W + 1, H + 2, len + 3, w0); if (a.On("extra")) { StandBottle(p, 6, H + 2, 6, 9); StandBottle(p, 10, H + 2, 9, 8); Candle(p, W / 2, H + 2, 6, 5); if (B >= 12) Barrel(p, 1, W - B * 0.4, B * 0.4 + 2, H + 2, B * 0.32, B * 0.7, 0, false, false); }
        }
        void Standing(Pen p)
        {
            double R = B / 2.0; int rows = Clamp(tiers, 1, 4); int len = I(B * 1.35); for (int r = 0; r < rows; r++) for (int i = 0; i < n - (r % 2); i++) { double x = R + i * (B + 0.6) + (r % 2) * R, z = R + r * B * 0.88; int k = (i * 5 + r * 3 + seed) % 7; bool front = r == 0; int open = goods == 8 ? 0 : front && k < 4 || k == 0 ? 1 + k : 0; Barrel(p, 1, x, z, 0, R, len, open, false, false); if (open == 0 && k == 5 && B >= 14) Candle(p, I(x), len, I(z), 5); if (open == 0 && k == 6 && B >= 14 && a.On("extra")) { Mug(p, I(x) - 4, len, I(z) - 2); StandBottle(p, I(x) + 4, len, I(z) + 1, 9); } } if (a.On("extra") && B >= 12) { Barrel(p, 0, n * (B + 0.6) + R * 1.1, R * 0.9, 0, R * 0.9, B * 1.3, 0, true); foreach (int s in new[] { -1, 1 }) p.Box(I(n * (B + 0.6) + R * 1.1 + s * R * 0.7) - 1, 0, 3, I(n * (B + 0.6) + R * 1.1 + s * R * 0.7) + 1, 3, I(B * 0.9), w2); }
        }
        void Tun(Pen p)
        {
            double R = B * 1.9, len = R * 1.7 * deep; int b = I(B * 0.45); double cy = b + R; Barrel(p, 0, 0, cy, 0, R, len, 0, false, false); int rim = Max(1, I(R / 9)); byte car = h1, car1 = w1; for (int x = -(int)R; x < R; x++) for (int y = -(int)R; y < R; y++) { double q = Sqrt(Sq(x + 0.5) + Sq(y + 0.5)) / R, t = Atan2(y + 0.5, x + 0.5); if (q > 0.72) continue; if (q > 0.64) { p.Set(x, I(cy) + y, rim - 1, w2); if (Frac(t / (2 * PI) * 14) < 0.32) p.Set(x, I(cy) + y, rim - 2, car); } double lx = Abs(x + 0.5) / R, ly = (y + 0.5) / R; bool grape = ly < 0.02 && ly > -0.34 && lx < 0.20 * (1 + (ly + 0.02) * 2.2) , leaf = ly >= 0.02 && ly < 0.22 && lx < 0.30 && lx > 0.02 && Sq((lx - 0.16) / 0.15) + Sq((ly - 0.11) / 0.08) < 1; if (a.Text("text").Trim().Length == 0 && (grape || leaf)) { p.Set(x, I(cy) + y, rim - 1, leaf ? green : (x + y * 2 + 300) % 5 < 3 ? g.C(0x6d3a78) : g.C(0x8a4f96)); if (grape) p.Set(x, I(cy) + y, rim - 2, (x + y * 2 + 300) % 5 < 2 ? g.C(0x6d3a78) : g.C(0x8a4f96)); } }
            if (a.Text("text").Trim().Length > 0) { var ls = Layout(a.Text("text"), R * 1.15, Max(1, I(R / 14)), out int size); int yy = I(cy + ls.Count * (ls[0].Length * size + 2) / 2.0); foreach (var q in ls) { int tw = q[0].Length * size; for (int j = 0; j < tw; j++) for (int k = 0; k < q.Length * size; k++) if (q[k / size][j / size] == '#') p.Set(tw / 2 - j - 1, yy - k - 1, rim - 1, car); yy -= q.Length * size + 2; } }
            int ty = I(cy - R * 0.62), th = Max(3, I(R / 9)); p.Box(-I(R * 0.26), ty - I(R * 0.16), rim - 1, I(R * 0.26), ty + I(R * 0.16), rim, w2); if (a.On("taps")) { p.Box(-th / 2, ty - th / 2, -I(R * 0.22), th / 2 + th % 2, ty + th / 2 + 1, rim, h1); p.Box(-th / 2, ty - th, -I(R * 0.22), th / 2 + th % 2, ty - th / 2, -I(R * 0.22) + th, h1); p.Box(-th, ty + th / 2 + 1, -I(R * 0.16), th, ty + th / 2 + 3, -I(R * 0.16) + 2, w2); }
            foreach (double q in new[] { 0.12, 0.76 }) { int z = I(q * len), d = Max(4, I(len * 0.12)); p.Fill(-R * 0.95, 0, z, R * 0.95, cy - R * 0.45, z + d, (x, y, zz) => { double r = Sqrt(x * x + Sq(y - cy)); return r > R * 0.97 && Abs(x) < R * 0.92 - y * 0.10 ? (int)(y / Max(3, B / 4.0)) % 2 == 0 ? w0 : w2 : 0; }); }
            // a ladder and a bench with mugs
            if (!a.On("extra")) return; int lx0 = I(R * 0.98); for (int y = 0; y < cy + R * 0.8; y++) { int z = I(len * 0.16 - 0) , x = lx0 + I((1 - y / (cy + R * 0.8)) * R * 0.30); foreach (int s in new[] { 0, Max(6, B / 2) }) p.Box(x, y, z + s, x + 2, y + 1, z + s + 1, w1); if (y % 5 == 3) p.Box(x, y, z, x + 1, y + 1, z + Max(6, B / 2), w1); } Barrel(p, 1, -R * 0.86, -B * 0.8, 0, B * 0.42, B * 1.0, 0, false, false); Mug(p, I(-R * 0.86) - 4, I(B * 1.0), I(-B * 0.8) - 2); Mug(p, I(-R * 0.86) + 2, I(B * 1.0), I(-B * 0.8) - 3);
        }

        // ---- bottles ----
        void BottleGrid(Pen p, int cols, int rows, int depth)
        {
            const int c = 5; int W = cols * c + 1, H = rows * c + 1; p.Box(-1, 0, 1, W + 1, 3, depth, w2); for (int i = 0; i <= cols; i++) p.Box(i * c, 3, 1, i * c + 1, 3 + H, depth, i == 0 || i == cols ? w0 : w1); for (int j = 0; j <= rows; j++) p.Box(0, 3 + j * c, 0, W, 4 + j * c, depth, w0); p.Box(0, 3, depth - 1, W, 3 + H, depth, w2); p.Box(-2, 3 + H, -1, W + 2, 5 + H, depth, w1); for (int i = 0; i < cols; i++) for (int j = 0; j < rows; j++) if (Next(10) < 7 && goods != 8) Bottle(p, i * c + 3, 3 + j * c + 3 - 1, Next(3) == 0 ? 0 : 1, depth - 3, Next(4) == 0);
        }
        void DiamondRack(Pen p, int cols, int rows, int depth)
        {
            int c = Max(14, B + 2); c += c % 2; int W = cols * c + 1, H = rows * c + 1; p.Box(-2, 0, 0, W + 2, 3, depth, w2); for (int x = 0; x < W; x++) for (int y = 0; y < H; y++) { int px = x % c, py = y % c, v = Abs(px - c / 2), d = Abs(v + py - c / 2), e = Abs(py - c / 2 - v); bool bar = d <= 1 && py <= c / 2 || e <= 1 && py >= c / 2 || Abs(py - c / 2) + v == c / 2; double m = Abs(px - c / 2.0) + Abs(py - c / 2.0); bool lat = Abs(m - c / 2.0) < 1.01; if (lat) for (int z = 0; z < depth; z++) p.Set(x, 3 + y, z, z == 0 ? w1 : w0); } p.Box(-2, 3, 0, 0, 3 + H, depth, w0); p.Box(W, 3, 0, W + 2, 3 + H, depth, w0); p.Box(-3, 3 + H, -1, W + 3, 5 + H, depth, w1); p.Box(0, 3, depth - 1, W, 3 + H, depth, w2);
            if (goods != 8) for (int i = 0; i <= cols * 2; i++) for (int j = 0; j <= rows * 2; j++) { if ((i + j) % 2 == 0) continue; double cx = i * c / 2.0, cy = j * c / 2.0; int full = 2 + Next(5); for (int r = 0; r < full; r++) for (int k = 0; k <= r; k++) { double by = cy - c / 2.0 + 3.6 + r * 2.0, bx = cx + (k - r / 2.0) * 3.0; if (Abs(bx - cx) + Abs(by - cy) > c / 2.0 - 2.4) continue; int x = I(bx), y = 3 + I(by); if (x < 2 || x > W - 2 || y < 4 || y > 2 + H) continue; while (y > 4 && p.Get(x - 1, y - 2, depth - 3) == 0 && p.Get(x, y - 2, depth - 3) == 0) y--; Bottle(p, x, y, 1 + Next(2), depth - 4, Next(3) == 0); } } if (a.On("extra")) { StandBottle(p, 8, 5 + H, 6, 10); StandBottle(p, 13, 5 + H, 8, 9); Candle(p, W / 2, 5 + H, 7, 5); Mug(p, W - 14, 5 + H, 4); }
        }

        // ---- crates and sacks ----
        void Heap(Pen p, int x0, int y, int z0, int w, int d, int what)
        {
            int k = what; double cx = x0 + w / 2.0, cz = z0 + d / 2.0; if (k == 4) { for (int i = 0; i + 3 <= w; i += 3) for (int j = 0; j + 3 <= d; j += 3) { p.Box(x0 + i, y - 2, z0 + j, x0 + i + 2, y + 1, z0 + j + 2, new[] { glass0, glass1, glass2 }[Next(3)]); p.Set(x0 + i, y + 1, z0 + j, glass1); p.Set(x0 + i, y + 2, z0 + j, wine); } for (int i = 0; i < w; i++) for (int j = 0; j < d; j++) if (p.Get(x0 + i, y - 1, z0 + j) == 0) p.Set(x0 + i, y - 1, z0 + j, cream); return; }
            double s = k == 1 ? 3.4 : k == 6 ? 1.2 : 2.6; for (int i = 0; i < w; i++) for (int j = 0; j < d; j++) { double e = 1 - Max(Abs(i + 0.5 - w / 2.0) / (w / 2.0), Abs(j + 0.5 - d / 2.0) / (d / 2.0)); int gx = (int)(i / s), gz = (int)(j / s); double hh = Hash(gx + x0, gz + z0, seed); int top = y - 1 + (int)(Min(1, e * 2.2) * 2.4 + hh * 1.3); byte c; switch (k) { case 0: c = hh > 0.75 ? green1 : hh > 0.35 ? red : g.C(0xd0483a); break; case 1: c = hh > 0.66 ? green1 : hh > 0.33 ? g.C(0xd9772e) : g.C(0x9c7446); break; case 2: c = hh > 0.6 ? gold1 : g.C(0xd8b56a); break; case 3: c = hh > 0.6 ? g.C(0xbfc8cf) : hh > 0.3 ? g.C(0x8c99a3) : g.C(0x6b7883); break; case 5: c = hh > 0.7 ? g.C(0xb9704a) : hh > 0.4 ? iron1 : dark; break; default: c = hh > 0.93 ? red : hh > 0.86 ? g.C(0x4aa3c9) : hh > 0.45 ? gold1 : gold; break; } for (int yy = y - 3; yy <= top; yy++) p.Set(x0 + i, yy, z0 + j, c); }
        }
        int What() => goods == 0 ? Next(7) : goods - 1;
        void Crate(Pen p, int x, int y, int z, int w, int h, int d, bool open)
        {
            int bd = Max(3, h / 4); for (int px = 0; px < w; px++) for (int py = 0; py < h; py++) for (int pz = 0; pz < d; pz++) { bool sx = px == 0 || px == w - 1, sz = pz == 0 || pz == d - 1; if (!sx && !sz && py > 0 && (open || py < h - 1)) continue; int post = Max(2, w / 8); bool corner = (px < post || px >= w - post) && (pz < post || pz >= d - post); int row = py / bd; bool gap = py % bd == bd - 1 && py < h - 1; byte c = !sx && !sz ? (px / 3) % 2 == 0 ? w0 : w1 : corner ? w2 : gap ? 0 == 1 ? w0 : w2 : row % 2 == 0 ? w0 : w1; p.Set(x + px, y + py, z + pz, c); } if (open) Heap(p, x + 1, y + h - 2, z + 1, w - 2, d - 2, What()); else if (h > 9 && Next(2) == 0) for (int i = 2; i < Min(w, h) - 2; i++) p.Set(x + i * w / Min(w, h), y + i, z - 0, w2);
        }
        void Crates(Pen p)
        {
            int w = B, h = I(B * 0.72), d = I(B * deep); for (int t = 0; t < tiers; t++) { int m = n - t; if (m < 1) break; for (int i = 0; i < m; i++) { int x = i * (w + 2) + t * (w + 2) / 2 + Next(3) - 1, z = Next(4) - 1; bool top = t == tiers - 1 || t == n - 1 || i == 0 && false; bool open = goods != 8 && (top || t == 0 && tiers == 1); Crate(p, x, t * h, z, w, h, d, open || Next(5) == 0 && goods != 8 && t == Min(tiers, n) - 1); } }
            if (!a.On("extra")) return; int at = n * (w + 2); Sack(p, at + 7, 0, 6, 6.2, 11, goods != 8 ? What() : -1); Crate(p, -w * 2 / 3 - 3, 0, -4, w * 2 / 3, h * 2 / 3, d * 2 / 3, goods != 8); if (a.On("light")) Lantern(p, at + 5, 0, -6);
        }
        // a standing sack; what < 0: tied
        void Sack(Pen p, double cx, int y0, double cz, double r, int h, int what)
        {
            p.Fill(cx - r - 1, y0, cz - r, cx + r + 1, y0 + h + 4, cz + r, (x, y, z) => { double v = (y - y0) / h; if (v > 1) { if (what >= 0) return 0; double e = 1.0 + (v - 1) * h * 0.55; return Sq(x - cx) + Sq(z - cz) < e * e + 0.6 && y < y0 + h + 3 ? burlap1 : 0; } double b = v < 0.12 ? 0.86 + v : v < 0.72 || what >= 0 ? 1.0 - 0.10 * Sq(v - 0.4) * 4 : 1.0 - Pow((v - 0.72) / 0.28, 1.5) * 0.72; double q = Pow(Pow(Abs((x - cx) / (r * b)), 2.6) + Pow(Abs((z - cz) / (r * b * 0.84)), 2.6), 1 / 2.6); if (q > 1) return 0; if (what >= 0 && y > y0 + h - 2 && q < 0.72) return -1; if (v > 0.94) return what >= 0 ? burlap1 : rope; return Noise(x / 2.6 + 90, y / 3.4 + z / 5 + 90, seed) > 0.60 ? burlap2 : what >= 0 && v > 0.84 ? burlap1 : burlap; }); if (what >= 0) { int m = Max(2, I(r * 0.72)); for (int i = -m; i < m; i++) for (int k = -m; k < m; k++) { double q = Sqrt(Sq((i + 0.5) / (r * 0.80)) + Sq((k + 0.5) / (r * 0.66))); if (q > 1) continue; double hh = Hash(I(cx + i) / (what == 1 ? 3 : 2), I(cz + k) / (what == 1 ? 3 : 2), seed); byte c = what == 0 ? hh > 0.7 ? green1 : red : what == 1 ? hh > 0.5 ? g.C(0xb58a52) : g.C(0x9c7446) : what == 2 ? hh > 0.5 ? gold1 : g.C(0xe0c07a) : what == 3 ? wax : what == 4 ? g.C(0x5a3a26) : what == 5 ? hh > 0.6 ? iron1 : dark : hh > 0.5 ? gold1 : gold; int top = y0 + h - 1 + (q < 0.6 ? 1 : 0); for (int y = y0 + h - 3; y < top; y++) p.Set(I(cx) + i, y, I(cz) + k, c); } }
        }
        void LyingSack(Pen p, double cx, double y0, double cz, double rx, double ry, double rz, bool endwise) => p.Fill(cx - rx - 2, y0, cz - rz - 2, cx + rx + 2, y0 + ry * 2, cz + rz + 2, (x, y, z) => { double q = Pow(Abs((x - cx) / rx), 3) + Pow(Abs((y - y0 - ry) / ry), 2.4) + Pow(Abs((z - cz) / rz), 3); if (q > 1) return 0; double al = endwise ? Abs(z - cz) / rz : Abs(x - cx) / rx; return al > 0.86 ? rope : Noise(x / 3.0 + 90, y / 2.6 + z / 4 + 90, seed) > 0.60 ? burlap2 : Abs(y - y0 - ry) < 0.6 && al < 0.8 ? burlap1 : burlap; });
        void Sacks(Pen p)
        {
            double rx = B * 0.62, ry = B * 0.21, rz = B * 0.40 * deep; for (int t = 0; t < tiers; t++) { int m = n - t; if (m < 1) break; for (int d = 0; d < 2; d++) for (int i = 0; i < m; i++) LyingSack(p, rx + i * rx * 1.94 + t * rx * 0.97, t * ry * 1.86, rz + d * rz * 1.9 + (t % 2) * 1.5, rx, ry, rz, false); } if (!a.On("extra")) return; double at = n * rx * 1.94; double r = Max(5, B * 0.42); for (int i = 0; i < 3; i++) Sack(p, at + r + 2 - i * r * 2.3, 0, -r - 2 + (i % 2) * 2, r, I(r * 1.9), goods == 8 ? -1 : i == 1 ? -1 : What()); if (a.On("light")) Lantern(p, I(at + r * 3), 0, 6);
        }

        void Press(Pen p)
        {
            double k = B / 16.0; int U(double v) => Max(1, I(v * k)); double cx = 0, cz = 0; foreach (int s in new[] { -1, 1 }) { p.Box(I(s * 19 * k) - U(2.5), 0, -U(3), I(s * 19 * k) + U(2.5), U(58), U(3), w0); p.Box(I(s * 19 * k) - U(3), 0, -U(12), I(s * 19 * k) + U(3), U(4), U(12), w2); foreach (int t in new[] { -1, 1 }) for (int i = 0; i < U(9); i++) p.Box(I(s * 19 * k) - U(1.5), U(4) + i, t > 0 ? U(3) : -U(3) - U(9) + i, I(s * 19 * k) + U(1.5), U(4) + i + 1, t > 0 ? U(3) + U(9) - i : -U(3), w0); } p.Box(-U(25), U(50), -U(4), U(25), U(58), U(4), w1); p.Box(-U(25), U(58), -U(4.6), U(25), U(60), U(4.6), w2); p.Box(-U(19), U(7), -U(4), U(19), U(12), U(4), w2);
            Lathe(p, 0, 0, new[] { U(12) * 1.0, 15 * k, U(12) + 5 * k, 15.6 * k }, w0, Max(1.5, 1.6 * k), (y, t) => Frac(t / (2 * PI) * 22) < 0.5 ? w0 : w1); p.Fill(-16 * k, U(12), -16 * k, 16 * k, U(12) + 2 * k, 16 * k, (x, y, z) => Sqrt(x * x + z * z) < 14.6 * k ? wine : 0); p.Fill(-14 * k, U(12) + 2 * k, -14 * k, 14 * k, 38 * k, 14 * k, (x, y, z) => { double q = Sqrt(x * x + z * z); if (q > 12.4 * k) return 0; bool hoop = Abs(y - 18 * k) < 1.0 * Max(1, k) || Abs(y - 33 * k) < 1.0 * Max(1, k); if (q > 11 * k) return hoop ? h0 : Frac(Atan2(z, x) / (2 * PI) * Max(12, Floor(24 * Min(1.4, k)))) < 0.62 ? w1 : 0; return y < 31 * k ? Hash(I(x / 2 + 50), I(z / 2 + y / 2 + 50), 3) > 0.5 ? g.C(0x6d3a78) : g.C(0x8a4f96) : y < 34 * k ? w2 : 0; });
            p.Fill(-3 * k - 1, 33 * k, -3 * k - 1, 3 * k + 1, 70 * k, 3 * k + 1, (x, y, z) => { double q = Sqrt(x * x + z * z); double th = Frac(y / Max(3, 3 * k) + Atan2(z, x) / (2 * PI)); return q < (th < 0.5 ? 2.6 * Max(0.8, k) : 1.8 * Max(0.8, k)) ? th < 0.5 ? h1 : h0 : 0; }); p.Box(-U(6), I(34 * k), -U(6), U(6), I(38 * k), U(6), w0); int hy = I(68 * k); p.Box(-U(4), hy, -U(4), U(4), hy + U(4), U(4), w2); p.Box(-U(24), hy + U(1), -U(1), U(24), hy + U(3), U(1), w1); p.Box(-U(1), hy + U(1), -U(16), U(1), hy + U(3), U(16), w1); p.Box(-U(2), U(12), -U(20), U(2), U(14), -U(13), w0); Barrel(p, 1, 0, -20 * k - 3, 0, Max(5, 6 * k), Max(6, 9 * k), 5, false, false); if (a.On("extra")) { Barrel(p, 1, 34 * k, 4, 0, 7 * k, 20 * k, 0, false); Crate(p, I(-46 * k), 0, -6, U(16), U(10), U(14), false); Heap(p, I(-46 * k) + 1, U(10), -5, U(16) - 2, U(14) - 2, 0); for (int x = I(-46 * k) + 1; x < I(-46 * k) + U(16) - 1; x++) for (int z = -5; z < -5 + U(14) - 2; z++) for (int y = U(10) - 1; y < U(10) + 6; y++) if (p.Get(x, y, z) != 0) p.Set(x, y, z, Hash(x / 2, z / 2 + y, 5) > 0.5 ? g.C(0x6d3a78) : g.C(0x8a4f96)); StandBottle(p, I(34 * k), I(20 * k), 4, 10); }
        }

        void Larder(Pen p)
        {
            int W = Max(48, n * 16), D = I(16 * deep), th = 2, h = 18, H = tiers * h + 4; foreach (int x in new[] { 0, W - 3 }) p.Box(x, 0, 0, x + 3, H, D, w0); p.Box(0, 0, D - 1, W, H, D, w2); for (int t = 0; t <= tiers; t++) { int y = t == 0 ? 2 : t * h + 2; p.Box(t == tiers ? -1 : 3, y, t == tiers ? -1 : 0, t == tiers ? W + 1 : W - 3, y + th, D, w1); if (t < tiers) p.Box(3, y, 0, W - 3, y + 1, 1, w2); if (t == tiers) break; int at = 5; while (at < W - 8) { int kd = t == 0 ? Next(3) : 3 + Next(6), top = y + th; if (goods != 0 && goods != 8 && Next(3) == 0) kd = 9; switch (kd) { case 0: { int w = Min(14, W - 6 - at); if (w < 9) { at += w; break; } Crate(p, at, top, 1, w, 8, D - 3, goods != 8); at += w + 2; break; } case 1: Sack(p, at + 6, top, D / 2.0, 5.4, 11, goods == 8 ? -1 : What()); at += 13; break; case 2: if (at + 12 > W - 4) { at += 6; break; } Barrel(p, 1, at + 6, D / 2.0, top, 5.6, 13, goods == 8 ? 0 : 1 + Next(4), false, false); at += 13; break; case 3: { double r = 4.6; if (at + 10 > W - 4) { at += 6; break; } byte rind = Next(2) == 0 ? g.C(0xd99a35) : g.C(0xc4452f); bool cut = Next(2) == 0; Lathe(p, at + 5, D / 2.0, new[] { top, r, top + 4.0, r }, rind); if (cut) { p.Box(at + 5, top, 0, at + 10, top + 4, D / 2, 0); for (int y0 = top; y0 < top + 4; y0++) { p.Box(at + 5, y0, D / 2, at + 9, y0 + 1, D / 2 + 1, cream); p.Box(at + 4, y0, D / 2 - 4, at + 5, y0 + 1, D / 2, cream); } } if (Next(2) == 0 && !cut) Lathe(p, at + 5, D / 2.0, new[] { top + 4.0, r - 1, top + 7.0, r - 1 }, cream); at += 11; break; }
                        case 4: case 5: for (int i = 0; i < 3 && at + 4 < W - 4; i++) { byte c = new[] { red, green, g.C(0xd9772e), g.C(0x6d3a78), gold }[Next(5)]; p.Box(at, top, D / 2 - 2, at + 4, top + 6, D / 2 + 2, g.C(0xc9dde0)); p.Box(at, top, D / 2 - 2, at + 4, top + 4, D / 2 + 2, c); p.Box(at, top + 6, D / 2 - 2, at + 4, top + 7, D / 2 + 2, burlap1); at += 5; } at += 1; break; case 6: for (int i = 0; i < 3 && at + 3 < W - 4; i++) { StandBottle(p, at + 1, top, D / 2, 9 + Next(3)); at += 4; } at += 1; break; case 7: Lathe(p, at + 4, D / 2.0, new[] { top, 2.4, top + 4.0, 3.6, top + 7.0, 2.4, top + 8.0, 2.8 }, g.C(0xb5643e)); at += 9; break; case 8: p.Box(at, top, 3, at + 8, top + 3, D - 4, g.C(0xc88a45)); p.Box(at + 1, top + 3, 4, at + 7, top + 4, D - 5, g.C(0xdba25a)); at += 10; break; default: if (at + 12 > W - 4) { at += 6; break; } Crate(p, at, top, 2, 12, 6, D - 4, true); at += 14; break; } } }
            if (a.On("extra")) { int y = tiers * h + 2; for (int i = 0; i < W / 13; i++) { int x = 7 + i * 13, kd = Next(3); p.Box(x, y - 3, 2, x + 1, y, 3, iron); if (kd == 0) { Lathe(p, x + 0.5, 2.5, new[] { y - 11.0, 1.4, y - 8.0, 2.9, y - 5.0, 1.7, y - 3.0, 0.9 }, g.C(0x9c4a3a), 0, (yy, t) => yy < y - 9 ? wax : g.C(0x9c4a3a)); } else if (kd == 1) { for (int j = 0; j < 4; j++) p.Box(x - 1, y - 4 - j * 2, 1, x + 2, y - 3 - j * 2, 4, j % 2 == 0 ? wax : cream); p.Box(x, y - 11, 2, x + 1, y - 3, 3, rope); } else { p.Box(x - 1, y - 9, 1, x + 2, y - 4, 4, green); p.Box(x - 2, y - 8, 2, x + 3, y - 6, 3, green1); } } Candle(p, W / 2, H, 6, 5); Barrel(p, 0, W - 10, H + 6, 1, 6, D - 2, 0); p.Box(W - 15, H, 3, W - 12, H + 2, D - 3, w2); p.Box(W - 8, H, 3, W - 5, H + 2, D - 3, w2); Crate(p, 4, H, 2, 14, 9, D - 4, goods != 8); }
        }

        void Amphorae(Pen p)
        {
            double k = B / 16.0; int rows = Clamp(tiers, 1, 3), step = I(15 * k), post = Max(2, I(2 * k)), W = n * step + post; byte c0 = g.C(0xc0764a), c1 = g.C(0xd08c5e), c2 = g.C(0x9d5a36), bl = g.C(0x33272a); for (int r = 0; r < rows; r++) { int z = r * I(15 * k); for (int i = 0; i < n; i++) { double x = post / 2.0 + (i + 0.5) * step, cz = z + step / 2.0; int style = (i + r + seed) % 3; double y0 = Max(1, I(1.6 * k)); var prof = Smooth(new[] { y0, 0.8 * k, y0 + 4 * k, 1.8 * k, y0 + 12 * k, 4.8 * k, y0 + 22 * k, 6.4 * k, y0 + 29 * k, 5.4 * k, y0 + 33 * k, 2.6 * k, y0 + 37 * k, 1.9 * k, y0 + 42 * k, 2.0 * k, y0 + 43 * k, 2.8 * k, y0 + 45 * k, 2.8 * k }); Lathe(p, x, cz, prof, c0, 0, (y, t) => { double v = (y - y0) / k; if (v > 43) return c2; if (style == 0) return v > 18 && v < 25 ? Frac(t / (2 * PI) * 8 + (v < 21.5 ? 0 : 0.5)) < 0.5 ? bl : c1 : v > 16.6 && v < 26.4 ? bl : c0; if (style == 1) return v > 20 && v < 22 || v > 25 && v < 26.4 ? c1 : v > 34 && v < 40 ? c2 : c0; return v < 12 ? c2 : v > 27 && v < 29 ? cream : c0; }); foreach (int s in new[] { -1, 1 }) { Rod(p, x + s * 2 * k, y0 + 41 * k, cz, x + s * 5.4 * k, y0 + 38 * k, cz, 0.9 * k, 0.9 * k, c2); Rod(p, x + s * 5.4 * k, y0 + 38 * k, cz, x + s * 4.6 * k, y0 + 30 * k, cz, 0.9 * k, 0.9 * k, c2); } Lathe(p, x, cz, new[] { y0 + 45 * k, 2.0 * k, y0 + 46.6 * k, 1.6 * k }, Next(2) == 0 ? cork : cream); } }
            int D = rows * I(15 * k); foreach (int y in new[] { I(6 * k), I(22 * k) }) for (int r = 0; r <= rows; r++) { int z = r * I(15 * k); p.Box(0, y, z - (r == 0 ? 0 : post / 2), W, y + post, z + post - (r == 0 ? 0 : post / 2), w0); } for (int i = 0; i <= n; i++) { foreach (int y in new[] { I(6 * k), I(22 * k) }) p.Box(i * step, y, 0, i * step + post, y + post, D + 1, w1); if (i % 2 == 0 || i == n) foreach (int z in new[] { 0, D - post / 2 }) p.Box(i * step, 0, z, i * step + post, I(26 * k), z + post, w2); } p.Box(0, 0, 0, W, Max(1, I(1.6 * k)), D + 2, w2);
        }

        void Bar(Pen p)
        {
            int W = Max(48, n * 16), H = 18, D = 14; p.Box(0, 0, 2, W, 2, D, w2); for (int x = 0; x < W; x++) for (int y = 2; y < H - 2; y++) { int px = x % 16; bool fr = px < 2 || px > 13 || y < 5 || y > H - 5; p.Set(x, y, fr ? 0 : 1, fr ? w0 : (x / 3) % 2 == 0 ? w1 : w0); p.Set(x, y, 1, w0); p.Set(x, y, 2, w2); } p.Box(0, 2, 1, 2, H - 2, D, w0); p.Box(W - 2, 2, 1, W, H - 2, D, w0); p.Box(-2, H - 2, -3, W + 2, H, D + 1, w1); p.Box(-2, H - 2, -3, W + 2, H - 1, D + 1, w2); p.Box(0, 4, -4, W, 5, -3, h1); for (int x = 4; x < W; x += 16) p.Box(x, 4, -4, x + 1, 5, 1, h1);
            int k0 = W / 2 - 14; foreach (int x in new[] { k0, k0 + 15 }) { Barrel(p, 0, x + 7, H + 8, 1, 6.4, 13, 0); } p.Box(k0, H, 3, k0 + 29, H + 2, 5, w2); p.Box(k0, H, 10, k0 + 29, H + 2, 12, w2); for (int i = 0; i < 4; i++) { p.Box(k0 - 1 + i * 0, H, 3, k0 + 1, H + 5, 5, w2); } foreach (int x in new[] { 6, 14, W - 12, W - 20 }) if (x < k0 - 6 || x > k0 + 32) Mug(p, x, H, 2 + Next(4)); Candle(p, k0 - 6, H, 8, 5); if (k0 + 34 < W - 22) { p.Box(k0 + 33, H, 4, k0 + 41, H + 1, 10, w2); p.Box(k0 + 34, H + 1, 5, k0 + 39, H + 4, 9, g.C(0xc88a45)); }
            // shelves with bottles behind
            int z1 = D + 16, T = Max(1, Min(tiers, 4)), top = 22 + T * 14; p.Box(0, 0, z1 + 7, W, top, z1 + 8, w2); foreach (int x in new[] { 0, W / 2 - 1, W - 2 }) p.Box(x, 0, z1, x + 2, top, z1 + 8, w0); p.Box(-1, top, z1 - 1, W + 1, top + 2, z1 + 8, w1); p.Box(0, 0, z1, W, 16, z1 + 7, w0); for (int x = 2; x < W - 8; x += 12) { p.Box(x + 1, 2, z1 - 0, x + 11, 14, z1 + 1, w1); p.Box(x + 5, 8, z1 - 1, x + 7, 9, z1, h1); } p.Box(-1, 16, z1 - 2, W + 1, 18, z1 + 8, w1); for (int t = 0; t < T; t++) { int y = 18 + t * 14; if (t > 0) p.Box(2, y - 1, z1 + 1, W - 2, y, z1 + 7, w1); for (int x = 4; x < W - 4; x += 4) { if (x > W / 2 - 4 && x < W / 2 + 4) continue; int q = Next(9); if (q < 6) StandBottle(p, x, y, z1 + 4, 8 + Next(4)); else if (q == 6 && x + 6 < W / 2 - 3) { Mug(p, x, y, z1 + 2); x += 3; } } } if (a.Text("text").Trim().Length > 0) { var ls = Layout(a.Text("text"), W - 12, 2, out int size); int tw = 1; foreach (var q in ls) tw = Max(tw, q[0].Length * size); int tall = ls.Count * (ls[0].Length * size + 2) + 2, yy = top + 2 + tall - 2; p.Box(W / 2 - tw / 2 - 3, top + 2, z1 + 1, W / 2 + tw / 2 + 3, top + 2 + tall, z1 + 4, w2); foreach (var q in ls) { int w = q[0].Length * size; for (int j = 0; j < w; j++) for (int i = 0; i < q.Length * size; i++) if (q[i / size][j / size] == '#') p.Set(W / 2 + w / 2 - j - 1, yy - i - 1, z1 + 0, gold1); yy -= q.Length * size + 2; } }
            if (a.On("extra")) for (int x = 12; x < W - 6; x += 22) { Barrel(p, 1, x, -14, 0, 5.6, 11, 0, false, false); p.Fill(x - 5, 11, -19, x + 5, 12, -9, (px, y, pz) => Sq(px - x) + Sq(pz + 14) < 22 ? red : 0); } foreach (int x in new[] { W / 5, W - W / 5 }) if (a.On("light")) { }
        }

        // ---- a cellar under a brick vault ----
        void Vault(Pen p)
        {
            double R = B / 2.0; int m = n, rows = Min(tiers, m), inner = m * B + 8, wallH = I(B * 1.6), len = I(Long) + 34, th = 7; double half = inner / 2.0; byte b0 = g.C(0x9c5140), b1 = g.C(0xac604c), b2 = g.C(0x84412f), mo = g.C(0xc3b49c); double rise = Min(half, (rows * R * 1.74 + B) * 1.02 + 8 - wallH + half * 0.55); rise = Max(half * 0.55, Min(half, rise)); double cy = wallH; p.Fill(-half - th, 0, 0, half + th, wallH + rise + th, len, (x, y, z) => { double ax = Abs(x); double q = y < cy ? ax / half : Sqrt(Sq(x / half) + Sq((y - cy) / rise)), q2 = y < cy ? ax / (half + th) : Sqrt(Sq(x / (half + th)) + Sq((y - cy) / (rise + th))); bool back = z > len - 4; if (q2 > 1) return 0; if (q < 1 && !back) return 0; double along = y < cy ? y : cy + Atan2(y - cy, half - 0 + 0.001 - (half - ax)) * half; if (q >= 1 && z < 3) { double ang = y < cy ? y : cy + Atan2((y - cy) / rise, ax / half) * half; int s = (int)Floor(ang / 6.0); return Frac(ang / 6.0) < 0.17 ? stone2 : s % 2 == 0 ? stone0 : stone1; } double al = back && q < 1 ? x + 400 : z + 400, up = back && q < 1 ? y : (y < cy ? y : cy + Atan2((y - cy) / rise, ax / half) * half); int row = (int)Floor(up / 4); double br = al + row % 2 * 4; if (Frac(up / 4) > 0.75 || Frac(br / 8) > 0.875) return mo; double hs = Hash((int)Floor(br / 8), row + (x > 0 ? 50 : 0), seed); return hs > 0.75 ? b2 : hs > 0.4 ? b0 : b1; });
            var q0 = p.At(-I(m * B / 2.0), 0, 0); int z0 = len - 5 - I(Long); Pyramid(q0, m, rows, z0); foreach (int s in new[] { -1, 1 }) { var r = p.At(I(s * half), 0, s > 0 ? z0 - 3 : z0 - 3 - 21, s > 0 ? 1 : 3); if (len > 50 && wallH >= 21) { BottleGrid(r.At(0, 0, -8), 4, Min(5, (wallH - 6) / 5), 8); } } Lantern(p, 0, I(wallH + rise) - 16, len / 3); p.Box(0, I(wallH + rise) - 6, len / 3, 1, I(wallH + rise) + 1, len / 3 + 1, iron); if (a.On("extra")) { Barrel(p, 1, -half * 0.45, 8, 0, B * 0.36, B * 0.95, 0, false, false); Candle(p, I(-half * 0.45), I(B * 0.95), 8, 5); StandBottle(p, I(-half * 0.45) + 4, I(B * 0.95), 6, 9); Crate(p, I(half * 0.30), 0, 4, 14, 9, 12, goods != 8); } if (a.Text("text").Trim().Length > 0) { var ls = Layout(a.Text("text"), inner * 0.8, 2, out int size); int yy = I(wallH + rise) + th + 3 + ls.Count * (ls[0].Length * size + 2); int tw = 1; foreach (var q in ls) tw = Max(tw, q[0].Length * size); p.Box(-tw / 2 - 3, I(wallH + rise) + 2, -2, tw / 2 + 3, yy + 1, 1, w2); foreach (var q in ls) { int w = q[0].Length * size; for (int j = 0; j < w; j++) for (int i = 0; i < q.Length * size; i++) if (q[i / size][j / size] == '#') p.Set(w / 2 - j - 1, yy - i - 1, -3, gold1); yy -= q.Length * size + 2; } }
        }
        static double Frac(double v) => v - Floor(v);

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)n * tiers * B * B * (kind == 4 || kind == 5 ? 6 : kind == 12 ? 12 : 8)); switch (kind) { case 0: Pyramid(g, n, Min(tiers, n), 0); if (a.On("extra")) { double R = B / 2.0; if (B >= 12) { Barrel(g, 1, n * B + R * 1.2, R, 0, R * 0.86, B * 1.2, goods == 8 ? 0 : 5, false, false); Mug(g, -8, 0, 2); } if (a.On("light")) Lantern(g, -7, 0, I(Long) - 6); } break; case 1: RackBarrels(g); break; case 2: Standing(g); break; case 3: Tun(g); break; case 4: BottleGrid(g, n * 3, tiers * 3, I(14 * deep)); if (a.On("extra")) { int H = tiers * 15 + 6; StandBottle(g, 5, H, 6, 10); StandBottle(g, 9, H, 8, 9); Candle(g, n * 8, H, 6, 5); if (n * 15 > 40) Mug(g, n * 15 - 10, H, 4); } break; case 5: DiamondRack(g, Max(1, n), tiers, I(14 * deep)); break; case 6: Crates(g); break; case 7: Sacks(g); break; case 8: Press(g); break; case 9: Larder(g); break; case 10: Amphorae(g); break; case 11: Bar(g); break; default: Vault(g); break; }
            Crumbs(g.S, 4); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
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
