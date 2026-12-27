using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class FactoryGenerator : IShapeGenerator
{
    public string Name => "Factory";
    public string DisplayName => Lang.L("Factory", "Фабрика");
    public string Description => Lang.L(
        "Brick factories of the nineteenth and early twentieth century of sixteen kinds: works with an office and a boiler house, a weaving shed with a saw-tooth roof, a cotton mill, a warehouse with hoists, a brewery, a power station, a foundry, an engine shed, a water tower, a pottery with bottle ovens, a pithead, a gasholder, a watermill, a car works with skylights, a power house with striped chimneys. Chimneys, towers, roofs, windows, cornices, plinths and the sign can be changed. Materials are real blocks of the game.",
        "Кирпичные фабрики XIX и начала XX века, шестнадцать видов: завод с конторой и котельной, ткацкий цех с пилообразной крышей, прядильня, склад с лебёдками, пивоварня, электростанция, литейный цех, паровозное депо, водонапорная башня, гончарная фабрика с бутылочными печами, шахта с копром, газгольдер, водяная мельница, автозавод с фонарями на крыше, энергоцентраль с полосатыми трубами. Меняются трубы, башни, крыши, окна, карнизы, цоколи и надпись. Материалы — настоящие блоки игры.");

    static readonly string[] Kinds = {
        "Works|Works: office, hall, boiler house|Завод: контора, цех, котельная", "Boiler|Boiler house with a row of chimneys|Котельная с рядом труб", "Weaving|Weaving shed, saw-tooth roof|Ткацкий цех, пилообразная крыша", "Mill|Cotton mill with a stair tower|Прядильня с лестничной башней", "Warehouse|Warehouse with hoists|Склад с лебёдками", "Brewery|Brewery with a malt kiln|Пивоварня с солодовней", "Power|Power station|Электростанция",
        "Foundry|Foundry with a crane|Литейный цех с краном", "Depot|Engine shed|Паровозное депо", "WaterTower|Water tower|Водонапорная башня", "Pottery|Pottery with bottle ovens|Гончарная с бутылочными печами", "Pithead|Pithead with winding wheels|Шахта с копром", "Gasholder|Gasholder house|Газгольдер", "Watermill|Watermill|Водяная мельница", "Motor|Motor works with lanterns on the roof|Автозавод с фонарями на крыше", "Kraft|Power house with striped chimneys|Энергоцентраль с полосатыми трубами" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    static readonly string[] Roofs = { "Auto|As the kind has it|Как у вида", "Flat|Flat behind a parapet|Плоская за парапетом", "Gable|Gables at the ends|Щипцы по торцам", "Front|Gable to the front|Щипец на фасад", "Hip|Hipped|Вальмовая", "Saw|Saw-tooth, seen from the front|Пилообразная, зубцы на фасаде", "SawSide|Saw-tooth, seen from the side|Пилообразная, зубцы сбоку", "Monitor|With a raised lantern along the ridge|С фонарём вдоль конька", "Barrel|Round vault|Полукруглый свод" };
    static readonly string[] Gables = { "Auto|As the kind has it|Как у вида", "Straight|Straight, coped|Прямые", "Stepped|Stepped|Ступенчатые", "Neck|Neck|С шеей", "Bell|Bell-shaped|Колоколом", "Curved|Curved, round top|Фигурные", "Volutes|With volutes and a pediment|С волютами и фронтоном", "Rounds|Steps with round tops|Ступени с полукружиями" };
    static readonly string[] Counts = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "One|One|Одна", "Two|Two|Две", "Three|Three|Три", "Four|Four|Четыре", "Five|Five|Пять" };
    static readonly string[] Stacks = { "Auto|As the kind has it|Как у вида", "Tiers|Square, in three tiers|Квадратная в три яруса", "Round|Round with a crown|Круглая с венцом", "Octagon|Eight-sided|Восьмигранная", "Square|Square, slender|Квадратная стройная", "Iron|Iron pipe with a hat|Железная с колпаком", "Striped|Round, striped|Круглая полосатая" };
    static readonly string[] Towers = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Left|On the left|Слева", "Right|On the right|Справа", "Behind|Behind the building|За зданием" };
    static readonly string[] Tops = { "Auto|As the kind has it|Как у вида", "Parapet|Parapet with corner posts|Парапет с угловыми столбами", "Pyramid|Pyramid|Шатёр", "Tank|Iron water tank|Железный водяной бак", "Battle|Battlements|Зубцы", "Bell|Bell roof with a lantern|Колокол с фонариком", "Helm|Rhenish helm|Рейнский шлем", "Saddle|Saddle roof with stepped gables|Двускатная крыша со ступенчатыми щипцами", "Cowl|Malt kiln with a cowl|Солодовня с вытяжным колпаком" };
    static readonly string[] Windows = { "Auto|As the kind has it|Как у вида", "Segment|Low-arched|Лучковые", "Round|Round-headed|Полукруглые", "Straight|Straight|Прямые", "Pairs|Round-headed pairs|Парные полукруглые", "Fan|Straight with a fan of stones|Прямые с веером из камня", "Great|Great arches through all storeys|Огромные арки на всю высоту", "Small|Small, high up|Маленькие под потолком" };
    static readonly string[] Piers0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Strips|Flat strips|Плоские лопатки", "Pilasters|Pilasters|Пилястры", "Buttresses|Buttresses|Контрфорсы", "Blocks|Strips of blocks|Рустованные лопатки" };
    static readonly string[] Cornices = { "Auto|As the kind has it|Как у вида", "Plain|Plain band|Простой пояс", "Teeth|Teeth of brick|Зубчики", "Arches|Row of little arches|Арочный поясок", "Blocks|On great blocks|На крупных кронштейнах" };
    static readonly string[] Plinths = { "Auto|As the kind has it|Как у вида", "Low|One block|Один блок", "High|Two blocks|Два блока", "Arcade|Three blocks with blind arches|Три блока с глухими арками" };
    static readonly string[] YesNo = { "Auto|As the kind has it|Как у вида", "Yes|Yes|Да", "No|No|Нет" };
    static readonly string[] Doors = { "Closed|Doors closed|Двери закрыты", "Open|Open doorway|Открытый проём" };
    static readonly string[] Insides = { "Machines|Floors, columns, machines|Перекрытия, колонны, машины", "Floors|Floors, columns, steps|Перекрытия, колонны, лестница", "Empty|Only walls and roof|Только стены и крыша" };
    const string Stones = "Auto Claystone ClayBricks Sandstone SandBricks Limestone LimeBricks Chalk ChalkBricks Granite GraniteBricks GraniteCobble GraniteAged Andesite AndesiteBricks AndesiteCobble Basalt BasaltBricks Shale ShaleBricks Slate Conglomerate Phyllite PhylliteBricks Bauxite BauxiteBricks Travertine RedBrick OrangeBrick TanBrick BrownBrick CreamBrick BlackBrick Clinker Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubAsh Oak Larch Pine Walnut Aged";
    const string Covers = "Auto TileGray TileRed TileOrange TileBrown TileBlack TileCream TileTan TileCopper Slate Lead OldCopper Copper Iron Riveted Aged Oak Larch";
    const string Metals = "Auto Iron Steel Riveted Lead Copper OldCopper Bronze BlackBronze";
    const string Glasses = "Glass Quartz GreenGlass BlueGlass YellowGlass BrownGlass SmokyGlass VintageGlass";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Menu("scale", "Scale", "Масштаб", Scales, 2), Slider("bays", "Bays of the main building (0: as the kind)", "Осей у главного здания (0 — как у вида)", 0, 0, 16), Slider("storeys", "Storeys (0: as the kind)", "Этажей (0 — как у вида)", 0, 0, 7), Slider("deep", "Depth, blocks (0: as the kind)", "Глубина, блоков (0 — как у вида)", 0, 0, 30), Slider("high", "Height of the storeys, %", "Высота этажей, %", 100, 70, 150),
        Menu("roof", "Roof", "Крыша", Roofs), Menu("gable", "Shape of the gables", "Форма щипцов", Gables), Menu("count", "Chimneys", "Труб", Counts), Menu("stack", "Kind of the chimneys", "Вид труб", Stacks), Slider("smoke", "Height of the chimneys, %", "Высота труб, %", 100, 50, 180), Menu("tower", "Tower", "Башня", Towers), Menu("top", "Top of the tower", "Верх башни", Tops), Slider("rise", "Height of the tower, %", "Высота башни, %", 100, 60, 160),
        Menu("windows", "Windows", "Окна", Windows), Menu("piers", "Between the windows", "Между окнами", Piers0), Menu("cornice", "Cornice", "Карниз", Cornices), Menu("plinth", "Plinth", "Цоколь", Plinths), Menu("dock", "Loading platform with a roof", "Погрузочная платформа с навесом", YesNo), Menu("hoist", "Hoist", "Лебёдка", YesNo),
        new ShapeParameter { Id = "text", Label = Lang.L("Sign on the front", "Надпись на фасаде"), Type = ParameterType.TextInput, Placeholder = Lang.L("name or year", "название или год"), Default = "1894" }, Menu("door", "Doors", "Двери", Doors), Menu("inside", "Inside", "Внутри", Insides),
        Menu("wall", "Walls", "Стены", Some(Stones)), Menu("trim", "Trim: windows, cornices", "Отделка: окна, карнизы", Some(Stones)), Menu("dark", "Second trim", "Вторая отделка", Some(Stones)), Menu("foot", "Plinth stone", "Камень цоколя", Some(Stones)), Menu("cover", "Roof", "Кровля", Some(Covers)), Menu("metal", "Iron parts", "Железные части", Some(Metals)), Menu("glass", "Glass", "Стекло", Some(Glasses)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new Works(a, a.On("mirror") ? pen.Mirror() : pen).Build();
        pen.S.BlockAligned = a["scale"] == 0; GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }

    // ---- the works: buildings side by side; x along the front, z into the depth, y from the ground ----
    sealed class Works
    {
        readonly Args a; Pen g; readonly Pen home; readonly int Q, U, H, kind; int look = 6, sign = 4, win = 6; byte S, T, D, F, R, R2, K, K2, G, M, W, W2, P, B0;
        int t, fl, hn, yp, over, bw, props = 1, roof, gk, count, stack, towerAt, topKind, winKind, pier, corn, foot; bool stained, dock, hoist; double pitch; Func<int, int> rows; string text;
        int V(int f, int h, int q, int m) => g.V(f, h, q, m);
        int B(double b) => (int)Round(b * U);
        int Or(string id, int usual) => a[id] > 0 ? a[id] : usual;
        public Works(Args a, Pen p) { this.a = a; g = home = p; Q = p.Q; U = p.U; H = U / 2; kind = a["kind"]; }
        /// <summary>One building: its place, size, storeys, bays and what its sides look like.</summary>
        sealed class Body { public int x, z, L, Z, n, ks, fl, yp, hn, roof, gk, pier, corn, foot, teeth; public int[] ys; public double slope = 0.6; public Func<int, int, int, Row> row; public Func<int, int> rows; public bool low, bare, sign = true; public string say; public int[] gate; }
        static readonly string[] Usual = {   // bays, width of a bay (tenths of a block), depth, storeys, roof, slope %, gables, chimneys, their kind, tower, its top, windows, piers, cornice, plinth, dock, hoist
            "5 28 8 4,4 1 60 1 4 1 2 1 5 2 1 3 2 2", "3 37 16 10 3 120 1 5 1 1 2 6 2 1 3 2 2", "9 27 14 5 5 50 1 1 2 1 1 1 1 2 1 2 2", "11 21 9 5,4,4,4 1 40 1 1 2 2 3 1 1 2 1 1 2", "3 40 12 4,4,3,3 3 120 2 1 4 1 2 1 1 2 1 1 1", "5 22 9 6,4 4 80 1 1 2 3 4 2 2 3 1 2 2", "5 38 11 11 7 50 5 2 2 1 5 6 2 3 1 2 2",
            "5 40 12 7 7 50 1 1 1 1 1 1 3 2 1 2 2", "3 50 16 7 3 60 5 0 5 1 1 2 2 2 1 2 2", "8 20 8 14 1 60 1 0 2 1 2 2 1 3 1 2 2", "5 27 5 4,3 2 100 1 3 2 1 1 1 1 2 1 2 1", "5 28 9 7 2 60 1 1 2 1 2 2 1 3 1 2 2", "12 20 16 7,5 8 40 1 0 2 1 1 2 2 3 1 2 2", "3 30 8 4,3,3 2 130 1 1 4 1 2 1 0 1 1 2 1", "9 40 20 5,5 1 60 1 3 5 1 2 1 2 2 1 2 2", "7 32 11 4,5 2 60 1 3 6 1 2 2 2 3 1 2 2" };
        static readonly string[] Blocks0 = {   // walls, trim, second trim, plinth, roof
            "RedBrick Limestone OrangeBrick Granite TileGray", "BrownBrick Limestone RedBrick Granite TileGray", "RedBrick CreamBrick BrownBrick Granite TileGray", "RedBrick Sandstone BrownBrick Andesite Slate", "BrownBrick Sandstone RedBrick GraniteCobble TileRed", "TanBrick RedBrick BrownBrick Limestone TileRed", "RedBrick Limestone CreamBrick Granite OldCopper",
            "BrownBrick OrangeBrick BlackBrick AndesiteCobble TileGray", "OrangeBrick CreamBrick BrownBrick Granite TileGray", "RedBrick CreamBrick BrownBrick Granite Slate", "OrangeBrick BrownBrick TanBrick GraniteCobble TileRed", "RedBrick TanBrick BlackBrick Andesite TileGray", "RedBrick Limestone CreamBrick Granite OldCopper", "GraniteCobble Limestone Oak GraniteCobble TileOrange", "RedBrick Limestone BrownBrick Granite TileGray", "RedBrick Limestone OrangeBrick Granite TileGray" };
        void Setup()
        {
            var u = Usual[kind].Split(' '); int N(int i) => int.Parse(u[i]); var b = Blocks0[kind].Split(' '); S = Pick(g, a, "wall", b[0]); T = Pick(g, a, "trim", b[1]); D = Pick(g, a, "dark", b[2]); F = Pick(g, a, "foot", b[3]); R = Pick(g, a, "cover", b[4]); K = K2 = R2 = R;
            G = Mat(g, a.Text("glass")); M = Mat(g, "Lead"); W = Mat(g, "Oak"); W2 = Mat(g, "Walnut"); P = Mat(g, "GraniteBricks"); B0 = Pick(g, a, "metal", "Iron"); Sash = Mat(g, kind == 3 || kind == 6 || kind == 12 ? "Iron" : "Birch"); Back = D; Shut = W2; Mate = D; dialFace = Mat(g, "Plaster"); dialMark = Mat(g, "Iron"); tall = a["rise"] / 100.0;
            t = V(16, 8, 3, 2); over = V(6, 3, 1, 1); bw = V(16, 8, 4, 2); th0 = V(12, 6, 3, 2); roof = Or("roof", N(4)) - 1; pitch = N(5) / 100.0; gk = Or("gable", N(6)) - 1; count = a["count"] > 0 ? a["count"] - 1 : N(7); stack = Or("stack", N(8)); towerAt = Or("tower", N(9)) - 1; topKind = Or("top", N(10)); winKind = Or("windows", N(11)); pier = Or("piers", N(12) + 0); corn = Or("cornice", N(13)); foot = Or("plinth", N(14)); dock = Or("dock", N(15)) == 1; hoist = Or("hoist", N(16)) == 1; text = a.Text("text"); open = a["door"] == 1;
        }
        int Bays => a["bays"] > 0 ? a["bays"] : int.Parse(Usual[kind].Split(' ')[0]);
        double BayWide => int.Parse(Usual[kind].Split(' ')[1]) / 10.0;
        int Deep(int least = 5) => Max(least, a["deep"] > 0 ? a["deep"] : int.Parse(Usual[kind].Split(' ')[2]));
        double[] Storeys(int most = 9) { var f = Array.ConvertAll(Usual[kind].Split(' ')[3].Split(','), double.Parse); int n = Min(most, a["storeys"] > 0 ? a["storeys"] : f.Length); var r = new double[n]; for (int i = 0; i < n; i++) r[i] = f[Min(i, f.Length - 1)]; return r; }
        /// <summary>A building of n bays, each wide blocks wide.</summary>
        Body Make(int x, int z, int n, double wide, int deep, double[] st, int roof, int foot = 1, bool low = false)
        {
            double hi = a["high"] / 100.0; var b = new Body { x = x, z = z, n = n, L = B(Round(n * wide)), Z = B(deep), roof = roof, gk = gk, pier = pier, corn = corn, foot = foot, low = low, slope = pitch }; b.ks = Max(1, (int)Round(deep / Max(2, wide))); b.fl = low ? V(2, 1, 1, 1) : V(16, 8, 4, 2) * foot; b.yp = low ? V(22, 11, 5, 3) : b.fl + V(6, 3, 1, 1); b.ys = new int[st.Length + 1]; b.ys[0] = low ? 0 : b.fl; for (int i = 0; i < st.Length; i++) b.ys[i + 1] = b.ys[i] + B(Q == 0 ? Max(3, Round(st[i] * hi)) : Max(3, Round(st[i] * hi * 2) / 2)); b.ys[0] = b.fl; b.hn = b.ys[st.Length]; b.row = (s, i, k) => Usual1(b, s, i); bodies.Add(b); return b;
        }
        readonly List<Body> bodies = new List<Body>();
        /// <summary>The pen and the heights of a building become those everything is drawn with.</summary>
        void Use(Body b) { g = home.At(b.x, 0, b.z); fl = b.fl; yp = b.yp; hn = b.hn; if (b.rows != null) rows = b.rows; }
        Plan Outline(Body b) { int m = B(3); return new Plan(-m, -m, b.L + m, b.Z + m).Rect(0, 0, b.L, b.Z); }
        Row Usual1(Body b, int s, int i)
        {
            double h = (b.ys[i + 1] - (b.low && i == 0 ? 0 : b.ys[i])) / (double)U, bay = (s % 2 == 0 ? b.L / (double)b.n : b.Z / (double)b.ks) / U; bool last = i == b.ys.Length - 2; double lift = b.low && i == 0 ? 1.4 : 0.9; switch (winKind)
            {
                case 2: return new Row { head = 2, wide = Min(1.4, bay * 0.55), high = h - 1 - lift, sill = lift, frame = 4, rows = 3, key = true };
                case 3: return new Row { head = 0, wide = Min(1.4, bay * 0.55), high = h - 1.1 - lift, sill = lift, frame = 1, rows = 3, hood = 1 };
                case 4: return new Row { head = 2, lights = 2, pic = 1, wide = Min(1.9, bay * 0.66), high = h - 1 - lift, sill = lift, frame = 1, rows = 2 };
                case 5: return new Row { head = 0, wide = Min(1.2, bay * 0.5), high = h - 1.7 - lift, sill = lift, frame = 0, rows = 3, hood = 8 };
                case 7: return new Row { head = 0, wide = Min(1.4, bay * 0.5), high = 0.9, sill = Max(1.2, h - 2.2), frame = 1, rows = 1, cols = 4 };
                default: return new Row { head = 1, wide = Min(1.4, bay * 0.56), high = h - 1.2 - lift, sill = lift, frame = 4, rows = 3, cols = 2 };
            }
        }
        // ---- walls ----
        void Raise0()
        {
            foreach (var b in bodies)
            {
                Use(b); var p = Outline(b); int o = V(4, 2, 1, 0); p.Fill(g, 0, yp, -(t - 1), o, F); p.Band(g, yp, T, Outs("321", "21", "1", "0")); g.Box(t, 0, t, b.L - t, fl - V(4, 2, 1, 1), b.Z - t, 0); g.Box(t, Max(0, fl - V(4, 2, 1, 1)), t, b.L - t, fl, b.Z - t, P); p.Fill(g, yp, hn, -(t - 1), 0, S); g.Box(t, fl, t, b.L - t, hn, b.Z - t, 0);
                if (b.foot == 3 && !b.low) for (int s = 0; s < 4; s++) { var w = Face(g, 0, 0, b.L, b.Z, s).At(0, 0, -o); int len = s % 2 == 0 ? b.L : b.Z, one = V(26, 13, 6, 3), m = Max(1, (len - V(16, 8, 4, 2)) / one); if ((m & 1) != (len / U & 1) && m > 1) m--; int wn = V(12, 6, 3, 1); for (int i = 0; i < m; i++) { int c = len + (2 * i - m + 1) * one, n0 = wn; if (((n0 ^ c) & 1) == 1) n0++; var q = new Win { r = n0 / 2.0, head = Q > 2 ? 0 : 3, back = V(4, 2, 1, 1), inside = (u, y) => 0, T = F, T2 = F, M = F, step = Q == 0 ? new[] { 2 } : new int[0] }; q.h = Max(1, fl - V(16, 8, 4, 2) - Rise(q.head, q.r, 0)); Put(w, c, V(7, 4, 1, 1), q, V(4, 2, 1, 1)); } }
            }
        }
        // ---- openings, piers, cornices ----
        bool Shut0(Pen w, int cx2, int half, int y0, int y1) { for (int i = 0; i < 9; i++) { int x = cx2 / 2 + (i % 3 - 1) * half, y = y0 + (i / 3) * (y1 - y0) / 2; if (w.Get(x, y, -1) != 0 || w.Get(x, y, 0) == 0) return true; } return false; }
        void Faces()
        {
            foreach (var b in bodies)
            {
                Use(b); var p = Outline(b); int ns = b.ys.Length - 1; for (int s = 0; s < 4; s++)
                {
                    var w = Face(g, 0, 0, b.L, b.Z, s); int len = s % 2 == 0 ? b.L : b.Z, k = s % 2 == 0 ? b.n : b.ks; bool saw = b.roof == 4 && s % 2 == 0 || b.roof == 5 && s % 2 == 1; int bandLow = b.bare ? 0 : V(10, 6, 2, 1) + (b.corn > 1 && Q < 3 ? V(7, 4, 1, 0) : 0), to = hn - bandLow; if (winKind == 6 && !b.bare) { for (int j = 0; j < k; j++) { var r = b.row(s, 0, j); if (r != null) Great(w, Mid(len, k, j), b.low ? V(28, 14, 6, 4) : fl + B(0.9), Edge(len, k, j + 1) - Edge(len, k, j), to - V(8, 4, 1, 1)); } }
                    else for (int i = 0; i < ns; i++) for (int j = 0; j < k; j++)
                            {
                                var r = b.row(s, i, j); if (r == null) continue; int c = Mid(len, k, j), gap = Edge(len, k, j + 1) - Edge(len, k, j), y = (b.low && i == 0 ? 0 : b.ys[i]) + Max(1, B(r.sill)); if (i == 0) y = Max(y, yp + V(12, 6, 2, 1)); int top = Min(y + B(r.high), i == ns - 1 ? to - V(4, 2, 0, 0) : b.ys[i + 1] - V(8, 4, 1, 1)); if (top - y < V(8, 4, 2, 1) || Shut0(w, c, (int)(r.wide * U * 0.42), y, top - 1)) continue; Window(w, c, y, gap, r.With(q => q.high = (top - y) / (double)U), t, (j & 1) == 1);
                            }
                    if (b.pier > 1) { int kd = b.pier == 2 ? 1 : b.pier == 3 ? 2 : b.pier == 4 ? 5 : 6; for (int e = 0; e <= k; e++) { int x = Edge(len, k, e); if (Shut0(w, 2 * x + (e == 0 ? 4 : e == k ? -4 : 0), 0, (yp + to) / 2, to - 2)) continue; Pier(w, len, x, yp, to, kd); if (kd == 1 && Q < 2) { } } }
                }
                for (int i = 1; i < ns; i++) if (winKind != 6) Course(p, b.ys[i], b.pier == 2 || b.pier == 3 ? 0 : 0, T); if (!b.bare) Course(p, hn, b.corn == 1 ? 0 : b.corn == 2 ? 4 : b.corn == 3 ? 3 : 2, T);
            }
        }
        /// <summary>A tall arched window with a grid of thin bars.</summary>
        void Great(Pen w, int cx2, int y, int gap, int top, int head = 2, bool force = false)
        {
            int n = Max(1, Min((int)(gap * 0.64), gap - V(20, 10, 4, 2))); if (((n ^ cx2) & 1) == 1) n--; if (n < 1) return; double r = n / 2.0, ev = (n & 1) == 0 ? 0.5 : 0; int high = top - y - V(8, 4, 1, 1), up = Rise(head, r, ev); if (up > high * 0.6) { head = 1; up = Rise(1, r, ev); } if (high < V(16, 8, 4, 2) || !force && Shut0(w, cx2, n / 2 - 1, y, y + high - 1)) return;
            var o = new Win { r = r, head = head, h = Max(1, high - up), back = V(7, 4, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = D, S = T, M = Sash, B = Sash, G = G, kind = head == 2 && n > V(24, 14, 9, 9) ? 5 : 0, frame = V(2, 1, 0, 0), cols = Q > 2 ? 1 : Max(2, n / V(10, 6, 4, 4)), rows = V(12, 7, 4, 3), sill = V(5, 3, 1, 1), so = V(4, 2, 1, 1), sw = V(3, 2, 1, 0), wedge = Q < 2 ? 13 : 0, key = Q < 2, step = Q == 0 ? new[] { 3, -1, -1, -1, -2, -2 } : Q == 1 ? new[] { -1, -1, -1 } : Q == 2 ? new[] { 0 } : new int[0] }; Put(w, cx2, y, o, t);
        }
        // ---- roofs ----
        void Roofs()
        {
            foreach (var b in bodies)
            {
                b.rows = rows = Rows(b.slope, V(4, 2, 1, 1)); Use(b); int th = V(6, 3, 2, 1), o = over, L = b.L, Z = b.Z, gt = V(12, 6, 3, 2); switch (b.roof)
                {
                    case 0: Flat(b, V(14, 7, 3, 2)); break;
                    case 1: Roof(g, gt / 2, -o, L - gt / 2, Z + o, hn, true, rows, th, R); Meet(b, o); for (int s = 1; s < 4; s += 2) End(b, Face(g, 0, 0, L, Z, s), Z, rows, o); break;
                    case 2: Roof(g, -o, gt / 2, L + o, Z - gt / 2, hn, false, rows, th, R); Meet(b, o); for (int s = 0; s < 4; s += 2) End(b, Face(g, 0, 0, L, Z, s), L, rows, o, s == 0); break;
                    case 3: Outline(b).Hip(g, hn, o, rows, th, R); Meet(b, o); break;
                    case 4: Saw(b, g, L, Z); break;
                    case 5: Saw(b, Face(g, 0, 0, L, Z, 1), Z, L); break;
                    case 6: Lantern(b); break;
                    case 7: Barrel(b); break;
                }
            }
        }
        /// <summary>The walls go up to the underside of the roof.</summary>
        void Meet(Body b, int o) { for (int x = 0; x < b.L; x++) for (int z = 0; z < b.Z; z++) { int f = Min(Min(x, b.L - 1 - x), Min(z, b.Z - 1 - z)); if (f >= t) continue; int y = hn, lid = hn + rows(o + t + 1) + 2; while (y < lid && g.Get(x, y, z) == 0) y++; if (y < lid && y > hn) g.Box(x, hn, z, x + 1, y, z + 1, S); } }
        /// <summary>A flat roof behind a parapet, with skylights if there is room.</summary>
        void Flat(Body b, int up)
        {
            var p = Outline(b); int th = V(4, 2, 1, 1), pt = V(8, 4, 1, 1); g.Box(t - 1, hn - th, t - 1, b.L - t + 1, hn, b.Z - t + 1, R); p.Fill(g, hn - th, hn + up, -(pt - 1), 0, S); p.Fill(g, hn + up, hn + up + V(3, 2, 1, 1), -pt, V(2, 1, 0, 0), T); p.Fill(g, hn - th, hn, -(t + 1), -(pt - 1), S);
            if (Q > 2 || b.Z < B(6) || b.L < B(5) || b.bare || kind == 14) return; int one = B(3), m = (b.L - B(2)) / one, wd = B(2), dp = Max(B(2), (int)(b.Z * 0.3)); for (int i = 0; i < m; i++) { int x0 = (b.L - m * one) / 2 + i * one + (one - wd) / 2, z0 = (b.Z - dp) / 2; if (g.Get(x0 + 1, hn + 1, z0 + 1) != 0) continue; Skylight(x0, z0, x0 + wd, z0 + dp, hn); }
        }
        /// <summary>A little house of glass on a roof.</summary>
        void Skylight(int x0, int z0, int x1, int z1, int y)
        {
            int kerb = V(6, 3, 1, 1), n = x1 - x0; g.Box(x0, y, z0, x1, y + kerb, z1, B0); g.Box(x0 + V(3, 2, 1, 1), y - V(8, 4, 2, 1), z0 + V(3, 2, 1, 1), x1 - V(3, 2, 1, 1), y + kerb, z1 - V(3, 2, 1, 1), 0); for (int x = 0; x < n; x++) { int e = Min(x, n - 1 - x), h = kerb + (int)(e * 0.7) + 1; for (int z = z0; z < z1; z++) { int f = Min(z - z0, z1 - 1 - z); bool bar = f % V(8, 4, 3, 2) < 1 || e == 0 || e >= n / 2 - 1; g.Set(x0 + x, y + h - 1, z, bar ? B0 : G); if (f == 0) g.Box(x0 + x, y + kerb, z, x0 + x + 1, y + h, z + 1, e % V(8, 4, 3, 2) == 0 ? B0 : G); if (Q == 0 && h > kerb + 1) g.Set(x0 + x, y + h - 2, z, bar ? B0 : G); } }
        }
        /// <summary>A gable with a window that suits its size.</summary>
        void End(Body b, Pen w, int len, Func<int, int> lift, int o, bool front = false)
        {
            int gt = V(12, 6, 3, 2), rise = lift(len / 2 - 1 + o) + V(7, 4, 1, 1), kd = b.gk == 0 ? 0 : b.gk == 1 ? 1 : b.gk == 2 ? 3 : b.gk == 3 ? 4 : b.gk == 4 ? 5 : b.gk == 5 ? 6 : 8, steps = Max(3, Min(9, len / Max(2, V(30, 15, 7, 4)) / 2 + 1)); var top = new int[len]; if (kd > 0) top = Gable(kd, len, kd == 1 ? rise + V(4, 2, 1, 1) : (int)(rise * 1.06), steps); for (int x = 0; x < len; x++) top[x] = Max(top[x], lift(Min(x, len - 1 - x) + o) + (kd == 0 ? V(6, 3, 1, 1) : V(2, 1, 1, 0)));
            Raise(w, top, hn, 0, gt, S, T, V(5, 3, 1, 1), V(2, 1, 0, 0), kd == 1); int mid = top[len / 2]; if (Q < 3 && kd > 1) Ballat2(w, len, gt, hn + mid); if (kd == 0 && Q < 2) { int sh = V(12, 6, 0, 0); for (int e = 0; e < 2; e++) w.Box(e == 0 ? -V(3, 2, 0, 0) : len - sh, hn - V(8, 4, 0, 0), -V(3, 2, 0, 0), e == 0 ? sh : len + V(3, 2, 0, 0), hn + top[0] + V(3, 2, 0, 0), gt, T); }
            // a round window, a row of three or louvres; on the front the sign takes its place lower down
            double r = Min(len * 0.13, mid * 0.2); int cy = hn + (int)(mid * 0.45), low = hn + V(8, 4, 2, 1), free = (int)(mid * 0.4); if (front && b.sign && text.Length > 0 && Name0(w, len, low, (int)(len * 0.62), false, free * 11 / 7)) { int used = low + Tall(len * 0.62, free * 11 / 7) + V(6, 3, 1, 1); r = Min(r, (hn + mid * 0.86 - used) / 2 - V(4, 2, 1, 0)); cy = used + (int)Round(r) + V(4, 2, 1, 0); } if (mid < V(24, 12, 5, 4) || r < V(5, 3, 1, 1)) return; r = Min(r, V(20, 10, 4, 2)); r = (len & 1) == 0 ? Max(1, Round(r)) : Floor(r) + 0.5; int hh = (int)Round(r); while (hh > 1 && top[Max(0, (int)(len / 2 - r - V(4, 2, 1, 1)))] < cy - hn + hh) hh--;
            if (hh < r - 1) return; var c = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(5, 3, 1, 1), glass = 1, G = G, B = Sash, M = Sash, T = T, T2 = S, S = T, step = Q == 0 ? new[] { -1, -1, -2, -2 } : Q == 1 ? new[] { -1, -1 } : new int[0] }; if (Q < 3 && r > 2) c.inside = (u, yy) => { double v = yy + 0.5 - c.h; return Abs(u) < V(1.2, 0.8, 0.6, 0) || Abs(v) < V(1.2, 0.8, 0.6, 0) || Q < 2 && Abs(Sqrt(u * u + v * v) - r + 1) < 1 ? 2 : 1; }; Put(w, len, cy - (int)Round(r), c, gt);
        }
        /// <summary>The height of the letters that Name0 chooses, without a board.</summary>
        int Tall(double room, int high) { int n = Letters(text)[0].Length; return n == 0 || Q > 2 ? 0 : 7 * Max(0, Min(Min(V(3, 2, 1, 1), (int)room / Max(1, n + 2)), high / 11)); }
        /// <summary>Whether x grows to the left for one who looks at the wall: then letters are written the other way.</summary>
        static bool Left(Pen w) { w.Where(0, 0, out int ax, out int az); w.Where(1, 0, out int bx, out int bz); w.Where(0, 1, out int cx, out int cz); return (bx - ax) * (cz - az) - (bz - az) * (cx - ax) > 0; }
        /// <summary>Letters on the wall. board: on a light board; false if they do not fit.</summary>
        bool Name0(Pen w, int cx2, int y, int room, bool board, int high = 999)
        {
            if (text.Length == 0 || Q > 2) return false; var rowsOf = Letters(text); int n = rowsOf[0].Length; if (n == 0) return false; int k = Min(Min(V(3, 2, 1, 1), room / Max(1, n + 2)), high / 11); if (k < 1) return false; if (high < 999 && board) y += (high - 11 * k) / 2; if (!board) y -= 2 * k; int x0 = (cx2 - n * k) / 2, m = 2 * k; if (board) { w.Box(x0 - m - 1, y - 1, -V(9, 5, 2, 1), x0 + n * k + m + 1, y + 7 * k + 2 * m + 1, 0, 0); w.Box(x0 - m, y, -V(3, 2, 1, 1), x0 + n * k + m, y + 7 * k + 2 * m, 0, T); if (Q < 2) { w.Box(x0 - m - 1, y - 1, -V(2, 1, 0, 0), x0 + n * k + m + 1, y + 7 * k + 2 * m + 1, 0, D); w.Box(x0 - m, y, -V(3, 2, 1, 1), x0 + n * k + m, y + 7 * k + 2 * m, 0, T); } }
            byte ink = board ? Mat(g, "Iron") : T; int z = board ? -V(3, 2, 1, 1) : 0, o = V(2, 1, 1, 1); bool left = Left(w); for (int r = 0; r < 7; r++) for (int x = 0; x < n; x++) if (rowsOf[r][left ? n - 1 - x : x] == '#') w.Box(x0 + x * k, y + m + (6 - r) * k, z - (board && Q > 1 ? 0 : o), x0 + (x + 1) * k, y + m + (7 - r) * k, z + (board && Q > 1 ? 1 : 0), ink); return true;
        }
        /// <summary>Teeth: each has a steep side of glass and falls to the other. w: the wall that shows the zigzag.</summary>
        void Saw(Body b, Pen w, int len, int deep)
        {
            int m = b.teeth > 0 ? b.teeth : Max(1, (int)Round(len / (double)B(4.4))), th = V(5, 3, 1, 1), gt = V(12, 6, 3, 2); double steep = 0.52 * (0.5 + b.slope); var top = new int[len]; for (int i = 0; i < m; i++)
            {
                int a0 = Edge(len, m, i), a1 = Edge(len, m, i + 1), one = a1 - a0, high = (int)(one * steep) + V(8, 4, 1, 1), run = V(4, 2, 1, 1); for (int x = a0; x < a1; x++) { int e = (a1 - 1 - x) / run * run; top[x] = Max(V(5, 3, 1, 1), (int)(high * (e + run) / (double)one)); if (x < a0 + th) top[x] = high; }
                w.Box(a0, hn, gt - 1, a0 + th, hn + high, deep - gt + 1, S); int y0 = hn + V(10, 5, 2, 1), y1 = hn + high - V(8, 4, 1, 1), bar = V(12, 6, 3, 2); if (y1 > y0) for (int z = gt; z < deep - gt; z++) { int f = Min(z - gt, deep - gt - 1 - z); bool post = f % (bar * 4) < V(3, 2, 1, 1), thin = f % bar < 1; w.Box(a0, y0, z, a0 + th, y1, z + 1, post ? S : (byte)0); if (!post) { w.Box(a0 + th / 2, y0, z, a0 + th / 2 + 1, y1, z + 1, thin ? Sash : G); if (Q < 2 && !thin) { int ym = (y0 + y1) / 2; w.Box(a0 + th / 2, ym, z, a0 + th / 2 + 1, ym + 1, z + 1, Sash); } } }
                w.Box(a0 - (i > 0 ? V(3, 2, 0, 0) : 0), y1, gt, a0 + th, hn + high, deep - gt, i >= 0 ? T : S); for (int x = a0 + th; x < a1; x++) { int hx = top[x], lo = Max(0, Min(hx - V(5, 3, 1, 1), x + 1 < a1 ? top[x + 1] - 1 : hx - 1)); w.Box(x, hn + lo, gt - 1, x + 1, hn + hx, deep - gt + 1, R); } w.Box(a0, hn + high - V(4, 2, 1, 1), gt, a0 + th + V(6, 3, 1, 1), hn + high, deep - gt, R);
            }
            w.Box(len - V(4, 2, 1, 1), hn, gt - 1, len, hn + V(5, 3, 1, 1), deep - gt + 1, S); for (int s = 0; s < 2; s++) { var f = s == 0 ? w : w.At(0, 0, deep - gt); int o = V(2, 1, 0, 0); for (int x = 0; x < len; x++) { int h = top[x] + V(4, 2, 1, 1), was = x > 0 ? top[x - 1] + V(4, 2, 1, 1) : 0, next = x < len - 1 ? top[x + 1] + V(4, 2, 1, 1) : 0, cope = V(4, 2, 1, 1); f.Box(x, hn, 0, x + 1, hn + h, gt, S); f.Box(x, hn + Min(h - cope, Max(0, Min(was, next) - cope)), s == 0 ? -o : 0, x + 1, hn + h, s == 0 ? gt : gt + o, T); } }
            // a round opening in every tooth
            if (Q < 3) for (int i = 0; i < m; i++) { int a0 = Edge(len, m, i), a1 = Edge(len, m, i + 1); double r = V(7, 4, 1, 0); int c = 2 * a0 + V(44, 22, 10, 5); if ((c / 2 + r) > a1 - V(20, 10, 4, 2)) continue; int yy = hn + V(12, 6, 2, 1); if (top[(int)(c / 2 + r)] < V(12, 6, 2, 1) + 2 * r + V(6, 3, 1, 1)) continue; var o = new Win { r = r, h = (int)r, head = 9, all = true, back = V(4, 2, 1, 1), glass = 1, G = G, B = Sash, M = Sash, T = T, T2 = S, step = Q == 0 ? new[] { -1, -1 } : Q == 1 ? new[] { -1 } : new int[0] }; Put(w, c, yy, o, gt); }
        }
        /// <summary>A low roof with a glazed lantern along its ridge.</summary>
        void Lantern(Body b)
        {
            bool along = b.L >= b.Z; int len = along ? b.L : b.Z, wide = along ? b.Z : b.L, o = over, th = V(6, 3, 2, 1), gt = V(12, 6, 3, 2); var w = along ? g : Face(g, 0, 0, b.L, b.Z, 1); if (along) Roof(g, gt / 2, -o, len - gt / 2, wide + o, hn, true, rows, th, R); else Roof(g, -o, gt / 2, wide + o, len - gt / 2, hn, false, rows, th, R); Meet(b, o); for (int s = along ? 1 : 0; s < 4; s += 2) End(b, Face(g, 0, 0, b.L, b.Z, s), wide, rows, o, s == 0);
            int half = Max(V(16, 8, 4, 2), (int)(wide * 0.17)), z0 = wide / 2 - half, z1 = wide - z0, x0 = B(1.5), x1 = len - x0, y0 = hn + rows(z0 + o) - V(6, 3, 1, 1), hh = B(1.5), y1 = y0 + V(6, 3, 1, 1) + hh; if (x1 - x0 < B(3)) return; w.Box(x0, y0, z0, x1, y1, z1, S); w.Box(x0 + V(5, 3, 1, 1), y0 - V(20, 10, 4, 2), z0 + V(5, 3, 1, 1), x1 - V(5, 3, 1, 1), y1, z1 - V(5, 3, 1, 1), 0); int n = x1 - x0, k = Max(1, n / B(2)); var row = new Row { head = 1, wide = 1.4, high = 1, sill = 0, frame = 0, rows = 0, cols = 3 }; for (int s = 0; s < 2; s++) { var f = s == 0 ? w.At(x0, 0, z0) : w.At(x1, 0, z1, 2); for (int i = 0; i < k; i++) Window(f, Mid(n, k, i), y0 + V(11, 6, 2, 1), n / k, row, V(5, 3, 1, 1)); if (Q < 2) for (int i = 0; i <= k; i++) { int e = Clamp(Edge(n, k, i) - V(3, 2, 0, 0), 0, n - V(6, 4, 0, 0)); f.Box(e, y0, -V(2, 1, 0, 0), e + V(6, 4, 0, 0), y1, 0, T); } }
            var lift = Rows(Max(0.4, b.slope), V(4, 2, 1, 1)); Roof(w, x0 - V(4, 2, 1, 1), z0 - o, x1 + V(4, 2, 1, 1), z1 + o, y1, true, lift, th, R); for (int s = 0; s < 2; s++) { int xx = s == 0 ? x0 : x1 - V(5, 3, 1, 1); for (int z = z0; z < z1; z++) w.Box(xx, y1, z, xx + V(5, 3, 1, 1), y1 + Max(0, lift(Min(z - z0, z1 - 1 - z) + o) - 1), z + 1, S); }
        }
        /// <summary>A vault of sheet iron on a round gable with a half-round window.</summary>
        void Barrel(Body b)
        {
            bool along = b.L >= b.Z; int len = along ? b.L : b.Z, wide = along ? b.Z : b.L, o = V(4, 2, 1, 1), th = V(5, 3, 1, 1), gt = V(12, 6, 3, 2); double half = wide / 2.0 + o, rise = half * (0.45 + b.slope * 0.4), big = (half * half + rise * rise) / (2 * rise); Func<int, int> lift = e => Max(1, (int)Round(Sqrt(Max(0, big * big - Sq(half - Min(half, e + 1.0)))) - (big - rise))); b.rows = rows = lift; if (along) Roof(g, gt / 2, -o, len - gt / 2, wide + o, hn, true, lift, th, R); else Roof(g, -o, gt / 2, wide + o, len - gt / 2, hn, false, lift, th, R); Meet(b, o);
            if (Q < 3) for (int x = B(1); x < len - B(1); x += B(1)) for (int z = -o; z < wide + o; z++) { int h = lift(Min(z + o, wide + o - 1 - z)); int px = along ? x : z, pz = along ? z : x; g.Box(px, hn + Max(0, h - 2), pz, px + 1, hn + h + V(1, 1, 1, 0), pz + 1, along || true ? R : R); }
            for (int s = along ? 1 : 0; s < 4; s += 2) { var w = Face(g, 0, 0, b.L, b.Z, s); var top = new int[wide]; for (int x = 0; x < wide; x++) top[x] = lift(Min(x, wide - 1 - x) + o) + V(5, 3, 1, 1); Raise(w, top, hn, 0, gt, S, T, V(6, 3, 1, 1), V(3, 2, 0, 0), false); int n = (int)(wide * 0.5); if (((n ^ wide) & 1) == 1) n--; int y = hn + V(8, 4, 1, 1); double r = Min(n / 2.0, rise - V(18, 9, 4, 3)); if ((int)Round(2 * r) % 2 != (wide & 1)) r -= 0.5; if (r < V(10, 5, 2, 2)) continue; if (s == 0 && b.sign && Name0(w, wide, hn + V(8, 4, 1, 0), (int)(wide * 0.6), false)) { y += V(25, 16, 9, 0); r -= V(20, 10, 4, 2); if (r < V(10, 5, 2, 2)) continue; r = (wide & 1) == 0 ? Round(r) : Floor(r) + 0.5; } var q = new Win { r = r, head = 2, h = V(6, 3, 1, 1), back = V(5, 3, 1, 1), glass = 1, kind = 5, cols = Max(4, (int)(r / V(8, 4, 2, 2))), frame = V(2, 1, 0, 0), G = G, B = Sash, M = Sash, T = T, T2 = D, S = T, wedge = Q < 2 ? 15 : 0, step = Q == 0 ? new[] { -1, -1, -2, -2 } : Q == 1 ? new[] { -1, -1 } : Q == 2 ? new[] { 0 } : new int[0], sill = V(4, 2, 1, 0), so = V(3, 2, 1, 0) }; Put(w, wide, y, q, gt); }
        }
        // ---- chimneys ----
        static void Sq4(Pen w, double cx, double cz, double h, int y0, int y1, byte c) { w.Box((int)Round(cx - h), y0, (int)Round(cz - h), (int)Round(cx + h), y1, (int)Round(cz + h), c); }
        /// <summary>A chimney; cx, cz its middle, r half its thickness at the foot. kind: 1 square in three tiers, 2 round, 3 eight-sided, 4 square and slender, 5 an iron pipe.</summary>
        void Chimney(double cx, double cz, int y0, int y1, double r, int kind, bool plinth)
        {
            bool even = Abs(cx - Floor(cx)) < 0.1; double Even(double v) => even ? Max(1, Round(v)) : Max(0.5, Round(v - 0.5) + 0.5); r = Even(r); int h = y1 - y0; if (h < V(16, 8, 4, 2)) return; if (kind == 1)
            {
                double[] w = { r, Even(r * 0.8), Even(r * 0.62) }; double[] at = { 0, 0.34, 0.66, 1 }; for (int i = 0; i < 3; i++) { int a = y0 + (int)(h * at[i]), b = y0 + (int)(h * at[i + 1]); Sq4(g, cx, cz, w[i], a, b, S); if (i < 2) { int d = (int)Round(w[i] - w[i + 1]); for (int k = 0; k < d; k++) Sq4(g, cx, cz, w[i] - k, b + k, b + k + 1, S); if (Q < 3) Sq4(g, cx, cz, w[i] + V(1, 1, 0, 0), b - V(4, 2, 1, 0), b, Q < 2 ? T : S); } }
                double q = w[2]; int c = V(10, 5, 2, 1); Sq4(g, cx, cz, q + V(1, 1, 0, 0), y1 - V(18, 9, 4, 2), y1 - V(15, 8, 3, 2), T); Sq4(g, cx, cz, q + V(2, 1, 1, 0), y1 - c, y1 - c / 2, S); Sq4(g, cx, cz, q + V(4, 2, 1, 1), y1 - c / 2, y1, T); double hole = Even(q * 0.55); if (q > 1) Sq4(g, cx, cz, hole, y1 - V(24, 12, 4, 2), y1, 0); return;
            }
            if (kind == 5)
            {
                r = Even(Max(1, r * 0.6)); int foot = plinth ? V(20, 10, 4, 2) : 0; if (foot > 0) { Sq4(g, cx, cz, r + V(8, 4, 1, 1), y0, y0 + foot, S); Sq4(g, cx, cz, r + V(9, 5, 2, 1), y0 + foot, y0 + foot + V(3, 2, 1, 1), T); } int sides = r > 2 ? 0 : 4; Drum(g, cx, cz, y0, y1, r, r > V(6, 4, 9, 9) ? V(3, 2, 1, 1) : 0, sides, B0); for (int y = y0 + foot + B(1.6); y < y1 - B(0.5); y += B(1.6)) if (Q < 3) Drum(g, cx, cz, y, y + V(3, 2, 1, 1), r + V(2, 1, 1, 0), V(3, 2, 2, 0), sides, B0);
                int gap = V(6, 3, 1, 1); for (int i = 0; i < 4 && Q < 3; i++) { int px = (int)Round(cx + ((i & 1) == 0 ? -r : r - V(2, 1, 1, 1))), pz = (int)Round(cz + (i < 2 ? -r : r - V(2, 1, 1, 1))); if (sides == 0) { px = (int)Floor(cx + (i == 0 ? -r : i == 1 ? r - 1 : 0)); pz = (int)Floor(cz + (i == 2 ? -r : i == 3 ? r - 1 : 0)); } g.Box(px, y1 - 1, pz, px + V(2, 1, 1, 1), y1 + gap, pz + V(2, 1, 1, 1), B0); } if (Q > 2) return; int ch = (int)(r * 1.1) + 1; double least = even ? 1 : 0.5; for (int i = 0; i < ch; i++) Drum(g, cx, cz, y1 + gap + i, y1 + gap + i + 1, Max(least, (r + V(4, 2, 1, 0)) * (1 - i / (double)ch)), 0, sides, B0); return;
            }
            int sd = kind == 2 || kind == 6 ? 0 : kind == 3 ? 8 : 4, ph = plinth ? Max(V(24, 12, 5, 2), (int)(h * 0.15)) : 0; if (plinth) { double pr = Even(r * 1.22); if (kind == 3) { Drum(g, cx, cz, y0, y0 + ph, pr, 0, 8, S); Drum(g, cx, cz, y0 + ph - V(6, 3, 1, 1), y0 + ph, pr + V(3, 2, 1, 1), 0, 8, T); } else { Sq4(g, cx, cz, pr, y0, y0 + ph, S); Sq4(g, cx, cz, pr + V(2, 1, 1, 0), y0, y0 + V(8, 4, 2, 1), F); Sq4(g, cx, cz, pr + V(3, 2, 1, 1), y0 + ph - V(6, 3, 1, 1), y0 + ph, T); if (Q < 2) for (int s = 0; s < 4; s++) { int px = (int)Round(cx), pz = (int)Round(cz), m = (int)(pr * 0.6); var w = g.At(px, 0, pz, s); w.Box(-m, y0 + V(14, 7, 0, 0), -(int)Round(pr), m, y0 + ph - V(12, 6, 0, 0), -(int)Round(pr) + V(3, 2, 0, 0), 0); } } }
            int a0 = y0 + ph, hs = y1 - a0, crown = Max(V(22, 11, 4, 2), hs / 9); if (hs < crown + 2) return; int run = V(12, 6, 4, 4); double Size(int y) { double q = r * (1 - 0.36 * (y / run * run) / hs); int k = y - (hs - crown); if (k >= 0) { double f = k / (double)crown; q += f < 0.2 ? V(2, 1, 1, 0) : f < 0.55 ? 0 : f < 0.7 ? V(2, 1, 0, 0) : f < 0.85 ? V(4, 2, 1, 1) : V(5, 3, 1, 1); } return sd == 4 || Q > 1 ? Even(q) : q; }
            int band = Max(V(10, 5, 2, 1), hs / 40); Cap(g, cx, cz, a0, hs, sd, Size, Q > 1 ? 99 : V(8, 4, 2, 1), S, 0, 1, (an, y) => { int k = y - (hs - crown); if (k >= 0) { double f = k / (double)crown; return f < 0.2 || f >= 0.7 ? kind == 6 ? D : T : f > 0.3 && f < 0.5 && kind != 4 ? D : S; } if (kind == 6) return (y / Max(1, B(1.5)) & 1) == 0 ? M : T; double q = y / (double)hs; for (int i = 1; i < 4; i++) { int yb = (int)(hs * (0.2 + 0.2 * i)); if (Q < 3 && y >= yb && y < yb + band) return D; } return S; });
            double top = Size(hs - 1), mouth = top * 0.55; for (int y = Max(0, hs - V(24, 12, 4, 2)); y < hs; y++) mouth = Min(mouth, Size(y) - V(3, 2, 1, 1)); mouth = even ? Floor(mouth) : Floor(mouth - 0.5) + 0.5; if (mouth > 0.4) { if (sd == 4) Sq4(g, cx, cz, mouth, a0 + hs - V(24, 12, 4, 2), a0 + hs, 0); else Drum(g, cx, cz, a0 + hs - V(24, 12, 4, 2), a0 + hs, mouth, 0, sd, 0); }
            if (Q < 2) { int px = (int)Round(cx), rung = V(5, 3, 0, 0); for (int y = a0 + V(20, 10, 0, 0); y < a0 + hs - crown; y += rung) { int z = (int)Floor(cz - Size(y - a0)); g.Box(px - V(3, 2, 0, 0), y, z - 1, px + V(3, 2, 0, 0), y + 1, z + 2, B0); } }
        }
        /// <summary>The rows of chimneys as the player asked for them; alongZ: one behind the other.</summary>
        void Stacks0(double x, double z, double step, bool alongZ, int y0, int y1, double r, bool plinth) { int m = Min(count, 5); y1 = y0 + (int)((y1 - y0) * a["smoke"] / 100.0); for (int i = 0; i < m; i++) { double e = (i - (m - 1) / 2.0) * step, cx = Round(alongZ ? x : x + e), cz = Round(alongZ ? z + e : z); Chimney(cx, cz, y0, y1, r, stack, plinth); } }
        // ---- tops of towers ----
        void TopOf(Body b, int k)
        {
            Use(b); int n = Min(b.L, b.Z), y = hn; switch (k)
            {
                case 1: { Flat(b, V(10, 5, 2, 1)); int c = V(12, 6, 2, 1), o = V(2, 1, 0, 0); for (int i = 0; i < 4; i++) { int x = (i & 1) == 0 ? -o : b.L + o - c, z = i < 2 ? -o : b.Z + o - c; g.Box(x, y, z, x + c, y + V(24, 12, 5, 3), z + c, S); g.Box(x - V(1, 1, 0, 0), y + V(24, 12, 5, 3), z - V(1, 1, 0, 0), x + c + V(1, 1, 0, 0), y + V(28, 14, 6, 4), z + c + V(1, 1, 0, 0), T); if (Q < 2) Ballat(2 * x + c, 2 * z + c, y + V(28, 14, 0, 0), V(4, 2, 0, 0), T); } int s0 = V(28, 14, 6, 3); g.Box((b.L - V(4, 2, 2, 2) + 1) / 2, y, (b.Z - V(4, 2, 2, 2) + 1) / 2, (b.L + V(4, 2, 2, 2)) / 2, y + s0 * 2, (b.Z + V(4, 2, 2, 2)) / 2, B0); Banner(b.L / 2 + V(2, 1, 1, 1), y + s0 * 2 - V(20, 10, 4, 2), b.Z / 2); break; }
                case 3: Flat(b, V(4, 2, 1, 1)); Tank(b.L / 2.0, b.Z / 2.0, y, n * 0.42, B(2.4), true); break;
                case 8: Cowl(b.L, b.Z, y); break;
                case 2: Topped(0, 0, n, y, 5, true); break; case 4: Topped(0, 0, n, y, 10, true); break; case 5: Topped(0, 0, n, y, 9, true); break; case 6: Topped(0, 0, n, y, 6, true); break; case 7: Topped(0, 0, n, y, 4, true); break;
            }
        }
        void Banner(int x, int y, int z) { byte c = Mat(g, "RedBrick"); int l = V(26, 13, 5, 3), h = V(16, 8, 3, 2); for (int i = 0; i < l; i++) { int d = Q < 2 ? (int)Round(Sin(i * V(0.28, 0.5, 0, 0)) * V(1.6, 0.8, 0, 0)) : 0; g.Box(x + i, y - (Q < 2 ? i / V(9, 5, 1, 1) : 0), z + d, x + i + 1, y + h - (Q < 2 ? i / V(9, 5, 1, 1) : 0), z + d + V(2, 2, 1, 1), c); } }
        /// <summary>A riveted water tank with a low round lid; legs: it stands on beams.</summary>
        void Tank(double cx, double cz, int y, double r, int h, bool legs)
        {
            r = Abs(cx - Floor(cx)) < 0.1 ? Round(r) : Floor(r) + 0.5; int f = legs ? V(8, 4, 1, 1) : 0; if (legs) for (int i = -2; i < 3; i++) { int z = (int)Round(cz + i * r * 0.4), hw = (int)Sqrt(Max(0, r * r - Sq(i * r * 0.4))); g.Box((int)cx - hw, y - 1, z - V(2, 1, 0, 0), (int)cx + hw, y + f, z + V(2, 1, 1, 1), W2); } y += f; Drum(g, cx, cz, y, y + h, r, 0, 0, B0); for (int k = 0; k < 4; k++) if (Q < 3 || k == 3) Drum(g, cx, cz, y + k * (h - V(3, 2, 1, 1)) / 3, y + k * (h - V(3, 2, 1, 1)) / 3 + V(3, 2, 1, 1), r + V(2, 1, 1, 1), V(4, 2, 2, 2), 0, B0);
            if (Q < 2) { int m = (int)(r * 6.28 / V(12, 7, 0, 0)); for (int i = 0; i < m; i++) { double an = i * 2 * PI / m; int px = (int)Floor(cx + Sin(an) * (r + 0.6)), pz = (int)Floor(cz + Cos(an) * (r + 0.6)); g.Box(px, y, pz, px + 1, y + h, pz + 1, B0); } } int lid = Max(2, (int)(r * 0.42)); double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; Cap(g, cx, cz, y + h, lid, 0, yy => Max(least, (r + V(2, 1, 0, 0)) * (1 - yy / (double)lid)), 99, R); if (Q < 3) { int px = (int)Floor(cx - least + 0.5); Drum(g, cx, cz, y + h + lid, y + h + lid + V(8, 4, 1, 1), least, 0, 4, B0); }
        }
        /// <summary>The steep roof of a malt kiln with a turning cowl.</summary>
        void Cowl(int nx, int nz, int y)
        {
            double cx = nx / 2.0, cz = nz / 2.0, r0 = Min(nx, nz) / 2.0 + over, r1 = Max(V(10, 5, 2, 1), r0 * 0.2); r1 = (nx & 1) == 0 ? Round(r1) : Floor(r1) + 0.5; int h = (int)(r0 * 2 * tall), run = V(4, 2, 1, 1); Drum(g, cx, cz, y, y + 1, r0, 0, 4, R); Cap(g, cx, cz, y, h, 4, yy => Max(r1, r0 - (r0 - r1) * (yy / run * run) / (double)h), V(6, 3, 2, 1), R); y += h; Drum(g, cx, cz, y, y + V(4, 2, 1, 1), r1 + V(2, 1, 0, 0), 0, 0, B0); y += V(4, 2, 1, 1); byte c = Mat(g, "Plaster"); int ch = (int)(r1 * 3.4); for (int i = 0; i < ch; i++) { double q = r1 * (1 - 0.72 * i / ch), lean = r1 * 0.5 * i / ch; Drum(g, cx - lean, cz, y + i, y + i + 1, Max(1, q), 0, 0, c); } if (Q < 3) { int m = (int)(r1 * 0.55); g.Box((int)(cx + r1 * 0.15), y + ch / 6, (int)(cz - m), (int)(cx + r1) + 1, y + (int)(ch * 0.55), (int)(cz + m), 0); int ay = y + (int)(ch * 0.62); g.Box((int)(cx - r1 * 0.4), ay, (int)cz - V(1, 1, 0, 0), (int)(cx + r1 * 2.6), ay + V(2, 1, 1, 1), (int)cz + V(1, 0, 1, 1), W2); g.Box((int)(cx + r1 * 1.7), ay - V(4, 2, 0, 0), (int)cz - V(1, 1, 0, 0), (int)(cx + r1 * 2.6), ay + V(8, 4, 2, 1), (int)cz + V(1, 0, 1, 1), c); }
        }
        // ---- loading ----
        /// <summary>Double doors of boards in an upper storey with a beam as a sill.</summary>
        void LoadDoor(Pen w, int cx2, int y, int wide, int high) { if (((wide ^ cx2) & 1) == 1) wide++; w.Box((cx2 - wide) / 2 - V(6, 3, 1, 1), y - V(6, 3, 1, 1), -V(8, 4, 1, 1), (cx2 + wide) / 2 + V(6, 3, 1, 1), y, 1, W2); w.Box((cx2 - wide) / 2, y, -V(7, 4, 2, 1), (cx2 + wide) / 2, y + high, 0, 0); Door(w, cx2, y, wide, high, 1, 0, t, 4, false); }
        /// <summary>A bar from one place to another, th thick; every step touches the one before.</summary>
        void Bar(Pen w, double x0, double y0, double z0, double x1, double y1, double z1, int th, byte c)
        {
            int n = (int)(2 * Max(Abs(x1 - x0), Max(Abs(y1 - y0), Abs(z1 - z0)))) + 1, px = 0, py = 0, pz = 0; double o = (th - 1) / 2.0; for (int i = 0; i <= n; i++) { double k = i / (double)n; int x = (int)Floor(x0 + (x1 - x0) * k - o), y = (int)Floor(y0 + (y1 - y0) * k - o), z = (int)Floor(z0 + (z1 - z0) * k - o); if (i > 0 && th == 1) { if (y != py && (x != px || z != pz)) w.Set(px, y, pz, c); if (x != px && z != pz) w.Set(x, y, pz, c); } w.Box(x, y, z, x + th, y + th, z + th, c); px = x; py = y; pz = z; }
        }
        /// <summary>A rope with a hook and a load on it.</summary>
        void Load(Pen w, double x, double z, int y0, int y1, int what)
        {
            byte rope = Mat(g, "TanBrick"); int th = V(2, 1, 1, 1), xa = (int)Floor(x - th / 2.0 + 0.5), za = (int)Floor(z - th / 2.0 + 0.5); int s = V(16, 8, 3, 2), h = V(14, 7, 3, 2); if (what == 1) { w.Box(xa - (s - th) / 2, y0, za - (s - th) / 2, xa - (s - th) / 2 + s, y0 + h, za - (s - th) / 2 + s, W); if (Q < 2) { int a0 = xa - (s - th) / 2, b0 = za - (s - th) / 2; for (int i = 0; i < 2; i++) { int yy = i == 0 ? y0 : y0 + h - V(3, 2, 0, 0); w.Box(a0 - 1, yy, b0 - 1, a0 + s + 1, yy + V(3, 2, 0, 0), b0 + s + 1, W2); } for (int i = 0; i < 2; i++) w.Box(i == 0 ? a0 - 1 : a0 + s - V(2, 1, 0, 0), y0, b0 - 1, i == 0 ? a0 + V(3, 2, 0, 0) : a0 + s + 1, y0 + h, b0 + s + 1, W2); } } else { for (int i = 0; i < h; i++) { double q = s / 2.0 * (i < h * 0.7 ? 1 : 1 - (i - h * 0.7) / (h * 0.42)); int e = Max(th, (int)Round(2 * q)); w.Box(xa - (e - th) / 2, y0 + i, za - (e - th) / 2, xa - (e - th) / 2 + e, y0 + i + 1, za - (e - th) / 2 + e, rope); } }
            w.Box(xa, y0 + h, za, xa + th, y1, za + th, rope); if (Q < 2) w.Box(xa - V(2, 1, 0, 0), y0 + h + V(4, 2, 0, 0), za, xa + th + V(2, 1, 0, 0), y0 + h + V(9, 5, 0, 0), za + th, B0);
        }
        /// <summary>A cabin of boards hanging on a wall, with the pulley of the hoist under its roof. y: its floor.</summary>
        void Lucam(Pen w, int cx2, int y, int wide, int high, int deep, int low)
        {
            if (((wide ^ cx2) & 1) == 1) wide++; int x0 = (cx2 - wide) / 2, x1 = x0 + wide, th = V(3, 2, 1, 1), p = V(4, 2, 1, 1); w.Box(x0, y, -deep, x1, y + high, 0, W); w.Box(x0 + th, y + th, -deep + th, x1 - th, y + high, 1, 0); if (Q < 2) { for (int x = x0; x < x1; x += V(5, 3, 0, 0)) w.Box(x, y, -deep, x + 1, y + high, -deep + 1, 0); for (int z = -deep; z < 0; z += V(5, 3, 0, 0)) { w.Box(x0, y, z, x0 + 1, y + high, z + 1, 0); w.Box(x1 - 1, y, z, x1, y + high, z + 1, 0); } } for (int e = 0; e < 2; e++) { int a = e == 0 ? x0 - V(1, 1, 0, 0) : x1 + V(1, 1, 0, 0) - p; w.Box(a, y - p, -deep - V(1, 1, 0, 0), a + p, y + high, -deep + p, W2); w.Box(a, y - p, -deep, a + p, y, 0, W2); if (Q < 3) Bar(w, a + p / 2.0, y - p, -deep * 0.85, a + p / 2.0, y - p - deep * 0.9, 0, V(4, 2, 1, 1), W2); }
            w.Box(x0, y + high - p, -deep - V(1, 1, 0, 0), x1, y + high, -deep + 1, W2); int dn = Max(1, wide - 2 * V(9, 5, 1, 1)), dh = (int)(high * 0.72); if (((dn ^ cx2) & 1) == 1) dn--; w.Box((cx2 - dn) / 2, y + th, -deep - 1, (cx2 + dn) / 2, y + dh, -deep + th, 0); var lift = Rows(1.0, V(3, 2, 1, 1)); int o = V(4, 2, 1, 1); Roof(w, x0 - o, -deep - V(6, 3, 1, 1), x1 + o, V(6, 3, 1, 1), y + high, false, lift, V(4, 2, 1, 1), R); for (int x = x0; x < x1; x++) w.Box(x, y + high, -deep, x + 1, y + high + Max(1, lift(Min(x - x0, x1 - 1 - x) + o) - V(3, 2, 1, 1)), -deep + th, W);
            int zb = -deep - V(12, 6, 2, 1), yb = y + high - V(2, 1, 0, 0), bt = V(4, 2, 1, 1); w.Box((cx2 - bt) / 2, yb, zb, (cx2 - bt) / 2 + bt, yb + V(5, 3, 1, 1), 0, W2); double lx = cx2 / 2.0, lz = zb + V(4, 2, 0.5, 0.5); if (Q < 2) Wheel0(w.At((int)Round(lx), 0, (int)lz, 1), 0, yb - V(4, 2, 0, 0), -V(1, 1, 0, 0), V(1, 1, 0, 0), V(4, 2.5, 0, 0), B0); if (low < yb - B(1.5)) Load(w, lx, lz, low, yb, (cx2 & 2) == 0 ? 1 : 2);
        }
        /// <summary>A small solid wheel; x, y its middle in the plane of the pen.</summary>
        void Wheel0(Pen w, double cx, double cy, int z0, int z1, double r, byte c) { for (int x = (int)(cx - r) - 1; x <= cx + r; x++) for (int y = (int)(cy - r) - 1; y <= cy + r; y++) if (Sq(x + 0.5 - cx) + Sq(y + 0.5 - cy) <= r * r) w.Box(x, y, z0, x + 1, y + 1, z1, c); }
        /// <summary>A platform of planks before a wall and a sloping roof over it.</summary>
        void Dock(Pen w, int x0, int x1, int deep, int high, int lid, bool steps)
        {
            int n = x1 - x0, th = V(4, 2, 1, 1), p = V(6, 3, 1, 1); if (high > V(4, 2, 1, 1)) { w.Box(x0, 0, -deep, x1, high - th, 0, F); w.Box(x0 - V(2, 1, 0, 0), high - th, -deep - V(2, 1, 0, 0), x1 + V(2, 1, 0, 0), high, 0, W); if (Q < 2) for (int i = 0; i < n; i += V(6, 3, 0, 0)) w.Box(x0 + i, high - 1, -deep - V(2, 1, 0, 0), x0 + i + 1, high, 0, W2); if (steps) for (int s = 0; s < 2; s++) { int m = Max(1, high / V(4, 4, 2, 2)); for (int i = 0; i < m; i++) { int run = V(6, 4, 2, 2), k = m - 1 - i; w.Box(s == 0 ? x0 - k * run : x1, 0, -deep, s == 0 ? x0 : x1 + k * run, (i + 1) * high / m, -deep + B(1.4), F); } } }
            int fall = V(14, 7, 3, 1), ov = V(8, 4, 1, 1), m2 = Max(1, (int)Round(n / (double)B(3))); for (int z = -deep - ov; z < 0; z++) { double k = (z + deep + ov) / (double)(deep + ov); int y = lid + (int)(k * fall); w.Box(x0 - ov, y, z, x1 + ov, y + V(3, 2, 1, 1), z + 1, R); }
            w.Box(x0 - ov, lid - V(5, 3, 1, 0), -deep - ov, x1 + ov, lid + V(3, 2, 1, 1), -deep - ov + V(2, 1, 1, 1), W2); if (Q < 2) for (int x = x0 - ov; x < x1 + ov; x++) if (((x - x0) % V(6, 4, 0, 0) + V(6, 4, 0, 0)) % V(6, 4, 0, 0) < V(4, 2, 0, 0)) w.Box(x, lid - V(9, 5, 0, 0), -deep - ov, x + 1, lid - V(5, 3, 0, 0), -deep - ov + 1, W2); w.Box(x0, lid - p, -deep, x1, lid + 1, -deep + p, W2);
            for (int i = 0; i <= m2; i++) { int x = Clamp(x0 + Edge(n, m2, i) - p / 2, x0, x1 - p); w.Box(x, high, -deep, x + p, lid, -deep + p, W2); if (Q < 2) w.Box(x - 1, high, -deep - 1, x + p + 1, high + V(6, 3, 0, 0), -deep + p + 1, B0); if (Q < 3) { int arm = V(18, 9, 3, 0); if (i > 0) Bar(w, x, lid - arm, -deep + p / 2.0, x - arm + 1, lid - 1, -deep + p / 2.0, V(4, 2, 1, 1), W2); if (i < m2) Bar(w, x + p - 0.01, lid - arm, -deep + p / 2.0, x + p + arm - 1, lid - 1, -deep + p / 2.0, V(4, 2, 1, 1), W2); } w.Box(x, lid - p, -deep, x + p, lid + V(2, 1, 0, 0), 0, W2); }
        }
        /// <summary>A gate for carts at the level of the ground.</summary>
        void Gate(Pen w, int cx2, int wide, int high, int head)
        {
            if (((wide ^ cx2) & 1) == 1) wide--; if (wide < 2) wide += 2; int up = Rise(head, wide / 2.0, 0); if (fl + high + up > hn - V(12, 6, 2, 1)) { head = 1; high = Min(high, hn - V(14, 7, 2, 1) - fl - Rise(1, wide / 2.0, 0)); } w.Box((cx2 - wide) / 2 - V(6, 3, 0, 0), fl, -V(9, 5, 2, 1), (cx2 + wide) / 2 + V(6, 3, 0, 0), yp + V(4, 2, 1, 1), 0, 0); Door(w, cx2, fl, wide, high, head, 0, t, 4, head != 1, true); if (Q < 2 && !open) for (int s = 0; s < 2; s++) for (int k = 0; k < 2; k++) { int y = fl + (k == 0 ? high / 5 : high * 3 / 4), l = wide / 2 - V(6, 3, 0, 0), x = s == 0 ? (cx2 - wide) / 2 + V(1, 1, 0, 0) : (cx2 + wide) / 2 - V(1, 1, 0, 0) - l; for (int i = 0; i < l; i++) for (int z = 0; z < V(8, 4, 0, 0); z++) if (w.Get(x + i, y, z) != 0) { w.Box(x + i, y, z - 1, x + i + 1, y + V(3, 2, 0, 0), z, B0); break; } }
        }
        /// <summary>Rails on sleepers from z0 to z1.</summary>
        void Track(int cx, int z0, int z1, bool sleepers)
        {
            int half = V(12, 6, 3, 1), rw = V(3, 1, 1, 1), sh = V(3, 2, 1, 1), step = V(14, 7, 4, 2), sl = V(20, 10, 5, 2); if (sleepers) for (int z = z1 - step / 2; z >= z0; z -= step) g.Box(cx - sl, 0, z - V(7, 3, 2, 1), cx + sl, sh, z, W2); int y = sleepers ? sh : fl; for (int s = 0; s < 2; s++) { int x = s == 0 ? cx - half - rw : cx + half; g.Box(x, sleepers ? 0 : y, z0, x + rw, y + V(3, 2, 1, 1), z1, B0); if (Q == 0) { g.Box(x, y, z0, x + 1, y + 2, z1, sleepers ? (byte)0 : B0); g.Box(x + 2, y, z0, x + 3, y + 2, z1, sleepers ? (byte)0 : B0); } }
        }
        // ---- wheels, winding gear, ovens, machines ----
        /// <summary>A mill wheel in the plane of the pen, from z0 to z1.</summary>
        void MillWheel(Pen w, double cx, double cy, int z0, int z1, double R0)
        {
            int m = V(24, 16, 12, 8); double rim = V(5, 3, 1.2, 1); int k = (int)R0 + 2, side = V(4, 2, 1, 1); for (int x = (int)cx - k; x <= cx + k; x++) for (int y = (int)cy - k; y <= cy + k; y++)
                {
                    double u = x + 0.5 - cx, v = y + 0.5 - cy, d = Sqrt(u * u + v * v), an = Atan2(u, v), one = 2 * PI / m, off = Abs(Sin(an - Round(an / one) * one)) * d, two = 2 * PI / 8, sp = Abs(Sin(an - Round(an / two) * two)) * d; if (d > R0) continue;
                    bool ring = d > R0 * 0.8 && d <= R0 * 0.8 + rim || d > R0 - rim * 1.6 && d <= R0 - rim * 0.6; if (ring) { w.Box(x, y, z0, x + 1, y + 1, z0 + side, W2); w.Box(x, y, z1 - side, x + 1, y + 1, z1, W2); } if (sp < V(2.2, 1.2, 0.7, 0.6) && d < R0 * 0.84) { w.Box(x, y, z0, x + 1, y + 1, z0 + side, W2); w.Box(x, y, z1 - side, x + 1, y + 1, z1, W2); } if (off < V(1.4, 0.8, 0.6, 0.55) && d > R0 * 0.78) w.Box(x, y, z0, x + 1, y + 1, z1, W); if (d > R0 * 0.8 && d < R0 * 0.8 + V(2, 1, 0.8, 0.8)) w.Box(x, y, z0, x + 1, y + 1, z1, W2); if (d < V(9, 4.5, 1.5, 1)) w.Box(x, y, z0 - V(6, 3, 1, 1), x + 1, y + 1, z1 + V(6, 3, 1, 1), d < V(4, 2, 1, 1) || Q > 1 ? B0 : W2);
                }
        }
        /// <summary>A wheel of iron with thin spokes.</summary>
        void Pulley(Pen w, double cx, double cy, int z0, int z1, double R0, int spokes) { int k = (int)R0 + 2; double rim = V(4, 2, 1, 1); for (int x = (int)cx - k; x <= cx + k; x++) for (int y = (int)cy - k; y <= cy + k; y++) { double u = x + 0.5 - cx, v = y + 0.5 - cy, d = Sqrt(u * u + v * v), an = Atan2(u, v), two = 2 * PI / spokes, sp = Abs(Sin(an - Round(an / two) * two)) * d; if (d > R0) continue; if (d > R0 - rim || sp < V(1.1, 0.6, 0.55, 0.5) || d < V(4, 2, 1, 0.8)) w.Box(x, y, z0, x + 1, y + 1, z1, B0); if (d < V(3, 1.5, 0.8, 0.8)) w.Box(x, y, z0 - V(5, 3, 1, 1), x + 1, y + 1, z1 + V(5, 3, 1, 1), B0); } }
        /// <summary>An iron headframe over a shaft: four legs, struts, two wheels and a small roof.</summary>
        void Headframe(int cx, int cz, int foot, int high, int top, int back)
        {
            int p = V(6, 3, 1, 1), n = Max(2, high / Max(1, B(3.2))); double Half(double k) => foot + (top - foot) * k; byte c = B0; for (int s = 0; s < 4; s++)
            {
                double sx = (s & 1) == 0 ? -1 : 1, sz = s < 2 ? -1 : 1; Bar(g, cx + sx * foot, p / 2, cz + sz * foot, cx + sx * top, high, cz + sz * top, p, c); int b0 = V(10, 5, 1, 1); g.Box((int)(cx + sx * foot) - b0, 0, (int)(cz + sz * foot) - b0, (int)(cx + sx * foot) + b0, V(8, 4, 1, 1), (int)(cz + sz * foot) + b0, F);
                for (int i = 0; i < n; i++) { double k0 = i / (double)n, k1 = (i + 1) / (double)n, h0 = Half(k0), h1 = Half(k1); double ax = s == 0 ? -1 : s == 1 ? 1 : s == 2 ? 1 : -1, az = s == 0 ? -1 : s == 1 ? -1 : s == 2 ? 1 : 1, bx = s == 0 ? 1 : s == 1 ? 1 : s == 2 ? -1 : -1, bz = s == 0 ? -1 : s == 1 ? 1 : s == 2 ? 1 : -1; int y0 = (int)(high * k0), y1 = (int)(high * k1), q = V(4, 2, 1, 1); Bar(g, cx + ax * h1, y1, cz + az * h1, cx + bx * h1, y1, cz + bz * h1, q, c); if (i == 0 && s == 0 || Q > 2) continue; Bar(g, cx + ax * h0, y0 + (i == 0 ? V(8, 4, 1, 1) : 0), cz + az * h0, cx + bx * h1, y1, cz + bz * h1, q, c); if (Q < 2) Bar(g, cx + bx * h0, y0 + (i == 0 ? V(8, 4, 1, 1) : 0), cz + bz * h0, cx + ax * h1, y1, cz + az * h1, q, c); }
            }
            int e = top + V(8, 4, 1, 1), th = V(4, 2, 1, 1); g.Box(cx - e, high, cz - e, cx + e, high + th, cz + e, W); for (int s = 0; s < 4; s++) { var w = Face(g, cx - e, cz - e, cx + e, cz + e, s); int rh = V(14, 7, 3, 2), st = V(8, 4, 2, 2); w.Box(0, high + rh - 1, 0, 2 * e, high + rh, 1, c); for (int x = 0; x < 2 * e; x++) if (Min(x, 2 * e - 1 - x) % st == 0) w.Box(x, high, 0, x + 1, high + rh, 1, c); }
            double r = Min(top * 0.95, B(1.5)); int yw = high + th + (int)r + V(6, 3, 1, 1), off = Max(V(8, 4, 1, 1), top / 2); for (int s = -1; s < 2; s += 2) { int z = cz + s * off; Pulley(g, cx, yw, z - V(2, 1, 0, 0), z + V(2, 1, 1, 1), r, 8); for (int d = -1; d < 2; d += 2) { int zz = z + d * V(6, 3, 1, 1); g.Box(cx - V(3, 2, 0, 0), high, zz - V(1, 1, 0, 0), cx + V(3, 2, 1, 1), yw + V(3, 2, 1, 1), zz + V(2, 1, 1, 1), c); } g.Box(cx - (int)r, fl, z, cx - (int)r + 1, yw, z + 1, c); if (back != 0) Bar(g, cx + r - 0.5, yw + r * 0.3, z + 0.5, cx + back, B(3.5), z + 0.5, 1, c); }
            if (back != 0) for (int s = -1; s < 2; s += 2) { Bar(g, cx + top, high - p, cz + s * top, cx + back * 0.72, p / 2, cz + s * (foot + V(4, 2, 0, 0)), p, c); int bx = (int)(cx + back * 0.72), bz = cz + s * (foot + V(4, 2, 0, 0)), q = V(10, 5, 1, 1); g.Box(bx - q, 0, bz - q, bx + q, V(8, 4, 1, 1), bz + q, F); }
            int y2 = yw + (int)r + V(10, 5, 2, 1); for (int s = 0; s < 4; s++) { int px = cx + ((s & 1) == 0 ? -e : e - p), pz = cz + (s < 2 ? -e : e - p); g.Box(px, high, pz, px + p, y2, pz + p, c); } int o = V(8, 4, 1, 1); var p0 = new Plan(cx - e - o - 2, cz - e - o - 2, cx + e + o + 2, cz + e + o + 2); p0.Rect(cx - e, cz - e, cx + e, cz + e); p0.Hip(g, y2, o, Rows(0.55, V(4, 2, 1, 1)), V(4, 2, 2, 1), R); p0.Fill(g, y2 - V(4, 2, 1, 1), y2 + 1, -p, 0, c);
        }
        /// <summary>A bottle oven: a round brick cone with a narrow neck and iron hoops.</summary>
        void Kiln(double cx, double cz, double r, int high, int turn)
        {
            double Size(int y) { double k = y / (double)high; if (k < 0.3) return r * (1 - 0.05 * k / 0.3); if (k < 0.86) { double q = (k - 0.3) / 0.56; return r * (0.34 + 0.61 * (0.5 + 0.5 * Cos(PI * q))); } return r * (k > 0.95 ? 0.41 : 0.34); } int hoop = B(1.1); Cap(g, cx, cz, 0, high, 0, y => Size(y / V(2, 1, 1, 1) * V(2, 1, 1, 1)), Q > 1 ? 99 : V(12, 6, 3, 2), S, 0, 1, (an, y) => y < V(12, 6, 2, 1) ? F : y >= (int)(high * 0.95) ? T : y >= (int)(high * 0.86) && y < (int)(high * 0.86) + V(4, 2, 1, 0) ? T : S); int wn = 2 * V(11, 6, 1, 1), lim = (int)(high * 0.3) - V(13, 7, 2, 1); bool Gap(int y, double x, double z) { for (int s = 0; s < 4; s++) { double an = (s + turn) * PI / 2, half = s == 0 ? wn / 2 + V(5, 3, 1, 1) : V(11, 6, 2, 1); if (x * Sin(an) - z * Cos(an) > 0 && Abs(x * Cos(an) + z * Sin(an)) < half && y < lim + V(20, 10, 3, 2)) return true; } return false; }
            if (Q < 3) for (int y = hoop; y < high * 0.8; y += hoop) { double q = Size(y) + V(1.4, 1, 0.8, 0), th = V(3, 2, 1.4, 1); for (int x = (int)(cx - q) - 1; x <= cx + q; x++) for (int z = (int)(cz - q) - 1; z <= cz + q; z++) { double u = x + 0.5 - cx, v = z + 0.5 - cz, d = Sqrt(u * u + v * v); if (d <= q && d > q - th && !Gap(y, u, v)) g.Box(x, y, z, x + 1, y + V(3, 2, 1, 1), z + 1, B0); } }
            Drum(g, cx, cz, high - V(30, 15, 4, 2), high, Max(1, r * 0.22), 0, 0, 0);
            if (Q > 2) return; for (int s = 0; s < 4; s++) { var o = new Win { r = wn / 2.0, head = 2, h = Min(B(1.6), lim - wn / 2), back = V(8, 4, 1, 1), T = T, T2 = D, G = W2, S = T, glass = 1, step = Q == 0 ? new[] { -2, -2, -3 } : Q == 1 ? new[] { -1, -2 } : new[] { 0 }, inside = (u, y) => Q < 2 && ((int)(u + 50) % V(6, 3, 1, 1) == 0) ? 0 : 1 }; if (s != 0) { o.r = V(6, 3, 0.5, 0.5); o.h = V(5, 3, 1, 1); o.head = 2; } if (s != 0 && Q == 2 || o.h < V(5, 3, 1, 1) || o.h + (int)o.r > lim) continue; PutRound(g, cx, cz, r * 0.985, 0, (s + turn) * PI / 2, s == 0 ? V(12, 6, 2, 1) : V(16, 8, 3, 2), o, V(12, 6, 2, 1)); }
        }
        /// <summary>A steam boiler in its brick setting, its front at z0.</summary>
        void Boiler0(int cx, int y, int z0, int z1, int r)
        {
            int m = r + V(6, 3, 1, 1); g.Box(cx - m, y, z0 + V(6, 3, 1, 1), cx + m, y + r, z1, D); for (int x = -r; x < r; x++) for (int yy = 0; yy < 2 * r; yy++) { double u = x + 0.5, v = yy + 0.5 - r, d = Sqrt(u * u + v * v); if (d > r) continue; g.Box(cx + x, y + yy + V(4, 2, 0, 0), z0 + V(2, 1, 0, 0), cx + x + 1, y + yy + V(4, 2, 0, 0) + 1, z1, B0); if (d > r - V(3, 2, 0, 0) && Q < 2) g.Box(cx + x, y + yy + V(4, 2, 0, 0), z0, cx + x + 1, y + yy + V(4, 2, 0, 0) + 1, z0 + V(5, 3, 0, 0), B0); }
            if (Q > 1) { g.Box(cx - 1, y + 2 * r, z0 + 2, cx + 1, y + 2 * r + 1, z0 + 4, B0); return; } for (int s = -1; s < 2; s += 2) { int px = cx + s * r / 2, py = y + r - V(2, 1, 0, 0); double q = r * 0.36; for (int x = (int)-q - 1; x <= q; x++) for (int yy = (int)-q - 1; yy <= q; yy++) if (Sq(x + 0.5) + Sq(yy + 0.5) <= q * q) g.Box(px + x, py + yy, z0 - V(1, 0, 0, 0), px + x + 1, py + yy + 1, z0 + V(3, 1, 0, 0), D); } int dz = (z0 + z1) / 2, dr = Max(2, r / 3); Drum(g, cx, dz, y + 2 * r, y + 2 * r + r / 2 + V(4, 2, 0, 0), dr, 0, 0, B0); g.Box(cx - V(3, 2, 0, 0), y + 2 * r + r / 2, dz, cx + V(3, 2, 0, 0), y + 2 * r + r / 2 + V(6, 4, 0, 0), z1 + V(6, 3, 0, 0), B0);
        }
        /// <summary>A copper kettle on a brick ring with a pipe through the ceiling.</summary>
        void Kettle(double cx, double cz, int y, double r, int lid) { byte c = Mat(g, "Copper"); int b = (int)(r * 0.5); Drum(g, cx, cz, y, y + b, r, 0, 0, D); int h = (int)(r * 1.1); Cap(g, cx, cz, y + b, h, 0, yy => Max(V(4, 2, 1, 1), r * (yy < h * 0.35 ? 1 : Sqrt(Max(0, 1 - Sq((yy - h * 0.35) / (h * 0.66)))))), 99, c); if (lid > y + b + h) Drum(g, cx, cz, y + b + h - 1, lid, V(4, 2, 1, 1), 0, 0, c); }
        /// <summary>A bridge crane on rails inside a hall from z0 to z1.</summary>
        void Crane(int x0, int x1, int z0, int z1, int y, int at)
        {
            int p = V(8, 4, 2, 1), q = V(6, 3, 1, 1); g.Box(x0, y - p, z0, x0 + q, y, z1, B0); g.Box(x1 - q, y - p, z0, x1, y, z1, B0); g.Box(x0, y, at - V(10, 5, 2, 1), x1, y + p, at - V(6, 3, 1, 0), B0); g.Box(x0, y, at + V(6, 3, 1, 0), x1, y + p, at + V(10, 5, 2, 1), B0); int cx = x0 + (x1 - x0) * 2 / 5; g.Box(cx - V(12, 6, 2, 1), y + p, at - V(10, 5, 2, 1), cx + V(12, 6, 2, 1), y + p + V(8, 4, 1, 1), at + V(10, 5, 2, 1), W2); Load(g, cx, at, fl + B(1), y + p, 0);
        }
        // ---- the front: gate, platform, hoist, sign ----
        sealed class Way { public Body b; public int gate = -1, wide = 2, d0 = -1, d1 = -1, hoist = -1, top; public bool rich; }
        readonly List<Way> ways = new List<Way>();
        /// <summary>Leaves the bays of the front free for the gate, the platform and the hoist, which are drawn later.</summary>
        void Plan0(Way q)
        {
            var b = q.b; if (q.hoist >= 0) b.sign = false; var was = b.row; b.row = (s, i, j) => s == 0 && (i == 0 && (j == q.gate || j >= q.d0 && j < q.d1) || i > 0 && j == q.hoist) ? null : was(s, i, j); ways.Add(q);
        }
        /// <summary>The place (twice its middle) and width of an opening in a bay. At full size it is whole blocks wide and stands on the grid of blocks, so that a door of the game fits.</summary>
        void Fit(Body b, int j, int want, out int c, out int n)
        {
            int mid = Mid(b.L, b.n, j), room = Edge(b.L, b.n, j + 1) - Edge(b.L, b.n, j) - V(10, 6, 2, 1), best = int.MaxValue; c = mid; n = Max(1, Min(want * U, room)); if (((n ^ c) & 1) == 1) n += n > 1 ? -1 : 1; if (Q > 0) return; for (int k = want; k > 0; k--) { int m = k * U, e = 2 * U * (int)Round((mid - m) / (2.0 * U)) + m, off = Abs(e - mid) + (want - k) * 6 + (m > room ? 1000 : 0); if (off < best) { best = off; c = e; n = m; } }
        }
        /// <summary>The sign on the front of the ground floor, between the windows (or the gate) and what is above them.</summary>
        void Board(Body b, int j, int room)
        {
            Use(b); int ns = b.ys.Length - 1, lo = 0; var r = b.row(0, 0, Max(0, j - 1)) ?? b.row(0, 0, Min(b.n - 1, j + 1)); if (r != null) { int y = Max((b.low ? 0 : b.ys[0]) + Max(1, B(r.sill)), yp + V(6, 3, 2, 1)); lo = Min(y + B(r.high), b.ys[1] - V(8, 4, 1, 1)) + V(5, 3, 1, 0); } foreach (var q in ways) if (q.b == b) lo = Max(lo, q.top); int hi = ns > 1 ? b.ys[1] + B(0.8) - V(2, 1, 0, 0) : hn - V(20, 10, 3, 1); Name0(g, Mid(b.L, b.n, j), lo + V(2, 1, 0, 0), room, true, hi - lo - V(4, 2, 0, 0));
        }
        void Fronts()
        {
            foreach (var q in ways)
            {
                var b = q.b; Use(b); var w = g; int ns = b.ys.Length - 1, pl = V(16, 8, 4, 2); if (q.d1 > q.d0 && q.d0 >= 0)
                {
                    int x0 = Edge(b.L, b.n, q.d0) + V(4, 2, 0, 0), x1 = Edge(b.L, b.n, q.d1) - V(4, 2, 0, 0), top = b.low ? pl : fl, lid = Min(top + B(2.7), (ns > 1 ? b.ys[1] : hn) - V(22, 11, 5, 3)); for (int j = q.d0; j < q.d1; j++) if (j != q.gate || b.low == false) { Fit(b, j, 2, out int c, out int dn); if (dn < V(12, 6, 2, 1)) continue; w.Box((c - dn) / 2 - V(2, 1, 0, 0), top, -V(9, 5, 2, 1), (c + dn) / 2 + V(2, 1, 0, 0), yp + V(4, 2, 1, 1), 0, 0); LoadDoor(w, c, top, dn, Min(B(2), lid - top - V(8, 4, 1, 1))); }
                    Dock(w, x0, x1, B(2.5), top, lid, true); q.top = lid + V(20, 10, 4, 2);
                }
                if (q.gate >= 0 && !(q.gate >= q.d0 && q.gate < q.d1))
                {
                    Fit(b, q.gate, q.wide, out int c, out int wide); int high = B(q.wide > 2 ? 2.5 : 2), lim = (ns > 1 ? b.ys[1] : hn) - V(12, 6, 2, 1); int head = high + fl + Rise(2, wide / 2.0, 0) + V(6, 3, 1, 1) <= lim ? 2 : 1; if (b.low) Gate(w, c, wide, high, head); else { w.Box((c - wide) / 2, fl, -V(9, 5, 2, 1), (c + wide) / 2, yp + V(4, 2, 1, 1), 0, 0); Door(w, c, fl, wide, Min(high, lim - fl - V(10, 5, 2, 1)), head, 1, t, 4, true, true); }
                    int topY0 = fl + high + (head == 2 ? Rise(2, wide / 2.0, 0) : Rise(1, wide / 2.0, 0) + V(3, 2, 1, 0)) + V(8, 4, 1, 1); q.top = Max(q.top, topY0); if (q.rich && topY0 + V(12, 6, 2, 1) < lim) { Porch0(w, c, wide, topY0); q.top = topY0 + V(5, 3, 1, 1) + (int)((wide + V(28, 14, 4, 2)) * 0.26) + V(5, 3, 1, 1); } if (!b.low) { if (b.foot > 1) { TwinSteps(w, c, wide + B(1), fl, B(1.6), F); Under0(w, c, wide + B(1), fl, B(1.6)); } else Steps(w, c, wide + B(1), fl / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), V(8, 5, 2, 1), V(10, 5, 2, 1), F); }
                    if (winKind == 6 && !b.bare) Great(w, c, topY0 + V(14, 7, 2, 1), Edge(b.L, b.n, q.gate + 1) - Edge(b.L, b.n, q.gate), hn - V(24, 12, 4, 2));
                }
                if (q.hoist >= 0) Hoists(q);
            }
        }
        /// <summary>Arches in the wall under a double flight of steps, lower to both sides.</summary>
        void Under0(Pen w, int cx2, int landing, int high, int deep)
        {
            if (Q > 2) return; int z = deep + V(5, 3, 1, 1), one = V(26, 13, 5, 3), m = (landing + 2 * high) / 2 / one; for (int i = -m; i <= m; i++) { int c = cx2 + 2 * i * one, far = Max(0, Abs(i) * one - landing / 2 + V(9, 5, 2, 1)), top = high - far - V(12, 6, 2, 1), n = i == 0 ? Min(landing - V(16, 8, 2, 1), V(28, 14, 4, 2)) : V(14, 7, 3, 1); if (((n ^ c) & 1) == 1) n--; if (n < 1) continue; int up = Rise(2, n / 2.0, (n & 1) == 0 ? 0.5 : 0); if (top - up < V(6, 3, 1, 1)) continue; var q = new Win { r = n / 2.0, head = Q > 1 ? 0 : 2, h = top - (Q > 1 ? 0 : up), back = V(8, 4, 1, 1), inside = (u, y) => 0, T = F, T2 = F, M = F, step = Q == 0 ? new[] { -1, -1, -1 } : Q == 1 ? new[] { -1 } : new int[0] }; Put(w.At(0, 0, -z), c, V(3, 2, 0, 0), q, V(8, 4, 1, 1)); }
        }
        /// <summary>A small roof of stone on brackets over a door.</summary>
        void Porch0(Pen w, int cx2, int wide, int y) { int a = (cx2 - wide) / 2 - V(14, 7, 2, 1), b = (cx2 + wide) / 2 + V(14, 7, 2, 1), dp = V(12, 6, 2, 1); for (int s = 0; s < 2; s++) { int x = s == 0 ? a + V(3, 2, 0, 0) : b - V(9, 5, 1, 1); for (int k = 0; k < V(4, 3, 1, 1); k++) w.Box(x, y - (k + 1) * V(4, 3, 2, 1), -(dp - k * V(3, 2, 1, 1)), x + V(6, 3, 1, 1), y - k * V(4, 3, 2, 1), 0, T); } w.Box(a, y, -dp - V(2, 1, 0, 0), b, y + V(5, 3, 1, 1), 0, T); Triangle(w, a - V(2, 1, 0, 0), b + V(2, 1, 0, 0), y + V(5, 3, 1, 1), -dp - V(3, 2, 0, 0), 0, (int)((b - a) * 0.26), false); }
        void Hoists(Way q)
        {
            var b = q.b; var w = g; int ns = b.ys.Length - 1, gap = Edge(b.L, b.n, q.hoist + 1) - Edge(b.L, b.n, q.hoist); Fit(b, q.hoist, 2, out int c, out int dn); if (dn < V(12, 6, 2, 1)) return; for (int i = 1; i < ns; i++) LoadDoor(w, c, b.ys[i], dn, Min(B(2), b.ys[i + 1] - b.ys[i] - V(26, 13, 6, 3))); int cw = Min(gap, B(2.6)), low = b.low || q.d1 > q.d0 ? V(16, 8, 4, 2) + B(ns > 1 ? 3.4 : 3) : fl + B(3.4); bool gabled = b.roof == 2 && 2 * Abs(c - b.L) < gap; int y = gabled ? hn + V(6, 3, 1, 1) : hn - B(2.6); if (gabled && rows(b.L / 2) < B(3.6)) y = hn - B(1); if (y < B(3.3)) return; Lucam(w, c, y, cw, B(2.2), B(1.6), low);
        }
        /// <summary>A raised piece of the parapet with the sign on it.</summary>
        void Attic(Body b, int cx2, int wide) { if (text.Length == 0 || Q > 2) return; Use(b); int k = Letters(text)[0].Length; if (k == 0) return; int s = Min(V(3, 2, 1, 1), Max(1, (wide - V(16, 8, 4, 2)) / (k + 4))), need = (k + 4) * s + V(20, 10, 4, 2); if (need > wide) return; if (((need ^ cx2) & 1) == 1) need++; int a = (cx2 - need) / 2, e = a + need, hh = 7 * s + V(34, 17, 7, 4), y = hn, th = V(8, 4, 1, 1); g.Box(a, y, 0, e, y + hh, th, S); g.Box(a, y + hh, -V(2, 1, 0, 0), e, y + hh + V(4, 2, 1, 1), th + V(1, 1, 0, 0), T); Triangle(g, a + V(8, 4, 1, 1), e - V(8, 4, 1, 1), y + hh + V(4, 2, 1, 1), 0, th, (int)(need * 0.13), false); for (int i = 0; i < 2; i++) { int x = i == 0 ? a - V(4, 2, 1, 1) : e - V(8, 4, 1, 1); g.Box(x, y, -V(3, 2, 0, 0), x + V(12, 6, 2, 2), y + hh + V(6, 3, 1, 1), th + V(3, 2, 0, 0), S); g.Box(x - V(1, 1, 0, 0), y + hh + V(6, 3, 1, 1), -V(4, 3, 0, 0), x + V(13, 7, 2, 2), y + hh + V(10, 5, 2, 2), th + V(4, 3, 0, 0), T); if (Q < 2) Ballat(2 * x + V(12, 6, 0, 0), th, y + hh + V(10, 5, 0, 0), V(4, 2, 0, 0), T); } Name0(g, cx2, y + V(16, 8, 4, 2), need - V(12, 6, 2, 1), true); }
        /// <summary>A paved yard under what stands apart.</summary>
        void Yard(int x0, int z0, int x1, int z1) { g = home; int h = V(2, 1, 1, 1); for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) if (g.Get(x, 0, z) == 0) g.Box(x, 0, z, x + 1, h, z + 1, P); }
        // ---- a tower beside or behind the main building ----
        Body tower;
        void AddTower(Body m, int size, double more, int bays = 2)
        {
            if (towerAt < 1) return; int x = towerAt == 1 ? m.x - B(size) : towerAt == 2 ? m.x + m.L : m.x + (m.L - B(size)) / 2, z = towerAt == 3 ? m.z + m.Z : m.z - U; if (towerAt == 3 && ((m.L / U ^ size) & 1) == 1) x = m.x + (m.L / U - size) / 2 * U; var st = new List<double>(); int ns = m.ys.Length - 1; for (int i = 0; i < ns; i++) st.Add((m.ys[i + 1] - (i == 0 && m.low ? 0 : m.ys[i])) / (double)U * 100 / a["high"]); double top = Max(3, more * tall); while (top > 6) { st.Add(4); top -= 4; } st.Add(top); tower = Make(x, z, bays, size / (double)bays, size, st.ToArray(), 20, m.foot, m.low); tower.bare = topKind != 1 && topKind != 3; tower.corn = topKind == 1 ? Max(3, m.corn) : m.corn; tower.pier = m.pier == 1 ? 2 : m.pier;
        }
        void TowerTop() { if (tower != null) TopOf(tower, topKind); }
        /// <summary>Chimneys behind the main building with a flue to each.</summary>
        void Behind(Body m, double high, double r, int back = 0)
        {
            if (count < 1) return; int z = m.z + m.Z + (back > 0 ? back : B(2) + (int)(B(r) * 1.3)); double step = Min(B(5), m.L / (double)Max(1, count)); if (towerAt == 3) step = Max(step, B(6)); int x = m.x + (count == 1 ? (int)(m.L * 0.74) : m.L / 2); g = home; Stacks0(x, z, step, false, 0, B(high), B(r), true); if (kind == 11) return; int mm = Min(count, 5); for (int i = 0; i < mm; i++) { int cx = (int)Round(x + (i - (mm - 1) / 2.0) * step), hw = V(10, 5, 2, 1); for (int zz = m.z + m.Z; zz < z; zz++) for (int xx = cx - hw; xx < cx + hw; xx++) if (g.Get(xx, V(16, 8, 3, 2), zz) == 0) g.Box(xx, 0, zz, xx + 1, V(20, 10, 4, 2) - (Abs(xx + 0.5 - cx) > hw * 0.6 ? V(4, 2, 1, 1) : 0), zz + 1, S); }
        }
        // ---- the kinds ----
        void Draw() { Raise0(); foreach (var b in bodies) Edges(b); Roofs(); Faces(); Fronts(); }
        void Edges(Body b) { Use(b); var p = Outline(b); int ns = b.ys.Length - 1; for (int i = 1; i < ns; i++) if (winKind != 6) Course(p, b.ys[i], 0, T); if (!b.bare) Course(p, hn, b.corn == 1 ? 0 : b.corn == 2 ? 4 : b.corn == 3 ? 3 : 2, T); }
        void Rooms(Body b, int posts = -1) { if (a["inside"] == 2) return; Use(b); var y = (int[])b.ys.Clone(); if (y.Length > 2) { var q = new int[y.Length - 1]; Array.Copy(y, q, q.Length); Floors(t, t, b.L - t, b.Z - t, q, true, posts < 0 ? (b.Z > B(7) ? b.n : 0) : posts, true); } }
        bool Machines => a["inside"] == 0;
        /// <summary>How high the roof is over a place of a building.</summary>
        int RoofAt(Body b, int x, int z) { int dx = Min(x, b.L - 1 - x) + over, dz = Min(z, b.Z - 1 - z) + over; bool wide = b.L >= b.Z; return b.rows == null || b.roof == 0 || b.roof > 3 && b.roof != 7 ? 0 : b.rows(b.roof == 3 ? Min(dx, dz) : b.roof == 1 || b.roof == 7 && wide ? dz : dx); }
        /// <summary>The height of the ridge above the walls.</summary>
        int Ridge(Body b) { int small = Min(b.L, b.Z) / 2 + over; return b.roof == 0 || b.roof > 7 || b.rows == null ? 0 : b.roof == 4 || b.roof == 5 ? B(3) : b.roof == 1 ? b.rows(b.Z / 2 + over) : b.roof == 2 ? b.rows(b.L / 2 + over) : b.rows(small) + (b.roof == 6 ? B(3) : 0); }
        /// <summary>Chimneys that stand on the roof of a building: nothing of them hangs down inside.</summary>
        void Stacks1(Body b, double x, double z, double step, bool alongZ, int y1, double r)
        {
            Use(b); int y0 = hn - V(4, 2, 1, 1), m = Min(count, 5), th = V(6, 3, 2, 1), e = (int)r + 2; Stacks0(x, z, step, alongZ, y0, y1, r, false); for (int i = 0; i < m; i++) { double k = (i - (m - 1) / 2.0) * step; int cx = (int)Round(alongZ ? x : x + k), cz = (int)Round(alongZ ? z + k : z); int gt = V(12, 6, 3, 2); for (int xx = Max(gt, cx - e); xx < Min(b.L - gt, cx + e); xx++) for (int zz = Max(gt, cz - e); zz < Min(b.Z - gt, cz + e); zz++) { int top = hn + RoofAt(b, xx, zz) - th, low = xx < t || zz < t || xx >= b.L - t || zz >= b.Z - t ? hn : y0; if (top > low) g.Box(xx, low, zz, xx + 1, top, zz + 1, 0); } }
        }
        /// <summary>Things in rows over the floor of a room at height y; one: draws a thing with its middle at x, z.</summary>
        void Lines(Body b, int y, double stepX, double stepZ, double front, int half, int deep, int high, Action<int, int, int> one)
        {
            int x0 = t + V(8, 4, 1, 1), x1 = b.L - t - V(8, 4, 1, 1), z0 = t + B(front), z1 = b.Z - t - B(1.8), nx = Max(1, (int)((x1 - x0) / (stepX * U))), nz = Max(1, (int)((z1 - z0) / (stepZ * U))); if (z1 - z0 < 2 * deep || x1 - x0 < 2 * half) return; for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { int cx = x0 + Mid(x1 - x0, nx, i) / 2, c0 = z0 + Mid(z1 - z0, nz, j) / 2; bool free = false; for (int o = 0; o < stepZ * U && !free; o++) { int cz = c0 + ((o & 1) == 0 ? o / 2 : -(o + 1) / 2); if (cz - deep < z0 - B(0.5) || cz + deep > z1 + B(0.5)) continue; free = true; if (y == b.ys[0]) foreach (var q in ways) if (q.b == b && q.gate >= 0 && Abs(cx - Mid(b.L, b.n, q.gate) / 2) < B(1.6) + half / 2 && cz - deep < t + B(3)) free = false; for (int k = 0; k < 27 && free; k++) free = g.Get(cx + (k % 3 - 1) * half, y + k / 9 * (high / 2), cz + (k / 3 % 3 - 1) * deep) == 0; if (free) one(cx, cz, i + 3 * j); } }
        }
        /// <summary>A loom: a frame of beams, threads between two rollers and cloth.</summary>
        void Loom(int cx, int cz, int y)
        {
            byte cloth = Mat(g, "Plaster"); int w = V(14, 7, 2, 1), d = V(10, 5, 1, 1), h = V(22, 11, 3, 2), p = V(3, 2, 1, 1); if (Q > 1) { g.Box(cx - w, y, cz - d, cx + w, y + 1, cz + d, W2); g.Box(cx - w, y + 1, cz - d, cx + w, y + h, cz - d + 1, W2); if (Q == 2) g.Box(cx - w + 1, y + 1, cz, cx + w - 1, y + 2, cz + d, cloth); return; }
            for (int s = 0; s < 4; s++) { int px = (s & 1) == 0 ? cx - w : cx + w - p, pz = s < 2 ? cz - d : cz + d - p; g.Box(px, y, pz, px + p, y + (s < 2 ? h : h / 2 + p), pz + p, W2); } for (int e = 0; e < 2; e++) { int px = e == 0 ? cx - w : cx + w - p; g.Box(px, y + h / 2, cz - d, px + p, y + h / 2 + p, cz + d, W2); g.Box(px, y + V(3, 1, 0, 0), cz - d, px + p, y + V(5, 3, 0, 0), cz + d, W2); } g.Box(cx - w, y + h - p, cz - d, cx + w, y + h, cz - d + p, W2); g.Box(cx - w + p, y + h / 2 - V(1, 0, 0, 0), cz + d - V(5, 3, 0, 0), cx + w - p, y + h / 2 + V(4, 2, 0, 0), cz + d - V(1, 1, 0, 0), cloth); g.Box(cx - w + p, y + h / 2, cz - d + V(1, 0, 0, 0), cx + w - p, y + h / 2 + V(4, 2, 0, 0), cz - d + V(5, 3, 0, 0), D); for (int x = cx - w + p; x < cx + w - p; x += 2) g.Box(x, y + h / 2 + V(2, 1, 0, 0), cz - d + V(4, 2, 0, 0), x + 1, y + h / 2 + V(3, 2, 0, 0), cz + d - V(4, 2, 0, 0), cloth); g.Box(cx - w + p, y + h / 2 + V(2, 1, 0, 0), cz + V(2, 1, 0, 0), cx + w - p, y + h / 2 + V(3, 2, 0, 0), cz + d - V(4, 2, 0, 0), cloth); g.Box(cx - w, y + h / 2 + V(2, 1, 0, 0), cz - V(1, 1, 0, 0), cx + w, y + h / 2 + V(8, 4, 0, 0), cz + V(1, 0, 0, 0), W);
        }
        /// <summary>A crate, a barrel or sacks.</summary>
        void Goods(int cx, int cz, int y, int what)
        {
            int s = V(8, 4, 1, 1); if (what % 3 == 0) { g.Box(cx - s, y, cz - s, cx + s, y + 2 * s, cz + s, W); if (Q < 2) { int p = V(2, 1, 0, 0); for (int k = 0; k < 4; k++) { int a0 = (k & 1) == 0 ? -s : s - p, c0 = k < 2 ? -s : s - p; g.Box(cx + a0, y, cz + c0, cx + a0 + p, y + 2 * s, cz + c0 + p, W2); g.Box(cx - s, y + ((k & 1) == 0 ? 0 : 2 * s - p), cz + c0, cx + s, y + ((k & 1) == 0 ? p : 2 * s), cz + c0 + p, W2); g.Box(cx + c0, y + ((k & 1) == 0 ? 0 : 2 * s - p), cz - s, cx + c0 + p, y + ((k & 1) == 0 ? p : 2 * s), cz + s, W2); } } if (what % 2 == 1 && Q < 2) { int q = V(5, 3, 0, 0); g.Box(cx - q, y + 2 * s, cz - q, cx + q, y + 2 * s + 2 * q, cz + q, W2); } }
            else if (what % 3 == 1) { int h = V(18, 9, 3, 2); double r = V(7, 3.6, 1, 1); for (int yy = 0; yy < h; yy++) { double k = (yy + 0.5) / h, q = Q < 2 ? r * (0.84 + 0.18 * Sin(PI * k)) : r; int e = Min(yy, h - 1 - yy); Drum(g, cx, cz, y + yy, y + yy + 1, q, 0, 0, Q < 2 && (e == V(2, 1, 0, 0) || e == V(6, 3, 0, 0)) ? B0 : W2); } }
            else { byte c = Mat(g, "TanBrick"); int n = V(3, 3, 1, 1), h = V(6, 3, 1, 1); for (int i = 0; i < n; i++) { int o = i == 2 ? 0 : (i * 2 - 1) * V(6, 3, 0, 0), y0 = y + (i == 2 ? h : 0), q = V(6, 3, 1, 1); g.Box(cx + o - q, y0, cz - s, cx + o + q, y0 + h, cz + s, c); if (Q < 1) { g.Box(cx + o - q, y0 + h - 1, cz - s, cx + o - q + 1, y0 + h, cz + s, 0); g.Box(cx + o + q - 1, y0 + h - 1, cz - s, cx + o + q, y0 + h, cz + s, 0); } } }
        }
        /// <summary>Goods on every floor of a building.</summary>
        void Stock(Body b, int from) { if (!Machines || Q > 2) return; Use(b); for (int i = from; i < b.ys.Length - 1; i++) { int k = i; Lines(b, b.ys[i], 2.2, 2.2, 1.6, V(9, 5, 1, 1), V(9, 5, 1, 1), V(18, 9, 3, 2), (x, z, n) => { if (Hash01(x, z, k) < 0.72) Goods(x, z, b.ys[k], (int)(Hash01(z, k, x) * 97)); }); } }
        void Looms(Body b, int from, int to) { if (!Machines || Q > 2) return; Use(b); for (int i = from; i < to; i++) { int k = i; Lines(b, b.ys[i], 2.7, 2.1, b.Z < B(11) ? 1.3 : 2, V(15, 8, 2, 1), V(11, 6, 1, 1), V(24, 12, 3, 2), (x, z, n) => Loom(x, z, b.ys[k])); } }
        /// <summary>A small steam engine on the rails, its front at z0; y: the top of the rails.</summary>
        void Loco(int cx, int z0, int y)
        {
            if (Q > 2) return; int N(double v) => Max(1, (int)Round(v * U / 16)); byte black = Mat(g, "BlackBronze"), red = Mat(g, "RedBrick"), shine = Mat(g, "Copper"); int hw = N(11), len = N(96); g.Box(cx - hw, y + N(10), z0, cx + hw, y + N(14), z0 + len, black); g.Box(cx - N(13), y + N(9), z0 - N(3), cx + N(13), y + N(15), z0, red); g.Box(cx - N(13), y + N(9), z0 + len, cx + N(13), y + N(15), z0 + len + N(3), red); for (int s = -1; s < 2; s += 2) for (int e = 0; e < 2; e++) { int bz = e == 0 ? z0 - N(3) - N(3) : z0 + len + N(3), bx = cx + s * N(8); g.Box(bx - N(2), y + N(10), bz, bx + N(2), y + N(14), bz + N(3), B0); }
            var w = g.At(cx, 0, 0, 1); for (int s = -1; s < 2; s += 2) { int a0 = s < 0 ? -N(15) : N(11), b1 = a0 + N(4); for (int i = 0; i < 3; i++) { double zz = z0 + N(34) + i * N(20), r = Max(1.5, 9.0 * U / 16); Wheel0(w, -zz, y + r, a0, b1, r, red); if (Q < 2) { Wheel0(w, -zz, y + r, s < 0 ? a0 : b1 - 1, s < 0 ? a0 + 1 : b1, r - V(2, 1, 0, 0), black); for (int q = 0; q < 4; q++) { double an = q * PI / 4; for (double d = -r + 1; d < r - 1; d += 0.5) w.Box((int)Floor(-zz + d * Sin(an)), y + (int)Floor(r + d * Cos(an)), s < 0 ? a0 : b1 - 1, (int)Floor(-zz + d * Sin(an)) + 1, y + (int)Floor(r + d * Cos(an)) + 1, s < 0 ? a0 + 1 : b1, red); } } } { double zz = z0 + N(14), r = Max(1, 5.5 * U / 16); Wheel0(w, -zz, y + r, a0, b1, r, red); g.Box(cx + a0, y + (int)r, z0 + N(12), cx + b1, y + N(12), z0 + N(16), black); } if (Q < 2) g.Box(s < 0 ? cx + a0 - 1 : cx + b1, y + N(8), z0 + N(20), s < 0 ? cx + a0 : cx + b1 + 1, y + N(11), z0 + N(76), B0); g.Box(s < 0 ? cx - N(16) : cx + N(9), y + N(8), z0 + N(8), s < 0 ? cx - N(9) : cx + N(16), y + N(15), z0 + N(22), black); }
            double R0 = 10.5 * U / 16, cy = y + N(13) + R0; for (int x = (int)-R0 - 1; x <= R0; x++) for (int yy = (int)(cy - R0) - 1; yy <= cy + R0; yy++) if (Sq(x + 0.5) + Sq(yy + 0.5 - cy) <= R0 * R0) { g.Box(cx + x, yy, z0 + N(6), cx + x + 1, yy + 1, z0 + N(68), black); if (Q < 2) foreach (int bz in new[] { 22, 40, 58 }) if (Sq(x + 0.5) + Sq(yy + 0.5 - cy) > Sq(R0 - 2)) g.Box(cx + x, yy, z0 + N(bz), cx + x + 1, yy + 1, z0 + N(bz) + V(2, 1, 0, 0), shine); }
            int top = (int)(cy + R0) - 1; double st = Max(1, 3.0 * U / 16); Drum(g, cx, z0 + N(13), top - 1, top + N(16), st, 0, 0, black); Drum(g, cx, z0 + N(13), top + N(16), top + N(19), st + N(2), 0, 0, shine); Drum(g, cx, z0 + N(34), top - 1, top + N(7), Max(1, 5.0 * U / 16), 0, 0, shine); if (Q < 2) Drum(g, cx, z0 + N(34), top + N(7), top + N(9), Max(1, 3.0 * U / 16), 0, 0, shine); Drum(g, cx, z0 + N(52), top - 1, top + N(5), Max(1, 4.0 * U / 16), 0, 0, black); g.Box(cx - N(2.5), top - N(1), z0 + N(3), cx + N(2.5), top + N(5), z0 + N(8), Mat(g, "Gold"));
            int c0 = z0 + N(66), c1 = z0 + N(94), cw = N(14), ch = y + N(46), th = N(2); g.Box(cx - cw, y + N(14), c0, cx + cw, ch, c1, black); g.Box(cx - cw + th, y + N(16), c0 + th, cx + cw - th, ch, c1 + 1, 0); for (int s = 0; s < 2; s++) g.Box(s == 0 ? cx - cw - 1 : cx + cw - th, y + N(30), c0 + N(7), s == 0 ? cx - cw + th : cx + cw + 1, y + N(41), c1 - N(5), 0); g.Box(cx - N(10), y + N(36), c0 - 1, cx + N(10), y + N(42), c0 + th, G); for (int x = -cw - N(2); x < cw + N(2); x++) { int up = (int)(N(4) * (1 - Sq((x + 0.5) / (cw + N(2))))); g.Box(cx + x, ch, c0 - N(3), cx + x + 1, ch + 1 + up, c1 + N(3), red); }
        }
        /// <summary>Millstones with a hopper and the gear that turns them.</summary>
        void Stones(Body b, int side, int cz, int cy)
        {
            if (!Machines || Q > 2) return; Use(b); var home2 = g; if (side == 1) g = g.At(b.L, 0, 0, 0, true); byte stone = Mat(g, "Granite"); int cx = B(3.2), r = B(0.85), h = V(9, 5, 1, 1), lid = b.ys[1] - V(10, 5, 1, 1), ax = V(4, 2, 1, 1); g.Box(0, cy - ax, cz - ax, B(1.9), cy + ax, cz + ax, W2); double gr = Min(B(1.2), cy - fl - 1); if (gr > 1) Pulley(g.At(0, 0, 0, 1).At(0, 0, 0), -cz, cy, B(1.4) - V(2, 1, 1, 1), B(1.4) + V(3, 1, 0, 0), gr, 8);
            g.Box(cx - r, fl, cz - r, cx + r, fl + V(6, 3, 1, 1), cz + r, W2); int y = fl + V(6, 3, 1, 1); Drum(g, cx, cz, y, y + h, r, 0, 0, stone); Drum(g, cx, cz, y + h, y + h + V(2, 1, 0, 0), V(8, 4, 1, 1), 0, 0, B0); Drum(g, cx, cz, y + h + V(2, 1, 0, 0), y + 2 * h + V(2, 1, 0, 0), r, 0, 0, stone); y += 2 * h + V(2, 1, 0, 0); if (Q < 2) for (int k = 0; k < V(10, 5, 0, 0); k++) { int q = V(3, 2, 0, 0) + k * V(1, 1, 0, 0); g.Box(cx - q, y + k, cz - q, cx + q, y + k + 1, cz + q, W); } if (lid > y) g.Box(cx - ax / 2 - 1, y, cz - ax / 2 - 1, cx + ax / 2 + 1, lid + V(6, 3, 0, 0), cz + ax / 2 + 1, W2); g = home2;
        }
        public void Build()
        {
            Setup(); int n = Bays; double bw2 = BayWide; var st = Storeys(); switch (kind)
            {
                case 0: Complex(n, bw2, st); break; case 1: Boilers(n, bw2, st); break; case 9: WaterTower(st); break; case 10: Pottery(n, bw2, st); break; case 11: Pit(n, bw2, st); break; case 12: Gas(n, st); break; case 13: WaterMill(n, bw2, st); break; case 14: Motor(n, bw2, st); break; case 15: Kraft(n, bw2, st); break; case 4: Store(n, bw2, st); break; case 8: Sheds(n, bw2, st); break; case 5: Brew(n, bw2, st); break; case 6: Turbines(n, bw2, st); break; case 7: Foundry(n, bw2, st); break; case 2: Weaving(n, bw2, st); break; default: Mill(n, bw2, st); break;
            }
        }
        void Complex(int n, double wide, double[] st)
        {
            var o = Make(0, 0, n, wide, Deep(), st, roof, foot); int hall = B(9), z1 = B(1); var h = Make(o.L, z1, 3, 3, Deep() + 4, new[] { Max(6, st[0] * st.Length - 1) }, 5, foot); h.teeth = Max(2, (Deep() + 4) / 3); h.slope = 0.5; var bo = Make(o.L + h.L, -z1, 3, 3, Deep() + 7, new[] { Max(8, st[0] * st.Length + 2) }, 2, foot); bo.slope = 1.15; bo.gk = gk; bo.sign = false; bo.row = (s, i, j) => null; h.row = (s, i, j) => s == 1 || s == 3 ? null : new Row { head = 0, wide = 1.2, high = 2.4, sill = 1.2, frame = 0, rows = 4, hood = 8 }; Body tw = null; if (towerAt == 1 || towerAt == 2) { int ts = 5; tw = Make(towerAt == 1 ? -B(3 + ts) : o.L + h.L + bo.L + B(3), 0, 2, 2.5, ts, Fill0(st, 1 + (tall > 1.3 ? 1 : 0)), 20, foot); tw.bare = topKind != 1 && topKind != 3; }
            Plan0(new Way { b = o, gate = n / 2, wide = 2, rich = true, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 3) : -1, hoist = hoist ? Max(0, n / 2 - 2) : -1 }); Draw(); if (tw != null) { TopOf(tw, topKind); Passage(towerAt == 1 ? tw.L + tw.x : o.L + h.L + bo.L, towerAt == 1 ? 0 : tw.x, B(1), B(4), o.ys[Min(1, st.Length - 1)], Min(o.ys[Min(1, st.Length - 1)] + B(3), o.hn)); }
            Use(bo); int c = bo.L; Great(g, c, fl + B(1), (int)(bo.L * 0.5), hn + B(1.4), 2, true); for (int s = 2; s < (towerAt != 2 ? 4 : 3); s++) { int len = s == 3 ? bo.Z : bo.L, k = s == 3 ? bo.ks : bo.n; for (int j = 0; j < k; j++) Great(Face(g, 0, 0, bo.L, bo.Z, s), Mid(len, k, j), fl + B(1), Edge(len, k, j + 1) - Edge(len, k, j), hn - V(24, 12, 4, 2)); } int top = Ridge(bo); Stacks1(bo, bo.L * 0.76, bo.Z * 0.52, Min(B(3.4), bo.Z * 0.9 / Max(1, count)), true, hn + top + B(4.5), B(1.05)); Looms(h, 0, 1); if (roof == 0) Attic(o, o.L, (int)(o.L * 0.9)); Rooms(o); Rooms(h, 0); if (tw != null) Rooms(tw, 0); if (Machines) { Use(bo); for (int i = 0; i < 3; i++) Boiler0((int)(bo.L * (0.22 + 0.28 * i)), fl, B(4), bo.Z - B(2), B(0.95)); Use(h); if (Q < 3) for (int i = 1; i < 3; i++) Column(g, Edge(h.L, 3, i), h.Z / 2.0, fl, hn + 1, V(5, 3, 1.5, 1), 0, B0); } Doors2(o, h); Doors2(h, bo);
        }
        /// <summary>An open way between two buildings that touch side by side.</summary>
        void Doors2(Body l, Body r) { int z0 = Max(l.z, r.z) + B(3), wide = 2 * U, y = Max(l.fl, r.fl); if (Q > 2 || z0 + wide > Min(l.z + l.Z, r.z + r.Z)) return; g = home; g.Box(l.x + l.L - t, y, z0, l.x + l.L + t, y + B(2.5), z0 + wide, 0); }
        double[] Fill0(double[] st, int more) { var r = new double[st.Length + more]; for (int i = 0; i < r.Length; i++) r[i] = st[Min(i, st.Length - 1)]; return r; }
        /// <summary>A roofed passage on an arch between two houses.</summary>
        void Passage(int x0, int x1, int z0, int z1, int y0, int y1)
        {
            g = home; int n = x1 - x0, d = z1 - z0, th = Max(1, t * 2 / 3), slab = V(10, 5, 2, 1); if (n < 3) return; g.Box(x0, 0, z0, x1, y1, z1, S); int gap = n - V(12, 6, 2, 2); if ((gap ^ n) % 2 != 0) gap--; int spring = Max(V(20, 10, 4, 2), y0 - slab - V(8, 4, 1, 1) - Rise(2, gap / 2.0, 0)); var o = new Win { r = gap / 2.0, head = 2, h = spring, back = 1, T = T, T2 = D, S = T, inside = (u, y) => 0, step = Q == 0 ? new[] { -1, -1, -2, -2 } : Q == 1 ? new[] { -1, -1 } : new int[0], wedge = Q < 2 ? 13 : 0 }; for (int s = 0; s < 2; s++) Put(s == 0 ? g.At(x0, 0, z0) : g.At(x1, 0, z1, 2), n, 0, o, s == 0 ? d : 1); g.Box(x0, y0, z0 + th, x1, y1 - V(4, 2, 1, 1), z1 - th, 0); for (int s = 0; s < 2; s++) { var w = s == 0 ? g.At(x0, 0, z0) : g.At(x1, 0, z1, 2); int k = Max(1, n / B(1.5)); for (int i = 0; i < k; i++) Window(w, Mid(n, k, i), y0 + B(0.8), n / k, new Row { head = 1, wide = 0.9, high = 1.5, frame = 4, rows = 2, sill = 0 }, th); w.Box(0, y0 - V(4, 2, 1, 1), -V(3, 2, 1, 1), n, y0, 0, T); w.Box(0, y1 - V(4, 2, 1, 1), -V(3, 2, 1, 1), n, y1, 0, T); } Roof(g, x0, z0 - over, x1, z1 + over, y1, true, Rows(0.7, V(4, 2, 1, 1)), V(5, 3, 1, 1), R); if (Q < 3) for (int e = 0; e < 2; e++) { int x = e == 0 ? x0 - t : x1; g.Box(x, y0, z0 + th + V(4, 2, 0, 0), x + t, y0 + Min(B(2), y1 - y0 - V(6, 3, 1, 1)), z1 - th - V(4, 2, 0, 0), 0); }
        }
        void Boilers(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(8), st, roof, foot, foot == 1); AddTower(b, 4, 5, 1); int m = n / 2; Plan0(new Way { b = b, gate = m, wide = 3, d0 = dock ? 0 : -1, d1 = dock ? m : -1, hoist = -1 }); Draw(); TowerTop(); Use(b); int top = Max(B(1), Ridge(b)); if (b.roof == 1) Stacks1(b, b.L * 0.5, b.Z * 0.76, Min(B(3.6), b.L * 0.92 / Max(1, count)), false, hn + top + B(5), B(1.15)); else Stacks1(b, b.L * 0.77, b.Z * 0.52, Min(B(3.6), b.Z * 0.92 / Max(1, count)), true, hn + top + B(5), B(1.15)); if (roof == 0) Attic(b, b.L, b.L); if (Machines) { int k = Max(1, b.L / B(3.4)); for (int i = 0; i < k; i++) Boiler0(Mid(b.L, k, i) / 2, fl, B(3), b.Z - B(2), B(0.95)); }
        }
        void Weaving(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(), st, roof, foot, foot == 1); b.teeth = Max(1, n / 2); AddTower(b, 5, 4); int ex = towerAt == 2 ? -B(6) - (towerAt == 1 ? B(5) : 0) : b.L; var e = Make(ex, B(2), 1, 6, 8, new[] { Max(7, st[0] + 2) }, 2, foot, foot == 1); e.slope = 1; e.gk = 1; e.row = (s, i, j) => s == 0 || winKind == 6 ? null : Usual1(e, s, i); Plan0(new Way { b = b, gate = n / 2, wide = 3, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 2 - 1) : -1, hoist = hoist && st.Length > 1 ? 1 % n : -1 }); Draw(); TowerTop(); Use(e); Great(g, e.L, yp + B(0.7), (int)(e.L * 0.8), text.Length > 0 && Q < 3 ? hn - V(6, 3, 0, 0) : hn + B(0.8), 2, true); int cz = e.z + e.Z + B(2); if (count > 0) { g = home; Stacks0(ex + e.L / 2, cz, B(4), false, 0, B(15), B(1.4), true); } if (roof == 0) Attic(b, b.L, b.L); else Board(b, n / 2, B(wide * 1.6)); Rooms(b, Q < 3 ? n : 0); if (st.Length == 1) Posts(b); Looms(b, 0, st.Length); if (Machines) { Use(e); Fly(e); }
        }
        /// <summary>Iron columns under the roof of a wide hall.</summary>
        void Posts(Body b) { if (a["inside"] == 2 || Q > 2) return; Use(b); int kx = Max(1, b.n / 2), kz = Max(1, b.Z / B(5)); for (int i = 1; i < kx; i++) for (int j = 1; j < kz; j++) { int x = Edge(b.L, kx, i), z = Edge(b.Z, kz, j), y = hn; while (y < hn + B(6) && g.Get(x, y, z) == 0) y++; if (y < hn + B(6)) Column(g, x, z, fl, y, V(4, 2.5, 1, 1), 0, B0); } if (b.roof == 4 || b.roof == 5) for (int i = 1; i < kx; i++) g.Box(Edge(b.L, kx, i) - V(3, 2, 1, 0), hn - V(6, 3, 1, 1), t, Edge(b.L, kx, i) + V(3, 2, 0, 1), hn, b.Z - t, B0); }
        /// <summary>A steam engine: a bed, a cylinder and a flywheel half in the floor.</summary>
        void Fly(Body b) { int x = b.L / 2, z = b.Z / 2; double r = Min(B(2.2), (hn - fl) * 0.36); var w = g.At(x - V(4, 2, 1, 1), 0, 0, 1).At(-b.Z, 0, 0); g.Box(x - B(1.4), fl, B(2), x + B(0.9), fl + V(10, 5, 2, 1), b.Z - B(1.6), P); Pulley(g.At(x, 0, 0, 3), z, Max(r + 1, fl + r * 0.8), -V(4, 2, 1, 1), V(4, 2, 0, 0), r, 6); Drum(g, x - B(0.9), z + B(1.6), fl, fl + B(2), V(9, 5, 1.5, 1), 0, 0, D); g.Box(x - B(0.9) - V(2, 1, 0, 0), fl + B(1.2), z, x - B(0.9) + V(2, 1, 1, 1), fl + B(1.2) + V(4, 2, 1, 1), z + B(1.6), B0); g.Box(x - B(0.9), fl + B(1.2), z - V(2, 1, 0, 0), x + V(4, 2, 1, 1), fl + B(1.2) + V(4, 2, 1, 1), z + V(2, 1, 1, 1), B0); }
        void Mill(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(), st, roof, foot); AddTower(b, 5, 4); var e = Make(towerAt == 2 ? B(1) : Max(0, b.L - B(9)), b.Z, 2, 4, 6, new[] { 6.0 }, 1, foot); e.slope = 0.7; e.gk = 0; e.row = (s, i, j) => s == 0 ? null : new Row { head = 1, wide = 1.8, high = 3, sill = 1.2, frame = 4, rows = 4, cols = 3 }; if (count < 1 || towerAt == 3) bodies.Remove(e); Plan0(new Way { b = b, gate = n / 2, wide = 2, rich = true, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 2 - 1) : -1, hoist = hoist ? Min(n - 1, n / 2 + 2) : -1 }); Draw(); TowerTop(); if (bodies.Contains(e)) { g = home; Stacks0(e.x + e.L / 2, e.z + e.Z + B(2), B(4), false, 0, b.hn + B(7), B(1.5), true); if (Machines) { Use(e); Boiler0(e.L / 4, fl, B(1.5), e.Z - B(1.2), B(0.9)); Boiler0(e.L * 3 / 4, fl, B(1.5), e.Z - B(1.2), B(0.9)); } } else Behind(b, b.hn / (double)U + 6, 1.5, towerAt == 3 ? B(8) : 0); if (roof == 0) Attic(b, b.L, b.L * 2 / 3); else Board(b, n / 2, b.L / 3); Rooms(b); if (tower != null) Rooms(tower, 0); Looms(b, 0, st.Length);
        }
        void Store(int n, double wide, double[] st)
        {
            int one = 3, m = roof == 2 ? Max(1, (int)Round(n / 3.0)) : 1; if (m == 1) one = n; int x = 0; var list = new List<Body>(); for (int i = 0; i < m; i++) { var b = Make(x, 0, one, wide, Deep(), st, roof, foot, foot == 1); x += b.L; list.Add(b); if (i % 2 == 1 && a["gable"] == 0) b.gk = 2; Plan0(new Way { b = b, gate = dock ? -1 : one / 2, wide = 3, d0 = dock ? 0 : -1, d1 = dock ? one : -1, hoist = hoist ? one / 2 : -1 }); } if (towerAt > 0) AddTower(towerAt == 2 ? list[m - 1] : list[0], 5, 4); Draw(); TowerTop(); if (count > 0) Behind(list[0], st.Length * 3.6 + 8, 1.4); if (roof == 0) Attic(list[0], list[0].L, list[0].L); foreach (var b in list) { Rooms(b); Stock(b, 0); if (Q < 3) for (int s = 0; s < 4; s++) { if (s != 0 && (m > 1 || s == 2)) continue; Anchors(b, s); } }
        }
        /// <summary>Iron ties that hold the floors in the walls.</summary>
        void Anchors(Body b, int s) { Use(b); var w = Face(g, 0, 0, b.L, b.Z, s); int len = s % 2 == 0 ? b.L : b.Z, k = s % 2 == 0 ? b.n : b.ks; for (int i = 1; i < b.ys.Length - 1; i++) for (int e = 1; e < k; e++) { int x = Edge(len, k, e), y = b.ys[i] - V(16, 8, 3, 1), z = w.Get(x, y, -V(4, 2, 1, 1)) != 0 ? V(5, 3, 2, 2) : w.Get(x, y, -V(3, 1, 1, 1)) != 0 ? V(4, 2, 2, 2) : 1; if (w.Get(x, y, -z) != 0 || w.Get(x, y, 1 - z) == 0) continue; int h = V(9, 5, 1, 1); w.Box(x - V(1, 1, 0, 0), y - h, -z, x + V(1, 0, 1, 1), y + h, 1 - z, B0); if (Q < 2) { w.Box(x - V(4, 2, 0, 0), y - h, -z, x + V(4, 2, 0, 0), y - h + V(2, 1, 0, 0), 1 - z, B0); w.Box(x - V(4, 2, 0, 0), y + h - V(2, 1, 0, 0), -z, x + V(4, 2, 0, 0), y + h, 1 - z, B0); } } }
        void Brew(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(), st, roof, foot); int side = towerAt == 1 ? 1 : 0; var kiln = Make(side == 1 ? b.L : -B(6), B(1), 2, 3, 6, new[] { st[0], 3.0 }, 21, foot); kiln.bare = true; kiln.row = (s, i, j) => i == 0 ? new Row { head = 2, wide = 1.2, high = 2.6, sill = 1, frame = 1, rows = 0, blind = true } : new Row { head = 1, wide = 0.8, high = 1, sill = 1, frame = 4, rows = 0 }; AddTower(b, 5, 5); Plan0(new Way { b = b, gate = n / 2, wide = 2, rich = true, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 2) : -1, hoist = hoist && st.Length > 1 ? n - 1 : -1 }); Draw(); TowerTop(); TopOf(kiln, 8); Behind(b, b.hn / (double)U + 7, 1.3, towerAt == 3 ? B(8) : 0); if (roof == 0) Attic(b, b.L, b.L); else Board(b, n / 2, b.L * 2 / 3); Rooms(b, st.Length > 1 && Machines ? 0 : -1); Rooms(kiln, 0); if (tower != null) Rooms(tower, 0); Stock(b, 1); if (Machines && Q < 3) { Use(b); int m = Max(1, n / 2); for (int i = 0; i < m; i++) Kettle(Mid(b.L, m, i) / 2, b.Z / 2, fl, Min(B(1.4), b.L / m * 0.3), (st.Length > 1 ? b.ys[1] : hn) - V(4, 2, 1, 1)); }
        }
        void Turbines(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(7), st, roof, foot); AddTower(b, 6, 6); var e = Make(0, b.Z, n, wide, 7, new[] { Max(6, st[0] - 3) }, 0, foot); if (towerAt == 3) { bodies.Remove(e); } var was = e.row; e.row = (s, i, j) => s == 0 ? null : new Row { head = 1, wide = 1.8, high = 4, sill = 1.6, frame = 4, rows = 5, cols = 3 }; Plan0(new Way { b = b, gate = n / 2, wide = 3, rich = true, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 2) : -1, hoist = hoist && st.Length > 1 ? 0 : -1 }); int k0 = winKind; winKind = k0; Draw(); TowerTop(); bool has = bodies.Contains(e); if (count > 0) { g = home; int m = Min(count, 5); if (has) Stacks0(b.L / 2, e.z + e.Z * 0.55, m < 3 ? b.L * 0.6 : b.L * 0.8 / (m - 1), false, e.hn - V(6, 3, 1, 1), b.hn + B(11), B(1.5), true); else Behind(b, b.hn / (double)U + 9, 1.6, B(9)); } if (roof == 0) Attic(b, b.L, b.L); else if (b.roof != 2 && b.roof != 4) Pediment(b); Rooms(b); if (Machines && Q < 3) { Use(b); int m = Max(1, n / 2); for (int i = 0; i < m; i++) Dynamo(Mid(b.L, m, i) / 2, b.Z / 2); if (st.Length == 1) Crane2(b); }
        }
        void Crane2(Body b) { Use(b); var w = g; g = home.At(b.x + b.L, 0, b.z, 3); Crane(t, b.Z - t, t, b.L - t, hn - B(2.2), b.L * 2 / 3); g = w; }
        /// <summary>A generator: a ring of iron on a bed, with a shaft.</summary>
        void Dynamo(int cx, int cz) { int r = Min(B(1.3), (int)((hn - fl) * 0.2)), y = fl + V(8, 4, 1, 1); g.Box(cx - r - V(6, 3, 1, 1), fl, cz - B(1), cx + r + V(6, 3, 1, 1), y, cz + B(1), P); var w = g; for (int x = -r; x < r; x++) for (int yy = 0; yy < 2 * r; yy++) { double d = Sqrt(Sq(x + 0.5) + Sq(yy + 0.5 - r)); if (d > r) continue; w.Box(cx + x, y + yy, cz - (d > r * 0.72 ? B(0.45) : B(0.28)), cx + x + 1, y + yy + 1, cz + (d > r * 0.72 ? B(0.45) : B(0.28)), d > r * 0.72 ? B0 : d > r * 0.35 ? Mat(g, "Copper") : B0); if (d < V(4, 2, 1, 1)) w.Box(cx + x, y + yy, cz - B(1), cx + x + 1, y + yy + 1, cz + B(1), B0); } w.Box(cx - V(4, 2, 1, 1), y, cz - B(1), cx + V(4, 2, 1, 1), y + r, cz - B(1) + V(6, 3, 1, 1), B0); w.Box(cx - V(4, 2, 1, 1), y, cz + B(1) - V(6, 3, 1, 1), cx + V(4, 2, 1, 1), y + r, cz + B(1), B0); }
        /// <summary>A gable over the middle of the front with a clock or the sign.</summary>
        void Pediment(Body b)
        {
            Use(b); int len = (int)Min(b.L * 0.42, B(8)); if (((len ^ b.L) & 1) == 1) len--; int gt = V(12, 6, 3, 2), wall = text.Length > 0 ? V(38, 19, 10, 3) : V(22, 11, 6, 3), x0 = (b.L - len) / 2; if (len < V(40, 20, 12, 8)) return; int rise = (int)(len * 0.34); var top = Gable(b.gk == 0 ? 0 : b.gk == 1 ? 1 : b.gk == 2 ? 3 : b.gk == 3 ? 4 : b.gk == 4 ? 5 : b.gk == 5 ? 6 : 8, len, rise, Max(3, len / V(26, 13, 6, 4) / 2 + 1)); for (int x = 0; x < len; x++) top[x] = Max(top[x], (int)(rise * (Min(x, len - 1 - x) + 1.0) / (len / 2.0))); var w = g.At(x0, 0, 0); w.Box(0, hn, 0, len, hn + wall, gt, S); Raise(w, top, hn + wall, 0, gt, S, T, V(5, 3, 1, 1), V(2, 1, 0, 0), b.gk == 1); if (Q < 3) Ballat2(w, len, gt, hn + wall + top[len / 2]); for (int s = 0; s < 2; s++) { int a0 = s == 0 ? 0 : len - V(10, 5, 1, 1); w.Box(a0, hn, -V(3, 2, 0, 0), a0 + V(10, 5, 1, 1), hn + wall, gt, T); } int used = Name0(w, len, hn + V(5, 3, 1, 0), len - V(24, 12, 2, 2), false) ? V(5, 3, 1, 0) + Tall(len - V(24, 12, 2, 2), 999) : 0; double r = Min(len * 0.12, (wall + rise * 0.8 - used) / 2.0 - V(3, 2, 1, 0)); r = (len & 1) == 0 ? Round(r) : Floor(r) + 0.5; if (r >= 1) Dial(w, len, 2 * (hn + used + (int)Ceiling(r) + V(4, 2, 1, 0)), r, dialFace, dialMark, dialMark); for (int x = 0; x < len; x++) { int h = wall + Min(top[x], (int)(rise * (Min(x, len - 1 - x) + 1.0) / (len / 2.0))) - V(4, 2, 1, 1); for (int z = gt; z < b.Z / 2; z++) { int rb = rows(z + over); if (rb >= h) break; w.Box(x, hn + Max(rb - 3, h - V(5, 3, 1, 1)), z, x + 1, hn + h, z + 1, R); if (Min(x, len - 1 - x) < V(4, 2, 1, 1)) w.Box(x, hn + Max(0, rb - 3), z, x + 1, hn + h, z + 1, S); } }
        }
        void Foundry(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(6), st, roof, foot, foot == 1); AddTower(b, 5, 4); Plan0(new Way { b = b, gate = Min(n - 1, 1), wide = 3, d0 = dock ? n / 2 : -1, d1 = dock ? n - 1 : -1, hoist = hoist && st.Length > 1 ? n / 2 : -1 }); if (n > 3 && !dock) Plan0(new Way { b = b, gate = n - 2, wide = 3 }); Draw(); TowerTop(); Behind(b, b.hn / (double)U + 7, 1.3, towerAt == 3 ? B(8) : 0); if (roof == 0) Attic(b, b.L, b.L); else if (b.roof != 2 && b.roof != 4) Pediment(b); Rooms(b); if (st.Length == 1) { if (Machines) { Crane2(b); Use(b); int m = Max(1, n / 3); for (int i = 0; i < m; i++) Cupola(Mid(b.L, m, i) / 2, b.Z - B(2.2)); } } int gx = towerAt == 2 ? -B(9) : b.L + B(1), gw = B(8); Gantry(gx, gx + gw, 0, b.Z, Max(B(5), b.hn - B(2))); Yard(Min(0, gx), 0, Max(b.L, gx + gw), b.Z);
        }
        /// <summary>A furnace of iron plates with a pipe through the roof.</summary>
        void Cupola(int cx, int cz) { double r = V(14, 7, 2, 1); int top = hn + rows(b0(cz)) + B(1.4); Drum(g, cx, cz, fl, fl + B(1), r + V(4, 2, 1, 1), 0, 0, D); Drum(g, cx, cz, fl + B(1), hn, r, 0, 0, B0); if (Q < 3) for (int y = fl + B(1); y < hn; y += B(1.5)) Drum(g, cx, cz, y, y + V(3, 2, 1, 1), r + 1, 0, 0, B0); Drum(g, cx, cz, hn, top, Max(1, r * 0.7), 0, 0, B0); Drum(g, cx, cz, top, top + V(4, 2, 1, 1), Max(1, r * 0.7) + V(3, 2, 1, 1), 0, 0, B0); }
        int b0(int z) => Max(0, bodies[0].Z - z);
        /// <summary>A crane on two rows of iron columns in the open.</summary>
        void Gantry(int x0, int x1, int z0, int z1, int y)
        {
            g = home; int m = Max(2, (z1 - z0) / B(4)), p = V(8, 4, 1, 1), q = V(6, 3, 1, 1); fl = V(2, 1, 1, 1); for (int s = 0; s < 2; s++) { int x = s == 0 ? x0 : x1 - p; for (int i = 0; i <= m; i++) { int z = z0 + Clamp(Edge(z1 - z0, m, i) - p / 2, 0, z1 - z0 - p); g.Box(x, 0, z, x + p, y, z + p, B0); if (Q < 2) { g.Box(x - V(3, 2, 0, 0), 0, z - V(3, 2, 0, 0), x + p + V(3, 2, 0, 0), V(8, 4, 0, 0), z + p + V(3, 2, 0, 0), F); g.Box(x + V(2, 1, 0, 0), V(12, 6, 0, 0), z, x + p - V(2, 1, 0, 0), y - V(12, 6, 0, 0), z + 1, 0); } int arm = V(20, 10, 3, 2); if (i < m) Bar(g, x + p / 2.0, y - arm, z + p - 0.5, x + p / 2.0, y - 1, z + p + arm - 1, V(4, 2, 1, 1), B0); if (i > 0) Bar(g, x + p / 2.0, y - arm, z, x + p / 2.0, y - 1, z - arm + 1, V(4, 2, 1, 1), B0); } g.Box(x, y - V(4, 2, 1, 1), z0, x + p, y + V(6, 3, 1, 1), z1, B0); }
            int at = z0 + (z1 - z0) * 2 / 5, h = V(12, 6, 2, 1), y0 = y + V(6, 3, 1, 1); for (int s = 0; s < 2; s++) { int z = at + (s == 0 ? -V(16, 8, 2, 1) : V(12, 6, 1, 1)); g.Box(x0, y0, z, x1, y0 + V(3, 2, 1, 1), z + V(4, 2, 1, 1), B0); g.Box(x0, y0 + h, z, x1, y0 + h + V(3, 2, 1, 1), z + V(4, 2, 1, 1), B0); int cell = V(14, 7, 3, 2); for (int x = x0; x < x1; x += cell) { int e = Min(x1 - 1, x + cell); g.Box(x, y0, z, x + V(2, 1, 1, 1), y0 + h, z + V(3, 2, 1, 1), B0); if (Q < 2) Bar(g, x, y0 + V(2, 1, 0, 0), z + 1, e, y0 + h, z + 1, V(2, 1, 0, 0), B0); } g.Box(x1 - V(2, 1, 1, 1), y0, z, x1, y0 + h, z + V(3, 2, 1, 1), B0); }
            int cx = x0 + (x1 - x0) * 3 / 5, yt = y0 + h + V(3, 2, 1, 1); g.Box(cx - V(14, 7, 2, 1), yt, at - V(18, 9, 2, 1), cx + V(14, 7, 2, 1), yt + V(5, 3, 1, 1), at + V(18, 9, 2, 2), W2); if (Q < 2) { g.Box(cx - V(9, 5, 0, 0), yt + V(5, 3, 0, 0), at - V(12, 6, 0, 0), cx + V(9, 5, 0, 0), yt + V(20, 10, 0, 0), at + V(12, 6, 0, 0), W); g.Box(cx - V(11, 6, 0, 0), yt + V(20, 10, 0, 0), at - V(14, 7, 0, 0), cx + V(11, 6, 0, 0), yt + V(23, 12, 0, 0), at + V(14, 7, 0, 0), R); } Load(g, cx, at, B(1.6), yt, 1);
        }
        void Sheds(int n, double wide, double[] st)
        {
            n = Min(n, 9); int per = roof == 2 ? 3 : n, m = Max(1, (n + per - 1) / per), x = 0, left = n; var list = new List<Body>(); for (int i = 0; i < m; i++) { int k = (left + m - i - 1) / (m - i); left -= k; var b = Make(x, 0, k, wide, Deep(8), st, roof, 1, true); x += b.L; list.Add(b); for (int j = 0; j < k; j++) Plan0(new Way { b = b, gate = j, wide = 3 }); } if (towerAt > 0) AddTower(towerAt == 2 ? list[m - 1] : list[0], 5, 6); Draw(); TowerTop(); if (count > 0) Behind(list[0], 16, 1.3, towerAt == 3 ? B(8) : 0); foreach (var b in list)
            {
                for (int j = 0; j < b.n; j++) { Use(b); int cx = Mid(b.L, b.n, j) / 2; Track(cx, -B(5), 0, true); Track(cx, 0, b.Z - t - V(2, 1, 0, 0), false); int za = b.Z / 4, d = b.roof == 2 ? Min(cx, b.L - cx) : za; int y = hn; while (y < hn + B(12) && g.Get(cx, y, za) == 0) y++; int y1 = y; while (y1 < hn + B(12) && g.Get(cx, y1, za) != 0) y1++; if (Q < 3 && y1 < hn + B(12)) for (int e = 0; e < 2; e++) { int zz = e == 0 ? za : b.Z * 5 / 8; Chimney(cx, zz, y1 - V(8, 4, 2, 1), y1 + B(1.6), B(0.7), 5, true); } }
                if (Machines && b == list[0] && b.ys.Length == 2) { Use(b); Loco(Mid(b.L, b.n, b.n / 2) / 2, b.Z / 3, fl + V(3, 2, 1, 1)); } if (b.roof == 0) Attic(b, b.L, b.L); Rooms(b, 0);
            }
            Use(list[0]); int yx = -B(2.2), yz = -B(3.4); if (towerAt != 1) { Drum(g, yx, yz, 0, B(3), V(7, 4, 1.5, 1), 0, 0, B0); Drum(g, yx, yz, 0, V(8, 4, 1, 1), V(12, 6, 2, 1), 0, 0, F); if (Q < 3) Drum(g, yx, yz, B(3), B(3) + V(6, 3, 1, 1), V(9, 5, 2, 1), 0, 0, B0); g.Box(yx, B(2.6), yz - V(3, 2, 0, 0), yx + B(2.6), B(2.6) + V(6, 3, 1, 1), yz + V(3, 2, 1, 1), B0); g.Box(yx + B(2.6) - V(5, 3, 1, 1), B(1.7), yz - V(3, 2, 0, 0), yx + B(2.6), B(2.6), yz + V(3, 2, 1, 1), W2); } Yard(towerAt == 1 ? 0 : -B(4), -B(5), x, 0);
        }
        void WaterTower(double[] st)
        {
            int d = Clamp(a["deep"] > 0 ? a["deep"] : 6, 4, 14); double r = B(d) / 2.0; int hs = B(Round((st.Length > 1 ? st.Length * 4 : st[0]) * a["high"] / 100.0)), y0 = V(16, 8, 4, 2) * foot, levels = Max(1, hs / B(4)); g = home; fl = y0; yp = y0 + V(6, 3, 1, 1); double cx = 0, cz = 0; if (d % 2 == 1) { cx = cz = H; } int sides = Or("bays", 8) % 2 == 0 && a["bays"] < 9 ? 8 : 0; double o = r + V(6, 3, 1, 1); Drum(g, cx, cz, 0, y0, o, 0, sides, F); Drum(g, cx, cz, y0, yp, o + V(2, 1, 0, 0), 0, sides, T); int y1 = y0 + hs; Drum(g, cx, cz, yp, y1, r, t, sides, S); Drum(g, cx, cz, y0 - V(4, 2, 1, 1), y0, r - t, 0, sides, P);
            double face = 2 * r * Tan(PI / 8); int cnt = sides == 8 ? 8 : 8; for (int i = 0; i < levels; i++) { int ya = y0 + hs * i / levels, yb = y0 + hs * (i + 1) / levels; if (i > 0) { Drum(g, cx, cz, ya - V(4, 2, 1, 1), ya, r + V(3, 2, 1, 1), t, sides, T); if (a["inside"] < 2) Drum(g, cx, cz, ya - V(4, 2, 1, 1), ya, r - t, 0, sides, W); } for (int s = 0; s < cnt; s++) { if (i == 0 && s == 0 || (s & 1) == 1 && winKind != 6) continue; int wn = Max(1, (int)(Min(face * 0.42, B(1.3)))); if (((wn ^ (int)(2 * cx)) & 1) == 1) wn = Max(1, wn - 1); int hd = wn < 3 ? 0 : winKind == 2 || winKind == 4 || winKind == 6 ? 2 : winKind == 3 || winKind == 5 ? 0 : 1; var w = new Win { r = wn / 2.0, head = hd, back = V(5, 3, 1, 1), glass = 1, G = G, B = Sash, M = T, T = T, T2 = D, S = T, frame = V(1, 1, 0, 0), rows = V(12, 6, 0, 0), wedge = Q < 2 ? 9 : 0, step = Q == 0 ? new[] { -1, -1, -1 } : Q == 1 ? new[] { -1 } : new int[0], sill = V(3, 2, 0, 0) }; w.h = Max(V(6, 3, 2, 1), (int)((yb - ya) * 0.46) - Rise(hd, w.r, 0)); PutRound(g, cx, cz, r, sides, s * 2 * PI / cnt, ya + (int)((yb - ya) * 0.3), w, t); } }
            double pr = V(3, 2, 1, 1); for (int s = 0; s < 8 && pier > 1; s++) { double an = (s + 0.5) * PI / 4, far = sides == 8 ? r / Cos(PI / 8) - V(3, 2, 0.5, 0.4) : r - V(1, 1, 0, 0); Drum(g, Round(cx + Sin(an) * far), Round(cz - Cos(an) * far), yp, y1, V(7, 4, 1.5, 1), 0, 0, S); }
            // the storey with the tank stands out on little arches
            double r2 = r + B(1); int fl2 = V(22, 11, 5, 3), y2 = y1 + fl2; for (int i = 0; i < fl2; i++) Drum(g, cx, cz, y1 - fl2 + i, y1 - fl2 + i + 1, r + (r2 - r) * Pow((i + 1.0) / fl2, 1.6), t, sides, i % V(6, 3, 2, 2) < V(2, 1, 1, 1) ? T : S); y1 += 0; int th = B(3.2 * tall); Drum(g, cx, cz, y1 - V(4, 2, 1, 1), y1, r2 + V(4, 2, 1, 1), 0, sides, T); Drum(g, cx, cz, y1, y1 + th, r2, Max(1, t * 2 / 3), sides, S); int m2 = 16; if (Q < 3) for (int s = 0; s < m2; s++) { if (sides == 8 && (s & 1) == 1) continue; int wn = V(14, 7, 1, 1); if (((wn ^ (int)(2 * cx)) & 1) == 1) wn++; var w = new Win { r = wn / 2.0, head = wn > 2 ? 2 : 0, back = V(4, 2, 1, 1), glass = 1, G = G, B = Sash, M = T, T = T, T2 = D, S = T, step = Q == 0 ? new[] { -1, -1 } : Q == 1 ? new[] { -1 } : new int[0], sill = V(3, 2, 0, 0) }; w.h = Max(1, (int)(th * 0.42) - Rise(w.head, w.r, 0)); PutRound(g, cx, cz, r2, sides, s * 2 * PI / m2, y1 + (int)(th * 0.3), w, Max(1, t * 2 / 3)); }
            Drum(g, cx, cz, y1 + th - V(9, 5, 2, 1), y1 + th - V(6, 3, 1, 1), r2 + V(2, 1, 0, 0), t, sides, D); Drum(g, cx, cz, y1 + th - V(5, 3, 1, 1), y1 + th, r2 + V(4, 2, 1, 1), 0, sides, T); y1 += th; int top = Or("top", 2); K = R; if (top == 3) { Drum(g, cx, cz, y1, y1 + V(3, 2, 1, 1), r2 + V(2, 1, 0, 0), 0, sides, R); Tank(cx, cz, y1 + V(3, 2, 1, 1), r2 * 0.72, B(3), true); } else if (top == 1 || top == 4) { Crowned(cx, cz, r2, sides, y1, 3, R); Drum(g, cx, cz, y1, y1 + 1, r2, 0, sides, R); } else Crowned(cx, cz, r2, sides, y1, top == 5 ? 2 : top == 6 ? 5 : top == 7 ? 6 : top == 8 ? 1 : 0, R);
            // the door and, inside, the riser and the tank
            { var w = new Win { r = B(1) , head = 1, h = B(2), back = V(6, 3, 1, 1), glass = V(3, 2, 1, 1), T = T, T2 = D, S = T, G = G, B = Sash, M = T, wedge = Q < 2 ? 11 : 0, step = Q == 0 ? new[] { -1, -1, -2, -2 } : Q == 1 ? new[] { -1, -2 } : Q == 2 ? new[] { 0 } : new int[0] }; if (d % 2 == 1) w.r = H; if (sides == 0) w.r = Min(w.r, r * 0.4); for (int i = 0; i < 4; i++) w.doorPaint[4 + i] = new[] { W, W2, B0, G }[i]; var leaf = Leaves(w.r, w.h, d % 2 == 0, 0, Q); w.inside = (u, y) => open ? 0 : y < w.h ? leaf(u, y) : 1; int hw = (int)w.r; g.Box((int)(cx - hw), y0, (int)(cz - o) - 3, (int)(cx + hw), yp + V(2, 1, 1, 1), (int)(cz - r), 0); PutRound(g, cx, cz, r, sides, 0, y0, w, t); Steps(g.At(0, 0, (int)(cz - r)), (int)(2 * cx), 2 * hw + V(10, 5, 2, 1), y0 / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), V(6, 3, 1, 1), (int)(o - r) + V(6, 3, 1, 1), F); g.Box((int)(cx - hw), y0, (int)(cz - r), (int)(cx + hw), y0 + 1, (int)(cz - r) + t, P); }
            if (Machines) { Drum(g, cx, cz, y0, y1 - th + V(6, 3, 1, 1), V(8, 4, 1, 1), 0, 0, B0); Drum(g, cx, cz, y1 - th, y1 - B(0.4), r2 - t - V(6, 3, 1, 1), 0, 0, B0); } if (count > 0) Stacks0(0, r2 + B(2.5), B(4), false, 0, y1 - B(2), B(1.2), true); if (Q < 2 && text.Length > 0) Name0(g.At(0, 0, (int)(cz - r)), (int)(2 * cx), y0 + B(3.2), (int)(face * 0.95), true);
        }
        void Pottery(int n, double wide, double[] st)
        {
            int m = Clamp(count > 0 ? count : 1, 1, 5); if (a["count"] == 0) m = Clamp((n + 1) / 2, 1, 5); double r = B(2.3); int z0 = B(8), step = B(6.2), high = (int)(B(9.5) * a["smoke"] / 100.0); var b = Make(0, z0, n, wide, Deep(4), st, roof, foot, foot == 1); AddTower(b, 4, 4, 1); Plan0(new Way { b = b, gate = n / 2, wide = 2, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 2) : -1, hoist = hoist && st.Length > 1 ? n - 1 : -1 }); Draw(); TowerTop(); if (roof == 0) Attic(b, b.L, b.L); else Board(b, n / 2, b.L * 2 / 3); Rooms(b); Stock(b, 0); g = home; double all = (m - 1) * step, sx = b.L / 2.0 - all / 2; for (int i = 0; i < m; i++) Kiln(Round(sx + i * step), B(2.6), r, (int)(high * (m > 2 && i % 2 == 1 ? 1.12 : 1)), 0); Yard((int)Min(0, sx - r - B(0.5)), 0, (int)Max(b.L, sx + all + r + B(0.5)), z0);
        }
        void Pit(int n, double wide, double[] st)
        {
            int gap = B(9); var b = Make(gap, 0, n, wide, Deep(6), st, roof, foot, foot == 1); if (towerAt == 1) towerAt = 2; AddTower(b, 5, 6); int cz = b.Z / 2, foot2 = B(2), cx = -B(1); var sh = Make(cx - B(3), cz - B(3), 1, 6, 6, new[] { 3.0 }, 3, 1, true); sh.slope = 0.35; sh.row = (s, i, j) => null; Plan0(new Way { b = b, gate = n / 2, wide = 3, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 2) : -1, hoist = hoist && st.Length > 1 ? n - 1 : -1 }); Plan0(new Way { b = sh, gate = 0, wide = 2 }); Draw(); TowerTop(); g = home; fl = V(2, 1, 1, 1); int high = (int)(B(12) * a["rise"] / 100.0); Headframe(cx, cz, foot2, high, B(1.1), gap - cx + V(2, 1, 1, 1)); Behind(b, b.hn / (double)U + 8, 1.4, B(2.4)); if (roof == 0) Attic(b, b.L, b.L); else if (b.roof != 2 && b.roof != 4) Pediment(b); Rooms(b); if (Machines && st.Length == 1) { Use(b); double r = Min(B(1.8), (hn - fl) * 0.36); Pulley(g, B(3), fl + r + V(4, 2, 1, 1), cz - b.z - B(0.8), cz - b.z + B(0.8), r, 6); g.Box(B(3) - (int)r, fl, cz - b.z - B(1.2), B(3) + (int)r, fl + V(6, 3, 1, 1), cz - b.z + B(1.2), P); } Yard(cx - B(3), Min(0, cz - B(3)), gap, Max(b.Z, cz + B(3)));
        }
        void Gas(int n, double[] st)
        {
            int d = Clamp(a["deep"] > 0 ? a["deep"] : 16, 8, 24); double r = B(d) / 2.0; n = Clamp(n, 6, 16) / 2 * 2; double hi = a["high"] / 100.0; int y0 = V(16, 8, 4, 2); bool low = foot == 1; fl = low ? V(2, 1, 1, 1) : y0 * foot; yp = (low ? y0 : fl) + V(6, 3, 1, 1); var ys = new int[st.Length + 1]; ys[0] = low ? 0 : fl; for (int i = 0; i < st.Length; i++) ys[i + 1] = ys[i] + B(Max(3, Round(st[i] * hi))); hn = ys[st.Length]; g = home; Drum(g, 0, 0, 0, yp - V(6, 3, 1, 1), r + V(4, 2, 1, 1), t + V(4, 2, 1, 1), 0, F); Drum(g, 0, 0, yp - V(6, 3, 1, 1), yp, r + V(6, 3, 1, 1), t + V(6, 3, 1, 1), 0, T); Drum(g, 0, 0, Max(0, fl - V(4, 2, 1, 1)), fl, r - t, 0, 0, P); Drum(g, 0, 0, yp, hn, r, t, 0, S); double one = 2 * PI * r / n;
            for (int i = 0; i < st.Length; i++) { if (i > 0) { Drum(g, 0, 0, ys[i] - V(6, 3, 1, 1), ys[i] - V(3, 2, 0, 0), r + V(2, 1, 0, 0), t, 0, T); Drum(g, 0, 0, ys[i] - V(3, 2, 1, 1), ys[i], r + V(4, 2, 1, 1), t, 0, T); } int a0 = i == 0 ? yp : ys[i], b0 = i == st.Length - 1 ? hn - V(26, 13, 4, 2) : ys[i + 1]; for (int s = 0; s < n; s++) { if (i == 0 && s == 0) continue; double wr = Min(one * 0.27, B(1.6)); wr = Max(1, Round(wr)); int hd = winKind == 1 ? 1 : winKind == 3 || winKind == 5 ? 0 : 2; var w = new Win { r = wr, head = hd, back = V(6, 3, 1, 1), glass = V(2, 1, 1, 1), G = G, B = Sash, M = T, T = T, T2 = D, S = T, kind = hd == 2 && wr > V(16, 8, 9, 9) ? 5 : 0, cols = Q > 2 ? 1 : Max(2, (int)(2 * wr / V(10, 6, 4, 4))), rows = V(12, 7, 4, 0), frame = V(2, 1, 0, 0), wedge = Q < 2 ? 13 : 0, step = Q == 0 ? new[] { 3, -1, -1, -2 } : Q == 1 ? new[] { -1, -1 } : Q == 2 ? new[] { 0 } : new int[0], sill = V(4, 2, 1, 0), so = V(3, 2, 1, 0) }; int hh = b0 - a0 - V(30, 15, 6, 3); w.h = Max(1, hh - Rise(hd, wr, 0)); if (hh < V(20, 10, 4, 2)) continue; PutRound(g, 0, 0, r, 0, s * 2 * PI / n, a0 + V(16, 8, 3, 2), w, t); } }
            if (pier > 1) for (int s = 0; s < n; s++) { double an = (s + 0.5) * 2 * PI / n, wd = V(9, 5, 1.6, 1), dp = pier == 4 ? V(16, 8, 3, 2) : V(6, 3, 1, 1); for (int x = (int)(-r - dp) - 1; x <= r + dp; x++) for (int z = (int)(-r - dp) - 1; z <= r + dp; z++) { double px = x + 0.5, pz = z + 0.5, al = px * Sin(an) - pz * Cos(an), ac = Abs(px * Cos(an) + pz * Sin(an)); if (ac > wd || al < r - 2 || al > r + dp) continue; g.Box(x, 0, z, x + 1, pier == 4 ? hn - (int)((al - r + 2) * 2) : hn - V(8, 4, 1, 1), z + 1, al > r + dp - 1 && pier == 3 ? T : S); } }
            int c0 = hn - V(12, 6, 2, 1); if (corn == 3 || corn == 2 || corn == 4) { int k = (int)(2 * PI * r / V(12, 6, 2, 2)); for (int x = (int)-r - 6; x <= r + 6; x++) for (int z = (int)-r - 6; z <= r + 6; z++) { double dd = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)); if (dd <= r || dd > r + V(4, 2, 1, 1)) continue; double f = (Atan2(x + 0.5, z + 0.5) / (2 * PI) + 1) * k; f -= Floor(f); if (f < 0.55) g.Box(x, c0 - V(6, 3, 1, 1), z, x + 1, c0, z + 1, T); else if (corn == 3 && Q < 2) g.Box(x, c0 - V(2, 1, 0, 0), z, x + 1, c0, z + 1, T); } } Drum(g, 0, 0, c0, hn - V(6, 3, 1, 0), r + V(5, 3, 1, 1), t, 0, T); Drum(g, 0, 0, hn - V(6, 3, 1, 1), hn, r + V(8, 4, 1, 1), t + V(6, 3, 1, 1), 0, T);
            double R0 = r + V(4, 2, 0, 0); int rise = roof == 0 ? V(20, 10, 4, 2) : (int)(r * (roof == 3 || roof == 1 || roof == 2 ? 0.7 : 0.46)); if (roof == 0) { Drum(g, 0, 0, hn - V(4, 2, 1, 1), hn, r - 1, 0, 0, R); Drum(g, 0, 0, hn, hn + rise, r, V(8, 4, 1, 1), 0, S); Drum(g, 0, 0, hn + rise, hn + rise + V(4, 2, 1, 1), r + V(2, 1, 0, 0), V(12, 6, 2, 1), 0, T); } else { bool cone = roof == 3 || roof == 1 || roof == 2; double big = (R0 * R0 + rise * rise) / (2.0 * rise); Func<int, double> size = y => { double q = (y / V(2, 1, 1, 1) * V(2, 1, 1, 1)) / (double)rise; return Max(1, cone ? R0 * (1 - q) : Sqrt(Max(0, big * big - Sq(big - rise + y / V(2, 1, 1, 1) * V(2, 1, 1, 1))))); }; Cap(g, 0, 0, hn, rise, 0, size, V(6, 3, 2, 1), R); if (Q < 3) for (int s = 0; s < n; s++) { double an = (s + 0.5) * 2 * PI / n; for (int y = 0; y < rise; y++) { double q0 = size(y), q1 = y + 1 < rise ? size(y + 1) : 1; for (double e = q1; e <= q0; e += 0.7) { int px = (int)Floor(Sin(an) * (e - 0.6)), pz = (int)Floor(-Cos(an) * (e - 0.6)); g.Box(px, hn + y, pz, px + 1, hn + y + 1 + V(1, 1, 1, 0), pz + 1, B0); } } } int ly = hn + rise - V(6, 3, 1, 1); double lr = Max(V(14, 7, 3, 2), Round(r * 0.16)); Drum(g, 0, 0, ly - V(6, 3, 1, 1), ly + B(1.6), lr, 0, 0, S); if (Q < 3) for (int s = 0; s < 8; s++) { var w = new Win { r = V(4, 2, 0.5, 0.5), head = V(2, 2, 0, 0), h = V(12, 6, 3, 1), back = V(3, 2, 1, 1), glass = 1, G = G, T = T, step = new int[0] }; PutRound(g, 0, 0, lr, 0, s * PI / 4, ly + V(8, 4, 1, 1), w, V(4, 2, 1, 1)); } int lh = (int)(lr * 0.9); Drum(g, 0, 0, ly + B(1.6), ly + B(1.6) + V(3, 2, 1, 1), lr + V(3, 2, 1, 1), 0, 0, T); Cap(g, 0, 0, ly + B(1.6) + V(3, 2, 1, 1), lh, 0, y => Max(1, (lr + V(1, 1, 0, 0)) * (1 - y / (double)lh)), 99, R); Drum(g, 0, 0, ly + B(1.6) + lh, ly + B(1.6) + lh + V(14, 7, 3, 2), 1, 0, 0, B0); }
            { int wide = 2 * U; var w = new Win { r = wide / 2.0, head = 2, h = B(2.4), back = V(7, 4, 1, 1), glass = V(3, 2, 1, 1), T = T, T2 = D, S = T, G = G, B = Sash, M = T, wedge = Q < 2 ? 13 : 0, step = Q == 0 ? new[] { -1, -1, -2, -2, -3 } : Q == 1 ? new[] { -1, -2 } : Q == 2 ? new[] { 0 } : new int[0] }; for (int i = 0; i < 4; i++) w.doorPaint[4 + i] = new[] { W, W2, B0, G }[i]; var leaf = Leaves(w.r, w.h, true, 0, Q); w.inside = (u, y) => open ? 0 : y < w.h ? leaf(u, y) : 1; g.Box(-U, fl, (int)-r - V(12, 6, 3, 2), U, yp + V(3, 2, 1, 1), (int)-r + V(4, 2, 1, 1), 0); PutRound(g, 0, 0, r, 0, 0, fl, w, t + V(4, 2, 1, 1)); g.Box(-U, Max(0, fl - 1), (int)-r - 1, U, fl, (int)-r + t + 2, P); if (!low) Steps(g.At(0, 0, (int)-r), 0, wide + B(1), fl / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), V(8, 5, 2, 1), V(12, 6, 2, 1), F); }
            if (Machines) { double q = r - t - B(1); int gh = (int)((hn - fl) * 0.55); Drum(g, 0, 0, fl, fl + gh, q, V(3, 2, 1, 1), 0, B0); Cap(g, 0, 0, fl + gh, (int)(q * 0.16) + 1, 0, y => q * Sqrt(Max(0, 1 - y / (q * 0.16 + 1))), V(3, 2, 1, 1), B0); } if (count > 0) Stacks0(0, r + B(3), B(5), false, 0, hn + B(6), B(1.3), true); if (Q < 3 && text.Length > 0) Name0(g.At(0, 0, (int)-r), 0, (st.Length > 1 ? ys[1] : hn - B(1)) - V(30, 15, 9, 5), (int)(one * 0.9), true);
        }
        void WaterMill(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(5), st, roof, foot); AddTower(b, 4, 4, 1); int lu = hoist ? n / 2 : -1; Plan0(new Way { b = b, gate = n / 2 - (n > 2 ? 1 : 0), wide = 2, hoist = lu, d0 = dock ? n - 1 : -1, d1 = dock ? n : -1 }); Raise0(); if (st.Length > 1) { Use(b); Outline(b).Fill(g, b.ys[1], hn, -(t - 1), 0, D); } foreach (var q in bodies) if (q == b) Edges(q); else Edges(q); byte s0 = S; Roofs2(b); Faces(); Fronts(); TowerTop(); if (count > 0) { Use(b); Stacks1(b, count == 1 ? b.L * 0.7 : b.L * 0.5, b.Z * 0.62, Min(B(3), (b.L - B(2.2)) / (double)count), false, hn + Ridge(b) + B(1.5), B(0.7)); } Rooms(b); Stock(b, 1); if (roof == 0) Attic(b, b.L, b.L); else Board(b, n / 2 - (n > 2 ? 1 : 0), B(wide * 1.4));
            // the wheel at the side away from the tower, its axle in a pier, the trough above it
            int side = towerAt == 1 ? 1 : 0; g = side == 1 ? home.At(b.L, 0, 0, 0, true) : home; double r = Min(B(3.4), b.hn * 0.42); int ww = B(1.5), cz = b.Z / 2, cy = (int)r + V(4, 2, 1, 1); g = side == 1 ? home.At(b.L, 0, 0, 0, true) : home; MillWheel(g.At(0, 0, b.Z, 1), b.Z - cz, cy, -V(10, 5, 2, 1) - ww, -V(10, 5, 2, 1), r); int pz = V(10, 5, 2, 1) + ww + V(5, 3, 1, 1); g.Box(-pz - V(14, 7, 3, 2), 0, cz - V(14, 7, 3, 2), -pz, cy + V(8, 4, 2, 1), cz + V(14, 7, 3, 2), F); g.Box(-pz - V(16, 8, 3, 2), cy + V(8, 4, 2, 1), cz - V(16, 8, 3, 2), -pz + V(2, 1, 0, 0), cy + V(11, 6, 3, 2), cz + V(16, 8, 3, 2), T); g.Box(-pz, cy - V(4, 2, 1, 1), cz - V(4, 2, 1, 1), 0, cy + V(4, 2, 1, 1), cz + V(4, 2, 1, 1), W2);
            int ty = cy + (int)r + V(8, 4, 1, 1), ta = -pz + V(2, 1, 0, 0), tb = -V(8, 4, 1, 1), th = V(3, 2, 1, 1), z0 = cz - V(6, 3, 1, 1), z1 = b.Z + B(4); g.Box(ta, ty, z0, tb, ty + th, z1, W2); g.Box(ta, ty, z0, ta + th, ty + V(12, 6, 2, 2), z1, W); g.Box(tb - th, ty, z0, tb, ty + V(12, 6, 2, 2), z1, W); byte water = Mat(g, "BlueGlass"); g.Box(ta + th, ty + th, z0, tb - th, ty + V(8, 4, 2, 2) - (Q > 1 ? 0 : 0), z1, water); int m = Max(1, (z1 - cz - (int)r) / B(2.4)); for (int i = 0; i <= m; i++) { int z = z1 - V(6, 3, 1, 1) - i * B(2.4); if (z < cz + r + V(4, 2, 1, 1)) break; for (int s = 0; s < 2; s++) { int x = s == 0 ? ta : tb - V(6, 3, 1, 1); g.Box(x, 0, z, x + V(6, 3, 1, 1), ty, z + V(6, 3, 1, 1), W2); } g.Box(ta - V(3, 2, 0, 0), ty - V(5, 3, 1, 1), z, tb + V(3, 2, 0, 0), ty, z + V(6, 3, 1, 1), W2); } int fall = z0; g.Box(ta + th, cy + (int)(r * 0.72), fall - 1, tb - th, ty + V(8, 4, 2, 2), fall, water); int zb = cz - (int)r - V(10, 5, 1, 1); g.Box(-pz, 0, zb, 0, V(2, 1, 1, 1), z1, P); g.Box(-pz - V(4, 2, 1, 0), 0, zb, -pz, V(8, 4, 1, 1), z1, F); Stones(b, side, cz, cy);
        }
        /// <summary>The upper face of a flat roof at a place.</summary>
        int Dachhoehe(int x, int z) { int y = hn + B(3); while (y > hn - B(1) && g.Get(x, y - 1, z) == 0) y--; return y; }
        /// <summary>A lantern of glass on a flat roof, with two slopes (rund: a vault); along x.</summary>
        void Oberlicht(int x0, int z0, int x1, int z1, bool rund)
        {
            int y = Dachhoehe((x0 + x1) / 2, (z0 + z1) / 2), wall = B(rund ? 0.4 : 0.7), n = z1 - z0, step = V(18, 9, 5, 3), bar = V(2, 1, 1, 1), e0 = V(4, 2, 1, 1); g.Box(x0 + e0, y - V(8, 4, 1, 1), z0 + e0, x1 - e0, y, z1 - e0, 0); for (int z = z0; z < z1; z++) { double u = Abs(z + 0.5 - (z0 + z1) / 2.0) / (n / 2.0); int h = wall + (int)(rund ? n * 0.42 * Sqrt(Max(0, 1 - u * u)) : n * 0.3 * (1 - u)) + 1, h2 = Max(1, z == z0 || z == z1 - 1 ? 1 : h - (rund ? 1 + (int)(n * 0.42 * (Sqrt(Max(0, 1 - Sq(Max(0, u - 2.0 / n)))) - Sqrt(Max(0, 1 - u * u)))) + 1 : V(3, 2, 1, 1))); for (int x = x0; x < x1; x++) { bool end = x == x0 || x == x1 - 1, rib = (x - x0) % step < bar || x >= x1 - bar || z == z0 && (x - x0) % step < bar; if (end) for (int k = 0; k < h; k++) g.Set(x, y + k, z, k < V(3, 2, 1, 0) || k == h - 1 || Q < 3 && (z - z0) % step < bar ? B0 : G); else { g.Box(x, y + Min(h - 1, h2), z, x + 1, y + h, z + 1, rib || z == z0 && h < wall + 2 && false ? B0 : G); if (z == z0 || z == z1 - 1) g.Box(x, y, z, x + 1, y + h, z + 1, rib ? B0 : G); if (z == z0 || z == z1 - 1) g.Box(x, y, z, x + 1, y + V(3, 2, 1, 0), z + 1, B0); } } }
        }
        /// <summary>The words of the sign as great letters on a frame of iron; z: its face.</summary>
        void Dachschrift(Body b, int cx, int z)
        {
            if (text.Length == 0 || Q > 2) return; Use(b); var l = Letters(text); int k = l[0].Length; if (k == 0) return; int s = Max(1, Min((int)(b.L * 0.6) / k, V(5, 3, 1, 1))), a1 = cx + k * s / 2, y = hn, th = V(4, 2, 1, 1), up = V(30, 15, 4, 2); byte c = Mat(g, "RedGlass"); while (y < hn + B(2.4) && g.Get(cx, y, z + th) != 0) y++; for (int x = a1 - k * s; x <= a1; x += Max(3, k * s / 5)) { int xx = Min(x, a1 - V(2, 1, 1, 1)); g.Box(xx, hn - 1, z + th, xx + V(3, 2, 1, 1), y + up + 7 * s, z + th + V(3, 2, 1, 1), B0); } foreach (int yy in new[] { y + up - 1, y + up + 7 * s - 1 }) g.Box(a1 - k * s, yy, z + th, a1 + 1, yy + V(2, 1, 1, 1), z + th + V(2, 1, 1, 1), B0); if (Q < 2) g.Box(a1 - k * s, y + up + 3 * s, z + th, a1 + 1, y + up + 3 * s + 2, z + th + 2, B0);
            for (int r = 0; r < 7; r++) for (int i = 0; i < k; i++) if (l[r][k - 1 - i] == '#') g.Box(a1 - k * s + i * s, y + up + (6 - r) * s, z, a1 - k * s + (i + 1) * s, y + up + (7 - r) * s, z + th, c); for (int i = 0; i < k; i++) if (Q == 2) g.Set(a1 - k * s + i * s, y + up, z + th, B0);
        }
        /// <summary>A car that is being built: a frame with wheels, the body on it.</summary>
        void Wagen(int cx, int cz, int y, int what) { int hw = B(0.62), hl = B(1.45), wr = V(4, 2, 1, 1); byte c = what % 3 == 0 ? D : what % 3 == 1 ? Mat(g, "RedGlass") : B0; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) for (int a = -wr; a < wr; a++) for (int b = 0; b < 2 * wr; b++) if (Sq(a + 0.5) + Sq(b + 0.5 - wr) < wr * wr) g.Box(s < 0 ? cx - hw : cx + hw - V(3, 2, 1, 1), y + b, cz + e * hl * 6 / 10 + a, s < 0 ? cx - hw + V(3, 2, 1, 1) : cx + hw, y + b + 1, cz + e * hl * 6 / 10 + a + 1, M); g.Box(cx - hw + V(3, 2, 1, 1), y + wr, cz - hl, cx + hw - V(3, 2, 1, 1), y + wr + V(3, 2, 1, 1), cz + hl, B0); if (what % 4 == 3) return; g.Box(cx - hw + 1, y + wr + V(3, 2, 1, 1), cz - hl, cx + hw - 1, y + wr + V(10, 5, 2, 1), cz + hl, c); g.Box(cx - hw + V(2, 1, 1, 0), y + wr + V(10, 5, 2, 1), cz - hl / 4, cx + hw - V(2, 1, 1, 0), y + wr + V(18, 9, 3, 2), cz + hl * 3 / 4, G); g.Box(cx - hw + V(2, 1, 1, 0), y + wr + V(18, 9, 3, 2), cz - hl / 4, cx + hw - V(2, 1, 1, 0), y + wr + V(20, 10, 4, 3), cz + hl * 3 / 4, c); }
        void Motor(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(9), st, roof, foot); AddTower(b, 6, 6); b.row = (s, i, j) => { var r = Usual1(b, s, i); return i + 1 < st.Length && winKind != 6 ? r.With(q => q.high = Max(1.6, q.high - 1.15)) : r; }; Plan0(new Way { b = b, gate = n / 2, wide = 3, rich = true, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 3) : -1, hoist = hoist && st.Length > 1 ? Max(0, n / 2 - 2) : -1 }); Draw(); TowerTop(); Use(b);
            // stones set on their points between the storeys
            if (Q < 3) for (int s = 0; s < 4; s++) { var w = Face(g, 0, 0, b.L, b.Z, s); int len = s % 2 == 0 ? b.L : b.Z, k = s % 2 == 0 ? b.n : b.ks, r = V(9, 5, 1, 1); for (int i = 1; i < st.Length; i++) for (int j = 0; j < k; j++) { int c = Mid(len, k, j) / 2, y = b.ys[i] - B(0.62); if (w.Get(c, y, 0) != S || w.Get(c, y, -1) != 0 || w.Get(c, y - r, 0) != S) continue; for (int x = -r; x < r; x++) for (int v = -r; v < r; v++) if (Abs(x + 0.5) + Abs(v + 0.5) < r) w.Box(c + x, y + v, 0, c + x + 1, y + v + 1, V(3, 2, 0, 0), 0); for (int x = -r; x < r; x++) for (int v = -r; v < r; v++) if (Abs(x + 0.5) + Abs(v + 0.5) < r) w.Set(c + x, y + v, V(3, 2, 0, 0), D); } }
            if (b.roof == 0)
            {
                int xm = b.L * 45 / 100, zc = b.Z / 2, hz = Min(B(2.4), b.Z / 6); if (count == 0) xm = B(2.6); Oberlicht(xm, zc - hz, b.L - B(2.6), zc + hz, true); int m = Max(1, (int)(b.L / (double)B(5))), lz = Min(B(1.4), b.Z / 9); foreach (int z in new[] { b.Z * 20 / 100, b.Z * 80 / 100 }) for (int i = 0; i < m; i++) { int c = Edge(b.L, m, i) + (b.L / m) / 2; if (z - lz > t + V(6, 3, 1, 1)) Oberlicht(c - B(1.5), z - lz, c + B(1.5), z + lz, false); }
                if (count > 0) Stacks1(b, b.L * 0.24, b.Z / 2.0, Min(B(3.6), b.L * 0.4 / Max(1, count)), false, hn + B(6.5), B(1.5)); Dachschrift(b, b.L / 2, V(8, 4, 1, 1));
            }
            else if (count > 0) Stacks1(b, b.L * 0.24, b.Z * 0.6, Min(B(3.6), b.L * 0.4 / Max(1, count)), false, hn + Ridge(b) + B(4), B(1.3)); Rooms(b); if (Machines && Q < 3) { Use(b); int no = 0; Lines(b, b.ys[0], 3.4, 4.4, 2.6, B(0.7), B(1.5), B(1.4), (x, z, q) => Wagen(x, z, b.ys[0], no++)); Looms(b, 1, st.Length); }
        }
        /// <summary>The board of slate with dials and copper switches before an end wall; x: its back, dir: where it looks.</summary>
        void Schalttafel(int x, int dir, int z0, int z1, int y)
        {
            byte sl = Mat(g, "Slate"), wm = Mat(g, "WhiteMarble"), cu = Mat(g, "Copper"); int th = V(3, 2, 1, 1), h = B(2), one = B(1), k = Max(1, (z1 - z0) / one), f = dir > 0 ? x + th : x - th - 1; z1 = z0 + k * one; g.Box(dir > 0 ? x : x - th, y, z0, dir > 0 ? x + th : x, y + h, z1, sl); if (Q > 1) return;
            for (int i = 0; i <= k; i++) { int z = Min(z0 + i * one, z1 - V(2, 1, 1, 1)); g.Box(Min(x, f), y, z, Max(x, f) + (dir > 0 ? 1 : 0), y + h + 1, z + V(2, 1, 1, 1), B0); } g.Box(Min(x, f), y + h, z0, Max(x, f) + (dir > 0 ? 1 : 0), y + h + V(2, 1, 1, 1), z1, B0);
            for (int i = 0; i < k; i++) { int c = z0 + i * one + one / 2, q = V(4, 2, 1, 1); for (int a0 = -q; a0 < q; a0++) for (int b0 = -q; b0 < q; b0++) { double d = Sqrt(Sq(a0 + 0.5) + Sq(b0 + 0.5)); if (d < q) g.Set(f, y + B(1.55) + b0, c + a0, d > q - 1.2 || Q == 0 && a0 == b0 && a0 >= 0 ? B0 : wm); } foreach (int e in new[] { -1, 1 }) g.Box(f, y + B(0.75), c + e * V(4, 2, 1, 1) - V(1, 1, 0, 0), f + 1, y + B(1.1), c + e * V(4, 2, 1, 1) + V(1, 0, 1, 1), cu); }
        }
        /// <summary>Boilers and coal on the ground floor, the dynamos and the switchboard on the topmost one, goods on those between; all of them keep clear of the stairs.</summary>
        void Maschinen(Body b, int n)
        {
            Use(b); int k = Max(1, n / 2); if (b.ys.Length < 3) { for (int i = 0; i < k; i++) Dynamo(Mid(b.L, k, i) / 2, b.Z / 2); return; }
            int y1 = b.ys[1], o0 = b.L, o1 = 0, rand = V(6, 3, 1, 1), r = Min(B(0.9), Min((int)(b.L / (double)n * 0.3), (int)((y1 - fl) * 0.26))), z0 = b.Z / 2 + B(0.95), z1 = b.Z - t - B(0.75), vor = B(1.5); for (int x = t; x < b.L - t; x++) { int leer = 0; for (int z = t; z < b.Z - t; z++) if (g.Get(x, y1 - 1, z) == 0) leer++; if (leer > V(8, 4, 2, 1)) { o0 = Min(o0, x); o1 = Max(o1, x); } }
            
            bool Leer(int xa, int xb, int ya, int yb, int za, int zb) { int s = V(2, 1, 1, 1); for (int x = xa; x < xb; x += s) for (int z = za; z < zb; z += s) { if (g.Get(x, ya - 1, z) == 0) return false; for (int y = ya; y < yb; y += 2 * s) if (g.Get(x, y, z) != 0) return false; } return true; }
            // the boilers stand behind the row of columns, their fires look to the front; coal lies in the corner farthest from the stairs
            for (int j = 1; j < n - 1; j++) { int cx = Mid(b.L, n, j) / 2; if (cx + r + vor <= o0 || cx - r - vor >= o1) if (Leer(cx - r - rand, cx + r + rand, fl, fl + 2 * r + r / 2 + rand, z0 - V(2, 1, 0, 0), z1 + rand)) Boiler0(cx, fl, z0, z1, r); }
            bool links = o0 + o1 > b.L || o1 == 0; int ca = links ? t + B(0.3) : b.L - t - B(2.6), cz0 = t + B(0.4), cz1 = b.Z / 2 - B(1.3); byte ko = Mat(g, "Basalt"), k2 = Mat(g, "Lead"); if (cz1 - cz0 > B(1) && Leer(ca, ca + B(2.3), fl, fl + B(1.2), cz0, cz1)) for (int x = 0; x < B(2.3); x++) for (int z = cz0; z < cz1; z++) { double e = Min(Min(x, B(2.3) - 1 - x), Min(z - cz0, cz1 - 1 - z)) + 0.5; int h = Max(1, (int)(Min(B(0.95), e * 0.85) + (Hash01(x / 2, z / 2, 7) - 0.5) * V(4, 2, 1, 0))); for (int y = 0; y < h; y++) g.Set(ca + x, fl + y, z, Hash01(x, z, y) < 0.4 ? ko : k2); }
            int alt = fl, oben = b.ys.Length - 2; for (int i = 1; i < oben; i++) { int e = i; Lines(b, b.ys[i], 2.2, 2.2, 1.6, V(9, 5, 1, 1), V(9, 5, 1, 1), V(18, 9, 3, 2), (x, z, q) => { if (Hash01(x, z, e) < 0.6) Goods(x, z, b.ys[e], (int)(Hash01(z, e, x) * 97)); }); } fl = y1 = b.ys[oben]; int rd = Min(B(1.3), (int)((hn - fl) * 0.2)) + rand; for (int i = 0; i < k; i++) { int cx = Mid(b.L, k, i) / 2; if (Leer(cx - rd, cx + rd, y1, y1 + 2 * rd, b.Z / 2 - B(1.2), b.Z / 2 + B(1.2))) Dynamo(cx, b.Z / 2); }
            int xs = links ? t + B(0.95) : b.L - t - B(0.95), za2 = t + B(1.3), zb2 = b.Z - t - B(1.3); if (zb2 - za2 > B(2) && Leer(links ? xs - 2 : xs - rand, links ? xs + rand : xs + 2, y1, y1 + B(2.1), za2, zb2)) Schalttafel(xs, links ? 1 : -1, za2, zb2, y1); fl = alt;
        }
        void Kraft(int n, double wide, double[] st)
        {
            var b = Make(0, 0, n, wide, Deep(7), st, roof, foot); AddTower(b, 5, 5); Plan0(new Way { b = b, gate = n / 2, wide = 2, rich = true, d0 = dock ? 0 : -1, d1 = dock ? Max(1, n / 3) : -1, hoist = hoist && st.Length > 1 ? Max(0, n / 2 - 2) : -1 }); Draw(); TowerTop(); if (b.roof == 0) Attic(b, b.L, b.L); Rooms(b); if (Machines && Q < 3) Maschinen(b, n);
            // the chimneys stand behind the house on blocks of brick, pipes of copper lead to them
            int m = Min(count, 5); if (m == 0) return; g = home; byte cu = Mat(g, "Copper"); int zc = b.Z + B(4.6), hs = B(1.35), hy = B(2.6), py = Min(b.hn - B(0.9), B(5.4)), pr = V(5, 3, 1, 1), zp = b.Z + B(1.5); double step = m < 2 ? 0 : Min(B(8), b.L * 0.8 / (m - 1)); int X0(int i) => (int)Round(b.L / 2.0 + (i - (m - 1) / 2.0) * step);
            void Rohr(int x0, int y0, int z0, int x1, int y1, int z1) { int ax = Abs(x1 - x0), ay = Abs(y1 - y0), az = Abs(z1 - z0), len = Max(ax, Max(ay, az)); double r = pr / 2.0 + 0.2; int e = pr; for (int q = 0; q <= len; q++) { int cx = x0 + (x1 - x0) * q / Max(1, len), cy = y0 + (y1 - y0) * q / Max(1, len), cz = z0 + (z1 - z0) * q / Max(1, len); bool ring = Q < 3 && q % B(1.6) < V(2, 1, 1, 0); double rr = r + (ring ? V(1.5, 0.8, 0, 0) : 0); for (int u = -e; u <= e; u++) for (int v = -e; v <= e; v++) if (u * u + v * v <= rr * rr) g.Set(ax > 0 ? cx : cx + u, ay > 0 && ax == 0 && az == 0 ? cy : cy + (ax > 0 ? u : v), az > 0 && ax == 0 ? cz : cz + v, cu); } }
            for (int i = 0; i < m; i++) { int cx = X0(i); g.Box(cx - hs - V(3, 2, 1, 0), 0, zc - hs - V(3, 2, 1, 0), cx + hs + V(3, 2, 1, 0), V(8, 4, 1, 1), zc + hs + V(3, 2, 1, 0), F); g.Box(cx - hs, V(8, 4, 1, 1), zc - hs, cx + hs, hy, zc + hs, D); g.Box(cx - hs - V(2, 1, 1, 0), hy - V(6, 3, 1, 1), zc - hs - V(2, 1, 1, 0), cx + hs + V(2, 1, 1, 0), hy, zc + hs + V(2, 1, 1, 0), T); if (Q < 2) for (int s = 0; s < 4; s++) { var w = g.At(cx, 0, zc, s); w.Box(-B(0.5), B(0.7), -hs, B(0.5), B(1.9), -hs + V(3, 2, 0, 0), 0); w.Box(-B(0.5), B(0.7), -hs + V(3, 2, 0, 0), B(0.5), B(1.9), -hs + V(4, 3, 0, 0), M); } Rohr(cx, B(1.6), zp, cx, B(1.6), zc - hs); Rohr(cx, B(1.6), zp, cx, py, zp); }
            Rohr(Min(X0(0), b.L / 2 - B(2)), py, zp, Max(X0(m - 1), b.L / 2 + B(2)), py, zp); foreach (int x in new[] { b.L / 2 - B(2), b.L / 2 + B(2) }) Rohr(x, py, b.Z - 1, x, py, zp); Stacks0(b.L / 2.0, zc, step, false, hy, b.hn + B(9), B(1.05), false);
        }
        /// <summary>The gables of the upper storeys in the second stone.</summary>
        void Roofs2(Body b) { byte s = S; if (b.ys.Length > 2) S = D; Roofs(); S = s; }
        static readonly int[] HeadOf = { 0, 3, 3, 3, 3, 4, 2, 2, 2 }, PictureOf = { 0, 1, 2, 3, 4, 0, 0, 1, 0 };
        byte[] panes;
        Func<double, int, byte> Stain(double r, int lights)
        {
            panes ??= new[] { Mat(g, "BlueGlass"), Mat(g, "RedGlass"), Mat(g, "YellowGlass"), Mat(g, "GreenGlass"), Mat(g, "VioletGlass") }; double lw = 2 * r / Max(1, lights); int p = Max(V(12, 6, 3, 2), (int)lw + 2); if (Q > 1) return (u, y) => panes[(int)(Hash01((int)Floor(Abs(u)), y, 3) * 4.99)];
            return (u, y) => { double m = (u + r) / lw; m = (m - Floor(m) - 0.5) * lw; double v = y % p - p / 2.0 + 0.5, d = Abs(m) + Abs(v); if (lw / 2 - Abs(m) < V(3, 2, 1, 1) * 0.7) return panes[0]; if (d < p * 0.2) return panes[2]; if (d < p * 0.44) return panes[1]; return (y / p & 1) == 0 ? panes[3] : panes[4]; };
        }
        /// <summary>A window for a free place gap voxels wide; wide in blocks, high: from the sill to the point.</summary>
        Win Make(int gap, double wide, int high, int lights, bool big = true)
        {
            double k = win == 8 ? 0.42 : win == 5 ? 0.45 : win > 5 ? 0.85 : 1; int w = Max(V(5, 3, 1, 1), (int)Round(wide * k * U)); if (((w ^ gap) & 1) == 1) w += w > wide * k * U && w > 1 ? -1 : 1; if (Q > 2 || win == 8 || win == 5) lights = 1; if (Q == 2 && win != 3) lights = Min(lights, w < 14 ? 2 : 4); while (lights > 1 && w < V(18, 9, 5, 9) * Max(1, lights / 2.0)) lights -= 2; lights = Max(1, lights);
            var o = new Win { r = w / 2.0, head = HeadOf[win], kind = lights > 1 ? PictureOf[win] : 0, lights = lights, back = V(7, 4, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = S, G = G, B = M, M = T, S = D, sill = V(3, 2, 1, 0), so = V(3, 2, 1, 0), sw = V(3, 2, 1, 0), mull = V(w > 40 ? 3 : 2, 2, 1, 1), rows = V(12, 6, 0, 0) };
            if (Q == 2 && w > 5 && lights == 1) o.kind = 0; o.step = Q == 0 ? big ? new[] { 5, 5, 2, 2, -1, -1 } : new[] { 3, 3, -1 } : Q == 1 ? big ? new[] { 3, 1, -1 } : new[] { 2, -1 } : Q == 2 && w > 2 ? new[] { 0 } : new int[0]; if (win > 5 && Q < 2) { o.wedge = 11; o.key = false; if (T == S) o.T2 = D; }
            int up = Rise(o.head, o.r, (w & 1) == 0 ? 0.5 : 0); o.h = Max(V(6, 3, 1, 1), high - up); if (Q == 2 && lights > 1) o.Whole(o.kind == 2 && w < 8 ? 1 : o.kind); if (stained) o.stain = Stain(o.r, lights); return o;
        }
        /// <summary>One window, or three lancets side by side.</summary>
        void Lay(Pen w, int cx2, int y, int gap, double wide, int high, int lights, int thick, bool big = true)
        {
            if (win == 5 && Q < 3 && wide > 1.3) { var m = Make(gap, wide * 0.72, high, 1, false); var s = Make(gap, wide * 0.72, (int)(high * 0.82), 1, false); s.r = m.r; int off = (int)Ceiling(2 * m.r) + V(6, 4, 2, 1); Put(w, cx2, y, m, thick); Put(w, cx2 - 2 * off, y, s, thick); Put(w, cx2 + 2 * off, y, s, thick); return; }
            Put(w, cx2, y, Make(gap, wide, high, lights, big), thick);
        }
        /// <summary>A niche: the shape of an opening pressed into the wall.</summary>
        void Niche(Pen w, int cx2, int y, double wide, int high, byte back, int deep, bool ring = true) { int n = Max(1, (int)Round(wide * U)); if (((n ^ cx2) & 1) == 1) n++; var o = new Win { r = n / 2.0, head = win > 5 ? 2 : 3, back = deep, glass = 1, G = back, T = T }; o.step = ring && Q < 2 ? new[] { -1 } : new int[0]; o.h = Max(1, high - Rise(o.head, o.r, (n & 1) == 0 ? 0.5 : 0)); Put(w, cx2, y, o, deep + 1); }
        int sillLow, topLow, lean;
        double V(double f, double h, double q, double m) => Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m;
        int a0t, zr0, zr1, ridge; Func<int, int> flat;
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
        /// <summary>A tower. from: for each of its sides the height above which nothing stands before it; stages up to the bell floor yb and its top yt.</summary>
        void Tower(int x0, int z0, int n, int y0, int yb, int yt, int[] from, int[] levels, bool stout, int bells)
        {
            int x1 = x0 + n, z1 = z0 + n, th = n < B(4) ? Max(1, t * 2 / 3) : t; bool gothic = look < 5 && win < 6 || look == 7; corner = gothic || props > 2 ? Min(bw, n / 5) : Min(V(14, 7, 3, 1), n / 6); int c0 = corner; g.Box(x0 + th, Max(y0, fl), z0 + th, x1 - th, yt, z1 - th, 0); Shell(g, x0, z0, x1, z1, y0, yt, th, S); if (y0 == 0) { g.Box(x0, 0, z0, x1, fl, z1, P); }
            for (int i = 0; i < levels.Length; i++) if (levels[i] > y0 + th) g.Box(x0 + th, levels[i] - V(4, 2, 1, 1), z0 + th, x1 - th, levels[i], z1 - th, W); g.Box(x0 + th, yt - V(4, 2, 1, 1), z0 + th, x1 - th, yt, z1 - th, S);
            for (int s = 0; s < 4; s++)
            {
                var w = Face(g, x0, z0, x1, z1, s); int prev = y0 == 0 ? sillLow : y0; bool wall = false; for (int i = 0; i <= levels.Length; i++)
                {
                    int a0 = prev, a1 = i < levels.Length ? levels[i] : yt; prev = a1; if (a0 + (a1 - a0) / 3 < from[s] && !(a0 >= from[s])) { if (a1 - from[s] < (a1 - a0) / 2) continue; wall = true; } if (s == 0 && i == 0 && y0 == 0 && doorIn) continue; int f0 = Max(a0, from[s]); if (s == 0 && skipFront > f0) { if (a1 - skipFront < (a1 - a0) / 2) continue; f0 = skipFront; } if (wall && f0 > a0) { wall = false; if (i < levels.Length) continue; }
                    if (i == levels.Length) Bells(w, n, a0, a1, bells, th); else Stage(w, n, f0, a1, i, levels.Length, th);
                }
                if (gothic || props > 2) for (int e = 0; e < 2; e++) { int a0 = e == 0 ? 0 : n - c0; var st = new List<(int, int)>(); int b0 = V(20, 10, 4, 2), b1 = V(14, 7, 3, 1), b2 = V(8, 4, 2, 1); if (!stout) { b0 = V(8, 4, 2, 1); b1 = V(6, 3, 1, 1); b2 = V(4, 2, 1, 1); } if (from[s] <= sillLow + 2 && levels.Length > 1) { st.Add((yp + (levels[0] - yp) * 2 / 3, b0)); st.Add((levels[Max(0, levels.Length - 2)] + V(10, 5, 2, 1), b1)); } st.Add((yt - V(20, 10, 4, 2), b2)); Buttress(w, a0, a0 + c0, from[s] <= sillLow + 2 ? y0 : from[s], S, D, Q > 1 ? 1 : 2, Q > 1 ? 0 : 1, V(3, 2, 1, 1), st.ToArray()); }
                else if (Q < 3) { int o = V(4, 2, 1, 1); for (int e = 0; e < 2; e++) w.Box(e == 0 ? -o : n - c0, from[s] <= sillLow + 2 ? yp : from[s], -o, e == 0 ? c0 : n + o, yt, 0, look == 9 ? T : S); }
            }
            void Line(int y, bool big) { int k = big ? 0 : 1; if (look == 9) { Band(g, x0, z0, x1, z1, y - V(8, 4, 2, 1), T, Q == 0 ? new[] { 5, 5, 6, 7, 8, 9, 9, 9 } : Q == 1 ? new[] { 3, 4, 5, 5 } : Q == 2 ? new[] { 2, 2 } : new[] { 1 }); return; } Band(g, x0, z0, x1, z1, y - V(3, 2, 1, 1), gothic ? D : T, Q == 0 ? new[] { 3, 4, 5, 4, 2 } : Q == 1 ? new[] { 2, 3, 2 } : Q == 2 ? new[] { 1 } : new[] { 1 }); for (int s = 0; s < 4; s++) if (Q < 2 && y - V(12, 6, 0, 0) >= from[s]) Rail(Face(g, x0, z0, x1, z1, s), c0, n - c0, y - V(10, 6, 0, 0), -V(2, 1, 0, 0), 0, T, Q == 0 ? win > 5 ? Round0 : Pointed0 : win > 5 ? Round1 : Pointed1); }
            foreach (int y in levels) if (y > y0 + V(8, 4, 2, 1)) Line(y, false); Line(yt, true);
        }
        bool doorIn; int corner, skipFront;
        /// <summary>One storey of a tower below the bells.</summary>
        void Stage(Pen w, int n, int y0, int y1, int i, int of, int th)
        {
            int m0 = V(14, 7, 3, 1), m1 = V(18, 9, 3, 2), high = y1 - y0 - m0 - m1, c0 = corner, free = n - 2 * c0; if (high < V(20, 10, 5, 2)) return; double wide = free / (double)U; if (i == dialAt) { double dr = Min(high * 0.5, free * 0.4); dr = (n & 1) == 0 ? Floor(dr) : Floor(dr - 0.5) + 0.5; Dial(w, n, 2 * (y0 + m0) + high, dr, dialFace, dialMark, dialMark); if (Q < 2 && look < 7) Square(w, n / 2, y0 + m0 + high / 2, (int)dr + V(7, 4, 0, 0)); return; } if (look == 9) { if (high > B(5)) { Lay(w, n, y0 + m0 + high / 6, free, Min(1.8, wide * 0.4), Min(high * 2 / 3, B(4)), 1, th); return; } Oval(w, n, y0 + m0 + high / 2, Min(wide * U * 0.14, high * 0.3), Min(wide * U * 0.2, high * 0.42)); return; }
            if (look == 8) { if (i == of - 1 && of > 1) { if (clock) Dial(w, n, 2 * (y0 + m0) + high, Min(high * 0.5, free * 0.36), Mat(g, "Plaster"), Mat(g, "Iron"), Mat(g, "Iron")); else Lay(w, n, y0 + m0, free, 0.9, Min(high, B(2)), 1, th, false); } else Lay(w, n, y0 + m0 + high / 4, free, 1, Min(high * 2 / 3, B(2.4)), 1, th, false); return; }
            if (win > 5) { int cnt = Clamp(i + (look == 5 ? 1 : 0), 1, 3); Arcade(w, n, y0 + m0 + (high > B(3) ? high - B(3) : 0), free, Min(high, B(3)), cnt, th, false); return; }
            // three lancets, only the middle one with glass
            if (i > 1 && Q < 3) { int one = free / 3, h2 = Min(high, one * 7); for (int k = -1; k < 2; k++) if (k == 0) Lay(w, n, y0 + m0 + high - h2, one, one / (double)U * 0.55, h2, 1, th, false); else Niche(w, n + 2 * k * one, y0 + m0 + high - h2, one / (double)U * 0.55, h2, S, V(4, 2, 1, 1)); return; }
            Lay(w, n, y0 + m0, free, Min(2.4, wide * 0.5), Min(high, B(9)), 2, th);
        }
        bool clock; int dialAt = -1; byte dialFace, dialMark;
        /// <summary>Round arches on little columns, open or with glass.</summary>
        void Arcade(Pen w, int n, int y, int free, int high, int cnt, int th, bool bell)
        {
            if (Q > 2 && cnt > 1) { cnt = (n & 1) == 0 && free > 5 ? 2 : (n & 1) == 1 && free > 6 ? 3 : 1; if (cnt == 2) { for (int e = 0; e < 2; e++) { int x = n / 2 + (e == 0 ? -2 : 1); w.Box(x, y, 0, x + 1, y + Max(2, high), bell ? th : 1, bell ? (byte)0 : (byte)0); if (!bell) w.Box(x, y, 1, x + 1, y + Max(2, high), 2, G); } return; } }
            int col = V(5, 3, 1, 1), aw = Min(V(24, 12, 5, 2), (free - V(8, 4, 2, 1)) / cnt - col); if (((aw ^ n) & 1) != 0 && (cnt & 1) == 1) aw--; if (aw < 1) return; int pitchX = aw + col; if ((cnt & 1) == 0 && ((pitchX ^ n) & 1) != 0) { if (aw > 1) aw--; pitchX = aw + col; if (((pitchX ^ n) & 1) != 0) pitchX++; } int whole = cnt * pitchX - col, hd = win > 5 ? 2 : 3;
            for (int i = 0; i < cnt; i++) { int cx2 = n + (2 * i - cnt + 1) * pitchX; var o = new Win { r = aw / 2.0, head = hd, back = V(8, 4, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = S, G = G, B = M, M = T, rows = V(12, 6, 0, 0), step = Q == 0 ? new[] { 1, -1 } : new int[0], wedge = Q < 2 ? 9 : 0 }; o.h = Max(1, high - Rise(o.head, o.r, (aw & 1) == 0 ? 0.5 : 0)); if (bell) o.inside = (u, yy) => 0; else if (stained) o.stain = Stain(o.r, 1); Put(w, cx2, y, o, th); }
            for (int i = 1; i < cnt; i++) { int x = (n + (2 * i - cnt) * pitchX - col) / 2; int top = high - Rise(hd, aw / 2.0, (aw & 1) == 0 ? 0.5 : 0); w.Box(x, y, 0, x + col, y + top, th, 0); w.Box(x, y, V(4, 2, 0, 0), x + col, y + top, V(9, 5, 1, 1), T); if (Q < 2) { w.Box(x - 1, y + top - V(5, 3, 0, 0), V(2, 1, 0, 0), x + col + 1, y + top, V(12, 6, 0, 0), T); w.Box(x - 1, y, V(3, 1, 0, 0), x + col + 1, y + V(3, 1, 0, 0), V(10, 6, 0, 0), T); } }
            if (Q < 3) w.Box((n - whole) / 2 - V(4, 2, 1, 0), y - V(3, 2, 1, 0), -V(3, 2, 1, 0), (n + whole) / 2 + V(4, 2, 1, 0), y, V(8, 4, 1, 1), T);
        }
        /// <summary>The open floor of the bells.</summary>
        void Bells(Pen w, int n, int y0, int y1, int cnt, int th)
        {
            int m0 = V(16, 8, 3, 2), m1 = V(20, 10, 3, 2), c0 = corner, free = n - 2 * c0, high = y1 - y0 - m0 - m1; if (high < V(16, 8, 4, 2)) { m0 = V(6, 3, 1, 1); m1 = V(12, 6, 2, 1); high = y1 - y0 - m0 - m1; if (high < 2) return; } if (win > 5 && look != 9 && look != 8) { Arcade(w, n, y0 + m0, free, Min(high, B(4)), Max(2, cnt), th, true); return; } if (look == 9 || look == 8) cnt = 1;
            int one = free / cnt; for (int i = 0; i < cnt; i++)
            {
                double wide = one / (double)U * (cnt == 1 ? 0.5 : 0.62); var o = Make(cnt % 2 == 0 ? one : n, wide / (win == 5 ? 0.45 : win == 8 ? 0.42 : win > 5 ? 0.85 : 1), high, cnt == 1 && Q < 2 && win < 5 ? 2 : 1); int cx2 = n + (2 * i - cnt + 1) * one; if (((cx2 ^ (int)Round(2 * o.r)) & 1) == 1) cx2 += i < cnt / 2 ? 1 : -1; o.stain = null; var pic = o.Copy(); int sl = Q == 0 ? 6 : 3, keep = look == 9 || look == 8 ? 1 : 0; o.inside = (u, y) => { int k = pic.kind == 0 && pic.lights == 1 ? 1 : pic.In(u, y); if (k == 3) return 3; return keep == 1 && Q < 2 && y % sl < sl / 3 ? 2 : 0; }; o.B = W; Put(w, cx2, y0 + m0, o, th);
            }
        }
        /// <summary>A bell on its beam.</summary>
        void Bell(double cx, double cz, int y, int room)
        {
            byte c = Mat(g, "Bronze"); int r = V(12, 6, 3, 1), h = V(22, 11, 5, 2); if (room < 2 * r + V(8, 4, 2, 1)) { r = room / 3; h = r * 2; } if (r < 1) return; g.Box((int)(cx - room / 2.0), y, (int)cz - V(3, 2, 1, 1), (int)Ceiling(cx + room / 2.0), y + V(6, 3, 1, 1), (int)cz + V(3, 2, 1, 1), W); for (int i = 0; i < h; i++) { double k = i / (double)h, q = r * (k < 0.12 ? 1 : 0.66 + 0.3 * Pow(1 - k, 2.4)); if (k > 0.85) q *= 0.8; Drum(g, cx, cz, y - h + i, y - h + i + 1, Max(1, q), Q < 2 ? V(3, 2, 1, 1) : 0, 0, c); }
        }
        double tall = 1;
        static readonly string[] Net0 = { "################", "################", "######....######", "#####......#####", "###..........###", "##............##", "##............##", "##............##", "##............##", "###..........###", "#####......#####", "######....######", "################", "################" }, Net1 = { "########", "###..###", "##....##", "#......#", "#......#", "##....##", "###..###", "########" }, Net2 = { "####", "#..#", "#..#", "####" }, Net3 = { "##", "#." };
        /// <summary>An openwork parapet on the edge of a wall n long.</summary>
        void Parapet(Pen w, int n, int y, int o) { Rail(w, -o, n + o, y, -o, -o + V(5, 3, 1, 1), T, Q == 0 ? Net0 : Q == 1 ? Net1 : Q == 2 ? Net2 : Net3); w.Box(-o - V(1, 1, 0, 0), y + V(14, 8, 4, 2), -o - V(1, 1, 0, 0), n + o + V(1, 1, 0, 0), y + V(17, 9, 4, 2), -o + V(6, 4, 1, 1), T); }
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
        /// <summary>The top of a square tower: what stands on its walls at the height y.</summary>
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
        /// <summary>A small steep gable on a side of an octagon.</summary>
        void Gablet8(double cx, double cz, double r, double an, int y, double half, int rise, int thick)
        {
            double sn = Sin(an), cs = -Cos(an); int k = (int)(r * 1.2) + 3; for (int x = (int)cx - k; x <= cx + k; x++) for (int z = (int)cz - k; z <= cz + k; z++) { double dx = x + 0.5 - cx, dz = z + 0.5 - cz, v = r - dx * sn - dz * cs, u = Abs(dx * cs - dz * sn); if (v < 0 || v >= thick || u > half) continue; int top = (int)(rise * (1 - u / half)); int low2 = Max(0, top - V(7, 4, 2, 1) - (int)(rise / half)); g.Box(x, y, z, x + 1, y + low2, z + 1, S); g.Box(x, y + low2, z, x + 1, y + Max(1, top), z + 1, T); }
        }
        /// <summary>A dome. style 0: a half ball with ribs and a lantern, 1: an onion, 2: a small dome with a ball.</summary>
        void Domed(double cx, double cz, int y, double r, int sides, double high, int style)
        {
            if (style == 1) { Onion(cx, cz, y, r * 1.12, (int)(r * 2.5 * high), 0, K, K); return; } int h = (int)(r * 1.08 * high); double least = 1, top = style == 0 ? 0.24 : 0.05; Cap(g, cx, cz, y, h, sides, yy => { double k = yy / (double)h; return Max(least, r * Max(top, Sqrt(Max(0, 1 - k * k * (1 - top * top))))); }, V(6, 3, 2, 1), K, sides > 0 ? T : (byte)0, V(1.6, 1, 0.5, 0.4), sides > 0 ? null : (an, yy) => { double w = PI / 4, b = an / w - 0.5; return Q < 3 && Abs(b - Round(b)) * w * r * Sqrt(Max(0.05, 1 - Sq(yy / (double)h))) < V(1.8, 1, 0.6, 0.5) ? T : K; }); y += h - 1; if (style == 2) { Tip(cx, cz, y, 1, 0.8); return; }
            double lr = Max(V(5, 3, 2, 1), Round(r * 0.22)); int lh = (int)(lr * 2.4); Drum(g, cx, cz, y, y + V(4, 2, 1, 1), lr + V(3, 2, 1, 0), 0, 8, T); y += V(4, 2, 1, 1); Drum(g, cx, cz, y, y + lh, lr, V(4, 2, 1, 1), 8, T); if (lr > V(7, 4, 3, 3)) for (int s = 0; s < 8; s++) { var o = new Win { r = Max(1, Round(lr * 0.22)), head = 2, back = 1, T = T, inside = (u, yy) => 0 }; o.h = Max(1, lh - V(5, 3, 1, 1) - (int)o.r); PutRound(g, cx, cz, lr, 8, s * PI / 4, y + V(2, 1, 0, 0), o, V(5, 3, 2, 2)); } y += lh; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), lr + V(3, 2, 1, 1), 0, 8, T); y += V(3, 2, 1, 1); int ch = (int)(lr * 1.9); Cap(g, cx, cz, y, ch, 8, yy => Max(least, (lr + V(2, 1, 0, 0)) * Sqrt(Max(0, 1 - Sq(yy / (double)ch)))), 2, K); Tip(cx, cz, y + ch, 1, r > B(3) ? 1.2 : 0.9);
        }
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
        void Ballat2(Pen q, int wide, int ft, int y) { int c2 = wide, p = (c2 & 1) == 0 ? 2 : 1; if (Q > 1) { q.Box((c2 - p) / 2, y, ft / 2, (c2 + p) / 2, y + 1, ft / 2 + 1, T); return; } q.Box((c2 - p) / 2 - 1, y, ft / 2 - 2 + (Q == 1 ? 1 : 0), (c2 + p) / 2 + 1, y + V(3, 2, 0, 0), ft / 2 + 2 - (Q == 1 ? 1 : 0), T); double r = V(3, 1.5, 0, 0) + (p == 1 ? 0.5 : 0); int n = (int)Round(2 * r); for (int i = 0; i < n; i++) { double v = i + 0.5 - r, e = Max(0.5, Sqrt(Max(0, r * r - v * v))); q.Box((int)Round(c2 / 2.0 - e), y + V(3, 2, 0, 0) + i, (int)Round(ft / 2.0 - e), (int)Round(c2 / 2.0 + e), y + V(3, 2, 0, 0) + i + 1, (int)Round(ft / 2.0 + e), T); } }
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
        /// <summary>A way in: door leaves under a light, with a frame. style: 0 planks, 1 panels, 2 panes.</summary>
        void Door(Pen w, int cx2, int y, int wide, int doorH, int head, int style, int th, int frame = 1, bool light = true, bool key = false)
        {
            double r = wide / 2.0; bool even = (wide & 1) == 0; int beam = V(3, 2, 1, 0); var o = new Win { r = r, h = doorH + (light && head > 0 ? beam : 0) + (light && head == 0 ? V(12, 6, 3, 1) : 0), head = head, back = V(6, 3, 1, 1), glass = V(3, 2, 1, 1), T = T, T2 = S, M = T, G = G, B = Sash, key = key && Q < 2, wedge = frame == 4 && Q < 2 ? 11 : 0 };
            o.step = frame == 0 ? new int[0] : frame == 2 ? Q == 0 ? new[] { 5, 5, 3, 1, -1, -2, -2 } : Q == 1 ? new[] { 2, 1, -1, -1 } : Q == 2 ? new[] { 0, -1 } : new[] { 0 } : Q == 0 ? new[] { -1, -1, -2, -2, -1 } : Q == 1 ? new[] { -1, -2 } : Q == 2 ? new[] { -1 } : new[] { 0 }; for (int i = 0; i < 4; i++) o.doorPaint[4 + i] = new[] { W, W2, Mat(g, "Iron"), G }[i]; o.doorPaint[8] = T; var leaf = Leaves(r, doorH, wide > V(20, 10, 5, 2), style, Q); bool hole = open;
            o.inside = (u, yy) => { if (yy < doorH) return hole ? 0 : leaf(u, yy); if (yy < doorH + beam) return 8 + 16; double v = Abs(u); return Q < 2 && (v % V(9, 5, 1, 1) < 0.9 || yy == doorH + beam + V(9, 5, 1, 1)) ? 4 : 1; }; Put(w, cx2, y, o, th);
        }
        /// <summary>Two flights of steps along the wall that meet on a landing before the door.</summary>
        void TwinSteps(Pen w, int cx2, int landing, int high, int deep, byte c)
        {
            int rise = V(8, 4, 2, 1), run = V(8, 4, 2, 1), n = Max(1, high / rise), a = (cx2 - landing) / 2, b = (cx2 + landing) / 2, th = V(5, 3, 1, 1); w.Box(a, 0, -deep, b, high, 0, c); for (int s = 0; s < 2; s++) for (int i = 0; i < n; i++) { int x0 = s == 0 ? a - (i + 1) * run : b + i * run; w.Box(x0, 0, -deep, x0 + run, high - i * rise - (i == 0 ? rise : rise), 0, c); int hh = high - (i + 1) * rise + RailHigh; if (Q < 3) { w.Box(x0, 0, -deep - th, x0 + run, high - (i + 1) * rise + V(3, 2, 1, 1), -deep, T); if (Q < 2) for (int x = x0; x < x0 + run; x++) { bool bar = ((x - a) % V(6, 3, 1, 1) + V(6, 3, 1, 1)) % V(6, 3, 1, 1) < V(3, 1, 1, 1); if (bar) w.Box(x, high - (i + 1) * rise, -deep - th + 1, x + 1, hh, -deep - 1, T); w.Box(x, hh - V(3, 2, 0, 0), -deep - th, x + 1, hh, -deep, T); } else w.Box(x0, hh - 1, -deep - th, x0 + run, hh, -deep, T); } }
            if (Q < 3) { w.Box(a, 0, -deep - th, b, high, -deep, T); Balusters(w, a, b, high, -deep - th, T); for (int s = 0; s < 2; s++) { int x0 = s == 0 ? a - n * run - V(6, 3, 1, 1) : b + n * run; w.Box(x0, 0, -deep - th - V(1, 1, 0, 0), x0 + V(6, 3, 1, 1), RailHigh + V(2, 1, 0, 0), -deep + V(1, 1, 0, 0), T); if (Q < 2) Drum(w, x0 + V(3, 1.5, 0, 0), -deep - th / 2.0, RailHigh + V(2, 1, 0, 0), RailHigh + V(8, 4, 0, 0), V(3, 1.5, 0, 0), 0, 0, T); } }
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
    /// <summary>The block chosen in a menu, or the usual one.</summary>
    static byte Pick(Pen g, Args a, string menu, string usual) { string s = a.Text(menu); return Mat(g, s == "Auto" ? usual : s); }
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

    /// <summary>Four walls, t thick.</summary>
    static void Shell(Pen g, int x0, int z0, int x1, int z1, int y0, int y1, int t, byte c) { g.Box(x0, y0, z0, x1, y1, z0 + t, c); g.Box(x0, y0, z1 - t, x1, y1, z1, c); g.Box(x0, y0, z0 + t, x0 + t, y1, z1 - t, c); g.Box(x1 - t, y0, z0 + t, x1, y1, z1 - t, c); }
    /// <summary>A band round a rectangle: how far each row stands out, from below.</summary>
    static void Band(Pen g, int x0, int z0, int x1, int z1, int y, byte c, params int[] outs)
    {
        for (int i = 0; i < outs.Length; i++) { int o = outs[i], e = i + 1; while (e < outs.Length && outs[e] == o) e++; if (o > 0) { g.Box(x0 - o, y + i, z0 - o, x1 + o, y + e, z0, c); g.Box(x0 - o, y + i, z1, x1 + o, y + e, z1 + o, c); g.Box(x0 - o, y + i, z0, x0, y + e, z1, c); g.Box(x1, y + i, z0, x1 + o, y + e, z1, c); } i = e - 1; }
    }
    /// <summary>A pattern standing on or hanging at a wall, repeated from the middle; rows from the top. What is left over at the ends is solid.</summary>
    static void Rail(Pen w, int x0, int x1, int y, int z0, int z1, byte c, params string[] rows)
    {
        int n = rows[0].Length, len = x1 - x0, rest = len - len / n * n, a = x0 + rest / 2, b = x1 - (rest - rest / 2); for (int r = 0; r < rows.Length; r++) { int yy = y + rows.Length - 1 - r; for (int x = x0; x < x1; x++) { char h = x < a || x >= b ? '#' : rows[r][(x - a) % n]; if (h != '.' && h != ' ') w.Box(x, yy, z0, x + 1, yy + 1, z1, c); } }
    }
    /// <summary>Merlons from end to end of a wall.</summary>
    static void Merlons(Pen w, int x0, int x1, int y, int high, int mw, int gap, int z0, int z1, byte c, byte cap = 0, int capHigh = 1, int o = 1)
    {
        int len = x1 - x0, n = Max(2, (len + gap) / (mw + gap)); for (int i = 0; i < n; i++) { int x = x0 + Spread(n, len, mw, i); w.Box(x, y, z0, x + mw, y + high, z1, c); if (cap > 0) w.Box(x - (i > 0 ? o : 0), y + high, z0 - o, x + mw + (i < n - 1 ? o : 0), y + high + capHigh, z1 + o, cap); }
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
