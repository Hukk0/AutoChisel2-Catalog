using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class TownHallGenerator : IShapeGenerator
{
    public string Name => "TownHall";
    public string DisplayName => Lang.L("Town hall", "Ратуша");
    public string Description => Lang.L(
        "Town halls of fourteen kinds: Flemish Gothic with a tower, a cloth hall with a belfry, Brick Gothic with a show front, Renaissance with arcades and loggias, Baroque, half-timbered over an open hall, Nordic brick, French with pavilions, a Rococo palace with a curved balcony and more. Bays, storeys, towers and their tops, gables, dormers, arcades, balconies and windows can be changed. Materials are real blocks of the game. Inside are floors, beams, posts and steps.",
        "Ратуши четырнадцати видов: фламандская готика с башней, суконные ряды с дозорной башней, кирпичная готика с ажурным фасадом, ренессанс с аркадами и лоджиями, барокко, фахверк над открытым залом, северный кирпич, французская с павильонами, дворец рококо с изогнутым балконом и другие. Меняются число осей и этажей, башни и их верх, щипцы, слуховые окна, аркады, балконы и окна. Материалы — настоящие блоки игры. Внутри перекрытия, балки, столбы и лестницы.");

    static readonly string[] Kinds = {
        "Brabant|Flemish Gothic with a tower|Фламандская готика с башней", "Leuven|Flemish Gothic, all stone lace|Фламандская готика, каменное кружево", "Belfry|Cloth hall with a belfry|Суконные ряды с дозорной башней", "Screen|Brick Gothic with a show front|Кирпичная готика с ажурным фасадом", "Pillars|Brick gable with pillars|Кирпичный щипец со столбами", "Weser|Northern Renaissance with an arcade|Северный ренессанс с аркадой",
        "Loggias|Three storeys of loggias|Лоджии в три яруса", "Baroque|Baroque with twin steps|Барокко с двойной лестницей", "Timber|Half-timbered over an open hall|Фахверк над открытым залом", "Nordic|Nordic brick with a great tower|Северный кирпич с большой башней", "Market|Market hall on pillars|Торговый зал на столбах", "French|French with pavilions|Французская с павильонами", "Georgian|Georgian with a portico|Георгианская с портиком", "Rococo|Rococo palace with a curved balcony|Дворец рококо с изогнутым балконом" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    static readonly string[] Towers = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Middle|Before the middle|Перед серединой", "Left|At the left corner|На левом углу", "Right|At the right corner|На правом углу", "Both|At both corners|На обоих углах", "Behind|Behind the roof|За крышей", "Ridge|Turret on the ridge|Башенка на коньке" };
    static readonly string[] Tops = { "Auto|As the kind has it|Как у вида", "Gablets|Spire between steep gables|Шпиль среди острых щипцов", "Flat|Openwork parapet and pinnacles|Ажурный парапет и фиалы", "Openwork|Octagon with an openwork spire|Восьмерик с ажурным шпилем", "Saddle|Saddle roof with stepped gables|Двускатная крыша со ступенчатыми щипцами", "Pyramid|Pyramid|Шатёр", "Helm|Rhenish helm|Рейнский шлем", "Onion|Onion|Луковица", "Needle|Needle|Игла", "Bell|Bell roof with a lantern|Колокол с фонариком", "Battle|Battlements|Зубцы", "Gallery|Octagon with galleries and a lantern|Восьмерик с галереями и фонарём", "Crown|Open lantern with a crown|Открытый фонарь с короной" };
    static readonly string[] Grounds = { "Auto|As the kind has it|Как у вида", "Windows|Windows|Окна", "Arcade|Open arcade in the wall|Открытая аркада в стене", "Porch|Arcade before the wall with a terrace|Аркада перед стеной с террасой", "Shops|Wide shop windows|Широкие витрины" };
    static readonly string[] Roofs = { "Auto|As the kind has it|Как у вида", "Gable|Gables at the ends|Щипцы по торцам", "Front|Gable to the front|Щипец на фасад", "Hip|Hipped|Вальмовая", "Mansard|Mansard|Мансардная", "Flat|Almost flat behind a parapet|Почти плоская за парапетом" };
    static readonly string[] Gables = { "Auto|As the kind has it|Как у вида", "Straight|Straight, coped|Прямые", "Stepped|Stepped|Ступенчатые", "Neck|Neck|С шеей", "Bell|Bell-shaped|Колоколом", "Curved|Curved, round top|Фигурные", "Volutes|With volutes and a pediment|С волютами и фронтоном", "Rounds|Steps with round tops|Ступени с полукружиями" };
    static readonly string[] Fronts = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "One|One|Один", "Two|Two|Два", "Three|Three|Три" };
    static readonly string[] Dorms = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "One|One row|Один ряд", "Two|Two rows|Два ряда", "Three|Three rows|Три ряда" };
    static readonly string[] Crowns = { "Auto|As the kind has it|Как у вида", "Eaves|Eaves|Свес крыши", "Lace|Openwork parapet|Ажурный парапет", "Balusters|Balustrade|Балюстрада", "Battle|Battlements|Зубцы", "Attic|High parapet with a crest|Высокий аттик с гребнем" };
    static readonly string[] Turrets = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Front|Two at the front|Две спереди", "Four|At all corners|На всех углах" };
    static readonly string[] Windows = { "Auto|As the kind has it|Как у вида", "Tracery|Pointed, stone tracery|Стрельчатые с каменным узором", "Lancet|Pointed, narrow|Стрельчатые узкие", "Cross|Straight, stone cross|Прямые с каменным крестом", "Round|Round-headed|Полукруглые", "Pairs|Round-headed pairs|Парные полукруглые", "Segment|Low-arched|Лучковые", "Straight|Straight with a cornice|Прямые с карнизом", "Tudor|Low pointed, three lights|Тюдоровские тройные" };
    static readonly string[] Piers0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Strips|Flat strips|Плоские лопатки", "Pilasters|Pilasters|Пилястры", "Shafts|Gothic shafts with figures|Готические тяги с фигурами", "Halves|Half columns|Полуколонны", "Buttresses|Buttresses|Контрфорсы", "Blocks|Strips of blocks|Рустованные лопатки" };
    static readonly string[] Signs = { "Cock|Weathercock|Петушок", "Ball|Ball|Шар", "Star|Star|Звезда", "Cross|Cross|Крест", "None|Nothing|Ничего" };
    static readonly string[] YesNo = { "Auto|As the kind has it|Как у вида", "Yes|Yes|Да", "No|No|Нет" };
    static readonly string[] Doors = { "Closed|Doors closed|Двери закрыты", "Open|Open doorway|Открытый проём" };
    static readonly string[] Insides = { "Floors|Floors, posts, steps|Перекрытия, столбы, лестница", "Empty|Only walls and roof|Только стены и крыша" };
    const string Stones = "Auto Claystone ClayBricks Sandstone SandBricks Limestone LimeBricks Chalk ChalkBricks Granite GraniteBricks GraniteCobble GraniteAged Andesite AndesiteBricks AndesiteCobble Basalt BasaltBricks Shale ShaleBricks Slate Conglomerate Phyllite PhylliteBricks Bauxite Travertine WhiteMarble GreenMarble RedMarble RedBrick OrangeBrick TanBrick BrownBrick CreamBrick BlackBrick Clinker Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubGreen DaubAsh Oak Larch Pine Walnut Aged";
    const string Covers = "Auto TileGray TileRed TileOrange TileBrown TileBlack TileCream TileTan TileCopper Slate Lead OldCopper Copper GreenMarble Gold Aged Oak Larch";
    const string Glasses = "Glass Quartz GreenGlass BlueGlass VioletGlass RedGlass YellowGlass SmokyGlass VintageGlass";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Menu("scale", "Scale", "Масштаб", Scales, 2), Slider("bays", "Bays of the front (0: as the kind)", "Осей на фасаде (0 — как у вида)", 0, 0, 13), Slider("storeys", "Storeys (0: as the kind)", "Этажей (0 — как у вида)", 0, 0, 5), Slider("deep", "Depth, blocks (0: as the kind)", "Глубина, блоков (0 — как у вида)", 0, 0, 30), Slider("high", "Height of the storeys, %", "Высота этажей, %", 100, 70, 150),
        Menu("ground", "Ground floor", "Нижний этаж", Grounds), Menu("tower", "Tower", "Башня", Towers), Menu("top", "Top of the tower", "Верх башни", Tops), Slider("rise", "Height of towers and spires, %", "Высота башен и шпилей, %", 100, 50, 180), Menu("turrets", "Corner turrets", "Угловые башенки", Turrets), Menu("roof", "Roof", "Крыша", Roofs), Menu("gable", "Shape of the gables", "Форма щипцов", Gables), Menu("fronts", "Gables on the front", "Щипцы на фасаде", Fronts), Menu("dormers", "Dormers", "Слуховые окна", Dorms), Menu("crown", "Edge of the roof", "Край крыши", Crowns),
        Menu("windows", "Windows", "Окна", Windows), Menu("piers", "Between the windows", "Между окнами", Piers0), Menu("clock", "Clock", "Часы", YesNo), Menu("sign", "Signs on the tops", "Знаки наверху", Signs), Menu("door", "Doors", "Двери", Doors), Menu("inside", "Inside", "Внутри", Insides),
        Menu("wall", "Walls", "Стены", Some(Stones)), Menu("trim", "Trim: windows, gables", "Отделка: окна, щипцы", Some(Stones)), Menu("dark", "Second trim", "Вторая отделка", Some(Stones)), Menu("foot", "Foot of the walls", "Цоколь", Some(Stones)), Menu("cover", "Roof tiles", "Кровля", Some(Covers)), Menu("spire", "Tops of the towers", "Верхи башен", Some(Covers)), Menu("glass", "Glass", "Стекло", Some(Glasses)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new Hall(a, a.On("mirror") ? pen.Mirror() : pen).Build();
        pen.S.BlockAligned = a["scale"] == 0; GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }

    // ---- the hall: x along the front from its left corner, z into the building, y from the ground ----
    sealed class Hall
    {
        readonly Args a; Pen g; readonly int Q, U, H, kind; int look, sign; byte S, T, D, F, R, R2, K, K2, G, M, W, W2, P, B0;
        int t, fl, hn, yp, win, over, bw, props, L, Z, n, ks, more, towerAt, topKind, hang, roof, gk, fronts, dorm, crown, pier, ground, ns, mid0, mid1, out0, tw, hz; bool stained, clocks; double bay, pitch; double[] st; int[] ys; Row[] front, side; Func<int, int> rows; Plan p;
        int V(int f, int h, int q, int m) => g.V(f, h, q, m);
        int B(double b) => (int)Round(b * U);
        int Or(string id, int usual) => a[id] > 0 ? a[id] : usual;
        public Hall(Args a, Pen p) { this.a = a; g = p; Q = p.Q; U = p.U; H = U / 2; kind = a["kind"]; }
        static readonly string[] Usual = {   // bays, width of one, more for the middle one, depth, tower, its top, turrets, roof, slope, gables, front gables, dormers, edge, piers, ground floor, look
            "7 3 1 12 2 11 1 1 170 2 1 1 2 4 3 0", "7 3 0 11 1 3 3 1 210 1 1 4 2 4 1 0", "9 3 0 12 2 3 3 3 110 1 1 1 4 1 2 2", "6 4 0 16 1 5 1 1 150 2 1 1 1 1 2 3", "5 3 0 20 1 5 1 2 170 2 1 1 1 1 2 3", "9 3 0 13 7 9 1 3 130 6 4 2 3 1 3 5",
            "5 3 0 13 6 9 1 3 90 6 1 1 5 1 1 5", "9 3 0 13 7 9 1 4 100 5 2 2 1 3 1 9", "4 3 0 11 7 8 2 1 190 2 1 2 1 1 2 8", "9 3 0 14 4 12 1 3 80 1 1 1 4 2 2 6", "4 3 0 8 7 9 1 3 120 1 1 1 1 1 2 6", "9 3 0 14 7 9 1 4 100 5 1 2 3 5 1 9", "7 3 0 11 7 11 1 3 80 1 1 1 3 1 1 9", "11 3 1 15 1 9 1 4 100 5 1 2 1 3 1 9" };
        static readonly string[] Floors0 = { "5 5 6", "5 5 5", "5 6", "5 6", "5 5", "5 6", "5 5 4", "4 5 4", "4 4", "5 7", "4 4", "5 6", "4 4", "5 5" };
        static readonly string[] Blocks0 = {   // walls, trim, second trim, foot, roof, tops
            "Limestone Limestone Basalt LimeBricks TileBlack Limestone", "Limestone Chalk LimeBricks LimeBricks TileGray Lead", "Claystone Sandstone Claystone Granite TileGray Sandstone", "RedBrick RedBrick BlackBrick GraniteCobble TileRed OldCopper", "RedBrick BlackBrick BlackBrick GraniteCobble TileRed TileCopper", "RedBrick Sandstone SandBricks Granite OldCopper OldCopper",
            "DaubYellow Limestone LimeBricks LimeBricks TileRed OldCopper", "DaubPink Plaster Limestone Granite TileRed OldCopper", "Plaster Oak Walnut GraniteCobble TileOrange TileOrange", "RedBrick BrownBrick Limestone Granite OldCopper Gold", "RedBrick Limestone LimeBricks Granite TileGray Lead", "Chalk ChalkBricks Limestone LimeBricks TileGray Lead", "RedBrick Plaster Plaster GraniteBricks TileGray Lead", "DaubYellow Plaster Limestone Granite TileBlack Lead" };
        void Setup()
        {
            var u = Array.ConvertAll(Usual[kind].Split(' '), int.Parse); var b = Blocks0[kind].Split(' '); S = Pick(g, a, "wall", b[0]); T = Pick(g, a, "trim", b[1]); D = Pick(g, a, "dark", b[2]); F = Pick(g, a, "foot", b[3]); R = Pick(g, a, "cover", b[4]); K = K2 = Pick(g, a, "spire", b[5]); R2 = R;
            G = Mat(g, a.Text("glass")); M = Mat(g, "Lead"); W = Mat(g, "Oak"); W2 = Mat(g, "Walnut"); P = Mat(g, "GraniteBricks"); Sash = Mat(g, kind == 7 || kind > 10 ? "Plaster" : kind < 5 ? "Lead" : "Birch"); Back = kind == 3 || kind == 4 ? Mat(g, "Plaster") : D; Shut = W2; Mate = Back; dialFace = Mat(g, kind == 7 || kind > 11 ? "Plaster" : "Basalt"); dialMark = Mat(g, kind == 7 || kind > 11 ? "Iron" : "Gold");
            n = a["bays"] > 0 ? a["bays"] : u[0]; bay = u[1]; more = u[2] * U; int d = a["deep"] > 0 ? Max(6, a["deep"]) : u[3]; look = u[15]; sign = new[] { 1, 3, 2, 0, 4 }[a["sign"]]; B0 = Mat(g, kind == 9 || kind == 12 || kind == 7 ? "Gold" : "Iron"); tall = a["rise"] / 100.0;
            towerAt = Or("tower", u[4]) - 1; topKind = Or("top", u[5]); hang = Or("turrets", u[6]) - 1; roof = Or("roof", u[7]) - 1; pitch = u[8] / 100.0; gk = Or("gable", u[9]) - 1; fronts = Or("fronts", u[10]) - 1; dorm = Or("dormers", u[11]) - 1; crown = Or("crown", u[12]) - 1; pier = Or("piers", u[13]) - 1; ground = Or("ground", u[14]) - 1; clocks = a["clock"] == 1 || a["clock"] == 0 && kind != 1 && kind != 3 && kind != 4;
            var f = Array.ConvertAll(Floors0[kind].Split(' '), double.Parse); ns = a["storeys"] > 0 ? a["storeys"] : f.Length; st = new double[ns]; double hi = a["high"] / 100.0; for (int i = 0; i < ns; i++) { double v = (i == ns - 1 && ns >= f.Length ? f[f.Length - 1] : f[Min(i, f.Length - 1)]) * hi; st[i] = Q == 0 ? Max(3, Round(v)) : Max(3, Round(v * 2) / 2); }
            t = V(16, 8, 3, 2); fl = V(16, 8, 4, 2) * (kind == 7 ? 2 : 1); yp = fl + V(6, 3, 1, 1); over = V(6, 3, 1, 1); bw = V(20, 10, 5, 2); props = kind < 2 ? 3 : 1; L = B(n * bay) + more; Z = B(d); ks = Max(1, (int)Round(d / bay)); rows = Rows(pitch, V(4, 2, 1, 1)); th0 = V(12, 6, 3, 2); win = look < 5 ? 1 : 6;
            ys = new int[ns + 1]; ys[0] = fl; for (int i = 0; i < ns; i++) ys[i + 1] = ys[i] + B(st[i]); hn = ys[ns]; front = new Row[ns]; side = new Row[ns]; for (int i = 0; i < ns; i++) { front[i] = Usual1(i); int w = a["windows"]; if (w > 0) front[i] = Chosen(front[i], w); side[i] = front[i]; }
            // a part of the front that stands out
            mid0 = mid1 = -1; out0 = 0; if (kind == 7 || Franz || kind == 5 && fronts > 0) { int m = n < 5 ? 1 : n < 9 ? (n & 1) == 0 ? 2 : 3 : (n & 1) == 0 ? 4 : 3; if (n > 2) { mid0 = (n - m) / 2; mid1 = mid0 + m; out0 = V(16, 8, 3, 1); } }
            tw = B(kind == 2 ? 8 : kind == 9 ? 7 : kind == 6 ? 5 : kind == 0 ? 6 : 6); tw = Min(tw, Min(L / 2, Z) / U * U); if (((tw ^ L) & 1) == 1) tw++; if (towerAt == 1 && ((tw / U ^ L / U) & 1) == 1) tw += tw + U <= Min(L * 2 / 3, Z) ? U : -U; tw = Max(tw, B(3));
            if (roof == 1 || kind == 4) gk = Max(gk, 0); p = New(); p.Rect(0, 0, L, Z); if (mid0 >= 0) p.Rect(Edge(L, n, mid0, more), -out0, Edge(L, n, mid1, more), B(1)); if (Pav) for (int s = 0; s < 2; s++) p.Rect(s == 0 ? -out0 : L - PavW, -out0, s == 0 ? PavW : L + out0, Z);
        }
        bool Pav => Franz && n > 4; int PavW => Edge(L, n, 1, more);
        Plan New() { int m = B(5); return new Plan(-m, -m, L + m, Z + m); }
        /// <summary>The windows of a storey as the kind has them.</summary>
        Row Usual1(int i)
        {
            double h = st[i]; bool low = i == 0, last = i == ns - 1; switch (kind)
            {
                case 0: if (low) return new Row { head = 5, lights = 2, pic = 2, wide = 1.9, high = Min(3, h - 1.6), sill = 1, frame = 2, rows = 1 }; return new Row { head = 3, lights = 2, pic = 1, wide = 1.75, high = h - 1, sill = 0.45, frame = 2, rows = 1 };
                case 1: return new Row { head = 3, lights = 2, pic = 1, wide = 1.6, high = h - 1.5, sill = 0.7, frame = 2, rows = 1, hood = last ? 0 : 7 };
                case 2: return new Row { head = 3, lights = 2, pic = low ? 0 : 1, wide = 1.6, high = h - 1.9, sill = 0.9, frame = 2, rows = 1 };
                case 3: return new Row { head = 3, lights = 2, pic = 1, wide = 2, high = h - 2, sill = 1, frame = 2, rows = 1 };
                case 4: return new Row { head = 3, lights = 2, pic = 0, wide = 1.4, high = h - 1.9, sill = 1, frame = 2, rows = 1 };
                case 5: return new Row { head = 0, lights = 2, cross = true, wide = 1.7, high = low ? 2.7 : h - 2.6, sill = low ? 0.8 : 1.1, frame = 1, hood = low ? 1 : 6, rows = 2, apron = low ? 0 : 1 };
                case 6: return new Row { head = 2, lights = 1, wide = 1.3, high = h - 2, sill = 0.8, frame = 1, rows = 2 };
                case 7: return new Row { head = low ? 1 : 0, wide = 1.25, high = low ? 2.1 : last ? 1.9 : 2.9, sill = low ? 1 : 0.8, frame = 1, hood = low ? 0 : last ? 0 : 6, rows = 3, apron = low ? 0 : 1, key = low || last };
                case 8: return new Row { head = 0, lights = 2, wide = 1.5, high = 1.6, sill = 1.2, frame = 0, rows = 1 };
                case 9: return low ? new Row { head = 2, wide = 1.1, high = 2.6, sill = 1, frame = 0, rows = 2 } : new Row { head = 2, wide = 1.05, high = h - 1.8, sill = 0.8, frame = 0, rows = 5, hood = 0 };
                case 10: return new Row { head = 0, lights = 2, cross = true, wide = 1.7, high = 2.1, sill = 0.9, frame = 3, rows = 2, hood = 0 };
                case 11: return new Row { head = low ? 2 : 0, wide = 1.3, high = low ? 3 : h - 2.6, sill = low ? 0.8 : 0.9, frame = 1, hood = low ? 0 : 6, key = low, rows = 3, apron = low ? 1 : 1 };
                case 13: return new Row { head = 1, wide = low ? 1.45 : 1.35, high = low ? h - 1.9 : h - 1.8, sill = low ? 0.7 : 0.9, frame = 1, hood = low ? 0 : 1, key = true, rows = 4, apron = low ? 1 : 0 };
                default: return new Row { head = 0, wide = 1.15, high = 2.2, sill = low ? 0.9 : 0.8, frame = 0, hood = 8, rows = 3, shut = false };
            }
        }
        static Row Chosen(Row r, int w) => r.With(q => { q.cross = false; q.lights = 1; q.pic = 0; q.hood = 0; q.frame = 1; q.key = false; switch (w) { case 1: q.head = 3; q.lights = 2; q.pic = 1; q.frame = 2; q.wide = 1.7; break; case 2: q.head = 4; q.frame = 2; q.wide = 0.9; break; case 3: q.head = 0; q.lights = 2; q.cross = true; q.wide = 1.7; break; case 4: q.head = 2; q.wide = 1.3; q.key = true; break; case 5: q.head = 2; q.lights = 2; q.pic = 1; q.wide = 1.8; break; case 6: q.head = 1; q.wide = 1.3; q.frame = 4; break; case 7: q.head = 0; q.wide = 1.2; q.hood = 1; break; default: q.head = 5; q.lights = 3; q.pic = 2; q.wide = 2; q.hood = 5; q.frame = 2; break; } });
        Pen Face0(int s) => Face(g, 0, 0, L, Z, s);
        bool InMid(int i) => mid0 >= 0 && i >= mid0 && i < mid1;
        bool InPav(int i) => Pav && (i == 0 || i == n - 1);
        /// <summary>Something else stands before this place of a wall.</summary>
        static bool Shut0(Pen w, int cx2, int half, int y0, int y1) { for (int i = 0; i < 9; i++) { int x = cx2 / 2 + (i % 3 - 1) * half, y = y0 + (i / 3) * (y1 - y0) / 2; if (w.Get(x, y, -1) != 0 || w.Get(x, y, 0) == 0) return true; } return false; }
        /// <summary>The place of a window belongs to an arch that is cut later.</summary>
        bool Behind(int s, int i, int c, int half) { if (kind == 10 && ground == 1 && i == 0) return true; if (s % 2 == 0 || !(kind == 6 || ground == 1 && i == 0)) return false; int z = s == 1 ? Z - c / 2 : c / 2; return z - half < B(kind == 6 ? 3 : 3.5) + t; }
        int doorX => L; bool TowerMid => towerAt == 1;
        public void Build()
        {
            Setup(); Walls(); TowerWalls(); Facades(); Edges(); var kept = new List<byte[]>(); foreach (var q in towers) kept.Add(Hollow(q, null)); Roofs(); for (int i = 0; i < kept.Count; i++) Hollow(towers[i], kept[i]); TowerTops(); Entrance(); Inside();
        }
        /// <summary>A tower above the eaves, walls and all: read (null) or put back, so that no roof runs through it or hangs in its openings.</summary>
        byte[] Hollow((int x0, int z0, int x1, int z1) q, byte[] was)
        {
            if (towerAt == 6) return null; int m = q.x1 - q.x0, d = q.z1 - q.z0, h = Max(0, topY - hn); var r = was ?? new byte[m * d * h]; int i = 0; for (int y = 0; y < h; y++) for (int z = 0; z < d; z++) for (int x = 0; x < m; x++, i++) if (was == null) r[i] = g.Get(q.x0 + x, hn + y, q.z0 + z); else g.Set(q.x0 + x, hn + y, q.z0 + z, was[i]); return r;
        }
        void Walls()
        {
            p.Fill(g, 0, yp, -(t - 1), V(4, 2, 1, 0), F); p.Band(g, yp, T, Outs("321", "21", "1", "0")); p.Fill(g, fl - V(4, 2, 1, 1), fl, -9999, -t, P); p.Fill(g, yp, hn, -(t - 1), 0, S);
        }
        // ---- the four sides ----
        void Facades()
        {
            for (int s = 0; s < 4; s++)
            {
                var w = Face0(s); int len = s % 2 == 0 ? L : Z, k = s % 2 == 0 ? n : ks, extra = s % 2 == 0 ? more : 0; if (kind == 8) { Timbered(w, len, k, s); continue; }
                for (int i = 0; i < ns; i++)
                {
                    var r = s == 0 ? front[i] : side[i]; if (r == null) continue; if (i == 0 && s == 0 && ground > 0) { if (ground == 1) continue; if (ground == 3) r = new Row { head = 0, wide = bay * 0.72, high = st[0] - 1.5, sill = 0.45, frame = 1, cols = 3, rows = 1 }; else r = r.With(q => { q.hood = 0; q.high = Min(q.high, st[0] - 2); }); } if (s == 2 && kind != 1) r = r.With(q => { q.hood = 0; q.apron = 0; });
                    if (s == 0 && kind == 6) continue; if (s % 2 == 1 && r.wide * U > len / (double)k * 0.7) r = r.With(q => q.wide = len / (double)k * 0.6 / U);
                    for (int b = 0; b < k; b++)
                    {
                        int c = Mid(len, k, b, extra), z = s == 0 && InMid(b) ? out0 : s == 0 && InPav(b) ? out0 : s % 2 == 1 && Pav ? out0 : 0; var q = z == 0 ? w : w.At(0, 0, -z); int gap = Edge(len, k, b + 1, extra) - Edge(len, k, b, extra), y = ys[i] + Max(1, B(r.sill)); if (i == 0) y = Max(y, yp + V(7, 4, 2, 1)); if (Shut0(q, c, (int)(r.wide * U * 0.42), y, y + B(r.high) - 1) || Behind(s, i, c, (int)(r.wide * U * 0.5) + V(8, 4, 1, 1))) continue; if (s == 0 && i == 0 && b >= DoorA && b < DoorB) continue;
                        var rr = r; if (r.wide * U + V(14, 7, 2, 1) > gap) rr = r.With(o => { o.hood = o.hood == 0 ? 0 : 1; }); if (InPav(b) && s == 0 && i > 0) rr = r.With(o => { o.wide *= 1.25; }); Window(q, c, y, gap, rr, t, (Min(b, k - 1 - b) & 1) == 1);
                    }
                }
                Pierced(w, len, k, s, extra);
            }
        }
        int DoorA => (n - 1) / 2; int DoorB => n / 2 + 1;
        void Pierced(Pen w, int len, int k, int s, int extra)
        {
            if (kind == 6 && s == 0) return; int from = ground == 2 && s == 0 ? ys[1] : ground == 1 && s == 0 ? ys[Min(1, ns)] : yp; if (kind == 1 || kind == 0) from = ns > 1 ? Max(from, kind == 0 ? ys[1] - B(0.4) : yp) : yp; int to = hn - V(5, 3, 1, 1); if (pier == 0 || to - from < B(2)) return; bool each = pier == 3 || pier == 5 && kind != 11;
            for (int e = 0; e <= k; e++)
            {
                int x = Edge(len, k, e, extra), z = 0; if (s == 0 && (mid0 >= 0 && e >= mid0 && e <= mid1 || Pav && (e < 2 || e > k - 2)) || s % 2 == 1 && Pav) z = out0; var q = w.At(0, 0, -z); int nn = len, off = 0; if (z > 0 && s == 0 && mid0 >= 0 && e >= mid0 && e <= mid1) { off = Edge(len, k, mid0, extra); nn = Edge(len, k, mid1, extra) - off; } else if (z > 0 && s == 0 && Pav) { off = e < 2 ? -out0 : L - PavW; nn = PavW + out0; if (e == 0) x = -out0; if (e == k) x = L + out0; } if (off != 0) q = q.At(off, 0, 0);
                int low = s % 2 == 1 && ground == 1 && x > 0 && x < len && Behind(s, 0, 2 * x, V(8, 4, 2, 1)) ? ys[Min(1, ns)] : from; if (s == 0 && 2 * e == k) low = Max(low, ys[Min(1, ns)]); if (to - low < B(1.5)) continue;   // the door is in the middle: the pier over it starts one storey up
                if (each) for (int i = 0; i < ns; i++) { int y0 = Max(low, i == 0 ? yp : ys[i]), y1 = i == ns - 1 ? to : ys[i + 1] - V(4, 2, 1, 1); if (y1 - y0 < B(1.5) || Shut0(q, 2 * (x - off) + (e == 0 ? 4 : e == k ? -4 : 0), 0, y0, y1)) continue; Pier(q, nn, x - off, y0, y1, pier, kind == 1 || i > 0); }
                else if (!Shut0(q, 2 * (x - off) + (e == 0 ? 4 : e == k ? -4 : 0), 0, (low + to) / 2, to - 2)) Pier(q, nn, x - off, low, to, pier);
            }
        }
        // ---- courses and the edge of the roof ----
        void Edges()
        {
            for (int i = 1; i < ns; i++) Course(p, ys[i] + (kind == 0 || kind == 1 ? V(3, 1, 0, 0) : 0), kind == 5 || Franz ? 4 : kind == 7 && i > 1 ? 0 : kind == 7 || kind == 12 ? 1 : 0, T); if (kind == 7 || kind == 11) for (int s = 0; s < 4; s++) Rustic(s == 0 && mid0 >= 0 ? Face0(s) : Face0(s), s % 2 == 0 ? L : Z, yp + V(4, 2, 0, 0), ys[Min(1, ns)] - V(8, 4, 1, 1));
            if (kind == 11) { for (int s = 0; s < 2; s++) Rustic(g.At(s == 0 ? -out0 : L - PavW, 0, -out0), PavW + out0, yp + V(4, 2, 0, 0), ys[Min(1, ns)] - V(8, 4, 1, 1)); } if (mid0 >= 0 && kind != 5) Rustic(g.At(Edge(L, n, mid0, more), 0, -out0), Edge(L, n, mid1, more) - Edge(L, n, mid0, more), yp + V(4, 2, 0, 0), ys[Min(1, ns)] - V(8, 4, 1, 1));
            Course(p, hn, look < 5 && kind != 2 ? 3 : kind == 12 || kind == 6 || kind == 10 ? 4 : kind == 8 ? 0 : kind == 9 ? 3 : 2, T); if (crown == 0) return; int o = V(6, 3, 1, 1);
            var q = New(); q.Rect(-o, -o, L + o, Z + o); if (mid0 >= 0) q.Rect(Edge(L, n, mid0, more) - o, -out0 - o, Edge(L, n, mid1, more) + o, B(1)); if (Pav) for (int s = 0; s < 2; s++) q.Rect(s == 0 ? -out0 - o : L - PavW - o, -out0 - o, s == 0 ? PavW + o : L + out0 + o, Z + o);
            q.Fill(g, hn - V(2, 1, 1, 1), hn, -V(20, 10, 4, 2), 0, T); int hh = Crown0(q, hn);
            if (crown == 1 && Q < 4) for (int s = 0; s < 4; s++) { if (roof == 0 && s % 2 == 1 || roof == 1 && s % 2 == 0) continue; int len = s % 2 == 0 ? L : Z, k = s % 2 == 0 ? n : ks; var w = Face0(s); for (int e = 0; e <= k; e++) { int x = Edge(len, k, e, s % 2 == 0 ? more : 0), r = V(5, 3, 1, 1); if (Q > 1) x = Clamp(x, 0, len); if (w.Get(x == 0 ? 1 : x - 1, hn + 2, -o - 3) != 0) continue; Pinnacle(w, 2 * x, -V(4, 2, 0, 0), hn, r, V(24, 12, 5, 2), V(24, 12, 6, 3), T, T); } }
        }
        /// <summary>The parapet on the edge of a plan; the height of it.</summary>
        int Crown0(Plan q, int y)
        {
            int th = V(6, 3, 1, 1); if (crown == 1 || crown == 2)
            {
                var pat = crown == 1 ? Q == 0 ? Net0 : Q == 1 ? Net1 : Q == 2 ? Net2 : Net3 : Q == 0 ? Bal0 : Q == 1 ? Bal1 : Q == 2 ? Bal2 : Bal3; Around(q, y, -th + 1, 0, T, pat); q.Fill(g, y + pat.Length, y + pat.Length + V(3, 2, 1, 1), -th, V(1, 1, 0, 0), T); if (crown == 2 && Q < 3) for (int s = 0; s < 4; s++) { if (roof == 0 && s % 2 == 1 || roof == 1 && s % 2 == 0) continue; int len = s % 2 == 0 ? L : Z, k = s % 2 == 0 ? n : ks; var w = Face0(s); for (int e = 0; e <= k; e++) { int x = Edge(len, k, e, s % 2 == 0 ? more : 0), pw = V(8, 4, 2, 1), ox = V(6, 3, 1, 1), xa = Clamp(x - pw / 2, -ox, len + ox - pw); int z = s == 0 && InMid(Min(e, k - 1)) && e >= mid0 && e <= mid1 ? out0 : 0; if (w.Get(xa + 1, y + 1, -ox - z) == 0) { z = out0; if (w.Get(xa + 1, y + 1, -ox - z) == 0) continue; } w.Box(xa, y, -ox - z, xa + pw, y + pat.Length + V(5, 3, 1, 1), -ox - z + V(8, 4, 1, 1), T); if (Q < 2) { double cx = xa + pw / 2.0, cz = -ox - z + V(4, 2, 0, 0); int yy = y + pat.Length + V(5, 3, 0, 0); Urn(w, cx, cz, yy); } } } return pat.Length + V(3, 2, 1, 1);
            }
            if (crown == 3) { int hh = V(12, 6, 2, 1); q.Fill(g, y, y + hh, -V(8, 4, 1, 1), 0, S); q.Fill(g, y + hh - V(2, 1, 0, 0), y + hh, -V(9, 5, 1, 1), V(1, 1, 0, 0), T); string on = Q == 0 ? new string('#', 16) + new string('.', 12) : Q == 1 ? "########......" : Q == 2 ? "####..." : "##.."; var r = new string[V(16, 8, 4, 2)]; for (int i = 0; i < r.Length; i++) r[i] = on; Around(q, y + hh, -V(8, 4, 1, 1) + V(1, 1, 1, 1), 0, S, r); var cap = new string[V(2, 1, 0, 0)]; for (int i = 0; i < cap.Length; i++) cap[i] = on; if (cap.Length > 0) Around(q, y + hh + r.Length, -V(8, 4, 1, 1), 1, T, cap, true); return hh + r.Length; }
            // an attic with blind arches and a crest
            int ah = B(1.8), ath = V(10, 5, 2, 1); q.Fill(g, y, y + ah, -ath + 1, -V(3, 1, 0, 0), S); q.Fill(g, y, y + V(4, 2, 1, 1), -ath + 1, 0, T); q.Fill(g, y + ah - V(4, 2, 1, 1), y + ah, -ath, V(2, 1, 0, 0), T); if (Q < 3) { var arch = Q == 0 ? new List<string> { "################", "#####......#####", "###..........###", "##............##" } : Q == 1 ? new List<string> { "########", "##....##", "#......#" } : new List<string> { "####", "#..#" }; while (arch.Count < ah - V(8, 4, 2, 2)) arch.Add(arch[arch.Count - 1]); Around(q, y + V(4, 2, 1, 1), -V(3, 1, 0, 0) + 1, 0, T, arch.ToArray()); }
            Around(q, y + ah, -V(6, 3, 1, 1) + 1, 0, T, Q == 0 ? new[] { "......####......", "......####......", ".....######.....", "......####......", ".......##.......", "......####......", "##...######...##", "###.########.###", "################", "################" } : Q == 1 ? new[] { "...##...", "..####..", "...##...", "#.####.#", "########" } : Q == 2 ? new[] { ".##.", "####" } : new[] { "#." }); return ah + V(10, 5, 2, 1);
        }
        void Urn(Pen w, double cx, double cz, int y) { double k = V(1.0, 0.55, 0, 0); void R1(double r, int a0, int b0) { Drum(w, cx, cz, y + (int)(a0 * k), y + Max((int)(a0 * k) + 1, (int)(b0 * k)), Max(1, r * k), 0, 0, T); } R1(2.6, 0, 2); R1(1.4, 2, 4); R1(3, 4, 5); R1(4.2, 5, 9); R1(3.4, 9, 11); R1(4, 11, 12); R1(2, 12, 14); R1(1, 14, 17); }
        /// <summary>A pattern along the edge of a plan between two depths (0: its last voxels); rows from the top. The corners are solid. lid: only over what stands there.</summary>
        void Around(Plan q, int y, int from, int to, byte c, string[] rows, bool lid = false)
        {
            if (rows.Length == 0) return; int len = rows[0].Length, deep = 1 - from; for (int x = q.X; x < q.X + q.W; x++) for (int z = q.Z; z < q.Z + q.D; z++) { int f = q.Far(x, z); if (f < from || f > to) continue; if (lid) { bool on = false; for (int k = 0; k < 9; k++) on |= g.Get(x + k % 3 - 1, y - 1, z + k / 3 - 1) != 0; if (!on) continue; } bool sd = false, fr = false; for (int k = 1; k <= deep; k++) { sd |= !q.In(x - k, z) || !q.In(x + k, z); fr |= !q.In(x, z - k) || !q.In(x, z + k); } int mid = sd && !fr ? Z : L, v = 2 * (sd && !fr ? z : x) + 1 - mid; int s = ((int)Floor(v / 2.0 + len / 2.0) % len + len) % len; for (int r = 0; r < rows.Length; r++) if (rows[r][s] != '.' || sd && fr) g.Set(x, y + rows.Length - 1 - r, z, c); }
        }
        // ---- roofs ----
        int eav => crown == 0 ? over : crown == 4 ? -V(8, 4, 1, 1) : -V(3, 2, 1, 0);   // how far the roof stands out; behind a parapet it begins inside
        /// <summary>The slope of the roof up to its ridge.</summary>
        int Lift(int e) => rows(Min(e, (roof == 0 ? Z : roof == 1 ? L : Min(L, Z)) / 2 - 1 + eav));
        void Roofs()
        {
            int th = V(6, 3, 2, 1), o = eav; if (roof == 3) { rows = e => { int steep = B(3.1), run = V(4, 2, 1, 1); int e2 = e / run * run; int k = (int)(steep / 2.4); return e2 < k ? (int)(e2 * 2.4) + th : steep + (int)((e2 - k) * 0.42) + th; }; } else if (roof == 4) rows = Rows(0.3, V(6, 3, 2, 2));
            if (kind == 4 && roof == 1) { PillarGable(); return; } if (kind == 3 && roof == 0) { Screen(); return; }
            int gt = V(12, 6, 3, 2); switch (roof)
            {
                case 0: Roof(g, gt / 2, -o, L - gt / 2, Z + o, hn, true, rows, th, R); for (int s = 1; s < 4; s += 2) GableWall(Face0(s), Z, gt, ks); break;
                case 1: Roof(g, -o, gt / 2, L + o, Z - gt / 2, hn, false, rows, th, R); for (int s = 0; s < 4; s += 2) GableWall(Face0(s), L, gt, n); break;
                default:
                    {
                        var q = New(); if (roof == 3 && Pav) { q.Rect(0, 0, L, Z); if (mid0 >= 0) q.Rect(Edge(L, n, mid0, more), -out0, Edge(L, n, mid1, more), B(1)); q.Hip(g, hn, o, rows, th, R); Pavilions(o, th); }
                        else { q.Rect(0, 0, L, Z); if (roof == 2) Roof(g, -o, -o, L + o, Z + o, hn, L >= Z, rows, th, R, 3, 1.15); else q.Hip(g, hn, o, rows, th, R); } int e = (Min(L, Z) - 1) / 2 + o, top = hn + rows(e); if (Q < 2 && L > Z && roof != 4) g.Box(Z / 2, top - 1, Z / 2 - V(3, 1, 0, 0), L - Z / 2, top + V(3, 2, 0, 0), (Z + 1) / 2 + V(3, 1, 0, 0), R); break;
                    }
            }
            Meet(); FrontGables(); Dormers();
        }
        /// <summary>The walls go up to the underside of the roof.</summary>
        void Meet() { for (int x = p.X; x < p.X + p.W; x++) for (int z = p.Z; z < p.Z + p.D; z++) { int f = p.Far(x, z); if (f > 0 || f < 1 - t) continue; int y = hn, lid = hn + rows(eav + t + 1) + 2; while (y < lid && g.Get(x, y, z) == 0) y++; if (y < lid && y > hn) g.Box(x, hn, z, x + 1, y, z + 1, S); } }
        /// <summary>A gable on a wall with windows or niches in it.</summary>
        void GableWall(Pen w, int len, int gt, int k)
        {
            int rise = rows(len / 2 - 1 + eav) + V(7, 4, 1, 1), cope = V(5, 3, 1, 1), o = V(2, 1, 0, 0), kindOf = gk == 0 ? 0 : gk == 1 ? 1 : gk == 2 ? 3 : gk == 3 ? 4 : gk == 4 ? 5 : gk == 5 ? 6 : 8, steps = Max(3, Min(11, len / Max(2, V(26, 13, 6, 3)) / 2 + 1)); int[] top = new int[len]; if (kindOf > 0) top = Gable(kindOf, len, kindOf == 1 ? rise + V(4, 2, 1, 1) : (int)(rise * 1.06), steps); for (int x = 0; x < len; x++) top[x] = Max(top[x], rows(Max(0, Min(x, len - 1 - x) + eav)) + (kindOf == 0 ? V(6, 3, 1, 1) : V(2, 1, 1, 0)));
            Raise(w, top, hn, 0, gt, S, kindOf == 1 && look > 1 && look < 5 ? D : T, cope, o, kindOf == 1); int peak = hn + top[len / 2]; if (!(hang > 1 && kind == 1) && !Taken(w, len / 2, gt / 2, gt)) Tip2(w, len, gt, peak);
            if (kindOf == 1 && look < 2 && Q < 3) { }
            // rows of openings as wide as the gable is at their height
            int every = Max(B(3.6), V(30, 15, 8, 5)), y = hn + V(10, 5, 2, 1); for (int r = 0; r < 4; r++, y += every) { int high = (int)(every * 0.62), need = y + high - hn + V(12, 6, 2, 1), a = 0; while (a < len / 2 && top[a] < need) a++; int free = len - 2 * a - V(10, 5, 2, 1); if (free < V(14, 7, 3, 2)) break; if (r > 0 && Q < 3) w.Box(a + V(4, 2, 1, 1) - 0, y - V(5, 3, 1, 1), -V(2, 1, 1, 1), len - a - V(4, 2, 1, 1), y - V(2, 1, 0, 0), 0, T); int step = (int)(U * bay * 0.95), m = Max(1, free / step); if ((m & 1) != (r == 0 ? k & 1 : 1) && m > 1) m--; var row = new Row { head = side[ns - 1].head, lights = r == 0 ? side[ns - 1].lights : 1, pic = side[ns - 1].pic, cross = false, wide = side[ns - 1].lights > 1 && r == 0 ? 1.3 : 0.9, high = high / (double)U, frame = side[ns - 1].frame, rows = 1, sill = 0, blind = false }; for (int i = 0; i < m; i++) Window(w, len + (2 * i - m + 1) * step, y, step, row, gt); }
        }
        void Tip2(Pen w, int len, int gt, int y) { if (look < 5) { if (Q < 3) Pinnacle(w, len, gt, y, V(5, 3, 1, 1), V(8, 4, 2, 1), V(16, 8, 4, 2), T, T); else w.Box((len - 1) / 2, y, gt / 2, len / 2 + 1, y + 1, gt / 2 + 1, T); } else Ballat2(w, len, gt, y); }
        void Dormers()
        {
            if (dorm < 1 || roof == 4) return; int style = kind == 1 || kind == 0 ? 7 : kind == 2 ? 7 : kind == 5 ? 6 : kind == 7 ? 3 : kind == 11 ? 5 : kind == 8 ? 1 : kind == 9 ? 2 : roof == 3 ? 3 : 0; for (int s = 0; s < 4; s++)
            {
                if (roof == 0 && s % 2 == 1 || roof == 1 && s % 2 == 0 || kind == 3 && roof == 0 && s == 0) continue; int len = s % 2 == 0 ? L : Z, k = s % 2 == 0 ? n : ks, other = s % 2 == 0 ? Z : L; var w = Face0(s); if (roof > 1 && s % 2 == 1 && k < 3) continue; int deepest = other / 2 + eav; bool end = roof == 2 && L >= Z == (s % 2 == 1); Func<int, int> slope = e => Lift(end ? (int)(e * 1.15) : e); for (int r = 0; r < dorm; r++)
                {
                    int wide = Max(V(22, 11, 5, 4), (int)(U * (1.5 - 0.22 * r))), wallH = Max(V(14, 7, 3, 2), (int)(U * (1.35 - 0.2 * r))); if (roof == 3) { wide = (int)(U * 1.6); wallH = B(1.15); if (r > 0) break; } if (dorm > 1 && roof != 3) wallH = Min(wallH, Max(V(14, 7, 3, 2), (int)(deepest * (dorm > 2 ? 0.27 : 0.36) * pitch * 0.72))); int from = roof == 3 ? V(2, 1, 0, 0) : V(8, 4, 1, 1) + (int)(r * deepest * (dorm > 2 ? 0.27 : 0.36)) + (crown > 0 ? V(6, 3, 1, 1) : 0); if (rows(from + eav) + wallH + wide * 0.6 > rows(deepest - 1)) break;
                    int m = r % 2 == 0 ? k : k - 1; if (dorm < 3 && k > 4 && roof != 3) m = r == 0 ? (k + 1) / 2 : k / 2; for (int i = 0; i < m; i++)
                    {
                        int c = m == k ? Mid(len, k, i, s % 2 == 0 ? more : 0) : m == k - 1 && r % 2 == 1 && dorm > 2 ? 2 * Edge(len, k, i + 1, s % 2 == 0 ? more : 0) : m == (k + 1) / 2 ? Mid(len, k, Min(k - 1, 2 * i + (k % 2 == 0 && i >= m / 2 ? 1 : 0)), s % 2 == 0 ? more : 0) : Mid(len, k, Min(k - 1, 2 * i + 1), s % 2 == 0 ? more : 0); if (roof > 1) { int side0 = Min(c / 2, len - c / 2); if (side0 < from + wide) continue; } if (roof < 2 && Min(c / 2, len - c / 2) < wide) continue;
                        int zf = s == 0 && InMid(i) && roof == 3 && m == k ? from - out0 : from; if (s == 0 && fronts > 0 && Hit(c / 2, wide / 2)) continue; if (Taken(w, c / 2, from, wide)) continue; if (roof == 3 && mid0 >= 0 && s == 0 && InMid(i)) continue; Dormer(w, c, wide, wallH, zf, hn, eav, slope, style, new Row { head = look < 5 ? 3 : style == 3 ? 1 : style == 6 || style == 5 ? 0 : 2, lights = look < 5 && r == 0 ? 2 : 1, wide = 0.95, high = 1.5 - 0.2 * r, frame = 0, rows = 1, sill = 0 }, kind == 8 ? S : style == 7 || kind == 13 ? T : style == 2 ? R : S, R, 1, style == 7 ? 2.2 : 1);
                    }
                }
            }
        }
        readonly List<(int c, int h)> taken = new List<(int, int)>();
        bool Hit(int c, int h) { foreach (var q in taken) if (Abs(c - q.c) < h + q.h + V(6, 3, 1, 0)) return true; return false; }
        /// <summary>A tower stands on this place of the roof.</summary>
        bool Taken(Pen w, int x, int z, int wide) { w.Where(x, z, out int wx, out int wz); g.Where(0, 0, out int ox, out int oz); foreach (var q in towers) { int m = wide / 2 + V(4, 2, 1, 1); g.Where(q.x0, q.z0, out int ax, out int az); g.Where(q.x1 - 1, q.z1 - 1, out int bx, out int bz); if (wx > Min(ax, bx) - m && wx < Max(ax, bx) + m && wz > Min(az, bz) - m && wz < Max(az, bz) + m) return true; } return false; }
        readonly List<(int x0, int z0, int x1, int z1)> towers = new List<(int, int, int, int)>();
        void FrontGables()
        {
            if (mid0 >= 0) MiddleTop(); if (fronts < 1 || roof == 1 || Franz || kind == 7) return; int style = gk == 0 ? 0 : gk == 1 ? 4 : gk == 2 ? 8 : gk == 3 ? 8 : gk == 4 ? 5 : gk == 5 ? 6 : 4; for (int i = 0; i < fronts; i++)
            {
                bool mid = fronts % 2 == 1 && i == fronts / 2; if (mid && (towerAt == 1 || mid0 >= 0)) continue; int c = fronts == 1 ? L : fronts == 2 ? (i == 0 ? L / 2 : 2 * L - L / 2) : i == 0 ? Mid(L, n, Max(0, (n - 1) / 6), more) : i == 2 ? 2 * L - Mid(L, n, Max(0, (n - 1) / 6), more) : L; int wide = Min((int)(L * 0.26), B(bay * 2)); if (fronts > 1 && i == 0) c = Max(c, wide + V(16, 8, 4, 2)); else if (fronts > 1 && i == fronts - 1) c = Min(c, 2 * L - wide - V(16, 8, 4, 2)); if (Hit(c / 2, wide / 2)) continue; taken.Add((c / 2, wide / 2));
                var row = side[ns - 1].With(q => { q.hood = 0; q.high = Min(q.high, 1.9); q.apron = 0; q.wide = Min(q.wide, wide / (double)U * 0.4); }); Dormer(g, c, wide, B(1.6), 0, hn, eav, Lift, style, row, S, R, 2, Max(1.15, pitch * 0.85));
            }
        }
        Action Do13;
        /// <summary>What stands over the part of the front that stands out.</summary>
        void MiddleTop()
        {
            int x0 = Edge(L, n, mid0, more), x1 = Edge(L, n, mid1, more), len = x1 - x0; if (towerAt == 1) return; taken.Add(((x0 + x1) / 2, len / 2)); var w = g.At(x0, 0, -out0); if (kind == 5) { int gt = V(12, 6, 3, 2), wallH = B(2.2); var row = front[ns - 1].With(q => { q.hood = 0; q.apron = 0; q.high = 1.8; }); Dormer(w, len, len, wallH, 0, hn, eav, e => Lift(Max(0, e - out0)), 6, null, S, R, 1, 1.35); int m = mid1 - mid0; for (int i = 0; i < m; i++) Window(w, Mid(len, m, i), hn + V(12, 6, 2, 1), len / m, row, gt); Window(w, len, hn + wallH + V(12, 6, 2, 1), len / 2, row.With(q => q.high = 1.5), gt); if (Q < 3) w.Box(0, hn + wallH - V(4, 2, 1, 1), -V(3, 2, 1, 1), len, hn + wallH, 0, T); return; }
            int rise = Max(B(1.4), (int)(len * (kind == 13 ? 0.27 : 0.2))), dp = (int)(Z * 0.4); if (kind == 7 || kind == 13) { if (kind == 13) { if (clocks) { double r = Max(1.5, rise * 0.27); if (((int)Round(2 * r) + len & 1) == 1) r += 0.5; double ry = 2 * (hn + rise * 0.42); Do13 = () => { for (int x = 0; x < len; x++) for (int yy = hn; yy < hn + rise; yy++) if (Sq(x + 0.5 - len / 2.0) + Sq(yy + 0.5 - ry / 2) < Sq(r)) w.Box(x, yy, -V(8, 4, 1, 1), x + 1, yy + 1, V(6, 3, 1, 1), T); Dial(w.At(0, 0, -V(8, 4, 1, 1)), len, (int)ry, r, dialFace, dialMark, dialMark); }; } } Triangle(w, 0, len, hn, -V(7, 4, 1, 1), V(8, 4, 2, 1), rise, true); for (int x = -0; x < len; x++) { int h = Max(1, (int)Round(rise * (Min(x, len - 1 - x) + 1.0) / (len / 2.0))); for (int z = V(8, 4, 2, 1); z < dp; z++) { int rb = rows(Max(0, z - out0 + eav)); if (rb >= h) break; w.Box(x, hn + Max(0, Max(rb - 2, h - V(5, 3, 1, 1))), z, x + 1, hn + h, z + 1, R); } } for (int i = 0; i < 3 && Q < 3; i++) { int cx = i == 0 ? V(4, 2, 1, 1) : i == 1 ? len - V(4, 2, 1, 1) : len / 2; if (i < 2) w.Box(cx - V(4, 2, 1, 1), hn, -V(5, 3, 1, 1), cx + V(4, 2, 1, 1), hn + V(4, 2, 1, 1), V(8, 4, 2, 1), T); Urn(w, cx, V(1, 1, 0, 0), hn + (i == 2 ? rise : V(4, 2, 1, 1))); } Do13?.Invoke(); return; }
            // French: a storey more with a clock, then a high roof of its own
            int hh = B(2.4), r0 = V(6, 3, 1, 1); w.Box(0, hn, V(2, 1, 0, 0), len, hn + hh, V(14, 7, 3, 2), S); w.Box(0, hn, 0, len, hn + V(6, 3, 1, 1), V(14, 7, 3, 2), T); double dr = Min(hh * 0.42, len * 0.2); if (((int)Round(2 * dr) + len & 1) == 1) dr += 0.5; if (clocks) { Dial(w.At(0, 0, V(2, 1, 0, 0)), len, 2 * (hn + hh / 2 + V(3, 1, 0, 0)), dr, dialFace, dialMark, dialMark); if (Q < 2) Square(w.At(0, 0, V(2, 1, 0, 0)), len / 2, hn + hh / 2 + V(3, 1, 0, 0), (int)dr + V(8, 4, 0, 0)); }
            for (int s = 0; s < 2; s++) { int q = V(14, 7, 3, 2), a0 = s == 0 ? 0 : len - q; w.Box(a0, hn, -V(2, 1, 0, 0), a0 + q, hn + hh, V(14, 7, 3, 2), T); if (Q < 3) Saint(w, 2 * a0 + q, hn + hh + V(8, 4, 1, 1), V(12, 6, 2, 1), V(30, 15, 7, 3), T); w.Box(a0 - r0 / 3, hn + hh, -V(4, 2, 1, 0), a0 + q + r0 / 3, hn + hh + V(8, 4, 1, 1), V(14, 7, 3, 2), T); }
            Triangle(w, V(10, 5, 2, 1), len - V(10, 5, 2, 1), hn + hh, -V(3, 2, 1, 0), V(14, 7, 3, 2), (int)(len * 0.17), true); Mansard(x0 + V(8, 4, 1, 1), -out0 + V(10, 5, 2, 1), x1 - V(8, 4, 1, 1), -out0 + (int)(len * 0.9), hn, B(7.5 * tall));
        }
        /// <summary>A high roof with four steep sides, a flat top and an iron crest.</summary>
        void Mansard(int x0, int z0, int x1, int z1, int y, int high)
        {
            int len = Min(x1 - x0, z1 - z0), into = (int)(len * 0.27); var q = New(); q.Rect(x0, z0, x1, z1); int o = V(5, 3, 1, 1); var lift = Steep(len, high); q.Hip(g, y, o, e => lift(Min(e, into + o)), V(6, 3, 2, 1), R); q.Fill(g, y - 1, y + lift(0), o, o, R); if (Q > 1) q.Fill(g, y - 1, y + 1, -9999, 0, R); var top = New(); top.Rect(x0 + into, z0 + into, x1 - into, z1 - into); top.Fill(g, y + high - V(4, 2, 1, 1), y + high, -9999, 0, R); top.Fill(g, y + high, y + high + V(3, 2, 1, 1), -V(6, 3, 1, 1), V(1, 1, 0, 0), K); if (Q < 3) Around(top, y + high + V(3, 2, 1, 1), 0, 0, B0, Q == 0 ? new[] { "..#...", ".###..", "..#...", "..#..#", "######", "#.#.#.", "######" } : Q == 1 ? new[] { ".#..", ".#.#", "####" } : new[] { "#." });
        }
        /// <summary>The curve of such a roof.</summary>
        Func<int, int> Steep(int len, int high) { int run = V(4, 2, 1, 1), into = (int)(len * 0.27), o = V(5, 3, 1, 1); return e => (int)(high * Pow(Min(1, (Max(0, e) / run * run + 1.0) / (into + o)), 0.86)); }
        void Pavilions(int o, int th)
        {
            for (int s = 0; s < 4; s++)
            {
                int x0 = s % 2 == 0 ? -out0 : L - PavW, x1 = s % 2 == 0 ? PavW : L + out0, m = V(8, 4, 1, 1), len = x1 - x0, side0 = Min(Z / 2 + out0, len), high = B(5.2 * tall); int z0 = s < 2 ? -out0 : Z - side0; Mansard(x0 + m, z0 + m, x1 - m, z0 + side0 - m, hn, high); var lift = Steep(Min(len, side0) - 2 * m, high); var w = s < 2 ? g.At(x0, 0, -out0) : g.At(x1, 0, Z, 2); Dormer(w, len, Min(len - V(14, 7, 3, 2), B(1.9)), B(1.7), V(5, 3, 1, 1), hn, 0, e => lift(e - m + V(5, 3, 1, 1)), 6, new Row { head = 2, wide = 1, high = 1.6, frame = 0, rows = 2, sill = 0 }, kind == 13 ? T : S, R, 1, 1);
            }
        }
        // ---- Brick Gothic ----
        /// <summary>A gable in steps, a pillar on each edge of them, blind windows and roses between.</summary>
        void PillarGable()
        {
            int th = V(6, 3, 2, 1), gt = V(14, 7, 3, 2); Roof(g, -over, gt / 2, L + over, Z - gt / 2, hn, false, rows, th, R); int m = n * 2 - 1; for (int s = 0; s < 4; s += 2)
            {
                var w = Face0(s); for (int i = 0; i < m; i++) { int a = Edge(L, m, i), b = Edge(L, m, i + 1), c = a + b, e = Max(0, Min(b, L - a) - 1), inner = i == m / 2 ? L / 2 : Max(Min(b, L - a), Min(a, L - b)); int h = rows(Min(L / 2, Min(b, L - a)) + over) + V(16, 8, 3, 2); if (i < m / 2) h = rows(b + over) + V(16, 8, 3, 2); else if (i > m / 2) h = rows(L - a + over) + V(16, 8, 3, 2); else h = rows(L / 2 + over) + V(20, 10, 4, 2);
                    w.Box(a, hn, 0, b, hn + h, gt, S); w.Box(a, hn + h, -V(2, 1, 0, 0), b, hn + h + V(4, 2, 1, 1), gt + V(2, 1, 0, 0), T); int gap = b - a - V(12, 6, 2, 1); if (gap < 1) continue; int y = hn + V(8, 4, 1, 1), free = h - V(16, 8, 3, 2); if (Q < 3) { double ro = Min(gap * 0.42, free * 0.3); int hr = (int)Round(2 * ro); if (ro >= V(6, 3, 2, 9)) { Rosette2(w, c, y + free - hr, ro, gt); free -= hr + V(10, 5, 1, 1); } } if (free < V(14, 7, 2, 1)) continue; int each = Max(V(60, 30, 14, 7), 1), cnt = Max(1, (int)Round(free / (double)each)); int one = free / cnt; for (int f = 0; f < cnt; f++) { int hh = one - (f < cnt - 1 ? V(8, 4, 1, 1) : 0); bool real = f == 0 && Abs(i - m / 2) < 2 && s == 0; Window(w, c, y + f * one, gap + V(8, 4, 1, 1), new Row { head = 3, lights = 2, wide = gap / (double)U * 0.92, high = hh / (double)U, frame = 0, blind = !real, rows = 1, sill = 0 }, gt); }
                }
                for (int i = 0; i <= m; i++) { int x = Edge(L, m, i), hb = Max(i > 0 ? Step0(i - 1, m) : 0, i < m ? Step0(i, m) : 0) + V(20, 10, 4, 2), wd = V(12, 6, 2, 2), a = i == 0 ? 0 : i == m ? L - wd : x - wd / 2; w.Box(a, hn - V(4, 2, 0, 0), -V(5, 3, 1, 1), a + wd, hn + hb, gt, S); for (int yy = hn + V(12, 6, 3, 0); yy < hn + hb && Q < 3; yy += V(24, 12, 6, 0)) w.Box(a - V(1, 1, 0, 0), yy, -V(6, 4, 1, 1), a + wd + V(1, 1, 0, 0), yy + V(3, 2, 1, 1), 0, T); Pinnacle(w, 2 * a + wd, gt - V(5, 3, 1, 1), hn + hb, wd / 2, V(6, 3, 1, 0), V(22, 11, 5, 2), S, T); }
            }
            Dormers();
        }
        int Step0(int i, int m) { int a = Edge(L, m, i), b = Edge(L, m, i + 1); return i < m / 2 ? rows(b + over) + V(16, 8, 3, 2) : i > m / 2 ? rows(L - a + over) + V(16, 8, 3, 2) : rows(L / 2 + over) + V(20, 10, 4, 2); }
        /// <summary>A round window open to the sky, or blind if there is a roof behind it.</summary>
        void Rosette2(Pen w, int cx2, int y, double r, int gt, bool sky = false)
        {
            r = Max(1.5, (cx2 & 1) == 0 ? Round(r) : Round(r - 0.5) + 0.5); var o = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(5, 3, 1, 1), glass = 1, G = Back, B = T, M = T, T = T, T2 = S, S = T, step = Q == 0 ? new[] { 2, -1, -1 } : Q == 1 ? new[] { -1 } : new[] { 0 }, mull = 2 }; int k = r > V(26, 13, 8, 9) ? 8 : 6; if (r > V(9, 5, 3, 3)) { var pic = Rose(r, k, V(1.5, 0.9, 0.6, 0.5), o.h); o.inside = (u, yy) => pic(u, yy) == 3 ? 3 : sky ? 0 : 1; } else o.inside = (u, yy) => sky ? 0 : 1; Put(w, cx2, y, o, sky ? gt : o.back + 1);
        }
        /// <summary>The show front: gables with round openings against the sky, slender turrets between them; roofs stand behind.</summary>
        void Screen()
        {
            int th = V(6, 3, 2, 1), gt = V(14, 7, 3, 2), m = Max(1, (n + 1) / 2), back = V(20, 10, 4, 2); // roofs across, one behind each pair of gables
            Roof(g, -over, gt / 2, L + over, Z + eav, hn, true, rows, th, R); Meet(); for (int s = 1; s < 4; s += 2) GableWall(Face0(s), Z, gt, ks); int high = Min((int)(rows(Z / 2) * 0.86), B(9)), k = n; for (int i = 0; i < k; i++)
            {
                int a = Edge(L, k, i), b = Edge(L, k, i + 1), len = b - a, low = (int)(high * 0.5); var w = g.At(a, 0, 0); var top = new int[len]; for (int x = 0; x < len; x++) top[x] = low + (int)Round((high - low) * (Min(x, len - 1 - x) + 1.0) / (len / 2.0)); Raise(w, top, hn, 0, gt, S, T, V(4, 2, 1, 1), V(2, 1, 0, 0), false); double r = Min(len * 0.3, low * 0.4); Rosette2(w, len, hn + (int)(low * 0.52), r, gt, true); if (Q < 3) Rosette2(w, len, hn + low + (int)((high - low) * 0.28), len * 0.1, gt, true); int wd = (int)(len * 0.62), hh = (int)(low * 0.4); if (Q < 3) for (int e = 0; e < 2; e++) Window(w, len + (e == 0 ? -1 : 1) * len / 4, hn + V(6, 3, 1, 1), len / 4 + V(6, 3, 1, 1), new Row { head = 3, wide = len / 4 * 0.8 / U, high = hh / (double)U, frame = 0, blind = true, sill = 0 }, gt);
                if (Q < 2) { int gap = V(14, 7, 0, 0); for (int x = gap / 2; x < len / 2 - 3; x += gap) for (int e = 0; e < 2; e++) { int q = e == 0 ? x : len - x - V(4, 2, 0, 0); w.Box(q, hn + top[x], gt / 2 - 2, q + V(4, 2, 0, 0), hn + top[x + 3] + V(4, 2, 0, 0), gt / 2 + 2, T); } } Pinnacle(w, len, gt, hn + high, V(4, 2, 1, 1), V(4, 2, 1, 1), V(14, 7, 3, 2), T, T);
            }
            for (int i = 0; i <= k; i++) { int x = Edge(L, k, i); double r = V(13, 7, 3, 2); int y1 = hn + (int)(high * 0.98); Drum(g, x, 0, yp, y1, r, 0, 8, S); for (int y = ys[1]; y < y1; y += B(2.2)) Drum(g, x, 0, y - V(4, 2, 1, 1), y, r + V(2, 1, 0, 0), 0, 8, T); if (Q < 2) for (int s = -1; s < 2; s++) for (int f = 0; f < 3; f++) { var o = new Win { r = V(3, 1.5, 0, 0), head = 3, h = V(18, 9, 0, 0), back = 2, glass = 1, G = Back, T = T }; PutRound(g, x, 0, r, 8, s * PI / 4, hn + V(8, 4, 0, 0) + f * (y1 - hn) / 3, o, 3); } Drum(g, x, 0, y1 - V(4, 2, 1, 1), y1, r + V(3, 2, 1, 0), 0, 8, T); Spire(x, 0, y1, r + V(1, 1, 0, 0), (int)(r * 4.4 * tall), 8, false, K, K); } FrontGables(); Dormers();
        }
        // ---- half-timbered walls ----
        void Timbered(Pen w, int len, int k, int s)
        {
            int post = V(8, 4, 2, 1), o = V(2, 1, 1, 0), extra = s % 2 == 0 ? more : 0; for (int i = 0; i < ns; i++)
            {
                int y0 = ys[i] - (i > 0 ? V(4, 2, 1, 1) : 0), y1 = ys[i + 1]; if (i == 0 && ground == 1) continue; int parts = k * 2; w.Box(0, Max(y0, yp), -o, len, Max(y0, yp) + post, 0, T); w.Box(0, y1 - post, -o, len, y1, 0, T); int rail = ys[i] + B(1.55) - post / 2; w.Box(0, rail - post / 2, -o, len, rail + post / 2 + (post & 1), 0, T);
                for (int e = 0; e <= parts; e++) { int x = Edge(len, parts, e, 0), a = Clamp(x - post / 2, 0, len - post); if (e == 0) a = -o; w.Box(a, Max(y0, yp), -o, e == parts ? len + o : Max(a + post, e == 0 ? post : 0), y1, 0, T); }
                var r = side[i]; for (int b = 0; b < k; b++) { int c = Mid(len, k, b, 0), gap = Edge(len, k, b + 1) - Edge(len, k, b); int x0 = Edge(len, parts, 2 * b), x1 = Edge(len, parts, 2 * b + 1), x2 = Edge(len, parts, 2 * b + 2); w.Box(x1 - post, rail + post / 2 + (post & 1), -o, x1 + post, y1 - post, 0, 0); if (s == 0 && i == 0 && b >= DoorA && b < DoorB) continue; if (r != null && !Shut0(w.At(0, 0, -o), c, 1, rail + post, y1 - 2 * post)) { Window(w.At(0, 0, 0), c, rail + post / 2 + (post & 1) + V(2, 1, 0, 0), gap - 2 * post, r.With(q => { q.high = Max(0.8, (y1 - post - rail - post / 2 - V(10, 5, 2, 1)) / (double)U); q.wide = Min(q.wide, gap * 0.55 / U); }), t); }
                    // braces below the rail: crosses and curves in turn
                    if (Q < 3) for (int e = 0; e < 2; e++) { int a = e == 0 ? x0 : x1, z = e == 0 ? x1 : x2, lo = Max(y0, yp) + post, hi = rail - post / 2; int wide2 = z - a, h2 = hi - lo; if (h2 < V(6, 3, 2, 9)) continue; for (int x = a; x < z; x++) { double u = (x + 0.5 - a) / wide2; int pw = Max(1, post - V(3, 1, 1, 0)); int ya = lo + (int)(u * h2), yb = lo + (int)((1 - u) * h2); if ((b + e + i) % 3 == 0 || e == 0) w.Box(x, Max(lo, ya - pw / 2 - (int)(h2 / (double)wide2)), -o, x + 1, Min(hi, ya + pw / 2 + 1), 0, T); if ((b + e + i) % 3 == 0 || e == 1) w.Box(x, Max(lo, yb - pw / 2 - (int)(h2 / (double)wide2)), -o, x + 1, Min(hi, yb + pw / 2 + 1), 0, T); } } }
                if (i > 0 && Q < 3) for (int e = 0; e <= parts; e++) { int x = Edge(len, parts, e), a = Clamp(x - post / 2, 0, len - post); for (int j = 0; j < V(4, 2, 1, 1); j++) w.Box(a, y0 - (j + 1) * V(4, 3, 2, 1), -o - (V(4, 2, 1, 1) - j) * V(2, 1, 1, 0), a + post, y0 - j * V(4, 3, 2, 1), 0, T); }
            }
        }
        // ---- towers ----
        void TowerWalls()
        {
            if (towerAt < 1) { Corners(); return; } double[] up = { 6, 9, 13, 8, 10, 10, 10, 10, 10, 19, 9, 11, 9, 9 }; int roofTop = hn + rows((roof == 1 ? L : Min(L, Z)) / 2 - 1 + eav), yt = hn + B(Max(3, Round(up[kind] * Sqrt(tall)))); if (towerAt != 1 || kind != 0) yt = Max(yt, Min(roofTop + B(1.5), yt + B(4))); if (towerAt == 5) yt = Max(yt, roofTop + B(4)); if (roof == 1) yt = Max(yt, roofTop + B(1));
            if (towerAt == 6) { int n0 = B(kind == 12 || kind == 7 || kind == 11 ? 3 : 2.4); if (((n0 ^ L) & 1) == 1) n0++; int x = (L - n0) / 2, z = (Z - n0) / 2; if (roof == 1) { x = (L - n0) / 2; z = Z / 2 - n0; } towers.Add((x, z, x + n0, z + n0)); Corners(); return; }
            for (int i = 0; i < 2; i++)
            {
                if (towerAt < 4 && i > 0 || towerAt == 5 && i > 0) break; int x = towerAt == 1 || towerAt == 5 ? (L - tw) / 2 : towerAt == 2 || towerAt == 4 && i == 0 ? -U : L - tw + U, z = towerAt == 5 ? Z - tw + U : -U; if (towerAt == 1 && kind == 2) z = -U; int behind = Min(hn + rows(Min(Z / 2, tw)) + V(4, 2, 1, 1), yt - B(3)), hid = hn + V(6, 3, 1, 1); int[] from = towerAt == 1 ? new[] { 0, behind, behind, behind } : towerAt == 5 ? new[] { behind, behind, 0, behind } : x < 0 ? new[] { 0, 0, behind, behind } : new[] { 0, behind, behind, 0 }; if (roof == 0 && towerAt > 1 && towerAt < 5) from[2] = from[2];
                var lv = new List<int>(); for (int s = 1; s <= ns; s++) lv.Add(ys[s]); int rest = yt - hn, bell = B(kind == 9 ? 6 : 4.5); if (rest > bell + B(2.5)) { int m = Max(1, (rest - bell) / B(4.6)); for (int s = 1; s <= m; s++) lv.Add(hn + (rest - bell) * s / m); } else if (rest > B(8)) lv.Add(hn + rest / 2); dialAt = clocks && lv.Count > ns ? lv.Count - 1 : -1; doorIn = towerAt == 1; sillLow = yp; int wasWin = win; if (kind == 5) win = 6;
                foreach (int y in new[] { 0 }) { g.Box(x - V(4, 2, 1, 0), 0, z - V(4, 2, 1, 0), x + tw + V(4, 2, 1, 0), yp, z + tw + V(4, 2, 1, 0), F); } Tower(x, z, tw, 0, lv[lv.Count - 1], yt, from, lv.ToArray(), towerAt > 1 || kind == 2, kind == 9 ? 3 : 2); win = wasWin; towers.Add((x, z, x + tw, z + tw)); g.Box(x + t, fl, z + t, x + tw - t, fl + B(3), z + tw - t, 0); if (towerAt == 1 && clocks && dialAt < 0) { var w = g.At(x, 0, z); double dr = tw * 0.2; dr = (tw & 1) == 0 ? Round(dr) : Floor(dr) + 0.5; Dial(w, tw, 2 * (yt - B(1.2)) , dr, dialFace, dialMark, dialMark); }
            }
            topY = yt; Corners();
        }
        int topY;
        void TowerTops()
        {
            foreach (var q in towers)
            {
                int m = q.x1 - q.x0, y = topY; if (towerAt == 6)
                {
                    int ridge0 = hn + rows((roof == 0 ? Z : roof == 1 ? L : Min(L, Z)) / 2 - 1 + eav), y0 = ridge0 - B(1.8), o = V(2, 1, 0, 0); if (kind == 11) { ridge0 = hn + B(6.2 * tall); y0 = hn; } y = ridge0 + B(1.7); int y0b = Max(hn, y0); g.Box(q.x0, y0b, q.z0, q.x1, y, q.z1, S); for (int s = 0; s < 4; s++) { var w = Face(g, q.x0, q.z0, q.x1, q.z1, s); int c = V(6, 3, 1, 1); for (int e = 0; e < 2; e++) w.Box(e == 0 ? -o : m - c, y0b, -o, e == 0 ? c : m + o, y, 0, T); double dr = Min(m * 0.34, B(0.62)); dr = (m & 1) == 0 ? Max(1, Round(dr)) : Floor(dr) + 0.5; if (clocks) Dial(w, m, 2 * (y - B(0.8)), dr, dialFace, dialMark, dialMark); else Window(w, m, y - B(1.35), m, new Row { head = look < 5 ? 3 : 2, wide = 0.8, high = 1.1, frame = 0, rows = 1, blind = true }, V(6, 3, 2, 1)); } Band(g, q.x0, q.z0, q.x1, q.z1, y - V(3, 2, 1, 1), T, Outs("234", "12", "1", "1"));
                }
                th0 = m < B(4) ? V(6, 3, 2, 1) : V(12, 6, 3, 2); int k = topKind; if (k == 11) Gallery0(q.x0, q.z0, m, y); else if (k == 12) CrownTop(q.x0, q.z0, m, y); else Topped(q.x0, q.z0, m, y, k, true);
            }
        }
        /// <summary>A pattern round a round or eight-sided wall, its outer face at the radius r.</summary>
        void RingRail(double cx, double cz, int y, double r, int sides, byte c)
        {
            var pat = look < 5 ? Q == 0 ? Net0 : Q == 1 ? Net1 : Q == 2 ? Net2 : Net3 : Q == 0 ? Bal0 : Q == 1 ? Bal1 : Q == 2 ? Bal2 : Bal3; int len = pat[0].Length, th = V(5, 3, 1, 1), k = (int)(r * 1.1) + 2; for (int x = (int)Floor(cx) - k; x <= cx + k; x++) for (int z = (int)Floor(cz) - k; z <= cz + k; z++)
                {
                    double dx = x + 0.5 - cx, dz = z + 0.5 - cz, d = Off(dx, dz, sides); if (d > r || d <= r - th) continue; double an = Atan2(dx, -dz), u, edge = 99; if (sides == 8) { double b = an - Round(an / (PI / 4)) * PI / 4; u = Sqrt(dx * dx + dz * dz) * Sin(b); edge = r * 0.41421 - Abs(u); } else u = an * r; int i = ((int)Floor(u + len / 2.0) % len + len) % len; bool post = sides == 8 && edge < V(5, 3, 1, 1); for (int j = 0; j < pat.Length; j++) if (post || pat[j][i] != '.') g.Set(x, y + pat.Length - 1 - j, z, c); g.Box(x, y + pat.Length, z, x + 1, y + pat.Length + V(3, 2, 1, 1) + (post ? V(4, 2, 1, 0) : 0), z + 1, c);
                }
        }
        /// <summary>The tower of the city: a gallery on the square, an eight-sided storey with windows, a second gallery and an open lantern.</summary>
        void Gallery0(int x0, int z0, int m, int y)
        {
            double cx = x0 + m / 2.0, cz = z0 + m / 2.0; int x1 = x0 + m, z1 = z0 + m, o = V(4, 2, 1, 1); Band(g, x0, z0, x1, z1, y, T, Q == 0 ? new[] { 3, 5, 6, 6 } : Q == 1 ? new[] { 2, 3 } : new[] { 1 }); g.Box(x0, y, z0, x1, y + V(4, 2, 1, 1), z1, T); y += V(4, 2, 1, 1); for (int s = 0; s < 4; s++) if (look < 5) Parapet(Face(g, x0, z0, x1, z1, s), m, y, o); else Balusters(Face(g, x0 - o, z0 - o, x1 + o, z1 + o, s), 0, m + 2 * o, y, 0, T);
            for (int i = 0; i < 4; i++) { int ax = (i & 1) == 0 ? 2 * x0 + V(2, 1, 1, 1) : 2 * x1 - V(2, 1, 1, 1), az = i < 2 ? 2 * z0 + V(2, 1, 1, 1) : 2 * z1 - V(2, 1, 1, 1); if (look < 5) Pinnacle(g, ax, az, y, V(6, 3, 1, 1), V(22, 11, 5, 3), V(26, 13, 6, 3), T, T); else if (Q < 3) Urn(g, ax / 2.0, az / 2.0, y + RailHigh); }
            bool slim = m < B(4.3); double r = Floor(m * (slim ? 0.4 : 0.37)) + (m & 1) * 0.5; int h1 = (int)(m * (slim ? 0.8 : 0.98) * Sqrt(tall)), th = Max(1, V(10, 5, 2, 1)); Drum(g, cx, cz, y, y + h1, r, th, 8, S); double face = 2 * r * Tan(PI / 8); for (int s = 0; s < 8; s++) { int wn = Max(1, (int)Round(face * 0.56)); if (((wn ^ m) & 1) == 1) wn = Max(1, wn - 1); int hd = look < 5 ? 3 : 2; double wr = wn / 2.0; if (wn < 3) hd = 0; var w = new Win { r = wr, head = hd, back = V(5, 3, 1, 1), glass = V(2, 1, 1, 1), lights = Q < 2 && look < 5 ? 2 : 1, kind = Q < 2 && look < 5 ? 1 : 0, G = G, B = Sash, M = T, T = T, T2 = S, S = T, mull = V(2, 1, 1, 1), rows = V(24, 12, 0, 0), sill = V(3, 2, 1, 0), so = V(2, 1, 1, 0), sw = V(2, 1, 0, 0), step = Q == 0 ? new[] { 3, -1, -1 } : Q == 1 ? new[] { -1 } : new int[0] }; w.h = Max(1, h1 - V(34, 17, 7, 3) - Rise(hd, wr, (wn & 1) == 0 ? 0.5 : 0)); PutRound(g, cx, cz, r, 8, s * PI / 4, y + V(14, 7, 3, 1), w, th); Shaft8(cx, cz, r, s, y, y + h1); }
            y += h1; Drum(g, cx, cz, y - V(8, 4, 2, 1), y, r + V(3, 2, 1, 0), 0, 8, T); Drum(g, cx, cz, y, y + V(3, 2, 1, 1), r + V(6, 3, 1, 1), 0, 8, T); y += V(3, 2, 1, 1); if (slim) { if (look < 5) Spire(cx, cz, y, r + V(2, 1, 0, 0), (int)(r * 4 * tall), 8, false, K, T); else Domed(cx, cz, y, r + V(1, 1, 0, 0), 8, tall, r > V(14, 7, 4, 9) ? 0 : 2); return; } RingRail(cx, cz, y, r + V(6, 3, 1, 1), 8, T); if (Q < 3 && look < 5) for (int s = 0; s < 8; s++) { double an = (s + 0.5) * PI / 4, far = (r + V(4, 2, 1, 1)) / Cos(PI / 8); Pinnacle(g, (int)Round(2 * (cx + Sin(an) * far)), (int)Round(2 * (cz - Cos(an) * far)), y, V(3, 2, 1, 1), V(22, 11, 4, 2), V(10, 5, 2, 1), T, T); }
            double r2 = Max(V(10, 5, 2, 1), Floor(r * 0.58)) + (m & 1) * 0.5; int h2 = (int)(m * 0.72 * Sqrt(tall)), th2 = Max(1, V(6, 3, 1, 1)); Drum(g, cx, cz, y, y + h2, r2, th2, 8, T); double f2 = 2 * r2 * Tan(PI / 8); if (r2 > V(8, 4, 3, 3)) for (int s = 0; s < 8; s++) { double wr = Max(0.5, Round(f2 * 0.3 * 2) / 2.0); var w = new Win { r = wr, head = look < 5 ? 3 : 2, back = 1, T = T, inside = (u, yy) => Q == 0 && yy == h2 / 2 ? 3 : 0, M = T }; w.h = Max(1, h2 - V(16, 8, 3, 2) - Rise(w.head, wr, 0)); PutRound(g, cx, cz, r2, 8, s * PI / 4, y + V(6, 3, 1, 1), w, th2 + 1); }
            y += h2; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), r2 + V(3, 2, 1, 1), 0, 8, T); y += V(3, 2, 1, 1); if (look < 5) { int hs = (int)(r2 * 3.4 * tall); Spire(cx, cz, y, r2, hs, 8, false, K, T); } else Onion(cx, cz, y, r2 + V(2, 1, 0, 0), (int)(r2 * 2.8 * tall), 8, K, K);
        }
        /// <summary>A slender shaft on the corner of an octagon.</summary>
        void Shaft8(double cx, double cz, double r, int s, int y0, int y1) { if (Q > 1) return; double an = (s + 0.5) * PI / 4, far = r / Cos(PI / 8); Drum(g, Round(cx + Sin(an) * far), Round(cz - Cos(an) * far), y0, y1, V(3, 2, 0, 0), 0, 0, T); }
        /// <summary>The square grows narrower, then an open lantern on columns with a crown over it.</summary>
        void CrownTop(int x0, int z0, int m, int y)
        {
            double cx = x0 + m / 2.0, cz = z0 + m / 2.0; int o = V(4, 2, 1, 1); Band(g, x0, z0, x0 + m, z0 + m, y - V(4, 2, 1, 1), T, Outs("1344", "23", "1", "1")); int mw = Max(1, m / 5); for (int s = 0; s < 4; s++) Merlons(Face(g, x0 - o, z0 - o, x0 + m + o, z0 + m + o, s), 0, m + 2 * o, y, V(12, 6, 3, 2), mw, mw * 2 / 3, 0, V(6, 3, 1, 1), S); g.Box(x0, y - 1, z0, x0 + m, y + V(3, 2, 1, 1), z0 + m, T); y += V(3, 2, 1, 1); double r = Floor(m * 0.4) + (m & 1) * 0.5; int h0 = B(1.2); Drum(g, cx, cz, y, y + h0, r, 0, 8, S); Drum(g, cx, cz, y + h0 - V(3, 2, 1, 1), y + h0, r + V(3, 2, 1, 1), 0, 8, T); y += h0; int hc = (int)(m * 0.62 * Sqrt(tall)); double cr = V(5, 3, 1, 1); for (int s = 0; s < 8; s++) { double an = (s + 0.5) * PI / 4, far = r - cr; Column(g, Round(cx + Sin(an) * far), Round(cz - Cos(an) * far), y, y + hc, cr, 0, T); } Drum(g, cx, cz, y, y + hc, Max(1, r * 0.3), 0, 8, T);
            y += hc; Drum(g, cx, cz, y, y + V(6, 3, 1, 1), r + V(2, 1, 0, 0), 0, 8, T); Drum(g, cx, cz, y + V(6, 3, 1, 1), y + V(9, 5, 2, 2), r + V(5, 3, 1, 1), 0, 8, K2); y += V(9, 5, 2, 2); int hh = (int)(r * 1.1 * tall); Cap(g, cx, cz, y, hh, 8, yy => Max((m & 1) == 1 ? 0.5 : 1, (r + V(3, 2, 0, 0)) * Pow(1 - yy / (double)hh, 0.7)), V(5, 3, 2, 1), R); y += hh - 1; double cw = Max(V(7, 4, 2, 1), Round(r * 0.34)) + (m & 1) * 0.5; int ch = (int)(cw * 1.7); Drum(g, cx, cz, y, y + 1, cw, 0, 0, K2); Drum(g, cx, cz, y, y + V(4, 2, 1, 1), cw, V(3, 2, 1, 1), 0, K2); if (Q < 3) for (int s = 0; s < 8; s++) { double an = s * PI / 4; int px = (int)Floor(cx + Sin(an) * (cw - 1)), pz = (int)Floor(cz - Cos(an) * (cw - 1)); g.Box(px, y, pz, px + V(2, 1, 1, 1), y + ch - ((s & 1) == 0 ? 0 : ch / 4), pz + V(2, 1, 1, 1), K2); } Drum(g, cx, cz, y, y + ch + 1, (m & 1) == 1 ? 0.5 : 1, 0, 0, B0); Sign(g, 2 * x0 + m, 2 * z0 + m, y + ch, 0.8);
        }
        void Corners()
        {
            if (hang < 1) return; for (int i = 0; i < (hang == 1 ? 2 : 4); i++)
            {
                int sx = (i & 1) == 0 ? -1 : 1, sz = i < 2 ? -1 : 1; if (towerAt == 4 && sz < 0 || towerAt == 2 && sx < 0 && sz < 0 || towerAt == 3 && sx > 0 && sz < 0) continue; double cx = sx < 0 ? 0 : L, cz = sz < 0 ? 0 : Z; Func<double, bool> free = an => Sin(an) * sx > -0.01 && -Cos(an) * sz > -0.01; if (Pav) { cx += sx * out0; if (sz < 0) cz -= out0; } byte cover = kind == 8 || kind == 0 || kind > 4 ? K == T ? T : K : K;
                if (kind == 1) Turret(cx, cz, B(1.25), 8, 0, hn + B(3 * Sqrt(tall)), false, 4, new Row { head = 3, wide = 0.55, high = 2.6, frame = 1 }, ys, S, K, free);
                else if (kind == 2) Turret(cx, cz, B(1.05), 8, hn - B(3.4), hn + B(2.2), true, 5, new Row { head = 3, wide = 0.4, high = 1.6 }, new[] { hn }, S, K, free);
                else if (kind == 8) Turret(cx, cz, B(1.3), 8, ys[Min(1, ns - 1)] - B(ns > 1 ? 0.6 : -0.6), hn + B(1.1), true, 5, new Row { head = 0, wide = 0.7, high = 1.5 }, ns > 2 ? new[] { ys[2] } : new int[0], S, K, free);
                else Turret(cx, cz, B(1.1), look < 5 ? 8 : 0, ys[Max(0, ns - 1)] - B(ns > 1 ? 0.4 : -0.8), hn + B(1.8), true, look < 5 ? 5 : look == 9 ? 2 : 0, new Row { head = look < 5 ? 3 : 2, wide = 0.6, high = 1.8 }, new[] { hn }, S, K, free);
            }
        }
        // ---- arcades, the way in, the inside ----
        int inner;   // where the rooms begin behind an arcade
        /// <summary>Arches cut into the front of a storey, the wall of the rooms behind them.</summary>
        void ArcadeIn(int i, int part, int deep, bool rail)
        {
            var w = g; int cnt = n * part, th = Max(1, t * 2 / 3), y = ys[i], h = ys[i + 1] - y; double span = L / (double)cnt / U; bool all = kind == 10; int head = look < 5 ? 3 : look == 8 ? 0 : 2; var row = new Row { head = head, wide = span - (Q > 2 ? 1 : span > 2 ? 0.95 : 0.5), high = h / (double)U - (Q > 2 ? 0.8 : 0.55), sill = 0, frame = look < 5 ? 2 : 4, open = true, key = true };
            for (int s = 0; s < 4; s++)
            {
                if (s > 0 && !all) continue; var f = Face0(s); int len = s % 2 == 0 ? L : Z, k = s % 2 == 0 ? cnt : ks; for (int b = 0; b < k; b++) { int c = Mid(len, k, b), gap = Edge(len, k, b + 1) - Edge(len, k, b); int wn = Min(gap - V(10, 5, 2, 1), (int)Round(row.wide * U)); if (((wn ^ c) & 1) == 1) wn--; if (i == 0) f.Box((c - wn) / 2, fl, -V(9, 5, 2, 1), (c + wn) / 2, yp + V(4, 2, 1, 1), 0, 0); Window(f, c, y, gap, row.With(q => q.wide = wn / (double)U), t); }
                if (rail) for (int b = 0; b < k; b++) { int c = Mid(len, k, b), a0 = Edge(len, k, b) + V(5, 3, 1, 1), a1 = Edge(len, k, b + 1) - V(5, 3, 1, 1); for (int x = a0; x < a1; x++) { } Balusters2(f, a0, a1, y); }
                if (pier == 0 && Q < 3 && look > 4 && look != 8 && kind != 10) for (int b = 0; b <= k; b++) Pier(f, len, Edge(len, k, b), i == 0 ? yp : y, ys[i + 1] - V(6, 3, 1, 1), part > 1 ? 1 : 4);
            }
            if (all) return; inner = deep + th; g.Box(t, y, deep, L - t, ys[i + 1] - V(4, 2, 1, 1), deep + th, S); g.Box(t, y, t, L - t, ys[i + 1] - V(4, 2, 1, 1), deep, 0); if (i > 0) g.Box(t, y - V(4, 2, 1, 1), t, L - t, y, deep, P); var back = g.At(0, 0, deep); for (int b = 0; b < n; b++) { if (i == 0 && b >= DoorA && b < DoorB) continue; int c = Mid(L, n, b, more); if (Min(c / 2, L - c / 2) < t + B(0.8)) continue; Window(back, c, y + B(0.8), (int)(bay * U), new Row { head = look < 5 ? 3 : 2, wide = 1.1, high = Min(2.4, h / (double)U - 1.8), rows = 2, frame = 1 }, th); }
            var sideRow = new Row { head = head, wide = Min(2, (deep - t) / (double)U - 0.2), high = h / (double)U - 1.2, sill = 0, frame = look < 5 ? 2 : 4, open = true }; for (int s = 1; s < 4; s += 2) { var f = Face0(s); int c = s == 1 ? 2 * Z - (deep + t) : deep + t; int wn = Max(1, (int)Round(sideRow.wide * U)); if (((wn ^ c) & 1) == 1) wn++; if (i == 0) f.Box((c - wn) / 2, fl, -V(9, 5, 2, 1), (c + wn) / 2, yp + V(4, 2, 1, 1), 0, 0); if (deep - t > B(1)) { Window(f, c, y, wn + V(12, 6, 3, 2), sideRow, t); if (rail) Balusters2(f, (c - wn) / 2, (c + wn) / 2, y); } }
        }
        /// <summary>A balustrade between the piers of an arch: only where the arch is open.</summary>
        void Balusters2(Pen f, int a, int b, int y) { var pat = Q == 0 ? Bal0 : Q == 1 ? Bal1 : Q == 2 ? Bal2 : Bal3; int m = pat[0].Length, z = V(4, 2, 1, 0), th = V(5, 3, 1, 1), c = a + b; for (int x = a; x < b; x++) { if (f.Get(x, y + 2, z) != 0) continue; int i = ((int)Floor((2 * x + 1 - c) / 2.0 + m / 2.0) % m + m) % m; for (int r = 0; r < pat.Length; r++) if (pat[r][i] != '.') f.Box(x, y + pat.Length - 1 - r, z, x + 1, y + pat.Length - r, z + th, T); f.Box(x, y + pat.Length, z - V(1, 1, 0, 0), x + 1, y + pat.Length + V(3, 2, 1, 1), z + th + V(1, 1, 0, 0), T); } }
        /// <summary>A row of arches on columns standing free; w: its front, len long.</summary>
        void ArcadeRow(Pen w, int len, int cnt, int y0, int y1, int th, int order, bool half0 = false, bool half1 = false)
        {
            double cr = V(6, 3, 1.5, 1); int col = (int)Ceiling(2 * cr), head = look < 5 ? 5 : 7; int top = y1 - V(10, 5, 2, 1); for (int i = 0; i < cnt; i++) { int a = Edge(len, cnt, i), b = Edge(len, cnt, i + 1), gap = b - a - col - V(2, 1, 0, 0), c = a + b; if (((gap ^ c) & 1) == 1) gap--; double r = gap / 2.0; int up = Rise(head, r, (gap & 1) == 0 ? 0.5 : 0), spring = top - V(3, 2, 1, 0) - up; w.Box(a, spring, 0, b, y1, th, S); if (gap > 1) { var o = new Win { r = r, head = head, h = 0, back = 1, T = T, T2 = S, inside = (u, yy) => 0, step = Q == 0 ? new[] { -1, -1, -2, -1 } : Q == 1 ? new[] { -1, -1 } : new int[0], wedge = look < 5 ? 0 : 9, key = look > 4 && Q < 2 }; Put(w, c, spring, o, th); } w.Box(a, top + V(4, 2, 1, 0), -V(2, 1, 0, 0), b, y1, th, T); w.Box(a, y1 - V(3, 2, 1, 1), -V(4, 2, 1, 1), b, y1, th, T); if (Q < 3) for (int e = 0; e < 2; e++) Rosette1(w, c + (e == 0 ? -1 : 1) * (b - a - col / 2 - V(4, 2, 1, 1)), top - V(9, 5, 3, 1), V(4, 2, 1, 1)); }
            for (int i = 0; i <= cnt; i++) { int a = Edge(len, cnt, Min(cnt - 1, i)), gap = Edge(len, cnt, Min(cnt - 1, i) + 1) - a - col - V(2, 1, 0, 0), spring = top - V(3, 2, 1, 0) - Rise(head, gap / 2.0, (gap & 1) == 0 ? 0.5 : 0); double cx = i == 0 ? cr : i == cnt ? len - cr : Edge(len, cnt, i); Column(w, cx, th / 2.0, y0, spring, cr, order, T); }
        }
        void Porch()
        {
            int pd = B(kind == 5 ? 3 : 3), y1 = ys[Min(1, ns)], th = V(12, 6, 3, 2), x0 = 0, x1 = L; foreach (var q in towers) if (towerAt == 2 || towerAt == 4) x0 = Max(x0, tw - U); foreach (var q in towers) if (towerAt == 3 || towerAt == 4) x1 = Min(x1, L - tw + U); int zs = mid0 >= 0 ? out0 : 0; pd += zs; int len = x1 - x0, cnt = Max(1, (int)Round(len / (double)L * n)); g.Box(x0, 0, -pd, x1, fl, 0, P); g.Box(x0 - V(4, 2, 1, 0), 0, -pd - V(4, 2, 1, 0), x1 + V(4, 2, 1, 0), fl - V(4, 2, 1, 1), 0, F); if ((cnt & 1) != (n & 1) && towerAt < 2) cnt = n;
            var w = g.At(x0, 0, -pd); ArcadeRow(w, len, cnt, fl, y1, th, look < 5 ? 4 : 2); ArcadeRow(g.At(x0, 0, 0, 1), pd, 1, fl, y1, th, look < 5 ? 4 : 2); ArcadeRow(g.At(x1, 0, -pd, 3), pd, 1, fl, y1, th, look < 5 ? 4 : 2); g.Box(x0, y1 - V(6, 3, 1, 1), -pd, x1, y1, 0, T); int o = V(3, 2, 1, 1); Balusters(g, x0 - o, x1 + o, y1, -pd - o, T, look < 5, (int)(bay * U)); Balusters(g.At(x0 - o, 0, 0, 1), 0, pd + o, y1, 0, T, look < 5, 0, false); Balusters(g.At(x1 + o, 0, -pd - o, 3), 0, pd + o, y1, 0, T, look < 5, 0, false);
            foreach (var q in towers) if (towerAt == 1) { g.Box(q.x0, y1, -pd - o, q.x1, y1 + V(24, 12, 6, 4), -pd - o - 1, 0); } Steps(g.At(0, 0, -pd), L, DoorW + B(2.5), fl / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), V(8, 5, 2, 1), V(8, 4, 1, 1), P); porch = pd; int tz = 0; foreach (var q in towers) if (towerAt == 1) tz = -q.z0; Doorway(g.At(0, 0, -Max(tz, mid0 >= 0 ? out0 : 0)), false, y1 - V(10, 5, 2, 1)); if (ns > 1 && Q < 4) { var up = g.At(0, 0, -Max(tz, mid0 >= 0 ? out0 : 0)); }
        }
        int porch; int DoorW => ((L / U) & 1) == 1 ? L / U < 6 || Q > 2 && L < 24 ? U : 3 * U : 2 * U;
        /// <summary>The door itself; rich: with a porch of stone round it.</summary>
        void Doorway(Pen w, bool rich, int lid)
        {
            int dwv = DoorW, dhv = B(2) + (dwv > 2 * U ? B(0.5) : 0); open = a["door"] == 1; dhv = Min(dhv, lid - fl - V(12, 6, 3, 1)); if (rich && look < 5) { Portal(w, L, dwv, dhv, V(18, 9, 4, 2), lid, dwv < 2 * U); return; }
            int head = look < 5 ? 3 : look == 8 || kind == 12 ? 0 : look == 9 && !rich ? 2 : 2; if (head > 0 && fl + dhv + Rise(head, dwv / 2.0, 0) + V(8, 4, 1, 1) > lid) head = fl + dhv + Rise(1, dwv / 2.0, 0) + V(8, 4, 1, 1) > lid ? 0 : 1; bool light = fl + dhv + (head == 0 ? V(12, 6, 3, 1) : Rise(head, dwv / 2.0, 0)) + V(8, 4, 1, 1) <= lid; w.Box((L - dwv) / 2, fl, -V(9, 5, 2, 1), (L + dwv) / 2, yp + V(4, 2, 1, 1), 0, 0); Door(w, L, fl, dwv, dhv, head, look == 8 ? 0 : look < 5 ? 0 : 1, t + (towerAt == 1 ? 0 : 0), look < 5 ? 2 : 1, light, look > 4); if (towerAt == 1) g.Box((L - dwv) / 2, fl, -U + t, (L + dwv) / 2, fl + dhv, t, 0);
            if (!rich || Q > 3) return; int topY0 = fl + dhv + (head == 0 ? light ? V(12, 6, 3, 1) : 0 : Rise(head, dwv / 2.0, 0) + V(3, 2, 1, 0)) + V(8, 4, 2, 1), cr = V(5, 3, 1, 1), off = dwv / 2 + V(10, 6, 2, 1) + cr, dp = V(18, 9, 4, 2); if (topY0 > lid - V(6, 3, 1, 1)) topY0 = lid - V(6, 3, 1, 1); for (int s = -1; s < 2; s += 2) { double cx = L / 2.0 + s * off; int a0 = (int)Round(cx - cr - V(3, 2, 0, 0)), b0 = (int)Round(cx + cr + V(3, 2, 0, 0)); w.Box(a0, 0, -dp, b0, fl + V(14, 7, 2, 1), 0, T); w.Box(a0 + V(1, 1, 0, 0), fl + V(14, 7, 2, 1), -V(3, 2, 1, 1), b0 - V(1, 1, 0, 0), topY0, 0, T); Column(w, cx, -dp + cr + V(3, 2, 0, 0), fl + V(14, 7, 2, 1), topY0, cr, kind == 11 ? 3 : 2, T); }
            int ha = off + cr + V(4, 2, 1, 0); int eh = V(10, 5, 2, 1); w.Box(L / 2 - ha, topY0, -dp, (L + 1) / 2 + ha, topY0 + eh, 0, T); w.Box(L / 2 - ha - V(3, 2, 1, 0), topY0 + eh - V(3, 2, 1, 1), -dp - V(3, 2, 1, 0), (L + 1) / 2 + ha + V(3, 2, 1, 0), topY0 + eh, 0, T); if (ns > 1 && ys[1] - (topY0 + eh) < B(1) || kind == 7) { int yb = ys[Min(1, ns)]; w.Box(L / 2 - ha, topY0 + eh, -dp, (L + 1) / 2 + ha, yb, 0, T); Balusters(w, L / 2 - ha - V(3, 2, 1, 0), (L + 1) / 2 + ha + V(3, 2, 1, 0), yb, -dp - V(3, 2, 1, 0), T); } else Triangle(w, L / 2 - ha - V(3, 2, 1, 0), (L + 1) / 2 + ha + V(3, 2, 1, 0), topY0 + eh, -dp - V(3, 2, 1, 0), 0, (int)(ha * 0.5), true);
        }
        void Entrance()
        {
            int deep = B(3.5); if (kind == 6) { for (int i = 0; i < ns; i++) ArcadeIn(i, i == ns - 1 && ns > 1 ? 2 : 1, B(3), i > 0); Doorway(g.At(0, 0, B(3)), false, ys[1] - V(8, 4, 1, 1)); FrontStep(); return; }
            if (kind == 8 && ground == 1) { OpenHall(); return; } if (kind == 13 && ground == 0 && mid0 >= 0 && towerAt != 1) { Rokoko(); return; }
            if (ground == 1) { ArcadeIn(0, 1, deep, false); if (kind != 10) Doorway(g.At(0, 0, deep), false, ys[1] - V(8, 4, 1, 1)); else HallPosts(); if (towerAt == 1) { Doorway(g.At(0, 0, -U), false, ys[1]); g.Box((L - DoorW) / 2, fl, t, (L + DoorW) / 2, fl + B(2), deep, 0); } FrontStep(); return; }
            if (ground == 2) { Porch(); return; } int z = towerAt == 1 ? U : mid0 >= 0 ? out0 : 0; var w = g.At(0, 0, -z); if (kind == 12) { int cols = n > 4 ? 4 : 2, step = n > 4 ? (int)(bay * U) : (int)(bay * U * 1.4); double r = V(9, 4.5, 2, 1); Portico(w, L, cols, step, B(3), fl, hn, r, 2, 0, R); Doorway(w, false, ys[1]); return; }
            int lid = kind == 7 ? ys[Min(1, ns)] : hn > ys[Min(1, ns)] ? ys[1] + (look < 5 ? B(0.8) : 0) : hn - V(6, 3, 1, 1); Doorway(w, true, lid - V(3, 2, 1, 0)); if (kind == 7) TwinSteps(w, L, DoorW + B(2.4), fl, V(18, 9, 4, 2) + B(1.6), P); else if (look > 4) Steps(w, L, DoorW + B(2), fl / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), V(8, 5, 2, 1), V(18, 9, 4, 2) + V(10, 5, 2, 1), P);
        }
        void FrontStep() { if (kind == 10) { p.Fill(g, 0, fl / 2, 1, V(14, 7, 3, 2), P); return; } int d = V(14, 7, 3, 2); g.Box(0, 0, -d - V(6, 3, 1, 0), L, fl / 2, 0, P); }
        void HallPosts() { int k = n; for (int i = 1; i < k; i++) { double x = Edge(L, k, i); Column(g, x, Z / 2.0, fl, ys[1] - V(4, 2, 1, 1), V(8, 4, 2, 1), 0, T); } }
        /// <summary>The ground floor of a timber house stands open on posts.</summary>
        void OpenHall()
        {
            int post = V(12, 6, 3, 2), y1 = ys[1] - V(10, 5, 2, 1); g.Box(-V(9, 5, 2, 1), fl, -V(9, 5, 2, 1), L + V(9, 5, 2, 1), y1, Z + V(9, 5, 2, 1), 0); for (int s = 0; s < 4; s++) { var w = Face0(s); int len = s % 2 == 0 ? L : Z, k = s % 2 == 0 ? n : ks; w.Box(0, y1, -V(2, 1, 1, 0), len, ys[1], V(12, 6, 3, 2), T); for (int i = 0; i <= k; i++) { int x = Edge(len, k, i), q = i == 0 ? 0 : i == k ? len - post : x - post / 2; w.Box(q - V(2, 1, 0, 0), fl, 0, q + post + V(2, 1, 0, 0), fl + V(12, 6, 2, 1), post + V(2, 1, 0, 0), F); w.Box(q, fl + V(12, 6, 2, 1), 0, q + post, y1, post, T); int arm = (int)(bay * U * 0.36); for (int e = 0; e < arm && Q < 3; e++) { int up = y1 - arm + e, tk = V(7, 4, 2, 1), rise = (int)(arm * (1 - Sqrt(Max(0, 1 - Sq(1 - e / (double)arm))))); for (int d = 0; d < 2; d++) { int xx = d == 0 ? q - e - 1 : q + post + e; if (xx < 0 || xx >= len) continue; w.Box(xx, Max(fl, y1 - rise - tk), V(2, 1, 0, 0), xx + 1, y1 - rise + 0 > y1 ? y1 : Max(y1 - rise, y1 - rise - tk + 1), post - V(2, 1, 0, 0), T); } } } }
            for (int i = 1; i < n; i++) { int x = Edge(L, n, i); g.Box(x - post / 2, fl, Z / 2 - post / 2, x - post / 2 + post, y1, Z / 2 - post / 2 + post, T); g.Box(x - post / 2, y1, 0, x - post / 2 + post, ys[1], Z, T); } p.Fill(g, 0, fl / 2, 1, V(14, 7, 3, 2), P);
        }
        void Inside()
        {
            if (a["inside"] == 1) return; if (kind == 13 && ground == 0) { Saele(); return; } int th = V(4, 2, 1, 1), z0 = Max(t, inner); int from = 0; if (ground == 1 && (kind == 8 || kind == 10)) from = 1; var y = new int[ns + 1 - from]; for (int i = from; i <= ns; i++) y[i - from] = ys[i]; if (inner > 0 && kind != 6) { Floors(t, z0, L - t, Z - t, new[] { ys[0], ys[1] }, true, Z > B(9) ? n : 0); from = 1; y = new int[ns]; for (int i = 1; i <= ns; i++) y[i - 1] = ys[i]; z0 = t; g.Box(t, ys[1] - th, t, L - t, ys[1], Z - t, W); } if (from > 0 && inner == 0) g.Box(t, ys[1] - th, t, L - t, ys[1], Z - t, W); Floors(t, z0, L - t, Z - t, y, true, Z > B(9) ? n : 0);
        }
        /// <summary>Columns before a wall with a pediment over them.</summary>
        void Portico(Pen w, int cx2, int cols, int step, int deep, int y0, int y1, double r, int order, int rise, byte cover)
        {
            int m = (int)Ceiling(r) + V(5, 3, 1, 0), wide = (cols - 1) * step + 2 * m, ent = V(22, 11, 5, 2), o = V(4, 2, 1, 1); if (((wide ^ cx2) & 1) == 1) wide++; int a = (cx2 - wide) / 2, b = a + wide; w.Box(a, 0, -deep, b, y0, 0, F); w.Box(a, y0 - V(4, 2, 1, 1), -deep - V(2, 1, 0, 0), b, y0, 0, P); for (int i = 0; i < cols; i++) { double cx = cx2 / 2.0 + (i - (cols - 1) / 2.0) * step; Column(w, cx, -deep + m, y0, y1 - ent, r, order, T); if (i == 0 || i == cols - 1) Pilaster(w, (int)Round(cx - r), (int)Round(2 * r), y0, y1 - ent, V(4, 2, 1, 1)); }
            int bw3 = 2 * m; w.Box(a, y1 - ent, -deep, b, y1, -deep + bw3, T); w.Box(a, y1 - ent, -deep, a + bw3, y1, 0, T); w.Box(b - bw3, y1 - ent, -deep, b, y1, 0, T); w.Box(a, y1 - V(5, 3, 1, 1), -deep, b, y1, 0, T); if (Q < 2) { w.Box(a + 1, y1 - ent + V(8, 4, 0, 0), -deep, b - 1, y1 - V(8, 4, 0, 0), -deep + 1, 0); var tooth = Q == 0 ? new[] { "###..", "###..", "###.." } : new[] { "##.", "##." }; Rail(w, a, b, y1 - V(8, 4, 0, 0), -deep - 2, -deep, T, tooth); } var outs = Outs("3455", "23", "1", "1"); int q = outs[outs.Length - 1]; for (int i = 0; i < outs.Length; i++) w.Box(a - outs[i], y1 + i, -deep - outs[i], b + outs[i], y1 + i + 1, 0, T); y1 += outs.Length;
            if (rise == 0) rise = (int)(wide * 0.2); Triangle(w, a - q, b + q, y1, -deep - q, -deep + V(8, 4, 2, 1), rise, true); int len = b - a + 2 * q; for (int x = 0; x < len; x++) { int h = Max(1, (int)Round(rise * (Min(x, len - 1 - x) + 1.0) / (len / 2.0))); for (int z = -deep + V(8, 4, 2, 1); z < B(9); z++) { if (z >= 0) { int rb = rows(z + eav); if (rb >= h) break; } w.Box(a - q + x, y1 + Max(0, h - V(5, 3, 1, 1)), z, a - q + x + 1, y1 + h, z + 1, cover); } } Steps(w.At(0, 0, -deep), cx2, wide, y0 / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), 0, 0, P);
        }
        // ---- a rococo palace ----
        bool Franz => kind == 11 || kind == 13;
        /// <summary>How far the balcony stands out at a place of the middle part: least at its ends, most over the door.</summary>
        int Schwung(int x, int len) { double u = (x + 0.5 - len / 2.0) / (len / 2.0 + B(0.7)); return Abs(u) >= 1 ? 0 : (int)(B(2.9) * (0.42 + 0.58 * (0.5 + 0.5 * Cos(PI * u)))); }
        void Rokoko()
        {
            int x0 = Edge(L, n, mid0, more), len = Edge(L, n, mid1, more) - x0, e = B(0.7), y1 = ys[Min(1, ns)], th = V(9, 5, 2, 1), rh = V(15, 8, 4, 2), rt = V(3, 2, 1, 1); var w = g.At(x0, 0, -out0); bool oben = ns > 1;
            for (int x = -e; x < len + e; x++) { int d = Schwung(x, len); if (d < 1) continue; int d1 = Min(Schwung(x - 1, len), Schwung(x + 1, len)); w.Box(x, 0, -d, x + 1, fl - V(3, 2, 1, 1), 0, F); w.Box(x, fl - V(3, 2, 1, 1), -d, x + 1, fl, 0, P); if (!oben) continue; w.Box(x, y1 - th, -d, x + 1, y1 - V(3, 2, 1, 1), 0, T); w.Box(x, y1 - V(3, 2, 1, 1), -d - V(2, 1, 1, 0), x + 1, y1, 0, T); int in0 = Max(1, Min(d1, d) - V(4, 2, 1, 1)); bool post = Q > 2 || (x + 999) % V(5, 3, 2, 2) < V(3, 2, 1, 1) || x < -e + V(4, 2, 1, 1) || x >= len + e - V(4, 2, 1, 1); if (post) w.Box(x, y1, -d, x + 1, y1 + rh - rt, -in0 + 1 > 0 ? 0 : -Max(1, in0), T); w.Box(x, y1 + rh - rt, -d - V(1, 0, 0, 0), x + 1, y1 + rh, -Max(1, in0 - V(1, 0, 0, 0)), T); if (Q < 3) w.Box(x, y1, -d, x + 1, y1 + V(2, 1, 0, 0), -Max(1, in0), T); }
            foreach (int x in new[] { -e, len + e - V(3, 2, 1, 1) }) if (oben) { int d = Max(Schwung(-e, len), Schwung(0, len)); for (int z = 1; z <= Schwung(-e, len) + V(2, 1, 0, 0); z++) if (z % V(5, 3, 2, 2) < V(3, 2, 1, 1)) w.Box(x, y1, -z, x + V(3, 2, 1, 1), y1 + rh, -z + 1, T); else w.Box(x, y1 + rh - rt, -z, x + V(3, 2, 1, 1), y1 + rh, -z + 1, T); }
            double r = V(7, 3.5, 1.5, 1); if (oben) foreach (double u in Q > 2 ? new[] { 0.1, 0.9 } : new[] { 0.0, 0.31, 0.69, 1.0 }) { double cx = u * len + (u < 0.05 ? -e / 2.0 + r : u > 0.95 ? e / 2.0 - r : 0); int d = Schwung((int)cx, len); Column(w, cx, -d + r + V(3, 2, 1, 0), fl, y1 - th, r, 2, T); }
            int zm = Schwung(len / 2, len); Doorway(w.At(-x0, 0, 0), false, oben ? y1 - th : hn - V(6, 3, 1, 1)); Steps(w.At(0, 0, -zm), len, DoorW + B(2.4), fl / V(4, 4, 2, 2), V(4, 4, 2, 2), V(8, 5, 2, 2), V(8, 5, 2, 1), 0, P);
            // the way out to the balcony
            if (oben) { int hw = B(0.65), y2 = y1 + B(1); w.Box(len / 2 - hw, y1, 0, len / 2 + hw, y2, t, 0); w.Box(len / 2 - hw, y1, V(3, 2, 1, 1), len / 2 + hw, y2, V(3, 2, 1, 1) + V(2, 1, 1, 1), Sash); if (Q == 0) foreach (int s in new[] { -1, 1 }) w.Box(len / 2 + s * hw / 2 - 5, y1 + 3, 2, len / 2 + s * hw / 2 + 5, y2 - 3, 3, Sash); if (open && Q < 2) w.Box(len / 2 - hw, y1, 0, len / 2 + hw, y1 + B(2.2), t, 0); }
        }
        /// <summary>The rooms of the palace: a hall with a round desk and the double stairs under a red carpet, above it the council, offices at both sides.</summary>
        void Saele()
        {
            if (a["inside"] == 1) return; int m = (n & 1) == 1 ? 5 : 4, sl = V(4, 2, 1, 1); if (Q > 1 || n < 7 || Z < B(11)) { Floors(t, t, L - t, Z - t, ys, true, 0); return; } int xa = Edge(L, n, (n - m) / 2, more), xb = Edge(L, n, (n + m) / 2, more), wd = V(5, 3, 1, 1), z0 = t, z1 = Z - t, mid = L / 2; byte rot = Mat(g, "PaintRed"), gold = Mat(g, "Gold"), li = Mat(g, "YellowGlass"), pu = Mat(g, "Plaster"), sage = Mat(g, "DaubAsh"), leaf = Mat(g, "PaintGreen"), stein = Mat(g, "WhiteMarble"), dun = Mat(g, "Shale");
            int rise = V(4, 2, 1, 1), run = V(5, 3, 1, 1), land = B(1.7); void Wand1(int i, int x, int za, int zb) { int y = ys[i], yc = ys[i + 1] - sl; g.Box(x, y, za, x + wd, yc, zb, pu); g.Box(x - 1, y, za, x + wd + 1, y + B(1), zb, sage); }
            void Tuer0(int i, bool alongZ, int at, int c, double wide) { int y = ys[i], hw = B(wide / 2), h = B(2.4), f = V(2, 1, 1, 1); if (alongZ) { g.Box(at - 1, y, c - hw - f, at + wd + 1, y + h + f, c + hw + f, W2); g.Box(at - 1, y, c - hw, at + wd + 1, y + h, c + hw, 0); } else { g.Box(c - hw - f, y, at - 1, c + hw + f, y + h + f, at + wd + 1, W2); g.Box(c - hw, y, at - 1, c + hw, y + h, at + wd + 1, 0); } }
            void Tisch(int x, int z, int y, int s) { var w = g.At(x, 0, z, s); int hw = B(0.7), hd = B(0.38), h = B(0.75), f = V(2, 1, 1, 1); w.Box(-hw, y + h, -hd, hw, y + h + f, hd, W); foreach (int e in new[] { -hw, hw - V(6, 3, 1, 1) }) w.Box(e, y, -hd + 1, e + V(6, 3, 1, 1), y + h, hd - 1, W); w.Box(-hw + 1, y + B(0.3), -hd + 1, hw - 1, y + h, -hd + 2, W); w.Box(-V(4, 2, 0, 0), y + h + f, -2, V(4, 2, 0, 0), y + h + f + 1, 2, pu); w.Box(hw - V(5, 3, 1, 1), y + h + f, -1, hw - V(3, 2, 0, 0), y + h + f + V(5, 3, 1, 1), 1, gold); Stuhl0(w, 0, hd + V(5, 3, 1, 1), y); }
            void Stuhl0(Pen w, int x, int z, int y) { int h = V(4, 2, 1, 1), k = B(0.42); w.Box(x - h, y + k, z - h, x + h, y + k + V(2, 1, 1, 1), z + h, rot); foreach (int e in new[] { -h, h - 1 }) foreach (int q in new[] { -h, h - 1 }) w.Box(x + e, y, z + q, x + e + 1, y + k, z + q + 1, W2); w.Box(x - h, y + k, z + h - 1, x + h, y + k + B(0.55), z + h, W2); }
            void Regal(int x, int z, int y, int s) { var w = g.At(x, 0, z, s); int hw = B(0.75), d = V(6, 3, 1, 1), h = B(2.1); w.Box(-hw, y, 0, hw, y + h, d, W2); for (int k = 0; k < 4; k++) { int ya = y + 1 + k * h / 4, yb = y + (k + 1) * h / 4 - 1; w.Box(-hw + 1, ya, V(2, 1, 1, 1), hw - 1, yb, d, 0); for (int i = -hw + 1; i < hw - 1; i++) { double q = Hash01(i / V(2, 1, 1, 1), k, x + z); if (q > 0.12) w.Box(i, ya, V(2, 1, 1, 1), i + 1, yb - (q > 0.6 ? 1 : 0) - 1, d - 1, q < 0.3 ? rot : q < 0.5 ? leaf : q < 0.75 ? W : pu); } } }
            void Luester(int x, int z, int i) { int yc = ys[i + 1] - sl, r = B(0.5), yr = yc - B(0.5); g.Box(x, yr, z, x + 1, yc, z + 1, gold); for (int k = 0; k < 8; k++) { double an = k * PI / 4; int px = (int)Round(x + Sin(an) * r), pz = (int)Round(z + Cos(an) * r); g.Box(px, yr, pz, px + 1, yr + V(2, 1, 1, 1), pz + 1, gold); g.Box(px, yr + V(2, 1, 1, 1), pz, px + 1, yr + V(4, 2, 1, 1), pz + 1, li); } Drum(g, x + 0.5, z + 0.5, yr - V(2, 1, 1, 1), yr, r + 1, 1.8, 0, gold); g.Box(x - r, yr - V(2, 1, 1, 1), z, x + r + 1, yr, z + 1, gold); g.Box(x, yr - V(2, 1, 1, 1), z - r, x + 1, yr, z + r + 1, gold); }
            int ra = Pav ? out0 : 0;
            // from the office at the back a steep flight goes up under the roof
            void Dachtreppe(int x1, int za, int y, int yb) { int k = (yb - y + rise - 1) / rise, w0 = B(1.05), from = za + B(0.9), q0 = Min(run, (z1 - B(0.75) - from) / k), x0 = x1 - w0; if (q0 < V(3, 2, 1, 1)) return; int zo = from + Max(0, k - (B(3.2) + sl) / rise) * q0, r1 = V(15, 8, 3, 2); g.Box(x0, yb - sl, zo, x1, yb, from + k * q0, 0); for (int q = 0; q < k; q++) { int top = Min(yb, y + (q + 1) * rise), z = from + q * q0; g.Box(x0, Max(y, top - V(8, 4, 1, 1)), z, x1, top, z + q0, W); g.Box(x0 - 1, top + V(12, 6, 3, 2), z, x0, top + V(14, 7, 4, 3), z + q0, W2); g.Box(x0 - 1, top + V(12, 6, 3, 2) - rise, z, x0, top + V(12, 6, 3, 2), z + q0, W2); if (q % 2 == 0) g.Box(x0 - 1, Max(y, top - V(8, 4, 1, 1)), z, x0, top + V(12, 6, 3, 2), z + 1, W2); } for (int z = zo; z < from + k * q0 - B(0.2); z++) { g.Box(x0 - 2, yb + r1 - V(2, 1, 1, 1), z, x0, yb + r1, z + 1, W2); if (z % V(5, 3, 2, 2) == 0) g.Box(x0 - 2, yb, z, x0 - 1, yb + r1, z + 1, W2); } for (int x = x0 - 2; x < x1; x++) { g.Box(x, yb + r1 - V(2, 1, 1, 1), zo - 2, x + 1, yb + r1, zo, W2); if (x % V(5, 3, 2, 2) == 0) g.Box(x, yb, zo - 2, x + 1, yb + r1, zo - 1, W2); } }
            for (int i = 1; i <= ns; i++) p.Fill(g, ys[i] - sl, ys[i], -9999, -t + 1, i < ns ? W : pu); int fh = B(2.1), gap = V(6, 3, 1, 1), xm = B(1.35), zs = 0;
            for (int i = 0; i < ns; i++)
            {
                int y = ys[i], yc = ys[i + 1] - sl; foreach (int x in new[] { xa - wd / 2, xb - wd / 2 }) { Wand1(i, x, z0, z1); Tuer0(i, true, x, z0 + (z1 - z0) * 3 / 10, 1.8); }
                foreach (int s in new[] { 0, 1 }) { int a0 = s == 0 ? t - ra : xb + wd / 2 + 1, a1 = s == 0 ? xa - wd / 2 : L - t + ra, zc = z0 + (z1 - z0) * 55 / 100, c = (a0 + a1) / 2; g.Box(a0, y, zc, a1, yc, zc + wd, pu); int xt = s == 0 ? a1 - B(2.3) : a0 + B(1.4); Tuer0(i, false, zc, xt, 1.2); Luester(c, (z0 + zc) / 2, i); Luester(c, (zc + z1) / 2, i); int st0 = B(2.5); for (int k = 0; k < 3; k++) { int x = a0 + (a1 - a0) * (2 * k + 1) / 6; if (Abs(x - xt) > B(1.3)) Tisch(x, zc + (z1 - zc) / 2, y, 0); if (k != (s == 0 ? 2 : 0)) Tisch(x, z0 + (zc - z0) * 45 / 100, y, 2); if (s > 0 || i < ns - 1 || k < 2) Regal(x, z1, y, 2); } if (s == 0 && i == ns - 1) Dachtreppe(a1, zc + wd, y, ys[ns]); }
                if (i == 0) { int cz = z0 + (z1 - z0) * 34 / 100, rr = B(1.35), hh = B(1); Drum(g, mid, cz, y, y + hh, rr, V(6, 3, 1, 1), 0, pu); Drum(g, mid, cz, y + hh, y + hh + V(2, 1, 1, 1), rr + 1, V(8, 4, 1, 1), 0, W2); g.Box(mid - B(0.45), y, cz + B(0.7), mid + B(0.45), y + hh + V(3, 2, 1, 1), cz + rr + 2, 0); Stuhl0(g, mid, cz, y); foreach (int x in new[] { xa + B(2.4), xb - B(2.4) }) foreach (int z in new[] { z0 + B(2), z0 + (z1 - z0) * 58 / 100 }) Column(g, x, z, y, yc, V(6, 3, 1, 1), 2, T); }
                else { int cz = z0 + (z1 - z0) * 36 / 100, hl = B(3.6), hd = B(0.7), h = B(0.75); g.Box(mid - hl - B(1), y, cz - hd - B(1.1), mid + hl + B(1), y + 1, cz + hd + B(1.1), rot); g.Box(mid - hl, y + h, cz - hd, mid + hl, y + h + V(2, 1, 1, 1), cz + hd, W2); foreach (int x in new[] { mid - hl + B(0.6), mid + hl - B(0.6) }) g.Box(x - V(5, 3, 1, 1), y, cz - B(0.35), x + V(5, 3, 1, 1), y + h, cz + B(0.35), W2); for (int k = 0; k < 6; k++) { int x = mid - hl + (2 * k + 1) * hl / 6; Stuhl0(g, x, cz + hd + V(5, 3, 1, 1), y); Stuhl0(g.At(x, 0, cz, 2), 0, hd + V(5, 3, 1, 1), y); g.Box(x - 3, y + h + V(2, 1, 1, 1), cz - hd + 2, x + 3, y + h + V(2, 1, 1, 1) + 1, cz - hd + V(6, 4, 1, 1), pu); } }
                Luester(mid, z0 + (z1 - z0) * 34 / 100, i); foreach (int x in new[] { xa + B(1.6), xb - B(1.6) }) Luester(x, z0 + (z1 - z0) * 34 / 100, i);
            }
            // the stairs: two flights along the sides to a landing at the back, one flight in the middle back to the front
            for (int i = 0; i + 1 < ns; i++)
            {
                int y = ys[i], yb = ys[i + 1], h = yb - y, k = (h / 2 + rise - 1) / rise, ym = y + h / 2, zl = z1 - land, za = zl - k * run, k2 = (yb - ym + rise - 1) / rise, zt = zl - k2 * run; int xl = mid - xm - gap - fh, xr = mid + xm + gap; g.Box(xl - 2, yb - sl, Min(za, zt), xr + fh + 2, yb, z1, 0); byte te = rot; g.Box(xl, ym - V(5, 3, 1, 1), zl, xr + fh, ym, z1, stein); g.Box(xl + V(4, 2, 1, 1), ym - 1, zl, xr + fh - V(4, 2, 1, 1), ym, z1 - V(4, 2, 1, 1), te);
                for (int q = 0; q < k; q++) { int top = Min(ym, y + (q + 1) * rise), z = za + q * run; foreach (int x in new[] { xl, xr }) { g.Box(x, y, z, x + fh, top, z + run, stein); g.Box(x + V(4, 2, 1, 1), top - 1, z, x + fh - V(4, 2, 1, 1), top, z + run, te); foreach (int xx in new[] { x, x + fh - V(2, 1, 1, 1) }) Docke(xx, z, top, q); } }
                for (int q = 0; q < k2; q++) { int top = Min(yb, ym + (q + 1) * rise), z = zl - (q + 1) * run; g.Box(mid - xm, top - V(6, 3, 1, 1), z, mid + xm, top, z + run, stein); g.Box(mid - xm + V(4, 2, 1, 1), top - 1, z, mid + xm - V(4, 2, 1, 1), top, z + run, te); foreach (int xx in new[] { mid - xm, mid + xm - V(2, 1, 1, 1) }) Docke(xx, z, top, q); }
                void Docke(int xx, int z, int top, int q) { int rh = V(14, 7, 3, 2); if (q % 2 == 0) g.Box(xx, top, z + 1, xx + V(2, 1, 1, 1), top + rh, z + 1 + V(2, 1, 1, 1), stein); g.Box(xx - (Q == 0 ? 1 : 0), top + rh - rise, z, xx + V(2, 1, 1, 1), top + rh + V(2, 1, 1, 1), z + run, W2); }
                // the rail round the opening above
                int r1 = V(15, 8, 3, 2); void Gelaender(int xa1, int zz0, int xb1, int zz1) { bool ax = xb1 - xa1 > zz1 - zz0; for (int u = 0; u < (ax ? xb1 - xa1 : zz1 - zz0); u++) { int x = ax ? xa1 + u : xa1, z = ax ? zz0 : zz0 + u; if (u % V(5, 3, 2, 2) < V(2, 1, 1, 1)) g.Box(x, yb, z, x + (ax ? 1 : 2), yb + r1 - 2, z + (ax ? 2 : 1), stein); g.Box(x, yb + r1 - V(2, 1, 1, 1), z, x + (ax ? 1 : 2), yb + r1, z + (ax ? 2 : 1), W2); } }
                int zf = Min(za, zt); Gelaender(xl - 4, zf, xl - 2, z1); Gelaender(xr + fh + 2, zf, xr + fh + 4, z1); int frei = i + 2 < ns ? fh + 2 : 0; Gelaender(xl - 2 + frei, zf - 2, mid - xm, zf); Gelaender(mid + xm, zf - 2, xr + fh + 2 - frei, zf); if (zt > zf) g.Box(mid - xm, yb - sl, zf, mid + xm, yb, zt, W); zs = zf;
            }
        }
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
        /// <summary>A doorway with stepped sides in a porch of its own; dp: how far it stands out, lid: no part of it goes higher.</summary>
        void Portal(Pen w, int cx2, int wide, int doorH, int dp, int lid, bool small)
        {
            int rr = small ? V(9, 5, 2, 1) : V(15, 8, 4, 1), head = win > 5 ? 2 : win == 3 ? 5 : 3, beam = V(4, 2, 1, 0); double r = wide / 2.0; var o = new Win { r = r, h = doorH + beam, head = head, back = dp + V(7, 4, 1, 1), glass = V(3, 2, 1, 1), T = T, T2 = S, M = T, G = G, B = M, step = new int[rr], tone = new byte[rr] };
            for (int i = 0; i < rr; i++) { int d = (int)Round((dp + V(5, 3, 1, 0)) * (1 - (i + 1.0) / (rr + 0.5))), m = i % 5; if (Q == 0) { d += m == 0 ? 2 : m == 2 || m == 3 ? -1 : 0; } else if (Q == 1 && i % 3 == 0) d++; o.step[i] = d; o.tone[i] = Q == 0 ? m < 2 ? S : T : Q == 1 ? i % 3 == 0 ? S : T : (i & 1) == 0 ? T : S; }
            Leaf(o, doorH, beam); int R = (int)Ceiling(r) + rr + V(6, 3, 1, 1), x0 = (cx2 - 2 * R) / 2, x1 = x0 + 2 * R, yg = fl + o.h + V(3, 2, 1, 0), rise = Min((int)(R * (head == 3 ? 2.1 : head == 5 ? 1.15 : 1.35)), lid - yg), need = Rise(head, r, (wide & 1) == 0 ? 0.5 : 0, rr) - V(3, 2, 1, 0) + V(3, 2, 1, 1); bool flatTop = rise < need * 1.15; int pr = V(6, 3, 1, 1), f = V(3, 1, 0, 0);
            if (flatTop) { w.Box(x0, 0, -dp, x1, yg + need, 0, T); Band(w, x0, -dp, x1, 1, yg + need, D, Q == 0 ? new[] { 1, 2, 3, 2 } : Q == 1 ? new[] { 1, 1 } : new[] { 0 }); }
            else { w.Box(x0, 0, -dp, x1, yg, 0, T); var top = new int[2 * R]; for (int x = 0; x < 2 * R; x++) top[x] = Max(1, (int)Round(rise * (Min(x, 2 * R - 1 - x) + 1.0) / R)); Raise(w.At(x0, 0, 0), top, yg, -dp, 0, S, T, V(4, 2, 1, 1), V(1, 1, 0, 0), false); if (Q < 2) { int gap = V(8, 4, 0, 0); for (int x = gap / 2; x < R - gap / 2; x += gap) for (int s = 0; s < 2; s++) { int a0 = s == 0 ? x : 2 * R - x - V(3, 2, 0, 0); w.Box(x0 + a0, yg + top[x], -dp, x0 + a0 + V(3, 2, 0, 0), yg + top[Min(R, x + 2)] + V(4, 2, 0, 0), -dp + V(4, 2, 0, 0), T); } } double free = rise - need; if (Q < 3 && free > V(20, 10, 5, 9)) Rosette1(w.At(0, 0, -dp), cx2, yg + need + (int)(free * 0.08), Max(1.5, free * 0.17)); if (look < 5) Pinnacle(w, cx2, -dp, yg + rise - V(2, 1, 0, 0), V(3, 2, 1, 1), V(3, 2, 1, 0), V(9, 5, 2, 1), T, T); else Sign(w, cx2, -dp, yg + rise - 1, 0.7); }
            w.Box(x0 - f, 0, -dp - f, x1 + f, fl + V(6, 3, 1, 0), 0, F); if (Q < 2) w.Box(x0 - f + 1, fl + V(6, 3, 0, 0), -dp - f + 1, x1 + f - 1, fl + V(8, 4, 0, 0), 0, T); Put(w.At(0, 0, -dp), cx2, fl, o, dp + t); if (open) w.Box((cx2 - wide) / 2, fl, -dp, (cx2 + wide) / 2, fl + doorH, t, 0);
            if (!small && look < 7 && props > 2) for (int s = -1; s < 2; s += 2)
                {
                    int pw = V(22, 11, 5, 2), a0 = s < 0 ? x0 - pw : x1, a1 = a0 + pw, pd = Max(1, dp - V(4, 2, 1, 0)), ph = yg + (flatTop ? 0 : rise / 4); w.Box(a0, 0, -pd, a1, ph, 0, T); w.Box(a0 - f, 0, -pd - f, a1 + f, fl + V(6, 3, 1, 0), 0, F); Pinnacle(w, a0 + a1, -pd, ph, V(8, 4, 2, 1), V(10, 5, 2, 1), V(26, 13, 7, 3), T, T);
                    if (Q < 3) { int ny = fl + V(18, 9, 4, 0), nh = V(38, 19, 8, 0), nw2 = V(14, 7, 3, 0); var nn = new Win { r = nw2 / 2.0, head = head == 5 ? 3 : head, back = V(8, 4, 1, 1), glass = 1, G = S, T = T }; nn.step = Q == 0 ? new[] { 1, -1 } : new int[0]; nn.h = nh - Rise(nn.head, nn.r, (nw2 & 1) == 0 ? 0.5 : 0); var pn = w.At(0, 0, -pd); int c2 = a0 + a1; if (((c2 ^ nw2) & 1) == 1) c2 += s; Put(pn, c2, ny, nn, V(9, 5, 2, 1)); Saint(pn, c2, ny + V(3, 1, 0, 0), V(8, 4, 1, 0), (int)(nh * 0.72), T); if (Q < 2) pn.Box((c2 - nw2) / 2 - 1, ny - V(3, 2, 0, 0), -V(4, 2, 0, 0), (c2 + nw2) / 2 + 1, ny, 0, T); }
                }
            int extra = !small && look < 7 && props > 2 ? V(22, 11, 5, 2) : 0; Steps(w, cx2, 2 * R + 2 * extra + V(8, 4, 2, 0), V(4, 2, 2, 1), V(4, 4, 2, 2), V(8, 5, 2, 2), V(8, 5, 2, 1), dp + f + V(14, 7, 3, 1), P); 
        }
        void Leaf(Win o, int doorH, int beam)
        {
            for (int i = 0; i < 4; i++) o.doorPaint[4 + i] = new[] { W, W2, Mat(g, "Iron"), G }[i]; o.doorPaint[8] = S; o.doorPaint[9] = T; o.doorPaint[10] = D; double r = o.r; var leaf = Leaves(r, doorH, 2 * r > V(20, 10, 5, 2), look == 9 ? 1 : 0, Q); int head = o.head;
            o.inside = (u, y) =>
            {
                if (y < doorH) return open ? 0 : leaf(u, y); if (y < doorH + beam) return 9 + 16 * V(3, 2, 1, 0); if (Q > 1) return 8; double v = y + 0.5 - doorH - beam, cy = r * (head == 3 ? 0.62 : 0.42), d = Sqrt(u * u + Sq(v - cy)), ro = r * 0.42; if (Abs(d - ro) < V(1.2, 0.8, 1, 1)) return 9 + 32; if (d < ro) { double an = Atan2(u, v - cy), f = PI / 3, b = an - Round(an / f) * f; return d < ro * 0.75 && Abs(d * Sin(b)) < V(1.1, 0.7, 1, 1) ? 9 + 16 : 10; }
                bool edge = false; for (int k = 1; k <= V(2, 1, 1, 1); k++) edge |= o.Ring(Abs(u) + k, y) != 0 || o.Ring(u, y + k) != 0; return edge ? 9 + 16 : 8;
            };
        }
        /// <summary>A small round opening with leaves, blind.</summary>
        void Rosette1(Pen w, int cx2, int y, double r) { r = (cx2 & 1) == 0 ? Round(r) : Round(r - 0.5) + 0.5; if (r < 1.5) return; var o = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(3, 2, 1, 1), glass = 1, G = D, M = T, T = T, step = Q < 2 ? new[] { -1 } : new int[0], mull = 1.6 }; int n = r > 9 ? 6 : 4; o.inside = (u, yy) => { double v = yy + 0.5 - o.h, lr = r * 0.44, far = r * 0.48; if (u * u + v * v < Sq(r * 0.3)) return 1; for (int i = 0; i < n; i++) { double q = 2 * PI * i / n; if (Sq(u - far * Sin(q)) + Sq(v - far * Cos(q)) < Sq(lr * (n > 4 ? 0.78 : 0.95))) return 1; } return 3; }; Put(w, cx2, y, o, V(4, 2, 1, 1) + 1); }
        /// <summary>A row of arches with figures.</summary>
        void Gallery(Pen w, int x0, int x1, int y, int high, bool kings)
        {
            int p = V(20, 10, 4, 2), len = x1 - x0, n = Max(1, len / p), deep = V(7, 4, 1, 1), col = V(4, 2, 1, 1); if (len < p) return; int a0 = x0 + (len - n * p) / 2, head = win > 5 ? 2 : 3; w.Box(x0, y, 0, x1, y + high, deep, 0); w.Box(x0, y, deep, x1, y + high, deep + 1, S);
            for (int i = 0; i <= n; i++) { int x = a0 + i * p - col / 2, xa = i == 0 ? x0 : x, xb = i == n ? x1 : x + col; w.Box(Max(x0, xa), y, 0, Min(x1, xb), y + high, deep, T); if (Q < 2 && i > 0 && i < n) { w.Box(x - 1, y, -1, x + col + 1, y + V(3, 1, 0, 0), deep, T); w.Box(x, y + V(4, 2, 0, 0), deep - V(3, 2, 0, 0), x + col, y + high - V(12, 6, 0, 0), deep, 0); } }
            double r = (p - col) / 2.0; int spring = high - V(3, 2, 1, 0) - Rise(head, r, ((p - col) & 1) == 0 ? 0.5 : 0); for (int i = 0; i < n; i++) { int xc = a0 + i * p + col - col / 2; for (int x = 0; x < p - col; x++) { double d = Abs(x + 0.5 - r); w.Box(xc + x, y + spring + Rise(head, r, d), 0, xc + x + 1, y + high, deep, T); } if (kings && Q < 3) Saint(w, 2 * xc + p - col, y + V(2, 1, 0, 0), deep, (int)(spring * V(0.92, 0.95, 1, 1)), S); }
            w.Box(x0, y - V(4, 2, 1, 1), -V(3, 2, 1, 0), x1, y, deep, T); w.Box(x0, y + high, -V(3, 2, 1, 0), x1, y + high + V(4, 2, 1, 1), deep, T);
        }
        /// <summary>A square frame round a rose; the corners carry little rosettes.</summary>
        void Square(Pen w, int cx, int cy, int r) { int f = V(5, 3, 1, 1), o = V(3, 2, 1, 1); for (int s = 0; s < 4; s++) { if (s < 2) w.Box(cx - r, s == 0 ? cy - r : cy + r - f, -o, cx + r, s == 0 ? cy - r + f : cy + r, 1, T); else w.Box(s == 2 ? cx - r : cx + r - f, cy - r, -o, s == 2 ? cx - r + f : cx + r, cy + r, 1, T); } if (Q > 1) return; double q = (r - f) * 0.13; for (int s = 0; s < 4; s++) Rosette1(w, 2 * (cx + (s % 2 == 0 ? -1 : 1) * (r - f - (int)Ceiling(q) - V(4, 2, 1, 1))), cy + (s < 2 ? -1 : 1) * (r - f - (int)Ceiling(q) - V(4, 2, 1, 1)) - (int)Round(q), q); }
        /// <summary>A flat column with a foot and a head.</summary>
        void Pilaster(Pen w, int x, int wide, int y0, int y1, int o)
        {
            w.Box(x, y0, -o, x + wide, y1, 0, T); int b = V(6, 3, 1, 1), f = V(2, 1, 0, 0); w.Box(x - f, y0, -o - f, x + wide + f, y0 + b, 0, T); w.Box(x - f, y1 - V(12, 6, 2, 1), -o - f, x + wide + f, y1 - V(9, 5, 1, 0), 0, T); w.Box(x - f, y1 - V(4, 2, 1, 1), -o - f, x + wide + f, y1, 0, T); if (Q == 0) { for (int i = 0; i < wide; i += 4) w.Box(x + i, y1 - 9, -o - 1, x + i + 2, y1 - 4, 0, T); for (int i = 3; i < wide - 2; i += 4) w.Box(x + i, y0 + b + 4, -o, x + i + 1, y1 - 16, -o + 1, 0); }
        }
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
        /// <summary>Open arches between little posts in the wall of the gallery.</summary>
        void Loggias(Plan p, int y0, int y1)
        {
            int pc = V(20, 10, 4, 2), col = V(4, 2, 1, 1), th = V(4, 2, 1, 1); double r = (pc - col) / 2.0; int high = y1 - y0; for (int x = p.X; x < p.X + p.W; x++) for (int z = p.Z; z < p.Z + p.D; z++) { int f = p.Far(x, z); if (f > 0 || f <= -th) continue; bool side = false, front = false; for (int k = 1; k <= th; k++) { side |= !p.In(x - k, z) || !p.In(x + k, z); front |= !p.In(x, z - k) || !p.In(x, z + k); } if (side && front) { g.Box(x, y0, z, x + 1, y1, z + 1, T); continue; } int s = side ? z : x, m = ((s + pc / 2) % pc + pc) % pc; if (m < col) { g.Box(x, y0, z, x + 1, y1, z + 1, T); continue; } int top = high - Rise(2, r, 0) - V(2, 1, 0, 0) + Rise(2, r, Abs(m - col + 0.5 - r)); if (Q > 2) continue; g.Box(x, y0 + Max(0, top), z, x + 1, y1, z + 1, T); }
        }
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
        "Glass|glass-plain|8fb9c9|Clear glass|Прозрачное стекло", "Quartz|glass-quartz|c4bab4|Quartz glass|Кварцевое стекло", "GreenGlass|glass-green|7d9a3a|Green glass|Зелёное стекло", "BlueGlass|glass-blue|2c7f99|Blue glass|Синее стекло", "VioletGlass|glass-violet|8c5f8c|Violet glass|Фиолетовое стекло", "RedGlass|glass-red|af3f3f|Red glass|Красное стекло", "YellowGlass|glass-yellow|c4b04a|Yellow glass|Жёлтое стекло", "BrownGlass|glass-brown|8a5222|Brown glass|Коричневое стекло", "SmokyGlass|glass-smoky|534c49|Smoky glass|Дымчатое стекло", "PinkGlass|glass-pink|c27096|Pink glass|Розовое стекло", "VintageGlass|glass-vintage|c7b3a6|Old glass|Старинное стекло",
        "LimeCobble|cobblestone-limestone|8f8669|Limestone cobble|Известняковый булыжник", "LimeAged|drystone-limestone|857b5a|Dry limestone wall|Сухая кладка из известняка", "Mudbrick|mudbrick-light|8e8263|Light mudbrick|Светлый саман", "MudDark|mudbrick-dark|62573e|Dark mudbrick|Тёмный саман", "Rammed|rammed-light-plain|837967|Rammed earth|Землебит", "SandCobble|cobblestone-sandstone|b5905b|Sandstone cobble|Песчаниковый булыжник", "SandAged|agedstonebricks-sandstone|9e7941|Old sandstone bricks|Старый песчаниковый кирпич",
        "ClayCobble|cobblestone-claystone|7f6644|Claystone cobble|Аргиллитовый булыжник", "BasaltCobble|cobblestone-basalt|363939|Basalt cobble|Базальтовый булыжник", "PhylliteCobble|cobblestone-phyllite|706966|Phyllite cobble|Филлитовый булыжник", "ShaleCobble|cobblestone-shale|4a4c4c|Shale cobble|Сланцевый булыжник", "Suevite|rock-suevite|7f7d71|Suevite|Зювит", "Peridotite|rock-peridotite|6d6b4a|Peridotite|Перидотит", "Chert|cobblestone-chert|5f4633|Chert cobble|Кремнистый булыжник", "Dirt|packeddirt|735b36|Packed dirt|Утрамбованная земля", "Hay|hay-normal-ud|79693e|Hay|Сено",
        "TileFire|clayshingleblock-fire|957754|Yellow shingles|Жёлтая черепица", "FireBrick|claybricks-good-fire|977f5d|Fire bricks|Шамотный кирпич", "Kimberlite|rockpolished-kimberlite|4b5d55|Polished kimberlite|Полированный кимберлит", "KimberRaw|rock-kimberlite|667670|Kimberlite|Кимберлит",
        "PaintRed|creativeblock-32|b62727|Red paint (creative block)|Красная краска (творческий блок)", "PaintOrange|creativeblock-35|b67727|Orange paint (creative block)|Оранжевая краска (творческий блок)", "PaintYellow|creativeblock-37|b6ad27|Yellow paint (creative block)|Жёлтая краска (творческий блок)", "PaintGreen|creativeblock-10|428838|Green paint (creative block)|Зелёная краска (творческий блок)", "PaintTeal|creativeblock-47|27b69b|Turquoise paint (creative block)|Бирюзовая краска (творческий блок)", "PaintBlue|creativeblock-51|2766b6|Blue paint (creative block)|Синяя краска (творческий блок)", "PaintViolet|creativeblock-56|6e27b6|Violet paint (creative block)|Фиолетовая краска (творческий блок)", "PaintPink|creativeblock-60|b62791|Pink paint (creative block)|Розовая краска (творческий блок)", "PaintWhite|creativeblock-79|dadada|White paint (creative block)|Белая краска (творческий блок)", "PaintGrey|creativeblock-73|828282|Grey paint (creative block)|Серая краска (творческий блок)", "PaintBlack|creativeblock-66|1d1d1d|Black paint (creative block)|Чёрная краска (творческий блок)" };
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
}
