using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class PatternedFloorGenerator : IShapeGenerator
{
    public string Name => "Patterned Floor";
    public string DisplayName => Lang.L("Patterned floors: parquet, tiles, mosaic", "Узорные полы: паркет, плитка, мозаика");
    public string Description => Lang.L(
        "Parquet, stone and glazed tiles, cobbles, a compass rose, a sun, a maze and a rune circle. Sizes are in voxels, 16 per block. With a border the pattern is fitted from the middle, so opposite sides are alike.",
        "Паркет, каменная и глазурованная плитка, брусчатка, роза ветров, солнце, лабиринт и рунный круг. Размеры в вокселях, 16 на блок. Узор раскладывается от середины, поэтому края одинаковые.");

    static readonly string[] Kinds = {
        "Herringbone|Parquet, herringbone|Паркет ёлочкой", "Chevron|Parquet, chevron|Паркет французской ёлкой", "Versailles|Parquet, Versailles panels|Паркет «Версаль»", "Basket|Parquet, squares|Паркет квадратами", "Planks|Planks|Доски",
        "Checker|Chequerboard|Шахматная клетка", "Dots|Octagons with insets|Восьмиугольники со вставками", "Hexagons|Honeycomb|Соты", "Cubes|Cubes in relief|Объёмные кубики", "Star|Moroccan stars|Марокканские звёзды", "Victorian|Victorian tiles|Викторианская плитка", "Cosmati|Marble circles|Мраморные круги",
        "Fans|Cobbles in fans|Брусчатка веером", "Rough|Rough stones|Дикий камень", "Compass|Compass rose|Роза ветров", "Sun|Sun|Солнце", "Runes|Rune circle|Рунный круг", "Maze|Maze|Лабиринт" };
    static readonly string[] Schemes = { "Auto|Auto, to suit the pattern|Авто, под узор", "Oak|Oak and walnut|Дуб с орехом", "Walnut|Dark walnut|Тёмный орех", "Marble|Black and white marble|Чёрно-белый мрамор", "Green|Cream and green|Кремовый с зелёным", "Clay|Terracotta and cream|Терракота с кремовым", "Blue|White and blue|Белый с синим", "Grey|Grey stone|Серый камень", "Red|Red and cream|Красный с кремовым", "Night|Dark slate and gold|Тёмный сланец с золотом" };
    static readonly int[] Suits = { 0, 0, 0, 0, 0, 2, 3, 3, 2, 5, 4, 2, 6, 6, 5, 5, 8, 3 };
    // main, contrast, accent, joints
    static readonly int[][] Sets = {
        new[] { 0xb08350, 0x5d3f29, 0x8a4a2e, 0x6d4c2e }, new[] { 0x65452e, 0xb48c58, 0x3b271c, 0x36241a }, new[] { 0xe3e0d8, 0x303135, 0xbf9c58, 0x9b988f }, new[] { 0xe4dabf, 0x476b55, 0xa8803f, 0xa79f89 },
        new[] { 0xb9653f, 0xe6d2ab, 0x33566e, 0x8d7862 }, new[] { 0xebe9e2, 0x33568e, 0xd09a3c, 0xaaa9a2 }, new[] { 0x9b9891, 0x6e6c68, 0x5b7280, 0x5f5d58 }, new[] { 0x95362f, 0xe8dabb, 0x2e2b30, 0x5e2320 }, new[] { 0x3d4048, 0xc79f4f, 0x7c8a94, 0x26282d } };
    static readonly string[] Joints = { "Line|Thin lines|Тонкие линии", "Deep|Deep joints|Утопленные швы", "Grass|Grass in the joints|Трава в швах", "None|No joints|Без швов" };
    static readonly string[] Borders = { "None|None|Нет", "Strip|Two strips|Две полосы", "Key|Greek key|Меандр", "Teeth|Triangles|Треугольники", "Rope|Twisted rope|Жгут" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Pattern", "Узор", Kinds), Slider("width", "Width, voxels", "Ширина, вокс.", 48, 8, 320), Slider("length", "Length, voxels", "Длина, вокс.", 48, 8, 320), Slider("thick", "Thickness, voxels", "Толщина, вокс.", 1, 1, 16), Menu("colours", "Colours", "Цвета", Schemes),
        Slider("scale", "Size of the pattern, %", "Крупность узора, %", 100, 50, 400), Menu("joint", "Joints", "Швы", Joints), Menu("border", "Border", "Кайма", Borders), Check("turn", "Turned by 45°", "Повернуть на 45°", false), Check("round", "Cut into a circle", "Вырезать круг", false), Slider("seed", "Variant of stones and maze", "Вариант камней и лабиринта", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Floor(new Args(p, Parameters)).Build();

    sealed class Floor
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int W, L, kind, seed; readonly double k, mx, mz; readonly int[,] id; readonly byte[,] c; readonly byte A, A1, A2, B, B1, D, D1, J; int o; readonly int set;
        public Floor(Args a)
        {
            this.a = a; kind = a["kind"]; W = a["width"]; L = a["length"]; k = a["scale"] / 100.0; seed = a["seed"]; mx = W / 2.0; mz = L / 2.0; id = new int[W, L]; c = new byte[W, L]; set = a["colours"] == 0 ? Suits[kind] : a["colours"] - 1; var s = Sets[set]; A = g.C(s[0]); A1 = g.C(Tint(s[0], 0.90)); A2 = g.C(Tint(s[0], 1.09)); B = g.C(s[1]); B1 = g.C(Tint(s[1], s[1] < 0x505050 ? 1.35 : 0.88)); D = g.C(s[2]); D1 = g.C(Tint(s[2], 1.2)); J = g.C(a["joint"] == 2 ? 0x5f7d3a : s[3]);
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * k));
        static int Mod(int v, int m) => (v % m + m) % m;
        static int F(double v) => (int)Floor(v);
        static int Key(int i, int j, int t = 0) => ((i + 2000) * 4096 + j + 2000) * 8 + t;
        byte Wood(int i, int j) { double h = Hash(i, j, seed + 3); return h < 0.33 ? A1 : h < 0.70 ? A : A2; }
        // every voxel: coordinates from the middle, answers the colour and gives the number of its piece
        delegate byte Paint(double x, double z, out int piece);
        void All(Paint f) { double q = Sqrt(0.5); bool t = a.On("turn") && kind < 14; for (int x = o; x < W - o; x++) for (int z = o; z < L - o; z++) { double X = x + 0.5 - mx, Z = z + 0.5 - mz; if (t) { double y = (X + Z) * q; Z = (Z - X) * q; X = y; } c[x, z] = f(X, Z, out int n); id[x, z] = n; } }

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)W * L * a["thick"]); Border(); bool lines = true;
            switch (kind)
            {
                case 0: { int w = U(5), n = 4; All((double x, double z, out int p) => { int i = F(x / w), j = F(z / w), d = Mod(i - j, 2 * n); if (d < n) { p = Key(i - d, j, 1); return Wood(i - d, j); } int s = j - (2 * n - 1 - d); p = Key(i, s, 2); return Wood(i + 77, s); }); break; }
                case 1: { int cw = U(14), w = U(5); All((double x, double z, out int p) => { int i = F(x / cw); double r = x - i * cw; if (Mod(i, 2) == 1) r = cw - r; int j = F((z + Floor(r)) / w); p = Key(i, j, 1); return Wood(i, j); }); break; }
                case 2: Versailles(); break;
                case 3: { int w = U(4), n = 4, s = w * n; All((double x, double z, out int p) => { int i = F(x / s + 0.5), j = F(z / s + 0.5), q = Mod(i + j, 2) == 0 ? F((x + s / 2.0) / w) : F((z + s / 2.0) / w); p = Key(i * 9 + Mod(q, n), j * 9, Mod(i + j, 2)); return Wood(i * 9 + Mod(q, n), j); }); break; }
                case 4: { int w = U(6), len = U(38); All((double x, double z, out int p) => { int i = F(x / w); double s = z + Hash(i, 1, seed) * len * 3; int j = F(s / len); double e = s - j * len; p = Key(i, j, 3); double m = x - i * w; if ((e < 2.5 * Max(1, k) && e > 1 * Max(1, k) || e > len - 1.6 * Max(1, k)) && Abs(m - w / 2.0) > w / 2.0 - 2 && Abs(m - w / 2.0) < w / 2.0 - 1 && w > 4) return J; return Wood(i, j); }); break; }
                case 5: { int s = U(10); All((double x, double z, out int p) => { int i = F(x / s + 0.5), j = F(z / s + 0.5); p = Key(i, j); return Mod(i + j, 2) == 0 ? A : B; }); break; }
                case 6: { int s = U(14); double r = 3.6 * k; All((double x, double z, out int p) => { int i = F(x / s + 0.5), j = F(z / s + 0.5); double gx = x / s, gz = z / s; int ci = F(gx), cj = F(gz); double dx = Abs(x - (ci + 0.5) * s), dz = Abs(z - (cj + 0.5) * s); if (dx + dz < r) { p = Key(ci, cj, 5); return B; } p = Key(i, j, 1); return Hash(i, j, seed) < 0.3 ? A1 : A; }); break; }
                case 7: { double s = 6.2 * k; All((double x, double z, out int p) => { Hex(x, z, s, out int q, out int r); p = Key(q, r); int m = Mod(q - r, 3); return m == 0 ? B : m == 1 ? A : Mod(q, 3) == 0 && false ? D : A1; }); break; }
                case 8: { double s = 9 * k; All((double x, double z, out int p) => { Hex(x, z, s, out int q, out int r); double cx = s * Sqrt(3) * (q + r / 2.0), cz = s * 1.5 * r, t = Atan2(z - cz, x - cx) + PI / 2 + 2 * PI; int m = F(t / (2 * PI / 3)) % 3; p = Key(q, r, m); return m == 0 ? A : m == 1 ? B : D; }); break; }
                case 9: Star(); lines = false; break;
                case 10: Victorian(); break;
                case 11: Cosmati(); lines = false; break;
                case 12: Fans(); break;
                case 13: Rough(); break;
                case 14: Compass(); lines = false; break;
                case 15: Sun(); lines = false; break;
                case 16: Runes(); lines = false; break;
                default: Maze(); lines = false; break;
            }
            int T = a["thick"], jt = a["joint"]; bool round = a.On("round"); double R = Min(W, L) / 2.0;
            for (int x = 0; x < W; x++) for (int z = 0; z < L; z++)
                {
                    if (round) { double q = Sqrt(Sq(x + 0.5 - mx) + Sq(z + 0.5 - mz)); if (q > R) continue; if (a["border"] > 0 && q > R - U(5)) { g.Box(x, 0, z, x + 1, T, z + 1, q > R - U(1.4) || q < R - U(5) + U(1) ? B : q > R - U(2.4) ? A : D); continue; } }
                    bool j = lines && jt != 3 && x >= o && z >= o && x < W - o && z < L - o && (x > o && id[x - 1, z] != id[x, z] || z > o && id[x, z - 1] != id[x, z]); int top = j && jt >= 1 && T > 1 ? T - 1 : T; g.Box(x, 0, z, x + 1, top, z + 1, j ? J : c[x, z]);
                }
            return g.S;
        }

        void Border()
        {
            int b = a["border"]; if (b == 0 || a.On("round")) return; int w = b == 1 ? U(5) : b == 2 ? U(1) * 5 + 2 * U(1) + 2 * U(1) : U(9); if (Min(W, L) < 4 * w) return; o = w; int u = U(1);
            for (int x = 0; x < W; x++) for (int z = 0; z < L; z++)
                {
                    int e = Min(Min(x, z), Min(W - 1 - x, L - 1 - z)); if (e >= w) continue; bool alongX = Min(z, L - 1 - z) <= Min(x, W - 1 - x); int s = (int)Abs(alongX ? x + 0.5 - mx : z + 0.5 - mz); bool corner = Min(x, W - 1 - x) < w && Min(z, L - 1 - z) < w; byte v = A; int d = e;
                    if (b == 1) v = d < 2 * u ? B : d < 3 * u ? A : d < 4 * u ? D : B; else if (d < u || d >= w - u) v = B; else
                    {
                        d -= u; int h = w - 2 * u; double q = d + 0.5; if (corner) { double cx = Min(x, W - 1 - x) - w / 2.0 + 0.5, cz = Min(z, L - 1 - z) - w / 2.0 + 0.5, m = Abs(cx) + Abs(cz); v = m < h * 0.22 ? D : m < h * 0.5 ? B : A; }
                        else if (b == 2) { string[] key = { "#.####", "#.#...", "#.###.", "#...#.", "#####." }; int row = (d - u) / u; v = d >= u && row < 5 && key[row][s / u % 6] == '#' ? B : A; }
                        else if (b == 3) { int per = 2 * h; double y = Abs(s % per - h + 0.5); v = y > q ? A : y > q - 2 * u ? B : D; }
                        else { double per = 1.7 * h, t = s / per * PI, y1 = (0.5 + 0.38 * Sin(t)) * h, y2 = (0.5 - 0.38 * Sin(t)) * h, r = 0.15 * h + 0.4; bool over = Cos(t / 1.0 - PI / 2) > 0 == Cos(t) > 0; bool i1 = Abs(q - y1) < r, i2 = Abs(q - y2) < r; v = i1 && i2 ? over ? B : D : i1 ? B : i2 ? D : A; if (Abs(Cos(t)) < 0.5 && Abs(q - h / 2.0) < 0.10 * h) v = B1; }
                    }
                    c[x, z] = v; id[x, z] = 0;
                }
        }

        static void Hex(double x, double z, double s, out int q, out int r)
        {
            double fq = (Sqrt(3) / 3 * x - z / 3) / s, fr = 2.0 / 3 * z / s, fs = -fq - fr; double rq = Round(fq), rr = Round(fr), rs = Round(fs), dq = Abs(rq - fq), dr = Abs(rr - fr), ds = Abs(rs - fs); if (dq > dr && dq > ds) rq = -rr - rs; else if (dr > ds) rr = -rq - rs; q = (int)rq; r = (int)rr;
        }

        void Versailles()
        {
            int P = U(32); double f = 3.6 * k, b = 3.4 * k * Sqrt(2), D0 = (P - 2 * f) / 2.0; All((double x, double z, out int p) =>
            {
                int i = F(x / P + 0.5), j = F(z / P + 0.5); double lx = x - i * P, lz = z - j * P, u = Abs(lx), v = Abs(lz); if (Max(u, v) > P / 2.0 - f) { bool h = v > u; int side = h ? lz > 0 ? 0 : 1 : lx > 0 ? 2 : 3; p = Key(i, j * 8 + side, 1); return side < 2 ? A : A1; }
                double m = lx + lz, n = lx - lz; double bm = m / D0 - Round(m / D0), bn = n / D0 - Round(n / D0); int im = (int)Round(m / D0), jn = (int)Round(n / D0); bool sm = Abs(bm) * D0 < b / 2, sn = Abs(bn) * D0 < b / 2; if (sm && sn) sm = Mod(im + jn, 2) == 0; if (sm) { p = Key(i * 9 + im, j * 9, 2); return A2; } if (sn) { p = Key(i * 9 + jn, j * 9, 3); return A; } int cm = F(m / D0), cn = F(n / D0); p = Key(i * 9 + cm, j * 9 + cn, 4); return Mod(cm + cn, 2) == 0 ? B : B1;
            });
        }
        void Star()
        {
            int P = U(24); double r = P * 0.36, line = Max(1.0, 1.1 * k); All((double x, double z, out int p) =>
            {
                p = 0; int i = F(x / P + 0.5), j = F(z / P + 0.5); double dx = Abs(x - i * P), dz = Abs(z - j * P), q = Min(Max(dx, dz), (dx + dz) * 0.7071); if (q < r) { if (q > r - line) return J; if (q > r * 0.62) return B; if (q > r * 0.62 - line) return A2; return q < r * 0.26 ? B : D; }
                double ex = P / 2.0 - dx, ez = P / 2.0 - dz, c = Min(Max(ex, ez), (ex + ez) * 0.7071); return c < P * 0.05 + 0.5 ? B : c < P * 0.05 + 0.5 + line ? A : c < P * 0.05 + 0.5 + 2.2 * line ? D : A;
            });
        }
        void Victorian()
        {
            int P = U(20); double px = 1.2 / P; All((double x, double z, out int p) =>
            {
                int i = F(x / P + 0.5), j = F(z / P + 0.5); double lx = x / P - i, lz = z / P - j, q = Sqrt(lx * lx + lz * lz) * 2, t = Atan2(lz, lx); double cx = 0.5 - Abs(lx), cz = 0.5 - Abs(lz), qc = Sqrt(cx * cx + cz * cz) * 2; p = Key(i, j);
                if (qc < 0.40) { p = Key(F(x / P), F(z / P), 1); return qc < 0.13 ? A : qc < 0.40 - 2 * px ? D : B; } if (q < 0.94) { double pet = Abs(Cos(2 * t)), e = 0.26 + 0.56 * Pow(pet, 1.4); double pd = Abs(Sin(2 * t)), e2 = 0.62 * Pow(pd, 3); if (q > 0.94 - 2 * px) return B; if (q < 0.16) return D; if (q < 0.25) return A; return q < e - 2 * px ? B : q < e ? A1 : q < e2 && q > 0.25 ? D : A; } return D;
            });
        }
        void Cosmati()
        {
            int P = Max(24, U(64)); P = Min(P, Max(24, Min(W, L) - 2 * o)); double R = P / 2.0, r0 = R * 0.42, r1 = R * 0.25, dc = (r0 + r1 + R * 0.10) / Sqrt(2) * 1.03, b = Max(1.2, R * 0.065); int m = Max(3, U(4));
            All((double x, double z, out int p) =>
            {
                p = 0; int i = F(x / P + 0.5), j = F(z / P + 0.5); double lx = x - i * P, lz = z - j * P, q = Q(lx, lz), ax = Abs(lx), az = Abs(lz), qs = Q(ax - dc, az - dc); if (Max(ax, az) > R - Max(1, b * 0.6)) return B;
                byte Wheel(double d, double e, double t, int n, byte heart, byte s1, byte s2) { if (d < e * 0.46) return heart; if (d < e * 0.46 + b * 0.8 || d > e - b * 0.8) return A2; return Mod(F(t / (2 * PI) * n + 0.5), 2) == 0 ? s1 : s2; }
                if (q < r0) return Wheel(q, r0, Atan2(lz, lx), 16, D, B, A1); if (qs < r1) return Wheel(qs, r1, Atan2(az - dc, ax - dc), 12, B, D, A1); if (q < r0 + b || qs < r1 + b) return B; if (q < r0 + 2.2 * b || qs < r1 + 2.2 * b || Max(ax, az) > R - 2.2 * b) return A2;
                double u = (lx + lz) / m, v = (lx - lz) / m; return Mod(F(u) + F(v), 2) == 0 ? A1 : D;
            });
        }
        void Fans()
        {
            double R = 26 * k, st = R / 4; All((double x, double z, out int p) =>
            {
                int j0 = F(z / (R / 2.0)); for (int j = j0 - 3; j <= j0 + 1; j++) { double cz = j * R / 2.0, sh = Mod(j, 2) * R; int i = (int)Round((x - sh) / (2 * R)); double cx = i * 2 * R + sh, dx = x - cx, dz = z - cz, q = Sqrt(dx * dx + dz * dz); if (dz < -0.01 || q >= R) continue; int ring = (int)(q / st), n = Max(1, 1 + ring * 2), s = (int)Min(n - 1, Atan2(dz, dx) / PI * n); p = Key(i * 40 + ring * 8 + s + (Mod(j, 2) * 20), j, 1); double h = Hash(i * 40 + ring * 8 + s, j, seed); return ring == 3 && set != 6 ? h < 0.5 ? B : B1 : h < 0.33 ? A1 : h < 0.7 ? A : A2; }
                p = 0; return A;
            });
        }
        void Rough()
        {
            double s = 11 * k; All((double x, double z, out int p) => { int i = F(x / s), j = F(z / s); double best = 1e9; int bi = 0, bj = 0; for (int q = i - 2; q <= i + 2; q++) for (int r = j - 2; r <= j + 2; r++) { double cx = (q + 0.15 + 0.7 * Hash(q, r, seed)) * s, cz = (r + 0.15 + 0.7 * Hash(q, r, seed + 41)) * s, d = Sq(x - cx) + Sq((z - cz) * 1.15); if (d < best) { best = d; bi = q; bj = r; } } p = Key(bi, bj); double h = Hash(bi, bj, seed + 9); return h < 0.28 ? A1 : h < 0.58 ? A : h < 0.80 ? A2 : set == 6 || set == 4 ? B : B1; });
        }

        // ---- one picture in the middle ----
        double Q(double x, double z) => Sqrt(x * x + z * z);
        // pointed ray split lengthwise into a light and a dark half
        static int Ray(double x, double z, double t, double len, double w) { double co = Cos(t), si = Sin(t), al = x * co + z * si, s = -x * si + z * co; if (al < 0 || al > len) return 0; double e = Min(al, (len - al) * w / (len - w)); return Abs(s) <= e ? s < 0 ? 1 : 2 : 0; }
        void Field(double x, double z, ref byte v) { int s = U(10); if (Mod(F(x / s + 0.5) + F(z / s + 0.5), 2) != 0) v = A1; }
        void Compass()
        {
            double R = Min(W, L) / 2.0 - o - 1, px = Max(1.1, R * 0.028); All((double x, double z, out int p) =>
            {
                p = 0; double q = Q(x, z), t = Atan2(z, x); byte v = A; if (q > R) { Field(x, z, ref v); return v; } if (q > R - px) return B; if (q > R - 2 * px) return A2; if (q > R * 0.86) { double n = (t + PI) / (2 * PI) * 32; return F(n) % 2 == 0 ? D : A; } if (q > R * 0.86 - px) return B;
                for (int i = 0; i < 4; i++) { int h = Ray(x, z, i * PI / 2, R * 0.97, R * 0.155); if (h > 0) return h == 1 ? A2 : B; } for (int i = 0; i < 4; i++) { int h = Ray(x, z, i * PI / 2 + PI / 4, R * 0.74, R * 0.13); if (h > 0) return h == 1 ? D1 : D; } for (int i = 0; i < 8; i++) { int h = Ray(x, z, i * PI / 4 + PI / 8, R * 0.60, R * 0.10); if (h > 0) return h == 1 ? A2 : B1; }
                if (Abs(q - R * 0.50) < px * 0.6 || Abs(q - R * 0.42) < px * 0.6) return D; return q < R * 0.5 ? A1 : A;
            });
            if (R > 26) foreach (var (ch, dx, dz) in new[] { ("N", 0, 1), ("S", 0, -1), ("W", 1, 0), ("E", -1, 0) }) { }
        }
        void Sun()
        {
            double R = Min(W, L) / 2.0 - o - 1, px = Max(1.1, R * 0.028), r = R * 0.40; All((double x, double z, out int p) =>
            {
                p = 0; double q = Q(x, z), t = Atan2(z, x); byte v = A; if (q > R) { Field(x, z, ref v); return v; } if (q > R - px * 1.4) return B; if (q > R - px * 3) return D1; if (q > R - px * 4) return B; if (q < r)
                {
                    // face
                    double ex = Abs(x) / r, ez = z / r; if (q > r - px * 1.2) return D; if (Sq((ex - 0.38) / 0.20) + Sq((ez - 0.20) / 0.10) < 1) return ex > 0.31 && ex < 0.46 ? B : A2; if (ex > 0.14 && ex < 0.66 && Abs(ez - 0.42 + Sq(ex - 0.38) * 0.9) < 0.05 + px * 0.2 / r) return D; if (ex < 0.075 + (0.30 - ez) * 0.10 && ez < 0.30 && ez > -0.18) return D; if (ex < 0.42 && Abs(ez + 0.46 - ex * ex * 0.75) < 0.055 + px * 0.2 / r) return B; if (Sq((ex - 0.62) / 0.16) + Sq((ez + 0.16) / 0.14) < 1) return D; return D1;
                }
                for (int i = 0; i < 8; i++) { int h = Ray(x, z, i * PI / 4 + PI / 2, R * 0.90, R * 0.20); if (h > 0) return h == 1 ? D1 : D; } double wave = t + Sin(q / R * 16) * 0.055; for (int i = 0; i < 8; i++) { double b = i * PI / 4 + PI / 8 + PI / 2, da = wave - b; da -= Round(da / (2 * PI)) * 2 * PI; if (Abs(da) < 0.16 * (1 - (q - r) / (R * 0.84 - r)) + 0.01 && q < R * 0.84) return da < 0 ? D : D1; } return Mod(F(q / (R * 0.08)), 2) == 0 ? B : B1;
            });
        }
        static readonly string[] Rune = { "#.#.###.#.#.#.#", "##.#.###.#.#..", "#..##.#.##.#..", ".#.###.#..#..#.", "#.##.##.##.##.#", ".#.#.##.#.#.#.", "##.#.##.#.##.#.", "#.####.##.##.#", "#..#.###.#.#..#", ".#.###.#.#.###." };
        void Runes()
        {
            double R = Min(W, L) / 2.0 - o - 1, w = Max(0.62, R * 0.014); byte stone = B, stone2 = B1; int gl = set == 8 || set == 1 || set == 7 ? 0xe8862e : Sets[set][2]; byte glow = g.C(Tint(gl, 1.25)), hot = g.C(0xfaf3dc); if (set == 1 || set == 4 || set == 7 || set == 8) { stone = g.C(0x3a3a40); stone2 = g.C(0x34343a); }
            double Seg(double x, double z, double x0, double z0, double x1, double z1) { double dx = x1 - x0, dz = z1 - z0, t = Max(0, Min(1, ((x - x0) * dx + (z - z0) * dz) / (dx * dx + dz * dz))); return Q(x - x0 - t * dx, z - z0 - t * dz); }
            int n = 12; double rr = R * 0.79, cell = R * 0.045; All((double x, double z, out int p) =>
            {
                p = 0; double q = Q(x, z), t = Atan2(z, x); if (q > R) { byte v = A; Field(x, z, ref v); return v; } if (Abs(q - R + w * 1.5) < w * 1.4) return glow; if (Abs(q - R * 0.92) < w) return hot; if (Abs(q - R * 0.665) < w * 1.2) return glow;
                // runes between the rings
                double s = t / (2 * PI) * n + 0.5; int i = Mod(F(s), n); double b = (F(s)) * 2 * PI / n, lx = -(x * -Sin(b) + z * Cos(b)), lz = x * Cos(b) + z * Sin(b) - rr; int cx = F(lx / cell + 1.5), cz = F(lz / cell + 2.5); if (cx >= 0 && cx < 3 && cz >= 0 && cz < 5) { string f = Rune[(i * 7 + seed) % Rune.Length]; int m = (4 - cz) * 3 + cx; if (m < f.Length && f[m] == '#') return i % 3 == 0 ? hot : glow; } if (Abs(s - Round(s)) * 2 * PI * rr / n < w && q > R * 0.86) return glow;
                double r = R * 0.655; for (int j = 0; j < 6; j++) { double t0 = j * PI / 3 + PI / 2, t1 = t0 + 2 * PI / 3; double d = Seg(x, z, Cos(t0) * r, Sin(t0) * r, Cos(t1) * r, Sin(t1) * r); if (d < w * 1.05) return j % 2 == 0 ? hot : glow; double cq = Q(x - Cos(t0) * r * 0.80, z - Sin(t0) * r * 0.80); if (cq < R * 0.045) return j % 2 == 0 ? glow : hot; }
                double r2 = r * 0.5; if (Abs(q - r2) < w) return glow; if (Abs(q - r2 * 0.62) < w) return hot; for (int j = 0; j < 4; j++) { int h = Ray(x, z, j * PI / 2, r2 * 0.60, r2 * 0.13); if (h > 0) return h == 1 ? hot : glow; } if (q < r2 * 0.12) return hot; return Mod(F(q / (R * 0.16)), 2) == 0 ? stone : stone2;
            });
        }
        void Maze()
        {
            int wall = U(1), way = U(3), s = wall + way, nx = Max(2, (W - 2 * o - wall) / s), nz = Max(2, (L - 2 * o - wall) / s), ox = o + (W - 2 * o - nx * s - wall) / 2, oz = o + (L - 2 * o - nz * s - wall) / 2; var open = new int[nx, nz]; var seen = new bool[nx, nz]; var stack = new Stack<(int, int)>(); var rnd = new Random(seed * 7919 + nx * 31 + nz); stack.Push((nx / 2, 0)); seen[nx / 2, 0] = true; int[] dx = { 1, 0, -1, 0 }, dz = { 0, 1, 0, -1 };
            while (stack.Count > 0) { var (x, z) = stack.Peek(); int first = rnd.Next(4), k0 = -1; for (int i = 0; i < 4; i++) { int d = (first + i) % 4, qx = x + dx[d], qz = z + dz[d]; if (qx >= 0 && qz >= 0 && qx < nx && qz < nz && !seen[qx, qz]) { k0 = d; break; } } if (k0 < 0) { stack.Pop(); continue; } int tx = x + dx[k0], tz = z + dz[k0]; open[x, z] |= 1 << k0; open[tx, tz] |= 1 << (k0 + 2) % 4; seen[tx, tz] = true; stack.Push((tx, tz)); }
            open[nx / 2, 0] |= 8; int end = nx / 2; open[end, nz - 1] |= 2; for (int x = o; x < W - o; x++) for (int z = o; z < L - o; z++) { int px = x - ox, pz = z - oz; byte v = B; if (px >= 0 && pz >= 0 && px < nx * s + wall && pz < nz * s + wall) { int i = px / s, j = pz / s, rx = px % s, rz = pz % s; bool xw = rx < wall, zw = rz < wall; if (!xw && !zw) v = A; else if (xw && !zw) v = i > 0 && i <= nx && j < nz && (open[i - 1, j] & 1) != 0 ? A : B; else if (!xw && zw) v = i < nx && (j > 0 && (open[i, j - 1] & 2) != 0 || j == 0 && (open[i, 0] & 8) != 0) ? A : B; } c[x, z] = v; }
            // heart of the maze
            int mx0 = ox + (nx / 2) * s + wall, mz0 = oz + (nz / 2) * s + wall; for (int x = 0; x < way; x++) for (int z = 0; z < way; z++) c[mx0 + x, mz0 + z] = D;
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
    static double Rough(double x, double y, int seed) => Noise(x, y, seed) * 0.57 + Noise(x * 2.1, y * 2.1, seed + 7) * 0.29 + Noise(x * 4.3, y * 4.3, seed + 13) * 0.14;
}
