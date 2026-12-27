using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class HousePlantsGenerator : IShapeGenerator
{
    public string Name => "HousePlants";
    public string DisplayName => Lang.L("House plants in pots", "Комнатные растения в горшках");
    public string Description => Lang.L(
        "Monstera, snake plant, cacti, ficus, palms, ferns, orchids, tulips, a lemon tree and thirty more plants, each grown by its own rule, in a pot, a basket, a cup, a box or hanging on ropes.",
        "Монстера, сансевиерия, кактусы, фикус, пальмы, папоротник, орхидея, тюльпаны, лимонное дерево и ещё три десятка растений, каждое растёт по своим правилам: в горшке, корзине, чашке, ящике или в кашпо на верёвках.");

    // "Id|English|Русский|height leaf second flower|pot, %"
    static readonly string[] Kinds = {
        "Monstera|Monstera|Монстера|28 3f7a3c 2f5e2f f2efe8|110", "Snake|Snake plant|Сансевиерия (щучий хвост)|22 3f6b3a 9fb84e f2efe8|90", "Cactus|Column cactus|Кактус-колонна|20 4f8a45 3a6b34 e59aa8|80", "Barrel|Barrel cactus|Круглый кактус|8 5c9440 e9d58a e9c03f|80", "Pear|Prickly pear|Опунция|17 5f9a4c 3a6b34 c2446a|80",
        "Fiddle|Fiddle-leaf fig|Фикус лировидный|36 4b8a3a 356b2c f2efe8|110", "Rubber|Rubber plant|Фикус каучуконосный|32 2f5e3a 6e2f36 f2efe8|100", "Palm|Areca palm|Пальма арека|36 5f9a3c 3f7a34 c9b18a|110", "Fan|Fan palm|Веерная пальма|32 4f8a3a 356b2c 7a5232|110", "Aloe|Aloe|Алоэ|11 6fa06a 4f7f55 db7a2b|80", "Spider|Spider plant|Хлорофитум|13 5c9440 e6e7b0 f2efe8|90",
        "Pothos|Pothos|Эпипремнум (ползучий)|12 5c9440 b6c95a f2efe8|80", "Pearls|String of pearls|Сенецио (нить жемчуга)|5 6fa04e 4f7f3a f2efe8|70", "Lily|Peace lily|Спатифиллум|20 2f6b36 3f8a45 f2efe8|90", "Fern|Fern|Папоротник|14 5fa03f 3f7a34 f2efe8|90", "Echeveria|Succulent rosette|Эхеверия|5 7fae93 c98aa0 e59aa8|60",
        "Orchid|Orchid|Орхидея|25 3f7a3c 6d8a4a c25576|70", "Lavender|Lavender|Лаванда|16 7f9a6a 5f7a54 7a4b9a|80", "Tulips|Tulips|Тюльпаны|16 4f8a45 3a6b34 b5342e|90", "Daffodil|Daffodils|Нарциссы|16 4f8a45 3a6b34 e9c03f|90", "Sunflower|Sunflower|Подсолнух|32 5c9440 3f7a34 e9c03f|90", "Rose|Rose bush|Роза|18 35602f 2a4a28 b5342e|90",
        "Hydrangea|Hydrangea|Гортензия|18 3f7a3c 2f5e2f 6f8fd0|110", "Geranium|Geranium|Герань|14 4f8a3a 356b2c db4a4a|90", "Anthurium|Anthurium|Антуриум|19 2f6b36 3f8a45 b5342e|90", "Poinsettia|Poinsettia|Пуансеттия (рождественская звезда)|15 35602f 2a4a28 b5342e|90", "Bamboo|Lucky bamboo|Бамбук счастья|26 5fa03f 8ab54a f2efe8|85", "Dracaena|Dracaena|Драцена|34 3f7a34 a8c05a 9a7a55|100",
        "Banana|Banana plant|Банан|40 5fa03f 86b84e 7a8a45|120", "Lemon|Lemon tree|Лимонное дерево|34 3f7a34 2f5e2f e9c03f|110", "Olive|Olive tree|Олива|34 8a9a72 6f7f5a 3a2c4a|110", "Topiary|Clipped box|Стриженый самшит|30 3f7a34 2f5e2f f2efe8|100", "Flytrap|Venus flytrap|Венерина мухоловка|9 6fae4a 4f8a3a c2446a|60", "Strelitzia|Bird of paradise|Стрелиция|33 3f7a4a 2f5e3a db7a2b|100",
        "Ivy|Ivy on a trellis|Плющ на решётке|28 35602f 5c9440 f2efe8|100", "Basil|Basil|Базилик|10 5fa03f 3f7a34 f2efe8|70", "Pampas|Dry reeds|Сухоцветы|32 c9b18a e6d7b4 b98261|70" };
    static readonly string[] Pots = { "Clay|Clay pot|Глиняный горшок", "Cylinder|Cylinder|Цилиндр", "Legs|On a wooden stand|На деревянной подставке", "Square|Square|Квадратный", "Bowl|Low bowl|Низкая чаша", "Basket|Wicker basket|Плетёная корзина", "Urn|Urn|Ваза на ножке", "Can|Tin can|Жестянка", "Cup|Cup|Чашка", "Bucket|Bucket|Ведро", "Face|Pot with a face|Горшок с лицом", "Hanging|Hanging on ropes|Подвесной на верёвках", "Box|Long box|Длинный ящик", "None|A clod of soil|Ком земли" };
    static readonly string[] Patterns = { "Plain|Plain|Гладкий", "Band|Band|Пояс", "Dipped|Dipped in paint|Окунули в краску", "Stripes|Stripes|Полосы", "Zigzag|Zigzag|Зигзаг", "Dots|Dots|Горошек", "Rings|Rings|Кольца" };

    public ShapeParameter[] Parameters => new[]
    {
        Menu("kind", "Plant", "Растение", Kinds), Slider("size", "Size, % (100: as in life)", "Размер, % (100: как в жизни)", 100, 30, 500), Slider("tall", "Height of the plant, %", "Высота растения, %", 100, 40, 250), Slider("lush", "How lush, %", "Пышность, %", 100, 40, 250),
        Menu("pot", "Pot", "Горшок", Pots), Slider("potsize", "Size of the pot, %", "Размер горшка, %", 100, 50, 250), Menu("pattern", "Pattern on the pot", "Узор на горшке", Patterns), Menu("main", "Colour of the pot", "Цвет горшка", Paints), Menu("second", "Second colour of the pot", "Второй цвет горшка", Paints), Check("saucer", "Saucer", "Поддон", true),
        Menu("leaf", "Colour of the leaves", "Цвет листьев", Paints), Menu("flower", "Colour of the flowers", "Цвет цветов", Paints), Slider("count", "How many pots in a row", "Сколько горшков в ряд", 1, 1, 8), Slider("gap", "Gap between them, voxels", "Промежуток между ними, вокс.", 6, 0, 48), Check("mix", "Different plants", "Разные растения", true), Slider("seed", "Variant", "Вариант", 1, 1, 99)
    };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var g = new Pen(); int n = a["count"], seed = a["seed"]; double u = a["size"] / 100.0, k = a["potsize"] / 100.0; string pot = IdOf(Pots[a["pot"]]);
        var who = new string[n]; for (int i = 0; i < n; i++) who[i] = Kinds[i > 0 && a.On("mix") ? (a["kind"] + 1 + (int)(D(seed, i, 1) * (Kinds.Length - 1))) % Kinds.Length : a["kind"]];
        double R(int i) => 5.2 * Num(who[i].Split('|')[4]) / 100 * k * (pot == "Bowl" ? 1.25 : 1);
        double all = -a["gap"] / u; for (int i = 0; i < n; i++) all += R(i) * 2 + a["gap"] / u; double at = all / 2; bool box = pot == "Box"; double top = 0, r0 = 0;
        if (box) { for (int i = 0; i < n; i++) r0 = Max(r0, R(i)); r0 *= 0.85; top = 8 * k; Trough(new Hand(g, u), a, Max(all, 26 * k) + 2, r0 * 2 + 2, top); }
        for (int i = 0; i < n; i++)
        {
            double r = R(i); at -= r; var h = new Hand(g, u).At(at, 0, 0); at -= r + a["gap"] / u; var f = who[i].Split('|'); var c = f[3].Split(' ');
            double lift = pot == "Hanging" ? 20 * k * (f[0] == "Pothos" || f[0] == "Pearls" || f[0] == "Spider" ? 1 : 0.5) : 0; if (!box) top = Pot(h, a, pot, r, lift, D(seed, i, 2)); else r = r0;
            var q = new Plant { g = h.g, u = u, y0 = top * u, r = (r - 1) * u, low = pot == "Hanging" ? -999 : 0, seed = seed + i * 13, lush = a["lush"] / 100.0, H = Num(c[0]) * u * a["tall"] / 100.0, big = u * Sqrt(a["tall"] / 100.0) };
            bool own = i == 0 || !a.On("mix"); int leaf = own && a["leaf"] > 0 ? PaintRgb[a["leaf"] - 1] : Hex(c[1]), flower = own && a["flower"] > 0 ? PaintRgb[a["flower"] - 1] : Hex(c[3]); int second = own && a["leaf"] > 0 ? Tint(leaf, 0.75) : Hex(c[2]);
            q.leaf = new[] { h.g.C(leaf), h.g.C(Tint(leaf, 1.15)), h.g.C(Tint(leaf, 0.85)) }; q.second = h.g.C(second); q.flower = new[] { h.g.C(flower), h.g.C(Tint(flower, 1.18)), h.g.C(Tint(flower, 0.78)) }; q.stem = h.g.C(Blend(leaf, 0x6f8238, 0.5)); q.wood = h.g.C(0x7a5232); q.white = h.g.C(0xf2efe8); q.yellow = h.g.C(0xe9c03f); q.brown = h.g.C(0x4a3020);
            q.Grow(f[0]);
        }
        Join(g.S, Max(1, (int)Ceiling(u)), 3 + (int)(2 * u * u)); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
    }
    static string IdOf(string line) => line.Substring(0, line.IndexOf('|'));
    static double D(int seed, int i, int k) { uint v = (uint)(i * 374761393 + k * 668265263 + seed * 69069); v = (v ^ v >> 13) * 1274126177u; v ^= v >> 16; v *= 2246822519u; v ^= v >> 13; return (v & 0xffffff) / 16777216.0; }

    // ---- pots ----
    static int Ink(string pattern, double turn, double t, double r) // which of the two colours at the height t (0..1)
    {
        switch (pattern)
        {
            case "Band": return t > 0.4 && t < 0.68 ? 1 : 0;
            case "Dipped": return t < 0.42 ? 1 : 0;
            case "Stripes": return ((int)Floor(turn / (2 * PI) * 12 + 100) & 1);
            case "Zigzag": { double w = turn / (2 * PI) * 8 + 100, z = Abs(w - Floor(w) - 0.5) * 2; return Abs(t - 0.32 - z * 0.34) < 0.12 ? 1 : 0; }
            case "Dots": { double w = turn / (2 * PI) * 10 + 100, v = t * 3 + 0.001; int row = (int)v; double x = w + row * 0.5 - Floor(w + row * 0.5) - 0.5, y = v - row - 0.5; return x * x + y * y < 0.1 ? 1 : 0; }
            case "Rings": return ((int)(t * 7) & 1);
            default: return 0;
        }
    }
    static double Pot(Hand h, Args a, string kind, double r, double lift, double dice)
    {
        double u = h.u; Pen g = h.g; bool plain = a["main"] == 0; int own = kind == "Clay" ? 0xb8683f : kind == "Basket" ? 0xc99a62 : kind == "Can" ? 0xaab1b9 : kind == "Bucket" ? 0x8d9096 : kind == "Cup" ? 0xe59aa8 : kind == "Urn" ? 0xb9b4a8 : 0xf2efe8, rgb = plain ? own : PaintRgb[a["main"] - 1], other = a["second"] > 0 ? PaintRgb[a["second"] - 1] : plain && kind == "Clay" ? 0xe6d7b4 : 0x3f6f9c;
        byte c = g.C(rgb), c2 = g.C(other), dark = g.C(Tint(rgb, 0.8)), light = g.C(Tint(rgb, 1.13)), soil = g.C(0x4a3626), wood = g.C(0x9a6a3f); string pat = IdOf(Patterns[a["pattern"]]); double H = (kind == "Bowl" ? 6 : kind == "Cup" ? 7 : kind == "Urn" ? 12 : kind == "Hanging" ? 7 : 9) * r / 5.2, y0 = lift;
        if (kind == "None") { g.Fill(-r * u, 0, -r * u, r * u, r * u, r * u, (x, y, z) => Sq(x / (r * u)) + Sq(z / (r * u)) + Sq(y / (r * 0.7 * u)) <= 1 ? soil : 0); return r * 0.55; }
        if (a.On("saucer") && (kind == "Clay" || kind == "Cylinder" || kind == "Square" || kind == "Bowl" || kind == "Face")) { double q = (r + (kind == "Clay" ? 0.3 : 1.2)) * u; if (kind == "Square") g.Box(-(int)Round(q), 0, -(int)Round(q), (int)Round(q), Max(1, (int)Round(u)), (int)Round(q), dark); else g.Fill(-q, 0, -q, q, Max(1, Round(u)), q, (x, y, z) => x * x + z * z <= q * q ? dark : 0); y0 = Max(1, Round(u)) / u; }
        if (kind == "Legs")
        {
            double q = r + 0.6; int s = Max(1, (int)Round(u)), w = (int)Round(q * u); y0 = 4 * r / 5.2; int leg = (int)Round((y0 + 3) * u);
            g.Box(-w, 0, -s / 2, -w + s, leg, -s / 2 + s, wood); g.Box(w - s, 0, -s / 2, w, leg, -s / 2 + s, wood); g.Box(-s / 2, 0, -w, -s / 2 + s, leg, -w + s, wood); g.Box(-s / 2, 0, w - s, -s / 2 + s, leg, w, wood);
            int m = (int)Round((y0 - 1) * u); g.Box(-w, m, -s / 2, w, m + s, -s / 2 + s, wood); g.Box(-s / 2, m, -w, -s / 2 + s, m + s, w, wood);
        }
        double Side(double t) // the radius at the height t (0..1)
        {
            switch (kind)
            {
                case "Clay": return t > 0.78 ? r : r * (0.66 + 0.27 * t);
                case "Bowl": return r * Sqrt(Max(0.1, 1 - Sq(1 - Min(1, t + 0.18)) * 0.95));
                case "Basket": return r * (0.86 + 0.2 * Sin(Min(1, t) * PI * 0.8));
                case "Urn": return t < 0.1 ? r * 0.72 : t < 0.3 ? r * (0.34 + Abs(t - 0.2) * 1.2) : t > 0.9 ? r * 1.1 : r * (0.62 + 0.38 * Sin((t - 0.3) / 0.6 * PI * 0.62));
                case "Cup": return r * (0.72 + 0.28 * Sqrt(t)); case "Bucket": return r * (0.76 + 0.24 * t); case "Face": return r * (0.8 + 0.2 * Sin(t * PI * 0.75)); case "Hanging": return r * Sqrt(Max(0.12, 1 - Sq(1 - Min(1, t + 0.1)))); default: return r;
            }
        }
        double b = y0 * u, e = (y0 + H) * u, wall = Max(1, u);
        g.Fill(-r * 1.25 * u, b, -r * 1.25 * u, r * 1.25 * u, e, r * 1.25 * u, (x, y, z) =>
        {
            double t = (y - b) / (e - b), q = kind == "Square" ? Max(Abs(x), Abs(z)) : Sqrt(x * x + z * z), s = Side(t) * u; if (q > s) return 0; bool inside = q < s - wall && t > 0.3; if (inside && y > e - Max(1, 1.2 * u)) return 0; if (inside && y > e - Max(1, 1.2 * u) - Max(1, u)) return soil;
            double turn = Atan2(z, x); if (kind == "Basket") return (((int)Floor(y / wall) + (int)Floor(turn / (2 * PI) * 14 + 50)) & 1) == 0 ? c : dark; if (kind == "Can" && ((int)Floor(y / wall) % 3 == 0)) return dark; if (kind == "Clay" && t > 0.78 && pat != "Dipped") return light;
            return Ink(pat, turn, t, r) == 1 ? c2 : c;
        });
        int si = Max(1, (int)Round(u));
        if (kind == "Cup") Tube(g, r * u, (y0 + H * 0.5) * u, 0, H * 0.28 * u, u, c);
        if (kind == "Bucket") { double w = r * u; for (double t = 0; t <= PI; t += 0.05) { int x = (int)Floor(Cos(t) * w), y = (int)Floor(e + Sin(t) * -0 + (1 - Sin(t)) * 0); } g.Box(-(int)w - si, (int)e - 3 * si, -si, -(int)w, (int)e - si, si, dark); g.Box((int)w, (int)e - 3 * si, -si, (int)w + si, (int)e - si, si, dark); }
        if (kind == "Face") { var q = h.At(0, y0 + H * 0.3, -r - 0.4); q.Draw(8, 0, "1 2 0 1 2 2 km;3 0 0 2 1 2 r;2 1 0 1 1 2 rm;0 1 1 1 1 2 pm"); }
        if (kind == "Hanging")
        {
            byte rope = g.C(0xe6d7b4); double t2 = b + H * u + 26 * r / 5.2 * u; for (int i = 0; i < 4; i++) { double v = PI / 4 + i * PI / 2, x = Cos(v) * r * 0.98 * u, z = Sin(v) * r * 0.98 * u; Line(g, (int)Floor(x), (int)(b + H * 0.4 * u), (int)Floor(z), (int)Floor(x), (int)e, (int)Floor(z), rope); Line(g, (int)Floor(x), (int)e, (int)Floor(z), 0, (int)t2, 0, rope); Line(g, (int)Floor(x), (int)(b + H * 0.4 * u), (int)Floor(z), 0, (int)b - si, 0, rope); }
            g.Box(0, (int)t2, 0, si, (int)t2 + 3 * si, si, rope); g.Box(-si, (int)b - 5 * si, -si, si, (int)b, si, rope); g.Box(-si, (int)t2 + 3 * si, -si, 2 * si, (int)t2 + 4 * si, 2 * si, dark);
        }
        return y0 + H - 1.2;
    }
    static void Tube(Pen g, double x, double y, double z, double r, double thick, byte c) { for (double t = -PI / 2; t < PI / 2; t += 0.15) Rod(g, x + Cos(t) * r, y + Sin(t) * r, z, x + Cos(t + 0.15) * r, y + Sin(t + 0.15) * r, z, thick * 0.5, thick * 0.5, c); }
    static void Trough(Hand h, Args a, double w, double d, double t)
    {
        int rgb = a["main"] == 0 ? 0x9a6a3f : PaintRgb[a["main"] - 1], other = a["second"] == 0 ? 0xe6d7b4 : PaintRgb[a["second"] - 1]; h.Set3('1', '2', '3', rgb).Set3('4', '9', '8', other); string W = h.g == null ? "" : F(w), D = F(d), T = F(t);
        h.Draw(w, d, $"0 0 0 {W} {T} {D} 1;1 {F(t - 1)} 1 {F(w - 2)} 1 {F(d - 2)} 0;1 {F(t - 2)} 1 {F(w - 2)} 1 {F(d - 2)} N;0 {F(t * 0.5)} -0 {W} 1 1 3k;0 0 -1 2 {T} 1 3mk;{F(w / 2 - 1)} 0 -1 2 {T} 1 3k"); string pat = IdOf(Patterns[a["pattern"]]);
        if (pat == "Band" || pat == "Rings") h.Draw(w, d, $"0 {F(t * 0.4)} 0 {W} {F(t * 0.25)} {D} 4p"); else if (pat == "Dipped") h.Draw(w, d, $"0 0 0 {W} {F(t * 0.45)} {D} 4p"); else if (pat != "Plain") for (double x = 3; x < w - 3; x += 6) h.At(w / 2 - x - 1, 0, 0).Draw(3, d, pat == "Stripes" ? $"0 0 0 3 {T} 1 4k" : pat == "Dots" ? $"1 {F(t * 0.5)} 0 2 2 1 4k" : $"0 {F(t * 0.35)} 0 1 1 1 4k;1 {F(t * 0.35 + 1)} 0 1 1 1 4k;2 {F(t * 0.35 + 2)} 0 1 1 1 4k");
    }
    static string F(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    // ---- what grows ----
    sealed class Plant
    {
        public Pen g; public double u, y0, r, H, lush, low, big; public int seed; public byte[] leaf, flower; public byte second, stem, wood, white, yellow, brown;
        double Dice(int i, int k) => D(seed, i, k);
        void Dot(double x, double y, double z, byte c)
        {
            int X = (int)Floor(x), Y = (int)Floor(y), Z = (int)Floor(z); if (Y < low) return; if (Y < y0 - 0.5 && x * x + z * z < Sq(r + 1.6 * u)) return;
            g.Set(X, Y, Z, c);
        }
        /// <summary>A leaf that starts at the point: turn about the upright line, rise of the start, how it bends down, its form: b blade, o oval, h heart, s sword, n a line.</summary>
        void Leaf(double x, double y, double z, double turn, double rise, double len, double wide, double sag, byte a, byte mid, char form = 'o', double fold = 0.3, Func<double, double, bool> hole = null, byte rim = 0)
        {
            int n = Max(3, (int)Ceiling(len * 2.4)); double cx = Cos(turn), cz = Sin(turn), ce = Cos(rise), se = Sin(rise);
            for (int i = 0; i <= n; i++)
            {
                double t = i / (double)n, q = len * t * ce, yy = y + len * t * se - sag * len * t * t, w;
                switch (form) { case 'b': w = wide * Pow(1 - t, 0.7) * Min(1, 0.45 + t * 3); break; case 's': w = wide * (t < 0.75 ? 0.75 + 0.25 * t / 0.75 : 1 - (t - 0.75) * 3.6); break; case 'h': w = wide * (t < 0.2 ? Sqrt(t / 0.2) : Pow(Max(0, Cos((t - 0.2) / 0.8 * PI / 2)), 0.75)); break; case 'n': w = 0; break; default: w = wide * Pow(Max(0, Sin(PI * Min(1, t * 0.94 + 0.05))), 0.75); break; }
                int m = (int)Ceiling(w * 2.2); for (int j = -m; j <= m; j++) { double s = m == 0 ? 0 : w * j / m; if (hole != null && hole(t, w < 0.01 ? 0 : s / wide)) continue; Dot(x + cx * q - cz * s, yy + Abs(s) * fold, z + cz * q + cx * s, Abs(s) < 0.45 ? mid : rim != 0 && Abs(s) > w - 0.9 ? rim : a); }
            }
        }
        void Stem(double x0, double y00, double z0, double x1, double y1, double z1, double t, byte c) => Rod(g, x0, y00, z0, x1, y1, z1, Max(0.5, t), Max(0.5, t), c);
        void Orb(double x, double y, double z, double q, byte[] c, double flat = 1) { int s = seed; g.Fill(x - q, y - q * flat, z - q, x + q, y + q * flat, z + q, (X, Y, Z) => { double d = Sq((X - x) / q) + Sq((Y - y) / (q * flat)) + Sq((Z - z) / q); if (d > 1) return 0; int v = (int)Floor(X) * 73856093 ^ (int)Floor(Y) * 19349663 ^ (int)Floor(Z) * 83492791 ^ s; v = (v >> 5 & 15); return v < 9 ? c[0] : v < 12 ? c[1] : c[2]; }); }
        /// <summary>A small flower that looks to the turn: petals round a middle.</summary>
        void Bloom(double x, double y, double z, double q, byte petal, byte mid, double turn = -PI / 2, int petals = 5)
        {
            if (q < 1.3) { Dot(x, y, z, petal); Dot(x + 1, y, z, petal); Dot(x - 1, y, z, petal); Dot(x, y + 1, z, petal); Dot(x, y - 1, z, petal); Dot(x + Cos(turn), y, z + Sin(turn), mid); Dot(x, y, z, mid); return; }
            double cx = -Sin(turn), cz = Cos(turn); for (double a = -q; a <= q; a += 0.5) for (double b = -q; b <= q; b += 0.5) { double d = Sqrt(a * a + b * b), v = Atan2(b, a); if (d > q * (0.68 + 0.32 * Cos(v * petals))) continue; Dot(x + cx * a, y + b, z + cz * a, d < q * 0.33 ? mid : petal); }
            for (double a = -q * 0.3; a <= q * 0.3; a += 0.5) for (double b = -q * 0.3; b <= q * 0.3; b += 0.5) Dot(x + cx * a + Cos(turn), y + b, z + cz * a + Sin(turn), mid);
        }
        int Many(double n, int least = 1) => Max(least, (int)Round(n * lush));
        const double Gold = 2.39996;

        public void Grow(string kind)
        {
            double b = y0, v0 = Dice(0, 1) * 6.28;
            switch (kind)
            {
                case "Monstera": for (int i = 0, n = Many(9, 3); i < n; i++) { double f = (i + 0.5) / n, v = v0 + i * Gold, rise = 1.25 - f * 0.75, l = H * (0.72 - f * 0.34), w = 3.1 * big * (1.05 - f * 0.25), x = Cos(v) * Cos(rise) * l, z = Sin(v) * Cos(rise) * l, y = b + Sin(rise) * l; Stem(0, b, 0, x, y, z, 0.3 * u, stem); double len = 7.6 * big * (1.05 - f * 0.25); Leaf(x, y, z, v, 0.35, len, w, 0.45, leaf[i % 3], leaf[1], 'h', 0.15, (t, s) => len > 5 && Abs(s) > 0.42 && t > 0.22 && ((int)(t * len / Max(1, big * 0.9)) % 3 == 0)); } break;
                case "Snake": for (int i = 0, n = Many(9, 3); i < n; i++) { double v = v0 + i * Gold, q = r * 0.62 * Sqrt(i / (double)n), l = H * (1 - 0.45 * Dice(i, 2)), x = Cos(v) * q, z = Sin(v) * q; Leaf(x, b, z, v, 1.5 - 0.12 * Dice(i, 3), l, Max(0.6, 1.25 * big), 0, leaf[i % 3], leaf[1], 's', 0, null, second); for (double y = 2 * u; y < l * 0.9; y += 2.6 * u) Dot(x + Cos(v) * 0.05 * y, b + y, z + Sin(v) * 0.05 * y, g.C(0x2f5230)); } break;
                case "Cactus":
                    {
                        void Column(double x, double z, double y, double l, double q) { g.Fill(x - q, y, z - q, x + q, y + l, z + q, (X, Y, Z) => { double d = Sqrt(Sq(X - x) + Sq(Z - z)), v = Atan2(Z - z, X - x), top = y + l - Y, m = q * (0.86 + 0.14 * Cos(v * 8)); if (top < q) m *= Sqrt(Max(0, 1 - Sq(1 - top / q))); return d > m ? 0 : Cos(v * 8) > 0.35 ? leaf[0] : second; }); }
                        double w = Max(1.5, 2.6 * big); Column(0, 0, b - u, H, w); int arms = Many(2, 0); for (int i = 0; i < arms; i++) { double v = v0 * 0 + (i % 2 == 0 ? 0 : PI) + (i > 1 ? PI / 2 : 0), y = b + H * (0.28 + 0.2 * Dice(i, 2)), q = w * 0.62, d = w + q * 1.7, x = Cos(v) * d, z = Sin(v) * d; Rod(g, Cos(v) * w * 0.5, y, Sin(v) * w * 0.5, x, y, z, q, q, leaf[0]); Column(x, z, y - q * 0.2, H * (0.24 + 0.16 * Dice(i, 3)), q); }
                        Bloom(0, b + H - u * 0.4, -w * 0.3, 1.3 * big, flower[0], yellow); if (lush > 0.8) Bloom(w * 0.55, b + H * 0.86, -w * 0.7, big, flower[1], yellow);
                    }
                    break;
                case "Barrel": { double q = Max(2, H * 0.62); g.Fill(-q, b - u, -q, q, b + q * 1.7, q, (X, Y, Z) => { double yy = (Y - b - q * 0.72) / (q * 0.92), d = Sqrt(X * X + Z * Z) / q, v = Atan2(Z, X); double m = Sqrt(Max(0, 1 - yy * yy)) * (0.88 + 0.12 * Cos(v * 10)); if (d > m) return 0; return Cos(v * 10) > 0.78 && ((int)Floor(Y / Max(1, u)) & 1) == 0 && d > m - 0.35 / q * 2 ? second : Cos(v * 10) > 0 ? leaf[0] : leaf[2]; }); for (int i = 0, n = Many(4); i < n; i++) { double v = v0 + i * 6.28 / n; Bloom(Cos(v) * q * 0.4, b + q * 1.6, Sin(v) * q * 0.4, 0.9 * big, flower[0], flower[1]); } } break;
                case "Pear":
                    {
                        void Pad(double x, double y, double z, double q, double turn, int deep, int id)
                        {
                            double cx = Cos(turn), cz = Sin(turn), th = Max(0.6, 0.8 * u); g.Fill(x - q, y, z - q, x + q, y + q * 2.3, z + q, (X, Y, Z) => { double s = (X - x) * cx + (Z - z) * cz, t = -(X - x) * cz + (Z - z) * cx, yy = (Y - y - q * 1.15) / 1.15; if (s * s + yy * yy > q * q * (0.8 + 0.2 * yy / q) || Abs(t) > th) return 0; int m = (int)Floor(s / Max(1, u) + 50), l = (int)Floor(Y / Max(1, u)); bool edge = s * s + yy * yy > Sq(Max(0, q - Max(1, u))) * (0.8 + 0.2 * yy / q); return edge ? second : l % 3 == 0 && (m + l / 3) % 3 == 0 && Abs(t) > th - 1 ? white : leaf[id % 2]; });
                            if (deep == 0) { for (int i = 0; i < Many(2, 0) && i < 4; i++) { double v = 0.6 + i * 0.9 + Dice(id, 5) * 0.4; double px = x + cx * Cos(v) * q, py = y + q * 1.15 + Sin(v) * q * 1.15, pz = z + cz * Cos(v) * q; int s = Max(1, (int)Round(u)); g.Box((int)px, (int)py, (int)pz, (int)px + s, (int)py + 2 * s, (int)pz + s, flower[0]); } return; }
                            for (int i = 0; i < 2; i++) { double v = i == 0 ? 0.75 + Dice(id, 6) * 0.35 : PI - 0.75 - Dice(id, 7) * 0.35; if (i == 1 && deep == 1 && Dice(id, 8) < 0.35) continue; Pad(x + cx * Cos(v) * q * 0.9, y + q * 1.15 + Sin(v) * q * 0.95, z + cz * Cos(v) * q * 0.9, q * (0.72 + 0.1 * Dice(id, 9)), turn + (Dice(id + i, 10) - 0.5) * 1.4, deep - 1, id * 2 + i + 1); }
                        }
                        Pad(0, b - u, 0, H * 0.22, 0.15, lush < 0.7 ? 1 : 2, 1); Pad(-r * 0.4, b - u, r * 0.3, H * 0.13, 0.9, lush > 1.4 ? 1 : 0, 9);
                    }
                    break;
                case "Fiddle": case "Rubber":
                    {
                        double lean = (Dice(0, 2) - 0.5) * 0.16 * H, t = Max(0.5, 0.55 * u), first = kind == "Fiddle" ? 0.42 : 0.15; Stem(0, b, 0, lean, b + H * 0.86, 0, t, wood); if (kind == "Fiddle") Stem(lean * 0.5, b + H * 0.45, 0, lean * 0.5 - H * 0.13, b + H * 0.74, H * 0.06, t, wood);
                        for (int i = 0, n = Many(kind == "Fiddle" ? 20 : 13, 5); i < n; i++) { double f = first + (1 - first) * i / (n - 1.0), v = v0 + i * Gold, y = b + H * f * 0.86, side = kind == "Fiddle" && i % 3 == 0 ? -H * 0.12 * Min(1, (f - first) * 3) : 0, len = (kind == "Fiddle" ? 7.6 : 7) * big * (1.1 - 0.35 * f); Leaf(lean * f + side, y, 0, v, 0.55 + 0.6 * f, len, len * (kind == "Fiddle" ? 0.36 : 0.27), 0.35, i % 4 == 0 && kind == "Rubber" ? second : leaf[i % 3], leaf[1], 'o', 0.35); }
                    }
                    break;
                case "Palm": for (int i = 0, n = Many(9, 4); i < n; i++) { double v = v0 + i * Gold, f = i / (double)n, rise = 1.5 - f * 0.55, len = H * (1.02 - 0.3 * f); Frond(Cos(v) * r * 0.25, b, Sin(v) * r * 0.25, v, rise, len, 0.28 + 0.3 * f, 3.2 * big, 0.3); } break;
                case "Fern": for (int i = 0, n = Many(15, 6); i < n; i++) { double v = v0 + i * Gold, f = i / (double)n; Frond(0, b, 0, v, 1.35 - f * 0.95, H * (1.15 - 0.25 * f), 0.85, 1.7 * big, 0.05); } break;
                case "Fan":
                    {
                        double trunk = H * 0.4; if (1.4 * big < 0.95) Stem(0, b - u, 0, 0, b + trunk, 0, 0.4, wood); else g.Fill(-1.5 * big, b - u, -1.5 * big, 1.5 * big, b + trunk, 1.5 * big, (x, y, z) => { double q = 1.4 * big * (1 - 0.25 * (y - b) / trunk) + (((int)Floor(y / Max(1, u)) & 1) == 0 ? 0.2 * u : 0); return x * x + z * z <= q * q ? ((int)Floor(y / Max(1, u)) & 1) == 0 ? wood : brown : 0; });
                        for (int i = 0, n = Many(9, 4); i < n; i++) { double f = i / (double)n, v = v0 + i * Gold, rise = 1.3 - f * 1.1, l = H * 0.34, x = Cos(v) * Cos(rise) * l, z = Sin(v) * Cos(rise) * l, y = b + trunk + Sin(rise) * l; Stem(0, b + trunk, 0, x, y, z, 0.3 * u, stem); for (int j = -4; j <= 4; j++) { double w = j * 0.36, len = 6.4 * big * (1 - Abs(j) * 0.07); double dx = Cos(v) * Cos(w) * Cos(rise) - Sin(v) * Sin(w), dz = Sin(v) * Cos(w) * Cos(rise) + Cos(v) * Sin(w), dy = Cos(w) * Sin(rise) + 0.1; for (double t = 0; t <= 1; t += 0.4 / len) Dot(x + dx * len * t, y + dy * len * t - 0.3 * len * t * t, z + dz * len * t, leaf[(i + j + 9) % 3]); } }
                    }
                    break;
                case "Aloe": for (int i = 0, n = Many(13, 5); i < n; i++) { double f = i / (double)n, v = v0 + i * Gold; Leaf(0, b, 0, v, 1.4 - f * 1.0, H * (0.8 + 0.35 * f), Max(0.55, 1.05 * big), 0.12 + 0.12 * f, leaf[i % 3], leaf[1], 'b', 0.5, null, (i & 1) == 0 ? second : (byte)0); } if (lush > 0.9) { Stem(0, b, 0, u, b + H * 1.7, 0, 0.3 * u, stem); for (int i = 0; i < 6; i++) Dot(u + ((i & 1) * 2 - 1) * (i < 5 ? 1 : 0), b + H * (1.35 + i * 0.07), 0, flower[i % 2]); } break;
                case "Spider":
                    for (int i = 0, n = Many(26, 10); i < n; i++) { double f = i / (double)n, v = v0 + i * Gold; Leaf(0, b, 0, v, 1.35 - f * 0.7, H * (1.1 + 0.4 * f), Max(0.3, 0.5 * big), 0.75 + 0.35 * f, leaf[i % 3], i % 3 == 0 ? second : leaf[i % 2], 'b', 0.2); }
                    for (int i = 0, n = Many(3, 1); i < n; i++) { double v = v0 + 1 + i * 2.2, px = 0, py = b, pz = 0; for (int j = 1; j <= 16; j++) { double t = j / 16.0, x = Cos(v) * r * (0.3 + 1.7 * t), z = Sin(v) * r * (0.3 + 1.7 * t), y = b + H * 0.7 * Sin(t * PI) - (low < 0 ? H * 0.6 : y0 * 0.5) * t * t; Stem(px, py, pz, x, y, z, 0.3 * u, second); px = x; py = y; pz = z; } for (int j = 0; j < 6; j++) Leaf(px, py, pz, j * 1.05, 0.8, 3 * big, 0.2, 0.8, leaf[j % 3], leaf[1], 'n'); }
                    break;
                case "Pothos":
                    for (int i = 0, n = Many(9, 4); i < n; i++) { double v = v0 + i * Gold, l = H * (0.5 + 0.4 * Dice(i, 2)); Stem(0, b, 0, Cos(v) * r * 0.6, b + l * 0.5, Sin(v) * r * 0.6, 0.3 * u, stem); Leaf(Cos(v) * r * 0.6, b + l * 0.5, Sin(v) * r * 0.6, v, 0.5, 4 * big, 1.7 * big, 0.6, leaf[i % 3], i % 3 == 0 ? second : leaf[1], 'h', 0.2); }
                    Trail(Many(7, 3), (low < 0 ? 24 : 0) * u + (low < 0 ? 0 : y0) , (x, y, z, v, i) => { double s = i % 2 == 0 ? 0.9 : -0.9; Leaf(x, y, z, v + s, -0.2, 3.1 * big, 1.35 * big, 0.6, leaf[i % 3], i % 4 == 0 ? second : leaf[1], 'h', 0.1); }, 3.2); break;
                case "Pearls": Orb(0, b, 0, r * 0.95, leaf, 0.5); Trail(Many(13, 5), (low < 0 ? 22 : 0) * u + (low < 0 ? 0 : y0), (x, y, z, v, i) => { Dot(x + Cos(v), y, z + Sin(v), leaf[i % 3]); Dot(x + Cos(v + 1.6), y, z + Sin(v + 1.6), leaf[(i + 1) % 3]); }, 1.6); break;
                case "Lily": case "Anthurium":
                    for (int i = 0, n = Many(15, 6); i < n; i++) { double f = i / (double)n, v = v0 + i * Gold, rise = 1.35 - f * 0.7, l = H * (0.5 - 0.16 * f), x = Cos(v) * Cos(rise) * l, z = Sin(v) * Cos(rise) * l, y = b + Sin(rise) * l; Stem(0, b, 0, x, y, z, 0.25 * u, stem); double len = 6 * big; Leaf(x, y, z, v, 0.75 - f * 0.4, len, kind == "Lily" ? len * 0.22 : len * 0.36, 0.6, leaf[i % 3], second, kind == "Lily" ? 'o' : 'h', 0.25); }
                    for (int i = 0, n = Many(4, 1); i < n; i++) { double v = v0 + 0.8 + i * 6.28 / n, l = H * (0.95 - 0.12 * (i % 3)), x = Cos(v) * l * 0.32, z = Sin(v) * l * 0.32, y = b + l * 0.93; Stem(0, b, 0, x, y, z, 0.25 * u, stem); Leaf(x, y, z, v, kind == "Lily" ? 1.1 : 0.3, 4.2 * big, 1.5 * big, 0.1, flower[0], flower[1], 'h', 0.3); int s = Max(1, (int)Round(0.8 * u)); g.Box((int)Floor(x + Cos(v) * u), (int)y + s, (int)Floor(z + Sin(v) * u), (int)Floor(x + Cos(v) * u) + s, (int)(y + 3.2 * big), (int)Floor(z + Sin(v) * u) + s, yellow); }
                    break;
                case "Echeveria": for (int ring = 0; ring < 4; ring++) for (int i = 0, n = ring == 0 ? 11 : 11 - ring * 2; i < n; i++) { double v = v0 + i * 6.28 / n + ring * 0.3, len = (6.2 - ring * 1.35) * big * (0.75 + 0.25 * lush); Leaf(0, b + ring * 0.55 * H * 0.25, 0, v, 0.25 + ring * 0.32, len, Max(0.5, len * 0.2), 0, leaf[(i + ring) % 3], leaf[1], 'o', 0.4, (t, s) => false); Dot(Cos(v) * len * Cos(0.25 + ring * 0.32), b + ring * 0.14 * H + len * Sin(0.25 + ring * 0.32), Sin(v) * len * Cos(0.25 + ring * 0.32), second); } break;
                case "Orchid":
                    for (int i = 0; i < 5; i++) Leaf(0, b, 0, v0 + i * 1.257, 0.75, 6.5 * big, 1.4 * big, 0.65, leaf[i % 3], leaf[1], 'o', 0.35);
                    for (int s = 0, n = Many(1.4); s < n && s < 4; s++) { double side = s % 2 == 0 ? 1 : -1, px = 0, py = b, pz = 0; int m = 14, k = 0; for (int j = 1; j <= m; j++) { double t = j / (double)m, x = side * H * 0.42 * t * t * (1 - 0.15 * s), y = b + H * (1 - 0.13 * s) * Sin(Min(1, t * 1.15) * PI / 2) - H * 0.12 * Max(0, t - 0.8) * 5 * t, z = -s * 1.5 * u * t; Stem(px, py, pz, x, y, z, 0.25 * u, stem); px = x; py = y; pz = z; if (t > 0.42 && j % 2 == 0) Bloom(x, y - (k++ % 2) * 1.4 * u, z - u, 1.9 * big, flower[k % 2], yellow, -PI / 2, 5); } Dot(px + side, py - 1, pz, flower[2]); Dot(px + side, py - 2, pz, leaf[0]); }
                    break;
                case "Lavender": for (int i = 0, n = Many(24, 8); i < n; i++) { double v = v0 + i * Gold, q = Sqrt(i / (double)n), l = H * (1 - 0.3 * Dice(i, 2)), x = Cos(v) * r * 1.35 * q, z = Sin(v) * r * 1.35 * q; Stem(x * 0.4, b, z * 0.4, x, b + l, z, 0.2 * u, i % 3 == 0 ? second : leaf[i % 3]); for (double y = l * 0.62; y <= l + u; y += 1) { Dot(x, b + y, z, flower[(int)y % 3]); if (((int)y & 1) == 0 && u > 0.6) { Dot(x + ((i & 1) * 2 - 1), b + y, z, flower[(int)(y + 1) % 3]); } } } for (int i = 0; i < 10; i++) Leaf(0, b, 0, v0 + i * Gold, 1, H * 0.45, 0.2, 0.2, leaf[i % 3], leaf[1], 'n'); break;
                case "Tulips": case "Daffodil":
                    for (int i = 0, n = Many(7, 3); i < n; i++)
                    {
                        double v = v0 + i * Gold, q = Sqrt((i + 0.3) / n), l = H * (0.84 - 0.22 * Dice(i, 2)), x = Cos(v) * r * 1.05 * q, z = Sin(v) * r * 1.05 * q, y = b + l; Stem(x * 0.5, b, z * 0.5, x, y, z, 0.25 * u, stem); Leaf(x * 0.5, b, z * 0.5, v + 1, 1.25, H * 0.62, 0.7 * big, 0.3, leaf[i % 3], leaf[1], 'b', 0.4); if (i % 2 == 0) Leaf(x * 0.5, b, z * 0.5, v - 1.4, 1.15, H * 0.5, 0.7 * big, 0.3, leaf[(i + 1) % 3], leaf[1], 'b', 0.4);
                        if (kind == "Daffodil") { Bloom(x, y, z, 1.9 * big, i % 3 == 0 ? white : flower[0], g.C(0xdb7a2b), -PI / 2, 6); continue; }
                        double w = 1.45 * big; g.Fill(x - w, y - u * 0.4, z - w, x + w, y + 3.6 * big, z + w, (X, Y, Z) => { double t = (Y - y) / (3.6 * big), d = Sqrt(Sq(X - x) + Sq(Z - z)), a = Atan2(Z - z, X - x), m = w * (t < 0.35 ? 0.6 + t * 1.15 : 1.0 - (t - 0.35) * 0.35); if (d > m || t > 0.72 && Cos(a * 3 + i) < 0) return 0; return d < m - 1 && t > 0.5 ? flower[2] : flower[(int)Floor(a * 1.5 + 9) % 2]; }); if (w < 1.2) { Dot(x, y, z, flower[0]); Dot(x, y + 1, z, flower[0]); Dot(x + 1, y + 1, z, flower[1]); }
                    }
                    break;
                case "Sunflower": for (int i = 0, n = Min(5, Many(1.4)); i < n; i++) { double x = n == 1 ? 0 : (i - (n - 1) / 2.0) * 7 * big, l = H * (0.84 - 0.2 * (i % 2)), z = (i % 2) * 2 * u; Stem(0, b, 0, x, b + l, z, 0.5 * u, stem); for (int j = 0; j < 5; j++) { double t = 0.25 + j * 0.13; Leaf(x * t, b + l * t, z * t, v0 + j * 2.6 + i, 0.4, 5 * big, 1.5 * big, 0.6, leaf[j % 3], leaf[1], 'h', 0.2); } double q = 4.6 * big; Bloom(x, b + l, z - u, q, flower[0], flower[0], -PI / 2, 11); for (double a = -q; a <= q; a += 0.5) for (double c = -q; c <= q; c += 0.5) { double d = Sqrt(a * a + c * c); if (d < q * 0.52) Dot(x + a, b + l + c, z - u - 1, d < q * 0.3 ? brown : wood); } } break;
                case "Rose": case "Hydrangea": case "Geranium":
                    {
                        double q = H * 0.36; for (int i = 0; i < 5; i++) { double v = v0 + i * 1.257; Stem(0, b, 0, Cos(v) * q * 0.6, b + H * 0.45, Sin(v) * q * 0.6, 0.35 * u, wood); } Leaves(0, b + H * 0.52, 0, q, H * 0.3, Many(kind == "Hydrangea" ? 40 : 46, 14), 2.6 * big, 1.05 * big);
                        for (int i = 0, n = Many(kind == "Hydrangea" ? 6 : 8, 2); i < n; i++) { double f = (i + 0.5) / n, v = v0 + i * Gold, e = 1.35 - f * 1.15, x = Cos(v) * Cos(e) * q * 1.12, z = Sin(v) * Cos(e) * q * 1.12, y = b + H * 0.52 + Sin(e) * H * 0.4; if (kind == "Hydrangea") Orb(x, y, z, 2.6 * big, flower, 0.85); else if (kind == "Rose") { Orb(x, y, z, 1.6 * big, new[] { flower[0], flower[0], flower[2] }); Dot(x, y + 1.6 * big, z, flower[2]); } else { Stem(0, b + H * 0.4, 0, x, y, z, 0.2 * u, stem); Orb(x, y + u, z, 1.5 * big, flower, 0.8); } }
                    }
                    break;
                case "Poinsettia": { Stem(0, b, 0, 0, b + H * 0.7, 0, 0.45 * u, wood); for (int i = 0, n = Many(16, 6); i < n; i++) Leaf(0, b + H * (0.25 + 0.4 * i / n), 0, v0 + i * Gold, 0.35, 6.5 * big, 1.5 * big, 0.35, leaf[i % 3], leaf[1], 'o', 0.2); for (int s = 0, m = Min(4, Many(2)); s < m; s++) { double x = s == 0 ? 0 : Cos(s * 2.1 + v0) * 4.5 * big, z = s == 0 ? 0 : Sin(s * 2.1 + v0) * 4.5 * big, y = b + H * (s == 0 ? 0.86 : 0.7); Stem(0, b + H * 0.4, 0, x, y, z, 0.3 * u, wood); for (int i = 0; i < 9; i++) Leaf(x, y, z, i * 0.7, 0.3, 5 * big, 1.25 * big, 0.25, flower[i % 3], flower[1], 'o', 0.2); for (int i = 0; i < 4; i++) Dot(x + (i & 1), y + 1.3 * u, z + (i >> 1), yellow); } } break;
                case "Bamboo": for (int i = 0, n = Many(6, 2); i < n; i++) { double v = v0 + i * Gold, q = r * 0.9 * Sqrt(i / (double)n), x = Cos(v) * q, z = Sin(v) * q, l = H * (0.92 - 0.45 * i / n), t = Max(0.5, 0.6 * u); g.Fill(x - t, b - u, z - t, x + t, b + l, z + t, (X, Y, Z) => Sq(X - x) + Sq(Z - z) <= t * t + 0.3 ? (int)Floor((Y - b) / Max(1, u)) % 4 == 0 ? second : leaf[0] : 0); for (int j = 0; j < 5; j++) Leaf(x, b + l - (j % 2) * u, z, v + j * 1.26, 0.9, 4.6 * big, 0.6 * big, 0.6, leaf[(j + 1) % 3], leaf[1], 'b', 0.3); } g.Fill(-r, b, -r, r, b + u, r, (x, y, z) => x * x + z * z < r * r && g.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) == 0 ? white : 0); break;
                case "Dracaena": for (int s = 0, m = Min(5, Many(3)); s < m; s++) { double v = v0 + s * 2.1, q = s == 0 ? 0 : r * 0.5, x = Cos(v) * q, z = Sin(v) * q, l = H * (0.72 - 0.2 * s), t = Max(0.5, 0.75 * u); Stem(x, b, z, x * 1.6, b + l, z * 1.6, t, wood); for (int i = 0, n = Many(20, 9); i < n; i++) { double f = i / (double)n; Leaf(x * 1.6, b + l, z * 1.6, i * Gold, 1.45 - f * 1.6, 8.2 * big, Max(0.3, 0.62 * big), 0.45, leaf[i % 3], i % 2 == 0 ? second : leaf[1], 'b', 0.2); } } break;
                case "Banana": case "Strelitzia":
                    {
                        bool ban = kind == "Banana"; double t = ban ? H * 0.36 : 0, w = ban ? 1.25 * big : 0; if (ban && w < 1.05) Stem(0, b - u, 0, 0, b + t, 0, 0.4, flower[0]); else if (ban) g.Fill(-w, b - u, -w, w, b + t, w, (x, y, z) => x * x + z * z <= Sq(w * (1 - 0.3 * (y - b) / t)) ? ((int)Floor(y / Max(1, u)) % 5 == 0 ? flower[2] : flower[0]) : 0);
                        for (int i = 0, n = Many(ban ? 8 : 9, 4); i < n; i++) { double f = i / (double)n, v = v0 + i * Gold, rise = 1.4 - f * 0.75, l = H * (ban ? 0.14 : 0.45 - 0.1 * f), x = Cos(v) * Cos(rise) * l, z = Sin(v) * Cos(rise) * l, y = b + t + Sin(rise) * l; Stem(0, b + t, 0, x, y, z, 0.4 * u, stem); double len = H * (ban ? 0.48 : 0.36); Leaf(x, y, z, v, rise * 0.85, len, len * (ban ? 0.17 : 0.2), 0.55 + 0.2 * f, leaf[i % 3], second, 'o', 0.3, (q, s) => ban && Abs(s) > 0.6 && (int)(q * len / Max(1, u)) % 7 == 3); }
                        if (!ban) for (int i = 0, n = Many(2); i < n; i++) { double side = i % 2 == 0 ? 1 : -1, x = side * H * 0.2, y = b + H * (0.72 - 0.1 * i), z = -2 * u; Stem(0, b, 0, x, y, z, 0.35 * u, stem); Leaf(x, y, z, side > 0 ? 0 : PI, 0.25, 5 * big, 0.6 * big, 0, leaf[0], g.C(0xc2446a), 'b', 0.4); for (int j = 0; j < 4; j++) Leaf(x + side * j * 0.7 * u, y + u, z, side > 0 ? 0 : PI, 1.2 + j * 0.12, 3.6 * big, 0.5, 0, j == 2 ? g.C(0x2f62a8) : flower[j % 2], flower[0], 'b', 0); }
                    }
                    break;
                case "Lemon": case "Olive":
                    {
                        double t = Max(0.6, 0.85 * u), q = H * 0.25; Stem(0, b, 0, 0, b + H * 0.55, 0, t, wood); for (int i = 0; i < 4; i++) { double v = v0 + i * 1.57; Stem(0, b + H * 0.45, 0, Cos(v) * q * 0.6, b + H * 0.7, Sin(v) * q * 0.6, t * 0.6, wood); }
                        Leaves(0, b + H * 0.73, 0, q * (0.8 + 0.2 * lush), q * 1.02, Many(kind == "Lemon" ? 95 : 105, 30), (kind == "Lemon" ? 2.7 : 2.4) * big, (kind == "Lemon" ? 1.0 : 0.45) * big);
                        for (int i = 0, n = Many(9, 3); i < n; i++) { double f = (i + 0.5) / n, v = v0 + i * Gold, e = 0.9 - f * 1.7, x = Cos(v) * Cos(e) * q * 1.04, z = Sin(v) * Cos(e) * q * 1.04, y = b + H * 0.73 + Sin(e) * q; if (kind == "Lemon") Orb(x, y, z, Max(1, 1.15 * big), flower, 1.2); else { Dot(x, y, z, flower[0]); Dot(x, y - 1, z, flower[0]); } }
                    }
                    break;
                case "Topiary":
                    {
                        double t = Max(0.6, 0.8 * u); Stem(0, b, 0, 0, b + H * 0.9, 0, t, wood); int form = seed % 4;
                        if (form == 1) { Orb(0, b + H * 0.72, 0, H * 0.2 * (0.8 + 0.2 * lush), leaf); Orb(0, b + H * 0.26, 0, H * 0.13, leaf); }
                        else if (form == 2) { Orb(0, b + H * 0.2, 0, H * 0.2, leaf, 0.8); Orb(0, b + H * 0.52, 0, H * 0.155, leaf, 0.8); Orb(0, b + H * 0.79, 0, H * 0.115, leaf, 0.85); }
                        else if (form == 3) g.Fill(-H * 0.24, b, -H * 0.24, H * 0.24, b + H, H * 0.24, (x, y, z) => { double f = (y - b) / H, q = H * 0.23 * (1 - f) + 0.6, d = Sqrt(x * x + z * z), v = Atan2(z, x) / 6.283 + f * 3.4; v -= Floor(v); return d < q * (v < 0.26 ? 0.45 : 1) && f > 0.06 ? leaf[(int)Floor(x * 3 + y * 5 + z * 7 + 900) % 3] : 0; });
                        else g.Fill(-H * 0.2, b, -H * 0.2, H * 0.2, b + H, H * 0.2, (x, y, z) => { double f = (y - b) / H; return f > 0.08 && Sqrt(x * x + z * z) < H * 0.19 * Pow(Max(0, 1 - f), 0.7) + 0.4 ? leaf[(int)Floor(x * 3 + y * 5 + z * 7 + 900) % 3] : 0; });
                    }
                    break;
                case "Flytrap": for (int i = 0, n = Many(9, 4); i < n; i++) { double f = i / (double)n, v = v0 + i * Gold, rise = 1.3 - f * 0.95, l = H * (0.95 - 0.3 * f), x = Cos(v) * Cos(rise) * l, z = Sin(v) * Cos(rise) * l, y = b + Sin(rise) * l; Leaf(0, b, 0, v, rise, l, 0.5 * big, 0, leaf[i % 3], leaf[1], 'b', 0.3); double q = Max(1, 1.7 * big); for (double s = -q; s <= q; s += 0.5) for (double t = 0; t <= q; t += 0.5) { if (s * s + t * t > q * q) continue; double ox = Cos(v) * t - Sin(v) * s, oz = Sin(v) * t + Cos(v) * s; bool rim = s * s + t * t > Sq(q - 0.8); Dot(x + ox, y - t * 0.35, z + oz, rim ? leaf[1] : flower[0]); Dot(x + ox * 0.9, y + 1 + t * 0.8, z + oz * 0.9, rim ? leaf[0] : flower[0]); } } break;
                case "Ivy":
                    {
                        double w = r * 1.5; int s = Max(1, (int)Round(0.8 * u)); for (int i = -1; i <= 1; i++) { int x = (int)Round(i * w * 0.8); g.Box(x, (int)b - s, 0, x + s, (int)(b + H * (i == 0 ? 1 : 0.88)), s, wood); } for (int i = 1; i <= 5; i++) { int y = (int)(b + H * i * 0.16); g.Box(-(int)w, y, 0, (int)w + s, y + s, s, wood); }
                        for (int i = 0, n = Many(75, 20); i < n; i++) { double f = Dice(i, 2), x = (Dice(i, 3) * 2 - 1) * w * (1.05 - 0.25 * f), y = b + H * f, z = (Dice(i, 4) - 0.6) * 3 * u, q = 1.1 * big; Leaf(x, y, z, Dice(i, 5) < 0.7 ? -PI / 2 + (Dice(i, 6) - 0.5) * 2 : Dice(i, 6) * 6.28, -0.1, 2.2 * big, q, 0.4, i % 5 == 0 ? second : leaf[i % 3], leaf[1], 'h', 0.1); }
                        for (int i = 0; i < 4; i++) { double px = (i - 1.5) * r * 0.5, py = b, x0 = px; for (int j = 1; j <= 18; j++) { double x = x0 + Sin(j * 0.55 + i * 1.7) * w * 0.35, y = b + H * j / 18.0 * (0.98 - 0.12 * (i % 2)); Stem(px, py, -0.5 * u, x, y, -0.5 * u, 0.2 * u, stem); px = x; py = y; } }
                    }
                    break;
                case "Basil": for (int i = 0, n = Many(9, 4); i < n; i++) { double v = v0 + i * Gold, q = r * 0.75 * Sqrt(i / (double)n), x = Cos(v) * q, z = Sin(v) * q, l = H * (1 - 0.35 * Dice(i, 2)); Stem(x * 0.6, b, z * 0.6, x, b + l, z, 0.2 * u, stem); for (int j = 0; j < 6; j++) Leaf(x, b + l * (0.55 + 0.45 * (j / 2) / 2.0), z, v + j * 1.7, 0.5, 2.3 * big, 0.95 * big, 0.5, leaf[(i + j) % 3], leaf[1], 'o', 0.2); } break;
                case "Pampas":
                    for (int i = 0, n = Many(11, 4); i < n; i++)
                    {
                        double v = v0 + i * Gold, f = Sqrt((i + 0.4) / n), l = H * (1 - 0.35 * Dice(i, 2)), x = Cos(v) * f * H * 0.24, z = Sin(v) * f * H * 0.24; Stem(0, b, 0, x, b + l, z, 0.2 * u, wood); double q = (i % 3 == 0 ? 0.9 : 1.5) * big;
                        if (i % 3 == 0) Orb(x, b + l, z, Max(0.9, 1.3 * big), new[] { flower[0], flower[1], flower[2] }); else g.Fill(x - q * 1.4, b + l * 0.6, z - q * 1.4, x + q * 1.4, b + l + 2 * u, z + q * 1.4, (X, Y, Z) => { double t = (Y - b - l * 0.6) / (l * 0.4 + 2 * u), k = 0.6 + 0.4 * t; double cx = x * (0.62 + 0.4 * t), cz = z * (0.62 + 0.4 * t); return Sqrt(Sq(X - cx) + Sq(Z - cz)) < q * Sin(PI * Min(1, t * 0.85 + 0.15)) + 0.35 ? ((int)Floor(X * 5 + Y * 3 + Z * 7 + 900) % 3 == 0 ? second : leaf[(int)Floor(Y) % 2 == 0 ? 0 : 1]) : 0; });
                    }
                    break;
            }
        }
        /// <summary>A feather leaf: a bent stalk with small leaves on both sides.</summary>
        void Frond(double x, double y, double z, double turn, double rise, double len, double sag, double side, double bare)
        {
            double cx = Cos(turn), cz = Sin(turn), ce = Cos(rise), se = Sin(rise); int n = Max(4, (int)(len * 1.6)); double px = x, py = y, pz = z; double every = Max(1, 1.25 * u), next = len * bare; int k = 0;
            for (int i = 1; i <= n; i++)
            {
                double t = i / (double)n, q = len * t * (ce * 0.9 + 0.24 * t), yy = y + len * (t * se - sag * t * t * 0.9), X = x + cx * q, Z = z + cz * q; Rod(g, px, py, pz, X, yy, Z, Max(0.5, 0.3 * u), Max(0.5, 0.3 * u), stem); px = X; py = yy; pz = Z; if (len * t < next) continue; next += every; k++;
                double w = side * Sin(PI * Min(1, (t - bare * 0.8) / (1 - bare * 0.8) * 0.88 + 0.1)); foreach (int s in new[] { 1, -1 }) for (double d = 0.5; d <= w; d += 0.45) Dot(X - cz * s * d + cx * d * 0.45, yy - d * d / Max(1, side) * 0.35, Z + cx * s * d + cz * d * 0.45, leaf[(k + (s > 0 ? 0 : 1)) % 3]);
            }
        }
        /// <summary>Vines that hang over the rim of the pot, n of them, down to drop below it.</summary>
        void Trail(int n, double drop, Action<double, double, double, double, int> bead, double every)
        {
            for (int i = 0; i < n; i++)
            {
                double v = i * 6.283 / n + Dice(i, 11) * 0.4, l = drop * (0.55 + 0.5 * Dice(i, 12)) + u, R = r + 1.7 * u, px = Cos(v) * r * 0.5, py = y0, pz = Sin(v) * r * 0.5; Stem(px, py, pz, Cos(v) * R, y0 + 1.6 * u, Sin(v) * R, 0.2 * u, stem); px = Cos(v) * R; py = y0 + 1.6 * u; pz = Sin(v) * R; double next = every * u; int k = i;
                for (double d = 1; d <= l; d += 1) { double w = R + Min(1.6 * u, d * 0.12) + 0.4 * Sin(d * 0.4 / u + i), x = Cos(v) * w, y = y0 + 1.6 * u - d, z = Sin(v) * w; if (y < low) break; Rod(g, px, py, pz, x, y, z, 0.5, 0.5, stem); px = x; py = y; pz = z; if (d >= next) { next += every * u; bead(x, y, z, v, k++); } }
            }
        }
        /// <summary>A crown of small leaves on a round frame.</summary>
        void Leaves(double x, double y, double z, double q, double t, int n, double len, double wide)
        {
            Orb(x, y, z, q * 0.72, new[] { leaf[2], leaf[2], second }, t / q);
            for (int i = 0; i < n; i++) { double f = (i + 0.5) / n, e = Asin(1 - 1.75 * f), v = i * Gold + Dice(i, 13); Leaf(x + Cos(v) * Cos(e) * q * 0.7, y + Sin(e) * t * 0.7, z + Sin(v) * Cos(e) * q * 0.7, v, e * 0.7 + 0.15, len, wide, 0.35, leaf[i % 3], leaf[1], 'o', 0.25); }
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
    static int Blend(int a, int b, double t)
    {
        int Ch(int s) => Clamp((int)Round(((a >> s) & 255) * (1 - t) + ((b >> s) & 255) * t), 0, 255) << s;
        return Ch(16) | Ch(8) | Ch(0);
    }
    static double Sq(double v) => v * v;
    // ---- round and slanted shapes ----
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
    // ---- a list of things to choose from ----
    // A thing is one line: "Id|English|Русский|width depth main second metal|parts", the colours are six hex digits. In the parts 1 2 3 stand for the main
    // colour with its light and dark shade, 4 9 8 for the second one, 5 7 6 for the metal; the rest is told at Hand.
    static readonly string[] Paints = { "Auto|As it is|Как есть", "White|White|Белый", "Cream|Cream|Кремовый", "Silver|Light grey|Светло-серый", "Grey|Grey|Серый", "Graphite|Graphite|Графит", "Black|Black|Чёрный", "Red|Red|Красный", "Wine|Wine red|Бордовый", "Orange|Orange|Оранжевый", "Clay|Terracotta|Терракота", "Yellow|Yellow|Жёлтый", "Gold|Gold|Золотой", "Lime|Lime|Салатовый", "Green|Green|Зелёный", "Forest|Dark green|Тёмно-зелёный", "Teal|Teal|Бирюзовый", "Sky|Sky blue|Голубой", "Blue|Blue|Синий", "Navy|Navy|Тёмно-синий", "Violet|Violet|Фиолетовый", "Pink|Pink|Розовый", "Beige|Beige|Бежевый", "Pine|Pine|Сосна", "Oak|Oak|Дуб", "Walnut|Walnut|Орех", "Mahogany|Mahogany|Красное дерево", "Ebony|Ebony|Чёрное дерево", "Steel|Steel|Сталь", "Copper|Copper|Медь" };
    static readonly int[] PaintRgb = { 0xf2efe8, 0xe6d7b4, 0xc3c6ca, 0x8d9096, 0x484a50, 0x26262a, 0xb5342e, 0x6e2530, 0xdb7a2b, 0xb0603f, 0xe9c03f, 0xcf9f35, 0x94b85a, 0x5c9440, 0x35602f, 0x2f8f8c, 0x7fb2d0, 0x2f62a8, 0x24365f, 0x7a4b9a, 0xe59aa8, 0xc9b18a, 0xc99a62, 0x9a6a3f, 0x6a452b, 0x7d3f2a, 0x3a2c28, 0xaab1b9, 0xb06a43 };
    static int Hex(string s) => int.Parse(s, System.Globalization.NumberStyles.HexNumber);
    static double Num(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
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
