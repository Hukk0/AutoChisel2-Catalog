using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class PortalGenerator : IShapeGenerator
{
    public string Name => "Portal";
    public string DisplayName => Lang.L("Portals and magic gates", "Порталы и волшебные врата");
    public string Description => Lang.L(
        "A gate to another world: an obsidian frame, a stone ring with signs, Gothic gates, a living tree, crystals, a rusty machine, a mirror, a ruin, a serpent. The veil inside can swirl, ripple or show another land. Height is in voxels, 16 per block.",
        "Врата в другой мир: рама из обсидиана, каменное кольцо со знаками, готические врата, живое дерево, кристаллы, ржавый механизм, зеркало, руины, змей. Завеса внутри закручивается, идёт кругами или показывает другую страну. Высота в вокселях, 16 на блок.");

    static readonly string[] Kinds = { "Obsidian|Obsidian frame|Рама из обсидиана", "Ring|Stone ring with signs|Каменное кольцо со знаками", "Gothic|Gothic gate|Готические врата", "Tree|Living tree|Живое дерево", "Crystal|Crystals|Кристаллы", "Machine|Rusty machine|Ржавый механизм", "Mirror|Magic mirror|Волшебное зеркало", "Ruin|Ruin|Руины", "Serpent|Serpent|Змей" };
    static readonly string[] Glows = { "Auto|Auto|Авто", "Purple|Purple|Фиолетовое", "Teal|Teal|Бирюзовое", "Green|Green|Зелёное", "Orange|Orange|Оранжевое", "Blue|Blue|Синее", "Red|Red|Красное", "Gold|Golden|Золотое", "Pale|Pale|Бледное" };
    static readonly int[] GlowRgb = { 0x8f4fd0, 0x35b3a8, 0x5cb84a, 0xe8822e, 0x3f7fdc, 0xcf3a34, 0xe3b23c, 0x9fb4c8 };
    static readonly string[] Veils = { "Auto|Auto|Авто", "Swirl|Swirl|Воронка", "Ripples|Ripples|Круги", "Stars|Starry sky|Звёздное небо", "World|Another land|Другая страна", "Mist|Mist|Туман", "None|Empty|Пусто" };
    static readonly string[] Stones = { "Auto|Auto|Авто", "Obsidian|Obsidian|Обсидиан", "Grey|Grey stone|Серый камень", "Basalt|Dark basalt|Тёмный базальт", "Sand|Sandstone|Песчаник", "Marble|White marble|Белый мрамор", "Red|Red stone|Красный камень", "Gold|Gold|Золото" };
    static readonly int[] StoneRgb = { 0x2c2538, 0x8b8882, 0x4b4d53, 0xc4a678, 0xdad6cc, 0x96584a, 0xcda345 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("height", "Height, voxels", "Высота, вокс.", 48, 16, 256), Slider("wide", "Width, %", "Ширина, %", 100, 70, 170), Menu("glow", "Light", "Свечение", Glows), Menu("veil", "Inside", "Внутри", Veils), Menu("stone", "Stone", "Камень", Stones), Slider("steps", "Steps", "Ступени", 2, 0, 6),
        Check("signs", "Runes", "Руны", true), Check("plants", "Moss and ivy", "Мох и плющ", false), Check("lights", "Fires and crystals at the sides", "Огни и кристаллы по бокам", true), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Gate(new Args(p, Parameters)).Build();

    sealed class Gate
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, seed, veil; readonly double u, w; readonly byte st, stLight, stDark, joint, black, moss, moss2, gold, gold2, rust, copper; readonly byte[] tone = new byte[5]; readonly int rgb;
        public Gate(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; u = a["height"] / 64.0; w = a["wide"] / 100.0; int s = a["stone"]; if (s == 0) s = new[] { 1, 2, 3, 2, 3, 3, 7, 2, 3 }[kind]; int c = StoneRgb[s - 1]; st = g.C(c); stLight = g.C(Tint(c, s == 1 ? 1.45 : 1.13)); stDark = g.C(Tint(c, 0.80)); joint = g.C(Tint(c, 0.62)); int l = a["glow"]; if (l == 0) l = new[] { 1, 5, 6, 3, 2, 2, 8, 5, 4 }[kind]; rgb = GlowRgb[l - 1]; tone[0] = g.C(Tint(rgb, 0.34)); tone[1] = g.C(Tint(rgb, 0.62)); tone[2] = g.C(rgb); tone[3] = g.C(Blend(rgb, 0xffffff, 0.38)); tone[4] = g.C(Blend(rgb, 0xffffff, 0.76));
            veil = a["veil"]; if (veil == 0) veil = new[] { 1, 2, 5, 4, 3, 1, 5, 3, 1 }[kind]; black = g.C(0x232127); moss = g.C(0x5f8240); moss2 = g.C(0x78994c); gold = g.C(0xd0a040); gold2 = g.C(0x9c7430); rust = g.C(0x8a5136); copper = g.C(0xbb7042);
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));
        static double Frac(double v) => v - Floor(v);
        void Bx(Pen p, double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); p.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, r * u), Max(0.8, r * u), c);

        // the veil: x and y from the middle, both within -1..1
        byte Veil(double x, double y)
        {
            double q = Sqrt(x * x + y * y), t = Atan2(y, x); int Pick(double v) => v < 0.20 ? 0 : v < 0.46 ? 1 : v < 0.74 ? 2 : v < 0.93 ? 3 : 4;
            switch (veil)
            {
                case 1: { if (q < 0.10) return tone[4]; double s = Sin(3 * t + 6.2 * Log(q + 0.10) + seed) * 0.5 + 0.5, s2 = Sin(5 * t + 8.5 * Log(q + 0.10) + seed * 2) * 0.5 + 0.5; return tone[Pick(s * 0.66 + s2 * 0.22 + Max(0, 0.42 - q) * 0.9 - Max(0, q - 0.75) * 0.5)]; }
                case 2: { double s = Sin(q * 19 - 0.6) * 0.5 + 0.5; return tone[Pick(s * 0.62 + Max(0, 0.45 - q) * 1.1 + 0.08)]; }
                case 3: { int i = (int)Floor(x * 13), j = (int)Floor(y * 17); if (Hash(i, j, seed) < 0.11 && Abs(Frac(x * 13) - 0.5) < 0.34 / Max(0.7, u) + 0.05 && Abs(Frac(y * 17) - 0.5) < 0.34 / Max(0.7, u) + 0.05) return tone[4]; double m = Rough(x * 2.2 + 4, y * 2.2 + x + 4, seed); return m > 0.66 ? tone[2] : m > 0.55 ? tone[1] : tone[0]; }
                case 4: { double mx = x - 0.30, my = y - 0.48; if (mx * mx + my * my * 1.0 < 0.035) return tone[4]; double far = -0.10 + 0.30 * Noise(x * 3.2 + 9, 1, seed) + 0.10 * Noise(x * 9, 2, seed), near = -0.34 + 0.24 * Noise(x * 4.4, 5, seed); if (y < -0.62) return Sin(y * 40 + Sin(x * 6)) > 0.55 ? tone[3] : tone[2]; if (y < near) return tone[0]; if (y < far) return tone[1]; return y < 0.10 ? tone[3] : y < 0.42 ? tone[2] : Hash((int)(x * 12 + 40), (int)(y * 14 + 40), seed) < 0.08 ? tone[3] : tone[1]; }
                default: { double m = Rough(x * 1.7 + 3 + 0.5 * Sin(y * 3), y * 3.0 + 7 + 0.4 * Sin(x * 4 + seed), seed); return tone[m > 0.68 ? 4 : m > 0.57 ? 3 : m > 0.44 ? 2 : 1]; }
            }
        }
        // fills an opening with the veil where nothing stands yet
        void Hang(double cx, double cy, double rx, double ry, Func<double, double, bool> open)
        {
            if (veil == 6) return; int t = Max(1, I(1.1 * u)); g.Fill((cx - rx) * u - 1, (cy - ry) * u - 1, -(t / 2), (cx + rx) * u + 1, (cy + ry) * u + 1, -(t / 2) + t, (x, y, z) => open(x / u, y / u) && g.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) == 0 ? Veil((x / u - cx) / rx, (y / u - cy) / ry) : 0);
        }
        void Crystal(double x, double y, double z, double dx, double dy, double dz, double len, double r, byte c0, byte c1, byte c2)
        {
            double l = Sqrt(dx * dx + dy * dy + dz * dz); dx /= l; dy /= l; dz /= l; double ax = Abs(dy) < 0.9 ? 0 : 1, ay = Abs(dy) < 0.9 ? 1 : 0, px = ay * dz, py = -ax * dz, pz = ax * dy - ay * dx, pl = Sqrt(px * px + py * py + pz * pz); px /= pl; py /= pl; pz /= pl; double qx = dy * pz - dz * py, qy = dz * px - dx * pz, qz = dx * py - dy * px, e = len + r; r = Max(r, 0.9 / u);
            F(x - e, y - e, z - e, x + e, y + e, z + e, (vx, vy, vz) => { double ox = vx - x, oy = vy - y, oz = vz - z, al = ox * dx + oy * dy + oz * dz; if (al < -r || al > len) return 0; double p = ox * px + oy * py + oz * pz, q = ox * qx + oy * qy + oz * qz, t = Atan2(q, p) / (PI / 3) + 6; int f = (int)Floor(t); double m = Sqrt(p * p + q * q) * Cos((Frac(t) - 0.5) * PI / 3), top = al < len * 0.66 ? 1 : Max(0.06, (len - al) / (len * 0.34)); return m > r * top ? 0 : f % 3 == 0 ? c0 : f % 3 == 1 ? c1 : c2; });
        }
        void Stairs(double half, double depth) { int n = a["steps"]; for (int i = 0; i < n; i++) Bx(g, -half - (n - i) * 2.6, -(n - i) * 1.0 * 2.2, -depth - (n - i) * 3.0, half + (n - i) * 2.6, -(n - i - 1) * 2.2, depth + (n - i) * 3.0, i % 2 == 0 ? stDark : st); }
        // courses of stone on a wall
        byte Course(double x, double y, double wide, double tall) { double r = y / tall; int i = (int)Floor(r); double q = x / wide + (i & 1) * 0.5; if (u * tall > 3.4 && (Frac(r) * tall * u < 1 || Frac(q) * wide * u < 1)) return joint; double k = Hash((int)Floor(q), i, seed); return k < 0.24 ? stDark : k > 0.80 ? stLight : st; }

        public GeneratedShape Build()
        {
            double H = a["height"]; GeneratorTools.CheckVoxelBudget((long)(H * H * w * H * 0.10)); switch (kind) { case 0: Obsidian(); break; case 1: Ring(); break; case 2: Gothic(); break; case 3: Tree(); break; case 4: Crystals(); break; case 5: Machine(); break; case 6: Mirror(); break; case 7: Ruin(); break; default: Serpent(); break; }
            if (a.On("plants") && kind != 3) Ivy(); Level(g.S); Crumbs(g.S, 10); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        void Obsidian()
        {
            double hw = 14 * w, b = 8, d = 5; Stairs(hw + b + 1, d + 1); F(-hw - b, 0, -d, hw + b, 64, d, (x, y, z) =>
            {
                if (Abs(x) < hw && y > b && y < 64 - b) return 0; double sx = (x + hw + b) / 8, sy = y / 8; int i = (int)Floor(sx), j = (int)Floor(sy); double fx = Frac(sx) * 8, fy = Frac(sy) * 8, k = Hash(i, j, seed); double e = Min(Min(fx, 8 - fx), Min(fy, 8 - fy)); if (e < 1.0 / u && u > 0.7) return black; bool weep = Hash(i, j, seed + 3) < 0.30; if (weep) { double t = Rough(fx / 5 + i * 3, fy / 7 + j * 5, seed); if (t > 0.60) return tone[2]; if (t > 0.54) return tone[1]; } double facet = fx * (k - 0.5) * 2 + fy * (Hash(i, j, 9) - 0.5) * 2; return facet > 1.2 ? stLight : facet < -2.2 ? black : st;
            }); Hang(0, 32, hw, 32 - b, (x, y) => Abs(x) < hw && y > b && y < 64 - b); foreach (int s in new[] { -1, 1 }) foreach (double y in new[] { 4.0, 60 }) foreach (int z in new[] { -1, 1 }) { double cx = s * (hw + 4); F(cx - 2.6, y - 2.6, z > 0 ? d - 0.2 : -d - 1.2, cx + 2.6, y + 2.6, z > 0 ? d + 1.2 : -d + 0.2, (x, yy, zz) => Abs(x - cx) + Abs(yy - y) < 2.7 ? Abs(x - cx) + Abs(yy - y) < 1.4 ? tone[3] : tone[1] : 0); } if (a.On("lights")) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) Crystal(s * (hw + b + 3 + i * 1.4), 0, (i - 1) * 4, s * (0.25 + 0.2 * i), 1, (i - 1) * 0.35, 9 + 5 * Hash(i, s, seed), 1.7, tone[2], tone[3], tone[1]);
        }
        void Ring()
        {
            double ro = 30, ri = 21.6, cy = 30, d = 5; Stairs(20 * w, 9); double At(double x) => x / w; F(-ro * w, 0, -d, ro * w, cy + ro + 0.5, d, (x, y, z) =>
            {
                double px = At(x), q = Sqrt(px * px + Sq(y - cy)), t = Atan2(px, y - cy); if (q > ro || q < ri) return 0; double seg = t / (2 * PI) * 9 + 9; bool band = q > ri + 2.4 && q < ro - 2.2; if (band && Abs(z) > d - 1.0) { double c = t / (2 * PI) * 36; return Frac(c) < 0.10 ? joint : -1; } if (q < ri + 1.2) return stLight; double e = Frac(seg) * 2 * PI * q / 9; if (e * u < 1.0 && u > 0.7) return joint; return Hash((int)Floor(seg), 1, seed) < 0.4 ? stDark : st;
            });
            // clamps with stones that shine
            for (int i = 0; i < 9; i++) { double t = i * 2 * PI / 9, sx = Sin(t), cs = Cos(t); F(-(ro + 3) * w, cy - ro - 3, -d - 1.4, (ro + 3) * w, cy + ro + 3, d + 1.4, (x, y, z) => { double px = At(x), py = y - cy, al = px * sx + py * cs, o = Abs(px * cs - py * sx); if (al < ri + 3.4 || al > ro + 1.6 || y < 0) return 0; double e = 1.3 + (al - ri) * 0.30; if (o > e) return 0; return Abs(z) > d + 0.2 && o < e - 1.2 && al < ro - 0.6 && al > ri + 4.6 ? tone[3] : i % 3 == 0 ? gold : gold2; }); }
            if (a.On("signs")) { int k = Max(1, U(0.9)); for (int i = 0; i < 36; i++) { if (i % 4 == 0) continue; double t = (i + 0.5) * 2 * PI / 36, r = (ri + ro) / 2 + 0.1; foreach (int side in new[] { 0, 2 }) { var p = g.At(0, 0, 0, side); Rune(p, I(Sin(t) * r * w * u - 1.5 * k), I((cy + Cos(t) * r) * u - 2.5 * k), I(-(d - 1) * u), i * 5 + seed, k, i % 2 == 0 ? tone[3] : tone[2]); } } }
            Hang(0, cy, ri * w, ri, (x, y) => Sqrt(Sq(At(x)) + Sq(y - cy)) < ri + 0.4); foreach (int s in new[] { -1, 1 }) { F(Min(s * 13 * w, s * 27 * w), 0, -8, Max(s * 13 * w, s * 27 * w), 13, 8, (x, y, z) => { double e = Abs(x) / w; double top = 13 - Abs(e - 21) * 0.4; return y < top && Sqrt(e * e + Sq(y - cy)) > ri + 2 && Abs(z) < 8 - y * 0.14 && g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) == 0 ? Course(x + z, y, 9, 4.4) : 0; }); } Bx(g, -20 * w, 0, -8, 20 * w, 3.4, 8, st); if (a.On("lights")) foreach (int s in new[] { -1, 1 }) Brazier(s * 33 * w, -4);
        }
        void Brazier(double x, double z)
        {
            double low = -a["steps"] * 2.2; Lathe(g, x * u, z * u, Smooth(new[] { low * u, 3.6 * u, (low + 1.4) * u, 3.6 * u, (low + 3) * u, 1.6 * u, 12 * u, 1.3 * u, 14 * u, 3.2 * u, 17 * u, 4.6 * u }, 4), stDark, 0, (y, t) => y > 16 * u ? gold2 : stDark); F(x - 4, 17, z - 4, x + 4, 27, z + 4, (px, py, pz) => { double v = (py - 17) / 9.5, dx = px - x, dz = pz - z, t = Atan2(dz, dx), q = Sqrt(dx * dx + dz * dz), e = 3.8 * Pow(Max(0, 1 - v), 0.8) * (0.80 + 0.20 * Cos(t * 4 + v * 5)); return q > e ? 0 : q < e * 0.42 && v < 0.6 ? tone[4] : q < e * 0.75 ? tone[3] : tone[2]; });
        }
        void Gothic()
        {
            double hw = 12.5 * w, spring = 27, d = 6; bool In(double x, double y, double b) { double ax = Abs(x), e = hw + b; return ax < e && (y < spring || Sqrt(Sq(ax + hw) + Sq(y - spring)) < 2 * hw + b); } double top = spring + Sqrt(3) * hw; Stairs(hw + 13, d + 1); F(-hw - 12, 0, -d, hw + 12, top + 9, d, (x, y, z) =>
            {
                double az = Abs(z); double deep = az > d - 1.6 ? 3.4 : az > d - 3.2 ? 1.8 : 0; if (In(x, y, deep)) return 0; double ax = Abs(x); double gable = top + 8 - (ax) * 1.16; if (ax > hw + 6.4 || y > Max(gable, spring + 3)) return 0; if (y > gable && ax > 6 && y > spring + 4) return 0; double e = Sqrt(Sq(ax + hw) + Sq(y - spring)) - 2 * hw; bool rib = y < spring ? ax < hw + 4.6 : e < 4.6; if (rib && az > d - 4) { double v = y < spring ? y / 4.6 : Atan2(y - spring, ax + hw) * 12; return Frac(v) * 4.6 * u < 1 && u > 0.7 ? joint : (int)Floor(v) % 2 == 0 ? stLight : st; } if (y > gable - 1.8 && y > spring) return stLight; return Course(x, y, 8, 4.4);
            });
            foreach (int s in new[] { -1, 1 })
            {
                double cx = s * (hw + 8.4); Bx(g, cx - 4, 0, -d - 1.4, cx + 4, 5, d + 1.4, stDark); F(cx - 3.2, 5, -d - 0.6, cx + 3.2, 42, d + 0.6, (x, y, z) => Abs(x - cx) > 2.8 && Abs(z) > d ? 0 : Course(x + z, y, 6.4, 4.6)); Bx(g, cx - 4, 42, -d - 1.4, cx + 4, 44, d + 1.4, stLight); foreach (int z in new[] { -1, 1 }) { double cz = z * (d - 1.6); for (int q = 0; q < U(12); q++) { double e = 2.6 * (1 - q / (double)U(12)); if (e < 0.3) e = 0.3; Bx(g, cx - e, 44 + q / u, cz - e, cx + e, 44 + (q + 1) / u, cz + e, q % U(3) == 0 ? stLight : st); } O(cx, 56.4, cz, 1.0, gold); }
                if (a.On("signs")) { int k = Max(1, U(0.95)); for (int i = 0; i < 4; i++) foreach (int side in new[] { 0, 2 }) { var p = g.At(0, 0, 0, side); int xx = side == 0 ? I(cx * u) : -I(cx * u), y0 = I((9.4 + i * 7.6) * u); p.Box(xx - 2 * k - k % 2, y0 - k, I((-d - 0.6) * u), xx + 2 * k + 1, y0 + 6 * k, I((-d - 0.6) * u) + 1, 0); Rune(p, xx - I(1.5 * k), y0, I((-d - 0.6) * u) + 1, i * 3 + (s > 0 ? 1 : 6) + seed, k, tone[3]); } }
            }
            Hang(0, top / 2, hw, top / 2, (x, y) => In(x, y, 0.4)); foreach (int z in new[] { -1, 1 }) { double cz = z * (d + 0.2); F(-3, top + 0.2, cz - 1.2, 3, top + 6, cz + 1.2, (x, y, zz) => { double q = Sqrt(x * x + Sq(y - top - 3)); return q < 1.7 ? tone[3] : q < 2.8 ? gold : 0; }); } Bx(g, -0.8, top + 7, -0.8, 0.8, top + 12, 0.8, stLight); Bx(g, -2.4, top + 9, -0.6, 2.4, top + 10.4, 0.6, stLight); if (a.On("lights")) foreach (int s in new[] { -1, 1 }) Brazier(s * (hw + 17.6), -5);
        }
        void Tree()
        {
            byte b0 = g.C(0x6b4a30), b1 = g.C(0x7f5a3b), b2 = g.C(0x553924), l0 = g.C(0x4f8a3c), l1 = g.C(0x6aa84c), l2 = g.C(0x3a6b2f), cap = g.C(0xc23a30), white = g.C(0xefe7d4); byte[] bark = { b0, b1, b2 }; Stairs(17 * w, 6); double Px(double t) => (t < 0.62 ? 17 + 2.6 * Sin(t * 5) : 17 + 2.6 * Sin(3.1) - Pow((t - 0.62) / 0.38, 1.5) * 18.6) * w; double Py(double t) => t < 0.62 ? t / 0.62 * 40 : 40 + 12.4 * Sin((t - 0.62) / 0.38 * PI / 2);
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { double lx = 0, ly = 0, lz = 0; int n = Max(24, I(34 * Sqrt(u))); for (int i = 0; i <= n; i++) { double t = i / (double)n, tw = t * 7.4 * s + k * PI / 2, r = 3.4 - 1.5 * t, wide = 3.0 * (1 - t * 0.35) + (t < 0.12 ? (0.12 - t) * 34 : 0), x = s * Px(t) + Cos(tw) * wide * s, y = Py(t) + (t > 0.62 ? Sin(tw) * wide * 0.7 : 0), z = Sin(tw) * wide; if (i > 0) R(lx, ly, lz, x, y, z, r * 0.78, r * 0.76, bark[k % 3]); lx = x; ly = y; lz = z; } }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 5; k++) { double t = k * 1.25 + 0.5 * s, l = 7 + 4 * Hash(k, s, seed), x0 = s * 17 * w; double qx = x0, qy = 3, qz = 0; for (int i = 1; i <= 6; i++) { double v = i / 6.0, x = x0 + Cos(t) * l * v, z = Sin(t) * l * v * 0.8, y = 3 * Pow(1 - v, 1.4) + 0.5; R(qx, qy, qz, x, y, z, 2.0 * (1 - v * 0.7), 1.8 * (1 - v * 0.7), bark[k % 3]); qx = x; qy = y; qz = z; } }
            void Leaves(double x, double y, double z, double r) => F(x - r, y - r * 0.7, z - r, x + r, y + r * 0.7, z + r, (px, py, pz) => { double dy = (py - y) / (r * 0.7), q = Sq((px - x) / r) + dy * dy + Sq((pz - z) / r); return q > 1 || q < 0.25 && r * u > 9 || g.Get((int)Floor(px * u), (int)Floor(py * u), (int)Floor(pz * u)) != 0 ? 0 : dy > 0.42 ? l1 : dy < -0.35 ? l2 : l0; }); Leaves(0, 57, 0, 9.4); foreach (int s in new[] { -1, 1 }) { Leaves(s * 9 * w, 56, 2 * s, 8.4); Leaves(s * 17 * w, 51, -1 * s, 8); Leaves(s * 22 * w, 44, 2, 6); R(s * 15 * w, 41, 0, s * 22 * w, 45, 2, 1.4, 1.0, b0); }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { double x = s * (6 + k * 5.2) * w, y0 = 51 - Abs(k - 1), len = 5 + 9 * Hash(k, s + 5, seed), z = (k % 2 == 0 ? -1 : 1) * 4.2; for (int q = 0; q < I(len * u); q++) { int yy = I(y0 * u) - q, xx = I(x * u) + (int)Round(Sin(q / (2.4 * u)) * 0.8 * u); g.Set(xx, yy, I(z * u), q % 3 == 0 ? l1 : l0); g.Set(I(x * u), yy, I(z * u), l0); } } double cy = 24, rx = 14.6 * w, ry = 24.6; Hang(0, cy, rx, ry, (x, y) => y > 0 && Sq(x / rx) + Sq((y - cy) / ry) < 1.05 || y > 0 && y < cy && Abs(x) < rx);
            if (a.On("lights")) { foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double x = s * (24 + k * 4 - (k == 2 ? 6 : 0)) * w, z = -6 + k * 2.4 - (k == 2 ? 6 : 0), h = 3.4 + 3 * Hash(k, s, seed + 2), r = 2.2 + 1.6 * Hash(k, s, seed + 4); R(x, 0, z, x, h, z, 0.9, 0.8, white); F(x - r, h - 0.4, z - r, x + r, h + r, z + r, (px, py, pz) => { double q = Sq((px - x) / r) + Sq((pz - z) / r) + Sq((py - h + 0.4) / (r * 0.9)); return q < 1 ? Hash((int)Floor(px * 0.9 + 50), (int)Floor(pz * 0.9 + 50), k) < 0.22 && q > 0.55 ? white : k == 1 ? tone[2] : cap : 0; }); } foreach (int s in new[] { -1, 1 }) { double x = s * 11.5 * w; R(x, 50, -5, x, 41, -5, 0.4, 0.4, b2); Bx(g, x - 1.8, 36, -6.8, x + 1.8, 41, -3.2, tone[4]); Bx(g, x - 2.2, 40.4, -7.2, x + 2.2, 41.4, -2.8, gold2); Bx(g, x - 2.2, 35.4, -7.2, x + 2.2, 36.4, -2.8, gold2); foreach (int qx in new[] { -1, 1 }) foreach (int qz in new[] { -1, 1 }) Bx(g, x + qx * 1.8 - 0.4, 36, -5 + qz * 1.8 - 0.4, x + qx * 1.8 + 0.4, 41, -5 + qz * 1.8 + 0.4, gold2); } } if (a.On("signs")) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) { double y = 12 + i * 8, t = y / 40 * 0.62; int k = Max(1, U(0.9)); int xx = I(s * Px(t) * u - 1.5 * k), yy = I(y * u); int z = I(-9 * u); while (z < 0 && g.Get(xx + k + k / 2, yy + 2 * k, z) == 0) z++; if (z < 0) Rune(g, xx, yy, z, i * 4 + s + seed + 3, k, tone[3], Max(2, U(1.4))); }
        }
        void Crystals()
        {
            double cy = 34, rx = 15 * w, ry = 23; Stairs(a.On("lights") ? 34 * w : 25 * w, 11); F(-25 * w, 0, -11, 25 * w, 15, 11, (x, y, z) => { double q = Sqrt(Sq(x / (25 * w)) + Sq(z / 11)), top = 15 * Pow(Max(0, 1 - q), 0.7) * (0.65 + 0.7 * Noise(x / 5 + 20, z / 5 + 20, seed)); if (y > top) return 0; double n = Noise(x / 4 + z / 6 + 30, y / 4 + 30, seed + 1); return n > 0.62 ? stLight : n < 0.30 ? stDark : st; });
            int n = 26; for (int i = 0; i < n; i++) { double t = (i + 0.5) / n * 2 * PI - PI / 2, ex = Cos(t) * rx, ey = cy + Sin(t) * ry; double nx = Cos(t) / rx, ny = Sin(t) / ry, l = Sqrt(nx * nx + ny * ny); nx /= l; ny /= l; double big = 0.6 + 0.9 * Hash(i, 1, seed), tz = (Hash(i, 2, seed) - 0.5) * 1.5, tl = (Hash(i, 3, seed) - 0.5) * 0.9; if (ny < -0.6) continue; double dx = nx - ny * tl, dy = ny + nx * tl + 0.25; Crystal(ex + nx * 1.2, ey + ny * 1.2, tz, dx, dy, tz * 0.5, 6 + 7 * big, 1.6 + 1.5 * big, tone[2], tone[3], tone[1]); if (i % 2 == 0) Crystal(ex + nx * 2, ey + ny * 2, -tz * 2, dx + 0.3 * ny, dy, -0.8 * Sign(tz + 0.01), 5 + 4 * big, 1.5 + big * 0.7, tone[3], tone[4], tone[2]); } for (int i = 0; i < 40; i++) { double t = i * 2 * PI / 40, t2 = (i + 1) * 2 * PI / 40; R(Cos(t) * (rx + 1.4), cy + Sin(t) * (ry + 1.4), 0, Cos(t2) * (rx + 1.4), cy + Sin(t2) * (ry + 1.4), 0, 2.3, 2.3, stDark); }
            Hang(0, cy, rx, ry, (x, y) => Sq(x / (rx + 0.6)) + Sq((y - cy) / (ry + 0.6)) < 1); if (a.On("lights")) foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 5; k++) { double x = s * (18 + 3.4 * k) * w, z = (k % 2 == 0 ? -1 : 1) * (4 + k); Crystal(x, 0, z, s * 0.3 * k * 0.4, 1, z * 0.03, 8 + 9 * Hash(k, s, seed + 8), 1.6 + 1.2 * Hash(k, s, seed + 9), tone[2], tone[3], tone[1]); }
        }
        void Cog(double cx, double cy, double z0, double z1, double r, int n, byte c, byte hub, double turn) { double th = Max(1.4, r * 0.15); F(cx - r - th, cy - r - th, z0, cx + r + th, cy + r + th, z1, (x, y, z) => { double dx = x - cx, dy = y - cy, q = Sqrt(dx * dx + dy * dy), t = Atan2(dy, dx) + turn, s = Frac(t / (2 * PI) * n); if (y < 0) return 0; if (q > r) return q < r + th && s > 0.25 && s < 0.75 ? c : 0; if (q < r * 0.24) return hub; if (q > r * 0.70) return c; double v = t / (2 * PI) * 5; v -= Round(v); return Abs(v) * 2 * PI * q / 5 < Max(1.0, r * 0.11) ? c : 0; }); }
        void Machine()
        {
            byte iron = g.C(0x5b5550), iron2 = g.C(0x47423f), brass = g.C(0xb98d3e), brass2 = g.C(0x8f6b30), rust2 = g.C(0x6f4230), rust3 = g.C(0xa3643f); double cy = 33, ro = 26, ri = 18.4; Stairs(30 * w, 11);
            Bx(g, -28 * w, 0, -10, 28 * w, 3, 10, iron2); Bx(g, -26 * w, 3, -9, 26 * w, 6, 9, rust); for (double x = -25; x < 26; x += 5) foreach (int z in new[] { -1, 1 }) Bx(g, x * w - 0.6, 4, z * 9 - 0.5, x * w + 0.6, 5.2, z * 9 + 0.5, brass); F(-ro * w, 0, -5, ro * w, cy + ro + 0.5, 5, (x, y, z) => { double px = x / w, q = Sqrt(px * px + Sq(y - cy)), t = Atan2(px, y - cy); if (q > ro || q < ri || y < 4) return 0; double s = Frac(t / (2 * PI) * 16 + 16); if (q < ri + 1.8) return brass; if (q > ro - 1.6) return Abs(z) > 3.6 ? 0 : iron; if (Abs(z) > 3.8) { double mid = (ri + ro) / 2; if (Abs(s - 0.5) < 0.09 && Abs(q - mid) < 1.0) return brass; return s < 0.05 || s > 0.95 ? iron2 : -1; } return (int)Floor(t / (2 * PI) * 16 + 16) % 3 == 0 ? rust2 : (int)Floor(t / (2 * PI) * 16 + 16) % 3 == 1 ? rust : rust3; });
            for (int i = 0; i < 6; i++) { double t = i * PI / 3 + PI / 6, x = Sin(t) * (ro + 0.4) * w, y = cy + Cos(t) * (ro + 0.4); if (y < 8) continue; F(x - 6, y - 6, -6.4, x + 6, y + 6, 6.4, (px, py, pz) => { double dx = px - x, dy = py - y, al = dx * Sin(t) + dy * Cos(t), o = Abs(dx * Cos(t) - dy * Sin(t)); return al > -5.6 && al < 3 && o < 3.4 ? Abs(pz) > 5.2 && o < 1.8 && al < -0.6 && al > -4.4 ? tone[3] : iron : 0; }); } Cog(-22 * w, 13, -9.4, -6, 9, 14, brass, iron2, 0.1); Cog(-33.4 * w, 24, -8.6, -5.6, 6.6, 11, copper, iron2, 0.3); Cog(23 * w, 12, -9.4, -6, 8, 13, copper, iron2, 0.2); Cog(13.4 * w, 7, -11.4, -9.2, 5, 9, brass2, iron2, 0); Cog(33 * w, 22, -8.6, -5.6, 6, 10, brass, iron2, 0.2); foreach (int s in new[] { -1, 1 }) { R(s * 33.2 * w, 23, -7, s * 33.2 * w, 23, 6, 1.4, 1.4, iron, true); R(s * 33.2 * w, 0, 3, s * 33.2 * w, 24, 3, 1.8, 1.8, iron2); }
            // coils with balls, pipes and a gauge
            foreach (int s in new[] { -1, 1 }) { double x = s * 37 * w; Bx(g, x - 4.4, 0, -1.4, x + 4.4, 4, 7.4, iron); Bx(g, Min(s * 26 * w, x), 0, 0, Max(s * 26 * w, x), 2.6, 6, iron2); Lathe(g, x * u, 3 * u, new[] { 4 * u, 2.4 * u, 30 * u, 2.4 * u }, rust2, 0, null); Lathe(g, x * u, 3 * u, new[] { 7 * u, 3.7 * u, 27 * u, 3.7 * u }, copper, 0, (y, t) => Frac(y / (2.6 * u)) < 0.5 ? copper : g.C(0x8c5230)); Lathe(g, x * u, 3 * u, new[] { 30 * u, 3 * u, 31.4 * u, 3 * u }, brass); if (a.On("lights")) { O(x, 34.4, 3, 3.6, tone[3]); double qx = x, qy = 36, qz = 3; for (int i = 1; i <= 5; i++) { double v = i / 5.0, tx = s * 21 * w, nx = x + (tx - x) * v + (i < 5 ? (Hash(i, s, seed) - 0.5) * 5 : 0), ny = 36 + (cy + 14 - 36) * v + (i < 5 ? (Hash(i, s, seed + 1) - 0.5) * 5 : 0), nz = 3 * (1 - v); R(qx, qy, qz, nx, ny, nz, 0.6, 0.6, tone[4]); qx = nx; qy = ny; qz = nz; } } else O(x, 34.4, 3, 3.4, brass); R(s * 9 * w, 5, 9.4, s * 9 * w, 11, 9.4, 1.6, 1.6, copper); R(s * 9 * w, 11, 9.4, s * 15 * w, 16, 5, 1.6, 1.6, copper); } F(-4, 5, -12, 4, 15, -8, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 10)); return q > 3.9 ? 0 : z < -10.6 ? q > 3 ? brass : Abs(x * 0.7 - (y - 10) * 0.7) < 0.5 && y > 9.6 ? tone[1] : g.C(0xeee6d0) : brass2; }); Bx(g, -2, 3, -10.6, 2, 7, -8, iron); Hang(0, cy, ri * w, ri, (x, y) => Sqrt(Sq(x / w) + Sq(y - cy)) < ri + 0.4);
        }
        void Mirror()
        {
            double cy = 35, rx = 15 * w, ry = 24, d = 2.4; F(-rx - 7, 0, -d, rx + 7, 66, d, (x, y, z) => { double t = Atan2((y - cy) / ry, x / rx), q = Sqrt(Sq(x / rx) + Sq((y - cy) / ry)), e = (q - 1) * Min(rx, ry) * (0.8 + 0.2 * Abs(Sin(t))); if (e < 0) return z > 0.9 && u > 0.5 ? stDark : 0; double edge = 4.0 + 0.9 * Cos(t * 24); if (e > edge) return 0; if (e < 1.0) return stLight; if (e > 1.4 && e < 2.2) return Abs(z) > d - 1.0 ? joint : st; double leaf = Frac(t / (2 * PI) * 24); return Abs(z) > d - 0.9 && e > 2.2 ? leaf < 0.5 ? stLight : st : st; });
            // crest, gems and lion feet
            F(-11, cy + ry - 0.6, -d - 0.8, 11, 66, d + 0.8, (x, y, z) => { double v = (y - cy - ry) / 9.4, ax = Abs(x), top = 9.4 * Pow(Max(0, 1 - ax / 11), 0.7) * (0.80 + 0.20 * Cos(ax * 1.25)); if (y - cy - ry > top) return 0; double q = Sqrt(x * x + Sq(y - cy - ry - 4.0)); return q < 1.9 ? tone[3] : q < 2.8 ? gold2 : top - (y - cy - ry) < 1.2 ? stLight : Abs(Sin(ax * 0.9 + v * 3)) < 0.2 ? stDark : st; }); foreach (var q in new[] { 0.0, PI, -PI / 4, -PI * 3 / 4, PI / 4, PI * 3 / 4 }) { double x = Cos(q) * (rx + 2.6), y = cy + Sin(q) * (ry + 2.6); O(x, y, -d, 1.5, tone[2]); O(x, y, d, 1.5, tone[2]); } foreach (int s in new[] { -1, 1 }) { double x = s * (rx + 6.6); Lathe(g, x * u, 0, Smooth(new[] { 1.4 * u, 1.6 * u, 6 * u, 1.5 * u, 10 * u, 2.4 * u, 14 * u, 1.3 * u, 28 * u, 1.6 * u, 36 * u, 2.4 * u, 40 * u, 1.2 * u, 43 * u, 1.9 * u }), st, 0, (y, t) => Abs(y - 10 * u) < 0.8 * u || Abs(y - 36 * u) < 0.8 * u ? stLight : st); O(x, 44.4, 0, 1.9, gold); R(x, 36, 0, s * (rx + 2), 36, 0, 1.4, 1.4, stLight); foreach (int z in new[] { -1, 1 }) { double qy = 5, qz = 0; for (int i = 1; i <= 6; i++) { double v = i / 6.0, y = 5 - 4 * v * v + 1.2 * Sin(v * PI), zz = z * 9.6 * v; R(x, qy, qz, x, y, zz, 1.5, 1.4, st); qy = y; qz = zz; } O(x, 1.2, z * 9.8, 1.6, stLight); } } R(-rx - 6, 5, 0, rx + 6, 5, 0, 1.2, 1.2, st); Hang(0, cy, rx, ry, (x, y) => Sq(x / rx) + Sq((y - cy) / ry) < 1.06);
        }
        void Ruin()
        {
            double hw = 15 * w, spring = 32, d = 5.4; Stairs(hw + 11, d + 2); double gone = 0.62; F(-hw - 10, 0, -d, hw + 10, 60, d, (x, y, z) =>
            {
                double ax = Abs(x), e, v; bool arch = y > spring; if (arch) { double q = Sqrt(Sq(x / hw * 15) + Sq(y - spring)), t = Atan2(y - spring, -x / hw * 15); e = q - 15; v = t / PI * 11; if (t / PI > gone + 0.06 * (Hash((int)Floor(z / 3 + 20), (int)Floor(e / 3), seed) - 0.5) && t / PI < 0.86) return 0; } else { e = ax - hw; v = y / 5.4; } if (e < 0 || e > 9.0) return 0; int i = (int)Floor(v); double rough = Hash(i, arch ? 7 : x > 0 ? 1 : 2, seed) * 1.5; if (e > 9.0 - rough || Abs(z) > d - 0.9 * Hash(i, 5, seed)) return 0; if (Frac(v) * 4.4 * u < 1 && u > 0.7) return joint; double k = Hash(i, arch ? 3 : x > 0 ? 4 : 9, seed); byte c = k < 0.3 ? stDark : k > 0.72 ? stLight : st; bool green = Noise(x / 5 + 30, y / 5 + z / 6 + 30, seed + 6) > 0.66 || y < 5 * Noise(x / 4 + 9, z / 4 + 9, seed); return green ? moss : c;
            }); if (a.On("signs")) { int k = Max(1, U(0.95)); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) foreach (int side in new[] { 0, 2 }) { var p = g.At(0, 0, 0, side); int xx = I((side == 0 ? 1 : -1) * s * (hw + 4.2) * u - 1.5 * k), yy = I((4 + i * 5.4 * 1.02) * u) + k / 2, z = I(-d * u) - 1; while (z < 0 && p.Get(xx + k, yy + 2 * k, z) == 0) z++; if (z < 0) Rune(p, xx, yy, z, i * 3 + s + seed + 2, k, tone[3], Max(1, U(1))); } }
            for (int i = 0; i < 6; i++) { double x = hw * (0.2 + 0.5 * i / 3.0) + (i > 3 ? 8 : 0), z = (i % 2 == 0 ? -1 : 1) * (8 + 3 * Hash(i, 1, seed)), s = 2.6 + 1.8 * Hash(i, 2, seed), t = Hash(i, 3, seed) * 3; F(x - s * 1.5, 0, z - s * 1.5, x + s * 1.5, s * 1.5, z + s * 1.5, (px, py, pz) => { double dx = px - x, dz = pz - z, lx = dx * Cos(t) + dz * Sin(t), lz = -dx * Sin(t) + dz * Cos(t); return Abs(lx) < s && Abs(lz) < s * 0.8 && py < s * 1.4 + lx * 0.25 ? py > s * 1.4 + lx * 0.25 - 1.0 && i % 2 == 0 ? moss2 : i % 3 == 0 ? stDark : st : 0; }); }
            Hang(0, 24, hw, 24, (x, y) => { if (y < 0 || Abs(x) > hw + 0.4 || y > spring && Sqrt(Sq(x / hw * 15) + Sq(y - spring)) > 15.4) return false; double tear = y - (46 - 0.55 * x) + 3 * Sin(x * 0.8 + seed); return tear < 4; });
        }
        void Serpent()
        {
            double cy = 34, R0 = 23, d = 5.6; byte s0 = g.C(0x3f6b4a), s1 = g.C(0x2f5139), s2 = g.C(0x8fb06a), s3 = g.C(0xcfc48a); if (a["stone"] > 1) { s0 = st; s1 = stDark; s2 = stLight; s3 = stLight; } Stairs(22, 9); Bx(g, -20, 0, -9, 20, 4, 9, stDark); Bx(g, -16, 4, -7, 16, 8, 7, st); Bx(g, -16, 7, -7.5, 16, 8, 7.5, stLight); if (a.On("signs")) { int k = Max(1, U(0.55)); for (int i = 0; i < 7; i++) foreach (int side in new[] { 0, 2 }) Rune(g.At(0, 0, 0, side), I((i - 3) * 4.4 * u - 1.5 * k), I(4.4 * u), I(-7 * u), i * 3 + seed, k, tone[3]); }
            double start = 0.62; F(-(R0 + 7) * w, 4, -d, (R0 + 7) * w, cy + R0 + 7, d, (x, y, z) => { double px = x / w, t = Atan2(px, y - cy) + start; t = Frac(t / (2 * PI) + 1); double q = Sqrt(px * px + Sq(y - cy)); double r = t < 0.10 ? 3.4 + t * 14 : 4.8 - 3.4 * Pow(Max(0, (t - 0.45) / 0.55), 1.6); double o = q - R0, e = Sqrt(o * o + z * z); if (e > r) return 0; double v = Atan2(z, o); if (Abs(v) > 2.25) return Frac(t * 60) < 0.25 ? s2 : s3; double a1 = t * 34 + v / PI * 2.5, a2 = t * 34 - v / PI * 2.5; double c1 = Abs(Frac(a1) - 0.5), c2 = Abs(Frac(a2) - 0.5); return c1 < 0.10 || c2 < 0.10 ? s1 : Abs(v) < 0.55 && ((int)Floor(a1) + (int)Floor(a2)) % 4 == 0 ? s2 : s0; });
            // the head bites the tail
            double ht = -start, hx = Sin(ht) * R0 * w, hy = cy + Cos(ht) * R0; double fx = -Cos(ht), fy = Sin(ht) * 1.0; double lx = fx * w, ly = fy; double ll = Sqrt(lx * lx + ly * ly); lx /= ll; ly /= ll; double ox = Sin(ht), oy = Cos(ht); F(hx - 14, hy - 14, -7, hx + 14, hy + 14, 7, (x, y, z) => { double dx = x - hx, dy = y - hy, al = dx * lx + dy * ly, up = dx * ox + dy * oy; if (al < -3.4 || al > 11.6) return 0; double k = Clamp((al + 3.4) / 15, 0, 1), wide = 5.6 * (k < 0.35 ? 0.80 + k * 0.6 : 1.01 - Pow((k - 0.35) / 0.65, 2) * 0.46); bool upper = up > 0.2, jaw = up < -1.0 && al < 9.6; double h = upper ? 4.6 * (1 - Pow(k, 2.2) * 0.45) : 4.0 * (1 - k * 0.35); if (al < 2.4) { return Sq(z / wide) + Sq(up / h) < 1 ? s0 : 0; } if (!upper && !jaw) return Abs(z) < 2.2 && Sq(z / wide) + Sq(up / 4) < 1 ? tone[1] : 0; if (Sq(z / wide) + Sq(up / h) >= 1) return 0; return upper && up > h * 0.5 && Abs(z) < 1.2 ? s2 : jaw ? s3 : up < 1.0 && al > 3.4 && Frac(al * 0.5) < 0.4 && Abs(z) > wide * 0.6 ? g.C(0xf1ead6) : s0; });
            foreach (int s in new[] { -1, 1 }) { double ex = hx + lx * 4.4 + ox * 2.6, ey = hy + ly * 4.4 + oy * 2.6; O(ex, ey, s * 4.0, 1.5, tone[4]); O(ex + lx * 0.4, ey, s * 4.9, 0.7, black); R(hx + lx * 0.4 + ox * 3.4, hy + ly * 0.4 + oy * 3.4, s * 2.4, hx - lx * 5 + ox * 7.6, hy - ly * 5 + oy * 7.6, s * 4, 1.2, 0.5, s3); } Hang(0, cy, (R0 - 3) * w, R0 - 3, (x, y) => Sqrt(Sq(x / w) + Sq(y - cy)) < R0 - 1 && y > 8); if (a.On("lights")) foreach (int s in new[] { -1, 1 }) Brazier(s * (R0 + 10) * w, -3);
        }
        void Ivy()
        {
            if (!g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; byte l0 = g.C(0x4d7d38), l1 = g.C(0x67994a); for (int i = 0; i < 9; i++) { double x = x0 + (x1 - x0) * (Hash(i, 1, seed) < 0.5 ? 0.04 + 0.26 * Hash(i, 2, seed) : 0.70 + 0.26 * Hash(i, 2, seed)), len = (y1 - y0) * (0.2 + 0.55 * Hash(i, 3, seed)); int side = i % 3 == 2 ? 1 : -1; int top = I(y0 + (y1 - y0) * (0.35 + 0.6 * Hash(i, 4, seed))); for (double q = 0; q < len; q += 0.5) { int px = I(x + Sin(q / (4 * u) + i) * 2.0 * u), py = I(top - q); int z = side < 0 ? z0 - 1 : z1 + 1; bool hit = false; for (int k = 0; k <= z1 - z0 + 1; k++) { if (g.Get(px, py, z - side) != 0) { hit = true; break; } z -= side; } if (!hit) continue; byte seen = g.Get(px, py, z - side); if (seen == tone[0] || seen == tone[1] || seen == tone[2] || seen == tone[3] || seen == tone[4]) continue; g.Set(px, py, z, l0); if (Hash((int)(q * 2), i, seed) < 0.55) { int s = Hash((int)(q * 2), i, 5) < 0.5 ? -1 : 1, m = U(0.8); for (int k = 1; k <= m; k++) if (g.Get(px + s * k, py, z - side) != 0) g.Set(px + s * k, py, z, l1); } } }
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
    // ---- signs ----
    static readonly string[] Signs = { "#.#,##.,#.#,##.,#..", ".#.,#.#,#.#,#.#,#.#", "#..,##.,#.#,##.,#..", "##.,#.#,##.,#.#,#.#", "..#,.#.,#..,.#.,..#", "#.#,#.#,.#.,#.#,#.#", "##.,#.#,##.,#..,#..", "#.#,###,#.#,###,#.#", ".#.,.##,##.,.#.,.#.", ".#.,###,#.#,.#.,.#.", "#..,##.,.##,..#,..#", "#.#,###,###,#.#,#.#", ".#.,#.#,.#.,#.#,#.#", "###,#..,##.,#..,###" };
    /// <summary>A rune 3 by 5 dots with its lower right corner (seen from the front) at x, y; it is drawn on what is already there.</summary>
    static void Rune(Pen g, int x, int y, int z, int which, int size, byte c, int deep = 1)
    {
        var rows = Signs[((which % Signs.Length) + Signs.Length) % Signs.Length].Split(',');
        for (int r = 0; r < 5; r++) for (int q = 0; q < 3; q++) if (rows[r][q] == '#') g.Box(x + (2 - q) * size, y + (4 - r) * size, z, x + (3 - q) * size, y + (5 - r) * size, z + deep, c);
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
