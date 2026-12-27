using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class FireplaceGenerator : IShapeGenerator
{
    public string Name => "Fireplace";
    public string DisplayName => Lang.L("Fireplaces and stoves", "Камины и печи");
    public string Description => Lang.L(
        "Marble, Gothic, Victorian, rustic and brick fireplaces, a Russian stove, a tiled stove and an iron one, with fire, tools and things on the shelf. Sizes are in voxels, 16 per block; the back stands against the wall.",
        "Камины: мраморные, готический, викторианский, из дикого камня, кирпичный; русская печь, изразцовая печь, буржуйка. С огнём, инструментом и вещами на полке. Размеры — в вокселях, 16 на блок; задняя сторона — к стене.");

    static readonly string[] Kinds = {
        "Columns|Marble with columns and an arch|Мраморный с колоннами и аркой", "Georgian|Georgian, straight|Георгианский, строгий", "Rococo|Rococo with scrolls|Рококо с завитками", "Victorian|Victorian with tiles|Викторианский с плиткой",
        "Gothic|Gothic with a tall hood|Готический с высоким колпаком", "Rustic|Field stone with an oak beam|Из дикого камня с дубовой балкой", "Brick|Brick|Кирпичный", "Deco|Art Deco, stepped|Ар-деко, ступенчатый",
        "Russian|Russian stove|Русская печь", "Tiled|Tall tiled stove|Высокая изразцовая печь", "Iron|Iron stove with a pipe|Чугунная печка с трубой" };
    static readonly string[] Colours = { "Auto|Auto|Авто", "White|White marble|Белый мрамор", "Cream|Cream|Кремовый", "Grey|Grey stone|Серый камень", "Dark|Black marble|Чёрный мрамор", "Green|Green marble|Зелёный мрамор", "Pink|Rose marble|Розовый мрамор", "Oak|Oak|Дуб", "Walnut|Dark walnut|Тёмный орех", "Brick|Red brick|Красный кирпич", "Sand|Sandstone|Песчаник" };
    static readonly int[] ColourRgb = { 0, 0xe2dfd6, 0xdccfae, 0x8f8c84, 0x34343a, 0x3f5a4a, 0xc4938a, 0x9a6f42, 0x553725, 0x94503c, 0xc2a273 };
    static readonly string[] Tiles = { "Blue|Blue and white|Синяя с белым", "Green|Green|Зелёная", "Red|Dark red|Тёмно-красная", "Yellow|Ochre|Охристая", "Black|Black|Чёрная" };
    static readonly int[] TileRgb = { 0x35588f, 0x47704e, 0x8a322c, 0xc0913c, 0x2c2c30 };
    static readonly string[] Fires = { "Fire|Burning|Горит", "Embers|Embers|Тлеют угли", "Logs|Logs, not lit|Дрова, не зажжён", "Empty|Empty|Пусто" };
    static readonly string[] Tops = { "Clock|Clock and candles|Часы и свечи", "Vases|Vases|Вазы", "Mirror|Mirror|Зеркало", "Picture|Picture and candles|Картина и свечи", "None|Nothing|Ничего" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("width", "Width, voxels", "Ширина, вокс.", 28, 12, 160), Slider("height", "Height of the shelf, % of the width", "Высота полки, % ширины", 88, 60, 140), Slider("depth", "Depth, voxels", "Глубина, вокс.", 10, 4, 64),
        Check("breast", "Chimney above the shelf", "Дымоход над полкой", true), Slider("total", "Height with the chimney, voxels", "Высота с дымоходом, вокс.", 48, 16, 320), Menu("colour", "Stone or wood", "Камень или дерево", Colours), Menu("tile", "Tiles", "Плитка", Tiles),
        Menu("fire", "Fire", "Огонь", Fires), Menu("top", "On the shelf", "На полке", Tops), Check("hearth", "Slab before the fire", "Плита перед огнём", true), Check("tools", "Poker, wood basket", "Кочерга и дровница", true), Check("grate", "Fire grate", "Каминная решётка", true) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Hearth(new Args(p, Parameters)).Build();

    sealed class Hearth
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, W, D, H, T; readonly double u; readonly byte body, light, dark, soot, iron, gold, tile, tile2; readonly byte[] oak; int shelf, x0, x1, floor;
        public Hearth(Args a)
        {
            this.a = a; kind = a["kind"]; W = a["width"] / 2 * 2; u = W / 56.0; D = Max(6, a["depth"]); H = (int)(W * a["height"] / 100.0); T = a.On("breast") ? Max(H + U(10), a["total"]) : H; int c = a["colour"]; if (c == 0) c = new[] { 2, 1, 1, 8, 10, 3, 9, 4, 1, 1, 4 }[kind]; int rgb = ColourRgb[c];
            body = g.C(rgb); light = g.C(Tint(rgb, c == 4 ? 1.4 : 1.12)); dark = g.C(Tint(rgb, 0.84)); soot = g.C(0x2b2724); iron = g.C(0x36383b); gold = g.C(0xc9a24a); tile = g.C(TileRgb[a["tile"]]); tile2 = g.C(a["tile"] == 0 ? 0xe9e7df : Tint(TileRgb[a["tile"]], 1.3)); oak = g.Wood(0x7a5232);
        }
        int U(double v) => Max(1, (int)Round(v * u));
        static int I(double v) => (int)Round(v);

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)(W * (double)D * H * 0.25));
            switch (kind) { case 0: Columns(); break; case 1: Georgian(); break; case 2: Rococo(); break; case 3: Victorian(); break; case 4: Gothic(); break; case 5: Rustic(); break; case 6: Brick(); break; case 7: Deco(); break; case 8: Russian(); break; case 9: Tiled(); break; default: IronStove(); break; }
            if (a.On("tools") && kind < 9) Tools(); Crumbs(g.S, 3); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }

        // ---- the fire place itself: a dark box behind an opening ----
        void Firebox(int half, int high, Func<double, double, bool> hole, int front, int y0 = 0)
        {
            int back = D - Max(1, U(2)); g.Fill(-half, y0, front, half, y0 + high, back, (x, y, z) => hole(x, y - y0) ? -1 : 0); g.Box(-half, y0, back, half, y0 + high, D, soot);
            g.Fill(-half - 1, y0, front + Max(2, U(3)), half + 1, y0 + high + 1, back, (x, y, z) => !hole(x, y - y0) && (hole(x - 1, y - y0) || hole(x + 1, y - y0) || hole(x, y - y0 - 1)) ? soot : 0); g.Box(-half, y0 - (y0 > 0 ? 1 : 0), front + 1, half, y0 + (y0 > 0 ? 0 : 1), back, soot); Fire(0, y0 + (y0 > 0 ? 0 : 1), (front + back) / 2.0 + 1, half * 0.72, high * 0.62, (back - front) * 0.42);
        }
        void Fire(double cx, double y, double cz, double half, double high, double deep)
        {
            int f = a["fire"]; if (f == 3) { if (a.On("grate")) Grate(cx, y, cz, half, deep); return; } if (a.On("grate")) { Grate(cx, y, cz, half, deep); y += U(3); }
            byte bark = g.C(0x5d4330), cut = g.C(0xc09a68), red = g.C(0xd3421a), orange = g.C(0xf08a22), yellow = g.C(0xffd75e), ash = g.C(0x6d6863); double r = Max(1, Min(2.4 * u, deep * 0.36));
            if (f <= 1) g.Fill(cx - half, y, cz - deep, cx + half, y + Max(1, U(1.4)), cz + deep, (x, yy, z) => Sq((x - cx) / half) + Sq((z - cz) / deep) > 1 ? 0 : Sin(x * 1.7) + Sin(z * 2.3 + x) > 0.3 ? orange : Sin(x * 2.1 + z) > 0 ? red : ash);
            void Log(double lx0, double ly0, double lz0, double lx1, double ly1, double lz1) { Rod(g, lx0, ly0, lz0, lx1, ly1, lz1, r, r, f == 1 ? soot : bark, true); double ex = Sign(lx1 - lx0) * 0.8; Rod(g, lx1 - ex, ly1, lz1, lx1 + ex * 0.4, ly1, lz1, r, r, f == 1 ? red : cut, true); Rod(g, lx0 - ex * 0.4, ly0, lz0, lx0 + ex, ly0, lz0, r, r, f == 1 ? red : cut, true); }
            double ry = y + r, dz = Min(deep * 0.42, r * 1.25); Log(cx - half * 0.85, ry, cz - dz, cx + half * 0.85, ry, cz - dz); Log(cx - half * 0.8, ry, cz + dz, cx + half * 0.8, ry, cz + dz); Log(cx - half * 0.55, ry + r * 1.6, cz, cx + half * 0.6, ry + r * 1.6, cz);
            if (f != 0) return;
            foreach (var (k, h, w) in new[] { (0.0, 1.0, 0.30), (-0.42, 0.74, 0.24), (0.42, 0.80, 0.24), (-0.72, 0.42, 0.16), (0.74, 0.46, 0.16) })
            {
                double fx = cx + k * half, hh = Max(4, high * h - r * 2), rr = Max(1.4, half * w), fy = y + r * 1.4; g.Fill(fx - rr * 1.5, fy, cz - rr, fx + rr * 1.5, fy + hh, cz + rr, (x, yy, z) =>
                { double t = (yy - fy) / hh, sway = Sin(t * 4 + k * 5) * rr * 0.4 * t, m = t < 0.28 ? 0.62 + 0.38 * t / 0.28 : Pow(Max(0, 1 - t) / 0.72, 0.9), q = Sqrt(Sq(x - fx - sway) + Sq((z - cz) * Max(1, rr / Max(1, deep * 0.6)))) / (rr * Max(0.05, m)); return q > 1 ? 0 : q < 0.5 && t < 0.62 ? yellow : q < 0.78 && t < 0.8 ? orange : t > 0.5 ? red : orange; });
            }
        }
        void Grate(double cx, double y, double cz, double half, double deep)
        {
            int n = Max(4, I(half * 2 / U(3))), h = U(7), z = I(cz - deep) - 1; g.Box(I(cx - half), I(y) + U(2), z, I(cx + half), I(y) + U(2) + 1, z + 1, iron); g.Box(I(cx - half), I(y) + h - 1, z, I(cx + half), I(y) + h, z + 1, iron); for (int i = 0; i <= n; i++) { int x = I(cx - half) + (int)(i * (2 * half - 1) / n); g.Box(x, I(y) + U(2), z, x + 1, I(y) + h, z + 1, iron); }
            foreach (int s in new[] { -1, 1 }) { int x = s < 0 ? I(cx - half) : I(cx + half) - Max(1, U(1.4)); g.Box(x, I(y), z - 1, x + Max(1, U(1.4)), I(y) + h + U(2), z + 1, iron); Ball(g, x + Max(1, U(1.4)) / 2.0, I(y) + h + U(3), z, Max(1, 1.3 * u), Max(1, 1.3 * u), Max(1, 1.3 * u), gold); g.Box(x, I(y), z, x + 1, I(y) + U(2) + 1, I(cz + deep * 0.6), iron); } g.Box(I(cx - half), I(y) + U(2), z, I(cx + half), I(y) + U(3), I(cz + deep * 0.6), iron);
        }

        // plain body with an opening; returns with the shelf height set
        void Body(int half, int high, int front, byte c) => g.Box(-half, 0, front, half, high, D, c);
        void ShelfPlate(int half, int y, int out1, int th, byte c, int steps = 2) { for (int i = 0; i < steps; i++) g.Box(-half - i, y + i * th, -out1 - i, half + i, y + (i + 1) * th, D, c); shelf = y + steps * th; x0 = -half; x1 = half; }
        void HearthSlab(int half, int deep, byte c, byte rim, int h = 0) { if (!a.On("hearth")) return; if (h <= 0) h = U(2); floor = -h; g.Box(-half, -h, -deep, half, 0, D, c); g.Box(-half - 1, -h, -deep - 1, half + 1, -h / 2, D, rim); }
        void Breast(int half, byte c, byte rim, int front, bool panel)
        {
            if (!a.On("breast") || T <= shelf + 4) return; g.Box(-half, shelf, front, half, T, D, c); int m = U(4); int cap = U(3); g.Box(-half - 1, T - cap, front - 1, half + 1, T, D, rim); g.Box(-half - 2, T - cap / 2 - (cap > 1 ? 0 : 1) , front - 2, half + 2, T, D, rim);
            if (panel && T - shelf > 5 * m) { Frame(-half + m, shelf + m, half - m, T - cap - m, front, Max(1, U(1.4)), rim); }
        }
        void Frame(int ax, int ay, int bx, int by, int z, int w, byte c) { g.Box(ax, ay, z - 1, bx, ay + w, z, c); g.Box(ax, by - w, z - 1, bx, by, z, c); g.Box(ax, ay, z - 1, ax + w, by, z, c); g.Box(bx - w, ay, z - 1, bx, by, z, c); }

        void Columns()
        {
            int hw = W / 2, fr = U(4), open = I(W * 0.29), oh = I(H * 0.64), fz = U(8), th = Max(1, U(1.6)); Body(hw - U(2), H - 2 * th, fr, body); double spring = oh - open; bool Hole(double x, double y) => Abs(x) < open && (y < spring || Sq(x) + Sq(y - spring) < open * open);
            // arch ring and keystone
            g.Fill(-open - U(4), 0, fr - 1, open + U(4), oh + U(4), fr, (x, y, z) => { double q = y < spring ? Abs(x) - open : Sqrt(x * x + Sq(y - spring)) - open; return q >= 0 && q < U(4) ? q < 1 ? light : dark : 0; }); Prism(g, 2, fr - 2, fr + 1, new double[] { -U(2), oh - U(1), U(2), oh - U(1), U(3.4), oh + U(6), -U(3.4), oh + U(6) }, light);
            foreach (int s in new[] { -1, 1 })
            {
                double cx = s * (hw - U(8)), cz = fr + U(0.4), r = Max(1.6, 3.6 * u); int y1 = H - 2 * th - U(8); g.Box(I(cx) - U(6), 0, fr - U(5), I(cx) + U(6), U(5), D, light); g.Box(I(cx) - U(5), U(5), fr - U(4.4), I(cx) + U(5), U(6), D, body); Lathe(g, cx, cz, new[] { U(6), r + 1, U(6) + 1.6 * u, r + 1, U(6) + 1.6 * u, r, y1 - 3 * u, r * 0.86, y1 - 3 * u, r + 0.8, y1 - 1.6 * u, r + 0.4, y1 - 1.6 * u, r + 1.6, y1, r + 1.8 }, light, 0, (y, t) => y > U(9) && y < y1 - 4 * u && r > 2.4 && Abs(t * 7 / PI - Round(t * 7 / PI)) < 0.2 ? dark : light);
                g.Box(I(cx) - U(6), y1, fr - U(5), I(cx) + U(6), H - 2 * th, D, body); Frame(I(cx) - U(4), y1 + U(2), I(cx) + U(4), H - 2 * th - U(1), fr - U(5), 1, light);
            }
            int py0 = H - 2 * th - U(8), pw = hw - U(15); g.Box(-pw, py0, fr - 1, pw, H - 2 * th, fr, light); Frame(-pw + U(1), py0 + U(1), pw - U(1), H - 2 * th - U(1), fr - 1, Max(1, U(1)), body); Rosette(0, py0 + U(4), fr - 1, 3 * u);
            Firebox(open, oh + 1, Hole, fr - 2); ShelfPlate(hw + U(1), H - 2 * th, U(2), th, light); HearthSlab(hw + U(2), U(14), dark, body); Breast(hw - U(6), body, light, fr + U(1), true); OnShelf(fr);
        }
        void Rosette(double cx, double cy, int z, double r) { if (r < 1.6) return; g.Fill(cx - r, cy - r, z - 1, cx + r, cy + r, z, (x, y, zz) => { double q = Sqrt(Sq(x - cx) + Sq(y - cy)) / r, t = Atan2(y - cy, x - cx) * 6 / (2 * PI); return q < 0.3 ? gold : q < 0.72 + 0.28 * Cos((t - Round(t)) * PI) && q > 0.38 ? light : 0; }); }

        void Georgian()
        {
            int hw = W / 2, fr = U(4), open = I(W * 0.27), oh = I(H * 0.62), th = Max(1, U(1.5)); Body(hw - U(3), H - 2 * th, fr, body); Func<double, double, bool> hole = (x, y) => Abs(x) < open && y < oh;
            g.Box(-open - U(5), 0, fr - 1, open + U(5), oh + U(5), fr, dark); g.Box(-open - U(1), 0, fr - 2, open + U(1), oh + U(1), fr, light);        // slips of dark marble
            foreach (int s in new[] { -1, 1 }) { int c = s * (hw - U(7)); g.Box(c - U(4), 0, fr - U(3), c + U(4), H - 2 * th - U(9), D, light); g.Box(c - U(5), 0, fr - U(4), c + U(5), U(5), D, light); for (int i = -1; i <= 1; i++) g.Box(c + i * U(2.6) - (U(1) + 1) / 2, U(8), fr - U(3), c + i * U(2.6) - (U(1) + 1) / 2 + U(1), H - 2 * th - U(12), fr - U(3) + 1, 0); g.Box(c - U(5), H - 2 * th - U(10), fr - U(4), c + U(5), H - 2 * th - U(8.6), D, body); g.Box(c - U(4), H - 2 * th - U(9), fr - U(3), c + U(4), H - 2 * th, D, light); Rosette(c, H - 2 * th - U(4.6), fr - U(3), 2.6 * u); }
            int py = H - 2 * th - U(8); g.Box(-U(9), py, fr - U(2), U(9), H - 2 * th - U(1), fr, light); g.Fill(-7 * u, py, fr - U(2) - 1, 7 * u, py + 8 * u, fr - U(2), (x, y, z) => { double v = (y - py) / u, h = x / u; return v > 1.2 && v < 5.6 && Abs(h) < 1.8 + Sin(v * 1.1) * 1.2 || Abs(Sqrt(Sq(Abs(h) - 4.4) + Sq(v - 4)) - 1.6) < 0.6 ? dark : 0; });   // urn on the tablet
            for (int x = -hw + U(3); x < hw - U(3); x += 2 * Max(1, U(1.4))) g.Box(x, H - 2 * th - U(1.6), fr - U(4), x + Max(1, U(1.4)), H - 2 * th, fr, light);
            Firebox(open, oh, hole, fr - 2); ShelfPlate(hw + U(1), H - 2 * th, U(3), th, light); HearthSlab(hw + U(2), U(13), dark, body); Breast(hw - U(7), body, light, fr + U(2), true); OnShelf(fr);
        }

        void Rococo()
        {
            int hw = W / 2, open = I(W * 0.29), oh = I(H * 0.62), th = Max(1, U(1.4)); double Edge(double x) => 3 * u + 2.6 * u * Cos(x / hw * PI * 1.5) * -1; bool Hole(double x, double y) => Abs(x) < open - Max(0, (y - oh * 0.55)) * 0.12 && y < oh - Sq(x / open) * 5 * u + Sin(Abs(x) / open * PI * 2) * 1.6 * u;
            g.Fill(-hw, 0, -U(3), hw, H - 2 * th, D, (x, y, z) => { double t = y / H, w = hw * (0.88 + 0.12 * Cos((t - 0.03) * PI * 2)); if (Abs(x) > w) return 0; double f = Edge(x) + (t > 0.7 ? -(t - 0.7) * 6 * u : 0) + 1.4 * u * Sin(t * PI); if (Abs(x) > open + 2 * u) f -= 2.6 * u * Sin(Min(1, t * 1.15) * PI * 0.9) + (t > 0.72 ? 2 * u : 0); return z < f ? 0 : z < f + 1.01 && (Abs(Abs(x) - w + 1.6 * u) < 0.7 || Abs(Abs(x) - open - 3 * u) < 0.7 && t < 0.74) ? dark : z < f + 1.01 ? light : body; });
            Func<double, double, bool> grown = (x, y) => Hole(x, y) || Hole(x * 0.92, y - 2.4 * u) || Hole(Abs(x) - 2.4 * u, y); g.Fill(-open - U(4), 0, 0, open + U(4), oh + U(6), U(7), (x, y, z) => { if (!grown(x, y) || Hole(x, y)) return 0; double f = Edge(x) - 0.4 * u; return z > f - 1.2 ? light : 0; });
            // shell in the middle and scrolls beside it
            double cy = oh + 5 * u; g.Fill(-6 * u, cy - 4 * u, -U(3), 6 * u, cy + 6 * u, U(4), (x, y, z) => { double q = Sqrt(x * x + Sq(y - cy + 3 * u)) / (8 * u), t = Atan2(y - cy + 3 * u, x); if (q > 0.92 + 0.08 * Cos(t * 14) || t < 0.35 || t > PI - 0.35) return 0; return z > -1.6 * u + q * 2 * u ? Cos(t * 14) > 0 ? light : dark : 0; }); foreach (int s in new[] { -1, 1 }) for (double t = 0; t < 7; t += 0.12) { double r = (5 - t * 0.6) * u; Rod(g, s * (12 * u + Cos(t) * r), cy + 1 * u + Sin(t) * r * 0.8, U(2), s * (12 * u + Cos(t + 0.12) * r), cy + 1 * u + Sin(t + 0.12) * r * 0.8, U(2) - 1, Max(0.8, 0.8 * u), Max(0.8, 0.8 * u), light); }
            Firebox(open, oh + 1, Hole, -U(2)); g.Fill(-hw - U(2), H - 2 * th, -U(6), hw + U(2), H, D, (x, y, z) => z > Edge(x) - 4.6 * u - (y > H - th ? 1 : 0) && Abs(x) < hw + (y > H - th ? 1 : 0) ? light : 0); shelf = H; x0 = -hw + 2; x1 = hw - 2; HearthSlab(hw + U(2), U(14), dark, body); Breast(hw - U(7), body, light, U(7), false); if (a.On("breast") && T - H > U(20)) { int m = U(5), bx = hw - U(7) - m; Frame(-bx, H + m, bx, T - U(8), U(7), Max(1, U(1.6)), gold); foreach (int s in new[] { -1, 1 }) { Rosette(s * bx, H + m, U(7) - 1, 3 * u); Rosette(s * bx, T - U(8), U(7) - 1, 3 * u); } } OnShelf(U(4));
        }

        void Victorian()
        {
            int hw = W / 2, fr = U(4), open = I(W * 0.17), oh = I(H * 0.50), th = Max(1, U(1.6)); Body(hw - U(3), H - 2 * th, fr, body); foreach (int s in new[] { -1, 1 }) { int c = s * (hw - U(6)); g.Box(c - U(4), 0, fr - U(3), c + U(4), H - 2 * th, D, body); g.Box(c - U(5), 0, fr - U(4), c + U(5), U(5), D, dark); Frame(c - U(3), U(7), c + U(3), H - 2 * th - U(13), fr - U(3), 1, light); g.Box(c - U(5), H - 2 * th - U(10), fr - U(5), c + U(5), H - 2 * th, D, dark); Rosette(c, H - 2 * th - U(5), fr - U(5), 3 * u); }
            int pw = hw - U(13), ph = I(H * 0.72); g.Box(-pw, 0, fr - 1, pw, ph, fr, iron); Frame(-pw - U(1), 0, pw + U(1), ph + U(1), fr - 1, Max(1, U(1)), light); double spring = oh - open; bool Hole(double x, double y) => Abs(x) < open && (y < spring || x * x + Sq(y - spring) < open * open);
            g.Fill(-open - U(3), 0, fr - 2, open + U(3), oh + U(3), fr - 1, (x, y, z) => { double q = y < spring ? Abs(x) - open : Sqrt(x * x + Sq(y - spring)) - open; return q >= 0 && q < U(2.4) ? q < 1 ? gold : iron : 0; });
            // columns of tiles with flowers
            int ts = Max(5, Min(pw - open - U(4), U(10))); if (pw - open - U(3) >= ts) foreach (int s in new[] { -1, 1 }) for (int i = 0; (i + 1) * (ts + 1) < ph; i++) { int cx = s * (open + U(3) + (pw - open - U(3)) / 2), y = 1 + i * (ts + 1); int ax = cx - ts / 2; g.Box(ax, y, fr - 2, ax + ts, y + ts, fr, i % 2 == 0 ? tile : tile2); for (int px = 0; px < ts; px++) for (int py = 0; py < ts; py++) { double dx = px + 0.5 - ts / 2.0, dy = py + 0.5 - ts / 2.0, q = Sqrt(dx * dx + dy * dy) / ts * 2, t = Atan2(dy, dx) * 2 / PI; if (q < 0.28) g.Set(ax + px, y + py, fr - 2, gold); else if (q < 0.42 + 0.42 * Cos((t - Round(t)) * PI) || Abs(dx) + Abs(dy) > ts * 0.86) g.Set(ax + px, y + py, fr - 2, i % 2 == 0 ? tile2 : tile); } }
            g.Box(-hw + U(12), H - 2 * th - U(8), fr - 1, hw - U(12), H - 2 * th - U(1), fr, dark); for (int i = 0; i < 5; i++) Rosette((i - 2) * (hw - U(14)) * 0.42, H - 2 * th - U(4.4), fr - 1, 2.6 * u);
            Firebox(open, oh + 1, Hole, fr - 2); ShelfPlate(hw + U(1), H - 2 * th, U(4), th, dark); HearthSlab(hw + U(2), U(13), iron, light); if (a.On("hearth")) for (int x = -hw - U(2); x < hw + U(2); x++) for (int z = -U(13); z < 0; z++) if (((x + 999) / U(4) + (z + 999) / U(4)) % 2 == 0) g.Set(x, -1, z, tile);
            if (a.On("breast") && T > shelf + U(14)) { int b = hw - U(4); g.Box(-b, shelf, fr + U(4), b, T, D, body); foreach (int s in new[] { -1, 1 }) { int c = s * (b - U(3)); Lathe(g, c, fr + U(2), new[] { shelf, 2.4 * u, shelf + 2 * u, 2.4 * u, shelf + 2 * u, 1.4 * u, (shelf + T) / 2.0, 2 * u, T - 5 * u, 1.4 * u, T - 5 * u, 2.4 * u, T - 3 * u, 2.4 * u }, dark); } g.Box(-b - 1, T - U(3), fr - 1, b + 1, T, D, dark); g.Box(-b - 2, T - Max(1, U(1.4)), fr - 2, b + 2, T, D, dark); int my1 = T - U(7); Frame(-b + U(8), shelf + U(4), b - U(8), my1, fr + U(4), Max(1, U(1.6)), gold); g.Box(-b + U(8) + U(1.6), shelf + U(4) + U(1.6), fr + U(4) - 0, b - U(8) - U(1.6), my1 - U(1.6), fr + U(4) + 1, g.C(0xb9cdd4)); }
            OnShelf(fr);
        }

        void Gothic()
        {
            int hw = W / 2, fr = U(3), open = I(W * 0.32), oh = I(H * 0.66), th = Max(1, U(2)); Body(hw - U(3), H - 2 * th, fr, body); bool Hole(double x, double y) { x = Abs(x); double sp = oh * 0.62, r1 = open * 0.42; if (x > open) return false; if (y < sp) return true; if (x > open - r1 * 0.6) return Sq(x - open + r1) + Sq(y - sp) < r1 * r1; return y < oh - (oh - sp - r1 * 0.75) * x / open; }
            g.Fill(-open - U(4), 0, fr - 1, open + U(4), oh + U(5), fr, (x, y, z) => Hole(x, y) ? 0 : Hole(x * (open - 1.4 * u) / open, y - 1.4 * u) || Hole(x * 0.93, y - 1.4 * u) ? light : Hole(x * 0.86, y - 4 * u) ? dark : 0);
            foreach (int s in new[] { -1, 1 }) { int c = s * (hw - U(5)); g.Box(c - U(4), 0, fr - U(5), c + U(4), U(6), D, light); foreach (var (dx, r) in new[] { (-2.2, 1.6), (0.6, 2.2), (3.0, 1.3) }) Rod(g, c - s * dx * u, U(6), fr - 2.2 * u, c - s * dx * u, H - 2 * th - U(9), fr - 2.2 * u, Max(0.9, r * u), Max(0.9, r * u), body); g.Box(c - U(4), H - 2 * th - U(9), fr - U(5), c + U(4), H - 2 * th - U(6), D, light); g.Box(c - U(5), H - 2 * th - U(6), fr - U(6), c + U(5), H - 2 * th, D, body); }
            // quatrefoils along the frieze
            int fy = H - 2 * th - U(5), n = Max(3, I((hw - U(12)) * 2 / (9.0 * u))); for (int i = 0; i < n; i++) { double cx = (i - (n - 1) / 2.0) * 9 * u, cy = fy; g.Fill(cx - 4 * u, cy - 4 * u, fr - 1, cx + 4 * u, cy + 4 * u, fr, (x, y, z) => { double dx = Abs(x - cx) / u, dy = Abs(y - cy) / u; bool q = Sq(dx - 1.5) + dy * dy < 2 || dx * dx + Sq(dy - 1.5) < 2; return Sqrt(dx * dx + dy * dy) < 3.9 && !q ? light : q ? dark : 0; }); }
            Firebox(open, oh + 1, Hole, fr - 2); ShelfPlate(hw, H - 2 * th, U(3), th, light); HearthSlab(hw + U(3), U(13), dark, body, U(3));
            if (a.On("breast") && T > shelf + 6) { int b0 = hw - U(3), b1 = I(hw * 0.52), z1 = D - Max(4, U(8)); for (int y = shelf; y < T; y++) { double t = (y - shelf) / (double)(T - shelf), q = t < 0.68 ? 1 - Pow(1 - t / 0.68, 1.35) : 1; int b = I(b0 + (b1 - b0) * q), z = I(fr + (z1 - fr) * q); g.Box(-b, y, z, b, y + 1, D, (y - shelf) % Max(4, U(7)) == 0 ? dark : body); if (y > T - U(3)) g.Box(-b - 1, y, z - 1, b + 1, y + 1, D, light); } double sy = shelf + (T - shelf) * 0.2, sh = Min(14 * u, (T - shelf) * 0.5); int sz = I(fr + (z1 - fr) * (1 - Pow(1 - 0.2 / 0.68, 1.35))) - 1; g.Fill(-6 * u, sy, sz - 1, 6 * u, sy + sh, D - 2, (x, y, z) => { double t = (y - sy) / sh, w = t > 0.45 ? 5.6 * u : 5.6 * u * Sqrt(Max(0, t / 0.45)); return Abs(x) < w ? z > sz + 1 ? 0 : Abs(x) > w - 1.2 || t > 0.9 ? gold : x < 0 == t > 0.55 ? tile : tile2 : 0; }); }
            OnShelf(fr, false);
        }

        // uneven courses of stones: a colour, or 0 in the joints
        int Stones(double x, double y, int size, byte[] c, bool joints)
        {
            int row = (int)Floor(y / size), k = 0; double at = x + 5000 + Hash(row, 1, 3) * size * 2, w; double s0 = Floor(at / (size * 6)) * size * 6; k = (int)(s0 / size); double p = s0; for (int i = 0; i < 9; i++) { w = size * (0.9 + 0.95 * Hash(row, k + i, 5)); if (at < p + w || i == 8) { bool j = at - p < 1 || y - row * size < 1; return j ? joints ? 0 : c[0] : c[1 + (int)(Hash(row, k + i, 9) * (c.Length - 1.001))]; } p += w; } return c[1];
        }
        void Rustic()
        {
            int hw = W / 2, open = I(W * 0.30), oh = I(H * 0.62), sz = Max(4, U(6)), top = a.On("breast") ? T : H; var c = new[] { dark, body, g.C(Tint(ColourRgb[a["colour"] == 0 ? 3 : a["colour"]], 0.92)), light, g.C(Blend(ColourRgb[a["colour"] == 0 ? 3 : a["colour"]], 0xa08a6c, 0.45)) }; bool Hole(double x, double y) => Abs(x) < open && y < oh - Sq(x / open) * 4 * u; int narrow = I(hw * 0.74);
            for (int y = 0; y < top; y++) { int b = y < H + U(4) ? hw : Max(narrow, hw - (y - H - U(4)) * 2 / 3), z0 = y < H + U(4) ? 0 : Min(D / 2, (y - H - U(4)) / 3); for (int x = -b; x < b; x++) { int q = Stones(x, y, sz, c, true); g.Box(x, y, z0 + 1, x + 1, y + 1, D, q == 0 ? c[0] : (byte)q); if (q != 0) { g.Set(x, y, z0, (byte)q); if (Hash((int)((x + 500) / sz), y / sz, 17) > 0.8) g.Set(x, y, z0 - 1, (byte)q); } } for (int z = z0 + 1; z < D; z++) { int q = Stones(z + 300, y, sz, c, true); if (q == 0) { g.Set(-b, y, z, c[0]); g.Set(b - 1, y, z, c[0]); } else { g.Set(-b, y, z, (byte)q); g.Set(b - 1, y, z, (byte)q); } } }
            int k = Max(5, I(open * 2.0 / U(5))); g.Fill(-open - U(2), oh - U(5), -1, open + U(2), oh + U(6), 1, (x, y, z) => { double yy = oh - Sq(x / open) * 4 * u; if (y < yy - 0.5 || y > yy + 5 * u) return 0; double t = (x + open + U(2)) / (2.0 * (open + U(2))) * k; return t - Floor(t) < 0.18 && z < 0 ? 0 : t - Floor(t) < 0.18 ? c[0] : c[1 + (int)Floor(t) % 4]; });
            Firebox(open, oh + 1, Hole, -1); int by = H - U(8); int bw = hw + U(3); g.Box(-bw, by, -U(8), bw, by + U(7), U(2), oak[1]); for (int x = -bw; x < bw; x++) if (Hash(x / 3, 5, 1) > 0.72) g.Box(x, by + U(2), -U(8), x + 1, by + U(5), -U(8) + 1, oak[2]); g.Box(-bw, by, -U(8), bw, by + 1, -U(8) + 1, oak[2]); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < U(6); i++) g.Box(s * (hw - U(5)) - U(2), by - U(6) + i, -i - 1, s * (hw - U(5)) + U(2), by, -i, c[2]);
            shelf = by + U(7); x0 = -bw; x1 = bw; HearthSlab(hw + U(3), U(14), c[2], c[0], U(3)); OnShelf(-U(1), !a.On("breast"));
        }
        void Brick()
        {
            int hw = W / 2, open = I(W * 0.29), oh = I(H * 0.60), top = a.On("breast") ? T : H, bh = Max(3, U(4)), bw = Max(6, U(9)); byte joint = g.C(0xc8bba6), b2 = dark, b3 = light; bool Hole(double x, double y) => Abs(x) < open && y < oh - Sq(x / open) * 5 * u; int narrow = I(hw * 0.7);
            byte Col(int s, int y) { int row = y / bh, q = s + 9000 + (row & 1) * bw / 2; return y % bh == bh - 1 || q % bw == bw - 1 ? joint : Hash(q / bw, row, 4) > 0.75 ? b2 : Hash(q / bw, row, 4) < 0.16 ? b3 : body; }
            for (int y = 0; y < top; y++) { int b = y < H ? hw : Max(narrow, hw - (y - H) / bh * U(3)), z0 = y < H ? 0 : Min(D / 2, (y - H) / bh * U(2)); for (int x = -b; x < b; x++) { g.Box(x, y, z0, x + 1, y + 1, D, body); g.Set(x, y, z0, Col(x, y)); } for (int z = z0; z < D; z++) { g.Set(-b, y, z, Col(z, y)); g.Set(b - 1, y, z, Col(z, y)); } if (y == top - 1) for (int x = -b; x < b; x++) for (int z = z0; z < D; z++) g.Set(x, y, z, Col(x, z)); }
            int k = Max(7, I(open * 2.4 / bh)) | 1; g.Fill(-open - U(3), oh - U(6), -1, open + U(3), oh + U(8), 1, (x, y, z) => { double yy = oh - Sq(x / open) * 5 * u; if (y < yy - 0.5 || y > yy + 6.5 * u) return 0; double t = (x + open + U(3)) / (2.0 * (open + U(3))) * k; return t - Floor(t) < 0.24 ? joint : (int)t % 3 == 0 ? b2 : body; });
            Firebox(open, oh + 1, Hole, -1); int by = H - U(7); g.Box(-hw - U(3), by, -U(7), hw + U(3), by + U(5), U(1), oak[1]); g.Box(-hw - U(3), by + U(5), -U(8), hw + U(3), by + U(6), U(1), oak[2]); foreach (int s in new[] { -1, 1 }) { int c = s * (hw - U(5)); for (int i = 0; i < U(6); i++) g.Box(c - U(2), by - U(8) + i * U(8) / U(6), -i - 1, c + U(2), by, -i, oak[0]); } shelf = by + U(6); x0 = -hw - U(2); x1 = hw + U(2); HearthSlab(hw + U(3), U(13), body, joint, U(3)); OnShelf(0, !a.On("breast"));
        }
        void Deco()
        {
            int hw = W / 2, open = I(W * 0.22), oh = I(H * 0.52), st = 5; Func<double, double, bool> hole = (x, y) => Abs(x) < open && y < oh; for (int i = 0; i < st; i++) { int w = I(open + U(3) + (hw - open - U(3)) * (i + 1) / (double)st), h = I(oh + U(4) + (H - oh - U(4)) * (1 - Pow(i / (double)st, 1.4))), z = I(i * U(1.6)); g.Box(-w, 0, z, w, h, D, i % 2 == 0 ? body : dark); g.Box(-w, h - Max(1, U(1)), z, w, h, z + 1, gold); }
            g.Box(-open - U(2), 0, -1, open + U(2), oh + U(2), 0, gold); int nn = 9; g.Fill(-open, oh + 3 * u, -1, open, H - 2 * u, 0, (x, y, z) => { double cy = oh + 3 * u, q = Sqrt(x * x + Sq(y - cy)), t = Atan2(y - cy, x) / PI * nn; return q < 4 * u ? gold : q < H - oh - 6 * u && q > 5 * u && (int)Floor(t) % 2 == 0 ? light : 0; });
            Firebox(open, oh, hole, -1); shelf = H; g.Box(-I(open + U(3) + (hw - open) * 0.2), H, -U(2), I(open + U(3) + (hw - open) * 0.2), H + U(2), D, light); shelf += U(2); x0 = -open - U(3); x1 = open + U(3); HearthSlab(hw + U(2), U(12), dark, gold); if (a.On("breast") && T > shelf + U(8)) for (int i = 0; i < 3; i++) { int w = I(hw * (0.62 - i * 0.14)); g.Box(-w, shelf, U(5) + (2 - i) * 1 - 0, w, T - (2 - i) * U(6), D, i % 2 == 0 ? body : dark); g.Box(-w, T - (2 - i) * U(6) - 1, U(5) + (2 - i), w, T - (2 - i) * U(6), U(6) + (2 - i), gold); } OnShelf(U(3));
        }

        void Russian()
        {
            // big whitewashed block, mouth with an arch, niches, bed on top and a chimney
            int hw = W / 2, DD = Max(D, I(W * 0.9)), top = H, open = I(W * 0.20), sill = I(H * 0.34), oh = I(H * 0.33), t = U(5); g.Box(-hw, 0, 0, hw, top, DD, body); g.Box(-hw + t, U(3), t + U(6), hw - t, top - t, DD - t, 0); g.Box(-hw - 1, 0, -1, hw + 1, U(4), DD + 1, tile);
            for (int x = -hw - 1; x < hw + 1; x++) if ((x + 999) % U(6) < U(2)) g.Box(x, U(1), -1, x + 1, U(3), 0, tile2); g.Box(-hw - 1, top - U(3), -1, hw + 1, top, DD + 1, light); g.Box(-hw - U(2), top - U(1.4), -U(2), hw + U(2), top, DD + U(2), light);
            bool Arch(double x, double y, double w, double h) => Abs(x) < w && y > 0 && (y < h - w ? true : x * x + Sq(y - h + w) < w * w);
            g.Fill(-open - U(8), sill - U(3), 0, open + U(8), sill + oh + U(12), U(12), (x, y, z) => Arch(x, y - sill, open + U(6), oh + U(6)) ? -1 : 0); g.Box(-open - U(7), sill - U(2), -U(5), open + U(7), sill, U(12), oak[1]); g.Fill(-open - U(8), sill, U(12) - 1, open + U(8), sill + oh + U(8), U(13), (x, y, z) => Arch(x, y - sill, open + U(7), oh + U(7)) ? body : 0);      // the porch of the stove
            int zz = U(12) - 1; g.Fill(-open, sill, zz, open, sill + oh, DD * 0.7, (x, y, z) => Arch(x, y - sill, open, oh) ? -1 : 0); g.Fill(-open - 2, sill - 1, zz + 1, open + 2, sill + oh + 2, DD * 0.7 + 2, (x, y, z) => g.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) == 0 && !Arch(x, y - sill, open, oh) || z > DD * 0.7 ? soot : 0); g.Fill(-open - U(2), sill, zz - 1, open + U(2), sill + oh + U(2), zz, (x, y, z) => Arch(x, y - sill, open + U(2), oh + U(2)) && !Arch(x, y - sill, open, oh) ? iron : 0); Fire(0, sill, zz + (DD * 0.7 - zz) * 0.45, open * 0.7, oh * 0.75, open * 0.5);
            g.Fill(-open - U(9), sill, -1, open + U(9), sill + oh + U(10), 0, (x, y, z) => Arch(x, y - sill, open + U(8), oh + U(8)) && !Arch(x, y - sill, open + U(6), oh + U(6)) ? tile : 0);
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 2; i++) { int cx = s * (hw - U(7)), y = sill + i * U(12); g.Box(cx - U(3), y, 0, cx + U(3), y + U(6), U(5), 0); Frame(cx - U(4), y - 1, cx + U(4), y + U(6) + 1, 0, 1, tile2); if (i == 0 && s < 0) Lathe(g, cx, 3 * u, new[] { y, 1.6 * u, y + 3 * u, 2.4 * u, y + 4.6 * u, 1.4 * u, y + 5 * u, 1.7 * u }, tile); }
            int ub = I(hw * 0.4); g.Fill(-ub, U(4), 0, ub, sill - U(6), U(14), (x, y, z) => Arch(x, y - U(4), ub, sill - U(10)) ? -1 : 0); for (int i = 0; i < 4; i++) for (int k = 0; k < 2; k++) Rod(g, (i - 1.5) * ub * 0.45, U(4) + (1.6 + k * 3.0) * u, 2 * u, (i - 1.5) * ub * 0.45, U(4) + (1.6 + k * 3.0) * u, 13 * u, 1.5 * u, 1.5 * u, i % 2 == k ? g.C(0xc09a68) : g.C(0x8a6644), true);
            if (a.On("breast")) { int cw = U(9), cz = U(5), T2 = Max(T, top + U(10)); g.Box(-cw, top, cz, cw, T2, cz + U(15), body); g.Box(-cw - 1, top, cz - 1, cw + 1, top + U(3), cz + U(16), light); g.Box(-cw - 1, T2 - U(4), cz - 1, cw + 1, T2 - U(2), cz + U(16), tile); g.Box(-U(3), top + U(8), cz - 1, U(3), top + U(13), cz, iron); }
            byte quilt = g.C(0xa8443a), quilt2 = g.C(0xd9c9a0), pil = g.C(0xe9e4d8); int q0 = U(22); for (int x = -hw + U(3); x < hw - U(3); x++) for (int z = q0; z < DD - U(3); z++) g.Box(x, top, z, x + 1, top + U(2.4), z + 1, ((x + 999) / U(5) + (z + 999) / U(5)) % 2 == 0 ? quilt : quilt2); g.Box(-hw + U(4), top + U(2), q0 + U(2), -hw + U(16), top + U(5), DD - U(6), pil); shelf = top; x0 = -hw; x1 = hw;
            if (a["top"] < 4) { Lathe(g, hw - 8 * u, 8 * u, Smooth(new[] { top, 3 * u, top + 4 * u, 5 * u, top + 8 * u, 3 * u, top + 10 * u, 3.8 * u }), g.C(0x8e4d32)); Lathe(g, -hw + 8 * u, 7 * u, new[] { top, 2.4 * u, top + 7 * u, 3.4 * u, top + 8 * u, 3.6 * u }, iron); }
            // bench step at the side
            for (int i = 0; i < 3; i++) g.Box(hw, 0, DD - U(12) - i * U(9), hw + U(10), U(8) + (2 - i) * -0 + i * -U(0) + (i == 0 ? U(20) : i == 1 ? U(12) : U(4)), DD - U(3) - i * U(9), oak[1]);
        }

        void Tiled()
        {
            // cylinder or square tower of glazed tiles with two brass doors
            int R = I(W * 0.32), top = Max(H, T); bool round = a["colour"] != 7; byte rim = light; int ts = Max(5, U(8)), base0 = U(9); double cz = R + U(3); Func<double, double, double> K = (x, z) => Sqrt(x * x + Sq(z - cz)); double turn = ts / (double)R;
            g.Fill(-R - U(4), 0, cz - R - U(4), R + U(4), top, cz + R + U(4), (x, y, z) =>
            {
                double q = K(x, z), r = R; if (y < base0) r = R + 3 * u; else if (y < base0 + 2 * u) r = R + 2 * u; else if (y > top - 5 * u) r = R + (y - top + 5 * u) * 0.75 + u; else if (y > top - 8 * u) r = R + u; if (q > r || q < R - 4 * u) return 0; double t = Atan2(z - cz, x) + PI / 2; if (y < base0) return y < 2 * u || Abs(Sin(t * 3)) > 0.35 ? rim : 0; if (y < base0 + 2 * u || y > top - 8 * u) return Abs(y - top + 6.5 * u) < 0.7 ? tile : rim;
                double s = t * R + ts * 200.5, yy = y - base0 - 2 * u; int tx = (int)Floor(s / ts), ty = (int)Floor(yy / ts); double fx = s - tx * ts - ts / 2.0, fy = yy - ty * ts - ts / 2.0; if (Abs(fx) > ts / 2.0 - 0.7 || Abs(fy) > ts / 2.0 - 0.7) return q > r - 1 ? 0 : dark; double w = Sqrt(fx * fx + fy * fy) / ts * 2, an = Atan2(fy, fx) * 2 / PI; bool even = ((tx + ty) & 1) == 0; return w < 0.24 || w > 0.34 && w < 0.5 + 0.34 * Cos((an - Round(an)) * PI) && even || !even && Abs(Abs(fx) - Abs(fy)) < 0.8 && w > 0.3 ? tile : body;
            });
            // fire door, ash door and a warming niche
            int dw = U(8), y0 = base0 + U(8), z0 = I(cz - R) - 1; g.Box(-dw - U(2), y0 - U(2), z0, dw + U(2), y0 + U(17), z0 + U(4), rim); g.Fill(-dw, y0, z0 - 1, dw, y0 + 15 * u, z0 + 1, (x, y, z) => y - y0 < 15 * u - dw || x * x + Sq(y - y0 - 15 * u + dw) < dw * dw ? a["fire"] < 2 && Abs(x) < dw * 0.6 && y - y0 > 3 * u && y - y0 < 10 * u && Floor(x + 100) % 2 == 0 ? g.C(0xf08a22) : gold : 0); g.Box(0, y0, z0 - 2, 1, y0 + U(14), z0 - 1, iron); foreach (int s in new[] { -1, 1 }) Ball(g, s * 2 * u, y0 + 7 * u, z0 - 1.5, Max(0.9, u), Max(0.9, u), Max(0.9, u), iron);
            int ny = Min(I(top * 0.60), top - U(26)); if (ny > y0 + U(20)) { g.Fill(-dw, ny, z0 - 2, dw, ny + 15 * u, cz - R * 0.35, (x, y, z) => y - ny < 15 * u - dw || x * x + Sq(y - ny - 15 * u + dw) < dw * dw ? -1 : 0); g.Fill(-dw - U(2), ny - U(2), z0, dw + U(2), ny + 18 * u, z0 + U(5), (x, y, z) => { bool Ar(double w, double h, double b) => Abs(x) < w && y > b && (y - ny < h - w || x * x + Sq(y - ny - h + w) < w * w); return Ar(dw + U(2), 17 * u, ny - U(2)) && !Ar(dw, 15 * u, ny) ? rim : 0; }); g.Fill(-dw, ny - 1, cz - R + 3 * u, dw, ny + 15 * u, cz - R * 0.35 + 2, (x, y, z) => z > cz - R * 0.35 || y < ny ? dark : 0); if (a["top"] < 4) Lathe(g, 0, cz - R * 0.66, Smooth(new[] { ny, 2 * u, ny + 3 * u, 3.4 * u, ny + 6 * u, 1.6 * u, ny + 8 * u, 2 * u }), g.C(0xb5652f)); }
            // crown and pipe
            Lathe(g, 0, cz, new double[] { top - 1, R * 0.98, top + U(2), R * 0.9, top + U(5), R * 0.45, top + U(6), R * 0.2 }, rim); foreach (int k in new[] { 0, 1, 2, 3, 4, 5, 6, 7 }) { double t = k * PI / 4 + PI / 8, x = Cos(t) * (R + 3 * u), z = cz + Sin(t) * (R + 3 * u); Lathe(g, x, z, new[] { top - 1, 1.6 * u, top + 2 * u, 2.2 * u, top + 5 * u, 0.8 }, gold); } if (a.On("hearth")) g.Box(-R, -1, I(cz - R) - U(12), R, 0, I(cz + R), iron); shelf = top;
        }

        void IronStove()
        {
            double R = W * 0.24, cz = R + 4 * u; int top = I(H * 0.86), leg = U(9); Lathe(g, 0, cz, Smooth(new[] { leg, R * 0.72, leg + 4 * u, R * 0.86, leg + (top - leg) * 0.36, R * 1.06, leg + (top - leg) * 0.62, R * 0.8, top - 4 * u, R * 0.72 }, 5), body, 0, (y, t) => Abs(y - leg - (top - leg) * 0.18) < 0.8 * u || Abs(y - leg - (top - leg) * 0.6) < 0.8 * u ? light : body); Lathe(g, 0, cz, new[] { top - 4 * u, R * 0.8, top - 2.4 * u, R * 1.02, top, R * 1.02 }, light);
            for (int i = 0; i < 4; i++) { double t = i * PI / 2 + PI / 4; Rod(g, Cos(t) * R * 0.6, leg + 3 * u, cz + Sin(t) * R * 0.6, Cos(t) * R * 0.95, 0, cz + Sin(t) * R * 0.95, Max(1, 1.5 * u), Max(1, 1.2 * u), body); Ball(g, Cos(t) * R * 0.98, 1 * u, cz + Sin(t) * R * 0.98, 1.9 * u, 1.2 * u, 1.9 * u, body); }
            int dw = I(R * 0.5), y0 = I(leg + (top - leg) * 0.24), dh = I((top - leg) * 0.30), z0 = I(cz - R * 1.08) - 1; g.Box(-dw - 1, y0 - 1, z0, dw + 1, y0 + dh + 1, z0 + U(4), light); g.Box(-dw, y0, z0 - 1, dw, y0 + dh, z0 + 1, body); for (int i = 0; i < 4; i++) { int y = y0 + dh / 5 + i * dh / 5; g.Box(-dw + U(2), y, z0 - 1, dw - U(2), y + Max(1, dh / 10), z0, a["fire"] < 2 ? i % 2 == 0 ? g.C(0xf5a030) : g.C(0xe8641e) : soot); } g.Box(dw - 1, y0 + dh / 2, z0 - U(3), dw + U(2), y0 + dh / 2 + Max(1, U(1)), z0 - 1, gold);
            double pr = R * 0.30; int pt = a.On("breast") ? Max(T, top + U(16)) : top + U(16); Lathe(g, 0, cz + R * 0.35, new double[] { top, pr + 1, top + U(2), pr + 1, top + U(2), pr, pt, pr }, body, 0, (y, t) => (int)(y - top) % Max(8, U(16)) < Max(1, U(1.4)) ? light : body); g.Box(I(pr), top + U(8), I(cz + R * 0.35) - 1, I(pr) + U(4), top + U(9), I(cz + R * 0.35) + 1, gold);
            if (a["top"] < 4) { double kx = -R * 0.42, ky = top, kz = cz - R * 0.35, kr = R * 0.36; byte pot = g.C(0x3f6d8a), pot2 = g.C(0x5b8aa6); Lathe(g, kx, kz, Smooth(new[] { ky, kr * 0.9, ky + kr * 0.6, kr, ky + kr * 1.3, kr * 0.6, ky + kr * 1.5, kr * 0.2 }), pot); Ball(g, kx, ky + kr * 1.6, kz, Max(0.9, kr * 0.2), Max(0.9, kr * 0.2), Max(0.9, kr * 0.2), pot2); Rod(g, kx - kr * 0.8, ky + kr * 0.5, kz, kx - kr * 1.6, ky + kr * 1.2, kz, Max(0.9, kr * 0.2), Max(0.9, kr * 0.13), pot); for (double t = 0; t <= PI; t += 0.12) g.Set((int)Floor(kx + Cos(t) * kr * 0.8), (int)Floor(ky + kr * 1.1 + Sin(t) * kr), (int)Floor(kz), iron); }
            if (a.On("hearth")) { floor = -U(2); int b = I(R * 1.6); g.Box(-b, -U(2), I(cz - R * 2.1), b, 0, I(cz + R * 1.4), dark); for (int x = -b; x < b; x++) for (int z = I(cz - R * 2.1); z < cz + R * 1.4; z++) if (((x + 999) / U(5) + (z + 999) / U(5)) % 2 == 0) g.Set(x, -1, z, tile); }
            if (a.On("tools")) { x0 = -I(R * 1.7); x1 = I(R * 1.7); Tools(); }
        }

        // ---- things ----
        void Candle(double x, double z, double h) { Lathe(g, x, z, new[] { shelf, 2.4 * u, shelf + 1.2 * u, 2 * u, shelf + 1.2 * u, 0.9 * u, shelf + h * 0.5, 0.9 * u, shelf + h * 0.5, 1.7 * u, shelf + h * 0.56, 1.7 * u }, gold); Rod(g, x, shelf + h * 0.55, z, x, shelf + h, z, Max(0.9, 0.9 * u), Max(0.9, 0.9 * u), g.C(0xf0ead8), true); g.Set((int)Floor(x), I(shelf + h), (int)Floor(z), g.C(0xffb93a)); g.Set((int)Floor(x), I(shelf + h) + 1, (int)Floor(z), g.C(0xffe08a)); }
        void OnShelf(int front, bool wall = true)
        {
            int t = a["top"]; if (t == 4) return; double z = front + 1.5 * u; bool flat = a.On("breast"); double z1 = z; int half = (x1 - x0) / 2;
            if (t == 0 || t == 3) { Candle(-half * 0.74, z1, 13 * u); Candle(half * 0.74, z1, 13 * u); }
            if (t == 0) { double r = 5.6 * u; g.Box(I(-r - 2 * u), shelf, I(z1 - 2 * u), I(r + 2 * u), shelf + U(2), I(z1 + 2.4 * u), dark); g.Fill(-r - u, shelf + 2 * u, z1 - 1.6 * u, r + u, shelf + 4 * u + 2.2 * r, z1 + 2 * u, (x, y, zz) => { double q = Sqrt(x * x + Sq(y - shelf - 3 * u - r)) / r; if (q > 1.12 && !(y < shelf + 3 * u + r * 0.6 && Abs(x) < r + u)) return 0; if (zz < z1 - 0.6 * u && q < 0.86) return q < 0.14 || Abs(x) < 0.6 && y > shelf + 3 * u + r && q < 0.72 || Abs(y - shelf - 3 * u - r) < 0.6 && x < 0 && q < 0.5 ? iron : g.C(0xf2eee0); return q < 1.12 && q > 0.86 ? gold : oak[0]; }); Ball(g, 0, shelf + 5 * u + 2.1 * r, z1, 1.3 * u, 1.6 * u, 1.3 * u, gold); }
            if (t == 1) foreach (int s in new[] { -1, 1 }) { Lathe(g, s * half * 0.66, z1, Smooth(new[] { shelf, 2.2 * u, shelf + 2 * u, 1.6 * u, shelf + 7 * u, 3.8 * u, shelf + 12 * u, 1.7 * u, shelf + 14 * u, 2.8 * u }), tile, 0, (y, q) => Abs(y - shelf - 7.4 * u) < 1.2 * u ? tile2 : tile); Lathe(g, s * half * 0.30, z1, Smooth(new[] { shelf, 1.8 * u, shelf + 3 * u, 3 * u, shelf + 6 * u, 1.6 * u, shelf + 7.4 * u, 2.2 * u }), tile2); }
            if (t >= 2) { int b = I(half * (t == 2 ? 0.62 : 0.5)), y0 = shelf + U(t == 2 ? 2 : 8), y1 = Min(y0 + U(26), a.On("breast") ? T - U(6) : y0 + U(26)), zz = a.On("breast") ? BreastFront(y0) : D - 1; if (y1 - y0 < U(8)) return; g.Box(-b, y0, zz - U(1.4), b, y1, zz, gold); if (t == 2) { g.Box(-b + U(2), y0 + U(2), zz - U(1.4), b - U(2), y1 - U(2), zz - U(1.4) + 1, g.C(0xb9cdd4)); g.Fill(-8 * u, y1, zz - U(1.4), 8 * u, y1 + 5 * u, zz, (x, y, q) => Sqrt(Sq(x / 8 / u) + Sq((y - y1) / 5 / u)) < 0.86 + 0.14 * Cos(Atan2(y - y1, x) * 9) ? gold : 0); } else { byte sky = g.C(0x9fb8c4), hill = g.C(0x5f7a48), hill2 = g.C(0x3f5d3c), sun = g.C(0xf1d58a); g.Fill(-b + U(2), y0 + U(2), zz - U(1.4), b - U(2), y1 - U(2), zz - U(1.4) + 1, (x, y, q) => { double v = (y - y0 - U(2)) / (y1 - y0 - 2 * U(2)), h = x / b; return v < 0.30 + 0.10 * Sin(h * 4 + 1) ? hill2 : v < 0.48 + 0.14 * Sin(h * 3 - 1) ? hill : Sq(h - 0.4) * 2 + Sq(v - 0.78) < 0.012 ? sun : sky; }); } }
        }
        int BreastFront(int y) { for (int z = -U(6); z < D; z++) if (g.Get(0, y + 2, z) != 0) return z; return D - 1; }
        void Tools()
        {
            ToolsAt(g.At(0, floor, 0));
        }
        void ToolsAt(Pen g)
        {
            double x = x1 + 9 * u, z = 2 * u; byte handle = gold; Lathe(g, x, z, new[] { 0, 5 * u, 1.4 * u, 4.4 * u }, iron); Rod(g, x, 0, z, x, 30 * u, z, Max(0.9, 0.9 * u), Max(0.9, 0.9 * u), iron, true); Ball(g, x, 31 * u, z, 1.5 * u, 1.5 * u, 1.5 * u, handle); g.Box(I(x - 4 * u), I(25 * u), I(z) - 1, I(x + 4 * u), I(25 * u) + U(1), I(z), iron);
            foreach (int s in new[] { -1, 1 }) { double px = x + s * 3.6 * u; Rod(g, px, 6 * u, z - 1.6, px, 27 * u, z - 1.6, 0.6, 0.6, iron); g.Box(I(px - 1), I(25 * u), I(z - 1.6) - 1, I(px + 1), I(29 * u), I(z - 1.6), handle); if (s < 0) g.Box(I(px - 2.4 * u), I(3 * u), I(z - 2.6), I(px + 2.4 * u), I(8 * u), I(z - 1.6), iron); else { g.Box(I(px - 2 * u), I(3 * u), I(z - 3), I(px + 2 * u), I(8 * u), I(z - 1), g.C(0x8c6a3c)); } } g.Box(I(x - 4 * u), I(25 * u), I(z - 3), I(x + 4 * u), I(25 * u) + 1, I(z), iron);
            double bx = x0 - 11 * u; int bw = U(8), bd = U(6), bh = U(7), zc = U(2); g.Box(I(bx) - bw, 0, zc - bd, I(bx) + bw, bh, zc + bd, oak[1]); g.Box(I(bx) - bw + 1, 1, zc - bd + 1, I(bx) + bw - 1, bh, zc + bd - 1, 0); for (int i = -bw; i < bw; i++) if ((i + 999) % 3 == 0) g.Box(I(bx) + i, 0, zc - bd, I(bx) + i + 1, bh, zc - bd + 1, oak[2]); double lr = Max(1, 1.9 * u); int n = 3; for (int r = 0; r < 3; r++) for (int i = 0; i < n - r + 0; i++) { double lz = zc + (i - (n - r - 1) / 2.0) * lr * 2.05, ly = 1 + lr + r * lr * 1.75 + 2 * u; Rod(g, bx - bw + 1.5, ly, lz, bx + bw - 1.5, ly, lz, lr, lr, g.C(0x5d4330), true); Rod(g, bx - bw + 1, ly, lz, bx - bw + 2, ly, lz, lr, lr, g.C(0xc09a68), true); Rod(g, bx + bw - 2, ly, lz, bx + bw - 1, ly, lz, lr, lr, g.C(0xc09a68), true); }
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
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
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
