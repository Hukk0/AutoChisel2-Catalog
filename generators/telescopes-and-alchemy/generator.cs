using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ScienceGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 24, 40, 18, 18, 22, 12, 14, 16, 22, 30, 12, 12, 14, 12 };
    public string Name => "Science";
    public string DisplayName => Lang.L("Telescopes, globes, alchemy", "Телескопы, глобусы, алхимия");
    public string Description => Lang.L(
        "Things for a scholar's study: telescopes, a globe, an armillary sphere, a planetarium, a microscope, scales, a still, a furnace, a laboratory table, a skull with books. Size is the height in voxels, 16 per block.",
        "Вещи для кабинета учёного: телескопы, глобус, армиллярная сфера, планетарий, микроскоп, весы, перегонный куб, печь алхимика, стол лаборатории, череп с книгами. Размер — высота в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Refractor|Telescope on a tripod|Телескоп на треноге", "Observatory|Large observatory telescope|Большой телескоп обсерватории", "Globe|Globe on a stand|Глобус на подставке", "Armillary|Armillary sphere|Армиллярная сфера", "Orrery|Planetarium with planets|Планетарий с планетами", "Microscope|Microscope|Микроскоп", "Scales|Scales|Весы",
        "Alembic|Still, alembic|Перегонный куб", "Athanor|Alchemist's furnace|Печь алхимика", "Table|Laboratory table|Стол лаборатории", "Astrolabe|Astrolabe|Астролябия", "Skull|Skull with books and a candle|Череп, книги и свеча", "Crystal|Crystal ball|Хрустальный шар", "Inkwell|Book, inkwell and quill|Книга, чернильница и перо" };
    static readonly string[] Metals = { "Brass|Brass|Латунь", "Copper|Copper|Медь", "Bronze|Dark bronze|Тёмная бронза", "Silver|Silver|Серебро", "Iron|Iron|Железо" };
    static readonly int[] MetalRgb = { 0xcfa040, 0xba6b40, 0x86643a, 0xb9bec4, 0x5a5d63 };
    static readonly string[] Woods = { "Mahogany|Mahogany|Красное дерево", "Oak|Oak|Дуб", "Walnut|Walnut|Орех", "Black|Black|Чёрное", "Pale|Pale wood|Светлое дерево" };
    static readonly int[] WoodRgb = { 0x71331f, 0x96683c, 0x583826, 0x2f2a2b, 0xc09a68 };
    static readonly string[] Liquids = { "Green|Green|Зелёный", "Purple|Purple|Фиолетовый", "Red|Red|Красный", "Blue|Blue|Синий", "Gold|Golden|Золотой" };
    static readonly int[] LiquidRgb = { 0x5fbf4f, 0x8a52b8, 0xc23c36, 0x3f7fd0, 0xe6ae35 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Thing", "Предмет", Kinds), Slider("size", "Size, voxels (0: as in life)", "Размер, вокс. (0: как в жизни)", 0, 0, 320), Menu("metal", "Metal", "Металл", Metals), Menu("wood", "Wood", "Дерево", Woods), Menu("liquid", "Potion, crystal", "Зелье, кристалл", Liquids), Slider("tilt", "Tilt, degrees", "Наклон, градусы", 35, 0, 80), Slider("turn", "Turn of the parts, degrees", "Поворот частей, градусы", 30, 0, 359),
        Menu("globe", "Map of the globe", "Карта на глобусе", new[] { "Old|Old parchment|Старинная", "Blue|Blue seas|Синие моря", "Moon|Moon|Луна", "Stars|Starry sky|Звёздное небо" }), Slider("planets", "Planets", "Планет", 6, 2, 8), Check("fire", "Fire is burning", "Огонь горит", true) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Bench(new Args(p, Parameters)).Build();

    sealed class Bench
    {
        readonly Args a; readonly Pen g = new Pen(); readonly double u; readonly int kind; readonly byte metal, bright, shade, black, glass, paper, ink, liquid, liquid2, bone; readonly byte[] wood; readonly double tilt, turn;
        public Bench(Args a)
        {
            this.a = a; kind = a["kind"]; double[] unit = { 56, 64, 56, 56, 48, 48, 48, 56, 56, 56, 48, 40, 40, 40 }; u = a.Life("size", 10, LifeSize) / unit[kind]; int m = MetalRgb[a["metal"]]; metal = g.C(m); bright = g.C(Tint(m, 1.22)); shade = g.C(Tint(m, 0.70)); wood = g.Wood(WoodRgb[a["wood"]]); black = g.C(0x26252a); glass = g.C(0xaecbd2); paper = g.C(0xe9ddbd); ink = g.C(0x3a332e); int l = LiquidRgb[a["liquid"]]; liquid = g.C(l); liquid2 = g.C(Blend(l, 0xffffff, 0.35)); bone = g.C(0xe3dac2); tilt = a["tilt"] * PI / 180; turn = a["turn"] * PI / 180;
        }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));
        // everything below is drawn in units, u voxels each
        void B(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void W(double x0, double y0, double z0, double x1, double y1, double z1) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Beam(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), wood); }
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, r * u), Max(0.8, r * u), c);
        double[] Pr(params double[] v) { for (int i = 0; i < v.Length; i++) v[i] *= u; return v; }
        void L(double x, double z, byte c, Func<double, double, byte> paint, params double[] v) => Lathe(g, x * u, z * u, Pr(v), c, 0, paint);
        void Soft(double x, double z, byte c, Func<double, double, byte> paint, params double[] v) => Lathe(g, x * u, z * u, Smooth(Pr(v), 6), c, 0, paint);
        // flat ring round an axis given by two directions in its plane
        void Ring(double cx, double cy, double cz, double r, double wide, double thick, double[] n, byte c, Func<double, byte> paint = null)
        {
            double l = Sqrt(n[0] * n[0] + n[1] * n[1] + n[2] * n[2]), nx = n[0] / l, ny = n[1] / l, nz = n[2] / l; double e = (r + wide) * u + 1, w = Max(0.8, wide * u), t = Max(Abs(nx) > 0.99 || Abs(ny) > 0.99 || Abs(nz) > 0.99 ? 0.55 : 0.87, thick * u / 2); double ax = Abs(ny) < 0.9 ? 0 : 1, ay = Abs(ny) < 0.9 ? 1 : 0, px = ay * nz, py = -ax * nz, pz = ax * ny - ay * nx, pl = Sqrt(px * px + py * py + pz * pz); px /= pl; py /= pl; pz /= pl; double qx = ny * pz - nz * py, qy = nz * px - nx * pz, qz = nx * py - ny * px;
            double X = cx * u, Y = cy * u, Z = cz * u, ro = r * u; g.Fill(X - e, Y - e, Z - e, X + e, Y + e, Z + e, (x, y, z) => { double dx = x - X, dy = y - Y, dz = z - Z, d = dx * nx + dy * ny + dz * nz; if (Abs(d) > t) return 0; double s = Sqrt(Max(0, dx * dx + dy * dy + dz * dz - d * d)); if (Abs(s - ro) > w * 0.5) return 0; return paint == null ? c : paint(Atan2(dx * qx + dy * qy + dz * qz, dx * px + dy * py + dz * pz)); });
        }
        static double Frac(double v) => v - Floor(v);

        // small scales and astrolabe, drawn by hand
        bool Small()
        {
            int H = a.Life("size", 10, LifeSize); if (kind != 6 && kind != 10 || H > 24) return false; var h = new Hand(g, H / (kind == 6 ? 14.0 : 13.0)).Set3('1', '2', '3', WoodRgb[a["wood"]]).Set3('5', '7', '6', MetalRgb[a["metal"]]);
            if (kind == 6) h.Draw(16, 6, "4 0 1 8 1 4 1;5 1 1 6 1 4 1;7 2 2 2 10 2 5;6 7 2 4 1 2 6;7 13 2 2 1 2 7;1 11 2 14 1 2 5;2 5 2 1 6 1 6m;2 5 3 1 6 1 6m;0 4 1 5 1 4 5m;1 5 2 3 1 2 6m;0 5 1 1 1 4 7m;4 5 1 1 1 4 7m;2 6 2 2 2 2 k");
            else h.Draw(9, 3, "2 0 0 5 1 3 1;3 1 1 3 1 1 1;z0 1 1 9 9 1 5;z1 2 0 7 7 1 6;r1 2 0 7 7 1 7;l2 3 0 6 7 0 k;4 5 0 1 1 1 7;3 10 1 3 1 1 5;r3 11 1 3 3 1 6"); return true;
        }

        public GeneratedShape Build()
        {
            if (Small()) { Join(g.S, 1); return g.S; }
            GeneratorTools.CheckVoxelBudget((long)(Pow(a.Life("size", 10, LifeSize), 3) * 0.06)); switch (kind) { case 0: Refractor(); break; case 1: Observatory(); break; case 2: Globe(); break; case 3: Armillary(); break; case 4: Orrery(); break; case 5: Microscope(); break; case 6: Balance(); break; case 7: Alembic(0, 0, 0, 1); break; case 8: Athanor(); break; case 9: Laboratory(); break; case 10: Astrolabe(); break; case 11: Still(); break; case 12: Crystal(); break; default: Writing(); break; }
            Crumbs(g.S, 14); Join(g.S, Max(1, (int)Ceiling(u / 2))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }

        // the tube looks up and to the front
        void Tube(double cx, double cy, double cz, double t, double len, double r, bool big)
        {
            double dy = Sin(t), dz = -Cos(t); void Part(double from, double to, double r0, double r1, byte c) => R(cx, cy + dy * from, cz + dz * from, cx, cy + dy * to, cz + dz * to, r0, r1, c, true); double f = len * 0.62, b = -len * 0.38; byte skin = big ? g.C(0xd7d4c8) : wood[0];
            Part(b, f, r, r, skin); Part(f - 2.0, f + 2.2, r * 1.25, r * 1.25, metal); Part(f + 1.4, f + 2.6, r * 0.92, r * 0.92, glass); Part(b - 0.4, b + 1.6, r * 1.16, r * 1.16, metal); Part(b - 5, b, r * 0.62, r * 0.62, metal); Part(b - 8.4, b - 5, r * 0.42, r * 0.42, bright); Part(b - 9.6, b - 8.4, r * 0.58, r * 0.58, black); foreach (double q in new[] { 0.10, 0.36 }) Part(len * q - 0.7, len * q + 0.7, r * 1.10, r * 1.10, metal);
            // small finder on top
            double ox = 0, oy = Cos(t), oz = Sin(t), k = r + 1.5; void Small(double from, double to, double rr, byte c) => R(cx + ox, cy + oy * k + dy * from, cz + oz * k + dz * from, cx + ox, cy + oy * k + dy * to, cz + oz * k + dz * to, rr, rr, c, true); Small(b * 0.9, f * 0.10, r * 0.24, bright); foreach (double q in new[] { b * 0.75, -0.5 }) R(cx, cy + oy * r * 0.8 + dy * q, cz + oz * r * 0.8 + dz * q, cx, cy + oy * k + dy * q, cz + oz * k + dz * q, 0.6, 0.6, shade);
        }
        void Refractor()
        {
            double top = 33; for (int i = 0; i < 3; i++) { double t = -PI / 2 + i * 2 * PI / 3, x = Cos(t), z = Sin(t); Strut(g, x * 2.0 * u, top * u, z * 2.0 * u, x * 14 * u, 1.2 * u, z * 14 * u, Max(1.4, 2.3 * u), wood, 1); O(x * 14.2, 1.0, z * 14.2, 1.25, metal); R(0, 14, 0, x * 9.0, 14, z * 9.0, 0.7, 0.7, metal); } R(0, 13.2, 0, 0, 14.8, 0, 1.8, 1.8, metal, true);
            L(0, 0, metal, null, top - 2, 3.6, top, 3.6, top, 2.6, top + 1.6, 2.6, top + 1.6, 1.4, top + 5, 1.4); double cy = top + 7.6; R(-3.8, cy, 0, 3.8, cy, 0, 1.4, 1.4, metal, true); foreach (int s in new[] { -1, 1 }) R(s * 4.6, cy, 0, s * 3.6, cy, 0, 1.9, 1.9, bright, true); foreach (int s in new[] { -1, 1 }) R(s * 1.0, top + 3.6, 0, s * 3.4, cy, 0, 0.9, 0.9, metal); Tube(0, cy, 0, tilt, 38, 2.9, false);
        }
        void Observatory()
        {
            byte st = g.C(0x7f7c77), st2 = g.C(0x98958f); L(0, 4, st, null, 0, 17, 2, 17, 2, 15.4, 4, 15.4); L(0, 4, st2, null, 4, 7, 6, 6, 24, 4.4, 26, 6); for (int i = 0; i < 6; i++) { double t = i * PI / 3; O(Cos(t) * 13, 4.4, 4 + Sin(t) * 13, 1.1, metal); }
            // fork with toothed wheels
            double cy = 40; L(0, 4, metal, null, 26, 6.6, 28, 6.6); foreach (int s in new[] { -1, 1 }) { g.Fill(Min(s * 6.2, s * 9.2) * u, 28 * u, 0, Max(s * 6.2, s * 9.2) * u, (cy + 3.4) * u, 9 * u, (x, y, z) => { double w = 4.2 - 1.2 * (y / u - 28) / 14; return Abs(z / u - 4) < w ? Abs(z / u - 4) > w - 1.1 ? metal : shade : 0; }); R(s * 6, cy, 4, s * 10.4, cy, 4, 2.6, 2.6, bright, true); } B(-9.2, 26.4, 0.4, 9.2, 28.8, 7.6, metal);
            double wr = 7.6; g.Fill(9.4 * u, (cy - wr - 2) * u, (4 - wr - 2) * u, 11.2 * u, (cy + wr + 2) * u, (4 + wr + 2) * u, (x, y, z) => { double dy = y / u - cy, dz = z / u - 4, q = Sqrt(dy * dy + dz * dz), t = Atan2(dy, dz) + tilt; if (q > wr) return q < wr + 1.3 && Frac(t / (2 * PI) * 22) < 0.5 ? metal : 0; return q > wr * 0.74 || q < 1.8 || Abs(Sin(t * 3)) * q < 0.9 ? metal : 0; }); Tube(0, cy, 4, tilt, 56, 5.4, true);
            // ladder with a seat
            if (u > 0.5) { for (int i = 0; i < 7; i++) W(-15.4, 4 + i * 3.0, 14 + i * 0.9, -8.8, 4.8 + i * 3.0, 15.6 + i * 0.9); foreach (double x in new[] { -15.6, -9.6 }) Strut(g, (x + 0.4) * u, 3.6 * u, 14 * u, (x + 0.4) * u, 25 * u, 20.4 * u, Max(1, 1.1 * u), wood, 1); W(-16.4, 24.6, 17, -8.6, 25.8, 23); foreach (double x in new[] { -15.6, -9.6 }) { W(x, 0, 21.4, x + 1.2, 25, 22.6); } W(-16, 0, 13, -9, 1, 23.4); B(-9.6, 0, 12, -4, 1, 14, shade); }
        }
        // rough outlines of the continents, one letter is 10 degrees wide and high
        static readonly string[] World = {
            "....................................", "......#####.####...........###......", ".####.#########....##.#############.", ".##############...##################", "..#########.#...#.#################.", "...#######.......##################.", "....#######.....#####.#############.", ".....####......#######.#########.#..", "......###.#....########.##.####.....", ".......##......#########...#.##.#...", ".........###....########.....#.##...", "..........#####...#####......##.###.", "..........#####...#####.........#...", "...........####...####.#......####..", "...........###.....###.......######.", "...........##......##........##.##..", "...........##...................#..#", "...........#........................", "....................................", ".....######..#######################" };
        byte Map(double x, double y, double z, double r, int map)
        {
            double lat = Asin(Max(-1, Min(1, y / r))) * 180 / PI, lon = (Atan2(x, -z) * 180 / PI + turn * 180 / PI + 720) % 360;
            if (map == 2) { double best = 9; int id = 0; for (int i = 0; i < 26; i++) { double a0 = Hash(i, 1, 7) * 6.28, b0 = Asin(Hash(i, 2, 7) * 2 - 1), rr = 0.10 + 0.24 * Sq(Hash(i, 3, 7)), dx = x / r - Cos(b0) * Cos(a0 + turn), dy = y / r - Sin(b0), dz = z / r - Cos(b0) * Sin(a0 + turn), q = Sqrt(dx * dx + dy * dy + dz * dz) / rr; if (q < best) { best = q; id = i; } } return best < 0.72 ? id % 3 == 0 ? g.C(0x8c8f94) : g.C(0xa3a6aa) : best < 1 ? g.C(0xe2e4e4) : g.C(0xc2c5c7); }
            if (map == 3) { int i = (int)Floor(lon / 9), j = (int)Floor(lat / 9); if (Abs(lat) < 85 && Hash(i, j, 3) < 0.10 && Frac(lon / 9) > 0.3 && Frac(lon / 9) < 0.7 && Abs(Frac(lat / 9) - 0.5) < 0.2) return g.C(0xf4e9b8); return Abs(lat - 23 * Sin(lon * PI / 180)) < 1.6 ? metal : g.C(0x23305c); }
            int col = (int)(lon / 10) % 36, row = (int)((88 - lat) / 9); bool land = row >= 0 && row < World.Length && World[row][col] == '#'; double step = 30; bool grid = u > 0.9 && (Abs(lat - Round(lat / step) * step) * r * PI / 180 < 0.55 || Abs(lon - Round(lon / step) * step) * r * PI / 180 * Cos(lat * PI / 180) < 0.55); if (map == 0) return land ? g.C(0xb98d52) : grid ? g.C(0xc9b487) : g.C(0xe4d3a6); return land ? Abs(lat) > 68 ? g.C(0xeef0ec) : Abs(lat) < 32 && Abs(lat) > 14 && col > 14 && col < 24 ? g.C(0xd2b56e) : g.C(0x6d9a4f) : grid ? g.C(0x5b8fc0) : g.C(0x3f74ab);
        }
        void Globe()
        {
            double r = 15, cy = 35, t = 0.41; double ca = Cos(t), sa = Sin(t); g.Fill(-r * u, (cy - r) * u, -r * u, r * u, (cy + r) * u, r * u, (x, y, z) => { double dy = y - cy * u, q = Sqrt(x * x + dy * dy + z * z); if (q > r * u) return 0; return Map(x * ca + dy * sa, -x * sa + dy * ca, z, q, a["globe"]); });
            Ring(0, cy, 0, r + 1.9, 1.7, 1.5, new[] { 0.0, 0, 1 }, metal); foreach (int s in new[] { -1, 1 }) { R(-s * sa * (r - 0.5), cy + s * ca * (r - 0.5), 0, -s * sa * (r + 3), cy + s * ca * (r + 3), 0, 1.0, 1.0, bright, true); }
            // wooden horizon ring on four legs
            Ring(0, cy, 0, r + 4.2, 4.0, 2.0, new[] { 0.0, 1, 0 }, wood[0], q => Frac(q / (2 * PI) * 24) < 0.18 ? bright : wood[0]); for (int i = 0; i < 4; i++) { double q = i * PI / 2 + PI / 4, x = Cos(q) * (r + 4.6), z = Sin(q) * (r + 4.6); Lathe(g, x * u, z * u, Smooth(Pr(0, 1.1, 2, 1.7, 5, 1.0, 14, 1.6, 22, 1.0, 26, 1.8, 30, 1.0, cy, 1.6)), wood[0], 0, (y, _) => Abs(y - 26 * u) < 0.8 * u ? metal : wood[0]); Strut(g, x * u, 7 * u, z * u, 0, 10 * u, 0, Max(1, 1.5 * u), wood, 1); O(x, 0.2, z, 1.3, metal); } Soft(0, 0, wood[0], null, 7, 1.2, 9, 2.6, 12, 2.0, 15, 3.0, 17, 1.2, cy - r - 2.4, 1.3); O(0, 6.4, 0, 1.4, metal);
        }
        void Armillary()
        {
            double r = 16, cy = 36; double[] pole = { Sin(0.55), Cos(0.55), 0 }; Soft(0, 0, wood[0], (y, _) => Abs(y - 3.4 * u) < 0.7 * u || Abs(y - 13 * u) < 0.8 * u ? metal : wood[0], 0, 10.5, 2, 10.5, 4, 7, 6, 3, 9, 1.8, 13, 3.2, 16, 1.6, cy - r - 2.4, 1.6);
            Ring(0, cy, 0, r + 1.2, 1.6, 1.6, new[] { 0.0, 0, 1 }, metal); Ring(0, cy, 0, r + 1.2, 2.2, 1.4, new[] { 0.0, 1, 0 }, metal, q => Frac(q / (2 * PI) * 36) < 0.4 ? shade : metal); double c = Cos(turn), s = Sin(turn); double[] m1 = { c * Cos(0.55), -c * Sin(0.55), s }, m2 = { -s * Cos(0.55), s * Sin(0.55), c }; Ring(0, cy, 0, r - 1.6, 1.3, 1.2, m1, shade); Ring(0, cy, 0, r - 1.6, 1.3, 1.2, m2, shade); Ring(0, cy, 0, r - 0.6, 1.4, 2.0, pole, bright, q => Frac(q / (2 * PI) * 24) < 0.3 ? ink : bright);
            double e = 0.41; double[] ecl = { pole[0] * Cos(e) + m1[0] * Sin(e), pole[1] * Cos(e) + m1[1] * Sin(e), pole[2] * Cos(e) + m1[2] * Sin(e) }; Ring(0, cy, 0, r - 0.4, 1.4, 2.6, ecl, metal, q => Frac(q / (2 * PI) * 12) < 0.10 ? ink : g.C(0x3f6aa8)); foreach (int q in new[] { -1, 1 }) { double h = 0.80, k = Sqrt(1 - h * h * 0.36); Ring(pole[0] * q * r * 0.62, cy + pole[1] * q * r * 0.62, 0, r * 0.74, 1.2, 1.2, pole, metal); }
            R(-pole[0] * (r + 2.4), cy - pole[1] * (r + 2.4), 0, pole[0] * (r + 2.4), cy + pole[1] * (r + 2.4), 0, 0.6, 0.6, bright); O(pole[0] * (r + 3), cy + pole[1] * (r + 3), 0, 1.4, bright); g.Fill(-3.6 * u, (cy - 3.6) * u, -3.6 * u, 3.6 * u, (cy + 3.6) * u, 3.6 * u, (x, y, z) => { double dy = y - cy * u, q = Sqrt(x * x + dy * dy + z * z); return q < 3.5 * u ? Map(x, dy, z, q, 1) : 0; });
        }
        void Orrery()
        {
            L(0, 0, wood[0], (y, _) => Abs(y - 3 * u) < 0.6 * u ? metal : wood[0], 0, 15, 2, 15, 2.6, 13.6, 4, 13.6, 4, 12, 5, 12); int n = 24; g.Fill(-11 * u, 5 * u, -11 * u, 11 * u, 6.6 * u, 11 * u, (x, y, z) => { double q = Sqrt(x * x + z * z) / u, t = Atan2(z, x) / (2 * PI) * n; return q < 9 || q < 10.4 && Frac(t) < 0.5 ? q > 7.6 || q < 3 || Abs(Sin(Atan2(z, x) * 2.5)) * q < 1.0 ? metal : 0 : 0; }); g.Fill(3 * u, 5 * u, 6 * u, 15 * u, 6.6 * u, 14 * u, (x, y, z) => { double dx = x / u - 9.6, dz = z / u - 9.2, q = Sqrt(dx * dx + dz * dz); return q < 3.0 || q < 4.0 && Frac(Atan2(dz, dx) / (2 * PI) * 9) < 0.5 ? shade : 0; });
            double top = 27; Soft(0, 0, metal, null, 5, 3, 8, 2.2, 10, 3.0, 12, 1.4, top, 1.4); int[] col = { 0x9a938a, 0xd9b77a, 0x4c86c0, 0xc05a34, 0xcf9d6b, 0xd9c27f, 0x8cc7cf, 0x4a63b8 }; double[] size = { 1.3, 1.8, 2.0, 1.6, 3.6, 3.0, 2.4, 2.3 }; O(0, top + 4.6, 0, 5, g.C(0xf2b632)); for (int i = 0; i < 10; i++) { double t = i * PI / 5; if (u > 0.8) O(Cos(t) * 4.9, top + 4.6, Sin(t) * 4.9, 0.9, g.C(0xf6d060)); }
            int m = a["planets"]; double dist = 7.5; for (int i = 0; i < m; i++)
            {
                dist += size[i] + (i == 0 ? 1.0 : size[i - 1]) + 1.2; double t = turn * (1 + (m - i) * 0.37) + i * 2.1, x = Cos(t) * dist, z = Sin(t) * dist, y0 = 11 + i * 1.7, y1 = 27 + (i % 2) * 2.4; L(0, 0, i % 2 == 0 ? bright : shade, null, y0 - 0.2, 2.6, y0 + 1.1, 2.6); R(0, y0 + 0.5, 0, x, y0 + 0.5, z, 0.62, 0.62, metal); R(x, y0 + 0.2, z, x, y1 + size[i] * 0.6, z, 0.62, 0.62, metal); byte c = g.C(col[i]), c2 = g.C(Tint(col[i], 0.80)), c3 = g.C(i == 2 ? 0x6d9a4f : Tint(col[i], 1.14)); double r = size[i], yy = y1 + r; g.Fill((x - r) * u - 1, (yy - r) * u - 1, (z - r) * u - 1, (x + r) * u + 1, (yy + r) * u + 1, (z + r) * u + 1, (px, py, pz) => { double q = Sq(px - x * u) + Sq(py - yy * u) + Sq(pz - z * u); if (q > Sq(Max(1, r * u))) return 0; double v = (py - yy * u) / (r * u); return i == 4 ? Sin(v * 8) > 0.45 ? c2 : Sin(v * 8) < -0.6 ? c3 : c : i == 2 ? Sin(px * 1.1 / u + pz * 0.8 / u) + Sin(py * 1.3 / u) > 0.55 ? c3 : c : c; }); if (i == 5) Ring(x, yy, z, r * 1.75, r * 0.62, 0.9, new[] { 0.35, 1, 0.1 }, c2); if (i == 2) { O(x + 3.4, yy + 1.0, z, 0.9, g.C(0xd8d8d4)); R(x, yy + 0.8, z, x + 3.0, yy + 1.0, z, 0.5, 0.5, metal); }
            }
        }
        void Microscope()
        {
            g.Fill(-9 * u, 0, -9 * u, 9 * u, 3 * u, 12 * u, (x, y, z) => { double w = z < -1 * u ? 9 : 7; bool cut = z < -1 * u && Abs(x) < 4.2 * u; return Abs(x) < w * u && !cut ? y < 1 * u ? shade : metal : 0; }); B(-2.6, 3, 5, 2.6, 13, 9, metal); double t = 0.42, dy = Cos(t), dz = Sin(t), px = 0, py = 13, pz = 7; R(-4, 13, 7, 4, 13, 7, 2.4, 2.4, bright, true); for (int i = 0; i < 14; i++) { double q = i / 13.0, by = 12 + q * 17, bz = 7 + 5 * Sin(q * PI) - q * 1.0; R(0, by, bz, 0, by + 1.4, bz, 1.9, 1.9, metal); }
            B(-7, 15, -6, 7, 16.6, 6, black); B(-2, 14, 3, 2, 16.6, 11, metal); B(-4.4, 16.6, -2.6, 4.4, 17.2, 0.6, glass); foreach (int s in new[] { -1, 1 }) B(s * 5 - 0.7, 16.6, -1.8, s * 5 + 0.7, 17.4, 3, bright); R(0, 9, -2, 0, 7, 0, 3.0, 3.0, glass, true); R(0, 8, -1, 0, 9, 6, 0.8, 0.8, shade);
            // tube leans to the eye of the watcher
            double ox = 0, oy = 19, oz = -1.6; void Part(double from, double to, double r, byte c) => R(ox, oy + dy * from, oz + dz * from * 0.62, ox, oy + dy * to, oz + dz * to * 0.62, r, r, c, true); Part(-0.6, 2, 0.9, bright); Part(1.6, 5, 1.6, metal); Part(5, 6.4, 3.0, shade); Part(6.4, 24, 2.3, metal); Part(10, 11.4, 2.9, bright); Part(20, 21.4, 2.9, bright); Part(24, 27, 1.8, bright); Part(27, 28.6, 2.6, black); foreach (int s in new[] { -1, 1 }) { R(s * 1.6, 27.4, 5.4, s * 4.6, 27.4, 5.4, 1.0, 1.0, shade, true); R(s * 4.4, 27.4, 5.4, s * 6.0, 27.4, 5.4, 2.6, 2.6, bright, true); } R(-0, 28, 5.6, 0, 28, 2.4, 1.5, 1.5, metal);
        }
        void Balance()
        {
            double t = (tilt - 0.61) * 0.35, top = 40; L(0, 0, wood[0], null, 0, 9.4, 2, 9.4, 2, 8, 4, 8); Soft(0, 0, metal, null, 4, 5, 6, 3.4, 9, 1.4, 14, 2.4, 18, 1.2, 32, 1.4, 34, 2.2, top, 1.3); O(0, top + 1.6, 0, 2.2, bright); R(0, top + 3, 0, 0, top + 7, 0, 1.0, 0.5, bright); foreach (int s in new[] { -1, 1 })
            {
                double ex = s * 19 * Cos(t), ey = top + s * 19 * Sin(t); double px = 0, py = top; for (int i = 1; i <= 12; i++) { double q = i / 12.0, x = ex * q, y = top + (ey - top) * q + Sin(q * PI) * 2.0; R(px, py, 0, x, y, 0, 1.15 - q * 0.35, 1.1 - q * 0.35, metal); px = x; py = y; } O(ex, ey, 0, 1.3, bright); double pan = ey - 22; for (int i = 0; i < 3; i++) { double q = i * 2 * PI / 3 + (s > 0 ? 0 : PI); R(ex, ey - 0.6, 0, ex + Cos(q) * 7.4, pan + 1.4, Sin(q) * 7.4, 0.5, 0.5, shade); } Lathe(g, ex * u, 0, Pr(pan - 1.6, 3.6, pan - 0.8, 6.0, pan + 0.4, 7.8, pan + 1.4, 8.4), metal, 0, (y, _) => y > (pan + 0.5) * u ? bright : metal); g.Fill((ex - 7) * u, (pan + 0.4) * u, -7 * u, (ex + 7) * u, (pan + 1.6) * u, 7 * u, (x, y, z) => Sqrt(Sq(x - ex * u) + z * z) < 6.6 * u ? -1 : 0);
                if (s > 0) { L(ex, -0.6, shade, null, pan + 0.2, 2.6, pan + 4.6, 2.6, pan + 4.6, 1.0, pan + 5.4, 1.0, pan + 5.4, 1.6, pan + 6.4, 1.6); L(ex - 3.8, 2.6, bright, null, pan + 0.2, 1.7, pan + 3.0, 1.7, pan + 3.0, 0.7, pan + 4.0, 0.7); } else { for (int i = 0; i < 26; i++) { double q = Hash(i, 1, 5) * 6.28, d = 5.2 * Sqrt(Hash(i, 2, 5)), h = pan + 0.6 + (5.2 - d) * 0.5 * Hash(i, 3, 5); L(ex + Cos(q) * d, Sin(q) * d, i % 3 == 0 ? liquid2 : liquid, null, h - 1, 1.2, h + 0.4, 1.2); } }
            }
        }

        // ---- alchemy ----
        void Flame(double x, double y, double z, double r, double h) { byte f0 = g.C(0xe2622b), f1 = g.C(0xf2a532), f2 = g.C(0xfbe07a); g.Fill((x - r) * u - 1, y * u, (z - r) * u - 1, (x + r) * u + 1, (y + h) * u, (z + r) * u + 1, (px, py, pz) => { double v = (py - y * u) / (h * u), dx = (px - x * u) / (r * u), dz = (pz - z * u) / (r * u), t = Atan2(dz, dx), q = Sqrt(dx * dx + dz * dz), e = (1 - v) * (0.78 + 0.22 * Cos(t * 5 + v * 4)) * (v < 0.2 ? 0.75 + v * 1.25 : 1); return q > e ? 0 : q < e * 0.40 && v < 0.55 ? f2 : q < e * 0.75 ? f1 : f0; }); }
        void Alembic(double x, double y, double z, double k)
        {
            // furnace of bricks, cucurbit, head with a beak, receiver
            double X(double v) => x + v * k; double Y(double v) => y + v * k; double Z(double v) => z + v * k; byte br = g.C(0x9a5540), br2 = g.C(0xb56a50), mort = g.C(0xc9b8a2); double[] S(params double[] v) { for (int i = 0; i < v.Length; i += 2) { v[i] = (y + v[i] * k) * u; v[i + 1] *= k * u; } return v; }
            Lathe(g, X(7) * u, Z(0) * u, S(0, 11, 2, 11, 2, 10, 15, 9.4, 15, 10.4, 17, 10.4), br, 0, (yy, t) => { double v = yy / u - y; if (v < 2 * k || v > 15 * k) return g.C(0x8a8378); double row = v / (2.6 * k); int i = (int)row; double q = t / (2 * PI) * 12 + (i & 1) * 0.5; return Frac(row) < 0.24 && u * k > 0.7 || Frac(q) < 0.14 && u * k > 0.7 ? mort : i % 3 == 1 && Hash(i, (int)Floor(q), 4) < 0.5 ? br2 : br; });
            double ox = X(7) * u; g.Fill(ox - 4 * k * u, Y(2) * u, Z(-11) * u, ox + 4 * k * u, Y(9.6) * u, Z(0) * u, (px, py, pz) => { double dx = Abs(px - ox) / (k * u), dy = (py / u - y) / k; bool inn = dx < 3.4 && (dy < 6.2 || dx * dx + Sq(dy - 6.2) < 11.5); return inn && Sqrt(Sq(px - ox) + Sq(pz - Z(0) * u)) > 3 * k * u ? -1 : 0; }); g.Fill(ox - 4 * k * u, Y(2) * u, Z(-4) * u, ox + 4 * k * u, Y(9.6) * u, Z(-2.4) * u, (px, py, pz) => g.Get((int)Floor(px), (int)Floor(py), (int)Floor(pz)) == 0 ? black : 0); if (a.On("fire")) Flame(X(7), Y(2), Z(-7), 3.0 * k, 6.4 * k); foreach (double q in new[] { -2.0, 0, 2 }) R(X(7 + q), Y(2.5), Z(-9.6), X(7 + q * 0.7), Y(2.5), Z(-4), 0.8 * k, 0.8 * k, g.C(0x4d3626));
            Lathe(g, X(7) * u, Z(0) * u, Smooth(S(15, 6.4, 18, 8.4, 22, 8.8, 27, 6.8, 31, 3.4, 35, 3.0), 6), metal, 0, (yy, t) => { double v = (yy / u - y) / k; return Abs(v - 22) < 0.7 || Abs(v - 34) < 0.7 ? bright : v < 18.4 ? shade : metal; }); Lathe(g, X(7) * u, Z(0) * u, Smooth(S(35, 3.4, 36, 5.4, 40, 6.6, 44, 4.8, 46, 1.6), 6), metal, 0, (yy, t) => Abs((yy / u - y) / k - 36.4) < 0.6 ? bright : metal); O(X(7), Y(47), Z(0), 1.5 * k, bright);
            double qx = 3, qy = 41; for (int i = 1; i <= 24; i++) { double t = i / 24.0, nx = 3 - 21 * t + 3 * Sin(t * PI) * -0.4, ny = 41 + 3.4 * Sin(t * PI * 0.6) - 21.4 * t * t; R(X(qx), Y(qy), Z(0), X(nx), Y(ny), Z(0), (2.0 - 1.1 * t) * k, (2.0 - 1.1 * t) * k, metal); qx = nx; qy = ny; }
            // stand with a round flask
            double fx = -18; Lathe(g, X(fx) * u, Z(0) * u, S(0, 6.4, 1.6, 6.4, 1.6, 5.4, 3, 5.4), wood[0]); for (int i = 0; i < 3; i++) { double q = i * 2 * PI / 3 + 0.5; R(X(fx + Cos(q) * 4.6), Y(3), Z(Sin(q) * 4.6), X(fx + Cos(q) * 4.0), Y(9), Z(Sin(q) * 4.0), 0.7 * k, 0.7 * k, shade); } Ring(X(fx), Y(9), Z(0), 4.3 * k, 1.3 * k, 1.2 * k, new[] { 0.0, 1, 0 }, shade); Lathe(g, X(fx) * u, Z(0) * u, Smooth(S(6.4, 1.6, 8, 4.4, 11, 5.6, 14, 4.4, 16, 1.9, 20.6, 1.7, 21, 2.4), 6), glass, 0, (yy, t) => { double v = (yy / u - y) / k; return v < 11.4 ? liquid : v < 12.4 ? liquid2 : glass; });
        }
        void Athanor()
        {
            byte br = g.C(0x99523c), br2 = g.C(0xb0664b), mort = g.C(0xcdbba4), st = g.C(0x8b867c), st2 = g.C(0xa39e93); double r = 14; L(0, 0, st, null, 0, r + 3, 3, r + 3, 3, r + 1.6, 4.4, r + 1.6); byte Brick(double yy, double t, double rr) { double row = yy / (3 * u); int i = (int)row; double q = t / (2 * PI) * Max(8, I(rr * 1.15)) + (i & 1) * 0.5; return u > 0.6 && (Frac(row) < 0.22 || Frac(q) < 0.12) ? mort : Hash(i, (int)Floor(q), 9) < 0.3 ? br2 : br; }
            L(0, 0, br, (y, t) => Brick(y, t, r), 4.4, r, 26, r - 1); L(0, 0, st2, null, 26, r + 0.4, 28, r + 0.4); L(0, 0, br, (y, t) => Brick(y, t, 9), 28, r - 1.4, 34, 10, 40, 6.6); L(0, 0, st2, null, 40, 7.6, 42, 7.6); L(0, 0, br, (y, t) => Brick(y, t, 5), 42, 5, 53, 4.4); L(0, 0, st2, null, 53, 5.6, 55, 5.6); g.Fill(-3 * u, 45 * u, -3 * u, 3 * u, 56 * u, 3 * u, (x, y, z) => x * x + z * z < Sq(2.8 * u) ? -1 : 0);
            // three mouths: ash, fire, vessel
            void Mouth(double y0, double y1, double w, bool round, byte back) { double s = round ? w : 0; foreach (bool frame in new[] { true, false }) { double e = frame ? 1.3 : 0; g.Fill(-(w + e) * u, (y0 - e * 0.6) * u, -(r + 3) * u, (w + e) * u, (y1 + e) * u, -(r - 5) * u, (x, y, z) => { double dx = Abs(x) / u, yy = y / u, q = Sqrt(x * x + z * z) / u; bool inn = dx < w + e && (yy < y1 - s || dx * dx + Sq(yy - y1 + s) < Sq(w + e)); if (!inn) return 0; return frame ? q < r + 0.7 && q > r - 2 ? st2 : 0 : q > r - 3.4 ? -1 : back; }); } }
            Mouth(5.4, 8.6, 3.4, false, black); Mouth(11, 19, 4.2, true, black); if (a.On("fire")) { Flame(0, 11, -(r - 1.4), 3.4, 7.4); foreach (double q in new[] { -2.4, 0, 2.2 }) R(q, 11.7, -(r + 0.4), q * 0.8, 11.7, -(r - 4), 0.9, 0.9, g.C(0x4d3626)); } Mouth(21, 24.6, 2.6, false, a.On("fire") ? g.C(0xe2622b) : black); Mouth(29.6, 34, 2.6, true, black);
            foreach (int s in new[] { -1, 1 }) { double q = s * 0.95; double x = Sin(q) * (r + 1), z = -Cos(q) * (r + 1); R(x * 0.8, 22, z * 0.8, x * 1.32, 25, z * 1.32, 1.7, 1.5, metal); R(x * 1.32, 25, z * 1.32, x * 1.32, 29, z * 1.32, 1.5, 1.5, metal); double cx = x * 1.32, cz = z * 1.32; Lathe(g, cx * u, cz * u, Smooth(Pr(28, 1.4, 30, 3.6, 33, 4.4, 36, 3.2, 38, 1.5, 42, 1.4, 42.4, 2)), glass, 0, (y, _) => y < 33.6 * u ? s < 0 ? liquid : g.C(0xc78b3a) : glass); }
            for (int i = 0; i < 5; i++) R(-15 + i * 0.2, 1.4 + (i / 3) * 2.2, -19 + (i % 3) * 2.4 + (i / 3) * 1.2, -24, 1.4 + (i / 3) * 2.2, -19 + (i % 3) * 2.4 + (i / 3) * 1.2, 1.3, 1.3, i % 2 == 0 ? wood[0] : wood[1], true);
        }
        void Book(double x, double y, double z, double w, double h, double d, double t, int rgb)
        {
            byte c = g.C(rgb), c2 = g.C(Tint(rgb, 0.72)); double co = Cos(t), si = Sin(t), e = (w + d) * 0.72; g.Fill((x - e) * u, y * u, (z - e) * u, (x + e) * u, (y + h) * u, (z + e) * u, (px, py, pz) => { double dx = px / u - x, dz = pz / u - z, lx = dx * co + dz * si, lz = -dx * si + dz * co, v = (py / u - y) / h; if (Abs(lx) > w / 2 || Abs(lz) > d / 2) return 0; double cover = Max(0.5, 1 / (h * u)) * 0.5; bool lid = v < Min(0.34, 1.05 / (h * u)) || v > 1 - Min(0.34, 1.05 / (h * u)); return lid || lx > w / 2 - Max(0.8, 1 / u) ? Abs(Abs(lz) - d * 0.32) < 0.5 && lx > w / 2 - Max(0.8, 1 / u) ? bright : lid ? c : c2 : Abs(lx) > w / 2 - 0.5 || Abs(lz) > d / 2 - 0.5 ? 0 : paper; });
        }
        void Candle(double x, double y, double z, double h) { L(x, z, metal, null, y, 2.4, y + 0.8, 2.4, y + 0.8, 1.6, y + 1.6, 1.8); L(x, z, g.C(0xf0e6cc), null, y + 1.4, 1.15, y + h, 1.15); R(x, y + h, z, x, y + h + 0.8, z, 0.4, 0.4, black); if (a.On("fire")) { Lathe(g, x * u, z * u, Pr(y + h + 0.6, 0.5, y + h + 1.6, 1.0, y + h + 3.6, 0.3), g.C(0xf6b13a)); } }
        void Skull(double x, double y, double z, double k)
        {
            double X(double v) => (x + v * k) * u; double Y(double v) => (y + v * k) * u; double Z(double v) => (z + v * k) * u; double s = k * u; byte sh = g.C(0xc2b698); g.Fill(X(-6), Y(0), Z(-8), X(6), Y(13), Z(7), (px, py, pz) => { double dx = (px / u - x) / k, dy = (py / u - y) / k, dz = (pz / u - z) / k; double dome = Sq(dx / 5.4) + Sq((dy - 7.6) / 5.0) + Sq((dz - 0.4) / 6.4); bool jaw = Abs(dx) < 3.6 - Max(0, 1.4 - dy) * 0.5 && dy > 0 && dy < 5.4 && dz > -6.2 && dz < 0.4; bool cheek = Sq(Abs(dx) - 3.4) + Sq(dy - 5.0) + Sq((dz + 4.2) * 0.8) < 2.6; return dome < 1 ? bone : jaw ? dz > -5.2 && Abs(dx) < 2.4 && dy > 1.4 && dy < 3.6 ? bone : bone : cheek ? bone : 0; });
            g.Fill(X(-5), Y(1), Z(-8), X(5), Y(9), Z(-2), (px, py, pz) => { double dx = Abs(px / u - x) / k, dy = (py / u - y) / k, dz = (pz / u - z) / k; if (Sq(dx - 2.2) / 2.2 + Sq(dy - 6.6) / 2.2 < 1 && dz > -7 && dz < -3) return dz < -4.0 ? -1 : black; if (dx < 0.35 + (5.6 - dy) * 0.45 && dy > 3.9 && dy < 5.6 && dz < -3.6) return dz < -4.8 ? -1 : black; if (dy > 1.9 && dy < 2.7 && dx < 3.2 && dz < -5.0) return g.Get((int)Floor(px), (int)Floor(py), (int)Floor(pz)) == 0 ? 0 : black; if (dy > 0.9 && dy < 3.7 && dx < 3.2 && dz < -5.0 && s > 1.1) return g.Get((int)Floor(px), (int)Floor(py), (int)Floor(pz)) == 0 ? 0 : Frac(dx * 0.75 + 0.5) < 0.24 ? sh : 0; return 0; });
        }
        void Still() { Book(1, 0, 1, 27, 5, 20, 0.06, 0x7c2f2a); Book(-0.6, 5, 0.6, 24, 4.4, 18, -0.12, 0x3f5a3c); Book(1.6, 9.4, 1.4, 22, 4, 16, 0.10, 0x4b3a63); Skull(2.4, 13.4, 0.4, 1.12); Candle(-9.4, 13.4, 1.0, 9); R(8.6, 13.8, -5, 10.2, 13.8, 6, 0.8, 0.8, paper, true); }
        void Crystal()
        {
            byte cu = g.C(LiquidRgb[a["liquid"]]), c1 = g.C(Tint(LiquidRgb[a["liquid"]], 0.62)), c2 = g.C(Blend(LiquidRgb[a["liquid"]], 0xffffff, 0.40)), c3 = g.C(Blend(LiquidRgb[a["liquid"]], 0xffffff, 0.72)); L(0, 0, wood[0], (y, _) => Abs(y - 2 * u) < 0.6 * u ? metal : wood[0], 0, 11, 3, 11, 3, 9.4, 5, 8.4); Soft(0, 0, metal, (y, _) => Abs(y - 9 * u) < 0.7 * u ? bright : metal, 5, 7, 7, 4, 9, 4.8, 11, 4, 13, 7.4); double cy = 25.6, r = 13; g.Fill(-r * u, (cy - r) * u, -r * u, r * u, (cy + r) * u, r * u, (x, y, z) => { double dy = y - cy * u, q = Sqrt(x * x + dy * dy + z * z) / u; if (q > r) return 0; double lx = x / u + 4.6, ly = dy / u - 5.4, lz = z / u + 9.4; if (Sqrt(lx * lx + ly * ly + lz * lz) < 2.7) return c3; double sw = Sin(Atan2(z, x) * 2 + dy / u * 0.42 + turn * 2) + 0.5 * Sin(dy / u * 0.9 + Atan2(z, x) * 3); return sw > 0.75 ? c2 : sw < -0.85 ? c1 : cu; });
            for (int i = 0; i < 4; i++) { double t = i * PI / 2 + PI / 4, px = Cos(t) * 5, pz = Sin(t) * 5, py = 12; for (int j = 1; j <= 9; j++) { double q = j / 9.0, rr = 5 + 8.8 * Sin(q * PI / 2), yy = 12 + 11 * q * q; R(px, py, pz, Cos(t) * rr, yy, Sin(t) * rr, 1.1, 1.0, metal); px = Cos(t) * rr; pz = Sin(t) * rr; py = yy; } O(px, py + 0.6, pz, 1.4, bright); O(Cos(t) * 9.6, -0.2, Sin(t) * 9.6, 1.6, metal); }
        }
        void Astrolabe()
        {
            double r = 17, cy = 21, d = 3; double Z0 = -d / 2; R(0, cy, -d / 2, 0, cy, d / 2, r, r, metal, true); g.Fill(-r * u, (cy - r) * u, Z0 * u - 1, r * u, (cy + r) * u, Z0 * u, (x, y, z) => { double dy = y - cy * u, q = Sqrt(x * x + dy * dy) / u, t = Atan2(x, dy); if (q > r || q < r - 3) return 0; return q > r - 0.7 || q < r - 2.4 ? bright : Frac(t / (2 * PI) * (u > 1.2 ? 72 : 36)) < 0.42 ? ink : bright; });
            // plate with the net of the sky and the pointers of the stars
            g.Fill(-r * u, (cy - r) * u, Z0 * u, r * u, (cy + r) * u, Z0 * u + 1, (x, y, z) => { double dx = x / u, dy = y / u - cy, q = Sqrt(dx * dx + dy * dy); if (q > r - 3) return 0; double e1 = Abs(Sqrt(dx * dx + Sq(dy - 5)) - 6.0), e2 = Abs(Sqrt(dx * dx + Sq(dy - 9)) - 14.5), w = Max(0.45, 0.62 / u); return e1 < w || e2 < w || Abs(dx) < w * 0.8 || Abs(dy) < w * 0.8 ? shade : g.C(Tint(MetalRgb[a["metal"]], 0.88)); }); g.Fill(-r * u, (cy - r) * u, Z0 * u - 1, r * u, (cy + r) * u, Z0 * u, (x, y, z) => { double c = Cos(turn), s = Sin(turn), ex = x / u, ey = y / u - cy, dx = ex * c + ey * s, dy = -ex * s + ey * c, q = Sqrt(dx * dx + dy * dy); if (q > r - 3.2) return 0; double w = Max(0.7, 0.9 / u), ring = Abs(Sqrt(dx * dx + Sq(dy - 4.4)) - 8.4); if (ring < w || q < 1.7) return bright; for (int i = 0; i < 7; i++) { double t = i * 0.9 + 0.3, len = 9 + 4 * Hash(i, 2, 3), al = dx * Sin(t) + dy * Cos(t), o = Abs(dx * Cos(t) - dy * Sin(t)); if (al > 1 && al < len && o < w * 0.62 + (al > len - 2.4 ? (len - al) * 0.5 : 0)) return bright; } return 0; });
            g.Fill(-r * u, (cy - r) * u, Z0 * u - 2, r * u, (cy + r) * u, Z0 * u - 1, (x, y, z) => { double t = 0.9 + tilt, dx = x / u, dy = y / u - cy, al = dx * Sin(t) + dy * Cos(t), o = Abs(dx * Cos(t) - dy * Sin(t)); return Abs(al) < r - 1 && o < Max(0.6, 1.1 - Abs(al) * 0.045) ? shade : 0; }); R(0, cy, Z0 - 1.6, 0, cy, Z0, 1.3, 1.3, bright, true);
            // throne and rings to hold it by
            g.Fill(-7 * u, (cy + r - 2) * u, -d / 2 * u, 7 * u, (cy + r + 5) * u, d / 2 * u, (x, y, z) => { double v = (y / u - cy - r + 2) / 7; return Abs(x) / u < 6.6 * Sqrt(Max(0, 1 - v)) * (0.86 + 0.14 * Cos(v * 14)) ? metal : 0; }); Ring(0, cy + r + 6.2, 0, 2.4, 1.2, 1.3, new[] { 1.0, 0, 0 }, bright); Ring(0, cy + r + 10.4, 0, 3.2, 1.3, 1.3, new[] { 0.0, 0, 1 }, metal); W(-8, 0, -5, 8, 2, 5); foreach (int s in new[] { -1, 1 }) W(s * 5 - 1.4, 2, -2.6, s * 5 + 1.4, 6.4, 2.6);
        }
        void Writing()
        {
            Book(0, 0, 0, 30, 3.4, 22, 0, 0x6b2b26); byte page = g.C(0xf0e6cb), page2 = g.C(0xe0d3b2); g.Fill(-14 * u, 3 * u, -10 * u, 14 * u, 8 * u, 10 * u, (x, y, z) => { double q = Abs(x) / (14 * u), h = 3.4 + 2.6 * Sin(Min(1, q * 2.2) * PI / 2) * (1 - q * q * 0.72); if (q < 0.03) h = 3.8; double yy = y / u; if (yy > h) return 0; bool top = yy > h - Max(1.0 / u, 0.5); if (!top) return ((int)Floor(yy * 2) & 1) == 0 ? page : page2; double row = (10 * u - z) / (2 * u); return q > 0.10 && q < 0.90 && Frac(row) < 0.42 && row > 1 && row < 9 && Abs(Sin(Floor(row) * 3.3 + x / u * 1.6)) > 0.22 && !(q > 0.6 && Hash((int)row, x > 0 ? 1 : 0, 3) < 0.4) ? ink : page; }); B(0.4, 3.6, -13, 1.8, 6.2, -9.6, g.C(0xa8322a));
            double ix = -20, iz = 3; L(ix, iz, metal, null, 0, 5.4, 1, 5.4, 1, 4.6); Soft(ix, iz, glass, (y, _) => y < 5 * u ? g.C(0x27304f) : glass, 1, 4.2, 4, 4.6, 7, 3.4, 8, 2.0, 10, 2.0, 10.6, 2.8); double px = ix, py = 6, pz = iz; byte f0 = g.C(0xf2efe6), f1 = g.C(0xcfcabd); for (int i = 1; i <= 22; i++) { double q = i / 22.0, x = ix - 9 * q - 3 * Sin(q * PI) * 0.6, y = 6 + 29 * q, z = iz + 4 * q; R(px, py, pz, x, y, z, 0.5, 0.5, f1); if (q > 0.34) { double w = 4.6 * Sin((q - 0.34) / 0.66 * PI * 0.86 + 0.20); for (double s = -1; s <= 1; s += 0.10) { if (i % 5 == 0 && Abs(s) > 0.55) continue; R(x, y, z, x + s * w * 0.85, y + Abs(s) * 2.6, z + s * w * 0.35, 0.5, 0.5, Abs(s) > 0.8 ? f1 : f0); } } px = x; py = y; pz = z; }
            Candle(-20, 0, -8, 11);
        }
        void Laboratory()
        {
            double w = 34, h = 28, d = 13; W(-w, h - 2.4, -d, w, h, d); W(-w + 2, h - 6.4, -d + 1.6, w - 2, h - 2.4, -d + 3); W(-w + 2, h - 6.4, d - 3, w - 2, h - 2.4, d - 1.6); foreach (int sx in new[] { -1, 1 }) { foreach (int sz in new[] { -1, 1 }) W(sx * (w - 3.6) - 1.7, 0, sz * (d - 3) - 1.7, sx * (w - 3.6) + 1.7, h - 2.4, sz * (d - 3) + 1.7); W(sx * (w - 3.6) - 1.2, 5, -d + 3, sx * (w - 3.6) + 1.2, 7.4, d - 3); W(sx * (w - 3.6) - 1.2, h - 6.4, -d + 3, sx * (w - 3.6) + 1.2, h - 2.4, d - 3); } W(-w + 3.6, 5.2, -1.2, w - 3.6, 7.2, 1.2); W(-w + 4, 7.2, -d + 4, w - 4, 8.4, d - 3); int[] bc = { 0x7c2f2a, 0x3f5a3c, 0x39507a, 0x8a6a3a, 0x4b3a63 }; for (int i = 0; i < 5; i++) Book(-20 + (i % 2) * 0.5, 8.4 + i * 2.6, 0, 13, 2.6, 10, i * 0.14 - 0.2, bc[i]); L(2, 0, g.C(0xa86a42), (y, _) => Abs(y - 15 * u) < 0.6 * u ? shade : g.C(0xa86a42), 8.4, 4, 12, 6, 17, 4.4, 18, 3, 19, 3.6); W(14, 8.4, -6, 26, 15, 6); for (int i = 0; i < 3; i++) B(15 + i * 3.8, 13.4, -6.6, 17.6 + i * 3.8, 14, 6.6, shade);
            Alembic(14, h, 1.0, 0.72); Skull(-27, h, 3, 0.72); Book(-15.6, h, -5.6, 13, 1.8, 10, 0.12, 0x6b2b26); Candle(-29, h, -7, 7); for (int i = 0; i < 4; i++) { double x = -20.4 + i * 3.4; int c = LiquidRgb[(a["liquid"] + i) % 5]; byte l0 = g.C(c); W(x - 1.9, h, 5.6, x + 1.9, h + 1, 9.4); R(x, h + 1, 7.4, x, h + 8.4, 7.4, 1.1, 1.1, glass, true); R(x, h + 1, 7.4, x, h + 5.2 - i * 0.7, 7.4, 1.12, 1.12, l0, true); W(x - 1.9, h + 6, 5.6, x + 1.9, h + 7, 6.2); W(x - 1.9, h + 6, 8.6, x + 1.9, h + 7, 9.4); foreach (int s in new[] { -1, 1 }) if (i == 0 && s < 0 || i == 3 && s > 0) W(x + s * 1.7 - 0.5, h, 5.6, x + s * 1.7 + 0.5, h + 7, 9.4); }
            L(27.6, -7, g.C(0x8f8b83), null, h, 2.4, h + 1, 2.6, h + 5, 4); g.Fill(24.6 * u, (h + 2.4) * u, -10 * u, 30.6 * u, (h + 5.2) * u, -4 * u, (x, y, z) => Sqrt(Sq(x - 27.6 * u) + Sq(z + 7 * u)) < 2.8 * u ? -1 : 0); R(27.4, h + 1.6, -7, 30.6, h + 9, -8.6, 0.9, 1.3, g.C(0xa5a199));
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
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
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
