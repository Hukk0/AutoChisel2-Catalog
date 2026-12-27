using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class GardenHouseGenerator : IShapeGenerator
{
    public string Name => "GardenHouse";
    public string DisplayName => Lang.L("Garden buildings", "Беседки, оранжереи, колодцы");
    public string Description => Lang.L(
        "Gazebos, a rotunda with columns, a bandstand, an iron birdcage, a rustic summerhouse, greenhouses, a palm house and an orangery, a pergola, a rose arch, a striped tent and a well. Frame, roof, climbing plants, what stands inside, steps, lanterns. Glass has its own colour, so a glass block can be chosen for it.",
        "Беседки, ротонда с колоннами, эстрада, ажурная «клетка», деревенская беседка, теплицы, пальмовый дом и оранжерея, пергола, арка с розами, полосатый шатёр и колодец. Каркас, крыша, вьющиеся растения, что стоит внутри, ступени, фонари. Стекло отдельным цветом, на него можно назначить блок стекла.");

    static readonly string[] Kinds = { "Gazebo|Wooden gazebo|Деревянная беседка", "Rotunda|Rotunda|Ротонда", "Bandstand|Bandstand|Садовая эстрада", "Birdcage|Iron birdcage|Кованая клетка", "Rustic|Rustic, thatched|Деревенская, под соломой", "Greenhouse|Victorian greenhouse|Викторианская теплица", "LeanTo|Lean-to greenhouse|Пристенная теплица", "Palm|Palm house|Пальмовый дом", "Orangery|Orangery|Оранжерея", "Pergola|Pergola|Пергола", "Arch|Rose arch|Арка с розами", "Tent|Striped tent|Полосатый шатёр", "Well|Well|Колодец" };
    static readonly string[] Frames = { "Auto|Auto|Авто", "White|White|Белый", "Green|Dark green|Тёмно-зелёный", "Black|Black iron|Чёрный металл", "Oak|Oak|Дуб", "Dark|Dark oak|Тёмный дуб", "Stone|Light stone|Светлый камень", "Red|Red|Красный", "Blue|Blue|Синий", "Grey|Grey|Серый" };
    static readonly int[] FrameRgb = { 0xefece4, 0x2f5a45, 0x34353c, 0xa57746, 0x64452d, 0xd9d2c2, 0x9c3a30, 0x3c5f8c, 0x8b9096 };
    static readonly string[] Roofs = { "Auto|Auto|Авто", "Slate|Slate|Сланец", "Clay|Terracotta|Терракота", "Patina|Green copper|Медь с патиной", "Shingles|Shingles|Дранка", "Thatch|Thatch|Солома", "Blue|Blue|Синяя", "Red|Red|Красная", "Gold|Gold|Золотая", "White|White|Белая" };
    static readonly int[] RoofRgb = { 0x565c68, 0xb8623e, 0x6fae94, 0x8a6a47, 0xc9a860, 0x3f659c, 0xa83a32, 0xd8a73c, 0xece8de };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("width", "Width, voxels", "Ширина, вокс.", 56, 14, 320), Slider("height", "Height, %", "Высота, %", 100, 70, 160), Slider("deep", "Length, %", "Длина, %", 100, 60, 250), Menu("frame", "Frame", "Каркас", Frames), Menu("roof", "Roof, cloth", "Крыша, ткань", Roofs),
        Menu("climb", "Climbing plants", "Вьюнки", new[] { "Auto|Auto|Авто", "None|None|Нет", "Ivy|Ivy|Плющ", "Red|Red roses|Красные розы", "Pink|Pink roses|Розовые розы", "White|White roses|Белые розы", "Grapes|Grapes|Виноград", "Wisteria|Wisteria|Глициния" }), Menu("inside", "Inside", "Внутри", new[] { "Auto|Auto|Авто", "Empty|Nothing|Ничего", "Table|Table and chairs|Столик и стулья", "Bench|Benches|Скамьи", "Plants|Plants|Растения", "Statue|Urn on a pedestal|Ваза на пьедестале" }),
        Slider("steps", "Steps", "Ступени", 2, 0, 6), Check("lamps", "Lanterns", "Фонари", true), Check("ornament", "Ornament", "Украшения", true), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Garden(new Args(p, Parameters)).Build();

    struct Place { public double D, Al, Half; public int Side; }

    sealed class Garden
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, seed, climb, inside, steps; readonly double u, hk, deep; readonly bool orn; readonly byte f0, f1, f2, r0, r1, r2, glass, glass1, st0, st1, st2, wood0, wood1, wood2, leaf0, leaf1, leaf2, soil, clay, gold, lamp, iron, br0, br1, mo, wh, water, bloom, bloom1, orange, straw1, straw2; readonly bool tiled;
        int pn; double pr, pa, pb;
        public Garden(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; u = a["width"] / 64.0; hk = a["height"] / 100.0; deep = a["deep"] / 100.0; orn = a.On("ornament"); steps = a["steps"]; int f = a["frame"]; if (f == 0) f = new[] { 1, 6, 2, 3, 5, 1, 1, 1, 6, 4, 3, 5, 5 }[kind]; int c = FrameRgb[f - 1]; f0 = g.C(c); f1 = g.C(Tint(c, f == 1 ? 0.93 : 1.16)); f2 = g.C(Tint(c, f == 1 ? 0.82 : 0.76)); int r = a["roof"]; if (r == 0) r = new[] { 1, 3, 3, 3, 5, 1, 1, 1, 1, 4, 1, 7, 4 }[kind]; c = RoofRgb[r - 1]; r0 = g.C(c); r1 = g.C(Tint(c, 1.13)); r2 = g.C(Tint(c, 0.80)); tiled = r != 3 && r != 5 && r != 8;
            glass = g.C(0xb9dce2); glass1 = g.C(0xd3ecef); st0 = g.C(0xc3bcae); st1 = g.C(0xd2ccbf); st2 = g.C(0xa49d90); wood0 = g.C(0x9d7347); wood1 = g.C(0xb0855a); wood2 = g.C(0x765333); leaf0 = g.C(0x4d7d3c); leaf1 = g.C(0x659a4c); leaf2 = g.C(0x3a6431); soil = g.C(0x5b4030); clay = g.C(0xb8683f); gold = g.C(0xd6a63f); lamp = g.C(0xffd873); iron = g.C(0x36373d); br0 = g.C(0xa2543f); br1 = g.C(0xb1654d); mo = g.C(0xcbbfa9); wh = g.C(0xf1eee6); water = g.C(0x4f94b4); orange = g.C(0xe88b2a); straw1 = g.C(0xd8ba76); straw2 = g.C(0xb09050);
            climb = a["climb"]; if (climb == 0) climb = new[] { 1, 1, 1, 4, 2, 1, 1, 1, 1, 7, 3, 1, 1 }[kind]; int b = new[] { 0, 0, 0, 0xc23a3f, 0xe38aa6, 0xf6f0ea, 0x6a3f86, 0xa98bd0 }[climb]; bloom = g.C(b == 0 ? 0x86b45c : b); bloom1 = g.C(b == 0 ? 0x7aa852 : Tint(b, climb == 5 ? 0.9 : 1.2)); inside = a["inside"]; if (inside == 0) inside = new[] { 2, 5, 1, 2, 3, 4, 4, 4, 4, 3, 3, 2, 1 }[kind];
        }
        static int I(double v) => (int)Round(v);
        static double Frac(double v) => v - Floor(v);
        double Px => 1 / u;
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double ra, double rb, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, ra * u), Max(0.6, rb * u), c, flat);
        void O(double x, double y, double z, double r, byte c) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, r * u), Max(0.8, r * u), c);
        void L(double x, double z, double[] prof, byte c, Func<double, double, byte> paint = null) { var q = (double[])prof.Clone(); for (int i = 0; i < q.Length; i++) q[i] = i % 2 == 1 ? Max(0.7, q[i] * u) : q[i] * u; Lathe(g, x * u, z * u, q, c, 0, paint == null ? null : (y, t) => paint(y / u, t)); }

        // ---- the plan: a circle, a polygon with side 0 in front, or a rectangle ----
        void Circle(double r) { pn = 0; pr = r; }
        void Ngon(int n, double r) { pn = n; pr = r; }
        void Rect(double ax, double bz) { pn = -1; pa = ax; pb = bz; pr = Max(ax, bz); }
        Place At(double x, double z)
        {
            var p = new Place(); if (pn == 0) { double q = Sqrt(x * x + z * z); p.D = q - pr; p.Al = Atan2(x, -z) * pr; p.Half = PI * pr; return p; }
            if (pn < 0) { double dx = Abs(x) - pa, dz = Abs(z) - pb; if (dx > dz) { p.Side = x > 0 ? 1 : 3; p.D = dx; p.Al = z; p.Half = pb; } else { p.Side = z < 0 ? 0 : 2; p.D = dz; p.Al = x; p.Half = pa; } return p; }
            double st = 2 * PI / pn; int s = (int)Floor(Atan2(x, -z) / st + 0.5 + pn) % pn; double c = s * st; p.Side = s; p.D = x * Sin(c) - z * Cos(c) - pr; p.Al = x * Cos(c) + z * Sin(c); p.Half = (pr + p.D) * Tan(PI / pn); return p;
        }
        void Ring(double outTo, double inTo, double y0, double y1, Func<Place, double, int> f, double cx = 0, double cz = 0) { double e = (pr + outTo) / (pn > 0 ? Cos(PI / pn) : 1); int m = (int)Ceiling(e * u) + 1, lo = I(y0 * u), hi = Max(lo + 1, I(y1 * u)); for (int i = -m; i < m; i++) for (int k = -m; k < m; k++) { var p = At((i + 0.5) / u, (k + 0.5) / u); if (p.D > outTo || p.D < -inTo) continue; for (int y = lo; y < hi; y++) { int c = f(p, (y + 0.5) / u); if (c > 0) g.Set(I(cx * u) + i, y, I(cz * u) + k, (byte)c); else if (c < 0) g.Set(I(cx * u) + i, y, I(cz * u) + k, 0); } } }
        void Corners(double back, Action<double, double, int> f) { double st = 2 * PI / pn, rr = (pr - back) / Cos(PI / pn); for (int s = 0; s < pn; s++) { double c = (s + 0.5) * st; f(Sin(c) * rr, -Cos(c) * rr, s); } }
        // a roof over the plan: shape gives the height 0..1 for the way 0..1 from the eaves to the middle
        void Roof(double eave, double y0, double h, Func<double, double> shape, double thick, Func<Place, double, double, int> paint = null)
        {
            double e = (pr + eave) / (pn > 0 ? Cos(PI / pn) : 1); int m = (int)Ceiling(e * u) + 1; double full = (pn < 0 ? Min(pa, pb) : pr) + eave, one = 1.2 / u / full; for (int i = -m; i < m; i++) for (int k = -m; k < m; k++) { var p = At((i + 0.5) / u, (k + 0.5) / u); if (p.D > eave) continue; double q = Min(1, (eave - p.D) / full), yt = y0 + h * shape(q), yb = Min(yt - Max(thick, 1.05 / u), y0 + h * shape(Max(0, q - one)) - 1.05 / u); if (q < one) yb = Min(yt - Max(thick, 1.05 / u), y0); for (int y = (int)Floor(yb * u + 0.5); y < Max((int)Floor(yb * u + 0.5) + 1, I(yt * u)); y++) { int c; if (paint != null) c = paint(p, (y + 0.5) / u, q); else { bool hip = pn > 0 && p.Half - Abs(p.Al) < Max(1.0, 0.8 * Px); double row = (y + 0.5) / u / Max(2.6, 2.01 * Px); c = hip ? r2 : tiled ? (((int)Floor(p.Al / Max(3.2, 3 * Px) + 500 + (int)row % 2 * 0.5) * 3 + (int)row) % 5 == 0 ? r1 : (int)row % 2 == 0 ? r0 : r1) == r1 ? (int)row % 2 == 0 ? r1 : r0 : r0 : Frac(p.Al / Max(6, 4 * Px)) < 0.16 ? r2 : (int)Floor(row / 3) % 2 == 0 ? r0 : r1; } if (c > 0) g.Set(i, y, k, (byte)c); } }
        }
        static double Straight(double q) => q;
        static double Bell(double q) => q < 0.16 ? q * 0.55 : 0.088 + (q - 0.16) * 0.912 / 0.84;
        static double Concave(double q) => Pow(q, 1.6);
        static double Ogee(double q) => q < 0.55 ? 0.62 * Sqrt(1 - Sq(1 - q / 0.55)) : 0.62 + 0.38 * Pow((q - 0.55) / 0.45, 2);
        static double Dome(double q) => Sqrt(Max(0, 1 - Sq(1 - q)));

        // ---- floor and steps ----
        double Base(double rise, bool stone, double grow)
        {
            int n = steps; if (n == 0) { Ring(grow, 999, 0, 2, (p, y) => stone ? st1 : Frac((p.Al + 200) / 5) < 0.12 ? wood2 : wood0); return 2; } double keep = pr, ka = pa, kb = pb; for (int i = 0; i < n; i++) { double o = grow + (n - 1 - i) * 3.6; Ring(o, 999, i * rise, (i + 1) * rise, (p, y) => p.D > o - Max(1.2, Px) ? stone ? st2 : wood2 : stone ? Hash((int)Floor((p.Al + 500) / 7), i, seed) > 0.5 ? st1 : st0 : wood0); } double top = n * rise; F(-pr - grow, top - Max(1, Px), -pr - grow, pr + grow, top, pr + grow, (x, y, z) => { var p = At(x, z); if (p.D > grow - 1.4) return 0; if (stone) { double q = Sqrt(x * x + z * z); return orn && Abs(q - pr * 0.55) < Max(0.8, 0.6 * Px) || orn && Abs(q - pr * 0.28) < Max(0.8, 0.6 * Px) ? st2 : ((int)Floor(x / 6 + 100) + (int)Floor(z / 6 + 100)) % 2 == 0 ? st0 : st1; } return Frac(x / Max(4, 3 * Px) + 0.5) < 0.22 ? wood2 : (int)Floor(x / Max(4, 3 * Px) + 100.5) % 2 == 0 ? wood0 : wood1; }); return top;
        }
        // railing between the posts, open on side 0
        void Rail(double y, double h, double d, int style) => Ring(0, 3, y, y + h + 1.6, (p, yy) => { if (p.Side == 0 && pn != 0 || pn == 0 && Abs(p.Al) < pr * 0.42) return 0; double v = yy - y, m = Abs(p.D + d); if (v > h) return m < 1.3 ? f1 : 0; if (m > Max(0.7, 0.55 * Px)) return 0; if (v > h - Max(1.2, Px) || v > 1.6 && v < 1.6 + Max(1.2, Px)) return f0; if (v < 1.6) return 0; double st = Max(style == 1 ? 8 : 3.2, (style == 1 ? 6.01 : 2.01) * Px), q = Frac((p.Al + 400) / st + 0.5 * 0); if (style == 1) { double w = Frac((p.Al + v) / st), w2 = Frac((p.Al - v + 400) / st); return w < 1.8 * Px / st || w2 < 1.8 * Px / st ? f0 : 0; } return q < Max(0.36, 1.01 * Px / st) ? style == 2 && v > h * 0.4 && v < h * 0.62 ? f1 : f0 : 0; });
        void Lantern(double x, double y, double z) { if (!a.On("lamps")) return; Bx(x - 0.5, y - 1, z - 0.5, x + 0.5, y + 4, z + 0.5, iron); Bx(x - 2.2, y - 2, z - 2.2, x + 2.2, y - 1, z + 2.2, iron); Bx(x - 1.6, y - 6.4, z - 1.6, x + 1.6, y - 2, z + 1.6, lamp); Bx(x - 2.2, y - 7.4, z - 2.2, x + 2.2, y - 6.4, z + 2.2, iron); }

        // ---- plants ----
        void Leaves(double x, double y, double z, double r, int salt) { double q0 = Max(r, 1.3 * Px); F(x - q0 - 1, y - q0 - 1, z - q0 - 1, x + q0 + 1, y + q0 + 1, z + q0 + 1, (px, py, pz) => { if (py < 0) return 0; double q = Sqrt(Sq(px - x) + Sq(py - y) + Sq(pz - z)) / q0; int ix = I(px * u), iy = I(py * u), iz = I(pz * u); double h = Hash(ix * 3 + iy, iz * 5 + iy * 7, seed + salt); if (q > 0.72 + h * 0.36) return 0; double fl = Hash(ix / 2 * 7 + iz / 2, iy / 2 * 3 + 11, seed + salt); return q > 0.55 && climb > 2 && climb < 6 && fl > 0.80 ? fl > 0.9 ? bloom : bloom1 : h > 0.66 ? leaf1 : h > 0.26 ? leaf0 : leaf2; }); }
        void Climb(double x0, double y0, double z0, double x1, double y1, double z1, double r, double full)
        {
            if (climb == 1) return; double len = Sqrt(Sq(x1 - x0) + Sq(y1 - y0) + Sq(z1 - z0)); int n = Max(2, I(len / Max(1.8, r * 0.9))); for (int i = 0; i <= n; i++) { double t = i / (double)n, k = Noise(t * n * 0.35 + x0 * 0.31 + 60, z0 * 0.27 + y0 * 0.11 + 60, seed); if (k > full) continue; double j = 1.0 * (Hash(i, I(x0 + z0), seed) - 0.5) * 2; Leaves(x0 + (x1 - x0) * t + j, y0 + (y1 - y0) * t, z0 + (z1 - z0) * t - j, r * (0.7 + 0.6 * Hash(i, 7, seed)), i); if (climb >= 6 && y1 - y0 < len * 0.5 && Hash(i, 13, seed) > 0.42) Bunch(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t - r, z0 + (z1 - z0) * t, i); }
        }
        void Bunch(double x, double y, double z, int i) { double h = climb == 7 ? 6 + 5 * Hash(i, 3, seed) : 5; L(x, z, new[] { y - h, 0.7, y - h * 0.5, climb == 7 ? 1.5 : 1.8, y + 0.6, 1.9 }, bloom, (yy, t) => (int)Floor(yy * u + t * 2) % 3 == 0 ? bloom1 : bloom); }
        void Pot(double x, double y, double z, double s, int what)
        {
            if (what == 0) { Bx(x - 4 * s, y, z - 4 * s, x + 4 * s, y + 7 * s, z + 4 * s, wh); Bx(x - 3 * s, y + 6 * s, z - 3 * s, x + 3 * s, y + 7 * s, z + 3 * s, soil); foreach (int i in new[] { -1, 1 }) foreach (int k in new[] { -1, 1 }) Bx(x + i * 4 * s - 0.6, y, z + k * 4 * s - 0.6, x + i * 4 * s + 0.6, y + 8.4 * s, z + k * 4 * s + 0.6, f2); R(x, y + 7 * s, z, x, y + 17 * s, z, 0.9 * s, 0.8 * s, wood2, true); double cy = y + 20 * s, r = 6.4 * s; F(x - r - 1, cy - r - 1, z - r - 1, x + r + 1, cy + r + 1, z + r + 1, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(py - cy) + Sq(pz - z)) / r, h = Hash(I(px * u) * 3 + I(py * u), I(pz * u) * 5 + I(py * u) * 7, seed); if (q > 0.86 + 0.2 * h) return 0; double o = Hash(I(px * u) / 2 * 5 + I(pz * u) / 2, I(py * u) / 2 * 3, seed + 3); return q > 0.72 && o > 0.88 ? orange : h > 0.66 ? leaf1 : h > 0.25 ? leaf0 : leaf2; }); return; }
            L(x, z, new[] { y, 2.4 * s, y + 5 * s, 3.8 * s, y + 5.2 * s, 4.4 * s, y + 6.6 * s, 4.4 * s }, clay); L(x, z, new[] { y + 6 * s, 3.2 * s, y + 6.8 * s, 3.2 * s }, soil); if (what == 1) { double top = y + 19 * s; R(x, y + 6 * s, z, x, top, z, 1.0 * s, 0.8 * s, wood2); for (int i = 0; i < 9; i++) { double t = i * 2 * PI / 9 + 0.3; double px = x, py = top, pz = z; for (int k = 1; k <= 7; k++) { double v = k / 7.0, nx = x + Cos(t) * v * 10 * s, nz = z + Sin(t) * v * 10 * s, ny = top + (3.4 * Sin(v * 2.0) - 5.5 * v * v * v) * s; R(px, py, pz, nx, ny, nz, 0.8 * s, 0.7 * s, (i + k) % 3 == 0 ? leaf1 : leaf0); px = nx; py = ny; pz = nz; } } } else { for (int i = 0; i < 7; i++) { double t = i * 0.9 + seed; R(x, y + 6 * s, z, x + Cos(t) * 4 * s, y + (11 + i % 3 * 2) * s, z + Sin(t) * 4 * s, 0.7 * s, 0.6 * s, leaf1); Leaves(x + Cos(t) * 4 * s, y + (11 + i % 3 * 2) * s, z + Sin(t) * 4 * s, 2.0 * s, i + 40); } if (what == 3) for (int i = 0; i < 5; i++) O(x + 3.6 * s * Cos(i * 1.26), y + 13 * s, z + 3.6 * s * Sin(i * 1.26), 1.0 * s, i % 2 == 0 ? gold : bloom); }
        }
        void Bed(double x0, double x1, double y, double z0, double z1, int what) { Bx(x0, y, z0, x1, y + 5, z1, wood0); Bx(x0 + 1, y + 4, z0 + 1, x1 - 1, y + 5, z1 - 1, soil); Bx(x0, y + 2, z0 - 0.1, x1, y + 2 + Px, z0 + 1, wood2); int row = 0; for (double x = x0 + 3; x < x1 - 1.6; x += Max(4.4, 3.01 * Px), row++) for (double z = z0 + 2.6; z < z1 - 1.4; z += Max(4, 3.01 * Px)) { int k = (row + what) % 4; if (k == 0) { O(x, y + 6.4, z, 1.7, leaf1); O(x, y + 7.2, z, 0.9, g.C(0x9cc46c)); } else if (k == 1) { R(x, y + 5, z, x, y + 14, z, 0.5, 0.5, leaf0); O(x + 0.8, y + 10, z, 1.0, g.C(0xc93b30)); O(x - 0.6, y + 13, z, 1.4, leaf1); O(x - 0.8, y + 7.6, z, 1.0, g.C(0xd9532f)); } else if (k == 2) { R(x, y + 5, z, x, y + 9, z, 0.6, 0.6, leaf1); O(x, y + 9.4, z, 1.2, gold); } else { R(x, y + 5, z, x + 0.8, y + 9, z, 0.6, 0.6, leaf0); R(x, y + 5, z, x - 1.2, y + 8, z + 0.6, 0.6, 0.6, leaf1); } } }

        // ---- what stands inside ----
        void Inside(double y, double r)
        {
            if (inside == 1) return; if (inside == 5) { L(0, 0, new[] { y, 7.6, y + 2, 7.6, y + 3, 5.8, y + 14, 5.4, y + 15, 7.0, y + 17, 7.0, y + 17.4, 2.6, y + 19, 2.0, y + 21, 3.6, y + 25, 6.4, y + 29, 7.0, y + 30, 7.8, y + 31, 7.8 }, st1, (yy, t) => yy > y + 17 ? Frac(t / (2 * PI) * 12) < 0.4 ? st0 : st1 : yy < y + 3 ? st2 : st1); Leaves(0, y + 32, 0, 6, 5); for (int i = 0; i < 6; i++) O(5 * Cos(i), y + 34 + i % 2, 5 * Sin(i), 1.3, i % 2 == 0 ? bloom : wh); return; }
            if (inside == 2) { L(0, 0, new[] { y, 4.4, y + 1.4, 4.0, y + 2, 1.4, y + 12, 1.4, y + 13, 7.6, y + 14.6, 8.4 }, f0); L(1, 0, new[] { y + 14.6, 1.6, y + 17, 2.0, y + 18, 1.2 }, clay); Leaves(1, y + 19.4, 0, 1.8, 3); L(-4, 2, new[] { y + 14.6, 1.6, y + 15.4, 1.8 }, wh); foreach (int s in new[] { -1, 1 }) Chair(s * 13.5, y, 0, s); return; }
            if (inside == 3 && pn > 0) { Ring(-3.4, 9, y, y + 9, (p, yy) => { if (p.Side == 0) return 0; double v = yy - y; if (v > 7.4) return p.D < -4 ? Frac((p.D + 40) / 2.4) < 0.2 ? wood2 : wood0 : wood0; return p.D < -7 && p.D > -7 - Max(1.6, Px) && (Abs(p.Al) > p.Half - 3 || Abs(p.Al) < 1) ? wood2 : 0; }); return; }
            if (inside == 3) { foreach (int s in new[] { -1, 1 }) { double x = s * (r - 5); Bx(x - 3, y + 7.4, -r * 0.5, x + 3, y + 9, r * 0.5, wood0); Bx(x + s * 2.4 - 0.6, y + 9, -r * 0.5, x + s * 2.4 + 0.8, y + 17, r * 0.5, wood1); foreach (int t in new[] { -1, 1 }) Bx(x - 2.4, y, t * r * 0.42 - 1, x + 2.4, y + 7.4, t * r * 0.42 + 1, wood2); } return; }
            for (int i = 0; i < 6; i++) { double t = i * PI / 3 + PI / 6; if (Abs(Sin(t)) * r < 6 && Cos(t) > 0) continue; Pot(Sin(t) * r * 0.62, y, -Cos(t) * r * 0.62, 0.8, i % 4); }
        }
        void Chair(double x, double y, double z, int s) { Bx(x - 4, y + 8, z - 4, x + 4, y + 9.6, z + 4, f0); foreach (int i in new[] { -1, 1 }) foreach (int k in new[] { -1, 1 }) Bx(x + i * 3.4 - 0.6, y, z + k * 3.4 - 0.6, x + i * 3.4 + 0.6, y + (i == s ? 19 : 8), z + k * 3.4 + 0.6, f0); double bx = x + s * 3.4; Bx(bx - 0.6, y + 17.4, z - 4, bx + 0.6, y + 19.4, z + 4, f1); Bx(bx - 0.5, y + 13, z - 3.4, bx + 0.5, y + 13 + Max(1, Px), z + 3.4, f0); }

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)(Pow(a["width"], 2.6) * hk * Max(1, deep) * 0.5)); switch (kind) { case 0: Gazebo(); break; case 1: Rotunda(); break; case 2: Bandstand(); break; case 3: Birdcage(); break; case 4: Rustic(); break; case 5: Greenhouse(); break; case 6: LeanTo(); break; case 7: PalmHouse(); break; case 8: Orangery(); break; case 9: Pergola(); break; case 10: Arch(); break; case 11: Tent(); break; default: Well(); break; }
            Level(g.S); Crumbs(g.S, 5); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }

        void Finial(double y, double s, byte c) => L(0, 0, new[] { y, 1.8 * s, y + 1.4 * s, 1.0 * s, y + 3 * s, 2.0 * s, y + 5 * s, 1.0 * s, y + 9 * s, 0.6 * s }, c);
        void Gazebo()
        {
            Ngon(8, 24); double y0 = Base(2.2, false, 3), H = 40 * hk, yt = y0 + H; Corners(0.8, (x, z, s) => { Bx(x - 1.8, y0, z - 1.8, x + 1.8, yt, z + 1.8, f0); Bx(x - 2.4, y0, z - 2.4, x + 2.4, y0 + 3, z + 2.4, f1); Bx(x - 2.4, y0 + 15, z - 2.4, x + 2.4, y0 + 17, z + 2.4, f1); Bx(x - 2.4, yt - 7, z - 2.4, x + 2.4, yt - 5.4, z + 2.4, f1); if (s % 2 == 0) Climb(x, y0, z, x, yt, z, 2.8, 0.64); }); Rail(y0, 13, 0.8, orn ? 1 : 0);
            Ring(1.0, 2.4, yt - 5, yt, (p, y) => y > yt - 4 ? p.D > 0.2 && Frac(p.Al / Max(3, 2.01 * Px)) < 0.5 && y < yt - 2.4 ? 0 : f0 : p.D < 0.4 && p.D > -2 ? f1 : 0); if (orn) Ring(-0.2, 1.4, yt - 14, yt - 5, (p, y) => { double e = p.Half - Abs(p.Al) - 1.6, v = yt - 5 - y; double q = Sqrt(Sq(e - 9) + Sq(v - 9)); return e > 0 && e < 9 && v < 9 && q > 8 && (q < 8 + Max(1.1, 1.1 * Px) || Frac((e - v + 40) / Max(3.4, 3 * Px)) < 0.4) ? f0 : v < Max(1.3, Px) ? f0 : 0; });
            Climb(-20, yt - 1, -20, 20, yt - 1, -20, 2.6, 0.5); double rh = 19 * hk; Roof(4.4, yt - 0.6, rh, Bell, 2.4); double cy = yt + rh * 0.76; Ngon(8, 5.4); Ring(0, 99, cy, cy + 8, (p, y) => y > cy + 6.6 || p.Half - Abs(p.Al) < 1.1 ? f0 : p.D > -1.4 ? Frac(y / Max(2, 2.01 * Px)) < 0.5 ? f1 : f2 : 0); Roof(2.0, cy + 8, 8, Concave, 1.6); Finial(cy + 14.2, 0.9, gold); Ngon(8, 24); Inside(y0, 20); Lantern(0, yt - 3 + 0, 0); if (a.On("lamps")) { Bx(-0.5, yt - 2, -0.5, 0.5, yt + rh * 0.8, 0.5, iron); }
        }
        void Column(double x, double z, double y0, double y1, double r) { double h = y1 - y0; Bx(x - r * 1.5, y0, z - r * 1.5, x + r * 1.5, y0 + 1.6, z + r * 1.5, f0); L(x, z, new[] { y0 + 1.6, r * 1.45, y0 + 3, r * 1.4, y0 + 3.4, r * 1.05, y0 + 4, r, y0 + h * 0.4, r, y1 - 6, r * 0.82, y1 - 5.6, r * 1.05, y1 - 4.6, r * 0.9, y1 - 1.6, r * 1.4 }, f0, (y, t) => y > y0 + 4 && y < y1 - 6 && Frac(t / (2 * PI) * 8) < 0.3 ? f1 : y > y1 - 4.6 && y < y1 - 1.6 && orn && Frac(t / (2 * PI) * 6) < 0.4 ? f2 : f0); Bx(x - r * 1.6, y1 - 1.6, z - r * 1.6, x + r * 1.6, y1, z + r * 1.6, f1); }
        void Rotunda()
        {
            Circle(22); double y0 = Base(2.4, true, 6), H = 42 * hk, yt = y0 + H; for (int i = 0; i < 8; i++) { double t = (i + 0.5) * PI / 4; Column(Sin(t) * 22, -Cos(t) * 22, y0, yt, 2.6); if (i % 3 == 0) Climb(Sin(t) * 22, y0, -Cos(t) * 22, Sin(t) * 22, yt, -Cos(t) * 22, 3.2, 0.6); }
            Ring(4.0, 4, yt, yt + 9, (p, y) => { double v = y - yt; if (v < 3) return p.D < 2.8 && p.D > -3 ? f0 : 0; if (v < 6) return p.D < 2.4 && p.D > -3 ? orn && Frac(p.Al / Max(8, 5 * Px)) < 0.44 && p.D > 1.6 ? gold : f1 : 0; if (v < 7.4) return p.D < 3.2 && p.D > -3 ? p.D > 2.2 && Frac(p.Al / Max(2.6, 2.01 * Px)) < 0.5 ? f2 : f0 : 0; return p.D < 4 && p.D > -3 ? f1 : 0; }); Roof(1.6, yt + 9, 22 * hk, Dome, 2.2, (p, y, q) => q < 0.012 ? f0 : Abs(Frac(p.Al / (2 * PI * 22) * 16 + 0.5) - 0.5) < 0.07 + 0.4 * Px / Max(3, 30 * (1 - q)) && q < 0.8 ? r2 : (int)Floor(q * 9) % 2 == 0 ? r0 : r1); double cy = yt + 9 + 22 * hk; L(0, 0, new[] { cy - 1.4, 5, cy + 1, 4.6, cy + 1.4, 3.2, cy + 7, 3.2, cy + 7.4, 4.4, cy + 8.6, 4.4, cy + 12, 2.0, cy + 14, 0.8 }, f0, (y, t) => y > cy + 8.6 ? r0 : y > cy + 1.4 && y < cy + 7 && Frac(t / (2 * PI) * 6) < 0.5 ? f2 : f0); Inside(y0, 16);
        }
        void Bandstand()
        {
            Ngon(8, 25); int n = Max(1, steps); double yb = 3 + n * 2.2; Ring(3, 999, 0, yb, (p, y) => p.D > 2 - (y > yb - 2 || y < 2 ? 1 : 0) || p.D < 1.6 ? y > yb - 2 ? st1 : p.D > 0.8 ? y < 2 ? st2 : p.Half - Abs(p.Al) < 2.4 || Abs(p.Al) < 0.01 ? st1 : ((int)Floor(y / 3) + (int)Floor(p.Al / 6 + 50)) % 2 == 0 ? st0 : st1 : y > yb - 2 ? wood0 : st0 : 0); F(-26, yb - Max(1, Px), -26, 26, yb, 26, (x, y, z) => At(x, z).D < 0.6 ? Frac(x / Max(4, 3 * Px) + 0.5) < 0.2 ? wood2 : wood0 : 0); for (int i = 0; i < n + 1; i++) Bx(-8, 0, -28 - (n - i) * 3.2 - 3.2, 8, (i + 1) * yb / (n + 1), -27, i % 2 == 0 ? st0 : st1);
            double y0 = yb, H = 38 * hk, yt = y0 + H; Corners(0.6, (x, z, s) => { L(x, z, new[] { y0, 2.6, y0 + 2, 2.6, y0 + 3, 1.7, y0 + 13, 1.7, y0 + 14, 2.4, y0 + 15, 1.3, yt - 8, 1.1, yt - 7, 2.2, yt - 6, 1.4, yt + 1.4, 1.4 }, f0, (y, t) => y > y0 + 13 && y < y0 + 15 || y > yt - 7.6 && y < yt - 6.2 ? gold : f0); if (s % 2 == 1) Climb(x, y0, z, x, yt, z, 2.8, 0.6); }); Rail(y0, 12, 0.6, 2);
            Ring(0.2, 1.6, yt - 12, yt, (p, y) => { double e = p.Half - Abs(p.Al), v = yt - y; if (v < 2.4) return f0; if (v < 3.4 + Px * 0.4) return gold; double q = Sqrt(Sq(e - 1) + Sq(v - 3)), an = Atan2(v - 3, e); if (e > 11 || v > 11) return 0; double r = 9.4; return Abs(q - r * 0.92) < 0.56 * Px + 0.3 && orn || Abs(Sqrt(Sq(e - 4.6) + Sq(v - 6)) - 2.2) < 0.5 * Px + 0.3 ? f0 : 0; });
            if (orn) Ring(2.6, 0, yt - 3, yt + 1.4, (p, y) => p.D > 1.8 - Px * 0.4 && y > yt - 2.4 * Abs(Sin(p.Al / 3.4)) - 0.6 ? f1 : 0); Ring(2.6, 4, yt, yt + 2.6, (p, y) => f0); double rh = 22 * hk; Roof(3.4, yt + 2.4, rh, Ogee, 2.2); L(0, 0, new[] { yt + rh + 1.4, 1.6, yt + rh + 4, 2.4, yt + rh + 6, 1.0, yt + rh + 14, 0.6 }, gold); Bx(0, yt + rh + 11, -0.5, 7, yt + rh + 13, 0.5, gold); Bx(-3, yt + rh + 11.6, -0.5, 0, yt + rh + 12.4, 0.5, gold); Inside(y0, 20); Lantern(0, yt - 2, 0); if (a.On("lamps")) Bx(-0.5, yt, -0.5, 0.5, yt + rh, 0.5, iron);
        }
        void Birdcage()
        {
            Circle(20); double y0 = Base(2, true, 5), H = 32 * hk, yt = y0 + H, rh = 22 * hk; int n = 12; for (int i = 0; i < n; i++) { double t = (i + 0.5) * 2 * PI / n, sx = Sin(t), cz = -Cos(t); R(sx * 20, y0, cz * 20, sx * 20, yt, cz * 20, 0.9, 0.9, f0); double px = sx * 20, py = yt, pz = cz * 20; for (int k = 1; k <= 12; k++) { double q = k / 12.0 * PI / 2; double nx = sx * (20 * Cos(q) + 0.8), ny = yt + rh * Sin(q), nz = cz * (20 * Cos(q) + 0.8); R(px, py, pz, nx, ny, nz, 0.9, 0.9, f0); px = nx; py = ny; pz = nz; } if (i % 3 == 0) { Climb(sx * 20, y0, cz * 20, sx * 20, yt, cz * 20, 2.6, 0.72); Climb(sx * 20, yt, cz * 20, sx * 14, yt + rh * 0.72, cz * 14, 2.6, 0.62); } }
            foreach (double v in new[] { 1.0, 12, H - 8, H - 1 }) Ring(0.9, 0.9, y0 + v, y0 + v + Max(1.2, Px), (p, y) => Abs(p.Al) < 5.4 && v < H - 9 ? 0 : v == 12 || v > H - 2 ? f1 : f0); if (orn) { Ring(0.6, 0.6, y0 + 2, y0 + 12, (p, y) => { if (Abs(p.Al) < 5.2) return 0; double w = 2 * PI * 20 / 12, q = Frac(p.Al / w) - 0.5 + 0.0; double ax = Abs(q) * w, v = y - y0 - 7; double r = Sqrt(ax * ax + v * v); return Abs(r - 3.4) < 0.5 * Px + 0.35 ? f0 : 0; }); Ring(0.6, 0.6, yt - 8, yt - 1, (p, y) => { double w = Max(6, 6.01 * Px), q = Abs(Frac(p.Al / w + (y - yt) / w) - 0.5), q2 = Abs(Frac(p.Al / w - (y - yt) / w) - 0.5); return Min(q, q2) < 0.72 * Px / w + 0.04 ? f0 : 0; }); } foreach (double q in new[] { 0.52, 1.05 }) { Circle(20 * Cos(q) + 0.8); Ring(0.9, 0.9, yt + rh * Sin(q), yt + rh * Sin(q) + Max(1.2, Px), (p, y) => f0); } Circle(20); L(0, 0, new[] { yt + rh - 1, 2.2, yt + rh + 1.4, 3.4, yt + rh + 3, 1.4, yt + rh + 5, 2.6, yt + rh + 7.4, 2.6, yt + rh + 9, 0.8, yt + rh + 13, 0.6 }, f1); foreach (int s in new[] { -1, 1 }) R(s * 5.4, y0, -19.4, s * 5.4, yt - 8, -19.4, 0.9, 0.9, f0); Inside(y0, 16); Lantern(0, yt + rh * 0.45, 0); if (a.On("lamps")) Bx(-0.5, yt + rh * 0.45, -0.5, 0.5, yt + rh, 0.5, iron);
        }
        void Rustic()
        {
            Ngon(6, 21); double y0 = Base(2, true, 4), H = 36 * hk, yt = y0 + H; Corners(0, (x, z, s) => { R(x, y0, z, x, yt, z, 2.0, 1.8, f0, true); O(x, y0 + H * 0.36, z, 2.6, f2); O(x * 1.02, y0 + H * 0.7, z * 1.02, 2.3, f1); double st = 2 * PI / 6, an = (s + 0.5) * st; foreach (int q in new[] { -1, 1 }) { double t2 = an + q * st * 0.5; double tx = Sin(an + q * st) * 24.2, tz = -Cos(an + q * st) * 24.2; R(x, yt - 12, z, x + (tx - x) * 0.34, yt - 1, z + (tz - z) * 0.34, 1.2, 1.0, f1); } if (s % 2 == 0) Climb(x, y0, z, x, yt - 9, z, 2.8, 0.66); }); Corners(0, (x, z, s) => { double st = 2 * PI / 6, t = (s + 1.5) * st; double x1 = Sin(t) * 24.2, z1 = -Cos(t) * 24.2; R(x, yt, z, x1, yt, z1, 1.8, 1.8, f0); if (s == 5) return; R(x, y0 + 13, z, x1, y0 + 13, z1, 1.3, 1.3, f1); R(x, y0 + 4, z, x1, y0 + 4, z1, 1.0, 1.0, f1); int n = 4; for (int i = 0; i < n; i++) { double q0 = i / (double)n, q1 = (i + 1) / (double)n; R(x + (x1 - x) * (i % 2 == 0 ? q0 : q1), y0 + 4, z + (z1 - z) * (i % 2 == 0 ? q0 : q1), x + (x1 - x) * (i % 2 == 0 ? q1 : q0), y0 + 13, z + (z1 - z) * (i % 2 == 0 ? q1 : q0), 0.8, 0.8, f0); } });
            double rh = 27 * hk; bool thatch = !tiled && a["roof"] is 0 or 5; Circle(24.2); Roof(6, yt - 3, rh, q => Pow(q, 0.92), 5, thatch ? (p, y, q) => { double row = (y - yt) / 5.4; double h = Hash(I(p.Al * u / 1.4), (int)Floor(row), seed); if (q < 0.05 + 0.03 * h) return y < yt - 4 ? 0 : straw2; return Frac(row) < 0.22 ? straw2 : h > 0.66 ? straw1 : r0; } : (Func<Place, double, double, int>)null); L(0, 0, new[] { yt + rh - 7, 6.0, yt + rh - 4, 5.0, yt + rh - 1, 3.4, yt + rh + 2, 2.2, yt + rh + 3, 1.4 }, thatch ? straw2 : r2); R(0, yt + rh + 2, 0, 0, yt + rh + 9, 0, 0.8, 0.7, f2); O(0, yt + rh + 9, 0, 1.4, f1); Ngon(6, 21); if (inside == 3) { for (int i = 1; i < 6; i++) { double t = i * PI / 3; double x = Sin(t) * 13, z = -Cos(t) * 13; L(x, z, new[] { y0, 3.4, y0 + 8, 3.2 }, f0, (y, q) => y > y0 + 7.4 ? wood1 : f0); L(x, z, new[] { y0 + 8 - Px, 2.4, y0 + 8, 2.4 }, wood1); } L(0, 0, new[] { y0, 3.0, y0 + 11, 2.6, y0 + 11.4, 7.4, y0 + 13, 7.4 }, f1, (y, q) => y > y0 + 11.2 ? wood0 : f0); } else Inside(y0, 16); Lantern(0, yt - 2, 0); if (a.On("lamps")) Bx(-0.5, yt, -0.5, 0.5, yt + rh * 0.8, 0.5, iron);
        }

        // ---- glass houses ----
        int Glazed(double al, double y, double step, double rowH, double y0) { double w = Max(0.9, Px) / step, q = Frac(al / step); if (q < w * 0.5 || q > 1 - w * 0.5) return f0; double v = Frac((y - y0) / rowH); return v < Max(0.7, 0.9 * Px) / rowH ? f0 : (int)Floor((al * 0.7 + y) / 9 + 80) % 4 == 0 ? glass1 : glass; }
        int Brick(double al, double y) { int row = (int)Floor(y / 3); return Frac(y / 3) > 0.72 || Frac((al + row % 2 * 3.4 + 400) / 6.8) > 0.87 ? mo : Hash((int)Floor((al + row % 2 * 3.4 + 400) / 6.8), row, seed) > 0.6 ? br1 : br0; }
        void Door(double z, double y0, double hw, double h, double t) { F(-hw - 2.4, y0, z - 1.4, hw + 2.4, y0 + h + hw * 0.5 + 3, z + t, (x, y, zz) => { double ax = Abs(x), v = y - y0; double top = h + (hw * 0.5) * Sqrt(Max(0, 1 - Sq(ax / hw))); if (ax > hw + 2 || v > h + hw * 0.5 + 2) return 0; if (ax > hw || v > top) return zz < z + t ? f1 : 0; if (zz < z - 0.4 || zz > z + Max(1.2, Px) - 0.4) return -1; double e = Min(hw - ax, v), c = Min(ax, e); return ax < Max(0.5, 0.5 * Px) ? f2 : e < 1.7 || ax < 1.9 ? f0 : v < h * 0.34 ? f1 : Abs(v - h * 0.66) < 0.55 * Px + 0.2 ? f0 : glass; }); foreach (int s in new[] { -1, 1 }) Bx(s * 1.4 - 0.4, y0 + h * 0.44, z - 1.4, s * 1.4 + 0.4, y0 + h * 0.44 + 2, z - 0.4, gold); for (int i = 0; i < Max(1, steps); i++) { double k = Max(1, steps); if (steps == 0) break; Bx(-hw - 4, 0, z - 2 - (k - i) * 3.4, hw + 4, y0 * (i + 1) / k, z, i % 2 == 0 ? st0 : st1); } }
        void Cresting(double x0, double z0, double x1, double z1, double y) { if (!orn) return; double len = Max(Abs(x1 - x0), Abs(z1 - z0)); bool alongZ = Abs(z1 - z0) > Abs(x1 - x0); double st = Max(4, 4.01 * Px); for (double t = 0; t <= len; t += st) { double x = alongZ ? x0 : x0 + t, z = alongZ ? z0 + t : z0; Bx(x - 0.4, y, z - 0.4, x + 0.4, y + 3, z + 0.4, f0); if (Px < 1.2) { Bx(x - (alongZ ? 0.4 : 1.2), y + 1.6, z - (alongZ ? 1.2 : 0.4), x + (alongZ ? 0.4 : 1.2), y + 1.6 + Px, z + (alongZ ? 1.2 : 0.4), f0); } } }
        void Greenhouse()
        {
            double W = 24, D = 32 * deep, y0 = steps * 1.6, wall = 9, eave = y0 + 30 * hk, rise = W * 1.0; Rect(W, D); if (steps > 0) Ring(2, 999, 0, y0, (p, y) => p.D < -4 ? 0 : p.D > 1 ? st2 : st0); Ring(1.0, 3, y0, y0 + wall, (p, y) => y > y0 + wall - 1.6 ? st1 : p.D < 0 && p.D > -3 ? Brick(p.Al, y) : 0); double step = Max(6, 4.01 * Px), rowH = Max(11, 6 * Px); Ring(0, 1.8, y0 + wall, eave, (p, y) => p.D < -Max(1, Px) ? 0 : p.Half - Abs(p.Al) < 2.2 || y > eave - 1.8 ? f0 : Glazed(p.Al + step / 2, y, step, rowH, y0 + wall)); Ring(1.6, 1.8, eave, eave + Max(1.6, Px), (p, y) => f1);
            double th = Max(1.2, 1.15 * Px); F(-W - 3, eave, -D - 1, W + 3, eave + rise + 4, D + 1, (x, y, z) => { double top = eave + 1.4 + (W + 1.4 - Abs(x)) * rise / (W + 1.4); if (y > top) return 0; bool end = Abs(z) > D - Max(1.2, Px); if (y > top - th * 1.45) return Abs(z) > D - 1.6 ? f1 : Abs(x) < 1.3 ? f0 : Glazed(z + step / 2, Abs(x) * 1.0, step, Max(9, 5 * Px), 0); if (!end || Abs(z) > D) return 0; double q = Sqrt(x * x + Sq(y - eave - 5)); if (orn && q < 11.4 && y > eave + 5) return q > 10.4 - Px * 0.4 || Frac(Atan2(y - eave - 5, x) / PI * 5) < 0.06 + 0.4 * Px / Max(3, q) || q < 3 ? f0 : glass; return Glazed(x + step / 2, y, step, rowH, eave); }); foreach (int s in new[] { -1, 1 }) { L(0, s * (D - 0.4), new[] { eave + rise, 1.4, eave + rise + 4, 1.8, eave + rise + 5, 1.0, eave + rise + 10, 0.6 }, f1); foreach (int t in new[] { -1, 1 }) L(t * (W - 0.4), s * (D - 0.4), new[] { eave + 1.4, 1.6, eave + 4, 1.8, eave + 5, 0.8, eave + 8, 0.6 }, f1); } Cresting(0, -D + 4, 0, D - 4, eave + rise + 1.2); Door(-D, y0, 7, 25, 3.4);
            double yi = y0 > 0 ? y0 : 0; if (y0 > 0) Bx(-W + 2, y0 - Max(1, Px), -D + 2, W - 2, y0, D - 2, st0); Row(W, D, yi); Vines(-W, -D, eave); Lantern(0, eave + 2, 0); if (a.On("lamps")) Bx(-0.5, eave + 4, -0.5, 0.5, eave + rise, 0.5, iron);
        }
        void Vines(double x, double z, double top) { Climb(x + 1, 2, z - 0.6, x + 1, top, z - 0.6, 2.8, 0.7); Climb(x + 1, top, z - 0.6, x + 18, top + 4, z - 0.6, 2.6, 0.55); }
        void Row(double W, double D, double y) { if (inside == 1) return; if (inside != 4) { Inside(y, Min(W, D) - 4); return; } foreach (int s in new[] { -1, 1 }) Bed(s > 0 ? 9 : -W + 3.4, s > 0 ? W - 3.4 : -9, y, -D + 6, D - 5, s > 0 ? 0 : 2); Pot(0, y, D - 9, 1.0, 1); }
        void LeanTo()
        {
            double W = 31, D = 14 * deep, y0 = steps * 1.6, wall = 9, eave = y0 + 26 * hk, top = y0 + 52 * hk; Rect(W, D); if (steps > 0) Ring(2, 999, 0, y0, (p, y) => p.Side == 2 && p.D > 0 ? 0 : p.D > 1 ? st2 : st0); double step = Max(6.2, 4.01 * Px), rowH = Max(11, 6 * Px); Bx(-W - 3, 0, D, W + 3, top + 6, D + 4, br0); F(-W - 3, 0, D - 0.1, W + 3, top + 6, D + Max(1.2, Px), (x, y, z) => y > top + 3.4 ? st1 : Brick(x, y)); Bx(-W - 4, top + 6, D - 1.4, W + 4, top + 8, D + 5, st1); Ring(1.0, 3, y0, y0 + wall, (p, y) => p.Side == 2 ? 0 : y > y0 + wall - 1.6 ? st1 : p.D < 0 ? Brick(p.Al, y) : 0); double Slope(double z) => eave + (z + D) * (top - eave) / (2 * D);
            F(-W, y0 + wall, -D, W, top + 2, D, (x, y, z) => { double yt = Slope(z); if (y > yt + 1.4) return 0; bool side = Abs(x) > W - Max(1.1, Px), front = z < -D + Max(1.1, Px); double th = Max(1.3, 1.1 * Px) * 1.6; if (y > yt + 1.4 - th) return Abs(x) > W - 1.8 || z < -D + 1.8 ? f0 : Glazed(x + step / 2, z, step, Max(9, 5 * Px), 0); if (!side && !front) return 0; if (front && (W - Abs(x) < 2.2) || side && (D - Abs(z) < 2.2) || front && y > eave - 1.6) return f0; return Glazed(front ? x + step / 2 : z + step / 2, y, step, rowH, y0 + wall); }); foreach (int s in new[] { -1, 1 }) L(s * (W - 0.8), -D + 0.8, new[] { eave + 1, 1.8, eave + 4, 2.0, eave + 5, 1.0, eave + 9, 0.6 }, f1); Door(-D, y0, 6.4, 20, 3.4); if (y0 > 0) Bx(-W + 2, y0 - Max(1, Px), -D + 2, W - 2, y0, D, st0); if (inside == 4) { Bed(-W + 4, W - 4, y0, D - 9, D - 0.4, 1); foreach (int s in new[] { -1, 1 }) Pot(s * 19, y0, -D + 9, 0.8, s > 0 ? 1 : 0); } else Inside(y0, D - 3); Climb(-W - 1, 0, D - 1.6, -W - 1, top + 2, D - 1.6, 3.2, 0.75); Climb(-W, top + 5, D - 2, W, top + 5, D - 2, 3, 0.62); Climb(W + 1, 0, D - 1.6, W + 1, top, D - 1.6, 3.0, 0.6); Lantern(-14, Slope(D - 4) - 3.4, D - 4); Lantern(14, Slope(D - 4) - 3.4, D - 4);
        }
        void PalmHouse()
        {
            double y0 = steps * 1.4, L0 = 31, R1 = 10.4, R0 = 14.5, h1 = 11 * hk, h0 = 19 * hk; Rect(L0, R1 + 1); F(-L0 - 1, 0, -R0 - 2, L0 + 1, y0 + 4, R0 + 2, (x, y, z) => { bool w = Abs(x) < L0 && Abs(z) < R1 + 0.6, c = Max(Abs(x), Abs(z)) < R0 + 0.8; if (!w && !c) return 0; if (y < y0) return st0; bool wi = Abs(x) < L0 - 2.4 && Abs(z) < R1 - 1.8 || Max(Abs(x), Abs(z)) < R0 - 1.6; return wi ? 0 : y > y0 + 2.8 ? st1 : st0; }); double step = Max(5.2, 4.01 * Px), sk = Max(1.15, 1.1 * Px);
            double Wing(double y, double z) { double v = y - y0 - 4; return v < h1 ? R1 - Abs(z) : R1 - Sqrt(z * z + Sq((v - h1) * 1.02)); } double Mid(double x, double y, double z) { double v = y - y0 - 4, m = Max(Abs(x), Abs(z)); if (v < h0) return R0 - m; double q = (v - h0) / (R0 * 1.12); double r = q > 1 ? -1 : R0 * Sqrt(1 - q * q); double round = Sqrt(x * x + z * z), k = Min(1, q * 2.4); return r - (m * (1 - k) + round * k); }
            F(-L0, y0 + 4, -R0, L0, y0 + 4 + h0 + R0 * 1.12 + 1, R0, (x, y, z) => { double v = y - y0 - 4, m = Mid(x, y, z); if (m >= 0) { double m2 = Min(m, 99); bool shell = m2 < sk || v >= h0 && Mid(x, y + 1.05 * Px, z) < 0; if (!shell) return 0; if (Abs(x) > R0 - sk && Wing(y, z) > sk && Abs(x) >= Abs(z)) return 0; if (Abs(v - h0) < Max(1, 0.8 * Px)) return f1; if (v < h0) { double al = Abs(x) > Abs(z) ? z : x; return R0 - Abs(al) < 1.8 ? f0 : Glazed(al + step / 2, v, step, Max(9, 6 * Px), 0); } double an = Atan2(z, x) / (2 * PI) * 16; return Abs(Frac(an + 0.5) - 0.5) * 2 * PI * Max(2, Sqrt(x * x + z * z)) / 16 < 0.62 * Px || Frac(v / Max(6, 4 * Px)) < 0.9 * Px / Max(6, 4 * Px) ? f0 : (int)Floor(an + 32) % 3 == 0 ? glass1 : glass; } if (Abs(x) < R0 - 0.5) return 0; double w = Wing(y, z); if (w < 0) return 0; bool end = Abs(x) > L0 - sk; if (!end && w >= sk && !(v > h1 && Wing(y + 1.05 * Px, z) < 0)) return 0; if (end) return w < 1.8 ? f1 : Glazed(z + step / 2, v, step, Max(8, 5 * Px), 0); if (Abs(v - h1) < 0.7 * Px + 0.2) return f1; double al2 = v < h1 ? v : h1 + Atan2(v - h1, Abs(z)) * R1; return Glazed(x + step / 2, al2, step, Max(8, 5 * Px), 0); });
            double cy = y0 + 4 + h0 + R0 * 1.12; L(0, 0, new[] { cy - 2.4, 4.6, cy, 4.2, cy + 0.4, 3.0, cy + 6, 3.0, cy + 6.4, 4.0, cy + 7.4, 4.0, cy + 11, 1.6, cy + 15, 0.6 }, f0, (y, t) => y > cy + 0.4 && y < cy + 6 && Frac(t / (2 * PI) * 6) < 0.6 ? glass : y > cy + 7.4 ? gold : f0); foreach (int s in new[] { -1, 1 }) { Cresting(s > 0 ? R0 + 2 : -L0 + 1, 0, s > 0 ? L0 - 1 : -R0 - 2, 0, y0 + 4 + h1 + R1 / 1.02 - 0.4); L(s * (L0 - 0.8), 0, new[] { y0 + 4 + h1 + R1 - 1, 1.2, y0 + 4 + h1 + R1 + 3, 1.6, y0 + 4 + h1 + R1 + 7, 0.6 }, f1); } Door(-R0, y0, 5.6, 17, 3); if (inside == 4) { Pot(0, y0, 1, 1.12, 1); foreach (int s in new[] { -1, 1 }) { Pot(s * 9.4, y0, 8.4, 0.9, 2); Pot(s * 20, y0, 4, 0.9, s > 0 ? 0 : 1); Pot(s * 26, y0, -3, 0.8, 2); } } else Inside(y0, 11); Climb(-L0, 1, -R1 - 0.6, -L0 + 1, y0 + 4 + h1, -R1 - 0.6, 2.4, 0.7);
        }
        void Orangery()
        {
            double W = 31, D = 15 * deep, y0 = steps * 1.8, H = 36 * hk, yt = y0 + H; int bays = 5; double bw = 2 * W / bays; Rect(W, D); if (steps > 0) Ring(2.4, 999, 0, y0, (p, y) => p.D < -5 && y < y0 - Px ? 0 : p.D > 1.2 ? st2 : ((int)Floor(p.Al / 7 + 60) + (int)(y / 3)) % 2 == 0 ? st0 : st1); double sk = 3; Ring(1.8, sk, y0, yt, (p, y) => { double v = y - y0; if (p.Side == 2) return p.D < 0 ? f0 : 0; double n = p.Side == 0 ? bays : Max(1, Round(2 * D / bw)), w = 2 * p.Half / n, q = (p.Al + p.Half) / w, c = (Frac(q) - 0.5) * w; bool pil = Abs(c) > w / 2 - 1.8 || p.Half - Abs(p.Al) < 1.8; if (p.D > 0) return pil ? v < 3 || v > H - 4 ? p.D < 1.8 ? f1 : 0 : p.D < 1.1 + Px * 0.3 ? f0 : 0 : v < 2.4 && p.D < 1 ? f2 : 0; double hw = w / 2 - 2.7, ax = Abs(c), spring = H - 8 - hw, r = v < spring ? hw - ax : hw - Sqrt(ax * ax + Sq(v - spring)); if (r > 0 && v > 3) { if (p.D > -1.2) return 0; if (p.D < -1.2 - Max(1.1, Px)) return 0; return r < Max(1, Px) || ax < 0.55 * Px + 0.2 || Abs(v - spring) < 0.55 * Px + 0.2 || Frac(v / Max(7, 5 * Px)) < Px / Max(7, 5 * Px) || v > spring && Abs(Frac(Atan2(v - spring, c) / PI * 4 + 0.5) - 0.5) < 0.06 ? f2 == f0 ? f1 : wh : glass; } if (r > -1.7 && v > 3) return f1; return ((int)Floor(v / 4) % 2 == 0) ? f0 : f0; });
            Ring(3.0, 3, yt, yt + 6, (p, y) => { double v = y - yt; double o = v < 1.4 ? 1.4 : v < 3.6 ? 0.8 : v < 4.8 ? 1.8 : 3.0; return p.D < o ? v > 1.4 && v < 3.6 && orn && Frac(p.Al / Max(7, 5 * Px)) < 0.3 ? f2 : v > 3.6 && v < 4.8 && p.D > 0.9 && Frac(p.Al / Max(2.4, 2.01 * Px)) < 0.5 ? f2 : v > 4.8 ? f1 : f0 : 0; }); Ring(0, 999, yt + 4.6, yt + 6, (p, y) => p.D < -2 ? st0 : 0); Ring(1.2, 1.6, yt + 6, yt + 13, (p, y) => { double v = y - yt - 6, w = bw, c = Frac((p.Al + p.Half) / w); bool post = c < 0.09 || c > 0.91; if (v > 5.4 || v < 1.2) return p.D < 1.0 ? f1 : 0; if (post) return p.D < 1.0 ? f0 : 0; return Abs(p.D + 0.3) < Max(0.8, 0.6 * Px) && Frac(p.Al / Max(2.8, 2.01 * Px)) < 0.52 ? f0 : 0; }); if (orn) foreach (int s in new[] { -1, 1 }) foreach (double x in new[] { W, W - bw * 2 }) L(s * x * (x == W ? 0.99 : 1), -D + 0.2, new[] { yt + 13, 1.6, yt + 14, 1.0, yt + 16, 2.6, yt + 19, 2.8, yt + 20, 1.6, yt + 22, 0.7 }, f1);
            double lw = W * 0.56, ld = D * 0.5; Rect(lw, ld); Ring(0, 1.2, yt + 6, yt + 13, (p, y) => p.Half - Abs(p.Al) < 1.4 || y > yt + 11.6 || y < yt + 7.4 ? f1 : Glazed(p.Al, y, Max(5, 4.01 * Px), 99, yt)); Roof(1.4, yt + 13, 9, Straight, 1.3, (p, y, q) => p.Half + p.D - Abs(p.Al) < 1.2 && p.Side % 2 == 1 || p.D < -ld + 0.9 || q < 0.1 ? f1 : Glazed(p.Al, 2.5, Max(5, 4.01 * Px), 99, 0)); Rect(W, D); F(-5.6, y0, -D - 0.4, 5.6, y0 + 25, -D + 3.4, (x, y, z) => { double ax = Abs(x), v = y - y0, hw = bw / 2 - 2.7; if (ax > hw || v > H - 8 - hw) return 0; if (z < -D + 1.2 || z > -D + 1.2 + Max(1.2, Px)) return -1; return ax < 0.55 * Px + 0.1 ? f2 : hw - ax < 1.4 || v < 1.4 || ax < 1.7 || v > H - 9.4 - hw || Abs(v - 9) < 0.8 ? wh : v < 9 ? wh : glass; }); if (steps > 0) for (int i = 0; i < steps; i++) Bx(-8 - (steps - i) * 1.4, 0, -D - 2.4 - (steps - i) * 3, 8 + (steps - i) * 1.4, (i + 1) * y0 / steps, -D, i % 2 == 0 ? st0 : st1);
            if (inside == 4) for (int i = 0; i < 4; i++) { double x = -W + bw * (i < 2 ? i + 0.5 : i + 1.5); Pot(x, y0, 2, 0.94, i % 3 == 1 ? 1 : 0); } else Inside(y0, D - 4); foreach (int s in new[] { -1, 1 }) { Pot(s * (bw * 0.5 + 6.2), steps > 0 ? y0 : 0, -D - (steps > 0 ? 2.0 : 6), 0.62, 0); if (a.On("lamps")) { Bx(s * bw * 0.5 - 0.6, y0 + 20, -D - 3.4, s * bw * 0.5 + 0.6, y0 + 21, -D - 0.6, iron); Lantern(s * bw * 0.5, y0 + 20, -D - 3.6); } } Climb(-W + 0.4, 1, -D - 1.6, -W + 0.4, yt, -D - 1.6, 2.6, 0.7);
        }

        void Pergola()
        {
            double W = 32 * deep, D = 13, H = 40 * hk; int n = Max(2, (int)Round(W * 2 / 20)); bool stone = a["frame"] is 1 or 6; for (int i = 0; i <= n; i++) { double x = -W + 3 + (2 * W - 6) * i / n; foreach (int s in new[] { -1, 1 }) { if (stone) Column(x, s * D, 0, H, 2.4); else { Bx(x - 1.8, 0, s * D - 1.8, x + 1.8, H, s * D + 1.8, f0); Bx(x - 3, 0, s * D - 3, x + 3, 4, s * D + 3, st0); Bx(x - 2.6, 4, s * D - 2.6, x + 2.6, 5, s * D + 2.6, st1); } foreach (int q in new[] { -1, 1 }) if (i + q >= 0 && i + q <= n) R(x, H - 9, s * D, x + q * 7.4, H, s * D, 1.0, 1.0, f1); if ((i + (s > 0 ? 1 : 0)) % 2 == 0) Climb(x, 0, s * D, x, H, s * D, 3.0, 0.72); } } foreach (int s in new[] { -1, 1 }) { Bx(-W - 3, H, s * D - 1.6, W + 3, H + 4, s * D + 1.6, f0); Bx(-W - 5, H + 2, s * D - 1.6, W + 5, H + 4, s * D + 1.6, f0); Climb(-W, H + 5, s * D, W, H + 5, s * D, 3.4, 0.62); }
            double st = Max(6.4, 4.01 * Px); int m = (int)(2 * W / st); for (int i = 0; i <= m; i++) { double x = -W + 2 * W * i / m; Bx(x - 0.9, H + 4, -D - 5, x + 0.9, H + 7.4, D + 5, f1); foreach (int s in new[] { -1, 1 }) Bx(x - 0.9, H + 5.4, s * (D + 6.4) - 1.6, x + 0.9, H + 7.4, s * (D + 6.4) + 1.6, f1); if (i % 2 == 0) Climb(x, H + 7.4, -D, x, H + 7.4, D, 3.0, 0.52); } foreach (double z in new[] { -D * 0.5, 0.0, D * 0.5 }) Bx(-W - 1, H + 7.4, z - 0.6, W + 1, H + 8.6, z + 0.6, f0); if (inside == 3) { for (int i = 0; i < n; i += 2) { double x = -W + 3 + (2 * W - 6) * (i + 0.5) / n; Bx(x - 8, 7.4, D - 7, x + 8, 9, D - 2, wood0); Bx(x - 8, 9, D - 2.4, x + 8, 17, D - 1, wood1); foreach (int s in new[] { -1, 1 }) Bx(x + s * 6.4 - 1, 0, D - 6.4, x + s * 6.4 + 1, 7.4, D - 2, wood2); } } else if (inside != 1) Inside(0, D - 1); Lantern(0, H + 2, 0); if (a.On("lamps")) Bx(-0.5, H + 5, -0.5, 0.5, H + 8, 0.5, iron); if (steps > 0) Bx(-W, 0, -D + 4, W, 0.7, D - 4, st2); if (steps > 0) for (double x = -W; x < W; x += 6.4) for (double z = -D + 4; z < D - 4; z += 6.4) Bx(x + 0.4, 0, z + 0.4, x + 6.0, Max(1.3, 2 * Px), z + 6.0, Hash((int)(x + 90), (int)(z + 90), seed) > 0.5 ? st0 : st1);
        }
        void Arch()
        {
            double W = 19, D = 9 * deep, H = 34 * hk; double q0 = W, hi = H + W; foreach (int s in new[] { -1, 1 }) { double z = s * D; double px = -W, py = 0; R(-W, 0, z, -W, H, z, 1.1, 1.1, f0); R(W, 0, z, W, H, z, 1.1, 1.1, f0); px = -W; py = H; for (int i = 1; i <= 24; i++) { double t = PI - i * PI / 24, nx = Cos(t) * W, ny = H + Sin(t) * W; R(px, py, z, nx, ny, z, 1.1, 1.1, f0); px = nx; py = ny; } R(-W + 3.4, 0, z, -W + 3.4, H, z, 0.7, 0.7, f1); R(W - 3.4, 0, z, W - 3.4, H, z, 0.7, 0.7, f1); if (orn) for (int i = 0; i <= 10; i++) { double t = i * PI / 10; R(Cos(t) * W, H + Sin(t) * W, z, Cos(t) * (W - 3.4), H + Sin(t) * (W - 3.4), z, 0.7, 0.7, f1); } } foreach (int s in new[] { -1, 1 }) { F(s * W - 1, 1, -D, s * W + 1, H, D, (x, y, z) => Abs(x - s * W) < Max(0.6, 0.55 * Px) && (Frac((y + z + 90) / Max(6, 5.01 * Px)) < 1.05 * Px / Max(6, 5.01 * Px) || Frac((y - z + 90) / Max(6, 5.01 * Px)) < 1.05 * Px / Max(6, 5.01 * Px)) ? f0 : 0); }
            for (int i = 0; i <= 8; i++) { double t = i * PI / 8; R(Cos(t) * W, H + Sin(t) * W, -D, Cos(t) * W, H + Sin(t) * W, D, 0.8, 0.8, f0); } foreach (int s in new[] { -1, 1 }) { foreach (double z in new[] { -D, 0, D }) Climb(s * W, 0, z, s * W, H, z, 3.4, 0.80); } for (int i = 0; i < 12; i++) { double t = i * PI / 12, t2 = (i + 1) * PI / 12; foreach (double z in new[] { -D, 0, D }) Climb(Cos(t) * (W + 1), H + Sin(t) * (W + 1), z, Cos(t2) * (W + 1), H + Sin(t2) * (W + 1), z, 3.6, 0.72); } if (inside != 1) { if (inside == 2) Inside(0, W - 2); else if (inside == 5 || inside == 4) Pot(0, 0, 0, 1.3, inside == 4 ? 0 : 1); else { Bx(-W + 3, 8, -D * 0.5, W - 3, 10, D * 0.6, wood0); Bx(-W + 3, 10, D * 0.6 - 1.6, W - 3, 20, D * 0.6, wood1); for (double x = -W + 5; x < W - 4; x += Max(4, 3.01 * Px)) Bx(x, 11, D * 0.6 - 1.7, x + Max(1.4, Px), 19, D * 0.6 + 0.1, 0); foreach (int s in new[] { -1, 1 }) { Bx(s * (W - 5) - 1.2, 0, -D * 0.4, s * (W - 5) + 1.2, 8, D * 0.5, wood2); Bx(s * (W - 4) - 1, 14, -D * 0.5, s * (W - 4) + 1, 15.4, D * 0.6, wood1); Bx(s * (W - 4) - 1, 10, -D * 0.5, s * (W - 4) + 1, 14, -D * 0.5 + 2, wood1); } } } Lantern(0, H + W - 3, 0); if (steps > 0) F(-W - 5, 0, -D - 5, W + 5, 1.2, D + 5, (x, y, z) => Sq(x / (W + 5)) + Sq(z / (D + 5)) < 1.2 ? ((int)Floor(x / 5 + 50) + (int)Floor(z / 5 + 50)) % 2 == 0 ? st0 : st1 : 0);
        }
        void Tent()
        {
            Circle(25); double H = 34 * hk, rh = 30 * hk; int n = 12; byte w1 = r0, w2 = wh, w3 = r2; double seg = 2 * PI * 25 / (n * 2); byte Str(Place p) => (int)Floor(p.Al / seg + 100) % 2 == 0 ? w1 : w2; Ring(0.8, 2.4, 0, H, (p, y) => { double wave = 0.8 * Sin(p.Al / seg * PI * 2), v = y / H; double open = 9 * Pow(v < 0.5 ? 1 : Max(0, 1 - (v - 0.5) / 0.44), 0.7); if (Abs(p.Al) < open) return 0; return Abs(p.D - wave * (1 - v) + 0.8) < Max(0.8, 0.62 * Px) + 0.3 ? Abs(p.Al) < open + 2.2 ? gold : Str(p) : 0; }); foreach (int s in new[] { -1, 1 }) O(s * 9.4, H * 0.5, -24.4, 1.8, gold);
            Roof(3.4, H, rh, Concave, 1.4, (p, y, q) => Str(p)); Ring(3.8, 0, H - 5, H + 0.6, (p, y) => p.D > 3.8 - Max(1.2, 1.1 * Px) && y > H - 2 - 3 * Abs(Sin(p.Al / seg * PI)) ? y < H - 1.2 - 3 * Abs(Sin(p.Al / seg * PI)) + 0.2 ? gold : (int)Floor(p.Al / seg + 100) % 2 == 0 ? w2 : w1 : 0); R(0, 0, 0, 0, H + rh + 12, 0, 1.2, 1.0, wood2, true); O(0, H + rh + 12.6, 0, 1.6, gold); F(0, H + rh + 4, -2, 15, H + rh + 11, 2, (x, y, z) => { double t = x / 15, v = Abs(y - H - rh - 7.4) / 3.4; return v < 1 - t * 0.85 && Abs(z - 1.2 * Sin(t * 5) * t) < Max(0.6, 0.55 * Px) ? v < 0.4 ? gold : w1 : 0; }); L(0, 0, new[] { H + rh - 3, 3.0, H + rh, 2.4, H + rh + 1, 1.6 }, gold);
            for (int i = 0; i < n; i++) { double t = (i + 0.5) * 2 * PI / n, sx = Sin(t), cz = -Cos(t); R(sx * 27.6, H - 0.6, cz * 27.6, sx * 38, 1, cz * 38, 0.5, 0.5, straw1); Bx(sx * 38 - 0.8, 0, cz * 38 - 0.8, sx * 38 + 0.8, 3, cz * 38 + 0.8, wood2); if (orn && i % 2 == 0) { } } Circle(25); if (steps > 0) F(-22, 0, -22, 22, 1.2, 22, (x, y, z) => { double q = Sqrt(x * x + z * z); return q < 21 ? q > 19 ? gold : q > 16 && Frac(Atan2(z, x) / (2 * PI) * 24) < 0.5 ? w2 : q > 12 && q < 13.4 ? gold : w3 : 0; }); if (inside == 3) { Circle(20); Inside(1.2, 16); } else Inside(1.2, 17); Lantern(3.4, H + 2, 0); if (a.On("lamps")) Bx(0, H + 5.4, -0.5, 4, H + 6.4, 0.5, iron);
        }
        void Well()
        {
            double y0 = 0; Circle(18); if (steps > 0) y0 = Base(2, true, 4) ; double top = y0 + 18; Ring(1.6, 5, y0, top, (p, y) => { double v = y - y0; if (v > 15) return p.D < 1.6 ? Frac(p.Al / 9) < 0.09 ? st2 : (int)Floor(p.Al / 9 + 50) % 2 == 0 ? st1 : st0 : 0; if (p.D > 0) return 0; int row = (int)(v / 3.75); double al = p.Al + row % 2 * 4.6; return Frac(v / 3.75) < 0.75 * Px / 3.0 || Frac(al / 9.2) < 0.75 * Px / 7 ? st2 : Hash((int)Floor(al / 9.2), row, seed) > 0.55 ? st1 : st0; }); F(-14, y0, -14, 14, y0 + 8, 14, (x, y, z) => Sqrt(x * x + z * z) < 13.4 ? y > y0 + 6 ? water : y < y0 + 1.4 ? st2 : 0 : 0);
            double H = top + 32 * hk; foreach (int s in new[] { -1, 1 }) { Bx(s * 19 - 2.2, 0, -2.2, s * 19 + 2.2, H, 2.2, f0); foreach (int t in new[] { -1, 1 }) R(s * 19, H - 10, 0, s * 19, H - 1, t * 9, 1.2, 1.2, f1); Bx(s * 19 - 1.8, H - 2.4, -13, s * 19 + 1.8, H, 13, f0); Climb(s * 19, y0, -2, s * 19, H - 2, -2, 2.8, s > 0 ? 0.7 : 0.4); } Bx(-21, H - 2.4, -1.8, 21, H, 1.8, f0); double ay = top + 13 * hk; R(-19, ay, 0, 19, ay, 0, 2.6, 2.6, f1, true); R(19, ay, 0, 25, ay, 0, 1.0, 1.0, iron, true); R(24.4, ay, 0, 24.4, ay - 7, 0, 0.9, 0.9, iron, true); R(24.4, ay - 7, 0, 30, ay - 7, 0, 1.2, 1.2, wood1, true); for (int i = -3; i <= 3; i++) F(i * 1.6 - 1, ay - 4, -4, i * 1.6 + 1, ay + 4, 4, (x, y, z) => { double q = Sqrt(Sq(y - ay) + z * z); return q < 3.5 && q > 2.2 ? (int)Floor(x * u) % 2 == 0 ? straw1 : straw2 : 0; }); double by = top + 1; R(0, ay - 3, -3, 0, by + 8, -3, 0.5, 0.5, straw1); L(0, -3, new[] { by - 5.0, 3.0, by + 2.4, 4.0 }, wood0, (y, t) => Abs(y - by) < 0.8 || Abs(y - by + 3.6) < 0.8 ? iron : Frac(t / (2 * PI) * 8) < 0.5 ? wood0 : wood1); L(0, -3, new[] { by + 2.4 - Px, 2.8, by + 2.4, 2.8 }, water); foreach (int s in new[] { -1, 1 }) R(s * 3.6, by + 2, -3, 0, by + 8.4, -3, 0.5, 0.5, iron);
            double rise = 15 * hk; F(-25, H, -17, 25, H + rise + 3, 17, (x, y, z) => { double t = H + (15.4 - Abs(z)) * rise / 14; if (y > t + 1.6 || y < t - 1.6 - 1.2 * Px) { return Abs(x) > 17.4 && Abs(x) < 17.4 + Max(1.4, Px) && y < t && Abs(z) < 14 ? Frac(z / 4) < 0.16 ? f2 : f1 : 0; } int row = (int)Floor((y - H) / Max(2.6, 2.01 * Px)); return Abs(x) > 23.4 ? f0 : ((int)Floor((x + 100) / 4 + row % 2 * 0.5) * 3 + row) % 5 == 0 ? r1 : row % 2 == 0 ? r0 : r2; }); Bx(-25.4, H + rise + 1, -1.6, 25.4, H + rise + 3.6, 1.6, f2); if (a.On("lamps")) { Bx(-22, H - 1.4, -8, -21, H - 0.4, -2, iron); Lantern(-21.4, H - 3.4, -8); } if (orn) { L(-24, -16, new[] { 0, 3.4, 7.0, 4.4 }, wood0, (y, t) => Abs(y - 1.6) < 0.7 || Abs(y - 5.4) < 0.7 ? iron : wood0); L(-24, -16, new[] { 6.4, 3.4, 7.2, 3.4 }, water); if (y0 > 0) Leaves(22, y0 + 1, -9, 2.6, 9); }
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
}
