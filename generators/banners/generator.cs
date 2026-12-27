using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class BannersGenerator : IShapeGenerator
{
    public string Name => "Banners";
    public string DisplayName => Lang.L("Banners, flags and coats of arms", "Знамёна, флаги и гербы");
    public string Description => Lang.L(
        "Heraldry put together from parts: 21 ways to divide the field, 17 bands and crosses, 54 figures from lions and griffins to a gear, 12 colours. On a post with banners, a gonfalon, a flagpole, a long standard, lances, a string of pennants, a carved coat of arms with supporters, a shield with crossed weapons, a Roman vexillum, nobori or a throne under a canopy.",
        "Геральдика, которую собираешь по частям: 21 деление поля, 17 полос и крестов, 54 фигуры от льва и грифона до шестерни, 12 цветов. На столбе со знамёнами, гонфалоне, флагштоке, длинном штандарте, копьях, гирлянде флажков, на резном гербе со щитодержателями, щите со скрещённым оружием, римском вексиллуме, нобори или над троном под балдахином.");

    static readonly string[] Kinds = {
        "Post|Timber post with banners|Деревянный столб со знамёнами", "Pillar|Stone pillar with banners|Каменный столб со знамёнами", "Wall|Gonfalon on the wall|Гонфалон на стене", "Street|Street banner on a wall pole|Знамя на кронштейне поперёк стены", "Gonfalon|Gonfalon on a staff|Хоругвь на древке",
        "Flagpole|Flag on a flagpole|Флаг на флагштоке", "Standard|Long standard on a lance|Длинный штандарт на копье", "Lances|Lances with pennons|Копья с вымпелами", "Bunting|String of pennants|Гирлянда флажков", "Arms|Carved coat of arms|Резной герб", "Shield|Shield on the wall|Щит на стене", "Vexillum|Roman vexillum|Римский вексиллум", "Nobori|Japanese nobori|Японские нобори", "Throne|Throne under a canopy|Трон под балдахином" };
    static readonly string[] Fields = {
        "Auto|Auto|Авто", "Plain|One colour|Один цвет", "PerPale|Halves, upright|Рассечено: лево и право", "PerFess|Halves, level|Пересечено: верх и низ", "PerBend|Slanted halves|Скошено справа", "PerBendSin|Slanted halves, other way|Скошено слева", "Quarterly|Quarters|Четверти", "PerSaltire|Four triangles|Четыре треугольника", "PerChevron|Under a chevron|Стропило: верх и низ", "PerPall|Three parts|Три части вилообразно",
        "TriPale|Three upright stripes|Три вертикальные полосы", "TriFess|Three level stripes|Три горизонтальные полосы", "Paly|Many upright stripes|Много вертикальных полос", "Barry|Many level stripes|Много горизонтальных полос", "Bendy|Slanted stripes|Косые полосы", "Chevronny|Chevrons|Стропила", "Chequy|Checks|Шахматное", "Lozengy|Diamonds|Ромбы", "Gyronny|Eight wedges|Восемь клиньев", "Vair|Vair fur|Беличий мех", "Ermine|Ermine fur|Горностаевый мех", "Rays|Rays|Лучи" };
    static readonly string[] Ordinaries = {
        "None|None|Нет", "Pale|Upright band|Столб", "Fess|Level band|Пояс", "Bend|Slanted band|Перевязь справа", "BendSin|Slanted band, other way|Перевязь слева", "Chevron|Chevron|Стропило", "Cross|Cross|Крест", "Saltire|Saltire|Косой крест", "Nordic|Nordic cross|Скандинавский крест", "Chief|Band along the top|Глава", "Base|Band along the bottom|Оконечность", "Pile|Wedge|Клин", "Pall|Pall|Вилообразный крест", "Bordure|Border|Кайма", "Orle|Inner border|Внутренняя кайма", "Canton|Corner square|Квадрат в углу", "Roundel|Disc|Круг", "Lozenge|Diamond|Ромб" };
    static readonly string[] Tinctures = { "Auto|Auto|Авто", "Red|Red|Красный", "Blue|Blue|Синий", "Green|Green|Зелёный", "Purple|Purple|Пурпурный", "Black|Black|Чёрный", "Gold|Gold|Золотой", "White|White|Белый", "Orange|Orange|Оранжевый", "Murrey|Dark red|Бордовый", "Sky|Sky blue|Голубой", "Grey|Grey|Серый", "Brown|Brown|Коричневый" };
    static readonly int[] TinctureRgb = { 0xb3282d, 0x2b4f9c, 0x2f7a43, 0x6b3a86, 0x2a2a30, 0xe4b53a, 0xf1eee4, 0xdb7426, 0x74213a, 0x78b2d8, 0x8d929a, 0x7a4c30 };
    // Colours that go together: the field, the second colour, the figure.
    static readonly int[][] Suits = { new[] { 1, 6, 6 }, new[] { 2, 6, 6 }, new[] { 3, 7, 6 }, new[] { 5, 6, 6 }, new[] { 1, 7, 7 }, new[] { 2, 7, 7 }, new[] { 6, 5, 5 }, new[] { 7, 1, 1 }, new[] { 4, 6, 6 }, new[] { 6, 1, 1 }, new[] { 7, 2, 2 }, new[] { 9, 7, 6 }, new[] { 3, 6, 6 }, new[] { 10, 7, 5 }, new[] { 8, 5, 7 }, new[] { 5, 1, 7 } };
    static readonly string[] Shields = {
        "Auto|Auto|Авто|", "Heater|Heater|Рыцарский|a S -80,98 -80,98 80,98 80,98 80,20 66,-34 36,-72 0,-98 0,-98 -36,-72 -66,-34 -80,20", "French|French|Французский|a S -80,98 -80,98 80,98 80,98 80,-66 79,-76 68,-82 22,-83 0,-98 0,-98 -22,-83 -68,-82 -79,-76 -80,-66", "Spanish|Spanish|Испанский|a S -80,98 -80,98 80,98 80,98 80,-10 70,-56 40,-88 0,-98 -40,-88 -70,-56 -80,-10",
        "Eared|English with ears|Английский с ушками|a S -94,98 -94,98 -56,89 0,95 56,89 94,98 94,98 78,68 78,0 62,-46 30,-78 0,-98 0,-98 -30,-78 -62,-46 -78,0 -78,68", "Swiss|Swiss|Швейцарский|a S -80,98 -80,98 -40,82 0,97 0,97 40,82 80,98 80,98 82,30 68,-30 36,-72 0,-98 0,-98 -36,-72 -68,-30 -82,30", "Italian|Italian|Итальянский|a S -40,98 0,91 40,98 64,84 58,58 78,30 80,0 66,-44 36,-78 0,-98 -36,-78 -66,-44 -80,0 -78,30 -58,58 -64,84",
        "Tourney|Tournament, notched|Турнирный с вырезом|a S -84,98 -84,98 0,91 84,98 84,98 78,50 78,-20 62,-66 20,-92 -30,-92 -66,-70 -78,-20 -78,36 -50,50 -50,66 -80,74", "Kite|Norman kite|Норманнский|a S -58,64 -38,90 0,98 38,90 58,64 56,36 34,-30 0,-98 0,-98 -34,-30 -56,36", "Oval|Oval|Овальный|a O 0 0 78 98", "Round|Round|Круглый|a O 0 0 96 96", "Lozenge|Diamond|Ромб|a P 0,99 84,0 0,-99 -84,0",
        "Cartouche|Cartouche with scrolls|Картуш с завитками|M c L 9 6 0,92 34,92 58,74 L 9 5 58,74 80,90 94,70 80,56 68,64 L 9 7 66,60 86,24 78,-20 62,-50 L 9 5 62,-50 84,-54 86,-78 64,-82 58,-70 L 8 7 56,-66 30,-86 0,-90 O 0 -92 12 8 O 0 93 14 7 O 0 0 80 95 N a O 0 0 68 84" };
    const string Ermine = "a P 0,70 -12,20 -34,-56 -10,-40 0,-70 10,-40 34,-56 12,20 O 0 84 12 12 O -26 58 12 12 O 26 58 12 12";
    const string Mantle = "M a S 6,60 30,84 52,76 60,92 80,84 78,64 98,58 96,32 80,20 94,2 82,-18 66,-16 72,-42 54,-54 44,-44 40,-74 22,-86 16,-60 10,-20 c L 5 3 16,52 40,64 62,72 L 5 3 18,34 48,42 80,44 L 5 3 18,14 46,14 76,4 L 5 3 18,-8 38,-18 56,-36 L 4 3 18,-26 24,-48 28,-70";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "What", "Что", Kinds), Menu("field", "Field", "Поле", Fields), Menu("ordinary", "Band or cross", "Полоса или крест", Ordinaries), Menu("edge", "Edges of the parts", "Края частей", new[] { "Straight|Straight|Прямые", "Wavy|Wavy|Волной", "Embattled|Battlements|Зубцами стены", "Indented|Teeth|Зубчиками", "Engrailed|Scallops|Выемками" }),
        Menu("charge", "Figure", "Фигура", Figures, 1), Menu("layout", "Figures", "Как стоят фигуры", new[] { "One|One|Одна", "Three|Three|Три", "Strewn|Strewn all over|Россыпью", "Quarters|In the quarters|По четвертям", "Shield|On a shield in the middle|На щите посередине" }), Slider("size", "Size of the figure, %", "Размер фигуры, %", 100, 40, 160), Menu("second", "Second figure (quarters, crest, tip)", "Вторая фигура (четверти, над шлемом, навершие)", Figures),
        Menu("c1", "Main colour", "Главный цвет", Tinctures), Menu("c2", "Second colour", "Второй цвет", Tinctures), Menu("c3", "Colour of the figure", "Цвет фигуры", Tinctures), new ShapeParameter { Id = "text", Label = Lang.L("Words", "Надпись"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" },
        Slider("width", "Cloth or shield: width, voxels", "Ширина полотнища или щита, вокс.", 16, 6, 160), Slider("height", "Cloth: length, voxels", "Длина полотнища, вокс.", 28, 8, 320), Menu("end", "End of the cloth", "Край полотнища", new[] { "Auto|Auto|Авто", "Straight|Straight|Прямой", "Swallow|Swallowtail|Ласточкин хвост", "Fork|Two pointed tails|Два острых хвоста", "Point|Point|Остриё", "Round|Round|Полукруг", "Tongues|Three tongues|Три языка", "Tabs|Tabs|Фестоны", "Teeth|Teeth|Зубцы" }),
        Menu("trim", "Edging", "Отделка края", new[] { "Auto|Auto|Авто", "None|None|Нет", "Dark|Dark border|Тёмная кайма", "Gold|Gold border|Золотая кайма", "Fringe|Gold fringe|Золотая бахрома", "Tassels|Border and tassels|Кайма и кисти" }), Slider("folds", "Folds, wind, %", "Складки, ветер, %", 50, 0, 100), Slider("count", "How many banners, lances, pennants (0: as usual)", "Сколько знамён, копий, флажков (0: как обычно)", 0, 0, 24),
        Menu("shield", "Shape of the shield", "Форма щита", Shields), Menu("behind", "Behind the shield", "За щитом", new[] { "Flags|Crossed flags|Скрещённые флаги", "Swords|Crossed swords|Скрещённые мечи", "Axes|Crossed axes|Скрещённые секиры", "Halberds|Crossed halberds|Скрещённые алебарды", "None|Nothing|Ничего" }), Menu("above", "Above the coat of arms", "Над гербом", new[] { "Helm|Helmet with a crest|Шлем с нашлемником", "Crown|Crown|Корона", "Both|Helmet and crown|Шлем и корона", "None|Nothing|Ничего" }), Menu("support", "Beside the coat of arms", "По бокам герба", Figures, 2),
        Menu("top", "Tip of the staff", "Навершие древка", new[] { "Auto|Auto|Авто", "Spear|Spearhead|Наконечник копья", "Ball|Ball|Шар", "Figure|Second figure in gold|Вторая фигура из золота", "Lis|Lily|Лилия", "Cross|Cross|Крест", "Eagle|Eagle|Орёл", "Moon|Crescent|Полумесяц" }), Menu("wood", "Staff and frame", "Древко и рама", new[] { "Auto|Auto|Авто", "Oak|Oak|Дуб", "Dark|Dark oak|Тёмный дуб", "Mauve|Mauve wood as in the museum|Сиреневое дерево, как в музее", "White|White|Белое", "Red|Red lacquer|Красный лак", "Black|Black|Чёрное", "Gold|Gilded|Золочёное" }),
        Check("base", "Base, steps, lantern", "Основание, ступени, фонарь", true), Slider("worn", "Torn and worn, %", "Изорвано, %", 0, 0, 100), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Herald(new Args(p, Parameters)).Build();

    sealed class Herald
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, seed, W, H, th, many; readonly double u; readonly byte[] T = new byte[3], wood; readonly int[] rgb = new int[3]; readonly byte gold, gold1, gold2, iron, iron1, st, st1, st2, dark, rope, line, accent, steel, steel1; readonly string text;
        static double Frac(double v) => v - Floor(v); static int I(double v) => (int)Round(v); int U(double v) => Max(1, I(v * u));
        static readonly Dictionary<string, Figure> made = new Dictionary<string, Figure>();
        static Figure Fig(string s) { lock (made) { if (!made.TryGetValue(s, out var f)) made[s] = f = new Figure(s); return f; } }
        static Figure Fig(int i) => Fig(Figures[i].Split('|')[3]);
        static Figure Named(string id) => Fig(Array.Find(Figures, s => s.StartsWith(id + "|")).Split('|')[3]);

        public Herald(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; W = a["width"]; H = a["height"]; u = W / 32.0; th = u >= 2.4 ? 2 : 1; text = a.Text("text"); many = a["count"] > 0 ? a["count"] : new[] { 2, 2, 1, 1, 1, 1, 1, 5, 9, 1, 1, 1, 3, 1 }[kind];
            var suit = Suits[(seed - 1 + (kind == 11 ? 0 : kind == 12 ? 7 : kind == 5 ? 1 : 0)) % Suits.Length]; for (int i = 0; i < 3; i++) { int c = a["c" + (i + 1)]; rgb[i] = TinctureRgb[(c > 0 ? c : suit[i]) - 1]; }
            if (a["c3"] == 0 && rgb[2] == rgb[0]) rgb[2] = rgb[1] != rgb[0] ? rgb[1] : rgb[0] == TinctureRgb[5] ? TinctureRgb[4] : TinctureRgb[5]; if (a["c2"] == 0 && rgb[1] == rgb[0]) rgb[1] = rgb[0] == TinctureRgb[6] ? TinctureRgb[0] : TinctureRgb[6];
            for (int i = 0; i < 3; i++) T[i] = g.C(rgb[i]); gold = g.C(0xd9a936); gold1 = g.C(0xf0c95a); gold2 = g.C(0xa97a22); iron = g.C(0x34373c); iron1 = g.C(0x4d5157); st = g.C(0x9c978c); st1 = g.C(0xb3aea2); st2 = g.C(0x7e796f); rope = g.C(0xb59a6a); steel = g.C(0xa9b0ba); steel1 = g.C(0x7c838e);
            int[] woods = { 0x7d5436, 0x7d5436, 0x51362a, 0x7b615c, 0xe6e1d5, 0x9c2a26, 0x33302f, 0xd9a936 }; int wd = a["wood"]; if (wd == 0) wd = new[] { 3, 1, 2, 2, 1, 4, 1, 1, 1, 2, 2, 7, 2, 7 }[kind]; wood = g.Wood(woods[wd]);
            dark = g.C(0x39302c); double lum = Lum(rgb[2]); line = g.C(lum < 0.28 ? Blend(rgb[2], 0xffffff, 0.34) : Tint(rgb[2], 0.56));
            int ac = rgb[2] == TinctureRgb[5] || rgb[2] == TinctureRgb[6] || lum > 0.6 ? rgb[0] == TinctureRgb[0] || rgb[0] == TinctureRgb[8] || rgb[0] == TinctureRgb[7] ? rgb[2] == TinctureRgb[6] ? 5 : 6 : 0 : rgb[2] == TinctureRgb[4] ? 0 : 5; accent = g.C(TinctureRgb[ac]);
        }
        static double Lum(int c) => ((c >> 16 & 255) * 0.3 + (c >> 8 & 255) * 0.59 + (c & 255) * 0.11) / 255;

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)W * H * (kind == 7 || kind == 8 || kind == 12 ? many : 2));
            switch (kind) { case 0: Post(); break; case 1: Pillar(); break; case 2: Wall(); break; case 3: Street(); break; case 4: Gonfalon(); break; case 5: Flagpole(); break; case 6: Standard(); break; case 7: Lances(); break; case 8: Bunting(); break; case 9: Arms(); break; case 10: OnWall(); break; case 11: Vexillum(); break; case 12: Nobori(); break; default: Throne(); break; }
            Crumbs(g.S, 5); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }

        // ---- the picture: rows from the top, columns from the left as the viewer sees it ----
        double Wob(double s, double k)
        {
            double p = Frac(s / k);
            switch (a["edge"]) { case 1: return Sin(p * 2 * PI) * k * 0.24; case 2: return p < 0.5 ? k * 0.24 : -k * 0.24; case 3: return (Abs(p - 0.5) * 4 - 1) * k * 0.26; case 4: return (Sqrt(Max(0, 1 - Sq(p * 2 - 1))) - 0.6) * k * 0.5; default: return 0; }
        }
        int Division(int f, double x, double y, double w, double h)
        {
            double s = Min(w, h), k = Max(4, s / 4.5), L = Sqrt(w * w + h * h), d1 = (x * h + y * w) / L, d2 = (-x * h + y * w) / L, s1 = (x * w - y * h) / L, s2 = (x * w + y * h) / L; int F(double v) => (int)Floor(v);
            switch (f)
            {
                case 2: return x + Wob(y, k) > 0 ? 1 : 0;
                case 3: return y + Wob(x, k) < 0 ? 1 : 0;
                case 4: return d1 + Wob(s1, k) < 0 ? 1 : 0;
                case 5: return d2 + Wob(s2, k) < 0 ? 1 : 0;
                case 6: return x + Wob(y, k) > 0 != y + Wob(x, k) < 0 ? 1 : 0;
                case 7: return d1 + Wob(s1, k) > 0 != d2 + Wob(s2, k) > 0 ? 1 : 0;
                case 8: return y + Abs(x) * 0.95 - s * 0.16 + Wob(Abs(x), k) < 0 ? 1 : 0;
                case 9: return y - Abs(x) * h / w + Wob(Abs(x), k) > 0 ? 0 : x < 0 ? 1 : 2;
                case 10: return x + Wob(y, k) < -w / 6 ? 0 : x + Wob(y, k) < w / 6 ? 1 : 2;
                case 11: return y + Wob(x, k) > h / 6 ? 0 : y + Wob(x, k) > -h / 6 ? 1 : 2;
                case 12: return F((x + w / 2 + Wob(y, k) * 0.6) / (w / 6)) & 1;
                case 13: { int n = Max(2, I(h / (s / 3)) * 2); return F((h / 2 - y + Wob(x, k) * 0.7) / (h / n)) & 1; }
                case 14: return F((x + y + Wob(x - y, k) * 0.7) / (s * 0.26)) & 1;
                case 15: return F((y + Abs(x) * 0.9 + Wob(Abs(x), k) * 0.7) / (s * 0.24)) & 1;
                case 16: { double c = w / 6; return F((x + w / 2) / c) + F((h / 2 - y) / c) & 1; }
                case 17: { double c = s / 4; return F(x / c + y / (c * 1.4)) + F(x / c - y / (c * 1.4)) & 1; }
                case 18: return F(Atan2(y * w / h, x) / (PI / 4) + 8) & 1;
                case 19: { double c = w / 4; int row = F((h / 2 - y) / c); double v = Frac((h / 2 - y) / c), p = Frac((x + w / 2) / c + (row & 1) * 0.5) - 0.5, hw = v < 0.3 ? 0.12 : v < 0.7 ? 0.12 + (v - 0.3) / 0.4 * 0.26 : 0.38; return Abs(p) < hw ? 1 : 0; }
                case 21: return F(Atan2(y, x) / (PI / 8) + 16.5) & 1;
                default: return 0;
            }
        }
        bool Ordinary(int o, double x, double y, double w, double h)
        {
            double s = Min(w, h), t = s * 0.12, k = Max(4, s / 4.5), L = Sqrt(w * w + h * h), d1 = Abs(x * h + y * w) / L, d2 = Abs(-x * h + y * w) / L, s1 = (x * w - y * h) / L, s2 = (x * w + y * h) / L, e = Min(w / 2 - Abs(x), h / 2 - Abs(y)), k2 = k * 0.7;
            switch (o)
            {
                case 1: return Abs(x) + Wob(y, k2) < t * 1.25; case 2: return Abs(y) + Wob(x, k2) < t * 1.25; case 3: return d1 + Wob(s1, k2) < t * 1.1; case 4: return d2 + Wob(s2, k2) < t * 1.1;
                case 5: return Abs(y + Abs(x) * 0.9 - s * 0.14) + Wob(Abs(x), k2) < t * 1.4; case 6: return Abs(x) + Wob(y, k2) < t || Abs(y) + Wob(x, k2) < t; case 7: return d1 + Wob(s1, k2) < t || d2 + Wob(s2, k2) < t;
                case 8: return w > h ? Abs(y) < t || Abs(x + w * 0.16) < t : Abs(x) < t || Abs(y - h * 0.16) < t; case 9: return y + Wob(x, k2) > h / 2 - s * 0.30; case 10: return y + Wob(x, k2) < -h / 2 + s * 0.28; case 11: return Abs(x) + Wob(y, k2) < w * 0.42 * (1 - (h / 2 - y) / (h * 0.86));
                case 12: return (y > 0 ? x > 0 ? d2 : d1 : Abs(x)) < t; case 13: return e + Wob(x + y, k2) * 0.6 < s * 0.11; case 14: return e > s * 0.09 && e < s * 0.16; case 15: return x < -w / 2 + s * 0.42 && y > h / 2 - s * 0.42; case 16: return Sqrt(x * x + y * y) + Wob(Atan2(y, x) / (2 * PI) * 12 * k2, k2) < s * 0.33; case 17: return Abs(x) / (w * 0.43) + Abs(y) / (h * 0.43) < 1;
                default: return false;
            }
        }
        /// <summary>The whole coat on w x h cells; low moves the figure up from the middle for a cut lower edge.</summary>
        byte[,] Paint(int w, int h, double low = 0, bool words = true, int only = -1)
        {
            var m = new byte[h, w]; int f = a["field"], o = a["ordinary"], lay = a["layout"], ch = a["charge"], c2 = a["second"]; if (f == 0) f = o == 0 && kind < 9 && kind != 5 && seed % 4 == 1 ? kind == 1 ? 4 : 1 : 1; double k = a["size"] / 100.0; int s = Min(w, h); bool upright = kind == 12, tall = upright && words && text.Length > 0 && ch > 0; if (only >= 0 && lay == 4) lay = 0;
            if (lay == 4 && only < 0)
            {
                byte cloth = T[f == 1 ? 1 : 0]; for (int r = 0; r < h; r++) for (int c = 0; c < w; c++) m[r, c] = cloth; int n = I(Min(w * 0.94, h * 0.8) * Min(1.1, k)); var sh = ShieldAt(n, out var pic); int x0 = (w - n) / 2, y0 = I((h - low) / 2.0 - n / 2.0);
                for (int r = 0; r < n; r++) for (int c = 0; c < n; c++) if (sh[r, c] != 0) Cell(m, y0 + r, x0 + c, pic[r, c]); if (words) Words(m, w, h, low, true); return m;
            }
            for (int r = 0; r < h; r++) for (int c = 0; c < w; c++) { double x = c + 0.5 - w / 2.0, y = h / 2.0 - r - 0.5; int q = Division(f, x, y, w, h); m[r, c] = o > 0 && Ordinary(o, x, y, w, h) ? T[f == 1 || f == 20 ? 1 : 2] : T[q]; }
            if (f == 20) { int c0 = Max(9, I(s / 2.9)); for (int r = 0; r * c0 < h + c0; r++) for (int c = -1; c * c0 < w + c0; c++) Put(m, Fig(Ermine), I((c + 0.5 + r % 2 * 0.5) * c0), I((r + 0.5) * c0), I(c0 * 0.92), 1, o > 0 ? T[1] : (byte)0); }
            if (ch > 0 && lay < 4)
            {
                double mid = (h - low) / 2.0 + (o == 9 ? s * 0.13 : o == 10 ? -s * 0.12 : 0), fit = o == 13 ? 0.68 : o == 9 || o == 10 ? 0.70 : o == 14 ? 0.60 : o == 16 ? 0.52 : 0.86; bool sign = words && text.Length > 0 && !upright;
                if (sign) mid -= h * 0.10; if (tall) mid = w * 0.62;
                if (lay == 0 && !tall) { if (o == 15) Put(m, Fig(ch), I(s * 0.21), I(s * 0.21), I(s * 0.38 * k)); else Put(m, Fig(ch), I(w / 2.0), I(mid), I(Min(w * fit, (h - low) * Min(0.86, fit + 0.1)) * k)); }
                else if (tall) Put(m, Fig(ch), I(w / 2.0), I(mid), I(w * 0.86 * Min(1.1, k))); else if (lay == 1 && h - low > 1.7 * w) for (int i = 0; i < 3; i++) Put(m, Fig(i == 1 && c2 > 0 ? c2 : ch), I(w / 2.0), I((h - low) * (0.19 + 0.31 * i)), I(Min(w * 0.8, (h - low) * 0.29) * k));
                else if (lay == 1 && w > 1.7 * h) for (int i = 0; i < 3; i++) Put(m, Fig(i == 1 && c2 > 0 ? c2 : ch), I(w * (0.19 + 0.31 * i)), I(mid), I(Min(h * 0.8, w * 0.29) * k));
                else if (lay == 1) { int n = I(s * 0.42 * k); double d = h - low; Put(m, Fig(ch), I(w * 0.26), I(d * 0.30), n); Put(m, Fig(ch), I(w * 0.74), I(d * 0.30), n); Put(m, Fig(c2 > 0 ? c2 : ch), I(w * 0.5), I(d * 0.72), n); }
                else if (lay == 2) { double c0 = Max(7, s / 2.6 * k); for (int r = 0; r * c0 < h + c0; r++) for (int c = -1; c * c0 < w + c0; c++) Put(m, Fig(c2 > 0 && (r + c & 1) != 0 ? c2 : ch), I((c + 0.5 + r % 2 * 0.5) * c0 + (w / 2.0 - Floor(w / 2.0 / c0) * c0) - c0 * 0.5), I((r + 0.55) * c0), I(c0 * 0.80)); }
                else { double d = h - low; int n = I(Min(w * 0.44, d * 0.44) * k); foreach (int i in new[] { 0, 1, 2, 3 }) Put(m, Fig(i % 3 != 0 && c2 > 0 ? c2 : ch), I(w * (i % 2 == 0 ? 0.26 : 0.74)), I(d * (i < 2 ? 0.26 : 0.74)), n); }
            }
            if (words) Words(m, w, h, low, ch > 0); return m;
        }
        void Cell(byte[,] m, int r, int c, byte v) { if (v != 0 && r >= 0 && c >= 0 && r < m.GetLength(0) && c < m.GetLength(1)) m[r, c] = v; }
        /// <summary>A figure n x n with its middle there; where the ground has its colour it takes another one.</summary>
        void Put(byte[,] m, Figure f, int cx, int cy, int n, int ink = 0, byte not = 0)
        {
            if (n < 3) return; var q = f.Raster(n); int h = m.GetLength(0), w = m.GetLength(1);
            for (int r = 0; r < n; r++) for (int c = 0; c < n; c++)
                {
                    int y = cy - n / 2 + r, x = cx - n / 2 + c; char i = q[r, c]; if (i == 0 || i == 'x' || y < 0 || x < 0 || y >= h || x >= w) continue; byte under = m[y, x]; if (under == 0 || not != 0 && under == not) continue;
                    if (ink > 0) { m[y, x] = T[ink]; continue; } byte body = under == T[2] ? T[2] == T[0] ? T[1] : T[0] : T[2]; m[y, x] = i == 'a' ? body : i == 'b' ? body == T[2] ? line : g.C(Lum(rgb[body == T[0] ? 0 : 1]) < 0.28 ? 0x8a8a92 : Tint(rgb[body == T[0] ? 0 : 1], 0.6)) : under == accent ? T[2] == accent ? T[1] : gold2 : accent;
                }
        }
        void Words(byte[,] m, int w, int h, double low, bool figure)
        {
            if (text.Length == 0) return; byte ink = T[2]; if (kind == 12)
            {
                double y1 = figure ? w * 1.2 : w * 0.25; double free = h - y1 - w * 0.08; int k = Max(1, Min((w - 2) / 6, (int)(free / (text.Length * 8.5)))), step = Max(8 * k, Min(9 * k, (int)(free / text.Length))), n = Min(text.Length, Max(1, (int)((free + k) / step))); for (int i = 0; i < n; i++) { var L = Letters(text[i].ToString()); int x0 = (w - L[0].Length * k) / 2, y0 = (int)y1 + i * step; for (int r = 0; r < 7 * k; r++) for (int c = 0; c < L[0].Length * k; c++) if (L[r / k][c / k] == '#') Over(m, y0 + r, x0 + c, ink); }
                return;
            }
            var lines = Layout(text, w * 0.86, Max(1, (int)(w / 26)), out int z); if (lines.Count == 0) return; int all = 0; foreach (var l in lines) all += (l.Length + 2) * z; int y = I((h - low) * (figure ? 0.86 : 0.5) - all * (figure ? 0.7 : 0.5));
            foreach (var l in lines) { int x0 = (w - l[0].Length * z) / 2; for (int r = 0; r < l.Length * z; r++) for (int c = 0; c < l[0].Length * z; c++) if (l[r / z][c / z] == '#') Over(m, y + r, x0 + c, ink); y += (l.Length + 2) * z; }
        }
        void Over(byte[,] m, int r, int c, byte ink) { if (r >= 0 && c >= 0 && r < m.GetLength(0) && c < m.GetLength(1) && m[r, c] != 0) m[r, c] = m[r, c] == ink ? T[0] == ink ? T[1] : T[0] : ink; }

        // ---- the cloth ----
        int EndOf() { int e = a["end"]; return e > 0 ? e : new[] { 2, 2, 6, 2, 6, 1, 2, 2, 4, 1, 1, 1, 1, 1 }[kind]; }
        int TrimOf() { int t = a["trim"]; return t > 0 ? t : new[] { 2, 1, 4, 3, 5, 1, 1, 1, 1, 1, 1, 4, 1, 4 }[kind]; }
        static double Deep(int e, double w) => e == 2 ? w * 0.34 : e == 3 ? w * 0.6 : e == 4 ? w * 0.42 : e == 5 ? w * 0.5 : e == 6 ? w * 0.5 : e == 7 ? w * 0.18 : e == 8 ? w * 0.16 : 0;
        /// <summary>How much is cut off at the place p (0..1) across the cloth.</summary>
        static double Cut(int e, double p, double w)
        {
            double t = Abs(p * 2 - 1), d = Deep(e, w);
            switch (e) { case 2: return d * (1 - t); case 3: return t < 0.5 ? d * (1 - t * 2 * 0.98) : d * (t * 2 - 1); case 4: return d * t; case 5: return d * (1 - Sqrt(Max(0, 1 - t * t))); case 6: { double q = Frac(p * 3), v = Abs(q - 0.5) * 2; return v > 0.86 && p > 0.1 && p < 0.9 ? d : d * 0.3 * (1 - Sqrt(Max(0, 1 - v * v))) + ((int)(p * 3) == 1 ? 0 : d * 0.3); } case 7: { double q = Abs(Frac(p * 5) - 0.5) * 2; return q > 0.88 && p > 0.05 && p < 0.95 ? d : q > 0.5 ? d * 0.3 * (q - 0.5) * 2 : 0; } case 8: return d * Abs(Frac(p * 4) * 2 - 1); default: return 0; }
        }
        /// <summary>Painted, cut, hemmed and torn cloth; along: the end is on the right side (a flying flag).</summary>
        byte[,] Cloth(int w, int h, bool along = false, double taper = 0, bool words = true, int number = 0)
        {
            int e = EndOf(), tr = TrimOf(), across = along ? h : w, far = along ? w : h; double deep = Min(Deep(e, across), far * 0.6); var m = Paint(w, h, along ? 0 : deep, words); int bw = Max(1, I(1.2 * u)); double worn = a["worn"] / 100.0; if (tr == 2 || tr == 3 || tr == 5) bw = Max(1, I((tr == 2 ? 1.2 : 1.4) * u));
            bool Out(int r, int c)
            {
                if (r < 0 || c < 0 || r >= h || c >= w) return true; double q = along ? (r + 0.5) / h : (c + 0.5) / w, f = along ? c + 0.5 : r + 0.5; double half = 0.5 - taper * 0.5 * f / far; if (Abs(q - 0.5) > half) return true; q = 0.5 + (q - 0.5) / Max(0.05, half * 2);
                if (f > far - Cut(e, q, across * Max(0.2, half * 2)) * (deep / Max(1, Deep(e, across)))) return true;
                if (worn > 0) { double n = Noise(q * across / (3.4 * u), 7 + number, seed) * 0.6 + Hash((int)(q * across), 3 + number, seed) * 0.4; if (f > far - n * worn * far * 0.42) return true; if (Noise(c / (4.6 * u) + 30 + number * 9, r / (6 * u), seed + 5) > 1.04 - worn * 0.5 * Min(1, 0.25 + f / far)) return true; }
                return false;
            }
            var o = new byte[h, w]; byte hem = tr == 2 ? Lum(rgb[0]) < 0.25 ? g.C(0x6a5a50) : dark : gold;
            for (int r = 0; r < h; r++) for (int c = 0; c < w; c++) { if (Out(r, c)) continue; o[r, c] = m[r, c]; if (tr != 2 && tr != 3 && tr != 5) continue; for (int k = 1; k <= bw; k++) if ((along ? c + k > 0 && Out(r, c + k) : c - k < 0 || c + k >= w || Out(r, c - k) || Out(r, c + k)) || Out(r + k, c) || along && Out(r - k, c)) { o[r, c] = hem; break; } }
            if (tr != 4) return o; int fr = Max(2, I(3 * u)); var z = along ? new byte[h, w + fr] : new byte[h + fr, w]; for (int r = 0; r < h; r++) for (int c = 0; c < w; c++) z[r, c] = o[r, c];
            for (int q = 0; q < across; q++) { int f = far - 1; while (f >= 0 && (along ? o[q, f] : o[f, q]) == 0) f--; if (f < 0) continue; int part = q / Max(1, I(u)); for (int k = 1; k <= fr - part % 2; k++) { byte c = part % 2 == 0 ? gold : gold2; if (along) z[q, f + k] = c; else z[f + k, q] = c; } if (along) z[q, f] = gold; else z[f, q] = gold; }
            return z;
        }
        /// <summary>Hangs it with the upper left corner (seen from the front) at x, y; folds deepen downwards.</summary>
        void Hang(Pen p, byte[,] m, int x, int y, int z, double k = 1)
        {
            int h = m.GetLength(0), w = m.GetLength(1); double deep = a["folds"] / 100.0 * 3.2 * u * k, wave = Max(7, w / (w > 60 * u ? 5.0 : 2.6)); int Z(int r, int c) => I(deep * Sin((c + 0.5) / wave * 2 * PI + 0.9 + r * 0.012 / u) * Min(1, 0.12 + r / Max(1, h * 0.55)));
            for (int r = 0; r < h; r++) for (int c = 0; c < w; c++)
                {
                    if (m[r, c] == 0) continue; int z0 = Z(r, c), z1 = z0; if (c + 1 < w && m[r, c + 1] != 0) { int q = Z(r, c + 1); z0 = Min(z0, q); z1 = Max(z1, q); } if (r > 0 && m[r - 1, c] != 0) { int q = Z(r - 1, c); z0 = Min(z0, q); z1 = Max(z1, q); }
                    for (int d = z0; d < z1 + th; d++) p.Set(x - c, y - r, z + d, m[r, c]);
                }
            if (TrimOf() == 5) foreach (int c in Tips(m, w, h)) { int r = h - 1; while (r > 0 && m[r, c] == 0) r--; Tassel(p, x - c + 0.5, y - r, z + Z(r, c) + th / 2.0); }
        }
        static List<int> Tips(byte[,] m, int w, int h)
        {
            var len = new int[w]; for (int c = 0; c < w; c++) { int r = h - 1; while (r >= 0 && m[r, c] == 0) r--; len[c] = r; } var o = new List<int>();
            for (int c = 0; c < w; c++) { int e = c; while (e + 1 < w && len[e + 1] == len[c]) e++; bool l = c == 0 || len[c - 1] < len[c], r = e == w - 1 || len[e + 1] < len[c]; if (l && r && len[c] > h * 0.4) { if (e - c > w * 0.6) { o.Add(1); o.Add((c + e) / 2); o.Add(w - 2); } else o.Add((c + e) / 2); } c = e; }
            return o.Count > 9 ? new List<int>() : o;
        }
        void Tassel(Pen p, double x, double y, double z) { double k = Max(1, u); Lathe(p, x, z, new[] { y - 9 * k, 2.0 * k, y - 4 * k, 1.3 * k, y - 3.4 * k, 1.9 * k, y - 1.6 * k, 1.7 * k, y - 0.6 * k, 0.8, y + 1, 0.8 }, gold, 0, (yy, t) => yy < y - 3.6 * k ? Frac(t / (2 * PI) * 5) < 0.5 ? gold : gold2 : gold1); }
        /// <summary>A flag that flies from the staff to the right of the viewer.</summary>
        void Fly(Pen p, byte[,] m, int x, int y, int z, double droop = 1)
        {
            int h = m.GetLength(0), w = m.GetLength(1); double k = a["folds"] / 100.0, deep = k * 7.0 * u, wave = Max(12, 30 * u); int Z(int r, int c) => I(deep * Sin(c / wave * 2 * PI + r * 0.02 / u) * Pow(c / (double)w, 0.6)); int Y(int c) => I(droop * (w * 0.10 * Sq(c / (double)w) + k * 2.2 * u * Sin(c / wave * 2 * PI + 1.2) * c / w));
            for (int r = 0; r < h; r++) for (int c = 0; c < w; c++)
                {
                    if (m[r, c] == 0) continue; int z0 = Z(r, c), z1 = z0, y0 = Y(c); if (c + 1 < w && m[r, c + 1] != 0) { int q = Z(r, c + 1); z0 = Min(z0, q); z1 = Max(z1, q); } if (r > 0 && m[r - 1, c] != 0) { int q = Z(r - 1, c); z0 = Min(z0, q); z1 = Max(z1, q); }
                    for (int d = z0; d < z1 + th; d++) p.Set(x - c, y - r - y0, z + d, m[r, c]);
                }
        }

        // ---- parts ----
        /// <summary>A figure as a carved plate: lines are cut in, its foot at y.</summary>
        void Plate(Pen p, Figure f, double x, double y, double z, int n, int depth, byte c0, byte c1, byte c2, bool flip = false, bool both = false)
        {
            if (n < 4) return; var q = f.Raster(n, flip); int low = n; for (int r = n - 1; r >= 0 && low == n; r--) for (int c = 0; c < n; c++) if (q[r, c] != 0 && q[r, c] != 'x') { low = r; break; } int x0 = I(x + n / 2.0) - 1, y0 = I(y) + low, z0 = I(z), cut = depth > 2 ? 1 : 0;
            for (int r = 0; r < n; r++) for (int c = 0; c < n; c++) { char i = q[r, c]; if (i == 0 || i == 'x') continue; int d = i == 'b' ? cut : 0; for (int k = d; k < depth - (both ? d : 0); k++) p.Set(x0 - c, y0 - r, z0 + k, i == 'a' ? c0 : i == 'b' ? c1 : c2); }
        }
        void Tip(Pen p, double x, double y, double z, double k, int def)
        {
            int t = a["top"]; if (t == 0) t = def; double s = k * u; if (t == 1) { Lathe(p, x, z, new[] { y - 1 * s, 1.9 * s, y + 1.6 * s, 2.3 * s, y + 2.6 * s, 1.2 * s, y + 4 * s, 1.2 * s }, gold); g.Fill(0, 0, 0, 0, 0, 0, null); p.Fill(x - 4 * s, y + 3 * s, z - 2 * s, x + 4 * s, y + 18 * s, z + 2 * s, (px, py, pz) => { double v = (py - y - 3 * s) / (15 * s), hw = v < 0.3 ? 1.2 + v / 0.3 * 2.6 : 3.8 * (1 - (v - 0.3) / 0.7); return Abs(px - x) < Max(0.6, hw * s) && Abs(pz - z) < Max(0.6, hw * 0.42 * s) ? Abs(px - x) < 0.6 * s && v < 0.8 ? steel1 : steel : 0; }); return; }
            if (t == 2) { Lathe(p, x, z, new[] { y - 1 * s, 2.0 * s, y + 1 * s, 2.6 * s, y + 1.8 * s, 1.2 * s, y + 3 * s, 1.2 * s }, gold2); Ball(p, x, y + 6.4 * s, z, 4 * s, 4 * s, 4 * s, gold); return; }
            Lathe(p, x, z, new[] { y - 1 * s, 1.9 * s, y + 1 * s, 2.6 * s, y + 2 * s, 1.4 * s, y + 3.4 * s, 1.4 * s }, gold); var f = t == 3 ? a["second"] > 0 ? Fig(a["second"]) : a["charge"] > 0 ? Fig(a["charge"]) : Named("Lis") : Named(t == 4 ? "Lis" : t == 5 ? "Pattee" : t == 6 ? "Eagle" : "Moon"); int dp = Max(1, I(2 * s)); Plate(p, f, x, y + 2.6 * s, z - dp / 2.0, Max(9, I((t == 6 || t == 3 ? 22 : 15) * s)), dp, gold, gold2, gold1, false, true);
        }
        void Staff(Pen p, double x, double y0, double y1, double z, double r) => p.Fill(x - r - 1, y0, z - r - 1, x + r + 1, y1, z + r + 1, (px, py, pz) => Sq(px - x) + Sq(pz - z) <= Sq(Max(1.02, r)) ? wood[0] : 0);
        void Steps(Pen p, int n, double half, double high, byte c0, byte c1, byte c2)
        {
            for (int i = 0; i < n; i++) { double hf = half * (1 + 0.24 * (n - 1 - i)); int y0 = I((i - n) * high * u), y1 = I((i + 1 - n) * high * u), r = I(hf * u), gap = Max(1, I(high * 0.28 * u)); p.Box(-r + U(2), y0, -r + U(2), r - U(2), y0 + gap, r - U(2), c2); p.Box(-r, y0 + gap, -r, r, y1, r, i % 2 == 0 ? c0 : c1); }
        }
        void Lantern(Pen p, double x, double y, double z, double k)
        {
            double s = k * u; int Q(double v) => I(v * s); int X = I(x), Y = I(y), Z = I(z), r = Max(2, Q(5)); byte c = g.C(0x5b6d6a), c1 = g.C(0x465553), l = g.C(0xe39a2d), l1 = g.C(0xf6c65a);
            p.Box(X - Q(5), Y, Z - Q(5), X + Q(5), Y + U(1.2), Z + Q(5), c1); p.Box(X - Q(3.4), Y + U(1.2), Z - Q(3.4), X + Q(3.4), Y + Q(3.4), Z + Q(3.4), c); p.Box(X - Q(2), Y + Q(3.4), Z - Q(2), X + Q(2), Y + Q(7), Z + Q(2), c1); int b = Y + Q(7), t = b + Q(13), w = Max(1, Q(1.2));
            p.Box(X - r, b, Z - r, X + r, b + w, Z + r, c); p.Box(X - r, t - w, Z - r, X + r, t, Z + r, c); p.Box(X - r + w, b + w, Z - r + w, X + r - w, t - w, Z + r - w, l); p.Box(X - r + w + 1, b + w + Q(3), Z - r + w, X + r - w - 1, t - w - Q(3), Z + r - w, l1); foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) p.Box(i < 0 ? X - r : X + r - w, b, j < 0 ? Z - r : Z + r - w, i < 0 ? X - r + w : X + r, t, j < 0 ? Z - r + w : Z + r, c);
        }

        // ---- what it all hangs on ----
        void Post()
        {
            int n = Min(many, 4), half = I(W / 2.0), arm = I(8.4 * u) + W + U(9), top = H + I(62 * u); byte[] w2 = g.Wood(a["wood"] == 0 ? 0x5c4a44 : 0x51402f);
            void Lobes(double y0, double y1, double r, double k) { int R = I(r * u), K = I(k * u), c = I((r - 2.4) * u); g.Box(-R, I(y0 * u), -K, R, I(y1 * u), K, wood[0]); g.Box(-K, I(y0 * u), -R, K, I(y1 * u), R, wood[0]); g.Box(-c, I(y0 * u), -c, c, I(y1 * u), c, wood[2]); }
            double T1 = top / u; Lobes(0, 26, 12, 8); Lobes(26, 28, 11, 8.6); Lobes(28, 54, 9.4, 6); for (int q = 0; q < 4; q++) g.At(0, 0, 0, q).Box(-I(3.6 * u), I(30 * u), -I(10.4 * u), I(3.6 * u), I(45 * u), -I(8 * u), wood[1]); Lobes(54, T1, 7.4, 4.6);
            for (int q = 0; q < 4; q++) { var p = g.At(0, 0, 0, q); p.Box(-I(9.6 * u), I(8 * u), -I(13.4 * u), I(9.6 * u), I(12 * u), -I(11 * u), iron); p.Box(-I(11.6 * u), I(8 * u), -I(11.6 * u), -I(8.6 * u), I(12 * u), -I(8.6 * u), iron); p.Box(-I(2 * u), 0, -I(13.4 * u) - 1, I(2 * u), I(18 * u), -I(11.6 * u), iron); p.Box(-I(3 * u), top - U(3), -I(10.6 * u), I(3 * u), top + U(2), -I(5 * u), iron); }
            int by = top - I(26 * u), bh = U(8), bd = I(3.6 * u); for (int q = 0; q < (n > 2 ? 2 : 1); q++)
            {
                var b = g.At(0, 0, 0, q); int y = by + q * 0; int from = n == 1 ? -I(12 * u) : -arm; b.Box(from - U(4), y, -bd, arm + U(4), y + bh, bd, w2[1]); foreach (int s in new[] { -1, 1 }) { b.Box(s < 0 ? from - U(4) : arm + U(2), y - 1, -bd - 1, s < 0 ? from - U(2) : arm + U(4), y + bh + 1, bd + 1, iron); if (n == 1 && s < 0) continue; for (int i = 0; i < 12; i++) { double t0 = i / 12.0, t1 = (i + 1) / 12.0; Rod(b, s * (7 * u + t0 * (arm - 8 * u)), top - 2 * u - t0 * (top - 2 * u - y - bh), 0, s * (7 * u + t1 * (arm - 8 * u)), top - 2 * u - t1 * (top - 2 * u - y - bh), 0, Max(0.9, 1.2 * u), Max(0.9, 1.2 * u), w2[0]); } b.Box(s < 0 ? -I(10.4 * u) : I(7 * u), y - U(6), -I(2.6 * u), s < 0 ? -I(7 * u) : I(10.4 * u), y, I(2.6 * u), iron); }
                foreach (int s in new[] { 1, -1 }) { if (n == 1 && s < 0 || n == 3 && q == 1 && s < 0) continue; int cx = s * (I(8.4 * u) + half + U(5)); foreach (int e in new[] { -1, 1 }) { int hx = cx + e * I(W * 0.3); b.Box(hx - U(1.4), y - U(8), -U(1.4), hx + U(1.4), y, U(1.4), iron); b.Box(hx - U(2.4), y - U(7), -U(2.4), hx + U(2.4), y - U(3.6), U(2.4), iron); } b.Box(cx - half - U(4), y - U(12), -U(2.6), cx - half + W + U(4), y - U(8), U(2.6), wood[1]); Hang(b, Cloth(W, H, number: q * 2 + s), cx - half + W - 1, y - U(12) - 1, -th / 2, 0.55); }
            }
            if (a.On("base")) { Steps(g, 2, 24, 5, st, st1, st2); Lantern(g, I(17 * u), 0, -I(17 * u), 0.9); }
        }
        void Pillar()
        {
            int n = Min(many, 4), top = H + I(52 * u), half = W / 2; byte s0 = g.C(0x877d79), s1 = g.C(0x9a8f8a), s2 = g.C(0x6f6663), w0 = g.C(0x6a4630); void Bx(double r, double y0, double y1, byte c) => g.Box(-I(r * u), I(y0 * u), -I(r * u), I(r * u), I(y1 * u), I(r * u), c);
            void Tier(double r, double y0, double y1) { Bx(r, y0, y1, s0); Bx(r + 1.4, y0, y0 + 3, s1); Bx(r + 1.4, y1 - 3, y1, s1); for (int q = 0; q < 4; q++) { var p = g.At(0, 0, 0, q); int R = I(r * u), k = I((r - 4.4) * u); p.Box(-k, I((y0 + 4.4) * u), -R, k, I((y1 - 4.4) * u), -R + U(3), 0); p.Box(-k, I((y0 + 4.4) * u), -R + U(3), k, I((y1 - 4.4) * u), -R + U(4), w0); p.Box(-U(1), I((y0 + 4.4) * u), -R, U(1), I((y1 - 4.4) * u), -R + U(3), s1); } }
            Tier(14, 0, 15); Tier(11, 15, 28); Bx(9.4, 28, 30.4, s0); Bx(8.4, 30.4, 33, s0); double tp = top / u; for (int y = I(33 * u); y < top; y++) for (int x = -I(7 * u); x < I(7 * u); x++) for (int z = -I(7 * u); z < I(7 * u); z++) if (Abs(x + 0.5) + Abs(z + 0.5) < 11.6 * u) g.Set(x, y, z, s0); for (int q = 0; q < 4; q++) g.At(0, 0, 0, q).Box(-I(3.4 * u), I(38 * u), -I(7.6 * u) - 1, I(3.4 * u), I((tp - 26) * u), -I(6 * u), s1); Bx(9, tp - 26, tp - 14, s0); Bx(11, tp, tp + 4.4, s1); Bx(9, tp - 2, tp, s2);
            for (int i = 0; i < n; i++) { var p = g.At(0, 0, 0, i == 0 ? 0 : i == 1 ? 2 : i == 2 ? 1 : 3); int y = top - I(20 * u), x0 = I(9 * u); p.Box(x0, y - U(4), -U(4), x0 + U(3), y + U(4), U(4), s1); p.Box(x0 + U(3), y - U(2), -U(2), x0 + U(8) + W, y + U(2), U(2), s1); p.Box(x0 + U(8) + W, y - U(3), -U(3), x0 + U(10) + W, y + U(3), U(3), s0); Hang(p, Cloth(W, H, number: i), x0 + U(5) + W - 1, y - U(2) - 1, -th / 2, 0.5); }
            if (a.On("base")) { byte p0 = g.C(0x77735c), p1 = g.C(0x858168), p2 = g.C(0x56523f); Steps(g, 2, 36, 11, p0, p1, p2); Lantern(g, I(24 * u), 0, -I(24 * u), 1.1); }
        }
        void Rail(Pen p, int x0, int x1, int y, double z, double r) { Rod(p, x0, y, z, x1, y, z, Max(1.02, r), Max(1.02, r), wood[1], true); foreach (int s in new[] { -1, 1 }) { double x = s < 0 ? x0 : x1; Rod(p, x, y, z, x + s * 2.4 * u, y, z, Max(1.2, r * 1.5), Max(1.2, r * 1.5), gold, true); Ball(p, x + s * 4.4 * u, y, z, 2.7 * u, 2.7 * u, 2.7 * u, gold); } }
        void Cord(Pen p, double x0, double y0, double x1, double y1, double z, double sag, byte c) { int n = 10; for (int i = 0; i < n; i++) { double q = i / (double)n, v = (i + 1) / (double)n; double Y(double t) => y0 + (y1 - y0) * t - sag * 4 * t * (1 - t); Rod(p, x0 + (x1 - x0) * q, Y(q), z, x0 + (x1 - x0) * v, Y(v), z, 0.7 * u, 0.7 * u, c); } }
        void Loops(Pen p, int x0, int y, double z, int w, double r) { int n = Max(3, I(w / (7.0 * u))), t = Max(2, I(w / (n * 2.0))); for (int i = 0; i < n; i++) { int x = x0 + I((w - t) * i / (double)(n - 1)); p.Fill(x, y - r - 1.4 * u, z - r - 1.2 * u, x + t, y + r + 1.2 * u, z + r + 1.2 * u, (px, py, pz) => { double q = Sqrt(Sq(py - y) + Sq(pz - z)); return q > r && q < r + Max(1, 0.9 * u) ? T[i % 2 == 0 ? 0 : 1] : 0; }); } }
        void Wall()
        {
            double r = Max(1.1, 1.5 * u), z = -5 * u; int half = W / 2; Loops(g, -half, 0, z, W, r); Rail(g, -half - U(6), half + U(6), 0, z, r); foreach (int s in new[] { -1, 1 }) { double x = s * (half + 3 * u); Lathe(g, x, 0, new[] { -4 * u, 0.1, 0, 0.1 }, iron); g.Box(I(x - 2 * u), -U(5), -U(1), I(x + 2 * u), U(4), 0, iron); Rod(g, x, -2.6 * u, -0.6 * u, x, -2.6 * u, z, Max(0.9, 0.9 * u), Max(0.9, 0.9 * u), iron); Rod(g, x, -2.6 * u, z - 2.4 * u, x, 1 * u, z - 2.6 * u, Max(0.9, 0.9 * u), Max(0.9, 0.9 * u), iron); Rod(g, x, -2.6 * u, z, x, -2.6 * u, z - 2.4 * u, Max(0.9, 0.9 * u), Max(0.9, 0.9 * u), iron); Cord(g, x, -1 * u, x + s * 1.0 * u, -H * 0.34, z - 2 * u, 0, gold2); Tassel(g, x + s * 1.0 * u, -H * 0.34, z - 2 * u); }
            Hang(g, Cloth(W, H), -half + W - 1, -I(r + 1 * u), I(z) - th / 2, 0.8); if (a.On("base")) { double ty = 17 * u; Cord(g, -half - 4 * u, 1 * u, 0, ty, z, 2 * u, gold2); Cord(g, half + 4 * u, 1 * u, 0, ty, z, 2 * u, gold2); Rod(g, 0, ty, z - 1 * u, 0, ty, 0, Max(0.9, 1.2 * u), Max(0.9, 1.2 * u), iron); Plate(g, a["second"] > 0 ? Fig(a["second"]) : Named("Lis"), 0, ty - 3 * u, z - 3 * u, Max(9, I(15 * u)), Max(2, I(2.4 * u)), gold, gold2, gold1); }
        }
        void Street()
        {
            var p = g.At(0, 0, 0, 1); double r = Max(1.1, 1.6 * u); int x1 = W + U(10); Rod(p, 0, 0, 0, x1, 0, 0, r, r, wood[1], true); Loops(p, U(6), 0, 0, W, r); var q = p; g.Box(-I(6 * u), -I(9 * u), -U(2), I(6 * u), I(24 * u), 0, iron); foreach (int e in new[] { -1, 1 }) foreach (double y in new[] { -6.6, 21.4 }) Ball(g, e * 3.6 * u, y * u, -2.2 * u, 1.2 * u, 1.2 * u, 1.2 * u, iron1);
            Rod(p, 1 * u, 20 * u, 0, x1 - 5 * u, 1.6 * u, 0, Max(0.9, 0.9 * u), Max(0.9, 0.9 * u), iron); Rod(p, 1 * u, 10 * u, 0, 16 * u, 1 * u, 0, Max(0.9, 0.8 * u), Max(0.9, 0.8 * u), iron); Rod(p, x1, 0, 0, x1 + 2.4 * u, 0, 0, r * 1.4, r * 1.4, gold, true); Ball(p, x1 + 5 * u, 0, 0, 3.2 * u, 3.2 * u, 3.2 * u, gold); Hang(p, Cloth(W, H), U(6) + W - 1, -I(r + 1 * u), -th / 2, 0.7); if (a.On("base")) { Rod(p, 1.4 * u, -8 * u, 0, U(6), -8 * u, 0, 0.8 * u, 0.8 * u, iron); Lantern(g, 0, -I(33 * u), -I(6 * u), 0.9); Rod(p, U(6), -8 * u, 0, U(6), -14 * u, 0, 0.8 * u, 0.8 * u, iron); }
        }
        void Foot(double r) { if (!a.On("base")) return; Lathe(g, 0, 0, new[] { 0, r * u, 3 * u, r * u, 3.01 * u, r * 0.78 * u, 6 * u, r * 0.78 * u, 6.01 * u, r * 0.4 * u, 11 * u, r * 0.26 * u, 13 * u, r * 0.34 * u, 14 * u, r * 0.34 * u }, st, 0, (y, t) => y < 3 * u ? st : y < 6 * u ? st1 : y > 12 * u ? gold : st2); }
        void Gonfalon()
        {
            double r = Max(1.1, 1.7 * u); int top = H + I(52 * u), y = top - I(18 * u), half = W / 2; Foot(15); Staff(g, 0, 0, top, 0, r); foreach (double v in new[] { 0.3, 0.33 }) Lathe(g, 0, 0, new[] { top * v, r + 0.9 * u, top * v + 1.6 * u, r + 0.9 * u }, gold); double z = -r - 1.6 * u; Rail(g, -half - U(4), half + U(4), y, z, 1.3 * u); Lathe(g, 0, z, new[] { y - 2.4 * u, 2.4 * u, y + 2.4 * u, 2.4 * u }, gold); foreach (int s in new[] { -1, 1 }) { Cord(g, s * (half + 2 * u), y + 1.4 * u, 0, top - 2 * u, z + 1 * u, 1.6 * u, gold2); Cord(g, s * (half + 3 * u), y - 1 * u, s * (half + 3.4 * u), y - H * 0.3, z, 0, gold2); Tassel(g, s * (half + 3.4 * u), y - H * 0.3, z); }
            Loops(g, -half, y, z, W, 1.3 * u); Hang(g, Cloth(W, H), -half + W - 1, y - I(2.4 * u), I(z) - th, 0.8); Tip(g, 0, top, 0, 1.15, 5);
        }
        void Flagpole()
        {
            int L = Max(H, I(W * 1.2)), h = W, top = I(h * 2.2 + 84 * u); double r = Max(1.1, 2.0 * u); Lathe(g, 0, 0, new[] { 0, r * 1.5, top * 0.4, r * 1.2, top, r }, wood[0]); if (a.On("base")) { Steps(g, 3, 14, 4.4, st, st1, st2); Lathe(g, 0, 0, new[] { 0, 9 * u, 2 * u, 9 * u, 4 * u, 6.4 * u, 14 * u, 5 * u, 16 * u, 6 * u, 18 * u, 4 * u, 20 * u, 3.4 * u }, st1, 0, (y, t) => y > 14 * u && y < 17 * u ? gold : st1); }
            Fly(g, Cloth(L, h, true), -I(r) - 2, top - U(5), -th / 2); foreach (double y in new[] { 5.6, 5.6 + h / u - 3 }) { double yy = top - y * u; Rod(g, 0, yy, 0, -r - 3 * u, yy, 0, 0.8 * u, 0.8 * u, rope); } Rod(g, r + 1.6 * u, 26 * u, 0, r + 1.6 * u, top - 1 * u, 0, 0.55 * u, 0.55 * u, rope); Rod(g, 0, top - 1 * u, 0, r + 2 * u, top - 1 * u, 0, 1 * u, 1 * u, iron); g.Box(0, I(24 * u), -U(1), I(r + 2.6 * u), I(27 * u), U(1), iron); Tip(g, 0, top, 0, 1.2, 2);
        }
        void Standard()
        {
            int h = W, L = Max(I(W * 1.6), I(H * 2.2)), top = I(h * 1.2 + 70 * u); double r = Max(1.1, 1.7 * u); Foot(13); Staff(g, 0, 0, top, 0, r); Lathe(g, 0, 0, new[] { 30 * u, r, 33 * u, 5 * u, 34 * u, 5.4 * u, 35 * u, r }, steel); Lathe(g, 0, 0, new[] { 22 * u, r + 0.7 * u, 30 * u, r + 0.7 * u }, dark);
            // the arms next to the staff, then badges and slanted bands to the tail
            var m = new byte[h, L]; int q = Min(L / 3, I(h * 1.1)); var arms = Paint(q, h, 0, false); int f = a["field"]; for (int rr = 0; rr < h; rr++) for (int c = 0; c < L; c++) { if (c < q) { m[rr, c] = arms[rr, c]; continue; } double y = h / 2.0 - rr - 0.5; m[rr, c] = T[f == 11 || f == 13 ? Division(11, 0, y, L, h) : y > 0 || T[1] == T[2] ? 0 : 1]; if (c < q + Max(1, I(1.4 * u))) m[rr, c] = gold; }
            var fg = a["second"] > 0 ? a["second"] : a["charge"]; var words = Letters(text); for (int i = 0; i < 3; i++) { double cx = q + (L - q) * (0.17 + 0.28 * i), size = h * (0.62 - i * 0.12); if (fg > 0) Put(m, Fig(fg), I(cx), h / 2, I(size)); if (i == 2) break; double bx = q + (L - q) * (0.31 + 0.28 * i); for (int rr = 0; rr < h; rr++) for (int c = q; c < L; c++) { double d = c - bx - (rr - h / 2.0) * 0.5; if (Abs(d) < 4.6 * u) m[rr, c] = Abs(d) > 3.6 * u ? gold : T[2] == T[0] || T[2] == T[1] ? g.C(0xf1eee4) : T[2]; } }
            int e = EndOf(); double Half(double c) => h / 2.0 * (1 - 0.52 * c / L); var o = new byte[h, L]; int bw = Max(1, I(1.6 * u)); bool Out(int rr, int c) { if (c < 0) return false; if (c >= L || rr < 0 || rr >= h) return true; double y = Abs(rr + 0.5 - h / 2.0), hf = Half(c), p = y / hf; return p > 1 || c + 0.5 > L - Cut(e, 0.5 + p * 0.5, hf * 2) || a["worn"] > 0 && c > L * (1 - a["worn"] / 100.0 * 0.4 * Noise(rr / (3 * u), 3, seed)); }
            for (int rr = 0; rr < h; rr++) for (int c = 0; c < L; c++) { if (Out(rr, c)) continue; bool edge = Out(rr - bw, c) || Out(rr + bw, c) || Out(rr, c + bw); o[rr, c] = edge ? (int)(c / Max(2, 4 * u)) % 2 == 0 ? T[0] == T[2] ? gold : T[2] : T[1] == T[2] ? T[0] : T[1] : m[rr, c]; }
            Fly(g, o, -I(r) - 1, top - U(4), -th / 2, 1.4); Tip(g, 0, top, 0, 1.3, 1);
        }
        void Lances()
        {
            int n = many, step = Max(I(14 * u), I(W * 0.74)), len = I(W * 2.6 + 50 * u), tall = Max(I(30 * u), I(len * 0.36)); int X = I((n - 1) * step / 2.0) + I(10 * u); foreach (int s in new[] { -1, 1 }) { g.Box(s < 0 ? -X - U(3) : X, 0, -U(3), s < 0 ? -X : X + U(3), tall, U(3), wood[0]); g.Box(s < 0 ? -X - U(4) : X - U(1), 0, -I(12 * u), s < 0 ? -X + U(1) : X + U(4), U(4), I(12 * u), wood[2]); Rod(g, s * (X + 1.5 * u), 4 * u, -10 * u, s * (X + 1.5 * u), 16 * u, -2 * u, 1.3 * u, 1.3 * u, wood[2]); Rod(g, s * (X + 1.5 * u), 4 * u, 10 * u, s * (X + 1.5 * u), 16 * u, 2 * u, 1.3 * u, 1.3 * u, wood[2]); Ball(g, s * (X + 1.5 * u), tall + 2 * u, 0, 2.8 * u, 2.8 * u, 2.8 * u, gold); }
            g.Box(-X, U(4), -I(4 * u), X, U(7), I(4 * u), wood[1]); g.Box(-X, tall - U(7), -I(4 * u), X, tall - U(3), I(4 * u), wood[1]); double r = Max(1.02, 1.3 * u); int fly = step - I(4 * u), hoist = Max(7, I(W * 0.46));
            for (int i = 0; i < n; i++) { double x = ((n - 1) / 2.0 - i) * step, lean = 0; int y0 = U(7); for (int y = y0; y < y0 + len; y++) { double tt = (y - y0) / (double)len; byte c = tt > 0.10 && tt < 0.17 ? dark : (int)(y / Max(2, 5 * u) + i) % 2 == 0 && a["wood"] == 0 ? T[i % 2] : wood[0]; double rr = tt < 0.10 ? r * 1.35 : r; g.Fill(x - rr, y, -rr + lean, x + rr, y + 1, rr + lean, (px, py, pz) => Sq(px - x) + Sq(pz) <= rr * rr ? c : 0); }
                Lathe(g, x, 0, new[] { y0 + len * 0.17, r, y0 + len * 0.19, 3.6 * u, y0 + len * 0.2, 3.8 * u, y0 + len * 0.205, r }, steel); int yt = y0 + len - U(4); var save = new[] { T[0], T[1] }; if (i % 2 == 1) { T[0] = save[1]; T[1] = save[0]; } var m = Cloth(fly, hoist, true, 0.55, false, i); T[0] = save[0]; T[1] = save[1]; Fly(g, m, I(x - r) - 1, yt, -th / 2 + (i % 2 == 0 ? 0 : 0), 1.6); Tip(g, x, y0 + len, 0, 0.8, 1); }
        }
        void Bunting()
        {
            int n = many, w = Max(7, I(W * 0.6)), h = Max(9, I(Min(H, W * 1.6) * 0.62)), gap = Max(2, I(w * 0.24)), L = n * (w + gap) + gap * 3, top = h + I(72 * u); double sag = Min(L * 0.10, top * 0.4); double Y(double x) => top - 8 * u - sag * (1 - Sq(x / (L / 2.0)));
            foreach (int s in new[] { -1, 1 }) { double x = s * (L / 2.0 + 2 * u); Staff(g, x, 0, top, 0, Max(1.1, 2.2 * u)); if (a.On("base")) Lathe(g, x, 0, new[] { 0, 9 * u, 4 * u, 9 * u, 4.01 * u, 6.4 * u, 8 * u, 6.4 * u, 10 * u, 3.6 * u }, st, 0, (y, t) => y < 4 * u ? st : st1); for (int i = 0; i < 6; i++) Lathe(g, x, 0, new[] { (14 + i * 9) * u, 2.2 * u + 0.5, (18 + i * 9) * u, 2.2 * u + 0.5 }, T[i % 2]); Tip(g, x, top, 0, 1.0, 2); }
            int k = 40; for (int i = 0; i < k; i++) { double x0 = -L / 2.0 + L * i / (double)k, x1 = -L / 2.0 + L * (i + 1) / (double)k; Rod(g, x0, Y(x0), 0, x1, Y(x1), 0, Max(0.7, 0.8 * u), Max(0.7, 0.8 * u), rope); }
            for (int i = 0; i < n; i++) { int x0 = I(-L / 2.0 + gap * 2 + i * (w + gap)); var save = new[] { T[0], T[1], T[2] }; if (i % 2 == 1) { T[0] = save[1]; T[1] = save[0]; } var m = Cloth(w, h, number: i); T[0] = save[0]; T[1] = save[1]; for (int r = 0; r < h; r++) for (int c = 0; c < w; c++) { if (m[r, c] == 0) continue; int x = x0 + w - 1 - c, y = I(Y(x)) - r, z = I(a["folds"] / 100.0 * 2.4 * u * Sin(i * 1.7) * r / h); for (int d = 0; d < th; d++) { g.Set(x, y, z + d, m[r, c]); if (z != I(a["folds"] / 100.0 * 2.4 * u * Sin(i * 1.7) * (r - 1) / h) && r > 0) g.Set(x, y, I(a["folds"] / 100.0 * 2.4 * u * Sin(i * 1.7) * (r - 1) / h) + d, m[r, c]); } } }
        }
        /// <summary>Mask of the shield on n x n cells (1 field, 2 rim, 3 scrolls) and the painted picture for it.</summary>
        byte[,] ShieldAt(int n, out byte[,] pic)
        {
            int k = a["shield"]; if (k == 0) k = kind == 9 ? 4 : 1; var q = Fig(Shields[k].Split('|')[3]).Raster(n); var m = new byte[n, n]; int x0 = n, x1 = 0, y0 = n, y1 = 0; bool In(int r, int c) => r >= 0 && c >= 0 && r < n && c < n && q[r, c] == 'a'; int rim = Max(1, I(n / 26.0));
            for (int r = 0; r < n; r++) for (int c = 0; c < n; c++) { if (q[r, c] == 'c') m[r, c] = 3; if (!In(r, c)) continue; x0 = Min(x0, c); x1 = Max(x1, c); y0 = Min(y0, r); y1 = Max(y1, r); bool e = false; for (int d = 1; d <= rim && !e; d++) e = !In(r - d, c) || !In(r + d, c) || !In(r, c - d) || !In(r, c + d); m[r, c] = (byte)(e ? 2 : 1); }
            int w = Max(4, x1 - x0 + 1), h = Max(4, y1 - y0 + 1); double low = k == 1 || k == 5 || k == 8 || k == 11 ? h * 0.14 : h * 0.06; var inner = Paint(w, h, low, false, 0); pic = new byte[n, n]; for (int r = 0; r < n; r++) for (int c = 0; c < n; c++) pic[r, c] = m[r, c] == 1 ? inner[r - y0, c - x0] : m[r, c] == 2 ? gold : m[r, c] == 3 ? gold : (byte)0; return m;
        }
        /// <summary>Shield in relief: domed, the figure stands out one step more.</summary>
        void Relief(Pen p, double x, double yTop, int z, int n, double deep)
        {
            var m = ShieldAt(n, out var pic); int x0 = I(x + n / 2.0) - 1, y0 = I(yTop) - 1; int lift = Max(1, I(0.9 * u)); for (int r = 0; r < n; r++) for (int c = 0; c < n; c++)
                {
                    if (m[r, c] == 0) continue; double q = (c + 0.5) / n * 2 - 1; int d = I(deep * (0.55 + 0.45 * (1 - q * q))) + (m[r, c] >= 2 ? lift : 0); byte v = pic[r, c]; bool fig = m[r, c] == 1 && a["charge"] > 0 && (v == T[2] && T[2] != T[0] && T[2] != T[1] || v == accent && accent != T[0] && accent != T[1]); if (fig) d += lift; for (int k = 0; k < Max(1, d); k++) p.Set(x0 - c, y0 - r, z - 1 - k, k < d - Max(1, lift) && m[r, c] == 1 ? T[0] : m[r, c] == 3 && k < d - 1 ? gold2 : v);
                }
        }
        void Ribbon(double y, double half, double z, double high, double bend)
        {
            int hh = I(high), n = I(half), d = Max(1, U(2)); byte c0 = g.C(0xf0e6cc), c1 = g.C(0xcdbd97), ink = g.C(0x4a2c24); int Y(double x) => I(y + bend * Sq(x / half)); int zz = I(z);
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < I(half * 0.30); i++) { int x = s * (n - I(half * 0.10) + i), len = I(half * 0.30), notch = i > len - hh / 2 ? 1 : 0; for (int r = 0; r < hh; r++) { if (notch > 0 && Abs(r - hh / 2.0 + 0.5) < i - (len - hh / 2.0)) continue; for (int k = 0; k < d; k++) g.Set(x, Y(half) - I(high * 0.45) + r, zz + d + k, c1); } }
            for (int x = -n; x < n; x++) for (int r = 0; r < hh; r++) for (int k = 0; k < d; k++) g.Set(x, Y(x + 0.5) + r, zz + k, r == 0 || r == hh - 1 ? c1 : c0); if (text.Length == 0) return; var L = Layout(text.Replace("/", " "), half * 1.84, Max(1, (hh - 2) / 7), out int size); if (L.Count == 0) return; var t = L[0]; int w = t[0].Length * size, hg = t.Length * size; for (int r = 0; r < hg; r++) for (int c = 0; c < w; c++) if (t[r / size][c / size] == '#') { int x = I(w / 2.0) - 1 - c; g.Set(x, Y(x + 0.5) + (hh - hg) / 2 + hg - 1 - r, zz, ink); }
        }
        void Arms()
        {
            int n = I(W * 1.25); double top = n; int ab = a["above"], sup = a["support"]; byte m0 = T[0], m1 = T[1] == T[0] ? T[2] : T[1]; bool helm = ab == 0 || ab == 2; if (helm) { int k = I(n * 1.72); Plate(g, Fig(Mantle), 0, n * 0.30, -U(2), k, Max(1, U(2)), m0, m1, m1); }
            if (sup > 0) { int k = I(n * 1.42); foreach (int s in new[] { -1, 1 }) Plate(g, Fig(sup), s * n * 1.03, -n * 0.10, -U(5), k, U(5), gold, gold2, T[0] == T[2] ? T[1] : T[0], s > 0); }
            Relief(g, 0, top, 0, n, 6 * u); double y = top; if (helm) { Helm(y); y += 25 * u; for (int i = -9; i < 9; i++) for (int e = 0; e < 2; e++) { double x = (i + e * 0.5 + 0.25) * 1.1 * u; Rod(g, x, y, -5 * u, x + 0.6 * u, y, -5 * u, 2.4 * u, 2.4 * u, (i * 2 + e + 40) / 3 % 2 == 0 ? m0 : m1); } y += 2.0 * u; if (ab == 2) { CrownAt(y, 11 * u); y += 13 * u; } int cr = a["second"] > 0 ? a["second"] : a["charge"]; if (cr > 0) Plate(g, Fig(cr), 0, y, -7 * u, I(n * 0.74), U(4), T[2] == m0 ? gold : T[2], T[2] == m0 ? gold2 : line, accent == T[2] ? gold : accent, false, false); }
            else if (ab == 1) CrownAt(y + 1 * u, 15 * u);
            double half = n * (sup > 0 ? 1.18 : 0.72), rh = Max(9, 10 * u); Ribbon(-n * 0.10 - rh - (sup > 0 ? 4 : 5) * u, half, -U(9), rh, n * 0.07); if (sup > 0) { byte e0 = g.C(0x5c7a3c), e1 = g.C(0x6f9048); g.Fill(-n * 1.5, -n * 0.22, -7 * u, n * 1.5, -n * 0.02, 0, (x, yy, z) => { double q = Abs(x) / n, h = q < 0.5 || q > 1.48 ? -1 : Sin((q - 0.5) / 0.98 * PI); double t = -n * 0.10 + 1.4 * u * h, b = -n * 0.10 - 5 * u * Sqrt(Max(0, h)); return h > 0.05 && yy < t && yy > b && -z < 6.4 * u * Sqrt(h) + 1 ? yy > t - 1.6 * u ? e1 : e0 : 0; }); }
            if (sup > 0) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 8; i++) { double X(double q) => s * n * (0.08 + 0.52 * q); double Y(double q) => -n * 0.10 - 3 * u + n * 0.16 * Sq(1 - q); double q0 = i / 8.0, q1 = (i + 1) / 8.0; Rod(g, X(q0), Y(q0), -2 * u, X(q1), Y(q1), -2 * u, 1.8 * u, 1.8 * u, gold); } Plate(g, Named("Lis"), 0, -n * 0.10 - rh * 0.6, -U(8), I(n * 0.40), U(8), gold, gold2, gold1); g.Box(-U(2), I(-n * 0.12), -U(2), U(2), I(n * 0.12), 0, gold2);
        }
        void Helm(double y)
        {
            Lathe(g, 0, 0, new[] { y - 2 * u, 12 * u, y + 2 * u, 11 * u, y + 5 * u, 7.4 * u, y + 7 * u, 7 * u }, steel, 0, (yy, t) => yy < y - 0.4 * u ? gold : steel); g.Fill(-9 * u, y + 6 * u, -11 * u, 9 * u, y + 24.4 * u, 0, (x, yy, z) => { double v = (yy - y - 14 * u) / (10.4 * u), r = Sqrt(Max(0, 1 - v * v)), q = Sqrt(Sq(x / (8.6 * u)) + Sq(z / (10.4 * u))); if (q > r) return 0; double w = (yy - y) / u; bool face = z < -4 * u && Abs(x) < 6 * u && w > 9.4 && w < 18; if (face) return q > r - 0.16 ? Frac(x / (3 * u) + 0.5) < 0.36 || Abs(w - 13.6) < 0.6 ? gold : -1 : g.C(0x26262c); return Abs(x) < 0.9 * u && w > 18 ? steel1 : Abs(w - 18.7) < 0.7 || Abs(w - 8.7) < 0.7 ? gold : steel; });
            g.Fill(-14 * u, y - 3 * u, 0, 14 * u, y + 26 * u, 14 * u, (x, yy, z) => -1);
        }
        void CrownAt(double y, double r)
        {
            byte red = g.C(0x9c2430), j = g.C(0x3f74c4), j1 = g.C(0xd8453f); g.Fill(-r * 1.3, y, -r * 1.3, r * 1.3, y + r * 1.3, 0, (x, yy, z) => { double h = (yy - y) / r, R = r * (1 + 0.22 * Min(1, h)), q = Sqrt(x * x + z * z), an = Atan2(-z, x) / PI; if (q > R) return h < 0.9 && h > 0.2 ? 0 : 0; double t = Max(1.2, 1.5 * u); if (q < R - t) return h < 0.62 - 0.4 * Sq(q / R) + 0.2 ? red : 0; if (h < 0.26) return h > 0.08 && h < 0.2 && Frac(an * 7) < 0.4 ? (int)(an * 7) % 2 == 0 ? j : j1 : h < 0.05 || h > 0.22 ? gold2 : gold; double p = Abs(Frac(an * 4 + 0.0) - 0.5) * 2, tall = 0.4 + 0.74 * p * p; return h < tall ? gold : 0; });
            for (int i = 0; i <= 4; i++) { double an = i * PI / 4, x = Cos(an) * r * 1.22, z = -Sin(an) * r * 1.22; Ball(g, x * 0.98, y + r * 1.2, Min(-1, z), Max(1, 1.7 * u), Max(1, 1.7 * u), Max(1, 1.7 * u), i % 2 == 0 ? gold1 : g.C(0xf4f0e6)); }
        }
        void OnWall()
        {
            int n = I(W * 1.3), b = a["behind"]; double cy = n * 0.5; if (b < 4) for (int s = -1; s <= 1; s += 2)
                {
                    double an = 38 * PI / 180, sn = Sin(an) * s, cs = Cos(an), len = n * (b == 0 ? 1.7 : 1.5), z = -(s < 0 ? 2.2 : 4.6) * u; double X(double t) => sn * t; double Y(double t) => cy + cs * t; double a0 = -len * 0.46, a1 = len * 0.54; int d = Max(1, U(2));
                    if (b == 1) { Blade(s, sn, cs, cy, a0, a1, z); continue; } Rod(g, X(a0), Y(a0), z, X(a1), Y(a1), z, Max(1.02, 1.4 * u), Max(1.02, 1.4 * u), wood[0], true); Ball(g, X(a0), Y(a0), z, 2.4 * u, 2.4 * u, 2.0 * u, gold);
                    if (b == 0) { int hoist = I(n * 0.62), L = I(n * 0.92); var m = Cloth(L, hoist, true, 0.1, false); double fx = 0.34 * s, fy = -0.94, det = cs * fx - sn * fy; int h0 = m.GetLength(0), w0 = m.GetLength(1); double bx = X(a1 - 4 * u), by = Y(a1 - 4 * u); g.Fill(s > 0 ? X(a1) - hoist * Abs(sn) - 2 : X(a1) - L * 0.4 - 2, by - hoist * cs - L - 2, z - 8 * u, s > 0 ? X(a1) + L * 0.4 + 2 : X(a1) + hoist * Abs(sn) + 2, by + 2, z + 3 * u, (x, y, zz) => { double dx = x - bx, dy = y - by, i = -(dx * -fy + dy * fx) / (sn * -fy + cs * fx), j = (dx * cs - dy * sn) / (fx * cs - fy * sn); if (i < 0 || j < 0 || i >= h0 || j >= w0) return 0; double w = z - 1.6 * u + a["folds"] / 100.0 * 1.8 * u * Sin(i / hoist * 9) * Min(1, j / (L * 0.4)); if (Abs(zz - w) > Max(0.8, 0.8 * th)) return 0; byte c = m[(int)i, (int)j]; return c; }); TipAt(sn, cs, X(a1), Y(a1), z); }
                    else { bool hal = b == 3; double e = a1 - (hal ? 14 : 6) * u; g.Fill(X(a1) - 22 * u, Y(a1) - 30 * u, z - 1.6 * u, X(a1) + 22 * u, Y(a1) + 14 * u, z + 1.6 * u, (x, y, zz) => { double v = x * sn + (y - cy) * cs - e, h = (x * cs - (y - cy) * sn) * s; v /= u; h /= u; double th0 = h > 1 ? Max(0.5, 1.4 - h * 0.08) : 1.4; if (Abs(zz - z) > Max(0.6, th0 * u)) return 0; if (h > 0 && h < 14 && Abs(v) < 4 + 7 * Sq(Min(1, h / 12)) && h < 13.4 - Sq(v / 11) * 3) return h > 11.4 - Sq(v / 11) * 3 ? steel : steel1; if (h < 0 && h > -11 && Abs(v) < 2.6 * (1 + h / 11)) return steel1; if (hal && v > 0 && v < 24 && Abs(h) < 2.4 * (1 - v / 24)) return steel; return 0; }); }
                }
            Relief(g, 0, n, 0, n, 8 * u); Ball(g, 0, cy, -3 * u, 0.1, 0.1, 0.1, gold); if (text.Length > 0) Ribbon(-14 * u, n * 0.6, -U(5), Max(9, 10 * u), n * 0.05); if (a["above"] == 1) CrownAt(n + 1 * u, 11 * u); if (text.Length > 0) g.Box(-U(3), -I(14 * u), -U(3), U(3), I(n * 0.2), 0, gold2);
        }
        void TipAt(double sn, double cs, double x0, double y0, double z) => g.Fill(x0 - 14 * u, y0 - 3 * u, z - 2 * u, x0 + 14 * u, y0 + 15 * u, z + 2 * u, (x, y, zz) => { double v = ((x - x0) * sn + (y - y0) * cs) / u, h = Abs((x - x0) * cs - (y - y0) * sn) / u; if (v < -1 || v > 14) return 0; double w = v < 1 ? 2.4 : v < 5 ? 1.2 + (v - 1) * 0.6 : 3.6 * (1 - (v - 5) / 9); return h < Max(0.5, w) && Abs(zz - z) < Max(0.6, w * 0.5 * u) ? v < 1 ? gold : steel : 0; });
        void Blade(int s, double sn, double cs, double cy, double a0, double a1, double z)
        {
            double L = a1 - a0, grip = L * 0.20; g.Fill(Min(sn * a0, sn * a1) - 14 * u, cy + cs * a0 - 14 * u, z - 2.4 * u, Max(sn * a0, sn * a1) + 14 * u, cy + cs * a1 + 4 * u, z + 2.4 * u, (x, y, zz) => { double v = x * sn + (y - cy) * cs - a0, h = Abs(x * cs - (y - cy) * sn), d = Abs(zz - z); if (v < 0 && v > -4 * u) return Sqrt(Sq(v + 1.6 * u) + h * h) < 2.8 * u && d < 1.6 * u ? gold : 0; if (v < 0) return 0; if (v < grip) return h < 1.5 * u && d < 1.4 * u ? Frac(v / (2.4 * u)) < 0.4 ? gold2 : dark : 0; if (v < grip + 2.6 * u) return h < 11 * u && d < 1.5 * u ? gold : 0; double e = (L - v) / u, w = Min(3.0, e * 0.42) * u; return h < w && d < Max(0.6, 1.1 * u * (1 - h / Max(1, w) * 0.5)) ? h < 0.7 * u && e > 12 ? steel1 : steel : 0; });
        }
        void Vexillum()
        {
            int side = W, top = side + I(76 * u), y = top - I(22 * u), half = W / 2; double r = Max(1.1, 1.6 * u), z = -r - 1.4 * u; Foot(14); Staff(g, 0, 0, top, 0, r); byte red = T[0]; Rail(g, -half - U(4), half + U(4), y, z, 1.3 * u); Lathe(g, 0, z, new[] { y - 2.4 * u, 2.2 * u, y + 2.4 * u, 2.2 * u }, gold);
            Hang(g, Cloth(W, H > W * 1.5 ? W : H, words: false), -half + W - 1, y - I(1.4 * u), I(z) - th, 0.8); foreach (int s in new[] { -1, 1 }) { double x = s * (half + 2.6 * u); Rod(g, x, y - 1 * u, z, x, y - 12 * u, z, 0.7 * u, 0.7 * u, red); g.Fill(x - 2.6 * u, y - 20 * u, z - 1, x + 2.6 * u, y - 11 * u, z + 1, (px, py, pz) => { double v = (py - y + 20 * u) / (9 * u), w = v < 0.5 ? v * 2 : 1 - (v - 0.5) * 1.2; return Abs(px - x) < w * 2.4 * u ? gold : 0; }); }
            // plaque with the letters, wreath and the eagle on top
            int pw = I(15 * u), py0 = top - I(12 * u), ph = Max(9, I(11 * u)); string t = text.Length > 0 ? text : "SPQR"; var L = Layout(t.Replace("/", " "), pw * 2 - 4, 3, out int k); int tw = L.Count > 0 ? L[0][0].Length * k : 0; pw = Max(I(tw / 2.0) + U(3), I(12 * u)); g.Box(-pw, py0, -U(2), pw, py0 + ph, U(2), gold); g.Box(-pw + 1, py0 + 1, -U(2), pw - 1, py0 + ph - 1, -U(2) + 1, red); g.Box(-pw + 1, py0 + 1, U(2) - 1, pw - 1, py0 + ph - 1, U(2), red);
            if (L.Count > 0) for (int q = 0; q < 2; q++) { var p = g.At(0, 0, 0, q * 2); int hg = L[0].Length * k; for (int rr = 0; rr < hg; rr++) for (int c = 0; c < tw; c++) if (L[0][rr / k][c / k] == '#') p.Set(I(tw / 2.0) - 1 - c, py0 + (ph - hg) / 2 + hg - 1 - rr, -U(2), gold1); }
            double by = py0 + ph; g.Box(-I(8 * u), I(by), -U(3), I(8 * u), I(by + 2 * u), U(3), gold2); Plate(g, a["top"] > 1 && a["top"] == 3 && a["second"] > 0 ? Fig(a["second"]) : Named("Eagle"), 0, by + 1.4 * u, -U(3) / 2.0, Max(14, I(32 * u)), Max(2, U(3)), gold, gold2, gold1, false, true);
            double wy = y - side - 14 * u; for (int i = 0; i < 2; i++) { double cy = Max(34 * u, wy - i * 13 * u) - 0; if (i == 1 && cy >= wy - 6 * u) break; g.Fill(-6.4 * u, cy - 6.4 * u, -r - 2 * u, 6.4 * u, cy + 6.4 * u, -r + 1, (px, py, pz) => { double q = Sqrt(px * px + Sq(py - cy)) / u; return q > 6.2 ? 0 : q > 5 ? gold2 : q > 3 ? gold : q > 2 ? gold2 : gold1; }); }
        }
        void Nobori()
        {
            int n = many, w = Max(10, I(W * 0.62)), h = Max(I(H * 1.7), w * 3); if (text.Length > 0) h = Max(h, Min(w * 6, I(w * 1.32 + text.Length * 8.5 * Max(1, (int)(w * 0.42 / 5))))); int step = w + I(18 * u), top = h + I(34 * u); for (int i = 0; i < n; i++)
            {
                double x = ((n - 1) / 2.0 - i) * step + w / 2.0; double r = Max(1.05, 1.3 * u); byte bam = g.C(0xb79a55), bam1 = g.C(0x8f7539); if (a["wood"] > 0) { bam = wood[0]; bam1 = wood[2]; } g.Fill(x - r - 1, 0, -r - 1, x + r + 1, top, r + 1, (px, py, pz) => Sq(px - x) + Sq(pz) <= Sq(Frac(py / (13 * u)) < 0.09 ? r + 0.45 * u : r) ? Frac(py / (13 * u)) < 0.09 ? bam1 : bam : 0);
                int y = top - I(5 * u); Rod(g, x, y, 0, x - w - 3 * u, y, 0, Max(0.9, 0.9 * u), Max(0.9, 0.9 * u), bam); var save = new[] { T[0], T[1] }; if (i % 2 == 1 && a["layout"] != 4) { T[0] = save[1]; T[1] = save[0]; } var m = Cloth(w, h, number: i); T[0] = save[0]; T[1] = save[1]; int x0 = I(x - r - 1.6 * u) - 1; Hang(g, m, x0, y - U(2), -th / 2, 0.16); byte lp = g.C(0x2a2a30);
                for (int j = 0; j < 9; j++) { int ly = y - U(2) - I(h * (0.02 + j * 0.115)); g.Box(x0, ly - U(2), -Max(1, I(r)) - 1, I(x + r) + 1, ly, Max(1, I(r)) + 1, 0); Staff2(x, ly - U(2), ly, r, bam, lp, x0); } for (int j = 0; j < 4; j++) { int lx = x0 - I((w - 3 * u) * j / 3.0); g.Box(lx - U(2) + 1, y - U(2) - 1, -U(1), lx + 1, y + U(2), U(1), lp); }
                Tip(g, x, top, 0, 0.8, 2); if (!a.On("base")) continue; byte b0 = g.C(0x4b4f52), b1 = g.C(0x5e6366); g.Box(I(x - 9 * u), -U(5), -I(9 * u), I(x + 9 * u), 0, I(9 * u), b0); g.Box(I(x - 6 * u), 0, -I(6 * u), I(x + 6 * u), U(5), I(6 * u), b1); Staff(g, x, 0, U(6), 0, r);
            }
        }
        void Staff2(double x, int y0, int y1, double r, byte c, byte loop, int x0) { g.Fill(x - r - 1, y0, -r - 1, x + r + 1, y1, r + 1, (px, py, pz) => { double q = Sq(px - x) + Sq(pz); return q <= r * r ? c : q <= Sq(r + 1) ? loop : 0; }); g.Box(x0, y0, -Max(1, I(0.7 * u)), I(x - r) + 1, y1, Max(1, I(0.7 * u)), loop); }

        // ---- throne ----
        void Throne()
        {
            double hw = 30, back = 26; byte m0 = g.C(0xd8d2c4), m1 = g.C(0xc3bcab), m2 = g.C(0xa79f8d), r0 = T[0], r1 = T[1] == T[0] ? T[2] : T[1], r2 = g.C(Tint(rgb[0], 0.78)); void B(double x0, double y0, double z0, double x1, double y1, double z1, byte c) => g.Box(I(x0 * u), I(y0 * u), I(z0 * u), I(x1 * u), I(y1 * u), I(z1 * u), c);
            double y = 0; if (a.On("base")) { for (int i = 0; i < 3; i++) { double e = (2 - i) * 7; B(-hw - 6 - e, i * 5, -30 - e, hw + 6 + e, i * 5 + 5, back + 4, i % 2 == 0 ? m0 : m1); B(-hw - 6 - e, i * 5 + 3.6, -30 - e, hw + 6 + e, i * 5 + 5, back + 4, m2); B(-11, i * 5, -30.9 - e, 11, i * 5 + 5.9, -30 - e + (i < 2 ? 7 : 40), r0); foreach (int s in new[] { -1, 1 }) B(s < 0 ? -11 : 9, i * 5, -30.9 - e, s < 0 ? -9 : 11, i * 5 + 5.9, -30 - e + (i < 2 ? 7 : 40), gold); } y = 15; }
            // back cloth with the arms, posts, canopy, curtains
            int top = I((y + 96) * u), cw = I(52 * u), ch = I(88 * u), zb = I((back - 3) * u); var save = W; var m = PaintBig(cw, ch); for (int r = 0; r < ch; r++) for (int c = 0; c < cw; c++) { int f = I(a["folds"] / 100.0 * 1.4 * u * Sin(c / (6.5 * u) * 2 * PI)); g.Box(I(cw / 2.0) - 1 - c, top - 1 - r, zb + Min(0, f), I(cw / 2.0) - c, top - r, zb + U(2), m[r, c]); }
            foreach (int s in new[] { -1, 1 }) { foreach (double z in new[] { back - 2.0, -19 }) { double x = s * hw; Lathe(g, x * u, z * u, new[] { y * u, 4.4 * u, (y + 4) * u, 4.4 * u, (y + 4.01) * u, 3.0 * u, (y + 7) * u, 2.4 * u, (y + 96) * u, 2.0 * u }, wood[0], 0, (yy, t) => Frac(yy / (9 * u) + t / (2 * PI)) < 0.30 && yy > (y + 8) * u ? gold2 : gold); } }
            B(-hw - 4, y + 96, -23, hw + 4, y + 99, back + 1, gold2); B(-hw - 3, y + 99, -22, hw + 3, y + 103, back, gold); B(-hw + 1, y + 97, -18, hw - 1, y + 98, back - 3, r2); g.Fill(-(hw + 2) * u, (y + 103) * u, -21 * u, (hw + 2) * u, (y + 124) * u, (back - 1) * u, (x, yy, z) => { double v = (yy / u - y - 103) / 20, k = Pow(Max(0, 1 - v), 1.7) * 0.94 + 0.06, dx = Abs(x) / ((hw + 2) * u), dz = Abs(z - 2 * u) / (23 * u), q = Max(dx, dz); return v > 1 || q > k ? 0 : Frac((dx > dz ? z / u : x / u) / 9 + 0.25) < 0.5 ? r0 : r1; });
            Ball(g, 0, (y + 125) * u, 2 * u, 3.4 * u, 3.4 * u, 3.4 * u, gold); foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { -21.0, back - 1 }) { Lathe(g, s * (hw + 1) * u, z * u, new[] { (y + 103) * u, 2.6 * u, (y + 105) * u, 1.4 * u, (y + 107) * u, 3.0 * u, (y + 110) * u, 2.4 * u, (y + 114) * u, 0.7 * u }, gold); }
            Plate(g, a["second"] > 0 ? Fig(a["second"]) : Named("Crown"), 0, (y + 100) * u, -25 * u, I(24 * u), U(3), gold1, gold2, T[0] == gold ? T[1] : T[0]);
            for (int q = 0; q < 3; q++) { bool front = q == 0; int len = front ? I((hw + 3) * u) : I(23 * u), dp = I(15 * u); for (int i = -len; i < len; i++) { double w = 11 * u, p = Abs(Frac((i + 0.5) / w + 0.5) - 0.5) * 2; int cell = (int)Floor((i + 0.5) / w + 0.5), h = I(dp * (0.62 + 0.38 * Sqrt(Max(0, 1 - p * p)))); if (p > 0.93) h = I(dp * 0.6); byte c = cell % 2 == 0 ? r0 : r1; for (int r = 0; r < h + U(2); r++) { byte v = r >= h ? i % 2 == 0 ? gold : gold2 : r > h - U(2.2) || r < U(2) ? gold : c; if (r >= h && i % 2 != 0 && r == h + U(2) - 1) continue; int yy = I((y + 97) * u) - r; if (front) g.Box(i, yy, -I(23 * u), i + 1, yy + 1, -I(23 * u) + U(1), v); else { int xx = q == 1 ? -I((hw + 3) * u) : I((hw + 3) * u) - U(1), zz = i + I(1.5 * u); if (zz < I(back * u)) g.Box(xx, yy, zz, xx + U(1), yy + 1, zz + 1, v); } } } }
            foreach (int s in new[] { -1, 1 }) { double x = s * (hw - 1.4), z = back - 9; for (int yy = I(y * u); yy < I((y + 96) * u); yy++) { double v = yy / u - y, t = v < 40 ? 0.50 + 0.5 * Sq((40 - v) / 40) : 0.50 + 0.5 * Sq((v - 40) / 56), d = 14 * t; g.Fill(x * u - 3 * u, yy, z * u - d * u, x * u + 3 * u, yy + 1, z * u + 5 * u, (px, py, pz) => { double fold = 1.1 * Sin((pz / u - z) / t * 1.5); return Abs(px / u - x - fold * s * -1) < 1.2 && pz / u > z - d && pz / u < z + 5 ? Abs(v - 40) < 1.8 ? gold : pz / u < z - d + 1.4 ? gold : Sin((pz / u - z) / t * 1.5) > 0.2 ? r0 : r2 : 0; }); } }
            // the seat: frame, cushions, carved back with a crown of spires
            double sy = y; foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { -13.0, 10 }) { Lathe(g, s * 13 * u, z * u, new[] { sy * u, 3.0 * u, (sy + 2.4) * u, 3.2 * u, (sy + 4) * u, 1.7 * u, (sy + 11) * u, 2.6 * u, (sy + 13) * u, 2.6 * u }, gold, 0, (yy, t) => yy < (sy + 2) * u ? gold2 : gold); }
            B(-15.4, sy + 12, -15.4, 15.4, sy + 17, 13, gold); B(-15.4, sy + 13.6, -15.9, 15.4, sy + 15.4, -15.4, gold2); g.Fill(-13 * u, (sy + 17) * u, -15 * u, 13 * u, (sy + 21) * u, 10 * u, (x, yy, z) => Sq(x / (13 * u)) * Sq(x / (13 * u)) + Sq((yy / u - sy - 17) / 3.8) < 1 ? r0 : 0);
            foreach (int s in new[] { -1, 1 }) { B(s < 0 ? -15.4 : 12.4, sy + 17, -14, s < 0 ? -12.4 : 15.4, sy + 20, 12, gold); Lathe(g, s * 14 * u, -13 * u, new[] { (sy + 17) * u, 1.6 * u, (sy + 22) * u, 2.2 * u, (sy + 28) * u, 1.6 * u }, gold); B(s < 0 ? -16 : 12, sy + 28, -14, s < 0 ? -12 : 16, sy + 31, 11, gold); B(s < 0 ? -15.4 : 12.6, sy + 31, -10, s < 0 ? -12.6 : 15.4, sy + 32, 9, r0); Ball(g, s * 14 * u, (sy + 30.4) * u, -14.6 * u, 3.0 * u, 3.2 * u, 3.0 * u, gold1); }
            g.Fill(-17 * u, (sy + 17) * u, 9 * u, 17 * u, (sy + 74) * u, 14 * u, (x, yy, z) => { double v = yy / u - sy - 17, ax = Abs(x) / u, h = 40 + 9 * Sqrt(Max(0, 1 - Sq(ax / 14))) - (ax > 12.6 ? 0 : 0); if (ax > 15.4 || v > (ax > 12.4 ? 44 : h)) return 0; bool pad = ax < 11 && v > 4 && v < h - 6 - ax * 0.16; double zz = z / u; if (pad) return zz < 10.6 ? 0 : zz < 12 ? Frac(ax / 5.5 + v / 7.0) < 0.10 || Frac(ax / 5.5 - v / 7.0) < 0.10 ? r2 : r0 : gold2; if (zz < 10 && !(ax > 12.4 || v > h - 2.4)) return 0; return ax > 12.4 && Frac(v / 6) < 0.2 ? gold2 : gold; });
            foreach (int s in new[] { -1, 1 }) Lathe(g, s * 14 * u, 11.6 * u, new[] { (sy + 61) * u, 2.6 * u, (sy + 63) * u, 1.4 * u, (sy + 65) * u, 2.8 * u, (sy + 68) * u, 2.0 * u, (sy + 73) * u, 0.6 * u }, gold); int fg = a["charge"]; if (fg > 0) Plate(g, Fig(fg), 0, (sy + 64) * u, 10 * u, I(18 * u), U(3), gold1, gold2, r0);
        }
        byte[,] PaintBig(int w, int h) { var m = Paint(w, h, h * 0.42); int b = Max(1, I(2 * u)); for (int r = 0; r < h; r++) for (int c = 0; c < w; c++) if (c < b || c >= w - b || r >= h - b) m[r, c] = gold; return m; }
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
    // ---- heraldry ----
    // A figure is drawn in a square from -100 to 100 with y up. Inks: a the figure, b its lines, c its second colour, x the field again.
    // P corners, S soft outline, L line from one half width to another, O oval; M/N mirror on and off, R n times around, @ dx dy size turn.
    sealed class Figure
    {
        readonly List<(double[] p, double w0, double w1, char ink, double x0, double y0, double x1, double y1)> parts = new List<(double[], double, double, char, double, double, double, double)>();
        public Figure(string s)
        {
            var t = s.Split(' '); int i = 0, times = 1; char ink = 'a'; bool mirror = false; double mx = 0, my = 0, size = 1, turn = 0;
            double[] Numbers()
            {
                var r = new List<double>();
                for (; i < t.Length && t[i].Length > 0 && (t[i][0] == '-' || t[i][0] >= '0' && t[i][0] <= '9'); i++) foreach (var v in t[i].Split(',')) r.Add(double.Parse(v, System.Globalization.CultureInfo.InvariantCulture));
                return r.ToArray();
            }
            void Add(double[] p, double w0, double w1)
            {
                for (int q = 0; q < times; q++)
                {
                    double an = -q * 2 * PI / times - turn * PI / 180, cs = Cos(an) * size, sn = Sin(an) * size; var o = new double[p.Length];
                    for (int k = 0; k < p.Length; k += 2) { o[k] = p[k] * cs - p[k + 1] * sn + mx; o[k + 1] = p[k] * sn + p[k + 1] * cs + my; }
                    Put(o, w0 * size, w1 * size); if (!mirror) continue;
                    var m = (double[])o.Clone(); for (int k = 0; k < m.Length; k += 2) m[k] = -m[k]; Put(m, w0 * size, w1 * size);
                }
                times = 1;
            }
            void Put(double[] p, double w0, double w1)
            {
                double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9; for (int k = 0; k < p.Length; k += 2) { x0 = Min(x0, p[k]); x1 = Max(x1, p[k]); y0 = Min(y0, p[k + 1]); y1 = Max(y1, p[k + 1]); }
                parts.Add((p, w0, w1, ink, x0, y0, x1, y1));
            }
            while (i < t.Length)
            {
                string c = t[i++];
                if (c == "M" || c == "N") { mirror = c == "M"; continue; }
                if (c == "R") { times = int.Parse(t[i++]); continue; }
                if (c.Length == 1 && "abcx".IndexOf(c[0]) >= 0) { ink = c[0]; continue; }
                var v = Numbers();
                if (c == "@") { mx = v[0]; my = v[1]; size = v[2] / 100; turn = v[3]; }
                else if (c == "P") Add(v, -1, -1);
                else if (c == "S") Add(Curve(v, true), -1, -1);
                else if (c == "L") { var p = new double[v.Length - 2]; Array.Copy(v, 2, p, 0, p.Length); Add(p.Length > 4 ? Curve(p, false) : p, v[0], v[1]); }
                else if (c == "O") { var p = new double[56]; for (int k = 0; k < 28; k++) { p[k * 2] = v[0] + v[2] * Cos(k * PI / 14); p[k * 2 + 1] = v[1] + v[3] * Sin(k * PI / 14); } Add(p, -1, -1); }
            }
        }
        static double[] Curve(double[] p, bool closed)
        {
            int m = p.Length / 2, n = closed ? m : m - 1, steps = 6; var o = new List<double>();
            double V(int i, int j) => p[(closed ? (i + m) % m : Clamp(i, 0, m - 1)) * 2 + j];
            for (int i = 0; i < n; i++) for (int k = 0; k < steps; k++) { double t = k / (double)steps; for (int j = 0; j < 2; j++) o.Add(0.5 * (2 * V(i, j) + (V(i + 1, j) - V(i - 1, j)) * t + (2 * V(i - 1, j) - 5 * V(i, j) + 4 * V(i + 1, j) - V(i + 2, j)) * t * t + (3 * V(i, j) - V(i - 1, j) - 3 * V(i + 1, j) + V(i + 2, j)) * t * t * t)); }
            if (!closed) { o.Add(p[p.Length - 2]); o.Add(p[p.Length - 1]); }
            return o.ToArray();
        }
        /// <summary>The figure as n x n cells of ink (0 none), the first row is the top one.</summary>
        public char[,] Raster(int n, bool flip = false)
        {
            var g = new char[n, n]; double px = 200.0 / n, thin = 0.55 * px;
            System.Threading.Tasks.Parallel.For(0, n, r =>
            {
                double y = 100 - (r + 0.5) * px;
                foreach (var q in parts)
                {
                    double w = q.w0 < 0 ? 0 : Max(thin, Max(q.w0, q.w1)); if (y < q.y0 - w || y > q.y1 + w) continue;
                    int c0 = Max(0, (int)((q.x0 - w + 100) / px) - 1), c1 = Min(n - 1, (int)((q.x1 + w + 100) / px) + 1);
                    for (int c = c0; c <= c1; c++) { double x = -100 + (c + 0.5) * px; if (q.w0 < 0 ? In(q.p, x, y) : Near(q.p, x, y, q.w0, q.w1, thin)) g[r, flip ? n - 1 - c : c] = q.ink; }
                }
            });
            return g;
        }
        static bool In(double[] p, double x, double y)
        {
            bool o = false; for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2) if (p[i + 1] > y != p[j + 1] > y && x < (p[j] - p[i]) * (y - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) o = !o;
            return o;
        }
        static bool Near(double[] p, double x, double y, double w0, double w1, double thin)
        {
            int n = p.Length / 2 - 1;
            for (int i = 0; i < n; i++)
            {
                double ax = p[i * 2], ay = p[i * 2 + 1], dx = p[i * 2 + 2] - ax, dy = p[i * 2 + 3] - ay, t = Clamp(((x - ax) * dx + (y - ay) * dy) / Max(1e-9, dx * dx + dy * dy), 0, 1);
                if (Sq(x - ax - dx * t) + Sq(y - ay - dy * t) <= Sq(Max(thin, w0 + (w1 - w0) * (i + t) / n))) return true;
            }
            return false;
        }
    }
    static readonly string[] Figures = {
        "None|None|Нет|",
        "Lion|Lion|Лев|a L 6 5 32,-30 60,-36 74,-12 58,10 58,32 74,44 S 72,40 90,50 94,66 86,72 90,84 78,92 74,80 64,74 68,62 58,54 L 17 14 -6,34 12,6 24,-26 S -14,44 14,42 30,20 38,-6 46,-28 34,-48 10,-46 2,-26 -10,-6 -26,12 -34,32 P -6,92 2,82 14,82 10,72 24,68 14,58 26,48 14,42 22,28 8,28 8,12 -6,18 -14,4 -24,16 -36,10 -34,28 -42,40 -30,56 L 10 7 -14,30 -36,24 -48,38 -64,46 O -67 47 9 8 L 10 7 -8,8 -32,-6 -46,4 -62,2 O -66 2 9 8 L 17 10 22,-30 -6,-40 -22,-50 L 9 7 -20,-50 -14,-64 -18,-74 L 6 6 -18,-76 -38,-78 L 17 11 28,-34 38,-56 L 9 7 38,-58 26,-74 28,-88 L 6 6 26,-90 4,-92 S -10,88 2,78 2,62 -8,50 -22,48 -34,40 -44,44 -34,54 -52,56 -56,66 -46,74 -34,78 -26,88 P -16,84 -12,98 -2,82 c L 3 2 -36,50 -48,48 -56,52 L 3 1 -72,54 -82,60 L 3 1 -75,47 -88,47 L 3 1 -72,41 -82,35 L 3 1 -72,8 -82,14 L 3 1 -75,1 -88,1 L 3 1 -72,-5 -82,-11 L 3 1 -42,-75 -50,-80 L 3 1 -40,-81 -46,-88 L 3 1 0,-89 -8,-94 L 3 1 2,-95 -4,-100 b O -34 68 4 4 L 2 2 -6,70 4,60 2,46 L 2 2 -24,40 -18,28 -8,30 L 2 2 4,-22 20,-16 32,-26",
        "Griffin|Griffin|Грифон|a L 6 5 32,-30 60,-40 78,-20 64,-2 72,12 S 70,8 84,14 90,28 80,40 72,30 62,24 S 2,26 14,54 12,78 26,98 30,78 42,90 46,70 60,78 60,58 72,58 68,40 76,32 60,20 40,8 20,4 L 16 14 -8,34 10,6 24,-26 S -14,40 10,36 28,18 38,-6 46,-28 34,-48 10,-46 2,-26 -10,-6 -24,12 -30,30 L 9 6 -12,28 -36,20 -50,30 L 9 6 -6,6 -32,-10 -50,-2 L 17 10 22,-30 -6,-40 -22,-50 L 9 7 -20,-50 -14,-64 -18,-74 L 6 6 -18,-76 -38,-78 L 17 11 28,-34 38,-56 L 9 7 38,-58 26,-74 28,-88 L 6 6 26,-90 4,-92 L 13 11 -14,34 -20,58 O -26 70 17 15 P -20,80 -2,100 -4,76 c L 4 2 -50,30 -68,42 L 4 2 -50,30 -72,28 L 4 2 -50,30 -64,16 L 4 2 -50,-2 -68,8 L 4 2 -50,-2 -72,-4 L 4 2 -50,-2 -64,-16 L 3 1 -42,-75 -50,-80 L 3 1 -40,-81 -46,-88 L 3 1 0,-89 -8,-94 L 3 1 2,-95 -4,-100 S -36,82 -54,80 -66,62 -62,48 -52,60 -38,58 b O -30 73 4 4 L 2 2 14,30 26,58 28,82 L 2 2 22,22 40,50 44,74 L 2 2 32,18 52,38 60,62 L 2 2 -10,62 -6,50 -10,36 L 2 2 -38,64 -52,66",
        "Dragon|Dragon|Дракон|a S -4,24 0,56 14,80 38,98 40,80 60,86 58,66 80,64 72,46 92,34 74,24 52,20 44,2 24,4 L 16 14 -14,34 4,10 14,-16 L 14 9 14,-14 10,-40 26,-60 52,-60 L 9 5 52,-60 74,-48 70,-28 52,-30 L 5 3 52,-30 44,-40 50,-48 P 40,-52 56,-38 60,-56 L 12 9 -14,36 -24,54 -28,64 S -20,82 -8,74 -12,60 -28,52 -46,46 -60,48 -46,56 -66,60 -72,70 -56,74 -42,80 P -24,78 -6,98 -12,74 P -36,80 -26,98 -24,78 L 11 6 0,-12 -22,-26 -14,-44 -20,-58 L 8 5 -8,14 -34,6 -44,16 c L 4 2 -20,-58 -40,-62 L 4 2 -20,-58 -30,-74 L 4 2 -20,-58 -8,-74 L 4 2 -44,16 -62,24 L 4 2 -44,16 -62,8 L 4 2 -44,16 -48,-2 S -58,54 -76,52 -84,60 -96,54 -86,48 -98,42 -80,40 b O -42 70 4 4 L 2 2 4,26 20,60 36,86 L 2 2 14,22 40,54 56,72 L 2 2 26,16 56,40 74,50 L 2 2 -20,22 -6,30 L 2 2 -10,8 4,16 L 2 2 -2,-6 12,0 L 2 2 0,-22 16,-18",
        "Unicorn|Unicorn|Единорог|a L 7 4 36,-22 62,-20 70,-44 84,-60 L 5 3 38,-20 70,-10 80,-28 92,-34 L 15 13 -8,30 10,8 28,-18 S -16,34 6,34 28,14 40,-6 46,-26 34,-44 14,-40 2,-22 -14,0 -24,14 L 12 9 -10,28 -12,50 -18,64 S -10,80 -2,68 -12,56 -26,54 -44,40 -54,40 -58,48 -50,58 -40,70 -26,80 P -20,78 -12,96 -8,74 L 8 5 -16,22 -40,24 -44,6 L 6 6 -44,4 -52,-2 L 8 5 -10,4 -36,-2 -42,-22 L 6 6 -42,-24 -50,-30 L 14 7 26,-26 0,-40 -8,-50 L 7 5 -8,-50 0,-70 -6,-80 L 14 8 34,-32 40,-56 L 7 5 40,-56 28,-76 30,-88 S -10,80 6,82 10,66 20,62 12,50 24,42 12,34 18,24 2,24 -2,44 c P -38,72 -30,76 -66,104 S -44,8 -40,0 -50,-8 -60,-6 S -42,-20 -38,-28 -48,-36 -58,-34 S -2,-76 -2,-86 -16,-90 -22,-86 S 34,-84 34,-96 20,-98 14,-94 b O -30 68 3 3 O -52 48 2 2 L 2 2 4,-20 20,-12 34,-22",
        "Horse|Horse|Конь|a L 9 5 36,-20 64,-14 74,-38 90,-58 L 7 4 38,-18 72,-2 84,-24 97,-34 L 16 14 -8,30 10,8 28,-18 S -16,36 6,36 28,16 40,-6 48,-26 34,-46 14,-42 2,-22 -14,0 -26,14 L 13 10 -10,30 -12,52 -18,66 S -10,84 0,70 -10,56 -26,54 -44,38 -56,38 -60,48 -52,58 -42,72 -28,82 P -22,80 -14,98 -8,76 L 9 6 -16,22 -42,24 -46,6 L 9 6 -10,4 -38,-2 -44,-22 L 15 8 26,-26 0,-40 -10,-50 L 8 6 -8,-50 0,-70 -6,-80 L 15 9 34,-32 42,-56 L 8 6 42,-56 30,-76 32,-88 S -12,86 8,86 12,70 24,66 14,52 28,42 14,34 20,22 2,24 -2,46 c S -46,10 -42,0 -52,-10 -64,-6 S -44,-20 -40,-30 -50,-38 -62,-34 S -2,-76 -2,-86 -16,-92 -24,-86 S 36,-84 36,-96 22,-100 14,-94 b O -32 69 3 3 O -54 47 2 2 L 2 2 4,-20 20,-12 36,-22",
        "Bear|Bear|Медведь|a L 22 20 -4,34 10,0 20,-28 S -16,48 14,48 36,24 44,-8 46,-34 26,-52 4,-46 -8,-20 -22,6 -32,30 L 13 10 -14,32 -40,30 -54,44 O -58 48 12 10 L 13 10 -8,4 -36,-6 -52,4 O -56 6 12 10 L 19 13 18,-34 -8,-52 -14,-68 L 9 9 -14,-78 -34,-82 L 19 14 32,-38 36,-62 L 12 11 36,-64 32,-80 L 9 9 32,-88 10,-91 S -6,88 12,78 14,58 0,46 -20,48 -34,48 -50,50 -54,62 -44,70 -32,76 -20,88 O -2 86 9 9 c L 3 1 -64,56 -76,66 L 3 1 -68,50 -82,52 L 3 1 -67,43 -80,38 L 3 1 -64,14 -76,20 L 3 1 -68,6 -82,6 L 3 1 -65,-1 -78,-8 L 3 1 -40,-82 -50,-88 L 3 1 4,-91 -6,-97 L 2 2 -40,52 -52,48 b O -26 70 4 4 O -52 60 4 4 L 2 2 -30,52 -46,54 L 2 2 0,-28 18,-20 34,-32 L 2 2 -16,20 -2,10 6,20",
        "Wolf|Wolf's head|Голова волка|a S -8,72 16,56 36,34 48,6 52,-24 P 52,-24 48,-88 36,-62 26,-96 14,-66 2,-94 -8,-60 -22,-82 -24,-50 -10,-20 S -18,50 -40,44 -64,26 -92,16 -94,4 -78,-2 -56,0 -34,2 -58,-10 -80,-16 -76,-26 -54,-30 -30,-24 -14,-22 10,-40 40,-60 56,-30 46,10 30,44 6,62 P -14,48 -12,96 12,60 P 8,60 24,94 32,44 b P -44,32 -28,36 -34,26 P -94,14 -84,18 -82,6 -92,4 L 2 2 16,44 34,14 34,-16 L 2 2 4,20 14,-4 10,-26 L 2 2 20,-20 26,-44 L 2 2 -4,56 2,78 c S -34,0 -56,-8 -76,-12 -92,-6 -84,-14 -64,-18 -36,-12 x P -74,-1 -70,-10 -66,0 P -54,1 -50,-7 -46,2 P -62,-16 -58,-8 -54,-20",
        "Boar|Boar's head|Голова кабана|a S -98,4 -96,22 -76,28 -44,42 -16,58 12,60 42,54 62,34 72,6 66,-30 50,-50 20,-48 -10,-38 -36,-38 -62,-40 -74,-30 -58,-20 -34,-12 -62,-6 -88,-8 P 58,40 72,54 74,32 92,36 82,14 100,8 84,-8 96,-24 78,-28 82,-48 58,-46 P 2,52 14,90 32,52 P -38,42 -32,60 -20,50 -12,70 0,54 8,60 c P -70,-22 -80,10 -72,16 -60,-20 P -48,-20 -56,6 -48,12 -38,-18 b P -40,24 -22,30 -28,16 O -90 8 4 5 L 2 2 36,38 48,10 42,-24 L 2 2 20,28 28,4 22,-20 L 2 2 14,78 17,58 L 2 2 -62,-8 -36,-13",
        "Stag|Stag's head|Голова оленя|M a S 0,24 16,26 22,10 14,-14 12,-44 8,-60 0,-64 -8,-60 -12,-44 -14,-14 -22,10 -16,26 S 16,16 34,30 56,28 44,14 24,8 L 6 4 10,24 22,48 46,54 66,74 70,96 L 5 3 22,46 16,66 22,84 L 5 3 42,53 40,72 48,90 L 5 3 58,66 80,72 90,88 L 5 3 52,57 74,54 92,62 L 4 3 14,34 4,46 6,58 b O 12 2 4 5 O 5 -54 3 3 L 2 2 22,16 40,22 L 2 2 6,-20 6,-40 N c P -7,16 0,26 7,16 0,4",
        "Bull|Bull's head|Голова быка|M a S 0,42 20,42 32,24 26,2 20,-30 22,-52 12,-68 0,-70 -12,-68 -22,-52 -20,-30 -26,2 -32,24 -20,42 S 28,28 48,32 66,24 56,12 34,10 c L 11 3 18,40 46,44 70,60 76,82 66,98 b O 18 10 5 5 O 9 -56 4 5 L 2 2 14,-62 0,-66 L 2 2 32,22 52,22 L 2 2 8,40 6,28 N b L 2 2 0,42 0,24 c L 3 3 -10,-60 -12,-76 0,-86 12,-76 10,-60",
        "Fish|Two fishes|Две рыбы|a S -86,34 -66,52 -30,58 6,50 36,36 62,38 88,58 82,34 90,8 62,24 36,24 6,12 -30,10 -66,18 P -26,56 -6,74 10,50 P -20,12 -4,-2 8,14 S 86,-34 66,-16 30,-10 -6,-18 -36,-32 -62,-30 -88,-10 -82,-34 -90,-60 -62,-44 -36,-44 -6,-56 30,-58 66,-50 P 26,-12 6,6 -10,-18 P 20,-56 4,-70 -8,-54 b O -66 38 4 4 O 66 -30 4 4 L 2 2 -50,50 -44,34 -50,18 L 2 2 50,-18 44,-34 50,-50 L 2 2 -28,46 -22,34 -28,22 L 2 2 -8,42 -2,31 -8,20 L 2 2 28,-22 22,-34 28,-46 L 2 2 8,-26 2,-37 8,-48",
        "Snake|Staff and snake|Посох и змея|c L 5 5 0,-98 0,78 O 0 86 11 11 a L 4 9 -8,-92 26,-74 24,-52 -20,-38 -30,-14 14,2 32,24 -2,42 -28,54 S -20,46 -36,44 -52,52 -50,62 -34,66 -20,62 b O -38 58 3 3 c L 2 1 -52,56 -66,56",
        "Eagle|Eagle|Орёл|M a L 9 7 12,8 32,22 48,46 60,72 76,78 82,66 L 7 5 70,72 98,46 L 8 5 62,64 98,18 L 8 5 54,52 92,-10 L 8 5 44,38 80,-30 L 8 5 34,24 60,-42 L 8 5 22,14 38,-42 S 0,34 16,26 20,6 14,-20 0,-40 -14,-20 L 8 6 0,-36 0,-96 L 8 5 4,-36 20,-88 L 8 5 6,-38 38,-72 L 9 6 10,-22 30,-46 N a L 11 9 0,24 -4,46 -2,62 O -2 74 15 13 S -10,84 -28,82 -40,66 -26,70 -12,62 P 6,86 22,88 13,78 24,74 12,68 M c L 4 2 30,-46 50,-48 L 4 2 30,-46 46,-62 L 4 2 30,-46 28,-66 b O 0 -40 12 4 L 2 2 10,14 0,6 L 2 2 10,-2 0,-10 L 2 2 8,-16 0,-24 N b O -9 77 3 3 c L 3 2 -26,68 -34,58",
        "Eagle2|Double eagle|Двуглавый орёл|M a L 9 7 12,8 32,22 48,46 60,72 76,78 82,66 L 7 5 70,72 98,46 L 8 5 62,64 98,18 L 8 5 54,52 92,-10 L 8 5 44,38 80,-30 L 8 5 34,24 60,-42 L 8 5 22,14 38,-42 S 0,34 16,26 20,6 14,-20 0,-40 -14,-20 L 8 6 0,-36 0,-96 L 8 5 4,-36 20,-88 L 8 5 6,-38 38,-72 L 9 6 10,-22 30,-46 L 9 6 5,24 10,42 16,54 O 19 60 11 10 S 24,69 38,68 48,54 36,57 26,52 c L 4 2 30,-46 50,-48 L 4 2 30,-46 46,-62 L 4 2 30,-46 28,-66 P 10,73 30,73 34,86 25,80 20,90 15,80 6,86 b O 24 62 3 3 O 0 -40 12 4 L 2 2 10,14 0,6 L 2 2 10,-2 0,-10 L 2 2 8,-16 0,-24 N c P -14,84 14,84 20,99 9,92 0,103 -9,92 -20,99",
        "Phoenix|Phoenix|Феникс|M a S 8,10 30,20 50,44 56,72 50,98 72,84 84,60 96,66 98,36 84,20 92,4 70,-2 74,-18 50,-18 44,-32 24,-22 10,-12 S 0,40 12,28 14,0 0,-30 -14,0 -12,28 N a L 8 7 0,30 -8,50 -2,64 O -3 72 12 10 S -10,79 -26,78 -34,68 -20,69 -10,64 L 5 2 2,82 14,98 L 5 2 6,78 24,86 M c L 5 3 2,-26 10,-60 30,-80 38,-96 L 5 3 0,-26 0,-94 S 34,-74 44,-74 46,-90 36,-98 30,-88 b L 2 2 20,12 48,30 66,64 L 2 2 24,2 58,14 82,44 L 2 2 24,-8 56,-4 76,10 N b O -8 74 3 3",
        "Raven|Raven|Ворон|a S -44,58 -30,72 -10,68 2,50 18,34 40,14 60,-10 96,-46 80,-46 60,-40 40,-34 14,-38 -8,-30 -28,-10 -38,16 -36,38 S -42,64 -62,60 -84,46 -66,46 -46,44 -34,44 P 30,-20 88,-66 70,-34 L 4 3 4,-34 0,-62 L 4 3 20,-34 20,-62 c L 3 2 0,-62 -16,-68 L 3 2 0,-62 -6,-76 L 3 2 0,-62 10,-70 L 3 2 20,-62 6,-68 L 3 2 20,-62 18,-76 L 3 2 20,-62 34,-68 b O -30 58 4 4 L 2 2 -14,28 14,18 44,-6 70,-32 L 2 2 -20,14 6,2 34,-16 L 2 2 -16,0 6,-12 26,-22 L 2 2 -60,53 -44,52",
        "Rooster|Rooster|Петух|a L 9 5 34,-4 62,14 72,44 58,66 L 9 5 36,2 74,26 90,58 78,86 L 8 4 32,6 48,34 48,60 34,74 L 8 4 38,-8 78,6 98,30 98,52 L 12 14 -16,54 -18,24 0,-6 S -28,30 -10,40 10,24 36,14 46,-6 34,-28 8,-40 -14,-30 -28,-6 L 8 4 0,-28 -4,-54 -8,-70 L 8 4 16,-28 18,-54 14,-70 S -14,78 0,66 -4,48 -20,42 -32,54 -30,70 P -28,68 -52,58 -30,52 c S -30,70 -34,86 -24,80 -20,96 -12,82 -2,92 0,76 8,70 -10,68 S -28,54 -36,42 -30,30 -22,42 L 3 2 -8,-70 -24,-72 L 3 2 -8,-70 -14,-84 L 3 2 -8,-70 4,-80 L 3 2 14,-70 0,-74 L 3 2 14,-70 12,-84 L 3 2 14,-70 28,-78 b O -20 64 3 3 L 2 2 -4,14 18,4 34,-10 L 2 2 -10,2 10,-10 26,-22",
        "Owl|Owl|Сова|M a S 0,78 24,74 44,88 48,60 50,30 48,-10 34,-46 0,-62 -34,-46 -48,-10 -50,30 -48,60 -44,88 -24,74 P 12,-50 34,-90 0,-74 L 4 3 14,-56 16,-74 b O 20 46 17 17 S 34,14 48,18 46,-10 34,-38 26,-14 L 2 2 12,10 0,2 L 2 2 12,-8 0,-16 L 2 2 10,-26 0,-34 a O 20 46 11 11 b O 20 46 6 6 N c P -8,38 8,38 0,18 L 5 5 -60,-72 60,-72",
        "Bee|Bee|Пчела|M c S 8,34 26,60 60,72 86,60 80,40 50,26 20,20 S 8,18 40,18 66,4 60,-14 34,-8 10,4 a O 0 36 15 14 O 0 58 12 11 S 0,26 16,16 20,-8 16,-36 8,-62 0,-84 -8,-62 -16,-36 -20,-8 -16,16 L 3 2 6,66 14,84 24,90 b L 5 5 -17,0 17,0 L 5 5 -18,-22 18,-22 L 5 5 -12,-46 12,-46 O 6 60 3 4 L 2 2 14,30 44,48 70,56",
        "Lis|Fleur-de-lis|Лилия|M a S 0,98 16,72 24,46 16,14 8,-6 -8,-6 -16,14 -24,46 -16,72 S 12,-6 24,22 42,48 64,56 84,44 92,20 84,-2 66,-8 56,4 64,14 58,28 44,22 34,2 28,-8 S -8,-20 -13,-44 0,-84 13,-44 8,-20 S 12,-20 22,-40 40,-54 60,-48 64,-32 52,-28 40,-34 30,-20 N c P -36,-6 36,-6 36,-22 -36,-22",
        "Rose|Rose|Роза|a R 5 O 0 54 36 34 c R 5 @ 0 0 100 36 S -8,58 0,86 8,58 0,44 @ 0 0 100 0 b R 5 @ 0 0 100 36 L 2 2 0,30 0,62 @ 0 0 100 0 b O 0 0 40 40 a R 5 O 0 20 17 17 c O 0 0 13 13",
        "Thistle|Thistle|Чертополох|M a L 5 5 0,-96 0,-10 S 4,-60 30,-40 56,-44 78,-24 60,-22 50,-6 34,-20 20,-34 4,-44 O 0 14 30 28 c P 0,36 6,92 14,60 26,84 28,54 46,66 28,28 0,28 b L 2 2 0,40 24,14 L 2 2 0,24 18,4 L 2 2 0,8 12,-6 L 2 2 24,34 6,10",
        "Trefoil|Clover|Клевер|a O 0 44 36 36 O -42 -8 36 36 O 42 -8 36 36 O 0 8 22 22 L 6 9 0,0 2,-50 18,-92 b L 2 2 0,14 0,56 L 2 2 -10,2 -48,-10 L 2 2 10,2 48,-10",
        "Oak|Oak tree|Дуб|a S -8,-30 -10,-66 -36,-88 -14,-84 0,-92 14,-84 36,-88 10,-66 8,-30 L 7 5 0,-20 -30,10 L 7 5 0,-20 30,10 O 0 62 34 32 O -40 44 32 30 O 40 44 32 30 O -58 10 30 26 O 58 10 30 26 O -26 -6 28 20 O 26 -6 28 20 O 0 24 34 30 b L 2 2 -50,54 -38,38 -52,28 L 2 2 50,54 38,38 52,28 L 2 2 -10,76 0,60 14,72 L 2 2 -66,4 -52,-2 L 2 2 66,4 52,-2 L 2 2 -16,30 0,18 16,30 L 2 2 0,-40 0,-70 c O -26 20 7 9 O 26 20 7 9 O 0 46 7 9 O -64 22 6 8 O 64 22 6 8 O -20 -10 6 8 O 20 -10 6 8 O -28 66 6 8 O 28 66 6 8",
        "Oakleaf|Oak leaf|Дубовый лист|a L 5 4 0,-96 0,-50 S 0,96 14,84 14,66 34,68 42,50 30,38 52,34 56,14 38,4 52,-8 46,-28 24,-26 18,-44 0,-52 -18,-44 -24,-26 -46,-28 -52,-8 -38,4 -56,14 -52,34 -30,38 -42,50 -34,68 -14,66 -14,84 b L 3 2 0,-50 0,80 L 2 2 0,-20 -30,-12 L 2 2 0,-20 30,-12 L 2 2 0,10 -36,20 L 2 2 0,10 36,20 L 2 2 0,40 -26,54 L 2 2 0,40 26,54",
        "Garb|Sheaf|Сноп|M a L 4 5 0,-12 0,40 L 4 5 3,-12 16,40 L 4 5 6,-12 34,36 L 4 5 9,-12 52,26 O 0 66 9 28 S 14,38 14,66 26,94 34,70 28,42 S 32,34 38,62 56,84 60,58 48,34 S 50,24 62,48 82,64 82,40 66,22 L 5 5 0,-24 0,-90 L 5 5 3,-24 16,-88 L 5 5 6,-24 32,-84 L 5 5 9,-24 48,-76 N c P -20,-10 20,-10 20,-26 -20,-26 M b L 2 2 -6,72 0,64 L 2 2 -6,56 0,48 L 2 2 24,78 24,52 L 2 2 48,68 44,46 L 2 2 72,50 62,32",
        "Castle|Castle|Замок|a P -78,-70 78,-70 78,-6 -78,-6 P -84,-86 84,-86 84,-68 -84,-68 P -78,-8 -78,34 -66,34 -66,22 -56,22 -56,34 -44,34 -44,22 -34,22 -34,34 -24,34 -24,-8 P 78,-8 78,34 66,34 66,22 56,22 56,34 44,34 44,22 34,22 34,34 24,34 24,-8 P -26,-8 -26,58 -34,58 -34,86 -20,86 -20,72 -8,72 -8,86 8,86 8,72 20,72 20,86 34,86 34,58 26,58 26,-8 x P -16,-70 -16,-34 -10,-22 0,-16 10,-22 16,-34 16,-70 P -5,24 -5,42 0,48 5,42 5,24 P -56,-4 -56,8 -51,14 -46,8 -46,-4 P 56,-4 56,8 51,14 46,8 46,-4 b L 2 2 -78,-10 78,-10 L 2 2 -84,-68 84,-68 L 2 2 -70,-30 -50,-30 L 2 2 -46,-48 -28,-48 L 2 2 70,-30 50,-30 L 2 2 46,-48 28,-48 L 2 2 -34,58 34,58",
        "Tower|Tower|Башня|a P -40,-74 -34,34 34,34 40,-74 P -54,-92 54,-92 54,-72 -54,-72 P -46,34 -46,82 -28,82 -28,62 -10,62 -10,82 10,82 10,62 28,62 28,82 46,82 46,34 x P -14,-72 -14,-38 -8,-26 0,-20 8,-26 14,-38 14,-72 P -6,2 -6,18 0,26 6,18 6,2 b L 2 2 -46,36 46,36 L 2 2 -54,-73 54,-73 L 2 2 -32,-4 -14,-4 L 2 2 14,14 32,14 L 2 2 -36,-40 -20,-40 L 2 2 20,-52 36,-52 L 2 2 18,-22 34,-22 c L 3 3 0,82 0,98 P 0,100 30,92 0,84",
        "Sword|Sword|Меч|a P -9,-34 -9,76 0,98 9,76 9,-34 b L 2 2 0,-30 0,70 c P -38,-34 -38,-46 38,-46 38,-34 O -38 -40 8 8 O 38 -40 8 8 P -6,-46 -6,-80 6,-80 6,-46 O 0 -88 11 11",
        "Swords|Crossed swords|Скрещённые мечи|M @ 0 0 104 42 a P -7,-46 -7,82 0,98 7,82 7,-46 b L 2 2 0,-40 0,74 c P -28,-46 -28,-56 28,-56 28,-46 P -5,-56 -5,-84 5,-84 5,-56 O 0 -90 9 9",
        "Axes|Crossed axes|Скрещённые топоры|M @ 0 0 104 40 c L 5 5 0,-96 0,90 a S 4,82 26,92 52,90 60,60 52,28 26,36 4,46 P -4,72 -26,80 -26,48 -4,56 b L 2 2 46,86 52,60 46,34 L 3 3 -5,-80 5,-74 L 3 3 -5,-68 5,-62",
        "Hammers|Hammer and pick|Молот и кирка|@ 0 0 104 40 c L 5 5 0,-94 0,66 a P -30,82 -30,54 30,54 30,82 b L 2 2 -20,82 -20,54 L 2 2 20,82 20,54 @ 0 0 104 -40 c L 5 5 0,-94 0,72 a S -60,40 -40,64 0,80 40,64 60,40 36,54 0,62 -36,54 b L 2 2 -7,78 -7,60 L 2 2 7,78 7,60",
        "Arrows|Sheaf of arrows|Стрелы|@ 0 0 100 32 a L 4 4 0,-90 0,80 P 0,100 -14,68 14,68 c P -3,-56 -16,-70 -16,-98 0,-84 16,-98 16,-70 3,-56 @ 0 0 100 -32 a L 4 4 0,-90 0,80 P 0,100 -14,68 14,68 c P -3,-56 -16,-70 -16,-98 0,-84 16,-98 16,-70 3,-56 @ 0 0 100 0 a L 4 4 0,-90 0,80 P 0,100 -14,68 14,68 c P -3,-56 -16,-70 -16,-98 0,-84 16,-98 16,-70 3,-56 P -26,8 26,8 26,-10 -26,-10",
        "Keys|Crossed keys|Скрещённые ключи|M @ 0 0 104 40 a L 6 6 0,-58 0,88 P 4,88 34,88 34,74 24,74 24,64 34,64 34,48 4,48 O 0 -72 22 20 x O 0 -72 10 9 P 10,72 18,72 18,62 10,62 c O 0 -48 10 5",
        "Anchor|Anchor|Якорь|a O 0 78 18 18 L 8 9 0,60 0,-78 P -40,50 40,50 40,34 -40,34 O -42 42 9 9 O 42 42 9 9 M L 9 7 0,-84 34,-72 58,-46 66,-20 P 42,-24 70,14 86,-32 N x O 0 78 9 9 c L 4 4 -18,24 12,8 -12,-12 14,-34 -10,-54 b L 2 2 -36,42 36,42",
        "Ship|Ship|Корабль|a S -92,-28 -60,-34 0,-38 60,-34 92,-24 80,-56 58,-78 0,-82 -56,-78 -80,-56 P -96,-10 -66,-10 -62,-36 -88,-36 P 96,-4 62,-4 58,-36 88,-36 L 4 3 0,-36 0,96 c S -50,72 0,78 50,72 58,30 50,-14 0,-8 -50,-14 -42,30 P 0,98 34,90 0,82 b L 3 3 -52,72 52,72 L 2 2 -84,-50 84,-50 L 2 2 -70,-66 70,-66 L 2 2 -16,74 -10,30 -16,-10 L 2 2 16,74 22,30 16,-10 L 2 2 0,76 -84,-12 L 2 2 0,76 84,-6",
        "Crown|Crown|Корона|a P -78,-40 -90,42 -46,2 -28,62 0,8 28,62 46,2 90,42 78,-40 O -90 50 11 11 O 90 50 11 11 O -28 70 11 11 O 28 70 11 11 O 0 16 9 9 P -80,-66 80,-66 80,-38 -80,-38 b L 2 2 -80,-39 80,-39 c O 0 -52 9 8 O -34 -52 7 7 O 34 -52 7 7 O -62 -52 6 6 O 62 -52 6 6 O -44 -14 6 6 O 44 -14 6 6 O 0 -12 7 9",
        "Cup|Cup|Кубок|a S -52,86 52,86 50,40 34,8 10,-8 -10,-8 -34,8 -50,40 L 7 6 0,-6 0,-62 S -44,-90 44,-90 34,-74 10,-60 -10,-60 -34,-74 O 0 -32 13 9 b L 3 3 -50,66 50,66 L 2 2 -42,-82 42,-82 L 2 2 -32,20 32,20 c O 0 44 9 10 O -28 46 6 7 O 28 46 6 7 M L 5 4 48,70 74,66 72,36 44,24",
        "Harp|Harp|Арфа|a L 9 7 -46,-82 -56,-20 -54,40 -40,78 S -46,84 -28,92 -8,76 16,66 40,74 58,88 66,76 48,56 20,48 -6,56 -28,72 L 10 8 58,80 50,30 20,-40 -22,-84 L 9 9 -46,-84 -20,-88 c L 2 2 -36,64 -36,-70 L 2 2 -22,66 -22,-74 L 2 2 -8,58 -8,-62 L 2 2 6,54 6,-48 L 2 2 20,50 20,-26 L 2 2 34,56 34,2",
        "Gear|Gear|Шестерня|a R 12 P -11,66 -9,94 9,94 11,66 O 0 0 74 74 x O 0 0 44 44 a R 6 L 7 7 0,0 0,50 O 0 0 20 20 b R 12 @ 0 0 100 15 O 0 60 3 3 @ 0 0 100 0 x O 0 0 9 9",
        "Flame|Flame|Пламя|a S 0,-90 40,-78 58,-44 52,-6 34,20 40,44 26,36 18,56 22,74 6,98 6,74 -8,52 -20,40 -28,56 -40,34 -44,10 -58,-14 -58,-48 -38,-78 c S 0,-82 26,-72 34,-46 22,-14 14,4 10,28 -2,6 -16,-6 -24,-26 -34,-48 -24,-74 b S 0,-80 14,-70 16,-54 4,-36 0,-22 -10,-40 -18,-56 -12,-72",
        "Skull|Skull and bones|Череп и кости|M L 8 8 -62,-44 62,-92 O 68 -86 10 9 O 62 -98 10 9 O 70 -34 9 9 O 62 -44 9 9 a S 0,92 36,84 56,56 54,24 40,6 28,-6 26,-34 0,-40 -26,-34 -28,-6 -40,6 -54,24 -56,56 -36,84 b S 10,30 24,44 40,36 40,18 26,8 12,14 P 0,14 8,-4 -8,-4 L 2 2 0,-20 0,-38 L 2 2 12,-18 11,-36 L 2 2 22,-16 19,-34",
        "Heart|Heart|Сердце|a S 0,52 22,82 58,84 84,58 84,22 58,-20 24,-56 0,-88 0,-88 -24,-56 -58,-20 -84,22 -84,58 -58,84 -22,82 b L 4 2 -62,50 -46,66 -28,62",
        "Hand|Hand|Рука|a S -30,-90 28,-90 30,-40 46,-24 44,-8 34,0 -30,0 -40,-14 -34,-44 L 11 9 -26,-6 -32,40 -36,66 L 11 9 -6,0 -8,50 -10,88 L 11 9 14,0 16,50 18,80 L 10 8 34,-4 38,30 42,54 L 11 9 -28,-36 -54,-6 -66,20 c P -36,-98 34,-98 34,-78 -36,-78 b L 2 2 -20,-30 0,-20 24,-26 L 2 2 -16,-46 4,-40 26,-46",
        "Wings|Wings|Крылья|M a L 10 8 8,-40 20,10 40,44 66,60 80,54 L 8 5 70,60 98,20 L 8 5 58,54 90,-6 L 8 5 46,44 76,-26 L 8 5 36,28 60,-42 L 8 5 26,10 42,-54 L 8 5 16,-14 24,-64 b L 2 2 18,-6 30,26 52,46 72,50 N c L 7 7 0,-60 0,70 O 0 78 10 10",
        "Sun|Sun|Солнце|a R 8 P -13,48 0,99 13,48 @ 0 0 100 22.5 R 8 S -10,46 -14,62 -2,76 4,92 8,76 2,66 10,46 @ 0 0 100 0 O 0 0 52 52 b L 3 3 -46,0 -44,20 -26,42 0,48 26,42 44,20 46,0 44,-20 26,-42 0,-48 -26,-42 -44,-20 -46,0 O -17 12 5 6 O 17 12 5 6 L 3 3 -20,-18 0,-26 20,-18 L 3 3 0,10 -4,-6 4,-6 L 3 2 -26,24 -10,24 L 3 2 26,24 10,24",
        "Moon|Crescent and star|Полумесяц и звезда|a O -14 0 82 82 x O 14 8 68 68 a @ 34 10 40 -8 R 5 P -24,30 0,98 24,30 0,0",
        "Star|Star|Звезда|a R 5 P -23,30 0,98 23,30 0,-4 b R 5 L 2 2 0,4 0,78",
        "Star8|Eight-pointed star|Восьмиконечная звезда|a R 4 P -22,22 0,98 22,22 0,0 @ 0 0 74 45 R 4 P -24,24 0,98 24,24 0,0 @ 0 0 100 0 b R 8 L 2 2 0,8 0,50 c O 0 0 12 12",
        "Pattee|Cross pattée|Тевтонский крест|a R 4 S -12,10 -16,40 -40,92 -40,92 0,94 40,92 40,92 16,40 12,10 0,0 b R 4 L 2 2 -14,44 -30,84 30,84 14,44 c O 0 0 12 12",
        "Maltese|Maltese cross|Мальтийский крест|a R 4 P -5,4 -44,96 0,72 44,96 5,4 0,0 b R 4 L 2 2 0,14 0,60",
        "Triquetra|Celtic knot|Кельтский узел|c L 5 5 0,54 38,38 54,0 38,-38 0,-54 -38,-38 -54,0 -38,38 0,54 a R 3 L 9 9 0,96 -30,65 -42,24 -30,-18 0,-48 42,-59 83,-48",
        "Tomoe|Three commas (tomoe)|Три запятых (томоэ)|a R 3 O 0 48 30 30 R 3 L 24 2 6,54 -26,74 -62,64 -86,34 b R 3 O 0 48 9 9",
        "Kiku|Chrysanthemum|Хризантема|a R 16 S -6,24 -14,78 0,97 14,78 6,24 b @ 0 0 100 11.25 R 16 L 2 2 0,24 0,80 @ 0 0 100 0 O 0 0 24 24 c O 0 0 15 15",
    };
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
