using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class WindmillGenerator : IShapeGenerator
{
    public string Name => "Windmill";
    public string DisplayName => Lang.L("Windmill", "Ветряная мельница");
    public string Description => Lang.L(
        "Dutch tower and smock mills, a post mill, a Greek mill with triangular sails, a Russian log mill and a small wind pump. Height is up to the cap in voxels, 16 per block: about 64 for a table model, 200 and more for a real mill.",
        "Голландская башенная и шатровая, столбовая, греческая с треугольными парусами, русская рубленая и ветряной насос. Высота — до верха шапки в вокселях, 16 на блок: около 64 — макет на стол, 200 и больше — настоящая мельница.");

    static readonly string[] Kinds = { "Tower|Stone tower mill (Dutch)|Башенная каменная (голландская)", "Smock|Smock mill, eight-sided wooden|Шатровая восьмигранная деревянная", "Post|Post mill on a trestle|Столбовая на козлах", "Greek|Greek island mill|Греческая островная", "Log|Russian log mill|Русская рубленая", "Pump|American wind pump|Ветряной насос (США)" };
    static readonly string[] Sails = { "Cloth|Lattice with cloth|Решётка с парусиной", "Lattice|Bare lattice|Голая решётка", "Boards|Boards|Дощатые", "Jib|Triangular sails|Треугольные паруса" };
    static readonly string[] Walls = { "Auto|Auto|Авто", "White|Whitewashed|Побелённые", "Stone|Grey stone|Серый камень", "Brick|Red brick|Красный кирпич", "Thatch|Thatched|Камыш", "Wood|Brown boards|Коричневые доски", "Green|Green boards|Зелёные доски", "Dark|Tarred black|Чёрные смолёные" };
    static readonly int[] WallRgb = { 0, 0xe6e1d4, 0x918d84, 0x94503c, 0xa48b58, 0x7e5838, 0x51694a, 0x36322f };
    static readonly string[] Caps = { "Auto|Auto|Авто", "Boat|Boat-shaped|Лодочкой", "Cone|Cone|Конус", "Gable|Gabled|Двускатная", "Dome|Dome|Купол" };
    static readonly string[] CapColours = { "Auto|Auto|Авто", "Thatch|Thatch|Солома", "Red|Red|Красная", "Dark|Dark shingles|Тёмный гонт", "Green|Green|Зелёная", "Blue|Blue|Синяя", "Grey|Grey|Серая" };
    static readonly int[] CapRgb = { 0, 0xb29655, 0x98422f, 0x4c3c30, 0x4e6a45, 0x3d5f8e, 0x6c6f72 };
    static readonly string[] Cloths = { "Cream|Cream|Кремовая", "White|White|Белая", "Red|Red-brown|Красно-коричневая", "Blue|Blue|Синяя" };
    static readonly int[] ClothRgb = { 0xe3d8bd, 0xf0eee8, 0xa3513a, 0x5b7ba3 };
    static readonly string[] Bases = { "Hill|Green mound|Зелёный холмик", "Yard|Paved yard|Мощёный двор", "None|None|Нет" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Mill", "Мельница", Kinds), Slider("height", "Height, voxels", "Высота, вокс.", 48, 16, 480), Slider("wide", "Thickness, %", "Толщина, %", 100, 70, 150), Menu("sails", "Sails", "Крылья", Sails),
        Slider("count", "Number of sails", "Число крыльев", 4, 3, 12), Slider("reach", "Length of the sails, %", "Длина крыльев, %", 100, 60, 130), Slider("turn", "Sails turned, degrees", "Поворот крыльев, градусы", 45, 0, 90),
        Menu("walls", "Walls", "Стены", Walls), Menu("cap", "Cap", "Шапка", Caps), Menu("capcolour", "Cap colour", "Цвет шапки", CapColours), Menu("cloth", "Cloth", "Парусина", Cloths),
        Check("stage", "Balcony round the mill", "Балкон вокруг", true), Check("barn", "Barn beside it", "Пристройка", false), Check("sacks", "Sacks, millstone and cart wheel", "Мешки, жёрнов и колесо", false), Menu("base", "Ground", "Земля", Bases, 2) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Mill(new Args(p, Parameters)).Build();

    sealed class Mill
    {
        readonly Args a; readonly Pen g = new Pen(); readonly double H, u, w; readonly int kind; readonly byte wall, wall2, band, cap, cap2, cloth, dark, iron, stone, stone2, glass; readonly byte[] wood, light;
        double hubY, hubZ;
        public Mill(Args a)
        {
            this.a = a; kind = a["kind"]; H = a["height"]; u = H / 72; w = a["wide"] / 100.0; int m = a["walls"]; if (m == 0) m = new[] { 3, 4, 5, 1, 5, 0 }[kind]; int rgb = WallRgb[m]; if (kind == 5) rgb = 0x8a8f93;
            wall = g.C(rgb); wall2 = g.C(Tint(rgb, m == 1 ? 0.93 : 0.86)); band = g.C(m == 1 ? 0xb9b2a1 : 0xe3ddcf); int c = a["capcolour"]; if (c == 0) c = new[] { 3, 1, 3, 1, 3, 2 }[kind]; cap = g.C(CapRgb[c]); cap2 = g.C(Tint(CapRgb[c], 0.84));
            cloth = g.C(ClothRgb[a["cloth"]]); dark = g.C(0x2e2925); iron = g.C(0x3f4245); stone = g.C(0x8e8a81); stone2 = g.C(0xa19d93); glass = g.C(0xf0cf80); wood = g.Wood(0x6d4a2e); light = g.Wood(0xa57c4d);
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));

        public GeneratedShape Build()
        {
            if (kind == 5) Pump(); else if (kind == 2) Post(); else Tower();
            Blades(); if (a.On("barn") && kind != 5) Barn(); if (a.On("sacks") && kind != 5) Things(); Ground(); Crumbs(g.S, 4);
            Join(g.S, Max(1, (int)Ceiling(u))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }

        void Tower()
        {
            bool eight = kind == 1, log = kind == 4; double r0 = (kind == 3 ? 15.5 : kind == 4 ? 15 : 16.5) * u * w, r1 = r0 * (kind == 3 ? 0.88 : kind == 1 ? 0.60 : kind == 4 ? 0.70 : 0.66), top = (kind == 3 ? 44 : 54) * u, foot = eight ? 13 * u : kind == 4 ? 4 * u : 3 * u; int t = Max(2, U(3));
            double K(double x, double z) { if (kind == 0 || kind == 3) return Sqrt(x * x + z * z); double m = Max(Abs(x), Abs(z)); return Max(m, (Abs(x) + Abs(z)) * 0.7071 * (log ? 1.0 : 1)); }
            int ch = Max(2, U(3)), stage = I(eight ? foot + 2 * u : 20 * u); bool brick = a["walls"] == 3 || a["walls"] == 0 && kind == 0;
            g.Fill(-r0 * 1.15, 0, -r0 * 1.15, r0 * 1.15, top, r0 * 1.15, (x, y, z) =>
            {
                double q = K(x, z), r = y < foot && eight ? r0 * 1.02 : r0 + (r1 - r0) * (y - (eight ? foot : 0)) / (top - (eight ? foot : 0)); if (kind == 3 && y > top - 2 * u) r += 1; if (y < 2.5 * u) r += 1; if (q > r || q < r - t - 1) return 0; double b = Atan2(z, x); int row = (int)(y / ch);
                if (y < (eight ? foot : 2.5 * u)) return eight ? ((int)(y / ch) + (int)((b + 4) * r / (3 * ch))) % 2 == 0 ? stone : stone2 : stone;
                if (y > top - 2 * u) return kind == 3 ? wall2 : band;
                if (log) { double e = (b / (PI / 4) + 0.5); e = Abs(e - Floor(e) - 0.5) * 2; int lh = Max(2, U(3.4)); return (int)y % lh == lh - 1 && u > 0.6 ? q > r - 1 ? 0 : wall2 : e > 0.88 ? wood[0] : wall; }
                if (eight) { double e = b / (PI / 4) - 0.5; e = Abs(e - Round(e)) * PI / 4 * r; if (e < Max(1, 1.2 * u)) return band; return (int)(y / Max(2, U(4))) % 2 == 0 ? wall : wall2; }
                if (brick) return row % 6 == 5 ? wall2 : wall; return kind == 3 ? (Sin(b * 7 + row * 2.4) > 0.93 ? wall2 : wall) : row % 5 == 4 ? wall2 : wall;
            });
            if (kind == 0) foreach (double q in new[] { 0.36, 0.68 }) { double y = top * q, r = r0 + (r1 - r0) * q + 0.9; Lathe(g, 0, 0, new[] { y, r, y + Max(1, u), r }, band, 0); }
            // windows on four sides and doors
            double R(double y) => (eight && y < foot ? r0 : r0 + (r1 - r0) * (y - (eight ? foot : 0)) / (top - (eight ? foot : 0))) * (eight || log ? 1 : 1);
            void Hole(int turn, double y, double ww, double hh, bool door) { var q = g.At(0, 0, 0, turn); int f = -I(R(y)) - 1, hw = Max(1, I(ww * u / 2)), h = Max(3, I(hh * u)), y0 = I(y); q.Box(-hw - 1, y0 - (door ? 0 : 1), f, hw + 1, y0 + h + 1, f + t + 2, door || eight || log ? wood[0] : band); q.Box(-hw, y0, f, hw, y0 + h, f + t, 0); if (door) { q.Box(-hw, y0, f + 1, hw, y0 + h, f + 3, light[0]); q.Box(-hw, y0 + h / 2, f + 1, hw, y0 + h / 2 + 1, f + 2, wood[1]); q.Set(hw - 1, y0 + h / 2 - 1, f, iron); } else { q.Box(-hw, y0, f + 1, hw, y0 + h, f + 2, glass); if (hw > 1) q.Box(0, y0, f + 1, 1, y0 + h, f + 2, wood[0]); q.Box(-hw, y0 + h / 2, f + 1, hw, y0 + h / 2 + 1, f + 2, wood[0]); } }
            Hole(0, 0, 7, 11, true); for (int s = 0; s < 4; s++) { if (s > 0) Hole(s, 5 * u, 4, 6, false); Hole(s, (kind == 3 ? 27 : 34) * u, 4, 6, false); if (kind != 3) Hole(s, 45 * u, 3, 4.5, false); }
            bool deck = a.On("stage") && kind != 3 && kind != 4;
            if (deck)
            {
                double rs = R(stage), o = rs + 7.5 * u; int th = Max(1, U(1.4)), rail = U(6);
                g.Fill(-o * 1.1, stage, -o * 1.1, o * 1.1, stage + th + rail + 1, o * 1.1, (x, y, z) => { double q = K(x, z); if (q > o || q < rs - 1) return 0; if (y < stage + th) return ((int)Floor((Atan2(z, x) + 4) * o / Max(2, U(3))) & 1) == 0 ? light[1] : light[2]; if (q < o - 1.3) return 0; double b = (Atan2(z, x) + PI) / (2 * PI) * 24; return y > stage + th + rail - 1 && y < stage + th + rail || Abs(y - stage - th - rail / 2.0) < 0.6 && u > 0.8 || Abs(b - Round(b)) * 2 * PI * o / 24 < Max(0.6, 0.8 * u) ? light[0] : 0; });
                for (int i = 0; i < 12; i++) { double b = i * PI / 6 + PI / 12; double yb = stage - 8 * u, rb = R(yb); Strut(g, Cos(b) * (rb - 1), yb, Sin(b) * (rb - 1), Cos(b) * (o - 1.5 * u), stage, Sin(b) * (o - 1.5 * u), Max(1.3, 1.6 * u), wood); }
                Hole(0, stage + th, 6, 9, true);
            }
            Cap(top, r1 * (kind == 3 ? 1.08 : 1.12)); double back = 0;
            if (kind != 3) { hubY = top + 6 * u; hubZ = -r1 * 1.12 - 5 * u; Shaft(r1 * 0.4); } else { hubY = top + 5 * u; hubZ = -r1 * 1.05 - 6 * u; Shaft(r1 * 0.4); }
            // tail pole with a winch turning the cap
            if (kind == 1 || kind == 0) { double by = deck ? stage + 3 * u : 5 * u, bz = R(by) + 6 * u; Strut(g, 0, top + 4 * u, r1 + 2 * u, 0, by, bz, Max(1.3, 1.9 * u), wood); foreach (int s in new[] { -1, 1 }) Strut(g, s * r1 * 0.9, top + 3 * u, r1 * 0.5, 0, by + 3 * u, bz - 1 * u, Max(1.2, 1.4 * u), wood); Strut(g, -r1 * 1.05, top + 3 * u, r1 * 0.55, r1 * 1.05, top + 3 * u, r1 * 0.55, Max(1.3, 1.8 * u), wood); }
        }

        void Shaft(double inner) { Rod(g, 0, hubY, inner, 0, hubY, hubZ - 4 * u - 1.5, Max(1.2, 2 * u), Max(1.2, 2 * u), wood[2], true); g.Box(-U(2.6), I(hubY) - U(2.6), I(hubZ) - U(2), U(2.6), I(hubY) + U(2.6), I(hubZ) + U(2), iron); }

        void Cap(double y0, double r)
        {
            int c = a["cap"]; if (c == 0) c = new[] { 0, 1, 1, 2, 3, 0 }[kind]; if (kind == 0) c = a["cap"] == 0 ? 1 : c; Lathe(g, 0, 0, new[] { y0 - 1, r * 0.9, y0 + 1.6 * u, r * 0.96 }, wood[1]); y0 += 1.4 * u; double hh = 15 * u; int sk = Max(2, U(2.4));
            byte P(double y) => (int)(y / Max(2, U(2.6))) % 2 == 0 ? cap : cap2;
            if (c == 1 || c == 4) // rounded: boat keeps a ridge from front to back
                g.Fill(-r * 1.1, y0, -r * 1.2, r * 1.1, y0 + hh, r * 1.2, (x, y, z) => { double t = (y - y0) / hh, wx = c == 4 ? Sqrt(Max(0, 1 - t * t)) : Pow(Max(0, 1 - t), 0.62) + 0.03, wz = c == 4 ? wx : 1.0 + (0.12 - t * 0.42); double q = c == 4 ? Sqrt(x * x + z * z) / (r * wx) : Sqrt(Sq(x / (r * wx)) + Sq(z / (r * wz)) * (0.35 + 0.65 * Sq(z / (r * wz)))); double q2 = q * 1; return q > 1 ? 0 : q < 1 - 2.0 * sk / r && t < 0.75 ? 0 : c == 1 && Abs(x) < Max(1, u) && t > 0.85 ? cap2 : P(y); });
            if (c == 2) { double top = kind == 3 ? 17 * u : 19 * u; Lathe(g, 0, 0, new[] { y0, r * 1.16, y0 + 2 * u, r * 1.05, y0 + top, 0.8 }, cap, 0, (y, t) => P(y)); }
            if (c == 3) { int n = I(r * 1.12); for (int i = 0; i < n; i++) { int y = I(y0 + hh * 0.98 - i * hh * 0.98 / n); foreach (int s in new[] { -1, 1 }) { int x = s > 0 ? i : -i - 1; g.Box(x, y - 1, -n, x + 1, y + sk + 1, n, i / Max(2, U(3)) % 2 == 0 ? cap : cap2); if (i < n - U(1.5)) { g.Box(x, I(y0) - 1, -n + U(2), x + 1, y, -n + U(2) + U(2), wall); g.Box(x, I(y0) - 1, n - U(4), x + 1, y, n - U(2), wall); } } } g.Box(-1, I(y0 + hh), -n - 1, 1, I(y0 + hh) + sk + 1, n + 1, wood[2]); }
            if (kind != 2) { Rod(g, 0, y0 + hh * (c == 2 ? 1.15 : 0.95), 0, 0, y0 + hh * (c == 2 ? 1.5 : 1.35), 0, Max(0.75, 0.7 * u), 0.6, iron); }
        }

        void Post()
        {
            // trestle on four piers, the whole house turns on the post
            foreach (int s in new[] { -1, 1 }) { double k = 17 * u * w; g.Box(I(s * k) - U(3.4), 0, -U(3.4), I(s * k) + U(3.4), U(6), U(3.4), stone); g.Box(-U(3.4), 0, I(s * k) - U(3.4), U(3.4), U(6), I(s * k) + U(3.4), stone); Strut(g, s * (k + 1 * u), 7.6 * u, 0, s * 2 * u, 25 * u, 0, Max(1.6, 3.2 * u), wood); Strut(g, 0, 7.6 * u, s * (k + 1 * u), 0, 25 * u, s * 2 * u, Max(1.6, 3.2 * u), wood); }
            g.Box(-I(20 * u * w), U(6), -U(1.8), I(20 * u * w), U(9.4), U(1.8), wood[1]); g.Box(-U(1.8), U(6), -I(20 * u * w), U(1.8), U(9.4), I(20 * u * w), wood[2]); g.Box(-U(2.8), U(6), -U(2.8), U(2.8), U(30), U(2.8), wood[0]);
            int hw = I(11 * u * w), hd = I(15 * u * w), y0 = U(26), y1 = U(58), t = U(1.6), bw = Max(2, U(3)); g.Box(-hw - 1, y0 - U(2), -hd - 1, hw + 1, y0, hd + 1, wood[1]);
            for (int x = -hw; x < hw; x++) for (int z = -hd; z < hd; z++) { if (x >= -hw + t && x < hw - t && z >= -hd + t && z < hd - t) continue; int s = (Abs(x) == hw || x == -hw || x == hw - 1 ? z : x) + 4096; bool edge = (x < -hw + bw / 2 || x >= hw - bw / 2) && (z < -hd + bw / 2 || z >= hd - bw / 2); g.Box(x, y0, z, x + 1, y1, z + 1, edge ? wood[0] : s / bw % 2 == 0 ? wall : wall2); }
            g.Box(-hw - 1, I((y0 + y1) / 2.0), -hd - 1, hw + 1, I((y0 + y1) / 2.0) + U(1.6), hd + 1, wood[1]); g.Box(-hw + 1, I((y0 + y1) / 2.0), -hd + 1, hw - 1, I((y0 + y1) / 2.0) + U(1.6), hd - 1, light[1]);
            int c = a["cap"]; int n = hw + U(2.6), sk = Max(2, U(2)); double rise = c == 2 ? 1.5 : 1; for (int i = 0; i < n; i++) { double q = (i + 0.5) / n; int y = c != 1 && c != 4 ? I(y1 + n * rise * (1 - q)) : I(y1 + n * 1.05 * Sqrt(Max(0, 1 - q * q)) - 1); foreach (int s in new[] { -1, 1 }) { int x = s > 0 ? i : -i - 1; g.Box(x, y - 1 - (int)Ceiling(rise), -hd - U(3), x + 1, y + sk, hd + U(3), i / Max(2, U(3)) % 2 == 0 ? cap : cap2); if (i < hw) { g.Box(x, y1, -hd, x + 1, y, -hd + t, i / bw % 2 == 0 ? wall : wall2); g.Box(x, y1, hd - t, x + 1, y, hd, i / bw % 2 == 0 ? wall : wall2); } } }
            g.Box(-1, I(y1 + n * rise), -hd - U(3) - 1, 1, I(y1 + n * rise) + sk + 1, hd + U(3) + 1, wood[2]);
            foreach (int s in new[] { -1, 1 }) foreach (double y in new[] { 33.0, 48 }) foreach (double z in new[] { -6.0, 6 }) { int x = s > 0 ? hw - t : -hw - 1; g.Box(x, I(y * u), I(z * u) - U(2), x + t + 1, I((y + 6) * u), I(z * u) + U(2), wood[0]); g.Box(x, I(y * u) + 1, I(z * u) - U(2) + 1, x + t + 1, I((y + 6) * u) - 1, I(z * u) + U(2) - 1, glass); }
            // ladder and tail pole at the back
            int dw = U(3.4); g.Box(-dw - 1, y0, hd - t, dw + 1, y0 + U(13), hd + 1, wood[0]); g.Box(-dw, y0, hd - t, dw, y0 + U(12), hd + 1, light[0]); g.Box(-dw - U(3), y0 - U(2), hd, dw + U(3), y0, hd + U(7), light[1]);
            foreach (int s in new[] { -1, 1 }) Strut(g, s * (dw + 1), y0 - 1 * u, hd + 6 * u, s * (dw + 1), 0, hd + 26 * u, Max(1.2, 1.6 * u), wood); int st = I(y0 / Max(2.0, 2.6 * u)); for (int i = 0; i < st; i++) { double q = (i + 0.5) / st; g.Box(-dw, I((y0 - 1) * (1 - q)), I(hd + (6 + 20 * q) * u), dw, I((y0 - 1) * (1 - q)) + Max(1, U(1)), I(hd + (6 + 20 * q) * u) + U(2), light[1]); }
            Strut(g, 0, y0 - 1 * u, hd * 0.4, 0, 7 * u, hd + 34 * u, Max(1.4, 2.2 * u), wood); hubY = y1 + 3 * u; hubZ = -hd - 7 * u; Shaft(-hd + 2);
        }

        void Blades()
        {
            if (kind == 5) return; int n = a["count"]; if (kind == 3 && n == 4) n = 10; int type = a["sails"]; if (kind == 3 && type == 0) type = 3; double R = (kind == 3 ? 27 : kind == 2 ? 38 : 40) * u * a["reach"] / 100.0; R = Min(R, hubY - (a["base"] == 0 ? 0 : 1)); double zf = hubZ - 3 * u, bar = Max(1.2, 1.7 * u), wide = 7.4 * u; int cell = Max(2, U(3.4)); double a0 = a["turn"] * PI / 180;
            g.Fill(-R - wide, hubY - R - wide, zf - 3 * u - 1, R + wide, hubY + R + wide, zf + 2 * u + 1, (x, y, z) =>
            {
                double dy = y - hubY, q = Sqrt(x * x + dy * dy), d = z - zf; if (q > R + 0.5 && type != 3) return 0; if (q > R + 1) return 0; double b = Atan2(dy, x) - a0, step = 2 * PI / n; int k = (int)Round(b / step); b -= k * step; double along = q * Cos(b), side = q * Sin(b);
                if (Abs(side) < bar / 2 + 0.01 && Abs(d) < bar / 2 + 0.3 && along > 0) return wood[0];
                if (type == 3)      // a jib from every spar to the next one
                {
                    double rim = Abs(q - R + 0.6); if (rim < 0.75 && Abs(d) < 0.75) return wood[1]; double full = (Atan2(dy, x) - a0) / step; full -= Floor(full); return Abs(d) < 0.75 && q > 5 * u && q < R - 1 && full < 0.62 * Min(1, (R - q) / (R * 0.55) + 0.12) ? cloth : 0;
                }
                if (along < 6.5 * u || side < 0 && side > -1 && false) return 0; double s0 = bar / 2; bool edge = side > wide - 1 && side <= wide, lead = side < 0 && side > -1.8 * u - 1;
                if (lead && Abs(d + 0.5) < 0.75) return light[0];
                if (side < s0 || side > wide) return 0; int cx = (int)((along - 6.5 * u) / cell), rest = (int)((along - 6.5 * u) % cell); bool lath = rest == 0 || edge || u > 1.3 && Abs(side - wide / 2) < 0.6;
                if (type == 2) return Abs(d) < 0.75 ? cx % 2 == 0 ? light[0] : light[1] : 0;
                if (Abs(d) < 0.75 && lath) return light[1]; if (type == 0 && d > -1.75 && d <= -0.75 && !edge) return cloth; return 0;
            });
        }

        void Pump()
        {
            double top = 58 * u, r0 = 14 * u * w, r1 = 3 * u; byte steel = wall, steel2 = wall2; foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Strut(g, x * r0, 0, z * r0, x * r1, top, z * r1, Max(1.3, 1.5 * u), new[] { steel, steel, steel });
            for (int i = 0; i < 5; i++) { double q = i / 5.0, q2 = (i + 1) / 5.0, ra = r0 + (r1 - r0) * q, rb = r0 + (r1 - r0) * q2, ya = top * q, yb = top * q2; for (int s = 0; s < 4; s++) { var p = g.At(0, 0, 0, s); Line(p, -I(rb), I(yb), -I(rb), I(rb) - 1, I(yb), -I(rb), steel2); Line(p, -I(ra), I(ya), -I(ra), I(rb) - 1, I(yb), -I(rb), steel2); } }
            g.Box(-U(6), I(top), -U(6), U(6), I(top) + U(1.4), U(6), light[1]); hubY = top + 8 * u; hubZ = -7 * u; Rod(g, 0, top, 0, 0, hubY, 0, 1.6 * u, 1.4 * u, steel); Rod(g, 0, hubY, -9 * u, 0, hubY, 20 * u, Max(1, 1.2 * u), Max(1, u), steel2, true); double R = 17 * u * a["reach"] / 100; int n = Max(12, a["count"] * 2 + 4);
            g.Fill(-R, hubY - R, hubZ - 2 * u, R, hubY + R, hubZ + 2 * u, (x, y, z) => { double dy = y - hubY, q = Sqrt(x * x + dy * dy), d = z - hubZ; if (q > R) return 0; double b = (Atan2(dy, x) + PI) / (2 * PI) * n; b -= Floor(b); if (q < 2.4 * u) return Abs(d) < 1.6 * u ? iron : 0; if (Abs(d) > 1) return 0; return Abs(q - R * 0.42) < 0.8 || Abs(q - R * 0.96) < 0.8 ? steel2 : q > R * 0.42 && b < 0.66 ? cap2 != 0 && ((int)((Atan2(dy, x) + PI) / (2 * PI) * n) & 1) == 0 ? steel : cloth : 0; });
            for (int z = 0; z < U(18); z++) { int hh = U(3) + z * U(5) / U(18); g.Box(0, I(hubY) - hh, I(18 * u) + z, 1, I(hubY) + hh, I(18 * u) + z + 1, z > U(14) ? band : cap); }
            Rod(g, 0, 0, 0, 0, top, 0, Max(0.6, 0.7 * u), Max(0.6, 0.7 * u), iron); double cx = r0 + 13 * u; Lathe(g, cx, 0, new[] { 0, 9 * u, 9 * u, 9 * u }, light[0], Max(1.5, 1.6 * u), (y, t) => Abs(y - 2 * u) < 0.8 * u || Abs(y - 7 * u) < 0.8 * u ? iron : ((int)((t + 4) * 9 * u / 3) & 1) == 0 ? light[0] : wood[0]); Lathe(g, cx, 0, new[] { 6 * u, 7.6 * u, 7 * u, 7.6 * u }, g.C(0x4f8fb0)); Rod(g, 0, 9 * u, 0, cx - 5 * u, 9 * u, 0, Max(0.8, u), Max(0.8, u), iron); Rod(g, cx - 5 * u, 9 * u, 0, cx - 5 * u, 7 * u, 0, Max(0.8, u), Max(0.8, u), iron);
        }

        void Barn()
        {
            double r0 = 16 * u * w; int x0 = I(r0 * 0.7), x1 = x0 + U(34), d = U(11), h = U(14), t = U(2), bw = Max(2, U(3)); g.Box(x0, 0, -d, x1, U(3), d, stone); for (int x = x0; x < x1; x++) for (int z = -d; z < d; z++) if (x >= x1 - t || z < -d + t || z >= d - t) g.Box(x, U(3), z, x + 1, h, z + 1, ((x >= x1 - t ? z : x) + 4096) / bw % 2 == 0 ? wall : wall2);
            int n = d + U(3); for (int i = 0; i < n; i++) { int y = h + n - i - U(3); foreach (int s in new[] { -1, 1 }) { int z = s > 0 ? i : -i - 1; g.Box(x0, y - 1, z, x1 + U(3), y + Max(2, U(2)), z + 1, i / Max(2, U(3)) % 2 == 0 ? cap : cap2); if (i < d) g.Box(x1 - t, h, z, x1, y, z + 1, wall); } } g.Box(x0, h + n - U(3), -1, x1 + U(3) + 1, h + n - U(3) + Max(2, U(2)) + 1, 1, wood[1]);
            int m = (x0 + x1) / 2 + U(4); g.Box(m - U(6), 0, -d - 1, m + U(6), U(11), -d + t, wood[0]); g.Box(m - U(5), 0, -d - 1, m, U(10), -d + t, light[0]); g.Box(m + 1, 0, -d - 1, m + U(5) + 1, U(10), -d + t, light[0]); foreach (int s in new[] { 0, 1 }) { int a0 = s == 0 ? m - U(5) : m + 1; for (int i = 0; i < U(5); i++) g.Box(a0 + i, s == 0 ? i * 2 * U(5) / U(5) : (U(5) - i) * 2, -d - 1, a0 + i + 1, Min(U(10), (s == 0 ? i * 2 : (U(5) - i) * 2) + 2), -d, wood[1]); }
        }

        void Things()
        {
            double r0 = (kind == 2 ? 12 : 17) * u * w; byte sack = g.C(0xc4ad7c), sack2 = g.C(0xb19868), mill = g.C(0xa7a49b); double x = -r0 - 2 * u, z = -r0 * 0.55 - 5 * u; if (kind == 2) { x = -24 * u; z = 12 * u; }
            foreach (var (dx, dz, dy) in new[] { (0.0, 0.0, 0.0), (-5.6, 1.0, 0.0), (-2.6, 0.6, 5.0) }) { Lathe(g, x + dx * u, z + dz * u, Smooth(new[] { dy * u, 2.4 * u, (dy + 1.5) * u, 2.9 * u, (dy + 4.4) * u, 2.5 * u, (dy + 5.4) * u, 1.1 * u, (dy + 6.6) * u, 1.7 * u }, 4), dx == 0 ? sack : sack2); }
            double mx = r0 + (a.On("barn") ? -2 : 4) * u, mz = -r0 * 0.75 - 8 * u; Lathe(g, mx, mz, new[] { 0, 5.6 * u, 2.6 * u, 5.6 * u }, mill, 0, (y, t) => (int)((t + PI) * 6 / PI + 0.5) % 2 == 0 && y > 2.6 * u - 1.1 ? stone : mill); g.Fill(mx - 1.4 * u, 0, mz - 1.4 * u, mx + 1.4 * u, 3 * u, mz + 1.4 * u, (px, py, pz) => Sq(px - mx) + Sq(pz - mz) < Sq(1.3 * u) ? -1 : 0);
        }

        void Ground()
        {
            int b = a["base"]; if (b == 2) return; g.S.TryGetBounds(out _, out _, out int gz0, out _, out _, out int gz1); double r = (kind == 5 ? 26 : kind == 2 ? 40 : a.On("barn") ? 46 : 32) * u * Max(1, w), cx = a.On("barn") ? 12 * u : kind == 5 ? 7 * u : 0, cz = kind == 2 ? 8 * u : 0; int h = Max(3, U(b == 0 ? 6 : 3)); byte grass = g.C(0x728f42), grass2 = g.C(0x83a04c), soil = g.C(0x7b5737), path = g.C(0xb8a27a);
            g.Fill(cx - r * 1.1, -h, cz - r * 1.1, cx + r * 1.1, 0, cz + r * 1.1, (x, y, z) =>
            {
                double t = Atan2(z - cz, x - cx), q = Sqrt(Sq(x - cx) + Sq(z - cz)) / (r * (1 + 0.04 * Sin(t * 3 + 1) + 0.03 * Sin(t * 7)));
                if (b == 0) { if (q > 1 - 0.20 * Sq((y + h) / h)) return 0; if (y < -h + 1.1 * u + 1) return soil; return Abs(x + Sin(z * 0.09 / u) * 3 * u) < 3.4 * u && z < 0 ? path : Sin(x * 0.12 / u + Sin(z * 0.1 / u) * 2) + Sin(z * 0.14 / u) > 0.5 ? grass2 : grass; }
                if (q > 1) return 0; double ring = q * r / Max(3, 5 * u); int k = (int)ring; double s = (t + PI) / (2 * PI) * Max(6, (int)(k * 6.3)) + (k & 1) * 0.5; return y > -1 && u > 0.7 && (ring - k < 0.2 || s - Floor(s) < 0.12) ? stone : stone2;
            });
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
    // ---- carpentry ----
    /// <summary>Square beam w thick between two points; wood: colours for upright, along x, along z.</summary>
    static void Strut(Pen g, double x0, double y0, double z0, double x1, double y1, double z1, double w, byte[] wood, double flat = 1)
    {
        double dx = x1 - x0, dy = y1 - y0, dz = z1 - z0, l = Max(1e-6, Sqrt(dx * dx + dy * dy + dz * dz)), h = Sqrt(dx * dx + dz * dz), r = w / 2, rv = r * flat; dx /= l; dy /= l; dz /= l; h /= l;
        double hx = h < 1e-6 ? 1 : -dz / h, hz = h < 1e-6 ? 0 : dx / h, ux = dy * hz, uy = dz * hx - dx * hz, uz = -dy * hx, m = r * 1.5 + 1;
        byte c = Abs(dy) > 0.75 ? wood[0] : Abs(dx) >= Abs(dz) ? wood[1] : wood[2];
        g.Fill(Min(x0, x1) - m, Min(y0, y1) - m, Min(z0, z1) - m, Max(x0, x1) + m, Max(y0, y1) + m, Max(z0, z1) + m, (x, y, z) =>
        {
            x -= x0; y -= y0; z -= z0; double t = x * dx + y * dy + z * dz; if (t < 0 || t > l) return 0;
            return Abs(x * hx + z * hz) <= r && Abs(x * ux + y * uy + z * uz) <= rv ? c : 0;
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
    // ---- nothing hangs in the air by a hair ----
    /// <summary>Pieces which touch nothing (not even by an edge) and do not stand on the ground are drawn on down to the ground or up to their neighbour when it is at most far voxels away; what is further away hangs there on purpose, only crumbs of no more voxels than that are taken away.</summary>
    static void Join(GeneratedShape s, int far, int crumbs = 0)
    {
        int[] dx = { 1, -1, 0, 0, 0, 0 }, dy = { 0, 0, 1, -1, 0, 0 }, dz = { 0, 0, 0, 0, 1, -1 };
        for (int pass = 0; pass < 3; pass++)
        {
            int x0 = int.MaxValue, y0 = x0, z0 = x0, x1 = int.MinValue, y1 = x1, z1 = x1; long n = 0; s.Visit((x, y, z, c) => { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; if (z < z0) z0 = z; if (z > z1) z1 = z; n++; });
            if (n < 2 || n > 4000000) return; x0--; y0--; z0--; long W = x1 - x0 + 2, H = y1 - y0 + 2, D = z1 - z0 + 2; if (W * H * D > 50000000) return; int w = (int)W, wh = (int)(W * H);
            // the pieces, touching by an edge or a corner is enough
            var id = new ushort[W * H * D]; s.Visit((x, y, z, c) => id[x - x0 + (y - y0) * w + (z - z0) * wh] = ushort.MaxValue); var near = new List<int>(); for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) for (int c = -1; c <= 1; c++) if (a != 0 || b != 0 || c != 0) near.Add(a + b * w + c * wh);
            var all = new int[n]; int m = 0; var from = new List<int> { 0 }; var low = new List<int> { 0 }; var step = near.ToArray(); for (int i = 0; i < id.Length; i++) { if (id[i] != ushort.MaxValue) continue; if (from.Count > 60000) return; ushort k = (ushort)from.Count; int st = m, lo = int.MaxValue; id[i] = k; all[m++] = i; for (int j = st; j < m; j++) { int q = all[j]; lo = Min(lo, q / w % (int)H); foreach (int t in step) if (id[q + t] == ushort.MaxValue) { id[q + t] = k; all[m++] = q + t; } } from.Add(st); low.Add(lo + y0); }
            if (from.Count <= 2) return; int ground = y0 + 1 < -3 ? y0 + 1 : Max(y0 + 1, 0); bool changed = false; from.Add(m);
            for (int k = 1; k < from.Count - 1; k++)
            {
                if (low[k] <= ground) continue; int best = far + 1; int X(int q) => q % w; int Y(int q) => q / w % (int)H; int Z(int q) => q / wh; ushort At(int x, int y, int z) => x < 0 || y < 0 || z < 0 || x >= w || y >= H || z >= D ? (ushort)0 : id[x + y * w + z * wh];
                // a hair above the ground: down
                int drop = low[k] - ground; if (drop <= Min(far, 2)) { for (int j = from[k]; j < from[k + 1]; j++) if (Y(all[j]) + y0 == low[k]) for (int t = 1; t <= drop; t++) s.Set(X(all[j]) + x0, low[k] - t, Z(all[j]) + z0, s.Get(X(all[j]) + x0, low[k], Z(all[j]) + z0)); changed = true; continue; }
                // straight on, wherever the neighbour is nearest
                for (int go = 0; go < 2; go++) { for (int j = from[k]; j < from[k + 1]; j++) { int q = all[j], x = X(q), y = Y(q), z = Z(q); for (int d = 0; d < 6; d++) for (int r = 1; r <= best + go; r++) { ushort o = At(x + dx[d] * r, y + dy[d] * r, z + dz[d] * r); if (o == 0) continue; if (o != k && r > 1) { if (go == 0) best = r - 1; else if (r - 1 == best) { byte c = s.Get(x + x0, y + y0, z + z0); for (int t = 1; t < r; t++) s.Set(x + dx[d] * t + x0, y + dy[d] * t + y0, z + dz[d] * t + z0, c); changed = true; } } break; } } if (best > far) break; }
                if (best <= far) continue;
                // or aslant from the nearest place
                int R = far + 1; if ((long)(from[k + 1] - from[k]) * (2 * R + 1) * (2 * R + 1) * (2 * R + 1) > 40000000) continue; int bd = R + 1, bq = 0, ba = 0, bb = 0, bc = 0; for (int j = from[k]; j < from[k + 1]; j++) { int q = all[j], x = X(q), y = Y(q), z = Z(q); for (int a = -R; a <= R; a++) for (int b = -R; b <= R; b++) for (int c = -R; c <= R; c++) { int e = Max(Abs(a), Max(Abs(b), Abs(c))); if (e >= bd) continue; ushort o = At(x + a, y + b, z + c); if (o != 0 && o != k) { bd = e; bq = q; ba = a; bb = b; bc = c; } } }
                if (bd <= R) { byte c = s.Get(X(bq) + x0, Y(bq) + y0, Z(bq) + z0); for (int t = 1; t < bd; t++) s.Set(X(bq) + x0 + (int)Round(ba * t / (double)bd), Y(bq) + y0 + (int)Round(bb * t / (double)bd), Z(bq) + z0 + (int)Round(bc * t / (double)bd), c); changed = true; }
                else if (from[k + 1] - from[k] <= crumbs) for (int j = from[k]; j < from[k + 1]; j++) s.Set(X(all[j]) + x0, Y(all[j]) + y0, Z(all[j]) + z0, 0);
            }
            if (!changed) return;
        }
    }
}
