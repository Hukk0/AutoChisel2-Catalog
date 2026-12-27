using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class GraveGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 18, 16, 18, 20, 18, 22, 26, 22, 22, 18, 28, 26, 24, 24, 36, 16, 24 };
    public string Name => "Grave";
    public string DisplayName => Lang.L("Gravestones and tombs", "Надгробия и кладбище");
    public string Description => Lang.L(
        "Headstones, crosses, an angel, a tomb with a knight, a crypt, a coffin, or a whole graveyard of different ones. Any name can be carved; a slash begins a new line. Height is one stone in voxels, 16 per block.",
        "Плиты, кресты, ангел, саркофаг с рыцарем, склеп, гроб или целое кладбище из разных. Можно вырезать любое имя, косая черта начинает новую строку. Высота — один камень в вокселях, 16 на блок.");

    static readonly string[] Kinds = {
        "Mixed|All different, graveyard|Все разные, кладбище", "Round|Rounded headstone|Плита с круглым верхом", "Gothic|Gothic headstone|Готическая плита", "Celtic|Celtic cross|Кельтский крест", "Cross|Cross on steps|Крест на ступенях", "Orthodox|Orthodox cross|Православный крест", "Obelisk|Obelisk with an urn|Обелиск с урной", "Column|Broken column|Сломанная колонна", "Book|Open book|Раскрытая книга",
        "Heart|Heart|Сердце", "Angel|Angel|Ангел", "Chest|Table tomb|Каменный ящик", "Slab|Flat slab|Лежащая плита", "Knight|Tomb with a knight|Саркофаг с рыцарем", "Crypt|Crypt|Склеп", "Wooden|Wooden cross|Деревянный крест", "Coffin|Coffin|Гроб" };
    static readonly string[] Stones = { "Auto|Auto|Авто", "Grey|Grey stone|Серый камень", "Black|Black granite|Чёрный гранит", "Marble|White marble|Белый мрамор", "Sand|Sandstone|Песчаник", "Red|Red granite|Красный гранит", "Slate|Slate|Сланец" };
    static readonly int[] StoneRgb = { 0x918e88, 0x3a393f, 0xdcd8ce, 0xc0a57a, 0x96604f, 0x66707c };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds, 1), Slider("height", "Height, voxels (0: as in life)", "Высота, вокс. (0: как в жизни)", 0, 0, 192), Menu("stone", "Stone", "Камень", Stones), new ShapeParameter { Id = "text", Label = Lang.L("Name", "Надпись"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "R.I.P." }, Check("gold", "Golden letters", "Золотые буквы", false),
        Menu("grave", "Grave", "Могила", new[] { "Mound|Mound of earth|Холмик", "Flowers|Flower bed|Цветник", "Slab|Stone slab|Каменная плита", "Open|Open pit|Открытая яма", "None|None|Нет" }), Menu("fence", "Fence", "Ограда", new[] { "None|None|Нет", "Iron|Iron|Железная", "Stone|Low stone wall|Низкая каменная", "Chain|Posts with chains|Столбики с цепью" }), Check("lights", "Candles and flowers", "Свечи и цветы", true), Check("ground", "Grass around", "Трава вокруг", false),
        Slider("row", "Graves in a row", "Могил в ряду", 1, 1, 8), Slider("rows", "Rows", "Рядов", 1, 1, 5), Slider("lean", "Leaning, %", "Наклон, %", 0, 0, 100), Slider("worn", "Worn by time, %", "Разрушение, %", 0, 0, 100), Check("moss", "Moss", "Мох", false), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Yard(new Args(p, Parameters)).Build();

    sealed class Yard
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int seed; readonly double u; byte st, lit, dim, joint, ink; readonly byte gold, black, moss, moss2, grass, grass2, soil, soil2, iron; readonly byte[] wood; Pen p; int id;
        public Yard(Args a) { this.a = a; seed = a["seed"]; u = a.Life("height", 10, LifeSize) / 40.0; gold = g.C(0xd6a942); black = g.C(0x232226); moss = g.C(0x5f8240); moss2 = g.C(0x78994c); grass = g.C(0x6f9a48); grass2 = g.C(0x80ac54); soil = g.C(0x6d4f36); soil2 = g.C(0x5a402b); iron = g.C(0x35373c); wood = g.Wood(0x75512f); p = g; }
        static int I(double v) => (int)Round(v);
        int U(double v) => Max(1, (int)Round(v * u));
        static double Frac(double v) => v - Floor(v);
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); p.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => p.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(p, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c) => Ball(p, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, r * u), Max(0.8, r * u), c);
        void L(double x, double z, byte c, Func<double, double, byte> paint, params double[] v) { for (int i = 0; i < v.Length; i++) v[i] *= u; Lathe(p, x * u, z * u, v, c, 0, paint); }
        byte Grain(double x, double y, double z) { double m = Noise(x / 6 + 30 + id * 9, y / 6 + z / 6 + 30, seed); return m > 0.74 ? lit : m < 0.22 ? dim : st; }
        // lines of text from the top down, on the first surface behind the plane z
        void Words(double cx, double top, double z, double width)
        {
            var lines = Layout(a.Text("text"), width * u, U(1.3), out int size); int y0 = I(top * u); foreach (var rows in lines) { int tw = rows[0].Length, x0 = I(cx * u + tw * size / 2.0); for (int r = 0; r < rows.Length * size; r++) for (int q = 0; q < tw * size; q++) if (rows[r / size][q / size] == '#') { int px = x0 - 1 - q, py = y0 - 1 - r, pz = I(z * u) - 2, to = pz + I(8 * u) + 4; while (pz < to && p.Get(px, py, pz) == 0) pz++; if (pz < to) p.Set(px, py, pz, ink); } y0 -= (rows.Length + 2) * size; }
        }
        void Paint(int s) { int rgb = StoneRgb[s]; st = g.C(rgb); lit = g.C(Tint(rgb, s == 1 ? 1.40 : 1.13)); dim = g.C(Tint(rgb, 0.82)); joint = g.C(Tint(rgb, 0.58)); ink = a.On("gold") ? gold : s == 1 ? g.C(0xd9d6cf) : joint; }

        public GeneratedShape Build()
        {
            int nx = a["row"], nz = a["rows"], kind = a["kind"]; GeneratorTools.CheckVoxelBudget((long)(nx * nz * Pow(a.Life("height", 10, LifeSize), 3) * 0.25)); double wide = kind == 14 ? 44 : kind == 0 ? 34 : 30, deep = kind == 14 ? 50 : 56; double W = nx * wide, D = nz * deep; bool ground = a.On("ground"); double low = a["grave"] == 3 ? -9 : -3; double ex = a["fence"] > 0 ? 4 : 1;
            if (ground) { double x0 = -W / 2 - ex, x1 = W / 2 + ex, z0 = -D / 2 - ex, z1 = D / 2 + ex; Bx(x0, low, z0, x1, -1.4, z1, soil2); Bx(x0, -1.4 - 0.6 / u, z0, x1, 0, z1, grass); F(x0, -1 / u, z0, x1, 0, z1, (x, y, z) => Noise(x / 9 + 50, z / 9 + 50, seed) > 0.58 ? grass2 : 0); if (nz > 1) for (int j = 0; j < nz; j++) { double z = z0 + ex + j * deep; F(x0, -1 / u, z, x1, 0, z + 7, (px, y, pz) => Abs(pz - z - 3.4 - Sin(px * 0.2)) < 2.4 ? g.C(0xa8977a) : 0); } }
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { id = j * nx + i; double x = (i - (nx - 1) / 2.0) * wide, z = (j - (nz - 1) / 2.0) * deep; p = g.At(I(x * u), 0, I(z * u)); int k = kind == 0 ? new[] { 1, 3, 2, 10, 4, 7, 11, 9, 6, 5, 8, 13, 12, 15 }[(int)((id + seed * 3) * 5 % 14)] : kind; int s = a["stone"]; if (s == 0) s = kind == 0 ? 1 + (int)(Hash(id, 4, seed) * 6) : new[] { 0, 1, 1, 1, 1, 2, 5, 3, 3, 6, 3, 4, 2, 4, 1, 1, 1 }[k]; Paint(s - 1); Place(k); }
            p = g; if (a["fence"] > 0) Fence(W / 2 + 2.4, D / 2 + 2.4); Erode(g, u, a["worn"] / 100.0, seed, c => c == soil || c == soil2 || c == grass || c == grass2, 0); if (a.On("moss")) Overgrow(g, u, seed, moss, moss2, c => c == gold || c == ink || c == soil || c == soil2 || c == iron || c == grass || c == grass2, 0); Level(g.S); Crumbs(g.S, a["worn"] > 0 ? 8 + I(20 * u * u) : 8); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        void Place(int k)
        {
            bool flat = k == 11 || k == 12 || k == 13 || k == 14 || k == 16; int grave = a["grave"]; if (!flat) { double z0 = -16, z1 = 13; switch (grave) { case 0: F(-8, -1, z0, 8, 5, z1, (x, y, z) => { double q = Pow(Abs(x) / 7.6, 2.4) + Pow(Abs(z - (z0 + z1) / 2) / 14.4, 4); return q < 1 && y < 4.4 * Sqrt(1 - q) ? Noise(x / 3 + 20, z / 3 + 20, seed + id) > 0.6 ? soil2 : soil : 0; }); break; case 1: Bed(z0, z1, false); break; case 2: Bx(-8, 0, z0, 8, 2.4, z1, st); Bx(-7, 2.4, z0 + 1, 7, 3.6, z1, lit); break; case 3: if (a.On("ground")) { Bx(-7, -8, z0 + 1, 7, 0, z1 - 1, 0); foreach (int s in new[] { -1, 1 }) R(s * 5, 0.6, z0 - 2, s * 5 + (s > 0 ? 1 : -1), 0.6, z1, 0.8, 0.8, wood[2]); } F(9, 0, z0, 15, 7, z1 - 4, (x, y, z) => { double q = Sq((x - 12) / 3) + Pow(Abs(z + 4) / 11, 2.4); return q < 1 && y < 6 * Sqrt(1 - q) ? Noise(x / 2 + 20, z / 2 + 20, seed) > 0.6 ? soil2 : soil : 0; }); R(12, 4, -8, 13.6, 17, -6, 0.7, 0.7, wood[0]); Bx(10.6, 1, -9, 13.4, 5.4, -8.2, iron); break; } }
            // everything upright stands at the back, facing the front
            var keep = p; if (!flat) p = p.At(0, 0, I(18 * u)); switch (k) { case 1: Rounded(); break; case 2: Gothic(); break; case 3: Celtic(); break; case 4: Cross(); break; case 5: Orthodox(); break; case 6: Obelisk(); break; case 7: Column(); break; case 8: Book(); break; case 9: Heart(); break; case 10: Angel(); break; case 11: Chest(); break; case 12: Slab(); break; case 13: Knight(); break; case 14: Crypt(); break; case 15: Wooden(); break; case 16: Coffin(); break; }
            if (a["lean"] > 0 && !flat) Lean(p); p = keep; if (a.On("lights")) Lights(flat, k);
        }
        // the stone sinks into the ground on one side
        void Lean(Pen q)
        {
            double k = a["lean"] / 100.0 * 0.28 * (Hash(id, 8, seed) < 0.5 ? -1 : 1) * (0.4 + 0.6 * Hash(id, 9, seed)), b = a["lean"] / 100.0 * 0.20 * (Hash(id, 6, seed) - 0.35); int W = I(18 * u), H = I(64 * u), D = I(9 * u); var all = new Dictionary<(int, int, int), byte>(); for (int y = 0; y < H; y++) for (int x = -W; x < W; x++) for (int z = -D; z < D; z++) { byte c = q.Get(x, y, z); if (c == 0) continue; all[(x, y, z)] = c; q.Set(x, y, z, 0); } foreach (var v in all) { double y = v.Key.Item2; q.Set(v.Key.Item1 + (int)Floor(y * k + 0.5), v.Key.Item2, v.Key.Item3 + (int)Floor(y * b + 0.5), v.Value); }
        }
        void Bed(double z0, double z1, bool small)
        {
            Bx(-8, 0, z0, 8, 2.6, z1, st); Bx(-6.6, 0, z0 + 1.4, 6.6, 2, z1 - 1, soil); Bx(-6.6, 2, z0 + 1.4, 6.6, 3, z1 - 1, 0); int[] col = { 0xd8443c, 0xf0c24a, 0xe88fb0, 0xf2efe6, 0x8f63c0 }; int c0 = (int)(Hash(id, 2, seed) * 5); byte leaf = g.C(0x4f8a3c); double step = Max(2.6, 2.6 / u); for (double x = -5.4; x <= 5.5; x += step) for (double z = z0 + 2.6; z < z1 - 2; z += step) { double h = 1.4 + 1.2 * Hash(I(x * 3), I(z * 3), seed); Bx(x - 0.8, 2, z - 0.8, x + 0.8, 2 + h, z + 0.8, leaf); Bx(x - 0.6, 2 + h, z - 0.6, x + 0.6, 3.2 + h, z + 0.6, g.C(col[(c0 + (Hash(I(x * 5), I(z * 5), seed) < 0.3 ? 1 : 0)) % 5])); }
        }
        void Foot(double w, double d) { Bx(-w, -1, -d, w, 3, d, dim); Bx(-w + 1, 3, -d + 1, w - 1, 4.4, d - 1, lit); }

        void Rounded()
        {
            double w = 11, d = 2.6; Foot(w + 2, d + 2); double sp = 28; bool In(double x, double y, double b) { double ax = Abs(x); if (ax > w - b) return false; if (y < sp) return true; double sh = 8.0; return ax < sh - b * 0.6 ? Sqrt(x * x + Sq(y - sp - 1.0)) < 9.6 - b : y < sp + 1.6 - b; } F(-w, 4, -d, w, 40, d, (x, y, z) => !In(x, y, 0) ? 0 : In(x, y, 1.3) && z < -d + 0.8 && u > 0.6 ? -1 : In(x, y, 1.3) ? Grain(x, y, z) : lit); F(-6, 26, -d - 0.4, 6, 37, -d + 1.4, (x, y, z) => { double ax = Abs(x), yy = y - 31; bool cross = ax < 0.8 && Abs(yy) < 3.8 || Abs(yy - 1.2) < 0.8 && ax < 2.6; double wing = Abs(ax - 5) < 2.2 && Abs(yy) < 2 ? 0 : 0; return cross || wing > 0 ? a.On("gold") ? gold : lit : 0; }); Words(0, 25, -d, 2 * w - 3.4);
        }
        void Gothic()
        {
            double w = 11, d = 3; Foot(w + 3, d + 2); double sp = 23; bool In(double x, double y, double b) { double ax = Abs(x); return ax < w - b && (y < sp || Sqrt(Sq(ax + w) + Sq(y - sp)) < 2 * w - b); } F(-w - 1, 4, -d, w + 1, 43, d, (x, y, z) => { if (!In(x, y, 0)) return 0; double ax = Abs(x); if (In(x, y, 1.4) && z < -d + 1) { double q0 = Sqrt(x * x + Sq(y - 34.4)); bool tre = Sqrt(x * x + Sq(y - 35.8)) < 1.9 || Sqrt(Sq(ax - 1.8) + Sq(y - 33)) < 1.9; if (y > 29) return tre ? -1 : z < -d + 0.4 ? lit : st; if (y > 27.4) return lit; return -1; } return In(x, y, 1.4) ? Grain(x, y, z) : lit; }); foreach (int s in new[] { -1, 1 }) { L(s * (w + 0.6), -d + 0.4, st, null, 4, 2, 5.4, 2, 5.4, 1.2, 24, 1.2, 24, 2, 26, 2.2); for (int q = 0; q < 5; q++) { double t = (q + 0.6) / 5.6, y = sp + 4 + t * 14, ax = Sqrt(Max(0, Sq(2 * w) - Sq(y - sp))) - w; O(s * (ax + 0.4), y, 0, 0.95, lit); } } O(0, 42.6, 0, 1.6, lit); Words(0, 25.6, -d, 2 * w - 4);
        }
        void Celtic()
        {
            Foot(10, 6); F(-7, 4.4, -4, 7, 13, 4, (x, y, z) => { double e = 7 - (y - 4.4) * 0.18; return Abs(x) < e && Abs(z) < 4 - (y - 4.4) * 0.12 ? Grain(x, y, z) : 0; }); double cy = 34; F(-12, 13, -2.2, 12, 47, 2.2, (x, y, z) => { double ax = Abs(x), dy = y - cy, q = Sqrt(x * x + dy * dy); double arm = 2.9 + Max(0, ax - 4) * 0.13, up = 2.9 + Max(0, Abs(dy) - 4) * (dy > 0 ? 0.13 : 0.05); bool cross = ax < up && dy < 11.4 || Abs(dy) < arm && ax < 11; if (cross) { double e1 = Min(ax < up ? up - ax : 9, 9); bool face = z < -1.2; if (!face) return Grain(x, y, z); bool rim = ax < up && Abs(dy) >= arm ? up - ax < 0.8 : Abs(dy) < arm && ax >= up ? arm - Abs(dy) < 0.8 : false; if (rim) return lit; if (q < 1.7) return a.On("gold") ? gold : lit; if (q < 2.5) return dim; double al = ax < up && Abs(dy) >= Abs(x) ? dy : x, o = ax < up && Abs(dy) >= Abs(x) ? x : dy; double s1 = Sin(al * 1.15), knot = Min(Abs(o - 1.25 * s1), Abs(o + 1.25 * s1)); return knot < Max(0.42, 0.5 / u) ? lit : dim; } return Abs(q - 7.4) < 1.1 && Abs(z) < 1.5 ? Abs(z) > 0.6 ? lit : st : 0; }); Words(0, 11.6, -4, 13);
        }
        void Cross() { for (int i = 0; i < 3; i++) Bx(-10 + i * 2.4, i * 2.6 - (i == 0 ? 1 : 0), -7 + i * 1.8, 10 - i * 2.4, (i + 1) * 2.6, 7 - i * 1.8, i % 2 == 0 ? st : lit); F(-9, 7.8, -2, 9, 42, 2, (x, y, z) => { double ax = Abs(x), dy = y - 31.6; bool v = ax < 2.1 && y < 42, h = Abs(dy) < 2.1 && ax < 9; if (!v && !h) return 0; bool tip = v && !h && y > 40.4 || h && !v && ax > 7.6; return z < -1.2 && (v && ax < 0.9 && y < 40 && y > 10 || h && Abs(dy) < 0.9 && ax < 7.4) ? dim : tip ? lit : Grain(x, y, z); }); F(-6, 26, -3, 6, 38, 3, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 31.6)); return Abs(q - 4.0) < 0.9 && Abs(z) < 2.6 ? (int)Floor(Atan2(y - 31.6, x) * 5) % 2 == 0 ? g.C(0x5b8a43) : g.C(0x47702f) : 0; }); Words(0, 7.4, -7, 14); }
        void Orthodox() { Foot(9, 5); Bx(-7, 4.4, -3.4, 7, 14, 3.4, st); Bx(-7.6, 14, -4, 7.6, 15.4, 4, lit); byte c = st == g.C(StoneRgb[1]) ? a.On("gold") ? gold : lit : lit; Bx(-1.5, 15, -1.5, 1.5, 43, 1.5, c); Bx(-4, 37.4, -1.3, 4, 39.8, 1.3, c); Bx(-8, 31, -1.3, 8, 33.6, 1.3, c); F(-6, 19, -1.3, 6, 29, 1.3, (x, y, z) => Abs(x) < 5 && Abs(y - 23.8 - x * 0.42) < 1.3 ? c : 0); Words(0, 13, -3.4, 12.6); }
        void Obelisk()
        {
            Foot(9, 9); Bx(-6.6, 4.4, -6.6, 6.6, 15, 6.6, st); Bx(-7.4, 15, -7.4, 7.4, 16.6, 7.4, lit); F(-5, 16.6, -5, 5, 40, 5, (x, y, z) => { double e = 4.4 - (y - 16.6) * 0.062; return Max(Abs(x), Abs(z)) < e ? Grain(x, y, z) : 0; }); Bx(-3.8, 40, -3.8, 3.8, 41.4, 3.8, lit); L(0, 0, lit, null, 41.4, 1.8, 42.4, 1.2, 43.4, 2.2, 45.6, 3.2, 48, 2.6, 48.8, 1.6, 49.4, 2.6, 50, 1.0, 51, 0.5); F(-4, 38, -4.6, 4, 50, 4.6, (x, y, z) => { double q = Sqrt(x * x + z * z), low = 40 + 3 * Sin(x * 0.9 + 1); return x > -0.6 && q < 3.6 && q > 2.4 && y > low && y < 48.6 ? dim : 0; }); Words(0, 13.4, -6.6, 12.4);
        }
        void Column() { Foot(8, 8); Bx(-6, 4.4, -6, 6, 12, 6, st); Bx(-6.8, 12, -6.8, 6.8, 13.4, 6.8, lit); L(0, 0, lit, null, 13.4, 5.6, 15, 5.6, 15, 4.8, 16, 4.8); F(-5, 16, -5, 5, 42, 5, (x, y, z) => { double q = Sqrt(x * x + z * z), t = Atan2(z, x); double e = 4.2; if (q > e) return 0; double top = 38 + 1.0 * x + 1.6 * Noise(x / 1.6 + 20, z / 1.6 + 20, seed + id); if (y > top) return 0; return q > e - 1 && Frac(t / (2 * PI) * 12) < 0.38 ? u > 1.2 ? -1 : dim : y > top - 1.2 ? lit : st; }); F(-6, 16, -6, 6, 38, 6, (x, y, z) => { double q = Sqrt(x * x + z * z), t = Atan2(z, x) + y * 0.36; return q < 5.4 && q > 3.6 && Frac(t / (2 * PI)) < 0.13 ? (int)(y * 0.8) % 2 == 0 ? g.C(0x5b8a43) : g.C(0x47702f) : 0; }); Words(0, 10.8, -6, 11.4); }
        void Book()
        {
            Foot(13, 7); F(-13, 3, -6, 13, 22, 6, (x, y, z) => { double front = -7 + (y - 4) * 0.62; return Abs(x) < 9 && z > front && z < 5 && y < 22 ? st : 0; }); byte page = g.C(0xe9e2cf), page2 = g.C(0xcfc6ae), cover = dim; double c = Cos(PI / 4), s = c; F(-14.5, 6, -9, 14.5, 32, 9, (x, y, z) => { double ly = (y - 17) * s + (z + 0.6) * c, lz = -(y - 17) * c + (z + 0.6) * s; double ax = Abs(x), bulge = 1.9 * Sin(Min(1, ax / 5.5) * PI / 2) * (1 - ax * ax / 420.0); if (Abs(ly) > 10.6 || ax > 13.8) return 0; if (lz > 0.6 && lz < 1.9) return cover; if (Abs(ly) > 9.6 || ax > 12.8 || lz > 0.6 || lz < -bulge) return 0; return lz < -bulge + Max(0.9, 1.1 / u) ? ax < 0.5 ? page2 : page : page2; });
            string text = a.Text("text"); byte keepInk = ink; ink = a.On("gold") ? g.C(0xb88a28) : g.C(0x3d372f); if (text.Contains("/")) { var two = text.Split('/', 2); BookWords(6.6, two[0]); BookWords(-6.6, two[1]); } else BookWords(6.6, text); ink = keepInk; if (!text.Contains("/")) { for (int i = 0; i < 4; i++) for (double x = -11; x < -2.4; x += 0.5 / u) if (Hash((int)(x * 2), i, seed) > 0.18) Dot(x, 22 - i * 2.6); } R(0, 24.4, 6.2, 0, 9, -9.2, 0.6, 0.6, g.C(0xa8322a));
        }
        void Dot(double x, double y) { int px = (int)Floor(x * u), py = I(y * u), pz = I(-10 * u); while (pz < 0 && p.Get(px, py, pz) == 0) pz++; if (pz < 0) p.Set(px, py, pz, ink); }
        void BookWords(double cx, string text) { var lines = Layout(text.Trim().Replace(' ', '/'), 11.4 * u, U(1), out int size); foreach (var rows in lines) { int tw = rows[0].Length, x0 = I(cx * u + tw * size / 2.0); for (int r = 0; r < rows.Length * size; r++) for (int q = 0; q < tw * size; q++) if (rows[r / size][q / size] == '#') { int px = x0 - 1 - q, py = I(21 * u) - r, pz = I(-10 * u); while (pz < I(4 * u) && p.Get(px, py, pz) == 0) pz++; if (pz < I(4 * u)) p.Set(px, py, pz, ink); } } }
        void Heart() { Foot(13, 6); double d = 2.8, cy = 19.6; F(-15, 4.4, -d - 1, 15, 38, d + 1, (x, y, z) => { double X = Abs(x) / 12.4, Y = (y - cy) / 12.4, q = Pow(X * X + Y * Y * 1.05 - 0.92, 3) - X * X * Y * Y * Y * 1.25; bool base1 = y < 9 && Abs(x) < 5.4; if (q > 0 && !base1) return 0; double q2 = Pow(Sq(X * 1.12) + Sq(Y * 1.12) * 1.05 - 0.92, 3) - Sq(X * 1.12) * Pow(Y * 1.12, 3) * 1.25; if (Abs(z) > d) return 0; return q2 > 0 ? lit : z < -d + 0.9 && !base1 ? -1 : Grain(x, y, z); }); byte rose = g.C(0xc03a3f), rose2 = g.C(0xe08a96), leaf = g.C(0x4f8a3c); for (int i = 0; i < 7; i++) { double t = PI * 0.72 + i * 0.21, x = Cos(t) * 11.4, y = cy + 1.0 + Sin(t) * 11.4; O(x + 0.2, y, -d - 0.6, 1.9, i % 2 == 0 ? rose : rose2); if (i % 2 == 0) O(x + 1.8, y - 1.8, -d - 0.2, 1.3, leaf); } Words(1.8, 24, -d, 12.4); }
        void Angel()
        {
            Foot(8.4, 7); Bx(-6.4, 4.4, -5.4, 6.4, 13, 5.4, st); Bx(-7.2, 13, -6.2, 7.2, 14.4, 6.2, lit); byte b0 = lit, b1 = st, b2 = dim; var robe = Smooth(new[] { 14.4 * u, 4.7 * u, 17 * u, 4.3 * u, 24 * u, 3.4 * u, 29 * u, 2.9 * u, 33 * u, 3.3 * u, 35.4 * u, 2.6 * u, 36.6 * u, 1.2 * u }, 5); Lathe(p, 0, 0, robe, b0, 0, (y, t) => { double k = y / u; return k < 28 && Frac(t / (2 * PI) * 9 + 0.1 * Sin(k * 0.4)) < 0.30 ? b2 : Abs(k - 29) < 0.6 ? b2 : b0; }); Ball(p, 0, 39 * u, -0.3 * u, 2.3 * u, 2.7 * u, 2.4 * u, b0); F(-3, 37, -2, 3, 43, 3.4, (x, y, z) => { double q = Sqrt(x * x + Sq(y - 39.4) * 0.8 + Sq(z - 0.4)); return q < 2.9 && (z > -0.4 || y > 40.8) ? b2 : 0; }); foreach (int s in new[] { -1, 1 }) p.Set(s > 0 ? I(0.8 * u) : -I(0.8 * u) - 1, I(39 * u), I(-2.7 * u), b2);
            // hands together in prayer, wings behind
            foreach (int s in new[] { -1, 1 }) { R(s * 3.0, 33.4, 0, s * 3.6, 28.8, -2.2, 1.15, 1.05, b1); R(s * 3.6, 28.8, -2.2, s * 0.6, 32.4, -4.6, 1.05, 0.7, b1); double zw = Max(1.2, 0.51 / u); F(s > 0 ? 0.8 : -13, 17, 2.6 - zw, s > 0 ? 13 : -0.8, 45, 2.6 + zw, (x, y, z) => { double ax = Abs(x) - 0.8, top = 35 + 9.4 * Sin(Clamp(ax / 9.4, 0, 1) * PI * 0.62), low = 34 - ax * 1.85 - 1.2 * Abs(Sin(ax * 1.25)) + Max(0, ax - 9) * 5; low = Max(low, 17.4); if (y > top || y < low || ax > 11.6) return 0; double th = 1.15 - ax * 0.05; if (Abs(z - 2.6) > Max(0.501 / u, th)) return 0; return y > top - 1.6 ? b0 : Frac(ax * 0.55 + (top - y) * 0.03) < 0.26 ? b2 : y > top - 6 && Frac(y * 0.4) < 0.3 ? b2 : b1; }); } R(0, 31.8, -4.6, 0, 34.6, -5, 0.9, 0.6, b0); for (int q = 0, hy = I(44 * u); q < 4 * U(1); q++) for (double t = 0; t < 2 * PI; t += 0.2 / u) p.Set((int)Floor(Cos(t) * (3.2 * u - q * 0.25)), hy, (int)Floor(Sin(t) * (3.2 * u - q * 0.25)), gold); if (u > 0.8) R(0, 41, 1.4, 0, 44, 2.5, 0.4, 0.4, gold); Words(0, 11.6, -5.4, 12);
        }
        void Chest() { double w = 11, d = 20; Bx(-w - 3, -1, -d - 3, w + 3, 2, d + 3, dim); Bx(-w, 2, -d, w, 17, d, st); Bx(-w - 2, 17, -d - 2, w + 2, 19, d + 2, lit); Bx(-w - 1, 19, -d - 1, w + 1, 20.4, d + 1, st); for (int q = 0; q < 4; q++) { var keep = p; p = keep.At(0, 0, 0, q); double e = q % 2 == 0 ? w : d, z = q % 2 == 0 ? d : w; int n = q % 2 == 0 ? 2 : 4; for (int i = 0; i < n; i++) { double cx = (i - (n - 1) / 2.0) * 2 * e / n, hw = e / n - 1.2; F(cx - hw, 4, -z, cx + hw, 15.4, -z + 1, (x, y, zz) => { double ax = Abs(x - cx); bool inn = y < 10 || Sqrt(Sq(ax + hw * 0.6) + Sq(y - 10)) < hw * 1.6; return inn ? -1 : 0; }); F(cx - hw, 4, -z + 1, cx + hw, 15.4, -z + 2, (x, y, zz) => { double ax = Abs(x - cx); bool inn = y < 10 || Sqrt(Sq(ax + hw * 0.6) + Sq(y - 10)) < hw * 1.6; return inn ? dim : 0; }); O(cx, 9, -z + 0.8, 1.5, a.On("gold") ? gold : lit); } p = keep; } TopWords(20.4, d, 2 * w - 2); }
        void Slab() { double w = 10, d = 19; Bx(-w - 1.4, -1, -d - 1.4, w + 1.4, 1.6, d + 1.4, dim); Bx(-w, 1.6, -d, w, 4.4, d, st); Bx(-w + 1, 4.4, -d + 1, w - 1, 5, d - 1, lit); F(-w, 5, -d, w, 6.6, d, (x, y, z) => { double zz = z - 7; bool cr = Abs(x) < 1.5 && z > -12 && z < 16 || Abs(z - 8) < 1.5 && Abs(x) < 6; double q = Sqrt(x * x + Sq(z - 8)); return cr || Abs(q - 4.0) < 0.8 ? st : zz > 99 ? st : 0; }); TopWords(5, d - 24, 2 * w - 3); }
        // text lying on the top, read from the front
        void TopWords(double y, double z, double width) { var lines = Layout(a.Text("text"), width * u, U(1.4), out int size); int z0 = I((z - 5) * u); foreach (var rows in lines) { int tw = rows[0].Length, x0 = I(tw * size / 2.0); for (int r = 0; r < rows.Length * size; r++) for (int q = 0; q < tw * size; q++) if (rows[r / size][q / size] == '#') { int yy = I(y * u) + 2; while (yy > 0 && p.Get(x0 - 1 - q, yy, z0 - r) == 0) yy--; if (yy > 0) p.Set(x0 - 1 - q, yy, z0 - r, ink); } z0 -= (rows.Length + 2) * size; } }
        void Knight()
        {
            string keepText = a.Text("text"); double w = 11, d = 21; Bx(-w - 3, -1, -d - 3, w + 3, 2, d + 3, dim); Bx(-w, 2, -d, w, 14, d, st); Bx(-w - 1.6, 14, -d - 1.6, w + 1.6, 16.4, d + 1.6, lit); for (int q = 0; q < 4; q++) { var keep = p; p = keep.At(0, 0, 0, q); double e = q % 2 == 0 ? w : d, z = q % 2 == 0 ? d : w; int n = q % 2 == 0 ? 1 : 3; for (int i = 0; i < n; i++) { double cx = (i - (n - 1) / 2.0) * 2 * e / n, hw = e / n - 1.2; if (q == 0) { Bx(cx - hw, 3.6, -z, cx + hw, 12.6, -z + 1, 0); Bx(cx - hw, 3.6, -z + 1, cx + hw, 12.6, -z + 2, dim); continue; } Bx(cx - hw, 3.6, -z, cx + hw, 12.6, -z + 1, 0); Bx(cx - hw, 3.6, -z + 1, cx + hw, 12.6, -z + 2, dim); F(cx - 3, 4, -z - 0.4, cx + 3, 12.4, -z + 1.6, (x, y, zz) => { double ax = Abs(x - cx), yy = y - 8.4; bool sh = yy > 0 ? ax < 2.9 && yy < 3.6 : ax < 2.9 * Sqrt(Max(0, 1 + yy / 4.2)); return sh ? ax < 0.7 || Abs(yy - 0.8) < 0.7 ? a.On("gold") ? gold : lit : st : 0; }); } p = keep; }
            byte b0 = lit, b1 = st, b2 = dim; double y0 = 16.4; Bx(-5, y0, 12, 5, y0 + 2.4, 19.4, b1); foreach (int s in new[] { -1, 1 }) { R(s * 2.2, y0 + 2.4, -13, s * 2.5, y0 + 2.6, 0, 1.5, 2.1, b0); R(s * 2.2, y0 + 2.4, -13, s * 2.6, y0 + 5.4, -14, 1.4, 1.1, b0); O(s * 2.3, y0 + 3.4, -6.4, 1.9, b1); } F(-5.6, y0, -4, 5.6, y0 + 6.4, 11, (x, y, z) => { double v = (z + 4) / 15, e = 4.1 + 1.0 * v; double q = Sq(x / e) + Sq((y - y0 - 1.4) / 3.9); return q < 1 && y >= y0 ? z < 2 ? Frac((x + 20) * 0.45) < 0.3 ? b2 : b0 : Abs(z - 2.4) < 0.7 ? b2 : b0 : 0; }); foreach (int s in new[] { -1, 1 }) { R(s * 5.2, y0 + 2.6, 9.4, s * 5.6, y0 + 3.0, 4, 1.5, 1.35, b0); R(s * 5.6, y0 + 3.0, 4, s * 0.8, y0 + 6.2, 6.6, 1.3, 0.9, b0); O(s * 5.2, y0 + 3.2, 10, 2.0, b1); } R(0, y0 + 5.6, 6.4, 0, y0 + 8.8, 8.4, 1.1, 0.7, b0);
            Ball(p, 0, (y0 + 5.0) * u, 14.4 * u, 2.8 * u, 2.9 * u, 3.1 * u, b0); F(-3.4, y0 + 2, 11, 3.4, y0 + 9, 18.4, (x, y, z) => { double q = Sqrt(x * x + Sq(y - y0 - 5) + Sq(z - 14.4)); bool face = Abs(x) < 1.7 && y > y0 + 6 && z > 12.8 && z < 16.4; return q < 3.5 && !face && q > 2.4 ? b1 : 0; }); foreach (int s in new[] { -1, 1 }) p.Set(s > 0 ? I(0.8 * u) : -I(0.8 * u) - 1, I((y0 + 7.7) * u), I(15 * u), b2); Bx(-0.8, y0 + 7.6, 13.6, 0.8, y0 + 8.6, 14.4, b0); R(-7.2, y0 + 1, 8, -6.4, y0 + 1, -10, 0.9, 0.6, b2); Bx(-9, y0, 5.4, -5, y0 + 1.6, 6.6, a.On("gold") ? gold : b2); // a hound at the feet
            Ball(p, 0, (y0 + 2) * u, -17.4 * u, 4.4 * u, 2.4 * u, 2.2 * u, b1); O(4.2, y0 + 3.6, -17.8, 1.8, b1); R(5.2, y0 + 3.2, -18.4, 6.6, y0 + 2.8, -19, 1.0, 0.8, b1); foreach (double q in new[] { 3.4, 4.8 }) R(q, y0 + 4.6, -17, q, y0 + 6, -16.8, 0.6, 0.5, b2); if (keepText.Length > 0) Words(0, 11.4, -d, 2 * w - 4);
        }
        void Crypt()
        {
            double w = 17, d = 19; Bx(-w - 4, -1, -d - 5, w + 4, 2, d + 3, dim); Bx(-w - 2.6, 2, -d - 3.6, w + 2.6, 4, d + 1.6, st); F(-w, 4, -d, w, 32, d, (x, y, z) => { double row = y / 4.6; int i = (int)Floor(row); double along = Abs(Abs(x) - w) < 1.1 ? z : x, q = along / 9 + (i & 1) * 0.5 + 9; if (u > 0.7 && (Frac(row) * 4.6 * u < 1 || Frac(q) * 9 * u < 1)) return joint; double k = Hash((int)Floor(q), i, seed); return k < 0.25 ? dim : k > 0.8 ? lit : st; }); Bx(-w + 3, 4, -d + 3, w - 3, 30, d - 3, 0); Bx(-w - 1.6, 32, -d - 2.6, w + 1.6, 35, d + 1, lit); int rows = Max(3, U(11)); for (int i = 0; i < rows; i++) { double e = (w + 1.6) * (1 - i / (double)rows); Bx(-e, 35 + i / u, -d - 2.6, e, 35 + (i + 1) / u, d + 1, i % U(2.2) == 0 ? dim : st); Bx(-Max(0.5, e - 2), 35 + i / u, -d - 2.6, Max(0.5, e - 2), 35 + (i + 1) / u, -d - 1.4, i < 2 ? lit : (byte)0); } foreach (int s in new[] { -1, 1 }) foreach (double x in new[] { 8.4, 15 }) { L(s * x, -d - 1.0, lit, null, 4, 2.4, 5.4, 2.4, 5.4, 1.7, 29.4, 1.5, 29.4, 2.4, 32, 2.6); }
            F(-5.4, 4, -d - 0.6, 5.4, 25, -d + 3, (x, y, z) => { double ax = Abs(x); bool o = y < 19 || Sqrt(x * x + Sq(y - 19)) < 5.3, i = ax < 4.2 && (y < 19 || Sqrt(x * x + Sq(y - 19)) < 4.2); return i ? z < -d + 1 ? -1 : ax < 0.3 || Frac((ax + 0.2) * 0.7) < 0.35 || Abs(y - 12) < 0.7 ? iron : black : o ? lit : 0; }); foreach (int s in new[] { -1, 1 }) Bx(s * 1.0 - 0.5, 13.4, -d + 0.4, s * 1.0 + 0.5, 15, -d + 1.4, gold); F(-3, 36, -d - 3, 3, 43, -d - 1, (x, y, z) => Abs(x) < 0.8 && y < 43 && y > 36.6 || Abs(y - 40.4) < 0.8 && Abs(x) < 2.4 ? a.On("gold") ? gold : lit : 0); Bx(-1, 45, -d - 2.2, 1, 52, -d - 0.4, lit); Bx(-3, 48, -d - 2, 3, 49.8, -d - 0.6, lit); foreach (int s in new[] { -1, 1 }) L(s * (w + 1), -d - 3.6, lit, null, 4, 2.4, 6, 2.4, 6, 1.2, 8, 1.4, 11, 2.8, 13, 2.6, 13.6, 1.4, 14.6, 0.6); Words(0, 34.4, -d - 2.6, 2 * w - 4); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 2; i++) { double z = -6 + i * 13; F(s > 0 ? w - 3.2 : -w - 0.4, 12, z - 2, s > 0 ? w + 0.4 : -w + 3.2, 25, z + 2, (x, y, zz) => { double az = Abs(zz - z); return az < 1.9 && (y < 21 || Sqrt(az * az + Sq(y - 21)) < 1.9 * 1.4) ? Abs(x) < w - 1.4 && Abs(x) > w - 2.4 ? g.C(0x4a6f9a) : -1 : 0; }); }
        }
        void Wooden() { p.Beam(-U(1.4), -U(2), -U(1.2), U(1.4), I(34 * u), U(1.2), wood); p.Beam(-I(10 * u), I(23 * u), -U(1.2) - 1, I(10 * u), I(23 * u) + U(2.8), U(1.2) - 1, wood); foreach (int s in new[] { -1, 1 }) R(s * 2.4, 22.4, -1.9, -s * 2.4, 26.4, -1.9, 0.6, 0.6, g.C(0xb39a6b)); var keep = ink; ink = black; string t = a.Text("text"); if (t.Length > 0 && Letters(t.Split('/')[0])[0].Length <= 18 * u) { Bx(-10, 27.4, -2.2, 10, 36, -1.2, wood[2]); Words(0, 35, -2.4, 18); } ink = keep; foreach (int s in new[] { -1, 1 }) O(s * 3.4, 1, -1, 2.2, dim); O(0, 1, -2.6, 2.4, st); }
        void Coffin()
        {
            double Y(double z) => z > 8 ? 9 - (z - 8) * 0.32 : 9 - (8 - z) * 0.15; Bx(-5, -1, -15, 5, 2, -12, wood[2]); Bx(-7, -1, 11, 7, 2, 14, wood[2]); F(-10, 2, -21, 10, 11, 21, (x, y, z) => { double e = Y(z) - (y < 4 ? 0.7 : 0); if (Abs(x) > e) return 0; bool shell = Abs(x) > e - 1.4 || Abs(z) > 19.6 || y < 3.4; if (!shell) return y > 8 ? -1 : y > 6 ? 0 : 0; return y > 10 ? wood[1] : Abs(y - 6.4) < 0.4 ? wood[2] : wood[0]; }); byte vel = g.C(0x8c2436), vel2 = g.C(0x6f1b2a); F(-9, 3.4, -20, 9, 6, 20, (x, y, z) => Abs(x) < Y(z) - 1.4 && Abs(z) < 19.6 ? y > 5 && ((int)Floor(x * 0.6 + 20) + (int)Floor(z * 0.6 + 40)) % 4 == 0 ? vel2 : vel : 0); double c = 0.32; F(-15, 9, -21, 14, 19, 21, (x, y, z) => { double lx = (x + 5.5) * Cos(c) + (y - 13) * Sin(c), ly = -(x + 5.5) * Sin(c) + (y - 13) * Cos(c); double e = Y(z); if (Abs(lx) > e || Abs(ly) > 1.0 && (ly < 0 || ly > 2 || Abs(lx) > e - 2 || Abs(z) > 18)) return 0; if (ly > 1 + 1 - 1.0 / u) { double q = z - 4; return Abs(lx) < 1.0 && q > -12 && q < 12 || Abs(q - 5) < 1.0 && Abs(lx) < 4.4 ? gold : wood[1]; } return ly > 0.4 ? wood[1] : wood[0]; }); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) { double z = -12 + i * 11; Bx(s > 0 ? Y(z) - 0.4 : -Y(z) - 1, 6, z - 1.8, s > 0 ? Y(z) + 1 : -Y(z) + 0.4, 7.2, z + 1.8, gold); }
        }

        void Lights(bool flat, int k)
        {
            if (k == 16 || k == 14) { if (k == 14) return; } byte wax = g.C(0xf0e6cc), fire = g.C(0xf6b13a), fire2 = g.C(0xfbe07a), leaf = g.C(0x4f8a3c); void Candle(double x, double y, double z, double h) { Bx(x - 1.4, y, z - 1.4, x + 1.4, y + 0.8, z + 1.4, iron); Bx(x - 0.8, y + 0.8, z - 0.8, x + 0.8, y + h, z + 0.8, wax); Bx(x - 0.5, y + h, z - 0.5, x + 0.5, y + h + 1.4, z + 0.5, fire); Bx(x - 0.3, y + h + 1.4, z - 0.3, x + 0.3, y + h + 2, z + 0.3, fire2); }
            if (flat) { Candle(-12.6, 0, -22, 5); Candle(-9.4, 0, -23.6, 3.4); Bunch(12, 0, -22.4); } else { Candle(-10.6, 0, 8, 5); Candle(-11.4, 0, 4, 3); Bunch(11, 0, 7); }
        }
        void Bunch(double x, double y, double z) { int[] col = { 0xd8443c, 0xf0c24a, 0xe88fb0, 0xf2efe6 }; byte leaf = g.C(0x4f8a3c), pot = g.C(0xa8623f); L(x, z, pot, null, y, 1.7, y + 3.4, 2.4, y + 4, 2.6); for (int i = 0; i < 6; i++) { double t = i * 1.05 + id, q = i == 0 ? 0 : 1.9, h = 3.4 + 1.6 * Hash(i, id, seed); R(x, y + 3, z, x + Cos(t) * q, y + 4 + h, z + Sin(t) * q, 0.5, 0.5, leaf); O(x + Cos(t) * q, y + 4.4 + h, z + Sin(t) * q, 1.15, g.C(col[(i + id) % 4])); } }
        void Fence(double X, double Z)
        {
            int f = a["fence"]; double h = f == 1 ? 15 : f == 2 ? 7 : 10; for (int q = 0; q < 4; q++) { p = g.At(0, 0, 0, q); double e = q % 2 == 0 ? X : Z, d = q % 2 == 0 ? Z : X; double gate = q == 0 ? 6.4 : 0; if (f == 1) { double step = Max(2.4, 3 / u); foreach (double y in new[] { 2.4, 11.4 }) { Bx(-e, y, -d - 0.5, -gate, y + 1, -d + 0.5, iron); Bx(gate, y, -d - 0.5, e, y + 1, -d + 0.5, iron); } int n = I(2 * e / step); for (int i = 0; i <= n; i++) { double x = -e + 2 * e * i / n; if (Abs(x) < gate) continue; Bx(x - 0.45, 0, -d - 0.45, x + 0.45, h - 1, -d + 0.45, iron); Bx(x - 0.8, h - 2.4, -d - 0.45, x + 0.8, h - 1.4, -d + 0.45, iron); } if (gate > 0) foreach (int s in new[] { -1, 1 }) { Bx(s * gate - 1.6, 0, -d - 1.6, s * gate + 1.6, h + 1, -d + 1.6, st); Bx(s * gate - 2.2, h + 1, -d - 2.2, s * gate + 2.2, h + 2.4, -d + 2.2, lit); O(s * gate, h + 4, -d, 1.7, lit); } Bx(-e - 1.4, 0, -d - 1.4, -e + 1.4, h + 1, -d + 1.4, st); Bx(-e - 2, h + 1, -d - 2, -e + 2, h + 2.4, -d + 2, lit); } else if (f == 2) { F(-e, 0, -d - 1.6, e, h, -d + 1.6, (x, y, z) => { if (Abs(x) < gate) return 0; if (y > h - 1.4) return lit; double row = y / 2.6; int i = (int)row; double c = x / 6 + (i & 1) * 0.5 + 40; return u > 0.8 && (Frac(row) * 2.6 * u < 1 || Frac(c) * 6 * u < 1) ? joint : Hash((int)c, i, seed) < 0.3 ? dim : st; }); } else { int n = Max(1, I(2 * e / 15)); for (int i = 0; i <= n; i++) { double x = -e + 2 * e * i / n; L(x, -d, st, null, 0, 1.9, 1.4, 1.9, 1.4, 1.3, 8, 1.2, 8, 1.8, 9, 1.8, 10.4, 0.8); if (i == n || q == 0 && Abs(x + e / n) < 7.6) continue; double l = 2 * e / n; for (double v = 0; v < 1; v += 0.4 / (l * u)) { int px = I((x + l * v) * u), py = I((7.6 - 4.4 * Sin(v * PI)) * u); p.Set(px, py, I(-d * u), iron); p.Set(px, py - 1, I(-d * u), iron); } } } } p = g;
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
