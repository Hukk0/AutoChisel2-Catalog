using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CabinetGenerator : IShapeGenerator
{
    public string Name => "Cabinets";
    public string DisplayName => Lang.L("Cabinets, sideboards, showcases", "Шкафы, буфеты и витрины");
    public string Description => Lang.L(
        "Rich case furniture: a secretary with mirrors, a roll-top desk, a bombe commode, an armoire, a dresser with plates, a china cabinet, a sideboard, a library bookcase, an apothecary cabinet, a cabinet of curiosities, a dressing table, a hall stand, Japanese chests and shelves, a museum showcase, a plant stand, a treasure chest and a safe. The style sets the top, the corners, the feet and the carving, and each of them can be chosen apart. Doors open, things inside.",
        "Богатая корпусная мебель: секретер с зеркалами, бюро с крышкой-шторкой, пузатый комод, платяной шкаф, буфет с посудой, горка с фарфором, сервант, библиотечный шкаф, аптечный шкаф, кабинет редкостей, туалетный столик, прихожая, японские комоды и полки, музейная витрина, этажерка для цветов, сундук с сокровищами и сейф. Стиль задаёт верх, углы, ножки и резьбу, но каждую часть можно выбрать отдельно. Дверцы открываются, внутри вещи.");

    static readonly string[] Kinds = {
        "Secretary|Secretary with mirrors|Секретер с зеркалами", "RollTop|Roll-top desk|Бюро с крышкой-шторкой", "Commode|Bombe commode|Пузатый комод", "Armoire|Armoire|Платяной шкаф", "Hutch|Dresser with plates|Буфет с посудой", "China|China cabinet|Горка с фарфором", "Sideboard|Sideboard with a mirror|Сервант с зеркалом",
        "Bookcase|Library bookcase|Библиотечный шкаф", "Apothecary|Apothecary cabinet|Аптечный шкаф", "Curiosity|Cabinet of curiosities|Кабинет редкостей", "Vanity|Dressing table|Туалетный столик", "Hallstand|Hall stand|Прихожая с вешалкой", "Tansu|Japanese chest, tansu|Японский комод тансу", "Kaidan|Japanese step chest|Японский шкаф-лестница",
        "Chigaidana|Japanese staggered shelves|Японские ступенчатые полки", "Showcase|Museum showcase|Музейная витрина", "Plants|Plant stand|Этажерка для цветов", "Treasure|Treasure chest|Сундук с сокровищами", "Safe|Safe|Сейф" };
    static readonly string[] Styles = { "Auto|By the kind|По предмету", "Country|Country|Деревенский", "Gothic|Gothic|Готика", "Renaissance|Renaissance|Ренессанс", "Baroque|Baroque|Барокко", "Empire|Empire|Ампир", "Nouveau|Art Nouveau|Модерн", "Deco|Art Deco|Ар-деко", "Folk|Painted folk|Народный расписной" };
    static readonly string[] Tops = { "Auto|By the style|По стилю", "Plain|Plain board|Простая доска", "Cornice|Cornice|Карниз", "Gallery|Gallery of spindles|Галерейка с балясинами", "Pediment|Triangular pediment|Треугольный фронтон", "Broken|Broken pediment|Разорванный фронтон", "Bonnet|Arched top|Арочный верх", "Pinnacles|Battlements, pinnacles|Зубцы и пинакли", "Steps|Steps|Ступени", "Wave|Flowing line|Плавная волна", "Crest|Carved sun|Резное солнце" };
    static readonly string[] Corners = { "Auto|By the style|По стилю", "None|Plain|Простые", "Pilasters|Fluted pilasters|Каннелированные пилястры", "Turned|Turned columns|Точёные колонки", "Twisted|Twisted columns|Витые колонки", "Buttress|Gothic buttresses|Готические контрфорсы" };
    static readonly string[] FeetList = { "Auto|By the style|По стилю", "None|None|Без ножек", "Plinth|Plinth|Цоколь", "Blocks|Blocks|Кубики", "Buns|Balls|Шары", "Brackets|Cut plinth|Фигурный цоколь", "Cabriole|Curved legs|Гнутые ножки", "Paws|Lion paws|Львиные лапы", "Tapered|Thin tapered legs|Тонкие конусные" };
    static readonly string[] Panels = { "Auto|By the style|По стилю", "Flat|Flat|Гладкие", "Raised|Raised|Выпуклые", "Diamond|Diamond points|Гранёные ромбы", "Lancet|Gothic arches|Готические арки", "Linen|Linenfold|Складки полотна", "Arcade|Round arches|Круглые арки", "Medallion|Medallion|Медальон", "Vine|Vine|Лоза", "Bouquet|Painted bouquet|Расписной букет", "Lily|Lilies|Лилии", "Fan|Sun rays|Лучи солнца", "Lattice|Lattice|Решётка", "Slats|Slats|Рейки" };
    static readonly string[] Woods = { "Auto|As usual|Как обычно", "Walnut|Walnut|Орех", "Oak|Oak|Дуб", "Mahogany|Mahogany|Красное дерево", "Cherry|Cherry|Вишня", "Pine|Pine|Сосна", "Ebony|Ebony|Чёрное дерево", "White|White paint|Белая краска", "Green|Green paint|Зелёная краска", "Blue|Blue paint|Синяя краска", "Lacquer|Red lacquer|Красный лак", "Black|Black lacquer|Чёрный лак", "Grey|Grey paint|Серая краска" };
    static readonly int[] WoodRgb = { 0x7d5537, 0xa97a47, 0x7c3b2a, 0xa35a36, 0xc79c62, 0x3a3030, 0xe4ddcd, 0x5d7d5c, 0x4a6c92, 0x9c2f28, 0x2c2b30, 0x90959a };
    static readonly string[] Metals = { "Auto|As usual|Как обычно", "Brass|Brass|Латунь", "Gold|Gold|Золото", "Iron|Black iron|Чёрное железо", "Silver|Silver|Серебро", "Copper|Copper|Медь" };
    static readonly int[] MetalRgb = { 0xb99343, 0xe0b54a, 0x3b3c42, 0xc3c9d0, 0xb4704a };
    static readonly string[] Accents = { "Auto|As usual|Как обычно", "Blue|Blue|Синий", "Red|Red|Красный", "Green|Green|Зелёный", "Yellow|Yellow|Жёлтый", "Violet|Violet|Фиолетовый", "Rose|Rose|Розовый", "Turquoise|Turquoise|Бирюзовый", "Black|Black|Чёрный" };
    static readonly int[] AccentRgb = { 0x35609f, 0xa8322c, 0x3e7a4b, 0xd8a838, 0x74508e, 0xcf7f8c, 0x3b9a98, 0x35353c };
    static readonly string[] Exhibits = { "Auto|By the random seed|По случайному числу", "Crown|Crown|Корона", "Diamond|Diamond|Бриллиант", "Vase|Ancient vase|Древняя ваза", "Skull|Skull|Череп", "Crystal|Crystals|Кристаллы", "Goblet|Goblet|Кубок", "Ammonite|Ammonite|Аммонит", "Globe|Globe|Глобус", "Coral|Coral|Коралл", "Book|Old book|Старая книга", "Clock|Clock|Часы", "Egg|Dragon egg|Яйцо дракона", "Mask|Pharaoh's mask|Маска фараона" };
    static readonly string[] DoorList = { "Auto|As usual|Как обычно", "Closed|Closed|Закрыты", "One|One is open|Одна открыта", "Open|Open|Открыты" };
    static readonly string[] Panes = { "None|Empty, the things are seen|Пустые, видно вещи", "Glass|Panes of their own colour|Стёкла отдельного цвета" };
    //                                    secr roll comm armo hutch china side book apoth curio vani hall tansu kaid chig show plan trea safe
    static readonly int[] Usual =       { 200, 200, 230, 180, 180, 210, 180, 160, 175, 200, 210, 190, 200, 190, 210, 200, 200, 260, 230 };
    // the top, the corners, the feet, the panels of every style and of a piece whose style was not chosen
    static readonly int[][] Sets = { new[] { 2, 1, 5, 2 }, new[] { 7, 5, 2, 4 }, new[] { 2, 3, 4, 3 }, new[] { 5, 4, 4, 2 }, new[] { 4, 2, 7, 7 }, new[] { 9, 1, 6, 10 }, new[] { 8, 1, 2, 11 }, new[] { 10, 1, 5, 9 } };
    static readonly int[][] Own = { new[] { 3, 1, 5, 2 }, new[] { 2, 1, 2, 2 }, new[] { 1, 1, 6, 7 }, new[] { 6, 1, 4, 2 }, new[] { 2, 1, 5, 2 }, new[] { 5, 1, 5, 2 }, new[] { 5, 3, 4, 6 }, new[] { 4, 2, 2, 2 }, new[] { 2, 1, 2, 1 }, new[] { 3, 4, 4, 3 }, new[] { 9, 1, 6, 10 }, new[] { 9, 1, 3, 10 }, new[] { 1, 1, 2, 1 }, new[] { 1, 1, 2, 1 }, new[] { 1, 1, 3, 12 }, new[] { 1, 1, 8, 1 }, new[] { 1, 1, 3, 12 }, new[] { 1, 1, 4, 1 }, new[] { 1, 1, 3, 1 } };
    // the wood, the metal, the accent colour of every piece; the wood and the metal of every style
    static readonly int[] KindWood = { 0, 1, 2, 0, 4, 3, 0, 2, 1, 5, 6, 1, 3, 0, 9, 2, 7, 0, 0 }, KindMetal = { 0, 0, 1, 1, 2, 0, 1, 0, 0, 1, 1, 0, 2, 2, 1, 0, 0, 2, 0 }, KindAccent = { 2, 2, 5, 1, 0, 0, 1, 1, 2, 1, 5, 2, 1, 0, 6, 1, 6, 4, 2 }, StyleWood = { 4, 1, 0, 0, 2, 3, 5, 8 }, StyleMetal = { 2, 2, 0, 1, 1, 4, 3, 2 };
    static readonly int[] Like = { 3, 1, 4, 4, 1, 4, 3, 5, 1, 4, 6, 6, 1, 1, 1, 5, 6, 1, 5 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Piece", "Предмет", Kinds), Slider("size", "Size, % (100: as in life, carving from 160)", "Размер, % (100: как в жизни, резьба от 160)", 100, 30, 500), Slider("wide", "Width, %", "Ширина, %", 100, 60, 220), Menu("style", "Style", "Стиль", Styles),
        Menu("top", "Top", "Верх", Tops), Menu("corners", "Corners", "Углы", Corners), Menu("feet", "Feet", "Ножки", FeetList), Menu("panel", "Panels, carving", "Филёнки, резьба", Panels),
        Menu("wood", "Wood or paint", "Дерево или краска", Woods), Menu("metal", "Handles and fittings", "Ручки и накладки", Metals), Menu("accent", "Cloth, painting, china", "Ткань, роспись, фарфор", Accents),
        Menu("doors", "Doors", "Дверцы", DoorList), Menu("exhibit", "In the showcase", "В витрине", Exhibits), Menu("panes", "Glass doors", "Стеклянные дверцы", Panes), Check("things", "Things inside and on it", "Вещи внутри и сверху", true), Slider("seed", "Random seed", "Случайное число", 1, 1, 9999) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Joiner(new Args(p, Parameters)).Build();

    // One unit is 1/32 of a block in life size, so 200 % makes it one voxel. The front of the furniture looks to -z, +x is on the left of the viewer.
    sealed class Joiner
    {
        readonly Args a; Pen g = new Pen(); readonly int kind, seed, style, top, post, feet, panel, doors, metal; readonly double u, ex; readonly bool things, panes, rich;
        readonly byte[] W, D, many, leather, bloom; readonly byte m0, m1, m2, c0, c1, c2, field, field1, glass, mirror, mirror1, white, cream, ink, dark, leaf, leaf1, gold, gold1, gold2, black, clay, wax, flame, marble, marble1, bone, soil;

        public Joiner(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; ex = a["wide"] / 100.0; u = (a["size"] > 0 ? a["size"] : Usual[kind]) / 200.0; things = a.On("things"); panes = a["panes"] == 1; doors = a["doors"];
            style = a["style"]; int[] set = style == 0 ? Own[kind] : Sets[style - 1]; if (style == 0) style = Like[kind];
            top = a["top"] > 0 ? a["top"] : set[0]; post = a["corners"] > 0 ? a["corners"] : set[1]; feet = a["feet"] > 0 ? a["feet"] : set[2]; panel = a["panel"] > 0 ? a["panel"] : set[3]; rich = style == 4 || style == 5 || style == 7;
            int own = a["style"], wood = a["wood"] > 0 ? a["wood"] - 1 : own > 0 ? StyleWood[own - 1] : KindWood[kind], accent = a["accent"] > 0 ? a["accent"] - 1 : KindAccent[kind]; metal = a["metal"] > 0 ? a["metal"] - 1 : own > 0 ? StyleMetal[own - 1] : KindMetal[kind];
            int w = kind == 18 && a["wood"] == 0 ? 0x3e4b49 : WoodRgb[wood]; bool pale = wood == 6, night = wood == 5 || wood == 10; W = g.Wood(w); D = g.Wood(Tint(w, pale ? 0.80 : night ? 0.70 : 0.70)); field = g.C(Tint(w, pale ? 0.95 : night ? 1.25 : 1.12)); field1 = g.C(Tint(w, pale ? 1.05 : night ? 1.55 : 1.28));
            int m = MetalRgb[metal]; m0 = g.C(m); m1 = g.C(Tint(m, metal == 2 ? 1.5 : 1.2)); m2 = g.C(Tint(m, 0.72)); int c = AccentRgb[accent]; c0 = g.C(c); c1 = g.C(Tint(c, 1.24)); c2 = g.C(Tint(c, 0.72));
            glass = g.C(0xbfdde4); mirror = g.C(0xbccad2); mirror1 = g.C(0xdbe6ea); white = g.C(0xf1eee6); cream = g.C(0xe6d9b8); ink = g.C(0x352a22); dark = g.C(0x211e20); leaf = g.C(0x4f7f3f); leaf1 = g.C(0x6b9c50); gold = g.C(0xdcae42); gold1 = g.C(0xf2cf6b); gold2 = g.C(0xb8872f); black = g.C(0x2a2a2f); clay = g.C(0xb7694a); wax = g.C(0xf3e9cf); flame = g.C(0xffc241); marble = g.C(0xd9d3c8); marble1 = g.C(0xb9b1a6); bone = g.C(0xe2d8bf); soil = g.C(0x523a2a);
            many = new byte[8]; for (int i = 0; i < 8; i++) many[i] = i == 0 ? c0 : g.C(AccentRgb[(accent + i * 3) % 8]); bloom = new byte[6]; { int k = 0; if (accent != 2 && accent != 7) bloom[k++] = c0; foreach (int i in new[] { 1, 3, 5, 4, 0, 6 }) if (k < 5 && i != accent) bloom[k++] = g.C(AccentRgb[i]); bloom[5] = white; }
            leather = Array.ConvertAll(new[] { 0x7a3328, 0x3b5a46, 0x2f4668, 0x8a6a3c, 0x54382a, 0x9a8a68, 0x5f3a55, 0x2f2f35 }, q => g.C(q));
        }
        static int I(double v) => (int)(v >= 0 ? Ceiling(v - 0.5) : Floor(v + 0.5));   // halves go to the middle: left and right stay alike
        static int Mod(int v, int m) => (v % m + m) % m;
        static double Frac(double v) => v - Floor(v);
        static double Mix(double p, double q, double t) => p + (q - p) * t;
        double Px => 1 / u;                                                         // one voxel in units
        double Any(int i, int j) => Hash(i, j, seed);
        double Snap(double v) => Floor(v * u * 2 + 0.5) / 2 / u;                    // the middle or the edge of a voxel
        double Even(double v) => Max(1, I(v * u)) / u;                              // a whole number of voxels
        /// <summary>A small plate, its middle is at (x, y) and both halves are alike; it stands out from z by d.</summary>
        void Sym(double x, double y, double z, double w, double h, double d, byte c)
        {
            (int, int) Span(double mid, double size) { int m2 = (int)Floor(mid * u * 2 + 0.5), n = Max(1, I(size * u)); if (((m2 ^ n) & 1) != 0) n += n < 2 || size * u > n ? 1 : -1; return ((m2 - n) / 2, (m2 + n) / 2); }
            var (ax, bx) = Span(x, w); var (ay, by) = Span(y, h); int bz = I(z * u); g.Box(ax, ay, bz - Max(1, I(d * u)), bx, by, bz, c);
        }
        /// <summary>The place of one of n cells between two edges. Neighbours share one voxel, the gap between them.</summary>
        (double, double) Cell(double lo, double hi, int i, int n) { int p = I(lo * u), t = I(hi * u) - p - 1; return ((p + I(i * (double)t / n)) / u, (p + I((i + 1.0) * t / n) + 1) / u); }
        void Disc(double x, double y, double z, double r, double d, Func<double, double, int> f) { x = Snap(x); y = Snap(y); int bz = I(z * u); double k = Max(1, I(d * u)); g.Fill((x - r) * u - 1, (y - r) * u - 1, bz - k, (x + r) * u + 1, (y + r) * u + 1, bz, (px, py, pz) => { double p = px / u - x, q = py / u - y, w = Sqrt(p * p + q * q); return w > r ? 0 : f(w, Atan2(q, Abs(p))); }); }
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Box(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), c); }
        void Bm(double x0, double y0, double z0, double x1, double y1, double z1, byte[] w) { int ax = I(x0 * u), ay = I(y0 * u), az = I(z0 * u); g.Beam(ax, ay, az, Max(ax + 1, I(x1 * u)), Max(ay + 1, I(y1 * u)), Max(az + 1, I(z1 * u)), w); }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, (x, y, z) => f(x / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c, double ry = 0, double rz = 0) => Ball(g, x * u, y * u, z * u, Max(0.8, r * u), Max(0.8, (ry > 0 ? ry : r) * u), Max(0.8, (rz > 0 ? rz : r) * u), c);
        void L(double x, double y, double z, double[] prof, byte c, double hollow = 0, Func<double, double, byte> paint = null) { var q = (double[])prof.Clone(); for (int i = 0; i < q.Length; i++) q[i] = i % 2 == 1 ? q[i] <= 0 ? 0 : Max(0.7, q[i] * u) : (q[i] + y) * u; Lathe(g, x * u, z * u, q, c, hollow <= 0 ? 0 : Max(1, hollow * u), paint == null ? null : (h, t) => paint(h / u - y, t)); }
        // a round body along an axis (0: x, 1: y, 2: z); f gets the way from the middle, the angle and the place along the axis
        void Spin(int axis, double x, double y, double z, double from, double to, double r, Func<double, double, double, int> f)
        {
            double mid = (from + to) / 2, half = Max((to - from) / 2, 0.5 / u), k = r + 1 / u, lo = mid - half, hi = mid + half;
            int Do(double p, double q, double d) { if (Abs(d - mid) > half) return 0; double w = Sqrt(p * p + q * q); return w <= r || r > 0 && w <= 0.72 / u ? f(w, Atan2(q, p), d) : 0; }
            if (axis == 0) F(x + lo, y - k, z - k, x + hi, y + k, z + k, (px, py, pz) => Do(pz - z, py - y, px - x)); else if (axis == 1) F(x - k, y + lo, z - k, x + k, y + hi, z + k, (px, py, pz) => Do(px - x, pz - z, py - y)); else F(x - k, y - k, z + lo, x + k, y + k, z + hi, (px, py, pz) => Do(px - x, py - y, pz - z));
        }
        void Turn(double x, double y, double z, int turn, Action draw, bool flip = false) { var was = g; g = was.At(I(x * u), I(y * u), I(z * u), turn, flip); draw(); g = was; }

        // ---- carving ----
        /// <summary>What a panel of the size w by h shows at the place p, q from its lower corner: how far it stands out (or -1, cut in) and its colour.</summary>
        int Relief(double p, double q, double w, double h, int how, out byte c)
        {
            double cx = p - w / 2, cy = q - h / 2, ax = Abs(cx), edge = Min(Min(p, w - p), Min(q, h - q)), line = Max(0.5, 0.52 / u); byte lo = D[0], hi = field1; c = field; bool lying = w > h * 1.5; if (how > 6 && how < 11 && Min(w, h) * u < (lying ? 4.6 : 9)) how = 2;
            switch (how)
            {
                case 2:
                    if (edge < 1.1) { c = lo; return 0; }
                    if (rich && w > 9 && h > 9 && Abs(edge - 2.9) < line) { c = m0; return 1; }
                    c = edge < 2.1 ? field : hi; return 1;
                case 3: // pyramids, their upper sides are light
                    {
                        int n = lying ? 1 : Max(1, I(h / Max(5, w * 1.15))), m = lying ? Max(1, I(w / Max(5, h * 1.5))) : 1; double hh = h / n, ww = w / m, v = q - Floor(q / hh) * hh - hh / 2, o = p - Floor(p / ww) * ww - ww / 2, e = Abs(o) / Max(0.5, ww / 2 - 0.6) + Abs(v) / Max(0.5, hh / 2 - 0.6);
                        if (e > 1) { c = lo; return 0; }
                        c = e < 0.22 && rich ? m0 : v > 0 ? hi : W[2]; return e < 0.5 ? 2 : 1;
                    }
                case 4: // Gothic arches, a rose in a square field
                    {
                        if (lying || h < w * 0.9) { double s1 = Max(4, h - 1), o = Abs(Frac(cx / s1 + (I(w / s1) % 2 == 0 ? 0 : 0.5)) - 0.5) * s1, r = s1 / 2 - 0.6, e = Min(Sqrt(Sq(o - r * 0.48) + cy * cy), Sqrt(o * o + Sq(Abs(cy) - r * 0.48))); if (ax < w / 2 - 0.6 && e < r * 0.50) { c = lo; return -1; } c = edge < 0.6 ? hi : field; return 0; }
                        int n = Max(1, I(w / 6.6)); double s = w / n, x = Abs(p - (Floor(p / s) + 0.5) * s), half = s / 2 - 0.75, spring = h - 1.73 * half - 1.2; bool In(double k) => q > 1.2 + (half - k) && (q < spring ? x < k : Sqrt(Sq(x + k) + Sq(q - spring)) < 2 * k);
                        if (In(half - 0.9)) { bool foil = q > spring - half * 0.4 && q < spring + half * 0.2 && x > half * 0.52; if (foil) { c = hi; return 0; } c = lo; return -1; }
                        if (In(half)) { c = hi; return 1; }
                        if (Sqrt(Sq(s / 2 - x) + Sq(q - h + 2.0)) < Min(1.25, s * 0.2)) { c = lo; return -1; }
                        return 0;
                    }
                case 5: // folds of cloth
                    {
                        double f = Abs(Frac(cx / 3.4 + (I(w / 3.4) % 2 == 0 ? 0 : 0.5)) - 0.5) * 2, end = 1.5 + 1.5 * (1 - f); if (edge < 0.7) { c = lo; return 0; } if (q < end || h - q < end || ax > w / 2 - 1) return 0; c = f > 0.62 ? hi : f > 0.34 ? field : lo; return f > 0.34 ? 1 : 0;
                    }
                case 6: // round arches on little columns
                    {
                        if (lying || h < w) { double s1 = Max(5, h * 0.9), o = Abs(Frac(cx / s1 + (I(w / s1) % 2 == 0 ? 0 : 0.5)) - 0.5) * s1, r = Sqrt(o * o + cy * cy), k = h / 2 - 0.9; if (edge < 0.6) { c = lo; return 0; } if (r < k) { c = r < k * 0.36 || Abs(Frac(Atan2(cy, o) / (2 * PI) * 8 + 0.5) - 0.5) < 0.24 ? hi : lo; return c == hi ? 1 : 0; } return 0; }
                        int n = Max(1, I(w / 8)); double s = w / n, x = Abs(p - (Floor(p / s) + 0.5) * s), half = s / 2 - 1.3, spring = h - half - 2.2; bool open = q > 2 && (q < spring ? x < half : Sqrt(x * x + Sq(q - spring)) < half);
                        if (open) { double ry = Min(half * 1.5, (spring - 2) / 2 - 1), v = (q - spring * 0.5 - 1) / Max(1, ry); if (half > 2 && Abs(x) / (half - 0.9) + Abs(v) < 1) { c = hi; return 0; } c = lo; return -1; }
                        if (q < 2 && q > 0.8) { c = hi; return 1; }
                        if (q > spring && Sqrt(x * x + Sq(q - spring)) < half + 1.1) { c = hi; return 1; }
                        c = q < spring && x > half ? W[0] : field; return q < spring ? 1 : 0;
                    }
                case 7: // an oval wreath with a rosette
                    {
                        if (Abs(edge - 0.9) < line * 0.9) { c = m0; return 0; }
                        double rx = Min(w / 2 - 2.0, h * 0.5 - 2.0), ry = Min(h / 2 - 2.0, rx * 1.35); if (lying) { rx = Min(w / 2 - 2, h * 0.9); ry = h / 2 - 1.8; } if (rx < 1.2 || ry < 1.2) return 0;
                        double e = Sqrt(Sq(cx / rx) + Sq(cy / ry)), t = Atan2(Abs(cy) / ry, ax / rx), k = Min(rx, ry); if (Abs(e - 1) * k < line * 1.15) { c = Cos(8 * t) > -0.5 ? m0 : m1; return 1; }
                        if (e < 1) { c = e < 0.22 ? m1 : k * u < 6 ? e < 0.45 ? m0 : hi : e < 0.70 * Sqrt(Abs(Cos(2 * t))) ? m0 : hi; return c == hi ? 0 : 1; }
                        double dx = Min(p, w - p) - 1.3, dy = Min(q, h - q) - 1.3, r = Sqrt(dx * dx + dy * dy); if (dx > 0 && dy > 0 && r < Min(3.4, w * 0.2) && !lying) { c = Frac(Atan2(dy, dx) / (PI / 2) * 2.5) < 0.6 ? m0 : field; return 0; }
                        return 0;
                    }
                case 8: // a vine with leaves and grapes
                    {
                        double l = lying ? p : q, o = lying ? cy : cx, side = lying ? h : w, amp = Min(side * 0.20, 2.6), k = 0.44, st = amp * Sin(l * k); if (edge < 0.7) { c = lo; return 0; }
                        double step = PI / k, i = Floor(l / step), l0 = (i + 0.5) * step, s0 = Mod((int)i, 2) == 0 ? 1 : -1, dl = l - l0, od = o * s0; double gr = Sqrt(Sq(dl + 0.2) + Sq((od + amp * 1.15) * 0.95)), lf = Abs(dl) * 0.9 + Abs(od - amp - 1.0) * 0.75; if (gr < amp * 0.95 && side > 5) { c = Mod(I(p * 1.2) + I(q * 1.2), 2) == 0 ? c0 : c1; return 1; }
                        if (Abs(o - st) < line * 1.1) { c = style == 8 ? leaf : hi; return 1; } if (lf < 1.9 && side > 5) { c = style == 8 ? leaf1 : hi; return 1; } return 0;
                    }
                case 9: // painted flowers, a garland in a low field
                    {
                        if (Abs(edge - 0.9) < line * 0.9) { c = c0; return 0; }
                        double r = Clamp(Min(w, h) * 0.16, 1.2, 2.7); byte Flower(double dx, double dy, int id, byte old) { double e = Sqrt(dx * dx + dy * dy), t = Atan2(dy, dx); return e < r * 0.34 ? gold : e < r * (0.80 + 0.22 * Cos(5 * t)) ? bloom[Mod(id * 5 + seed, 6)] : old; } byte was = c;
                        if (lying) { double s = r * 3.4, i = Round(cx / s), dx = cx - i * s; if (Abs(i) * s < w / 2 - r - 0.8) c = Flower(dx, cy, (int)i + 40, c); if (c == was && ax < w / 2 - 1.6 && Abs(cy - 0.5 * Sin(cx * 1.4)) < 0.6 && Abs(dx) > r) c = leaf; if (c == was && Abs(Abs(dx) - s / 2) * 0.8 + Abs(Abs(cy) - r * 0.6) < r * 0.55) c = leaf1; return 0; }
                        double hv = Min(h * 0.24, w * 0.5), rv = Min(w * 0.17, hv * 0.7); if (q > 1.6 && q < 1.6 + hv) { double v = (q - 1.6) / hv; if (ax < rv * (v < 0.15 ? 0.7 : v < 0.3 ? 0.4 : v > 0.85 ? 1.1 : 0.55 + 0.7 * Sin((v - 0.3) / 0.6 * PI) * 0.8)) { c = Abs(v - 0.55) < 0.12 ? c1 : c0; return 0; } }
                        double b = 1.6 + hv, hh = h - b - 1.4; double[] fx = { 0, -0.30, 0.30, 0, -0.33, 0.33, -0.17, 0.17 }, fy = { 0.86, 0.66, 0.66, 0.52, 0.34, 0.34, 0.16, 0.16 }; for (int i = 0; i < 8; i++) c = Flower(cx - fx[i] * w, q - b - fy[i] * hh, i, c); if (c != was) return 0;
                        for (int i = 0; i < 6; i++) { double v = (q - b) / hh; if (v > 0 && v < fy[i] && Abs(cx - fx[i] * w * Sqrt(v / fy[i])) < line * 0.8) { c = leaf; return 0; } double lx = Abs(cx - fx[i] * w * 0.62), ly = q - b - fy[i] * hh * 0.72; if (Abs(lx - ly * 0.6) * 1.2 + Abs(ly) * 0.8 < r * 0.7) { c = leaf1; return 0; } }
                        return 0;
                    }
                case 10: // lilies on long stems
                    {
                        if (lying) { double yy = Sin(cx / Max(6, w) * 4 * PI) * h * 0.22; if (Abs(cy - yy) < line) { c = m0; return 1; } double o = ax - w * 0.32; if (Sqrt(o * o + cy * cy * 1.4) < h * 0.24) { c = c1; return 1; } return 0; }
                        for (int s = -1; s < 2; s++)
                        {
                            double high = s == 0 ? 0.84 : 0.64, v = q / h / high, x0 = s * w * 0.30 * Pow(Clamp(v, 0, 1), 1.8); if (v < 1 && Abs(cx - x0) < line) { c = style == 7 ? m0 : leaf; return 1; }
                            double by = q - h * high, bx = Abs(cx - s * w * 0.30), size = Min(w * 0.13, 2.6); if (by > -size && by < size * 1.3) { double k = (by + size) / (size * 2.3), wide = size * (0.25 + 0.95 * k * k); if (bx < wide && !(k > 0.62 && Abs(bx - wide * 0.45) < wide * 0.16)) { c = bx < wide * 0.3 ? c1 : c0; return 1; } }
                            double lx = cx - x0 - (s == 0 ? 1 : s) * 1.6, ly = q - h * 0.24 - s * 1.5; if (Abs(lx) * 0.9 + Abs(ly - lx * 0.8) * 0.45 < 1.7 && w > 7) { c = leaf1; return 0; }
                        }
                        return 0;
                    }
                case 11: // rays
                    {
                        double r = Sqrt(cx * cx + q * q), t = Atan2(q, cx) / PI, n = lying ? 13 : 9; if (r < Min(w * 0.16, h * 0.3)) { c = m0; return 1; } int i = (int)Floor(t * n); c = i % 2 == 0 ? hi : W[2]; return i % 2 == 0 ? 1 : 0;
                    }
                case 12: // bars over paper
                    {
                        double sx = Max(2.6, w / Max(2, I(w / 3.4))), sy = Max(3.4, h / Max(2, I(h / 5.2))); if (Abs(Frac(p / sx + 0.5) - 0.5) * sx < line || Abs(Frac(q / sy + 0.5) - 0.5) * sy < line) { c = D[0]; return 1; } c = cream; return 0;
                    }
                case 13:
                    { double s = w / Max(2, I(w / 2.6)), f = Frac(p / s); if (f < Min(0.72, 1 - Px / s + 0.01)) { c = Mod((int)Floor(p / s), 2) == 0 ? field : hi; return 1; } c = lo; return 0; }
                default: if (edge < 0.8) { c = W[2]; return 0; } return 0;
            }
        }
        /// <summary>Puts the carving on a face that stands at z; the wood behind it has to be there.</summary>
        void Carve(double x0, double y0, double x1, double y1, double z, int how)
        {
            int ax = I(x0 * u), ay = I(y0 * u), bx = I(x1 * u), by = I(y1 * u), az = I(z * u), s = Max(1, I(0.55 * u)); double w = (bx - ax) / u, h = (by - ay) / u; if (w < 1.5 || h < 1.5) return;
            for (int x = ax; x < bx; x++) for (int y = ay; y < by; y++)
                {
                    int k = Relief((x - ax + 0.5) / u, (y - ay + 0.5) / u, w, h, how, out byte c); if (k >= 0) { g.Box(x, y, az - k * s, x + 1, y + 1, az + 1, c); continue; }
                    g.Box(x, y, az, x + 1, y + 1, az + s, 0); g.Set(x, y, az + s, c);
                }
        }

        // ---- joinery ----
        /// <summary>A box open to the front, with framed sides.</summary>
        void Case(double x0, double y0, double z0, double x1, double y1, double z1, bool right = true, bool left = true)
        {
            const double t = 1.7; Bx(x0, y0, z0, x1, y1, z1, W[0]); Bx(x0 + t, y0, z0, x1 - t, y0 + t, z1, W[1]); Bx(x0 + t, y1 - t, z0, x1 - t, y1, z1, W[1]); Bx(x0 + t, y0 + t, z0, x1 - t, y1 - t, z1 - t, 0); Bx(x0 + t, y0 + t, z1 - t - Px, x1 - t, y1 - t, z1 - t, D[0]);
            if (right) Turn(x0, y0, z1, 1, () => Side(z1 - z0, y1 - y0)); if (left) Turn(x1, y0, z0, 3, () => Side(z1 - z0, y1 - y0));
        }
        void Side(double w, double h)
        {
            double st = Clamp(w * 0.14, 1.2, 2.6); int rows = Max(1, I(h / (w * 1.9))); double ph = (h - st) / rows; if (w < 6 || h < 6) return;
            for (int r = 0; r < rows; r++) { Bx(st, st + r * ph, 0, w - st, (r + 1) * ph, Px, 0); Bx(st, st + r * ph, Px, w - st, (r + 1) * ph, 2 * Px, field); Carve(st, st + r * ph, w - st, (r + 1) * ph, Px, panel); Bx(st, (r + 1) * ph, 0, w - st, (r + 1) * ph + st, Px, W[1]); }
            Bx(st, 0, 0, w - st, st, Px, W[1]);
        }
        void Knob(double x, double y, double z)
        {
            byte c = style == 1 || style == 8 ? D[0] : m0; if (style == 7) { Sym(x, y, z, 1, 5, 1.3, c); return; }
            if (style == 2 || style == 5) { Sym(x, y, z, 2.2, 2.2, Px, m2); Sym(x, y, z - Px, 1, 1, 1, m1); return; }
            Sym(x, y, z, 1, 1, 0.9, c); Sym(x, y, z - Max(1, I(0.9 * u)) / u, 2, 2, 1, c);
        }
        void Bail(double x, double y, double z, double w, double drop, double away)
        {
            int m2 = (int)Floor(x * u * 2 + 0.5), n = Max(3, I(w * u)), s = Max(1, I(0.8 * u)), lo = Max(1, I(drop * u)), o = Max(1, I(away * u)), bz = I(z * u), yy = I(y * u) + lo / 2; if (((m2 ^ n) & 1) != 0) n++; int ax = (m2 - n) / 2, bx = ax + n;
            foreach (int q in new[] { ax, bx - s }) { g.Box(q, yy, bz - o, q + s, yy + s, bz, m0); g.Box(q, yy - lo, bz - o, q + s, yy, bz - o + 1, m1); } g.Box(ax, yy - lo, bz - o, bx, yy - lo + s, bz - o + 1, m1);
        }
        void Pull(double x, double y, double z, double w)
        {
            if (style == 1 || style == 8) { Knob(x, y, z); return; } if (style == 7) { Sym(x, y, z, w, 1, 1.3, m0); return; }
            if (style == 2 || style == 3) { Sym(x, y + Px, z, 2.4, 2.4, Px, m2); Sym(x, y - Px, z - Px, 1, 3, Px, m1); return; }
            // a bail that hangs between two studs
            Bail(x, y, z, Max(3, w * 0.8), 1, 1.2);
        }
        /// <summary>The front of a drawer; pulled out it shows what lies in it.</summary>
        void Drawer(double x0, double y0, double x1, double y1, double z, double pull = 0, byte inside = 0)
        {
            double t = Max(1.1, 1.01 / u), gap = Max(0.35, Px), w = x1 - x0, h = y1 - y0; Bx(x0, y0, z, x1, y1, z + Px, D[2]); if (pull > 0) { Bx(x0 + 1, y0 + 0.8, z - pull, x1 - 1, y1 - 1.6, z + 1, W[2]); Bx(x0 + 1.8, y1 - 2.6, z - pull, x1 - 1.8, y1 - 1.6, z + 1, inside == 0 ? cream : inside); }
            double f = z - pull; Bx(x0 + gap, y0 + gap, f - t, x1 - gap, y1 - gap, f, W[1]); int how = panel == 9 || panel == 4 || panel == 3 || panel == 6 || panel == 7 || panel == 10 || panel == 8 ? panel : panel == 2 || panel == 5 ? 2 : panel == 11 && h > 5 ? 11 : 1;
            if (w > 5 && h > 4) { double e = Max(1.0, 1.01 / u); if (how == 1) Bx(x0 + gap + e, y0 + gap + e, f - t, x1 - gap - e, y1 - gap - e, f - t + Px, field); else { Bx(x0 + gap + e, y0 + gap + e, f - t, x1 - gap - e, y1 - gap - e, f - t + Px, field); Carve(x0 + gap + e, y0 + gap + e, x1 - gap - e, y1 - gap - e, f - t, how == 2 ? 1 : how); if (how == 2) Bx(x0 + gap + e * 2, y0 + gap + e * 2, f - t - Px, x1 - gap - e * 2, y1 - gap - e * 2, f - t, field1); } }
            double hz = f - t - (how == 1 || w <= 5 || h <= 4 ? 0 : Px); if (w > 17) { Pull(x0 + w * 0.24, (y0 + y1) / 2, hz, Min(5, w * 0.2)); Pull(x1 - w * 0.24, (y0 + y1) / 2, hz, Min(5, w * 0.2)); if (rich) Sym((x0 + x1) / 2, (y0 + y1) / 2, hz, 1.4, 2.4, Px, m0); } else Pull((x0 + x1) / 2, (y0 + y1) / 2, hz, Min(4.4, w * 0.4));
        }
        enum Leaf { Wood, Glass, Mirror }
        /// <summary>A door that hangs on its edge x0 (side -1) or x1 (side 1), closed or turned to the viewer.</summary>
        void Door(double x0, double y0, double x1, double y1, double z, int side, Leaf what, int rows, bool open, double spare = 0)
        {
            double w = x1 - x0, h = y1 - y0, st = Clamp((w - spare) * 0.13, 1.2, 2.6), th = Max(1.7, 2.01 / u), cut = Max(0.6, 1.01 / u), e = w - st - spare;
            Turn(side < 0 ? x0 : x1, y0, z, !open ? 0 : side < 0 ? 1 : 3, () =>
            {
                Bx(0, 0, -th, w, h, 0, W[0]); double low = 0; for (int r = 0; r < rows; r++)
                {
                    double qa = low + st, qb = r == rows - 1 ? h - st : rows == 2 ? h * 0.40 : (r + 1) * (h - st) / rows; low = qb; Bx(st, qa, -th, e, qb, -th + cut, 0); Bx(st, qb, -th, e, qb + st, 0, W[1]);
                    if (what == Leaf.Wood) { Bx(st, qa, -th + cut, e, qb, 0, field); Carve(st, qa, e, qb, -th + cut, panel); }
                    else if (what == Leaf.Mirror) F(st, qa, -th + cut, e, qb, -th + cut + Px, (x, y, zz) => { double m = Min(Min(x - st, e - x), Min(y - qa, qb - y)); return m < 0.7 && rich ? m0 : Abs(Frac((x + y * 0.7) / 17) - 0.3) < 0.07 || Abs(Frac((x + y * 0.7) / 17) - 0.45) < 0.03 ? mirror1 : mirror; });
                    else { Bx(st, qa, -th, e, qb, 0, 0); Muntins(st, qa, e, qb, -th + 0.3); }
                }
                Bx(st, 0, -th, e, st, 0, W[1]); foreach (double k in new[] { 0.14, 0.86 }) { double hy = Snap(h * k); Bx(0, hy - 1, -th - Px, 0.9, hy + 1, -th, m2); Bx(-Px, hy - 1, -th, 0, hy + 1, Px, m2); } Knob(w - st * 0.5, rows > 1 ? h * 0.40 + st * 0.5 : h * 0.48, -th);
            }, side > 0);
        }
        /// <summary>The bars of a glass door by the style.</summary>
        void Muntins(double x0, double y0, double x1, double y1, double z)
        {
            double w = x1 - x0, h = y1 - y0, b = Max(0.5, 0.52 / u); int nx = Max(1, I(w / 7)), ny = Max(1, I(h / 8));
            F(x0, y0, z, x1, y1, z + Max(0.9, Px), (x, y, zz) =>
            {
                double p = x - x0, q = y - y0, cx = p - w / 2, ax = Abs(cx); bool bar;
                if (w * u < 9) bar = Abs(Frac(q / h * ny + 0.5) - 0.5) * h / ny < b && ny > 1;
                else if (style == 2) { double s = w / Max(1, I(w / 6.5)), o = Abs(p - (Floor(p / s) + 0.5) * s), half = s / 2, sp = h - 1.73 * half - 0.4; bar = q < sp ? half - o < b : Abs(Sqrt(Sq(o + half) + Sq(q - sp)) - 2 * half) < b * 1.1 || Sqrt(Sq(o + half) + Sq(q - sp)) > 2 * half && Abs(Sqrt(Sq(half - o) + Sq(q - h + half * 0.75)) - half * 0.6) < b; }
                else if (style == 3) { double cell = Max(7, 7.01 / u), k = Max(b * 1.2, 1.01 / u); bar = Abs(Frac((cx + q - h / 2) / cell + 0.5) - 0.5) * cell < k || Abs(Frac((cx - q + h / 2) / cell + 0.5) - 0.5) * cell < k; }
                else if (style == 4) { double r = w / 2, sp = h - r * 0.9, far = Sqrt(cx * cx + Sq((q - sp) / 0.9)); if (q > sp && far > r - 0.2) return W[0]; bar = q > sp && far > r - 0.2 - 2 * b || q < sp && (ax < b || Frac(q / (sp / Max(1, ny - 1))) * (sp / Max(1, ny - 1)) < Max(b * 1.6, 1.01 / u)) || q >= sp && ax < b && q < sp + r * 0.5; }
                else if (style == 6) { double v = q / h; bar = Abs(ax - w * 0.5 * Pow(Abs(Sin(v * PI * 1.0)), 1.4) * 0.92) < b * 1.3 || ax < b && v < 0.46; }
                else if (style == 7) { double o = Abs(q - h * 0.58), k = Max(2.6, 3 / u); bar = Abs(ax - w * 0.24) < b || o < b || Abs(o - k) < b && ax < w * 0.24; }
                else if (style == 5) { double e = Sqrt(Sq(cx / (w * 0.42)) + Sq((q - h * 0.5) / Min(h * 0.32, w * 0.62))); bar = Abs(e - 1) * w * 0.42 < b * 1.1 || e > 1 && (Abs(q - h * 0.5) < b || ax < b); }
                else bar = Abs(Frac(p / w * nx + 0.5) - 0.5) * w / nx < b && nx > 1 || Abs(Frac(q / h * ny + 0.5) - 0.5) * h / ny < b && ny > 1;
                return bar ? rich ? m0 : W[2] : panes ? glass : 0;
            });
        }

        // ---- feet, corners, tops ----
        double Foot => feet switch { 1 => 0, 2 => 4, 3 => 4.4, 4 => 5.4, 5 => 6, 6 => 9, 7 => 6, 8 => 11, _ => 0 };
        /// <summary>What the box between these edges stands on; gives the height of its bottom.</summary>
        double Stand(double x0, double x1, double z0, double z1)
        {
            double h = Foot; if (h <= 0) return 0; const double e = 2.6; var at = new List<(double x, double z, int s, int f)>(); foreach (int f in new[] { -1, 1 }) { at.Add((x0 + e, f < 0 ? z0 + e : z1 - e, -1, f)); at.Add((x1 - e, f < 0 ? z0 + e : z1 - e, 1, f)); if (x1 - x0 > 74 && feet != 2 && feet != 5) at.Add(((x0 + x1) / 2, f < 0 ? z0 + e : z1 - e, 0, f)); }
            if (feet == 2) { Bx(x0 - 0.9, 0, z0 - 0.9, x1 + 0.9, h - 1, z1, D[1]); Bx(x0 - 0.4, h - 1, z0 - 0.4, x1 + 0.4, h, z1, rich ? m0 : W[1]); return h; }
            if (feet == 5)
            {
                F(x0 - 0.8, 0, z0 - 0.8, x1 + 0.8, h, z1, (x, y, z) => { bool fr = z < z0 + 1.4, sd = x < x0 + 1.2 || x > x1 - 1.2; if (!fr && !sd) return y > h - 1.2 ? D[1] : 0; double len = fr ? x1 - x0 : z1 - z0, l = fr ? Min(x - x0, x1 - x) : Min(z - z0, z1 - z), k = Min(6.4, len * 0.24), v = Clamp((l - k) / 3.2, 0, 1), cut = l < k ? 0 : (h - 2.2) * (0.35 + 0.65 * v * v * (3 - 2 * v)); return y < cut ? 0 : y > h - 1.1 ? D[1] : fr ? W[1] : W[2]; });
                return h;
            }
            foreach (var (x, z, s, f) in at) switch (feet)
                {
                    case 3: Bx(x - 2.6, 0, z - 2.6, x + 2.6, h - 1.2, z + 2.6, D[0]); Bx(x - 2, h - 1.2, z - 2, x + 2, h, z + 2, W[0]); break;
                    case 4: O(x, h * 0.42, z, 2.9, D[0], h * 0.44); Bx(x - 2, h - 1.3, z - 2, x + 2, h, z + 2, rich ? m0 : W[1]); break;
                    case 6: Cabriole(x, z, h, s == 0 ? 1 : s, f, 1); break;
                    case 7: Bx(x - 1.7, 2, z - 1.7, x + 1.7, h, z + 1.7, rich ? m2 : D[0]); O(x, 1.8, z - 0.4, 2.7, m0, 1.9); foreach (int k in new[] { -1, 0, 1 }) Bx(x + k * 1.7 - 0.6, 0, z - 3.4, x + k * 1.7 + 0.6, 1.6, z - 1.8, m0); break;
                    case 8: Taper(x, z, h, s == 0 ? 1 : s, f, 1.8, 0.8); break;
                }
            return h;
        }
        /// <summary>The column at a front corner.</summary>
        void Corner(double x, double y0, double y1, double z, double r = 1.9)
        {
            double h = y1 - y0; byte cap = rich ? m0 : D[1]; if (post < 2 || h < 9) return;
            if (post == 5)
            {
                for (int i = 0; i < 3; i++) { double a0 = y0 + h * (i == 0 ? 0 : i == 1 ? 0.42 : 0.74), d = 2.8 - i * 0.8; Bx(x - r * 0.75, a0, z - d, x + r * 0.75, y1, z + 0.4, W[0]); Bx(x - r * 0.75 - 0.4, a0, z - d - 0.4, x + r * 0.75 + 0.4, a0 + 1.2, z, D[1]); }
                Bx(x - 1.2, y1, z - 1.6, x + 1.2, y1 + 2, z + 0.8, D[1]); return;
            }
            foreach (double y in new[] { y0, y1 - 2.6 }) Bx(x - r - 0.5, y, z - 2 * r * (post == 2 ? 0.55 : 1) + 0.2, x + r + 0.5, y + 2.6, z + 0.4, cap);
            if (post == 2) { Bx(x - r, y0 + 2.6, z - 1.2, x + r, y1 - 2.6, z + 0.4, W[0]); foreach (int i in new[] { -1, 0, 1 }) if (u * r > 1.5 || i == 0) Bx(x + i * 1.25 - 0.3, y0 + 3.8, z - 1.2, x + i * 1.25 + 0.3, y1 - 3.8, z - 1.2 + Px, D[0]); return; }
            double cz = z - r + 0.4, b = y0 + 2.6, l = h - 5.2; if (post == 3) { L(x, b, cz, new[] { 0, r, 0.8, r, 1.0, r * 0.6, l * 0.12, r * 0.95, l * 0.40, r * 0.62, l * 0.46, r * 0.62, l * 0.48, r * 1.05, l * 0.52, r * 1.05, l * 0.54, r * 0.62, l * 0.62, r * 0.66, l * 0.90, r * 0.92, l - 1, r * 0.6, l - 0.8, r, l, r }, W[0], 0, (y, t) => Abs(y - l / 2) < l * 0.02 + 0.3 ? cap : W[0]); return; }
            Twist(x, b, y1 - 2.6, cz, r, x < 0 ? 1 : -1);
        }
        /// <summary>A column with grooves that wind round it; a thin one only shows them by colour.</summary>
        void Twist(double x, double y0, double y1, double z, double r, int way)
        {
            x = Snap(x); z = Snap(z); r = Max(r, 1.45 / u); bool deep = r * u > 2.8; F(x - r, y0, z - r, x + r, y1, z + r, (px, y, pz) => { double q = Sqrt(Sq(px - x) + Sq(pz - z)), v = Cos(2 * Atan2(pz - z, px - x) - (y - y0) * 0.80 * way); return q > (deep ? r * (0.82 + 0.20 * v) : r) ? 0 : deep ? v < -0.2 ? D[0] : W[0] : v > 0.35 ? field1 : W[2]; });
        }
        /// <summary>A curved leg: out at the knee, in above the foot.</summary>
        void Cabriole(double x, double z, double h, int s, int f, double k) => F(x - 5 * k, 0, z - 5 * k, x + 5 * k, h, z + 5 * k, (px, y, pz) =>
        {
            double v = y / h, o = k * (1.5 * Exp(-Sq((v - 0.76) / 0.24)) - 0.2 * Exp(-Sq((v - 0.30) / 0.16)) + 0.5 * Exp(-Sq(v / 0.12))), r = v < 0.13 ? k * 1.5 : k * (1.1 + 1.0 * Pow(v, 1.3)); r = Max(r, 0.8 / u); double ox = Abs(px - x - s * o), oz = Abs(pz - z - f * o); return ox < r && oz < r && ox + oz < r * 1.75 ? v < 0.13 ? rich || style == 6 ? m0 : D[0] : W[0] : 0;
        });
        /// <summary>A straight leg that gets thinner on its inner sides, with a metal shoe.</summary>
        void Taper(double x, double z, double h, int s, int f, double thick, double thin) => F(x - thick, 0, z - thick, x + thick, h, z + thick, (px, y, pz) => { double w = Max(2 * (thin + (thick - thin) * y / h), Px * 1.01), ox = thick - (px - x) * s, oz = thick - (pz - z) * f; return ox < w && oz < w ? y < Max(1.6, Px) ? m0 : W[0] : 0; });

        /// <summary>Mouldings that step out to the front and the sides; gives the height above them.</summary>
        double Cornice(double x0, double x1, double z0, double z1, double y, double k = 1)
        {
            if (top == 1) { Bm(x0 - 1.4, y, z0 - 1.4, x1 + 1.4, y + 1.8, z1, W); return y + 1.8; }
            Bx(x0 - 0.5, y, z0 - 0.5, x1 + 0.5, y + 2.6 * k, z1, W[1]); if (style != 1 && style != 6 && style != 7 && style != 8) { for (double x = (x0 + x1) / 2 - Floor((x1 - x0) / 4.4) * 2.2; x < x1; x += 2.2) Bx(x - 0.55, y + 1.3 * k, z0 - 1.3, x + 0.55, y + 2.6 * k, z0, rich ? m0 : D[0]); }
            else if (style == 8) for (double x = x0 + 1.5; x < x1 - 1; x += 3) Spin(2, x, y + 1.3 * k, z0 - 0.5, -Px, 0, 0.9, (q, t, d) => c0);
            Bx(x0 - 1.5, y + 2.6 * k, z0 - 1.5, x1 + 1.5, y + 3.9 * k, z1, D[1]); Bx(x0 - 2.5, y + 3.9 * k, z0 - 2.5, x1 + 2.5, y + 5.2 * k, z1, W[1]); if (rich) Bx(x0 - 2.5, y + 3.9 * k, z0 - 2.5 - Px, x1 + 2.5, y + 3.9 * k + Px, z0 - 2.5, m0); return y + 5.2 * k;
        }
        void Urn(double x, double y, double z, double h) { byte c = rich ? m0 : W[1]; L(x, y, z, new[] { 0, h * 0.22, h * 0.10, h * 0.22, h * 0.16, h * 0.10, h * 0.30, h * 0.26, h * 0.52, h * 0.30, h * 0.60, h * 0.16, h * 0.68, h * 0.24, h * 0.80, h * 0.10, h, h * 0.05 }, c); }
        /// <summary>What crowns the cabinet above the cornice.</summary>
        void Crown(double x0, double x1, double z0, double z1, double y)
        {
            double mx = (x0 + x1) / 2, half = (x1 - x0) / 2; byte trim = rich ? m0 : D[1];
            switch (top)
            {
                case 3: // posts, a rail on little spindles
                    {
                        double zf = z0 + 1.2, xa = x0 + 1.2, xb = x1 - 1.2; void Rail(double ax, double az, double bx, double bz) { bool alongX = Abs(bx - ax) > Abs(bz - az); Bx(Min(ax, bx) - 0.8, y + 4.8, Min(az, bz) - 0.8, Max(ax, bx) + 0.8, y + 6.4, Max(az, bz) + 0.8, alongX ? W[1] : W[2]); Bx(Min(ax, bx) - 0.8, y, Min(az, bz) - 0.8, Max(ax, bx) + 0.8, y + 0.9, Max(az, bz) + 0.8, D[1]); double len = Max(Abs(bx - ax), Abs(bz - az)); int n = Max(1, I(len / 2.4)); for (int i = 1; i < n; i++) { double x = Mix(ax, bx, i / (double)n), z = Mix(az, bz, i / (double)n); Bx(x - 0.5, y + 0.9, z - 0.5, x + 0.5, y + 4.8, z + 0.5, W[0]); } }
                        double m = half * 0.36; Rail(xa, zf, xb, zf); foreach (double x in new[] { xa, xb }) Rail(x, zf, x, z1 - 1.2); foreach (double x in new[] { xa, mx - m, mx + m, xb }) { Bx(x - 1.4, y, zf - 1.4, x + 1.4, y + 8.6, zf + 1.4, W[0]); Bx(x - 1.8, y + 7.2, zf - 1.8, x + 1.8, y + 8.4, zf + 1.8, D[1]); Bx(x - 0.8, y + 8.4, zf - 0.8, x + 0.8, y + (x == xa || x == xb ? 10 : 12.4), zf + 0.8, W[0]); } foreach (double x in new[] { xa, xb }) { Bx(x - 1.4, y, z1 - 2.6, x + 1.4, y + 8.6, z1, W[0]); Bx(x - 0.8, y + 8.4, z1 - 2, x + 0.8, y + 10, z1 - 0.4, W[0]); }
                        Bx(mx - m, y + 6.4, zf - 0.7, mx + m, y + 10, zf + 0.7, W[1]); Sym(mx, y + 8, zf - 0.7, 3, 2, Px, rich ? m0 : D[0]); break;
                    }
                case 4:
                    {
                        double e = half + 2.2, hh = Min(e * 0.46, 15); F(mx - e, y, z0 - 2, mx + e, y + hh + 2, z0 + 3, (x, yy, z) => { double t = hh * (1 - Abs(x - mx) / e) + 1.8, v = yy - y; if (v > t) return 0; if (v > t - 1.8) return D[1]; if (v < 1) return D[1]; return z < z0 - 0.4 ? 0 : field; });
                        if (rich) F(mx - e, y, z0 - 2 - Px, mx + e, y + hh + 2, z0 - 2, (x, yy, z) => { double t = hh * (1 - Abs(x - mx) / e) + 1.8, v = yy - y; return v < t - 0.8 && v > t - 0.8 - Max(0.8, Px) ? m0 : 0; }); double r = hh * 0.30; Disc(mx, y + 1.4 + r, z0 - 0.4, r, Px, (q, t) => q < r * 0.3 || Cos(8 * t) > -0.35 ? rich ? m0 : D[0] : field1); Urn(mx, y + hh + 1.4, z0 + 1, 7); foreach (int s in new[] { -1, 1 }) O(mx + s * (e - 1.6), y + 3, z0 + 0.6, 1.5, trim); break;
                    }
                case 5: // two swan necks and an urn between them
                    {
                        double e = half + 2, hh = Min(e * 0.52, 16), gap = 3.6; double Line(double ax) { double v = Clamp((e - ax) / (e - gap), 0, 1); return 1.6 + (hh - 1.6) * (v * v * (3 - 2 * v)); }
                        F(mx - e, y, z0 - 2, mx + e, y + hh + 1, z0 + 2.6, (x, yy, z) => { double ax = Abs(x - mx), v = yy - y, t = Line(ax); if (ax < gap) return v < 3.4 && z > z0 - 1 ? W[1] : 0; if (v > t) return 0; return v > t - 2.2 ? v > t - 1.0 && rich ? m0 : D[1] : z < z0 - 0.3 ? 0 : field; });
                        foreach (int s in new[] { -1, 1 }) { Spin(2, mx + s * (gap + 1.2), y + hh - 1.4, z0 - 2.4, 0, 5, 2.2, (q, t, d) => q < 0.8 ? rich ? m1 : W[0] : q > 1.5 ? D[1] : W[1]); Bx(mx + s * (e - 1.4) - 1.2, y, z0 - 1.4, mx + s * (e - 1.4) + 1.2, y + 3.4, z0 + 1.6, D[1]); O(mx + s * (e - 1.4), y + 4.6, z0, 1.5, trim); } Bx(mx - 1.8, y, z0 - 1.6, mx + 1.8, y + 5, z0 + 1.8, D[1]); Urn(mx, y + 5, z0, Min(11, hh * 0.8)); break;
                    }
                case 6:
                    {
                        double e = half + 2, hh = Min(e * 0.44, 14); F(mx - e, y, z0 - 2, mx + e, y + hh, z1, (x, yy, z) => { double k = Sqrt(Sq((x - mx) / e) + Sq((yy - y) / hh)), rim = 1 - 2.2 / hh; if (k > 1) return 0; bool front = z < z0 + 0.6; if (!front) return k < rim ? 0 : W[1]; return k > rim ? k > 1 - Max(0.9, 1.1 * Px) / hh && rich ? m0 : D[1] : z < z0 - 0.4 ? 0 : field; });
                        double r = hh * 0.54; F(mx - r, y + 0.4, z0 - 1.6, mx + r, y + 0.4 + r, z0, (x, yy, z) => { double q = Sqrt(Sq(x - mx) + Sq(yy - y - 0.4)), t = Atan2(yy - y - 0.4, Abs(x - mx)) / PI; return q > r ? 0 : q < r * 0.24 ? trim : r * u < 6 ? trim : Frac(t * 9) < 0.60 ? rich ? m0 : field1 : rich ? m2 : D[0]; }); O(mx, y + hh + 1, z0 + 0.4, 1.8, trim); foreach (int s in new[] { -1, 1 }) Urn(mx + s * (e - 2), y + 0.6, z0 + 0.4, 6); break;
                    }
                case 7: // battlements, a pierced band, pinnacles
                    {
                        double s = 4.4; int n = Max(3, I((x1 - x0) / s) | 1); s = (x1 - x0) / n; Bx(x0, y, z0 - 0.6, x1, y + 5, z0 + 1.4, W[1]); foreach (double x in new[] { x0, x1 - 1.6 }) Bx(x, y, z0, x + 1.6, y + 5, z1, W[2]); Carve(x0 + 1, y + 0.4, x1 - 1, y + 4.6, z0 - 0.6, 4); for (int i = 0; i < n; i++) if (i % 2 == 0) { Bx(x0 + i * s, y + 5, z0 - 0.6, x0 + (i + 1) * s, y + 7.6, z0 + 1.4, W[1]); Bx(x0 + i * s - 0.3, y + 7.6, z0 - 1, x0 + (i + 1) * s + 0.3, y + 8.4, z0 + 1.8, D[1]); }
                        void Spire(double x, double b, double h) { Bx(x - 1.5, y, z0 - 1.6, x + 1.5, y + b, z0 + 1.4, W[0]); Bx(x - 2, y + b, z0 - 2.1, x + 2, y + b + 1, z0 + 1.9, D[1]); F(x - 2.4, y + b + 1, z0 - 2.6, x + 2.4, y + b + 1 + h, z0 + 2.4, (px, py, pz) => { double v = (py - y - b - 1) / h, w = 1.6 * (1 - v) + 0.3, ox = Abs(px - x), oz = Abs(pz - z0 + 0.1), knob = Frac(v * 4) > 0.7 ? 0.8 : 0; return ox < w && oz < w || Min(ox, oz) < 0.6 && Max(ox, oz) < w + knob ? W[0] : 0; }); O(x, y + b + h + 1.4, z0 - 0.1, 1.0, rich ? m0 : D[0]); }
                        Spire(x0 + 1, 9, 8); Spire(x1 - 1, 9, 8); double gw = Min(half * 0.5, 11); F(mx - gw, y + 4, z0 - 1.2, mx + gw, y + 4 + gw * 1.5, z0 + 1, (x, yy, z) => { double ax = Abs(x - mx) / gw, v = yy - y - 4, t = gw * 1.35 * (Pow(1 - ax, 1.7) * 0.75 + 0.25 * (1 - ax)); return v > t ? 0 : v > t - 1.6 ? D[1] : z < z0 - 0.4 ? 0 : field; }); Spire(mx, 4 + gw * 1.15, 6); break;
                    }
                case 8:
                    for (int i = 0; i < 3; i++) { double w = half * (0.84 - i * 0.25); Bx(mx - w, y + i * 2.4, z0 + i * 0.8 - 0.8, mx + w, y + (i + 1) * 2.4, z1, i % 2 == 0 ? D[1] : W[1]); Bx(mx - w, y + (i + 1) * 2.4 - Max(0.6, Px), z0 + i * 0.8 - 0.8 - Px, mx + w, y + (i + 1) * 2.4, z0 + i * 0.8 - 0.8, m0); } foreach (int i in new[] { -1, 0, 1 }) Bx(mx + i * 2.4 - 0.6, y, z0 - 2, mx + i * 2.4 + 0.6, y + (i == 0 ? 11 : 9), z0 + 1, m0); break;
                case 9:
                    {
                        double e = half + 1.4; double Line(double x) { double t = Abs(x - mx) / e; return 2.4 + 8.6 * Pow(0.5 + 0.5 * Cos(PI * Min(1, t * 1.25)), 1.5) + 2.6 * Pow(t, 8); } F(mx - e, y, z0 - 1, mx + e, y + 13, z0 + 2, (x, yy, z) => { double t = Line(x), v = yy - y; if (v > t) return 0; bool rim = v > t - 1.5; return rim ? D[1] : z < z0 - 0.2 ? 0 : Abs(v - t + 3.2) < 0.5 ? m0 : field; });
                        Disc(mx, y + 5.6, z0 - 0.2, 3.2, Px, (q, t) => q < 1 ? gold : q < 3.2 * (0.74 + 0.26 * Cos(6 * t)) ? c0 : 0); foreach (int s in new[] { -1, 1 }) { double px = mx + s * 3, py = y + 4.4; for (int i = 1; i < 9; i++) { double x = mx + s * (3 + i * e * 0.085), yy = y + 4.4 - i * 0.22 + 0.9 * Sin(i * 1.1); if (yy > y + Line(x) - 2.2) break; R(px, py, z0 - 0.6, x, yy, z0 - 0.6, 0.55, 0.5, style == 6 ? leaf : m0); px = x; py = yy; } } break;
                    }
                case 10:
                    {
                        double r = Min(half * 0.62, 13); F(mx - half - 1, y, z0 - 1.4, mx + half + 1, y + r + 1, z0 + 1.2, (x, yy, z) => { double ox = x - mx, v = yy - y, q = Sqrt(ox * ox + v * v), t = Atan2(v, ox) / PI, ax = Abs(ox); if (q < r) { if (q > r - 1.5) return Frac(t * 13) < 0.5 ? c0 : W[1]; if (q < r * 0.30) return q < r * 0.14 ? many[2] : gold; if (z < z0 - 0.7) return Frac(t * 9) < 0.55 && q < r - 2.2 ? c0 : 0; return field1; } double k = (ax - r) / Max(1, half + 1 - r), side = 4.6 * (1 - k) + 1.4 * Abs(Sin(k * 7)); return v < side && z > z0 - 1 ? v > side - 1.1 ? D[1] : field : 0; });
                        foreach (int s in new[] { -1, 1 }) O(mx + s * (half - 0.6), y + 1.8, z0, 1.7, c0); O(mx, y + r + 1, z0, 1.4, c0); break;
                    }
            }
        }

        // ---- things on the shelves ----
        void Vase(double x, double y, double z, double h, int shape, byte c, byte band)
        {
            double[] q = Mod(shape, 6) switch { 0 => new[] { 0, 0.17, 0.10, 0.22, 0.45, 0.31, 0.72, 0.19, 0.86, 0.12, 1.0, 0.19 }, 1 => new[] { 0, 0.15, 0.34, 0.30, 0.56, 0.35, 0.78, 0.22, 0.86, 0.14, 1.0, 0.15 }, 2 => new[] { 0, 0.24, 0.30, 0.36, 0.55, 0.26, 0.66, 0.10, 0.94, 0.09, 1.0, 0.13 }, 3 => new[] { 0, 0.13, 0.12, 0.13, 0.20, 0.08, 0.32, 0.22, 0.62, 0.32, 0.84, 0.24, 1.0, 0.27 }, 4 => new[] { 0, 0.22, 0.24, 0.30, 0.44, 0.16, 0.62, 0.24, 0.78, 0.18, 0.88, 0.09, 1.0, 0.11 }, _ => new[] { 0, 0.20, 0.50, 0.20, 0.90, 0.24, 1.0, 0.24 } };
            for (int i = 0; i < q.Length; i++) q[i] *= h; L(x, y, z, Smooth(q, 4), c, 0, (yy, t) => Abs(yy - h * 0.42) < Max(h * 0.07, 0.5 / u) || yy > h * 0.95 ? band : c);
        }
        void Plate(double x, double y, double z, double r, int id) => Disc(x, y + r - 0.6 / u, z + Even(1), r, 1, (q, t) => q > r - Max(0.8, Px) ? id % 3 == 2 ? c1 : c0 : (id % 3) switch { 0 => q < r * 0.62 * Abs(Cos(2 * t)) ? c0 : white, 1 => q < r * 0.24 || Abs(q - r * 0.52) < 0.55 * Px ? c1 : white, _ => q < r * 0.30 ? c0 : white });
        void Cup(double x, double y, double z, double r, byte c) { L(x, y, z, new[] { 0, r * 0.6, r * 0.5, r * 0.9, r * 1.5, r }, c, r * 0.4, (yy, t) => yy > r * 1.05 && yy < r * 1.05 + Max(0.5, Px) ? c0 : c); R(x - r, y + r * 1.1, z, x - r * 1.5, y + r * 0.8, z, 0.4, 0.4, c); R(x - r * 1.5, y + r * 0.8, z, x - r * 0.9, y + r * 0.35, z, 0.4, 0.4, c); }
        void Teapot(double x, double y, double z, double r) { O(x, y + r * 0.84, z, r, white, r * 0.9); Spin(1, x, y + r * 0.84, z, -r * 0.16, r * 0.16, r * 1.02, (q, t, d) => q > r - Px ? c0 : 0); L(x, y + r * 1.6, z, new[] { 0, r * 0.45, r * 0.25, r * 0.2, r * 0.4, 0.4 }, c0); R(x + r * 0.8, y + r * 0.7, z, x + r * 1.7, y + r * 1.5, z, r * 0.24, r * 0.16, white); R(x - r * 0.8, y + r * 1.4, z, x - r * 1.5, y + r * 1.1, z, 0.45, 0.45, white); R(x - r * 1.5, y + r * 1.1, z, x - r * 0.9, y + r * 0.4, z, 0.45, 0.45, white); }
        void Jar(double x, double y, double z, double r, double h, byte c, byte lid, bool label = true) { Spin(1, x, y, z, 0, h * 0.76, r, (q, t, d) => label && d > h * 0.22 && d < h * 0.58 && t < -PI / 2 + 0.75 && t > -PI / 2 - 0.75 && q > r - Px - 0.1 ? cream : c); L(x, y + h * 0.76, z, new[] { 0, r * 0.7, h * 0.08, r * 0.7, h * 0.08 + 0.01, r * 0.95, h * 0.18, r * 0.95, h * 0.24, r * 0.3 }, lid); }
        void Books(double x0, double x1, double y, double z, double deep, double tall, int id)
        {
            double x = x0; for (int run = 0; x < x1 - 1.1 && run < 60; run++)
            {
                int n = 1 + (int)(Any(id * 41 + run, 1) * 5); byte c = leather[(int)(Any(id * 41 + run, 2) * 7.99)]; double h = tall * (0.62 + 0.36 * Any(id * 41 + run, 3)), w = 1.1 + 1.1 * Any(id * 41 + run, 4); if (Any(id * 41 + run, 5) < 0.08) { x += 1.6; continue; }
                for (int i = 0; i < n && x < x1 - 0.9; i++) { double e = Min(x1, x + w), f = z + (i + run) % 2 * Px; Bx(x, y, f, e, y + h, z + deep, c); foreach (double k in new[] { 0.16, 0.78 }) if (h > 5) Bx(x, y + h * k, f, e, y + h * k + Px, f + Px, gold); x = e; }
            }
        }
        void Pile(double x, double y, double z, int n, int id) { for (int i = 0; i < n; i++) { double o = 0.7 * (Any(id + i, 7) - 0.5), w = 3.4 - 0.3 * Any(id + i, 8); byte c = leather[(int)(Any(id + i, 9) * 7.99)]; Bx(x - w + o, y + i * 1.5, z - 2.2, x + w + o, y + i * 1.5 + 1.5, z + 2.2, c); Bx(x - w + o + Px, y + i * 1.5 + 0.4, z - 2.2, x + w + o, y + i * 1.5 + 1.1, z - 2.2 + Px, cream); } }
        void Candle(double x, double y, double z, double h) { L(x, y, z, new[] { 0, 1.8, 0.7, 1.8, 0.71, 0.5, h * 0.4, 0.6, h * 0.42, 1.3, h * 0.5, 1.3 }, m0); R(x, y + h * 0.5, z, x, y + h * 0.88, z, 0.7, 0.7, wax, true); R(x, y + h * 0.88, z, x, y + h, z, 0.5, 0.3, flame); }
        void Candelabra(double x, double y, double z, double h) { L(x, y, z, new[] { 0, 2.6, 1, 2.6, 1.2, 0.8, h * 0.3, 1.1, h * 0.34, 0.6, h * 0.6, 0.7 }, m0); foreach (int s in new[] { -1, 0, 1 }) { double px = x + s * h * 0.28, b = y + h * (s == 0 ? 0.62 : 0.54); if (s != 0) { R(x, y + h * 0.36, z, x + s * h * 0.2, y + h * 0.36, z, 0.5, 0.5, m0); R(x + s * h * 0.2, y + h * 0.36, z, px, b, z, 0.5, 0.5, m0); } Spin(1, px, b, z, 0, 0.9, 1.4, (q, t, d) => m1); R(px, b + 0.8, z, px, b + h * 0.24, z, 0.7, 0.7, wax, true); R(px, b + h * 0.24, z, px, b + h * 0.33, z, 0.5, 0.3, flame); } }
        void Flowers(double x, double y, double z, double h, int id) { Vase(x, y, z, h * 0.5, id, id % 2 == 0 ? white : c0, id % 2 == 0 ? c0 : gold); for (int i = 0; i < 9; i++) { double t = i * 2.4 + id, q = h * (0.06 + 0.10 * Sqrt(i)), fy = y + h * (0.88 - 0.05 * i * 0.6); R(x, y + h * 0.46, z, x + Cos(t) * q, fy, z + Sin(t) * q * 0.7, 0.4, 0.4, leaf); O(x + Cos(t) * q, fy, z + Sin(t) * q * 0.7, h * 0.085, i % 3 == 2 ? leaf1 : bloom[Mod(id + i / 2, 6)]); } }
        void Clock(double x, double y, double z, double h) { double w = h * 0.36; x = Snap(x); Bx(x - w - 0.8, y, z - 2.6, x + w + 0.8, y + 1.4, z + 2.4, D[2]); F(x - w, y + 1.4, z - 2, x + w, y + h, z + 2, (px, py, pz) => { double s = y + h - w, ox = px - x; return py < s || Sqrt(ox * ox + Sq(py - s)) < w ? D[0] : 0; }); { double cy = Snap(y + h - w), r = w * 0.84; Disc(x, cy, z - 2, r, Px, (q, t) => q > r - Max(0.6, Px) ? m0 : white); int hx = (int)Floor(x * u), hy = (int)Floor(cy * u), hz = I((z - 2) * u) - 1; g.Box(hx, hy, hz, hx + 1, hy + Max(1, I(r * 0.62 * u)), hz + 1, ink); g.Box(hx - Max(1, I(r * 0.45 * u)), hy, hz, hx, hy + 1, hz + 1, ink); } Bx(x - 0.8, y + 2.4, z - 2 - Px, x + 0.8, y + h * 0.32, z - 2, m0); O(x, y + h + 0.6, z, 0.9, m0); }
        void Skull(double x, double y, double z, double r) { O(x, y + r * 1.15, z + r * 0.15, r, bone, r * 0.95, r * 1.1); Bx(x - r * 0.6, y, z - r * 0.8, x + r * 0.6, y + r * 0.7, z + r * 0.3, bone); foreach (int s in new[] { -1, 1 }) Bx(x + s * r * 0.45 - r * 0.24, y + r * 0.8, z - r * 1.05, x + s * r * 0.45 + r * 0.24, y + r * 1.3, z - r * 0.6, dark); Bx(x - Px * 0.5, y + r * 0.55, z - r * 1.0, x + Px * 0.5, y + r * 0.8, z - r * 0.6, dark); }
        void GlobeAt(double x, double y, double z, double r) { L(x, y, z, new[] { 0, r * 0.8, r * 0.2, r * 0.7, r * 0.3, r * 0.2, r * 0.6, r * 0.2 }, D[0]); double cy = y + r * 1.6; F(x - r, cy - r, z - r, x + r, cy + r, z + r, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(py - cy) + Sq(pz - z)); return q > r ? 0 : Noise(px / r * 1.4 + 20, py / r * 1.7 + pz / r + 20, seed) > 0.56 ? leaf1 : c1; }); R(x, cy + r, z, x, cy + r + 1, z, 0.5, 0.5, m0); }
        void Crystal(double x, double y, double z, double h, byte c, byte light) { foreach (var (dx, dz, k, lean) in new[] { (0.0, 0.0, 1.0, 0.05), (0.2, 0.05, 0.66, 0.34), (-0.18, 0.02, 0.74, -0.30), (0.04, -0.16, 0.5, 0.12) }) { double r = h * 0.13 * (0.7 + 0.3 * k); R(x + dx * h, y, z + dz * h, x + (dx + lean) * h, y + h * k * 0.8, z + dz * h, r, r * 0.9, k == 1.0 || k == 0.5 ? c : light); R(x + (dx + lean) * h, y + h * k * 0.8, z + dz * h, x + (dx + lean * 1.2) * h, y + h * k, z + dz * h, r * 0.8, 0.3, light); } Bx(x - h * 0.34, y, z - h * 0.2, x + h * 0.34, y + Max(0.8, Px), z + h * 0.2, marble1); }
        void Shell(double x, double y, double z, double r) => Spin(2, x, y + r, z, -r * 0.3, r * 0.3, r, (q, t, d) => { double s = Frac(t / (2 * PI) + q / r * 1.9); return q > r * (0.80 + 0.2 * Frac(t / (2 * PI) + 0.25)) ? 0 : s < 0.28 ? D[0] : Frac(t * 4) < 0.3 ? bone : clay; });
        void Coral(double x, double y, double z, double h, byte c) { Bx(x - h * 0.2, y, z - h * 0.16, x + h * 0.2, y + 1, z + h * 0.16, D[0]); void Arm(double px, double py, double ang, double len, int n) { double qx = px + Sin(ang) * len, qy = py + Cos(ang) * len; R(px, py, z, qx, qy, z, 0.7, 0.55, c); if (n > 0) { Arm(qx, qy, ang - 0.55, len * 0.72, n - 1); Arm(qx, qy, ang + 0.50, len * 0.76, n - 1); } } Arm(x, y + 0.6, 0, h * 0.34, 3); }
        void Goblet(double x, double y, double z, double h, byte c, byte gem) { L(x, y, z, new[] { 0, h * 0.28, h * 0.08, h * 0.26, h * 0.12, h * 0.08, h * 0.42, h * 0.08, h * 0.5, h * 0.24, h * 0.7, h * 0.32, h, h * 0.30 }, c, 0, (yy, t) => yy > h * 0.62 && yy < h * 0.80 ? h * u < 15 ? gold2 : Frac(t / (2 * PI) * 5) < 0.4 ? gem : c : c); }
        void CrownAt(double x, double y, double z, double r, byte c) { Spin(1, Snap(x), y, Snap(z), 0, r * 1.3, r, (q, t, d) => { if (q < r - Max(0.8, Px)) return d < r * 0.7 ? bloom[4] : 0; double k = Abs(Frac(t / (2 * PI) * 5) - 0.5) * 2; return d < r * 0.5 ? d > r * 0.16 && d < r * 0.40 && k < 0.24 ? bloom[1] : c : d < r * (0.5 + 0.8 * (1 - k)) ? c : 0; }); }
        void Bottle(double x, double y, double z, double r, double h, byte c, byte cork) { L(x, y, z, new[] { 0, r, h * 0.55, r, h * 0.68, r * 0.4, h * 0.92, r * 0.36 }, c); Bx(x - 0.5, y + h * 0.90, z - 0.5, x + 0.5, y + h, z + 0.5, cork); }
        void Papers(double x, double y, double z) { Bx(x - 4, y, z - 3, x + 3, y + Px, z + 4, white); Bx(x - 3, y + Px, z - 4, x + 4, y + 2 * Px, z + 3, cream); int top1 = I((y + Px) * u); for (int i = 0; i < 4; i++) { double lz = z - 2.6 + i * Max(1.5, 2 * Px); if (lz < z + 2.4) g.Box(I((x - 1.8) * u), top1, I(lz * u), I((x + 2.8 - i % 2) * u), top1 + 1, I(lz * u) + 1, ink); } }
        void Ink(double x, double y, double z) { Bx(x - 1.6, y, z - 1.6, x + 1.6, y + 1.8, z + 1.6, black); Bx(x - 0.9, y + 1.8, z - 0.9, x + 0.9, y + 2.5, z + 0.9, m0); R(x, y + 2, z, x + 2.6, y + 8, z + 1.6, 0.4, 0.8, white); }
        /// <summary>Some small thing no higher than h.</summary>
        void Thing(int id, double x, double y, double z, double h)
        {
            switch (Mod(id, 12)) { case 0: Vase(x, y, z, h * 0.9, id / 12, white, c0); break; case 1: Skull(x, y, z, Min(h * 0.34, 3)); break; case 2: Shell(x, y, z, Min(h * 0.42, 3.4)); break; case 3: Crystal(x, y, z, h * 0.8, c1, mirror1); break; case 4: GlobeAt(x, y, z, Min(h * 0.32, 3.6)); break; case 5: Coral(x, y, z, h * 0.9, g.C(0xc4483c)); break; case 6: Goblet(x, y, z, h * 0.75, gold, bloom[0]); break; case 7: Pile(x, y, z, 3, id); break; case 8: Vase(x, y, z, h * 0.8, 1 + id / 12, c0, gold); break; case 9: Clock(x, y, z, h * 0.85); break; case 10: Jar(x, y, z, Min(2.4, h * 0.26), h * 0.8, many[2], m0); break; default: Candle(x, y, z, h * 0.9); break; }
        }

        // ---- the pieces ----
        // ---- life size: every piece is built by hand in whole voxels; the styles, the corners and the carving are seen from 160 % on ----
        Hand hand; int hw, hd;
        void P(string parts) => hand.Draw(hw, hd, parts);
        int Rnd(int i, int n) => (int)(Hash(i, 77, seed) * n) % n;
        /// <summary>A door at x, y of the size w by h in a body that is hd deep: closed with a panel and a knob, or open with what stands inside.</summary>
        void Small_Door(int x, int y, int w, int h, int side, bool open, char pane, string inside)
        {
            if (!open) { P($"{x} {y} -1 {w} {h} 1 2;{x + 1} {y + 1} -1 {w - 2} {h - 2} 1 {pane};{(side == 0 ? x + w - 1 : x)} {y + h / 2 - 1} -2 1 2 1 5"); return; }
            P($"{x} {y} 0 {w} {h} {hd - 1} 0;{x} {y} {hd - 1} {w} {h} 1 3;{(side == 0 ? x - 1 : x + w)} {y} {-w} 1 {h} {w} 2;{(side == 0 ? x - 2 : x + w + 1)} {y + h / 2 - 1} {1 - w} 1 2 1 5"); if (things) P(inside);
        }
        string Small_Books(int x0, int x1, int y, int z, int d, int most, int salt)
        {
            string s = "", ink = "rRbBeEVotTnHyP"; for (int x = x0, i = salt * 40; x < x1; i++) { int w = x + 2 <= x1 && Rnd(i, 3) == 0 ? 2 : 1, h = Max(2, most - Rnd(i + 500, 3)); if (Rnd(i + 900, 11) > 0) s += $"{x} {y} {z} {w} {h} {d} {ink[Rnd(i + 300, ink.Length)]};"; x += w; }
            return s;
        }
        string Small_Pot(int x, int y, int z, int i)
        {
            char pot = "OOrbh4"[Rnd(i, 6)], leaf = "eEa"[Rnd(i + 20, 3)], bloom = "rpyhoP"[Rnd(i + 40, 6)]; string s = $"u{x} {y} {z} 4 3 4 {pot};{x + 1} {y + 2} {z + 1} 2 1 2 N;";
            switch (Rnd(i + 60, 5))
            {
                case 0: return s + $"o{x - 1} {y + 3} {z} 6 4 4 {leaf};{x} {y + 6} {z} 1 1 1 {bloom};{x + 3} {y + 5} {z - 1} 1 1 1 {bloom};{x + 2} {y + 7} {z + 1} 1 1 1 {bloom}";
                case 1: return s + $"{x + 1} {y + 3} {z + 1} 2 4 2 {leaf};{x} {y + 5} {z + 1} 1 2 1 {leaf};{x + 3} {y + 4} {z + 1} 1 2 1 {leaf};{x + 1} {y + 7} {z + 1} 1 1 1 {bloom}";
                case 2: return s + $"{x} {y + 3} {z + 1} 1 3 1 {leaf};{x + 3} {y + 3} {z + 2} 1 4 1 {leaf};{x + 1} {y + 3} {z + 2} 1 5 1 {leaf};{x + 2} {y + 3} {z} 1 3 1 {leaf}";
                case 3: return s + $"{x} {y + 3} {z} 4 1 4 {leaf};{x - 1} {y - 1} {z} 1 4 1 {leaf};{x + 4} {y} {z + 1} 1 3 1 {leaf};{x + 1} {y - 1} {z - 1} 1 4 1 {leaf}";
                default: return s + $"{x + 1} {y + 3} {z + 1} 1 4 1 E;{x} {y + 6} {z} 3 2 2 {bloom};{x + 3} {y + 3} {z + 2} 1 2 1 {leaf};{x + 1} {y + 7} {z + 1} 1 1 1 y";
            }
        }
        static readonly string[] SmallThings = {
            "4 9 4 6 1 6 4;f4 10 4 6 2 6 5;4 12 4 1 1 1 7q;6 12 4 2 1 1 rk;4 12 6 1 1 2 bm", "5 9 5 4 1 4 k;u4 10 4 6 4 6 C;n4 14 4 6 1 6 c", "5 9 5 4 1 4 O;o4 10 4 6 6 6 O;f4 12 4 6 1 6 k;6 15 6 2 2 2 O;5 17 5 4 1 4 O",
            "o4 10 4 6 6 6 h;5 9 4 4 2 4 h;5 12 4 1 2 1 km;6 10 4 2 1 1 k", "6 9 6 2 8 2 v;4 9 5 2 4 2 V;8 9 7 2 6 2 v;5 9 8 2 3 1 z;8 9 4 1 3 1 z", "5 9 5 4 1 4 5;6 10 6 2 3 2 6;u4 13 4 6 3 6 5;5 15 5 4 1 4 R",
            "r4 9 6 7 7 2 F;r5 10 6 5 5 2 H;7 12 6 1 1 2 n;9 9 6 2 2 2 F", "5 9 5 4 1 4 W;6 10 6 2 1 2 Y;o4 11 4 6 6 6 b;4 13 5 2 2 3 e;8 12 4 2 3 3 e", "6 9 6 2 3 2 P;4 11 6 2 4 1 P;8 12 6 2 3 1 P;6 12 7 1 5 1 p;3 14 6 1 2 1 p;10 14 6 1 2 1 p",
            "3 9 5 8 1 6 R;3 10 5 4 1 6 h;7 10 5 4 1 6 H;8 11 6 2 1 1 k;8 11 8 2 1 1 k;4 11 6 2 1 1 r", "4 9 5 6 7 3 5;5 10 4 4 5 1 h;6 12 4 1 2 1 k;7 12 4 1 1 1 k;5 16 5 4 1 3 5", "5 9 5 4 1 4 5;o4 10 4 6 8 6 t;5 13 4 1 1 1 c;8 15 4 1 1 1 T;7 11 4 1 1 1 T",
            "4 10 5 6 7 3 5;3 11 6 1 6 2 bm;4 9 6 6 1 2 b;5 14 4 1 1 1 km;6 11 4 2 1 1 R;6 16 4 2 1 1 b" };
        void Small()
        {
            double size = Max(30, a["size"] > 0 ? a["size"] : 100) / 100.0; hand = new Hand(g, size) { wide = ex }; int wood = Rgb(W[0]);
            hand.Set3('1', '2', '3', wood).Set3('5', '7', '6', Rgb(m0)).Set3('4', '9', '8', Rgb(c0)); void At(int w, int d) { hw = w; hd = d; }
            switch (kind)
            {
                case 0: At(16, 10); P("0 0 0 2 2 2 3q;0 2 0 16 9 10 1;1 5 0 14 1 1 3;1 8 0 14 1 1 3;3 3 -1 2 1 1 5m;3 6 -1 2 1 1 5m;3 9 -1 2 1 1 5m;0 11 0 16 1 10 2;0 12 3 16 14 7 1;1 13 3 14 5 5 0;1 13 8 14 5 1 3;5 13 6 1 5 2 1m;1 15 6 14 1 2 1;1 12 -4 14 1 7 2;0 26 2 16 1 8 3;1 27 3 14 1 6 2;6 28 4 4 1 4 3;7 29 5 2 1 2 5"); Small_Door(1, 19, 7, 6, 0, false, 'C', ""); Small_Door(8, 19, 7, 6, 1, false, 'C', ""); P("1 19 -1 14 6 1 0;1 19 -2 14 6 1 0;1 19 2 14 6 1 2;2 20 2 5 4 1 cm;7 21 1 1 2 1 5m"); if (things) P("2 13 5 2 2 2 r;12 13 5 2 3 2 b;6 16 6 3 1 1 h;5 13 -2 5 1 4 h;11 13 -1 2 1 2 k;12 14 0 1 3 1 h"); break;
                case 1: At(24, 13); P("0 0 2 8 12 11 1m;1 1 1 6 3 1 2m;1 5 1 6 3 1 2m;1 9 1 6 2 1 2m;3 2 0 2 1 1 5m;3 6 0 2 1 1 5m;3 9 0 2 1 1 5m;8 5 9 8 7 2 3;0 12 0 24 2 13 2;0 14 4 1 6 9 1m;0 14 3 1 3 1 1m;1 14 12 22 6 1 1;1 14 8 22 5 4 3;1 16 7 22 1 5 1;5 14 7 1 5 5 1m;10 14 7 1 5 5 1m;1 19 6 22 1 7 1;1 18 5 22 1 1 2;0 20 6 24 1 7 2;11 18 4 2 1 1 5"); if (things) P("2 14 8 2 2 2 h;7 17 7 2 1 2 h;13 14 7 2 2 1 r;20 17 7 2 2 2 b;13 14 1 6 1 5 h;5 14 2 2 2 2 k;5 16 3 1 3 1 h;2 21 8 4 2 3 r;8 21 8 5 1 4 e;8 22 8 4 1 4 b"); break;
                case 2: At(20, 10); P("1 0 1 1 2 1 5q;0 2 0 20 10 10 1;1 3 -1 18 8 1 1;1 5 -1 18 1 1 3;1 8 -1 18 1 1 3;0 2 0 1 10 1 5m;3 4 -2 4 1 1 5m;3 7 -2 4 1 1 5m;3 10 -2 4 1 1 5m;9 3 -2 2 2 1 7;9 6 -2 2 2 1 7;9 9 -2 2 2 1 7;-1 12 -2 22 1 12 h;-1 12 -2 22 1 1 G"); if (things) { P("8 13 3 4 5 3 5;7 13 2 6 1 5 6;8 18 4 4 1 1 7;2 13 4 2 4 2 4m;1 14 4 4 2 2 4m;2 17 4 2 1 2 4m;2 18 4 2 1 1 hm"); hand.At(-10, 0, -5).Dial(9, 15, 2, 2, '5', 'h', 'k'); } break;
                case 3: At(22, 10); P("0 0 0 2 2 2 3q;0 2 0 22 27 10 1;1 3 -1 20 3 1 2;2 4 -1 18 1 1 1;10 4 -2 2 1 1 5;-1 29 -1 24 2 11 3;1 31 0 20 1 9 2;6 32 1 10 1 7 2;9 33 2 4 1 3 5"); { string cloth = ""; for (int i = 0; i < 4; i++) cloth += $"{2 + i * 2} {12 + Rnd(i, 4)} 3 1 {14 - Rnd(i, 4)} 5 {"rbeRTVHo"[Rnd(i + 9, 8)]};"; string rail = "1 26 4 10 1 1 5;"; Small_Door(1, 7, 10, 21, 0, Opened(0, 2, seed % 2 == 0), '1', rail + cloth + "2 7 2 4 3 5 n;6 7 3 3 2 4 k"); Small_Door(11, 7, 10, 21, 1, Opened(1, 2, seed % 2 == 1), '1', "11 26 4 10 1 1 5;" + cloth.Replace(";2 ", ";13 ").Replace(";4 ", ";15 ").Replace(";6 ", ";17 ").Replace(";8 ", ";19 ").Replace("2 1", "12 1") + "12 7 2 4 3 5 n;17 7 3 3 2 4 k"); if (!Opened(0, 2, seed % 2 == 0)) P("2 17 -1 8 1 1 2"); if (!Opened(1, 2, seed % 2 == 1)) P("12 17 -1 8 1 1 2"); } break;
                case 4: At(22, 11); P("0 0 0 22 1 11 3;0 1 0 22 12 11 1;1 9 -1 9 3 1 2m;5 10 -2 1 1 1 5m;0 13 -1 22 1 12 2;0 14 5 1 16 6 1m;0 14 10 22 16 1 3;1 18 6 20 1 4 1;1 24 6 20 1 4 1;-1 30 4 24 1 7 2;0 31 5 22 1 6 1;1 29 5 20 1 1 1"); Small_Door(1, 2, 10, 7, 0, Opened(0, 2), '1', "2 2 3 4 3 4 O;7 2 4 3 2 4 h"); Small_Door(11, 2, 10, 7, 1, Opened(1, 2), '1', "13 2 3 4 3 4 4;18 2 4 2 4 3 h"); if (things) P("z2 19 8 4 4 1 h;z3 20 7 2 2 1 4;z9 19 8 4 4 1 h;z10 20 7 2 2 1 4;z16 19 8 4 4 1 h;z17 20 7 2 2 1 4;z5 25 8 4 4 1 4;z13 25 8 4 4 1 4;2 14 6 3 3 3 O;2 16 5 1 1 1 O;u8 14 5 6 3 5 4;9 16 6 2 2 2 r;11 16 7 2 2 2 o;16 14 6 2 4 2 h;18 15 6 1 2 1 h;1 24 5 2 -1 1 1"); break;
                case 5: At(20, 9); P("0 0 0 2 2 2 3q;0 2 0 20 6 9 1;0 8 -1 20 1 10 2;0 9 0 20 20 9 1;1 10 0 8 18 8 0m;9 10 1 2 18 7 0;1 10 8 18 18 1 " + "9" + ";1 15 1 18 1 7 2;1 22 1 18 1 7 2;5 10 0 1 18 1 2m;8 19 -1 1 2 1 5m;-1 29 -1 22 1 11 3;1 30 0 18 1 9 2;5 31 1 10 1 7 2;9 32 2 2 1 2 5"); if (panes) P("1 10 0 4 18 1 cm;6 10 0 3 18 1 cm"); Small_Door(1, 3, 9, 4, 0, false, '1', ""); Small_Door(10, 3, 9, 4, 1, false, '1', ""); if (things) P("z2 10 6 4 4 1 h;z3 11 5 2 2 1 4;z14 10 6 4 4 1 h;z15 11 5 2 2 1 4;8 10 4 4 3 3 h;9 13 5 2 1 1 4;12 11 5 1 1 1 h;2 16 4 2 2 2 h;5 16 4 2 2 2 4;13 16 4 2 2 2 4;16 16 4 2 2 2 h;9 16 4 2 4 2 4;3 23 4 2 4 2 h;2 24 4 4 2 2 h;15 23 4 2 4 2 4;14 24 4 4 2 2 4;8 23 5 4 3 1 Y;9 24 4 2 1 1 b"); break;
                case 6: At(32, 11); P("0 0 1 2 3 2 3q;0 3 0 32 11 11 1;12 4 -1 8 4 1 2;12 9 -1 8 4 1 2;15 6 -2 2 1 1 5;15 11 -2 2 1 1 5;-1 14 -1 34 1 13 3"); Small_Door(1, 4, 10, 9, 0, Opened(0, 2), '1', "2 4 3 4 3 4 h;7 4 4 3 4 3 4"); Small_Door(21, 4, 10, 9, 1, Opened(1, 2), '1', "22 4 3 2 5 2 E;25 4 3 2 5 2 R;28 4 4 2 5 2 E"); P("5 15 8 22 11 2 1;6 16 7 20 9 1 c;4 15 7 1 12 3 2m;5 26 7 22 1 3 2;11 27 8 10 1 2 2;15 28 8 2 1 2 5"); if (things) P("12 15 2 8 1 5 5;u13 16 3 6 3 4 h;13 18 3 2 2 2 r;15 18 4 2 2 2 o;17 18 3 2 2 2 e;4 15 3 3 1 3 5m;5 16 4 1 3 1 5m;4 19 4 3 1 1 5m;4 20 4 1 2 1 hm;6 20 4 1 2 1 hm;4 22 4 1 1 1 zm;6 22 4 1 1 1 zm"); break;
                case 7: At(20, 8); P("0 0 0 20 32 8 1;1 3 0 18 8 7 0;1 12 0 18 8 7 0;1 21 0 18 8 7 0;1 3 7 18 26 1 3;1 11 1 18 1 6 2;1 20 1 18 1 6 2;0 0 -1 20 2 1 3;-1 31 -1 22 1 10 3;1 32 0 18 1 8 2;9 30 -1 2 1 1 5"); if (things) P(Small_Books(1, 12, 3, 2, 5, 7, 1) + "14 3 3 3 5 3 4;14 8 4 3 1 1 4;" + Small_Books(4, 19, 12, 2, 5, 7, 2) + "1 12 2 3 1 5 b;1 13 2 3 1 5 h;1 14 2 3 1 4 r;" + Small_Books(1, 9, 21, 2, 5, 7, 3) + "o12 23 2 5 5 5 b;14 21 4 1 2 1 5;13 21 3 3 1 3 W;13 25 2 2 1 2 e;2 33 2 4 2 4 n;13 33 3 4 3 3 5"); break;
                case 8: At(20, 10); P("0 0 0 20 14 10 1;0 0 -1 20 1 1 3;0 14 -1 20 1 12 2;0 15 4 20 15 6 1;1 16 4 18 6 5 0;1 23 4 18 6 5 0;1 16 9 18 13 1 3;1 22 5 18 1 4 2;-1 30 3 22 1 8 3"); { string s = ""; for (int i = 0; i < 4; i++) for (int j = 0; j < 3; j++) s += $"{1 + i * 5 - (i > 1 ? 1 : 0)} {1 + j * 4 + (j > 0 ? 1 : 0)} -1 {(i == 1 || i == 2 ? 4 : 4)} 3 1 2;{2 + i * 5 - (i > 1 ? 1 : 0)} {2 + j * 4 + (j > 0 ? 1 : 0)} -2 2 1 1 5;"; P(s); s = ""; for (int j = 0; j < 2; j++) for (int i = 0; i < 6; i++) { char c = "hbtre4oEyP"[Rnd(i + j * 9, 10)]; s += Rnd(i + j * 9 + 40, 3) == 0 ? $"{1 + i * 3} {16 + j * 7} 6 2 3 2 {c};{1 + i * 3} {19 + j * 7} 6 1 2 1 {c};" : $"{1 + i * 3} {16 + j * 7} 6 2 {3 + Rnd(i + j, 2)} 2 {c};{1 + i * 3} {19 + j * 7 + Rnd(i + j, 2)} 6 2 1 2 {(c == 'h' ? 'b' : 'h')};"; } if (things) P(s + "2 15 0 4 1 3 5;3 16 1 2 3 1 5;1 19 1 6 1 1 5;1 17 0 2 1 3 5;5 17 0 2 1 3 5;u13 15 0 4 3 4 h;15 17 1 1 4 1 n"); } break;
                case 9: At(18, 9); P("0 0 0 2 2 2 3q;0 2 0 18 5 9 1;2 3 -1 6 3 1 2m;5 4 -2 1 1 1 5m;0 7 0 18 20 9 1;1 8 0 16 18 8 0;1 8 8 16 18 1 8;1 13 1 16 1 7 2;1 19 1 16 1 7 2;-1 27 -1 20 1 11 3;1 28 0 16 1 9 2;6 29 1 6 1 6 2;8 30 2 2 1 2 5"); if (doors != 1) P("0 8 -8 1 18 8 2m;0 9 -7 1 16 6 5m;0 10 -6 1 14 4 1m"); else { Small_Door(1, 8, 8, 18, 0, false, '5', ""); Small_Door(9, 8, 8, 18, 1, false, '5', ""); P("3 10 -1 4 14 1 1m"); } if (things && doors != 1) P("o2 8 2 4 4 4 h;3 10 2 1 1 1 k;5 10 2 1 1 1 k;8 8 3 2 4 2 v;10 8 4 2 3 2 V;13 8 3 3 1 4 r;13 9 3 3 1 4 b;14 10 4 2 1 2 Y;2 14 4 2 1 2 W;o2 15 3 3 3 3 b;7 14 3 4 1 3 p;8 15 3 2 1 2 h;13 14 3 2 4 2 O;12 15 3 4 2 2 O;2 20 3 2 4 2 e;2 24 3 1 1 1 n;6 20 4 1 5 1 5;5 22 4 3 1 1 5;9 20 3 3 3 3 5;10 23 4 1 1 1 r;14 20 3 2 3 2 h;14 23 3 1 2 1 h"); break;
                case 10: At(22, 10); P("1 0 1 2 11 2 1q;0 11 0 22 3 10 1;1 12 -1 7 1 1 2m;14 12 -1 7 1 1 2;9 12 -1 4 1 1 2;4 12 -2 1 1 1 5m;10 12 -2 2 1 1 5;-1 14 -1 24 1 12 2;z5 16 7 12 15 1 5;z6 17 6 10 13 1 5;z7 18 6 8 11 1 c;4 15 7 2 7 1 5m;10 30 6 2 2 2 7"); P("7 0 -8 1 7 1 1;14 0 -8 1 7 1 1;7 0 -3 1 7 1 1;14 0 -3 1 7 1 1;6 7 -9 10 2 8 4;7 9 -8 8 1 6 9"); if (things) P("1 15 2 2 3 2 4;1 18 2 2 1 1 5;4 15 3 2 2 2 p;4 17 3 1 1 1 5;15 15 2 4 2 3 r;15 17 2 4 1 3 5;17 15 6 2 4 2 h;16 19 5 4 3 3 P;17 21 6 1 1 1 e;9 15 1 3 1 2 5;12 15 1 2 1 1 n"); break;
                case 11: At(18, 8); P("0 0 0 18 8 8 1;1 1 -1 7 5 1 2m;2 2 -1 5 3 1 1m;7 3 -2 1 1 1 5m;0 8 -1 18 1 9 2;0 9 7 18 20 1 1;0 9 5 2 19 2 1m;5 14 6 8 12 1 5;6 15 5 8 10 1 0;6 15 6 6 10 1 c;0 28 2 18 1 6 2;1 29 6 16 1 2 3;7 30 6 4 1 2 5;3 25 4 1 1 3 5m;3 23 4 1 1 3 5m"); if (things) P("13 13 3 4 11 3 4;13 12 3 4 1 3 8;14 24 4 2 1 2 5;12 15 3 1 6 2 4;17 15 3 1 6 2 4;1 9 1 4 3 4 n;2 12 2 2 1 1 N;i2 29 2 6 1 5 k;i3 30 2 4 3 4 k;3 30 2 4 1 1 r;l1 9 -2 1 21 4 R;0 9 -3 1 1 1 R;8 9 1 5 2 4 W;9 11 2 3 1 2 h"); break;
                case 12: At(20, 9); P("0 0 0 20 20 9 1;0 6 0 20 1 1 3;0 12 0 20 1 1 3;0 0 0 20 1 1 3;0 19 0 20 1 1 3;10 1 0 1 5 1 3;12 13 0 1 6 1 3;12 16 0 8 1 1 3;0 0 0 2 2 1 Km;0 18 0 2 2 1 Km;3 2 -1 4 3 1 K;4 2 -2 2 1 1 5;13 2 -1 4 3 1 K;14 2 -2 2 1 1 5;z8 7 -1 4 4 1 K;9 8 -2 2 1 1 5;2 7 -1 2 1 1 Km;2 10 -1 2 1 1 Km;z4 13 -1 5 5 1 K;6 15 -2 1 1 1 5;15 14 -1 2 1 1 K;15 17 -1 2 1 1 K;0 20 0 20 1 9 2;-1 5 2 1 1 4 Km"); if (things) P("3 21 3 5 1 4 k;4 22 4 3 2 2 E;3 23 3 3 2 3 e;6 24 4 3 2 3 e;5 23 5 1 1 1 N;12 21 3 5 2 4 4;13 23 4 3 1 2 5"); break;
                case 13: At(28, 9); { string s = "", t = ""; for (int i = 0; i < 4; i++) { int h = 26 - i * 6 - 1; s += $"{i * 7} 0 0 7 {h - 1} 9 1;{i * 7} {h - 1} -1 7 1 10 2;"; for (int j = 0; j < 4 - i; j++) { bool two = Rnd(i * 5 + j, 3) == 0; int y = j * 6; s += $"{i * 7 + 1} {y + 1} -1 5 {(j == 3 - i ? 5 : 4)} 1 3;"; s += two ? $"{i * 7 + 1} {y + 3} -1 5 1 1 1;{i * 7 + 3} {y + 1} -2 1 1 1 K;{i * 7 + 3} {y + 4} -2 1 1 1 K;" : $"{i * 7 + 2} {y + 2} -2 3 2 1 K;{i * 7 + 3} {y + 2} -3 1 1 1 5;"; } } P(s); t = "2 25 3 3 1 3 k;2 26 4 2 1 2 E;1 27 3 4 2 3 p;9 19 3 3 4 3 4;10 23 4 1 3 1 e;9 25 3 2 1 2 P;16 13 2 4 2 4 h;16 15 2 4 1 4 4;23 7 2 4 1 5 r;23 8 2 4 1 5 b"; if (things) P(t); } break;
                case 14: At(28, 9); P("0 0 0 28 1 9 3;0 1 0 28 5 9 1;2 2 -1 11 3 1 H;15 2 -1 11 3 1 H;12 3 -2 1 1 1 5;15 3 -2 1 1 1 5;0 6 0 28 1 9 2;0 7 0 2 14 9 1m;2 7 8 24 14 1 H;2 13 1 14 1 7 2;12 17 1 14 1 7 2;12 14 1 1 3 1 2;15 14 1 1 3 1 2;0 21 -1 28 5 10 1;2 22 -2 11 3 1 H;15 22 -2 11 3 1 H;12 23 -3 1 1 1 5;15 23 -3 1 1 1 5;0 26 -1 28 1 10 3"); if (things) P("3 7 3 5 1 4 k;4 8 4 3 3 2 N;3 10 3 4 2 3 E;6 11 4 3 2 3 e;18 7 3 3 5 3 4;17 9 3 5 2 3 4;19 12 4 1 4 1 e;18 15 3 3 1 2 p;3 14 3 4 2 4 h;4 16 3 2 1 4 4;9 14 4 1 3 1 k;11 14 4 1 3 1 k;17 18 3 6 1 4 r;18 19 4 4 1 2 5;23 18 4 2 2 2 h"); break;
                case 15: At(14, 14); P("0 0 0 14 1 14 3;1 1 1 12 6 12 1;2 2 0 10 4 1 2;3 3 0 8 2 1 1;0 7 0 14 1 14 2;1 8 1 12 1 12 4;0 8 0 1 11 1 5q;0 19 0 14 1 14 5;1 20 1 12 1 12 6;4 5 -1 6 1 1 5"); if (panes) P("1 8 0 12 11 1 ck;0 8 1 1 11 12 cm"); { int e = a["exhibit"] > 0 ? a["exhibit"] - 1 : Rnd(3, SmallThings.Length); P(SmallThings[e]); } break;
                case 16: At(20, 9); P("0 0 1 1 24 1 1m;0 0 7 1 24 1 1m;0 3 0 20 1 9 2;0 11 1 20 1 8 2;0 19 2 20 1 7 2;1 23 7 18 1 1 1"); { string s = ""; for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) s += Small_Pot(2 + i * 6, 4 + j * 8, 2 + j, i + j * 7) + ";"; if (things) P(s); } break;
                case 17: At(18, 12); P("0 0 0 18 8 12 1;0 3 0 18 1 12 3;2 0 0 2 8 12 5m;0 0 0 1 8 1 5q;0 0 0 18 1 12 3;8 4 -1 2 3 1 5;8 5 -2 2 1 1 6;-1 4 5 1 1 2 5m"); if (doors != 1) P("1 2 1 16 6 10 0;0 8 11 18 8 4 1;1 8 10 16 6 2 0;1 8 12 16 7 1 8;2 8 11 2 8 4 5m;0 16 12 18 1 3 1;2 16 12 2 1 3 5m"); else P("0 8 0 18 2 12 1;0 10 1 18 2 10 1;0 12 3 18 1 6 1;2 8 0 2 2 12 5m;2 10 1 2 2 10 5m;2 12 3 2 1 6 5m;8 7 -1 2 2 1 7"); if (things && doors != 1) P("1 2 1 16 5 10 Y;2 7 2 14 1 8 y;4 8 3 9 1 6 Y;6 9 4 5 1 4 y;3 8 2 1 1 1 r;8 10 5 2 1 1 b;12 9 3 1 1 1 e;14 8 6 2 1 2 r;5 8 1 2 1 1 h;10 8 1 3 1 1 h;11 9 6 3 2 3 5;12 11 7 1 1 1 7;6 0 -3 1 1 1 y;13 0 -2 1 1 1 Y;3 0 -4 2 1 1 y"); break;
                default: At(14, 12); P("1 0 1 2 1 2 kq;0 1 0 14 17 12 1;0 18 0 14 1 12 3;0 1 0 1 17 1 3m"); if (doors != 1) P("1 2 0 12 15 10 0;1 2 10 12 15 1 3;1 9 1 12 1 9 2;-2 2 -12 2 15 12 2;-3 3 -11 1 13 10 1;e-4 6 -9 1 7 7 5;-4 9 -9 1 1 7 5;-4 6 -6 1 7 1 5;0 4 -1 1 2 2 5;0 13 -1 1 2 2 5"); else P("1 2 -1 12 15 1 2;2 3 -1 10 13 1 1;r3 6 -2 7 7 1 5;6 6 -2 1 7 1 5;3 9 -2 7 1 1 5;11 12 -2 2 2 1 5;0 4 -1 1 2 1 5;0 13 -1 1 2 1 5"); if (things && doors != 1) P("2 2 3 4 1 6 y;7 2 3 4 1 6 Y;2 3 3 4 1 6 Y;7 3 3 4 1 6 y;4 4 3 4 1 6 y;2 10 3 4 3 4 H;3 13 4 2 1 2 n;8 10 3 4 1 5 e;8 11 3 4 1 5 h;8 12 3 4 1 5 e"); if (things) P("4 19 4 5 1 4 r;5 20 5 4 1 3 b;11 19 3 2 4 2 Y"); break;
            }
        }
        int Rgb(byte c) { var p = g.S.Palette[c]; return p[0] << 16 | p[1] << 8 | p[2]; }

        public GeneratedShape Build()
        {
            if (a["size"] < 160) { Small(); Join(g.S, 1); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S; }
            switch (kind) { case 0: Secretary(); break; case 1: RollTop(); break; case 2: Commode(); break; case 3: Armoire(); break; case 4: Hutch(); break; case 5: China(); break; case 6: Sideboard(); break; case 7: Bookcase(); break; case 8: Apothecary(); break; case 9: Curiosity(); break; case 10: Vanity(); break; case 11: Hallstand(); break; case 12: Tansu(); break; case 13: Kaidan(); break; case 14: Chigaidana(); break; case 15: Showcase(); break; case 16: Plants(); break; case 17: Treasure(); break; default: SafeBox(); break; }
            Crumbs(g.S, 5); Join(g.S, 1); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        double Edge => post > 1 ? 4.6 : 1.7;                                       // how wide the wood is at the corners of the front
        bool Opened(int i, int n, bool usual = false) => doors == 0 ? usual : doors == 3 || doors == 2 && i == seed % n;
        /// <summary>Doors side by side, in pairs that meet in the middle.</summary>
        void Doors(double x0, double x1, double y0, double y1, double z, int n, Leaf what, int rows, bool usual = false)
        {
            // one door may be a voxel wider than the others: its panel stays like theirs
            double least = 1e9; for (int i = 0; i < n; i++) { var (p, q) = Cell(x0, x1, i, n); least = Min(least, q - p); }
            for (int i = 0; i < n; i++) { var (p, q) = Cell(x0, x1, i, n); Door(p + Px, y0, q - Px, y1, z, n > 1 && (i % 2 == 1 || i == n - 1) ? 1 : -1, what, rows, Opened(i, n, usual), q - p - least); }
        }
        void Stiles(double x0, double x1, double y0, double y1, double z) { if (post > 1) { Bx(x0, y0, z, x0 + Edge, y1, z + 2, W[0]); Bx(x1 - Edge, y0, z, x1, y1, z + 2, W[0]); Corner(x0 + 2.4, y0, y1, z); Corner(x1 - 2.4, y0, y1, z); } }
        void Drawers(double x0, double x1, double y0, double y1, double z, int n, int rows, double pull = 0) { for (int i = 0; i < n; i++) for (int j = 0; j < rows; j++) { var (p, q) = Cell(x0, x1, i, n); var (b, t) = Cell(y0, y1, j, rows); Drawer(p, b, q, t, z, pull > 0 && (i + j * 2) % 3 == seed % 3 && j == rows - 1 ? pull : 0, many[(i + j) % 8]); } }
        void Shelf(double x0, double x1, double y, double z0, double z1) => Bx(x0, y, z0, x1, y + 1.1, z1, W[1]);

        /// <summary>Two boxes of drawers with a place for the knees between them and the board of a desk; gives its height.</summary>
        double Pedestals(double hw, double d, double knee, double high, int rows)
        {
            double y0 = Foot, y1 = y0 + high;
            foreach (int s in new[] { -1, 1 })
            {
                double xa = s < 0 ? -hw : knee, xb = s < 0 ? -knee : hw; Stand(xa, xb, -d, d); Case(xa, y0, -d, xb, y1, d); double e0 = s < 0 ? Edge : 1.7, e1 = s < 0 ? 1.7 : Edge; if (post > 1) { Bx(s < 0 ? xa : xb - Edge, y0, -d, s < 0 ? xa + Edge : xb, y1, -d + 2, W[0]); Corner(s < 0 ? xa + 2.4 : xb - 2.4, y0, y1, -d); }
                Drawers(xa + e0, xb - e1, y0 + 1.7, y1 - 1.7, -d, 1, rows, Opened(s < 0 ? 0 : 1, 2) ? 6 : 0);
            }
            Bx(-knee, y0 + high * 0.3, d - 1.8, knee, y1, d, D[0]); F(-knee, y1 - 8, -d, knee, y1, -d + 1.8, (x, y, z) => { double k = style == 2 ? Pow(Abs(x) / knee, 1.6) + (y - y1 + 8) / 7.0 : Sqrt(Sq(x / knee) + Sq((y - y1 + 8) / 6.4)); return k < 1 ? 0 : k < 1.12 ? D[1] : W[1]; });
            double t = y1 + 2.2; Bm(-hw - 1.8, y1, -d - 1.8, hw + 1.8, t, d, W); Bx(-hw - 1.8, y1, -d - 1.8 - Px * 0, hw + 1.8, y1 + Px, -d - 1.8 + Px, D[1]); return t;
        }
        void Leather(double x0, double x1, double y, double z0, double z1) { Bx(x0, y - Px, z0, x1, y, z1, m0); Bx(x0 + Max(0.8, Px), y - Px, z0 + Max(0.8, Px), x1 - Max(0.8, Px), y, z1, c2); }

        void Secretary()
        {
            double hw = 26 * ex, d = 11, knee = Max(8.4, hw * 0.36), t = Pedestals(hw, d, knee, 26, 3), zu = -0.6; Leather(-hw * 0.62, hw * 0.62, t, -d, zu);
            // little drawers at the sides of a niche
            double y2 = t + 11; Bx(-knee, t, d - 1.7, knee, y2, d, D[0]); foreach (int s in new[] { -1, 1 }) { double xa = s < 0 ? -hw : knee, xb = s < 0 ? -knee : hw; Case(xa, t, zu, xb, y2, d); Drawers(xa + 1.7, xb - 1.7, t + 1, y2 - 1, zu, 1, 2); }
            F(-knee, y2 - 6, zu, knee, y2, zu + 1.6, (x, y, z) => { double k = Sqrt(Sq(x / knee) + Sq((y - y2 + 6) / 5)); return k < 1 ? 0 : W[1]; }); Bm(-hw - 1, y2, zu - 1, hw + 1, y2 + 1.6, d, D);
            // three doors with mirrors
            double y3 = y2 + 1.6, y4 = y3 + 33; Case(-hw, y3, zu, hw, y4, d); foreach (int s in new[] { -1, 1 }) Bx(s * knee - 0.9, y3, zu, s * knee + 0.9, y4, d - 1, W[0]); Stiles(-hw, hw, y3, y4, zu); bool plain = a["panel"] > 0;
            Doors(-hw + Edge, -knee - 0.9, y3 + 1.7, y4 - 1.7, zu, 1, plain ? Leaf.Wood : Leaf.Mirror, 1); Turn(0, 0, 0, 0, () => Doors(-hw + Edge, -knee - 0.9, y3 + 1.7, y4 - 1.7, zu, 1, plain ? Leaf.Wood : Leaf.Mirror, 1), true); Doors(-knee + 0.9, knee - 0.9, y3 + 1.7, y4 - 1.7, zu, knee > 12 ? 2 : 1, Leaf.Mirror, 1);
            for (int i = 1; i < 3; i++) Shelf(-hw + 1.7, hw - 1.7, y3 + i * 11, zu + 1, d - 1.7); if (things && doors > 1) for (int i = 0; i < 3; i++) { double y = y3 + (i == 0 ? 1.7 : i * 11 + 1.1); Books(-hw + 2.4, -knee - 1.4, y, 3, 6, 8.6, i + 3); Books(knee + 1.4, hw - 2.4, y, 3, 6, 8.6, i + 8); Thing(seed + i, 0, y, 4, 8.6); }
            Crown(-hw, hw, zu, d, Cornice(-hw, hw, zu, d, y4));
            if (!things) return; Papers(0, t, -6.6); Ink(-7.6, t, -5); Candle(hw * 0.72, t, -6, 11); Pile(-hw * 0.74, t, -6.4, 3, 4); Vase(-2.6, t, 6, 8, seed, c0, gold); Skull(3.4, t, 5.4, 2.1);
        }

        void RollTop()
        {
            double hw = 27 * ex, d = 13, t = Pedestals(hw, d, Max(9, hw * 0.38), 24, 3), h = 18, zt = d - 9, zf = -d + 4, done = doors switch { 1 => 0.02, 2 => 0.36, 3 => 0.90, _ => 0.52 }; Leather(-hw * 0.60, hw * 0.60, t, -d, d - 9);
            double Front(double v) => zt - (zt - zf) * Sqrt(Max(0, 1 - Sq(Clamp(v, 0, 1))));
            // pigeonholes with letters over little drawers
            double zp = d - 8.4; Bx(-hw + 1.8, t, zp, hw - 1.8, t + h, d, W[2]); int n = Max(3, I(hw / 3.4)); double cw = (2 * hw - 5) / n; for (int i = 0; i < n; i++)
            {
                double x = -hw + 2.5 + i * cw; Drawer(x, t + 0.6, x + cw, t + 4.6, zp); for (int j = 0; j < 2; j++) { double y = t + 5.4 + j * 5.8; if (j == 1 && i % 3 == 1) { Bx(x + 0.5, t + 5.4, zp, x + cw - 0.5, y + 5, d - 1.8, 0); Bx(x + 0.5, t + 5.4, d - 1.8, x + cw - 0.5, y + 5, d - 1.8 + Px, D[0]); continue; } Bx(x + 0.5, y, zp, x + cw - 0.5, y + 5, d - 1.8, 0); Bx(x + 0.5, y, d - 1.8, x + cw - 0.5, y + 5, d - 1.8 + Px, D[0]); }
                if (things) { int k = (int)(Any(i, 60) * 4); if (i % 3 == 1) Books(x + 0.7, x + cw - 0.7, t + 5.4, zp + 0.6, 5, 9.6, i + 30); else for (int j = 0; j < 2; j++) { double y = t + 5.4 + j * 5.8; if ((k + j) % 4 == 0) for (int q = 0; q < 3; q++) { double sx = x + 1.6 + (q == 2 ? 0.8 : q * 1.6), sy = y + (q == 2 ? 2.0 : 0.8); R(sx, sy, zp + 0.4, sx, sy, d - 2, 0.85, 0.85, q == 2 ? white : cream, true); } else if ((k + j) % 4 < 3) for (int q = 0; q < 3; q++) Bx(x + 0.9, y + q * 1.1, zp + 0.5 + 0.4 * q, x + cw - 1.2 - q * 0.5, y + (q + 1) * 1.1, d - 2, q == 1 ? c1 : q == 0 ? cream : white); } }
            }
            // curved sides, the top and the slats that roll up
            foreach (int s in new[] { -1, 1 }) F(s < 0 ? -hw : hw - 1.9, t, zf - 1, s < 0 ? -hw + 1.9 : hw, t + h, d, (x, y, z) => { double v = (y - t) / h, k = z - Front(v) + 1; return k < 0 ? 0 : k < 1.4 ? D[1] : W[0]; }); Bm(-hw - 1.4, t + h, zt - 2, hw + 1.4, t + h + 2, d, W);
            F(-hw + 1.9, t, zf - 1, hw - 1.9, t + h, zt + 2, (x, y, z) => { double v = (y - t) / h, k = z - Front(v); if (v < done || k < 0 || k > 1.8) return 0; double s = Frac(Asin(Clamp(v, 0, 1)) * h * 1.15 / 2.0); return s > 0.70 ? k < Px ? 0 : D[0] : W[1]; });
            { double y = t + done * h, z = Front(done); Bx(-hw + 1.9, y, z - 0.8, hw - 1.9, y + 1.8, z + 1.4, D[1]); foreach (int s in new[] { -1, 1 }) Knob(s * hw * 0.5, y + 0.9, z - 0.8); }
            double y3 = t + h + 2; if (top != 2 && top != 1) Crown(-hw, hw, zt - 1, d, y3); else if (things) { Clock(0, y3, d - 4.4, 12); Pile(-hw * 0.62, y3, d - 4.4, 4, 9); Flowers(hw * 0.66, y3, d - 4.4, 14, seed); }
            if (!things) return; Papers(0, t, -7.4); Ink(-8, t, -6.6); double lx = hw * 0.56; L(lx, t, -6, new[] { 0, 2.6, 1, 2.6, 1.3, 0.7, 8, 0.6 }, m0); if (done > 0.3) F(lx - 4.4, t + 7, -8.4, lx + 4.4, t + 10.6, -3.6, (x, y, z) => { double v = (t + 10.6 - y) / 3.6; return Abs(z + 6) < 0.8 + 1.7 * v && Abs(x - lx) < 4.4 ? v > 0.85 ? flame : leaf : 0; });
        }

        /// <summary>White marble with a few grey veins.</summary>
        byte Vein(double x, double z) => Abs(Sin(x * 0.085 + z * 0.12 + 3.4 * Noise(x * 0.07 + 30, z * 0.07 + 30, seed))) < 0.075 * Px ? marble1 : marble;
        void Commode()
        {
            double hw = 24 * ex, d = 10, y0 = Foot, H = 25; double Bulge(double y) { double v = Clamp((y - y0) / H, 0, 1); return 3.4 * Sin(PI * Pow(v, 0.62)) - 0.8 * v; } double Wave(double x) => 1.5 * Cos(PI * x / hw * 1.0) + 0.6 * Cos(PI * x / hw * 3); double Fr(double x, double y) => -d - Bulge(y) - Wave(x); double Sd(double y) => hw + 0.55 * Bulge(y);
            Stand(-hw, hw, -d, d); int rows = H > 22 ? 3 : 2; double rh = (H - 3) / rows, lw = Max(0.6, Px);
            F(-hw - 4, y0, -d - 8, hw + 4, y0 + H, d, (x, y, z) =>
            {
                double w = Sd(y), ax = Abs(x), corner = Max(0, ax - w + 2.4), k = z - Fr(x, y) - corner * corner * 0.5; if (ax > w || k < 0) return 0; if (k > 2.2 && ax < w - 2.2 && z < d - 1.7 && y > y0 + 1.7 && y < y0 + H - 1.7) return 0;
                double v = y - y0 - 1.5; int r = (int)Floor(v / rh); double q = v - r * rh; if (ax > w - 2.6) return z < Fr(x, y) + 4 && rich ? Frac(y / 3.2) < 0.5 || y > y0 + H - 5 || y < y0 + 4 ? m0 : m2 : k < 1.1 ? D[0] : W[2];
                if (k > 1.1) return ax > w - Px - 0.01 ? W[2] : W[0]; if (v < 0 || r >= rows) return D[1]; if (q < lw && !(ax < Min(hw * 0.36, rows * rh * 0.46) && r > 0)) return D[0]; double p = x + w - 2.8, iw = 2 * (w - 2.8); byte c; double mid = Min(hw * 0.36, rows * rh * 0.46); if (ax < mid) Relief(x + mid, v, 2 * mid, rows * rh, panel < 3 ? 7 : panel, out c); else Relief(ax - mid, q, iw / 2 - mid, rh, 2, out c); return c;
            });
            for (int r = 0; r < rows; r++) foreach (int s in new[] { -1, 1 }) { double y = y0 + 1.5 + (r + 0.5) * rh, x = s * (Min(hw * 0.36, (H - 3) * 0.46) + hw - 2.8) / 2; Pull(x, y, Fr(x, y), 5.6); }             F(-7, y0 - 3.4, Fr(0, y0) - 0.4, 7, y0 + 1, Fr(0, y0) + 1.6, (x, y, z) => y > y0 - 3.4 * Sqrt(Max(0, 1 - Sq(x / 7))) ? Abs(x) < 2.4 && z < Fr(0, y0) + 0.6 ? m0 : D[1] : 0);
            double yt = y0 + H; F(-hw - 6, yt, -d - 9, hw + 6, yt + 2.4, d, (x, y, z) => { double e = y - yt < 0.9 ? 0.6 : 1.8, w = Sd(yt) + e, k = z - Fr(x, yt) + e, ax = Abs(x), corner = Max(0, ax - w + 2.4); if (ax > w || k < corner * corner * 0.5) return 0; return y - yt < 0.9 ? marble1 : Vein(x, z); });
            yt += 2.4; if (top > 2) Crown(-hw, hw, d - 4, d, yt); if (!things) return; if (top <= 2) { Clock(0, yt, 1, 15); Candelabra(-hw * 0.66, yt, 0, 17); Candelabra(hw * 0.66, yt, 0, 17); } else { Candle(-hw * 0.6, yt, -3, 10); Candle(hw * 0.6, yt, -3, 10); }
        }

        void Dress(double x, double y, double z, double h, int id) { byte c = many[Mod(id * 3 + 1, 8)], b = many[Mod(id * 5 + 2, 8)]; double w = 1.3; R(x, y, z, x, y - 1.4, z, 0.4, 0.4, m1); F(x - w, y - 1.4 - h, z - 5, x + w, y - 1.2, z + 5, (px, py, pz) => { double v = (y - 1.4 - py) / h, half = v < 0.12 ? 1.2 + 24 * v : v < 0.4 ? 4.1 : 3.4 + 1.4 * v; return Abs(pz - z) < half && Abs(px - x) < (v < 0.1 ? 0.8 : w) ? id % 3 == 0 && Frac(v * 9) < 0.22 ? b : v > 0.93 ? b : c : 0; }); }
        void Armoire()
        {
            double hw = 27 * ex, d = 10.5, y0 = Stand(-hw, hw, -d, d), yb = y0 + 11; int n = Max(1, I(ex * 2)); bool any = doors > 1; Case(-hw, y0, -d, hw, yb, d); Drawers(-hw + 1.7, hw - 1.7, y0 + 1.5, yb - 1, -d, n, 1, any ? 5 : 0); Bm(-hw - 0.9, yb, -d - 0.9, hw + 0.9, yb + 1.4, d, D);
            yb += 1.4; double y1 = yb + 57; Case(-hw, yb, -d, hw, y1, d); Stiles(-hw, hw, yb, y1, -d); if (n > 2) for (int i = 2; i < n; i += 2) { double x = -hw + Edge + i * (2 * hw - 2 * Edge) / n; Bx(x - 0.8, yb, -d + 1, x + 0.8, y1, d - 1, W[0]); }
            Shelf(-hw + 1.7, hw - 1.7, y1 - 12, -d + 1.6, d - 1.7); if (any) { R(-hw + 1, y1 - 14.4, 0, hw - 1, y1 - 14.4, 0, 0.6, 0.6, m0, true); if (things) { int id = seed; for (double x = -hw + 4.4; x < hw - 3.6; x += 3.2 + 1.3 * Any(id, 11)) { id++; if (Any(id, 12) < 0.12) continue; Dress(x, y1 - 14.4, 0, 22 + 12 * Any(id, 13), id); } for (double x = -hw + 6; x < hw - 4; x += 10.4) { id++; if (id % 3 == 0) Spin(1, x, y1 - 10.9, 0, 0, 6, 4.4, (q, t, dd) => dd > 4.2 ? c1 : c0); else for (int j = 0; j < 4; j++) Bx(x - 4, y1 - 10.9 + j * 1.6, -5, x + 4, y1 - 9.5 + j * 1.6, 5, many[Mod(id + j * 2, 8)]); } for (double x = -hw + 6; x < hw - 5; x += 9) foreach (int s in new[] { -1, 1 }) { O(x + s * 1.5, yb + 2.7, -2, 1.2, black, 1.0, 3); Bx(x + s * 1.5 - 1, yb + 1.7, 0, x + s * 1.5 + 1, yb + 5.6, 2, black); } } }
            Doors(-hw + Edge, hw - Edge, yb + 1.7, y1 - 1.7, -d, n, a["panes"] == 0 && panel == 1 && style == 7 ? Leaf.Mirror : Leaf.Wood, 2); Crown(-hw, hw, -d, d, Cornice(-hw, hw, -d, d, y1));
        }

        void Hutch()
        {
            double hw = 29 * ex, d = 11, y0 = Stand(-hw, hw, -d, d), y1 = y0 + 32; int n = Max(2, I(ex * 3)); Case(-hw, y0, -d, hw, y1, d); Stiles(-hw, hw, y0, y1, -d); Bx(-hw + 1.7, y1 - 10.4, -d, hw - 1.7, y1 - 9.2, d, W[1]); Drawers(-hw + Edge, hw - Edge, y1 - 9.2, y1 - 1.4, -d, n, 1, doors == 3 ? 6 : 0);
            Shelf(-hw + 1.7, hw - 1.7, y0 + 11, -d + 1.6, d - 1.7); if (things && doors > 1) for (int i = 0; i < 2; i++) for (double x = -hw + 6; x < hw - 5; x += 8.6) { int id = (int)(Any((int)(x * 3), i + 20) * 40); double y = i == 0 ? y0 + 1.7 : y0 + 12.1; if (id % 3 == 0) { Spin(1, x, y, 0, 0, 5, 3.6, (q, t, dd) => dd > 4.2 ? m1 : m0); R(x - 3.6, y + 4, 0, x + 3.6, y + 4, 0, 0.6, 0.6, m2); } else if (id % 3 == 1) Jar(x, y, 0, 3, 8, clay, cream, false); else for (int j = 0; j < 5; j++) Spin(1, x, y + j * 1.1, 0, 0, 1, 3.6, (q, t, dd) => q > 2.9 ? c0 : white); }
            Doors(-hw + Edge, hw - Edge, y0 + 1.7, y1 - 10.4, -d, n, Leaf.Wood, 1); Bm(-hw - 1.6, y1, -d - 1.6, hw + 1.6, y1 + 2, d, W);
            // open shelves with plates, cups on hooks
            double t = y1 + 2, z0 = 0.6, y2 = t + 46; Case(-hw + 1, t, z0, hw - 1, y2, d); for (int i = 0; i < 3; i++)
            {
                double y = t + (i == 0 ? 0 : 1.2 + i * 14.4), up = i == 0 ? 15 : 13; if (i > 0) { Shelf(-hw + 2.7, hw - 2.7, y - 1.1, z0, d - 1.7); Bx(-hw + 2.7, y + 0.6, z0, hw - 2.7, y + 1.4, z0 + 0.8, W[1]); }
                if (!things) continue; double step = i == 0 ? 11.4 : 9.4, r = i == 0 ? 4.6 : 4.2; int m = Max(1, (int)((2 * hw - 8) / step)); for (int j = 0; j < m; j++) { double x = (j - (m - 1) / 2.0) * step; if (i == 0) { if (j % 3 == 1) Teapot(x, y, 5, 3.4); else if (j % 3 == 2) Jar(x, y, 5, 3, 9, white, c0); else Vase(x, y, 5, 11, j + seed, c0, gold); } else Plate(x, y, d - 3.4, r, i * 5 + j); }
                if (i < 2) { int cups = Max(3, I((2 * hw - 8) / 8.4)); for (int j = 0; j < cups; j++) { double x = (j - (cups - 1) / 2.0) * (2 * hw - 8) / cups, yy = t + 1.2 + (i + 1) * 14.4 - 1.1; Bx(x - 0.4, yy - 1.4, z0 + 1.6, x + 0.4, yy, z0 + 2.4, m0); L(Snap(x), yy - 4.4, z0 + 2, new[] { 0, 1.1, 0.8, 1.7, 3, 1.7 }, white, 0, (h, a1) => h > 1.2 && h < 1.2 + Max(0.8, Px) ? c0 : white); } }
            }
            F(-hw + 2.7, y2 - 4.6, z0, hw - 2.7, y2 - 1.6, z0 + 1.2, (x, y, z) => y > y2 - 3.2 - 1.3 * Abs(Sin(x * 0.55)) ? W[1] : 0); Crown(-hw + 1, hw - 1, z0, d, Cornice(-hw + 1, hw - 1, z0, d, y2));
        }

        void China()
        {
            double hw = 22 * ex, d = 9, y0 = Stand(-hw, hw, -d, d), y1 = y0 + 13; int n = Max(1, I(ex * 2)); Case(-hw - 1, y0, -d - 1, hw + 1, y1, d); Drawers(-hw + 0.7, hw - 0.7, y0 + 1.5, y1 - 1, -d - 1, n, 1, doors == 3 ? 5 : 0); Bm(-hw - 2, y1, -d - 2, hw + 2, y1 + 1.6, d, D);
            double b = y1 + 1.6, y2 = b + 49; Case(-hw, b, -d, hw, y2, d, false, false); Bx(-hw + 1.7, b + 1.7, d - 1.7 - Px, hw - 1.7, y2 - 1.7, d - 1.7, mirror); foreach (int s in new[] { -1, 1 }) { double x = s < 0 ? -hw : hw - 1.7; Bx(x, b + 4, -d + 3, x + 1.7, y2 - 4, d - 3, 0); if (panes) Bx(x + 0.5, b + 4, -d + 3, x + 0.5 + Px, y2 - 4, d - 3, glass); Bx(x, b + 24, -d + 3, x + 1.7, b + 25.2, d - 3, W[2]); }
            for (int i = 0; i < 4; i++)
            {
                double y = b + 1.7 + i * 11.8; if (i > 0) Bx(-hw + 1.7, y - 0.8, -d + 1.4, hw - 1.7, y, d - 1.7, panes ? glass : W[1]); if (!things) continue; int m = Max(2, I(2 * hw / 8.4)); double step = (2 * hw - 5) / m; for (int j = 0; j < m; j++) { double x = -hw + 2.5 + (j + 0.5) * step, z = j % 2 == 0 ? 1 : 0; int id = (i * 3 + j * 2 + seed) % 8; if (id == 0) Teapot(x, y, z, 2.9); else if (id == 1 || id == 5) Plate(x, y, 4, 4, id + j); else if (id == 2) { Cup(x, y, z, 2.1, white); } else if (id == 3) Vase(x, y, z, 9.4, seed + j, c0, white); else if (id == 4) Goblet(x, y, z, 7.4, m0, c0); else if (id == 6) Vase(x, y, z, 8.6, seed + j + 2, white, c0); else Jar(x, y, z, 2.5, 8.4, white, c0); }
            }
            Stiles(-hw, hw, b, y2, -d); Doors(-hw + Edge, hw - Edge, b + 1.7, y2 - 1.7, -d, n, Leaf.Glass, 1); Crown(-hw, hw, -d, d, Cornice(-hw, hw, -d, d, y2));
        }

        void Sideboard()
        {
            double hw = 40 * ex, d = 11, mid = hw * 0.34, y0 = Stand(-hw, hw, -d, d), y1 = y0 + 27; Case(-hw, y0, -d, hw, y1, d); Stiles(-hw, hw, y0, y1, -d); foreach (int s in new[] { -1, 1 }) Bx(s * mid - 0.9, y0, -d, s * mid + 0.9, y1, d - 1, W[0]);
            Drawers(-mid + 0.9, mid - 0.9, y0 + 1.5, y1 - 1.5, -d, 1, 3, doors == 3 ? 6 : 0); if (things && doors > 1) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) Bottle(s * (mid + 5 + i * 5), y0 + 1.7, 0, 1.9, 14, i % 2 == 0 ? leaf : many[1], cream);
            int n = Max(1, I(ex * 1.4)); Doors(-hw + Edge, -mid - 0.9, y0 + 1.5, y1 - 1.5, -d, n, Leaf.Wood, 1); Turn(0, 0, 0, 0, () => Doors(-hw + Edge, -mid - 0.9, y0 + 1.5, y1 - 1.5, -d, n, Leaf.Wood, 1), true); Bx(-hw - 1.8, y1, -d - 1.8, hw + 1.8, y1 + 2.2, d, rich ? marble : W[1]);
            // the back with a mirror between columns that carry a shelf
            double t = y1 + 2.2, y2 = t + 25, zb = d - 3, bw = hw - 2; Bx(-bw, t, zb, bw, y2, d, W[0]); Bx(-bw + 9, t + 3, zb - Px, bw - 9, y2 - 2.4, zb + 1, W[1]); F(-bw + 10, t + 4, zb - Px, bw - 10, y2 - 3.4, zb, (x, y, z) => { double e = Min(bw - 10 - Abs(x), Min(y - t - 4, y2 - 3.4 - y)); return e < 0.8 && rich ? m0 : Abs(Frac((x + y * 0.7) / 26) - 0.3) < 0.07 || Abs(Frac((x + y * 0.7) / 26) - 0.44) < 0.03 ? mirror1 : mirror; }); foreach (int s in new[] { -1, 1 }) { double xa = s < 0 ? -bw + 1.4 : bw - 7.6; Bx(xa, t + 3, zb, xa + 6.2, y2 - 2.4, zb + Px, field); Carve(xa, t + 3, xa + 6.2, y2 - 2.4, zb, panel); }
            foreach (int s in new[] { -1, 1 }) foreach (double x in new[] { bw - 1.6, bw - 9.4 }) if (post > 1 && post < 5) Corner(s * x, t, y2, zb - 2.6, 1.5); else { Bx(s * x - 1.2, t, zb - 5.4, s * x + 1.2, y2, zb - 3, W[0]); foreach (double y in new[] { t, y2 - 2 }) Bx(s * x - 1.8, y, zb - 6, s * x + 1.8, y + 2, zb - 2.4, D[1]); }
            Bm(-hw + 0.6, y2, zb - 6.6, hw - 0.6, y2 + 1.8, d, W); Crown(-bw, bw, zb - 5, d, y2 + 1.8);
            if (!things) return; byte fruit = g.C(0xb23a2c), grape = g.C(0x6a4a86); Candelabra(-hw * 0.62, t, -2, 18); Candelabra(hw * 0.62, t, -2, 18); L(0, t, -2, new[] { 0, 3, 0.8, 3, 1.2, 1, 3, 1, 4, 5, 6.4, 7 }, m0); for (int i = 0; i < 13; i++) { double a1 = i * 2.4, q = 1.5 * Sqrt(i); O(Cos(a1) * q, t + 7.4 + 2.6 * (1 - i / 13.0), -2 + Sin(a1) * q * 0.9, 1.7, i % 4 == 0 ? fruit : i % 4 == 1 ? leaf1 : i % 4 == 2 ? gold : grape); } Bottle(-hw * 0.32, t, -1, 2.3, 13, mirror1, m0); Goblet(-hw * 0.32 + 5.4, t, -4, 6.4, mirror1, mirror1); Goblet(-hw * 0.32 - 4.6, t, -4.6, 6.4, mirror1, mirror1); Teapot(hw * 0.33, t, -3, 3.4);
        }

        void Bookcase()
        {
            int bays = Max(1, I(ex * 3)); double hw = 33 * ex, d = 11, y0 = Stand(-hw, hw, -d, d), y1 = y0 + 25, bw = 2 * hw / bays; Case(-hw, y0, -d, hw, y1, d); for (int i = 1; i < bays; i++) Bx(-hw + i * bw - 1.2, y0, -d, -hw + i * bw + 1.2, y1, d - 1, W[0]);
            for (int i = 0; i < bays; i++) { double xa = -hw + i * bw + (i == 0 ? Edge : 1.2), xb = -hw + (i + 1) * bw - (i == bays - 1 ? Edge : 1.2); if (doors > 1 && things) { Books(xa + 0.6, xb - 0.6, y0 + 1.7, -4, 10, 12, i + 60); } Doors(xa, xb, y0 + 1.7, y1 - 1.7, -d, bw * u > 24 ? 2 : 1, Leaf.Wood, 1); } Bm(-hw - 1.4, y1, -d - 1.4, hw + 1.4, y1 + 1.8, d, D);
            // shelves above, a little deeper set
            double b = y1 + 1.8, y2 = b + 57, z0 = -d + 4.4; Case(-hw, b, z0, hw, y2, d); for (int i = 0; i <= bays; i++) { double x = -hw + i * bw; if (i > 0 && i < bays) { Bx(x - 1.2, b, z0, x + 1.2, y2, d - 1, W[0]); if (post > 1) Corner(x, y1 + 1.8, y2, z0, 1.7); } }
            double sh = (y2 - b - 1.7) / 4; for (int r = 0; r < 4; r++) for (int i = 0; i < bays; i++) { double xa = -hw + i * bw + (i == 0 ? 1.7 : 1.2), xb = -hw + (i + 1) * bw - (i == bays - 1 ? 1.7 : 1.2), y = b + (r == 0 ? 1.7 : r * sh + 1.1); if (r > 0) Shelf(xa, xb, r * sh + b, z0 + 0.6, d - 1.7); if (!things) continue; double tall = sh - 2.6; int id = r * 7 + i; if (Any(id, 40) < 0.30) { double cut = xa + (xb - xa) * (0.52 + 0.2 * Any(id, 41)); Books(xa + 0.4, cut - 1, y, z0 + 2, 9, tall, id); Thing(id + seed, (cut + xb) / 2, y, z0 + 5, tall * 0.9); } else Books(xa + 0.4, xb - 0.4, y, z0 + 2 - 0.9 * Any(id, 42), 9, tall, id); }
            Stiles(-hw, hw, b, y2, z0); if (doors > 0) for (int i = 0; i < bays; i++) Doors(-hw + i * bw + (i == 0 ? Edge : 1.2), -hw + (i + 1) * bw - (i == bays - 1 ? Edge : 1.2), b + 1.2, y2 - 1.7, z0, bw * u > 24 ? 2 : 1, Leaf.Glass, 1);
            double yc = Cornice(-hw, hw, z0, d, y2); Crown(-hw, hw, z0, d, yc); if (!things || doors > 1) return;
            // a ladder on a rail
            double lx = hw * 0.52, yr = y2 - 5; R(-hw + 1, yr, z0 - 3.4, hw - 1, yr, z0 - 3.4, 0.8, 0.8, m0, true); for (int i = 0; i <= bays; i++) { double x = Clamp(-hw + i * bw, -hw + 0.8, hw - 0.8); Bx(x - 0.7, yr - 0.8, z0 - 4, x + 0.7, yr + 0.8, z0 + 0.6, m0); } foreach (int s in new[] { -1, 1 }) { R(lx + s * 5, 0, -d - 17, lx + s * 5, yr + 2, z0 - 4.6, 1.0, 1.0, W[0]); Bx(lx + s * 5 - 0.8, yr - 1, z0 - 5, lx + s * 5 + 0.8, yr + 1.6, z0 - 2.6, m0); } for (int i = 1; i < 11; i++) { double v = i / 11.0, y = v * (yr + 2), z = Mix(-d - 17, z0 - 4.6, v); Bx(lx - 5, y - 0.6, z - 1.4, lx + 5, y + 0.6, z + 1.4, W[1]); }
        }

        void Apothecary()
        {
            int n = Max(3, I(8 * ex)); double cw = Even(7.2), ch = Even(7.4), edge = Even(Edge), hw = Even(n * cw * 0.5 + edge), d = 11, y0 = Even(Stand(-hw, hw, -d, d)), y1 = y0 + 4 * ch + 2 * Even(1.5), xa = -n * cw * 0.5, ya = y0 + Even(1.5); Case(-hw, y0, -d, hw, y1, d); Stiles(-hw, hw, y0, y1, -d);
            for (int i = 0; i < n; i++) for (int j = 0; j < 4; j++) { bool open = doors == 3 && (i * 3 + j) % 7 == seed % 7 || doors == 2 && i == seed % n && j == 2; double x = xa + i * cw, y = ya + j * ch, z = open ? -d - 6 : -d, t = Max(1.1, 1.01 / u), e = i + j < 0 ? 0 : Px; Bx(x, y, -d, x + cw, y + ch, -d + Px, D[2]); if (open) { Bx(x + 1, y + 1, z, x + cw - 1, y + ch - 2, -d, W[2]); Bx(x + 1.7, y + ch - 2.8, z, x + cw - 1.7, y + ch - 2, -d, (i + j) % 2 == 0 ? leaf1 : gold); } Bx(x + e, y + e, z - t, x + cw, y + ch, z, W[1]); double mx = x + (cw + e) / 2, my = y + (ch + e) / 2; Sym(mx, my + Even(1.4), z - t, cw * 0.56, ch * 0.26, Px, cream); if (ch * u > 11) Sym(mx, my + Even(1.4), z - t - Px, cw * 0.36, 0.1, 0.1, ink); Sym(mx, my - Even(1.4), z - t, 1.4, 1.4, 1.2, m0); }
            F(-hw - 1.8, y1, -d - 1.8, hw + 1.8, y1 + 2.2, d, (x, y, z) => y - y1 < 0.8 ? marble1 : Vein(x, z));
            double t0 = y1 + 2.2, y2 = t0 + 40, z0 = 1; Case(-hw, t0 + 9, z0, hw, y2, d); foreach (int s in new[] { -1, 1 }) { Bm(s * (hw - 1.4) - 1.4, t0, z0, s * (hw - 1.4) + 1.4, t0 + 9, d, W); } Bx(-hw, t0, d - 1.4, hw, t0 + 9, d, field); double mid = Min(8, hw * 0.3); foreach (int s in new[] { -1, 1 }) Bx(s * mid - 0.8, t0 + 9, z0, s * mid + 0.8, y2, d - 1, W[0]);
            // jars by their colour, a niche with a mortar and a clock in the middle
            for (int r = 0; r < 3; r++) { double y = t0 + 9 + (r == 0 ? 1.7 : r * 10 + 1.1); foreach (int s in new[] { -1, 1 }) { double from = mid + 0.8, to = hw - 1.7; if (r > 0) Shelf(s < 0 ? -to : from, s < 0 ? -from : to, t0 + 9 + r * 10, z0 + 0.6, d - 1.7); if (!things) continue; int m = Max(1, (int)((to - from) / 5.6)); for (int i = 0; i < m; i++) { double x = s * (from + (i + 0.5) * (to - from) / m); int id = i + r * 5 + (s > 0 ? 3 : 0); if (r == 1) Bottle(x, y, z0 + 4, 2.1, 7.8, many[id % 8], cream); else Jar(x, y, z0 + 4, 2.3, 8.2, r == 0 ? white : (id % 2 == 0 ? clay : c0), r == 0 ? c0 : cream); } } }
            F(-mid + 0.8, y2 - 10, z0, mid - 0.8, y2 - 1.7, z0 + 1.4, (x, y, z) => { double r = mid - 0.8; return Sqrt(x * x + Sq(y - y2 + 10)) < r ? 0 : W[1]; }); if (things) { Clock(0, t0 + 10.7, z0 + 4.6, 14); L(0, t0, -5, new[] { 0, 2.4, 1, 2.0, 1.4, 1.6, 3, 2.8, 6, 3.6 }, m0, 0.9); R(0.6, t0 + 3, -5, 3.6, t0 + 9.6, -6, 0.9, 0.7, m1); double sx = hw * 0.58; L(sx, t0, -4, new[] { 0, 2.6, 1, 2.6, 1.4, 0.6, 12, 0.6 }, m0); R(sx - 6, t0 + 11.4, -4, sx + 6, t0 + 11.4, -4, 0.6, 0.6, m0); foreach (int s in new[] { -1, 1 }) { foreach (int q in new[] { -1, 1 }) R(sx + s * 6, t0 + 11.4, -4, sx + s * 6 + q * 2.4, t0 + 5, -4, 0.3, 0.3, m2); Spin(1, sx + s * 6, t0 + 4, -4, 0, 1, 3, (q, t, dd) => m0); } Pile(-hw * 0.62, t0, -4.4, 3, 12); Bottle(-hw * 0.62 + 7.4, t0, -5, 1.9, 7, many[3], cream); Bottle(-hw * 0.62 - 7, t0, -4, 1.7, 8.6, many[5], cream); }
            double yc = Cornice(-hw, hw, z0, d, y2); if (top != 2) { Crown(-hw, hw, z0, d, yc); return; } Bx(-7, yc, z0, 7, yc + 11, z0 + 1.6, W[1]); Bx(-6, yc + 1, z0 - Px, 6, yc + 10, z0, white); foreach (var (w, h) in new[] { (1.5, 4.0), (4.0, 1.5) }) Bx(-w, yc + 5.5 - h, z0 - 2 * Px, w, yc + 5.5 + h, z0 - Px, leaf);
        }

        void Curiosity()
        {
            // a table with twisted legs and crossed bars, a box full of little drawers on it
            double hw = 23 * ex, d = 9.5, yt = 30; foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) { double x = s * (hw - 2.2), z = f * (d - 2.2); Bx(x - 1.9, 0, z - 1.9, x + 1.9, 1, z + 1.9, D[0]); O(x, 2.2, z, 2.1, D[0], 1.6); Bx(x - 1.8, 3.6, z - 1.8, x + 1.8, 8, z + 1.8, W[0]); Twist(x, 8, yt - 6, z, 1.8, s); R(x, 5.6, z, 0, 5.6, 0, 0.9, 0.9, W[1]); } O(0, 6.4, 0, 2.2, rich ? m0 : D[0]); Urn(0, 7.6, 0, 6);
            Bx(-hw, yt - 6, -d, hw, yt, d, W[1]); int nd = Max(1, I(2 * ex)); Drawers(-hw + 2.6, hw - 2.6, yt - 5.4, yt - 0.6, -d, nd, 1); Bm(-hw - 1.4, yt, -d - 1.4, hw + 1.4, yt + 1.6, d + 0.4, D);
            double b = yt + 1.6, y1 = b + 33; Case(-hw, b, -d, hw, y1, d); Bx(-hw + 1.7, b + 1.7, -d + 5, hw - 1.7, y1 - 1.7, d - 1.7, W[2]); double pw = Min(8, hw * 0.36), z0 = -d + 5; int cols = Max(1, I((hw - 1.7 - pw) / 6.6)); double cw = (hw - 1.7 - pw) / cols; for (int r = 0; r < 5; r++) for (int i = 0; i < cols; i++) foreach (int s in new[] { -1, 1 }) { var (p, q) = Cell(s < 0 ? -hw + 1.7 : pw, s < 0 ? -pw : hw - 1.7, s < 0 ? cols - 1 - i : i, cols); var (y, h) = Cell(b + 1.7, y1 - 1.7, r, 5); double mx = (p + q) / 2, my = (y + h) / 2, w9 = q - p - 2 * Px, h9 = h - y - 2 * Px; Bx(p, y, z0, q, h, z0 + Px, dark); Sym(mx, my, z0, w9, h9, Px, D[0]); Sym(mx, my, z0 - Px, w9 - 2 * Px, h9 - 2 * Px, Px, bone); if (w9 * u > 5) Sym(mx, my, z0 - Px, w9 - 4 * Px, h9 - 4 * Px, Px, (r + i) % 2 == 0 ? bloom[1] : c0); Sym(mx, my, z0 - 2 * Px, 1, 1, Px, m0); }
            // the little palace in the middle
            Bx(-pw, b + 1.7, z0, pw, y1 - 1.7, d - 1.7, 0); Bx(-pw, b + 1.7, d - 2.7, pw, y1 - 1.7, d - 1.7, mirror); F(-pw, b + 1.7, -d + 2, pw, b + 2.7, d - 1.7, (x, y, z) => Mod(I(Floor(x / 1.7)) + I(Floor(z / 1.7)), 2) == 0 ? bone : black); double top1 = y1 - 11; foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { z0 + 0.4, z0 + 6 }) { Bx(s * (pw - 1.4) - 1.2, b + 2.7, z - 1.2, s * (pw - 1.4) + 1.2, b + 4, z + 1.2, m0); R(s * (pw - 1.4), b + 4, z, s * (pw - 1.4), top1 - 1, z, 0.85, 0.85, bone, true); Bx(s * (pw - 1.4) - 1.2, top1 - 1.2, z - 1.2, s * (pw - 1.4) + 1.2, top1, z + 1.2, m0); } Bx(-pw, top1, z0 - 1, pw, top1 + 1.4, d - 2, D[1]); F(-pw, top1 + 1.4, z0 - 1, pw, y1 - 1.7, z0 + 2, (x, y, z) => { double t = (y1 - 2.4 - top1 - 1.4) * (1 - Abs(x) / pw), v = y - top1 - 1.4; return v > t ? 0 : v > t - 1.3 ? m0 : bone; }); if (things) Urn(0, b + 2.7, z0 + 2.4, 9);
            Doors(-hw + 1.7, hw - 1.7, b + 1.4, y1 - 1.4, -d, 2, Leaf.Wood, 1, true);
            double yc = Cornice(-hw, hw, -d, d, y1, 0.7); Crown(-hw, hw, -d, d, yc); if (!things) return; if (top == 3 || top <= 2 || top == 8) { Skull(-hw * 0.5, yc, 2, 3); Shell(hw * 0.5, yc, 2, 3.6); GlobeAt(0, yc, 2, 3.6); }
        }

        void Vanity()
        {
            double hw = 25 * ex, d = 9, yb = 18, yt = 26; int nd = Max(1, I(ex)); foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) { double x = s * (hw - 2.4), z = f * (d - 2.4); if (feet == 8 || feet == 1) Taper(x, z, yb, s, f, 2, 0.9); else if (feet == 6 || feet == 7) Cabriole(x, z, yb, s, f, 1.2); else L(x, 0, z, new[] { 0, 1.2, 1.4, 1.9, 2.4, 1.0, 5, 1.7, 9, 1.1, 13, 1.8, 14, 1.2, 15, 1.9, yb, 1.9 }, W[0]); }
            Case(-hw, yb, -d, hw, yt, d); double mid = Min(11, hw * 0.44); foreach (int s in new[] { -1, 1 }) Drawer(s < 0 ? -hw + 1.7 : mid, yb + 1, s < 0 ? -mid : hw - 1.7, yt - 1, -d, Opened(s < 0 ? 0 : 1, 2) ? 6 : 0, c0); Drawer(-mid, yb + 3.4, mid, yt - 1, -d); F(-mid - 4, yb - 2, -d, mid + 4, yb + 3.4, -d + 1.7, (x, y, z) => { double v = Abs(x) / (mid + 4); return y > yb - 2 + 3.6 * (1 - v * v) + (v > 0.7 ? 0 : 1.2) ? W[1] : 0; }); Bm(-hw - 1.6, yt, -d - 1.6, hw + 1.6, yt + 1.8, d, W); double t = yt + 1.8;
            // the middle mirror and two wings that look inwards
            double mw = Min(11, hw * 0.46), mh = 34, z0 = d - 3; int how = style; double Arch(double x) { double v = Clamp(Abs(x) / mw, 0, 1); return how == 7 ? v < 0.34 ? 1 : v < 0.67 ? 0.90 : 0.78 : how == 2 ? 1 - 0.30 * Pow(v, 1.3) : how == 5 || how == 1 ? 0.92 : 0.70 + 0.30 * Sqrt(Max(0, 1 - v * v)); }
            F(-mw - 1.8, t, z0, mw + 1.8, t + mh + 2, z0 + 2, (x, y, z) => { double ax = Abs(x), v = y - t, lim = mh * Arch(x * mw / (mw + 1.8)); if (v > lim + 1.8 || ax > mw + 1.8) return 0; bool glassy = ax < mw - 0.4 && v > 4 && v < mh * Arch(x) - 0.4; if (!glassy) return ax > mw + 1 || v > lim + 0.8 ? D[1] : W[0]; return z > z0 + 1 ? W[0] : z < z0 + 1 - Px ? 0 : Abs(Frac((x + v * 0.7) / 19) - 0.3) < 0.07 || Abs(Frac((x + v * 0.7) / 19) - 0.45) < 0.03 ? mirror1 : mirror; });
            double wing = Min(10, hw * 0.42), wh = mh * 0.74; foreach (int s in new[] { -1, 1 }) F(s > 0 ? mw + 1 : -mw - 2 - wing, t, z0 - wing, s > 0 ? mw + 2 + wing : -mw - 1, t + wh + 3, z0 + 2.4, (x, y, z) => { double ox = Abs(x) - mw - 1.8, along = ox * 0.80 - (z - z0 - 1) * 0.60, off = ox * 0.60 + (z - z0 - 1) * 0.80, v = y - t, q = along / wing, lim = wh * (how == 7 ? q < 0.5 ? 1 : 0.88 : how == 5 || how == 1 ? 1 : 1 - 0.20 * q * q); if (along < -0.6 || q > 1 || Abs(off) > 1.1 || v > lim) return 0; bool glassy = along > 1.4 && along < wing - 1.6 && v > 4 && v < lim - 1.8; return !glassy ? q > 0.88 || v > lim - 1 ? D[1] : W[0] : off < 0.1 ? Abs(Frac((along + v * 0.7) / 15) - 0.3) < 0.08 ? mirror1 : mirror : W[0]; });
            if (top == 9 || top == 5) { Spin(2, 0, t + mh + 2.4, z0 + 1, -1.2, 0.6, 2.8, (q, a1, dd) => q < 0.9 ? gold : q < 2.8 * (0.74 + 0.26 * Cos(5 * a1)) ? c0 : 0); foreach (int s in new[] { -1, 1 }) R(s * 2, t + mh + 1.6, z0 + 0.6, s * 7, t + mh * 0.93, z0 + 0.6, 0.6, 0.5, style == 6 ? leaf : m0); } else if (top == 10) O(0, t + mh + 2.4, z0 + 1, 2.4, c0); else if (top > 2) Urn(0, t + mh + 1.4, z0 + 1, 6);
            if (things) { foreach (var (x, c, h) in new[] { (-6.4, 1, 6.4), (-3.8, 3, 5.0), (5.8, 5, 7.0) }) { O(x, t + 1.6, 1.6, 1.8, many[c], 1.7); R(x, t + 2.6, 1.6, x, t + h - 1, 1.6, 0.6, 0.5, many[c]); O(x, t + h - 0.6, 1.6, 0.8, m0); } Flowers(hw * 0.76, t, 0, 15, seed); Bx(-hw * 0.78 - 3.6, t, -4, -hw * 0.78 + 3.6, t + 3.4, 1, c2); Bx(-hw * 0.78 - 3.6, t + 1.8, -4 - Px, -hw * 0.78 + 3.6, t + 1.8 + Px, -4, m0); Bx(-hw * 0.78 - 3.6, t + 3.4, 0.4, -hw * 0.78 + 3.6, t + 7, 1.4, c2); O(-hw * 0.78, t + 3.4, -1.6, 1.6, white); O(-hw * 0.78 + 1.8, t + 3.5, -2, 1.0, gold1); Bx(-1.6, t, -7, 4.6, t + 0.9, -5, W[2]); O(-3, t + 0.6, -6, 1.9, D[0], 0.8, 1.4); Candle(hw * 0.44, t, -3, 9); }
            // a stool with a soft seat
            double sz = -d - 13; if (!things) return; foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) Taper(s * 5.4, sz + f * 3.6, 10, s, f, 1.4, 0.8); Bx(-7, 10, sz - 5, 7, 12, sz + 5, W[1]); F(-7.4, 12, sz - 5.4, 7.4, 16, sz + 5.4, (x, y, z) => { double e = Max(Abs(x) / 7.4, Abs(z - sz) / 5.4); return y < 12 + 3.6 * Sqrt(Max(0, 1 - Pow(e, 5))) ? y < 13 ? c2 : Abs(Frac(x / 4.6 + 0.5) - 0.5) < 0.1 && Abs(Frac((z - sz) / 4.6 + 0.5) - 0.5) < 0.1 ? m0 : c0 : 0; });
        }

        void Hallstand()
        {
            double hw = 24 * ex, d = 9, y0 = Stand(-hw, hw, -d, d), yb = y0 + 13; Case(-hw, y0, -d, hw, yb, d); int n = Max(1, I(ex * 2)); if (doors >= 2 && things) for (double x = -hw + 6; x < hw - 5; x += 9) foreach (int s in new[] { -1, 1 }) { O(x + s * 1.5, y0 + 2.8, -4, 1.3, black, 1.1, 3.2); Bx(x + s * 1.5 - 1, y0 + 1.7, -2, x + s * 1.5 + 1, y0 + 7, 0.6, D[0]); } Doors(-hw + 1.7, hw - 1.7, y0 + 1.4, yb - 1, -d, n, Leaf.Wood, 1);
            Bm(-hw - 1.2, yb, -d - 1.2, hw + 1.2, yb + 1.6, d, W); double t = yb + 1.6, y2 = 88, zb = d - 2; F(-hw + 5, t, -d, hw - 5, t + 3.4, zb, (x, y, z) => { double e = Max(Abs(x) / (hw - 5), Abs(z - (zb - d) / 2 + 0) / ((zb + d) / 2)); return y < t + 3.2 * Sqrt(Max(0, 1 - Pow(Min(1, e), 8))) ? Abs(Frac(x / 8) - 0.5) < 0.5 * Px / 8 ? c2 : c0 : 0; });
            foreach (int s in new[] { -1, 1 }) { double x = s * (hw - 2); Bm(x - 1.4, t, -d + 0.6, x + 1.4, t + 11, -d + 3.4, W); R(x, t + 12, -d + 1, x, t + 12, zb, 1.5, 1.5, W[2], true); O(x, t + 12, -d + 1, 1.9, D[1]); }
            // the back: carved panels, a mirror, a row of hooks, a shelf for hats
            Bx(-hw, t, zb, hw, y2, d, W[0]); double ym = t + 25, y3 = y2 - 15, mw = hw * 0.52; int cols = Max(3, I(ex * 5) | 1); double cw = (2 * hw - 2) / cols; for (int i = 0; i < cols; i++) { double xa = -hw + 1 + i * cw + 0.8; Bx(xa, t + 5, zb, xa + cw - 1.6, ym - 3, zb + Px, field); Carve(xa, t + 5, xa + cw - 1.6, ym - 3, zb, panel == 10 ? 2 : panel); }
            foreach (int s in new[] { -1, 1 }) { double xa = s < 0 ? -hw + 1.8 : mw + 2.6; double w = hw - mw - 4.4; if (w > 3) { Bx(xa, ym, zb, xa + w, y3 - 1, zb + Px, field); Carve(xa, ym, xa + w, y3 - 1, zb, panel); } }
            F(-mw - 1.8, ym - 1.8, zb - 1, mw + 1.8, y3 + 1, zb + Px, (x, y, z) => { double ax = Abs(x), my = (ym + y3) / 2, hh = (y3 - ym) / 2, e = style == 6 || style == 4 ? Sqrt(Sq(x / mw) + Sq((y - my) / hh)) * Min(mw, hh) - Min(mw, hh) : Max(ax - mw, Abs(y - my) - hh); if (e > 1.6) return 0; if (e > 0) return e > 0.9 ? D[1] : rich ? m0 : W[1]; return z < zb - Px ? 0 : Abs(Frac((x + y * 0.7) / 19) - 0.3) < 0.07 || Abs(Frac((x + y * 0.7) / 19) - 0.45) < 0.03 ? mirror1 : mirror; });
            double yh = y3 + 3.4; Bx(-hw + 1, yh - 1.4, zb - 0.8, hw - 1, yh + 1.4, zb, D[1]); int hooks = Max(4, I(ex * 6)); for (int i = 0; i < hooks; i++) { double x = -hw + 4 + i * (2 * hw - 8) / (hooks - 1); Bx(x - 0.6, yh - 0.6, zb - 3, x + 0.6, yh + 0.6, zb - 0.8, m0); O(x, yh + 1, zb - 3.4, 0.9, m1); R(x, yh - 0.4, zb - 1.4, x, yh - 2.6, zb - 2.8, 0.5, 0.5, m0); }
            Bm(-hw - 0.8, y2 - 6, zb - 8, hw + 0.8, y2 - 4.6, d, W); foreach (int s in new[] { -1, 1 }) F(s * (hw - 2) - 0.9, y2 - 13, zb - 7, s * (hw - 2) + 0.9, y2 - 6, zb, (x, y, z) => { double p = (zb - z) / 7, q = (y2 - 6 - y) / 7; return p + q < 1 ? W[2] : 0; }); Bx(-hw - 0.6, y2 - 4.6, zb - 0.6, hw + 0.6, y2, d, W[1]); Crown(-hw, hw, zb, d, y2);
            if (!things) return; foreach (var (i, len, id) in new[] { (0, 34.0, 1), (hooks - 1, 38.0, 2), (hooks - 2, 25.0, 4) }) { double x = -hw + 4 + i * (2 * hw - 8) / (hooks - 1); byte c = many[Mod(id * 3 + seed, 8)], c9 = many[Mod(id * 5 + seed, 8)]; F(x - 5, yh - 2 - len, zb - 6, x + 5, yh, zb, (px, y, z) => { double v = (yh - y) / len, w = 1.4 + 3.2 * Min(1, v * 4) + 0.4 * Sin(px * 1.6 + v * 5), dz = 2.0 + 1.2 * Sin(Min(1, v) * PI) + 0.5 * Cos(px * 2); if (v < 0.02 || v > 1 || Abs(px - x) > w || zb - 0.4 - z > dz || z > zb - 0.4) return 0; return v > 0.10 && v < 0.94 && Abs(px - x) < 0.6 && zb - 0.4 - z > dz - Px * 1.2 ? c9 : c; }); }
            foreach (var (x, c) in new[] { (-hw * 0.52, 2), (hw * 0.18, 1) }) { Spin(1, x, y2 - 4.6, zb - 4, 0, 1, 4.4, (q, a1, dd) => many[c]); Spin(1, x, y2 - 3.6, zb - 4, 0, 3.4, 2.8, (q, a1, dd) => dd < 1.2 ? cream : many[c]); }
            double ux = -hw - 7, uz = 0; Spin(1, ux, 0, uz, 0, 1.4, 5, (q, a1, dd) => m2); Spin(1, ux, 13, uz, 0, 1.2, 5, (q, a1, dd) => q > 3.8 ? m0 : 0); for (int i = 0; i < 5; i++) { double q = i * 2 * PI / 5; R(ux + Cos(q) * 4.4, 0.6, uz + Sin(q) * 4.4, ux + Cos(q) * 4.4, 13.6, uz + Sin(q) * 4.4, 0.6, 0.6, m0); } Bx(-hw - 4, 12.8, -0.8, -hw + 0.4, 14.4, 0.8, m0); foreach (var (ox, oz, c) in new[] { (1.6, 0.8, 0), (-1.8, 1.2, 1), (0.2, -2.0, 7) }) { R(ux + ox, 1.4, uz + oz, ux + ox * 1.1, 17, uz + oz * 1.1, 0.7, 1.5, many[c]); R(ux + ox * 1.1, 17, uz + oz * 1.1, ux + ox * 1.1, 22, uz + oz * 1.1, 0.6, 0.6, D[0]); R(ux + ox * 1.1, 22, uz + oz * 1.1, ux + ox * 1.1 + 2, 22.4, uz + oz * 1.1, 0.7, 0.7, D[0]); }
        }

        // ---- Japanese pieces ----
        void IronCorners(double x0, double y0, double x1, double y1, double z, double arm = 5, double w = 1.6, bool sides = true)
        {
            foreach (int s in new[] { -1, 1 }) foreach (int v in new[] { -1, 1 })
                {
                    double x = s < 0 ? x0 : x1, y = v < 0 ? y0 : y1; Bx(Min(x, x - s * arm), Min(y, y - v * w), z - Px, Max(x, x - s * arm), Max(y, y - v * w), z, m0); Bx(Min(x, x - s * w), Min(y, y - v * arm), z - Px, Max(x, x - s * w), Max(y, y - v * arm), z, m0); if (!sides) continue;
                    double sx = s < 0 ? x0 - Px : x1; Bx(sx, Min(y, y - v * w), z - Px, sx + Px, Max(y, y - v * w), z + arm, m0); Bx(sx, Min(y, y - v * arm), z - Px, sx + Px, Max(y, y - v * arm), z + w, m0);
                }
        }
        /// <summary>A handle that hangs from two studs.</summary>
        void Ring(double x, double y, double z, double r) => Bail(x, y, z, 2 * r, Max(r * 0.8, r * u > 1.5 ? 2.01 * Px : 0), 1.3);
        void TanDrawer(double x0, double y0, double x1, double y1, double z, double pull)
        {
            double t = Max(1.1, 1.01 / u), gap = Max(0.35, Px), w = x1 - x0, h = y1 - y0, f = z - pull, mx = (x0 + x1) / 2, my = (y0 + y1) / 2; Bx(x0, y0, z, x1, y1, z + Px, D[2]); if (pull > 0) { Bx(x0 + 1, y0 + 0.8, f, x1 - 1, y1 - 1.6, z + 1, W[2]); Bx(x0 + 1.8, y1 - 2.6, f, x1 - 1.8, y1 - 1.6, z + 1, c1); }
            Bx(x0 + gap, y0 + gap, f - t, x1 - gap, y1 - gap, f, W[1]); double e = Max(1, 1.01 / u); if (panel > 1 && h > 5) Carve(x0 + gap + e, y0 + gap + e, x1 - gap - e, y1 - gap - e, f - t, panel); if (w * u > 13 && h * u > 7) IronCorners(x0 + gap, y0 + gap, x1 - gap, y1 - gap, f - t, Min(3.4, Min(w, h) * 0.30), Max(0.9, Px), false);
            if (w > 16) { double k = Min(w * 0.30, 9); foreach (int s in new[] { -1, 1 }) Ring(mx + s * k, my + 0.8, f - t, Min(2.6, h * 0.3)); double r = Min(2.6, h * 0.32); Disc(mx, my, f - t, r, Px, (q, a1) => q < r * 0.3 ? dark : q > r - Max(0.6, Px) ? m1 : m0); } else Ring(mx, my + 0.8, f - t, Min(2.4, h * 0.3));
        }
        /// <summary>Two sliding leaves with paper behind bars.</summary>
        void Slide(double x0, double y0, double x1, double y1, double z, bool open, int thing)
        {
            double w = (x1 - x0) / 2 + 0.6, st = 1.2; Bx(x0, y0, z, x1, y1, z + 9, 0); Bx(x0, y0, z + 9, x1, y1, z + 9 + Px, D[0]); if (open && things) Thing(thing, x1 - w / 2, y0, z + 5.4, Min(9, (y1 - y0) * 0.8));
            for (int i = 0; i < 2; i++) { double xa = i == 0 ? x0 : open ? x0 + 1.4 : x1 - w, f = z + (i == 0 ? 2.4 : 1.0); Bx(xa, y0, f, xa + w, y1, f + 1, W[0]); Bx(xa + st, y0 + st, f, xa + w - st, y1 - st, f + 1, cream); Carve(xa + st, y0 + st, xa + w - st, y1 - st, f, panel == 1 ? 12 : panel); double px = i == 0 ? xa + st * 0.5 : xa + w - st * 0.5; Bx(px - 0.6, (y0 + y1) / 2 - 1.4, f - Px, px + 0.6, (y0 + y1) / 2 + 1.4, f, m0); }
        }
        void Ikebana(double x, double y, double z, double h, int id)
        {
            L(x, y, z, new[] { 0, h * 0.10, h * 0.05, h * 0.21, h * 0.13, h * 0.25, h * 0.15, h * 0.25 }, c2); double lean = id % 2 == 0 ? 1 : -1; double[] bx = { 0, 0.05, 0.20, 0.26, 0.46 }, by = { 0.12, 0.42, 0.60, 0.80, 0.98 }; for (int i = 0; i < 4; i++) R(x + lean * bx[i] * h, y + by[i] * h, z, x + lean * bx[i + 1] * h, y + by[i + 1] * h, z, 0.7 - i * 0.1, 0.5, D[0]);
            R(x + lean * 0.05 * h, y + 0.42 * h, z, x - lean * 0.22 * h, y + 0.62 * h, z - h * 0.05, 0.5, 0.4, D[0]); foreach (var (p, q) in new[] { (0.12, 0.52), (0.27, 0.66), (0.24, 0.84), (0.38, 0.88), (0.47, 1.0), (-0.22, 0.63), (-0.10, 0.55) }) O(x + lean * p * h, y + q * h, z - 0.4, h * 0.055, id % 3 == 2 ? white : g.C(0xeea6b8)); foreach (var (p, q) in new[] { (-0.16, 0.34), (-0.24, 0.24), (0.20, 0.26) }) R(x, y + h * 0.13, z, x + lean * p * h, y + q * h, z - h * 0.06, 0.8, 0.4, leaf);
        }
        void Andon(double x, double y, double z, double h)
        {
            double w = h * 0.25, a1 = y + h * 0.10, b = y + h * 0.86, e = Max(0.7, Px); Bx(x - w, y, z - w, x + w, a1, z + w, D[0]); Bx(x - w + e, a1, z - w + e, x + w - e, b, z + w - e, wax); Bx(x - w, b, z - w, x + w, y + h * 0.92, z + w, D[0]); foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) Bx(s < 0 ? x - w : x + w - e, a1, f < 0 ? z - w : z + w - e, s < 0 ? x - w + e : x + w, b, f < 0 ? z - w + e : z + w, D[0]);
            foreach (double k in new[] { 0.36, 0.62 }) { Bx(x - w + e, y + h * k, z - w + e - Px, x + w - e, y + h * k + Px, z - w + e, D[0]); foreach (int s in new[] { -1, 1 }) Bx(s < 0 ? x - w + e - Px : x + w - e, y + h * k, z - w + e, s < 0 ? x - w + e : x + w - e + Px, y + h * k + Px, z + w - e, D[0]); } foreach (int s in new[] { -1, 1 }) Bx(x + s * w * 0.7 - 0.4, y + h * 0.92, z - 0.4, x + s * w * 0.7 + 0.4, y + h, z + 0.4, D[0]); Bx(x - w * 0.7 - 0.4, y + h - Px, z - 0.4, x + w * 0.7 + 0.4, y + h, z + 0.4, D[0]);
        }
        void Boxes(double x, double y, double z, double w, int n) { for (int i = 0; i < n; i++) { double h = 3.2; Bx(x - w, y + i * h, z - w * 0.8, x + w, y + (i + 1) * h - 0.5, z + w * 0.8, i % 2 == 0 ? c2 : black); Bx(x - w - 0.3, y + (i + 1) * h - 0.6, z - w * 0.8 - 0.3, x + w + 0.3, y + (i + 1) * h, z + w * 0.8 + 0.3, gold); } double t = y + n * 3.2; Bx(x - w * 0.8, t, z - w * 0.6, x + w * 0.8, t + 0.8, z + w * 0.6, c2); }
        void Cat(double x, double y, double z, double r, byte c, byte light) { O(x, y + r * 0.62, z, r * 1.35, c, r * 0.72, r * 0.95); O(x - r * 1.15, y + r * 0.72, z - r * 0.42, r * 0.58, c); foreach (int s in new[] { -1, 1 }) Bx(x - r * 1.15 + s * r * 0.34 - r * 0.14, y + r * 1.1, z - r * 0.5, x - r * 1.15 + s * r * 0.34 + r * 0.14, y + r * 1.52, z - r * 0.2, c); Bx(x - r * 1.35, y + r * 0.42, z - r * 1.04, x - r * 0.95, y + r * 0.74, z - r * 0.8, light); foreach (int s in new[] { -1, 1 }) Bx(x - r * 1.15 + s * r * 0.26 - Px * 0.5, y + r * 0.8, z - r * 1.0, x - r * 1.15 + s * r * 0.26 + Px * 0.5, y + r * 0.8 + Px, z - r * 0.7, dark); R(x + r * 1.1, y + r * 0.34, z - r * 0.4, x + r * 0.2, y + r * 0.26, z - r * 1.0, r * 0.26, r * 0.24, c); R(x + r * 0.2, y + r * 0.26, z - r * 1.0, x - r * 0.4, y + r * 0.26, z - r * 1.05, r * 0.24, r * 0.2, light); }

        void Tansu()
        {
            double hw = 26 * ex, d = 11, y = Stand(-hw, hw, -d, d), pull = 7; for (int box = 0; box < 2; box++)
            {
                double h = box == 0 ? 28 : 27, b = y + 1.7, t = y + h - 1.7, x0 = -hw + 1.7, x1 = hw - 1.7; Case(-hw, y, -d, hw, y + h, d); int n = Max(1, I(ex * 0.7)); double w = (x1 - x0) / n;
                if (box == 0) for (int j = 0; j < 2; j++) for (int i = 0; i < n; i++) TanDrawer(x0 + i * w, Mix(b, t, j / 2.0), x0 + (i + 1) * w, Mix(b, t, (j + 1) / 2.0), -d, doors == 3 && j == 1 || doors == 2 && j == 1 && i == 0 ? pull : 0);
                else
                {
                    double m = t - 9.4, split = Mix(x0, x1, 0.38); for (int i = 0; i < n; i++) TanDrawer(x0 + i * w, m, x0 + (i + 1) * w, t, -d, doors == 3 && i == n - 1 ? pull : 0); Bx(x0, m - 0.8, -d, x1, m, d - 1.7, W[1]); Bx(split - 0.8, b, -d, split + 0.8, m, d - 1.7, W[0]);
                    int cols = Max(2, I(ex * 2)); double cw = (x1 - split - 0.8) / cols; for (int i = 0; i < cols; i++) for (int j = 0; j < 2; j++) TanDrawer(split + 0.8 + i * cw, Mix(b, m - 0.8, j / 2.0), split + 0.8 + (i + 1) * cw, Mix(b, m - 0.8, (j + 1) / 2.0), -d, doors == 3 && (i + j) % 3 == 1 ? 5 : 0);
                    bool open = doors > 1; if (open) { Bx(x0, b, -d + 5, split - 0.8, m - 0.8, d - 1.7, W[2]); for (int j = 0; j < 3; j++) { double yy = Mix(b, m - 0.8, j / 3.0); Bx(x0 + 0.5, yy + 0.5, -d + 5 - Px, split - 1.3, yy + (m - 0.8 - b) / 3 - 0.3, -d + 5, W[1]); O((x0 + split) / 2, yy + 2.4, -d + 4, 0.8, m0); } }
                    Door(x0, b, split - 0.8, m - 0.8, -d, -1, Leaf.Wood, 1, open); if (!open) { double f = -d - Max(1.7, 2.01 / u), xm = (x0 + split) / 2; foreach (double k in new[] { 0.16, 0.78 }) Bx(x0, Mix(b, m, k), f - Px, split - 0.8, Mix(b, m, k) + 1.4, f, m0); Bx(split - 6.4, (b + m) / 2 - 2.6, f - Px, split - 1.2, (b + m) / 2 + 2.6, f, m0); Bx(split - 4.2, (b + m) / 2 - 1, f - 2 * Px, split - 3.2, (b + m) / 2 + 1, f - Px, m1); }
                }
                IronCorners(-hw, y, hw, y + h, -d); foreach (int s in new[] { -1, 1 }) Turn(s < 0 ? -hw : hw, y, s < 0 ? d : -d, s < 0 ? 1 : 3, () => { Bx(d - 4.6, h * 0.66, -Px, d + 4.6, h * 0.66 + 1.8, 0, m0); Ring(d, h * 0.66 + 0.4, 0, 3.6); }); y += h;
            }
            Bm(-hw - 1, y, -d - 1, hw + 1, y + 1.5, d, W); y += 1.5; if (top > 1) Crown(-hw, hw, -d, d, y); if (!things || top > 2) return; Ikebana(hw * 0.52, y, 0, 21, seed); Boxes(-hw * 0.10, y, 1, 4, 3); Andon(-hw * 0.66, y, 1, 15);
        }

        void Kaidan()
        {
            int n = Max(3, I(6 * ex)), big = 0; double w = Even(10), h = Even(9.2), d = 11, hw = n * w / 2, wall = Max(0.8, Px), y0 = Even(Stand(-hw, hw, -d, d)); for (int i = 0; i < n; i++)
            {
                double xa = hw - (i + 1) * w, xb = hw - i * w, t = y0 + (i + 1) * h; Bx(xa, y0, -d, xb, t - 1.5, d, W[0]); Bm(xa - (i == n - 1 ? 0.9 : 0), t - 1.5, -d - 1, xb + 1, t, d, W); Bx(xb + 1, t - 1.5, -d - 1, xb + 1 + Px, t, -d + 1.4, m0); Bx(xb - 2, t - 1.5, -d - 1 - Px, xb + 1 + Px, t, -d - 1, m0);
                Turn(xb, t - h, -d, 3, () => { double a0 = i == 0 ? 1 : 1.2; Bx(2, a0, 0, 2 * d - 2, h - 2.4, Px, field); if (panel > 1) Carve(2, a0, 2 * d - 2, h - 2.4, 0, panel); });
            }
            var used = new bool[n, n]; for (int j = 0; j < n; j++) for (int i = n - 1; i >= j; i--)
                {
                    if (used[i, j]) continue; double roll = Any(i * 13 + j, 71); bool Free(int p, int q) => p >= q && p < n && q < n && !used[p, q]; int cw = 1, ch = 1; if ((roll < 0.36 || i == n - 1 && j == 1) && big < 2 && i > 0 && Free(i - 1, j) && Free(i - 1, j + 1) && Free(i, j + 1)) { cw = ch = 2; big++; } else if (roll < 0.52 && Free(i, j + 1)) ch = 2; else if (roll < 0.82 && i > 0 && Free(i - 1, j)) cw = 2;
                    for (int p = 0; p < cw; p++) for (int q = 0; q < ch; q++) used[i - p, j + q] = true; double x0 = hw - (i + 1) * w + wall, x1 = hw - (i - cw + 1) * w - wall, b = y0 + j * h + (j == 0 ? wall : 0.4), t = y0 + (j + ch) * h - 2.0; int id = i * 5 + j * 3; bool open = doors == 3 && id % 2 == 0 || doors == 2 && id == (n - 1) * 5 + 3;
                    if (cw == 2 && ch == 2) Slide(x0, b, x1, t, -d, open || doors == 2, id + seed);
                    else if (ch == 2) { if (open) { Bx(x0, b, -d, x1, t, -d + 9, 0); Bx(x0, b, -d + 9, x1, t, -d + 9 + Px, D[0]); if (things) Thing(id + seed, (x0 + x1) / 2, b, -d + 5, 10); } else Bx(x0, b, -d, x1, t, -d + Px, D[2]); Door(x0 + Px * 0.5, b + Px * 0.5, x1 - Px * 0.5, t - Px * 0.5, -d + (open ? 0 : Px), -1, Leaf.Wood, 1, open); if (!open) IronCorners(x0 + 0.4, b + 0.4, x1 - 0.4, t - 0.4, -d + Px - Max(1.7, 2.01 / u), 2.6, Max(0.9, Px), false); }
                    else if (cw == 1 && roll > 0.91 && things) { Bx(x0, b, -d, x1, t, -d + 9, 0); Bx(x0, b, -d + 9, x1, t, -d + 9 + Px, D[0]); Thing(id * 7 + seed, (x0 + x1) / 2, b, -d + 4.6, t - b - 0.6); }
                    else TanDrawer(x0, b, x1, t, -d, open ? 6 : 0);
                }
            if (!things) return; double Top(int i) => y0 + (i + 1) * h; double At(int i) => hw - (i + 0.5) * w; Ikebana(At(n - 1) + 2, Top(n - 1), 0, 18, 1); if (n > 3) { int coat = seed % 4; Turn(At(1), Top(1), -1, 0, () => Cat(0, 0, 0, 3.5, g.C(coat == 0 ? 0x3a3a40 : coat == 1 ? 0xd0893f : coat == 2 ? 0x8d9096 : 0xe9e4da), g.C(coat == 3 ? 0xd0893f : 0xf1eee6)), true); } if (n > 4) Andon(At(3), Top(3), 2, 12); Boxes(At(0), Top(0), 2, 3.4, 2); if (n > 6) Flowers(At(5), Top(5), 2, 14, seed);
        }

        void Chigaidana()
        {
            double hw = 26 * ex, d = 10, y0 = Stand(-hw, hw, -d, d), low = y0 + 17, high = y0 + 26, mid = -hw * 0.04, H = y0 + 76; Case(mid, y0, -d, hw, low, d); Case(-hw, y0, -d, mid, high, d); Bm(mid, low - 0.2, -d - 0.8, hw + 0.8, low + 1.2, d, W); int nd = Max(2, I(ex) * 2);
            if (doors > 1 && things) { Teapot(Mix(mid, hw, 0.34), y0 + 1.7, 0, 3.4); Boxes(Mix(mid, hw, 0.70), y0 + 1.7, 0, 3.4, 3); } Doors(mid + 1.7, hw - 1.7, y0 + 1.7, low - 1.7, -d, nd, Leaf.Wood, 1); Slide(-hw + 1.7, y0 + 1.7, mid - 1.7, high - 1.7, -d, doors > 1, seed + 1);
            foreach (int s in new[] { -1, 1 }) { double x = s < 0 ? -hw : hw - 2, b = s < 0 ? high : low; foreach (double z in new[] { -d, d - 2 }) Bx(x, b, z, x + 2, H, z + 2, W[0]); foreach (double k in s < 0 ? new[] { 0.40, 0.78 } : new[] { 0.32, 0.62 }) Bx(x + 0.4, Mix(b, H, k), -d + 2, x + 1.6, Mix(b, H, k) + 1.4, d - 2, W[2]); }
            Bm(-hw - 1.8, H, -d - 1.4, hw + 1.8, H + 2, d + 0.4, W); foreach (int s in new[] { -1, 1 }) Bx(s < 0 ? -hw - 1.8 - Px : hw + 1.8, H, -d - 1.4, s < 0 ? -hw - 1.8 : hw + 1.8 + Px, H + 2, -d + 1.6, m0); if (top > 1) Crown(-hw, hw, -d, d, H + 2);
            // shelves at three heights; the free end of each is turned up and rests on a little post
            void Board(int s, double to, double y, double under) { double from = s * hw, x0 = Min(from, to), x1 = Max(from, to); Bm(x0, y, -d - 0.4, x1, y + 1.4, d, W); Bx(s < 0 ? to - 1.6 : to, y + 1.4, -d - 0.4, s < 0 ? to : to + 1.6, y + 3.2, d, W[1]); Bx(s < 0 ? to - Px : to, y, -d - 0.4 - Px, s < 0 ? to : to + Px, y + 3.2, -d - 0.4, m0); double px = to - s * -4.4; foreach (double z in new[] { -d + 1, d - 3 }) Bx(px - 0.9, under, z, px + 0.9, y, z + 1.8, W[0]); }
            Board(-1, hw * 0.28, high, low + 1.2); Board(1, -hw * 0.42, high + 15, high + 1.4); Board(-1, hw * 0.50, high + 30, high + 16.4); foreach (double z in new[] { -d + 1, d - 3 }) Bx(-hw * 0.12, high + 31.4, z, -hw * 0.12 + 1.8, H, z + 1.8, W[0]);
            if (!things) return; Vase(hw * 0.68, low + 1.2, 0, 14, 1, c0, white); Ikebana(-hw * 0.70, high + 1.4, 0, 13, 0); Boxes(-hw * 0.12, high + 1.4, 1, 3.6, 2); Teapot(hw * 0.62, high + 16.4, 0, 3.6); Cup(hw * 0.28, high + 16.4, -2, 1.9, white); Cup(hw * 0.10, high + 16.4, 1, 1.9, white); Pile(-hw * 0.12, high + 16.4, 1, 3, seed); Andon(hw * 0.22, high + 31.4, 0, 13); Vase(-hw * 0.62, high + 31.4, 0, 14, 3, white, c0); if (top <= 1) for (int i = 0; i < 3; i++) R(hw * 0.2 - 9, H + 3 + (i == 2 ? 1.9 : 0), i == 0 ? -1.2 : i == 1 ? 1.4 : 0.1, hw * 0.2 + 9, H + 3 + (i == 2 ? 1.9 : 0), i == 0 ? -1.2 : i == 1 ? 1.4 : 0.1, 1.2, 1.2, i == 2 ? c1 : cream, true);
        }

        // ---- glass, plants, treasure ----
        void Cushion(double x, double y, double z, double w, double h) { F(x - w, y, z - w * 0.8, x + w, y + h, z + w * 0.8, (px, py, pz) => { double e = Pow(Pow(Abs(px - x) / w, 4) + Pow(Abs(pz - z) / (w * 0.8), 4), 0.25), v = Abs(py - y - h / 2) / (h / 2); return e * e + v * v * 0.8 < 1 ? c0 : 0; }); foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) O(x + s * w * 0.88, y + h * 0.45, z + f * w * 0.70, 0.9, m0); }
        void Exhibit(int id, double x, double y, double z, double h)
        {
            if (id == 1 || id == 9 || id == 5) { double w = id == 5 ? 5.4 : 7; Bx(x - w, y, z - w * 0.8, x + w, y + h * 0.16, z + w * 0.8, D[0]); Cushion(x, y + h * 0.16, z, w * 0.94, h * 0.13); y += h * 0.27; h *= 0.73; } else { Bx(x - 6.4, y, z - 5.6, x + 6.4, y + h * 0.10, z + 5.6, D[0]); y += h * 0.10; h *= 0.90; }
            switch (id)
            {
                case 0: Cushion(x, y - 1, z, 9, h * 0.20); CrownAt(x, y + h * 0.13, z, 6.4, gold); break; case 1: { double r = Min(6.4, h * 0.36), k = r * 1.35; Spin(1, x, y, z, 0, 1, r * 0.4, (q, t, d) => m0); F(x - r, y + 0.6, z - r, x + r, y + 0.6 + k * 1.3, z + r, (px, py, pz) => { double v = (py - y - 0.6) / (k * 1.3), q = Sqrt(Sq(px - x) + Sq(pz - z)), t = Atan2(pz - z, px - x) / PI * 4, m = v < 0.62 ? r * v / 0.62 : r * (1 - 0.42 * (v - 0.62) / 0.38); if (q > Max(m, 0.7)) return 0; int s = Mod((int)Floor(t), 2); return v > 0.94 ? mirror1 : v > 0.62 ? s == 0 ? c1 : mirror1 : v > 0.56 ? mirror1 : s == 0 ? c0 : c1; }); break; }
                case 2: Vase(x, y, z, h * 0.92, 3 + seed % 3, c0, white); foreach (int s in new[] { -1, 1 }) { R(x + s * h * 0.22, y + h * 0.60, z, x + s * h * 0.34, y + h * 0.74, z, 0.8, 0.8, c1); R(x + s * h * 0.34, y + h * 0.74, z, x + s * h * 0.14, y + h * 0.88, z, 0.8, 0.8, c1); } break;
                case 3: R(x, y, z, x, y + h * 0.16, z, 0.9, 0.9, m0); Skull(x, y + h * 0.14, z, Min(6, h * 0.30)); break; case 4: Crystal(x, y, z, h * 0.92, c0, c1); break; case 5: Goblet(x, y, z, h * 0.95, gold, bloom[1]); break; case 6: { double r = Min(8, h * 0.38); R(x, y, z, x, y + h * 0.12, z, 1.2, 1.2, m0); Shell(x, y + h * 0.10, z, r); break; }
                case 7: GlobeAt(x, y, z, Min(6.6, h * 0.32)); break; case 8: Coral(x, y, z, h * 0.94, g.C(0xc4483c)); break;
                case 9: { F(x - 6.4, y, z - 3.6, x + 6.4, y + 3, z + 3.6, (px, py, pz) => { double ox = Abs(px - x), t = 0.8 + 1.5 * Sqrt(Clamp(ox / 6.4 * 3, 0, 1)) * (1 - 0.4 * ox / 6.4); if (py - y > t) return 0; return py - y < 0.5 || ox > 6 ? c2 : py - y > t - Px && ox > 1 && ox < 5.4 && Abs(pz - z) < 2.8 && Frac((pz - z) / 1.5) < 0.45 ? ink : white; }); break; }
                case 10: Clock(x, y, z, h * 0.86); break;
                case 11: { O(x, y + 0.6, z, 5, D[1], 1.8, 5); for (int i = 0; i < 9; i++) { double t = i * 0.7; R(x + Cos(t) * 4.6, y + 0.8, z + Sin(t) * 4.6, x + Cos(t + 0.9) * 4.8, y + 1.8, z + Sin(t + 0.9) * 4.8, 0.6, 0.6, i % 2 == 0 ? D[0] : cream); } double r = Min(5, h * 0.24); F(x - r, y + 1, z - r, x + r, y + 1 + r * 2.7, z + r, (px, py, pz) => { double v = (py - y - 1) / (r * 2.7) * 2 - 1, m = r * Sqrt(Max(0, 1 - v * v)) * (v > 0 ? 1 - 0.18 * v : 1), t = Atan2(pz - z, px - x); return Sqrt(Sq(px - x) + Sq(pz - z)) > m ? 0 : Noise(t * 2.4 + 20, v * 4 + 20, seed) > 0.68 ? c0 : bone; }); break; }
                default: { double w = h * 0.42; F(x - w, y, z - 2, x + w, y + h * 0.96, z + 4, (px, py, pz) => { double v = (py - y) / h, ox = Abs(px - x) / w, m = v > 0.52 ? Sqrt(Max(0, 1 - Sq((v - 0.52) / 0.44))) * 0.94 : 1; if (ox > m || v < 0.50 && ox < 0.42 && pz < z + 2) return 0; double dz = pz - z - 4 + 5.2 * Sqrt(Max(0, 1 - ox * ox * 0.8)); return dz < 0 ? 0 : v > 0.80 && ox < 0.2 && dz < 1 ? c0 : Frac(v * 9) < 0.5 ? gold : c0; }); double fy = y + h * 0.56; O(x, fy, z - 0.6, h * 0.19, gold1, h * 0.24, h * 0.15); foreach (int s in new[] { -1, 1 }) Bx(x + s * h * 0.08 - h * 0.045, fy + h * 0.03, z - 0.8 - h * 0.15, x + s * h * 0.08 + h * 0.045, fy + h * 0.03 + Px, z - 0.6, black); Bx(x - h * 0.05, fy - h * 0.11, z - 0.8 - h * 0.14, x + h * 0.05, fy - h * 0.11 + Px, z - 0.6, clay); R(x, fy - h * 0.2, z - 0.6 - h * 0.08, x, y + h * 0.10, z - 0.6 - h * 0.12, 1, 1.1, c2); R(x, y + h * 0.80, z - 2.4, x, y + h * 0.92, z - 3, 0.7, 0.8, gold1); Bx(x - w * 0.8, y, z + 1, x + w * 0.8, y + h * 0.2, z + 4, c2); break; }
            }
        }
        void Showcase()
        {
            int n = Max(1, I(ex)); double cell = 27 * ex / n, hw = cell * n / 2, d = 12.5, y0 = Stand(-hw, hw, -d, d), y1 = y0 + (Foot > 9.5 ? 15 : 27), y2 = y1 + 40, e = Max(1.0, Px), xe = hw - 0.6, ze = d - 0.6; Case(-hw, y0, -d, hw, y1, d); Bx(-hw, y0, -d, hw, y1, -d + 2, W[0]); for (int i = 0; i < n; i++) { double xa = -hw + i * cell + 2, xb = xa + cell - 4; Bx(xa, y0 + 2, -d, xb, y1 - 2, -d + 2, field); Bx(xa, y0 + 2, -d, xb, y1 - 2, -d + Px, 0); Carve(xa, y0 + 2, xb, y1 - 2, -d + Px, panel); } Stiles(-hw, hw, y0, y1, -d);
            Bm(-hw - 1.4, y1, -d - 1.4, hw + 1.4, y1 + 1.8, d + 1.4, D); double t = y1 + 1.8; Bx(-hw + 1.4, t - Px, -d + 1.4, hw - 1.4, t, d - 1.4, c0); if (panes) { Bx(-xe, t, -ze, xe, y2, -ze + Px, glass); Bx(-xe, t, ze - Px, xe, y2, ze, glass); foreach (int s in new[] { -1, 1 }) Bx(s < 0 ? -xe : xe - Px, t, -ze, s < 0 ? -xe + Px : xe, y2, ze, glass); }
            for (int i = 0; i <= n; i++) { double x = -xe + i * (2 * xe - e) / n; foreach (int f in new[] { -1, 1 }) { double z = f < 0 ? -ze : ze - e; Bx(x, t, z, x + e, y2, z + e, m0); } if (i == 0 || i == n) foreach (double y in new[] { t, y2 - e }) Bx(x, y, -ze, x + e, y + e, ze, m0); } foreach (double y in new[] { t, y2 - e }) foreach (int f in new[] { -1, 1 }) Bx(-xe, y, f < 0 ? -ze : ze - e, xe, y + e, f < 0 ? -ze + e : ze, m0);
            Bm(-hw - 0.4, y2, -d - 0.4, hw + 0.4, y2 + 1.6, d + 0.4, W); if (top > 1) Crown(-hw, hw, -d, d, Cornice(-hw, hw, -d, d, y2 + 1.6, 0.7)); else foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) O(s * (hw - 1), y2 + 2.4, f * (d - 1), 1.2, m0);
            if (!things) return; for (int i = 0; i < n; i++) { double x = -hw + (i + 0.5) * cell; int id = a["exhibit"] > 0 ? i == n - 1 ? a["exhibit"] - 1 : Mod(a["exhibit"] - 1 + (n - 1 - i) * 5, 13) : Mod(seed * 5 + 8 + i * 5, 13); Exhibit(id, x, t, 0, 30); Bx(x - 3.6, y1 + 0.2, -d - 1.4 - Px, x + 3.6, y1 + 1.6, -d - 1.4, m1); }
            // a rope keeps the visitors away
            double zr = -d - 15; int posts = Max(2, n + 1); double px = 0; for (int i = 0; i < posts; i++) { double x = Mix(-hw - 3, hw + 3, i / (posts - 1.0)); L(x, 0, zr, new[] { 0, 3, 0.9, 3, 1.4, 0.9, 19, 0.9, 19.1, 1.5, 20.4, 1.5 }, m0); O(x, 21.6, zr, 1.6, m1); if (i > 0) Rope(px, x, zr); px = x; }
            void Rope(double xa, double xb, double z) { double lx = xa, ly = 19.4; for (int i = 1; i <= 12; i++) { double v = i / 12.0, x = Mix(xa, xb, v), y = 19.4 - 5.6 * (1 - Sq(2 * v - 1)); R(lx, ly, z, x, y, z, 1.0, 1.0, c0); lx = x; ly = y; } }
        }

        /// <summary>Openwork between two rails; the pattern follows the choice of the panels.</summary>
        void Pierced(double x0, double y0, double x1, double y1, double z, double cell, byte c, byte knot)
        {
            double w = x1 - x0, h = y1 - y0, b = Max(0.55, 0.52 / u), dg = Max(b * 1.1, 0.73 / u); int nx = Max(1, I(w / cell)), ny = Max(1, I(h / cell)); double sx = w / nx, sy = h / ny;
            double thick = Max(1.1, Px), fine = Min(sx, sy) * u; int pat = fine > 5.5 ? panel : h * u < 6 ? 5 : 0;
            int At(double x, double y)
            {
                double p = x - x0, q = y - y0, ox = p - (Floor(p / sx) + 0.5) * sx, oy = q - (Floor(q / sy) + 0.5) * sy, ax = Abs(ox), ay = Abs(oy), r = Min(sx, sy) / 2, ex0 = sx / 2 - ax, ey = sy / 2 - ay; bool net = ex0 < b || ey < b;
                switch (pat)
                {
                    case 3: return Abs(ax * sy - ay * sx) / Sqrt(sx * sx + sy * sy) < dg ? c : ex0 < 1.4 && ey < 1.4 || ax + ay < 1.6 ? knot : ey < b ? c : 0;
                    case 4: { double half = sx / 2, sp = h - 1.73 * half * 0.98; if (h < sx) return Abs(Sqrt(ox * ox + oy * oy) - r + b) < b * 1.2 || Min(ax, ay) < b ? c : 0; return ex0 < b && q < sp || q > sp && Abs(Sqrt(Sq(ax + half) + Sq(q - sp)) - 2 * half + b) < b * 1.2 ? c : q > sp && Abs(Sqrt(Sq(half - ax) + Sq(q - h + half * 0.62)) - half * 0.5) < b ? c : ex0 < 1.2 && Abs(q - sp) < 1.2 ? knot : Abs(q - sp * 0.5) < b ? c : 0; }
                    case 6: { double half = sx / 2, sp = h - half; return ex0 < b && q < sp || q > sp && Sqrt(ox * ox + Sq(q - sp)) > half - 1.1 ? c : ex0 < 1.3 && Abs(q - sp) < 1 ? knot : h > sx * 1.6 && Abs(q - sp * 0.5) < b ? c : 0; }
                    case 7: return Abs(Sqrt(ox * ox + oy * oy) - r + dg * 0.8) < dg * 1.1 ? c : ex0 < 1.5 && ey < 1.5 || ax + ay < 1.4 ? knot : (sx > sy ? ey : ex0) < b ? c : 0;
                    case 8: case 9: case 10: { double a = p / sx * 2 * PI, s = Sin(a) * r * 0.72, k = dg * Sqrt(1 + Sq(2 * PI / sx * r * 0.72 * Cos(a))); return ax < 1.3 && ay < 1.3 ? knot : Abs(oy - s) < k || Abs(oy + s) < k || ex0 < b ? c : 0; }
                    case 11: { double t = Atan2(q + 1, p - w / 2) / PI * 11, rr = Sqrt(Sq(p - w / 2) + Sq(q + 1)); return Abs(Frac(t + 0.5) - 0.5) * PI / 11 * rr < dg || Abs(rr - h * 0.36) < dg || Abs(rr - h * 0.85) < dg || q > h - 1 ? c : 0; }
                    case 5: case 13: return ax < b * 1.2 || Abs(q - h * 0.5) < b ? c : 0;
                    default: return net ? ex0 < 1.9 && ey < 1.9 ? knot : c : 0;
                }
            }
            // only what holds to the frame stays: bits of a pattern too fine for the voxels are left out
            var spot = new Dictionary<(int, int), int>(); (int, int) Key(double x, double y) => ((int)Floor(x * u + 1e-6), (int)Floor(y * u + 1e-6));
            for (double y = (Floor(y0 * u) + 0.5) / u; y < y1; y += Px) for (double x = (Floor(x0 * u) + 0.5) / u; x < x1; x += Px) { int v = x > x0 && y > y0 ? At(x, y) : 0; if (x > x0 && y > y0) spot[Key(x, y)] = v; }
            var held = new HashSet<(int, int)>(); var todo = new Stack<(int, int)>(); var side = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
            foreach (var s in spot) if (s.Value != 0) foreach (var (a, e) in side) if (!spot.ContainsKey((s.Key.Item1 + a, s.Key.Item2 + e))) { if (held.Add(s.Key)) todo.Push(s.Key); break; }
            while (todo.Count > 0) { var (a, e) = todo.Pop(); foreach (var (da, de) in side) { var k = (a + da, e + de); if (spot.TryGetValue(k, out int v) && v != 0 && held.Add(k)) todo.Push(k); } }
            F(x0, y0, z, x1, y1, z + thick, (x, y, zz) => { var k = Key(x, y); return held.Contains(k) ? spot[k] : 0; });
        }
        void Potted(double x, double y, double z, double h, int id)
        {
            double ph = h * 0.32, r = ph * 0.62; byte c = Mod(id, 4) switch { 0 => clay, 1 => white, 2 => c0, _ => clay }, band = c == white ? c0 : c == c0 ? white : c; L(x, y, z, new[] { 0, r * 1.05, ph * 0.08, r * 1.05, ph * 0.09, r * 0.68, ph * 0.74, r * 0.94, ph * 0.76, r * 1.12, ph, r * 1.12 }, c, 0, (yy, t) => yy > ph * 0.40 && yy < ph * 0.40 + Max(0.7, Px) ? band : c); Spin(1, x, y, z, ph - Px, ph, r * 0.86, (q, t, d) => soil); double b = y + ph, g1 = h - ph;
            switch (Mod(id, 8))
            {
                case 0: O(x, b + g1 * 0.44, z, g1 * 0.44, leaf); for (int i = 0; i < 11; i++) { double t = i * 2.4, v = 0.10 + 0.85 * i / 11, q = Sqrt(1 - v * v); O(x + Cos(t) * q * g1 * 0.44, b + g1 * (0.44 + 0.44 * v), z + Sin(t) * q * g1 * 0.44, g1 * 0.10, i % 3 == 0 ? white : bloom[Mod(id, 5)]); } break;
                case 1: { double w = g1 * 0.17; F(x - w, b, z - w, x + w, b + g1 * 0.9, z + w, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(pz - z)), v = (py - b) / (g1 * 0.9), m = v > 0.84 ? w * Sqrt(Max(0, 1 - Sq((v - 0.84) / 0.16))) : w; return q > m ? 0 : Frac(Atan2(pz - z, px - x) / PI * 4) < 0.5 ? leaf : leaf1; }); foreach (int s in new[] { -1, 1 }) { double yy = b + g1 * (s < 0 ? 0.34 : 0.46); R(x, yy, z, x + s * g1 * 0.32, yy, z, w * 0.55, w * 0.55, leaf); R(x + s * g1 * 0.32, yy, z, x + s * g1 * 0.32, yy + g1 * 0.26, z, w * 0.55, w * 0.5, leaf); } O(x, b + g1 * 0.93, z, g1 * 0.09, bloom[2]); break; }
                case 2: for (int i = 0; i < 11; i++) { double t = i * 2.4, q = g1 * (0.36 + 0.10 * (i % 3)), up = g1 * (0.92 - 0.05 * i); double mx = x + Cos(t) * q * 0.5, mz = z + Sin(t) * q * 0.5; R(x, b, z, mx, b + up, mz, 0.5, 0.9, i % 2 == 0 ? leaf : leaf1); R(mx, b + up, mz, x + Cos(t) * q * 1.15, b + up * 0.62, z + Sin(t) * q * 1.15, 0.9, 0.4, i % 2 == 0 ? leaf : leaf1); } break;
                case 3: for (int i = 0; i < 8; i++) { double t = i * 2.4, q = r * 0.5 * Sqrt(i / 8.0); R(x + Cos(t) * q, b, z + Sin(t) * q, x + Cos(t) * q * 2.4, b + g1 * (1 - 0.07 * i), z + Sin(t) * q * 2.4, 1.1, 0.4, i % 3 == 0 ? leaf1 : leaf); } break;
                case 4: O(x, b + g1 * 0.20, z, r * 1.5, leaf, g1 * 0.26); for (int i = 0; i < 7; i++) { double t = -PI / 2 + (i - 3) * 0.62, q = r * 1.45, len = ph * (0.7 + 0.5 * Any(id + i, 90)); double lx = x + Cos(t) * q, lz = z + Sin(t) * q; R(lx, b + g1 * 0.14, lz, lx + Cos(t) * 0.8, b - len, lz + Sin(t) * 0.8, 0.9, 0.7, i % 2 == 0 ? leaf1 : leaf); } break;
                case 5: for (int i = 0; i < 7; i++) { double t = i * 2.4, q = g1 * 0.13 * Sqrt(i), top1 = b + g1 * (0.82 - 0.03 * i), tx = x + Cos(t) * q * 1.6, tz = z + Sin(t) * q * 1.6; R(x + Cos(t) * q * 0.5, b, z + Sin(t) * q * 0.5, tx, top1, tz, 0.5, 0.5, leaf); L(tx, top1 - 0.4, tz, new[] { 0, 0.8, g1 * 0.07, g1 * 0.085, g1 * 0.18, g1 * 0.07, g1 * 0.20, 0.6 }, bloom[Mod(id + i % 2, 5)]); if (i < 5) R(x, b, z, x + Cos(t + 1) * r, b + g1 * 0.46, z + Sin(t + 1) * r, 0.9, 0.4, leaf1); } break;
                case 6: R(x, b, z, x, b + g1 * 0.5, z, 0.8, 0.7, D[0]); O(x, b + g1 * 0.70, z, g1 * 0.30, leaf); for (int i = 0; i < 7; i++) { double t = i * 2.4, v = -0.3 + 1.1 * i / 7, q = Sqrt(1 - v * v); O(x + Cos(t) * q * g1 * 0.30, b + g1 * (0.70 + 0.30 * v), z + Sin(t) * q * g1 * 0.30, g1 * 0.055, bloom[1]); } break;
                default: for (int i = 0; i < 13; i++) { double t = i * 2.4, k = i / 13.0; R(x, b, z, x + Cos(t) * g1 * (0.52 - 0.40 * k), b + g1 * (0.30 + 0.62 * k), z + Sin(t) * g1 * (0.52 - 0.40 * k), 1.1, 0.4, i % 2 == 0 ? leaf1 : leaf); } break;
            }
        }
        void Plants()
        {
            double hw = 26 * ex, zb = 11, y0 = Stand(-hw, hw, -13, zb); byte wood = W[0], knot = rich ? m0 : D[0]; int bays = Max(1, I(ex * 1.4)); double y = y0; for (int k = 0; k < 2; k++)
            {
                double zf = k == 0 ? -13 : -2, t = y + (k == 0 ? 17 : 19); Bm(-hw, y, zf, hw, y + 1.4, zb, W); Bm(-hw - 0.8, t - 1.4, zf - 0.8, hw + 0.8, t, zb, W); for (int i = 0; i <= bays; i++) { double x = -hw + i * (2 * hw - 2.2) / bays; Bx(x, y, zf, x + 2.2, t - 1.4, zf + 2.2, wood); if (i > 0 && i < bays) continue; Bx(x, y, zb - 2.2, x + 2.2, t - 1.4, zb, wood); }
                for (int i = 0; i < bays; i++) { double xa = -hw + i * (2 * hw - 2.2) / bays + 2.2, xb = -hw + (i + 1) * (2 * hw - 2.2) / bays; Bx(xa, t - 6.4, zf + 0.4, xb, t - 5.4, zf + 1.6, W[1]); Pierced(xa, t - 5.4, xb, t - 1.4, zf + 0.5, 4, W[1], knot); }
                foreach (int s in new[] { -1, 1 }) Turn(s < 0 ? -hw : hw, y, s < 0 ? zb : zf, s < 0 ? 1 : 3, () => { double w = zb - zf; Bx(2.2, t - y - 6.4, 0.4, w - 2.2, t - y - 5.4, 1.6, W[2]); Pierced(2.2, t - y - 5.4, w - 2.2, t - y - 1.4, 0.5, 4, W[2], knot); Pierced(2.2, 1.4, w - 2.2, t - y - 6.4, 0.5, 7, W[2], knot); }); Pierced(-hw + 2.2, y + 1.4, hw - 2.2, t - 1.4, zb - 1.4, 9, W[2], knot); y = t;
            }
            // the high back with a climbing plant
            double y3 = y + 42; foreach (int s in new[] { -1, 1 }) { double x = s < 0 ? -hw : hw - 2.4; Bx(x, y, zb - 2.4, x + 2.4, y3 + 3, zb, wood); Bx(x - 0.8, y3 + 3, zb - 3.2, x + 3.2, y3 + 4.2, zb + 0.8, knot); Bx(x, y3 + 4.2, zb - 2.4, x + 2.4, y3 + 6, zb, wood); } Pierced(-hw + 2.4, y, hw - 2.4, y3 - 2, zb - 1.6, 9, wood, knot); Bm(-hw + 2.4, y3 - 2, zb - 2.2, hw - 2.4, y3, zb, W); if (top > 1) Crown(-hw, hw, zb - 3, zb, y3); if (!things) return;
            foreach (int s in new[] { -1, 1 }) { double lx = s * (hw - 5), ly = y; for (int i = 0; i < 26; i++) { double v = (i + 1) / 26.0, x = s * (hw - 4 - hw * (s < 0 ? 0.50 : 0.86) * v * v) + 1.8 * Sin(i * 0.9), yy = y + (y3 - y - 3) * Pow(v, 0.8); R(lx, ly, zb - 2.2, x, yy, zb - 2.2, 0.6, 0.6, leaf); O(x + 1.6 * Cos(i * 2.4), yy + 1.2 * Sin(i * 2.4), zb - 2.6, 1.7, i % 2 == 0 ? leaf : leaf1, 1.5, 1.1); if (i % 5 == 3) O(x - 1.4, yy + 0.8, zb - 3.4, 1.3, bloom[Mod(seed, 5)]); lx = x; ly = yy; } }
            int m = Max(2, I(2 * hw / 12)); double st = 2 * hw / m; for (int i = 0; i < m; i++) { double x = -hw + (i + 0.5) * st; Potted(x, y0 + 17, -8, 15 + 3 * Any(i, 91), i * 3 + seed); Potted(x, y, 4, 18 + 6 * Any(i, 92), i * 5 + seed + 4); if (i % 2 == 0) Potted(x, y0 + 1.4, -5, 10, i + seed + 2); }
            { double x = -hw + 1.5 * st, yy = y0 + 1.4; Spin(1, x, yy, -5, 0, 6, 3.4, (q, t, d) => d > 5.2 && q < 2.4 ? dark : m0); R(x + 2.6, yy + 1.4, -5, x + 7.4, yy + 6.4, -5, 0.8, 0.7, m0); O(x + 7.6, yy + 6.6, -5, 1.4, m1); R(x - 3.2, yy + 1.4, -5, x - 5.6, yy + 4, -5, 0.6, 0.6, m1); R(x - 5.6, yy + 4, -5, x - 2.8, yy + 6.4, -5, 0.6, 0.6, m1); }
        }

        void Coins(double x, double y, double z, int n) { for (int i = 0; i < n; i++) Spin(1, x + 0.5 * (Any(i, 93) - 0.5), y + i * Max(0.8, Px), z + 0.5 * (Any(i, 94) - 0.5), 0, Max(0.8, Px), 1.9, (q, t, d) => q > 1.9 - Max(0.6, Px) ? i % 2 == 0 ? gold : gold2 : gold1); }
        void Gem(double x, double y, double z, double r, byte c, byte light) => F(x - r, y, z - r, x + r, y + r * 1.7, z + r, (px, py, pz) => { double e = Abs(px - x) + Abs(pz - z) + Abs(py - y - r * 0.8) * 0.9; return e > r * 1.1 ? 0 : px - x > pz - z == py > y + r * 0.8 ? light : c; });
        void Treasure()
        {
            double hw = 18 * ex, d = 10.5, y0 = Stand(-hw, hw, -d, d), h = 15, y1 = y0 + h, w = 1.9, ang = (doors == 1 ? 0 : doors == 2 ? 34 : 108) * PI / 180, ca = Cos(ang), sa = Sin(ang), rise = d * 0.62, lip = 2.2; int bands = Max(2, I(ex * 3)); bool Band(double x) { for (int i = 0; i < bands; i++) if (Abs(x - Mix(-hw + 1.6, hw - 1.6, i / (bands - 1.0))) < 1.5) return true; return false; }
            F(-hw - 1, y0, -d - 1, hw + 1, y1, d + 1, (x, y, z) => { double o = Max(Abs(x) - hw, Abs(z) - d); bool iron = Band(x) && Abs(z) > d - w - 0.1 || y < y0 + 1.4 || y > y1 - 1.5 || Abs(x) > hw - 1.4 && Abs(z) > d - 1.4; if (o > (iron ? Px * 0.999 : 0)) return 0; if (Abs(x) < hw - w && Abs(z) < d - w && y > y0 + w) return 0; if (iron) return o > 0 || Abs(x) > hw - w || Abs(z) > d - w ? m0 : W[0]; bool front = Abs(z) > d - w; return Frac((y - y0) / 4.6) < 0.62 * Px / 4.6 ? D[0] : front ? W[Mod((int)Floor((y - y0) / 4.6), 2)] : W[2]; });
            // studs, the lock, rings at the sides
            for (int i = 0; i < bands; i++) { double x = Mix(-hw + 1.6, hw - 1.6, i / (bands - 1.0)); foreach (double y in new[] { y0 + 4.4, y0 + 8, y0 + 11.4 }) Bx(x - 0.5, y - 0.5, -d - 2 * Px, x + 0.5, y + 0.5, -d - Px, m1); } Bx(-2.8, y1 - 6.4, -d - 2 * Px, 2.8, y1 - 0.4, -d, rich || metal != 1 ? gold : m1); Bx(-0.6, y1 - 4.6, -d - 3 * Px, 0.6, y1 - 2, -d - Px, dark); foreach (int s in new[] { -1, 1 }) Turn(s < 0 ? -hw : hw, y0, s < 0 ? d : -d, s < 0 ? 1 : 3, () => { Bx(d - 4, h * 0.60, -Px, d + 4, h * 0.60 + 2, 0, m0); Ring(d, h * 0.60 + 0.6, 0, 3.4); });
            // the lid: half a barrel on hinges at the back
            F(-hw - 1, y1 - 24, -d - 14, hw + 1, y1 + 30, d + 26, (x, y, z) =>
            {
                double p = y - y1, q = z - d, ly = p * ca + q * sa, lz = -p * sa + q * ca, o = Abs(x) - hw; bool iron = Band(x) || ly < 1.5 || Abs(x) > hw - 1.4; double g0 = iron ? Px * 0.999 : 0, k = (lz + d) / (d + g0); if (Abs(k) > 1 || o > g0 || ly < 0) return 0;
                double arch = lip + (rise + g0) * Sqrt(1 - k * k); if (ly > arch) return 0; double ki = (lz + d) / (d - w); if (Abs(x) < hw - w && Abs(ki) < 1 && ly < lip + (rise - w) * Sqrt(1 - ki * ki)) return 0; if (iron && (ly > arch - w * 0.6 || Abs(x) > hw - w || ly < 1.5)) return m0; if (Abs(lz + d) < d - w + 1.2 * Px && ly < lip + (rise - w) * Sqrt(Max(0, 1 - ki * ki)) + 1.2 * Px && Abs(x) < hw - w + Px) return c2; double t = Acos(Clamp(k, -1, 1)) / PI * 7; return Frac(t) < 0.10 ? D[0] : W[Mod((int)Floor(t), 2)];
            });
            if (ang > 0) { Bx(-hw + w, y0 + w, -d + w, hw - w, y0 + w + Px, d - w, c2); } if (!things) return;
            double Heap(double x, double z) => y1 - 2.6 + (ang > 1 ? 4.4 : 2) * Max(0, 1 - Sq(x / hw)) * Max(0, 1 - Sq(z / d) * 0.8) + 1.4 * (Noise(x * 0.3 + 30, z * 0.3 + 30, seed) - 0.5); if (ang > 0)
            {
                F(-hw + w, y0 + w, -d + w, hw - w, y1 + 5, d - w, (x, y, z) => { double t = Heap(x, z); return y > t || Abs(x) > hw - w || Abs(z) > d - w ? 0 : Noise(x * 0.55 + 60, z * 0.55 + 60, seed + 3) > 0.55 ? gold1 : gold; }); int coins = I(34 * ex); for (int i = 0; i < coins; i++) { double x = (Any(i, 95) * 2 - 1) * (hw - 4), z = (Any(i, 96) * 2 - 1) * (d - 4), t = Heap(x, z) - 0.4; double lean = Any(i, 97); if (lean < 0.66) Spin(1, x, t, z, 0, Max(0.9, Px), 1.9, (q, a1, dd) => q > 1.9 - Max(0.6, Px) ? gold2 : gold1); else Spin(lean < 0.83 ? 0 : 2, x, t + 0.9, z, 0, Max(0.8, Px), 1.9, (q, a1, dd) => q > 1.2 ? gold2 : gold1); }
                for (int i = 0; i < 9; i++) { double x = (Any(i, 98) * 2 - 1) * (hw - 4.4), z = -d * 0.72 + Any(i, 99) * d * 1.2; Gem(x, Heap(x, z) - 0.8, z, 1.7, bloom[i % 5], i % 3 == 0 ? white : bloom[i % 5]); } if (ang > 1) { double cx = -hw * 0.34; CrownAt(cx, Heap(cx, 0) - 0.6, 0, 3.8, gold1); double gx = hw * 0.42; Goblet(gx, Heap(gx, 1) - 0.8, 1, 9, gold1, bloom[1]); double vx = hw * 0.04; Vase(vx, Heap(vx, 4) - 1, 4, 9, 2, c0, gold1); }
                // beads over the edge
                double bx = hw * 0.30; for (int i = 0; i < 13; i++) { double t = i / 12.0 * PI; O(bx + 4.4 * Cos(t), y1 + 0.8 - 6.4 * Sin(t), -d - 1.6, 0.95, white); } foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) O(bx + s * 4.4, y1 + 0.9, -d - 1.2 + i * 1.6, 0.95, white);
            }
            foreach (var (x, z, n) in new[] { (hw + 5.4, -d + 2, 6), (hw + 2.6, -d - 4.6, 3), (-hw - 4.8, -d - 1, 5), (hw + 9.6, -d + 4, 2), (-hw * 0.4, -d - 6.6, 1), (-hw - 9, -d - 4, 1), (hw * 0.36, -d - 9, 1), (0.6, -d - 7.2, 2) }) Coins(x, 0, z, n); Gem(-hw * 0.72, 0, -d - 5, 2, bloom[1], white); Gem(hw * 0.66, 0, -d - 6.4, 1.8, bloom[4], white); Spin(0, -hw - 5, 1.9, -d + 6, 0, Max(0.9, Px), 1.9, (q, t, dd) => q > 1.2 ? gold1 : gold);
        }

        void SafeBox()
        {
            double hw = 17 * ex, d = 14, y0 = Stand(-hw, hw, -d, d), H = 46, y1 = y0 + H, w = 3.4, zf = -d; bool open = doors != 1; byte steel = g.C(0x9aa2a8), steel1 = g.C(0xb8bfc4), note = g.C(0x7fa07a), note1 = g.C(0xa9c3a0), sack = g.C(0xc3ab7c), line = metal == 2 ? m1 : m0;
            F(-hw, y0, -d, hw, y1, d, (x, y, z) => { double ex1 = hw - Abs(x), ey = Min(y - y0, y1 - y); if (ex1 + ey < 1.4) return 0; if (Abs(x) < hw - w && y > y0 + w && y < y1 - w && z < d - w) return 0; return z < -d + 1 && ex1 > 1 && ey > 1 && Min(ex1, ey) < 1 + Max(0.6, Px) && z < -d + Px ? line : ex1 < 2 && z > -d + 2 ? W[2] : W[0]; }); Bx(-hw + w, y0 + w, d - w - Px, hw - w, y1 - w, d - w, steel); foreach (int s in new[] { -1, 1 }) Bx(s < 0 ? -hw + w : hw - w - Px, y0 + w, -d + 2, s < 0 ? -hw + w + Px : hw - w, y1 - w, d - w, steel); foreach (double y in new[] { y0 + w, y1 - w - Px }) Bx(-hw + w, y, -d + 2, hw - w, y + Px, d - w, steel1);
            double x0 = -hw + w, x1 = hw - w, b = y0 + w + Px, t = y1 - w; if (open) { Bx(x0, Mix(b, t, 0.40), -d + 5, x1, Mix(b, t, 0.40) + 1.2, d - w, steel1); Bx(x0, Mix(b, t, 0.70), -d + 5, x1, Mix(b, t, 0.70) + 1.2, d - w, steel1); double xm = Mix(x0, x1, 0.44); Bx(x0, Mix(b, t, 0.70) + 1.2, -d + 6, xm, t, d - w, W[2]); Bx(x0 + 1, Mix(b, t, 0.70) + 2.2, -d + 6 - Px, xm - 1, t - 1, -d + 6, field); O(xm - 2.6, Mix(b, t, 0.85), -d + 5.2, 0.9, line); }
            if (open && things)
            {
                // gold bars and money, sacks, papers
                int m = Max(2, (int)((x1 - x0 - 2) / 6.6)); for (int j = 0; j < 4; j++) for (int i = 0; i < m - j / 2; i++) { double bw = 2.9, x = (i - (m - j / 2 - 1) / 2.0) * 6.6; for (int k = 0; k < 2; k++) { double z = -d + 9 + k * 8; F(x - bw, b + j * 2.7, z - 3.6, x + bw, b + j * 2.7 + 2.5, z + 3.6, (px, y, pz) => { double v = (y - b - j * 2.7) / 2.5 * 0.7; return Abs(px - x) < bw - v && Abs(pz - z) < 3.6 - v ? y > b + j * 2.7 + 2.5 - Px ? gold1 : gold : 0; }); } }
                double y2 = Mix(b, t, 0.40) + 1.2; int c = Max(2, (int)((x1 - x0) / 7)); for (int i = 0; i < c; i++) { double x = x0 + (i + 0.5) * (x1 - x0) / c; if (i == c - 1) { O(x, y2 + 3.4, -d + 9, 3.6, sack, 3.6, 3.6); R(x, y2 + 6, -d + 9, x, y2 + 8.4, -d + 9, 1.1, 2, sack); Spin(1, x, y2, -d + 9, 6.2, 7, 1.7, (q, a1, dd) => c0); Bx(x - 0.5, y2 + 2.2, -d + 5, x + 0.5, y2 + 4.6, -d + 6.4, ink); Bx(x - 1.4, y2 + 3, -d + 5, x + 1.4, y2 + 3.8, -d + 6.4, ink); continue; } int hi = 3 + (int)(Any(i, 33) * 3); for (int j = 0; j < hi; j++) { double o = 0.5 * (Any(i * 7 + j, 34) - 0.5); Bx(x - 2.8 + o, y2 + j * 1.7, -d + 6, x + 2.8 + o, y2 + (j + 1) * 1.7, -d + 13, j % 2 == 0 ? note : note1); Bx(x - 0.8 + o, y2 + j * 1.7, -d + 6, x + 0.8 + o, y2 + (j + 1) * 1.7, -d + 13, white); } }
                double y3 = Mix(b, t, 0.70) + 1.2, xb = Mix(x0, x1, 0.44); for (int i = 0; i < 4; i++) R(xb + 2.4 + i % 2 * 2.6 + i / 2 * 1.2, y3 + 1.1 + i / 2 * 2.0, -d + 6, xb + 2.4 + i % 2 * 2.6 + i / 2 * 1.2, y3 + 1.1 + i / 2 * 2.0, d - w - 1, 1.1, 1.1, i % 2 == 0 ? white : cream, true); Bx(x1 - 6, y3, -d + 6, x1 - 1, y3 + 3.4, -d + 12, c2); Bx(x1 - 6, y3 + 1.6, -d + 6 - Px, x1 - 1, y3 + 1.6 + Px, -d + 6, gold); Coins(x1 - 3.4, y3 + 3.4, -d + 9, 3);
            }
            // the door: thick, with a dial, a wheel and bolts
            double dw = 2 * (hw - w) - Px, dh = H - 2 * w - Px, th = 4.2; Turn(x1 - Px * 0.5, y0 + w + Px * 0.5, -d, open ? 3 : 0, () =>
            {
                double back = open ? 0 : 2.4; Bx(0, 0, back - th, dw, dh, back, W[0]); double f = back - th; double lw = Max(0.6, Px); F(1.4, 1.4, f - Px, dw - 1.4, dh - 1.4, f, (x, y, z) => { double p = Min(x - 1.4, dw - 1.4 - x), q = Min(y - 1.4, dh - 1.4 - y), e = Min(p, q), c = p + q - 4; return e < lw && c > 0 || Abs(c) < lw * 0.8 && Min(p, q) >= 0 && Max(p, q) < 4 ? line : 0; }); if (panel > 1) Carve(3.4, dh * 0.60, dw - 3.4, dh - 3.4, f, panel);
                double cx = dw * 0.64, cy = dh * 0.40, r = Min(5, dw * 0.21); Spin(2, cx, cy, f, -1, 0, 2, (q, a1, dd) => line); Spin(2, cx, cy, f, -2.4, -2.4 + Max(1, Px), r, (q, a1, dd) => q > r - Max(1, Px) || Abs(Frac(a1 / (2 * PI) * 5 + 0.25) - 0.5) * 2 * PI / 5 * q < Max(0.6, 0.52 / u) || q < 1.4 ? m1 : 0); R(cx, cy, f, cx, cy, f - 2.4, 0.9, 0.9, m2); double kx = dw * 0.26, kr = Min(3, dw * 0.12); Spin(2, kx, cy, f, -1.2, 0, kr, (q, a1, dd) => q > kr - Max(0.7, Px) ? white : black); Spin(2, kx, cy, f, -1.2 - Px, -1.2, kr * 0.5, (q, a1, dd) => m1); Bx(kx - 0.4, cy + kr * 0.4, f - 1.2 - Px, kx + 0.4, cy + kr, f - 1.2, m1);
                if (panel <= 1) { Spin(2, dw * 0.5, dh * 0.77, f, -Px, 0, Min(5.4, dw * 0.22), (q, a1, dd) => { double rr = Min(5.4, dw * 0.22); return q > rr - lw ? line : q < rr * 0.22 ? line : Frac(a1 / (2 * PI) * 8) < 0.5 && q < rr * 0.72 ? c0 : c2; }); }
                foreach (double k in new[] { 0.14, 0.86 }) { R(-0.6, dh * k - 2.6, f + 0.6, -0.6, dh * k + 2.6, f + 0.6, 1.2, 1.2, m2, true); Bx(-0.6, dh * k - 1.6, f - Px, 3.4, dh * k + 1.6, f, m2); }
                if (open) { Bx(2, 2, back, dw - 2, dh - 2, back + 1, steel); for (int i = 0; i < 4; i++) { double yy = dh * (0.16 + 0.226 * i); R(dw - 6, yy, back + 1.6, dw + 1.6, yy, back + 1.6 - 2.6, 1.1, 1.1, steel1); } Bx(dw - 7.4, dh * 0.10, back + 1, dw - 5.4, dh * 0.90, back + 1.8, steel1); }
            }, true);
            double yt = y1; if (top > 1) { Crown(-hw, hw, -d, d, yt); return; } if (!things) return; Clock(-hw * 0.40, yt, 0, 11); Pile(hw * 0.46, yt, 0, 3, 5);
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
