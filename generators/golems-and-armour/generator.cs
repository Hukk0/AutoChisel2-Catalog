using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class GolemGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 32, 48, 40, 36, 36, 44, 32, 30, 32, 30, 30, 32, 28, 28 };
    public string Name => "Golem";
    public string DisplayName => Lang.L("Golems, automatons, armour", "Големы, автоматоны, доспехи");
    public string Description => Lang.L(
        "Guards for halls and gates: a bronze automaton, a battle machine, stone, furnace, crystal and wooden golems, knight and samurai armour, a clay warrior, a skeleton, a tin robot, a scarecrow, a snowman. Pose, weapon, base and colours are chosen. Height in voxels, 16 per block.",
        "Стражи залов и ворот: бронзовый автоматон, боевая машина, каменный, печной, кристальный и древесный големы, рыцарские и самурайские доспехи, глиняный воин, скелет, жестяной робот, пугало, снеговик. Поза, оружие, подставка и цвета на выбор. Высота в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Automaton|Bronze automaton|Бронзовый автоматон", "Mech|Battle machine|Боевая машина", "Stone|Stone golem|Каменный голем", "Furnace|Furnace golem|Печной голем", "Crystal|Crystal golem|Кристальный голем", "Wood|Wood guardian|Древесный страж", "Knight|Knight armour|Рыцарские доспехи", "Samurai|Samurai armour|Самурайские доспехи",
        "Clay|Terracotta warrior|Терракотовый воин", "Skeleton|Skeleton warrior|Скелет-воин", "Robot|Tin robot|Жестяной робот", "Scarecrow|Scarecrow|Пугало", "Snowman|Snowman|Снеговик", "Dummy|Training dummy|Тренировочный манекен" };
    static readonly string[] Mats = { "Auto|Auto|Авто", "Bronze|Bronze|Бронза", "Steel|Steel|Сталь", "Black|Black iron|Чёрное железо", "Rust|Rusty iron|Ржавое железо", "Copper|Green copper|Зелёная медь", "Gold|Gold|Золото", "Granite|Grey stone|Серый камень", "Sand|Sandstone|Песчаник", "Basalt|Basalt|Базальт", "Clay|Clay|Глина", "White|White|Белый" };
    static readonly int[] MatRgb = { 0xa97a3c, 0x9aa2ad, 0x45484f, 0x8c5434, 0x5c9484, 0xd2a13e, 0x8c8a86, 0xc3a273, 0x4b4a50, 0xb06a45, 0xdcdad4 };
    static readonly string[] Glows = { "Teal|Teal|Бирюзовый", "Red|Red|Красный", "Amber|Amber|Янтарный", "Green|Green|Зелёный", "Violet|Violet|Фиолетовый", "Blue|Blue|Синий", "Off|Gone out|Погасший" };
    static readonly int[] GlowRgb = { 0x42d6cc, 0xe8432f, 0xf7a62c, 0x7fdc4e, 0xb068f0, 0x4f9bff, 0x26272b };
    static readonly string[] Cloths = { "Auto|Auto|Авто", "Red|Red|Красный", "Blue|Blue|Синий", "Green|Green|Зелёный", "Yellow|Yellow|Жёлтый", "Black|Black|Чёрный", "White|White|Белый", "Violet|Violet|Фиолетовый" };
    static readonly int[] ClothRgb = { 0xa62f2b, 0x2f5796, 0x3f7a45, 0xd6a234, 0x33323a, 0xe6e0d2, 0x774a97 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("height", "Height, voxels (0: as in life)", "Высота, вокс. (0: как в жизни)", 0, 0, 320), Menu("pose", "Pose", "Поза", new[] { "Auto|Auto|Авто", "Stand|Standing|Стоит", "Guard|Hands on the weapon|Руки на оружии", "Raise|Raised arm|Рука поднята", "Walk|Walking|Идёт" }),
        Menu("weapon", "In the hands", "В руках", new[] { "Auto|Auto|Авто", "None|Nothing|Ничего", "Sword|Sword|Меч", "Hammer|Hammer|Молот", "Axe|Battle axe|Секира", "Halberd|Halberd|Алебарда", "Shield|Sword and shield|Меч и щит", "Lantern|Lantern|Фонарь", "Banner|Banner|Знамя" }),
        Menu("metal", "Material", "Материал", Mats), Menu("cloth", "Cloth, plume, leaves", "Ткань, плюмаж, листва", Cloths), Menu("glow", "Eyes and core", "Глаза и ядро", Glows), Menu("base", "Base", "Подставка", new[] { "Slab|Stone slab|Плита", "Pedestal|Granite pedestal|Гранитный постамент", "Rock|Rock|Скала", "Arch|Ruined arch|Разрушенная арка", "None|None|Нет" }),
        new ShapeParameter { Id = "text", Label = Lang.L("Plaque", "Табличка"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" }, Check("cape", "Cloak", "Плащ", false), Slider("wide", "Build, %", "Плотность сложения, %", 100, 75, 140), Slider("worn", "Rust, damage, %", "Ржавчина, повреждения, %", 0, 0, 100), Check("moss", "Moss", "Мох", false), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Maker(new Args(p, Parameters)).Build();

    struct V { public double x, y, z; public V(double x, double y, double z) { this.x = x; this.y = y; this.z = z; } public static V operator +(V a, V b) => new V(a.x + b.x, a.y + b.y, a.z + b.z); public static V operator -(V a, V b) => new V(a.x - b.x, a.y - b.y, a.z - b.z); public static V operator *(V a, double k) => new V(a.x * k, a.y * k, a.z * k); public double Len => Sqrt(x * x + y * y + z * z); }

    sealed class Maker
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, seed, pose, weapon, rgb, glowRgb; readonly double u, w; readonly byte m0, m1, m2, m3, b0, b1, eye, eye2, c0, c1, c2, black, steel, steel2, st, st1, st2; readonly byte[] wood; readonly V[] Sh = new V[2], El = new V[2], Ha = new V[2], Hi = new V[2], Kn = new V[2], Fo = new V[2];
        public Maker(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; u = a.Life("height", 16, LifeSize) / 100.0; w = a["wide"] / 100.0; int m = a["metal"]; if (m == 0) m = new[] { 1, 2, 7, 3, 2, 1, 2, 3, 10, 11, 2, 1, 11, 2 }[kind]; rgb = MatRgb[m - 1]; m0 = g.C(rgb); m1 = g.C(Tint(rgb, m == 3 || m == 9 ? 1.34 : 1.16)); m2 = g.C(Tint(rgb, 0.80)); m3 = g.C(Tint(rgb, 0.54)); bool warm = m == 1 || m == 4 || m == 6; b0 = g.C(warm && kind < 2 ? 0x4c4843 : 0xc99a3f); b1 = g.C(warm && kind < 2 ? 0xdcb56a : 0xe2bb62); int gl = a["glow"]; glowRgb = GlowRgb[gl]; eye = g.C(glowRgb); eye2 = g.C(gl == 6 ? 0x3a3c42 : Blend(glowRgb, 0xffffff, 0.45));
            int c = a["cloth"]; if (c == 0) c = new[] { 1, 1, 3, 1, 7, 3, 1, 1, 5, 1, 1, 2, 1, 1 }[kind]; int cr = ClothRgb[c - 1]; c0 = g.C(cr); c1 = g.C(Tint(cr, c == 5 ? 1.4 : 1.18)); c2 = g.C(Tint(cr, 0.76)); black = g.C(0x232226); steel = g.C(0xb6bdc7); steel2 = g.C(0x8d959f); st = g.C(0x85827d); st1 = g.C(0x98958f); st2 = g.C(0x6c6a66); wood = g.Wood(0x7a5632);
            weapon = a["weapon"]; if (weapon == 0) weapon = new[] { 1, 1, 1, 3, 1, 1, 2, 1, 5, 6, 1, 1, 1, 1 }[kind]; pose = a["pose"]; if (pose == 0) pose = kind == 6 ? 2 : 1; if (pose == 2 && (weapon == 5 || weapon == 7 || weapon == 8 || weapon == 1)) pose = 1;
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));
        static double Frac(double v) => v - Floor(v);
        static V P(double x, double y, double z) => new V(x, y, z);
        static V Mix(V a, V b, double t) => a + (b - a) * t;
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void R(V p, V q, double r0, double r1, byte c, bool flat = false) => R(p.x, p.y, p.z, q.x, q.y, q.z, r0, r1, c, flat);
        void O(double x, double y, double z, double r, byte c) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, r * u), Max(0.8, r * u), c);
        void O(V p, double r, byte c) => O(p.x, p.y, p.z, r, c);
        void Lt(double x, double z, byte c, Func<double, double, byte> paint, params double[] v) { for (int i = 0; i < v.Length; i++) v[i] *= u; Lathe(g, x * u, z * u, v, c, 0, paint == null ? null : (y, t) => paint(y / u, t)); }

        // the frame along a line: along, to the side, to the front
        static void Axes(V d, out V s, out V f) { s = P(1 - d.x * d.x, -d.x * d.y, -d.x * d.z); if (s.Len < 0.25) s = P(-d.z * d.x, -d.z * d.y, 1 - d.z * d.z); s = s * (1 / s.Len); f = P(-(d.y * s.z - d.z * s.y), -(d.z * s.x - d.x * s.z), -(d.x * s.y - d.y * s.x)); }
        /// Plate or tube between two points, half sizes at both ends; paint(t 0..1, side -1..1, front -1..1); cut: chamfer, below 0 round.
        void Limb(V p, V q, double w0, double d0, double w1, double d1, Func<double, double, double, byte> paint, double cut = 0.45)
        {
            V d = q - p; double l = Max(1e-6, d.Len); d = d * (1 / l); Axes(d, out V s, out V f); double least = 0.56 / u; w0 = Max(w0, least); w1 = Max(w1, least); d0 = Max(d0, least); d1 = Max(d1, least); double m = Max(Max(w0, w1), Max(d0, d1)) * 1.45; F(Min(p.x, q.x) - m, Min(p.y, q.y) - m, Min(p.z, q.z) - m, Max(p.x, q.x) + m, Max(p.y, q.y) + m, Max(p.z, q.z) + m, (x, y, z) => { x -= p.x; y -= p.y; z -= p.z; double t = (x * d.x + y * d.y + z * d.z) / l; if (t < 0 || t > 1) return 0; double a0 = (x * s.x + y * s.y + z * s.z) / (w0 + (w1 - w0) * t), a1 = (x * f.x + y * f.y + z * f.z) / (d0 + (d1 - d0) * t), q0 = Abs(a0), q1 = Abs(a1); if (q0 > 1 || q1 > 1 || (cut < 0 ? a0 * a0 + a1 * a1 > 1 : q0 + q1 > 2 - cut)) return 0; return paint(t, a0, a1); });
        }
        void Limb(V p, V q, double w0, double d0, double w1, double d1, byte c, double cut = 0.45) => Limb(p, q, w0, d0, w1, d1, (t, s, f) => c, cut);
        // a small thing described in the frame of a line: along, side, front
        void Local(V o, V d, double size, Func<double, double, double, int> f) { d = d * (1 / d.Len); Axes(d, out V s, out V r); F(o.x - size, o.y - size, o.z - size, o.x + size, o.y + size, o.z + size, (x, y, z) => { x -= o.x; y -= o.y; z -= o.z; return f(x * d.x + y * d.y + z * d.z, x * s.x + y * s.y + z * s.z, x * r.x + y * r.y + z * r.z); }); }
        Func<double, double, double, byte> Rim(byte c, byte e, double k = 0.12) => (t, s, f) => t < k || t > 1 - k ? e : c;
        Func<double, double, double, byte> Rows(byte c, byte e, double n) => (t, s, f) => Frac(t * n) < 0.3 ? e : c;
        // disc with teeth; axis 0 along x, 2 along z
        void Gear(double x, double y, double z, int axis, double r, double th, int teeth, byte c, byte hub) { F(x - (axis == 0 ? th : r + 1), y - r - 1, z - (axis == 2 ? th : r + 1), x + (axis == 0 ? th : r + 1), y + r + 1, z + (axis == 2 ? th : r + 1), (px, py, pz) => { double p = axis == 0 ? pz - z : px - x, q = Sqrt(p * p + Sq(py - y)), t = Atan2(py - y, p) / (2 * PI) * teeth; return q < r * 0.34 ? hub : q < r || q < r + 1.1 && Frac(t) < 0.5 ? c : 0; }); }

        // where the elbow or the knee is, bent towards a side
        static V Bend(V p, V q, double l0, double l1, V to) { V d = q - p; double l = Min(d.Len, l0 + l1 - 0.05); if (d.Len < 1e-6) return p; V n = d * (1 / d.Len); double k = (l0 * l0 - l1 * l1 + l * l) / (2 * l), h = Sqrt(Max(0, l0 * l0 - k * k)); V o = to - n * (to.x * n.x + to.y * n.y + to.z * n.z); o = o * (1 / Max(1e-6, o.Len)); return p + n * k + o * h; }
        void Skeleton(double hw, double hy, double fw, double sw, double sy, double la, double lf, double ankle = 5, double front = 14)
        {
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1, st = pose == 4 ? s * 9 : 0; Hi[i] = P(s * hw, hy, 0); Fo[i] = P(s * fw, ankle + (pose == 4 && s < 0 ? 0 : 0), -st); double leg = (hy - ankle) * (pose == 4 ? 0.53 : 0.505); Kn[i] = Bend(Hi[i], Fo[i], leg, leg, P(s * 0.1, 0, -1)); Sh[i] = P(s * sw, sy, 0); V h; double all = la + lf; if (pose == 2) h = P(s * 2.0, sy - all * 0.60 + (s > 0 ? 3.4 : 0), -front); else if (pose == 3 && s > 0) h = Sh[i] + P(s * 8, all * 0.86, -6); else if (pose == 3) h = P(s * (sw + 1), sy - all * 0.80, -6); else if (pose == 4) h = Sh[i] + P(s * 3, -all * 0.92, st * 1.1); else h = Sh[i] + P(s * 4, -all * 0.95, weapon > 4 && s > 0 && weapon != 7 ? -7 : -3); Ha[i] = h; El[i] = Bend(Sh[i], h, la, lf, pose == 2 ? P(s, -0.5, 0.2) : pose == 3 && s > 0 ? P(s, -0.2, 0.3) : P(s * 0.55, 0, 1)); Ha[i] = El[i] + (h - El[i]) * (Min(lf, (h - El[i]).Len) / Max(1e-6, (h - El[i]).Len)); }
        }

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)(Pow(a.Life("height", 16, LifeSize), 3) * 0.10 * w)); Base(); switch (kind) { case 0: Automaton(); break; case 1: Mech(); break; case 2: Stone(); break; case 3: Furnace(); break; case 4: Crystal(); break; case 5: Treant(); break; case 6: Knight(); break; case 7: Samurai(); break; case 8: Clay(); break; case 9: Bones(); break; case 10: Robot(); break; case 11: Scarecrow(); break; case 12: Snowman(); break; default: Dummy(); break; }
            if (kind != 7 && kind < 11) Weapon(); int worn = a["worn"]; if (worn > 0) { if (kind < 2 || kind == 3 || kind == 6 || kind == 10 || kind == 9 || kind == 7) Rust(worn / 100.0); else Erode(g, u, worn / 100.0 * 0.8, seed, c => c == eye || c == eye2 || c == st || c == st1 || c == st2, 0); } if (a.On("moss")) Overgrow(g, u * 1.1, seed, g.C(0x5f8240), g.C(0x78994c), c => c == eye || c == eye2 || c == b1 || c == black); Level(g.S); Crumbs(g.S, worn > 0 ? 30 : 12); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        void Rust(double k)
        {
            if (!g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; byte r0 = g.C(0x8f4f2c), r1 = g.C(0x6f3b23); for (int x = x0; x <= x1; x++) for (int y = Max(0, y0); y <= y1; y++) for (int z = z0; z <= z1; z++) { byte c = g.Get(x, y, z); if (c == 0 || c != m0 && c != m1 && c != m2 && c != steel && c != steel2) continue; double n = Noise(x / (3.6 * u) + 70, y / (5.0 * u) + z / (3.8 * u) + 70, seed + 5); if (n > 0.92 - k * 0.55) g.Set(x, y, z, n > 1.02 - k * 0.42 ? r1 : r0); }
        }

        void Base()
        {
            int b = a["base"]; if (b == 4) return; double fz = kind == 7 ? 10 : 0; double r = (kind == 7 ? 21 : kind == 11 || kind == 13 ? 15 : kind == 12 ? 25 : pose == 4 ? 22 : 19) * Max(1, w * 0.95 + 0.05) + (kind == 2 || kind == 3 ? 5 : 0); string text = a.Text("text"); void Plaque(double y, double z, double hw) { if (text.Length == 0) return; Bx(-hw, y - 4.4, z - 1, hw, y + 4.4, z, black); Bx(-hw + 0.8, y - 3.6, z - 1.0 - 0.6 / u, hw - 0.8, y + 3.6, z - 0.6, g.C(0x3a3b42)); var lines = Layout(text, (2 * hw - 2.4) * u, U(1), out int size); int all = 0; foreach (var q in lines) all += (q.Length + 1) * size; int yy = I(y * u) + all / 2; foreach (var q in lines) { int tw = q[0].Length * size, x0 = I(tw / 2.0); for (int i = 0; i < q.Length * size; i++) for (int j = 0; j < tw; j++) if (q[i / size][j / size] == '#') { int pz = I((z - 2) * u) - 2; while (pz < I(z * u) && g.Get(x0 - 1 - j, yy - 1 - i, pz) == 0) pz++; g.Set(x0 - 1 - j, yy - 1 - i, pz, b1); } yy -= (q.Length + 1) * size; } }
            if (b == 0) { Bx(-r, -4, -r * 0.9 - fz, r, -1, r * 0.8, st2); Bx(-r + 1, -1, -r * 0.9 - fz + 1, r - 1, 0, r * 0.8 - 1, st1); if (text.Length > 0) { Bx(-r, -12, -r * 0.9 - fz, r, -4, r * 0.8, st); Plaque(-7.2, -r * 0.9 - fz, r * 0.8); } }
            else if (b == 1) { double f = -r * 0.9 - fz; Bx(-r - 2, -26, f - 2, r + 2, -22, r * 0.8 + 2, st2); Bx(-r, -22, f, r, -4, r * 0.8, st); Bx(-r - 1.6, -4, f - 1.6, r + 1.6, 0, r * 0.8 + 1.6, st1); Bx(-r - 0.8, -22, f - 0.8, r + 0.8, -20.4, r * 0.8 + 0.8, st1); foreach (int s in new[] { -1, 1 }) { Bx(s * (r - 2) - 0.9, -17, f - 0.4 - 0.4 / u, s * (r - 2) + 0.9, -8, f + 0.8, eye); Bx(s * r - 0.6, -17, -6, s * r + 0.6, -8, -4.4, eye); Bx(s * r - 0.6, -17, 3, s * r + 0.6, -8, 4.6, eye); } Plaque(-13, f, r * 0.80); }
            else { double R0 = r + (b == 3 ? 16 : 6); F(-R0 - 3, -14, -r - 5 - fz * 1.3, R0 + 3, 0, r + 4, (x, y, z) => { double q = Sqrt(Sq(x / R0) + Sq((z + fz * 0.6) / (r + 2 + fz * 0.6))), t = Atan2(z, x), e = 1 + 0.07 * Sin(t * 4 + seed) + 0.05 * Sin(t * 9) + (y < -6 ? 0.08 : 0) - (y > -1.4 ? 0.05 : 0); if (q > e) return 0; double n = Noise(x / 7 + 40, z / 7 + y / 5 + 40, seed); return y > -1.4 ? n > 0.62 ? st : st1 : n > 0.66 ? st1 : n < 0.3 ? st2 : st; }); if (text.Length > 0) { Bx(-r * 0.8, -11.6, -r - 6 - fz, r * 0.8, -1.6, -r + 6, st2); Plaque(-6.6, -r - 6 - fz, r * 0.72); } if (b == 3) Arch(r + 7); }
        }
        // two broken pillars and a lintel behind the figure
        void Arch(double x0)
        {
            double top = 112, z0 = 1, z1 = 14; foreach (int s in new[] { -1, 1 }) { double y = 0; int i = 0; while (y < top - 14) { double h = 8 + 7 * Hash(i, s + 3, seed); if (y + h > top - 14) h = top - 14 - y; double o = 2.4 * (Hash(i, s + 5, seed) - 0.5), d = 2 * (Hash(i, s + 7, seed) - 0.5), wd = 6.2 + 1.4 * Hash(i, s + 9, seed); byte c = i % 3 == 0 ? st2 : i % 3 == 1 ? st : st1; Limb(P(s * x0 + o, y, (z0 + z1) / 2 + d), P(s * x0 + o, y + h, (z0 + z1) / 2 + d), wd, 6.4, wd, 6.4, c, 0.24); y += h; i++; } } for (int i = 0; i < 5; i++) { double t = (i + 0.5) / 5, x = -x0 - 8 + (2 * x0 + 16) * t, hw = (x0 + 8) / 5 + 0.4, up = i == 0 || i == 4 ? 0 : i == 2 ? 7 : 4.6; if (a["worn"] > 40 && i == 3) continue; Limb(P(x, top - 15 + up * 0.7, (z0 + z1) / 2), P(x, top - 1 + up, (z0 + z1) / 2), hw, 7.2, hw, 7.2, i % 2 == 0 ? st : st1, 0.2); } Bx(-6, top - 13, z0 - 1.4, 6, top + 1, z1 + 1, st2); int k = U(1.6); Rune(g, -I(1.5 * k), I((top - 6) * u - 2.5 * k), I((z0 - 1.4) * u), seed, k, eye, Max(1, U(0.7)));
        }

        // ---- machines ----
        void Automaton()
        {
            Skeleton(7.6 * w, 42, 8.8 * w, 17.4 * w, 73, 17, 17); double k = w; for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; Limb(Hi[i], Kn[i], 2.7, 2.7, 2.7, 2.7, Rows(m0, m2, 4), -1); R(Kn[i] + P(-3.4, 0, 0), Kn[i] + P(3.4, 0, 0), 4, 4, b0, true); R(Kn[i] + P(-4.2, 0, 0), Kn[i] + P(4.2, 0, 0), 1.6, 1.6, b1, true); Limb(Kn[i] + P(0, -1.6, 0), Fo[i] + P(0, -1, 0), 3.2, 3.4, 5.4, 5.8, (t, p, q) => t > 0.86 || Abs(t - 0.42) < 0.05 ? b0 : m0, -1); Limb(Fo[i] + P(0, -1, -1.4), Fo[i] + P(0, -5, -2), 4.4, 6.2, 5.6, 8.6, (t, p, q) => t > 0.7 ? m2 : q > 0.45 ? b0 : m0, 0.5); }
            Limb(P(0, 47.6, 0), P(0, 39.6, 0), 9.4 * k, 6.8, 6.4 * k, 5, Rim(m0, m2, 0.16), 0.5); Lt(0, 0, m2, (y, t) => Frac(y * 0.5) < 0.5 ? m3 : m2, 47, 5.4 * k, 52, 5.4 * k); double r = 14 * k; byte Hoop(double y, double t, byte c) => Frac(t / (2 * PI) * 16) < 0.24 && Frac(y * 0.42) < 0.7 ? b1 : b0; Lt(0, 0, m0, (y, t) => y > 54.6 && y < 57.2 || y > 71.4 && y < 74 ? Hoop(y, t, m0) : Frac(t / (2 * PI) * 8 + 0.03) < 0.05 && r * u > 7 ? m2 : m0, 50.6, r * 0.62, 54, r * 0.88, 60, r, 68, r, 74, r * 0.90, 78.6, r * 0.62, 80.6, r * 0.40);
            // a round window with the glowing heart behind bars
            F(-8, 56, -r - 2, 8, 72, -r + 5, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 64)); if (q > 6.6 || z > -r + 4.2) return 0; if (q > 5.0) return z < -r - 1.2 ? 0 : Frac(Atan2(y - 64, x) / (2 * PI) * 8 + 0.06) < 0.13 ? b1 : b0; if (z < -r - 0.4) return -1; return z < -r + 0.7 && z > -r - 0.4 ? Abs(x) < Max(0.4, 0.5 / u) || Abs(y - 64) < Max(0.4, 0.5 / u) ? b0 : -1 : z > -r + 1.4 ? q < 2.6 ? eye2 : eye : -1; }); 
            Bx(-7, 55, r - 2.4, 7, 74, r + 4, m2); Bx(-6, 57, r + 4, 6, 72, r + 4.8, m0); foreach (int s in new[] { -1, 1 }) { Lt(s * 4.4, r + 1.4, b0, null, 74, 2.0, 91, 2.0, 91, 2.8, 93.4, 2.8); Lt(s * 4.4, r + 1.4, m3, null, 93.4, 1.8, 94, 1.8); if (a["glow"] != 6) { byte sm = g.C(0xd9dadd); O(s * 4.4, 96, r + 1.4, 1.9, sm); O(s * 4.4 + 1, 99, r + 2.6, 2.5, sm); } }
            Lt(0, 0, m2, null, 79.6, 5, 82, 5); Lt(0, 0, b0, null, 81.6, 8, 83.2, 8); Lt(0, 0, m0, (y, t) => Abs(y - 90.4) < 0.7 ? b0 : m0, 83.2, 6.8, 90, 6.8, 94, 5.2, 96.6, 2.6, 97.4, 1.2); Lt(0, 0, b1, null, 97, 1.0, 100, 0.6); O(0, 100.4, 0, 1.0, eye); foreach (int s in new[] { -1, 1 }) { double er = s > 0 ? 3.1 : 2.5; F(s * 3.2 - 4, 84, -9.0, s * 3.2 + 4, 92, -2, (x, y, z) => { double q = Sqrt(Sq(x - s * 3.2) + Sq(y - 88)); return q > er ? 0 : q > er - Max(0.7, 0.9 / u) ? b1 : z < -7.6 ? 0 : q < er * 0.4 ? eye2 : eye; }); } F(-3.4, 83.4, -7.6, 3.4, 85.4, -5, (x, y, z) => Sqrt(x * x + z * z) < 7.0 ? Frac(x * 0.62 + 0.25) < 0.5 ? m3 : b0 : 0);
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; R(s * (r - 3), 73, 0, s * 17.4 * k, 73, 0, 3, 3, m2); O(Sh[i], 5.6, m0); Limb(Sh[i] + P(0, 6, 0), Sh[i] + P(s * 0.4, 1.6, 0), 3.0, 3.0, 6.2, 6.4, Rim(m1, b0, 0.3), -1); Limb(Mix(Sh[i], El[i], 0.2), El[i], 2.6, 2.6, 2.6, 2.6, Rows(m0, m2, 4), -1); O(El[i], 3.6, b0); Gear(El[i].x + s * 3.2, El[i].y, El[i].z, 0, 3.0, 0.9, 8, b1, m3); Limb(Mix(El[i], Ha[i], 0.18), Mix(El[i], Ha[i], 0.92), 3.4, 3.4, 4.6, 4.6, (t, p, q) => t > 0.84 || Abs(t - 0.3) < 0.06 ? b0 : m0, -1); Hand(i, m2, 3.4); }
        }
        // a fist, or an open claw when it holds nothing
        void Hand(int i, byte c, double r)
        {
            V d = Ha[i] - El[i]; d = d * (1 / Max(0.1, d.Len)); O(Ha[i], r, c); if (Holds(i)) return; Axes(d, out V s, out V f); foreach (double q in new[] { -0.7, 0, 0.7 }) { V p = Ha[i] + s * (q * r * 1.1) + f * (r * 0.4); R(p, p + d * (r * 1.3), r * 0.36, r * 0.36, c); R(p + d * (r * 1.3), p + d * (r * 2.0) - f * (r * 0.5), r * 0.34, r * 0.28, c); } V th = Ha[i] - f * (r * 0.7); R(th, th + d * (r * 1.3), r * 0.36, r * 0.3, c);
        }
        bool Holds(int i) => weapon != 1 && (i == 0 || pose == 2 || weapon == 6);

        void Mech()
        {
            double k = w; Skeleton(8.4 * k, 47, 10.4 * k, 20 * k, 78, 17, 18, 8); for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; V n = Kn[i], f = Fo[i]; Limb(Hi[i], n, 4.4, 5.2, 3.6, 4.2, (t, p, q) => q > 0.4 && Abs(p) < 0.35 ? m2 : m0, 0.4); R(n + P(-4.4, 0, 0), n + P(4.4, 0, 0), 3.4, 3.4, m3, true); Limb(n + P(0, -2, 0.6), f + P(0, 0, 0.6), 4.2, 4.8, 6.2, 7.0, (t, p, q) => t > 0.86 ? m2 : Abs(p) > 0.62 && q > 0 ? m1 : q > 0.5 && Abs(p) < 0.24 && t > 0.25 && t < 0.7 ? m3 : m0, 0.42); Limb(n + P(0, 5, -4.6), n + P(0, -5, -5.0), 2.6, 2.0, 4.4, 2.6, Rim(m1, m2, 0.14), 0.5); Limb(f + P(0, 0, -1), f + P(0, -8, -2.4), 5.4, 7.6, 6.8, 11, (t, p, q) => t > 0.74 ? m3 : q > 0.55 ? m1 : m0, 0.36); Limb(f + P(0, -4, -10.4), f + P(0, -8, -12), 4.4, 2.0, 5.4, 3.0, m2, 0.4); Limb(Hi[i] + P(s * 4.6, 5, 0), Hi[i] + P(s * 6.0, -9, 0), 1.2, 6, 1.6, 7, Rim(m1, b0, 0.1), 0.3); }
            Limb(P(0, 53, 0), P(0, 42, 0), 9.6 * k, 6.6, 6 * k, 5.4, Rim(m0, m2, 0.12), 0.4); Limb(P(0, 52, -6.4), P(0, 38, -7), 3.4, 1.4, 2.4, 1.6, Rim(m1, b0, 0.1), 0.4); Limb(P(0, 60, 0), P(0, 52, 0), 5 * k, 4.6, 5 * k, 4.6, Rows(m2, m3, 4), -1); foreach (int s in new[] { -1, 1 }) R(s * 6.4 * k, 61, 1, s * 6.4 * k, 52, 1, 1.4, 1.4, m3); double W = 16 * k; Limb(P(0, 84, 0), P(0, 58, 0), W, 9.6, W * 0.56, 7.2, (t, p, q) => { double ax = Abs(p) * (W + (W * 0.56 - W) * t); if (q > 0.72) { if (t > 0.30 && t < 0.58 && ax > 7 && ax < W * 0.80 && Frac(t * 14) < 0.5) return m3; if (Abs(ax - 5.4) < 0.5 || Abs(t - 0.68) < 0.02) return m2; } return t < 0.07 ? m1 : t > 0.93 ? m2 : m0; }, 0.32);
            F(-6, 65, -13, 6, 78, -6, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 71.6)); return q > 5.0 ? 0 : q > 3.7 ? z > -11.4 ? Frac(Atan2(y - 71.6, x) / (2 * PI) * 6 + 0.1) < 0.2 ? b1 : m1 : 0 : z < -10.4 ? 0 : q < 1.7 ? eye2 : q < 2.4 ? m3 : eye; }); foreach (int s in new[] { -1, 1 }) { Limb(P(s * 9 * k, 88, 1), P(s * 9.4 * k, 80, -1), 3.6, 6, 5, 9, Rim(m1, m2, 0.16), 0.4); Lt(s * 7 * k, 11.4, m2, (y, t) => y > 91.4 ? black : Frac(y * 0.3) < 0.3 ? m3 : m2, 62, 3.2, 88, 3.2, 92, 3.8); } Limb(P(0, 82, 10.4), P(0, 60, 9.4), 11 * k, 3.4, 8 * k, 3, Rim(m2, m3, 0.1), 0.3);
            Limb(P(0, 86, -1), P(0, 82, -1), 4.4, 4.4, 5.4, 5.4, m3, -1); Limb(P(0, 98, -1), P(0, 85.4, -1.6), 4.2, 5, 5.4, 6, (t, p, q) => q > 0.4 && t > 0.38 && t < 0.56 && Abs(p) < 0.86 ? eye : q > 0.6 && t > 0.7 && Frac(p * 2.5 + 0.25) < 0.5 ? m3 : t < 0.14 ? m1 : m0, 0.5); Limb(P(0, 101, 0), P(0, 94, -1), 0.7, 5, 0.9, 6.4, c0, 0.3); foreach (int s in new[] { -1, 1 }) { R(s * 4.4, 91, -0.4, s * 6.4, 91, -0.4, 2, 2, m2, true); R(s * 6.2, 91, 0, s * 6.6, 99, 1.4, 0.5, 0.4, m1); }
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; V d = El[i] - Sh[i]; d = d * (1 / d.Len); V up = pose == 3 && i == 0 ? P(0, 1, 0) : d * -1; R(P(s * W * 0.7, 78, 0), Sh[i], 3.6, 3.6, m3); Limb(Mix(Sh[i], El[i], 0.1), El[i], 3.6, 3.8, 3.6, 3.8, Rows(m2, m3, 3), 0.5); Limb(Sh[i] + P(s * 1.4, 9.4, 0), Sh[i] + P(s * 3.0, -8, 0), 5.8, 7.4, 7.2, 8.8, (t, p, q) => t > 0.86 ? b0 : t < 0.1 ? m1 : p * s > 0.5 && Abs(q) < 0.4 && t > 0.3 && t < 0.7 ? c0 : m0, 0.5); R(El[i] + P(-3.8, 0, 0), El[i] + P(3.8, 0, 0), 3.4, 3.4, m3, true); Limb(Mix(El[i], Ha[i], 0.10), Mix(El[i], Ha[i], 0.94), 4.4, 4.8, 5.8, 6.2, (t, p, q) => t > 0.88 ? m2 : Abs(p) > 0.7 && t < 0.8 ? m1 : Abs(q) > 0.7 && Abs(p) < 0.3 && t > 0.2 && t < 0.6 ? eye : m0, 0.42); Hand(i, m3, 4.0); }
        }
        void Furnace()
        {
            double k = w, r = 17 * k; Skeleton(8.6 * k, 26, 10 * k, r + 4, 62, 17, 18, 5, 21); byte brick = g.C(0x9c5a40), coal = g.C(0x3a2f2c); for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; Limb(Hi[i] + P(0, 2, 0), Fo[i], 3.4, 3.4, 4.4, 4.4, Rows(m2, m3, 5), -1); Limb(Fo[i] + P(0, 1.4, -1), Fo[i] + P(0, -5, -2), 5.4, 6.8, 7, 9.6, (t, p, q) => t > 0.72 ? m2 : q > 0.5 && Abs(Frac(p * 1.5 + 0.5) - 0.5) < 0.12 ? m3 : m0, 0.6); }
            Lt(0, 0, m0, (y, t) => (y < 26.4 || y > 27 && y < 29.4 || y > 66 && y < 68.6) ? Frac(t / (2 * PI) * 18) < 0.26 ? b1 : b0 : Frac(t / (2 * PI) * 6 + 0.25 + 0.02) < 0.045 ? m2 : m0, 22, r * 0.80, 25, r * 0.97, 30, r, 66, r, 70, r * 0.95, 74, r * 0.80, 77, r * 0.52); byte fire = a["glow"] == 6 ? coal : g.C(0xe6622a), fire1 = a["glow"] == 6 ? coal : g.C(0xf5a733), fire2 = a["glow"] == 6 ? black : g.C(0xfbdf7c);
            // the fire door with teeth of iron, an ash drawer below
            F(-11, 36, -r - 3, 11, 58, -r + 9, (x, y, z) => { double ax = Abs(x), q = y > 44 ? Sqrt(Sq(ax / 1.06) + Sq(y - 44)) : Max(ax / 1.06, (44 - y) * 1.35); if (q > 10) return 0; if (q > 8) return z < -r - 1.6 || z > -r + 5 ? 0 : Frac(Atan2(y - 44, x) / (2 * PI) * 12) < 0.2 ? b1 : b0; if (z < -r + 0.6) return -1; double fl = 41 + 6.4 * Noise(x / 2.4 + 30, 3, seed) + 4 * (1 - ax / 8); if (z > -r + 7.4) return coal; if (z < -r + 1.8) return Frac(x / 3.1 + 0.5) < 0.30 ? m3 : -1; return y < 39.6 ? (Hash((int)(x * 0.9 + 40), (int)(z * 0.9 + 40), seed) < 0.5 ? fire : coal) : y < fl ? y < fl - 5 ? fire2 : y < fl - 2 ? fire1 : fire : z > -r + 6 ? fire : -1; }); Bx(-6, 30.4, -r - 1, 6, 34.4, -r + 3, m2); Bx(-2, 31.6, -r - 2.2, 2, 33, -r - 0.6, b1);
            // head: a cap with two burning eyes; chimney on the back; a gauge
            Lt(0, -2, m0, (y, t) => y < 78.4 ? b0 : m0, 76, 8, 78.4, 8, 84, 7.4, 88, 5.6, 90, 2.4); foreach (int s in new[] { -1, 1 }) F(s * 3 - 2.4, 79, -11, s * 3 + 2.4, 84.6, -6, (x, y, z) => { double ax = Abs(x - s * 3), slope = (y - 81.6) + (x * s - 3) * -0.45; return ax < 2 && Abs(slope) < 1.5 ? z < -9.2 ? 0 : fire1 : ax < 2.4 && slope > 0 && slope < 2.6 ? m3 : 0; }); Lt(-9 * k, 9, m2, (y, t) => Frac(y / 7) < 0.16 ? m3 : y > 101 ? b0 : m2, 68, 4, 101, 4, 101, 5, 104, 5); Lt(-9 * k, 9, black, null, 104, 3.6, 104.8, 3.6); if (a["glow"] != 6) { byte sm = g.C(0xb9b6b3), sm1 = g.C(0xcfcccb); O(-9 * k, 107, 9, 3.2, sm); O(-10 * k, 111, 11, 3.8, sm1); O(-12 * k, 115, 13, 2.8, sm1); }
            F(r * 0.40 - 5, 60, -r - 2, r * 0.40 + 6, 72, -r + 6, (x, y, z) => { double cx = r * 0.52, q = Sqrt(Sq(x - cx) + Sq(y - 63)); if (q > 3.8 || z < -r * 0.86 - 1.4) return 0; if (q > 2.9) return b1; double t = Atan2(y - 63, x - cx); return Abs((x - cx) * 0.7 - (y - 63) * 0.7) < 0.5 && y > 62.6 ? c0 : z < -r * 0.86 - 0.2 ? -1 : g.C(0xeee8da); });
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; R(s * (r - 3), 62, 0, s * (r + 4), 62, 0, 4.4, 4.4, b0, true); O(Sh[i], 5.4, m0); Limb(Sh[i], El[i], 3.4, 3.4, 3.4, 3.4, Rows(m2, m3, 5), -1); O(El[i], 4.4, b0); Limb(El[i], Mix(El[i], Ha[i], 0.9), 4.2, 4.2, 5.6, 5.6, (t, p, q) => t > 0.8 ? b0 : Abs(t - 0.4) < 0.07 ? m2 : m0, -1); Hand(i, m3, 4.6); }
        }
        void Robot()
        {
            double k = w; byte tin = g.C(0xb9c0c6), tin1 = g.C(0xd6dbdf), tin2 = g.C(0x8f979f), yel = g.C(0xf0c23e), wht = g.C(0xf1ede0); if (a["metal"] > 0) { tin = m0; tin1 = m1; tin2 = m2; } Skeleton(8 * k, 34, 8.4 * k, 19 * k, 64, 15, 15, 6, 17); for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; Limb(Hi[i], Fo[i], 4, 4, 4, 4, Rows(tin, tin2, 7), -1); Limb(Fo[i] + P(0, 1.6, -1), Fo[i] + P(0, -6, -2), 6, 7, 7.4, 10, (t, p, q) => t > 0.76 ? black : c0, 0.4); }
            Limb(P(0, 72, 0), P(0, 33, 0), 16 * k, 10, 13 * k, 9.4, (t, p, q) => t < 0.05 || t > 0.94 || Abs(t - 0.62) < 0.022 ? yel : c0, 0.24); double z = -10.6; Bx(-10 * k, 49.4, z - 0.6, 10 * k, 67, z + 1.4, tin1); Bx(-9 * k, 50.6, z - 0.6 - 0.5 / u, 9 * k, 65.8, z + 0.4, tin); F(-8 * k, 56, z - 1.4, -0.4, 65, z + 1, (x, y, q) => { double r = Sqrt(Sq(x + 4.4 * k) + Sq(y - 60.4)); return r > 3.9 ? 0 : r > 3.1 ? black : Abs((x + 4.4 * k) + (y - 60.4) * 0.5) < 0.5 && y > 60 ? c0 : wht; }); for (int i = 0; i < 6; i++) { double x = (1.8 + i % 3 * 2.9) * k, y = 58 + i / 3 * 4.2; Bx(x - 1, y, z - 1.8, x + 1, y + 2.2, z, new[] { c0, yel, eye, eye, yel, c0 }[i]); } for (int i = 0; i < 5; i++) Bx((-6.4 + i * 3) * k, 51.6, z - 1.2, (-6.4 + i * 3 + 1.4) * k, 54, z + 0.4, black); for (double y = 36; y < 46; y += 2.6) Bx(-7 * k, y, -10.4, 7 * k, y + 1.1, -9, g.C(Tint(ClothRgb[Max(1, a["cloth"]) - 1], 0.6)));
            Limb(P(0, 76, 0), P(0, 71, 0), 5, 5, 5, 5, Rows(tin2, tin, 3), -1); Limb(P(0, 95, 0), P(0, 75.4, 0), 10.4, 8.6, 11, 9, (t, p, q) => t > 0.92 || t < 0.07 ? tin2 : tin, 0.24); foreach (int s in new[] { -1, 1 }) { F(s * 4.8 - 4, 82, -11.6, s * 4.8 + 4, 91, -7.6, (x, y, q) => { double r = Sqrt(Sq(x - s * 4.8) + Sq(y - 87)); return r > 3.4 ? 0 : r > 2.4 ? q < -10.4 ? 0 : black : r < 1.1 ? eye2 : eye; }); R(s * 10, 86, 0, s * 13, 86, 0, 3, 3, c0, true); R(s * 13, 86, 0, s * 14.4, 86, 0, 1.4, 1.4, yel, true); } Bx(-6, 77.6, -10, 6, 81, -8, black); for (int i = 0; i < 6; i++) Bx(-5.4 + i * 1.9, 78.2, -10.6, -5.4 + i * 1.9 + 1.0, 80.4, -9, wht); Lt(0, 0, yel, null, 95, 3, 96.4, 3); R(0, 96, 0, 0, 102, 0, 0.7, 0.7, tin2); O(0, 103.4, 0, 1.9, c0); Lt(0, 0, tin2, null, 98.6, 2.6, 99.2, 2.6);
            R(0, 55, 9, 0, 55, 16, 1.2, 1.2, yel, true); foreach (int s in new[] { -1, 1 }) F(s > 0 ? 0 : -9, 50, 14.6, s > 0 ? 9 : 0, 60, 16.6, (x, y, q) => { double r = Sqrt(Sq(x - s * 5) + Sq(y - 55)); return r < 4.2 && r > 1.7 || Abs(x) < 2 && Abs(y - 55) < 1.4 ? yel : 0; });
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; R(s * 13 * k, 64, 0, s * 19 * k, 64, 0, 4, 4, tin2, true); O(Sh[i], 4.8, yel); Limb(Sh[i], El[i], 3.2, 3.2, 3.2, 3.2, Rows(tin, tin2, 5), -1); O(El[i], 3.2, tin2); Limb(El[i], Mix(El[i], Ha[i], 0.8), 3.2, 3.2, 3.2, 3.2, Rows(tin, tin2, 4), -1); V d = Ha[i] - El[i]; d = d * (1 / d.Len); Limb(Mix(El[i], Ha[i], 0.75), Ha[i], 4.6, 4.6, 5, 5, c0, -1); Local(Ha[i] + d * 3.4, d, 8, (al, si, fr) => { double r = Sqrt(Sq(al) + Sq(fr)); return Abs(si) < 1.8 && r < 5 && r > 2.8 && (al < 1.4 || Abs(fr) > 2.0) ? tin2 : 0; }); }
        }

        // ---- made by magic ----
        // a boulder with flat faces, the faces take their tone from where they look
        void Rock(V c, double rx, double ry, double rz, int id, byte n0, byte n1, byte n2)
        {
            var n = new double[15, 4]; for (int i = 0; i < 15; i++) { double t = Hash(id, i, seed) * 2 * PI, v = -1 + 2 * (i + 0.5) / 15 + 0.12 * (Hash(id, i + 20, seed) - 0.5), r = Sqrt(Max(0, 1 - v * v)); t = i * 2.4 + Hash(id, 99, seed) * 6 + 0.5 * Hash(id, i, seed); n[i, 0] = Cos(t) * r; n[i, 1] = v; n[i, 2] = Sin(t) * r; n[i, 3] = 0.80 + 0.14 * Hash(id, i + 40, seed); } F(c.x - rx * 1.1, c.y - ry * 1.1, c.z - rz * 1.1, c.x + rx * 1.1, c.y + ry * 1.1, c.z + rz * 1.1, (x, y, z) => { double px = (x - c.x) / rx, py = (y - c.y) / ry, pz = (z - c.z) / rz; double top = -9; int at = 0; for (int i = 0; i < 15; i++) { double d = (px * n[i, 0] + py * n[i, 1] + pz * n[i, 2]) / n[i, 3]; if (d > 1) return 0; if (d > top) { top = d; at = i; } } double lo = n[at, 1]; return lo > 0.45 ? n1 : lo < -0.35 ? n2 : at % 4 == 1 ? n1 : at % 4 == 2 ? n2 : n0; });
        }
        void Stone()
        {
            double k = w; Skeleton(10 * k, 36, 12.6 * k, 24 * k, 75, 18, 19, 7, 20); byte n0 = m0, n1 = m1, n2 = m2; V chest = P(0, 68, 0), hip = P(0, 41, 0); R(hip, chest, 7, 9, eye); for (int i = 0; i < 2; i++) { R(chest, Sh[i], 5, 5, eye); R(Sh[i], El[i], 4, 4, eye); R(El[i], Ha[i], 4.4, 4.4, eye); R(hip, Hi[i], 4, 4, eye); R(Hi[i], Kn[i], 4, 4, eye); R(Kn[i], Fo[i], 4, 4, eye); }
            Rock(P(0, 38, 0.6), 13 * k, 8.4, 10, 1, n0, n1, n2); Rock(P(0, 51.6, 0), 14 * k, 7.4, 10.6, 2, n0, n1, n2); Rock(P(0, 71, 1), 22 * k, 14.6, 14, 3, n0, n1, n2); Rock(P(0, 91, -4), 9, 9, 9, 4, n0, n1, n2); Rock(P(0, 96, -6.4), 9.4, 3.6, 6.8, 5, n1, n1, n0); Rock(P(0, 85.4, -8), 6.4, 3.6, 5.6, 6, n0, n1, n2); foreach (int s in new[] { -1, 1 }) F(s * 3.8 - 2.6, 89, -14, s * 3.8 + 2.6, 93.4, -6, (x, y, z) => { double e = (y - 91) - (x * s - 3.8) * 0.36; return Abs(x - s * 3.8) < 2.3 && Abs(e) < 1.4 ? g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) == 0 ? 0 : eye2 : 0; });
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; int q = 10 + i * 10; Rock(Sh[i] + P(s * 1.4, 3, 0), 10.4 * Sqrt(k), 9.4, 10.4, q, n0, n1, n2); V m = Mix(Sh[i], El[i], 0.72); Rock(m, 6.4, 7.4, 6.6, q + 1, n0, n1, n2); Rock(Mix(El[i], Ha[i], 0.52), 8.4, 9.4, 8.4, q + 2, n0, n1, n2); Rock(Ha[i] + P(0, -1, -0.6), 8.6, 7.2, 8.6, q + 3, n0, n1, n2); foreach (double e in new[] { -0.66, 0.02, 0.7 }) Rock(Ha[i] + P(e * 7.4, -4.4, -6.4), 3.0, 4.2, 3.2, q + 5 + (int)(e * 3), n1, n1, n0); Rock(Mix(Hi[i], Kn[i], 0.6), 7.8, 8.4, 8.2, q + 7, n0, n1, n2); Rock(Mix(Kn[i], Fo[i], 0.55), 8.4, 7.6, 8.6, q + 8, n0, n1, n2); Rock(Fo[i] + P(0, -3.0, -2.4), 9.6, 5.6, 12, q + 9, n0, n1, n2); }
            int z = U(1.7); int zz = I(-18 * u), yy = I(68 * u); int h = zz; while (h < 0 && g.Get(0, yy + 2 * z, h) == 0) h++; for (int r = 0; r < 5; r++) for (int e = 0; e < 3; e++) { var rows = Signs[seed % Signs.Length].Split(','); if (rows[r][e] == '#') for (int f = 0; f < z * z; f++) { int px = I(1.5 * z) - 1 - e * z - f % z, py = yy + 5 * z - 1 - r * z - f / z, pz = zz; while (pz < 0 && g.Get(px, py, pz) == 0) pz++; for (int b = 0; b < U(1.4); b++) g.Set(px, py, pz + b, eye); } } byte leaf = c0, leaf2 = c1; if (a.On("moss")) { R(20 * k, 84, 2, 21 * k, 92, 3, 0.9, 0.6, wood[0]); O(21 * k, 95, 3, 4.2, leaf); O(19 * k, 98, 2, 3.0, leaf2); }
        }
        // six-sided crystal with points at both ends
        void Shard(V p, V q, double r, double tip = 0.3, byte core = 0)
        {
            byte k0 = g.C(Blend(CrystalRgb, 0xffffff, 0.12)), k1 = g.C(Blend(CrystalRgb, 0xffffff, 0.42)), k2 = g.C(Tint(CrystalRgb, 0.74)), k3 = g.C(Tint(CrystalRgb, 0.56)); V d = q - p; double l = d.Len; Local(Mix(p, q, 0.5), d, l / 2 + r, (al, s, f) => { double t = al / l + 0.5; if (t < 0 || t > 1) return 0; double e = r * Min(1, Min(t / (tip * 0.6), (1 - t) / tip)); double h0 = Abs(s), h1 = Abs(s * 0.5 + f * 0.866), h2 = Abs(s * 0.5 - f * 0.866), h = Max(h0, Max(h1, h2)); if (h > e) return 0; if (core != 0 && Sqrt(s * s + f * f) < r * 0.3) return core; return h == h0 ? s > 0 ? k1 : k2 : h == h1 ? f + s * 0.58 > 0 ? k0 : k3 : f - s * 0.58 > 0 ? k1 : k2; });
        }
        int CrystalRgb => a["metal"] > 0 ? rgb : a["cloth"] > 0 ? ClothRgb[a["cloth"] - 1] : 0x8a6fd0;
        void Crystal()
        {
            double k = w; Skeleton(8.4 * k, 42, 10 * k, 18 * k, 74, 18, 19, 5, 17); Shard(P(0, 36, 0), P(0, 60, 0), 8 * k, 0.34); O(0, 68, -5, 5.4, eye); O(0, 68, -7.4, 3.8, eye2); foreach (int s in new[] { -1, 1 }) { Shard(P(s * 3, 52, 1), P(s * 13 * k, 84, 0), 8 * k); Shard(P(s * 2, 56, 5), P(s * 8, 94, 13), 6 * k); Shard(P(s * 3, 54, -5), P(s * 9 * k, 66, -8), 4); Shard(P(s * 13 * k, 70, 5), P(s * 24, 100, 11), 4.4, 0.45); Shard(P(s * 4, 75, -6.4), P(s * 11 * k, 80, -7), 3.6); } Shard(P(0, 52, 6), P(0, 100, 14), 7, 0.4); Shard(P(0, 76, 0), P(0, 99, -1), 7.4, 0.36); foreach (int s in new[] { -1, 1 }) { F(s * 3 - 2, 87, -10, s * 3 + 2, 91.4, -4, (x, y, z) => Abs(x - s * 3) < 1.8 && Abs(y - 89 - (x * s - 3) * 0.5) < 1.1 && g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) != 0 ? eye2 : 0); Shard(P(s * 3, 93, 1), P(s * 9, 108, 4), 2.6, 0.5); }
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; V d0 = El[i] - Sh[i], d1 = Ha[i] - El[i], l0 = Kn[i] - Hi[i], l1 = Fo[i] - Kn[i]; Shard(P(s * 6, 74, 0), Sh[i] + P(s * 5, 2, 0), 5.4); Shard(Sh[i] - d0 * 0.22, El[i] + d0 * 0.12, 5.4); Shard(El[i] - d1 * 0.22, Ha[i] + d1 * 0.12, 6.4, 0.26); Shard(El[i], El[i] - d1 * 0.62 + P(s * 5, 0, 3), 3, 0.5); O(Ha[i], 3.8, eye); foreach (double e in new[] { -2.6, 0, 2.6 }) if (!Holds(i)) Shard(Ha[i] + P(e, 2, -1.4), Ha[i] + P(e * 1.5, 0, -2) + d1 * 0.46, 1.9, 0.5); Shard(Hi[i] - l0 * 0.3, Kn[i] + l0 * 0.16, 6.2); Shard(Kn[i] - l1 * 0.26, Fo[i] + l1 * 0.18, 6.6, 0.2); Shard(Kn[i] + P(0, -3, -3), Kn[i] + P(s * 1.4, 9, -7), 3, 0.5); foreach (double e in new[] { -0.7, 0, 0.7 }) Shard(Fo[i] + P(0, -1.8, 4), Fo[i] + P(e * 9, -2.6, -11), 3.2, 0.5); }
        }
        void Treant()
        {
            double k = w; byte b0 = g.C(0x6b4c30), b1 = g.C(0x7d5b3b), b2 = g.C(0x523923); if (a["metal"] > 0) { b0 = m0; b1 = m1; b2 = m2; } byte lf0 = c0, lf1 = c1, lf2 = c2; Skeleton(6.6 * k, 38, 9 * k, 14.4 * k, 70, 18, 19, 6, 17); Func<double, double, double, byte> Bark(double turns) => (t, s, f) => { double an = Atan2(f, s) / (2 * PI) * 9 + 0.35 * Sin(t * turns); return Frac(an) < 0.30 ? b2 : Frac(an) > 0.78 ? b1 : b0; };
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; Limb(Hi[i] + P(0, 4, 0), Kn[i], 5.8, 5.8, 4.6, 4.6, Bark(4), -1); Limb(Kn[i] + P(0, 1, 0), Fo[i] + P(0, -6, 0), 4.8, 4.8, 7, 7, Bark(5), -1); for (int j = 0; j < 6; j++) { double t = j * PI / 3 + 0.4 * Hash(j, i, seed); V f = Fo[i] + P(0, -2, 0); R(f, f + P(Cos(t) * 10, -2.8, Sin(t) * 10.4), 3.0, 1.1, j % 2 == 0 ? b0 : b2); } }
            Limb(P(0, 56, 0), P(0, 34, 0), 10 * k, 8.4, 11 * k, 9, Bark(6), -1); Limb(P(0, 82, 0), P(0, 55, 0), 12.6 * k, 9.6, 10 * k, 8.4, Bark(5), -1); Limb(P(0, 96, -1), P(0, 80, 0), 8.4 * k, 8, 12 * k, 9.4, Bark(3), -1); foreach (int s in new[] { -1, 1 }) { F(s * 4.4 - 3.4, 82, -13, s * 4.4 + 3.4, 90, -4, (x, y, z) => { double q = Sqrt(Sq((x - s * 4.2) / 2.8) + Sq((y - 86) / 2.2)); return q < 1 && z < -5.4 ? z > -6.6 ? q < 0.72 ? eye : black : -1 : q < 1.5 && y > 86.6 && z < -7.4 && z > -10.6 ? b1 : 0; }); } R(0, 87, -8, 0, 79, -14, 2.2, 1.6, b1); F(-6, 73, -14, 6, 78, -7, (x, y, z) => { double v = y - 75.4 - Abs(x) * 0.22; return Abs(v) < 1.2 && Abs(x) < 5.4 && g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) != 0 && z < -7.4 ? black : 0; }); for (int i = -5; i <= 5; i++) { double x = i * 1.55, l = 13 - Abs(i) * 1.5 + 3 * Hash(i + 9, 2, seed); R(x, 73.4, -9.6 + Abs(i) * 0.3, x * 0.8, 73.4 - l, -10.4 + Abs(i) * 0.4, 1.1, 0.7, i % 2 == 0 ? g.C(0x6c8f45) : g.C(0x557636)); }
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; Limb(P(s * 6, 72, 0), Sh[i], 6, 6, 5, 5, Bark(3), -1); Limb(Sh[i], El[i], 5, 5, 4, 4, Bark(4), -1); O(El[i], 4.2, b1); Limb(El[i], Ha[i], 4.2, 4.2, 3.4, 3.4, Bark(4), -1); O(Ha[i], 3.6, b0); V d = Ha[i] - El[i]; d = d * (1 / d.Len); if (!Holds(i)) for (int j = 0; j < 4; j++) { double e = (j - 1.5) * 2.4; V p = Ha[i] + P(e * 0.6, 0, -1.4); V m = p + d * 5.4 + P(e * 0.6, 0, -2); R(p, m, 1.3, 1.0, b0); R(m, m + d * 4.6 + P(0, 0, 1.6), 1.0, 0.7, b1); } R(El[i], El[i] + P(s * 6, 7, 3), 1.6, 0.9, b0); Leaves(El[i] + P(s * 7, 9, 3.4), 3.6, i + 3); // antlers and leaves
                V h = P(s * 5, 93, 1), t0 = P(s * 13, 103, 2), t1 = P(s * 22, 108, 4); R(h, t0, 2.8, 2.0, b0); R(t0, t1, 2.0, 1.2, b1); R(t0, P(s * 11, 115, 0), 1.7, 1.0, b0); R(Mix(t0, t1, 0.6), P(s * 21, 119, 1), 1.3, 0.8, b1); Leaves(t1 + P(s * 1, 2, 0), 5.0, i + 10); Leaves(P(s * 11, 116, 0), 5.6, i + 20); Leaves(P(s * 21, 120, 1), 4.2, i + 30); Leaves(Sh[i] + P(s * 1, 5, 3), 5.4, i + 40); } Leaves(P(0, 99, 3), 8, 50); Leaves(P(-3, 104, 5), 5, 51); void Leaves(V c, double r, int id) => F(c.x - r - 1, c.y - r, c.z - r - 1, c.x + r + 1, c.y + r, c.z + r + 1, (x, y, z) => { double q = Sqrt(Sq(x - c.x) + Sq((y - c.y) * 1.25) + Sq(z - c.z)), n = Noise(x / 2.0 + 40 + id * 7, y / 2.0 + z / 2.2 + 40, seed); if (q > r * (0.82 + 0.34 * n)) return 0; return y - c.y > r * 0.28 ? lf1 : n < 0.36 || y - c.y < -r * 0.36 ? lf2 : lf0; });
        }

        // ---- people and armour ----
        void Knight()
        {
            double k = w; Skeleton(6.4 * k, 44, 8.4 * k, 14.6 * k, 74, 16, 16, 5, 13); for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; Limb(Hi[i], Kn[i], 5, 5.4, 3.8, 4.2, (t, p, q) => t > 0.8 ? m2 : m0, 0.7); Limb(Kn[i], Fo[i], 3.6, 4.0, 3.2, 3.6, (t, p, q) => q > 0.55 && Abs(p) < 0.28 ? m1 : t > 0.88 ? m2 : m0, 0.7); O(Kn[i] + P(0, 0, -0.8), 4.4, m1); Limb(Kn[i] + P(s * 3, 0, 0), Kn[i] + P(s * 6, 0, 0.6), 3, 0.7, 1.6, 0.5, m2, 0.5); for (int j = 0; j < 4; j++) Limb(Fo[i] + P(0, -1.0 - j * 0.9, -j * 2.6), Fo[i] + P(0, -5, -j * 2.6 - 1), 3.6 - j * 0.45, 3.4, 4.2 - j * 0.6, 3.6, j % 2 == 0 ? m0 : m2, 0.6); }
            Limb(P(0, 52, 0), P(0, 37, 0), 8.6 * k, 7, 12.4 * k, 9.4, (t, p, q) => Frac(t * 3) > 0.76 ? m3 : Frac(t * 3) < 0.24 ? m1 : m0, 0.7); Limb(P(0, 53.4, 0), P(0, 50.6, 0), 9.2 * k, 7.4, 9.2 * k, 7.4, (t, p, q) => q > 0.7 && Abs(p) < 0.2 ? b1 : g.C(0x5a3a26), 0.7); Limb(P(0, 78, 0), P(0, 53, 0), 12.4 * k, 7.6, 8.6 * k, 6.6, (t, p, q) => q > 0 && Abs(p) < 0.07 ? m1 : Abs(t - 0.62) < 0.025 ? m2 : t < 0.08 ? b0 : m0, 0.7); F(-8, 58, -11, 8, 77, -5, (x, y, z) => { double v = (y - 58) / 19, bulge = 7.2 + 2.6 * Sin(Min(1, v * 1.25) * PI) - Sq(x / 8.4) * 3.6; return -z < bulge && Abs(x) < 9 * k ? Abs(x) < 0.6 ? m1 : m0 : 0; });
            // tabard with a cross
            if (a["cloth"] > 0 || a.On("cape")) F(-7, 24, -14, 7, 76, -7, (x, y, z) => { double v = (76 - y) / 52, front = y > 52 ? 7.4 + 2.8 * Sin(Clamp((y - 56) / 19 * 1.25, 0, 1) * PI) - Sq(x / 8.4) * 3.0 : 9.6 + (52 - y) * 0.05 + 0.6 * Sin(x * 0.9); if (Abs(x) > 5.6 || Abs(-z - front - 0.5) > Max(0.56, 0.55 / u)) return 0; bool cr = Abs(x) < 1.2 && y > 40 && y < 71 || Abs(y - 62) < 1.3 && Abs(x) < 4.6; return cr ? b1 : Abs(x) > 4.8 || y < 25.4 ? b0 : y < 52 && Sin(x * 0.9) < -0.4 ? c2 : c0; });
            Limb(P(0, 81.6, 0), P(0, 76, 0), 5, 5, 8, 7, Rim(m1, m2, 0.24), -1); O(0, 88, 0, 6.6, m0); Limb(P(0, 96.6, 0.4), P(0, 81, -0.4), 4.0, 5, 6, 6.2, (t, p, q) => t < 0.1 ? m1 : m0, 0.8); F(-7, 80, -11, 7, 96, -2, (x, y, z) => { double e = 9.4 - Abs(x) * 0.95 - Abs(y - 86.4) * 0.34; if (-z > e || Abs(x) > 6.2 || y < 81 || y > 94) return 0; return Abs(y - 89.6) < 0.8 && Abs(x) > 0.5 ? black : y < 87.6 && y > 82.4 && Frac(Abs(x) * 0.55 + 0.1) < 0.4 && Frac(y * 0.5) < 0.5 && -z > e - 1.4 ? m3 : Abs(x) < 0.6 ? m1 : Abs(y - 91.6) < 0.5 ? b0 : m0; }); Limb(P(0, 99, 1.6), P(0, 91, 1), 0.7, 6, 0.9, 6.4, m1, 0.4); for (int i = 0; i < 9; i++) { double t = i / 8.0; V p = P(0, 100 + 7 * Sin(t * PI * 0.72), 0 + t * 15 - (t > 0.6 ? (t - 0.6) * 6 : 0)); O(p - P(0, t * t * 13, 0), 3.2 - t * 0.6 + 0.5 * Sin(i * 2), i % 2 == 0 ? c0 : c1); }
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; V d = El[i] - Sh[i]; Limb(Sh[i], El[i], 3.4, 3.6, 3.0, 3.2, m2, 0.8); for (int j = 0; j < 3; j++) { V p = Sh[i] + P(s * (0.4 + j * 0.8), 4.4 - j * 3.6, 0); Limb(p, p + P(s * 0.8, -4.4, 0), 4.2 + j * 0.3, 5.0 + j * 0.4, 5.4 + j * 0.2, 6.2 + j * 0.2, (t, x, q) => t > 0.72 ? b0 : j == 0 ? m1 : m0, 0.8); } O(El[i], 3.9, m1); Limb(Mix(El[i], Ha[i], 0.12), Mix(El[i], Ha[i], 0.66), 3.0, 3.0, 3.2, 3.2, m0, 0.8); Limb(Mix(El[i], Ha[i], 0.55), Mix(El[i], Ha[i], 0.9), 4.6, 4.6, 3.0, 3.0, (t, x, q) => t < 0.2 ? b0 : m1, 0.8); O(Ha[i], 3.2, m2); } Cape(13 * k, 76, 6);
        }
        void Cape(double hw, double top, double back) { if (!a.On("cape")) return; F(-hw - 6, 4, back - 2, hw + 6, top + 2, back + 13, (x, y, z) => { double v = (top - y) / (top - 5), e = hw * 0.92 + 5 * v, fold = back + 1.4 + v * 5 + 1.1 * Sin(x * 0.75) * Min(1, v * 2.4); if (y > top + 0.6 || Abs(x) > e || Abs(z - fold) > Max(0.7, 0.62 / u)) return 0; return Abs(x) > e - 1.2 || v > 0.97 ? b0 : Sin(x * 0.75) > 0.5 ? c1 : Sin(x * 0.75) < -0.5 ? c2 : c0; }); }
        void Clay()
        {
            double k = w; Skeleton(5.4 * k, 40, 6.4 * k, 13 * k, 71, 15, 15, 4, 12); byte skin = m1, robe = m0, dark = m2, pl = a["cloth"] == 5 || a["cloth"] == 0 ? m2 : c0, stud = m1, hair = m3; Bx(-14, 0, -10, 14, 2, 10, m2); for (int i = 0; i < 2; i++) { V f = Fo[i]; Limb(Hi[i], f, 5, 5, 3.6, 3.8, (t, p, q) => t > 0.55 ? Frac(t * 9) < 0.3 ? dark : robe : robe, -1); Limb(f + P(0, 0.6, -1.4), f + P(0, -3, -1.6), 3.4, 5.4, 3.8, 6.4, (t, p, q) => q > 0.7 ? m1 : dark, 0.5); } Limb(P(0, 50, 0), P(0, 21, 0), 9.4 * k, 7, 13 * k, 10, (t, p, q) => Frac(Atan2(q, p) / (2 * PI) * 14) < 0.26 ? dark : robe, -1);
            Limb(P(0, 75, 0), P(0, 37, 0), 11 * k, 7.2, 11.4 * k, 8.4, (t, p, q) => { double an = Atan2(q, p) / (2 * PI) * 16, r = t * 9; if (t < 0.05 || t > 0.97) return dark; double fx = Frac(an + 0.5), fy = Frac(r); if (fx < 0.12 || fy < 0.14) return m3; return Abs(fx - 0.56) < 0.13 && Abs(fy - 0.52) < 0.20 ? stud : pl; }, -1); Limb(P(0, 48.6, 0), P(0, 45.6, 0), 11.8 * k, 8.4, 11.8 * k, 8.6, (t, p, q) => q > 0.8 && Abs(p) < 0.16 ? b1 : m3, -1); Limb(P(0, 78.6, 0), P(0, 73, 0), 5.4, 5, 8.4, 6.6, (t, p, q) => Frac(t * 2.6) < 0.4 ? c0 : robe, -1);
            Ball(g, 0, 85.4 * u, -0.4 * u, 5.4 * u, 6.8 * u, 5.8 * u, skin); F(-6.4, 80, -5, 6.4, 94, 7, (x, y, z) => { double q = Sq(x / 5.9) + Sq((y - 86) / 7.2) + Sq((z - 0.2) / 6.2); return q < 1 && (y > 89.4 - Abs(x) * 0.1 && z > -5 || z > 1.4) ? hair : 0; }); Ball(g, 3.4 * u, 95 * u, 1.4 * u, 3 * u, 3.2 * u, 3 * u, hair); R(3.4, 91.6, 1.2, 3.4, 93, 1.2, 2.4, 2.4, c0, true); foreach (int s in new[] { -1, 1 }) { Bx(s * 2.3 - 1.3, 86.4, -6.6, s * 2.3 + 1.3, 87.4, -5, black); Bx(s * 2.4 - 1.6, 88.4, -6.8, s * 2.4 + 1.6, 89.2, -4.6, hair); Ball(g, s * 5.6 * u, 85.4 * u, 0, 0.9 * u, 2 * u, 1.4 * u, skin); R(s * 0.4, 82.9, -6.4, s * 3.0, 82.2, -5.6, 0.55, 0.4, hair); } R(0, 87, -5.6, 0, 84.4, -6.8, 0.8, 1.1, skin); Bx(-1.4, 81.2, -6.2, 1.4, 81.9, -5, m3);
            for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; Limb(Sh[i], El[i], 4.4, 4.6, 4.2, 4.4, robe, -1); Limb(Sh[i] + P(-s * 1, 3.6, 0), Mix(Sh[i], El[i], 0.62) + P(s * 0.8, 0, 0), 4.0, 5.4, 5.4, 5.8, (t, p, q) => { double fy = Frac(t * 4), fx = Frac(q * 1.6 + 0.5); return fy < 0.16 || t > 0.95 ? m3 : Abs(fx - 0.5) < 0.16 && Abs(fy - 0.55) < 0.24 ? stud : pl; }, 0.6); Limb(El[i], Mix(El[i], Ha[i], 0.86), 4.2, 4.4, 4.8, 5, (t, p, q) => t > 0.84 ? c0 : robe, -1); O(Ha[i], 2.7, skin); } Cape(11 * k, 74, 7);
        }
        // on a small figure an eye or a button is exactly one voxel, put on the front of what is there
        void Eyes(int px, int py, byte c) { foreach (int q in new[] { px, -px - 1 }) for (int z = -I(24 * u) - 2; z < 2; z++) if (g.Get(q, py, z) != 0) { g.Set(q, py, z, c); break; } }
        void Bones()
        {
            double k = w; byte bn = g.C(0xe4dcc6), bn1 = g.C(0xc7bc9f), bn2 = g.C(0x9d9176); if (a["metal"] > 0) { bn = m0; bn1 = m2; bn2 = m3; } Skeleton(5.4 * k, 46, 6.4 * k, 13 * k, 76, 16, 16, 4, 12); void Bone(V p, V q, double r) { R(p, q, r * 0.62, r * 0.62, bn); O(p, r, bn); O(q, r, bn); } for (int i = 0; i < 2; i++) { double s = i == 0 ? 1 : -1; Bone(Hi[i], Kn[i], 2.2); Bone(Kn[i], Fo[i], 2.0); R(Kn[i] + P(s * 1.6, -2, 1), Fo[i] + P(s * 1.4, 1, 0.6), 0.7, 0.7, bn1); for (int j = 0; j < 3; j++) R(Fo[i] + P(0, -2, 1), Fo[i] + P((j - 1) * 2.4, -3.2, -7.4), 1.2, 0.9, bn); O(Fo[i] + P(0, -2, 2), 1.9, bn1); }
            F(-9, 42, -5, 9, 54, 5, (x, y, z) => { double ax = Abs(x), q = Sq((ax - 4.6) / 4.2) + Sq((y - 49) / 4.4) + Sq((z - 0.4) / 3.6); return q < 1 && !(q < 0.5 && z < 0.4) || ax < 1.8 && Abs(y - 46) < 2.6 && Abs(z - 1) < 1.8 ? q < 0.62 ? bn1 : bn : 0; }); for (double y = 50; y < 87; y += 2.6) { O(0, y, 2.4, 1.7, bn); O(0, y, 4.2, 0.9, bn1); } for (int j = 0; j < 7; j++) { double y = 60.4 + j * 2.7, r = (6.6 + 2.6 * Sin((j + 1.4) / 8.0 * PI)) * k; for (double t = -PI / 2; t <= PI * 0.5 + 0.02; t += 0.05) foreach (int s in new[] { -1, 1 }) { double x = Cos(t) * r * s, z = 1.6 - Sin(t) * (t < 0 ? Min(3.6, r * 0.74) : r * 0.74); if (j < 2 && t > 1.0) break; O(x, y - 1.8 * Sin(Max(0, t)) + 0.4, z, 0.85, j % 2 == 0 ? bn : bn1); } } Bx(-1.2, 65, -6.6, 1.2, 77.4, -4.8, bn1);
            foreach (int s in new[] { -1, 1 }) { R(s * 1, 78, -4, s * 12.4 * k, 77.4, -0.4, 1.0, 1.2, bn); F(s > 0 ? 3 : -11, 64, 5, s > 0 ? 11 : -3, 76, 7, (x, y, z) => Abs(x) - 3 < (y - 63) * 0.72 && Abs(x) > 3.4 ? bn1 : 0); } bool tiny = u < 0.42; double hr = tiny ? Max(2.7, 6 * u) : 6 * u; Ball(g, 0, 91 * u + (tiny ? 0.4 : 0), 0.4 * u, hr, hr * 1.03, hr * 1.1, bn); Limb(P(0, 88, -2), P(0, 81.6, -3), 4.4, 4, 3.4, 3.4, bn, 0.7); if (tiny) { int ey = I(91 * u); bool dim = a["glow"] == 6; Eyes(1, ey, black); Eyes(1, ey - 1, dim ? black : eye); foreach (int x in new[] { -2, 0 }) for (int z = -8; z < 0; z++) if (g.Get(x, ey - 3, z) != 0) { g.Set(x, ey - 3, z, bn2); break; } } if (!tiny) foreach (int s in new[] { -1, 1 }) F(s * 2.6 - 2.2, 87.4, -9, s * 2.6 + 2.2, 92, -2, (x, y, z) => { double q = Sqrt(Sq((x - s * 2.5) / 1.9) + Sq((y - 89.6) / 1.9)); return q < 1 ? z < -3.4 ? -1 : q < 0.6 && a["glow"] != 6 ? eye : black : 0; }); if (!tiny) F(-1.4, 85, -8, 1.4, 88, -4.6, (x, y, z) => Abs(x) < (88 - y) * 0.42 + 0.2 ? black : 0); if (!tiny) F(-3.4, 82, -8, 3.4, 85, -5, (x, y, z) => g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) != 0 && (Abs(y - 83.6) < 0.45 || Frac(x * 0.55 + 0.25) < 0.3) ? bn2 : 0);
            for (int i = 0; i < 2; i++) { Bone(Sh[i], El[i], 2.0); Bone(El[i], Ha[i], 1.8); O(Ha[i], 2.2, bn); if (!Holds(i)) { V d = Ha[i] - El[i]; d = d * (1 / d.Len); foreach (double e in new[] { -1.7, -0.5, 0.8, 2 }) R(Ha[i] + P(e, 0, 0), Ha[i] + P(e * 1.4, 0, -0.6) + d * 5.4, 0.7, 0.6, bn); } } F(-9, 30, -6, 9, 52, 6, (x, y, z) => { double q = Sqrt(Sq(x / (8.4 * k)) + Sq(z / 5.4)), t = Atan2(z, x), low = 38 + 6 * Noise(t * 3 + 20, 4, seed) - (Abs(x) < 3 ? 4 : 0); return Abs(q - 1) < Max(0.12, 0.13 / u) && y > low && y < 51 ? y > 49 ? g.C(0x5a3a26) : Frac(t * 2.2) < 0.3 ? c2 : c0 : 0; }); if (a.On("cape")) Cape(11 * k, 78, 6);
        }
        void Samurai()
        {
            double k = w; byte lac = c0, lac1 = c1, edge = b0, un = g.C(0x2b2a30), un1 = g.C(0x3d3c45), red = g.C(0x9c2f2a), red1 = g.C(0xb84a3a); Func<double, double, double, byte> Lamel(double n) => (t, p, q) => { double f = Frac(t * n); return f < 0.22 ? un : f > 0.86 ? edge : Frac((p + q * 0.7) * 4.5) < 0.22 ? lac1 : lac; }; Bx(-15, 0, -8, 15, 3, 14, wood[2]); Bx(-13, 3, -6, 13, 25, 12, wood[0]); Bx(-14, 24, -7, 14, 27, 13, wood[1]); foreach (int s in new[] { -1, 1 }) { Bx(s * 13 - 0.6, 3, -7, s * 13 + 0.6, 25, -5, edge); Bx(s * 6 - 2.4, 10, -7, s * 6 + 2.4, 17, -5.6, edge); }
            foreach (int s in new[] { -1, 1 }) { V hip = P(s * 6, 31, -2), kn = P(s * 9 * k, 30, -15), ft = P(s * 9 * k, 3, -14); Limb(hip, kn, 5.4, 4.8, 5, 4.6, un1, 0.6); Limb(P(s * 7.6 * k, 34.6, -2), P(s * 9.4 * k, 27, -19.6), 5.8, 1.2, 6.4, 1.4, Lamel(4), 0.3); Limb(kn, ft, 4.2, 4.2, 3.4, 3.6, (t, p, q) => q > 0 && Frac(p * 2.6 + 0.25) < 0.5 ? un1 : t < 0.14 ? edge : un, 0.6); Limb(ft + P(0, 1, -1), ft + P(0, -3, -2), 3.6, 5.4, 4, 6.4, (t, p, q) => q > 0.6 ? un1 : un, 0.5); }
            for (int i = 0; i < 6; i++) { double t = i * PI / 3 + PI / 6 * 0 + PI / 2, x = Cos(t), z = Sin(t); if (Abs(x) < 0.1 && z > 0.9) continue; Limb(P(x * 9.4 * k, 46, z * 7.4), P(x * 14 * k, 29.6, z * 11.4 - (z < 0 ? 2 : 0)), Abs(z) > 0.6 ? 5.4 : 2, Abs(z) > 0.6 ? 1.2 : 5, Abs(z) > 0.6 ? 6.6 : 2, Abs(z) > 0.6 ? 1.4 : 6, Lamel(5), 0.3); } Limb(P(0, 68, 0), P(0, 44, 0), 11.4 * k, 8, 10 * k, 7.6, (t, p, q) => t < 0.1 ? edge : t < 0.34 ? q > 0 && Abs(p) < 0.6 ? un1 : un : Lamel(6)(t, p, q), -1); Bx(-9 * k, 64, -8.8, 9 * k, 65.4, -7, edge); foreach (int s in new[] { -1, 1 }) { O(s * 5, 62, -8.2, 1.4, edge); Limb(P(s * 7 * k, 71, 0), P(s * 7.4 * k, 66, 0), 2.4, 7.4, 2.6, 7.8, edge, 0.4); }
            foreach (int s in new[] { -1, 1 }) { V sh = P(s * 13 * k, 66, 0), el = P(s * 18 * k, 48, -3), ha = P(s * 11 * k, 36, -14); Limb(sh, el, 4, 4, 3.6, 3.6, (t, p, q) => Frac(t * 3 + p) < 0.5 ? un1 : lac, -1); Limb(el, ha, 3.6, 3.6, 3, 3, (t, p, q) => q < 0.3 && t > 0.2 ? un : un1, -1); O(ha, 2.9, un1); Limb(P(s * 15.4 * k, 71, 0), P(s * 20.4 * k, 49, 0), 1.3, 7.4, 1.5, 8.6, (t, p, q) => t < 0.12 ? edge : Lamel(6)(t, q, p), 0.3); }
            Limb(P(0, 74, 0), P(0, 67, 0), 4.6, 4.6, 6.4, 6, un1, -1); Ball(g, 0, 79 * u, 0, 5.4 * u, 6 * u, 5.8 * u, un); F(-6, 72, -9, 6, 81, -2, (x, y, z) => { double q = Sq(x / 5.4) + Sq((y - 77) / 5.4) + Sq((z + 0.6) / 6.6); if (q > 1) return 0; return Abs(y - 75.4) < 0.7 && Abs(x) < 2.6 ? black : Abs(y - 77.2 - Abs(x) * -0.18) < 0.7 && Abs(x) > 0.8 && Abs(x) < 4 ? g.C(0xd9d2c2) : y > 79.4 ? black : (int)(y * 0.7) % 3 == 0 ? red1 : red; }); R(0, 79, -6.4, 0, 77.4, -8, 0.9, 1.1, red1); foreach (int s in new[] { -1, 1 }) Bx(s * 2.4 - 1.1, 79.6, -6.4, s * 2.4 + 1.1, 80.6, -5, eye);
            Lt(0, 0.4, un, (y, t) => Frac(t / (2 * PI) * 16) < 0.2 ? edge : un1, 82, 7.4, 85, 7.4, 89, 6, 91.4, 3.4, 92.4, 1.4); Lt(0, 0.4, edge, null, 81.4, 7.9, 82.8, 7.9); Lt(0, 0.4, edge, null, 92, 1.6, 93.4, 1.2); Limb(P(0, 83.2, -5), P(0, 80.8, -10.4), 6.4, 0.6, 5, 0.6, (t, p, q) => t > 0.8 ? edge : un1, 0.4); F(-15, 68, -8, 15, 82, 14, (x, y, z) => { double v = (82 - y) / 13, r = 7.8 + v * 5.6, q = Sqrt(x * x + Sq(z - 0.4)); if (z < -1.6 - v * 0 || Abs(q - r) > Max(0.9, 0.62 / u)) return 0; return Lamel(4)(v, x / 10, z / 10); }); foreach (int s in new[] { -1, 1 }) { Limb(P(s * 7.6, 81, -2), P(s * 11.4, 78, -5), 2, 2.6, 2, 2.6, Rim(lac, edge, 0.24), 0.5); for (int i = 0; i < 24; i++) { double t = i / 23.0, x = s * (1.6 + 10.4 * Sin(t * 1.7)), y = 84.6 + 17 * t; R(x, y, -7.4 - t * 0.6, x, y + 0.8, -7.4 - t * 0.6, 1.7 - t * 1.0, 1.7 - t * 1.0, b1); } } O(0, 85.4, -8, 1.9, edge); // katana on the box
            if (a["weapon"] != 1) { double Y(double x) => 13 + 3.4 * Sin((x + 21) / 42 * PI); for (double x = -21; x < 21; x += 0.4) { V p = P(x, Y(x), -25); if (x < -9.4) O(p, 1.35, Frac(x * 0.45) < 0.5 ? un1 : lac); else O(p, 1.35, un); } Limb(P(-9.6, Y(-9), -25), P(-8.4, Y(-9), -25), 2.9, 2.7, 2.9, 2.7, edge, -1); foreach (int s in new[] { -1, 1 }) { Bx(s * 11.4 - 1.2, 0, -26, s * 11.4 + 1.2, Y(s * 11.4), -23.6, wood[0]); Bx(s * 11.4 - 1.2, 0, -27.4, s * 11.4 + 1.2, Y(s * 11.4) + 2, -26.2, wood[0]); Bx(s * 11.4 - 2.2, 0, -28, s * 11.4 + 2.2, 1.8, -22, wood[1]); } Bx(-11.4, 4, -25.4, 11.4, 5.6, -24.2, wood[1]); }
        }
        void Scarecrow()
        {
            double k = w; byte straw = g.C(0xd9b554), straw1 = g.C(0xe9cb72), straw2 = g.C(0xb8923c), sack = g.C(0xc9ab7c), sack1 = g.C(0xb0925f), pat = g.C(0xb44a34), hat = g.C(0x8a6a34), hat1 = g.C(0xa07f42), pants = g.C(0x5c4a3a); R(0, 0, 1, 0, 70, 1, 1.9, 1.9, wood[0], true); R(-31, 68, 1, 31, 68, 1, 1.6, 1.6, wood[1], true); for (int i = 0; i < 12; i++) { double t = i * PI / 6, r = 6 + 3 * Hash(i, 1, seed); Bx(Cos(t) * r - 0.6, 0, 1 + Sin(t) * r - 0.6, Cos(t) * r + 0.6, 2 + 3 * Hash(i, 2, seed), 1 + Sin(t) * r + 0.6, straw2); }
            Limb(P(0, 72, 0), P(0, 34, 0), 11 * k, 7, 13 * k, 9, (t, p, q) => { if (t > 0.97) return c2; if (q > 0.3 && Abs(p) < 0.05) return c2; if (q > 0.3 && Abs(p - 0.14) < 0.07 && Frac(t * 4 + 0.2) < 0.18) return b1; double px = (p + 0.5) * 4, py = t * 6; if (q > 0.2 && Abs(p + 0.52) < 0.24 && Abs(t - 0.62) < 0.10) return Abs(p + 0.52) > 0.18 || Abs(t - 0.62) > 0.078 ? straw1 : pat; return Abs(t - 0.52) < 0.025 ? g.C(0x5a3a26) : Frac(p * 2.4 + 0.2) < 0.12 ? c2 : c0; }, 0.7); foreach (int s in new[] { -1, 1 }) { Limb(P(s * 5, 37, 0), P(s * 7, 16 + 2 * s, 0), 4.6, 4.6, 5.4, 5.4, (t, p, q) => q > 0 && Abs(t - 0.5) < 0.16 && Abs(p) < 0.5 && s > 0 ? pat : pants, -1); for (int i = 0; i < 9; i++) { double t = i * 0.7; R(s * 7 + Cos(t) * 3, 18, Sin(t) * 3, s * 7 + Cos(t) * 5.4, 10 + 4 * Hash(i, s + 4, seed), Sin(t) * 5, 0.7, 0.6, i % 3 == 0 ? straw1 : i % 3 == 1 ? straw : straw2); } Limb(P(s * 8, 68.6, 0.6), P(s * 25, 66, 0.6), 5.4, 5, 5, 5, (t, p, q) => t > 0.94 ? c2 : Frac(t * 2.4 + 0.1) < 0.08 ? c1 : c0, -1); for (int i = 0; i < 10; i++) { double t = i * 0.63; R(s * 24, 66 + Cos(t) * 2.4, 0.6 + Sin(t) * 2.4, s * (30 + 3 * Hash(i, s + 8, seed)), 64 + Cos(t) * 5, 0.6 + Sin(t) * 5, 0.7, 0.6, i % 3 == 0 ? straw1 : i % 3 == 1 ? straw : straw2); } }
            Limb(P(0, 74.4, 0), P(0, 70.4, 0), 7.4, 6.4, 8.6, 7, (t, p, q) => Frac(Atan2(q, p) * 2.2) < 0.4 ? straw1 : straw, -1); Ball(g, 0, 82 * u, 0, 7.4 * u, 8 * u, 7.2 * u, sack); R(0, 75, 0, 0, 76.4, 0, 6.6, 6.6, g.C(0x8a5a34), true); foreach (int s in new[] { -1, 1 }) F(s * 3 - 2, 81.4, -9, s * 3 + 2, 86, -4, (x, y, z) => { double p = Abs(x - s * 3), q = Abs(y - 83.8); return g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) != 0 && (Abs(p - q) < 0.6 && p < 1.8) ? black : 0; }); F(-5, 76.6, -9, 5, 82, -3, (x, y, z) => { if (g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) == 0) return 0; double line = 78.0 + x * x * 0.10; return Abs(y - line) < 0.55 && Abs(x) < 4.6 || Abs(y - line) < 1.4 && Frac(x * 0.52 + 0.25) < 0.26 && Abs(x) < 4.6 ? black : 0; }); R(0, 82, -6, 0, 81, -9.4, 1.3, 0.7, g.C(0xd9762c)); Lt(0, 0, hat, (y, t) => Frac(t * 3.2 + y * 0.2) < 0.4 ? hat1 : hat, 87.4, 13.4, 88.8, 12.6, 88.9, 6.8, 95, 5.4, 99, 1.8); Lt(0, 0, pat, null, 88.8, 7.2, 90.8, 6.9); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) R(s * 6, 86, -2 + i * 1.6, s * (8.4 + Hash(i, 3, seed) * 2), 79 + 2 * Hash(i, 5, seed), -2 + i * 1.8, 0.7, 0.6, i % 2 == 0 ? straw : straw1);
            // a crow that is not afraid
            byte cr = g.C(0x26262c), cr1 = g.C(0x3a3b46); Ball(g, -24 * u, 73.6 * u, 1 * u, 2.6 * u, 2.9 * u, 4.2 * u, cr); O(-24, 77.4, -2.2, 2.0, cr); R(-24, 77.2, -3.8, -24, 76.6, -6, 0.8, 0.5, g.C(0x8f8a78)); R(-24, 73, 4, -24, 71.4, 8, 1.4, 1.0, cr1); foreach (int s in new[] { -1, 1 }) { R(-24 + s * 2.2, 74.4, 0, -24 + s * 1.9, 72.4, 5, 1.1, 0.7, cr1); R(-24 + s, 71, 0.6, -24 + s, 69, 0.6, 0.5, 0.5, g.C(0x8f8a78)); g.Set(I((-24 + s * 1.7) * u), I(78 * u), I(-3.0 * u), eye2); }
        }
        void Snowman()
        {
            double k = w; byte sn = g.C(0xf2f5f8), sn1 = g.C(0xdbe5ee), coal = g.C(0x2b2a2e), car = g.C(0xe57a2b), hat = g.C(0x34333c); void Sphere(double y, double r) => F(-r, Max(0, y - r), -r, r, y + r, r, (x, yy, z) => { double q = Sqrt(x * x + Sq(yy - y) + z * z); return q < r ? yy - y < -r * 0.42 ? sn1 : sn : 0; }); Sphere(18, 21 * k); Sphere(47, 16 * k); Sphere(70, 11.4 * k); F(-26, 0, -26, 26, 4, 26, (x, y, z) => { double q = Sqrt(x * x + z * z) + 1.6 * Sin(Atan2(z, x) * 5); return q < 25 - y * 1.6 && y < 3 ? sn : 0; }); void On(double x, double y, double r0, double cy, double rr, byte c) { double z = -Sqrt(Max(0, r0 * r0 - x * x - Sq(y - cy))); O(x, y, z, rr, c); } bool tiny = u < 0.42; if (tiny) { Eyes(0, I(42 * u), coal); if (I(52 * u) - I(42 * u) > 1) Eyes(0, I(52 * u), coal); Eyes(1, I(73.4 * u), coal); } else { On(0, 41, 16 * k, 47, 1.7, coal); On(0, 47.4, 16 * k, 47, 1.7, coal); On(0, 53.8, 16 * k, 47, 1.7, coal); foreach (int s in new[] { -1, 1 }) On(s * 4, 73.4, 11.4 * k, 70, 1.6, coal); } R(0, 70.4, -10 * k, 0, 69, -20 * k, 1.9, 0.6, car); for (int i = -3; i <= 3 && !tiny; i++) On(i * 1.7, 64.6 + i * i * 0.26, 11.4 * k, 70, 0.8, coal);
            Limb(P(0, 63.4, 0), P(0, 58.6, 0), 11.4 * k, 11.4 * k, 12.4 * k, 12.4 * k, (t, p, q) => Frac(Atan2(q, p) / (2 * PI) * 10) < 0.3 ? c1 : c0, -1); Limb(P(-6 * k, 60, -11.4 * k), P(-8 * k, 41, -15.6 * k), 2.7, 1.1, 3.2, 1.2, (t, p, q) => t > 0.92 ? Frac(p * 2) < 0.5 ? c1 : c2 : Frac(t * 4) < 0.35 ? c1 : c0, 0.2); double b0y = tiny ? Floor(78.6 * u) / u : 78.6, b1y = b0y + (tiny ? 1 / u : 1.8), brim = Max(14 * k, 2.6 / u), crown = Max(9.4 * k, 1.7 / u); Lt(0, 0, hat, (y, t) => tiny ? y > b1y && y < b1y + 1 / u ? c0 : hat : y > 81.4 && y < 85 ? c0 : hat, b0y, brim, b1y, brim, b1y + 0.01, crown, Max(96, b1y + (tiny ? 3 / u : 0)), crown * 1.06); foreach (int s in new[] { -1, 1 }) { V p = P(s * 14 * k, 51, 0), q = P(s * 28 * k, 62 + (s > 0 ? 4 : -6), -4); R(p, q, 1.3, 1.0, wood[0]); R(Mix(p, q, 0.72), q + P(-s * 2, 7, 0), 0.8, 0.7, wood[0]); R(Mix(p, q, 0.8), q + P(s * 4, -3, -1), 0.8, 0.7, wood[0]); Limb(Mix(p, q, 0.98), q + P(s * 4, 2, 0), 2.4, 2.4, 3, 3, c0, -1); if (s > 0) { V h = q + P(1, 0, 0); R(h.x, a["base"] == 4 ? 0 : -1, h.z, h.x, 84, h.z, 1.0, 1.0, wood[1], true); Limb(P(h.x, 84, h.z), P(h.x, 100, h.z), 1.6, 1.6, 6, 4, (t, a0, a1) => t < 0.14 ? c2 : Frac((a0 * 2.4 + a1) * 1.2) < 0.4 ? g.C(0xc49a44) : g.C(0xdcb660), -1); } }
        }
        void Dummy()
        {
            double k = w; byte bur = g.C(0xc6a874), bur1 = g.C(0xad8e5b), rope = g.C(0x8a6a3e), red = c0, wht = g.C(0xeee6d4); foreach (int q in new[] { 0, 1 }) { var p = q == 0 ? g : g.At(0, 0, 0, 1); p.Beam(-I(14 * u), 0, -U(1.8), I(14 * u), U(4), U(1.8), wood); } R(0, 0, 0, 0, 88, 0, 2.4, 2.4, wood[0], true); foreach (int s in new[] { -1, 1 }) { R(s * 11, 3, 0, s * 1.4, 18, 0, 1.4, 1.4, wood[1]); R(0, 3, s * 11, 0, 18, s * 1.4, 1.4, 1.4, wood[2]); } R(-26, 66, 0, 26, 66, 0, 2.2, 2.2, wood[1], true); Lt(0, 0, bur, (y, t) => Abs(y - 40) < 1.3 || Abs(y - 54) < 1.3 || Abs(y - 67) < 1.3 ? rope : Frac(t / (2 * PI) * 14 + Sin(y * 0.3) * 0.1) < 0.16 ? bur1 : bur, 30, 8 * k, 34, 11 * k, 46, 12 * k, 60, 12.6 * k, 70, 11 * k, 74, 6 * k); F(-9 * k, 46, -13.6 * k, 9 * k, 64, -4, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 55)); if (g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) == 0 || q > 8.4) return 0; return q < 1.8 ? red : q < 4 ? wht : q < 6.2 ? red : wht; }); Ball(g, 0, 83 * u, 0, 6.8 * u, 7.6 * u, 6.8 * u, bur); R(0, 75.6, 0, 0, 77, 0, 5, 5, rope, true); foreach (int s in new[] { -1, 1 }) { F(s * 2.6 - 1.7, 82, -8, s * 2.6 + 1.7, 86, -4, (x, y, z) => g.Get((int)Floor(x * u), (int)Floor(y * u), (int)Floor(z * u)) != 0 && Abs(Abs(x - s * 2.6) - Abs(y - 84)) < 0.6 ? black : 0); Limb(P(s * 14, 66, 0), P(s * 23, 66, 0), 4, 4, 3.6, 3.6, (t, p, q) => Frac(t * 3) < 0.22 ? rope : bur, -1); }
            Lt(0, 0, m0, (y, t) => y < 88.8 ? m2 : Frac(t / (2 * PI) * 4 + 0.03) < 0.07 ? m1 : m0, 87, 7.8, 91, 7.2, 94.4, 4.4, 96, 1.4); Bx(-0.9, 81.6, -8.4, 0.9, 88, -6.8, m1); Shield(P(23, 60, -5.4), 12); Blade(P(-24, 64, -3), P(0, 1, -0.05), 26); // arrows
            for (int i = 0; i < 3; i++) { double x = -5 + i * 4.4 + 2 * Hash(i, 1, seed), y = 47 + 15 * Hash(i, 2, seed); R(x, y, -10, x * 1.2, y + 2.4, -24, 0.5, 0.5, wood[1]); for (int j = 0; j < 4; j++) { double t = j * PI / 2; Bx(x * 1.2 + Cos(t) - 0.4, y + 2.2 + Sin(t) - 0.4, -24, x * 1.2 + Cos(t) + 0.4, y + 2.2 + Sin(t) + 0.4, -20.6, c1); } }
        }

        // ---- things in the hands ----
        void Blade(V grip, V d, double len) { d = d * (1 / d.Len); R(grip - d * 6, grip + d * 3, 1.0, 1.0, g.C(0x5a3a26), true); O(grip - d * 7, 1.7, b0); Limb(grip + d * 2.6, grip + d * 4.6, 6, 1.4, 6, 1.4, b0, 0.3); double th = Max(0.8, 0.62 / u); Local(grip + d * (len / 2 + 4), d, len / 2 + 3, (al, s, f) => { double t = (al + len / 2) / len; if (t < 0 || t > 1) return 0; double e = 2.5 * (t > 0.86 ? (1 - t) / 0.14 : 1) * (1 - t * 0.18); return Abs(s) < Max(e, 0.55 / u) && Abs(f) < th * (Abs(s) > e * 0.6 ? 0.8 : 1.1) ? Abs(s) < Max(0.5, 0.5 / u) ? steel2 : steel : 0; }); }
        void Shield(V c, double r) { F(c.x - r, c.y - r * 1.4, c.z - 3, c.x + r, c.y + r, c.z + 2, (x, y, z) => { double dx = Abs(x - c.x) / r, dy = (y - c.y) / r, e = dy > 0.1 ? 0.92 - Max(0, dy - 0.86) : 0.92 * Sqrt(Max(0, 1 - Sq((dy - 0.1) / 1.45))); if (dx > e || dy > 0.98 - dx * 0.10) return 0; double bow = c.z - 1.4 + dx * dx * 2.6; if (Abs(z - bow) > Max(0.9, 0.62 / u)) return 0; if (dx > e - 0.13 || dy > 0.84 - dx * 0.1) return m1 == 0 ? steel : steel; return dx < 0.11 || Abs(dy - 0.18) < 0.11 ? b1 : (x > c.x) == (dy > 0.18) ? c0 : c2; }); O(c.x, c.y + r * 0.18, c.z - 2.0, 1.9, b0); }
        void Weapon()
        {
            if (weapon == 1) return; V h = Ha[0]; bool guard = pose == 2, up = pose == 3; V d = up ? P(0.16, 1, -0.22) : P(0.05, -0.72, -0.62); double mid = guard ? (Ha[0].z + Ha[1].z) / 2 - 0.6 : 0, hy = Max(Ha[0].y, Ha[1].y); switch (weapon)
            {
                case 2: if (guard) Blade(P(0, hy, mid), P(0, -1, 0), Max(10, hy - 5)); else Blade(h, d, up ? 46 : Min(44, h.y / 0.76 - 4)); break;
                case 6: if (guard) { Shield(P(0, hy - 24, mid - 2.4), 15); R(P(0, hy - 20, mid - 3), P(0, hy - 20, mid + 9), 1.4, 1.4, black); Blade(P(0, hy, mid + 2.4), P(0, -1, 0), Max(10, hy - 5)); break; } Blade(h, d, up ? 46 : Min(44, h.y / 0.76 - 4)); Shield(Ha[1] + P(-1.4, 4, -5), 14); R(Ha[1], Ha[1] + P(-1, 3, -7), 1.4, 1.4, black); break;
                case 3: case 4:
                    {
                        V p = guard ? P(0, hy + 5, mid) : up ? h - P(0.16, 1, -0.22) * 9 : P(h.x, h.y - 12, h.z), q = guard ? P(0, 10, mid) : up ? h + P(0.16, 1, -0.22) * 32 : P(h.x, Min(96, h.y + 40), h.z); R(p, q, 1.3, 1.3, wood[0], true); foreach (double t in new[] { 0.05, 0.95 }) R(Mix(p, q, t - 0.04), Mix(p, q, t + 0.04), 1.7, 1.7, b0, true); V n = q - p; if (weapon == 3) Local(q, n, 14, (al, s, f) => { double ax = Abs(s), e = ax > 7.6 ? 6 : ax > 6 ? 4.6 : 5.2; return ax < 10.4 && Abs(al) < e && Abs(f) < e - 0.4 ? ax > 7.6 ? m1 : ax > 6 ? b0 : Abs(al) < 1 && Abs(f) > 4 ? b0 : m2 : 0; });
                        else Local(q - n * (5 / n.Len), n, 18, (al, s, f) => { double ax = Abs(s), th = 1.6 - ax * 0.09; double c = Sqrt(Sq(al) + Sq(ax - 1)); if (Abs(f) > Max(th, 0.55 / u)) return Abs(f) < 2.2 && ax < 2.2 && Abs(al) < 4 ? b0 : 0; if (ax < 2.4 && al > 0 && al < 12 - ax * 3) return steel2; bool bl = c < 13 && Abs(al) < 2.4 + ax * 0.72 && ax > 1; return bl ? c > 11.4 ? steel : ax < 5 && Abs(al) < 1 ? b0 : steel2 : ax < 2.4 && Abs(al) < 4 ? b0 : 0; }); break;
                    }
                case 5: case 8:
                    {
                        double x = h.x, z = h.z, top = weapon == 5 ? 112 : 122; if (up) { x = h.x; } V p = P(x, 0, z), q = P(x, top, z); if (up) { p = P(x, h.y - 34, z); q = P(x, h.y + 26, z); } R(p, q, 1.15, 1.15, wood[0], true); if (weapon == 5) { V n = P(0, 1, 0); Local(q, n, 17, (al, s, f) => { double ax = Abs(s), th = Max(0.8, 0.55 / u); if (Abs(f) > th) return ax < 1.8 && Abs(f) < 1.8 && al > -9 && al < 1 ? b0 : 0; if (al > 0 && al < 15 && ax < 1.9 * Sin(Min(1, (al + 3) / 8.0) * PI / 2) * Min(1, (15 - al) / 8)) return ax < 0.5 ? steel2 : steel; if (s > 0 && s < 9.4 && Abs(al + 4) < 3 + s * 0.5 && Sqrt(Sq(s - 2) + Sq(al + 4)) < 8.4) return s > 6.4 ? steel : steel2; return s < 0 && s > -7 && Abs(al + 4 - s * 0.12) < 1.9 * (1 + s / 7.4) ? steel2 : 0; }); for (int i = 0; i < 8; i++) { double t = i * PI / 4; R(x, q.y - 9, z, x + Cos(t) * 1.8, q.y - 16, z + Sin(t) * 1.8, 0.7, 0.8, i % 2 == 0 ? c0 : c1); } }
                        else { O(x, q.y + 2, z, 2.2, b1); R(x - 1, q.y - 3, z, x + 21, q.y - 3, z, 0.9, 0.9, wood[1], true); F(x + 1, q.y - 45, z - 3, x + 21, q.y - 3, z + 3, (px, y, pz) => { double v = (q.y - 3 - y) / 42, lx = px - x - 11, bot = 8 - Abs(lx) * 0.7; if (y < q.y - 45 + bot || Abs(lx) > 9.4) return 0; double fo = z + 1.0 * Sin(v * 5 + lx * 0.2) * v; if (Abs(pz - fo) > Max(0.6, 0.55 / u)) return 0; double q0 = Sqrt(lx * lx + Sq(y - q.y + 20)); return Abs(lx) > 8.4 || y < q.y - 43.4 + bot ? b1 : q0 < 6.4 && q0 > 4.6 || q0 < 2.2 ? b1 : Sin(v * 5 + lx * 0.2) > 0.5 ? c1 : c0; }); }
                        break;
                    }
                case 7:
                    {
                        V c = h + P(0, up ? -13 : -13, up ? -3 : -1); byte li = g.C(0xf7b13a), li2 = g.C(0xfde08a); R(h + P(0, -1, 0), c + P(0, 5, 0), 0.6, 0.6, black); Limb(c + P(0, 5.4, 0), c + P(0, 3.4, 0), 1.6, 1.6, 4.4, 4.4, black, 0.4); Limb(c + P(0, 3.4, 0), c + P(0, -5, 0), 3.2, 3.2, 3.2, 3.2, (t, p, q) => Abs(p) > 0.72 && Abs(q) > 0.72 ? black : t > 0.4 && Abs(p) < 0.5 ? li2 : li, 0); Limb(c + P(0, -5, 0), c + P(0, -6.6, 0), 4.2, 4.2, 4.2, 4.2, black, 0.4); break;
                    }
            }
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
    // ---- signs ----
    static readonly string[] Signs = { "#.#,##.,#.#,##.,#..", ".#.,#.#,#.#,#.#,#.#", "#..,##.,#.#,##.,#..", "##.,#.#,##.,#.#,#.#", "..#,.#.,#..,.#.,..#", "#.#,#.#,.#.,#.#,#.#", "##.,#.#,##.,#..,#..", "#.#,###,#.#,###,#.#", ".#.,.##,##.,.#.,.#.", ".#.,###,#.#,.#.,.#.", "#..,##.,.##,..#,..#", "#.#,###,###,#.#,#.#", ".#.,#.#,.#.,#.#,#.#", "###,#..,##.,#..,###" };
    /// <summary>A rune 3 by 5 dots with its lower right corner (seen from the front) at x, y; it is drawn on what is already there.</summary>
    static void Rune(Pen g, int x, int y, int z, int which, int size, byte c, int deep = 1)
    {
        var rows = Signs[((which % Signs.Length) + Signs.Length) % Signs.Length].Split(',');
        for (int r = 0; r < 5; r++) for (int q = 0; q < 3; q++) if (rows[r][q] == '#') g.Box(x + (2 - q) * size, y + (4 - r) * size, z, x + (3 - q) * size, y + (5 - r) * size, z + deep, c);
    }
    // Letters 5 x 7: the letter and its seven rows, five dots each as one digit 0..V.
    const string Font = "AEHHVHHH BUHHUHHU CEHGGGHE DUHHHHHU EVGGUGGV FVGGUGGG GEHGNHHF HHHHVHHH IE44444E J72222IC KHIKOKIH LGGGGGGV MHRLLHHH NHHPLJHH OEHHHHHE PUHHUGGG QEHHHLID RUHHUKIH SFGGE11U TV444444 UHHHHHHE VHHHHHA4 WHHHLLLA XHHA4AHH YHHHA444 ZV1248GV "
        + "0EHJLPHE 14C4444E 2EH1248V 3V2421HE 426AIV22 5VGU11HE 668GUHHE 7V124888 8EHHEHHE 9EHHF12C .00000CC ,0000C48 !4444404 ?EH12404 -000V000 '4480000 :0CC0CC0 &CIK8LID +044V440 /01248G0 (2488842 )8422248 "
        + "АEHHVHHH БVGGUHHU ВUHHUHHU ГVGGGGGG Д6AAAAVH ЕVGGUGGV ЁAVGUGGV ЖLLE4ELL ЗEH161HE ИHHJLPHH ЙA4HJLPH КHIKOKIH Л799999H МHRLLHHH НHHHVHHH ОEHHHHHE ПVHHHHHH РUHHUGGG СEHGGGHE ТV444444 УHHHF11E Ф4ELLLE4 ХHHA4AHH ЦIIIIIV1 ЧHHHF111 ШLLLLLLV ЩLLLLLV1 ЪO88E99E ЫHHHPLLP ЬGGGUHHU ЭEH171HE ЮILLTLLI ЯFHHF59H %OP248J3 ";
    /// <summary>One line of text as rows of '#', letters it does not know are left out.</summary>
    static string[] Letters(string text)
    {
        var rows = new string[7];
        foreach (char ch in (text ?? "").ToUpperInvariant())
        {
            int at = ch == ' ' ? -1 : 0;
            for (; at >= 0 && at < Font.Length && Font[at] != ch; at += 9) { }
            if (at >= Font.Length) continue;
            for (int r = 0; r < 7; r++)
            {
                int bits = at < 0 ? 0 : "0123456789ABCDEFGHIJKLMNOPQRSTUV".IndexOf(Font[at + 1 + r]);
                if (rows[r]?.Length > 0) rows[r] += ".";
                for (int b = at < 0 ? 2 : 4; b >= 0; b--) rows[r] += (bits >> b & 1) != 0 ? '#' : '.';
            }
        }
        for (int r = 0; r < 7; r++) rows[r] = rows[r] ?? "";
        return rows;
    }
    // Small letters 5 high: the letter, its width and its five rows, the dots of a row as one digit 0..V.
    const string TinyFont = "A325755 B365656 C334443 D365556 E374647 F374644 G334553 H355755 I111111 J311152 K355655 L344447 M5HRLHH N49DB99 O325552 P365644 Q469967 R365655 S334216 T372222 U355557 V355552 W5HHLLA X355255 Y355222 Z371247 "
        + "0375557 1326227 2361247 3361216 4355711 5374616 6334652 7371222 8325252 9325316 .100001 ,200012 !111101 ?361202 -300700 '111000 :101010 +302720 &44A4A5 (212221 )221112 "
        + "А325755 Б374656 В365656 Г374444 Д566AVH Е374647 Ё374647 Ж5LELLL З361216 И499BD9 Й499BD9 К355655 Л437999 М5HRLHH Н355755 О325552 П375555 Р365644 С334443 Т372222 У355316 Ф5ELLE4 Х355255 Ц4999F1 Ч355711 Ш5LLLLV Щ5LLLLV Ъ466232 Ы5HHTLT Ь344656 Э361316 Ю5INLNI"
        + " Я335355 %351245 ";
    /// <summary>One line of small text as five rows of '#'.</summary>
    static string[] TinyLetters(string text)
    {
        var rows = new string[5];
        foreach (char ch in (text ?? "").ToUpperInvariant())
        {
            string bits = ch == ' ' ? "200000" : null;
            foreach (string s in TinyFont.Split(' ')) if (bits == null && s.Length > 6 && s[0] == ch) bits = s.Substring(1);
            if (bits == null) continue;
            int w = bits[0] - '0';
            for (int r = 0; r < 5; r++)
            {
                int v = "0123456789ABCDEFGHIJKLMNOPQRSTUV".IndexOf(bits[1 + r]);
                if (rows[r]?.Length > 0) rows[r] += ".";
                for (int b = w - 1; b >= 0; b--) rows[r] += (v >> b & 1) != 0 ? '#' : '.';
            }
        }
        for (int r = 0; r < 5; r++) rows[r] = rows[r] ?? "";
        return rows;
    }
    /// <summary>Lines of text (a slash begins a new one) in the largest letters that fit the width, cut off when even the small ones do not.</summary>
    static List<string[]> Layout(string text, double width, int most, out int size)
    {
        var parts = (text ?? "").Split('/', '\n'); size = 1;
        foreach (bool small in new[] { false, true })
        {
            var all = new List<string[]>(); int wide = 1;
            var lines = new List<string>();
            foreach (var s in parts)
            {
                string now = "";
                if (small) foreach (var word in s.Trim().Split(' ')) { string next = now.Length == 0 ? word : now + " " + word; if (now.Length > 0 && TinyLetters(next)[0].Length > width) { lines.Add(now); next = word; } now = next; }
                lines.Add(small ? now : s.Trim());
            }
            foreach (var s in lines)
            {
                var line = s; var rows = small ? TinyLetters(line) : Letters(line);
                while (small && rows[0].Length > width && line.Length > 1) { line = line.Substring(0, line.Length - 1); rows = TinyLetters(line); }
                wide = Max(wide, rows[0].Length); all.Add(rows);
            }
            if (wide > width && !small) continue;
            size = Clamp((int)(width / wide), 1, most); return all;
        }
        return new List<string[]>();
    }
    /// <summary>Edges crumble: k 0..1 how much, u the size of a unit in voxels, keep(colour) stays whole.</summary>
    static void Erode(Pen g, double u, double k, int seed, Func<byte, bool> keep, int from = int.MinValue)
    {
        if (k <= 0 || !g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return;
        int rounds = Max(1, (int)Round(k * 2.6 * u)); double limit = 0.87 - k * 0.48; y0 = Max(y0, from);
        for (int q = 0; q < rounds; q++)
        {
            var gone = new List<(int, int)>[x1 - x0 + 1];
            System.Threading.Tasks.Parallel.For(x0, x1 + 1, x =>
            {
                var list = new List<(int, int)>();
                for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++)
                {
                    byte c = g.Get(x, y, z); if (c == 0) continue;
                    int open = g.Get(x - 1, y, z) == 0 || g.Get(x + 1, y, z) == 0 ? 1 : 0; if (g.Get(x, y + 1, z) == 0) open++; if (open == 0) continue; if (g.Get(x, y, z - 1) == 0 || g.Get(x, y, z + 1) == 0) open++;
                    if (open > 1 && !keep(c) && Noise(x / (4.6 * u) + 60, y / (4.2 * u) + z / (5.4 * u) + 60, seed + 3) > limit) list.Add((y, z));
                }
                gone[x - x0] = list;
            });
            for (int x = x0; x <= x1; x++) foreach (var v in gone[x - x0]) g.Set(x, v.Item1, v.Item2, 0);
        }
    }
    /// <summary>Moss on top faces and low on the sides.</summary>
    static void Overgrow(Pen g, double u, int seed, byte a, byte b, Func<byte, bool> keep, int from = int.MinValue)
    {
        if (!g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; y0 = Max(y0, from);
        System.Threading.Tasks.Parallel.For(x0, x1 + 1, x =>
        {
            for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++)
            {
                byte c = g.Get(x, y, z); if (c == 0) continue; bool top = g.Get(x, y + 1, z) == 0;
                if (!top && g.Get(x - 1, y, z) != 0 && g.Get(x + 1, y, z) != 0 && g.Get(x, y, z - 1) != 0 && g.Get(x, y, z + 1) != 0 || keep(c)) continue;
                double m = Noise(x / (4.4 * u) + 80, y / (4.4 * u) + z / (4.8 * u) + 80, seed + 11);
                if (m > (top ? 0.52 : 0.59 + 0.28 * (y - y0) / Max(1.0, y1 - y0))) g.Set(x, y, z, top && m > 0.7 ? b : a);
            }
        });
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
