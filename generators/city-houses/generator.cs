using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CityHousesGenerator : IShapeGenerator
{
    public string Name => "CityHouses";
    public string DisplayName => Lang.L("City houses", "Городские дома");
    public string Description => Lang.L(
        "Rows of old city houses of sixteen kinds: Amsterdam, Bruges, Lübeck, the guild houses of Brussels, the Weser Renaissance, Polish houses with arcades, Telč, the merchants' house of Riga, Copenhagen, London, Paris, Venice, a corner house, Tyrol, Edinburgh. From one to six houses, all alike or each different. Fifteen shapes of gables and roofs, shops, arcades, high steps, bay windows, balconies, hoists, wall patterns. Materials are real blocks of the game.",
        "Ряды старых городских домов шестнадцати видов: Амстердам, Брюгге, Любек, дома гильдий Брюсселя, везерский ренессанс, польские дома с аркадами, Телч, рижский дом купцов, Копенгаген, Лондон, Париж, Венеция, угловой дом, Тироль, Эдинбург. От одного до шести домов, одинаковых или разных. Пятнадцать форм щипцов и крыш, лавки, аркады, высокие крыльца, эркеры, балконы, лебёдки, узоры на стенах. Материалы — настоящие блоки игры.");

    static readonly string[] Kinds = {
        "Canal|Amsterdam: houses on a canal|Амстердам: дома на канале", "Flemish|Bruges: stepped gables|Брюгге: ступенчатые щипцы", "Hanse|Lübeck: merchants' houses, brick Gothic|Любек: купеческие дома, кирпичная готика", "Guild|Brussels: guild houses with gilding|Брюссель: дома гильдий с позолотой",
        "Weser|Hamelin: scrolls and obelisks|Хамельн: завитки и обелиски", "Polish|Kazimierz: arcades and attics with a crest|Казимеж: аркады и аттики с гребнем", "Square|Telč: painted houses on the square|Телч: расписные дома на площади", "Merchants|Riga: house of the merchants' guild|Рига: дом купеческой гильдии",
        "Terrace|Obergrad: pointed windows, shingle roofs|Оберград: острые окна, крыши из черепицы", "Harbour|Copenhagen: harbour houses|Копенгаген: дома у гавани", "Georgian|London: Georgian terrace|Лондон: георгианские дома", "Paris|Paris: balconies and mansards|Париж: балконы и мансарды",
        "Venice|Venice: Gothic palace|Венеция: готический дворец", "Corner|Corner house of 1900 with a turret|Угловой дом 1900 года с башенкой", "Tyrol|Innsbruck: bay windows through all storeys|Инсбрук: эркеры на все этажи", "Scottish|Edinburgh: crow steps and turrets|Эдинбург: щипцы уступами и башенки" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    const string Auto = "Auto|As the kind has it|Как у вида";
    static readonly string[] Alike = { Auto, "Same|All alike|Все одинаковые", "Colours|Different colours|Разные цвета", "Different|Colours, gables and heights|Разные цвета, щипцы и высота" };
    static readonly string[] Tops = { Auto, "Turn|All of these in turn|Все по очереди", "Straight|Straight gable|Прямой щипец", "Stepped|Stepped gable|Ступенчатый щипец", "Spout|Spout gable|Щипец «носиком»", "Neck|Neck gable|Щипец с шеей", "Bell|Bell gable|Щипец колоколом", "Curved|Curved gable, round top|Фигурный щипец, круглый верх", "Volutes|Volutes and a pediment|Волюты и фронтон", "Rounds|Steps with round tops|Ступени с полукружиями",
        "Pillars|Steps with pillars|Ступени со столбиками", "Tiers|Storeys with scrolls and obelisks|Ярусы с завитками и обелисками", "Cornice|Straight cornice|Прямой карниз", "Crest|Attic with a crest|Аттик с гребнем", "Battlements|Battlements|Зубцы", "Eaves|Roof falls to the street|Крыша скатом на улицу", "Mansard|Mansard roof|Мансардная крыша" };
    static readonly string[] Grounds = { Auto, "Plain|Door and windows|Дверь и окна", "Shop|Shop window|Лавка с витриной", "Arcade|Arcade|Аркада", "Gate|Gate for carts|Ворота для повозок", "Stoop|High steps|Высокое крыльцо" };
    static readonly string[] Windows = { Auto, "Sash|Straight, small panes|Прямые, мелкая расстекловка", "Cross|Stone crosses|С каменным крестом", "Round|Round-headed|Полукруглые", "Segment|Low-arched|Лучковые", "Pointed|Pointed|Стрельчатые", "Pairs|Round-headed pairs|Парные полукруглые", "Ogee|Ogee arches|Килевидные", "Bands|Wide, of many lights|Широкие, из многих створок", "Shutters|With shutters|Со ставнями" };
    static readonly string[] Piers0 = { Auto, "None|None|Нет", "Strips|Flat strips|Плоские лопатки", "Pilasters|Pilasters|Пилястры", "Columns|Half columns|Полуколонны", "Shafts|Gothic shafts|Готические тяги", "Quoins|Stones at the corners|Камни по углам", "Recess|Tall niches through all storeys|Высокие ниши через все этажи" };
    static readonly string[] Oriels = { Auto, "None|None|Нет", "Box|Straight|Прямой", "Facet|Three-sided|Гранёный", "Turret|Round turret on the corner|Круглая башенка на углу", "Octagon|Eight-sided turret on the corner|Восьмигранная башенка на углу" };
    static readonly string[] Balconies = { Auto, "None|None|Нет", "Iron|Iron|Железные", "Stone|Stone|Каменные", "Long|Iron, along the whole front|Железные на весь фасад" };
    static readonly string[] Skins = { Auto, "None|Plain|Гладкие", "Bands|Bands of stone|Полосы камня", "Diamonds|Diamonds in the brickwork|Ромбы в кладке", "Envelopes|Sgraffito envelopes|Сграффито «конвертами»", "Chequer|Chequered|В шашку", "Patches|Scattered stones|Камни вразнобой", "Rustic|Joints between the blocks|Швы между блоками" };
    static readonly string[] YesNo = { Auto, "Yes|Yes|Да", "No|No|Нет" };
    static readonly string[] Figures = { Auto, "None|None|Нет", "Balls|Balls|Шары", "Obelisks|Obelisks|Обелиски", "Vases|Vases|Вазы", "Statues|Statues|Статуи", "Cocks|Weathercocks|Флюгеры-петушки" };
    static readonly string[] Dorms = { Auto, "None|None|Нет", "Gable|Gabled|С фронтоном", "Hip|Hipped|С вальмой", "Shed|Sloping|Наклонные", "Round|Round-topped|С круглым верхом", "Steps|Stepped stone|Каменные ступенчатые", "Volutes|Stone with volutes|Каменные с волютами", "Steep|Steep, pointed|Острые, крутые" };
    static readonly string[] Streets = { Auto, "None|None|Нет", "Pavement|Pavement with bollards|Тротуар с тумбами", "Quay|Quay with mooring posts|Набережная с причальными тумбами" };
    static readonly string[] Insides = { "Rooms|Furnished|С мебелью", "Floors|Floors and stairs|Этажи и лестницы", "Empty|Only walls and roof|Только стены и крыша" };
    static readonly string[] Doors = { "Closed|Closed|Закрыты", "Open|Open doorway|Открытый проём" };
    const string Stones = "Auto RedBrick OrangeBrick BrownBrick TanBrick CreamBrick BlackBrick Clinker Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubGreen DaubAsh DaubBrown Sandstone SandBricks Limestone LimeBricks Chalk ChalkBricks Claystone ClayBricks Granite GraniteBricks GraniteCobble Andesite AndesiteBricks Basalt BasaltBricks Shale ShaleBricks Phyllite PhylliteBricks Bauxite BauxiteBricks Travertine WhiteMarble GreenMarble RedMarble";
    const string Covers = "Auto TileRed TileOrange TileBrown TileGray TileBlack TileCream TileTan TileCopper Slate Lead OldCopper Copper Iron";
    const string Woods = "Auto Oak Walnut Birch Larch Pine Acacia Ebony Redwood Purpleheart Cypress Aged Iron OldCopper GreenMarble RedMarble Lead";
    const string Glasses = "Glass Quartz GreenGlass BlueGlass YellowGlass BrownGlass SmokyGlass VintageGlass";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Menu("scale", "Scale", "Масштаб", Scales, 2), Slider("row", "Houses in the row (0: as the kind)", "Домов в ряду (0 — как у вида)", 0, 0, 6), Menu("alike", "Houses", "Дома", Alike), Slider("seed", "Variant of the row", "Вариант ряда", 1, 1, 99), Slider("bays", "Windows across (0: as the kind)", "Окон по фасаду (0 — как у вида)", 0, 0, 7), Slider("storeys", "Storeys (0: as the kind)", "Этажей (0 — как у вида)", 0, 0, 7), Slider("deep", "Depth, blocks (0: as the kind)", "Глубина, блоков (0 — как у вида)", 0, 0, 16), Slider("high", "Height of the storeys, %", "Высота этажей, %", 100, 70, 150),
        Menu("top", "Gable or roof", "Щипец или крыша", Tops), Slider("slope", "Steepness of the roof, %", "Крутизна крыши, %", 100, 60, 150), Menu("ground", "Ground floor", "Первый этаж", Grounds), Menu("windows", "Windows", "Окна", Windows), Menu("piers", "Between the windows", "Между окнами", Piers0), Menu("skin", "Pattern of the walls", "Узор стен", Skins), Menu("oriel", "Bay window or turret", "Эркер или башенка", Oriels), Menu("balcony", "Balconies", "Балконы", Balconies), Menu("dormers", "Dormers", "Слуховые окна", Dorms), Menu("figures", "On top of the gables", "На верху щипцов", Figures), Menu("hoist", "Hoist beam", "Балка с крюком", YesNo), Menu("chimneys", "Chimneys", "Дымовые трубы", YesNo),
        new ShapeParameter { Id = "text", Label = Lang.L("Sign of the shop, year on the wall", "Вывеска лавки, год на стене"), Type = ParameterType.TextInput, Placeholder = Lang.L("name or year", "название или год"), Default = "1697" }, Menu("street", "Before the houses", "Перед домами", Streets, 1), Menu("door", "Doors", "Двери", Doors), Menu("inside", "Inside", "Внутри", Insides),
        Menu("wall", "Walls", "Стены", Some(Stones)), Menu("trim", "Trim: windows, cornices", "Отделка: окна, карнизы", Some(Stones)), Menu("dark", "Second trim", "Вторая отделка", Some(Stones + " Gold Copper OldCopper")), Menu("foot", "Plinth stone", "Камень цоколя", Some(Stones)), Menu("cover", "Roof", "Кровля", Some(Covers)), Menu("wood", "Doors and shop fronts", "Двери и витрины", Some(Woods)), Menu("glass", "Glass", "Стекло", Some(Glasses)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new Street(a, a.On("mirror") ? pen.Mirror() : pen).Build();
        pen.S.BlockAligned = a["scale"] == 0; GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }
    // ---- a row of houses; x along the street, z into the depth, y from the ground. A house owns its right wall; the left one is that of its neighbour ----
    sealed class Street
    {
        readonly Args a; Pen g; readonly Pen home; readonly int Q, U, H, kind; int look = 6, sign = 4, win = 6; byte S, T, D, F, R, R2, K, K2, G, M, W, W2, P, B0, C, faceD, faceM;
        int t, fl, hn, yp, over, bw, props = 1, L, Z, seed, mode, gt, inner; bool stained; double pitch; Func<int, int> rows; string text; string[] u;
        int V(int f, int h, int q, int m) => g.V(f, h, q, m);
        int B(double b) => (int)Round(b * U);
        int Or(string id, int usual) => a[id] > 0 ? a[id] : usual;
        public Street(Args a, Pen p) { this.a = a; g = home = p; Q = p.Q; U = p.U; H = U / 2; kind = a["kind"]; }
        sealed class House { public int i, x, L, n, fl, yp, hn, door, top, ground, win, pier, course, corn, oriel, balc, dorm, fig, skin, frame, hood, entry, ob = -1, on = 1, last; public int[] ys; public bool left, right, hoist, chim; public byte S, T, D, F, R, C; public double slope; public Func<int, int> rows; }
        readonly List<House> houses = new List<House>();
        // What each kind has; several numbers with commas take turns from house to house. Numbers of menus count from 1.
        static readonly string[] Usual = {   // houses, bays, width of a bay (tenths), depth, storeys, slope %, tops, ground floor, windows, piers, course, cornice, oriel, balcony, hoist, dormers, chimneys, figures, walls, look, frames, hoods, street, way in, alike
            "4 3 20 9 4,4,3,3 130 4,3,2,10,1 5 1 1 0 0 1 1 1 1 1 2,4 1,1,1,1,2 9 1 0 3 3 3", "3 3 20 9 4,4,3 150 1,1,7,1 1 2 7 0 0 1 1 1 1 1 1 2,6 3 1 0 2 2 3", "3 3 22 11 5,4,3 140 8,1 1 5 1 1 0 1 1 1 1 1 1 2,3 2 2 0 2 2 3", "4 3 19 9 4,4,4,3 130 6,9,5,9 1,2 2,3 4,3 2 2 1 3,1 2 1 1 5,4 1 9 1 6,3 2 5 3",
            "2 4 19 10 4,4,3 140 9 1 2 1 2 2 2,3 1 2 1 1 3 2,1 5 3 1 2 3 3", "3 4 17 9 4,3 60 11 3 1,3 1 2 2 1 1 2 1 1 3 1,4 5 1 2 2 1 3", "5 3 18 9 4,3 120 5,6,11,7,4 3 1,4 1,2 2 2 1 1 2 1 1 2 1,4,1,1 9 1 0 2 1 3", "1 5 19 12 5,4,4 150 9 1 5 5 1 2 1 1 2 1 1 5 1 2 2 4 2 2 1",
            "3 4 20 9 4,4,4 130 13 1 5 6 1 2 1 3,1 2 6 1 1 1,6 2 2 4 1 2 3", "5 3 19 9 4,3,3,3 110 13 2,1 1 1 1 5 1 1 2 2 1 1 1 9 1 0 3 3 3", "4 3 20 9 4,4,4,3 70 10 1 1 1 1 2 1 2 2 1 1 1 1 9 0 8 2 4 1", "3 4 18 11 4,4,4,4,3 100 14 2 1 1 1 3 1 4 2 5 1 1 7 9 1 1 2 1 1",
            "1 5 20 11 4,5,4 50 12 4 7 6 1 5 1 3 2 1 1 2 3 4 1 0 3 1 1", "1 6 19 12 5,4,4,4 110 14 2 3 3 2 3 4 2 2 7 1 4 1 9 1 6 2 1 1", "4 3 19 10 4,4,3 120 13,1,10,13 3 1 1 1 2 2,3 1 2 2 1 1 1 5 1 0 2 1 3", "3 3 20 9 4,3,3,3 150 1,13 1,2 1 1 1 1 4 1 2 6 1 1 6,1 6 1 0 2 0 3" };
        static readonly string[] Blocks0 = {   // walls | trim | second trim | plinth | roof | doors and shop fronts
            "RedBrick,BrownBrick,BlackBrick,OrangeBrick,Clinker|Limestone,Chalk,CreamBrick|CreamBrick|Andesite|TileOrange,TileRed,TileGray|GreenMarble,Redwood,Walnut,RedMarble", "Sandstone,RedBrick,Limestone,TanBrick,BrownBrick|Limestone,Sandstone,Chalk,CreamBrick|BrownBrick|Andesite|TileRed,TileOrange,TileBrown|Oak,RedMarble,Walnut",
            "RedBrick,OrangeBrick,BrownBrick|BrownBrick,BlackBrick,CreamBrick|BlackBrick|GraniteCobble|TileRed,TileOrange|Walnut,GreenMarble,Oak", "Limestone,Sandstone,Chalk,Travertine|Chalk,Limestone,Sandstone|Gold|Andesite|Slate,TileRed,TileGray|RedMarble,GreenMarble,Walnut",
            "RedBrick,Sandstone,ClayBricks|Sandstone,Limestone|Limestone|Conglomerate|TileOrange,TileRed,TileBrown|Oak,GreenMarble", "DaubYellow,Plaster,DaubPink,DaubLight,DaubOrange|Limestone,Chalk,Sandstone|DaubOrange,DaubTan|Limestone|TileRed,TileBrown|Walnut,Oak,GreenMarble",
            "DaubPink,DaubYellow,DaubGreen,DaubOrange,DaubAsh,Plaster|Plaster,Chalk,Limestone|DaubTan,DaubBrown|LimeBricks|TileOrange,TileRed,TileBrown|Oak,Walnut,GreenMarble,RedMarble", "RedBrick|Limestone|Gold|Granite|TileRed|OldCopper", "OrangeBrick,Phyllite,ClayBricks,Shale|Limestone,Sandstone,SandBricks|ClayBricks,Shale,BrownBrick,Phyllite|Phyllite|TileGray,TileRed,TileBrown|Oak,Walnut",
            "DaubYellow,RedBrick,DaubGreen,DaubPink,DaubAsh,DaubOrange|Plaster,Chalk|Limestone|Andesite|TileRed,TileOrange,TileGray|GreenMarble,RedMarble,Walnut,OldCopper", "BrownBrick,TanBrick,RedBrick|Plaster,Limestone|RedBrick|Limestone|Slate,TileGray|Ebony,RedMarble,GreenMarble,OldCopper", "Limestone,Sandstone|Chalk,Limestone|Limestone|Granite|Lead,Slate|GreenMarble,Walnut,RedMarble",
            "DaubPink,Bauxite,DaubYellow|WhiteMarble,Chalk|Limestone|Limestone|TileOrange,TileRed|Walnut,GreenMarble", "DaubTan,CreamBrick,DaubGreen|Chalk,Plaster|DaubOrange|Granite|OldCopper,Lead|Walnut,GreenMarble", "DaubYellow,DaubPink,DaubGreen,DaubLight,DaubOrange|Plaster,Limestone|Gold|Conglomerate|TileBrown,TileOrange,TileRed|Walnut,Oak,RedMarble", "GraniteCobble,SandBricks,AndesiteCobble,Shale|Sandstone,Limestone|SandBricks|Andesite|Slate,TileGray|RedMarble,Walnut,GreenMarble" };
        static string Nth(string list, int k) { var q = list.Split(','); return q[(k % q.Length + q.Length) % q.Length]; }
        byte Block(string menu, string list, int k) { string s = a.Text(menu); return Mat(g, s == "Auto" ? Nth(list, k) : s); }
        void Setup()
        {
            u = Usual[kind].Split(' '); var b = Blocks0[kind].Split('|'); int N(int i, int k = 0) => int.Parse(Nth(u[i], k)); seed = a["seed"] - 1; mode = Or("alike", N(24)); look = N(19); win = look < 5 ? 1 : 6;
            G = Mat(g, a.Text("glass")); M = Mat(g, "Lead"); W = Mat(g, "Oak"); W2 = Mat(g, "Walnut"); P = Mat(g, "GraniteBricks"); B0 = Mat(g, "Iron"); Sash = Mat(g, kind == 0 || kind == 9 || kind == 10 || kind == 6 ? "Plaster" : kind == 1 || kind == 2 || kind == 7 ? "Lead" : kind == 11 || kind == 13 ? "Birch" : "Oak"); faceD = Mat(g, "Lead"); faceM = Mat(g, "Gold");
            t = V(16, 8, 3, 2); gt = V(12, 6, 3, 2); over = V(6, 3, 1, 1); bw = V(16, 8, 4, 2); th0 = V(12, 6, 3, 2); tall = 1; text = a.Text("text"); open = a["door"] == 1; Z = B(Max(6, a["deep"] > 0 ? a["deep"] : N(3))); inner = B(3) + V(12, 6, 3, 2);
            int cnt = a["row"] > 0 ? a["row"] : N(0), x = 0; double hi = a["high"] / 100.0; var f = Array.ConvertAll(u[4].Split(','), int.Parse); for (int i = 0; i < cnt; i++)
            {
                int k = mode == 3 ? i + seed : seed, c = mode > 1 ? i + seed : seed; bool vary = mode == 3; var h = new House { i = i, x = x, n = a["bays"] > 0 ? a["bays"] : N(1), left = i > 0, right = i < cnt - 1 }; double one = N(2) / 10.0; if (vary) one += (Hash01(i, seed, 5) - 0.5) * 0.36; h.L = B(Max(4, Round(h.n * one)));
                h.top = a["top"] == 0 ? N(6, k) : a["top"] == 1 ? (i + seed) % 15 : a["top"] - 2; h.ground = Or("ground", N(7, k)); h.win = Or("windows", N(8, k)); h.pier = Or("piers", N(9, k)); if (h.pier == 7 && a["windows"] == 9 && a["piers"] == 0) h.pier = 1; h.course = N(10, k); h.corn = N(11, k); h.oriel = Or("oriel", N(12, k)); h.balc = Or("balcony", N(13, k)); h.hoist = Or("hoist", N(14, k)) == 1; h.dorm = Or("dormers", N(15, k)); h.chim = Or("chimneys", N(16, k)) == 1; h.fig = Or("figures", N(17, k)); if (a["dormers"] == 0 && h.dorm < 2) h.dorm = h.top == 14 ? 5 : a["top"] == 15 ? 2 : h.dorm; h.skin = Or("skin", N(18, k)); h.frame = N(20, k); h.hood = N(21, k); h.entry = N(23, k);
                if (h.oriel > 3 && i < cnt - 1) h.oriel = 1; int ns = a["storeys"] > 0 ? a["storeys"] : f.Length; if (vary && a["storeys"] == 0 && ns > 2) { double r = Hash01(i, seed, 9); ns += r < 0.28 ? -1 : r > 0.84 ? 1 : 0; }
                h.fl = V(16, 8, 4, 2) * (h.ground == 5 ? 2 : 1); h.yp = h.fl + V(6, 3, 1, 1); h.ys = new int[ns + 1]; h.ys[0] = h.fl; for (int j = 0; j < ns; j++) { double v = f[Min(j, f.Length - 1)] * hi; if (vary && j > 0) v += (Hash01(i, seed, 11) - 0.5) * 0.9; h.ys[j + 1] = h.ys[j] + B(Q == 0 ? Max(3, Round(v)) : Max(3, Round(v * 2) / 2)); } h.hn = h.ys[ns];
                h.S = Block("wall", b[0], c); h.T = Block("trim", b[1], c); h.D = Block("dark", b[2], c); h.F = Block("foot", b[3], c); h.R = Block("cover", b[4], c); h.C = Block("wood", b[5], kind == 10 ? i + seed : c); if (h.T == h.S) h.T = Mat(g, Nth(b[1], c + 1)); if (h.D == h.S) h.D = Mat(g, Nth(b[2], c + 1));
                h.slope = N(5) / 100.0 * a["slope"] / 100.0; if (h.top < 10 && h.slope < 1.1) h.slope = Max(h.slope, 1.2 * a["slope"] / 100.0); else if (h.top == 13) h.slope = Max(h.slope, 0.8 * a["slope"] / 100.0); else if (h.top > 9 && h.top < 13) h.slope = Min(h.slope, h.top == 10 && kind == 0 ? 9 : 0.55); if (h.top == 14) { double up = 2.6 * a["slope"] / 100.0; int run = V(4, 2, 1, 1), flat = B(1.15) / run, gut = h.corn > 2 ? V(10, 5, 2, 1) : V(8, 4, 1, 1); h.rows = e => { if (e < gut) return run; e -= gut; int q = e / run + 1; return run + (int)Round(run * (Min(q, flat) * up + Max(0, q - flat) * 0.32)); }; } else h.rows = Rows(h.slope, V(4, 2, 1, 1));
                h.door = h.n < 3 ? 0 : kind == 0 || kind == 10 || kind == 9 ? (kind == 10 ? h.n - 1 : (i & 1) == 0 ? h.n - 1 : 0) : h.n / 2; if (h.oriel == 2 || h.oriel == 3) { h.on = h.n < 5 ? h.oriel == 3 && h.n == 4 && kind != 4 ? 2 : 1 : kind == 4 || h.n % 2 == 0 ? 2 : h.oriel == 3 ? 1 : 3; h.ob = kind == 4 ? (i & 1) == 0 ? 0 : h.n - h.on : (h.n - h.on) / 2; h.last = ns > 2 && (kind == 4 && h.ground == 1 || h.top > 12 && h.ys[ns] - h.ys[ns - 1] < V(54, 27, 14, 7)) ? ns - 1 : ns; }
                houses.Add(h); x += h.L;
            }
        }
        /// <summary>The pen, the heights and the stones of a house become those everything is drawn with.</summary>
        void Use(House h) { g = home.At(h.x, 0, 0); L = h.L; fl = h.fl; yp = h.yp; hn = h.hn; S = h.S; T = h.T; D = h.D; F = h.F; R = R2 = K = K2 = h.R; C = h.C; rows = h.rows; Shut = C; Mate = D; Back = kind == 2 ? Mat(g, "Plaster") : D; }
        Plan Outline(House h) { int m = B(3); return new Plan(-m, -m, h.L + m, Z + m).Rect(h.left ? -m : 0, 0, h.right ? h.L + m : h.L, Z).Hide((x, z) => h.left && x < 0 || h.right && x >= h.L); }
        void Walls(House h)
        {
            Use(h); var p = Outline(h); int o = V(4, 2, 1, 0), x0 = h.left ? 0 : t; p.Fill(g, 0, yp, -(t - 1), o, F); p.Band(g, yp, T, Outs("321", "21", "1", "0")); p.Fill(g, yp, hn, -(t - 1), 0, S); g.Box(L - t, 0, t, L, hn, Z - t, S); if (h.left) { int q = houses[h.i - 1].hn; if (q < hn) g.Box(0, q, t, t, hn, Z - t, S); }
            g.Box(x0, fl - V(4, 2, 1, 1), t, L - t, fl, Z - t, P);
        }
        // ---- the front ----
        Row RowOf(House h, int i)
        {
            double hi = (h.ys[i + 1] - h.ys[i]) / (double)U, bay = h.L / (double)h.n / U; bool last = i == h.ys.Length - 2; Row r; switch (h.win)
            {
                case 2: r = new Row { head = 0, lights = 2, cross = true, wide = Min(1.4, bay * 0.7), high = hi - 1.4, rows = 2 }; break;
                case 3: r = new Row { head = 2, wide = Min(1.2, bay * 0.58), high = hi - 1.2, rows = 2, key = true }; break;
                case 4: r = new Row { head = 1, wide = Min(1.2, bay * 0.6), high = hi - 1.3, rows = 3, key = true }; break;
                case 5: r = new Row { head = 3, lights = 2, pic = 1, wide = Min(1.4, bay * 0.66), high = hi - 1.1, rows = 2 }; break;
                case 6: r = new Row { head = 2, lights = 2, pic = 1, wide = Min(1.6, bay * 0.72), high = hi - 1.2, rows = 2 }; break;
                case 7: r = new Row { head = 6, wide = Min(1, bay * 0.5), high = hi - 1.1, rows = 2 }; break;
                case 8: r = new Row { head = 0, lights = 4, cross = true, wide = bay * 0.84, high = hi - 1.4, rows = 2 }; break;
                case 9: r = new Row { head = 0, wide = Min(1, bay * 0.44), high = hi - 1.5, rows = 2, shut = true }; break;
                default: r = new Row { head = 0, wide = Min(1.1, bay * 0.58), high = hi - 1.4, rows = 3 }; break;
            }
            if (Q == 2 && r.lights == 1) r.wide = Min(r.wide, Max(2.0, bay * U - 4) / U); r.sill = 0.7; r.frame = h.win == 5 && h.frame < 2 ? 2 : h.frame; int hd = h.hood; if (hd == 6 && i != 1) hd = i == 2 ? 1 : 0; if (last && hd < 4 && i > 1) hd = 0; if (r.head != 0 && hd == 8) hd = 0; if (r.head == 0 && hd == 4) hd = 5; if (hd == 6 && r.head > 1) hd = 1; if (hi < 3.4 && (hd == 2 || hd == 3 || hd == 6)) hd = 1; r.hood = hd; return r;
        }
        bool Bay0(House h, int j, int i = 0) => h.ob >= 0 && j >= h.ob && j < h.ob + h.on && i < h.last;
        /// <summary>The place (twice its middle) and width of a way in. At full size it is whole blocks wide and stands on the grid of blocks, so that a door of the game fits.</summary>
        void Fit(int mid, int room, int want, out int c, out int n)
        {
            c = mid; n = Max(1, Min(want * U, room)); if (((n ^ c) & 1) == 1) n += n > 1 ? -1 : 1; if (Q > 0) return; int best = int.MaxValue; for (int k = want; k > 0; k--) { int m = k * U, e = 2 * U * (int)Round((mid - m) / (2.0 * U)) + m, off = Abs(e - mid) + (want - k) * 6 + (m > room ? 1000 : 0); if (off < best) { best = off; c = e; n = m; } }
        }
        void Front(House h)
        {
            Use(h); var w = g; int ns = h.ys.Length - 1, n = h.n, rec = h.pier == 7 && ns > 1 ? V(4, 2, 1, 1) : 0; var p = Outline(h); int m0 = (n - 1) / 2 - (n > 5 ? 1 : 0), m1 = n - m0; bool loggia = h.win == 7 && n > 3; if (n % 2 == 0) { m0 = n / 2 - 1; m1 = n / 2 + 1; } if (n == 5) { m0 = 1; m1 = 4; } if (rec > 0) for (int j = 0; j < n; j++) if (!Bay0(h, j) && !(loggia && j >= m0 && j < m1)) Recess(w, Mid(L, n, j), Edge(L, n, j + 1) - Edge(L, n, j), h.ys[1] + V(6, 3, 1, 1), hn - V(12, 6, 2, 1), rec); var wr = w.At(0, 0, rec);
            for (int i = 0; i < ns; i++)
            {
                if (loggia && i > 0) Loggia0(w, Edge(L, n, m0) + V(6, 3, 1, 1), Edge(L, n, m1) - V(6, 3, 1, 1), h.ys[i] + V(4, 2, 1, 0), h.ys[i + 1] - h.ys[i] - V(12, 6, 2, 1)); for (int j = 0; j < n; j++)
                {
                    if (i == 0 && (h.ground > 1 && h.ground < 5 || j == h.door || kind == 7 && n > 4 && Abs(j - h.door) == 1) || i > 0 && (Bay0(h, j, i) || loggia && j >= m0 && j < m1)) continue; var r = RowOf(h, i); int c = Mid(L, n, j), gap = Edge(L, n, j + 1) - Edge(L, n, j); if (h.oriel > 3 && i > 0 && c / 2 + gap / 3 > L - B(1.2)) continue; if (Out0(h, i, j)) r = r.With(q => { q.high += q.sill - 0.2; q.sill = 0.2; }); int y = h.ys[i] + Max(1, B(r.sill)); if (i == 0) y = Max(y, yp + V(8, 4, 1, 1)); int lim = i == ns - 1 ? hn - (h.corn > 0 ? V(16, 8, 2, 1) : V(6, 3, 0, 0)) : h.ys[i + 1] - V(9, 5, 1, 1), top = Min(y + B(r.high), lim); if (top - y < V(8, 4, 2, 1)) continue; Window(i > 0 ? wr : w, c, y, gap - 2 * (i > 0 ? rec : 0), r.With(q => q.high = (top - y) / (double)U), t - (i > 0 ? rec : 0), (j & 1) == 1);
                }
            }
            if (rec == 0) { for (int i = 1; i < ns; i++) if (h.course > 0) Course(p, h.ys[i], h.course - 1, T); } if (h.corn > 0) Course(p, hn, h.corn - 1, T);
            if (h.pier > 1 && h.pier < 6) for (int i = h.ground == 1 || h.ground == 5 ? 0 : 1; i < ns; i++) for (int e = 0; e <= n; e++) { if (e == n && h.oriel > 3 || e > 0 && e < n && (Bay0(h, e, i) && Bay0(h, e - 1, i) || loggia && e > m0 && e < m1)) continue; int y0 = i == 0 ? yp : h.ys[i], y1 = h.ys[i + 1] - (i == ns - 1 && h.corn > 0 ? V(12, 6, 1, 1) : V(4, 2, 1, 1)); Pier(w, L, Edge(L, n, e), y0, y1, h.pier == 2 ? 1 : h.pier == 3 ? 2 : h.pier == 4 ? 4 : 3, (e & 1) == 0 && i > 0); } if (h.pier == 6) Quoins(w, L, yp + V(1, 1, 0, 0), hn - (h.corn > 0 ? V(6, 3, 1, 1) : 0), V(8, 4, 2, 1), V(11, 6, 2, 1), V(6, 3, 1, 1), V(2, 1, 0, 0), T);
        }
        /// <summary>A tall shallow niche with an arched head.</summary>
        void Recess(Pen w, int cx2, int gap, int y0, int y1, int deep)
        {
            int n = gap - V(8, 4, 1, 1); if (((n ^ cx2) & 1) == 1) n--; if (n < V(12, 6, 3, 2)) return; double r = n / 2.0; int head = Q > 2 ? 0 : look < 5 ? 5 : 1, up = Rise(head, r, (n & 1) == 0 ? 0.5 : 0); var o = new Win { r = r, head = head, h = Max(1, y1 - y0 - up), back = deep, T = T, T2 = S, inside = (q, yy) => 0, step = Q == 0 ? new[] { 1, -1 } : new int[0] }; Put(w, cx2, y0, o, deep);
        }
        /// <summary>A row of narrow ogee arches on thin columns with round openings over them.</summary>
        void Loggia0(Pen w, int x0, int x1, int y, int high)
        {
            int n = x1 - x0, m = Max(2, (int)Round(n / (U * 1.05))), z0 = V(3, 2, 0, 0), z1 = V(9, 5, 2, 2); w.Box(x0, y, 0, x1, y + high, t, 0); w.Box(x0, y, z0, x1, y + high, z1, T); if (Q > 2) { int q = (n - 1) / 3, o3 = x0 + (n - 3 * q - 1) / 2; for (int i = 0; i < q; i++) { int xx = o3 + 3 * i + 1; w.Box(xx, y, 0, xx + 2, y + high - 2, 1, 0); w.Box(xx, y, 1, xx + 2, y + high - 2, 2, G); } return; } var f = w.At(x0, 0, z0); int big = 0, th = z1 - z0; for (int i = 0; i < m; i++)
            {
                int e0 = Edge(n, m, i), e1 = Edge(n, m, i + 1), c = e0 + e1, wd = Max(1, e1 - e0 - V(4, 2, 1, 1)); if (((wd ^ c) & 1) == 1) wd--; if (wd < 1) continue; double r = wd / 2.0; int hd = Q > 2 ? 0 : 6, up = Rise(hd, r, (wd & 1) == 0 ? 0.5 : 0), ro = Q < 3 ? (int)(high * 0.28) : 0, top = high - ro - V(4, 2, 1, 0); big = Max(big, wd); var o = new Win { r = r, head = hd, h = Max(2, top - up), back = V(3, 1, 1, 1), glass = 1, G = G, B = Sash, M = T, T = T, T2 = S, S = T, frame = V(1, 0, 0, 0), cols = Q == 0 ? 2 : 1, rows = V(14, 8, 0, 0), step = Q == 0 ? new[] { -1 } : new int[0] }; Put(f, c, y, o, th);
                if (ro > V(9, 5, 3, 9)) { double rr = Min((e1 - e0) * 0.42, ro * 0.46); int cc = i < m - 1 ? 2 * e1 : 0; if (cc > 0) { rr = Max(1, Round(rr)); var q = new Win { r = rr, h = (int)rr, head = 9, all = true, back = V(3, 1, 0, 0), glass = 1, G = G, B = T, M = T, T = T, T2 = S, S = T, mull = 2, step = Q == 0 ? new[] { -1 } : new int[0] }; if (rr > V(5, 3, 9, 9)) { var pic = Rose(rr, 4, V(1.5, 0.9, 0.6, 0.5), q.h); q.inside = (k, yy) => pic(k, yy) == 3 ? 3 : 1; } Put(f, cc, y + high - (int)(2 * rr) - V(4, 2, 1, 0), q, th); } }
                if (Q < 2) for (int s = 0; s < 2; s++) { int xx = s == 0 ? e0 : e1; if (xx == 0 || xx == n) continue; f.Box(xx - V(3, 2, 0, 0), y + top - up - V(4, 2, 0, 0), -V(1, 1, 0, 0), xx + V(3, 2, 0, 0), y + top - up, th, T); f.Box(xx - V(3, 2, 0, 0), y, -V(1, 1, 0, 0), xx + V(3, 2, 0, 0), y + V(3, 2, 0, 0), th, T); }
            }
            int k0 = V(3, 2, 1, 1); w.Box(x0 - k0, y, -V(2, 1, 1, 0), x0, y + high + k0, 1, T); w.Box(x1, y, -V(2, 1, 1, 0), x1 + k0, y + high + k0, 1, T); w.Box(x0 - k0, y + high, -V(2, 1, 1, 0), x1 + k0, y + high + k0, 1, T);
        }
        /// <summary>The back: plain windows and a door to the yard.</summary>
        void Rear(House h)
        {
            Use(h); var w = g.At(L, 0, Z, 2); int ns = h.ys.Length - 1, n = Max(1, h.n - (h.n > 3 ? 1 : 0)); for (int i = 0; i < ns; i++) for (int j = 0; j < n; j++) { if (i == 0 && j == n / 2) continue; double hi = (h.ys[i + 1] - h.ys[i]) / (double)U; var r = new Row { head = h.win == 5 || h.win == 7 ? 1 : RowOf(h, i).head > 2 ? 1 : RowOf(h, i).head, wide = 0.95, high = Min(1.7, hi - 1.5), rows = 2, frame = 1 }; int y = Max(h.ys[i] + B(0.8), yp + V(8, 4, 1, 1)); Window(w, Mid(L, n, j), y, Edge(L, n, j + 1) - Edge(L, n, j), r, t); }
            Fit(Mid(L, n, n / 2), L / n, 1, out int c, out int dn); w.Box((c - dn) / 2, fl, -V(9, 5, 2, 1), (c + dn) / 2, yp + V(4, 2, 1, 1), 0, 0); Door(w, c, fl, dn, Min(B(2), h.ys[1] - fl - V(12, 6, 2, 1)), 0, 0, t, 1, false); int k = V(4, 4, 2, 2); Steps(w, c, dn + V(8, 4, 1, 1), fl / k, k, V(6, 4, 2, 2), V(4, 3, 1, 1), V(8, 4, 1, 1), F);
        }
        /// <summary>Free walls at the ends of the row have a few windows.</summary>
        void Ends(House h)
        {
            for (int s = 1; s < 4; s += 2) { if (s == 1 && h.left || s == 3 && h.right) continue; Use(h); var w = Face(g, 0, 0, L, Z, s); int ns = h.ys.Length - 1, k = Max(2, (int)Round(Z / (U * 2.3))); bool all = kind == 13 || kind == 12 || kind == 7; for (int i = all ? 0 : 1; i < ns; i++) for (int j = 0; j < k; j++) { if (!all && (j & 1) == 1 && k > 2) continue; int c = Mid(Z, k, j); if (h.ground == 3 && i == 0) { int z = s == 1 ? Z - c / 2 : c / 2; if (z < inner + B(1)) continue; } if (h.oriel > 3 && s == 3 && i > 0 && c / 2 < B(2)) continue; var r = RowOf(h, i).With(q => { q.wide = Min(q.wide, 1.1); if (q.lights > 2) q.lights = 2; if (!all) { q.hood = 0; q.high = Min(q.high, 1.8); } }); int y = Max(h.ys[i] + B(r.sill), yp + V(8, 4, 1, 1)); Window(w, c, y, Edge(Z, k, j + 1) - Edge(Z, k, j), r.With(q => q.high = Min(q.high, (h.ys[i + 1] - V(10, 5, 1, 1) - y) / (double)U)), t); } if (h.pier == 6) Quoins(w, Z, yp + V(1, 1, 0, 0), hn - (h.corn > 0 ? V(6, 3, 1, 1) : 0), V(8, 4, 2, 1), V(11, 6, 2, 1), V(6, 3, 1, 1), V(2, 1, 0, 0), T); }
        }
        // ---- gables and roofs ----
        static void Disc(Pen w, double cx, double cy, double r, int z0, int z1, byte c) { for (int x = (int)(cx - r) - 1; x <= cx + r; x++) for (int y = (int)(cy - r) - 1; y <= cy + r; y++) if (Sq(x + 0.5 - cx) + Sq(y + 0.5 - cy) <= r * r) w.Box(x, y, z0, x + 1, y + 1, z1, c); }
        /// <summary>The end of a volute: a disc with a spiral cut into it.</summary>
        void Curl(Pen w, double cx, double cy, double r, int hand) { if (Q > 1 || r < 2) return; int o = V(2, 1, 0, 0); Disc(w, cx, cy, r, -o, gt, T); if (r < 3) return; for (int x = (int)(cx - r) - 1; x <= cx + r; x++) for (int y = (int)(cy - r) - 1; y <= cy + r; y++) { double u = (x + 0.5 - cx) * hand, v = y + 0.5 - cy, d = Sqrt(u * u + v * v); if (d > r - 1 || d < 1.2) continue; double s = (d - Atan2(v, u) / (2 * PI) * V(3.2, 2.4, 0, 0)) / V(3.2, 2.4, 0, 0); if (s - Floor(s) < 0.36) w.Box(x, y, -o, x + 1, y + 1, -o + 1, 0); } }
        /// <summary>What stands on a gable. cx2, cz2: twice its middle; kd: 2 ball, 3 obelisk, 4 vase, 5 statue, 6 weathercock.</summary>
        void Figure(Pen w, int cx2, int cz2, int y, int kd, double big = 1)
        {
            if (kd < 2) return; int p = (cx2 & 1) == 0 ? 2 : 1, x0 = (cx2 - p) / 2, pz = (cz2 & 1) == 0 ? 2 : 1, z0 = (cz2 - pz) / 2; if (Q > 1) { int hh = kd == 2 ? 1 : V(0, 0, kd == 3 ? 4 : 3, 2); w.Box(x0, y, z0, x0 + p, y + hh, z0 + pz, T); return; }
            void Sq4(double r, int a0, int b0, byte c) { int e = Max(1, (int)Round(2 * r)); if (((e ^ cx2) & 1) == 1) e++; int f = Max(1, (int)Round(2 * r)); if (((f ^ cz2) & 1) == 1) f++; w.Box((cx2 - e) / 2, y + a0, (cz2 - f) / 2, (cx2 + e) / 2, y + b0, (cz2 + f) / 2, c); } double k = V(1, 0.5, 0, 0) * big; int I(double v) => (int)Round(v * k);
            void Round0(double r, int a0, int b0, byte c) => Drum(w, cx2 / 2.0, cz2 / 2.0, y + a0, y + Max(b0, a0 + 1), Max(p / 2.0, r * k), 0, 0, c); Sq4(4 * k, 0, I(3), T); switch (kd)
            {
                case 3: { Round0(2.5, I(3), I(5), T); int h = I(26); for (int i = 0; i < h; i++) Sq4(Max(0.5, 3.6 * k * (1 - i / (double)h)), I(5) + i, I(5) + i + 1, T); break; }
                case 4: { double[] q = { 2.4, 1.5, 2.6, 4, 4.8, 4.4, 3.2, 3.6, 4.6, 2.4, 1 }; for (int i = 0; i < q.Length; i++) Round0(q[i], I(3 + i * 1.7), I(3 + (i + 1) * 1.7), T); break; }
                case 5: Saint(w, cx2, y + I(3), cz2 / 2, (int)(V(30, 15, 0, 0) * big), kind == 3 || kind == 7 ? D : T); break;
                case 6: { int was = sign; sign = 1; Round0(2, I(3), I(5), B0); w.Box(x0, y + I(4), z0, x0 + p, y + I(18), z0 + pz, B0); byte b = B0; B0 = Mat(g, "Gold"); Sign(w, cx2, cz2, y + I(17), big); B0 = b; sign = was; break; }
                default: { Round0(1.6, I(3), I(4), T); double r = 3.4 * k; int n = (int)Round(2 * r); for (int i = 0; i < n; i++) { double v = i + 0.5 - r; Drum(w, cx2 / 2.0, cz2 / 2.0, y + I(4) + i, y + I(4) + i + 1, Max(p / 2.0, Sqrt(Max(0, r * r - v * v))), 0, 0, T); } break; }
            }
        }
        /// <summary>The ridge runs along the street.</summary>
        bool Side0(House h) => h.top > 10 || h.top == 10 && kind != 0;
        int Eaves(House h) => h.top < 13 ? 0 : h.corn > 2 ? V(10, 5, 2, 1) : V(8, 4, 1, 1);
        int Front0(House h) => h.top == 13 || h.top == 14 ? -Eaves(h) : gt;
        int RoofAt(House h, int x, int z) => Side0(h) ? h.rows(Max(0, Min(z - Front0(h), Z - 1 + Eaves(h) - z))) : h.rows(Min(x, h.L - 1 - x));
        int Ridge(House h) => Side0(h) ? h.rows((Z + Eaves(h) - Front0(h)) / 2 - 1) : h.rows(h.L / 2 - 1);
        void Tops0(House h)
        {
            Use(h); if (h.top == 8) Pillars(h); else if (h.top < 10) Gable0(h); else if (Side0(h)) { if (h.top < 13) Parapet0(h); SideRoof(h); } else { Parapet0(h); int up = V(6, 3, 2, 1); Roof(g, 0, gt, L, Z - gt / 2, hn, false, rows, up, R, 1, 1.1, 0); Straight(g.At(L, 0, Z, 2), L, true); } Meet(h);
        }
        /// <summary>A plain gable at the back.</summary>
        void Straight(Pen w, int len, bool window)
        {
            var top = new int[len]; bool step = kind == 1 || kind == 2 || kind == 15; int rise = rows(len / 2 - 1); if (step) top = Gable(1, len, rise + V(6, 3, 1, 1), Steps0(len)); for (int x = 0; x < len; x++) top[x] = Max(top[x], rows(Min(x, len - 1 - x)) + V(5, 3, 1, 1)); Raise(w, top, hn, 0, gt, S, T, V(4, 2, 1, 1), V(1, 1, 0, 0), step); if (window && rise > B(2)) Window(w, len, hn + V(12, 6, 3, 1), len / 2, new Row { head = 1, wide = 0.9, high = 1.2, rows = 1, sill = 0 }, gt);
        }
        int Steps0(int len) => Clamp((int)Round(len / (2.0 * V(8, 4, 2, 2))), 3, 11);
        /// <summary>The side walls go up to the underside of the roof.</summary>
        void Meet(House h)
        {
            void Up(int x0, int z0, int x1, int z1) { for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) { if (g.Get(x, hn - 1, z) == 0) continue; int y = hn, lid = hn + RoofAt(h, x, z) + 1; while (y < lid && g.Get(x, y, z) == 0) y++; if (y < lid && y > hn) g.Box(x, hn, z, x + 1, y, z + 1, S); } } if (Side0(h)) { Up(0, 0, L, t); Up(0, Z - t, L, Z); } else { Up(0, gt, t, Z - gt); Up(L - t, gt, L, Z - gt); }
        }
        /// <summary>A gable to the street: outline, stone edge, ornament, openings; behind it the roof, bevelled where the gable is lower.</summary>
        void Gable0(House h)
        {
            var w = g; int len = L, cope = V(5, 3, 1, 1), o = V(2, 1, 0, 0), rise = rows(len / 2 - 1) + V(5, 3, 1, 1), c = len / 2; int[] top; int nh = 0, sh = V(12, 6, 3, 2); switch (h.top)
            {
                case 1: top = Gable(1, len, rise + V(4, 2, 1, 1), Steps0(len)); break; case 2: top = Gable(2, len, rise, 0); break; case 4: top = Gable(4, len, (int)(rise * 1.04), 0); break; case 5: top = Gable(5, len, (int)(rise * 1.02), 0); break; case 7: top = Gable(8, len, rise, Max(3, Steps0(len) * 2 / 3)); break; case 9: Tiers(h); return;
                case 3: case 6: { nh = Max(V(16, 8, 4, 2), (int)(len * (h.top == 3 ? 0.21 : 0.29))); int x0 = V(10, 5, 2, 1); top = new int[len]; for (int x = 0; x < len; x++) { int e = Min(x, len - 1 - x); double k = Clamp((e - x0) / (double)Max(1, c - nh - x0), 0, 1); top[x] = e >= c - nh ? rise + V(6, 3, 1, 1) : e < x0 ? sh : sh + (int)((rise * (h.top == 3 ? 0.72 : 0.6) - sh) * (1 - Sqrt(Max(0, 1 - k * k)) + 0.12 * Sin(PI * k))); } break; }
                default: top = new int[len]; for (int x = 0; x < len; x++) top[x] = rows(Min(x, len - 1 - x)) + V(6, 3, 1, 1); break;
            }
            int hip = len; for (int x = 0; x < len; x++) { top[x] = Max(top[x], rows(0) + V(2, 1, 1, 0)); int e = Min(x, len - 1 - x); while (hip > 0 && rows(Min(e, hip)) > top[x] - V(1, 1, 0, 0)) hip--; } if (hip < 1) hip = 1; Roof(g, 0, gt / 2, len, Z - gt / 2, hn, false, rows, V(6, 3, 2, 1), R, hip < c ? 1 : 0, 2.2, hip); Straight(g.At(len, 0, Z, 2), len, true); Raise(w, top, hn, 0, gt, S, T, cope, o, h.top == 1); int peak = hn + top[c], from = V(10, 5, 2, 1);
            if (nh > 0)
            {
                // the white pieces beside the neck, its pilasters and pediment
                for (int x = 0; x < len; x++) { int e = Min(x, len - 1 - x); if (e < c - nh && top[x] > sh) w.Box(x, hn + sh, -V(1, 1, 0, 0), x + 1, hn + top[x], gt, T); } double cr = V(7, 4, 0, 0); if (Q < 2) for (int s = 0; s < 2; s++) { int hand = s == 0 ? 1 : -1; double cx = s == 0 ? V(10, 5, 0, 0) + cr : len - V(10, 5, 0, 0) - cr; Curl(w, cx, hn + sh + cr, cr, hand); double r2 = V(5, 3, 0, 0), c2 = s == 0 ? c - nh - r2 : c + nh + (len & 1) + r2; Curl(w, c2, hn + (int)(rise * (h.top == 3 ? 0.72 : 0.6)) - r2 * 0.6, r2, -hand); }
                w.Box(0, hn + sh - V(4, 2, 1, 1), -V(3, 2, 1, 0), len, hn + sh, 0, T); int a0 = c - nh, b0 = len - a0, pw = V(6, 3, 1, 1), yt = hn + rise + V(6, 3, 1, 1); if (Q < 3) for (int s = 0; s < 2; s++) { int x = s == 0 ? a0 : b0 - pw; w.Box(x, hn + sh, -V(3, 2, 1, 0), x + pw, yt, 0, T); if (Q < 2) { w.Box(x - 1, hn + sh, -V(4, 3, 0, 0), x + pw + 1, hn + sh + V(4, 2, 0, 0), 0, T); w.Box(x - 1, yt - V(5, 3, 0, 0), -V(4, 3, 0, 0), x + pw + 1, yt, 0, T); } }
                int e0 = V(4, 2, 1, 1), yp0 = yt + V(4, 2, 1, 1); w.Box(a0 - e0, yt, -V(5, 3, 1, 1), b0 + e0, yp0, gt + V(1, 1, 0, 0), T); int hp = Max(V(7, 4, 2, 1), (int)((b0 - a0) * (h.top == 3 ? 0.3 : 0.27))); if (h.top == 3 && (h.i & 1) == 0) Arched(w, a0 - e0, b0 + e0, yp0, hp); else Triangle(w, a0 - e0, b0 + e0, yp0, -V(5, 3, 1, 1), gt, hp, Q < 2 && b0 - a0 > V(40, 20, 0, 0)); peak = yp0 + hp; int cc = V(10, 5, 2, 1); if (h.fig > 1 && h.fig != 6) for (int s = 0; s < 2; s++) Figure(w, s == 0 ? cc : 2 * len - cc, gt, hn + sh, h.fig, 0.8); var inside = new int[len]; for (int x = 0; x < len; x++) inside[x] = x >= a0 + pw && x < b0 - pw ? rise : 0; Openings(h, w, inside, sh + V(8, 4, 1, 1)); 
            }
            else
            {
                if (h.top == 4 || h.top == 5) { int yb = (int)(rise * (h.top == 4 ? 0.7 : 0.4)), x = 0; while (x < c && top[x] < yb) x++; if (Q < 3) w.Box(x, hn + yb - V(4, 2, 1, 1), -V(3, 2, 1, 0), len - x, hn + yb, 0, T); if (Q < 2) for (int s = 0; s < 2; s++) Curl(w, s == 0 ? V(8, 4, 0, 0) : len - V(8, 4, 0, 0), hn + V(7, 4, 0, 0), V(6, 3.4, 0, 0), s == 0 ? 1 : -1); }
                if (h.top == 2) { int x = 0; while (x < c && top[x] < rise * 1.05) x++; w.Box(x - V(3, 2, 1, 1), peak, -V(3, 2, 0, 0), len - x + V(3, 2, 1, 1), peak + V(4, 2, 1, 1), gt + V(1, 1, 0, 0), T); peak += V(4, 2, 1, 1); for (int s = 0; s < 2 && Q < 2; s++) { int xx = s == 0 ? 0 : len - V(14, 7, 0, 0); w.Box(xx, hn + top[0], -V(2, 1, 0, 0), xx + V(14, 7, 0, 0), hn + top[0] + V(4, 2, 0, 0), gt, T); } } Openings(h, w, top, from);
            }
            Figure(w, len, gt, peak, h.top == 1 && h.fig == 1 && (h.i & 1) == 0 ? 6 : h.fig);
        }
        /// <summary>A flat round pediment.</summary>
        void Arched(Pen w, int x0, int x1, int y, int rise) { double half = (x1 - x0) / 2.0; int rim = V(4, 2, 1, 1); for (int x = x0; x < x1; x++) { double d = Abs(x + 0.5 - (x0 + x1) / 2.0) / half; int hh = Max(1, (int)Round(rise * Sqrt(Max(0, 1 - d * d)))), lo = Max(0, hh - rim); if (lo > 0) w.Box(x, y, -V(2, 1, 0, 0), x + 1, y + lo, gt, S); w.Box(x, y + lo, -V(5, 3, 1, 1), x + 1, y + hh, gt, T); } if (Q == 0) for (int i = -4; i < 5; i++) { double an = i * PI / 10; for (int r = 2; r < rise - 5; r++) w.Set((int)Floor((x0 + x1) / 2.0 + Sin(an) * r * 1.7), y + (int)(Cos(an) * r), -3, T); } }
        /// <summary>Windows, the doors of the hoist and a round light, as wide as the gable is at their height.</summary>
        void Openings(House h, Pen w, int[] top, int from)
        {
            if (h.ob >= 0 && h.last == h.ys.Length - 1) from += V(13, 7, 3, 2); int len = top.Length, peak = top[len / 2], every = Max(B(2.5), 5), y = from, over0 = 0; bool load = h.hoist, any = false; for (int r = 0; r < 4; r++)
            {
                int high = Min((int)(every * 0.6), peak - y - V(12, 6, 2, 1)); if (high < V(16, 8, 3, 2)) break; int need = y + high + V(6, 3, 1, 1), x = 0; while (x < len / 2 && top[x] < need) x++; int free = len - 2 * x - V(6, 3, 1, 1); if (free < V(16, 8, 3, 2)) break; int step = Max(V(18, 9, 5, 3), (int)(len / (double)h.n)), m = Max(1, free / step); if (load || ((m ^ h.n) & 1) == 1) { if ((m & 1) == 0) m--; } if (m < 1) m = 1; var k = RowOf(h, h.ys.Length - 2).With(q => { q.hood = 0; q.high = high / (double)U; q.wide = Min(q.wide, Min(1.1, free / (double)U * 0.8)); q.lights = Min(q.lights, q.wide > 0.9 ? 2 : 1); q.rows = 1; q.shut = false; });
                for (int j = 0; j < m; j++) { int c = len + (2 * j - m + 1) * step; if (load && 2 * j == m - 1) { int dw = Min(free, V(18, 9, 4, 2)); LoadDoor(w, c, hn + y, dw, high); } else Window(w, c, hn + y, Min(step, free), k, gt); } any = true; y += every; over0 = y - every + high;
            }
            if (load && any && Q < 3) Beam1(w, len, hn + Min(over0 + V(9, 5, 2, 1), peak - V(6, 3, 1, 1))); if (!any && peak - from > V(26, 13, 6, 3)) over0 = from - V(6, 3, 1, 1); double ro = Min(V(9, 5, 2, 1), (peak - over0) / 2.0 - V(9, 5, 2, 1)); int cy = hn + over0 + (load ? V(16, 8, 3, 2) : V(8, 4, 1, 1)) + (int)Ceiling(ro); if (ro < V(4, 2.5, 1.5, 9)) return; int xx = 0; while (xx < len / 2 && top[xx] < cy - hn + ro + V(6, 3, 1, 1)) xx++; if (len / 2 - xx < ro + V(5, 3, 1, 1)) return; Eye(w, len, cy, ro);
        }
        /// <summary>A round window; cx2: twice its middle.</summary>
        void Eye(Pen w, int cx2, int cy, double r)
        {
            r = (cx2 & 1) == 0 ? Max(1, Round(r)) : Floor(r) + 0.5; var c = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(5, 3, 1, 1), glass = 1, G = G, B = Sash, M = Sash, T = T, T2 = S, S = T, step = Q == 0 ? new[] { -1, -1, -2 } : Q == 1 ? new[] { -1, -1 } : new int[0] }; if (Q < 3 && r > 2) c.inside = (q, yy) => { double v = yy + 0.5 - c.h; return Abs(q) < V(1.1, 0.6, 0.6, 0) || Abs(v) < V(1.1, 0.6, 0.6, 0) ? 2 : 1; }; Put(w, cx2, cy - (int)Round(r), c, gt);
        }
        /// <summary>Double doors of boards in an upper storey with a beam as a sill.</summary>
        void LoadDoor(Pen w, int cx2, int y, int wide, int high) { if (((wide ^ cx2) & 1) == 1) wide--; if (wide < 1) wide += 2; w.Box((cx2 - wide) / 2 - V(4, 2, 1, 1), y - V(4, 2, 1, 1), -V(4, 2, 1, 1), (cx2 + wide) / 2 + V(4, 2, 1, 1), y, 1, W2); byte was = W; W = C; Door(w, cx2, y, wide, high, 1, 0, gt, 4, false); W = was; }
        /// <summary>The beam of the hoist with its wheel, rope and hook.</summary>
        void Beam1(Pen w, int cx2, int y) { int bt = V(4, 2, 1, 1); if (((bt ^ cx2) & 1) == 1) bt++; int x = (cx2 - bt) / 2, z = -V(18, 9, 4, 2); w.Box(x, y, z, x + bt, y + V(5, 3, 1, 1), gt, W2); if (Q > 1) { w.Box(x, y - 2, z, x + bt, y, z + 1, B0); return; } int zz = z + V(4, 2, 0, 0), rt = (cx2 & 1) == 0 ? 2 : 1, rx = (cx2 - rt) / 2; w.Box(x - 1, y - V(4, 2, 0, 0), zz - V(2, 1, 0, 0), x + bt + 1, y, zz + V(2, 1, 0, 0), B0); w.Box(rx, y - V(16, 8, 0, 0), zz, rx + rt, y, zz + 1, Mat(g, "TanBrick")); w.Box(rx, y - V(20, 10, 0, 0), zz, rx + rt, y - V(15, 8, 0, 0), zz + 1, B0); w.Box(rx, y - V(20, 10, 0, 0), zz - V(2, 1, 0, 0), rx + rt, y - V(19, 9, 0, 0), zz + 1, B0); if (Q == 0) w.Box(rx, y - 20, zz - 3, rx + rt, y - 17, zz - 2, B0); }
        /// <summary>A gable in storeys, each narrower, with scrolls at both sides, small pilasters, cornices and figures.</summary>
        void Tiers(House h)
        {
            var w = g; int len = L, c = len / 2, rise = rows(c - 1) + V(4, 2, 1, 1), m = Clamp((int)Round(rise / (double)B(2.7)), 2, 4), co = V(4, 2, 1, 1), fw = V(10, 5, 2, 1); int E(int yy) { int e = 0; while (e < c && rows(e) + 1 < yy) e++; return e; } var top = new int[len]; var ya = new int[m + 1]; var xa = new int[m]; for (int i = 0; i <= m; i++) ya[i] = (int)Round(rise * (1 - Pow(1 - i / (double)m, 1.12))); int was = 0; for (int i = 0; i < m; i++)
            {
                int least = V(13, 7, 3, 2), x1 = Min(c - least, was + fw + (int)((E(ya[i + 1]) - was - fw) * (i == m - 1 ? 0.7 : 0.62))); x1 = Max(x1, Min(c - least, was + V(8, 4, 1, 1))); xa[i] = x1; int s0 = was + (i == 0 ? 0 : 0); for (int x = was; x < c + 1; x++) { double k = Clamp((x - s0 - fw * 0.6) / Max(1.0, x1 - s0 - fw * 0.6), 0, 1); int v = x >= x1 ? ya[i + 1] : ya[i] + (int)((ya[i + 1] - ya[i]) * (0.06 + 0.86 * (0.5 - 0.5 * Cos(PI * Pow(k, 0.9))))); top[x] = top[len - 1 - x] = Max(top[x], v); } was = x1;
            }
            int hip = len; for (int x = 0; x < len; x++) { top[x] = Max(top[x], rows(0) + V(2, 1, 1, 0)); int e = Min(x, len - 1 - x); while (hip > 1 && rows(Min(e, hip)) > top[x] - V(1, 1, 0, 0)) hip--; } Roof(g, 0, gt / 2, len, Z - gt / 2, hn, false, rows, V(6, 3, 2, 1), R, hip < c ? 1 : 0, 2.2, hip); Straight(g.At(len, 0, Z, 2), len, true); Raise(w, top, hn, 0, gt, S, T, V(4, 2, 1, 1), V(1, 1, 0, 0), false);
            for (int i = 0; i < m; i++)
            {
                int x0 = xa[i], x1 = len - x0, y0 = hn + ya[i], y1 = hn + ya[i + 1], before = i == 0 ? 0 : xa[i - 1], wr = x1 - x0; w.Box(x0, y0, 0, x1, y1, gt, S); double cr = Min(V(8, 4, 0, 0), (x0 - before) * 0.3); if (Q < 2 && cr >= 2) for (int s = 0; s < 2; s++) { int hand = s == 0 ? 1 : -1; double cx = before + fw * 0.7 + cr; Curl(w, s == 0 ? cx : len - cx, y0 + cr, cr, hand); double r2 = cr * 0.8, c2 = x0 - r2; Curl(w, s == 0 ? c2 : len - c2, y1 - r2 - V(4, 2, 0, 0), r2, -hand); }
                // the cornice, on it the figures; pilasters and openings between them
                int oc = V(4, 2, 1, 1); w.Box(x0 - oc, y1 - co, -V(3, 2, 1, 1), x1 + oc, y1, gt + V(1, 1, 0, 0), T); if (Q == 0) w.Box(x0 - oc + 2, y1 - co - 2, -2, x1 + oc - 2, y1 - co, 0, T); int high = y1 - co - y0; int cols = Max(1, (int)Round(wr / (len / (double)h.n) * 0.95)); if (((cols ^ h.n) & 1) == 1 && cols > 1) cols--; int pw = V(6, 3, 1, 1); if (Q < 3) for (int e = 0; e <= cols; e++) { int x = Clamp(x0 + Edge(wr, cols, e) - pw / 2, x0, x1 - pw); w.Box(x, y0, -V(3, 2, 1, 0), x + pw, y1 - co, 0, T); if (Q < 2) { w.Box(x - 1, y0, -V(4, 3, 0, 0), x + pw + 1, y0 + V(4, 2, 0, 0), 0, T); w.Box(x - 1, y1 - co - V(4, 2, 0, 0), -V(4, 3, 0, 0), x + pw + 1, y1 - co, 0, T); } }
                int wy = y0 + V(8, 4, 1, 1), wh = high - V(14, 7, 2, 1), gap = wr / cols - V(6, 3, 1, 0); if (wh < V(12, 6, 3, 2)) continue; bool clockHere = kind == 7 && i == 1 && Q < 3; for (int j = 0; j < cols; j++) { int cc = 2 * x0 + Mid(wr, cols, j); bool mid = 2 * j == cols - 1; if (clockHere && mid) { Dial(w, cc, 2 * wy + wh, Min(gap, wh) / 2.0, faceD, D, faceM, V(2, 1, 1, 1)); continue; } if (kind == 7 && !mid && Q < 3 && (i & 1) == 0) { Niche(w, cc, wy, Min(0.8, gap * 0.8 / U), wh, D == Mat(g, "Gold") ? S : D, V(5, 3, 1, 1)); Saint(w, cc, wy, V(5, 3, 1, 1), wh * 3 / 4, D); continue; } if (h.hoist && mid && i == 0) { LoadDoor(w, cc, wy, Min(gap, V(18, 9, 4, 2)), wh); Beam1(w, cc, Min(y1 - co - V(6, 3, 1, 1), wy + wh + V(8, 4, 1, 1))); continue; } var k = RowOf(h, h.ys.Length - 2).With(q => { q.hood = 0; q.frame = Min(q.frame, 1); q.high = wh / (double)U; q.wide = Min(q.wide, 1); q.lights = Min(2, q.lights); q.rows = 1; q.shut = false; }); Window(w, cc, wy, gap, k, gt); }
            }
            for (int i = 0; i < m; i++) { int at = i == 0 ? 0 : xa[i - 1], y = i == 0 ? hn : hn + ya[i]; if (h.fig < 2 || h.fig == 6) break; int cx = 2 * at + fw + (i == 0 ? V(2, 1, 0, 0) : 0); if (i == 0) for (int s = 0; s < 2; s++) { int bx = s == 0 ? 0 : len - fw - V(2, 1, 0, 0); w.Box(bx, hn, -V(2, 1, 0, 0), bx + fw + V(2, 1, 0, 0), hn + top[0] + V(3, 2, 0, 0), gt, T); } y = i == 0 ? hn + top[0] + V(3, 2, 0, 0) : y; for (int s = 0; s < 2; s++) { Figure(w, s == 0 ? cx : 2 * len - cx, gt, y, h.fig, i == 0 ? 0.9 : 0.75); } }
            int xl = xa[m - 1] - V(4, 2, 1, 1), xr = len - xl, yt = hn + ya[m], pr = Max(V(8, 4, 2, 1), (int)((xr - xl) * 0.3)); if ((h.i & 1) == 0 && kind != 7) Arched(w, xl, xr, yt, pr); else Triangle(w, xl, xr, yt, -V(4, 2, 1, 1), gt, pr, Q < 2 && xr - xl > V(36, 18, 0, 0)); Figure(w, len, gt, yt + pr, h.fig < 2 ? 1 : h.fig, 1.1);
        }
        /// <summary>A gable in steps with a pillar on each edge, blind windows and round openings between them.</summary>
        void Pillars(House h)
        {
            var w0 = g; Roof(g, 0, gt / 2, L, Z - gt / 2, hn, false, rows, V(6, 3, 2, 1), R); int m = Max(3, Min(9, h.n * 2 - 1)); if (Q > 2) m = Min(m, 5); int Step1(int i) { int e = i < m / 2 ? Edge(L, m, i + 1) : i > m / 2 ? L - Edge(L, m, i) : L / 2; return rows(Min(e, L / 2 - 1)) + (i == m / 2 ? V(22, 11, 4, 2) : V(14, 7, 3, 1)); }
            for (int s = 0; s < 4; s += 2)
            {
                var w = s == 0 ? g : g.At(L, 0, Z, 2); for (int i = 0; i < m; i++)
                {
                    int e0 = Edge(L, m, i), e1 = Edge(L, m, i + 1), c = e0 + e1, hh = Step1(i); w.Box(e0, hn, 0, e1, hn + hh, gt, S); w.Box(e0, hn + hh, -V(2, 1, 0, 0), e1, hn + hh + V(4, 2, 1, 1), gt + V(1, 1, 0, 0), T); int gap = e1 - e0 - V(8, 4, 1, 1); if (gap < 1) continue; int y = hn + V(8, 4, 1, 1), free = hh - V(14, 7, 2, 1); if (Q < 2) { double ro = Min(gap * 0.4, free * 0.28); if (ro >= V(5, 3, 0, 0)) { Eye2(w, c, hn + hh - V(6, 3, 0, 0) - (int)Ceiling(ro), ro); free -= (int)(2 * ro) + V(6, 3, 0, 0); } }
                    if (free < V(14, 7, 3, 2)) continue; int cnt = Max(1, (int)Round(free / (double)B(2.3))), one = free / cnt; for (int f = 0; f < cnt; f++) { bool real = s == 0 && Abs(i - m / 2) < 2 && f < 2; Window(w, c, y + f * one, gap + V(6, 3, 1, 1), new Row { head = 3, lights = Q == 0 && gap > 14 ? 2 : 1, pic = 1, wide = gap / (double)U * 0.86, high = (one - V(6, 3, 1, 1)) / (double)U, frame = 0, blind = !real, rows = 1, sill = 0 }, gt); }
                }
                for (int i = 0; i <= m; i++) { int x = Edge(L, m, i), hb = Max(i > 0 ? Step1(i - 1) : 0, i < m ? Step1(i) : 0) + V(14, 7, 3, 1), wd = V(8, 4, 2, 1), x0 = Clamp(x - wd / 2, 0, L - wd); w.Box(x0, hn - V(4, 2, 0, 0), -V(3, 2, 1, 0), x0 + wd, hn + hb, gt, S); for (int yy = hn + V(10, 5, 3, 0); yy < hn + hb && Q < 3; yy += V(20, 10, 6, 0)) w.Box(x0 - V(1, 1, 0, 0), yy, -V(4, 3, 1, 1), x0 + wd + V(1, 1, 0, 0), yy + V(3, 2, 1, 1), 0, T); if (Q > 2) { w.Box(x0, hn + hb, gt / 2, x0 + wd, hn + hb + 1, gt / 2 + 1, T); continue; } Pinnacle(w, 2 * x0 + wd, gt, hn + hb, wd / 2, V(5, 3, 1, 0), V(14, 7, 3, 2), S, T); }
                if (s == 0 && h.fig > 1) Figure(w, L, gt, hn + Step1(m / 2) + V(4, 2, 1, 1), h.fig);
            }
        }
        /// <summary>A round opening with leaves of stone.</summary>
        void Eye2(Pen w, int cx2, int cy, double r)
        {
            r = Max(1.5, (cx2 & 1) == 0 ? Round(r) : Round(r - 0.5) + 0.5); var o = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(4, 2, 1, 1), glass = 1, G = Back, B = T, M = T, T = T, T2 = S, S = T, step = Q == 0 ? new[] { -1 } : new int[0], mull = 2 }; if (r > V(6, 4, 3, 3)) { var pic = Rose(r, 6, V(1.4, 0.9, 0.6, 0.5), o.h); o.inside = (q, yy) => pic(q, yy) == 3 ? 3 : 1; } else o.inside = (q, yy) => 1; Put(w, cx2, cy - (int)Round(r), o, o.back + 1);
        }
        /// <summary>The front goes on above the eaves: a cornice, an attic with a crest or battlements.</summary>
        void Parapet0(House h)
        {
            bool all = h.top > 10; int up = h.top == 10 ? B(kind == 10 ? 0.7 : 1.25) : h.top == 11 ? B(1.3) : B(0.45), m = B(3), o = V(2, 1, 0, 0); var p = new Plan(-m, -m, L + m, Z + m).Rect(h.left ? -m : 0, 0, h.right ? L + m : L, Z + m).Hide((x, z) => h.left && x < 0 || h.right && x >= L || z >= (all ? Z : gt + V(6, 3, 1, 1))); g.Box(0, hn, 0, L, hn + up, gt, S); if (all) { if (!h.left) g.Box(0, hn, 0, gt, hn + up, Z, S); if (!h.right) g.Box(L - gt, hn, 0, L, hn + up, Z, S); }
            for (int s = 0; s < 4; s++) { if (s == 2 || s > 0 && !all || s == 1 && h.left || s == 3 && h.right) continue; var w = Face(g, 0, 0, L, Z, s); int len = s == 0 ? L : Z; if (h.top == 10 && up > B(1)) { int k = h.n; for (int j = 0; j < k; j++) Window(w, Mid(len, k, j), hn + V(4, 2, 1, 0), Edge(len, k, j + 1) - Edge(len, k, j), new Row { head = 0, wide = 0.8, high = 0.6, rows = 0, frame = 1, sill = 0 }, gt); } if (h.top == 11) { int k = Max(2, (int)Round(len / (U * 0.85))); for (int j = 0; j < k; j++) Niche(w, Mid(len, k, j), hn + V(4, 2, 1, 0), 0.45, up - V(12, 6, 2, 1), Back, V(3, 2, 1, 1)); if (Q < 2) for (int j = 0; j <= k; j++) { int x = Clamp(Edge(len, k, j) - V(2, 1, 0, 0), 0, len - V(4, 2, 0, 0)); w.Box(x, hn, -V(2, 1, 0, 0), x + V(4, 2, 0, 0), hn + up, 0, T); } } }
            int y1 = hn + up; Course(p, y1, h.top == 10 ? kind == 10 ? 1 : 2 : h.top == 11 ? 1 : 3, T); g.Box(0, y1, 0, L, y1 + V(3, 2, 1, 1), gt + V(1, 1, 0, 0), T); if (all) { if (!h.left) g.Box(0, y1, 0, gt + V(1, 1, 0, 0), y1 + V(3, 2, 1, 1), Z, T); if (!h.right) g.Box(L - gt - V(1, 1, 0, 0), y1, 0, L, y1 + V(3, 2, 1, 1), Z, T); } y1 += V(3, 2, 1, 1); for (int s = 0; s < 4; s++) { if (s == 2 || s > 0 && !all || s == 1 && h.left || s == 3 && h.right) continue; var w = Face(g, 0, 0, L, Z, s); int len = s == 0 ? L : Z; if (h.top == 11) Crest0(h, w, len, y1); else if (h.top == 12) Merlons0(h, w, len, y1); else if (h.fig > 1 && kind != 0) for (int e = 0; e <= h.n; e++) Figure(w, Clamp(2 * Edge(len, h.n, e), V(10, 5, 2, 1), 2 * len - V(10, 5, 2, 1)), gt, y1, h.fig, 0.9); else if (kind == 0) { Arched(w, L / 2 - B(0.8), (L + 1) / 2 + B(0.8), y1, V(9, 5, 2, 1)); } }
        }
        /// <summary>A crest of small curved gables with a figure between every two.</summary>
        void Crest0(House h, Pen w, int len, int y)
        {
            int k = Max(2, (int)Round(len / (U * 1.55))), high = B(0.95), pw = V(8, 4, 2, 1); for (int j = 0; j < k; j++) { int e0 = Edge(len, k, j) + (j == 0 ? pw : pw / 2), e1 = Edge(len, k, j + 1) - (j == k - 1 ? pw : (pw + 1) / 2), one = e1 - e0; if (one < 3) continue; var top = Gable((j + h.i & 1) == 0 ? 5 : 6, one, high, 3); var q = w.At(e0, 0, 0); Raise(q, top, y, 0, gt, S, T, V(3, 2, 1, 1), V(1, 1, 0, 0), false); if (Q < 2) { Figure(q, one, gt, y + top[one / 2], 2, 0.7); double mr = V(5, 2.5, 0, 0) + (one & 1) * (Q == 0 ? 0.5 : 0) - (Q == 1 && (one & 1) == 0 ? 0.5 : 0), my = y + V(11, 6, 0, 0) + (Q == 1 && (one & 1) == 1 ? 0.5 : 0); if (one > V(18, 9, 0, 0)) { Disc(q, one / 2.0, my, mr, 0, V(2, 1, 0, 0), D); Disc(q, one / 2.0, my, mr * 0.45, 0, V(2, 1, 0, 0), T); } } }
            for (int j = 0; j <= k; j++) { int x = Clamp(Edge(len, k, j) - pw / 2, 0, len - pw); w.Box(x, y, 0, x + pw, y + V(8, 4, 2, 1), gt, T); Figure(w, 2 * x + pw, gt, y + V(8, 4, 2, 1), h.fig < 2 || h.fig == 6 ? 3 : h.fig, 0.8); }
        }
        /// <summary>Pointed battlements, some of them taller.</summary>
        void Merlons0(House h, Pen w, int len, int y)
        {
            int one = V(12, 6, 3, 1), gap = V(8, 4, 2, 1), k = Max(2, (len + gap) / (one + gap)); for (int i = 0; i < k; i++) { int x = Spread(k, len, one, i), high = V(12, 6, 3, 1) + ((i & 1) == 0 ? V(6, 3, 1, 1) : 0); w.Box(x, y, V(2, 1, 0, 0), x + one, y + high, gt - V(2, 1, 0, 0), S); for (int j = 0; j < one; j++) { int e = Min(j, one - 1 - j); w.Box(x + j, y + high, V(2, 1, 0, 0), x + j + 1, y + high + (Q < 2 ? e + 1 : 1), gt - V(2, 1, 0, 0), T); } if (Q == 0 && h.fig > 1) Ballat2(w.At(x, 0, 0), one, gt, y + high + one / 2); }
        }
        /// <summary>The roof falls to the street and to the yard; party walls stand above it.</summary>
        void SideRoof(House h)
        {
            int o = Eaves(h), z0 = Front0(h), th = V(6, 3, 2, 1), wide = Z + o - z0; if (h.top == 11 || h.top == 12) { int hip = (h.left ? 0 : 1) | (h.right ? 0 : 2); Roof(g, h.left ? 0 : gt, z0, h.right ? L : L - gt, Z + o, hn, true, rows, th, R, hip); if (h.left || h.right) { } } else Roof(g, 0, z0, L, Z + o, hn, true, rows, th, R); bool step = kind == 15 || kind == 1 || kind == 2; for (int s = 0; s < 2; s++)
            {
                House q = s == 0 ? h.left ? houses[h.i - 1] : null : h.right ? houses[h.i + 1] : null; if (q == null && (h.top == 11 || h.top == 12)) continue; int thin = V(4, 2, 1, 1), xx = s == 0 ? 0 : L - thin; for (int z = 0; z < Z; z++) { int e = Min(z - z0, wide - 1 - (z - z0)); if (e >= 0) g.Box(xx, hn, z, xx + thin, hn + Max(1, rows(e) - 1), z + 1, S); }
                bool draw = q == null || !Side0(q) || hn + Ridge(h) > q.hn + Ridge(q) || hn + Ridge(h) == q.hn + Ridge(q) && s == 1; if (!draw || h.top == 11 || h.top == 12) continue; int a0 = Max(0, z0), len = Z - a0; var top = new int[len]; if (step) top = Gable(1, len, Ridge(h) + V(6, 3, 1, 1), Steps0(len)); for (int i = 0; i < len; i++) { int z = a0 + i, e = Max(0, Min(z - z0, wide - 1 - (z - z0))); top[i] = Max(top[i], rows(e) + V(4, 2, 1, 1)); } var w = s == 0 ? g.At(0, 0, Z, 1) : g.At(L, 0, a0, 3); if (s == 0) { Array.Reverse(top); } Raise(w, top, hn, 0, gt, S, T, V(4, 2, 1, 1), q == null ? V(1, 1, 0, 0) : 0, step); int peak = top[len / 2]; if (q == null && peak > B(2.4)) { Window(w, len, hn + V(14, 7, 3, 2), len / 2, new Row { head = win > 5 ? 2 : 3, wide = 0.9, high = 1.4, rows = 1, sill = 0 }, gt); if (peak > B(4.8)) Eye(w, len, hn + B(3.4), V(6, 3, 2, 1)); }
            }
        }
        void Dormers(House h)
        {
            if (h.top < 13 || h.dorm < 2) return; Use(h); int o = Eaves(h), kd = new[] { 0, 0, 0, 1, 2, 3, 4, 6, 7 }[h.dorm], n = h.n; bool one = kind == 9, man = h.top == 14; Func<int, int> lift = e => rows(Min(e, (Z + 2 * o) / 2 - 1)); for (int s = 0; s < 4; s += 2)
            {
                var w = s == 0 ? g : g.At(L, 0, Z, 2); int k = one && s == 0 ? 1 : n > 3 && !man ? n / 2 : n < 3 ? 1 : man ? n : n - 1; double wd = one && s == 0 ? Min(2.6, L / (double)U * 0.5) : Min(1.6, L / (double)U / k * 0.72), hh = one && s == 0 ? 2.2 : man ? 1.7 : 1.2; if (man) wd = Min(1.6, L / (double)U / k * 0.82); for (int j = 0; j < k; j++) { int c = Mid(L, k, j); if (h.oriel > 3 && s == 0 && c / 2 > L - B(2.2)) continue; if (h.oriel > 1 && h.oriel < 4 && s == 0 && h.ob >= 0 && Q > 9) continue; int wide = Max(V(18, 9, 5, 3), B(wd)), from = one && s == 0 ? 0 : man ? V(3, 2, 1, 1) : V(16, 8, 3, 2); if (one && s == 0 && h.corn > 0) { } Dormer(w, c, wide, Max(V(14, 7, 3, 2), B(hh)), from, hn, o, lift, one && s == 0 ? (h.i % 3 == 1 ? 6 : 0) : kd, new Row { head = kd == 3 ? 2 : win > 5 ? 0 : 3, lights = one && s == 0 ? 3 : 1, wide = one && s == 0 ? 1.9 : 0.85, high = hh * 0.86, frame = 0, rows = 1, sill = 0 }, kd == 1 || kd == 2 || kd == 7 ? T : S, R, 1, 1.1); }
            }
        }
        /// <summary>Chimneys: in the party walls, or on the ridge behind a gable; nothing of them hangs down inside.</summary>
        void Smoke(House h)
        {
            if (!h.chim) return; Use(h); byte b = Mat(g, kind == 11 || kind == 12 ? "Limestone" : kind == 10 || kind == 0 ? "BrownBrick" : "RedBrick"), pot = Mat(g, "TileOrange"); int ridge = hn + Ridge(h), up = V(15, 8, 4, 2), tw = V(14, 8, 3, 2); if (Side0(h)) { for (int s = h.left ? 1 : 0; s < 2; s++) { int x0 = s == 0 ? 0 : L - tw, len = B(1.3), z0 = Z / 2 + V(6, 3, 1, 1), top = ridge + up; if (s == 1 && h.right) { var q = houses[h.i + 1]; if (Side0(q)) top = Max(top, q.hn + Ridge(q) + up); } if (kind == 12) { Funnel(x0 + tw / 2.0, z0 + len / 2.0, hn, hn + RoofAt(h, x0, z0) + B(1.2), b); continue; } Stack(g, x0, z0, x0 + tw, z0 + len, hn, top, b, T, pot); if (kind == 10 || kind == 11) Stack(g, x0, z0 - len - V(10, 5, 2, 1), x0 + tw, z0 - V(10, 5, 2, 1), hn, top, b, T, pot); } return; }
            int zc = Z * 2 / 3, hw = V(9, 5, 2, 1), hd = V(9, 5, 2, 1), cx = L / 2; int xa = cx - hw, xb = cx + hw + (L & 1); for (int x = xa; x < xb; x++) for (int z = zc - hd; z < zc + hd; z++) { int lo = ridge; while (lo > hn && g.Get(x, lo, z) == 0) lo--; g.Box(x, lo, z, x + 1, ridge, z + 1, b); } Stack(g, xa, zc - hd, xb, zc + hd, ridge, ridge + up, b, T, Q < 3 ? pot : (byte)0);
        }
        /// <summary>A Venetian chimney: a round shaft that widens to a funnel.</summary>
        void Funnel(double cx, double cz, int y0, int y1, byte c) { cx = Round(cx); cz = Round(cz); double r = V(5, 3, 1, 1); Drum(g, cx, cz, y0, y1, r, 0, 0, c); int h = V(12, 6, 2, 1); for (int i = 0; i < h; i++) Drum(g, cx, cz, y1 + i, y1 + i + 1, r + (i + 1) * V(6.0, 3, 1, 1) / h, 0, 0, i > h * 0.7 ? T : c); if (Q < 2) Drum(g, cx, cz, y1 + h - 2, y1 + h, r + V(3, 1, 0, 0), 0, 0, 0); }
        // ---- the ground floor and what hangs on the front ----
        /// <summary>Whether x grows to the left for one who looks at the wall: then letters are written the other way.</summary>
        static bool Left(Pen w) { w.Where(0, 0, out int ax, out int az); w.Where(1, 0, out int bx, out int bz); w.Where(0, 1, out int cx, out int cz); return (bx - ax) * (cz - az) - (bz - az) * (cx - ax) > 0; }
        /// <summary>A picture of '#' on a wall, k voxels each; cx2: twice its middle, y: its lower edge.</summary>
        void Stamp(Pen w, int cx2, int y, string[] pic, int k, int z0, int z1, byte c) { bool left = Left(w); int n = pic[0].Length, x0 = (cx2 - n * k) / 2; for (int r = 0; r < pic.Length; r++) for (int x = 0; x < n; x++) if (pic[r][left ? n - 1 - x : x] == '#') w.Box(x0 + x * k, y + (pic.Length - 1 - r) * k, z0, x0 + (x + 1) * k, y + (pic.Length - r) * k, z1, c); }
        static readonly string[] Signs0 = { "....#.... ...##.... ..###.#.. .####.##. ....#.#.. ######### .#######. ..#####.. .........", "..###.... ..#.#.... ..###.... ...#..... ...#..... ...#..... ...###... ...#..... ...###...", "......... #...#...# ##.###.## ######### ######### .#######. ......... .#######. .........", "......... ......... #..####.. ##.#####. ######.## ######### ##.#####. #..####.. .........", "....#.... #..###..# .#######. ..#####.. .#######. ..#####.. .#######. #..###..# ....#....", "....#.... ...###... ..#####.. ..#####.. ..#####.. .#######. ######### ....#.... .........", "...###... ...#.#... ...###... ....#.... .#######. ....#.... #...#...# ##..#..## .#######.", "..#####.. .#######. .#######. ######### ######### ######### .#######. .#######. ..#####..", ".......## ##....##. ..##.##.. ....##... ...####.. ..##..##. ###....## #.#....#. ###...... " };
        /// <summary>A stone in the wall with the sign of the house.</summary>
        void Shield(Pen w, int cx2, int y, int what) { if (Q > 1) return; int k = V(2, 1, 0, 0), n = 9 * k + V(6, 4, 0, 0); if (((n ^ cx2) & 1) == 1) n++; int x0 = (cx2 - n) / 2, b = V(2, 1, 0, 0); w.Box(x0 - b, y - b, -V(2, 1, 0, 0), x0 + n + b, y + n + b, 1, T); w.Box(x0, y, -V(2, 1, 0, 0), x0 + n, y + n, 0, 0); w.Box(x0, y, 0, x0 + n, y + n, 1, D == T ? C : D); w.Box(x0 - b - 1, y + n + b, -V(3, 2, 0, 0), x0 + n + b + 1, y + n + b + V(2, 1, 0, 0), 1, T); Stamp(w, cx2 + ((k * 9 ^ cx2) & 1), y + (n - 9 * k) / 2, Signs0[what % Signs0.Length].Trim().Split(' '), k, -V(1, 1, 0, 0), 1, D == Mat(g, "Gold") ? B0 : Mat(g, "Gold")); }
        /// <summary>A board with the sign of a trade on an iron arm.</summary>
        void Hang(Pen w, int x, int y, int what)
        {
            if (Q > 2 || w.Get(x, y, 0) == 0) return; int l = V(17, 9, 3, 0), th = V(2, 1, 1, 0); w.Box(x, y, -l, x + th, y + th, 0, B0); if (Q == 2) { w.Box(x, y - 3, -3, x + 1, y, -1, C); return; } for (int i = 0; i < V(9, 5, 0, 0); i++) w.Box(x, y - 1 - i, -(V(9, 5, 0, 0) - i), x + th, y - i, -(V(9, 5, 0, 0) - i) + V(2, 1, 0, 0), B0); w.Box(x, y - V(4, 2, 0, 0), -V(2, 1, 0, 0), x + th, y + V(5, 3, 0, 0), 0, B0); int n = V(13, 9, 0, 0), z0 = -l, yb = y - n - V(3, 1, 0, 0); w.Box(x, y - V(3, 1, 0, 0), z0 + 1, x + th, y, z0 + 2, B0); w.Box(x, y - V(3, 1, 0, 0), z0 + n - 2, x + th, y, z0 + n - 1, B0); w.Box(x, yb, z0, x + th, yb + n, z0 + n, C); var q = w.At(x, 0, 0, 1); int c2 = -(2 * z0 + n); if (Q == 0) { Stamp(q, c2, yb + 2, Signs0[what % Signs0.Length].Trim().Split(' '), 1, -1, 0, Mat(g, "Gold")); }
        }
        /// <summary>A lantern on a bracket.</summary>
        void Lamp(Pen w, int x, int y) { if (Q > 1) return; bool On(int at) { for (int i = 0; i < V(2, 1, 0, 0); i++) for (int j = -V(4, 2, 0, 0); j < V(4, 2, 0, 0); j++) if (w.Get(at + i, y + j, 0) == 0) return false; return true; } int dx = 0; while (dx < V(12, 7, 0, 0) && !On(x + dx) && !On(x - dx)) dx++; if (!On(x + dx)) dx = -dx; x += dx; if (!On(x)) return; int s = V(6, 3, 0, 0), z = -V(9, 5, 0, 0); w.Box(x, y, z, x + V(2, 1, 0, 0), y + V(2, 1, 0, 0), 0, B0); w.Box(x, y - V(4, 2, 0, 0), -1, x + V(2, 1, 0, 0), y + V(4, 2, 0, 0), 0, B0); int a0 = x + V(1, 0, 0, 0) - s / 2, z0 = z - s / 2; w.Box(a0, y + V(2, 1, 0, 0), z0, a0 + s, y + V(3, 2, 0, 0), z0 + s, B0); w.Box(a0, y + V(3, 2, 0, 0), z0, a0 + s, y + V(10, 5, 0, 0), z0 + s, Mat(g, "YellowGlass")); for (int e = 0; e < 4; e++) { int ax = (e & 1) == 0 ? a0 : a0 + s - 1, az = e < 2 ? z0 : z0 + s - 1; w.Box(ax, y + V(3, 2, 0, 0), az, ax + 1, y + V(10, 5, 0, 0), az + 1, B0); } for (int i = 0; i < V(3, 2, 0, 0); i++) w.Box(a0 - 1 + i, y + V(10, 5, 0, 0) + i, z0 - 1 + i, a0 + s + 1 - i, y + V(11, 6, 0, 0) + i, z0 + s + 1 - i, B0); }
        /// <summary>The year as iron ties between the windows, or in one line.</summary>
        void Year(House h)
        {
            if (Q > 1 || text.Length == 0 || h.ys.Length < 3) return; Use(h); int k = V(2, 1, 0, 0), ns = h.ys.Length - 1, i = ns - 1; bool shop = h.ground == 2; if (shop && kind != 0 && kind != 1) return; if (kind != 0 && kind != 1 && kind != 2 && kind != 4 && kind != 15) return; if (h.top > 9 || h.pier > 1 && h.pier != 7) return; int free = (int)(L / (double)h.n - RowOf(h, i).wide * U) - V(8, 4, 0, 0); if (h.pier == 7) free -= V(12, 6, 0, 0); if (text.Length == h.n + 1 && free >= 5 * k) { for (int e = 0; e <= h.n; e++) { var one = Letters(text.Substring(e, 1)); if (one[0].Length < 5) continue; int c = Clamp(2 * Edge(L, h.n, e), 5 * k + V(6, 3, 0, 0), 2 * L - 5 * k - V(6, 3, 0, 0)); if (Left(g)) { one = Letters(text.Substring(h.n - e, 1)); } if (((c ^ 5 * k) & 1) == 1) c++; Stamp(g, c, h.ys[i] + B(1.1), one, k, -1, 0, B0); } return; }
            var line = Letters(text); int len = line[0].Length; if (len == 0 || len * k > L - V(16, 8, 0, 0)) return; int cx = L; if (((cx ^ len * k) & 1) == 1) cx++; int y = hn - V(6, 3, 0, 0) - 7 * k; if (h.ys[ns] - (h.ys[i] + B(RowOf(h, i).sill) + B(RowOf(h, i).high)) < 7 * k + V(10, 5, 0, 0)) return; Stamp(g, cx, y, line, k, -1, 0, B0);
        }
        /// <summary>A wooden shop front: panels, panes, the door, the board with the sign, sometimes an awning.</summary>
        void Shop(House h)
        {
            var w = g; int side = V(8, 4, 2, 1), x0 = side, x1 = L - side, top = Min(fl + B(3.1), h.ys[1] - V(8, 4, 1, 1)), back = V(4, 2, 0, 0), th = V(5, 3, 1, 1), fa = V(12, 7, 2, 1), lid = top - fa, n = h.n, stall = V(10, 5, 1, 1), pw = V(4, 2, 1, 1); if (lid - fl < B(1.9)) { fa = V(6, 3, 1, 1); lid = top - fa; } w.Box(x0, fl, -V(9, 5, 2, 1), x1, top, t, 0); w.Box(x0, fl, back, x1, top, back + th, C); if (Q < 3) { w.Box(x0, fl, -V(2, 1, 1, 0), x0 + pw, lid, back, C); w.Box(x1 - pw, fl, -V(2, 1, 1, 0), x1, lid, back, C); }
            int mid = n % 2 == 1 || n > 4 ? L : Mid(L, n, h.door); Fit(mid, B(1), 1, out int c, out int dn); int dh = Min(B(2), lid - fl - V(1, 1, 0, 0)), bar = Min(fl + B(1.6), lid - V(8, 4, 1, 1)); for (int s = 0; s < 2; s++)
            {
                int a0 = s == 0 ? x0 + pw : (c + dn) / 2 + pw, b0 = s == 0 ? (c - dn) / 2 - pw : x1 - pw, room = b0 - a0; if (room < V(8, 4, 2, 1)) continue; int m = Max(1, (int)Round(room / (U * 1.05))), one = V(3, 2, 1, 1); if (Q > 2 && room < 4) m = 1; for (int j = 0; j < m; j++)
                {
                    int e0 = a0 + Edge(room, m, j) + (j > 0 ? one / 2 : 0), e1 = a0 + Edge(room, m, j + 1) - (j < m - 1 ? one - one / 2 : 0); w.Box(e0, fl + stall, back, e1, lid - V(2, 1, 0, 0), back + th, 0); w.Box(e0, fl + stall, back + V(2, 1, 0, 0), e1, lid - V(2, 1, 0, 0), back + V(3, 2, 1, 1), G); if (Q < 3) w.Box(e0, bar, back + V(1, 0, 0, 0), e1, bar + V(2, 1, 1, 1), back + V(4, 2, 1, 1), C); if (Q < 2) { for (int x = e0; x < e1; x++) if ((x - e0) % V(5, 4, 0, 0) == V(4, 3, 0, 0)) w.Box(x, bar, back + V(1, 0, 0, 0), x + 1, lid - V(2, 1, 0, 0), back + V(4, 2, 0, 0), C); w.Box(e0 + V(1, 1, 0, 0), fl + V(3, 2, 0, 0), back, e1 - V(1, 1, 0, 0), fl + stall - V(2, 1, 0, 0), back + V(1, 1, 0, 0), 0); }
                    if (a["inside"] == 0 && Q < 2) { int zi = back + th; w.Box(e0, fl + stall - V(2, 1, 0, 0), zi, e1, fl + stall, zi + V(6, 3, 0, 0), W); for (int x = e0 + 1; x < e1 - V(4, 2, 0, 0); x += V(6, 3, 0, 0)) { double q = Hash01(x + h.x, j, 7); int hh = V(3, 2, 0, 0) + (int)(q * V(6, 3, 0, 0)); w.Box(x, fl + stall, zi + V(1, 0, 0, 0), x + V(4, 2, 0, 0), fl + stall + hh, zi + V(5, 2, 0, 0), Mat(g, new[] { "Copper", "RedBrick", "TanBrick", "Walnut", "DaubOrange", "GreenGlass" }[(int)(q * 97) % 6])); } }
                }
            }
            w.Box((c - dn) / 2, fl, back, (c + dn) / 2, fl + dh, back + th, 0); byte was = W; W = C; Door(w, c, fl, dn, dh, 0, 2, t, 0, false); W = was; int st = fl + dh + V(2, 1, 1, 1); if (lid - st > V(5, 3, 1, 9)) { w.Box((c - dn) / 2, st, back, (c + dn) / 2, lid - V(2, 1, 0, 0), back + th, 0); w.Box((c - dn) / 2, st, back + V(2, 1, 0, 0), (c + dn) / 2, lid - V(2, 1, 0, 0), back + V(3, 2, 1, 1), G); }
            // the board with the sign and its cornice
            w.Box(x0 - V(1, 1, 0, 0), lid, -V(3, 2, 1, 1), x1 + V(1, 1, 0, 0), top, back + th, C); w.Box(x0 - V(3, 2, 1, 0), top, -V(6, 3, 1, 1), x1 + V(3, 2, 1, 0), top + V(3, 2, 1, 1), 1, T); if (Q < 2) for (int s = 0; s < 2; s++) { int x = s == 0 ? x0 - V(2, 1, 0, 0) : x1 + V(2, 1, 0, 0) - V(5, 3, 0, 0); w.Box(x, lid - V(3, 2, 0, 0), -V(5, 3, 0, 0), x + V(5, 3, 0, 0), top, 0, C); } var line = Letters(text); int len = line[0].Length; if (Q < 2 && len > 0 && fa > 7) { int k = 1; if (len < x1 - x0 - 6) { int cc = L; if (((cc ^ len * k) & 1) == 1) cc++; Stamp(w, cc, lid + (fa - 7) / 2, line, k, -V(4, 3, 0, 0), -V(3, 2, 0, 0), Mat(g, "Gold")); } }
            if (((h.i + seed) & 1) == 0 && Q < 3) { int far = V(20, 10, 4, 0), stripe = V(6, 3, 2, 0); byte c1 = Mat(g, new[] { "RedMarble", "GreenMarble", "BlueGlass", "DaubOrange" }[(h.i + seed) / 2 % 4]), c2 = Mat(g, "Plaster"); for (int x = x0; x < x1; x++) { byte q = ((x - x0) / stripe & 1) == 0 ? c1 : c2; for (int i = 0; i < far; i++) { int y = lid - V(1, 1, 0, 0) - i / 2; w.Box(x, y - 1, -i - 1 - V(3, 2, 1, 0), x + 1, y, -i - V(3, 2, 1, 0), q); if ((i & 1) == 1) w.Set(x, y - 1, -i - V(3, 2, 1, 0), q); } int ye = lid - V(1, 1, 0, 0) - (far - 1) / 2; w.Box(x, ye - V(4, 2, 1, 0) + ((x - x0) % stripe == 0 || (x - x0) % stripe == stripe - 1 ? V(1, 1, 0, 0) : 0), -far - V(3, 2, 1, 0), x + 1, ye, -far - V(3, 2, 1, 0) + 1, q); } if (Q < 2) for (int s = 0; s < 2; s++) { int x = s == 0 ? x0 : x1 - 1; for (int i = 0; i < far; i++) { int y = lid - far / 2 - V(2, 1, 0, 0) - (far - 1 - i) / 3; w.Set(x, y, -i - V(3, 2, 0, 0), B0); w.Set(x, y - 1, -i - V(3, 2, 0, 0), B0); } w.Box(x, lid - far / 2 - far / 3 - V(4, 2, 0, 0), -V(3, 2, 0, 0), x + 1, lid - V(2, 1, 0, 0), 0, B0); } }
            Hang(w, V(2, 1, 0, 0), Min(top + V(24, 14, 6, 0), h.ys[1] + B(1.9)), (h.i + seed) * 3 + kind); int kk = V(4, 4, 2, 2); Steps(w, c, dn + V(10, 5, 2, 1), fl / kk, kk, V(6, 4, 2, 2), V(4, 3, 1, 1), V(8, 4, 1, 1), F);
        }
        /// <summary>A walk behind arches, open to the neighbours who have one too; over it a groined vault.</summary>
        void Arches0(House h)
        {
            var w = g; int y1 = h.ys[1], th = V(12, 6, 3, 2), deep = inner - th, lim = y1 - V(12, 6, 2, 1) - fl, cnt = Max(1, (int)Round(L / (U * 2.5))), head = Q > 2 ? 0 : look < 5 ? 3 : 2; Win Hole0(int n) { double r = n / 2.0; int hd = head, up = Rise(hd, r, (n & 1) == 0 ? 0.5 : 0); if (up > lim * 0.5) { hd = 7; up = Rise(7, r, (n & 1) == 0 ? 0.5 : 0); } var o = new Win { r = r, head = hd, h = Max(1, lim - up), back = V(4, 2, 1, 1), T = T, T2 = S, S = T, M = T, inside = (q, yy) => 0, key = Q < 2 && hd != 3, wedge = Q < 2 && look > 4 ? 13 : 0, step = Q == 0 ? new[] { 1, -1, -1, -1 } : Q == 1 ? new[] { -1, -1 } : Q == 2 ? new[] { 0 } : new int[0] }; return o; }
            for (int b = 0; b < cnt; b++) { int c = Mid(L, cnt, b), gap = Edge(L, cnt, b + 1) - Edge(L, cnt, b), n = gap - V(16, 8, 4, 2); if (((n ^ c) & 1) == 1) n--; w.Box((c - n) / 2, fl, -V(9, 5, 2, 1), (c + n) / 2, yp + V(4, 2, 1, 1), 0, 0); Put(w, c, fl, Hole0(n), t); int iy = fl + lim - Rise(2, n / 2.0, 0) * 2 / 3; if (Q < 2 && look > 4) { } }
            if (Q < 2) for (int b = 0; b <= cnt; b++) { int x = Clamp(Edge(L, cnt, b) - V(5, 3, 0, 0), 0, L - V(10, 6, 0, 0)); w.Box(x, yp, -V(3, 2, 0, 0), x + V(10, 6, 0, 0), fl + (int)(lim * 0.56), 0, T); w.Box(x - V(1, 1, 0, 0), fl + (int)(lim * 0.56), -V(4, 3, 0, 0), x + V(11, 7, 0, 0), fl + (int)(lim * 0.56) + V(4, 2, 0, 0), 0, T); w.Box(x - V(1, 1, 0, 0), yp, -V(4, 3, 0, 0), x + V(11, 7, 0, 0), yp + V(4, 2, 0, 0), 0, T); }
            int xl = h.left ? 0 : t, xr = L - t, ceil = y1 - V(4, 2, 1, 1); g.Box(xl, fl, t, xr, ceil, deep, 0); g.Box(xl, fl, deep, xr, y1, deep + th, S); for (int s = 1; s < 4; s += 2) { if (s == 1 && h.left || s == 3 && h.right && houses[h.i + 1].ground != 3) continue; var f = Face(g, 0, 0, L, Z, s); int c = s == 1 ? 2 * Z - (deep + t) : deep + t, n = deep - t - V(4, 2, 1, 0); if (((n ^ c) & 1) == 1) n--; bool free = s == 1 ? !h.left : !h.right; if (free) f.Box((c - n) / 2, fl, -V(9, 5, 2, 1), (c + n) / 2, yp + V(4, 2, 1, 1), 0, 0); var o = Hole0(n); if (!free) o.step = new int[0]; Put(f, c, fl, o, t); }
            if (Q < 2) { int hv = B(0.8), sp = ceil - hv - V(2, 1, 0, 0); double cz = (deep + t) / 2.0, rz = (deep - t) / 2.0; for (int x = xl; x < xr; x++) { int b = 0; while (b < cnt - 1 && x >= Edge(L, cnt, b + 1)) b++; double c = (Edge(L, cnt, b) + Edge(L, cnt, b + 1)) / 2.0, rx = (Edge(L, cnt, b + 1) - Edge(L, cnt, b)) / 2.0, q = Clamp(Abs(x + 0.5 - c) / rx, 0, 1); for (int z = t; z < deep; z++) { double v = Clamp(Abs(z + 0.5 - cz) / rz, 0, 1), k = Max(Sqrt(1 - q * q), Sqrt(1 - v * v)); bool rib = Abs(q - v) < 0.045 || q > 0.95; int y = sp + (int)(hv * k) - (rib ? V(2, 1, 0, 0) : 0); g.Box(x, y, z, x + 1, ceil, z + 1, rib ? T : S); } } }
            // the wall of the rooms: door and windows
            var back = g.At(0, 0, deep); int m = Max(2, h.n); Fit(Mid(L, m, m / 2), L / m, 1, out int cd, out int dn); int dh = Min(B(2), y1 - fl - V(14, 7, 2, 1)); byte was = W; W = C; Door(back, cd, fl, dn, dh, 0, 1, th, 1, false); W = was; for (int j = 0; j < m; j++) { int c = Mid(L, m, j); if (Abs(c - cd) < dn + V(26, 13, 6, 3) || c / 2 > L - t - V(8, 4, 2, 1) || c / 2 < xl + V(8, 4, 2, 1)) continue; Window(back, c, fl + B(0.8), L / m - V(2, 1, 0, 0), new Row { head = 0, wide = 0.9, high = Min(1.4, (y1 - fl) / (double)U - 1.8), rows = 2, frame = 1 }, th); }
            int kk = V(4, 4, 2, 2), a0 = h.left ? 0 : -V(4, 2, 1, 0), b0 = h.right ? L : L + V(4, 2, 1, 0); for (int i = 0; i < fl / kk; i++) w.Box(a0, i * kk, -V(5, 3, 1, 1) - (fl / kk - i) * V(6, 4, 2, 2), b0, (i + 1) * kk, -V(4, 2, 1, 0), F);
        }
        /// <summary>A gate for carts with a ramp; windows beside it.</summary>
        void Gateway(House h)
        {
            var w = g; int n = h.n, want = L >= B(8) ? 3 : 2, y1 = h.ys[1], lim = y1 - V(9, 5, 2, 1) - fl; Fit(L, B(want), want, out int c, out int dn); int hd = look < 5 ? 5 : 2, up = Rise(hd, dn / 2.0, 0.5); if (up > lim - B(1.9)) { hd = 1; up = Rise(1, dn / 2.0, 0.5); } if (Q > 2) { hd = 0; up = 0; } int dh = Min(B(2.4), lim - up - V(4, 2, 1, 0)); w.Box((c - dn) / 2 - V(4, 2, 0, 0), fl, -V(9, 5, 2, 1), (c + dn) / 2 + V(4, 2, 0, 0), yp + V(4, 2, 1, 1), 0, 0); byte was = W; W = C; Door(w, c, fl, dn, dh, hd, kind == 12 ? 1 : 0, t, look < 5 ? 2 : 4, hd > 1, look > 4); W = was; int len = 2 * fl; for (int i = 0; i < len; i++) w.Box((c - dn) / 2 - V(2, 1, 0, 0), 0, -V(4, 2, 1, 0) - i - 1, (c + dn) / 2 + V(2, 1, 0, 0), Max(1, fl - i / 2), -V(4, 2, 1, 0) - i, F); w.Box((c - dn) / 2 - V(2, 1, 0, 0), 0, -V(4, 2, 1, 1), (c + dn) / 2 + V(2, 1, 0, 0), fl, 0, F);
            for (int j = 0; j < n; j++) { int cj = Mid(L, n, j), gap = Edge(L, n, j + 1) - Edge(L, n, j); if (Abs(cj - c) / 2 < dn / 2 + gap * 0.42) continue; var r = RowOf(h, 0); int y = Max(h.ys[0] + B(0.9), yp + V(8, 4, 1, 1)); Window(w, cj, y, gap, r.With(q => { q.high = Min(q.high, (y1 - V(9, 5, 1, 1) - y) / (double)U); q.hood = 0; }), t); }
        }
        /// <summary>The door of the house with what frames it, and the steps.</summary>
        void Entry(House h)
        {
            var w = g; int n = h.n, y1 = h.ys[1], lim = y1 - V(8, 4, 1, 1), gap = Edge(L, n, h.door + 1) - Edge(L, n, h.door), kd = h.entry; bool great = kind == 7 && n > 4; Fit(Mid(L, n, h.door), Min(gap, great ? 999 : B(1.4)) + (great ? B(1) : 0), great ? 2 : 1, out int c, out int dn); int dh = Min(B(2), lim - fl - V(8, 4, 2, 1)), hd = kd == 2 ? 3 : kd == 1 || kd == 4 ? 2 : 0; if (Q > 2 && dn < 3) hd = 0; double ev = (dn & 1) == 0 ? 0.5 : 0; int beam = hd > 0 ? V(3, 2, 1, 0) : V(12, 6, 3, 1); if (fl + dh + beam + Rise(hd, dn / 2.0, ev) + V(6, 3, 1, 1) > lim) hd = hd > 0 && fl + dh + beam + Rise(1, dn / 2.0, ev) + V(5, 3, 1, 1) <= lim ? 1 : 0; bool light = hd > 0 || fl + dh + V(12, 6, 3, 1) + V(6, 3, 1, 1) <= lim; w.Box((c - dn) / 2 - V(1, 1, 0, 0), fl, -V(9, 5, 2, 1), (c + dn) / 2 + V(1, 1, 0, 0), yp + V(4, 2, 1, 1), 0, 0); byte was = W; W = C; Door(w, c, fl, dn, dh, hd, kd == 0 ? 0 : 1, t, kd == 2 ? 2 : kd == 1 ? 4 : 1, light, kd == 1 || kd == 5); W = was; int topY = fl + dh + (hd > 0 ? V(3, 2, 1, 0) + Rise(hd, dn / 2.0, ev) : light ? V(12, 6, 3, 1) : 0) + V(5, 3, 1, 1);
            if (kd > 2 && Q < 3) { int off = dn / 2 + V(6, 3, 1, 1), pw = V(6, 3, 1, 1), o = V(4, 2, 1, 1), a0 = c / 2 - off - pw, b0 = (c + 1) / 2 + off + pw; if (topY < lim - V(6, 3, 0, 0)) { for (int s = 0; s < 2; s++) { int x = s == 0 ? a0 : b0 - pw; if (kd == 4) { double cr = V(4, 2, 1, 1), cx = s == 0 ? a0 + cr : b0 - cr; int dp = V(13, 7, 3, 2); w.Box((int)(cx - cr) - V(2, 1, 0, 0), 0, -dp - V(1, 1, 0, 0), (int)(cx + cr) + V(2, 1, 0, 0), fl, 0, F); Column(w, cx, -dp + cr + V(1, 1, 0, 0), fl, topY, cr, 2, T); w.Box(x, fl, -V(2, 1, 0, 0), x + pw, topY, 0, T); } else { w.Box(x, fl, -o, x + pw, topY, 0, T); if (Q < 2) { w.Box(x - 1, fl, -o - 1, x + pw + 1, fl + V(5, 3, 0, 0), 0, T); w.Box(x - 1, topY - V(3, 2, 0, 0), -o - 1, x + pw + 1, topY, 0, T); } } } int dz = kd == 4 ? V(15, 8, 3, 2) : V(7, 4, 1, 1), e = V(4, 2, 1, 0), eh = V(6, 3, 1, 1); w.Box(a0 - e, topY, -dz, b0 + e, topY + eh, 0, T); int rise = Min((int)((b0 - a0) * 0.27), y1 - V(6, 3, 1, 1) - topY - eh); if (rise > V(5, 3, 1, 1) && kd != 4) { if (kd == 5 || (h.i & 1) == 1) { var q = w.At(0, 0, 0); int rim = V(3, 2, 1, 1); double half = (b0 - a0) / 2.0 + e; for (int x = a0 - e; x < b0 + e; x++) { double d = Abs(x + 0.5 - (a0 + b0) / 2.0) / half; int hh = Max(1, (int)Round(rise * Sqrt(Max(0, 1 - d * d)))), lo = Max(0, hh - rim); if (lo > 0) q.Box(x, topY + eh, -V(2, 1, 0, 0), x + 1, topY + eh + lo, 0, S); q.Box(x, topY + eh + lo, -dz, x + 1, topY + eh + hh, 0, T); } } else Triangle(w, a0 - e, b0 + e, topY + eh, -dz + V(1, 1, 0, 0), 0, rise, false); } } }
            if (great) for (int s = -1; s < 2; s += 2) { int cc = Mid(L, n, h.door + s), nh = Min(B(2.6), lim - fl - B(1.1)); Niche(w, cc, fl + B(0.9), 1, nh, S, V(7, 4, 1, 1)); if (Q < 3) Saint(w, cc, fl + B(0.9), V(7, 4, 1, 1), nh * 3 / 4, D); } else Lamp(w, h.door >= n / 2 && n > 1 ? (c - dn) / 2 - V(18, 9, 0, 0) : (c + dn) / 2 + V(16, 8, 0, 0), Min(fl + B(1.9), lim - V(14, 7, 0, 0)));
            if (h.ground == 5) { Stoop(w, c, dn, h.door >= n / 2 ? -1 : 1, h); return; } int kk = V(4, 4, 2, 2), land = kd == 4 ? V(17, 9, 4, 2) : V(9, 5, 1, 1); Steps(w, c, dn + (kd == 4 ? B(1.2) : V(10, 5, 2, 1)), fl / kk, kk, V(6, 4, 2, 2), kd == 4 ? 0 : V(4, 3, 1, 1), land, F); if (kind == 10 && Q < 3) Area(w, 0, L, c, dn);
        }
        /// <summary>Iron railings before a house, open at the steps.</summary>
        void Area(Pen w, int x0, int x1, int c, int dn) { int z = -V(24, 12, 5, 3), hh = V(15, 8, 4, 2), gap = dn / 2 + B(0.75); for (int s = 0; s < 2; s++) { int a0 = s == 0 ? x0 : c / 2 + gap, b0 = s == 0 ? c / 2 - gap : x1; if (b0 - a0 < V(10, 5, 2, 1)) continue; w.Box(a0, 0, z - V(1, 1, 0, 0), b0, V(4, 2, 1, 1), z + V(2, 1, 1, 1), F); w.Box(a0, hh - V(3, 2, 1, 1), z, b0, hh - V(2, 1, 0, 0), z + 1, B0); for (int x = a0; x < b0; x++) if ((x - a0) % V(4, 3, 2, 2) == 0 || x == b0 - 1) { w.Box(x, 0, z, x + 1, hh, z + 1, B0); if (Q == 0) w.Box(x - 1, hh - 2, z, x + 2, hh - 1, z + 1, B0); } int xe = s == 0 ? b0 - 1 : a0; for (int zz = z; zz < 0; zz++) { w.Box(xe, hh - V(3, 2, 1, 1), zz, xe + 1, hh - V(2, 1, 0, 0), zz + 1, B0); if (-zz % V(4, 3, 2, 2) == 0) w.Box(xe, 0, zz, xe + 1, hh, zz + 1, B0); } } }
        /// <summary>A flight of steps along the wall to a high landing, with an iron railing; cellar windows beside it.</summary>
        void Stoop(Pen w, int c, int dn, int dir, House h)
        {
            int deep = V(20, 10, 4, 2), side = V(6, 3, 1, 1), a0 = (c - dn) / 2 - side, b0 = (c + dn) / 2 + side, rise = V(8, 4, 2, 2), run = V(8, 4, 2, 2), n = fl / rise, o = V(4, 2, 1, 0); if (dir < 0 ? a0 - (n - 1) * run < 0 : b0 + (n - 1) * run > L) { if (dir < 0 ? b0 + (n - 1) * run <= L : a0 - (n - 1) * run >= 0) dir = -dir; else { Steps(w, c, dn + V(10, 5, 2, 1), fl / V(4, 4, 2, 2), V(4, 4, 2, 2), V(6, 4, 2, 2), 0, V(10, 5, 2, 1), F); return; } } w.Box(a0, 0, -deep, b0, fl, 0, F); w.Box(a0 - V(1, 1, 0, 0), fl - V(3, 2, 1, 1), -deep - V(1, 1, 0, 0), b0 + V(1, 1, 0, 0), fl, 0, T); for (int i = 0; i < n - 1; i++) { int x = dir > 0 ? b0 + i * run : a0 - (i + 1) * run, y = fl - (i + 1) * rise; w.Box(x, 0, -deep, x + run, y, 0, F); w.Box(x, y - V(2, 1, 0, 0), -deep - V(1, 1, 0, 0), x + run, y, 0, T); }
            int far = dir > 0 ? b0 + (n - 1) * run : a0 - (n - 1) * run; if (Q < 3) { int hh = V(14, 7, 3, 0), gap = V(4, 3, 3, 0), low = Q < 2 ? 1 : 0; int Y(int x) { if (x >= a0 && x < b0) return fl; int i = dir > 0 ? (x - b0) / run : (a0 - 1 - x) / run; return fl - (i + 1) * rise; } int x0 = Min(a0, far), x1 = Max(b0, far); double Rl(int x) { if (x >= a0 && x < b0) return fl; double d = dir > 0 ? x - b0 : a0 - 1 - x; return fl - rise * d / (double)run; } for (int x = x0; x < x1; x++) { int yr = (int)Rl(x) + hh; w.Box(x, yr - low, -deep, x + 1, yr + 1, -deep + 1, B0); if ((x - x0) % gap == 0 || x == x1 - 1) w.Box(x, Y(x), -deep, x + 1, yr, -deep + 1, B0); } int xe = dir > 0 ? a0 : b0 - 1; for (int z = -deep; z < 0; z++) { w.Box(xe, fl + hh - low, z, xe + 1, fl + hh + 1, z + 1, B0); if (-z % gap == 0) w.Box(xe, fl, z, xe + 1, fl + hh, z + 1, B0); } }
            // the cellar: a door under the steps, windows beside them
            for (int j = 0; j < h.n; j++) { int cj = Mid(L, h.n, j), half = V(8, 4, 2, 1); if (cj / 2 + half > Min(a0, far) - V(2, 1, 0, 0) && cj / 2 - half < Max(b0, far) + V(2, 1, 0, 0)) continue; Window(w.At(0, 0, -o), cj, V(12, 6, 2, 1), Edge(L, h.n, j + 1) - Edge(L, h.n, j), new Row { head = 1, wide = 0.85, high = (fl - V(20, 10, 3, 2)) / (double)U, frame = 1, rows = 0, cols = 3, sill = 0 }, t + o); }
        }
        // ---- bay windows, balconies, turrets ----
        bool Long(House h, int i) => i == 1 || i == h.ys.Length - 2 && i > 2;
        /// <summary>Before this window lies a balcony: it is a door of glass.</summary>
        bool Out0(House h, int i, int j) => i > 0 && !Bay0(h, j, i) && (h.balc == 4 && Long(h, i) || h.balc == 2 && i == 1 || h.balc == 3 && i == 1 && h.win != 7 && Abs(2 * j - h.n + 1) < 2);
        void Balconies0(House h)
        {
            if (h.balc < 2) return; Use(h); int ns = h.ys.Length - 1, n = h.n, turret = h.oriel > 3 ? B(1.5) : 0; for (int i = 1; i < ns; i++) { int y = h.ys[i] + V(2, 1, 0, 0); if (h.balc == 4 && Long(h, i)) { int x0 = V(6, 3, 1, 0), x1 = L - Max(V(6, 3, 1, 0), turret); int wd = x1 - x0; Balcony(g, x0 + x1, wd, V(13, 7, 3, 2), y, true); continue; } if (i > 1) break; if (h.win == 7 && n > 3 && h.balc != 2) { int m0 = n % 2 == 0 ? n / 2 - 1 : n == 5 ? 1 : (n - 1) / 2 - (n > 5 ? 1 : 0), m1 = n == 5 ? 4 : n - m0; Balcony(g, L, Edge(L, n, m1) - Edge(L, n, m0) + V(4, 2, 0, 0), V(14, 7, 3, 2), y, h.balc == 2); continue; } for (int j = 0; j < n; j++) { if (!Out0(h, i, j) || Mid(L, n, j) / 2 > L - turret) continue; if (h.balc == 3 && n % 2 == 0) { if (j == n / 2 - 1) Balcony(g, L, 2 * (Edge(L, n, j + 1) - Edge(L, n, j)) - V(8, 4, 1, 0), V(14, 7, 3, 2), y, false); continue; } int gap = Edge(L, n, j + 1) - Edge(L, n, j), wd = Min(gap - V(2, 1, 1, 0), (int)(RowOf(h, i).wide * U) + V(16, 8, 3, 2)), c = Mid(L, n, j); if (((wd ^ c) & 1) == 1) wd--; Balcony(g, c, wd, V(h.balc == 2 ? 9 : 14, h.balc == 2 ? 5 : 7, 3, 2), y, h.balc == 2); } }
        }
        void Oriels0(House h)
        {
            Use(h); int ns = h.ys.Length - 1; if (ns < 2) return; if (h.ob >= 0)
            {
                int e0 = Edge(L, h.n, h.ob), e1 = Edge(L, h.n, h.ob + h.on), c = e0 + e1, sides = h.oriel == 3 ? 8 : 4, half = Min((e1 - e0) / 2 - V(2, 1, 0, 0), B(sides == 8 ? 1.35 : 2.8)), deep = sides == 8 ? half : B(0.9); if (((2 * half ^ c) & 1) == 1) { c++; } bool stands = kind == 4 && h.ground == 1; int last = h.last, y0 = stands ? fl : h.ys[1], y1 = last < ns ? h.ys[last] - V(2, 1, 0, 0) : hn - (h.top > 12 ? (int)(deep * 0.5) : 0) - V(16, 8, 3, 2); int cnt = 0; for (int i = stands ? 1 : 2; i < last; i++) if (h.ys[i] < y1 - V(20, 10, 4, 2)) cnt++; var lv = new int[cnt]; for (int i = 0; i < cnt; i++) lv[i] = h.ys[i + (stands ? 1 : 2)]; if (y1 - y0 < B(1.6)) return;
                if (stands) g.Box(c / 2 - half - V(3, 2, 1, 0), 0, -deep - V(3, 2, 1, 0), (c + 1) / 2 + half + V(3, 2, 1, 0), fl, 0, F); int roof0 = last < ns ? 1 : h.top == 10 || h.top > 12 ? 0 : 2; Oriel(g, c, half, deep, sides, y0, lv, y1, RowOf(h, 1).With(q => { q.hood = 0; q.lights = Min(q.lights, 2); if (q.wide < 1) q.wide = 1; }), roof0, S, R, stands);
            }
            if (h.oriel > 3) { double r = B(kind == 13 ? 1.3 : 1.05); int sides = h.oriel == 4 ? 0 : 8, low = kind == 15 && ns > 2 ? 2 : 1; var lv = new List<int>(); for (int i = low + 1; i <= ns; i++) if (h.ys[i] < hn + B(1.2)) lv.Add(h.ys[i]); Turret(L, 0, r, sides, h.ys[low] - V(6, 3, 1, 1), hn + B(kind == 13 ? 1.9 : 1.5), true, kind == 13 ? 2 : kind == 15 || look > 5 ? 0 : 5, new Row { head = win > 5 ? kind == 15 ? 0 : 2 : 3, wide = 0.62, high = 1.7, frame = 1 }, lv.ToArray(), S, R, an => Sin(an) > -0.01 && Cos(an) > -0.01); }
        }
        // ---- patterns of the walls ----
        /// <summary>Paints the stones of a wall that nothing covers.</summary>
        void Skin(Pen w, int len, int y0, int y1, int kd, int salt)
        {
            if (kd < 2 || Q > 2 && kd != 6 && kd != 2) return; int e = V(18, 9, 6, 4), f = V(12, 6, 4, 4), one = V(16, 8, 4, 2); byte light = Mat(g, "Plaster"); if (light == S) light = Mat(g, "Chalk"); if (kd == 7) { for (int y = y0, i = 0; y < y1; y += V(10, 5, 4, 4), i++) for (int x = 0; x < len; x++) for (int yy = y; yy < Min(y1, y + V(10, 5, 4, 4)); yy++) if (Q < 2 && (yy == y || (x + (i & 1) * V(12, 6, 0, 0)) % V(24, 12, 9, 9) == 0) && w.Get(x, yy, 0) == S && w.Get(x, yy, -1) == 0) w.Set(x, yy, 0, 0); return; }
            for (int y = y0; y < y1; y++) for (int x = 0; x < len; x++)
                {
                    if (w.Get(x, y, 0) != S || w.Get(x, y, -1) != 0) continue; byte c = 0; int d = x - len / 2, yy = y - y0; switch (kd)
                    {
                        case 2: if (yy % V(20, 10, 5, 3) >= V(15, 8, 4, 2)) c = T; break;
                        case 3: { int p = V(28, 14, 8, 0), k = ((Abs(d) + p / 2) % p + p) % p - p / 2, l = (yy % p + p) % p - p / 2, m = Abs(Abs(k) + Abs(l) - p / 2); if (m < V(2, 1, 1, 0)) c = D; break; }
                        case 4: { int k = ((d % e) + e) % e, l = yy % f; double q = (k + 0.5) / e, v = (l + 0.5) / f; bool a0 = v > q, b0 = v > 1 - q; c = a0 && b0 ? light : a0 || b0 ? k == 0 || k == e - 1 ? D : S : D; if (Q > 1) c = a0 == b0 && a0 ? light : a0 != b0 ? S : D; break; }
                        case 5: if (((x / one + yy / one) & 1) == 0) c = D; break;
                        case 6: { double q = Hash01(x / one, y / one, salt); if (q < 0.13) c = D; else if (q > 0.93) c = T; break; }
                    }
                    if (c != 0 && c != S) w.Set(x, y, 0, c);
                }
        }
        void Skins0(House h) { if (h.skin < 2) return; Use(h); Skin(g, L, yp + V(1, 1, 0, 0), hn + (h.top < 13 ? Ridge(h) + B(1) : 0), h.skin, h.i); for (int s = 1; s < 4; s += 2) if (s == 1 && !h.left || s == 3 && !h.right) Skin(Face(g, 0, 0, L, Z, s), Z, yp + V(1, 1, 0, 0), hn + (Side0(h) ? Ridge(h) : 0), h.skin, h.i + 7 * s); }
        // ---- inside ----
        /// <summary>Floors of boards on beams and steep stairs along the right wall, one flight over the other.</summary>
        void Rooms(House h)
        {
            if (a["inside"] == 2 || Q > 2) return; Use(h); int ns = h.ys.Length - 1, x0 = h.left ? 0 : t, x1 = L - t, z1 = Z - t, th = V(4, 2, 1, 1), sw = B(1), bm = V(5, 3, 1, 1); bool attic = h.top < 10 || h.top > 12; for (int i = 1; i <= ns; i++) { int y = h.ys[i]; g.Box(x0, y - th, t, x1, y, z1, W); int from = i == 1 && h.ground == 3 ? inner : t; if (Q < 2) for (int z = from + B(0.6); z < z1 - bm; z += B(1.5)) g.Box(x0, y - th - bm, z, x1, y - th, z + bm, W2); }
            for (int i = 0; i < (attic ? ns : ns - 1); i++)
            {
                int high = h.ys[i + 1] - h.ys[i], rise = V(8, 4, 2, 2), n = high / rise, zf = (i == 0 && h.ground == 3 ? inner : t) + V(12, 6, 3, 2), zs = z1 - U, run = Min(V(8, 4, 2, 2), (zs - zf) / Max(1, n)); if (run < V(5, 3, 1, 1)) continue; int ya = h.ys[i], yb = h.ys[i + 1], za = zs - n * run, xa = x1 - sw; g.Box(xa, yb - th - bm, za, x1, yb, zs, 0); for (int k = 0; k < n; k++) g.Box(xa, ya + Max(0, (k - 1) * rise), zs - (k + 1) * run, x1, ya + (k + 1) * rise, zs - k * run, W2); if (Q < 2) { int hh = V(13, 7, 0, 0); g.Box(xa - V(2, 1, 0, 0), yb, za, xa, yb + 1, zs, W2); g.Box(xa - V(2, 1, 0, 0), yb + hh, za, xa, yb + hh + V(2, 1, 0, 0), zs, W2); for (int z = za; z < zs; z += V(5, 3, 0, 0)) g.Box(xa - 1, yb, z, xa, yb + hh, z + 1, W2); }
            }
            if (a["inside"] > 0 || Q > 1) return; for (int i = 0; i <= (attic ? ns : ns - 1); i++) Furnish(h, i, x0, x1 - sw - V(2, 1, 0, 0), i == 0 && h.ground == 3 ? inner : t, z1);
        }
        bool Place(Pen q, int w, int d, int high, Action<Pen> draw) { for (int x = 0; x < w; x += 2) for (int z = -d; z < 0; z += 2) { if (q.Get(x, -1, z) == 0) return false; for (int y = 0; y < high; y += V(4, 2, 1, 1)) if (q.Get(x, y, z) != 0) return false; } draw(q); return true; }
        /// <summary>Puts a thing against the left wall as near as possible to a place: not before a window or a door.</summary>
        void Against(int x0, int y, int z0, int z1, double at, int w, int d, int high, Action<Pen> draw) { int st = V(6, 3, 1, 1); for (int k = 0; k < 24; k++) { int z = (int)at + ((k & 1) == 0 ? k / 2 : -(k + 1) / 2) * st; if (z < z0 || z + w > z1) continue; var q = g.At(x0, y, z, 3); bool ok = true; for (int x = 0; x < w && ok; x += 2) for (int yy = 0; yy < high && ok; yy += V(4, 2, 1, 1)) ok = q.Get(x, yy, 0) != 0; if (ok && Place(q, w, d, high, draw)) return; } }
        void Furnish(House h, int i, int x0, int x1, int z0, int z1)
        {
            int ns = h.ys.Length - 1, y = h.ys[i], wide = x1 - x0, deep = z1 - z0; double dice = Hash01(h.i, i, seed + 3); byte linen = Mat(g, "Plaster"), cloth = Mat(g, new[] { "RedMarble", "GreenMarble", "DaubOrange", "DaubGreen", "BlueGlass" }[(h.i * 2 + i + seed) % 5]), stone = Mat(g, "GraniteBricks"), fire = Mat(g, "DaubOrange"), clay = Mat(g, "RedBrick"); var back = g.At(0, y, z1); void Wall0(double z, int w, int d, int high, Action<Pen> draw) => Against(x0, y, z0 + I(2), z1 - I(2), z, w, d, high, draw); Pen At0(int x, int z) => g.At(x, y, z); int I(int v) => v / (1 + Q);
            void Hearth(Pen q) { int w = I(40), d = I(14); q.Box(0, 0, -d, I(8), I(26), 0, stone); q.Box(w - I(8), 0, -d, w, I(26), 0, stone); q.Box(0, I(20), -d, w, I(26), 0, stone); q.Box(0, 0, -I(4), w, I(26), 0, stone); q.Box(-I(2), I(26), -d - I(2), w + I(2), I(28), 0, W2); for (int k = 0; k < I(18); k++) { int e = k / 3 + I(4); q.Box(e, I(28) + k, -Max(I(6), d - k / 2), w - e, I(29) + k + Q, 0, stone); } q.Box(I(12), 0, -I(10), I(28), I(3), -I(5), W2); q.Box(I(15), I(3), -I(9), I(25), I(8), -I(6), fire); }
            void Cupboard(Pen q) { int w = I(28), d = I(10), hh = I(34); q.Box(0, 0, -d, w, hh, 0, W2); for (int k = 0; k < 4; k++) { int a0 = I(2) + k * (hh - I(2)) / 4, b0 = a0 + (hh - I(2)) / 4 - I(2); q.Box(I(2), a0, -d, w - I(2), b0, -I(2), 0); for (int x = I(3); x < w - I(5); x += I(6)) { double r = Hash01(x, k, h.i + i); q.Box(x, a0, -d + I(2), x + I(4), a0 + I(2) + (int)(r * I(5)), -I(3), r < 0.4 ? linen : r < 0.7 ? clay : cloth); } } }
            void Bed(Pen q) { int w = I(20), d = I(34); q.Box(0, I(3), -d, w, I(6), 0, W2); q.Box(0, 0, -I(2), w, I(18), 0, W2); q.Box(0, 0, -d, w, I(11), -d + I(2), W2); q.Box(I(1), I(6), -d + I(2), w - I(1), I(9), -I(2), linen); q.Box(0, I(6), -d + I(2), w, I(10), -I(13), cloth); q.Box(I(3), I(9), -I(9), w - I(3), I(11), -I(3), linen); }
            void Chest(Pen q) { int w = I(22), d = I(11); q.Box(0, 0, -d, w, I(10), 0, W); q.Box(-I(1), I(8), -d - I(1), w + I(1), I(11), 0, W2); foreach (int x in new[] { I(4), w - I(6) }) q.Box(x, 0, -d - 1, x + I(2), I(10), -d, B0); }
            void Table0(Pen q) { int w = I(28), d = I(16); q.Box(0, I(11), -I(8) - d, w, I(13), -I(8), W); foreach (int x in new[] { I(2), w - I(4) }) foreach (int z in new[] { -I(10), -I(6) - d }) q.Box(x, 0, z, x + I(2), I(11), z + I(2), W2); q.Box(w / 2 - I(2), I(13), -I(18), w / 2 + I(2), I(18), -I(14), Mat(g, "Copper")); q.Box(I(4), I(13), -I(14), I(9), I(14), -I(10), linen); for (int s = 0; s < 2; s++) { int z = s == 0 ? -I(6) : -I(8) - d - I(8), zb = s == 0 ? -I(1) : z; q.Box(w / 2 - I(4), I(6), z, w / 2 + I(4), I(8), z + I(6), C); foreach (int x in new[] { w / 2 - I(4), w / 2 + I(3) }) foreach (int zz in new[] { z, z + I(5) }) q.Box(x, 0, zz, x + 1, I(6), zz + 1, C); q.Box(w / 2 - I(4), I(8), zb, w / 2 + I(4), I(17), zb + 1, C); } }
            void Barrel(Pen q) { double r = 7.0 / (1 + Q), c = I(8); int hh = I(18); for (int k = 0; k < hh; k++) Drum(q, c, -c, k, k + 1, r * (0.84 + 0.18 * Sin(PI * (k + 0.5) / hh)), 0, 0, k == I(3) || k == hh - 1 - I(3) ? B0 : W2); }
            void Crate(Pen q) { int s = I(16); q.Box(0, 0, -s, s, s, 0, W); for (int k = 0; k < 4; k++) { int a0 = (k & 1) == 0 ? 0 : s - I(2), c0 = k < 2 ? -s : -I(2); q.Box(a0, 0, c0, a0 + I(2), s, c0 + I(2), W2); q.Box(0, (k & 1) == 0 ? 0 : s - I(2), c0, s, (k & 1) == 0 ? I(2) : s, c0 + I(2), W2); } }
            bool store = i == ns || (kind == 0 || kind == 2) && i == ns - 1 && ns > 3; if (store) { for (int z = z0 + I(20); z < z1 - I(14); z += I(22)) for (int x = x0 + I(8); x < x1 - I(18); x += I(22)) { double r = Hash01(x, z, h.i + seed); if (r < 0.34) Place(At0(x, z), I(16), I(16), I(18), Barrel); else if (r < 0.66) Place(At0(x, z), I(16), I(16), I(17), Crate); } return; }
            if (i == 0 && h.ground == 2)
            {
                int cz = z0 + B(2.6); int cw = wide - B(1.6); if (cw > B(1.2)) Place(At0(x0 + I(4), cz), cw, I(9), I(15), q => { q.Box(0, 0, -I(8), cw, I(13), 0, C); q.Box(-I(1), I(13), -I(9), cw + I(1), I(15), I(1), W); for (int x = I(4); x < cw - I(4); x += I(14)) q.Box(x, I(2), -I(8), x + I(10), I(11), -I(8) + 1, W2); q.Box(cw / 3, I(15), -I(6), cw / 3 + I(5), I(16), -I(2), B0); q.Box(cw / 3 + I(2), I(16), -I(4), cw / 3 + I(2) + 1, I(22), -I(3), B0); q.Box(cw / 3 - I(2), I(21), -I(4), cw / 3 + I(7), I(22), -I(3), B0); }); for (int z = z0 + I(8); z < z1 - I(30); z += I(32)) Wall0(z, I(28), I(10), I(34), Cupboard);
                return;
            }
            // a hearth on the left wall, a table before the windows, beds or a cupboard further back
            Wall0(z0 + deep / 2.0 - I(20), I(40), I(16), I(46), Hearth); if ((i & 1) == 0 || ns < 3) { Place(At0(x0 + Max(I(4), wide / 2 - I(14)), z0 + I(44)), I(28), I(34), I(20), Table0); Wall0(z1 - I(34), I(28), I(10), I(34), Cupboard); Wall0(z0 + I(6), I(24), I(12), I(12), Chest); }
            else { Place(back.At(x0 + I(6), 0, 0), I(20), I(34), I(19), Bed); if (wide > I(60)) Place(back.At(x0 + I(34), 0, 0), I(20), I(34), I(19), Bed); Wall0(z0 + I(6), I(28), I(10), I(34), Cupboard); Place(At0(x0 + wide / 2 - I(11), z0 + I(20)), I(22), I(12), I(12), Chest); }
        }
        // ---- before the houses ----
        void Ground0(int total)
        {
            int kd = Or("street", int.Parse(Nth(u[22], 0))); if (kd < 2) return; g = home; int far = B(3.2), m = V(10, 5, 2, 1), h = V(2, 1, 1, 1); byte s1 = Mat(g, "GraniteCobble"), s2 = Mat(g, kd == 3 ? "Limestone" : "Andesite"), post = kd == 3 ? W2 : Mat(g, "Andesite"); int edge = V(8, 4, 2, 1), up = V(4, 2, 1, 1); for (int z = -far; z < 0; z++) for (int x = -m; x < total + m; x++) { if (g.Get(x, 0, z) != 0) continue; int e = x + 1; while (e < total + m && g.Get(e, 0, z) == 0) e++; bool kerb = z < -far + edge; g.Box(x, 0, z, e, kerb ? up : h, z + 1, kerb ? s2 : s1); x = e - 1; } if (Q == 0) for (int x = -m; x < total + m; x += 24) g.Box(x, up - 1, -far, x + 1, up, -far + edge, 0);
            int k = Max(2, (int)Round(total / (double)B(3))); for (int i = 0; i <= k; i++) { int x = Edge(total, k, i), z = -far + edge / 2; if (kd == 3) { double r = V(4, 2, 1, 0.5); int hh = V(13, 7, 3, 2); Drum(g, x, z, up, up + hh, Max(1, r), 0, 0, post); if (Q < 2) { Drum(g, x, z, up + hh - V(4, 2, 0, 0), up + hh - V(2, 1, 0, 0), r + 1, 0, 0, B0); g.Box(x - V(7, 4, 0, 0), up + V(7, 4, 0, 0), z - 1, x + V(7, 4, 0, 0), up + V(9, 5, 0, 0), z + 1, B0); } } else { int w0 = V(3, 2, 1, 1), hh = V(13, 7, 3, 2); g.Box(x - w0, up, z - w0, x + w0, up + hh, z + w0, post); if (Q < 2) { g.Box(x - w0 - 1, up, z - w0 - 1, x + w0 + 1, up + V(3, 2, 0, 0), z + w0 + 1, post); for (int j = 0; j < w0; j++) g.Box(x - w0 + j, up + hh + j, z - w0 + j, x + w0 - j, up + hh + j + 1, z + w0 - j, post); } } }
        }
        public void Build()
        {
            Setup(); foreach (var h in houses) Walls(h); foreach (var h in houses) Tops0(h); foreach (var h in houses) Front(h); foreach (var h in houses) { Rear(h); Ends(h); } foreach (var h in houses) { Use(h); switch (h.ground) { case 2: Shop(h); break; case 3: Arches0(h); break; case 4: Gateway(h); break; default: Entry(h); break; } }
            foreach (var h in houses) { Oriels0(h); Balconies0(h); Dormers(h); Smoke(h); } foreach (var h in houses) { Year(h); Skins0(h); Rooms(h); Badge(h); } Ground0(houses[houses.Count - 1].x + houses[houses.Count - 1].L);
        }
        /// <summary>The stone with the sign of the house between the storeys.</summary>
        void Badge(House h) { if (Q > 1 || h.ys.Length < 3 || h.win == 7 || h.balc > 1 || h.ob >= 0 || kind > 10 && kind != 15 && kind != 14) return; Use(h); int n = h.n, j = n / 2, c = n % 2 == 1 ? 2 * Edge(L, n, j) : L, k = V(28, 14, 0, 0), y = h.ys[1] + B(1.2); if (h.pier > 1) return; if (n % 2 == 1) c = 2 * Edge(L, n, (h.i & 1) == 0 ? j : j + 1); for (int x = c / 2 - k / 2; x < c / 2 + k / 2; x += 2) for (int yy = y - V(3, 2, 0, 0); yy < y + V(28, 15, 0, 0); yy += 2) if (g.Get(x, yy, 0) != S || g.Get(x, yy, -1) != 0) return; Shield(g, c, y, (h.i + seed) * 3 + kind); }
        byte[] panes;
        Func<double, int, byte> Stain(double r, int lights)
        {
            panes ??= new[] { Mat(g, "BlueGlass"), Mat(g, "RedGlass"), Mat(g, "YellowGlass"), Mat(g, "GreenGlass"), Mat(g, "VioletGlass") }; double lw = 2 * r / Max(1, lights); int p = Max(V(12, 6, 3, 2), (int)lw + 2); if (Q > 1) return (u, y) => panes[(int)(Hash01((int)Floor(Abs(u)), y, 3) * 4.99)];
            return (u, y) => { double m = (u + r) / lw; m = (m - Floor(m) - 0.5) * lw; double v = y % p - p / 2.0 + 0.5, d = Abs(m) + Abs(v); if (lw / 2 - Abs(m) < V(3, 2, 1, 1) * 0.7) return panes[0]; if (d < p * 0.2) return panes[2]; if (d < p * 0.44) return panes[1]; return (y / p & 1) == 0 ? panes[3] : panes[4]; };
        }
        /// <summary>A niche: the shape of an opening pressed into the wall.</summary>
        void Niche(Pen w, int cx2, int y, double wide, int high, byte back, int deep, bool ring = true) { int n = Max(1, (int)Round(wide * U)); if (((n ^ cx2) & 1) == 1) n++; var o = new Win { r = n / 2.0, head = win > 5 ? 2 : 3, back = deep, glass = 1, G = back, T = T }; o.step = ring && Q < 2 ? new[] { -1 } : new int[0]; o.h = Max(1, high - Rise(o.head, o.r, (n & 1) == 0 ? 0.5 : 0)); Put(w, cx2, y, o, deep + 1); }
        int sillLow, topLow, lean;
        /// <summary>A round window with petals; y: its lowest point.</summary>
        void Rosette(Pen w, int cx2, int y, double r)
        {
            r = Max(1.5, (cx2 & 1) == 0 ? Round(r) : Round(r - 0.5) + 0.5); var o = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(7, 4, 1, 1), glass = V(2, 1, 1, 1), G = G, B = M, M = T, T = T, T2 = S, step = Q == 0 ? new[] { 5, 5, 2, 2, -1, -1 } : Q == 1 ? new[] { 3, 1, -1 } : new[] { 0 }, mull = 2 };
            double rr = r; int n = r > V(26, 13, 9, 9) ? 12 : r > V(14, 8, 6, 6) ? 8 : 6; if (r > V(9, 5, 3, 3)) o.inside = Rose(r, n, V(1.3, 0.8, 0.55, 0.5), o.h); if (stained) { Stain(r, 1); o.stain = (u, yy) => { double v = yy + 0.5 - r, d = Sqrt(u * u + v * v) / rr; return d < 0.2 ? panes[2] : d < 0.55 ? panes[(int)(Atan2(u, v) / PI * n / 2 + n) & 1] : d < 0.72 ? panes[4] : panes[1]; }; }
            Put(w, cx2, y, o, t);
        }
        double V(double f, double h, double q, double m) => Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m;
        int a0t, zr0, zr1, ridge; Func<int, int> flat;
        /// <summary>A gable wall over the eaves; w: the pen of the wall below, n long; hidden: so much in the middle is behind something else.</summary>
        void Gabled(Pen w, int n, int gk, bool front, int hidden = 0, int behind = 99999)
        {
            int rise = rows(n / 2 - 1 + over) + V(7, 4, 1, 1), cope = V(5, 3, 1, 1), o = V(2, 1, 0, 0), steps = Max(3, Min(9, n / Max(2, V(26, 13, 6, 3)) / 2 + 1)); int[] top; if (gk == 0) { top = new int[n]; for (int x = 0; x < n; x++) top[x] = rows(Min(x, n - 1 - x) + over) + V(7, 4, 1, 1); } else top = Gable(gk == 1 ? 1 : gk == 2 ? 5 : 6, n, gk == 1 ? rise + V(4, 2, 1, 1) : (int)(rise * 1.04), steps);
            if (gk > 1) for (int x = 0; x < n; x++) top[x] = Max(top[x], rows(Min(x, n - 1 - x) + over) + 1); bool steppedTop = gk == 1; Raise(w, top, hn, 0, t, S, gk == 1 ? D : T, cope, o, steppedTop); int peak = hn + top[n / 2];
            if (gk == 0 && Q < 2 && look < 5) { int gap = V(12, 6, 0, 0); for (int x = gap; x < n / 2 - 4; x += gap) for (int s = 0; s < 2; s++) { int a0 = s == 0 ? x : n - x - V(4, 2, 0, 0); int y = hn + Min(top[a0], top[a0 + V(3, 1, 0, 0)]); w.Box(a0, y, t / 2 - V(2, 1, 0, 0), a0 + V(4, 2, 0, 0), y + V(5, 3, 0, 0), t / 2 + V(2, 1, 0, 0), T); } }
            // shoulders
            if (gk != 1) { int q = V(12, 6, 3, 1); for (int s = 0; s < 2; s++) { int a0 = s == 0 ? -o : n + o - q; w.Box(a0, hn - V(8, 4, 1, 1), -o - V(1, 1, 0, 0), a0 + q, hn + top[0] + V(3, 2, 1, 0), t + o, T); if (look < 5 && Q < 3) Pinnacle(w, 2 * a0 + q, t, hn + top[0] + V(3, 2, 1, 0), V(5, 3, 1, 1), V(10, 5, 2, 1), V(20, 10, 5, 2), T, D); } }
            if (hidden < n / 3) { if (gk == 4 - 1) Pinnacle(w, n, t, peak, V(5, 3, 1, 1), V(8, 4, 2, 1), V(12, 6, 3, 1), T, T); else Sign(w, n, t, peak); }
            // blind lancets, a little window
            int step = Clamp(n / 7, V(22, 11, 5, 3), V(40, 20, 9, 5)), wide2 = Max(1, (int)Round(step * 0.55)); if (look == 9 || gk > 1) { double r = Max(1.5, n * 0.07); if (hidden == 0 && Q < 3) Oval(w, n, hn + (int)(rise * 0.34), r, r * 1.35); return; }
            for (int i = -9; i < 10; i++)
            {
                int cx2 = n + 2 * i * step, a0 = (cx2 - wide2) / 2, a1 = (cx2 + wide2) / 2; if (a0 < V(16, 8, 3, 2) || a1 > n - V(16, 8, 3, 2) || Abs(cx2 - n) < hidden + wide2 && behind == 99999) continue; int lid = 0; lid = Min(top[a0], top[a1 - 1]) - cope - V(12, 6, 2, 1); if (gk == 1) lid = Min(lid, top[Clamp(i < 0 ? a0 : a1 - 1, 0, n - 1)] - cope - V(8, 4, 1, 1));
                int from = V(12, 6, 2, 1); if (behind < 99999 && Abs(cx2 - n) < hidden + wide2) from += (int)(behind * Max(0, 1 - Max(0, Abs(cx2 - n) - wide2) / (double)hidden)) + V(8, 4, 2, 1); if (lid - from < V(18, 9, 3, 2)) continue; if (i == 0 && Q < 2 && gk == 0 && lid > V(90, 45, 0, 0) && wide2 > V(16, 8, 0, 0)) { Niche(w, cx2, hn + from, wide2 / (double)U, lid - from, S, V(4, 2, 1, 1)); double r = wide2 * 0.36; Rosette(w, cx2, hn + from + (int)((lid - from) * 0.4), r); continue; }
                Niche(w, cx2, hn + from, wide2 / (double)U, lid - from, look == 3 ? T == S ? D : Mate : S, V(4, 2, 1, 1), Q == 0);
            }
        }
        /// <summary>An oval window lying or standing.</summary>
        void Oval(Pen w, int cx2, int cy, double rx, double ry)
        {
            double cx = cx2 / 2.0; int f = V(4, 2, 1, 1); for (int x = (int)(cx - rx) - f - 1; x <= cx + rx + f; x++) for (int y = (int)(cy - ry) - f - 1; y <= cy + ry + f; y++)
                {
                    double u = x + 0.5 - cx, v = y + 0.5 - cy, d = Sqrt(Sq(u / rx) + Sq(v / ry)), o = Sqrt(Sq(u / (rx + f)) + Sq(v / (ry + f))); if (o > 1) continue; if (d > 1) { w.Box(x, y, -V(2, 1, 1, 0), x + 1, y + 1, 1, T); continue; }
                    w.Box(x, y, 0, x + 1, y + 1, t, 0); bool bar = Q < 2 && (Abs(u) < V(1, 1, 0, 0) || Abs(v) < V(1, 1, 0, 0)); w.Box(x, y, V(6, 3, 1, 1), x + 1, y + 1, V(8, 4, 2, 2), bar ? M : G);
                }
        }
        byte Mate;
        /// <summary>The sign on a top: a cross, a cock, a star or a ball; cx2, cz2: twice the place.</summary>
        void Sign(Pen w, int cx2, int cz2, int y, double big = 1)
        {
            int what = sign; if (what == 4) return; int p = (cx2 & 1) == 0 && Q < 2 ? 2 : 1, q = (cz2 & 1) == 0 && Q < 2 ? 2 : 1, x0 = (int)Floor((cx2 - p) / 2.0), z0 = (int)Floor((cz2 - q) / 2.0), h = Max(2, (int)Round(V(20, 10, 5, 3) * big)); byte c = B0;
            if (what == 3 && Q > 2) { w.Box(x0, y, z0, x0 + 1, y + 2, z0 + 1, c); return; } if (what == 3) { double r = Max(1, V(4, 2, 1.5, 1) * big); w.Box(x0, y, z0, x0 + p, y + V(3, 2, 1, 0), z0 + q, c); for (int i = 0; i < Round(2 * r); i++) { double v = i + 0.5 - r, k = Max(0.5, Sqrt(Max(0, r * r - v * v))); int a0 = (int)Round(cx2 / 2.0 - k), b0 = (int)Round(cz2 / 2.0 - k); w.Box(a0, y + V(3, 2, 1, 0) + i, b0, cx2 - a0, y + V(3, 2, 1, 0) + i + 1, cz2 - b0, c); } return; }
            if (Q < 2) w.Box(x0 - 1, y, z0 - 1, x0 + p + 1, y + V(3, 1, 0, 0), z0 + q + 1, c); w.Box(x0, y, z0, x0 + p, y + h, z0 + q, c); int arm = Max(1, (int)Round(h * 0.28)), ay = y + (int)(h * 0.62);
            if (what == 0) { w.Box(x0 - arm, ay, z0, x0 + p + arm, ay + (Q == 0 ? 2 : 1), z0 + q, c); if (look == 10 && h > 7) { int s = Max(1, arm / 2); w.Box(x0 - s, ay + V(4, 2, 1, 1), z0, x0 + p + s, ay + V(5, 3, 2, 2), z0 + q, c); for (int x = -s; x < p + s; x++) w.Box(x0 + x, ay - V(6, 3, 2, 1) - (x < p / 2 ? 0 : 1), z0, x0 + x + 1, ay - V(5, 2, 1, 0) - (x < p / 2 ? 0 : 1), z0 + q, c); } return; }
            if (what == 2) { double r = Max(1.5, h * 0.34), cy = Q > 1 ? Floor(y + h * 0.7) + 0.5 : y + h * 0.7, cm = Q > 1 ? x0 + 0.5 : cx2 / 2.0; for (int x = (int)(cm - r) - 1; x <= cm + r; x++) for (int yy = (int)(cy - r) - 1; yy <= cy + r; yy++) { double u = x + 0.5 - cm, v = yy + 0.5 - cy, d = Sqrt(u * u + v * v), an = Atan2(u, v), f = 2 * PI / 5, b = Abs(an - Round(an / f) * f); if (d < r * (Q < 2 ? 0.42 + 0.58 * Pow(1 - b / (f / 2), 1.3) : 0.8)) w.Box(x, yy, z0, x + 1, yy + 1, z0 + q, c); } return; }
            // a cock on an arrow
            string[] cock = Q == 0 ? new[] { "..........#.", "..##.....###", ".####....##.", "#####...###.", "##.###.####.", "#..########.", "#..#######..", "....#####...", ".....##.....", ".....##.....", "############" } : Q == 1 ? new[] { ".#...#", "##..##", "#.###.", "..##..", "######" } : new[] { "#.#", "###", ".#." }; int cw = cock[0].Length; for (int r = 0; r < cock.Length; r++) for (int x = 0; x < cw; x++) if (cock[r][x] == '#') w.Box(x0 - cw / 2 + x + (p - 1), y + h - 1 + cock.Length - 1 - r, z0, x0 - cw / 2 + x + p, y + h + cock.Length - 1 - r, z0 + q, c);
        }
        static readonly string[] Pointed0 = { "############", "#####..#####", "####....####", "###......###", "##........##", "##........##", ".#........#." }, Pointed1 = { "######", "##..##", "#....#", "#....#" }, Round0 = { "############", "####....####", "###......###", "##........##", "##........##", ".#........#." }, Round1 = { "######", "##..##", "#....#", "#....#" };
        int dw, dh; bool open;
        /// <summary>A statue on a foot, looking to -z; cx2: twice its middle, z: its back.</summary>
        void Saint(Pen w, int cx2, int y, int z, int h, byte c)
        {
            if (h < 5) { w.Box((cx2 - (cx2 & 1)) / 2 - (1 - (cx2 & 1)), y, z - 1, (cx2 + (cx2 & 1)) / 2 + (1 - (cx2 & 1)), y + h, z, c); return; } int p = 2 - (cx2 & 1); void Bit(int a, int y0, int y1, int z0, int z1) { int x = (cx2 - a) / 2; w.Box(x, y + y0, z - z1, x + a, y + y1, z - z0, c); }
            if (h < 9) { Bit(p + (h > 6 ? 2 : 0), 0, h - 2, 0, 2); Bit(p, h - 2, h, 0, 1); return; } int b = h / 9 * 2 + p, hd = Max(p, h / 7 / 2 * 2 + p - 2 + (h > 18 ? 2 : 0)), top = h - hd - 1; Bit(b + 2, 0, h / 9, 0, b / 2 + 2); Bit(b, h / 9, h / 2, 0, b / 2 + 1); Bit(b - 2 > 0 ? b - 2 : b, h / 2, h * 2 / 3, 0, b / 2 + 1); Bit(b, h * 5 / 9, top, 0, b / 2 + 1); Bit(b - 2, h * 5 / 9 + 1, h * 7 / 10, b / 2, b / 2 + 2); Bit(Max(p, hd - 2), top, top + 1, 0, b / 2); Bit(hd, top + 1, h, 0, Max(2, hd)); if (h > 18) for (int i = 0; i < b; i += 2) w.Box((cx2 - b) / 2 + i, y + h / 9, z - b / 2 - 1, (cx2 - b) / 2 + i + 1, y + h / 2 - 1, z - b / 2, 0);
        }
        /// <summary>A small round opening with leaves, blind.</summary>
        void Rosette1(Pen w, int cx2, int y, double r) { r = (cx2 & 1) == 0 ? Round(r) : Round(r - 0.5) + 0.5; if (r < 1.5) return; var o = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(3, 2, 1, 1), glass = 1, G = D, M = T, T = T, step = Q < 2 ? new[] { -1 } : new int[0], mull = 1.6 }; int n = r > 9 ? 6 : 4; o.inside = (u, yy) => { double v = yy + 0.5 - o.h, lr = r * 0.44, far = r * 0.48; if (u * u + v * v < Sq(r * 0.3)) return 1; for (int i = 0; i < n; i++) { double q = 2 * PI * i / n; if (Sq(u - far * Sin(q)) + Sq(v - far * Cos(q)) < Sq(lr * (n > 4 ? 0.78 : 0.95))) return 1; } return 3; }; Put(w, cx2, y, o, V(4, 2, 1, 1) + 1); }
        /// <summary>A square frame round a rose; the corners carry little rosettes.</summary>
        void Square(Pen w, int cx, int cy, int r) { int f = V(5, 3, 1, 1), o = V(3, 2, 1, 1); for (int s = 0; s < 4; s++) { if (s < 2) w.Box(cx - r, s == 0 ? cy - r : cy + r - f, -o, cx + r, s == 0 ? cy - r + f : cy + r, 1, T); else w.Box(s == 2 ? cx - r : cx + r - f, cy - r, -o, s == 2 ? cx - r + f : cx + r, cy + r, 1, T); } if (Q > 1) return; double q = (r - f) * 0.13; for (int s = 0; s < 4; s++) Rosette1(w, 2 * (cx + (s % 2 == 0 ? -1 : 1) * (r - f - (int)Ceiling(q) - V(4, 2, 1, 1))), cy + (s < 2 ? -1 : 1) * (r - f - (int)Ceiling(q) - V(4, 2, 1, 1)) - (int)Round(q), q); }
        bool doorIn; int corner, skipFront;
        /// <summary>Round arches on little columns, open or with glass.</summary>
        void Arcade(Pen w, int n, int y, int free, int high, int cnt, int th, bool bell)
        {
            if (Q > 2 && cnt > 1) { cnt = (n & 1) == 0 && free > 5 ? 2 : (n & 1) == 1 && free > 6 ? 3 : 1; if (cnt == 2) { for (int e = 0; e < 2; e++) { int x = n / 2 + (e == 0 ? -2 : 1); w.Box(x, y, 0, x + 1, y + Max(2, high), bell ? th : 1, bell ? (byte)0 : (byte)0); if (!bell) w.Box(x, y, 1, x + 1, y + Max(2, high), 2, G); } return; } }
            int col = V(5, 3, 1, 1), aw = Min(V(24, 12, 5, 2), (free - V(8, 4, 2, 1)) / cnt - col); if (((aw ^ n) & 1) != 0 && (cnt & 1) == 1) aw--; if (aw < 1) return; int pitchX = aw + col; if ((cnt & 1) == 0 && ((pitchX ^ n) & 1) != 0) { if (aw > 1) aw--; pitchX = aw + col; if (((pitchX ^ n) & 1) != 0) pitchX++; } int whole = cnt * pitchX - col, hd = win > 5 ? 2 : 3;
            for (int i = 0; i < cnt; i++) { int cx2 = n + (2 * i - cnt + 1) * pitchX; var o = new Win { r = aw / 2.0, head = hd, back = V(8, 4, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = S, G = G, B = M, M = T, rows = V(12, 6, 0, 0), step = Q == 0 ? new[] { 1, -1 } : new int[0], wedge = Q < 2 ? 9 : 0 }; o.h = Max(1, high - Rise(o.head, o.r, (aw & 1) == 0 ? 0.5 : 0)); if (bell) o.inside = (u, yy) => 0; else if (stained) o.stain = Stain(o.r, 1); Put(w, cx2, y, o, th); }
            for (int i = 1; i < cnt; i++) { int x = (n + (2 * i - cnt) * pitchX - col) / 2; int top = high - Rise(hd, aw / 2.0, (aw & 1) == 0 ? 0.5 : 0); w.Box(x, y, 0, x + col, y + top, th, 0); w.Box(x, y, V(4, 2, 0, 0), x + col, y + top, V(9, 5, 1, 1), T); if (Q < 2) { w.Box(x - 1, y + top - V(5, 3, 0, 0), V(2, 1, 0, 0), x + col + 1, y + top, V(12, 6, 0, 0), T); w.Box(x - 1, y, V(3, 1, 0, 0), x + col + 1, y + V(3, 1, 0, 0), V(10, 6, 0, 0), T); } }
            if (Q < 3) w.Box((n - whole) / 2 - V(4, 2, 1, 0), y - V(3, 2, 1, 0), -V(3, 2, 1, 0), (n + whole) / 2 + V(4, 2, 1, 0), y, V(8, 4, 1, 1), T);
        }
        /// <summary>A bell on its beam.</summary>
        void Bell(double cx, double cz, int y, int room)
        {
            byte c = Mat(g, "Bronze"); int r = V(12, 6, 3, 1), h = V(22, 11, 5, 2); if (room < 2 * r + V(8, 4, 2, 1)) { r = room / 3; h = r * 2; } if (r < 1) return; g.Box((int)(cx - room / 2.0), y, (int)cz - V(3, 2, 1, 1), (int)Ceiling(cx + room / 2.0), y + V(6, 3, 1, 1), (int)cz + V(3, 2, 1, 1), W); for (int i = 0; i < h; i++) { double k = i / (double)h, q = r * (k < 0.12 ? 1 : 0.66 + 0.3 * Pow(1 - k, 2.4)); if (k > 0.85) q *= 0.8; Drum(g, cx, cz, y - h + i, y - h + i + 1, Max(1, q), Q < 2 ? V(3, 2, 1, 1) : 0, 0, c); }
        }
        double tall = 1;
        static readonly string[] Net0 = { "################", "################", "######....######", "#####......#####", "###..........###", "##............##", "##............##", "##............##", "##............##", "###..........###", "#####......#####", "######....######", "################", "################" }, Net1 = { "########", "###..###", "##....##", "#......#", "#......#", "##....##", "###..###", "########" }, Net2 = { "####", "#..#", "#..#", "####" }, Net3 = { "##", "#." };
        /// <summary>A stone or tiled spire. tiers: it is built of pieces, each a little narrower than the one below.</summary>
        void Spire(double cx, double cz, int y, double r, int h, int sides, bool tiers, byte c, byte rib)
        {
            int step = V(34, 17, 8, 4); double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; Func<int, double> size = yy => { double k = yy / (double)h; if (tiers) { int i = yy / step; double q = r * (1 - i * step / (double)h) * (sides == 4 ? 0.97 : 1); int m = yy % step; return Max(least, Round(q) + (m < V(4, 2, 1, 0) && i > 0 && q > V(10, 5, 2, 1) ? V(2, 1, 1, 0) : 0) + (least < 1 ? 0.5 : 0)); } return Max(least, r * (1 - k)); };
            Cap(g, cx, cz, y, h, sides, size, V(6, 3, 2, 1), c, rib, V(1.6, 0.9, 0.6, 0.4)); if (Q < 2 && !tiers) for (int i = 1; i < 6; i++) { int yy = (int)(h * (0.12 + i * 0.16)); double q = size(yy); if (q > V(6, 3, 0, 0)) Cap(g, cx, cz, y + yy, V(3, 2, 1, 1), sides, z => q + 1, 3, rib); }
            // little dormers
            if (Q < 3 && !tiers && sides == 8 && r > V(28, 14, 7, 0)) for (int s = 0; s < 4; s++) for (int k = 0; k < 2; k++) { int yy = (int)(h * (k == 0 ? 0.1 : 0.36)), dwd = V(k == 0 ? 16 : 12, k == 0 ? 8 : 6, 3, 0), dhh = V(k == 0 ? 26 : 20, k == 0 ? 13 : 10, 4, 0); if (Q == 2 && k == 1) continue; double q = size(yy); if (q < dwd * 0.8) continue; int px = (int)Round(cx), pz = (int)Round(cz); var w = g.At(px, 0, pz, s); int z = -(int)Round(q) - 1; if (((dwd ^ (least < 1 ? 1 : 0)) & 1) == 1) dwd++; w.Box(-dwd / 2, y + yy, z, dwd / 2, y + yy + dhh / 2, z + V(12, 6, 3, 0), T); for (int i = 0; i <= dwd / 2; i++) w.Box(-dwd / 2 + i, y + yy + dhh / 2 + i * 2, z - (Q < 2 ? 1 : 0), dwd / 2 - i, y + yy + dhh / 2 + i * 2 + 2, z + V(14, 7, 3, 0), i == dwd / 2 ? T : T); w.Box(-dwd / 4, y + yy + V(4, 2, 1, 0), z, dwd / 4, y + yy + dhh / 2 + V(4, 2, 0, 0), z + V(3, 2, 1, 0), D); }
            Tip(cx, cz, y + h, least);
        }
        void Tip(double cx, double cz, int y, double least, double big = 1) { int a2 = (int)Round(2 * cx), b2 = (int)Round(2 * cz); if (Q > 1 && K != 0) { int px = (int)Floor((a2 - 1) / 2.0), pz = (int)Floor((b2 - 1) / 2.0), up = V(0, 0, 3, 2); g.Box(px, y, pz, px + 1, y + up, pz + 1, g.Get(px, y - 1, pz) != 0 ? g.Get(px, y - 1, pz) : K); y += up; } if (Q < 2 && look != 10) { Ballat(a2, b2, y - V(3, 2, 0, 0), least < 1 ? V(2.5, 1.5, 0, 0) : V(3, 2, 0, 0), B0); y += V(2, 1, 0, 0); } Sign(g, a2, b2, y, big); }
        void Ballat(int cx2, int cz2, int y, double r, byte c) { int n = Max(1, (int)Round(2 * r)); for (int i = 0; i < n; i++) { double v = i + 0.5 - r, k = Sqrt(Max(0, r * r - v * v)); int a = (int)Round(cx2 / 2.0 - k), b = (int)Round(cz2 / 2.0 - k); g.Box(a, y + i, b, cx2 - a, y + i + 1, cz2 - b, c); } }
        /// <summary>An onion on a round or many-sided neck, h high and up to r wide.</summary>
        void Onion(double cx, double cz, int y, double r, int h, int sides, byte c, byte rib)
        {
            double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; Cap(g, cx, cz, y, h, sides, yy => { double k = (yy + 0.5) / h, q = k < 0.34 ? 0.72 + 0.28 * Sin(k / 0.34 * PI / 2) : k < 0.72 ? 0.5 + 0.5 * Cos((k - 0.34) / 0.38 * PI * 0.72) + 0.0 : 0.182 * Pow((1 - k) / 0.28, 1.2) + 0.0; if (k >= 0.34 && k < 0.72) q = Max(q, 0.182); return Max(least, r * q); }, V(5, 3, 2, 1), c, rib, V(1.4, 0.8, 0.4, 0.3)); Tip(cx, cz, y + h, least, r > V(40, 20, 10, 5) ? 1.5 : 1);
        }
        /// <summary>A bell-shaped roof, a lantern on it and a little onion.</summary>
        void BellRoof(double cx, double cz, int y, double r, int sides, bool lantern, byte c)
        {
            double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; int h = (int)(r * 1.5 * tall); double end = lantern ? 0.42 : 0.06; Drum(g, cx, cz, y, y + 1, r * 1.06, 0, sides, c); Cap(g, cx, cz, y, h, sides, yy => { double k = (yy + 0.5) / h, q = k < 0.24 ? 1.06 - 0.16 * Sin(k / 0.24 * PI / 2) : k < 0.7 ? 0.62 + 0.28 * Cos((k - 0.24) / 0.46 * PI / 2) + 0.0 : end + (0.62 - end) * Pow(1 - (k - 0.7) / 0.3, 1.7); return Max(least, r * q); }, V(6, 3, 2, 1), c, c == T ? D : T == c ? D : c, V(1.4, 0.8, 0.4, 0.3)); y += h; if (!lantern) { Tip(cx, cz, y, least); return; }
            double lr = Max(least + V(4, 2, 1, 1), Round(r * 0.36)) + (least < 1 ? 0.5 : 0); if (least < 1) lr = Floor(lr) + 0.5; int lh = (int)(lr * 2.2); Drum(g, cx, cz, y, y + V(4, 2, 1, 1), lr + V(3, 2, 1, 0), 0, sides == 4 ? 8 : sides, T); y += V(4, 2, 1, 1); Drum(g, cx, cz, y, y + lh, lr, V(5, 3, 1, 1), 8, T); if (lr > V(8, 4, 3, 3)) for (int s = 0; s < 8; s++) { double f = 2 * lr * Tan(PI / 8), q = Max(1, Round(f * 0.26)); var o = new Win { r = q, head = 2, back = 1, T = T, inside = (u, yy) => 0 }; o.h = Max(1, lh - V(5, 3, 1, 1) - (int)q - V(4, 2, 1, 1)); PutRound(g, cx, cz, lr, 8, s * PI / 4, y + V(4, 2, 1, 1), o, V(6, 4, 2, 2)); }
            y += lh; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), lr + V(4, 2, 1, 1), 0, 8, T); Onion(cx, cz, y + V(3, 2, 1, 1), lr + V(3, 2, 1, 0), (int)(lr * 3 * tall), 8, c, c);
        }
        /// <summary>An openwork spire: ribs, rings and leaves of stone between them.</summary>
        void Lace(double cx, double cz, int y, double r, int h)
        {
            double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5, rib = V(2.4, 1.3, 0.8, 0.6), th = V(5, 3, 1.5, 1); double[] lvl = new double[24]; int nl = 0; double yy0 = 0; while (yy0 < h * 0.86 && nl < 23) { lvl[nl++] = yy0; yy0 += Max(V(16, 8, 4, 2), r * (1 - yy0 / h) * 0.95); } lvl[nl] = h * 0.86;
            for (int yy = 0; yy < h; yy++)
            {
                double q = Max(least, r * (1 - yy / (double)h)); int k = (int)Ceiling(q * 1.09) + 1; int i = 0; while (i < nl && lvl[i + 1] <= yy) i++; double a = lvl[Min(i, nl)], b = i < nl ? lvl[i + 1] : h, m = (yy - a) / Max(1, b - a); bool ring = i >= nl || yy - a < V(4, 2, 1, 1);
                for (int x = (int)Floor(cx) - k; x <= cx + k; x++) for (int z = (int)Floor(cz) - k; z <= cz + k; z++)
                    {
                        double dx = x + 0.5 - cx, dz = z + 0.5 - cz, d = Off(dx, dz, 8), up = r * (1 - Min(h, yy + 1) / (double)h); if (d > q || d <= Min(q - th, up - 1) && q > th + 1) continue; double A = Abs(dx), C = Abs(dz), edge = Abs(Max(A, C) - (A + C) * 0.70710678) / 0.765; bool on = ring || q < V(9, 5, 3, 2) || edge < rib;
                        if (!on) { double u = Max(A, C) >= (A + C) * 0.70710678 ? Min(A, C) : Abs(A - C) * 0.70710678, hw = q * 0.41421; if (Q < 2) { double p = (b - a) / 2, v = (m - 0.5) * 2 * p, e = u; double lobe = Min(hw, p) * 0.5, off = Min(hw, p) * 0.46; double d1 = Sqrt(Sq(e - off) + v * v), d2 = Sqrt(e * e + Sq(Abs(v) - off)); on = d1 > lobe && d2 > lobe && e * e + v * v > Sq(lobe * 0.6) && (Abs(e) + Abs(v) < Min(hw, p) * 1.5); } else on = false; }
                        if (on) g.Set(x, y + yy, z, T);
                    }
            }
            Tip(cx, cz, y + h, least);
        }
        int th0;
        /// <summary>A dome. style 0: a half ball with ribs and a lantern, 1: an onion, 2: a small dome with a ball.</summary>
        void Domed(double cx, double cz, int y, double r, int sides, double high, int style)
        {
            if (style == 1) { Onion(cx, cz, y, r * 1.12, (int)(r * 2.5 * high), 0, K, K); return; } int h = (int)(r * 1.08 * high); double least = 1, top = style == 0 ? 0.24 : 0.05; Cap(g, cx, cz, y, h, sides, yy => { double k = yy / (double)h; return Max(least, r * Max(top, Sqrt(Max(0, 1 - k * k * (1 - top * top))))); }, V(6, 3, 2, 1), K, sides > 0 ? T : (byte)0, V(1.6, 1, 0.5, 0.4), sides > 0 ? null : (an, yy) => { double w = PI / 4, b = an / w - 0.5; return Q < 3 && Abs(b - Round(b)) * w * r * Sqrt(Max(0.05, 1 - Sq(yy / (double)h))) < V(1.8, 1, 0.6, 0.5) ? T : K; }); y += h - 1; if (style == 2) { Tip(cx, cz, y, 1, 0.8); return; }
            double lr = Max(V(5, 3, 2, 1), Round(r * 0.22)); int lh = (int)(lr * 2.4); Drum(g, cx, cz, y, y + V(4, 2, 1, 1), lr + V(3, 2, 1, 0), 0, 8, T); y += V(4, 2, 1, 1); Drum(g, cx, cz, y, y + lh, lr, V(4, 2, 1, 1), 8, T); if (lr > V(7, 4, 3, 3)) for (int s = 0; s < 8; s++) { var o = new Win { r = Max(1, Round(lr * 0.22)), head = 2, back = 1, T = T, inside = (u, yy) => 0 }; o.h = Max(1, lh - V(5, 3, 1, 1) - (int)o.r); PutRound(g, cx, cz, lr, 8, s * PI / 4, y + V(2, 1, 0, 0), o, V(5, 3, 2, 2)); } y += lh; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), lr + V(3, 2, 1, 1), 0, 8, T); y += V(3, 2, 1, 1); int ch = (int)(lr * 1.9); Cap(g, cx, cz, y, ch, 8, yy => Max(least, (lr + V(2, 1, 0, 0)) * Sqrt(Max(0, 1 - Sq(yy / (double)ch)))), 2, K); Tip(cx, cz, y + ch, 1, r > B(3) ? 1.2 : 0.9);
        }
        /// <summary>How far a place lies from the axis of a bay whose head is round or shaped like a keel.</summary>
        static double Bay(double u, double v, double r, bool keel) { if (v <= 0) return Abs(u); if (!keel) return Sqrt(u * u + v * v); double k = v / r; return Sqrt(u * u + Sq(v * (k < 0.7 ? 1 : 1 - (k - 0.7) * 0.42))) + (k > 0.75 ? Abs(u) * (k - 0.75) * 1.4 : 0); }
        /// <summary>A half column on a wall with a foot and a head.</summary>
        void Rib(Pen w, int cx2, int y0, int y1, int o, int r) { for (int x = -r; x < r; x++) for (int z = 0; z < r; z++) if (Sq(x + 0.5) + Sq(z + 0.5) < r * r) w.Box(cx2 / 2 + x, y0, -o - z - 1, cx2 / 2 + x + 1, y1, -o - z, T); w.Box(cx2 / 2 - r - 1, y0, -o - r - 1, cx2 / 2 + r + 1, y0 + V(6, 3, 1, 1), -o, T); w.Box(cx2 / 2 - r - 1, y1 - V(8, 4, 1, 1), -o - r - 1, cx2 / 2 + r + 1, y1, -o, T); }
        // ---- storeyed buildings: openings, courses, columns, dormers, turrets ----
        /// <summary>How the openings of one storey look; sizes in blocks. frame: 0 none, 1 flat, 2 deep and stepped, 3 long and short blocks, 4 wedge stones. hood: 1 cornice, 2 triangle, 3 segment, 4 round the head, 5 label, 6 2 and 3 in turn, 7 ogee with a flower, 8 fan of stones.
        /// apron: 1 sunk panel, 2 lozenge, 3 brackets under the sill.</summary>
        sealed class Row
        {
            public int head = 2, lights = 1, pic, cols = 2, rows = 2, frame = 1, hood, apron; public double wide = 1.2, high = 2.2, sill = 0.9; public bool key, shut, cross, blind, open;
            public Row With(Action<Row> f) { var r = (Row)MemberwiseClone(); f(r); return r; }
        }
        byte Sash, Shut;
        int[] Outs(string f, string h, string q, string m) => Array.ConvertAll((Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m).ToCharArray(), c => c - '0');
        /// <summary>Twice the middle of bay i of k on a wall n long; the middle bay may be wider by more.</summary>
        static int Mid(int n, int k, int i, int more = 0) { if (i > k - 1 - i) return 2 * n - Mid(n, k, k - 1 - i, more); return i == k - 1 - i ? n : (int)Round((2 * i + 1) * (n - more) / (double)k); }
        /// <summary>The place between the bays i - 1 and i.</summary>
        static int Edge(int n, int k, int i, int more = 0) => 2 * i > k ? n - Edge(n, k, k - i, more) : 2 * i == k ? n / 2 : (int)Round(i * (n - more) / (double)k);
        /// <summary>One window with its frame, sill, hood and what lies under it. y: the sill, gap: the free place round its middle, th: the wall.</summary>
        void Window(Pen w, int cx2, int y, int gap, Row k, int th, bool odd = false)
        {
            int lim = gap > 0 ? Max(1, gap - V(10, 5, 2, 1)) : 9999, n = Min(lim, Max(V(5, 3, 1, 1), (int)Round(k.wide * U))); if (((n ^ cx2) & 1) == 1) n += n > 1 && (n > k.wide * U || n >= lim) ? -1 : 1; double r = n / 2.0, ev = (n & 1) == 0 ? 0.5 : 0; int head = k.head;
            int high = Max(V(6, 3, 2, 1), (int)Round(k.high * U)), lights = Q > 2 ? 1 : Clamp((n + V(2, 1, 1, 1)) / V(9, 5, 3, 9), 1, k.lights); if (Q > 2 && n < 3) head = 0; int up = Rise(head, r, ev); if (up > high * 0.7) { if (head == 3 || head == 4 || head == 6) head = n > 3 ? 2 : 0; up = Rise(head, r, ev); }
            var o = new Win { r = r, head = head, h = Max(1, high - up), back = Max(0, Min(V(6, 3, 1, 1), th - V(2, 1, 1, 1))), glass = V(2, 1, 1, 1), G = k.blind ? Back : G, B = Sash, M = T, T = T, T2 = S, S = T, lights = lights, kind = lights > 1 ? k.pic : 0, mull = Q == 0 ? 2 : 1.1, sill = V(3, 2, 1, 0), so = V(3, 2, 1, 0), sw = V(3, 2, 1, 0), key = k.key && Q < 2 };
            bool room = gap <= 0 || n + V(8, 4, 2, 2) <= gap; if (Q < 2 && !k.blind) { o.frame = 1; if (lights == 1 && k.cols > 1 && n > V(11, 6, 0, 0)) o.cols = n > V(30, 15, 0, 0) ? k.cols + 1 : k.cols; if (k.rows > 0) o.rows = Max(V(5, 4, 0, 0), (high + k.rows) / (k.rows + 1)); }
            o.step = !room || k.frame == 0 ? new int[0] : k.frame == 2 ? Q == 0 ? new[] { 4, 4, 2, -1, -1 } : Q == 1 ? new[] { 2, -1 } : Q == 2 ? new[] { 0 } : new int[0] : k.frame == 4 ? Q == 0 ? new[] { -1, -1, -1, -1 } : Q == 1 ? new[] { -1, -1 } : Q == 2 && n > 2 ? new[] { 0 } : new int[0] : Q == 0 ? new[] { -1, -1, -2 } : Q == 1 ? new[] { -1, -1 } : Q == 2 && n > 2 ? new[] { 0 } : new int[0];
            if (Q == 2 && lights > 1 && n < 14) o.Whole(k.pic > 0 && head > 1 ? 1 : 0); if (k.frame == 4 && Q < 2) o.wedge = head == 1 ? 9 : 11; if (k.blind) o.inside = (u, yy) => 1; else if (k.open) o.inside = (u, yy) => 0; else if (k.cross && Q < 3 && lights > 1) { var pic = o.Copy(); int ty = (int)(o.h * 0.6), tt = V(2, 1, 1, 1); o.inside = (u, yy) => yy >= ty && yy < ty + tt ? 3 : pic.In(u, yy); }
            if (k.open) o.sill = 0; Put(w, cx2, y, o, k.blind ? o.back + 1 : th); int ring = o.step.Length, w2 = n + 2 * ring, a = (cx2 - w2) / 2, b = (cx2 + w2) / 2, top = y + o.Top + ring;
            if (k.frame == 3 && Q < 3 && room) { int hh = V(8, 4, 2, 1); for (int yy = 0, i = 0; yy < o.h; yy += hh, i++) { int far = (i & 1) == 0 ? V(5, 3, 1, 0) : V(1, 0, 0, 0), e = Min(o.h, yy + hh); if (far == 0) continue; w.Box(a - far, y + yy, -V(2, 1, 1, 0), a, y + e, 1, T); w.Box(b, y + yy, -V(2, 1, 1, 0), b + far, y + e, 1, T); } }
            if (k.hood > 0 && (Q < 3 || gap >= 6)) Hood(w, cx2, y, w2, o, k.hood == 6 ? odd ? 3 : 2 : k.hood);
            if (k.apron > 0 && Q < 3 && !k.open) { int hh = Min(B(k.sill) - V(8, 4, 2, 1), V(14, 7, 2, 1)), y1 = y - V(5, 3, 1, 1), y0 = y1 - hh; if (hh >= V(5, 3, 1, 1)) { if (k.apron == 3) { for (int s = 0; s < 2; s++) w.Box(s == 0 ? a : b - V(4, 2, 1, 1), y1 - V(5, 2, 0, 0), -V(2, 1, 1, 1), s == 0 ? a + V(4, 2, 1, 1) : b, y1 + V(2, 1, 1, 0), 1, T); } else { if (Q < 2) w.Box(a, y0, -1, b, y1, 0, T); w.Box(a + V(2, 1, 0, 0), y0 + V(2, 1, 0, 0), Q < 2 ? -1 : 0, b - V(2, 1, 0, 0), y1 - V(2, 1, 0, 0), Q < 2 ? 0 : 1, Q < 2 ? (byte)0 : T); if (k.apron == 2 && Q < 2) for (int i = 0; i < hh / 2 - V(2, 1, 0, 0); i++) w.Box(cx2 / 2 - 2 * i - 1, y0 + V(2, 1, 0, 0) + i, -1, (cx2 + 1) / 2 + 2 * i + 1, y1 - V(2, 1, 0, 0) - i, 0, 0 == i ? T : T); } } }
            if (k.shut && !k.open) { int sw = Max(1, n / 2 + V(0, 0, 0, 0)), room2 = gap > 0 ? (gap - w2) / 2 : 99; sw = Min(sw, room2); if (sw > 0) for (int s = 0; s < 2; s++) { int x0 = s == 0 ? a - sw : b; w.Box(x0, y, -V(2, 1, 1, 1), x0 + sw, y + o.h + (head == 0 ? 0 : up / 2), 0, Shut); if (Q < 2) for (int yy = y + V(3, 2, 0, 0); yy < y + o.h - V(3, 2, 0, 0); yy += V(3, 2, 0, 0)) w.Box(x0 + V(2, 1, 0, 0), yy, -V(2, 1, 0, 0), x0 + sw - V(2, 1, 0, 0), yy + 1, -V(1, 0, 0, 0), 0); } }
        }
        byte Back;
        /// <summary>What crowns a window; w2: its width with the frame.</summary>
        void Hood(Pen w, int cx2, int y, int w2, Win o, int kind)
        {
            int ring = o.step.Length, top = y + o.Top + ring, a = (cx2 - w2) / 2, b = (cx2 + w2) / 2;
            if (kind == 4)
            {
                int e = V(3, 2, 1, 1), low = y + o.h - V(8, 4, 1, 0), ext = (int)Ceiling(o.r) + ring + e + 1; for (int x = (cx2 >> 1) - ext; x <= (cx2 >> 1) + ext; x++) for (int yy = low; yy < top + e + 2; yy++) { double u = x + 0.5 - cx2 / 2.0; int g1 = GapOf(o, u, yy - y, ring + e); if (g1 > ring && g1 <= ring + e) w.Box(x, yy, -V(3, 2, 1, 1), x + 1, yy + 1, 1, T); }
                if (Q < 2) for (int s = 0; s < 2; s++) { int x0 = s == 0 ? a - V(5, 3, 0, 0) : b; w.Box(x0, low - V(4, 2, 0, 0), -V(4, 2, 0, 0), x0 + V(5, 3, 0, 0), low, 1, T); } return;
            }
            if (kind == 5) { int e = V(4, 2, 1, 1), d = V(3, 2, 1, 1), y0 = top + V(2, 1, 0, 0); w.Box(a - e, y0, -d, b + e, y0 + V(3, 2, 1, 1), 1, T); for (int s = 0; s < 2; s++) w.Box(s == 0 ? a - e : b + e - V(3, 2, 1, 1), y0 - V(10, 5, 2, 1), -d, s == 0 ? a - e + V(3, 2, 1, 1) : b + e, y0, 1, T); return; }
            if (kind == 7)
            {
                double r = w2 / 2.0 + V(2, 1, 0, 0); int e = V(3, 2, 1, 1), spring = y + o.h + (o.head == 0 ? 0 : 0); int apex = 0; for (int x = (int)(cx2 / 2.0 - r) - e - 1; x <= cx2 / 2.0 + r + e; x++) { double d = Abs(x + 0.5 - cx2 / 2.0); if (d > r) continue; int t0 = Rise(6, r, d), t1 = Rise(6, r, d, e); int nx = Rise(6, r, Min(r, d + 1)); w.Box(x, spring + Min(t0, nx), -V(3, 2, 1, 1), x + 1, spring + t1, 1, T); apex = Max(apex, spring + t1); }
                int p = (cx2 & 1) == 0 ? 2 : 1, x0 = (cx2 - p) / 2; w.Box(x0, apex, -V(3, 2, 1, 1), x0 + p, apex + V(8, 4, 1, 1), V(0, 0, 0, 0), T); if (Q < 2) { w.Box(x0 - V(2, 1, 0, 0), apex + V(3, 2, 0, 0), -V(4, 2, 0, 0), x0 + p + V(2, 1, 0, 0), apex + V(6, 3, 0, 0), 0, T); } return;
            }
            if (kind == 8)
            {
                int hh = V(11, 6, 2, 1), y0 = y + o.h, cnt = Max(5, w2 / V(7, 4, 2, 2) | 1); if (o.head != 0) return; for (int yy = 0; yy < hh; yy++) { double wide = w2 / 2.0 - ring + yy * 0.45; for (int x = (int)(cx2 / 2.0 - wide); x < cx2 / 2.0 + wide; x++) { double u = (x + 0.5 - cx2 / 2.0) / wide; int i = (int)Floor((u + 1) / 2 * cnt); bool mid = i == cnt / 2; w.Box(x, y0 + yy, -(mid ? V(3, 2, 1, 1) : V(1, 1, 0, 0)), x + 1, y0 + yy + 1, 1, (i & 1) == 0 ? T : S); } }
                if (Q < 2) w.Box(cx2 / 2 - V(4, 2, 0, 0), y0 + hh, -V(3, 2, 0, 0), (cx2 + 1) / 2 + V(4, 2, 0, 0), y0 + hh + V(2, 1, 0, 0), 1, T); return;
            }
            // a cornice on two brackets, with a triangle or a segment on it
            int f = top + V(4, 2, 0, 0); if (Q < 2) { w.Box(a, top, -1, b, f, 1, T); for (int s = 0; s < 2; s++) { int x0 = s == 0 ? a : b - V(5, 3, 0, 0); w.Box(x0, f - V(9, 4, 0, 0), -V(3, 2, 0, 0), x0 + V(5, 3, 0, 0), f, 1, T); } } var outs = Outs("2344", "23", "1", "1"); for (int i = 0; i < outs.Length; i++) { int e = Q < 2 ? i + 1 : 1; w.Box(a - e, f + i, -outs[i], b + e, f + i + 1, 1, T); }
            if (kind < 2) return; f += outs.Length; int ext2 = Q < 2 ? outs.Length : 1; double half = w2 / 2.0 + ext2; int rise = Max(1, (int)(half * (kind == 2 ? 0.5 : 0.42))), rim = V(4, 2, 1, 1); for (int x = a - ext2; x < b + ext2; x++) { double d = Abs(x + 0.5 - cx2 / 2.0) / half; int hh = kind == 2 ? (int)Round(rise * (1 - d) + 0.5) : (int)Round(rise * Sqrt(Max(0, 1 - d * d)) + 0.4), inner = Max(0, hh - rim); if (inner > 0) w.Box(x, f, -V(1, 1, 0, 0), x + 1, f + inner, 1, S); w.Box(x, f + inner, -outs[outs.Length - 1], x + 1, f + hh, 1, T); }
            if (Q == 0 && rise > 9) w.Box(cx2 / 2 - 2, f, -3, (cx2 + 1) / 2 + 2, f + 5, 1, T);
        }
        /// <summary>The number of the ring round an opening, also beyond the rings it has.</summary>
        static int GapOf(Win o, double u, int y, int most) { double d = Abs(u); int g = Max(0, (int)Ceiling(d - o.r)); if (y < o.h) return g; for (; g <= most; g++) if (y - o.h < Rise(o.head, o.r, d, g)) return g; return 99; }
        /// <summary>A row of windows along a wall n long. skip: bays left out.</summary>
        void Line(Pen w, int n, int k, int y, Row r, int th, Func<int, bool> skip = null, int more = 0) { if (r == null) return; for (int i = 0; i < k; i++) if (skip == null || !skip(i)) Window(w, Mid(n, k, i, more), y + (r.sill == 0 ? 0 : Max(1, B(r.sill))), Edge(n, k, i + 1, more) - Edge(n, k, i, more), r, th, (Min(i, k - 1 - i) & 1) == 1); }
        /// <summary>A course round a building whose top lies at y. kind: 0 string course, 1 moulded, 2 great cornice on blocks, 3 row of little arches, 4 teeth.</summary>
        void Course(Plan p, int y, int kind, byte c)
        {
            var o = kind == 0 ? Outs("1232", "12", "1", "1") : kind == 1 ? Outs("112344", "1223", "1", "1") : kind == 2 ? Outs("116788", "144", "2", "1") : kind == 3 ? Outs("345", "23", "1", "1") : Outs("13455", "123", "1", "1"); y -= o.Length; if (kind == 2 && Q < 3) p.Frieze(g, y - V(4, 2, 1, 0), 1, V(5, 3, 1, 0), c, Q == 0 ? new[] { "######......", "######......", "######......", "######......", ".####.......", "..##........" } : Q == 1 ? new[] { "###...", "###...", ".#...." } : new[] { "#." });
            if (kind == 4 && Q < 2) p.Frieze(g, y - V(3, 2, 0, 0), 1, V(3, 1, 0, 0), c, Q == 0 ? new[] { "###..", "###..", "###.." } : new[] { "##.", "##." }); if (kind == 3 && Q < 3) p.Frieze(g, y - V(6, 4, 1, 0), 1, V(3, 2, 1, 0), c, Q == 0 ? win > 5 ? Round0 : Pointed0 : Q == 1 ? win > 5 ? Round1 : Pointed1 : new[] { "#." }); p.Band(g, y, c, o);
        }
        /// <summary>Joints pressed into the stones of a wall.</summary>
        void Rustic(Pen w, int n, int y0, int y1) { if (Q > 1) return; int h = V(10, 5, 0, 0), l = V(24, 12, 0, 0); for (int y = y0, i = 0; y < y1; y += h, i++) { for (int x = 0; x < n; x++) if (w.Get(x, y, 0) == S && w.Get(x, y, -1) == 0) w.Set(x, y, 0, 0); for (int x = n / 2 % l + ((i & 1) == 0 ? 0 : l / 2) - l; x < n; x += l) for (int yy = y; yy < Min(y1, y + h); yy++) if (x >= 0 && w.Get(x, yy, 0) == S && w.Get(x, yy, -1) == 0) w.Set(x, yy, 0, 0); } }
        /// <summary>What stands between two bays; x: the middle, clip: the corner of the wall it may not pass (0 or n). kind: 1 flat strip, 2 pilaster, 3 Gothic shaft with a figure, 4 half column, 5 buttress, 6 strip of blocks.</summary>
        void Pier(Pen w, int n, int x, int y0, int y1, int kind, bool figure = true)
        {
            int wide = V(12, 6, 2, 2), a = x - wide / 2, b = a + wide; bool low = a < 0, high = b > n; if (low) { a = 0; b = V(9, 5, 2, 1); } if (high) { b = n; a = n - V(9, 5, 2, 1); } if (y1 - y0 < V(12, 6, 3, 2)) return; bool end = low || high;
            void Bit(int e0, int ya, int e1, int yb, int o) { int xa = low ? -o : a - e0, xb = high ? n + o : b + e1; w.Box(xa, ya, -o, xb, yb, 0, T); }
            switch (kind)
            {
                case 1: Bit(0, y0, 0, y1, V(3, 1, 1, 1)); if (Q < 2) { Bit(1, y0, 1, y0 + V(6, 3, 0, 0), V(4, 2, 0, 0)); Bit(1, y1 - V(5, 2, 0, 0), 1, y1, V(4, 2, 0, 0)); } break;
                case 2: { int o = V(4, 2, 1, 1); Bit(0, y0, 0, y1, o); if (Q > 2) break; Bit(V(2, 1, 0, 0), y0, V(2, 1, 0, 0), y0 + V(6, 3, 1, 0), o + V(2, 1, 0, 0)); int c = V(12, 6, 2, 1); Bit(V(1, 1, 0, 0), y1 - c, V(1, 1, 0, 0), y1 - c + V(3, 1, 0, 0), o + 1); if (Q == 0) { Bit(1, y1 - 7, 1, y1 - 3, o + 1); if (!end) for (int s = 0; s < 2; s++) { int q = s == 0 ? a - 2 : b - 3; w.Box(q, y1 - 8, -o - 2, q + 5, y1 - 3, 0, T); w.Box(q + 2, y1 - 6, -o - 2, q + 3, y1 - 5, -o - 1, 0); } if (!end) for (int i = 2; i < wide - 2; i += 3) w.Box(a + i, y0 + 10, -o, a + i + 2, y1 - c - 3, -o + 1, 0); } Bit(V(2, 1, 1, 0), y1 - V(3, 2, 1, 0), V(2, 1, 1, 0), y1, o + V(2, 1, 0, 0)); break; }
                case 3:
                    {
                        int o = V(3, 1, 1, 1), o2 = V(6, 3, 1, 1); Bit(0, y0, 0, y1, o); if (Q > 1) { if (Q == 2 && !end) w.Box(x - 1, y0, -2, x + 1, y1, 0, T); break; } int e = V(3, 1, 0, 0); if (!end) { w.Box(a + e + 1, y0, -o2, b - e - 1, y1, 0, T); w.Box(a + e, y0, -o2 + 1, b - e, y1, 0, T); } else Bit(-e, y0, -e, y1, o2 - 1);
                        Bit(1, y0, 1, y0 + V(9, 5, 0, 0), o2 + 1); Bit(0, y0 + V(9, 5, 0, 0), 0, y0 + V(11, 6, 0, 0), o2); int hh = y1 - y0; if (end || !figure || hh < V(70, 35, 0, 0)) break; int fh = V(30, 15, 0, 0), yf = y0 + (int)(hh * 0.4);
                        w.Box(a + e, yf, -o2, b - e, yf + fh + V(3, 2, 0, 0), -o + V(1, 0, 0, 0), 0); w.Box(a, yf - V(5, 3, 0, 0), -o2 - V(3, 1, 0, 0), b, yf, 0, T); w.Box(a + 1, yf - V(9, 5, 0, 0), -o2 - 1, b - 1, yf - V(5, 3, 0, 0), 0, T); Saint(w, 2 * x, yf, -o, fh, S == T ? T : S);
                        int yc = yf + fh + V(3, 2, 0, 0); w.Box(a - 1, yc, -o2 - V(4, 2, 0, 0), b + 1, yc + V(3, 2, 0, 0), 0, T); for (int i = 0; i < wide / 2 + 1; i++) w.Box(a - 1 + i, yc + V(3, 2, 0, 0) + i * 2, -o2 - V(4, 2, 0, 0) + i / 2, b + 1 - i, yc + V(5, 4, 0, 0) + i * 2, 0, T); break;
                    }
                case 4: if (end || Q > 2) { Bit(0, y0, 0, y1, V(4, 2, 1, 1)); break; } if (Q == 2) { w.Box(x - 1, y0, -2, x + 1, y1, 0, T); w.Box(x - 1, y1 - 1, -2, x + 1, y1, 0, T); break; } Bit(0, y0, 0, y1, V(1, 1, 0, 0)); Rib(w, 2 * x, y0, y1, V(1, 1, 0, 0), V(5, 3, 1, 1)); break;
                case 5: Buttress(w, a, b, y0, S, D, Q > 1 ? 1 : 2, Q > 1 ? 0 : 1, V(3, 2, 1, 1), (y0 + (y1 - y0) * 3 / 5, V(18, 9, 4, 2)), (y1 - V(14, 7, 3, 1), V(10, 5, 2, 1))); break;
                case 6: { int hh = V(12, 6, 3, 2); for (int y = y0, i = 0; y < y1; y += hh, i++) { int e = (i & 1) == 0 ? V(3, 1, 0, 0) : 0; int o = V(3, 2, 1, 1), t1 = Min(y1, y + hh - V(1, 1, 0, 0)); Bit(e, y, e, t1, o); } break; }
            }
        }
        static readonly string[] Bal0 = { "######", "######", ".####.", "..##..", "..##..", ".####.", ".####.", ".####.", ".####.", "..##..", ".####.", "######", "######" }, Bal1 = { "###", ".#.", "###", "###", ".#.", "###" }, Bal2 = { "##", "#.", "##" }, Bal3 = { "##", "#." };
        int RailHigh => V(16, 8, 4, 2);
        /// <summary>A balustrade from x0 to x1, its outer face at z; net: openwork instead of balusters; posts: at both ends and at every so many voxels.</summary>
        void Balusters(Pen w, int x0, int x1, int y, int z, byte c, bool net = false, int every = 0, bool ends = true)
        {
            if (x1 - x0 < 1) return; int th = V(5, 3, 1, 1), h = RailHigh; var pat = net ? Q == 0 ? Net0 : Q == 1 ? Net1 : Q == 2 ? Net2 : Net3 : Q == 0 ? Bal0 : Q == 1 ? Bal1 : Q == 2 ? Bal2 : Bal3; Rail(w, x0, x1, y, z, z + th, c, pat); w.Box(x0, y + pat.Length, z - V(1, 1, 0, 0), x1, y + h, z + th + V(1, 1, 0, 0), c); if (net && pat.Length > h - 1) w.Box(x0, y + pat.Length - 1, z - V(1, 1, 0, 0), x1, y + h + V(0, 1, 0, 0), z + th + V(1, 1, 0, 0), c);
            int pw = V(8, 4, 1, 1), o = V(1, 1, 0, 0); void Post(int x) { w.Box(x, y, z - o, x + pw, y + h + V(1, 1, 0, 0), z + th + o, c); w.Box(x - o, y + h + V(1, 1, 0, 0), z - 2 * o, x + pw + o, y + h + V(3, 2, 0, 0), z + th + 2 * o, c); } if (ends) { Post(x0); Post(x1 - pw); } if (every > 0) { int m = Max(1, (int)Round((x1 - x0) / (double)every)); for (int i = 1; i < m; i++) Post(Edge(x1 - x0, m, i) + x0 - pw / 2); }
        }
        /// <summary>A column; r: half its thickness at the foot. order: 0 Tuscan, 1 Doric with flutes, 2 Ionic, 3 Corinthian, 4 round Gothic pier, 5 wooden post.</summary>
        void Column(Pen w, double cx, double cz, int y0, int y1, double r, int order, byte c)
        {
            if (r < V(3, 2, 1.4, 1.4)) { int n = Max(1, (int)Round(2 * r)), a = (int)Round(cx - n / 2.0), b = (int)Round(cz - n / 2.0); w.Box(a, y0, b, a + n, y1, b + n, c); if (Q < 2 && y1 - y0 > 6) { w.Box(a - 1, y0, b - 1, a + n + 1, y0 + 1, b + n + 1, c); w.Box(a - 1, y1 - 1, b - 1, a + n + 1, y1, b + n + 1, c); } return; }
            void Sq4(double h, int a, int b) { w.Box((int)Round(cx - h), a, (int)Round(cz - h), (int)Round(cx + h), b, (int)Round(cz + h), c); } int k = (int)Ceiling(r) + 1;
            if (order == 5) { Sq4(r, y0, y1); if (Q < 2) { Sq4(r + 1, y0, y0 + V(6, 3, 0, 0)); Sq4(r + V(3, 1, 0, 0), y1 - V(3, 2, 0, 0), y1); } return; }
            if (Q > 1) { Drum(w, cx, cz, y0, y1, r, 0, 0, c); Sq4(r + (Q == 2 ? 0.5 : 0), y0, y0 + 1); Sq4(r + (Q == 2 ? 0.5 : 0), y1 - 1, y1); return; }
            int fb = V(6, 3, 0, 0), ch = order == 3 ? V(16, 8, 0, 0) : order == 2 ? V(9, 5, 0, 0) : V(7, 4, 0, 0); Sq4(r + V(3, 1.5, 0, 0), y0, y0 + V(3, 1, 0, 0)); Drum(w, cx, cz, y0 + V(3, 1, 0, 0), y0 + V(5, 2, 0, 0), r + V(2, 1, 0, 0), 0, 0, c); Drum(w, cx, cz, y0 + V(5, 2, 0, 0), y0 + fb, r + V(1, 0.5, 0, 0), 0, 0, c);
            int len = y1 - ch - y0 - fb; for (int i = 0; i < len; i++) { double q = r * (1 - 0.16 * Pow(i / (double)Max(1, len), 1.6)); int e = i + 1; while (e < len && Abs(r * (1 - 0.16 * Pow(e / (double)len, 1.6)) - q) < 0.12) e++; for (int x = (int)Floor(cx) - k; x <= cx + k; x++) for (int z = (int)Floor(cz) - k; z <= cz + k; z++) { double dx = x + 0.5 - cx, dz = z + 0.5 - cz, d = Sqrt(dx * dx + dz * dz); if (d > q) continue; if (order > 0 && order < 4 && Q == 0 && r > 5 && d > q - 1 && (int)Floor((Atan2(dx, dz) / PI + 1) * 10 + 0.25) % 2 == 0 && i > 1 && i < len - 2) continue; w.Box(x, y0 + fb + i, z, x + 1, y0 + fb + e, z + 1, c); } i = e - 1; }
            int yc = y1 - ch; Drum(w, cx, cz, yc - V(3, 2, 0, 0), yc - V(2, 1, 0, 0), r + 0.4, 0, 0, c); double tr = r * 0.84;
            if (order == 3) { for (int i = 0; i < ch - V(3, 2, 0, 0); i++) { double f = i / (double)ch, q = tr + V(3.5, 1.8, 0, 0) * Pow(f, 1.4); int tier = V(5, 3, 0, 0); bool lip = i % tier >= tier - V(2, 1, 0, 0); Drum(w, cx, cz, yc + i, yc + i + 1, q + (lip ? V(1.4, 0.8, 0, 0) : 0), 0, lip ? 8 : 0, c); } Sq4(tr + V(4.5, 2.5, 0, 0), y1 - V(3, 2, 0, 0), y1); return; }
            if (order == 2) { Drum(w, cx, cz, yc, y1, tr, 0, 0, c); Drum(w, cx, cz, yc + V(2, 1, 0, 0), y1 - V(2, 1, 0, 0), tr + 1, 0, 0, c); double vr = V(3.2, 1.8, 0, 0); for (int s = -1; s < 2; s += 2) for (int x = -4; x < 5; x++) for (int y = -4; y < 5; y++) { double d = Sqrt(x * x + y * y); if (d > vr) continue; int px = (int)Floor(cx + s * (tr + V(2, 1, 0, 0))) + x, py = y1 - V(5, 3, 0, 0) + y; bool eye = Q == 0 && d > 1 && d < 2; w.Box(px, py, (int)Round(cz - tr) - 1 + (eye ? 1 : 0), px + 1, py + 1, (int)Round(cz + tr) + 1 - (eye ? 1 : 0), c); } Sq4(tr + V(3, 1.6, 0, 0), y1 - V(2, 1, 0, 0), y1); return; }
            Drum(w, cx, cz, yc, y1, tr, 0, 0, c); Drum(w, cx, cz, yc + V(1, 1, 0, 0), yc + V(2, 2, 0, 0), tr + 1, 0, 0, c); Drum(w, cx, cz, yc + V(2, 2, 0, 0), yc + V(4, 3, 0, 0), tr + V(2, 1, 0, 0), 0, order == 4 ? 8 : 0, c); Sq4(tr + V(3, 1.6, 0, 0), y1 - V(3, 1, 0, 0), y1);
        }
        /// <summary>A gable triangle standing on a cornice from x0 to x1: z0 its face, z1 how far back it goes, rise its height.</summary>
        void Triangle(Pen w, int x0, int x1, int y, int z0, int z1, int rise, bool figure)
        {
            int n = x1 - x0, rim = V(6, 3, 1, 1), o = V(3, 2, 0, 0); for (int x = 0; x < n; x++) { int e = Min(x, n - 1 - x), h = Max(1, (int)Round(rise * (e + 1.0) / (n / 2.0))), inner = Max(0, h - rim - (int)Ceiling(rise / (n / 2.0))); w.Box(x0 + x, y, z0 + V(3, 2, 1, 0), x0 + x + 1, y + inner, z1, S); w.Box(x0 + x, y + inner, z0 - o, x0 + x + 1, y + h, z1, T); if (Q < 2 && inner > 0 && e % V(6, 3, 0, 0) < V(3, 2, 0, 0)) w.Box(x0 + x, y + inner - V(3, 1, 0, 0), z0, x0 + x + 1, y + inner, z1, T); }
            if (!figure || Q > 2) return; double r = rise * 0.27; if (r < 1.5) return; int cy = y + (int)(rise * 0.36), cx2 = x0 + x1; for (int x = (int)(cx2 / 2.0 - r * 2.4) - 1; x <= cx2 / 2.0 + r * 2.4; x++) for (int yy = (int)(cy - r) - 1; yy <= cy + r; yy++) { double u = x + 0.5 - cx2 / 2.0, v = yy + 0.5 - cy, d = Sqrt(u * u + v * v); bool shield = d < r * 0.62, wreath = d < r && d > r * 0.72, leaf = Q < 2 && Abs(u) > r && Abs(v + r * 0.3 - (Abs(u) - r) * 0.35) < r * 0.24 * (1.6 - (Abs(u) - r) / r); if (shield || wreath || leaf) w.Box(x, yy, z0 + V(1, 1, 0, 0), x + 1, yy + 1, z0 + V(3, 2, 1, 0) + 1, T); }
        }
        /// <summary>A dormer on the roof behind the wall w. from: how far behind the face of the wall it stands (0: the wall itself goes up); yb: the foot of the roof, lift its height by the distance from the eaves, over: how far these stand out.
        /// kind: 0 gable, 1 hipped, 2 sloping, 3 round, 4 stepped stone gable, 5 curved, 6 volutes, 7 steep and pointed, 8 bell-shaped stone gable.</summary>
        void Dormer(Pen w, int cx2, int wide, int wallH, int from, int yb, int eaves, Func<int, int> lift, int kind, Row k, byte wall, byte cover, int rowsOf = 1, double steep = 1.2)
        {
            if (((wide ^ cx2) & 1) == 1) wide++; int a = (cx2 - wide) / 2, b = a + wide, ft = from == 0 ? t : V(6, 3, 2, 1), ct = V(4, 2, 1, 1), o = V(3, 2, 1, 0), th = V(4, 2, 1, 1), base0 = from == 0 ? yb : yb + lift(from + eaves) - 1; bool stone = kind > 3 && kind != 7; double half = wide / 2.0 + (stone ? 0 : o); double pk = kind == 7 ? 2.2 : steep;
            int Top0(int x, int z) { double d = Abs(x + 0.5 - cx2 / 2.0), e = half - d; switch (kind) { case 1: return wallH + (int)(Min(e, z + o + 1) * 0.9) + th; case 2: return wallH + V(6, 3, 1, 1) + (int)((z + o) * 0.3) + th; case 3: return wallH + (int)Round(half * 0.8 * Sqrt(Max(0, 1 - Sq(d / half)))) + th; default: return wallH + (int)(e * pk) + th; } }
            int most = 0; for (int x = a; x < b; x++) most = Max(most, Top0(x, kind == 1 || kind == 2 ? 40 : 0)); int cap = yb + lift(9999) - 1; double pf = pk; if (stone && base0 + most > cap) { int low3 = V(8, 4, 2, 1); pk = Max(0.4, (cap - base0 - wallH - th) / half); if (base0 + wallH + (int)(half * pk) + th > cap) { wallH = Max(low3, cap - base0 - th - (int)(half * pk)); pk = Max(0, Min(pk, (cap - base0 - wallH - th) / half)); } most = 0; for (int x = a; x < b; x++) most = Max(most, Top0(x, 0)); } else if (base0 + most > cap) { int less = base0 + most - cap; if (wallH - less < V(14, 7, 3, 1)) return; wallH -= less; most -= less; } int limit = 4 * wide + B(4) * 4;
            for (int z = from - (stone ? 0 : o); z < from + limit; z++)
            {
                int rb = from == 0 && z < 0 ? base0 : yb + lift(z + eaves); if (rb >= base0 + most && z > from + ft) break; for (int x = a - (stone ? 0 : o); x < b + (stone ? 0 : o); x++)
                    {
                        int h = base0 + Top0(x, z - from), edge = Min(x - a, b - 1 - x); bool cheek = edge >= 0 && edge < ct; if (edge >= ct && z >= from + ft && h - th > base0) w.Box(x, base0, z, x + 1, h - th, z + 1, 0); if (cheek && z >= from && h - th > rb - 3) w.Box(x, Max(base0 - V(6, 3, 1, 1), rb - V(8, 4, 2, 1)), z, x + 1, h - th, z + 1, wall); int lo = Max(h - th - (kind == 7 ? 1 : 0), rb - 1); if (h > lo) w.Box(x, lo, z, x + 1, h, z + 1, cover);
                    }
            }
            // the front
            int[] top; if (stone) { int rise = (int)(wide / 2.0 * pf) + th + V(3, 2, 1, 1); top = Gable(kind == 4 ? 1 : kind == 5 ? 5 : kind == 6 ? 6 : 4, wide, (int)(rise * (kind == 4 ? 1 : 1.08)), Max(3, wide / V(12, 6, 3, 2) / 2 + 1)); for (int x = 0; x < wide; x++) top[x] = Max(top[x], Top0(a + x, 0) - wallH + (kind == 4 ? 0 : 1)); var q = w.At(a, 0, from); q.Box(0, base0 - V(4, 2, 1, 1) * (from == 0 ? 0 : 1), 0, wide, base0 + wallH, ft, wall); Raise(q, top, base0 + wallH, 0, ft, wall, T, V(4, 2, 1, 1), V(2, 1, 0, 0), kind == 4); if (Q < 3 && kind != 4) { Ballat2(q, wide, ft, base0 + wallH + top[wide / 2]); } }
            else for (int x = a; x < b; x++) { int h = base0 + Top0(x, 0) - th; w.Box(x, base0 - V(4, 2, 1, 1), from, x + 1, h, from + ft, wall); if (Q < 2 && kind != 2) w.Box(x, h - V(3, 2, 0, 0), from - 1, x + 1, h, from, T); }
            if (k == null) return; int y0 = base0 + (from == 0 ? V(4, 2, 1, 0) : V(5, 3, 1, 1)); int room = wallH + (kind == 1 || kind == 2 ? 0 : kind == 3 ? (int)(wide * 0.18) : (int)(wide * 0.3 * Min(1.4, pk))) - V(10, 5, 2, 1); int each = room / rowsOf; for (int i = 0; i < rowsOf; i++) { var r = k.With(q => { q.high = Min(k.high, Max(V(5, 3, 1, 1), each - V(6, 3, 1, 0)) / (double)U); q.wide = Min(k.wide, (wide - 2 * ct - V(8, 4, 1, 0)) / (double)U); }); Window(w.At(0, 0, from), cx2, y0 + i * each, wide, r, ft); }
        }
        void Ballat2(Pen q, int wide, int ft, int y) { int c2 = wide, p = (c2 & 1) == 0 ? 2 : 1; if (Q > 1) { q.Box((c2 - p) / 2, y, ft / 2, (c2 + p) / 2, y + 1, ft / 2 + 1, T); return; } q.Box((c2 - p) / 2 - 1, y, ft / 2 - 2 + (Q == 1 ? 1 : 0), (c2 + p) / 2 + 1, y + V(3, 2, 0, 0), ft / 2 + 2 - (Q == 1 ? 1 : 0), T); double r = V(3, 1.5, 0, 0) + (p == 1 ? 0.5 : 0); int n = (int)Round(2 * r); for (int i = 0; i < n; i++) { double v = i + 0.5 - r, e = Max(0.5, Sqrt(Max(0, r * r - v * v))); q.Box((int)Round(c2 / 2.0 - e), y + V(3, 2, 0, 0) + i, (int)Round(ft / 2.0 - e), (int)Round(c2 / 2.0 + e), y + V(3, 2, 0, 0) + i + 1, (int)Round(ft / 2.0 + e), T); } }
        /// <summary>A little round (0) or eight-sided tower on a wall or at a corner; hangs: on a stepped foot that starts at y0. top: 0 cone, 1 onion, 2 bell, 3 battlements, 4 openwork spire, 5 slender spire, 6 dome.</summary>
        void Turret(double cx, double cz, double r, int sides, int y0, int y1, bool hangs, int top, Row k, int[] levels, byte wall, byte cover, Func<double, bool> free = null)
        {
            int foot = hangs ? (int)(r * 1.15) : 0; for (int i = 0; i < foot; i++) { double q = r * Sqrt((i + 1.0) / foot); if (Q == 0) q = Round(q / 2) * 2; Drum(g, cx, cz, y0 + i, y0 + i + 1, Max(1, Min(r, q)), 0, sides, i > foot - V(4, 3, 2, 2) ? T : wall); } int yb = y0 + foot; if (hangs) Drum(g, cx, cz, yb, yb + V(4, 2, 1, 1), r + V(2, 1, 0, 0), 0, sides, T); Drum(g, cx, cz, yb, y1, r, 0, sides, wall); if (r > V(14, 8, 5, 4)) Drum(g, cx, cz, yb + V(4, 2, 1, 1), y1, r - V(6, 3, 2, 1), 0, sides, 0);
            foreach (int y in levels) if (y > yb + V(8, 4, 2, 1) && y < y1 - V(8, 4, 2, 1)) { Drum(g, cx, cz, y - V(3, 2, 1, 1), y, r + V(2, 1, 1, 0), V(5, 3, 2, 1), sides, T); } Drum(g, cx, cz, y1 - V(5, 3, 1, 1), y1, r + V(3, 2, 1, 1), 0, sides, T);
            if (k != null && r > V(9, 5, 3, 2)) { int m = sides == 0 ? r > V(20, 11, 6, 9) ? 8 : 4 : 8; double face = sides == 0 ? 2 * PI * r / m : 2 * r * Tan(PI / 8); for (int i = -1; i < levels.Length; i++) { int a = i < 0 ? yb : levels[i], b = i + 1 < levels.Length ? levels[i + 1] : y1; if (i < 0 && levels.Length > 0 && levels[0] <= yb + 2) continue; a = Max(a, yb); if (a >= y1 - V(16, 8, 4, 2)) break; b = Min(b, y1); int high = Min((int)(k.high * U), b - a - V(20, 10, 4, 2)); if (high < V(8, 4, 2, 1)) continue; for (int s = 0; s < m; s++) { double an = s * 2 * PI / m; if (free != null && !free(an)) continue; int n = Max(1, (int)Round(Min(k.wide * U, face * 0.62))); if (((n ^ (int)Round(2 * cx)) & 1) == 1 && (s & 1) == 0) n = Max(1, n - 1); double wr = n / 2.0; int head = n < 3 ? 0 : k.head, up = Rise(head, wr, (n & 1) == 0 ? 0.5 : 0); var o = new Win { r = wr, head = head, h = Max(1, high - up), back = V(4, 2, 1, 1), glass = 1, G = k.open ? (byte)0 : G, B = Sash, M = T, T = T, T2 = S, S = T, step = Q == 0 ? new[] { -1, -1 } : Q == 1 ? new[] { -1 } : new int[0], rows = V(12, 6, 0, 0) }; if (k.open) o.inside = (u, yy) => 0; if (r <= V(14, 8, 5, 4)) o.back = 1; PutRound(g, cx, cz, r, sides, an, a + V(10, 5, 2, 1), o, V(6, 3, 2, 1)); } } }
            Crowned(cx, cz, r, sides, y1, top, cover);
        }
        /// <summary>The roof of a round or eight-sided tower.</summary>
        void Crowned(double cx, double cz, double r, int sides, int y, int top, byte cover)
        {
            double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; byte was = K; K = cover; switch (top)
            {
                case 1: Onion(cx, cz, y, r * 1.16, (int)(r * 2.9 * tall), sides, cover, cover); break;
                case 2: BellRoof(cx, cz, y, r * 1.12, sides, r > V(18, 9, 5, 4), cover); break;
                case 3: { double o = r + V(3, 2, 1, 1); Drum(g, cx, cz, y, y + V(12, 6, 2, 1), o, V(6, 3, 1, 1), sides, S); int m = Max(4, (int)Round(2 * PI * o / V(22, 11, 5, 3)) / 2 * 2), k = (int)o + 2; for (int x = (int)cx - k; x <= cx + k; x++) for (int z = (int)cz - k; z <= cz + k; z++) { double dx = x + 0.5 - cx, dz = z + 0.5 - cz, d = Off(dx, dz, sides); if (d > o || d <= o - V(6, 3, 1, 1)) continue; double f = (Atan2(dx, dz) / (2 * PI) + 1) * m + 0.25; if (f - Floor(f) < 0.58) g.Box(x, y + V(12, 6, 2, 1), z, x + 1, y + V(26, 13, 4, 2), z + 1, S); } break; }
                case 4: Drum(g, cx, cz, y, y + V(3, 2, 1, 1), r + V(2, 1, 0, 0), 0, 8, T); Lace(cx, cz, y + V(3, 2, 1, 1), r, (int)(r * 5 * tall)); break;
                case 5: Drum(g, cx, cz, y, y + 1, r + V(4, 2, 1, 0), 0, sides, cover); Spire(cx, cz, y, r + V(3, 2, 0, 0), (int)(r * 5.2 * tall), sides, false, cover, cover); break;
                case 6: Domed(cx, cz, y, r, sides, tall, 2); break;
                default: { int h = (int)(r * 2.6 * tall), run = V(4, 2, 1, 1); double o = r + V(5, 3, 1, 1); Drum(g, cx, cz, y, y + 1, o, 0, sides, cover); Cap(g, cx, cz, y, h, sides, yy => { double q = 1 - yy / run * run / (double)h; return Max(least, o * q); }, V(5, 3, 2, 1), cover); Tip(cx, cz, y + h, least, 0.8); break; }
            }
            K = was;
        }
        /// <summary>A bay window hanging on a wall: many-sided (8) or straight (4). half: half its width in voxels, y0: its floor, levels: floors above, y1: its top. roof: 0 sloping, 1 balustrade, 2 pointed.</summary>
        void Oriel(Pen w, int cx2, int half, int deep, int sides, int y0, int[] levels, int y1, Row k, int roof, byte wall, byte cover, bool stands = false)
        {
            int m = half + B(2), cx = cx2 / 2; double r = half; var p = new Plan(cx - m, -deep - B(1), cx + m, B(1)); void Make0(Plan q, double e) { if (sides == 4) q.Rect((int)Round(cx - half * e), (int)Round(-deep * e), (int)Round(cx + half * e), 1); else { q.Round(cx, 0, Max(1, r * e), 8); q.Rect(cx - m, 1, cx + m, B(1), true); } } Make0(p, 1); int th = V(5, 3, 1, 1); if (sides != 4) deep = half;
            if (!stands) { int foot = (int)(deep * 1.1); for (int i = 0; i < foot; i++) { double e = Sqrt((i + 0.6) / foot); if (i > 0 && Q < 2 && i % V(3, 2, 1, 1) != 0) continue; var q = new Plan(cx - m, -deep - B(1), cx + m, B(1)); Make0(q, e); q.Fill(w, y0 - foot + i, y0 - foot + Min(foot, i + V(3, 2, 1, 1)), -9999, 0, i > foot - V(5, 3, 2, 2) ? T : wall); } }
            p.Fill(w, y0, y1, -9999, 0, wall); w.Box(cx - half + th, y0 + V(3, 2, 1, 1), -deep + th + (sides == 4 ? 0 : 999), cx + half - th, y1 - V(3, 2, 1, 1), t + 1, 0); if (sides != 4) { var q = new Plan(cx - m, -deep - B(1), cx + m, B(1)); q.Round(cx, 0, Max(1, r - th), 8); q.Rect(cx - m, t, cx + m, B(1), true); q.Fill(w, y0 + V(3, 2, 1, 1), y1 - V(3, 2, 1, 1), -9999, 0, 0); }
            p.Band(w, y0, T, Outs("22", "1", "1", "0")); for (int i = 0; i <= levels.Length; i++)
            {
                int a = i == 0 ? y0 : levels[i - 1], b = i < levels.Length ? levels[i] : y1; if (i > 0) { p.Band(w, a - V(4, 2, 1, 1), T, Outs("1232", "12", "1", "0")); w.Box(cx - half + th, a - V(4, 2, 1, 1), sides == 4 ? -deep + th : 0, cx + half - th, a, t, W); } int high = Min((int)(k.high * U), b - a - V(18, 9, 3, 2)); if (high < V(10, 5, 2, 1)) continue; int ys = a + Max(V(6, 3, 1, 1), Min(B(0.8), (b - a - high) / 2)); var kk = k.With(q => { q.high = high / (double)U; q.sill = 0; q.shut = false; });
                if (sides == 4) { int cnt = Max(1, (int)Round(2 * half / (k.wide * U * 1.5))); var f = w.At(cx - half, 0, -deep); Line(f, 2 * half, cnt, ys, kk, th); if (deep > V(14, 7, 4, 3)) { var side = kk.With(q => q.wide = Min(k.wide, (deep - V(8, 4, 1, 1)) / (double)U)); Window(w.At(cx - half, 0, 0, 1), deep, ys, deep, side, th); Window(w.At(cx + half, 0, -deep, 3), deep, ys, deep, side, th); } }
                else { double face = 2 * r * Tan(PI / 8); int n = Max(1, (int)Round(Min(k.wide * U, face * 0.62))); if (((n ^ cx2) & 1) == 1) n = Max(1, n - 1); for (int s = -2; s < 3; s++) { double wr = n / 2.0; if (Abs(s) == 2) continue; int head = n < 3 ? 0 : k.head; var o = new Win { r = wr, head = head, h = Max(1, high - Rise(head, wr, (n & 1) == 0 ? 0.5 : 0)), back = V(3, 1, 0, 0), glass = 1, G = G, B = Sash, M = T, T = T, T2 = S, S = T, sill = V(2, 1, 1, 0), so = V(2, 1, 1, 0), sw = 1, step = Q == 0 ? new[] { -1, -1 } : Q == 1 ? new[] { -1 } : new int[0], rows = V(12, 6, 0, 0), frame = V(1, 0, 0, 0) }; PutRound(w, cx, 0, r, 8, s * PI / 4, ys, o, th); } }
            }
            p.Band(w, y1 - V(5, 3, 1, 1), T, Outs("12344", "123", "1", "1")); if (roof == 1) { if (sides == 4) { int o = V(2, 1, 0, 0); Balusters(w, cx - half - o, cx + half + o, y1, -deep - o, T, look < 5); Balusters(w.At(cx - half - o, 0, 0, 1), 0, deep + o, y1, 0, T, look < 5, 0, false); Balusters(w.At(cx + half + o, 0, -deep - o, 3), 0, deep + o, y1, 0, T, look < 5, 0, false); } else for (int x = cx - half - 3; x < cx + half + 3; x++) for (int z = -half - 3; z < 0; z++) { int f = p.Far(x, z); if (f <= V(2, 1, 0, 0) && f > V(-3, -2, -1, -1)) w.Box(x, y1, z, x + 1, y1 + RailHigh, z + 1, ((x + z) % V(6, 3, 2, 2) + 6) % V(6, 3, 2, 2) < V(3, 2, 1, 1) || Q > 1 ? T : (byte)0); } return; }
            double sl = roof == 2 ? 2.4 : 0.9; int run = V(3, 2, 1, 1); for (int x = cx - half - V(4, 2, 1, 1); x < cx + half + V(4, 2, 1, 1); x++) for (int z = -deep - V(4, 2, 1, 1); z < 0; z++) { int e = V(4, 2, 1, 1) - p.Far(x, z); if (e < 0) continue; int hh = Rows(sl, run)(e), lo = e > 0 ? Min(hh - V(4, 2, 1, 1), Rows(sl, run)(e - 1) - 1) : hh - V(3, 2, 1, 1); w.Box(x, y1 + Max(0, lo), z, x + 1, y1 + hh, z + 1, cover); }
        }
        /// <summary>A slab on brackets with a railing. iron: thin bars instead of balusters.</summary>
        void Balcony(Pen w, int cx2, int wide, int deep, int y, bool iron)
        {
            int a = (cx2 - wide) / 2, b = (cx2 + wide) / 2, th = V(4, 2, 1, 1); w.Box(a, y - th, -deep, b, y, 0, T); if (Q < 2) w.Box(a + 1, y - th - V(2, 1, 0, 0), -deep + 1, b - 1, y - th, 0, T); int m = Max(2, wide / V(26, 13, 6, 4)); if (Q < 3) for (int i = 0; i < m; i++) { int x = a + V(3, 2, 1, 0) + Spread(m, wide - 2 * V(3, 2, 1, 0), V(5, 3, 1, 1), i); for (int k = 0; k < V(4, 3, 2, 1); k++) { int hh = V(4, 2, 1, 1), d = (int)(deep * 0.9 * (1 - k / V(4.0, 3, 2, 1))); if (d > 0) w.Box(x, y - th - (k + 1) * hh, -d, x + V(5, 3, 1, 1), y - th - k * hh, 0, T); } }
            if (!iron) { Balusters(w, a, b, y, -deep, T, look < 5); Balusters(w.At(a, 0, 0, 1), 0, deep, y, 0, T, look < 5, 0, false); Balusters(w.At(b, 0, -deep, 3), 0, deep, y, 0, T, look < 5, 0, false); return; }
            byte c = Mat(g, "Iron"); int h = V(15, 8, 4, 2), p = V(4, 2, 2, 2); void Bars(Pen q, int n) { q.Box(0, y + h - 1, 0, n, y + h, 1, c); if (Q < 2) q.Box(0, y + 1, 0, n, y + 2, 1, c); for (int x = 0; x < n; x++) if (Min(x, n - 1 - x) % p == 0) { q.Box(x, y, 0, x + 1, y + h, 1, c); if (Q == 0 && Min(x, n - 1 - x) % (2 * p) == 0) { q.Box(x - 1, y + 7, 0, x + 2, y + 10, 1, c); } } } Bars(w.At(a, 0, -deep), wide); Bars(w.At(a, 0, 0, 1), deep); Bars(w.At(b, 0, -deep, 3), deep);
        }
        /// <summary>A way in: door leaves under a light, with a frame. style: 0 planks, 1 panels, 2 panes.</summary>
        void Door(Pen w, int cx2, int y, int wide, int doorH, int head, int style, int th, int frame = 1, bool light = true, bool key = false)
        {
            double r = wide / 2.0; bool even = (wide & 1) == 0; int beam = V(3, 2, 1, 0); var o = new Win { r = r, h = doorH + (light && head > 0 ? beam : 0) + (light && head == 0 ? V(12, 6, 3, 1) : 0), head = head, back = V(6, 3, 1, 1), glass = V(3, 2, 1, 1), T = T, T2 = S, M = T, G = G, B = Sash, key = key && Q < 2, wedge = frame == 4 && Q < 2 ? 11 : 0 };
            o.step = frame == 0 ? new int[0] : frame == 2 ? Q == 0 ? new[] { 5, 5, 3, 1, -1, -2, -2 } : Q == 1 ? new[] { 2, 1, -1, -1 } : Q == 2 ? new[] { 0, -1 } : new[] { 0 } : Q == 0 ? new[] { -1, -1, -2, -2, -1 } : Q == 1 ? new[] { -1, -2 } : Q == 2 ? new[] { -1 } : new[] { 0 }; for (int i = 0; i < 4; i++) o.doorPaint[4 + i] = new[] { W, W2, Mat(g, "Iron"), G }[i]; o.doorPaint[8] = T; var leaf = Leaves(r, doorH, wide > V(20, 10, 5, 2), style, Q); bool hole = open;
            o.inside = (u, yy) => { if (yy < doorH) return hole ? 0 : leaf(u, yy); if (yy < doorH + beam) return 8 + 16; double v = Abs(u); return Q < 2 && (v % V(9, 5, 1, 1) < 0.9 || yy == doorH + beam + V(9, 5, 1, 1)) ? 4 : 1; }; Put(w, cx2, y, o, th);
        }
        /// <summary>Boards of a floor with beams under them, posts and a flight of steps. The rooms lie between x0, z0 and x1, z1.</summary>
        void Floors(int x0, int z0, int x1, int z1, int[] y, bool stairs, int posts, bool last = false)
        {
            int th = V(4, 2, 1, 1), sw = Max(1, B(1.5)), rise = V(8, 4, 2, 1), run = V(8, 4, 2, 1); for (int i = 1; i < y.Length; i++)
            {
                g.Box(x0, y[i] - th, z0, x1, y[i], z1, W); if (Q < 3) { int step = B(2), m = Max(1, (x1 - x0) / step), bw2 = V(6, 3, 1, 1); for (int k = 1; k < m; k++) { int x = x0 + Edge(x1 - x0, m, k); g.Box(x - bw2 / 2, y[i] - th - V(6, 3, 1, 1), z0, x - bw2 / 2 + bw2, y[i] - th, z1, W2); } }
                if (posts > 0) for (int k = 1; k < posts; k++) { int x = x0 + Edge(x1 - x0, posts, k), z = (z0 + z1) / 2; g.Box(x0, y[i] - th - V(12, 6, 2, 1), z - V(5, 3, 1, 1), x1, y[i] - th, z + V(5, 3, 1, 1), W2); Column(g, x, z, y[i - 1], y[i] - th - V(12, 6, 2, 1), V(6, 3, 1.5, 1), i == 1 ? 0 : 5, i == 1 ? T : W2); }
            }
            if (!stairs || Q > 2) return; for (int i = 1; i < y.Length; i++) { int high = y[i] - y[i - 1], n = high / rise, a = x0 + B(1); if (a + n * run > x1 - B(1) || i == y.Length - 1 && !last) continue; g.Box(a, y[i] - th - V(12, 6, 2, 1), z1 - sw, a + n * run, y[i], z1, 0); for (int k = 0; k < n; k++) g.Box(a + k * run, y[i - 1] + Max(0, (k - 1) * rise), z1 - sw, a + (k + 1) * run, y[i - 1] + (k + 1) * rise, z1, W2); if (Q < 2) { int zr = z1 - sw - V(2, 1, 0, 0); g.Box(a, y[i], zr, a + n * run, y[i] + 1, zr + 1, W2); g.Box(a, y[i] + V(13, 7, 0, 0), zr, a + n * run, y[i] + V(15, 8, 0, 0), zr + V(2, 1, 0, 0), W2); for (int x = a; x < a + n * run; x += V(6, 3, 0, 0)) g.Box(x, y[i], zr, x + 1, y[i] + V(13, 7, 0, 0), zr + 1, W2); } }
        }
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
        /// <summary>Scale 0..3 and how many voxels make one block of the full-size building.</summary>
        public readonly int Q, U;
        public Pen(int scale = 0) { Q = scale; U = 16 >> scale; }
        /// <summary>A size drawn by hand for every scale.</summary>
        public int V(int full, int half, int table, int mini) => Q == 0 ? full : Q == 1 ? half : Q == 2 ? table : mini;
        public int B(double blocks) => (int)Round(blocks * U);
        Pen(Pen p, int x, int y, int z, int turn, bool flip)
        {
            Q = p.Q; U = p.U; S = p.S; ids = p.ids; same = p.same; Near = p.Near; Least = p.Least;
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
        /// <summary>A colour that stands for a block of the game: the model is saved with it as its material.</summary>
        public byte Named(string code, int rgb)
        {
            while (ids.TryGetValue(rgb, out byte old) && (!(S.Materials ??= new Dictionary<byte, string>()).TryGetValue(old, out string was) || was != "game:" + code)) rgb = (rgb & 255) < 255 ? rgb + 1 : rgb - 0x100;
            byte i = C(rgb); (S.Materials ??= new Dictionary<byte, string>())[i] = "game:" + code; return i;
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
    // ---- blocks of the game: name|code|average colour|English|Русский. A model is saved with them as its materials. ----
    static readonly string[] Blocks = {
        "Sandstone|rock-sandstone|c49d66|Sandstone|Песчаник", "SandBricks|stonebricks-sandstone|ab8b5d|Sandstone bricks|Кирпич из песчаника", "Limestone|rock-limestone|b7ab8e|Limestone|Известняк", "LimeBricks|stonebricks-limestone|9f9781|Limestone bricks|Кирпич из известняка", "Chalk|rock-chalk|bebcb5|Chalk|Мел", "ChalkBricks|stonebricks-chalk|a6a5a0|Chalk bricks|Меловой кирпич", "ChalkCobble|cobblestone-chalk|9f9e97|Chalk cobble|Меловой булыжник",
        "Claystone|rock-claystone|957855|Claystone|Аргиллит", "ClayBricks|stonebricks-claystone|846c4d|Claystone bricks|Кирпич из аргиллита", "Granite|rock-granite|908a7e|Granite|Гранит", "GraniteBricks|stonebricks-granite|807b70|Granite bricks|Гранитный кирпич", "GraniteAged|agedstonebricks-granite|6c6659|Old granite bricks|Старый гранитный кирпич", "GraniteCobble|cobblestone-granite|726c60|Granite cobble|Гранитный булыжник",
        "Andesite|rock-andesite|727b82|Andesite|Андезит", "AndesiteBricks|stonebricks-andesite|666e74|Andesite bricks|Андезитовый кирпич", "AndesiteCobble|cobblestone-andesite|687177|Andesite cobble|Андезитовый булыжник", "Basalt|rock-basalt|333333|Basalt|Базальт", "BasaltBricks|stonebricks-basalt|2e2e2e|Basalt bricks|Базальтовый кирпич", "Shale|rock-shale|4b4b4b|Shale|Сланец серый", "ShaleBricks|stonebricks-shale|454544|Shale bricks|Кирпич из сланца", "Slate|rock-slate|453933|Slate|Аспидный сланец",
        "Conglomerate|rock-conglomerate|85785d|Conglomerate|Конгломерат", "Phyllite|rock-phyllite|7f7471|Phyllite|Филлит", "PhylliteBricks|stonebricks-phyllite|716866|Phyllite bricks|Кирпич из филлита", "Bauxite|rock-bauxite|b96634|Bauxite|Боксит", "BauxiteBricks|stonebricks-bauxite|a25c30|Bauxite bricks|Кирпич из боксита", "Travertine|stonebricks-travertine|bea98a|Travertine bricks|Травертин", "WhiteMarble|rockpolished-whitemarble|b6bbbb|White marble|Белый мрамор", "GreenMarble|rockpolished-greenmarble|a1a28d|Green marble|Зелёный мрамор", "RedMarble|rockpolished-redmarble|b59677|Red marble|Красный мрамор",
        "RedBrick|brickcourse-four-running-red|714d3f|Red brick|Красный кирпич", "OrangeBrick|brickcourse-four-running-orange|7d5c40|Orange brick|Рыжий кирпич", "TanBrick|brickcourse-four-running-tan|786446|Tan brick|Жёлто-бурый кирпич", "BrownBrick|brickcourse-four-running-brown|665640|Brown brick|Коричневый кирпич", "CreamBrick|brickcourse-four-running-cream|b3a98d|Cream brick|Кремовый кирпич", "BlackBrick|brickcourse-four-running-black|3e3c32|Black brick|Чёрный кирпич", "Clinker|brickcourse-four-running-clinker|413229|Clinker|Клинкер",
        "Plaster|plaster-plain|c1c0b9|White plaster|Белая штукатурка", "DaubLight|daub-brownlight-normal|b3a295|Light daub|Светлая обмазка", "DaubTan|daub-tan-normal|a19185|Tan daub|Бежевая обмазка", "DaubYellow|daub-yellow-normal|b1915d|Yellow daub|Жёлтая обмазка", "DaubPink|daub-pink-normal|c78869|Pink daub|Розовая обмазка", "DaubOrange|daub-orange-normal|a56b44|Orange daub|Оранжевая обмазка", "DaubGreen|daub-green-normal|737250|Green daub|Зелёная обмазка", "DaubAsh|daub-ash-normal|8b8a86|Grey daub|Серая обмазка", "DaubBrown|daub-brown-normal|544236|Brown daub|Коричневая обмазка",
        "TileGray|clayshingleblock-gray|515046|Grey shingles|Серая черепица", "TileRed|clayshingleblock-red|714436|Red shingles|Красная черепица", "TileOrange|clayshingleblock-orange|5d402b|Rusty shingles|Рыжая черепица", "TileBrown|clayshingleblock-brown|5c4b37|Brown shingles|Коричневая черепица", "TileBlack|clayshingleblock-black|33342c|Black shingles|Чёрная черепица", "TileCream|clayshingleblock-cream|958d71|Cream shingles|Кремовая черепица", "TileTan|clayshingleblock-tan|765c39|Tan shingles|Жёлто-бурая черепица", "TileCopper|shingleblock-copper|6a6146|Copper shingles|Медная чешуя",
        "Oak|planks-oak-ud|806246|Oak|Дуб", "Birch|planks-birch-ud|a88e65|Birch|Берёза", "Larch|planks-larch-ud|c2a385|Larch|Лиственница", "Pine|planks-pine-ud|875a24|Pine|Сосна", "Acacia|planks-acacia-ud|77432d|Acacia|Акация", "Walnut|planks-walnut-ud|725f58|Walnut|Орех", "Ebony|planks-ebony-ud|4f3b2f|Ebony|Эбен", "Redwood|planks-redwood-ud|bf8162|Redwood|Секвойя", "Purpleheart|planks-purpleheart-ud|6f3e4c|Purpleheart|Амарант", "Cypress|planks-baldcypress-ud|b9ad91|Bald cypress|Кипарис", "Aged|planks-veryaged-ud|38332a|Aged wood|Старое дерево",
        "Iron|metalblock-new-plain-iron|665852|Iron|Железо", "Steel|metalblock-new-plain-steel|7d7c7a|Steel|Сталь", "Lead|metalblock-new-plain-lead|333832|Lead, almost black|Свинец, почти чёрный", "BlackBronze|metalblock-new-plain-blackbronze|352421|Black bronze|Чёрная бронза", "Copper|metalblock-new-plain-copper|a85f3a|Copper|Медь", "Bronze|metalblock-new-plain-tinbronze|ae9553|Bronze|Бронза", "Gold|metalblock-new-plain-gold|e1a844|Gold|Золото", "OldCopper|metalblock-corroded-sheet-copper|68584c|Old copper|Старая медь", "Riveted|metalblock-new-riveted-iron|645b56|Riveted iron|Клёпаное железо",
        "Glass|glass-plain|8fb9c9|Clear glass|Прозрачное стекло", "Quartz|glass-quartz|c4bab4|Quartz glass|Кварцевое стекло", "GreenGlass|glass-green|7d9a3a|Green glass|Зелёное стекло", "BlueGlass|glass-blue|2c7f99|Blue glass|Синее стекло", "VioletGlass|glass-violet|8c5f8c|Violet glass|Фиолетовое стекло", "RedGlass|glass-red|af3f3f|Red glass|Красное стекло", "YellowGlass|glass-yellow|c4b04a|Yellow glass|Жёлтое стекло", "BrownGlass|glass-brown|8a5222|Brown glass|Коричневое стекло", "SmokyGlass|glass-smoky|534c49|Smoky glass|Дымчатое стекло", "PinkGlass|glass-pink|c27096|Pink glass|Розовое стекло", "VintageGlass|glass-vintage|c7b3a6|Old glass|Старинное стекло" };
    static string[] BlockRow(string id) { foreach (var b in Blocks) if (b.StartsWith(id + "|")) return b.Split('|'); throw new Exception("no block " + id); }
    /// <summary>A menu of blocks by their names; "Auto" stands for the usual one of the kind.</summary>
    static string[] Some(string ids) => Array.ConvertAll(ids.Split(' '), id => { if (id == "Auto") return "Auto|As the kind has it|Как у вида"; var b = BlockRow(id); return b[0] + "|" + b[3] + "|" + b[4]; });
    static byte Mat(Pen g, string id) { var b = BlockRow(id); return g.Named(b[1], Convert.ToInt32(b[2], 16)); }
    // ---- heads of openings ----
    /// <summary>How many voxels the head of an opening rises above its spring at the distance d from its middle; r: half its width, g: wider by so much all round.
    /// head: 0 straight, 1 flat segment, 2 round, 3 pointed, 4 lancet, 5 low pointed (Tudor), 6 ogee, 7 basket, 8 triangle.</summary>
    static int Rise(int head, double r, double d, double g = 0)
    {
        if (d > r + g) return 0; double v = 0, h, R, q = r - 0.25 + g;
        switch (head)
        {
            case 0: return (int)g;
            case 1: h = Max(0.8, r * 0.36); R = (r * r + h * h) / (2 * h); v = Sqrt(Max(0, Sq(R + g) - d * d)) - (R - h); break;
            case 2: if (r < 1.7 && g == 0) return d < 0.6 ? 1 : 0; v = Sqrt(Max(0, q * q - d * d)); break;
            case 3: case 4: h = head == 3 ? r : r * 1.9; v = Sqrt(Max(0, Sq(h + q) - Sq(d + h))); break;
            case 5: h = r * 0.62; d /= r + g; v = (h + g) * (1 - 0.45 * d - 0.55 * Pow(d, 5)); break;
            case 6: h = r * 1.35; d /= r + g; v = (h + g) * (0.6 * Sqrt(Max(0, 1 - d * d)) + 0.4 * Pow(1 - d, 2.6)); break;
            case 7: h = r * 0.62; v = (h + g) * Sqrt(Max(0, 1 - Sq(d / (r + g)))); break;
            case 8: v = (r + g - d) * 1.0; break;
        }
        return Max(0, (int)Floor(v + 0.5));
    }
    /// <summary>The height of the whole head.</summary>
    static int Top(int head, int w) => Rise(head, w / 2.0, (w & 1) == 0 ? 0.5 : 0);
    // ---- openings: a window or a door as a picture of itself which can be laid on a straight, a round or a many-sided wall ----
    sealed class Win
    {
        /// <summary>r: half the width, h: height up to the spring of the head (head 9: a circle, h is the height of its middle), back: how deep the glass lies behind the face.</summary>
        public double r, mull = 2; public int h, head = 2, back = 4, glass = 1, lights = 1, kind, cols = 1, rows, frame, sill, so = 2, sw = 2, wedge;
        /// <summary>Rings of stone round the opening, from the inside out: where the face of each lies (0 level with the wall, -2 stands out by two, 3 lies back by three).</summary>
        public int[] step = { }; public bool all, key; public byte[] tone;
        /// <summary>Stone of the rings, second stone of the arch, glass, bars, stone of the tracery, sill.</summary>
        public byte T, T2, G, B, M, S; public Func<double, int, int> inside; public Func<double, int, byte> stain; double ck = -1, rk;
        public Win Copy() => (Win)MemberwiseClone();
        public int Top => head == 9 ? h + (int)Ceiling(r) : h + Rise(head, r, (int)Round(r * 2) % 2 == 0 ? 0.5 : 0);
        /// <summary>For small scales: equal lights of whole voxels with a post of one between them (two in the middle of an even window). own: 0 plain, 1 heads of their own and holes above, 2 crossing arcs, 3 a grid of posts and bars, 4 a net.</summary>
        public void Whole(int own)
        {
            int n = (int)Round(2 * r), m = 2 - (n & 1), k = lights / 2, odd = lights & 1, sum = odd == 1 ? k * ((n - 2 * k) / lights) : (n - m) / 2 - k + 1, x = 0, top = Rise(head, r, (n & 1) == 0 ? 0.5 : 0), bars = Max(1, (int)Round(h / (sum / k * 2.0 + 2))), tall = Max(3, h / bars);
            var wide = new int[n]; var place = new int[n]; for (int i = 0; i < k + odd; i++) { int one = i == k ? n - 2 * x : sum / k + (i >= k - sum % k ? 1 : 0); for (int j = 0; j < one; j++) { wide[x + j] = one; place[x + j] = j; } x += one + 1; }
            double ro = m == 2 ? top > 7 ? 2 : 1 : top > 5 ? 1.5 : 0.5, a = head == 3 ? 1 : head == 4 ? 1.9 : 0, big = r * (1 + a); inside = (u, y) =>
            {
                double d = Abs(u); int i = Clamp((int)(r - d), 0, n - 1), one = wide[i], c = (int)d, yy = y - h; double v = Abs(place[i] - (one - 1) / 2.0);
                if (own == 4) return (yy < 0 ? c % 4 == 0 && d < r - 2 : (c + yy) % 4 == 0 || (c - yy + 400) % 4 == 0) ? 3 : 1;
                if (own == 3) { int e = (yy + 100 * tall) % tall; return one == 0 || e == 0 && y > 1 || e == tall - 1 && one > 2 && v > (one - 2) / 2.0 ? 3 : 1; }
                if (own == 2 && yy >= 0) { for (int j = 0; j < n; j++) if (wide[j < n - j ? j : n - 1 - j] == 0) { double p = Abs(j + 0.5 - r) < 0.6 ? 0 : j + 0.5 - r; for (int s = -1; s < 2; s += 2) if (Abs(Sqrt(Sq(u - p - s * big) + Sq(yy + 0.5)) - big) < 0.52) return 3; } return 1; }
                if (own == 1 && lights > 2 && yy >= 0) return Geo(u, y + 0.5, r, h, 4, 0.55, a);
                return one > 0 && (own != 1 || yy < Rise(head, one / 2.0, v)) || own == 1 && lights == 2 && yy > 0 && d * d + Sq(yy + 1.5 + ro - top) < ro * ro * 0.85 ? 1 : 3;
            };
        }
        /// <summary>0 in the opening, 1, 2, .. the ring round it, 99 the wall.</summary>
        public int Ring(double u, int y)
        {
            double d = Abs(u); int n = step.Length; if (head == 9) { double q = Sqrt(d * d + Sq(y + 0.5 - h)) - r; int k = q <= 0 ? 0 : (int)Ceiling(q); return k <= n ? k : 99; }
            int g = Max(0, (int)Ceiling(d - r)); if (y < 0) { g = Max(g, -y); return all && g <= n ? g : 99; }
            if (y < h) return g <= n ? g : 99; for (; g <= n; g++) if (y - h < Rise(head, r, d, g)) return g; return 99;
        }
        bool Edge(double u, int y, int k) => Ring(u + k, y) != 0 || Ring(u - k, y) != 0 || Ring(u, y + k) != 0 || y < k && head != 9 || head == 9 && Ring(u, y - k) != 0;
        /// <summary>How far a place lies inside an arch of half the width p with its spring at s; a: 0 round, 1 pointed, 1.9 lancet.</summary>
        static double Deep(double u, double y, double p, double s, double a) => y < s ? p - Abs(u) : p * (1 + a) - Sqrt(Sq(Abs(u) + a * p) + Sq(y - s));
        /// <summary>Two lights under a circle, each of them divided again.</summary>
        int Geo(double u, double y, double q, double s, int n, double t, double a)
        {
            if (n < 2) return 1; double v = Abs(u), p = q / 2, e = Deep(v - p, y, p, s, a); if (e >= t) return Geo(v - p, y, p - t * 0.4, s, n / 2, t * 0.7, a); if (e > -t * 0.5) return 3;
            if (ck < 0) { double lo = 0, hi = 3; for (int i = 0; i < 24; i++) { double c = (lo + hi) / 2; if (1 + a - Sqrt(a * a + c * c) > Sqrt(Sq(0.5 + a / 2) + c * c) - 0.5 - a / 2) lo = c; else hi = c; } ck = lo; rk = 1 + a - Sqrt(a * a + lo * lo); }
            double ro = rk * q, d = Sqrt(u * u + Sq(y - s - ck * q)); if (d < ro - t * 0.5) { if (d > ro - t * 1.5) return 3; return Foil(u, y - s - ck * q, ro - t * 1.2, n > 2 ? 6 : 4); } return d < ro + t * 0.6 || q < 15 ? 3 : 1;
        }
        /// <summary>A circle with leaves cut out of it.</summary>
        static int Foil(double u, double v, double ro, int n)
        {
            if (ro < 3.2) return 1; double lr = ro * (n == 3 ? 0.52 : n == 4 ? 0.48 : n == 5 ? 0.42 : 0.36), far = ro - lr; if (u * u + v * v < Sq(far * 0.9)) return 1;
            for (int i = 0; i < n; i++) { double w = 2 * PI * i / n; if (Sq(u - far * Sin(w)) + Sq(v - far * Cos(w)) < lr * lr) return 1; } return 3;
        }
        /// <summary>What is seen in the opening: 0 nothing, 1 glass, 2 a thin bar, 3 stone.</summary>
        public int In(double u, int y)
        {
            if (inside != null) return inside(u, y); if (frame > 0 && Edge(u, y, frame)) return 2; double t = mull / 2, a = head == 3 ? 1 : head == 4 ? 1.9 : 0, lw = 2 * r / lights, yy = y + 0.5;
            double m = (u + r) / lw, post = Abs(m - Round(m)) * lw; if (Round(m) < 0.5 || Round(m) > lights - 0.5) post = 99;
            switch (kind)
            {
                case 1: { int g = Geo(u, yy, r, h, lights, t, a); if (g == 3) return 3; break; }
                case 2:
                    if (yy < h) { if (post < t) return 3; break; } for (int i = 1; i < lights; i++) { double c = -r + lw * i, big = r * (1 + a); if (Abs(Sqrt(Sq(u - c - big) + Sq(yy - h)) - big) < t || Abs(Sqrt(Sq(u - c + big) + Sq(yy - h)) - big) < t) return 3; } return 1;
                case 3:
                    {
                        if (post < t) return 3; int tall = Max(6, (int)(lw * 2.4)); double c = u + r - (Floor(m) + 0.5) * lw, up = (h + r * 0.5 - yy) % tall; if (up < 0) { up += tall; if (yy > h + r * 0.5 && Abs(c) < t * 0.7) return 3; }
                        if (up < t * 1.4 || up < lw * 0.9 && Deep(c, lw * 0.9 - up, lw / 2, 0, 1) < t) return 3; break;
                    }
                case 4:
                    {
                        double p = lw * 0.95, v = (yy - h + lw * 0.4) / p; if (v < 0) { if (post < t) return 3; break; } int j = (int)v; double f = v - j, w = (u + r) / lw + ((j & 1) == 1 ? 0.5 : 0), off = lw / 2 * (0.5 - 0.5 * Cos(PI * f)); return Abs(Abs(w - Round(w)) * lw - off) < t * 1.15 ? 3 : 1;
                    }
                case 5: if (yy > h) { double d = Sqrt(u * u + Sq(yy - h)), w = Atan2(yy - h, u), one = PI / Max(4, cols + 2), b = w - Round(w / one) * one; if (Abs(d - r * 0.42) < 0.6 || d > r * 0.42 && Abs(d * Sin(b)) < 0.55 || yy < h + 1) return 2; return 1; } break;
                case 6: { int k = Max(4, rows); double p = u + r + yy, q = u - r - yy; return Abs(p / k - Round(p / k)) * k < 0.5 || Abs(q / k - Round(q / k)) * k < 0.5 ? 2 : 1; }
                case 7: return y % 4 < 2 ? 2 : 0;
            }
            if (kind == 0 && lights > 1 && post < t) return 3;
            if (kind == 1 && yy > h) return 1; if (cols > 1) { double cw = 2 * r / cols, k = (u + r) / cw; if (Round(k) > 0.5 && Round(k) < cols - 0.5 && Abs(k - Round(k)) * cw < 0.55) return 2; }
            return rows > 0 && y % rows == rows - 1 ? 2 : 1;
        }
        /// <summary>The picture at a place: -1 the wall, 0.. as In, 100 + ring, 200 the sill, 300 the keystone.</summary>
        public int Look(double u, int y)
        {
            if (sill > 0 && y < 0 && y >= -sill && Abs(u) < r + sw) return 200; int g = Ring(u, y); if (g > 98) return -1; if (g == 0) return In(u, y); if (key && y >= h && Abs(u) < Max(1.2, r * 0.18) + (g > 1 ? 0.6 : 0)) return 300 + g; return 100 + g;
        }
        /// <summary>What to do with the voxel that lies z behind the face: 0 leave it, -1 empty it, or its colour. thick: the wall.</summary>
        public int At(int look, double u, int y, int z, int thick)
        {
            if (look < 0) return 0; if (look >= 200 && look < 300) return z >= -so && z < back ? S : 0;
            if (look >= 100)
            {
                int g = look % 100, f = step[g - 1]; if (look >= 300) f -= 1; byte c = tone != null ? tone[g - 1] : T; if (look >= 300) c = T2 > 0 ? T2 : T; else if (wedge > 1 && y >= h && T2 > 0) { double w = Atan2(y + 0.5 - h + (head == 1 ? r * 1.2 : 0), u) / PI * wedge; if (((int)Floor(w) & 1) == 1) c = T2; }
                return z < f ? z >= 0 ? -1 : 0 : z < Max(back + glass, 1) ? c : 0;
            }
            if (z < 0 || z >= thick) return 0; if (look == 3) return z >= Max(0, back - (mull > 1.5 ? 2 : 1)) && z < back + glass + (mull > 1.5 ? 1 : 0) ? M : -1; if (look == 2) return z >= Max(0, back - 1) && z < back + glass ? B : -1; if (look == 1) return z >= back && z < back + glass ? stain != null ? stain(u, y) : G : -1;
            if (look > 3) return z >= back - (look >> 4) && z < back + Max(2, glass) ? doorPaint[look & 15] : -1; return -1;
        }
        /// <summary>Colours for pictures of doors: In gives the number of the colour (4..15) + 16 * how far it stands out.</summary>
        public byte[] doorPaint = new byte[16];
    }
    /// <summary>Lays an opening on a straight wall; cx2: twice its middle, y: its lower edge.</summary>
    static void Put(Pen w, int cx2, int y0, Win o, int thick)
    {
        int n = o.step.Length, ext = (int)Ceiling(o.r) + Max(n, o.sill > 0 ? o.sw : 0) + 1, top = o.Top + n + 1, low = Max(o.sill, o.all || o.head == 9 ? n : 0), front = -o.so - 1; foreach (int s in o.step) front = Min(front, s - 1);
        for (int x = (cx2 >> 1) - ext - 1; x <= (cx2 >> 1) + ext + 1; x++)
        {
            double u = x + 0.5 - cx2 / 2.0; for (int y = -low; y < top; y++) { int look = o.Look(u, y); if (look < 0) continue; for (int z = front; z < thick; z++) { int c = o.At(look, u, y, z, thick); if (c != 0) w.Set(x, y0 + y, z, c < 0 ? (byte)0 : (byte)c); } }
        }
    }
    /// <summary>The same on a round wall (sides 0) or on a face of a many-sided one. R: its outer radius, mid: where the middle of the opening is, an angle from the front (-z) towards +x.</summary>
    static void PutRound(Pen g, double cx, double cz, double R, int sides, double mid, int y0, Win o, int thick)
    {
        int n = o.step.Length, top = o.Top + n + 1, low = Max(o.sill, o.all || o.head == 9 ? n : 0); double ext = o.r + Max(n, o.sill > 0 ? o.sw : 0) + 1, far = R + o.so + 3;
        for (int x = (int)Floor(cx - far); x <= cx + far; x++) for (int z = (int)Floor(cz - far); z <= cz + far; z++)
            {
                double dx = x + 0.5 - cx, dz = z + 0.5 - cz, rr = Sqrt(dx * dx + dz * dz), b = Atan2(dx, -dz) - mid; b -= Round(b / (2 * PI)) * 2 * PI; if (Abs(b) > 1.3 || rr < 1) continue;
                double u = sides > 0 ? rr * Sin(b) : b * R, deep = sides > 0 ? R - rr * Cos(b) : R - rr; if (Abs(u) > ext || deep < -o.so - 3 || deep >= thick) continue; int k = (int)Floor(deep);
                for (int y = -low; y < top; y++) { int look = o.Look(u, y); if (look < 0) continue; int c = o.At(look, u, y, k, thick); if (c != 0) g.Set(x, y0 + y, z, c < 0 ? (byte)0 : (byte)c); }
            }
    }
    /// <summary>The picture of a rose window: r its radius, n petals, t half the thickness of the stone, cy the height of its middle.</summary>
    static Func<double, int, int> Rose(double r, int n, double t, double cy) => (u, y) =>
    {
        double v = y + 0.5 - cy, d = Sqrt(u * u + v * v), w = 2 * PI / n, an = Atan2(u, v), b = an - Round(an / w) * w, hub = r * 0.17; if (d > r - t) return 3; if (d < hub + t) return d > hub - t ? 3 : 1;
        double m = r * 0.56, side = w / 2 - Abs(b); if (d < m) return d * Sin(side) < t ? 3 : 1; double lb = m * Sin(w / 2), q = Sqrt(Sq(d * Cos(b) - m) + Sq(d * Sin(b))); if (q < lb - t) return 1; if (q < lb + t * 0.7) return 3;
        double ro = r * 0.83, small = Min(r * 0.155, ro * Sin(w / 2) * 0.8); q = Sqrt(Sq(d * Cos(side) - ro) + Sq(d * Sin(side))); return q < small - t * 0.4 ? 1 : 3;
    };
    /// <summary>A door as a picture: two = with two leaves. Colours 4 planks, 5 darker planks, 6 iron, 7 glass over it.</summary>
    static Func<double, int, int> Leaves(double r, int h, bool two, int style, int q) => (u, y) =>
    {
        double v = Abs(u); double one = two ? v : u + r, w = two ? r : 2 * r, x = Min(one, w - one); if (two && v < 0.6 && q == 0) return 5;
        if (q > 1) return y == h - 1 && style != 0 ? 5 : two && q == 2 && v < 0.6 ? 5 : 4;
        switch (style)
        {
            case 0:   // planks with iron bands
                { bool band = Abs(y - h * 0.2) < 1.1 || Abs(y - h * 0.72) < 1.1; if (band && one < w - 2) return 6 + 16; if (Abs(y - h * 0.47) < 1.6 && (two ? v > 1.4 && v < 3.4 : u > r - 4.5 && u < r - 2.5)) return 6 + 32; return ((int)Floor(one / (q == 0 ? 3 : 2)) & 1) == 0 ? 4 : 5; }
            case 1:   // panels
                { double e = x; int k = q == 0 ? 2 : 1, p = Max(8 >> q, h / 3); int m = y % p; if (Abs(y - h * 0.45) < 1.1 && one < 4.5 && one > 2) return 6 + 16; if (e < k + 0.5 || m < k || y >= h - k) return 4 + 16; return m == k || m == p - 1 || e < k + 1.5 ? 5 : 4; }
            default:  // panes above, a panel below
                { int k = q == 0 ? 2 : 1; if (Abs(y - h * 0.45) < 1.1 && one < 3.5 && one > 1) return 6 + 16; if (x < k + 0.5 || y < k + 1 || y >= h - k || Abs(y - h * 0.38) < k) return 4 + 16; if (y < h * 0.38) return x < k + 1.5 ? 5 : 4; return q == 0 && (y % 9 == 0 || Abs(x - w / 2) < 0.6) ? 4 : 7; }
        }
    };
    // ---- pieces of buildings. The pen of a wall: x along it, y up, z into it; 0 is its face, z < 0 stands in front of it ----
    /// <summary>The pen of one side of a rectangle: 0 the front (-z), 1 (-x), 2 (+z), 3 (+x).</summary>
    static Pen Face(Pen g, int x0, int z0, int x1, int z1, int s) => s == 0 ? g.At(x0, 0, z0) : s == 1 ? g.At(x0, 0, z1, 1) : s == 2 ? g.At(x1, 0, z1, 2) : g.At(x1, 0, z0, 3);
    /// <summary>The place of number i of n things, w wide each, spread evenly over len; the same from both ends.</summary>
    static int Spread(int n, int len, int w, int i) => n < 2 ? (len - w) / 2 : i <= n - 1 - i ? (int)Round(i * (len - w) / (double)(n - 1)) : len - w - (int)Round((n - 1 - i) * (len - w) / (double)(n - 1));
    static double Hash01(int a, int b, int c = 0) { uint h = (uint)(a * 374761393 + b * 668265263 + c * 2147483 + 1013904223); h = (h ^ h >> 13) * 1274126177; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }

    /// <summary>Any outline of a building. Walls, bands and slabs follow it round every corner.</summary>
    sealed class Plan
    {
        public readonly int X, Z, W, D; readonly bool[] on; short[] far;
        public Plan(int x0, int z0, int x1, int z1) { X = x0; Z = z0; W = x1 - x0; D = z1 - z0; on = new bool[W * D]; }
        public Plan Rect(int x0, int z0, int x1, int z1, bool cut = false) { for (int z = Max(0, z0 - Z); z < Min(D, z1 - Z); z++) for (int x = Max(0, x0 - X); x < Min(W, x1 - X); x++) on[z * W + x] = !cut; far = null; return this; }
        /// <summary>A round (sides 0) or many-sided piece; r: from the middle to the flat sides, one of which looks to the front.</summary>
        public Plan Round(double cx, double cz, double r, int sides = 0, bool cut = false)
        {
            for (int z = Max(0, (int)(cz - r * 1.1) - 2 - Z); z < Min(D, cz + r * 1.1 + 2 - Z); z++) for (int x = Max(0, (int)(cx - r * 1.1) - 2 - X); x < Min(W, cx + r * 1.1 + 2 - X); x++) if (Off(x + X + 0.5 - cx, z + Z + 0.5 - cz, sides) <= r) on[z * W + x] = !cut; far = null; return this;
        }
        public bool In(int x, int z) { x -= X; z -= Z; return x >= 0 && z >= 0 && x < W && z < D && on[z * W + x]; }
        /// <summary>1, 2, .. outside, counted from the wall; 0, -1, -2, .. inside.</summary>
        public int Far(int x, int z) { if (far == null) Measure(); x -= X; z -= Z; return x >= 0 && z >= 0 && x < W && z < D ? far[z * W + x] : 9999; }
        void Measure()
        {
            far = new short[W * D]; var a = new int[W * D]; for (int side = 0; side < 2; side++)
            {
                for (int i = 0; i < a.Length; i++) a[i] = on[i] == (side == 0) ? 0 : 9999;
                int At(int x, int z) => x < 0 || z < 0 || x >= W || z >= D ? side == 0 ? 9999 : 0 : a[z * W + x];
                for (int z = 0; z < D; z++) for (int x = 0; x < W; x++) { int i = z * W + x; if (a[i] > 0) a[i] = Min(a[i], 1 + Min(Min(At(x - 1, z), At(x, z - 1)), Min(At(x - 1, z - 1), At(x + 1, z - 1)))); }
                for (int z = D - 1; z >= 0; z--) for (int x = W - 1; x >= 0; x--) { int i = z * W + x; if (a[i] > 0) a[i] = Min(a[i], 1 + Min(Min(At(x + 1, z), At(x, z + 1)), Min(At(x + 1, z + 1), At(x - 1, z + 1)))); }
                for (int i = 0; i < a.Length; i++) if (!on[i] == (side == 0)) far[i] = (short)(side == 0 ? Min(a[i], 9999) : 1 - a[i]);
            }
        }
        /// <summary>Places where nothing of this plan is drawn; the walls go on there.</summary>
        public Plan Hide(Func<int, int, bool> drop) { Measure(); for (int i = 0; i < far.Length; i++) if (drop(i % W + X, i / W + Z)) far[i] = 9999; return this; }
        /// <summary>Everything from..to voxels away from the outline (see Far), between two heights.</summary>
        public void Fill(Pen g, int y0, int y1, int from, int to, byte c)
        {
            if (y1 <= y0) return; if (far == null) Measure(); for (int z = 0; z < D; z++) for (int x = 0; x < W; x++) { int f = far[z * W + x]; if (f < from || f > to) continue; int e = x + 1; while (e < W && far[z * W + e] >= from && far[z * W + e] <= to) e++; g.Box(X + x, y0, Z + z, X + e, y1, Z + z + 1, c); x = e; }
        }
        /// <summary>A band round the building: how far each of its rows stands out, from below.</summary>
        public void Band(Pen g, int y, byte c, params int[] outs) { for (int i = 0; i < outs.Length; i++) { int e = i + 1; while (e < outs.Length && outs[e] == outs[i]) e++; if (outs[i] > 0) Fill(g, y + i, y + e, 0, outs[i], c); i = e - 1; } }
        /// <summary>A pattern repeated along the walls, out voxels in front of them; the rows are written from the top.</summary>
        public void Frieze(Pen g, int y, int from, int to, byte c, params string[] rows)
        {
            if (far == null) Measure(); int n = rows[0].Length; for (int z = 0; z < D; z++) for (int x = 0; x < W; x++)
                {
                    int f = far[z * W + x]; if (f < from || f > to) continue; int wx = x + X, wz = z + Z; bool side = false, front = false; for (int k = 1; k <= to; k++) { side |= In(wx - k, wz) || In(wx + k, wz); front |= In(wx, wz - k) || In(wx, wz + k); }
                    int s = ((side && !front ? wz : wx) % n + n) % n; for (int r = 0; r < rows.Length; r++) if (rows[r][s] != ' ' && rows[r][s] != '.' || !side && !front) g.Set(wx, y + rows.Length - 1 - r, wz, c);
                }
        }
        /// <summary>A roof falling to all sides of the plan; lift: how high it is e voxels in from the eaves.</summary>
        public void Hip(Pen g, int y, int over, Func<int, int> lift, int thick, byte c)
        {
            if (far == null) Measure(); for (int z = 0; z < D; z++) for (int x = 0; x < W; x++) { int f = far[z * W + x], e = over - f; if (e < 0) continue; int t = lift(e), b = e > 0 ? Min(t - thick, lift(e - 1) - 1) : t - thick; g.Box(X + x, y + b, Z + z, X + x + 1, y + t, Z + z + 1, c); }
        }
    }
    /// <summary>How far a place is from the middle: by a circle (0), a square (4) or an octagon (8) with flat sides to the axes.</summary>
    static double Off(double dx, double dz, int sides) { double a = Abs(dx), b = Abs(dz); return sides == 0 ? Sqrt(a * a + b * b) : sides == 4 ? Max(a, b) : Max(Max(a, b), (a + b) * 0.70710678); }

    /// <summary>A band round a rectangle: how far each row stands out, from below.</summary>
    static void Band(Pen g, int x0, int z0, int x1, int z1, int y, byte c, params int[] outs)
    {
        for (int i = 0; i < outs.Length; i++) { int o = outs[i], e = i + 1; while (e < outs.Length && outs[e] == o) e++; if (o > 0) { g.Box(x0 - o, y + i, z0 - o, x1 + o, y + e, z0, c); g.Box(x0 - o, y + i, z1, x1 + o, y + e, z1 + o, c); g.Box(x0 - o, y + i, z0, x0, y + e, z1, c); g.Box(x1, y + i, z0, x1 + o, y + e, z1, c); } i = e - 1; }
    }
    /// <summary>Stones at a corner, long and short in turn; w: the pen of a wall n long, both its ends.</summary>
    static void Quoins(Pen w, int n, int y0, int y1, int tall, int far, int near, int o, byte c)
    {
        for (int y = y0, i = 0; y < y1; y += tall, i++) { int k = (i & 1) == 0 ? far : near, t = Min(y1, y + tall); w.Box(-o, y, -o, k, t, 1, c); w.Box(n - k, y, -o, n + o, t, 1, c); }
    }
    /// <summary>A pattern standing on or hanging at a wall, repeated from the middle; rows from the top. What is left over at the ends is solid.</summary>
    static void Rail(Pen w, int x0, int x1, int y, int z0, int z1, byte c, params string[] rows)
    {
        int n = rows[0].Length, len = x1 - x0, rest = len - len / n * n, a = x0 + rest / 2, b = x1 - (rest - rest / 2); for (int r = 0; r < rows.Length; r++) { int yy = y + rows.Length - 1 - r; for (int x = x0; x < x1; x++) { char h = x < a || x >= b ? '#' : rows[r][(x - a) % n]; if (h != '.' && h != ' ') w.Box(x, yy, z0, x + 1, yy + 1, z1, c); } }
    }
    /// <summary>A buttress: stages of (up to this height, so far out); between two stages and at the end a steep cap of another stone.</summary>
    static void Buttress(Pen w, int x0, int x1, int y0, byte c, byte cap, int steep, int over, int slab, params (int y, int far)[] stage)
    {
        int y = y0; for (int i = 0; i < stage.Length; i++)
        {
            int f = stage[i].far, next = i + 1 < stage.Length ? stage[i + 1].far : 0, top = stage[i].y; w.Box(x0, y, -f, x1, top, 0, c);
            for (int k = 0; k <= f - next; k++) { int up = top + k * steep; if (k < f - next) w.Box(x0, top, -(f - k), x1, up + steep, 0, c); w.Box(x0 - over, up, -(f - k) - over, x1 + over, up + (k < f - next ? steep : 0) + slab, -(f - k) + (k < f - next ? 1 : 0), cap); }
            y = top;
        }
    }
    /// <summary>A little tower for a buttress or a corner: shaft, four gables, a pointed cap with a flower. cx2, cz2: twice its middle, r: half its width.</summary>
    static void Pinnacle(Pen g, int cx2, int cz2, int y, int r, int shaft, int spire, byte c, byte cap)
    {
        double cx = cx2 / 2.0, cz = cz2 / 2.0; void Sq4(double h, int a, int b, byte q) { g.Box((int)Round(cx - h), a, (int)Round(cz - h), (int)Round(cx + h), b, (int)Round(cz + h), q); }
        Sq4(r, y, y + shaft, c); y += shaft; if (r > 2) { Sq4(r + 1, y, y + 1, c); for (int i = 0; i < r; i++) { g.Box((int)Round(cx - r + i), y + 1 + i, (int)Round(cz - r) - 1, (int)Round(cx + r - i), y + 2 + i, (int)Round(cz + r) + 1, c); g.Box((int)Round(cx - r) - 1, y + 1 + i, (int)Round(cz - r + i), (int)Round(cx + r) + 1, y + 2 + i, (int)Round(cz + r - i), c); } y += 1; }
        for (int i = 0; i < spire; i++) { double h = Max(0.5, r * (1 - i / (double)spire)); if ((cx2 & 1) == 0) h = Max(1, Round(h)); else h = Max(0.5, Round(h - 0.5) + 0.5); Sq4(h, y + i, y + i + 1, cap); if (r > 2 && i % 4 == 3 && h < r - 0.5 && i < spire - 2) Sq4(h + 1, y + i, y + i + 1, cap); }
        if (r > 2) { double b = (cx2 & 1) == 0 ? 2 : 1.5; Sq4(b, y + spire, y + spire + 1, cap); if (r > 2) { Sq4(b - 1, y + spire + 1, y + spire + 3, cap); } }
    }
    /// <summary>How high a roof is e voxels in from its eaves, laid in rows of run voxels.</summary>
    static Func<int, int> Rows(double pitch, int run) => e => (int)Round(pitch * run * (e / run + 1));
    /// <summary>A roof over a rectangle (its eaves). alongX: how the ridge runs; hip: 1 falls also to the low end, 2 to the high end, 3 both; paint: other colours by (place along the ridge, e, side).</summary>
    static void Roof(Pen g, int x0, int z0, int x1, int z1, int y, bool alongX, Func<int, int> lift, int thick, byte c, int hip = 0, double hipSteep = 1, int hipFrom = 0, Func<int, int, int, byte> paint = null)
    {
        int a0 = alongX ? x0 : z0, a1 = alongX ? x1 : z1, b0 = alongX ? z0 : x0, b1 = alongX ? z1 : x1;
        for (int b = b0; b < b1; b++)
        {
            int e0 = Min(b - b0, b1 - 1 - b), run = 0; int Deep(int a) { double h = 1e9; if ((hip & 1) != 0) h = a - a0; if ((hip & 2) != 0) h = Min(h, a1 - 1 - a); return h > 1e8 ? e0 : Min(e0, hipFrom + (int)(h * hipSteep)); }
            for (int a = a0; a < a1; a = run)
            {
                int e = Deep(a); byte q = paint == null ? c : paint(a, e, b - b0 < b1 - 1 - b ? 0 : 1); run = a + 1; if (paint == null) { if (hip == 0) run = a1; else while (run < a1 && Deep(run) == e) run++; } else while (run < a1 && Deep(run) == e && paint(run, e, b - b0 < b1 - 1 - b ? 0 : 1) == q) run++;
                int t = lift(e), low = e > 0 ? Min(t - thick, lift(e - 1) - 1) : t - thick; if (alongX) g.Box(a, y + low, b, run, y + t, b + 1, q); else g.Box(b, y + low, a, b + 1, y + t, run, q);
            }
        }
    }
    /// <summary>A pointed or curved cap on a round (0), square (4) or eight-sided (8) plan; size(y): half its width at the height y, rib: another colour on the edges.</summary>
    static void Cap(Pen g, double cx, double cz, int y0, int h, int sides, Func<int, double> size, double thick, byte c, byte rib = 0, double ribWide = 0.8, Func<double, int, byte> paint = null)
    {
        for (int y = 0; y < h; y++)
        {
            double r = size(y), next = y + 1 < h ? size(y + 1) : 0, low = y > 0 ? size(y - 1) : r, hole = Min(r - thick, Min(next, low) - 1); if (r < 0.4) r = 0.5; int k = (int)Ceiling(r * 1.09) + 1;
            for (int x = (int)Floor(cx) - k; x <= cx + k; x++) for (int z = (int)Floor(cz) - k; z <= cz + k; z++)
                {
                    double dx = x + 0.5 - cx, dz = z + 0.5 - cz, d = Off(dx, dz, sides); if (d > r || d <= hole) continue; byte q = c; double a = Abs(dx), b = Abs(dz);
                    if (rib > 0 && (sides == 4 ? Abs(a - b) < ribWide : sides == 8 && Abs(Max(a, b) - (a + b) * 0.70710678) < ribWide)) q = rib; else if (paint != null) q = paint(Atan2(dx, -dz), y); g.Set(x, y0 + y, z, q);
                }
        }
    }
    /// <summary>A round or many-sided wall or slab; r: from the middle to the flat sides, thick 0: solid.</summary>
    static void Drum(Pen g, double cx, double cz, int y0, int y1, double r, double thick, int sides, byte c)
    {
        int k = (int)Ceiling(r * 1.09) + 1; for (int x = (int)Floor(cx) - k; x <= cx + k; x++) for (int z = (int)Floor(cz) - k; z <= cz + k; z++) { double d = Off(x + 0.5 - cx, z + 0.5 - cz, sides); if (d <= r && (thick <= 0 || d > r - thick)) g.Box(x, y0, z, x + 1, y1, z + 1, c); }
    }
    /// <summary>A dial on a wall: ring, twelve marks, two hands.</summary>
    static void Dial(Pen w, int cx2, int cy2, double r, byte face, byte rim, byte hand, int o = 1)
    {
        double cx = cx2 / 2.0, cy = cy2 / 2.0; if (r < 6)
        {
            // small: a light face, a rim if there is room, two strokes for the hands
            int k = Max(1, (int)Round(r)), a = (int)Floor(cx - k + 0.01), n = 2 * k + (cx2 & 1), b = (int)Floor(cy - k + 0.01); for (int x = 0; x < n; x++) for (int y = 0; y < n; y++) { double u = x + 0.5 - n / 2.0, v = y + 0.5 - n / 2.0, d = Sqrt(u * u + v * v); if (d > n / 2.0 + 0.1) continue; w.Box(a + x, b + y, -o, a + x + 1, b + y + 1, 1, k > 2 && d > n / 2.0 - 0.95 ? rim : face); }
            int mx = a + n / 2, my = b + n / 2; if (k > 1) { w.Box(mx, my, -o, mx + 1, my + Max(1, k - 1), 1, hand); w.Box(mx, my, -o, mx + Max(1, k - 1), my + 1, 1, hand); } return;
        }
        for (int x = (int)Floor(cx - r) - 1; x <= cx + r + 1; x++) for (int y = (int)Floor(cy - r) - 1; y <= cy + r + 1; y++)
            {
                double u = x + 0.5 - cx, v = y + 0.5 - cy, d = Sqrt(u * u + v * v); if (d > r) continue; double an = Atan2(u, v), one = PI / 6, b = an - Round(an / one) * one; double edge = r > 10 ? 2 : r > 4 ? 1.2 : 0.8; byte c = face; int f = o;
                if (d > r - edge) { c = rim; f = o + 1; } else if (r > 4 && d > r * 0.72 && Abs(d * Sin(b)) < (r > 10 ? 1 : 0.6) && d < r - edge - (r > 10 ? 0.7 : 0)) c = hand;
                double Hand(double w2, double far) { double along = u * Sin(w2) + v * Cos(w2), off = Abs(u * Cos(w2) - v * Sin(w2)); return along > -r * 0.12 && along < far ? off : 99; } if (Hand(-PI / 3, r * 0.5) < (r > 10 ? 1.3 : 0.7) || Hand(PI / 3.0, r * 0.74) < (r > 10 ? 0.9 : 0.6)) { c = hand; f = o + (r > 6 ? 1 : 0); }
                w.Box(x, y, -f, x + 1, y + 1, 1, c);
            }
    }
    /// <summary>A stack on a roof with a cap and pots.</summary>
    static void Stack(Pen g, int x0, int z0, int x1, int z1, int y0, int y1, byte c, byte cap, byte pot)
    {
        g.Box(x0, y0, z0, x1, y1, z1, c); int k = g.V(2, 1, 1, 0); if (g.Q < 2) g.Box(x0 - 1, y1 - g.V(9, 5, 0, 0), z0 - 1, x1 + 1, y1 - g.V(7, 4, 0, 0), z1 + 1, c); g.Box(x0 - (k > 0 ? 1 : 0), y1 - k, z0 - (k > 0 ? 1 : 0), x1 + (k > 0 ? 1 : 0), y1, z1 + (k > 0 ? 1 : 0), cap); if (g.Q < 2) g.Box(x0 - 2 + g.Q, y1, z0 - 2 + g.Q, x1 + 2 - g.Q, y1 + g.V(2, 1, 0, 0), z1 + 2 - g.Q, cap);
        if (pot == 0) return; int y = y1 + g.V(2, 1, 0, 0), p = g.V(4, 2, 1, 1), h = g.V(7, 4, 2, 1); bool alongX = x1 - x0 >= z1 - z0; int len = alongX ? x1 - x0 : z1 - z0, n = Max(1, (len + g.V(3, 2, 1, 1)) / (p + g.V(3, 2, 1, 1)));
        for (int i = 0; i < n; i++) { int s = Spread(n, len - g.V(2, 0, 0, 0), p, i) + g.V(1, 0, 0, 0), a = alongX ? x0 + s : x0 + (x1 - x0 - p) / 2, b = alongX ? z0 + (z1 - z0 - p) / 2 : z0 + s; g.Box(a, y, b, a + p, y + h, b + p, pot); if (g.Q == 0) { g.Box(a - 1, y + h - 2, b - 1, a + p + 1, y + h - 1, b + p + 1, pot); g.Box(a + 1, y + h - 3, b + 1, a + p - 1, y + h, b + p - 1, 0); } }
    }
    /// <summary>Steps in front of a door, n of them; wide: the top one, side: how much each lower one is wider to both sides.</summary>
    static void Steps(Pen w, int cx2, int wide, int n, int rise, int run, int side, int landing, byte c) { for (int i = 0; i < n; i++) { int k = n - 1 - i, a = (cx2 - wide) / 2 - k * side, b = (cx2 + wide) / 2 + k * side; w.Box(a, i * rise, -landing - k * run, b, (i + 1) * rise, 0, c); } }
    // ---- gables ----
    /// <summary>The outline of a gable: its height over the eaves for every voxel of its width n; rise: the height of the roof behind it.
    /// 0 straight, 1 stepped, 2 spout, 3 neck, 4 bell, 5 curves with a round top, 6 volutes with a pediment, 7 flat segment, 8 steps with round tops.</summary>
    static int[] Gable(int kind, int n, int rise, int steps)
    {
        var t = new int[n]; double Hollow(double k) => 1 - Sqrt(Max(0, 1 - k * k)); double Full(double k) => Sqrt(Max(0, 1 - Sq(1 - k)));
        for (int x = 0; x < n; x++)
        {
            int e = Min(x, n - 1 - x); double k = (e + 0.5) / (n / 2.0), v; switch (kind)
            {
                case 1: { int i = Min(steps - 1, (int)(k * steps)); v = (i + 1.35) / steps; break; }
                case 2: v = k > 0.8 ? 1.14 : k * 1.02 + 0.04; break;
                case 3: v = k < 0.46 ? 0.14 + 0.5 * Hollow(k / 0.46) : k < 0.5 ? 1 : 1 + 0.16 * (k - 0.5) / 0.5; break;
                case 4: v = k < 0.55 ? 0.1 + 0.56 * Hollow(k / 0.55) : k < 0.72 ? 0.66 + 0.26 * Full((k - 0.55) / 0.17) : 0.95 + 0.14 * Sqrt(1 - Sq((1 - k) / 0.28)); break;
                case 5: v = k < 0.22 ? 0.06 + 0.3 * Full(k / 0.22) : k < 0.3 ? 0.38 : k < 0.58 ? 0.38 + 0.34 * Hollow((k - 0.3) / 0.28) : 0.76 + 0.3 * Sqrt(Max(0, 1 - Sq((1 - k) / 0.42))); break;
                case 6: v = k < 0.1 ? 0.24 : k < 0.5 ? 0.24 + 0.4 * Hollow((k - 0.1) / 0.4) : k < 0.56 ? 0.92 : 0.92 + 0.2 * (k - 0.56) / 0.44; break;
                case 7: v = 0.3 + 0.72 * Sqrt(1 - Sq(1 - k)); break;
                case 8: { double s = k * steps; int i = Min(steps - 1, (int)s); double f = s - i; v = (i + 0.55 + 0.45 * Sqrt(Max(0, 1 - Sq(i == steps - 1 ? 1 - f : 2 * f - 1)))) / steps + 0.12; break; }
                default: v = k; break;
            }
            t[x] = Max(1, (int)Round(v * rise));
        }
        return t;
    }
    /// <summary>Builds a gable wall by its outline: z0..z1 its thickness, cope: the stone on its edge, wide voxels of it, standing out by o; slab: only on what looks up (steps).</summary>
    static void Raise(Pen w, int[] top, int y, int z0, int z1, byte c, byte cope, int wide, int o, bool slab)
    {
        int n = top.Length; int T(int x) => x < 0 || x >= n ? 0 : top[x];
        for (int x = 0; x < n; x++)
        {
            int h = top[x], low = h - wide; if (!slab) for (int k = 1; k <= wide; k++) low = Min(low, Min(T(x - k), T(x + k)) - 1); low = Max(0, low);
            w.Box(x, y, z0, x + 1, y + low, z1, c); w.Box(x, y + low, z0 - o, x + 1, y + h, z1 + o, cope);
            if (slab && o > 0) for (int s = -1; s < 2; s += 2) if (T(x + s) < h - wide) w.Box(s < 0 ? x - o : x + 1, y + h - wide, z0 - o, s < 0 ? x : x + 1 + o, y + h, z1 + o, cope);
        }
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
}
