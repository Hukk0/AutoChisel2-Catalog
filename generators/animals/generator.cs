using System;
using System.Collections.Generic;

using static System.Math;
using AutomaticChiselling;

public class AnimalGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 16, 18, 24, 18, 16, 32, 32, 32, 36, 32, 48, 22, 22, 36, 14, 16, 16, 24, 16, 16, 20, 14, 14, 12 };
    public string Name => "Animal";
    public string DisplayName => Lang.L("Animals and birds", "Животные и птицы");
    public string Description => Lang.L(
        "Statues and figures of animals: they stand, walk, sit, lie, rear up or leap. In natural colours with several coats, or as a statue of marble, bronze, jade and other materials, on a pedestal or on grass. The size is the longest side in voxels, 16 per block.",
        "Фигуры и статуи животных: стоят, идут, сидят, лежат, встают на дыбы или прыгают. В природных цветах с разными окрасами или статуей из мрамора, бронзы, нефрита и других материалов, на постаменте или на траве. Размер — самая длинная сторона в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Cat|Cat|Кошка", "Dog|Dog|Собака", "Wolf|Wolf|Волк", "Fox|Fox|Лиса", "Fennec|Fennec|Фенек", "Bear|Bear|Медведь", "Lion|Lion|Лев", "Tiger|Tiger|Тигр", "Horse|Horse|Лошадь", "Deer|Deer|Олень", "Elephant|Elephant|Слон", "Pig|Pig|Свинья", "Ram|Ram|Баран", "Cow|Cow|Корова", "Rabbit|Rabbit|Кролик",
        "Owl|Owl|Сова", "Parrot|Parrot|Попугай", "Eagle|Eagle|Орёл", "Penguin|Penguin|Пингвин", "Rooster|Rooster|Петух", "Swan|Swan|Лебедь", "Raven|Raven|Ворон", "Turtle|Turtle|Черепаха", "Frog|Frog|Лягушка" };
    static readonly string[] Mats = { "Natural|Natural colours|Природные цвета", "Marble|White marble|Белый мрамор", "Granite|Granite|Гранит", "Black|Black stone|Чёрный камень", "Bronze|Bronze|Бронза", "Patina|Green bronze|Зелёная бронза", "Gold|Gold|Золото", "Jade|Jade|Нефрит", "Wood|Wood|Дерево", "Sand|Sandstone|Песчаник", "Ice|Ice|Лёд" };
    static readonly int[] MatRgb = { 0, 0xdedad1, 0x918e89, 0x3a393f, 0x8b6136, 0x5a9080, 0xd3a43f, 0x6aa67c, 0x9a6d42, 0xcbab78, 0xb3d6e8 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Animal", "Животное", Kinds), Slider("size", "Largest size, voxels (0: as in life)", "Наибольший размер, вокс. (0: как в жизни)", 0, 0, 320), Menu("pose", "Pose", "Поза", new[] { "Auto|Auto|Авто", "Stand|Standing|Стоит", "Walk|Walking|Идёт", "Sit|Sitting|Сидит", "Lie|Lying|Лежит", "Rear|Rearing up|На дыбах", "Leap|Leaping|В прыжке" }),
        Menu("coat", "Coat", "Окрас", new[] { "1|First|Первый", "2|Second|Второй", "3|Third|Третий", "4|Fourth|Четвёртый", "5|Fifth|Пятый" }), Menu("mat", "Material", "Материал", Mats), Slider("turn", "Head turned", "Поворот головы", 0, -3, 3), Slider("nod", "Head up or down", "Голова выше, ниже", 0, -3, 3),
        Slider("fat", "Build, %", "Упитанность, %", 100, 75, 150), Slider("head", "Head size, %", "Размер головы, %", 100, 75, 160), Menu("base", "Base", "Подставка", new[] { "None|None|Нет", "Slab|Stone slab|Плита", "Pedestal|Pedestal|Постамент", "Grass|Grass|Трава", "Rock|Rock|Скала" }), Check("collar", "Collar", "Ошейник", false), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Maker(new Args(p, Parameters)).Build();

    struct V { public double x, y, z; public V(double x, double y, double z) { this.x = x; this.y = y; this.z = z; } public static V operator +(V a, V b) => new V(a.x + b.x, a.y + b.y, a.z + b.z); public static V operator -(V a, V b) => new V(a.x - b.x, a.y - b.y, a.z - b.z); public static V operator *(V a, double k) => new V(a.x * k, a.y * k, a.z * k); public double Len => Sqrt(x * x + y * y + z * z); }
    const int Body = 0, Neck = 1, Head = 2, Snout = 3, Ear = 4, Leg = 5, Paw = 6, Tail = 7, Mane = 8, Horn = 9, Wing = 10, Tip = 11, Beak = 12, Inner = 13, Shell = 14, Belly = 15;

    sealed class Maker
    {
        sealed class Prim { public V a, b; public double ra, rb, flat, k, y0, y1, l; public int part; public V d; }
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, seed, coat, mat; int pose; readonly double fat, hs; readonly List<Prim> all = new List<Prim>(); readonly List<(V p, double r, int rgb)> dots = new List<(V, double, int)>(); double u = 1; V head; double yaw, pitch, tall; Func<int, V, double, int> skin; readonly Dictionary<(int, double), byte> tones = new Dictionary<(int, double), byte>();
        public Maker(Args a) { this.a = a; kind = a["kind"]; seed = a["seed"]; coat = a["coat"]; mat = a["mat"]; pose = a["pose"]; fat = a["fat"] / 100.0; hs = a["head"] / 100.0; }
        static int I(double v) => (int)Round(v);
        static double Frac(double v) => v - Floor(v);
        static V P(double x, double y, double z) => new V(x, y, z);
        static V Mix(V a, V b, double t) => a + (b - a) * t;
        static double Step(double a, double b, double v) { v = Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }

        // a soft body: cones with round ends that melt into each other
        void Cap(V p, V q, double ra, double rb, int part, double flat = 1, double k = 1.6) { var d = q - p; all.Add(new Prim { a = p, b = q, d = d, l = Max(1e-9, d.x * d.x / (flat * flat) + d.y * d.y + d.z * d.z), ra = ra, rb = rb, flat = flat, k = k, part = part, y0 = Min(p.y - ra, q.y - rb) - k, y1 = Max(p.y + ra, q.y + rb) + k }); }
        void Both(V p, V q, double ra, double rb, int part, double flat = 1, double k = 1.6) { Cap(p, q, ra, rb, part, flat, k); Cap(P(-p.x, p.y, p.z), P(-q.x, q.y, q.z), ra, rb, part, flat, k); }
        void Dot(V p, double r, int rgb) => dots.Add((p, r, rgb));
        // a point of the head: x to its side, y up, z forward (towards the nose), turned with the head
        V H(double x, double y, double z) { x *= hs; y *= hs; z *= hs; double y1 = y * Cos(pitch) + z * Sin(pitch), z1 = -y * Sin(pitch) + z * Cos(pitch); return head + P(x * Cos(yaw) + z1 * Sin(yaw), y1, -(z1 * Cos(yaw) - x * Sin(yaw))); }
        void HCap(double x0, double y0, double z0, double x1, double y1, double z1, double ra, double rb, int part, double k = 1.2, double flat = 1) => Cap(H(x0, y0, z0), H(x1, y1, z1), ra * hs, rb * hs, part, flat, k);
        void HBoth(double x0, double y0, double z0, double x1, double y1, double z1, double ra, double rb, int part, double k = 1.2, double flat = 1) { HCap(x0, y0, z0, x1, y1, z1, ra, rb, part, k, flat); HCap(-x0, y0, z0, -x1, y1, z1, ra, rb, part, k, flat); }
        readonly List<(V back, V eye, V pupil, double r, int iris, int white)> look = new List<(V, V, V, double, int, int)>();
        void Eyes(double x, double y, double z, double r, int iris, int white = -1) { foreach (int s in new[] { -1, 1 }) look.Add((H(s * x, y, z - r * 0.25), H(s * x, y, z), H(s * x * 0.98, y, z + r * 0.55), r, iris, white)); }
        static double Lum(int rgb) => (((rgb >> 16) & 255) * 0.3 + ((rgb >> 8) & 255) * 0.59 + (rgb & 255) * 0.11) / 255;
        void Look(double lo)
        {
            void Round(V p, double r, int rgb) => Ball(g, p.x * u, (p.y - lo) * u, p.z * u, Max(0.75, r * u), Max(0.75, r * u), Max(0.75, r * u), Tone(rgb, true));
            foreach (var e in look)
            {
                if (e.r * u >= 1.15) { if (e.white >= 0) Round(e.back, e.r * 1.35, e.white); Round(e.eye, e.r, e.iris); Round(e.pupil, e.r * 0.62, 0x17161a); continue; }
                // a small animal gets one voxel for an eye, set on the very surface of the head
                bool right = e.eye.x > 0, big = e.r * u > 0.72 && Lum(e.iris) > 0.42; int x = Max(1, (int)Floor(Abs(e.eye.x) * u)), y = (int)Floor((e.eye.y - lo) * u), z = (int)Floor(e.eye.z * u); if (big) x = 1;
                int X(int v) => right ? v : -1 - v; for (int i = 0; i < 6 && g.Get(X(x), y, z - 1) != 0; i++) z--; for (int i = 0; i < 6 && g.Get(X(x), y, z) == 0; i++) z++;
                byte under = g.Get(X(x), y, z); if (under == 0) { x = Max(1, x - 1); under = g.Get(X(x), y, z); }
                var c = g.S.Palette[under]; bool dark = under != 0 && c != null && Lum(c[0] << 16 | c[1] << 8 | c[2]) < 0.25;
                if (big) { byte ir = Tone(e.iris, true); for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) g.Set(X(x + i), y + j, z, ir); g.Set(X(x), y, z, Tone(0x17161a, true)); }
                else g.Set(X(x), y, z, Tone(dark ? Lum(e.iris) > 0.4 ? e.iris : 0xe8e4da : 0x17161a, true));
            }
        }

        public GeneratedShape Build()
        {
            if (kind < 15) Beast(); else if (kind < 22) Bird(); else if (kind == 22) Turtle(); else Frog();
            double lo = double.MaxValue, hi = double.MinValue, wx = 0, z0 = double.MaxValue, z1 = double.MinValue; foreach (var q in all) { lo = Min(lo, Min(q.a.y - q.ra, q.b.y - q.rb)); hi = Max(hi, Max(q.a.y + q.ra, q.b.y + q.rb)); wx = Max(wx, Max(Abs(q.a.x) + q.ra * q.flat, Abs(q.b.x) + q.rb * q.flat)); z0 = Min(z0, Min(q.a.z - q.ra, q.b.z - q.rb)); z1 = Max(z1, Max(q.a.z + q.ra, q.b.z + q.rb)); }
            u = a.Life("size", 12, LifeSize) / Max(1, Max(hi - lo, Max(z1 - z0, 2 * wx * 0.9))); foreach (var q in all) { q.ra = Max(q.ra, 0.74 / u); q.rb = Max(q.rb, 0.74 / u); q.y0 = Min(q.y0, Min(q.a.y - q.ra, q.b.y - q.rb) - q.k); q.y1 = Max(q.y1, Max(q.a.y + q.ra, q.b.y + q.rb) + q.k); } double vol = (hi - lo) * 2 * wx * (z1 - z0) * u * u * u; GeneratorTools.CheckVoxelBudget((long)(vol * 0.04)); Model(lo, hi, wx, z0, z1); foreach (var q in dots) { var p = q.p; byte c = Tone(q.rgb, true); Ball(g, p.x * u, (p.y - lo) * u, p.z * u, Max(0.75, q.r * u), Max(0.75, q.r * u), Max(0.75, q.r * u), c); } Look(lo);
            tall = (hi - lo) * u; Base(wx * u, z0 * u, z1 * u); Crumbs(g.S, 10); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        // natural colour, or the tone of the statue's stone that is as light as the colour
        byte Tone(int rgb, bool feature = false)
        {
            if (mat == 0) return g.C(rgb); double l = (((rgb >> 16) & 255) * 0.3 + ((rgb >> 8) & 255) * 0.59 + (rgb & 255) * 0.11) / 255; return g.C(Tint(MatRgb[mat], feature ? l < 0.35 ? mat == 3 ? 1.9 : 0.45 : l > 0.7 ? 1.12 : 0.85 : l > 0.66 ? mat == 3 ? 1.45 : 1.10 : l < 0.20 ? mat == 3 ? 0.8 : 0.72 : l < 0.42 ? mat == 3 ? 1 : 0.86 : mat == 3 ? 1.22 : 1));
        }
        void Model(double lo, double hi, double wx, double z0, double z1)
        {
            int nx = (int)Ceiling(wx * u) + 1, ny = (int)Ceiling((hi - lo) * u) + 1, az = (int)Floor(z0 * u) - 1, bz = (int)Ceiling(z1 * u) + 1; var got = new List<(int, int, int)>[ny]; System.Threading.Tasks.Parallel.For(0, ny, iy =>
            {
                double y = (iy + 0.5) / u + lo; var near = new List<Prim>(); foreach (var q in all) if (y > q.y0 && y < q.y1) near.Add(q); if (near.Count == 0) return; var o = new List<(int, int, int)>(); int n = near.Count; for (int ix = -nx; ix < nx; ix++) for (int iz = az; iz < bz; iz++) { double x = (ix + 0.5) / u, z = (iz + 0.5) / u, d = 1e9, best = 1e9, bt = 0; int at = 0; for (int i = 0; i < n; i++) { var q = near[i]; double px = (x - q.a.x) / q.flat, py = y - q.a.y, pz = z - q.a.z, dx = q.d.x / q.flat; double t = (px * dx + py * q.d.y + pz * q.d.z) / q.l; t = t < 0 ? 0 : t > 1 ? 1 : t; double ex = px - dx * t, ey = py - q.d.y * t, ez = pz - q.d.z * t, r = q.ra + (q.rb - q.ra) * t; double e = Sqrt(ex * ex + ey * ey + ez * ez) - r; if (e < best) { best = e; at = q.part; bt = t; } double k = q.k, h = k - Abs(d - e); d = h > 0 ? Min(d, e) - h * h / (4 * k) : Min(d, e); } if (d < 0) o.Add((ix, iz, skin(at, P(x, y - lo, z), bt))); } got[iy] = o;
            }); var ids = new Dictionary<int, byte>(); for (int iy = 0; iy < ny; iy++) if (got[iy] != null) foreach (var v in got[iy]) { if (!ids.TryGetValue(v.Item3, out byte c)) ids[v.Item3] = c = Tone(v.Item3); g.Set(v.Item1, iy, v.Item2, c); }
        }
        void Base(double wx, double z0, double z1)
        {
            int b = a["base"]; if (b == 0) return; double e = Max(2, tall * 0.05), hx = wx + e, a0 = z0 - e, a1 = z1 + e; byte st = g.C(0x86837e), s1 = g.C(0x9b9892), s2 = g.C(0x6d6b67); int h = Max(2, I(tall * 0.06)); if (b == 1) { g.Box(-I(hx), -h, I(a0), I(hx), 0, I(a1), st); g.Box(-I(hx) + 1, -1, I(a0) + 1, I(hx) - 1, 0, I(a1) - 1, s1); } else if (b == 2) { int H = Max(6, I(tall * 0.34)), o = Max(1, I(e * 0.5)); g.Box(-I(hx), -H, I(a0), I(hx), 0, I(a1), st); g.Box(-I(hx) - o, -h, I(a0) - o, I(hx) + o, 0, I(a1) + o, s1); g.Box(-I(hx) - o, -H - h, I(a0) - o, I(hx) + o, -H, I(a1) + o, s2); int m = Max(2, h); for (int q = 0; q < 4; q++) { var p = g.At(0, 0, I((a0 + a1) / 2), q); double w = q % 2 == 0 ? hx : (a1 - a0) / 2, d = q % 2 == 0 ? (a1 - a0) / 2 : hx; p.Box(-I(w) + m, -H + m, -I(d), I(w) - m, -h - m, -I(d) + 1, s2); } }
            else { byte gr = g.C(b == 3 ? 0x6f9a48 : 0x86837e), g1 = g.C(b == 3 ? 0x82ac55 : 0x9b9892), so = g.C(b == 3 ? 0x755a40 : 0x6d6b67); double cz = (a0 + a1) / 2, rx = hx * 1.12, rz = (a1 - a0) / 2 * 1.12, H = b == 3 ? Max(3, tall * 0.08) : Max(4, tall * 0.22); g.Fill(-rx - 2, -H, cz - rz - 2, rx + 2, 0, cz + rz + 2, (x, y, z) => { double q = Pow(Abs(x / rx), 2.6) + Pow(Abs((z - cz) / rz), 2.6), t = Atan2((z - cz) / rz, x / rx), k = 1 + 0.09 * Sin(t * 3 + seed) + 0.05 * Sin(t * 7) - (b == 3 ? 0 : -y / H < 0.3 ? 0.1 : 0) - (b == 3 ? -y / H * 0.35 : 0); return q > k ? 0 : y > -Max(1.2, H * 0.3) ? Noise(x / 6 + 40, z / 6 + 40, seed) > 0.6 ? g1 : gr : so; }); }
        }

        // ---- animals on four legs ----
        void Beast()
        {
            // body length, front leg, back leg, chest, belly, rump, leg, neck length, neck radius, neck angle, head
            double[][] T = {
                new[] { 17, 13, 13, 5.0, 4.6, 5.0, 1.75, 4.5, 3.5, 50, 5.3 }, new[] { 21, 17, 17, 6.3, 5.2, 5.6, 2.2, 7, 4.2, 55, 5.6 }, new[] { 25, 21, 21, 7.0, 5.6, 6.0, 2.3, 9, 5.2, 42, 6.0 }, new[] { 20, 14, 14, 5.0, 4.4, 4.8, 1.7, 6.5, 3.6, 48, 5.0 }, new[] { 14, 10, 10, 4.1, 3.7, 4.0, 1.35, 4.6, 2.8, 58, 4.4 }, new[] { 32, 19, 18, 11.5, 11.5, 11.5, 4.3, 9, 8.2, 26, 8.6 }, new[] { 32, 22, 22, 9.4, 7.6, 8.0, 3.2, 10, 6.4, 45, 7.8 }, new[] { 33, 21, 21, 9.0, 7.8, 8.2, 3.3, 9, 6.4, 34, 7.8 },
                new[] { 37, 34, 34, 11.4, 10.4, 11.2, 3.1, 24, 6.2, 52, 6.4 }, new[] { 29, 29, 29, 8.0, 7.2, 7.4, 2.0, 17, 4.0, 58, 5.0 }, new[] { 40, 28, 28, 16.5, 17.5, 15.5, 6.0, 9, 10.5, 20, 12.0 }, new[] { 27, 12, 12, 9.6, 10.0, 9.4, 2.5, 5, 7.6, 14, 7.2 }, new[] { 24, 16, 16, 9.0, 9.2, 9.0, 2.0, 8, 5.0, 46, 5.0 }, new[] { 38, 23, 23, 11.4, 12.2, 11.2, 3.1, 11, 7.0, 24, 6.8 }, new[] { 12, 6, 7, 4.8, 5.4, 6.4, 1.6, 3.4, 3.2, 52, 4.7 } };
            var t = T[kind]; double L = t[0], F0 = t[1], B0 = t[2], rc = t[3] * fat, rb = t[4] * fat, rr = t[5] * fat, rl = t[6] * Sqrt(fat), nl = t[7], rn = t[8] * Sqrt(fat), na = t[9] * PI / 180, rh = t[10]; bool cat = kind == 0 || kind == 6 || kind == 7, hoof = kind >= 8 && kind != 14 && kind != 10; if (pose == 0) pose = new[] { 3, 3, 1, 3, 3, 1, 1, 6, 1, 1, 2, 1, 1, 1, 3 }[kind]; if (pose == 5 && kind == 14) pose = 3; yaw = a["turn"] * 0.30; pitch = a["nod"] * 0.16;
            V hip, sho; double tilt = 0; switch (pose) { case 3: { double sy = F0 + rc * 0.42, hy = rr * 0.94; double dz = Sqrt(Max(L * L * 0.12, L * L - Sq(sy - hy))); hip = P(0, hy, dz * 0.62); sho = P(0, sy, -dz * 0.38); tilt = 0.18; break; } case 4: hip = P(0, rr * 0.94, L * 0.5); sho = P(0, rc * 1.0, -L * 0.5); break; case 5: { double an = kind == 8 ? 0.98 : 1.05; hip = P(0, B0 * 0.92 + rr * 0.3, L * 0.16); sho = hip + P(0, Sin(an) * L, -Cos(an) * L); tilt = -0.55; break; } case 6: { hip = P(0, B0 * 1.0 + rr * 0.6, L * 0.5); sho = P(0, B0 * 1.0 + rr * 0.6 + L * 0.34, -L * 0.44); tilt = -0.1; break; } default: hip = P(0, B0 + rr * 0.44, L * 0.5); sho = P(0, F0 + rc * 0.44, -L * 0.5); break; }
            double sag = kind == 5 || kind == 10 ? 0.8 : -0.2; V mid = Mix(hip, sho, 0.5) + P(0, pose == 4 || pose == 3 ? 0.4 : sag - (rc - rb) * 0.35, 0); double fl = kind == 9 || kind == 8 ? 0.84 : kind == 5 || kind == 10 || kind == 11 ? 0.98 : 0.88; Cap(hip, mid, rr, rb, Body, fl, 3); Cap(mid, sho, rb, rc, Body, fl, 3); if (kind == 5) Cap(Mix(mid, sho, 0.7) + P(0, 3, 0), sho + P(0, 3.4, 1), rb * 0.8, rc * 0.7, Body, 0.9, 4); if (kind == 13) Cap(mid + P(0, 2, 0), sho + P(0, 3.6, 0), 8 * fat, 7 * fat, Body, 0.7, 3); V chest = sho + P(0, -rc * 0.22, -rc * 0.35); Cap(sho, chest, rc * 0.9, rc * 0.80, pose == 3 && kind != 5 ? Belly : Body, fl, 3);

            Legs(hip, sho, F0, B0, rl, rr, rc, fl, hoof);
            // neck and head
            double ang = na - (pose == 3 ? tilt * 0.2 : 0) + (pose == 4 ? 0.10 : 0) + (pose == 5 ? 0.42 : 0) + a["nod"] * 0.13; V n0 = sho + P(0, rc * (kind == 8 || kind == 9 ? 0.42 : 0.34), -rc * 0.34), n1 = n0 + P(Sin(yaw) * nl * 0.25, Sin(ang) * nl, -Cos(ang) * nl); if (pose == 3 && kind < 5) n1 = n1 + P(0, 1.2, 0.6); Cap(sho + P(0, rc * 0.18, 0), n0, rc * 0.80, rn * 1.12, Neck, fl, 3); Cap(n0, n1, rn * 1.10, rn * 0.86, Neck, 0.86, 2.4); head = n1 + P(0, rh * hs * 0.30, -rh * hs * 0.30); pitch += pose == 5 ? 0.15 : 0; Face(rh, cat); if (a.On("collar")) { V c = Mix(n0, n1, 0.62), d = (n1 - n0) * (1 / Max(0.1, nl)); for (int i = 0; i < 48; i++) { double q = i * PI / 24; V side = P(1, 0, 0), up = P(0, d.z, -d.y); V p = c + side * (Cos(q) * rn * 0.86 * 1.12) + up * (Sin(q) * rn * 1.12); Dot(p, Max(0.55, rn * 0.17), 0xb0322c); } V m = c + P(0, 0, 0) + P(0, d.z, -d.y) * (rn * 1.3); Dot(m, rn * 0.24, 0xe0b040); }
            if (kind == 13 && pose < 3) { V ud = hip + P(0, -rr * 0.86, -rr * 0.75); Cap(ud, ud + P(0, -1.4, 0), 4.2, 3.6, Inner, 1.1, 1.6); foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) Cap(ud + P(s * 2.2, -3.4, q * 1.8), ud + P(s * 2.4, -6.0, q * 1.9), 0.9, 0.7, Inner, 1, 0.5); }
            Tails(hip, rr, L, t[8]); Coat(hip, sho, rh, cat, rc, F0);
        }
        void Paws(V p, double r, bool hoof, bool cat, double yaw0 = 0) { if (hoof) Cap(p + P(0, r * 0.75, 0), p + P(0, r * 0.42, -r * 0.34), r * 0.95, r * 1.10, Tip, 1, 0.8); else if (kind == 10) { Cap(p + P(0, r * 0.9, 0), p + P(0, r * 0.7, -r * 0.2), r * 1.02, r * 1.08, Leg, 1, 1); foreach (double q in new[] { -0.6, 0, 0.6 }) Dot(p + P(q * r, r * 0.32, -r * 1.04 + Abs(q) * r * 0.24), r * 0.27, 0xd9cfbd); } else { double w = kind == 5 ? 1.12 : 1.15; Cap(p + P(0, r * 0.80, 0), p + P(0, r * 0.66, -r * (kind == 14 ? 1.7 : 1.0)), r * w, r * w * 0.98, Paw, 1.05, 1); if (kind != 14 && r * u >= 0) foreach (double q in new[] { -0.55, 0.0, 0.55 }) if (kind == 5) Dot(p + P(q * r * 1.2, r * 0.42, -r * 2.05 + Abs(q) * r * 0.3), r * 0.17, 0xd8d0c0); } }
        void Legs(V hip, V sho, double F0, double B0, double rl, double rr, double rc, double fl, bool hoof)
        {
            bool cat = kind == 0 || kind == 6 || kind == 7; double fx = rc * fl * 0.62, bx = rr * fl * 0.60, th = rl * (kind == 8 || kind == 9 ? 2.3 : kind == 10 ? 1.25 : 1.9), lo = hoof ? 0.72 : 0.92; foreach (int s in new[] { -1, 1 })
            {
                double sw = pose == 2 ? s * 0.30 : 0; V S = P(s * fx, sho.y - rc * 0.10, sho.z + rc * 0.05), H = P(s * bx, hip.y - rr * 0.06, hip.z); switch (pose)
                {
                    case 3: { V paw = P(s * fx * 0.92, 0, sho.z - rc * 0.24); V el = P(s * fx * 1.02, S.y * 0.52, sho.z + rl * 0.5); Cap(S, el, th * 0.95, rl * 1.12, Leg, 0.9, 2); Cap(el, paw + P(0, rl, 0), rl * 1.12, rl * lo, Leg); Paws(paw, rl, hoof, cat); V kn = P(s * (bx + rr * 0.42), rr * 0.86, hip.z - rr * 1.02), ft = P(s * (bx + rr * 0.50), 0, hip.z - rr * 1.30 - rl); Cap(P(s * bx * 1.1, hip.y, hip.z), kn, rr * 0.86, rr * 0.60, Leg, 0.72, 2); Cap(kn, P(ft.x, rl * 0.9, ft.z + rr * 1.0), rl * 1.4, rl, Leg); Cap(P(ft.x, rl * 0.9, ft.z + rr * 1.1), P(ft.x, rl * 0.8, ft.z), rl, rl * 0.95, Paw); Paws(ft, rl, hoof, cat); break; }
                    case 4: { V el = P(s * fx * 1.05, rl * 1.2, sho.z + rc * 0.1), paw = P(s * fx * 0.95, 0, sho.z - F0 * 0.62 - rc * 0.3); Cap(S, el, th, rl * 1.15, Leg, 0.9, 2); Cap(el, paw + P(0, rl * 0.9, rl), rl * 1.15, rl * lo, Leg); Paws(paw, rl, hoof, cat); V kn = P(s * (bx + rr * 0.34), rr * 0.92, hip.z - rr * 0.95), ft = P(s * (bx + rr * 0.56), 0, hip.z - rr * 1.15 - rl); Cap(P(s * bx * 1.1, hip.y, hip.z), kn, rr * 0.82, rr * 0.55, Leg, 0.72, 2); Cap(P(ft.x, rl * 0.9, hip.z - rr * 0.2), P(ft.x, rl * 0.8, ft.z), rl, rl, Leg); Paws(ft, rl, hoof, cat); break; }
                    case 5: { double q = s > 0 ? 0.0 : 0.16; V el = S + P(s * 0.6, -F0 * (0.10 + q), -F0 * 0.40), wr = el + P(0, -F0 * 0.36, -F0 * (kind == 5 ? 0.18 : 0.02)); Cap(S, el, th, rl * 1.2, Leg, 0.9, 2); Cap(el, wr, rl * 1.2, rl * lo, Leg); Paws(wr + P(0, -rl * 1.4, 0), rl, hoof, cat); double fz = hip.z + rr * 0.10 + s * 1.6; V kn = P(s * bx * 1.15, hip.y * 0.56, hip.z - B0 * 0.20), ho = P(s * bx * 1.15, hip.y * 0.29, hip.z + B0 * 0.10), ft = P(s * bx * 1.15, 0, fz); Cap(H, kn, rr * 0.70, rl * 1.5, Leg, 0.76, 2); Cap(kn, ho, rl * 1.5, rl * 0.98, Leg); Cap(ho, ft + P(0, rl, 0), rl * 0.98, rl * lo, Leg); Paws(ft, rl, hoof, cat); break; }
                    case 6: { double q = s > 0 ? 0.10 : -0.04; V el = S + P(s * 0.4, -F0 * (0.22 - q), -F0 * 0.42), wr = el + P(0, F0 * 0.02 - (hoof ? F0 * 0.2 : 0), -F0 * (hoof ? 0.16 : 0.46)); Cap(S, el, th, rl * 1.2, Leg, 0.9, 2); Cap(el, wr, rl * 1.2, rl * lo, Leg); Paws(wr + P(0, -rl * 0.8, -rl * 0.6), rl, hoof, cat); V kn = H + P(s * 0.6, -B0 * (0.34 + q), B0 * 0.10), ho = kn + P(0, -B0 * 0.10, B0 * 0.40), ft = ho + P(0, -B0 * 0.30, B0 * 0.16); Cap(H, kn, rr * 0.74, rl * 1.5, Leg, 0.76, 2); Cap(kn, ho, rl * 1.5, rl * 0.98, Leg); Cap(ho, ft, rl * 0.98, rl * lo, Leg); Paws(ft + P(0, -rl * 0.9, 0), rl, hoof, cat); break; }
                    default:
                        {
                            double ff = -Sin(sw) * F0 * 0.8, bf = Sin(sw) * B0 * 0.8; V el = P(s * fx * 1.02, S.y * 0.56, S.z + rl * 0.55 + ff * 0.36), paw = P(s * fx * 0.98, 0, S.z + ff); Cap(S, el, th, rl * 1.2, Leg, 0.9, 2.4); Cap(el, paw + P(0, rl * 1.0, 0), rl * 1.18, rl * lo, Leg); if (hoof && kind != 11) Cap(P(paw.x, S.y * 0.30, S.z + ff * 0.72), P(paw.x, S.y * 0.27, S.z + ff * 0.74), rl * 1.02, rl * 1.0, Leg); Paws(paw, rl, hoof, cat); if (kind == 10) { Cap(H, P(H.x, rl, H.z + bf), rl * 1.4, rl * 1.04, Leg, 1, 2.4); Paws(P(H.x, 0, H.z + bf), rl, hoof, cat); break; }
                            V kn = P(s * bx * 1.08, H.y * 0.60, H.z - B0 * 0.12 + bf * 0.45), ho = P(s * bx * 1.04, H.y * 0.32, H.z + B0 * 0.12 + bf * 0.75), ft = P(s * bx * 1.04, 0, H.z + B0 * 0.05 + bf); Cap(H, kn, rr * 0.76, rl * 1.5, Leg, 0.76, 2.4); Cap(kn, ho, rl * 1.45, rl * 0.96, Leg); Cap(ho, ft + P(0, rl, 0), rl * 0.96, rl * lo, Leg); Paws(ft, rl, hoof, cat); break;
                        }
                }
            }
        }
        void Tails(V hip, double rr, double L, double rn)
        {
            V o = hip + P(0, pose == 3 || pose == 4 ? -rr * 0.35 : rr * 0.45, rr * 0.80); void Curve(double r0, double r1, int part, params double[] v) { V p = o; int n = v.Length / 3; for (int i = 0; i < n; i++) { V q = o + P(v[i * 3], v[i * 3 + 1], v[i * 3 + 2]); q.y = Max(q.y, r1 + 0.2); double a0 = r0 + (r1 - r0) * i / n, a1 = r0 + (r1 - r0) * (i + 1) / n; Cap(p, q, a0, a1, i == n - 1 ? part : Tail, 1, 1.2); p = q; } } bool low = pose == 3 || pose == 4; switch (kind)
            {
                case 0: if (low) Curve(1.5, 1.2, Tip, 2, -1.6, 2.4, 6.4, -2.6, 1.6, 8.6, -3, -3, 9.2, -3, -8, 8.4, -2.6, -12); else Curve(1.4, 1.2, Tip, 0, 2.6, 3.4, 0, 7, 5, 0, 12, 4.6, 0.6, 16, 3.2, 0.8, 18.6, 0.8); break;
                case 1: Curve(1.9, 1.5, Tip, 0, 3, 1.6, 0, 6.4, 0.6, 0.6, 7.8, -2.2, 1.4, 6.2, -4.6); break;
                case 2: if (low) { Curve(2.3, 2.4, Tail, 2, -2, 3, 6, -3, 4, 10, -3, 2); Curve(2.5, 1.2, Tip, 2, -2, 3, 8, -3, 3.4, 14, -3, -2); } else { Curve(2.0, 2.9, Tail, 0, -2.4, 3, 0, -7, 4.4); Curve(2.9, 0.9, Tip, 0, -4, 3.4, 0, -10, 5, 0, -14.6, 4.4); } break;
                case 3: if (low) { Curve(2.0, 3.0, Tail, 3, -1.4, 2.4, 8, -1.6, 0.4); Curve(3.0, 1.0, Tip, 6, -1.4, 1.6, 9.6, -1.6, -4, 9.4, -1.6, -10); } else { Curve(1.8, 3.1, Tail, 0, -0.6, 4, 0, -2, 9); Curve(3.1, 0.9, Tip, 0, -1.6, 7, 0, -2.6, 12.6, 0, -1.6, 17); } break;
                case 4: if (low) { Curve(1.5, 2.3, Tail, 2.4, -1, 2, 6.4, -1.2, 0); Curve(2.3, 0.9, Tip, 5, -1.2, 1, 7.4, -1.2, -3.4, 7, -1.2, -7.6); } else { Curve(1.4, 2.3, Tail, 0, -0.4, 3, 0, -1.4, 7); Curve(2.3, 0.8, Tip, 0, -1.2, 5.6, 0, -1.6, 9.6, 0, -0.8, 12.6); } break;
                case 5: Cap(o, o + P(0, -0.6, 1.8), 2.2, 1.8, Tail); break;
                case 6: case 7: if (low) { Curve(1.7, 1.4, Tail, 4, -2, 4, 10, -3, 2, 13, -3, -5, 12, -3, -12); if (kind == 6) Cap(o + P(12, -4 + 1, -12), o + P(11, -4 + 1, -15), 2.0, 1.6, Mane); } else { Curve(1.7, 1.3, Tail, 0, -3, 4, 0, -9, 6.4, 0, -14, 9, 0, -15.6, 13, 0, -13.4, 16); if (kind == 6) Cap(o + P(0, -13.4, 16), o + P(0, -10.8, 18), 2.0, 1.4, Mane); } break;
                case 8: { double k = pose == 5 ? 1.0 : 1.0; Curve(2.2, 3.3, Mane, 0, 1.4, 3, 0, -4, 6.6 * k, 0, -13, 7.4 * k); Cap(o + P(0, -12, 7.4), o + P(0, -24, 6.4), 3.3, 1.4, Mane, 0.8); break; }
                case 9: Cap(o + P(0, 0.4, -0.4), o + P(0, -1.6, 2.4), 1.7, 1.1, Tip); break;
                case 10: Curve(1.4, 0.9, Tail, 0, -6, 2.6, 0, -13, 2.8); Cap(o + P(0, -13, 2.8), o + P(0, -16, 2.8), 1.4, 1.0, Mane); break;
                case 11: { V p = o + P(0, 1.4, -0.6); for (int i = 1; i <= 14; i++) { double q = i * 0.75; V v = o + P(Sin(q) * 1.6, 1.4 + Cos(q) * 1.6 - 1.6, i * 0.32); Cap(p, v, 0.7, 0.6, Tail, 1, 0.4); p = v; } break; }
                case 12: Cap(o, o + P(0, -3.4, 1.6), 1.9, 1.5, Tail); break;
                case 13: Curve(1.1, 0.8, Tail, 0, -3, 2, 0, -10, 2.6, 0, -16, 2.2); Cap(o + P(0, -15.4, 2.2), o + P(0, -19.4, 2.0), 1.7, 1.2, Mane); break;
                case 14: Cap(o + P(0, 1, 0.2), o + P(0, 1.4, 0.9), 2.4, 2.4, Tip); break;
            }
        }
        void Face(double r, bool cat)
        {
            int nose = 0x2a2326, pink = 0xd98a8c; switch (kind)
            {
                case 0: HCap(0, 0, -0.6, 0, 0.2, 0.8, r, r * 0.93, Head, 1.4, 1.04); HBoth(1.2, -1.7, 3.6, 1.4, -1.9, 4.1, 1.65, 1.5, Snout, 1); HCap(0, -2.9, 3, 0, -2.9, 3.6, 1.4, 1.2, Snout); HBoth(3.1, 3.0, -0.4, 4.0, 7.0, -0.8, 1.9, 0.35, Ear, 0.8, 1.0); HBoth(3.0, 3.4, 0.6, 3.8, 5.6, 0.3, 1.0, 0.3, Inner, 0.1); Dot(H(0, -0.9, 5.4), 0.62, pink); Eyes(2.2, 0.9, 4.2, 1.15, coat == 2 ? 0xe2b13a : coat == 4 ? 0x5fa6d8 : 0x9bc24a); break;
                case 1: case 2: { double s = kind == 1 ? 5.4 : 7.0; HCap(0, 0, -1, 0, 0.2, 1, r, r * 0.86, Head, 1.6); HCap(0, -1.2, 3, 0, -1.7, 3 + s, r * 0.52, r * 0.36, Snout, 1.6); HCap(0, -2.8, 2.6, 0, -3.1, 2 + s, r * 0.36, r * 0.26, Belly, 1.2); if (kind == 1 && coat % 2 == 1) HBoth(3.9, 3.2, -0.8, 6.2, -2.6, -0.2, 2.0, 1.7, Ear, 0.7, 0.6); else { HBoth(3.0, 3.6, -1.0, 3.9, 8.2, -1.2, 1.9, 0.4, Ear, 0.8); HBoth(2.9, 4.2, 0, 3.7, 6.6, -0.2, 1.0, 0.3, Inner, 0.1); } Dot(H(0, -1.0, 3 + s + r * 0.30), 1.1, nose); Eyes(2.3, 1.2, 3.9, 0.95, kind == 1 ? 0x5a3420 : 0xe0a830); if (kind == 1) { Dot(H(0, -3.9, 2 + s), 0.95, 0xd9707a); Dot(H(0, -4.9, 2.2 + s), 0.9, 0xd9707a); } if (kind == 2) HBoth(3.4, -1.6, -0.6, 4.6, -4.0, -1.6, 2.4, 1.2, Belly, 1.2); break; }
                case 3: case 4: { bool f = kind == 4; HCap(0, 0, -0.8, 0, 0, 0.8, r, r * 0.84, Head, 1.4, 1.06); HCap(0, -1.2, 2.4, 0, -1.7, f ? 5.8 : 8.4, r * 0.50, r * 0.23, Snout, 1.4); HCap(0, -2.4, 2, 0, -2.5, f ? 4.8 : 7, r * 0.34, r * 0.17, Belly, 1); HBoth(2.8, -1.4, 0.4, 3.6, -2.4, 0.2, 2.2, 1.4, Belly, 1.2); double e = f ? 11.0 : 8.4, w = f ? 2.5 : 2.0; HBoth(2.8, 2.8, -0.8, f ? 6.0 : 4.2, e, -1.0, w, 0.35, Ear, 0.8); HBoth(2.8, 3.4, 0.2, f ? 5.4 : 3.9, e * 0.80, -0.1, w * 0.56, 0.3, Inner, 0.1); Dot(H(0, -1.4, (f ? 5.8 : 8.4) + r * 0.2), 0.75, nose); Eyes(2.0, 0.9, f ? 3.5 : 3.7, 0.85, f ? 0x3a2418 : 0xd59a36); break; }
                case 5: HCap(0, 0, -1, 0, 0, 1.4, r, r * 0.86, Head, 2.4, 1.02); HCap(0, -2.0, 4, 0, -2.6, 11, r * 0.50, r * 0.40, Snout, 2); HCap(0, -4.2, 4, 0, -4.6, 9.4, r * 0.38, r * 0.26, Snout, 1.4); HBoth(5.4, 6.0, -0.6, 6.0, 7.2, -0.6, 2.5, 2.2, Ear, 0.8); HBoth(5.6, 6.4, 1.2, 5.8, 7.0, 1.2, 1.3, 1.1, Inner, 0.1); Dot(H(0, -1.0, 14), 1.7, nose); Eyes(3.3, 1.5, 6.4, 0.95, 0x3a2418); break;
                case 6: case 7: HCap(0, 0, -1, 0, 0, 1.4, r, r * 0.88, Head, 2, 1.0); HCap(0, -0.6, 4, 0, -1.4, 8.2, r * 0.44, r * 0.34, Snout, 2); HBoth(1.7, -2.6, 7.4, 1.9, -2.8, 8.2, 2.5, 2.3, Belly, 1.4); HCap(0, -4.8, 5, 0, -5.0, 7.4, 2.3, 1.9, Belly, 1.2); HBoth(5.0, 5.4, -1.0, 5.8, 7.2, -1.2, 2.2, 1.7, Ear, 0.8); HBoth(5.1, 5.8, 0.6, 5.6, 6.8, 0.4, 1.1, 0.9, Inner, 0.1); Dot(H(0, -0.3, 10.4), 1.25, kind == 6 ? 0x5a3430 : 0xc97a78); Eyes(3.0, 1.9, 6.4, 1.1, 0xe2b23c); if (kind == 6) { for (int i = 0; i < 15; i++) { double q = i * 2 * PI / 15; HCap(Cos(q) * 5, Sin(q) * 5.6 - 0.4, -3.0, Cos(q) * 10.2, Sin(q) * 10.4 - 1.2, -4.0, 3.2, 2.4, Mane, 1.2); } for (int i = 0; i < 12; i++) { double q = i * 2 * PI / 12 + 0.2; HCap(Cos(q) * 6, Sin(q) * 5.4 - 2, -5, Cos(q) * 10.4, Sin(q) * 9.4 - 5, -7.4, 3.8, 2.4, Mane, 1.6); } HCap(0, -6, -2, 0, -15, -1, 5, 2.6, Mane, 2); } break;
                case 8: HCap(0, 0.6, -1.4, 0, -0.6, 2, r, r * 0.94, Head, 2, 0.80); HCap(0, -1.0, 3, 0, -8.0, 14, r * 0.78, r * 0.58, Snout, 2, 0.74); HCap(0, -8.0, 13, 0, -9.4, 15.4, r * 0.58, r * 0.52, Tip, 1.4, 0.78); HBoth(2.4, 5.0, -1.6, 3.0, 9.6, -1.0, 1.4, 0.35, Ear, 0.8); foreach (int s in new[] { -1, 1 }) Dot(H(s * 1.9, -7.6, 17.8), 0.7, 0x1f1a1c); Eyes(3.9, 0.4, 3.6, 1.05, 0x33211a); for (int i = 0; i < 9; i++) { double q = i / 8.0; V b = Mix(H(0, 6, -1.0), H(0, 5, -1) + P(0, -21, 17), q) + P(0, 1.8 * Sin(q * PI), 0); Cap(b, b + P(i % 2 == 0 ? 1.0 : -1.0, -4.6, 1.4), 2.0, 1.2, Mane, 0.8, 1); } HCap(0, 6.4, 0, 0.6, 1.8, 4.8, 1.7, 1.0, Mane, 0.8); break;
                case 9: HCap(0, 0.4, -1.0, 0, -0.4, 1.4, r, r * 0.88, Head, 1.6, 0.86); HCap(0, -0.8, 2, 0, -4.2, 8.6, r * 0.70, r * 0.44, Snout, 1.6, 0.82); HBoth(3.0, 2.6, -1.8, 7.6, 5.2, -2.6, 1.5, 0.5, Ear, 0.8); HBoth(3.6, 3.0, -1.0, 6.4, 4.6, -1.7, 0.8, 0.3, Inner, 0.1); Dot(H(0, -3.4, 10.6), 1.1, nose); Eyes(3.5, 0.4, 2.8, 0.95, 0x2a1a14); if (coat != 3) foreach (int s in new[] { -1, 1 }) { double[] b = { 1.6, 4, -1.4, 4.4, 9, -4.4, 9.6, 14, -5.4, 12, 20, -3.4, 11.4, 26, -0.4 }; for (int i = 0; i + 5 < b.Length; i += 3) HCap(s * b[i], b[i + 1], b[i + 2], s * b[i + 3], b[i + 4], b[i + 5], 1.15 - i * 0.05, 1.05 - i * 0.055, Horn, 0.5); HCap(s * 2.6, 6.4, -2.4, s * 3.6, 10, 2.8, 0.9, 0.45, Horn, 0.4); HCap(s * 8.4, 13, -5.2, s * 7.4, 19, -2.0, 0.85, 0.45, Horn, 0.4); HCap(s * 11.6, 18.6, -4, s * 16, 23, -3.4, 0.8, 0.45, Horn, 0.4); } break;
                case 10: HCap(0, 1, -2, 0, 0, 2.4, r, r * 0.88, Head, 3, 0.92); HCap(0, 7.4, 0, 0, 8.0, 1, r * 0.5, r * 0.45, Head, 3, 1.3); double[] tr = { 0, -2, 9, 0, -9, 14, 0, -18, 15, 0, -26, 14.4, 0, -31, 17, 0, -31, 21 }; if (a["nod"] > 0) tr = new[] { 0, -2, 9.0, 0, -7, 15, 0, -6, 21, 0, 1, 25, 0, 8, 25.4, 0, 13, 22 }; for (int i = 0; i + 5 < tr.Length; i += 3) HCap(tr[i], tr[i + 1], tr[i + 2], tr[i + 3], tr[i + 4], tr[i + 5], 4.6 - i * 0.18, 4.1 - i * 0.18, Snout, 1.4); foreach (int s in new[] { -1, 1 }) { HCap(s * 5, -6, 8, s * 6.6, -13, 15, 1.6, 1.3, Horn, 0.6); HCap(s * 6.6, -13, 15, s * 6.4, -14, 22, 1.3, 0.6, Horn, 0.3); for (int i = 0; i < 7; i++) { double q = i / 6.0; HCap(s * 9, 5 - q * 3, -3, s * (17 + 3.4 * Sin(q * PI)), 9 - q * 25, -6.5, 1.9, 1.5, Ear, 2.2); } } Eyes(8.2, 1.6, 6.8, 1.05, 0x2a1d18); break;
                case 11: HCap(0, 0, -1, 0, -0.6, 2, r, r * 0.90, Head, 2.4); HCap(0, -1.4, 4, 0, -2.2, 9.6, r * 0.58, r * 0.46, Snout, 1.6); Dot(H(0, -2.2, 11), 3.0, 0xd98580); foreach (int s in new[] { -1, 1 }) Dot(H(s * 1.1, -2.1, 13.4), 0.62, 0x6d3633); HBoth(3.8, 4.8, 0, 6.2, 6.6, 4.4, 2.1, 0.6, Ear, 0.8, 1.1); Eyes(3.7, 1.0, 5.0, 0.8, 0x2a1d18); break;
                case 12: HCap(0, 0, -0.6, 0, -0.4, 1.4, r, r * 0.88, Head, 1.4, 0.88); HCap(0, -1.4, 2.6, 0, -4.2, 7.4, r * 0.66, r * 0.48, Snout, 1.4, 0.84); HBoth(3.4, 0.6, -0.8, 7.6, -1.2, -0.6, 1.4, 0.8, Ear, 0.6); Dot(H(0, -3.6, 9.4), 0.95, 0x5a3f3a); Eyes(3.6, 0.6, 2.8, 0.85, 0xd3a63c); foreach (int s in new[] { -1, 1 }) { V p = H(s * 2.6, 3.4, -1.4); for (int i = 1; i <= 26; i++) { double q = i / 26.0 * 5.4 + 0.5, w = 6.2 - i * 0.12; V v = H(s * (4.4 + i * 0.13), 0.4 + Cos(q - 0.6) * w * 0.80, -4.4 - Sin(q - 0.6) * -w * -0.78 + 0.6); double rr = 2.0 - i * 0.052; Cap(p, v, rr, rr, i % 3 == 0 ? Inner : Horn, 1, 0.5); p = v; } } HCap(0, 3.8, -1.4, 0, 4.4, 0.6, 2.8, 2.0, Mane, 1); break;
                case 13: HCap(0, 0.4, -1, 0, -0.8, 2.4, r, r * 0.90, Head, 2, 0.92); HCap(0, -1.8, 4, 0, -6.0, 10.4, r * 0.74, r * 0.62, Snout, 2, 0.90); HCap(0, -6.0, 10.4, 0, -7.0, 12.2, r * 0.62, r * 0.56, Tip, 1.4, 1.04); foreach (int s in new[] { -1, 1 }) { Dot(H(s * 2.2, -5.6, 15.4), 0.8, 0x3a2624); HCap(s * 3.4, 5.4, -1, s * 8.4, 7.0, -0.6, 1.5, 1.2, Horn, 0.6); HCap(s * 8.4, 7.0, -0.6, s * 10.4, 11.4, 1.0, 1.2, 0.5, Horn, 0.3); } HBoth(5.0, 3.0, -2.4, 11, 1.6, -3, 1.9, 0.9, Ear, 0.8); Eyes(5.0, 0.8, 4.2, 1.0, 0x2a1d18); break;
                default: HCap(0, 0, -0.8, 0, -0.2, 1.4, r, r * 0.86, Head, 1.4, 0.94); HBoth(1.1, -1.7, 3.4, 1.2, -1.9, 3.9, 1.7, 1.5, Snout, 1); HBoth(1.8, 3.2, -1.8, 2.7, 13.0, -3.6, 1.5, 1.0, Ear, 0.8, 1.0); HBoth(1.9, 4.6, -0.9, 2.6, 12.0, -2.7, 0.8, 0.55, Inner, 0.1); Dot(H(0, -0.8, 5.3), 0.62, 0xd98a8c); Eyes(3.3, 0.8, 2.8, 1.05, 0x3a2018); break;
            }
        }
        // colours of the coats
        void Coat(V hip, V sho, double rh, bool cat, double rc, double F0)
        {
            int[][] C = {
                new[] { 0xc07a3c, 0xa1612b, 0xf0e4d0 }, new[] { 0x9a8a76, 0x5f5346, 0xe3d8c6 }, new[] { 0x2d2b30, 0x222126, 0xf0ece4 }, new[] { 0xe8dcc6, 0x5c4437, 0xf2ead9 }, new[] { 0xf0ebe2, 0xc9823f, 0xf6f2ea } }; int[] c = { 0, 0, 0 }; double L = Max(1, (hip - sho).Len); int Lt(int rgb) => Blend(rgb, 0xffffff, 0.35); double lo = 0; foreach (var q in all) lo = Min(lo, Min(q.a.y - q.ra, q.b.y - q.rb)); double Along(V p) => ((p.z - sho.z) * (hip.z - sho.z) + (p.y + lo - sho.y) * (hip.y - sho.y)) / (L * L); double Under(V p) { double t = Clamp(Along(p), 0, 1); V m = Mix(sho, hip, t); return (p.y + lo - m.y) / rc; } int pink = 0xd9a094, dark = 0x2c2629;
            double Band(V p, double n) { double t = Along(p); return Frac(t * n + 0.10 * Sin(p.y * 0.8 / Max(0.5, rc / 6)) + Abs(p.x) / rc * 0.22); }
            switch (kind)
            {
                case 0: c = C[coat]; skin = (part, p, t) => { if (part == Inner) return pink; if (coat == 3) return part == Ear || part == Paw || part == Tail || part == Tip || part == Snout || part == Leg && t > 0.6 && p.y < F0 * 0.6 ? c[1] : c[0]; if (coat == 2) return part == Paw || part == Snout || part == Belly || part == Tip || part == Neck && p.z < sho.z - rc * 0.5 ? c[2] : c[0]; if (coat == 4) { double n = Noise(p.x / 5 + 30, p.y / 5 + p.z / 6 + 30, seed); return part == Snout || part == Belly || part == Paw ? c[0] : n > 0.66 ? c[1] : n < 0.24 ? 0x35302f : c[0]; } if (part == Snout || part == Belly || part == Paw) return c[2]; if (part == Body || part == Leg && t < 0.5) return Band(p, 6) < 0.36 && Under(p) > -0.45 ? c[1] : c[0]; if (part == Tail || part == Tip) return Frac(t * 1.0 + 0.2) < 0.42 || part == Tip ? c[1] : c[0]; if (part == Head) return Abs(p.x - head.x) < rh * 0.62 && p.y + lo > head.y + rh * 0.42 && Frac(Abs(p.x - head.x) / (rh * 0.42) + 0.12) < 0.42 ? c[1] : c[0]; if (part == Leg) return Frac(p.y / 3.6) < 0.32 ? c[1] : c[0]; return c[0]; }; break;
                case 1: c = new[] { new[] { 0xd9a45c, 0xb97f3c, 0xf2e6cc }, new[] { 0xcf7f3c, 0xa85f28, 0xf3e8d6 }, new[] { 0x35302f, 0xa9682f, 0xe9d9bd }, new[] { 0x8d8f96, 0x54565d, 0xf0eee9 }, new[] { 0xf1ece2, 0x5a3d2a, 0xf6f2ea } }[coat]; skin = (part, p, t) => { if (part == Inner) return pink; if (coat == 4) { double n = Noise(p.x / 6 + 30, p.y / 6 + p.z / 7 + 30, seed); return part == Ear || part == Head && p.x > head.x + 1 ? c[1] : n > 0.70 && part != Snout ? c[1] : c[0]; } if (part == Ear) return c[1]; if (part == Belly || part == Paw || part == Tip) return coat == 2 ? c[1] : c[2]; if (part == Snout) return coat == 0 ? c[0] : coat == 2 ? c[1] : c[2]; if (coat == 2 && part == Leg && p.y < F0 * 0.42) return c[1]; if (part == Neck && p.z < sho.z - rc * 0.8 && coat != 0) return coat == 2 ? c[1] : c[2]; return part == Body && Under(p) < -0.6 ? c[2] : c[0]; }; break;
                case 2: c = new[] { new[] { 0x8c8b8b, 0x5f5e62, 0xdad6cf }, new[] { 0xe6e4df, 0xbdbab4, 0xf4f2ee }, new[] { 0x38373c, 0x28272b, 0x5b5a60 }, new[] { 0x9c7750, 0x6a4e34, 0xe0cfb4 }, new[] { 0x6f7884, 0x474d57, 0xcfd5db } }[coat]; skin = (part, p, t) => { if (part == Inner) return c[2]; if (part == Belly || part == Paw || part == Snout && p.y + lo < H(0, -0.6, 8).y) return c[2]; if (part == Tip) return t > 0.5 ? c[1] : c[0]; if (part == Ear) return c[1]; if (part == Leg) return p.y < F0 * 0.30 ? c[2] : c[0]; if (part == Body || part == Neck || part == Tail) { double q = Under(p); return part == Body && q > 0.55 || part == Neck && p.z > sho.z - rc * 0.3 && p.y + lo > sho.y + rc * 0.6 ? c[1] : q < -0.5 || part == Neck && p.z < sho.z - rc * 1.05 ? c[2] : c[0]; } return part == Head && p.y + lo > head.y + rh * 0.66 ? c[1] : c[0]; }; break;
                case 3: case 4: c = kind == 3 ? new[] { new[] { 0xd0692a, 0x2f2624, 0xf3e9da }, new[] { 0xeceae6, 0xb9b6b0, 0xfaf9f6 }, new[] { 0x3a383e, 0x232126, 0xe8e4dc }, new[] { 0xa0542a, 0x3a2620, 0xe9d3b4 }, new[] { 0x8a8d92, 0x3a3b40, 0xeceae4 } }[coat] : new[] { new[] { 0xe6c48e, 0xb98f5a, 0xf7ecd7 }, new[] { 0xd9a86a, 0x9a6d3e, 0xf3e2c4 }, new[] { 0xf1e3c8, 0xcaa877, 0xfaf4e6 }, new[] { 0xc9b69c, 0x8f7a60, 0xefe6d6 }, new[] { 0xe8b27a, 0xa86f3f, 0xf8ead2 } }[coat]; skin = (part, p, t) => { if (part == Inner) return kind == 4 ? 0xf0d3bd : c[2]; if (part == Belly) return c[2]; if (part == Tip) return t > 0.35 ? kind == 3 ? c[2] : c[1] : c[0]; if (part == Ear) return kind == 3 && t > 0.45 ? c[1] : c[0]; if (part == Paw || part == Leg && p.y < F0 * 0.36) return kind == 3 ? c[1] : c[2]; if (part == Neck && p.z < sho.z - rc * 0.55 || part == Body && Under(p) < -0.55) return c[2]; if (part == Snout && p.y + lo < head.y - rh * 0.34) return c[2]; return c[0]; }; break;
                case 5: c = new[] { new[] { 0x7a5233, 0x5c3c25, 0xa98055 }, new[] { 0xefebe0, 0xd2ccbd, 0xf7f5ee }, new[] { 0xf0ede6, 0x2a292d, 0xf0ede6 }, new[] { 0x36312f, 0x272322, 0xb08a5c }, new[] { 0xa5764a, 0x7d5632, 0xcaa377 } }[coat]; skin = (part, p, t) => { if (part == Inner) return c[2]; if (coat == 2) { if (part == Ear || part == Leg || part == Paw) return c[1]; double q = Along(p); if ((part == Body || part == Neck) && q < 0.24 && q > -0.22) return c[1]; if (part == Head) foreach (int s in new[] { -1, 1 }) { V e = H(s * 3.5, 1.2, 6.0); if ((P(p.x, p.y + lo, p.z) - e).Len < 2.9 * hs) return c[1]; } return c[0]; } if (part == Snout) return c[2]; if (part == Paw || part == Leg && p.y < F0 * 0.4) return c[1]; return coat == 3 && part == Body && Along(p) < -0.05 && Under(p) < 0.2 && p.z < sho.z ? c[2] : c[0]; }; break;
                case 6: c = new[] { new[] { 0xcf9d5c, 0x7d4a26, 0xead2a4 }, new[] { 0xefe6d2, 0xd3bf98, 0xf8f3e6 }, new[] { 0xb98148, 0x33261f, 0xdcbd8e }, new[] { 0xd8b274, 0xa9652c, 0xf0dcb4 }, new[] { 0x9c8f80, 0x5c5148, 0xcfc5b6 } }[coat]; skin = (part, p, t) => part == Mane ? t > 0.6 || Noise(p.x / 2.6 + 30, p.y / 4 + p.z / 3 + 30, seed) > 0.52 ? c[1] : Blend(c[1], c[0], 0.35) : part == Inner || part == Belly || part == Body && Under(p) < -0.6 ? c[2] : c[0]; break;
                case 7: c = new[] { new[] { 0xdc8434, 0x2a2323, 0xf5ecdc }, new[] { 0xf1efe9, 0x4a4648, 0xfbfaf6 }, new[] { 0xe9b45a, 0x7a4a24, 0xf9eed4 }, new[] { 0x3b3a42, 0x1f1e23, 0x6a6872 }, new[] { 0xc9702c, 0x2a2323, 0xefdfc6 } }[coat]; skin = (part, p, t) => { if (part == Inner || part == Belly) return c[2]; if (part == Body) { double q = Under(p); if (q < -0.6) return c[2]; double b = Frac(Along(p) * 6.4 + 0.12 * Sin(p.y * 0.55 + 2 * Sin(p.z * 0.4)) + 0.05 * Sin(p.y * 1.7)); return b < 0.34 - Max(0, -q) * 0.24 ? c[1] : c[0]; } if (part == Neck) return p.z < sho.z - rc * 0.9 && p.y + lo < sho.y ? c[2] : Frac((p.y + p.z) * 0.13 + 0.1 * Sin(p.x)) < 0.28 ? c[1] : c[0]; if (part == Leg) return Frac(p.y / (rc * 0.62) + 0.16 * Sin(p.z * 0.7)) < 0.28 ? c[1] : c[0]; if (part == Tail) return Frac(t * 2.0 + 0.2) < 0.4 ? c[1] : c[0]; if (part == Paw) return c[2]; if (part == Ear) return c[1]; if (part == Head) { double ex = Abs(p.x - head.x), ey = p.y + lo - head.y; if (ey > rh * 0.35 && Frac(ey / (rh * 0.30)) < 0.42 && ex < rh * 0.66 && ex > rh * 0.10) return c[1]; if (ex > rh * 0.60) return Frac(ey / (rh * 0.44) + 0.2) < 0.40 ? c[1] : ey < 0 ? c[2] : c[0]; } return c[0]; }; break;
                case 8: c = new[] { new[] { 0x8a5230, 0x2c2320, 0xefe6d8 }, new[] { 0xeae6de, 0xcfc7ba, 0xf6f4ef }, new[] { 0x2f2b2d, 0x1f1c1e, 0xe9e3d8 }, new[] { 0xc79a5c, 0xefe2c4, 0xf4ead6 }, new[] { 0x9c9ea4, 0x54565d, 0xe4e3e0 } }[coat]; skin = (part, p, t) => { if (part == Mane) return Noise(p.x / 2 + 30, p.y / 3 + p.z / 2.4 + 30, seed) > 0.56 ? Blend(c[1], c[0], 0.3) : c[1]; if (part == Tip) return p.y < 6 ? 0x3a3030 : coat == 1 ? 0xc9b9ad : c[1]; if (part == Leg && p.y < F0 * 0.30) return coat == 0 || coat == 3 ? c[2] : c[1]; if (coat == 4 && part == Body && Noise(p.x / 4 + 30, p.y / 4 + p.z / 4 + 30, seed) > 0.64) return c[2]; if (part == Snout || part == Head) return Abs(p.x - head.x) < 1.3 * hs && p.y + lo > head.y - rh * 2 && coat != 1 && coat != 4 ? c[2] : c[0]; return c[0]; }; break;
                case 9: c = new[] { new[] { 0xa5703f, 0x6d4526, 0xeedfc4 }, new[] { 0x8c6a4c, 0x573f2c, 0xe3d6c2 }, new[] { 0xb9763c, 0x7c4a22, 0xf4e8d0 }, new[] { 0xece8df, 0xc6bfb0, 0xfaf8f3 }, new[] { 0x6d5a4c, 0x42362e, 0xcfc3b4 } }[coat]; skin = (part, p, t) => { if (part == Horn) return Blend(0xcdb58c, 0x8f7450, 1 - Floor(t * 3) * 0.25); if (part == Inner) return c[2]; if (part == Tip) return p.y < 5 ? 0x33292a : c[2]; if (part == Body) { double q = Under(p); if (q < -0.58) return c[2]; return coat == 2 && q > -0.2 && Hash((int)Floor(p.z / 2.6), (int)Floor((p.y + (int)Floor(p.z / 2.6) % 2 * 1.3) / 2.6), seed) > 0.60 && Frac(p.z / 2.6) < 0.55 && Frac((p.y + (int)Floor(p.z / 2.6) % 2 * 1.3) / 2.6) < 0.55 ? c[2] : q > 0.8 ? c[1] : c[0]; } if (part == Neck) return p.z < sho.z - rc * 0.6 && p.y + lo < sho.y + rc * 1.2 ? c[2] : c[0]; if (part == Snout) return t > 0.7 ? c[2] : c[0]; if (part == Leg && p.y < F0 * 0.34) return c[1]; return c[0]; }; break;
                case 10: c = new[] { new[] { 0x8b8a8d, 0x6e6d71, 0xd7a79c }, new[] { 0xa08f80, 0x7d6f62, 0xddb0a0 }, new[] { 0xdedad2, 0xbdb7ac, 0xe8b9ad }, new[] { 0x5f5e64, 0x47464b, 0xb88f88 }, new[] { 0x9a7f68, 0x77604c, 0xd9ab98 } }[coat]; skin = (part, p, t) => part == Horn ? 0xeee6d0 : part == Mane ? c[1] : part == Ear ? p.z < head.z + 5 && t > 0.2 ? Blend(c[0], c[2], 0.35) : c[0] : part == Snout ? Frac(p.y / 2.6 + p.z / 5) < 0.22 ? c[1] : c[0] : part == Leg && p.y < F0 * 0.6 && Frac(p.y / 3.2) < 0.2 ? c[1] : c[0]; break;
                case 11: c = new[] { new[] { 0xe7a69b, 0xcf8a80, 0xf0bcb1 }, new[] { 0x4a4146, 0x342d31, 0x6a5f64 }, new[] { 0xe9b2a4, 0x3c3436, 0xf2c6ba }, new[] { 0xa36a42, 0x7a4b2c, 0xc28c62 }, new[] { 0x6b5848, 0x463a30, 0x8f7a66 } }[coat]; skin = (part, p, t) => part == Tip ? 0x5a4440 : part == Ear ? c[1] : coat == 2 && part == Body && Noise(p.x / 6 + 30, p.y / 6 + p.z / 6 + 30, seed) > 0.60 ? c[1] : c[0]; break;
                case 12: c = new[] { new[] { 0xeae2d0, 0xd6cab2, 0xb79f86 }, new[] { 0xe9e4d8, 0xd3cbba, 0x35302f }, new[] { 0x4a4140, 0x362f2f, 0x2a2425 }, new[] { 0xb39470, 0x8f7351, 0x5c4634 }, new[] { 0xc9c2b8, 0xaaa297, 0x77706a } }[coat]; skin = (part, p, t) => { if (part == Horn) return 0xc7ab7c; if (part == Inner) return 0xa68a5e; if (part == Tip) return 0x33292a; if (part == Body || part == Neck || part == Mane || part == Tail || part == Leg && p.y > F0 * 0.62) return Noise(p.x / 1.7 + 30, p.y / 1.7 + p.z / 1.7 + 30, seed) > 0.56 ? c[1] : c[0]; return c[2]; }; foreach (var q in new List<Prim>(all)) if (q.part == Body) for (int i = 0; i < 34; i++) { double an = Hash(i, all.Count, seed) * 2 * PI, t = Hash(i, 7, seed); V m = Mix(q.a, q.b, t); double r = (q.ra + (q.rb - q.ra) * t) * 0.95; V v = m + P(Cos(an) * r * q.flat, Sin(an) * r, 0); Cap(v, v, 2.0, 2.0, Body, 1, 0.8); } break;
                case 13: c = new[] { new[] { 0xefeae0, 0x2f2a2b, 0xdf9f92 }, new[] { 0x9a5a30, 0x6f3e20, 0xe3b99e }, new[] { 0x37302f, 0x262120, 0x8a7a72 }, new[] { 0xefe4d2, 0xa3602f, 0xe0a898 }, new[] { 0xd9c09a, 0xb89a70, 0xecc7ae } }[coat]; skin = (part, p, t) => part == Horn ? t > 0.7 ? 0x6a5a4a : 0xe3d6bb : part == Tip ? p.y < 5 ? 0x3a3030 : c[2] : part == Mane ? c[coat == 0 || coat == 3 ? 0 : 1] : part == Inner ? c[2] : (coat == 0 || coat == 3) && (part == Body || part == Neck || part == Head || part == Ear || part == Leg && p.y > F0 * 0.7) && (part == Ear || Noise(p.x / 9 + 30, p.y / 8 + p.z / 8 + 30, seed) > 0.52) && !(part == Head && Abs(p.x - head.x) < 2 * hs) ? c[1] : c[0]; break;
                default: c = new[] { new[] { 0x9c7a55, 0x7a5c3d, 0xeee4d2 }, new[] { 0xf0ede7, 0xd9d4cb, 0xf7f5f1 }, new[] { 0x8d8b8c, 0x6b6a6d, 0xe6e3de }, new[] { 0xefeae1, 0x3a3436, 0xf4f1ea }, new[] { 0x3a3537, 0x2a2628, 0x6d666a } }[coat]; skin = (part, p, t) => part == Inner ? 0xe2aca2 : part == Tip || part == Belly || part == Snout ? c[2] : coat == 3 ? part == Ear || part == Head && Abs(p.x - head.x) > 1.6 * hs || part == Body && Along(p) > 0.4 || part == Leg && p.z > hip.z - 3 ? c[1] : c[0] : part == Paw || part == Body && Under(p) < -0.6 ? c[2] : part == Ear && t > 0.8 ? c[1] : c[0]; break;
            }
        }

        // ---- birds ----
        void Bird()
        {
            yaw = a["turn"] * 0.32; pitch = a["nod"] * 0.16; bool spread = pose == 5 || pose == 6 || pose == 0 && kind == 17; int b = kind - 15; double f = Sqrt(fat); switch (b)
            {
                case 0: Owl(f, spread); break;
                case 1: Parrot(f, spread); break;
                case 2: Hunter(f, spread, false); break;
                case 6: Hunter(f, spread, true); break;
                case 3: Penguin(f, spread); break;
                case 4: Rooster(f); break;
                default: Swan(f, spread); break;
            }
        }
        // a wing: folded along the body or spread with separate feathers
        void Wings(V sh, double len, bool spread, double lift = 0.5, int n = 7) { foreach (int s in new[] { -1, 1 }) { V o = P(s * sh.x, sh.y, sh.z); if (!spread) continue; V el = o + P(s * len * 0.34, len * lift * 0.62, len * 0.04), wr = el + P(s * len * 0.30, len * lift * 0.34, -len * 0.02); Cap(o, el, len * 0.085, len * 0.075, Wing, 1, 1); Cap(el, wr, len * 0.075, len * 0.055, Wing, 1, 1); for (int i = 0; i < n; i++) { double t = i / (n - 1.0); V r = Mix(wr, el, t * 0.55); double an = 0.55 - t * 1.75; V tip = r + P(s * Cos(an) * len * (0.52 - t * 0.12), Sin(an) * len * (0.52 - t * 0.10) - len * 0.04, len * 0.05); Cap(r, tip, len * 0.060, len * 0.036, Tip, 1, 0.5); } for (int i = 0; i < n; i++) { double t = i / (n - 1.0); V r = Mix(el, o, t); Cap(r, r + P(s * len * 0.03, -len * (0.34 - t * 0.06), len * 0.06), len * 0.062, len * 0.046, i % 2 == 0 ? Shell : Wing, 1, 0.5); V q = Mix(wr, el, t); Cap(q, q + P(s * len * 0.06, -len * 0.20, len * 0.03), len * 0.058, len * 0.046, Wing, 1, 0.5); } } }
        void Perch(double y, double r, double z = 0) { int w = 0x7a5836; for (int i = -9; i <= 9; i++) Dot(P(i * 1.5, y, z), r, i % 3 == 0 ? 0x6a4a2c : w); }
        void Toes(double x, double z, double r, int rgb, double y = 0.7) { foreach (int s in new[] { -1, 1 }) { foreach (double q in new[] { -0.5, 0.0, 0.5 }) for (int i = 0; i < 5; i++) Dot(P(s * x + Sin(q) * i * r * 0.9, y, z - Cos(q) * i * r * 0.9), r, rgb); Dot(P(s * x, y, z + r * 1.4), r, rgb); } }
        void Owl(double f, bool spread)
        {
            Cap(P(0, 9, 0.6), P(0, 17, 0), 7.2 * f, 7.0 * f, Body, 1, 3); Cap(P(0, 8, -2), P(0, 17, -2.4), 5.6 * f, 5.4 * f, Belly, 1, 2); head = P(0, 26.4, -0.4); HCap(-1.4, 0, 0, 1.4, 0, 0, 6.6, 6.6, Head, 2.4); HBoth(3.0, 0.4, 3.4, 3.0, 0.2, 4.2, 3.4, 3.1, Snout, 0.6); HBoth(4.2, 4.6, 0.6, 6.4, 9.4, 0.2, 1.9, 0.4, Ear, 1); HCap(0, 0.4, 6.4, 0, -1.8, 8.0, 1.2, 0.5, Beak, 0.3); Eyes(3.0, 0.4, 7.0, 1.9, 0xf0a92e); if (!spread) foreach (int s in new[] { -1, 1 }) { Cap(P(s * 6.6 * f, 18, 0.6), P(s * 6.8 * f, 9, 2.4), 3.4, 2.8, Wing, 0.66, 1.2); Cap(P(s * 6.8 * f, 9, 2.4), P(s * 5.0 * f, 3.4, 4.6), 2.8, 1.2, Tip, 0.66, 1); } Wings(P(5 * f, 19, 1), 30, spread); Cap(P(0, 6, 5), P(0, 0.6, 7.4), 3.0, 2.0, Tail, 1.3, 1); int[] c = new[] { new[] { 0x9a7450, 0x6b4c32, 0xe8d6b4, 0xf3e7cd }, new[] { 0xf0eee9, 0xb8b4ac, 0xfaf9f5, 0xffffff }, new[] { 0x8c8f96, 0x5d6068, 0xd9dbdf, 0xeceef0 }, new[] { 0xc98a48, 0x8d5a2a, 0xf4e4c4, 0xfbf3e2 }, new[] { 0x4a4148, 0x322c31, 0x9a8b88, 0xc9bdb5 } }[coat]; skin = (part, p, t) => part == Beak ? 0x3a352f : part == Snout ? c[3] : part == Belly ? Frac(p.y / 2.6) < 0.4 && Frac(p.x / 3 + ((int)Floor(p.y / 2.6) & 1) * 0.5) < 0.4 ? c[0] : c[2] : part == Wing || part == Shell ? Frac(p.y / 3.4 + p.z * 0.08) < 0.28 ? c[1] : c[0] : part == Tip || part == Tail || part == Ear ? Frac(t * 3) < 0.35 ? c[0] : c[1] : c[0]; foreach (int s in new[] { -1, 1 }) { Cap(P(s * 3.0, 6, -1), P(s * 3.4, 2.4, -2.6), 2.4, 1.7, Body, 1, 1.4); for (int i = -1; i <= 1; i++) Dot(P(s * 3.4 + i * 1.5, 1.6, -3.8), 1.2, 0xd9a83c); } Perch(-0.2, 1.7, -2.8);
        }
        void Parrot(double f, bool spread)
        {
            Cap(P(0, 12, 2), P(0, 21, -0.4), 4.8 * f, 5.0 * f, Body, 0.94, 3); Cap(P(0, 13, -0.6), P(0, 20, -2.4), 3.6 * f, 3.8 * f, Belly, 0.94, 2); head = P(0, 28.6, -1.6); HCap(0, 0, -0.4, 0, 0, 0.8, 4.8, 4.5, Head, 2.4); HBoth(2.2, -0.4, 1.4, 2.3, -0.8, 1.8, 2.7, 2.5, Snout, 0.5); HCap(0, 1.2, 4.0, 0, 0.2, 7.0, 2.1, 1.5, Beak, 0.3); HCap(0, 0.2, 7.0, 0, -3.2, 7.4, 1.4, 0.45, Beak, 0.3); HCap(0, -2.2, 3.8, 0, -3.0, 5.2, 1.4, 0.9, Horn, 0.3); Eyes(3.4, 0.9, 2.6, 0.8, 0xf0e6c0); if (coat == 3) for (int i = 0; i < 4; i++) HCap(0, 4, -1 - i, 0, 9 - i * 0.6, -2 - i * 2.2, 1.2, 0.5, Horn, 0.4); if (!spread) foreach (int s in new[] { -1, 1 }) { Cap(P(s * 4.4 * f, 22, 0.4), P(s * 4.6 * f, 13, 4), 2.9, 2.4, Wing, 0.62, 1); Cap(P(s * 4.4 * f, 14, 3.6), P(s * 2.2, 3, 8), 2.3, 0.9, Tip, 0.62, 0.8); } Wings(P(3.6 * f, 22, 0.6), 27, spread); foreach (int i in new[] { -1, 0, 1 }) Cap(P(i * 1.2, 10, 5), P(i * 1.5, -9 + Abs(i) * 4, 11), 1.7, 0.8, Tail, 0.9, 0.6); int[] c = new[] { new[] { 0xd23a30, 0xe9b93a, 0x2f64b8, 0xf2ece0, 0xd23a30 }, new[] { 0x2f77c4, 0x2f77c4, 0x2559a0, 0xf2ece0, 0xf0b436 }, new[] { 0x4fae48, 0x3c9140, 0x2f64b8, 0xe4574a, 0x9ed257 }, new[] { 0xf4f2ec, 0xe9e6de, 0xf4f2ec, 0xf8f6f0, 0xf4f2ec }, new[] { 0x8c9097, 0x7b7f86, 0x5d6168, 0xf0eee8, 0xa5a9af } }[coat]; int bk = coat == 0 ? 0xf0e4cc : coat == 2 ? 0xe08a3a : 0x2f2d31; skin = (part, p, t) => part == Beak ? bk : part == Horn ? coat == 3 ? 0xf0cf4a : 0x2f2d31 : part == Snout ? c[3] : part == Belly ? c[4] : part == Wing ? p.y > 17 ? c[0] : c[1] : part == Shell ? c[1] : part == Tip ? c[2] : part == Tail ? coat == 4 ? 0xc43a34 : t > 0.5 ? c[2] : c[0] : c[0]; foreach (int s in new[] { -1, 1 }) { Dot(P(s * 2.2, 8.6, -0.6), 1.3, 0x6a5a50); for (int i = -1; i <= 1; i += 2) Dot(P(s * 2.2 + i * 0.7, 7.4, -1.6), 0.8, 0x4a4040); } Perch(6.2, 1.5);
        }
        void Hunter(double f, bool spread, bool raven)
        {
            double k = raven ? 0.86 : 1; Cap(P(0, 12, 3), P(0, 20, -1), 6.0 * f * k, 6.2 * f * k, Body, 0.96, 3); head = P(0, 28 * (raven ? 0.97 : 1), -4.6); Cap(P(0, 20, -1), head, 5.0 * k, 3.6, Neck, 0.96, 3); HCap(0, 0, -0.8, 0, 0, 0.8, 4.1, 3.9, Head, 1.6); if (raven) { HCap(0, 0.2, 3, 0, -0.4, 9.6, 1.9, 0.6, Beak, 0.6); Eyes(2.8, 0.8, 2.6, 0.9, 0x8a8894); } else { HCap(0, 0.4, 3.4, 0, 0.2, 6.2, 1.9, 1.5, Beak, 0.4); HCap(0, 0.2, 6.2, 0, -2.8, 7.4, 1.5, 0.45, Beak, 0.3); HBoth(2.4, 1.9, 1.6, 2.0, 1.7, 4.0, 1.1, 0.7, Head, 0.4); Eyes(2.6, 0.7, 3.0, 0.8, 0xf2c23e); } if (!spread) foreach (int s in new[] { -1, 1 }) { Cap(P(s * 5.6 * f * k, 21, -0.4), P(s * 6.0 * f * k, 12, 4.6), 3.5, 2.9, Wing, 0.62, 1); Cap(P(s * 5.8 * f * k, 13, 4), P(s * 2.8, 4, 12), 2.8, 1.0, Tip, 0.62, 0.8); } Wings(P(4.6 * f * k, 21, 0.4), raven ? 30 : 38, spread, 0.62, 8); foreach (int i in new[] { -2, -1, 0, 1, 2 }) Cap(P(i * 0.9, 10, 7), P(i * 2.1, 2.6 + Abs(i) * 0.6, 15), 1.7, 1.3, Tail, 1, 0.5); foreach (int s in new[] { -1, 1 }) { Cap(P(s * 2.8, 9, 0.4), P(s * 3.0, 4.6, 0), 2.6 * k, 1.5, Leg, 1, 1.4); Cap(P(s * 3.0, 4.6, 0), P(s * 3.0, 1.1, -0.4), 1.0, 1.0, Paw, 1, 0.5); } int[] c = raven ? new[] { new[] { 0x2b2a31, 0x3a3946, 0x222127 }, new[] { 0xeceae6, 0xd2cfc9, 0xdedbd5 }, new[] { 0x55555c, 0x3d3c43, 0x2a292e }, new[] { 0x3a3f58, 0x4d5478, 0x292c40 }, new[] { 0x4a3a36, 0x5e4a44, 0x352a27 } }[coat] : new[] { new[] { 0x5c4029, 0x73533a, 0x3f2b1b, 0xf3efe6 }, new[] { 0x8a5f34, 0xa67a48, 0x5f4022, 0xd3a763 }, new[] { 0x4d4f57, 0x686b74, 0x34363c, 0xdfe1e4 }, new[] { 0xe9e4d8, 0xd2cab8, 0x7d7263, 0xf7f4ec }, new[] { 0x33302f, 0x47423f, 0x232020, 0xe2b24a } }[coat]; skin = (part, p, t) => part == Paw ? raven ? 0x3b3a42 : 0xe0b23f : part == Beak ? raven ? coat == 1 ? 0xb9a08c : 0x5a5862 : t > 0.6 && p.y < 27 ? 0xc98a26 : 0xe9b23c : raven ? part == Tip || part == Tail ? c[2] : part == Wing || part == Shell ? Frac(p.y / 3.2 + p.z * 0.1) < 0.35 ? c[1] : c[0] : c[0] : part == Head || part == Neck && p.y > 22.6 ? c[3] : part == Tail ? coat == 0 ? c[3] : t > 0.8 ? c[2] : c[1] : part == Tip ? c[2] : part == Wing || part == Shell ? Frac(p.y / 3.2 + p.z * 0.1) < 0.35 ? c[1] : c[0] : Frac(p.y / 2.8) < 0.3 && Frac(p.x / 3 + ((int)Floor(p.y / 2.8) & 1) * 0.5) < 0.5 ? c[1] : c[0]; Toes(3.0, -0.6, 1.05, raven ? 0x3b3a42 : 0xe0b23f, 1.0);
        }
        void Penguin(double f, bool spread)
        {
            Cap(P(0, 8, 0.6), P(0, 20, 0), 7.4 * f, 6.2 * f, Body, 1, 3); Cap(P(0, 8, -1.6), P(0, 19.4, -1.6), 6.4 * f, 5.2 * f, Belly, 0.94, 1.4); head = P(0, 30, -0.6); Cap(P(0, 22, 0), head, 5.4, 4.2, Neck, 1, 2.4); HCap(0, 0, 0, 0, 0, 0.6, 4.9, 4.7, Head, 2); HBoth(2.2, -0.6, 2.2, 2.4, -1.0, 2.4, 2.8, 2.5, Snout, 0.5); HCap(0, -0.4, 3.8, 0, -1.0, 9.0, 1.4, 0.45, Beak, 0.4); Eyes(2.4, 1.2, 3.9, 0.7, 0x17161a); foreach (int s in new[] { -1, 1 }) { V o = P(s * 6.2 * f, 21.6, 0); V e = spread ? o + P(s * 11, 2, 0.6) : o + P(s * 3.4, -12.4, 1.0); Cap(o, e, 2.1, 1.1, Wing, spread ? 1 : 0.6, 1.2); } Cap(P(0, 3, 5.4), P(0, 0.8, 8.4), 2.4, 1.2, Tail, 1.3, 1); int[] c = new[] { new[] { 0x2b2d36, 0xf4f2ec, 0xf0b23a, 0xe98a2c }, new[] { 0x2b2d36, 0xf4f2ec, 0xf4f2ec, 0x2b2d36 }, new[] { 0x3d557a, 0xf4f2ec, 0xf4f2ec, 0x55565e }, new[] { 0x7a7d86, 0xecebe7, 0xecebe7, 0x33343a }, new[] { 0x2b2d36, 0xf4f2ec, 0xf0cf4a, 0xd2512e } }[coat]; skin = (part, p, t) => part == Beak ? c[3] : part == Snout ? coat == 0 && p.y > 0 ? c[2] : c[1] : part == Belly ? coat == 0 && p.y > 21 ? Blend(c[2], c[1], 0.5) : c[1] : c[0]; if (coat == 4) foreach (int s in new[] { -1, 1 }) HCap(s * 2, 3.4, 2, s * 6, 5.6, -2, 0.8, 0.4, Snout, 0.2); foreach (int s in new[] { -1, 1 }) foreach (int i in new[] { -1, 0, 1 }) for (int j = 0; j < 4; j++) Dot(P(s * 3.4 + i * (0.6 + j * 0.45), 0.8, -3.8 - j * 1.1), 1.1, coat == 1 || coat == 2 ? 0xd9a08c : 0xe98a2c);
        }
        void Rooster(double f)
        {
            Cap(P(0, 14, 4), P(0, 16.4, -4), 6.2 * f, 6.0 * f, Body, 0.86, 3); head = P(0, 30.4, -8.4); Cap(P(0, 17, -4), head, 5.2, 2.6, Neck, 0.92, 2.4); HCap(0, 0, -0.4, 0, 0, 0.6, 3.2, 3.0, Head, 1.4); HCap(0, 0.2, 2.6, 0, -0.8, 5.8, 1.3, 0.4, Beak, 0.3); for (int i = 0; i < 5; i++) HCap(0, 2.4, 2.6 - i * 1.5, 0, 5.4 + (i == 2 ? 1.2 : i == 0 || i == 4 ? -1 : 0.5), 3.0 - i * 1.9, 1.0, 0.7, Horn, 0.6); HBoth(0.8, -2.2, 2.6, 0.9, -5.2, 2.6, 1.0, 1.1, Horn, 0.5); Eyes(2.4, 0.5, 1.6, 0.7, 0xf0a42e); foreach (int s in new[] { -1, 1 }) { Cap(P(s * 4.9 * f, 17, -2.4), P(s * 5.2 * f, 13.4, 6.4), 3.4, 2.0, Wing, 0.6, 0.8); Cap(P(s * 2.8, 10, 1), P(s * 2.8, 6, 0.6), 2.8, 1.5, Leg, 1, 1.4); for (double y = 1; y < 6.6; y += 0.6) Dot(P(s * 2.8, y, 0.6), 0.85, 0xe0a83c); } Toes(2.8, 0.2, 0.85, 0xe0a83c, 0.8); for (int i = 0; i < 7; i++) { double q = i / 6.0, an = 1.75 - q * 1.35, len = 15 - q * 3.4, x = (i % 3 - 1) * 1.5; V o = P(x * 0.6, 17 - q * 2.4, 7.4); V m = o + P(x * 0.4, Sin(an) * len * 0.62, 1.4 + Cos(an) * len * 0.62), e = m + P(0, Sin(an - 0.75) * len * 0.36, Cos(an - 0.75) * len * 0.36), z = e + P(0, Sin(an - 1.9) * len * 0.34, Cos(an - 1.9) * len * 0.34); int part = i % 2 == 0 ? Tail : Tip; Cap(o, m, 1.35, 1.25, part, 0.8, 0.4); Cap(m, e, 1.25, 1.05, part, 0.8, 0.4); Cap(e, z, 1.05, 0.6, part, 0.8, 0.4); } int[] c = new[] { new[] { 0x8c3a24, 0xe0a03a, 0x1f4a44, 0x2c6a58 }, new[] { 0xf2eee4, 0xf2eee4, 0xe2dccd, 0xf7f4ec }, new[] { 0x2b2a31, 0x3a3946, 0x1f2a3a, 0x2f4a58 }, new[] { 0xc97a32, 0xf0c25a, 0x4a3324, 0x6d4a30 }, new[] { 0x8d9098, 0xd6d8dc, 0x55585f, 0x6d7078 } }[coat]; skin = (part, p, t) => part == Horn ? 0xd2322e : part == Beak ? 0xe8b545 : part == Neck || part == Head ? Frac(p.x * 0.5 + p.y * 0.12) < 0.24 ? Blend(c[1], c[0], 0.5) : c[1] : part == Wing ? t > 0.55 ? c[2] : Frac(p.z / 3) < 0.3 ? c[1] : c[0] : part == Tail ? c[2] : part == Tip ? c[3] : part == Leg || p.y < 12 ? c[2] : c[0];
        }
        void Swan(double f, bool spread)
        {
            Cap(P(0, 6.4, 8), P(0, 7, -3), 6.6 * f, 7.6 * f, Body, 0.96, 3); double[] n = { 0, 8, -8, 0, 13, -12.4, 0, 19, -12.0, 0, 25, -8.6, 0, 30.4, -8.0, 0, 33.6, -10.6 }; for (int i = 0; i + 5 < n.Length; i += 3) Cap(P(n[i], n[i + 1], n[i + 2]), P(n[i + 3], n[i + 4], n[i + 5]), i == 0 ? 4.4 : 2.5 - i * 0.03, 2.4 - i * 0.03, Neck, 1, 1.4); head = P(0, 33.6, -11.4); HCap(0, 0, -0.6, 0, -0.4, 1.4, 2.8, 2.5, Head, 1.4); HCap(0, -0.6, 3, 0, -2.4, 8.2, 1.5, 1.0, Beak, 0.4, 1.1); Dot(H(0, 1.2, 3.4), 0.95, 0x201e22); Eyes(1.9, 0.4, 2.4, 0.6, 0x201e22); foreach (int s in new[] { -1, 1 }) { if (spread) continue; Cap(P(s * 6.4 * f, 11, -4), P(s * 6.6 * f, 13.6, 8), 3.8, 3.2, Wing, 0.6, 1); for (int i = 0; i < 6; i++) Cap(P(s * 6.2 * f, 12 + i * 0.7, 5), P(s * (5.0 - i * 0.3) * f, 11.4 + i * 1.7, 15.4 - i * 0.5), 2.3, 0.9, i % 2 == 0 ? Tip : Shell, 0.6, 0.5); } Wings(P(5.6 * f, 11, -2), 34, spread, 0.66, 8); foreach (int i in new[] { -1, 0, 1 }) Cap(P(i * 1.6, 8, 13), P(i * 2.4, 10.4, 19.4), 2.3, 1.1, Tail, 1, 0.8); int[] c = new[] { new[] { 0xf5f3ee, 0xe2dfd7, 0xe98a35 }, new[] { 0x2f2d33, 0x45424b, 0xcf3a34 }, new[] { 0xd8d3ca, 0xbbb5aa, 0x8a8078 }, new[] { 0xf5f3ee, 0xf0d3cf, 0x2b292d }, new[] { 0xe7e9ee, 0xc3cbd8, 0xe9b23c } }[coat]; skin = (part, p, t) => part == Beak ? c[2] : part == Tip || part == Shell && Frac(t * 2) < 0.4 ? c[1] : coat == 3 && part == Neck && p.y > 18 || coat == 3 && part == Head ? 0x2b292d : c[0];
        }
        void Turtle()
        {
            yaw = a["turn"] * 0.3; pitch = a["nod"] * 0.14; double f = fat; Cap(P(0, 9, 4), P(0, 9, -4), 11.4 * f, 11.4 * f, Shell, 1.14, 1); all[0].flat = 1.12; head = P(0, 12, -21); Cap(P(0, 8.4, -10), head, 4.2, 3.6, Neck, 1, 2); HCap(0, 0, -0.6, 0, 0, 1.6, 4.3, 3.8, Head, 1.6); HCap(0, -0.8, 2.6, 0, -1.6, 4.6, 2.9, 1.9, Snout, 1.2); Eyes(3.0, 1.5, 3.2, 0.95, 0xe8c85a); foreach (int s in new[] { -1, 1 }) { double w = pose == 2 ? s * 2.6 : 0; Cap(P(s * 9 * f, 6, -8), P(s * 14.6 * f, 2.6, -13 - w), 4.0, 2.8, Leg, 1, 1.6); Cap(P(s * 14.6 * f, 2.6, -13 - w), P(s * 15 * f, 1.8, -16 - w), 2.8, 1.9, Paw, 1, 1); Cap(P(s * 9 * f, 6, 9), P(s * 13 * f, 2.6, 14 + w), 4.0, 2.7, Leg, 1, 1.6); Cap(P(s * 13 * f, 2.6, 14 + w), P(s * 13.6 * f, 1.8, 12 + w), 2.7, 1.9, Paw, 1, 1); } Cap(P(0, 5, 13), P(0, 2.4, 20), 2.6, 0.7, Tail, 1, 1.2); int[] c = new[] { new[] { 0x6f7a3a, 0x3d4a24, 0xc9b25a, 0x8d9a4e }, new[] { 0x8a5f34, 0x54381e, 0xd9b06a, 0xa58a5a }, new[] { 0x3f7a6a, 0x24504a, 0x9ed0a8, 0x5f9a7c }, new[] { 0x4a4a4e, 0x303034, 0xc9763a, 0x6a6a6e }, new[] { 0x9a7a4a, 0x6a5230, 0xf0dca4, 0xb59a6a } }[coat]; double R0 = 11.4 * f; skin = (part, p, t) => { if (part != Shell) return part == Paw ? c[1] : c[3]; if (p.y < 5.6) return p.y < 3.4 ? c[2] : c[1]; double qx = p.x / 1.12, qz = p.z; double hx = Round(qz / (R0 * 0.62)) , off = ((int)Abs(hx) & 1) * 0.5; double cx = (Round(qx / (R0 * 0.70) - off) + off) * R0 * 0.70, cz = hx * R0 * 0.62; double d = Max(Abs(qx - cx) / 0.70, Max(Abs(qz - cz) / 0.62, (Abs(qx - cx) + Abs(qz - cz)) * 0.86)) / R0; return p.y < 7.4 ? c[1] : d > 0.42 ? c[1] : d > 0.32 ? c[2] : c[0]; };
            // the shell is a dome with a flat bottom and a rim
            all.RemoveAt(0); for (int i = 0; i < 9; i++) { double q = (i - 4) / 4.0; double z = q * 13 * f, r = Sqrt(Max(0.05, 1 - q * q * 0.92)); Cap(P(-13 * f * r * 0.62, 6.4, z), P(13 * f * r * 0.62, 6.4, z), 4.4, 4.4, Shell, 1, 3); Cap(P(0, 7.4, z * 0.72), P(0, 8.4, z * 0.70), 9.8 * f * (0.45 + 0.55 * r), 9.8 * f * (0.45 + 0.55 * r), Shell, 1.12, 3); }
        }
        void Frog()
        {
            yaw = a["turn"] * 0.22; pitch = a["nod"] * 0.12; double f = fat; Cap(P(0, 7, 7), P(0, 12.4, -3), 7.4 * f, 7.8 * f, Body, 1.08, 3); Cap(P(0, 6, 3), P(0, 9.4, -5.4), 6.2 * f, 6.4 * f, Belly, 1.04, 1.6); head = P(0, 17.6, -7); HCap(-2.6, 0, 0, 2.6, 0, 0, 5.8, 5.8, Head, 3); HCap(-2.4, -1.4, 3, 2.4, -1.4, 3, 4.4, 4.4, Snout, 2); HBoth(5.0, 4.8, -0.2, 5.2, 5.6, 0, 2.9, 2.6, Ear, 1); bool tiny = a.Life("size", 12, LifeSize) < 22; if (tiny) { Eyes(5.2, 5.4, 2.2, 0.5, 0x17161a); for (int i = -8; i <= 8; i++) Dot(H(i * 0.75, -2.4, 6.9 - Abs(i) * 0.3), 0.1, 0x3f6a33); } else { foreach (int s in new[] { -1, 1 }) { Dot(H(s * 5.6, 5.8, 1.5), 1.75, 0xf0c23e); Dot(H(s * 5.8, 5.9, 2.8), 0.95, 0x17161a); Dot(H(s * 1.2, 0.8, 7.2), 0.45, 0x2f3a22); } for (int i = -14; i <= 14; i++) { double t = i / 14.0; Dot(H(t * 6.6, -1.8 + t * t * 1.6, 7.6 - t * t * 5.0), 0.42, 0x33402a); } } foreach (int s in new[] { -1, 1 }) { Cap(P(s * 6 * f, 7, 7), P(s * 12.6 * f, 7.6, 0), 4.8, 3.6, Leg, 1, 1.4); Cap(P(s * 12.6 * f, 7.6, 0), P(s * 10.4 * f, 2, 8.6), 3.3, 2.0, Leg, 1, 1.0); Cap(P(s * 10.4 * f, 1.8, 8.6), P(s * 14 * f, 1.3, -1.6), 1.9, 1.5, Leg, 1, 0.8); foreach (int i in new[] { -1, 0, 1 }) Cap(P(s * 14 * f, 1.2, -1.6), P(s * (15 * f + i * 2.4), 0.9, -6.6 + Abs(i) * 0.6), 1.0, 1.1, Paw, 1, 0.6); Cap(P(s * 6.4 * f, 10, -6), P(s * 8.6 * f, 5.4, -8), 2.9, 1.9, Leg, 1, 1.4); Cap(P(s * 8.6 * f, 5.4, -8), P(s * 7.4 * f, 1.4, -10.4), 1.9, 1.4, Leg, 1, 0.8); foreach (int i in new[] { -1, 0, 1 }) Cap(P(s * 7.4 * f, 1.2, -10.4), P(s * 7.4 * f + i * 2.4, 0.9, -14 + Abs(i) * 0.7), 0.9, 1.0, Paw, 1, 0.6); } int[] c = new[] { new[] { 0x5fa03e, 0x3f7a2c, 0xe9e6b0, 0x5fa03e }, new[] { 0x2f6fc4, 0x1f2a55, 0x7ab0ea, 0x22242e }, new[] { 0x8a7040, 0x5c4a28, 0xddcfa0, 0x8a7040 }, new[] { 0xe0502c, 0x9a2f1c, 0xf0a060, 0x2f4fa8 }, new[] { 0xf0c22e, 0x2a2824, 0xf6e08a, 0x2a2824 } }[coat]; skin = (part, p, t) => part == Belly || part == Snout && p.y < 15.4 ? c[2] : part == Paw ? c[3] : part == Leg ? Frac(t * 2.4 + 0.2) < 0.3 ? c[1] : coat == 3 || coat == 4 ? t > 0.8 ? c[3] : c[0] : c[0] : Noise(p.x / 3.4 + 30, p.y / 4 + p.z / 3.4 + 30, seed) > 0.70 ? c[1] : c[0];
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
