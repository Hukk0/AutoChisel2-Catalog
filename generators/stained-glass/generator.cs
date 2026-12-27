using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class StainedGlassGenerator : IShapeGenerator
{
    public string Name => "Stained Glass";
    public string DisplayName => Lang.L("Stained glass windows", "Витражи и готические окна");
    public string Description => Lang.L(
        "Pictures of coloured glass in lead, in a Gothic, round or straight frame. The stone tracery is worked out by itself from the number of lights. Sizes are the opening in voxels, 16 per block.",
        "Картины из цветного стекла в свинце, в готической, круглой или прямой раме. Каменный узор переплёта складывается сам из числа створок. Размеры — проём в вокселях, 16 на блок.");

    static readonly string[] Shapes = { "Pointed|Pointed arch|Стрельчатая арка", "Round|Round arch|Полукруглая арка", "Rose|Round, a rose window|Круглое, «роза»", "Ogee|Oriental, onion-shaped|Восточное, луковкой", "Straight|Straight|Прямоугольное", "Tudor|Flat Tudor arch|Плоская тюдоровская арка" };
    static readonly string[] Pictures = {
        "Medallions|Medieval medallions|Средневековые медальоны", "Rose|Rose|Роза", "Iris|Irises|Ирисы", "Tree|Tree of life|Древо жизни", "Sunrise|Sunrise in the mountains|Рассвет в горах", "Night|Moonlit sea|Лунная ночь на море", "Ship|Sailing ship|Парусник",
        "Peacock|Peacock|Павлин", "Butterfly|Butterfly|Бабочка", "Koi|Koi and lotus|Карпы и лотос", "Grapes|Grapes|Виноград", "Arms|Coat of arms|Герб", "Diamonds|Diamond panes|Ромбики", "Prairie|Geometric, 1910s|Геометрический, 1910-е" };
    static readonly string[] Moods = { "Bright|Bright|Яркие", "Warm|Warm amber|Тёплые янтарные", "Cold|Cold blue|Холодные синие", "Pale|Pale|Бледные", "Grisaille|Grey and gold|Серые с золотом" };
    static readonly string[] Frames = { "Grey|Grey stone|Серый камень", "Sand|Sandstone|Песчаник", "White|White stone|Белый камень", "Dark|Dark stone|Тёмный камень", "Brick|Red brick|Красный кирпич", "Oak|Oak|Дуб", "Walnut|Dark wood|Тёмное дерево", "Iron|Black iron|Чёрное железо" };
    static readonly int[] FrameRgb = { 0x8f8c85, 0xc0a478, 0xd9d5ca, 0x4c4a4b, 0x95503d, 0x94693f, 0x513624, 0x33343a };
    static readonly string[] Surrounds = { "Moulding|Moulded frame|Рама с профилем", "Wall|Piece of wall|Кусок стены вокруг", "None|Glass only|Только стекло" };

    public ShapeParameter[] Parameters => new[] {
        Menu("picture", "Picture", "Рисунок", Pictures, 1), Menu("shape", "Shape", "Форма", Shapes), Slider("width", "Width of the opening, voxels", "Ширина проёма, вокс.", 32, 8, 256), Slider("height", "Height of the opening, voxels", "Высота проёма, вокс.", 48, 8, 400), Slider("lights", "Number of lights", "Число створок", 1, 1, 6),
        Slider("bar", "Thickness of the tracery, voxels", "Толщина переплёта, вокс.", 2, 1, 12), Slider("frame", "Width of the frame, voxels", "Ширина рамы, вокс.", 3, 1, 48), Slider("depth", "Depth, voxels", "Глубина, вокс.", 4, 1, 48), Menu("mood", "Glass", "Стекло", Moods), Menu("stone", "Frame material", "Материал рамы", Frames),
        Menu("around", "Around the window", "Вокруг окна", Surrounds), Check("border", "Coloured border along the edge", "Цветная кайма по краю", true), Check("lead", "Lead stands out", "Свинец выступает", false), Check("sill", "Sill", "Подоконник", true) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Window(new Args(p, Parameters)).Build();

    sealed class Window
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int W, H, D, shape, count; readonly double hw, m, u, T; double spring, R; readonly List<Func<double, double, double>> lights = new List<Func<double, double, double>>(); readonly int[,] id, col; int n; bool fine; readonly HashSet<int> keep = new HashSet<int>(); double lightHalf;
        const int Sky = 0, Deep = 1, White = 2, Gold = 3, Orange = 4, Red = 5, Pink = 6, Leaf = 7, Dark = 8, Water = 9, Sea = 10, Violet = 11, Lilac = 12, Brown = 13, Cream = 14, Night = 15, Grey = 16;
        static readonly int[] Glass = { 0x8fc1dd, 0x3f72b5, 0xf1f0e6, 0xf2c343, 0xe58a2e, 0xb8262b, 0xe08aa0, 0x6fa83e, 0x2f6d3a, 0x55a9b8, 0x24608c, 0x6b3f97, 0xb79ad2, 0x7d4f2c, 0xeedfae, 0x232f66, 0x9ba3a8 };
        public Window(Args a)
        {
            this.a = a; W = a["width"]; H = a["height"]; D = a["depth"]; shape = a["shape"]; if (shape == 2) W = H = Min(W, H) < 14 ? 14 : shape == 2 ? Max(Min(W, H), Max(W, H) * 3 / 4) : W; hw = W / 2.0; m = a["bar"]; u = W / 48.0; T = 2.0 * H / W; count = a["lights"]; id = new int[W, H]; col = new int[W, H];
        }

        // ---- shapes: how deep a point lies inside, negative outside ----
        static double Arch(double x, double y, double w, double s, double r) { x = Abs(x); double d = y < s ? w - x : r - Sqrt(Sq(x + r - w) + Sq(y - s)); return Min(d, y); }
        double Outer(double x, double y)
        {
            switch (shape)
            {
                case 2: return hw - Sqrt(x * x + Sq(y - hw));
                case 3: { double rise = H - spring, q = (y - spring) / rise, e = q <= 0 ? hw : q >= 1 ? 0 : hw * (0.5 + 0.5 * Cos(PI * q)) * (1 + 0.55 * q * (1 - q)); double sl = q <= 0 || q >= 1 ? 0 : hw * 0.5 * PI * Sin(PI * q) / rise; double d = (e - Abs(x)) / Sqrt(1 + sl * sl); if (q > 1) d = -Sqrt(x * x + Sq(y - H)); return Min(d, y); }
                case 4: return Min(Min(hw - Abs(x), y), H - y);
                case 5: { double r0 = hw * 0.36, rise = H - spring, s = spring; x = Abs(x); if (y < s) return Min(hw - x, y); double c = (rise - r0 * 0.75) / hw, line = (H - c * x - y) / Sqrt(1 + c * c); double arc = x > hw - r0 ? r0 - Sqrt(Sq(x - hw + r0) + Sq(y - s)) : 99999; return Min(Min(line, arc), y); }
                default: return Arch(x, y, hw, spring, R);
            }
        }

        void Tracery()
        {
            double rise = shape == 0 ? Min(hw * 1.7, H * 0.72) : shape == 3 ? Min(hw * 1.35, H * 0.7) : shape == 5 ? Min(hw * 0.62, H * 0.5) : Min(hw, H); spring = H - rise; R = shape == 1 ? hw : (hw * hw + rise * rise) / (2 * hw); int k = count;
            if (shape == 2) { Wheel(); return; }
            lightHalf = hw; if (k == 1 || W < 8 * k) { lights.Add(Outer); return; }
            double w = (hw - m * (k - 1) / 2.0) / k; lightHalf = w; double lr = w * 1.5, top = Sqrt(Max(0, lr * lr - Sq(lr - w)));
            for (int i = 0; i < k; i++)
            {
                double cx = (i - (k - 1) / 2.0) * (2 * w + m), high = H; for (double y = spring * 0.3; y < H; y += 0.5) if (Outer(Abs(cx) + w * 0.0, y + top) < m || Outer(Abs(cx) + w, y) < 0) { high = y; break; }
                double s = shape == 4 ? H - top - m : Min(high, k == 2 ? spring - w * 0.35 : spring + (k % 2 == 1 && i == k / 2 ? w * 0.5 : -w * 0.3)); s = Max(s, H * 0.2); double c0 = cx; lights.Add((x, y) => Arch(x - c0, y, w, s, lr));
            }
            Pack(spring * 0.6);
        }
        // Fill what is left in the head with circles, the biggest first; each gets as many foils as it can hold.
        void Pack(double from)
        {
            double step = Max(1, u);
            for (int round = 0; round < 7; round++)
            {
                double best = 0, bx = 0, by = 0; for (double y = from; y < H; y += step) for (double x = 0; x < hw; x += step) { double d = Outer(x, y); if (d <= best) continue; foreach (var l in lights) { d = Min(d, -l(x, y)); if (d <= best) break; } if (x > 0 && x < d + m / 2) d = 0; if (d > best) { best = d; bx = x; by = y; } }
                double r = best - m; if (r < Max(2.6, 2.2 * u)) return; foreach (int s in bx == 0 ? new[] { 1 } : new[] { 1, -1 }) { double cx = s * bx, cy = by; int f = r > 11 * u ? 6 : r > 6.5 * u ? 4 : r > 4 * u ? 3 : 0; lights.Add(Foil(cx, cy, r, f)); }
            }
        }
        static Func<double, double, double> Foil(double cx, double cy, double r, int f)
        {
            if (f == 0) return (x, y) => r - Sqrt(Sq(x - cx) + Sq(y - cy)); double q = r * (f == 3 ? 0.50 : f == 4 ? 0.47 : 0.36), c = r - q;
            return (x, y) => { double best = r * 0.52 - Sqrt(Sq(x - cx) + Sq(y - cy)); for (int i = 0; i < f; i++) { double t = PI / 2 + i * 2 * PI / f; best = Max(best, q - Sqrt(Sq(x - cx - Cos(t) * c) + Sq(y - cy - Sin(t) * c))); } return best; };
        }
        void Wheel()
        {
            int k = count == 1 ? 1 : count * 2 + 2; if (k == 1) { lights.Add(Outer); return; } double r0 = hw * 0.24, r1 = r0 + m, half = PI / k, rc = hw * 0.66, rad = rc * Sin(half) - m / 2; if (rad > hw * 0.2) { rad = hw * 0.2; } lights.Add(Foil(0, hw, r0, r0 > 6 ? 6 : 0));
            lights.Add((x, y) => { double q = Sqrt(x * x + Sq(y - hw)), t = Atan2(y - hw, x) - PI / 2; t -= Round(t / (2 * half)) * 2 * half; double ax = q * Sin(t), al = q * Cos(t); double d = al < rc ? Min(q * Sin(half) * 1.0 - m / 2 - Abs(ax) * Cos(half) - (q - al), q - r1) : rad - Sqrt(ax * ax + Sq(al - rc)); if (al < rc) d = Min(Min(rad, al * Tan(half) * 0.96 - m / 2) - Abs(ax), q - r1); return d; });
            double ro = hw * 0.86, small = Min(hw - m * 0.6 - ro, ro * Sin(half) - m / 2); for (int i = 0; i < k; i++) { double t = PI / 2 + half + i * 2 * half; double cx = Cos(t) * ro, cy = hw + Sin(t) * ro; double rr = small; foreach (var l in new[] { lights[1] }) rr = Min(rr, -l(cx, cy) - m * 0.6); if (rr > 1.6) lights.Add(Foil(cx, cy, rr, rr > 6 ? 3 : 0)); }
        }

        // ---- picture ----
        // x −1..1, y 0..T; a shape answers with P(colour, piece) or −1. Lead runs between different pieces.
        static int P(int colour, int piece = 0) => (piece & 0x3fff) * 32 + colour;
        void Put(double x0, double y0, double x1, double y1, Func<double, double, int> f)
        {
            n++; if (fine) keep.Add(n); int ax = Max(0, (int)((x0 + 1) * hw)), bx = Min(W, (int)Ceiling((x1 + 1) * hw)), ay = Max(0, (int)(y0 * hw)), by = Min(H, (int)Ceiling(y1 * hw));
            for (int px = ax; px < bx; px++) for (int py = ay; py < by; py++) { int k = f((px + 0.5) / hw - 1, (py + 0.5) / hw); if (k < 0) continue; id[px, py] = n * 0x4000 + (k >> 5); col[px, py] = k & 31; }
        }
        void All(Func<double, double, int> f) => Put(-1, 0, 1, T, f);
        void Disc(double cx, double cy, double r, int c) => Put(cx - r, cy - r, cx + r, cy + r, (x, y) => Sq(x - cx) + Sq(y - cy) < r * r ? P(c) : -1);
        void Oval(double cx, double cy, double rx, double ry, double turn, int c) { double co = Cos(turn), si = Sin(turn), e = Max(rx, ry); Put(cx - e, cy - e, cx + e, cy + e, (x, y) => { x -= cx; y -= cy; return Sq((x * co + y * si) / rx) + Sq((-x * si + y * co) / ry) < 1 ? P(c) : -1; }); }
        // leaf or petal from a point in a direction, halves of two colours
        void Petal(double cx, double cy, double turn, double len, double wide, int c, int c2 = -1, double tip = 1)
        {
            double co = Cos(turn), si = Sin(turn), e = len + wide; Put(cx - e, cy - e, cx + e, cy + e, (x, y) => { x -= cx; y -= cy; double t = (x * co + y * si) / len, s = -x * si + y * co; if (t <= 0 || t >= 1) return -1; double w = wide * Pow(Sin(PI * Pow(t, tip)), 0.8); return Abs(s) < w ? c2 >= 0 && s < 0 ? P(c2, 1) : P(c) : -1; });
        }
        static double[] Curve(double[] p, int each = 8)
        {
            int k = p.Length / 2; var r = new List<double>(); double X(int i, int o) => p[Max(0, Min(k - 1, i)) * 2 + o];
            for (int i = 0; i < k - 1; i++) for (int j = 0; j < each; j++) { double t = j / (double)each; for (int o = 0; o < 2; o++) { double a0 = X(i - 1, o), a1 = X(i, o), a2 = X(i + 1, o), a3 = X(i + 2, o); r.Add(0.5 * (2 * a1 + (a2 - a0) * t + (2 * a0 - 5 * a1 + 4 * a2 - a3) * t * t + (3 * a1 - a0 - 3 * a2 + a3) * t * t * t)); } }
            r.Add(X(k - 1, 0)); r.Add(X(k - 1, 1)); return r.ToArray();
        }
        void Stroke(double[] pts, double w0, double w1, int c, int pieces = 1, int c2 = -1, Func<double, double> shape = null)
        {
            var q = Curve(pts); int k = q.Length / 2; double x0 = 9, y0 = 99, x1 = -9, y1 = -9, e = Max(w0, w1); for (int i = 0; i < k; i++) { x0 = Min(x0, q[i * 2]); x1 = Max(x1, q[i * 2]); y0 = Min(y0, q[i * 2 + 1]); y1 = Max(y1, q[i * 2 + 1]); }
            Put(x0 - e, y0 - e, x1 + e, y1 + e, (x, y) =>
            {
                double best = 9, at = 0; for (int i = 0; i < k - 1; i++) { double dx = q[i * 2 + 2] - q[i * 2], dy = q[i * 2 + 3] - q[i * 2 + 1], l = dx * dx + dy * dy + 1e-9, t = Max(0, Min(1, ((x - q[i * 2]) * dx + (y - q[i * 2 + 1]) * dy) / l)), d = Sqrt(Sq(x - q[i * 2] - t * dx) + Sq(y - q[i * 2 + 1] - t * dy)) / Max(0.001, shape != null ? shape((i + t) / (k - 1)) : w0 + (w1 - w0) * (i + t) / (k - 1)); if (d < best) { best = d; at = (i + t) / (k - 1); } }
                int pc = (int)Min(pieces - 1, at * pieces); return best < 1 ? P(c2 >= 0 && pc % 2 == 1 ? c2 : c, pc) : -1;
            });
        }
        static int Cell(double x, double y) => ((int)Floor(x) + 60) * 120 + (int)Floor(y) + 60;
        void Quarry(double k, params int[] c) => All((x, y) => { int i = (int)Floor(x * k + y * k * 0.62), j = (int)Floor(x * k - y * k * 0.62); return P(c[(int)(Hash(i, j, 4) * c.Length * 0.999)], Cell(i + 0.5, j + 0.5)); });
        void Rays(double cx, double cy, int k, double ring, params int[] c) => All((x, y) => { double q = Sqrt(Sq(x - cx) + Sq(y - cy)), t = Atan2(y - cy, x - cx) / (2 * PI) * k; int r = (int)(q / ring), s = (int)Floor(t + (r & 1) * 0.5); s = (s % k + k) % k; return P(c[(s + r) % c.Length], r * 100 + s); });
        void Hills(double y0, double high, double k, double shift, int c, int c2, double cut = 0.55) => Put(-1, 0, 1, y0 + high * 1.2, (x, y) => { double e = y0 + high * Sin(x * k + shift) * 0.5; return y > e ? -1 : P(((int)Floor(x / cut + 9 + y) & 1) == 0 ? c : c2, (int)Floor(x / cut + 9 + y * 0.6)); });
        void Waves(double top, int rows, params int[] c) => Put(-1, 0, 1, top + 0.1, (x, y) => { double h = top / rows; for (int i = 0; i < rows; i++) { double e = (i + 1) * h - Abs(Sin(x * 4.4 + i * 1.7)) * h * 0.42; if (y < e) { int s = (int)Floor((x * 4.4 + i * 1.7) / PI + 20); return P(c[(rows - i + s) % c.Length], i * 64 + s); } } return -1; });

        void Paint()
        {
            double C = T / 2, s = Min(1, T / 2.3);
            switch (a["picture"])
            {
                case 0: Medallions(); break;
                case 1: // a rose on a long stem
                    {
                        Quarry(3.1, Sky, Sky, Cream); double cy = Max(T - 1.15 * s, T * 0.6), r = 0.62 * s; Stroke(new[] { 0.04, 0, 0.12, cy * 0.35, -0.08, cy * 0.7, 0, cy }, 0.05, 0.045, Dark); foreach (var (h, d, l) in new[] { (0.16, 1, 0.62), (0.34, -1, 0.66), (0.55, 1, 0.55) }) if (cy > 0.9) Petal(0.02, cy * h, PI / 2 - d * 0.95, l * s, 0.17 * s, Leaf, Dark);
                        foreach (var (h, d) in new[] { (0.46, -1), (0.66, 1) }) if (cy > 1.5) { double ex = d * 0.62 * s, ey = cy * h + 0.42 * s; Stroke(new[] { 0.0, cy * h - 0.1, ex * 0.7, cy * h + 0.1, ex, ey }, 0.035, 0.035, Dark); Petal(ex, ey - 0.04, PI / 2, 0.36 * s, 0.13 * s, Red, Pink); Petal(ex, ey - 0.06, PI / 2 + 0.5 * d, 0.2 * s, 0.06 * s, Leaf); }
                        foreach (int d in new[] { -1, 1, 0 }) Petal(d * 0.2, cy - r * 0.55, -PI / 2 + d * 0.9, 0.42 * s, 0.1 * s, Leaf, Dark);
                        Put(-1, cy - r * 1.2, 1, cy + r * 1.2, (x, y) => { y -= cy; double q = Sqrt(x * x + y * y) / r, t = Atan2(y, x) + PI; int ring = q < 0.2 ? 0 : q < 0.48 ? 1 : q < 0.76 ? 2 : 3; int k = new[] { 1, 3, 5, 6 }[ring]; double tt = t + q * 1.1 + ring * 0.7; tt = (tt / (2 * PI) * k); int sec = ((int)Floor(tt) % k + k) % k; double edge = 1.0 + 0.10 * Cos((tt - Floor(tt) - 0.5) * PI * 1.6) - 0.06; if (q > edge) return -1; return P(ring == 0 ? Red : ring == 1 ? (sec == 1 ? Red : Red) : ring == 2 ? sec % 2 == 0 ? Red : Pink : Pink, ring * 16 + sec); });
                        break;
                    }
                case 2: // irises
                    {
                        Quarry(2.6, Cream, Cream, Sky, White); Hills(0.16, 0.08, 4, 1, Dark, Leaf); foreach (var (x0, x1, h) in new[] { (-0.55, -0.92, 0.42), (-0.32, -0.55, 0.66), (0.0, 0.26, 0.56), (0.34, 0.60, 0.62), (0.6, 0.95, 0.40), (0.2, -0.16, 0.42) }) Stroke(new[] { x0, 0, x0 * 0.9 + x1 * 0.1, T * h * 0.55, x1, T * h }, 0.085, 0.012, x0 < 0.1 ? Leaf : Dark);
                        foreach (var (x, y, k) in new[] { (-0.46, 0.56, 0.86), (0.48, 0.49, 0.86), (0.02, 0.77, 1.05) }) { double cy = Min(T * y, T - 0.62 * s), q = k * s; Stroke(new[] { x * 0.5, 0, x * 0.8, cy * 0.5, x, cy }, 0.035, 0.035, Dark); foreach (int d in new[] { -1, 1 }) { Petal(x, cy, PI / 2 + d * 0.55, 0.50 * q, 0.15 * q, Violet, Lilac); Petal(x, cy + 0.02, -PI / 2 + d * 1.15, 0.52 * q, 0.15 * q, d < 0 ? Lilac : Violet, d < 0 ? Violet : Lilac); } Petal(x, cy, PI / 2, 0.52 * q, 0.13 * q, Lilac); Petal(x, cy + 0.03, -PI / 2, 0.56 * q, 0.17 * q, Violet, Violet, 1.25); Petal(x, cy + 0.02, -PI / 2, 0.27 * q, 0.055 * q, Gold); }
                        break;
                    }
                case 3: // tree of life
                    {
                        double cy = Max(T - 1.0, T * 0.62), r = 0.86 * s; Rays(0, cy, 16, 0.5, Sky, Cream, Sky, White); Hills(T * 0.16, 0.16, 2.6, 0.4, Leaf, Dark, 0.5); Hills(T * 0.09, 0.12, 3.4, 2.4, Dark, Leaf, 0.42);
                        Put(-1, cy - 1, 1, cy + 1, (x, y) => { y -= cy; double q = Sqrt(x * x + y * y) / r, t = (Atan2(y, x) + PI) / (2 * PI); int ring = (int)(q * 4.6), k = 5 + ring * 5; double tt = t * k + (ring & 1) * 0.5; int sec = (int)tt % k; if (q > 0.98 + 0.05 * Cos((tt - Floor(tt) - 0.5) * 2 * PI)) return -1; double e = Hash(ring, sec, 7); return P(e < 0.42 ? Leaf : e < 0.72 ? Dark : e < 0.9 ? Gold : Orange, ring * 40 + sec); });
                        Stroke(new[] { 0.0, 0, 0.06, cy * 0.35, -0.03, cy * 0.7, 0, cy - 0.1 }, 0.17, 0.085, Brown, 3); foreach (int d in new[] { -1, 1 }) { Stroke(new[] { d * 0.42, 0.0, d * 0.2, cy * 0.05, d * 0.05, cy * 0.28 }, 0.03, 0.10, Brown); Stroke(new[] { 0.0, cy - 0.55 * s, d * 0.24, cy - 0.28 * s, d * 0.55 * s, cy - 0.16 * s, d * 0.70 * s, cy + 0.06 * s, d * 0.56 * s, cy + 0.18 * s, d * 0.44 * s, cy + 0.06 * s }, 0.075, 0.03, Brown); Stroke(new[] { 0.0, cy - 0.2 * s, d * 0.16, cy + 0.12 * s, d * 0.40 * s, cy + 0.42 * s, d * 0.24 * s, cy + 0.60 * s, d * 0.14 * s, cy + 0.44 * s }, 0.065, 0.028, Brown); }
                        foreach (var (x, y) in new[] { (-0.62, -0.42), (0.6, -0.44), (0.0, 0.70), (-0.3, 0.08), (0.32, 0.1) }) Disc(x * s, cy + y * s, 0.075, Red); break;
                    }
                case 4: // sunrise
                    {
                        double y0 = T * 0.44; Rays(0, y0, 22, 0.62, Cream, Sky, Gold, Sky); Disc(0, y0 + 0.05, 0.44 * s, Orange); Disc(0, y0 + 0.05, 0.32 * s, Gold);
                        double Peak(double x, double c, double h, double w) => h - Abs(x - c) * w; Put(-1, 0, 1, T, (x, y) => { double e = Max(Max(Peak(x, -0.62, T * 0.62, 1.5), Peak(x, 0.70, T * 0.57, 1.4)), Peak(x, 0.12, T * 0.44, 1.1)); if (y > e) return -1; double c = Peak(x, -0.62, T * 0.62, 1.5) >= e ? -0.62 : Peak(x, 0.70, T * 0.57, 1.4) >= e ? 0.7 : 0.12; bool snow = y > e - 0.0 && false || y > (c < 0 ? T * 0.62 : c > 0.5 ? T * 0.57 : 9) - 0.40 + 0.10 * Cos((x - c) * 22); return snow ? P(x < c ? White : Sky, c < 0 ? x < c ? 1 : 2 : x < c ? 3 : 4) : P(x < c ? Lilac : Deep, c < 0 ? x < c ? 5 : 6 : c > 0.5 ? x < c ? 7 : 8 : x < c ? 9 : 10); });
                        Hills(T * 0.27, 0.2, 2.6, 0.6, Dark, Leaf); Hills(T * 0.19, 0.18, 2.2, 2.9, Leaf, Dark, 0.7); Put(-1, 0, 1, T * 0.25, (x, y) => { double t = y / (T * 0.25), c = 0.42 * Sin(t * 5.2 + 0.4) * (1 - t * 0.55), w = 0.34 * (1 - t) + 0.05; return Abs(x - c) < w ? P(((int)(t * 5) & 1) == 0 ? Water : Sky, (int)(t * 5)) : -1; });
                        foreach (var (x, y, h) in new[] { (-0.80, 0.10, 0.62), (0.84, 0.08, 0.66), (0.6, 0.16, 0.44) }) for (int i = 2; i >= 0; i--) { double by = T * y + i * h * 0.24, ww = 0.19 - i * 0.045, bh = h * 0.45; Put(x - ww, by, x + ww, by + bh, (px, py) => Abs(px - x) < ww * (1 - (py - by) / bh) ? P(Dark) : -1); }
                        break;
                    }
                case 5: // night sea
                    {
                        double mx = 0.34, my = T * 0.72; All((x, y) => { double q = Sqrt(Sq(x - mx) + Sq(y - my)), t = Atan2(y - my, x - mx) / (2 * PI) * 9 + q * 1.6; int r = (int)(q / 0.24), k = (int)Floor(t + r * 0.37 + 40); return P(r <= 1 ? Lilac : r == 2 ? Deep : (r + k) % 3 == 0 ? Violet : (r + k) % 3 == 1 ? Night : Deep, r * 60 + k % 9); }); Disc(mx, my, 0.33 * s, Gold); Disc(mx + 0.13 * s, my + 0.07 * s, 0.27 * s, Lilac); Disc(mx, my, 0.001, Gold);
                        foreach (var (x, y, r) in new[] { (-0.62, 0.86, 0.13), (-0.32, 0.66, 0.10), (0.78, 0.92, 0.09), (-0.78, 0.60, 0.08), (-0.12, 0.90, 0.09) }) Put(x - r, T * y - r, x + r, T * y + r, (px, py) => Pow(Abs(px - x) / r, 0.62) + Pow(Abs(py - T * y) / r, 0.62) < 1 ? P(White) : -1);
                        Put(-1, 0, 1, T * 0.4, (x, y) => { double h = T * 0.34 - 0.0; return y < h && x < -0.1 && y < h - Sq(Max(0, x + 0.62)) * 2.6 - Sq(Min(0, x + 0.75)) * 1 ? P(Brown, (int)Floor(x * 3 + y * 2 + 9)) : -1; }); double lx = -0.62, ly = T * 0.31, lh = T * 0.24; Put(lx - 0.2, ly, lx + 0.2, ly + lh, (x, y) => { double t = (y - ly) / lh; return Abs(x - lx) < 0.13 - 0.05 * t ? P((int)(t * 5) % 2 == 0 ? White : Red, (int)(t * 5)) : -1; }); Put(lx - 0.1, ly + lh, lx + 0.1, ly + lh + 0.13, (x, y) => P(Gold)); Put(lx - 0.15, ly + lh + 0.13, lx + 0.15, ly + lh + 0.26, (x, y) => Abs(x - lx) < 0.15 * (1 - (y - ly - lh - 0.13) / 0.13) ? P(Red) : -1);
                        Waves(T * 0.27, 5, Sea, Water, Deep, Water); break;
                    }
                case 6: // ship under sail
                    {
                        All((x, y) => { int r = (int)Floor(y * 2.6 + 0.22 * Sin(x * 3.2)), k = (int)Floor(x * 1.3 + (r & 1) * 0.5 + 9); return P(new[] { Sky, White, Sky, Cream, Sky }[(r * 2 + k) % 5], r * 20 + k); }); double w0 = T * 0.22, k0 = s; Disc(-0.58, T * 0.80, 0.24, Gold);
                        foreach (var (x, h) in new[] { (-0.42, 1.10), (0.06, 1.42), (0.50, 1.02) }) Stroke(new[] { x * k0, w0 + 0.2, x * k0, w0 + (0.35 + h) * k0 }, 0.025, 0.02, Brown);
                        foreach (var (x, y, w, h) in new[] { (-0.42, 0.52, 0.25, 0.42), (-0.42, 0.98, 0.18, 0.32), (0.06, 0.52, 0.27, 0.50), (0.06, 1.06, 0.22, 0.36), (0.06, 1.46, 0.14, 0.22), (0.50, 0.52, 0.22, 0.38), (0.50, 0.94, 0.16, 0.28) }) { double cx = x * k0, by = w0 + y * k0, sh = h * k0, sw = w * k0; Put(cx - sw * 1.4, by, cx + sw * 1.4, by + sh, (px, py) => { double t = (py - by) / sh, bulge = 0.09 * Sin(PI * t); double l = cx - sw * (1 - 0.14 * t) - bulge * 0.4, r = cx + sw * (1 - 0.14 * t) + bulge; return px > l && px < r && t > 0.08 * Sin((px - cx) / sw * 1.5 + 1.6) ? P(x == 0.06 && y == 0.52 ? Red : x == 0.06 ? White : Cream, px < cx + 0.06 ? 0 : 1) : -1; }); }
                        Put(-1, w0 - 0.1, 1, w0 + 0.52, (x, y) => { double t = (x / k0 + 0.80) / 1.62; if (t < 0 || t > 1) return -1; double top = w0 + (0.36 + 0.36 * Sq(t - 0.45) * 2.0) * k0, low = w0 - 0.1 + 0.16 * Sq(t * 2 - 1) * (t < 0.5 ? 1.4 : 2.4); if (y > top || y < low) return -1; double b = top - y; return P(b < 0.07 ? Gold : b < 0.16 ? Red : Brown, b < 0.07 ? 1 : b < 0.16 ? 2 : 3 + (int)(t * 4)); }); foreach (var x in new[] { -0.42, 0.06, 0.50 }) { double fy = w0 + (0.35 + (x == -0.42 ? 1.10 : x == 0.06 ? 1.42 : 1.02)) * k0; Put(x * k0, fy - 0.12, x * k0 + 0.2, fy, (px, py) => Abs(py - fy + 0.06) < 0.06 * (1 - (px - x * k0) / 0.2) ? P(Red) : -1); }
                        Waves(w0 + 0.02, 4, Sea, Water, Deep, Water); break;
                    }
                case 7: // peacock
                    {
                        double cy = T * 0.56, k = s; Quarry(2.2, Cream, White, Sky, Cream); Stroke(new[] { -1.0, cy - 0.12, -0.4, cy - 0.20, 0.3, cy - 0.12, 1.0, cy - 0.22 }, 0.06, 0.045, Brown, 3);
                        Put(-1, 0, 1, cy + 0.1, (x, y) => { double t = (cy + 0.1 - y) / (cy + 0.1), w = 0.16 + 0.80 * Pow(t, 0.7); if (Abs(x) > w || t > 0.985 + 0.02 * Cos(x * 9)) return -1; int q = (int)Floor(x / w * 2 + 10); return P(q % 2 == 0 ? Leaf : Dark, q); });
                        foreach (var (ex, et) in new[] { (0.0, 0.32), (-0.58, 0.55), (0.58, 0.55), (0.0, 0.62), (-0.70, 0.82), (0.70, 0.82), (-0.02, 0.90) }) { double yy = cy * (1 - et), w = 0.16 + 0.80 * Pow(et, 0.7), xx = ex * w, e = (0.15 + 0.07 * et) * k; Oval(xx, yy, e, e * 1.2, 0, Gold); Oval(xx, yy - e * 0.12, e * 0.58, e * 0.70, 0, et > 0.7 ? Deep : Sea); }
                        Stroke(new[] { 0.04, cy - 0.26 * k, -0.02, cy + 0.10 * k, 0.14 * k, cy + 0.42 * k, 0.05 * k, cy + 0.72 * k }, 0, 0, Deep, 1, -1, q => (0.27 - 0.17 * Min(1, q * 1.25)) * k); Petal(-0.22 * k, cy + 0.16 * k, -PI / 2 + 0.22, 0.62 * k, 0.15 * k, Water, Sea); double hx = 0.06 * k, hy = cy + 0.78 * k; Disc(hx, hy, 0.135 * k, Deep); Put(hx + 0.10 * k, hy - 0.10 * k, hx + 0.36 * k, hy + 0.08 * k, (x, y) => Abs(y - hy + 0.01) < 0.085 * k * (1 - (x - hx - 0.10 * k) / (0.26 * k)) ? P(Gold) : -1); fine = true; Disc(hx + 0.05 * k, hy + 0.03 * k, 0.035 * k, White); fine = false;
                        foreach (double d in new[] { -0.55, 0.0, 0.55 }) { double ex = hx - Sin(d + 0.1) * 0.36 * k, ey = hy + Cos(d + 0.1) * 0.36 * k; fine = true; Stroke(new[] { hx - Sin(d) * 0.13 * k, hy + Cos(d) * 0.13 * k, ex, ey }, 0.022, 0.022, Dark); fine = false; Disc(ex, ey, 0.085 * k, Water); } break;
                    }
                case 8: // butterfly
                    {
                        double cy = T * 0.54, k = 1.0 * s; Rays(0, cy, 12, 0.7, Sky, White, Sky, Cream); foreach (int d in new[] { -1, 1 })
                        {
                            void Wing(Func<double, double, bool> f, double x0, double y0, double x1, double y1, Func<double, double, int> c) => Put(Min(d * x0, d * x1), cy + y0, Max(d * x0, d * x1), cy + y1, (x, y) => f(x * d / k, (y - cy) / k) ? c(x * d / k, (y - cy) / k) : -1);
                            bool Low(double x, double y) => Sq((x - 0.36) / 0.36 + (y + 0.36) * 0.35) + Sq((y + 0.38) / 0.46) < 1 && x > 0.02; Wing(Low, 0, -1 * k, 0.95 * k, 0.2 * k, (x, y) => { double q = Sqrt(Sq((x - 0.36) / 0.36 + (y + 0.36) * 0.35) + Sq((y + 0.38) / 0.46)), t = Atan2(y + 0.05, x) * 4; return q > 0.80 ? P(Night, 1) : q > 0.5 ? P(Deep, 10 + (int)Floor(-t)) : P(Water, 20); }); Oval(d * 0.42 * k, cy - 0.44 * k, 0.10 * k, 0.12 * k, 0, Gold);
                            bool Up(double x, double y) { double t = Atan2(y, x), q = Sqrt(x * x + y * y); return x > 0.02 && t > -0.12 && t < 1.32 && q < 0.96 - 0.55 * Pow(Abs(t - 0.72), 1.7) * 1.2; } Wing(Up, 0, -0.2 * k, 1 * k, 1 * k, (x, y) => { double t = Atan2(y, x), q = Sqrt(x * x + y * y) / (0.96 - 0.55 * Pow(Abs(t - 0.72), 1.7) * 1.2); int v = (int)((t + 0.12) / 0.36); return q > 0.86 ? P(Night, 1) : q > 0.62 ? P(v % 2 == 0 ? Orange : Red, 10 + v) : q > 0.28 ? P(v % 2 == 0 ? Gold : Orange, 20 + v) : P(Red, 30); }); foreach (var (t, q) in new[] { (0.18, 0.80), (0.62, 0.90), (1.02, 0.84) }) Disc(d * Cos(t) * q * k * 0.94, cy + Sin(t) * q * k * 0.94, 0.045, White);
                            Stroke(new[] { 0.0, cy + 0.36 * k, d * 0.10, cy + 0.62 * k, d * 0.24, cy + 0.80 * k }, 0.018, 0.018, Night); Disc(d * 0.25, cy + 0.82 * k, 0.045, Gold);
                        }
                        Oval(0, cy - 0.18 * k, 0.062, 0.46 * k, 0, Brown); Disc(0, cy + 0.34 * k, 0.085, Brown); if (T > 2.6) { double fy = T * 0.13; foreach (int d in new[] { -1, 1 }) { Stroke(new[] { d * 0.46, 0.0, d * 0.5, fy }, 0.05, 0.05, Dark); Petal(d * 0.46, fy * 0.3, d > 0 ? 0.5 : PI - 0.5, 0.40, 0.13, Leaf); Petal(d * 0.46, fy * 0.3, d > 0 ? PI - 0.7 : 0.7, 0.40, 0.13, Leaf); for (int i = 0; i < 5; i++) Petal(d * 0.5, fy, PI / 2 + i * 2 * PI / 5, 0.32, 0.12, d > 0 ? Pink : Red); Disc(d * 0.5, fy, 0.10, Gold); } } break;
                    }
                case 9: // two koi
                    {
                        double cy = C, k = Min(1, T / 2.7); All((x, y) => { double q = Sqrt(x * x + Sq(y - cy)), t = Atan2(y - cy, x) / (2 * PI) * 6 + q * 1.0; int r = (int)(q / 0.36), i = (int)Floor(t + r * 0.4 + 40); return P(new[] { Water, Deep, Sky, Water, Sea }[(r + i * 2) % 5], r * 40 + i % 6); });
                        foreach (int d in new[] { -1, 1 })
                        {
                            double X(double x) => d * x * k; double Y(double y) => cy + d * y * k; double Dir(double t) => d > 0 ? t : t + PI; int b = White, sp = d > 0 ? Orange : Red; double body(double q) => (q < 0.30 ? 0.17 + 0.11 * Sin(q / 0.30 * PI / 2) : 0.28 - 0.21 * (q - 0.30) / 0.70) * k;
                            Petal(X(-0.42), Y(0.14), Dir(PI * 1.02), 0.46 * k, 0.12 * k, sp); Petal(X(-0.42), Y(0.16), Dir(PI * 1.42), 0.50 * k, 0.13 * k, sp); Petal(X(0.44), Y(0.74), Dir(-0.35), 0.42 * k, 0.12 * k, sp); Petal(X(0.10), Y(0.96), Dir(2.5), 0.40 * k, 0.12 * k, sp);
                            Stroke(new[] { X(0.28), Y(1.28), X(0.40), Y(1.02), X(0.32), Y(0.62), X(0.02), Y(0.32), X(-0.44), Y(0.14) }, 0, 0, b, 5, sp, body); fine = true; foreach (double e in new[] { -0.14, 0.12 }) Disc(X(0.32 + e), Y(1.17 + e * 0.5), 0.04, Night); fine = false;
                        }
                        break;
                    }
                case 10: // grapes
                    {
                        Quarry(2.7, Cream, Sky, White, Cream); double top = T - 0.55; Stroke(new[] { -0.95, T * 0.30, -0.80, T * 0.62, -0.72, top, 0.0, top + 0.16, 0.62, top - 0.05, 1.0, top + 0.1 }, 0.055, 0.045, Brown, 4); Stroke(new[] { -0.74, T * 0.70, -0.5, T * 0.64, -0.36, T * 0.70, -0.22, T * 0.62 }, 0.022, 0.018, Leaf); Stroke(new[] { 0.62, top, 0.85, top - 0.4, 0.70, top - 0.7, 0.88, top - 0.9 }, 0.022, 0.018, Leaf);
                        void Vine(double x, double y, double t, double q) { for (int i = -2; i <= 2; i++) Petal(x, y, t + i * 0.72, (0.46 - Abs(i) * 0.07) * q, 0.15 * q, i % 2 == 0 ? Leaf : Dark, i % 2 == 0 ? Dark : Leaf); } Vine(-0.62, top - 0.12, -PI * 0.35, 0.9 * s); Vine(0.70, top + 0.1, -PI * 0.78, 0.9 * s); Vine(-0.72, T * 0.38, PI * 0.15, 0.8 * s); Vine(0.05, top + 0.22, PI * 0.5, 0.75 * s);
                        void Bunch(double x, double y, int rows, double r, int c1, int c2) { Stroke(new[] { x, y + r * 3.2, x, y }, 0.025, 0.02, Brown); for (int i = 0; i < rows; i++) { int k = i == 0 ? rows - 2 : Max(1, rows - i); for (int j = 0; j < k; j++) Disc(x + (j - (k - 1) / 2.0) * r * 1.86, y - i * r * 1.66, r, (i * 3 + j) % 3 == 0 ? c2 : c1); } } double gr = Min(0.125 * s, T * 0.05); Bunch(0.10, Min(top - 0.35, T * 0.74), 5, gr, Violet, Lilac); if (T > 2.4) { Bunch(0.60, T * 0.42, 5, gr * 0.92, Violet, Lilac); Bunch(-0.30, T * 0.33, 5, gr * 0.88, Red, Violet); }
                        break;
                    }
                case 11: Arms(); break;
                case 12: { Quarry(3.4, Cream, White, Cream, Sky, Cream, Leaf); if (T > 1.4) { Disc(0, C, 0.46 * s, Red); Disc(0, C, 0.38 * s, Gold); for (int i = 0; i < 8; i++) Petal(0, C, i * PI / 4 + PI / 8, 0.36 * s, 0.09 * s, i % 2 == 0 ? Deep : Red); Disc(0, C, 0.09 * s, White); } break; }
                default: Prairie(); break;
            }
        }

        void Medallions()
        {
            if (shape == 2)
            {
                double r0 = 0.24; Put(-1, 0, 1, T, (x, y) => { double q = Sqrt(x * x + Sq(y - 1)), t = Atan2(y - 1, x) - PI / 2; int k = count == 1 ? 12 : count * 2 + 2; double half = PI / k, s = t / (2 * half); int i = (int)Round(s); double f = (s - i) * 2; i = (i % k + k) % k; int c = i % 2; int ring = q < r0 * 0.45 ? 0 : q < r0 ? 1 : q < 0.42 ? 2 : q < 0.56 ? 3 : q < 0.80 ? 4 : 5; if (ring == 0) return P(Gold); if (ring == 1) { int j = (int)Floor((t + PI) / (PI / 3)); return P(j % 2 == 0 ? Red : Deep, 1 + j); } if (ring == 5) { int o = (int)Floor(s); return P((o & 1) == 0 ? Deep : Red, 900 + (o % k + k) % k); } if (ring == 3) return P(c == 0 ? Gold : White, 100 + i); if (ring == 4) { double dq = Sqrt(Sq((q - 0.66) / 0.12) + Sq(f * 0.8 / 0.55)); if (dq < 0.62) return P(c == 0 ? White : Gold, 300 + i); return P(c == 0 ? Red : Deep, 400 + i * 2 + (f > 0 ? 1 : 0)); } return P(c == 0 ? Deep : Red, 200 + i * 2 + (f > 0 ? 1 : 0)); }); return;
            }
            // diaper of blue and red diamonds, medallions one above another
            All((x, y) => { double k = Min(4.2, hw / 6); int i = (int)Floor(x * k + y * k * 0.8 + 40), j = (int)Floor(x * k - y * k * 0.8 + 40); return P((i + j & 1) == 0 ? Deep : (i & 3) == 0 ? Red : Night, Cell(i - 40, j - 40)); });
            int cols = shape == 4 || count > 2 ? Max(1, count) : count == 2 ? 2 : 1; double w = 1.0 / cols, r = w * 0.84; int rows = Max(1, (int)((shape == 4 ? T : T * 0.86) / (w * 2.05))); double step = (shape == 4 ? T : T * 0.9) / rows;
            for (int c = 0; c < cols; c++) for (int i = 0; i <= rows; i++)
                {
                    double cx = -1 + w + c * 2 * w, cy = (i + 0.5) * step; if (cy > T) continue; int kind = (i + c) % 3; int back = kind == 0 ? Red : kind == 1 ? Deep : Leaf, k = i * 10 + c; if (r * hw < 15) { Disc(cx, cy, r, kind == 1 ? Gold : White); Disc(cx, cy, r - 3.0 / hw, back); double q0 = r - 4.2 / hw; if (kind == 1) { Disc(cx, cy, q0 * 0.72, Orange); Disc(cx, cy, q0 * 0.36, White); } else Put(cx - r, cy - r, cx + r, cy + r, (x, y) => { double dx = Abs(x - cx) / q0, dy = Abs(y - cy) / q0; return kind == 0 ? (dx < 0.24 && dy < 0.86 || dy < 0.24 && dx < 0.86 ? P(Gold) : -1) : dx + dy < 0.92 ? P(White) : -1; }); if (kind == 2) Disc(cx, cy, q0 * 0.32, Red); continue; }
                    Put(cx - r, cy - r, cx + r, cy + r, (x, y) => { double q = Sqrt(Sq(x - cx) + Sq(y - cy)) / r, t = Atan2(y - cy, x - cx); if (q > 1) return -1; if (q > 0.86) return P(White, 1 + (int)((t + PI) / PI * 6)); if (q > 0.74) return P(Gold, 20 + (int)((t + PI) / PI * 4)); double f = (t + PI) / (PI / 2); return P(back, 40 + (int)(f + 0.5) % 4); });
                    if (kind == 0) { for (int j = 0; j < 4; j++) Petal(cx, cy, j * PI / 2 + PI / 4, r * 0.66, r * 0.17, Leaf, Dark); for (int j = 0; j < 4; j++) Petal(cx, cy, j * PI / 2, r * 0.70, r * 0.22, White, Gold); Disc(cx, cy, r * 0.17, Red); }
                    else if (kind == 1) { for (int j = 0; j < 8; j++) Petal(cx, cy, j * PI / 4 + PI / 8, r * 0.70, r * 0.15, j % 2 == 0 ? Gold : Orange, j % 2 == 0 ? Orange : Red); Disc(cx, cy, r * 0.24, White); Disc(cx, cy, r * 0.12, Red); }
                    else Lily(cx, cy - r * 0.55, r * 1.15, Gold);
                }
        }
        // heraldic lily
        void Lily(double cx, double y, double h, int c)
        {
            Petal(cx, y + h * 0.18, PI / 2, h * 0.86, h * 0.13, c); foreach (int d in new[] { -1, 1 }) Stroke(new[] { cx + d * h * 0.05, y + h * 0.22, cx + d * h * 0.15, y + h * 0.58, cx + d * h * 0.33, y + h * 0.72, cx + d * h * 0.40, y + h * 0.50 }, h * 0.075, h * 0.05, c); Petal(cx, y + h * 0.36, -PI / 2, h * 0.40, h * 0.10, c); foreach (int d in new[] { -1, 1 }) Petal(cx, y + h * 0.32, -PI / 2 + d * 0.75, h * 0.32, h * 0.07, c); Put(cx - h * 0.20, y + h * 0.28, cx + h * 0.20, y + h * 0.38, (x, yy) => P(White));
        }
        void Arms()
        {
            double s = Min(1, T / 2.3), C = T * 0.50, w = 0.66 * s, h = 1.62 * s, top = C + h * 0.46; Quarry(3.0, Cream, White, Sky, Cream);
            for (int d = -1; d <= 1; d += 2) { Stroke(new[] { d * 0.10, top + 0.38 * s, d * 0.52 * s, top + 0.42 * s, d * 0.88 * s, top + 0.05, d * 0.78 * s, C, d * 0.92 * s, C - 0.35 * s, d * 0.62 * s, C - 0.62 * s }, 0.13 * s, 0.05 * s, Red, 5, Gold); Petal(d * 0.80 * s, C + 0.1 * s, d > 0 ? -0.5 : PI + 0.5, 0.26 * s, 0.09 * s, Red, Gold); Petal(d * 0.66 * s, C - 0.60 * s, d > 0 ? -1.4 : PI + 1.4, 0.34 * s, 0.09 * s, Gold, Red); }
            Func<double, double, double> sh = (x, y) => { double t = (top - y) / h; if (t < 0 || t > 1) return -1; double e = t < 0.45 ? 1 : Sqrt(Max(0, 1 - Sq((t - 0.45) / 0.55))); return Min(e - Abs(x) / w, Min(t * 3, 1)); };
            Put(-w, C - h, w, top, (x, y) => { double e = sh(x, y); return e < 0 ? -1 : P(Gold, x < 0 ? 1 : 2); }); double mid = top - h * 0.44; Put(-w, C - h, w, top, (x, y) => { if (sh(x * 1.13, y * 1.0 + (y - mid) * 0.10) <= 0.0 || y > top - 0.07) return -1; bool l = x < 0, up = y > mid; return l == up ? P(Deep, (l ? 1 : 2) * 10) : P(((int)Floor(x / w * 3.5 + 10) & 1) == 0 ? Red : White, (l ? 3 : 4) * 10 + (int)Floor(x / w * 3.5 + 10)); });
            Lily(-w * 0.48, mid + 0.08 * s, 0.56 * s, Gold); Lily(w * 0.42, mid - 0.60 * s, 0.50 * s, Gold); foreach (var (x, y) in new[] { (w * 0.48, mid + 0.32 * s), (-w * 0.44, mid - 0.30 * s) }) { Disc(x, y, 0.17 * s, Deep); for (int i = 0; i < 5; i++) Petal(x, y, PI / 2 + i * 2 * PI / 5, 0.15 * s, 0.05 * s, Gold); }
            // helmet with plumes
            double hy = top + 0.06 * s; foreach (var (t, c) in new[] { (2.2, Red), (0.95, Red), (1.85, White), (1.3, White), (1.57, Red) }) Petal(0, hy + 0.26 * s, t, 0.60 * s, 0.10 * s, c, c == Red ? Gold : Cream); Put(-0.3, hy, 0.3, hy + 0.5 * s, (x, y) => { double t = (y - hy) / (0.46 * s), e = t < 0.5 ? 0.17 + 0.05 * t : 0.195 * Sqrt(Max(0, 1 - Sq((t - 0.5) / 0.5))); if (Abs(x) > e * s * 1.2) return -1; return t > 0.30 && t < 0.62 && Abs(x) < 0.15 * s ? P(Night, 20 + (int)Floor(x * 14 / s + 9)) : P(Grey, x < 0 ? 1 : 2); });
            if (T > 2.7) { double ry = Max(0.22, C - h * 0.54 - 0.34 * s); Put(-0.9, ry - 0.12, 0.9, ry + 0.30, (x, y) => { double b = y - ry - 0.10 * (1 - Sq(x / 0.62)) - (Abs(x) > 0.62 ? -0.10 : 0); return Abs(b) < 0.10 ? P(Abs(x) > 0.62 ? Red : Gold, (int)Floor(x * 2.4 + 9)) : -1; }); }
        }
        void Prairie()
        {
            All((x, y) => P(Cream, (int)Floor(y / 0.55) * 8 + (x < -0.72 ? 0 : x < -0.34 ? 1 : x < 0 ? 2 : x < 0.34 ? 3 : x < 0.72 ? 4 : 5))); foreach (double c in new[] { -0.53, 0.0, 0.53 }) { double w = c == 0 ? 0.075 : 0.05; Put(c - w, 0, c + w, T, (x, y) => P(((int)Floor(y / 0.30) & 1) == 0 ? White : Cream, (int)Floor(y / 0.30))); }
            int k = (int)Max(2, T / 0.34); for (int i = 0; i < k; i++) { double y = (i + 0.5) * T / k, q = (double)i / k; foreach (double c in new[] { -0.53, 0.0, 0.53 }) { double w = c == 0 ? 0.32 : 0.17, h = 0.20; if (c == 0 && q < 0.42 || c != 0 && q < 0.55) continue; int col1 = (i & 1) == 0 ? Gold : Leaf; Put(c - w, y - h, c + w, y + h * 0.7, (x, yy) => { double b = yy - y + Abs(x - c) * 0.9 - 0.02; return b > -0.10 && b < 0.10 ? P(((int)Floor((x - c) / 0.11 + 40.5) & 1) == 0 ? col1 : Orange, (int)Floor((x - c) / 0.11 + 40.5)) : -1; }); } }
            foreach (double c in new[] { -0.53, 0.0, 0.53 }) { double w = c == 0 ? 0.30 : 0.17, y0 = T * 0.03; for (int i = 0; i < 3; i++) { double ww = w * (1 - i * 0.28), y = y0 + i * 0.17; Put(c - ww, y, c + ww, y + 0.17, (x, yy) => P(i == 0 ? Dark : i == 1 ? Leaf : Red, x < c ? 0 : 1)); } } foreach (int d in new[] { -1, 1 }) for (int i = 0; i < k; i++) { double y = (i + 0.5) * T / k; Put(d > 0 ? 0.80 : -0.92, y - 0.06, d > 0 ? 0.92 : -0.80, y + 0.06, (x, yy) => P(i % 3 == 0 ? Red : i % 3 == 1 ? Gold : Leaf)); }
        }

        int Mood(int rgb)
        {
            switch (a["mood"]) { case 1: return Blend(rgb, 0xd98a2c, 0.42); case 2: return Blend(rgb, 0x4a7fc4, 0.42); case 3: return Blend(rgb, 0xf0ece0, 0.48); case 4: { int r = rgb >> 16 & 255, gg = rgb >> 8 & 255, b = rgb & 255; if (rgb == Glass[Gold] || rgb == Glass[Orange]) return 0xd2a848; int v = (int)(r * 0.3 + gg * 0.59 + b * 0.11); v = 60 + v * 170 / 255; return v << 16 | v << 8 | (int)(v * 0.95); } default: return rgb; }
        }

        // Pieces of glass too small to show inside the lead go to the neighbour they touch most.
        void Clean(int[,] part, int[,] key, int[,] tone, int w, int h, int lw)
        {
            var seen = new int[w, h]; int stamp = 0; var stack = new Stack<(int, int)>(); var cells = new List<(int, int)>(); int[] dx = { 1, -1, 0, 0 }, dy = { 0, 0, 1, -1 };
            for (int pass = 0; pass < 3; pass++)
            {
                stamp++; for (int px = 1; px < w - 1; px++) for (int py = 1; py < h - 1; py++)
                    {
                        if (part[px, py] != 2 || seen[px, py] == stamp) continue; int k = key[px, py], shown = 0; cells.Clear(); stack.Push((px, py)); seen[px, py] = stamp;
                        while (stack.Count > 0) { var (x, y) = stack.Pop(); cells.Add((x, y)); if ((part[x - 1, y] != 2 || key[x - 1, y] == k) && (part[x, y - 1] != 2 || key[x, y - 1] == k)) shown++; for (int i = 0; i < 4; i++) { int qx = x + dx[i], qy = y + dy[i]; if (qx > 0 && qy > 0 && qx < w - 1 && qy < h - 1 && part[qx, qy] == 2 && key[qx, qy] == k && seen[qx, qy] != stamp) { seen[qx, qy] = stamp; stack.Push((qx, qy)); } } }
                        if (shown >= 4 * lw * lw || keep.Contains(k >> 14)) continue; var near = new Dictionary<int, int>(); int best = 0, bk = 0, bt = 0; foreach (var (x, y) in cells) for (int i = 0; i < 4; i++) { int qx = x + dx[i], qy = y + dy[i]; if (part[qx, qy] != 2 || key[qx, qy] == k || keep.Contains(key[qx, qy] >> 14)) continue; near.TryGetValue(key[qx, qy], out int c); near[key[qx, qy]] = ++c; if (c > best) { best = c; bk = key[qx, qy]; bt = tone[qx, qy]; } }
                        if (best > 0) foreach (var (x, y) in cells) { key[x, y] = bk; tone[x, y] = bt; }
                    }
            }
        }

        public GeneratedShape Build()
        {
            Tracery(); Paint(); int around = a["around"], fr = around == 2 ? 0 : a["frame"], D0 = Max(1, D), mid = D0 / 2; byte lead = g.C(0x2b2b30); int st = a["stone"], rgb = FrameRgb[st]; byte stone = g.C(rgb), hi = g.C(Tint(rgb, 1.13)), lo = g.C(Tint(rgb, 0.84)); bool raised = a.On("lead") && D0 >= 3; int lw = Max(1, (int)Round(u * 0.8)); double border = a.On("border") ? Max(2.0, Min(3.2 * u, lightHalf * 0.24)) : 0; int ox = -(W / 2);
            var tint = new byte[Glass.Length * 3]; for (int i = 0; i < Glass.Length; i++) for (int k = 0; k < 3; k++) tint[i * 3 + k] = 0; byte Pane(int c, int key) { int k = c == Sky || c == Cream || c == Water || c == Deep || c == Leaf || c == White ? (int)(Hash(key & 0xffff, key >> 16, 11) * 1.99) : 1; int q = c * 3 + k; if (tint[q] == 0) tint[q] = g.C(Tint(Mood(Glass[c]), k == 0 ? 0.90 : 1.03)); return tint[q]; }
            // which part every point belongs to
            int M = fr + 1, w2 = W + 2 * M, h2 = H + 2 * M; var part = new int[w2, h2]; var key = new int[w2, h2]; var tone = new int[w2, h2]; var deep = new double[w2, h2];
            for (int px = 0; px < w2; px++) for (int py = 0; py < h2; py++)
                {
                    double x = px - M + 0.5 - hw, y = py - M + 0.5, o = Outer(x, y); deep[px, py] = o; if (o <= 0) { part[px, py] = 0; continue; } double best = -999; int li = 0; for (int i = 0; i < lights.Count; i++) { double q = lights[i](x, y); if (q > best) { best = q; li = i; } } double free = Min(o - m, -best - m); if (best <= 0 && free <= 0.0) { part[px, py] = 1; continue; } if (best <= 0) best = free; part[px, py] = 2; int ix = Max(0, Min(W - 1, px - M)), iy = Max(0, Min(H - 1, py - M)); key[px, py] = id[ix, iy]; tone[px, py] = col[ix, iy];
                    if (best < border && (best > 0 || lights.Count > 0) && W > 20) { double cy = y < spring || shape == 2 && false ? 0 : 1; double along = shape == 2 ? (Atan2(y - hw, x) + PI) * hw : y > spring && shape != 4 ? spring + (PI - Atan2(y - spring, Abs(x))) * hw * 0.6 : Abs(x) > hw - 2 * border || count > 1 && y > border ? y : Abs(x) + 1000; int seg = (int)(along / Max(4, 6.5 * u)); if (shape == 2 && lights.Count > 1) seg = li == 1 ? 1000 + (int)Floor((Atan2(y - hw, x) - PI / 2) / (2 * PI / (count * 2 + 2)) + 0.5 + 100) : 900 + (li == 0 ? 0 : 1); else if (li >= count && lights.Count > 1) seg = 900 + li % 2; key[px, py] = 0x3000000 + seg * 2 + (x < 0 ? 1 : 0); tone[px, py] = (seg & 1) == 0 ? Red : Gold; if (a["picture"] == 1 || a["picture"] == 2) tone[px, py] = (seg & 1) == 0 ? Leaf : Gold; if (a["picture"] == 13) tone[px, py] = (seg & 1) == 0 ? Cream : Leaf; if (a["picture"] == 5 || a["picture"] == 9) tone[px, py] = (seg & 1) == 0 ? Deep : Water; }
                }
            Clean(part, key, tone, w2, h2, lw);
            for (int px = 1; px < w2; px++) for (int py = 1; py < h2; py++)
                {
                    int X = px - M + ox, Y = py - M; int p = part[px, py];
                    if (p == 2) { bool l = false; if (!keep.Contains(key[px, py] >> 14)) for (int i = 1; i <= lw && !l; i++) { if (px >= i && part[px - i, py] == 2 && key[px - i, py] != key[px, py]) l = true; if (py >= i && part[px, py - i] == 2 && key[px, py - i] != key[px, py]) l = true; } if (l) g.Box(X, Y, mid - (raised ? 1 : 0), X + 1, Y + 1, mid + 1 + (raised ? 1 : 0), lead); else g.Set(X, Y, mid, Pane(tone[px, py], key[px, py])); }
                    else if (p == 1) { if (around == 2) g.Set(X, Y, mid, lead); else { int t = D0 >= 5 ? 1 : 0; double o = deep[px, py]; g.Box(X, Y, t, X + 1, Y + 1, D0 - t, stone); } }
                }
            if (fr > 0 && around == 0)
            {
                int bw = Max(3, (int)(a["frame"] * 1.8)); for (int px = 0; px < w2; px++) for (int py = 0; py < h2; py++) { double o = -deep[px, py]; if (part[px, py] != 0 || o >= fr) continue; if (py - M < 0 && shape != 2 && a.On("sill")) continue; int X = px - M + ox, Y = py - M; double q = o / fr; int z = fr < 3 ? 0 : q < 0.34 ? Max(0, D0 / 8) : q < 0.72 ? 0 : D0 >= 4 ? 1 : 0; byte c = fr < 3 ? stone : q < 0.34 ? lo : q < 0.72 ? hi : stone; if (st == 4) { double x = px - M + 0.5 - hw, y = Y + 0.5, along = y > spring && shape != 4 ? spring + Atan2(y - spring, Abs(x)) * hw : shape == 2 ? (Atan2(y - hw, x) + PI) * hw : y; if (shape == 2) along = (Atan2(y - hw, x) + PI) * hw; c = (int)Floor(along + 999) % 4 == 0 ? g.C(0xc6b9a2) : (int)Floor(along + 999) / 4 % 3 == 0 ? lo : stone; } g.Box(X, Y, z, X + 1, Y + 1, D0 - z, c); }
                if (a.On("sill") && shape != 2) { int e = fr + 1; g.Box(ox - e, -Max(2, fr / 2), -1, ox + W + e, 0, D0 + 1, hi); g.Box(ox - e + 1, -Max(3, fr), 0, ox + W + e - 1, -Max(2, fr / 2), D0, lo); g.Box(ox, 0, -1, ox + W, 1, 0, 0); }
            }
            else if (fr > 0)
            {
                byte[] c = { lo, stone, stone, hi, stone }; int size = Max(4, (int)Round(7 * Max(1, u * 0.9))); byte joint = g.C(Tint(rgb, 0.70)); int e = Max(1, fr / 3);
                for (int px = 1; px < w2 - 1; px++) for (int py = 1; py < h2 - 1; py++) { double o = -deep[px, py]; if (part[px, py] != 0) continue; int X = px - M + ox, Y = py - M; if (o < e) { g.Box(X, Y, 0, X + 1, Y + 1, D0, hi); if (o >= e - 1 && e > 1) g.Box(X, Y, 0, X + 1, Y + 1, D0, lo); continue; } int row = (Y + 4096) / size, q = X + 4096 + (row & 1) * size, bl = q / (size * 2); bool j = (Y + 4096) % size == 0 || q % (size * 2) == 0; byte k = j ? joint : st >= 5 ? stone : c[(int)(Hash(bl, row, 3) * 4.99)]; int z = D0 >= 5 ? 1 : 0; g.Box(X, Y, z, X + 1, Y + 1, D0 - z, k); }
                if (a.On("sill") && shape != 2) g.Box(ox - e - 1, -e - 1, -1, ox + W + e + 1, 0, D0 + 1, hi);
            }
            GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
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
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
    }
}
