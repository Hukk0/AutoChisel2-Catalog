using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class GuildSignGenerator : IShapeGenerator
{
    public string Name => "GuildSign";
    public string DisplayName => Lang.L("Guild and shop signs", "Вывески ремёсел и лавок");
    public string Description => Lang.L(
        "Hanging signs in the round: the smith's anvil, the baker's pretzel, the barber's pole, a boot, a key, a tankard and many more. The thing itself on chains, or carved on a board, a shield or a banner; iron, timber, vine or dragon brackets, a post in the ground, a name below.",
        "Объёмные висячие вывески: наковальня кузнеца, крендель пекаря, столб цирюльника, сапог, ключ, кружка и много других. Сам предмет на цепях либо рельеф на доске, щите или полотнище; кованый, деревянный кронштейн, лоза, дракон или столб в земле, снизу табличка с названием.");

    static readonly string[] Crafts = { "Smith|Smith: anvil and hammer|Кузнец: наковальня и молот", "Boot|Shoemaker: boot|Сапожник: сапог", "Mortar|Apothecary: mortar|Аптекарь: ступка", "Pretzel|Baker: pretzel|Пекарь: крендель", "Bread|Baker: loaf and wheat|Пекарь: каравай и колосья", "Key|Locksmith: key|Замочник: ключ", "Barber|Barber: striped pole|Цирюльник: полосатый столб", "Tankard|Tavern: tankard|Таверна: кружка", "Fish|Fishmonger: fish|Рыбник: рыба", "Scissors|Tailor: scissors|Портной: ножницы",
        "Bull|Butcher: bull's head|Мясник: голова быка", "Ham|Butcher: cleaver and ham|Мясник: тесак и окорок", "Book|Bookshop: open book|Книжник: раскрытая книга", "Quill|Scribe: quill and ink|Писарь: перо и чернильница", "Horseshoe|Farrier: horseshoe|Коваль: подкова", "Ring|Jeweller: ring|Ювелир: кольцо", "Candles|Chandler: candles|Свечник: свечи", "Wheel|Wheelwright: wheel|Колёсник: колесо", "Arms|Armourer: shield and swords|Оружейник: щит и мечи", "Potion|Alchemist: flask|Алхимик: колба",
        "Moon|Inn: moon and star|Постоялый двор: месяц и звезда", "TopHat|Hatter: top hat|Шляпник: цилиндр", "Barrel|Brewer: barrel|Пивовар: бочонок", "Glasses|Optician: spectacles|Оптик: очки", "Watch|Watchmaker: pocket watch|Часовщик: карманные часы", "Flower|Florist: flower|Цветочник: цветок", "Grapes|Vintner: grapes|Винодел: виноград", "Apple|Greengrocer: apple|Зеленщик: яблоко", "Cheese|Cheesemonger: cheese|Сыровар: сыр", "Teapot|Tea room: teapot|Чайная: чайник",
        "Coffee|Coffee house: cup|Кофейня: чашка", "Scales|Money changer: scales|Меняла: весы", "Saw|Carpenter: saw and axe|Плотник: пила и топор", "Jug|Potter: jug|Гончар: кувшин", "Anchor|Harbour: anchor|Порт: якорь", "Horse|Stables: horse's head|Конюшня: голова лошади", "Witch|Magic shop: pointed hat|Магия: остроконечная шляпа", "Lyre|Music: lyre|Музыка: лира", "Bear|Toys: teddy bear|Игрушки: мишка", "Palette|Painter: palette|Художник: палитра",
        "Bow|Hunter: bow and arrow|Охотник: лук и стрела", "Picks|Miner: picks and a gem|Рудокоп: кирки и самоцвет", "Lollipop|Sweets: lollipop|Сладости: леденец", "Snake|Healer: staff and snake|Лекарь: посох со змеёй", "Umbrella|Umbrellas: umbrella|Зонтики: зонт", "Horn|Post: horn|Почта: рожок", "Crown|The Crown inn: crown|Трактир «Корона»: корона", "Skull|Pirate tavern: skull|Пиратская таверна: череп", "Chest|General store: chest|Лавка: сундук" };
    static readonly string[] Colours = { "Auto|Auto|Авто", "Red|Red|Красный", "Blue|Blue|Синий", "Green|Green|Зелёный", "Yellow|Yellow|Жёлтый", "Purple|Purple|Фиолетовый", "Orange|Orange|Оранжевый", "Brown|Brown|Коричневый", "Black|Black|Чёрный", "White|White|Белый" };
    static readonly int[] ColourRgb = { 0xb5342e, 0x3a67a8, 0x4a8a45, 0xe6b93a, 0x6f4896, 0xdd7a2a, 0x865231, 0x34333a, 0xeeeae0 };

    public ShapeParameter[] Parameters => new[] {
        Menu("craft", "Trade", "Ремесло", Crafts), Menu("board", "On what", "На чём", new[] { "Object|The thing itself|Сам предмет", "Round|Round board|Круглая доска", "Oval|Oval board|Овальная доска", "Shield|Shield|Щит", "Rect|Straight board|Прямая доска", "Arch|Arched board|Доска с полукругом", "Fancy|Carved board|Фигурная доска", "Banner|Cloth banner|Полотнище", "Hoop|Iron hoop|Железный обруч" }),
        Slider("size", "Size, voxels", "Размер, вокс.", 16, 10, 160), Menu("bracket", "Bracket", "Кронштейн", new[] { "Scroll|Wrought scrolls|Кованые завитки", "Arc|Iron arc|Кованая дуга", "Beam|Timber beam|Деревянный брус", "Vine|Vine|Лоза", "Dragon|Dragon|Дракон", "Post|Post in the ground|Столб в земле", "Ceiling|Chains from the ceiling|Цепи с потолка", "Flat|Flat on the wall|Прямо на стену", "None|None|Нет" }), Menu("side", "Wall", "Стена", new[] { "Left|On the left|Слева", "Right|On the right|Справа" }),
        Menu("finish", "Finish", "Отделка", new[] { "Paint|Painted|Крашеная", "Gold|Gilded|Золочёная", "Iron|Black iron|Чёрное железо", "Wood|Carved wood|Резное дерево", "Patina|Green copper|Медь с патиной", "Stone|Stone|Камень" }), Menu("accent", "Main colour", "Главный цвет", Colours), Menu("ground", "Board colour", "Цвет доски", new[] { "Oak|Oak|Дуб", "Dark|Dark oak|Тёмный дуб", "Red|Red|Красный", "Green|Green|Зелёный", "Blue|Blue|Синий", "Black|Black|Чёрный", "Cream|Cream|Кремовый" }), Menu("metal", "Metal", "Металл", new[] { "Iron|Black iron|Чёрное железо", "Steel|Steel|Сталь", "Brass|Brass|Латунь", "Copper|Copper|Медь", "Patina|Green copper|Медь с патиной" }),
        new ShapeParameter { Id = "text", Label = Lang.L("Name below", "Название снизу"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" }, Check("lamp", "Lantern", "Фонарь", false), Slider("lift", "Post: height under the sign", "Столб: высота под вывеской", 32, 0, 160) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Sign(new Args(p, Parameters)).Build();

    sealed class Sign
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int craft, board, bracket, finish; readonly double u; readonly byte iron, iron1, wood, wood1, wood2, gr0, gr1, gr2, gold, lamp;
        double s, cx, cy, dep, m, mz; int mode, face, xa = 9999, xb = -9999, ya = 9999, yb = -9999; bool over; byte A0, A1, A2;
        public Sign(Args a)
        {
            this.a = a; craft = a["craft"]; board = a["board"]; bracket = a["bracket"]; finish = a["finish"]; u = a["size"] / 32.0; int c = new[] { 0x3b3d44, 0x9aa1aa, 0xc99a3c, 0xb06a43, 0x6fae94 }[a["metal"]]; iron = g.C(c); iron1 = g.C(Tint(c, 1.28)); wood = g.C(0x8a6038); wood1 = g.C(0x9d7145); wood2 = g.C(0x6b4829); c = new[] { 0xa87a48, 0x5f422b, 0x93302b, 0x2f5b43, 0x2f4d7c, 0x2f2e34, 0xe6dcc0 }[a["ground"]]; gr0 = g.C(c); gr1 = g.C(Tint(c, 1.08)); gr2 = g.C(Tint(c, 0.82)); gold = g.C(0xd9a73d); lamp = g.C(0xffd873);
        }
        static int I(double v) => (int)Round(v);
        static double Frac(double v) => v - Floor(v);
        byte K(int rgb)
        {
            if (finish == 0) return g.C(rgb); double l = (((rgb >> 16) & 255) * 0.3 + ((rgb >> 8) & 255) * 0.59 + (rgb & 255) * 0.11) / 255; int b = new[] { 0, 0xd6a236, 0x40434b, 0x9a6d3f, 0x6fae94, 0xb0aba0 }[finish]; return g.C(Tint(b, l < 0.25 ? 0.62 : l < 0.45 ? 0.84 : l < 0.7 ? 1.0 : 1.18));
        }
        void Acc(int def) { int c = a["accent"] == 0 ? def : ColourRgb[a["accent"] - 1]; A0 = K(c); A1 = K(Blend(c, 0xffffff, 0.24)); A2 = K(Tint(c, 0.72)); }

        // ---- the emblem is drawn in its own units: x to the right, y up, z to the viewer, about 32 high; the back repeats the front ----
        void P(double x0, double y0, double x1, double y1, double zm, Func<double, double, double, int> f)
        {
            int d = mode == 2 ? 1 : -1; double p = cx + d * x0 * s, q = cx + d * x1 * s; int i0 = (int)Floor(Min(p, q)), i1 = (int)Ceiling(Max(p, q)), j0 = (int)Floor(cy + y0 * s), j1 = (int)Ceiling(cy + y1 * s), n = Max(1, (int)Ceiling(zm * s * dep) + (mode == 0 ? 0 : 1));
            for (int i = i0; i < i1; i++) for (int j = j0; j < j1; j++) { double x = d * (i + 0.5 - cx) / s, y = (j + 0.5 - cy) / s; for (int k = 0; k < n; k++) { double z = (mode == 0 ? k + 0.5 : k) / (s * dep); if (mode != 2) Put(i, j, -face - 1 - k, f(x, y, z)); if (mode == 2) Put(i, j, face + k, f(x, y, z)); else if (mode == 0) Put(i, j, k, f(x, y, -z)); } }
        }
        void Put(int x, int y, int z, int c) { if (c == 0 || over && g.Get(x, y, z) == 0) return; g.Set(x, y, z, c < 0 ? (byte)0 : (byte)c); if (c > 0) { xa = Min(xa, x); xb = Max(xb, x + 1); ya = Min(ya, y); yb = Max(yb, y + 1); } }
        /// <summary>By the thickness (half of it) at a place, below 0 there is nothing.</summary>
        void H(double x0, double y0, double x1, double y1, double zm, Func<double, double, double> h, byte c) { double lx = 1e9, ly = 1e9, v = -1; P(x0, y0, x1, y1, Max(zm, mz), (x, y, z) => { if (x != lx || y != ly) { lx = x; ly = y; v = h(x, y); if (v >= 0) v = Max(v, mz); } return Abs(z) <= v ? c : 0; }); }
        void Pa(double x0, double y0, double x1, double y1, Func<double, double, double, int> f) { over = true; P(x0, y0, x1, y1, 16, f); over = false; }
        void Pd(double x, double y, double r, byte c) { r = Max(r, 0.6 / s); Pa(x - r, y - r, x + r, y + r, (px, py, pz) => Sq(px - x) + Sq(py - y) <= r * r ? c : 0); }
        void Bl(double x0, double y0, double z0, double x1, double y1, double z1, byte c) { double k = 0.52 / s; if (x1 - x0 < 2 * k) { double q = (x0 + x1) / 2; x0 = q - k; x1 = q + k; } if (y1 - y0 < 2 * k) { double q = (y0 + y1) / 2; y0 = q - k; y1 = q + k; } z1 = Max(z1, z0 + mz); P(x0, y0, x1, y1, z1, (x, y, z) => x >= x0 && x <= x1 && y >= y0 && y <= y1 && Abs(z) >= z0 && Abs(z) <= z1 ? c : 0); }
        void El(double x, double y, double z, double rx, double ry, double rz, byte c) { rx = Max(rx, m); ry = Max(ry, m); rz = Max(rz, m); P(x - rx, y - ry, x + rx, y + ry, z + rz, (px, py, pz) => Sq((px - x) / rx) + Sq((py - y) / ry) + Sq((Abs(pz) - z) / rz) <= 1 ? c : 0); }
        void Cp(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) { r0 = Max(r0, m); r1 = Max(r1, m); double dx = x1 - x0, dy = y1 - y0, dz = z1 - z0, l = Max(1e-9, dx * dx + dy * dy + dz * dz), r = Max(r0, r1); P(Min(x0, x1) - r, Min(y0, y1) - r, Max(x0, x1) + r, Max(y0, y1) + r, Max(z0, z1) + r, (x, y, z) => { z = Abs(z); double t = ((x - x0) * dx + (y - y0) * dy + (z - z0) * dz) / l; if (flat && (t < 0 || t > 1)) return 0; t = Clamp(t, 0, 1); return Sq(x - x0 - dx * t) + Sq(y - y0 - dy * t) + Sq(z - z0 - dz * t) <= Sq(r0 + (r1 - r0) * t) ? c : 0; }); }
        void Cy(double x, double y, double r, double h, byte c) { r = Max(r, m); H(x - r, y - r, x + r, y + r, h, (px, py) => Sq(px - x) + Sq(py - y) <= r * r ? h : -1, c); }
        void Rg(double x, double y, double r0, double r1, double h, byte c) => H(x - r1, y - r1, x + r1, y + r1, h, (px, py) => { double q = Sqrt(Sq(px - x) + Sq(py - y)); return q <= r1 && q >= Min(r0, r1 - 1.05 / s) ? h : -1; }, c);
        void To(double x, double y, double R, double r, byte c, double from = -200, double to = 200) { r = Max(r, m); P(x - R - r, y - R - r, x + R + r, y + R + r, r, (px, py, pz) => { double q = Sqrt(Sq(px - x) + Sq(py - y)); if (Sq(q - R) + pz * pz > r * r) return 0; double t = Atan2(py - y, px - x) * 180 / PI; return t >= from && t <= to || t + 360 >= from && t + 360 <= to ? c : 0; }); }
        void La(double x, double[] prof, byte c, Func<double, double, double, byte> paint = null) { double r = 0; for (int i = 1; i < prof.Length; i += 2) r = Max(r, prof[i]); r = Max(r, m); P(x - r, prof[0], x + r, prof[prof.Length - 2], r, (px, py, pz) => { double q = Sqrt(Sq(px - x) + pz * pz), k = Radius(prof, py); if (k <= 0 || q > Max(k, m)) return 0; return paint == null ? c : paint(py, Atan2(pz, px - x), q); }); }
        static bool In(double[] p, double x, double y) { bool o = false; for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2) if (p[i + 1] > y != p[j + 1] > y && x < (p[j] - p[i]) * (y - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) o = !o; return o; }
        static double Near(double[] p, double x, double y, bool closed) { double b = 1e9; int n = p.Length / 2; for (int i = 0; i < (closed ? n : n - 1); i++) { int j = (i + 1) % n; double dx = p[j * 2] - p[i * 2], dy = p[j * 2 + 1] - p[i * 2 + 1], t = Clamp(((x - p[i * 2]) * dx + (y - p[i * 2 + 1]) * dy) / Max(1e-9, dx * dx + dy * dy), 0, 1); b = Min(b, Sq(x - p[i * 2] - dx * t) + Sq(y - p[i * 2 + 1] - dy * t)); } return Sqrt(b); }
        static void Ends(double[] p, out double x0, out double y0, out double x1, out double y1) { x0 = y0 = 1e9; x1 = y1 = -1e9; for (int i = 0; i < p.Length; i += 2) { x0 = Min(x0, p[i]); x1 = Max(x1, p[i]); y0 = Min(y0, p[i + 1]); y1 = Max(y1, p[i + 1]); } }
        void Po(double[] p, double h, byte c, double round = 0, double rim = 0, byte rc = 0) { Ends(p, out double x0, out double y0, out double x1, out double y1); H(x0, y0, x1, y1, h, (x, y) => { if (!In(p, x, y)) return -1; if (round <= 0) return h; double d = Min(1, Near(p, x, y, true) / round); return h * Sqrt(1 - Sq(1 - d)); }, c); if (rim > 0) { rim = Max(rim, 0.9 / s); H(x0, y0, x1, y1, h + 0.7, (x, y) => In(p, x, y) && Near(p, x, y, true) < rim ? h + 0.7 : -1, rc); } }
        void Fl(double[] p, double w, double h, byte c) { w = Max(w, 0.6 / s); Ends(p, out double x0, out double y0, out double x1, out double y1); H(x0 - w, y0 - w, x1 + w, y1 + w, h, (x, y) => Near(p, x, y, false) <= w ? h : -1, c); }
        static double[] Cu(double[] p, bool closed = true, int steps = 6) { int n = p.Length / 2; var o = new List<double>(); double G(int i, int k) => p[(closed ? (i + n) % n : Clamp(i, 0, n - 1)) * 2 + k]; for (int i = 0; i < (closed ? n : n - 1); i++) for (int q = 0; q < steps; q++) { double t = q / (double)steps; for (int k = 0; k < 2; k++) o.Add(0.5 * (2 * G(i, k) + (G(i + 1, k) - G(i - 1, k)) * t + (2 * G(i - 1, k) - 5 * G(i, k) + 4 * G(i + 1, k) - G(i + 2, k)) * t * t + (3 * G(i, k) - G(i - 1, k) - 3 * G(i + 1, k) + G(i + 2, k)) * t * t * t)); } if (!closed) { o.Add(p[p.Length - 2]); o.Add(p[p.Length - 1]); } return o.ToArray(); }
        void Tu(double[] p, double r0, double r1, byte c, double z = 0, Func<double, double> r = null) { var q = Cu(p, false); int n = q.Length / 2; for (int i = 0; i + 1 < n; i++) { double t = i / (n - 1.0), v = (i + 1) / (n - 1.0); Cp(q[i * 2], q[i * 2 + 1], z, q[i * 2 + 2], q[i * 2 + 3], z, r == null ? r0 + (r1 - r0) * t : r(t), r == null ? r0 + (r1 - r0) * v : r(v), c); } }
        static double[] Rr(double x, double y, double w, double h, double deg) { double c = Cos(deg * PI / 180), n = Sin(deg * PI / 180); double[] o = { -w / 2, -h / 2, w / 2, -h / 2, w / 2, h / 2, -w / 2, h / 2 }; for (int i = 0; i < 8; i += 2) { double p = o[i], q = o[i + 1]; o[i] = x + p * c - q * n; o[i + 1] = y + p * n + q * c; } return o; }
        static double[] Turn(double x, double y, double deg, params double[] p) { double c = Cos(deg * PI / 180), n = Sin(deg * PI / 180); var o = new double[p.Length]; for (int i = 0; i < p.Length; i += 2) { o[i] = x + p[i] * c - p[i + 1] * n; o[i + 1] = y + p[i] * n + p[i + 1] * c; } return o; }
        static double[] St(double x, double y, double R, double r, int n, double deg = 90) { var o = new double[n * 4]; for (int i = 0; i < n * 2; i++) { double t = (deg + i * 180.0 / n) * PI / 180, q = i % 2 == 0 ? R : r; o[i * 2] = x + Cos(t) * q; o[i * 2 + 1] = y + Sin(t) * q; } return o; }
        void Lf(double x, double y, double len, double w, double deg, byte c, double h = 1.0, byte vein = 0) { Po(Turn(x, y, deg, 0, 0, len * 0.2, w * 0.7, len * 0.45, w, len * 0.75, w * 0.6, len, 0, len * 0.75, -w * 0.6, len * 0.45, -w, len * 0.2, -w * 0.7), h, c); if (vein != 0 && s * w > 3) Fl(Turn(x, y, deg, 0, 0, len * 0.8, 0), 0.3, h + 0.2, vein); }
        static IEnumerable<double[]> Tri(params double[] p) { for (int i = 0; i + 2 < p.Length; i += 3) yield return new[] { p[i], p[i + 1], p[i + 2] }; }
        static double[] Mx(double[] p) { var o = new double[p.Length]; for (int i = 0; i < p.Length; i += 2) { o[i] = -p[i]; o[i + 1] = p[i + 1]; } return o; }

        void Emblem(double x, double y, double scale, double depth, int how, int plane)
        {
            cx = x; cy = y; s = scale; dep = depth; mode = how; face = plane; m = 0.87 / s; mz = how == 0 ? 0.55 / (s * dep) : 0; byte bk = K(0x2d2c31), wh = K(0xf1ece0), cr = K(0xe6d6ae), g0 = K(0xdba83c), g1 = K(0xf0c95e), g2 = K(0xb07f28), st = K(0xaab0b9), s1 = K(0xc9ced4), s2 = K(0x7f858e), w0 = K(0x94663a), w1 = K(0xad7d4a), w2 = K(0x6d4828), gn = K(0x4d8a42), gd = K(0x37682f), ln = K(0x6b3d22), rd = K(0xb8352f);
            switch (craft)
            {
                case 0: { byte i0 = K(0x4a4e57), i1 = K(0x676c77), i2 = K(0x363940); Po(new[] { -16, 5.4, -8, 1.4, -3.6, 0.2, -2.8, -4, -5, -8, 5, -8, 2.8, -4, 4.4, 0, 14, 1.6, 14, 6, -9, 6 }, 3.0, i0); Bl(-5.4, -9.8, 0, 5.4, -7.4, 3.6, i0); Bl(-9, -14, 0, 9, -9.6, 4.8, i2); Bl(-8.6, 4.4, 0, 14, 6.2, 3.8, i1); Cp(-3, 11.6, 0, 13.4, 15.7, 0, 1.2, 1.2, w0); Po(Rr(-3, 11.6, 6, 10.6, 14), 2.9, st); Po(Rr(-3, 11.6, 6.1, 3, 14), 3.2, s2); Bl(4, 6.2, 0, 11, 8, 1.9, K(0xf08a2c)); Bl(5, 6.6, 0, 9, 8, 2.0, K(0xffc85a)); break; }
                case 1: Acc(0x8a5230); Po(new[] { -3.4, 14, 7.4, 14, 6.6, 5, 6.6, 0, 8, -5, 8.4, -10.4, -13.6, -10.4, -15, -7.4, -13.4, -4.2, -8.8, -2, -4.4, 0.6, -3, 5 }, 4.8, A0, 3.2); Bl(-15.4, -12.6, 0, 8.8, -10.2, 4.9, bk); Bl(2.8, -15.8, 0, 9, -12.4, 4.6, bk); Po(new[] { -4.6, 10, 8.6, 9.4, 9.2, 15.2, -5, 15.6 }, 5.4, A1, 1.2); Pa(-6, -2.4, 9, 1.4, (x1, y1, z1) => y1 > -2.2 - x1 * 0.04 && y1 < 0.6 - x1 * 0.04 ? A2 : 0); Pa(-10, -10, -8, 0, (x1, y1, z1) => Abs(x1 + 9) < 0.6 ? A2 : 0); Bl(-0.8, -2.8, 0, 3.4, 1.4, 5.4, g0); Bl(0.5, -1.7, 0, 2.1, 0.3, 5.7, A2); break;
                case 2: La(0, new[] { -14.4, 8.4, -12.6, 8.4, -12, 5.4, -10, 4.8, -9, 7, -5, 9.6, 1, 11, 4, 11.2, 4.2, 12.4, 6.6, 12.4 }, wh, (h, t, q) => h > 4.2 || h < -12.4 ? g0 : wh); Cp(-1, 4, 0, 8.4, 13.4, 0, 1.6, 1.8, w0); El(9.6, 14.4, 0, 2.7, 2.7, 2.7, w1); Lf(-3, 5.4, 9.6, 2.7, 112, gn, 1.0, gd); Lf(-6, 5.6, 8.4, 2.5, 146, K(0x68a353), 1.0, gd); Pa(-6, -9, 6, 4, (x1, y1, z1) => Abs(x1) < 1.7 && Abs(y1 + 2.4) < 5 || Abs(y1 + 2.4) < 1.7 && Abs(x1) < 5 ? gn : 0); break;
                case 3: { byte c = K(0xbb7631), c1 = K(0xd29147); Tu(new[] { 8.6, -9.4, 4, -4.4, 0, 0.2, -4.6, 7, -9.6, 10.4, -13.8, 6.6, -13.2, -1, -8.4, -8.8, 0, -12, 8.4, -8.8, 13.2, -1, 13.8, 6.6, 9.6, 10.4, 4.6, 7, 0, 0.2, -4, -4.4, -8.6, -9.4 }, 0, 0, c, 0, t => 1.7 + 1.3 * Exp(-Sq((t - 0.5) / 0.17))); Pa(-16, -16, 16, 16, (x1, y1, z1) => Hash(I(Floor(x1 / 1.7)) + 90, I(Floor(y1 / 1.7)) + 90, 7) > 0.87 ? wh : Hash(I(Floor(x1 / 5)) + 9, I(Floor(y1 / 4)) + 9, 3) > 0.62 ? c1 : 0); Pa(-5, -13, 5, -11, (x1, y1, z1) => Abs(y1 + 12 - x1 * x1 * 0.03) < 0.7 ? cr : 0); break; }
                case 4: { foreach (int q in new[] { -27, 0, 27 }) { double sn = Sin(q * PI / 180), cs = Cos(q * PI / 180); Cp(0, -6, 0, sn * 20, -6 + cs * 20, 0, 0.6, 0.6, g2); foreach (double e in new[] { -2.4, 0, 2.4 }) Fl(Turn(sn * 17, -6 + cs * 17, 90 - q, 0, e * 0.4, 5.6, e), 0.3, 0.6, g1); Lf(sn * 8.6, -6 + cs * 8.6, 12, 2.9, 90 - q, g0, 1.7); Pa(-16, 0, 16, 18, (x1, y1, z1) => { double l = x1 * sn + (y1 + 6) * cs, v = Abs(x1 * cs - (y1 + 6) * sn); return v < 3 && l > 8.6 && l < 20.6 && Frac((l - v * 0.9) / 2.4) < 0.4 ? g2 : 0; }); } byte c = K(0xbb7631); Po(Cu(new[] { -14.6, -9, -12.6, -2.6, -6, 1, 0, 1.8, 6, 1, 12.6, -2.6, 14.6, -9, 12, -12.6, 0, -13.2, -12, -12.6 }), 6.2, c, 5.4); for (int k = 0; k < 4; k++) { double q = -7.8 + k * 5.2; Pa(q - 4, -8, q + 4, 1, (x1, y1, z1) => Abs(x1 - q - (y1 + 4) * 0.4) < 1.05 && y1 > -7.6 && y1 < 0.2 ? cr : 0); } Pa(-16, -14, 16, -10.6, (x1, y1, z1) => K(0xcf9148)); break; }
                case 5: Acc(0xdba83c); To(-4.1, 7.2, 3.2, 1.3, A0); To(4.1, 7.2, 3.2, 1.3, A0); To(0, 12, 3.2, 1.3, A0); Cy(0, 8.8, 1.8, 1.4, A1); Cp(0, 5, 0, 0, -14.6, 0, 1.6, 1.4, A0); La(0, new[] { 2, 2.7, 4, 2.7 }, A1); La(0, new[] { -1, 2.3, 0.4, 2.3 }, A2); Bl(0, -13.6, 0, 3.6, -5.4, 1.1, A0); Bl(3, -13.6, 0, 7.6, -11.2, 1.1, A0); Bl(3, -7.8, 0, 7.6, -5.4, 1.1, A0); Bl(3, -10.4, 0, 5.8, -8.8, 1.1, A1); break;
                case 6: Acc(0xb8352f); La(0, new[] { -10, 4.6, 10, 4.6 }, wh, (h, t, q) => { double v = Frac(t / (2 * PI) + h / 12.0); return v < 0.27 ? A0 : v > 0.5 && v < 0.73 ? K(0x3a5fa0) : wh; }); foreach (int e in new[] { -1, 1 }) { var pr = e > 0 ? new[] { 9.6, 5.8, 11, 5.8, 11.2, 4, 12.4, 4.8, 14, 3, 14.6, 1.4, 16, 1.2 } : new[] { -16, 1.2, -14.6, 1.4, -14, 3, -12.4, 4.8, -11.2, 4, -11, 5.8, -9.6, 5.8 }; La(0, pr, g0); } break;
                case 7: La(0, new[] { -14.4, 9, -12.4, 9, -12.2, 8, 5.4, 7.3, 7.6, 7.5 }, w0, (h, t, q) => h < -12.4 || h > -9.4 && h < -7.6 || h > 3 && h < 4.8 ? K(0x4a4e57) : Frac(t / (2 * PI) * 14 + 0.25) < 0.5 ? w0 : w1); To(7.6, -3, 5.8, 1.4, w2, -105, 105); El(-4.4, 8.6, 0, 4.6, 3.6, 4.8, wh); El(2.4, 9.6, 0, 5, 4.2, 5.2, wh); El(6, 8, 0, 3.2, 2.6, 3.6, wh); El(-1, 11.6, 0, 3.8, 3, 3.6, wh); Cp(-4.4, 7.4, 6, -4.4, 1.4, 6.8, 1.4, 1.2, wh); Cp(3, 7, 7, 3, 4, 7.2, 1.2, 1.1, wh); break;
                case 8: Acc(0x5c8fa8); Po(new[] { 10.4, 1.6, 16.2, 7.6, 14.4, 0, 16.2, -7.6, 10.4, -1.6 }, 1.4, A2); Po(new[] { -5, 5.4, -1, 10.6, 5, 8.6, 6.4, 3.4 }, 1.1, A2); Po(new[] { -2.4, -5, 1.4, -9.8, 5, -4 }, 1.1, A2); Po(Cu(new[] { -14.8, 0.4, -11, 3.8, -4, 6.6, 3, 5.8, 9, 2.4, 12.4, 1.6, 12.4, -1.6, 9, -2.4, 3, -5.2, -4, -6, -11, -3.6 }), 4.4, A0, 4.6); Pa(-15, -7, 11, 7, (x1, y1, z1) => y1 < -1.6 ? K(0xe2e3d6) : x1 > -5.4 && Sqrt(Sq(Frac(x1 / 3.4 + (I(Floor(y1 / 2.2)) & 1) * 0.5) - 0.5) + Sq((Frac(y1 / 2.2) - 0.5) * 0.7)) < 0.27 ? A1 : 0); Pa(-9, -5, -5, 5, (x1, y1, z1) => Abs(x1 + 6.2 + 0.09 * y1 * y1) < 0.65 && Abs(y1) < 4.4 ? A2 : 0); Cy(-10.4, 1.4, 1.8, 4.2, wh); Cy(-10.4, 1.4, 0.9, 4.6, bk); Pa(-15.4, -1.8, -12.2, -0.4, (x1, y1, z1) => Abs(y1 + 1) < 0.5 ? bk : 0); Po(new[] { -4.2, 0, 1.4, -2.8, -3.4, -4 }, 5, A2); break;
                case 9: Acc(0xdba83c); Po(new[] { -2, -1.4, 1.3, -1.8, 7, 15.8, 3.2, 13 }, 1.1, st); Po(new[] { 2, -1.4, -1.3, -1.8, -7, 15.8, -3.2, 13 }, 1.3, s1); foreach (int e in new[] { -1, 1 }) { Tu(new[] { 0, 0.6, e * 2.2, -3.6, e * 4.2, -7.2 }, 1.6, 1.3, A0); To(e * 5.8, -10.8, 4, 1.4, A0); } Cy(0, 0, 1.6, 2.4, A1); Cy(0, 0, 0.7, 2.7, A2); break;
                case 10: Acc(0x7a4a2e); foreach (int e in new[] { -1, 1 }) { Tu(new[] { e * 4, 6.2, e * 9.4, 7, e * 13.6, 10, e * 13.8, 15 }, 1.9, 0.6, cr); Cp(e * 5.4, 4, 0, e * 12.4, 2.6, 0, 2.0, 1.0, A2); } Po(new[] { -5, 7, 5, 7, 6.6, 2, 4.6, -6, 4.8, -10.6, 3, -13.4, -3, -13.4, -4.8, -10.6, -4.6, -6, -6.6, 2 }, 4.8, A0, 3.2); Pa(-2.4, -8, 2.4, 6, (x1, y1, z1) => Abs(x1) < 1.4 + (y1 + 8) * 0.05 ? A1 : 0); El(0, -10.6, 1.4, 5.4, 3.7, 4.8, K(0xdcb49a)); El(0, 6.8, 2, 4, 2, 3.4, A2); foreach (int e in new[] { -1, 1 }) { Pd(e * 2.2, -10, 1.0, K(0x5b3326)); Pd(e * 4, 0.8, 1.5, wh); Pd(e * 3.8, 0.6, 0.9, bk); } To(0, -13.6, 2.2, 0.8, g0, -190, 10); break;
                case 11: Acc(0xb5553f); Po(new[] { -14.8, 14.8, 4.4, 14.8, 4.4, 3, -13.4, 1.6 }, 1.0, st); Pa(-15, 1, 5, 5, (x1, y1, z1) => y1 < 3.4 + (x1 + 13.4) * 0.08 ? s1 : 0); Pd(-11, 12, 1.2, s2); Cp(4.4, 12.2, 0, 15, 12.2, 0, 1.7, 1.7, w0); foreach (double q in new[] { 7.0, 11.6 }) Pd(q, 12.2, 0.7, g0); Cp(8, -8.4, 0, 13.4, -12.2, 0, 1.4, 1.3, cr); El(14.4, -11.4, 0, 1.8, 1.8, 1.7, cr); El(13.2, -13.8, 0, 1.8, 1.8, 1.7, cr); Po(Cu(new[] { -13.8, -4.6, -9, 1.6, -1, 3.4, 5.4, -0.6, 9.4, -6.4, 8.4, -10, 2, -12.6, -6, -13, -12.4, -10.4 }), 5.4, A0, 4.4); Pa(-14, -13, 0, 4, (x1, y1, z1) => { double q = Sqrt(Sq((x1 + 7.4) / 5.2) + Sq((y1 + 5.4) / 6.2)); return q < 0.2 ? cr : q < 0.78 ? K(0xe59a88) : q < 1.02 ? wh : 0; }); break;
                case 12: Acc(0x9a2f2c); Po(new[] { -15.8, 8.6, 0, 6.8, 15.8, 8.6, 15.8, -10.4, 0, -12.4, -15.8, -10.4 }, 1.2, A0); foreach (int e in new[] { -1, 1 }) { var pg = new[] { -14.4, 10.4, -8, 11.6, -3, 10.4, -0.2, 7.8, -0.2, -10.2, -3, -7.8, -8, -6.8, -14.4, -8 }; Po(e < 0 ? pg : Mx(pg), 2.3, wh); } Pa(-13, -7, 13, 9, (x1, y1, z1) => { double w = Abs(x1), v = y1 + 0.02 * Sq(w - 8); if (w < 0.5) return K(0xc9bb98); if (x1 > -12.4 && x1 < -8.4 && v > 4.2 && v < 8.4) return A0; return w > 2.6 && w < 12.4 && v > -5.6 && v < 8.8 && Frac(v / 2.8) < 0.38 ? K(0x9b8f7b) : 0; }); Bl(1.6, -15.4, 0, 3.4, -7.6, 2.7, g0); break;
                case 13: Acc(0xf1ece0); La(-4, new[] { -14.6, 6.8, -13.6, 7.6, -8, 7.6, -6, 4.2, -5, 3.5, -3.6, 3.5, -3.5, 4.4, -2, 4.4 }, K(0x31446e)); Pa(-9, -13, 1, -8, (x1, y1, z1) => Abs(x1 + 4) < 4.4 && y1 > -12.4 && y1 < -8.6 ? cr : 0); Pa(-7, -11.4, -1, -9.6, (x1, y1, z1) => Abs(x1 + 4) < 2.8 && Abs(y1 + 10.5) < 0.6 ? bk : 0); Po(Cu(new[] { -2, -1.8, -1.8, 4, 2.4, 10.8, 9, 14.8, 14.6, 16.4, 13.6, 11, 9.4, 4.8, 3.4, 0.4 }), 1.0, A0); Pa(-3, -2, 15, 17, (x1, y1, z1) => Frac((x1 * 0.4 + y1) / 4.2) < 0.2 ? A2 : 0); Fl(new[] { -4, -5, 0, 1.4, 6, 8.4, 13.4, 15.2 }, 0.55, 1.4, K(0xb99f6a)); break;
                case 14: { Acc(0x8d939c); var p = Cu(new[] { -6.4, -13.6, -10.2, -6, -10.8, 1, -7.6, 8.6, 0, 11.8, 7.6, 8.6, 10.8, 1, 10.2, -6, 6.4, -13.6 }, false); Fl(p, 3.3, 1.6, A0); Fl(p, 0.9, 1.9, A2); Bl(-9.8, -15.4, 0, -4.6, -12.6, 2.4, A1); Bl(4.6, -15.4, 0, 9.8, -12.6, 2.4, A1); int n = p.Length / 2; foreach (double t in new[] { 0.14, 0.24, 0.34, 0.66, 0.76, 0.86 }) { int k = (int)(t * (n - 1)); Cy(p[k * 2], p[k * 2 + 1], 0.95, 2.2, bk); } Po(new[] { -2.4, 14, 0, 16.4, 2.4, 14, 2.4, 13, -2.4, 13 }, 1.4, A1); break; }
                case 15: Acc(0x92d8ea); To(0, -5, 8.8, 2.1, g0); To(0, -5, 8.8, 1.0, g1); Po(new[] { -3.4, 1.6, -5.4, 6.4, 5.4, 6.4, 3.4, 1.6 }, 2.6, g2); Po(new[] { -7, 10.6, -4.2, 14.6, 4.2, 14.6, 7, 10.6, 0, 2.8 }, 4.2, A0, 5); Pa(-8, 2, 8, 15, (x1, y1, z1) => y1 > 10.6 ? Abs(x1) < 2.6 ? wh : A1 : Abs(x1) < (y1 - 2.8) * 0.3 ? A1 : x1 > 0 ? A2 : 0); break;
                case 16: La(0, new[] { -14.6, 6.6, -13.2, 6.6, -12.4, 3, -11, 1.8, -6, 1.5, -5.2, 2.6, -4, 1.5, 2, 1.5, 2.4, 3.4, 3.6, 3.4 }, g0); foreach (int e in new[] { -1, 1 }) { Tu(new[] { e * 9.6, 0.4, e * 9, -4, e * 4.6, -6, 0, -4.6 }, 1.1, 1.1, g0); La(e * 9.6, new[] { -0.4, 1.4, 0.6, 3.3, 1.8, 3.3 }, g1); } foreach (int e in new[] { -1, 0, 1 }) { double h = e == 0 ? 10.6 : 7.6, b = e == 0 ? 3.4 : 1.6; La(e * 9.6, new[] { b, 2.1, h, 2.0 }, wh); Cp(e * 9.6 - 1.4, h - 0.4, 1.4, e * 9.6 - 1.4, h - 4, 1.4, 0.8, 0.8, cr); El(e * 9.6, h + 2.7, 0, 1.5, 2.9, 1.4, K(0xf08a2c)); El(e * 9.6, h + 2, 0, 0.9, 1.5, 1.5, K(0xffdb70)); } break;
                case 17: for (int i = 0; i < 10; i++) { double t = i * PI / 5; Cp(0, 0, 0, Cos(t) * 13, Sin(t) * 13, 0, 1.3, 1.0, w1); } Rg(0, 0, 11, 14.4, 1.9, w0); Pa(-15, -15, 15, 15, (x1, y1, z1) => { double q = Sqrt(x1 * x1 + y1 * y1); return q > 11 && q < 14.4 && Frac(Atan2(y1, x1) / (2 * PI) * 5 + 0.25) < 0.05 ? w2 : 0; }); Rg(0, 0, 14.3, 15.8, 2.3, K(0x4a4e57)); Cy(0, 0, 3.8, 3.4, w2); Cy(0, 0, 2.4, 4.2, K(0x4a4e57)); Cy(0, 0, 1.1, 4.8, st); break;
                case 18: Acc(0xa8322d); foreach (int e in new[] { -1, 1 }) { double[] T(params double[] p) => e < 0 ? p : Mx(p); Po(T(-9.6, -7.8, 11.6, 13.6, 14.8, 16, 13.4, 11.8, -7.8, -9.6), 1.0, e < 0 ? st : s1); Fl(T(-12.4, -5.6, -5.6, -12.4), 1.0, 1.5, g0); Cp(e * 9.4, -9.4, 0, e * 13, -13, 0, 1.2, 1.2, ln); El(e * 14, -14, 0, 1.9, 1.9, 1.8, g0); } var sh = new[] { -9.6, 10, 0, 11.8, 9.6, 10, 9.6, 0, 6.6, -7.8, 0, -13, -6.6, -7.8, -9.6, 0 }; Po(sh, 3, A0, 1.2); Pa(-9.6, -13, 9.6, 12, (x1, y1, z1) => In(sh, x1, y1) && Abs(z1) > 1.1 && x1 * (y1 - 0.6) > 0 ? wh : 0); Po(sh, 3, A0, 99, 1.5, g0); Fl(new double[] { 0, 11, 0, -12 }, 0.6, 3.5, g0); Fl(new[] { -9, 0.6, 9, 0.6 }, 0.6, 3.5, g0); Cy(0, 0.6, 2.6, 4.4, g1); break;
                case 19: Acc(0x7b4fb0); La(0, new[] { -14.8, 3.4, -14.2, 6.8, -11.4, 9.8, -7.4, 10.8, -3, 9.8, 0.6, 6.2, 3, 3.2, 9, 2.9, 9.1, 4.2, 11, 4.2 }, wh, (h, t, q) => h < -4 + 0.7 * Sin(t * 3) ? A0 : h > 9 ? s1 : K(0xcfe4e6)); foreach (var q in Tri(-4.4, -8, 1.3, 2.4, -10.4, 1.6, 5.4, -6.6, 1.1, -1, -6, 0.9, 0.6, -13, 0.9, -6.6, -11, 0.8)) Pd(q[0], q[1], q[2], A1); foreach (var q in Tri(0.6, -1.6, 1.0, -1.4, 1.6, 0.8)) Pd(q[0], q[1], q[2], A0); Pa(-9, -7, -5, 0, (x1, y1, z1) => Abs(Sqrt(Sq(x1) + Sq(y1 + 7)) - 8.2) < 0.7 && x1 < -5 && y1 > -5 ? wh : 0); La(0, new[] { 11, 2.8, 15.2, 3.4 }, K(0xb98a55)); break;
                case 20: Acc(0xf0cf62); H(-15, -14, 13, 14, 3.2, (x1, y1) => { double d = Min(14 - Sqrt(Sq(x1 + 1) + y1 * y1), Sqrt(Sq(x1 - 5.4) + Sq(y1 - 2.6)) - 11); return d < 0 ? -1 : 3.2 * Sqrt(1 - Sq(1 - Min(1, d / 3.4))); }, A0); Fl(Cu(new[] { -12.4, 1.6, -10.6, 0.2, -8.4, 1.4 }, false), 0.5, 3.6, A2); Fl(Cu(new[] { -8.6, -6.6, -6, -7.8, -3.8, -7 }, false), 0.5, 3.6, A2); Pd(-11.4, -3.6, 1.4, K(0xe9a14c)); Cp(2.0, 13, 0, 2.6, 6.6, 0, 0.5, 0.5, iron); Po(St(2.8, 1.6, 6.2, 2.7, 5), 2.2, g1, 2.4); break;
                case 21: Acc(0xa8332e); La(0, new[] { -11.6, 11.4, -10.8, 14.4, -9.2, 15, -8.6, 13.8, -8.4, 8.6, 0, 8.2, 9.4, 9.6, 11, 9.2 }, bk, (h, t, q) => h > -8.4 && h < -3.8 ? A0 : h > 10 ? K(0x45444c) : h < -8.4 && q > 13 ? K(0x45444c) : bk); Bl(-2.4, -8.6, 0, 2.4, -3.4, 9.4, g0); Bl(-1.2, -7.4, 0, 1.2, -4.6, 9.8, A2); break;
                case 22: La(0, new[] { -14.4, 9, -7, 11, 0, 11.6, 7, 11, 14.4, 9 }, w0, (h, t, q) => { double v = Abs(h); return v > 13.6 && q < 7.8 ? w2 : v > 11 && v < 12.8 || v > 4.6 && v < 6.4 ? K(0x4a4e57) : Frac(t / (2 * PI) * 16 + 0.25) < 0.5 ? w0 : w1; }); Cp(0, -7.6, 10, 0, -7.6, 14, 1.2, 1.2, g0); Bl(-0.7, -7.6, 12.4, 0.7, -4.8, 13.6, g0); Bl(-2, -5.4, 12.2, 2, -4.4, 13.8, g1); Cp(0, -7.6, 13.6, 0, -10, 13.8, 1.0, 1.0, g0); Pd(0, 1.4, 1.5, w2); break;
                case 23: Acc(0xdba83c); foreach (int e in new[] { -1, 1 }) { Cy(e * 7.8, 0, 5.6, 0.5, K(0xbfe0e6)); To(e * 7.8, 0, 6, 1.3, A0); Pa(e * 7.8 - 5, -5, e * 7.8 + 5, 5, (x1, y1, z1) => Sqrt(Sq(x1 - e * 7.8) + y1 * y1) < 4.6 && Frac((x1 - y1) / 6 + 0.1) < 0.2 ? wh : 0); Tu(new[] { e * 13.4, 2, e * 15.2, 3, e * 16, 1.4 }, 1.1, 0.9, A0); } Tu(new[] { -2.8, 2.4, 0, 4, 2.8, 2.4 }, 1.1, 1.1, A0); break;
                case 24: Acc(0xdba83c); Cy(0, -3.6, 12, 2.4, A0); Rg(0, -3.6, 10.2, 12.2, 3.2, A1); Cy(0, -3.6, 10.2, 2.7, wh); for (int i = 0; i < 12; i++) { double t = i * PI / 6; Cy(Sin(t) * 8.4, -3.6 + Cos(t) * 8.4, i % 3 == 0 ? 1.0 : 0.6, 3.0, i % 3 == 0 ? bk : s2); } Fl(new[] { 0, -3.6, -4.4, -0.8 }, 0.8, 3.2, bk); Fl(new[] { 0, -3.6, 5.6, 0.2 }, 0.6, 3.2, bk); Cy(0, -3.6, 1.2, 3.6, A0); La(0, new[] { 8, 1.7, 9.4, 1.7, 9.6, 2.8, 11.6, 2.8 }, A1); To(0, 13.6, 2.6, 0.9, A0); break;
                case 25: Acc(0xf0c23a); Cp(0, -15.6, 0, 0, 4, 0, 1.1, 1.0, gn); Lf(0, -13, 11, 3.2, 40, gn, 1.0, gd); Lf(0, -10, 11, 3.2, 140, K(0x5f9d4e), 1.0, gd); for (int i = 0; i < 14; i++) Lf(0, 5, i % 2 == 0 ? 11.4 : 10.2, 2.5, i * 360.0 / 14 + 90, i % 2 == 0 ? A0 : A1, i % 2 == 0 ? 1.4 : 1.0); Po(St(0, 5, 5, 4.8, 12), 2.8, K(0x6b4426), 2.4); Pa(-5, 0, 5, 10, (x1, y1, z1) => Sq(x1) + Sq(y1 - 5) < 20 && (I(Floor(x1 / 1.3)) + I(Floor(y1 / 1.3)) & 1) == 0 && Sq(x1) + Sq(y1 - 5) > 5 ? K(0x8a5c34) : 0); break;
                case 26: Acc(0x6a3f86); Tu(new[] { 0, 4, 0, 11, -3.4, 15.4 }, 1.1, 1.3, w2); for (int r = 0; r < 5; r++) for (int i = 0; i < 5 - r; i++) El((i - (4 - r) / 2.0) * 5, 4 - r * 4.3, 0, 3.0, 3.0, 3.0, (i + r) % 3 == 0 ? A2 : (i * 2 + r) % 3 == 1 ? A1 : A0); for (int r = 0; r < 4; r++) for (int i = 0; i < 4 - r; i++) El((i - (3 - r) / 2.0) * 5, 2.4 - r * 4.3, 2.8, 2.8, 2.8, 2.8, (i + r * 2) % 3 == 0 ? A1 : A0); Po(Turn(1, 8, 0, 0, -1, 4, -4.4, 6, -1, 11, -1.6, 10, 2.6, 13, 5.4, 7.6, 5.4, 5.4, 8.6, 2, 4.4, -0.4, 3), 1.2, gn); Fl(new[] { 1, 8.4, 11, 12 }, 0.35, 1.5, gd); Tu(new[] { -1, 10, -5, 9.6, -7.4, 12, -5.6, 14, -4, 12.4 }, 0.5, 0.5, gn); break;
                case 27: Acc(0xc23a30); La(0, new[] { -13, 2.6, -12.4, 5.4, -9, 9.4, -3, 12.4, 2, 12.6, 6, 10.4, 8.4, 6.8, 8.9, 3.6 }, A0, (h, t, q) => h > 6.4 && q < 4 ? K(0x8aa03e) : A0); Pa(-9, -2, -4, 7, (x1, y1, z1) => Sq((x1 + 6.4) / 1.9) + Sq((y1 - 2.4) / 3.4) < 1 ? A1 : 0); Pd(-6.6, -3, 0.9, A1); Cp(0, 7, 0, 1.8, 14, 0, 1.0, 1.0, w2); Lf(1.2, 10.4, 10.4, 3, 18, gn, 1.1, gd); break;
                case 28: Po(new[] { -14.8, -10, 14.8, -10, 14.8, 0, -14.8, 0 }, 4.2, K(0xf0c14a)); Po(new[] { -14.8, -0.2, 14.8, -0.2, 7.4, 8.8 }, 4.2, K(0xf8dc84)); Pa(12.8, -10, 15, 0, (x1, y1, z1) => K(0xcf8a30)); foreach (var q in Tri(-8.4, -5, 2.4, -1.6, -2.8, 1.4, 4.4, -6.4, 2.5, 9.6, -2.6, 1.3, -1, -8, 0.9, -12.4, -2.4, 0.9, 6, 3, 1.3)) Pd(q[0], q[1], q[2], K(0xcd972c)); { byte gy = K(0x8b8a92); El(-2, 6.4, 0, 4, 2.7, 2.6, gy); El(-6.6, 6.2, 0, 2.4, 2, 1.9, gy); Cy(-5.4, 8.6, 1.4, 0.8, K(0xdc9aa0)); Pd(-7.4, 6.8, 0.55, bk); El(-9, 5.8, 0, 0.7, 0.7, 0.7, K(0xdc9aa0)); Tu(new[] { 1.6, 5.8, 5, 8.4, 8.4, 10.4, 10.6, 9.4 }, 0.6, 0.5, K(0xdc9aa0)); } break;
                case 29: Acc(0x3f66a4); La(0, new[] { -11.4, 5.6, -10.2, 5.6, -10, 7.4, -5, 10.8, 0, 10.6, 4.6, 7, 5.4, 5.4 }, wh, (h, t, q) => h < -10.2 ? g0 : h > 3.4 || h < -8.4 && h > -9.2 ? A0 : wh); La(0, new[] { 5.2, 5.8, 6.6, 5.4, 9, 2.4, 9.6, 1.3, 10.4, 2, 12, 1.8, 12.8, 0.9 }, wh, (h, t, q) => h < 6 ? A0 : h > 9.2 ? g0 : wh); Tu(new[] { 8, -5, 12.6, -2.8, 13.4, 2.4, 16, 5.8 }, 2.4, 1.2, wh); Cp(15.4, 5, 0, 16.2, 6, 0, 1.3, 1.3, A0); To(-9.8, -1.2, 5.6, 1.3, A0, 62, 298); Pa(-7, -8, 7, 3.4, (x1, y1, z1) => { double q = Sqrt(Sq(x1) + Sq(y1 + 2.6)), t = Atan2(y1 + 2.6, x1); return q < 1.2 ? g0 : q < 2.7 + 1.3 * Cos(t * 5) ? A0 : 0; }); foreach (int e in new[] { -1, 1 }) Pa(-9, -6, 9, 2, (x1, y1, z1) => Sq((e * x1 - 6) / 1.9) + Sq((y1 + 3.6 - (e * x1 - 6) * 0.5) / 0.9) < 1 ? gn : 0); break;
                case 30: Acc(0x8a4a32); La(0, new[] { -13, 6, -12, 13.4, -10.8, 15, -10, 15, -9.9, 6 }, wh, (h, t, q) => q > 14 ? A0 : wh); La(-1, new[] { -10, 4.6, -9, 5.2, -7, 8.2, -1, 10, 4.6, 10.6 }, wh, (h, t, q) => h > 3.6 && q > 9 ? A0 : h > 3.6 ? K(0x5a3521) : h > -5.4 && h < -4.4 ? A0 : wh); To(9.6, -1.6, 4.4, 1.3, wh, -110, 110); Pa(-5, -4, 3, 3, (x1, y1, z1) => { double p = x1 + 1, v = y1 + 0.6; return Sq(p / 2.4) + Sq(v / 3) < 1 && Abs(p - 0.5 * Sin(v * 1.2)) > 0.4 ? K(0x6d4028) : 0; }); foreach (double q in new[] { -4.4, 1.6 }) Tu(new[] { q, 4, q - 1.8, 7.4, q + 1.6, 10.6, q - 0.4, 15 }, 1.1, 0.7, K(0xdfe3e4)); break;
                case 31: La(0, new[] { -14.8, 6.8, -13.4, 6.8, -12.6, 2.8, -11, 1.6, 8, 1.3, 8.2, 2.2, 10.6, 2.2, 11, 1, 13, 1.4, 14.4, 0.8 }, g0); Tu(new[] { -12, 8, -6, 9.8, 0, 9.2, 6, 9.8, 12, 8 }, 1.1, 1.1, g0); foreach (int e in new[] { -1, 1 }) { foreach (int f in new[] { -1, 1 }) Cp(e * 11.6, 8, 0, e * 11.6 + f * 4.4, -3.4, 0, 0.35, 0.35, g2); La(e * 11.6, new[] { -6.8, 1.6, -5.6, 3.8, -4.2, 4.9, -3, 5 }, g0); } La(-11.6, new[] { -3.2, 2.9, -0.8, 2.9 }, g1); La(-10.8, new[] { -1, 2.4, 0.8, 2.4 }, g0); La(11.6, new[] { -3.2, 2.4, -0.4, 2.1, 0, 0.9, 1.2, 0.9 }, K(0x4a4e57)); break;
                case 32: { Cp(-10, -14.6, 0, 7.6, 11.4, 0, 1.3, 1.2, w0); Po(Turn(6.2, 9.4, 55.9, -3, -2, 3, -2, 3, 2, 5.6, 8.4, 1, 9.4, -4.6, 8.4, -2.6, 2), 1.6, s2); Po(Turn(6.2, 9.4, 55.9, 5.0, 6.8, 5.6, 8.4, 1, 9.4, -4.6, 8.4, -4.2, 6.8), 1.2, s1); var p = new List<double> { 4, 3, 29, 1.4, 29.6, -1.0 }; for (double q = 28; q > 5; q -= 2.4) { p.Add(q); p.Add(-1.4 - (29 - q) * 0.075 - 0.9); p.Add(q - 1.2); p.Add(-1.4 - (29 - q) * 0.075 + 0.3); } p.Add(4); p.Add(-3); Po(Turn(9.4, -11.2, 133, p.ToArray()), 1.0, st); var hd = Turn(9.4, -11.2, 133, -4, -3, 1, -4, 6, -3.4, 6.4, 3.4, -3, 3.6); Po(hd, 1.9, w1); Pa(-16, -16, 16, 0, (x1, y1, z1) => { double dx = x1 - 9.6, dy = y1 + 11; return Sq(dx) + Sq(dy) < 2.4 ? -1 : 0; }); break; }
                case 33: Acc(0xb5653c); La(0, new[] { -14.6, 5.2, -13.4, 5.6, -12.6, 4.8, -9, 8.4, -3, 10.8, 2, 9.4, 6, 5.2, 8, 3.8, 10.6, 3.6, 11.4, 5.2, 13, 5.6 }, A0, (h, t, q) => h > 11.4 || h < -12.8 || Abs(h + 7) < 0.6 || Abs(h - 2.6) < 0.6 ? A2 : h > -6.4 && h < 2 && Abs(Abs(Frac(t / (2 * PI) * 9) - 0.5) * 14 - h - 5.2) < 1.1 ? cr : A0); Tu(new[] { 3.6, 11.6, 9.6, 11.4, 12, 6, 8.8, 0.4 }, 1.4, 1.4, A0); Po(new[] { -3, 13, -7.6, 14.4, -4.4, 10.6 }, 2.2, A2); break;
                case 34: Acc(0x4a5668); Cp(0, -12.6, 0, 0, 8.4, 0, 1.7, 1.4, A0); To(0, 11.8, 3, 1.1, A0); Cp(-7.6, 6.2, 0, 7.6, 6.2, 0, 1.4, 1.4, w0); foreach (int e in new[] { -1, 1 }) { El(e * 8, 6.2, 0, 2, 2, 2, w1); var fl = new[] { -15.4, -6.4, -11.8, 0.2, -7.4, -6.8, -11, -6.2 }; Po(e < 0 ? fl : Mx(fl), 1.6, A1); } Tu(new[] { -11.8, -4.4, -9, -10.4, 0, -13.8, 9, -10.4, 11.8, -4.4 }, 1.6, 1.6, A0); Tu(new[] { 1.4, 9.6, 3, 5, -3, 0.4, 3, -4.4, -2.4, -9 }, 0.9, 0.9, cr, 1.6); Tu(new[] { -2.4, -9, -6, -12, -5, -15.4 }, 0.9, 0.9, cr, 0.4); break;
                case 35: Acc(0x8a5836); Po(new[] { 4.6, 12.6, 9.4, 8.4, 12.8, -1, 13.8, -14, 9, -14, 8, -2, 4.6, 6 }, 3.2, A2, 1.6); Po(Cu(new[] { 0.6, 12.4, -4.2, 8.4, -9.8, -0.6, -12.6, -4.6, -11.8, -8, -8.2, -8.2, -4, -5, -0.8, -4.6, -2.4, -9, -3.4, -14, 10.6, -14, 10, -4, 8, 5, 5.4, 11.4 }, true, 4), 4.6, A0, 3.6); Po(new[] { 0.6, 11.4, 2.4, 16.4, 4.8, 11 }, 3.0, A0); Po(new[] { 1.4, 13.4, -4, 9.6, -2.6, 6.6, 1.4, 9.4 }, 4.9, A2); Pd(-3.4, 4.6, 1.2, wh); Pd(-3.5, 4.5, 0.8, bk); Pd(-10.8, -4.6, 0.8, bk); Pa(-12.6, -7.4, -8.6, -6, (x1, y1, z1) => Abs(y1 + 6.8 - (x1 + 12) * 0.1) < 0.45 ? A2 : 0); foreach (var q in new[] { new[] { -7.8, 2.8, -4.4, -5.2 }, new[] { 1.4, 11, -0.4, -4.4 }, new[] { -6.2, -1.2, 0.8, 4.4 } }) Pa(-10, -8, 8, 13, (x1, y1, z1) => Near(q, x1, y1, false) < Max(0.7, 0.6 / s) ? rd : 0); Cy(-6.2, -1.2, 1.2, 4.6, g0); break;
                case 36: Acc(0x5a3f86); P(-15.6, -13, 15.6, -7, 9, (x1, y1, z1) => Sq(x1 / 15.6) + Sq(z1 / 8.6) + Sq((y1 + 10.4 - Abs(x1) * 0.06) / 2) < 1 ? A0 : 0); Tu(new[] { 0, -9.6, 0.4, -3, 1.6, 4, 5, 10, 10.6, 13, 13.6, 10.4 }, 7.4, 0.7, A0); P(-9, -19, 9, -11.8, 9, (x1, y1, z1) => y1 < -12.2 ? -1 : 0); Pa(-8, -9, 9, -4, (x1, y1, z1) => y1 > -8.8 && y1 < -5.2 ? g0 : 0); Bl(-2, -9.2, 0, 2.4, -4.8, 7.6, A2); Bl(-0.8, -8, 0, 1.2, -6, 7.9, g1); foreach (var q in Tri(-2, 0.6, 2.2, 3.6, 5, 1.8, 3.4, -2, 1.5)) { var sp = St(q[0], q[1], q[2], q[2] * 0.45, 5); Pa(q[0] - 3, q[1] - 3, q[0] + 3, q[1] + 3, (x1, y1, z1) => In(sp, x1, y1) || Sq(x1 - q[0]) + Sq(y1 - q[1]) < 0.4 / s ? g1 : 0); } break;
                case 37: Acc(0xdba83c); foreach (int e in new[] { -1, 1 }) { var p = new[] { -3, -11, -9, -7, -11, 0, -7.4, 6.4, -9, 12.4, -12.6, 14.4, -14, 11.8 }; Tu(e < 0 ? p : Mx(p), 1.8, 0.9, A0); } for (int i = -2; i <= 2; i++) Cp(i * 2.3, -8.6, 0, i * 2.3, 9.4, 0, 0.3, 0.3, wh); Cp(-9, 9.4, 0, 9, 9.4, 0, 1.2, 1.2, A1); Po(Cu(new[] { -7, -9.4, -3, -7.4, 0, -6.6, 3, -7.4, 7, -9.4, 5.4, -13.6, 0, -15.4, -5.4, -13.6 }), 2.8, A2, 2); Cy(0, -11, 1.8, 3.2, A1); break;
                case 38: Acc(0xa8713f); foreach (int e in new[] { -1, 1 }) { El(e * 5.8, 12, 0, 3, 3, 2, A0); El(e * 5.8, 12, 1.2, 1.7, 1.7, 1.2, A1); Cp(e * 6, -2.6, 0, e * 11, -7.4, 1.4, 2.8, 2.6, A0); Cp(e * 3.6, -11.4, 1, e * 7.6, -13, 3.6, 3.2, 3.0, A0); El(e * 8, -13, 5.8, 1.9, 1.9, 1.4, A1); } El(0, -6, 0, 7.6, 7.8, 6.2, A0); El(0, -6.2, 1.8, 5, 5.4, 5.4, A1); El(0, 6.6, 0, 7.2, 6.4, 6, A0); El(0, 4.6, 4, 3.2, 2.5, 2.8, A1); El(0, 5.8, 6.4, 1.3, 1.0, 1.0, bk); foreach (int e in new[] { -1, 1 }) { El(e * 2.8, 8, 5.2, 1.0, 1.1, 1.0, bk); Po(new[] { 0, 0.4, e * 5, 3.2, e * 5, -2.4 }, 6.4, rd); } Cy(0, 0.4, 1.4, 7, K(0xd8524a)); break;
                case 39: Acc(0xd8504a); Po(Cu(new[] { -14.4, 0.4, -12, 8.4, -3, 12, 7, 10.8, 13.8, 4.6, 13.8, -4.2, 8, -7.4, 3.8, -5.4, 1.4, -8.8, -4, -12, -11.4, -8.4 }), 1.4, w1, 0, 0.5, w0); P(5.4, -3.6, 9.8, 1, 9, (x1, y1, z1) => Sq((x1 - 7.6) / 2.1) + Sq((y1 + 1.4) / 2.1) < 1 ? -1 : 0); { int k = 0; foreach (int c in new[] { 0xc23a30, 0xe8862c, 0xf0cc48, 0x4f9a48, 0x3f6fb8, 0x7a4a9c, 0xf2eee4 }) { double t = (205 - k * 31) * PI / 180; El(Cos(t) * 9.4 - 0.6, Sin(t) * 7.6 + 0.4, 1.2, 2.0, 1.8, 1.8, K(c)); k++; } } Cp(-9, -14.6, 2.4, 7.4, 8.4, 2.4, 0.7, 0.9, w2); Cp(7.4, 8.4, 2.4, 8.8, 10.4, 2.4, 1.1, 1.1, s1); Cp(8.8, 10.4, 2.4, 12.4, 15.4, 2.4, 1.4, 0.6, A0); break;
                case 40: Tu(new[] { -7.4, 15, -3, 13.4, 1.6, 9.4, 4.4, 3, 4.4, -3, 1.6, -9.4, -3, -13.4, -7.4, -15 }, 0, 0, w0, 0, t => 0.8 + 0.8 * Sin(t * PI)); Cp(4.6, -2.6, 0, 4.6, 2.6, 0, 1.8, 1.8, ln); Cp(-7, 14.6, 0, -7, -14.6, 0, 0.35, 0.35, cr); Cp(-13, 0, 0, 13, 0, 0, 0.8, 0.8, w1); Po(new[] { 11.6, -2.8, 16.6, 0, 11.6, 2.8, 12.8, 0 }, 1.1, st); foreach (int e in new[] { -1, 1 }) Po(new[] { -15.8, e * 3.0, -13.4, 0, -8, 0, -10.4, e * 3.0 }, 0.8, rd); break;
                case 41: Acc(0x55bfd6); foreach (int e in new[] { -1, 1 }) { double[] T(params double[] p) => e < 0 ? p : Mx(p); double hx = -9.6 * -e; Cp(e * 9.6, -14.6, 0, -e * 8, 10.6, 0, 1.3, 1.2, w0); Tu(T(16.2, 2.2, 13.2, 7.6, 8.2, 11, 2, 14.6, -4.6, 15.2), 0, 0, e < 0 ? st : s1, 0, t => 0.6 + 1.5 * Sin(t * PI)); } var gm = new[] { -6, 1.4, -3.2, 5.6, 3.2, 5.6, 6, 1.4, 0, -7 }; Po(gm, 3.6, A0, 4); Pa(-6, -7, 6, 6, (x1, y1, z1) => !In(gm, x1, y1) || Abs(z1) < 1.4 ? 0 : y1 > 1.4 ? Abs(x1) < 2.2 ? wh : A1 : Abs(x1) < (y1 + 7) * 0.28 ? A1 : x1 > 0 ? A2 : A0); break;
                case 42: Acc(0xd8433f); Cp(0, -4, 0, 0, -15.6, 0, 1.1, 1.1, cr); H(-10.6, -5.6, 10.6, 15.6, 2.6, (x1, y1) => { double q = Sqrt(Sq(x1) + Sq(y1 - 5)); return q > 10.6 ? -1 : 2.6 * Sqrt(1 - Sq(1 - Min(1, (10.6 - q) / 2.6))); }, wh); Pa(-11, -6, 11, 16, (x1, y1, z1) => { double q = Sqrt(Sq(x1) + Sq(y1 - 5)), t = Atan2(y1 - 5, x1) / (2 * PI); return y1 < -5.6 ? 0 : Frac(q / 7 + t * 2) < 0.5 ? A0 : 0; }); foreach (int e in new[] { -1, 1 }) Po(new[] { 0, -6.6, e * 5.6, -3.8, e * 5.6, -9.6 }, 1.6, K(0x4f86c0)); Cy(0, -6.6, 1.5, 2.4, K(0x76a6d6)); break;
                case 43: Acc(0x4f9a52); for (int k = 0; k < 2; k++) { for (int i = 0; i < 60; i++) { double t = i / 60.0, v = (i + 1) / 60.0, f = t * 3.2 * PI + 0.4; if (Cos(f) > 0 == (k == 0)) continue; double X(double q) => (5.4 - q * 1.2) * Sin(q * 3.2 * PI + 0.4); double Y(double q) => -13 + q * 23.4; Cp(X(t), Y(t), k * 1.6, X(v), Y(v), k * 1.6, 0.8 + 1.2 * Min(1, t * 4), 0.8 + 1.2 * Min(1, v * 4), i % 6 < 2 ? A1 : A0); } if (k == 0) { Cp(0, -15.6, 0, 0, 13, 0, 1.4, 1.5, w0); El(0, 14, 0, 2.4, 2.4, 2.4, g0); } } { double x1 = 4.2 * Sin(3.2 * PI + 0.4), y1 = 10.4; Cp(x1, y1, 1.4, x1 - 4.4, y1 + 1.8, 1.4, 2.4, 1.7, A0); Pd(x1 - 2, y1 + 2.0, 0.8, g1); Cp(x1 - 5.6, y1 + 1.6, 1.4, x1 - 9.4, y1 + 2.4, 1.4, 0.4, 0.4, rd); } break;
                case 44: Acc(0xb8352f); { var pr = Smooth(new[] { 0.6, 15.4, 4, 13.8, 8, 10.4, 11, 6, 13, 1.2 }); P(-15.4, -1.4, 15.4, 13, 15.4, (x1, y1, z1) => { double q = Sqrt(x1 * x1 + z1 * z1), t = Atan2(z1, x1) / (2 * PI) * 8, sc = 1.8 * (1 - Abs(Frac(t) * 2 - 1)) - 1.4; double yy = Max(y1, 0.61); if (y1 < 0.6 && (y1 < sc || q < 13.6)) return 0; double R = Radius(pr, yy); if (q > R || y1 >= 0.6 && q < Radius(pr, Min(13, yy + Max(1.7, 1.6 / s)))) return 0; return (I(Floor(t)) & 1) == 0 ? A0 : wh; }); } Cp(0, -9, 0, 0, 13, 0, 0.9, 0.9, w2); La(0, new[] { 12.6, 1.6, 13.6, 1.2, 16, 0.7 }, g0); Tu(new[] { 0, -9, 0, -13, 2.2, -15.2, 4.8, -14, 5.2, -11.4 }, 1.3, 1.3, w0); break;
                case 45: Acc(0xb8352f); To(1.6, 1.6, 7.8, 1.5, g0); Cp(1.6, -6.2, 0, -8, -6.2, 0, 1.5, 2.6, g0); Cp(-8, -6.2, 0, -13.6, -6.2, 0, 2.6, 5.2, g0, true); Bl(-14.4, -11.4, 0, -13.2, -1, 5.2, g1); Cp(1.6, 9.4, 0, 12, 9.4, 0, 1.3, 1.1, g0); Cp(12, 9.4, 0, 14.6, 9.4, 0, 1.2, 2.0, g1); Tu(new[] { -5.4, 5.4, -9, 9.6, -3, 14.4, 5, 14, 9.6, 9.4 }, 0.8, 0.8, A0); Tu(new[] { 6.6, -3.8, 9, -8, 8.4, -11 }, 0.8, 0.8, A0); Po(new[] { 7, -10.6, 9.8, -10.6, 10.8, -15.6, 6, -15.6 }, 1.6, A1); break;
                case 46: Acc(0xa8322d); El(0, -1, 0, 9.4, 9.2, 8.8, A0); P(-13.4, -11, 13.4, 14, 13.4, (x1, y1, z1) => { double q = Sqrt(x1 * x1 + z1 * z1), R = 10.6 + (y1 + 9) * 0.09, t = Atan2(z1, x1) / (2 * PI) * 8, pk = 1 - Abs(Frac(t + 0.5 - 0.0) * 2 - 1); if (y1 < -10.6) return 0; double top = -1.6 + 10 * pk; if (y1 > top || q > R + (y1 < -6 ? 1 : 0) || q < R - 1.9) return 0; if (y1 < -7.6) return (I(Floor(t * 2.0)) + 0 & 1) == 0 && y1 > -9.8 && y1 < -8.6 ? bk : wh; if (y1 < -2.4 && y1 > -6.4) { double f = Abs(Frac(t + 0.5) - 0.5); return f < 0.16 && Abs(y1 + 4.4) < 1.5 ? (I(Floor(t + 0.5)) & 1) == 0 ? K(0x3f78c4) : K(0x4aa05a) : g0; } return y1 > top - 1.2 ? g1 : g0; }); for (int i = 0; i < 8; i++) { double t = (i + 0.0) * PI / 4; double r = 12.2; if (Sin(t) < -0.01) continue; El(Cos(t) * r, 8.2, Abs(Sin(t)) * r, 1.8, 1.8, 1.8, g1); } break;
                case 47: Acc(0xa8322d); foreach (int e in new[] { -1, 1 }) { Cp(e * 12.4, -13.4, 0, -e * 12.4, -4.6, 0, 1.5, 1.5, cr); foreach (int f in new[] { -1, 1 }) { double bx = f * 13.2, by = (f == e ? -13.8 : -4.2); El(bx, by + 1.4, 0, 1.9, 1.7, 1.7, cr); El(bx, by - 1.4, 0, 1.9, 1.7, 1.7, cr); } } Po(new[] { -5.8, 1, 5.8, 1, 5.2, -7.6, 3.4, -9.4, -3.4, -9.4, -5.2, -7.6 }, 5, wh, 1.4); El(0, 5, 0, 10, 9, 7.6, wh); foreach (int e in new[] { -1, 1 }) Pa(e * 4.2 - 3, -1, e * 4.2 + 3, 6, (x1, y1, z1) => Sq((x1 - e * 4.2) / 2.8) + Sq((y1 - 2.4) / 2.9) < 1 ? bk : 0); Pa(-1.8, -3.6, 1.8, 0, (x1, y1, z1) => Abs(x1) < (0 - y1) * 0.5 ? bk : 0); Pa(-5.4, -9.4, 5.4, -4.6, (x1, y1, z1) => Abs(y1 + 6.8) < 0.5 || Frac(x1 / 2.4 + 0.5) < 0.22 ? K(0x8c8474) : 0); Pa(-10, 7, 10, 14.4, (x1, y1, z1) => y1 > 8 + x1 * 0.08 ? y1 < 9.4 + x1 * 0.08 ? A2 : Sq(Frac(x1 / 4.4 + 0.5) - 0.5) + Sq(Frac(y1 / 4 + 0.3) - 0.5) < 0.03 ? wh : A0 : 0); El(9.6, 7.6, 0, 1.8, 1.8, 2, A0); Po(new[] { 9.6, 8, 15.2, 6.6, 13.4, 3.8, 10.6, 5.6, 11.6, 1.6, 9, 1.8, 9, 6 }, 1.0, A2); break;
                default: Bl(-13.4, -12, 0, 13.4, 0, 7, w0); P(-13.8, 0, 13.8, 9, 7.6, (x1, y1, z1) => Sq(z1 / 7.4) + Sq(y1 / 8.6) <= 1 ? w1 : 0); Pa(-14, -12, 14, 9, (x1, y1, z1) => Abs(Abs(x1) - 9) < 1.3 || Abs(x1) > 12.4 ? K(0x4a4e57) : y1 < 0 && Frac((y1 + 12) / 4) < 0.16 ? w2 : 0); Bl(-14, -0.9, 0, 14, 0.9, 7.4, K(0x4a4e57)); Bl(-14, -13.6, 0, 14, -11.4, 7.4, w2); Bl(-2.6, -4.4, 0, 2.6, 2.4, 8.4, g0); Bl(-0.7, -2.8, 0, 0.7, -0.2, 8.8, bk); break;
            }
        }

        // ---- the board ----
        void Plain(double[] o, double t, bool cloth)
        {
            Ends(o, out double x0, out double y0, out double x1, out double y1); double rim = Max(1.5 * u, 1); int h = Max(1, I(t * u / 2)); double[] q = new double[o.Length]; for (int i = 0; i < o.Length; i++) q[i] = o[i] * u; bool flat = bracket == 7; mode = 0; face = 0;
            for (int i = (int)Floor(x0 * u); i < x1 * u; i++) for (int j = (int)Floor(y0 * u); j < y1 * u; j++) { double x = i + 0.5, y = j + 0.5; if (!In(q, x, y)) continue; double d = Near(q, x, y, true); if (cloth) { byte c = d < rim ? gold : Frac(x / u / 6 + 100) < 0.2 ? gr2 : gr0; for (int k = -1; k < (flat ? 0 : 1); k++) Put(i, j, k, c); if (y < y0 * u + 5.4 * u || d < rim) { } } else { byte c = d < rim ? gold : d < rim * 1.7 ? gr2 : Frac((y / u + 40) / 7) < 1.0 / Max(7, 7 * u) + 0.02 ? gr2 : (I(Floor((y / u + 40) / 7)) & 1) == 0 ? gr0 : gr1; int e = d < rim ? h + 1 : h; for (int k = -e; k < (flat ? 0 : e); k++) Put(i, j, k, c); } }
            if (cloth) { for (int i = (int)Floor(x0 * u); i < x1 * u; i++) for (int j = (int)Floor(y0 * u) - I(2 * u); j < 0; j++) if (g.Get(i, j, -1) == 0) { int k = 1; while (k <= Max(1, I(2 * u)) && g.Get(i, j + k, -1) == 0) k++; if (k <= Max(1, I(2 * u)) && (i & 1) == 0 && g.Get(i, j + k, -1) == gold) { Put(i, j, -1, gold); } } double w = x1 + 2; for (int z = 0; z < 1; z++) Rod(g, -w * u, (y1 + 0.4) * u, 0, w * u, (y1 + 0.4) * u, 0, 1.1 * u, 1.1 * u, wood, true); foreach (int e in new[] { -1, 1 }) Ball(g, e * w * u, (y1 + 0.4) * u, 0, 1.9 * u, 1.9 * u, 1.9 * u, gold); yb = Max(yb, I((y1 + 1.5) * u)); xa = Min(xa, I(-(w + 1.8) * u)); xb = Max(xb, I((w + 1.8) * u)); }
        }
        double[] Shape()
        {
            double[] Ell(double w, double h) { var o = new double[96]; for (int i = 0; i < 48; i++) { o[i * 2] = Cos(i * PI / 24) * w; o[i * 2 + 1] = Sin(i * PI / 24) * h; } return o; }
            switch (board) { case 1: return Ell(16, 16); case 2: return Ell(20, 15); case 3: return Cu(new[] { -14.4, 14, -14.4, 14, -7.4, 15.6, 0, 14.6, 7.4, 15.6, 14.4, 14, 14.4, 14, 14.8, 3, 12, -6.4, 6.4, -13, 0, -16.6, -6.4, -13, -12, -6.4, -14.8, 3 }, true, 4); case 4: return new double[] { -19, 11, -19, -11, -16.4, -11, -16.4, -13.6, 16.4, -13.6, 16.4, -11, 19, -11, 19, 11, 16.4, 11, 16.4, 13.6, -16.4, 13.6, -16.4, 11 }; case 5: { var o = new List<double> { -14.6, -15, 14.6, -15, 14.6, 1.4 }; for (int i = 1; i < 20; i++) { o.Add(Cos(i * PI / 20) * 14.6); o.Add(1.4 + Sin(i * PI / 20) * 14.6); } o.Add(-14.6); o.Add(1.4); return o.ToArray(); } case 6: return Cu(new[] { 0, 17, 4.4, 14.6, 10, 14.8, 14.6, 16.4, 18.6, 13, 17, 8, 18.4, 3, 19.6, -2, 16.4, -7, 17, -11.4, 12.4, -13.8, 6, -13, 0, -16.6, -6, -13, -12.4, -13.8, -17, -11.4, -16.4, -7, -19.6, -2, -18.4, 3, -17, 8, -18.6, 13, -14.6, 16.4, -10, 14.8, -4.4, 14.6 }, true, 4); default: return new double[] { -13.4, 16, 13.4, 16, 13.4, -16, 0, -9.6, -13.4, -16 }; }
        }

        // ---- iron, chains ----
        void Wire(Pen b, double[] p, double r0, double r1, byte c, bool smooth = true) { var q = smooth ? Cu(p, false) : p; int n = q.Length / 2; for (int i = 0; i + 1 < n; i++) { double t = i / Max(1, n - 1.0); Rod(b, q[i * 2] * u, q[i * 2 + 1] * u, 0, q[i * 2 + 2] * u, q[i * 2 + 3] * u, 0, Max(0.9, (r0 + (r1 - r0) * t) * u), Max(0.9, (r0 + (r1 - r0) * t) * u), c); } }
        static double[] Spiral(double x, double y, double r0, double r1, double a0, double a1) { int n = 22; var o = new double[n * 2 + 2]; for (int i = 0; i <= n; i++) { double t = i / (double)n, w = (a0 + (a1 - a0) * t) * PI / 180, r = r0 + (r1 - r0) * t; o[i * 2] = x + Cos(w) * r; o[i * 2 + 1] = y + Sin(w) * r; } return o; }
        void Chain(int x, int y0, int y1) { int t = Max(1, I(u * 0.55)); for (int y = y0; y < y1; y++) { int k = (y1 - y) / Max(2, 2 * t) % 2; if (k == 0) g.Box(x - t, y, -t, x + t, y + 1, 0, iron); else g.Box(x - t, y, -t, x, y + 1, t, iron1); } }
        void Lantern(Pen b, int x, int y) { int h = Max(1, I(0.9 * u)), w = Max(2, I(2.4 * u)), e = Max(1, I(0.8 * u)), t = Max(4, I(6 * u)); b.Box(x - h, y - 2 * h, -h, x + h, y + h, h, iron); b.Box(x - w - e, y - 3 * h, -w - e, x + w + e, y - 2 * h, w + e, iron); b.Box(x - w, y - 3 * h - t, -w, x + w, y - 3 * h, w, lamp); foreach (int i in new[] { -1, 1 }) foreach (int k in new[] { -1, 1 }) b.Box(i > 0 ? w - 1 + x : x - w, y - 3 * h - t, k > 0 ? w - 1 : -w, i > 0 ? x + w : x - w + 1, y - 3 * h, k > 0 ? w : 1 - w, iron); b.Box(x - w - e, y - 4 * h - t, -w - e, x + w + e, y - 3 * h - t, w + e, iron); }

        public GeneratedShape Build()
        {
            bool flat = bracket == 7; if (board == 0) Emblem(0, 0, u, 1, flat ? 1 : 0, 0);
            else if (board == 8) { mode = 0; double R = 15 * u, r = Max(1, 1.1 * u); g.Fill(-R - r, -R - r, -r, R + r, R + r, r, (x, y, z) => { double q = Sqrt(x * x + y * y); if (Abs(q - R) > r || Abs(z) > r) return 0; Put((int)Floor(x), (int)Floor(y), (int)Floor(z), iron); return 0; }); int bx0 = xa, bx1 = xb, by0 = ya, by1 = yb; Emblem(0, -1.4 * u, u * 0.72, 1, 0, 0); int top = yb; for (int y = I(R - r); y > 0; y--) if (g.Get(0, y, 0) == 0 && g.Get(-1, y, 0) == 0 && g.Get(0, y, -1) == 0) continue; else { if (y < R - r - 1) { Chain(0, y + 1, I(R)); break; } } if (flat) for (int i = bx0; i < bx1; i++) for (int j = by0; j < by1; j++) for (int k = 0; k < 14 * u; k++) if (g.Get(i, j, k) != 0) g.Set(i, j, k, 0); }
            else { bool cloth = board == 7; double t = cloth ? 1 : 2.6; Plain(Shape(), t, cloth); double k = board == 4 ? 0.70 : board == 1 ? 0.70 : board == 2 ? 0.72 : board == 5 ? 0.74 : 0.68, y = board == 3 ? 1.4 : board == 5 ? -0.4 : board == 7 ? 3 : board == 6 ? 0.6 : 0; int f = cloth ? 1 : Max(1, I(t * u / 2)); Emblem(0, y * u, u * k, cloth ? 0.3 : 0.62, 1, f); if (!flat) Emblem(0, y * u, u * k, cloth ? 0.3 : 0.62, 2, f); }
            Plate(flat); if (bracket < 7) Bracket(); Crumbs(g.S, 5, 1600, false); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        // the first filled place of the sign in a column near x, from above or from below
        bool Find(int side, double want, bool top, out int x, out int y)
        {
            for (int d = (int)(want); d >= 0; d--) { x = side * d; for (y = top ? yb : ya; top ? y >= ya + (yb - ya) * 0.45 : y < yb - (yb - ya) * 0.45; y += top ? -1 : 1) if (g.Get(x, y, 0) != 0 || g.Get(x, y, -1) != 0 || g.Get(x - 1, y, -1) != 0) return true; } x = y = 0; return false;
        }
        void Plate(bool flat)
        {
            string text = a.Text("text"); if (string.IsNullOrWhiteSpace(text)) return; var lines = Layout(text, Max(30, 40 * u), 4, out int k); if (lines.Count == 0) return; int w = 0, h = 0; foreach (var l in lines) { w = Max(w, l[0].Length * k); h += (l.Length + 2) * k; } h -= 2 * k; int e = Max(2, I(2 * u)), W = (w + 2 * e + 3) / 2, H = h + 2 * e, y1 = ya - Max(2, I(3 * u)), y0 = y1 - H, t = Max(1, I(1.1 * u)); byte ink = a["ground"] == 0 || a["ground"] == 6 ? g.C(0x3d2a1a) : gold; int[] hx = new int[2], hy = new int[2]; int n = 0; foreach (int q in new[] { -1, 1 }) if (Find(q, Min(W * 0.72, (xb - xa) * 0.36), false, out int fx, out int fy)) { hx[n] = fx; hy[n++] = fy; }
            for (int x = -W; x < W; x++) for (int y = y0; y < y1; y++) { bool rim = x < -W + 1 || x >= W - 1 || y < y0 + 1 || y >= y1 - 1; bool cut = (x == -W || x == W - 1) && (y == y0 || y == y1 - 1); if (!cut) g.Box(x, y, -t - (rim ? 1 : 0), x + 1, y + 1, flat ? 0 : t + (rim ? 1 : 0), rim ? gold : gr0); } int yy = y1 - e; foreach (var l in lines) { int lw = l[0].Length * k; for (int r = 0; r < l.Length; r++) for (int i = 0; i < l[r].Length; i++) if (l[r][i] == '#') { int px = lw / 2 - i * k; g.Box(px - k, yy - (r + 1) * k, -t, px, yy - r * k, -t + 1, ink); if (!flat) g.Box(-px, yy - (r + 1) * k, t - 1, -px + k, yy - r * k, t, ink); } yy -= (l.Length + 2) * k; } for (int i = 0; i < n; i++) if (flat) g.Box(hx[i] - 1, y1, -1, hx[i] + 1, hy[i], 0, iron); else Chain(hx[i], y1, hy[i]); xa = Min(xa, -W); xb = Max(xb, W); ya = y0;
        }
        void Bracket()
        {
            var hang = new List<int[]>(); int sy = yb; foreach (int q in new[] { -1, 1 }) if (Find(q, board == 7 ? (xb - xa) * 0.36 : (xb - xa) * 0.27, true, out int fx, out int fy)) { if (hang.Count == 0 || Abs(hang[0][0] - fx) > 2 * u + 2) hang.Add(new[] { fx, fy }); } int bar = yb + Max(4, I((bracket == 2 || bracket == 5 ? 7 : bracket == 3 ? 6 : 5) * u)); bool left = a["side"] == 0, lit = a.On("lamp"); int gap = Max(3, I((bracket == 2 || bracket == 5 ? 7 : 5) * u)), wall = left ? xb + gap : -xa + gap; double wx = wall / u, far = (left ? -xa : xb) / u, L = wx + far * 0.62; if (lit && bracket < 6) L = wx + far + 5; Pen b = left ? g.At(wall, bar, 0, 0, true) : g.At(-wall, bar, 0); double r = 1.0; int End(double v) => I(v * u);
            if (u < 0.8 && bracket <= 1) { int x = End(L), d = Min(x - 1, bracket == 0 ? 6 : 4); b.Box(0, -8, -1, 1, 4, 1, iron); b.Box(0, 0, 0, x + 1, 1, 1, iron); b.Box(x, 1, 0, x + 1, 2, 1, gold); if (bracket == 0) { for (int i = 1; i <= d; i++) { b.Box(i, i - d - 1, 0, i + 1, i - d + 1, 1, iron); } b.Box(1, 3, 0, 4, 4, 1, iron); b.Box(4, 1, 0, 5, 3, 1, iron1); } else for (int i = 1; i <= 6; i++) { int y = (int)Round(Sqrt(36 - i * i)); int y1 = (int)Round(Sqrt(36 - (i - 1) * (i - 1))); b.Box(i, -7 + 6 - y1, 0, i + 1, -7 + 7 - y, 1, iron); } }
            else if (bracket <= 1 || bracket == 3 || bracket == 4) { double p0 = bracket == 3 ? -12 : -6, p1 = bracket == 3 ? 5 : bracket == 4 ? 8 : 19; b.Box(0, End(p0), -End(2.4), Max(1, End(1.5)), End(p1), End(2.4), iron); foreach (double q in new[] { p0 + 2.2, p1 - 2.2 }) b.Box(0, End(q - 1), -1, Max(1, End(1.5)) + 1, Max(End(q - 1) + 1, End(q + 1)), 1, iron1); }
            if (u < 0.8 && bracket <= 1) { }
            else if (bracket == 0) { Wire(b, new[] { 0.6, 0, L, 0 }, r, r, iron, false); Wire(b, Spiral(L, 2.8, 2.8, 0.8, -90, 380), r, 0.8, iron); double w = Clamp(wx - 9, 9, 17), c = Max(wx + 1, w + 9); Wire(b, new[] { 0.8, w, w * 0.28, w * 0.94, w * 0.57, w * 0.68, w * 0.79, w * 0.34, w, 0.4 }, r, r, iron); double k = w * 0.31; Wire(b, Spiral(k + 1.8, k + 0.6, k, 1.1, 265, -260), r, 0.8, iron1); L = Max(L, c + 9); Wire(b, Spiral(c - 6, 4.2, 3.8, 1, -90, 300), 0.9, 0.7, iron1); Wire(b, Spiral(c + 6, 4.2, 3.8, 1, 270, -120), 0.9, 0.7, iron1); Wire(b, new[] { c, 0, c, 8 }, 1.2, 0.8, iron, false); Ball(b, c * u, 9 * u, 0, 1.8 * u, 1.8 * u, 1.8 * u, gold); foreach (int q in new[] { -1, 1 }) Wire(b, new[] { c, 3, c + q * 2.6, 6.4, c + q * 3.6, 8.8 }, 0.9, 0.6, iron); }
            else if (bracket == 1) { Wire(b, new[] { 0.6, 0, L, 0 }, r, r, iron, false); double R = Min(17, L * 0.8); var arc = new double[34]; for (int i = 0; i <= 16; i++) { double t = i / 16.0 * PI / 2; arc[i * 2] = 0.8 + Sin(t) * (R - 0.8); arc[i * 2 + 1] = Cos(t) * R; } Wire(b, arc, r, r, iron); foreach (var q in new[] { new[] { 0.39, 0.37, 0.31 }, new[] { 0.17, 0.79, 0.12 }, new[] { 0.81, 0.15, 0.11 } }) Wire(b, Spiral(R * q[0], R * q[1], R * q[2] - 0.6, R * q[2] - 0.6, 0, 360), 0.8, 0.8, iron1); Ball(b, L * u, 0, 0, 2 * u, 2 * u, 2 * u, gold); }
            else if (bracket == 2 || bracket == 5)
            {
                bool post = bracket == 5; double h = 2.2, back = post ? 0 : 0; if (post) { int low = ya - a["lift"] - bar, w = Max(2, End(2.6)); b.Box(-2 * w, low, -w, 0, End(9), w, wood); b.Box(-2 * w - 1, End(9), -w - 1, 1, End(10), w + 1, wood2); b.Box(-2 * w + 1, End(10), -w + 1, -1, End(11.6), w - 1, wood1); b.Box(-2 * w - End(2), low, -w - End(2), End(2), low + End(4), w + End(2), g.C(0x9b968a)); b.Box(-2 * w - End(1), low + End(4), -w - End(1), End(1), low + End(6), w + End(1), g.C(0xb0aa9d)); b.Box(-2 * w - 1, End(-22), -w - 1, 1, End(-20), w + 1, iron); } else b.Box(0, End(-16), -End(2.6), End(3), End(6), End(2.6), wood2);
                b.Box(post ? -1 : 0, -End(h), -End(2), End(L), End(h), End(2), wood); b.Box(End(L), -End(h) + End(1.4), -End(2), End(L + 1.6), End(h), End(2), wood); double x0 = post ? 0 : 2.4; b.Fill(x0 * u, -16 * u, -1.6 * u, 16 * u, 0, 1.6 * u, (x, y, z) => { double px = x / u - x0, py = -y / u; return px + py > 9.4 && px + py < 12.6 && Abs(z) < Max(1, 1.6 * u) ? wood1 : 0; }); foreach (var q in hang) { int hx = left ? wall - q[0] : wall + q[0]; b.Box(hx - End(1.4), -End(h) - 1, -End(2) - 1, hx + End(1.4), End(h) + 1, End(2) + 1, iron); } b.Box(End(L - 2), -End(h) - 1, -End(2) - 1, End(L - 0.6), End(h) + 1, End(2) + 1, iron);
            }
            else if (bracket == 3)
            {
                byte l0 = g.C(0x4d8a42), l1 = g.C(0x68a353), gp = g.C(0x6a3f86), gp1 = g.C(0x8557a3); double Y(double x) => 1.5 * Sin(x * 0.42) * Min(1, x / 8); var p = new List<double> { 0.8, -10, 2.4, -6.4, 4, -2.4 }; for (double x = 7; x <= L; x += 2.4) { p.Add(x); p.Add(Y(x)); } Wire(b, p.ToArray(), 1.5, 0.9, wood2); Wire(b, new[] { 0.8, 0, 4, 0.4, 8, Y(8) }, 1.0, 1.0, wood2); int n = 0; for (double x = 6; x < L; x += 3.7, n++) { int q = n % 2 == 0 ? 1 : -1; double y = Y(x); var lf = Turn(x, y, q > 0 ? 62 + n % 3 * 16 : -58 - n % 3 * 12, 0, 0, 2.4, 2.4, 3.6, 1.8, 4.8, 3, 5.8, 1.2, 7.6, 0, 5.8, -1.2, 4.8, -3, 3.6, -1.8, 2.4, -2.4); if (q < 0) for (int i = 1; i < lf.Length; i += 2) lf[i] = y + (lf[i] - y) * 0.62; for (int i = 0; i < lf.Length; i++) lf[i] *= u; Prism(b, 2, -Max(1, 0.8 * u), Max(1, 0.8 * u) - (u < 1.4 ? 1 : 0), lf, n % 3 == 1 ? l1 : l0); if (n % 3 == 2) for (int k = 0; k < 6; k++) Ball(b, (x + 1.8 + (k < 3 ? k - 1 : k < 5 ? k - 3.5 : 0) * 1.8) * u, (y - 1.8 - (k < 3 ? 0 : k < 5 ? 1.6 : 3.2)) * u, 0, 1.25 * u, 1.25 * u, 1.25 * u, k % 2 == 0 ? gp : gp1); } Wire(b, Spiral(L, 2.2, 2.2, 0.6, -90, 330), 0.6, 0.5, l0);
            }
            else if (bracket == 4)
            {
                Wire(b, new[] { 1.6, 0, 1.4, -5, 3.2, -10, 1.8, -15, 3.6, -19.4 }, 1.5, 0.9, iron); Prism(b, 2, -1, 1, Turn(3.6 * u, -19.4 * u, -70, 0, -2.4 * u, 5 * u, 0, 0, 2.4 * u), iron1); Wire(b, new[] { 0.8, 0, 5, 0.6, 11, 1.0, wx * 0.8, 0.6, wx + 3, -0.2, L - 7, 0.4, L - 2, 4, L + 0.4, 9, L + 3, 11.4 }, 1.1, 2.3, iron); Wire(b, new[] { L + 2, 11.4, L + 7.4, 10.4 }, 2.4, 1.5, iron, false); Wire(b, new[] { L + 2.4, 9.4, L + 6.4, 7.4 }, 1.2, 0.9, iron, false); foreach (int q in new[] { -1, 1 }) { Rod(b, (L + 1.6) * u, 13 * u, q * 1.4 * u, (L - 3.4) * u, 15.4 * u, q * 2.4 * u, Max(0.9, u), 0.9, iron1); Ball(b, (L + 4) * u, 12 * u, q * 1.7 * u, Max(0.8, 0.8 * u), Max(0.8, 0.8 * u), Max(0.8, 0.8 * u), gold); } for (double x = 8; x < L - 6; x += 3) { double[] sp = { x * u, 1.4 * u, (x + 2.4) * u, 1.4 * u, (x + 0.6) * u, 4.8 * u }; Prism(b, 2, -Max(1, 0.5 * u), 0, sp, iron1); } double wm = wx * 0.62; foreach (int q in new[] { -1, 1 }) { double[] wg = Turn(wm, 1.4, 0, 0, 0, -6, 13.6, -1, 11, 1.6, 14.4, 4, 10.2, 8, 11.6, 7.6, 7, 11.6, 5.4, 6, 0); for (int i = 0; i < wg.Length; i++) wg[i] *= u; int z = q * Max(1, End(0.8)); Prism(b, 2, Min(z, z + q * Max(1, End(0.8))), Max(z, z + q * Max(1, End(0.8))), wg, iron); foreach (var f in new[] { new[] { -5.6, 13 }, new[] { 1.6, 13.6 }, new[] { 8.0, 11 } }) Rod(b, wm * u, 1.6 * u, z + q * Max(1, End(0.8)), (wm + f[0]) * u, (1.4 + f[1]) * u, z + q * Max(1, End(0.8)), 0.8, 0.8, iron1); }
            }
            else { int h = End(16); foreach (var q in hang) { g.Box(q[0] - End(2.4), bar + h, -End(2.4), q[0] + End(2.4), bar + h + Max(1, End(1)), End(2.4), iron); Chain(q[0], q[1] + 1, bar + h); } return; }
            foreach (var q in hang) { int y = q[1] + 1; while (y < bar + 6 * u + 4 && g.Get(q[0], y, 0) == 0 && g.Get(q[0] - 1, y, -1) == 0 && g.Get(q[0], y, -1) == 0) y++; Chain(q[0], q[1] + 1, y + 1); } if (lit) { double lx = bracket == 4 ? L - 1.4 : L - 3.4; int x = End(lx), y = 0; if (bracket == 4) { y = End(12); while (y > -End(8) && b.Get(x, y, 0) == 0) y--; while (y > -End(8) && b.Get(x, y, 0) != 0) y--; } else y = bracket == 2 || bracket == 5 ? -End(2.2) - 1 : -1; Lantern(b, x, y); }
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
    /// <summary>Flat outline { a0, b0, a1, b1, ... } pulled along an axis from one place to another: axis 0 (z, y), 1 (x, z), 2 (x, y).</summary>
    static void Prism(Pen g, int axis, double from, double to, double[] p, byte c)
    {
        double a0 = double.MaxValue, a1 = double.MinValue, b0 = a0, b1 = a1;
        for (int i = 0; i < p.Length; i += 2) { a0 = Min(a0, p[i]); a1 = Max(a1, p[i]); b0 = Min(b0, p[i + 1]); b1 = Max(b1, p[i + 1]); }
        bool In(double a, double b)
        {
            bool o = false;
            for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
                if (p[i + 1] > b != p[j + 1] > b && a < (p[j] - p[i]) * (b - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) o = !o;
            return o;
        }
        if (axis == 0) g.Fill(from, b0, a0, to, b1, a1, (x, y, z) => In(z, y) ? c : 0);
        else if (axis == 1) g.Fill(a0, from, b0, a1, to, b1, (x, y, z) => In(x, z) ? c : 0);
        else g.Fill(a0, b0, from, a1, b1, to, (x, y, z) => In(x, y) ? c : 0);
    }
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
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
