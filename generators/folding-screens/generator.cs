using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ScreenGenerator : IShapeGenerator
{
    public string Name => "FoldingScreen";
    public string DisplayName => Lang.L("Folding screens", "Ширмы");
    public string Description => Lang.L(
        "Folding screens with a picture that runs over all panels: pine and cranes, the great wave and Fuji, bamboo, plum blossom and the moon, irises, koi, misty mountains, a dragon, a river with maple leaves, peonies; or with a pattern, carved lattice, stained glass. Two to eight panels, any fold, straight, arched or curved tops.",
        "Складные ширмы с картиной через все створки: сосна и журавли, большая волна и Фудзи, бамбук, слива и луна, ирисы, карпы, горы в тумане, дракон, река с кленовыми листьями, пионы; либо с узором, резной решёткой, витражом. От двух до восьми створок, любой изгиб, верх прямой, полукруглый или фигурный.");

    static readonly string[] Pictures = { "Cranes|Pine and cranes|Сосна и журавли", "Wave|Great wave and Fuji|Большая волна и Фудзи", "Bamboo|Bamboo|Бамбук", "Plum|Plum blossom, moon|Цветущая слива, луна", "Iris|Irises|Ирисы", "Koi|Koi pond|Карпы в пруду", "Mountains|Misty mountains|Горы в тумане", "Dragon|Dragon in clouds|Дракон в облаках", "Maple|River and maple|Река и клён", "Peony|Peonies, butterflies|Пионы и бабочки", "Seigaiha|Pattern: waves|Узор: волны", "Asanoha|Pattern: hemp leaf|Узор: лист конопли", "Shippo|Pattern: circles|Узор: круги", "Kikko|Pattern: tortoiseshell|Узор: черепаха", "Damask|Pattern: damask|Узор: дамаск", "Roses|Stripes and roses|Полосы и розы", "Glass|Stained glass lilies|Витраж с лилиями", "Lattice|Carved lattice|Резная решётка", "Shoji|Shoji|Сёдзи" };
    static readonly int[] Grounds = { 0xd9ad4a, 0xe9dcbc, 0xe6d7a6, 0x2c3a5e, 0xdcb14e, 0x2f6670, 0xe8dfc6, 0x26262e, 0xd9ad4a, 0xe9dfc4, 0xeae2cc, 0x8f2f2a, 0x2f4d74, 0x3f2a24, 0x7a2430, 0xeee6d2, 0xe9e2b8, 0x8a5a34, 0xf1ece0 };
    static readonly string[] Colours = { "Auto|Auto|Авто", "Gold|Gold leaf|Сусальное золото", "Silver|Silver leaf|Серебро", "Paper|Paper|Бумага", "Black|Black lacquer|Чёрный лак", "Red|Red lacquer|Красный лак", "Blue|Blue|Синий", "Green|Green|Зелёный", "White|White|Белый", "Oak|Oak|Дуб", "Dark|Dark wood|Тёмное дерево" };
    static readonly int[] ColourRgb = { 0xd9ad4a, 0xc3c7c9, 0xe9dcbc, 0x26252b, 0x8f2f2a, 0x2f4d74, 0x3c6650, 0xf1ece0, 0xa2723f, 0x553a26 };

    public ShapeParameter[] Parameters => new[] {
        Menu("picture", "Picture", "Рисунок", Pictures), Slider("panels", "Panels", "Створок", 4, 1, 8), Slider("width", "Panel width, voxels", "Ширина створки, вокс.", 12, 6, 64), Slider("height", "Height, voxels", "Высота, вокс.", 32, 10, 128), Slider("fold", "Fold, %", "Изгиб, %", 40, 0, 100), Menu("top", "Top edge", "Верх", new[] { "Flat|Straight|Прямой", "Arch|Arched|Полукруглый", "Hill|Higher in the middle|Выше в середине", "Curl|Curved|Фигурный" }),
        Menu("ground", "Ground", "Фон", Colours), Menu("frame", "Frame", "Рама", Colours), Check("relief", "Picture stands out", "Рисунок рельефный", true), Check("metal", "Metal corners", "Металлические уголки", true), Check("clouds", "Gold clouds", "Золотые облака", true), Check("robe", "Robe over the top", "Халат на ширме", false), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Folding(new Args(p, Parameters)).Build();

    sealed class Folding
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int pic, N, pw, W, H, seed; readonly double s, slope; readonly byte[,] C; readonly sbyte[,] E; readonly byte bg, bg1, bg2, f0, f1, f2, gold, gold1, wh, ink, red, red1, pink, grn, grn1, grn2, blu, blu1, blu2, brn, brn1, pur, pur1, org, grey;
        public Folding(Args a)
        {
            this.a = a; pic = a["picture"]; N = a["panels"]; pw = a["width"]; W = N * pw; H = a["height"]; seed = a["seed"]; s = H / 48.0; slope = a["fold"] / 100.0; C = new byte[W, H]; E = new sbyte[W, H]; int c = a["ground"] == 0 ? Grounds[pic] : ColourRgb[a["ground"] - 1]; bg = g.C(c); bg1 = g.C(Tint(c, c == 0x26262e || c == 0x26252b ? 1.35 : 1.09)); bg2 = g.C(Tint(c, 0.86)); c = a["frame"] == 0 ? pic == 17 ? 0x6e4527 : pic == 18 ? 0x8a5a34 : pic == 15 ? 0xe9dfc8 : pic == 16 ? 0x3f5a48 : pic == 7 || pic == 14 ? 0x8f2f2a : 0x2b2428 : ColourRgb[a["frame"] - 1]; f0 = g.C(c); f1 = g.C(Tint(c, 1.25)); f2 = g.C(Tint(c, 0.75));
            gold = g.C(0xd6a63f); gold1 = g.C(0xeecb68); wh = g.C(0xf4f0e6); ink = g.C(0x2c2a2f); red = g.C(0xb9362e); red1 = g.C(0xd4604a); pink = g.C(0xe79cb0); grn = g.C(0x3f7a4a); grn1 = g.C(0x5f9d58); grn2 = g.C(0x2b5a3c); blu = g.C(0x2f5a96); blu1 = g.C(0x5f8fc4); blu2 = g.C(0x21406e); brn = g.C(0x5d4230); brn1 = g.C(0x7c5a40); pur = g.C(0x4c4a9a); pur1 = g.C(0x7f78c6); org = g.C(0xe0802f); grey = g.C(0x9aa3a8);
        }
        static double Frac(double v) => v - Floor(v);
        double Rn(int i, int k = 0) => Hash(i * 13 + 5, k * 7 + 3, seed);

        // ---- the canvas: all panels side by side, one dot a voxel ----
        void Area(double u0, double v0, double u1, double v1, Func<double, double, bool> f, byte c, int e = 0) { for (int u = Max(0, (int)Floor(u0)); u < Min(W, Ceiling(u1)); u++) for (int v = Max(0, (int)Floor(v0)); v < Min(H, Ceiling(v1)); v++) if (f(u + 0.5, v + 0.5)) { C[u, v] = c; E[u, v] = (sbyte)e; } }
        void Disc(double u, double v, double r, byte c, int e = 0) { r = Max(r, 0.6); Area(u - r, v - r, u + r, v + r, (x, y) => Sq(x - u) + Sq(y - v) <= r * r, c, e); }
        void Ell(double u, double v, double ru, double rv, double deg, byte c, int e = 0) { ru = Max(ru, 0.6); rv = Max(rv, 0.6); double k = Cos(deg * PI / 180), n = Sin(deg * PI / 180), r = Max(ru, rv); Area(u - r, v - r, u + r, v + r, (x, y) => Sq(((x - u) * k + (y - v) * n) / ru) + Sq(((y - v) * k - (x - u) * n) / rv) <= 1, c, e); }
        static double[] Curve(double[] p, int steps = 10) { int n = p.Length / 2; var o = new List<double>(); double G(int i, int k) => p[Clamp(i, 0, n - 1) * 2 + k]; for (int i = 0; i + 1 < n; i++) for (int q = 0; q < steps; q++) { double t = q / (double)steps; for (int k = 0; k < 2; k++) o.Add(0.5 * (2 * G(i, k) + (G(i + 1, k) - G(i - 1, k)) * t + (2 * G(i - 1, k) - 5 * G(i, k) + 4 * G(i + 1, k) - G(i + 2, k)) * t * t + (3 * G(i, k) - G(i - 1, k) - 3 * G(i + 1, k) + G(i + 2, k)) * t * t * t)); } o.Add(p[p.Length - 2]); o.Add(p[p.Length - 1]); return o.ToArray(); }
        void Stroke(double[] p, double r0, double r1, byte c, int e = 0, bool smooth = true, double mid = -1) { var q = smooth ? Curve(p) : p; int n = q.Length / 2; for (int i = 0; i + 1 < n; i++) { double x0 = q[i * 2], y0 = q[i * 2 + 1], x1 = q[i * 2 + 2], y1 = q[i * 2 + 3], t = i / Max(1.0, n - 2), r = Max(0.62, mid >= 0 ? t < 0.5 ? r0 + (mid - r0) * t * 2 : mid + (r1 - mid) * (t * 2 - 1) : r0 + (r1 - r0) * t), l = Max(1e-9, Sq(x1 - x0) + Sq(y1 - y0)); Area(Min(x0, x1) - r, Min(y0, y1) - r, Max(x0, x1) + r, Max(y0, y1) + r, (x, y) => { double w = Clamp(((x - x0) * (x1 - x0) + (y - y0) * (y1 - y0)) / l, 0, 1); return Sq(x - x0 - (x1 - x0) * w) + Sq(y - y0 - (y1 - y0) * w) <= r * r; }, c, e); } }
        static bool In(double[] p, double x, double y) { bool o = false; for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2) if (p[i + 1] > y != p[j + 1] > y && x < (p[j] - p[i]) * (y - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) o = !o; return o; }
        void Poly(double[] p, byte c, int e = 0) { double a0 = 1e9, a1 = -1e9, b0 = 1e9, b1 = -1e9; for (int i = 0; i < p.Length; i += 2) { a0 = Min(a0, p[i]); a1 = Max(a1, p[i]); b0 = Min(b0, p[i + 1]); b1 = Max(b1, p[i + 1]); } Area(a0, b0, a1, b1, (x, y) => In(p, x, y), c, e); }
        /// <summary>Points about a place, turned, enlarged and mirrored.</summary>
        static double[] At(double u, double v, double k, double deg, bool flip, params double[] p) { double c = Cos(deg * PI / 180), n = Sin(deg * PI / 180); var o = new double[p.Length]; for (int i = 0; i < p.Length; i += 2) { double x = p[i] * (flip ? -1 : 1) * k, y = p[i + 1] * k; o[i] = u + x * c - y * n; o[i + 1] = v + x * n + y * c; } return o; }
        void Cloud(double u, double v, double len, double h, byte c, int e = 0) { for (int i = 0; i < 4; i++) { double y = v + (i - 1.5) * h * 0.62, l = len * (0.5 + 0.5 * Rn(i + (int)u, 9)), x = u + (Rn(i + (int)v, 5) - 0.5) * len * 0.5; Area(x - l / 2 - h, y - h / 2, x + l / 2 + h, y + h / 2, (px, py) => Sq(Max(0, Abs(px - x) - l / 2)) + Sq(py - y) <= h * h / 4, c, e); } }
        void Clouds(int n) { if (!a.On("clouds")) return; byte c = pic == 0 || pic == 4 || pic == 8 ? bg1 : gold1; for (int i = 0; i < n; i++) { double u = (i + 0.2 + 0.6 * Rn(i, 1)) * W / n, v = i % 2 == 0 ? H * (0.90 + 0.05 * Rn(i, 2)) : H * (0.06 + 0.05 * Rn(i, 2)); Cloud(u, v, W * 0.62 / n * (0.7 + 0.6 * Rn(i, 3)), 4.4 * s, c); } }
        void Blade(double u, double v, double len, double deg, double w, double bend, byte c, int e = 0) { double t = deg * PI / 180, x = Cos(t), y = Sin(t); Stroke(new[] { u, v, u + x * len * 0.5 - y * bend * 0.5, v + y * len * 0.5 + x * bend * 0.5, u + x * len - y * bend * 1.6, v + y * len + x * bend * 1.6 }, w * 0.5, 0.3, c, e, true, w); }
        void Flower(double u, double v, double r, int petals, byte c, byte c1, byte heart, int e = 1) { for (int i = 0; i < petals; i++) { double t = 90 + i * 360.0 / petals; Ell(u + Cos(t * PI / 180) * r * 0.56, v + Sin(t * PI / 180) * r * 0.56, r * 0.48, r * 0.40, t, i % 2 == 0 ? c : c1, e); } Disc(u, v, r * 0.24, heart, e + (e > 0 ? 1 : 0)); }

        void Paint()
        {
            for (int u = 0; u < W; u++) for (int v = 0; v < H; v++) C[u, v] = bg; int n = Max(1, (int)Round(W / (48.0 * s))); switch (pic)
            {
                case 0: Clouds(n * 2 + 1); Pine(); break; case 1: Wave(); break; case 2: Bamboo(); break; case 3: Plum(); break; case 4: Iris(); break; case 5: Koi(); break; case 6: Mountains(); break; case 7: Dragon(); break; case 8: Maple(); break; case 9: Peony(); break; default: Pattern(); break;
            }
        }
        void Pine()
        {
            double k = s; Area(0, 0, W, 10 * k, (x, y) => y < (4 + 3 * Sin(x / W * 5 + 1)) * k, grn1); Area(0, 0, W, 10 * k, (x, y) => y < (2.6 + 3 * Sin(x / W * 5 + 0.7)) * k, grn); double wa = W * 0.34; Area(0, 0, wa + 8 * k, 9 * k, (x, y) => y < 6.4 * k - Sq(Max(0, x - wa * 0.7) / (6 * k)) * k, blu, 0); for (int r = 0; r < 3; r++) for (double x = 0; x < wa; x += 7 * k) { double cx = x + (r % 2) * 3.5 * k; if (cx > wa * 0.86) continue; Stroke(new[] { cx - 2.6 * k, (1 + r * 2) * k, cx, (2 + r * 2) * k, cx + 2.6 * k, (1 + r * 2) * k }, 0.4 * k, 0.4 * k, blu1); }
            double tx = W * 0.80; double X(double q) => tx + q * k; Stroke(new[] { X(6), 0, X(3), 9 * k, X(8), 18 * k, X(1), 27 * k, X(3), 37 * k }, 3.2 * k, 1.5 * k, brn, 1); Stroke(new[] { X(4.6), 2 * k, X(2), 9 * k, X(6.6), 18 * k, X(0), 27 * k }, 0.7 * k, 0.5 * k, brn1, 1); double reach = Min(W * 0.50, 46 * k); Stroke(new[] { X(6), 17 * k, X(-6), 21 * k, X(-reach / k * 0.55), 19 * k, X(-reach / k), 25 * k }, 1.8 * k, 0.8 * k, brn, 1); Stroke(new[] { X(1), 28 * k, X(-8), 31 * k, X(-17), 31 * k }, 1.4 * k, 0.8 * k, brn, 1); Stroke(new[] { X(6), 21 * k, X(13), 25 * k, X(20), 25 * k }, 1.4 * k, 0.8 * k, brn, 1);
            void Pad(double q, double v, double w) { Ell(X(q), v * k, w * k, w * 0.46 * k, 0, grn2, 1); Ell(X(q), (v + 0.8) * k, w * 0.94 * k, w * 0.42 * k, 0, grn, 1); for (int i = -2; i <= 2; i++) Stroke(new[] { X(q + i * w * 0.34), v * k, X(q + i * w * 0.42), (v + w * 0.30) * k }, 0.4 * k, 0.3 * k, grn1, 1, false); } double rr = reach / k; Pad(-rr, 27, 7.4); Pad(-rr * 0.66, 23.4, 6.4); Pad(-rr * 0.36, 26, 5.4); Pad(-19, 34.4, 7); Pad(-8, 36, 5.6); Pad(3, 41, 8.4); Pad(14, 33, 5.6); Pad(20, 27.4, 6); Pad(12, 20.4, 4.6);
            Crane(W * 0.44, 4 * k, 1.0 * k, false); if (W > 60 * k) Crane(W * 0.44 + 13 * k, 3.4 * k, 0.86 * k, true); FlyCrane(W * 0.20, H * 0.66, 1.0 * k); if (W > 120 * k) { FlyCrane(W * 0.33, H * 0.80, 0.8 * k); Crane(W * 0.60, 3.6 * k, 0.9 * k, false); }
        }
        void Crane(double u, double v, double k, bool flip)
        {
            foreach (double q in new[] { -0.8, 1.2 }) Stroke(At(u, v, k, 0, flip, q, 0, q + 0.3, 5, q, 9), 0.4 * k, 0.4 * k, ink, 1); Ell(u, v + 11 * k, 5.4 * k, 3.4 * k, flip ? -14 : 14, wh, 1); Poly(At(u, v, k, 0, flip, 2, 12, 9, 11.4, 9.4, 8, 5, 8.4), ink, 1); Stroke(At(u, v, k, 0, flip, -4, 12.4, -6.4, 15.6, -4.2, 18.4, -5.4, 21.4), 1.1 * k, 0.8 * k, wh, 1); Stroke(At(u, v, k, 0, flip, -5.6, 14, -6.2, 16, -4.4, 18.4), 0.7 * k, 0.6 * k, ink, 1); Disc(At(u, v, k, 0, flip, -5.6, 21.6)[0], v + 21.6 * k, 1.4 * k, wh, 1); Disc(At(u, v, k, 0, flip, -5.2, 22.6)[0], v + 22.6 * k, 0.8 * k, red, 1); Stroke(At(u, v, k, 0, flip, -6.8, 21.4, -10, 20.6), 0.5 * k, 0.4 * k, grey, 1, false);
        }
        void FlyCrane(double u, double v, double k)
        {
            Stroke(At(u, v, k, 0, false, 4, -0.4, 10, -1.4), 0.5 * k, 0.4 * k, ink, 1, false); foreach (int q in new[] { -1, 1 }) { Poly(At(u, v, k, 0, false, -2.6, 0, 2.6, 0, 7, q * 9.6, 3.6, q * 10.4, -1, q * 6), wh, 1); Poly(At(u, v, k, 0, false, 2.4, q * 1.6, 7.2, q * 9.6, 8.6, q * 7.4, 4.4, q * 1.2), ink, 1); } Ell(u, v, 5 * k, 1.9 * k, 0, wh, 2); Stroke(At(u, v, k, 0, false, -4.4, 0, -10, 1.4), 0.8 * k, 0.6 * k, wh, 1, false); Disc(u - 10.4 * k, v + 1.6 * k, 1.0 * k, red, 1); Stroke(At(u, v, k, 0, false, -11, 1.5, -14, 1.2), 0.4 * k, 0.4 * k, grey, 1, false);
        }
        void Wave()
        {
            double k = s; Area(0, H * 0.55, W, H, (x, y) => y > H * 0.72, bg1); Disc(W * 0.86, H * 0.80, 5 * k, red, 1); double fx = W * 0.64, fw = Min(W * 0.30, 34 * k), fh = 23 * k, fy = 12 * k; Area(fx - fw, fy, fx + fw, fy + fh, (x, y) => { double t = Abs(x - fx) / fw; return y - fy < fh * Pow(1 - t, 1.45) * 1.06 + 0.2 * k && Abs(x - fx) > -1; }, blu, 0); Area(fx - fw, fy, fx + fw, fy + fh + 1, (x, y) => { double t = Abs(x - fx) / fw, top = fh * Pow(1 - t, 1.45) * 1.06; return y - fy < top && y - fy > fh * 0.60 + 2.4 * k * Abs(Frac((x - fx) / (5 * k)) - 0.5) * 2; }, wh, 0);
            for (int r = 5; r >= 0; r--) { double R = 5.4 * k, y0 = (r * 2.5 - 1) * k; for (double x = (r % 2) * R; x < W + R; x += 2 * R) { double cx = x; Area(cx - R, y0, cx + R, y0 + R, (px, py) => Sq(px - cx) + Sq(py - y0) < R * R, blu2); Area(cx - R, y0, cx + R, y0 + R, (px, py) => { double q = Sqrt(Sq(px - cx) + Sq(py - y0)); return q > R - 1.05 && q < R || q > R * 0.5 && q < R * 0.5 + 1.05; }, wh); Area(cx - R, y0, cx + R, y0 + R, (px, py) => Sq(px - cx) + Sq(py - y0) < Sq(R * 0.5), blu1); } }
            double X(double q) => q * k * Clamp(W / (96 * s), 0.6, 1.5); Poly(Curve(new[] { X(-6), 0, X(-2), 20 * k, X(4), 33 * k, X(14), 41 * k, X(26), 42 * k, X(36), 37 * k, X(41), 29 * k, X(40), 24 * k, X(36), 27 * k, X(30), 31 * k, X(24), 29 * k, X(20), 22 * k, X(21), 14 * k, X(28), 8 * k, X(40), 5 * k, X(48), 0 }), blu, 1); for (int i = 0; i < 4; i++) { double q = i * 3.6; Stroke(new[] { X(1 + q), 2 * k, X(3.4 + q * 0.8), (18 - i) * k, X(9 + q * 0.9), (29 - i * 0.6) * k, X(17 + q * 0.7), (36 - i * 1.0) * k, X(27 + q * 0.5), (36.4 - i * 1.4) * k }, 0.5 * k, 0.5 * k, i % 2 == 0 ? blu1 : wh, 1); } var cr = Curve(new[] { X(3), 34 * k, X(13), 41.4 * k, X(26), 42.6 * k, X(36), 37.6 * k, X(41.4), 29 * k, X(40), 23.6 * k }); for (int i = 0; i < cr.Length; i += 4) { Disc(cr[i], cr[i + 1], (1.3 + 0.9 * Rn(i, 4)) * k, wh, 2); if (i > cr.Length * 0.45) Stroke(new[] { cr[i], cr[i + 1], cr[i] - (1.6 + Rn(i, 6)) * k, cr[i + 1] - (4.2 + 2 * Rn(i, 8)) * k }, 0.8 * k, 0.4 * k, wh, 2, false); } for (int i = 0; i < 16; i++) Disc(X(30 + 26 * Rn(i, 1)), (30 + 14 * Rn(i, 2)) * k, 0.6 * k, wh, 1);
            double bx = W * 0.62, by = 9 * k; Poly(new[] { bx - 9 * k, by + 3 * k, bx - 6 * k, by, bx + 7 * k, by, bx + 11 * k, by + 4 * k, bx + 6 * k, by + 1.8 * k, bx - 5 * k, by + 1.8 * k }, brn1, 1); for (int i = 0; i < 4; i++) { Disc(bx + (-3.6 + i * 2.8) * k, by + 3.2 * k, 0.9 * k, wh, 1); } if (a.On("clouds")) { Cloud(W * 0.44, H * 0.90, W * 0.10, 3 * k, gold1); Cloud(W * 0.95, H * 0.62, W * 0.12, 3 * k, gold1); }
        }
        void Bamboo()
        {
            double k = s; Disc(W * 0.24, H * 0.74, 7 * k, wh); int n = Max(3, (int)(W / (9 * k))); for (int pass = 0; pass < 2; pass++) for (int i = 0; i < n; i++) if ((Rn(i, 1) > 0.45) == (pass == 1)) { double u = (i + 0.5 + 0.5 * (Rn(i, 2) - 0.5)) * W / n, lean = (Rn(i, 3) - 0.5) * 7 * k, r = (pass == 1 ? 1.7 : 1.1) * k, top = H * (pass == 1 ? 1.06 : 0.86 + 0.2 * Rn(i, 5)); byte c = pass == 1 ? grn : grn1; Stroke(new[] { u, -1, u + lean, top }, r, r * 0.8, c, pass, false); if (r > 1.2) Stroke(new[] { u - r * 0.4, -1, u + lean - r * 0.4, top }, 0.4 * k, 0.4 * k, pass == 1 ? grn1 : gold1, pass, false); for (double v = (3 + 5 * Rn(i, 4)) * k; v < top; v += (8 + 2 * Rn(i, 6)) * k) { double x = u + lean * v / top; Area(x - r - 1, v, x + r + 1, v + Max(1, 0.9 * k), (px, py) => Abs(px - x) < r + 0.1, pass == 1 ? grn2 : grn, pass); if (v > H * 0.36 && Rn(i * 7 + (int)v, 2) > 0.35) { int d = Rn(i + (int)v, 3) > 0.5 ? 1 : -1; double lx = x + d * 5 * k, ly = v + 2.4 * k; Stroke(new[] { x, v, lx, ly }, 0.4 * k, 0.4 * k, grn2, pass, false); for (int q = 0; q < 4; q++) Blade(lx, ly, (6 + 2 * Rn(q, i)) * k, d > 0 ? -72 + q * 30 : 252 - q * 30, 0.95 * k, 0, q % 2 == 0 ? grn2 : c, pass); } } } Area(0, 0, W, 9 * k, (x, y) => y < (3 + 2 * Sin(x * 0.11 / k)) * k, bg1, 0); if (a.On("clouds")) { Cloud(W * 0.7, H * 0.10, W * 0.3, 4 * k, gold1); Cloud(W * 0.12, H * 0.16, W * 0.16, 3.4 * k, gold1); } for (int i = 0; i < 2; i++) { double u = W * (0.40 + 0.34 * i), v = H * (0.42 + 0.16 * i); Ell(u, v, 2.6 * k, 1.7 * k, 24, brn1, 2); Disc(u - 2.2 * k, v + 1.6 * k, 1.3 * k, brn, 2); Stroke(new[] { u + 2 * k, v - 0.6 * k, u + 5 * k, v - 2 * k }, 0.6 * k, 0.4 * k, brn, 2, false); Disc(u - 0.6 * k, v - 0.8 * k, 0.9 * k, wh, 2); }
        }
        void Plum()
        {
            double k = s; Disc(W * 0.70, H * 0.68, 11 * k, g.C(0xf3e6b4)); Clouds(3); double[] mb = { -2, 6 * k, W * 0.10, 12 * k, W * 0.20, 10 * k, W * 0.34, 20 * k, W * 0.50, 23 * k, W * 0.64, 33 * k, W * 0.84, 37 * k, W * 0.97, 43 * k }; var br = Curve(mb, 12); Stroke(mb, 3.2 * k, 0.8 * k, brn, 1); for (int i = 0; i < br.Length - 2; i += 6) Disc(br[i], br[i + 1] + 0.7 * k, 0.6 * k, brn1, 1); var tips = new List<double>(); for (int i = 1; i < 11; i++) { int j = (int)(i / 11.5 * (br.Length / 2)) * 2; double u = br[j], v = br[j + 1], d = i % 2 == 0 ? 1 : -1, l = (8 + 7 * Rn(i, 1)) * k, t = (d > 0 ? 66 : -28) + 24 * (Rn(i, 2) - 0.5); double x1 = u + Cos(t * PI / 180) * l, y1 = v + Sin(t * PI / 180) * l; Stroke(new[] { u, v, (u + x1) / 2 + 1.4 * k, (v + y1) / 2, x1, y1 }, 1.1 * k, 0.5 * k, brn, 1); tips.AddRange(new[] { x1, y1, (u + x1) / 2, (v + y1) / 2 }); double t2 = t + 40 * d; Stroke(new[] { (u + x1) / 2, (v + y1) / 2, (u + x1) / 2 + Cos(t2 * PI / 180) * l * 0.5, (v + y1) / 2 + Sin(t2 * PI / 180) * l * 0.5 }, 0.6 * k, 0.5 * k, brn, 1, false); tips.AddRange(new[] { (u + x1) / 2 + Cos(t2 * PI / 180) * l * 0.5, (v + y1) / 2 + Sin(t2 * PI / 180) * l * 0.5 }); } for (int i = 0; i < tips.Count; i += 2) { double r = (2.5 + 1.1 * Rn(i, 4)) * k; if (Rn(i, 5) > 0.8) { Disc(tips[i], tips[i + 1], 1.1 * k, red1, 2); continue; } bool w = Rn(i, 6) > 0.55; Flower(tips[i], tips[i + 1], r, 5, w ? wh : pink, w ? pink : wh, gold1); } for (int i = 0; i < 14; i++) Disc(W * Rn(i, 7), H * 0.5 * Rn(i, 8), 0.7 * k, pink, 1);
        }
        void Iris()
        {
            double k = s; Clouds(2 * (int)Max(1, W / (60 * k)) + 1); Area(0, 0, W, 5 * k, (x, y) => y < (2.4 + 1.2 * Sin(x * 0.09 / k)) * k, blu, 0); Area(0, 0, W, 5 * k, (x, y) => Abs(y - (1.2 + 1.0 * Sin(x * 0.2 / k)) * k) < 0.5, gold1, 0); int n = Max(2, (int)(W / (15 * k))); for (int i = 0; i < n; i++) { double u = (i + 0.5) * W / n + (Rn(i, 1) - 0.5) * 5 * k, up = (9 + 12 * (0.5 + 0.5 * Sin(i * 1.35 + seed))) * k; for (int q = 0; q < 9; q++) { double d = (q - 4) * 1.5 * k; Blade(u + d * 0.7, 1.4 * k, (13 + 9 * Rn(i * 9 + q, 2)) * k + up * 0.4, 90 - (q - 4) * 5, 1.15 * k, (q - 4) * -0.4 * k, q % 3 == 0 ? grn1 : q % 3 == 1 ? grn : grn2, 1); } for (int q = 0; q < 3; q++) { double fu = u + (q - 1) * 5.4 * k, fv = up + (14 + 5.4 * (q == 1 ? 1.5 : Rn(i * 3 + q, 4))) * k; Stroke(new[] { u + (q - 1) * 1.4 * k, 6 * k, fu, fv }, 0.6 * k, 0.5 * k, grn, 1, false); Ell(fu, fv + 2.4 * k, 1.5 * k, 2.9 * k, 0, pur, 2); Ell(fu - 1.7 * k, fv + 1.8 * k, 1.2 * k, 2.4 * k, 24, pur1, 2); Ell(fu + 1.7 * k, fv + 1.8 * k, 1.2 * k, 2.4 * k, -24, pur1, 2); Ell(fu - 2.6 * k, fv - 1.2 * k, 2.6 * k, 1.4 * k, 32, pur, 2); Ell(fu + 2.6 * k, fv - 1.2 * k, 2.6 * k, 1.4 * k, -32, pur, 2); Ell(fu, fv - 1.6 * k, 1.4 * k, 2.4 * k, 0, pur, 2); Stroke(new[] { fu, fv, fu, fv - 2 * k }, 0.5 * k, 0.5 * k, gold1, 2, false); } }
        }
        void Koi()
        {
            double k = s; for (int i = 0; i < 9; i++) { double u = W * Rn(i, 1), v = H * Rn(i, 2); for (int q = 1; q < 4; q++) { double r = q * 3.4 * k; Area(u - r - 1, v - r - 1, u + r + 1, v + r + 1, (x, y) => Abs(Sqrt(Sq(x - u) + Sq((y - v) * 1.7)) - r) < 0.62, bg1); } } int n = Max(3, (int)(W / (22 * k))); for (int i = 0; i < n; i++) { double u = (i + 0.5) * W / n, v = H * (0.28 + 0.44 * (i % 2 == 0 ? 0.15 + 0.3 * Rn(i, 3) : 0.65 + 0.3 * Rn(i, 3))), t = (Rn(i, 4) * 80 - 40 + (i % 3 == 0 ? 180 : 0)) * PI / 180, L = (15 + 3 * Rn(i, 5)) * k; byte c0 = i % 3 == 1 ? org : wh, c1 = i % 3 == 0 ? red : i % 3 == 1 ? wh : ink; double cs = Cos(t), sn = Sin(t), wag = i % 2 == 0 ? 1 : -1; double[] P(double q, double o) => new[] { u + (q * cs - (o + wag * 1.8 * k * Sin(q / L * 2.6)) * sn), v + (q * sn + (o + wag * 1.8 * k * Sin(q / L * 2.6)) * cs) }; void Fin(double q, double o, double q1, double o1, double r) { var x = P(q, o); var y = P(q1, o1); Stroke(new[] { x[0], x[1], y[0], y[1] }, r, r * 1.5, i % 3 == 1 ? org : g.C(0xe9d9c4), 1, false); } foreach (int f in new[] { -1, 1 }) { Fin(L * 0.36, f * 2 * k, L * 0.20, f * 5.8 * k, 0.9 * k); for (int q = 0; q < 3; q++) Fin(-L * 0.36, 0, -L * (0.72 + 0.03 * q), f * (0.6 + q * 1.5) * k, 0.8 * k); } for (int q = 0; q <= 16; q++) { double z = -0.8 + q / 16.0 * 1.6, r = 3.5 * k * Pow(Max(0, 1 - Pow(Abs(z - 0.25) / 1.08, 2.2)), 0.7); var x = P(z * L * 0.62 + L * 0.1, 0); bool pt = Hash(q / 3 + i * 5, 4, seed) > 0.5; Disc(x[0], x[1], Max(0.8, r), pt ? c1 : c0, 2); } foreach (int f in new[] { -1, 1 }) { var x = P(L * 0.56, f * 1.2 * k); Disc(x[0], x[1], 0.5 * k, ink, 2); } } int m = Max(3, (int)(W / (24 * k))); for (int i = 0; i < m; i++) { double u = (i + 0.2 + 0.6 * Rn(i, 6)) * W / m, v = i % 2 == 0 ? H * (0.80 + 0.1 * Rn(i, 7)) : H * (0.10 + 0.1 * Rn(i, 7)); for (int q = 0; q < 3; q++) { double pu = u + (q - 1) * 7.6 * k, pv = v + (q == 1 ? 3 : 0) * k, r = (4.6 - q * 0.5) * k, t0 = Rn(i * 3 + q, 8) * 6; Area(pu - r, pv - r, pu + r, pv + r, (x, y) => { double d = Sqrt(Sq(x - pu) + Sq(y - pv)), an = Atan2(y - pv, x - pu); return d < r && Abs(IEEERemainder(an - t0, 2 * PI)) > 0.34; }, grn, 1); Area(pu - r, pv - r, pu + r, pv + r, (x, y) => { double d = Sqrt(Sq(x - pu) + Sq(y - pv)), an = Atan2(y - pv, x - pu); return d < r * 0.9 && Abs(IEEERemainder(an - t0, 2 * PI)) > 0.34 && Frac((an - t0) / (2 * PI) * 7) < 0.6 / Max(1, d) * 1.2; }, grn1, 1); } Flower(u + 2 * k, v + 1 * k, 3.6 * k, 7, pink, wh, gold1, 2); }
        }
        void Mountains()
        {
            double k = s; Disc(W * 0.74, H * 0.80, 5.4 * k, red); byte[] cs = { g.C(0xcdd3cc), g.C(0xa9b8b4), g.C(0x7f9a99), g.C(0x567a7e), g.C(0x35565c) }; for (int l = 0; l < 5; l++) { double y0 = H * (0.60 - l * 0.13), am = (19 - l * 2.4) * k; double T(double x) { double q = x / (26 * k) + l * 7.3 + seed; double p = Noise(q, l * 3.1, seed) * 0.75 + Noise(q * 2.7, l * 5.1, seed) * 0.25; return y0 + am * (Pow(p, 1.4) * 1.7 - 0.32); } int ll = l; Area(0, 0, W, H, (x, y) => y < T(x) && y > T(x) - (22 - ll * 1.6) * k - 3 * k * Noise(x / (9 * k), ll * 9, seed), cs[l], l == 4 ? 1 : 0); if (l < 4) Area(0, 0, W, H, (x, y) => { double tp = T(x); return y < tp && y > tp - 1.2 * k && T(x + 1) < tp; }, cs[Min(4, l + 1)]); if (l >= 2) for (double x = 3 * k; x < W; x += (4 + 5 * Rn((int)(x + l * 50), 1)) * k) { double y = T(x), h = (3 + 2.4 * Rn((int)(x + l * 50), 2)) * k * (0.6 + l * 0.16); Poly(new[] { x - h * 0.34, y - 0.6 * k, x + h * 0.34, y - 0.6 * k, x, y + h }, l == 4 ? grn2 : cs[Min(4, l + 1)], l == 4 ? 1 : 0); } }
            double px = W * 0.30, py = H * 0.30; for (int i = 0; i < 4; i++) { double w = (6.4 - i * 1.1) * k, y = py + i * 4.4 * k; Area(px - w * 0.6, y, px + w * 0.6, y + 3 * k, (x, y1) => true, red, 1); Poly(new[] { px - w * 1.15, y + 2.4 * k, px - w * 0.5, y + 4.4 * k, px + w * 0.5, y + 4.4 * k, px + w * 1.15, y + 2.4 * k, px + w * 1.2, y + 3.4 * k, px + w * 0.4, y + 4.8 * k, px - w * 0.4, y + 4.8 * k, px - w * 1.2, y + 3.4 * k }, ink, 1); Area(px - w * 1.1, y + 2.6 * k, px + w * 1.1, y + 3.8 * k, (x, y1) => Abs(x - px) < w * (1.1 - (y1 - y - 2.6 * k) / (3 * k)), ink, 1); } Stroke(new[] { px, py + 17 * k, px, py + 21 * k }, 0.6 * k, 0.5 * k, gold, 1, false); Area(W * 0.52, 0, W * 0.52 + 3 * k, H * 0.44, (x, y) => true, wh, 1); Area(W * 0.52, 0, W * 0.52 + 3 * k, H * 0.44, (x, y) => (int)((x - W * 0.52) * 1.0) % 2 == 1 && Frac(y / (6 * k) + x) < 0.6, blu1, 1); for (int i = 0; i < 6; i++) { double u = W * 0.52 + 1.5 * k + (i - 2.5) * 1.7 * k; Disc(u, (3 + i % 2) * k, 1.7 * k, wh, 1); } if (a.On("clouds")) for (int i = 0; i < 5; i++) Cloud(W * (0.06 + 0.22 * i), H * (i % 2 == 0 ? 0.13 : 0.44), W * 0.22, 2.6 * k, bg, 0); for (int i = 0; i < 5; i++) { double u = W * (0.80 + 0.03 * i), v = H * (0.62 + 0.025 * (i % 3)); Stroke(new[] { u - 1.6 * k, v + 0.8 * k, u, v, u + 1.6 * k, v + 0.8 * k }, 0.3 * k, 0.3 * k, ink, 0, false); }
        }
        void Dragon()
        {
            double k = s; byte c0 = pic == 7 && a["ground"] != 1 ? gold : grn, c1 = c0 == gold ? gold1 : grn1, c2 = c0 == gold ? g.C(0x9c6f24) : grn2; for (int i = 0; i < 6; i++) { double u = W * (0.08 + 0.17 * i), v = H * (i % 2 == 0 ? 0.20 : 0.78) + (Rn(i, 1) - 0.5) * 6 * k; Cloud(u, v, W * 0.09, 3.6 * k, bg1); for (int q = 0; q < 14; q++) { double t = q * 0.5, r = 3.6 * k * (1 - q / 16.0); Disc(u + Cos(t) * r, v + Sin(t) * r, 0.62 * k, blu1); } }
            var p = Curve(new[] { W * 0.03, H * 0.34, W * 0.10, H * 0.17, W * 0.20, H * 0.32, W * 0.28, H * 0.70, W * 0.40, H * 0.75, W * 0.48, H * 0.42, W * 0.57, H * 0.20, W * 0.67, H * 0.30, W * 0.71, H * 0.56, W * 0.78, H * 0.66 }, 26); int n = p.Length / 2; double Rd(double t) => (t < 0.7 ? 0.9 + 3.3 * t / 0.7 : 4.2 - 0.6 * (t - 0.7) / 0.3) * k; for (int i = 1; i < n - 1; i += 1) { double t = i / (double)n, r = Rd(t), dx = p[i * 2 + 2] - p[i * 2 - 2], dy = p[i * 2 + 3] - p[i * 2 - 1], l = Max(1e-6, Sqrt(dx * dx + dy * dy)), nx = -dy / l, ny = dx / l; if (i % 7 == 3 && t > 0.05) Poly(new[] { p[i * 2] + nx * r * 0.7 - dx / l * r * 0.6, p[i * 2 + 1] + ny * r * 0.7 - dy / l * r * 0.6, p[i * 2] + nx * r * 0.7 + dx / l * r * 0.6, p[i * 2 + 1] + ny * r * 0.7 + dy / l * r * 0.6, p[i * 2] + nx * r * 1.9 - dx / l * r * 0.4, p[i * 2 + 1] + ny * r * 1.9 - dy / l * r * 0.4 }, red, 1); }
            for (int leg = 0; leg < 4; leg++) { double t = new[] { 0.30, 0.40, 0.72, 0.82 }[leg]; int i = (int)(t * n); double u = p[i * 2], v = p[i * 2 + 1], d = leg % 2 == 0 ? -1 : 1, dn = v > H * 0.5 ? -1 : 1; double x1 = u + d * 6 * k, y1 = v + dn * 6.4 * k, x2 = x1 + d * 4.4 * k, y2 = y1 - dn * 1.4 * k; Stroke(new[] { u, v, x1, y1, x2, y2 }, 1.9 * k, 1.1 * k, c0, 1); for (int q = -1; q <= 2; q++) { double w = (d > 0 ? 0 : 180) + q * 34 * d; Stroke(new[] { x2, y2, x2 + Cos(w * PI / 180) * 3.2 * k, y2 + Sin(w * PI / 180) * 3.2 * k }, 0.6 * k, 0.4 * k, wh, 1, false); } }
            for (int i = 0; i < n; i++) Disc(p[i * 2], p[i * 2 + 1], Rd(i / (double)n) + 0.5, c2, 1); for (int i = 0; i < n; i++) Disc(p[i * 2], p[i * 2 + 1], Rd(i / (double)n) - 0.4 * k, c0, 2); for (int i = 1; i < n - 1; i++) { double r = Rd(i / (double)n), dx = p[i * 2 + 2] - p[i * 2 - 2], dy = p[i * 2 + 3] - p[i * 2 - 1], l = Max(1e-6, Sqrt(dx * dx + dy * dy)); double nx = -dy / l, ny = dx / l; if (i % 4 < 2) foreach (double o in new[] { 0.1, 0.62 }) Disc(p[i * 2] + nx * r * (o + (i / 4 % 2) * 0.24), p[i * 2 + 1] + ny * r * (o + (i / 4 % 2) * 0.24), 0.6 * k, c2, 2); if (i % 4 < 2) Disc(p[i * 2] - nx * r * 0.6, p[i * 2 + 1] - ny * r * 0.6, 0.9 * k, c1, 2); }
            double hx = W * 0.80, hy = H * 0.68; for (int q = 0; q < 7; q++) Stroke(new[] { hx - 2 * k, hy + (q - 3) * 1.3 * k, hx - 7 * k, hy + (q - 3) * 2.6 * k, hx - 11 * k, hy + (q - 3) * 3.0 * k + 2 * k }, 1.0 * k, 0.4 * k, q % 2 == 0 ? red : org, 1); Poly(At(hx, hy, k, -14, false, -4, -3, -4, 4, 1, 5.4, 6, 3.4, 11, 3.2, 12.4, 1.4, 11, 0.2, 5, -0.2, 10, -2.6, 9, -4, 3, -3.8), c0, 2); Poly(At(hx, hy, k, -14, false, 4.4, -0.2, 11, 0.2, 9.6, -2.4, 5, -1.8), red, 1); foreach (double q in new[] { 6.0, 8, 10 }) Stroke(At(hx, hy, k, -14, false, q, 0.2, q, -1), 0.4 * k, 0.4 * k, wh, 2, false); Disc(At(hx, hy, k, -14, false, 3, 2.8)[0], At(hx, hy, k, -14, false, 3, 2.8)[1], 1.3 * k, wh, 2); Disc(At(hx, hy, k, -14, false, 3.4, 2.6)[0], At(hx, hy, k, -14, false, 3.4, 2.6)[1], 0.7 * k, ink, 2); foreach (double q in new[] { 0.0, 2.6 }) Stroke(At(hx, hy, k, -14, false, q - 1, 4.4, q - 5, 8, q - 6, 12), 0.9 * k, 0.5 * k, wh, 2); Stroke(At(hx, hy, k, -14, false, 11.6, 2, 14, 5, 12.4, 9), 0.4 * k, 0.4 * k, c1, 1); Stroke(At(hx, hy, k, -14, false, 11.4, 0.6, 14.4, -2.4, 13, -7), 0.4 * k, 0.4 * k, c1, 1); Disc(W * 0.955, H * 0.40, 3.2 * k, wh, 2); Disc(W * 0.955, H * 0.40, 2.2 * k, red1, 2); foreach (int q in new[] { 0, 1, 2 }) Stroke(new[] { W * 0.955 + (q - 1) * 2 * k, H * 0.40 + 3 * k, W * 0.955 + (q - 1) * 3 * k, H * 0.40 + 6.4 * k }, 0.8 * k, 0.4 * k, org, 1, false);
        }
        void Maple()
        {
            double k = s; Clouds(3); double Y(double x) => H * (0.36 + 0.16 * Sin(x / W * 2 * PI * Max(0.7, W / (110 * k)) + 0.6)); double Hw(double x) => (8 + 3 * Sin(x / (21 * k))) * k; Area(0, 0, W, H, (x, y) => Abs(y - Y(x)) < Hw(x), blu2, 0); Area(0, 0, W, H, (x, y) => { double d = (y - Y(x)) / Hw(x); if (Abs(d) > 0.96) return false; double q = d * 2.6 + 0.5 * Sin(x / (7 * k) + d * 2); return Abs(Frac(q) - 0.5) < 0.62 / (2 * Hw(x) / 2.6 / 1.6); }, blu1, 0); for (int i = 0; i < 6; i++) { double u = W * (i + 0.5) / 6, v = Y(u) + (Rn(i, 1) - 0.5) * 6 * k; for (int q = 0; q < 20; q++) { double t = q * 0.55, r = 4 * k * (1 - q / 22.0); Disc(u + Cos(t) * r, v + Sin(t) * r * 0.8, 0.6 * k, gold1); } }
            void Mp(double u, double v, double r, double t, byte c, byte c1, int e) { for (int i = -3; i <= 3; i++) { double an = t + i * 42, l = r * (i == 0 ? 1.1 : Abs(i) == 1 ? 1 : Abs(i) == 2 ? 0.8 : 0.5); Blade(u, v, l, an, r * 0.20, 0, i % 2 == 0 ? c : c1, e); } Stroke(new[] { u, v, u - Cos(t * PI / 180) * r * 0.7, v - Sin(t * PI / 180) * r * 0.7 }, 0.4 * k, 0.3 * k, brn, e, false); } int n = (int)(W * H / (150 * k * k)); for (int i = 0; i < n; i++) { double u = W * Rn(i, 2), v = H * Rn(i, 3); byte c = i % 4 == 0 ? org : i % 4 == 1 ? gold : red; if (Rn(i, 4) > 0.3 || v > H * 0.6) Mp(u, v, (3.0 + 2.2 * Rn(i, 5)) * k, Rn(i, 6) * 360, c, c == red ? red1 : c == org ? gold1 : org, 1); } Stroke(new[] { W * 1.02, H * 0.98, W * 0.86, H * 0.86, W * 0.70, H * 0.92, W * 0.56, H * 0.84 }, 1.7 * k, 0.6 * k, brn, 1); Stroke(new[] { W * 0.86, H * 0.86, W * 0.80, H * 0.72, W * 0.72, H * 0.70 }, 1.0 * k, 0.5 * k, brn, 1); for (int i = 0; i < 12; i++) { double t = i / 11.0; Mp(W * (0.98 - 0.42 * t), H * (0.88 - 0.13 * Rn(i, 8)), (4 + 1.4 * Rn(i, 9)) * k, 230 + 80 * Rn(i, 7), i % 3 == 0 ? org : red, red1, 2); }
        }
        void Peony()
        {
            double k = s; Clouds(3); int n = Max(2, (int)(W / (24 * k))); for (int i = 0; i < n; i++) { double u = (i + 0.5) * W / n, v = H * (i % 2 == 0 ? 0.60 : 0.40) + (Rn(i, 1) - 0.5) * 5 * k; Stroke(new[] { u + 5 * k, 0, u + 2 * k, v * 0.5, u, v }, 1.0 * k, 0.7 * k, grn2, 1); for (int q = 0; q < 7; q++) { double y = v * (0.16 + 0.11 * q), d = q % 2 == 0 ? 1 : -1, x = u + 4 * k * (1 - y / v), t = d > 0 ? 28 : 152; Blade(x, y, 10 * k, t, 2.0 * k, d * 1.0 * k, q % 3 == 0 ? grn1 : grn, 1); Blade(x, y, 7 * k, t + d * 34, 1.6 * k, 0, grn2, 1); } byte c = i % 3 == 0 ? red : i % 3 == 1 ? pink : wh, c1 = i % 3 == 0 ? red1 : i % 3 == 1 ? wh : pink, c2 = i % 3 == 0 ? g.C(0x8f2430) : i % 3 == 1 ? g.C(0xcf6f8c) : g.C(0xe2d6c4); double R = 8.4 * k; for (int q = 0; q < 9; q++) { double t = q * 2 * PI / 9; Disc(u + Cos(t) * R * 0.66, v + Sin(t) * R * 0.60, R * 0.36, q % 2 == 0 ? c : c1, 1); } for (int q = 0; q < 7; q++) { double t = q * 2 * PI / 7 + 0.4; Disc(u + Cos(t) * R * 0.38, v + Sin(t) * R * 0.36, R * 0.30, q % 2 == 0 ? c2 : c, 1); } for (int q = 0; q < 5; q++) { double t = q * 2 * PI / 5; Disc(u + Cos(t) * R * 0.17, v + Sin(t) * R * 0.17, R * 0.19, q % 2 == 0 ? c1 : c, 2); } Disc(u, v, R * 0.13, gold1, 2); double bv = i % 2 == 0 ? H * 0.24 : H * 0.80, bu = u + (i % 2 == 0 ? -6 : 5) * k; if (i % 2 == 1) { foreach (int f in new[] { -1, 1 }) { Ell(bu + f * 3 * k, bv + 1.6 * k, 3.2 * k, 2.4 * k, f * 34, i % 4 == 1 ? org : blu1, 1); Ell(bu + f * 2.2 * k, bv - 1.8 * k, 2.0 * k, 1.7 * k, -f * 30, i % 4 == 1 ? gold1 : blu, 1); Disc(bu + f * 3.6 * k, bv + 1.8 * k, 0.8 * k, wh, 1); } Stroke(new[] { bu, bv - 2.4 * k, bu, bv + 2.4 * k }, 0.6 * k, 0.6 * k, ink, 2, false); } else { Stroke(new[] { u + 4 * k, H * 0.12, bu, bv }, 0.6 * k, 0.5 * k, grn2, 1, false); Disc(bu, bv, 2.5 * k, c, 1); Disc(bu, bv - 0.8 * k, 1.9 * k, grn1, 1); Disc(bu, bv + 0.9 * k, 1.4 * k, c1, 1); } }
        }
        void Pattern()
        {
            double k = Max(0.8, s); for (int u = 0; u < W; u++) for (int v = 0; v < H; v++)
                {
                    double x = u + 0.5, y = v + 0.5; byte c = bg; int e = 0; double pc = x - (Floor(x / pw) + 0.5) * pw; switch (pic)
                    {
                        case 10: { double R = Max(9, 12 * k), step = R / 2; int row = (int)Floor(y / step) + 1; c = blu; for (int r = row; r >= row - 3; r--) { double cy = r * step - step, cx = (Round((x - (r & 1) * R) / (2 * R)) * 2 + (r & 1)) * R, q = Sqrt(Sq(x - cx) + Sq(y - cy)); if (q >= R || y < cy - 0.01) continue; double f = Frac(q / (R / 3)) * (R / 3); bool ln = q > R - 1.1 || q < R - 2 && f > R / 3 - 1.1; c = ln ? wh : q > R * 0.667 ? blu : q > R * 0.333 ? blu1 : blu2; e = ln ? 1 : 0; break; } break; }
                        case 11: { double L = Max(15, 19 * k), hh = L * 0.8660, fy = y / hh; int row = (int)Floor(fy); double best = 99; for (int j = 0; j <= 1; j++) for (int i = -1; i <= 1; i++) { double ox = (row + j & 1) * L / 2, vx = (Floor((x - ox) / L) + i + (j == 0 ? 0 : 0)) * L + ox, vy = (row + j) * hh, dx = x - vx, dy = y - vy, q = Sqrt(dx * dx + dy * dy); if (q > L * 1.02) continue; double t = Atan2(dy, dx) / (PI / 6), off = Abs(t - Round(t)) * PI / 6; int id = ((int)Round(t) % 2 + 2) % 2; if (id == 1 && q > L * 0.5774 + 0.4) continue; best = Min(best, Sin(off) * q); } double hl = Min(Frac(fy), 1 - Frac(fy)) * hh; best = Min(best, hl); c = best < 0.56 ? gold1 : bg; e = c == bg ? 0 : 1; break; }
                        case 12: { double R = Max(8, 10 * k); int ins = 0; double q1 = 99, q2 = 99; int i0 = (int)Floor(x / R), j0 = (int)Floor(y / R); for (int i = i0 - 1; i <= i0 + 2; i++) for (int j = j0 - 1; j <= j0 + 2; j++) if ((i + j & 1) == 0) { double q = Sqrt(Sq(x - i * R) + Sq(y - j * R)); if (q < R) ins++; q1 = Min(q1, Abs(q - R)); q2 = Min(q2, q); } c = q1 < 0.6 ? wh : q2 < 1.5 * k ? gold1 : ins > 1 ? bg1 : bg; e = c == wh || c == gold1 ? 1 : 0; break; }
                        case 13: { double R = Max(8, 9.6 * k), hx = R * Sqrt(3); double b1 = 99, bx = 0, by = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int row = (int)Floor(y / (R * 1.5)) + j; double cx = (Floor(x / hx) + i + ((row & 1) == 0 ? 0 : 0.5)) * hx + hx / 2, cy = row * R * 1.5 + R * 0.75, d = Sq(x - cx) + Sq(y - cy); if (d < b1) { b1 = d; bx = x - cx; by = y - cy; } } double h1 = Max(Abs(bx), Max(Abs(bx * 0.5 + by * 0.866), Abs(bx * 0.5 - by * 0.866))), ed = hx / 2 - h1, q = Sqrt(b1), an = Atan2(by, bx); c = ed < 0.62 ? gold1 : ed > 1.8 && ed < 3.0 ? gold : q < R * 0.42 * (0.72 + 0.28 * Cos(an * 6)) ? q < 1.2 ? gold1 : red1 : bg; e = c == bg ? 0 : 1; break; }
                        case 14: { double fx = Max(12, pw - 4), fy = fx * 1.5, cx = Abs(pc), row = Floor(y / fy), cy = (Frac(y / fy) - 0.5) * fy, sh = fx * 0.46; double q = Sqrt(cx * cx + cy * cy), an = Atan2(cy, cx), body = sh * (0.62 + 0.30 * Cos(an * 4) + 0.12 * Cos(an * 8)); c = q < body * 0.42 ? gold1 : q < body * 0.56 ? bg : q < body ? gold : Abs(cx - (fx * 0.5 - fx * 0.32 * Sq(Cos(cy / fy * PI)))) < 0.75 ? gold : Abs(cy) > fy * 0.40 && cx < fx * 0.16 * Sin((Abs(cy) - fy * 0.4) / (fy * 0.1) * PI / 2) ? gold1 : bg; e = c == bg ? 0 : 1; break; }
                        case 15: { double st = Max(5, 6 * k), q = Frac(x / st); c = q < 0.5 ? bg : g.C(0xb9cbb4); if (Abs(q - 0.5) < 0.55 / st || q < 0.55 / st) c = gold1; break; }
                        case 16: { double q = Abs(pc), cy = H * 0.66, d = Sqrt(pc * pc + Sq(y - cy)), an = Atan2(y - cy, pc); double pt = pw * 0.36 * (0.58 + 0.42 * Abs(Cos(an * 3 + PI / 2))); bool lead = false; if (d < pt) { c = d < pw * 0.07 ? gold1 : Frac(an / PI * 3) < 0.5 ? wh : pink; lead = Abs(d - pt) < 0.8 || Abs(Sin(an * 3)) * d < 0.9 && false; } else if (y < cy) { double sx = Abs(pc - 1.4 * k * Sin(y * 0.16 / k)), lf = pw * 0.30 * Sin(Clamp(y / (cy * 0.8), 0, 1) * PI); if (sx < 0.8) { c = grn2; } else if (Abs(q - lf) < 0.75) lead = true; else c = q < lf ? grn1 : (int)Floor(y / (9 * k)) % 2 == 0 ? bg : bg1; } else { double r = Frac(d / (8 * k)); c = (int)Floor(d / (8 * k)) % 2 == 0 ? blu1 : g.C(0xa9cbe0); if (r < 1.1 / (8 * k)) lead = true; } if (lead) { c = ink; e = 1; } break; }
                        case 17: { double f = Max(9, 9 * k), cx = (Frac(pc / f + 0.5) - 0.5) * f, cy = (Frac(y / f + 0.5) - 0.5) * f, s8 = Min(Max(Abs(cx), Abs(cy)), (Abs(cx) + Abs(cy)) / 1.4142); bool wd = Abs(s8 - f * 0.29) < 0.95 || s8 > f * 0.29 && (Abs(cx) < 0.6 || Abs(cy) < 0.6 || Abs(Abs(cx) - Abs(cy)) < 0.95) ; c = wd ? f0 : (byte)0; if (y < H * 0.2) { c = Abs(y - H * 0.2) < 1.4 || Abs(y - H * 0.04) < 1 ? f1 : f0; double dd = Min(Min(pw / 2.0 - Abs(pc) - 4, y - H * 0.06), H * 0.17 - y); if (dd > 0) c = dd < 1 ? f2 : f1; } break; }
                        default: { double low = H * 0.2, fx = (pw - 4.0) / Max(2, Round((pw - 4) / (6.4 * k))), fy = Max(6, 6.4 * k); c = y < low ? f1 : Abs(y - low) < 1.2 || Frac((pc + pw / 2.0 - 2) / fx) < 1.02 / fx || Frac((y - low) / fy) < 1.02 / fy ? f0 : bg; e = c == f0 ? 1 : 0; break; }
                    }
                    C[u, v] = c; E[u, v] = (sbyte)e;
                }
            if (pic == 15) for (int i = 0; i < N; i++) for (double y = 8 * k; y < H; y += 15 * k) { double u = (i + 0.5) * pw + ((int)(y / (15 * k)) % 2 == 0 ? -1 : 1) * pw * 0.17; foreach (double t in new[] { 20.0, 160, 250 }) Blade(u, y, 5.4 * k, t, 1.4 * k, 0, t > 200 ? grn : grn1, 1); Disc(u, y, 3.0 * k, pink, 1); Disc(u - 0.6 * k, y + 0.4 * k, 2.0 * k, red1, 1); Disc(u + 0.3 * k, y, 1.0 * k, red, 2); }
        }

        double Top(int i, double u)
        {
            double m = 0; int t = a["top"]; double q = (u + 0.5) / pw * 2 - 1; if (t == 1) m = pw * 0.30 * (Sqrt(Max(0, 1 - q * q * 0.96)) - 1); else if (t == 2) { double x = (i * pw + u + 0.5) / W * 2 - 1; m = -H * 0.22 * (1 - Cos(x * PI / 2)) ; } else if (t == 3) m = pw * 0.13 * (Cos(q * PI) + 0.35 * Cos(q * PI * 3) - 1.35); return H + m;
        }
        public GeneratedShape Build()
        {
            Paint(); bool rel = a.On("relief"), met = a.On("metal"); int fw = Max(1, (int)Round(1.6 * s)), leg = Max(1, (int)Round(2 * s)), T = Max(1, (int)Round(1.0 * s)), th = 2 * T; bool open = pic == 17; for (int i = 0; i < N; i++) for (int u = 0; u < pw; u++)
                {
                    int X = W / 2 - 1 - i * pw - u, z = (int)Floor((i % 2 == 0 ? u : pw - 1 - u) * slope), eu = Min(u, pw - 1 - u); double tp = Top(i, u); for (int v = 0; v < H; v++)
                    {
                        if (v + 0.5 > tp) break; double ed = Min(eu, Min(v - leg, tp - v - 0.5)), et = Min(eu, tp - v - 0.5); if (v < leg) { if (eu < fw + 1) g.Box(X, v, z, X + 1, v + 1, z + th + 1, f2); continue; } if (ed < fw) { byte c = f0; bool cor = met && Min(Abs(v - leg), tp - v) < 4 * s && eu < 4 * s; int o = 1; if (cor) c = gold; else if (ed >= fw - 1 && fw > 1) c = f1; g.Box(X, v, z - o, X + 1, v + 1, z + th + o, c); continue; } if (met && i > 0 && u == 0) { } byte k = C[i * pw + u, v]; if (k == 0) continue; int e = rel ? Min(2, (int)E[i * pw + u, v]) : 0; if (open) { g.Box(X, v, z, X + 1, v + 1, z + th, k); continue; } g.Box(X, v, z - e, X + 1, v + 1, z + T, k); byte back = (v / Max(2, (int)(3 * s)) + (i * pw + u) / Max(2, (int)(3 * s))) % 2 == 0 ? bg : bg1; g.Box(X, v, z + T, X + 1, v + 1, z + th, pic == 18 ? k : back);
                    }
                }
            if (met) for (int i = 1; i < N; i++) foreach (double v in new[] { 0.18, 0.5, 0.80 }) { int x = W / 2 - i * pw, z = i % 2 == 1 ? (int)Floor((pw - 1) * slope) : 0, y = (int)(v * H), h = Max(2, (int)(2.6 * s)); g.Box(x - 1, y, i % 2 == 1 ? z + th : z - 2, x + 1, y + h, i % 2 == 1 ? z + th + 2 : z, gold); }
            if (a.On("robe")) Robe(th); Crumbs(g.S, 4); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        void Robe(int th)
        {
            int i = N > 1 ? N - 2 : 0; double mid = pw * 0.5, half = Min(pw * 0.42, 11 * s), len = H * 0.56; byte c0 = g.C(pic == 14 ? 0x35558f : 0xa8343a), c1 = g.C(pic == 14 ? 0x4a6da8 : 0xc04a4c), c2 = g.C(0x2f2a3a); for (int u = 0; u < pw; u++) { double d = Abs(u + 0.5 - mid); if (d > half) continue; int X = W / 2 - 1 - i * pw - u, z = (int)Floor((i % 2 == 0 ? u : pw - 1 - u) * slope), tp = (int)Floor(Top(i, u) + 0.5); int fold = (int)Round(0.7 * Sin(u * 0.9 / s)); double low = tp - len * (1 - 0.06 * Sin(u * 0.5 / s)); for (int v = (int)low; v < tp + 1; v++) { byte c = v < low + 2.4 * s ? gold : d < 1.4 * s ? c2 : Sq(Frac(u / (7 * s)) - 0.5) + Sq(Frac(v / (7 * s) + (int)(u / (7 * s)) * 0.5) - 0.5) < 0.05 ? gold1 : fold > 0 ? c1 : c0; int f = v > tp - 3 ? 0 : Max(0, fold); g.Box(X, v, z - 3 - f, X + 1, v + 1, z - 1, c); if (v > tp - len * 0.42) g.Box(X, v, z + th + 1, X + 1, v + 1, z + th + 3, c); } g.Box(X, tp, z - 3, X + 1, tp + Max(1, (int)s), z + th + 3, d < 1.4 * s ? c2 : c0); }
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
}
