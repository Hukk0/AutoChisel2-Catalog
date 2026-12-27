using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class MarketStallGenerator : IShapeGenerator
{
    public string Name => "Market Stall";
    public string DisplayName => Lang.L("Market stall", "Рыночный прилавок");
    public string Description => Lang.L(
        "Stalls of a market or a fair: under a slanting or gabled awning, a pavilion, a wooden booth with shutters, an awning on a house, a barrow, a merchant's wagon, a carpet under a parasol, a Japanese yatai, a boat, an island kiosk, a medieval arch. 28 kinds of goods lie on the counter, hang from the bar and stand around in sacks, barrels and crates; the roof, its pattern and hem, the colours, the front of the counter, the lights and the sign are chosen apart.",
        "Прилавки рынка и ярмарки: под скатным и двускатным навесом, шатёр, деревянная будка со ставнями, навес у дома, тележка, фургон торговца, ковёр под зонтом, японский ятай, лодка, островной киоск, средневековая арка. 28 видов товара лежат на прилавке, висят на перекладине и стоят вокруг в мешках, бочках и ящиках; крыша, её рисунок и край, цвета, перед прилавка, огни и вывеска выбираются отдельно.");

    static readonly string[] Kinds = {
        "Awning|Counter under a slanting awning|Прилавок под скатным навесом", "Gable|Under a gabled awning|Под двускатным навесом", "Pavilion|Pavilion with a pointed top|Шатёр с острым верхом", "Booth|Wooden booth with a shutter|Деревянная будка со ставнем", "Wall|Awning on a house wall|Навес у стены дома", "Cart|Barrow on two wheels|Тележка на двух колёсах", "Wagon|Merchant's covered wagon|Крытый фургон торговца", "Carpet|Goods on a carpet under a parasol|Товар на ковре под зонтом",
        "Parasol|Table under a big umbrella|Стол под большим зонтом", "Steps|Stepped stand|Ступенчатая горка", "Yatai|Japanese yatai with a curtain|Японский ятай с занавеской", "Boat|Boat of a floating market|Лодка плавучего рынка", "Planks|Planks on barrels|Доски на бочках", "Island|Island kiosk with four sides|Киоск-островок на четыре стороны", "Arch|Medieval shop under an arch|Средневековая лавка под аркой", "Baskets|Baskets and sacks on the ground|Корзины и мешки на земле" };
    static readonly string[] Goods = {
        "Auto|What suits the stall|Что подходит прилавку", "Mixed|A bit of everything|Всего понемногу", "Fruit|Fruit|Фрукты", "Vegetables|Vegetables|Овощи", "Pumpkins|Pumpkins and melons|Тыквы и арбузы", "Berries|Berries|Ягоды", "Mushrooms|Mushrooms and nuts|Грибы и орехи", "Bread|Bread|Хлеб и булки", "Sweets|Cakes and sweets|Торты и сладости", "Cheese|Cheese|Сыры", "Fish|Fish|Рыба", "Meat|Meat and sausages|Мясо и колбасы", "Eggs|Eggs and poultry|Яйца и птица", "Honey|Honey and jam|Мёд и варенье", "Wine|Wine and ale|Вино и эль",
        "Spices|Spices|Пряности", "Flowers|Flowers|Цветы", "Herbs|Herbs and tea|Травы и чай", "Pottery|Pottery|Глиняная посуда", "Cloth|Cloth|Ткани", "Carpets|Carpets|Ковры", "Furs|Furs and leather|Меха и кожа", "Books|Books and scrolls|Книги и свитки", "Potions|Potions|Зелья", "Jewels|Jewels and treasures|Украшения и сокровища", "Lanterns|Lanterns and candles|Фонари и свечи", "Toys|Toys|Игрушки", "Tools|Tools and pans|Инструменты и посуда из меди", "Masks|Masks and hats|Маски и шляпы" };
    static readonly string[] Roofs = { "Auto|As usual|Как обычно", "None|None|Без крыши", "Cloth|Cloth|Ткань", "Planks|Planks|Доски", "Shingles|Shingles|Дранка", "Thatch|Thatch|Солома", "Tiles|Tiles|Черепица", "Palm|Palm leaves|Пальмовые листья" };
    static readonly string[] Patterns = { "Stripes|Stripes|Полосы", "Wide|Wide stripes|Широкие полосы", "Plain|Plain|Гладкая", "Halves|Panels of two colours|Полотнища через одно", "Bands|Stripes across|Полосы поперёк", "Chequy|Chequers|Шахматы", "Border|Border|Кайма", "Zigzag|Zigzag|Зигзаг", "Patches|Old, with patches|Старая, в заплатах" };
    static readonly string[] Hems = { "Scallops|Scallops|Фестоны", "Straight|Straight|Ровный", "Points|Points|Зубцы", "Tongues|Tongues|Язычки", "Fringe|Fringe|Бахрома", "None|None|Без края" };
    static readonly string[] Colours = { "RedWhite|Red and white|Красный с белым", "BlueWhite|Blue and white|Синий с белым", "GreenWhite|Green and white|Зелёный с белым", "YellowWhite|Yellow and white|Жёлтый с белым", "OrangeWhite|Orange and white|Оранжевый с белым", "VioletWhite|Violet and white|Фиолетовый с белым", "PinkWhite|Pink and white|Розовый с белым", "BrownCream|Brown and cream|Коричневый с кремовым", "RedYellow|Red and yellow|Красный с жёлтым", "BlueYellow|Blue and yellow|Синий с жёлтым", "GreenYellow|Green and yellow|Зелёный с жёлтым", "VioletGold|Violet and gold|Фиолетовый с золотом", "RedGreen|Red and green|Красный с зелёным", "BlackRed|Black and red|Чёрный с красным", "IndigoWhite|Indigo and white|Индиго с белым", "Linen|Linen|Небелёный лён" };
    static readonly int[] ColoursRgb = { 0xb23a32, 0xf0ebdf, 0x3f6aa3, 0xf0ebdf, 0x4c7d49, 0xf0ebdf, 0xe0b43e, 0xf4efe2, 0xd9822f, 0xf0ebdf, 0x74508f, 0xf0ebdf, 0xd98aa0, 0xf6eee8, 0x80593a, 0xeadcbd, 0xb23a32, 0xe6b844, 0x3b5f9c, 0xe6b844, 0x4c7d49, 0xe6c65a, 0x5f3f7f, 0xd9a840, 0xa8332f, 0x3f6e42, 0x2e2d33, 0xa8332f, 0x2c3f66, 0xe9e6de, 0xd8c8a4, 0xc0ab80 };
    static readonly string[] Woods = { "Oak|Oak|Дуб", "Pine|Pine|Сосна", "Birch|Birch|Берёза", "Mahogany|Mahogany|Красное дерево", "Dark|Dark oak|Тёмный дуб", "Black|Black|Чёрное", "Grey|Old and grey|Старое серое", "White|White paint|Белая краска", "Green|Green paint|Зелёная краска", "Blue|Blue paint|Голубая краска", "Red|Red paint|Красная краска" };
    static readonly int[] WoodRgb = { 0x8a6440, 0xb98d55, 0xd3b98a, 0x7c4530, 0x573c29, 0x37302f, 0x8c8478, 0xddd6c8, 0x5b7d5a, 0x6f93ab, 0x96403a };
    static readonly string[] Fronts = { "Auto|As usual|Как обычно", "Planks|Planks|Доски", "Cloth|Cloth|Скатерть", "Panels|Panels|Филёнки", "Wattle|Wattle|Плетень", "Crates|Shelves with crates|Полки с ящиками", "Barrels|Barrels|Бочки", "Stone|Stone|Камень", "Open|Legs only|Только ножки" };
    static readonly string[] Backs = { "Auto|As usual|Как обычно", "None|Open|Открыт", "Curtain|Curtain|Занавес", "Boards|Boards|Доски", "Shelves|Shelves with goods|Полки с товаром" };
    static readonly string[] Signs = { "Auto|As usual|Как обычно", "None|None|Без вывески", "Board|Board on the roof|Доска на крыше", "Stand|Folding board on the ground|Штендер на земле" };
    static readonly string[] Decors = { "None|None|Без украшений", "Lanterns|Lanterns|Фонари", "Paper|Paper lanterns|Бумажные фонарики", "Flags|String of flags|Гирлянда флажков", "Fir|Fir garland|Еловая гирлянда", "Flowers|Flower garland|Цветочная гирлянда", "Bulbs|String of lights|Гирлянда огней", "Garlic|Garlic and onions|Связки лука и чеснока" };
    static readonly string[] States = { "New|Well kept|Ухоженный", "Snow|Under snow|Под снегом", "Autumn|Autumn leaves|В осенних листьях", "Moss|Overgrown|Заросший", "Left|Abandoned|Заброшенный" };
    // goods that suit a stall, its usual roof, front, back, sections
    static readonly string[] Usual = { "Fruit Cloth Planks None 2", "Bread Cloth Cloth Curtain 2", "Cloth Cloth Cloth Curtain 2", "Toys Shingles Panels Shelves 2", "Vegetables Cloth Planks None 2", "Flowers Cloth Planks None 1", "Potions Cloth Planks Shelves 2", "Spices Cloth Open None 2", "Books Cloth Cloth None 2", "Flowers None Planks None 2", "Fish Shingles Planks Shelves 2", "Fruit Palm Planks None 2", "Fish None Barrels None 2", "Sweets Cloth Panels None 1", "Cheese Tiles Stone Shelves 1", "Vegetables None Open None 2" };

    static int Id(string[] list, string name) { for (int i = 0; i < list.Length; i++) if (list[i].Length > name.Length && list[i][name.Length] == '|' && list[i].StartsWith(name, StringComparison.Ordinal)) return i; return 0; }

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Stall", "Прилавок", Kinds), Menu("goods", "Goods", "Товар", Goods), Slider("size", "Size, %", "Размер, %", 75, 40, 400), Slider("width", "Sections (0: as usual)", "Секций (0: как обычно)", 0, 0, 5), Slider("fill", "How much is laid out, %", "Сколько разложено, %", 100, 0, 100), Slider("around", "Sacks, barrels and crates around, %", "Мешки, бочки и ящики вокруг, %", 60, 0, 100),
        Menu("roof", "Roof", "Крыша", Roofs), Menu("pattern", "Pattern of the cloth", "Рисунок ткани", Patterns), Menu("hem", "Edge of the awning", "Край навеса", Hems), Menu("colours", "Colours", "Цвета", Colours), Menu("wood", "Wood", "Дерево", Woods), Menu("front", "Front of the counter", "Перед прилавка", Fronts), Menu("back", "Back", "Задняя сторона", Backs),
        Menu("sign", "Sign", "Вывеска", Signs), new ShapeParameter { Id = "text", Label = Lang.L("Text on the sign", "Надпись на вывеске"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" }, Menu("decor", "Decoration", "Украшение", Decors), Menu("state", "State", "Состояние", States), Slider("seed", "Random seed", "Случайное число", 1, 1, 9999) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Trader(new Args(p, Parameters)).Build();

    // One unit is a voxel at 100 %. The buyers stand at -z, +x is on the left of the viewer; x = 0 is the middle of a voxel, so both halves are alike.
    sealed class Trader
    {
        readonly Args a; Pen g = new Pen(); readonly int kind, goods, seed, n, roof, front, backing, sign, decor, state, pattern, hem; double u; readonly double fill, around; readonly string text;
        readonly byte[] W, D; readonly byte c0, c1, c2, s0, s1, s2;
        readonly byte red, red1, orange, yellow, cream, white, green, green1, lime, blue, sky, violet, pink, brown, brown1, tan, crust, black, gold, gold1, grey, iron, clay, straw, straw1, glow, glow1, stone, stone1, stone2, glass;

        public Trader(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; u = a["size"] / 100.0; state = a["state"]; pattern = a["pattern"]; hem = a["hem"]; decor = a["decor"]; text = a.Text("text"); if (Letters(text)[0].IndexOf('#') < 0 && Letters(text)[3].IndexOf('#') < 0) text = ""; var use = Usual[kind].Split(' ');
            goods = a["goods"] > 0 ? a["goods"] : Id(Goods, use[0]); roof = a["roof"] > 0 ? a["roof"] : Id(Roofs, use[1]); front = a["front"] > 0 ? a["front"] : Id(Fronts, use[2]); backing = a["back"] > 0 ? a["back"] : Id(Backs, use[3]); n = a["width"] > 0 ? a["width"] : use[4][0] - '0'; sign = a["sign"] > 0 ? a["sign"] : text.Length > 0 ? 2 : 1; fill = a["fill"] / 100.0 * (state == 4 ? 0.25 : 1); around = a["around"] / 100.0;
            int w = WoodRgb[a["wood"]]; if (state == 4) w = Blend(w, 0x8a8478, 0.45); W = g.Wood(w); D = g.Wood(Tint(w, 0.74)); int p = a["colours"] * 2, m = ColoursRgb[p], s = ColoursRgb[p + 1]; if (state == 4) { m = Blend(m, 0x8f8a7d, 0.4); s = Blend(s, 0x9a9484, 0.35); } c0 = g.C(m); c1 = g.C(Tint(m, 1.16)); c2 = g.C(Tint(m, 0.8)); s0 = g.C(s); s1 = g.C(Tint(s, 1.05)); s2 = g.C(Tint(s, 0.86));
            red = g.C(0xb8342c); red1 = g.C(0xd8584a); orange = g.C(0xe0872e); yellow = g.C(0xecc23c); cream = g.C(0xefe0b8); white = g.C(0xf3f0e8); green = g.C(0x5b8f3c); green1 = g.C(0x3c662d); lime = g.C(0x9cbf4a); blue = g.C(0x3f6fb0); sky = g.C(0x9cc4de); violet = g.C(0x6f4a94); pink = g.C(0xe09aae); brown = g.C(0x6b442b); brown1 = g.C(0x93623c); tan = g.C(0xcda06a); crust = g.C(0xc07f3a);
            black = g.C(0x28272b); gold = g.C(0xd9a63c); gold1 = g.C(0xf0c964); grey = g.C(0x9a9da4); iron = g.C(0x4c4f57); clay = g.C(0xb5643f); straw = g.C(0xd7b65c); straw1 = g.C(0xb8953f); glow = g.C(0xffd36b); glow1 = g.C(0xff9d3f); stone = g.C(0x9a968c); stone1 = g.C(0xb1ada2); stone2 = g.C(0x7c786f); glass = g.C(0xcfe3ea);
        }
        static int I(double v) => (int)(v >= 0 ? Ceiling(v - 0.5) : Floor(v + 0.5));
        static int Mod(int v, int m) => (v % m + m) % m;
        static double Frac(double v) => v - Floor(v);
        static double Mix(double p, double q, double t) => p + (q - p) * t;
        double Px => 1 / u;                                                         // one voxel in units
        double Any(int i, int j) => Hash(i, j, seed);
        bool Full(int i, int j) => Hash(i * 5 + 1, j * 3 + 2, seed + 21) < fill + 0.001 * Sign(fill - 0.5);
        double Low(double v) => Floor(v * u + 0.5) / u;                             // along x: the middle of a voxel; else an edge
        double Mid(double v) => (Floor(v * u) + 0.5) / u;                           // along y and z: the middle of a voxel
        double Side(double v) => (v < 0 ? -Floor(-v * u + 0.5) : Floor(v * u + 0.5)) / u;
        int X(double v) => v >= 0 ? (int)Floor(v * u + 1e-7) + 1 : -(int)Floor(-v * u + 1e-7);
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c)
        {
            int ax = X(x0), bx = X(x1), ay = I(y0 * u), by = I(y1 * u), az = I(z0 * u), bz = I(z1 * u); if (bx <= ax) { int m = I((x0 + x1) / 2 * u); ax = m; bx = m + 1; } if (by <= ay) { ay = (int)Floor((y0 + y1) / 2 * u); by = ay + 1; } if (bz <= az) { az = (int)Floor((z0 + z1) / 2 * u); bz = az + 1; }
            g.Box(ax, ay, az, bx, by, bz, c);
        }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u + 0.5, y0 * u, z0 * u, x1 * u + 0.5, y1 * u, z1 * u, (x, y, z) => f((x - 0.5) / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u + 0.5, y0 * u, z0 * u, x1 * u + 0.5, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c, double ry = 0, double rz = 0) => Ball(g, x * u + 0.5, y * u, z * u, Max(0.8, r * u), Max(0.8, (ry > 0 ? ry : r) * u), Max(0.8, (rz > 0 ? rz : r) * u), c);
        void L(double x, double y, double z, double[] prof, byte c, double hollow = 0, Func<double, double, byte> paint = null) { var q = (double[])prof.Clone(); for (int i = 0; i < q.Length; i++) q[i] = i % 2 == 1 ? q[i] <= 0 ? 0 : Max(0.7, q[i] * u) : (q[i] + y) * u; Lathe(g, x * u + 0.5, z * u, q, c, hollow <= 0 ? 0 : Max(1, hollow * u), paint == null ? null : (yy, t) => paint(yy / u - y, t)); }
        void Turn(double x, double y, double z, int turn, Action draw, bool flip = false) { var was = g; g = was.At(I(x * u), I(y * u), I(z * u), turn, flip); draw(); g = was; }
        /// <summary>Boards: joints every w along x (0), y (1) or z (2) on the sides that are seen.</summary>
        void Boards(double x0, double y0, double z0, double x1, double y1, double z1, int along, byte[] wood = null, double w = 4)
        {
            wood = wood ?? W; double o = along == 0 ? 0 : along == 1 ? y0 : z0; F(x0, y0, z0, x1, y1, z1, (x, y, z) => { double t = along == 0 ? Abs(x) / w + 0.5 : ((along == 1 ? y : z) - o) / w; int i = (int)Floor(t); return Frac(t) * w < Px * 0.99 && (along == 0 || i > 0) ? D[2] : wood[Mod(i, 2) == 0 ? 0 : along == 1 ? 1 : 2]; });
        }

        // ---- goods in heaps ----
        /// <summary>A sort of goods: shape, half its width, tones (the first one lies in the shadow), what grows on top.</summary>
        sealed class Sort { public char Shape = 'o'; public double R = 1.5; public byte[] C; public byte Top; }
        readonly Dictionary<string, Sort> sorts = new Dictionary<string, Sort>();
        Sort Of(string k)
        {
            if (sorts.TryGetValue(k, out var s)) return s; s = new Sort(); sorts[k] = s;
            void T(char shape, double r, byte top, params int[] rgb) { s.Shape = shape; s.R = r; s.Top = top; s.C = Array.ConvertAll(rgb, v => g.C(v)); }
            switch (k)
            {
                case "apple": T('o', 1.5, brown, 0x8a2621, 0xb8342c, 0xd8584a); break; case "greenapple": T('o', 1.5, brown, 0x62853a, 0x9cbf4a, 0xb5cf6a); break; case "orange": T('o', 1.5, 0, 0xb4651f, 0xe0872e, 0xf0a04a); break; case "lemon": T('l', 1.3, 0, 0xb8952c, 0xecc23c, 0xf5d766); break;
                case "pear": T('k', 1.4, brown, 0x8a8f35, 0xc3c14d, 0xd9cf6a); break; case "plum": T('o', 1.3, 0, 0x43305c, 0x6f4a94, 0x5b3f7f); break; case "peach": T('o', 1.5, 0, 0xb9653f, 0xe89a62, 0xf0b27a); break; case "grape": T('g', 2.1, green1, 0x43305c, 0x6f4a94, 0x5b3f7f); break; case "whitegrape": T('g', 2.1, brown, 0x7c8f3a, 0xb5cf6a, 0x9cbf4a); break;
                case "banana": T('a', 2.2, brown, 0xb8952c, 0xecc23c, 0xf5d766); break; case "pomegranate": T('o', 1.5, crust, 0x7d2430, 0xa83440, 0xc04a4e); break; case "coconut": T('o', 1.8, 0, 0x4a3020, 0x6b442b, 0x7d5436); break; case "mango": T('e', 1.4, 0, 0xa06a2a, 0xe0a23c, 0xd9743a); break;
                case "cherry": T('o', 0.9, 0, 0x7d1f22, 0xb8342c, 0x9c2b26); break; case "strawberry": T('o', 1.0, green, 0x8a2621, 0xd23f3a, 0xe0645a); break; case "raspberry": T('o', 0.9, 0, 0x8f2c4a, 0xc9486a, 0xb03a5a); break; case "blueberry": T('o', 0.9, 0, 0x2f3a66, 0x46589a, 0x5a70b5); break; case "blackberry": T('o', 0.9, 0, 0x241f33, 0x3b3050, 0x4a3d63); break; case "cranberry": T('o', 0.9, 0, 0x8a2621, 0xc4393a, 0xd8584a); break; case "currant": T('o', 0.9, 0, 0x2b2430, 0x3b3440, 0xb8342c); break; case "gooseberry": T('o', 0.9, 0, 0x62853a, 0x9cbf4a, 0xb5cf6a); break;
                case "tomato": T('o', 1.5, green, 0x8f2a20, 0xc93f2e, 0xdd5a44); break; case "cucumber": T('l', 1.1, 0, 0x2f5226, 0x4c7d3a, 0x5b8f3c); break; case "carrot": T('c', 1.1, green, 0xa85a1f, 0xe0872e, 0xec9b45); break; case "beet": T('c', 1.2, green, 0x4f1f35, 0x7a2f50, 0x8a3a5c); break; case "radish": T('c', 1.2, green, 0x9c2f45, 0xc9486a, 0xd96a84); break; case "leek": T('i', 1.0, green, 0x9aa87a, 0xe6e8d2, 0xd5dcbc); break; case "cabbage": T('b', 2.1, 0, 0x4c7a3a, 0x8bb35a, 0xb5cf84); break; case "redcabbage": T('b', 2.1, 0, 0x4a2f55, 0x7a4f8a, 0x9a74a8); break;
                case "potato": T('l', 1.3, 0, 0x7d5a35, 0xb48a55, 0xc79f6a); break; case "onion": T('o', 1.4, tan, 0x8a5524, 0xc07f3a, 0xd59a55); break; case "garlic": T('o', 1.2, tan, 0xb8b0a0, 0xf3f0e8, 0xe2dccd); break; case "pepper": T('e', 1.4, green1, 0x8a2621, 0xc93f2e, 0xecc23c, 0x5b8f3c); break; case "eggplant": T('l', 1.4, green, 0x2b1f38, 0x4a3563, 0x5a4275); break; case "corn": T('n', 1.1, green, 0xa8832a, 0xecc23c, 0xe0b030); break;
                case "pumpkin": T('p', 3.0, green1, 0x9c5520, 0xd9762a, 0xe8923f); break; case "pumpkins": T('p', 2.1, green1, 0x9c5520, 0xd9762a, 0xe8923f); break; case "gourd": T('p', 2.4, brown, 0x7a8a55, 0xb9c79a, 0xd3dcb8); break; case "watermelon": T('w', 3.0, 0, 0x2f5226, 0x3f7a35, 0x274a22); break; case "melon": T('w', 2.5, 0, 0xa8832a, 0xe3bd4f, 0xcfa53c); break;
                case "cep": T('x', 1.6, cream, 0x4f331f, 0x80532f, 0x93623c); break; case "chanterelle": T('x', 1.3, gold1, 0xa8732a, 0xe0a23c, 0xecb655); break; case "champignon": T('x', 1.4, cream, 0xb8ae9a, 0xf0ebdf, 0xe2dac8); break; case "russula": T('x', 1.6, white, 0x7d2f30, 0xb8453f, 0x9a5a7a); break;
                case "walnut": T('o', 1.1, 0, 0x6b4a2b, 0xa87c4a, 0xb88c5a); break; case "hazelnut": T('o', 0.9, 0, 0x5a3a20, 0x93623c, 0xa87345); break; case "chestnut": T('o', 1.2, 0, 0x3a2015, 0x6a3522, 0x7d432b); break; case "olive": T('o', 0.9, 0, 0x3a4522, 0x6b7a35, 0x3f3040); break; case "date": T('l', 0.9, 0, 0x3a2015, 0x6b442b, 0x80532f); break;
                case "egg": T('e', 1.1, 0, 0xb09a7a, 0xf3f0e8, 0xe3cfae); break; case "brownegg": T('e', 1.1, 0, 0x8a6440, 0xcda06a, 0xddb685); break; case "bun": T('f', 1.8, 0, 0x7d4f26, 0xc07f3a, 0xd59a55); break; case "roll": T('l', 1.3, 0, 0x7d4f26, 0xc07f3a, 0xd59a55); break; case "cookie": T('f', 1.3, 0, 0x7d4f26, 0xc98f4a, 0x80532f); break; case "candy": T('o', 0.9, 0, 0xb09a9a, 0xd8584a, 0xecc23c, 0x6fa85a, 0x5a8ac4, 0xe09aae); break; case "truffle": T('o', 1.1, 0, 0x2f1c14, 0x4f2f20, 0xe8ddc8); break;
                case "fish": T('h', 1.5, 0, 0xc9dbe4, 0x7f97a8, 0x9db2bf); break; case "perch": T('h', 1.4, red1, 0xc9dbe4, 0x7d8f4a, 0x9aa85f); break; case "salmon": T('h', 1.7, 0, 0xc9dbe4, 0xd98a72, 0x9aa3ad); break; case "shrimp": T('l', 0.9, 0, 0xc9dbe4, 0xe58a68, 0xf0a588); break; case "oyster": T('f', 1.4, white, 0xc9dbe4, 0x8a8578, 0xa39e90); break; case "crabs": T('f', 1.7, black, 0xc9dbe4, 0xc9472e, 0xd9604a); break;
                case "steak": T('f', 1.9, white, 0xe8e2d8, 0xa8332f, 0xc04a42); break; case "sausage": T('l', 1.1, 0, 0x5a231e, 0x9c4436, 0xb0584a); break; case "coin": T('f', 0.9, 0, 0x9c7428, 0xd9a63c, 0xf0c964); break; case "gem": T('o', 0.9, 0, 0x4a4552, 0xc9354a, 0x3f7fd0, 0x3fa05f, 0xd9a63c); break; case "pearl": T('o', 0.9, 0, 0xa8a49a, 0xf3f0e8, 0xe3dfe6); break; case "candle": T('i', 0.9, glow1, 0xb8ab88, 0xefe0b8, 0xf3e9cc); break; case "scroll": T('i', 1.0, 0, 0xa8905c, 0xe6d3a0, 0xd6bf86); break; case "yarn": T('o', 1.6, 0, 0x6a4a55, 0xb8342c, 0x3f6fb0, 0xecc23c, 0x5b8f3c); break;
                case "grain": T('m', 1, 0, 0xb8953f, 0xd7b65c); break; case "flour": T('m', 1, 0, 0xc9c2b2, 0xf3efe4); break; case "salt": T('m', 1, 0, 0xc2c8cc, 0xf0f3f5); break; case "ice": T('m', 1, 0, 0x9cc4de, 0xdfeef5); break; case "bean": T('m', 1, 0, 0x5a2a20, 0x7d3b2c); break; case "rice": T('m', 1, 0, 0xc9c2b2, 0xf0ead8); break; case "coal": T('m', 1, 0, 0x1f1e22, 0x34333a); break;
                case "paprika": T('m', 1, 0, 0x8f2f1c, 0xc4452a); break; case "turmeric": T('m', 1, 0, 0xb87a18, 0xe3a324); break; case "saffron": T('m', 1, 0, 0xa8451a, 0xdd6a24); break; case "cumin": T('m', 1, 0, 0x6b4a2b, 0x9a7044); break; case "pepperdust": T('m', 1, 0, 0x2b2623, 0x4a423d); break; case "herbdust": T('m', 1, 0, 0x4f5f2f, 0x7d8f4a); break; case "sumac": T('m', 1, 0, 0x55202c, 0x7f3040); break; case "ginger": T('m', 1, 0, 0xb09a62, 0xe0cd96); break; case "indigo": T('m', 1, 0, 0x27396b, 0x3a549a); break; case "tea": T('m', 1, 0, 0x26301f, 0x43522f); break; case "redtea": T('m', 1, 0, 0x4a1f18, 0x6f3324); break; case "hop": T('m', 1, 0, 0x62853a, 0x9cbf4a); break;
                default: T('o', 1.5, 0, 0x8a2621, 0xb8342c, 0xd8584a); break;
            }
            return s;
        }
        /// <summary>One piece with its foot at y; i chooses its tone.</summary>
        void Item(Sort s, double x, double y, double z, int i)
        {
            double r = s.R; x = Low(x); z = Mid(z); byte c = s.C[1 + Mod(i, s.C.Length - 1)], d = s.C[0]; double sw = Any(i, 77) - 0.5; bool top = s.Top != 0;
            switch (s.Shape)
            {
                case 'e': O(x, Mid(y + r * 1.15), z, r, c, r * 1.2, r); if (top) Bx(x - 0.3, y + r * 2.1, z - 0.3, x + 0.3, y + r * 2.1 + 1, z + 0.3, s.Top); break;
                case 'f': { double m = Mid(y + r * 0.45); O(x, m, z, r, c, r * 0.68, r); if (top) O(x, m + r * 0.5, z, r * 0.4, s.Top, 0.7, r * 0.4); break; }
                case 'l': R(x + sw * r, Mid(y + r), z - r * 1.5, x - sw * r, Mid(y + r), z + r * 1.5, r * 0.86, r, c); if (top) Bx(x - sw * r - 0.6, y + r - 0.6, z + r * 2.3, x - sw * r + 0.6, y + r + 0.6, z + r * 2.3 + 1, s.Top); break;
                case 'c': R(x, Mid(y + r), z - r * 2.6, x, Mid(y + r), z + r * 0.8, r * 0.35, r, c); R(x, Mid(y + r), z + r * 1.6, x + sw * 2, y + r * 2.2, z + r * 3.4, r * 0.55, r * 0.9, i % 2 == 0 ? green : green1); break;
                case 'i': R(x, y, z, x + sw * 2, y + 6.5, z + sw, r, r * 0.9, c); if (top) R(x + sw * 2, y + 6.5, z + sw, x + sw * 3, y + 8.4, z + sw, r * 0.8, r * 0.8, s.Top); break;
                case 'k': O(x, Mid(y + r * 0.9), z, r, c, r, r); O(x, Mid(y + r * 2.1), z, r * 0.62, c); if (top) Bx(x - 0.3, y + r * 2.7, z - 0.3, x + 0.3, y + r * 2.7 + 1, z + 0.3, s.Top); break;
                case 'g': for (int q = 0; q < 11; q++) { double t = q / 11.0, w = r * (1 - 0.75 * t), an = q * 2.4; O(x + w * 0.72 * Cos(an), y + 0.9 + (1 - t) * r * 0.7, z + r * 1.1 - t * r * 2.6 + w * 0.2 * Sin(an), 0.95, s.C[1 + q % 2]); } Bx(x - 0.4, y + r, z + r * 0.9, x + 0.4, y + r * 1.5 + 0.6, z + r * 1.4, s.Top); break;
                case 'a': for (int q = -1; q <= 1; q++) { double e = x + q * r * 0.62; R(x + q * 0.35, y + r, z + r * 1.3, e, y + r * 1.2, z - r * 0.1, r * 0.4, r * 0.42, s.C[1 + Mod(q, 2)]); R(e, y + r * 1.2, z - r * 0.1, e + q * 0.4, y + r * 0.4, z - r * 1.4, r * 0.42, r * 0.3, s.C[1 + Mod(q, 2)]); } O(x, y + r, z + r * 1.4, r * 0.36, s.Top); break;
                case 'b': F(x - r, y, z - r, x + r, y + r * 1.75, z + r, (xx, yy, zz) => { double dx = xx - x, dy = yy - y - r * 0.85, dz = zz - z; if (dx * dx + dy * dy * 1.15 + dz * dz > r * r) return 0; double f = Atan2(dz, dx) * 2.5 + Sin(dy * 2.2 + i); return Sin(f) > 0.72 ? s.C[2] : Sin(f) < -0.86 ? d : s.C[1]; }); break;
                case 'p': F(x - r, y, z - r, x + r, y + r * 1.5, z + r, (xx, yy, zz) => { double dx = xx - x, dy = yy - y - r * 0.74, dz = zz - z, f = Cos(Atan2(dz, dx) * 4), q = Sqrt(dx * dx + dz * dz) / (r * (0.94 + 0.08 * f)); if (q > 1 || q * q + Sq(dy / (r * 0.76 * (0.8 + 0.2 * Min(1, q * 2.2)))) > 1) return 0; return f > 0.72 ? s.C[2] : f < -0.8 ? d : s.C[1]; }); R(x, y + r * 1.2, z, x + sw * r * 0.6, y + r * 1.75, z - sw * r * 0.3, r * 0.2, r * 0.14, s.Top); break;
                case 'w': F(x - r, y, z - r * 1.2, x + r, y + r * 1.86, z + r * 1.2, (xx, yy, zz) => { double dx = xx - x, dy = yy - y - r * 0.93, dz = zz - z; if (Sq(dx / r) + Sq(dy / (r * 0.93)) + Sq(dz / (r * 1.2)) > 1) return 0; return Sin(Atan2(dy, dx) * 5 + Sin(dz * 1.6) * 0.5) > 0.35 ? s.C[2] : s.C[1]; }); break;
                case 'x': R(x, y, z, x, y + r, z, r * 0.5, r * 0.46, s.Top); F(x - r, y + r * 0.7, z - r, x + r, y + r * 1.8, z + r, (xx, yy, zz) => Sq(xx - x) + Sq(zz - z) + Sq((yy - y - r * 0.7) * 1.05) <= r * r ? c : 0); break;
                case 'n': R(x, Mid(y + r), z - r * 2.2, x, Mid(y + r), z + r, r * 0.8, r, c); R(x, Mid(y + r), z + r * 0.4, x, Mid(y + r), z + r * 2.6, r * 1.16, r * 0.4, i % 2 == 0 ? green : lime); break;
                case 'h': { double m = Mid(y + 0.9); byte back = s.C[1 + Mod(i, 2)]; F(x - r, m - 1.2, z - r * 2.6, x + r, m + 1.2, z + r * 2.6, (xx, yy, zz) => { double t = (zz - z) / (r * 2.6), w = r * Sqrt(Max(0, 1 - t * t)) * (t > 0 ? 1 - 0.35 * t : 1); if (Abs(xx - x) > w || Abs(yy - m) > 1.15) return 0; return t < -0.55 && t > -0.75 && Abs(xx - x) > w - 1.1 && Abs(xx - x) > 0.4 ? black : Abs(xx - x) < r * 0.45 ? back : white; }); F(x - r, m - 0.6, z + r * 2.2, x + r, m + 0.6, z + r * 3.4, (xx, yy, zz) => Abs(xx - x) <= (zz - z - r * 2) * 0.95 ? back : 0); if (top) Bx(x - 0.4, m + 0.6, z - r, x + 0.4, m + 1.8, z + r, s.Top); break; }
                default: O(x, Mid(y + r * 0.9), z, r, c); if (top && (r > 1.2 || i % 2 == 0)) Bx(x - 0.3, y + r * 1.8, z - 0.3, x + 0.3, y + r * 1.8 + 1, z + 0.3, s.Top); break;
            }
        }
        /// <summary>Goods spread over an area; top: how high they lie at a place.</summary>
        void Pile(string k, double x0, double z0, double x1, double z1, double foot, double high, Func<double, double, double> top, int salt, Func<double, double, bool> inside = null)
        {
            var s = Of(k); bool plain = s.Shape == 'm'; double r = s.R, sx = s.Shape == 'g' || s.Shape == 'a' ? 1.7 : 1.98, sz = s.Shape == 'h' ? 5.6 : s.Shape == 'c' || s.Shape == 'n' ? 4.4 : s.Shape == 'l' ? 3.7 : s.Shape == 'g' || s.Shape == 'a' ? 2.5 : 1.98; bool stands = s.Shape == 'i';
            F(x0, foot, z0, x1, high, z1, (x, y, z) => (inside == null || inside(x, z)) && y <= top(x, z) - (plain ? 0 : r * 0.35) ? plain ? s.C[1] : s.C[0] : 0); if (plain) return;
            double wx = Max(1.02 * Px, r * sx), wz = Max(1.02 * Px, r * sz); int nx = Max(1, (int)Floor((x1 - x0 + 0.5 * r) / wx)), nz = Max(1, (int)Floor((z1 - z0 + 0.5 * r) / wz));
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                double x = x0 + (x1 - x0) * (i + 0.5) / nx + (nz > 1 && nx > 2 && s.Shape != 'h' ? (j % 2 - 0.5) * wx * 0.34 : 0), z = z0 + (z1 - z0) * (j + 0.5) / nz; x = Clamp(x, x0 + r * 0.8, Max(x0 + r * 0.8, x1 - r * 0.8)); if (inside != null && !inside(x, z)) continue;
                Item(s, x, stands ? top(x, z) - 1 : top(x, z) - r * 0.75, z, (int)(Hash(i + salt * 7, j + salt * 3, seed + 5) * 97) + i + j);
            }
        }

        // ---- what goods lie in ----
        byte[] kb; byte[] Box_ => kb = kb ?? g.Wood(a["wood"] == 1 || a["wood"] == 2 || a["wood"] == 7 ? 0x8d6741 : 0xbf9761);
        double Th => Max(1, Px);
        void Tag(double x, double y, double z) { x = Low(x); Bx(x - 0.4, y - 2, z, x + 0.4, y, z + 0.8, D[0]); Bx(x - 2.2, y, z, x + 2.2, y + 3, z + 0.8, white); Bx(x - 1.2, y + 1, z - 0.1, x + 1.2, y + 2, z + 0.4, stone2); }
        /// <summary>Tray that leans to the buyer, its front low.</summary>
        void Tray(double x0, double x1, double y, double z0, double z1, string k, int salt, double tilt = 3.4, bool tag = false)
        {
            double h = 2.4, t = Th; var w = Box_; double Edge(double z) => h + tilt * Clamp((z - z0) / (z1 - z0), 0, 1);
            F(x0, y, z0, x1, y + h + tilt, z1, (x, yy, z) => { double e = y + Edge(z); if (yy > e) return 0; bool sx = x - x0 < t || x1 - x < t, sz = z - z0 < t || z1 - z < t; if (yy < y + t) return w[2]; return sx ? w[0] : sz ? w[1] : 0; });
            if (Full(salt, 1)) Pile(k, x0 + t, z0 + t, x1 - t, z1 - t, y + t, y + h + tilt + 2, (x, z) => y + Edge(z) - 0.4 + 0.9 * (1 - Sq((x - (x0 + x1) / 2) / (x1 - x0) * 2)), salt);
            if (tag) Tag((x0 + x1) / 2, y + h + tilt + 2.6, z1 - 1);
        }
        void Basket(double x, double y, double z, double r, double h, string k, int salt, bool handle = false)
        {
            x = Low(x); z = Mid(z); double cell = Max(1, Px), t = Th; L(x, y, z, new[] { 0, r * 0.78, h * 0.5, r * 0.97, h, r }, straw, t, (yy, f) => yy > h - cell * 1.01 ? straw1 : Mod((int)Floor(yy / cell) + (int)Floor(f / (2 * PI) * Max(6, Round(r * 2.2)) * 2), 2) == 0 ? straw : straw1);
            if (k != null && Full(salt, 2)) { double q = r - t; Pile(k, x - q, z - q, x + q, z + q, y + h * 0.55, y + h + r, (xx, zz) => y + h - 0.6 + r * 0.42 * (1 - (Sq(xx - x) + Sq(zz - z)) / (q * q)), salt, (xx, zz) => Sq(xx - x) + Sq(zz - z) <= q * q); }
            if (handle) F(x - r - 1, y + h * 0.6, z - 0.6, x + r + 1, y + h + r * 1.2, z + 0.6, (xx, yy, zz) => { double q = Sqrt(Sq((xx - x) / r) + Sq((yy - y - h * 0.8) / (r * 1.12))); return q <= 1.02 && q > 1.02 - Max(0.24, 1.15 * Px / r) ? straw1 : 0; });
        }
        void Sack(double x, double y, double z, double r, double h, string k, int salt)
        {
            x = Low(x); z = Mid(z); byte c = Mod(salt, 3) == 1 ? g.C(0xb79f72) : g.C(0xcab68c), d = g.C(0xa58d62); double t = Th; bool open = k != null && Full(salt, 3);
            L(x, y, z, open ? new[] { 0, r * 0.86, h * 0.14, r * 0.98, h * 0.5, r, h * 0.86, r * 0.86, h * 0.88, r * 0.98, h, r * 0.96 } : new[] { 0, r * 0.86, h * 0.14, r, h * 0.5, r * 0.98, h * 0.78, r * 0.5, h * 0.84, r * 0.24, h * 0.9, r * 0.3, h, r * 0.5 }, c, open ? 0 : 0, (yy, f) => open && yy > h * 0.87 ? c : !open && yy > h * 0.8 && yy < h * 0.88 ? brown : Sin(f * 5 + salt) > 0.86 ? d : c);
            if (open) { double q = r * 0.86; Pile(k, x - q, z - q, x + q, z + q, y + h - t, y + h + r, (xx, zz) => y + h - 0.2 + r * (Of(k).Shape == 'm' ? 0.62 : 0.34) * (1 - Sqrt(Sq(xx - x) + Sq(zz - z)) / q), salt, (xx, zz) => Sq(xx - x) + Sq(zz - z) <= q * q); }
        }
        /// <summary>Barrel; without goods it has a lid.</summary>
        void Barrel(double x, double y, double z, double r, double h, string k, int salt)
        {
            x = Low(x); z = Mid(z); double b = Max(1, h * 0.09), t = Th; int m = Max(8, (int)Round(r * 2)); bool open = k != null;
            L(x, y, z, new[] { 0, r * 0.84, h * 0.25, r * 0.96, h * 0.5, r, h * 0.75, r * 0.96, h, r * 0.84 }, W[0], open ? t : 0, (yy, f) => Abs(yy - h * 0.2) < b / 2 || Abs(yy - h * 0.8) < b / 2 ? iron : Mod((int)Floor((f + PI) / (2 * PI) * m), 2) == 0 ? W[0] : W[2]);
            if (!open) { double q = r * 0.84 - t; F(x - q, y + h - Px, z - q, x + q, y + h, z + q, (xx, yy, zz) => Sq(xx - x) + Sq(zz - z) > q * q ? 0 : Mod((int)Floor((xx - x) / 2 + 100.5), 2) == 0 ? W[1] : W[2]); return; }
            { double q = r * 0.86 - t * 0.8; string kk = Full(salt, 4) ? k : "grain"; if (!Full(salt, 4)) { F(x - q, y + t, z - q, x + q, y + h * 0.4, z + q, (xx, yy, zz) => Sq(xx - x) + Sq(zz - z) <= q * q ? D[0] : 0); return; } Pile(kk, x - q, z - q, x + q, z + q, y + t, y + h + r, (xx, zz) => y + h - 0.8 + r * 0.36 * (1 - (Sq(xx - x) + Sq(zz - z)) / (q * q)), salt, (xx, zz) => Sq(xx - x) + Sq(zz - z) <= q * q); }
        }
        /// <summary>Slatted box.</summary>
        void Case(double x0, double x1, double y, double z0, double z1, double h, string k, int salt)
        {
            double t = Th, s = Max(2, h / 3); var w = Box_; byte dk = D[1];
            F(x0, y, z0, x1, y + h, z1, (x, yy, z) => { bool sx = x - x0 < t || x1 - x < t, sz = z - z0 < t || z1 - z < t; if (!sx && !sz) return yy < y + t ? w[2] : 0; if (sx && sz) return w[0]; double f = Frac((yy - y) / s) * s; return f < Px * 0.99 && yy - y > s * 0.5 ? dk : w[1]; });
            if (k != null && Full(salt, 5)) Pile(k, x0 + t, z0 + t, x1 - t, z1 - t, y + t, y + h + 3, (x, z) => y + h - 0.7 + 1.5 * (1 - Sq((x - (x0 + x1) / 2) / (x1 - x0) * 2)) * (1 - Sq((z - (z0 + z1) / 2) / (z1 - z0) * 2)), salt);
        }
        void Bowl(double x, double y, double z, double r, string k, int salt, byte c = 0)
        {
            if (c == 0) c = Mod(salt, 3) == 0 ? clay : Mod(salt, 3) == 1 ? gold : brown1; L(x, y, z, new[] { 0, r * 0.5, 0.8, r * 0.55, 1.4, r * 0.8, 2.6, r }, c); if (!Full(salt, 6)) return; bool m = Of(k).Shape == 'm'; double q = r * 0.9;
            Pile(k, x - q, z - q, x + q, z + q, y + 2.4, y + 3 + r * 2, (xx, zz) => y + 2.7 + (m ? r * 1.15 : r * 0.4) * (1 - Sqrt(Sq(xx - x) + Sq(zz - z)) / q), salt, (xx, zz) => Sq(xx - x) + Sq(zz - z) <= q * q);
        }

        // ---- single things, all about 8 units wide and not deeper than 7 ----
        void Pic(double x, double y, double z, double deep, string rows, Func<char, int> colour, double px = 1)
        {
            var r = rows.Split('/'); int h = r.Length, w = 0; foreach (var s in r) w = Max(w, s.Length); double hw = w * px / 2;
            F(x - hw, y, z, x + hw, y + h * px, z + deep, (xx, yy, zz) => { double q = x + hw - xx; if (q < 0 || q >= w * px) return 0; int i = (int)Floor(q / px), j = Clamp((int)Floor((y + h * px - yy) / px), 0, h - 1); char c = i < r[j].Length ? r[j][i] : '.'; return c == '.' || c == ' ' ? 0 : colour(c); });
        }
        void Half(double x, double y, double z, double rx, double ry, double rz, byte c, Func<double, double, double, int> paint = null) => F(x - rx, y, z - rz, x + rx, y + ry, z + rz, (xx, yy, zz) => Sq((xx - x) / rx) + Sq((yy - y) / ry) + Sq((zz - z) / rz) > 1 ? 0 : paint == null ? c : paint(xx - x, yy - y, zz - z));
        void Ring(double x, double y, double z, double r, double t, byte c, byte below = 0) => F(x - r - t, y - t, z - r - t, x + r + t, y + t, z + r + t, (xx, yy, zz) => Sq(Sqrt(Sq(xx - x) + Sq(zz - z)) - r) + Sq(yy - y) <= t * t ? below != 0 && yy < y ? below : c : 0);
        /// <summary>Ring that hangs or stands: seen from the front.</summary>
        void Hoop(double x, double y, double z, double r, double t, byte c) => F(x - r - t, y - r - t, z - t, x + r + t, y + r + t, z + t, (xx, yy, zz) => Abs(Sqrt(Sq(xx - x) + Sq(yy - y)) - r) <= Max(t, 0.62 * Px) && Abs(zz - z) <= Max(t, 0.5 * Px) ? c : 0);
        byte Hue(int i) => new[] { red, blue, yellow, green, violet, orange, white, pink }[Mod(i, 8)];
        byte Drink(int i) => new[] { g.C(0x57b86a), g.C(0xd0434f), g.C(0x4f8fdc), g.C(0xb45fc9), g.C(0xe6b83a), g.C(0x4fc4c0) }[Mod(i, 6)];
        void Jar(double x, double y, double z, double r, double h, byte inside, byte cap) { L(x, y, z, new[] { 0, r * 0.9, h * 0.12, r, h * 0.8, r, h * 0.92, r * 0.8 }, inside, 0, (yy, t) => yy > h * 0.74 ? glass : inside); L(x, y + h * 0.92, z, new[] { 0, r * 1.04, Max(1, h * 0.2), r }, cap); }
        void Bottle(double x, double y, double z, double r, double h, byte c, byte label) => L(x, y, z, new[] { 0, r, h * 0.55, r, h * 0.72, r * 0.45, h * 0.94, r * 0.42, h, r * 0.5 }, c, 0, (yy, t) => yy > h * 0.9 ? tan : label != 0 && yy > h * 0.16 && yy < h * 0.42 ? label : c);
        void Vessel(double x, double y, double z, byte c, byte band, params double[] prof) { double h = prof[prof.Length - 2]; L(x, y, z, Smooth(prof), c, 0, (yy, t) => band != 0 && (Abs(yy / h - 0.62) < 0.07 || Abs(yy / h - 0.4) < 0.05) ? band : c); }
        void Pot(double x, double y, double z, double r, double h) { L(x, y, z, new[] { 0, r * 0.68, h - 1.2, r * 0.92, h - 1.1, r * 1.1, h, r * 1.1 }, clay); L(x, y + h - Px, z, new[] { 0, r * 0.8, Px, r * 0.8 }, brown); }
        void Bloom(double x, double y, double z, double r, byte c) { O(x, y, z, r, c, r * 0.8, r); Bx(x - 0.3, y - 0.3, z - r * 0.9, x + 0.3, y + 0.3, z - r * 0.5, c == yellow ? brown : yellow); }
        void Bush(double x, double y, double z, double r, double h, int blooms, int hue) { Half(x, y, z, r, h, r, green, (dx, dy, dz) => Noise((dx + 9) / 1.6, (dy + dz + 9) / 1.6, seed + hue) > 0.55 ? green1 : green); for (int q = 0; q < blooms; q++) { double an = q * 2.4 + hue, t = 0.25 + 0.75 * (q + 0.5) / blooms, el = Cos(t * PI / 2); Bloom(x + r * 0.92 * Sin(an) * Sqrt(1 - el * el), y + h * (0.25 + 0.75 * el), z - r * 0.92 * Cos(an) * Sqrt(1 - el * el), 1.1, Hue(hue)); } }
        void Lamp(double x, double y, double z, double s, byte frame, byte light) { x = Low(x); z = Mid(z); Bx(x - 2 * s, y, z - 2 * s, x + 2 * s, y + s, z + 2 * s, frame); Bx(x - 1.5 * s, y + s, z - 1.5 * s, x + 1.5 * s, y + 4.6 * s, z + 1.5 * s, light); foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) Bx(x + i * 1.8 * s - 0.4, y + s, z + j * 1.8 * s - 0.4, x + i * 1.8 * s + 0.4, y + 4.6 * s, z + j * 1.8 * s + 0.4, frame); L(x, y + 4.6 * s, z, new[] { 0, 2.6 * s, 1.8 * s, 0.9 * s, 2.4 * s, 0.9 * s }, frame); }
        void Paper(double x, double y, double z, double r, double h, byte c, byte rib) { x = Low(x); z = Mid(z); L(x, y, z, new[] { 0, r * 0.55, 0.9, r * 0.55, 1, r * 0.72, h * 0.3, r, h * 0.7, r, h - 1, r * 0.72, h - 0.9, r * 0.55, h, r * 0.55 }, c, 0, (yy, t) => yy < 1 || yy > h - 1 ? black : Mod((int)Floor(yy / Max(1, Px)), 3) == 0 ? rib : c); }
        /// <summary>A roll of cloth or carpet lying along z (0) or x (1), or standing (2).</summary>
        void Roll_(double x, double y, double z, double r, double l, int way, byte c, byte end) { if (way == 2) { L(x, y, z, new[] { 0, r, l, r }, c, 0, (yy, t) => c); L(x, y + l - Px, z, new[] { 0, r * 0.55, Px, r * 0.55 }, end); return; } double m = Mid(y + r); if (way == 0) { R(x, m, z - l / 2, x, m, z + l / 2, r, r, c, true); R(x, m, z - l / 2 - 0.1, x, m, z - l / 2 + 0.6, r * 0.5, r * 0.5, end, true); } else { R(x - l / 2, m, z, x + l / 2, m, z, r, r, c, true); foreach (int e in new[] { -1, 1 }) R(x + e * l / 2 - 0.5, m, z, x + e * l / 2 + 0.5, m, z, r * 1.02, r * 1.02, end, true); } }

        void Put(string k, double x, double y, double z, int i)
        {
            x = Low(x); z = Mid(z); double p = Px;
            switch (k)
            {
                // bread
                case "loaf": Half(x, y, z, 3.8, 3.4, 3.2, crust, (dx, dy, dz) => dy > 1.1 && Frac((dx + dz * 0.5) / 2.6 + 0.2) < 0.4 ? tan : crust); break;
                case "tin": Bx(x - 3, y, z - 2, x + 3, y + 2.6, z + 2, tan); Half(x, y + 2, z, 3.6, 2.2, 2.6, crust); break;
                case "batons": Basket(x, y, z, 3, 5, null, i); for (int q = 0; q < 6; q++) { double an = q * PI / 3 + 0.4, dx = Cos(an), dz = Sin(an); R(x + dx * 1.2, y + 1.5, z + dz * 1.2, x + dx * 2.6, y + 10 + q % 3, z + dz * 2.2, 1, 0.95, q % 2 == 0 ? crust : g.C(0xd59a55)); } break;
                case "braid": for (int q = -2; q <= 2; q++) Half(x + q * 1.5, y, z + (q % 2 == 0 ? 0.6 : -0.7), 1.7, 2.8, 2.1, q % 2 == 0 ? crust : tan); break;
                case "pretzel": Bx(x - 0.5, y, z, x + 0.5, y + 3, z + 1, D[0]); Bx(x - 2, y, z - 1.5, x + 2, y + 1, z + 2, D[1]); Pic(x, y + 2, z - 1, 1.4, ".###.###./##.###.##/#...#...#/#..###..#/##.#.#.##/.###.###./..#####..", c => crust); break;
                case "croissants": foreach (int q in new[] { -1, 1 }) { double cx = x + q * 1.9; Half(cx, y, z, 1.5, 2.2, 2, crust); Half(cx - 0.3, y, z - 1.6, 1, 1.4, 1.2, tan); Half(cx - 0.3, y, z + 1.6, 1, 1.4, 1.2, tan); } Half(x, y + 1.6, z, 2.6, 2, 1.5, tan); break;
                case "pie": L(x, y, z, new[] { 0, 2.8, 1.6, 3.8 }, grey); F(x - 3.6, y + 1.4, z - 3.6, x + 3.6, y + 2.6, z + 3.6, (xx, yy, zz) => { double q = Sq(xx - x) + Sq(zz - z); return q > 12.6 ? 0 : q > 7.6 ? crust : Mod((int)Floor(xx - x + 0.5), 2) == 0 || Mod((int)Floor(zz - z + 0.5), 2) == 0 ? tan : red; }); break;
                case "buns": for (int q = 0; q < 5; q++) { double an = q * PI / 2 + PI / 4; Half(x + (q < 4 ? 1.9 * Sign(Cos(an)) : 0), y + (q < 4 ? 0 : 2), z + (q < 4 ? 1.8 * Sign(Sin(an)) : 0), 1.9, 2.4, 1.9, q % 2 == 0 ? crust : tan); } break;
                // cakes
                case "cake": L(x, y, z, new[] { 0, 2, 0.8, 1.8, 0.9, 0.7, 2, 0.7, 2.1, 3.9, 3, 3.9 }, white); { byte m = Hue(i + 7), b = i % 2 == 0 ? brown : tan; L(x, y + 3, z, new[] { 0, 3.3, 5, 3.3 }, b, 0, (yy, t) => yy > 3.6 || yy > 2.9 && Sin(t * 5) > 0 ? m : yy > 2 && yy < 2.7 ? cream : b); for (int q = 0; q < 6; q++) O(x + 2.2 * Cos(q * PI / 3), y + 8.6, z + 2.2 * Sin(q * PI / 3), 0.8, m == red ? white : red); } break;
                case "cupcakes": Bx(x - 3.8, y, z - 3.4, x + 3.8, y + 0.9, z + 3.4, white); for (int q = 0; q < 4; q++) { double cx = x + (q % 2 * 2 - 1) * 1.9, cz = z + (q / 2 * 2 - 1) * 1.7; byte m = new[] { pink, white, brown1, sky }[Mod(q + i, 4)]; L(cx, y + 0.9, cz, new[] { 0, 1.1, 1.8, 1.5 }, tan); L(cx, y + 2.7, cz, new[] { 0, 1.6, 1.2, 1.3, 2.2, 0.6 }, m); Bx(cx - 0.4, y + 4.8, cz - 0.4, cx + 0.4, y + 5.6, cz + 0.4, red); } break;
                case "donuts": for (int q = 0; q < 3; q++) { byte m = new[] { pink, brown, white, sky, violet }[Mod(q + i, 5)]; Ring(x + (q % 2 - 0.5) * 0.8, Mid(y + 1.2 + q * 2.2), z, 2.1, 1.3, m, tan); } break;
                case "candyjar": L(x, y, z, new[] { 0, 2.6, 1, 3, 6, 3, 7, 2.4 }, glass, 0, (yy, t) => yy > 5.4 ? glass : new[] { red1, yellow, lime, sky, pink, white }[(int)(Hash((int)Floor(yy / 1.3), (int)Floor(t * 2.4), seed + i) * 5.99)]); L(x, y + 7, z, new[] { 0, 2.7, 1.2, 2.6, 1.3, 0.8, 2.2, 0.8 }, c0); break;
                case "lollies": Bx(x - 3.8, y, z - 1.2, x + 3.8, y + 1.6, z + 1.8, D[1]); for (int q = -1; q <= 1; q++) { double cx = Low(x + q * 2.6), cy = Mid(y + 6.4 + (q == 0 ? 2.2 : 0)); Bx(cx - 0.4, y + 1.6, z, cx + 0.4, cy, z + 1, white); byte m = Hue(i + q * 2 + 4); F(cx - 1.7, cy - 1.7, z - 0.4, cx + 1.7, cy + 1.7, z + 1.1, (xx, yy, zz) => { double q2 = Sqrt(Sq(xx - cx) + Sq(yy - cy)); return q2 > 1.75 ? 0 : Sin(Atan2(yy - cy, xx - cx) * 2 + q2 * 2) > 0 ? m : white; }); } break;
                case "ginger": Bx(x - 2.6, y, z - 2, x + 2.6, y + 4, z + 2, crust); F(x - 3.6, y + 3.4, z - 2.6, x + 3.6, y + 8, z + 2.6, (xx, yy, zz) => { double e = y + 7.6 - Abs(xx - x) * 1.15 - yy; return e < 0 ? 0 : e < 1.5 ? zz < z - 1.8 || e < 0.6 ? white : brown : Abs(zz - z) < 2 ? crust : 0; }); Bx(x - 0.8, y, z - 2.4, x + 0.8, y + 2.4, z - 1.8, white); foreach (int q in new[] { -1, 1 }) Bx(x + q * 1.8 - 0.4, y + 2, z - 2.4, x + q * 1.8 + 0.4, y + 3, z - 1.8, red1); break;
                case "macarons": L(x, y, z, new[] { 0, 2.4, 0.8, 2.2 }, white); L(x, y + 0.8, z, new[] { 0, 3, 8.4, 0.7 }, pink, 0, (yy, t) => new[] { pink, lime, cream, sky, violet, tan }[(int)(Hash((int)Floor(yy / 1.5), (int)Floor((t + PI) * Max(0.6, 1.7 - yy * 0.16)), seed + i) * 5.99)]); break;
                case "honeycomb": Bx(x - 3.8, y, z - 2.6, x + 3.8, y + 0.9, z + 2.6, W[1]); F(x - 3, y + 0.9, z - 1.4, x + 3, y + 6.4, z + 1.4, (xx, yy, zz) => { int row = (int)Floor(yy / 1.6); return Frac((xx + row % 2 * 0.95) / 1.9) < 0.42 ? gold : row % 3 == 0 && Hash((int)Floor((xx + row % 2) / 1.9), row, seed) > 0.4 ? glow1 : glow; }); break;
                // cheese
                case "wheel": { byte rind = new[] { gold, orange, red, cream }[Mod(i, 4)]; F(x - 3.8, y, z - 3.8, x + 3.8, y + 3, z + 3.8, (xx, yy, zz) => { double dx = xx - x, dz = zz - z, q = Sqrt(dx * dx + dz * dz), an = Abs(Atan2(dx, -dz) - 0.35); if (q > 3.8 || an < 0.42 && q > 0.3) return 0; return an < 0.42 + 1.1 * p / Max(0.8, q) ? cream : q > 3.8 - 1.1 * Max(1, p) || yy > y + 3 - p * 1.01 ? rind : cream; }); break; }
                case "cheeses": for (int q = 0; q < 3; q++) L(x, y + q * 2.3, z, new[] { 0, 3.5 - q * 0.6, 0.6, 3.7 - q * 0.6, 1.7, 3.7 - q * 0.6, 2.3, 3.5 - q * 0.6 }, new[] { gold, cream, red, orange, white }[Mod(q + i, 5)]); break;
                case "wedge": F(x - 3.8, y, z - 2, x + 3.8, y + 4, z + 3, (xx, yy, zz) => { double hw = 3.8 * (1 - (zz - z + 2) / 6.2); if (Abs(xx - x) > hw) return 0; bool hole = Sq(xx - x - 1.6) + Sq(yy - y - 2.5) < 0.8 || Sq(xx - x + 1.5) + Sq(yy - y - 1.4) < 1 || Sq(xx - x + 2.6) + Sq(yy - y - 3) < 0.5; return hole && zz < z - 1 ? straw1 : yy > y + 4 - p * 1.01 ? gold1 : yellow; }); break;
                case "edam": for (int q = 0; q < 4; q++) O(x + (q == 3 ? 0 : (q - 1) * 2.6), Mid(y + (q == 3 ? 4.6 : 1.9)), z + (q == 1 ? 1 : q == 3 ? 0.3 : -0.3), 2, q == 3 ? orange : red); break;
                case "goat": Bx(x - 3.8, y, z - 2.4, x + 3.8, y + 0.9, z + 2.4, W[1]); for (int q = 0; q < 6; q++) L(x + (q < 3 ? (q - 1) * 2.4 : q < 5 ? (q - 3.5) * 2.4 : 0), y + 0.9 + (q < 3 ? 0 : q < 5 ? 1.7 : 3.4), z, new[] { 0, 1.2, 1.7, 1.2 }, q % 2 == 0 ? white : cream); break;
                // fish and meat
                case "crab": { byte c = g.C(0xc9472e), d = g.C(0xe06a48); Half(x, y + 0.6, z, 2.8, 2, 2, c, (dx, dy, dz) => dy > 1.3 ? d : c); foreach (int q in new[] { -1, 1 }) { R(x + q * 2.4, y + 1.2, z - 1, x + q * 3.6, y + 1.6, z - 2.2, 0.8, 0.8, c); O(x + q * 3.3, y + 1.8, z - 3, 1.2, d, 1, 1.3); for (int j = 0; j < 3; j++) R(x + q * 2, y + 1.2, z + j * 0.9 - 0.4, x + q * 3.9, y + 0.5, z + j * 1.5 - 0.4, 0.4, 0.4, c); Bx(x + q * 0.9 - 0.3, y + 2, z - 1.9, x + q * 0.9 + 0.3, y + 3, z - 1.2, black); } break; }
                case "salmon": { byte s = g.C(0x8fa0ac), pk = g.C(0xe58a72); Bx(x - 5, y, z - 2.4, x + 5, y + 0.9, z + 2.4, W[1]); F(x - 5, y + 0.9, z - 2, x + 5, y + 4.6, z + 2, (xx, yy, zz) => { double t = (xx - x) / 5, w = Sqrt(Max(0, 1 - Sq(t * 0.96))) * (t < 0 ? 1 + t * 0.35 : 1); if (Abs(yy - y - 2.7) > 1.9 * w || Abs(zz - z) > 1.7 * w) return t < -0.72 && Abs(yy - y - 2.7) < (-t - 0.62) * 5.4 && Abs(zz - z) < 0.6 ? s : 0; return t > 0.62 && t < 0.72 && yy > y + 2.6 && yy < y + 3.9 && Abs(zz - z) > 0.8 ? black : t > -0.1 && t < 0.08 ? pk : yy < y + 2 ? white : s; }); break; }
                case "lobster": { byte c = g.C(0xb03a28), d = g.C(0xd0583c); for (int q = 0; q < 5; q++) O(x, y + 1.3, z + 2.4 - q * 1, 1.5 - (4 - q) * 0.05, q % 2 == 0 ? c : d, 1.2, 0.9); foreach (int q in new[] { -1, 1 }) { R(x + q, y + 1, z - 1.6, x + q * 2.8, y + 1.2, z - 2, 0.6, 0.6, c); O(x + q * 3, y + 1.4, z - 2.6, 1.1, d, 1, 1.3); R(x + q * 0.6, y + 1.8, z - 2.2, x + q * 1.6, y + 4.4, z - 3, 0.3, 0.3, c); } Bx(x - 1.8, y, z + 2.4, x + 1.8, y + 1.4, z + 3.4, c); break; }
                case "octopus": { byte c = g.C(0xa8586a), d = g.C(0xc97a86); O(x, y + 4, z + 0.4, 2.3, c, 2.7, 2.2); for (int q = 0; q < 7; q++) { double an = q * 2 * PI / 7 + 0.2; R(x + Sin(an), y + 1.8, z - Cos(an), x + 3 * Sin(an), y + 0.7, z - 2.8 * Cos(an), 0.9, 0.6, d); } foreach (int q in new[] { -1, 1 }) Bx(x + q * 1.1 - 0.4, y + 3.4, z - 2.4, x + q * 1.1 + 0.4, y + 4.4, z - 1.4, white); break; }
                case "ham": Bx(x - 4.4, y, z - 2.6, x + 4.4, y + 0.9, z + 2.6, W[1]); F(x - 4.4, y + 0.9, z - 2.5, x + 4, y + 6, z + 2.5, (xx, yy, zz) => { double t = (xx - x + 2.4) / 6, r = t < 0 ? 2.4 : 2.4 - 1.7 * t * t, q = Sqrt(Sq(yy - y - 3.2) + Sq(zz - z)); if (xx < x - 2.4 - 0.7 || q > r) return 0; return xx < x - 2.4 + p * 0.4 ? q < 0.7 ? white : q > r - 0.8 ? cream : red1 : crust; }); R(x + 3, y + 3.2, z, x + 4.6, y + 3.2, z, 0.7, 0.7, white); break;
                case "roast": L(x, y, z, new[] { 0, 3, 0.9, 4 }, white); Half(x, y + 0.9, z, 2.4, 3.2, 3, crust); foreach (int q in new[] { -1, 1 }) { O(x + q * 2.1, y + 2, z - 1.2, 1.2, brown1, 1.2, 1.6); Bx(x + q * 2.2 - 0.4, y + 2.4, z - 3.6, x + q * 2.2 + 0.4, y + 3.2, z - 2.4, white); } for (int q = 0; q < 6; q++) Bx(x + 3 * Cos(q * PI / 3) - 0.4, y + 0.9, z + 3 * Sin(q * PI / 3) - 0.4, x + 3 * Cos(q * PI / 3) + 0.4, y + 1.6, z + 3 * Sin(q * PI / 3) + 0.4, green); break;
                case "steaks": Bx(x - 4, y, z - 2.6, x + 4, y + 0.9, z + 2.6, W[1]); for (int q = 0; q < 3; q++) F(x - 3.4 + q * 2.6, y + 0.9, z - 2.2, x - 1.7 + q * 2.6, y + 4.4, z + 2.2, (xx, yy, zz) => Sq((zz - z) / 2.2) + Sq((yy - y - 2.4) / 1.9) > 1 ? 0 : Sq((zz - z) / 2.2) + Sq((yy - y - 2.4) / 1.9) > 0.55 && yy > y + 2 ? white : q % 2 == 0 ? red : red1); break;
                case "salami": { byte c = g.C(0x7f3029), d = g.C(0xb0584a); for (int q = 0; q < 5; q++) { double cx = x + (q < 3 ? (q - 1) * 2.5 : (q - 3.5) * 2.5), cy = Mid(y + (q < 3 ? 1.2 : 3.2)); R(cx, cy, z - 2.6, cx, cy, z + 2.8, 1.25, 1.25, c); R(cx, cy, z - 3.6, cx, cy, z - 2.8, 1.2, 1.2, q % 2 == 0 ? d : cream, true); } break; }
                case "links": { byte c = g.C(0x9c4436), d = g.C(0xb0584a); for (int q = 0; q < 14; q++) { double an = q * 0.95, r = q < 7 ? 2.8 : q < 11 ? 1.7 : 0.6; O(x + r * Cos(an), y + 0.9 + (q < 7 ? 0 : q < 11 ? 1.2 : 2.3), z + r * Sin(an), 1.25, q % 2 == 0 ? c : d, 1, 1.2); } break; }
                case "hen": { byte c = i % 2 == 0 ? white : crust, d = i % 2 == 0 ? cream : brown; L(x, y, z, new[] { 0, 3.2, 1.6, 3.8 }, straw, 0, (yy, t) => Sin(t * 9 + yy * 3) > 0.2 ? straw : straw1); O(x - 0.3, y + 3.4, z, 2.9, c, 2.1, 2.1); O(x - 0.6, y + 3.6, z - 1.5, 1.9, d, 1.1, 0.9); R(x - 2.4, y + 4, z, x - 3.8, y + 6.2, z, 1.2, 0.9, d); R(x + 1.6, y + 4, z, x + 2.3, y + 6.6, z, 1.4, 1.2, c); Bx(x + 3.4, y + 6.2, z - 0.4, x + 4.4, y + 7, z + 0.4, orange); Bx(x + 1.4, y + 7.6, z - 0.4, x + 3.2, y + 8.8, z + 0.4, red); Bx(x + 2.6, y + 4.8, z - 0.4, x + 3.4, y + 6, z + 0.4, red); foreach (int q in new[] { -1, 1 }) Bx(x + 2.5, y + 6.9, z + q * 1.1 - 0.4, x + 3.1, y + 7.5, z + q * 1.1 + 0.4, black); break; }
                case "eggbox": Bx(x - 3.8, y, z - 2.8, x + 3.8, y + 1.6, z + 2.8, tan); for (int q = 0; q < 6; q++) O(x + (q % 3 - 1) * 2.5, y + 2, z + (q / 3 - 0.5) * 2.7, 1.1, q % 2 == 0 ? white : cream, 1.4, 1.1); break;
                // jars and bottles
                case "honey": Jar(x + 2, y, z, 1.8, 5, glow1, c0); Jar(x - 2, y, z + 0.6, 1.8, 5, glow, c0); Jar(x, y, z - 2.2, 1.5, 3.6, glow1, s0); break;
                case "jams": for (int q = 0; q < 3; q++) Jar(x + (q - 1) * 2.7, y, z + (q == 1 ? 0.8 : -0.8), 1.4, 4.4, new[] { red, violet, orange, lime, g.C(0x7d2430) }[Mod(q + i, 5)], q % 2 == 0 ? c0 : s0); break;
                case "skep": L(x, y, z, new[] { 0, 3.4, 2, 3.6, 4.6, 3, 6.4, 1.8, 7.4, 0.6, 8, 0.7 }, straw, 0, (yy, t) => Mod((int)Floor(yy / Max(1, p)), 2) == 0 ? straw : straw1); Bx(x - 0.9, y, z - 3.9, x + 0.9, y + 1.8, z - 2.8, black); break;
                case "honeypot": L(x, y, z, new[] { 0, 1.8, 1.8, 3.1, 3.8, 3.1, 5, 2.3, 5.4, 2.6 }, clay); L(x, y + 5, z, new[] { 0, 2, 0.8, 1.9 }, glow1); R(x, y + 5.6, z, x - 2.2, y + 9, z + 0.6, 0.5, 0.5, tan); break;
                case "bottles": for (int q = 0; q < 3; q++) Bottle(x + (q - 1) * 2.6, y, z + (q == 1 ? 0.9 : -0.9), 1.25, 8 + (q + i) % 2, new[] { g.C(0x2f5a38), g.C(0x4a1f2a), g.C(0x5a3a20), g.C(0xa8b87a) }[Mod(q + i, 4)], q % 2 == 0 ? cream : white); break;
                case "cask": { Bx(x - 3, y, z - 2.8, x + 3, y + 1.4, z - 1.8, D[1]); Bx(x - 3, y, z + 1.8, x + 3, y + 1.4, z + 2.8, D[1]); double cy = Mid(y + 4); F(x - 3.4, cy - 3.4, z - 3.6, x + 3.4, cy + 3.4, z + 3.6, (xx, yy, zz) => { double r = 3.4 - 0.6 * Sq((zz - z) / 3.6), q = Sqrt(Sq(xx - x) + Sq(yy - cy)); if (q > r) return 0; if (zz < z - 3.6 + p * 1.01 && q < r - 0.9) return Mod((int)Floor((xx - x) / 1.6 + 20.5), 2) == 0 ? W[1] : W[2]; return Abs(Abs(zz - z) - 2.4) < 0.5 || zz < z - 3 ? iron : Sin(Atan2(yy - cy, xx - x) * 7) > 0 ? W[0] : W[2]; }); Bx(x - 0.5, cy - 2.2, z - 5, x + 0.5, cy - 1.2, z - 3.4, gold); Bx(x - 0.5, cy - 1.2, z - 4.8, x + 0.5, cy, z - 4, gold); break; }
                case "mugs": foreach (int q in new[] { -1, 1 }) { double cx = Low(x + q * 1.9); bool beer = (i + q) % 4 != 0; L(cx, y, z, new[] { 0, 1.5, 4, 1.5 }, beer ? glow1 : W[0], 0, (yy, t) => yy < 1 ? grey : beer ? glow1 : Abs(yy - 2.6) < 0.5 ? iron : W[0]); O(cx, y + 4.2, z, 1.7, white, 1, 1.7); Bx(cx + q * 2.2 - 0.5, y + 1, z - 0.5, cx + q * 2.2 + 0.5, y + 3.4, z + 0.5, beer ? glass : W[2]); } break;
                case "jug": Vessel(x, y, z, clay, cream, 0, 1.8, 2.6, 3, 4.6, 2.6, 6.4, 1.3, 8, 1.8); R(x + 2.6, y + 3.4, z, x + 3.4, y + 5.4, z, 0.5, 0.5, clay); R(x + 3.4, y + 5.4, z, x + 1.4, y + 7.2, z, 0.5, 0.5, clay); break;
                case "grapes": L(x, y, z, new[] { 0, 1.6, 0.6, 0.8, 1.4, 0.8, 2, 3.6 }, gold); for (int q = 0; q < 16; q++) { double an = q * 2.4, r = 2.8 * (1 - q / 19.0); O(x + r * Cos(an), y + 2.4 + q * 0.2, z + r * Sin(an), 0.95, q % 3 == 0 ? g.C(0x5b3f7f) : violet); } R(x + 2, y + 2.6, z - 1.6, x + 3.6, y + 0.9, z - 2.6, 0.9, 0.8, violet); break;
                // spices, tea
                case "spice": Bowl(x, y, z, 3.6, new[] { "paprika", "turmeric", "herbdust", "saffron", "cumin", "sumac", "ginger", "indigo" }[Mod(i, 8)], i); break;
                case "spicejars": foreach (int q in new[] { -1, 1 }) Jar(x + q * 2, y, z + q * 0.5, 1.6, 5.4, Of(new[] { "turmeric", "paprika", "herbdust", "sumac", "cumin" }[Mod(i + q + 1, 5)]).C[1], gold); break;
                case "cinnamon": for (int q = 0; q < 6; q++) R(x + (q < 3 ? (q - 1) * 1.8 : q < 5 ? (q - 3.5) * 1.8 : 0), Mid(y + 0.9 + (q < 3 ? 0 : q < 5 ? 1.5 : 3)), z - 3, x + (q < 3 ? (q - 1) * 1.8 : q < 5 ? (q - 3.5) * 1.8 : 0), Mid(y + 0.9 + (q < 3 ? 0 : q < 5 ? 1.5 : 3)), z + 3, 0.95, 0.95, q % 2 == 0 ? brown1 : brown); Bx(x - 2.8, y, z - 0.5, x + 2.8, y + 2.4, z + 0.5, red); break;
                case "scales": { L(x, y, z, new[] { 0, 2, 0.9, 1.8, 1, 0.6, 9, 0.6, 10, 0.8 }, gold); Bx(x - 3.6, y + 8, z - 0.5, x + 3.6, y + 9, z + 0.5, gold); foreach (int q in new[] { -1, 1 }) { double cx = Low(x + q * 3.6), cy = y + 3.4 + (q > 0 ? 0.9 : 0); Bx(cx - 0.4, cy, z - 0.4, cx + 0.4, y + 8, z + 0.4, gold1); L(cx, cy - 0.9, z, new[] { 0, 1.2, 1, 1.9 }, gold); O(cx, cy + 0.6, z, 1, q > 0 ? iron : Of("turmeric").C[1], 0.8, 1); } break; }
                case "mortar": L(x, y, z, new[] { 0, 1.8, 0.8, 1.9, 1, 1.3, 1.8, 2, 4.6, 2.8 }, stone, 0); L(x, y + 4.6 - p, z, new[] { 0, 2, p, 2 }, green1); R(x, y + 4, z, x - 2.4, y + 8, z + 0.6, 0.7, 0.9, stone1); break;
                case "teapot": { byte c = i % 2 == 0 ? white : clay, d = i % 2 == 0 ? blue : gold; L(x, y, z, Smooth(new[] { 0, 1.8, 1.8, 2.8, 3.6, 2.5, 4.6, 1.4 }), c, 0, (yy, t) => Abs(yy - 2.4) < 0.6 && Sin(t * 5) > -0.2 ? d : c); O(x, y + 5.2, z, 0.9, d); R(x + 2.4, y + 1.8, z, x + 4, y + 4.4, z, 0.8, 0.5, c); Hoop(x - 2.9, Mid(y + 2.6), z, 1.3, 0.5, c); break; }
                case "tins": for (int q = 0; q < 3; q++) { double cx = x + (q == 2 ? 0 : (q * 2 - 1) * 2), cy = y + (q == 2 ? 3.6 : 0); byte c = new[] { green1, red, gold, blue, black }[Mod(q + i, 5)]; Bx(cx - 1.7, cy, z - 1.6, cx + 1.7, cy + 3.6, z + 1.6, c); Bx(cx - 1.1, cy + 0.9, z - 1.9, cx + 1.1, cy + 2.4, z - 1.2, cream); } break;
                case "herbpot": Pot(x, y, z, 2.6, 3.6); Bush(x, y + 3.6, z, 3, 3.4, 0, i); break;
                default: Put2(k, x, y, z, i); break;
            }
        }

        void Put2(string k, double x, double y, double z, int i)
        {
            double p = Px;
            switch (k)
            {
                // flowers
                case "potplant": Pot(x, y, z, 2.4, 3.6); Bush(x, y + 3.6, z, 3.2, 3.6, 7, i); break;
                case "tulips": Pot(x, y, z, 2.3, 3.4); for (int q = 0; q < 6; q++) { double an = q * 2.4 + i, r = q == 0 ? 0 : 2.3, fx = Low(x + r * Cos(an)), fz = Mid(z + r * Sin(an)), h = y + 8 + q % 3; R(x + r * 0.4 * Cos(an), y + 3, z + r * 0.4 * Sin(an), fx, h, fz, 0.4, 0.4, green1); L(fx, h, fz, new[] { 0, 0.8, 1, 1.3, 2.6, 1.1 }, Hue(i)); } for (int q = 0; q < 4; q++) R(x, y + 3.2, z, x + 2.4 * Cos(q * PI / 2 + 0.6), y + 6.4, z + 2.4 * Sin(q * PI / 2 + 0.6), 0.6, 0.4, green); break;
                case "roses": Vessel(x, y, z, i % 2 == 0 ? blue : white, 0, 0, 1.4, 1.6, 2, 3.4, 1.4, 4.6, 1.8); Bush(x, y + 4.4, z, 3.2, 3.4, 9, new[] { 0, 6, 7, 2 }[Mod(i, 4)]); break;
                case "sun": Pot(x, y, z, 2.4, 3.4); foreach (int q in new[] { -1, 1 }) { double cx = Low(x + q * 1.7), cy = Mid(y + 9 + (q > 0 ? 2.4 : 0)); R(x + q * 0.6, y + 3, z, cx, cy, z, 0.5, 0.5, green1); F(cx - 2.6, cy - 2.6, z - 1.4, cx + 2.6, cy + 2.6, z + 0.4, (xx, yy, zz) => { double r = Sqrt(Sq(xx - cx) + Sq(yy - cy)), an = Atan2(yy - cy, xx - cx); return r < 1.3 ? brown : zz > z - 0.6 && r < 2.6 && (r < 2 || Sin(an * 8) > -0.2) ? yellow : 0; }); R(cx, y + 5.4, z, cx + q * 1.4, y + 6.4, z - 1, 0.7, 0.4, green); } break;
                case "lavender": Pot(x, y, z, 2.3, 3.4); Half(x, y + 3.4, z, 2.6, 2.2, 2.6, green); for (int q = 0; q < 8; q++) { double an = q * 2.4, r = q == 0 ? 0 : 1.3 + q % 2 * 1.1, fx = x + r * Cos(an), fz = z + r * Sin(an); R(fx * 1.0, y + 4, fz, fx, y + 7, fz, 0.4, 0.4, green1); R(fx, y + 6.6, fz, fx + 0.3 * Cos(an), y + 9.6 + q % 2, fz, 0.8, 0.5, q % 2 == 0 ? violet : g.C(0x8f6fb8)); } break;
                case "cactus": Pot(x, y, z, 2.2, 3.2); R(x, y + 3, z, x, y + 9, z, 1.6, 1.5, green1); foreach (int q in new[] { -1, 1 }) { R(x, y + 5 + q * 0.6, z, x + q * 3, y + 5 + q * 0.6, z, 0.8, 0.8, green1); R(x + q * 3, y + 5 + q * 0.6, z, x + q * 3, y + 8 + q * 0.6, z, 0.9, 0.8, green1); } Bloom(x, y + 10.4, z, 1.3, pink); break;
                case "bouquet": L(x, y, z, new[] { 0, 0.9, 1.6, 0.8, 5.4, 3 }, i % 2 == 0 ? white : pink); Bx(x - 1.4, y + 1.4, z - 1.4, x + 1.4, y + 2.2, z + 1.4, c0); Bush(x, y + 5.2, z, 3, 2.8, 0, i); for (int q = 0; q < 9; q++) { double an = q * 2.4, r = 2.7 * Sqrt((q + 0.3) / 9); Bloom(x + r * Cos(an), y + 7.8 - r * 0.45, z + r * Sin(an), 1.2, Hue(i + q % 3)); } break;
                // pottery
                case "amphora": Vessel(x, y, z, clay, black, 0, 0.9, 1.4, 1.4, 5, 3, 7.4, 2.4, 9, 1, 11, 1, 12, 1.7); foreach (int q in new[] { -1, 1 }) { R(x + q * 1.2, y + 10.4, z, x + q * 2.8, y + 9.4, z, 0.5, 0.5, clay); R(x + q * 2.8, y + 9.4, z, x + q * 2.3, y + 7, z, 0.5, 0.5, clay); } break;
                case "vase": Vessel(x, y, z, new[] { blue, white, clay, green1, violet }[Mod(i, 5)], new[] { white, blue, black, gold, gold1 }[Mod(i, 5)], 0, 1.5, 2.6, 2.8, 5, 2.7, 7.6, 1.2, 9, 1.8); break;
                case "plate": { byte b = new[] { white, clay, sky }[Mod(i, 3)], e = new[] { blue, cream, white }[Mod(i, 3)]; double cy = Mid(y + 4.4); Bx(x - 2.4, y, z - 0.6, x + 2.4, y + 0.9, z + 2, D[1]); F(x - 3.8, cy - 3.8, z, x + 3.8, cy + 3.8, z + 1.2, (xx, yy, zz) => { double r = Sqrt(Sq(xx - x) + Sq(yy - cy)); return r > 3.8 ? 0 : r > 3 || r > 1.5 && r < 2.3 && Sin(Atan2(yy - cy, xx - x) * 6) > 0 || r < 1 ? e : b; }); break; }
                case "bowls": for (int q = 0; q < 3; q++) L(x, y + q * 1.7, z, new[] { 0, 1.6, 0.6, 1.8, 2.4, 3.4 - q * 0.15 }, new[] { white, sky, clay, cream }[Mod(q + i, 4)]); L(x, y + 5.8 - p, z, new[] { 0, 2.5, p, 2.5 }, D[1]); break;
                case "crock": L(x, y, z, new[] { 0, 2.4, 1.4, 3.3, 4.4, 3.3, 5.6, 2.8 }, brown1, 0, (yy, t) => yy > 3.6 ? cream : brown1); L(x, y + 5.6, z, new[] { 0, 3, 0.8, 2.8, 0.9, 0.8, 2, 0.9 }, brown1); break;
                // cloth, carpets, furs
                case "folded": for (int q = 0; q < 5; q++) { byte c = Hue(q + i); Bx(x - 3.4 + q % 2 * 0.4, y + q * 1.6, z - 2.4, x + 3.4 - q % 2 * 0.4, y + q * 1.6 + 1.6, z + 2.4, c); Bx(x - 3.2, y + q * 1.6 + 0.6, z - 2.5, x + 2.2, y + q * 1.6 + 0.9, z - 1.8, q % 2 == 0 ? white : cream); } break;
                case "bolts": Bx(x - 2.6, y + 1.2, z - 2.6, x + 2.6, y + 3.2, z + 2.6, brown); Bx(x - 1.2, y + 3, z - 2.6, x + 1.2, y + 5.2, z + 2.6, brown); for (int q = 0; q < 6; q++) Roll_(x + (q < 3 ? (q - 1) * 2.7 : q < 5 ? (q - 3.5) * 2.7 : 0), y + (q < 3 ? 0 : q < 5 ? 2.3 : 4.6), z, 1.35, 6.6, 0, Hue(q + i), cream); break;
                case "bolt": Roll_(x, y, z + 0.8, 1.9, 7.6, 1, Hue(i), cream); Bx(x - 3.4, y, z - 2.6, x + 3.4, y + 0.9, z + 0.8, Hue(i)); break;
                case "spools": for (int q = 0; q < 4; q++) { double cx = x + (q % 2 * 2 - 1) * 1.8, cz = z + (q / 2 * 2 - 1) * 1.6; L(cx, y, cz, new[] { 0, 1.5, 0.8, 1.5, 0.9, 1.1, 3.4, 1.1, 3.5, 1.5, 4.2, 1.5 }, tan, 0, (yy, t) => yy > 0.9 && yy < 3.4 ? Hue(q + i) : tan); } break;
                case "dummy": L(x, y, z, new[] { 0, 2, 0.9, 1.8, 1, 0.6, 3, 0.6 }, D[0]); F(x - 3.6, y + 3, z - 2.2, x + 3.6, y + 12, z + 2.2, (xx, yy, zz) => { double h = yy - y - 3, r = h < 3 ? 3.2 - h * 0.35 : h < 7 ? 2.15 + (h - 3) * 0.32 : 3.4 - (h - 7) * 1.1; return Sq((xx - x) / r) + Sq((zz - z) / (r * 0.62)) > 1 ? 0 : Abs(h - 2.8) < 0.6 ? gold : Abs(xx - x) < 0.6 && zz < z ? cream : Hue(i); }); O(x, y + 12.6, z, 1, tan); break;
                case "rugs": Bx(x - 2.4, y, z - 3, x + 2.4, y + 2.4, z + 3, brown); Bx(x - 1, y + 2.2, z - 3, x + 1, y + 5, z + 3, brown); for (int q = 0; q < 3; q++) { double cx = x + (q < 2 ? (q * 2 - 1) * 2 : 0), cy = Mid(y + (q < 2 ? 1.9 : 5.2)); byte c = new[] { g.C(0x8f2f30), blue, green1, g.C(0xa8562f) }[Mod(q + i, 4)], e = new[] { gold, cream, tan }[Mod(q, 3)]; F(cx - 1.95, cy - 1.95, z - 3.8, cx + 1.95, cy + 1.95, z + 3.8, (xx, yy, zz) => { double r = Sqrt(Sq(xx - cx) + Sq(yy - cy)); return r > 1.95 ? 0 : zz < z - 3.2 ? Mod((int)Floor(r / Max(0.9, p)), 2) == 0 ? e : c : Abs(Abs(zz - z) - 2.2) < 0.5 || Abs(zz - z) < 0.6 ? e : c; }); } break;
                case "cushion": { byte c = Hue(i); F(x - 3.6, y, z - 2.8, x + 3.6, y + 3.6, z + 2.8, (xx, yy, zz) => { double q = Pow(Abs((xx - x) / 3.7), 3) + Pow(Abs((zz - z) / 2.9), 3) + Sq((yy - y - 1.7) / 1.9); return q > 1 ? 0 : Abs(yy - y - 1.6) < 0.5 ? gold : Abs(xx - x) + Abs(zz - z) < 1.5 ? gold1 : c; }); foreach (int q in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) Bx(x + q * 3.5 - 0.5, y + 0.9, z + j * 2.6 - 0.5, x + q * 3.5 + 0.5, y + 2.2, z + j * 2.6 + 0.5, gold); break; }
                case "slippers": foreach (int q in new[] { -1, 1 }) { double cx = Low(x + q * 1.9); byte c = Hue(i); Half(cx, y, z + 0.6, 1.5, 1.9, 3, c); Bx(cx - 0.7, y + 1, z + 0.8, cx + 0.7, y + 2.2, z + 2.6, brown); R(cx, y + 0.9, z - 2.2, cx, y + 2.4, z - 3.4, 0.7, 0.4, gold); } break;
                case "pelt": Half(x, y, z, 3.8, 2.4, 3, i % 2 == 0 ? brown1 : grey, (dx, dy, dz) => { double t = Noise((dx + 20) / 1.4, (dz * 0.5 + dy + 20) / 2.2, seed + i); return i % 2 == 0 ? t > 0.55 ? brown : brown1 : t > 0.55 ? stone2 : grey; }); break;
                case "boots": foreach (int q in new[] { -1, 1 }) { double cx = Low(x + q * 1.9); byte c = i % 2 == 0 ? brown : black; Bx(cx - 1.4, y + 0.8, z - 0.6, cx + 1.4, y + 7, z + 2.2, c); Half(cx, y, z - 0.4, 1.5, 2.8, 3, c); Bx(cx - 1.5, y, z - 3, cx + 1.5, y + 0.8, z + 2.2, D[2]); Bx(cx - 1.6, y + 6, z - 0.8, cx + 1.6, y + 7.4, z + 2.4, tan); } break;
                case "bag": { byte c = i % 2 == 0 ? brown1 : g.C(0x8f4a2f), d = brown; F(x - 3.4, y, z - 1.8, x + 3.4, y + 5.4, z + 1.8, (xx, yy, zz) => Abs(xx - x) > 3.4 - Max(0, (yy - y - 4.4)) * 0.9 ? 0 : zz < z - 1 && yy > y + 2.4 ? d : c); Bx(x - 0.7, y + 1.8, z - 2.3, x + 0.7, y + 3.2, z - 1.5, gold); Hoop(x, y + 5.2, z, 2.2, 0.5, d); break; }
                case "furhat": L(x, y, z, new[] { 0, 2.9, 0.6, 3.6, 2.8, 3.6, 3.4, 2.9 }, brown1, 0, (yy, t) => Sin(t * 11 + yy * 2.4) > 0.3 ? brown : brown1); L(x, y + 3.2, z, new[] { 0, 2.9, 1.8, 2.4, 2.8, 1 }, c0); break;
                case "belts": Ring(x, y + 1, z, 2.8, 0.9, brown); Ring(x, y + 2.6, z, 2.5, 0.9, brown1); foreach (int q in new[] { 0, 1 }) Bx(x - 1, y + 0.4 + q * 1.6, z - 3.9, x + 1, y + 1.8 + q * 1.6, z - 2.9 + q * 0.3, gold); break;
                // books
                case "books": for (int q = 0; q < 4; q++) { byte c = new[] { g.C(0x8f2f30), g.C(0x2f4f7d), green1, brown, violet, black }[Mod(q * 5 + i, 6)]; double o = (q % 2 - 0.5) * 0.9; Bx(x - 3 + o, y + q * 1.9, z - 2.2, x + 3 + o, y + q * 1.9 + 1.9, z + 2.4, c); Bx(x - 2.6 + o, y + q * 1.9 + 0.5, z - 2.3, x + 3.1 + o, y + q * 1.9 + 1.4, z + 2.2, q % 2 == 0 ? c : cream); if (q % 2 == 0) foreach (int j in new[] { -1, 1 }) Bx(x + o + j * 1.6 - 0.3, y + q * 1.9, z - 2.5, x + o + j * 1.6 + 0.3, y + q * 1.9 + 1.9, z - 1.8, gold); } break;
                case "bookrow": { double cx = x - 3.8; int q = 0; while (cx < x + 3.2) { double w = 1.3 + Any(q, i) * 0.8, h = 6 + Any(q + 9, i) * 2.6; byte c = new[] { g.C(0x8f2f30), g.C(0x2f4f7d), green1, brown, violet, black, g.C(0xb08a3a) }[Mod(q * 3 + i, 7)]; Bx(cx, y, z - 2, Min(x + 3.8, cx + w), y + h, z + 2.4, c); Bx(cx, y + h - 2, z - 2.4, Min(x + 3.8, cx + w), y + h - 1.2, z - 1.8, gold); cx += w; q++; } break; }
                case "openbook": F(x - 3.8, y, z - 1.4, x + 3.8, y + 6, z + 3, (xx, yy, zz) => { double t = zz - z - (yy - y) * 0.6 + 0.8, e = Abs(xx - x); if (t < 0 || t > 1.8 || yy < y + 0.6) return yy < y + 1 && t > -1 && t < 2.4 && e < 2 ? D[1] : 0; return t > 1 || e > 3.4 ? red : e < 0.4 ? tan : Mod((int)Floor((yy - y) / Max(1, p)), 2) == 0 && e > 0.9 && e < 2.8 && t < 0.9 ? grey : cream; }); break;
                case "scrolls": for (int q = 0; q < 6; q++) { double cx = x + (q < 3 ? (q - 1) * 2.5 : q < 5 ? (q - 3.5) * 2.5 : 0), cy = Mid(y + 1.2 + (q < 3 ? 0 : q < 5 ? 2.1 : 4.2)); R(cx, cy, z - 3, cx, cy, z + 3, 1.2, 1.2, q % 2 == 0 ? cream : g.C(0xdcc890), true); R(cx, cy, z - 0.5, cx, cy, z + 0.5, 1.3, 1.3, q % 3 == 0 ? red : q % 3 == 1 ? blue : green1, true); R(cx, cy, z - 3.2, cx, cy, z - 2.7, 0.5, 0.5, brown, true); } break;
                case "globe": L(x, y, z, new[] { 0, 2, 0.9, 1.8, 1, 0.6, 2.4, 0.6 }, brown); { double cy = Mid(y + 5.2); F(x - 2.9, cy - 2.9, z - 2.9, x + 2.9, cy + 2.9, z + 2.9, (xx, yy, zz) => Sq(xx - x) + Sq(yy - cy) + Sq(zz - z) > 8 ? 0 : Noise((xx - x + 20) / 1.9, (yy - y + (zz - z) * 0.6 + 20) / 1.9, seed + 4) > 0.52 ? lime : blue); Hoop(x, cy, z, 3.3, 0.5, gold); } break;
                case "ink": L(x + 1.6, y, z, new[] { 0, 1.7, 2.2, 1.7, 2.3, 0.9, 3.2, 1 }, black); R(x + 1.6, y + 3, z, x - 0.6, y + 9.6, z + 1, 0.4, 0.8, white); Bx(x - 3.6, y, z - 2, x - 0.6, y + 0.9, z + 2, cream); Bx(x - 3, y + 0.8, z - 1.4, x - 1.4, y + 1, z + 1, black); break;
                case "map": Bx(x - 3.8, y, z - 2.6, x + 3.8, y + 0.9, z + 2.6, cream); F(x - 3, y, z - 2, x + 3, y + 1, z + 2, (xx, yy, zz) => Noise((xx - x + 30) / 1.7, (zz - z + 30) / 1.7, seed + i) > 0.55 ? lime : Abs(xx - x - zz + z) < 0.5 ? red : 0); R(x - 3.8, y + 1, z - 2.6, x - 3.8, y + 1, z + 2.6, 0.9, 0.9, tan); R(x + 3.8, y + 1, z - 2.6, x + 3.8, y + 1, z + 2.6, 0.9, 0.9, tan); break;
                case "halves": foreach (int q in new[] { -1, 1 }) { double cx = x + q * 2.7, cy = Mid(y + 2.6); F(cx - 2.7, y, z - 1.6, cx + 2.7, y + 5.4, z + 1.8, (xx, yy, zz) => { double r = Sqrt(Sq(xx - cx) + Sq(yy - cy)), m = 2.75 * Sqrt(Max(0, 1 - Sq((zz - z + 1.6) / 3.6))); if (r > m) return 0; return zz > z - 1.6 + Max(1, p) ? Sin(Atan2(yy - cy, xx - cx) * 5) > 0.3 ? green1 : green : r > 2.75 - Max(0.8, p) ? green1 : r > 2.1 && u > 1.4 ? white : Hash((int)Floor(xx * 1.1 + 50), (int)Floor(yy * 1.1), seed + 3) > 0.8 && r < 1.9 ? black : red1; }); } break;
                // potions
                case "flask": { byte c = Drink(i); double cy = Mid(y + 2.7); F(x - 2.9, y, z - 2.9, x + 2.9, y + 5.6, z + 2.9, (xx, yy, zz) => Sq(xx - x) + Sq(yy - cy) + Sq(zz - z) > 8 ? 0 : yy < y + 3.6 ? c : glass); L(x, y + 5, z, new[] { 0, 1, 2.4, 1, 2.5, 1.4, 3.2, 1.4 }, glass); L(x, y + 8.2, z, new[] { 0, 0.8, 1, 0.9 }, tan); break; }
                case "cone": L(x, y, z, new[] { 0, 3, 0.8, 3, 5, 1, 7.4, 1, 7.5, 1.4, 8, 1.4 }, Drink(i + 1), 0, (yy, t) => yy < 3.6 ? Drink(i + 1) : glass); break;
                case "phials": Bx(x - 3.8, y, z - 1.4, x + 3.8, y + 1, z + 1.4, D[1]); Bx(x - 3.8, y + 3.4, z - 1.4, x + 3.8, y + 4.2, z + 1.4, D[1]); foreach (int q in new[] { -1, 1 }) Bx(x + q * 3.6 - 0.5, y, z - 1.4, x + q * 3.6 + 0.5, y + 4.2, z + 1.4, D[0]); for (int q = 0; q < 3; q++) L(x + (q - 1) * 2.2, y + 0.9, z, new[] { 0, 0.9, 5.6, 0.9, 5.7, 1.2, 6.4, 1.2 }, glass, 0, (yy, t) => yy < 4.2 ? Drink(q + i) : glass); break;
                case "potion": Bottle(x, y, z, 2.1, 9, Drink(i + 2), cream); break;
                case "skull": { byte b = g.C(0xe6dfc8); O(x, y + 4.2, z + 0.4, 2.7, b, 2.5, 2.8); Bx(x - 1.6, y, z - 1.8, x + 1.6, y + 2.6, z + 0.8, b); foreach (int q in new[] { -1, 1 }) Bx(x + q * 1.3 - 0.4, y + 3.4, z - 2.8, x + q * 1.3 + 0.4, y + 4.8, z - 1.4, black); foreach (int q in new[] { -1, 0, 1 }) Bx(x + q * 1.3 - 0.3, y, z - 2, x + q * 1.3 + 0.3, y + 1, z - 1.4, q == 0 ? black : b); if (i % 2 == 0) { L(x, y + 6.6, z + 0.4, new[] { 0, 0.9, 2, 0.8 }, cream); Bx(x - 0.4, y + 8.6, z, x + 0.4, y + 9.8, z + 0.8, glow1); } break; }
                case "cauldron": { byte c = Drink(i); foreach (int q in new[] { -1, 0, 1 }) Bx(x + q * 2 - 0.5, y, z + (q == 0 ? 1.8 : -1.2) - 0.5, x + q * 2 + 0.5, y + 1.6, z + (q == 0 ? 1.8 : -1.2) + 0.5, iron); L(x, y + 1, z, new[] { 0, 1.8, 1.4, 3.1, 3.4, 3.2, 4.8, 2.6, 5, 3.1, 5.6, 3.1 }, iron); L(x, y + 5.6 - p, z, new[] { 0, 2.3, p, 2.3 }, c); O(x + 0.9, y + 6.8, z - 0.4, 0.9, c); O(x - 1.1, y + 6.8, z + 0.7, 0.8, c); break; }
                case "orb": L(x, y, z, new[] { 0, 2.6, 0.9, 2.4, 1.6, 1.3, 2.2, 1.9 }, gold); { double cy = Mid(y + 4.8); F(x - 2.9, cy - 2.9, z - 2.9, x + 2.9, cy + 2.9, z + 2.9, (xx, yy, zz) => Sq(xx - x) + Sq(yy - cy) + Sq(zz - z) > 8.4 ? 0 : Noise((xx - x + 9) / 1.8, (yy - y + zz - z + 9) / 1.8, seed + i) > 0.6 ? white : i % 2 == 0 ? g.C(0x8f6fc8) : sky); } break;
                case "candles": for (int q = 0; q < 3; q++) { double cx = Low(x + (q - 1) * 2.5), h = 3 + (q + i) % 3 * 1.6; L(cx, y, z + (q == 1 ? 0.8 : -0.5), new[] { 0, 1.7, 0.8, 1.5, 0.9, 1, h, 1 }, cream, 0, (yy, t) => yy < 0.9 ? gold : cream); Bx(cx - 0.4, y + h, z + (q == 1 ? 0.8 : -0.5) - 0.4, cx + 0.4, y + h + 1.4, z + (q == 1 ? 0.8 : -0.5) + 0.4, glow1); } break;
                // treasures
                case "crown": Put("cushion", x, y, z, i); L(x, y + 3, z, new[] { 0, 2.3, 1.4, 2.3 }, gold, 1); for (int q = 0; q < 6; q++) { double an = q * PI / 3 + PI / 6, cx = x + 2.2 * Cos(an), cz = z + 2.2 * Sin(an); Bx(cx - 0.5, y + 4.2, cz - 0.5, cx + 0.5, y + 6.2, cz + 0.5, gold1); Bx(cx - 0.4, y + 6.2, cz - 0.4, cx + 0.4, y + 7, cz + 0.4, q % 2 == 0 ? red : sky); } break;
                case "bust": L(x, y, z, new[] { 0, 2.8, 0.9, 2.6, 1, 1.8, 2, 2.2 }, black); F(x - 3.2, y + 2, z - 1.6, x + 3.2, y + 9, z + 1.6, (xx, yy, zz) => { double h = yy - y - 2, r = h < 3.4 ? 2.4 + h * 0.2 : 3.1 - (h - 3.4) * 1.1; r = Max(1.1, r); return Sq((xx - x) / r) + Sq((zz - z) / (0.62 * r)) > 1 ? 0 : zz < z && Abs(Sqrt(Sq(xx - x) + Sq(h - 5)) - 2.2) < 0.6 && h < 5 ? gold1 : black; }); Bx(x - 0.6, y + 4, z - 2.4, x + 0.6, y + 5.2, z - 1.4, i % 2 == 0 ? red : sky); break;
                case "casket": Bx(x - 3.6, y, z - 2.2, x + 3.6, y + 3.4, z + 2.4, D[0]); foreach (int q in new[] { -1, 0, 1 }) Bx(x + q * 2.9 - 0.5, y, z - 2.6, x + q * 2.9 + 0.5, y + 3.4, z + 2.6, gold); F(x - 3.6, y + 3, z + 1.4, x + 3.6, y + 7.4, z + 3.6, (xx, yy, zz) => zz - z > 1.6 + (yy - y - 3) * 0.2 && zz - z < 2.8 + (yy - y - 3) * 0.2 ? Abs(Abs(xx - x) - 2.9) < 0.6 ? gold : D[1] : 0); Pile("coin", x - 3, z - 1.6, x + 3, z + 1.6, y + 3, y + 7, (xx, zz) => y + 3.8 + 0.8 * (1 - Sq((xx - x) / 3)), i); O(x + 1.4, y + 5, z - 0.8, 0.9, red); O(x - 1.6, y + 5, z, 0.9, sky); break;
                case "goblet": foreach (int q in new[] { -1, 1 }) { L(x + q * 2, y, z, Smooth(new[] { 0, 1.7, 0.7, 1.4, 1.4, 0.6, 3, 0.6, 4, 1.4, 6.4, 1.8 }), q > 0 ? gold : grey, 0, (yy, t) => Abs(yy - 5) < 0.5 && Sin(t * 4) > 0 ? red : q > 0 ? gold : grey); L(x + q * 2, y + 6.4 - p, z, new[] { 0, 1.1, p, 1.1 }, g.C(0x7d2430)); } break;
                case "mirror": { double cy = Mid(y + 6); Bx(x - 2, y, z - 0.6, x + 2, y + 0.9, z + 2, gold); Bx(x - 0.5, y, z + 0.4, x + 0.5, y + 3, z + 1.4, gold); F(x - 3, cy - 3.8, z, x + 3, cy + 3.8, z + 1, (xx, yy, zz) => { double r = Sq((xx - x) / 3) + Sq((yy - cy) / 3.8); return r > 1 ? 0 : r > 0.55 ? gold : xx - x > yy - cy ? sky : glass; }); break; }
                case "ringbox": Bx(x - 3.8, y, z - 2.4, x + 3.8, y + 1.4, z + 2.4, g.C(0x3a2745)); for (int q = 0; q < 6; q++) { double cx = Low(x + (q % 3 - 1) * 2.4), cz = z + (q / 3 - 0.5) * 2.4; Bx(cx - 0.8, y + 1.4, cz - 0.5, cx + 0.8, y + 2.2, cz + 0.5, q % 2 == 0 ? gold1 : grey); Bx(cx - 0.4, y + 2.2, cz - 0.4, cx + 0.4, y + 3, cz + 0.4, new[] { red, sky, g.C(0x3fa05f), violet }[Mod(q + i, 4)]); } break;
                case "gems": Bowl(x, y, z, 3.4, "gem", i, gold); break;
                // light
                case "lantern": Lamp(x, y, z, 1.3, iron, glow); Hoop(x, y + 10, z, 1.2, 0.4, iron); break;
                case "brasslamp": Lamp(x, y, z, 1.3, gold, new[] { g.C(0xe0563f), g.C(0x4fb0c8), glow, g.C(0x7fc05a) }[Mod(i, 4)]); O(x, y + 9.8, z, 0.9, gold1); break;
                case "paper": Paper(x, y, z, 3, 8, i % 2 == 0 ? g.C(0xd8432f) : g.C(0xf6e3b0), i % 2 == 0 ? g.C(0xf07a4a) : g.C(0xffd98a)); break;
                case "oil": L(x, y, z, new[] { 0, 1.6, 0.7, 1.2, 1.2, 2.6, 2.6, 2.7, 3.4, 1.4, 4, 0.5, 5, 0.8 }, gold); R(x + 2, y + 2, z, x + 4.2, y + 3.4, z, 1, 0.6, gold); Bx(x + 4, y + 4, z - 0.4, x + 4.8, y + 5.6, z + 0.4, glow1); Hoop(x - 2.9, Mid(y + 2.4), z, 1.2, 0.4, gold1); break;
                case "candelabrum": L(x, y, z, new[] { 0, 2.2, 0.9, 1.8, 1, 0.6, 7, 0.6 }, gold); Bx(x - 3.4, y + 5, z - 0.5, x + 3.4, y + 6, z + 0.5, gold); foreach (int q in new[] { -1, 0, 1 }) { double cx = Low(x + q * 3), h = q == 0 ? 7 : 6; L(cx, y + h, z, new[] { 0, 1.2, 0.8, 1.2, 0.9, 0.7, 3.6, 0.7 }, cream, 0, (yy, t) => yy < 0.9 ? gold : cream); Bx(cx - 0.4, y + h + 3.6, z - 0.4, cx + 0.4, y + h + 5, z + 0.4, glow1); } break;
                // toys
                case "bear": { byte c = i % 2 == 0 ? brown1 : tan, d = i % 2 == 0 ? tan : cream; O(x, y + 2.8, z, 2.6, c, 2.8, 2.2); O(x, y + 2.8, z - 1.3, 1.6, d, 1.8, 1.2); O(x, Mid(y + 6.8), z, 2.2, c, 2, 2); O(x, y + 6.2, z - 1.8, 0.9, d, 0.8, 0.8); foreach (int q in new[] { -1, 1 }) { O(x + q * 1.8, y + 8.6, z, 0.95, c); O(x + q * 2, y + 1, z - 1.9, 1.2, c, 1.1, 1.5); O(x + q * 2.8, y + 3.6, z - 0.6, 1, c, 1.5, 1); Bx(x + q * 0.9 - 0.3, y + 7, z - 2.4, x + q * 0.9 + 0.3, y + 7.8, z - 1.6, black); } Bx(x - 1.2, y + 4.6, z - 2.2, x + 1.2, y + 5.6, z - 1.4, red); break; }
                case "horse": { byte c = i % 2 == 0 ? white : crust, d = Hue(i); foreach (int q in new[] { -1, 1 }) { F(x - 3.8, y, z + q * 1.4 - 0.5, x + 3.8, y + 2, z + q * 1.4 + 0.5, (xx, yy, zz) => yy - y < 0.6 + Sq((xx - x) / 3.8) * 1.4 && yy - y > Sq((xx - x) / 3.8) * 1.4 - 0.7 ? red : 0); foreach (int j in new[] { -1, 1 }) R(x + j * 1.6, y + 3.6, z + q * 0.7, x + j * 2.2, y + 0.9, z + q * 1.4, 0.6, 0.5, c); } O(x, y + 4.4, z, 2.8, c, 1.6, 1.4); R(x + 1.8, y + 4.8, z, x + 2.8, y + 7.6, z, 1.2, 0.9, c); R(x + 2.6, y + 7.8, z, x + 4.2, y + 7, z, 0.9, 0.7, c); Bx(x + 0.9, y + 6, z - 0.4, x + 1.9, y + 9, z + 0.4, d); Bx(x - 0.9, y + 5.2, z - 1.6, x + 0.9, y + 6.4, z + 1.6, d); R(x - 2.6, y + 5, z, x - 3.8, y + 2.6, z, 0.6, 0.5, d); break; }
                case "doll": for (int q = 0; q < 2; q++) { double cx = x + (q == 0 ? -1.4 : 2.3), s = q == 0 ? 1 : 0.62; byte c = Hue(i + q * 3); L(cx, y, z + q * -0.8, Smooth(new[] { 0, 1.9 * s, 2.4 * s, 2.5 * s, 4.8 * s, 1.7 * s, 6.4 * s, 1.8 * s, 8.4 * s, 0.7 * s }), c, 0, (yy, t) => { double f = Abs(Atan2(-Cos(t), -Sin(t))); yy /= s; return yy > 5 && yy < 7.4 && f < 0.8 ? yy > 6.6 ? brown : g.C(0xf0cda8) : yy > 1.2 && yy < 3.8 && f < 0.7 ? Sin(yy * 3) * Cos(f * 6) > 0.2 ? red : white : c; }); } break;
                case "ball": { byte c = Hue(i), d = c == white ? red : white; double cy = Mid(y + 2.9); F(x - 3, y, z - 3, x + 3, y + 6, z + 3, (xx, yy, zz) => Sq(xx - x) + Sq(yy - cy) + Sq(zz - z) > 8.6 ? 0 : Abs(yy - cy) > 2.3 ? gold : Sin(Atan2(zz - z, xx - x) * 3 + (yy - cy) * 0.35) > 0 ? c : d); break; }
                case "drum": L(x, y, z, new[] { 0, 3.2, 1, 3.2, 1.1, 2.9, 4, 2.9, 4.1, 3.2, 5, 3.2 }, c0, 0, (yy, t) => yy < 1 || yy > 4 ? gold : Abs(Frac(t * 4 / PI + 10) - (yy - 1) / 3) < 0.2 ? gold1 : Hue(i)); L(x, y + 5 - p, z, new[] { 0, 2.6, p, 2.6 }, cream); R(x - 2.4, y + 5.4, z - 1, x + 2.4, y + 5.4, z + 0.6, 0.4, 0.4, brown1); break;
                case "ship": F(x - 3.8, y, z - 1.6, x + 3.8, y + 2.6, z + 1.6, (xx, yy, zz) => { double e = 2.6 + (yy - y) * 0.45; return Abs(xx - x) > e || Abs(zz - z) > 1.6 * Sqrt(Max(0, 1 - Sq((xx - x) / (e + 0.4)))) ? 0 : yy > y + 1.8 ? cream : Hue(i); }); R(x, y + 2, z, x, y + 9.4, z, 0.4, 0.4, brown); F(x - 3.4, y + 3.6, z - 0.4, x + 3.4, y + 9, z + 0.4, (xx, yy, zz) => { double h = yy - y - 3.6; return xx - x > 0.5 && xx - x < 3.4 - h * 0.6 || x - xx > 0.5 && x - xx < 2.6 - h * 0.6 ? Mod((int)Floor(h / 1.6), 2) == 0 ? white : c0 : 0; }); Bx(x - 1.4, y + 9, z - 0.4, x + 0.2, y + 10, z + 0.4, red); break;
                case "pinwheel": { double cy = Mid(y + 8); Bx(x - 1.4, y, z - 0.9, x + 1.4, y + 1, z + 1.4, D[1]); R(x, y, z + 0.6, x, cy, z + 0.6, 0.4, 0.4, brown1); F(x - 3, cy - 3, z - 0.6, x + 3, cy + 3, z + 0.4, (xx, yy, zz) => { double r = Sqrt(Sq(xx - x) + Sq(yy - cy)), an = Atan2(yy - cy, xx - x) * 2 / PI + 8, f = Frac(an); return r < 0.7 ? gold : r < 3 * (1 - f * 0.55) && f < 0.8 ? new[] { red, yellow, blue, green }[Mod((int)Floor(an), 4)] : 0; }); break; }
                case "blocks": for (int q = 0; q < 6; q++) { double cx = x + (q < 3 ? (q - 1) * 2.6 : q < 5 ? (q - 3.5) * 2.6 : 0), cy = y + (q < 3 ? 0 : q < 5 ? 2.6 : 5.2); byte c = new[] { red, blue, yellow, green, orange, violet }[Mod(q + i, 6)]; Bx(cx - 1.3, cy, z - 1.3, cx + 1.3, cy + 2.6, z + 1.3, c); Bx(cx - 0.5, cy + 0.9, z - 1.5, cx + 0.5, cy + 1.8, z - 1, white); } break;
                case "train": Bx(x - 3.8, y + 1, z - 1.4, x + 3.8, y + 2.2, z + 1.4, black); R(x + 0.2, y + 3.6, z, x + 3.4, y + 3.6, z, 1.5, 1.5, c0, true); Bx(x - 3.6, y + 2.2, z - 1.6, x - 0.6, y + 6, z + 1.6, green1); Bx(x - 4, y + 6, z - 2, x - 0.2, y + 7, z + 2, red); Bx(x - 2.7, y + 4, z - 1.9, x - 1.5, y + 5.2, z - 1.4, yellow); L(x + 2.4, y + 5, z, new[] { 0, 0.6, 1.2, 0.6, 1.3, 1.1, 2.4, 1.1 }, black); foreach (int q in new[] { -1, 0, 1 }) foreach (int j in new[] { -1, 1 }) Bx(x + q * 2.5 - 1, y, z + j * 1.9 - 0.5, x + q * 2.5 + 1, y + 2, z + j * 1.9 + 0.5, red); break;
                case "castle": Bx(x - 3, y, z - 1.4, x + 3, y + 3.6, z + 1.8, stone1); Bx(x - 0.9, y, z - 1.8, x + 0.9, y + 2.2, z - 1.2, brown); foreach (int q in new[] { -1, 1 }) { L(x + q * 2.8, y, z, new[] { 0, 1.4, 5.4, 1.4 }, stone1); L(x + q * 2.8, y + 5.4, z, new[] { 0, 1.8, 3, 0.3 }, q > 0 ? red : blue); } foreach (int q in new[] { -1, 0, 1 }) Bx(x + q * 1.2 - 0.3, y + 3.6, z - 1.4, x + q * 1.2 + 0.3, y + 4.4, z - 0.6, stone1); break;
                // tools and copper
                case "kettle": { byte c = i % 2 == 0 ? g.C(0xb8693a) : iron; L(x, y, z, Smooth(new[] { 0, 2.6, 1.4, 3.1, 3.6, 2.6, 4.8, 1.3 }), c); O(x, y + 5.2, z, 0.8, black); R(x + 2.4, y + 2, z, x + 4.2, y + 4.8, z, 0.7, 0.5, c); Hoop(x, y + 5.4, z, 2.4, 0.4, black); break; }
                case "coppers": { byte c = g.C(0xb8693a), d = g.C(0xd08a52); for (int q = 0; q < 3; q++) L(x - 0.4, y + q * 1.8, z, new[] { 0, 2.8 - q * 0.6, 2.2, 3.1 - q * 0.6 }, q % 2 == 0 ? c : d); R(x + 2.4, y + 1.4, z, x + 4.6, y + 1.8, z, 0.5, 0.5, iron); L(x - 0.4, y + 5.8 - p, z, new[] { 0, 1, p, 1 }, iron); break; }
                case "bucket": L(x, y, z, new[] { 0, 2.2, 5.4, 3 }, W[0], Th, (yy, t) => Abs(yy - 1.4) < 0.5 || Abs(yy - 4.2) < 0.5 ? iron : Sin(t * 8) > 0 ? W[0] : W[2]); Hoop(x, y + 5.2, z, 3, 0.4, iron); break;
                case "rope": for (int q = 0; q < 3; q++) Ring(x, y + 0.9 + q * 1.6, z, 2.6 - q * 0.2, 0.95, q % 2 == 0 ? tan : straw1); break;
                case "anvil": Bx(x - 2, y, z - 1.8, x + 2, y + 1.2, z + 1.8, iron); Bx(x - 1.1, y + 1.2, z - 1.1, x + 1.1, y + 3, z + 1.1, iron); Bx(x - 3, y + 3, z - 1.5, x + 1.8, y + 5.2, z + 1.5, iron); R(x + 1.6, y + 4.4, z, x + 4.4, y + 4.8, z, 1.1, 0.5, iron); R(x - 2.4, y + 5.8, z, x + 1.2, y + 5.8, z - 0.6, 0.4, 0.4, brown1); Bx(x + 0.6, y + 5.2, z - 1.6, x + 2, y + 6.8, z + 0.6, grey); break;
                case "toolbox": Bx(x - 3.6, y, z - 1.8, x + 3.6, y + 2.6, z + 1.8, W[1]); foreach (int q in new[] { -1, 1 }) Bx(x + q * 3.4 - 0.5, y, z - 0.6, x + q * 3.4 + 0.5, y + 5.6, z + 0.6, W[0]); Bx(x - 3.6, y + 5, z - 0.5, x + 3.6, y + 5.9, z + 0.5, W[2]); R(x - 1.8, y + 2, z - 1, x - 2.2, y + 6.4, z - 1, 0.5, 0.5, brown1); Bx(x - 3.4, y + 6, z - 1.6, x - 1, y + 7.4, z - 0.4, grey); Bx(x + 0.6, y + 2.4, z + 0.6, x + 2.4, y + 7, z + 1.2, grey); Bx(x + 1, y + 7, z + 0.6, x + 2, y + 8.6, z + 1.2, red); break;
                case "horseshoes": foreach (int q in new[] { -1, 1 }) F(x + q * 2 - 1.9, y, z - 0.4, x + q * 2 + 1.9, y + 4.6, z + 0.6, (xx, yy, zz) => { double dx = xx - x - q * 2, dy = yy - y - 2.6, r = Sqrt(dx * dx + (dy > 0 ? dy * dy : 0)); return r < 1.95 && r > 0.85 ? Abs(dx) > 1 && Abs(dy) < 0.5 ? black : grey : 0; }); break;
                // masks and hats on stands
                case "venice": Stand_(x, y, z); { byte m = i % 2 == 0 ? white : gold; Pic(x, y + 2.6, z - 1.2, 1.6, "f.......f/ff.....ff/.mmmmmmm./mmmmmmmmm/m##mmm##m/mm#mmm#mm/.mmmgmmm./...ggg...", c => c == 'f' ? Hue(i) : c == '#' ? black : c == 'g' ? gold1 : m, 0.9); } break;
                case "oni": Stand_(x, y, z); { byte m = i % 2 == 0 ? red : g.C(0x3f6a8f); Pic(x, y + 2.6, z - 1.2, 1.8, ".g.....g./.g.....g./.mmmmmmm./mmmmmmmmm/m##mmm##m/mmymmmymm/.mmmmmmm./.w#####w./.mwwwwwm./...mmm...", c => c == 'g' ? gold1 : c == '#' ? black : c == 'y' ? yellow : c == 'w' ? white : m, 0.86); } break;
                case "drama": Stand_(x, y, z); Pic(x, y + 2.6, z - 1.2, 1.5, ".mmmmmmm./mmmmmmmmm/m##mmm##m/m##mmm##m/mmmmmmmmm/" + (i % 2 == 0 ? "m#mmmmm#m/mm#####mm" : "mm#####mm/m#mmmmm#m") + "/.mmmmmmm./...mmm...", c => c == '#' ? black : i % 2 == 0 ? gold : white, 0.9); break;
                case "tophat": L(x, y, z, new[] { 0, 3.8, 0.9, 3.8, 1, 2.4, 6.4, 2.7 }, black, 0, (yy, t) => yy > 1 && yy < 2.4 ? c0 : black); break;
                case "witch": { byte c = i % 2 == 0 ? g.C(0x3f3350) : black; L(x, y, z, new[] { 0, 3.9, 0.9, 3.9, 1, 2.6, 4, 1.7, 6.6, 1 }, c, 0, (yy, t) => yy > 1 && yy < 2.2 ? gold : c); R(x, y + 6.4, z, x - 1.6, y + 9, z, 1, 0.5, c); break; }
                case "strawhat": L(x, y, z, new[] { 0, 3.9, 0.9, 3.8, 1, 2.4, 2.6, 2.3, 3.4, 1.6 }, straw, 0, (yy, t) => yy > 1 && yy < 1.9 ? red : Sin(t * 10) > 0 ? straw : straw1); break;
                case "jester": Stand_(x, y, z); O(x, y + 4.6, z, 2, white, 2, 1.8); foreach (int q in new[] { -1, 1 }) { byte c = q > 0 ? c0 : s0; R(x + q * 0.9, y + 6.4, z, x + q * 3, y + 8.6, z, 1.4, 0.8, c); R(x + q * 3, y + 8.6, z, x + q * 4, y + 6.8, z, 0.8, 0.5, c); O(x + q * 4, y + 6, z, 0.8, gold1); Bx(x + q * 0.9 - 0.3, y + 4.8, z - 2.2, x + q * 0.9 + 0.3, y + 5.6, z - 1.2, black); } Bx(x - 0.8, y + 3.4, z - 2.1, x + 0.8, y + 3.9, z - 1.2, red); break;
                // yatai
                case "ramen": L(x, y, z, new[] { 0, 1.4, 0.8, 1.6, 3, 3.4 }, red, 0, (yy, t) => yy > 2 && Sin(t * 8) > 0.4 ? white : red); L(x, y + 3 - p, z, new[] { 0, 2.8, p, 2.8 }, g.C(0xd99a4a)); O(x + 1, y + 3.2, z + 0.6, 1.1, white, 0.7, 0.8); Bx(x - 1.8, y + 2.8, z - 0.6, x - 0.6, y + 3.8, z + 1, green); Bx(x - 0.2, y + 2.8, z - 1.8, x + 1.4, y + 3.6, z - 0.8, pink); foreach (int q in new[] { 0, 1 }) R(x - 3.4, y + 3.4, z + q - 0.8, x + 3.6, y + 4, z + q * 0.6 - 1.4, 0.3, 0.3, brown1); break;
                case "sushi": Bx(x - 3.8, y + 0.8, z - 2, x + 3.8, y + 1.7, z + 2, W[1]); foreach (int q in new[] { -1, 1 }) Bx(x + q * 2.4 - 0.5, y, z - 1.8, x + q * 2.4 + 0.5, y + 0.8, z + 1.8, D[0]); for (int q = 0; q < 6; q++) { double cx = Low(x + (q % 3 - 1) * 2.4), cz = z + (q / 3 - 0.5) * 2; Bx(cx - 0.9, y + 1.7, cz - 0.7, cx + 0.9, y + 2.6, cz + 0.7, white); Bx(cx - 0.9, y + 2.6, cz - 0.7, cx + 0.9, y + 3.4, cz + 0.7, new[] { g.C(0xe58a68), red, orange, black }[Mod(q + i, 4)]); } break;
                case "sake": Bottle(x + 1.4, y, z, 1.5, 7, white, c0); foreach (int q in new[] { 0, 1 }) L(x - 1.8, y, z + q * 2.4 - 1.4, new[] { 0, 0.8, 1.6, 1.1 }, white); break;
                case "skewers": Bx(x - 3.8, y, z - 2, x + 3.8, y + 1.8, z + 2, iron); Bx(x - 3, y + 1.6, z - 1.4, x + 3, y + 2, z + 1.4, glow1); for (int q = 0; q < 4; q++) { double cx = Low(x + (q - 1.5) * 1.9); Bx(cx - 0.3, y + 2, z - 3.2, cx + 0.3, y + 2.8, z + 2, tan); foreach (int j in new[] { -1, 0, 1 }) O(cx, y + 2.6, z + j * 1.3, 0.85, j == 0 ? green : crust); } break;
                default: Bx(x - 2, y, z - 2, x + 2, y + 4, z + 2, red); break;
            }
        }
        void Stand_(double x, double y, double z) { L(x, y, z + 0.6, new[] { 0, 2, 0.9, 1.8, 1, 0.6, 5, 0.6 }, D[0]); }

        // ---- what hangs ----
        /// <summary>Hangs from a bar at the height y (its underside).</summary>
        void Dangle(string k, double x, double y, double z, int i)
        {
            x = Low(x); z = Mid(z); void Hook(double l) => Bx(x - 0.3, y - l - 0.8, z - 0.4, x + 0.3, y + 0.5, z + 0.4, iron);
            switch (k)
            {
                case "sausage": { byte c = g.C(0x9c4436), d = g.C(0xb0584a); Hook(1); foreach (int q in new[] { -1, 1 }) for (int j = 0; j < 4; j++) O(x + q * (1 + 0.35 * j), y - 1.8 - j * 2.1, z, 0.95, j % 2 == 0 ? c : d, 1.35, 0.95); O(x, y - 9, z, 1.6, c, 0.9, 0.9); break; }
                case "ham": Hook(1.6); R(x, y - 1.4, z, x, y - 3, z, 0.6, 0.7, white); R(x, y - 3, z, x + 0.4, y - 7.4, z, 1.1, 2.2, crust); O(x + 0.4, y - 8, z, 2.2, brown1, 1.4, 2); break;
                case "salami": Hook(1); foreach (int q in new[] { -1, 1 }) { R(x + q * 1.5, y - 1.6, z, x + q * 1.5, y - 7.4 - q, z, 1.1, 1.2, g.C(0x7f3029)); Bx(x + q * 1.5 - 1.2, y - 4.4, z - 1.2, x + q * 1.5 + 1.2, y - 3.8, z + 1.2, white); } Bx(x - 1.5, y - 1.2, z - 0.4, x + 1.5, y - 0.6, z + 0.4, white); break;
                case "goose": { Hook(1); R(x, y - 1, z, x + 0.5, y - 5, z, 0.6, 0.8, crust); O(x, y - 7.6, z, 1.9, crust, 2.8, 1.8); foreach (int q in new[] { -1, 1 }) R(x + q * 1.2, y - 9.2, z, x + q * 1.6, y - 11.4, z, 0.6, 0.4, orange); break; }
                case "fish": Hook(1.4); { byte s = i % 2 == 0 ? g.C(0xa8b4bc) : g.C(0xb0925c); F(x - 1.6, y - 11, z - 0.8, x + 1.6, y - 1, z + 0.8, (xx, yy, zz) => { double t = (y - 5.6 - yy) / 4.4, w = 1.6 * Sqrt(Max(0, 1 - t * t)); if (yy < y - 9.4) return Abs(xx - x) < (y - 9 - yy) * 0.9 + 0.3 && Abs(zz - z) < 0.6 ? s : 0; return Abs(xx - x) > w || Abs(zz - z) > w * 0.6 ? 0 : t < -0.6 && t > -0.8 ? black : xx < x - w * 0.3 ? white : s; }); } break;
                case "garlic": Hook(1); for (int j = 0; j < 5; j++) foreach (int q in new[] { -1, 1 }) O(x + q * 0.95, y - 1.8 - j * 1.8, z + (j % 2 - 0.5) * 0.4, 1, q * (j % 2 * 2 - 1) > 0 ? white : cream); break;
                case "onions": Hook(1); for (int j = 0; j < 5; j++) foreach (int q in new[] { -1, 1 }) O(x + q * 1, y - 1.9 - j * 1.9, z, 1.1, q * (j % 2 * 2 - 1) > 0 ? crust : g.C(0xd59a55)); break;
                case "peppers": Hook(1); for (int j = 0; j < 7; j++) R(x, y - 1 - j * 1.2, z, x + (j % 2 * 2 - 1) * 1.8, y - 2.4 - j * 1.2, z, 0.7, 0.5, j % 3 == 0 ? red1 : red); break;
                case "herb": Hook(1); { byte c = new[] { green, violet, green1, straw, lime }[Mod(i, 5)]; R(x, y - 1, z, x, y - 3.4, z, 0.8, 0.9, green1); Bx(x - 1.1, y - 3.4, z - 1.1, x + 1.1, y - 2.6, z + 1.1, tan); F(x - 2, y - 8.6, z - 1.6, x + 2, y - 3.2, z + 1.6, (xx, yy, zz) => { double h = y - 3.2 - yy, r = 0.8 + h * 0.26; return Sq(xx - x) + Sq(zz - z) > r * r || h > 4.2 + 1.2 * Hash((int)Floor((xx - x) * 1.1 + 9), (int)Floor(zz - z + 9), i) ? 0 : Mod((int)Floor(xx - x + 0.5) + (int)Floor(h / 1.6), 3) == 0 ? green1 : c; }); break; }
                case "lantern": Hook(1.4); Lamp(x, y - 1.4 - 7, z, 1, iron, glow); break;
                case "brass": Hook(1.4); Lamp(x, y - 1.4 - 7, z, 1, gold, new[] { g.C(0xe0563f), g.C(0x4fb0c8), glow, g.C(0x7fc05a) }[Mod(i, 4)]); break;
                case "paper": Hook(1); Paper(x, y - 8.4, z, 2.6, 7.6, i % 2 == 0 ? g.C(0xd8432f) : g.C(0xf6e3b0), i % 2 == 0 ? g.C(0xf07a4a) : g.C(0xffd98a)); Bx(x - 0.3, y - 10, z - 0.4, x + 0.3, y - 8.4, z + 0.4, gold); break;
                case "pan": Hook(1); Bx(x - 0.5, y - 4.4, z - 0.4, x + 0.5, y - 0.9, z + 0.4, iron); { byte c = i % 2 == 0 ? g.C(0xb8693a) : iron, d = i % 2 == 0 ? g.C(0xd08a52) : g.C(0x5f636b); double r = 2.2 + i % 3 * 0.4, cy = y - 4 - r; F(x - r, cy - r, z - 0.6, x + r, cy + r, z + 0.9, (xx, yy, zz) => { double q = Sqrt(Sq(xx - x) + Sq(yy - cy)); return q > r ? 0 : q > r - 0.9 ? d : zz > z ? c : 0; }); } break;
                case "pot": Hook(1.6); Hoop(x, y - 3.4, z, 1.9, 0.4, iron); L(x, y - 8, z, Smooth(new[] { 0, 1.6, 1.4, 2.5, 3.4, 2.4, 4.6, 2 }), g.C(0xb8693a)); break;
                case "ladle": Hook(0.6); R(x, y - 0.6, z, x, y - 6.4, z, 0.4, 0.4, grey); O(x, y - 7.2, z, 1.3, grey, 1, 1.1); break;
                case "horseshoe": Hook(1); F(x - 1.9, y - 5.4, z - 0.4, x + 1.9, y - 0.8, z + 0.4, (xx, yy, zz) => { double dx = xx - x, dy = yy - y + 2.8, r = Sqrt(dx * dx + (dy > 0 ? dy * dy : 0)); return r < 1.95 && r > 0.9 ? grey : 0; }); break;
                case "saw": Hook(1); F(x - 1.8, y - 9.6, z - 0.3, x + 1.8, y - 0.8, z + 0.3, (xx, yy, zz) => { double h = y - 0.8 - yy; return h < 2.8 ? Abs(xx - x) < 1.6 && !(Abs(xx - x) < 0.6 && Abs(h - 1.4) < 0.6) ? brown1 : 0 : xx - x > -1.4 && xx - x < 1.5 - h * 0.12 + (Mod((int)Floor(h), 2) == 0 ? 0.4 : 0) ? grey : 0; }); break;
                case "cloth": { byte c = Hue(i), d = i % 2 == 0 ? white : gold; F(x - 2.6, y - 10.4, z - 0.9, x + 2.6, y + 0.4, z + 0.9, (xx, yy, zz) => { double f = 0.45 * Sin((xx - x) * 1.7); return Abs(zz - z - f) > Max(0.5, 0.52 * p1) ? 0 : yy < y - 9.4 ? d : Abs(yy - y + 8) < 0.5 ? d : c; }); break; }
                case "carpet": { byte c = new[] { g.C(0x8f2f30), blue, green1, g.C(0xa8562f) }[Mod(i, 4)], d = new[] { gold, cream, tan }[Mod(i, 3)]; F(x - 3.4, y - 12.4, z - 0.5, x + 3.4, y + 0.4, z + 0.5, (xx, yy, zz) => { double e = 3.4 - Abs(xx - x), h = yy - y + 12.4; if (h < 1) return Mod((int)Floor(xx - x + 0.5), 2) == 0 ? cream : 0; double m = Abs(xx - x) + Abs(Frac((h - 1) / 5.6) * 5.6 - 2.8); return e < 0.9 || h < 2 ? d : m < 0.9 ? cream : m < 2.2 ? d : c; }); break; }
                case "fur": { byte c = new[] { brown1, grey, crust, white }[Mod(i, 4)], d = new[] { brown, stone2, brown1, cream }[Mod(i, 4)]; Pic(x, y - 12, z - 0.5, 1.2, "..#.../..##../.####./######/######/.####./.####./.####./######/######/#.##.#/..##..", q => c, 1); F(x - 1, y - 8, z - 0.6, x + 1, y - 2, z + 0.4, (xx, yy, zz) => d); break; }
                case "bag": Hook(1); Hoop(x, y - 3, z, 1.9, 0.4, brown); F(x - 2.4, y - 9, z - 1, x + 2.4, y - 4, z + 1, (xx, yy, zz) => zz < z && yy > y - 6.6 ? brown : i % 2 == 0 ? brown1 : g.C(0x8f4a2f)); Bx(x - 0.5, y - 7.4, z - 1.5, x + 0.5, y - 6.2, z - 0.8, gold); break;
                case "grape": Hook(1); for (int q = 0; q < 14; q++) { double t = q / 14.0, r = 1.8 * (1 - t * 0.85), an = q * 2.4; O(x + r * Cos(an), y - 1.8 - t * 5.4, z + r * 0.8 * Sin(an), 0.95, i % 2 == 0 ? q % 3 == 0 ? g.C(0x5b3f7f) : violet : q % 3 == 0 ? g.C(0xb5cf6a) : lime); } Bx(x - 1.4, y - 1.6, z - 0.5, x + 1.4, y - 0.8, z + 0.5, green1); break;
                case "banana": Hook(1); for (int j = 0; j < 3; j++) for (int q = -1; q <= 1; q++) { R(x, y - 1.4 - j * 1.7, z, x + q * 1.8, y - 2.4 - j * 1.7, z - 0.7, 0.7, 0.8, q == 0 ? yellow : g.C(0xe0b030)); R(x + q * 1.8, y - 2.4 - j * 1.7, z - 0.7, x + q * 2, y - 4.4 - j * 1.7, z - 0.5, 0.8, 0.5, q == 0 ? yellow : g.C(0xe0b030)); } break;
                case "pretzel": Hook(2.2); Pic(x, y - 8, z - 0.6, 1.2, ".###.###./##.###.##/#...#...#/#..###..#/##.#.#.##/.###.###./..#####..", c => crust, 0.95); break;
                case "ring": Hook(1); Hoop(x, y - 3.6, z, 2.2, 0.95, i % 2 == 0 ? crust : tan); break;
                case "wreath": Hook(1); F(x - 3.4, y - 7.6, z - 0.9, x + 3.4, y - 0.8, z + 0.9, (xx, yy, zz) => { double q = Sqrt(Sq(xx - x) + Sq(yy - y + 4.2)), an = Atan2(yy - y + 4.2, xx - x); return Sq(q - 2.5) + Sq(zz - z) > 0.85 ? 0 : Sin(an * 7) > 0.75 && zz < z ? Hue(i) : Sin(an * 11) > 0.2 ? green : green1; }); Bx(x - 1, y - 7.8, z - 1.2, x + 1, y - 6.4, z - 0.6, red); break;
                case "basket": Hook(1); Hoop(x, y - 3.4, z, 2.4, 0.4, straw1); L(x, y - 6.4, z, new[] { 0, 1.8, 3, 2.7 }, straw, 0, (yy, t) => Mod((int)Floor(yy) + (int)Floor(t * 3), 2) == 0 ? straw : straw1); Bush(x, y - 3.4, z, 2.6, 2, 6, i); break;
                case "amulet": Hook(0.6); foreach (int q in new[] { -1, 1 }) R(x, y - 0.6, z, x + q * 1.3, y - 3.4, z, 0.3, 0.3, gold); foreach (int q in new[] { -1, 1 }) R(x + q * 1.3, y - 3.4, z, x, y - 5.4, z, 0.3, 0.3, gold); O(x, y - 6, z, 1.1, new[] { red, sky, g.C(0x3fa05f), violet }[Mod(i, 4)], 1.1, 0.7); break;
                case "puppet": Hook(0.8); Bx(x - 2.4, y - 1.4, z - 0.4, x + 2.4, y - 0.8, z + 0.4, brown1); foreach (int q in new[] { -1, 1 }) Bx(x + q * 2 - 0.3, y - 6, z - 0.4, x + q * 2 + 0.3, y - 1.4, z + 0.4, cream); O(x, y - 4, z, 1.3, g.C(0xf0cda8)); L(x, y - 3.4, z, new[] { 0, 1.4, 1.8, 0.4 }, Hue(i)); Bx(x - 0.3, y - 2, z - 0.4, x + 0.3, y - 1.2, z + 0.4, cream); Bx(x - 1.3, y - 8, z - 0.8, x + 1.3, y - 5, z + 0.8, Hue(i)); foreach (int q in new[] { -1, 1 }) { Bx(x + q * 0.8 - 0.5, y - 10.6, z - 0.5, x + q * 0.8 + 0.5, y - 8, z + 0.5, Hue(i + 3)); Bx(x + q * 1.7 - 0.6, y - 6.6, z - 0.5, x + q * 1.7 + 0.6, y - 5.6, z + 0.5, Hue(i)); } break;
                case "bird": Hook(1); { byte c = gold; L(x, y - 9.4, z, new[] { 0, 2.8, 1, 2.8 }, c); F(x - 2.8, y - 8.4, z - 2.8, x + 2.8, y - 1, z + 2.8, (xx, yy, zz) => { double h = yy - y + 8.4, r = h < 4.4 ? 2.7 : 2.7 * Sqrt(Max(0, 1 - Sq((h - 4.4) / 3))), q = Sqrt(Sq(xx - x) + Sq(zz - z)); return q > r || q < r - Max(0.9, p1) ? 0 : Mod((int)Floor((Atan2(zz - z, xx - x) + PI) / (2 * PI) * 16), 2) == 0 || Abs(h - 4.2) < 0.5 ? c : 0; }); O(x, y - 6.4, z, 1.2, i % 2 == 0 ? yellow : sky, 1.3, 1.2); } break;
                case "mask": Hook(2.4); Pic(x, y - 7.6, z - 0.8, 1.3, i % 3 == 0 ? ".mmmmm./mmmmmmm/m##m##m/mm#m#mm/.mmgmm./..ggg.." : i % 3 == 1 ? "g.....g/.mmmmm./mm#m#mm/mmmmmmm/.w###w./..mmm.." : ".mmmmm./mmmmmmm/m##m##m/mmmmmmm/mm###mm/.mmmmm.", c => c == '#' ? black : c == 'g' ? gold1 : c == 'w' ? white : i % 3 == 0 ? white : i % 3 == 1 ? red : gold, 0.95); break;
                case "bell": Hook(1); L(x, y - 6, z, new[] { 0, 2.4, 0.8, 2.2, 1, 1.7, 3.6, 1.3, 4.6, 0.6, 5, 0.6 }, gold); Bx(x - 0.4, y - 7, z - 0.4, x + 0.4, y - 6, z + 0.4, iron); break;
                case "sign": Hook(0.8); Bx(x - 2.6, y - 4.6, z - 0.4, x + 2.6, y - 0.8, z + 0.6, W[1]); Bx(x - 1.6, y - 3.2, z - 0.7, x + 1.6, y - 2.2, z, D[0]); break;
                case "mushrooms": Hook(1); for (int j = 0; j < 6; j++) L(x + (j % 2 - 0.5) * 0.6, y - 2.6 - j * 1.5, z, new[] { 0, 1.5, 0.9, 1.2 }, j % 2 == 0 ? brown1 : tan); break;
                case "canes": Hook(2.6); foreach (int q in new[] { -1, 1 }) { F(x + q * 1.6 - 1.8, y - 8, z - 0.5, x + q * 1.6 + 1.8, y - 0.8, z + 0.5, (xx, yy, zz) => { double dx = (xx - x - q * 1.6) * q, dy = yy - y + 2.6, r = Sqrt(dx * dx + dy * dy); return dy > 0 ? r < 1.75 && r > 0.75 ? Mod((int)Floor(dx - dy), 3) == 0 ? white : red : 0 : dx < -0.7 && dx > -1.75 ? Mod((int)Floor(yy), 3) == 0 ? white : red : 0; }); } break;
                case "tea": Hook(1); foreach (int q in new[] { -1, 0, 1 }) Bx(x + q * 1.4 - 0.6, y - 3.4 - (q == 0 ? 1 : 0), z - 0.6, x + q * 1.4 + 0.6, y - 1, z + 0.6, new[] { green1, red, gold }[q + 1]); break;
                default: Hook(1.4); Lamp(x, y - 8.4, z, 1, iron, glow); break;
            }
        }
        double p1 => Px;

        // ---- which goods lie, hang and stand where ----
        // t: tray, w: basket, n: single fruit; on the ground s: sack, b: basket, c: crate, o: open barrel, k: keg, i: a few of them, r: a big single thing, f: bucket of flowers, l: rolls in a basket
        static readonly string[] Lie = { "",
            "t:apple loaf wheel t:carrot honey jug t:potato cake books t:grape vase cheeses", "t:apple t:orange t:pear t:lemon t:grape t:peach t:banana t:plum t:greenapple t:pomegranate t:mango t:whitegrape", "t:tomato t:cabbage t:carrot t:cucumber t:potato t:pepper t:eggplant t:corn t:onion t:beet t:radish t:redcabbage", "n:pumpkin halves n:gourd t:pumpkins n:watermelon n:pumpkin n:melon", "t:strawberry t:blueberry w:cherry t:raspberry t:gooseberry w:blackberry t:cranberry t:cherry t:currant",
            "t:cep t:walnut t:chanterelle t:hazelnut t:champignon t:chestnut t:russula", "loaf batons buns pretzel t:roll braid tin croissants pie t:bun", "cake cupcakes candyjar donuts t:cookie macarons lollies pie ginger t:candy t:truffle", "wheel wedge cheeses edam goat", "t:fish crab t:salmon lobster t:oyster t:perch octopus t:shrimp salmon t:crabs", "ham t:steak salami roast t:sausage links steaks", "t:egg hen eggbox t:brownegg hen roast w:egg",
            "honey skep jams honeypot honeycomb candles", "bottles cask jug mugs goblet grapes", "spice spice scales spice spicejars spice cinnamon mortar spice", "tulips potplant roses lavender bouquet sun cactus", "herbpot tins t:tea teapot mortar t:hop spicejars lavender t:redtea", "vase plate amphora bowls teapot jug crock", "bolts folded spools dummy bolt t:yarn", "rugs cushion brasslamp slippers cushion", "pelt boots bag furhat belts",
            "books openbook scrolls bookrow globe ink map", "flask phials skull cone cauldron potion orb candles", "crown casket bust ringbox goblet gems mirror", "lantern candelabrum brasslamp oil candles paper", "bear horse doll ball drum ship pinwheel blocks train castle", "kettle anvil toolbox coppers bucket horseshoes rope", "venice oni tophat drama witch jester strawhat furhat" };
        static readonly string[] Hang = { "", "sausage herb lantern garlic pan", "banana grape", "garlic onions peppers", "peppers garlic", "wreath herb", "mushrooms garlic", "pretzel ring", "pretzel canes", "salami ham", "fish", "sausage ham salami goose", "goose bird", "herb bell", "grape", "peppers herb garlic", "basket wreath", "herb tea", "pot bell", "cloth", "carpet brass", "fur bag", "lantern sign", "herb amulet lantern", "amulet", "lantern brass paper", "puppet", "pan ladle pot saw horseshoe", "mask" };
        static readonly string[] Stand = { "", "s:grain b:apple c:cabbage k b:potato r:jug", "c:apple b:orange i:watermelon c:pear b:lemon s:walnut", "s:potato c:cabbage b:carrot i:pumpkins s:onion c:beet", "i:pumpkin i:watermelon c:pumpkins i:gourd i:pumpkins", "b:strawberry c:cherry b:blueberry b:raspberry", "b:cep s:walnut b:chanterelle s:hazelnut c:chestnut", "s:flour b:bun s:grain r:batons b:roll", "o:candy b:cookie s:flour r:candyjar", "k r:cheeses r:wheel c:edams k", "o:fish c:oyster k o:salt b:shrimp", "k b:sausage o:salt k", "b:egg r:hen b:brownegg s:grain c:egg", "k r:skep r:honeypot k", "k r:amphora b:grape k c:whitegrape", "s:paprika s:turmeric s:cumin s:saffron s:pepperdust s:herbdust s:sumac", "f f r:sun f r:potplant", "s:tea s:redtea s:hop c:herbdust", "r:amphora r:crock r:jug r:vase r:amphora", "l r:bolts b:yarn l", "l r:rugs l r:cushion", "r:boots l r:pelt k", "r:books b:scroll r:globe c:scroll", "r:cauldron k r:skull b:cep r:orb", "r:casket k r:crown", "r:lantern b:candle r:paper r:brasslamp", "r:bear r:drum b:yarn r:horse", "r:bucket k r:anvil r:kettle o:coal", "r:tophat b:yarn r:strawhat r:witch" };
        static double Cell(string k) { switch (k[1] == ':' ? k.Substring(0, 1) : k) { case "t": return 10.6; case "w": return 9.4; case "n": return 7.4; case "salmon": case "halves": return 11.4; case "ham": case "scales": case "doll": case "ship": case "train": return 9.4; default: return 8.6; } }
        static bool High(string k) => k == "dummy" || k == "amphora" || k == "tulips" || k == "sun" || k == "candelabrum" || k == "batons" || k == "cactus" || k == "bouquet" || k == "pinwheel" || k == "lavender" || k == "hen" && false;
        void One(string k, double x, double y, double z, int i)
        {
            if (!Full(i, 11)) return;
            if (k[1] != ':') { Put(k, x, y, z, i); return; }
            string s = k.Substring(2); if (k[0] == 'n') Item(Of(s), x, y, z, i); else Basket(x, y, z, 3.9, 3.6, s, i);
        }
        /// <summary>Goods on a top between x0 and x1: trays lean to the buyer, single things stand in two rows, the back one higher.</summary>
        void Lay(double x0, double x1, double y, double z0, double z1, int salt, string list = null)
        {
            var t = (list ?? Lie[goods]).Split(' '); double w = x1 - x0, used = 0, deep = z1 - z0; var cells = new List<string>(); int at = salt * 3 + (seed - 1) * 2; bool two = deep >= 11;
            while (true) { string k = t[Mod(at + cells.Count, t.Length)]; double c = Cell(k); if (used + c > w + 2 && cells.Count > 0) break; cells.Add(k); used += c; if (cells.Count > 200) break; }
            double x = x1, grow = w / used; int no = 0;
            foreach (string k in cells)
            {
                double c = Cell(k) * grow, m = x - c / 2; int i = salt * 31 + no * 7 + seed; no++;
                if (k[0] == 't' && k[1] == ':') Tray(m - Min(c, 13) / 2 + 0.3, m + Min(c, 13) / 2 - 0.3, y, z0 + 0.4, z1 - 0.4, k.Substring(2), i, deep * 0.26, no % 3 == 2 && fill > 0.5);
                else if (!two) One(k, m, y, (z0 + z1) / 2, i);
                else
                {
                    Bx(x - c, y, z1 - 7.2, x, y + 3.4, z1 - 0.4, W[2]); Bx(x - c, y + 2.6, z1 - 7.4, x, y + 3.4, z1 - 0.4, W[1]); string b = k; for (int q = 0; q < t.Length; q++) { b = t[Mod(at + no + t.Length / 2 + q, t.Length)]; if (!(b[0] == 't' && b[1] == ':') && Cell(b) < c + 1.5 && (b != k || q == t.Length - 1)) break; }
                    if (b[0] == 't' && b[1] == ':') b = k; One(b, m, y + 3.4, z1 - 3.8, i + 3); if (Cell(k) > c + 1.5) continue; One(k, m, y, z0 + 3.6, i);
                }
                x -= c;
            }
        }
        /// <summary>One row on a shelf, nothing higher than room.</summary>
        void Shelf(double x0, double x1, double y, double z, double room, int salt)
        {
            var t = Lie[goods].Split(' '); double w = x1 - x0, x = x1; int at = salt * 5 + seed, no = 0; int m = Max(1, (int)Round(w / 9.2)); double c = w / m;
            for (int j = 0; j < m; j++) { string k = t[Mod(at + no, t.Length)]; for (int q = 0; q < t.Length && (High(k) && room < 13 || Cell(k) > c + 2); q++) { no++; k = t[Mod(at + no, t.Length)]; } no++; if (k[1] == ':') k = "w:" + k.Substring(2); One(k, x - c / 2, y, z, salt * 17 + j * 5 + seed); x -= c; }
        }
        void HangRow(double x0, double x1, double y, double z, int salt, double step = 9)
        {
            var t = Hang[goods].Split(' '); int m = Max(1, (int)Floor((x1 - x0) / step)); for (int j = 0; j < m; j++) if (Full(salt + j, 13)) Dangle(t[Mod(j + salt, t.Length)], x1 - (x1 - x0) * (j + 0.5) / m, y, z, j + salt + seed);
        }
        /// <summary>A thing drawn larger than on the counter.</summary>
        void Big(double k, Action draw) { double was = u; u *= k; draw(); u = was; }
        void Ground(string k, double x, double z, int i)
        {
            string s = k.Length > 2 ? k.Substring(2) : null;
            switch (k[0])
            {
                case 's': Sack(x, 0, z, 5, 9.4 + i % 2, s, i); break;
                case 'b': Basket(x, 0, z, 5.4, 6, s, i, i % 2 == 0); break;
                case 'c': Case(x - 6, x + 6, 0, z - 5, z + 5, 7, s == "edams" ? "yarn" : s, i); break;
                case 'o': Barrel(x, 0, z, 5.4, 12, s, i); break;
                case 'k': Barrel(x, 0, z, 5.4, 13, null, i); break;
                case 'i': { var t = Of(s); double r = t.R; Item(t, x - r * 1.02, 0, z - r * 0.3, i); Item(t, x + r * 1.04, 0, z - r * 0.5, i + 1); Item(t, x + r * 0.1, 0, z + r * 1.6, i + 2); if (i % 2 == 0) Item(t, x, r * 1.25, z + r * 0.3, i + 1); break; }
                case 'f': L(x, 0, z, new double[] { 0, 3, 7, 4 }, i % 2 == 0 ? grey : sky, Th, (yy, t) => Abs(yy - 1.4) < 0.5 || Abs(yy - 5.4) < 0.5 ? stone2 : i % 2 == 0 ? grey : sky); Bush(x, 6, z, 4.8, 3.6, 0, i); for (int q = 0; q < 12; q++) { double an = q * 2.4, r = 4.6 * Sqrt((q + 0.3) / 12); O(x + r * Cos(an), 10.4 - r * 0.55, z + r * Sin(an), 1.3, Hue(i * 3 + 1 + q % 2)); } break;
                case 'l': Basket(x, 0, z, 4.8, 6, null, i); for (int q = 0; q < 5; q++) { double an = q * 1.26, r = q == 4 ? 0 : 2.5; byte c = goods == 20 ? new[] { g.C(0x8f2f30), blue, green1, g.C(0xa8562f), gold }[q] : goods == 21 ? new[] { brown, brown1, grey, tan, crust }[q] : Hue(q + i); double h = 17 + Any(q, i) * 5; R(x + r * Cos(an), 1, z + r * Sin(an), x + r * 1.5 * Cos(an), h, z + r * 1.5 * Sin(an), 1.7, 1.7, c, true); R(x + r * 1.5 * Cos(an), h - 0.4, z + r * 1.5 * Sin(an), x + r * 1.5 * Cos(an), h + 0.4, z + r * 1.5 * Sin(an), 0.8, 0.8, cream); } break;
                default: { double q = s == "amphora" || s == "cauldron" || s == "casket" || s == "skep" ? 1.7 : s == "books" || s == "boots" || s == "tophat" ? 1.15 : 1.45; Big(q, () => Put(s, x / q, 0, z / q, i)); break; }
            }
        }
        /// <summary>Sacks, barrels and crates at the given places, the first ones matter most.</summary>
        void Around(params double[] at)
        {
            var t = Stand[goods].Split(' '); int m = (int)Round(at.Length / 2 * around + (around > 0 ? 0.3 : 0)); for (int i = 0; i < m && i < at.Length / 2; i++) Ground(t[Mod(i + seed - 1, t.Length)], at[2 * i], at[2 * i + 1], i + seed);
        }

        // ---- cloth and roofs ----
        double Stripe => pattern == 1 ? 9 : 5;
        /// <summary>Colour of the cloth: s across it, t along the stripes, l how long it is, e how far the nearest side edge is.</summary>
        byte Cloth(double s, double t, double l, double e = 99)
        {
            double w = Stripe; int i = (int)Floor(Abs(s) / w + 0.5); t += 1e-6;
            switch (pattern)
            {
                case 2: return Abs(Frac(Abs(s) / 15 + 0.5) * 15) < Px ? c2 : c0;
                case 3: return (int)Floor((s + 1500) / 15) % 2 == 0 ? c0 : s0;
                case 4: return (int)Floor(t / 5) % 2 == 0 ? c0 : s0;
                case 5: return (i + (int)Floor(t / 5)) % 2 == 0 ? c0 : s0;
                case 6: { double d = Min(e, l - t); return d < 1.6 ? c0 : d < 4 ? s0 : d > 5 && d < 6.01 ? s0 : c0; }
                case 7: return (int)Floor((t + Abs(Frac(s / 10 + 0.25) - 0.5) * 10) / 4.5) % 2 == 0 ? c0 : s0;
                case 8: { int q = (int)Floor(s / 7 + 40), r = (int)Floor(t / 7); double h = Hash(q, r, seed + 31); double fx = Frac(s / 7 + 40), fy = Frac(t / 7); if (h > 0.72 && fx > 0.12 && fx < 0.86 && fy > 0.14 && fy < 0.84) return fx < 0.26 || fx > 0.72 || fy < 0.28 || fy > 0.7 ? c2 : h > 0.9 ? tan : h > 0.81 ? s0 : c1; return c0; }
                default: return i % 2 == 0 ? c0 : s0;
            }
        }
        /// <summary>How far the edge hangs down at the place s.</summary>
        double Fringe(double s)
        {
            double w = pattern == 1 ? 9 : 5, f = Abs(Frac(Abs(s) / w + 0.5) - 0.5) * 2;
            switch (hem) { case 0: return 2.4 + 2.4 * Sqrt(Max(0, 1 - f * f)); case 1: return 4; case 2: return 1.6 + 3.8 * (1 - f); case 3: return f < 0.75 ? 5 : 2; case 4: return Mod(I(s * u), 2) == 0 ? 5 : 3.4; default: return 0; }
        }
        byte HemColour(double s, double down, byte cloth) => hem == 4 && down > 3 ? gold : hem == 1 && down > 3 ? c2 : cloth;
        /// <summary>
        /// A covering over a field of columns: top gives its height, map the place on it (s along the eaves, t down the slope). What it is made of
        /// comes from mat: 2 cloth, 3 planks, 4 shingles, 5 thatch, 6 tiles, 7 palm leaves. Edges marked by hang get the cut edge of the awning.
        /// </summary>
        void Roof(int mat, double x0, double x1, double z0, double z1, Func<double, double, double> top, Func<double, double, (double s, double t)> map, double l, Func<double, double, bool> inside = null, Func<double, double, bool> hang = null)
        {
            if (mat <= 1) return; int ax = X(x0), bx = X(x1), az = I(z0 * u), bz = I(z1 * u), w = bx - ax, d = bz - az; if (w < 1 || d < 1) return; var h = new int[w, d]; var hb = new int[w, d]; const int none = int.MinValue;
            double thick = mat == 2 ? 0.8 : mat == 3 ? 1.3 : mat == 4 ? 1.6 : mat == 5 ? 4 : mat == 6 ? 1.7 : 1.8; int th = Max(1, I(thick * u)); byte[] tone = mat == 4 ? new[] { W[0], W[1], W[2], D[1] } : mat == 5 ? new[] { straw, straw1, g.C(0xc7a54c), g.C(0x9c7c33) } : mat == 6 ? new[] { g.C(0xb0563a), g.C(0xc0644a), g.C(0x9c4a32), g.C(0x7d3a28) } : mat == 7 ? new[] { green, green1, lime, g.C(0x4c7a34) } : new[] { W[0], W[1], W[2], D[1] };
            for (int i = 0; i < w; i++) for (int j = 0; j < d; j++)
            {
                double x = (ax + i) / u, z = (az + j + 0.5) / u; if (inside != null && !inside(x, z)) { h[i, j] = none; continue; }
                double y = top(x, z); hb[i, j] = (int)Floor(y * u + 1e-6) - (mat > 2 ? 1 : 0); var m = map(x, z);
                if (mat == 4) y += (m.t / 3.6 - Floor(m.t / 3.6)) * 1.1; else if (mat == 6) y += (m.t / 4.2 - Floor(m.t / 4.2)) * 0.9 + 0.8 * Abs(Cos(PI * m.s / 3)); else if (mat == 5) y += 1.6 + (Hash(I(m.s * 1.3), (int)Floor(m.t / 6), seed) - 0.5) * 0.8 + Frac(m.t / 7) * 1.2; else if (mat == 7) y += Sin(m.s * 1.1 + m.t * 0.5) * 0.7 + Frac(m.t / 8) * 1.4; else if (mat == 3) y += (int)Floor((m.s + 1000) / 4.4) % 2 == 0 ? 0 : 0.5;
                h[i, j] = (int)Floor(y * u + 1e-6);
            }
            for (int i = 0; i < w; i++) for (int j = 0; j < d; j++)
            {
                int y = h[i, j]; if (y == none) continue; double x = (ax + i) / u, z = (az + j + 0.5) / u; var m = map(x, z); int low = y; bool edge = false;
                for (int q = 0; q < 4; q++) { int a = i + (q == 0 ? 1 : q == 1 ? -1 : 0), b = j + (q == 2 ? 1 : q == 3 ? -1 : 0); if (a < 0 || b < 0 || a >= w || b >= d || h[a, b] == none) { edge = true; continue; } if (h[a, b] < low) low = h[a, b]; }
                low = Min(low, y); byte c;
                if (mat == 2) { if (state == 4 && !edge && m.t > 7 && Noise(m.s / 5 + 70, m.t / 5 + 70, seed + 9) > 0.76) continue; c = Cloth(m.s, m.t, l, inside == null ? Min(x - x0, x1 - x) : 99); }
                else if (mat == 3) { double f = Frac((m.s + 1000) / 4.4) * 4.4; c = f < Px ? tone[3] : tone[(int)Floor((m.s + 1000) / 4.4) % 3]; if (state == 4 && Hash((int)Floor((m.s + 1000) / 4.4), 3, seed) > 0.86) continue; }
                else if (mat == 4) { int row = (int)Floor(m.t / 3.6), col = (int)Floor((m.s + 1000) / 3 + (row % 2) * 0.5); if (state == 4 && m.t < l - 7.5 && Hash(col, row, seed + 2) > 0.93) continue; c = tone[Hash(col, row, seed) > 0.8 ? 1 : Hash(col, row, seed) < 0.2 ? 2 : 0]; if (Frac(m.t / 3.6) * 3.6 * u > 3.6 * u - 1.01) c = tone[3]; }
                else if (mat == 5) { double f = Hash(I(m.s * 1.1), (int)Floor(m.t / 9), seed + 1); c = tone[f > 0.72 ? 1 : f < 0.24 ? 2 : 0]; if (Frac(m.t / 7) * 7 * u > 7 * u - 1.01) c = tone[3]; }
                else if (mat == 6) { double f = Abs(Cos(PI * m.s / 3)); c = f < 0.5 ? tone[2] : Hash((int)Floor(m.s / 3 + 0.5), (int)Floor(m.t / 4.2), seed) > 0.75 ? tone[1] : tone[0]; if (Frac(m.t / 4.2) * 4.2 * u > 4.2 * u - 1.01) c = tone[3]; }
                else { double f = m.s * 1.1 + m.t * 0.5; int leaf = Mod((int)Floor(f), 7); c = leaf == 0 ? tone[2] : leaf < 3 ? tone[1] : leaf < 5 ? tone[0] : tone[3]; }
                low = Min(low, hb[i, j]); for (int v = Min(low, y - th + 1); v <= y; v++) g.Set(ax + i, v, az + j, c);
                if (!edge) continue;
                if (mat == 2 && hem < 5 && (hang == null || hang(x, z))) { int n0 = I(Fringe(m.s) * u), from = Min(low, y); for (int v = 1; v <= n0; v++) g.Set(ax + i, from - v, az + j, HemColour(m.s, v / u, c)); }
                if (mat == 7 || mat == 5) { int n0 = I((mat == 7 ? 1 + 4 * Hash(I(m.s * u * 0.7), 5, seed) : 0.6 + 1.6 * Hash(I(m.s * u * 0.8), 6, seed)) * u), from = Min(low, y - th + 1); for (int v = 1; v <= n0; v++) g.Set(ax + i, from - v, az + j, c); }
            }
        }
        /// <summary>Slanting roof, high at the back.</summary>
        void Slant(double hw, double z0, double z1, double y0, double y1, int mat)
        {
            double k = (y1 - y0) / (z1 - z0), l = Sqrt(1 + k * k), sag = mat == 2 ? 0.8 : 0; Roof(mat, -hw, hw, z0, z1, (x, z) => { double t = (z - z0) / (z1 - z0); return y0 + (y1 - y0) * t - sag * 4 * t * (1 - t); }, (x, z) => (x, (z1 - z) * l), (z1 - z0) * l, null, (x, z) => z < z1 - Px * 2);
        }
        /// <summary>Gabled roof with its ridge along x (0) or along z (1).</summary>
        void Gabled(double cx, double cz, double hw, double hd, double y0, double rise, int way, int mat, double swing = 0)
        {
            double half = way == 0 ? hd : hw, l = Sqrt(half * half + rise * rise); double E(double v) { double t = Clamp(Abs(v) / half, 0, 1); return y0 + rise * (1 - t) - swing * 4 * t * (1 - t); }
            if (mat == 5) { hw += 1; hd += 1; }
            Roof(mat, cx - hw, cx + hw, cz - hd, cz + hd, (x, z) => E(way == 0 ? z - cz : x - cx), (x, z) => way == 0 ? (x, Abs(z - cz) / half * l) : (z, Abs(x - cx) / half * l), l);
            if (mat == 2 || mat <= 1) return; double r = y0 + rise + (mat == 5 ? 2.2 : 0.6); byte c = mat == 5 ? straw1 : mat == 6 ? g.C(0x9c4a32) : mat == 7 ? green1 : D[1];
            if (way == 0) Bx(cx - hw - 0.6, r - 0.6, cz - 1.4, cx + hw + 0.6, r + 1.2, cz + 1.4, c); else Bx(cx - 1.4, r - 0.6, cz - hd - 0.6, cx + 1.4, r + 1.2, cz + hd + 0.6, c);
        }
        /// <summary>Roof that rises from four edges to a point; bend above 1 makes its sides hollow like a tent.</summary>
        void Pointed(double cx, double cz, double hw, double hd, double y0, double rise, double bend, int mat)
        {
            double Q(double x, double z) => Max(Abs(x - cx) / hw, Abs(z - cz) / hd); double l = Sqrt(rise * rise + hd * hd);
            Roof(mat, cx - hw, cx + hw, cz - hd, cz + hd, (x, z) => y0 + rise * Pow(Max(0, 1 - Q(x, z)), bend), (x, z) => Abs(x - cx) / hw > Abs(z - cz) / hd ? (z - cz, Q(x, z) * l) : (x - cx, Q(x, z) * l), l);
        }
        /// <summary>Umbrella of eight pieces.</summary>
        void Umbrella(double cx, double cz, double r, double y0, double rise, int mat)
        {
            double A(double x, double z) => Atan2(x - cx, -(z - cz)); double Q(double x, double z) { double a = Mod((int)Floor((A(x, z) + PI / 8) / (PI / 4) + 16), 8) * PI / 4; return ((x - cx) * Sin(a) - (z - cz) * Cos(a)) / (r * Cos(PI / 8)); }
            Roof(mat, cx - r, cx + r, cz - r, cz + r, (x, z) => { double q = Clamp(Q(x, z), 0, 1); return y0 + rise * (1 - q * q * 0.75 - q * 0.25); }, (x, z) => { double a = A(x, z), seg = Floor((a + PI / 8) / (PI / 4)); double q = Q(x, z); double s = Tan(a - seg * PI / 4) * q * r * Cos(PI / 8); return mat != 2 ? (a * r * 0.7, q * r) : pattern <= 1 || pattern == 3 ? (Mod((int)seg, 2) == 0 ? 0 : pattern == 3 ? 15 : Stripe, q * r) : (s, q * r); }, r, (x, z) => Q(x, z) <= 1);
            for (int i = 0; i < 8; i++) { double a = (i + 0.5) * PI / 4; if (mat == 2) R(cx, y0 + rise - 1.6, cz, cx + r * 0.88 * Sin(a), y0 + 0.4, cz - r * 0.88 * Cos(a), 0.4, 0.4, D[1]); }
            O(cx, y0 + rise + 1.4, cz, 1.3, gold, 1.5);
        }
        void Pennant(double x, double y, double z, double h, byte c) { x = Low(x); Bx(x - 0.4, y, z - 0.4, x + 0.4, y + h, z + 0.4, D[0]); F(x - 9, y + h - 5, z - 0.4, x - 0.4, y + h, z + 0.4, (xx, yy, zz) => Abs(yy - y - h + 2.5 + Sin((x - xx) * 0.6) * 0.5) < 2.5 * (1 - (x - xx) / 9.4) ? c : 0); O(x, y + h + 0.6, z, 1, gold); }

        // ---- frame ----
        void Post(double x, double z, double y0, double y1, double w = 1.4) { x = Low(x); Bx(x - w, y0, z - w, x + w, y1, z + w, W[0]); if (y0 < 0.5) Bx(x - w - 0.6, 0, z - w - 0.6, x + w + 0.6, 2, z + w + 0.6, D[0]); }
        void Bar(double x0, double y, double z0, double x1, double z1, double w = 1.1) { if (Abs(x1 - x0) > Abs(z1 - z0)) Bx(Min(x0, x1), y - w, z0 - w, Max(x0, x1), y + w, z0 + w, W[1]); else Bx(x0 - w, y - w, Min(z0, z1), x0 + w, y + w, Max(z0, z1), W[2]); }
        /// <summary>Cloth that hangs: along x at the depth z.</summary>
        void Curtain(double x0, double x1, double y0, double y1, double z, int turn = 0) => F(turn == 0 ? x0 : z - 1.2, y0, turn == 0 ? z - 1.2 : x0, turn == 0 ? x1 : z + 1.2, y1, turn == 0 ? z + 1.2 : x1, (x, y, zz) => { double s = turn == 0 ? x : zz, d = turn == 0 ? zz - z : x - z, f = 0.55 * Sin(s * 1.25); if (Abs(d - f) > Max(0.5, 0.55 * Px)) return 0; return state == 4 && Noise(s / 5 + 30, y / 6 + 30, seed + 17) > 0.74 ? 0 : y < y0 + 1 ? hem == 4 ? gold : c2 : pattern == 2 || pattern == 8 ? Sin(s * 1.25) > 0.5 ? c1 : c0 : Cloth(s, y1 - y, y1 - y0); });
        /// <summary>Curtain drawn to a post and tied.</summary>
        void Drape(double x, double z, double y0, double y1, int side, double w = 7) { F(x - w, y0, z - 1.6, x + w, y1, z + 1.6, (xx, yy, zz) => { double t = (yy - y0) / (y1 - y0), tie = 0.42, r = t > tie ? Mix(1.7, w, Pow((t - tie) / (1 - tie), 1.6)) : Mix(3.2, 1.7, t / tie), d = (xx - x) * side; if (d < -0.8 || d > r || Abs(zz - z) > (t > tie ? 1.1 : 1.4)) return 0; return Abs(t - tie) < 0.045 ? gold : Sin(d * 2.1) > 0.3 ? c0 : Sin(d * 2.1) < -0.5 ? c2 : c1; }); }

        // ---- counter ----
        /// <summary>Counter: top at the height h, the face to the buyers by the chosen front.</summary>
        void Counter(double x0, double x1, double z0, double z1, double h, int face, int salt = 0, bool sides = true)
        {
            double w = x1 - x0, b = h - 1.6;
            if (face == 7) { Bricks(x0, x1, 0, b, z0, z1, 4.2, 8); F(x0 - 1.2, b, z0 - 1.6, x1 + 1.2, h, z1 + 0.6, (x, y, z) => stone1); return; }
            Boards(x0 - 1, b, z0 - 1.4, x1 + 1, h, z1 + 0.6, 2, null, 4.4);
            foreach (double e in new[] { x0 + 1.2, x1 - 1.2 }) foreach (double d in new[] { z0 + 1.4, z1 - 1.4 }) Bx(e - 1.2, 0, d - 1.2, e + 1.2, b, d + 1.2, D[0]);
            if (face == 8) { Bx(x0 + 1, 3, z0 + 0.8, x1 - 1, 5, z0 + 2.2, W[1]); Bx(x0 + 1, 3, z1 - 2.2, x1 - 1, 5, z1 - 0.8, W[1]); foreach (double e in new[] { x0 + 1.2, x1 - 1.2 }) Bx(e - 0.8, 3, z0 + 1, e + 0.8, 5, z1 - 1, W[2]); return; }
            if (face == 5) { Boards(x0, 0, z0 + 0.6, x1, 1.4, z1, 2); int m = Max(1, (int)Round(w / 13)); for (int i = 0; i < m; i++) { double a = x0 + 1.4 + (w - 2.8) * i / m, c = x0 + 1.4 + (w - 2.8) * (i + 1) / m; string k = Crated(salt + i); Case(a + 0.5, c - 0.5, 1.4, z0 + 0.4, z1 - 2, 6.4, k, salt * 9 + i); } if (sides) foreach (double e in new[] { x0 + 0.6, x1 - 0.6 }) Bx(e - 0.6, 0, z0 + 1, e + 0.6, b, z1 - 1, W[2]); return; }
            if (face == 6) { int m = Max(1, (int)Round(w / 12.5)); for (int i = 0; i < m; i++) Barrel(x0 + w * (i + 0.5) / m, 0, (z0 + z1) / 2 - 0.4, Min(5.6, w / m / 2 - 0.2), b, null, salt + i); return; }
            if (sides) foreach (double e in new[] { x0 + 0.6, x1 - 0.6 }) Boards(e - 0.6, 0.6, z0 + 1, e + 0.6, b, z1 - 1, 2, null, 4);
            if (face == 4) { F(x0 + 1.6, 0.5, z0 + 0.2, x1 - 1.6, b, z0 + 2.4, (x, y, z) => { double cell = Max(1.3, Px * 1.01); int q = (int)Floor((x + 1000) / 4.4), r = (int)Floor(y / cell); double f = Frac((x + 1000) / 4.4); bool stake = Abs(f - 0.5) * 4.4 < 0.7; bool over = (q + r) % 2 == 0; if (stake) return over ? z > z0 + 0.8 ? brown1 : 0 : brown1; return z < z0 + (over ? 0 : 1) + 0.2 ? 0 : z > z0 + (over ? 0 : 1) + 1.4 ? 0 : r % 2 == 0 ? straw1 : g.C(0x9c7c4a); }); return; }
            if (face == 3) { F(x0 + 1, 0.5, z0 + 0.6, x1 - 1, b, z0 + 2, (x, y, z) => W[2]); int m = Max(1, (int)Round(w / 13)); for (int i = 0; i <= m; i++) { double c = x0 + 1.2 + (w - 2.4) * i / m; Bx(c - 1.2, 0, z0, c + 1.2, b, z0 + 1.6, D[0]); } Bx(x0, 0, z0 - 0.2, x1, 2, z0 + 1.4, D[1]); Bx(x0, b - 1.6, z0, x1, b, z0 + 1.4, D[1]); for (int i = 0; i < m; i++) { double c = x0 + 1.2 + (w - 2.4) * (i + 0.5) / m, r = (w - 2.4) / m / 2 - 2.2; Bx(c - r, 3, z0 + 0.1, c + r, b - 2.6, z0 + 1, W[1]); Bx(c - r + 1.2, 4.2, z0 - 0.4, c + r - 1.2, b - 3.8, z0 + 0.6, c0); } return; }
            if (face == 2)
            {
                F(x0 - 1.4, h - 0.3, z0 - 1.8, x1 + 1.4, h + Max(0.5, Px), z1 + 0.6, (x, y, z) => y > h && y < h + Max(0.5, Px) ? Cloth(x, z1 - z, z1 - z0 + 14) : 0); double st = 1.4;
                F(x0 - 2, st, z0 - 3, x1 + 2, h + Max(0.4, Px * 0.9), z0 - 0.6, (x, y, z) => { double f = 0.5 * Sin(x * 0.9) * Min(1, (h - y) / 6), d = z - (z0 - 1.9); return Abs(d - f) > Max(0.5, 0.55 * Px) || y < st + 4.6 - Max(1.2, Fringe(x)) ? 0 : Cloth(x, z1 - z0 + h - y, z1 - z0 + 14); });
                foreach (int q in new[] { -1, 1 }) { double e = q < 0 ? x0 - 1.7 : x1 + 1.7; F(e - 0.6, h - 6, z0 - 1.6, e + 0.6, h + 0.6, z1 + 0.6, (x, y, z) => y < h - 1.6 - Max(1.2, Fringe(z)) ? 0 : Cloth(z + 2.5, h - y, 8)); }
                return;
            }
            Boards(x0 + 0.4, 0.6, z0 + 0.6, x1 - 0.4, b, z0 + 2, 0); Bx(x0, 0, z0, x1, 2, z0 + 1.6, D[1]); Bx(x0, b - 2, z0, x1, b, z0 + 1.6, D[1]); { int m = Max(1, (int)Round(w / 15)); for (int i = 0; i <= m; i++) { double c = x0 + 1.2 + (w - 2.4) * i / m; Bx(c - 1.2, 0, z0 - 0.2, c + 1.2, b, z0 + 1.4, D[0]); } }
        }
        string Crated(int i) { foreach (string k in new[] { Lie[goods], Stand[goods], Lie[2] }) { var t = k.Split(' '); for (int q = 0; q < t.Length; q++) { string s = t[Mod(q + i * 2, t.Length)]; if (s.Length > 2 && s[1] == ':' && "twcb".IndexOf(s[0]) >= 0 && s != "c:edams") return s.Substring(2); } } return "apple"; }
        /// <summary>Wall of stones in courses.</summary>
        void Bricks(double x0, double x1, double y0, double y1, double z0, double z1, double course, double length, Func<double, double, bool> inside = null) => F(x0, y0, z0, x1, y1, z1, (x, y, z) =>
        {
            if (inside != null && !inside(x, y)) return 0; int r = (int)Floor((y - y0) / course); double o = r % 2 * 0.5 + Hash(r, 5, seed) * 0.3, s = (z < z0 + 2.2 * Max(1, Px) || z > z1 - 2.2 * Max(1, Px) ? x : z) / length + 100 + o; double f = Frac(s) * length, v = (y - y0) - r * course; if (u > 0.7 && (f < Px * 0.99 || v < Px * 0.99) && r > 0) return stone2; double t = Hash((int)Floor(s), r, seed + 3); return t > 0.75 ? stone1 : t < 0.2 ? stone2 : stone;
        });
        /// <summary>Shelves with goods against a back wall that ends at z.</summary>
        void Shelves(double x0, double x1, double y0, double y1, double z, double deep, int salt)
        {
            Boards(x0, y0, z - 1.2, x1, y1, z, 0); double room = Max(10.5, (y1 - y0) / Max(1, Floor((y1 - y0) / 11.5))); int m = (int)Floor((y1 - y0 + 0.5) / room); foreach (double e in new[] { x0 + 0.7, x1 - 0.7 }) Bx(e - 0.7, y0, z - deep, e + 0.7, y1, z, D[0]);
            for (int i = 0; i < m; i++) { double y = y0 + i * room; Bx(x0, y, z - deep, x1, y + 1.2, z, W[1]); Shelf(x0 + 1.4, x1 - 1.4, y + 1.2, z - deep / 2 - 0.4, room - 1.4, salt * 3 + i); } Bx(x0 - 0.4, y1, z - deep - 0.6, x1 + 0.4, y1 + 1.4, z, D[1]);
        }
        /// <summary>What closes the back of a stall.</summary>
        void Behind(double x0, double x1, double y0, double y1, double z, int salt)
        {
            if (backing == 2) { Curtain(x0, x1, y0 + 1, y1, z); Bar(x0, y1, z, x1, z, 0.7); } else if (backing == 3) { Boards(x0, y0 + 1, z - 0.7, x1, y1, z + 0.7, 0); foreach (double q in new[] { 0.16, 0.84 }) Bx(x0, Mix(y0, y1, q) - 1.2, z - 1.4, x1, Mix(y0, y1, q) + 1.2, z + 1, D[1]); } else if (backing == 4) Shelves(x0, x1, y0, Min(y1, y0 + 36), z + 1, 7.4, salt);
        }

        // ---- sign, garlands, weather ----
        static readonly string[] Words = { "", "Market|Рынок", "Fruit|Фрукты", "Greens|Овощи", "Pumpkins|Тыквы", "Berries|Ягоды", "Mushrooms|Грибы", "Bread|Хлеб", "Sweets|Сладости", "Cheese|Сыр", "Fish|Рыба", "Meat|Мясо", "Eggs|Яйца", "Honey|Мёд", "Wine|Вино", "Spices|Пряности", "Flowers|Цветы", "Tea|Чай", "Pottery|Посуда", "Cloth|Ткани", "Carpets|Ковры", "Furs|Меха", "Books|Книги", "Potions|Зелья", "Jewels|Украшения", "Lamps|Фонари", "Toys|Игрушки", "Tools|Инструменты", "Masks|Маски" };
        string Word { get { if (text.Length > 0) return text; var t = (kind == 10 && a["goods"] == 0 ? "Ramen|Рамен" : Words[goods]).Split('|'); return Lang.L(t[0], t[1]); } }
        void Letters_(List<string[]> lines, int size, int cx, int top, int z, byte c)
        {
            foreach (var rows in lines) { int len = rows[0].Length * size, left = cx - len / 2; for (int r = 0; r < rows.Length; r++) for (int i = 0; i < rows[r].Length; i++) if (rows[r][i] == '#') g.Box(left + len - (i + 1) * size, top - (r + 1) * size, z, left + len - i * size, top - r * size, z + 1, c); top -= (rows.Length + 2) * size; }
        }
        /// <summary>Board with the name of the goods; (x, y, z) is the middle of its lower edge in front.</summary>
        void NameBoard(double x, double y, double z, double most, bool props = false)
        {
            int m = Max(2, I(1.8 * u)), rim = Max(1, I(0.9 * u)), t = Max(2, I(1.5 * u)); var lines = Layout(Word, most * u - 2 * m, Max(1, I(1.3 * u)), out int size); if (lines.Count == 0) return; int wide = 1, high = -2 * size; foreach (var r in lines) { wide = Max(wide, r[0].Length * size); high += (r.Length + 2) * size; }
            int cx = I(x * u), y0 = I(y * u), z0 = I(z * u), l = cx - wide / 2 - m, w = wide + 2 * m, h = high + 2 * m; int rgb = Tint(WoodRgb[a["wood"]], 0.74), lum = ((rgb >> 16 & 255) * 3 + (rgb >> 8 & 255) * 6 + (rgb & 255)) / 10;
            g.Box(l, y0, z0, l + w, y0 + h, z0 + t, W[1]); g.Box(l + rim, y0 + rim, z0 - 1, l + w - rim, y0 + h - rim, z0 + t - 1, D[0]); Letters_(lines, size, cx, y0 + h - m, z0 - 2, lum > 120 ? black : gold1);
            if (props) foreach (int q in new[] { -1, 1 }) { double e = x + q * w / u * 0.36; Bx(e - 0.7, y - 3, z + 0.4, e + 0.7, y + 1, z + 1.6, D[0]); R(e, y + h / u * 0.6, z + 1.6, e, y - 0.6, z + 7, 0.6, 0.6, D[0]); }
        }
        /// <summary>Folding chalk board; words of one's own make it wider and then higher, under them come the goods with their prices.</summary>
        void Easel(double x, double z)
        {
            byte slate = g.C(0x2f3935); double w = 7; double Free(double v) => (2 * v - 3.4) * u; int size = 1; var lines = new List<string[]>();
            if (text.Length > 0)
            {
                int longest = 0; foreach (string s in text.Split(' ', '/')) longest = Max(longest, TinyLetters(s)[0].Length); while (w < 18 && (longest > Free(w) || Layout(text, Free(w), 1, out _).Count > (w < 11 ? 2 : w < 15 ? 3 : 4))) w++;
                lines = Layout(text, Free(w), Max(1, I(1.4 * u)), out size);
            }
            else { var one = TinyLetters(Word); if (one[0].Length > 0 && one[0].Length <= Free(w)) { lines.Add(one); size = Max(1, (int)(Free(w) / one[0].Length)); } }
            double high = 0; foreach (var rows in lines) high += (rows.Length + 2) * size / u; double top = 18 + Max(0, high - (lines.Count > 1 ? 11 : 7));
            F(x - w, 0, z - top * 0.2 - 1, x + w, top + 1, z + top * 0.2 + 1, (xx, y, zz) => { foreach (int q in new[] { -1, 1 }) { double d = (zz - z) * q - (top - y) * 0.2; if (Abs(d) > Max(0.7, 0.62 * Px)) continue; double e = Abs(xx - x); return y < 3 ? e > w - 1.4 ? W[0] : 0 : e > w - 1.2 || y > top - 0.6 || y < 4.4 ? W[1] : q < 0 ? slate : D[1]; } return y > top - 0.6 ? D[0] : 0; });
            double Z(double y) => z - (top - y) * 0.2 - Max(0.7, 0.62 * Px) - Px * 0.9; double yy = top - 1.6;
            foreach (var rows in lines)
            {
                int len = rows[0].Length * size, left = I(x * u) - len / 2;
                for (int r = 0; r < rows.Length; r++) for (int v = 0; v < size; v++) { double at = yy - (r * size + v) / u; int py = I(at * u) - 1, pz = I(Z(at - 0.5 / u) * u); for (int i = 0; i < rows[r].Length; i++) if (rows[r][i] == '#') g.Box(left + len - (i + 1) * size, py, pz, left + len - i * size, py + 1, pz + 2, white); }
                yy -= (rows.Length + 2) * size / u;
            }
            int no = 0; for (double y = lines.Count > 0 ? yy : 15.4; y > 5.4; y -= 2.2, no++) { double l = 2 + Any(no, 61) * (w - 4); Bx(x + w - 2.4 - l, y - 0.5, Z(y), x + w - 2.4, y + 0.4, Z(y) + 1, no == 0 && lines.Count == 0 ? gold1 : cream); Bx(x - w + 2.2, y - 0.5, Z(y), x - w + 3.6, y + 0.4, Z(y) + 1, no % 2 == 0 ? red1 : yellow); }
        }
        /// <summary>The chosen decoration between two points, y is the underside of what it hangs on; the right hand side of the way is the outside.</summary>
        void Garland(double x0, double z0, double x1, double z1, double y, int salt, double sag)
        {
            double l = Sqrt(Sq(x1 - x0) + Sq(z1 - z0)), dx = (x1 - x0) / l, dz = (z1 - z0) / l; double Y(double t) => y - 0.6 - sag * (1 - Sq(2 * t - 1)); double PX(double t) => x0 + (x1 - x0) * t; double PZ(double t) => z0 + (z1 - z0) * t;
            void Rope(byte c, double r) { int m = Max(4, (int)(l / 3)); for (int i = 0; i < m; i++) { double p = i / (double)m, q = (i + 1) / (double)m; R(PX(p), Y(p), PZ(p), PX(q), Y(q), PZ(q), r, r, c); } }
            void Each(double step, Action<double, double, double, int> draw) { int m = Max(1, (int)Round(l / step)); for (int i = 0; i < m; i++) { double t = (i + 0.5) / m; draw(PX(t), Y(t), PZ(t), i + salt); } }
            switch (decor)
            {
                case 1: Each(15, (x, t, z, i) => Dangle("lantern", x, y, z, i)); break;
                case 2: Each(11, (x, t, z, i) => Dangle("paper", x, y, z, i)); break;
                case 3: Rope(cream, 0.3); Each(4.4, (x, t, z, i) => { byte c = new[] { red, yellow, blue, green, white, orange }[Mod(i, 6)]; F(x - 0.5 - 1.6 * Abs(dx), t - 4.4, z - 0.5 - 1.6 * Abs(dz), x + 0.5 + 1.6 * Abs(dx), t + 0.3, z + 0.5 + 1.6 * Abs(dz), (xx, yy, zz) => { double s = (xx - x) * dx + (zz - z) * dz, n = (zz - z) * dx - (xx - x) * dz; return Abs(n) > Max(0.45, 0.55 * Px) || Abs(s) > 1.9 * (1 - (t - yy) / 4.6) ? 0 : c; }); }); break;
                case 4: { byte f = g.C(0x2f5a33), h = g.C(0x3f7040); int m = Max(8, (int)(l / 1.4)); for (int i = 0; i <= m; i++) { double t = i / (double)m; O(PX(t), Y(t), PZ(t), 1.7 + 0.35 * (i % 2), i % 3 == 0 ? h : f, 1.6, 1.7); } Each(6.4, (x, t, z, i) => O(x + dz * 1.4, t - 1.4, z - dx * 1.4, 1.1, i % 2 == 0 ? red : gold)); break; }
                case 5: { int m = Max(8, (int)(l / 1.6)); for (int i = 0; i <= m; i++) { double t = i / (double)m; O(PX(t), Y(t), PZ(t), 1.3, i % 2 == 0 ? green : green1, 1.2, 1.3); } Each(3.8, (x, t, z, i) => Bloom(x + dz * 1.2, t - 0.4 + i % 2 * 0.9, z - dx * 1.2, 1.2, Hue(i % 4 * 2 + 1))); break; }
                case 6: Rope(black, 0.3); Each(4.6, (x, t, z, i) => { Bx(x - 0.4, t - 1.2, z - 0.4, x + 0.4, t, z + 0.4, black); O(x, t - 2.2, z, 1.1, new[] { glow, glow, glow, glow1 }[Mod(i, 4)], 1.2); }); break;
                default: Each(8, (x, t, z, i) => Dangle(new[] { "garlic", "onions", "peppers" }[Mod(i, 3)], x, y, z, i)); break;
            }
        }
        /// <summary>Garland along x in bays of about two metres.</summary>
        void Festoon(double x0, double x1, double y, double z, int salt = 0, double sag = 3.6) { if (decor == 0) return; int m = Max(1, (int)Round((x1 - x0) / 34)); for (int i = 0; i < m; i++) Garland(x0 + (x1 - x0) * i / m, z, x0 + (x1 - x0) * (i + 1) / m, z, y, salt + i * 5, sag); }
        /// <summary>How far below the top of its edge the covering still reaches everywhere.</summary>
        double Under => roof == 2 ? hem == 5 ? 0.9 : 2.4 : roof == 5 ? 3 : roof == 7 ? 2.4 : roof == 6 ? 1.2 : 1;
        /// <summary>Garland at the edge of the roof (top, z) or, without one, at the beam (by, bz).</summary>
        void Swag(double x0, double x1, double top, double z, double by, double bz, int salt = 0, double sag = 3.6) { if (roof >= 2) Festoon(x0, x1, top - Under, z, salt, sag); else Festoon(x0, x1, by, bz, salt, sag); }
        /// <summary>Garland around an umbrella.</summary>
        void Skirt(double cx, double cz, double r, double y0, int salt) { if (decor == 0) return; for (int i = 0; i < 8; i++) { double a = (i - 0.5) * PI / 4, b = (i + 0.5) * PI / 4; Garland(cx + r * Sin(a), cz - r * Cos(a), cx + r * Sin(b), cz - r * Cos(b), y0 - Under, salt + i * 3, 1.4); } }
        /// <summary>Two masts behind an open stall that carry the garland.</summary>
        void Masts(double hw, double z, double h = 42) { if (decor == 0) return; foreach (int q in new[] { -1, 1 }) { double x = Low(q * hw); L(x, 0, z, new[] { 0, 2.6, 1.4, 2.6, 2.4, 1.2 }, stone); R(x, 1, z, x, h, z, 1, 0.9, W[0]); O(x, h + 0.6, z, 1.4, gold); } R(-hw, h - 2, z, hw, h - 2, z, 0.6, 0.6, W[1]); Festoon(-hw, hw, h - 2.4, z); }
        /// <summary>Snow or fallen leaves on everything that looks to the sky.</summary>
        void Sky()
        {
            if (state != 1 && state != 2 || !g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; int w = x1 - x0 + 1, d = z1 - z0 + 1; var h = new int[w, d];
            System.Threading.Tasks.Parallel.For(0, w, i => { for (int j = 0; j < d; j++) { int y = y1; while (y >= y0 && g.S.Get(x0 + i, y, z0 + j) == 0) y--; h[i, j] = y; } });
            byte sn = g.C(0xf4f7fa), sh = g.C(0xdfe8f0); var leaf = new[] { g.C(0xc9632a), g.C(0xd99a34), g.C(0xa83c28), g.C(0xb8842f) };
            for (int i = 0; i < w; i++) for (int j = 0; j < d; j++)
            {
                int y = h[i, j]; if (y < y0) continue; int same = 0, high = 0; for (int q = 0; q < 4; q++) { int a = i + (q == 0 ? 1 : q == 1 ? -1 : 0), b = j + (q == 2 ? 1 : q == 3 ? -1 : 0); if (a < 0 || b < 0 || a >= w || b >= d) continue; if (Abs(h[a, b] - y) <= Max(1, I(u))) same++; if (h[a, b] > y + 6 * u) high++; }
                if (state == 1) { if (same < 2) continue; int n0 = Max(1, I(u * (0.55 + 1.1 * Noise((x0 + i) / (6 * u) + 50, (z0 + j) / (6 * u) + 50, seed) + (same == 4 ? 0.35 : 0)))); for (int v = 1; v <= n0; v++) g.S.Set(x0 + i, y + v, z0 + j, v == n0 || n0 == 1 ? sn : sh); }
                else { int cell = Max(2, I(2.4 * u)), a = (x0 + i + 4000) / cell, b = (z0 + j + 4000) / cell; double q = Hash(a, b, seed + 41); if (q > 0.16 || same < 2) continue; int fx = (x0 + i + 4000) % cell, fz = (z0 + j + 4000) % cell; if (fx + fz <= cell / 2 + (q < 0.07 ? 1 : 0)) g.S.Set(x0 + i, y + 1, z0 + j, leaf[(int)(q * 1000) % 4]); }
            }
        }

        // ---- the stalls ----
        double sx, sy, sz, sw, ex = double.NaN, ez; bool prop;       // where the name board goes, how wide it may be; where the folding board stands
        void Name_(double x, double y, double z, double w, bool props) { sx = x; sy = y; sz = z; sw = w; prop = props; }
        double Cut(double v, double k) => Min(v, k);
        void Sides(double hw, double zf, double zb) => Around(hw + 7, zf + 5, -hw - 7, zf + 6, hw + 8, zf + 17, -hw - 8, zf + 18, hw + 5, zf - 8, -hw - 6, zf - 7, hw * 0.45, zf - 8, -hw * 0.4, zf - 8.5, hw + 19, zf + 9, -hw - 19, zf + 11);

        /// <summary>Goods hanging in the front opening: on a rail under the beam, or right at the beam when a garland takes the place.</summary>
        void Hung(double x0, double x1, double y, double z, int salt) { bool rail = decor == 0 && fill > 0.05; if (rail) Bar(x0, y - 5, z, x1, z, 0.6); HangRow(x0 + 4, x1 - 4, rail ? y - 5.6 : y - 2, z, salt, 11); }
        void Awning()
        {
            double hw = 15.0 * n, zf = -12, zb = 15, h = 14, k = 0.3, y = 43; Counter(-hw + 1.6, hw - 1.6, zf, 1.4, h, front); for (int i = 0; i < n; i++) Lay(-hw + 1.6 + (2 * hw - 3.2) * i / n, -hw + 1.6 + (2 * hw - 3.2) * (i + 1) / n, h, zf - 0.4, 1.2, i);
            for (int i = 0; i <= n; i++) { if (i > 0 && i < n && n < 3) continue; double x = -hw + 30 * i; Post(x, zf, 0, y - 0.8); Post(x, zb, 0, y - 0.6 + k * (zb - zf)); Strut(g, x * u + 0.5, (y - 2.4) * u, zf * u, x * u + 0.5, (y - 2.4 + k * (zb - zf)) * u, zb * u, Max(1, 1.8 * u), W); }
            Bar(-hw, y - 1.9, zf, hw, zf); Bar(-hw, y - 1.7 + k * (zb - zf), zb, hw, zb); Slant(hw + 4, zf - 8, zb + 2.4, y - 8 * k + 0.4, y + 0.4 + k * (zb + 2.4 - zf), roof); Behind(-hw + 1, hw - 1, 0, y + k * (zb - zf) - 2, zb, 7);
            Hung(-hw, hw, y, zf, 3); Swag(-hw - 2, hw + 2, y - 8 * k + 0.4, zf - 7.2, y - 2.9, zf); Sides(hw, zf, zb); Name_(0, y - 1, zf - 8, 2 * hw, true);
        }
        void GableStall()
        {
            double hw = 15.0 * n, zf = -12, zb = 15, h = 14, y = 42, rise = 13; Counter(-hw + 1.6, hw - 1.6, zf, 1.4, h, front);
            for (int i = 0; i < n; i++)
            {
                double c = -hw + 15 + 30 * i; Lay(c - 13.6, c + 13.6, h, zf - 0.4, 1.2, i); Gabled(c, (zb + zf) / 2 - 2.6, 15, (zb - zf) / 2 + 5.6, y, rise, 1, roof);
                foreach (double z in new[] { zf - 5.4, zb }) F(c - 14.4, y - 6, z - 0.6, c + 14.4, y + rise, z + 0.6, (xx, yy, zz) => { if (Abs(zz - z) > Max(0.5, 0.5 * Px) || yy > y + rise * (1 - Abs(xx - c) / 15) - 0.2) return 0; if (roof == 2) return yy < y - (z < 0 ? Fringe(xx) : 0) ? 0 : pattern == 4 || pattern == 6 ? c0 : Cloth(xx - c, y + rise - yy, rise); if (roof < 2) return 0; return yy < y ? 0 : (int)Floor((xx + 1000) / 4) % 2 == 0 ? W[0] : W[2]; });
                Hung(c - 15, c + 15, y, zf, i * 3); Swag(c - 14, c + 14, y + (roof == 2 ? 0.2 : 1.2), zf - 5.8, y - 2, zf, i * 5); if (roof >= 2) O(c, y + rise + 1.6, zf - 5, 1.3, gold);
            }
            for (int i = 0; i <= n; i++) { double x = -hw + 30 * i; Post(x, zf, 0, y); Post(x, zb, 0, y); Bar(x, y - 1, zf, x, zb); } Bar(-hw, y - 1, zf, hw, zf); Bar(-hw, y - 1, zb, hw, zb); Behind(-hw + 1, hw - 1, 0, y - 2, zb, 7); Sides(hw, zf, zb); Name_(0, y - 2.4, zf - 7.4, Min(2 * hw, 60), false);
        }
        void Pavilion()
        {
            double hw = 15.0 * n, zf = -12, zb = 18, h = 14, y = 41, cz = (zf + zb) / 2; Counter(-hw + 2, hw - 2, zf, 1.4, h, front); for (int i = 0; i < n; i++) Lay(-hw + 2 + (2 * hw - 4) * i / n, -hw + 2 + (2 * hw - 4) * (i + 1) / n, h, zf - 0.4, 1.2, i);
            Pointed(0, cz, hw + 3.4, (zb - zf) / 2 + 3.4, y, 20 + 3 * n, 1.75, roof); foreach (int q in new[] { -1, 1 }) { Post(q * hw, zf, 0, y); Post(q * hw, zb, 0, y); if (roof >= 2) Drape(q * hw, zf - 2.6, 1, y, -q, 9); if (backing == 2) Curtain(2, zb, 1, y - 1, q * hw, 1); Bar(q * hw, y - 1, zf, q * hw, zb); } for (int i = 1; i < n; i++) Post(-hw + 30 * i, zb, 0, y);
            Bar(-hw, y - 1.6, zf, hw, zf); Bar(-hw, y - 1.6, zb, hw, zb); Behind(-hw + 1, hw - 1, 0, y - 2, zb, 7); if (roof >= 2) Pennant(0, y + 19 + 3 * n, cz, 12, roof == 2 ? c0 : red); Hung(-hw, hw, y, zf, 3); Swag(-hw - 2, hw + 2, y, zf - 2.6, y - 2.6, zf); Sides(hw, zf, zb); Name_(0, y - 3, zf - 5.6, 2 * hw, false);
        }
        void Booth()
        {
            double hw = 13.0 * n + 4, z0 = -9, z1 = 17, e = 38, cz = (z0 + z1) / 2, hd = (z1 - z0) / 2, rise = 13; Boards(-hw, 0, z0, hw, 1.6, z1, 2, D); Boards(-hw, 1.6, z1 - 1.4, hw, e, z1, 0); double open = 33;
            foreach (int q in new[] { -1, 1 })
            {
                double x = q * (hw - 0.7); F(x - 0.7, 1.6, z0, x + 0.7, e + rise, z1, (xx, y, z) => y > e + rise * (1 - Abs(z - cz) / hd) ? 0 : y > e + 2 && y < e + 7 && Abs(z - cz) < 2.2 - Max(0, e + 4.6 - y) * 0.9 && !(y > e + 6 && Abs(z - cz) < 0.8) ? c0 : Frac((z + 100) / 4) * 4 < Px * 0.99 ? D[2] : W[(int)Floor((z + 100) / 4) % 2 == 0 ? 0 : 2]);
                foreach (double z in new[] { z0 + 0.9, z1 - 0.9 }) Bx(q * hw - 1.3, 0, z - 1.3, q * hw + 1.3, e + 1, z + 1.3, D[0]); Bx(Min(q * (hw - 1), q * (hw + 0.8)), e - 1.2, z0, Max(q * (hw - 1), q * (hw + 0.8)), e + 1, z1, D[2]); Bx(q * (hw - 2.6) - 1.2, 15, z0, q * (hw - 2.6) + 1.2, e, z0 + 1.6, W[0]);
            }
            Bx(-hw - 0.4, 1.6, z0 + 12, -hw + 0.8, 30, z0 + 22, D[0]); Boards(-hw - 0.9, 1.6, z0 + 13, -hw + 0.4, 29, z0 + 21, 2, D); O(-hw - 1.4, 15, z0 + 14.4, 0.9, gold);
            Counter(-hw + 1.6, hw - 1.6, z0 + 0.4, z0 + 11, 15, front, 0, false); Bx(-hw - 0.6, 13.6, z0 - 3.4, hw + 0.6, 15.2, z0 + 1, W[1]); for (int i = 0; i < n; i++) Lay(-hw + 3.4 + (2 * hw - 6.8) * i / n, -hw + 3.4 + (2 * hw - 6.8) * (i + 1) / n, 15.2, z0 - 2.6, z0 + 10.6, i);
            Boards(-hw, open, z0 - 0.4, hw, e, z0 + 1, 1); { double a = 3.4, len = 14; F(-hw + 1, open - 1, z0 - len, hw - 1, open + a + 2.4, z0, (x, y, z) => { double t = (z0 - z) / len, v = y - open - a * t; if (v < 0 || v > 1.5) return 0; return Abs(Abs(x) - hw + 5) < 1 || Abs(x) > hw - 2.2 || t > 0.88 || t < 0.1 ? D[1] : (int)Floor((x + 1000) / 4) % 2 == 0 ? c0 : c1; }); foreach (int q in new[] { -1, 1 }) R(q * (hw - 2.6), 23, z0 - 0.2, q * (hw - 2.6), open + a * 0.8, z0 - len * 0.8, 0.7, 0.7, D[0]); }
            Gabled(0, cz, hw + 3, hd + 4, e + 0.4 - 4 * rise / hd + 0.6, rise + 4 * rise / hd, 0, roof); if (roof < 2) Boards(-hw, e, z0, hw, e + 1, z1, 2); if (backing == 4) Shelves(-hw + 2, hw - 2, 1.6, 36, z1 - 1.4, 7, 7); else if (backing == 2) Curtain(-hw + 2, hw - 2, 2, 36, z1 - 3);
            HangRow(-hw + 5, hw - 5, open, z0 + 1.6, 3, 11); Festoon(-hw + 1.4, hw - 1.4, open + 3.8, z0 - 13.4); Sides(hw, z0 - 3, z1); Name_(0, e - 1, z0 - 5.4, 2 * hw, true);
        }
        void House()
        {
            double hw = 15.0 * n + 9, zw = 15, top = 66, h = 14, zf = -10, left = hw - 3, right = -hw + 19; byte pl = g.C(0xe6dcc4), pl1 = g.C(0xd8ccb0), dark = g.C(0x3a3f4a);
            Bricks(-hw, hw, 0, 9, zw, zw + 4, 4.5, 8); F(-hw, 9, zw + 0.6, hw, top, zw + 3.4, (x, y, z) => Noise(x / 9 + 40, y / 7, seed) > 0.72 ? pl1 : pl); foreach (double y in new[] { 9.0, 47, top - 2.4 }) Bx(-hw, y, zw, hw, y + 2.4, zw + 4, W[1]); int posts = 2 * n + 1; for (int i = 0; i <= posts; i++) { double x = -hw + 1.3 + (2 * hw - 2.6) * i / posts; Bx(x - 1.3, 9, zw, x + 1.3, top, zw + 4, W[0]); if (i < posts) { double x1 = -hw + 1.3 + (2 * hw - 2.6) * (i + 1) / posts; bool f = i % 2 == 0; R(f ? x : x1, 49, zw + 0.9, f ? x1 : x, top - 3, zw + 0.9, 0.9, 0.9, W[2]); } }
            // window and door
            double wx0 = right + 3, wx1 = left - 3; Bx(wx0 - 1.4, 16, zw - 0.6, wx1 + 1.4, 42, zw + 2, D[0]); Bx(wx0, 17.6, zw - 0.2, wx1, 40.6, zw + 2, dark); Bx(wx0 - 2.4, 15.4, zw - 2, wx1 + 2.4, 17, zw + 1, D[1]); { var was = fill; Shelf(wx0 + 1, wx1 - 1, 17.6, zw - 0.2 + 3.6, 11, 9); } int bars = Max(2, (int)Round((wx1 - wx0) / 9)); for (int i = 1; i < bars; i++) { double x = wx0 + (wx1 - wx0) * i / bars; Bx(x - 0.5, 17.6, zw - 0.8, x + 0.5, 40.6, zw + 0.4, D[0]); } Bx(wx0, 32, zw - 0.8, wx1, 33, zw + 0.4, D[0]); F(wx0, 33, zw - 0.6, wx1, 40.6, zw + 0.3, (x, y, z) => Frac((x + y) / 7) < 0.2 ? sky : glass);
            double dx = (-hw + right) / 2 + 0.6; Bx(dx - 7.4, 0, zw - 0.8, dx + 7.4, 37, zw + 2, D[0]); Boards(dx - 5.8, 1.4, zw - 1.2, dx + 5.8, 35.4, zw + 1, 0); foreach (double y in new[] { 8.0, 27 }) Bx(dx - 5.8, y, zw - 1.6, dx + 3, y + 1.4, zw, iron); O(dx + 4.4, 17, zw - 1.6, 0.9, gold); Bx(dx - 8, 0, zw - 6, dx + 8, 1.6, zw, stone1); Dangle("lantern", dx, 44, zw - 4, 0); Bx(dx - 0.5, 44, zw - 4.6, dx + 0.5, 45, zw, iron);
            Counter(right, left, zf, zf + 12, h, front); double w = left - right; for (int i = 0; i < n; i++) Lay(right + 0.4 + (w - 0.8) * i / n, right + 0.4 + (w - 0.8) * (i + 1) / n, h, zf - 0.4, zf + 11.8, i);
            if (roof >= 2) { double za = -19, y0 = 40, y1 = 49.6; double c = (left + right) / 2, half = w / 2 + 3; var was = g; g = g.At(I(c * u), 0, 0); Slant(half, za, zw + 0.6, y0, y1, roof); g = was; foreach (double x in new[] { right - 1, left + 1 }) { R(x, 30, zw - 0.2, x, y0 - 1.2, za + 3, 0.6, 0.6, iron); Bx(x - 0.9, 28, zw - 0.8, x + 0.9, 32, zw + 0.4, iron); } Bar(right - 2, y0 - 1.6, za + 2.4, left + 2, za + 2.4, 0.7); HangRow(right + 2, left - 2, y0 - 0.6, za + 3, 3, 11); Swag(right - 2, left + 2, y0, za + 0.8, 0, 0); }
            Around(left - 3, zf - 9, right + 4, zf - 9, (left + right) / 2, zf - 10, dx + 1, zf - 1, left + 10, zf + 6, left + 10, zf + 19, dx - 14, zf + 16); Name_((left + right) / 2, 51.4, zw - 1.6, w + 6, false); ex = dx - 4; ez = -8;
        }
        void WheelAt(double x, double y, double z, double r, double w, int spokes) => Turn(x, 0, z, 1, () => Wheel(g, -w / 2 * u, w / 2 * u, y * u, 0.5, r * u, spokes, iron, D[0], W));
        void Cart()
        {
            double hw = 12.0 * n + 1, hd = 9, f = 13.6, y = 41; F(-hw - 2, f - 1.6, -hd - 2, hw + 2, f + 5, hd + 2, (x, yy, z) => { double o = Max(0, yy - f) * 0.3, dx = Abs(x) - hw - o, dz = Abs(z) - hd - o; if (dx > 0 || dz > 0) return 0; if (yy < f) return W[(int)Floor((z + 100) / 4) % 2 == 0 ? 1 : 2]; bool rim = yy > f + 4; return dx > -1.2 || dz > -1.2 ? rim ? D[1] : c0 : 0; });
            WheelAt(-1, 9.6, -hd - 3.4, 9.6, 2.2, 10); WheelAt(-1, 9.6, hd + 3.4, 9.6, 2.2, 10); R(-1, 9.6, -hd - 3, -1, 9.6, hd + 3, 0.9, 0.9, iron); Bx(-3, 9, -hd, 1, f - 1.4, hd, D[2]); foreach (int q in new[] { -1, 1 }) { Bx(-hw + 2.4, 0, q * (hd - 2) - 1, -hw + 4.6, f - 1.4, q * (hd - 2) + 1, W[0]); Bx(-hw + 1, f - 3.4, q * (hd - 1) - 1, hw, f - 1.4, q * (hd - 1) + 1, D[1]); R(hw - 1, f - 2.4, q * (hd - 1), hw + 13, f + 1.6, q * (hd - 1.6), 1.1, 0.9, W[1]); R(hw + 11.5, f + 1.2, q * (hd - 1.6), hw + 15, f + 2, q * (hd - 1.6), 1.2, 1.2, brown); foreach (int j in new[] { -1, 1 }) Post(j * (hw - 0.4), q * (hd - 0.4), f, y, 1); }
            Bx(-hw + 1.4, f, 0.2, hw - 1.4, f + 3.6, hd - 1.2, W[2]); Lay(-hw + 1.4, hw - 1.4, f + 0.2, -hd + 0.6, 0.4, 1); Lay(-hw + 1.4, hw - 1.4, f + 3.6, 0.4, hd - 0.8, 4); foreach (int q in new[] { -1, 1 }) { Bar(-hw, y - 1, q * (hd - 0.4), hw, q * (hd - 0.4), 0.8); Bar(q * (hw - 0.4), y - 1, -hd, q * (hw - 0.4), hd, 0.8); }
            Gabled(0, 0, hw + 4, hd + 5, y - 2.4, 8, 0, roof); HangRow(-hw + 4, hw - 4, y - 1.8, -hd + 0.4, 3, 11); Swag(-hw - 3, hw + 3, y - 2.4, -hd - 4.2, y - 1.8, -hd + 0.4); Around(-hw - 6, -hd - 6, hw - 4, -hd - 12, -hw + 8, -hd - 12, -hw - 7, 6, 4, -hd - 13); Name_(0, y - 4, -hd - 7, 2 * hw, false);
        }
        void Wagon()
        {
            double hw = 14.0 * n + 5, hd = 12, f = 14, s = 23, zc = -hd - 1; Boards(-hw, f - 1.8, -hd, hw, f, hd, 2, D); foreach (int q in new[] { -1, 1 })
            {
                Boards(-hw, f - 1, q * hd - 0.8, hw, s, q * hd + 0.8, 1); Boards(q * (hw - 0.6) - 0.8, f - 1, -hd, q * (hw - 0.6) + 0.8, s, hd, 1); Bx(-hw - 0.6, s - 1.4, q * hd - 1.2, hw + 0.6, s, q * hd + 1.2, D[1]); Bx(-hw + 4, f - 5, q * 5 - 1.2, hw - 4, f - 1.8, q * 5 + 1.2, D[1]);
                foreach (int j in new[] { -1, 1 }) { double r = j > 0 ? 8.4 : 10.4; WheelAt(j * (hw - 9), r, q * (hd + 2.8), r, 2.2, 10); } R(hw - 1, f - 3, q * 4.6, hw + 24, 9, q * 5.6, 1.1, 0.9, W[1]); for (double x = -hw + 6; x < hw - 3; x += 9) Bx(x - 0.8, f - 1, q * hd - 1.3, x + 0.8, s, q * hd + 1.3, D[0]);
            }
            foreach (int j in new[] { -1, 1 }) { double r = j > 0 ? 8.4 : 10.4; R(j * (hw - 9), r, -hd - 2.4, j * (hw - 9), r, hd + 2.4, 1.1, 1.1, iron); Bx(j * (hw - 9) - 1.4, r - 0.6, -hd + 1, j * (hw - 9) + 1.4, f - 1.6, hd - 1, D[2]); } Bx(hw + 21, 8.4, -6.4, hw + 22.6, 10, 6.4, W[2]);
            double rise = 21, l = hd * 2.3; double V(double z) => s + rise * Sqrt(Max(0, 1 - Sq(z / (hd + 1.4)))); double open = hw - 6; bool cut = roof >= 2;
            if (cut) { Roof(roof, -hw + 0.5, hw - 0.5, -hd - 1.4, hd + 1.4, (x, z) => V(z), (x, z) => (x, (Abs(z) < 0.4 ? 0 : Asin(Min(1, Abs(z) / (hd + 1.4))) * (hd + rise) / 2)), l, (x, z) => !(z < -5 && Abs(x) < open), (x, z) => Abs(x) > hw - 2 || z > hd); R(-open - 1, V(-5) - 0.4, -6.4, open + 1, V(-5) - 0.4, -6.4, 1.7, 1.7, roof == 2 ? s0 : D[0]); foreach (int q in new[] { -1, 0, 1 }) R(q * open * 0.7, V(-5) - 2.4, -6.4, q * open * 0.7, V(-5) + 1.4, -6.4, 0.9, 0.9, gold); foreach (int q in new[] { -1, 1 }) for (int i = 0; i < 10; i++) { double a = i * PI / 10, b = (i + 1) * PI / 10; R(q * open, s + (rise - 1) * Sin(a), -(hd + 0.6) * Cos(a), q * open, s + (rise - 1) * Sin(b), -(hd + 0.6) * Cos(b), 0.7, 0.7, W[0]); } if (roof == 2 || roof == 7 || roof == 5) foreach (int q in new[] { -1, 1 }) F(-hw + 0.5, s - 0.6, q * (hd + 1) - 0.6, hw - 0.5, s + 8, q * (hd + 1) + 0.6, (x, y, z) => q < 0 && Abs(x) < open || Abs(z - q * (hd + 1)) > Max(0.5, 0.52 * Px) ? 0 : roof == 2 ? Cloth(x, l, l + 9) : roof == 5 ? straw : green1); if (roof == 2) { F(-hw + 0.6, s, -hd - 1, -hw + 1.8, s + rise, hd + 1, (x, y, z) => y > V(z) - 0.6 ? 0 : Cloth(z, y, rise)); } }
            Boards(-open, s - 1.4, zc - 9.4, open, s, zc + 2, 2); foreach (int q in new[] { -1, 1 }) { R(q * (open - 2), s - 1.4, zc - 7.6, q * (open - 2), f, zc + 0.4, 0.7, 0.7, D[0]); } for (int i = 0; i < n; i++) Lay(-open + 2 * open * i / n, -open + 2 * open * (i + 1) / n, s, zc - 9, zc + 1, i);
            if (backing != 1) Shelves(-open, open, f, f + 21, hd - 0.8, 7, 7); HangRow(-open + 2, open - 2, V(-5) - 2, -6.4, 3, 12); if (cut) Festoon(-open, open, V(-5) - 1.8, -7.4); Around(-hw - 7, -6, hw * 0.3, zc - 15, -hw * 0.35, zc - 15, hw * 0.75, zc - 14, -hw * 0.85, zc - 14, -hw - 8, 8); Name_(0, s + rise - 1, -4, 2 * open, true);
        }
        void OnCarpet()
        {
            double hw = 17.0 * n, hd = 16; Rug(hw, hd); double at = hw - 2; for (int r = 0; r < 2; r++) { int m = Max(2, (int)Round(at * 2 / 11.4)); for (int i = 0; i < m; i++) { double x = at - 2 * at * (i + 0.5) / m, z = -10.4 + r * 9.6; var t = Lie[goods].Split(' '); string k = t[Mod(i * 2 + r * 3 + seed, t.Length)]; if (k[1] == ':') k = "w:" + k.Substring(2); One(k, x, 1, z, i + r * 9 + seed); } }
            Bx(-9, 1, 6, 1, 2, 14, D[2]); Big(1.2, () => Put("cushion", hw * 0.12 / 1.2, 1 / 1.2, 11 / 1.2, seed)); double tx = Cut(hw * 0.5, 16); foreach (int q in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) Bx(-tx + q * 5 - 0.8, 1, 9 + j * 3 - 0.8, -tx + q * 5 + 0.8, 7, 9 + j * 3 + 0.8, D[0]); Boards(-tx - 6, 6, 5, -tx + 6, 7.4, 13, 2); { var t = Lie[goods].Split(' '); string k = "scales"; Put(goods == 15 || goods < 7 ? k : t[Mod(seed + 1, t.Length)][1] == ':' ? "teapot" : t[Mod(seed + 1, t.Length)], -tx, 7.4, 9, seed); }
            double px = hw * 0.55, py = 1, pz = 12; if (roof >= 2) { int m = Max(1, (n + 1) / 2); for (int i = 0; i < m; i++) { double cx = m == 1 ? 0 : -hw * 0.5 + hw * i / (m - 1.0); px = Low(cx + 9); R(px, py, pz, px, 47, 5, 1, 1, W[0]); R(px, 38, pz - 5, px, 47, 3, 0.9, 0.9, W[0]); Umbrella(px, 3, 20, 40, 8, roof); Skirt(px, 3, 19.4, 40, i * 5); L(px, 1, pz, new double[] { 0, 4, 2, 4, 3, 2 }, stone); } } else Masts(hw - 3, 15);
            double[] back = new double[2 * (n * 2 + 2)]; int c = back.Length / 2; for (int i = 0; i < c; i++) { back[2 * i] = (i % 2 == 0 ? 1 : -1) * (hw + 7 - i / 2 * 1.0); back[2 * i + 1] = 8 - i / 2 * 13; } Around(back); ex = -hw - 11; ez = -12;
        }
        void Rug(double hw, double hd)
        {
            byte p = c0, q = s0, r = c2; F(-hw - 2, 0, -hd, hw + 2, 1, hd, (x, y, z) => { double e = Min(hw - Abs(x), hd - Abs(z)); if (Abs(x) > hw) return Mod(I(z * u - 0.5), 2) == 0 ? cream : 0; if (e < 1.4) return r; if (e < 4) return Mod((int)Floor(x / 2.6 + 200) + (int)Floor(z / 2.6 + 200), 2) == 0 ? q : gold; if (e < 5.2) return r; double m = Abs(Frac((x + 14) / 28 + 40) * 28 - 14) / 11 + Abs(z) / (hd - 6); return m < 0.28 ? gold : m < 0.55 ? q : m < 0.68 ? r : m < 0.8 ? gold : Mod((int)Floor(x / 3 + 300), 4) == 0 && Mod((int)Floor(z / 3 + 300), 4) == 0 ? q : p; });
        }
        void Tables()
        {
            for (int i = 0; i < n; i++) { double c = (i - (n - 1) / 2.0) * 33; Counter(c - 13, c + 13, -8, 7, 13.6, front, i); Lay(c - 13, c + 13, 13.6, -8.4, 7, i); if (roof >= 2) { R(c, 0, 9.4, c, 43.6, 9.4, 1, 1, W[0]); L(c, 0, 9.4, new[] { 0, 4.4, 2, 4.4, 3, 1.8 }, stone); R(c, 37, 9.4, c, 43, 3.4, 0.7, 0.7, W[0]); Umbrella(c, 1, 18, 39, 8.4, roof); R(c, 43, 9.4, c, 44.4, 1, 0.8, 0.8, W[0]); Skirt(c, 1, 17.4, 39, i * 5); } }
            double hw = 16.5 * n; if (roof < 2) Masts(hw, 9.4); Around(hw + 1, -6, -hw - 1, -5, hw + 2, 8, -hw - 2, 8, 8, -16, -8, -16, hw - 6, -17, -hw + 6, -17); Name_(0, 2, -11, Min(26, 2 * hw), false); ex = -hw - 6; ez = -20;
        }
        void Steps()
        {
            double hw = 15.0 * n, d = 9.2, st = 7.6; int m = 4; double z0 = -m * d / 2; for (int i = 0; i < m; i++) { double y = (i + 1) * st, z = z0 + i * d; Boards(-hw + 1, i == 0 ? 0 : i * st - 0.4, z + 0.6, hw - 1, y - 1.2, z + 1.8, 1); Bx(-hw, y - 1.4, z, hw, y, z + d + 0.4, W[1]); Bx(-hw, y - 1.4, z - 0.4, hw, y - 0.2, z + 0.4, i % 2 == 0 ? D[1] : D[2]); for (int j = 0; j < n; j++) Lay(-hw + 1.4 + (2 * hw - 2.8) * j / n, -hw + 1.4 + (2 * hw - 2.8) * (j + 1) / n, y, z, z + d, i * 3 + j); }
            foreach (int q in new[] { -1, 1 }) F(q * hw - 0.8, 0, z0 + 0.4, q * hw + 0.8, m * st + 3, z0 + m * d + 1.4, (x, y, z) => { double t = (z - z0) / d, top = (Floor(Clamp(t, 0, m - 0.01)) + 1) * st; return y > top ? 0 : W[(int)Floor(y / 4) % 2 == 0 ? 1 : 2]; }); Boards(-hw, 0, z0 + m * d, hw, m * st, z0 + m * d + 1.4, 0);
            double zb = z0 + m * d + 1; if (roof >= 2) { double y = 58; foreach (int q in new[] { -1, 1 }) { Post(q * (hw + 1.8), z0 + 1, 0, y - 1); Post(q * (hw + 1.8), zb, 0, y + 9.2); } Bar(-hw - 1, y - 2, z0 + 1, hw + 1, z0 + 1); Bar(-hw - 1, y + 7.4, zb, hw + 1, zb); Slant(hw + 5, z0 - 6, zb + 2, y - 1.4, y + 10.2, roof); Swag(-hw - 3, hw + 3, y - 1.4, z0 - 5.2, 0, 0); }
            else if (backing > 1) { foreach (int q in new[] { -1, 1 }) Post(q * (hw - 1), zb, 0, m * st + 20, 1.2); Bar(-hw, m * st + 19, zb, hw, zb); Behind(-hw + 2, hw - 2, m * st, m * st + 18, zb, 5); Festoon(-hw + 1, hw - 1, m * st + 19, zb - 1.3); }
            else Masts(hw - 1, zb + 1.6, m * st + 20);
            Around(hw + 7, -10, -hw - 7, -9, hw + 8, 3, -hw - 8, 4, hw - 5, z0 - 8, -hw + 6, z0 - 8); Name_(0, roof >= 2 ? 56 : m * st + 12, roof >= 2 ? z0 - 7 : zb - 1.6, 2 * hw, roof < 2 && backing < 2); if (sign == 2 && roof < 2) foreach (int q in new[] { -1, 1 }) Bx(q * Min(hw - 3, 9) - 0.8, m * st, zb - 0.8, q * Min(hw - 3, 9) + 0.8, m * st + 14, zb + 0.6, D[0]);
        }
        void Yatai()
        {
            double hw = 13.0 * n + 4, z0 = -9, z1 = 11, h = 15, y = 44; Boards(-hw, 5, z0, hw, h - 1.2, z0 + 1.4, 0); Boards(-hw, 5, z1 - 1.4, hw, h - 1.2, z1, 0); foreach (int q in new[] { -1, 1 }) Boards(q * (hw - 0.6) - 0.7, 5, z0, q * (hw - 0.6) + 0.7, h - 1.2, z1, 1); Bx(-hw - 0.4, 4, z0 - 0.4, hw + 0.4, 6, z1 + 0.4, D[1]); Boards(-hw - 1, h - 1.4, z0 - 4, hw + 1, h, z1 + 0.6, 2);
            foreach (int q in new[] { -1, 1 }) { WheelAt(hw - 11, 7.4, q > 0 ? z1 + 1.8 : z0 - 1.8, 7.4, 1.8, 8); Bx(-hw + 3, 0, (q > 0 ? z1 - 2 : z0 + 2) - 1, -hw + 5, 5, (q > 0 ? z1 - 2 : z0 + 2) + 1, D[0]); foreach (double z in new[] { z0 + 0.6, z1 - 0.8 }) Post(q * (hw - 0.6), z, h - 1, y, 1.1); R(hw - 1, 6, q > 0 ? z1 - 2 : z0 + 2, hw + 15, 9, q > 0 ? z1 - 2 : z0 + 2, 1, 0.9, W[1]); } R(hw - 11, 7.4, z0 - 1, hw - 11, 7.4, z1 + 1, 0.9, 0.9, iron); Bx(hw + 12.4, 8, z0 + 1.4, hw + 14, 9.4, z1 - 1.4, W[2]);
            Bx(-hw, y - 2, z0 - 0.2, hw, y, z0 + 1.4, W[1]); Bx(-hw, y - 2, z1 - 1.6, hw, y, z1, W[1]); Gabled(0, 1, hw + 5, 16, y - 1.4, 11, 0, roof, 1.6); foreach (int q in new[] { -1, 1 }) F(q * (hw - 0.6) - 0.6, y - 1, z0, q * (hw - 0.6) + 0.6, y + 9, z1, (x, yy, z) => yy > y + 8.4 - Abs(z - 1) * 0.9 ? 0 : W[(int)Floor(yy / 3) % 2 == 0 ? 1 : 2]);
            { double top = y - 2, w = 8.4; int m = (int)Round(2 * hw / w); w = (2 * hw - 1) / m; for (int i = 0; i < m; i++) { double c = hw - 0.5 - w * (i + 0.5), b = top - 11; F(c - w / 2 + 0.5, b, z0 - 1.8, c + w / 2 - 0.5, top, z0 - 0.2, (x, yy, z) => { if (Abs(z - z0 + 1 - 0.3 * Sin(x * 0.9)) > Max(0.5, 0.52 * Px)) return 0; double r = Sqrt(Sq(x - Low(c)) + Sq(yy - b - 5)); return r < 2.7 && (i % 2 == 0 ? r > 1.5 : Abs(x - Low(c)) < 0.9 || Abs(yy - b - 5) < 0.6) ? s0 : yy < b + 1 ? c2 : c0; }); } Bx(-hw - 1, top - 0.6, z0 - 1.6, hw + 1, top + 0.4, z0 - 0.4, tan); }
            foreach (int q in new[] { -1, 1 }) { double x = Low(q * (hw + 2.4)); Bx(x - 0.4, y - 4, z0 - 4.4, x + 0.4, y - 1, z0 - 3.6, black); Paper(x, y - 15, z0 - 4, 3.6, 11, g.C(0xd8432f), g.C(0xf07a4a)); Bx(x - 0.4, y - 12, z0 - 8, x + 0.4, y - 7, z0 - 7, black); Bx(x - 1.2, y - 9.6, z0 - 8, x + 1.2, y - 9, z0 - 7, black); }
            bool own = a["goods"] == 0; for (int i = 0; i < n; i++) Lay(-hw + 1 + (2 * hw - 2) * i / n, -hw + 1 + (2 * hw - 2) * (i + 1) / n, h, z0 - 3.6, z0 + 8, i, own ? "ramen sushi t:fish sake skewers ramen t:salmon sushi" : null); if (backing > 1) { if (backing == 4) Shelves(-hw + 1.4, hw - 1.4, h, y - 5, z1 - 0.6, 6.6, 7); else Behind(-hw + 1, hw - 1, h, y - 2, z1 - 1, 7); }
            for (int i = 0; i < 2 * n; i++) { double x = -hw + 6 + (2 * hw - 12) * (i + 0.5) / (2 * n), z = z0 - 13; L(x, 8, z, new[] { 0, 3.4, 1.6, 3.6 }, i % 2 == 0 ? c0 : D[1]); for (int q = 0; q < 4; q++) { double b = q * PI / 2 + PI / 4; R(x + 1.8 * Cos(b), 8, z + 1.8 * Sin(b), x + 2.8 * Cos(b), 0.6, z + 2.8 * Sin(b), 0.6, 0.6, W[0]); } }
            Swag(-hw + 2, hw - 2, y - 1.4, -14.2, y - 1.8, z0 + 0.6, 0, 2.6); Around(-hw - 6, z0 + 4, hw + 7, z0 - 8, -hw - 7, z0 + 16, -hw - 6, z0 - 10); Name_(0, y - 1, z0 - 7.2, 2 * hw, false); ex = -hw - 9; ez = z0 - 14;
        }
        void Boat()
        {
            double hl = 21.0 * n + 6, b = 12; double Lo(double t) => 10 * Pow(Abs(t), 3.4); double Hi(double t) => 10 + 11 * Pow(Abs(t), 2.6); double Wd(double t, double v) => b * Pow(Max(0, 1 - Pow(Abs(t), 2.6)), 0.75) * (0.62 + 0.38 * Sqrt(Clamp(v, 0, 1))) + 1.4 * (1 - Abs(t)); bool In(double x, double y, double z, double o) { double t = x / (hl - o * 1.4); if (Abs(t) >= 1) return false; double lo = Lo(x / hl) + o, hi = Hi(x / hl); return y >= lo && y <= hi && Abs(z) <= Wd(t, (y - lo) / (hi - lo)) - o; }
            F(-hl, 0, -b - 2, hl, 22, b + 2, (x, y, z) => { if (!In(x, y, z, 0) || In(x, y, z, 1.5)) return 0; double t = x / hl, hi = Hi(t) - y; if (hi < 1.3) return D[1]; if (hi < 4.4) return c0; if (hi < 5.4) return s0; int p = (int)Floor(hi / 2.6); return Frac(hi / 2.6) * 2.6 < Px * 0.99 ? D[2] : W[p % 2 == 0 ? 1 : 2]; });
            double x0 = -hl * 0.66, x1 = hl * 0.66, dk = 6.4; F(-hl * 0.86, dk - 1.2, -b, hl * 0.86, dk, b, (x, y, z) => In(x, y, z, 0.9) ? W[(int)Floor((x + 1000) / 4) % 2 == 0 ? 0 : 2] : 0); foreach (double x in new[] { -hl * 0.72, hl * 0.72 }) F(x - 1.6, 5, -b, x + 1.6, Hi(0.72), b, (xx, y, z) => y > Hi(0.72) - 1.6 && In(xx, y, z, 0.6) ? D[1] : 0);
            double mid = -hl * 0.14; double go = Wd(0.5, 1) - 1.6; { double y = 9.6; Bx(mid + 1, dk, -go + 1, x1 - 2, y, go - 1, W[2]); int m = Max(1, (int)Round((x1 - mid) / 26)); for (int i = 0; i < m; i++) { double p = mid + 1 + (x1 - mid - 3) * i / m, q = mid + 1 + (x1 - mid - 3) * (i + 1) / m; Lay(p, q, y, -go + 0.4, -0.2, i); Lay(p, q, y + 2.6, 0, go - 0.4, i + 4); Bx(p, y, 0, q, y + 2.6, go - 1, W[2]); } }
            if (roof >= 2) { double r0 = x0 + 2, r1 = mid - 1, y = 26, hd = b + 1; Roof(roof, r0 - 2, r1 + 2, -hd, hd, (x, z) => y + 11 * Sqrt(Max(0, 1 - Sq(z / (hd + 0.6)))), (x, z) => (x - (r0 + r1) / 2, Asin(Min(1, Abs(z) / (hd + 0.6))) * 13), 20); foreach (double x in new[] { r0 + 0.4, r1 - 0.4 }) foreach (int q in new[] { -1, 1 }) R(x, 8, q * (b - 1), x, y + 4, q * (b - 0.4), 0.9, 0.9, W[0]); HangRow(r0 + 3, r1 - 1, y + 3.4, -b + 1.4, 3, 9); Bar(r0, y + 4, -b + 1.4, r1, -b + 1.4, 0.7); Swag(r0 - 1, r1 + 1, y + 3.2, -b - 0.2, 0, 0, 0, 2); }
            L(x0 + 8, dk, -3, new[] { 0, 6, 0.9, 5.4, 4.4, 0.8 }, straw, 0, (yy, t) => Mod((int)Floor(yy * 1.2), 2) == 0 ? straw : straw1); Big(1.1, () => Put("cushion", (x0 + 20) / 1.1, dk / 1.1, 2 / 1.1, seed + 1)); R(x0 - 6, 15, b * 0.55, x0 + 34, 12.6, b * 0.8, 0.8, 0.8, W[1]); F(x0 - 17, 13, b * 0.4, x0 - 5, 18, b * 0.62, (x, y, z) => Sq((x - x0 + 11) / 6) + Sq((y - 15.4) / 2.3) < 1 && Abs(z - b * 0.51) < 0.8 ? W[0] : 0);
            foreach (int q in new[] { -1, 1 }) { double t = q * 0.93, x = t * hl; if (q > 0) { for (int i = 0; i < 9; i++) O(x + 0.8 * Sin(i * 2.4), Hi(t) + 0.6 + 0.5 * Cos(i * 1.7), Wd(t, 1) * 0.9 * Cos(i * 0.8), 1.5, Hue(i % 3 * 3)); for (int i = 0; i < 3; i++) Bx(x - 1.4 + i, Hi(t) - 8 - i, -1.6 - Wd(t, 1), x - 0.4 + i, Hi(t), -0.6 - Wd(t, 1), new[] { red, yellow, green }[i]); } }
            Around(); Name_(roof >= 2 ? (x0 + mid) / 2 : 0, roof >= 2 ? 36 : 2, roof >= 2 ? -4 : -b - 2, roof >= 2 ? mid - x0 : hl, roof >= 2); ex = -hl * 0.2; ez = -b - 12;
        }
        void OnBarrels()
        {
            double hw = 15.0 * n + 1, h = 14.6; int m = n + 1; for (int i = 0; i < m; i++) Barrel(-hw + 7 + (2 * hw - 14) * i / (m - 1.0), 0, -5, 6, h - 1.6, null, i); for (int i = 0; i < 3; i++) Bx(-hw + Any(i, 81) * 3, h - 1.6, -12.4 + i * 5, hw - Any(i, 82) * 3, h, -12.4 + i * 5 + (i < 2 ? 5 - Px * 0.4 : 5), W[i]); for (int i = 0; i < 2; i++) Bx(-hw + 4, h - 1.6, -12.4 + (i + 1) * 5 - Px, hw - 4, h - Px, -12.4 + (i + 1) * 5, D[2]);
            for (int i = 0; i < n; i++) Lay(-hw + 3 + (2 * hw - 6) * i / n, -hw + 3 + (2 * hw - 6) * (i + 1) / n, h, -12, 2, i); if (roof >= 2) { foreach (int q in new[] { -1, 1 }) { R(q * (hw + 1.4), 0, -12, q * (hw + 1.4), 40, -12, 1, 1, W[0]); R(q * (hw + 1.4), 0, 12, q * (hw + 1.4), 47.4, 12, 1, 1, W[0]); } R(-hw - 3, 39.6, -12, hw + 3, 39.6, -12, 0.9, 0.9, W[1]); R(-hw - 3, 47.4, 12, hw + 3, 47.4, 12, 0.9, 0.9, W[1]); Slant(hw + 4, -19, 14, 39.6, 50.8, roof); HangRow(-hw + 4, hw - 4, 38.8, -12, 3, 11); Swag(-hw - 2, hw + 2, 39.6, -18.2, 0, 0); if (backing > 1) Behind(-hw, hw, 0, 46, 12, 7); } else Masts(hw + 1.4, 8);
            Around(hw + 7, -6, -hw - 7, -5, hw * 0.1, -5, hw + 7, 6, -hw - 8, 8, hw - 6, -19, -hw + 7, -19); Name_(0, 1.6, -13.4, 2 * hw - 16, false); ex = -hw - 5; ez = -20;
        }
        void Island()
        {
            double hs = 9 + 11.0 * n, y = 43, h = 14, d = 11; for (int t = 0; t < 4; t++) Turn(0, 0, 0, t, () => { Counter(-hs + 1.6, hs - 1.6, -hs + 0.8, -hs + d, h, front, t, false); Post(-hs, -hs, 0, y); Bar(-hs, y - 1, -hs, hs, -hs); });
            for (int t = 0; t < 4; t++) Turn(0, 0, 0, t, () => { double x0 = -hs + d + 1, x1 = hs - 1.4; int m = Max(1, (int)Round((x1 - x0) / 30)); for (int i = 0; i < m; i++) Lay(x0 + (x1 - x0) * i / m, x0 + (x1 - x0) * (i + 1) / m, h, -hs - 0.4, -hs + d, t * 3 + i); Hung(-hs, hs, y, -hs, t); Swag(-hs - 3, hs + 3, y - 1, -hs - 4.6, y - 2, -hs, t * 5); });
            Post(0, 0, 0, y + 6, 2); if (backing == 4 || n > 1) for (int t = 0; t < 4; t++) Turn(0, 0, 0, t, () => { double s = 3 + 3.0 * n; for (int i = 0; i < 2; i++) { Bx(-s, 15 + i * 12, -s, s, 16.2 + i * 12, 0, W[1]); Shelf(-s + 1, s - 1, 16.2 + i * 12, -s + 3.6, 10, t * 5 + i); } Bx(-s, 0, -s, -s + 1.6, 40, -s + 1.6, D[0]); }); else { Lamp(0, y - 12, -3.6, 1.2, iron, glow); }
            Pointed(0, 0, hs + 5.4, hs + 5.4, y - 1, 17 + 3 * n, 1.25, roof); if (roof >= 2) { O(0, y + 17.6 + 3 * n, 0, 1.8, gold); Pennant(0, y + 18 + 3 * n, 0, 9, roof == 2 ? c0 : red); } Around(hs + 7, -hs + 4, -hs - 7, -hs + 5, hs + 8, 6, -hs - 8, 4, hs - 6, -hs - 8, -hs + 7, -hs - 8, 0, -hs - 9); Name_(0, y - 3, -hs - 7.4, 2 * hs, false); ex = -hs + 2; ez = -hs - 20;
        }
        void Arches()
        {
            double s = 34, hw = s * n / 2 + 4, ow = 13.4, sp = 32, rise = 8.4, top = 45, z0 = 0, z1 = 5, h = 15; byte pl = g.C(0xe6dcc4); double Cx(double x) => (Floor(Clamp((x + s * n / 2) / s, 0, n - 0.001)) + 0.5) * s - s * n / 2; bool Open(double x, double y, double o) { double d = x - Cx(x); return Abs(d) < ow + o && y < sp + (rise + o) * Sqrt(Max(0, 1 - Sq(d / (ow + o)))); }
            Bricks(-hw, hw, 0, top, z0, z1, 4.6, 9, (x, y) => !(y > h - 1.6 && Open(x, y, 0))); F(-hw, h - 1.6, z0 - 0.7, hw, top, z0 + 1.6, (x, y, z) => { if (Open(x, y, 0) || !Open(x, y, 3.4)) return 0; double d = x - Cx(x), an = y > sp ? Atan2((y - sp) / rise, d / ow) * 5.4 : (y - 100) / 4.4; return Mod((int)Floor(an), 2) == 0 ? stone1 : stone2; });
            Bricks(-hw, -hw + 4, 0, top, z1, 24, 4.6, 9); Bricks(hw - 4, hw, 0, top, z1, 24, 4.6, 9); Boards(-hw + 4, 0, 22.6, hw - 4, top, 24, 0, D); Boards(-hw, 0, z1, hw, 1.4, 24, 0, D); Boards(-hw, top, z0, hw, top + 1.4, 24, 0, D);
            for (int i = 0; i < n; i++)
            {
                double c = -s * n / 2 + s * (i + 0.5); Boards(c - ow - 1, h - 1.6, z0 - 9, c + ow + 1, h, z1 + 3, 2); foreach (int q in new[] { -1, 1 }) { R(c + q * (ow - 2), 5, z0 - 0.4, c + q * (ow - 2), h - 1.8, z0 - 7, 1, 1, D[0]); } if (front == 2) F(c - ow - 1.6, h - 9, z0 - 10.4, c + ow + 1.6, h + 0.4, z0 - 8.4, (x, y, z) => Abs(z - z0 + 9.4 - 0.4 * Sin(x)) > Max(0.5, 0.52 * Px) || y < h - 3.4 - Fringe(x - c) ? 0 : Cloth(x - c, h - y, 9)); Lay(c - ow, c + ow, h, z0 - 8.6, z1 + 2, i); if (backing == 4) Shelves(c - ow, c + ow, 4, 38, 22.6, 7, i * 3); else if (backing == 2) Curtain(c - ow, c + ow, 2, 40, 20); HangRow(c - ow + 3, c + ow - 3, 37.6, z1 - 2, i, 11); Bx(c - ow, 37.4, z1 - 2.8, c + ow, 38.6, z1 - 1.2, iron);
            }
            // half-timbered floor above and a narrow roof over the counter
            double up = top + 1.4, hi = up + 24; F(-hw, up, z0 - 0.6, hw, hi, 24, (x, y, z) => z > z0 + 2 && z < 22 && Abs(x) < hw - 2 ? 0 : pl); Boards(-hw - 0.6, hi, z0 - 2, hw + 0.6, hi + 1.4, 24.6, 0, D); foreach (int q in new[] { -1, 1 }) { double e = q * (hw - 0.9); foreach (double z in new[] { 12.0, 22.7 }) Bx(e - 1.3, up, z - 1.3, e + 1.3, hi, z + 1.3, W[0]); foreach (double y in new[] { up, hi - 2.4 }) Bx(e - 1.4, y, z0, e + 1.4, y + 2.4, 24, W[2]); R(e, up + 2, 12, e, hi - 2, 1.5, 0.9, 0.9, W[2]); } foreach (double y in new[] { up, hi - 2.4 }) Bx(-hw - 0.4, y, z0 - 2, hw + 0.4, y + 2.4, z0 + 2.6, W[1]); int k = 3 * n + 1; for (int i = 0; i <= k; i++) { double x = -hw + 1.3 + (2 * hw - 2.6) * i / k; Bx(x - 1.3, up, z0 - 1.6, x + 1.3, hi, z0 + 2.4, W[0]); if (i == k) break; double w = (2 * hw - 2.6) / k; if (i % 3 == 0) { R(x, up + 2, z0 - 0.6, x + w, hi - 2, z0 - 0.6, 0.9, 0.9, W[2]); } else if (i % 3 == 1 || n == 1) { double a0 = x + w / 2; Bx(a0 - w / 2 + 2.4, up + 8, z0 - 1.6, a0 + w / 2 - 2.4, up + 19, z0 + 1, D[0]); Bx(a0 - w / 2 + 3.4, up + 9, z0 - 1.8, a0 + w / 2 - 3.4, up + 18, z0 + 1, glow); Bx(a0 - 0.5, up + 9, z0 - 2.4, a0 + 0.5, up + 18, z0, D[0]); Bx(a0 - w / 2 + 3.4, up + 13, z0 - 2.4, a0 + w / 2 - 3.4, up + 14, z0, D[0]); Bx(a0 - w / 2 + 1.8, up + 7, z0 - 3, a0 + w / 2 - 1.8, up + 8.4, z0, D[1]); } }
            if (roof >= 2) { Slant(hw + 1.6, z0 - 14, z0 - 0.6, top - 1.4, top + 5.4, roof); for (int i = 0; i <= n; i++) { double x = Clamp(-s * n / 2 + s * i, -hw + 2, hw - 2); R(x, top - 9, z0 - 0.4, x, top - 1.4, z0 - 11, 0.9, 0.9, D[0]); } Bar(-hw, top - 1.4, z0 - 11.6, hw, z0 - 11.6, 0.8); Swag(-hw + 1, hw - 1, top - 1.4, z0 - 13.2, 0, 0, 0, 2.6); }
            Around(hw - 2, z0 - 8, -hw + 1, z0 - 8, hw + 7, z0 - 1, -hw - 7, z0, 0, z0 - 15, hw - 12, z0 - 16); Name_(0, up + 3, z0 - 3.4, 2 * hw * 0.8, false); ex = -hw - 6; ez = z0 - 14;
        }
        void Heaps()
        {
            double hw = 14.0 * n + 3; F(-hw, 0, -16, hw, 1, 17, (x, y, z) => { double e = Min(hw - Abs(x), 16.5 - Abs(z - 0.5)); return e < 1.4 ? c0 : Mod((int)Floor(x / 2 + 300) + (int)Floor(z / 2 + 300), 2) == 0 ? straw : straw1; }); var low = new List<string>(); var tall = new List<string>(); foreach (string k in Stand[goods].Split(' ')) (k[0] == 's' || k[0] == 'o' || k[0] == 'k' || k[0] == 'l' || k[0] == 'f' ? tall : low).Add(k); if (tall.Count == 0) tall = low; if (low.Count == 0) low = tall;
            var was = g; g = g.At(0, Max(1, I(u)), 0); for (int r = 0; r < 3; r++) { double step = r == 0 ? 12.6 : r == 1 ? 13.4 : 12.4; int m = Max(1, (int)Floor((2 * hw - 2) / step)); for (int i = 0; i < m; i++) { double x = hw - 1 - (2 * hw - 2) * (i + 0.5) / m, z = r == 0 ? 10 : r == 1 ? -1 : -11; if (r == 0 && i == m / 2 && m > 2) { Bx(x - 5, 0, z - 4, x + 5, 7, z + 4, W[1]); Boards(x - 6, 6, z - 5, x + 6, 7.4, z + 5, 0); Put("scales", x, 7.4, z, seed); continue; } var t = r == 0 ? tall : low; string k = t[Mod(i + r * 2 + seed - 1, t.Count)]; if (r == 2 && k[0] == 'c') { Tray(x - 6, x + 6, 0, z - 4.6, z + 4.6, k.Substring(2) == "edams" ? "bun" : k.Substring(2), i + r * 7 + seed, 2.4, true); continue; } Ground(k, x, z, i + r * 7 + seed); } } g = was;
            if (roof >= 2) { foreach (int q in new[] { -1, 1 }) { R(q * (hw + 1), 0, -14, q * (hw + 1), 39, -14, 1, 1, W[0]); R(q * (hw + 1), 0, 16, q * (hw + 1), 47.4, 16, 1, 1, W[0]); } R(-hw - 3, 38.8, -14, hw + 3, 38.8, -14, 0.9, 0.9, W[1]); R(-hw - 3, 47.6, 16, hw + 3, 47.6, 16, 0.9, 0.9, W[1]); Slant(hw + 4, -20, 18, 39.6, 51, roof); HangRow(-hw + 4, hw - 4, 38, -14, 3, 11); Swag(-hw - 2, hw + 2, 39.6, -19.2, 0, 0); if (backing > 1) Behind(-hw, hw, 0, 46, 16, 7); } else Masts(hw + 1, 16);
            Around(hw + 7, -4, -hw - 7, -3, hw + 8, 9, -hw - 8, 10); ex = -hw - 6; ez = -16;
        }

        public GeneratedShape Build()
        {
            switch (kind) { case 0: Awning(); break; case 1: GableStall(); break; case 2: Pavilion(); break; case 3: Booth(); break; case 4: House(); break; case 5: Cart(); break; case 6: Wagon(); break; case 7: OnCarpet(); break; case 8: Tables(); break; case 9: Steps(); break; case 10: Yatai(); break; case 11: Boat(); break; case 12: OnBarrels(); break; case 13: Island(); break; case 14: Arches(); break; default: Heaps(); break; }
            if (sign == 2 && sw > 0) NameBoard(sx, sy, sz, sw, prop); if (sign == 3 || sign == 2 && sw <= 0) { if (double.IsNaN(ex)) { ex = -15.0 * n - 7; ez = -27; } Easel(ex, ez); }
            if (state == 3 || state == 4) { var hard = new HashSet<byte>(); foreach (var c in W) hard.Add(c); foreach (var c in D) hard.Add(c); foreach (var c in new[] { c0, c1, c2, s0, s1, s2, stone, stone1, stone2, straw, straw1 }) hard.Add(c); if (state == 3) Overgrow(g, 1.5 * u, seed, g.C(0x5d7a3e), g.C(0x76904a), c => !hard.Contains(c)); }
            Sky(); Level(g.S); Crumbs(g.S, 3, 1600, state == 4); Join(g.S, Max(1, (int)Ceiling(a["size"] / 100.0))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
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
    /// <summary>Wheel in the plane z-y between x0 and x1. spokes 0: made of planks.</summary>
    static void Wheel(Pen g, double x0, double x1, double cy, double cz, double r, int spokes, byte tyre, byte hub, byte[] wood)
    {
        double t = Max(1.6, r * 0.17), iron = tyre == 0 ? 0 : Max(1, r * 0.07), h = Max(1.5, r * 0.2), mid = (x0 + x1) / 2, bar = Max(0.72, r * 0.055), plank = Max(2, r * 0.42);
        g.Fill(x0, cy - r, cz - r, x1, cy + r, cz + r, (x, y, z) =>
        {
            double q = Sqrt(Sq(y - cy) + Sq(z - cz)); if (q > r) return 0;
            if (q > r - iron) return tyre;
            if (q < h) return hub;
            if (spokes == 0) return Abs(y - cy) < Max(1, r * 0.12) && Abs(x - mid) > (x1 - x0) / 2 - 1 && q < r * 0.8 ? wood[0] : (int)Floor((z - cz + 100 * plank) / plank) % 2 == 0 ? wood[1] : wood[2];
            if (q > r - t - iron) return wood[2];
            if (Abs(x - mid) > Max(0.6, (x1 - x0) * 0.3)) return 0;
            for (int i = 0; i < spokes; i++) { double b = 2 * PI * (i + 0.5) / spokes; if ((z - cz) * Cos(b) + (y - cy) * Sin(b) > 0 && Abs(-(z - cz) * Sin(b) + (y - cy) * Cos(b)) <= bar) return wood[0]; }
            return 0;
        });
        double o = Max(1, r * 0.06); Rod(g, x0 - o, cy, cz, x1 + o, cy, cz, h * 0.6, h * 0.6, hub, true);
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
