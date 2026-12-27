using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ChurchGenerator : IShapeGenerator
{
    public string Name => "Church";
    public string DisplayName => Lang.L("Church, cathedral", "Церковь, собор");
    public string Description => Lang.L(
        "Churches of twelve kinds, from a chapel to a cathedral with flying buttresses: naves with aisles, transepts, apses, towers and spires, traceried windows and roses, vaults on columns inside. Number of bays, towers, domes, windows, buttresses and roofs can be changed. Materials are real blocks of the game. A cathedral in full size is 10 to 25 million voxels: take fewer bays and a narrower nave for it, or the half size.",
        "Храмы двенадцати видов, от часовни до собора с аркбутанами: нефы, трансепты, апсиды, башни и шпили, окна с каменным узором и розы, внутри своды на столбах. Меняются число пролётов, башни, купола, окна, контрфорсы и крыши. Материалы — настоящие блоки игры. Собор в полный рост — это 10–25 миллионов вокселей: для него уменьшите число пролётов и ширину нефа или возьмите половину.");

    static readonly string[] Kinds = {
        "Twin|Neo-Gothic with two spires|Неоготика с двумя шпилями", "French|French cathedral|Французский собор", "Minster|German minster with one great tower|Немецкий собор с одной башней", "Brick|Brick Gothic|Кирпичная готика", "English|English cathedral|Английский собор", "Italian|Italian, striped marble|Итальянский полосатый",
        "Romanesque|Romanesque|Романский", "Chapel|Chapel|Часовня", "Village|Village church|Сельская церковь", "Baroque|Baroque|Барокко", "Russian|Russian white stone church|Русский белокаменный храм", "Stave|Norwegian stave church|Норвежская ставкирка" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    static readonly string[] Fronts = { "Auto|As the kind has it|Как у вида", "None|No towers|Без башен", "One|One tower|Одна башня", "Two|Two towers|Две башни" };
    static readonly string[] Tops = { "Auto|As the kind has it|Как у вида", "Gablets|Spire between steep gables|Шпиль среди острых щипцов", "Flat|Openwork parapet and pinnacles|Ажурный парапет и фиалы", "Openwork|Octagon with an openwork spire|Восьмерик с ажурным шпилем", "Saddle|Saddle roof with stepped gables|Двускатная крыша со ступенчатыми щипцами", "Pyramid|Pyramid|Шатёр", "Helm|Rhenish helm|Рейнский шлем", "Onion|Onion|Луковица", "Needle|Needle|Игла", "Bell|Bell roof with a lantern|Колокол с фонариком", "Battle|Battlements|Зубцы" };
    static readonly string[] Middles = { "Auto|As the kind has it|Как у вида", "None|Nothing|Ничего", "Fleche|Slender ridge turret|Тонкий шпилик на коньке", "Square|Square tower|Квадратная башня", "Octagon|Eight-sided tower|Восьмигранная башня", "Dome|Dome|Купол", "Five|One great and four small domes|Большой купол и четыре малых" };
    static readonly string[] Arms = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Short|Short|Короткий", "Long|Long|Длинный" };
    static readonly string[] Ends = { "Auto|As the kind has it|Как у вида", "Flat|Straight wall|Прямая стена", "Polygon|Many-sided apse|Гранёная апсида", "Round|Round apse|Круглая апсида", "Chapels|Apse with a ring of chapels|Апсида с венцом капелл" };
    static readonly string[] Props = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Flat|Flat strips|Плоские лопатки", "Stepped|Buttresses|Контрфорсы", "Flying|Flying buttresses|Аркбутаны" };
    static readonly string[] Windows = { "Auto|As the kind has it|Как у вида", "Circles|Pointed, circles in the top|Стрельчатые с кругами", "Crossing|Pointed, crossing bars|Стрельчатые с пересечением", "Panels|Pointed, panels|Стрельчатые с панелями", "Net|Pointed, stone net|Стрельчатые с сеткой", "Lancet|Three lancets|Три ланцета", "Round|Round-headed|Полукруглые", "Pairs|Round-headed pairs|Парные полукруглые", "Slit|Narrow slits|Узкие щели" };
    static readonly string[] Colours = { "Plain|Plain glass|Простое стекло", "Stained|Stained glass|Витражи" };
    static readonly string[] Tiles = { "Plain|One colour|Одноцветная", "Rows|Stripes|Полосы", "Diamonds|Diamonds of glazed tiles|Ромбы из глазури", "Zigzag|Zigzag of glazed tiles|Зигзаг из глазури" };
    static readonly string[] Gables = { "Auto|As the kind has it|Как у вида", "Straight|Straight, coped|Прямые", "Stepped|Stepped|Ступенчатые", "Curved|Curved|Фигурные", "Volutes|With volutes|С волютами" };
    static readonly string[] Signs = { "Cross|Cross|Крест", "Cock|Weathercock|Петушок", "Star|Star|Звезда", "Ball|Ball|Шар", "None|Nothing|Ничего" };
    static readonly string[] YesNo = { "Auto|As the kind has it|Как у вида", "Yes|Yes|Да", "No|No|Нет" };
    static readonly string[] Courses = { "Auto|As the kind has it|Как у вида", "One|One stone|Один камень", "Stripes|Stripes of two stones|Полосы из двух камней", "Mixed|Two stones mixed|Два камня вперемешку" };
    static readonly string[] Doors = { "Closed|Carved leaves|Резные створки", "Open|Open doorway|Открытый проём" };
    static readonly string[] Insides = { "Vaults|Columns, vaults, floor|Столбы, своды, пол", "Hall|Columns and floor, open to the roof|Столбы и пол, видна крыша", "Empty|Only walls and roof|Только стены и крыша" };
    const string Stones = "Auto Claystone Sandstone SandBricks Limestone LimeBricks Chalk ChalkBricks Granite GraniteBricks GraniteCobble GraniteAged Andesite AndesiteBricks AndesiteCobble Basalt BasaltBricks Shale ShaleBricks Slate Conglomerate Phyllite Bauxite Travertine WhiteMarble GreenMarble RedMarble RedBrick OrangeBrick TanBrick BrownBrick CreamBrick BlackBrick Clinker Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubGreen DaubAsh Oak Larch Pine Walnut Aged";
    const string Covers = "Auto TileGray TileRed TileOrange TileBrown TileBlack TileCream TileTan TileCopper Slate Lead OldCopper Copper GreenMarble Gold BlueGlass Aged Oak Larch Chalk Limestone";
    const string Glasses = "Glass Quartz GreenGlass BlueGlass VioletGlass RedGlass YellowGlass SmokyGlass VintageGlass";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Menu("scale", "Scale", "Масштаб", Scales, 2), Slider("bays", "Bays of the nave (0: as the kind)", "Пролётов в нефе (0 — как у вида)", 0, 0, 10), Slider("width", "Width of the nave, blocks (0: as the kind)", "Ширина нефа, блоков (0 — как у вида)", 0, 0, 16), Slider("high", "Height, %", "Высота, %", 100, 60, 150),
        Menu("front", "Towers at the front", "Башни на фасаде", Fronts), Menu("top", "Tops of the towers", "Верх башен", Tops), Menu("middle", "Over the crossing", "Над средокрестием", Middles), Slider("spire", "Height of spires and domes, %", "Высота шпилей и куполов, %", 100, 40, 180), Menu("arms", "Transept", "Трансепт", Arms), Menu("end", "Far end", "Алтарная часть", Ends), Menu("props", "Buttresses", "Контрфорсы", Props), Menu("gable", "Gables", "Щипцы", Gables), Menu("windows", "Windows", "Окна", Windows), Menu("colours", "Glass picture", "Рисунок стёкол", Colours),
        Menu("bands", "Courses of the walls", "Кладка стен", Courses), Menu("tiles", "Pattern of the roof", "Узор крыши", Tiles), Menu("clock", "Clock on the tower", "Часы на башне", YesNo), Menu("sign", "Signs on the tops", "Знаки наверху", Signs), Menu("door", "Doors", "Двери", Doors), Menu("inside", "Inside", "Внутри", Insides),
        Menu("wall", "Walls", "Стены", Some(Stones)), Menu("trim", "Trim: windows, gables", "Отделка: окна, щипцы", Some(Stones)), Menu("dark", "Bands and caps", "Пояса и накрывки", Some(Stones)), Menu("foot", "Foot of the walls", "Цоколь", Some(Stones)), Menu("roof", "Roof", "Крыша", Some(Covers)), Menu("cover", "Spires and domes", "Шпили и купола", Some(Covers)), Menu("glass", "Glass", "Стекло", Some(Glasses)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new Church(a, a.On("mirror") ? pen.Mirror() : pen).Build();
        pen.S.BlockAligned = a["scale"] == 0; GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }

    // ---- the church: x across, 0 in the middle; z from the front (0) to the altar; y from the ground ----
    sealed class Church
    {
        readonly Args a; Pen g; readonly int Q, U, H, kind, look, sign; byte S, T, D, F, R, R2, K, K2, G, M, W, W2, P, B0;
        int X0, X1, Xt, t, n, bl, ha, hn, fl, yp, zb, zn, zt0, zt1, zc, za, cb, end, tw, towers, topKind, middle, arms, apse, props, win, inside, bw, f0, f1, over, ya; bool hall, aisles, stripes, stained; double pitch, apseR;
        Func<int, int> rows; Plan low, foot, high; readonly List<(int x0, int z0, int x1, int z1, int dir)> posts = new List<(int, int, int, int, int)>();
        int V(int f, int h, int q, int m) => g.V(f, h, q, m);
        int B(double b) => (int)Round(b * U);
        public Church(Args a, Pen p) { this.a = a; g = p; Q = p.Q; U = p.U; H = U / 2; kind = look = a["kind"]; sign = a["sign"]; }

        // width of the nave, of an aisle, bay, bays, height of the aisles and of the nave, slope %, transept, bays of the choir, tower, towers, top, crossing, end, buttresses, windows
        static readonly string[] Usual = {
            "10 5 5 4 8 15 170 3 1 7 3 1 1 2 3 1", "10 5 5 5 8 19 170 2 2 7 3 2 2 4 4 1", "10 5 5 5 9 17 170 1 2 9 2 3 1 2 3 4", "9 5 5 5 14 14 170 1 0 8 2 4 1 2 3 2", "9 4 5 5 7 12 90 3 3 6 1 2 3 1 3 3", "10 5 6 4 8 14 60 2 1 5 2 5 5 3 2 6",
            "9 4 5 5 7 13 90 3 1 5 3 5 4 3 2 7", "7 0 4 3 7 7 170 1 0 4 1 1 2 2 3 1", "8 0 4 4 8 8 150 1 1 5 2 7 1 2 1 6", "12 0 6 3 13 13 100 2 1 6 3 9 5 3 2 6", "14 0 5 3 14 14 60 1 0 6 1 7 5 3 2 8", "8 3 4 4 5 10 170 1 0 5 1 8 2 3 1 8" };
        static readonly string[] Blocks0 = {   // walls, trim, bands, foot, roof, spires, second colour of the roof
            "Claystone Sandstone Basalt Granite TileGray TileGray TileTan", "Limestone Chalk LimeBricks LimeBricks TileGray Lead TileCream", "Andesite Limestone Basalt AndesiteBricks TileBlack Andesite TileRed", "RedBrick BlackBrick BlackBrick GraniteCobble TileRed TileCopper TileBlack", "Travertine Chalk Travertine LimeBricks TileTan TileTan TileBrown", "WhiteMarble Chalk Basalt AndesiteBricks TileOrange TileRed TileCream",
            "Sandstone SandBricks Claystone Granite TileGray TileGray TileBrown", "GraniteCobble Limestone Granite GraniteCobble TileBrown TileBrown TileRed", "Plaster Sandstone Sandstone GraniteCobble TileRed TileBlack TileOrange", "DaubYellow Plaster Plaster Limestone TileRed OldCopper TileBrown", "Chalk ChalkBricks ChalkBricks ChalkCobble TileGray Gold TileCream", "Walnut Oak Ebony GraniteCobble Aged Aged Oak" };
        int Or(string id, int usual) => a[id] > 0 ? a[id] : usual;
        void Sizes()
        {
            var k = Array.ConvertAll(Usual[kind].Split(' '), int.Parse); var b = Blocks0[kind].Split(' '); S = Pick(g, a, "wall", b[0]); T = Pick(g, a, "trim", b[1]); D = Pick(g, a, "dark", b[2]); F = Pick(g, a, "foot", b[3]); R = Pick(g, a, "roof", b[4]); K = Pick(g, a, "cover", b[5]); R2 = Mat(g, b[6]); if (R2 == R) R2 = Mat(g, b[6] == "TileCream" ? "TileBrown" : "TileCream");
            G = Mat(g, a.Text("glass")); M = Mat(g, "Lead"); W = Mat(g, "Oak"); W2 = Mat(g, "Walnut"); P = Mat(g, "GraniteBricks"); K2 = K; B0 = M; stained = a["colours"] == 1; stripes = Or("bands", kind == 5 ? 2 : 1) == 2;
            int nw = a["width"] > 0 ? Max(5, a["width"]) : k[0]; double wide = nw / (double)k[0], hi = a["high"] / 100.0 * (0.4 + 0.6 * wide); int aw = k[1] == 0 ? 0 : Max(3, (int)Round(k[1] * wide)); if ((nw & 1) == 1) g = g.At(H, 0, 0); aisles = aw > 0; hall = kind == 3;
            X0 = nw * U / 2; X1 = X0 + aw * U; bl = k[2] * U; n = Max(1, a["bays"] > 0 ? a["bays"] : k[3]); ha = B(Max(5, Round(k[4] * hi))); hn = B(Max(5, Round(k[5] * hi))); if (hall || !aisles) ha = hn; else hn = Max(hn, ha + B(3) + (int)(aw * U * 0.6)); pitch = k[6] / 100.0; arms = Or("arms", k[7]); cb = k[8];
            tw = Min(k[9], Max(4, (int)Round(k[9] * wide))) * U; towers = Or("front", k[10]); topKind = Or("top", k[11]); middle = Or("middle", k[12]); apse = Or("end", k[13]); props = Or("props", k[14]); win = Or("windows", k[15]); inside = a["inside"];
            if (props == 4 && (!aisles || hall)) props = 3; if (apse == 4 && (!aisles || hall)) apse = 2; if (towers == 2 && kind != 5) { tw = Min(tw, 2 * X0); if ((tw / U & 1) != (nw & 1)) tw -= U; }
            t = V(16, 8, 3, 2); fl = V(16, 8, 4, 2); yp = fl + V(10, 5, 2, 1); bw = V(20, 10, 5, 2); f0 = props < 2 ? 0 : props == 2 ? V(5, 3, 1, 1) : V(20, 10, 5, 2); f1 = props == 2 ? f0 : V(11, 6, 3, 1); over = V(4, 2, 1, 1); rows = Rows(pitch, V(4, 2, 1, 1));
            zb = towers == 3 ? tw - U : 0; zn = zb + n * bl; zt0 = zn; Xt = arms > 1 ? X1 + B(arms == 2 ? 1.5 : 4) : 0; zt1 = arms > 1 ? zn + 2 * X0 : zn; zc = zt1 + cb * bl; za = aisles ? cb > 0 ? zc : zn : 0; if (apse == 3) apseR = X0 * (aisles ? 0.84 : 0.8); else apseR = X0;
            end = apse == 1 ? zc : apse == 4 ? zc + X1 + B(2) : zc + (int)apseR; ya = ha - B(aisles && !hall ? 0.6 : 0);
        }
        /// <summary>A wall that looks to -x (s &lt; 0) or +x; along it x is the place z of the church.</summary>
        Pen Wall(int s, int X) => s < 0 ? g.At(-X, 0, 0, 1, true) : g.At(X, 0, 0, 3);
        void Post(int x0, int z0, int x1, int z1, int dir) { if (props < 2) return; posts.Add((x0, z0, x1, z1, dir)); foot.Rect(dir == 1 ? x0 - f0 : x0, dir == 0 ? z0 - f0 : z0, dir == 3 ? x1 + f0 : x1, dir == 2 ? z1 + f0 : z1); }
        /// <summary>The start of the buttress number i on the long walls.</summary>
        int At(int i) => i == 0 && towers != 3 ? 0 : i == n && arms < 2 && za <= zn && (apse == 1 || aisles) ? zn - bw : zb + i * bl - bw / 2;
        int AtC(int i) => i == cb && (apse == 1 || aisles && apse != 4) ? zc - bw : zt1 + i * bl - bw / 2;
        Plan New() { int m = B(4) + f0, x = Max(Max(X1, Xt), X0 + tw) + m; return new Plan(-x, -tw - m, x, end + m); }
        void Outline()
        {
            low = New(); high = New(); low.Rect(-X0, 0, X0, zc); high.Rect(-X0, 0, X0, zc); if (aisles) low.Rect(-X1, zb, X1, Max(za, zn)); if (arms > 1) { low.Rect(-Xt, zt0, Xt, zt1); high.Rect(-Xt, zt0, Xt, zt1); }
            if (apse == 2) { low.Round(0, zc, X0, 8); high.Round(0, zc, X0, 8); } if (apse == 3) low.Round(0, zc, apseR); if (apse == 4) { high.Round(0, zc, X0, 8); low.Round(0, zc, X1, 8); for (int i = 0; i < 5; i++) { double w = PI / 2 + i * PI / 4; low.Round(Sin(w) * (X1 - B(0.4)), zc - Cos(w) * (X1 - B(0.4)), B(2.2)); } }
            low.Rect(-9999, -9999, 9999, 0, true); high.Rect(-9999, -9999, 9999, 0, true);   // the choir of a very short church must not come out at the front
            if (towers == 3) { low.Rect(X0 - U, -U, X0 - U + tw, tw - U); low.Rect(-X0 + U - tw, -U, -X0 + U, tw - U); } if (towers == 2 && kind != 5) low.Rect(-tw / 2, -tw + U, tw / 2, U);
            foot = New(); for (int i = 0; i < 1; i++) { foot.Rect(-X0, 0, X0, zc); if (aisles) foot.Rect(-X1, zb, X1, Max(za, zn)); if (arms > 1) foot.Rect(-Xt, zt0, Xt, zt1); if (apse == 2) foot.Round(0, zc, X0, 8); if (apse == 3) foot.Round(0, zc, apseR); if (apse == 4) { foot.Round(0, zc, X1, 8); for (int j = 0; j < 5; j++) { double w = PI / 2 + j * PI / 4; foot.Round(Sin(w) * (X1 - B(0.4)), zc - Cos(w) * (X1 - B(0.4)), B(2.2)); } } foot.Rect(-9999, -9999, 9999, 0, true); if (towers == 3) { foot.Rect(X0 - U, -U, X0 - U + tw, tw - U); foot.Rect(-X0 + U - tw, -U, -X0 + U, tw - U); } if (towers == 2 && kind != 5) foot.Rect(-tw / 2, -tw + U, tw / 2, U); }
            if (towers != 1 && !(towers == 2 && kind == 5) && (kind < 5 && win < 6 || kind == 7 || props > 2)) { int c0 = Min(bw, tw / 5), b0 = V(20, 10, 4, 2); if (kind >= 5) b0 = V(8, 4, 2, 1); for (int s = -1; s < 2; s += 2) { int z0 = towers == 3 ? -U : U - tw, xa = towers == 3 ? X0 - U : -tw / 2, xb = xa + tw; foreach (var q in new[] { (xa, z0 - b0, xa + c0, z0), (xb - c0, z0 - b0, xb, z0), (xb, z0, xb + b0, z0 + c0), (xb, z0 + tw - c0, xb + b0, z0 + tw) }) foot.Rect(s < 0 ? -q.Item3 : q.Item1, q.Item2, s < 0 ? -q.Item1 : q.Item3, q.Item4); } }
            for (int s = -1; s < 2; s += 2)
            {
                void Side(int X, int z) => Post(s < 0 ? -X : X - 1, z, s < 0 ? -X + 1 : X, z + bw, s < 0 ? 1 : 3); int X = aisles ? X1 : X0;
                for (int i = towers == 3 ? 1 : 0; i <= n; i++) if (i < n || arms < 2) Side(X, At(i)); if (cb > 0) for (int i = arms > 1 ? 1 : 0; i <= cb; i++) if (i < cb || apse != 4) { if (i > 0 || arms > 1) Side(za > zt1 ? X1 : X0, AtC(i)); }
                if (arms > 1) { Side(Xt, zt0); Side(Xt, zt1 - bw); int x = s < 0 ? -Xt : Xt - bw; Post(x, zt0, x + bw, zt0 + 1, 0); Post(x, zt1 - 1, x + bw, zt1, 2); }
                if (towers != 3 && kind != 5) { int x = s < 0 ? -X : X - bw; Post(x, 0, x + bw, 1, 0); if (aisles && !(towers == 2 && tw > 2 * X0 - U)) { x = s < 0 ? -X0 : X0 - bw; if (towers != 2 || tw / 2 < X0 - bw) Post(x, 0, x + bw, 1, 0); } }
                if (apse == 1) { int x = s < 0 ? -X0 : X0 - bw; Post(x, zc - 1, x + bw, zc, 2); }
            }
        }
        /// <summary>A pointed vault: 0 at the wall, 1 in the middle.</summary>
        static double Bow(double k) => k >= 1 ? 0 : Sqrt(4 - Sq(1 + k)) / 1.7320508;
        void Vault(int x0, int x1, int z0, int z1, int y, int rise, Plan within = null)
        {
            int th = V(3, 2, 1, 1); double hx = (x1 - x0) / 2.0, hz = (z1 - z0) / 2.0; bool round = win > 5;
            for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++)
                {
                    if (within != null && !within.In(x, z)) continue; double kx = Abs(x + 0.5 - x0 - hx) / hx, kz = Abs(z + 0.5 - z0 - hz) / hz, p = round ? Sqrt(Max(0, 1 - kx * kx)) : Bow(kx), q = round ? Sqrt(Max(0, 1 - kz * kz)) : Bow(kz); int h = y + (int)(rise * Max(p, q)); g.Box(x, h, z, x + 1, h + th, z + 1, S);
                    if (Q < 3 && (Abs(kx - kz) * Min(hx, hz) < V(2, 1, 1, 0) || kz * hz > hz - V(2, 1, 1, 0))) { int f = y + (int)(rise * (kz * hz > hz - V(2, 1, 1, 0) ? p : Max(p, q))); g.Box(x, f - V(3, 2, 1, 1), z, x + 1, h, z + 1, T); }
                }
        }
        void Ground()
        {
            foot.Fill(g, 0, yp, -(t - 1), V(4, 2, 1, 0), F); foot.Band(g, yp - V(3, 2, 1, 1), F, V(3, 1, 0, 0)); foot.Band(g, yp, D, V(4, 2, 1, 1), V(3, 1, 0, 0), V(2, 0, 0, 0)); low.Fill(g, inside == 2 ? fl - V(4, 2, 1, 1) : fl - V(4, 2, 1, 1), fl, -9999, -t, P); low.Fill(g, yp, ha, -(t - 1), 0, S); if (!hall && aisles) high.Fill(g, ya, hn, -(t - 1), 0, S);
            if (apse == 3 && (hall || !aisles)) { g.Box(-X0 - 2, hap, zc, X0 + 2, ha + 1, end + 2, 0); g.Box(-X0, hap, zc - t, X0, hn, zc, S); } if (inside == 2) return;
            // columns and arches between nave and aisles
            if (!aisles) { if (inside == 0) { int ys0 = hn - B(0.3) - (int)(X0 * 0.75); for (int i = 0; i < n; i++) Vault(-X0 + t, X0 - t, i == 0 ? Max(t, zb) : zb + i * bl, zb + (i + 1) * bl, ys0, (int)(X0 * 0.7)); if (cb > 0) for (int i = 0; i < cb; i++) Vault(-X0 + t, X0 - t, zt1 + i * bl, zt1 + (i + 1) * bl, ys0, (int)(X0 * 0.7)); } return; }
            int top = hall ? hn - B(0.5) - (int)(X0 * 0.7) : ya; double pr = V(9, 5, 2, 1); int spring = hall ? top : ya - B(0.4) - (int)((bl - 2 * pr) / 2 * (win > 5 ? 1 : 1.0) * (win > 5 ? 1 : 1.2)); spring = Max(spring, fl + B(2)); int run = arms > 1 ? n + cb : n + cb;
            for (int s = -1; s < 2; s += 2)
            {
                if (zb > 0) g.Box(s < 0 ? -X0 : X0 - t, fl, t, s < 0 ? -X0 + t : X0, ya, zb, S);
                for (int i = 0; i <= run; i++)
                {
                    bool choir = i > n; if (choir && za <= zt1) break; int z = choir ? zt1 + (i - n) * bl : zb + i * bl; double cx = s * (X0 - t / 2.0), cz = z; if (z > 0) { Drum(g, cx, cz, fl, hall ? top : spring, pr, 0, Q == 0 ? 8 : 0, T); if (Q < 3) { Drum(g, cx, cz, fl, fl + V(6, 3, 1, 0), pr + V(3, 2, 1, 0), 0, 8, T); Drum(g, cx, cz, (hall ? top : spring) - V(5, 3, 1, 0), hall ? top : spring, pr + V(3, 2, 1, 0), 0, 8, T); } }
                    if (i == n && arms > 1 || i == run) { if (i == n && arms > 1 && cb > 0 && za > zt1) { Drum(g, cx, zt1, fl, ya, pr + V(3, 2, 1, 0), 0, 8, T); Arch(s, zt1, spring); } continue; } Arch(s, z, spring);
                }
                if (inside == 0) for (int i = 0; i < run; i++) { bool choir = i >= n; if (choir && za <= zt1) break; int z = choir ? zt1 + (i - n) * bl : zb + i * bl; Vault(s < 0 ? -X1 + t : X0 - (hall ? t / 2 : 0), s < 0 ? -X0 + (hall ? t / 2 : 0) : X1 - t, i == 0 && zb == 0 ? t : z, i == run - 1 && za == zn && arms < 2 ? z + bl - t : z + bl, hall ? top : ha - B(0.3) - (int)((X1 - X0) * 0.42), hall ? (int)(X0 * 0.62) : (int)((X1 - X0) * 0.36)); }
            }
            if (inside != 0) return; int ys = hn - B(0.4) - (int)(X0 * 0.72), up = (int)(X0 * 0.68); for (int i = 0; i < n; i++) Vault(-X0 + t, X0 - t, i == 0 ? Max(t, zb) : zb + i * bl, i == n - 1 && arms < 2 && cb == 0 && (apse == 1 || apse == 3 || hall) ? zn - t : zb + (i + 1) * bl, ys, up); if (zb > 0) Vault(-X0 + t, X0 - t, t, zb, ys, up); for (int i = 0; i < cb; i++) Vault(-X0 + t, X0 - t, zt1 + i * bl, i == cb - 1 && (apse == 1 || apse == 3) ? zc - t : zt1 + (i + 1) * bl, ys, up);
            if (arms > 1) { for (int s = -1; s < 2; s += 2) Vault(s < 0 ? -Xt + t : X0, s < 0 ? -X0 : Xt - t, zt0 + t, zt1 - t, ys, up); if (middle < 3) Vault(-X0, X0, zt0, zt1, ys, up); } if (apse == 2 || apse == 4) Apse0(ys, up);
        }
        void Apse0(int y, int rise) { for (int x = -X0; x < X0; x++) for (int z = zc; z < zc + X0; z++) { double d = Off(x + 0.5, z + 0.5 - zc, 8) / (X0 - t); if (d >= 1) continue; int h = y + (int)(rise * Bow(d)); g.Box(x, h, z, x + 1, h + V(3, 2, 1, 1), z + 1, S); double an = Atan2(x + 0.5, z + 0.5 - zc), w = PI / 4, b = an / w - 0.5; if (Q < 3 && Abs(b - Round(b)) * w * Sqrt(Sq(x + 0.5) + Sq(z + 0.5 - zc)) < V(2, 1, 1, 0)) g.Box(x, h - V(3, 2, 1, 1), z, x + 1, h, z + 1, T); } }
        void Arch(int s, int z, int spring)
        {
            var w = Wall(s, X0); if (hall) { int top = hn - B(0.5) - (int)(X0 * 0.7); for (int x = 0; x < bl; x++) { double d = Abs(x + 0.5 - bl / 2.0); int o = top + Rise(win > 5 ? 2 : 3, bl / 2.0 - V(7, 4, 2, 1), d); int lid = Min(hn, top + (int)(X0 * 0.62)); if (o < lid) w.Box(z + x, o, V(4, 2, 1, 0), z + x + 1, lid, t - V(4, 2, 1, 0), S); } return; }
            double r = (bl - 2 * V(9, 5, 2, 1)) / 2.0; for (int x = 0; x < bl; x++) { double d = Abs(x + 0.5 - bl / 2.0); int o = spring + (int)(Rise(win > 5 ? 2 : 3, r, d) * (win > 5 ? 1 : 0.7)); w.Box(z + x, o, 0, z + x + 1, ya, t, S); if (Q < 2 && d < r + 2) w.Box(z + x, o, -1, z + x + 1, o + V(4, 2, 0, 0), 0, T); }
        }
        // ---- windows ----
        void Openings()
        {
            sillLow = yp + B(aisles && !hall ? 1.2 : 1.6); topLow = ha - B(1.1); int X = aisles ? X1 : X0; double wide = Min(2.1, bl / (double)U * 0.44); foot.Band(g, sillLow - V(9, 5, 2, 1), D, V(1, 1, 1, 0), V(3, 2, 0, 0), V(2, 0, 0, 0));
            for (int s = -1; s < 2; s += 2)
            {
                var w = Wall(s, X); for (int i = 0; i < n; i++) { int p = At(i) + bw, q = i + 1 == n && (arms > 1 || za > zn) ? zt0 - (arms > 1 ? 0 : bw / 2) : At(i + 1); Lay(w, p + q, sillLow, q - p, wide, topLow - sillLow, 2, t); }
                bool on = za > zt1; var c = Wall(s, on ? X1 : X0); for (int i = 0; i < cb; i++) { int p = i == 0 && arms > 1 ? zt1 : AtC(i) + bw, q = i + 1 == cb && apse == 4 ? zc - bw / 2 : AtC(i + 1); if (q - p > V(20, 10, 5, 2)) Lay(c, p + q, sillLow, q - p, Min(wide, (q - p) / (double)U * 0.6), (on ? topLow : hn - B(1.3)) - sillLow, 2, t); }
                if (aisles && !hall) { var h = Wall(s, X0); int y = ha + lean + B(0.3), top = hn - B(0.9); if (top - y > B(1.2)) { if (zb > 0) for (int i = -1; i < 0; i++) { } for (int i = 0; i < n; i++) Lay(h, 2 * (zb + i * bl) + bl, y, bl, wide, top - y, 2, t); if (on) for (int i = 0; i < cb; i++) Lay(h, 2 * (zt1 + i * bl) + bl, y, bl, wide, top - y, 2, t); } }
                if (arms > 1)
                {
                    var e = Wall(s, Xt); int mid2 = zt0 + zt1, y = sillLow + B(0.5), free = 2 * X0 - 2 * bw; if (win < 5 || win == 5) { if (kind == 0 || kind == 1) { double r = free * 0.27; int ry = hn - B(0.8) - (int)(2 * r); Rosette(e, mid2, ry, r); Lay(e, mid2 - free / 2, y, free / 2, 1.9, ry - B(1) - y, 2, t); Lay(e, mid2 + free / 2, y, free / 2, 1.9, ry - B(1) - y, 2, t); } else Lay(e, mid2, y, free, free / (double)U * 0.5, hn - B(1) - y, 4, t); }
                    else { for (int i = -1; i < 2; i++) Lay(e, mid2 + i * (free / 3) * 2, y, free, 1.4, (int)((hn - y) * (i == 0 ? 0.52 : 0.44)), 1, t); double r = Max(V(10, 5, 2.5, 1.5), free * 0.13); Rosette(e, mid2, hn - B(0.7) - (int)(2 * r), r); }
                    if (arms == 3) for (int f = 0; f < 2; f++) { int a0 = X1, a1 = Xt - bw; var v = f == 0 ? g.At(0, 0, zt0) : g.At(0, 0, zt1, 2); if (a1 - a0 > V(24, 12, 6, 3) && (f == 0 || za <= zt1 || a1 > X1)) { int c2 = (f == 0 ? s : -s) * (a0 + a1), y2 = ha + lean + B(0.3); double wd = Min(1.8, (a1 - a0) / (double)U * 0.6); if (hall || !aisles || hn - B(0.9) - y2 < B(1.2)) Lay(v, c2, sillLow, a1 - a0, wd, hn - B(1.2) - sillLow, 2, t, false); else { Lay(v, c2, sillLow, a1 - a0, wd, topLow - sillLow, 2, t); Lay(v, c2, y2, a1 - a0, wd, hn - B(0.9) - y2, 2, t); } } }
                }
            }
            // the far end
            if (apse == 2 || apse == 4) { bool up = apse == 4; int y = up ? ha + lean + B(0.3) : sillLow, top = hn - B(0.9); double face = 2 * X0 * Tan(PI / 8) / U; if (top - y > B(1)) for (int i = -1; i < 2; i++) { var o = Make(0, Min(2.6, face * 0.52), top - y, 2); PutRound(g, 0, zc, X0, 8, PI + i * PI / 4, y, o, t); } }
            if (apse == 4) for (int i = 0; i < 5; i++) { double w = PI / 2 + i * PI / 4, x = Sin(w) * (X1 - B(0.4)), z = zc - Cos(w) * (X1 - B(0.4)); for (int j = -1; j < 2; j++) { if (Abs(i - 2 + j) > 2) continue; var o = Make(0, 1.0, topLow - sillLow - B(0.4), 1, false); PutRound(g, x, z, B(2.2), 0, w + j * 0.95, sillLow, o, t); } }
            if (apse == 3) { int m = Max(1, (int)(apseR * 2.6 / B(3.2))) | 1; for (int i = 0; i < m; i++) { var o = Make(0, 1.3, Max(V(20, 10, 5, 2), Min((int)((topLow - sillLow) * 0.72), hap - B(1.3) - sillLow - B(0.6))), 1); PutRound(g, 0, zc, apseR, 0, PI + (i - m / 2) * 2.5 / Max(2, m), sillLow + B(0.6), o, t); } }
            if (apse == 1) { var e = g.At(0, 0, zc, 2); int free = 2 * X0 - 2 * bw; Lay(e, 0, sillLow + B(0.5), free, free / (double)U * (win == 8 ? 0.2 : 0.62), hn - B(0.8) - sillLow - B(0.5), 6, t); if (aisles) for (int s = -1; s < 2; s += 2) { int p = X0, q = X1 - bw; Lay(e, s * (p + q), sillLow, q - p, Min(1.8, (q - p) / (double)U * 0.6), topLow - sillLow, 2, t); } }
        }

        // ---- buttresses ----
        void Buttresses()
        {
            int cap = V(3, 2, 1, 1), o = V(1, 1, 0, 0); foreach (var p in posts)
            {
                var w = Face(g, p.x0, p.z0, p.x1, p.z1, p.dir); int n = p.dir % 2 == 0 ? p.x1 - p.x0 : p.z1 - p.z0; int plane = p.dir % 2 == 0 ? 0 : Max(Abs(p.x0), Abs(p.x1)); bool tall = !aisles || hall || (p.dir % 2 == 1 ? arms > 1 && plane == Xt || plane != X1 : arms > 1 && p.z0 >= zt0 - 1 && p.z0 <= zt1 || Abs(p.x0 + p.x1) / 2 < X0); int h = tall ? hn : ha;
                if (props == 2) { w.Box(0, 0, -f0, n, h - V(8, 4, 2, 1), 0, S); continue; }
                int y1 = yp + (int)((h - yp) * 0.52), y2 = h - B(0.9); bool fly = props == 4 && (p.dir & 1) == 1 && plane == X1 && aisles; if (fly) { Flyer(w, n, h); continue; } Buttress(w, 0, n, 0, S, D, Q > 1 ? 1 : 2, o, cap, (y1, f0), (y2, f1));
                if (Q < 2 && kind < 5) for (int i = 0; i < 2; i++) { int f = i == 0 ? f0 : f1, a0 = i == 0 ? yp + B(0.6) : y1 + V(24, 12, 0, 0), a1 = i == 0 ? y1 - V(8, 4, 0, 0) : y2 - V(8, 4, 0, 0); if (kind == 1 || kind == 0) Niche(w.At(0, 0, -f), n, a0, n / (double)U * 0.42, a1 - a0, S, V(2, 1, 1, 1), false); }
            }
            foreach (var p in Corners()) Radial(p.x, p.z, p.an, p.r, p.y);
        }
        /// <summary>The corners of the many-sided apse.</summary>
        IEnumerable<(double x, double z, double an, double r, int y)> Corners()
        {
            if (props < 2) yield break; double c = Cos(PI / 8); if (apse == 2) for (int i = 0; i < 4; i++) yield return (0, zc, PI + (i - 1.5) * PI / 4, X0 / c, hn); if (apse == 4) for (int i = 0; i < 4; i++) yield return (0, zc, PI + (i - 1.5) * PI / 4, X1 / c, ha);
        }
        /// <summary>A buttress standing out from the corner of an apse at any angle.</summary>
        void Radial(double cx, double cz, double an, double r, int y)
        {
            int y1 = yp + (int)((y - yp) * 0.52), y2 = y - B(0.9), steep = Q > 1 ? 1 : 2, over1 = V(1, 1, 0, 0), slab = V(3, 2, 1, 1); double sn = Sin(an), cs = -Cos(an), half = bw / 2.0; int far = (int)r + f0 + 4; bool fly = props == 4 && apse == 4; if (fly) y2 = ha + lean + B(1.2);
            for (int x = (int)cx - far; x <= cx + far; x++) for (int z = (int)cz - far; z <= cz + far; z++)
                {
                    double dx = x + 0.5 - cx, dz = z + 0.5 - cz, v = dx * sn + dz * cs - r, u = Abs(dx * cs - dz * sn); if (v < -t || v > f0 + 2 || u > half + 1.5) continue;
                    for (int st = 0; st < 2; st++)
                    {
                        int f = st == 0 ? f0 : f1, next = st == 0 ? f1 : 0, top = st == 0 ? y1 : y2, from = st == 0 ? 0 : y1; if (props == 2) { f = f0; next = f0; } if (u <= half && v <= f) g.Box(x, from, z, x + 1, top, z + 1, S); if (props == 2) continue; if (u > half + over1 || v > f + over1) continue; double back = f - Max(0, v - (v > f ? over1 : 0)); if (back < 0) back = 0; if (v < next - 0.5 && st == 0) continue; int h = top + (int)(Min(back, f - next) * steep) + (Q > 1 ? 1 : 2);
                        g.Box(x, u > half || v > f ? h - 1 : top, z, x + 1, h, z + 1, S); g.Box(x, h - 1, z, x + 1, h + slab - 1, z + 1, D);
                    }
                    if (st0 && u <= half + 1 && v < f0 + 1 && v > 0) g.Box(x, 0, z, x + 1, yp - (u > half || v > f0 ? V(3, 2, 1, 1) : 0), z + 1, F);
                }
            if (fly) { int top = y2; double px = cx + sn * (r + f1 * 0.4), pz = cz + cs * (r + f1 * 0.4); Pinnacle(g, 2 * (int)Round(px), 2 * (int)Round(pz), top, V(8, 4, 2, 1), V(24, 12, 5, 2), V(34, 17, 8, 4), S, T); Bow1(cx, cz, an, X0 / Cos(PI / 8) - t, r + f1 * 0.3, top); }
        }
        const bool st0 = true;
        /// <summary>An arch of a flying buttress round the choir, along the ray at the angle an.</summary>
        void Bow1(double cx, double cz, double an, double r0, double r1, int y)
        {
            double sn = Sin(an), cs = -Cos(an), half = V(5, 2.6, 1, 0.6); int far = (int)r1 + 3, thick = V(8, 4, 2, 1), up = Min(hn - B(1.2) - y, (int)((r1 - r0) * 0.9));
            for (int x = (int)cx - far; x <= cx + far; x++) for (int z = (int)cz - far; z <= cz + far; z++) { double dx = x + 0.5 - cx, dz = z + 0.5 - cz, v = dx * sn + dz * cs, u = Abs(dx * cs - dz * sn); if (u > half || v < r0 || v > r1) continue; double k = (r1 - v) / (r1 - r0); int top = y + (int)(up * k) + thick, low = y + (int)(up * k) - (int)((1 - Sqrt(Max(0, 1 - Sq(k - 0.0)))) * 0) - (int)(B(1.6) * Sq(Max(0, k - 0.45) / 0.55)) - (int)(B(1.2) * Sq(Max(0, 0.3 - k) / 0.3)); g.Box(x, low, z, x + 1, top, z + 1, S); g.Box(x, top, z, x + 1, top + 1, z + 1, D); }
        }
        /// <summary>The pier outside the aisle with its pinnacle and the arch over the aisle roof to the wall of the nave.</summary>
        void Flyer(Pen w, int n, int h)
        {
            int top = ha + lean + B(1), y1 = yp + (int)((h - yp) * 0.52), aw = X1 - X0; Buttress(w, 0, n, 0, S, D, Q > 1 ? 1 : 2, V(1, 1, 0, 0), V(3, 2, 1, 1), (y1, f0), (h, f0 - V(5, 3, 1, 0)), (top - B(0.6), f1)); w.Box(0, h - B(1), -V(5, 2, 1, 0), n, top, t, S); w.Box(-V(1, 1, 0, 0), top - V(2, 1, 1, 0), -V(6, 3, 1, 0), n + V(1, 1, 0, 0), top, t + V(1, 1, 0, 0), D);
            Pinnacle(w, n, t - V(5, 2, 1, 0), top, V(8, 4, 2, 1), V(22, 11, 5, 2), V(34, 17, 8, 4), S, T); int k0 = n / 2 - V(5, 2, 1, 1), k1 = n - k0, thick = V(8, 4, 2, 1), up = Min(hn - B(1.2) - top, (int)(aw * 0.75)); if (up < 2) return;
            for (int two = 0; two < (Q < 2 && hn - ha > B(7) ? 2 : 1); two++) for (int z = t; z < aw + 1; z++) { double k = (z - t) / (double)(aw - t); int hi = top - B(0.2) + (int)(up * k) - two * B(2.6), low = hi - thick - (int)(B(1.5) * Sq(Max(0, k - 0.5) / 0.5)) - (int)(B(1.1) * Sq(Max(0, 0.32 - k) / 0.32)); w.Box(k0, low, z, k1, hi, z + 1, S); w.Box(k0 - V(1, 0, 0, 0), hi, z, k1 + V(1, 0, 0, 0), hi + 1, z + 1, two == 0 ? D : S); }
        }
        // ---- roofs and gables ----
        /// <summary>How far in from the eaves a place of the great roof lies, -1 outside.</summary>
        int Depth(int x, int z)
        {
            int ax = x < 0 ? -x - 1 : x, d = -1, wide = hall ? X1 : X0; if (z >= zr0 && z < zr1) d = wide + over - 1 - ax;
            if (z >= zr1 && (apse == 2 || apse == 4) && z >= zc - 1) d = Max(d, (int)Floor(X0 + over - Off(x + 0.5, Max(0, z + 0.5 - zc), 8))); if (hall && cb > 0 && z >= zn && z < zc) d = Max(d, X0 + over - 1 - ax);
            if (arms > 1 && ax < Xt - t) d = Max(d, Min(z - (zt0 - over), zt1 + over - 1 - z)); return d;
        }
        int DepthLow(int x, int z)
        {
            int ax = x < 0 ? -x - 1 : x, d = -1; if (arms > 1 && ax < Xt && z >= zt0 && z < zt1) return -1; if (z < zc ? ax < X0 : apse == 4 ? Off(x + 0.5, z + 0.5 - zc, 8) < X0 : true) return -1;
            if (z >= zl0 && z < Max(za, zn) - (apse == 4 && za == zc ? 0 : t)) d = X1 + over - 1 - ax; if (apse == 4 && z >= zc) { d = (int)Floor(X1 + over - Off(x + 0.5, z + 0.5 - zc, 8)); for (int i = 0; i < 5; i++) { double w = PI / 2 + i * PI / 4; d = Max(d, (int)Floor((B(2.2) + over - Sqrt(Sq(x + 0.5 - Sin(w) * (X1 - B(0.4))) + Sq(z + 0.5 - zc + Cos(w) * (X1 - B(0.4))))) * 1.3)); } } return d;
        }
        int zl0;
        void Roofs()
        {
            int th = V(5, 3, 2, 1); a0t = a["tiles"]; zr0 = t; zr1 = hall && cb == 0 || apse == 3 || apse == 1 ? (hall ? zn : zc) - t : zc; if (hall && cb > 0) zr1 = zn - t; zl0 = zb > 0 ? zb : t; ridge = hn + rows((hall ? X1 : X0) + over - 1);
            int m = X1 + over + B(3); if (aisles && !hall) RoofBy(g, -m, 0, m, end + over + 2, ha, DepthLow, flat, th, R, (x, z, e) => Tile(Abs(x + 0.5) > X0 && z < zc ? z : x, e));
            int k = Max(X1, Xt) + over; RoofBy(g, -k, 0, k, end + over + 2, hn, Depth, rows, th, R, (x, z, e) => { int ax = x < 0 ? -x - 1 : x; return Tile(arms > 1 && z >= zt0 - over && z < zt1 + over && Min(z - (zt0 - over), zt1 + over - 1 - z) > (hall ? X1 : X0) + over - 1 - ax ? x : z >= zc ? x : z, e); });
            // ridges
            if (Q < 3) { int r = V(2, 1, 1, 1); byte c = kind == 5 ? R : K; g.Box(-r, ridge - 1, zr0, r, ridge + V(2, 1, 0, 0), zr1, c); if (Q < 2 && kind < 3) for (int z = zr0; z < zr1; z += V(8, 4, 0, 0)) g.Box(-1, ridge + V(2, 1, 0, 0), z, 1, ridge + V(5, 2, 0, 0), z + V(3, 1, 0, 0), c); if (arms > 1 && !hall) g.Box(-Xt + t, ridge - 1, (zt0 + zt1) / 2 - r, Xt - t, ridge + V(2, 1, 0, 0), (zt0 + zt1) / 2 + r, c); }
            // gable walls: front, far end, arms, halves over the aisles
            int gk = Or("gable", kind == 3 ? 2 : kind == 9 ? 4 : 1) - 1, w = hall ? X1 : X0; Gabled(g.At(-w, 0, 0), 2 * w, gk, true, towers == 2 && kind != 5 ? tw : 0);
            if (apse == 3 || apse == 1) { int ze = hall ? zn : zc; if (hall && cb > 0) { Gabled(g.At(X1, 0, zn, 2), 2 * X1, gk, false, 2 * X0, rows(X0)); Gabled(g.At(X0, 0, zc, 2), 2 * X0, gk, false); } else Gabled(g.At(w, 0, ze, 2), 2 * w, gk, false); } else if (hall) Gabled(g.At(X1, 0, zn, 2), 2 * X1, gk, false, 2 * X0, rows(X0));
            if (arms > 1) for (int s = -1; s < 2; s += 2) Gabled(Wall(s, Xt).At(zt0, 0, 0), 2 * X0, gk, false);
            if (aisles && !hall) for (int s = -1; s < 2; s += 2) for (int f = 0; f < 2; f++)
                    {
                        if (f == 0 ? zb > 0 : apse == 4 && za == zc || za <= zn && arms > 1) continue; int z = f == 0 ? 0 : Max(za, zn) - t, up = V(5, 3, 1, 1), cw = V(4, 2, 1, 1); for (int x = X0; x < X1; x++) { int e = X1 + over - 1 - x, top = ha + flat(e) + up; int a1 = s < 0 ? -x - 1 : x; g.Box(a1, ha - 1, z, a1 + 1, top - cw, z + t, S); int o = V(2, 1, 0, 0); g.Box(a1, top - cw - (flat(e) - flat(Max(0, e - 1))), z - o, a1 + 1, top, z + t + o, D); }
                        int c0 = s < 0 ? -X1 - V(2, 1, 0, 0) : X1 - V(8, 4, 1, 1); g.Box(c0, ha - V(6, 3, 1, 0), z - V(2, 1, 0, 0), c0 + V(10, 5, 1, 1), ha + flat(0) + up + V(2, 1, 0, 0), z + t + V(2, 1, 0, 0), T);
                    }
        }
        // ---- cornices ----
        void Eaves()
        {
            void One(Plan p, int y)
            {
                if (kind == 9) { p.Band(g, y - V(20, 10, 4, 2), T, Q == 0 ? new[] { 1, 1, 2, 2 } : Q == 1 ? new[] { 1, 1 } : Q == 2 ? new[] { 1 } : new int[0]); if (Q < 2) p.Frieze(g, y - V(11, 6, 0, 0), 1, V(3, 2, 0, 0), T, Q == 0 ? new[] { "####....", "####....", "####...." } : new[] { "##..", "##.." }); p.Band(g, y - V(8, 4, 2, 1), T, Q == 0 ? new[] { 4, 5, 6, 6, 7, 8, 8, 8 } : Q == 1 ? new[] { 2, 3, 4, 4 } : Q == 2 ? new[] { 1, 2 } : new[] { 1 }); return; }
                bool round = win > 5; if (Q == 0) p.Frieze(g, y - 11, 1, 2, T, round ? Round0 : Pointed0); else if (Q == 1) p.Frieze(g, y - 6, 1, 1, T, round ? Round1 : Pointed1); else if (Q == 2) p.Frieze(g, y - 2, 1, 1, T, "#.");
                p.Band(g, y - V(4, 2, 1, 1), T, Q == 0 ? new[] { 3, 3, 4, 4 } : Q == 1 ? new[] { 2, 2 } : new[] { 1 }); if (Q < 2 && !round) p.Band(g, y - V(16, 8, 0, 0), D, Q == 0 ? new[] { 1, 2, 1 } : new[] { 1 });
            }
            if (aisles && !hall) { var side = New(); side.Rect(-X1, zb, X1, Max(za, zn)); if (apse == 4) { side.Round(0, zc, X1, 8); for (int i = 0; i < 5; i++) { double w = PI / 2 + i * PI / 4; side.Round(Sin(w) * (X1 - B(0.4)), zc - Cos(w) * (X1 - B(0.4)), B(2.2)); } side.Rect(-9999, -9999, 9999, 0, true); } if (arms > 1) { var cut = New(); cut.Rect(-9999, -9999, 9999, 9999); } One(side, ha); if (arms > 1) for (int s = -1; s < 2; s += 2) g.Box(s < 0 ? -Xt + t : X0 - t, ha - V(20, 10, 4, 2), zt0 + t, s < 0 ? -X0 + t : Xt - t, ha + V(2, 1, 1, 1), zt1 - t, 0); } One(high0, hn);
            if (apse == 3) { var ro = New(); ro.Round(0, zc, apseR); ro.Rect(-9999, -9999, 9999, zc, true); One(ro, hap); }
        }
        Plan high0;
        // ---- the front ----
        void Front()
        {
            bool odd = ((2 * X0 / U) & 1) == 1, small = kind == 7 || kind == 8 || X0 < B(4); dw = odd ? small ? U : 3 * U : 2 * U; dh = B(small || hn < B(9) ? 2 : 3); open = a["door"] == 1; int dp = V(16, 8, 4, 2); if (kind == 9) { FrontBaroque(); return; }
            var w = g; int half = towers == 3 ? X0 - U : hall ? X1 - bw : X0 - (props > 1 ? bw : 0); bool tower = towers == 2 && kind != 5; int apex = hn; 
            if (!tower)
            {
                double free = 2 * half / (double)U; if (win < 5 && kind != 4 && kind != 5 || kind == 5 || kind == 6 && towers != 3)
                {
                    double r = half * (kind == 7 ? 0.42 : kind == 5 ? 0.4 : 0.6); int low2 = fl + dh + B(kind == 7 ? 2.6 : 4.6); r = Min(r, Max(V(16, 8, 4, 2), (hn - B(kind == 5 || kind == 0 ? 1.9 : 1.4) - low2) / 2.0)); apex = hn - B(kind == 5 || kind == 0 ? 1.9 : 1.4) - (int)(2 * r); if (kind == 7) apex = hn + V(2, 1, 0, 0) - (int)(r * 0.9);
                    Rosette(w, 0, apex, r); if (kind == 0 || kind == 5) Square(w, 0, apex + (int)Round(r), (int)Round(r) + V(8, 4, 2, 1)); apex -= V(10, 5, 2, 1); if (kind == 0 || kind == 5) apex -= V(8, 4, 2, 1);
                }
                else if (win == 3 || kind == 4) { int y = fl + dh + B(2.6); if (hn - B(0.9) - y > B(2)) Lay(w, 0, y, 2 * half, free * 0.72, hn - B(0.7) - y, 6, t); apex = y - V(8, 4, 2, 1); }
                else { int y = Max(sillLow, fl + dh + B(3.4)); if (hn - B(0.9) - y > B(1.5)) for (int i = -1; i < 2; i++) Lay(w, i * 2 * (int)(half * 0.56), y, half, 1.3, (int)((hn - B(0.9) - y) * (i == 0 ? 1 : 0.8)), 1, t); apex = y - V(8, 4, 2, 1); }
                if (kind == 1 && towers == 3) { int gh = V(44, 22, 8, 4), y = apex - gh - V(6, 3, 2, 1); if (y > fl + dh + B(3)) { Gallery(w, -half, half, y, gh, true); kings = y; kingsH = gh; apex = y - V(8, 4, 2, 1); } }
                Portal(w, 0, dw, dh, dp, apex, small);
            }
            if (aisles && towers != 3) for (int s = -1; s < 2; s += 2)
                {
                    int p = Max(X0, tower ? tw / 2 : 0), q = X1 - bw, c2 = s * (p + q); if (q - p < V(24, 12, 6, 3)) continue; if (kind == 4 || kind == 5) { Portal(w, c2 / U / 2 * U * 2 + (((X1 - X0) / U & 1) == 1 ? s * U : 0), U, B(2), V(8, 4, 2, 1), ha - B(kind == 5 ? 2.2 : 0.6), true); if (kind == 5) Rosette(w, c2, ha - B(1.7), Min((q - p) * 0.2, B(0.7))); }
                    else Lay(w, c2, sillLow, q - p, Min(2.1, (q - p) / (double)U * 0.6), (hall ? hn - B(1.1) : topLow) - sillLow, 2, t);
                }
            else if (aisles && Q < 2) { }
        }
        void TowerDoor() { bool odd = ((2 * X0 / U) & 1) == 1, small = kind == 7 || kind == 8 || X0 < B(4); int dp = V(16, 8, 4, 2); Portal(g.At(0, 0, -tw + U), 0, dw, dh, dp, fl + B(small ? 5 : 8), small); int gap = tw / U > 4 ? 2 * U : U; if (odd && gap == 2 * U) gap = 3 * U; if (!odd) gap = 2 * U; g.Box(-gap / 2, fl, U - t - 1, gap / 2, fl + B(3), Max(t, U) + 1, 0); }
        int kings, kingsH;
        void FrontBaroque()
        {
            int half = towers == 3 ? X0 - U : X0, dp = V(10, 5, 2, 1), pw = V(16, 8, 4, 2), o = V(5, 3, 1, 1), y1 = hn - V(20, 10, 4, 2); bool tower = towers == 2; if (tower) return;
            // a giant order
            int[] at = { half - pw, Max(dw / 2 + B(1.6), half / 2) }; foreach (int x in at) for (int s = -1; s < 2; s += 2) Pilaster(g, s < 0 ? -x - pw : x, x == at[1] ? pw : pw, yp, y1, o); Portal(g, 0, dw, dh, dp, fl + dh + B(3.2), true); int y = fl + dh + B(3.8), high = hn - B(2) - y; if (high > B(1.6)) { Lay(g, 0, y, 2 * at[1], 2, high, 2, t); }
            int gap = at[0] - at[1] - pw; if (gap > V(20, 10, 5, 3)) for (int s = -1; s < 2; s += 2) { int c2 = s * (at[1] + pw + at[0]); for (int k = 0; k < 2; k++) { int ny = k == 0 ? fl + B(1.4) : fl + B(5.4), nh = Min(B(2.6), gap * 2); if (ny + nh > y1 - V(6, 3, 1, 1)) break; Niche(g, c2, ny, Min(1.4, gap * 0.6 / U), nh, S, V(8, 4, 1, 1)); if (Q < 3) Saint(g, c2 + (((c2 ^ (int)Round(Min(1.4, gap * 0.6 / U) * U)) & 1) == 1 ? 1 : 0), ny, V(8, 4, 1, 1), (int)(nh * 0.74), T); } }
        }
        // ---- towers ----
        // ---- tops of the towers ----
        // ---- the towers of the church ----
        void Towers()
        {
            tall = a["spire"] / 100.0; th0 = V(10, 5, 2, 1); clock = Or("clock", kind == 8 || kind == 9 ? 1 : 2) == 1; int rise = ridge - hn;
            if (towers == 3 || towers == 2 && kind != 5)
            {
                int n = tw, z0 = towers == 3 ? -U : U - tw; bool one = towers == 2; double k = kind == 1 ? 0.3 : kind == 6 ? 0.45 : kind == 9 ? 0.15 : kind == 8 ? 0.35 : kind == 2 ? 0.55 : kind == 3 ? 0.35 : 0.4; int yb = hn + (int)(rise * k) + B(kind == 8 ? 2 : 0), yt = yb + (int)(n * (kind == 1 ? 1.2 : kind == 8 ? 0.85 : kind == 6 ? 0.9 : kind == 3 ? 0.75 : 1.1)); if (kind == 9 && !one) yt = Max(yt, hn + (int)(rise * 0.9)); var lv = new List<int>(); if (aisles && !hall) lv.Add(ha); else if (hn > B(9)) lv.Add(sillLow + (hn - sillLow) / 2); lv.Add(hn); if (yb > hn + B(1.5)) lv.Add(yb); else yb = hn; doorIn = one;
                if (one) for (int x = -n / 2; x < n / 2; x++) { int half = hall ? X1 : X0, e = half + over - 1 - (x < 0 ? -x - 1 : x); g.Box(x, hn + rows(Max(0, e)) + 1, t, x + 1, hn + rise * 2 + B(4), t + V(4, 2, 1, 1), 0); }
                for (int s = one ? 1 : -1; s < 2; s += 2)
                {
                    int x0 = one ? -n / 2 : s < 0 ? -X0 + U - n : X0 - U; int roof = one ? hn + (int)(rise * 0.62) : hn + rows(Max(0, over + U)), lowTop = aisles && !hall ? ha + lean : hn, back = one ? ridge : (aisles ? (hall ? ridge - rows(Max(0, U)) / 2 : lowTop) : yp), inner = ridge - (hall ? 0 : rise * 2 / 3); int[] fr = one ? new[] { 0, 0, back, 0 } : new[] { 0, s < 0 ? 0 : inner, back, s < 0 ? inner : 0 };
                    skipFront = kind == 1 && !one ? kings > 0 ? kings + kingsH + V(4, 2, 1, 1) - V(14, 7, 3, 1) + V(6, 3, 1, 1) : ha : 0; Tower(x0, z0, n, 0, yb, yt, fr, lv.ToArray(), kind < 5, kind == 6 || kind == 1 || kind == 0 ? 2 : kind == 5 ? 3 : 1); skipFront = 0; if (kings > 0 && Q < 3) { int c0 = Min(bw, n / 5); Gallery(g.At(x0, 0, z0), c0, n - c0, kings, kingsH, true); }
                    if (kind == 1 && !one) { int pw2 = 2 * U; if (((n / U) & 1) == 1) pw2 = U; Portal(g.At(x0, 0, z0), n, pw2, dh, V(16, 8, 4, 2), kings > 0 ? kings - V(6, 3, 1, 1) : hn, true); }
                    if (Q < 3) { int hang = yt - V(10, 5, 2, 1); Bell(x0 + n / 2.0, z0 + n / 2.0, hang, n - 2 * t); } Topped(x0, z0, n, yt, topKind, one || true);
                    // ways from the tower into the church
                    if (!one && Q < 3) { int m = x0 + n / 2, h3 = B(3); if (aisles) g.Box(m - U, fl, tw - U - t - 1, m + U, fl + h3, tw - U + 1, 0); int xa = s < 0 ? -X0 : X0 - Max(t, U), zz = z0 + n / 2; g.Box(xa - 1, fl, zz - U, xa + Max(t, U) + 1, fl + h3, zz + U, 0); }
                }
                doorIn = false; if (one) TowerDoor();
            }
            if (towers == 2 && kind == 5)
            {
                // a bell tower of its own: more openings the higher it gets
                int n = tw, x0 = Max(X1, Xt) + B(3), z0 = B(1), floors = Max(3, (hn + rise + B(7)) / B(3.7)); if (((n / U) & 1) != ((2 * X0 / U) & 1)) { } var lv = new List<int>(); int st = B(3.7), y = yp + B(3); for (int i = 0; i < floors; i++) { lv.Add(y); y += st; } g.Box(x0 - f0, 0, z0 - f0, x0 + n + f0, yp, z0 + n + f0, F); Band(g, x0 - f0, z0 - f0, x0 + n + f0, z0 + n + f0, yp - V(3, 2, 1, 1), D, V(1, 1, 0, 0), V(1, 1, 0, 0)); doorIn = true; Tower(x0, z0, n, 0, y - st, y, new int[4], lv.ToArray(), false, 3); doorIn = false; Portal(g.At(x0, 0, z0), n, ((n / U) & 1) == 1 ? U : 2 * U, B(2), V(6, 3, 1, 1), fl + B(4.4), true); Topped(x0, z0, n, y, topKind, true); if (Q < 3) Bell(x0 + n / 2.0, z0 + n / 2.0, y - V(10, 5, 2, 1), n - 2 * t);
            }
        }
        // ---- over the crossing ----
        void Middle()
        {
            if (middle < 2) return; int zm = arms > 1 ? (zt0 + zt1) / 2 : kind == 7 && middle == 2 ? B(2) : !aisles && kind != 9 ? Max(X0 + (middle > 2 ? U : 0), zn - X0) : kind == 9 ? Max(zb + X0, zc - X0) : hall ? Max(X0, zn - X0) : zn, ridge = hall && zm >= zr1 ? hn + rows(X0 + over - 1) : this.ridge, rise = ridge - hn;
            if (middle == 2)
            {
                if (Q > 2) { g.Box(-1, ridge - 3, zm - 1, 1, ridge + (X0 > 7 ? 5 : 3), zm + 1, K); g.Box(-1, ridge + 1, zm - 1, 1, ridge + 2, zm + 1, T); int hh = ridge + (X0 > 7 ? 5 : 3); g.Box(0, hh, zm, 1, hh + (int)((X0 > 7 ? 10 : 6) * tall), zm + 1, K); Sign(g, 1, 2 * zm + 1, hh + (int)((X0 > 7 ? 10 : 6) * tall)); return; }
                double r = Max(V(10, 5, 2, 1), Min(V(22, 11, 5, 2), X0 * 0.28)); r = Round(r); int y = ridge - (int)(r * pitch) - V(4, 2, 1, 1), h1 = (int)(r * pitch) + V(10, 5, 2, 1), h2 = (int)(r * 2.6); Drum(g, 0, zm, y, y + h1, r, 0, 8, K); Drum(g, 0, zm, y + h1, y + h1 + V(3, 2, 1, 1), r + V(3, 2, 1, 0), 0, 8, K); y += h1 + V(3, 2, 1, 1); Drum(g, 0, zm, y, y + h2, r - V(1, 1, 0, 0), V(4, 2, 1, 1), 8, K); double face = 2 * r * Tan(PI / 8); if (Q < 3) for (int s = 0; s < 8; s++) { var o = new Win { r = Max(0.5, Round(face * 0.3 * 2) / 2), head = win > 5 ? 2 : 3, back = 1, T = K, inside = (u, yy) => 0 }; o.h = Max(1, h2 - V(6, 3, 1, 1) - (int)(o.r * 2)); PutRound(g, 0, zm, r - V(1, 1, 0, 0), 8, s * PI / 4, y + V(4, 2, 1, 1), o, V(5, 3, 2, 2)); }
                y += h2; Drum(g, 0, zm, y, y + V(3, 2, 1, 1), r + V(2, 1, 0, 0), 0, 8, K); if (Q < 2) for (int s = 0; s < 8; s++) Gablet8(0, zm, r + V(1, 1, 0, 0), s * PI / 4, y + V(3, 2, 1, 1), face * 0.5, (int)(face * 1.3), V(3, 2, 1, 1)); Spire(0, zm, y + V(3, 2, 1, 1), r - V(1, 1, 0, 0), (int)(r * (kind == 7 ? 6 : 9) * tall), 8, false, K, K); return;
            }
            if (middle == 3) { int n = 2 * X0, yb = ridge + V(6, 3, 1, 1), yt = yb + (int)(n * (kind == 4 ? 0.95 : 0.7)); Tower(-X0, zm - X0, n, hn - V(6, 3, 1, 1), yb, yt, new[] { yb, yb, yb, yb }, new[] { yb }, false, 2); if (Q < 3) Bell(0, zm, yt - V(10, 5, 2, 1), n - 2 * t); int k = topKind; Topped(-X0, zm - X0, n, yt, k == 3 && kind == 2 ? 3 : k, true); return; }
            double R0 = middle == 4 ? X0 * 0.98 : X0 * 0.9; int sides = middle == 4 || kind == 9 || kind == 5 ? 8 : 0, top = ridge + (int)(R0 * (middle == 4 ? 0.55 : 0.62)) + B(0.5), from = hn - V(4, 2, 1, 1); g.Fill(-R0, from, zm - R0, R0, top, zm + R0, (x, y, z) => Off(x, z - zm, sides) < R0 - t ? -1 : 0); Drum(g, 0, zm, from, top, R0, t, sides, S); if (arms < 2) Drum(g, 0, zm, from, from + V(6, 3, 1, 1), R0 - t + 1, 0, sides, S); else { int deep = (int)(X0 * 0.62); for (int k = 0; k < deep; k++) { double r = (R0 - t) + (X0 * 1.415 - R0 + t) * Pow((k + 0.5) / deep, 1.7); for (int x = -X0; x < X0; x++) for (int z = zm - X0; z < zm + X0; z++) if (Off(x + 0.5, z + 0.5 - zm, k < deep / 3 ? sides : 0) > r) g.Set(x, from - 1 - k, z, S); } }
            int y0 = ridge + V(8, 4, 1, 1), high = top - y0 - V(20, 10, 3, 2); double fc = sides > 0 ? 2 * R0 * Tan(PI / 8) : 2 * PI * R0 / 8; if (high > V(12, 6, 3, 2)) for (int s = 0; s < 8; s++) for (int e = -1; e < 2; e += 2) { bool pair = middle == 4 && fc > B(3); if (!pair && e > 0) break; var o = Make(0, pair ? 0.9 : Min(1.8, fc / U * 0.45), high, 1, false); PutRound(g, 0, zm, R0, sides, s * PI / 4 + (pair ? e * 0.17 : 0), y0 + V(4, 2, 1, 1), o, t); }
            void Ring(int y, params int[] outs) { for (int i = 0; i < outs.Length; i++) if (outs[i] > 0) Drum(g, 0, zm, y + i, y + i + 1, R0 + outs[i], outs[i] + 1, sides, T); } Ring(top - V(6, 3, 1, 1), Q == 0 ? new[] { 1, 2, 3, 4, 5, 5 } : Q == 1 ? new[] { 1, 2, 3 } : new[] { 1 }); Ring(y0 - V(2, 1, 1, 1), Q == 0 ? new[] { 2, 3, 2 } : Q == 1 ? new[] { 1, 1 } : new[] { 1 });
            if (Q < 2) for (int s = 0; s < (sides > 0 ? 8 : 16); s++) { double w = (s + 0.5) * 2 * PI / (sides > 0 ? 8 : 16), rr = sides > 0 ? R0 / Cos(PI / 8) - V(2, 1, 0, 0) : R0; int px = (int)Round(Sin(w) * rr * 2), pz = (int)Round((zm - Cos(w) * rr) * 2); g.Box(px / 2 - V(3, 2, 0, 0), y0, pz / 2 - V(3, 2, 0, 0), px / 2 + V(3, 2, 0, 0), top - V(6, 3, 0, 0), pz / 2 + V(3, 2, 0, 0), T); }
            if (middle == 4) { int h = (int)(R0 * (win > 5 ? 0.95 : 1.9) * tall), run = V(4, 2, 1, 1); Cap(g, 0, zm, top, h, 8, yy => Max(1, (R0 + V(5, 3, 1, 1)) * (1 - yy / run * run / (double)h)), V(6, 3, 2, 1), K, K); Tip(0, zm, top + h, 1); return; }
            Domed(0, zm, top, R0, sides, 1.0 * tall, kind == 10 ? 1 : 0); if (middle == 6) { int n = Max(3, (int)(R0 * 0.36)), y1 = hn - V(2, 1, 1, 1); for (int i = 0; i < 4; i++) { int cx = (i & 1) == 0 ? -(int)(X0 * 0.62) : (int)(X0 * 0.62), cz = zm + (int)((i < 2 ? -1 : 1) * X0 * 1.05); int yt = ridge + (int)(R0 * 0.2); Drum(g, cx, cz, y1, yt, n, V(6, 3, 2, 1), sides, S); for (int s = 0; s < 4 && Q < 3; s++) { var o = Make(0, 0.5, (yt - y1) / 3, 1, false); PutRound(g, cx, cz, n, sides, s * PI / 2, yt - (yt - y1) / 3 - V(8, 4, 1, 1), o, V(6, 3, 2, 1)); } Drum(g, cx, cz, yt - V(2, 1, 1, 1), yt, n + V(3, 2, 1, 1), 4, sides, T); Domed(cx, cz, yt, n, sides, 1.1 * tall, kind == 10 ? 1 : 2); } }
        }
        /// <summary>The half-round apse: its wall, bands and half a cone for a roof.</summary>
        void Apse()
        {
            if (apse != 3) return; int o = over, h = (int)(apseR * (pitch > 1.2 ? 0.95 : 0.62)), run = V(4, 2, 1, 1); for (int i = 0; i < 1; i++) { } var pl = New(); pl.Round(0, zc, apseR); pl.Rect(-9999, -9999, 9999, zc, true); double R1 = apseR + o; Func<int, int> lift = e => (int)Round(h * (e / run * run + run) / R1); pl = null;
            for (int x = -(int)R1 - 1; x <= R1; x++) for (int z = zc; z <= zc + R1; z++) { double d = R1 - Sqrt(Sq(x + 0.5) + Sq(z + 0.5 - zc)); if (d < 0) continue; int e = (int)d, tp = lift(e), lo = e > 0 ? Min(tp - V(5, 3, 2, 1), lift(e - 1) - 1) : tp - V(5, 3, 2, 1); g.Box(x, hap + lo, z, x + 1, hap + tp, z + 1, R); }
        }
        int hap;
        // ---- the Russian church: a cube with rounded gables, drums and onions ----
        void Russian()
        {
            int L = n * bl, gk = a["gable"], xw = X0, a0 = (int)Round(2 * X0 / (double)U * 0.3) * U; bool keel = gk == 3 || gk == 4, hip = gk == 1; if (2 * X0 - 2 * a0 < 2 * U) a0 = Max(U, X0 - U); int[] fx = { 0, a0, 2 * X0 - a0, 2 * X0 }, fz = new int[n + 1]; for (int i = 0; i <= n; i++) fz[i] = i * bl; int o1 = V(6, 3, 1, 1), o2 = V(3, 2, 1, 0), lw = V(8, 4, 1, 1), s1 = V(5, 2, 1, 0); hn = B(Round(hn / (double)U)); int beltY = yp + (int)((hn - yp) * 0.42), beltH = V(56, 28, 10, 4);
            double AR(double k) => k; int[] ax = { 0, -(X0 - a0 / 2), X0 - a0 / 2 }; double[] ar = { (2 * X0 - 2 * a0) * 0.46, a0 * 0.44, a0 * 0.44 }; int ah = (int)(hn * 0.74); dh = B(X0 < B(5) ? 2 : 3); dw = ((2 * X0 / U) & 1) == 1 ? U : 2 * U; open = a["door"] == 1; bool tower = towers == 2;
            // foot, walls, floor
            var pl = New(); pl.Rect(-X0, 0, X0, L); if (tower) pl.Rect(-tw / 2, U - tw, tw / 2, U); for (int i = 0; i < 3; i++) if (apse != 1) pl.Round(ax[i], L, ar[i], apse == 2 || apse == 4 ? 8 : 0); pl.Fill(g, 0, yp, -(t - 1), V(4, 2, 1, 0), F); pl.Band(g, yp, T, V(4, 2, 1, 1), V(5, 3, 0, 0), V(3, 1, 0, 0)); pl.Fill(g, fl - V(4, 2, 1, 1), fl, -9999, -t, P); if (apse != 1) { var ap = New(); for (int i = 0; i < 3; i++) ap.Round(ax[i], L, ar[i], apse == 2 || apse == 4 ? 8 : 0); ap.Rect(-9999, -9999, 9999, L, true); ap.Fill(g, yp, ah, -(t - 1), 0, S); }
            double Arch(int[] f, int k, out double r) { r = 0; for (int i = 0; i + 1 < f.Length; i++) if (k >= f[i] && k < f[i + 1]) { r = (f[i + 1] - f[i]) / 2.0; double d = Abs(k + 0.5 - f[i] - r); if (d >= r) return 0; if (!keel) return Sqrt(r * r - d * d); double lo = 0, hi = r * 1.5; for (int q = 0; q < 14; q++) { double m = (lo + hi) / 2; if (Bay(d, m, r, true) < r) lo = m; else hi = m; } return lo; } return 0; }
            for (int s = 0; s < 4; s++)
            {
                var w = Face(g, -X0, 0, X0, L, s); var f = s % 2 == 0 ? fx : fz; int len = f[f.Length - 1]; for (int x = 0; x < len; x++)
                {
                    double up = hip ? 0 : Arch(f, x, out double r1), u, r; int b = 0; while (b + 2 < f.Length && x >= f[b + 1]) b++; r = (f[b + 1] - f[b]) / 2.0; u = x + 0.5 - f[b] - r; int top = hn + (int)up; w.Box(x, yp, 0, x + 1, top, t, S);
                    for (int y = yp; y < top; y++) { double d = hip ? Abs(u) : Bay(u, y + 0.5 - hn, r, keel); int q = d > r - lw ? o1 : d > r - lw - s1 ? o2 : 0; if (q > 0) w.Box(x, y, -q, x + 1, y + 1, 0, q == o1 ? T : S); }
                }
                // half columns before the pilasters
                if (Q < 2) foreach (int x in f) if (x > 0 && x < len && !(s == 0 && !tower && Abs(x - X0) < dw / 2 + V(28, 15, 0, 0))) Rib(w, 2 * x, yp, hn - V(6, 3, 0, 0), o1, V(5, 3, 1, 1)); for (int i = 0; i + 1 < f.Length; i++)
                {
                    int p0 = f[i] + lw + s1, p1 = f[i + 1] - lw - s1; bool behind = s == 2 && apse != 1 || s == 0 && tower && i == 1; if (!behind) Belt(w, p0, p1, beltY, beltH); double r = (f[i + 1] - f[i]) / 2.0; int c2 = f[i] + f[i + 1]; if (s == 2 && apse != 1 && ah > hn - B(1)) continue; int y = (s == 2 && apse != 1 ? Max(beltY + beltH, ah + (int)(ar[0] * 0.6)) : beltY + beltH) + B(0.8), high = hn + (int)(hip ? -B(1) : r * 0.45) - y; if (high > B(1.4) && !(s == 0 && tower && i == 1)) Lay(w, c2, y, p1 - p0, win == 8 ? 1.7 : Min(1.7, (p1 - p0) / (double)U * 0.6), Min(high, B(5)), 1, t);
                    int yl = sillLow = yp + B(1.2); if (!behind && !(s == 0 && (i == 1 || X0 < B(6))) && !(s % 2 == 1 && i == (f.Length - 1) / 2) && beltY - V(8, 4, 1, 1) - yl > B(1.8)) Lay(w, c2, yl, p1 - p0, win == 8 ? 1.5 : 1.2, Min(B(3), beltY - V(8, 4, 1, 1) - yl), 1, t);
                }
                if (hip) { }
            }
            if (hip) { Band(g, -X0, 0, X0, L, hn - V(6, 3, 1, 1), T, Q == 0 ? new[] { 7, 7, 8, 9, 10, 10 } : Q == 1 ? new[] { 4, 5, 5 } : new[] { 1 }); }
            // roof along the rounded gables or with four slopes
            int th = V(4, 2, 1, 1), eo = V(9, 5, 1, 1); for (int x = -X0 - eo; x < X0 + eo; x++) for (int z = -eo; z < L + eo; z++)
                {
                    int e = Min(Min(x + X0 + eo, X0 + eo - 1 - x), Min(z + eo, L + eo - 1 - z)); if (hip) { int h1 = rows(e), h0 = e > 0 ? rows(e - 1) : h1; g.Box(x, hn + Min(h1 - th, h0 - 1), z, x + 1, hn + h1, z + 1, R); continue; }
                    bool ix = x >= -X0 && x < X0, iz = z >= 0 && z < L; if (!ix && !iz) continue; double hx = ix ? Arch(fx, x + X0, out _) : 0, hz = iz ? Arch(fz, z, out _) : 0, hx1 = ix ? Min(Arch(fx, Max(0, x + X0 - 1), out _), Arch(fx, Min(2 * X0 - 1, x + X0 + 1), out _)) : 0, hz1 = iz ? Min(Arch(fz, Max(0, z - 1), out _), Arch(fz, Min(L - 1, z + 1), out _)) : 0; if (!iz) hz = hz1 = 0; if (!ix) hx = hx1 = 0; int top = hn + (int)Max(hx, hz), low1 = hn + (int)Max(hx1, hz1); g.Box(x, Min(top, low1 + 1) - (top > hn + 1 ? 0 : 1), z, x + 1, top + th, z + 1, R);
                }
            // apses with half cones
            if (apse != 1) for (int i = 0; i < 3; i++) { double R1 = ar[i] + V(4, 2, 1, 1); int sd = apse == 2 || apse == 4 ? 8 : 0, h = (int)(ar[i] * 0.75); for (int x = (int)(ax[i] - R1 * 1.1) - 1; x <= ax[i] + R1 * 1.1; x++) for (int z = L; z <= L + R1 * 1.1; z++) { double d = R1 - Off(x + 0.5 - ax[i], z + 0.5 - L, sd); if (d < 0) continue; int run = V(4, 2, 1, 1), e = (int)d, tp = (int)Round(h * (e / run * run + run) / R1), lo = e > 0 ? Min(tp - th, (int)Round(h * ((e - 1) / run * run + run) / R1) - 1) : tp - th; g.Box(x, ah + lo, z, x + 1, ah + tp, z + 1, R); } int m = i == 0 ? 3 : 1; for (int j = 0; j < m; j++) { var ow = Make(0, i == 0 ? 1.6 : 1.4, Min(B(4), ah - B(1.5) - yp - B(2)), 1, false); PutRound(g, ax[i], L, ar[i], sd, PI + (j - m / 2) * 0.86, yp + B(2), ow, t); } if (Q < 3) for (int j = -3; j < 4; j++) { double an = PI + j * (i == 0 ? 0.43 : 0.62) + (i == 0 && m == 3 && (j & 1) == 0 && j != 0 ? 0 : 0); if ((j & 1) == 0 && i == 0) continue; if (i > 0 && (j & 1) == 0) continue; double cw = V(2.6, 1.5, 0.8, 0.5); Drum(g, ax[i] + Sin(an) * (ar[i] + 0.5), L - Cos(an) * (ar[i] + 0.5), yp, ah - V(8, 4, 1, 1), cw, 0, 0, T); } var one = New(); one.Round(ax[i], L, ar[i], sd); one.Rect(-9999, -9999, 9999, L, true); if (Q == 0) one.Frieze(g, ah - 11, 1, 2, T, Round0); else if (Q == 1) one.Frieze(g, ah - 6, 1, 1, T, Round1); one.Band(g, ah - V(4, 2, 1, 1), T, V(3, 2, 1, 1), V(3, 2, 0, 0), V(4, 0, 0, 0), V(4, 0, 0, 0)); }
            // columns and vaults inside
            double dr = Min(X0 * 0.36, L * 0.24); if (middle < 2) dr = 0; int zm = n % 2 == 1 ? L / 2 : L / 2; ridge = hn + (int)((hip ? rows(Min(X0, L / 2)) : Max(fx[2] - fx[1], bl) / 2.0)); if (inside < 2) { double q = X0 - a0; int qz = Max(bl / 2, n / 3 * bl / 2 + (n % 3 == 0 ? 0 : 0)); double pr = V(12, 6, 3, 1); if (L > B(8)) for (int i = 0; i < 4; i++) Drum(g, (i & 1) == 0 ? -q : q, zm + (i < 2 ? -1 : 1) * Max(qz, q * 0.9), fl, hn - V(4, 2, 1, 1), pr, 0, 4, S); if (inside == 0) for (int x = -X0 + t; x < X0 - t; x++) for (int z = t; z < L - t; z++) { if (dr > 0 && Off(x + 0.5, z + 0.5 - zm, 0) < dr - t) continue; g.Box(x, hn - V(4, 2, 1, 1), z, x + 1, hn, z + 1, S); } }
            if (apse != 1) { int aw2 = (int)(ar[0] * 0.8), top = Min(ah - B(1), fl + B(6)); for (int x = -aw2; x < aw2; x++) g.Box(x, fl, L - t, x + 1, Min(top, fl + (top - fl) * 2 / 3 + (int)(Sqrt(Max(0, Sq(aw2) - Sq(x + 0.5))) * 0.5)), L, 0); }
            // doors: the front, both sides
            int lid = beltY + beltH / 2; if (!tower) Portal(g, 0, dw, dh, V(12, 6, 3, 1), lid + B(1), X0 < B(6)); for (int s = -1; s < 2; s += 2) { int b = (fz.Length - 1) / 2, c2 = fz[b] + fz[b + 1]; int sw = ((c2 / 2 - U / 2) % U + U) % U == 0 ? U : 2 * U; Portal(Wall(s, X0), c2, bl > B(3) ? sw : U, B(2), V(9, 5, 2, 1), lid, true); }
            if (tower) { int yb = Max(hn - B(3), fl + B(9)), yt = yb + (int)(tw * 0.9); th0 = V(10, 5, 2, 1); doorIn = true; Tower(-tw / 2, U - tw, tw, 0, yb, yt, new[] { 0, 0, ridge, 0 }, new[] { yp + (yb - yp) / 2, yb }, false, 2); doorIn = false; Portal(g.At(0, 0, U - tw), 0, dw, B(2), V(9, 5, 2, 1), fl + B(5), true); g.Box(-dw / 2, fl, U - t - 1, dw / 2, fl + B(3), Max(t, U) + 1, 0); if (Q < 3) Bell(0, U - tw / 2.0, yt - V(10, 5, 2, 1), tw - 2 * t); if (a["top"] == 0) Tent(0, U - tw / 2.0, yt, tw / 2.0); else Topped(-tw / 2, U - tw, tw, yt, topKind, true); }
            // drums
            if (middle < 2) return; void Drums(double cx, double cz, double r, int y1, int windows) { int y0 = hn - V(2, 1, 1, 1), yt = y1; g.Fill(cx - r, y0, cz - r, cx + r, yt, cz + r, (x, y, z) => Off(x - cx, z - cz, 0) < r - V(8, 4, 2, 1) ? -1 : 0); Drum(g, cx, cz, y0, yt, r, V(8, 4, 2, 1), 0, S); Kokoshniks(cx, cz, ridge - (int)(r * 0.25), r); int wy = ridge + (int)(r * 0.62), wh = yt - V(16, 8, 3, 2) - wy; if (r < 5) windows = 4; if (r < 3) wh = 0; if (wh > V(10, 5, 3, 2)) for (int i = 0; i < windows; i++) { var o = Make(0, Min(1.2, 2 * PI * r / windows / U * 0.8), wh, 1, false); PutRound(g, cx, cz, r, 0, i * 2 * PI / windows, wy, o, V(8, 4, 2, 1)); if (Q < 2) { double an = (i + 0.5) * 2 * PI / windows; Drum(g, cx + Sin(an) * r, cz - Cos(an) * r, wy - V(6, 3, 0, 0), yt - V(6, 3, 0, 0), V(2.2, 1.3, 0, 0), 0, 0, T); } } for (int i = 0; i < V(5, 3, 1, 1); i++) Drum(g, cx, cz, yt - V(6, 3, 1, 1) + i, yt - V(6, 3, 1, 1) + i + 1, r + (Q == 0 ? 2 + i / 2 : Q == 1 ? 1 + i / 2 : 1), 0, 0, T); if (Q == 0) { int cnt = (int)(2 * PI * r / 12); for (int i = 0; i < cnt; i++) { double an = i * 2 * PI / cnt; Drum(g, cx + Sin(an) * (r + 0.5), cz - Cos(an) * (r + 0.5), yt - 12, yt - 6, 1.6, 0, 0, T); } } if (middle > 4) Onion(cx, cz, yt - 1, r * 1.16, (int)(r * 2.7 * tall), 0, K, K); else Spire(cx, cz, yt, r + V(3, 2, 1, 1), (int)(r * 3 * tall), 8, false, K, T); }
            Drums(0, zm, dr, ridge + (int)(dr * 2.6), 8); if (middle == 6) { double r2 = Max(V(16, 8, 4, 2), dr * 0.62); for (int i = 0; i < 4; i++) Drums((i & 1) == 0 ? -X0 + a0 / 2.0 : X0 - a0 / 2.0, i < 2 ? bl / 2.0 : L - bl / 2.0, r2, ridge + (int)(dr * 1.45), 4); }
        }
        // ---- the Norwegian stave church ----
        static readonly string[] Dragon0 = { "...........###.......", "..........#####.##...", "..........##.#####...", ".........##########..", ".........####..####..", "........#####...##...", "........####.........", ".......#####.........", ".......####..........", "......#####..........", ".....#####...........", "....######...........", "...######............", "..######.............", "#######..............", "######..............." }, Dragon1 = { ".....##...", "....#####.", "....##.##.", "...###....", "...##.....", "..###.....", ".###......", "###......." }, Dragon2 = { "..##", ".##.", ".#..", "##.." };
        /// <summary>A dragon's head at the end of a ridge; w looks along the ridge outwards (-z).</summary>
        void Dragon(Pen w, int y) { var d = Q == 0 ? Dragon0 : Q == 1 ? Dragon1 : Dragon2; int th = V(2, 1, 1, 1); if (Q > 2) { w.Box(-1, y, -1, 1, y + 2, 0, T); return; } for (int r = 0; r < d.Length; r++) for (int i = 0; i < d[r].Length; i++) if (d[r][i] == '#') w.Box(-th, y + d.Length - 1 - r - V(4, 2, 1, 1), -i, th, y + d.Length - r - V(4, 2, 1, 1), -i + 1, T); }
        void Stave()
        {
            n = Max(n, (int)Ceiling((2 * (X1 - X0) + X0 * 1.5) / bl)); int L = n * bl, gw = B(1.5), ya1 = fl + (int)(ha * 1.15), pt = V(8, 4, 2, 1), lc = B(3.5), Xc = Max(B(2), (int)Round(X0 * 0.72 / U) * U), cx0 = Xc + (int)(aw0 * 0.5), yg0 = fl + V(18, 9, 4, 2), yg1 = fl + B(2.5); dh = B(2); dw = ((2 * X0 / U) & 1) == 1 ? U : 2 * U; open = a["door"] == 1; if (!aisles) { X1 = X0 + B(2); } cx0 = Min(X1 - U, Xc + B(1)); if (((2 * cx0 / U) & 1) != ((2 * X0 / U) & 1)) cx0 -= H; double ar = Xc * 0.86; if (apse == 1) ar = 0; int xg = X1 + gw, xcg = cx0 + gw;
            Func<int, int> steep = Rows(1.15, V(5, 3, 1, 1)), skirt = Rows(0.95, V(5, 3, 1, 1)); int o = V(5, 3, 1, 1), th = V(5, 3, 2, 1); ya1 = Max(ya1, yg1 + skirt(gw + o) + V(14, 7, 3, 1)); int yn = Max(fl + (int)(hn * 0.98), ya1 + steep(X1 - X0 + o) + V(18, 9, 4, 2)), yc = Max(ya1 + steep(cx0 - Xc + o) + V(12, 6, 3, 1), yn - B(2)); rows = Rows(pitch, V(5, 3, 1, 1)); over = V(8, 4, 1, 1);
            Plan New2() => New(); end = L + lc + (int)ar + gw + B(2); Plan gal = New2(), ais = New2(), core = New2(); gal.Rect(-xg, -gw, xg, L + gw); gal.Rect(-xcg, 0, xcg, L + lc + gw); if (ar > 0) gal.Round(0, L + lc, ar + gw * 0.7); ais.Rect(-X1, 0, X1, L); ais.Rect(-cx0, 0, cx0, L + lc); if (ar > 0) ais.Round(0, L + lc, ar); core.Rect(-X0, X1 - X0, X0, L - (X1 - X0)); core.Rect(-Xc, X1 - X0, Xc, L + lc - (cx0 - Xc)); if (ar > 0) { var only = New2(); only.Round(0, L + lc, ar); }
            gal.Fill(g, 0, fl - V(6, 3, 1, 1), -V(12, 6, 3, 1), V(3, 1, 0, 0), F); gal.Fill(g, fl - V(6, 3, 1, 1), fl, -9999, V(1, 1, 0, 0), Mat(g, "Oak"));
            Planks(gal, fl, yg0, V(4, 2, 1, 1), S); gal.Fill(g, yg0, yg0 + V(3, 2, 1, 1), -V(5, 3, 1, 1), V(1, 1, 0, 0), T); gal.Fill(g, yg1 - V(7, 4, 2, 1), yg1, -V(5, 3, 1, 1), 0, T); Loggias(gal, yg0 + V(3, 2, 1, 1), yg1 - V(7, 4, 2, 1)); Skirt(gal, ais, yg1, o, skirt, th);
            Planks(ais, fl, ya1, pt, S); ais.Band(g, ya1 - V(6, 3, 1, 1), T, Q == 0 ? new[] { 1, 1, 2, 2, 3, 3 } : Q == 1 ? new[] { 1, 1, 2 } : new[] { 1 }); Skirt(ais, core, ya1, o, steep, th); Planks(core, fl, yc, pt, S); var nave = New2(); nave.Rect(-X0, X1 - X0, X0, L - (X1 - X0)); Planks(nave, fl, yn, pt, S); if (inside < 2) { int ln = L - 2 * (X1 - X0); } g.Box(-X0 + pt, fl, X1 - X0 + pt, X0 - pt, ya1 - V(4, 2, 1, 1), L - (X1 - X0) - pt, 0);
            int zf = X1 - X0, zk = L - zf, zq = L + lc - (cx0 - Xc); core.Band(g, yc - V(5, 3, 1, 1), T, Q == 0 ? new[] { 1, 1, 2, 2, 2 } : Q == 1 ? new[] { 1, 1, 2 } : new[] { 1 }); nave.Band(g, yn - V(5, 3, 1, 1), T, Q == 0 ? new[] { 1, 1, 2, 2, 2 } : Q == 1 ? new[] { 1, 1, 2 } : new[] { 1 });
            // inside: tall posts instead of the walls of the core
            for (int s = 0; s < 4; s++) { bool x2 = s < 2; if (s < 2) g.Box(s == 0 ? -X0 : X0 - pt, fl, zf, s == 0 ? -X0 + pt : X0, ya1 - V(4, 2, 1, 1), zk, 0); else g.Box(-X0, fl, s == 2 ? zf : zk - pt, X0, ya1 - V(4, 2, 1, 1), s == 2 ? zf + pt : zk, 0); } g.Box(-Xc + pt, fl, zk - 1, Xc - pt, ya1 - V(4, 2, 1, 1), zq, 0); g.Box(-Xc, fl, zk, -Xc + pt, ya1 - V(4, 2, 1, 1), zq + 1, 0); g.Box(Xc - pt, fl, zk, Xc, ya1 - V(4, 2, 1, 1), zq + 1, 0); g.Box(-Xc, fl, zq - pt, Xc, ya1 - V(4, 2, 1, 1), zq, 0);
            for (int i = 0; i <= n; i++) for (int s = -1; s < 2; s += 2) { double z = zf + pt / 2.0 + i * (zk - zf - pt) / (double)n; Drum(g, s * (X0 - pt / 2.0), z, fl, yn - V(6, 3, 1, 1), V(5, 2.6, 1, 0.5), 0, 0, T); } for (int s = -1; s < 2; s += 2) Drum(g, s * (Xc - pt / 2.0), zq - pt / 2.0, fl, yc - V(6, 3, 1, 1), V(5, 2.6, 1, 0.5), 0, 0, T);
            // upper roofs with gables
            void Upper(int half, int z0, int z1, int y, bool front, bool back) { Roof(g, -half - over, z0 - (front ? over : 0), half + over, z1 + (back ? over : 0), y, false, rows, th, R); int rg = y + rows(half + over - 1); for (int f = 0; f < 2; f++) { if (f == 0 ? !front : !back) continue; var w = f == 0 ? g.At(-half, 0, z0) : g.At(half, 0, z1, 2); Under(w, 2 * half, y, over, rows, th, pt, S); if (Q < 2) for (int x = 0; x < 2 * half; x += V(9, 5, 1, 1)) w.Box(x, y, 0, x + 1, y + Max(0, rows(Min(x, 2 * half - 1 - x) + over) - th), 1, 0); if (Q < 3) Niche(w, 2 * half, y + V(8, 4, 1, 1), 0.6, V(22, 11, 4, 2), D, V(3, 2, 1, 1)); int bw1 = V(6, 3, 2, 1); for (int x = -over; x < half; x++) { int tp = rows(x + over); for (int s = 0; s < 2; s++) { int xx = s == 0 ? x : 2 * half - 1 - x; w.Box(xx, y + tp - bw1 - 1, -over - V(2, 1, 0, 0), xx + 1, y + tp + V(2, 1, 0, 0), -over + V(1, 1, 1, 1), T); } } Dragon(f == 0 ? g.At(0, 0, z0 - over) : g.At(0, 0, z1 + over, 2), rg); }
                if (Q < 3) { g.Box(-V(2, 1, 1, 1), rg - 1, z0 - (front ? over : 0), V(2, 1, 1, 1), rg + V(2, 1, 0, 0), z1 + (back ? over : 0), T); if (Q < 2) for (int z = z0; z < z1; z += V(8, 4, 0, 0)) g.Box(-1, rg + V(2, 1, 0, 0), z, 1, rg + V(6, 3, 0, 0), z + V(4, 2, 0, 0), T); } }
            Upper(X0, zf, zk, yn, true, true); int kz = zk; Upper(Xc, kz, zq, yc, false, true); ridge = yn + rows(X0 + over - 1);
            // portholes under the roofs
            if (Q < 3) for (int s = -1; s < 2; s += 2) { var w = Wall(s, X0); for (int i = 0; i < n; i++) Hole(w, 2 * zf + (2 * i + 1) * (zk - zf) / n, (ya1 + steep(X1 - X0 + o) + yn) / 2, V(5, 3, 1, 1), pt); var w1 = Wall(s, X1); for (int i = 0; i < n; i++) Hole(w1, (2 * i + 1) * bl, (yg1 + skirt(gw + o) + ya1) / 2, V(5, 3, 1, 1), pt); }
            // the turret: three storeys, each smaller
            if (middle > 1) { double r = Max(V(14, 7, 3, 2), Round(X0 * 0.36)); int zm = (zf + zk) / 2, y = ridge - (int)(r * pitch) - V(3, 2, 1, 1), st = middle > 2 ? 1 : 3; for (int i = 0; i < st; i++) { int rr = Max(1, (int)Round(r * (1 - 0.27 * i))), h = (i == 0 ? (int)(r * pitch) : (int)(rr * 0.5)) + (int)(rr * 1.05); Shell(g, -rr, zm - rr, rr, zm + rr, y, y + h, Max(1, V(5, 3, 1, 1)), S); for (int s = 0; s < 4 && Q < 3; s++) { var w = Face(g, -rr, zm - rr, rr, zm + rr, s); var ow = new Win { r = Max(1, rr / 3), head = 2, back = 1, T = T, B = T, step = Q < 2 ? new[] { -1 } : new int[0], inside = (u, yy) => Q < 2 && yy % V(5, 3, 1, 1) < V(2, 1, 1, 1) ? 2 : 0 }; int wh = Max(2, (int)(rr * 0.9)); ow.h = Max(1, wh - (int)ow.r); Put(w, 2 * rr, y + h - wh - V(5, 3, 1, 1), ow, V(6, 3, 1, 1)); } if (Q < 3) for (int e = 0; e < 4; e++) Drum(g, (e & 1) == 0 ? -rr : rr, zm + (e < 2 ? -rr : rr), y, y + h, V(2.5, 1.5, 0.8, 0.5), 0, 0, T); y += h; int ch = i == st - 1 ? (int)(rr * 3.4 * tall) : (int)(rr * 1.0), run = V(5, 3, 1, 1), eo = V(6, 3, 1, 1), last = i == st - 1 ? 1 : (int)Round(r * (1 - 0.27 * (i + 1))); int cr = rr; Cap(g, 0, zm, y, ch, 4, yy => Max(last, (cr + eo) - (cr + eo - last) * (yy / run * run) / (double)ch), V(5, 3, 2, 1), R); y += ch; if (i < st - 1) y -= V(3, 2, 1, 1); } Sign(g, 0, 2 * zm, y); }
            // the apse with its round tower
            if (ar > 0) { int y = ya1, h1 = (int)(ar * 1.35); double R1 = ar + o; Cone(0, L + lc, y, R1, h1); double r2 = Max(V(9, 5, 2, 1), ar * 0.42); int y2 = y + (int)(h1 * (1 - r2 / R1)) - V(2, 1, 1, 1), h2 = (int)(r2 * 1.5); Drum(g, 0, L + lc, y2, y2 + h2, r2, V(4, 2, 1, 1), 0, S); if (Q < 2) for (int i = 0; i < 12; i++) { double an = i * PI / 6; Drum(g, Sin(an) * r2, L + lc - Cos(an) * r2, y2, y2 + h2, 1.2, 0, 0, T); } Cone(0, L + lc, y2 + h2, r2 + V(5, 3, 1, 1), (int)(r2 * 2.6)); Sign(g, 0, 2 * (L + lc), y2 + h2 + (int)(r2 * 2.6), 0.7); }
            // porches: a gable over each entrance, carved door in the wall behind
            for (int s = 0; s < 3; s++)
            {
                var w = s == 0 ? g.At(0, 0, -gw) : s == 1 ? g.At(-xg, 0, L / 2 / U * U + (((dw / U) & 1) == 1 ? H : 0), 1, true) : g.At(xg, 0, L / 2 / U * U + (((dw / U) & 1) == 1 ? H : 0), 3); int pw = dw / 2 + V(12, 6, 3, 1), pd = V(14, 7, 3, 1), y = yg1 + V(4, 2, 1, 0), ho = V(5, 3, 1, 1); w.Box(-dw / 2, fl, -V(4, 2, 1, 1), dw / 2, yg1, V(8, 4, 2, 1), 0); for (int e = -1; e < 2; e += 2) { w.Box(e < 0 ? -pw : pw - V(6, 3, 1, 1), 0, -pd, e < 0 ? -pw + V(6, 3, 1, 1) : pw, y, -pd + V(6, 3, 1, 1), T); w.Box(e < 0 ? -pw : dw / 2, fl, -V(3, 2, 1, 1), e < 0 ? -dw / 2 : pw, y, V(4, 2, 1, 1), S); w.Box(e < 0 ? -pw : pw - V(6, 3, 1, 1), y - V(6, 3, 1, 1), -pd, e < 0 ? -pw + V(6, 3, 1, 1) : pw, y, V(4, 2, 1, 1), T); } w.Box(-pw, y - V(6, 3, 1, 1), -pd, pw, y, -pd + V(5, 3, 1, 1), T);
                int back = gw; Roof(w, -pw - ho, -pd - ho, pw + ho, back, y, false, rows, V(4, 2, 1, 1), R); Under(w.At(-pw, 0, -pd), 2 * pw, y, ho, rows, V(4, 2, 1, 1), V(4, 2, 1, 1), S); int rg = y + rows(pw + ho - 1); for (int x = -pw - ho; x < 0; x++) for (int e = 0; e < 2; e++) { int xx = e == 0 ? x : -1 - x, tp = rows(x + pw + ho); w.Box(xx, y + tp - V(5, 3, 1, 1), -pd - ho - V(1, 1, 0, 0), xx + 1, y + tp + V(1, 1, 0, 0), -pd - ho + 1, T); } if (Q < 3) w.Box(-V(2, 1, 1, 1), rg - 1, -pd - ho, V(2, 1, 1, 1), rg + V(1, 1, 0, 0), gw, T); if (s > 0) Sign(w, 0, -2 * (pd + ho) + 2, rg, 0.6); else Dragon(w.At(0, 0, -pd - ho), rg); if (s == 0) Steps(w, 0, dw + V(16, 8, 4, 2), V(4, 2, 2, 1), V(4, 4, 2, 2), V(8, 5, 2, 2), 0, pd, P); else Steps(w, 0, dw, V(4, 2, 2, 1), V(4, 4, 2, 2), V(8, 5, 2, 2), 0, V(4, 2, 1, 1), P);
                var iw = w.At(0, 0, gw); var ow = new Win { r = dw / 2.0, h = dh + V(4, 2, 1, 0), head = 2, back = V(3, 2, 1, 0), glass = V(3, 2, 1, 1), T = T, M = T, G = G, B = M, step = Q == 0 ? new[] { 0, -1, -2, -2, -1, -2, -2, -1 } : Q == 1 ? new[] { 0, -1, -1 } : Q == 2 ? new[] { 0 } : new int[0] }; Leaf(ow, dh, V(4, 2, 1, 0)); Put(iw, 0, fl, ow, pt); if (open) iw.Box(-dw / 2, fl, 0, dw / 2, fl + dh, pt, 0);
            }
        }
        const int aw0 = 0;
        public void Build()
        {
            Sizes(); tall = a["spire"] / 100.0; flat = Rows(0.62, V(4, 2, 1, 1)); lean = flat(X1 - X0 + over); Mate = Mat(g, "Plaster"); if (Mate == S || kind != 3) Mate = S; B0 = Mat(g, kind == 5 || kind == 9 || kind == 10 ? "Gold" : "Iron");
            if (kind == 10) { Russian(); Courses2(); return; } if (kind == 11) { Stave(); return; } Outline(); high0 = New(); high0.Rect(hall ? -X1 : -X0, 0, hall ? X1 : X0, hall ? zn : zc); if (arms > 1) high0.Rect(-Xt, zt0, Xt, zt1); if (apse == 2 || apse == 4) { high0.Round(0, zc, X0, 8); high0.Rect(-9999, -9999, 9999, 0, true); } if (hall && cb > 0) high0.Rect(-X0, zn, X0, zc);
            hap = aisles && !hall ? ha : Min(ha, (int)(ha * 0.72)); Ground(); Openings(); Eaves(); Buttresses(); Roofs(); Apse(); Front(); Towers(); Middle(); Courses2();
        }
        /// <summary>Courses of a second stone, or patches of it, in what has been built of the first.</summary>
        void Courses2()
        {
            int k = a["bands"]; if (k == 0 && kind == 5) k = 2; if (k < 2) return; byte two = kind == 5 && a["dark"] == 0 ? Mat(g, "GreenMarble") : k == 2 ? D : Mat(g, Pair(a["wall"] > 0 ? a.Text("wall") : Blocks0[kind].Split(' ')[0])); if (two == S) two = T; int p = V(16, 8, 4, 2), q = V(5, 3, 1, 1); var put = new List<(int x, int y, int z)>(); g.S.Visit((x, y, z, c) => { if (c != S) return; if (k == 2 ? ((y - yp) % p + p) % p < q && y > yp : Hash01((int)Floor(x / (double)U), (int)Floor(y / (double)U), (int)Floor(z / (double)U)) < 0.3) put.Add((x, y, z)); }); foreach (var v in put) g.S.Set(v.x, v.y, v.z, two);
        }
        static string Pair(string id) { string b = id.Replace("Bricks", "").Replace("Cobble", "").Replace("Aged", ""); if (b == "Sand" || id == "Sandstone") return id == "Sandstone" ? "SandBricks" : "Sandstone"; if (b == "Lime" || id == "Limestone") return id == "Limestone" ? "LimeBricks" : "Limestone"; if (b == "Clay" || id == "Claystone") return id == "Claystone" ? "ClayBricks" : "Claystone"; if (id == "RedBrick") return "BrownBrick"; if (id == "BrownBrick" || id == "OrangeBrick" || id == "Clinker") return "RedBrick"; if (id == "TanBrick") return "CreamBrick"; if (id == "CreamBrick") return "TanBrick"; if (id == "BlackBrick") return "Basalt"; if (b != id) return b == "" ? "Granite" : b; foreach (string s in new[] { "Chalk", "Granite", "Andesite", "Basalt", "Shale", "Phyllite", "Bauxite" }) if (id == s) return s + "Bricks"; return "Limestone"; }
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
        /// <summary>A round window with petals; y: its lowest point.</summary>
        void Rosette(Pen w, int cx2, int y, double r)
        {
            r = Max(1.5, (cx2 & 1) == 0 ? Round(r) : Round(r - 0.5) + 0.5); var o = new Win { r = r, h = (int)Round(r), head = 9, all = true, back = V(7, 4, 1, 1), glass = V(2, 1, 1, 1), G = G, B = M, M = T, T = T, T2 = S, step = Q == 0 ? new[] { 5, 5, 2, 2, -1, -1 } : Q == 1 ? new[] { 3, 1, -1 } : new[] { 0 }, mull = 2 };
            double rr = r; int n = r > V(26, 13, 9, 9) ? 12 : r > V(14, 8, 6, 6) ? 8 : 6; if (r > V(9, 5, 3, 3)) o.inside = Rose(r, n, V(1.3, 0.8, 0.55, 0.5), o.h); if (stained) { Stain(r, 1); o.stain = (u, yy) => { double v = yy + 0.5 - r, d = Sqrt(u * u + v * v) / rr; return d < 0.2 ? panes[2] : d < 0.55 ? panes[(int)(Atan2(u, v) / PI * n / 2 + n) & 1] : d < 0.72 ? panes[4] : panes[1]; }; }
            Put(w, cx2, y, o, t);
        }
        double V(double f, double h, double q, double m) => Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m;
        /// <summary>The colour of a tile: a counts along the eaves, e in from them.</summary>
        byte Tile(int a, int e)
        {
            int m = a0t; if (m == 0) return R; int p = V(64, 32, 16, 8); double v = e * Sqrt(1 + pitch * pitch); if (m == 1) return (int)(v / (p * 0.5)) % 3 == 1 ? R2 : R;
            double u = ((a % p) + p) % p + 0.5 - p / 2.0, w = v % p - p / 2.0; if (m == 3) { double z = ((v + Abs(u)) % (p * 0.75) + p) % (p * 0.75); return z < p * 0.2 ? R2 : R; }
            double d = Abs(u) + Abs(w); return d < p * 0.12 || d > p * 0.28 && d < p * 0.42 ? R2 : R;
        }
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
        /// <summary>Little columns with arches hanging on a wall.</summary>
        void Belt(Pen w, int x0, int x1, int y, int high)
        {
            int p = V(16, 8, 4, 2), len = x1 - x0, n = len / p; if (n < 1) return; int col = V(4, 2, 1, 1), a = x0 + (len - n * p) / 2, o = V(4, 2, 1, 1); double r = (p - col) / 2.0;
            for (int i = 0; i <= n; i++) { int x = a + i * p - col / 2, xa = Max(x0, x), xb = Min(x1, x + col); w.Box(xa, y, -o, xb, y + high, 0, T); if (Q == 0) { w.Box(Max(x0, x - 1), y + V(10, 5, 0, 0), -o - 1, Min(x1, x + col + 1), y + 13, 0, T); w.Box(Max(x0, x - 1), y + high - 14, -o - 1, Min(x1, x + col + 1), y + high - 10, 0, T); w.Box(Max(x0, x + 1), y - 4, -o + 1, Min(x1, x + col - 1), y, 0, T); } }
            if (Q > 2) { w.Box(x0, y + high - 1, -o, x1, y + high, 0, T); return; } int spring = high - V(3, 2, 1, 0) - Rise(2, r, ((p - col) & 1) == 0 ? 0.5 : 0); for (int i = 0; i < n; i++) for (int x = 0; x < p - col; x++) w.Box(a + i * p + col - col / 2 + x, y + spring + Rise(2, r, Abs(x + 0.5 - r)), -o, a + i * p + col - col / 2 + x + 1, y + high, 0, T); w.Box(x0, y + high, -o - V(1, 1, 0, 0), x1, y + high + V(3, 1, 1, 1), 0, T);
        }
        /// <summary>How far a place lies from the axis of a bay whose head is round or shaped like a keel.</summary>
        static double Bay(double u, double v, double r, bool keel) { if (v <= 0) return Abs(u); if (!keel) return Sqrt(u * u + v * v); double k = v / r; return Sqrt(u * u + Sq(v * (k < 0.7 ? 1 : 1 - (k - 0.7) * 0.42))) + (k > 0.75 ? Abs(u) * (k - 0.75) * 1.4 : 0); }
        /// <summary>A half column on a wall with a foot and a head.</summary>
        void Rib(Pen w, int cx2, int y0, int y1, int o, int r) { for (int x = -r; x < r; x++) for (int z = 0; z < r; z++) if (Sq(x + 0.5) + Sq(z + 0.5) < r * r) w.Box(cx2 / 2 + x, y0, -o - z - 1, cx2 / 2 + x + 1, y1, -o - z, T); w.Box(cx2 / 2 - r - 1, y0, -o - r - 1, cx2 / 2 + r + 1, y0 + V(6, 3, 1, 1), -o, T); w.Box(cx2 / 2 - r - 1, y1 - V(8, 4, 1, 1), -o - r - 1, cx2 / 2 + r + 1, y1, -o, T); }
        /// <summary>A ring of little keel-shaped gables at the foot of a drum.</summary>
        void Kokoshniks(double cx, double cz, int y, double r)
        {
            if (Q > 2 || r < V(16, 8, 5, 9)) return; int n = 8; double R1 = r + V(9, 5, 2, 1), half = PI * R1 / n * 0.98; int k = (int)R1 + 2; for (int x = (int)cx - k; x <= cx + k; x++) for (int z = (int)cz - k; z <= cz + k; z++) { double dx = x + 0.5 - cx, dz = z + 0.5 - cz, d = Sqrt(dx * dx + dz * dz); if (d > R1 || d < r - 1) continue; double an = Atan2(dx, -dz), f = 2 * PI / n, u = Abs(an - Round(an / f) * f) * R1; int top = Rise(6, half, Min(half, u)) + V(4, 2, 1, 1); bool face = d > R1 - V(2, 1, 1, 1); int edge = V(4, 2, 1, 1); g.Box(x, y - (int)(r * 0.5), z, x + 1, y + top, z + 1, S); if (face && top > edge) { g.Box(x, y + Max(0, Rise(6, half - edge, Min(half - edge, u)) + (u > half - edge ? -999 : 0)), z, x + 1, y + top, z + 1, T); } if (!face && top > 2) g.Box(x, y + top - V(2, 1, 1, 1), z, x + 1, y + top, z + 1, R); }
        }
        /// <summary>A tent: an eight-sided spire with rows of little windows, an onion on top.</summary>
        void Tent(double cx, double cz, int y, double r) { int h = (int)(r * 3.4 * tall); double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; Drum(g, cx, cz, y, y + V(4, 2, 1, 1), r + V(4, 2, 1, 1), 0, 8, T); y += V(4, 2, 1, 1); double neck = Max(V(7, 4, 2, 1), r * 0.2); int run = V(4, 2, 1, 1); Cap(g, cx, cz, y, h, 8, yy => Max(least, r + V(3, 2, 1, 0) - (r + V(3, 2, 1, 0) - neck) * (yy / run * run) / (double)h), V(6, 3, 2, 1), R, T, V(1.8, 1, 0.5, 0.4)); if (Q < 3) for (int k = 0; k < 2; k++) for (int s = 0; s < 4; s++) { int yy = (int)(h * (0.12 + k * 0.3)); double q = r - (r - neck) * yy / h; var w = g.At((int)Round(cx), 0, (int)Round(cz), s + 0); int wd = V(14, 7, 3, 1) - 2 * k, z = -(int)Round(q) - V(3, 2, 1, 1); wd = Max(2, wd / 2 * 2); int hh = V(18, 9, 4, 2); w.Box(-wd / 2, y + yy, z, wd / 2, y + yy + hh, z + V(16, 8, 3, 2), T); for (int i = 0; i <= wd / 2; i++) w.Box(-wd / 2 + i, y + yy + hh + i, z, wd / 2 - i, y + yy + hh + i + 1, z + V(16, 8, 3, 2), T); w.Box(-wd / 4, y + yy + V(4, 2, 1, 0), z, wd / 4, y + yy + hh - V(2, 1, 0, 0), z + V(4, 2, 1, 1), D == T ? F : D); } y += h; Drum(g, cx, cz, y, y + (int)(neck * 1.4), neck, 0, 0, S); y += (int)(neck * 1.4); Onion(cx, cz, y, neck * 1.5, (int)(neck * 3.6), 0, K, K); }
        void Planks(Plan p, int y0, int y1, int th, byte c) { int pw = V(9, 5, 3, 2); p.Fill(g, y0, y1, -(th - 1), 0, c); if (Q > 1) return; for (int x = p.X; x < p.X + p.W; x++) for (int z = p.Z; z < p.Z + p.D; z++) if (p.Far(x, z) == 0) { bool side = !p.In(x - 1, z) || !p.In(x + 1, z), front = !p.In(x, z - 1) || !p.In(x, z + 1); int s = side && !front ? z : x; if (side != front && ((s % pw) + pw) % pw == 0) g.Box(x, y0, z, x + 1, y1, z + 1, 0); } }
        /// <summary>A roof all round, leaning on what stands inside.</summary>
        void Skirt(Plan outer, Plan inner, int y, int ov, Func<int, int> lift, int th) { for (int x = outer.X; x < outer.X + outer.W; x++) for (int z = outer.Z; z < outer.Z + outer.D; z++) { int f = outer.Far(x, z), e = ov - f; if (e < 0 || inner.In(x, z)) continue; int tp = lift(e), lo = e > 0 ? Min(tp - th, lift(e - 1) - 1) : tp - th; g.Box(x, y + lo, z, x + 1, y + tp, z + 1, R); } }
        void Cone(double cx, double cz, int y, double r, int h) { int run = V(5, 3, 1, 1); Cap(g, cx, cz, y, h, 0, yy => Max(1, r * (1 - yy / run * run / (double)h)), V(5, 3, 2, 1), R); }
        void Hole(Pen w, int cx2, int cy, int r, int th) { double cx = cx2 / 2.0; int f = V(2, 1, 0, 0); for (int x = (int)cx - r - f - 1; x <= cx + r + f; x++) for (int y = cy - r - f - 1; y <= cy + r + f; y++) { double d = Sqrt(Sq(x + 0.5 - cx) + Sq(y + 0.5 - cy)); if (d <= r) { w.Box(x, y, 0, x + 1, y + 1, th, 0); w.Box(x, y, th / 2, x + 1, y + 1, th / 2 + 1, G); } else if (d <= r + f) w.Box(x, y, -1, x + 1, y + 1, 1, T); } }
        /// <summary>Open arches between little posts in the wall of the gallery.</summary>
        void Loggias(Plan p, int y0, int y1)
        {
            int pc = V(20, 10, 4, 2), col = V(4, 2, 1, 1), th = V(4, 2, 1, 1); double r = (pc - col) / 2.0; int high = y1 - y0; for (int x = p.X; x < p.X + p.W; x++) for (int z = p.Z; z < p.Z + p.D; z++) { int f = p.Far(x, z); if (f > 0 || f <= -th) continue; bool side = false, front = false; for (int k = 1; k <= th; k++) { side |= !p.In(x - k, z) || !p.In(x + k, z); front |= !p.In(x, z - k) || !p.In(x, z + k); } if (side && front) { g.Box(x, y0, z, x + 1, y1, z + 1, T); continue; } int s = side ? z : x, m = ((s + pc / 2) % pc + pc) % pc; if (m < col) { g.Box(x, y0, z, x + 1, y1, z + 1, T); continue; } int top = high - Rise(2, r, 0) - V(2, 1, 0, 0) + Rise(2, r, Abs(m - col + 0.5 - r)); if (Q > 2) continue; g.Box(x, y0 + Max(0, top), z, x + 1, y1, z + 1, T); }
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
    /// <summary>A roof of any shape: depth tells how many voxels a place lies in from the eaves, less than 0 no roof.</summary>
    static void RoofBy(Pen g, int x0, int z0, int x1, int z1, int y, Func<int, int, int> depth, Func<int, int> lift, int thick, byte c, Func<int, int, int, byte> paint = null)
    {
        for (int x = x0; x < x1; x++) for (int z = z0; z < z1;)
            {
                int e = depth(x, z), r = z + 1; if (e < 0) { z = r; continue; } byte q = paint == null ? c : paint(x, z, e); while (r < z1 && depth(x, r) == e && (paint == null || paint(x, r, e) == q)) r++;
                int t = lift(e), low = e > 0 ? Min(t - thick, lift(e - 1) - 1) : t - thick; g.Box(x, y + low, z, x + 1, y + t, r, q); z = r;
            }
    }
    /// <summary>The wall under a gable roof whose eaves stand out by over; w: the pen of the wall, n long.</summary>
    static void Under(Pen w, int n, int y, int over, Func<int, int> lift, int thick, int t, byte c) { for (int x = 0; x < n; x++) { int e = Min(x, n - 1 - x) + over; w.Box(x, y, 0, x + 1, y + lift(e) - thick, t, c); } }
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
