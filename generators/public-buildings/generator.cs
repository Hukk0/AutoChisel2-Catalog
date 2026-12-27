using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class PublicBuildingsGenerator : IShapeGenerator
{
    public string Name => "PublicBuildings";
    public string DisplayName => Lang.L("Public buildings", "Общественные здания");
    public string Description => Lang.L(
        "Seventeen kinds of public buildings: a theatre with stepped gables, an opera with a portico, a theatre with a round front, a country station, a great station with a glass train shed, a museum, a round library, an academy, a school, a bank, market halls, a fire station, a circus, an observatory, a spa hall and a parliament. The middle of the front, wings, ends, domes, towers, what stands behind, columns, roofs, windows and the name on the front can be changed. Materials are real blocks of the game. Inside are floors and what belongs there: a stage, a ring, rails, shelves, stalls.",
        "Семнадцать видов общественных зданий: театр со ступенчатыми щипцами, опера с портиком, театр с круглым фасадом, маленькая станция, большой вокзал со стеклянным дебаркадером, музей, круглая библиотека, академия, школа, банк, рынки, пожарная часть, цирк, обсерватория, курзал и парламент. Меняются середина фасада, крылья, концы, купола, башни, пристройки сзади, колонны, крыши, окна и название на фасаде. Материалы — настоящие блоки игры. Внутри перекрытия и своя обстановка: сцена, манеж, рельсы, полки, прилавки.");

    static readonly string[] Kinds = {
        "Obergrad|Theatre with stepped gables (Obergrad)|Театр со ступенчатыми щипцами (Оберград)", "Opera|Opera with a portico|Опера с портиком", "Rondel|Theatre with a round front|Театр с круглым фасадом", "Station|Country station|Станция в маленьком городе", "Terminus|Great station with a train shed|Большой вокзал с дебаркадером", "Museum|Museum with a colonnade|Музей с колоннадой",
        "Library|Round library with a dome|Круглая библиотека с куполом", "Academy|Academy with a curved front and a tower|Академия с вогнутым фасадом и башней", "School|School with a bell turret|Школа с башенкой и колоколом", "Bank|Corner bank with a dome|Угловой банк с куполом", "Market|Covered market with towers|Крытый рынок с башнями", "Halle|Open market hall on posts|Торговый навес на столбах",
        "Firehouse|Fire station with a look-out tower|Пожарная часть с каланчой", "Circus|Circus|Цирк", "Observatory|Observatory with three domes|Обсерватория с тремя куполами", "Spa|Spa hall with arcades|Курзал с галереями", "Parliament|Parliament with a high dome|Парламент с высоким куполом" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    static readonly string[] Fronts = { "Auto|As the kind has it|Как у вида", "Plain|Door in the wall|Дверь в стене", "Portico|Columns with a pediment|Колонны с фронтоном", "Columns|Columns with a balcony|Колонны с балконом", "Loggia|Columns before a deep porch|Колонны перед глубоким входом", "Arch|Great arched window|Огромное арочное окно", "Round|Round front with arches|Полукруглый фасад с арками", "Gates|Row of wide gates|Ряд широких ворот" };
    static readonly string[] Overs = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Turret|Clock turret|Башенка с часами", "Dome|Dome|Купол", "Drum|Dome on a ring of columns|Купол на барабане с колоннами", "Slit|Observatory dome|Купол обсерватории", "Attic|Block with statues|Аттик со статуями", "Tower|Square tower|Квадратная башня" };
    static readonly string[] Ends0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Blocks|Blocks with a roof of their own|Корпуса со своей крышей", "Gables|Blocks with gables|Корпуса со щипцами", "Domes|Blocks with little domes|Корпуса с малыми куполами", "Towers|Towers|Башни" };
    static readonly string[] Behinds = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Hall|Lower hall|Зал пониже", "Stage|High stage house|Высокая сценическая коробка", "Shed|Train shed of iron and glass|Дебаркадер из железа и стекла", "Canopy|Platform with a canopy|Перрон с навесом" };
    static readonly string[] Towers0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Side|One at the side|Одна сбоку", "Pair|Two beside the middle|Две по бокам середины", "Corner|Round one at the corner|Круглая на углу" };
    static readonly string[] Tops = { "Auto|As the kind has it|Как у вида", "Pyramid|Pyramid|Шатёр", "Dome|Square dome with spikes|Квадратный купол со шпилями", "Bell|Bell roof with a lantern|Колокол с фонариком", "Onion|Onion|Луковица", "Battle|Battlements|Зубцы", "Saddle|Saddle roof with gables|Двускатная крыша со щипцами", "Needle|Needle|Игла", "Lookout|Open look-out|Открытая дозорная площадка", "Flat|Openwork parapet|Ажурный парапет" };
    static readonly string[] Roofs = { "Auto|As the kind has it|Как у вида", "Gables|With gables|Со щипцами", "Hip|Hipped|Вальмовая", "Mansard|Mansard|Мансардная", "Flat|Almost flat behind a parapet|Почти плоская за парапетом" };
    static readonly string[] Gables = { "Auto|As the kind has it|Как у вида", "Straight|Straight, coped|Прямые", "Stepped|Stepped|Ступенчатые", "Neck|Neck|С шеей", "Bell|Bell-shaped|Колоколом", "Curved|Curved, round top|Фигурные", "Volutes|With volutes|С волютами", "Rounds|Steps with round tops|Ступени с полукружиями", "Pediment|Pediment|Фронтоны" };
    static readonly string[] Crowns = { "Auto|As the kind has it|Как у вида", "Eaves|Eaves|Свес крыши", "Lace|Openwork parapet|Ажурный парапет", "Balusters|Balustrade|Балюстрада", "Battle|Battlements|Зубцы", "Attic|High parapet with a crest|Высокий парапет с гребнем" };
    static readonly string[] Windows = { "Auto|As the kind has it|Как у вида", "Tracery|Pointed, stone tracery|Стрельчатые с каменным узором", "Lancet|Pointed, narrow|Стрельчатые узкие", "Cross|Straight, stone cross|Прямые с каменным крестом", "Round|Round-headed|Полукруглые", "Pairs|Round-headed pairs|Парные полукруглые", "Segment|Low-arched|Лучковые", "Straight|Straight with a cornice|Прямые с карнизом", "Large|Large, many panes|Большие, мелкая расстекловка" };
    static readonly string[] Piers0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Strips|Flat strips|Плоские лопатки", "Pilasters|Pilasters|Пилястры", "Halves|Half columns|Полуколонны", "Buttresses|Buttresses|Контрфорсы", "Blocks|Strips of blocks|Рустованные лопатки", "Frame|Frame round panels|Рама вокруг филёнок" };
    static readonly string[] Orders = { "Auto|As the kind has it|Как у вида", "Tuscan|Tuscan|Тосканские", "Doric|Doric, fluted|Дорические", "Ionic|Ionic|Ионические", "Corinthian|Corinthian|Коринфские", "Gothic|Round piers|Круглые столбы", "Posts|Square posts|Квадратные столбы" };
    static readonly string[] Awnings = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Glass|Glass on iron arms|Стекло на железе", "Tiles|Little tiled roof|Черепичный козырёк" };
    static readonly string[] YesNo = { "Auto|As the kind has it|Как у вида", "Yes|Yes|Да", "No|No|Нет" };
    static readonly string[] Signs = { "Cock|Weathercock|Петушок", "Ball|Ball|Шар", "Star|Star|Звезда", "Cross|Cross|Крест", "None|Nothing|Ничего" };
    static readonly string[] Doors = { "Closed|Doors closed|Двери закрыты", "Open|Open doorway|Открытый проём" };
    static readonly string[] Insides = { "All|Floors and what belongs there|Перекрытия и обстановка", "Floors|Only floors and steps|Только перекрытия и лестницы", "Empty|Only walls and roof|Только стены и крыша" };
    const string Stones = "Auto Claystone ClayBricks Sandstone SandBricks Limestone LimeBricks Chalk ChalkBricks Granite GraniteBricks GraniteCobble GraniteAged Andesite AndesiteBricks AndesiteCobble Basalt BasaltBricks Shale ShaleBricks Slate Conglomerate Phyllite PhylliteBricks Bauxite Travertine WhiteMarble GreenMarble RedMarble RedBrick OrangeBrick TanBrick BrownBrick CreamBrick BlackBrick Clinker Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubGreen DaubAsh Oak Larch Pine Walnut Aged";
    const string Covers = "Auto TileGray TileRed TileOrange TileBrown TileBlack TileCream TileTan TileCopper Slate Lead OldCopper Copper GreenMarble Gold Aged Oak Larch";
    const string Glasses = "Glass Quartz GreenGlass BlueGlass VioletGlass YellowGlass SmokyGlass VintageGlass";
    const string Woods = "Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Purpleheart Cypress Aged Iron Bronze GreenMarble RedMarble";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Menu("scale", "Scale", "Масштаб", Scales, 2), Slider("mid", "Bays of the middle (0: as the kind)", "Осей в середине (0 — как у вида)", 0, 0, 13), Slider("wide", "Bays of each wing (0: as the kind)", "Осей в каждом крыле (0 — как у вида)", 0, 0, 9), Check("wings", "Wings", "Крылья", true), Slider("storeys", "Storeys (0: as the kind)", "Этажей (0 — как у вида)", 0, 0, 5), Slider("high", "Height of the storeys, %", "Высота этажей, %", 100, 70, 150), Slider("deep", "Depth, %", "Глубина, %", 100, 60, 160), Slider("steps", "Floor above the ground, blocks (0: as the kind)", "Пол над землёй, блоков (0 — как у вида)", 0, 0, 5),
        Menu("front", "Middle of the front", "Середина фасада", Fronts), Slider("columns", "Columns (0: as the kind)", "Колонн (0 — как у вида)", 0, 0, 14), Menu("order", "Columns look", "Вид колонн", Orders), Menu("over", "Over the middle", "Над серединой", Overs), Menu("ends", "Ends", "Концы здания", Ends0), Menu("behind", "Behind the building", "Позади здания", Behinds), Menu("tower", "Towers", "Башни", Towers0), Menu("top", "Tops of the towers", "Верх башен", Tops), Slider("rise", "Height of towers and domes, %", "Высота башен и куполов, %", 100, 50, 180),
        Menu("roof", "Roofs", "Крыши", Roofs), Menu("gable", "Shape of the gables", "Форма щипцов", Gables), Menu("crown", "Edge of the roof", "Край крыши", Crowns), Menu("windows", "Windows", "Окна", Windows), Menu("piers", "Between the windows", "Между окнами", Piers0), Menu("awning", "Over the door", "Над входом", Awnings), Menu("statues", "Statues and urns", "Статуи и вазы", YesNo), Menu("clock", "Clock", "Часы", YesNo), Menu("sign", "Signs on the tops", "Знаки наверху", Signs),
        new ShapeParameter { Id = "text", Label = Lang.L("Name on the front (- : none)", "Название на фасаде (- : без него)"), Type = ParameterType.TextInput, Placeholder = Lang.L("as the kind has it", "как у вида"), Default = "" }, Menu("door", "Doors", "Двери", Doors), Menu("inside", "Inside", "Внутри", Insides), Menu("street", "Pavement and lamps", "Мостовая и фонари", YesNo, 2),
        Menu("wall", "Walls", "Стены", Some(Stones)), Menu("trim", "Trim: windows, columns", "Отделка: окна, колонны", Some(Stones)), Menu("dark", "Second trim", "Вторая отделка", Some(Stones)), Menu("foot", "Foot of the walls", "Цоколь", Some(Stones)), Menu("cover", "Roof tiles", "Кровля", Some(Covers)), Menu("dome", "Domes and tops", "Купола и верхушки", Some(Covers)), Menu("paint", "Doors and gates", "Двери и ворота", Some(Woods)), Menu("glass", "Glass", "Стекло", Some(Glasses)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new House(a, a.On("mirror") ? pen.Mirror() : pen).Build();
        pen.S.BlockAligned = a["scale"] == 0; GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }
    // ---- a building put together from blocks; the middle one begins at x 0 with its front at z 0, z grows into the building, y from the ground ----
    sealed class House
    {
        /// <summary>One block with walls, windows and a roof of its own, in voxels. role: 0 middle, 1 wing, 2 end, 3 hall behind, 4 stage house, 5 tower; shape: 0 straight, 1 round, 3 its front bent inwards (r: the circle, hole: how deep), 4 open on posts.</summary>
        sealed class Part { public int x0, z0, x1, z1, k, ks, ns, roof, gk, crown, pier, role, top = -1, join, edge, shape, hole; public double pitch, r; public bool one, arches; public Plan plan, whole; public Sheet sheet; public int[] ys; public Row[] f, s; public int L => x1 - x0; public int Z => z1 - z0; public int hn => ys[ns]; }
        readonly Args a; Pen g; readonly Pen home; readonly int Q, U, kind; int look, sign; byte S, T, D, F, R, R2, K, K2, G, M, W, W2, P, B0, C, dialFace, dialMark;
        int t, fl, hn, yp, win, over, bw, props = 1, L, Z, n, ks, ns, roof, gk, crown, pier; bool stained, clocks, statues, rustic, dorms, full; double pitch, dk, hi; int[] ys, all; Row[] front, side; Func<int, int> rows; Plan p; Part cur, mid; readonly List<Part> parts = new List<Part>();
        int frontKind, cols, order, overKind, endKind, behind, towers, topKind, awn; string word;
        int V(int f, int h, int q, int m) => g.V(f, h, q, m);
        int B(double b) => (int)Round(b * U);
        int Or(string id, int usual) => a[id] > 0 ? a[id] - 1 : usual;
        public House(Args a, Pen p) { this.a = a; g = home = p; Q = p.Q; U = p.U; kind = a["kind"]; }
        static readonly string[] Main = {   // floor over the ground, middle of the front, columns, order, over it, ends, behind, towers, their top, over the door, statues, clock, look, rustic ground floor, dormers
            "1 0 0 0 0 0 1 0 0 2 0 0 6 0 0", "2 1 8 2 0 0 0 0 1 0 1 0 9 1 0", "1 5 0 3 0 0 2 0 1 0 1 0 9 1 0", "1 0 0 0 0 2 4 0 0 1 0 1 6 0 0", "1 4 0 2 0 1 3 2 1 1 1 1 9 1 1", "3 3 10 2 5 0 0 0 1 0 1 0 9 0 0",
            "2 0 0 3 2 0 0 0 1 0 1 0 9 1 0", "1 0 0 0 0 2 0 1 1 0 0 1 6 0 0", "1 0 0 0 1 2 0 0 2 0 0 1 5 0 0", "1 0 0 3 0 0 0 3 1 0 1 1 9 1 1", "1 4 0 0 0 0 0 2 0 1 0 1 6 0 0", "1 0 0 5 1 0 0 0 2 0 0 1 8 0 0",
            "1 6 0 0 0 0 0 1 7 0 0 0 6 0 0", "1 1 4 3 0 0 0 0 1 0 1 0 9 0 0", "2 1 4 0 4 3 0 0 1 0 0 0 9 0 0", "2 2 4 2 2 3 0 0 1 0 1 0 9 0 0", "3 1 6 3 3 2 0 0 1 0 1 0 9 1 0" };
        // bays, width of one x 10, depth, shift x 10 (wings: behind the middle, ends: before the wings), storeys, height x 10 if it is one hall, roof (0 along the front, 1 to the front, 2 hipped, 3 mansard, 4 flat, 5 leaning), gables, edge, slope, piers
        static readonly string[] Mids = {
            "5 34 19 0 2 0 1 1 0 75 7", "7 30 30 0 3 0 1 7 0 42 2", "7 32 14 0 3 0 2 0 2 45 2", "3 30 10 0 2 0 1 0 0 95 1", "5 38 10 0 1 150 4 0 2 30 2", "11 30 20 0 2 0 4 0 2 30 0",
            "6 30 18 0 2 0 4 0 2 30 2", "5 32 12 0 2 0 0 0 0 110 0", "3 30 12 0 2 0 1 4 0 110 1", "7 30 21 0 3 0 3 0 2 40 2", "3 44 34 0 1 130 1 1 0 80 1", "7 35 14 0 1 45 2 0 0 80 0",
            "3 42 13 0 2 0 1 1 0 95 1", "9 30 26 0 2 0 2 0 0 42 4", "3 36 11 0 2 0 4 0 2 30 2", "3 36 11 0 1 80 4 0 2 30 2", "5 32 18 0 2 0 4 0 2 30 2" };
        static readonly string[] Wings0 = {
            "", "2 30 22 40 2 0 4 0 2 30 2", "2 32 11 40 2 0 4 0 2 30 2", "3 27 8 10 1 0 0 0 0 62 1", "4 30 11 10 2 0 3 0 2 40 2", "", "", "", "4 32 10 10 2 0 0 0 0 85 1", "", "3 26 32 10 1 50 5 0 0 30 1", "", "", "", "3 27 7 20 1 0 4 0 2 30 2", "6 25 5 20 1 55 4 0 2 40 0", "5 28 13 30 2 0 4 0 2 30 2" };
        static readonly string[] Ends1 = { "", "", "", "2 27 10 10 1 0 1 0 0 85 1", "2 30 13 10 2 0 3 0 2 40 2", "", "", "2 40 15 30 2 0 1 0 0 110 0", "2 35 14 20 2 0 1 4 0 105 1", "", "", "", "", "", "1 60 8 5 1 0 4 0 2 30 2", "1 55 7 10 1 60 4 0 2 30 2", "3 30 17 20 2 0 1 7 0 42 2" };
        static readonly string[] Floors0 = { "60 60", "55 50 40", "55 55 35", "45 40", "55 45", "55 50", "55 60", "50 45", "45 45", "55 45 40", "45 40", "45", "50 40", "50 32", "50 40", "55 45", "50 50" };
        static readonly string[] Blocks0 = {   // walls, trim, second trim, foot, roof, domes, doors
            "TanBrick RedBrick Sandstone Chalk TileGray TileGray Walnut", "DaubYellow Plaster Limestone LimeBricks OldCopper OldCopper Oak", "Sandstone Limestone SandBricks SandBricks TileCopper OldCopper Oak", "RedBrick CreamBrick Limestone Granite TileGray Lead GreenMarble", "Limestone Chalk LimeBricks Granite TileGray OldCopper Oak", "Chalk Limestone LimeBricks Granite Lead OldCopper Bronze",
            "Sandstone Limestone SandBricks SandBricks Lead Lead Oak", "Basalt Shale AndesiteBricks GraniteCobble TileBrown TileBrown Oak", "RedBrick Limestone BlackBrick GraniteBricks TileRed OldCopper Oak", "Travertine Limestone Granite GraniteBricks TileBlack OldCopper Walnut", "OrangeBrick Limestone RedBrick LimeBricks TileOrange OldCopper GreenMarble", "Limestone Oak Walnut LimeBricks TileGray TileGray Oak",
            "RedBrick Limestone CreamBrick Granite TileGray Lead Purpleheart", "DaubPink Plaster Limestone GraniteBricks Lead OldCopper Purpleheart", "Chalk Limestone LimeBricks Granite Lead GreenMarble Oak", "Plaster Limestone Chalk Travertine TileCopper GreenMarble Oak", "Limestone Chalk SandBricks Granite Lead GreenMarble Oak" };
        static readonly string[] Words = { "THEATRE ТЕАТР", "OPERA ОПЕРА", "THEATRE ТЕАТР", "STATION СТАНЦИЯ", "RAILWAY ВОКЗАЛ", "MUSEUM МУЗЕЙ", "LIBRARY БИБЛИОТЕКА", "ACADEMY АКАДЕМИЯ", "SCHOOL ШКОЛА", "BANK БАНК", "MARKET РЫНОК", "MARKET РЫНОК", "FIRE ПОЖАРНАЯ", "CIRCUS ЦИРК", "OBSERVATORY ОБСЕРВАТОРИЯ", "KURSAAL КУРЗАЛ", "PARLIAMENT ПАРЛАМЕНТ" };
        void Setup()
        {
            var u = Array.ConvertAll(Main[kind].Split(' '), int.Parse); var b = Blocks0[kind].Split(' '); S = Pick(g, a, "wall", b[0]); T = Pick(g, a, "trim", b[1]); D = Pick(g, a, "dark", b[2]); F = Pick(g, a, "foot", b[3]); R = R2 = Pick(g, a, "cover", b[4]); K = K2 = Pick(g, a, "dome", b[5]); C = Pick(g, a, "paint", b[6]);
            G = Mat(g, a.Text("glass")); M = Mat(g, "Lead"); W = Mat(g, "Oak"); W2 = Mat(g, "Walnut"); P = Mat(g, "GraniteBricks"); B0 = Mat(g, "Iron"); Sash = Mat(g, kind == 7 || kind == 0 || kind == 11 ? "Birch" : kind == 12 || kind == 3 || kind == 8 || kind == 10 ? "Plaster" : "Oak"); Back = Mate = D; Shut = C; look = u[12]; win = 6; sign = new[] { 1, 3, 2, 0, 4 }[a["sign"]];
            tall = a["rise"] / 100.0; hi = a["high"] / 100.0; dk = a["deep"] / 100.0; t = V(16, 8, 3, 2); over = V(6, 3, 1, 1); bw = V(20, 10, 5, 2); th0 = V(12, 6, 3, 2); fl = B(a["steps"] > 0 ? a["steps"] : u[0]); yp = fl + V(6, 3, 1, 1);
            frontKind = Or("front", u[1]); cols = a["columns"] > 0 ? a["columns"] : u[2]; order = Or("order", u[3]); overKind = Or("over", u[4]); endKind = Or("ends", u[5]); behind = Or("behind", u[6]); towers = Or("tower", u[7]); topKind = Or("top", u[8]); awn = Or("awning", u[9]); statues = a["statues"] == 1 || a["statues"] == 0 && u[10] > 0; clocks = a["clock"] == 1 || a["clock"] == 0 && u[11] > 0; rustic = u[13] > 0; dorms = u[14] > 0; full = a["inside"] == 0; open = a["door"] == 1;
            dialFace = Mat(g, look == 9 || look == 5 ? "Plaster" : "Shale"); dialMark = Mat(g, look == 9 || look == 5 ? "Iron" : "Gold"); word = a.Text("text"); if (word == "-") word = ""; else if (word.Length == 0) { var two = Words[kind].Split(' '); word = Lang.L(two[0], two[1]); }
            var f = Array.ConvertAll(Floors0[kind].Split(' '), int.Parse); all = new int[9]; all[0] = fl; for (int i = 0; i < 8; i++) { double v = f[Min(i, f.Length - 1)] / 10.0 * hi; v = Q == 0 ? Max(3, Round(v)) : Max(3, Round(v * 2) / 2); all[i + 1] = all[i] + B(v); }
        }
        /// <summary>Where the blocks stand.</summary>
        void Lay0()
        {
            bool winged = a.On("wings") && (Wings0[kind] != "" || a["wide"] > 0); mid = Make(0, Mids[kind], a["mid"]); mid.shape = kind == 6 || kind == 13 ? 1 : kind == 7 ? 3 : kind == 11 ? 4 : 0; int w = mid.L; if (mid.shape == 1) { w = Max(w, B(9)); mid.x1 = mid.z1 = w; mid.r = w / 2.0; } if (mid.shape == 3) { mid.hole = Min(B(4), Min(w / 3, mid.Z / 3) / U * U); mid.r = (w * w / 4.0 + Sq(mid.hole)) / (2 * mid.hole); }
            int xl = 0, xr = w, zw = 0, tw = towers == 2 ? Square0(w, kind == 4 ? 5 : 4) : 0; if (tw > 0) { int back = mid.shape == 1 ? (int)(mid.r - Sqrt(Sq(mid.r) - Sq(Min(mid.r, w / 2.0 - 1)))) / U * U : 0; for (int s = 0; s < 2; s++) AddTower(s == 0 ? -tw : w, mid.shape == 1 ? (int)(mid.r / U) * U - tw / 2 : -U, tw, kind == 4 ? 8 : kind == 10 ? 4 : 6); xl -= tw; xr += tw; }
            // how far a block of this depth reaches into a round one
            int Into(int d) => mid.shape != 1 ? 0 : (int)Ceiling((mid.r - Sqrt(Max(0, Sq(mid.r) - d * d / 4.0))) / U + 1) * U;
            if (winged) { var spec = Wings0[kind] != "" ? Wings0[kind] : $"3 30 {Max(5, mid.Z * 7 / 10 / U)} 20 {Min(2, mid.ns)} {(mid.one ? 60 : 0)} {(mid.roof == 1 ? 0 : mid.roof)} {mid.gk} {mid.crown} {(int)(mid.pitch * 90)} {(mid.pier == 4 ? 2 : mid.pier)}"; for (int s = 0; s < 2; s++) { var q = Make(1, spec, a["wide"]); int l = q.L, more = tw == 0 || q.roof == 5 ? 0 : tw; if (mid.shape == 1) more += Into(Min(q.Z, w - B(2))); if (more > 0) q.k += Max(1, (int)Round(more * q.k / (double)l)); q.x0 = s == 0 ? -l - more : w; if (mid.shape == 1) q.x0 = s == 0 ? -l + (tw > 0 ? -tw : 0) : w - Into(Min(q.Z, w - B(2))); q.x1 = q.x0 + l + more; Shift(q, mid.shape == 1 ? (w - q.Z) / 2 / U * U : shift); if (q.z1 > mid.z1 && kind != 4 && mid.shape != 1) Shift(q, Max(0, mid.z1 - q.Z)); zw = q.z0; q.arches = kind == 15; parts.Add(q); if (s == 1) { xl = Min(xl, w - q.x1); xr = Max(xr, q.x1); } } }
            if (endKind > 0 && endKind < 4) { var spec = Ends1[kind] != "" ? Ends1[kind] : $"2 30 {Max(5, mid.Z * 6 / 10 / U)} {(zw > 0 ? 10 : 0)} {Min(2, mid.ns)} {(mid.one ? 70 : 0)} {(mid.roof == 4 ? 4 : 2)} {mid.gk} {mid.crown} {Max(40, (int)(mid.pitch * 100))} {(mid.pier == 4 ? 2 : mid.pier)}"; for (int s = 0; s < 2; s++) { var q = Make(2, spec, 0); int l = q.L, into = xl == 0 ? Into(q.Z) : 0; q.x0 = s == 0 ? xl - l : xr - into; q.x1 = q.x0 + l + into; Shift(q, mid.shape == 1 && xl == 0 ? (w - q.Z) / 2 / U * U : Max(-B(3), zw - shift)); if (a["roof"] == 0) { if (endKind == 2 && q.roof != 1) { q.roof = 1; q.pitch = Max(q.pitch, 0.6); } if (endKind == 1 && q.roof == 1) q.roof = 2; if (endKind == 3) q.roof = 4; } if (endKind == 3) q.top = 20; parts.Add(q); if (s == 1) { xr = q.x1; xl = w - xr; } } }
            else if (endKind == 4) { int e = Square0(w, 5), z = Max(-U, zw - U); if (mid.shape == 1 && xl == 0) z = (w - e) / 2 / U * U; for (int s = 0; s < 2; s++) AddTower(s == 0 ? xl - e : xr, z, e, 6); xl -= e; xr += e; }
            if (towers == 1) { int e = Square0(w, kind == 12 ? 4 : 5); AddTower(xr - (mid.shape == 1 && xr == w ? Into(e) - U : 0), mid.shape == 1 && xr == w ? (w - e) / 2 / U * U : kind == 7 ? -B(2) : zw + (kind == 12 ? U : 0), e, kind == 12 ? 9 : 8); }
            if (overKind == 6) { int e = Square0(w, w > B(14) ? 5 : 4); if (((w - e) / U & 1) == 1) e += e + U <= w ? U : -U; AddTower((w - e) / 2, mid.shape == 3 ? mid.hole - U : -U, Max(B(2), e), kind == 11 ? 6 : 9); frontKind = frontKind == 6 ? 6 : 0; }
            int zb = mid.z1; if (behind == 1) { var q = Make(3, "5 30 20 0 1 90 1 1 0 70 7", 0); q.k = Max(1, mid.k); int l = Max(B(3), (int)(mid.shape == 1 ? w * 0.7 / U / 2 : (w - 2 * U) / U / 2.0 + 0.6) * 2 * U - ((w / U & 1) == 0 ? 0 : U)), d = B(Round(20 * dk)); l = Min(l, w); zb -= Into(l); q.x0 = (w - l) / 2; q.x1 = q.x0 + l; q.z0 = zb; q.z1 = mid.z1 + d; q.pier = a["piers"] > 0 ? q.pier : mid.pier == 4 ? 2 : mid.pier; q.gk = a["gable"] > 0 ? q.gk : mid.gk; q.roof = a["roof"] > 0 ? q.roof : mid.roof == 4 ? 4 : mid.roof == 2 ? 2 : 1; q.crown = a["crown"] > 0 ? q.crown : mid.crown; q.ys = new[] { fl, Max(fl + B(4), Min(mid.hn - U, fl + B(Round(9 * hi)))) }; parts.Add(q); }
            if (behind == 2) { var q = Make(4, "3 40 12 0 1 90 1 7 0 50 1", 0); int l = Max(B(5), (int)Round(w * 0.66 / U / 2) * 2 * U + (w / U % 2 == 0 ? 0 : -U)), d = B(Round(12 * dk)); l = Min(l, w); zb -= Into(l); q.x0 = (w - l) / 2; q.x1 = q.x0 + l; q.z0 = zb; q.z1 = mid.z1 + d; q.roof = a["roof"] > 0 ? q.roof : 1; q.ys = new[] { fl, mid.hn + B(Round(6 * Sqrt(tall))) }; parts.Add(q); }
            // a round front in two tiers, the upper storeys stand back
            if (frontKind == 5) { if (mid.shape != 0) frontKind = 0; else for (int i = 0; i < (mid.ns > 2 ? 2 : 1); i++) { int d = (int)Min(w * 0.84, B(19)) - i * B(5); if (((d ^ w) & 1) == 1) d--; if (d < B(3)) break; var q = new Part { role = 6, shape = 1, r = d / 2.0, x0 = (w - d) / 2, x1 = (w + d) / 2, z0 = -d / 2, z1 = d - d / 2, k = Max(3, (int)(d / 3.0 / U)), ns = i > 0 ? mid.ns : Min(2, mid.ns), roof = i > 0 ? 2 : 4, pitch = i > 0 ? Max(0.4, mid.pitch) : 0.15, crown = i > 0 ? mid.crown : 2, pier = i > 0 ? 2 : 4 }; q.ys = new int[q.ns + 1]; Array.Copy(mid.ys, q.ys, q.ns + 1); if (q.ns == mid.ns && i == 0) q.ys[q.ns] = Max(q.ys[q.ns - 1] + B(3), q.ys[q.ns] - B(1)); parts.Add(q); } }
            parts.Add(mid); foreach (var q in parts) if (q.roof == 5) { q.pitch = Min(q.pitch, (mid.hn - q.hn - B(1)) / (double)(q.L + over)); if (q.pitch < 0.12) { q.roof = 4; q.pitch = 0.3; } } foreach (var q in parts) { q.ks = q.role == 5 ? 1 : Max(1, (int)Round(q.Z / (double)U / (q.L / (double)U / q.k))); if (q.shape == 1) q.k = Max(8, (int)Round(PI * q.k / 4) * 4); q.f = new Row[q.ns]; q.s = new Row[q.ns]; if (q.shape != 4) for (int i = 0; i < q.ns; i++) { q.f[i] = Usual1(q, i); int c = a["windows"]; if (c > 0 && q.f[i] != null && !q.f[i].open && q.role != 5) q.f[i] = Chosen(q.f[i], c); q.s[i] = q.f[i] == null ? null : q.f[i].open ? q.f[i].With(o => { o.open = false; o.high -= 1.4; o.sill = 1; o.wide = Min(o.wide, 1.4); }) : kind == 10 && q == mid ? q.f[i].With(o => { o.wide = 1.8; o.high = 2.2; o.sill = (mid.hn - fl) / (double)U - 3; }) : q.f[i]; } }
            parts.Sort((x, y) => x.role == 5 != (y.role == 5) ? (x.role == 5 ? 1 : -1) : x.hn != y.hn ? x.hn.CompareTo(y.hn) : x.role != y.role ? y.role.CompareTo(x.role) : x.x0.CompareTo(y.x0)); foreach (var q in parts) for (int s = 0; s < 4; s++) if (q.shape != 1 && Joined(q, s)) q.join |= 1 << s;
        }
        /// <summary>The width of a square tower that suits the parity of the middle.</summary>
        int Square0(int w, double usual) => Max(B(3), Min(B(usual), w / 2 / U * U));
        static void Shift(Part q, int z) { q.z1 += z - q.z0; q.z0 = z; }
        int shift;
        Part Make(int role, string spec, int k0)
        {
            var v = Array.ConvertAll(spec.Split(' '), int.Parse); int st = a["storeys"]; var q = new Part { role = role, k = k0 > 0 ? k0 : v[0], ns = v[4], one = v[5] > 0, roof = v[6], gk = v[7], crown = v[8], pitch = v[9] / 100.0, pier = v[10] }; shift = B(Round(v[3] / 10.0));
            if (st > 0 && !q.one) q.ns = Min(7, st + (role == 0 && Wings0[kind] != "" && a.On("wings") ? Max(0, v[4] - 2) : 0)); if (q.one) { q.ns = 1; q.ys = new[] { fl, fl + B(Max(3, Round(v[5] / 10.0 * hi))) }; } else { q.ys = new int[q.ns + 1]; Array.Copy(all, q.ys, q.ns + 1); }
            int r = a["roof"]; if (r > 0 && !(q.roof == 5 && r != 4)) q.roof = r == 1 ? role == 1 ? 0 : role == 0 && q.roof == 0 ? 0 : 1 : r == 2 ? 2 : r == 3 ? 3 : 4; if (r == 1 && q.pitch < 0.4) q.pitch = 0.7; if (r == 2 && q.pitch < 0.4) q.pitch = 0.55; if (a["gable"] > 0) q.gk = a["gable"] - 1; if (a["crown"] > 0) q.crown = a["crown"] - 1; if (a["piers"] > 0) q.pier = new[] { 0, 1, 2, 4, 5, 6, 7 }[a["piers"] - 1];
            int l = B(Max(role == 0 ? 5 : 3, Round(q.k * v[1] / 10.0 + 0.01))), d = B(Max(role == 1 ? 4 : 5, Round(v[2] * dk))); q.x1 = l; q.z1 = d; return q;
        }
        void AddTower(int x0, int z0, int tw, double up)
        {
            int yt = mid.hn + B(Max(2, Round(up * Sqrt(tall)))); if (mid.roof < 3 && mid.roof != 1) yt = Max(yt, mid.hn + B(4)); var y = new List<int>(mid.one ? new[] { all[0], all[1], all[2] } : mid.ys); while (y.Count > 1 && y[y.Count - 1] > yt - B(3.5)) y.RemoveAt(y.Count - 1); while (yt - y[y.Count - 1] > B(6.5)) y.Add(y[y.Count - 1] + B(Round(4.5 * Sqrt(hi)))); y.Add(yt);
            parts.Add(new Part { role = 5, x0 = x0, x1 = x0 + tw, z0 = z0, z1 = z0 + tw, k = 1, ks = 1, ns = y.Count - 1, ys = y.ToArray(), roof = 9, top = topKind, pitch = 1, pier = mid.pier == 7 ? 7 : look == 9 ? 6 : mid.pier == 0 ? 0 : 1 });
        }
        /// <summary>The windows of a storey as the kind has them.</summary>
        Row Usual1(Part q, int i)
        {
            double h = (q.ys[i + 1] - q.ys[i]) / (double)U; bool low = i == 0, last = i == q.ns - 1 && q.ns > 2; if (q.role == 4) return new Row { head = 2, wide = 1.8, high = h * 0.3, sill = h * 0.6, frame = 1, blind = true };
            if (q.role == 5) { if (i == q.ns - 1) return topKind == 7 ? new Row { head = 2, wide = 0.8, high = Min(2, h - 1.6), sill = 0.9, frame = 1, rows = 1 } : new Row { head = 2, lights = 2, pic = 1, wide = 2, high = Min(3.4, h - 1.8), sill = Max(0.8, h * 0.24), frame = 2 }.With(o => { if (clocks) { o.high = h * 0.34; o.sill = h * 0.14; } }); return new Row { head = kind == 4 ? 0 : 2, wide = 0.9, high = Min(2.2, h - 1.8), sill = 1.1, frame = 1, rows = 2, hood = kind == 4 ? 1 : 0 }; }
            if (q.arches) return new Row { head = 2, wide = 1.8, high = h - 0.9, sill = 0, frame = 4, key = true, open = true }; if (q.one && kind != 13) return q.role == 1 ? new Row { head = 2, wide = 1.5, high = h * 0.52, sill = h * 0.2, frame = 4, rows = 3, cols = 2, key = true } : new Row { head = 2, wide = 1.9, high = h * 0.56, sill = h * 0.2, frame = kind == 0 || q.role == 3 ? 2 : 4, lights = kind == 0 ? 2 : 1, pic = 1, rows = 4, cols = 3, key = kind != 0 };
            switch (kind)
            {
                case 0: return new Row { head = 2, lights = 2, pic = 1, wide = 2, high = Min(3.6, h - 2), sill = 1, frame = 2, rows = 1 };
                case 1: case 9: return low ? new Row { head = 2, wide = 1.4, high = h - 2.2, sill = 0.9, frame = 4, key = true, rows = 2 } : last ? new Row { head = 0, wide = 1.15, high = Max(1.2, h - 2.4), sill = 0.9, frame = 1, rows = 1, cols = 2 } : new Row { head = 0, wide = 1.3, high = h - 2.1, sill = 0.7, frame = 1, hood = 6, rows = 3, apron = 1 };
                case 2: return low ? new Row { head = 2, wide = 1.7, high = h - 2, sill = 0.8, frame = 4, key = true, rows = 2 } : last ? new Row { head = 0, wide = 1.3, high = Max(1.1, h - 2.2), sill = 0.8, frame = 1, rows = 1 } : new Row { head = 2, wide = 1.7, high = h - 1.9, sill = 0.7, frame = 1, hood = 4, key = true, rows = 3, apron = 1 };
                case 3: return low ? new Row { head = 1, wide = 1.3, high = Min(2.6, h - 1.4), sill = 0.8, frame = 4, rows = 2 } : new Row { head = 2, lights = 2, pic = 1, wide = 1.7, high = Min(2.5, h - 1.4), sill = 0.8, frame = 4, rows = 1 };
                case 4: return low ? new Row { head = 2, wide = 1.7, high = h - 1.7, sill = 0.7, frame = 4, key = true, rows = 2 } : new Row { head = 0, wide = 1.4, high = h - 1.9, sill = 0.7, frame = 1, hood = 3, rows = 3, apron = 1 };
                case 5: return low ? new Row { head = 0, wide = 1.3, high = 2, sill = 1.6, frame = 1, rows = 1 } : new Row { head = 0, wide = 1.4, high = h - 2, sill = 0.6, frame = 1, hood = 1, rows = 3 };
                case 7: return new Row { head = 2, wide = 1.4, high = Min(2.9, h - 1.5), sill = 0.9, frame = 2, rows = 2 };
                case 8: return new Row { head = 1, wide = 2, high = Min(3, h - 1.3), sill = 0.8, frame = 4, rows = 4, cols = 4, apron = low ? 0 : 1, key = true };
                case 12: return new Row { head = 1, lights = 2, wide = 1.8, high = Min(2.3, h - 1.4), sill = 0.8, frame = 4, rows = 2 };
                case 13: return low ? new Row { head = 2, wide = 1.5, high = h - 1.8, sill = 0.9, frame = 4, rows = 2, key = true } : new Row { head = 9, wide = 1.5, high = 1.5, sill = 0.35, frame = 2, rows = 0 };
                case 14: return new Row { head = low ? 1 : 0, wide = 1.2, high = Min(2.7, h - 1.7), sill = 0.8, frame = 1, hood = low ? 0 : 2, rows = 3, key = low };
                case 16: return low ? new Row { head = 1, wide = 1.3, high = h - 2.1, sill = 0.9, frame = 1, rows = 3, key = true } : new Row { head = 0, wide = 1.3, high = h - 2.1, sill = 0.7, frame = 1, hood = 6, rows = 3, apron = 1 };
                default: return new Row { head = 2, wide = 1.3, high = Min(3, h - 1.6), sill = 0.8, frame = 1, rows = 2, key = true };
            }
        }
        static Row Chosen(Row r, int w) => r.With(q => { q.cross = false; q.lights = 1; q.pic = 0; q.hood = 0; q.frame = 1; q.key = false; switch (w) { case 1: q.head = 3; q.lights = 2; q.pic = 1; q.frame = 2; q.wide = 1.8; break; case 2: q.head = 4; q.frame = 2; q.wide = 0.9; break; case 3: q.head = 0; q.lights = 2; q.cross = true; q.wide = 1.7; break; case 4: q.head = 2; q.wide = 1.4; q.key = true; break; case 5: q.head = 2; q.lights = 2; q.pic = 1; q.wide = 1.9; break; case 6: q.head = 1; q.wide = 1.4; q.frame = 4; break; case 7: q.head = 0; q.wide = 1.3; q.hood = 1; break; default: q.head = 1; q.wide = 2.2; q.cols = 4; q.rows = 4; q.frame = 4; break; } });
        // ---- what every block needs ----
        /// <summary>A flat wall drawn on a sheet of its own and bent round a middle afterwards; span: the angle it takes, mid: where its middle looks (0 the front), hollow: its face looks to the middle.</summary>
        sealed class Sheet { public Pen w; public int len; public double cx, cz, r, span, mid; public bool hollow; }
        void Bend(Sheet s, Part of, int y0, int y1, int before, int behind)
        {
            // where two places of a ring get the same column of the sheet and the next column none, one of the two gets that, so no line of a letter is lost
            int k = (int)Ceiling(s.r + Max(before, behind)) + 1; var rings = new List<(double an, int x, int z)>[before + behind]; for (int i = 0; i < rings.Length; i++) rings[i] = new List<(double, int, int)>(); for (int x = (int)s.cx - k; x <= s.cx + k; x++) for (int z = (int)s.cz - k; z <= s.cz + k; z++)
                {
                    double dx = x + 0.5 - s.cx, dz = z + 0.5 - s.cz, d = Sqrt(dx * dx + dz * dz); int deep = (int)Floor(s.hollow ? d - s.r : s.r - d); if (deep < -before || deep >= behind) continue; double an = Atan2(dx, s.hollow ? dz : -dz) - s.mid; if (an > PI) an -= 2 * PI; if (an <= -PI) an += 2 * PI; if (Abs(an) <= s.span / 2 + 1e-9) rings[deep + before].Add((an, x, z));
                }
            for (int deep = -before; deep < behind; deep++)
            {
                var ring = rings[deep + before]; ring.Sort((e, f) => e.an.CompareTo(f.an)); var col = new int[ring.Count]; for (int i = 0; i < col.Length; i++) col[i] = Clamp((int)Floor((ring[i].an / s.span + 0.5) * s.len), 0, s.len - 1); for (int i = 2; i < col.Length - 1; i++) if (col[i] == col[i - 1] + 2) { if (col[i - 2] == col[i - 1]) col[i - 1]++; else if (col[i + 1] == col[i]) col[i]--; } for (int i = 0; i < ring.Count; i++)
                {
                    int x = ring[i].x, z = ring[i].z, u = col[i]; bool hid = of.role == 6 && z >= mid.z1; foreach (var r in parts) hid |= r != of && r.hn >= of.hn && In0(r, x, z); if (hid) continue;
                    for (int y = y0; y < y1; y++) { byte c = s.w.Get(u, y, deep); if (c != 0 || deep >= 0 && (y < of.hn || s == bend0)) home.Set(x, y, z, c); }
                }
            }
        }
        /// <summary>A place belongs to a block; e: so much wider on all sides.</summary>
        static bool In0(Part r, int x, int z, int e = 0) { if (r.shape == 1) return Sq(x + 0.5 - r.x0 - r.r) + Sq(z + 0.5 - r.z0 - r.r) <= Sq(r.r + e); return x >= r.x0 - e && x < r.x1 + e && z >= r.z0 - e && z < r.z1 + e && (r.shape != 3 || z >= r.z0 + r.hole || Sq(x + 0.5 - (r.x0 + r.x1) / 2.0) + Sq(z + 0.5 - r.z0 - r.hole + r.r) >= Sq(r.r - e)); }
        /// <summary>The place before a wall: s its side, x along it.</summary>
        (int x, int z) Before(Part q, int s, int x)
        {
            if (q.shape == 1) { double an = ((x + 0.5) / (2 * PI * q.r) - 0.5) * 2 * PI + PI / q.k, d = q.r + 2; return ((int)Floor(q.x0 + q.r + Sin(an) * d), (int)Floor(q.z0 + q.r - Cos(an) * d)); }
            x = Clamp(x, 0, (s % 2 == 0 ? q.L : q.Z) - 1); return s == 0 ? (q.x0 + x, q.z0 - 1) : s == 1 ? (q.x0 - 1, q.z1 - 1 - x) : s == 2 ? (q.x1 - 1 - x, q.z1) : (q.x1, q.z0 + x);
        }
        /// <summary>The height from which a wall is free: what a lower block beside it hides, 99999 if one as high stands there. x: along the wall.</summary>
        int Bare(Part q, int s, int x) { var c = Before(q, s, x); int top = 0; foreach (var r in parts) if (r != q && In0(r, c.x, c.z)) top = Max(top, r.hn >= q.hn ? 99999 : r.hn + Max(V(4, 2, 1, 1), RoofAt(r, c.x, c.z))); return top; }
        /// <summary>All of this side stands against blocks as high as this one.</summary>
        bool Joined(Part q, int s) { int len = s % 2 == 0 ? q.L : q.Z, e = V(12, 6, 3, 2); return Bare(q, s, e) > 9999 && Bare(q, s, len / 2) > 9999 && Bare(q, s, len - 1 - e) > 9999; }
        int Eav(Part q) => q.shape == 4 ? B(0.9) : q.crown == 0 ? look == 9 ? V(9, 5, 2, 1) : over : q.crown == 4 ? -V(8, 4, 1, 1) : -V(3, 2, 1, 0);
        /// <summary>How far in from the eaves a place of a roof lies; less than 0: no roof there.</summary>
        int Deep(Part q, int x, int z)
        {
            int o = Eav(q), gt = V(6, 3, 1, 1), a = x - q.x0, b = q.x1 - 1 - x, c = z - q.z0, d = q.z1 - 1 - z, j = q.join; if (q.shape == 1) return (int)Floor(q.r + o - Sqrt(Sq(x + 0.5 - q.x0 - q.r) + Sq(z + 0.5 - q.z0 - q.r)));
            if (q.shape == 3) { int far = (q.whole ?? (q.whole = Outline(q, 0, true))).Far(a, c); return far > 9000 ? -1 : o - far; } switch (q.roof)
            {
                case 0: return (j & 2) == 0 && a < gt || (j & 8) == 0 && b < gt ? -1 : Min(c, d) + o;
                case 1: return (j & 1) == 0 && c < gt || (j & 4) == 0 && d < gt ? -1 : Min(a, b) + o;
                case 5: return Min(c, d) < V(6, 3, 1, 1) ? -1 : q.x0 < mid.x0 ? a + o : b + o;
                default: { int e = 99999; if ((j & 1) == 0) e = Min(e, c); if ((j & 2) == 0) e = Min(e, a); if ((j & 4) == 0) e = Min(e, d); if ((j & 8) == 0) e = Min(e, b); return e > 99990 ? 0 : e + o; }
            }
        }
        /// <summary>How high a roof is by the distance from its eaves.</summary>
        Func<int, int> Lift0(Part q) { int th = V(6, 3, 2, 1), run = V(4, 2, 1, 1); if (q.roof != 3) return q.roof == 4 ? Rows(Min(0.3, q.pitch), V(6, 3, 2, 2)) : Rows(q.pitch, run); int steep = B(q.crown > 0 && q.crown < 4 ? 3.6 : 2.9), k = (int)(steep / 2.4); return e => { int e2 = e / run * run; return e2 < k ? (int)(e2 * 2.4) + th : steep + (int)((e2 - k) * 0.42) + th; }; }
        int RoofAt(Part r, int x, int z) { if (r.roof > 5) return 0; int d = Deep(r, x, z); return Max(d < 0 ? 0 : Lift0(r)(d), r.crown > 0 ? V(20, 10, 5, 3) : 0); }
        /// <summary>The outline of a block together with all that are as high; only what belongs to this block is drawn.</summary>
        Plan Outline(Part q, int grow, bool whole = false)
        {
            int m = whole ? B(9) : V(28, 14, 7, 4); var o = new Plan(-m, -m, q.L + m, q.Z + m); foreach (var r in parts) if (r == q || r.hn >= q.hn) { if (r.shape == 0 || r.shape == 4) o.Rect(r.x0 - q.x0 - grow, r.z0 - q.z0 - grow, r.x1 - q.x0 + grow, r.z1 - q.z0 + grow); else for (int x = Max(r.x0 - grow, q.x0 - m); x < Min(r.x1 + grow, q.x1 + m); x++) for (int z = Max(r.z0 - grow, q.z0 - m); z < Min(r.z1 + grow, q.z1 + m); z++) if (In0(r, x, z, grow)) o.Rect(x - q.x0, z - q.z0, x - q.x0 + 1, z - q.z0 + 1); }
            if (cornerR > 0 && q == cornerOf) o.Round(cornerX - q.x0, cornerZ - q.z0, cornerR + grow); if (whole) return o;
            int Way(Part r, int x, int z) { if (r.shape == 1) return (int)Ceiling(Sqrt(Sq(x + 0.5 - r.x0 - r.r) + Sq(z + 0.5 - r.z0 - r.r)) - r.r); int e = Max(Max(r.x0 - x, x - r.x1 + 1), Max(r.z0 - z, z - r.z1 + 1)); return r.shape == 3 && z < r.z0 + r.hole ? Max(e, (int)Ceiling(r.r - Sqrt(Sq(x + 0.5 - (r.x0 + r.x1) / 2.0) + Sq(z + 0.5 - r.z0 - r.hole + r.r)))) : e; }
            return o.Hide((x, z) => { x += q.x0; z += q.z0; if (grow > 0 && q == cornerOf && Sq(x + 0.5 - cornerX) + Sq(z + 0.5 - cornerZ) < Sq(cornerR + grow + V(3, 2, 1, 1))) return true; int w = Way(q, x, z); foreach (var r in parts) if (r != q && r.hn >= q.hn) { int e = Way(r, x, z); if (e <= 0 && (w > 0 || r.hn > q.hn) || e > 0 && (e < w || e == w && w > V(2, 1, 1, 1) && r.hn > q.hn)) return true; } return false; });
        }
        int rim, sides; Part cornerOf; double cornerR, cornerX, cornerZ;
        void Use(Part q)
        {
            cur = q; g = home.At(q.x0, 0, q.z0); L = q.L; Z = q.Z; n = q.k; ks = q.ks; ns = q.ns; ys = q.ys; hn = q.hn; roof = q.roof; gk = q.gk; crown = q.crown; pier = q.pier; pitch = q.pitch; front = q.f; side = q.s; rows = Lift0(q); rim = pier == 7 && q.shape == 0 ? V(20, 10, 4, 2) : 0; sides = q.shape == 1 ? 1 : 4;
            if (q.shape == 1) { if (q.sheet == null) { int len = (int)Round(2 * PI * q.r / q.k) * q.k; q.sheet = new Sheet { w = new Pen(Q), len = len, cx = q.x0 + q.r, cz = q.z0 + q.r, r = q.r, span = 2 * PI, mid = PI / q.k }; int m = V(28, 14, 7, 4); q.plan = new Plan(-m, -m, len + m, B(4)).Rect(-m, 0, len + m, B(4)); } g = q.sheet.w; L = q.sheet.len; Z = B(3); } p = q.plan ?? (q.plan = Outline(q, 0));
        }
        /// <summary>Twice the middle of a bay and the place between two bays; a wide pier may stand at both corners.</summary>
        int Cen(int len, int k, int b) => Mid(len - 2 * rim, k, b) + 2 * rim; int Edg(int len, int k, int e) => Edge(len - 2 * rim, k, e) + rim;
        /// <summary>Something stands before this place of a wall, or there is no wall.</summary>
        static bool Shut0(Pen w, int cx2, int half, int y0, int y1) { for (int i = 0; i < 9; i++) { int x = cx2 / 2 + (i % 3 - 1) * half, y = y0 + (i / 3) * (y1 - y0) / 2; if (w.Get(x, y, -1) != 0 || w.Get(x, y, 0) == 0) return true; } return false; }
        /// <summary>Places of the walls kept for doors, great windows and what stands before them.</summary>
        readonly List<(Part q, int s, int x0, int x1, int y0, int y1)> kept = new List<(Part, int, int, int, int, int)>();
        bool Held(Part q, int s, int x0, int x1, int y0, int y1) { foreach (var k in kept) if (k.q == q && k.s == s && x0 < k.x1 && x1 > k.x0 && y0 < k.y1 && y1 > k.y0) return true; for (int i = 0; i < 3; i++) { int b = Bare(q, s, x0 + (x1 - x0) * i / 2); if (b > 0 && y0 < b + V(5, 3, 1, 1)) return true; } return false; }
        // ---- walls and what is on them ----
        void Walls(Part q)
        {
            Use(q); if (q.shape == 4) { Posts(q); return; } p.Fill(g, 0, yp, -(t - 1), V(4, 2, 1, 0), F); p.Band(g, yp, T, Outs("321", "21", "1", "0")); if (q.shape == 1) Drum(home, q.x0 + q.r, q.z0 + q.r, fl - V(4, 2, 1, 1), fl, q.r - t + 1, 0, 0, P); else p.Fill(g, fl - V(4, 2, 1, 1), fl, -9999, -t, P); p.Fill(g, yp, hn, -(t - 1), 0, S);
        }
        void Openings(Part q)
        {
            Use(q); if (q.shape == 4) return; for (int s = 0; s < sides; s++) { if (s == 0 && q == mid && curve != null) { var c = curve.w; c.Box(0, 0, -V(4, 2, 1, 0), curve.len, yp, t, F); c.Box(0, yp, 0, curve.len, hn, t, S); c.Box(0, yp, -V(3, 2, 1, 0), curve.len, yp + V(2, 1, 1, 0), 0, T); Bays(q, c, curve.len, n, 0); } else Bays(q, Face(g, 0, 0, L, Z, s), s % 2 == 0 ? L : Z, s % 2 == 0 ? n : ks, s); }
            if (q == cornerOf) { var c = bend0.w; c.Box(0, 0, -V(4, 2, 1, 0), bend0.len, yp, t, F); c.Box(0, yp, 0, bend0.len, hn, t, S); c.Box(0, yp, -V(3, 2, 1, 0), bend0.len, yp + V(2, 1, 1, 0), 0, T); Bays(q, c, bend0.len, 5, 4); }
        }
        /// <summary>The windows of one side; s 4: the round corner.</summary>
        void Bays(Part q, Pen w, int len, int k, int s)
        {
            double one = (len - 2 * rim) / (double)k; for (int i = 0; i < ns; i++)
            {
                var r = s == 0 || s == 4 || s == 2 && kind == 10 ? front[i] : side[i]; if (r == null) continue; if (s == 2 && q.role != 5) r = r.With(o => { o.hood = 0; o.apron = 0; }); if (r.wide * U > one * 0.72) r = r.With(o => o.wide = Max(0.5, one * 0.62 / U));
                for (int b = 0; b < k; b++)
                {
                    int c = Cen(len, k, b), gap = Edg(len, k, b + 1) - Edg(len, k, b), y = ys[i] + (r.sill == 0 ? 0 : Max(1, B(r.sill))), half = (int)(r.wide * U * 0.45); if (i == 0 && !r.open) y = Max(y, yp + V(7, 4, 2, 1)); int top = y + B(r.high), e = q.shape == 1 ? V(8, 4, 1, 1) : 0; if (Held(q, s, c / 2 - half - e, c / 2 + half + e, y, top) || Shut0(w, c, half, r.open ? yp + V(4, 2, 1, 1) : y, top - 1)) continue;
                    if (r.open) w.Box(c / 2 - half, fl, -V(9, 5, 2, 1), (c + 1) / 2 + half, yp + V(4, 2, 1, 1), 0, 0); Window(w, c, y, gap, r, t, (Min(b, k - 1 - b) & 1) == 1);
                }
            }
            // little windows in a high foot
            if (fl >= 2 * U && Q < 3 && q.role != 5) for (int b = 0; b < k; b++) { int c = Cen(len, k, b), y = B(0.7), top = y + fl - B(1.4); if (!Held(q, s, c / 2 - U, c / 2 + U, y, top) && w.Get(c / 2, y, -V(4, 2, 1, 0) - 1) == 0 && w.Get(c / 2, y, 0) != 0) Window(w.At(0, 0, -V(4, 2, 1, 0)), c, y, 0, new Row { head = 1, wide = 0.9, high = (top - y) / (double)U, frame = Q < 2 ? 4 : 0, rows = 1, key = true }, t); }
        }
        /// <summary>Strips, pilasters or a frame between the windows.</summary>
        void Strips(Part q)
        {
            Use(q); if (pier == 0 || q.shape == 4) return; for (int s = 0; s < sides; s++) if (s == 0 && q == mid && curve != null) Strip1(q, curve.w, curve.len, n, 0); else Strip1(q, Face(g, 0, 0, L, Z, s), s % 2 == 0 ? L : Z, q.role == 5 ? 1 : s % 2 == 0 ? n : ks, s); if (q == cornerOf) Strip1(q, bend0.w, bend0.len, 5, 4);
        }
        void Strip1(Part q, Pen w, int len, int k, int s)
        {
            if (rim > 0) { Frame0(q, w, len, k, s); return; } if (s == 2 && q.role < 3 && look == 9 && Q > 1) return; int kd = pier == 7 ? 1 : pier, low0 = rustic && ns > 1 && kd != 1 ? ys[1] : yp, to = hn - V(5, 3, 1, 1); for (int e = 0; e <= k; e++)
            {
                int x = Edge(len, k, e), at = e == 0 ? 2 : e == k ? len - 3 : x, b = Bare(q, s, at), from = Max(low0, b == 0 ? 0 : b + V(5, 3, 1, 1)); if (to - from < B(1.6)) continue; bool free = true; foreach (var h in kept) if (h.q == q && h.s == s && x > h.x0 - V(5, 3, 0, 0) && x < h.x1 + V(5, 3, 0, 0) && h.y1 > from) { if (h.y1 < to - B(2)) from = h.y1 + V(4, 2, 1, 1); else free = false; }
                if (free && w.Get(at, (from + to) / 2, 0) != 0 && w.Get(at, (from + to) / 2, -1) == 0) Pier(w, len, x, from, to, kd, false);
            }
        }
        /// <summary>A raised frame of another stone round the sunk panels of a wall, rows of little arches under its beams.</summary>
        void Frame0(Part q, Pen w, int len, int k, int s)
        {
            int o = V(4, 2, 1, 1), c = V(25, 13, 6, 3), st = V(10, 5, 2, 1), y0 = yp + V(3, 2, 1, 0); void Bar(int a, int b, int ya, int yb, int at) { int f = Bare(q, s, at); ya = Max(ya, f == 0 ? 0 : f + V(3, 2, 1, 1)); foreach (var h in kept) if (h.q == q && h.s == s && a < h.x1 && b > h.x0 && h.y0 <= ya) ya = Max(ya, h.y1); if (yb > ya) w.Box(a, ya, -o, b, yb, 0, T); }
            for (int e = 0; e <= k; e++) { int x = Edg(len, k, e); if (e == 0) { Bar(-o, c, y0, hn, 1); if (Q < 3) w.Box(-o - V(3, 2, 1, 0), 0, -o - V(3, 2, 1, 0), c + V(2, 1, 0, 0), yp, 0, F); } else if (e == k) { Bar(len - c, len + o, y0, hn, len - 2); if (Q < 3) w.Box(len - c - V(2, 1, 0, 0), 0, -o - V(3, 2, 1, 0), len + o + V(3, 2, 1, 0), yp, 0, F); } else Bar(x - st / 2, x - st / 2 + st, y0, hn, x); }
            for (int i = 0; i < ns; i++) { int y = ys[i + 1], h = i == ns - 1 ? V(12, 6, 3, 2) : V(8, 4, 2, 1); for (int b = 0; b < k; b++) { int a0 = Edg(len, k, b), a1 = Edg(len, k, b + 1), f = Bare(q, s, (a0 + a1) / 2); if (f > y - h - V(8, 4, 1, 1)) continue; a0 = b == 0 ? c : a0 + st / 2; a1 = b == k - 1 ? len - c : a1 - st / 2; if (i < ns - 1) foreach (var v in kept) if (v.q == q && v.s == s && v.y1 > y && a0 < v.x1 && a1 > v.x0) { if (v.x0 > a0) a1 = Min(a1, v.x0); else a0 = Max(a0, v.x1); } if (a1 <= a0) continue; w.Box(a0, y - h, -o, a1, y, 0, T); if (Q < 2) Rail(w, a0, a1, y - h - V(6, 4, 0, 0), -o + V(1, 0, 0, 0), 0, T, Q == 0 ? Round0 : Round1); } }
        }
        void Courses(Part q)
        {
            Use(q); if (q.shape == 4) return; if (pier != 7) for (int i = 1; i < ns; i++) Course(p, ys[i] + (look == 9 ? 0 : V(2, 1, 0, 0)), look == 9 ? i == 1 ? 1 : 0 : kind == 8 || kind == 3 ? 4 : 0, T); if (rustic && ns > 1 && q.role != 4) for (int s = 0; s < sides; s++) for (int x = 0, len = s % 2 == 0 ? L : Z; x < len; x++) { int e = x; while (e < len && Bare(q, s, e) == 0) e++; if (e > x) Rustic(Face(g, 0, 0, L, Z, s).At(x, 0, 0), e - x, yp + V(4, 2, 0, 0), ys[1] - V(8, 4, 1, 1)); x = e; }
            if (q.role == 5) return; if (kind == 8 && Q < 3) for (int y = yp + V(14, 7, 4, 2); y < hn - V(8, 4, 2, 1); y += V(22, 11, 5, 3)) for (int s = 0; s < sides; s++) { var w = Face(g, 0, 0, L, Z, s); int len = s % 2 == 0 ? L : Z; for (int x = 0; x < len; x++) for (int yy = y; yy < y + V(5, 3, 1, 1); yy++) if (w.Get(x, yy, 0) == S && w.Get(x, yy, -1) == 0) w.Set(x, yy, 0, T); }
            Course(p, hn, look == 9 ? 2 : kind == 3 || kind == 8 || kind == 14 ? 4 : 3, T); if (crown == 0) return; int o = V(6, 3, 1, 1); int m0 = V(28, 14, 7, 4); var c = q.shape == 1 ? new Plan(-m0, -m0, L + m0, B(4)).Rect(-m0, -o, L + m0, B(4)) : Outline(q, o); c.Fill(g, hn - V(2, 1, 1, 1), hn, -V(20, 10, 4, 2), 0, T); q.edge = Crown0(q, c, hn);
        }
        /// <summary>The parapet on the edge of a plan; the height of it.</summary>
        int Crown0(Part q, Plan c, int y)
        {
            int th = V(6, 3, 1, 1); if (crown < 3)
            {
                var pat = crown == 1 ? Q == 0 ? Net0 : Q == 1 ? Net1 : Q == 2 ? Net2 : Net3 : Q == 0 ? Bal0 : Q == 1 ? Bal1 : Q == 2 ? Bal2 : Bal3; Around(c, y, -th + 1, 0, T, pat); int top = y + pat.Length + V(3, 2, 1, 1); c.Fill(g, y + pat.Length, top, -th, V(1, 1, 0, 0), T); if (Q > 2) return top - y;
                for (int s = 0; s < sides; s++) { int len = s % 2 == 0 ? L : Z, k = s % 2 == 0 ? n : ks, pw = V(8, 4, 2, 1), ox = V(6, 3, 1, 1); if (roof == 0 && s % 2 == 1 || roof == 1 && s % 2 == 0) continue; var w = Face(g, 0, 0, L, Z, s); for (int e = 0; e <= k; e++) { int x = Edge(len, k, e), xa = Clamp(x - pw / 2, -ox, len + ox - pw); if (q.shape == 1 && (Bare(q, 0, xa - 2 * pw) > 0 || Bare(q, 0, xa + 3 * pw) > 0) || q == cornerOf && (s == 0 && xa + pw > len - bendTo || s == 3 && xa < bendTo) || w.Get(xa + pw / 2, y + pat.Length, -ox) == 0 || w.Get(xa + pw / 2, top + 1, -ox) != 0) continue; w.Box(xa, y, -ox, xa + pw, top + V(2, 1, 0, 0), -ox + V(8, 4, 1, 1), T); if (statues && q.role < 3) { double cx = xa + pw / 2.0, cz = -ox + V(4, 2, 0, 0); if (Q < 2 && (q.role > 0 || s > 0)) Urn(w, cx, cz, top + V(2, 1, 0, 0)); else if (q.role == 0 && s == 0) Saint(w, 2 * xa + pw, top + V(2, 1, 0, 0), -ox + V(8, 4, 1, 1), V(30, 15, 5, 3), D); } } } return top - y;
            }
            if (crown == 3) { int hh = V(12, 6, 2, 1); c.Fill(g, y, y + hh, -V(8, 4, 1, 1), 0, S); c.Fill(g, y + hh - V(2, 1, 0, 0), y + hh, -V(9, 5, 1, 1), V(1, 1, 0, 0), T); string on = Q == 0 ? new string('#', 16) + new string('.', 12) : Q == 1 ? "########......" : Q == 2 ? "####..." : "##.."; var r = new string[V(16, 8, 4, 2)]; for (int i = 0; i < r.Length; i++) r[i] = on; Around(c, y + hh, -V(8, 4, 1, 1) + V(1, 1, 1, 1), 0, S, r); if (Q < 2) { var cap = new string[V(2, 1, 0, 0)]; for (int i = 0; i < cap.Length; i++) cap[i] = on; Around(c, y + hh + r.Length, -V(8, 4, 1, 1), 1, T, cap); } return hh + r.Length; }
            int ah = B(1.5), ath = V(10, 5, 2, 1); c.Fill(g, y, y + ah, -ath + 1, -V(3, 1, 0, 0), S); c.Fill(g, y, y + V(4, 2, 1, 1), -ath + 1, 0, T); c.Fill(g, y + ah - V(4, 2, 1, 1), y + ah, -ath, V(2, 1, 0, 0), T); if (Q < 3) { var arch = Q == 0 ? new List<string> { "################", "#####......#####", "###..........###", "##............##" } : Q == 1 ? new List<string> { "########", "##....##", "#......#" } : new List<string> { "####", "#..#" }; while (arch.Count < ah - V(8, 4, 2, 2)) arch.Add(arch[arch.Count - 1]); Around(c, y + V(4, 2, 1, 1), -V(3, 1, 0, 0) + 1, 0, T, arch.ToArray()); }
            Around(c, y + ah, -V(6, 3, 1, 1) + 1, 0, T, Q == 0 ? new[] { "......####......", "......####......", ".....######.....", "......####......", ".......##.......", "......####......", "##...######...##", "###.########.###", "################", "################" } : Q == 1 ? new[] { "...##...", "..####..", "...##...", "#.####.#", "########" } : Q == 2 ? new[] { ".##.", "####" } : new[] { "#." }); return ah + V(10, 5, 2, 1);
        }
        void Urn(Pen w, double cx, double cz, int y) { double k = V(1.0, 0.55, 0, 0); void R1(double r, int a0, int b0) { Drum(w, cx, cz, y + (int)(a0 * k), y + Max((int)(a0 * k) + 1, (int)(b0 * k)), Max(1, r * k), 0, 0, T); } R1(2.6, 0, 2); R1(1.4, 2, 4); R1(3, 4, 5); R1(4.2, 5, 9); R1(3.4, 9, 11); R1(4, 11, 12); R1(2, 12, 14); R1(1, 14, 17); }
        /// <summary>A pattern along the edge of a plan between two depths (0: its last voxels); rows from the top. The corners are solid.</summary>
        void Around(Plan q, int y, int from, int to, byte c, string[] rows)
        {
            int len = rows[0].Length, deep = 1 - from; for (int x = q.X; x < q.X + q.W; x++) for (int z = q.Z; z < q.Z + q.D; z++) { int f = q.Far(x, z); if (f < from || f > to) continue; bool sd = false, fr = false, end = false; for (int k = 1; k <= deep + V(3, 2, 1, 1); k++) end |= q.Far(x - k, z) > 9000 && q.In(x - k, z) || q.Far(x + k, z) > 9000 && q.In(x + k, z) || q.Far(x, z - k) > 9000 && q.In(x, z - k) || q.Far(x, z + k) > 9000 && q.In(x, z + k); for (int k = 1; k <= deep; k++) { sd |= !q.In(x - k, z) || !q.In(x + k, z); fr |= !q.In(x, z - k) || !q.In(x, z + k); } int half = sd && !fr ? Z : L, v = 2 * (sd && !fr ? z : x) + 1 - half; int s = ((int)Floor(v / 2.0 + len / 2.0) % len + len) % len; for (int r = 0; r < rows.Length; r++) if (rows[r][s] != '.' || sd && fr || end) g.Set(x, y + rows.Length - 1 - r, z, c); }
        }
        // ---- roofs ----
        void Slope(Part q)
        {
            Use(q); if (roof > 5) return; if (q.shape == 1) { L = Z = q.L; } int th = V(6, 3, 2, 1), ov = Max(over, Eav(q)), ext = Min(B(8), Max(L, Z) / 2), ex = ov + (roof != 1 ? ext : 0), ez = ov + (roof == 1 ? ext : 0); for (int x = q.x0 - ex; x < q.x1 + ex; x++) for (int z = q.z0 - ez; z < q.z1 + ez; z++)
                {
                    int e = Deep(q, x, z); if (e < 0) continue; /* it ends in a hip over the block it runs into */ foreach (var r in parts) if (r != q && r.hn >= q.hn && In0(r, x, z)) { int j = r.join, o = Eav(r); if (x >= q.x1 && (j & 8) == 0) e = Min(e, r.x1 - 1 - x + o); if (x < q.x0 && (j & 2) == 0) e = Min(e, x - r.x0 + o); if (z >= q.z1 && (j & 4) == 0) e = Min(e, r.z1 - 1 - z + o); if (z < q.z0 && (j & 1) == 0) e = Min(e, z - r.z0 + o); } if (e < 0) continue; int h = rows(e), low = e > 0 ? Min(h - th, rows(e - 1) - 1) : h - th; bool on = false, hid = false; int nx = Clamp(x, q.x0 - 1, q.x1), nz = Clamp(z, q.z0 - 1, q.z1); foreach (var r in parts) if (r != q && r.hn > q.hn && In0(r, nx, nz)) hid = true; else if (r != q && r.hn >= q.hn && In0(r, x, z)) { on = true; int d = Deep(r, x, z), up = d < 0 ? -1 : Lift0(r)(d); hid |= r.hn > q.hn || up > h || up == h && r.role > q.role; }
                    if (hid || !on && (Max(Max(q.x0 - x, x - q.x1 + 1), Max(q.z0 - z, z - q.z1 + 1)) > ov || (q.join & 2) != 0 && x < q.x0 || (q.join & 8) != 0 && x >= q.x1)) continue; home.Box(x, hn + low, z, x + 1, hn + h, z + 1, R); int f = q.shape == 1 ? Eav(q) - e : p.Far(x - q.x0, z - q.z0); if (f <= 0 && f > (q.shape == 4 ? -V(8, 4, 2, 1) : -t) && low > 0) home.Box(x, hn, z, x + 1, hn + low, z + 1, q.shape == 4 ? T : S);
                }
            if (q.shape == 1 || q.shape == 3) return; if (roof == 0) { for (int s = 1; s < 4; s += 2) if ((q.join >> s & 1) == 0) GableWall(q, s); } if (roof == 1) for (int s = 0; s < 4; s += 2) if ((q.join >> s & 1) == 0 && !(s == 0 && q.role > 2 && mid.shape == 1 && overKind > 1 && overKind < 5)) GableWall(q, s); /* none inside the dome of a round building */
            if (roof == 5) for (int s = 0; s < 4; s += 2) { var w = Face(g, 0, 0, L, Z, s); for (int x = 0; x < L; x++) { int wx = s == 0 ? x : L - 1 - x, e = (q.x0 < mid.x0 ? wx : L - 1 - wx) + Eav(q); if (Bare(q, s, x) > 0) continue; w.Box(x, hn, 0, x + 1, hn + rows(e) + V(3, 2, 1, 1), V(12, 6, 3, 2), S); w.Box(x, hn + rows(e) - V(1, 0, 0, 0), -V(2, 1, 0, 0), x + 1, hn + rows(e) + V(5, 3, 1, 1), V(12, 6, 3, 2), T); } }
            if (roof == 3 && dorms) Lucarnes(q);
        }
        /// <summary>A gable with windows or niches in it.</summary>
        void GableWall(Part q, int s)
        {
            int gt = V(12, 6, 3, 2), len = s % 2 == 0 ? L : Z, o = V(2, 1, 0, 0), eav = Eav(q), rise = rows(len / 2 - 1 + eav) + V(7, 4, 1, 1), cope = V(5, 3, 1, 1), kd = gk == 0 ? 0 : gk == 1 ? 1 : gk == 6 ? 8 : gk + 1, steps = Max(3, Min(9, len / Max(2, V(38, 19, 9, 4)) / 2 + 2)); var w = Face(g, 0, 0, L, Z, s);
            if (gk == 7) { int ov = Outs("116788", "144", "2", "1")[^1]; Triangle(w, -ov, len + ov, hn, -ov, gt, Max(rise, rows(len / 2 - 1 + eav) * (len + 2 * ov) / len + 1), s == 0); if (statues && s == 0 && Q < 3 && q.role == 0) for (int i = 0; i < 3; i++) Saint(w, i == 0 ? V(4, 2, 1, 1) : i == 1 ? 2 * len - V(4, 2, 1, 1) : len, hn + (i == 2 ? rise : V(8, 4, 2, 1)), gt - V(3, 2, 1, 0), V(30, 15, 5, 3), D); return; }
            var top = new int[len]; if (kd > 0) top = Gable(kd, len, kd == 1 ? rise + V(6, 3, 1, 1) : (int)(rise * 1.06), steps); for (int x = 0; x < len; x++) top[x] = Max(top[x], rows(Max(0, Min(x, len - 1 - x) + eav)) + (kd == 0 ? V(6, 3, 1, 1) : V(2, 1, 1, 0))); bool slab = kd == 1; Raise(w, top, hn, 0, gt, S, slab && kind == 0 ? D : T, cope, o, slab); if (slab && pier == 7) StepFrame(w, top); int peak = hn + top[len / 2];
            if (kd == 0 && Q < 2) { int sh = V(12, 6, 0, 0); for (int e = 0; e < 2; e++) w.Box(e == 0 ? -V(3, 2, 0, 0) : len - sh, hn - V(8, 4, 0, 0), -V(3, 2, 0, 0), e == 0 ? sh : len + V(3, 2, 0, 0), hn + top[0] + V(3, 2, 0, 0), gt, T); } if (Q < 3 && kd > 1) Ballat2(w, len, gt, peak);
            // a dial or a round window, rows of windows under it
            int y = hn + V(12, 6, 2, 1) + (s == 0 && q == mid && frontKind != 1 && frontKind != 2 ? BoardH(out _, out _) : 0), k = s % 2 == 0 ? n : ks; double dr = Min(len * 0.1, rise * 0.17); int bh = BoardH(out _, out _), cy = hn + Max((int)(rise * 0.42), bh > 0 ? bh + (int)dr + V(12, 6, 3, 2) : 0); if (clocks && s == 0 && q.role == 0 && overKind != 1 && overKind != 6 && towers == 0 && dr > V(8, 4, 1, 1) && cy + dr < hn + top[Max(0, len / 2 - (int)dr - 1)]) { dr = (len & 1) == 0 ? Max(1, Round(dr)) : Max(1.5, Floor(dr) + 0.5); Dial(w, len, 2 * cy, dr, dialFace, dialMark, dialMark); if (Q < 2) Square(w, len / 2, cy, (int)dr + V(7, 4, 0, 0)); return; }
            var row0 = q.f[ns - 1] ?? new Row(); int every = Max(B(3.4), V(30, 15, 8, 5)); for (int r = 0; r < 4; r++, y += every) { int high = (int)(every * 0.62), need = y + high - hn + V(12, 6, 2, 1), a0 = 0; while (a0 < len / 2 && top[a0] < need) a0++; int free = len - 2 * a0 - V(10, 5, 2, 1); if (free < V(16, 8, 3, 2)) break; int step = (int)(U * 2.9), m = Max(1, free / step); if ((m & 1) != (r == 0 ? k & 1 : 1) && m > 1) m--; bool pair = row0.lights > 1 && r == 0; var row = new Row { head = row0.head, lights = pair ? row0.lights : 1, pic = row0.pic, wide = pair ? 1.7 : 0.9, high = high / (double)U, frame = row0.frame, rows = 1, sill = 0 }; for (int i = 0; i < m; i++) { int c = len + (2 * i - m + 1) * step; if (Bare(q, s, c / 2) < y) Window(w, c, y, step, row, gt); } }
        }
        /// <summary>A frame along the steps of a gable with little arches hanging from it.</summary>
        void StepFrame(Pen w, int[] top)
        {
            int len = top.Length, wd = V(8, 4, 1, 1), h = V(9, 5, 2, 1), o = V(3, 1, 1, 0); if (o == 0) return; for (int x = 0; x < len;)
            {
                int e = x + 1; while (e < len && top[e] == top[x]) e++; int y1 = hn + top[x], was = x == 0 ? 0 : top[x - 1], next = e == len ? 0 : top[e]; w.Box(x, y1 - h, -o, e, y1, 0, T); if (Q < 2 && e - x > V(14, 7, 0, 0)) Rail(w, x, e, y1 - h - V(6, 4, 0, 0), -o + V(1, 0, 0, 0), 0, T, Q == 0 ? Round0 : Round1); if (was < top[x]) w.Box(x, hn + Max(0, was - h), -o, x + wd, y1, 0, T); if (next < top[x]) w.Box(e - wd, hn + Max(0, next - h), -o, e, y1, 0, T); x = e;
            }
        }
        /// <summary>Windows standing in a mansard.</summary>
        void Lucarnes(Part q)
        {
            for (int s = 0; s < sides; s++) { if ((q.join >> s & 1) != 0) continue; int len = s % 2 == 0 ? L : Z, k = s % 2 == 0 ? n : ks, eav = Eav(q); var w = Face(g, 0, 0, L, Z, s); for (int b = 0; b < k; b++) { int c = Mid(len, k, b), wide = Min(B(1.6), (int)(len / (double)k * 0.62)), from = V(2, 1, 0, 0) - Min(0, eav) + (crown > 0 && crown < 4 ? V(6, 3, 1, 1) : 0); if (Bare(q, s, c / 2) > 0 || Bare(q, s, c / 2 - wide / 2) > 0 || Bare(q, s, c / 2 + wide / 2) > 0) continue; bool r = true; foreach (var h in lids) if (h.q == q && h.s == s && Abs(h.x - c / 2) < h.half + wide / 2 + V(4, 2, 1, 0)) r = false; if (r && (q.join & (s % 2 == 0 ? 10 : 5)) == 0 && Min(c / 2, len - c / 2) < from + wide * 0.8) continue; if (!r) continue; Dormer(w, c, wide, B(1.65), from, hn, eav, rows, 3, null, S, R, 1, 1); int y0 = hn + rows(from + eav) - 1 + V(5, 3, 1, 1); if (w.Get(c / 2, y0, from) != 0 && w.Get(c / 2, y0 + B(1.4), from) != 0) Window(w.At(0, 0, from), c, y0, wide, new Row { head = 1, wide = (wide - V(9, 5, 2, 2)) / (double)U, high = 1.4, frame = 0, rows = 2, sill = 0 }, V(6, 3, 2, 1)); } }
        }
        readonly List<(Part q, int s, int x, int half)> lids = new List<(Part, int, int, int)>();
        // ---- the middle of the front and the ways in ----
        Pen fw; int fc, wayW, wayH, arcN, arcY, bendTo; Part door; Sheet curve, bend0; bool Trio0;
        static bool Left(Pen w) { w.Where(0, 0, out int ax, out int az); w.Where(1, 0, out int bx, out int bz); w.Where(0, 1, out int cx, out int cz); return (bx - ax) * (cz - az) - (bz - az) * (cx - ax) > 0; }
        /// <summary>The name in letters as big as the place allows; false if it does not fit or is written already.</summary>
        bool Write(Pen w, int cx2, int y0, int y1, int wide, int z0, int z1, byte c)
        {
            if (word.Length == 0) return false; var pic = Letters(word); int m = pic[0].Length; if (m == 0) return false; int k = Min(V(3, 2, 1, 1), Min((y1 - y0) / 7, wide / m)); if (k < 1) return false; if (((m * k ^ cx2) & 1) == 1) cx2++; bool left = Left(w); int x0 = (cx2 - m * k) / 2, y = (y0 + y1 - 7 * k) / 2;
            for (int r = 0; r < 7; r++) for (int x = 0; x < m; x++) if (pic[r][left ? m - 1 - x : x] == '#') w.Box(x0 + x * k, y + (6 - r) * k, z0, x0 + (x + 1) * k, y + (7 - r) * k, z1, c); word = ""; return true;
        }
        /// <summary>Dark letters on a light ground, golden ones on a dark one.</summary>
        byte Ink(byte on) { var v = home.S.Palette[on]; return v[0] * 3 + v[1] * 6 + v[2] > 1100 ? Mat(home, "BlackBronze") : Mat(home, "Gold"); }
        /// <summary>The height of the board with the name that stands on the edge of the roof or before the gable, k: the size of its letters; 0: there is none.</summary>
        int BoardH(out int k, out int w0)
        {
            k = V(3, 2, 1, 1); w0 = 0; if (word.Length == 0 || Q > 2 || frontKind == 5 || overKind == 6 || mid.shape == 1 || mid.shape == 3 || mid.roof == 1 && mid.gk == 7 && mid.shape == 0) return 0; int m = Letters(word)[0].Length, l = mid.L - (cornerOf == mid ? 2 * bendTo : 0); if (m == 0) return 0; while (k > 1 && m * k > l * 0.8) k--; w0 = m * k + V(8, 4, 2, 1); if (((w0 ^ l) & 1) == 1) w0++; return w0 > l ? 0 : 7 * k + V(8, 4, 2, 1);
        }
        /// <summary>The name on a board over the doors of a curved front.</summary>
        void Banner(Pen w, int cx2, int from, int len)
        {
            if (word.Length == 0 || Q > 2) return; int to = ns > 1 ? ys[1] + (front[1] == null ? 0 : B(front[1].sill)) - V(6, 3, 1, 1) : hn - V(16, 8, 4, 2), m = Letters(word)[0].Length, k = Min(V(3, 2, 1, 1), (to - from - V(6, 4, 0, 0)) / 7), o = V(4, 2, 1, 1); double r0 = door.shape == 1 ? door.r : curve.r, far = door.shape == 1 ? r0 + o : r0 - o; while (k > 0 && m * k > Min(len * 0.7, far * 1.6)) k--; if (k < 1 || m == 0) return; int w0 = 2 * (int)Ceiling(r0 * Asin(Min(0.95, (m * k / 2.0 + V(5, 3, 1, 1)) / far))), h = 7 * k + V(6, 4, 2, 2); if (((w0 ^ cx2) & 1) == 1) w0++; int a0 = (cx2 - w0) / 2, y = (from + to - h) / 2;
            w.Box(a0, y, -o, a0 + w0, y + h, 0, T); if (Q < 2) { foreach (int yy in new[] { y - 1, y + h }) w.Box(a0 - 1, yy, -o - 1, a0 + w0 + 1, yy + 1, 0, D); foreach (int xx in new[] { a0 - 1, a0 + w0 }) w.Box(xx, y, -o - 1, xx + 1, y + h, 0, D); } said0 = word; saidK = k; saidY = (y + y + h - 7 * k) / 2; word = "";
        }
        string said0; int saidK, saidY;
        /// <summary>The letters on the board of a curved front: every column of them on what is seen there from the front, so that they stay as regular as on a flat wall.</summary>
        void Curved()
        {
            if (saidK == 0) return; var pic = Letters(said0); int k = saidK, m = pic[0].Length, x0 = (door.x0 + door.x1 - m * k) / 2, far = door.z1; bool left = Left(home); byte ink = Ink(T);
            for (int y = 0; y < 7 * k; y++) for (int x = 0; x < m * k; x++) if (pic[6 - y / k][left ? m - 1 - x / k : x / k] == '#') { int z = door.z0 - V(16, 8, 4, 2); while (z < far && home.Get(x0 + x, saidY + y, z) == 0) z++; if (z < far) home.Box(x0 + x, saidY + y, Q < 2 ? z - 1 : z, x0 + x + 1, saidY + y + 1, z + 1, ink); }
        }
        /// <summary>The name on the front of the stage house, if it is not on the building yet.</summary>
        void Title()
        {
            foreach (var q in parts) if (q.role == 4 && word.Length > 0 && Q < 3)
                {
                    Use(q); int m = Letters(word)[0].Length, k = V(3, 2, 1, 1), o = V(4, 2, 1, 1); while (k > 1 && m * k > L * 0.7) k--; int w0 = m * k + V(10, 6, 2, 2), h = 7 * k + V(6, 4, 2, 2), y = hn - V(18, 9, 5, 2) - h, a0; if (((w0 ^ L) & 1) == 1) w0++; a0 = (L - w0) / 2; if (m == 0 || a0 < 0 || y < mid.hn + RoofAt(mid, q.x0 + L / 2, q.z0 - 1) + V(6, 3, 1, 1) || Shut0(g, L, w0 / 2 - 1, y, y + h)) continue;
                    g.Box(a0, y, -o, a0 + w0, y + h, 0, T); Write(g, L, y, y + h, w0, -o - (Q < 2 ? 1 : 0), -o + 1, Ink(T));
                }
        }
        /// <summary>What the front keeps free of windows.</summary>
        void Reserve()
        {
            if (mid.shape > 2 || mid.shape == 1 && (frontKind == 3 || frontKind == 4 || frontKind == 6)) frontKind = mid.shape == 1 ? frontKind == 6 ? 0 : 1 : 0; door = mid; foreach (var q in parts) if (q.role == 6 && (door == mid || q.hn < door.hn) || q.role == 5 && overKind == 6 && q.x0 > 0 && q.x1 < mid.L) door = q;
            if (mid.shape == 3) { double an = 2 * Asin(Min(1, mid.L / 2.0 / mid.r)); curve = new Sheet { w = new Pen(Q), len = (int)Round(mid.r * an / 2) * 2, cx = mid.L / 2.0, cz = mid.hole - mid.r, r = mid.r, span = an, hollow = true }; }
            if (towers == 3 && mid.shape != 1) { cornerOf = mid; foreach (var q in parts) if (q.role < 3 && q.x1 > cornerOf.x1) cornerOf = q; double e = Min(cornerOf.L, cornerOf.Z) / 2.6; if (door.role == 5 && cornerOf == mid) e = Min(e, (mid.x1 - door.x1 - V(14, 7, 4, 2)) / 1.7); cornerR = Max(B(1), Round(Min(B(4.5), e))); double c = Round(cornerR * 0.67), al = Acos(c / cornerR); cornerX = cornerOf.x1 - c; cornerZ = cornerOf.z0 + c; double sp = PI / 2 + 2 * al; bend0 = new Sheet { w = new Pen(Q), len = (int)Round(cornerR * sp / 10) * 10, cx = cornerX, cz = cornerZ, r = cornerR, span = sp, mid = PI / 4 }; int far = bendTo = (int)Ceiling(c + cornerR * Sin(al)) + V(4, 2, 1, 0); kept.Add((cornerOf, 0, cornerOf.L - far, 9999, 0, 99999)); kept.Add((cornerOf, 3, -99, far, 0, 99999)); }
            Use(door); bool bent = door == mid && curve != null; fw = bent ? curve.w : g; fc = bent ? curve.len : door.shape == 1 ? L - L / n : L; int full = (door.x1 - door.x0) / U; wayW = (full & 1) == 1 ? full < 8 || Q > 2 && full < 12 ? U : 3 * U : 2 * U; if (((wayW ^ fc) & 1) == 1) wayW++; wayH = B(wayW > U + 1 ? 2.5 : 2); void Keep(int half, int y1) => kept.Add((door, 0, fc / 2 - half, (fc + 1) / 2 + half, 0, y1));
            if (behind > 2) for (int i = 0; i < (behind == 3 && mid.L > B(12) ? 3 : 1); i++) { int c = mid.L / 2 + (i == 0 ? 0 : i == 1 ? -1 : 1) * (wayW / 2 + 4 * U), half = (i == 0 ? wayW / 2 : U) + V(8, 4, 1, 1); kept.Add((mid, 2, c - half, c + half, 0, Crest(i == 0 ? wayW : 2 * U, i == 0 ? wayH : B(2)))); }
            if (cornerOf == door && frontKind == 0) { int c = bend0.len / 2, half = U + V(8, 4, 1, 1); kept.Add((door, 4, c - half, c + half, 0, Crest(2 * U, B(2.5)))); return; } Trio0 = frontKind == 5 || full >= 13 && frontKind > 0 && frontKind < 5; if (frontKind == 4) { int top = hn - V(28, 14, 5, 3), y0 = fl + wayH + B(0.9); arcN = Min((int)(L * 0.66), 2 * (top - y0 - B(0.4))); if (((arcN ^ fc) & 1) == 1) arcN--; arcY = top - arcN / 2; if (arcN < B(3)) { frontKind = 0; Trio0 = false; } else { Keep(arcN / 2 + V(12, 6, 2, 1), 99999); if (Trio0) Keep(wayW / 2 + 4 * U + V(6, 3, 1, 1), y0); return; } }
            if (frontKind == 3) { Keep(L / 2 + 1, 99999); return; } if (frontKind == 6) { kept.Add((mid, 0, 0, mid.L, 0, mid.ns > 1 ? mid.ys[1] - V(4, 2, 1, 1) : fl + B(5))); if (door == mid) return; } Keep(Trio0 ? door.shape == 1 ? L / n + U + V(6, 3, 1, 1) : wayW / 2 + 4 * U + V(6, 3, 1, 1) : wayW / 2 + V(8, 4, 1, 1), Crest(wayW, wayH));
        }
        // the height that a door with a round head takes
        int Crest(int wide, int high) => Min(fl + high + wide / 2 + V(10, 6, 3, 2), ns > 1 ? ys[1] : 99999);
        void OneDoor(Pen w, int cx2, int wide, int high, int lid, int deep)
        {
            if (((wide ^ cx2) & 1) == 1) wide++; int head = look == 5 && kind == 8 ? 1 : 2; bool Fits(int h, int more) => fl + high + more + Rise(h, wide / 2.0, 0) + V(6, 3, 1, 1) <= lid; if (!Fits(head, V(3, 2, 1, 0))) head = Fits(1, V(3, 2, 1, 0)) ? 1 : 0; high = Min(high, lid - fl - V(4, 2, 1, 0)); bool light = head > 0 || Fits(0, V(12, 6, 3, 1)); var was = W; W = C; w.Box((cx2 - wide) / 2, fl, -V(9, 5, 2, 1), (cx2 + wide) / 2, yp + V(4, 2, 1, 1), 0, 0); Door(w, cx2, fl, wide, high, head, kind == 3 || kind == 10 || kind == 4 ? 2 : 1, deep, look == 6 && kind != 3 ? 2 : 1, light, look == 9); W = was;
        }
        /// <summary>The door in the middle, with two smaller ones beside it on wide fronts.</summary>
        void DoorsIn(Pen w, int cx2, int lid, int deep, int off2 = 0) { OneDoor(w, cx2, wayW, wayH, lid, deep); if (!Trio0) return; int two = 2 * U; if (((two ^ cx2) & 1) == 1) two--; if (off2 == 0) off2 = wayW + 6 * U; for (int s = -1; s < 2; s += 2) OneDoor(w, cx2 + s * off2, two, B(2), lid, deep); }
        void FrontWall()
        {
            if (mid.shape == 4) return; if (bend0 != null && frontKind == 0 && cornerOf == mid) { Use(mid); OneDoor(bend0.w, bend0.len, ((U * 2 ^ bend0.len) & 1) == 0 ? 2 * U : 2 * U + 1, B(2.5), ns > 1 ? ys[1] - V(10, 5, 2, 1) : hn - B(1), t); return; }
            Use(door); int lid = ns > 1 ? ys[1] - (look == 9 ? V(9, 5, 2, 1) : V(4, 2, 1, 1)) : hn - V(9, 5, 2, 1); switch (frontKind)
            {
                case 3: Loggia(); return;
                case 4: GreatArch(); DoorsIn(fw, fc, arcY + arcN / 2 > lid && ns > 1 ? fl + wayH + B(0.75) : Min(lid, fl + wayH + B(0.75)), t); break;
                case 6: Gates(); if (door != mid) { Use(door); DoorsIn(fw, fc, lid, t); } break;
                default: DoorsIn(fw, fc, lid, t, door.shape == 1 ? 2 * L / n : 0); if ((door.shape == 1 || curve != null && door == mid) && frontKind != 1 && frontKind != 2) Banner(fw, fc, fl + Max(wayH + B(1), front[0] == null ? 0 : B(front[0].sill + front[0].high)), curve != null && door == mid ? curve.len : behind == 2 ? L / 4 : L / 2); break;
            }
            if (door.role == 5 && In0(mid, (door.x0 + door.x1) / 2, door.z1 + t)) home.Box(door.x0 + (door.L - wayW) / 2, fl, door.z1 - t, door.x0 + (door.L + wayW) / 2, fl + wayH, door.z1, 0);
        }
        /// <summary>A half-round window as high as the hall, two stone posts in it, the doors under it.</summary>
        void GreatArch()
        {
            double r = arcN / 2.0; int y0 = fl + wayH + B(0.9), h = arcY - y0, post = V(6, 3, 1, 1), px = (int)Round(r * 0.36), cell = V(15, 8, 4, 3), beam = V(5, 3, 1, 1); var o = new Win { r = r, h = Max(1, h), head = 2, back = V(7, 4, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = D, S = T, M = T, G = G, B = kind == 10 || kind == 4 ? B0 : Sash, key = Q < 2, wedge = Q < 2 ? 21 : 0, sill = V(6, 3, 1, 1), so = V(5, 3, 1, 1), sw = V(5, 3, 1, 1), step = Q == 0 ? new[] { 4, 4, 4, -1, -1, -1, -1, -1, -3, -3 } : Q == 1 ? new[] { 2, 2, -1, -1, -2 } : Q == 2 ? new[] { 0, -1 } : new[] { 0 } };
            o.inside = (u, yy) => { double v = Abs(u), q = Max(0, yy + 0.5 - o.h), d = Sqrt(u * u + q * q); if (Abs(v - px) < post / 2.0 || Q < 3 && yy >= o.h - beam && yy < o.h) return 3; if (Q > 2) return 1; if (d > r - V(3, 2, 1, 1) + 0.2) return 2; if (yy >= o.h && Q < 2) { if (Abs(d - r * 0.6) < 0.8) return 2; } return (int)Floor(v - px + 4000 * cell) % cell == 0 || (o.h - yy + 4000 * cell) % (cell + V(5, 2, 1, 1)) == 0 ? 2 : 1; }; Put(fw, fc, y0, o, t);
        }
        /// <summary>Wide gates side by side with a slope before them.</summary>
        void Gates()
        {
            Use(mid); for (int b = 0; b < n; b++)
            {
                int c = Mid(L, n, b), gap = Edge(L, n, b + 1) - Edge(L, n, b), wide = Max(U, Min(3 * U, (gap - V(12, 6, 2, 1)) / U * U)); if ((c - wide) % (2 * U) != 0) wide -= wide > 2 * U && (c - wide + U) % (2 * U) == 0 ? U : c - wide & 1; int x0 = (c - wide) / 2, c2 = 2 * x0 + wide, high = B(2.5), top = ns > 1 ? ys[1] : hn; if (Bare(mid, 0, c / 2) > 0 || x0 < 1 || cornerOf == mid && x0 + wide > L - bendTo) continue; if (ns == 1 && hn - fl > B(9)) Window(g, c, fl + B(5.3), gap, new Row { head = 2, wide = Min(2.6, gap * 0.62 / U), high = (hn - fl) / U - 7.5, frame = 1, rows = 4, cols = 2, key = true, sill = 0 }, t); int head = fl + high + Rise(2, wide / 2.0, 0) + V(12, 6, 2, 1) <= top ? 2 : 1; g.Box(x0, fl, -V(9, 5, 2, 1), x0 + wide, yp + V(4, 2, 1, 1), 0, 0); var was = W; W = C; Door(g, c2, fl, wide, high, head, 0, t, 4, true, true); W = was;
            }
            int len = fl * 2; for (int z = 0; z < len; z++) { int h = (int)Round(fl * (1 - (z + 0.5) / len)); if (h > 0) g.Box(V(4, 2, 1, 0), 0, -z - 1, L - V(4, 2, 1, 0), h, -z, P); }
        }
        /// <summary>How thick a column of this height is, and no thicker than the room between two of them allows.</summary>
        double Thick(int h, double step) => Max(1, Round(Min(h * 0.062, step * 0.28) * 2) / 2);
        /// <summary>Columns between two corners, the wall with the doors lies behind them.</summary>
        void Loggia()
        {
            int c = L < B(12) ? U : 2 * U, d = Clamp((int)Round(Z / (double)U * 0.2), 3, 5) * U, ent = V(24, 12, 5, 2), y1 = hn - V(8, 4, 2, 1) - ent, free = L - 2 * c, m = cols > 0 ? cols : Max(2, (int)Round(free / 2.8 / U) - 1), o = V(3, 2, 1, 0); if (Z - d < B(3)) d = U * 2; while (m > 2 && free / (m + 1.0) < V(24, 12, 5, 3)) m -= 2; double step = free / (m + 1.0), r = Thick(y1 - fl, step);
            g.Box(c, fl, -V(9, 5, 2, 1), L - c, y1, d, 0); g.Box(c, fl - V(4, 2, 1, 1), 0, L - c, fl, d, P); for (int s = 0; s < 2; s++) g.Box(s == 0 ? c - t : L - c, fl, t, s == 0 ? c : L - c + t, hn, d, S); g.Box(t, fl, d, L - t, hn, d + t, S); g.Box(c, y1, 0, L - c, y1 + V(4, 2, 1, 1), d, T); g.Box(0, y1, -o, L, y1 + ent, 0, T); if (Q < 2) g.Box(c, y1 + V(7, 4, 0, 0), -o, L - c, y1 + ent - V(3, 2, 0, 0), -o + 1, 0); Write(g, L, y1 + V(7, 4, 0, 0), y1 + ent - V(3, 2, 0, 0), free, -o - V(1, 0, 0, 0), -o + 1, Ink(T));
            for (int i = 1; i <= m; i++) Column(g, c + step * i, Max(r, 1) + V(2, 1, 0, 0), fl, y1, r, order, T); for (int s = 0; s < 2; s++) for (int e = 0; e < 2; e++) Pier(g, L, s == 0 ? (e == 0 ? 0 : c - V(6, 3, 1, 1)) : e == 0 ? L : L - c + V(6, 3, 1, 1), yp, y1, 2, false);
            var w = g.At(0, 0, d); int k = Max(3, (int)Round(L / 3.0 / U)) | 1; var row = new Row { head = 0, wide = 1.4, high = Min(3, (y1 - fl) / (double)U * 0.42), sill = 0, frame = 1, hood = 1, rows = 3 }; for (int b = 0; b < k; b++) { int cx = Mid(L, k, b), half = B(0.8), low = fl + B(0.8), high = low + B(row.high) + B(1.4); if (cx / 2 - half < c || cx / 2 + half > L - c) continue; if (Abs(cx - L) / 2 > wayW / 2 + (Trio0 ? 4 * U : 0) + half) Window(w, cx, low, L / k, row, t, (b & 1) == 0); if (high + B(1.6) < y1) Window(w, cx, high, L / k, row.With(q => { q.hood = 0; q.high = Min(2, (y1 - high) / (double)U - 0.6); q.rows = 1; }), t); }
            DoorsIn(w, L, fl + B(3.4), t); inner = d + t; int wide = free - B(1); Steps(g, L, wide, fl / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), 0, V(4, 2, 1, 0), P); Cheeks(g, L, wide, V(4, 2, 1, 0));
        }
        int inner;
        /// <summary>Low walls beside a flight of steps, with statues on them.</summary>
        void Cheeks(Pen w, int cx2, int wide, int z0)
        {
            if (fl < 2 * U || Q > 2) return; int n0 = fl / V(4, 4, 2, 2), far = (n0 - 1) * V(8, 5, 2, 2), th = V(16, 8, 4, 2); for (int s = 0; s < 2; s++) { int a = s == 0 ? (cx2 - wide) / 2 - th : (cx2 + wide) / 2; w.Box(a, 0, -z0 - far, a + th, fl - V(4, 2, 1, 1), 0, F); w.Box(a - V(1, 1, 0, 0), fl - V(4, 2, 1, 1), -z0 - far - V(1, 1, 0, 0), a + th + V(1, 1, 0, 0), fl, 0, T); if (statues) Saint(w, 2 * a + th, fl, -z0 - far + V(12, 6, 3, 2), V(34, 17, 7, 3), D); }
        }
        /// <summary>Columns before the front, over them a pediment or a balcony.</summary>
        void Portico()
        {
            bool flat = frontKind == 2; Use(mid); var w = home; int w0 = mid.L, y1 = flat ? ns > 1 ? ys[1] : hn : ns > 2 ? ys[ns - 1] : hn, m, step, c = cols > 0 ? Max(2, cols) : Clamp((int)Round(w0 / 5.6 / U) * 2, 2, 8), ent = V(24, 12, 5, 2), deep = B(w0 > B(13) ? 4 : 3), o = V(4, 2, 1, 1); double r; if (hn - fl > B(12) && ns == 1) y1 = fl + B(8);
            for (; ; c = Max(2, c - 2)) { m = 0; step = Min(B(3.6), w0 / c); r = Thick(y1 - fl - ent, step); m = (int)Ceiling(r) + V(5, 3, 1, 0); step = Min(B(3.6), (w0 - 2 * m) / Max(1, c - 1)); if (c <= 2 || step >= 2 * r + V(10, 5, 3, 2)) break; }
            int wide = (c - 1) * step + 2 * m, back = 0; if (((wide ^ w0) & 1) == 1) wide--; int sm = Q < 3 && word.Length > 0 ? Letters(word)[0].Length : 0, sk = V(3, 2, 1, 1); while (sk > 1 && sm * sk > wide - 2) sk--; bool said = sm > 0 && sm * sk < wide - 1; if (said) ent = Max(ent, 7 * sk + V(9, 5, 2, 2)); if (mid.shape == 1) back = (int)Ceiling(mid.r - Sqrt(Max(0, Sq(mid.r) - Sq(wide / 2.0)))) + 1; int a = (w0 - wide) / 2, b = a + wide; void Fill0(int x0, int ya, int z0, int x1, int yb, byte q) { for (int z = z0; z < back; z++) for (int x = x0; x < x1; x++) if (z < 0 || !In0(mid, x, z, -1)) { int e = x + 1; while (e < x1 && (z < 0 || !In0(mid, e, z, -1))) e++; w.Box(x, ya, z, e, yb, z + 1, q); x = e; } if (back == 0) w.Box(x0, ya, z0, x1, yb, 0, q); }
            Fill0(a, 0, -deep, b, fl - V(4, 2, 1, 1), F); Fill0(a - V(2, 1, 0, 0), fl - V(4, 2, 1, 1), -deep - V(2, 1, 0, 0), b + V(2, 1, 0, 0), fl, P); for (int i = 0; i < c; i++) { double cx = w0 / 2.0 + (i - (c - 1) / 2.0) * step; Column(w, cx, -deep + m, fl, y1 - ent, r, order, T); if ((i == 0 || i == c - 1) && back == 0 && w.Get((int)cx, fl + B(1), 0) != 0) Pilaster(w, (int)Round(cx - r), (int)Round(2 * r), yp, y1 - ent, V(4, 2, 1, 1)); }
            int bw3 = 2 * m; Fill0(a, y1 - ent, -deep, b, y1, T); w.Box(a + bw3, y1 - ent, -deep + bw3, b - bw3, y1 - V(6, 3, 1, 1), 0, 0); if (Q < 2) w.Box(a + 1, y1 - ent + (said ? V(5, 3, 0, 0) : V(8, 4, 0, 0)), -deep, b - 1, y1 - (said ? V(4, 2, 0, 0) : V(8, 4, 0, 0)), -deep + 1, 0); if (Q < 2 && !said) Rail(w, a, b, y1 - V(8, 4, 0, 0), -deep - 2, -deep, T, Q == 0 ? new[] { "###..", "###..", "###.." } : new[] { "##.", "##." }); Write(w, w0, y1 - ent + V(5, 3, 1, 0), y1 - V(4, 2, 1, 0), wide - 2, -deep - V(1, 0, 0, 0), -deep + 1, Ink(T));
            var outs = Outs("3455", "23", "1", "1"); int q0 = outs[^1]; for (int i = 0; i < outs.Length; i++) w.Box(a - outs[i], y1 + i, -deep - outs[i], b + outs[i], y1 + i + 1, 0, T); y1 += outs.Length; if (flat)
            {
                Balusters(w, a - q0, b + q0, y1, -deep - q0, T, false, step); for (int s = 0; s < 2; s++) Balusters(s == 0 ? w.At(a - q0, 0, 0, 1) : w.At(b + q0, 0, -deep - q0, 3), 0, deep + q0, y1, 0, T, false, 0, false); if (statues && Q < 3) for (int i = 0; i < c; i++) if (i == 0 || i == c - 1 || ns > 1 || word.Length == 0) Saint(w, (int)Round(w0 + 2 * (i - (c - 1) / 2.0) * step), y1 + RailHigh, -deep - q0 + V(8, 4, 1, 1), V(30, 15, 5, 3), D);
            }
            else
            {
                int rise = (int)(wide * 0.2) + 1, len = b - a + 2 * q0, zb = y1 > hn + outs.Length + 1 ? 0 : B(2); Triangle(w, a - q0, b + q0, y1, -deep - q0, -deep + V(8, 4, 2, 1), rise, true); for (int x = 0; x < len; x++) { int h = Max(1, (int)Round(rise * (Min(x, len - 1 - x) + 1.0) / (len / 2.0))); w.Box(a - q0 + x, y1 + Max(0, h - V(5, 3, 1, 1)), -deep + V(8, 4, 2, 1), a - q0 + x + 1, y1 + h, 0, R); if (y1 >= hn && mid.shape != 1) { w.Box(a - q0 + x, y1 + Max(0, h - V(5, 3, 1, 1)), 0, a - q0 + x + 1, y1 + h, zb, R); w.Box(a - q0 + x, y1 - outs.Length, zb - V(6, 3, 1, 1), a - q0 + x + 1, y1 + h, zb, T); } else if (y1 >= hn) { w.Box(a - q0 + x, y1 + Max(0, h - V(5, 3, 1, 1)), 0, a - q0 + x + 1, y1 + h, back + V(6, 3, 1, 1), R); w.Box(a - q0 + x, hn, back, a - q0 + x + 1, y1 + h, back + V(6, 3, 1, 1), T); } }
                if (statues && Q < 3) for (int i = 0; i < 3; i++) { int cx2 = i == 0 ? 2 * a + V(4, 2, 0, 0) : i == 1 ? 2 * b - V(4, 2, 0, 0) : w0, yy = y1 + (i == 2 ? rise : V(9, 5, 2, 1)); if (i < 2) w.Box(cx2 / 2 - V(6, 3, 1, 1), y1, -deep - q0, cx2 / 2 + V(6, 3, 1, 1), yy, -deep + V(8, 4, 2, 1), T); Saint(w, cx2, yy, -deep + V(6, 3, 1, 1), V(32, 16, 6, 3), D); }
            }
            Steps(w.At(0, 0, -deep), w0, wide, fl / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), 0, V(2, 1, 0, 0), P); Cheeks(w.At(0, 0, -deep), w0, wide, V(2, 1, 0, 0));
        }
        /// <summary>Steps, slopes and a little roof before the doors.</summary>
        void Front()
        {
            if (mid.shape == 4) return; if ((frontKind == 1 || frontKind == 2) && door == mid) { Portico(); return; } if (frontKind == 3) return; g = home; int wide = Trio0 && frontKind == 4 ? wayW + 8 * U + B(1) : wayW + B(2), rise = V(4, 4, 2, 2), run = V(8, 5, 2, 2), cnt = fl / rise, ex = V(8, 5, 2, 1), c2 = door.x0 + door.x1, z0 = door.z0; int top = fl + wayH + B(frontKind == 4 ? 0.75 : 1.35);
            if (bend0 != null && frontKind == 0 && cornerOf == mid) { for (int i = 0; i < cnt; i++) for (int x = (int)(cornerX - cornerR); x < cornerX + cornerR * 2; x++) for (int z = (int)(cornerZ - cornerR * 2); z < cornerZ + cornerR; z++) { double dx = x + 0.5 - cornerX, dz = z + 0.5 - cornerZ, d = Sqrt(dx * dx + dz * dz), an = Atan2(dx, -dz) - PI / 4; if (d > cornerR - 1 && Abs(an) < 0.62 && d < cornerR + V(8, 4, 1, 1) + (cnt - i) * run) home.Box(x, i * rise, z, x + 1, (i + 1) * rise, z + 1, P); } return; }
            if (curve != null && door == mid) { int zc = mid.hole; for (int x = 0; x < mid.L; x++) for (int z = -run * cnt; z < zc + V(8, 4, 2, 1); z++) { double d = Sqrt(Sq(x + 0.5 - curve.cx) + Sq(z + 0.5 - curve.cz)); int i = cnt - (int)Ceiling(Max(0, mid.r - B(0.8) - d) / run); if (d < mid.r + 1 && i > 0) home.Box(x, 0, z, x + 1, i * rise, z + 1, P); } if (Q < 3) for (int s = 0; s < 2; s++) { int a = s == 0 ? B(0.4) : mid.L - B(1); g.Box(a, 0, -run * (cnt - 1), a + B(0.6), fl + V(6, 3, 1, 1), B(1.2), F); g.Box(a - V(1, 1, 0, 0), fl + V(6, 3, 1, 1), -run * (cnt - 1) - V(1, 1, 0, 0), a + B(0.6) + V(1, 1, 0, 0), fl + V(9, 5, 2, 2), B(1.2), T); } return; }
            if (door.shape == 1) { for (int i = 0; i < cnt; i++) { double r = door.r + V(6, 3, 1, 1) + (cnt - i) * run; for (int x = (int)(c2 / 2.0 - r); x < c2 / 2.0 + r; x++) for (int z = (int)(z0 + door.r - r); z < (frontKind == 5 ? 0 : z0 + door.r); z++) { double dx = x + 0.5 - c2 / 2.0, dz = z + 0.5 - z0 - door.r; if (Sq(dx) + Sq(dz) <= r * r && !In0(door, x, z, -2) && (frontKind == 5 || Abs(dx) < wide / 2 + (cnt - i) * ex)) home.Box(x, i * rise, z, x + 1, (i + 1) * rise, z + 1, P); } } if (frontKind != 5 && awn > 0) Awning(g.At(0, 0, z0 + V(3, 2, 1, 1)), c2, wide, top, B(2)); return; }
            if (frontKind != 6 || door != mid) Steps(g.At(0, 0, z0), c2, wide, cnt, rise, run, ex, V(12, 6, 2, 2), P); if (awn > 0) { if (frontKind == 6 && door == mid) { int y = ns > 1 ? ys[1] - V(6, 3, 1, 1) : Min(fl + B(4.4), hn - V(8, 4, 2, 1)); Awning(g, mid.L, mid.L - V(8, 4, 2, 0), y, B(1.5)); } else Awning(g.At(0, 0, z0), c2, wide + (frontKind == 4 ? B(1) : 0), top, B(frontKind == 4 ? 3 : 2)); }
        }
        /// <summary>A roof over a door: 1 glass on iron arms, 2 tiles on wooden brackets.</summary>
        void Awning(Pen w, int cx2, int wide, int y, int deep)
        {
            int a = (cx2 - wide) / 2, b = a + wide, bar = V(2, 1, 1, 1), cell = V(16, 8, 4, 2); if (awn == 1)
            {
                w.Box(a, y, -deep, b, y + bar, 0, G); int k = Max(1, (int)Round(wide / (double)cell)); for (int i = 0; i <= k; i++) { int x = a + Spread(k + 1, wide, bar, i); w.Box(x, y - V(1, 0, 0, 0), -deep, x + bar, y + bar, 0, B0); } foreach (int z in new[] { -deep, -deep / 2, -bar }) w.Box(a, y - V(1, 0, 0, 0), z, b, y + bar, z + bar, B0); if (Q < 2) Rail(w, a, b, y - V(5, 3, 0, 0), -deep, -deep + 1, B0, Q == 0 ? new[] { "#####", "#####", ".###.", ".###.", "..#.." } : new[] { "###", "###", ".#." }); else w.Box(a, y, -deep, b, y + 1, -deep + 1, B0);
                if (Q < 3) for (int s = 0; s < 2; s++) for (int i = 0; i < deep; i++) { int x = s == 0 ? a : b - bar; int yy = y + bar + (int)(i * 0.55); w.Box(x, yy, -deep + i, x + bar, yy + bar, -deep + i + 1, B0); } return;
            }
            Func<int, int> f = Rows(0.55, V(4, 2, 1, 1)); int th = V(4, 2, 1, 1); for (int z = 0; z < deep; z++) { int h = f(z); w.Box(a, y + Max(0, h - th - 1), -deep + z, b, y + h, -deep + z + 1, R); w.Box(a + V(3, 2, 1, 1), y, -deep + z, a + V(7, 4, 2, 2), y + Max(0, h - 1), -deep + z + 1, W2); w.Box(b - V(7, 4, 2, 2), y, -deep + z, b - V(3, 2, 1, 1), y + Max(0, h - 1), -deep + z + 1, W2); } w.Box(a + V(3, 2, 1, 1), y - th, -deep + V(3, 2, 1, 1), b - V(3, 2, 1, 1), y, -deep + V(7, 4, 2, 2), W2); int m = Max(2, wide / B(3.4) + 1); for (int i = 0; i < m; i++) { int x = a + V(3, 2, 1, 1) + Spread(m, wide - V(6, 4, 2, 2), th, i); for (int z = 0; z < deep - V(3, 2, 1, 1); z++) { int low = (int)((deep - z) * 0.8); w.Box(x, y - low - th, -z - 1, x + th, Min(y, y - low + 1), -z, W2); } }
        }
        // ---- what stands on the roofs ----
        void Tops()
        {
            foreach (var q in parts)
            {
                g = home; int y = q.hn, m = Min(q.L, q.Z); double cx = (q.x0 + q.x1) / 2.0, cz = (q.z0 + q.z1) / 2.0; if (q.role == 5)
                {
                    int h = q.hn - q.ys[q.ns - 1]; if (clocks && topKind != 7) for (int s = 0; s < 4; s++) { double dr = Min(m * 0.3, h * 0.19); dr = (m & 1) == 0 ? Max(1, Round(dr)) : Max(1.5, Floor(dr) + 0.5); var w = Face(g, q.x0, q.z0, q.x1, q.z1, s); int cy = y - (int)(h * 0.25); if (Bare(q, s, m / 2) > cy - dr) continue; Dial(w, m, 2 * cy, dr, dialFace, dialMark, dialMark); if (Q < 2) Square(w, m / 2, cy, (int)dr + V(6, 3, 0, 0)); }
                    if (topKind == 1) SquareDome(q.x0, q.z0, m, y); else if (topKind == 7) Lookout(q.x0, q.z0, m, y); else Topped(q.x0, q.z0, m, y, Map[topKind], true);
                }
                else if (q.top == 20) { double r = Floor(m * 0.37) + (m & 1) * 0.5; int up = y + RoofAt(q, (int)cx, (int)cz), step = V(3, 2, 1, 1); /* above the roofs that meet here */ for (int x = (int)(cx - r); x < cx + r; x += step) for (int z = (int)(cz - r); z < cz + r; z += step) if (Sq(x + 0.5 - cx) + Sq(z + 0.5 - cz) < r * r) for (int e = up + B(9); e > up; e--) if (g.Get(x, e, z) != 0) up = e; if (overKind == 4 || kind == 14) SlitDome(cx, cz, y, r, up + B(0.8)); else LowDome(cx, cz, y, r, up + B(0.7)); }
            }
        }
        static readonly int[] Map = { 5, 5, 9, 7, 10, 4, 8, 8, 2 };
        /// <summary>A square curved dome in steps, a spike on every corner under it.</summary>
        void SquareDome(int x0, int z0, int n, int y)
        {
            int o = V(5, 3, 1, 1), slab = V(5, 3, 1, 1), run = V(4, 2, 1, 1), h = (int)(n * 0.86 * tall), inw = V(6, 3, 1, 1); Band(g, x0, z0, x0 + n, z0 + n, y, T, Outs("34566", "234", "1", "1")); g.Box(x0, y, z0, x0 + n, y + slab, z0 + n, T); y += slab; double cx = x0 + n / 2.0, cz = z0 + n / 2.0, r0 = n / 2.0 - V(13, 7, 3, 1), least = (n & 1) == 0 ? 1 : 0.5, neck = Max(least, Floor(n * 0.13) + (n & 1) * 0.5); for (int i = 0; i < 4; i++) Pinnacle(g, (i & 1) == 0 ? 2 * x0 + V(8, 4, 2, 0) : 2 * (x0 + n) - V(8, 4, 2, 0), i < 2 ? 2 * z0 + V(8, 4, 2, 0) : 2 * (z0 + n) - V(8, 4, 2, 0), y, V(4, 2, 1, 1), V(12, 6, 2, 1), V(30, 15, 6, 3), T, T);
            Cap(g, cx, cz, y, h, 4, yy => { double k = yy / run * run / (double)h; return Max(neck, r0 * Sqrt(Max(0, 1 - k * k * 0.94))); }, V(6, 3, 2, 1), K); if (Q < 2) for (int s = 0; s < 4; s++) { var w = Face(g, x0, z0, x0 + n, z0 + n, s); int half = V(11, 6, 0, 0), c0 = n / 2, yb = y + V(5, 3, 0, 0); for (int x = -half; x < half + (n & 1); x++) { int up = yb + V(12, 6, 0, 0) + (int)Sqrt(Max(0, half * half - Sq(x + 0.5))); w.Box(c0 + x, yb, V(3, 2, 0, 0), c0 + x + 1, up, (int)(n * 0.3), K); w.Box(c0 + x, up, V(2, 1, 0, 0), c0 + x + 1, up + V(2, 1, 0, 0), (int)(n * 0.3), T); } Window(w.At(0, 0, V(3, 2, 0, 0)), n, yb + V(4, 2, 0, 0), 2 * half, new Row { head = 9, wide = 0.8, high = 0.8, frame = 1, rows = 0, sill = 0 }, V(5, 3, 0, 0)); }
            y += h; int lh = (int)(neck * 1.7) + 1; g.Box((int)(cx - neck) - 1, y, (int)(cz - neck) - 1, (int)Ceiling(cx + neck) + 1, y + 1, (int)Ceiling(cz + neck) + 1, T); Drum(g, cx, cz, y, y + lh, neck, 0, 4, T); Cap(g, cx, cz, y + lh, (int)(neck * 2) + 1, 4, yy => Max(least, (neck + V(2, 1, 0, 0)) * (1 - yy / (neck * 2 + 1))), 2, K); Tip(cx, cz, y + lh + (int)(neck * 2) + 1, least, 0.9);
        }
        /// <summary>An open platform with a bell and a roof on four posts.</summary>
        void Lookout(int x0, int z0, int n, int y)
        {
            int o = V(12, 6, 3, 1), slab = V(5, 3, 1, 1), x1 = x0 + n, z1 = z0 + n, post = V(6, 3, 1, 1), inw = V(4, 2, 1, 0), ph = B(2.6); Band(g, x0, z0, x1, z1, y - (Q < 2 ? V(9, 5, 0, 0) : 0), T, Outs("124579", "246", "", "")); g.Box(x0 - o, y, z0 - o, x1 + o, y + slab, z1 + o, T); y += slab; for (int s = 0; s < 4; s++) { var w = Face(g, x0 - o, z0 - o, x1 + o, z1 + o, s); int len = n + 2 * o, rh = V(16, 8, 3, 2); w.Box(0, y + rh - 1, 0, len, y + rh, V(2, 1, 1, 1), B0); for (int x = 0; x < len; x += V(5, 3, 2, 2)) w.Box(x, y, 0, x + 1, y + rh, 1, B0); }
            for (int i = 0; i < 4; i++) { int a = (i & 1) == 0 ? x0 + inw : x1 - inw - post, b = i < 2 ? z0 + inw : z1 - inw - post; g.Box(a, y, b, a + post, y + ph, b + post, W2); } double cx = x0 + n / 2.0, cz = z0 + n / 2.0, least = (n & 1) == 0 ? 1 : 0.5, r = n / 2.0 + V(8, 4, 1, 1); int yr = y + ph, h = (int)(r * 1.15 * tall), run = V(4, 2, 1, 1); g.Box(x0 + inw, yr - V(3, 2, 1, 1), z0 + inw, x1 - inw, yr, z1 - inw, W2); Drum(g, cx, cz, yr, yr + 1, r, 0, 4, R); Cap(g, cx, cz, yr, h, 4, yy => Max(least, r * (1 - yy / run * run / (double)h)), V(5, 3, 2, 1), R); Tip(cx, cz, yr + h, least, 0.9);
            double br = V(6, 3, 1, 1) + ((n & 1) == 0 ? 0 : 0.5); byte gold = Mat(g, "Bronze"); int top = yr - V(3, 2, 1, 1); if (Q > 1) { Drum(g, cx, cz, top - V(0, 0, 3, 2), top, least, 0, 4, gold); return; } Drum(g, cx, cz, top - V(4, 2, 0, 0), top, least, 0, 4, B0); for (int i = 0; i < V(14, 7, 0, 0); i++) Drum(g, cx, cz, top - V(4, 2, 0, 0) - i - 1, top - V(4, 2, 0, 0) - i, br * (0.55 + 0.06 * Min(6, i / V(1.0, 0.5, 1, 1)) + (i > V(11, 5, 0, 0) ? 0.18 : 0)), 0, 0, gold);
        }
        /// <summary>A ring of wall with round windows and a ribbed dome on it. y1: where the dome begins.</summary>
        void LowDome(double cx, double cz, int y0, double r, int y1, bool big = false)
        {
            int sd = big ? 0 : 8; Drum(g, cx, cz, y0, y1, r, V(8, 4, 2, 1), sd, S); double wr = Max(1, Round(Min(B(0.55), (y1 - y0) * 0.22))); int m = sd == 8 ? 8 : 12; if (Q < 3) for (int s = 0; s < m; s++) { var o = new Win { r = wr, h = (int)wr, head = 9, all = true, back = V(3, 2, 1, 1), glass = 1, G = G, B = Sash, M = T, T = T, step = Q < 2 ? new[] { -1, -1 } : new int[0], cols = Q < 2 ? 2 : 1, rows = 0 }; PutRound(g, cx, cz, r, sd, s * 2 * PI / m, y1 - (int)(2 * wr) - V(9, 5, 2, 1), o, V(8, 4, 2, 1)); }
            Drum(g, cx, cz, y1 - V(5, 3, 1, 1), y1 - V(2, 1, 0, 0), r + V(2, 1, 0, 0), 0, sd, T); Drum(g, cx, cz, y1 - V(2, 1, 1, 1), y1 + V(2, 1, 0, 0), r + V(4, 2, 1, 1), 0, sd, T); Drum(g, cx, cz, y0, y1 + V(2, 1, 0, 0), r - V(8, 4, 2, 1) - 0.01, 0, sd, 0); for (int i = 0; i < r; i++) Drum(g, cx, cz, y1 + V(2, 1, 0, 0) + i, y1 + V(2, 1, 0, 0) + i + 1, Sqrt(r * r - i * i), 0, sd, 0); Domed(cx, cz, y1 + V(2, 1, 0, 0), r, sd, tall, r > B(1.6) ? 0 : 2);
        }
        /// <summary>The dome of an observatory: a slit from the front over its top and a telescope that looks out.</summary>
        void SlitDome(double cx, double cz, int y0, double r, int y1)
        {
            int th = V(5, 3, 1, 1), k = (int)r + 2; Drum(g, cx, cz, y0, y1, r, V(8, 4, 2, 1), 0, S); Drum(g, cx, cz, y1 - V(3, 2, 1, 1), y1, r, 0, 0, W); Drum(g, cx, cz, y1 - V(5, 3, 1, 1), y1 + V(2, 1, 0, 0), r + V(4, 2, 1, 1), V(12, 6, 3, 2), 0, T); y1 += V(2, 1, 0, 0); double sw = Max(1, Round(r * 0.2)) + ((int)Round(2 * cx) & 1) * 0.5; for (int x = (int)cx - k; x <= cx + k; x++) for (int z = (int)cz - k; z <= cz + k; z++) for (int y = 0; y <= r * 1.04; y++)
                    {
                        double u = x + 0.5 - cx, v = z + 0.5 - cz, h = y + 0.5, d = Sqrt(u * u + v * v + h * h); bool slit = Abs(u) < sw && v < r * 0.28 && h > r * 0.16; bool lip = !slit && Abs(u) < sw + V(3, 2, 1, 1) && v < r * 0.28 + V(3, 2, 1, 1) && h > r * 0.1; if (d > r + (lip ? V(2, 1, 0.6, 0.5) : 0) || d <= r - th || slit) continue; double an = Atan2(u, v), w = PI / 8, off = Abs(an - Round(an / w) * w) * Sqrt(u * u + v * v); g.Set(x, y1 + y, z, lip ? M : Q < 2 && off < V(1.2, 0.8, 0, 0) ? T : K);
                    }
            if (Q > 2) return; double tr = Max(V(4, 2, 1, 1), r * 0.12), len = r * 1.12; int yc = y1 + (int)(r * 0.3); byte tube = Mat(g, "Copper"); g.Box((int)Round(cx - tr), y1 - V(5, 3, 1, 1), (int)Round(cz - tr), (int)Round(cx + tr), yc, (int)Round(cz + tr), B0); for (int x = (int)Floor(cx - tr * 1.3) - 1; x <= cx + tr * 1.3 + 1; x++) for (int y = -(int)r; y <= r; y++) for (int z = (int)(cz - r * 1.1); z <= cz + r; z++) { double px = x + 0.5 - cx, v = y + 0.5, w = z + 0.5 - cz, s = v * 0.68 - w * 0.74, q = tr * (s > len * 0.86 ? 1.25 : s < -r * 0.2 ? 0.6 : 1); if (s > -r * 0.42 && s < len && px * px + Sq(v * 0.74 + w * 0.68) <= q * q) g.Set(x, yc + y, z, s > len * 0.86 || Abs(s) < tr ? B0 : tube); }
        }
        /// <summary>What crowns the middle of the building.</summary>
        void Over()
        {
            if (bend0 != null) { double r = cornerR; int y0 = cornerOf.hn, y1 = y0 + B(3.4); g = home; Drum(g, cornerX, cornerZ, y1 - V(4, 2, 1, 1), y1, r + V(3, 2, 1, 0), 0, 0, T); Drum(g, cornerX, cornerZ, y1, y1 + V(4, 2, 1, 1), r + V(6, 3, 1, 1), 0, 0, T); Domed(cornerX, cornerZ, y1 + V(4, 2, 1, 1), r, 0, tall * 1.05, 0); }
            if (overKind == 0 && mid.shape == 1) Lantern(); if (overKind < 1 || overKind == 6) return; Use(mid); g = home; int w0 = mid.L, deep = mid.Z, m = Min(w0, deep); double cx = w0 / 2.0, cz = mid.z0 + (overKind == 1 || deep <= w0 ? deep / 2.0 : w0 / 2.0); if (((int)Round(2 * cz) ^ w0) % 2 != 0) cz += 0.5; int up = RoofAt(mid, (int)cx, (int)cz), odd = w0 & 1; switch (overKind)
            {
                case 1:
                    {
                        int n0 = Max(V(24, 12, 5, 3), (int)Min(B(3.2), w0 * 0.24)); if (((n0 ^ w0) & 1) == 1) n0++; int x = (w0 - n0) / 2, z = (int)Round(cz - n0 / 2.0), y = hn + up + B(clocks ? 1.9 : 1.2), c = V(5, 3, 1, 1), o = V(2, 1, 0, 0), yb = mid.shape == 4 ? hn + up - B(1.6) : hn; g.Box(x, yb, z, x + n0, y, z + n0, S); if (Q < 3) g.Box(x + V(6, 3, 1, 1), yb, z + V(6, 3, 1, 1), x + n0 - V(6, 3, 1, 1), y - V(4, 2, 1, 1), z + n0 - V(6, 3, 1, 1), 0); for (int s = 0; s < 4; s++) { var w = Face(g, x, z, x + n0, z + n0, s); for (int e = 0; e < 2; e++) w.Box(e == 0 ? -o : n0 - c, yb, -o, e == 0 ? c : n0 + o, y, 0, T); double dr = Min(n0 * 0.33, B(0.75)); dr = (n0 & 1) == 0 ? Max(1, Round(dr)) : Max(1.5, Floor(dr) + 0.5); if (clocks) Dial(w, n0, 2 * (y - B(0.95)), dr, dialFace, dialMark, dialMark); else if (Q < 3) Window(w, n0, y - B(1.1), n0, new Row { head = 2, wide = 0.8, high = 0.9, frame = 1, rows = 0, sill = 0, blind = true }, V(6, 3, 1, 1)); }
                        th0 = V(6, 3, 1, 1); Topped(x, z, n0, y, Map[topKind == 7 ? 2 : topKind], true); break;
                    }
                case 2: { double r = Floor(m * 0.4) + odd * 0.5; if (mid.shape == 1) r = Floor(mid.r * 0.8) + odd * 0.5; if (mid.shape == 3) { cz = mid.z0 + mid.hole + (deep - mid.hole) / 2.0; if (((int)Round(2 * cz) ^ w0) % 2 != 0) cz += 0.5; r = Floor((deep - mid.hole) * 0.4) + odd * 0.5; up = RoofAt(mid, (int)cx, (int)cz); } LowDome(cx, cz, hn, r, hn + up + B(1.8), r > B(4)); break; }
                case 3:
                    {
                        double r = Floor((mid.shape == 1 ? mid.r * 0.84 : m * 0.38)) + odd * 0.5, cr = V(6, 3, 1.4, 1), ri = Floor(r * 0.74) + odd * 0.5; int y = hn + up + B(1), b = (int)(2 * r) + V(16, 8, 4, 2), ch = (int)(r * 0.95 * Sqrt(tall)), cn = Q > 2 ? 8 : 16, a0 = (int)Round(cx - b / 2.0), b0 = (int)Round(cz - b / 2.0); if (mid.shape == 1) { Drum(g, cx, cz, hn, y, r + V(6, 3, 1, 1), V(16, 8, 3, 2), 0, S); Drum(g, cx, cz, y - V(3, 2, 1, 1), y, r + V(8, 4, 1, 1), 0, 0, T); } else { Shell(g, a0, b0, a0 + b, b0 + b, hn, y, V(16, 8, 3, 2), S); g.Box(a0, y - V(4, 2, 1, 1), b0, a0 + b, y, b0 + b, S); Band(g, a0, b0, a0 + b, b0 + b, y - V(4, 2, 1, 1), T, Outs("2345", "12", "1", "0")); }
                        Drum(g, cx, cz, y, y + V(8, 4, 1, 1), r + V(2, 1, 0, 0), 0, 0, T); y += V(8, 4, 1, 1); Drum(g, cx, cz, y, y + ch, ri, V(8, 4, 2, 1), 0, S); double wr = Max(0.5, Round(ri * 0.13 * 2) / 2); for (int s = 0; s < cn / 2 && Q < 3; s++) { var o = new Win { r = wr, head = 2, back = V(3, 2, 1, 1), glass = 1, G = G, B = Sash, T = T, M = T, step = Q < 2 ? new[] { -1 } : new int[0], cols = 2, rows = V(12, 6, 0, 0) }; o.h = Max(2, (int)(ch * 0.62)); PutRound(g, cx, cz, ri, 0, s * 4 * PI / cn, y + (int)(ch * 0.14), o, V(8, 4, 2, 1)); }
                        for (int s = 0; s < cn; s++) { double an = (s + 0.5) * 2 * PI / cn, far = r - cr; Column(g, Round((cx + Sin(an) * far) * 2) / 2, Round((cz - Cos(an) * far) * 2) / 2, y, y + ch, cr, order, T); } y += ch; Drum(g, cx, cz, y, y + V(8, 4, 1, 1), r + V(1, 1, 0, 0), 0, 0, T); Drum(g, cx, cz, y + V(8, 4, 1, 1), y + V(12, 6, 2, 2), r + V(5, 3, 1, 1), 0, 0, T); y += V(12, 6, 2, 2); if (Q < 2) { Drum(g, cx, cz, y, y + V(10, 5, 0, 0), r, V(4, 2, 0, 0), 0, T); for (int s = 0; s < 32; s++) { double an = s * PI / 16; int px = (int)Floor(cx + Sin(an) * (r - 1)), pz = (int)Floor(cz - Cos(an) * (r - 1)); if (statues && s % 4 == 2) Urn(g, px, pz, y + V(10, 5, 0, 0)); } }
                        int ah = (int)(r * 0.26); double r2 = Floor(r * 0.8) + odd * 0.5; Drum(g, cx, cz, y, y + ah, r2, V(8, 4, 2, 1), 0, S); Drum(g, cx, cz, y + ah - V(3, 2, 1, 1), y + ah, r2 + V(3, 2, 1, 0), 0, 0, T); Drum(g, cx, cz, hn, y + ah, ri - V(8, 4, 2, 1) - 0.01, 0, 0, 0); Domed(cx, cz, y + ah, r2, 0, tall * 1.22, 0); break;
                    }
                case 4: { double r = Floor((mid.shape == 1 ? mid.r * 0.7 : m * 0.41)) + odd * 0.5; oy = hn + up + B(1.6); ox = cx; oz = cz; SlitDome(cx, cz, hn, r, oy); break; }
                case 5:
                    {
                        int wide = Max(B(3), (int)(w0 * 0.42 / U) * U), dp = Min(deep - 2 * U, wide), y = hn + Max(up, V(20, 10, 5, 3)) + B(2.2), z = mid.shape == 1 ? (int)(cz - dp / 2.0) : Min(U * 3 / 2, (deep - dp) / 2); if (((wide ^ w0) & 1) == 1) wide++; int x = (w0 - wide) / 2, th = V(12, 6, 3, 2); Shell(g, x, z, x + wide, z + dp, hn, y, th, S); g.Box(x, y - V(5, 3, 1, 1), z, x + wide, y, z + dp, T); Band(g, x, z, x + wide, z + dp, y - V(5, 3, 1, 1), T, Outs("123455", "123", "1", "1")); int yf = hn + V(20, 10, 5, 3); var w = g.At(x, 0, z); for (int s = 0; s < 4 && Q < 3; s++) { var e = Face(g, x, z, x + wide, z + dp, s); int len = s % 2 == 0 ? wide : dp, st = V(18, 9, 4, 2); foreach (int xa in new[] { 0, len - st }) e.Box(xa, hn, -V(2, 1, 1, 0), xa + st, y - V(5, 3, 1, 1), 0, T); if (Q < 2) e.Box(st, hn + up / 2, -V(2, 1, 0, 0), len - st, Max(hn + up / 2 + 1, y - B(2.6)), 0, T); } bool said = Write(w, wide, Max(yf, y - B(2.4)), y - V(6, 3, 1, 1), wide - V(40, 20, 9, 1), -V(2, 1, 1, 1), 0, Ink(S)); if (!said && Q < 3) for (int i = 0; i < 3; i++) Niche(w, Mid(wide, 3, i), y - B(1.9), wide / (double)U / 5, B(1.5), D, V(3, 2, 1, 1));
                        for (int i = 0; i < 4 && Q < 4; i++) { int px = (i & 1) == 0 ? 2 * x + V(24, 12, 5, 3) : 2 * (x + wide) - V(24, 12, 5, 3), pz = i < 2 ? z + V(16, 8, 4, 3) : z + dp - V(4, 2, 1, 0); g.Box(px / 2 - V(9, 5, 2, 1), y, pz - V(14, 7, 3, 2), (px + 1) / 2 + V(9, 5, 2, 1), y + V(8, 4, 2, 1), pz + V(2, 1, 0, 0), T); Saint(g, px, y + V(8, 4, 2, 1), pz, V(38, 19, 8, 4), D); } break;
                    }
            }
        }
        /// <summary>A lantern of glass on a round roof and pennants round its edge.</summary>
        void Lantern()
        {
            g = home; double cx = mid.L / 2.0, cz = mid.z0 + mid.r, r = Floor(Max(V(20, 10, 5, 3), mid.r * 0.16)) + (mid.L & 1) * 0.5; int y = mid.hn + RoofAt(mid, (int)(cx + r), (int)cz), h = B(1.1), lip = V(4, 2, 1, 1); Drum(g, cx, cz, y - lip, y + lip, r + V(2, 1, 0, 0), 0, 8, T); y += lip; Drum(g, cx, cz, y, y + h, r - V(2, 1, 0, 0), V(3, 2, 1, 1), 8, G); for (int i = 0; i < 8 && Q < 3; i++) { double an = (i + 0.5) * PI / 4, far = (r - V(2, 1, 0.5, 0.5)) / Cos(PI / 8) - V(1.5, 0.8, 0.5, 0.5); int px = (int)Floor(cx + Sin(an) * far), pz = (int)Floor(cz + Cos(an) * far), q = V(2, 1, 0, 0); g.Box(px - q / 2, y, pz - q / 2, px + q / 2 + 1, y + h, pz + q / 2 + 1, T); }
            y += h; Drum(g, cx, cz, y, y + lip, r + V(3, 2, 1, 0), 0, 8, T); int hc = (int)(r * 1.1 * tall) + 1; double least = (mid.L & 1) == 0 ? 1 : 0.5; Cap(g, cx, cz, y + lip, hc, 8, yy => Max(least, (r + V(3, 2, 1, 0)) * (1 - yy / (double)hc)), 0, K); Tip(cx, cz, y + lip + hc, least, 0.9); if (kind != 13 || Q > 2) return; byte red = Mat(g, "TileRed"), yel = Mat(g, "DaubYellow"); int ph = B(1.8), fw2 = V(14, 7, 3, 2);
            for (int i = 0; i < mid.k; i += 2) { double an = i * 2 * PI / mid.k + PI / mid.k, far = mid.r - V(3, 2, 1, 1); int px = (int)Floor(cx + Sin(an) * far), pz = (int)Floor(cz - Cos(an) * far), y0 = mid.hn - 1, y1 = mid.hn + RoofAt(mid, px, pz) + ph, q = V(2, 1, 1, 1); bool off = pz < mid.z0 + B(2.5); foreach (var o in parts) off |= o != mid && In0(o, px, pz, V(6, 3, 1, 1)); if (off) continue; g.Box(px, y0, pz, px + q, y1, pz + q, W2); for (int e = 0; e < fw2; e++) { int hh = Max(1, (int)Round(V(9, 5, 2, 1) * (1 - e / (double)fw2))); g.Box(px + q + e, y1 - V(5, 3, 1, 1) - (hh + 1) / 2, pz, px + q + e + 1, y1 - V(5, 3, 1, 1) + hh / 2 + 1, pz + 1, i % 4 == 0 ? red : yel); } }
        }
        /// <summary>The storey of the round corner above the eaves, drawn on its sheet.</summary>
        void CornerUp()
        {
            Use(cornerOf); var c = bend0.w; int len = bend0.len, y1 = hn + B(3.4); Drum(home, cornerX, cornerZ, hn - V(4, 2, 1, 1), y1, cornerR, V(10, 5, 2, 1), 0, S); c.Box(0, hn, 0, len, y1, t, S); c.Box(0, hn, -V(2, 1, 0, 0), len, hn + V(6, 3, 1, 1), 0, T); int low = hn + V(6, 3, 1, 1); for (int b = 0; b < 5; b++) { int c2 = Mid(len, 5, b); if (b == 2 && clocks) { double dr = Min(B(1.05), len * 0.085); dr = (c2 & 1) == 0 ? Max(1, Round(dr)) : Max(1.5, Floor(dr) + 0.5); Dial(c, c2, 2 * (hn + B(2)), dr, dialFace, dialMark, dialMark); } else Window(c, c2, hn + B(1), len / 5, new Row { head = 2, wide = 1.1, high = 1.8, frame = 1, rows = 2, key = true, sill = 0 }, V(10, 5, 2, 1)); } for (int e = 0; e <= 5; e++) Pier(c, len, Edge(len, 5, e), low, y1 - V(4, 2, 1, 1), 2, false);
        }
        // ---- what stands behind and around ----
        public void Build()
        {
            Setup(); Lay0(); Reserve(); foreach (var q in parts) Walls(q); foreach (var q in parts) Openings(q); foreach (var q in parts) Strips(q); foreach (var q in parts) Courses(q); FrontWall(); if (bend0 != null) CornerUp(); int out0 = V(16, 8, 4, 2);
            if (curve != null) Bend(curve, mid, 0, mid.hn, out0, t); if (bend0 != null) Bend(bend0, cornerOf, 0, cornerOf.hn + B(3.4), out0, t); foreach (var q in parts) if (q.sheet != null) Bend(q.sheet, q, 0, q.hn + B(3), out0, t);
            Curved(); foreach (var q in parts) Slope(q); Tops(); Front(); Over(); int bk = 0; foreach (var q in parts) if (q.x1 > 0 && q.x0 < mid.L) bk = Max(bk, q.z1); if (behind == 3) Shed(mid.z1, bk); else if (behind == 4) Canopy(bk); g = home; Inside(); Title(); if (word.Length > 0) Board(); if (a["street"] == 1) Street();
            // crumbs that touch nothing, left where one block cuts through another; each is found from the first corner of its lowest layer
            var m = home.S; var dust = new List<(int x, int y, int z)>(); int most = V(60, 30, 12, 5); m.Visit((x, y, z, c) =>
            {
                if (y <= 0 || m.Get(x - 1, y, z) != 0 || m.Get(x, y, z - 1) != 0) return; for (int i = 0; i < 9; i++) if (m.Get(x + i % 3 - 1, y - 1, z + i / 3 - 1) != 0) return; var one = new List<(int x, int y, int z)> { (x, y, z) };
                for (int n = 0; n < one.Count; n++) for (int i = 0; i < 27; i++) { var v = (one[n].x + i % 3 - 1, one[n].y + i / 3 % 3 - 1, one[n].z + i / 9 - 1); if (m.Get(v.Item1, v.Item2, v.Item3) == 0 || one.Contains(v)) continue; if (one.Count == most) return; one.Add(v); } dust.AddRange(one);
            }); foreach (var d in dust) m.Set(d.x, d.y, d.z, 0);
        }
        /// <summary>The name on a board that stands on the edge of the roof.</summary>
        void Board()
        {
            Use(mid); int h = BoardH(out _, out int w0), y = hn + (mid.crown > 0 && mid.shape != 4 ? mid.edge : 0), z = frontKind == 5 ? 0 : -V(3, 2, 1, 0), dp = V(5, 3, 2, 1); if (h == 0 || frontKind == 1 && mid.shape != 4) return; if (mid.shape == 4) { y = hn - h - V(2, 1, 0, 0); z = 0; } else if (mid.roof == 1) y = hn + V(4, 2, 1, 1);
            int a0 = (L - w0) / 2; g = home; g.Box(a0, y, z, a0 + w0, y + h, z + dp, D); g.Box(a0 - 1, y + h - V(2, 1, 1, 1) + 1, z - V(1, 1, 0, 0), a0 + w0 + 1, y + h + 1, z + V(6, 4, 1, 1), T); if (Q < 2) g.Box(a0 - 1, y, z - 1, a0 + w0 + 1, y + 1, z + V(6, 4, 1, 1), T); if (mid.shape != 4 && mid.roof != 1) g.Box(a0, hn - V(2, 1, 1, 1), z, a0 + w0, y, z + dp, S); Write(g, L, y, y + h, w0, z - (Q < 2 ? 1 : 0), z + 1, Ink(D));
        }
        void Track(int cx, int z0, int z1, int y) { int half = V(12, 6, 3, 1), rw = V(3, 1, 1, 1), sl = V(20, 10, 5, 2), step = V(14, 7, 4, 2); for (int z = z0 + step / 2; z < z1; z += step) g.Box(cx - sl, y, z, cx + sl, y + V(3, 2, 1, 1), Min(z1, z + V(7, 3, 2, 1)), W2); y += V(3, 2, 1, 1); for (int s = 0; s < 2; s++) { int x = s == 0 ? cx - half - rw : cx + half; g.Box(x, y - 1, z0, x + rw, y + V(3, 2, 1, 1), z1, B0); } }
        void Disc(Pen w, double cx, double cy, int z0, int z1, double r, byte c) { for (int x = (int)(cx - r) - 1; x <= cx + r; x++) for (int y = (int)(cy - r) - 1; y <= cy + r; y++) if (Sq(x + 0.5 - cx) + Sq(y + 0.5 - cy) <= r * r) w.Box(x, y, z0, x + 1, y + 1, z1, c); }
        /// <summary>A steam engine with a coach on the rails; its front at z0, y: the top of the rails.</summary>
        void Train(int cx, int z0, int z1, int y)
        {
            if (Q > 2 || !full) return; int N(double v) => Max(1, (int)Round(v * U / 16)); byte black = Mat(g, "BlackBronze"), red = Mat(g, "TileRed"), shine = Mat(g, "Copper"); int len = N(92); if (z0 + len > z1) return; var w = g.At(cx, 0, 0, 1); void Wheels(int za, double r) { for (int s = -1; s < 2; s += 2) { int a0 = s < 0 ? -N(15) : N(11); Disc(w, -za, y + r, a0, a0 + N(4), r, red); if (Q < 2) Disc(w, -za, y + r, s < 0 ? a0 : a0 + N(4) - 1, s < 0 ? a0 + 1 : a0 + N(4), r * 0.3, shine); } }
            g.Box(cx - N(13), y + N(9), z0, cx + N(13), y + N(14), z0 + len, black); g.Box(cx - N(14), y + N(8), z0 - N(3), cx + N(14), y + N(15), z0, red); for (int s = -1; s < 2; s += 2) { g.Box(cx + s * N(8) - N(2), y + N(10), z0 - N(6), cx + s * N(8) + N(2), y + N(14), z0 - N(3), B0); g.Box(s < 0 ? cx - N(16) : cx + N(9), y + N(7), z0 + N(8), s < 0 ? cx - N(9) : cx + N(16), y + N(15), z0 + N(22), black); if (Q < 2) g.Box(s < 0 ? cx - N(16) : cx + N(15), y + N(8), z0 + N(20), s < 0 ? cx - N(15) : cx + N(16), y + N(11), z0 + N(74), shine); } Wheels(z0 + N(14), 5 * U / 16.0); for (int i = 0; i < 3; i++) Wheels(z0 + N(36) + i * N(20), 9 * U / 16.0);
            double R0 = 10.5 * U / 16; int cy = y + N(13) + (int)R0, top = cy + (int)R0 - 1; Disc(g.At(cx, 0, 0), 0, cy, z0 + N(5), z0 + N(68), R0, black); if (Q < 2) foreach (int b in new[] { 22, 40, 56 }) Disc(g.At(cx, 0, 0), 0, cy, z0 + N(b), z0 + N(b) + V(2, 1, 0, 0), R0 + 0.6, shine); foreach (var d in new[] { (12, 17, 3.0), (32, 7, 5.0), (50, 5, 4.0) }) Drum(g, cx, z0 + N(d.Item1), top - 1, top + N(d.Item2), Max(1, d.Item3 * U / 16), 0, 0, d.Item1 == 32 ? shine : black); Drum(g, cx, z0 + N(12), top + N(17), top + N(20), Max(1, 5.0 * U / 16), 0, 0, shine);
            void Car(int za, int zb, byte c, byte roof2, bool open0) { int hw = N(15), h0 = y + N(14), h1 = y + N(46), th = N(2); g.Box(cx - hw, h0 - N(2), za, cx + hw, h1, zb, c); g.Box(cx - hw + th, h0 + 1, za + th, cx + hw - th, h1, open0 ? zb : zb - th, 0); int win0 = N(9), m = Max(1, (zb - za) / N(15)); for (int i = 0; i < m; i++) { int zz = za + Spread(m, zb - za - 2 * th, win0, i) + th; foreach (int s in new[] { cx - hw, cx + hw - th }) g.Box(s, y + N(28), zz, s + th, y + N(41), Min(zb - 1, zz + win0), open0 ? (byte)0 : G); } for (int x = -hw - N(2); x < hw + N(2); x++) { int up = (int)(N(5) * (1 - Sq((x + 0.5) / (hw + N(2))))); g.Box(cx + x, h1, za - N(2), cx + x + 1, h1 + 1 + up, zb + N(2), roof2); } }
            Car(z0 + N(66), z0 + len, black, red, true); if (z0 + len + N(110) > z1) return; int c0 = z0 + len + N(6), c1 = Min(z1 - N(4), c0 + N(150)); g.Box(cx - N(2), y + N(10), z0 + len, cx + N(2), y + N(13), c0, B0); Car(c0, c1, Mat(g, "DaubGreen"), black, false); foreach (int e in new[] { c0 + N(14), c0 + N(30), c1 - N(30), c1 - N(14) }) Wheels(e, 6 * U / 16.0); foreach (int e in new[] { c0 + N(22), c1 - N(22) }) g.Box(cx - N(12), y + N(6), e - N(14), cx + N(12), y + N(13), e + N(14), black);
        }
        /// <summary>A round roof of iron and glass over the platforms.</summary>
        void Shed(int z0, int zw)
        {
            g = home; int xa = -U, xb = mid.L + U, z1 = z0 + B(Round(28 * dk)), wi = xb - xa - 2 * t, nb = Max(1, (z1 - zw) / B(4)), base0 = fl + B(5), rib = V(4, 2, 1, 1), bed = V(3, 2, 1, 1); double cx = (xa + xb) / 2.0, half = (xb - xa) / 2.0, rise = half * 0.8 * Sqrt(tall); var row = new Row { head = 2, wide = 2.4, high = 3.1, sill = 0, frame = 4, rows = 3, cols = 3, key = true };
            for (int s = 1; s < 4; s += 2) { var w = Face(g, xa, zw, xb, z1, s); int len = z1 - zw; w.Box(0, 0, 0, len, base0, t, S); w.Box(0, 0, -V(3, 2, 1, 0), len, yp, 0, F); w.Box(0, base0 - V(6, 3, 1, 1), -V(3, 2, 1, 1), len, base0, t, T); for (int b = 0; b < nb; b++) Window(w, Mid(len, nb, b), fl + B(1), len / nb, row, t); for (int e = 0; e <= nb; e++) Pier(w, len, Edge(len, nb, e), yp, base0 - V(6, 3, 1, 1), 1, false); }
            int Top(double x) { double k = Abs(x - cx) / half; return k >= 1 ? base0 : base0 + (int)(rise * Sqrt(1 - k * k)); } double part = PI / Max(8, (int)(half * PI / B(1.7)) / 2 * 2); int Cell(double x) => (int)Floor(Acos(Clamp((x - cx) / half, -1, 1)) / part + 0.5); for (int x = xa; x < xb; x++) { double xm = x + 0.5; int hi = Top(xm), lo = Min(hi - rib / 2 - 1, Min(Top(xm - 1), Top(xm + 1))); if (Abs(xm - cx) > half - 1.5) lo = base0 - 1; bool bar = Cell(xm) != Cell(xm + 1) || Cell(xm) != Cell(xm - 1); for (int z = z0; z < z1; z++) { int f = Min((z - zw + 1000 * B(4)) % B(4), B(4) - 1 - (z - zw + 1000 * B(4)) % B(4)); bool r = f < rib / 2 || rib == 1 && f == 0 && (z - zw + 1000 * B(4)) % B(4) == 0 || z >= z1 - rib; bool skip = false; if (z < zw) foreach (var q in parts) skip |= In0(q, x, z); if (skip) continue; g.Box(x, r ? Max(base0 - 1, lo - rib) : lo, z, x + 1, hi, z + 1, r || bar ? B0 : G); } }
            // a raised lantern along the ridge and a glass screen at the end
            int lw = (int)(half * 0.2), lh = V(14, 7, 3, 2), yt = base0 + (int)rise; if (Q < 3) for (int s = 0; s < 2; s++) { int x = s == 0 ? (int)cx - lw : (int)Ceiling(cx) + lw - rib / 2 - (rib == 1 ? 1 : 0), x2 = x + Max(1, rib / 2); g.Box(x, yt - V(8, 4, 2, 1), z0, x2, yt + lh, z1, G); for (int z = z0; z < z1; z += B(1)) g.Box(x, yt - V(8, 4, 2, 1), z, x2, yt + lh, z + Max(1, rib / 2), B0); } if (Q < 3) for (int x = (int)cx - lw - V(3, 2, 1, 1); x < Ceiling(cx) + lw + V(3, 2, 1, 1); x++) { int e = (int)Min(x - ((int)cx - lw - V(3, 2, 1, 1)), Ceiling(cx) + lw + V(3, 2, 1, 1) - 1 - x); g.Box(x, yt + lh - 1 + (int)(e * 0.4), z0, x + 1, yt + lh + V(3, 2, 1, 1) + (int)(e * 0.4), z1, K); }
            for (int x = xa + 1; x < xb - 1; x++) for (int y = base0 - V(4, 2, 1, 1); y < Top(x + 0.5); y++) { double u = x + 0.5 - cx, v = y + 0.5 - base0, d = Sqrt(u * u + v * v), an = Atan2(v, u), w = PI / (Q > 1 ? 8 : 12), off = Abs(an - Round(an / w) * w) * d; bool bar = v < V(4, 2, 1, 1) || off < V(1.4, 0.9, 0.6, 0.6) && d > half * 0.35 || Abs(d - half * 0.35) < V(2, 1, 0.6, 0.6) || Abs(d - half * 0.68) < V(1.2, 0.8, 0.5, 0.5); g.Box(x, y, z1 - V(3, 2, 1, 1), x + 1, y + 1, z1, bar ? B0 : G); }
            // platforms and tracks
            int xi = xa + t, tw = B(3.5), two = wi >= B(15) ? 2 : 1, side0 = (wi - two * tw) / (two + 1), head0 = B(4); g.Box(xi, 0, z0, xb - t, bed, z1, Mat(g, "GraniteCobble")); g.Box(xi, 0, z0, xb - t, fl, z0 + head0, P); for (int i = 0; i <= two; i++) { int p0 = i == two ? xb - t - side0 : xi + i * (side0 + tw), p1 = p0 + side0; if (i == 1 && two == 2) { p0 = xi + side0 + tw; p1 = xb - t - side0 - tw; } g.Box(p0, 0, z0, p1, fl, z1, P); if (Q < 3) for (int e = 0; e < 2; e++) { int q = e == 0 ? p0 : p1 - V(3, 2, 1, 0); if (e == 0 ? i > 0 : i < two) g.Box(q, fl - V(3, 2, 1, 1), z0 + head0, q + V(3, 2, 1, 0), fl, z1, T); } if (full && Q < 3) for (int z = z0 + head0 + B(2); z < z1 - B(3); z += B(5)) Bench(g.At((p0 + p1) / 2, 0, z, 1), 0, fl, B(2)); }
            for (int i = 0; i < two; i++) { int c = i == 0 ? xi + side0 + tw / 2 : xb - t - side0 - tw / 2; Track(c, z0 + head0, z1, bed); int zb = z0 + head0; g.Box(c - V(16, 8, 4, 2), bed, zb, c + V(16, 8, 4, 2), fl + V(4, 2, 1, 1), zb + V(5, 3, 1, 1), C); if (i == 0) Train(c, zb + B(1), z1 - B(1), bed + V(6, 4, 2, 2)); }
            if (mid.shape == 1) return; var back = home.At(mid.L, 0, z0, 2); Use(mid); OneDoor(back, L, wayW, wayH, hn, t); DoorsBack(back);
        }
        void DoorsBack(Pen w) { int two = 2 * U, off2 = wayW + 8 * U; if (mid.L > B(12)) for (int s = -1; s < 2; s += 2) OneDoor(w, mid.L + s * off2, two, B(2), hn, t); }
        /// <summary>A bench with a back; cx2 / 2: its middle.</summary>
        void Bench(Pen w, int cx, int y, int wide) { int h = V(7, 4, 2, 1), d = V(8, 4, 2, 1), th = V(2, 1, 1, 1), a = cx - wide / 2, b = a + wide; w.Box(a, y + h - th, 0, b, y + h, d, W); w.Box(a, y + h, d - th, b, y + V(16, 8, 4, 2), d, W); for (int s = 0; s < 2; s++) { int x = s == 0 ? a + V(3, 1, 0, 0) : b - V(5, 2, 1, 1); w.Box(x, y, 0, x + V(2, 1, 1, 1), y + h, d, B0); } }
        /// <summary>A platform along the building under a roof on iron columns, a track before it.</summary>
        void Canopy(int zc)
        {
            g = home; int deep = B(4), z1 = zc + deep, yc = fl + B(3.4), x0 = 9999, x1 = -9999, th = V(3, 2, 1, 1), row = zc + B(2.6), bed = V(3, 2, 1, 1); foreach (var q in parts) if (q.role < 3) { x0 = Min(x0, q.x0); x1 = Max(x1, q.x1); g.Box(q.x0, 0, q.z1, q.x1, fl, z1, P); if (yc + B(0.5) < q.hn) g.Box(q.x0, yc, q.z1, q.x1, yc + th, zc, R); }
            int len = x1 - x0, m = Max(1, (int)Round(len / 4.0 / U)); if (Q < 3) g.Box(x0, fl - V(3, 2, 1, 1), z1 - V(4, 2, 1, 1), x1, fl, z1, T); for (int z = zc; z < z1; z++) { int up = Abs(z - row) / V(4, 3, 3, 3); g.Box(x0, yc + Min(up, V(8, 4, 1, 1)) * (z > row ? 1 : 0), z, x1, yc + th + Min(up, V(8, 4, 1, 1)) * (z > row ? 1 : 0), z + 1, Q < 3 && z > row + V(8, 4, 2, 1) && z < z1 - V(6, 3, 1, 1) ? G : R); } g.Box(x0, yc - V(6, 3, 1, 1), row - V(2, 1, 0, 0), x1, yc + 1, row + V(2, 1, 1, 1), B0);
            for (int i = 0; i <= m; i++) { int x = x0 + V(8, 4, 2, 1) + Edge(len - V(16, 8, 4, 2), m, i); Column(g, x, row, fl, yc - V(6, 3, 1, 1), V(3.5, 2, 0.5, 0.5), 0, C); if (Q < 3) for (int e = 1; e < B(0.9); e++) { int low = (int)(B(0.9) * (1 - Sqrt(1 - Sq(1 - e / (double)B(0.9))))); foreach (int zz in new[] { row - e - 1, row + e }) g.Box(x - V(1, 1, 0, 0), yc - V(6, 3, 1, 1) - low - V(2, 1, 1, 1), zz, x + V(1, 1, 1, 1), yc - V(6, 3, 1, 1) - low + 1, zz + 1, C); g.Box(x - V(1, 1, 0, 0), yc - 1, row, x + V(1, 1, 1, 1), yc + 1, z1, B0); } }
            if (Q < 3) Rail(g, x0, x1, yc + V(4, 2, 0, 0) - V(4, 3, 1, 1), z1 - V(2, 1, 1, 1), z1, T, Q == 0 ? new[] { "######", "######", "######", ".####.", ".####.", "..##.." } : Q == 1 ? new[] { "###", "###", "###", ".#." } : new[] { "##", "#." });
            g.Box(x0, 0, z1, x1, bed, z1 + B(3.6), Mat(g, "GraniteCobble")); var was = g; g = home.At(x0, 0, z1 + B(1.8), 1); Track(0, 0, len, bed); Train(0, B(1), len - 1, bed + V(6, 4, 2, 2)); g = was; if (full && Q < 3) foreach (var q in parts) if (q.role == 1 && q.L > B(4)) Bench(home.At((q.x0 + q.x1) / 2, 0, q.z1 + V(9, 5, 2, 1) , 0), 0, fl, B(2)); if (mid.shape == 1) return; var back = home.At(mid.L, 0, mid.z1, 2); Use(mid); OneDoor(back, L, wayW, wayH, Min(yc, ns > 1 ? ys[1] : hn) - 1, t);
        }
        /// <summary>Paving round the building with lamps before it.</summary>
        void Street()
        {
            home.S.TryGetBounds(out _, out _, out _, out _, out _, out _); int x0 = 9999, x1 = -9999, z0 = 9999, z1 = -9999, m = B(2), th = V(16, 8, 2, 1); foreach (var q in parts) { x0 = Min(x0, q.x0); x1 = Max(x1, q.x1); z0 = Min(z0, q.z0); z1 = Max(z1, q.z1); } if (behind == 3) { z1 = mid.z1 + B(Round(28 * dk)); x0 = Min(x0, -U); x1 = Max(x1, mid.L + U); } if (behind == 4) z1 += B(7.6); z0 -= B(5) + fl * V(2, 2, 1, 1) + (frontKind == 1 || frontKind == 2 ? B(3) : 0); x0 -= m; x1 += m; z1 += m; g.Box(x0, -th, z0, x1, 0, z1, P); byte line = Mat(g, "Andesite"); int c = B(1); if (Q < 3) for (int x = x0; x < x1; x += Q < 2 ? c : 2 * c) for (int z = z0; z < z1; z += Q < 2 ? c : 2 * c) if ((((x - x0) / c + (z - z0) / c) / (Q < 2 ? 1 : 2) & 1) == 0) g.Box(x, -1, z, Min(x1, x + (Q < 2 ? c : 2 * c)), 0, Min(z1, z + (Q < 2 ? c : 2 * c)), line);
            for (int i = 0; i < 4 && Q < 4; i++) { double f = i < 2 ? 0.07 + i * 0.22 : 0.71 + (i - 2) * 0.22; int x = (int)Round(x0 + (x1 - x0) * f), z = z0 + B(1), h = B(2.7), q = V(3, 2, 1, 1), r = V(4, 2, 1, 1); if (i > 1) x = x0 + x1 - (int)Round(x0 + (x1 - x0) * (1 - f)); if (Q > 1) { g.Box(x, 0, z, x + 1, h, z + 1, B0); g.Box(x, h, z, x + 1, h + V(0, 0, 2, 1), z + 1, Mat(g, "YellowGlass")); if (Q == 2) { g.Box(x - 1, h + 2, z - 1, x + 2, h + 3, z + 2, B0); g.Box(x - 1, 0, z - 1, x + 2, 1, z + 2, B0); } continue; } Drum(g, x, z, 0, V(8, 4, 1, 1), V(5, 3, 1, 1), 0, 0, B0); Drum(g, x, z, V(8, 4, 1, 1), h, V(2, 1, 1, 1), 0, 0, B0); g.Box(x - r, h, z - r, x + r, h + 1, z + r, B0); g.Box(x - r, h + 1, z - r, x + r, h + V(11, 6, 0, 0), z + r, Mat(g, "YellowGlass")); for (int e = 0; e < 4; e++) { int ex = (e & 1) == 0 ? x - r : x + r - 1, ez = e < 2 ? z - r : z + r - 1; g.Box(ex, h + 1, ez, ex + 1, h + V(11, 6, 0, 0), ez + 1, B0); } for (int e = 0; e < r + 1; e++) g.Box(x - r - 1 + e, h + V(11, 6, 0, 0) + e, z - r - 1 + e, x + r + 1 - e, h + V(12, 7, 0, 0) + e, z + r + 1 - e, B0); }
        }
        /// <summary>An open hall: posts on stone feet with braces and beams, a low step round the paving.</summary>
        void Posts(Part q)
        {
            int post = V(12, 6, 2, 1), foot = V(16, 8, 4, 2), fh = B(0.9), y1 = hn - V(10, 5, 2, 1), arm = B(1.1), th = V(6, 3, 1, 1), eav = Eav(q), cover = V(6, 3, 2, 1); g.Box(0, 0, 0, L, fl, Z, P); p.Fill(g, 0, Max(1, fl / 2), 1, V(12, 6, 2, 1), F); int m = Max(1, (int)Round(Z / 4.6 / U)); for (int j = 0; j <= m; j++)
            {
                int zf = j == 0 ? 0 : j == m ? Z - foot : (int)Round((Edge(Z, m, j) - foot / 2) / (double)U) * U, zp = zf + (foot - post) / 2, top = hn; g.Box(0, top - V(10, 5, 2, 1), zp, L, top, zp + post, T); for (int i = 0; i <= n; i++)
                {
                    int xf = i == 0 ? 0 : i == n ? L - foot : (int)Round((Edge(L, n, i) - foot / 2) / (double)U) * U, xp = xf + (foot - post) / 2; g.Box(xf, fl, zf, xf + foot, fl + fh, zf + foot, F); g.Box(xp, fl + fh, zp, xp + post, top, zp + post, T); if (i > 0 && i < n && j > 0 && j < m) { int king = hn + RoofAt(q, xp + post / 2, q.z0 + zp + post / 2) - cover; if (king > hn) g.Box(xp + 1 - V(0, 0, 1, 1), hn, zp + 1 - V(0, 0, 1, 1), xp + post - V(1, 1, 0, 0), king, zp + post - V(1, 1, 0, 0), T); } if (j == 0) g.Box(xp, y1, 0, xp + post, hn, Z, T); if (Q < 3) for (int e = 0; e < arm; e++) { int hh = arm - e; for (int d = 0; d < 4; d++) { int bx = d == 0 ? xp - e - 1 : d == 1 ? xp + post + e : xp + (post - th) / 2, bz = d == 2 ? zp - e - 1 : d == 3 ? zp + post + e : zp + (post - th) / 2, tt = d < 2 ? top - V(10, 5, 2, 1) : y1; if (bx < 0 || bz < 0 || bx >= L || bz >= Z) continue; g.Box(bx, tt - hh - V(4, 2, 1, 1), bz, bx + (d < 2 ? 1 : th), tt - hh + V(2, 1, 1, 0), bz + (d < 2 ? th : 1), W2); } }
                }
            }
        }
        // ---- inside ----
        byte Rd, Au; double ox, oz; int oy;
        static readonly string[] Uses = { "3 3 3", "3 3 1", "3 3 3", "3 3 0", "3 3 0", "1 1 1", "0 0 0", "0 0 0", "0 0 0", "9 0 0", "2 2 2", "2 2 2", "9 9 4", "3 3 3", "1 0 0", "9 3 3", "0 0 0" };   // what stands in the middle, in the other blocks, upstairs: 0 desks, 1 exhibits, 2 stalls, 3 benches, 4 beds
        (int x0, int z0, int x1, int z1) Room(Part q) { int j = q.join; if (q.shape == 1) { int k = (int)(q.r * 0.7) - t, cx = (q.x0 + q.x1) / 2, cz = (q.z0 + q.z1) / 2; return (cx - k, cz - k, cx + k, cz + k); } return (q.x0 + ((j & 2) != 0 ? 0 : t), q.z0 + (q == mid && inner > 0 ? inner : (j & 1) != 0 ? 0 : t) + (q.shape == 3 ? q.hole : 0), q.x1 - ((j & 8) != 0 ? 0 : t), q.z1 - ((j & 4) != 0 ? 0 : t)); }
        /// <summary>There is a floor and nothing on it.</summary>
        bool Clear(int x0, int z0, int x1, int z1, int y, int h) { int st = V(4, 2, 1, 1); for (int x = x0; x < x1 + st; x += st) for (int z = z0; z < z1 + st; z += st) { int xx = Min(x, x1 - 1), zz = Min(z, z1 - 1); if (home.Get(xx, y - 1, zz) == 0) return false; for (int i = 0; i < h; i += st) if (home.Get(xx, y + i, zz) != 0) return false; } return true; }
        /// <summary>Things in rows where there is place for them; the steps and sizes in blocks.</summary>
        void Fit(Part q, int y, double sx, double sz, double wx, double wz, double h, Action<Pen, int> draw, int za = -99999, int zb = 99999)
        {
            var r = Room(q); r.z0 = Max(r.z0, za); r.z1 = Min(r.z1, zb); int X = B(sx), Y = B(sz), w = B(wx), d = B(wz), nx = (r.x1 - r.x0 - 2 * U - w) / X + 1, nz = (r.z1 - r.z0 - 2 * U - d) / Y + 1; for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { int cx = (r.x0 + r.x1 + (2 * i - nx + 1) * X) / 2, cz = (r.z0 + r.z1 + (2 * j - nz + 1) * Y) / 2; if (Clear(cx - w / 2, cz - d / 2, cx + (w + 1) / 2, cz + (d + 1) / 2, y, B(h))) draw(home.At(cx, y, cz), i + j * 3); }
        }
        void Inside()
        {
            if (a["inside"] == 2 || Q > 2) return; Rd = Mat(g, "TileRed"); Au = Mat(g, "Gold"); Part hall = null, st = null; foreach (var q in parts) { if (q.role == 3) hall = q; if (q.role == 4) st = q; } bool play = st != null || kind < 3, free = full && mid.shape != 4 && (st != null || kind == 1 || kind == 2 || kind == 0 && hall == null || kind == 6 || kind == 13 || kind == 16); int th = V(4, 2, 1, 1); if (ox != 0) Drum(g, ox, oz, fl, oy, V(14, 7, 3, 2), 0, 0, S);
            foreach (var q in parts) { if (q.shape == 4 || q.role == 4 || q.ns < 2 || q == mid && free) continue; var r = Room(q); g = home; if (q.shape == 0) { Floors(r.x0, r.z0, r.x1, r.z1, q.ys, q.role != 5 && q.L > B(8), q.Z > B(9) && kind != 12 ? q.L / B(4.5) : 0); if (q.role == 5 && Q < 2) Ladder(q); } else for (int i = 1; i < q.ns; i++) if (q.shape == 1) { int y = q.ys[i]; Disk0(q.x0 + q.r, q.z0 + q.r, q.r - t + 1, (d, an, x, z) => { if (q.role != 6 || z < t) home.Box(x, y - th, z, x + 1, y, z + 1, W); }); } else { Use(q); p.Fill(g, ys[i] - th, ys[i], -9999, -t, W); } }
            g = home; Links(); if (!full) return; if (play) Play(st == null && hall != null ? hall : mid, st); else if (kind == 6) Reading(); else if (kind == 13) Arena(); else if (kind == 16) Chamber(); else if (kind == 9) Bank0(); else if (kind == 12) for (int b = 0; b < mid.k; b++) { int c = Mid(mid.L, mid.k, b) / 2, z = Room(mid).z0 + B(1); if (Clear(c - U, z, c + U, z + B(5), fl, B(3))) Engine(home.At(c, fl, z)); } else if (kind == 15) Basin(); else if (kind == 3 || kind == 4) { var r = Room(mid); int len = Min(B(6), r.x1 - r.x0 - B(3)), zc = r.z1 - B(2.4), x0 = r.x0 + B(1); if (kind == 4) { x0 = r.x1 - U; if (r.z1 - r.z0 > B(6) && Clear(x0 - U, r.z0 + B(2), x0, r.z1 - B(2), fl, B(3))) Counter(home.At(x0, fl, r.z0 + B(2), 3, true), r.z1 - r.z0 - B(4)); Chandelier((r.x0 + r.x1) / 2, (r.z0 + r.z1) / 2, fl + B(7)); } else for (int i = 0; i < 9 && len > U; i++, zc -= U / 2) if (Clear(x0, zc, x0 + len, zc + U, fl, B(2.5))) { Counter(home.At(x0, fl, zc), len); break; } }
            var use = Uses[kind].Split(' '); foreach (var q in parts) for (int i = 0; i < q.ns; i++) { if (q.role > 3 && q.role != 6 || q == mid && (free || play && hall == null) || play && q == hall && st == null) continue; int what = use[i > 0 ? 2 : q == mid ? 0 : 1][0] - '0'; if (what < 9) Fill0(q, i, what); }
        }
        void Fill0(Part q, int i, int what)
        {
            int y = q.ys[i], za = Room(q).z0 + (q == mid && i == 0 ? U : 0); if ((kind == 7 || kind == 8) && what == 0 && (q != mid || i > 0)) { var r = Room(q); int c = (r.x0 + r.x1) / 2, z = za + B(0.6), hw = B(1.2), leg = V(2, 1, 1, 1); if (Clear(c - hw, z, c + hw, z + leg, y, B(2))) { home.Box(c - hw, y + V(12, 6, 3, 2), z, c + hw, y + V(30, 15, 7, 4), z + leg, W2); home.Box(c - hw + leg, y + V(14, 7, 4, 2), z + leg - (Q < 2 ? 1 : 1), c + hw - leg, y + V(28, 14, 6, 3), z + leg, Mat(g, "Slate")); foreach (int x in new[] { c - hw, c + hw - leg }) home.Box(x, y, z, x + leg, y + V(12, 6, 3, 2), z + leg, W2); } za += B(1.4); }
            if (q.shape == 4) { int m = Max(1, (int)Round(q.Z / 4.6 / U)); for (int j = 0; j < m; j++) for (int k = 0; k < q.k; k++) if (Clear(c0(k) - B(1.1), c1(j) - B(0.8), c0(k) + B(1.1), c1(j) + B(0.8), y, B(2.6))) Stall(home.At(c0(k), y, c1(j)), j * 3 + k); return; int c0(int k) => Mid(q.L, q.k, k) / 2; int c1(int j) => q.z0 + Mid(q.Z, m, j) / 2; }
            switch (what) { case 0: Fit(q, y, 2.6, 2.4, 1.5, 1.7, 1.2, Desk, za); break; case 1: Fit(q, y, 3.2, 3.2, 1.2, 1.2, 2.9, Show, za); break; case 2: Fit(q, y, 3.4, 3, 2.2, 1.6, 2.6, Stall, za); break; case 3: Fit(q, y, 3.4, 3.4, 2.1, 1.2, 1.2, (w, k) => { int d = V(8, 4, 2, 1); Bench(w.At(0, 0, -d), 0, 0, B(2)); Bench(w.At(0, 0, d, 2), 0, 0, B(2)); }, za); break; default: Fit(q, y, 2.4, 3, 1.1, 2.1, 1.2, Bed, za); break; }
        }
        /// <summary>Doorways in the walls between blocks of different height, on every floor that both have.</summary>
        void Links()
        {
            foreach (var r in parts) foreach (var q in parts)
                {
                    if (q == r || q.hn >= r.hn || q.shape == 4 || r.shape > 1 || r.role == 4 && full) continue; for (int s = 0; s < (r.shape == 1 ? 1 : 4); s++)
                    {
                        int len = r.shape == 1 ? (int)(2 * PI * r.r) : s % 2 == 0 ? r.L : r.Z, a0 = -1, b0 = -1, d = t + V(4, 2, 1, 1); for (int x = t; x < len - t; x += V(4, 2, 1, 1)) { int px, pz; if (r.shape == 1) { double an = ((x + 0.5) / len - 0.5) * 2 * PI; px = (int)Floor(r.x0 + r.r + Sin(an) * (r.r + d)); pz = (int)Floor(r.z0 + r.r - Cos(an) * (r.r + d)); } else (px, pz) = s == 0 ? (r.x0 + x, r.z0 - d) : s == 1 ? (r.x0 - d, r.z1 - 1 - x) : s == 2 ? (r.x1 - 1 - x, r.z1 - 1 + d) : (r.x1 - 1 + d, r.z0 + x); if (!In0(q, px, pz, -t)) continue; if (a0 < 0) a0 = x; b0 = x; }
                        int run = b0 - a0 + 1; if (a0 < 0 || run < B(1.2)) continue; int m = Clamp(run / B(5), 1, 3), wd = r.role == 5 || q.role == 5 || run < B(3) ? U : 2 * U, high = B(wd > U ? 2.5 : 2); for (int i = 0; i < q.ns; i++) { int y = q.ys[i]; if (y + high > q.hn || Array.IndexOf(r.ys, y) < 0) continue; for (int j = 0; j < m; j++) { int c = a0 + Mid(run, m, j) / 2; if (r.shape == 0) { int x0 = Clamp((int)Round((c - wd / 2) / (double)U) * U, a0, Max(a0, b0 + 1 - wd)); Face(home, r.x0, r.z0, r.x1, r.z1, s).Box(x0, y, -V(5, 3, 2, 1), x0 + wd, y + high, t, 0); continue; } double an = ((c + 0.5) / len - 0.5) * 2 * PI, k = r.r + V(5, 3, 2, 1); for (int x = r.x0 - U; x < r.x1 + U; x++) for (int z = r.z0 - U; z < r.z1 + U; z++) { double dx = x + 0.5 - r.x0 - r.r, dz = z + 0.5 - r.z0 - r.r, far = dx * Sin(an) - dz * Cos(an); if (far > 0 && Abs(dx * Cos(an) + dz * Sin(an)) < wd / 2.0 && Sq(dx) + Sq(dz) < k * k && Sq(dx) + Sq(dz) > Sq(r.r - t - 1)) home.Box(x, y, z, x + 1, y + high, z + 1, 0); } } }
                    }
                }
        }
        void Ladder(Part q) { int x = (q.x0 + q.x1) / 2, z = q.z1 - t, w = V(5, 3, 0, 0), bar = V(2, 1, 0, 0), top = q.ys[q.ns] - (topKind == 7 ? 0 : B(1)); home.Box(x - w - bar, fl, z - V(8, 4, 0, 0), x + w + bar, top, z - bar, 0); for (int s = 0; s < 2; s++) home.Box(s == 0 ? x - w - bar : x + w, fl, z - bar, s == 0 ? x - w : x + w + bar, top, z, W2); for (int y = fl + V(4, 2, 0, 0); y < top; y += V(5, 3, 0, 0)) home.Box(x - w, y, z - bar, x + w, y + bar, z - bar + 1, W2); }
        // ---- things ----
        void Desk(Pen w, int i)
        {
            int th = V(2, 1, 1, 1), hw = B(0.7), h = V(13, 7, 3, 2), d = V(11, 6, 3, 2), cw = V(5, 3, 1, 1), ch = V(8, 4, 2, 1), z = V(4, 2, 1, 1), cd = V(9, 5, 2, 1); w.Box(-hw, h - th, -d, hw, h, 0, W); foreach (int s in new[] { -hw, hw - th }) w.Box(s, 0, -d, s + th, h - th, 0, W2); if (Q < 2) w.Box(-hw + th, h / 2, -d + 1, hw - th, h - th, -d + 2, W2);
            w.Box(-cw, ch - th, z, cw, ch, z + cd, W2); w.Box(-cw, ch, z + cd - th, cw, V(17, 9, 4, 3), z + cd, W2); foreach (int x in new[] { -cw, cw - th }) foreach (int zz in new[] { z, z + cd - th }) w.Box(x, 0, zz, x + th, ch - th, zz + th, W2); if (Q > 1) return; w.Box(-V(4, 2, 0, 0), h, -d / 2 - V(2, 1, 0, 0), V(4, 2, 0, 0), h + 1, -d / 2 + V(3, 2, 0, 0), Mat(g, "Plaster")); if (i % 2 == 0) w.Box(hw - V(5, 3, 0, 0), h, -d + V(2, 1, 0, 0), hw - V(2, 1, 0, 0), h + V(6, 3, 0, 0), -d + V(5, 3, 0, 0), i % 4 == 0 ? Au : Rd);
        }
        void Globe(Pen w, int y, double r, byte c, byte c2) { int k = (int)r + 1; for (int x = -k; x < k; x++) for (int yy = 0; yy < 2 * r; yy++) for (int z = -k; z < k; z++) if (Sq(x + 0.5) + Sq(yy + 0.5 - r) + Sq(z + 0.5) <= r * r) w.Set(x, y + yy, z, Hash01(x / 3 + 9, yy / 3, z / 3 + 9) < 0.4 ? c2 : c); }
        void Show(Pen w, int i)
        {
            int q = V(7, 4, 2, 1), h = V(11, 6, 2, 1); w.Box(-q, 0, -q, q, h, q, T); if (Q < 2) foreach (int y in new[] { 0, h - 2 }) w.Box(-q - 1, y, -q - 1, q + 1, y + 2, q + 1, D); switch ((i % 4 + 4) % 4) { case 0: Saint(w, 0, h, V(4, 2, 1, 1), V(30, 15, 6, 3), D); break; case 1: if (Q < 2) Urn(w, 0, 0, h); else w.Box(-1, h, -1, 1, h + 2, 1, Au); break; case 2: { int u = V(14, 7, 3, 2); w.Box(-q, h, -q, q, h + u, q, G); w.Box(-q + 1, h, -q + 1, q - 1, h + u - 1, q - 1, 0); int e = V(3, 2, 1, 1); w.Box(-e, h, -e, e, h + V(4, 2, 1, 1), e, Au); if (Q < 2) w.Box(-1, h, -1, 1, h + V(9, 5, 0, 0), 1, Au); break; } default: { double r = V(8, 4, 2, 1); w.Box(-1, h, -1, 1, h + V(3, 2, 1, 1), 1, B0); Globe(w, h + V(2, 1, 1, 1), r, Mat(g, "BlueGlass"), Mat(g, "DaubGreen")); break; } }
        }
        void Stall(Pen w, int i)
        {
            int th = V(2, 1, 1, 1), hw = B(1), d = B(0.5), h = V(12, 6, 3, 2), cw = V(9, 5, 2, 1), top = B(2.1); w.Box(-hw, h - th, -d, hw, h, d, W); foreach (int s in new[] { -hw, hw - th }) w.Box(s, 0, -d, s + th, h - th, d, W2); if (Q < 2) w.Box(-hw + th, V(3, 2, 0, 0), -d + 1, hw - th, h - th, -d + 2, W2); for (int k = 0; k < 3; k++) { int x = -hw + Spread(3, 2 * hw, cw, k), up = V(4, 2, 1, 1); byte c = Mat(g, new[] { "TileRed", "DaubYellow", "DaubGreen", "DaubOrange", "Purpleheart" }[((i + k * 2) % 5 + 5) % 5]); if (Q > 1) { w.Box(x, h, -d + 1, x + cw, h + 1, d - 1, c); continue; } w.Box(x, h, -d + 2, x + cw, h + up, d - 2, W2); w.Box(x + 1, h + 1, -d + 3, x + cw - 1, h + up, d - 3, c); for (int xx = x + 1; xx < x + cw - 1; xx += 2) for (int z = -d + 3; z < d - 4; z += 2) w.Set(xx, h + up, z, c); }
            if ((i & 1) != 0) return; foreach (int x in new[] { -hw, hw - th }) foreach (int z in new[] { -d, d - th }) w.Box(x, 0, z, x + th, top, z + th, W2); byte a0 = Mat(g, "Plaster"); int wd = V(4, 2, 1, 1); for (int x = -hw - V(2, 1, 0, 0); x < hw + V(2, 1, 0, 0); x++) for (int z = -d - V(5, 3, 1, 1); z < d + V(2, 1, 0, 0); z++) { int y = top + (z + d) / V(3, 3, 4, 4); w.Box(x, y - (z < -d - V(3, 2, 0, 0) ? V(3, 2, 0, 0) : 0), z, x + 1, y + V(2, 1, 1, 1), z + 1, (x + hw + 4 * wd) / wd % 2 == 0 ? Rd : a0); }
        }
        void Bed(Pen w, int i) { int hw = V(8, 4, 2, 1), hl = V(16, 8, 4, 2), h = V(6, 3, 1, 1), th = V(2, 1, 1, 1); w.Box(-hw, h - th, -hl, hw, h, hl, W2); foreach (int x in new[] { -hw, hw - th }) foreach (int z in new[] { -hl, hl - th }) w.Box(x, 0, z, x + th, h, z + th, W2); w.Box(-hw, h, hl - th, hw, h + V(8, 4, 2, 1), hl, W2); byte c = Mat(g, "Plaster"); w.Box(-hw + V(1, 0, 0, 0), h, -hl, hw - V(1, 0, 0, 0), h + V(3, 2, 1, 1), hl - th, c); w.Box(-hw, h, -hl, hw, h + V(4, 2, 1, 1), hl / 3, Rd); }
        /// <summary>A long counter with panes over it; it looks to the front.</summary>
        void Counter(Pen w, int len)
        {
            int h = V(16, 8, 4, 2), d = V(9, 5, 2, 1), up = V(36, 18, 9, 5), th = V(2, 1, 1, 1), pw = V(3, 2, 1, 1), m = Max(1, len / B(1.6)); w.Box(0, 0, 0, len, h, d, W2); w.Box(0, h - th, Q < 2 ? -1 : 0, len, h, d, W); if (Q < 2) for (int k = 0; k < m; k++) { int x = Edge(len, m, k) + pw; w.Box(x, V(3, 2, 0, 0), -1, Edge(len, m, k + 1) - pw, h - th - 1, 0, W); } for (int k = 0; k <= m; k++) { int x = Spread(m + 1, len, pw, k); w.Box(x, h, d - pw, x + pw, up, d, W2); } w.Box(0, up, d - pw, len, up + pw, d, W2); for (int x = 0; x < len; x += V(3, 2, 2, 2)) w.Box(x, h + V(6, 3, 2, 1), d - 1, x + 1, up, d, Au);
        }
        /// <summary>A ring of lights hanging on a chain from what is over it.</summary>
        void Chandelier(int cx, int cz, int y) { int i = 0; while (i < B(26) && home.Get(cx, y + i, cz) == 0) i++; if (i == B(26) || i < V(3, 2, 2, 2) || home.Get(cx + B(1), y, cz) != 0) return; home.Box(cx, y - 1, cz, cx + V(2, 1, 1, 1), y + i, cz + V(2, 1, 1, 1), Au); double r = B(1.3); int th = V(2, 1, 1, 1); Drum(home, cx, cz, y, y + th, r, th, 0, Au); home.Box(cx - (int)r, y, cz, cx + (int)r, y + th, cz + th, Au); home.Box(cx, y, cz - (int)r, cx + th, y + th, cz + (int)r, Au); byte c = Mat(g, "YellowGlass"); for (int s = 0; s < 8; s++) { double an = s * PI / 4, f = r - V(1, 1, 0.5, 0.5); int x = (int)Floor(cx + Sin(an) * f), z = (int)Floor(cz + Cos(an) * f); if (home.Get(x, y, z) != 0) home.Box(x, y + th, z, x + th, y + th + V(4, 2, 1, 1), z + th, c); } }
        /// <summary>A row of seats that look away from the front.</summary>
        void Seats(Pen w, int x0, int x1, int z, int y)
        {
            int one = V(11, 6, 3, 2), m = (x1 - x0) / one, h = V(8, 4, 1, 1), d = V(9, 5, 1, 1), b = V(2, 1, 1, 1); if (m < 1) return; x0 += (x1 - x0 - m * one) / 2; x1 = x0 + m * one; if (Q > 1) { w.Box(x0, y, z, x1, y + 3, z + 1, Rd); w.Box(x0, y, z + 1, x1, y + 1, z + 2, Rd); return; }
            for (int k = 0; k <= m; k++) w.Box(x0 + k * one, y, z, x0 + k * one + 1, y + h + V(4, 2, 0, 0), z + b + d, W2); for (int k = 0; k < m; k++) { int a0 = x0 + k * one + 1, e = a0 + one - 1; w.Box(a0, y + h - V(3, 2, 0, 0), z, e, y + h, z + b + d, Rd); w.Box(a0, y + h, z, e, y + V(18, 9, 0, 0), z + b, Rd); }
        }
        /// <summary>A house for plays: a foyer at the front of a deep one, seats, balconies round them, the stage at the back or in the stage house.</summary>
        void Play(Part q, Part st)
        {
            g = home; var r = Room(q); int len = r.z1 - r.z0, z0 = r.z0, cx = (r.x0 + r.x1) / 2, wl = V(8, 4, 2, 1), th = V(4, 2, 1, 1), n0 = q.shape == 1 ? 1 : q.ns; if (n0 > 1 && len > B(20)) { int zf = z0 + B(Round(len / (double)U * 0.24)); g.Box(r.x0, fl, zf, r.x1, q.hn, zf + wl, S); Floors(r.x0, z0, r.x1, zf, q.ys, false, 0); for (int i = 0; i < n0; i++) for (int e = -1; e < 2; e++) g.Box(cx + e * B(4) - U, q.ys[i], zf, cx + e * B(4) + U, q.ys[i] + B(2.5), zf + wl, 0); z0 = zf + wl; }
            int zs = st != null ? st.z0 : r.z1 - Max(B(4), B(Round((r.z1 - z0) / (double)U * 0.3))), ze = st != null ? zs + t : zs + wl; var s = st != null ? Room(st) : (r.x0, ze, r.x1, r.z1); int half = (int)(Min(r.x1 - r.x0, s.Item3 - s.Item1) * 0.36), y0 = fl + U, top = y0 + Min(B(7), (int)((q.hn - fl) * 0.6)), fw2 = V(10, 5, 2, 1), fo = V(4, 2, 1, 1); if (zs - z0 < B(3) || half < U) return;
            if (st == null) g.Box(r.x0, fl, zs, r.x1, q.hn, ze, S); g.Box(cx - half - fw2, fl, zs - fo, cx + half + fw2, top + fw2, zs, T); if (Q < 2) g.Box(cx - half - 2, fl, zs - fo - 1, cx + half + 2, top + 2, zs, Au); g.Box(cx - half, fl, zs - fo - 1, cx + half, top, ze, 0); g.Box(cx - half, fl, zs - U, cx + half, y0, ze, W); g.Box(s.Item1, fl, ze, s.Item3, y0, s.Item4, W);
            int k = V(3, 2, 1, 1); for (int x = cx - half; x < cx + half; x++) { double v = Abs(x + 0.5 - cx) / half; int low = v > 0.7 ? y0 : top - (int)(B(0.9) + v * v * B(1.4)), zc = ze + (x + 9000) / k % 2; g.Box(x, low, zc, x + 1, top + fo, zc + k, Rd); if (Q < 2) g.Box(x, low + (v > 0.7 ? 2 : 0), zc, x + 1, low + (v > 0.7 ? 4 : 2), zc + 1, Au); }
            byte sky = Mat(g, "BlueGlass"), hill = Mat(g, "DaubGreen"); int zb = s.Item4 - V(2, 1, 1, 1); if (zb - ze > U) for (int x = s.Item1 + U; x < s.Item3 - U; x++) { int hy = y0 + B(1.6) + (int)(B(0.8) * Sin(x * 0.55 * 4 / U)); g.Box(x, y0, zb, x + 1, hy, s.Item4, hill); g.Box(x, hy, zb, x + 1, top, s.Item4, sky); } if (zb - ze > U) Disc(g, cx + half / 2, top - B(1.6), zb, s.Item4, B(0.6), Au);
            for (int z = z0 + B(1.6); z < zs - B(2.8); z += B(1.3)) foreach (int e in new[] { -1, 1 }) { int xa = e < 0 ? r.x0 + B(1.2) : cx + B(0.7), xb = e < 0 ? cx - B(0.7) : r.x1 - B(1.2); if (xb - xa > U && Clear(xa, z, xb, z + V(11, 6, 2, 2), fl, U)) Seats(g, xa, xb, z, fl); }
            for (int i = 1; i < n0; i++) { int y = q.ys[i], dp = B(2), zr = zs - B(1), rh = V(12, 6, 3, 2), rt = V(3, 2, 1, 1); if (y + B(2.4) > q.hn || r.x1 - r.x0 < B(9)) continue; g.Box(r.x0, y - th, z0, r.x1, y, z0 + B(2.6), W); g.Box(r.x0 + dp, y - th, z0 + B(2.6) - rt, r.x1 - dp, y + rh, z0 + B(2.6), T); Seats(g, r.x0 + B(2.2), cx - U, z0 + B(1), y); Seats(g, cx + U, r.x1 - B(2.2), z0 + B(1), y); foreach (int e in new[] { 0, 1 }) { int xa = e == 0 ? r.x0 : r.x1 - dp, xi = e == 0 ? r.x0 + dp - rt : r.x1 - dp; g.Box(xa, y - th, z0, xa + dp, y, zr, W); g.Box(xi, y - th, z0 + B(2.6) - rt, xi + rt, y + rh, zr, T); g.Box(xa, y - th, zr - rt, xa + dp, y + rh, zr, T); if (Q < 2) g.Box(xi, y + rh - 1, z0 + B(2.6), xi + rt, y + rh, zr, Au); int l2 = (zr - z0 - B(3.4)) / 2; if (l2 > U) Seats(g.At(e == 0 ? r.x0 + V(6, 3, 1, 1) : r.x1 - V(6, 3, 1, 1), 0, (z0 + B(2.6) + zr) / 2, e == 0 ? 1 : 3), -l2, l2, 0, y); } }
            Chandelier(cx, (z0 + zs) / 2, fl + B(6));
        }
        /// <summary>Everything round a middle: f gets the distance, the angle (0 looks to the front) and the place.</summary>
        void Disk0(double cx, double cz, double r, Action<double, double, int, int> f) { for (int x = (int)(cx - r) - 1; x <= cx + r; x++) for (int z = (int)(cz - r) - 1; z <= cz + r; z++) { double dx = x + 0.5 - cx, dz = z + 0.5 - cz, d = Sqrt(dx * dx + dz * dz); if (d <= r) f(d, Atan2(dx, -dz), x, z); } }
        /// <summary>A round reading room with galleries and books between the windows.</summary>
        void Reading()
        {
            double cx = mid.x0 + mid.r, cz = mid.z0 + mid.r, R0 = mid.r - t, w = 2 * PI / mid.k; int dp = V(6, 3, 1, 1), rh = V(9, 5, 3, 3), th = V(4, 2, 1, 1); var cs = new[] { "TileRed", "DaubGreen", "TileBrown", "DaubYellow", "Purpleheart", "Plaster" }; for (int i = 0; i < mid.ns; i++)
            {
                int y = mid.ys[i], j = i; Disk0(cx, cz, R0 + 0.6, (d, an, x, z) => { if (j > 0 && d > R0 - B(2.4)) home.Box(x, y - th, z, x + 1, y, z + 1, W); if (j > 0 && d > R0 - B(2.4) && d <= R0 - B(2.4) + V(2, 1, 1, 1)) { home.Box(x, y + V(12, 6, 2, 1), z, x + 1, y + V(14, 7, 3, 2), z + 1, W2); if ((x + z) % 3 == 0) home.Box(x, y, z, x + 1, y + V(12, 6, 2, 1), z + 1, W2); } double off = Abs(an / w - Round(an / w)); if (off < 0.31 || d < R0 - dp || home.Get(x, y - 1, z) == 0) return; bool end = off < 0.31 + 1.2 / (w * d); for (int yy = 0; yy < rh * 4; yy++) if (home.Get(x, y + yy, z) == 0) home.Set(x, y + yy, z, yy % rh == rh - 1 || end || d > R0 - 1.2 ? W2 : Mat(g, cs[(int)(Hash01((int)(an * d / V(2, 1.4, 1, 1)) + 700, yy / rh, j) * 5.99)])); });
            }
            double rc = B(1.3); Drum(home, cx, cz, fl, fl + V(16, 8, 4, 2), rc, V(6, 3, 1, 1), 0, W2); Drum(home, cx, cz, fl + V(14, 7, 3, 2), fl + V(16, 8, 4, 2), rc + V(1, 1, 0, 0), V(7, 4, 1, 1), 0, W); Fit(mid, fl, 2.8, 2.6, 1.5, 1.7, 1.2, Desk); Chandelier((int)cx, (int)cz, fl + B(7));
        }
        /// <summary>A ring with seats rising round it and a swing under the roof.</summary>
        void Arena()
        {
            double cx = mid.x0 + mid.r, cz = mid.z0 + mid.r, R0 = mid.r - t + 0.5, ra = Min(B(6.5), R0 * 0.52); byte sand = Mat(g, "SandBricks"); int step = V(8, 4, 2, 1), hb = V(9, 5, 2, 1); Disk0(cx, cz, R0, (d, an, x, z) =>
            {
                if (home.Get(x, fl, z) != 0 || home.Get(x, fl - 1, z) == 0) return; if (d < ra - V(8, 4, 1, 1)) { home.Set(x, fl - 1, z, sand); return; } double lat = Abs(Sin(an)) * d; if (lat < U * 1.4) return; if (d < ra) { home.Box(x, fl, z, x + 1, fl + hb - V(2, 1, 1, 1), z + 1, Rd); home.Box(x, fl + hb - V(2, 1, 1, 1), z, x + 1, fl + hb, z + 1, Au); return; } double f = (d - ra) / B(1.35) - 0.9; if (f < 0) return; int k = (int)f, h = (k + 1) * step; f -= k; home.Box(x, fl, z, x + 1, fl + h, z + 1, W); double way = Abs(Cos(an)) * d; if (way < U * 0.7) return; if (f > 0.42 && f < 0.92) home.Box(x, fl + h, z, x + 1, fl + h + V(7, 4, 1, 1), z + 1, Rd); if (f > 0.8 && f < 0.92 || Q > 1 && f > 0.6 && f < 0.92) home.Box(x, fl + h, z, x + 1, fl + h + V(15, 8, 3, 2), z + 1, Rd);
            });
            int y0 = fl + B(4), c = (int)cx, l = B(1), top = mid.hn; for (int s = -1; s < 2; s += 2) { int x = c + s * l, i = 0; while (i < B(20) && home.Get(x, y0 + i, (int)cz) == 0) i++; if (i == B(20)) return; home.Box(x, y0, (int)cz, x + 1, y0 + i, (int)cz + 1, W2); } home.Box(c - l, y0, (int)cz, c + l + 1, y0 + V(2, 1, 1, 1), (int)cz + V(2, 1, 1, 1), Au);
        }
        /// <summary>Half rings of benches before a high desk.</summary>
        void Chamber()
        {
            var r = Room(mid); int cx = (r.x0 + r.x1) / 2, zc = r.z1 - B(3), st = B(1.7), dh = V(13, 7, 3, 2); double r0 = B(2.6); Disk0(cx, zc, B(14), (d, an, x, z) =>
            {
                if (x < r.x0 + U || x >= r.x1 - U || z >= zc || z < r.z0 + B(1.6) || d < r0 || home.Get(x, fl, z) != 0 || home.Get(x, fl - 1, z) == 0) return; double f = (d - r0) / st; int k = (int)f, h = k * V(4, 2, 1, 0); f -= k; if (h > 0) home.Box(x, fl, z, x + 1, fl + h, z + 1, W); if (Abs(Sin(an)) * d < U * 0.8 || Abs(Abs(an) - PI / 4) * d < U * 0.5) return; if (f < 0.24) home.Box(x, fl + h, z, x + 1, fl + h + dh, z + 1, W2); else if (f > 0.5 && f < 0.86) home.Box(x, fl + h, z, x + 1, fl + h + (f > 0.76 ? V(17, 9, 4, 3) : V(7, 4, 2, 1)), z + 1, Rd);
            });
            int zd = zc + V(6, 3, 1, 1), hw = B(2), up = V(12, 6, 3, 2); if (Clear(cx - hw, zd, cx + hw, zd + B(2), fl, B(3))) { home.Box(cx - hw, fl, zd, cx + hw, fl + up, zd + B(2), W2); home.Box(cx - B(1.2), fl + up, zd, cx + B(1.2), fl + up + dh, zd + V(8, 4, 2, 1), W); if (Q < 2) home.Box(cx - B(1), fl + up + 2, zd - 1, cx + B(1), fl + up + dh - 2, zd, Au); home.Box(cx - V(6, 3, 1, 1), fl + up, zd + B(1.3), cx + V(6, 3, 1, 1), fl + up + V(8, 4, 2, 1), zd + B(1.8), Rd); home.Box(cx - V(6, 3, 1, 1), fl + up, zd + B(1.8), cx + V(6, 3, 1, 1), fl + up + V(28, 14, 6, 4), zd + B(1.9) + 1, Rd); }
            for (int i = 1; i < mid.ns; i++) { int y = mid.ys[i], dp = B(2), rt = V(3, 2, 1, 1); g = home; foreach (int e in new[] { 0, 1 }) { int xa = e == 0 ? r.x0 : r.x1 - dp, xi = e == 0 ? r.x0 + dp - rt : r.x1 - dp; g.Box(xa, y - V(4, 2, 1, 1), r.z0, xa + dp, y, r.z1, W); g.Box(xi, y, r.z0, xi + rt, y + V(13, 7, 3, 2), r.z1, T); } } Chandelier(cx, (r.z0 + r.z1) / 2, fl + B(6));
        }
        /// <summary>A counter across the hall, desks and a strongroom behind it.</summary>
        void Bank0()
        {
            var r = Room(mid); int zc = r.z0 + (r.z1 - r.z0) * 4 / 10, x0 = r.x0 + B(2), x1 = r.x1 - B(2), cx = (r.x0 + r.x1) / 2, zv = r.z1 - B(4), v = V(3, 2, 1, 1); for (int i = 0; i < 6 && !Clear(x0, zc, x1, zc + U, fl, B(2.4)); i++) zc += V(8, 4, 2, 1); if (x1 - x0 > B(3) && Clear(x0, zc, x1, zc + U, fl, B(2.4))) Counter(home.At(0, fl, zc).At(x0, 0, 0), x1 - x0);
            if (Clear(cx - B(2), zv, cx + B(2), zv + B(2.4), fl, B(3))) { byte steel = Mat(g, "Steel"); home.Box(cx - B(1.8), fl, zv + V(4, 2, 1, 1), cx + B(1.8), fl + B(2.8), zv + B(2.4), Mat(g, "Riveted")); double q = B(1.05); int cy = fl + B(1.35); Disc(home, cx, cy, zv + V(2, 1, 0, 0), zv + V(5, 3, 2, 2), q + V(2, 1, 0.5, 0), B0); Disc(home, cx, cy, zv, zv + V(3, 2, 1, 1), q, steel); if (Q < 2) for (int s = 0; s < 4; s++) for (double d = -q * 0.5; d < q * 0.5; d += 0.5) home.Set((int)Floor(cx + d * Sin(s * PI / 4)), (int)Floor(cy + d * Cos(s * PI / 4)), zv - 1, Au); }
            Fit(mid, fl, 2.8, 2.6, 1.5, 1.7, 1.2, Desk, zc + U);
        }
        /// <summary>A steam pump on wheels.</summary>
        void Engine(Pen w)
        {
            int N(double v) => Max(1, (int)Round(v * U / 16)); byte cop = Mat(g, "Copper"); w.Box(-N(7), N(9), N(4), N(7), N(12), N(74), B0); w.Box(-N(10), N(12), N(24), N(10), N(22), N(52), Rd); if (Q < 2) w.Box(-N(10) - 1, N(16), N(24), N(10) + 1, N(17), N(52), Au); w.Box(-N(10), N(12), N(4), N(10), N(22), N(16), Rd); w.Box(-N(10), N(22), N(13), N(10), N(31), N(16), W2); w.Box(-N(10), N(9), -N(4), N(10), N(11), N(6), W2); Drum(w, 0, N(64), N(10), N(38), N(9), 0, 0, cop); Drum(w, 0, N(64), N(36), N(39), N(10), 0, 0, Au); Drum(w, 0, N(64), N(39), N(54), Max(1, N(3)), 0, 0, B0);
            foreach (int x in new[] { -N(6), N(4) }) w.Box(x, N(22), N(20), x + N(2), N(25), N(54), W); for (int z = N(22); z < N(52); z += N(6)) w.Box(-N(6), N(23), z, N(6), N(24), z + V(2, 1, 1, 1), W); var s = w.At(0, 0, 0, 1); foreach (var e in new[] { (14, 8.0), (58, 11.0) }) foreach (int x in new[] { -N(14), N(11) }) { double q = e.Item2 * U / 16; Disc(s, -N(e.Item1), q, x, x + N(3), q, Rd); if (Q < 2) { Disc(s, -N(e.Item1), q, x, x + N(3), q * 0.72, B0); Disc(s, -N(e.Item1), q, x < 0 ? x - 1 : x, x < 0 ? x + N(3) : x + N(3) + 1, q * 0.28, Au); } w.Box(-N(12), (int)q - V(1, 1, 0, 0), N(e.Item1) - V(1, 1, 0, 0), N(12), (int)q + V(1, 1, 1, 1), N(e.Item1) + V(1, 1, 1, 1), B0); }
        }
        /// <summary>A fountain to drink from under the dome.</summary>
        void Basin()
        {
            var r = Room(mid); double odd = (r.x0 + r.x1 & 1) * 0.5, cx = (r.x0 + r.x1) / 2.0, cz = (r.z0 + r.z1) / 2 + odd; int R0 = B(2.2); if (!Clear((int)cx - R0, (int)cz - R0, (int)cx + R0, (int)cz + R0, fl, B(2.4))) return; byte wat = Mat(g, "BlueGlass"); int h = V(10, 5, 2, 1); Drum(home, cx, cz, fl, fl + h, R0, 0, 8, T); Drum(home, cx, cz, fl + V(4, 2, 1, 0), fl + h, R0 - V(5, 3, 1, 1), 0, 8, 0); Drum(home, cx, cz, fl + V(4, 2, 1, 0), fl + h - V(2, 1, 0, 0), R0 - V(5, 3, 1, 1), 0, 8, wat); int y = fl + V(20, 10, 5, 3); Drum(home, cx, cz, fl, y, V(4, 2, 1, 1) + odd, 0, 0, T); Drum(home, cx, cz, y, y + V(3, 2, 1, 1), B(0.9) + odd, 0, 0, T); Drum(home, cx, cz, y + V(3, 2, 1, 1), y + V(12, 6, 3, 2), V(2, 1, 1, 1) + odd, 0, 0, wat); Fit(mid, fl, 3.4, 3.4, 2.1, 1.2, 1.2, (w, k) => Bench(w, 0, 0, B(2)));
        }
        static readonly int[] HeadOf = { 0, 3, 3, 3, 3, 4, 2, 2, 2 }, PictureOf = { 0, 1, 2, 3, 4, 0, 0, 1, 0 };
        byte[] panes;
        Func<double, int, byte> Stain(double r, int lights)
        {
            panes ??= new[] { Mat(g, "BlueGlass"), Mat(g, "RedGlass"), Mat(g, "YellowGlass"), Mat(g, "GreenGlass"), Mat(g, "VioletGlass") }; double lw = 2 * r / Max(1, lights); int p = Max(V(12, 6, 3, 2), (int)lw + 2); if (Q > 1) return (u, y) => panes[(int)(Hash01((int)Floor(Abs(u)), y, 3) * 4.99)];
            return (u, y) => { double m = (u + r) / lw; m = (m - Floor(m) - 0.5) * lw; double v = y % p - p / 2.0 + 0.5, d = Abs(m) + Abs(v); if (lw / 2 - Abs(m) < V(3, 2, 1, 1) * 0.7) return panes[0]; if (d < p * 0.2) return panes[2]; if (d < p * 0.44) return panes[1]; return (y / p & 1) == 0 ? panes[3] : panes[4]; };
        }
        Win Make(int gap, double wide, int high, int lights, bool big = true)
        {
            double k = win == 8 ? 0.42 : win == 5 ? 0.45 : win > 5 ? 0.85 : 1; int w = Max(V(5, 3, 1, 1), (int)Round(wide * k * U)); if (((w ^ gap) & 1) == 1) w += w > wide * k * U && w > 1 ? -1 : 1; if (Q > 2 || win == 8 || win == 5) lights = 1; if (Q == 2 && win != 3) lights = Min(lights, w < 14 ? 2 : 4); while (lights > 1 && w < V(18, 9, 5, 9) * Max(1, lights / 2.0)) lights -= 2; lights = Max(1, lights);
            var o = new Win { r = w / 2.0, head = HeadOf[win], kind = lights > 1 ? PictureOf[win] : 0, lights = lights, back = V(7, 4, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = S, G = G, B = M, M = T, S = D, sill = V(3, 2, 1, 0), so = V(3, 2, 1, 0), sw = V(3, 2, 1, 0), mull = V(w > 40 ? 3 : 2, 2, 1, 1), rows = V(12, 6, 0, 0) };
            if (Q == 2 && w > 5 && lights == 1) o.kind = 0; o.step = Q == 0 ? big ? new[] { 5, 5, 2, 2, -1, -1 } : new[] { 3, 3, -1 } : Q == 1 ? big ? new[] { 3, 1, -1 } : new[] { 2, -1 } : Q == 2 && w > 2 ? new[] { 0 } : new int[0]; if (win > 5 && Q < 2) { o.wedge = 11; o.key = false; if (T == S) o.T2 = D; }
            int up = Rise(o.head, o.r, (w & 1) == 0 ? 0.5 : 0); o.h = Max(V(6, 3, 1, 1), high - up); if (Q == 2 && lights > 1) o.Whole(o.kind == 2 && w < 8 ? 1 : o.kind); if (stained) o.stain = Stain(o.r, lights); return o;
        }
        void Niche(Pen w, int cx2, int y, double wide, int high, byte back, int deep, bool ring = true) { int n = Max(1, (int)Round(wide * U)); if (((n ^ cx2) & 1) == 1) n++; var o = new Win { r = n / 2.0, head = win > 5 ? 2 : 3, back = deep, glass = 1, G = back, T = T }; o.step = ring && Q < 2 ? new[] { -1 } : new int[0]; o.h = Max(1, high - Rise(o.head, o.r, (n & 1) == 0 ? 0.5 : 0)); Put(w, cx2, y, o, deep + 1); }
        int sillLow, topLow, lean;
        double V(double f, double h, double q, double m) => Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m;
        int a0t, zr0, zr1, ridge; Func<int, int> flat;
        byte Mate;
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
        void Saint(Pen w, int cx2, int y, int z, int h, byte c)
        {
            if (h < 5) { w.Box((cx2 - (cx2 & 1)) / 2 - (1 - (cx2 & 1)), y, z - 1, (cx2 + (cx2 & 1)) / 2 + (1 - (cx2 & 1)), y + h, z, c); return; } int p = 2 - (cx2 & 1); void Bit(int a, int y0, int y1, int z0, int z1) { int x = (cx2 - a) / 2; w.Box(x, y + y0, z - z1, x + a, y + y1, z - z0, c); }
            if (h < 9) { Bit(p + (h > 6 ? 2 : 0), 0, h - 2, 0, 2); Bit(p, h - 2, h, 0, 1); return; } int b = h / 9 * 2 + p, hd = Max(p, h / 7 / 2 * 2 + p - 2 + (h > 18 ? 2 : 0)), top = h - hd - 1; Bit(b + 2, 0, h / 9, 0, b / 2 + 2); Bit(b, h / 9, h / 2, 0, b / 2 + 1); Bit(b - 2 > 0 ? b - 2 : b, h / 2, h * 2 / 3, 0, b / 2 + 1); Bit(b, h * 5 / 9, top, 0, b / 2 + 1); Bit(b - 2, h * 5 / 9 + 1, h * 7 / 10, b / 2, b / 2 + 2); Bit(Max(p, hd - 2), top, top + 1, 0, b / 2); Bit(hd, top + 1, h, 0, Max(2, hd)); if (h > 18) for (int i = 0; i < b; i += 2) w.Box((cx2 - b) / 2 + i, y + h / 9, z - b / 2 - 1, (cx2 - b) / 2 + i + 1, y + h / 2 - 1, z - b / 2, 0);
        }
        void Rosette1(Pen w, int cx2, int y, double r) { r = (cx2 & 1) == 0 ? Round(r) : Round(r - 0.5) + 0.5; if (r < 1.5) return; var o = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(3, 2, 1, 1), glass = 1, G = D, M = T, T = T, step = Q < 2 ? new[] { -1 } : new int[0], mull = 1.6 }; int n = r > 9 ? 6 : 4; o.inside = (u, yy) => { double v = yy + 0.5 - o.h, lr = r * 0.44, far = r * 0.48; if (u * u + v * v < Sq(r * 0.3)) return 1; for (int i = 0; i < n; i++) { double q = 2 * PI * i / n; if (Sq(u - far * Sin(q)) + Sq(v - far * Cos(q)) < Sq(lr * (n > 4 ? 0.78 : 0.95))) return 1; } return 3; }; Put(w, cx2, y, o, V(4, 2, 1, 1) + 1); }
        void Square(Pen w, int cx, int cy, int r) { int f = V(5, 3, 1, 1), o = V(3, 2, 1, 1); for (int s = 0; s < 4; s++) { if (s < 2) w.Box(cx - r, s == 0 ? cy - r : cy + r - f, -o, cx + r, s == 0 ? cy - r + f : cy + r, 1, T); else w.Box(s == 2 ? cx - r : cx + r - f, cy - r, -o, s == 2 ? cx - r + f : cx + r, cy + r, 1, T); } if (Q > 1) return; double q = (r - f) * 0.13; for (int s = 0; s < 4; s++) Rosette1(w, 2 * (cx + (s % 2 == 0 ? -1 : 1) * (r - f - (int)Ceiling(q) - V(4, 2, 1, 1))), cy + (s < 2 ? -1 : 1) * (r - f - (int)Ceiling(q) - V(4, 2, 1, 1)) - (int)Round(q), q); }
        void Pilaster(Pen w, int x, int wide, int y0, int y1, int o)
        {
            w.Box(x, y0, -o, x + wide, y1, 0, T); int b = V(6, 3, 1, 1), f = V(2, 1, 0, 0); w.Box(x - f, y0, -o - f, x + wide + f, y0 + b, 0, T); w.Box(x - f, y1 - V(12, 6, 2, 1), -o - f, x + wide + f, y1 - V(9, 5, 1, 0), 0, T); w.Box(x - f, y1 - V(4, 2, 1, 1), -o - f, x + wide + f, y1, 0, T); if (Q == 0) { for (int i = 0; i < wide; i += 4) w.Box(x + i, y1 - 9, -o - 1, x + i + 2, y1 - 4, 0, T); for (int i = 3; i < wide - 2; i += 4) w.Box(x + i, y0 + b + 4, -o, x + i + 1, y1 - 16, -o + 1, 0); }
        }
        bool doorIn; int corner, skipFront;
        void Arcade(Pen w, int n, int y, int free, int high, int cnt, int th, bool bell)
        {
            if (Q > 2 && cnt > 1) { cnt = (n & 1) == 0 && free > 5 ? 2 : (n & 1) == 1 && free > 6 ? 3 : 1; if (cnt == 2) { for (int e = 0; e < 2; e++) { int x = n / 2 + (e == 0 ? -2 : 1); w.Box(x, y, 0, x + 1, y + Max(2, high), bell ? th : 1, bell ? (byte)0 : (byte)0); if (!bell) w.Box(x, y, 1, x + 1, y + Max(2, high), 2, G); } return; } }
            int col = V(5, 3, 1, 1), aw = Min(V(24, 12, 5, 2), (free - V(8, 4, 2, 1)) / cnt - col); if (((aw ^ n) & 1) != 0 && (cnt & 1) == 1) aw--; if (aw < 1) return; int pitchX = aw + col; if ((cnt & 1) == 0 && ((pitchX ^ n) & 1) != 0) { if (aw > 1) aw--; pitchX = aw + col; if (((pitchX ^ n) & 1) != 0) pitchX++; } int whole = cnt * pitchX - col, hd = win > 5 ? 2 : 3;
            for (int i = 0; i < cnt; i++) { int cx2 = n + (2 * i - cnt + 1) * pitchX; var o = new Win { r = aw / 2.0, head = hd, back = V(8, 4, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = S, G = G, B = M, M = T, rows = V(12, 6, 0, 0), step = Q == 0 ? new[] { 1, -1 } : new int[0], wedge = Q < 2 ? 9 : 0 }; o.h = Max(1, high - Rise(o.head, o.r, (aw & 1) == 0 ? 0.5 : 0)); if (bell) o.inside = (u, yy) => 0; else if (stained) o.stain = Stain(o.r, 1); Put(w, cx2, y, o, th); }
            for (int i = 1; i < cnt; i++) { int x = (n + (2 * i - cnt) * pitchX - col) / 2; int top = high - Rise(hd, aw / 2.0, (aw & 1) == 0 ? 0.5 : 0); w.Box(x, y, 0, x + col, y + top, th, 0); w.Box(x, y, V(4, 2, 0, 0), x + col, y + top, V(9, 5, 1, 1), T); if (Q < 2) { w.Box(x - 1, y + top - V(5, 3, 0, 0), V(2, 1, 0, 0), x + col + 1, y + top, V(12, 6, 0, 0), T); w.Box(x - 1, y, V(3, 1, 0, 0), x + col + 1, y + V(3, 1, 0, 0), V(10, 6, 0, 0), T); } }
            if (Q < 3) w.Box((n - whole) / 2 - V(4, 2, 1, 0), y - V(3, 2, 1, 0), -V(3, 2, 1, 0), (n + whole) / 2 + V(4, 2, 1, 0), y, V(8, 4, 1, 1), T);
        }
        double tall = 1;
        static readonly string[] Net0 = { "################", "################", "######....######", "#####......#####", "###..........###", "##............##", "##............##", "##............##", "##............##", "###..........###", "#####......#####", "######....######", "################", "################" }, Net1 = { "########", "###..###", "##....##", "#......#", "#......#", "##....##", "###..###", "########" }, Net2 = { "####", "#..#", "#..#", "####" }, Net3 = { "##", "#." };
        void Parapet(Pen w, int n, int y, int o) { Rail(w, -o, n + o, y, -o, -o + V(5, 3, 1, 1), T, Q == 0 ? Net0 : Q == 1 ? Net1 : Q == 2 ? Net2 : Net3); w.Box(-o - V(1, 1, 0, 0), y + V(14, 8, 4, 2), -o - V(1, 1, 0, 0), n + o + V(1, 1, 0, 0), y + V(17, 9, 4, 2), -o + V(6, 4, 1, 1), T); }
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
        void Onion(double cx, double cz, int y, double r, int h, int sides, byte c, byte rib)
        {
            double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; Cap(g, cx, cz, y, h, sides, yy => { double k = (yy + 0.5) / h, q = k < 0.34 ? 0.72 + 0.28 * Sin(k / 0.34 * PI / 2) : k < 0.72 ? 0.5 + 0.5 * Cos((k - 0.34) / 0.38 * PI * 0.72) + 0.0 : 0.182 * Pow((1 - k) / 0.28, 1.2) + 0.0; if (k >= 0.34 && k < 0.72) q = Max(q, 0.182); return Max(least, r * q); }, V(5, 3, 2, 1), c, rib, V(1.4, 0.8, 0.4, 0.3)); Tip(cx, cz, y + h, least, r > V(40, 20, 10, 5) ? 1.5 : 1);
        }
        void BellRoof(double cx, double cz, int y, double r, int sides, bool lantern, byte c)
        {
            double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; int h = (int)(r * 1.5 * tall); double end = lantern ? 0.42 : 0.06; Drum(g, cx, cz, y, y + 1, r * 1.06, 0, sides, c); Cap(g, cx, cz, y, h, sides, yy => { double k = (yy + 0.5) / h, q = k < 0.24 ? 1.06 - 0.16 * Sin(k / 0.24 * PI / 2) : k < 0.7 ? 0.62 + 0.28 * Cos((k - 0.24) / 0.46 * PI / 2) + 0.0 : end + (0.62 - end) * Pow(1 - (k - 0.7) / 0.3, 1.7); return Max(least, r * q); }, V(6, 3, 2, 1), c, c == T ? D : T == c ? D : c, V(1.4, 0.8, 0.4, 0.3)); y += h; if (!lantern) { Tip(cx, cz, y, least); return; }
            double lr = Max(least + V(4, 2, 1, 1), Round(r * 0.36)) + (least < 1 ? 0.5 : 0); if (least < 1) lr = Floor(lr) + 0.5; int lh = (int)(lr * 2.2); Drum(g, cx, cz, y, y + V(4, 2, 1, 1), lr + V(3, 2, 1, 0), 0, sides == 4 ? 8 : sides, T); y += V(4, 2, 1, 1); Drum(g, cx, cz, y, y + lh, lr, V(5, 3, 1, 1), 8, T); if (lr > V(8, 4, 3, 3)) for (int s = 0; s < 8; s++) { double f = 2 * lr * Tan(PI / 8), q = Max(1, Round(f * 0.26)); var o = new Win { r = q, head = 2, back = 1, T = T, inside = (u, yy) => 0 }; o.h = Max(1, lh - V(5, 3, 1, 1) - (int)q - V(4, 2, 1, 1)); PutRound(g, cx, cz, lr, 8, s * PI / 4, y + V(4, 2, 1, 1), o, V(6, 4, 2, 2)); }
            y += lh; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), lr + V(4, 2, 1, 1), 0, 8, T); Onion(cx, cz, y + V(3, 2, 1, 1), lr + V(3, 2, 1, 0), (int)(lr * 3 * tall), 8, c, c);
        }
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
        void Topped(int x0, int z0, int n, int y, int k, bool facing)
        {
            double cx = x0 + n / 2.0, cz = z0 + n / 2.0; int x1 = x0 + n, z1 = z0 + n; void Corners(int r, int shaft, int spire, int inward, byte cap) { for (int i = 0; i < 4; i++) Pinnacle(g, (i & 1) == 0 ? 2 * (x0 + inward) : 2 * (x1 - inward), i < 2 ? 2 * (z0 + inward) : 2 * (z1 - inward), y, r, shaft, spire, T, cap); }
            Band(g, x0, z0, x1, z1, y, T, Q == 0 ? new[] { 5, 6, 6 } : Q == 1 ? new[] { 3, 3 } : new[] { 1 }); g.Box(x0, y, z0, x1, y + V(3, 2, 1, 1), z1, T); y += V(3, 2, 1, 1); bool tiers = look == 0;
            switch (k)
            {
                case 1:
                    {
                        int pr = V(7, 4, 1, 1), inw = pr + V(1, 0, 0, 0), gw = n - 4 * pr - V(4, 2, 0, 0), rise = (int)(gw * 1.3), z = V(2, 1, 0, 0); if (gw < 3) goto case 8; Spire(cx, cz, y, n / 2.0 - V(9, 5, 2, 1), (int)(n * 3.5 * tall), tiers ? 4 : 8, tiers, K, tiers ? (byte)0 : T); Corners(pr, V(26, 13, 6, 3), V(34, 17, 8, 4), inw, K);
                        for (int s = 0; s < 4; s++) { var w = Face(g, x0, z0, x1, z1, s).At((n - gw) / 2, 0, 0); var top = new int[gw]; for (int x = 0; x < gw; x++) top[x] = Max(1, (int)Round(rise * (Min(x, gw - 1 - x) + 1.0) / (gw / 2.0))); Raise(w, top, y, z, z + V(12, 6, 2, 1), S, T, V(5, 3, 1, 1), V(2, 1, 0, 0), false); if (Q < 3 && rise * 0.4 > V(12, 6, 3, 1)) Niche(w.At(0, 0, z), gw, y + V(8, 4, 2, 1), gw * 0.24 / U, (int)(rise * 0.56), D, V(4, 2, 1, 1)); if (Q < 2) { int gap = V(10, 5, 0, 0); for (int x = gap; x < gw / 2 - 2; x += gap) for (int e = 0; e < 2; e++) { int a0 = e == 0 ? x : gw - x - V(3, 2, 0, 0); w.Box(a0, y + top[x], z, a0 + V(3, 2, 0, 0), y + top[x + 2] + V(3, 1, 0, 0), z + V(4, 2, 0, 0), T); } } }
                        break;
                    }
                case 2:
                    {
                        for (int s = 0; s < 4; s++) { var w = Face(g, x0, z0, x1, z1, s); Parapet(w, n, y, V(4, 2, 0, 0)); if (Q < 3 && n > B(5)) Pinnacle(w, n, V(2, 1, 1, 0), y, V(5, 3, 1, 1), V(18, 10, 5, 2), V(22, 11, 6, 3), T, T); } Corners(V(9, 5, 2, 1), V(30, 15, 7, 3), V(44, 22, 11, 5), V(6, 3, 2, 1), T); int hh = (int)(n * 0.3); Cap(g, cx, cz, y, hh, 4, yy => (n / 2.0 - V(6, 3, 2, 1)) * (1 - yy / (double)hh), V(5, 3, 2, 1), R); break;
                    }
                case 3:
                    {
                        double r = n / 2.0 - V(5, 3, 1, 0); int h = (int)(n * 1.45), th = V(12, 6, 3, 1); for (int s = 0; s < 4; s++) Parapet(Face(g, x0, z0, x1, z1, s), n, y, V(3, 1, 0, 0)); Drum(g, cx, cz, y, y + h, r, th, 8, S); double face = 2 * r * Tan(PI / 8); for (int s = 0; s < 8; s++) { var o = Make(0, face * 0.5 / U, h - V(30, 15, 5, 3), Q < 2 ? 2 : 1); o.stain = null; var pic = o.Copy(); o.inside = (u, yy) => pic.kind == 0 && pic.lights == 1 ? 0 : pic.In(u, yy) == 3 ? 3 : 0; if (o.r * 2 > face - 1) o.r = Max(0.5, face / 2 - 1); PutRound(g, cx, cz, r, 8, s * PI / 4, y + V(12, 6, 2, 1), o, th); }
                        for (int i = 0; i < 4; i++) { int a2 = (i & 1) == 0 ? 2 * x0 + V(16, 8, 4, 2) : 2 * x1 - V(16, 8, 4, 2), b2 = i < 2 ? 2 * z0 + V(16, 8, 4, 2) : 2 * z1 - V(16, 8, 4, 2); Pinnacle(g, a2, b2, y, V(8, 4, 2, 1), (int)(h * 0.72), V(48, 24, 11, 5), T, T); if (Q < 2) for (int q = 1; q < 3; q++) { int yy = y + (int)(h * 0.3 * q), l = V(9, 5, 0, 0); int px = a2 / 2, pz = b2 / 2; for (int e = 0; e < l + V(6, 3, 0, 0); e++) { int ax = px + ((i & 1) == 0 ? e : -e - 2), az = pz + (i < 2 ? e : -e - 2); g.Box(ax, yy + e / 2, az, ax + 2, yy + e / 2 + V(5, 3, 0, 0), az + 2, T); } } }
                        Drum(g, cx, cz, y + h - V(6, 3, 1, 1), y + h, r + V(3, 2, 1, 0), V(12, 6, 3, 1), 8, T); int gh = (int)(face * 0.95); if (Q < 3) for (int s = 0; s < 8; s++) Gablet8(cx, cz, r + V(1, 1, 0, 0), s * PI / 4, y + h, face * 0.42, gh, V(5, 3, 1, 1)); Lace(cx, cz, y + h, r - V(4, 2, 1, 0), (int)(n * 2.7 * tall)); break;
                    }
                case 4:
                    {
                        bool alongX = !facing; int up = V(4, 2, 1, 1); Func<int, int> lift = Rows(1.45 * tall, V(4, 2, 1, 1)); int a0 = alongX ? x0 : z0; if (alongX) Roof(g, x0 + th0, z0 - over, x1 - th0, z1 + over, y, true, lift, V(5, 3, 2, 1), R); else Roof(g, x0 - over, z0 + th0, x1 + over, z1 - th0, y, false, lift, V(5, 3, 2, 1), R); int rise = lift(n / 2 - 1 + over) + V(10, 5, 2, 1), steps = Max(3, n / V(24, 12, 6, 3) / 2 + 1); var top = Gable(1, n, rise, steps);
                        for (int s = alongX ? 1 : 0; s < 4; s += 2) { var w = Face(g, x0, z0, x1, z1, s); Raise(w, top, y, 0, th0, S, D, V(4, 2, 1, 1), V(2, 1, 0, 0), true); int step = Max(V(34, 17, 8, 4), n / 5); for (int i = -3; i < 4; i++) { int c2 = n + 2 * i * step, wd = step / 2, b0 = (c2 - wd) / 2, b1 = (c2 + wd) / 2; if (b0 < V(12, 6, 2, 1) || b1 > n - V(12, 6, 2, 1)) continue; int lid = Min(top[b0], top[b1 - 1]) - V(16, 8, 2, 1); if (lid > V(24, 12, 4, 3)) Niche(w, c2, y + V(8, 4, 1, 1), wd / (double)U, lid, Mate == S ? S : Mate, V(4, 2, 1, 1), Q == 0); } } break;
                    }
                case 5: { int o = V(6, 3, 1, 1), h = (int)(n * (look == 5 ? 0.75 : 0.95) * tall), run = V(4, 2, 1, 1); Drum(g, cx, cz, y, y + 1, n / 2.0 + o, 0, 4, K); Cap(g, cx, cz, y, h, 4, yy => Max(Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5, (n / 2.0 + o) * (1 - yy / run * run / (double)h)), V(6, 3, 2, 1), K); Tip(cx, cz, y + h, Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5); break; }
                case 6:
                    {
                        int G0 = (int)(n * 0.72 * tall), o = V(5, 3, 1, 1); double a0 = n / 2.0; for (int x = x0 - o; x < x1 + o; x++) for (int z = z0 - o; z < z1 + o; z++) { double dx = Abs(x + 0.5 - cx), dz = Abs(z + 0.5 - cz), h = 2 * G0 - G0 / a0 * (dx + dz) + V(6, 3, 1, 1), next = G0 / a0; bool body = dx < a0 && dz < a0; int hi = (int)Round(h), lo = (int)Round(h - Max(V(7, 4, 2, 1), next + 1)); if (body && (dx > a0 - th0 || dz > a0 - th0)) { double lid = h - V(6, 3, 1, 1); if (lid > 0) g.Box(x, y, z, x + 1, y + Max(1, lo), z + 1, S); } if (hi > 0 && h > -V(6, 3, 1, 1)) g.Box(x, y + Max(-V(4, 2, 1, 0), lo), z, x + 1, y + hi, z + 1, !body && Min(a0 + o - dx, a0 + o - dz) < 0 ? T : K); }
                        for (int s = 0; s < 4; s++) if (Q < 3) Arcade(Face(g, x0, z0, x1, z1, s), n, y + (int)(G0 * 0.16), n / 2, (int)(G0 * 0.34), 2, th0, true); bool two = Abs(cx - Floor(cx)) < 0.1; Tip(cx, cz, y + Min(2 * G0, (int)Round(2 * G0 - (two ? G0 / a0 : 0) + V(6, 3, 1, 1))), two ? 1 : 0.5); break;
                    }
                case 7:
                    {
                        // a skirt from the square to the neck, then the onion
                        int h0 = (int)(n * 0.3), o = V(6, 3, 1, 1); double r = n * 0.34; Drum(g, cx, cz, y, y + 1, n / 2.0 + o, 0, 4, K); Cap(g, cx, cz, y, h0, 4, yy => Max(r, n / 2.0 + o - (n / 2.0 + o - r) * Sqrt(yy / (double)h0)), V(6, 3, 2, 1), K); int nh = (int)(n * 0.24); Drum(g, cx, cz, y + h0 - V(2, 1, 1, 1), y + h0 + nh, r, V(8, 4, 2, 1), 8, T == K ? S : S); if (Q < 3) for (int s = 0; s < 4; s++) { var ow = new Win { r = Max(1, Round(r * 0.2)), head = 2, back = 1, T = T, B = W, inside = (u, yy) => Q < 2 && yy % V(6, 3, 1, 1) < V(2, 1, 1, 1) ? 2 : 0 }; ow.h = Max(1, nh - V(8, 4, 2, 1) - (int)ow.r); PutRound(g, cx, cz, r, 8, s * PI / 2, y + h0 + V(3, 1, 0, 0), ow, V(9, 5, 2, 2)); } y += h0 + nh; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), r + V(4, 2, 1, 0), 0, 8, T); Onion(cx, cz, y + V(3, 2, 1, 1), n * 0.46, (int)(n * 1.15 * tall), 8, K, K); break;
                    }
                case 8:
                    {
                        double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; int h = (int)(n * 4 * tall), o = V(5, 3, 1, 1), run = V(4, 2, 1, 1), low0 = (int)(n * 0.55); Drum(g, cx, cz, y, y + 1, n / 2.0 + o, 0, 4, K); Cap(g, cx, cz, y, low0, 4, yy => (n / 2.0 + o) - (yy / run * run) * 1.0 * (n * 0.36 + o) / low0 > 0 ? Max(least, (n / 2.0 + o) * (1 - yy / run * run / (double)low0)) : least, V(6, 3, 2, 1), K); Spire(cx, cz, y, n / 2.0 + V(2, 1, 0, 0), h, 8, false, K, K); break;
                    }
                case 9: { BellRoof(cx, cz, y, n / 2.0 + V(5, 3, 1, 1), 4, true, K); break; }
                case 10:
                    {
                        int o = V(5, 3, 1, 1), mw = V(16, 8, 4, 2); for (int s = 0; s < 4; s++) { var w = Face(g, x0 - o, z0 - o, x1 + o, z1 + o, s); w.Box(0, y, 0, n + 2 * o, y + V(10, 5, 2, 1), V(8, 4, 2, 1), S); Merlons(w, 0, n + 2 * o, y + V(10, 5, 2, 1), V(14, 7, 3, 2), mw, V(10, 5, 2, 1), 0, V(8, 4, 2, 1), S, D, V(3, 2, 1, 0), V(1, 1, 0, 0)); } int hh = (int)(n * 0.62 * tall); Cap(g, cx, cz, y, hh, 4, yy => Max(1, (n / 2.0 - V(8, 4, 2, 1)) * (1 - yy / (double)hh)), V(5, 3, 2, 1), K); Tip(cx, cz, y + hh, Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5); break;
                    }
            }
        }
        int th0;
        void Gablet8(double cx, double cz, double r, double an, int y, double half, int rise, int thick)
        {
            double sn = Sin(an), cs = -Cos(an); int k = (int)(r * 1.2) + 3; for (int x = (int)cx - k; x <= cx + k; x++) for (int z = (int)cz - k; z <= cz + k; z++) { double dx = x + 0.5 - cx, dz = z + 0.5 - cz, v = r - dx * sn - dz * cs, u = Abs(dx * cs - dz * sn); if (v < 0 || v >= thick || u > half) continue; int top = (int)(rise * (1 - u / half)); int low2 = Max(0, top - V(7, 4, 2, 1) - (int)(rise / half)); g.Box(x, y, z, x + 1, y + low2, z + 1, S); g.Box(x, y + low2, z, x + 1, y + Max(1, top), z + 1, T); }
        }
        void Domed(double cx, double cz, int y, double r, int sides, double high, int style)
        {
            if (style == 1) { Onion(cx, cz, y, r * 1.12, (int)(r * 2.5 * high), 0, K, K); return; } int h = (int)(r * 1.08 * high); double least = 1, top = style == 0 ? 0.24 : 0.05; Cap(g, cx, cz, y, h, sides, yy => { double k = yy / (double)h; return Max(least, r * Max(top, Sqrt(Max(0, 1 - k * k * (1 - top * top))))); }, V(6, 3, 2, 1), K, sides > 0 ? T : (byte)0, V(1.6, 1, 0.5, 0.4), sides > 0 ? null : (an, yy) => { double w = PI / 4, b = an / w - 0.5; return Q < 3 && Abs(b - Round(b)) * w * r * Sqrt(Max(0.05, 1 - Sq(yy / (double)h))) < V(1.8, 1, 0.6, 0.5) ? T : K; }); y += h - 1; if (style == 2) { Tip(cx, cz, y, 1, 0.8); return; }
            double lr = Max(V(5, 3, 2, 1), Round(r * 0.22)); int lh = (int)(lr * 2.4); Drum(g, cx, cz, y, y + V(4, 2, 1, 1), lr + V(3, 2, 1, 0), 0, 8, T); y += V(4, 2, 1, 1); Drum(g, cx, cz, y, y + lh, lr, V(4, 2, 1, 1), 8, T); if (lr > V(7, 4, 3, 3)) for (int s = 0; s < 8; s++) { var o = new Win { r = Max(1, Round(lr * 0.22)), head = 2, back = 1, T = T, inside = (u, yy) => 0 }; o.h = Max(1, lh - V(5, 3, 1, 1) - (int)o.r); PutRound(g, cx, cz, lr, 8, s * PI / 4, y + V(2, 1, 0, 0), o, V(5, 3, 2, 2)); } y += lh; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), lr + V(3, 2, 1, 1), 0, 8, T); y += V(3, 2, 1, 1); int ch = (int)(lr * 1.9); Cap(g, cx, cz, y, ch, 8, yy => Max(least, (lr + V(2, 1, 0, 0)) * Sqrt(Max(0, 1 - Sq(yy / (double)ch)))), 2, K); Tip(cx, cz, y + ch, 1, r > B(3) ? 1.2 : 0.9);
        }
        void Rib(Pen w, int cx2, int y0, int y1, int o, int r) { for (int x = -r; x < r; x++) for (int z = 0; z < r; z++) if (Sq(x + 0.5) + Sq(z + 0.5) < r * r) w.Box(cx2 / 2 + x, y0, -o - z - 1, cx2 / 2 + x + 1, y1, -o - z, T); w.Box(cx2 / 2 - r - 1, y0, -o - r - 1, cx2 / 2 + r + 1, y0 + V(6, 3, 1, 1), -o, T); w.Box(cx2 / 2 - r - 1, y1 - V(8, 4, 1, 1), -o - r - 1, cx2 / 2 + r + 1, y1, -o, T); }
        // ---- storeyed buildings: openings, courses, columns, dormers, turrets ----
        sealed class Row
        {
            public int head = 2, lights = 1, pic, cols = 2, rows = 2, frame = 1, hood, apron; public double wide = 1.2, high = 2.2, sill = 0.9; public bool key, shut, cross, blind, open;
            public Row With(Action<Row> f) { var r = (Row)MemberwiseClone(); f(r); return r; }
        }
        byte Sash, Shut;
        int[] Outs(string f, string h, string q, string m) => Array.ConvertAll((Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m).ToCharArray(), c => c - '0');
        static int Mid(int n, int k, int i, int more = 0) { if (i > k - 1 - i) return 2 * n - Mid(n, k, k - 1 - i, more); return i == k - 1 - i ? n : (int)Round((2 * i + 1) * (n - more) / (double)k); }
        static int Edge(int n, int k, int i, int more = 0) => 2 * i > k ? n - Edge(n, k, k - i, more) : 2 * i == k ? n / 2 : (int)Round(i * (n - more) / (double)k);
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
        static int GapOf(Win o, double u, int y, int most) { double d = Abs(u); int g = Max(0, (int)Ceiling(d - o.r)); if (y < o.h) return g; for (; g <= most; g++) if (y - o.h < Rise(o.head, o.r, d, g)) return g; return 99; }
        void Course(Plan p, int y, int kind, byte c)
        {
            var o = kind == 0 ? Outs("1232", "12", "1", "1") : kind == 1 ? Outs("112344", "1223", "1", "1") : kind == 2 ? Outs("116788", "144", "2", "1") : kind == 3 ? Outs("345", "23", "1", "1") : Outs("13455", "123", "1", "1"); y -= o.Length; if (kind == 2 && Q < 3) p.Frieze(g, y - V(4, 2, 1, 0), 1, V(5, 3, 1, 0), c, Q == 0 ? new[] { "######......", "######......", "######......", "######......", ".####.......", "..##........" } : Q == 1 ? new[] { "###...", "###...", ".#...." } : new[] { "#." });
            if (kind == 4 && Q < 2) p.Frieze(g, y - V(3, 2, 0, 0), 1, V(3, 1, 0, 0), c, Q == 0 ? new[] { "###..", "###..", "###.." } : new[] { "##.", "##." }); if (kind == 3 && Q < 3) p.Frieze(g, y - V(6, 4, 1, 0), 1, V(3, 2, 1, 0), c, Q == 0 ? win > 5 ? Round0 : Pointed0 : Q == 1 ? win > 5 ? Round1 : Pointed1 : new[] { "#." }); p.Band(g, y, c, o);
        }
        void Rustic(Pen w, int n, int y0, int y1) { if (Q > 1) return; int h = V(10, 5, 0, 0), l = V(24, 12, 0, 0); for (int y = y0, i = 0; y < y1; y += h, i++) { for (int x = 0; x < n; x++) if (w.Get(x, y, 0) == S && w.Get(x, y, -1) == 0) w.Set(x, y, 0, 0); for (int x = n / 2 % l + ((i & 1) == 0 ? 0 : l / 2) - l; x < n; x += l) for (int yy = y; yy < Min(y1, y + h); yy++) if (x >= 0 && w.Get(x, yy, 0) == S && w.Get(x, yy, -1) == 0) w.Set(x, yy, 0, 0); } }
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
        void Balusters(Pen w, int x0, int x1, int y, int z, byte c, bool net = false, int every = 0, bool ends = true)
        {
            if (x1 - x0 < 1) return; int th = V(5, 3, 1, 1), h = RailHigh; var pat = net ? Q == 0 ? Net0 : Q == 1 ? Net1 : Q == 2 ? Net2 : Net3 : Q == 0 ? Bal0 : Q == 1 ? Bal1 : Q == 2 ? Bal2 : Bal3; Rail(w, x0, x1, y, z, z + th, c, pat); w.Box(x0, y + pat.Length, z - V(1, 1, 0, 0), x1, y + h, z + th + V(1, 1, 0, 0), c); if (net && pat.Length > h - 1) w.Box(x0, y + pat.Length - 1, z - V(1, 1, 0, 0), x1, y + h + V(0, 1, 0, 0), z + th + V(1, 1, 0, 0), c);
            int pw = V(8, 4, 1, 1), o = V(1, 1, 0, 0); void Post(int x) { w.Box(x, y, z - o, x + pw, y + h + V(1, 1, 0, 0), z + th + o, c); w.Box(x - o, y + h + V(1, 1, 0, 0), z - 2 * o, x + pw + o, y + h + V(3, 2, 0, 0), z + th + 2 * o, c); } if (ends) { Post(x0); Post(x1 - pw); } if (every > 0) { int m = Max(1, (int)Round((x1 - x0) / (double)every)); for (int i = 1; i < m; i++) Post(Edge(x1 - x0, m, i) + x0 - pw / 2); }
        }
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
        void Triangle(Pen w, int x0, int x1, int y, int z0, int z1, int rise, bool figure)
        {
            int n = x1 - x0, rim = V(6, 3, 1, 1), o = V(3, 2, 0, 0); for (int x = 0; x < n; x++) { int e = Min(x, n - 1 - x), h = Max(1, (int)Round(rise * (e + 1.0) / (n / 2.0))), inner = Max(0, h - rim - (int)Ceiling(rise / (n / 2.0))); w.Box(x0 + x, y, z0 + V(3, 2, 1, 0), x0 + x + 1, y + inner, z1, S); w.Box(x0 + x, y + inner, z0 - o, x0 + x + 1, y + h, z1, T); if (Q < 2 && inner > 0 && e % V(6, 3, 0, 0) < V(3, 2, 0, 0)) w.Box(x0 + x, y + inner - V(3, 1, 0, 0), z0, x0 + x + 1, y + inner, z1, T); }
            if (!figure || Q > 2) return; double r = rise * 0.27; if (r < 1.5) return; int cy = y + (int)(rise * 0.36), cx2 = x0 + x1; for (int x = (int)(cx2 / 2.0 - r * 2.4) - 1; x <= cx2 / 2.0 + r * 2.4; x++) for (int yy = (int)(cy - r) - 1; yy <= cy + r; yy++) { double u = x + 0.5 - cx2 / 2.0, v = yy + 0.5 - cy, d = Sqrt(u * u + v * v); bool shield = d < r * 0.62, wreath = d < r && d > r * 0.72, leaf = Q < 2 && Abs(u) > r && Abs(v + r * 0.3 - (Abs(u) - r) * 0.35) < r * 0.24 * (1.6 - (Abs(u) - r) / r); if (shield || wreath || leaf) w.Box(x, yy, z0 + V(1, 1, 0, 0), x + 1, yy + 1, z0 + V(3, 2, 1, 0) + 1, T); }
        }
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
        void Door(Pen w, int cx2, int y, int wide, int doorH, int head, int style, int th, int frame = 1, bool light = true, bool key = false)
        {
            double r = wide / 2.0; bool even = (wide & 1) == 0; int beam = V(3, 2, 1, 0); var o = new Win { r = r, h = doorH + (light && head > 0 ? beam : 0) + (light && head == 0 ? V(12, 6, 3, 1) : 0), head = head, back = V(6, 3, 1, 1), glass = V(3, 2, 1, 1), T = T, T2 = S, M = T, G = G, B = Sash, key = key && Q < 2, wedge = frame == 4 && Q < 2 ? 11 : 0 };
            o.step = frame == 0 ? new int[0] : frame == 2 ? Q == 0 ? new[] { 5, 5, 3, 1, -1, -2, -2 } : Q == 1 ? new[] { 2, 1, -1, -1 } : Q == 2 ? new[] { 0, -1 } : new[] { 0 } : Q == 0 ? new[] { -1, -1, -2, -2, -1 } : Q == 1 ? new[] { -1, -2 } : Q == 2 ? new[] { -1 } : new[] { 0 }; for (int i = 0; i < 4; i++) o.doorPaint[4 + i] = new[] { W, W2, Mat(g, "Iron"), G }[i]; o.doorPaint[8] = T; var leaf = Leaves(r, doorH, wide > V(20, 10, 5, 2), style, Q); bool hole = open;
            o.inside = (u, yy) => { if (yy < doorH) return hole ? 0 : leaf(u, yy); if (yy < doorH + beam) return 8 + 16; double v = Abs(u); return Q < 2 && (v % V(9, 5, 1, 1) < 0.9 || yy == doorH + beam + V(9, 5, 1, 1)) ? 4 : 1; }; Put(w, cx2, y, o, th);
        }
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
    // ---- helpers shared by the generators of this city, here without their comments: the online catalog takes scripts of up to 256 KB ----
    // ---- drawing ----
    // A pen draws in its own coordinates; At() gives one that is moved, turned and mirrored. The front looks to -z.
    sealed class Pen
    {
        public readonly GeneratedShape S = GeneratedShape.Sparse();
        readonly Dictionary<int, byte> ids = new Dictionary<int, byte>(), same = new Dictionary<int, byte>(); // same: colours drawn as another one
        public readonly int[] Near = { 0 };
        public readonly int[] Least = { int.MinValue };
        readonly int ox, oy, oz, xx = 1, xz, zx, zz = 1;
        public readonly int Q, U;
        public Pen(int scale = 0) { Q = scale; U = 16 >> scale; }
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
        public byte Named(string code, int rgb)
        {
            while (ids.TryGetValue(rgb, out byte old) && (!(S.Materials ??= new Dictionary<byte, string>()).TryGetValue(old, out string was) || was != "game:" + code)) rgb = (rgb & 255) < 255 ? rgb + 1 : rgb - 0x100;
            byte i = C(rgb); (S.Materials ??= new Dictionary<byte, string>())[i] = "game:" + code; return i;
        }
        int WX(int x, int z) => ox + (xx > 0 ? x : xx < 0 ? -x - 1 : xz > 0 ? z : -z - 1);
        int WZ(int x, int z) => oz + (zz > 0 ? z : zz < 0 ? -z - 1 : zx > 0 ? x : -x - 1);
        public void Where(int x, int z, out int wx, out int wz) { wx = WX(x, z); wz = WZ(x, z); }
        public void Set(int x, int y, int z, byte c) { if (oy + y >= Least[0]) S.Set(WX(x, z), oy + y, WZ(x, z), c); }
        public int Level => oy;
        public byte Get(int x, int y, int z) => S.Get(WX(x, z), oy + y, WZ(x, z));
        public void Box(int x0, int y0, int z0, int x1, int y1, int z1, byte c)
        {
            if (oy + y0 < Least[0]) y0 = Least[0] - oy; if (x1 <= x0 || y1 <= y0 || z1 <= z0) return;
            int a = WX(x0, z0), b = WX(x1 - 1, z1 - 1), e = WZ(x0, z0), f = WZ(x1 - 1, z1 - 1);
            S.FillBox(Min(a, b), oy + y0, Min(e, f), Max(a, b) + 1, oy + y1, Max(e, f) + 1, c);
        }
        public void Beam(int x0, int y0, int z0, int x1, int y1, int z1, byte[] wood)
        {
            int dx = x1 - x0, dy = y1 - y0, dz = z1 - z0;
            bool alongX = dx >= dz; if (xx == 0) alongX = !alongX;
            Box(x0, y0, z0, x1, y1, z1, dy >= dx && dy >= dz ? wood[0] : alongX ? wood[1] : wood[2]);
        }
        public byte[] Wood(int rgb) => new[] { C(rgb), C(Tint(rgb, 1.09)), C(Tint(rgb, 0.92)) };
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
    static string[] Some(string ids) => Array.ConvertAll(ids.Split(' '), id => { if (id == "Auto") return "Auto|As the kind has it|Как у вида"; var b = BlockRow(id); return b[0] + "|" + b[3] + "|" + b[4]; });
    static byte Mat(Pen g, string id) { var b = BlockRow(id); return g.Named(b[1], Convert.ToInt32(b[2], 16)); }
    static byte Pick(Pen g, Args a, string menu, string usual) { string s = a.Text(menu); return Mat(g, s == "Auto" ? usual : s); }
    // ---- heads of openings ----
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
    static int Top(int head, int w) => Rise(head, w / 2.0, (w & 1) == 0 ? 0.5 : 0);
    // ---- openings: a window or a door as a picture of itself which can be laid on a straight, a round or a many-sided wall ----
    sealed class Win
    {
        public double r, mull = 2; public int h, head = 2, back = 4, glass = 1, lights = 1, kind, cols = 1, rows, frame, sill, so = 2, sw = 2, wedge;
        public int[] step = { }; public bool all, key; public byte[] tone;
        public byte T, T2, G, B, M, S; public Func<double, int, int> inside; public Func<double, int, byte> stain; double ck = -1, rk;
        public Win Copy() => (Win)MemberwiseClone();
        public int Top => head == 9 ? h + (int)Ceiling(r) : h + Rise(head, r, (int)Round(r * 2) % 2 == 0 ? 0.5 : 0);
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
        public int Ring(double u, int y)
        {
            double d = Abs(u); int n = step.Length; if (head == 9) { double q = Sqrt(d * d + Sq(y + 0.5 - h)) - r; int k = q <= 0 ? 0 : (int)Ceiling(q); return k <= n ? k : 99; }
            int g = Max(0, (int)Ceiling(d - r)); if (y < 0) { g = Max(g, -y); return all && g <= n ? g : 99; }
            if (y < h) return g <= n ? g : 99; for (; g <= n; g++) if (y - h < Rise(head, r, d, g)) return g; return 99;
        }
        bool Edge(double u, int y, int k) => Ring(u + k, y) != 0 || Ring(u - k, y) != 0 || Ring(u, y + k) != 0 || y < k && head != 9 || head == 9 && Ring(u, y - k) != 0;
        static double Deep(double u, double y, double p, double s, double a) => y < s ? p - Abs(u) : p * (1 + a) - Sqrt(Sq(Abs(u) + a * p) + Sq(y - s));
        int Geo(double u, double y, double q, double s, int n, double t, double a)
        {
            if (n < 2) return 1; double v = Abs(u), p = q / 2, e = Deep(v - p, y, p, s, a); if (e >= t) return Geo(v - p, y, p - t * 0.4, s, n / 2, t * 0.7, a); if (e > -t * 0.5) return 3;
            if (ck < 0) { double lo = 0, hi = 3; for (int i = 0; i < 24; i++) { double c = (lo + hi) / 2; if (1 + a - Sqrt(a * a + c * c) > Sqrt(Sq(0.5 + a / 2) + c * c) - 0.5 - a / 2) lo = c; else hi = c; } ck = lo; rk = 1 + a - Sqrt(a * a + lo * lo); }
            double ro = rk * q, d = Sqrt(u * u + Sq(y - s - ck * q)); if (d < ro - t * 0.5) { if (d > ro - t * 1.5) return 3; return Foil(u, y - s - ck * q, ro - t * 1.2, n > 2 ? 6 : 4); } return d < ro + t * 0.6 || q < 15 ? 3 : 1;
        }
        static int Foil(double u, double v, double ro, int n)
        {
            if (ro < 3.2) return 1; double lr = ro * (n == 3 ? 0.52 : n == 4 ? 0.48 : n == 5 ? 0.42 : 0.36), far = ro - lr; if (u * u + v * v < Sq(far * 0.9)) return 1;
            for (int i = 0; i < n; i++) { double w = 2 * PI * i / n; if (Sq(u - far * Sin(w)) + Sq(v - far * Cos(w)) < lr * lr) return 1; } return 3;
        }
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
        public int Look(double u, int y)
        {
            if (sill > 0 && y < 0 && y >= -sill && Abs(u) < r + sw) return 200; int g = Ring(u, y); if (g > 98) return -1; if (g == 0) return In(u, y); if (key && y >= h && Abs(u) < Max(1.2, r * 0.18) + (g > 1 ? 0.6 : 0)) return 300 + g; return 100 + g;
        }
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
        public byte[] doorPaint = new byte[16];
    }
    static void Put(Pen w, int cx2, int y0, Win o, int thick)
    {
        int n = o.step.Length, ext = (int)Ceiling(o.r) + Max(n, o.sill > 0 ? o.sw : 0) + 1, top = o.Top + n + 1, low = Max(o.sill, o.all || o.head == 9 ? n : 0), front = -o.so - 1; foreach (int s in o.step) front = Min(front, s - 1);
        for (int x = (cx2 >> 1) - ext - 1; x <= (cx2 >> 1) + ext + 1; x++)
        {
            double u = x + 0.5 - cx2 / 2.0; for (int y = -low; y < top; y++) { int look = o.Look(u, y); if (look < 0) continue; for (int z = front; z < thick; z++) { int c = o.At(look, u, y, z, thick); if (c != 0) w.Set(x, y0 + y, z, c < 0 ? (byte)0 : (byte)c); } }
        }
    }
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
    static Pen Face(Pen g, int x0, int z0, int x1, int z1, int s) => s == 0 ? g.At(x0, 0, z0) : s == 1 ? g.At(x0, 0, z1, 1) : s == 2 ? g.At(x1, 0, z1, 2) : g.At(x1, 0, z0, 3);
    static int Spread(int n, int len, int w, int i) => n < 2 ? (len - w) / 2 : i <= n - 1 - i ? (int)Round(i * (len - w) / (double)(n - 1)) : len - w - (int)Round((n - 1 - i) * (len - w) / (double)(n - 1));
    static double Hash01(int a, int b, int c = 0) { uint h = (uint)(a * 374761393 + b * 668265263 + c * 2147483 + 1013904223); h = (h ^ h >> 13) * 1274126177; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }

    sealed class Plan
    {
        public readonly int X, Z, W, D; readonly bool[] on; short[] far;
        public Plan(int x0, int z0, int x1, int z1) { X = x0; Z = z0; W = x1 - x0; D = z1 - z0; on = new bool[W * D]; }
        public Plan Rect(int x0, int z0, int x1, int z1, bool cut = false) { for (int z = Max(0, z0 - Z); z < Min(D, z1 - Z); z++) for (int x = Max(0, x0 - X); x < Min(W, x1 - X); x++) on[z * W + x] = !cut; far = null; return this; }
        public Plan Round(double cx, double cz, double r, int sides = 0, bool cut = false)
        {
            for (int z = Max(0, (int)(cz - r * 1.1) - 2 - Z); z < Min(D, cz + r * 1.1 + 2 - Z); z++) for (int x = Max(0, (int)(cx - r * 1.1) - 2 - X); x < Min(W, cx + r * 1.1 + 2 - X); x++) if (Off(x + X + 0.5 - cx, z + Z + 0.5 - cz, sides) <= r) on[z * W + x] = !cut; far = null; return this;
        }
        public bool In(int x, int z) { x -= X; z -= Z; return x >= 0 && z >= 0 && x < W && z < D && on[z * W + x]; }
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
        public Plan Hide(Func<int, int, bool> drop) { Measure(); for (int i = 0; i < far.Length; i++) if (drop(i % W + X, i / W + Z)) far[i] = 9999; return this; }
        public void Fill(Pen g, int y0, int y1, int from, int to, byte c)
        {
            if (y1 <= y0) return; if (far == null) Measure(); for (int z = 0; z < D; z++) for (int x = 0; x < W; x++) { int f = far[z * W + x]; if (f < from || f > to) continue; int e = x + 1; while (e < W && far[z * W + e] >= from && far[z * W + e] <= to) e++; g.Box(X + x, y0, Z + z, X + e, y1, Z + z + 1, c); x = e; }
        }
        public void Band(Pen g, int y, byte c, params int[] outs) { for (int i = 0; i < outs.Length; i++) { int e = i + 1; while (e < outs.Length && outs[e] == outs[i]) e++; if (outs[i] > 0) Fill(g, y + i, y + e, 0, outs[i], c); i = e - 1; } }
        public void Frieze(Pen g, int y, int from, int to, byte c, params string[] rows)
        {
            if (far == null) Measure(); int n = rows[0].Length; for (int z = 0; z < D; z++) for (int x = 0; x < W; x++)
                {
                    int f = far[z * W + x]; if (f < from || f > to) continue; int wx = x + X, wz = z + Z; bool side = false, front = false; for (int k = 1; k <= to; k++) { side |= In(wx - k, wz) || In(wx + k, wz); front |= In(wx, wz - k) || In(wx, wz + k); }
                    int s = ((side && !front ? wz : wx) % n + n) % n; for (int r = 0; r < rows.Length; r++) if (rows[r][s] != ' ' && rows[r][s] != '.' || !side && !front) g.Set(wx, y + rows.Length - 1 - r, wz, c);
                }
        }
        public void Hip(Pen g, int y, int over, Func<int, int> lift, int thick, byte c)
        {
            if (far == null) Measure(); for (int z = 0; z < D; z++) for (int x = 0; x < W; x++) { int f = far[z * W + x], e = over - f; if (e < 0) continue; int t = lift(e), b = e > 0 ? Min(t - thick, lift(e - 1) - 1) : t - thick; g.Box(X + x, y + b, Z + z, X + x + 1, y + t, Z + z + 1, c); }
        }
    }
    static double Off(double dx, double dz, int sides) { double a = Abs(dx), b = Abs(dz); return sides == 0 ? Sqrt(a * a + b * b) : sides == 4 ? Max(a, b) : Max(Max(a, b), (a + b) * 0.70710678); }

    static void Shell(Pen g, int x0, int z0, int x1, int z1, int y0, int y1, int t, byte c) { g.Box(x0, y0, z0, x1, y1, z0 + t, c); g.Box(x0, y0, z1 - t, x1, y1, z1, c); g.Box(x0, y0, z0 + t, x0 + t, y1, z1 - t, c); g.Box(x1 - t, y0, z0 + t, x1, y1, z1 - t, c); }
    static void Band(Pen g, int x0, int z0, int x1, int z1, int y, byte c, params int[] outs)
    {
        for (int i = 0; i < outs.Length; i++) { int o = outs[i], e = i + 1; while (e < outs.Length && outs[e] == o) e++; if (o > 0) { g.Box(x0 - o, y + i, z0 - o, x1 + o, y + e, z0, c); g.Box(x0 - o, y + i, z1, x1 + o, y + e, z1 + o, c); g.Box(x0 - o, y + i, z0, x0, y + e, z1, c); g.Box(x1, y + i, z0, x1 + o, y + e, z1, c); } i = e - 1; }
    }
    static void Rail(Pen w, int x0, int x1, int y, int z0, int z1, byte c, params string[] rows)
    {
        int n = rows[0].Length, len = x1 - x0, rest = len - len / n * n, a = x0 + rest / 2, b = x1 - (rest - rest / 2); for (int r = 0; r < rows.Length; r++) { int yy = y + rows.Length - 1 - r; for (int x = x0; x < x1; x++) { char h = x < a || x >= b ? '#' : rows[r][(x - a) % n]; if (h != '.' && h != ' ') w.Box(x, yy, z0, x + 1, yy + 1, z1, c); } }
    }
    static void Merlons(Pen w, int x0, int x1, int y, int high, int mw, int gap, int z0, int z1, byte c, byte cap = 0, int capHigh = 1, int o = 1)
    {
        int len = x1 - x0, n = Max(2, (len + gap) / (mw + gap)); for (int i = 0; i < n; i++) { int x = x0 + Spread(n, len, mw, i); w.Box(x, y, z0, x + mw, y + high, z1, c); if (cap > 0) w.Box(x - (i > 0 ? o : 0), y + high, z0 - o, x + mw + (i < n - 1 ? o : 0), y + high + capHigh, z1 + o, cap); }
    }
    static void Buttress(Pen w, int x0, int x1, int y0, byte c, byte cap, int steep, int over, int slab, params (int y, int far)[] stage)
    {
        int y = y0; for (int i = 0; i < stage.Length; i++)
        {
            int f = stage[i].far, next = i + 1 < stage.Length ? stage[i + 1].far : 0, top = stage[i].y; w.Box(x0, y, -f, x1, top, 0, c);
            for (int k = 0; k <= f - next; k++) { int up = top + k * steep; if (k < f - next) w.Box(x0, top, -(f - k), x1, up + steep, 0, c); w.Box(x0 - over, up, -(f - k) - over, x1 + over, up + (k < f - next ? steep : 0) + slab, -(f - k) + (k < f - next ? 1 : 0), cap); }
            y = top;
        }
    }
    static void Pinnacle(Pen g, int cx2, int cz2, int y, int r, int shaft, int spire, byte c, byte cap)
    {
        double cx = cx2 / 2.0, cz = cz2 / 2.0; void Sq4(double h, int a, int b, byte q) { g.Box((int)Round(cx - h), a, (int)Round(cz - h), (int)Round(cx + h), b, (int)Round(cz + h), q); }
        Sq4(r, y, y + shaft, c); y += shaft; if (r > 2) { Sq4(r + 1, y, y + 1, c); for (int i = 0; i < r; i++) { g.Box((int)Round(cx - r + i), y + 1 + i, (int)Round(cz - r) - 1, (int)Round(cx + r - i), y + 2 + i, (int)Round(cz + r) + 1, c); g.Box((int)Round(cx - r) - 1, y + 1 + i, (int)Round(cz - r + i), (int)Round(cx + r) + 1, y + 2 + i, (int)Round(cz + r - i), c); } y += 1; }
        for (int i = 0; i < spire; i++) { double h = Max(0.5, r * (1 - i / (double)spire)); if ((cx2 & 1) == 0) h = Max(1, Round(h)); else h = Max(0.5, Round(h - 0.5) + 0.5); Sq4(h, y + i, y + i + 1, cap); if (r > 2 && i % 4 == 3 && h < r - 0.5 && i < spire - 2) Sq4(h + 1, y + i, y + i + 1, cap); }
        if (r > 2) { double b = (cx2 & 1) == 0 ? 2 : 1.5; Sq4(b, y + spire, y + spire + 1, cap); if (r > 2) { Sq4(b - 1, y + spire + 1, y + spire + 3, cap); } }
    }
    static Func<int, int> Rows(double pitch, int run) => e => (int)Round(pitch * run * (e / run + 1));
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
    static void Drum(Pen g, double cx, double cz, int y0, int y1, double r, double thick, int sides, byte c)
    {
        int k = (int)Ceiling(r * 1.09) + 1; for (int x = (int)Floor(cx) - k; x <= cx + k; x++) for (int z = (int)Floor(cz) - k; z <= cz + k; z++) { double d = Off(x + 0.5 - cx, z + 0.5 - cz, sides); if (d <= r && (thick <= 0 || d > r - thick)) g.Box(x, y0, z, x + 1, y1, z + 1, c); }
    }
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
    static void Steps(Pen w, int cx2, int wide, int n, int rise, int run, int side, int landing, byte c) { for (int i = 0; i < n; i++) { int k = n - 1 - i, a = (cx2 - wide) / 2 - k * side, b = (cx2 + wide) / 2 + k * side; w.Box(a, i * rise, -landing - k * run, b, (i + 1) * rise, 0, c); } }
    // ---- gables ----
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
