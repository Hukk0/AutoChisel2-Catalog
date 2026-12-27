using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class PaintingsGenerator : IShapeGenerator
{
    public string Name => "Paintings";
    public string DisplayName => Lang.L("Paintings in frames", "Картины в рамах");
    public string Description => Lang.L(
        "Thirty subjects painted for the size you choose: mountains, the sea, forest, a winter village, still lifes, portraits, a wolf under the moon, a city, a map, space, abstract ones. Every variant is another picture. Frames from a thin one to a golden one, triptychs, a whole wall of pictures, an easel.",
        "Тридцать сюжетов, нарисованных под выбранный размер: горы, море, лес, зимняя деревня, натюрморты, портреты, волк под луной, город, карта, космос, абстракции. Каждый вариант – другая картина. Рамы от тонкой до золотой, триптихи, целая стена картин, мольберт.");

    static readonly string[] Kinds = { "Mountains|Mountains and a lake|Горы и озеро", "Sea|Sunset at sea|Закат на море", "Birches|Birch wood|Берёзовый лес", "Desert|Desert|Пустыня", "Village|Winter village|Зимняя деревня", "Stars|Starry night|Звёздная ночь", "Flowers|Flowers in a vase|Цветы в вазе", "Fruit|Fruit|Фрукты", "Lady|Portrait of a lady|Портрет дамы", "Gent|Portrait of a gentleman|Портрет господина",
        "Cat|Noble cat|Знатный кот", "Dog|Noble dog|Знатный пёс", "Wolf|Wolf and the moon|Волк и луна", "Bird|Hummingbird|Колибри", "Whale|Whale|Кит", "Deer|Deer in the mist|Олень в тумане", "City|City at night|Ночной город", "Lighthouse|Lighthouse|Маяк", "Castle|Castle|Замок", "Blocks|Coloured blocks|Цветные блоки", "Circles|Circles|Круги", "Wave|Great wave|Большая волна", "Retro|Retro sun|Ретро-солнце",
        "Space|Planets|Планеты", "Map|Treasure map|Карта сокровищ", "Mushrooms|Mushrooms|Мухоморы", "Sakura|Cherry branch|Ветка сакуры", "Koi|Koi|Карпы кои", "Ship|Sailing ship|Парусник", "Balloons|Hot-air balloons|Воздушные шары", "Waterfall|Waterfall|Водопад", "Moths|Butterflies|Бабочки", "Heart|Heart|Сердце" };
    static readonly string[] Frames = { "None|No frame|Без рамы", "Thin|Thin|Тонкая", "Wood|Wooden|Деревянная", "Mat|With a mat|С паспарту", "Gold|Golden|Золотая", "Baroque|Baroque|Барокко", "Rustic|Rough boards|Грубые доски", "Oval|Oval|Овальная" };
    static readonly string[] Sets = { "One|One picture|Одна картина", "Triptych|Split in three|Триптих", "Five|Split in five|Из пяти частей", "Row|A row of different ones|Ряд разных", "Wall|A wall of different sizes|Стена разных размеров" };
    static readonly string[] Extras = { "None|Nothing|Ничего", "Label|Label below|Табличка снизу", "Lamp|Lamp above|Лампа сверху", "Easel|On an easel|На мольберте", "Wall|On a piece of wall|На куске стены" };

    public ShapeParameter[] Parameters => new[]
    {
        Menu("kind", "Picture", "Сюжет", Kinds), Slider("width", "Width of the picture, voxels", "Ширина картины, вокс.", 32, 8, 240), Slider("height", "Height of the picture, voxels", "Высота картины, вокс.", 24, 8, 240), Slider("brush", "Size of a stroke, voxels", "Размер мазка, вокс.", 1, 1, 8), Check("relief", "Raised, with depth", "Выпуклая, с глубиной", true),
        Menu("frame", "Frame", "Рама", Frames, 2), Slider("wide", "Width of the frame, voxels", "Ширина рамы, вокс.", 2, 1, 16), Menu("main", "Colour of the frame", "Цвет рамы", Paints), Menu("set", "How many", "Сколько", Sets), Slider("count", "Pictures in the row", "Картин в ряду", 3, 2, 8), Menu("extra", "With it", "К ней", Extras), Slider("seed", "Variant", "Вариант", 1, 1, 99)
    };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var g = new Pen(); int W = a["width"], H = a["height"], seed = a["seed"], t = a["frame"] == 0 ? 0 : a["wide"]; string kind = Id(Kinds, a["kind"]), frame = Id(Frames, a["frame"]), set = Id(Sets, a["set"]), extra = Id(Extras, a["extra"]);
        int up = extra == "Easel" ? Max(6, H / 2) : extra == "Label" ? t + Max(3, H / 8) : extra == "Wall" ? 8 + H / 6 : 0; int gap = Max(2, W / 12), total = W;
        if (set == "Triptych" || set == "Five")
        {
            int n = set == "Five" ? 5 : 3; var all = new Canvas(W, H, a["brush"], seed); all.Paint(kind); int part = Max(2, W / n), x = (W + (n - 1) * (gap + 2 * t)) / 2;
            for (int i = 0; i < n; i++) { int from = part * i, w = i == n - 1 ? W - from : part, h = set == "Five" ? H - Abs(i - 2) * H / 8 : H, low = (H - h) / 2; Hang(g, all, from, low, w, h, x - w, up + low, frame, t, a); x -= w + gap + 2 * t; }
            total = W + (n - 1) * (gap + 2 * t);
        }
        else if (set == "Row" || set == "Wall")
        {
            int n = a["count"], step = W + gap + 2 * t; total = n * step - gap - 2 * t; uint r = (uint)(seed * 7919 + 13); int Next(int m) { r = r * 1103515245 + 12345; return (int)((r >> 16) % (uint)m); }
            int first = a["kind"]; for (int i = 0; i < n; i++)
            {
                int right = total / 2 - i * step; if (set == "Row") { var c = new Canvas(W, H, a["brush"], seed + i); c.Paint(Id(Kinds, i == 0 ? first : (first + 1 + Next(Kinds.Length - 1)) % Kinds.Length)); Hang(g, c, 0, 0, W, H, right - W, up, frame, t, a); continue; }
                // columns of one tall, two or one wide picture
                int left = right - W, y = up, form = Next(3), rest = H * 2; while (rest >= Max(8, H / 3)) { int h = Min(rest, form == 0 ? H : form == 1 ? H * 3 / 4 : H / 2 + Next(H / 4 + 1)), w = form == 1 || Next(3) > 0 ? W : Max(8, W * 2 / 3); if (rest - h - gap - 2 * t < Max(8, H / 3)) h = rest; var c = new Canvas(w, h, a["brush"], seed + i * 7 + y); c.Paint(Id(Kinds, i == 0 && y == up ? first : (first + 1 + Next(Kinds.Length - 1)) % Kinds.Length)); Hang(g, c, 0, 0, w, h, left + (W - w) / 2, y, a["frame"] > 0 ? Id(Frames, 1 + Next(Frames.Length - 2)) : frame, t, a); y += h + gap + 2 * t; rest -= h + gap + 2 * t; form = (form + 1) % 3; }
            }
        }
        else { var c = new Canvas(W, H, a["brush"], seed); c.Paint(kind); Hang(g, c, 0, 0, W, H, -(W / 2), up, frame, t, a); }
        int hgt = set == "Wall" ? H * 2 : H, x0 = -(total / 2) - t, x1 = x0 + total + 2 * t, top = up + hgt + t, s = Max(1, H / 24);
        switch (extra)
        {
            case "Label": { byte gold = g.C(0xcf9f35), ink = g.C(0x4a3020); int w = Max(6, W / 4); g.Box(-(w / 2), 0, -1, w - w / 2, up - t, 1, gold); g.Box(-(w / 2) + 1, (up - t) / 2, -1, w - w / 2 - 1, (up - t) / 2 + Max(1, s / 2), 0, ink); break; }
            case "Lamp": { byte gold = g.C(0xcf9f35), glow = g.C(0xffe9a0); int w = Max(6, W * 2 / 5); g.Box(0, top, 0 - s, s, top + 3 * s, 0, gold); g.Box(0, top + 2 * s, -5 * s, s, top + 3 * s, 0, gold); g.Box(-(w / 2), top + s, -6 * s, w - w / 2, top + 3 * s, -4 * s, gold); g.Box(-(w / 2) + s, top, -6 * s, w - w / 2 - s, top + s, -4 * s, glow); break; }
            case "Easel":
                {
                    var wood = g.Wood(0x9a6a3f); int b = Max(2, H / 14), l = Max(1, H / 9); for (int y = 0; y < top + H / 4; y++) { double f = y / (double)(top + H / 4); int z = (int)Round((1 - f) * -H * 0.1) + 1, x = (int)Round((total * 0.42 + t) * (1 - f * 0.86)); g.Box(-x - b, y, z, -x, y + 1, z + b, wood[0]); g.Box(x, y, z, x + b, y + 1, z + b, wood[0]); g.Box(-(b / 2), y, (int)Round((1 - f) * H * 0.62) + 2, b - b / 2, y + 1, (int)Round((1 - f) * H * 0.62) + 2 + b, wood[2]); }
                    g.Box(x0 + 1, up - t - b, -Max(3, b * 2), x1 - 1, up - t, 1 + b, wood[1]); g.Box(-(b / 2), top, 0, b - b / 2, top + H / 4, b, wood[0]); g.Box(-l, top, -b, l, top + b, 1, wood[1]); g.Box(-(int)(total * 0.3), up / 3, -(int)(H * 0.05), (int)(total * 0.3), up / 3 + b, -(int)(H * 0.05) + b, wood[1]);
                    byte[] dabs = { g.C(0xb5342e), g.C(0xe9c03f), g.C(0x2f62a8), g.C(0x5c9440), g.C(0xf2efe8) }; for (int i = 0; i < 5; i++) g.Box(x0 + 2 + i * 2 * s, up - t, -Max(3, b * 2), x0 + 2 + i * 2 * s + s, up - t + s, -Max(3, b * 2) + s, dabs[i]); break;
                }
            case "Wall": { byte w1 = g.C(0x6f8a80), w2 = g.C(0x7b968c), white = g.C(0xf2efe8), wood = g.C(0x6a452b); int m = Max(4, W / 6), y1 = top + m; for (int x = x0 - m; x < x1 + m; x++) g.Box(x, 0, 1, x + 1, y1, 3, ((x - x0 + 1000) / Max(2, s * 2)) % 2 == 0 ? w1 : w2); g.Box(x0 - m, 0, 0, x1 + m, 3 * s, 1, wood); g.Box(x0 - m, y1 - 2 * s, -1, x1 + m, y1, 1, white); break; }
        }
        GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
    }
    static string Id(string[] list, int i) => list[i].Substring(0, list[i].IndexOf('|'));

    // ---- the frame ----
    static void Hang(Pen g, Canvas c, int from, int low, int w, int h, int x, int y, string frame, int t, Args a)
    {
        bool oval = frame == "Oval"; double cx = w / 2.0, cy = h / 2.0; bool In(double i, double j, double d) => !oval || Sq((i - cx) / (cx + d)) + Sq((j - cy) / (cy + d)) <= 1; int mat = frame == "Mat" ? Max(1, Min(w, h) / 8) : 0; bool raised = a.On("relief"); byte paper = g.C(0xf2efe8), paperEdge = g.C(0xd8d4ca);
        for (int i = 0; i < w; i++) for (int j = 0; j < h; j++)
            {
                if (!In(i + 0.5, j + 0.5, 0)) continue; int m = Min(Min(i, w - 1 - i), Min(j, h - 1 - j)); int X = x + w - 1 - i; // the first column is on the left of the viewer
                if (m < mat) { g.Box(X, y + j, -1, X + 1, y + j + 1, 1, m == mat - 1 ? paperEdge : paper); continue; }
                int ci = from + (mat == 0 ? i : (int)((i - mat) * (double)w / (w - 2 * mat))), cj = low + (mat == 0 ? j : (int)((j - mat) * (double)h / (h - 2 * mat))); int up = raised ? c.Up(ci, cj) : 0; g.Box(X, y + j, -up, X + 1, y + j + 1, 1, g.C(c[ci, cj]));
            }
        if (t == 0) return; int rgb = a["main"] > 0 ? PaintRgb[a["main"] - 1] : frame == "Thin" ? 0x26262a : frame == "Mat" ? 0x26262a : frame == "Gold" || frame == "Baroque" || frame == "Oval" ? 0xcf9f35 : frame == "Rustic" ? 0x7a5232 : 0x6a452b;
        byte main = g.C(rgb), light = g.C(Tint(rgb, 1.2)), dark = g.C(Tint(rgb, 0.74)); int deep = frame == "Thin" ? 2 : frame == "Baroque" ? 4 : 3;
        for (int i = -t; i < w + t; i++) for (int j = -t; j < h + t; j++)
            {
                double q; if (oval) { double e = Sqrt(Sq((i + 0.5 - cx) / cx) + Sq((j + 0.5 - cy) / cy)); if (e <= 1) continue; q = 0; while (q < t && !In(i + 0.5, j + 0.5, q + 1)) q++; if (q >= t) continue; }
                else { if (i >= 0 && j >= 0 && i < w && j < h) continue; q = Max(Max(-i, i - w + 1), Max(-j, j - h + 1)) - 1; }
                int X = x + w - 1 - i, z = -1; byte k = main; double f = t == 1 ? 0.5 : q / (t - 1.0); // from the picture outwards
                switch (frame)
                {
                    case "Thin": k = main; break;
                    case "Rustic": { bool side = i < 0 || i >= w; int n = side ? j : i; k = (n * 7 + (side ? 3 : 0)) % 11 == 0 ? dark : ((n / 3) + (int)q) % 4 == 0 ? light : main; z = q == 0 ? -1 : -2; if (!side && (i == -1 || i == w)) z = -1; break; }
                    case "Gold": case "Oval": { z = f < 0.25 ? -1 : f < 0.8 ? -2 : -1; int n = oval ? (int)Round((Atan2(j + 0.5 - cy, i + 0.5 - cx) + PI) * (cx + cy) / 2) : Abs(i - w / 2) + Abs(j - h / 2); k = f < 0.25 ? dark : f < 0.8 ? (n % 4 < 2 ? light : main) : main; break; }
                    case "Baroque": { double sx = Abs(i + 0.5 - cx) / (w / 2.0 + t), sy = Abs(j + 0.5 - cy) / (h / 2.0 + t); bool corner = (i < t || i >= w - t) && (j < t || j >= h - t); int n = i < 0 || i >= w ? j : i; z = f < 0.2 ? -1 : corner ? -3 : (n / Max(1, t)) % 2 == 0 ? -3 : -2; k = f < 0.2 ? dark : (n + (int)q) % 3 == 0 ? light : main; break; }
                    case "Mat": z = -2; k = main; break;
                    default: z = f < 0.34 && t > 1 ? -1 : -2; k = f < 0.34 && t > 1 ? dark : (i < 0 || i >= w) ? main : light; break;
                }
                g.Box(X, y + j, z, X + 1, y + j + 1, 1, k);
            }
        if (frame == "Baroque") { int r = Max(1, t * 3 / 4); foreach (int i in new[] { x - t, x + w + t }) foreach (int j in new[] { y - t, y + h + t }) Ball(g, i, j, -1, r + 1, r + 1, 2.4, light); foreach (int j in new[] { y - t, y + h + t }) { Ball(g, x + w / 2.0, j, -1, r * 2 + 1, r + 1, 2.6, main); Ball(g, x + w / 2.0, j, -2.4, r, Max(1, r * 0.7), 1.6, g.C(0xb5342e)); } }
    }

    // ---- the paint ----
    sealed class Canvas
    {
        public readonly int W, H; readonly int[,] px; readonly byte[,] up; readonly int seed, b; uint dice; int w, h; // w and h are counted in strokes
        public Canvas(int W, int H, int brush, int seed) { seed &= 0x7fffffff; this.W = W; this.H = H; b = Max(1, Min(brush, Min(W, H) / 8)); this.seed = seed; dice = (uint)(seed * 48271 + 11); w = Max(1, (W + b - 1) / b); h = Max(1, (H + b - 1) / b); px = new int[w, h]; up = new byte[w, h]; }
        public int this[int x, int y] => px[Clamp(x / b, 0, w - 1), Clamp(y / b, 0, h - 1)];
        public int Up(int x, int y) => up[Clamp(x / b, 0, w - 1), Clamp(y / b, 0, h - 1)];
        double Next() { dice = dice * 1103515245 + 12345; return ((dice >> 8) & 0xffff) / 65536.0; }
        double Next(double a, double c) => a + (c - a) * Next();
        double S => Min(w, h); // the unit of what must stay round
        void Dot(int x, int y, int c, int u) { if (x < 0 || y < 0 || x >= w || y >= h) return; px[x, y] = c; up[x, y] = (byte)u; }
        // every place by its u, v (0..1, v goes up); -1 leaves it
        void Each(Func<double, double, int> f, int u = 0) { for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) { int c = f((x + 0.5) / w, (y + 0.5) / h); if (c >= 0) Dot(x, y, c, u); } }
        static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
        // a colour of the row at t (0..1), neighbours are mixed by dots like strokes
        int Mix(double u, double v, double t, params int[] ramp) { int x = (int)(u * w), y = (int)(v * h); double q = Clamp(t, 0, 0.9999) * (ramp.Length - 1); int i = (int)q; return ramp[q - i > (Bayer[(x & 3) + (y & 3) * 4] + 0.5) / 16 ? i + 1 : i]; }
        void Disc(double cx, double cy, double r, int c, int u = 1, double flat = 1) { double X = cx * w, Y = cy * h, R = Max(0.6, r * S); for (int x = (int)(X - R) - 1; x <= X + R; x++) for (int y = (int)(Y - R * flat) - 1; y <= Y + R * flat; y++) if (Sq(x + 0.5 - X) + Sq((y + 0.5 - Y) / flat) <= R * R) Dot(x, y, c, u); }
        void Ring(double cx, double cy, double r, double t, int c, int u = 1) { double X = cx * w, Y = cy * h, R = r * S, T = Max(0.55, t * S); for (int x = (int)(X - R) - 2; x <= X + R + 1; x++) for (int y = (int)(Y - R) - 2; y <= Y + R + 1; y++) if (Abs(Sqrt(Sq(x + 0.5 - X) + Sq(y + 0.5 - Y)) - R) <= T) Dot(x, y, c, u); }
        void Rect(double x0, double y0, double x1, double y1, int c, int u = 1) { int a = (int)Round(x0 * w), d = Max(a + 1, (int)Round(x1 * w)), e = (int)Round(y0 * h), f = Max(e + 1, (int)Round(y1 * h)); for (int x = a; x < d; x++) for (int y = e; y < f; y++) Dot(x, y, c, u); }
        void Stroke(double x0, double y0, double x1, double y1, double t, int c, int u = 1) { double X = (x1 - x0) * w, Y = (y1 - y0) * h; int n = (int)(Sqrt(X * X + Y * Y) * 2) + 1; double r = Max(0.5, t * S / 2); for (int i = 0; i <= n; i++) { double x = x0 * w + X * i / n, y = y0 * h + Y * i / n; if (r < 0.75) { Dot((int)Floor(x), (int)Floor(y), c, u); continue; } for (int a = (int)Floor(x - r + 0.5); a < x + r; a++) for (int d = (int)Floor(y - r + 0.5); d < y + r; d++) Dot(a, d, c, u); } }
        // a cone with its top at x, y
        void Fir(double x, double y, double t, int c, int c2, int u) { int X = (int)(x * w), T = Max(3, (int)(t * h)), Y = (int)(y * h); int tier = Max(2, (int)Round(T / 3.0)); for (int i = 0; i < T; i++) { int r = (int)Round(i * 0.2 + (i % tier) * Max(0.45, 1.3 / tier) * Max(1, T / 16.0)); for (int a = -r; a <= r; a++) Dot(X + a, Y - i, a < 0 ? c : c2, u); } Dot(X, Y - T, 0x4a3020, u); }
        double Hill(double u, double f, int k) => 0.5 + 0.28 * Sin(u * f * 2.1 + seed * 1.7 + k * 2.3) + 0.16 * Sin(u * f * 4.7 + seed * 0.9 + k) + 0.06 * Sin(u * f * 11 + k * 5 + seed);
        double Peak(double u, double f, int k) { double x = u * f + (seed % 17) * 0.37 + k * 0.61, a = Abs(x - Floor(x) - 0.5) * 2, x2 = u * f * 2.3 + (seed % 11) * 0.53 + k, c = Abs(x2 - Floor(x2) - 0.5) * 2; int cell = (int)Floor(x); double tall = 0.62 + 0.38 * Abs(Sin(cell * 12.9 + k * 3 + seed)); return a * tall * 0.78 + c * 0.22; }
        // a picture of letters, the middle of its lower edge at x, y, its width as a part of the canvas
        void Stamp(string rows, double x, double y, double wide, string keys, int[] cols, int u = 1, bool flip = false) { var r = rows.Split('/'); int H0 = r.Length, W0 = 0; foreach (var s in r) W0 = Max(W0, s.Length); int W1 = Max(3, (int)Round(wide * w)), H1 = Max(3, (int)Round(W1 * (double)H0 / W0)), X = (int)Round(x * w - W1 / 2.0), Y = (int)Round(y * h); for (int i = 0; i < W1; i++) for (int j = 0; j < H1; j++) { int a = (int)((i + 0.5) * W0 / W1), d = H0 - 1 - (int)((j + 0.5) * H0 / H1); if (flip) a = W0 - 1 - a; char ch = a < r[d].Length ? r[d][a] : '.'; int k = keys.IndexOf(ch); if (k >= 0) Dot(X + i, Y + j, cols[k], u); } }
        void Moon(double x, double y, double r, int c, int shade) { Disc(x, y, r, c, 0); for (int i = 0; i < 4; i++) { double v = Next() * 6.28, q = Next() * r * 0.6; Disc(x + Cos(v) * q * S / w, y + Sin(v) * q * S / h, r * (0.1 + 0.12 * Next()), shade, 0); } }
        void Scatter(int n, double y0, int c, int c2) { for (int i = 0; i < n; i++) Dot((int)(Next() * w), (int)((y0 + (1 - y0) * Next()) * h), i % 4 == 0 ? c2 : c, 0); }
        void Flower(double x, double y, double r, int c, int mid, int u) { double R = r * S; if (R < 1.6) { Disc(x, y, r, c, u); Dot((int)(x * w), (int)(y * h), mid, u); return; } double X = x * w, Y = y * h; int k = 5 + (int)(Next() * 3); for (int i = (int)(X - R) - 1; i <= X + R; i++) for (int j = (int)(Y - R) - 1; j <= Y + R; j++) { double a = i + 0.5 - X, d = j + 0.5 - Y, q = Sqrt(a * a + d * d); if (q <= R * (0.76 + 0.24 * Cos(Atan2(d, a) * k))) Dot(i, j, q < R * 0.32 ? mid : q > R * 0.72 ? Tint(c, 1.14) : c, u + (q < R * 0.32 ? 1 : 0)); } }

        public void Paint(string kind)
        {
            bool dawn = seed % 2 == 0; int L = seed % 3;
            switch (kind)
            {
                case "Mountains":
                    {
                        double lake = 0.3; Each((u, v) => Mix(u, v, (v - lake) / (1 - lake), dawn ? new[] { 0xf6dcae, 0xf0b98c, 0xcf9fae, 0x7f9fc8 } : new[] { 0xe6eef0, 0xb9d6e6, 0x8fbcdc, 0x5f96c8 })); double sx = Next(0.2, 0.8); Disc(sx, 0.74, 0.085, 0xffeeb0, 0);
                        Each((u, v) => { double t = lake + 0.52 * Peak(u, 1.6, 1); return v < t && v > lake ? v > t - 0.13 - 0.05 * Sin(u * 40) ? 0xf2efe8 : Mix(u, v, Peak(u * 2.1 + v, 2, 3), 0x7f8fa8, 0x6a7a96) : -1; }, 1);
                        Each((u, v) => { double t = lake + 0.26 * Peak(u, 2.7, 2); return v < t && v > lake ? Mix(u, v, (v - lake) / 0.24, 0x3f5a50, 0x5a7a6a) : -1; }, 1);
                        Each((u, v) => { if (v > lake) return -1; double m = lake + (lake - v) * 1.4, t = lake + 0.52 * Peak(u, 1.6, 1), t2 = lake + 0.26 * Peak(u, 2.7, 2); return (int)(v * h) % 3 == 0 && Abs(u - sx) < 0.12 ? 0xffeeb0 : m < t2 ? 0x35504c : m < t ? 0x6f86a0 : dawn ? 0xd9a58e : 0x8fb8d2; });
                        { int n = Max(2, (int)Round(w / S * 2.6)); for (int i = 0; i < 2 * n; i++) { double x = i < n ? (i + Next(0.2, 0.8)) / n * 0.34 : 0.7 + (i - n + Next(0.2, 0.8)) / n * 0.3, t = i % 2 == 0 ? Next(0.34, 0.44) : Next(0.2, 0.3); Fir(x, 0.06 + t, t, i % 2 == 0 ? 0x24402c : 0x2f5a34, i % 2 == 0 ? 0x35602f : 0x4a7a3e, 2); } } Each((u, v) => v < 0.07 + 0.03 * Sin(u * 9) ? 0x2c4a2c : -1, 2);
                    }
                    break;
                case "Sea":
                    {
                        double s = 0.42, sx = Next(0.3, 0.7); Each((u, v) => v > s ? Mix(u, v, (v - s) / (1 - s), 0xffd27a, 0xf59a5a, 0xc9607a, 0x5a4a86) : Mix(u, v, v / s, 0x1f3a66, 0x2f5a8a, 0xc97a6a)); Disc(sx, s + 0.05, 0.16, 0xffe9a0, 0); Each((u, v) => v < s && (int)(v * h) % 2 == 0 && Abs(u - sx) < 0.05 + (s - v) * 0.35 * Abs(Sin(v * 60)) ? 0xffd27a : v < s && (Sin(u * 30 + v * 90) > 0.93) ? 0x6f8fc0 : -1);
                        for (int i = 0; i < 3; i++) { double y = Next(0.66, 0.92), x = Next(0.05, 0.75); Rect(x, y, x + 0.2, y + 0.035, 0xf2b0a0, 0); Rect(x + 0.05, y + 0.035, x + 0.16, y + 0.06, 0xf6cdb0, 0); } double bx = sx < 0.5 ? 0.78 : 0.22; Stamp("....1......./....11....../....111...../..2.1111..../.22.11111.../222.111111../....3......./3333333333../.33333333...", bx, s - 0.1, 0.24, "123", new[] { 0xf2efe8, 0xe6d7b4, 0x6a3a2a }, 2);
                        for (int i = 0; i < 4; i++) { double x = Next(0.1, 0.9), y = Next(0.6, 0.85); Stamp("1...1/.1.1./..1..", x, y, 0.07, "1", new[] { 0x3a2c4a }, 1); }
                    }
                    break;
                case "Birches":
                    {
                        Each((u, v) => { double q = Hill(u + v * 0.3, 7, 3) + Hill(v, 9, 2) - 0.5; return v < 0.2 ? Mix(u, v, q, 0xb0702a, 0xd9a03a, 0xe9c03f) : Mix(u, v, q * 0.8 + v * 0.3, L == 0 ? new[] { 0xc9822a, 0xe0a83a, 0xf0cf5a, 0xf6e6a0 } : L == 1 ? new[] { 0x35602f, 0x5c9440, 0x94b85a, 0xd3e0a0 } : new[] { 0xa03a2a, 0xd0602f, 0xe9a03f, 0xf2d28a }); });
                        int n = 5 + (int)(w / Max(8.0, S * 0.35)); for (int i = 0; i < n; i++) { double x = (i + Next(0.15, 0.85)) / n, t = Next(0.045, 0.085) * (i % 2 == 0 ? 1.25 : 0.75), y0 = i % 2 == 0 ? 0.02 : 0.14; int un = i % 2 == 0 ? 2 : 1; int a = (int)(x * w), d = Max(1, (int)Round(t * S)); for (int y = (int)(y0 * h); y < h; y++) for (int q = 0; q < d; q++) { bool mark = (int)((y * 7 + a * 13 + (y / 3) * 5) % 11) < 2 && (q < Max(1, d * 2 / 3) == (y % 2 == 0)); Dot(a + q, y, mark ? 0x3a3634 : q == d - 1 && d > 1 ? 0xc9c4b8 : 0xf4f1ea, un); } if (i % 2 == 0) Stroke(x + d / (double)w, Next(0.5, 0.7), x + Next(0.05, 0.12), Next(0.72, 0.9), 0.01, 0xd8d4ca, un); }
                        for (int i = 0; i < w * h / 26; i++) { int x = (int)(Next() * w), y = (int)(Next() * h); Dot(x, y, L == 0 ? (i % 2 == 0 ? 0xf6dc6a : 0xd9882a) : L == 1 ? (i % 2 == 0 ? 0xa8cc6a : 0x4a7a36) : (i % 2 == 0 ? 0xe9803a : 0xf2c05a), 3); }
                    }
                    break;
                case "Desert": { Each((u, v) => Mix(u, v, (v - 0.3) / 0.7, 0xffe2a8, 0xf6b87a, 0xe08a6a, 0xa85a6a)); Disc(Next(0.2, 0.8), 0.7, 0.13, 0xfff2c4, 0); double px = Next(0.2, 0.6); Each((u, v) => { double t = 0.62 - Abs(u - px) * 1.15, t2 = 0.5 - Abs(u - px - 0.26) * 1.15; return v < t ? (u < px ? 0xd9a05a : 0xa8703a) : v < t2 ? (u < px + 0.26 ? 0xd9a05a : 0xa8703a) : -1; }, 1); Each((u, v) => { double t = 0.24 + 0.14 * Hill(u, 1.6, 1), t2 = 0.08 + 0.13 * Hill(u, 2.2, 4); return v < t2 ? Mix(u, v, v / t2, 0xb9763a, 0xe0a55a) : v < t ? Mix(u, v, (v - t2) / (t - t2), 0xe0a860, 0xf4cf8a) : -1; }, 2); Stamp("...11.../...12.../1..12.../12.12..1/12.12.12/12.12.12/11112.12/.2212112/...1222./...12.../...12.../...12...", px > 0.4 ? 0.16 : 0.84, 0.05, Min(0.22, 0.24 * S / w), "12", new[] { 0x4f8a45, 0x35602f }, 3); } break;
                case "Village":
                    {
                        Each((u, v) => Mix(u, v, v, 0x5a6a9a, 0x3a4a7e, 0x24305a, 0x161e3e)); Moon(Next(0.15, 0.85), 0.8, 0.1, 0xf6f0d0, 0xd9d0a8); Scatter(w * h / 34, 0.5, 0xf2efe8, 0xffe9a0); Each((u, v) => { double t = 0.4 + 0.2 * Hill(u, 1.5, 2); return v < t ? Mix(u, v, v / t, 0xb9c6e0, 0x8f9fc6) : -1; }, 1);
                        for (int i = 0; i < 6; i++) Fir(Next(), Next(0.46, 0.62), Next(0.14, 0.24), 0x2c4a4a, 0xdfe6f2, 1); Each((u, v) => { double t = 0.18 + 0.12 * Hill(u, 1.1, 5); return v < t ? Mix(u, v, v / t, 0xe8eef8, 0xf6f8fc) : -1; }, 2);
                        int n = Max(2, (int)Round(w / S * 2.4)); for (int i = 0; i < n; i++) { double x = (i + 0.5) / n + Next(-0.03, 0.03), y = 0.16 + Next(0, 0.1), ww = 0.24 * S / w, hh = 0.15; int wall = new[] { 0x7a4a34, 0x8a6a4a, 0x6a4a5a }[(int)(Next() * 3)]; Rect(x - ww / 2, y, x + ww / 2, y + hh, wall, 3); for (double t = 0; t <= 1; t += 0.5 / Max(1, h * 0.13)) Rect(x - ww * 0.62 * (1 - t), y + hh + t * 0.13, x + ww * 0.62 * (1 - t) + 0.001, y + hh + t * 0.13 + 1.0 / h, 0xf2f5fb, 3); Rect(x - ww * 0.3, y + hh * 0.35, x - ww * 0.08, y + hh * 0.8, 0xffd76a, 3); Rect(x + ww * 0.1, y, x + ww * 0.32, y + hh * 0.7, 0x4a2c20, 3); Rect(x + ww * 0.2, y + hh + 0.05, x + ww * 0.32, y + hh + 0.17, 0x5a3a30, 3); }
                    }
                    break;
                case "Stars":
                    {
                        var c = new List<double[]>(); for (int i = 0; i < 9; i++) c.Add(new[] { Next(0.05, 0.95) * w, Next(0.5, 0.97) * h, Next(0.06, 0.13) * S }); double mx = 0.45 * w, my = 0.66 * h;
                        Each((u, v) => { double x = u * w, y = v * h, a = Atan2(y - my, x - mx), d = Sqrt(Sq(x - mx) + Sq(y - my)) / S; double q = Sin(d * 26 - a * 2 + Sin(u * 9 + v * 4) * 1.6) * 0.5 + 0.5; int col = Mix(u, v, q, 0x1f3a7a, 0x2f5fa8, 0x5a93c8, 0xa9d3e6); foreach (var s in c) { double r = Sqrt(Sq(x - s[0]) + Sq(y - s[1])) / s[2]; if (r < 0.45) return 0xfff2b0; if (r < 1) return (int)(r * 9) % 2 == 0 ? 0xf2cf4a : 0xe0b03a; if (r < 1.5 && (int)(r * 8) % 2 == 0) return 0x9fc4b0; } return col; });
                        Disc(0.86, 0.86, 0.13, 0xf6c23a, 1); Disc(0.89, 0.88, 0.09, 0x3f74b8, 0); Each((u, v) => { double t = 0.24 + 0.16 * Hill(u, 1.7, 3); return v < t ? Mix(u, v, v / t, 0x1c2c4a, 0x2f4f7a) : -1; }, 1); int n = 8; for (int i = 0; i < n; i++) { double x = 0.3 + 0.65 * i / n; Rect(x, 0.06 + 0.03 * (i % 3), x + 0.055, 0.15 + 0.03 * (i % 3), 0x3a4a6a, 2); Rect(x + 0.02, 0.09 + 0.03 * (i % 3), x + 0.035, 0.12 + 0.03 * (i % 3), 0xffd76a, 2); } Stroke(0.62, 0.1, 0.62, 0.38, 0.015, 0x3a4a6a, 2);
                        Each((u, v) => { double t = v / 0.86, r = 0.1 * Sin(Min(1, t) * PI * 0.94 + 0.1) * (0.8 + 0.2 * Sin(v * 40)); return v < 0.86 && Abs(u - 0.14 - 0.012 * Sin(v * 18)) < r * S / w * 1.1 ? ((int)(u * w * 1.7 + Sin(v * 25) * 2) % 3 == 0 ? 0x2f4a2c : 0x1a2a20) : -1; }, 3);
                    }
                    break;
                case "Flowers":
                    {
                        int bg = new[] { 0x7a8f86, 0x3a3440, 0xc9b18a }[L]; Each((u, v) => v < 0.2 ? Mix(u, v, v * 5, 0x6a452b, 0x8a5f3a) : Mix(u, v, 1 - Sqrt(Sq(u - 0.5) + Sq(v - 0.6)), Tint(bg, 0.7), bg, Tint(bg, 1.15))); double x0 = 0.5, k = Min(1, S * 1.25 / w); int[] vase = { 0x2f62a8, 0xb5603f, 0xf2efe8 }; int vc = vase[(seed / 3) % 3];
                        for (int i = 0; i < 16; i++) { double x = x0 + (Next() - 0.5) * 0.8 * k, y = Next(0.46, 0.9); Stroke(x0, 0.38, x, y, 0.02, 0x4a7a36, 1); Disc(x + 0.03 * k, y - 0.07, 0.045, i % 2 == 0 ? 0x5c9440 : 0x35602f, 1, 0.6); }
                        Each((u, v) => { double t = (v - 0.1) / 0.34; if (t < 0 || t > 1) return -1; double r = (t < 0.12 ? 0.1 : t > 0.86 ? 0.11 : 0.08 + 0.09 * Sin((t - 0.05) * PI)) * k; double q = (u - x0) / r; return Abs(q) > 1 ? -1 : q < -0.35 ? Tint(vc, 1.2) : q > 0.55 ? Tint(vc, 0.75) : t > 0.42 && t < 0.52 ? 0xe9c03f : vc; }, 2);
                        int[] cols = { 0xb5342e, 0xe9c03f, 0xe59aa8, 0xf2efe8, 0x7a4b9a, 0xdb7a2b, 0x5f8fd0 }; int n = 13 + (int)(S / 12); for (int i = 0; i < n; i++) { double f = Sqrt((i + 0.5) / n), v = i * 2.4 + seed; Flower(x0 + Cos(v) * f * 0.36 * k, 0.68 + Sin(v) * f * 0.24, Next(0.065, 0.1), cols[(i * 3 + seed) % 7], i % 7 == 1 ? 0x7a5232 : 0xe9c03f, 3); } for (int i = 0; i < 3; i++) Disc(0.5 + (Next() - 0.5) * 0.8, 0.09, 0.025, cols[(seed + i) % 7], 1);
                    }
                    break;
                case "Fruit":
                    {
                        Each((u, v) => v < 0.34 ? Mix(u, v, v * 3, 0xd8d4ca, 0xf2efe8) : Mix(u, v, (v - 0.34) * 1.3 + Hill(u, 3, 1) * 0.3, 0x3a2c28, 0x5a4030, 0x7a5a3a)); double k = Min(1, S * 1.3 / w); double X(double q) => 0.5 + q * k; Each((u, v) => v < 0.34 && ((int)(u * w + v * h * 0.7) % Max(3, w / 6) == 0) ? 0xc3bdb0 : -1);
                        Each((u, v) => { double t = (v - 0.16) / 0.2, q = Abs(u - 0.5) / k; return t > 0 && t < 1 && q < 0.2 + 0.18 * Sqrt(t) ? (t > 0.82 ? 0xcf9f35 : q < 0.1 ? 0x6fa9c4 : 0x3f74a0) : -1; }, 1); Rect(X(-0.12), 0.1, X(0.12), 0.17, 0x2f5a80, 1);
                        Disc(X(-0.2), 0.46, 0.13, 0xb5342e, 2); Disc(X(-0.24), 0.5, 0.04, 0xdb6a5a, 2); Disc(X(0.03), 0.5, 0.14, 0xe9a03f, 2); Disc(X(0), 0.55, 0.04, 0xf6cf7a, 2); Disc(X(0.24), 0.45, 0.12, 0x94b85a, 2); Disc(X(0.21), 0.49, 0.035, 0xc9e08a, 2); Disc(X(-0.08), 0.64, 0.1, 0xd9c04a, 2, 1.25); Stroke(X(-0.08), 0.76, X(-0.06), 0.82, 0.02, 0x4a3020, 2); Stroke(X(-0.2), 0.58, X(-0.19), 0.64, 0.02, 0x4a3020, 2);
                        for (int i = 0; i < 14; i++) Disc(X(0.3 + 0.05 * (i % 4) - 0.02 * (i / 4)), 0.4 - 0.055 * (i / 4) + 0.02, 0.036, i % 3 == 0 ? 0x9a6ab8 : 0x5a3a7a, 3); Disc(X(-0.36), 0.14, 0.08, 0xb5342e, 2); Disc(X(-0.38), 0.17, 0.025, 0xdb6a5a, 2); Disc(X(0.02), 0.09, 0.055, 0xe9c03f, 2, 0.8);
                    }
                    break;
                case "Lady": case "Gent":
                    {
                        bool lady = kind == "Lady"; double k = Min(1, S / w * 1.05); double X(double q) => 0.5 + q * k; Each((u, v) => lady ? v > 0.55 ? Mix(u, v, v, 0x9aa870, 0xc3c08a, 0xb9c4a0) : Mix(u, v, v * 1.8, 0x5a5a34, 0x7a8048, 0x8f9a60) : Mix(u, v, 1.1 - 1.3 * Sqrt(Sq(u - 0.5) + Sq(v - 0.55)), 0x241c1a, 0x4a3428, 0x6a4c36)); if (lady) { Each((u, v) => v < 0.62 + 0.1 * Hill(u, 2, 1) && v > 0.55 ? 0x7f9078 : v < 0.5 && Abs(u - 0.12 - 0.08 * Sin(v * 14)) < 0.03 ? 0xb9a06a : -1); }
                        int skin = new[] { 0xe7c09a, 0xf0cfb0, 0xc98f62 }[L], dress = new[] { 0x3a3a2a, 0x6e2530, 0x24365f }[(seed / 3) % 3], hair = new[] { 0x3a2820, 0x6a452b, 0x26262a, 0xb9823a }[(seed / 2) % 4];
                        Each((u, v) => { double q = Abs(u - 0.5) / k, t = v / 0.44; return t < 1 && q < 0.44 * Sqrt(Max(0, 1 - Pow(t, 3.2))) ? (q < 0.13 * t && t > 0.55 && lady ? skin : ((int)(u * w * 0.8) % 4 == 0 ? Tint(dress, 1.25) : dress)) : -1; }, 1); if (lady) Each((u, v) => Sq((u - 0.5) / k / 0.2) + Sq((v - 0.64) / 0.25) < 1 || Abs(u - 0.5) / k < 0.21 && v > 0.36 && v < 0.62 ? hair : -1, 1);
                        Rect(X(-0.06), 0.38, X(0.06), 0.5, Tint(skin, 0.86), 1); Each((u, v) => { double q = Sq((u - 0.5) / k / 0.138) + Sq((v - 0.62) / 0.175); return q < 1 ? (u - 0.5) / k > 0.075 ? Tint(skin, 0.9) : skin : -1; }, 2);
                        double e = Max(0.045, 1.0 / (w * k)); foreach (int s in new[] { -1, 1 }) { Rect(X(s * 0.06 - e / 2), 0.64, X(s * 0.06 + e / 2), 0.64 + Max(0.03, 1.0 / h), 0x2a2420, 2); Rect(X(s * 0.06 - e * 0.7), 0.695, X(s * 0.06 + e * 0.7), 0.71, Tint(hair, 0.9), 2); } Stroke(X(0.005), 0.64, X(0.012), 0.575, 0.012, Tint(skin, 0.78), 3); Rect(X(-0.04), 0.525, X(0.04), 0.525 + Max(0.018, 1.0 / h), 0xa85048, 2);
                        if (lady) { Each((u, v) => { double q = Abs(u - 0.5) / k; return v > 0.7 + 0.075 * (1 - q / 0.14) && v < 0.8 && q < 0.15 || q > 0.115 && q < 0.2 && v > 0.42 && v < 0.74 ? hair : -1; }, 2); Each((u, v) => Sq((u - 0.5) / k / 0.2) + Sq((v - 0.13) / 0.055) < 1 ? (u < 0.5 ? skin : Tint(skin, 0.9)) : -1, 2); Disc(0.5, 0.4, 0.022, 0xcf9f35, 2); }
                        else { Rect(X(-0.07), 0.3, X(0.07), 0.43, 0xf2efe8, 2); Stamp("11.11/11211/11.11", 0.5, 0.36, 0.17 * k, "12", new[] { 0xb5342e, 0x7d221f }, 3); Stamp("..11111../.1111111./11.111.11", 0.5, 0.545, 0.16 * k, "1", new[] { hair }, 3); Rect(X(-0.2), 0.755, X(0.2), 0.785, 0x26262a, 3); Rect(X(-0.13), 0.78, X(0.13), 0.96, 0x26262a, 3); Rect(X(-0.13), 0.79, X(0.13), 0.825, 0xb5342e, 3); if (L == 0) Ring(X(0.06), 0.655, 0.055, 0.006, 0xcf9f35, 3); }
                    }
                    break;
                case "Cat": case "Dog":
                    {
                        bool cat = kind == "Cat"; double k = Min(1, S / w * 1.05); double X(double q) => 0.5 + q * k; Each((u, v) => Mix(u, v, 1.15 - 1.3 * Sqrt(Sq(u - 0.5) + Sq(v - 0.55)), 0x2a1c1c, L == 0 ? 0x5a2430 : L == 1 ? 0x2c4a3a : 0x2a3860, L == 0 ? 0x8a3a3a : L == 1 ? 0x4f7a5a : 0x4f64a0));
                        int fur = cat ? new[] { 0xdb8a3a, 0x8d9096, 0xf2efe8 }[(seed / 3) % 3] : new[] { 0xc98a4b, 0xe6d7b4, 0x6a452b }[(seed / 3) % 3], coat = new[] { 0x24365f, 0x7d221f, 0x35602f }[L];
                        Each((u, v) => { double q = Abs(u - 0.5) / k, t = v / 0.36; return t < 1 && q < 0.42 * Sqrt(Max(0, 1 - t * t * 0.7)) ? q < 0.03 ? 0xcf9f35 : coat : -1; }, 1); foreach (int s in new[] { -1, 1 }) { Rect(X(s * 0.24 - 0.05), 0.2, X(s * 0.24 + 0.05), 0.27, 0xcf9f35, 2); Rect(X(s * 0.24 - 0.05), 0.15, X(s * 0.24 + 0.05), 0.2, 0xe9c03f, 2); } for (int i = -3; i <= 3; i++) Disc(X(i * 0.062), 0.355 - 0.02 * Abs(i % 2), 0.055, i % 2 == 0 ? 0xf6f3ec : 0xd8d4ca, 2);
                        if (cat) foreach (int s in new[] { -1, 1 }) Each((u, v) => { double q = (u - 0.5) / k * s, t = (v - 0.7) / 0.17; return t > 0 && t < 1 && q > 0.05 + t * 0.06 && q < 0.19 - t * 0.05 ? (q > 0.09 + t * 0.04 && q < 0.16 - t * 0.04 ? 0xe59aa8 : fur) : -1; }, 2); else foreach (int s in new[] { -1, 1 }) Each((u, v) => Sq(((u - 0.5) / k * s - 0.2) / 0.06) + Sq((v - 0.58) / 0.15) < 1 ? Tint(fur, 0.62) : -1, 3);
                        Each((u, v) => Sq((u - 0.5) / k / 0.205) + Sq((v - 0.59) / 0.19) < 1 ? (cat && v > 0.68 && ((int)((u - 0.5) / k * 22 + 40) % 2 == 0) && Abs(u - 0.5) / k < 0.12 ? Tint(fur, 0.75) : fur) : -1, 2); Each((u, v) => Sq((u - 0.5) / k / 0.11) + Sq((v - 0.51) / 0.075) < 1 ? Tint(fur, 1.28) : -1, 3);
                        double e = Max(0.035, 1.0 / (w * k)); foreach (int s in new[] { -1, 1 }) { Disc(X(s * 0.095), 0.615, 0.038, cat ? 0x94b85a : 0xf6f3ec, 3); Rect(X(s * 0.095 - e / 2), 0.59, X(s * 0.095 + e / 2), 0.645, 0x1c1a1a, 3); } Rect(X(-0.03), 0.53, X(0.03), 0.56, cat ? 0xe59aa8 : 0x26262a, 4); Stroke(0.5, 0.53, X(0), 0.48, 0.01, 0x4a3028, 3); foreach (int s in new[] { -1, 1 }) { Stroke(0.5, 0.48, X(s * 0.045), 0.47, 0.01, 0x4a3028, 3); if (cat) for (int i = 0; i < 2; i++) Stroke(X(s * 0.2), 0.56 - i * 0.075, X(s * 0.31), 0.575 - i * 0.1, 0.004, 0xe6e0d0, 1); }
                        if (seed % 4 == 1) { Rect(X(-0.12), 0.765, X(0.12), 0.8, 0xcf9f35, 3); for (int i = -2; i <= 2; i++) Rect(X(i * 0.05 - 0.012), 0.8, X(i * 0.05 + 0.012), 0.86, 0xe9c03f, 3); } else if (seed % 4 == 3) { Rect(X(-0.17), 0.76, X(0.17), 0.785, 0x26262a, 3); Rect(X(-0.1), 0.78, X(0.1), 0.92, 0x26262a, 3); Rect(X(-0.1), 0.79, X(0.1), 0.82, 0xb5342e, 3); }
                    }
                    break;
                case "Wolf": { Each((u, v) => Mix(u, v, v, L == 1 ? new[] { 0x6a3a5a, 0x4a2c5a, 0x241c3e } : new[] { 0x4f6f9a, 0x2c4670, 0x141e3a })); Scatter(w * h / 45, 0.35, 0xf2efe8, 0xffe9a0); Moon(0.5, 0.6, 0.29, 0xf4efcf, 0xdcd2a4); Each((u, v) => { double t = 0.27 + 0.12 * Hill(u, 1.8, 2); return v < t ? 0x2a3a5a : -1; }, 1); for (int i = 0; i < 12; i++) { double x = i < 6 ? Next(0, 0.28) : Next(0.74, 1); Fir(x, Next(0.34, 0.6), Next(0.2, 0.36), 0x16202c, 0x1e2c3a, 2); } Each((u, v) => { double t = 0.1 + 0.13 * Sin(Min(1, Max(0, (u - 0.05) / 0.9)) * PI) + 0.02 * Sin(u * 31); return v < t ? 0x0e1420 : -1; }, 3); Stamp(".........1....../........11....../.......111....../......1111....../.....11111....../....111111....../......11111...../.......11111..../.......111111.../.......1111111../........111111../........1111111./........1111111./.......11.111111/.......11..111.1/.......1...11.11/......11..111.1.", 0.52, 0.2, Min(0.36, 0.42 * S / w), "1", new[] { 0x0e1420 }, 4, seed % 2 == 0); } break;
                case "Bird":
                    {
                        Each((u, v) => Mix(u, v, 0.4 + 0.3 * Hill(u, 2, 1) + 0.3 * v, 0xd8e6d0, 0xeef0dc, 0xf6e6d8)); for (int i = 0; i < 7; i++) { double x = Next(), y = Next(); Disc(x, y, Next(0.05, 0.12), Next() < 0.5 ? 0xd0e0c0 : 0xf2d8d0, 0); } double fx = 0.2; Stroke(0.02, 0.02, fx, 0.42, 0.025, 0x5c9440, 1); Stroke(0.02, 0.02, 0.36, 0.2, 0.02, 0x5c9440, 1); Disc(0.13, 0.2, 0.07, 0x4a7a36, 1, 0.5); Disc(0.24, 0.12, 0.07, 0x6fa04e, 1, 0.5); Flower(fx, 0.47, 0.17, 0xc8325a, 0xe9c03f, 2); Flower(0.38, 0.2, 0.11, 0xdb7a2b, 0xe9c03f, 2);
                        Stamp("..............55....../............5555....../..........55545......./.........554455......./.....11..55445......../....1111.5545........./....1k111554........../aaa111111111........../....r111111111......../....rrh11111122......./.....rhh111112222...../......hhhhh1112.222.../.......hhhh....2..222./........................".TrimEnd('/', '.'), 0.68, 0.36, Min(0.62, 0.72 * S / w), "125kahr4", new[] { 0x2f8f6a, 0x1e5a5c, 0x6fc0b0, 0x1c1a1a, 0x26262a, 0xf2efe8, 0xb5342e, 0x3f74b8 }, 3);
                    }
                    break;
                case "Whale": { Each((u, v) => v > 0.36 ? Mix(u, v, (v - 0.36) / 0.64, 0xe9a08a, 0x8a6a9a, 0x3a4a80, 0x1c2850) : Mix(u, v, v / 0.36, 0x0e2440, 0x1c4468, 0x3a6a8a)); Scatter(w * h / 50, 0.6, 0xf2efe8, 0xffe9a0); Moon(0.8, 0.8, 0.09, 0xf6f0d0, 0xd9d0a8); Each((u, v) => v < 0.36 && Sin(u * 24 + v * 70 + seed) > 0.86 ? 0x7fb0c4 : -1); Stamp(".............11111....../..........111111111...../........1111111111111.../......11111111111111h1../.....1111111111111hhh../....11111111111111hh.../....1111111111.11h3h..../...11111111..111hhh...../...1111111....11hh....../..1111111......1........./..111111................./.111111................../.11111...................", 0.46, 0.35, Min(0.72, 0.85 * S / w), "1h3", new[] { 0x24486e, 0xc3d3dc, 0x8fa8b8 }, 2); for (int i = 0; i < 26; i++) { double v = Next() * PI, q = Next(0.05, 0.26); Dot((int)((0.25 + Cos(v) * q * S / w) * w), (int)((0.33 + Sin(v) * q * 0.7) * h), i % 3 == 0 ? 0xa9d3df : 0xf2efe8, 3); } Each((u, v) => { double t = 0.3 + 0.05 * Sin(u * 11 + seed); return v < t && v > t - 0.05 ? ((int)(u * w) % 3 == 0 ? 0xf2efe8 : 0x7fb0c4) : v < t ? Mix(u, v, v / t, 0x0e2440, 0x1f4a70) : -1; }, 3); } break;
                case "Deer": { int[][] tones = { new[] { 0xe8ddc4, 0xc9c0a8, 0x9aa090, 0x6a7a70, 0x3a4a44 }, new[] { 0xf2d8b8, 0xe0b090, 0xb08070, 0x7a5a5a, 0x3e3038 }, new[] { 0xd3e0ea, 0xa8bccc, 0x7f96ac, 0x55708a, 0x2c4058 } }; var c = tones[L]; Each((u, v) => Mix(u, v, 1 - v * 0.8, c[0], c[0], c[1])); Disc(0.5, 0.68, 0.14, Tint(c[0], 1.08), 0); for (int k = 1; k <= 3; k++) for (int i = 0; i < 9; i++) { double x = (i + Next(0, 1)) / 9.0, t = Next(0.006, 0.02) * (k + 1); if (k == 3 && x > 0.28 && x < 0.76) continue; Rect(x, 0.12 * (4 - k) * 0.4, x + t * S / w, 1, c[k], k - 1); for (int j = 0; j < k + 1; j++) { double y = Next(0.4, 0.95), s = Next() < 0.5 ? -1 : 1; Stroke(x, y, x + s * 0.05 * k * 0.6, y + 0.06, 0.008 * k, c[k], k - 1); } } Each((u, v) => { double t = 0.12 + 0.06 * Hill(u, 2, 2); return v < t ? c[4] : -1; }, 3); Stamp("1.1....1.1../1.1.1..1.1.1/.11.1..1.11./..111..111../...1....1.../....1111..../...11111..../....1111..../.....111..../.....11111111/......1111111/......1111111/......1111111/......1.1.1.1/......1.1.1.1/......1.1.1.1", 0.5, 0.13, Min(0.34, 0.4 * S / w), "1", new[] { c[4] }, 4, seed % 2 == 0); } break;
                case "City":
                    {
                        Each((u, v) => Mix(u, v, (v - 0.2) / 0.8, dawn ? new[] { 0xf59a5a, 0xc9607a, 0x5a4a86, 0x24305a } : new[] { 0x7a80b8, 0x4a5a98, 0x24305a, 0x141a34 })); Scatter(w * h / 60, 0.6, 0xf2efe8, 0xffe9a0); Moon(Next(0.15, 0.85), 0.84, 0.07, 0xf6f0d0, 0xd9d0a8);
                        for (int k = 0; k < 2; k++) { int x = -(int)(Next() * 3); while (x < w) { int bw = Max(2, (int)(S * Next(0.09, 0.19))), top = (int)(h * (k == 0 ? Next(0.45, 0.86) : Next(0.3, 0.6))); int col = k == 0 ? (dawn ? 0x4a3a66 : 0x2a3560) : 0x10142a; for (int i = 0; i < bw; i++) for (int y = (int)(h * 0.2); y < top; y++) { bool win = i > 0 && i < bw - 1 && i % 2 == 1 && y % 2 == 0 && y < top - 1; Dot(x + i, y, win && Next() < (k == 0 ? 0.5 : 0.75) ? (Next() < 0.75 ? 0xffd76a : 0xa9d3df) : col, k + 1); } if (Next() < 0.35) for (int y = top; y < top + h * 0.09; y++) Dot(x + bw / 2, y, col, k + 1); x += bw + (k == 0 ? 0 : (int)(Next() * 2)); } }
                        for (int x = 0; x < w; x++) for (int y = 0; y < (int)(h * 0.2); y++) { int m = Min(h - 1, (int)(h * 0.4) - y); int c = px[x, m]; Dot(x, y, (x + y * 2) % 5 == 0 ? Tint(c, 0.95) : Blend(c, 0x1c2850, 0.55), 0); } Rect(0, 0.185, 1, 0.21, 0x3a3440, 3);
                    }
                    break;
                case "Lighthouse": { double s = 0.3, lx = seed % 2 == 0 ? 0.7 : 0.3; bool night = L == 1; Each((u, v) => v > s ? Mix(u, v, (v - s) / (1 - s), night ? new[] { 0x3a5a8a, 0x24305a, 0x141a34 } : new[] { 0xf6e6c0, 0xb9d6e6, 0x6fa9d0 }) : Mix(u, v, v / s, 0x1f4a6a, 0x3a7a9a)); if (night) { Scatter(w * h / 50, 0.5, 0xf2efe8, 0xffe9a0); Each((u, v) => { double d = lx < 0.5 ? u - lx : lx - u; return d > 0 && Abs(v - 0.79 - d * 0.12) < d * 0.2 ? Mix(u, v, 1 - d, 0x4a5a80, 0xf2e6a0) : -1; }); } else for (int i = 0; i < 3; i++) { double x = Next(), y = Next(0.6, 0.95); Disc(x, y, 0.06, 0xf6f8fa, 0, 0.6); Disc(x + 0.06, y - 0.01, 0.045, 0xf6f8fa, 0, 0.6); } Each((u, v) => v < s && Sin(u * 26 + v * 80) > 0.85 ? 0xd3e8ee : -1); Each((u, v) => { double q = Abs(u - lx) * w / S, t = 0.36 - q * q * 1.8 + 0.03 * Sin(u * 50); return v < t ? Mix(u, v, v * 2.4 + 0.2 * Sin(u * 40), 0x4a4a50, 0x7a7a7c) : -1; }, 1); Each((u, v) => { double t = (v - 0.32) / 0.42, q = (u - lx) * w / S; return t > 0 && t < 1 && Abs(q) < 0.085 - 0.03 * t ? ((int)(t * 5) % 2 == 0 ? (q > 0.03 ? 0x8f2a26 : 0xb5342e) : (q > 0.03 ? 0xcfc9bd : 0xf2efe8)) : -1; }, 2); double kx = S / w; Rect(lx - 0.075 * kx, 0.735, lx + 0.075 * kx, 0.76, 0x26262a, 3); Rect(lx - 0.045 * kx, 0.76, lx + 0.045 * kx, 0.83, 0xffe28a, 3); Each((u, v) => { double t = (v - 0.83) / 0.08; return t > 0 && t < 1 && Abs(u - lx) / kx < 0.065 * (1 - t) + 0.01 ? 0xb5342e : -1; }, 3); Rect(lx - 0.02 * kx, 0.33, lx + 0.02 * kx, 0.4, 0x3a2820, 3); double hx = lx + (lx < 0.5 ? 0.17 : -0.17) * kx; Rect(hx - 0.07 * kx, 0.28, hx + 0.07 * kx, 0.38, 0xf2efe8, 2); for (int i = 0; i < 4; i++) Rect(hx - (0.085 - i * 0.02) * kx, 0.38 + i * 0.022, hx + (0.085 - i * 0.02) * kx, 0.402 + i * 0.022, 0x8f2a26, 2); } break;
                case "Castle": { Each((u, v) => Mix(u, v, v, dawn ? new[] { 0xffe0a8, 0xf0a878, 0xa87a9a, 0x5a6a9a } : new[] { 0xe6f0f2, 0xa9d0e6, 0x5f96c8 })); Disc(0.2, 0.75, 0.09, 0xfff2c4, 0); Each((u, v) => { double t = 0.42 + 0.22 * Peak(u, 2, 1); return v < t ? Mix(u, v, v, 0x8a9ab0, 0xa8b4c6) : -1; }); Each((u, v) => { double t = 0.36 - Sq((u - 0.56) * 1.35) + 0.03 * Sin(u * 20); return v < t || v < 0.16 + 0.06 * Hill(u, 2, 3) ? Mix(u, v, v * 2.6 + 0.15 * Sin(u * 30), 0x35602f, 0x5c9440, 0x86ad58) : -1; }, 1); double k = S / w; double X(double q) => 0.56 + q * k; int st = 0xb9b4a8, sh = 0x8f8a80; Rect(X(-0.2), 0.3, X(0.2), 0.5, st, 2); for (int i = 0; i < 6; i++) Rect(X(-0.2 + i * 0.075), 0.5, X(-0.165 + i * 0.075), 0.53, st, 2); foreach (var q in new[] { new[] { -0.23, 0.62, 0.05 }, new[] { 0.23, 0.58, 0.05 }, new[] { -0.07, 0.72, 0.055 }, new[] { 0.1, 0.66, 0.04 } }) { Rect(X(q[0] - q[2]), 0.28, X(q[0] + q[2]), q[1], st, 3); Rect(X(q[0] + q[2] * 0.4), 0.28, X(q[0] + q[2]), q[1], sh, 3); int rc = L == 0 ? 0x8f2a26 : L == 1 ? 0x2f4f8a : 0x4a5a50; Each((u, v) => { double t = (v - q[1]) / 0.17; return t > 0 && t < 1 && Abs(u - X(q[0])) / k < q[2] * 1.35 * (1 - t) + 0.006 ? rc : -1; }, 3); Rect(X(q[0] - 0.012), q[1] - 0.1, X(q[0] + 0.012), q[1] - 0.05, 0x3a3440, 3); Rect(X(q[0]), q[1] + 0.17, X(q[0] + 0.05), q[1] + 0.2, 0xe9c03f, 3); } Rect(X(-0.04), 0.28, X(0.04), 0.39, 0x4a3020, 3); Each((u, v) => { double t = v / 0.28, c = 0.5 + 0.1 * Sin(t * 5 + seed) * (1 - t); return v < 0.28 && Abs(u - (c + (X(0) - 0.5) * t)) < 0.05 * (1.3 - t) * k + 0.004 ? 0xe0c890 : -1; }, 1); for (int i = 0; i < 6; i++) Fir(Next(), Next(0.14, 0.3), Next(0.12, 0.2), 0x24402c, 0x35602f, 3); } break;
                case "Blocks": { int[] c = { 0xb5342e, 0x2f62a8, 0xe9c03f, 0xf2efe8, 0xf2efe8, 0xf2efe8, 0x26262a, 0xc3c6ca }; void Part(double x0, double y0, double x1, double y1, int deep) { bool wide = (x1 - x0) * w > (y1 - y0) * h; double len = wide ? (x1 - x0) * w : (y1 - y0) * h; if (deep > 0 && len > S * 0.24 && Next() < 0.92) { double t = Next(0.3, 0.7); if (wide) { double m = x0 + (x1 - x0) * t; Part(x0, y0, m, y1, deep - 1); Part(m, y0, x1, y1, deep - 1); } else { double m = y0 + (y1 - y0) * t; Part(x0, y0, x1, m, deep - 1); Part(x0, m, x1, y1, deep - 1); } return; } int k = (int)(Next() * 8); Rect(x0, y0, x1, y1, c[k], k < 3 ? 2 : 0); lines.Add(new[] { x0, y0, x1, y1 }); } lines.Clear(); Part(0, 0, 1, 1, 4); double tw = Max(1.0, S * 0.035); foreach (var q in lines) { if (q[0] > 0.001) Rect(q[0] - tw / w / 2, q[1], q[0] + tw / w / 2, q[3], 0x1c1a1a, 1); if (q[1] > 0.001) Rect(q[0], q[1] - tw / h / 2, q[2], q[1] + tw / h / 2, 0x1c1a1a, 1); } } break;
                case "Circles": { int[] c = { 0xb5342e, 0xe9c03f, 0x2f62a8, 0x5c9440, 0xdb7a2b, 0x7a4b9a, 0xf2efe8, 0x26262a, 0x2f8f8c, 0xe59aa8, 0xa9d3df }; int nx = Max(1, (int)Round(w / Max(6, S / 3))), ny = Max(1, (int)Round(h / Max(6, S / 3))); for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) { Rect(i / (double)nx, j / (double)ny, (i + 1) / (double)nx, (j + 1) / (double)ny, c[(int)(Next() * 11)], 0); double r = 0.5 / Max(nx * S / w, ny * S / h); double x = (i + 0.5) / nx, y = (j + 0.5) / ny; for (int k = 0; k < 4; k++) Disc(x, y, r * (0.94 - k * 0.24), c[(int)(Next() * 11)], k); } } break;
                case "Wave":
                    {
                        Each((u, v) => Mix(u, v, v, 0xe6d7b4, 0xefe3c8, 0xd9cfb0)); Each((u, v) => { double t = 0.5 - Abs(u - 0.66) * 1.0; return v < t ? v > t - 0.12 - 0.03 * Sin(u * 60) ? 0xf6f3ea : 0x5a7a9a : -1; }, 1); int n = (int)(w * 2.2);
                        for (int i = 0; i <= n; i++) { double u = i / (double)n; double crest = u < 0.46 ? 0.3 + 0.62 * Pow(Sin(Min(1, u / 0.46) * PI * 0.5 + 0.12) , 2.2) - (u > 0.36 ? (u - 0.36) * 1.6 : 0) : 0.2 + 0.34 * Pow(Max(0, (0.72 - u) / 0.26), 3) + 0.05 * Sin(u * 17 + seed); for (double v = 0; v < crest; v += 0.5 / h) { double d = crest - v; int c = d < 0.045 ? 0xf6f3ea : d < 0.1 && (int)(u * w * 1.4) % 3 == 0 ? 0xf6f3ea : ((int)((v + u * 0.75) * h * 0.55) % 3 == 0) ? 0x7fa8c4 : v < 0.12 ? 0x1c3358 : 0x2c5488; Dot((int)(u * w), (int)(v * h), c, u < 0.5 ? 3 : 2); } }
                        for (int i = 0; i < 9; i++) { double v = 0.9 + i * 0.32, r = 0.11 + 0.02 * (i % 3); double x = 0.45 + Cos(v) * r * S / w * 1.1, y = 0.76 + Sin(v) * r; Disc(x, y, 0.045, 0xf6f3ea, 4); } for (int i = 0; i < 26; i++) Dot((int)((0.42 + Next() * 0.26) * w), (int)((0.5 + Next() * 0.42) * h), 0xf6f3ea, 3); Stamp("1.........1/11.1.1.1.11/.111111111.", 0.72, 0.2, 0.26, "1", new[] { 0xc9a05a }, 3); Rect(0.05, 0.72, 0.05 + Max(0.03, 2.0 / w), 0.95, 0xb5342e, 2);
                    }
                    break;
                case "Retro": { int[][] c = { new[] { 0x241c4a, 0x5a2c7a, 0xc8427a, 0xf08a4a }, new[] { 0x10303a, 0x1f6a70, 0x5fb09a, 0xf2d08a }, new[] { 0x2a1c2c, 0x7a2c3a, 0xd9603a, 0xf6c25a } }; var q = c[L]; Each((u, v) => v > 0.34 ? Mix(u, v, (v - 0.34) / 0.66, q[2], q[1], q[0]) : q[0]); Scatter(w * h / 55, 0.7, 0xf2efe8, 0xffe9a0); double R = 0.33; Each((u, v) => { double d = Sq((u - 0.5) * w / S) + Sq((v - 0.52) * h / S); if (d > R * R || v < 0.34) return -1; double t = (v - 0.52) * h / S / R; return t < 0.3 && (int)((t + 1) * 9) % 3 == 0 ? -1 : Mix(u, v, (t + 1) / 2, q[2], q[3], 0xffe9a0); }, 1); Each((u, v) => { double t = 0.34 + 0.14 * Peak(u, 3, 1) * Min(1, Abs(u - 0.5) * 4); return v < t && v > 0.34 ? Tint(q[0], 0.8) : -1; }, 1); { int n = Max(2, Min(7, (int)(0.34 * h / 2.6))); for (int i = 0; i < n; i++) { double y = 0.34 * Pow(1 - i / (double)n, 1.5) - 1.0 / h; if (y > 0) Rect(0, y, 1, y + 1.0 / h, q[2], 1); } int m = Max(3, Min(9, w / 9)); for (int i = -m; i <= m; i++) Stroke(0.5 + i * 0.5 / m * 0.62, 0.335, 0.5 + i * 0.5 / m * 1.9, 0, 0.004, q[2], 1); } foreach (double x in new[] { 0.12, 0.88 }) { Stroke(x, 0.1, x + (x < 0.5 ? 0.03 : -0.03), 0.62, 0.028, 0x140e20, 3); double tx = x + (x < 0.5 ? 0.03 : -0.03); for (int i = 0; i < 7; i++) { double v = i * 0.52 - 0.05, r = 0.17; for (double t = 0; t <= 1; t += 0.04) { int X = (int)(tx * w + Cos(v) * r * t * S), Y = (int)(0.62 * h + (Sin(v) * r * t - 0.13 * t * t + 0.05 * t) * S); Dot(X, Y, 0x140e20, 3); Dot(X, Y - 1, 0x140e20, 3); } } } } break;
                case "Space": { Each((u, v) => { double q = Hill(u + v * 0.6, 2.2, 1) * Hill(v - u * 0.4, 2.6, 4) * 2.4; return Mix(u, v, q, 0x0c0e20, 0x161a38, 0x3a2458, 0x6a3a7a); }); Scatter(w * h / 16, 0, 0xf2efe8, 0xffe9a0); double r = 0.24; int[] base0 = { 0xc98a4b, 0x3f8aa8, 0xb5534a }; double cx = 0.42, cy = 0.5; int pc = base0[L]; Each((u, v) => { double x = (u - cx) * w / S / r, y = (v - cy) * h / S / r; if (x * x + y * y > 1) return -1; double q = Sin(y * 7 + Sin(x * 3 + seed) * 0.7); int c = q > 0.4 ? Tint(pc, 1.25) : q < -0.4 ? Tint(pc, 0.78) : pc; return x - y > 0.75 ? Tint(c, 0.6) : c; }, 2); Each((u, v) => { double x = (u - cx) * w / S / r, y = (v - cy) * h / S / r, X = x * 0.94 + y * 0.34, Y = -x * 0.34 + y * 0.94, d = Sqrt(X * X + Y * Y * 11); if (d < 1.35 || d > 1.95 || x * x + y * y < 1 && Y > 0) return -1; return d < 1.55 ? 0xe6d7b4 : d < 1.65 ? 0x6a5a4a : 0xc9a05a; }, 3); Disc(0.82, 0.76, 0.085, 0xc3c6ca, 2); Disc(0.84, 0.74, 0.03, 0x8d9096, 2); Disc(0.8, 0.8, 0.02, 0x8d9096, 2); Disc(0.12, 0.84, 0.05, 0x5c9440, 2); Disc(0.14, 0.85, 0.02, 0x2f62a8, 2); Stamp(".1../111./1c1./111./2.2./.3..", 0.78, 0.18, Min(0.12, 0.13 * S / w), "1c23", new[] { 0xf2efe8, 0x6fa9c4, 0xb5342e, 0xffb347 }, 3); } break;
                case "Map": { Each((u, v) => { double e = Min(Min(u * w, (1 - u) * w), Min(v * h, (1 - v) * h)); return e < 1.2 + Hill(u + v, 9, 1) * S * 0.03 ? 0xa8804a : Mix(u, v, Hill(u, 5, 2) * Hill(v, 4, 3) * 2, 0xd9bd82, 0xe6d0a0, 0xefdeb4); }); Each((u, v) => { double a = Hill(u, 2.6, 5) + Hill(v, 2.9, 6) - 0.12 - 1.5 * (Sq(u - 0.45) + Sq(v - 0.5)); return a > 1.02 ? (a < 1.07 ? 0x7a5a34 : Hill(u * 2, 5, 7) + Hill(v * 2, 5, 8) > 1.32 ? 0x86985a : 0xb9b070) : -1; }, 1); double px = 0.14, py = 0.2; double tx = Next(0.6, 0.8), ty = Next(0.55, 0.78); int m = (int)(S * 1.1); for (int i = 0; i <= m; i++) { double t = i / (double)m, x = px + (tx - px) * t + 0.09 * Sin(t * 8 + seed), y = py + (ty - py) * t + 0.07 * Sin(t * 6); if (i % 4 < 2 && i < m - 2) Dot((int)(x * w), (int)(y * h), 0x8f2a26, 2); if (i == m) { tx = x; ty = y; } } Stamp("1...1/.1.1./..1../.1.1./1...1", tx, ty - 0.05, Max(0.09 * S / w, 5.0 / w), "1", new[] { 0xb5342e }, 3); for (int i = 0; i < 4; i++) { double x = 0.38 + i * 0.07, y = 0.42 + 0.05 * (i % 2); Stamp("..1../.121./12221", x, y, Max(0.08 * S / w, 4.0 / w), "12", new[] { 0x5a4028, 0xb09060 }, 2); } Stamp("...1.../...1.../..121../1122211/..121../...1.../...1...", 0.84, 0.12, Max(0.15 * S / w, 7.0 / w), "12", new[] { 0x5a4028, 0xb5342e }, 2); Stamp("...1..../..11..../..111.../2222222./.22222..", 0.2, 0.7, Max(0.16 * S / w, 6.0 / w), "12", new[] { 0xf6f0dc, 0x6a452b }, 2); } break;
                case "Mushrooms": { Each((u, v) => Mix(u, v, v + 0.25 * Hill(u, 4, 1) - 0.1, 0x24402c, 0x3f6a3a, 0x7a9a5a, 0xc3d08a)); for (int i = 0; i < 5; i++) { double x = Next(); Rect(x, 0.2, x + Next(0.03, 0.07), 1, i % 2 == 0 ? 0x3a4a34 : 0x4a5a3e, 0); } int n = Max(3, (int)Round(w / S * 3.2)); for (int i = 0; i < n; i++) { double x = (i + 0.5) / n + Next(-0.04, 0.04), r = Next(0.12, 0.21), y = Next(0.32, 0.6); int c = i % 4 == 3 ? 0xc98a4b : 0xc8322a; Each((u, v) => { double q = Abs(u - x) * w / S; return v < y && v > 0.05 && q < r * (0.24 + 0.1 * (1 - v / y)) ? (u > x + r * 0.08 * S / w ? 0xd3cbb8 : 0xf2ecdc) : -1; }, 2); Each((u, v) => { double a = (u - x) * w / S / r, d = (v - y) * h / S / r; return d > -0.12 && d < 0.02 && Abs(a) < 0.86 ? 0xe6d7b4 : d >= 0 && a * a + d * d * 1.7 < 1 ? (a > 0.5 ? Tint(c, 0.78) : c) : -1; }, 3); if (c == 0xc8322a) for (int j = 0; j < 7; j++) { double v = 0.3 + j * 0.42, q = j % 2 == 0 ? 0.7 : 0.38; Disc(x + Cos(v) * q * r * S / w, y + Sin(v) * q * 0.72 * r * S / h, r * 0.11, 0xf6f3ea, 4); } } for (int i = 0; i < w * 1.4; i++) { double x = Next(); Stroke(x, 0, x + Next(-0.03, 0.03), Next(0.06, 0.2), 0.008, i % 3 == 0 ? 0x86ad58 : i % 3 == 1 ? 0x5c9440 : 0x35602f, 4); } } break;
                case "Sakura": { Each((u, v) => Mix(u, v, v, L == 0 ? new[] { 0xf6ece0, 0xeef0ec, 0xcfe0e8 } : L == 1 ? new[] { 0x3a4a6a, 0x24305a } : new[] { 0xf2e2b8, 0xe9cf9a })); Disc(0.68, 0.66, 0.24, L == 1 ? 0xf6f0d0 : L == 2 ? 0xc8322a : 0xf2c8c0, 0); int br = 0x4a3028; double x0 = 0, y0 = 0.24; var tips = new List<double[]>(); for (int i = 1; i <= 7; i++) { double x = i / 7.0 * 0.92, y = 0.24 + 0.4 * Pow(i / 7.0, 0.8) + 0.05 * Sin(i * 2.3 + seed); Stroke(x0, y0, x, y, 0.06 * (1.2 - i / 8.0), br, 2); if (i > 1) { double s = i % 2 == 0 ? 1 : -1, ex = x + Next(0.05, 0.16), ey = y + s * Next(0.12, 0.26); Stroke(x, y, ex, ey, 0.02, br, 2); tips.Add(new[] { ex, ey }); tips.Add(new[] { (x + ex) / 2, (y + ey) / 2 }); } tips.Add(new[] { x, y }); x0 = x; y0 = y; } foreach (var q in tips) for (int j = 0; j < 2; j++) Flower(q[0] + Next(-0.05, 0.05), q[1] + Next(-0.06, 0.06), Next(0.045, 0.075), j == 0 ? 0xf0b0c0 : 0xf8d4dc, 0xc25576, 3); for (int i = 0; i < 9; i++) Dot((int)(Next() * w), (int)(Next() * 0.5 * h), 0xf0b0c0, 1); } break;
                case "Koi": { Each((u, v) => Mix(u, v, 0.5 + 0.3 * Sin(u * 7 + v * 5 + seed) * Sin(v * 9), 0x1c5a5c, 0x2f7a78, 0x4a9a90)); foreach (var q in new[] { new[] { 0.3, 0.7, 0.3 }, new[] { 0.72, 0.3, 0.26 } }) for (int i = 1; i < 4; i++) Ring(q[0], q[1], q[2] * i / 3, 0.004, 0x7fc0b4, 0); void Fish(double x, double y, double turn, int c1, int c2) { double len = 0.44 * S; for (double t = 0; t <= 1; t += 0.5 / len) { double bend = turn + Sin(t * 3.2) * 0.55, X = x * w - Cos(bend) * len * (t - 0.4), Y = y * h - Sin(bend) * len * (t - 0.4), r = len * (t < 0.72 ? 0.13 * Sqrt(Max(0, Sin(Min(1, t / 0.72 * 0.93 + 0.07) * PI))) + 0.012 : 0.03 + (t - 0.72) * 0.36); for (double s = -r; s <= r; s += 0.5) { double px2 = X - Sin(bend) * s, py2 = Y + Cos(bend) * s; bool patch = Sin(t * 13 + seed + c2 % 7) + Sin(s / len * 22 + t * 6) > 0.55; Dot((int)px2, (int)py2, t > 0.72 ? ((int)(s * 1.5) % 2 == 0 ? c1 : Tint(c1, 0.86)) : patch ? c2 : c1, 2); } if (Abs(t - 0.24) < 0.03) foreach (int s in new[] { -1, 1 }) for (double q = 0; q < len * 0.17; q += 0.5) Dot((int)(X - Sin(bend) * s * (r + q) - Cos(bend) * q * 0.6), (int)(Y + Cos(bend) * s * (r + q) - Sin(bend) * q * 0.6), Tint(c1, 0.86), 2); if (Abs(t - 0.07) < 0.5 / len) foreach (int s in new[] { -1, 1 }) Dot((int)(X - Sin(bend) * s * r * 0.7), (int)(Y + Cos(bend) * s * r * 0.7), 0x1c1a1a, 3); } } Fish(0.36, 0.62, 0.6, 0xf4f0e6, 0xd8482a); Fish(0.64, 0.38, 3.7, L == 0 ? 0xe9a83a : 0xf4f0e6, L == 0 ? 0xf4f0e6 : 0x26262a); foreach (var q in new[] { new[] { 0.86, 0.82, 0.12 }, new[] { 0.1, 0.16, 0.1 }, new[] { 0.95, 0.62, 0.07 } }) { Disc(q[0], q[1], q[2], 0x5c9440, 3); Stroke(q[0], q[1], q[0] + q[2] * 0.9 * S / w, q[1] + 0.02, 0.012, 0x35602f, 3); } Flower(0.84, 0.86, 0.06, 0xf0b0c0, 0xe9c03f, 4); } break;
                case "Ship": { double s = 0.27; Each((u, v) => Mix(u, v, (v - s) / (1 - s), L == 1 ? new[] { 0x8a90a0, 0x5a6478, 0x3a4258 } : new[] { 0xf6e6c4, 0xd9dcd0, 0x8fb8d0 })); for (int i = 0; i < 5; i++) { double x = Next(), y = Next(0.62, 0.95); int c = L == 1 ? 0x757d90 : 0xf6f4ea; Disc(x, y, 0.08, c, 0, 0.5); Disc(x + 0.08, y + 0.01, 0.06, c, 0, 0.5); } double k = S / w; Stamp("..........r............../..........4....r........./..........4....4.....r..../.......hhhhhh..4.....4..../......hhhhhhhhhhhhh..4..../......hhhhhhhhhhhhhhhhhhh./.......hhhhhh.hhhhhhhhhhhh/..........4..hhhhhhh.hhhhh/....hhhhhhhhhh.4..hhhhhhh./...hhhhhhhhhhhhhhhhh..4..../..hhhhhhhhhhhhhhhhhhhhhhhh./...hhhhhhhhhhhhhhhhhhhhhhhh/....hhhhhhhhhhhhhhhhhhhhh../..........4....4......4..../1.........4....4......411../11..11111111111111111111111/.1111y1y1y1y1y1y1y1y11111./..1111111111111111111111../...222222222222222222222...", 0.5, s - 0.07, Min(0.72, 0.82 * k), "14hr2y", new[] { 0x7a4a2c, 0x4a3020, 0xf2ead6, 0xb5342e, 0x4a2c1c, 0xe9c03f }, 3, seed % 2 == 0); Each((u, v) => { double t = s - 0.03 + 0.035 * Sin(u * 14 + seed); return v < t ? (v > t - 0.03 ? 0xd3e8ee : Mix(u, v, v / t + 0.2 * Sin(u * 24 + v * 40), 0x16344f, 0x24587a, 0x3f7f9c)) : -1; }, 4); for (int i = 0; i < 4; i++) Stamp("1...1/.1.1./..1..", Next(0.05, 0.95), Next(0.6, 0.9), 0.05, "1", new[] { 0x4a4a50 }, 1); } break;
                case "Balloons": { Each((u, v) => Mix(u, v, v, 0xf6e2c0, 0xcfe2ea, 0x7fb4dc)); Each((u, v) => { double t = 0.3 + 0.12 * Hill(u, 1.7, 1), t2 = 0.14 + 0.14 * Hill(u, 1.9, 4); return v < t2 ? Mix(u, v, v / t2, 0x3f7a3a, 0x6fa04e) : v < t ? Mix(u, v, (v - t2) / 0.2, 0x7fae6a, 0xa8c88a) : -1; }, 1); int[] c = { 0xb5342e, 0xe9c03f, 0x2f62a8, 0xf2efe8, 0x5c9440, 0xdb7a2b, 0x7a4b9a }; int n = 5; for (int i = 0; i < n; i++) { double r = i == 0 ? 0.19 : Next(0.06, 0.13), x = i == 0 ? 0.34 : 0.55 + (i % 2) * 0.24 + Next(-0.06, 0.06), y = i == 0 ? 0.62 : 0.45 + i * 0.1; int a = c[(i * 2 + seed) % 7], d = c[(i * 2 + seed + 3) % 7]; Each((u, v) => { double X = (u - x) * w / S / r, Y = (v - y) * h / S / r; bool ball = Y > -0.3 ? X * X + Y * Y < 1 : Y > -1.15 && Abs(X) < 0.95 + (Y + 0.3) * 0.75; if (ball) { double q = X / Sqrt(Max(0.05, 1 - Min(0.95, Y * Y * 0.7))); return (int)Floor((q + 1) * 2.5) % 2 == 0 ? a : d; } return Y > -1.75 && Y < -1.35 && Abs(X) < 0.24 ? 0x7a5232 : Y <= -1.1 && Y > -1.4 && (Abs(Abs(X) - 0.2) < 0.08) ? 0x4a3020 : -1; }, i == 0 ? 3 : 2); } for (int i = 0; i < 5; i++) Fir(Next(), Next(0.14, 0.26), Next(0.08, 0.14), 0x24402c, 0x35602f, 3); } break;
                case "Waterfall": { Each((u, v) => Mix(u, v, v, 0xd8ecd8, 0xc0dfe6, 0x8fc0dc)); Each((u, v) => { double t = 0.78 + 0.1 * Hill(u, 2, 1), q = Abs(u - 0.5) * w / S; return v < t && q > 0.13 + 0.03 * Sin(v * 22) ? Mix(u, v, 0.4 * Hill(u, 7, 2) + 0.5 * Hill(v, 6, 3), 0x3a4a3e, 0x5a6a58, 0x7a8a70) : -1; }, 2); Each((u, v) => { double q = (u - 0.5) * w / S; return v < 0.84 && v > 0.16 && Abs(q) < 0.15 ? ((int)(u * w) * 7 % 5 + (int)(v * h) / 5) % 3 == 0 ? 0xa9d3df : 0xf2f8fa : -1; }, 1); Each((u, v) => v < 0.18 ? Mix(u, v, v * 5 + 0.2 * Sin(u * 30), 0x1f5a6a, 0x4f9aa8, 0xa9d3df) : -1); for (int i = 0; i < 18; i++) Disc(0.5 + Next(-0.2, 0.2) * S / w, 0.17 + Next(-0.03, 0.05), 0.035, 0xf2f8fa, 2); for (int i = 0; i < 26; i++) { double x = Next(); if (Abs(x - 0.5) * w / S < 0.16) continue; Disc(x, Next(0.1, 0.95), Next(0.04, 0.09), i % 3 == 0 ? 0x5c9440 : i % 3 == 1 ? 0x35602f : 0x86ad58, 3); } Each((u, v) => { double a = (u - 0.5) * w / S, d = v * h / S * 0.9, r = Sqrt(a * a + d * d); return r > 0.42 && r < 0.5 && Abs(a) > 0.1 ? new[] { 0xd9605a, 0xe9a04a, 0xe9d45a, 0x6fb06a, 0x5f8fd0 }[Min(4, (int)((0.5 - r) / 0.016))] : -1; }, 0); } break;
                case "Moths": { Each((u, v) => Mix(u, v, 0.5 + 0.2 * Sin(u * 40) * Sin(v * 37), 0xe9dfc8, 0xf2ead6)); int nx = Max(1, (int)Round(w / Max(9.0, S / 2.2))), ny = Max(1, (int)Round(h / Max(8.0, S / 2.2))); int[] c = { 0x2f62a8, 0xdb7a2b, 0xb5342e, 0x5c9440, 0x7a4b9a, 0xe9c03f, 0x2f8f8c, 0xe59aa8 }; for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) { int a = c[(int)(Next() * 8)], d = c[(int)(Next() * 8)]; string s = Next() < 0.5 ? "1.....k.....1/111...k...111/1121..k..1211/11221.k.12211/.1112.k.2111./..1112k2111../..2211k1122../.22121k12122./.2211.k.1122./..22..k..22.." : ".11...k...11./1111..k..1111/12111.k.11121/11111.k.11111/.11112k21111./..1112k2111../.11122k22111./.121.2k2.121./.11...k...11./..1.......1.."; Stamp(s, (i + 0.5) / nx, (j + 0.18) / ny, 0.78 / nx, "12k", new[] { a, d, 0x26262a }, 2); } } break;
                default: { int[][] c = { new[] { 0xf6e6e0, 0xc8322a }, new[] { 0x24365f, 0xe59aa8 }, new[] { 0xe9c03f, 0xb5342e } }; var q = c[L]; Each((u, v) => { double X = (u - 0.5) * w / S * 2.5, Y = (v - 0.46) * h / S * 2.6; double a = X * X + Y * Y - 0.62; double f = a * a * a - X * X * Y * Y * Y; if (f < 0) return ((int)(X * 9 + 50) + (int)(Y * 9 + 50)) % 7 == 0 ? Tint(q[1], 1.2) : X + Y < -0.5 ? Tint(q[1], 0.85) : q[1]; return f < 0.05 ? Tint(q[1], 1.3) : ((int)(Sqrt(X * X + Y * Y) * 5) & 1) == 0 ? q[0] : Tint(q[0], 0.93); }); Each((u, v) => { double X = (u - 0.5) * w / S * 2.5, Y = (v - 0.46) * h / S * 2.6, a = X * X + Y * Y - 0.62; return -1; }); for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) if (px[x, y] == q[1] || px[x, y] == Tint(q[1], 1.2) || px[x, y] == Tint(q[1], 0.85)) up[x, y] = 2; } break;
            }
        }
        readonly List<double[]> lines = new List<double[]>();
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
    // ---- a list of things to choose from ----
    // A thing is one line: "Id|English|Русский|width depth main second metal|parts", the colours are six hex digits. In the parts 1 2 3 stand for the main
    // colour with its light and dark shade, 4 9 8 for the second one, 5 7 6 for the metal; the rest is told at Hand.
    static readonly string[] Paints = { "Auto|As it is|Как есть", "White|White|Белый", "Cream|Cream|Кремовый", "Silver|Light grey|Светло-серый", "Grey|Grey|Серый", "Graphite|Graphite|Графит", "Black|Black|Чёрный", "Red|Red|Красный", "Wine|Wine red|Бордовый", "Orange|Orange|Оранжевый", "Clay|Terracotta|Терракота", "Yellow|Yellow|Жёлтый", "Gold|Gold|Золотой", "Lime|Lime|Салатовый", "Green|Green|Зелёный", "Forest|Dark green|Тёмно-зелёный", "Teal|Teal|Бирюзовый", "Sky|Sky blue|Голубой", "Blue|Blue|Синий", "Navy|Navy|Тёмно-синий", "Violet|Violet|Фиолетовый", "Pink|Pink|Розовый", "Beige|Beige|Бежевый", "Pine|Pine|Сосна", "Oak|Oak|Дуб", "Walnut|Walnut|Орех", "Mahogany|Mahogany|Красное дерево", "Ebony|Ebony|Чёрное дерево", "Steel|Steel|Сталь", "Copper|Copper|Медь" };
    static readonly int[] PaintRgb = { 0xf2efe8, 0xe6d7b4, 0xc3c6ca, 0x8d9096, 0x484a50, 0x26262a, 0xb5342e, 0x6e2530, 0xdb7a2b, 0xb0603f, 0xe9c03f, 0xcf9f35, 0x94b85a, 0x5c9440, 0x35602f, 0x2f8f8c, 0x7fb2d0, 0x2f62a8, 0x24365f, 0x7a4b9a, 0xe59aa8, 0xc9b18a, 0xc99a62, 0x9a6a3f, 0x6a452b, 0x7d3f2a, 0x3a2c28, 0xaab1b9, 0xb06a43 };
    // ---- nothing hangs in the air by a hair ----
}
