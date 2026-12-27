using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ClockGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 36, 12, 16, 20, 12, 12, 32, 40, 44, 16, 12, 12, 16 };
    public string Name => "Clock";
    public string DisplayName => Lang.L("Clocks", "Часы");
    public string Description => Lang.L(
        "Grandfather, mantel, cuckoo, wall and alarm clocks, a street clock on a post, a tower face, an astronomical clock, gears, a pocket watch, an hourglass and a sundial. Set any time; in the hourglass the minutes tell how much sand has run down. Height is in voxels, 16 per block.",
        "Напольные, каминные, с кукушкой, настенные, будильник, уличные на столбе, башенный циферблат, астрономические, шестерёнки, карманные, песочные и солнечные. Время любое, в песочных минуты — сколько песка пересыпалось. Высота в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Longcase|Grandfather clock|Напольные с маятником", "Mantel|Mantel clock|Каминные", "Cuckoo|Cuckoo clock|С кукушкой", "Wall|Wall clock with a pendulum|Настенные с маятником", "Carriage|Table clock with a handle|Настольные с ручкой", "Alarm|Alarm clock|Будильник", "Tower|Tower face|Башенный циферблат",
        "Astronomical|Astronomical clock|Астрономические", "Street|Street clock on a post|Уличные на столбе", "Gears|Gears, steampunk|Шестерёнки, стимпанк", "Pocket|Pocket watch|Карманные", "Hourglass|Hourglass|Песочные", "Sundial|Sundial|Солнечные" };
    static readonly string[] Woods = { "Auto|Auto|Авто", "Oak|Oak|Дуб", "Walnut|Walnut|Орех", "Mahogany|Mahogany|Красное дерево", "Black|Black|Чёрное", "White|White paint|Белая краска", "Green|Green paint|Зелёная краска", "Stone|Grey stone|Серый камень", "Marble|White marble|Белый мрамор", "Sand|Sandstone|Песчаник" };
    static readonly int[] WoodRgb = { 0, 0x98693d, 0x5d3b27, 0x6e2f22, 0x2e2a2a, 0xdedacf, 0x44604a, 0x8b8983, 0xdcd9d0, 0xc0a176 };
    static readonly string[] Metals = { "Gold|Gold|Золото", "Silver|Silver|Серебро", "Bronze|Bronze|Бронза", "Copper|Copper|Медь", "Iron|Black iron|Чёрное железо" };
    static readonly int[] MetalRgb = { 0xd3a743, 0xbfc3c8, 0x94703c, 0xb8693d, 0x3b3d41 };
    static readonly string[] Faces = { "White|White|Белый", "Cream|Cream|Кремовый", "Black|Black|Чёрный", "Blue|Blue|Синий", "Lit|Lit from inside|Светится" };
    static readonly int[] FaceRgb = { 0xf4f2ea, 0xecdfbd, 0x2c2c30, 0x2b4a86, 0xffe9a8 };
    static readonly string[] Marks = { "Roman|Roman|Римские", "Arabic|12, 3, 6, 9|12, 3, 6, 9", "Ticks|Strokes|Штрихи" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Slider("height", "Height, voxels (0: as in life)", "Высота, вокс. (0: как в жизни)", 0, 0, 320), Slider("hour", "Hours", "Часы", 10, 0, 23), Slider("minute", "Minutes", "Минуты", 10, 0, 59), Menu("wood", "Case", "Корпус", Woods), Menu("metal", "Metal", "Металл", Metals), Menu("face", "Face", "Циферблат", Faces), Menu("marks", "Numerals", "Цифры", Marks),
        Slider("swing", "Pendulum", "Маятник", 0, -10, 10), Check("decor", "Carving and finials", "Резьба и украшения", true) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Maker(new Args(p, Parameters)).Build();

    sealed class Maker
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind; readonly double u; readonly byte body, light, dark, metal, metal2, face, ink, glass, black; readonly bool decor; readonly double hourTurn, minuteTurn;
        public Maker(Args a)
        {
            this.a = a; kind = a["kind"]; double[] unit = { 80, 40, 72, 72, 44, 40, 64, 88, 112, 64, 64, 56, 56 }; u = a.Life("height", kind == 6 || kind == 7 || kind == 9 ? 16 : 8, LifeSize) / unit[kind]; int w = a["wood"]; if (w == 0) w = new[] { 3, 2, 1, 2, 2, 6, 7, 9, 6, 2, 2, 2, 7 }[kind]; int rgb = WoodRgb[w]; body = g.C(rgb); light = g.C(Tint(rgb, 1.18)); dark = g.C(Tint(rgb, 0.78)); int m = MetalRgb[a["metal"]]; metal = g.C(m); metal2 = g.C(Tint(m, 0.80));
            int f = a["face"]; face = g.C(FaceRgb[f]); ink = g.C(f == 2 || f == 3 ? 0xe6dcc0 : 0x29272a); glass = g.C(0x9fbcc4); black = g.C(0x232326); decor = a.On("decor"); minuteTurn = a["minute"] / 60.0 * 2 * PI; hourTurn = (a["hour"] % 12 + a["minute"] / 60.0) / 12 * 2 * PI;
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));
        // box in units, x mirrored round zero when x0 = -x1
        void B(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void Sym(double w, double y0, double z0, double y1, double z1, byte c) { int x = Max(1, I(w * u)), y = I(y0 * u), z = I(z0 * u); g.Box(-x, y, z, x, Max(y + 1, I(y1 * u)), Max(z + 1, I(z1 * u)), c); }
        void Turned(double x, double z, double y0, double y1, double r, byte c, byte c2) => Lathe(g, x * u, z * u, new[] { y0 * u, r * u * 1.3 + 0.3, (y0 + 1.4) * u, r * u * 1.3 + 0.3, (y0 + 1.4) * u, r * u, (y1 - 1.4) * u, r * u * 0.9, (y1 - 1.4) * u, r * u * 1.3 + 0.3, y1 * u, r * u * 1.3 + 0.3 }, c, 0, (y, t) => y < (y0 + 1.4) * u || y > (y1 - 1.4) * u ? c2 : c);
        void Knob(double x, double y, double z, double r, byte c) { Ball(g, x * u, (y + r) * u, z * u, Max(0.9, r * u), Max(0.9, r * u), Max(0.9, r * u), c); Rod(g, x * u, (y + r * 1.8) * u, z * u, x * u, (y + r * 3.2) * u, z * u, Max(0.6, r * u * 0.35), 0.5, c); }

        // ---- face: centre, plane of the front, radius in voxels ----
        static readonly string[] Three = { "###,#.#,#.#,#.#,###", ".#.,##.,.#.,.#.,###", "###,..#,###,#..,###", "###,..#,###,..#,###", "#.#,#.#,###,..#,..#", "###,#..,###,..#,###", "###,#..,###,#.#,###", "###,..#,.#.,.#.,.#.", "###,#.#,###,#.#,###", "###,#.#,###,..#,###" };
        static readonly string[] Romans = { "XII", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI" };
        void Word(double cx, double cy, int z, string s, byte c, int size)
        {
            int w = 0; foreach (char ch in s) w += (ch == 'I' ? 1 : 3) + 1; w = (w - 1) * size; double left = cx + w / 2.0; int y0 = I(cy + 2.5 * size), at = 0;
            foreach (char ch in s) { string[] rows = ch == 'I' ? new[] { "#", "#", "#", "#", "#" } : ch == 'V' ? new[] { "#.#", "#.#", "#.#", "#.#", ".#." } : ch == 'X' ? new[] { "#.#", "#.#", ".#.", "#.#", "#.#" } : Three[ch - '0'].Split(','); int cw = rows[0].Length; for (int r = 0; r < 5 * size; r++) for (int q = 0; q < cw * size; q++) if (rows[r / size][q / size] == '#') g.Set(I(left) - 1 - at - q, y0 - 1 - r, z, c); at += (cw + 1) * size; }
        }
        void Hand(double cx, double cy, int z, double turn, double len, double w, byte c, bool heart)
        {
            double dx = -Sin(turn), dy = Cos(turn); g.Fill(cx - len - 2, cy - len - 2, z, cx + len + 2, cy + len + 2, z + 1, (x, y, _) => { double al = (x - cx) * dx + (y - cy) * dy, s = Abs(-(x - cx) * dy + (y - cy) * dx); if (al < -len * 0.18 || al > len) return 0; double e = al > len * 0.72 ? w * (len - al) / (len * 0.28) + 0.45 : w * 0.8; if (heart && al > len * 0.50 && al < len * 0.86) e = Max(e, w * 1.7 * Sin((al - len * 0.50) / (len * 0.36) * PI)); return s <= Max(0.55, e) ? c : 0; });
        }
        void Dial(double cx, double cy, int z, double r, byte rim, double rimWide = 1, bool back = true)
        {
            double rw = Max(1, rimWide); g.Fill(cx - r - rw, cy - r - rw, z - 1, cx + r + rw, cy + r + rw, z + 1, (x, y, zz) => { double q = Sqrt(Sq(x - cx) + Sq(y - cy)); return q <= r ? zz > z ? back ? face : 0 : -1 : q <= r + rw ? rim : 0; });
            int m = a["marks"]; if (m == 0 && r < 21) m = 2; if (m == 1 && r < 8.5) m = 2; int size = Max(1, I(r / (m == 0 ? 26.0 : 15.0)));
            if (r >= 15) g.Fill(cx - r, cy - r, z, cx + r, cy + r, z + 1, (x, y, _) => { double q = Sqrt(Sq(x - cx) + Sq(y - cy)); if (q > r - 1.2 * size || q < r - 2.4 * size) return 0; double t = Atan2(x - cx, y - cy) / (2 * PI) * 60; return Abs(t - Round(t)) * 2 * PI * q / 60 < 0.55 ? ink : 0; });
            for (int i = 0; i < 12; i++)
            {
                double t = i * PI / 6, sx = -Sin(t), sy = Cos(t); if (m == 0) { double q = r - 2.8 * size - 4.2 * size; Word(cx + sx * q, cy + sy * q, z, Romans[i], ink, size); continue; } if (m == 1 && i % 3 == 0) { double q = r - 4.4 * size - (r >= 15 ? 1.5 * size : 0); Word(cx + sx * q, cy + sy * q, z, i == 0 ? "12" : i.ToString(), ink, size); continue; }
                double l = i % 3 == 0 ? 0.24 : 0.15, w = Max(0.55, r * (i % 3 == 0 ? 0.055 : 0.035)); g.Fill(cx - r, cy - r, z, cx + r, cy + r, z + 1, (x, y, _) => { double al = (x - cx) * sx + (y - cy) * sy, s = Abs((x - cx) * sy - (y - cy) * sx); double end = r >= 15 ? r - 3 * size : r * 0.94; return al < end && al > end - Max(1.2, l * r) && s < w ? ink : 0; });
            }
            byte hc = a["face"] == 2 || a["face"] == 3 ? metal : black; Hand(cx, cy, z - 1, hourTurn, r * 0.54, Max(0.7, r * 0.065), hc, r > 11); Hand(cx, cy, z - 1, minuteTurn, r * 0.84, Max(0.6, r * 0.045), hc, false); Rod(g, cx, cy, z - 1.5, cx, cy, z, Max(0.8, r * 0.09), Max(0.8, r * 0.09), metal, true);
        }
        void Pendulum(double cx, double top, double len, double z, double r) { double t = a["swing"] / 10.0 * 0.34, x = cx + Sin(t) * len, y = top - Cos(t) * len; Rod(g, cx, top, z, x, y, z, Max(0.6, 0.55 * u), Max(0.6, 0.55 * u), metal2, true); Rod(g, x, y, z - Max(0.8, 0.7 * u), x, y, z + Max(0.8, 0.7 * u), r, r, metal, true); Rod(g, x, y, z - Max(1.4, 1.2 * u), x, y, z, r * 0.45, r * 0.45, metal2, true); }

        // Small clocks are drawn by hand: how high the drawing is, up to which height it is used, its width and depth, the face (x, y, z, size) and the parts.
        static readonly string[] Little = {
            "17 28 6 4 1 10 0 4|0 0 0 6 3 4 3;1 3 0 4 6 4 1;2 4 0 2 4 1 k;2 4 0 2 1 1 5;0 9 0 6 6 4 1;0 15 0 6 1 4 3;2 16 1 2 1 2 5", null,
            "16 26 12 6 4 6 1 4|2 5 2 8 8 4 1;1 4 2 10 1 4 3;j0 11 1 12 6 5 3;j1 11 2 10 5 4 1;5 11 1 2 3 1 k;5 11 0 2 1 1 y;5 12 0 2 1 1 b;1 5 1 1 3 1 em;0 11 0 2 1 2 em;5 16 1 2 1 1 r;3 2 3 1 2 1 Ym;3 0 3 1 2 1 Nm;6 2 3 1 2 1 Y;5 1 2 2 2 1 Y",
            "20 30 8 4 2 11 0 4|0 3 1 8 14 3 1;0 16 0 8 1 4 3;1 17 1 6 1 3 1;3 18 1 2 1 2 1;3 19 1 2 1 2 5;0 17 1 1 1 1 5m;1 2 1 6 1 3 3;2 1 1 4 1 2 1;3 0 1 2 1 2 5;1 4 1 6 6 1 k;3 6 1 1 4 1 6;3 4 0 2 2 1 5",
            "12 20 8 6 2 4 0 4|0 0 0 8 1 6 5;0 9 0 8 1 6 5;1 1 1 6 8 4 c;0 1 0 1 8 1 5q;1 1 1 6 2 1 k;3 2 1 2 1 1 5;1 10 2 6 1 2 6;2 11 2 1 1 2 5m;2 12 2 4 1 2 5",
            "12 20 10 5 2 3 0 6|z1 2 1 8 8 3 1;1 0 1 2 2 2 5m;0 9 1 4 1 3 5m;d0 10 1 4 1 3 5m;4 10 1 2 2 1 k;4 9 2 2 1 1 k;4 4 4 2 3 1 6",
            null, null,
            "20 34 6 4 1 13 0 4|1 0 0 4 1 4 3;2 1 1 2 11 2 1;1 8 1 4 1 2 5;0 12 0 6 6 4 1;1 18 0 4 1 4 3;2 19 1 2 1 2 5", null,
            "15 24 10 3 1 1 0 8|z0 0 1 10 10 2 5;3 10 1 4 1 1 6;4 10 1 2 1 1 5;r3 11 1 4 4 1 5",
            "12 20 8 8 0 0 0 0|0 0 0 8 1 8 1;1 1 1 6 1 6 3;0 11 0 8 1 8 1;1 10 1 6 1 6 3;0 1 0 1 10 1 1q;i1 2 1 6 2 6 y;i2 4 2 4 1 4 c;3 4 3 2 3 2 y;i2 7 2 4 1 4 c;i1 8 1 6 2 6 c;i2 7 2 4 2 4 y;1 8 1 6 2 1 c;1 2 1 6 1 1 y" };
        bool Small()
        {
            if (kind >= Little.Length || Little[kind] == null) return false; var s = Little[kind].Split('|'); var n = Array.ConvertAll(s[0].Split(' '), int.Parse); int H = a.Life("height", 8, LifeSize); if (H > n[1]) return false;
            var h = new Hand(g, H / (double)n[0]).Set3('1', '2', '3', WoodRgb[a["wood"] > 0 ? a["wood"] : new[] { 3, 2, 1, 2, 2, 6, 7, 9, 6, 2, 2, 2, 7 }[kind]]).Set3('5', '7', '6', MetalRgb[a["metal"]]).Set('4', FaceRgb[a["face"]]).Set('8', a["face"] == 2 || a["face"] == 3 ? MetalRgb[a["metal"]] : 0x232326);
            h.Draw(n[2], n[3], s[1]); if (n[7] > 0) h.At(-(n[2] / 2), 0, -(n[3] / 2)).Dial(n[4], n[5], n[6], n[7], '5', '4', '8', a["hour"], a["minute"]); return true;
        }

        public GeneratedShape Build()
        {
            if (Small()) return g.S;
            GeneratorTools.CheckVoxelBudget((long)(Pow(a.Life("height", 8, LifeSize), 3) * 0.02)); switch (kind) { case 0: Longcase(); break; case 1: Mantel(); break; case 2: Cuckoo(); break; case 3: OnWall(); break; case 4: Carriage(); break; case 5: Alarm(); break; case 6: Tower(); break; case 7: Orloj(); break; case 8: Street(); break; case 9: Gears(); break; case 10: Pocket(); break; case 11: Hourglass(); break; default: Sundial(); break; }
            Crumbs(g.S, 4); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }

        // front at z = 0, back at +z; height 80
        void Longcase()
        {
            Sym(12, 0, 0, 4, 12, dark); Sym(11, 4, 1, 18, 12, body); Panel(7.5, 6.5, 15.5, 1); Sym(11.6, 18, 0.4, 19.4, 12, light); Sym(10, 19.4, 1.2, 21, 12, dark); Sym(8, 21, 2.4, 50, 12, body); Sym(9.4, 50, 1.4, 51.6, 12, dark); Sym(11.4, 51.6, 0, 53.2, 12, light);
            // door with the pendulum behind glass
            B(-5, 24, 2.4, 5, 47, 10, 0); B(-5, 24, 10, 5, 47, 11, dark); for (double x = -5; x < 5; x += 0.25) { double q = Abs(x + 0.12) / 5; B(x, 47 - 2.6 * q * q * 1.0, 2.4, x + 0.25, 47, 4, body); } Frame(5, 24, 47, 1.4, metal2); Pendulum(0, 47 * u, 17 * u, 6.5 * u, 2.7 * u); foreach (int s in new[] { -1, 1 }) { double y0 = s < 0 ? 33 : 38; Rod(g, s * 3.4 * u, 47 * u, 7.6 * u, s * 3.4 * u, y0 * u, 7.6 * u, 0.6, 0.6, metal2, true); Rod(g, s * 3.4 * u, y0 * u, 7.6 * u, s * 3.4 * u, (y0 - 6) * u, 7.6 * u, Max(0.9, 1.15 * u), Max(0.9, 1.15 * u), metal, true); }
            // hood
            Sym(9.6, 53.2, 1.4, 71, 12, body); double r = 7.4 * u, cy = 62.4 * u; B(-8.2, 54.4, 0.9, 8.2, 70.4, 1.4, dark); Dial(0, cy, I(1.4 * u) - 1, r, metal); if (decor) foreach (int sx in new[] { -1, 1 }) foreach (int sy in new[] { -1, 1 }) B(sx * 7 - 0.8, 62.4 + sy * 6.6 - 0.8, 0.4, sx * 7 + 0.8, 62.4 + sy * 6.6 + 0.8, 1, metal);
            foreach (int s in new[] { -1, 1 }) Turned(s * 9.8, 1.4, 53.2, 71, 0.95, light, metal); Sym(11.4, 71, 0, 72.4, 12, light); Sym(12, 72.4, -0.6, 73.4, 12, dark);
            if (decor) { for (double x = 0; x < 11.4; x += 0.2) { double q = x / 11.4, top = 73.4 + (q < 0.22 ? 0 : 1.4 + 5.2 * Pow(1 - (q - 0.22) / 0.78, 0.75)), low = 73.4; foreach (int s in new[] { -1, 1 }) if (top > low) { B(s > 0 ? x : -x - 0.2, low, 0, s > 0 ? x + 0.2 : -x, top - 0.9, 2.4, body); B(s > 0 ? x : -x - 0.2, top - 1.1, -0.6, s > 0 ? x + 0.2 : -x, top, 2.8, light); } } foreach (int s in new[] { -1, 1 }) { Rod(g, s * 2.9 * u, 79.2 * u, -0.7 * u, s * 2.9 * u, 79.2 * u, 2.8 * u, Max(1, 1.5 * u), Max(1, 1.5 * u), metal, true); Knob(s * 10.6, 74.6, 1.4, 1.1, metal); } B(-1.2, 73.4, 0, 1.2, 75, 2.4, body); Knob(0, 75, 1.2, 1.4, metal); Sym(9, 73.4, 2.4, 74.6, 12, body); } else Sym(10, 73.4, 1, 80, 12, body);
        }
        void Panel(double w, double y0, double y1, double z) { Sym(w, y0, z, y1, z + 0.8, dark); Sym(w - 1.4, y0 + 1.4, z, y1 - 1.4, z + 0.8, light); }
        void Frame(double w, double y0, double y1, double z, byte c) { double t = Max(1 / u, 0.8); Sym(w + t, y0 - t, z, y0, z + 1.2, c); Sym(w + t, y1, z, y1 + t, z + 1.2, c); foreach (int s in new[] { -1, 1 }) B(s > 0 ? w : -w - t, y0 - t, z, s > 0 ? w + t : -w, y1 + t, z + 1.2, c); }

        // tambour: dial in a hump
        void Mantel()
        {
            Sym(36, 0, 0, 3, 15, dark); Sym(34.6, 3, 0.8, 5, 14.2, light); double r = 13 * u, cy = 21 * u; g.Fill(-33 * u, 5 * u, 1.6 * u, 33 * u, 40 * u, 13.4 * u, (x, y, z) => { double ax = Abs(x) / u, yy = y / u; double top = ax < 15.5 ? 21 + Sqrt(Max(0, 17.0 * 17.0 - ax * ax)) : 0; double side = ax < 33 ? 8 + 16 * Pow(Max(0, 1 - (ax - 13) / 20), 2.1) + (ax < 13 ? 20 : 0) : 0; double e = Max(top, ax >= 13 ? side : 0); if (yy > e) return 0; return z < 2.6 * u && (e - yy < 1.5) ? light : body; });
            Dial(0, cy, I(1.6 * u) - 1, r, metal, 1.6 * u); if (decor) { foreach (int s in new[] { -1, 1 }) { g.Fill(s * 24 * u - 7 * u, 5 * u, 0.8 * u, s * 24 * u + 7 * u, 12 * u, 2 * u, (x, y, z) => { double q = Abs(Sqrt(Sq((x - s * 23 * u) / (6 * u)) + Sq((y - 8.4 * u) / (2.6 * u))) - 0.8); return q < 0.2 ? metal : 0; }); } } foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { 2.4, 12.6 }) Ball(g, s * 32 * u, -1.0 * u, z * u, 2 * u, 1.5 * u, 2 * u, metal);
        }

        // chalet with a bird
        void Cuckoo()
        {
            double z1 = 12; Sym(12, 20, 2, 46, z1, body); g.Fill(-12 * u, 46 * u, 2 * u, 12 * u, 59 * u, z1 * u, (x, y, z) => Abs(x) < (59 * u - y) * 0.95 ? body : 0); for (double y = 21; y < 46; y += 4.2) Sym(12, y, 1.9, y + 0.5, 2.3, dark);
            // roof with shingles and carved edge
            int n = I(19 * u); for (int i = 0; i < n; i++) { double x = i / u, yy = 62.5 - x * 1.02; int th = Max(2, U(2.2)), y = I(yy * u); byte c = i / Max(2, U(2.6)) % 2 == 0 ? dark : g.C(Tint(WoodRgb[a["wood"] == 0 ? 1 : a["wood"]], 0.62)); foreach (int s in new[] { 0, 1 }) { int px = s == 0 ? i : -i - 1; g.Box(px, y - th, I(-1.6 * u), px + 1, y + 1, I(13.4 * u), c); if (decor) { int drop = (int)(Abs(Sin(i * PI / Max(3, 3.4 * u))) * U(1.8)); g.Box(px, y - th - drop - 1, I(-1.6 * u), px + 1, y - th, I(-1.6 * u) + Max(1, U(0.8)), light); } } }
            double r = 7.6 * u; Dial(0, 32 * u, I(2 * u) - 1, r, light, 1.4 * u);
            // door with the bird
            B(-3, 47, 1.4, 3, 53.4, 5, black); foreach (int s in new[] { -1, 1 }) B(s > 0 ? 3 : -5.4, 47, -0.4, s > 0 ? 5.4 : -3, 53.4, 0.5 + 0.9, light); Rod(g, 0, 48 * u, 3 * u, 0, 48 * u, -3.4 * u, Max(0.8, 0.8 * u), Max(0.8, 0.8 * u), dark, true); byte bird = g.C(0x7e5a3a), chest = g.C(0xe6d3ad), beak = g.C(0xe0962e); Ball(g, 0, 50.0 * u, -2.6 * u, 1.9 * u, 1.9 * u, 2.7 * u, bird); Ball(g, 0, 49.4 * u, -3.2 * u, 1.5 * u, 1.4 * u, 2.3 * u, chest); Ball(g, 0, 52.2 * u, -4.2 * u, 1.5 * u, 1.5 * u, 1.5 * u, bird); Rod(g, 0, 52.0 * u, -5.4 * u, 0, 51.8 * u, -7.0 * u, Max(0.7, 0.7 * u), 0.5, beak); foreach (int s in new[] { -1, 1 }) g.Set(s > 0 ? I(1.0 * u) : -I(1.0 * u) - 1, I(52.5 * u), I(-5.4 * u), black);
            if (decor)
            {
                byte leaf = g.C(0x5f7f3d), leaf2 = g.C(0x47632f), berry = g.C(0xb8322c); void Vine(double x0, double y0, double dir, double len) { for (int i = 0; i < 5; i++) { double t = dir + (i - 2) * 0.55, l = len * (1 - Abs(i - 2) * 0.13); g.Fill((x0 - l) * u, (y0 - l) * u, 0.4 * u, (x0 + l) * u, (y0 + l) * u, 2 * u, (x, y, z) => { double dx = x / u - x0, dy = y / u - y0, al = (dx * Cos(t) + dy * Sin(t)) / l, s = Abs(-dx * Sin(t) + dy * Cos(t)); return al > 0 && al < 1 && s < l * 0.23 * Sin(PI * Pow(al, 0.8)) + 0.25 / u ? s < 0.35 ? leaf2 : leaf : 0; }); } Ball(g, x0 * u, y0 * u, 0.6 * u, Max(1, 1.1 * u), Max(1, 1.1 * u), Max(1, 0.9 * u), berry); }
                Vine(-9.4, 43, 2.3, 6); Vine(9.4, 43, 0.84, 6); Vine(-9.4, 22, -2.4, 6); Vine(9.4, 22, -0.74, 6); Vine(0, 61, PI / 2, 6.4); Vine(0, 21.6, -PI / 2, 6.4);
            }
            // chains with cones, pendulum with a leaf
            foreach (int s in new[] { -1, 1 }) { double y0 = s < 0 ? 5 : 11; for (int y = I(y0 * u); y < I(20 * u); y++) g.Set(I(s * 7.4 * u) + (y / Max(1, U(1)) % 2 == 0 ? 0 : -1), y, I(7 * u), metal2); for (int y = I(y0 * u); y < I(20 * u); y++) g.Set(I(s * 7.4 * u), y, I(7 * u), metal2); Lathe(g, s * 7.4 * u, 7 * u, Smooth(new[] { (y0 - 5.6) * u, 0.7 * u, (y0 - 3.6) * u, 2.0 * u, (y0 - 1.6) * u, 1.8 * u, (y0 + 0.4) * u, 0.7 * u }), g.C(0x54402f), 0, (y, t) => ((int)(y / Max(1, 0.9 * u)) + (int)Floor(t * 5 / PI + 20) & 1) == 0 ? g.C(0x54402f) : g.C(0x6e553c)); }
            double tt = a["swing"] / 10.0 * 0.34, bx = Sin(tt) * 14, by = 20 - Cos(tt) * 14; Rod(g, 0, 20 * u, 5 * u, bx * u, by * u, 5 * u, Max(0.6, 0.6 * u), Max(0.6, 0.6 * u), dark, true); Rod(g, bx * u, by * u, 4.4 * u, bx * u, by * u, 5.8 * u, 2.7 * u, 2.7 * u, light, true); Rod(g, bx * u, by * u, 3.8 * u, bx * u, by * u, 5 * u, 1.5 * u, 1.5 * u, metal, true);
        }

        void OnWall()
        {
            double d = 8; Sym(10, 14, 1, 58, d, body); B(-7.4, 17, 1, 7.4, 55, d - 1.4, 0); B(-7.4, 17, d - 1.4, 7.4, 55, d, dark); Frame(7.4, 17, 55, 0.4, light); Sym(11.6, 58, -0.6, 60, d, light); Sym(12.6, 60, -1.4, 61.4, d, dark); Sym(11.6, 11.6, -0.6, 14, d, light); double r = 8 * u; Dial(0, 45.4 * u, I(1.6 * u) - 1, r, metal, 1.2 * u); g.Fill(-r, 45.4 * u - r, 1.6 * u + 1, r, 45.4 * u + r, (d - 1) * u, (x, y, z) => x * x + Sq(y - 45.4 * u) < Sq(r * 0.6) ? dark : 0); Pendulum(0, 42 * u, 19 * u, 4 * u, 3.4 * u);
            foreach (int s in new[] { -1, 1 }) { Turned(s * 9.2, 0.6, 14, 58, 0.95, light, metal); if (decor) { Knob(s * 10.6, 61.4, 1.6, 1.2, metal); Lathe(g, s * 9.2 * u, 1.6 * u, Smooth(new[] { 6.4 * u, 0.5 * u, 8.4 * u, 1.7 * u, 10 * u, 0.9 * u, 11.6 * u, 1.6 * u }), dark); } }
            if (decor) { for (double x = 0; x < 9.6; x += 0.2) { double top = 61.4 + 8.4 * Pow(1 - x / 9.6, 0.62) * (0.82 + 0.18 * Cos(x * 1.6)); foreach (int s in new[] { 0, 1 }) { B(s == 0 ? x : -x - 0.2, 61.4, 0.4, s == 0 ? x + 0.2 : -x, top, 2.6, body); B(s == 0 ? x : -x - 0.2, top - 1, -0.2, s == 0 ? x + 0.2 : -x, top, 2.8, light); } } Rod(g, 0, 65.0 * u, -0.6 * u, 0, 65.0 * u, 1.6 * u, 2.0 * u, 2.0 * u, metal, true); Knob(0, 69.4, 1.4, 1.2, metal); g.Fill(-9 * u, 1.6 * u, 1.4 * u, 9 * u, 11.6 * u, d * u, (x, y, z) => { double q = (11.6 - y / u) / 10, e = 9 * Sqrt(Max(0, 1 - q * q)) * (0.88 + 0.12 * Cos(q * 9)); return Abs(x) / u < e ? body : 0; }); Knob(0, 0.2, 4.6, 1.3, metal); }
        }
        void Carriage()
        {
            Sym(12, 0, 0, 2, 17, metal2); Sym(11, 2, 1, 4, 16, metal); Sym(11, 29, 1, 31, 16, metal); Sym(12, 31, 0, 33, 17, metal2); foreach (int x in new[] { -1, 1 }) foreach (double z in new[] { 2.4, 14.6 }) Turned(x * 9.6, z, 4, 29, 1.05, metal, metal2); Sym(8.4, 4, 2.6, 29, 3.4, face); B(-8.6, 4, 3.4, 8.6, 29, 14, body); foreach (int s in new[] { -1, 1 }) B(s > 0 ? 8.6 : -9.2, 5, 4.4, s > 0 ? 9.2 : -8.6, 28, 12.6, glass); Dial(0, 18.4 * u, I(2.6 * u) - 1, 7.6 * u, metal); if (decor) foreach (int s in new[] { -1, 1 }) foreach (double y in new[] { 7.0, 27 }) B(s * 6.4 - 0.9, y - 0.9, 1.8, s * 6.4 + 0.9, y + 0.9, 2.7, metal); B(-4, 5.4, 1.9, 4, 8.6, 2.7, metal2);
            Lathe(g, 0, 8.5 * u, Smooth(new[] { 33 * u, 7 * u, 34.6 * u, 5.4 * u, 36 * u, 2.4 * u }), metal); foreach (int s in new[] { -1, 1 }) Ball(g, s * 7.6 * u, 34 * u, 8.5 * u, 1.3 * u, 1.3 * u, 1.3 * u, metal2); for (double t = 0; t < PI; t += 0.06) Rod(g, Cos(t) * 7.6 * u, (34 + Sin(t) * 9) * u, 8.5 * u, Cos(t + 0.06) * 7.6 * u, (34 + Sin(t + 0.06) * 9) * u, 8.5 * u, Max(0.9, 0.95 * u), Max(0.9, 0.95 * u), metal2);
        }
        void Alarm()
        {
            double cy = 17, r = 13; Rod(g, 0, cy * u, 1 * u, 0, cy * u, 11 * u, r * u, r * u, body, true); Rod(g, 0, cy * u, 0, 0, cy * u, 1.4 * u, (r + 0.8) * u, (r + 0.8) * u, metal, true); Rod(g, 0, cy * u, 10.6 * u, 0, cy * u, 12 * u, (r + 0.4) * u, (r + 0.4) * u, metal, true); Dial(0, cy * u, 0, (r - 1.4) * u, metal, 1.2 * u); foreach (int s in new[] { -1, 1 })
            {
                Rod(g, s * 7.6 * u, 7 * u, 6 * u, s * 11.4 * u, 0.8 * u, 4 * u, Max(1, 1.3 * u), Max(1, 1.1 * u), metal2); Ball(g, s * 11.6 * u, 0.9 * u, 3.9 * u, 1.7 * u, 1.4 * u, 1.7 * u, metal2); double bx = s * 8.4, by = 31.5; double nx = s * 0.45, ny = 0.89; Rod(g, s * 5.4 * u, 26 * u, 6 * u, (bx + nx * 5) * u, (by + ny * 5) * u, 6 * u, Max(0.9, 1.1 * u), Max(0.9, 1.1 * u), metal2);
                g.Fill((bx - 7) * u, (by - 6) * u, 0, (bx + 7) * u, (by + 7) * u, 12.4 * u, (x, y, z) => { double dx = x / u - bx, dy = y / u - by, dz = z / u - 6, al = dx * nx + dy * ny, q = Sqrt(dx * dx + dy * dy + dz * dz); return q < 6 && al > 0 && (q > 4.6 || al > 4.4) || al > -1 && al <= 0.0 + 0.9 && q < 6.6 && q > 5.2 ? al < 0.9 ? metal2 : metal : 0; }); Ball(g, (bx + nx * 6.4) * u, (by + ny * 6.4) * u, 6 * u, 1.2 * u, 1.2 * u, 1.2 * u, metal2);
            }
            Rod(g, 0, 29 * u, 6 * u, 0, 36 * u, 6 * u, Max(0.7, 0.7 * u), Max(0.7, 0.7 * u), metal2); Ball(g, 0, 36.4 * u, 6 * u, 1.9 * u, 1.5 * u, 1.5 * u, black);
        }

        void Tower()
        {
            int s = I(32 * u), d = Max(4, U(7)); double r = 26 * u, cy = s; int row = Max(4, U(6)); byte j = g.C(Tint(WoodRgb[a["wood"] == 0 ? 7 : a["wood"]], 0.66)); g.Box(-s, 0, 1, s, 2 * s, d, body); for (int x = -s; x < s; x++) for (int y = 0; y < 2 * s; y++) { int k = y / row; if (y % row == 0 || (x + 4096 + (k & 1) * row) % (row * 2) == 0) g.Set(x, y, 1, j); }
            int e = Max(2, U(3)); foreach (int q in new[] { 0, 1 }) { g.Box(-s, q == 0 ? 0 : 2 * s - e, 0, s, q == 0 ? e : 2 * s, d, light); g.Box(q == 0 ? -s : s - e, 0, 0, q == 0 ? -s + e : s, 2 * s, d, light); } g.Fill(-r - 5 * u, cy - r - 5 * u, 0, r + 5 * u, cy + r + 5 * u, 2, (x, y, z) => { double q = Sqrt(x * x + Sq(y - cy)); return q < r + 4 * u && q > r ? q > r + 2.6 * u ? dark : light : 0; }); Dial(0, cy, 1, r, metal, Max(1, 1.4 * u)); if (decor) foreach (int x in new[] { -1, 1 }) foreach (int y in new[] { -1, 1 }) { double cx = x * 25.4 * u, c2 = cy + y * 25.4 * u; g.Fill(cx - 4 * u, c2 - 4 * u, 0, cx + 4 * u, c2 + 4 * u, 1, (px, py, z) => { double q = Sqrt(Sq(px - cx) + Sq(py - c2)) / u, t = Atan2(py - c2, px - cx); return q < 1.2 ? metal : q < 2.7 + 1.0 * Cos(4 * t) ? light : 0; }); }
        }

        // after the clock of Prague: a plate with the sky, a ring of the zodiac, the sun and the moon on the hands
        void Orloj()
        {
            double cy = 44 * u, r = 25 * u; int d = I(10 * u); byte blue = g.C(0x2f5c9e), sky = g.C(0x7fb2d8), dawn = g.C(0xd9803c), night = g.C(0x1f2440), gold = metal, red = g.C(0xa8322a), ground = g.C(0x4f7d6c); Sym(31, 0, 0, 5, 12, dark); Sym(29.6, 5, 1, 7.4, 11, light); Sym(28, 7.4, 2, 73, 10, body); g.Fill(-28 * u, 73 * u, 2 * u, 28 * u, 88 * u, 10 * u, (x, y, z) => Abs(x) / u < 28 * Pow(Max(0, 1 - (y / u - 73) / 15), 0.62) ? body : 0);
            foreach (int s in new[] { -1, 1 }) { Turned(s * 28.6, 2.4, 7.4, 74, 1.9, light, metal); if (decor) Lathe(g, s * 28.6 * u, 2.4 * u, new[] { 74 * u, 2.6 * u, 76 * u, 2.6 * u, 76 * u, 1.9 * u, 86 * u, 0.6 }, dark); } int f = I(2 * u) - 1;
            double zx = 0, zy = cy + 6.4 * u, zr = 13.4 * u; double day = (a["hour"] + a["minute"] / 60.0) / 24 * 2 * PI + PI; g.Fill(-r - 4 * u, cy - r - 4 * u, f - 1, r + 4 * u, cy + r + 4 * u, f + 1, (x, y, z) =>
            {
                double q = Sqrt(x * x + Sq(y - cy)); if (q > r + 3 * u) return 0; bool front = z < f; if (q > r) return q > r + 1.6 * u || q < r + 0.8 ? gold : dark; if (front) return -1; double t = Atan2(-x, y - cy); if (q > r * 0.80) { double n = t / (2 * PI) * 24, m = Abs(n - Round(n)) * 2 * PI * q / 24; return q < r * 0.80 + 1 ? gold : m < Max(0.6, 0.5 * u) && q > r * 0.86 && q < r * 0.96 ? gold : ((int)Round(n) + 48) % 6 == 0 && m < 1.6 * u && q > r * 0.86 && q < r * 0.96 ? gold : night; }
                double e = Sqrt(x * x + Sq(y - cy - r * 0.62)); if (e < r * 0.70) return e > r * 0.70 - 1 ? gold : blue; if (e < r * 0.95) return e > r * 0.95 - 1 ? gold : sky; if (e < r * 1.10) return dawn; return night;
            });
            g.Fill(zx - zr, zy - zr, f - 1, zx + zr, zy + zr, f, (x, y, z) => { double q = Sqrt(Sq(x - zx) + Sq(y - zy)); if (q > zr || q < zr * 0.70) return 0; double t = Atan2(-x + zx, y - zy) / (2 * PI) * 12; return q > zr - 1 || q < zr * 0.70 + 1 ? gold : Abs(t - Round(t)) * 2 * PI * q / 12 < 0.6 ? gold : ((int)Floor(t) + 24) % 2 == 0 ? night : red; }); Rod(g, 0, cy, f - 1, 0, cy, f + 1, 3.2 * u, 3.2 * u, ground, true);
            Hand(0, cy, f - 2, day, r * 0.95, Max(0.7, 0.7 * u), gold, false); Rod(g, -Sin(day) * r * 0.62, cy + Cos(day) * r * 0.62, f - 3 * Max(1, 0.6 * u), -Sin(day) * r * 0.62, cy + Cos(day) * r * 0.62, f - 1, 3 * u, 3 * u, g.C(0xf3c93f), true); for (int i = 0; i < 8; i++) { double t = i * PI / 4, cx = -Sin(day) * r * 0.62, c2 = cy + Cos(day) * r * 0.62; Rod(g, cx, c2, f - 1.5, cx + Cos(t) * 4.8 * u, c2 + Sin(t) * 4.8 * u, f - 1.5, Max(0.6, 0.6 * u), 0.5, gold); }
            double mt = day + 2.2; Hand(0, cy, f - 2, mt, r * 0.70, Max(0.6, 0.55 * u), metal2, false); double mxx = -Sin(mt) * r * 0.60, my = cy + Cos(mt) * r * 0.60; g.Fill(mxx - 2.6 * u, my - 2.6 * u, f - 3, mxx + 2.6 * u, my + 2.6 * u, f - 1, (x, y, z) => Sq(x - mxx) + Sq(y - my) < Sq(2.5 * u) ? x < mxx ? g.C(0xd9dde2) : night : 0); Rod(g, 0, cy, f - 3, 0, cy, f, Max(1, 1.2 * u), Max(1, 1.2 * u), gold, true);
            // calendar strip below and windows with figures above
            Sym(20, 9.6, 1, 14.4, 2.4, dark); for (int i = 0; i < 9; i++) { double x = (i - 4) * 4.3; B(x - 1.5, 10.6, 0.6, x + 1.5, 13.4, 1.4, i % 2 == 0 ? gold : red); } foreach (int s in new[] { -1, 1 }) { double cx = s * 8; g.Fill((cx - 4) * u, 74 * u, 0, (cx + 4) * u, 82.0 * u, 4 * u, (x, y, z) => { double dx = Abs(x / u - cx), yy = y / u - 74.4; bool inn = dx < 2.6 && (yy < 4.4 || dx * dx + Sq(yy - 4.4) < 6.8) && yy > 0, outt = dx < 3.7 && (yy < 4.4 || dx * dx + Sq(yy - 4.4) < 13.7) && yy > -0.4; return inn ? z > 2.8 * u ? night : -1 : outt && z > 1.2 * u ? light : 0; }); byte robe = g.C(s < 0 ? 0x8c2f2a : 0x2f5f8c); Lathe(g, cx * u, 2.2 * u, new[] { 74.4 * u, 1.5 * u, 78 * u, 0.9 * u }, robe); Ball(g, cx * u, 78.8 * u, 2.2 * u, 0.95 * u, 1.05 * u, 0.95 * u, g.C(0xe3b48f)); } if (decor) Knob(0, 87, 5, 1.6, metal);
        }

        void Street()
        {
            Lathe(g, 0, 0, Smooth(new[] { 0, 9 * u, 3 * u, 9 * u, 3.4 * u, 7 * u, 10 * u, 6 * u, 14 * u, 3.4 * u, 16 * u, 4.4 * u }, 4), body, 0, (y, t) => y > 4 * u && y < 10 * u && Abs(Sin(t * 4)) > 0.55 ? dark : body); Lathe(g, 0, 0, new[] { 16 * u, 2.6 * u, 66 * u, 1.9 * u }, body, 0, (y, t) => Abs(Sin(t * 4)) > 0.7 ? dark : body); foreach (double y in new[] { 17.0, 40, 64 }) Lathe(g, 0, 0, new[] { y * u, 3.6 * u, (y + 1.2) * u, 4.2 * u, (y + 2.4) * u, 3.4 * u }, metal);
            double cy = 84, r = 14, d = 5; foreach (int s in new[] { -1, 1 }) { for (double t = 0; t < 4.6; t += 0.1) { double q = 6.4 - t * 1.0; Rod(g, s * (7.6 + Cos(t + 2.6) * q) * u, (66 + Sin(t + 2.6) * q) * u, 0, s * (7.6 + Cos(t + 2.7) * (q - 0.1)) * u, (66 + Sin(t + 2.7) * (q - 0.1)) * u, 0, Max(0.8, 0.8 * u), Max(0.8, 0.8 * u), body); } }
            Rod(g, 0, cy * u, -d * u, 0, cy * u, d * u, (r + 2) * u, (r + 2) * u, body, true); Rod(g, 0, cy * u, -(d + 1) * u, 0, cy * u, (d + 1) * u, (r + 1.2) * u, (r + 1.2) * u, metal, true); Dial(0, cy * u, -I((d + 1) * u), r * u, metal, 1.2 * u); Back();
            if (decor) { Lathe(g, 0, 0, Smooth(new[] { (cy + r + 1) * u, 4.4 * u, (cy + r + 3.4) * u, 3.4 * u, (cy + r + 5) * u, 1.4 * u, (cy + r + 7) * u, 2.2 * u, (cy + r + 9) * u, 0.8 * u }), metal); foreach (int s in new[] { -1, 1 }) for (double t = 0; t < 4.4; t += 0.1) { double q = 4.4 - t * 0.8; Rod(g, s * (8.6 - Cos(t) * q) * u, (cy + r + 3 + Sin(t) * q * 0.8) * u, 0, s * (8.6 - Cos(t + 0.1) * (q - 0.08)) * u, (cy + r + 3 + Sin(t + 0.1) * (q - 0.08) * 0.8) * u, 0, Max(0.7, 0.65 * u), Max(0.7, 0.65 * u), body); } }
        }
        // the same face on the other side
        void Back() { var keep = new Maker(a); keep.Dial(0, 84 * u, -I(6 * u), 14 * u, keep.metal, 1.2 * u); var s = keep.g.S; if (!s.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; var p = g.At(0, 0, 0, 2); for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++) { byte c = keep.g.Get(x, y, z); if (c != 0) p.Set(x, y, z, c); } }
       

        void Gear(double cx, double cy, double z0, double z1, double r, int n, byte c, byte hub, double turn, int spokes)
        {
            double th = Max(1.2, r * 0.14); g.Fill(cx - r - th, cy - r - th, z0, cx + r + th, cy + r + th, z1, (x, y, z) => { double dx = x - cx, dy = y - cy, q = Sqrt(dx * dx + dy * dy), t = Atan2(dy, dx) + turn; double s = t / (2 * PI) * n; s -= Floor(s); if (q > r) return q < r + th && s > 0.27 && s < 0.73 ? c : 0; if (q < Max(1.2, r * 0.22)) return hub; if (q > r * 0.70) return c; double v = t / (2 * PI) * spokes; v -= Round(v); return Abs(v) * 2 * PI * q / spokes < Max(0.7, r * 0.09) ? c : 0; }); Rod(g, cx, cy, z0 - Max(1, 0.8 * u), cx, cy, z1, Max(0.8, r * 0.10), Max(0.8, r * 0.10), black, true);
        }
        void Gears()
        {
            double cy = 34, d = 3; byte cu = g.C(0xb86f42), br = g.C(0xc39a48), st = g.C(0x8c9196), dk = g.C(0x4d4a48); g.Fill(-31 * u, (cy - 31) * u, 8 * u, 31 * u, (cy + 31) * u, 10.4 * u, (x, y, z) => { double q = Sqrt(x * x + Sq(y - cy * u)) / u, t = Atan2(y - cy * u, x); return q < 30.5 && q > 27 || q < 28 && q > 4 && Abs(Sin(t * 1.5 + 0.8)) < 0.075 * 12 / q || q <= 5 ? body : 0; });
            Gear(0, cy * u, 5.4 * u, 7.6 * u, 15 * u, 28, br, dk, 0.1, 5); Gear(-17.4 * u, (cy + 12) * u, 4.4 * u, 6.4 * u, 7.6 * u, 14, cu, dk, 0.2, 4); Gear(18.4 * u, (cy + 8) * u, 6 * u, 8 * u, 8.4 * u, 16, st, dk, 0, 5); Gear(13.6 * u, (cy - 16) * u, 4 * u, 6 * u, 9 * u, 16, cu, br, 0.4, 6); Gear(-13.4 * u, (cy - 15.4) * u, 6 * u, 8 * u, 8.6 * u, 16, st, br, 0.1, 5); Gear(-22 * u, (cy - 3) * u, 5 * u, 7 * u, 5 * u, 10, br, dk, 0.3, 3); Gear(3 * u, (cy + 21) * u, 4 * u, 6 * u, 5.4 * u, 11, cu, dk, 0.1, 3);
            // ring with the hours over the gears
            double r = 25 * u; int z0 = I(1.6 * u); g.Fill(-31 * u, (cy - 31) * u, z0, 31 * u, (cy + 31) * u, z0 + Max(2, U(2)), (x, y, z) => { double q = Sqrt(x * x + Sq(y - cy * u)); return q < 30.6 * u && q > 21.6 * u ? q > 29 * u || q < 23 * u ? metal : face : 0; }); foreach (int i in new[] { 0, 1, 2, 3 }) { double t = i * PI / 2 + PI / 4; Rod(g, Cos(t) * 29 * u, (cy + Sin(t) * 29) * u, z0, Cos(t) * 29 * u, (cy + Sin(t) * 29) * u, 9 * u, 1.4 * u, 1.4 * u, metal2, true); }
            for (int i = 0; i < 12; i++) { double t = i * PI / 6, q = 26 * u; if (a["marks"] == 0 && u >= 1) Word(-Sin(t) * q, cy * u + Cos(t) * q, z0 - 1 + 1, Romans[i], ink, Max(1, I(u * 0.8))); else g.Fill(-31 * u, (cy - 31) * u, z0, 31 * u, (cy + 31) * u, z0 + 1, (x, y, z) => { double al = x * -Sin(t) + (y - cy * u) * Cos(t), s = Abs(x * Cos(t) + (y - cy * u) * Sin(t)); return al > 24 * u && al < 28 * u && s < (i % 3 == 0 ? 1.1 : 0.6) * u ? ink : 0; }); }
            Hand(0, cy * u, z0 - 1, hourTurn, 15 * u, Max(0.8, 1.2 * u), black, true); Hand(0, cy * u, z0 - 1, minuteTurn, 22 * u, Max(0.7, 0.95 * u), black, false); Rod(g, 0, cy * u, z0 - 1.5, 0, cy * u, 9 * u, 2 * u, 2 * u, metal, true);
            Sym(18, 0, 2, 3, 13, dark); Sym(16, 3, 3, 4.6, 12, metal2); if (decor) foreach (int s in new[] { -1, 1 }) { Rod(g, s * 22 * u, 1.5 * u, 8 * u, s * 28 * u, 1.5 * u, 8 * u, 1.6 * u, 1.6 * u, cu, true); Rod(g, s * 17 * u, 1.5 * u, 8 * u, s * 22 * u, 1.5 * u, 8 * u, 1.6 * u, 1.6 * u, cu, true); Rod(g, s * 28 * u, 0.6 * u, 8 * u, s * 28 * u, 14 * u, 8 * u, 1.6 * u, 1.6 * u, cu, true); Rod(g, s * 28 * u, 7 * u, 8 * u, s * 28 * u, 9 * u, 8 * u, 2.4 * u, 2.4 * u, br, true); Rod(g, s * 28 * u, 14 * u, 8 * u, s * 25.4 * u, 18 * u, 8.6 * u, 1.6 * u, 1.6 * u, cu); }
        }
        void Pocket()
        {
            double cy = 21, r = 19, d = 7; Rod(g, 0, cy * u, 1 * u, 0, cy * u, (d - 1) * u, r * u, r * u, metal, true); Rod(g, 0, cy * u, 0, 0, cy * u, d * u, (r - 1.4) * u, (r - 1.4) * u, metal, true); Dial(0, cy * u, 0, (r - 3.4) * u, metal2, 1.4 * u);
            // small seconds, crown, bow and a chain
            double sy = (cy - 8.6) * u; if (u > 0.8) g.Fill(-4 * u, sy - 4 * u, 0, 4 * u, sy + 4 * u, 1, (x, y, z) => { double q = Sqrt(x * x + Sq(y - sy)); return q < 3.4 * u && q > 3.4 * u - 1 ? metal2 : q < 3.4 * u - 1 && Abs(x) < 0.6 && y > sy ? ink : 0; }); Rod(g, 0, (cy + r - 0.5) * u, d / 2 * u, 0, (cy + r + 3) * u, d / 2 * u, 1.7 * u, 1.7 * u, metal2, true); Rod(g, 0, (cy + r + 3) * u, d / 2 * u, 0, (cy + r + 6) * u, d / 2 * u, 2.6 * u, 2.6 * u, metal, true); g.Fill(-6 * u, (cy + r + 1) * u, (d / 2 - 1) * u, 6 * u, (cy + r + 13) * u, (d / 2 + 1) * u, (x, y, z) => { double q = Sqrt(Sq(x / u) + Sq(y / u - cy - r - 7)); return Abs(q - 4.9) < Max(0.75 / u, 0.85) ? metal2 : 0; });
            double px = 0, py = cy + r + 12; for (int i = 0; i < 9; i++) { double t = i * 0.40, x = 2.6 * Sin(t * 1.4) * (1 + i * 0.1), y = py + i * 2.8 * 0.72; bool flat = i % 2 == 0; g.Fill((x - 2.4) * u, (y - 2) * u, (d / 2 - 2) * u, (x + 2.4) * u, (y + 2.4) * u, (d / 2 + 2) * u, (qx, qy, qz) => { double dx = qx / u - x, dy = qy / u - y, dz = qz / u - d / 2; double q = flat ? Sqrt(dx * dx + dy * dy * 0.6) : Sqrt(dz * dz + dy * dy * 0.6), o = flat ? dz : dx; return Abs(q - 1.25) < Max(0.62 / u, 0.55) && Abs(o) < Max(0.6 / u, 0.55) ? metal : 0; }); }
            if (decor) { double lx = r * 2 + 2.6; Rod(g, lx * u, cy * u, 2 * u, lx * u, cy * u, 4 * u, r * u, r * u, metal, true); Rod(g, lx * u, cy * u, 1.2 * u, lx * u, cy * u, 3 * u, (r - 2) * u, (r - 2) * u, metal2, true); g.Fill((lx - 13) * u, (cy - 13) * u, 0.4 * u, (lx + 13) * u, (cy + 13) * u, 1.4 * u + 0.6, (x, y, z) => { double dx = x / u - lx, dy = y / u - cy, q = Sqrt(dx * dx + dy * dy), t = Atan2(dy, dx); return q < 11 * (0.78 + 0.22 * Cos(8 * t)) && q > 3 || q < 2 ? metal : 0; }); B(r - 0.6, cy - 3, 2, r + 4.2, cy + 3, 4.4, metal2); }
        }
        void Hourglass()
        {
            byte sand = g.C(0xe0bd74), sand2 = g.C(0xcfa75c); foreach (double y in new[] { 0.0, 51 }) { Lathe(g, 0, 0, new[] { y * u, 14.4 * u, (y + 1.6) * u, 15.4 * u, (y + 3.4) * u, 15.4 * u, (y + 5) * u, 14.4 * u }, body, 0, (yy, t) => Abs(yy - (y + 2.5) * u) < 0.6 * u ? metal : body); } double[] prof = Smooth(new[] { 5 * u, 7 * u, 8 * u, 10.4 * u, 14 * u, 10.8 * u, 21 * u, 7.4 * u, 27 * u, 1.7 * u, 29 * u, 1.7 * u, 35 * u, 7.4 * u, 42 * u, 10.8 * u, 48 * u, 10.4 * u, 51 * u, 7 * u }, 6);
            double left = Max(0.04, Min(0.96, 1 - a["minute"] / 60.0)), th = Max(1.0, 0.9 * u); g.Fill(-12 * u, 5 * u, -12 * u, 12 * u, 51 * u, 12 * u, (x, y, z) => { double q = Sqrt(x * x + z * z), r = Radius(prof, y), yy = y / u; if (q > r) return 0; bool shell = q > r - th || q > Min(Radius(prof, y - 1), Radius(prof, y + 1)) - 1; if (yy < 28) { double h = 9 + 14 * (1 - left) - q / u * 0.55; if (yy < h) return yy > h - 1.4 ? sand2 : sand; if (q < 0.75) return sand; } else { double h = 29 + 17 * left - (10 - q / u) * 0.30; if (yy < h) return yy > h - 1.4 ? sand2 : sand; } return shell ? glass : 0; });
            foreach (int i in new[] { 0, 1, 2, 3 }) { double t = i * PI / 2 + PI / 4, x = Cos(t) * 12.8, z = Sin(t) * 12.8; Lathe(g, x * u, z * u, Smooth(new[] { 5 * u, 1.5 * u, 10 * u, 1.0 * u, 18 * u, 1.5 * u, 28 * u, 0.9 * u, 38 * u, 1.5 * u, 46 * u, 1.0 * u, 51 * u, 1.5 * u }), light, 0, (y, q) => Abs(y - 28 * u) < 1.2 * u ? metal : light); } if (decor) foreach (int i in new[] { 0, 1, 2, 3 }) { double t = i * PI / 2 + PI / 4; Ball(g, Cos(t) * 12.4 * u, -1.0 * u, Sin(t) * 12.4 * u, 1.9 * u, 1.5 * u, 1.9 * u, metal); }
        }
        void Sundial()
        {
            Sym(13, 0, -13, 3, 13, dark); Sym(11, 3, -11, 6, 11, body); Lathe(g, 0, 0, Smooth(new[] { 6 * u, 7.4 * u, 8 * u, 7.4 * u, 10 * u, 4.2 * u, 17 * u, 6.8 * u, 24 * u, 4.6 * u, 34 * u, 3.6 * u, 36 * u, 5.4 * u, 38 * u, 8 * u }, 6), body, 0, (y, t) => y > 11 * u && y < 33 * u && Abs(Sin(t * 5)) > 0.75 ? light : body); double y0 = 38 * u, r = 17 * u; Lathe(g, 0, 0, new[] { y0, r * 0.94, y0 + 1.4 * u, r, y0 + 3.6 * u, r }, light); int top = I(y0 + 3.6 * u);
            double Deg(double x, double z) => Atan2(-x, z); g.Fill(-r, top - 1, -r, r, top, r, (x, y, z) => { double q = Sqrt(x * x + z * z) / r, t = Deg(x, z) / (2 * PI) * 24; if (q > 0.96) return 0; if (q > 0.90 || q > 0.60 && q < 0.66) return metal2; if (q > 0.66 && Abs(t) < 8.2 && Abs(t - Round(t)) * 2 * PI * q * r / 24 < Max(0.6, 0.55 * u)) return black; return q < 0.60 && q > 0.12 && Abs(Sin(Atan2(z, x) * 4)) < 0.30 * (1 - q) ? metal : 0; });
            // the plate that casts the shadow, and the shadow of the hour
            int w = Max(1, U(0.9)); for (int z = -I(r * 0.55); z < I(r * 0.62); z++) { double q = (z + r * 0.55) / (r * 1.17); g.Box(-w / 2, top, z, -w / 2 + w, top + Max(1, I(q * 15 * u)), z + 1, metal); } double hh = Max(6, Min(18, a["hour"] + a["minute"] / 60.0)), st = (hh - 12) / 24 * 2 * PI; byte shade = g.C(Tint(WoodRgb[a["wood"] == 0 ? 7 : a["wood"]], 0.55)); g.Fill(-r, top - 1, -r, r, top, r, (x, y, z) => { double al = -x * Sin(st) + z * Cos(st), s = Abs(x * Cos(st) + z * Sin(st)); return al > 0 && al < r * 0.86 && s < Max(0.7, 1.0 * u) ? shade : 0; });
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
    // ---- things built by hand, voxel by voxel ----
    /// <summary>
    /// A thing as a person builds it in life size: 16 voxels are a metre, a table is 16 high, the player 32. Draw() takes a list of parts "x y z w h d c" with ";"
    /// between them: the corner (low, front) and the size in voxels, then a letter of the colour (0 cuts out). Before x may stand the shape: o ball, d dome, b bowl,
    /// i upright bar, x and z bars lying along these axes, c cone, n and u bars that get narrow above or below, a and j gables with the ridge along x or z,
    /// s a slope that rises to the back, r, e and f rings seen from the front, the side and above, l a line to the point w h d,
    /// g paints every second of 12 gores (seen from above) of what is already there.
    /// After the colour: m the same on the other side, k the same at the back, q in all four corners, p only paints what is already there,
    /// and ">x,y,z*n": n times, each moved by x, y, z.
    /// "!x y z deep face rows" is a picture of letters, see Picture(). "{a~b~c}" takes one of them by the variant, the colour * is any bright one,
    /// a part that starts with + is left out when bare is set.
    /// </summary>
    sealed class Hand
    {
        public readonly Pen g; public readonly double u;
        readonly Dictionary<char, byte> ink;
        /// <summary>How much wider everything is drawn than it is written.</summary>
        public double wide = 1;
        /// <summary>What the variant picks, and whether the loose things (parts with +) are left out.</summary>
        public int seed = 1; public bool bare;
        // wood, stone, metal, cloth: the common colours; digits and other signs are given by the generator
        const string Letters = "wWlkKgGsShHrRoOyYeEtTbBcCvVpPfFnNaAzZ";
        static readonly int[] Rgb = { 0x9a6a3f, 0x5f3d26, 0xc99a62, 0x26262a, 0x484a50, 0x8d9096, 0xc3c6ca, 0xaab1b9, 0x6d747d, 0xf2efe8, 0xe6d7b4, 0xb5342e, 0x7d221f, 0xdb7a2b, 0xb06a43, 0xe9c03f, 0xcf9f35,
            0x5c9440, 0x35602f, 0x2f8f8c, 0x1e5a5c, 0x2f62a8, 0x24365f, 0xa9d3df, 0x6fa9c4, 0x7a4b9a, 0x4a2d63, 0xe59aa8, 0xc25576, 0xe7b994, 0xb98261, 0x7a5232, 0x4a3020, 0x94b85a, 0x6f8238, 0xffe9a0, 0xffb347 };
        public Hand(Pen g, double u = 1) { this.g = g; this.u = u; ink = new Dictionary<char, byte>(); }
        Hand(Hand h, Pen p) { g = p; u = h.u; wide = h.wide; ink = h.ink; seed = h.seed; bare = h.bare; }
        public Hand(Hand h, double u) { g = h.g; this.u = u; ink = h.ink; seed = h.seed; bare = h.bare; }
        /// <summary>The same hand at another place (in voxels of life size), turned like a pen.</summary>
        public Hand At(double x, double y, double z, int turn = 0, bool flip = false) => new Hand(this, g.At(I(x * u * wide), I(y * u), I(z * u), turn, flip));
        public Hand Set(char c, int rgb) { ink[c] = g.C(rgb); return this; }
        /// <summary>A colour with its light and dark shades: Set3('1', '2', '3', rgb).</summary>
        public Hand Set3(char c, char light, char dark, int rgb) => Set(c, rgb).Set(light, Tint(rgb, 1.17)).Set(dark, Tint(rgb, 0.76));
        public byte C(char c)
        {
            if (c == '0' || c == '.') return 0;
            if (!ink.TryGetValue(c, out byte b)) { int i = Letters.IndexOf(c); ink[c] = b = g.C(i < 0 ? 0xff00ff : Rgb[i]); }
            return b;
        }
        static int I(double v) => (int)Floor(v + 0.5);
        static double N(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        /// <summary>The thing is w wide and d deep; its middle stands at the zero of the pen (with corner: its corner does).</summary>
        public void Draw(double w, double d, string parts, bool corner = false)
        {
            double v = u * wide; int W = I(w * v), D = I(d * u), ox = corner ? 0 : -(W / 2), oz = corner ? 0 : -(D / 2), lot = 0;
            for (int e; (e = parts.IndexOf('}')) > 0;)
            {
                int b = parts.LastIndexOf('{', e); var some = parts.Substring(b + 1, e - b - 1).Split('~');
                parts = parts.Substring(0, b) + some[(int)(Dice(lot++, 11) * some.Length)] + parts.Substring(e + 1);
            }
            // a part that empties what is under the ground: nothing of this thing is drawn there (a floor under it stays whole)
            int least = g.Least[0]; foreach (string s in parts.Split(';')) { var q = s.Trim().Split(' '); if (q.Length == 7 && q[6][0] == '0' && s.Trim()[0] != '!' && N(q[1]) < 0 && N(q[1]) + N(q[4]) <= 0) g.Least[0] = Max(least, g.Level); }
            foreach (string s in parts.Split(';'))
            {
                string t = s.Trim(); lot++; if (t.Length == 0) continue;
                if (t[0] == '+') { if (bare) continue; t = t.Substring(1); }
                char shape = t[0] == '!' || char.IsLetter(t[0]) ? t[0] : ' '; if (shape != ' ') t = t.Substring(1);
                var q = t.Split(' '); double x = N(q[0]), y = N(q[1]), z = N(q[2]);
                if (shape == '!') { Picture(x, y, z, N(q[3]), q[5], (int)N(q[4]), ox, oz); continue; }
                double a = N(q[3]), b = N(q[4]), c = N(q[5]), dx = 0, dy = 0, dz = 0; int times = 1, more = q[6].IndexOf('>'); string mark = more < 0 ? q[6] : q[6].Substring(0, more);
                if (more > 0) { var r = q[6].Substring(more + 1).Split('*'); var p = r[0].Split(','); dx = N(p[0]); dy = N(p[1]); dz = N(p[2]); times = (int)N(r[1]); }
                bool m = mark.IndexOf('m', 1) > 0 || mark.IndexOf('q', 1) > 0, back = mark.IndexOf('k', 1) > 0 || mark.IndexOf('q', 1) > 0, paint = shape == 'g' || mark.IndexOf('p', 1) > 0;
                for (int n = 0; n < times; n++, x += dx, y += dy, z += dz)
                {
                    byte k = mark[0] == '*' ? C(Bright[(int)(Dice(lot * 31 + n, 7) * Bright.Length)]) : C(mark[0]);
                    for (int i = 0; i < (m ? 2 : 1); i++) for (int j = 0; j < (back ? 2 : 1); j++)
                        {
                            if (shape == 'l') { Bar(x, y, z, a + n * dx, b + n * dy, c + n * dz, k, i > 0, j > 0, W, D, ox, oz); continue; }
                            int x0 = I(x * v), y0 = I(y * u), z0 = I(z * u), x1 = Max(x0 + 1, I((x + a) * v)), y1 = Max(y0 + 1, I((y + b) * u)), z1 = Max(z0 + 1, I((z + c) * u));
                            if (i > 0) { int e = W - x1; x1 = W - x0; x0 = e; }
                            if (j > 0) { int e = D - z1; z1 = D - z0; z0 = e; }
                            Part(shape, x0 + ox, y0, z0 + oz, x1 + ox, y1, z1 + oz, k, paint);
                        }
                }
            }
            g.Least[0] = least;
        }
        const string Bright = "rRoOyYeEtTbBvVpPhH";
        double Dice(int i, int salt) { uint n = (uint)(i * 374761393 + seed * 668265263 + salt * 2147483629); n = (n ^ n >> 13) * 1274126177u; n ^= n >> 16; n *= 2246822519u; n ^= n >> 13; return (n & 0xffffff) / 16777216.0; }
        void Bar(double x, double y, double z, double a, double b, double c, byte k, bool m, bool back, int W, int D, int ox, int oz)
        {
            double X(double v) => (m ? W - (v + 0.5) * u * wide : (v + 0.5) * u * wide) + ox; double Z(double v) => (back ? D - (v + 0.5) * u : (v + 0.5) * u) + oz;
            Rod(g, X(x), (y + 0.5) * u, Z(z), X(a), (b + 0.5) * u, Z(c), 0.5 * u, 0.5 * u, k);
        }
        void Part(char shape, int x0, int y0, int z0, int x1, int y1, int z1, byte c, bool paint)
        {
            if (shape == ' ' && !paint) { g.Box(x0, y0, z0, x1, y1, z1, c); return; }
            double cx = (x0 + x1) / 2.0, cy = (y0 + y1) / 2.0, cz = (z0 + z1) / 2.0, rx = (x1 - x0) / 2.0, ry = (y1 - y0) / 2.0, rz = (z1 - z0) / 2.0, h = y1 - y0, wall = Max(1, u) + 0.01;
            int put = c == 0 ? -1 : c;
            bool Round2(double p, double q, double r, double s) => r > 0 && s > 0 && Sq(p / r) + Sq(q / s) <= 1;
            bool Ring(double p, double q, double r, double s) => Round2(p, q, r, s) && !Round2(p, q, r - wall, s - wall);
            g.Fill(x0, y0, z0, x1, y1, z1, (x, y, z) =>
            {
                double p = x - cx, q = y - cy, r = z - cz, t = (y - y0) / h; bool on;
                switch (shape)
                {
                    case 'o': on = Sq(p / rx) + Sq(q / ry) + Sq(r / rz) <= 1; break;
                    case 'd': on = Sq(p / rx) + Sq((y - y0) / h) + Sq(r / rz) <= 1; break;
                    case 'b': on = Sq(p / rx) + Sq((y1 - y) / h) + Sq(r / rz) <= 1; break;
                    case 'i': on = Round2(p, r, rx, rz); break;
                    case 'x': on = Round2(q, r, ry, rz); break;
                    case 'z': on = Round2(p, q, rx, ry); break;
                    case 'c': on = Round2(p, r, Max(0.75, rx * (1 - t)), Max(0.75, rz * (1 - t))); break;
                    case 'n': on = Round2(p, r, Max(0.75, rx * (1 - 0.4 * t)), Max(0.75, rz * (1 - 0.4 * t))); break;
                    case 'u': on = Round2(p, r, Max(0.75, rx * (0.6 + 0.4 * t)), Max(0.75, rz * (0.6 + 0.4 * t))); break;
                    case 'a': on = Abs(r) <= Max(0.5 + (z1 - z0 & 1) * 0.5, rz * (1 - t) + 0.25); break;
                    case 'j': on = Abs(p) <= Max(0.5 + (x1 - x0 & 1) * 0.5, rx * (1 - t) + 0.25); break;
                    case 's': on = (z - z0) / (z1 - z0) >= t - 0.5 / h; break;
                    case 'r': on = Ring(p, q, rx, ry); break;
                    case 'e': on = Ring(r, q, rz, ry); break;
                    case 'f': on = Ring(p, r, rx, rz); break;
                    case 'g': on = ((int)Floor(Atan2(p, -r) / PI * 6 + 12.5) & 1) == 0; break;
                    default: on = true; break;
                }
                return on && (!paint || g.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) != 0) ? put : 0;
            });
        }
        /// <summary>
        /// A picture of letters, rows from the top with "/" between them, "." is empty. face 0: seen from the front (the first letter is on the left of the
        /// viewer), 1: lying, the last row in front, 2: seen from the side, the first letter in front. x, y, z – its low corner, deep – how thick it is.
        /// Bigger sizes get smooth slants instead of big squares.
        /// </summary>
        public void Picture(double x, double y, double z, double deep, string rows, int face = 0, int dx = 0, int dz = 0)
        {
            var r = rows.Split('/'); int h = r.Length, w = 0; foreach (var s in r) w = Max(w, s.Length);
            var m = new char[w, h]; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) m[i, h - 1 - j] = i < r[j].Length ? r[j][i] : '.';
            int k = 1; if (u > 1.3) for (; k < 8 && k < u; k *= 2) m = Twice(m);
            int W = Max(1, I(w * u)), H = Max(1, I(h * u)), T = Max(1, I(deep * u)), ox = I(x * u) + dx, oy = I(y * u), oz = I(z * u) + dz;
            for (int i = 0; i < W; i++) for (int j = 0; j < H; j++)
                {
                    char ch = m[Min(w * k - 1, (int)((i + 0.5) * w * k / W)), Min(h * k - 1, (int)((j + 0.5) * h * k / H))]; if (ch == '.' || ch == ' ') continue; byte c = C(ch);
                    if (face == 0) g.Box(ox + W - 1 - i, oy + j, oz, ox + W - i, oy + j + 1, oz + T, c); else if (face == 1) g.Box(ox + W - 1 - i, oy, oz + j, ox + W - i, oy + T, oz + j + 1, c); else g.Box(ox, oy + j, oz + i, ox + T, oy + j + 1, oz + i + 1, c);
                }
        }
        /// <summary>A small clock face, n voxels wide, its low corner at x, y and its front at z, with a rim round it.</summary>
        public void Dial(double x, double y, double z, int n, char rim, char face, char hand, double hour = 10, double minute = 10)
        {
            int N = Max(3, I(n * u)), ox = I(x * u), oy = I(y * u), oz = I(z * u); double c = N / 2.0;
            for (int i = -1; i <= N; i++) for (int j = -1; j <= N; j++)
                {
                    double q = Sqrt(Sq(i + 0.5 - c) + Sq(j + 0.5 - c)); bool inside = i >= 0 && j >= 0 && i < N && j < N, corner = (i < 0 || i >= N) && (j < 0 || j >= N);
                    if (N > 4 ? q <= c + 0.05 : inside) g.Set(ox + i, oy + j, oz, C(face)); else if (N > 4 ? q <= c + 1.05 : !corner) g.Set(ox + i, oy + j, oz, C(rim));
                }
            void Pointer(double turn, double len) { if (N < 8) turn = Round(turn / PI * 4) * PI / 4; for (double t = 0.4; t < len; t += 0.4) g.Set(ox + (int)Floor(c - Sin(turn) * t), oy + (int)Floor(c + Cos(turn) * t), oz, C(hand)); }
            Pointer((hour % 12 + minute / 60) / 12 * 2 * PI, Max(1.2, c * 0.62)); Pointer(minute / 60 * 2 * PI, c * 0.95);
        }
        // twice as big, slants stay slants
        public static char[,] Twice(char[,] m)
        {
            int w = m.GetLength(0), h = m.GetLength(1); var o = new char[w * 2, h * 2]; char At(int i, int j) => i < 0 || j < 0 || i >= w || j >= h ? '.' : m[i, j];
            for (int i = 0; i < w; i++) for (int j = 0; j < h; j++)
                {
                    char p = m[i, j], a = At(i, j + 1), b = At(i + 1, j), c = At(i - 1, j), d = At(i, j - 1);
                    o[2 * i, 2 * j + 1] = c == a && c != d && a != b ? a : p; o[2 * i + 1, 2 * j + 1] = a == b && a != c && b != d ? b : p;
                    o[2 * i, 2 * j] = d == c && d != b && c != a ? c : p; o[2 * i + 1, 2 * j] = b == d && b != a && d != c ? d : p;
                }
            return o;
        }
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
