using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CarpetGenerator : IShapeGenerator
{
    public string Name => "Carpet";
    public string DisplayName => Lang.L("Carpets, rugs and skins", "Ковры, половики и шкуры");
    public string Description => Lang.L(
        "Persian, Turkmen and prayer rugs, kilims, Berber and modern carpets, village runners, round rugs and skins of animals. Lies on the floor, hangs on a wall or is half rolled up. Sizes in voxels, 16 per block.",
        "Персидские, туркменские и молитвенные ковры, килимы, берберские и современные, деревенские половики, круглые ковры и шкуры. Лежат на полу, висят на стене или наполовину скатаны. Размеры в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Medallion|Persian with a medallion|Персидский с медальоном", "Flowers|Persian, all in flowers|Персидский, весь в цветах", "Gul|Turkmen with octagons|Туркменский с гёлями", "Prayer|Prayer rug with an arch|Молитвенный с аркой", "Kilim|Kilim|Килим", "Berber|Berber, diamonds|Берберский с ромбами",
        "Runner|Plain with a Greek border|Гладкий с меандром", "Arcs|Modern, arcs|Современный, дуги", "Plaid|Tartan plaid|Шотландская клетка", "Patchwork|Patchwork|Лоскутный", "Rag|Village rag rug|Деревенский половик", "Mandala|Round, mandala|Круглый, мандала", "Braided|Oval, braided|Овальный плетёный",
        "Cow|Cow hide|Шкура коровы", "Tiger|Tiger skin|Шкура тигра", "Bear|Bear skin|Шкура медведя", "Sheep|Sheepskin|Овчина", "Zebra|Zebra skin|Шкура зебры" };
    static readonly string[] Schemes = { "Red|Red and navy|Красный с синим", "Blue|Blue and brick|Синий с кирпичным", "Black|Black, white and tan|Чёрный с белым и бежевым", "Green|Green and maroon|Зелёный с бордовым", "Sand|Sand and brown|Песочный с коричневым", "Purple|Purple and gold|Фиолетовый с золотом", "Teal|Teal and coral|Бирюзовый с коралловым", "Grey|Calm grey|Спокойный серый" };
    // field, border, dark, light, gold, accent, second accent
    static readonly int[][] Sets = {
        new[] { 0x8e2a2b, 0x25375f, 0x1b2038, 0xe9dcbc, 0xc99a49, 0x4f8093, 0xb9583c }, new[] { 0x2b4a80, 0x8c3230, 0x1a2342, 0xe9e1ca, 0xcaa254, 0x7ca5c4, 0xb8694a }, new[] { 0x2a2a2e, 0xc6a272, 0x17171a, 0xefeadd, 0xb98d55, 0x8d8a85, 0x6f543a }, new[] { 0x3b5f45, 0x6f2b2c, 0x1f2f25, 0xe8dfc3, 0xc69c4c, 0x86a77c, 0xa94f3b },
        new[] { 0xd6bf94, 0x87573a, 0x47332a, 0xf2e7cd, 0xb88843, 0x76908a, 0xa54d39 }, new[] { 0x5a2f68, 0x2c2449, 0x1d1730, 0xeadfe8, 0xd2a64c, 0x9d7cbb, 0xb14d6c }, new[] { 0x2f8385, 0x1f4a56, 0x15323b, 0xf0e7d2, 0xd8a850, 0x8cc3b8, 0xd96e58 }, new[] { 0x9b9a97, 0x55585d, 0x34363a, 0xe6e3dc, 0xb7a98c, 0x7a8790, 0x77706a } };
    static readonly string[] Places = { "Floor|On the floor|На полу", "Wall|Hangs on a wall|Висит на стене", "Rolled|Half rolled up|Наполовину скатан" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("width", "Width, voxels", "Ширина, вокс.", 32, 8, 256), Slider("length", "Length, voxels", "Длина, вокс.", 48, 8, 400), Menu("colours", "Colours", "Цвета", Schemes), Slider("scale", "Size of the pattern, %", "Крупность узора, %", 100, 60, 300),
        Slider("borders", "Width of the border, %", "Ширина каймы, %", 100, 0, 200), Slider("thick", "Thickness, voxels", "Толщина, вокс.", 1, 1, 6), Slider("fringe", "Fringe, voxels", "Бахрома, вокс.", 2, 0, 12), Menu("place", "Where", "Где", Places), Check("head", "Head on a skin", "Голова у шкуры", true) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Weaver(new Args(p, Parameters)).Build();

    sealed class Weaver
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int W, L, kind; readonly double k; readonly byte[,] c; readonly byte field, border, dark, light, gold, acc, acc2; readonly int[] rgb; readonly double mx, mz;
        public Weaver(Args a)
        {
            this.a = a; kind = a["kind"]; W = a["width"]; L = a["length"]; if (kind < 11) L = Max(12, L - 2 * a["fringe"]); if (kind == 11) W = L = Min(W, L); k = a["scale"] / 100.0; c = new byte[W, L]; rgb = Sets[a["colours"]]; field = g.C(rgb[0]); border = g.C(rgb[1]); dark = g.C(rgb[2]); light = g.C(rgb[3]); gold = g.C(rgb[4]); acc = g.C(rgb[5]); acc2 = g.C(rgb[6]); mx = (W - 1) / 2.0; mz = (L - 1) / 2.0;
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * k));

        // ---- threads ----
        void Dot(int x, int z, byte v) { if (x >= 0 && z >= 0 && x < W && z < L) c[x, z] = v; }
        void Rect(int x0, int z0, int x1, int z1, byte v) { for (int x = Max(0, x0); x < Min(W, x1); x++) for (int z = Max(0, z0); z < Min(L, z1); z++) c[x, z] = v; }
        void Each(Func<double, double, int> f) { for (int x = 0; x < W; x++) for (int z = 0; z < L; z++) { int v = f(x - mx, z - mz); if (v > 0) c[x, z] = (byte)v; } }
        // sprite, middle at x z; turned by quarter turns
        void Sprite(int cx, int cz, string[] rows, Func<char, byte> f, int turn = 0)
        {
            int h = rows.Length, w = rows[0].Length, s = Max(1, (int)Round(k)); for (int j = 0; j < h * s; j++) for (int i = 0; i < w * s; i++) { char ch = rows[j / s][i / s]; if (ch == '.') continue; byte v = f(ch); if (v == 0) continue; int dx = i - w * s / 2, dz = j - h * s / 2; int x = turn == 0 ? dx : turn == 1 ? -dz : turn == 2 ? -dx : dz, z = turn == 0 ? dz : turn == 1 ? dx : turn == 2 ? -dz : -dx; Dot(cx + x, cz + z, v); }
        }
        // rosette: petals round a heart; r in voxels
        void Rosette(double cx, double cz, double r, byte petal, byte inner, byte heart, byte rim = 0)
        {
            if (r < 1.2) { Dot(I(cx), I(cz), petal); return; } int R = (int)Ceiling(r + 1.5); double ox = cx - I(cx), oz = cz - I(cz); int n = r < 3.4 ? 4 : r < 7 ? 8 : 12;
            for (int x = -R; x <= R; x++) for (int z = -R; z <= R; z++) { double dx = x - ox, dz = z - oz, q = Sqrt(dx * dx + dz * dz), t = Atan2(dz, dx), e = r * (n == 4 ? 0.82 + 0.18 * Abs(Cos(2 * t)) : 0.84 + 0.16 * Cos(n * t)); if (q > e + (rim != 0 ? 1.1 : 0)) continue; Dot(I(cx) + x, I(cz) + z, q > e ? rim : q > r * 0.56 ? n > 4 && r > 5 && Cos(n * t) < -0.55 ? inner : petal : q > r * 0.30 ? inner : heart); }
        }

        // ---- borders ----
        // ring at distance off from the edge, w wide; style: 0 plain, 1 beads, 2 teeth, 3 flowers on a scroll, 4 Greek key, 5 slanting stripes, 6 diamonds
        void Band(int off, int w, int style, byte ground, byte c1, byte c2, byte c3)
        {
            if (w <= 0) return; for (int x = off; x < W - off; x++) for (int z = off; z < L - off; z++) if (x < off + w || z < off + w || x >= W - off - w || z >= L - off - w) c[x, z] = ground; if (style == 0) return;
            for (int side = 0; side < 4; side++)
            {
                bool along = side < 2; int S = (along ? W : L) - 2 * off - 2 * w; if (S < w) continue; Action<double, int, byte> P = (s, d, v) => { int q = I(s + (along ? mx : mz)); if (side == 0) Dot(q, off + d, v); else if (side == 1) Dot(q, L - 1 - off - d, v); else if (side == 2) Dot(off + d, q, v); else Dot(W - 1 - off - d, q, v); };
                double m = along ? mx : mz; int from = off + w, to = (along ? W : L) - off - w;
                if (style == 3 || style == 6)
                {
                    double p0 = w * (style == 3 ? 1.55 : 1.25); int n = Max(1, I(S / p0)); if (style == 3 && n % 2 == 0) n = Max(1, n - 1); double p = S / (double)n;
                    if (style == 3) for (int q = from; q < to; q++) { double s = q - m, t = (s + S / 2.0) / p, wave = 0.5 + 0.34 * Cos(2 * PI * t), y = wave * (w - 1); int y0 = I(y), y1 = I((0.5 + 0.34 * Cos(2 * PI * (t + 1 / p))) * (w - 1)); for (int y2 = Min(y0, y1); y2 <= Max(y0, y1); y2++) P(s, y2, c3); double f = t - Floor(t); if (Abs(f - 0.0) < 0.6 / p || Abs(f - 1) < 0.6 / p) { P(s, Max(0, y0 - U(2)), c2); } }
                    for (int i = 0; i < n; i++) { double s = -S / 2.0 + (i + 0.5) * p; double px = I(s + m), d = off + (w - 1) / 2.0; double x = along ? px : side == 2 ? d : W - 1 - d, z = !along ? px : side == 0 ? d : L - 1 - d; if (style == 3) Rosette(x, z, (w - 1) / 2.0 * 0.86, i % 2 == 0 ? c1 : c2, i % 2 == 0 ? c2 : c1, c3, ground); else { double r = (w - 1) / 2.0; for (int dx = -w; dx <= w; dx++) for (int dz = -w; dz <= w; dz++) { double q = Abs(I(x) + dx - x) + Abs(I(z) + dz - z); if (q <= r + 0.01) Dot(I(x) + dx, I(z) + dz, q > r - 1 ? c1 : q > r - 2.2 ? c2 : c3); } } }
                }
                else for (int q = from; q < to; q++)
                    {
                        double s = q - m; int e = (int)Abs(s + (s < 0 ? -0.01 : 0.01)); for (int d = 0; d < w; d++)
                        {
                            byte v = 0; int b = Max(1, w / 3); if (style == 1) { int per = 2 * Max(1, w); if (w <= 2 ? e % 2 == 0 && d == 0 : e % per < w && Abs(d - (w - 1) / 2.0) + Abs(e % per - (w - 1) / 2.0) <= w / 2.0) v = c1; }
                            if (style == 2) { int per = 2 * w; int h = Abs(e % per - w); if (h > d) v = c1; } if (style == 5) v = (e + d) / Max(1, w - 1) % 3 == 0 ? c1 : (e + d) / Max(1, w - 1) % 3 == 1 ? c2 : ground;
                            if (style == 4) { int cell = Max(1, w / 5); string[] key = { "#.####", "#.#...", "#.###.", "#...#.", "#####." }; int row = d / cell; if (row < 5 && key[row][e / cell % 6] == '#') v = c1; }
                            if (v != 0) P(s, d, v);
                        }
                    }
            }
            // corners
            double cc = off + (w - 1) / 2.0; foreach (var (x, z) in new[] { (cc, cc), (W - 1 - cc, cc), (cc, L - 1 - cc), (W - 1 - cc, L - 1 - cc) }) { if (style == 3) Rosette(x, z, (w - 1) / 2.0 * 0.9, c1, c2, c3); else if (w >= 3 && style != 5) { double r = (w - 1) / 2.0; for (int dx = -w; dx <= w; dx++) for (int dz = -w; dz <= w; dz++) { double q = Max(Abs(I(x) + dx - x), Abs(I(z) + dz - z)); if (q <= r + 0.01) Dot(I(x) + dx, I(z) + dz, q > r - 1 && w > 3 ? c1 : q < 1 ? c1 : ground); } } }
        }
        // the usual set of strips; answers where the field begins
        int Borders()
        {
            double b = Min(W, L) / 48.0 * a["borders"] / 100.0 * Min(1.6, Max(0.75, k)); if (b < 0.12) return 0; int o = 0, e = Max(1, I(b)); Band(0, e, 0, dark, 0, 0, 0); o += e; int g1 = Max(1, I(1.3 * b)); Band(o, g1, g1 > 1 ? 1 : 0, gold, dark, 0, 0); o += g1;
            int main = Max(3, I(5 * b)) | 1; Band(o, main, 3, border, light, acc2, gold); o += main; e = Max(1, I(0.8 * b)); Band(o, e, 0, light, 0, 0, 0); o += e; if (b >= 1.4) { int g2 = I(1.8 * b); Band(o, g2, 2, acc2, dark, 0, 0); o += g2; Band(o, 1, 0, dark, 0, 0, 0); o++; } return o;
        }

        // ---- fields ----
        // point in one quarter shown in all four
        void Four(double x, double z, byte v) { foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) { int px = sx > 0 ? (int)Ceiling(mx + x - 0.01) : (int)Floor(mx - x + 0.01), pz = sz > 0 ? (int)Ceiling(mz + z - 0.01) : (int)Floor(mz - z + 0.01); Dot(px, pz, v); } }
        void FourRose(double x, double z, double r, byte p, byte i, byte h, byte rim = 0) { foreach (int sx in x < 0.6 ? new[] { 1 } : new[] { -1, 1 }) foreach (int sz in z < 0.6 ? new[] { 1 } : new[] { -1, 1 }) Rosette(sx > 0 ? Ceiling(mx + x) : Floor(mx - x), sz > 0 ? Ceiling(mz + z) : Floor(mz - z), r, p, i, h, rim); }
        int s1 => Max(1, (int)Round(k * Max(1, Min(W, L) / 72.0)));
        // vines that wave from end to end, a flower on every bend
        void Vines(int o, byte line, byte f1, byte f2, byte leaf)
        {
            double fw = mx - o + 0.5, fl = mz - o + 0.5; int s = s1; double step = fw / Max(1, I(fw / (7.5 * s))), per = 2 * fl / Max(2, 2 * I(fl / (8.0 * s))); for (double x0 = step * 0.5; x0 < fw; x0 += step)
            {
                double px = -9; for (double z = 0; z < fl; z += 0.5) { double x = x0 + 1.7 * s * Sin(z / per * 2 * PI + (int)(x0 / step) * PI); if (px > -9 && Abs(x - px) > 1) x = px + Sign(x - px); for (int i = 0; i < s; i++) Four(x + i, z, line); px = x; }
                for (int i = 0; ; i++) { double z = (i + 0.25) * per / 2 * 1.0 + 0; if (z > fl - 1.5 * s) break; int way = (i + (int)(x0 / step)) % 2 == 0 ? 1 : -1; double x = x0 + way * 1.7 * s; FourRose(x, z, 1.5 * s, i % 2 == 0 ? f1 : f2, i % 2 == 0 ? f2 : f1, i % 2 == 0 ? f2 : f1); double lz = z + per / 4 * 1.0; if (s > 1 && lz < fl - s) for (int w = 1; w <= 2 * s; w++) for (int j = 0; j < s; j++) { Four(x0 + w, lz - w * 0.6 + j, leaf); Four(x0 - w, lz + w * 0.6 + j, leaf); } }
            }
        }
        void Medallion(int o)
        {
            double fw = mx - o + 0.5, fl = mz - o + 0.5; Rect(o, o, W - o, L - o, field); double ra = fw * 0.78, rb = Min(fl * 0.52, ra * 1.45), lob = ra > 17 ? 0.05 : 0; double Lens(double x, double z, double p, double q) { x = Abs(x) / p; z = Abs(z) / q; double d = Max(Max(x, z) * 0.98, (x + z) * 0.76), t = Atan2(z, x); return d * (1 + lob * Cos(t * 8)); } Vines(o, gold, light, acc2, acc);
            double ca = fw * 0.62, cb = Min(fl * 0.40, ca * 1.3), e1 = 1.0 / Min(ra, rb), e2 = 1.0 / Min(ca, cb); Each((x, z) => { if (Abs(x) > fw || Abs(z) > fl) return 0; double d = Lens(fw - Abs(x), fl - Abs(z), ca, cb); return d < 0.30 ? acc2 : d < 0.30 + 1.1 * e2 ? light : d < 1 - 2.2 * e2 ? border : d < 1 - 1.1 * e2 ? gold : d < 1 ? light : d < 1 + 1.1 * e2 ? dark : 0; });
            if (ca > 9) FourRose(fw - ca * 0.42, fl - cb * 0.42, Max(1.5, ca * 0.10), light, gold, acc2);
            for (int i = 0; i < 2; i++) { double r = (i == 0 ? 0.20 : 0.11) * ra, pz = rb + (i == 0 ? r * 1.15 : 0.20 * ra * 2.4 + r * 1.1); if (r < 1.4 || pz + r * 1.2 > fl) continue; Each((x, z) => { double d = Abs(x) / r + Abs(Abs(z) - pz) / (r * 1.3); return d < 0.45 ? acc2 : d < 1 ? light : d < 1 + 1.3 / r ? dark : 0; }); }
            Each((x, z) => { double d = Lens(x, z, ra, rb); return d > 1 + 1.1 * e1 ? 0 : d > 1 ? dark : d > 1 - 1.1 * e1 ? light : d > 0.80 ? acc2 : d > 0.80 - 1.1 * e1 ? gold : d > 0.44 ? border : d > 0.44 - 1.1 * e1 ? light : field; });
            for (int i = 0; i < 8; i++) { double t = i * PI / 4, q = 0.62 / (Max(Max(Abs(Cos(t)), Abs(Sin(t))) * 0.98, (Abs(Cos(t)) + Abs(Sin(t))) * 0.76)); double x = Cos(t) * q * ra, z = Sin(t) * q * rb; if (ra > 9) Rosette(mx + x, mz + z, Max(1.2, ra * 0.075), i % 2 == 0 ? light : gold, acc2, i % 2 == 0 ? gold : light); } Rosette(mx, mz, Max(1.6, ra * 0.27), light, acc2, gold);
        }
        void Flowers(int o)
        {
            Rect(o, o, W - o, L - o, field); double fw = mx - o + 0.5, fl = mz - o + 0.5; double px = 2 * fw / Max(1, I(2 * fw / (15 * k))), pz = 2 * fl / Max(1, I(2 * fl / (17 * k)));
            for (int pass = 0; pass < 3; pass++) for (double z = -fl; z <= fl + 0.1; z += pz / 2) for (double x = -fw; x <= fw + 0.1; x += px / 2)
                    {
                        int i = I((x + fw) / (px / 2)), j = I((z + fl) / (pz / 2)); if ((i + j) % 2 != 0) continue; bool big = i % 2 == 1; double cx = mx + x, cz = mz + z;
                        if (pass == 0) foreach (var (dx, dz) in new[] { (1, 1), (1, -1) }) { int n = I(Max(px, pz) * 2); for (int s = 0; s <= n; s++) { double t = s / (double)n, bend = Sin(t * PI * 2) * 1.2 * k; Put(cx + dx * t * px / 2 + bend, cz + dz * t * pz / 2 + bend * 0.5, o, gold); } }
                        if (pass == 1 && big) foreach (var (dx, dz) in new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) }) for (int s = 0; s < 5 * k; s++) for (int w = 0; w < Max(1, (1 - Abs(s / (5 * k) - 0.45) * 1.7) * 2 * k); w++) Put(cx + dx * (2.6 * k + s * 0.72 - w * 0.8), cz + dz * (1.4 * k + s * 0.95 + w * 0.6), o, acc);
                        if (pass == 2) { int inx = I(cx), inz = I(cz); if (inx < o - 1 || inz < o - 1 || inx > W - o || inz > L - o) continue; RoseIn(cx, cz, (big ? 3.4 : 2.4) * k, big ? light : acc2, big ? acc2 : light, gold, o); }
                    }
        }
        void Put(double x, double z, int o, byte v) { int px = I(x), pz = I(z); if (px >= o && pz >= o && px < W - o && pz < L - o) c[px, pz] = v; }
        void RoseIn(double cx, double cz, double r, byte p, byte i, byte h, int o) { var keep = new List<(int, int, byte)>(); int R = I(r + 2); for (int x = I(cx) - R; x <= I(cx) + R; x++) for (int z = I(cz) - R; z <= I(cz) + R; z++) if (x >= 0 && z >= 0 && x < W && z < L && (x < o || z < o || x >= W - o || z >= L - o)) keep.Add((x, z, c[x, z])); Rosette(cx, cz, r, p, i, h); foreach (var (x, z, v) in keep) c[x, z] = v; }
        void Gul(int o)
        {
            Rect(o, o, W - o, L - o, field); int s = s1; double fw = W - 2 * o, fl = L - 2 * o; int nx = Max(1, (int)(fw / (15.0 * s))), nz = Max(1, (int)(fl / (13.0 * s))); double px = fw / nx, pz = fl / nz; int hx = Max(3, Min(8, (int)((px / s - 3) / 2))), hz = Max(3, Min(7, (int)((pz / s - 3) / 2))), cut = hx + hz - Max(2, Min(hx, hz) / 2 + 1);
            for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++)
                {
                    int cx = I(o + (i + 0.5) * px - 0.5), cz = I(o + (j + 0.5) * pz - 0.5); for (int x = -hx; x <= hx; x++) for (int z = -hz; z <= hz; z++) { int ax = Abs(x), az = Abs(z); if (ax + az > cut) continue; bool q = x < 0 == z < 0, rim = ax == hx || az == hz || ax + az == cut, inner = ax <= hx / 2 && az <= hz / 2 && ax + az <= cut / 2, ring = inner && (ax == hx / 2 || az == hz / 2 || ax + az == cut / 2); byte v = rim ? dark : ring ? gold : x == 0 && z == 0 ? gold : inner ? q ? acc2 : light : x == 0 || z == 0 ? dark : q ? light : acc2; if (!rim && !inner && ax == hx - 2 && az == 1) v = q ? acc2 : light; Rect(cx + x * s, cz + z * s, cx + x * s + s, cz + z * s + s, v); }
                    for (int d = 0; d < 2; d++) for (int e = 0; e < 2; e++) { double gx = o + (i + d) * px - 0.5, gz = o + (j + e) * pz - 0.5; for (int x = -3; x <= 3; x++) for (int z = -3; z <= 3; z++) { int q = Abs(x) + Abs(z); if (q > 3 || q == 2) continue; int X = I(gx) + x * s, Z = I(gz) + z * s; for (int m = 0; m < s * s; m++) Put(X + m % s, Z + m / s, o, q == 0 ? light : q == 1 ? gold : (x == 0 || z == 0) ? acc : field); } }
                }
        }
        void Prayer(int o)
        {
            int s = s1; double fw = mx - o + 0.5, fl = mz - o + 0.5, low = -fl, w = fw * 0.80, spring = fl * 0.30, top = fl * 0.90; Rect(o, o, W - o, L - o, border); double Arch(double z) => z < spring ? w : w * (z < spring + (top - spring) * 0.5 ? 1 - Sq((z - spring) / (top - spring)) * 1.6 : 0.6 * (top - z) / (top - spring) * 2);
            for (double z = fl - 3 * s; z > spring + 3 * s; z -= 6 * s) for (double x = fw - 3 * s; x > 0; x -= 6 * s) if (x > Arch(z - 2 * s) + 2.6 * s) FourTop(x, z, 1.5 * s, light, acc2, gold);
            double Row(double z, double x) { double best = Arch(z) - x; for (int i = 1; i <= 3 * s; i++) best = Min(best, Max(Arch(z + i) - x, -99) + i * 0.5); return best; }
            Each((x, z) => { double ax = Abs(x); if (z > fl || z < low || ax > fw) return 0; double d = z > top + 1 ? -9 : Row(z, ax); return d > 2.2 * s ? field : d > 1.1 * s ? gold : d > 0 ? light : d > -1.1 ? dark : 0; });
            // columns, lamp and a vase with flowers
            Each((x, z) => { double ax = Abs(x), d = Abs(ax - w + 5 * s); if (z > spring - s || z < low + s) return 0; if (z > spring - 4 * s || z < low + 4 * s) return d < 2.1 * s ? gold : 0; return d < 1.1 * s ? ((int)Floor((z + 500) / (2 * s)) & 1) == 0 ? light : acc : 0; });
            double ly = spring + (top - spring) * 0.06, m0 = W % 2 == 0 ? 1.0 : 0.6; Each((x, z) => { double ax = Abs(x), y = (z - ly) / s; if (ax < m0 && y > 2 && z < top - 3 * s) return light; double e = y > 2.5 ? 0 : y > 1.5 ? 2.6 : y > 0.5 ? 1.4 : y > -3.5 ? 3.4 - Sq((y + 1.5) / 2.2) : y > -4.5 ? 1.2 : 0; return ax < e * s && y < 2.5 && y > -4.5 ? Abs(y + 1.5) < 0.6 ? acc2 : gold : 0; });
            double by = low + 1; Each((x, z) => { double ax = Abs(x), y = (z - by) / s; if (y < 0 || y > 7) return 0; double e = y < 1 ? 2.4 : y < 2 ? 1.4 : y < 5 ? 3.6 - Abs(y - 3.5) * 0.7 : y < 6 ? 1.6 : 2.6; return ax < e * s ? Abs(y - 3.5) < 0.6 ? acc2 : light : 0; });
            double vt = by + 7 * s, vh = Max(4 * s, (ly - 6 * s - vt)); foreach (var (dx, h) in new[] { (0.0, 0.92), (0.40, 0.66), (0.62, 0.30) }) { for (double q = 0; q <= 1; q += 0.5 / vh) { double x = dx * (w - 8 * s) * Sin(q * PI / 2), z = vt + h * vh * (dx == 0 ? q : Pow(q, 0.8)); FourTopDot(x, z, acc, s); } if (dx == 0) { Rosette(mx, mz + vt + h * vh, 2.6 * s, light, acc2, gold); for (int i = 1; i < 4; i++) FourTop(1.6 * s, vt + vh * h * i / 4.4, 0.9 * s, acc, acc, acc); } else FourTop(dx * (w - 8 * s), vt + h * vh, (dx < 0.5 ? 2.0 : 1.5) * s, dx < 0.5 ? gold : light, acc2, light); }
        }
        void FourTopDot(double x, double z, byte v, int s) { for (int i = 0; i < s; i++) for (int j = 0; j < s; j++) { Dot((int)Ceiling(mx + x - 0.01) + i, I(mz + z) + j, v); Dot((int)Floor(mx - x + 0.01) - i, I(mz + z) + j, v); } }
        void FourTop(double x, double z, double r, byte p, byte i, byte h) { Rosette(Ceiling(mx + x), I(mz + z), r, p, i, h); Rosette(Floor(mx - x), I(mz + z), r, p, i, h); }

        void Kilim()
        {
            byte[] set = { field, light, border, gold, acc, acc2, dark }; int z = 0, i = 0, half = (L + 1) / 2; int[] kinds = { 3, 0, 1, 0, 2, 0, 4, 0, 3, 0, 2, 0, 1, 0, 4, 0 }; int bi = 0; while (z < half)
            {
                int type = kinds[bi % kinds.Length], h = type == 0 ? U(2) : type == 1 ? U(7) : type == 2 ? U(13) | 1 : type == 3 ? U(4) : U(7) | 1; byte c0 = set[(i * 2 + 0) % 6], c1 = set[(i * 2 + 1) % 6], c2 = set[(i * 2 + 3) % 6]; if (type == 0) { c0 = bi % 4 == 1 ? dark : light; }
                for (int d = 0; d < h && z + d < half; d++) for (int x = 0; x < W; x++)
                    {
                        int s = (int)Abs(x - mx + (x < mx ? -0.01 : 0.01)); byte v = c0; double q = d + 0.5;
                        if (type == 1) { int per = 2 * h; double zig = Abs((s + h / 2) % per - h) * 1.0 + d; int n = (int)(zig / Max(1, h / 3.0)); v = n % 3 == 0 ? c0 : n % 3 == 1 ? c1 : dark; }
                        if (type == 2) { int per = h + U(4); double dx = Abs((s + per / 2) % per - per / 2), dz = Abs(d - (h - 1) / 2.0); double r = Floor(dx / Max(1, U(1.4))) * Max(1, U(1.4)) + dz; double e = h / 2.0; v = r < e * 0.24 ? c1 : r < e * 0.5 ? c2 : r < e * 0.74 ? light : r < e ? dark : c0; }
                        if (type == 3) { int per = 2 * h; v = Abs(s % per - h) > d ? c0 : c1; }
if (type == 4) { int w = Max(1, U(2)), n = (int)((s + Abs(d - h / 2)) / (double)w) % 5; v = n == 0 ? dark : n == 1 ? c1 : n == 2 ? light : n == 3 ? c2 : c0; }
                        c[x, z + d] = v; c[x, L - 1 - z - d] = v;
                    }
                z += h; bi++; if (type != 0) i++;
            }
            int e0 = Max(1, U(1)); Rect(0, 0, e0, L, dark); Rect(W - e0, 0, W, L, dark);
        }
        void Berber()
        {
            Rect(0, 0, W, L, light); int e = U(6); double px = W / (double)Max(1, I(W / (16 * k))), pz = (L - 2 * e) / (double)Max(1, I((L - 2 * e) / (22 * k))), n0 = Sqrt(1 / px / px + 1 / pz / pz), th = Max(0.8, 1.0 * k);
            Each((x, z) => { double p = x / px + z / pz, q = x / px - z / pz, a1 = p - Floor(p), a2 = q - Floor(q), d = Min(Min(a1, 1 - a1), Min(a2, 1 - a2)) / n0; if (d < th) return dark; double c0 = Max(Abs(a1 - 0.5), Abs(a2 - 0.5)); return c0 < 0.10 ? acc2 : Abs(c0 - 0.24) < 0.55 * Max(1, k) * n0 ? dark : 0; });
            for (int x = 0; x < W; x++) for (int q = 0; q < e; q++) { int s = (int)Abs(x - mx + (x < mx ? -0.01 : 0.01)); byte v = q >= e - U(1) || q < U(1) ? dark : Abs(s % (2 * (e - 2 * U(1))) - (e - 2 * U(1))) > q - U(1) ? light : acc2; c[x, q] = v; c[x, L - 1 - q] = v; }
        }
        void Arcs()
        {
            int s = Max(5, U(12)); int nx = Max(1, I(W / (double)s)), nz = Max(1, I(L / (double)s)); byte[] set = { light, field, border, gold, acc, acc2 }; for (int x = 0; x < W; x++) for (int z = 0; z < L; z++) { int i = x * nx / W, j = z * nz / L; double fx = (x + 0.5) * nx / W - i, fz = (z + 0.5) * nz / L - j; double h = Hash(i, j, 5); int turn = (int)(h * 3.99); double cx = turn == 0 || turn == 3 ? 0 : 1, cz = turn < 2 ? 0 : 1, q = Sqrt(Sq(fx - cx) + Sq(fz - cz)); byte c0 = set[(i + j) % 2 == 0 ? 0 : 3], c1 = set[1 + (int)(Hash(i, j, 8) * 4.99)], c2 = set[1 + (int)(Hash(i, j, 11) * 4.99)]; if (c1 == c0) c1 = field; if (c2 == c1 || c2 == c0) c2 = c1 == border ? acc2 : border; int type = (int)(Hash(i, j, 15) * 3.99); c[x, z] = type == 0 ? (q < 0.98 ? c1 : c0) : type == 1 ? (q < 0.36 ? c2 : q < 0.68 ? c0 : q < 1 ? c1 : c0) : type == 2 ? (Sqrt(Sq(fx - 0.5) + Sq(fz - 0.5)) < 0.42 ? c1 : c0) : (q < 0.98 ? c1 : c2); }
        }
        void Plaid()
        {
            int per = Max(12, U(24)); per = Max(8, W / Max(1, I(W / (double)per))); int[] set = { rgb[0], rgb[1], rgb[3], rgb[4] }; int T(int s) { s = ((s % per) + per) % per; double q = s / (double)per; return q < 0.36 ? 0 : q < 0.42 ? 3 : q < 0.76 ? 1 : q < 0.82 ? 2 : q < 0.88 ? 1 : q < 0.94 ? 2 : 1; } for (int x = 0; x < W; x++) for (int z = 0; z < L; z++) { int p = T(x + (int)(per * 0.82) - W / 2 + 40 * per), q = T(z + (int)(per * 0.82) - L / 2 + 40 * per); c[x, z] = g.C(p == q ? set[p] : p < q ? Blend(set[p], set[q], 0.5) : Blend(set[q], set[p], 0.5)); }
        }
        void Patchwork()
        {
            int s = Max(6, U(12)); int nx = Max(1, I(W / (double)s)), nz = Max(1, I(L / (double)s)); byte[] set = { light, field, border, gold, acc, acc2 }; for (int x = 0; x < W; x++) for (int z = 0; z < L; z++) { int i = x * nx / W, j = z * nz / L; double fx = (x + 0.5) * nx / W - i, fz = (z + 0.5) * nz / L - j; int k1 = (int)(Hash(i, j, 21) * 5.99), k2 = (k1 + 1 + (int)(Hash(i, j, 22) * 4.5)) % 6; if ((i + j) % 2 == 0) k1 = 0; if (k2 == k1) k2 = (k1 + 2) % 6; byte a0 = set[k1], b0 = set[k2]; int type = (int)(Hash(i, j, 23) * 6.99); double ax = Abs(fx - 0.5), az = Abs(fz - 0.5); int cx = (int)(fx * s), cz = (int)(fz * s); bool on = type == 0 ? cx % 4 < 2 : type == 1 ? (cx / 3 + cz / 3) % 2 == 0 : type == 2 ? cx % 4 == 1 && cz % 4 == 1 : type == 3 ? ax + az < 0.40 : type == 4 ? (int)(Max(ax, az) * 8) % 2 == 0 : type == 5 ? (cx + cz) % 6 < 3 : ax < 0.12 && az < 0.38 || az < 0.12 && ax < 0.38; c[x, z] = on ? b0 : a0; }
            int e = Max(1, U(1.4)); Band(0, e, 0, dark, 0, 0, 0);
        }
        void Rag()
        {
            int[] many = { rgb[0], rgb[3], rgb[1], rgb[4], rgb[5], rgb[6], Tint(rgb[3], 0.86), Tint(rgb[0], 1.25) }; int z = 0, i = 0; while (z < L) { int h = Max(1, I((1 + Hash(i, 3, 1) * 4) * k)); byte v = g.C(many[(int)(Hash(i, 5, 2) * 7.99)]); if (i % 3 == 1) { v = light; h = Max(1, I(k)); } for (int d = 0; d < h && z + d < L; d++) for (int x = 0; x < W; x++) c[x, z + d] = v; z += h; i++; } int e = Max(1, U(1)); Rect(0, 0, e, L, dark); Rect(W - e, 0, W, L, dark);
        }
        void Mandala()
        {
            double R = W / 2.0; Each((x, z) =>
            {
                double q = Sqrt(x * x + z * z) / R, t = Atan2(z, x); if (q > 1) return 0; double Pet(int n, double shift = 0) => Abs(Cos((t + shift) * n / 2)); double px = 1 / R;
                if (q > 1 - 1.4 * px) return dark; if (q > 0.90) return Pet(32) > 0.70 ? gold : border; if (q > 0.90 - 1.4 * px) return light; if (q > 0.62) { double e = 0.62 + 0.25 * Pow(Pet(16), 0.55), e2 = 0.62 + 0.16 * Pow(Pet(16), 0.8); return q < e2 ? acc2 : q < e ? light : q < e + 1.3 * px ? dark : border; }
                if (q > 0.62 - 1.4 * px) return gold; if (q > 0.36) { double e = 0.36 + 0.21 * Pow(Pet(8), 0.7), e2 = 0.36 + 0.12 * Pow(Pet(8), 1); double o = 0.36 + 0.19 * Pow(Pet(8, PI / 8), 0.7); return q < e2 ? gold : q < e ? acc : q < e + 1.3 * px ? dark : q < o ? light : field; }
                if (q > 0.36 - 1.4 * px) return dark; if (q > 0.12) { double e = 0.12 + 0.20 * Pow(Pet(8, PI / 8), 0.8); return q < e - 0.08 ? acc2 : q < e ? light : field; } return q > 0.12 - 1.3 * px ? dark : gold;
            });
        }
        void Braided()
        {
            double b = 2 * Max(1, 1.2 * k); int[] seq = { rgb[0], rgb[3], rgb[0], rgb[4], rgb[1], rgb[5], rgb[1], rgb[3], rgb[6] }; double flat = Max(0, Max(mx, mz) - Min(mx, mz)); Each((x, z) => { double ax = x, az = z; if (L > W) az = Max(0, Abs(z) - flat); else ax = Max(0, Abs(x) - flat); double q = Min(mx, mz) + 0.5 - Sqrt(ax * ax + az * az); if (q < 0) return 0; int ring = (int)(q / b); double along = L > W ? (Abs(z) < flat ? z : Sign(z) * (flat + Atan2(az, Abs(ax)) * (Min(mx, mz) - q))) : (Abs(x) < flat ? x : Sign(x) * (flat + Atan2(Abs(ax), Abs(az)) * (Min(mx, mz) - q))); int r = seq[ring % seq.Length]; return g.C(((int)Floor((along + (q - ring * b) * 1.0 + 4000) / Max(2, 2.4 * k)) & 1) == 0 ? r : Tint(r, 0.86)); });
        }

        // ---- skins ----
        void Skin()
        {
            int id = kind - 13; double w = W / 2.0, l = L / 2.0; int[] basic = { 0xece6da, 0xd9822f, 0x5f4331, 0xeae2cf, 0xf0ede4 }; int[] mark = { 0x6d4630, 0x262325, 0x4a3326, 0xd9cfb8, 0x2a2829 }; byte c0 = g.C(basic[id]), c1 = g.C(mark[id]), pale = g.C(id == 1 ? 0xf1e4cb : id == 2 ? 0x7a5a41 : Tint(basic[id], 0.94)); if (a["colours"] == 2 && id == 0) c1 = g.C(0x232226);
            double Cap(double x, double z, double x0, double z0, double x1, double z1, double r0, double r1) { double dx = x1 - x0, dz = z1 - z0, t = Max(0, Min(1, ((x - x0) * dx + (z - z0) * dz) / (dx * dx + dz * dz))); return r0 + (r1 - r0) * t - Sqrt(Sq(x - x0 - t * dx) + Sq(z - z0 - t * dz)); }
            double In(double x, double z) { x = Abs(x) / w; z = z / l; double wob = 0.018 * Sin(z * 9 + x * 5) + (id == 3 ? 0.035 * Sin(z * 26) * Cos(x * 21) : 0), asp = l / w; double S(double x0, double z0, double x1, double z1, double r0, double r1) => Cap(x, z * asp, x0, z0 * asp, x1, z1 * asp, r0, r1); double d = 0.56 + 0.06 * Cos(z * 4.2) - Pow(Pow(Abs(x), 2.4) + Pow(Abs(z) / 0.66 * 0.56, 2.4), 1 / 2.4); d = Max(d, S(0.40, -0.50, 0.84, -0.74, 0.24, 0.13)); d = Max(d, S(0.40, 0.50, 0.80, 0.80, 0.26, 0.12)); d = Max(d, S(0, -0.5, 0, -0.80, 0.34, 0.24)); d = Max(d, id == 1 ? S(0, 0.6, 0.04, 0.97, 0.09, 0.045) : id == 3 ? -1 : S(0, 0.6, 0, id == 2 ? 0.74 : 0.95, 0.10, 0.04)); return d + wob; }
            for (int x = 0; x < W; x++) for (int z = 0; z < L; z++)
                {
                    double X = x - mx, Z = z - mz, d = In(X, Z); if (d < 0) continue; byte v = c0; double sx = X / w, sz = Z / l; if (id == 0) { double n = Noise(x / (8.0 * k), z / (8.0 * k), 6); v = n > 0.52 ? c1 : c0; } else if (id == 1 || id == 4) { double s = sz * 26 / Max(1, k) + Abs(sx) * (sz < -0.45 || sz > 0.45 ? 9 : 2.4) + Sin(Abs(sx) * 11 + Floor(sz * 4)) * 0.9; double f = s / (2 * PI) * 1.9; f -= Floor(f); v = id == 4 ? f < 0.48 ? c1 : c0 : f < 0.30 && Abs(sx) > 0.05 || Abs(sx) < 0.035 && Abs(sz) < 0.7 ? c1 : d < 0.07 ? pale : c0; if (sz > 0.78 && id == 1) v = (int)(sz * 40) % 3 == 0 ? c1 : c0; } else if (id == 2) v = Abs(sx) < 0.10 + 0.03 * Sin(sz * 12) && sz > -0.75 ? c1 : d < 0.05 ? pale : c0; else v = d < 0.06 ? pale : c0; c[x, z] = v;
                }
        }
        void Head(int top)
        {
            int id = kind - 13; if (id != 1 && id != 2 || !a.On("head") || a["place"] == 2) return; double u = W / 48.0, cx = mx + 0.5, cz = -L * 0.0 + 4 * u, y = top + 4.6 * u; int b = id == 1 ? 0xd9822f : 0x5f4331; byte fur = g.C(b), dk = g.C(id == 1 ? 0x262325 : 0x4a3326), wh = g.C(id == 1 ? 0xf1e4cb : 0x8a694d), nose = g.C(0x2a2224), tooth = g.C(0xf6f2e4), eye = g.C(0xf2c53a), red = g.C(0xa8323a); var h = a["place"] == 1 ? null : g; if (h == null) return;
            Ball(h, cx, y, cz, 7.6 * u, 5.8 * u, 7.4 * u, fur); foreach (int s in new[] { -1, 1 }) { Ball(h, cx + s * 5.6 * u, y + 5.0 * u, cz + 1.5 * u, 2.4 * u, 2.6 * u, 1.5 * u, fur); Ball(h, cx + s * 5.6 * u, y + 5.0 * u, cz + 0.6 * u, 1.3 * u, 1.5 * u, 1.0 * u, id == 1 ? wh : dk); Ball(h, cx + s * 5 * u, y - 1.6 * u, cz - 2 * u, 3.2 * u, 3.2 * u, 3.6 * u, id == 1 ? wh : fur); }
            Ball(h, cx, y - 0.6 * u, cz - 7.4 * u, 3.9 * u, 2.6 * u, 4.4 * u, wh); Ball(h, cx, y - 3.6 * u, cz - 5.6 * u, 3.0 * u, 1.3 * u, 4.2 * u, wh); Ball(h, cx, y - 2.7 * u, cz - 6.4 * u, 2.4 * u, 0.8 * u, 4.2 * u, red); Ball(h, cx, y + 0.9 * u, cz - 11.0 * u, 1.7 * u, 1.2 * u, 1.2 * u, nose);
            foreach (int s in new[] { -1, 1 }) { h.Box(I(cx + s * 1.9 * u - 0.5 * u), I(y - 4.0 * u), I(cz - 10.4 * u), I(cx + s * 1.9 * u - 0.5 * u) + Max(1, I(u)), I(y - 1.6 * u), I(cz - 10.4 * u) + Max(1, I(u)), tooth); int ex = I(cx + s * 3.4 * u - 0.7 * u), ey = I(y + 1.7 * u), ez = I(cz - 6.6 * u); h.Box(ex, ey, ez, ex + Max(1, I(1.6 * u)), ey + Max(1, I(1.6 * u)), ez + Max(2, I(3 * u)), eye); h.Box(I(cx + s * 3.4 * u - 0.1 * u), ey, ez - 0, I(cx + s * 3.4 * u - 0.1 * u) + Max(1, I(0.6 * u)), ey + Max(1, I(1.6 * u)), ez + 1, nose); }
            if (id == 1) foreach (int s in new[] { -1, 0, 1 }) h.Fill(cx - 8 * u, y, cz - 8 * u, cx + 8 * u, y + 7 * u, cz + 6 * u, (x, yy, z) => h.Get((int)Floor(x), (int)Floor(yy), (int)Floor(z)) == fur && yy > y + 2.6 * u && Abs(z - cz + (s + 0.6) * 4 * u + Abs(x - cx) * 0.4) < 0.7 * u && Abs(x - cx) > 0.8 * u ? dk : 0);
        }

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)W * L * a["thick"]); switch (kind) { case 0: Medallion(Borders()); break; case 1: Flowers(Borders()); break; case 2: Gul(Borders()); break; case 3: Prayer(Borders()); break; case 4: Kilim(); break; case 5: Berber(); break; case 6: Plain(); break; case 7: Arcs(); break; case 8: Plaid(); break; case 9: Patchwork(); break; case 10: Rag(); break; case 11: Mandala(); break; case 12: Braided(); break; default: Skin(); break; }
            int t = a["thick"], f = kind < 11 ? a["fringe"] : 0, place = a["place"], T = kind >= 13 && kind != 16 ? t : kind == 16 ? t + 1 : t; if (kind >= 13 && place == 2) place = 0; int rolled = place == 2 ? (int)(L * 0.55) : L;
            if (place == 1)
            {
                // on the wall: top of the carpet up, back to +z
                for (int x = 0; x < W; x++) for (int z = 0; z < L; z++) if (c[x, z] != 0) g.Box(x, z, 0, x + 1, z + 1, T, c[x, z]); for (int x = 0; x < W; x++) if (c[x, 0] != 0) for (int i = 0; i < f; i++) if (x % 2 == 0 || i == 0) g.Box(x, -1 - i, 0, x + 1, -i, T, light);
                if (kind < 13) { double r = Max(1.2, 1.2 * W / 48.0); byte rod = g.C(0x5b3d28), tip = g.C(0xc9a24a); int y = L + (int)r; Rod(g, -4 * r, y, T / 2.0 + r * 0.4, W + 4 * r, y, T / 2.0 + r * 0.4, r, r, rod, true); foreach (double x in new[] { -4 * r - r, W + 4 * r + r }) Ball(g, x, y, T / 2.0 + r * 0.4, r * 1.9, r * 1.9, r * 1.9, tip); for (int i = 0; i < 7; i++) { int x = (int)((i + 0.5) * W / 7) - 1; g.Box(x, L - 1, 0, x + Max(2, W / 24), y + (int)Ceiling(r) + 1, T, dark); } }
                return Done();
            }
            for (int x = 0; x < W; x++) for (int z = 0; z < rolled; z++) if (c[x, z] != 0) g.Box(x, 0, z, x + 1, T, z + 1, c[x, z]);
            if (kind == 16) { double p = Max(1.0, 1.05 * k); for (int x = 0; x < W; x++) for (int z = 0; z < L; z++) if (c[x, z] != 0 && Sin(x / p + Sin(z / p * 0.7) * 1.2) + Sin(z / p + Sin(x / p * 0.6) * 1.2) > 0.1) g.Set(x, T, z, c[x, z]); }
            for (int x = 0; x < W; x++) if (x % 2 == 0) { g.Box(x, 0, -f, x + 1, 1, 0, light); if (place != 2) g.Box(x, 0, L, x + 1, 1, L + f, light); }
            if (place == 2)
            {
                // roll: the rest of the carpet wound on itself, back side out
                double len = L - rolled, th = T + 0.35, r1 = Sqrt(len * th / PI + 1.4); double cy = r1, cz = rolled + r1 * 0.35; byte back = g.C(Blend(rgb[0], rgb[3], 0.45)), back2 = g.C(Blend(rgb[2], rgb[3], 0.40)); for (int y = 0; y <= 2 * r1 + 1; y++) for (int z = (int)(cz - r1) - 1; z <= cz + r1 + 1; z++) { double dy = y + 0.5 - cy, dz = z + 0.5 - cz, q = Sqrt(dy * dy + dz * dz); if (q > r1) continue; double turnn = (Atan2(dy, dz) + PI) / (2 * PI), s = q / Max(1.6, T + 0.6) + turnn; bool dk = ((int)Floor(s) & 1) == 0; g.Box(0, y, z, W, y + 1, z + 1, back); byte e = q < 1 ? dark : dk ? back2 : back; g.Set(0, y, z, e); g.Set(W - 1, y, z, e); }
            }
            if (kind >= 13) Head(T); return Done();
        }
        GeneratedShape Done() { GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S; }
        void Plain()
        {
            Rect(0, 0, W, L, field); double b = Min(W, L) / 48.0 * a["borders"] / 100.0; if (b < 0.12) return; int o = 0, e = Max(1, I(1.4 * b)); Band(o, e, 0, border, 0, 0, 0); o += e; Band(o, Max(1, I(b)), 0, gold, 0, 0, 0); o += Max(1, I(b)); int cell = Max(1, I(b * Min(2, k))); Band(o, 1, 0, border, 0, 0, 0); o++; Band(o, 5 * cell, 4, border, gold, 0, 0); o += 5 * cell; Band(o, 1, 0, border, 0, 0, 0); o++; Band(o, Max(1, I(b)), 0, gold, 0, 0, 0); o += Max(1, I(b)); int q = Max(4, U(12)); if (W - 2 * o > 6) for (int x = o + 2; x < W - o - 2; x++) for (int z = o + 2; z < L - o - 2; z++) { double sx = Abs(x - mx) + (W % 2 == 0 ? 0.5 : 0), sz = Abs(z - mz) + (L % 2 == 0 ? 0.5 : 0); double r = (sx % q) + (sz % q); if (Abs(r - q) < 0.6 && false) c[x, z] = border; }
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
}
