using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class OldHouseGenerator : IShapeGenerator
{
    public string Name => "Old House";
    public string DisplayName => Lang.L("Old houses: half-timbered, inns, cottages", "Старинные дома: фахверк, таверны, коттеджи");
    public string Description => Lang.L(
        "Half-timbered and country houses of many lands: inns, cottages, town houses, farmhouses, mills. Hollow, with floors and stairs, a player can walk in at full size. Everything can be changed separately: plan, storeys, frame, windows, roof, chimneys, additions. Sizes are in blocks of the full-size house, the scale makes a smaller model of it, drawn anew for few voxels.",
        "Фахверковые и сельские дома разных стран: таверны, коттеджи, городские дома, усадьбы, мельницы. Внутри этажи и лестницы, в полный рост можно войти. Всё меняется отдельно: план, этажи, каркас, окна, крыша, трубы, пристройки. Размеры — в блоках дома в полный рост, масштаб делает модель поменьше, нарисованную заново под малое число вокселей.");

    static readonly string[] Kinds = {
        "Inn|Inn with a tall hall|Таверна с высоким залом", "Cottage|White country cottage|Белый сельский домик", "Franconian|Franconian half-timbered house|Франконский фахверк", "Alsatian|Alsatian wine-grower's house|Эльзасский дом винодела",
        "Guild|Guild house with jettied storeys|Дом гильдии с нависающими этажами", "Town|Narrow town house|Узкий городской дом", "Flemish|Flemish brick house, stepped gable|Фламандский кирпичный со ступенчатым щипцом", "Saxon|Low Saxon farmhouse|Нижнесаксонский крестьянский дом",
        "BlackForest|Black Forest farmhouse|Шварцвальдский дом", "Lusatian|Lusatian house with wooden arches|Лужицкий дом с деревянными арками", "Norman|Norman thatched longhouse|Нормандский дом под соломой", "Basque|Basque house|Баскский дом",
        "Tudor|Tudor black-and-white house|Английский чёрно-белый дом", "Wealden|Kentish hall house|Кентский дом с залом", "Thatched|English thatched cottage|Английский коттедж под соломой", "Storybook|Storybook cottage|Сказочный коттедж",
        "Witch|Witch's crooked house|Кривой дом ведьмы", "Tower|Tower house|Дом-башня", "Danish|Danish village house|Датский деревенский дом", "Chalet|Bernese chalet|Бернское шале",
        "Engadine|Engadine house|Энгадинский дом", "Ottoman|Ottoman house|Османский дом", "Izba|Russian log house|Русская изба", "Market|Market hall on posts|Рыночный дом на столбах",
        "Gate|House over a gateway|Дом над воротами", "Mill|Watermill|Водяная мельница", "Smithy|Smithy|Кузница", "Barn|Barn|Амбар" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    const string Auto = "Auto|As the kind has it|Как у вида";
    static readonly string[] Plans = { Auto, "Front|Gable to the street|Щипцом к улице", "Side|Long side to the street|Длинной стороной к улице", "T|With a front gable|С выступом-щипцом", "L|L-shaped|Углом (Г)", "U|Two front wings|Два крыла вперёд", "Nave|Tall hall between two wings|Высокий зал между крыльями", "Farm|With side buildings|С пристройками", "Bays|Jettied ends, recessed middle|Нависающие края, середина глубже" };
    static readonly string[] Storeys = { Auto, "3|3 blocks|3 блока", "3.5|3.5 blocks|3,5 блока", "4|4 blocks|4 блока", "4.5|4.5 blocks|4,5 блока", "5|5 blocks|5 блоков", "6|6 blocks|6 блоков" };
    static readonly string[] Juts = { Auto, "None|None|Нет", "Small|Small|Небольшой", "Medium|Medium|Средний", "Large|Large|Большой" };
    static readonly string[] Unders = { Auto, "Joists|Beam ends|Концы балок", "Coving|Rounded coving|Округлый карниз", "Brackets|Curved brackets|Гнутые кронштейны", "Plain|Plain|Гладко" };
    static readonly string[] Skins = { Auto, "Plaster|Plaster|Штукатурка", "Timber|Timber frame|Фахверк", "Rubble|Rough stone|Дикий камень", "Ashlar|Cut stone|Тёсаный камень", "Brick|Brick|Кирпич", "Boards|Upright boards|Вертикальные доски", "Logs|Logs|Брёвна", "Shingles|Shingles|Гонт, чешуя" };
    static readonly string[] Grounds = { Auto, "Plaster|Plaster|Штукатурка", "Timber|Timber frame|Фахверк", "Rubble|Rough stone|Дикий камень", "Ashlar|Cut stone|Тёсаный камень", "Brick|Brick|Кирпич", "Boards|Upright boards|Вертикальные доски", "Logs|Logs|Брёвна", "Shingles|Shingles|Гонт, чешуя", "Open|Open, on posts|Открытый, на столбах", "Arches|Logs behind wooden arches|Брёвна за деревянными арками" };
    static readonly string[] Patterns = { Auto, "Posts|Posts only|Только стойки", "Braces|Posts and braces|Стойки и подкосы", "Crosses|Crosses|Кресты", "Man|\"Man\" figures|Фигура «Мужик»", "Curved|Curved braces|Гнутые подкосы", "Studs|Close studs|Частые стойки", "Herringbone|Herringbone|Ёлочка", "Quatrefoil|Four-leaved panels|Четырёхлистники", "Arched|Great arched braces|Большие дуги", "Grid|Square grid|Квадратная сетка", "Fans|Carved fans|Резные веера", "Diamonds|Diamonds|Ромбы", "Mixed|Mixed|Вперемешку" };
    static readonly string[] Fills = { Auto, "Plaster|Plaster|Штукатурка", "Brick|Brick|Кирпич", "Patterned|Brick in patterns|Кирпич узором" };
    static readonly string[] Shapes = { Auto, "Gable|Gable|Двускатная", "HalfHip|Half-hipped|Полувальмовая", "Hip|Hipped|Вальмовая", "Catslide|One side to the ground|Один скат почти до земли", "Gambrel|Broken slope|Ломаная", "Stepped|Stepped gables|Ступенчатые щипцы" };
    static readonly string[] Slopes = { Auto, "27|Low, 27°|Пологая, 27°", "35|35°|35°", "45|45°|45°", "53|53°|53°", "58|Steep, 58°|Крутая, 58°", "63|63°|63°", "71|Very steep, 71°|Очень крутая, 71°" };
    static readonly string[] Covers = { Auto, "Rows|Smooth rows|Гладкие ряды", "Shingles|Shingles|Гонт", "Tiles|Rounded tiles|Черепица «бобровый хвост»", "Pantiles|Wavy tiles|Волнистая черепица", "Slate|Slate|Сланец", "Thatch|Thatch|Солома", "Slabs|Stone slabs|Каменные плиты", "Boards|Boards|Доски" };
    static readonly string[] Orns = { Auto, "None|None|Нет", "Boards|Bargeboards|Ветровые доски", "Finial|Bargeboards and a finial|Ветровые доски и шпиль", "Horses|Crossed horse heads|Конские головы", "Carved|Carved boards|Резные доски" };
    static readonly string[] Dorms = { Auto, "None|None|Нет", "Gable|Gabled|С фронтоном", "Shed|Sloping|Наклонные", "Eyebrow|Eyebrow|Бровью", "Hip|Hipped|С вальмой", "Big|Large cross gables|Большие поперечные щипцы" };
    static readonly string[] Windows = { Auto, "Cross|Cross bars|С переплётом", "Lattice|Diamond panes|Ромбы в свинце", "Band|In rows|Рядами", "Tracery|Arched head with bars|С дугой и фрамугой", "Round|Round-topped|С полукруглым верхом", "Small|Small, rounded corners|Маленькие, углы скруглены", "Funnel|Deep funnels|Глубокие, воронкой", "Ogee|Pointed keel arch|Килевидная арка", "Carved|Carved casings|С резными наличниками" };
    static readonly string[] Shuts = { Auto, "None|None|Нет", "Louvre|Louvred|Жалюзийные", "Boards|Boarded|Дощатые", "Heart|With a heart|С сердечком", "Halves|Two colours|Двухцветные" };
    static readonly string[] Lights = { "Day|Clear glass|Прозрачные", "Lit|Lit windows|Светятся", "Dark|Dark glass|Тёмные", "Open|No glass|Без стёкол" };
    static readonly string[] Doors = { Auto, "Steps|Steps|Ступени", "Canopy|Canopy|Козырёк", "Porch|Porch on posts|Крыльцо на столбах", "Portal|Great arch and wide steps|Большая арка и широкая лестница", "Great|Great barn gate|Большие ворота", "Stair|Stair outside|Наружная лестница", "Recess|Recessed porch|Ниша-крыльцо" };
    static readonly string[] Chims = { Auto, "None|None|Нет", "Brick|Brick with pots|Кирпичная с горшками", "Stepped|Stepped, outside the wall|Уступами, снаружи стены", "Lantern|With a small roof|С домиком наверху", "Twisted|Carved Tudor stacks|Резные тюдоровские", "Crooked|Crooked|Кривая", "White|White plaster|Белёная" };
    static readonly string[] Towers = { Auto, "None|None|Нет", "Round|Round|Круглая", "Octagon|Eight-sided|Восьмигранная" };
    static readonly string[] Oriels = { Auto, "None|None|Нет", "Box|Box-shaped|Ящиком", "Facet|Three-sided|Гранёный", "Corner|Corner turret|Угловая башенка" };
    static readonly string[] Balcs = { Auto, "None|None|Нет", "Small|Small balcony|Балкончик", "Gallery|Gallery along the front|Галерея вдоль фасада" };
    static readonly string[] Annexes = { Auto, "None|None|Нет", "LeanTo|Lean-to|Под односкатной крышей", "Wing|Low side wing|Низкое боковое крыло", "Both|Both|И то и другое" };
    static readonly string[] Yards = { Auto, "None|Nothing|Ничего", "Lamps|Lanterns|Фонари", "Sign|Lanterns and a sign|Фонари и вывеска", "Yard|Also bench, barrels, firewood|Ещё скамья, бочки, дрова" };
    static readonly string[] Insides = { "Floors|Floors and stairs|Этажи и лестницы", "Rooms|Furnished|С мебелью", "Shell|Empty shell|Пустая коробка" };
    static readonly string[] WallNames = { Auto, "White|White|Белый", "Cream|Cream|Кремовый", "Sand|Sand|Песочный", "Ochre|Ochre|Охра", "Yellow|Yellow|Жёлтый", "Peach|Peach|Персиковый", "Rose|Rose|Розовый", "Red|Oxide red|Красный железный", "Green|Sage green|Шалфейный", "Blue|Pale blue|Голубой", "Deep|Deep blue|Синий", "Grey|Grey|Серый", "Dark|Dark grey|Тёмно-серый" };
    static readonly int[] WallRgb = { 0, 0xe9e6dd, 0xe3d8bd, 0xcdb68c, 0xc9973f, 0xdfb84e, 0xdfa57e, 0xcf9088, 0xa04a38, 0x9dab84, 0xa3bcc6, 0x4a6f96, 0xa9a69c, 0x5d5c5a };
    static readonly string[] WoodNames = { Auto, "Oak|Oak|Дуб", "Brown|Brown|Коричневый", "Dark|Dark brown|Тёмно-коричневый", "Black|Black|Чёрный", "Red|Ox-blood red|Красно-бурый", "Grey|Silver grey|Серебристо-серый", "Green|Green|Зелёный", "Blue|Blue|Синий", "White|White|Белый" };
    static readonly int[] WoodRgb = { 0, 0x846649, 0x66452b, 0x46301f, 0x2b2624, 0x74352a, 0x8d8778, 0x3f5f4a, 0x3d5873, 0xdedace };
    static readonly string[] RoofNames = { Auto, "Red|Red|Красная", "Terracotta|Terracotta|Терракотовая", "Brown|Brown|Коричневая", "Rust|Dark red|Тёмно-красная", "Green|Green|Зелёная", "Teal|Teal|Бирюзовая", "Blue|Blue|Синяя", "Slate|Slate grey|Серый сланец", "Black|Near black|Почти чёрная", "Violet|Violet|Фиолетовая", "Straw|Straw|Соломенная", "OldStraw|Old straw|Старая солома", "Stone|Grey stone|Серый камень" };
    static readonly int[] RoofRgb = { 0, 0x9c4a35, 0xb5673f, 0x6d4a34, 0x743529, 0x35885a, 0x358878, 0x40628c, 0x59606a, 0x35363c, 0x57456e, 0xc2a25c, 0x8f7b52, 0x8b8980 };
    static readonly string[] PaintNames = { Auto, "Green|Green|Зелёный", "Dark|Dark green|Тёмно-зелёный", "Red|Red|Красный", "Wine|Wine red|Бордовый", "Blue|Blue|Синий", "Sky|Light blue|Голубой", "Yellow|Yellow|Жёлтый", "White|White|Белый", "Brown|Brown|Коричневый", "Oak|Oak|Дуб", "Grey|Grey|Серый" };
    static readonly int[] PaintRgb = { 0, 0x35885a, 0x33533f, 0xa23a2c, 0x6d2a2c, 0x35588a, 0x7ba0b4, 0xd3a43c, 0xe6e2d8, 0x5f4029, 0x94713f, 0x7f807c };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Menu("scale", "Scale", "Масштаб", Scales), Menu("plan", "Plan", "План", Plans), Check("mirror", "Mirrored", "Зеркально", false),
        Slider("width", "Width, blocks (0: as the kind)", "Ширина, блоков (0 — как у вида)", 0, 0, 40), Slider("depth", "Depth, blocks (0: as the kind)", "Глубина, блоков (0 — как у вида)", 0, 0, 40),
        Slider("floors", "Storeys under the roof (0: as the kind)", "Этажей под крышей (0 — как у вида)", 0, 0, 6), Menu("storey", "Storey height", "Высота этажа", Storeys), Slider("row", "Houses in a row", "Домов в ряд", 1, 1, 6),
        Menu("ground", "Ground floor walls", "Стены первого этажа", Grounds), Menu("upper", "Upper walls", "Стены верхних этажей", Skins), Menu("gable", "Gable walls", "Стены щипца", Skins),
        Menu("pattern", "Timber frame", "Рисунок фахверка", Patterns), Menu("infill", "Between the timbers", "Между балками", Fills), Menu("jetty", "Upper floors stick out", "Вынос верхних этажей", Juts), Menu("under", "Under the overhang", "Под выносом", Unders),
        Menu("roof", "Roof", "Крыша", Shapes), Menu("slope", "Roof slope", "Уклон крыши", Slopes), Menu("cover", "Roof covering", "Покрытие крыши", Covers), Menu("ornament", "Gable ornament", "Украшение щипца", Orns), Menu("dormers", "Dormers", "Слуховые окна", Dorms),
        Menu("windows", "Windows", "Окна", Windows), Menu("shutters", "Shutters", "Ставни", Shuts), Menu("glass", "Glass", "Стёкла", Lights), Check("flowers", "Flower boxes", "Ящики с цветами", false),
        Menu("door", "Entrance", "Вход", Doors), Menu("chimney", "Chimneys", "Дымовые трубы", Chims), Menu("oriel", "Oriels", "Эркеры", Oriels), Menu("balcony", "Balconies", "Балконы", Balcs), Menu("tower", "Turret at the corner", "Башенка на углу", Towers), Menu("annex", "Side buildings", "Пристройки", Annexes), Menu("yard", "Around the house", "Возле дома", Yards, 2),
        Menu("wall", "Plaster colour", "Цвет штукатурки", WallNames), Menu("wood", "Timber colour", "Цвет балок", WoodNames), Menu("rooftop", "Roof colour", "Цвет крыши", RoofNames), Menu("paint", "Shutters and doors", "Цвет ставен и дверей", PaintNames),
        Slider("crooked", "Crooked, %", "Кривизна, %", 0, 0, 100), Menu("inside", "Inside", "Внутри", Insides), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(); int n = a["row"], x = 0, before = 0, crook = 0;
        long least = 0; for (int i = 0; i < n; i++) least += new House(a, pen, i, n).Least; GeneratorTools.CheckVoxelBudget(least);
        for (int i = 0; i < n; i++)
        {
            var h = new House(a, pen, i, n); int w = h.Wide; if (i == 0) crook = h.Crook; if (i > 0) x += before / 2 + w / 2 + h.Lane; before = w;
            h.Build(pen.At(x, 0, 0, 0, a.On("mirror")));
        }
        Lean(pen.S, crook, a["seed"]); if (a["scale"] > 0) Crumbs(pen.S, a["scale"] == 1 ? 200 : 60); if (a["glass"] != 3) Tight(pen.S, a["scale"] < 2 ? 3 : 2, 16 >> a["scale"]);
        GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }

    // ---- what a kind of house is made of; the numbers of the menus, 1 is the first after "as the kind has it" ----
    sealed class Look
    {
        public int Plan = 1, W = 8, D = 9, F = 2, Slope = 4, Shape = 1, Cover = 3, Ground = 2, Upper = 2, Gable = 2, Pat = 2, Fill = 1, Under = 1, Win = 1, Shut = 1, Door = 1, Dorm = 1, Chim = 2, Tower = 1, Oriel = 1, Balc = 1, Orn = 2, Yard = 1, Annex = 1, Win2, Broad, Arch, Trim = 1, Quoin, Last, Pat0, PatG; public bool Glazed;
        public double H = 3.5, H0, Foot = 0.5, Bay = 2.75, Over = 0.75, Verge = 0.625, Wing = 0.4, At = 0.5; public int Out = 2, More, Kick = 1, Crook, Sides = 15; public int[] Jut = { 0, 0, 0, 0, 0, 0, 0 };
        public int Wall = 0xe3d8bd, Wood = 0x5a3d28, Roof = 0x9c4a35, Paint = 0x33533f, Stone = 0x8f8a80, Brick = 0x9a5440, Frame = 0x6b4a30, Board = 0x7a5a3c, Leaf = 0x6b4a2e;
    }
    static Look Kind(int k)
    {
        switch (k)
        {
            case 0: return new Look { Arch = 1, Plan = 6, W = 18, D = 9, H = 3.75, Foot = 1, Slope = 1, Cover = 1, Pat = 1, Jut = new[] { 0, 10, 0, 0, 0, 0, 0 }, Under = 2, Win = 4, Win2 = 1, Broad = 8, Shut = 2, Door = 4, Dorm = 6, Chim = 3, Orn = 3, Yard = 4, Over = 1.2, Verge = 1, Kick = 0, Wall = 0xbec0b9, Wood = 0x846649, Roof = 0x35885a, Paint = 0x35885a, Stone = 0x8d8a7e, Frame = 0x846649, Board = 0xc19d66 };
            case 1: return new Look { Arch = 1, At = 0.14, Plan = 7, W = 13, D = 10, F = 2, H = 3.25, Foot = 1, Slope = 3, Cover = 1, Ground = 1, Upper = 1, Gable = 6, Win = 6, Door = 2, Dorm = 2, Chim = 4, Oriel = 2, Orn = 1, Over = 0.7, Verge = 0.75, Kick = 0, Wall = 0xbec0b9, Wood = 0x805f46, Roof = 0x358878, Paint = 0x71442f, Stone = 0x657177, Frame = 0x805f46, Board = 0x805f46, Brick = 0x977f5d };
            case 2: return new Look { Trim = 2, Arch = 2, W = 8, D = 10, F = 2, Slope = 5, Shape = 2, Pat = 5, Ground = 1, Jut = new[] { 0, 4, 0, 0, 0, 0, 0 }, Dorm = 3, Door = 1, Shut = 1, Wood = 0x74352a, Wall = 0xe6dcc2, Roof = 0x94472f, Foot = 1, Frame = 0xdcd6c8, Paint = 0x33533f, Stone = 0xb09a78 };
            case 3: return new Look { Arch = 1, PatG = 13, W = 8, D = 9, F = 3, Slope = 5, Shape = 2, Pat = 3, Ground = 4, Jut = new[] { 0, 4, 3, 0, 0, 0, 0 }, Shut = 4, Dorm = 3, Oriel = 4, Door = 1, Wall = 0xdfa57e, Wood = 0x5d3b27, Roof = 0xa2553a, Paint = 0x6d2a2c, Stone = 0xc09a80, Frame = 0xe6e0d2, H = 3.25, H0 = 3.5 };
            case 4: return new Look { Pat0 = 2, PatG = 3, Arch = 2, Glazed = true, W = 7, D = 9, F = 4, Slope = 6, Pat = 11, Fill = 3, Jut = new[] { 0, 5, 5, 5, 0, 0, 0 }, Sides = 1, Under = 3, Door = 1, Dorm = 3, H = 3.25, H0 = 4, Orn = 2, Ground = 2, Wood = 0x46301f, Roof = 0x9c4a35, Frame = 0xe0dac8, Paint = 0x33533f, Yard = 3 };
            case 5: return new Look { At = 0.3, Pat0 = 2, Glazed = true, W = 5, D = 8, F = 3, Slope = 6, Pat = 13, Jut = new[] { 0, 5, 4, 0, 0, 0, 0 }, Sides = 1, Door = 1, Dorm = 1, H = 3.25, Orn = 2, Wall = 0xe3d8bd, Wood = 0x4f3524, Yard = 3, Verge = 0.75 };
            case 6: return new Look { Arch = 2, Glazed = true, W = 6, D = 9, F = 2, Slope = 5, Shape = 6, Ground = 5, Upper = 5, Gable = 5, Cover = 4, Win = 1, Shut = 5, Door = 1, Dorm = 2, H = 3.75, Brick = 0x94523f, Roof = 0xa8573a, Paint = 0xa23a2c, Stone = 0xd8d0bc, Frame = 0xe9e4d8, Orn = 1, Over = 0.4, Verge = 0, Kick = 0, Bay = 2.4 };
            case 7: return new Look { Arch = 2, W = 10, D = 13, F = 1, H = 3.25, Slope = 4, Shape = 2, Cover = 6, Ground = 2, Gable = 6, Pat = 10, Fill = 2, Door = 5, Dorm = 1, Chim = 1, Orn = 4, Over = 1, Verge = 0.75, Wood = 0x3d2f26, Roof = 0x9a8455, Frame = 0xe9e4d8, Paint = 0x33533f, Board = 0x5e4632 };
            case 8: return new Look { W = 9, D = 11, F = 2, H = 3.25, Slope = 3, Shape = 2, Cover = 2, Ground = 1, Upper = 6, Gable = 6, Win = 3, Balc = 3, Door = 3, Dorm = 1, Chim = 7, Over = 2.5, Verge = 2.25, Kick = 0, Wall = 0xe6e1d2, Wood = 0x523725, Board = 0x6e4c31, Roof = 0x6f6353, Frame = 0xddd6c4, Paint = 0x33533f, Orn = 2 };
            case 9: return new Look { Arch = 2, Plan = 2, W = 11, D = 7, F = 2, H = 3.25, Slope = 5, Cover = 5, Ground = 10, Upper = 2, Gable = 8, Pat = 4, Dorm = 4, Door = 1, Shut = 1, Wood = 0x3f2c20, Wall = 0xe6e1d2, Roof = 0x59606a, Board = 0x6a4b33, Frame = 0xe9e4d8, Paint = 0x35588a, Stone = 0xa8a294, Orn = 1, Verge = 0.4 };
            case 10: return new Look { PatG = 2, Plan = 2, W = 13, D = 6, F = 1, H = 3.5, Bay = 2.5, Slope = 4, Shape = 2, Cover = 6, Ground = 2, Pat = 6, Dorm = 5, Door = 1, Chim = 2, Wall = 0xe9e2cf, Wood = 0x4b3423, Roof = 0x8f7b52, Frame = 0xe6e0d2, Paint = 0x7ba0b4, Over = 0.75, Verge = 0.6, Orn = 1, Foot = 0.75, Stone = 0xa58a6e };
            case 11: return new Look { Quoin = 1, W = 10, D = 8, F = 2, H = 3.5, Slope = 1, Shape = 4, Cover = 4, Ground = 1, Upper = 2, Pat = 6, Door = 7, Shut = 3, Balc = 2, Jut = new[] { 0, 3, 0, 0, 0, 0, 0 }, Sides = 1, Wall = 0xefece3, Wood = 0x8a2f26, Roof = 0xb5673f, Paint = 0x8a2f26, Frame = 0xefece3, Stone = 0xb09f86, Over = 1, Verge = 1, Orn = 2, Dorm = 1, Kick = 0, Chim = 7 };
            case 12: return new Look { Pat0 = 6, PatG = 7, Arch = 2, Plan = 5, W = 15, D = 6, F = 2, H = 3.5, Slope = 4, Cover = 7, Ground = 2, Pat = 13, Win = 2, Jut = new[] { 0, 5, 0, 0, 0, 0, 0 }, Sides = 1, Under = 2, Chim = 5, Door = 3, Orn = 3, Wood = 0x2b2624, Wall = 0xefece3, Roof = 0x7d7466, Frame = 0x3a322c, Paint = 0x5f4029, Dorm = 1, Out = 2, Stone = 0x9d9484 };
            case 13: return new Look { Arch = 2, Plan = 8, W = 14, D = 6, F = 2, H = 3.25, Slope = 4, Shape = 3, Cover = 3, Ground = 2, Pat = 6, Win = 2, Jut = new[] { 0, 8, 0, 0, 0, 0, 0 }, Sides = 1, Under = 1, Chim = 2, Door = 1, Wood = 0x7d7462, Wall = 0xd9b983, Roof = 0x8a4b36, Frame = 0x6d6250, Paint = 0x66452b, Dorm = 1, Orn = 1 };
            case 14: return new Look { Plan = 2, W = 12, D = 6, F = 1, H = 3.75, Slope = 4, Cover = 6, Ground = 1, Gable = 1, Win = 2, Dorm = 4, Door = 3, Chim = 3, Wall = 0xe9dfc6, Wood = 0x5a3d28, Roof = 0xb39655, Paint = 0x7ba0b4, Frame = 0xe9e4d8, Over = 1, Verge = 0.75, Orn = 1, Stone = 0xa79f8f, Crook = 6 };
            case 15: return new Look { Arch = 1, At = 0.36, Plan = 4, W = 9, D = 6, F = 1, H = 3.75, Slope = 5, Cover = 2, Ground = 1, Gable = 2, Pat = 5, Win = 2, Dorm = 4, Door = 1, Chim = 6, Tower = 2, Wall = 0xe0cfa8, Wood = 0x5a3d28, Roof = 0x6d4a34, Paint = 0x33533f, Frame = 0x6b4a30, Stone = 0x9a8f7f, Orn = 2, Crook = 22, Out = 3, Wing = 0.45 };
            case 16: return new Look { Arch = 4, W = 6, D = 6, F = 2, H = 3.5, Foot = 1.5, Slope = 7, Cover = 2, Ground = 3, Upper = 2, Gable = 6, Pat = 13, Win = 2, Jut = new[] { 0, 12, 0, 0, 0, 0, 0 }, Under = 3, Dorm = 2, Door = 1, Chim = 6, Oriel = 2, Orn = 3, Yard = 2, Wall = 0xa39b88, Wood = 0x3b2b23, Board = 0x4d3a2e, Roof = 0x57456e, Paint = 0x6d2a2c, Frame = 0x3b2b23, Stone = 0x74736f, Crook = 60, Over = 1 };
            case 17: return new Look { Arch = 1, At = 0.3, W = 6, D = 6, F = 4, H = 3.5, Slope = 6, Cover = 2, Ground = 3, Upper = 3, Gable = 2, Pat = 3, Jut = new[] { 0, 0, 0, 12, 0, 0, 0 }, Under = 3, Dorm = 1, Door = 6, Chim = 3, Annex = 2, Oriel = 1, Orn = 3, Wall = 0xe3d8bd, Wood = 0x5a3d28, Roof = 0x4d6076, Paint = 0xa23a2c, Stone = 0x8f8c84, Yard = 2, Win = 5 };
            case 18: return new Look { Plan = 3, W = 13, D = 6, F = 1, H = 3.25, Slope = 3, Cover = 6, Ground = 2, Gable = 6, Pat = 10, Out = 0, More = 1, Wing = 0.27, Dorm = 1, Door = 1, Chim = 7, Wall = 0xd9a13f, Wood = 0x2b2624, Roof = 0x9a8455, Frame = 0xefece3, Paint = 0x33533f, Orn = 1, Board = 0x2f2b28, Over = 0.75, Kick = 0 };
            case 19: return new Look { W = 10, D = 9, F = 3, H = 3, Slope = 1, Cover = 7, Ground = 1, Upper = 7, Gable = 7, Win = 3, Shut = 3, Balc = 3, Door = 1, Dorm = 1, Chim = 7, Over = 2, Verge = 2, Kick = 0, Wall = 0xefece3, Wood = 0x7a4e2c, Board = 0x99683c, Roof = 0x7a746b, Paint = 0xa23a2c, Frame = 0xefece3, Orn = 5, Yard = 4, Jut = new[] { 0, 4, 0, 0, 0, 0, 0 } };
            case 20: return new Look { Arch = 1, Quoin = 2, W = 9, D = 10, F = 3, H = 3.25, Slope = 1, Cover = 7, Ground = 1, Upper = 1, Gable = 1, Win = 7, Door = 5, Oriel = 3, Dorm = 1, Chim = 7, Over = 0.9, Verge = 0.9, Kick = 0, Wall = 0xefeadd, Wood = 0x7a5636, Roof = 0x8b8980, Stone = 0x9b978c, Paint = 0x7a5636, Frame = 0x7a5636, Orn = 1, Yard = 4 };
            case 21: return new Look { W = 9, D = 8, F = 2, H = 3.75, H0 = 3.5, Slope = 1, Shape = 3, Cover = 4, Ground = 3, Upper = 1, Win = 1, Jut = new[] { 0, 14, 0, 0, 0, 0, 0 }, Sides = 1, Under = 3, Door = 1, Dorm = 1, Chim = 7, Over = 1.4, Verge = 1.4, Kick = 0, Wall = 0xefece3, Wood = 0x5b3b26, Roof = 0xa75f42, Paint = 0x5b3b26, Frame = 0x5b3b26, Stone = 0xb2a48c, Bay = 1.7, Orn = 1, Oriel = 2 };
            case 22: return new Look { At = 0.3, W = 6, D = 9, F = 1, H = 3.5, Foot = 1.75, Slope = 3, Cover = 8, Ground = 7, Upper = 7, Gable = 6, Win = 9, Door = 6, Dorm = 1, Chim = 7, Over = 1, Verge = 1.1, Kick = 0, Wall = 0xe9e6dd, Wood = 0x8a5f38, Board = 0x99703f, Roof = 0x6b5540, Paint = 0x35588a, Frame = 0xefece3, Orn = 5, Bay = 1.75, Stone = 0x8f8a80 };
            case 23: return new Look { PatG = 8, Plan = 2, W = 10, D = 6, F = 2, H = 3.25, H0 = 4, Slope = 4, Shape = 2, Cover = 3, Ground = 9, Pat = 7, Win = 2, Door = 6, Chim = 1, Dorm = 2, Wall = 0xefece3, Wood = 0x33291f, Roof = 0x8a4b36, Frame = 0x3a322c, Jut = new[] { 0, 4, 0, 0, 0, 0, 0 }, Foot = 0.25, Orn = 3 };
            case 24: return new Look { Arch = 1, Plan = 2, W = 10, D = 6, F = 2, H = 3.5, H0 = 4.5, Slope = 4, Shape = 2, Cover = 3, Ground = 3, Pat = 3, Win = 2, Door = 8, Chim = 2, Dorm = 2, Wall = 0xd9b25c, Wood = 0x4b3423, Roof = 0x8a4b36, Jut = new[] { 0, 6, 0, 0, 0, 0, 0 }, Under = 3, Foot = 0.25, Oriel = 3, Stone = 0x9b978c };
            case 25: return new Look { Arch = 2, W = 8, D = 9, F = 2, H = 3.5, H0 = 3.75, Slope = 4, Cover = 2, Ground = 3, Upper = 2, Gable = 6, Pat = 2, Door = 1, Chim = 2, Dorm = 3, Wall = 0xe3d8bd, Wood = 0x5a3d28, Roof = 0x6d4a34, Paint = 0x5f4029, Yard = 4, Board = 0x7a5a3c };
            case 26: return new Look { At = 0.2, Plan = 2, W = 10, D = 6, F = 1, H = 4, Slope = 3, Cover = 5, Ground = 3, Gable = 6, Win = 1, Door = 1, Chim = 3, Dorm = 1, Wood = 0x4b3423, Roof = 0x4e5157, Stone = 0x8a867c, Paint = 0x3b2b23, Yard = 3, Board = 0x6b4c33, Foot = 0.25 };
            default: return new Look { W = 9, D = 12, F = 1, H = 5, Slope = 4, Cover = 6, Ground = 2, Gable = 6, Pat = 2, Door = 5, Chim = 1, Dorm = 1, Annex = 2, Win = 6, Wood = 0x4f3a28, Wall = 0xdccba6, Roof = 0x9a8455, Paint = 0x6b4a2e, Board = 0x6e5236, Orn = 4, Bay = 4, Foot = 0.5 };
        }
    }


    // ---- the parts a house is put together from ----
    sealed class Rect
    {
        public readonly int X0, Z0, X1, Z1;
        public Rect(int x0, int z0, int x1, int z1) { X0 = x0; Z0 = z0; X1 = x1; Z1 = z1; }
        public bool Has(int x, int z) => x >= X0 && x < X1 && z >= Z0 && z < Z1;
        public int Side(int s) => s == 0 ? Z0 : s == 1 ? X0 : s == 2 ? Z1 : X1;
        public int Long(int s) => (s & 1) == 0 ? X1 - X0 : Z1 - Z0;
        public Rect Grow(int front, int right, int back, int left) => new Rect(X0 - right, Z0 - front, X1 + left, Z1 + back);
        /// <summary>A pen on the wall of this side: x runs along it, z goes in.</summary>
        public Pen On(Pen g, int s) => g.At(s < 2 ? X0 : X1, 0, s == 0 || s == 3 ? Z0 : Z1, s);
        public double Dist(int x, int z) { double a = Max(0, Max(X0 - x, x - X1 + 1)), b = Max(0, Max(Z0 - z, z - Z1 + 1)); return Sqrt(a * a + b * b); }
    }
    // Sides: 0 front (-z), 1 -x (the right hand of the viewer), 2 back, 3 +x. Cut: bits of the sides which end inside another wing.
    sealed class Wing { public Rect G; public int F, Cut, From, Bay, Top; public bool Still; public Rect[] At; }
    sealed class Plane { public int Side, E; public int[] P, Row; public bool[] Lip; }
    sealed class Roof
    {
        public Rect R, I; public int Axis, T, Tb, Cover, Orn, Cut, Verge, Over, Slope, Shape, Sag, Bow, Peak = -9999, Lap, Front = -1; public bool Small, Flush, Porch; public int Base, Foot; public Roof On;
        public readonly bool[] Gab = new bool[4]; public readonly List<Plane> Planes = new List<Plane>(); public int[,] H; public byte[,] Pi;
        public int Top(int x, int z) => R.Has(x, z) ? H[x - R.X0, z - R.Z0] : -9999;
        public int Under(int x, int z) => R.Has(x, z) ? H[x - R.X0, z - R.Z0] - T : -9999;
        public int Up(int side, int x, int z) => side == 0 ? z - R.Z0 : side == 1 ? x - R.X0 : side == 2 ? R.Z1 - 1 - z : R.X1 - 1 - x;      // how far from the edge
        /// <summary>How far behind the front wall of a dormer.</summary>
        public int Up2(int x, int z) => Front == 0 ? z - I.Z0 : Front == 1 ? x - I.X0 : Front == 2 ? I.Z1 - 1 - z : I.X1 - 1 - x;
        public void Make()
        {
            int nx = R.X1 - R.X0, nz = R.Z1 - R.Z0, most = 1; H = new int[nx, nz]; Pi = new byte[nx, nz]; double mid = (Axis == 0 ? R.X0 + R.X1 : R.Z0 + R.Z1) / 2.0, half = (Axis == 0 ? nx : nz) / 2.0, wide = (Axis == 0 ? nz : nx) / 2.0;
            for (int x = R.X0; x < R.X1; x++)
                for (int z = R.Z0; z < R.Z1; z++)
                {
                    int best = int.MaxValue, pi = 0, up = 0;
                    for (int i = 0; i < Planes.Count; i++) { var p = Planes[i]; int e = Up(p.Side, x, z), h = p.E + p.P[Min(e, p.P.Length - 1)]; if (h < best) { best = h; pi = i; up = e; } }
                    double t = ((Axis == 0 ? x : z) + 0.5 - mid) / half;
                    if (Sag != 0) best -= (int)Round(Sag * (1 - t * t) * Min(1, up / (wide * 0.9)));            // the ridge hangs down in the middle
                    if (Bow != 0) best -= (int)Round(Bow * t * t);                                              // an eyebrow
                    H[x - R.X0, z - R.Z0] = best; Pi[x - R.X0, z - R.Z0] = (byte)pi; if (best > Peak) Peak = best; most = Max(most, up);
                }
        }
    }
    // An opening: X0..X1 along the wall, Y0..Y1. Kind: 0 window, 1 door, 2 great gate, 3 passage, 4 loading hatch.
    sealed class Open { public int X0, X1, Y0, Y1, Kind, Type, Shut; public bool Box; public double C => (X0 + X1) / 2.0; public int W => X1 - X0; }
    // A piece of wall. Every place of it has a colour C and is filled from the depth A to the depth E; less than 0 stands out of the wall.
    sealed class Face
    {
        public Pen G; public int Ox, Oz, L, H, Y0, Y1, Yt, Turn, K, E0, E1; public bool Attic, Gable, Low; public List<int[]> Posts; public Wing W; public Roof R; public int[] Lo; public byte[,] C; public sbyte[,] A, E; public readonly List<Open> O = new List<Open>();
        public int Cx0, Cy0, Cx1, Cy1; public bool Over;        // where may be drawn now; Over: on the openings too
        public void Clip(int x0, int y0, int x1, int y1) { Cx0 = Max(0, x0); Cy0 = Max(Y0, y0); Cx1 = Min(L, x1); Cy1 = Min(Y1, y1); }
        public void All() { Clip(0, Y0, L, Y1); Over = true; }
        public void Set(int s, int y, byte c, int from, int to) { if (s < Cx0 || y < Cy0 || s >= Cx1 || y >= Cy1) return; if (!Over && Holed(s, y)) return; C[s, y - Y0] = c; A[s, y - Y0] = (sbyte)from; E[s, y - Y0] = (sbyte)to; }
        public bool Holed(int s, int y) { foreach (var o in O) if (s >= o.X0 && s < o.X1 && y >= o.Y0 && y < o.Y1) return true; return false; }
        public void Box(int x0, int y0, int x1, int y1, byte c, int from, int to) { for (int s = Max(x0, Cx0); s < x1 && s < Cx1; s++) for (int y = Max(y0, Cy0); y < y1 && y < Cy1; y++) Set(s, y, c, from, to); }
    }

    sealed class House
    {
        readonly Args a; readonly Look l; readonly Pen ink; Pen g; readonly int Sc, B, seed, kind, index, count;
        int W, D, F, P, T, Fs, wallTop, crook; int[] Y, Out;
        readonly List<Wing> wings = new List<Wing>(); List<Rect>[] lv; readonly List<Roof> roofs = new List<Roof>(); readonly List<Face> faces = new List<Face>(); readonly List<int[]> busy = new List<int[]>();
        Wing main; Face front; Open entry; int plan; double Ha;
        byte wall, wall2, inner, stone, stone2, stone3, brick, brick2, joint, roof, roof2, roof3, ridge, board, board2, frame, glass, lead, door, door2, shut, shut2, iron, gold, floor, floor2, tone, tone2, plinth, plinth2, stoneLight; byte[] wood;

        public int Wide => W * B + 2 * Out[Min(F, Out.Length - 1)];
        public int Crook => crook;
        /// <summary>So many voxels there are at least: a street of palaces is refused before it is built.</summary>
        public long Least => (long)((double)W * D * B * B * ((a["inside"] == 2 ? 1 : F) * Fs + V(5, 3, 2, 1)) * 0.7 + 2.0 * (W + D) * B * (Y[F] - P) * T * 0.6);
        public int Lane => 2 * Round2(l.Over * B) + V(6, 3, 2, 1);
        static int Round2(double v) => (int)Round(v);
        /// <summary>A size chosen by hand for every scale: full, half, table, miniature.</summary>
        int V(int f, int h, int q, int m) => Sc == 0 ? f : Sc == 1 ? h : Sc == 2 ? q : m;
        /// <summary>Voxels of the full size at this scale, at least one.</summary>
        int U(double v) => Max(1, (int)Round(v * B / 16.0));
        double Dice(int n) => Hash(n, 7 + index * 13, seed * 31 + kind);
        int Pick(int n, int of) => (int)(Dice(n) * of) % of;

        public House(Args a, Pen ink, int index, int count)
        {
            this.a = a; this.ink = ink; this.index = index; this.count = count; kind = a["kind"]; l = Kind(kind); seed = a["seed"]; Sc = a["scale"]; B = V(16, 8, 4, 2);
            void Take(string id, ref int v) { if (a[id] > 0) v = a[id]; }
            Take("plan", ref l.Plan); Take("ground", ref l.Ground); Take("upper", ref l.Upper); Take("gable", ref l.Gable); Take("pattern", ref l.Pat); Take("infill", ref l.Fill); Take("under", ref l.Under); Take("slope", ref l.Slope); Take("cover", ref l.Cover);
            Take("ornament", ref l.Orn); Take("dormers", ref l.Dorm); Take("windows", ref l.Win); Take("shutters", ref l.Shut); Take("door", ref l.Door); Take("chimney", ref l.Chim); Take("oriel", ref l.Oriel); Take("balcony", ref l.Balc); Take("tower", ref l.Tower); Take("annex", ref l.Annex); Take("yard", ref l.Yard);
            if (a["roof"] > 0) l.Shape = a["roof"]; if (a["windows"] > 0) l.Win2 = 0;
            if (a["cover"] > 0 && a["cover"] != Kind(kind).Cover) l.Roof = l.Cover == 6 ? 0xb39655 : l.Cover == 7 ? 0x8b8980 : l.Cover == 5 ? 0x59606a : l.Cover == 8 ? 0x6b5540 : Kind(kind).Cover >= 5 ? 0x94472f : l.Roof;
            if (a["wall"] > 0) l.Wall = WallRgb[a["wall"]]; if (a["wood"] > 0) l.Wood = WoodRgb[a["wood"]]; if (a["rooftop"] > 0) l.Roof = RoofRgb[a["rooftop"]]; if (a["paint"] > 0) l.Paint = PaintRgb[a["paint"]];
            plan = l.Plan; bool same = plan == Kind(kind).Plan; if (!same) l.At = 0.5; W = a["width"] > 0 ? Max(4, a["width"]) : l.W; D = a["depth"] > 0 ? Max(4, a["depth"]) : l.D; F = a["floors"] > 0 ? a["floors"] : l.F; if (a["storey"] > 0) { l.H = new[] { 0, 3, 3.5, 4, 4.5, 5, 6 }[a["storey"]]; l.H0 = 0; }
            if (!same && a["width"] == 0) W = plan == 1 ? Min(W, 8) : plan == 6 ? Max(W, 16) : Max(W, plan == 5 || plan == 8 || plan == 7 ? 13 : 10); if (!same && a["depth"] == 0) D = plan == 1 ? Max(D, 8) : Min(D, 9);
            if (plan >= 5) W = Max(W, plan == 6 ? 12 : 10);
            // houses in a row differ
            if (count > 1)
            {
                int[] mix = { l.Wall, 0xe3d8bd, 0xa3bcc6, 0xdfb84e, 0xcf9088, 0x9dab84, 0xe9e6dd, 0xdfa57e };
                if (index > 0) { if (a["wall"] == 0) l.Wall = mix[(index * 3 + seed) % mix.Length]; if (a["floors"] == 0) F = Clamp(F + Pick(1, 3) - 1, 1, 6); if (a["width"] == 0) W = Max(4, W + Pick(2, 3) - 1); if (a["pattern"] == 0 && l.Pat > 1) l.Pat = new[] { 2, 3, 4, 5, 12, 13 }[Pick(3, 6)]; if (a["paint"] == 0) l.Paint = new[] { 0x33533f, 0x6d2a2c, 0x35588a, 0x5f4029 }[Pick(4, 4)]; if (a["wood"] == 0) l.Wood = new[] { 0x5a3d28, 0x46301f, 0x74352a, 0x66452b }[Pick(5, 4)]; }
                l.Over = Min(l.Over, 0.4);
            }
            if (plan >= 7) F = Max(2, F); // these plans live from their upper floor
            crook = Max(l.Crook, a["crooked"]); if (a["crooked"] > 0) crook = a["crooked"];
            // storeys
            P = l.Foot <= 0 ? 0 : Max(1, (int)Round(l.Foot * B)); T = V(8, 4, 2, 1); Fs = V(4, 2, 1, 1); Y = new int[10]; Out = new int[10]; Y[0] = P; double h0 = l.H0 > 0 ? l.H0 : l.H;
            for (int k = 0; k < 9; k++) Y[k + 1] = Y[k] + (int)Round((k == 0 ? h0 : l.H) * B);
            int j = a["jetty"], most = 0; foreach (int v in l.Jut) most = Max(most, v);
            for (int k = 1; k < 10; k++)
            {
                int step = j == 0 ? k < 7 ? l.Jut[k] : 0 : j == 1 ? 0 : j == 2 ? 4 : j == 3 ? 8 : 14;
                if (kind == 17 && a["floors"] > 0) step = k == F - 1 && F > 1 ? j == 0 ? most : step : 0;
                Out[k] = Out[k - 1] + (step == 0 || k >= F ? 0 : V(step, Max(1, step / 2), Max(1, step / 4), 1));
            }
            Ha = l.H * B * 0.9; wallTop = Y[F];
        }

        public void Build(Pen at)
        {
            g = at; Colours(); Plan(); Levels(); Way(); Dormers();
            foreach (var r in roofs) Gables(r);
            Openings();
            foreach (var f in faces) { Skin(f); Dress(f); }
            foreach (var f in faces) Raise(f);
            Jetties(); Floors(); Strips(); foreach (var f in strips) { Skin(f); Dress(f); Raise(f); }
            foreach (var r in roofs) Lay(r); Seal();
            foreach (var r in roofs) Ornament(r);
            Extras();
        }

        void Colours()
        {
            byte C(int rgb) => g.C(rgb);
            wall = C(l.Wall); wall2 = C(Tint(l.Wall, 0.93)); wood = new[] { C(l.Wood), C(Tint(l.Wood, 1.12)), C(Tint(l.Wood, 0.9)) }; inner = C(0xd3c9b4);
            stone = C(l.Stone); stone2 = C(Tint(l.Stone, 1.12)); stone3 = C(Tint(l.Stone, 0.84)); plinth = stone; plinth2 = stone2; brick = C(l.Brick); brick2 = C(Tint(l.Brick, 0.84)); joint = C(Blend(l.Brick, 0xc9c0ae, 0.42));
            roof = C(l.Roof); roof2 = C(Tint(l.Roof, 0.88)); roof3 = C(Tint(l.Roof, 1.13)); ridge = C(Tint(l.Roof, l.Cover == 6 ? 0.76 : 1.06)); board = C(l.Board); board2 = C(Tint(l.Board, 0.84)); stoneLight = C(Tint(l.Board, 1.12));
            frame = C(l.Frame); lead = C(0x4a4c4e); int gl = a["glass"]; glass = gl == 3 ? (byte)0 : C(gl == 1 ? 0xf3cf78 : gl == 2 ? 0x3c434a : 0x9fb3b8);
            door = C(l.Leaf); door2 = C(Tint(l.Leaf, 0.82)); shut = C(l.Paint); shut2 = C(l.Shut == 2 ? 0x94713f : l.Shut == 5 ? 0xe6e2d8 : Tint(l.Paint, 0.8)); iron = C(0x34373a); gold = C(0xc9a24a); floor = C(0x94693f); floor2 = C(0x7f5833);
            tone = C(kind == 4 ? 0xa23a2c : kind == 22 ? 0x35588a : Tint(l.Wall, 0.8)); tone2 = C(kind == 4 ? 0xc9a24a : 0xe6e2d8);
        }

        // ---- plan ----
        Wing Add(int x0, int z0, int x1, int z1, int f, int cut = 0, bool still = false)
        {
            var w = new Wing { G = new Rect(x0, z0, x1, z1), F = f, Cut = cut, Still = still, At = new Rect[f] };
            for (int k = 0; k < f; k++) { int o = still ? 0 : Out[k]; int J(int s) => (l.Sides >> s & 1) != 0 && (cut >> s & 1) == 0 ? o : 0; w.At[k] = w.G.Grow(J(0), J(1), J(2), J(3)); }
            wings.Add(w); return w;
        }
        // The slopes in steps, every row: along and up, by the number of the menu; 0 is a lean-to nearly flat.
        static readonly int[][][] Steps = {
            new[] { new[] { 8, 2 }, new[] { 4, 1 }, new[] { 4, 1 }, new[] { 4, 1 } }, new[] { new[] { 4, 2 }, new[] { 2, 1 }, new[] { 2, 1 }, new[] { 2, 1 } }, new[] { new[] { 3, 2 }, new[] { 3, 2 }, new[] { 2, 1, 1, 1 }, new[] { 2, 1, 1, 1 } }, new[] { new[] { 2, 2 }, new[] { 1, 1 }, new[] { 1, 1 }, new[] { 1, 1 } },
            new[] { new[] { 3, 4 }, new[] { 3, 4 }, new[] { 1, 1, 1, 1, 1, 2 }, new[] { 1, 1, 1, 1, 1, 2 } }, new[] { new[] { 2, 3 }, new[] { 2, 3 }, new[] { 1, 1, 1, 2 }, new[] { 1, 1, 1, 2 } }, new[] { new[] { 2, 4 }, new[] { 1, 2 }, new[] { 1, 2 }, new[] { 1, 2 } }, new[] { new[] { 2, 6 }, new[] { 1, 3 }, new[] { 1, 3 }, new[] { 1, 3 } } };
        static readonly double[] Tan = { 0.25, 0.5, 0.67, 1, 1.33, 1.5, 2, 3 };
        Plane Climb(int side, int slope, int kick, int size, int cover, int bend = 0)
        {
            var p = new Plane { Side = side, P = new int[size], Lip = new bool[size], Row = new int[size] }; var st = Steps[slope][Sc]; int thatch = cover == 6 && Sc == 0 ? 1 : 0;
            var first = new List<int>(); if (kick > 0 && slope > 3) first.AddRange(Sc == 0 ? slope > 4 ? new[] { 6, 3, 5, 3, 4, 3, 3, 3 } : new[] { 5, 3, 4, 3 } : Sc == 1 ? new[] { 3, 2, 2, 1, 2, 2 } : new[] { 2, 1 });
            for (int e = 0, y = 0, n = 0, i = 0; e < size; n++)
            {
                int run, up; if (2 * n < first.Count) { run = first[2 * n]; up = first[2 * n + 1]; } else { run = st[i]; up = st[i + 1]; i = (i + 2) % st.Length; }
                if (bend > 0 && y >= bend) { st = Steps[Max(1, Min(2, slope - 3))][Sc]; if (i >= st.Length) i = 0; run = st[i]; up = st[i + 1]; i = (i + 2) % st.Length; }
                if (thatch > 0 && run > 1 && up > 1) { // straw lies smooth: single voxels
                    for (int q = 0; q < run && e < size; q++, e++) { p.P[e] = y + (int)Ceiling((q + 1) * up / (double)run); p.Row[e] = n; p.Lip[e] = q == 0; } y += up; continue; }
                y += up; for (int q = 0; q < run && e < size; q++, e++) { p.P[e] = y; p.Lip[e] = q == 0; p.Row[e] = n; }
            }
            return p;
        }
        /// <summary>A roof over the walls I. axis 0: the ridge runs along x. lo, hi: tops of the walls on the first and the second eaves side; cut: bits of the sides which end in something else.</summary>
        Roof Cover(Rect I, int axis, int slope, int shape, int lo, int hi, int cut = 0, double over = -1, double verge = -1, int cover = 0, Roof on = null, int bow = 0)
        {
            var r = new Roof { I = I, Axis = axis, Slope = slope, Shape = shape, Cut = cut, Cover = cover > 0 ? cover : l.Cover, Orn = shape == 6 ? 1 : l.Orn, On = on, Small = on != null, Bow = bow };
            r.Over = Max(shape == 6 ? V(3, 2, 1, 1) : 1, (int)Round((over < 0 ? l.Over : over) * B)); r.Verge = shape == 6 ? 0 : Max(1, (int)Round((verge < 0 ? l.Verge : verge) * B));
            int s0 = axis == 0 ? 0 : 1, s1 = s0 + 2, g0 = axis == 0 ? 1 : 0, g1 = g0 + 2, rise = 0, kick = shape == 5 ? 0 : l.Kick, bend = shape == 5 ? (int)(l.H * B * 0.95) : 0, sl = shape == 5 ? Max(slope, 6) : slope;
            // the eaves of a steep roof end well above the ground
            if (!r.Small) foreach (int s in new[] { s0, s1 }) if ((cut >> s & 1) == 0) { var p = Climb(s, sl, kick, r.Over + 4, r.Cover, bend); while (r.Over > 1 && (s == s0 ? lo : hi) - p.P[r.Over] < P + V(12, 6, 3, 2)) r.Over--; }
            foreach (int q in new[] { 1, Steps[slope][Sc].Length - 1 }) rise = Max(rise, Steps[slope][Sc][q]); if (shape == 5) rise = Max(rise, Steps[Max(slope, 6)][Sc][1]);
            r.Tb = V(2, 1, 1, 1) + (slope > 5 ? V(slope == 7 ? 5 : 2, slope == 7 ? 2 : 1, 0, 0) : 0); r.T = Max(V(3, 2, 1, 1), rise + V(1, 0, 0, 0)) + (r.Cover == 6 ? V(6, 3, 1, 0) : 0) + r.Tb;
            int Ov(int s) => (cut >> s & 1) != 0 ? 0 : s == s0 || s == s1 || shape == 3 ? r.Over : r.Verge;
            r.R = I.Grow(Ov(0), Ov(1), Ov(2), Ov(3)); int size = Max(r.R.X1 - r.R.X0, r.R.Z1 - r.R.Z0) + 4;
            void Side(int s, int top) { if ((cut >> s & 1) != 0) return; var p = Climb(s, sl, kick, size, r.Cover, bend); p.E = top + r.T - p.P[r.Over]; r.Planes.Add(p); }
            Side(s0, lo); Side(s1, hi); if (r.Planes.Count == 0) Side(s0, lo);
            // hips
            int half = Min(I.Long(g0) / 2 + r.Over, size - 1); double high = r.Planes[0].P[half] - r.Planes[0].P[r.Over];
            foreach (int s in new[] { g0, g1 })
            {
                if ((cut >> s & 1) != 0) continue;
                if (shape == 3) { var p = Climb(s, sl, kick, size, r.Cover); p.E = Max(lo, hi) + r.T - p.P[r.Over]; r.Planes.Add(p); continue; }
                r.Gab[s] = true; if (shape != 2) continue;
                var q = Climb(s, slope, 0, size, r.Cover); q.E = Max(lo, hi) + r.T + (int)(high * 0.52); r.Planes.Add(q);
            }
            r.Lap = shape == 6 ? 0 : r.Orn >= 2 ? V(kind == 0 ? 7 : 4, kind == 0 ? 3 : 2, 1, 1) : 0;
            r.Sag = crook >= 15 && !r.Small && I.Long(s0) > V(60, 30, 15, 8) ? (int)Round(Min(0.9, crook / 60.0) * V(18, 9, 4, 1) * Min(1.5, I.Long(s0) / (8.0 * B))) : 0;
            r.Make(); roofs.Add(r); return r;
        }
        int Even(double blocks, int least) { int n = Max(least, (int)Round(blocks)); return (n & 1) == (W & 1) ? n : n + 1; }

        void Plan()
        {
            int w = W * B, d = D * B, x0 = -w / 2, x1 = x0 + w, top = Y[F], sh = l.Shape, sl = l.Slope; if (sh == 4 && plan > 3) sh = 1;
            Rect Up(Wing q) => q.At[q.F - 1]; Rect Over(params Wing[] all) { var o = Up(all[0]); foreach (var q in all) { var u = Up(q); o = new Rect(Min(o.X0, u.X0), Min(o.Z0, u.Z0), Max(o.X1, u.X1), Max(o.Z1, u.Z1)); } return o; }
            // one side of the roof comes further down over a low strip of the house
            Roof Main(Wing m, int axis, int cut = 0)
            {
                int s1 = axis == 0 ? 2 : 1; if (sh != 4 || F == 1 && l.Ground == 9) return Cover(Up(m), axis, sl, sh == 4 ? 1 : sh, top, top, cut);
                double hTop = top - Y[F - 1] - (F == 1 ? V(20, 10, 5, 2) : 0), strip = Min(0.34 * (axis == 0 ? d : w), hTop / Tan[sl]); int drop = (int)(strip * Tan[sl]);
                return axis == 0 ? Cover(Up(m), 0, sl, 1, top, top - drop, cut) : Cover(Up(m), 1, sl, 1, top - drop, top, cut);
            }
            switch (plan)
            {
                case 1: main = Add(x0, 0, x1, d, F); Main(main, 1); break;
                case 2: main = Add(x0, 0, x1, d, F); Main(main, 0); break;
                case 3:
                    {
                        main = Add(x0, 0, x1, d, F); Main(main, 0); int fw = Even(W * l.Wing, 3) * B, f = Min(9, F + l.More); var q = Add(-fw / 2, -l.Out * B, fw / 2, d / 2, f, 4); Under2(q, Y[f]); break;
                    }
                case 4:
                    {
                        main = Add(x0, 0, x1, d, F); Main(main, 0); int fw = Max(3, (int)Round(W * l.Wing)) * B; var q = Add(x0, -l.Out * B - (l.Out < 3 ? B : 0), x0 + fw, d / 2, F, 4); Under2(q, top); break;
                    }
                case 5:
                    {
                        main = Add(x0, 0, x1, d, F, 0, true); Main(main, 0); int fw = Max(3, (int)Round(W * 0.29)) * B; foreach (int s in new[] { 0, 1 }) { var q = Add(s == 0 ? x0 : x1 - fw, -l.Out * B, s == 0 ? x0 + fw : x1, d / 2, F, 4); Under2(q, top); }
                        break;
                    }
                case 6:
                    {
                        int nw = Even(W * 0.34, 4) * B, back = Max(1, D / 5) * B, rec = Max(1, D / 6) * B, f = Min(8, F + 1);
                        var p = Add(x0, 0, -nw / 2, d, F, 8); var q = Add(nw / 2, 0, x1, d, F, 2); main = Add(-nw / 2, rec, nw / 2, d + back, f, 0, true);
                        Cover(Up(p), 0, sl, sh == 6 ? 1 : sh, top, top, 8); Cover(Up(q), 0, sl, sh == 6 ? 1 : sh, top, top, 2); Cover(Up(main), 1, a["slope"] > 0 ? sl : 7, 1, Y[f], Y[f]); break;
                    }
                case 7:
                    {
                        // a gable house with one long slope, a wing and lean-tos around it
                        int mw = Max(4, (int)Round(W * 0.46)) * B, st = Max(1, (int)Round(W * 0.16)) * B, sw = Max(3, (int)Round(W * 0.36)) * B; x0 = -(mw + st) / 2; x1 = x0 + st + mw; F = Max(2, F);
                        main = Add(x0 + st, 0, x1, d, F); var aisle = Add(x0, 0, x0 + st, d, F - 1); int low = Max(Y[F - 1], top - (int)((Up(main).X0 - Up(aisle).X0) * Tan[sl])); Cover(Over(main, aisle), 1, sl, 1, low, top);
                        int wd = Max(3, (int)Round(D * 0.48)) * B, wz = d - wd - Max(0, D / 9) * B; var q = Add(x0 - sw, wz, x0, wz + wd, 1, 8); int lt = Y[1] - V(4, 2, 1, 0); Cover(q.G, 0, sl, 1, lt, lt, 8);
                        if (wz >= 3 * B) { var c = Add(x0 - Max(2, sw / B - 2) * B, B, x0, wz, 1, 8 | 4); Cover(c.G, 0, 0, 1, Y[1] - B, Y[1], 8 | 4, 0.4, 0.4); }
                        int lw = Max(2, (int)Round(W * 0.2)) * B; { var c = Add(x1, 2 * B, x1 + lw, d, 1, 2); int ls = Min(sl, 3); Cover(c.G, 1, ls, 1, Y[1], Y[1], 2, 0.6, 0.6); }
                        break;
                    }
                case 8:
                    {
                        int e = Max(3, (int)Round(W * 0.29)) * B; F = Max(2, F); main = Add(x0 + e, 0, x1 - e, d, F, 2 | 8, true); var ba = Add(x0, 0, x0 + e, d, F, 8); var bb = Add(x1 - e, 0, x1, d, F, 2);
                        var I = Over(ba, bb); if (sh == 4) sh = 1; Cover(I, 0, sl, sh, top, top); break;
                    }
            }
            Annexes(); Bays();
            int most = 0; foreach (var q in wings) most = Max(most, q.F); lv = new List<Rect>[most]; for (int k = 0; k < most; k++) { lv[k] = new List<Rect>(); foreach (var q in wings) if (q.F > k && q.From <= k) lv[k].Add(q.At[k]); }
        }
        /// <summary>The roof of a wing whose far end dies in the main roof: as steep as the main one, but never higher.</summary>
        void Under2(Wing q, int top)
        {
            var m = roofs[0]; int sl = l.Slope; Roof r = null;
            for (; sl > 0; sl--) { if (r != null) roofs.Remove(r); r = Cover(q.At[q.F - 1], 1, sl, l.Shape == 3 ? 3 : l.Shape == 2 ? 2 : 1, top, top, 4); if (r.Peak <= m.Peak) break; }
        }
        void Annexes()
        {
            if (plan > 5 || count > 1) return; int n = l.Annex; var b = main.G; int low = Y[1] - V(4, 2, 1, 0), side = plan == 4 ? 3 : 1; bool lean = n == 2 || n == 4, wing = n >= 3;
            void Wing2(int s) { int len = Clamp((int)Round(D * 0.55), 3, D - 1) * B, wide = Max(3, W / 3) * B, z = b.Z1 - len - (D > 6 ? B : 0); var q = s == 1 ? Add(b.X0 - wide, z, b.X0, z + len, 1, 8) : Add(b.X1, z, b.X1 + wide, z + len, 1, 2); Cover(q.G, 0, Min(l.Slope, 4), l.Shape == 6 ? 1 : l.Shape == 4 ? 1 : l.Shape, low, low, s == 1 ? 8 : 2); }
            void Lean(int s) { int len = Clamp((int)Round(D * 0.6), 3, D) * B, wide = (W > 5 ? 3 : 2) * B, z = b.Z0 + (b.Z1 - b.Z0 - len) / (2 * B) * B; var q = s == 1 ? Add(b.X0 - wide, z, b.X0, z + len, 1, 8) : Add(b.X1, z, b.X1 + wide, z + len, 1, 2); int t = Max(Y[0] + 2 * B, Y[1] - (int)(wide * 0.67) + (F > 1 ? V(6, 3, 1, 0) : -B)); Cover(q.G, 1, 2, 1, t, t, s == 1 ? 8 : 2, 0.5, 0.5); }
            if (wing) Wing2(side); if (lean) Lean(wing ? 4 - side : side);
        }

        // ---- walls: the outline of every storey ----
        bool In(int k, int x, int z) { if (k < 0 || k >= lv.Length) return false; foreach (var r in lv[k]) if (r.Has(x, z)) return true; return false; }
        /// <summary>The highest storey over a place counted from storey k without a gap: what hangs over a low wing does not belong to the wing.</summary>
        int Highest(int x, int z, int k) { while (In(k + 1, x, z)) k++; return k; }
        /// <summary>The roof over storey k at a place, not the roof of a storey which hangs over it.</summary>
        Roof Gov(int x, int z, int k)
        {
            k = Highest(x, z, k); int lid = int.MaxValue; for (int m = k + 2; m < lv.Length; m++) if (In(m, x, z)) { lid = Y[m]; break; } if (lid == int.MaxValue) return Gov(x, z);
            Roof best = null, least = null; bool own = false; int h = -9999, w = int.MaxValue; foreach (var r in roofs) if (!r.Small && r.I.Has(x, z)) { int u = r.Under(x, z); if (u <= lid && u > h) { h = u; best = r; } if (u < w) { w = u; least = r; } own |= !r.Porch; } return own ? best ?? least : null;
        }
        /// <summary>The storey right below a roof.</summary>
        int Below(Roof r, int x, int z) { int u = r.Under(x, z); for (int k = lv.Length - 1; k >= 0; k--) if (Y[k] < u && In(k, x, z)) return k; return Highest(x, z); }
        int Highest(int x, int z) { for (int k = lv.Length - 1; k >= 0; k--) if (In(k, x, z)) return k; return -1; }
        /// <summary>The roof over a place inside the walls.</summary>
        Roof Gov(int x, int z) { Roof best = null; bool own = false; int h = -9999; foreach (var r in roofs) if (!r.Small && r.I.Has(x, z)) { int u = r.Under(x, z); if (u > h) { h = u; best = r; } own |= !r.Porch; } return own ? best : null; } // the roof of a porch alone does not count

        void Levels()
        {
            for (int k = 0; k < lv.Length; k++)
            {
                if (k == 0 && l.Ground == 9) continue;
                var xs = new SortedSet<int>(); var zs = new SortedSet<int>(); foreach (var r in lv[k]) { xs.Add(r.X0); xs.Add(r.X1); zs.Add(r.Z0); zs.Add(r.Z1); }
                var X = new int[xs.Count]; var Z = new int[zs.Count]; xs.CopyTo(X); zs.CopyTo(Z); int kk = k;
                bool C(int i, int j) => i >= 0 && j >= 0 && i < X.Length - 1 && j < Z.Length - 1 && In(kk, X[i], Z[j]);
                bool Edge(int x, int z, int s) { foreach (var r in lv[kk]) if (((s & 1) == 0 ? (r.X0 == x || r.X1 == x) && r.Side(s) == z : (r.Z0 == z || r.Z1 == z) && r.Side(s) == x)) return true; return false; }
                for (int s = 0; s < 4; s++)
                {
                    bool ax = (s & 1) == 0; int m = ax ? Z.Length - 1 : X.Length - 1, n = ax ? X.Length - 1 : Z.Length - 1, o = s == 0 || s == 1 ? -1 : 1;
                    bool W(int i, int j) => ax ? C(i, j) && !C(i, j + o) : C(j, i) && !C(j + o, i);
                    bool N(int i, int j) => ax ? C(i, j + o) : C(j + o, i);
                    for (int j = 0; j < m; j++)
                        for (int i = 0; i < n; i++)
                        {
                            if (!W(i, j)) continue; int from = i, plane = ax ? Z[o < 0 ? j : j + 1] : X[o < 0 ? j : j + 1]; bool cut0 = from > 0 && W(from - 1, j);
                            while (i + 1 < n && W(i + 1, j) && !(ax ? Edge(X[i + 1], plane, s) : Edge(plane, Z[i + 1], s))) i++;
                            bool cut1 = i + 1 < n && W(i + 1, j); int p0 = ax ? X[from] : Z[from], p1 = ax ? X[i + 1] : Z[i + 1]; int e0 = cut0 ? 2 : N(from - 1, j) ? 1 : 0, e1 = cut1 ? 2 : N(i + 1, j) ? 1 : 0;
                            bool back = s == 1 || s == 2; int ox = ax ? s == 0 ? p0 : p1 : plane, oz = ax ? plane : s == 1 ? p1 : p0;
                            var f = new Face { G = g.At(ox, 0, oz, s), Ox = ox, Oz = oz, L = p1 - p0, Turn = s, K = k, E0 = back ? e1 : e0, E1 = back ? e0 : e1 }; Where(f, f.L / 2, 0, out int x, out int z);
                            Wing own = null; foreach (var v in wings) if (v.F > k && v.From <= k && v.At[k].Has(x, z) && (own == null || v.At[k].Side(s) == plane)) own = v; f.W = own; if (own == null) continue; if ((own.Cut >> s & 1) != 0 && own.At[k].Side(s) == plane && k > 0) { Where(f, f.L / 2, -2, out int bx, out int bz); if (own != main && main.G.Has(bx, bz)) continue; }
                            f.R = Gov(x, z, k); f.Y0 = k == 0 ? 0 : Y[k] - Fs; bool top = Highest(x, z, k) == k; f.Yt = top ? Y[k + 1] : Y[k + 1] - Fs; if (own.Bay > 0 && k == own.F - 1) f.Yt = own.Top; f.Gable = f.R != null && f.R.Gab[s] && f.R.I.Side(s) == plane; f.Y1 = top ? f.Gable ? Y[k + 1] : Y[k + 1] + (int)(3 * B) : Y[k + 1] - Fs; if (top && !f.Gable && f.R != null) for (int c = 0; c < f.L; c++) foreach (int d in new[] { 0, T - 1 }) { Where(f, c, d, out x, out z); if (f.R.I.Has(x, z)) f.Y1 = Max(f.Y1, f.R.Under(x, z)); } Sheet(f); faces.Add(f);
                        }
                }
            }
        }
        readonly List<Face> strips = new List<Face>();
        /// <summary>The wall of the house above a lower roof which leans against it.</summary>
        void Strips()
        {
            foreach (var v in wings) for (int s = 0; s < 4; s++)
                {
                    int k = v.F - 1, o = s + 2 & 3; if ((v.Cut >> s & 1) == 0 || v.Bay > 0 || v.From > 0 || k == 0 && l.Ground == 9) continue; var a0 = v.At[k];
                    foreach (var m in wings)
                    {
                        if (m == v || m.F <= k || m.From > k || m.Bay > 0) continue; var b = m.At[k]; if (a0.Side(s) != b.Side(o)) continue;
                        bool ax = (s & 1) == 0; int p0 = ax ? Max(a0.X0, b.X0) : Max(a0.Z0, b.Z0), p1 = ax ? Min(a0.X1, b.X1) : Min(a0.Z1, b.Z1), plane = b.Side(o); if (p1 <= p0) continue; int ox = ax ? o == 0 ? p0 : p1 : plane, oz = ax ? plane : o == 1 ? p1 : p0;
                        var f = new Face { G = g.At(ox, 0, oz, o), Ox = ox, Oz = oz, L = p1 - p0, Turn = o, K = k, E0 = 2, E1 = 2, W = m }; Where(f, f.L / 2, 0, out int x, out int z); f.R = Gov(x, z, k); f.Y0 = k == 0 ? 0 : Y[k] - Fs; bool top = Highest(x, z, k) == k; f.Yt = top ? Y[k + 1] : Y[k + 1] - Fs;
                        f.Gable = f.R != null && f.R.Gab[o] && f.R.I.Side(o) == plane; f.Y1 = top && !f.Gable ? Y[k + 1] + 3 * B : f.Yt; if (top && !f.Gable && f.R != null) for (int c = 0; c < f.L; c++) foreach (int d in new[] { 0, T - 1 }) { Where(f, c, d, out x, out z); if (f.R.I.Has(x, z)) f.Y1 = Max(f.Y1, f.R.Under(x, z)); } Sheet(f); bool any = false;
                        for (int i = 0; i < f.L; i++) { Where(f, i, -1, out x, out z); int under = -9999; foreach (var r in roofs) if (r.I.Has(x, z) && a0.Has(x, z)) under = Max(under, r.Under(x, z)); if (under < 0) { f.Lo[i] = f.Y1; continue; } f.Lo[i] = Clamp(under - V(4, 2, 1, 0), f.Y0, f.Y1); if (f.Lo[i] < f.Yt) any = true; }
                        if (any) strips.Add(f);
                    }
                }
        }
        void Sheet(Face f) { f.H = Max(1, f.Y1 - f.Y0); f.C = new byte[f.L, f.H]; f.A = new sbyte[f.L, f.H]; f.E = new sbyte[f.L, f.H]; f.Lo = new int[f.L]; for (int i = 0; i < f.L; i++) f.Lo[i] = f.Y0; f.All(); }
        /// <summary>The place in the house of s along a wall and d into it.</summary>
        static void Where(Face f, int s, int d, out int x, out int z) { switch (f.Turn) { case 0: x = f.Ox + s; z = f.Oz + d; break; case 1: x = f.Ox + d; z = f.Oz - 1 - s; break; case 2: x = f.Ox - 1 - s; z = f.Oz - 1 - d; break; default: x = f.Ox - 1 - d; z = f.Oz + s; break; } }

        // the wall under the slopes at the ends of a roof
        void Gables(Roof r)
        {
            for (int s = 0; s < 4; s++)
            {
                if (!r.Gab[s] && !(r.Small && s == r.Front)) continue; int low = 9999, n = r.I.Long(s); if (n < 1) continue; var f = new Face { G = r.I.On(g, s), Ox = s < 2 ? r.I.X0 : r.I.X1, Oz = s == 0 || s == 3 ? r.I.Z0 : r.I.Z1, L = n, Turn = s, K = 99, Attic = true, Gable = true, R = r }; f.Lo = new int[n];
                for (int i = 0; i < n; i++) { Where(f, i, 0, out int x, out int z); f.Lo[i] = r.Small ? r.On.Under(x, z) : r.Porch ? r.Base : Y[Below(r, x, z) + 1]; low = Min(low, f.Lo[i]); }
                f.Y0 = low; f.Yt = low; f.Y1 = r.Peak + V(20, 10, 5, 3); var lo = f.Lo; Sheet(f); f.Lo = lo; faces.Add(f);
            }
        }
        /// <summary>How high the wall goes at this place.</summary>
        int Limit(Face f, int s, int d)
        {
            Where(f, s, d, out int x, out int z);
            if (f.Attic) { if (f.R.Shape == 6) return StepTop(f, s); return f.R.Under(x, z); }
            if (s < 0 || s >= f.L) s = Clamp(s, 0, f.L - 1); Where(f, s, 0, out int x0, out int z0); int k = Highest(x0, z0, f.K); if (k > f.K) return Min(f.Y1, Y[f.K + 1] - Fs);
            var r = f.Gable ? f.R : Gov(x0, z0, f.K); return r == null ? f.W != null && f.W.Bay > 0 ? f.W.Top : Y[f.K + 1] : Min(f.Y1, r.Under(x, z));
        }
        int StepTop(Face f, int s)
        {
            int w = V(12, 6, 3, 1), i = Min(s, f.L - 1 - s), q = Min(i / w * w + w - 1, f.L / 2 - 1); Where(f, s < f.L / 2 ? q : f.L - 1 - q, T, out int x, out int z); return Min(f.Y1, f.R.Top(x, z) + V(7, 4, 2, 1));
        }

        // ---- dormers: small roofs which stand on the big ones ----
        static Rect Piece(Rect I, int s, int a0, int a1, int d0, int d1) => s == 0 ? new Rect(I.X0 + a0, I.Z0 + d0, I.X0 + a1, I.Z0 + d1) : s == 1 ? new Rect(I.X0 + d0, I.Z1 - a1, I.X0 + d1, I.Z1 - a0) : s == 2 ? new Rect(I.X1 - a1, I.Z1 - d1, I.X1 - a0, I.Z1 - d0) : new Rect(I.X1 - d1, I.Z0 + a0, I.X1 - d0, I.Z0 + a1);
        void Dormers()
        {
            int what = l.Dorm, n0 = roofs.Count; if (what == 1) return;
            for (int i = 0; i < n0; i++)
            {
                var r = roofs[i]; if (r.Planes.Count < 2 || r.Slope < 2 || r.Porch) continue; if (what == 6 && r.I.Has((main.G.X0 + main.G.X1) / 2, (main.G.Z0 + main.G.Z1) / 2) == false) continue; if (plan == 7 && r != roofs[0]) continue;
                foreach (var p in r.Planes.ToArray())
                {
                    int s = p.Side; if (((s & 1) == 0) != (r.Axis == 0) || plan == 7 && s != 1) continue; int len = r.I.Long(s), wallY = p.E + p.P[r.Over] - r.T; if (r.Peak - wallY < V(48, 24, 12, 6)) continue;
                    int deep = 0; { var m = Piece(r.I, s, len / 2, len / 2 + 1, 0, 1); int x = m.X0, z = m.Z0; while (r.R.Has(x, z) && r.Planes[r.Pi[x - r.R.X0, z - r.R.Z0]].Side == s) { deep++; if (s == 0) z++; else if (s == 1) x++; else if (s == 2) z--; else x--; } }
                    int bw = what == 6 ? Clamp((int)Round(len / (double)B * 0.55), 3, 7) * B : what == 4 ? V(76, 38, 18, 8) : what == 3 ? V(42, 20, 10, 4) : V(30, 16, 8, 4), n = what == 6 ? 1 : Min(4, (len - 2 * r.Verge) / (bw + (what == 4 ? V(24, 12, 6, 3) : V(34, 17, 8, 4)))); if (n < 1) continue;
                    if (what != 6 && l.Shape >= 2 && l.Shape <= 3) n = Max(1, Min(n, (len - 2 * B) / (bw + 2 * B)));
                    int d0 = what == 6 ? 0 : deep > V(60, 30, 15, 8) ? V(10, 5, 2, 1) : V(4, 2, 1, 0), yb = p.E + p.P[r.Over + d0], high = what == 3 ? V(20, 10, 5, 3) : what == 4 ? V(22, 11, 5, 3) : V(25, 13, 6, 3);
                    bool Blocked(int at, int wide) { for (int u = 0; u < 3; u++) for (int v = 0; v < 2; v++) { var e = Piece(r.I, s, at + u * (wide - 1) / 2, at + u * (wide - 1) / 2 + 1, d0 + v * deep / 3, d0 + v * deep / 3 + 1); int t0 = r.Top(e.X0, e.Z0); foreach (var q in roofs) if (q != r && q.On != r && q.Top(e.X0, e.Z0) > t0 - V(6, 3, 2, 1)) return true; } return false; }
                    var mids = new List<int>(); for (int k = 0; k < n; k++) mids.Add((int)Round(len * (k + 0.5) / n));
                    if (what != 6 && shO > 0 && s == front.Turn) // on both hands of the roof over the porch
                    {
                        Where(front, (entry.X0 + entry.X1) / 2, 0, out int px, out int pz); int pc = s == 0 ? px - r.I.X0 : s == 1 ? r.I.Z1 - pz : s == 2 ? r.I.X1 - px : pz - r.I.Z0; if (pc > 0 && pc < len && (Blocked(pc - 1, 2) || shTop > yb))
                        {
                            mids.Clear(); int gapW = V(14, 7, 3, 1), least = V(28, 14, 6, 4), e0 = l.Shape == 1 ? 0 : B, room = Max(pc, len - pc) - shW - shO - e0; if (bw + gapW > room) bw = (room - gapW) / 2 * 2; if (bw < least) continue;
                            foreach (int side in new[] { 0, 1 }) { int s0 = side == 0 ? e0 : pc + shW + shO, s1 = side == 0 ? pc - shW - shO : len - e0, m = Min(3, (s1 - s0) / (bw + gapW)); for (int k = 0; k < m; k++) mids.Add(side == 0 ? s0 + (int)Round((s1 - s0) * (k + 0.5) / m) : s1 - (int)Round((s1 - s0) * (m - 1 - k + 0.5) / m)); }
                        }
                    }
                    n = mids.Count; for (int k = 0; k < n; k++)
                    {
                        int c = mids[k], a0 = c - bw / 2; if (k >= n / 2 && n > 1 && mids[n - 1 - k] + c >= len - 2 && mids[n - 1 - k] + c <= len + 2) a0 = len - mids[n - 1 - k] - (bw - bw / 2); var I = Piece(r.I, s, a0, a0 + bw, d0, deep); int wt = what == 6 ? wallY + V(8, 4, 2, 1) : yb + high, back = 1 << (s + 2 & 3);
                        if (what == 6 && Sc < 3) I = Piece(r.I, s, a0, a0 + bw, 0, deep);
                        if (Blocked(a0, bw)) continue; Roof made = null;
                        if (what == 3 || what == 4) made = Cover(I, r.Axis, what == 4 ? 1 : r.Slope > 4 ? 1 : 0, 1, wt, wt, back, what == 4 ? 0.4 : 0.35, 0.25, 0, r, what == 4 ? Max(2, V(46, 23, 11, 5) * bw / V(76, 38, 18, 8)) : 0);
                        else
                        {
                            int sl = what == 6 ? Min(6, r.Slope) : Clamp(r.Slope, 3, 5);
                            for (; sl >= 2; sl--) { made = Cover(I, 1 - r.Axis, sl, what == 5 ? 3 : 1, wt, wt, back, what == 6 ? 0.8 : 0.35, what == 6 ? 0.8 : 0.4, 0, r); if (made.Peak <= r.Peak - V(5, 3, 1, 0)) break; roofs.Remove(made); made = null; }
                            if (made == null) continue;
                        }
                        made.Front = s; made.Flush = what == 6; if (what != 6 && made.Orn > 2) made.Orn = 2; if (what == 6 && made.Orn == 5) made.Orn = 2; if (made.Orn == 2 && what != 6) made.Lap = V(2, 1, 1, 1);
                    }
                }
            }
        }

        // ---- where windows and doors are ----
        static readonly int[][] WinW = { null, new[] { 18, 10, 4, 2 }, new[] { 28, 14, 6, 4 }, new[] { 38, 20, 10, 4 }, new[] { 38, 20, 10, 4 }, new[] { 16, 8, 4, 2 }, new[] { 14, 8, 4, 2 }, new[] { 10, 6, 2, 2 }, new[] { 50, 24, 12, 6 }, new[] { 14, 8, 4, 2 } };
        static readonly int[][] WinH = { null, new[] { 26, 13, 6, 3 }, new[] { 24, 12, 6, 3 }, new[] { 20, 10, 5, 2 }, new[] { 41, 20, 10, 4 }, new[] { 30, 15, 7, 3 }, new[] { 17, 9, 4, 2 }, new[] { 16, 8, 4, 2 }, new[] { 46, 23, 11, 5 }, new[] { 22, 11, 5, 3 } };
        static readonly int[][] WinY = { null, new[] { 16, 8, 4, 2 }, new[] { 17, 8, 4, 2 }, new[] { 19, 10, 5, 3 }, new[] { 10, 5, 2, 1 }, new[] { 14, 7, 4, 2 }, new[] { 18, 9, 5, 2 }, new[] { 20, 10, 5, 3 }, new[] { 6, 3, 2, 1 }, new[] { 17, 8, 4, 2 } };
        void Size(int type, bool framed, int high, out int w, out int h, out int sill)
        {
            w = WinW[type][Sc] + (type == 1 ? 2 * V(l.Broad / 2, l.Broad / 4, l.Broad / 8, 0) : 0); h = WinH[type][Sc]; sill = WinY[type][Sc]; int over = high - V(52, 26, 13, 7); if (kind == 21 && type == 1 && a["windows"] == 0) { w = V(14, 8, 4, 2); h = V(30, 15, 7, 3); sill = V(12, 6, 3, 1); }
            if (framed && l.Pat > 2 && l.Pat != 6 && l.Pat != 9 && type != 4 && type != 8) { sill = V(21, 11, 5, 2); h = Min(h, V(24, 12, 6, 3)); }
            if (over > 0) { sill += over / 3; h += over / 2; } h = Min(h, high - sill - V(8, 4, 2, 1)); if (Sc < 3 && (h & 1) != 0 && type != 6) h--;
        }
        int Type(Face f) => f.K == 0 || l.Win2 == 0 ? l.Win : l.Win2;

        /// <summary>Is something else in front of this place of a wall: a lower roof, a porch, a chimney?</summary>
        bool Taken(Face f, int x0, int x1, int y0, int y1)
        {
            if (f.E0 == 1 && x0 < V(8, 4, 2, 1) || f.E1 == 1 && x1 > f.L - V(8, 4, 2, 1)) return true;
            foreach (int s in new[] { x0, (x0 + x1) / 2, x1 - 1 }) foreach (int d in new[] { -V(3, 2, 1, 1), -V(9, 5, 3, 2) })
                {
                    Where(f, s, d, out int x, out int z);
                    foreach (var r in roofs) if (r != f.R && !(r.Small && f.R != null && f.R.On == r)) { int t = r.Top(x, z), u = r.I.Has(x, z) ? (r.Small ? r.On.Under(x, z) : r.Foot) : t - r.T; if (t > y0 && u < y1 && !(r.Small && r.On == f.R && !r.I.Has(x, z))) return true; }
                    foreach (var b in busy) if (x >= b[0] && x < b[3] && z >= b[2] && z < b[5] && y1 > b[1] && y0 < b[4]) return true;
                }
            return false;
        }
        bool Fits(Face f, int x0, int x1, int y0, int y1)
        {
            int side = f.W != null && f.W.Bay > 0 ? V(4, 2, 1, 1) : V(6, 3, 1, 1); if (x0 < side || x1 > f.L - side) return false; int m = f.W != null && f.W.Bay > 0 ? V(5, 3, 1, 1) : V(7, 4, 2, 1);
            foreach (int s in new[] { x0 - 1, x0, (x0 + x1) / 2, x1 - 1, x1 }) { if (s < 0 || s >= f.L) return false; if (y0 < f.Lo[s] || y1 + m > Limit(f, s, 0)) return false; }
            foreach (var o in f.O) if (x0 < o.X1 + V(4, 2, 1, 1) && x1 > o.X0 - V(4, 2, 1, 1) && y0 < o.Y1 + 2 && y1 > o.Y0 - 2) return false;
            return true;
        }
        int[] Spread(int len, int n, int w) { n = Max(0, n); var x = new int[n]; for (int i = 0; i < n; i++) { int j = Min(i, n - 1 - i); int p = (int)Round(len * (j + 0.5) / n - w / 2.0); x[i] = i == j ? p : len - p - w; } return x; }

        // the way in, before the windows: they keep out of its way
        void Way()
        {
            double low = 1e9; int turn = kind == 22 && plan == 1 && a["door"] == 0 ? 1 : 0; bool cot = kind == 1 && plan == 7;
            foreach (var f in faces)
            {
                if (f.Attic || f.K != 0 || f.Turn != turn || f.L < V(40, 20, 10, 5) || plan > 3 && f.W != main && !cot) continue; double q = Abs(f.Ox + f.L / 2.0) + f.Oz * 0.6 + (f.W == main || plan == 3 ? 0 : 200); if (cot && f.Ox >= main.G.X1) q = -1; if (q < low) { low = q; front = f; }
            }
            if (front == null) return;
            int way = kind == 24 && a["door"] == 0 ? 8 : l.Door, dw = V(18, 10, 4, 2), dh = V(37, 18, 9, 4), sill = P; if (way == 6 && P < V(20, 10, 5, 3) && F > 1) foreach (var f in faces) if (f.K == 1 && !f.Attic && f.Turn == turn && f.W == front.W && f.L >= V(56, 28, 14, 7)) { front = f; sill = Y[1]; break; }
            int high = Y[front.K + 1] - Fs - sill, c = (int)Round(front.L * l.At / 2) * 2, k = 1;
            if (way == 8 || way == 5) { dw = Min(V(60, 30, 14, 6), front.L - V(28, 14, 8, 4)); dh = Min(V(60, 30, 14, 6), high - V(6, 3, 1, 1)); k = way == 8 ? 3 : 2; if (kind == 20) { dw = Min(dw, V(44, 22, 10, 6)); dh = Min(dh, V(44, 22, 11, 5)); } }
            if (way == 4) { dw = V(30, 14, 6, 4); dh = V(44, 22, 11, 5); } if (way == 7) { dw = Min(V(60, 30, 14, 8), front.L - V(28, 14, 6, 3)) / 2 * 2; dh = V(44, 22, 11, 5); k = 3; }
            dh = Min(dh, high - V(5, 3, 1, 1)); dw += dw & 1; if (front.L < 6 * B && way < 4 && l.At != 0.5) c = Clamp(c, dw, front.L - dw);
            { int rim = dw / 2 + V(12, 6, 3, 1); if (front.L >= 2 * rim) c = Clamp(c, rim, front.L - rim); }
            entry = new Open { X0 = c - dw / 2, X1 = c - dw / 2 + dw, Y0 = way == 8 ? 0 : sill, Y1 = sill + dh, Kind = k, Type = l.Arch }; front.O.Add(entry);
            if (way == 8)
            {
                foreach (var f in faces) { int w0 = f.Ox - front.Ox - entry.X1; if (f.K == 0 && !f.Attic && f.Turn == 2 && w0 >= T && w0 + dw <= f.L - T && (far == null || f.Oz > far.Oz)) far = f; }
                if (far != null) far.O.Add(new Open { X0 = far.Ox - front.Ox - entry.X1, X1 = far.Ox - front.Ox - entry.X0, Y0 = 0, Y1 = entry.Y1, Kind = 3, Type = l.Arch }); else { l.Door = 5; entry.Kind = 2; entry.Y0 = sill; }
            }
            // the roof over the entrance: half its width, its depth and the height of its eaves are kept for the posts
            if (way == 2) { shW = dw / 2 + V(kind == 1 ? 9 : 12, kind == 1 ? 5 : 6, 3, 1); shD = V(24, 12, 6, 3); shY = entry.Y1 + V(8, 4, 2, 1); if (kind == 1) Block(front, c - shW, c + shW, shY, shY + V(14, 7, 4, 2), shD); else Shelter(front, c - shW, c + shW, shY, shD, l.Slope > 4 ? 4 : 3); }
            if (way == 3) { shW = dw / 2 + V(20, 10, 5, 2); shD = V(30, 15, 7, 3); shY = entry.Y1 + V(6, 3, 1, 1); Shelter(front, c - shW, c + shW, shY, shD, Clamp(l.Slope, 2, 4)); }
            if (way == 6) { shW = dw / 2 + V(9, 5, 2, 1); shD = V(24, 12, 6, 3); shY = entry.Y1 + V(8, 4, 2, 1); Shelter(front, c - shW, c + shW, shY, shD, 3); }
        }
        int shW, shD, shY, shO, shTop; Face far; // the wall at the other end of the way through
        /// <summary>A little roof before a wall, made like the big ones. Where the wall ends under the eaves it runs on into the main roof.</summary>
        void Shelter(Face f, int s0, int s1, int y, int dp, int slope)
        {
            int deep = 0; Roof r = null; for (int pass = 0; pass < 2; pass++)
            {
                Where(f, s0, -dp, out int ax, out int az); Where(f, s1 - 1, deep - 1, out int bx, out int bz); if (r != null) roofs.Remove(r); int back = f.Turn + 2 & 3; double ov = Sc == 0 ? 0.3 : Sc == 1 ? 0.27 : 0.25;
                r = Cover(new Rect(Min(ax, bx), Min(az, bz), Max(ax, bx) + 1, Max(az, bz) + 1), (f.Turn & 1) == 0 ? 1 : 0, slope, 1, y, y, 1 << back, ov, ov); r.Porch = true; r.Base = y; shO = r.Over; shTop = r.Peak; if (r.Orn != 5) r.Orn = Min(r.Orn, 2); if (r.Orn == 5) r.Lap = V(3, 2, 1, 1); if (pass > 0) break;
                Where(f, (s0 + s1) / 2, 0, out int x0, out int z0); if (f.Gable || Highest(x0, z0, f.K) > f.K || r.Peak <= Y[f.K + 1]) break; for (deep = 1; deep < D * B / 2; deep++) { Where(f, (s0 + s1) / 2, deep, out int x, out int z); int u = -9999; foreach (var q in roofs) if (!q.Porch && !q.Small) u = Max(u, q.Under(x, z)); if (u > r.Peak) break; } deep += 2;
            }
        }

        void Openings()
        {
            foreach (var f in faces) if (f.K == 0 && !f.Attic && kind == 21 && a["ground"] == 0) { f.Low = true; }
            Hang();
            foreach (var f in faces)
            {
                if (f.Attic) { Attic(f); continue; }
                bool framed = (f.K == 0 ? l.Ground : l.Upper) == 2; int type = Type(f), floor = f.K == 0 ? P : Y[f.K], high = Y[f.K + 1] - Fs - floor; if (f.W != null && f.W.Bay > 0) high = Min(high, f.W.Top - floor + V(3, 1, 1, 0)); if (f.K == 0 && l.Ground == 10 && Sc < 3) type = 3;
                if (kind == 0 && a["windows"] == 0 && f.K == 1 && f.Gable && f.L > 7 * B) type = 8; if (f.Low) type = 6;
                Size(type, framed, high, out int w, out int h, out int sill); bool shut = l.Shut > 1 && type != 8 && type != 4 && type != 7 && !(f.K == 0 && kind == 4);
                double gap = type == 1 || type >= 5 && type != 8 ? Max(l.Bay * B, w + (shut ? w : 0) + (kind == 21 || type == 9 ? V(13, 6, 3, 1) : V(20, 10, 5, 2))) : w + (shut ? w * 0.8 : 0) + V(34, 17, 8, 3); if (type == 8) gap = f.L; if (f.Low) gap = 3.4 * B; if (kind == 27) gap = 5 * B;
                int n = (int)((f.L - V(8, 4, 2, 1)) / gap);  bool odd = f == front && Abs(l.At - 0.5) < 0.01; if (type == 3) { gap -= V(14, 7, 3, 1); n = (int)((f.L - V(8, 4, 2, 1)) / gap); } if (n == 0 && f.L >= w + (f.W != null && f.W.Bay > 0 ? V(8, 4, 2, 2) : V(16, 8, 4, 2))) n = 1; if (odd && (n & 1) == 0) n--; if (f == front && n < 1) n = 1; n = Max(0, n); if (f != front) foreach (var o in f.O) if (o.Kind == 1 && Abs(o.C - f.L / 2.0) < 3 && (n & 1) == 1) { if ((n + 1) * (w + (shut ? w : 0) + V(16, 8, 4, 2)) <= f.L) n++; else if ((n + 1) * (w + V(16, 8, 4, 2)) <= f.L) { n++; shut = false; } else n--; break; }
                if (kind == 1 && f.K == 0 && f.W == main && f.Turn == 0 && a["windows"] == 0 && f != front) { type = 5; w = V(26, 14, 6, 4); h = V(35, 17, 8, 5); sill = V(5, 3, 1, 1); n = 1; shut = false; }
                if (type == 8 && f == front && entry.Y0 < Y[f.K + 1]) { type = 1; Size(type, framed, high, out w, out h, out sill); gap = Max(l.Bay * B, w + V(20, 10, 5, 2)); n = 1; }
                // beside a door in the middle there is a window on either hand
                if (odd && n == 1 && entry.Y0 < Y[f.K + 1] && type != 8) { int half = entry.X0 - V(4, 2, 1, 1); if (shO > 0 && shY < floor + sill + h + V(12, 6, 3, 2)) half = Min(half, f.L / 2 - shW - shO - V(1, 1, 0, 0)); if (half < w + V(12, 6, 3, 2)) w = Max(V(12, 6, 4, 2), (half - V(12, 6, 3, 2)) / 2 * 2); if (half < w + V(8, 4, 2, 1)) continue; int m = Max(1, (int)(half / gap)); foreach (int x in Spread(half, m, w)) { if (shut && (!Leaves(f, x, w, floor + sill, h) || !Leaves(f, f.L - x - w, w, floor + sill, h))) shut = false; Try(f, x, w, floor + sill, h, type, shut, f.K); Try(f, f.L - x - w, w, floor + sill, h, type, shut, f.K); } continue; }
                if (f == front && !odd && entry.Y0 < Y[f.K + 1]) // a door at one end
                {
                    if (kind == 5 && a["windows"] == 0 && f.K == 0) { Size(4, framed, high, out w, out h, out sill); type = 4; shut = false; }
                    foreach (int side in new[] { 0, 1 }) { int s0 = side == 0 ? 0 : entry.X1 + V(4, 2, 1, 1), s1 = side == 0 ? entry.X0 - V(4, 2, 1, 1) : f.L; if (s1 - s0 < w + V(12, 6, 3, 2)) continue; int m = Max(1, (int)((s1 - s0) / gap)); foreach (int x in Spread(s1 - s0, m, w)) Try(f, s0 + x, w, floor + sill, h, type, shut, f.K); }
                    continue;
                }
                Row(f, Spread(f.L, n, w), w, floor + sill, h, type, shut);
                if (type == 8) { int w2 = WinW[1][Sc] + 2 * V(l.Broad / 2, l.Broad / 4, l.Broad / 8, 0), rest = (f.L - w) / 2; foreach (int x in Spread(rest - V(12, 6, 3, 1), 1, w2)) foreach (int m in new[] { x, f.L - x - w2 }) Try(f, m, w2, floor + V(16, 8, 4, 2), V(26, 13, 6, 3), 1, l.Shut > 1, f.K); }
            }
        }
        /// <summary>A row of windows. When something stands before one, it and its fellow on the other hand move aside; one in the middle becomes two.</summary>
        void Row(Face f, int[] xs, int w, int y, int h, int type, bool shut)
        {
            int n = xs.Length, m = V(10, 5, 2, 1), st = V(2, 1, 1, 1); if (shut && n == 2 && !(Leaves(f, xs[0], w, y, h) && Leaves(f, xs[1], w, y, h))) { bool found = false; for (int x = xs[0] + 1; x + w + w / 2 + V(4, 2, 1, 1) < f.L / 2 && !found; x++) if (Leaves(f, x, w, y, h) && Leaves(f, f.L - x - w, w, y, h)) { found = true; xs = new[] { x, f.L - x - w }; } shut = found; } bool Free(int x) => Fits(f, x, x + w, y, y + h) && !Taken(f, x, x + w, y, y + h);
            bool Lone(int x) { foreach (var o in f.O) if (x < o.X1 + m && x + w > o.X0 - m && y < o.Y1 && y + h > o.Y0) return false; return Free(x); }
            for (int i = 0; i <= n - 1 - i; i++)
            {
                int j = n - 1 - i, x = xs[i]; if (i == j)
                {
                    if (Free(x) || n > 1) { Try(f, x, w, y, h, type, shut, f.K); continue; }
                    for (int d = m / 2; f.L / 2 - d - w > 0; d += st) { int p = f.L / 2 - d - w, q = f.L - p - w; if (!Lone(p) || !Lone(q)) continue; Try(f, p, w, y, h, type, false, f.K); Try(f, q, w, y, h, type, false, f.K); break; }
                    continue;
                }
                int most = (xs[1] - xs[0]) / 2; if (Free(x) || Free(xs[j])) { Try(f, x, w, y, h, type, shut, f.K); Try(f, xs[j], w, y, h, type, shut, f.K); continue; }
                for (int d = st; d <= most; d += st) { int p = x - d; if (!Lone(p) || !Lone(f.L - p - w)) { p = x + d; if (p + w > f.L / 2 || !Lone(p) || !Lone(f.L - p - w)) continue; } Try(f, p, w, y, h, type, false, f.K); Try(f, f.L - p - w, w, y, h, type, false, f.K); break; }
            }
        }
        /// <summary>Is there room for the open shutters on both hands of a window?</summary>
        bool Leaves(Face f, int x, int w, int y, int h) { int sw = w / 2 + V(2, 1, 0, 0); return Fits(f, x - sw - 1, x + w + sw + 1, y, y + h) && !Taken(f, x - sw, x + w + sw, y, y + h); }
        void Try(Face f, int x, int w, int y, int h, int type, bool shut, int k)
        {
            if (h < V(8, 4, 2, 1)) return; if (shut && !Leaves(f, x, w, y, h)) shut = false;
            if (!Fits(f, x, x + w, y, y + h) || Taken(f, x, x + w, y, y + h)) return; f.O.Add(new Open { X0 = x, X1 = x + w, Y0 = y, Y1 = y + h, Type = type, Shut = shut ? l.Shut : 0 });
        }
        // windows under the slopes, storey by storey as many as there is room for
        void Attic(Face f)
        {
            if (f.R.Porch) return;
            if (kind == 22 && f.R.Small == false && a["windows"] == 0) { int w0 = V(12, 6, 4, 2), y = f.Y0 + V(18, 9, 4, 2); Try(f, f.L / 2 - w0 / 2, w0, y, V(18, 9, 4, 2), 9, false, 9); return; }
            int type = l.Win2 > 0 ? l.Win2 : l.Win == 4 || l.Win == 8 ? 1 : l.Win; if (f.R.Small)
            {
                if (f.Turn != f.R.Front) return; int s0 = f.L / 2; int lo = 0; Where(f, s0, 0, out int x0, out int z0); lo = f.R.On.Top(x0, z0) + V(4, 2, 1, 0); int hi = Limit(f, s0, 0);
                if (!f.R.Flush) { int w1 = f.R.Bow > 0 ? V(20, 10, 4, 2) : l.Dorm == 3 ? V(28, 14, 6, 2) : V(14, 8, 4, 2), h1 = f.R.Bow > 0 ? V(12, 6, 3, 2) : l.Dorm == 3 ? V(13, 6, 3, 2) : V(17, 9, 4, 2); type = type == 7 || type == 4 ? 1 : type; if (type == 3 && l.Dorm != 3 || type == 9) type = 1; h1 = Min(h1, hi - lo - V(3, 2, 1, 0)); if (h1 >= V(6, 3, 2, 1)) f.O.Add(new Open { X0 = s0 - w1 / 2, X1 = s0 - w1 / 2 + w1, Y0 = lo, Y1 = lo + h1, Type = type }); return; }
            }
            Size(type, l.Gable == 2, V(52, 26, 13, 7), out int w, out int h, out int sill); int step = (int)Ha; if (type == 3 || type == 2) w = Min(w, V(30, 16, 6, 4));
            if (kind == 27 || kind == 7 || kind == 4 && a["windows"] == 0) { int hw = V(20, 10, 4, 2), hh = V(28, 14, 6, 3), y = f.Y0 + V(8, 4, 2, 1); if (f.Turn == 0 && Fits(f, f.L / 2 - hw / 2, f.L / 2 + hw / 2, y, y + hh)) f.O.Add(new Open { X0 = f.L / 2 - hw / 2, X1 = f.L / 2 - hw / 2 + hw, Y0 = y, Y1 = y + hh, Kind = 4 }); }
            for (int m = 0; m < 6; m++)
            {
                int y = f.Y0 + m * step + sill - V(4, 2, 1, 0), hh = m == 0 ? h : Max(V(12, 6, 3, 2), h * 3 / 4), ww = m == 0 || w <= V(18, 10, 4, 2) ? w : Max(V(12, 6, 4, 2), w * 2 / 3 / 2 * 2); if (y > f.Y1) break; bool done = false;
                for (int n = kind == 1 ? 2 : 3; n > 0 && !done; n--)
                {
                    double gap = ww + (l.Gable == 2 ? V(22, 11, 5, 2) : V(24, 12, 6, 3)); bool ok = true; var xs = new int[n]; for (int i = 0; i < n; i++) { int j = Min(i, n - 1 - i), p = (int)Round(f.L / 2.0 - gap * ((n - 1) / 2.0 - j) - ww / 2.0); xs[i] = i == j ? p : f.L - p - ww; if (!Fits(f, xs[i], xs[i] + ww, y, y + hh) || Taken(f, xs[i], xs[i] + ww, y, y + hh)) ok = false; }
                    if (!ok) continue; done = true; foreach (int x in xs) f.O.Add(new Open { X0 = x, X1 = x + ww, Y0 = y, Y1 = y + hh, Type = type, Shut = kind == 3 && m == 0 && l.Shut > 1 && n < 3 ? l.Shut : 0 });
                }
            }
        }

        // ---- windows and doors, voxel by voxel ----
        static double Arch(int type, double w, double h, double y, double soft)         // half the width of an opening at the height y
        {
            double hw = w / 2; if (y < 0 || y > h) return -1;
            switch (type)
            {
                case 4: { double r = Max(1, w * 0.26), s = h - r, t = (y - s) / r; return t <= 0 ? hw : hw * Sqrt(Max(0, 1 - t * t * 0.92)); }
                case 5: { double s = h - hw, t = (y - s) / hw; return t <= 0 ? hw : hw * Sqrt(Max(0, 1 - t * t)); }
                case 6: case 11: { double q = h - y; return q < soft ? hw - soft + Floor(q) * (soft > 2 ? 1 : 1) + (q >= soft - 1 ? 0.5 : 0) : hw; }
                case 8: { double r = w * 0.5, s = h - r, t = (y - s) / r; return t <= 0 ? hw : t < 0.5 ? hw * (1 - 1.5 * t * t) : hw * 2.5 * (1 - t) * (1 - t) + 0.6; }
                default: return hw;
            }
        }
        /// <summary>Is there a post between the lights of a wide window at this place? The posts stand evenly from both ends.</summary>
        static bool Between(int s, int w, int lights, int thick) { for (int i = 1; i < lights; i++) { int j = Min(i, lights - i), p = (int)Round(j * w / (double)lights - thick / 2.0); if (i > lights - i) p = w - p - thick; if (s >= p && s < p + thick) return true; } return false; }
        void Window(Face f, Open o)
        {
            int w = o.W, h = o.Y1 - o.Y0, t = o.Type, fr = Sc == 2 && (h < 5 || w < 4) && t != 7 ? 0 : V(2, 1, 1, 0), at = V(3, 1, 0, 0), gl = V(4, 2, 1, 0), th = V(3, 2, 2, 1); double c = o.C, soft = V(4, 2, 1, 0); bool plain = !Framed(f);
            f.All(); byte rim = t == 7 ? wall : frame;
            if (t == 7) // a funnel in a thick wall
            {
                int k = V(6, 3, 1, 1); byte light = tone2; for (int s = o.X0 - k; s < o.X1 + k; s++) for (int y = o.Y0 - k; y < o.Y1 + k; y++) { int q = Max(Max(o.X0 - s, s - o.X1 + 1), Max(o.Y0 - y, y - o.Y1 + 1)); if (q > 0 && y >= f.Y0) f.Set(s, y, light, Max(0, V(5, 2, 1, 0) - (q - 1) * V(1, 1, 1, 1)), T); }
                if (Sc < 2) { int e = V(4, 2, 0, 0); for (int s = o.X0 - k - e; s < o.X1 + k + e; s++) for (int y = o.Y0 - k - e; y < o.Y1 + k + e + V(4, 2, 0, 0); y++) if (s < o.X0 - k || s >= o.X1 + k || y < o.Y0 - k || y >= o.Y1 + k) { bool top = y >= o.Y1 + k + e; double u = Abs(s + 0.5 - c) + (top ? (y - o.Y1 - k - e) * V(3, 3, 1, 1) : 0); if (top && u > w / 2.0 + k + e) continue; bool line = top || ((s + y) % V(4, 4, 1, 1) < V(2, 2, 1, 1)); f.Set(s, y, line ? tone : wall, 0, T); } }
                at = V(5, 2, 1, 0); gl = V(6, 3, 1, 0); th = 1; rim = frame;
            }
            bool Ins(double x, double y) => Abs(x) < Arch(t, w, h, y, soft);
            double spring = t == 4 ? h - Max(1, w * 0.26) : t == 5 ? h - w / 2.0 : t == 8 ? h - w * 0.5 : h * (t == 9 ? 0.68 : 0.62); int lights = t == 3 ? Max(2, (int)Round(w / (double)V(10, 5, 3, 2))) : t == 2 ? Max(1, (int)Round(w / (double)V(10, 7, 3, 2))) : 2;
            for (int s = o.X0; s < o.X1; s++)
                for (int y = o.Y0; y < o.Y1; y++)
                {
                    double x = s + 0.5 - c, yy = y + 0.5 - o.Y0; if (!Ins(x, yy)) continue; bool edge = fr > 0 && (!Ins(x - fr, yy) || !Ins(x + fr, yy) || yy < fr || yy > h - fr || !Ins(x, yy + fr));
                    if (edge) { f.Set(s, y, rim, at, Min(T, at + th)); continue; } bool bar = false; byte col = frame; double ax = Abs(x), bw = V(1, 1, 1, 1);
                    if (t == 2 || t == 3) { bar = Sc < 3 && Between(s - o.X0, w, lights, V(2, 1, 1, 0)); if (t == 3 && !bar && Sc == 0 && Abs(yy - Floor(h * 0.6) - 0.5) < 0.6) bar = true; if (t == 2 && !bar && Sc < 2) { int p = V(6, 4, 3, 2); if (((s - o.X0 + y - o.Y0) % p + p) % p == 0 || ((s - o.X0 - y + o.Y0) % p + p) % p == 0) { f.Set(s, y, lead, gl, Min(T, gl + 1)); continue; } } }
                    else if (t == 7) bar = Sc < 2 && ax < 1;
                    else if (t == 6) bar = false;
                    else if (Sc < 3)
                    {
                        bar = ax < (w >= V(16, 10, 6, 4) ? 1 : 0) && !(t == 4 && yy > spring + fr || t == 9 && yy > spring) || Sc < 2 && Abs(yy - Floor(spring) - 0.5) < V(1, 1, 0, 0) - (Sc == 0 ? 0.01 : 0.5) || Sc < 2 && Abs(yy - Floor(spring)) < V(2, 1, 0, 0) / 2.0;
                        if ((t == 4 || t == 8) && yy > spring && Sc < 2) bar |= Abs(ax - w * 0.25) < V(2, 1, 0, 0) / 2.0 + 0.01; if (t == 9 && yy > spring && Sc < 2) bar |= Abs(ax - w * 0.2) < 0.6;
                    }
                    if (bar) f.Set(s, y, col, at, Min(T, at + th)); else if (glass != 0) f.Set(s, y, glass, gl, Min(T, gl + 1)); else f.Set(s, y, 0, 0, 0);
                }
            // the wall round it
            int e2 = V(3, 2, 1, 0), sill = V(2, 1, 1, 0); byte trim = t == 7 ? (byte)0 : f.K == 0 && !f.Attic && (l.Ground == 3 || l.Ground == 4) || l.Upper == 5 ? stone2 : t == 6 || t == 9 ? (byte)0 : plain ? (l.Trim == 2 ? stone2 : wood[0]) : (byte)0;
            if (trim != 0 && e2 > 0 && !(f.Attic && f.R.Small && Sc > 0)) for (int s = o.X0 - e2; s < o.X1 + e2; s++) for (int y = o.Y0; y < o.Y1 + e2; y++) { double x = s + 0.5 - c, yy = y + 0.5 - o.Y0; if (Ins(x, yy)) continue; bool by = false; for (int q = 1; q <= e2 && !by; q++) by = Ins(x - q, yy) || Ins(x + q, yy) || Ins(x, yy - q) || Ins(x - q, yy - e2) || Ins(x + q, yy - e2); if (by) f.Set(s, y, trim == wood[0] && y >= o.Y1 ? wood[1] : trim, -V(1, 1, 0, 0), T); }
            else if (t != 1 && t != 2 && t != 3 && t != 9) for (int s = o.X0; s < o.X1; s++) for (int y = o.Y0; y < o.Y1; y++) if (!Ins(s + 0.5 - c, y + 0.5 - o.Y0)) { bool rib = Sc < 2 && (Ins(s + 0.5 - c - 1, y + 0.5 - o.Y0 - 1) || Ins(s + 0.5 - c + 1, y + 0.5 - o.Y0 - 1) || Ins(s + 0.5 - c, y + 0.5 - o.Y0 - 1)); f.Set(s, y, rib && !plain ? wood[2] : plain ? Plainly(f, s, y) : t == 4 ? board : wall, rib && !plain ? -1 : 0, T); }
            if (t == 9) Casing(f, o);
            if (sill > 0 && t != 7 && t != 9) { int x = V(2, 1, 0, 0); f.Box(o.X0 - x, o.Y0 - sill, o.X1 + x, o.Y0, trim == stone2 ? stone2 : t == 6 ? frame : wood[1], -V(2, 1, 0, 0), T); }
            if (a.On("flowers") && Sc < 3 && o.Y0 > P + V(8, 4, 2, 1) && !(f.Attic && f.R.Small)) for (int s = o.X0; s < o.X1; s++) for (int y = o.Y0 - V(5, 3, 1, 0); y < o.Y0 + V(4, 2, 1, 0); y++) { bool box = y < o.Y0; if (!box && y - o.Y0 > (int)(Dice(s * 7 + o.Y0 * 131) * V(4, 2, 1, 1))) continue; if (box && Sc < 2) f.Set(s, y, wood[0], -V(5, 3, 1, 0), T); else { byte q = box ? wood[0] : Dice(s * 3 + y * 57) < 0.4 ? g.C(0xc23f4a) : g.C(0x4f7a3a); for (int d = Sc == 2 && o.Type == 7 ? 0 : 1; d <= V(4, 2, 1, 0); d++) f.G.Set(s, y, -d, q); } }
            if (o.Shut > 1) { int sw = Max(1, w / 2), gap = V(3, 1, 1, 1); if (Sc == 3) gap = 0; Shutter(f, o, o.X0 - gap - sw, sw, false); Shutter(f, o, o.X1 + gap, sw, true); }
        }
        byte Plainly(Face f, int s, int y) => Skinned(f, s, y, out _);
        void Shutter(Face f, Open o, int x0, int w, bool flip)
        {
            int h = o.Y1 - o.Y0, fr = V(2, 1, 0, 0), front = -V(3, 2, 0, 0), k = o.Shut;
            for (int i = 0; i < w; i++)
                for (int j = 0; j < h; j++)
                {
                    int x = flip ? w - 1 - i : i; double yy = j + 0.5; if (o.Type == 5 && yy > h - w) { double t = (yy - (h - w)) / w, r = w * Sqrt(Max(0, 1 - t * t)); if ((flip ? i + 0.5 : w - i - 0.5) > r) continue; }
                    byte c = shut; int d = front; bool rim = i < fr || i >= w - fr || j < fr || j >= h - fr;
                    if (k == 2) { if (!rim && Abs(yy - h / 2.0) > fr / 2.0) { bool slat = Sc == 0 ? (j - fr) % 3 != 2 : Sc == 1 ? j % 2 == 0 : false; c = slat ? shut2 : Sc < 2 ? iron : shut; d = Sc < 2 ? front + 1 : front; } }
                    else if (k == 3 || k == 4)
                    {
                        if (!rim && Sc < 2 && (i - fr) % V(4, 3, 2, 2) == V(3, 2, 1, 1)) c = shut2; bool bat = Sc < 2 && (Abs(j - h / 5) < V(2, 1, 1, 1) || Abs(j - h + h / 5) < V(2, 1, 1, 1)); if (bat) c = shut; else if (Sc == 0) d = front + 1;
                        if (k == 4 && Sc < 2) { string[] H = Sc == 0 ? new[] { ".#.#.", "#####", "#####", ".###.", "..#.." } : new[] { "#.#", "###", ".#." }; int hx = i - (w - H[0].Length) / 2, hy = j - h * 3 / 5; if (hy >= 0 && hy < H.Length && hx >= 0 && hx < H[0].Length && H[H.Length - 1 - hy][hx] == '#') { c = lead; d = front + 1; } }
                    }
                    else if (k == 5) { c = (i + j * w / (double)h < w ? !flip : flip) ? shut : shut2; if (Sc < 2) c = (flip ? w - 1 - i : i) * h > j * w ? shut : shut2; }
                    f.Set(x0 + i, o.Y0 + j, c, d, T);
                }
        }
        // the carved casing of a Russian window: a gable with a sun, an apron
        void Casing(Face f, Open o)
        {
            int e = V(4, 2, 1, 0), up = V(9, 5, 2, 1), dn = V(5, 3, 1, 0); byte c = frame, k = shut; double hw = o.W / 2.0 + e;
            if (e > 0) { f.Box(o.X0 - e, o.Y0 - 1, o.X0, o.Y1, c, -V(2, 1, 1, 0), T); f.Box(o.X1, o.Y0 - 1, o.X1 + e, o.Y1, c, -V(2, 1, 1, 0), T); if (Sc == 0) for (int y = o.Y0 + 1; y < o.Y1 - 1; y++) if (y % 4 < 2) { f.Set(o.X0 - 2, y, k, -2, T); f.Set(o.X1 + 1, y, k, -2, T); } }
            for (int y = 0; y < up; y++) { double q = y < V(3, 2, 1, 1) ? hw + V(1, 1, 0, 0) : (hw + 1) * (1 - (y - V(3, 2, 1, 1) + 1) / (double)(up - V(2, 1, 0, 0))); for (int s = (int)Floor(o.C - q); s < o.C + q; s++) { double x = s + 0.5 - o.C, r = Sqrt(x * x + y * y); bool sun = Sc == 0 && y >= 3 && r < 6.5 && ((int)(Atan2(y - 2, x) * 7 / PI + 7) & 1) == 0; f.Set(s, o.Y1 + y, sun || Sc < 2 && y == V(3, 2, 1, 1) - 1 ? k : c, -V(y < 3 ? 3 : 2, y < 2 ? 2 : 1, 1, 0), T); } }
            for (int y = 1; y <= dn; y++) for (int s = o.X0 - e; s < o.X1 + e; s++) { int x = s - o.X0 + e; if (y > V(2, 1, 1, 0) && ((x / V(3, 2, 1, 1)) & 1) == 1 && y == dn) continue; f.Set(s, o.Y0 - y, y == V(3, 2, 9, 9) ? k : c, -V(y < 3 ? 3 : 2, y < 2 ? 2 : 1, 1, 0), T); }
        }
        void Door(Face f, Open o)
        {
            int w = o.W, h = o.Y1 - o.Y0, fr = V(2, 1, 0, 0), at = V(4, 2, 1, 0); double c = o.C; bool great = o.Kind == 2, two = w > V(24, 13, 6, 4) || great; f.All();
            bool Ins(double x, double y) => Abs(x) < (o.Type == 0 ? y >= 0 && y <= h ? w / 2.0 : -1 : o.Type == 1 ? Arch(5, w, h, y, 0) : o.Type == 2 ? Arch(4, w, h, y, 0) : o.Type == 3 ? Arch(6, w, h, y, V(10, 5, 2, 1)) : Arch(8, w, h, y, 0));
            byte trim = f.K > 0 ? wood[0] : l.Ground == 3 || l.Ground == 4 || l.Ground == 5 || l.Trim == 2 ? stone2 : wood[0]; int e = V(4, 2, 1, 0);
            if (e > 0) for (int s = o.X0 - e; s < o.X1 + e; s++) for (int y = Max(0, o.Y0); y < o.Y1 + e; y++) { double x = s + 0.5 - c, yy = y + 0.5 - o.Y0; if (Ins(x, yy)) continue; bool by = Abs(x) < w / 2.0 && yy < h; for (int q = 1; q <= e && !by; q++) by = Ins(x - q, yy) || Ins(x + q, yy) || Ins(x, yy - q) || Ins(x - q, yy - e) || Ins(x + q, yy - e); if (by) { bool key = trim == stone2 && Sc < 2 && o.Type > 0 && Abs(x) < V(3, 2, 1, 1) && y >= o.Y1 - 2; f.Set(s, y, trim == wood[0] && y >= o.Y1 ? wood[1] : trim, -V(key ? 3 : 2, 1, 0, 0), T); } }
            for (int s = o.X0; s < o.X1; s++)
                for (int y = o.Y0; y < o.Y1; y++)
                {
                    double x = s + 0.5 - c, yy = y + 0.5 - o.Y0; if (!Ins(x, yy)) continue; if (o.Kind == 3) { f.Set(s, y, 0, 0, 0); continue; } double ax = Abs(x), hw = w / 2.0;
                    bool edge = fr > 0 && (!Ins(x - fr, yy) || !Ins(x + fr, yy) || !Ins(x, yy + fr)); if (edge) { f.Set(s, y, great ? wood[0] : frame == wood[0] ? wood[2] : frame, at - V(1, 1, 0, 0), Min(T, at + V(2, 1, 1, 1))); continue; }
                    double fan = o.Type == 1 || o.Type == 2 ? h - (o.Type == 1 ? w / 2.0 : w * 0.26) : h; bool light = !great && Sc < 2 && fan < h && fan > V(28, 14, 0, 0);
                    if (light && yy > fan) { bool bar = yy < fan + V(2, 1, 1, 1) || Sc == 0 && (ax < 1 || Abs(ax - yy + fan) < 0.8); if (bar) f.Set(s, y, frame, at, at + 1); else f.Set(s, y, glass, glass == 0 ? 0 : at, glass == 0 ? 0 : at + 1); continue; }
                    double px = two ? ax : x + hw, wide = two ? hw : w; int plank = V(great ? 7 : 5, great ? 4 : 3, 2, 2); byte col = ((int)Floor(px) % plank == plank - 1 && Sc < 3) ? door2 : door; int d = at;
                    if (two && ax < (Sc < 2 ? 1 : 0)) col = Sc == 0 ? iron : door2;
                    if (great && Sc < 3) { double q = h * 0.5; if (yy < V(5, 3, 1, 1) || Abs(yy - q) < V(3, 2, 1, 1) * 0.8 || yy > h - V(8, 4, 2, 1) && o.Type == 0) { col = wood[1]; d = at - V(1, 1, 0, 0); } else if (Sc < 2 && Abs((yy % q) / q - (1 - (px - 1) / (wide - 1))) * wide < V(3, 2, 1, 1) * 0.8) { col = wood[2]; d = at - 1; } }
                    else if (Sc < 2 && !great)
                    {
                        double e0 = two ? wide - px : wide - px, m = yy / Min(h, fan); if ((Abs(m - 0.22) < V(2, 1, 0, 0) / (double)h || Abs(m - 0.78) < V(2, 1, 0, 0) / (double)h) && e0 < wide * 0.72) { col = iron; d = at - (Sc == 0 ? 1 : 0); }
                        if (Abs(px - (two ? V(4, 2, 1, 1) : V(4, 2, 1, 1))) < 1 && Abs(yy - h * 0.46) < V(2, 1, 1, 1)) { col = gold; d = at - 1; } if (kind == 13 || l.Glazed) if (Abs(px - wide / 2) < wide * 0.24 && Abs(m - 0.62) < 0.1) col = glass == 0 ? iron : glass;
                    }
                    f.Set(s, y, col, d, Min(T, at + V(2, 1, 1, 1)));
                }
            if (great && Sc < 2) { int x = o.X1 - o.W / 4 - V(8, 4, 2, 1), ww = V(16, 8, 4, 2), hh = V(34, 17, 8, 4); for (int s = x; s < x + ww; s++) for (int y = 0; y < hh; y++) if (s == x || s == x + ww - 1 || y == hh - 1) f.Set(s, o.Y0 + y, wood[2], at - 1, at + 2); }
        }
        void Hatch(Face f, Open o)
        {
            f.All(); int fr = V(2, 1, 1, 0); for (int s = o.X0; s < o.X1; s++) for (int y = o.Y0; y < o.Y1; y++) { bool rim = s < o.X0 + fr || s >= o.X1 - fr || y < o.Y0 + fr || y >= o.Y1 - fr, z = Sc < 2 && Abs((s - o.X0) * (double)(o.Y1 - o.Y0) / o.W - (y - o.Y0)) < V(3, 2, 1, 1); f.Set(s, y, rim || z ? wood[z ? 2 : 0] : (s - o.X0) % V(4, 3, 2, 2) == 0 ? door2 : door, rim || z ? 0 : V(1, 1, 0, 0), T); }
        }

        // ---- what the walls are made of ----
        int SkinOf(Face f)
        {
            if (f.Attic) { if (f.R.Porch) return l.Gable == 3 || l.Gable == 4 || l.Gable == 5 || l.Gable == 7 ? 6 : l.Gable; if (!f.R.Small) return l.Gable; int q = l.Upper; return q == 7 ? 6 : q == 3 || q == 4 ? 1 : q; }
            if (f.K == 0) return l.Ground == 10 ? 7 : l.Ground == 9 ? 2 : l.Ground; return l.Last > 0 && a["upper"] == 0 && f.K == main.F - 1 ? l.Last : l.Upper;
        }
        bool Framed(Face f) => SkinOf(f) == 2;
        static int Mod(int v, int n) => ((v % n) + n) % n;
        byte Rubble(int s, int y, out int d)
        {
            int rh = V(7, 4, 2, 1), row = Mod(y, 100000) / rh, w = V(12, 7, 4, 2), q = s + 5000 + (int)(Hash(row, 3, seed) * w); d = 0; int c = q / w; double cut = Hash(c, row, seed + 5) * w * 0.4; if (q % w < cut) c--; double v = Hash(c, row, seed + 9);
            if (Sc == 0) { int left = q % w - (int)cut; if (y % rh == 0 || left == 0) { d = 1; return stone3; } if (v < 0.16) d = -1; }
            return v < 0.3 ? stone2 : v > 0.74 ? stone3 : stone;
        }
        byte Ashlar(int s, int y, out int d)
        {
            int rh = V(8, 4, 2, 1), w = V(16, 8, 4, 2), row = y / rh, q = s + 4096 + (row & 1) * w / 2; d = 0; if (Sc == 0 && (y % rh == 0 || q % w == 0)) { d = 1; return stone3; } double v = Hash(q / w, row, seed); return v < 0.22 ? stone2 : v > 0.82 ? stone3 : stone;
        }
        byte Bricks(int s, int y, int turn = 0)
        {
            if (turn == 1) { int t = s; s = y; y = t; } else if (turn == 2) { int t = (s + y) / 2; y = (s - y + 8192) / 2; s = t; } int rh = V(4, 2, 1, 1), w = V(8, 4, 2, 1), row = Mod(y, 8192) / rh, q = s + 4096 + (row & 1) * w / 2; if (Sc == 0 && (Mod(y, rh) == 0 || q % w == 0)) return joint; double v = Hash(q / w, row, seed); return v < V(28, 40, 40, 40) / 100.0 ? brick2 : brick;
        }
        byte Between(Face f, int s, int y)
        {
            if (l.Fill == 1) return kind == 0 && f.Attic && !f.R.Small && y > f.R.Peak - V(40, 20, 10, 5) - (f.R.Axis == 1 && f.R.Slope > 5 ? V(30, 15, 7, 3) : 0) ? board : wall; int p = V(22, 11, 6, 4); return Bricks(s, y, l.Fill == 3 ? (int)(Hash((s + f.K * 7) / p, y / p, seed + 3) * 2.99) : 0);
        }
        /// <summary>The bare wall at a place: its colour and how deep it lies.</summary>
        byte Skinned(Face f, int s, int y, out int d)
        {
            int skin = SkinOf(f); d = 0; if (f.Attic && skin == 6 && !f.R.Small && !f.R.Porch && y < Y[F] && l.Upper != 6) skin = l.Upper == 2 ? 1 : l.Upper;
            if (!f.Attic && f.K == 0 && y < P)
            {
                byte c = l.Foot >= 0.75 || skin == 3 ? Rubble(s, y, out d) : Ashlar(s, y, out d); if (y >= P - V(2, 1, 0, 0) && P > V(5, 3, 1, 1)) { d = -V(1, 0, 0, 0); return stone2; } d -= V(2, 1, 1, 0); return c;
            }
            switch (skin)
            {
                case 2: return Between(f, s, y);
                case 3: return Rubble(s, y, out d);
                case 4: return Ashlar(s, y, out d);
                case 5: return Bricks(s, y);
                case 6: { int w = V(7, 4, 3, 2), q = Mod(s - f.L / 2, w); if (q == 0 && Sc < 2) { d = V(1, 0, 0, 0); return board2; } return Sc >= 2 && Mod(s - f.L / 2, 2 * w) < w || Sc < 2 && Hash(Mod(s - f.L / 2, 9000) / w, 1, seed) < 0.25 ? board2 : board; }
                case 7: { int rh = V(8, 4, 2, 2), q = Mod(y - P, rh); if (Sc == 0) { d = q == 0 ? 1 : q == 1 || q == 7 ? 0 : q > 2 && q < 6 ? -2 : -1; return q == 0 ? board2 : board; } if (Sc == 1) { d = q == 0 ? 0 : -1; return q == 0 ? board2 : board; } return q == 0 ? board2 : board; }
                case 8: { int rh = V(6, 3, 2, 1), w = V(6, 4, 2, 2), row = y / rh, q = Mod(s + (row & 1) * w / 2, w); d = Sc < 2 ? y % rh < V(3, 1, 0, 0) && !(q == 0 && y % rh == 0) ? -1 : 0 : 0; return (row & 1) == 0 ? roof : roof2; }
            }
            return wall;
        }
        void Skin(Face f)
        {
            f.All(); int skin = SkinOf(f); for (int s = 0; s < f.L; s++) for (int y = f.Y0; y < f.Y1; y++) { byte c = Skinned(f, s, y, out int d); if (f.K == 0 && l.Ground == 10 && y >= P) d += V(3, 1, 1, 0); f.Set(s, y, c, d, T); }
        }

        // ---- the timber frame ----
        void Bar(Face f, int x0, int y0, int x1, int y1, int way, int from) => f.Box(x0, y0, x1, y1, wood[way], from, T);
        // a beam across a panel from one corner to the other; bend pushes its middle aside
        void Across(Face f, int x0, int y0, int x1, int y1, int t, bool up, double bend = 0, int way = 2)
        {
            int w = x1 - x0, h = y1 - y0; if (w < 2 || h < 2) return; int from = -V(1, 1, 0, 0);
            if (h >= w * 0.8) for (int j = 0; j < h; j++) { double k = h == 1 ? 0 : j / (h - 1.0), x = up ? x0 + (w - t) * k : x1 - t - (w - t) * k; x += bend * Sin(PI * k); int a0 = (int)Round(x); f.Box(Max(x0, a0), y0 + j, Min(x1, a0 + t), y0 + j + 1, wood[way], from, T); }
            else for (int i = 0; i < w; i++) { double k = i / (w - 1.0), y = up ? y0 + (h - t) * k : y1 - t - (h - t) * k; y -= bend * Sin(PI * k) * h / w; int a0 = (int)Round(y); f.Box(x0 + i, Max(y0, a0), x0 + i + 1, Min(y1, a0 + t), wood[way], from, T); }
        }
        void Fill(Face f, int x0, int y0, int x1, int y1, char what, bool left)
        {
            int w = x1 - x0, h = y1 - y0, t = V(4, 2, 1, 1), from = -V(1, 1, 0, 0); if (w < V(5, 3, 2, 2) || h < V(5, 3, 2, 2)) return; double cx = (x0 + x1) / 2.0, cy = (y0 + y1) / 2.0; if (Min(w, h) < V(14, 7, 5, 4)) t = V(3, 2, 1, 1);
            void Each(Func<double, double, bool> on, int way = 2) { for (int s = x0; s < x1; s++) for (int y = y0; y < y1; y++) if (on(s + 0.5, y + 0.5)) f.Set(s, y, wood[way], from, T); }
            if (Sc == 2 && h < 7 && "XUDOQ".IndexOf(what) >= 0) { if (w >= 2 * h - 1) { int m = (x0 + x1) / 2; Across(f, x0, y0, m, y1, t, true); Across(f, x1 - (m - x0), y0, x1, y1, t, false); return; } what = '/'; }
            switch (what)
            {
                case '/': Across(f, x0, y0, x1, y1, t, !left); break;
                case 'S': Across(f, x0, y0, x1, y1, t, !left, (left ? -1 : 1) * w * 0.2); break;
                case 'X': Across(f, x0, y0, x1, y1, t, true); Across(f, x0, y0, x1, y1, t, false); break;
                case 'U': if (Sc > 1) { Fill(f, x0, y0, x1, y1, 'X', left); break; } Each((s, y) => { double k = (y - y0) / h, q = (w / 2.0 - t * 0.4) * Sin(PI * k); double d0 = s - x0 - q, d1 = x1 - s - q; return d0 >= -t * 0.6 && d0 < t * 0.5 || d1 >= -t * 0.6 && d1 < t * 0.5 || k < 0.12 && Abs(s - cx) > w * 0.36 || k > 0.88 && Abs(s - cx) > w * 0.36; }); break;
                case 'D': Each((s, y) => { double q = Abs(s - cx) / (w / 2.0) + Abs(y - cy) / (h / 2.0), e = t * 1.35 / Min(w, h) * 2; return q <= 1.02 && q > 1.02 - e * 1.1; }); if (Sc < 2 && Min(w, h) > V(16, 9, 9, 9)) Each((s, y) => Max(Abs(s - cx), Abs(y - cy)) < V(2, 1, 1, 1)); break;
                case 'O': { double r = Min(w, h) / 2.0; Each((s, y) => { double q = Sqrt(Sq(s - cx) + Sq(y - cy)); return q <= r && q > r - t * 0.85 || q > r - 1 && Abs(Abs(s - cx) - Abs(y - cy)) < t * 0.6; }); break; }
                case 'I': { int p = V(9, 5, 3, 2), sw = V(4, 2, 1, 1), n = Max(0, (int)Round((w + sw) / (double)p) - 1); for (int i = 1; i <= n; i++) { int s = (int)Round(x0 + (w + sw) * i / (n + 1.0)) - sw; f.Box(s, y0, s + sw, y1, wood[0], from, T); } break; }
                case 'H': case 'V': { int p = V(9, 5, 4, 3), tt = V(4, 2, 1, 1); Each((s, y) => { double u = Abs(s - cx) - 0.5, v = what == 'H' ? y - y0 : y1 - y; return Mod((int)Floor(u + v), p) < tt; }); break; }
                case 'Q': { int p = V(18, 10, 5, 4), n = Max(1, (int)Round(w / (double)p)), m = Max(1, (int)Round(h / (double)p)); double qw = w / (double)n, qh = h / (double)m, r = Min(qw, qh) * 0.47; Each((s, y) => { double u = (s - x0) % qw, v = (y - y0) % qh; u = Min(u, qw - u); v = Min(v, qh - v); return u * u + v * v < r * r || Min(u, v) < V(1, 1, 0, 0) * 0.99; }); break; }
                case 'M':
                    {
                        void Half(bool l0) { double fh = h * 0.56, fw = Min(w - 1, fh * 0.72), hh = h * 0.3, hw = Min(w * 0.6, hh * 1.0); if (l0) { Across(f, x0, y0, x0 + (int)fw, y0 + (int)fh, t, false, fw * 0.08); Across(f, x0, y1 - (int)hh, x0 + (int)hw, y1, t, true); } else { Across(f, x1 - (int)fw, y0, x1, y0 + (int)fh, t, true, -fw * 0.08); Across(f, x1 - (int)hw, y1 - (int)hh, x1, y1, t, false); } }
                        if (w >= V(26, 13, 7, 6)) { Half(true); Half(false); } else Half(!left); break;
                    }
                case 'A': { double r = Min(w * 0.95, h * 0.72); foreach (bool l0 in new[] { true, false }) { if (!l0 && w < h * 0.7 && !left) continue; if (l0 && w < h * 0.7 && left) continue; double ax = l0 ? x0 + r : x1 - r, ay = y1 - r; Each((s, y) => { double q = Sqrt(Sq(s - ax) + Sq(y - ay)); return y >= ay && (l0 ? s <= ax : s >= ax) && q <= r + 0.4 && q > r - t * 1.15; }); } break; }
            }
        }
        // carved half suns at the feet of the posts, painted
        void Fan(Face f, int px, int y, int r)
        {
            for (int s = px - r; s < px + r; s++) for (int j = 0; j < r; j++)
                {
                    double x = s + 0.5 - px, q = Sqrt(x * x + Sq(j + 0.5)); if (q > r) continue; int ray = (int)(Atan2(j + 0.5, x) / PI * (Sc == 0 ? 9 : 5)); byte c = q > r - V(2, 1, 1, 1) || q < V(3, 1, 1, 0) ? wood[1] : (ray & 1) == 0 ? tone2 : tone; f.Set(s, y + j, c, -V(q > r - 2 ? 3 : 2, 1, 0, 0), T);
                }
        }
        void Frame(Face f, int y0, int y1, int pat, int lev)
        {
            int L = f.L, cw = f.Attic ? 0 : V(6, 3, 1, 1), pw = V(4, 2, 1, 1), bh = V(5, 3, 1, 1), rh = V(4, 2, 1, 1), far = -V(2, 1, 0, 0), near = -V(1, 1, 0, 0), xa = 0, xb = L;
            if (f.Attic) { while (xa < L / 2 && Limit(f, xa, 0) < y0 + V(4, 2, 1, 1)) xa++; xb = L - xa; if (f.R.Planes.Count > 1) { xb = L; while (xb > xa && Limit(f, xb - 1, 0) < y0 + V(4, 2, 1, 1)) xb--; } if (xb - xa < V(10, 5, 3, 2)) return; }
            f.Clip(xa, y0, xb, y1); f.Over = false; var os = new List<Open>(); foreach (var o in f.O) if (o.Y0 < y1 - bh && o.Y1 > y0) os.Add(o); os.Sort((p, q) => p.X0 - q.X0);
            var ps = new List<int[]>(); if (cw > 0) { ps.Add(new[] { 0, cw }); ps.Add(new[] { L - cw, L }); }
            foreach (var o in os) { ps.Add(new[] { o.X0 - pw, o.X0 }); ps.Add(new[] { o.X1, o.X1 + pw }); } if (f.Attic) { bool free = true; foreach (var o in os) if (o.X0 < L / 2 + pw && o.X1 > L / 2 - pw) free = false; if (free && f.R.Planes.Count > 1) { int m = Ridge(f), h = Max(1, pw / 2); ps.Add(new[] { m - h, m - h + pw + (pw & 1 & (Sc < 2 ? 1 : 0)) }); } }
            ps.Sort((p, q) => p[0] - q[0]); var m2 = new List<int[]>(); foreach (var p in ps) { bool win = false; if (m2.Count > 0) foreach (var o in os) if (o.X0 >= m2[m2.Count - 1][1] && o.X1 <= p[0]) win = true; if (m2.Count > 0 && !win && cw > 0 && p[0] - m2[m2.Count - 1][1] is int gap && gap > 0 && gap < V(5, 3, 2, 1) && gap + pw >= V(5, 3, 2, 1)) { var last = m2[m2.Count - 1]; if (last[0] == 0 && p[1] != L) continue; if (p[1] == L && last[0] != 0) { m2[m2.Count - 1] = new[] { p[0], p[1] }; continue; } } if (m2.Count > 0 && !win && p[0] - m2[m2.Count - 1][1] < V(5, 3, 2, 1)) m2[m2.Count - 1][1] = Max(m2[m2.Count - 1][1], p[1]); else m2.Add(new[] { p[0], p[1] }); }
            int floor = y0; int top = y1 - bh, low = y0 + bh, sy = y0 + (int)((y1 - y0) * 0.42); foreach (var o in os) if (o.Kind == 0) { sy = Min(sy, o.Y0 - rh); if (pat != 1 || true) sy = o.Y0 - rh; } sy = Max(sy, low);
            bool rails = pat != 1 && pat != 6 && pat != 9 && Sc < 3; if (pat == 7 || pat == 8) rails = true;
            // cells between the posts
            var cells = new List<int[]>(); int at = xa; foreach (var p in m2) { if (p[0] > at) cells.Add(new[] { at, p[0] }); at = Max(at, p[1]); } if (at < xb) cells.Add(new[] { at, xb });
            int maxw = pat == 1 ? V(72, 36, 18, 9) : pat == 6 ? 9999 : pat == 10 ? V(22, 11, 5, 3) : pat == 9 ? V(44, 22, 11, 6) : V(30, 15, 7, 4);
            foreach (var c in cells)
            {
                Open o = null; foreach (var q in os) if (q.X0 >= c[0] - 1 && q.X1 <= c[1] + 1) o = q; int w = c[1] - c[0]; bool left = c[0] + c[1] < L;
                if (o != null)
                {
                    if (o.Kind == 0 || o.Kind == 4) { if (o.Y0 - rh > low) Bar(f, c[0], o.Y0 - rh, c[1], o.Y0, 1, near); if (o.Type == 4) { f.Box(c[0], low, c[1], o.Y0 - rh, board, 0, T); int m = (c[0] + c[1]) / 2, h = V(2, 1, 1, 0); Bar(f, m - h, low, m + h, o.Y0 - rh, 0, near); } else if (pat != 1) Fill(f, c[0], low, c[1], o.Y0 - rh, Under(pat, (c[0] + c[1]) / 2, L, lev), left); }
                    if (o.Y1 + rh < top + bh) Bar(f, c[0], o.Y1, c[1], o.Y1 + rh, 1, near); if (pat == 6 && o.Y1 + rh < top) Fill(f, c[0], o.Y1 + rh, c[1], top, 'I', left); continue;
                }
                int n = Max(1, (int)Ceiling(w / (double)maxw)); double cell = (w - (n - 1) * pw) / (double)n;
                for (int i = 0; i < n; i++)
                {
                    int a0 = (int)Round(c[0] + i * (cell + pw)), a1 = (int)Round(c[0] + i * (cell + pw) + cell); if (i > 0) Bar(f, a0 - pw, y0, a0, y1, 0, near); if (pat == 1) continue; bool l2 = a0 + a1 < L; if (Abs(a0 + a1 - L) < 3) l2 = i == 0; int mid = (a0 + a1) / 2;
                    if (pat == 10) { int rows = Max(2, (int)Round((top - low) / (double)V(20, 10, 5, 3))); for (int q = 1; q < rows; q++) { int y = low + (int)Round((top - low + rh) * q / (double)rows) - rh; Bar(f, a0, y, a1, y + rh, 1, near); } if (!f.Attic && (a0 <= cw || a1 >= L - cw) && Sc < 3) { int y = low + (int)Round((top - low + rh) / (double)rows); Fill(f, a0, y, a1, Min(top, y + (top - low) / rows * (rows > 2 ? 2 : 1) - 0), '/', l2); } continue; }
                    if (pat == 6) { Fill(f, a0, low, a1, top, 'I', l2); if (Sc < 3) Bar(f, a0, sy, a1, sy + V(3, 2, 1, 1), 1, near); continue; }
                    if (pat == 9) { Fill(f, a0, low, a1, top, 'A', l2); continue; }
                    if (pat == 4 || pat == 2) { Fill(f, a0, low, a1, top, pat == 4 && Sc < 3 ? 'M' : '/', l2); if (rails) Bar(f, a0, sy, a1, sy + rh, 1, near); continue; }
                    if (rails && sy - low >= V(5, 3, 2, 2)) { Fill(f, a0, low, a1, sy, Under(pat, mid, L, lev), l2); Bar(f, a0, sy, a1, sy + rh, 1, near); Fill(f, a0, sy + rh, a1, top, Above(pat, mid, L, lev), l2); } else Fill(f, a0, low, a1, top, Above(pat, mid, L, lev), l2);
                }
            }
            foreach (var p in m2) { bool edge = cw > 0 && (p[0] == 0 || p[1] == L); int hi = y1; Bar(f, p[0], y0, p[1], hi, 0, edge ? far : near); } f.Posts = m2;
            Bar(f, xa, y0, xb, low, 1, far); if (!f.Attic) Bar(f, xa, top, xb, y1, 1, far);
            if (pat == 11 && Sc < 3 && lev > 0) { int r = V(11, 6, 3, 0); foreach (var p in m2) { int m = (p[0] + p[1]) / 2; if (m > r && m < L - r) Fan(f, m, y0 + V(1, 0, 0, 0), r); } }
        }
        int Ridge(Face f) { int best = f.L / 2, h = -9999, n = 0, sum = 0; for (int s = 0; s < f.L; s++) { int t = Limit(f, s, 0); if (t > h) { h = t; n = 0; sum = 0; } if (t == h) { n++; sum += s; } } if (n > 0) best = (int)Round((sum + n / 2.0) / n); return best; }
        char Under(int pat, int x, int L, int lev)
        {
            int k = Abs(2 * x - L) / Max(1, V(40, 20, 10, 5)) + lev * 3; switch (pat) { case 3: return 'X'; case 4: return 'X'; case 5: return (k & 1) == 0 ? 'U' : 'X'; case 7: return 'H'; case 8: return 'Q'; case 12: return 'D'; case 13: return "XUDO"[(int)(Hash(k, 11, seed + index * 5) * 3.99)]; case 11: return ' '; case 2: return ' '; default: return ' '; }
        }
        char Above(int pat, int x, int L, int lev)
        {
            int k = Abs(2 * x - L) / Max(1, V(40, 20, 10, 5)) + lev * 3; switch (pat) { case 3: return '/'; case 5: return 'S'; case 7: return 'V'; case 8: return 'Q'; case 11: return '/'; case 12: return 'D'; case 13: return "/SM/"[(int)(Hash(k, 12, seed + index * 5) * 3.99)]; default: return '/'; }
        }
        int PatternOf(Face f) { if (a["pattern"] > 0 || count > 1 && index > 0) return l.Pat; return f.Attic ? l.PatG > 0 ? l.PatG : l.Pat : f.K == 0 && l.Pat0 > 0 ? l.Pat0 : l.Pat; }

        void Dress(Face f)
        {
            int skin = SkinOf(f), near = -V(1, 1, 0, 0), far = -V(2, 1, 0, 0);
            if (skin == 2 && !f.Attic) Frame(f, f.K == 0 ? P : f.Y0, f.Yt, PatternOf(f), f.K); if (f.K == 0 && !f.Attic && l.Ground == 10) Bents(f);
            if (skin == 1 && f.W != null && f.W.Bay > 0 && f.K > 0 && !f.Attic && kind == 1) { int top = f.Yt; foreach (var o in f.O) top = Min(top, o.Y0); if (f.O.Count == 0) foreach (var q in faces) if (q.W == f.W) foreach (var o in q.O) top = Min(top, o.Y0); f.All(); f.Over = false; if (top < f.Yt) f.Box(0, f.Y0, f.L, top, board, 0, T); }
            if (f.Attic && (!f.R.Small || f.Turn == f.R.Front && f.R.Bow == 0))
            {
                if (skin == 2 && f.R.Small && !f.R.Flush) { f.All(); f.Over = false; int c = V(4, 2, 1, 1); Bar(f, 0, f.Y0, c, f.Y1, 0, near); Bar(f, f.L - c, f.Y0, f.L, f.Y1, 0, near); if (f.R.Gab[f.Turn]) foreach (var o in f.O) { Bar(f, 0, o.Y1 + V(3, 2, 1, 0), f.L, o.Y1 + V(6, 4, 2, 1), 1, near); Bar(f, f.L / 2 - Max(1, c / 2), o.Y1 + V(6, 4, 2, 1), f.L / 2 + c / 2, f.Y1, 0, near); } }
                else if (skin == 2) for (int y = f.Y0, k = 0; y < f.Y1 && k < 9; y += (int)Ha, k++) Frame(f, y, Min(f.Y1, y + (int)Ha), PatternOf(f), 4 + k);
                if (f.R.Gab[f.Turn] && f.R.Shape != 6 && skin != 3 && skin != 4 && skin != 5 && !(skin == 1 && l.Trim == 0 && kind != 0))
                {
                    f.All(); double k = Sqrt(1 + Sq(Tan[f.R.Slope])); int rk = (int)Round(V(5, 3, 1, 1) * k); if (Sc < 3 || skin == 2) for (int s = 0; s < f.L; s++) { int t = Limit(f, s, 0); f.Over = false; f.Box(s, t - rk, s + 1, t + 3, wood[2], far, T); }
                }
                if (skin == 6 && !f.R.Small) { f.All(); f.Over = false; int yb = Max(f.Y0, l.Upper == 6 ? 0 : wings.Count > 0 && f.R == Gov((main.G.X0 + main.G.X1) / 2, (main.G.Z0 + main.G.Z1) / 2) ? Y[F] : 0); Bar(f, 0, yb, f.L, yb + V(4, 2, 1, 1), 1, far); }
            }
            if (f.R != null && f.R.Small && f.Attic && l.Upper == 1 && f.R.Bow == 0) for (int s = 0; s < f.L; s++) { Where(f, s, 0, out int x, out int z); int t = f.R.On.Top(x, z); f.All(); f.Over = false; f.Box(s, f.Y0, s + 1, t + V(kind == 1 ? 7 : 0, kind == 1 ? 3 : 0, kind == 1 ? 1 : 0, 0), board, 0, T); }
            // white stone in a brick front, blocks at the corners
            f.All(); f.Over = false;
            if (skin == 5) { foreach (var o in f.O) foreach (int y in new[] { o.Y0 - V(3, 2, 1, 1), (o.Y0 + o.Y1) / 2, o.Y1 }) { if (o.Kind == 0 && Sc < 3) { int e = V(8, 4, 2, 1); f.Box(o.X0 - e, y, o.X0, y + V(3, 2, 1, 1), stone2, near, T); f.Box(o.X1, y, o.X1 + e, y + V(3, 2, 1, 1), stone2, near, T); } } if (!f.Attic) f.Box(0, f.Yt - V(4, 2, 1, 1), f.L, f.Yt, stone2, far, T); }
            if ((l.Quoin == 1 || skin == 5) && !f.Attic && skin != 2) { int h = V(8, 4, 2, 2); for (int y = f.K == 0 ? P : f.Y0; y < Min(f.Y1, f.Yt); y++) { int w = (y / h & 1) == 0 ? V(12, 6, 3, 2) : V(8, 4, 2, 1); bool gap = Sc == 0 && y % h == 0; if (f.E0 == 0) f.Box(0, y, w, y + 1, gap ? stone3 : stone2, gap ? 0 : near, T); if (f.E1 == 0) f.Box(f.L - w, y, f.L, y + 1, gap ? stone3 : stone2, gap ? 0 : near, T); } }
            if (l.Quoin == 2 && !f.Attic && Sc < 3) { int w = V(10, 5, 2, 1); for (int y = P; y < f.Yt; y++) for (int s = 0; s < w; s++) { bool on = Sc == 0 ? s == 0 || s == w - 1 || Abs((y % 18) - 9) == s || Abs((y % 18) - 9) == w - 1 - s : (y / V(1, 4, 2, 1) & 1) == 0; if (!on) continue; if (f.E0 == 0) f.Set(s, y, tone, 0, T); if (f.E1 == 0) f.Set(f.L - 1 - s, y, tone, 0, T); } if (f.K > 0) for (int s = 0; s < f.L; s++) for (int j = 0; j < V(7, 4, 2, 1); j++) { bool on = Sc == 0 ? j == 0 || j == 6 || Abs((s % 12) - 6) == j : Sc == 1 ? j == 0 || j == 3 || (s & 3) < 2 : (s + j & 1) == 0; if (on) f.Set(s, f.Y0 + j, tone, 0, T); } }
            foreach (var o in f.O) { if (o.Box) continue; if (o.Kind == 0) Window(f, o); else if (o.Kind == 4) Hatch(f, o); else Door(f, o); }
        }

        // the sheet becomes a wall
        void Raise(Face f)
        {
            for (int s = 0; s < f.L; s++)
                for (int d = -3; d < T; d++)
                {
                    if (d >= 0 && (f.E0 == 0 && s < d || f.E1 == 0 && f.L - 1 - s < d)) continue; int top = Min(f.Y1, Limit(f, s, d));
                    for (int y = f.Lo[s]; y < top; y++) { int i = y - f.Y0; byte c = f.C[s, i]; if (c == 0 || d < f.A[s, i] || d >= f.E[s, i]) continue; f.G.Set(s, y, d, d == T - 1 && f.A[s, i] < d && f.E[s, i] == T ? inner : c); }
                }
            // a window in a stepped gable may stand higher than the roof behind it: no hole in the back
            if (f.Attic && f.R != null && f.R.Shape == 6) for (int s = 0; s < f.L; s++) { Where(f, s, T, out int x, out int z); int top = Min(f.Y1, Limit(f, s, T - 1)); for (int y = Max(f.Lo[s], f.R.Under(x, z)); y < top; y++) if (f.G.Get(s, y, T - 1) == 0) f.G.Set(s, y, T - 1, wall); }
            foreach (int e in new[] { 0, 1 })
            {
                int kind_ = e == 0 ? f.E0 : f.E1, s0 = e == 0 ? 0 : f.L - 1, o = e == 0 ? -1 : 1; if (kind_ == 2) continue;
                if (kind_ == 1) { if (!f.Attic) for (int k = 1; k <= T; k++) for (int d = 0; d < T; d++) { int top = Min(f.Y1, Limit(f, s0, d)); for (int y = f.Y0; y < top; y++) f.G.Set(s0 + o * k, y, d, inner); } continue; }
                for (int k = 1; k <= 3; k++) for (int d = -3; d < 0; d++) { int top = Min(f.Y1, Limit(f, s0, d)); for (int y = f.Lo[s0]; y < top; y++) { int i = y - f.Y0, A = f.A[s0, i]; if (A <= -k && d >= A && f.C[s0, i] != 0) f.G.Set(s0 + o * k, y, d, f.C[s0, i]); } }
            }
        }

        // ---- under the storeys which stick out ----
        void Jetties()
        {
            foreach (var f in faces)
            {
                if (f.Attic || f.K == 0 || f.W == null) continue; bool bay = f.W.Bay > 0; if (bay ? f.Turn != 0 : f.W.Still || (l.Sides >> f.Turn & 1) == 0 || (f.W.Cut >> f.Turn & 1) != 0) continue; int J = bay ? f.W.Bay : Out[f.K] - Out[f.K - 1]; if (J <= 0 || bay && f.K > f.W.From) continue;
                int yb = f.Y0, hc = V(J > 6 ? 16 : 10, J > 3 ? 8 : 5, J > 1 ? 4 : 2, 1), un = l.Under, p = V(12, 6, 4, 3), jw = V(5, 3, 1, 1), hj = V(5, 3, 1, 1), n = Max(1, (int)Round(f.L / (double)p)); byte cov = kind == 0 ? board : wall;
                bool OnPost(int s, int extra) { if (f.Posts == null) return Mod(s - f.L / 2, V(30, 15, 8, 5)) < V(5, 3, 1, 1); foreach (var q in f.Posts) if (s >= q[0] - extra && s < q[1] + extra) return true; return false; }
                for (int s = 0; s < f.L; s++)
                {
                    bool joist = Mod((int)((s + 0.5) * n / f.L * p), p) < jw || s < jw || s >= f.L - jw, post = OnPost(s, 0);
                    for (int d = 0; d < J; d++)
                    {
                        Where(f, s, d, out int x, out int z); double o = 999; foreach (var r in lv[f.K - 1]) o = Min(o, r.Dist(x, z)); if (o <= 0 || o > J * 1.5) continue; double t = Min(1, o / J);
                        if (un == 2) { double y = hc * Sqrt(Max(0, 1 - t * t * 0.96)); if (o > J) y = Max(1, y); int h = Max(1, (int)Round(y)); bool rib = post && Sc < 3; for (int j = 0; j < h + (rib ? V(1, 1, 0, 0) : 0); j++) f.G.Set(s, yb - 1 - j, d, rib ? wood[0] : j < V(3, 1, 1, 0) && kind == 0 ? stoneLight : cov); }
                        else if (un == 1) { if (joist) for (int j = 0; j < hj; j++) if (!(d == 0 && j >= hj - V(2, 1, 0, 0) && hj > 1)) f.G.Set(s, yb - 1 - j, d, wood[2]); }
                        else if (un == 3) { int hb = V(15, 8, 4, 2); double y = 1 + (hb - 1) * (1 - Sqrt(Max(0, 1 - Sq((d + 0.5) / J)))); if (post) for (int j = 0; j < y; j++) f.G.Set(s, yb - 1 - j, d, wood[0]); else if (joist && Sc < 2) for (int j = 0; j < V(3, 2, 1, 1); j++) f.G.Set(s, yb - 1 - j, d, wood[2]); }
                    }
                }
            }
        }

        // ---- floors and stairs ----
        void Floors()
        {
            int mode = a["inside"], plank = V(6, 3, 2, 1);
            int e = Max(1, T - 1); bool Deep(int k, int x, int z) { for (int dx = -e; dx <= e; dx += e) for (int dz = -e; dz <= e; dz += e) if (!In(k, x + dx, z + dz)) return false; return true; } // inside the walls of the storey: no slit where two wings meet
            void Slab(int at, Rect r, int y0, int y1, byte under, int limitTo) { for (int x = r.X0; x < r.X1; x++) for (int z = r.Z0; z < r.Z1; z++) { if (!Deep(at, x, z)) continue; if (limitTo > 0) { var q = Gov(x, z, at); if (q != null && q.Under(x, z) < y1) continue; } if (y1 - y0 > 1) g.Box(x, y0, z, x + 1, y1 - 1, z + 1, under); g.Box(x, y1 - 1, z, x + 1, y1, z + 1, Mod(x, 2 * plank) < plank ? floor : floor2); } }
            // an empty house has no floors, only the undersides of what hangs out over the street or an open ground storey
            if (mode == 2) for (int k = 1; k < lv.Length; k++) foreach (var r in lv[k]) for (int x = r.X0; x < r.X1; x++) for (int z = r.Z0; z < r.Z1; z++) if (Deep(k, x, z) && (k == 1 && l.Ground == 9 || !Deep(k - 1, x, z))) for (int y = Y[k] - Fs; y < Y[k]; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, y == Y[k] - 1 ? Mod(x, 2 * plank) < plank ? floor : floor2 : board);
            foreach (var w in wings) for (int k = w.From; k <= w.F; k++) { if (mode == 2 && k > w.From) break; if (w.Bay > 0 && k == w.F) break; if (k == 0) { Slab(0, w.G, l.Ground == 9 ? 0 : Max(0, P - Fs), Max(1, P), stone, 0); } else Slab(k - 1 < w.F - 1 ? k : w.F - 1, w.At[k - 1 < w.F - 1 ? k : w.F - 1], Y[k] - Fs, Y[k], board, k == w.F ? 1 : 1); }
            if (mode != 2 && Sc < 3) Stairs();
        }
        void Stairs()
        {
            var r = main.G; int st = V(4, 2, 1, 1), w = V(16, 8, 4, 2), lx = r.X1 - r.X0 - 2 * T, lz = r.Z1 - r.Z0 - 2 * T; bool along = lz >= lx; int len = along ? lz : lx; if (Min(lx, lz) < 2 * w + V(12, 6, 3, 1)) return;
            Roof top = Gov((r.X0 + r.X1) / 2, (r.Z0 + r.Z1) / 2); int flights = top != null && top.Peak - Y[main.F] > V(48, 24, 12, 6) ? main.F : main.F - 1;
            for (int k = 0; k < flights; k++)
            {
                int hi = Y[k + 1] - Y[k], n = (int)Ceiling(hi / (double)st), tread = Clamp((len - V(20, 10, 5, 2)) / n, 1, V(5, 2, 1, 1)); if (tread * n > len) return; int run = tread * n, s0 = Max(0, (len - run) / 2);
                // s runs along the wall, d away from it
                // under a low slope the flight moves away from the wall until its rail fits below the roof
                int d0 = 0, side = along ? 3 : 2, room = (along ? lx : lz) - w - V(10, 5, 2, 1); bool Fit(int d) { for (int i = 0; i < run; i++) foreach (int j in new[] { 0, w - 1 }) { Spot(r, side, T + s0 + i, T + d + j, out int x, out int z); if (Lid(x, z) < Y[k + 1] + (j == 0 ? 1 : V(15, 8, 1, 1))) return false; } return true; }
                while (d0 <= room && !Fit(d0)) d0++; if (d0 > room) return;
                Pen q = r.On(g, side).At(T + s0, 0, T + d0); q.Box(0, Y[k + 1] - Fs, 0, run - V(2, 1, 0, 0), Y[k + 1], w, 0);
                for (int i = 0; i < n; i++) { int y = Min(Y[k + 1], Y[k] + (i + 1) * st); q.Box(i * tread, Max(Y[k], y - st - V(3, 1, 1, 0)), 0, (i + 1) * tread, y, w, wood[1]); }
                if (Sc < 2) for (int i = 0; i < run; i++) { int y = Y[k] + (i / tread + 1) * st, h = V(14, 7, 0, 0); if (i % V(8, 4, 1, 1) == 0) q.Box(i, y, w - 1, i + V(2, 1, 1, 1), y + h, w, wood[0]); q.Box(i, y + h - V(2, 1, 0, 0) - (i % tread == 0 && i > 0 ? st : 0), w - 1, i + 1, y + h, w, wood[2]); if (i % V(8, 4, 1, 1) == 0) q.Box(i, Y[k + 1], w - 1, i + V(2, 1, 1, 1), Y[k + 1] + h, w, wood[0]); q.Box(i, Y[k + 1] + h - V(2, 1, 0, 0), w - 1, i + 1, Y[k + 1] + h, w, wood[1]); }
            }
        }

        // ---- covering the roofs ----
        static void Spot(Rect r, int s, int i, int d, out int x, out int z) { switch (s) { case 0: x = r.X0 + i; z = r.Z0 + d; break; case 1: x = r.X0 + d; z = r.Z1 - 1 - i; break; case 2: x = r.X1 - 1 - i; z = r.Z1 - 1 - d; break; default: x = r.X1 - 1 - d; z = r.Z0 + i; break; } }
        // before a cross gable which stands on the wall line: the eaves end there
        static bool Before(Roof q, Roof r, int x, int z) => q.Front == 0 ? x >= q.I.X0 && x < q.I.X1 && z < r.I.Z0 : q.Front == 1 ? z >= q.I.Z0 && z < q.I.Z1 && x < r.I.X0 : q.Front == 2 ? x >= q.I.X0 && x < q.I.X1 && z >= r.I.Z1 : z >= q.I.Z0 && z < q.I.Z1 && x >= r.I.X1;
        /// <summary>Is this place of a roof inside the rooms under another one?</summary>
        bool Hidden(Roof r, int x, int z, int top)
        {
            bool later = false;
            foreach (var q in roofs)
            {
                if (q == r) { later = true; continue; }
                if (q.On == r) { if (q.I.Has(x, z) && top <= q.Under(x, z) || q.Flush && Before(q, r, x, z)) return true; }
                else if (r.On == q) { if (top <= q.Top(x, z)) return true; }
                else if (q.I.Has(x, z) && (top < q.Top(x, z) || top == q.Top(x, z) && !later) && !q.Small && Room(r, x, z, top)) return true;
                else if (q.Small && !r.Small && q.On != null && q.On != r && q.I.Has(x, z) && top <= q.Under(x, z) && top > q.On.Under(x, z)) return true; // inside a dormer of another roof
            }
            return false;
        }
        // the roof of an annex goes on under a jetty as far as the wall of the ground floor
        bool Room(Roof r, int x, int z, int y)
        {
            if (y > Y[F]) return true; int k = 0; for (int i = F - 1; i > 0 && k == 0; i--) if (y > Y[i] - Fs) k = i;
            foreach (var w in wings) if (w.F > k && w.From <= k && w.At[k].Has(x, z)) { var u = w.At[w.F - 1]; if (u.X0 < r.I.X0 || u.X1 > r.I.X1 || u.Z0 < r.I.Z0 || u.Z1 > r.I.Z1) return true; } return false;
        }
        void Lay(Roof r)
        {
            int nx = r.R.X1 - r.R.X0, nz = r.R.Z1 - r.R.Z0, cv = r.Cover, sw = cv == 2 ? V(6, 3, 2, 2) : cv == 3 ? V(5, 3, 2, 2) : cv == 5 ? V(6, 3, 2, 2) : cv == 7 ? V(13, 7, 4, 2) : cv == 8 ? V(8, 4, 2, 2) : 1; var seen = new bool[nx, nz];
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    int x = r.R.X0 + i, z = r.R.Z0 + j, h = r.H[i, j]; if (Hidden(r, x, z, h)) continue; if (r.Shape == 6 && (r.Gab[0] && j < T || r.Gab[1] && i < T || r.Gab[2] && nz - 1 - j < T || r.Gab[3] && nx - 1 - i < T)) continue;
                    seen[i, j] = true; var p = r.Planes[r.Pi[i, j]]; int e = Min(r.Up(p.Side, x, z), p.P.Length - 1), al = ((p.Side & 1) == 0 ? x : z) + 4096, row = p.Row[e], up = 0, lo = h - r.T; bool lip = p.Lip[e]; byte c = roof;
                    switch (cv)
                    {
                        case 2: case 5: case 7:
                            {
                                int q = al + (int)(Hash(row, 5, seed) * sw), n = q / sw; double v = Hash(n, row, seed + 2); c = v < 0.27 ? roof2 : v > 0.8 ? roof3 : roof;
                                if (Sc == 0 && lip && cv == 2 && (v > 0.6 || q % sw == 0)) up = -1; if (Sc == 0 && lip && cv != 2 && q % sw == 0) up = -1; if (cv == 7 && Sc < 2 && v > 0.45 && v < 0.75) up = 1; break;
                            }
                        case 3: { int q = al + (row & 1) * sw / 2, n = q / sw; double v = Hash(n, row, seed + 2); c = v < 0.22 ? roof2 : v > 0.84 ? roof3 : roof; if (Sc < 2 && lip && q % sw == 0) up = -1; break; }
                        case 4: { int per = V(6, 4, 2, 2), q = al % per; bool high = q < per / 2; if (Sc < 2 && high) up = 1; c = high ? Hash(al / per, row, seed + 2) < 0.2 ? roof3 : roof : roof2; break; }
                        case 6: { double v = Hash(al / V(2, 1, 1, 1), (e + (int)(Hash(al / V(2, 1, 1, 1), 1, seed) * 9)) / V(9, 5, 3, 2), seed); c = v < 0.2 ? roof2 : v > 0.86 ? roof3 : roof; int edge = Min(e, 99); for (int s = 0; s < 4; s++) if (r.Gab[s]) edge = Min(edge, r.Up(s, x, z)); if (Sc == 0) { if (edge == 0) { up = -2; lo += 3; } else if (edge == 1) { up = -1; lo += 1; } } else if (Sc == 1 && edge == 0) { up = -1; lo += 1; } break; }
                        case 8: { int q = al % sw, n = al / sw; c = Hash(n, 3, seed) < 0.35 ? roof2 : Hash(n, 4, seed) < 0.2 ? roof3 : roof; if (q == 0 && Sc < 2) { up = -1; c = roof2; } break; }
                    }
                    g.Box(x, lo, z, x + 1, h - r.T + r.Tb, z + 1, board); g.Box(x, Max(lo, h - r.T + r.Tb), z, x + 1, h + up, z + 1, c);
                }
            bool Seen(int x, int z) => r.R.Has(x, z) && seen[x - r.R.X0, z - r.R.Z0];
            Ridge(r, seen); int bw = V(2, 1, 1, 1);
            // hips
            if (r.Planes.Count > 2) for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++)
                    {
                        if (!seen[i, j]) continue; int p = r.Pi[i, j]; bool hip = false; if (i + 1 < nx) hip |= r.Pi[i + 1, j] != p && (p > 1 || r.Pi[i + 1, j] > 1); if (j + 1 < nz) hip |= r.Pi[i, j + 1] != p && (p > 1 || r.Pi[i, j + 1] > 1); if (i > 0) hip |= Sc == 0 && r.Pi[i - 1, j] != p && (p > 1 || r.Pi[i - 1, j] > 1); if (!hip) continue;
                        int x = r.R.X0 + i, z = r.R.Z0 + j, h = r.H[i, j]; g.Box(x, h - 1, z, x + 1, h + (cv == 6 ? 0 : V(2, 1, 0, 0)), z + 1, ridge);
                    }
            if (r.Small) Cheeks(r); if (r.Cut != 0) Close(r);
            // what is seen from below: rafters under the eaves, purlins under the gable
            if (!r.Small && !r.Porch && r.Shape != 6)
            {
                for (int pi = 0; pi < r.Planes.Count; pi++)
                {
                    int s = r.Planes[pi].Side; if (r.Gab[s]) continue; int n = r.R.Long(s);
                    if (kind == 21 && r.Over > V(8, 4, 2, 1)) { int flat = r.Planes[pi].E + r.Planes[pi].P[0] - r.T - V(2, 1, 1, 0); for (int i = 0; i < n; i++) for (int e = 0; e < r.Over; e++) { Spot(r.R, s, i, e, out int x, out int z); if (Seen(x, z) && !r.I.Has(x, z)) g.Box(x, flat, z, x + 1, r.Under(x, z), z + 1, Mod(i, V(8, 4, 2, 2)) == 0 && Sc < 3 ? board2 : board); } continue; }
                    int step = V(16, 8, 4, 9), w = V(4, 2, 1, 1), hh = V(3, 2, 1, 1); if (Sc == 3 || r.Over < V(6, 3, 2, 9)) continue;
                    for (int i = 0; i < n; i++) if (Mod(i - n / 2 + w / 2, step) < w) for (int e = V(2, 1, 1, 0); e < r.Over; e++) { Spot(r.R, s, i, e, out int x, out int z); if (!Seen(x, z) || r.I.Has(x, z)) continue; int u = r.Under(x, z); g.Box(x, u - hh, z, x + 1, u, z + 1, wood[2]); }
                }
                for (int s = 0; s < 4; s++) if (r.Gab[s] && r.Verge >= V(7, 4, 2, 99) && r.Planes.Count > 1)
                    {
                        int n = r.R.Long(s), sz = V(6, 3, 1, 1), o0 = Offs(r, s, false), o1 = Offs(r, s, true), m = Middle(r, s); var at = new List<int> { o0, n - o1 - sz, m / 2 - sz / 2 }; if (m / 2 - o0 > V(56, 28, 14, 7)) { at.Add((o0 + m / 2) / 2 - sz / 2); at.Add((m / 2 + n - o1) / 2 - sz / 2); }
                        foreach (int i0 in at)
                        {
                            int mu = 99999; for (int i = i0; i < i0 + sz; i++) foreach (int d in new[] { V(3, 2, 1, 1), r.Verge - 1 }) { Spot(r.R, s, Clamp(i, 0, n - 1), d, out int x, out int z); mu = Min(mu, r.Under(x, z)); }
                            for (int i = Max(0, i0); i < i0 + sz && i < n; i++) for (int d = V(3, 2, 1, 1); d < r.Verge; d++) { Spot(r.R, s, i, d, out int x, out int z); if (Seen(x, z)) g.Box(x, mu - sz, z, x + 1, r.Planes.Count > 2 ? mu : Max(mu, r.Under(x, z)), z + 1, wood[1]); }
                        }
                    }
            }
            // boards along the edge of the gable
            if (r.Lap > 0) for (int s = 0; s < 4; s++) if (r.Gab[s])
                    {
                        int n = r.R.Long(s), high = Max(r.T + V(2, 1, 0, 0), (int)Round(r.Lap * Sqrt(1 + Sq(Tan[r.Slope])))), up = V(kind == 0 ? 3 : 2, 1, 0, 0), foot = V(7, 4, 0, 0); byte c = r.Orn == 5 ? frame : wood[0];
                        for (int i = 0; i < n; i++) for (int d = 0; d < bw; d++)
                            {
                                Spot(r.R, s, i, d, out int x, out int z); if (!Seen(x, z)) continue; int h = r.Top(x, z), lo = h + up - high, e = Min(i, n - 1 - i); if (r.Orn == 5 && Sc < 3) lo -= Mod(i, V(6, 4, 2, 2)) < V(3, 2, 1, 1) ? V(3, 1, 1, 0) : 0; if (r.Lap > V(5, 2, 9, 9) && e < foot) lo -= (foot - e) / 2 * (Sc == 0 ? 1 : 0);
                                g.Box(x, lo, z, x + 1, h + up, z + 1, c); if (r.Orn == 5 && Sc < 2 && d == 0) g.Box(x, h + up - V(3, 2, 1, 1), z, x + 1, h + up - V(1, 1, 0, 0), z + 1, shut);
                            }
                    }
        }
        // how far the walls lie in from the edge of the roof at the two ends of a side
        static int Offs(Roof r, int s, bool far) => s == 0 ? far ? r.R.X1 - r.I.X1 : r.I.X0 - r.R.X0 : s == 1 ? far ? r.I.Z0 - r.R.Z0 : r.R.Z1 - r.I.Z1 : s == 2 ? far ? r.I.X0 - r.R.X0 : r.R.X1 - r.I.X1 : far ? r.R.Z1 - r.I.Z1 : r.I.Z0 - r.R.Z0;
        /// <summary>Twice the place of the ridge along a gable side.</summary>
        static int Middle(Roof r, int s) { int n = r.R.Long(s), best = -9999, a = 0, b = 0; for (int i = 0; i < n; i++) { Spot(r.R, s, i, 0, out int x, out int z); int h = r.Top(x, z); if (h > best) { best = h; a = b = i; } else if (h == best) b = i; } return a + b + 1; }
        void Ridge(Roof r, bool[,] seen)
        {
            bool little = r.Small || r.Porch;
            if (r.Planes.Count < 2 || (r.Planes[0].Side ^ r.Planes[1].Side) != 2 || r.Bow > 0) return; bool ax = r.Axis == 0; int len = seen.GetLength(ax ? 0 : 1), wide = seen.GetLength(ax ? 1 : 0), cv = r.Cover, joint_ = V(16, 8, 4, 4); if (Sc == 3 && little) return;
            int H(int u, int v) => ax ? r.H[u, v] : r.H[v, u]; bool Se(int u, int v) => v >= 0 && v < wide && (ax ? seen[u, v] : seen[v, u]); int Pl(int u, int v) => ax ? r.Pi[u, v] : r.Pi[v, u]; int hw = cv == 5 || cv == 7 ? V(2, 1, 0, 0) : little ? V(1, 1, 0, 0) : V(2, 1, 0, 0), rr = cv == 5 || cv == 7 ? V(1, 1, 0, 0) : little ? V(2, 1, 0, 0) : V(3, 2, 1, 0);
            void Put(int u, int v, int y0, int y1, byte c) { int x = r.R.X0 + (ax ? u : v), z = r.R.Z0 + (ax ? v : u); g.Box(x, y0, z, x + 1, y1, z + 1, c); } byte col = cv == 8 ? wood[1] : ridge;
            for (int u = 0; u < len; u++)
            {
                int best = -9999, a0 = 0, a1 = 0; for (int v = 0; v < wide; v++) { int h = H(u, v); if (h > best) { best = h; a0 = a1 = v; } else if (h == best) a1 = v; }
                if (Pl(u, a0) > 1 || !Se(u, a0)) continue; int end = Min(u, len - 1 - u);
                if (cv == 6)
                {
                    int per = V(14, 8, 4, 4), t = Abs(Mod(u, per) - per / 2), deep = V(12, 6, 3, 1) + V(6, 3, 1, 0) - t * V(6, 3, 1, 0) * 2 / per; if (little) deep = deep / 2; for (int v = a0; v >= 0 && best - H(u, v) < deep; v--) if (Se(u, v)) Put(u, v, H(u, v) - 2, H(u, v) + V(2, 1, 0, 0), col); for (int v = a1; v < wide && best - H(u, v) < deep; v++) if (Se(u, v)) Put(u, v, H(u, v) - 2, H(u, v) + V(2, 1, 0, 0), col); continue;
                }
                int m2 = a0 + a1 + 1, v0 = m2 / 2 - hw, v1 = (m2 + 1) / 2 + hw; if (hw == 0) { v0 = a0; v1 = a1 + 1; if (v1 - v0 > 2) { v0 = m2 / 2 - 1; v1 = v0 + 2; } } int lift = (cv == 1 || cv == 4) && !little ? end < V(3, 2, 0, 0) ? V(2, 1, 0, 0) : end < V(7, 0, 0, 0) ? 1 : 0 : 0; bool gap = Sc < 2 && Mod(u, joint_) == 0 && end > 2;
                for (int v = Max(0, v0); v < v1 && v < wide; v++) if (Se(u, v)) Put(u, v, Min(best - 1, H(u, v)), best + rr + lift - (gap ? 1 : 0), gap ? roof2 : col);
            }
        }
        // the sides of a dormer between the big roof and the small one
        /// <summary>Where a wing ends inside another roof but stands higher than it, its open end is walled up.</summary>
        void Close(Roof r)
        {
            int t = V(4, 2, 1, 1); byte c = l.Upper == 1 || l.Upper == 2 ? wall : l.Upper == 5 ? brick : l.Upper == 3 || l.Upper == 4 ? stone : board;
            for (int s = 0; s < 4; s++) if ((r.Cut >> s & 1) != 0) { int n = r.R.Long(s); for (int i = 0; i < n; i++) for (int d = 0; d < t; d++) { Spot(r.R, s, i, d, out int x, out int z); int best = -9999, lo = 0; foreach (var o in roofs) if (o != r && !o.Small && o.Top(x, z) > best) { best = o.Top(x, z); lo = o.Under(x, z); } int hi = r.Under(x, z); if (best < 0 || r.Top(x, z) <= best) continue; for (int y = lo; y < hi; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, l.Upper == 2 && y >= hi - V(5, 3, 1, 0) ? wood[0] : c); } }
        }
        /// <summary>The joints of a wall are filled where a wing covers them: no draught.</summary>
        void Seal()
        {
            int top = 0, o = V(24, 12, 6, 3); foreach (var r in roofs) top = Max(top, r.Peak);
            foreach (var v in wings) for (int s = 0; s < 4; s++) if ((v.Cut >> s & 1) != 0) { var q = v.At[v.F - 1]; int n = q.Long(s); for (int i = -o; i < n + o; i++) { Spot(q, s, i, 0, out int x0, out int z0); Spot(q, s, i, -1, out int x1, out int z1); Spot(q, s, i, -2, out int x2, out int z2); for (int y = 0; y < top; y++) if (g.Get(x1, y, z1) == 0 && g.Get(x0, y, z0) != 0) { byte b = g.Get(x2, y, z2); if (b != 0) g.Set(x1, y, z1, b); } } }
        }
        /// <summary>The underside of the roof over a place in the house.</summary>
        int Lid(int x, int z) { int lid = -9999; foreach (var o in roofs) if (!o.Small && !o.Porch && o.I.Has(x, z)) lid = Max(lid, o.Under(x, z)); return lid < 0 ? 99999 : lid; }
        void Cheeks(Roof r)
        {
            int t = V(4, 2, 1, 1), s0 = r.Front + 1 & 3; byte c = r.Bow > 0 ? roof : l.Upper == 1 || l.Upper == 2 ? wall : l.Upper == 5 ? brick : l.Upper == 3 || l.Upper == 4 ? stone : board;
            foreach (int s in new[] { s0, s0 + 2 & 3 }) { int n = r.I.Long(s); for (int i = 0; i < n; i++) for (int d = 0; d < t; d++) { Spot(r.I, s, i, d, out int x, out int z); int lo = r.On.Under(x, z), hi = r.Under(x, z), into = r.Up2(x, z); if (hi <= lo) continue; byte with = l.Upper == 2 && into < T + V(4, 2, 1, 0) ? wood[0] : c; if (into >= T || r.Flush) g.Box(x, lo, z, x + 1, hi, z + 1, with); else if (into >= 0) for (int y = lo; y < hi; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, with); } }
        }

        // ---- on the top of the gables ----
        static readonly string[] Horse0 = { "....#.....", "...###....", "...#####..", "..#######.", "..########", "..####.###", "..####....", ".####.....", ".####.....", "####......", "####......" }, Horse1 = { "..#...", ".###..", ".#####", ".##.##", "##....", "##...." }, Horse2 = { ".#.", "###", "#.." };
        void Ornament(Roof r)
        {
            for (int s = 0; s < 4; s++)
            {
                if (!r.Gab[s] || r.Planes.Count < 2) continue; int m = Middle(r, s); Spot(r.R, s, m / 2, 0, out int cx, out int cz); int top = r.Top(cx, cz); if (Hidden(r, cx, cz, top)) continue; var q = r.R.On(g, s); bool wideHip = r.Planes.Count > 2; int up = V(kind == 0 ? 3 : 2, 1, 0, 0);
                if (r.Shape == 6) { if (s != 9) Coping(r, s); continue; }
                int c0 = m / 2, c1 = (m + 1) / 2; if (wideHip) { if (r.Orn != 4 || Sc > 2) continue; int into = 0, gx, gz; do { into++; Spot(r.R, s, c0, into, out gx, out gz); } while (r.R.Has(gx, gz) && r.Pi[gx - r.R.X0, gz - r.R.Z0] > 1); if (!r.R.Has(gx, gz)) continue; top = r.Top(gx, gz); q = q.At(0, 0, into - V(1, 1, 0, 0)); }
                if (r.Orn == 3)
                {
                    bool big = !r.Small; int h = big ? V(3, 2, c1 > c0 ? 0 : 1, 0) : V(2, 1, 0, 0), up2 = big ? V(18, 9, 3, 1) : V(8, 4, 1, 1), dn = big ? V(34, 16, 6, 2) : V(16, 8, 3, 1), z0 = -V(1, 1, 0, 0), z1 = V(kind == 0 ? 6 : 5, 3, 1, 1), y = top + up;
                    q.Box(c0 - h, y - dn, z0, c1 + h, y + up2, z1, wood[0]); if (Sc == 3) continue;
                    if (Sc < 2) { int e = 1; q.Box(c0 - h - e, y + up2 - V(4, 2, 1, 1), z0 - e, c1 + h + e, y + up2 - V(2, 1, 1, 1), z1 + e, wood[1]); q.Box(c0 - h - e - V(1, 0, 0, 0), y + up2 - V(2, 1, 0, 0), z0 - e - V(1, 0, 0, 0), c1 + h + e + V(1, 0, 0, 0), y + up2, z1 + e + V(1, 0, 0, 0), wood[1]); }
                    int n = h + 1, st = V(3, 2, 1, 1); for (int i = 0; i < n; i++) { int e = n - 1 - i; int a0 = c0 - e, a1 = c1 + e; if (a1 <= a0) { if (Sc == 2) continue; a0 = c0; a1 = c0 + 1; } int zz = Min(i, (z1 - z0 - 1) / 2); q.Box(a0, y + up2 + i * st, z0 + zz, a1, y + up2 + (i + 1) * st, z1 - zz, i == n - 1 && big && Sc < 2 ? iron : wood[0]); }
                    if (Sc < 2) { q.Box(c0 - h + 1, y - dn - V(3, 2, 0, 0), z0 + 1, c1 + h - 1, y - dn, z1 - 1, wood[2]); if (big) { q.Box(c0 - h - 1, y - V(4, 2, 0, 0) - V(4, 2, 0, 0), z0 - 1, c1 + h + 1, y - V(4, 2, 0, 0), z1, iron); if (Sc == 0) for (int j = 2; j < 14; j++) { int k = j % 6; int w = k < 3 ? k : 5 - k; q.Set(c0 - 1 - w % 2, y + 1 + j - 4, z0 - 1, iron); q.Set(c1 + w % 2, y + 1 + j - 4, z0 - 1, iron); } } }
                }
                else if (r.Orn == 4 && !r.Small)
                {
                    var A = Sc == 0 ? Horse0 : Sc == 1 ? Horse1 : Horse2; if (Sc == 3) { foreach (int i in new[] { c1 > c0 ? c0 - 1 : c0 - 2, c1 > c0 ? c1 : c1 + 1 }) { Spot(r.R, s, i, 0, out int hx, out int hz); int hy = r.Top(hx, hz); q.Box(i, hy > 0 ? Min(hy, top) : top, 0, i + 1, top + 1, 1, wood[0]); } continue; } int t = V(2, 1, 1, 1), n = A.Length;
                    for (int j = 0; j < n; j++) for (int i = 0; i < A[j].Length; i++) if (A[j][i] == '#') { int y = top - V(1, 1, 0, 0) + n - 1 - j; q.Box(c1 - V(2, 1, 0, 0) + i, y, 0, c1 - V(2, 1, 0, 0) + i + 1, y + 1, t, wood[0]); q.Box(c0 + V(2, 1, 0, 0) - 1 - i, y, V(1, 0, 0, 0), c0 + V(2, 1, 0, 0) - i, y + 1, t + V(1, 0, 0, 0), wood[2]); }
                }
                else if (r.Orn == 5 && !r.Small && !r.Porch && Sc < 3)
                {
                    int h = V(3, 1, 0, 0), dn = V(28, 14, 6, 0), y = top + V(1, 0, 0, 0), w0 = c0 - h, w1 = c1 + h; if (w1 <= w0) w1 = w0 + 1; q.Box(w0, y - dn, -1, w1, y, 0, frame); if (Sc < 2) { for (int i = w0; i < w1; i++) if (((i - w0) & 1) == 0 || Sc == 0 && (i == w0 + 2 || i == w1 - 3)) q.Box(i, y - dn - V(3, 2, 0, 0), -1, i + 1, y - dn, 0, frame); double sy = y - dn * 0.55, rr = V(4, 2, 0, 0) + 0.6; for (int i = w0 - 2; i < w1 + 2; i++) for (int j = -5; j < 6; j++) { double e = Sqrt(Sq(i + 0.5 - (c0 + c1) / 2.0) + Sq(j + 0.5)); if (e < rr) q.Set(i, (int)sy + j, -1, ((int)(Atan2(j + 0.5, i + 0.5 - (c0 + c1) / 2.0) * 4 / PI + 8) & 1) == 0 && e > 1 ? shut : frame); } }
                    if (kind == 22 && Sc < 2) { var A = Sc == 0 ? Horse0 : Horse1; int n = A.Length, w = V(4, 2, 1, 1); for (int j = 0; j < n; j++) for (int i = 0; i < A[j].Length; i++) if (A[j][i] == '#') q.Box((c0 + c1) / 2 - w / 2, top + n - 1 - j, V(3, 2, 0, 0) - i - 1, (c0 + c1) / 2 - w / 2 + w, top + n - j, V(3, 2, 0, 0) - i, wood[1]); }
                }
                else if (r.Orn == 2 && Sc < 2 && !r.Small && !r.Porch) q.Box(c0 - V(3, 2, 0, 0), top + up - V(16, 8, 0, 0), -V(1, 0, 0, 0), c1 + V(3, 2, 0, 0), top + up + 1, V(2, 1, 1, 1), wood[0]);
            }
        }
        // stone slabs on the steps of a gable
        void Coping(Roof r, int s)
        {
            foreach (var f in faces) if (f.Attic && f.R == r && f.Turn == s) for (int i = 0; i < f.L; i++) { int t = StepTop(f, i); bool a = i > 0 && StepTop(f, i - 1) < t, b = i < f.L - 1 && StepTop(f, i + 1) < t; int e = V(1, 1, 0, 0); f.G.Box(i - (a || i == 0 ? e : 0), t - V(1, 1, 1, 0), -e, i + 1 + (b || i == f.L - 1 ? e : 0), t + V(2, 1, 0, 0) + (Sc > 1 ? 1 : 0), T + e, stone2); }
        }

        // ---- parts which hang on the walls or stand before them ----
        // K: 1 balcony, 3 three-sided oriel, 4 chimney outside the wall, 5 water wheel, 6 turret
        sealed class Bit { public Face F; public int K, S0, S1, Y, Y1, D, Foot; public double Cx, Cz, R; public bool Oct; }
        readonly List<Bit> bits = new List<Bit>();
        /// <summary>Box oriels are parts of a storey like any other, only without anything under them.</summary>
        void Bays()
        {
            if (l.Oriel != 2 || F < 2 || count > 1 && (index & 1) == 1) return; int up = kind == 21 && a["roof"] == 0 ? F : 2, dp = V(14, 7, 3, 1), top = Y[up] - V(12, 6, 3, 1);
            void One(Wing host, double at, int wide)
            {
                var b = host.At[1]; int x0 = at == 0.5 ? (b.X0 + b.X1 - wide) / 2 : at < 0.5 ? b.X0 + (int)Round((b.X1 - b.X0) * at - wide / 2.0) : b.X1 - (int)Round((b.X1 - b.X0) * (1 - at) - wide / 2.0) - wide; if (b.X1 - b.X0 < wide + V(12, 6, 3, 2)) return;
                var G = new Rect(x0, b.Z0 - dp, x0 + wide, b.Z0); var at2 = new Rect[up]; for (int k = 0; k < up; k++) at2[k] = G; wings.Add(new Wing { G = G, F = up, From = 1, Cut = 4, Still = true, Bay = dp, Top = top, At = at2 }); if (kind != 21 || a["roof"] > 0 || !Shelter(G, top)) Cover(G, 0, 2, 1, top, top, 4, 0.22, 0.2).Foot = Y[1] - V(11, 6, 2, 1);
            }
            if (kind == 1 && plan == 7) { dp = V(12, 6, 3, 1); One(main, 0.27, V(24, 12, 6, 4)); One(main, 0.73, V(24, 12, 6, 4)); return; }
            var hosts = plan == 3 || plan == 4 ? new[] { wings[1] } : plan == 5 ? new[] { wings[1], wings[2] } : plan == 6 ? new[] { wings[0], wings[1] } : plan == 8 ? new[] { wings[1], wings[2] } : new[] { main }; foreach (var h in hosts) One(h, 0.5, V(kind == 21 ? 56 : 44, kind == 21 ? 28 : 22, 12, 6));
        }
        /// <summary>Does the eave of a roof close the top of a bay?</summary>
        bool Shelter(Rect G, int top) { for (int x = G.X0; x < G.X1; x++) for (int z = G.Z0; z < G.Z1; z++) { bool ok = false; foreach (var r in roofs) if (!r.Small && r.R.Has(x, z)) { int u = r.Under(x, z); if (u > 0 && u <= top + V(14, 7, 3, 2)) ok = true; } if (!ok) return false; } return true; }
        void Block(Face f, int s0, int s1, int y0, int y1, int d) { Where(f, s0, -d, out int ax, out int az); Where(f, s1 - 1, -1, out int bx, out int bz); busy.Add(new[] { Min(ax, bx), y0, Min(az, bz), Max(ax, bx) + 1, y1, Max(az, bz) + 1 }); }
        void Hang()
        {
            int cx = (main.G.X0 + main.G.X1) / 2; if (entry != null) Where(front, entry.X0 + entry.W / 2, 0, out cx, out _);
            Face Best(int k, int least) { Face best = null; double d = 1e9; foreach (var f in faces) { if (f.Turn != 0 || (k > 90 ? !f.Attic || f.R.Small || f.R.Shape == 6 : f.Attic || f.K != k) || f.L < least || f.W != null && f.W.Bay > 0) continue; double q = (cx >= f.Ox && cx < f.Ox + f.L ? 0 : 400) + Abs(f.Ox + f.L / 2 - cx) * 0.2 + f.Oz; if (q < d) { d = q; best = f; } } return best; }
            int Mid(Face f, int half) { int c = cx - f.Ox; if (c < half || c > f.L - half) c = f.L / 2; return c; }
            if (l.Tower > 1 && count == 1)
            {
                double r = V(26, 13, 7, 4); var b = plan == 6 || plan == 8 ? wings[plan == 6 ? 1 : 2].At[F - 1] : main.At[F - 1]; double tx = b.X1 - r * 0.3, tz = b.Z0 + r * 0.3; var t = new Bit { K = 6, Cx = tx, Cz = tz, R = r, Y = 0, Y1 = Y[F] + V(26, 13, 6, 3), Oct = l.Tower == 3 }; bits.Add(t); int e = (int)r + V(3, 2, 1, 1); busy.Add(new[] { (int)tx - e, 0, (int)tz - e, (int)tx + e, Y[F] + 6 * B, (int)tz + e });
            }
            if (l.Oriel == 4 && F > 1 && count == 1)
            {
                double r = V(15, 8, 4, 2); var b = main.At[F - 1]; double tx = b.X1 - V(4, 2, 1, 0), tz = b.Z0 + V(4, 2, 1, 0); if (plan == 6 || plan == 8) { b = wings[plan == 6 ? 1 : 2].At[F - 1]; tx = b.X1 - V(4, 2, 1, 0); tz = b.Z0 + V(4, 2, 1, 0); } bits.Add(new Bit { K = 6, Cx = tx, Cz = tz, R = r, Y = Y[1], Y1 = Y[F] + V(14, 7, 3, 2), Foot = V(18, 9, 4, 2), Oct = true }); int e = (int)r + V(2, 1, 1, 0); busy.Add(new[] { (int)tx - e, Y[1] - V(6, 3, 1, 0), (int)tz - e, (int)tx + e, Y[F] + 5 * B, (int)tz + e }); e /= 2; busy.Add(new[] { (int)tx - e, Y[1] - V(18, 9, 4, 2), (int)tz - e, (int)tx + e, Y[1], (int)tz + e });
            }
            if (l.Balc > 1)
                for (int k = 1; k <= (l.Balc == 3 && F > 2 ? 2 : 1); k++)
                {
                    var f = F > k ? Best(k, V(40, 20, 10, 5)) : k == 1 ? Best(99, V(70, 35, 17, 8)) : null; if (f == null) break; int wide = V(44, 22, 12, 6), c = Mid(f, wide / 2), s0 = c - wide / 2, s1 = s0 + wide, y = f.Attic ? f.Y0 : Y[k]; if (l.Balc == 3 && !f.Attic) { s0 = 0; s1 = f.L; } if (f.Attic) { int least = V(46, 23, 11, 6); while (s0 > V(4, 2, 1, 0) && l.Balc == 3 && Limit(f, s0 - 1, 0) > y + least) s0--; while (l.Balc == 3 && s1 < f.L - V(4, 2, 1, 0) && Limit(f, s1, 0) > y + least) s1++; }
                    int dp = l.Balc == 3 ? V(17, 8, 4, 2) : V(14, 7, 3, 2); bits.Add(new Bit { K = 1, F = f, S0 = s0, S1 = s1, Y = y, D = dp }); int w = V(16, 8, 4, 2), h = V(34, 17, 8, 4); if (Limit(f, c - w, 0) < y + h + V(8, 4, 2, 1)) h -= V(6, 3, 1, 1); if (Fits(f, c - w / 2, c + w / 2, y, y + h)) f.O.Add(new Open { X0 = c - w / 2, X1 = c - w / 2 + w, Y0 = y, Y1 = y + h, Kind = 1, Type = 2 });
                }
            if (l.Oriel == 3 && F > 1)
            {
                var f = Best(1, V(56, 28, 14, 8)); int hw = V(24, 12, 6, 3);
                if (f != null)
                {
                    int c = Mid(f, hw + V(6, 3, 1, 1)), k1 = 2; if (kind == 20 && a["oriel"] == 0) c = f.L - hw - V(18, 9, 4, 2); if (F > 2 && Out[2] == Out[1]) k1 = 3; bits.Add(new Bit { K = 3, F = f, S0 = c - hw, S1 = c + hw, Y = Y[1], Y1 = Y[k1] - V(6, 3, 1, 1), D = V(15, 8, 4, 2) }); Block(f, c - hw, c + hw, Y[1] - V(14, 7, 3, 1), Y[k1] + V(12, 6, 3, 2), V(15, 8, 4, 2));
                    foreach (var q in faces) if (q.Turn == 0 && !q.Attic && q.K >= 1 && q.K < k1 && q.Oz == f.Oz && q.Ox <= f.Ox + c - hw && q.Ox + q.L >= f.Ox + c + hw) { int cc = c + f.Ox - q.Ox, i = hw - V(7, 4, 2, 1); q.O.Add(new Open { X0 = cc - i, X1 = cc + i, Y0 = Y[q.K], Y1 = Y[q.K] + V(38, 19, 9, 4), Kind = 3, Box = true }); }
                }
            }
            if (kind == 25 && count == 1)
            {
                foreach (var f in faces) if (f.K == 0 && !f.Attic && f.Turn == 1 && f.L > V(80, 40, 20, 10)) { int r = V(40, 20, 10, 5), c = (int)Round(f.L * 0.45), j = Out[F - 1] - Out[0]; bits.Add(new Bit { K = 5, F = f, S0 = c - r, S1 = c + r, Y1 = 2 * r, D = j + V(20, 10, 5, 3), R = r, Foot = j + V(3, 2, 1, 1) }); Block(f, c - r, c + r, 0, 2 * r + 2, j + V(20, 10, 5, 3)); break; }
            }
            if (l.Chim == 3 || l.Chim == 4 && plan == 7)
            {
                int wide = V(34, 17, 8, 4), J = Out[Max(0, F - 1)] - Out[0], dp = V(14, 7, 4, 2); Bit best = null; double low = 1e9;
                foreach (var f in faces)
                {
                    if (f.K != 0 || f.Attic || f.Turn == 0 || f.L < wide + V(10, 5, 2, 1) || f.W == null || f.W.Bay > 0 || f.R == null) continue; bool under = false; Where(f, f.L / 2, 0, out int hx, out int hz); int up = Highest(hx, hz, f.K); foreach (double at in new[] { 0.5, 0.36, 0.64 }) { int c = (int)Round(f.L * at); if (f.Gable && at == 0.5 && f.W.F > 1) continue; int j = Out[Min(up, F - 1)] - Out[0]; if (f.W.Still) j = 0; int y1 = f.R.Peak + V(12, 6, 3, 2); if (c < wide / 2 || c > f.L - wide / 2) continue; under = false; foreach (var q in roofs) if (q != f.R) foreach (int s in new[] { c - wide / 2, c + wide / 2 - 1 }) { Where(f, s, -j - V(4, 2, 1, 1), out int x, out int z); if (q.Top(x, z) > 0) under = true; } foreach (var q in busy) foreach (int s in new[] { c - wide / 2, c + wide / 2 - 1 }) { Where(f, s, -j - V(4, 2, 1, 1), out int x, out int z); if (x >= q[0] && x < q[3] && z >= q[2] && z < q[5]) under = true; } if (under) continue; double q2 = (f.Turn == 2 ? 30 : f.Turn == 1 ? 0 : 5) + Abs(at - 0.5) * 10 + (kind == 1 && wings.Count > 2 && f.W != wings[2] ? 50 : 0) + f.Oz * 0.01; if (q2 < low) { low = q2; best = new Bit { K = 4, F = f, S0 = c - wide / 2, S1 = c - wide / 2 + wide, Y = up, Y1 = y1, D = dp, Foot = j }; } }
                }
                if (best != null) { bits.Add(best); Block(best.F, best.S0 - V(2, 1, 1, 0), best.S1 + V(2, 1, 1, 0), 0, best.Y1, best.Foot + best.D); }
            }
            if (kind == 26 && a["door"] == 0 && front != null) { int w = V(68, 34, 16, 8), s0 = front.L - w - V(10, 5, 2, 1); front.O.Add(new Open { X0 = s0, X1 = s0 + w, Y0 = P, Y1 = P + V(46, 23, 11, 5), Kind = 3, Type = 2 }); }
        }

        // ---- small parts used in many places ----
        // a curved bracket from the wall out to the depth: high at the wall, thin at its end; its top is at y
        void Knee(Pen q, int x0, int x1, int y, int depth, int high, byte c) { for (int i = 0; i < depth; i++) { double t = (i + 0.5) / depth; int h = Max(V(2, 1, 1, 1), (int)Round(high * (1 - Sqrt(Max(0, 1 - Sq(1 - t)))))); q.Box(x0, y - h, -i - 1, x1, y, -i, c); } }
        // a curved brace between a post and the beam over it: dx, dz say where it goes
        void Brace(Pen q, int x, int y, int z, int dx, int dz, int r, int w, byte c)
        {
            int t = V(4, 2, 1, 1); for (int i = 0; i < r; i++) for (int j = 0; j < r; j++) { double e = Sqrt(Sq(r - i - 0.5) + Sq(r - j - 0.5)); if (e > r + 0.3 || e < r - t) continue; if (dx != 0) { int X = dx > 0 ? x + i : x - 1 - i; q.Box(X, y - r + (r - 1 - j), z, X + 1, y - r + (r - j), z + w, c); } else { int Z = dz > 0 ? z + i : z - 1 - i; q.Box(x, y - r + (r - 1 - j), Z, x + w, y - r + (r - j), Z + 1, c); } }
        }
        // stairs which come down from y = top to the viewer, first a landing
        void Steps2(Pen q, int c, int half, int top, int land, byte body, byte edge)
        {
            int st = V(4, 2, 1, 1), run = V(6, 3, 2, 1), n = (top + st - 1) / st - 1, e = V(1, 0, 0, 0); if (top <= 0) return; void Slab(int y1, int za, int zb) { if (y1 <= 0) return; q.Box(c - half, 0, za, c + half, y1, zb, body); q.Box(c - half - e, y1 - V(2, 1, 1, 1), za - e, c + half + e, y1, zb, edge); }
            Slab(top, -land, 0); for (int i = 1; i <= n; i++) Slab(top - i * st, -land - i * run, -land - (i - 1) * run);
        }
        int Deep(int top, int land) { int st = V(4, 2, 1, 1), run = V(6, 3, 2, 1); return land + ((top + st - 1) / st - 1) * run; }
        void Rail2(Pen q, int x0, int x1, int top, int land)
        {
            int st = V(4, 2, 1, 1), run = V(6, 3, 2, 1), h = V(16, 8, 4, 2), t = V(3, 1, 1, 1), len = Deep(top, land), pw = V(4, 2, 1, 1); if (Sc == 3) return;
            for (int i = 0; i < len; i++) { int z = -1 - i, fl = i < land ? top : top - ((i - land) / run + 1) * st, y = (int)Round(i < land ? top + h : top + h - (i - land + 0.5) * st / run); q.Box(x0, y - t, z, x1, y, z + 1, wood[2]); if (i % V(6, 4, 2, 2) < V(2, 1, 1, 1) && Sc < 2) q.Box(x0, fl, z, x1, y - t, z + 1, wood[0]); if (i >= len - pw || i < pw) q.Box(x0 - V(1, 0, 0, 0), 0, z, x1 + V(1, 0, 0, 0), y + V(4, 2, 1, 0), z + 1, wood[0]); }
        }
        // a wall or a body of rough stone, only its skin is patterned
        void Mason(Pen q, int x0, int y0, int z0, int x1, int y1, int z1) { q.Box(x0, y0, z0, x1, y1, z1, stone); for (int y = y0; y < y1; y++) { for (int x = x0; x < x1; x++) { q.Set(x, y, z0, Rubble(x, y, out _)); q.Set(x, y, z1 - 1, Rubble(x + 77, y, out _)); } for (int z = z0; z < z1; z++) { q.Set(x0, y, z, Rubble(z + 31, y, out _)); q.Set(x1 - 1, y, z, Rubble(z + 131, y, out _)); } } }
        void PlainDoor(Pen q, int c, int y, int z)
        {
            int w = V(16, 8, 4, 2), h = V(34, 17, 8, 4), fr = V(3, 1, 1, 0); q.Box(c - w / 2 - fr, y, z - V(1, 1, 0, 0), c + w / 2 + fr, y + h + fr, z + V(2, 1, 1, 1), wood[0]); for (int x = c - w / 2; x < c + w / 2; x++) q.Box(x, y, z - (Sc < 2 ? 0 : 0), x + 1, y + h, z + V(2, 1, 1, 1), Mod(x - c, V(4, 3, 2, 2)) == 0 ? door2 : door); if (Sc < 2) { for (int x = c - w / 2; x < c + w / 2; x++) for (int j = 0; j < h; j++) q.Set(x, y + j, z - 1, 0); q.Box(c + w / 2 - V(4, 2, 0, 0), y + h / 2 - V(1, 0, 0, 0), z - 1, c + w / 2 - V(2, 1, 0, 0), y + h / 2 + 1, z, gold); }
        }

        // ---- the entrance ----
        void Entrance()
        {
            var f = front; var q = f.G; int dw = entry.W, c = entry.X0 + dw / 2, way = l.Door, top = entry.Y0, pw = V(5, 3, 1, 1); bool gate = far != null;
            if (gate) { Passage(); return; }
            switch (way)
            {
                case 2:
                    {
                        Steps2(q, c, dw / 2 + V(8, 4, 2, 1), top, V(10, 5, 2, 1), stone, stone2); int half = shW, dp = shD, y = shY;
                        if (kind == 1) // shingles in four steps on two posts
                        {
                            byte red = g.C(0x713f36), red2 = g.C(Tint(0x713f36, 0.86)); int n = Sc == 3 ? 2 : 4, th = V(3, 2, 1, 1), dd = dp + V(4, 2, 1, 0); for (int i = 0; i < n; i++) for (int x = c - half - V(6, 3, 1, 0); x < c + half + V(6, 3, 1, 0); x++) q.Box(x, y + (n - 1 - i) * th, -dd * (i + 1) / n, x + 1, y + (n - i) * th, i == 0 ? 0 : -dd * i / n + V(2, 1, 0, 0), Sc < 2 && Mod(x + i * 3, V(6, 3, 2, 2)) == 0 ? red2 : red);
                            foreach (int x in new[] { c - half - V(2, 1, 0, 0), c + half + V(2, 1, 0, 0) - V(4, 2, 1, 1) }) { q.Box(x, 0, -dp, x + V(4, 2, 1, 1), y, -dp + V(4, 2, 1, 1), wood[0]); q.Box(x, y - V(3, 2, 1, 0), -dp, x + V(4, 2, 1, 1), y, 0, wood[2]); } q.Box(c - half - V(2, 1, 0, 0), y - V(3, 2, 1, 0), -dp, c + half + V(2, 1, 0, 0), y, -dp + V(4, 2, 1, 1), wood[1]); break;
                        }
                        foreach (int x in new[] { c - half, c + half - V(4, 2, 1, 1) }) { q.Box(x, y - V(4, 2, 1, 1), -dp, x + V(4, 2, 1, 1), y, f.K == 0 && l.Ground == 10 ? T : 0, wood[2]); Knee(q, x, x + V(4, 2, 1, 1), y - V(4, 2, 1, 1), dp - V(2, 1, 0, 0), V(20, 10, 4, 2), wood[0]); } break;
                    }
                case 3:
                    {
                        int half = shW, dp = shD, y = shY; q.Box(c - half - V(2, 1, 0, 0), 0, -dp - V(2, 1, 0, 0), c + half + V(2, 1, 0, 0), top, 0, stone); q.Box(c - half - V(2, 1, 0, 0), top - V(2, 1, 1, 1), -dp - V(2, 1, 0, 0), c + half + V(2, 1, 0, 0), top, 0, board); Steps2(q.At(0, 0, -dp - V(2, 1, 0, 0)), c, dw / 2 + V(4, 2, 1, 0), Max(0, top - V(4, 2, 1, 1)), V(6, 3, 2, 1), stone, stone2);
                        foreach (int s in new[] { -1, 1 })
                        {
                            int x = s < 0 ? c - half : c + half - pw; q.Box(x, top, -dp, x + pw, y, -dp + pw, wood[0]); Brace(q, s < 0 ? x + pw : x, y - V(4, 2, 1, 1), -dp + V(1, 0, 0, 0), -s, 0, V(14, 7, 3, 1), V(3, 2, 1, 1), wood[2]); q.Box(x, y - V(4, 2, 1, 1), -dp, x + pw, y, 0, wood[2]);
                            int h = V(15, 8, 3, 2); if (Sc < 3) { q.Box(x + V(1, 0, 0, 0), top + h - V(3, 2, 1, 1), -dp + pw, x + pw - V(1, 0, 0, 0), top + h, 0, wood[2]); for (int z = -dp + pw + V(3, 2, 1, 1); z < -V(1, 1, 0, 0); z += V(5, 3, 2, 2)) q.Box(x + V(2, 1, 0, 0), top, z, x + V(4, 2, 1, 1), top + h, z + V(2, 1, 1, 1), wood[0]); if (half - dw / 2 > V(14, 7, 4, 2)) { int a0 = s < 0 ? x + pw : c + dw / 2 + V(4, 2, 1, 1), a1 = s < 0 ? c - dw / 2 - V(4, 2, 1, 1) : x; q.Box(a0, top + h - V(3, 2, 1, 1), -dp + V(1, 0, 0, 0), a1, top + h, -dp + pw - V(1, 0, 0, 0), wood[1]); for (int i = a0 + V(2, 1, 1, 0); i < a1; i += V(5, 3, 2, 2)) q.Box(i, top, -dp + V(2, 1, 0, 0), i + V(2, 1, 1, 1), top + h, -dp + V(4, 2, 1, 1), wood[0]); } }
                        }
                        q.Box(c - half, y - V(4, 2, 1, 1), -dp, c + half, y, -dp + pw, wood[1]); break;
                    }
                case 4:
                    {
                        int R = dw / 2 + V(12, 6, 3, 1), ring = V(6, 3, 1, 1), out_ = V(4, 2, 1, 0), hi = f.K + 1 < Y.Length ? Y[f.K + 1] - Fs - V(2, 1, 0, 0) : entry.Y1 + 9, ys = top + V(20, 10, 5, 2), rise = Min(hi - ring - ys, V(34, 17, 8, 4)); byte st0 = kind == 0 ? board : stone2, st1 = kind == 0 ? board2 : stone;
                        if (out_ > 0) for (int x = c - R - ring; x < c + R + ring; x++) for (int y = top; y <= ys + rise + ring; y++) { double u = Abs(x + 0.5 - c), v = y + 0.5 - ys; bool on = v <= 0 ? u >= R : Sq(u / R) + Sq(v / rise) >= 1 && Sq(u / (R + ring)) + Sq(v / (rise + ring)) <= 1; if (!on) continue; int k = v <= 0 ? y / V(9, 5, 2, 2) : (int)(Atan2(v, u) * V(8, 7, 5, 4)); q.Box(x, y, -out_, x + 1, y + 1, 0, (k & 1) == 0 ? st0 : st1); }
                        if (Sc < 3) { foreach (int s in new[] { -1, 1 }) { int x = s < 0 ? c - R - ring - V(2, 1, 0, 0) : c + R - V(2, 1, 0, 0); q.Box(x, ys - V(5, 3, 1, 1), -out_ - V(2, 1, 0, 0), x + ring + V(4, 2, 0, 0), ys, 0, st0); q.Box(x, top, -out_ - V(2, 1, 0, 0), x + ring + V(4, 2, 0, 0), top + V(6, 3, 1, 1), 0, st1); } q.Box(c - V(4, 2, 1, 1), ys + rise - V(4, 2, 1, 0), -out_ - V(2, 1, 0, 0), c + V(4, 2, 1, 1), ys + rise + ring + V(3, 1, 0, 0), 0, iron); }
                        int half = plan == 6 && f.W == main ? f.L / 2 : Min(f.L / 2, R + ring + V(8, 4, 2, 1)), land = V(12, 6, 3, 1); Steps2(q, c, half, top, land, stone, stone2); Rail2(q, c - half + V(2, 1, 0, 0), c - half + V(5, 2, 1, 1), top, land); Rail2(q, c + half - V(5, 2, 1, 1), c + half - V(2, 1, 0, 0), top, land); break;
                    }
                case 5: { int half = dw / 2 + V(6, 3, 1, 1), len = Max(V(10, 5, 2, 1), top * 2); for (int i = 0; i < len; i++) { int y = (int)Ceiling(top * (1 - i / (double)len)); if (y > 0) for (int x = c - half; x < c + half; x++) q.Box(x, 0, -i - 1, x + 1, y, -i, Hash((x + (i / V(5, 3, 2, 1) & 1) * V(4, 2, 1, 1) + 999) / V(8, 4, 2, 1), i / V(5, 3, 2, 1), seed) < 0.4 ? stone2 : stone); } break; }
                case 6: Flight(); break;
                case 7: Niche(); break;
                default: Steps2(q, c, dw / 2 + V(8, 4, 2, 1), top, V(10, 5, 2, 1), stone, stone2); break;
            }
        }
        // a stair along the wall up to a door above the ground
        void Flight()
        {
            var f = front; int top = entry.Y0, st = V(4, 2, 1, 1), run = V(5, 3, 2, 1), dp = V(24, 12, 6, 3), dw = entry.W, half = dw / 2 + V(9, 5, 2, 1), c = entry.X0 + dw / 2, n = (top + st - 1) / st - 1; bool wide = f.L - c >= c, wooden = l.Ground == 7 || l.Ground == 6 || l.Ground == 2; if (top > V(40, 20, 10, 5)) run = V(4, 2, 1, 1);
            var q = f.G; if (!wide) { Where(f, f.L, 0, out int ox, out int oz); q = f.G.At(2 * c, 0, 0, 0, true); }                // always goes to +x, mirrored when there is more room on the other side
            int x1 = c + half + n * run, rh = V(16, 8, 4, 2), t = V(3, 2, 1, 1), y0 = shY;
            if (!wooden) { Mason(q, c - half, 0, -dp, c + half, top - V(3, 1, 1, 0), 0); q.Box(c - half - V(1, 0, 0, 0), top - V(3, 1, 1, 0), -dp - V(1, 0, 0, 0), c + half, top, 0, stone2); if (top > V(40, 20, 10, 5)) { int aw = V(9, 5, 2, 1), ah = V(26, 13, 6, 3); for (int x = c - aw; x < c + aw; x++) for (int y = 0; y < ah; y++) if (y < ah - aw || Sq(x + 0.5 - c) + Sq(y - ah + aw + 0.5) < aw * aw) q.Box(x, y, -dp, x + 1, y + 1, -V(4, 2, 1, 0), 0); } }
            else { q.Box(c - half, top - V(4, 2, 1, 1), -dp, c + half, top, 0, board); foreach (int x in new[] { c - half, c + half - V(4, 2, 1, 1) }) q.Box(x, 0, -dp, x + V(4, 2, 1, 1), top - V(4, 2, 1, 1), -dp + V(4, 2, 1, 1), wood[0]); if (Sc < 3) for (int x = c - half; x < c + half; x++) q.Box(x, 0, -dp + V(1, 1, 0, 0), x + 1, top - V(4, 2, 1, 1), -dp + V(2, 2, 1, 1), Mod(x - c, V(6, 3, 2, 2)) == 0 ? board2 : board); }
            for (int i = 1; i <= n; i++)
            {
                int xa = c + half + (i - 1) * run, y1 = top - i * st; if (!wooden) { Mason(q, xa, 0, -dp, xa + run, y1, 0); q.Box(xa, y1 - V(2, 1, 1, 1), -dp - V(1, 0, 0, 0), xa + run, y1, 0, stone2); } else { q.Box(xa, y1 - V(2, 1, 1, 1), -dp, xa + run, y1, 0, wood[1]); q.Box(xa, Max(0, y1 - V(8, 4, 2, 2)), -dp, xa + run, y1 - V(2, 1, 1, 1), -dp + V(2, 1, 1, 1), wood[2]); q.Box(xa, Max(0, y1 - V(8, 4, 2, 2)), -V(2, 1, 1, 1), xa + run, y1 - V(2, 1, 1, 1), 0, wood[2]); q.Box(xa, Max(0, y1 - st - V(1, 0, 0, 0)), -dp, xa + V(1, 1, 1, 1), y1, 0, wood[2]); }
            }
            if (Sc < 3)
            {
                // rails: the landing, its closed end and down the stairs
                q.Box(c - half, top + rh - t, -dp, c + half, top + rh, -dp + t, wood[1]); q.Box(c - half, top + rh - t, -dp, c - half + t, top + rh, 0, wood[2]); int bs = V(6, 3, 2, 2), bb = V(3, 1, 1, 1); for (int x = c - half; x < c + half; x += bs) q.Box(x, top, -dp + V(1, 0, 0, 0), x + bb, top + rh - t, -dp + V(2, 1, 1, 1), wood[0]); for (int z = -dp; z < -1; z += bs) q.Box(c - half + V(1, 0, 0, 0), top, z, c - half + V(2, 1, 1, 1), top + rh - t, z + bb, wood[0]);
                for (int i = 0; i < n * run; i++) { int x = c + half + i, y = (int)Round(top + rh - (i + 0.5) * st / run), fl = top - (i / run + 1) * st; q.Box(x, y - t, -dp, x + 1, y, -dp + t, wood[1]); if (i % bs < bb) q.Box(x, fl, -dp + V(1, 0, 0, 0), x + 1, y - t, -dp + V(2, 1, 1, 1), wood[0]); if (i >= n * run - V(4, 2, 1, 1)) q.Box(x, 0, -dp, x + 1, y + V(4, 2, 1, 1), -dp + V(4, 2, 1, 1), wood[0]); }
            }
            int pw = V(5, 2, 1, 1);
                foreach (int x in new[] { c - half, c + half - pw }) { q.Box(x, top, -dp, x + pw, y0, -dp + pw, wood[0]); if (Sc < 2 && kind == 22) foreach (int k in new[] { 18, 34 }) q.Box(x - 1, top + V(k, k / 2, 0, 0), -dp - 1, x + pw + 1, top + V(k + 3, k / 2 + 1, 0, 0), -dp + pw + 1, frame); q.Box(x, y0 - V(3, 2, 1, 1), -dp, x + pw, y0, 0, wood[2]); }
            q.Box(c - half, y0 - V(3, 2, 1, 1), -dp, c + half, y0, -dp + pw, wood[1]);
        }
        // a porch inside the house
        void Niche()
        {
            var q = front.G; int x0 = entry.X0, x1 = entry.X1, dp = Min(V(38, 19, 9, 4), D * B / 2), t = V(4, 2, 1, 1), y0 = P, y1 = Y[1] - Fs, c = (x0 + x1) / 2; if (front.K > 0) { y0 = entry.Y0; y1 = Y[front.K + 1] - Fs; }
            q.Box(x0 - t, y0, T, x0, y1, dp + t, wall); q.Box(x1, y0, T, x1 + t, y1, dp + t, wall); q.Box(x0, y0, dp, x1, y1, dp + t, wall); q.Box(x0, y0, 0, x1, y1, dp, 0); q.Box(x0, entry.Y1, 0, x1, y1, T, wood[1]); q.Box(x0 - V(2, 1, 0, 0), y0 - V(4, 2, 1, 1), 0, x1 + V(2, 1, 0, 0), y0, dp, stone2);
            if (Sc < 2) for (int x = x0 + V(4, 2, 1, 1); x < x1; x += V(12, 6, 3, 2)) q.Box(x, y1 - V(4, 2, 1, 1), T, x + V(4, 2, 1, 1), y1, dp, wood[2]); PlainDoor(q, c, y0, dp);
            for (int x = x0 - t; x < x1 + t; x++) for (int z = T; z < dp + t; z++) for (int y = y1; y < y1 + Fs; y++) if (q.Get(x, y, z) == 0) q.Set(x, y, z, y == y1 + Fs - 1 ? floor : board); // nothing falls into the porch from above
            if (Sc < 3) foreach (int s in new[] { -1, 1 }) { int w = V(8, 4, 2, 1), cc = c + s * (x1 - x0) / 3; if (cc - w / 2 < x0 + 1 || Abs(cc - c) < V(18, 9, 4, 3)) continue; q.Box(cc - w / 2 - V(2, 1, 0, 0), y0 + V(16, 8, 4, 2), dp - V(1, 0, 0, 0), cc + w / 2 + V(2, 1, 0, 0), y0 + V(32, 16, 7, 3), dp + 1, wood[0]); q.Box(cc - w / 2, y0 + V(18, 9, 4, 2), dp - 1, cc + w / 2, y0 + V(30, 15, 7, 3), dp + 1, glass == 0 ? lead : glass); }
            Steps2(q, c, (x1 - x0) / 2 + V(4, 2, 1, 0), y0, V(6, 3, 1, 1), stone, stone2);
            if (Sc < 3) { int b = V(26, 13, 6, 3), h = V(9, 5, 2, 1); q.Box(x0 + V(1, 0, 0, 0), y0 + h - V(2, 1, 1, 1), T, x0 + V(9, 5, 2, 1), y0 + h, T + b, wood[1]); q.Box(x0 + V(1, 0, 0, 0), y0, T + V(1, 0, 0, 0), x0 + V(8, 4, 2, 1), y0 + h, T + V(4, 2, 1, 1), wood[0]); q.Box(x0 + V(1, 0, 0, 0), y0, T + b - V(4, 2, 1, 1), x0 + V(8, 4, 2, 1), y0 + h, T + b - V(1, 0, 0, 0), wood[0]); }
        }
        // the way through under a gate house
        void Passage()
        {
            var q = front.G; int x0 = entry.X0, x1 = entry.X1, len = far.Oz - front.Oz, t = V(7, 4, 2, 1), h = entry.Y1; double c = (x0 + x1) / 2.0, w = x1 - x0; int top = Y[1] - Fs;
            for (int x = x0 - t; x < x1 + t; x++) for (int y = 0; y < top; y++) { double ax = Abs(x + 0.5 - c), hw = l.Arch == 1 ? Arch(5, w, h, y + 0.5, 0) : l.Arch == 2 ? Arch(4, w, h, y + 0.5, 0) : y < h ? w / 2 : -1; if (ax < hw) { q.Box(x, y, 0, x + 1, y + 1, len, 0); continue; } bool near = ax < w / 2 + t && y < h + t; if (near) for (int z = T; z < len - T; z++) q.Set(x, y, z, Ashlar(ax < w / 2 ? x : z, y, out _)); }
            for (int x = x0; x < x1; x++) for (int z = -V(8, 4, 2, 1); z < len + V(8, 4, 2, 1); z++) q.Set(x, 0, z, Hash((x + 999) / V(8, 4, 2, 1) + (z / V(6, 3, 2, 1) & 1) * 7, z / V(6, 3, 2, 1) + 50, seed) < 0.4 ? stone2 : stone3);
        }

        // ---- a house on posts ----
        void Stilts()
        {
            int pw = V(8, 4, 2, 1), bh = V(7, 4, 2, 1), br = V(22, 11, 5, 2), o = V(8, 4, 2, 1), bw = V(4, 2, 1, 1), i0 = (pw - bw) / 2, plank = V(6, 3, 2, 1); var done = new List<Rect>();
            foreach (var w in wings) if (w.From == 0) for (int x = w.G.X0 - o; x < w.G.X1 + o; x++) for (int z = w.G.Z0 - o; z < w.G.Z1 + o; z++) { int s = V(12, 6, 3, 2), k = Mod(x, s), m = Mod(z + (x / s & 1) * s / 2, s); g.Box(x, 0, z, x + 1, Max(1, P), z + 1, Sc == 0 && (k == 0 || m == 0) ? stone3 : Hash(x / s + 500, (z + 999) / s, seed) < 0.35 ? stone2 : stone); }
            foreach (var w in wings)
            {
                if (w.From > 0) continue; var b = w.G; var r = Gov((b.X0 + b.X1) / 2, (b.Z0 + b.Z1) / 2, 0); int y1 = Y[1] - Fs; if (w.F == 1 && r != null) foreach (int x in new[] { b.X0, b.X1 - 1 }) foreach (int z in new[] { b.Z0, b.Z1 - 1 }) if (r.I.Has(x, z)) y1 = Min(y1, r.Under(x, z));
                bool Old(int x, int z, int n) { foreach (var v in done) if (x + n > v.X0 && x < v.X1 && z + n > v.Z0 && z < v.Z1) return true; return false; }
                void Beam(int x0, int z0, int x1, int z1, byte c) { for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) if (!Old(x, z, 1)) g.Box(x, y1 - bh, z, x + 1, y1, z + 1, c); }
                int least = w == main ? 2 : 1, nx = Max(least, (int)Round((b.X1 - b.X0) / (double)V(42, 21, 11, 6))), nz = Max(least, (int)Round((b.Z1 - b.Z0) / (double)V(42, 21, 11, 6)));
                int X(int i) => b.X0 + (int)Round((b.X1 - b.X0 - pw) * i / (double)nx); int Z(int i) => b.Z0 + (int)Round((b.Z1 - b.Z0 - pw) * i / (double)nz);
                for (int i = 0; i <= nx; i++) Beam(X(i), b.Z0, X(i) + pw, b.Z1, wood[2]); for (int j = 0; j <= nz; j++) Beam(b.X0, Z(j), b.X1, Z(j) + pw, wood[1]);
                // boards between the beams and a roof which begins lower than the floor above
                if (w.F == 1 && r != null) for (int x = b.X0; x < b.X1; x++) for (int z = b.Z0; z < b.Z1; z++) if (Min(Min(x - b.X0, b.X1 - 1 - x), Min(z - b.Z0, b.Z1 - 1 - z)) < T && !Old(x, z, 1)) g.Box(x, y1, z, x + 1, Min(Y[1], r.Under(x, z)), z + 1, Mod(x + z, 2 * plank) < plank ? board : board2);
                for (int i = 0; i <= nx; i++) for (int j = 0; j <= nz; j++)
                    {
                        int x = X(i), z = Z(j), e = V(2, 1, 0, 0); bool edge = i == 0 || j == 0 || i == nx || j == nz; if (!edge && (w != main || i % 2 != 0 || nz < 3) || Old(x, z, pw)) continue; g.Box(x - e, Max(1, P), z - e, x + pw + e, P + V(7, 4, 2, 1), z + pw + e, stone2); g.Box(x, P + V(7, 4, 2, 1), z, x + pw, y1 - bh, z + pw, wood[0]);
                        if (i < nx) Brace(g, x + pw, y1 - bh, z + i0, 1, 0, br, bw, wood[1]); if (i > 0) Brace(g, x, y1 - bh, z + i0, -1, 0, br, bw, wood[1]); if (j < nz) Brace(g, x + i0, y1 - bh, z + pw, 0, 1, br, bw, wood[2]); if (j > 0) Brace(g, x + i0, y1 - bh, z, 0, -1, br, bw, wood[2]);
                    }
                done.Add(b);
            }
        }
        // the log room behind wooden arches: the upper storey stands on them, not on the logs
        void Bents(Face f)
        {
            int top = f.Yt, pw = V(6, 3, 1, 1), bh = V(6, 3, 1, 1), L = f.L, from = -V(1, 1, 0, 0); f.All(); f.Over = false; Bar(f, 0, top - bh, L, top, 1, -V(2, 1, 0, 0)); if (L < V(30, 15, 8, 4)) { Bar(f, 0, P, pw, top, 0, from); Bar(f, L - pw, P, L, top, 0, from); return; }
            int n = Max(1, (int)Round(L / (double)V(54, 27, 14, 7))); var at = new List<int> { 0, L - pw }; for (int i = 1; i < n; i++) { int s = (int)Round((L - pw) * i / (double)n); foreach (var o in f.O) if (s < o.X1 + 1 && s + pw > o.X0 - 1) s = s + pw / 2 < o.C ? o.X0 - pw - 1 : o.X1 + 1; at.Add(s); } at.Sort();
            foreach (int s in at) Bar(f, s, P, s + pw, top, 0, -V(2, 1, 0, 0));
            for (int i = 0; i + 1 < at.Count; i++) { int x0 = at[i] + pw, x1 = at[i + 1], w = x1 - x0, h = top - bh - P; if (w < V(12, 6, 3, 2)) continue; double cx = (x0 + x1) / 2.0, rx = w / 2.0, t = V(6, 3, 1, 1), ry = Min(rx * 1.1, h * 0.62), ys = top - bh - ry; for (int s = x0; s < x1; s++) for (int y = P; y < top - bh; y++) { double u = Abs(s + 0.5 - cx) / rx, v = (y + 0.5 - ys) / ry; bool on = v > 0 ? u * u + v * v > Sq(1 - t / Min(rx, ry)) && u * u + v * v <= 1.02 : false; if (on) f.Set(s, y, wood[2], from, T); if (v <= 0 && Abs(s + 0.5 - cx) > rx - V(4, 2, 0, 0)) f.Set(s, y, wood[0], from, T); } }
        }

        void Extras()
        {
            if (l.Ground == 9) Stilts(); if (entry != null) Entrance();
            foreach (var b in bits) switch (b.K) { case 1: Balcony(b); break; case 3: Facet(b); break; case 4: Outside(b); break; case 5: WaterWheel(b); break; case 6: Turret(b); break; }
            Chimneys(); Trade(); Yard(); if (a["inside"] == 1) Furnish();
        }
        void Balcony(Bit b)
        {
            var q = b.F.G; int x0 = b.S0, x1 = b.S1, y = b.Y, dp = b.D, h = V(16, 8, 3, 2), t = V(3, 2, 1, 1), pw = V(4, 2, 1, 1), n = Max(1, (int)Round((x1 - x0 - pw) / (double)V(46, 23, 11, 7))); byte rail = l.Orn == 5 ? wood[1] : wood[0];
            q.Box(x0, y - V(2, 1, 1, 1), -dp, x1, y, 0, board); int js = V(12, 6, 4, 4); if (Sc < 3) for (int x = x0 + js / 3; x < x1; x += js) q.Box(x, y - V(6, 3, 2, 1), -dp - V(1, 1, 0, 0), x + V(4, 2, 1, 1), y - V(2, 1, 1, 1), 0, wood[2]);
            q.Box(x0, y + h - t, -dp, x1, y + h, -dp + t, wood[1]); foreach (int x in new[] { x0, x1 - t }) q.Box(x, y + h - t, -dp, x + t, y + h, 0, wood[2]); if (Sc < 2) q.Box(x0, y + V(2, 1, 0, 0), -dp, x1, y + V(4, 2, 0, 0), -dp + V(2, 1, 1, 1), wood[1]);
            int bs = V(5, 3, 2, 2), bw = V(4, 2, 1, 1); void Slat(Pen p, int at, int z) { for (int j = 0; j < h - t; j++) { int cut = Sc == 0 && (j > 4 && j < 9) ? 1 : 0; p.Box(at + cut, y + j, z, at + bw - cut, y + j + 1, z + 1, l.Orn == 5 ? board : wood[0]); } }
            for (int x = x0 + ((x1 - x0) % bs) / 2; x + bw <= x1; x += bs) Slat(q, x, -dp + V(1, 0, 0, 0)); foreach (int s in new[] { 0, 1 }) { int xx = s == 0 ? x0 + V(1, 0, 0, 0) : x1 - V(2, 1, 1, 1); for (int z = -dp + bs; z < 0; z += bs) q.Box(xx, y, z, xx + 1, y + h - t, Min(0, z + bw), l.Orn == 5 ? board : wood[0]); }
            for (int i = 0; i <= n; i++)
            {
                int x = x0 + (int)Round((x1 - x0 - pw) * i / (double)n); Where(b.F, x + pw / 2, -dp + pw / 2, out int wx, out int wz); int up = 9999; foreach (var r in roofs) if (r.R.Has(wx, wz) && r.Under(wx, wz) > y) up = Min(up, r.Under(wx, wz)); q.Box(x, y - V(6, 3, 2, 1), -dp, x + pw, y + h, -dp + pw, wood[0]);
                foreach (var o in bits) if (o != b && o.K == 1 && o.Y > y) up = Min(up, o.Y - V(2, 1, 1, 1)); if (up < y + V(120, 60, 30, 15) && (x1 - x0 > V(60, 30, 15, 8) || i == 0 || i == n) && b.F.L == x1 - x0) { for (int z = 0; z < pw; z++) for (int s = 0; s < pw; s++) { Where(b.F, x + s, -dp + z, out int ax, out int az); int u = 9999; foreach (var r in roofs) if (r.R.Has(ax, az) && r.Under(ax, az) > y) u = Min(u, r.Under(ax, az)); q.Box(x + s, y + h, -dp + z, x + s + 1, Min(u, Max(up, y + h) + V(12, 6, 3, 2)), -dp + z + 1, wood[0]); } }
                Knee(q, x, x + pw, y - V(4, 2, 1, 1), dp - V(2, 1, 0, 0), V(20, 10, 4, 2), wood[0]);
            }
            if (a.On("flowers") && Sc < 3) for (int x = x0 + pw; x < x1 - pw; x++) for (int j = 0; j < V(7, 4, 2, 1); j++) { bool box = j < V(4, 2, 1, 0); if (!box && j - V(4, 2, 1, 0) > (int)(Dice(x * 7 + y * 31) * V(3, 2, 1, 1))) continue; q.Box(x, y + h - V(3, 2, 1, 1) + j, -dp - V(4, 2, 1, 1), x + 1, y + h - V(3, 2, 1, 1) + j + 1, -dp, box ? wood[0] : Dice(x * 3 + j * 57) < 0.45 ? g.C(0xc23f4a) : g.C(0x4f7a3a)); }
        }
        // a three-sided oriel on a stone foot
        void Facet(Bit b)
        {
            var q = b.F.G; int c = (b.S0 + b.S1) / 2, dp = b.D, hw = (b.S1 - b.S0) / 2, t = V(3, 2, 1, 1), foot = V(16, 8, 3, 1), y0 = b.Y - V(4, 2, 1, 1), y1 = b.Y1, sk = l.Upper == 6 || l.Upper == 7 ? 6 : l.Upper == 2 ? 2 : l.Upper == 3 || l.Upper == 4 ? 4 : 1; byte body = sk == 6 ? board : sk == 4 ? stone : wall, post = sk == 1 ? stone2 : wood[0];
            double Half(int z) => hw - dp + (z + dp) + 0.5;            // z from -dp to -1
            for (int z = -dp; z < 0; z++)
            {
                double w = Half(z); for (int x = c - hw; x < c + hw; x++)
                {
                    double u = Abs(x + 0.5 - c); if (u > w) continue; bool skin = u > w - t * 1.42 || z < -dp + t; double side = z < -dp + 1 ? 0 : 1; if (!skin) { q.Box(x, y0 + V(4, 2, 1, 1), z, x + 1, y1, z + 1, 0); q.Box(x, y0, z, x + 1, y0 + V(4, 2, 1, 1), z + 1, floor); q.Box(x, y1 - V(2, 1, 1, 1), z, x + 1, y1, z + 1, board); continue; }
                    bool corner = z < -dp + V(3, 2, 1, 1) && u > hw - dp - V(3, 1, 1, 0) || u > w - t * 1.42 && z > -V(4, 2, 1, 0);
                    for (int y = y0; y < y1; y++)
                    {
                        byte k = body; int at = 0; for (int f = 0; f < 4; f++) { int fy = b.Y + f * (Y[2] - Y[1]); if (y >= fy + V(16, 8, 3, 2) && y < fy + V(38, 19, 7, 5)) at = 1; if (y >= fy - V(4, 2, 1, 1) && y < fy + V(1, 0, 0, 0)) at = 2; if (y >= fy + V(14, 7, 0, 0) && y < fy + V(16, 8, 0, 0)) at = 2; }
                        if (corner) k = post; else if (at == 2 || y >= y1 - V(4, 2, 1, 0)) k = post == stone2 ? stone2 : wood[1]; else if (at == 1) { bool bar = z < -dp + t ? Mod((int)(u + 0.5), V(9, 5, 3, 2)) == 0 && Sc < 3 : false; k = bar ? frame : glass; if (k == 0) continue; if (!bar && (z == -dp || Sc == 0 && u > w - 1) && Sc < 3) continue; }
                        q.Set(x, y, z, k);
                    }
                }
            }
            // below it a stepped foot, over it a little roof
            for (int j = 0; j < foot; j++) { double k = Sqrt(Max(0, 1 - Sq((j + 0.5) / foot))); int d = Max(1, (int)Round(dp * k)), e = dp - d; for (int z = -d; z < 0; z++) { double w = Half(z - e) - e * 0.4; for (int x = c - hw; x < c + hw; x++) if (Abs(x + 0.5 - c) < w) q.Set(x, y0 - 1 - j, z, (j / V(4, 2, 1, 1) & 1) == 0 ? stone2 : sk == 6 || sk == 2 ? wood[0] : stone); } }
            bool roofed = true; Where(b.F, c, -2, out int px, out int pz); foreach (var r in roofs) if (r.R.Has(px, pz) && r.Under(px, pz) < y1 + dp * 1.4 && r.Under(px, pz) > y1 - V(12, 6, 3, 2)) roofed = false; int st = V(3, 2, 1, 1);
            if (roofed) for (int j = 0; ; j++) { int e = j * V(2, 2, 1, 1) - V(2, 1, 0, 0); if (dp - e <= 0 || j > 40) break; for (int z = -(dp - e); z < 0; z++) { double w = Half(z - Max(e, 0)) - Max(e, 0) * 0.42 + (e < 0 ? -e : 0); if (e < 0) w = hw - dp + (z + dp - e) + 0.5; for (int x = c - hw - 4; x < c + hw + 4; x++) if (Abs(x + 0.5 - c) < w) q.Box(x, y1 + j * st, z, x + 1, y1 + (j + 1) * st, z + 1, (j & 1) == 0 || l.Cover == 1 ? roof : roof2); } }
            else q.Box(c - hw + dp, y1, -dp, c + hw - dp, y1 + V(4, 2, 1, 1), 0, body);
        }
        // a chimney before the wall which grows narrower in steps
        void Outside(Bit b)
        {
            var q = b.F.G; int x0 = b.S0, x1 = b.S1, J = b.Foot, dp = b.D, w = x1 - x0, y1 = b.Y1, s1 = Y[1] - V(10, 5, 3, 1), s2 = Max(s1 + V(30, 15, 7, 4), Y[Min(b.Y + 1, 9)] - V(8, 4, 2, 1)); if (b.Y == 0) { s1 = V(30, 15, 7, 4); s2 = Y[1] - V(12, 6, 3, 1); } bool br = kind == 1 || l.Ground == 5 || l.Ground == 6 && false; byte cap = br ? brick2 : stone2;
            int nar1 = V(5, 3, 1, 1), nar2 = V(5, 2, 1, 0), st = V(2, 2, 1, 1); int Nar(int y) => y < s1 ? 0 : y < s1 + nar1 / st * V(3, 2, 1, 1) + 1 ? Min(nar1, ((y - s1) / V(3, 2, 1, 1) + 1) * st) : y < s2 ? nar1 : Min(nar1 + nar2, nar1 + ((y - s2) / V(3, 2, 1, 1) + 1) * st);
            for (int y = 0; y < y1; y++) { int n = Nar(y), z0 = -J - dp + (n > nar1 ? V(2, 1, 0, 0) : 0); for (int x = x0 + n; x < x1 - n; x++) for (int z = z0; z < -(y < Y[1] ? 0 : J) + (y > Y[Min(b.Y + 1, 9)] ? V(2, 1, 0, 0) : 0); z++) { bool skin = x == x0 + n || x == x1 - n - 1 || z == z0 || z == -J - 1 || y == y1 - 1 || Nar(y + 1) > n; if (!skin && Sc < 2 && z > z0 + 1 && z < -J - 2) { q.Set(x, y, z, br ? brick : stone); continue; } int d = 0; byte c = br ? Bricks(x + z + 64, y) : Rubble(x + z * 3 + 400, y, out d); q.Set(x, y, z, Nar(y + 1) > n ? cap : c); } }
            int m = Nar(y1), ya = y1 - V(3, 2, 1, 0), zz0 = -J - dp + V(2, 1, 0, 0), zz1 = V(2, 1, 0, 0) - J; { int e = V(2, 1, 0, 0); q.Box(x0 + m - e, ya, zz0 - e, x1 - m + e, ya + V(3, 2, 1, 1), zz1 + e, cap); }
            Pots(q, x0 + m, x1 - m, zz0, zz1, ya + V(3, 2, 1, 1));
        }
        void Pots(Pen q, int x0, int x1, int z0, int z1, int y)
        {
            byte p = g.C(kind == 0 ? 0x484b4b : 0xb0633f), dark = g.C(0x25221f); int w = V(6, 3, 1, 1), h = V(9, 5, 2, 1), n = x1 - x0 >= 2 * w + V(4, 2, 1, 1) ? 2 : 1, zc = (z0 + z1) / 2; for (int i = 0; i < n; i++) { int xc = n == 1 ? (x0 + x1) / 2 : i == 0 ? x0 + (x1 - x0) / 4 : x1 - (x1 - x0) / 4; int a0 = xc - w / 2, b0 = zc - w / 2; q.Box(a0, y, b0, a0 + w, y + h, b0 + w, p); if (Sc == 0) { q.Box(a0 - 1, y + h - 3, b0 - 1, a0 + w + 1, y + h - 1, b0 + w + 1, p); foreach (int X in new[] { a0, a0 + w - 1 }) foreach (int Z in new[] { b0, b0 + w - 1 }) q.Box(X, y, Z, X + 1, y + h - 3, Z + 1, 0); q.Box(a0 + 1, y + h - 4, b0 + 1, a0 + w - 1, y + h, b0 + w - 1, 0); q.Box(a0 + 1, y + h - 5, b0 + 1, a0 + w - 1, y + h - 4, b0 + w - 1, dark); } else if (Sc == 1) q.Set(a0 + 1, y + h - 1, b0 + 1, dark); }
        }

        // ---- chimneys on the roof ----
        void Chimneys()
        {
            int t = l.Chim; if (t == 1 || t == 3) return; var m = roofs[0]; foreach (var r in roofs) if (!r.Small && r.Peak > m.Peak && r.Planes.Count > 1) m = r; if (plan == 3 || plan == 4) m = roofs[0]; bool ax = m.Axis == 0; int len = ax ? m.I.X1 - m.I.X0 : m.I.Z1 - m.I.Z0, wide = ax ? m.R.Z1 - m.R.Z0 : m.R.X1 - m.R.X0;
            int w = t == 4 ? V(26, 13, 6, 3) : t == 5 ? V(30, 15, 7, 4) : t == 6 ? V(18, 9, 4, 2) : V(20, 10, 5, 2), d = t == 4 ? w : t == 5 ? V(14, 7, 3, 2) : t == 6 ? w : V(14, 7, 4, 2), many = t == 4 || t == 6 ? 1 : W * D >= 80 ? 2 : 1, made = 0; var used = new List<int>();
            foreach (double at in many == 2 ? new[] { 0.2, 0.8, 0.3, 0.7, 0.12, 0.88, 0.5 } : new[] { 0.72, 0.28, 0.62, 0.38, 0.82, 0.18, 0.5 })
            {
                if (made >= many) break; int u = (int)Round(len * at) + (ax ? m.I.X0 : m.I.Z0); bool near = false; foreach (int o in used) if (Abs(o - u) < len * 0.3) near = true; if (near) continue; int best = -9999, v0 = 0, v1 = 0; for (int v = 0; v < wide; v++) { int x = ax ? u : m.R.X0 + v, z = ax ? m.R.Z0 + v : u, h = m.Top(x, z); if (h > best) { best = h; v0 = v1 = v; } else if (h == best) v1 = v; }
                int mid = (ax ? m.R.Z0 : m.R.X0) + (v0 + v1 + 1) / 2;
                foreach (int side in ax ? new[] { 1, -1 } : new[] { -1, 1 })
                {
                    int off = t == 4 ? V(20, 10, 5, 2) : V(3, 2, 1, 1); int dv = t == 5 || t == 2 || t == 7 ? d : w, a0 = side > 0 ? mid + off : mid - off - dv; int x0 = ax ? u - w / 2 : a0, z0 = ax ? a0 : u - w / 2, x1 = x0 + (ax ? w : dv), z1 = z0 + (ax ? dv : w); int e = V(3, 2, 1, 0); bool free = true; int lo = 9999;
                    foreach (int x in new[] { x0 - e, (x0 + x1) / 2, x1 - 1 + e }) foreach (int z in new[] { z0 - e, (z0 + z1) / 2, z1 - 1 + e }) { int h = m.Top(x, z); if (h < 0) { free = false; continue; } lo = Min(lo, m.Under(x, z)); foreach (var r in roofs) if (r != m && r.R.Has(x, z) && r.Top(x, z) > h) free = false; }
                    if (!free) continue; Stack(x0, z0, x1, z1, lo - V(2, 1, 1, 0), best + (t == 4 ? V(14, 7, 4, 2) : t == 5 ? V(12, 6, 3, 1) : V(18, 9, 4, 3)), t); used.Add(u); made++; break;
                }
            }
        }
        void Stack(int x0, int z0, int x1, int z1, int y0, int y1, int t)
        {
            void Tier(int e, int ya, int yb, int how) { for (int x = x0 - e; x < x1 + e; x++) for (int z = z0 - e; z < z1 + e; z++) { bool skin = x == x0 - e || z == z0 - e || x == x1 + e - 1 || z == z1 + e - 1; for (int y = ya; y < yb; y++) g.Set(x, y, z, how == 1 ? stone2 : how == 2 ? wood[1] : how == 3 ? wall : how == 4 ? skin ? Rubble(x + z * 3 + 900, y, out _) : stone : skin ? Bricks(x + z + 900, y) : brick); } }
            int w = x1 - x0, d = z1 - z0; switch (t)
            {
                case 2: Tier(0, y0, y1, 0); Tier(V(1, 1, 0, 0), y1 - V(6, 3, 2, 1), y1 - V(4, 2, 1, 0), 0); Tier(V(2, 1, 0, 0), y1 - V(2, 1, 1, 0), y1 + V(1, 1, 0, 1), 1); Pots2(x0, z0, x1, z1, y1 + V(1, 1, 0, 1)); break;
                case 7: { Tier(0, y0, y1, 3); Tier(V(1, 1, 0, 0), y1 - V(2, 1, 1, 0), y1, 1); int h = V(8, 4, 2, 1), leg = V(4, 2, 1, 1); foreach (int X in new[] { x0, x1 - leg }) foreach (int Z in new[] { z0, z1 - leg }) g.Box(X, y1, Z, X + leg, y1 + h, Z + leg, wall); bool ax = w >= d; int half = (ax ? d : w) / 2 + V(2, 1, 0, 0), e = V(2, 1, 0, 0), st = V(2, 1, 1, 1); for (int i = 0; i < half; i++) { int y = y1 + h + i * st / V(1, 1, 1, 1); if (ax) g.Box(x0 - e, y, z0 - e + i, x1 + e, y + st, z1 + e - i, roof); else g.Box(x0 - e + i, y, z0 - e, x1 + e - i, y + st, z1 + e, roof); if (i > V(5, 3, 2, 1)) break; } break; }
                case 4:
                    {
                        int st = V(2, 1, 1, 0), n = Sc == 3 ? 2 : Clamp(1 + (Min(w, d) - V(20, 10, 4, 2)) / (2 * st), 2, 4), yy = y0; int first = y0 + w + V(24, 12, 5, 2), high = Max(V(9, 5, 2, 1), (y1 + V(8, 4, 2, 1) - first) / Max(1, n - 1)); for (int i = 0; i < n; i++) { int top = i == 0 ? first : yy + high; Tier(-i * st, yy, top, 0); yy = top; } int e = -(n - 1) * st;
                        Tier(e + V(2, 1, 0, 0), yy, yy + V(4, 2, 1, 1), 2); if (Sc < 2) foreach (int f in new[] { 0, 1 }) for (int i = x0 - e; i < x1 + e; i++) if (Mod(i - x0, V(6, 4, 1, 1)) < V(3, 2, 1, 1)) { g.Box(i, yy - V(4, 2, 0, 0), f == 0 ? z0 - e - 1 : z1 + e, i + 1, yy, f == 0 ? z0 - e : z1 + e + 1, wood[0]); int k = i - x0 + z0; if (k >= z0 - e && k < z1 + e) g.Box(f == 0 ? x0 - e - 1 : x1 + e, yy - V(4, 2, 0, 0), k, f == 0 ? x0 - e : x1 + e + 1, yy, k + 1, wood[0]); }
                        yy += V(4, 2, 1, 1); byte dark = g.C(0x2b2926); g.Box(x0 - e + 1, yy - 1, z0 - e + 1, x1 + e - 1, yy, z1 + e - 1, dark); int p = V(3, 2, 1, 1), ph = V(9, 4, 2, 1); foreach (int X in new[] { x0 - e, x1 + e - p }) foreach (int Z in new[] { z0 - e, z1 + e - p }) g.Box(X, yy, Z, X + p, yy + ph, Z + p, wood[0]); yy += ph; Tier(e + V(2, 1, 0, 0), yy, yy + V(2, 1, 1, 1), 2); yy += V(2, 1, 1, 1);
                        for (int i = 0; ; i++) { int k = i * V(2, 1, 1, 1); if (x0 - e + k >= x1 + e - k) break; g.Box(x0 - e + k, yy, z0 - e + k, x1 + e - k, yy + V(3, 1, 1, 1), z1 + e - k, brick2); yy += V(3, 1, 1, 1); } break;
                    }
                case 5:
                    {
                        int yb = y1 - V(8, 4, 2, 1); Tier(0, y0, yb, 0); Tier(V(1, 1, 0, 0), yb - V(3, 1, 1, 0), yb, 0); bool ax = w >= d; int n = 3, high = V(44, 22, 9, 4); double r = V(5, 3, 1, 1) - 0.1; if (Sc == 3) { g.Box(x0, yb, z0, x0 + 1, yb + high, z1, brick); g.Box(x1 - 1, yb, z0, x1, yb + high, z1, brick); break; }
                        for (int i = 0; i < n; i++) { double c = (ax ? x0 : z0) + (ax ? w : d) * (i + 0.5) / n, o = ax ? (z0 + z1) / 2.0 : (x0 + x1) / 2.0, cx = ax ? c : o, cz = ax ? o : c; int nn = i; g.Fill(cx - r - 3, yb, cz - r - 3, cx + r + 3, yb + high, cz + r + 3, (x, y, z) => { double q = Sqrt(Sq(x - cx) + Sq(z - cz)), k = y - yb; double an = Atan2(z - cz, x - cx) * 4 / PI + 8; double rr = r; if (k > high - V(3, 2, 1, 1) || k < V(2, 1, 0, 0)) rr = r + V(2, 1, 0, 0); else if (k > high - V(6, 3, 2, 1)) rr = r + V(1, 0, 0, 0); if (q > rr) return 0; if (k > high - 1.5 && q < r * 0.5 && Sc < 2) return -1; if (rr > r) return brick; double f = nn == 1 ? an + Abs(k % V(12, 6, 4, 2) - V(6, 3, 2, 1)) * V(1, 2, 2, 2) / 3.0 : nn == 0 ? an + k / V(4, 2, 2, 1) : an - k / V(4, 2, 2, 1); return (((int)Floor(f)) & 1) == 0 ? brick : brick2; }); }
                        break;
                    }
                case 6:
                    {
                        int seg = V(9, 5, 3, 1), n = 0; double dx = 0; for (int y = y0; y < y1 + V(16, 8, 3, 1); y += seg, n++) { double k = (y - y0) / (double)(y1 + V(16, 8, 3, 1) - y0); int e = (int)Round(k * V(4, 2, 1, 0)), o = (int)Round(Sin(k * 5 + seed) * Vd(5, 2.5, 1, 0) * k + dx); for (int x = x0 + e + o; x < x1 - e + o; x++) for (int z = z0 + e; z < z1 - e; z++) for (int j = 0; j < seg; j++) g.Set(x, y + j, z, Rubble(x + z * 3 + 900, y + j, out _)); if (y + seg >= y1 + V(16, 8, 3, 1)) { int f = V(2, 1, 0, 0), yy = y + seg; g.Box(x0 + e + o - f, yy, z0 + e - f, x1 - e + o + f, yy + V(3, 2, 1, 1), z1 - e + f, stone2); int cx = (x0 + x1) / 2 + o, cz = (z0 + z1) / 2, p = V(3, 1, 0, 0); byte pot = g.C(0xb0633f); for (int j = 0; j < V(9, 4, 1, 1); j++) g.Box(cx - p + j / V(4, 3, 9, 9), yy + V(3, 2, 1, 1) + j, cz - p, cx + Max(1, p) + j / V(4, 3, 9, 9), yy + V(3, 2, 1, 1) + j + 1, cz + Max(1, p), pot); } } break;
                    }
            }
        }
        double Vd(double f, double h, double q, double m) => Sc == 0 ? f : Sc == 1 ? h : Sc == 2 ? q : m;
        void Pots2(int x0, int z0, int x1, int z1, int y) { if (x1 - x0 >= z1 - z0) Pots(g, x0, x1, z0, z1, y); else Pots(g.At(0, 0, 0, 1), -z1, -z0, x0, x1, y); }

        // ---- a turret, from the ground or on a foot ----
        void Turret(Bit b)
        {
            double cx = b.Cx, cz = b.Cz, r = b.R; bool oct = b.Oct, timber = l.Upper == 2 && (b.Foot > 0 || l.Ground == 2); int y0 = b.Y, y1 = b.Y1, t = V(5, 3, 1, 1); if (b.Foot > 0) t = V(3, 2, 1, 1); double M(double x, double z) { x = Abs(x - cx); z = Abs(z - cz); return oct ? Max(Max(x, z), (x + z) * 0.7071) : Sqrt(x * x + z * z); }
            bool rubble = b.Foot == 0 && (l.Ground == 3 || kind == 15); int R = (int)Ceiling(r) + V(6, 4, 2, 1);
            for (int x = (int)Floor(cx) - R; x <= cx + R; x++) for (int z = (int)Floor(cz) - R; z <= cz + R; z++)
                {
                    double q = M(x + 0.5, z + 0.5), an = Atan2(z + 0.5 - cz, x + 0.5 - cx), al = an * r, e8 = an / (PI / 4) + 0.5, frac = (e8 - Floor(e8) - 0.5) * PI / 4 * r; if (b.Foot == 0 && q < r + V(2, 1, 1, 0) && q >= r) for (int y = 0; y < P; y++) g.Set(x, y, z, Rubble((int)al + 400, y, out _)); if (q >= r) continue;
                    if (q < r - t) { g.Box(x, y0, z, x + 1, y1, z + 1, 0); for (int k = 0; k <= F; k++) if (Y[k] <= y1 && (b.Foot == 0 || k > 0)) g.Box(x, Y[k] - Fs, z, x + 1, Y[k], z + 1, k == 0 ? stone : floor); continue; }
                    for (int y = y0; y < y1; y++)
                    {
                        byte c = wall; int k = 0; while (k < F && y >= Y[k + 1]) k++; int j = y - Y[k]; if (y < P) c = Rubble((int)al + 400, y, out _); else if (rubble) c = kind == 15 && Hash((int)(al + 400) / V(9, 5, 3, 2), y / V(6, 3, 2, 1), seed) < 0.8 ? wall : Rubble((int)al + 400, y, out _);
                        // windows look away from the house
                        bool outside = !In(Min(k, lv.Length - 1), (int)Round(cx + (r + 6 * B / 16.0) * Cos(an)), (int)Round(cz + (r + 6 * B / 16.0) * Sin(an))); int wy = V(18, 9, 4, 2), wh = V(22, 11, 5, 3); double ww = Vd(5, 2.6, 1.2, 0.8), off = frac; bool here = outside && (oct || true) && (Mod((int)Floor(e8) , 2) == 0 || b.Foot > 0);
                        if (b.Foot > 0) ww = Vd(4, 2.1, 1.1, 0.7); if (timber) { double edge = PI / 8 * r - Abs(frac); if (edge < Vd(2, 1.2, 0.8, 0.6) || j < V(4, 2, 1, 0) || y >= y1 - V(4, 2, 1, 1) || here && Abs(Abs(frac) - ww - 1) < 1 && false || j >= wy - V(3, 2, 1, 1) && j < wy) c = wood[edge < Vd(2, 1.2, 0.8, 0.6) ? 0 : 1]; }
                        if (here && j >= wy && j < wy + wh && Abs(off) < ww + V(2, 1, 0, 0)) { bool rim = Abs(off) >= ww || j < wy + V(2, 1, 0, 0) || j >= wy + wh - V(2, 1, 0, 0); if (rim) { g.Set(x, y, z, frame); continue; } if (q > r - V(2, 1, 0, 0)) { g.Set(x, y, z, 0); continue; } if (Sc == 0 && (Abs(off) < 0.6 || j == wy + wh / 2)) { g.Set(x, y, z, frame); continue; } c = q > r - V(3, 2, 1, 1) ? glass : (byte)0; g.Set(x, y, z, c); continue; }
                        g.Set(x, y, z, c);
                    }
                }
            for (int j = 0; j < b.Foot; j++) { double rr = r * Sqrt(Max(0, 1 - Sq((j + 0.6) / b.Foot))); for (int x = (int)Floor(cx) - R; x <= cx + R; x++) for (int z = (int)Floor(cz) - R; z <= cz + R; z++) if (M(x + 0.5, z + 0.5) < rr) g.Set(x, y0 - 1 - j, z, (j / V(5, 3, 2, 1) & 1) == 0 ? wood[1] : wood[0]); }
            // the pointed roof
            double ov = V(5, 3, 1, 1), high = r * (b.Foot > 0 ? 3.2 : 2.7); int st = V(3, 2, 1, 1), n = (int)(high / st); double Rad(double k) => k >= 1 ? 0 : (r + ov) * (1 - k) + Vd(3, 1.5, 0.4, 0) * Pow(1 - k, 5);
            for (int i = 0; i < n; i++) { double rr = Max(Rad(i / (double)n), Sc == 3 ? 0.8 : 1), rn = Rad((i + 2.0) / n) - V(3, 2, 1, 1); if (i == 0) rn = Min(rn, r - t); for (int x = (int)Floor(cx) - R - 3; x <= cx + R + 3; x++) for (int z = (int)Floor(cz) - R - 3; z <= cz + R + 3; z++) { double q = M(x + 0.5, z + 0.5); if (q >= rr) continue; if (q < rn) { g.Box(x, y1 + i * st, z, x + 1, y1 + (i + 1) * st, z + 1, 0); continue; } double an = (Atan2(z + 0.5 - cz, x + 0.5 - cx) + PI) * (r + ov) / V(6, 3, 2, 1); byte c = l.Cover == 1 ? roof : (Hash((int)(an + (i & 1) * 0.5), i, seed) < 0.3 ? roof2 : roof); g.Box(x, y1 + i * st, z, x + 1, y1 + (i + 1) * st, z + 1, i == 0 && Sc < 2 && q > rr - 2 ? wood[1] : c); } }
            { int X = (int)Floor(cx), Z = (int)Floor(cz), yy = y1 + n * st, w = V(2, 1, 1, 1), h = V(18, 9, 4, 2); g.Box(X - w / 2, yy - V(4, 2, 1, 1), Z - w / 2, X - w / 2 + w, yy + h, Z - w / 2 + w, iron); if (Sc == 0) Ball(g, X, yy + 4, Z, 3, 3, 3, gold); else if (Sc == 1) g.Box(X - 1, yy + 1, Z - 1, X + 2, yy + 3, Z + 2, gold); if (Sc < 3 && b.Foot == 0) { int fl = V(14, 7, 3, 0), fh = V(8, 4, 2, 0); for (int i = 0; i < fl; i++) for (int j = 0; j < fh; j++) if (Abs(j - fh / 2.0 + 0.5) < fh / 2.0 * (1 - i * 0.5 / fl) + 0.3 && !(i > fl * 0.75 && Abs(j - fh / 2.0 + 0.5) < fh * 0.2)) g.Set(X + w / 2 + i + (w > 1 ? 0 : 1), yy + h - fh + j, Z, shut); } }
        }

        // ---- what belongs to a trade ----
        void WaterWheel(Bit b)
        {
            var q = b.F.G; double r = b.R, cy = r + V(2, 1, 1, 0), cx = (b.S0 + b.S1) / 2.0; int z0 = -b.D, z1 = -b.Foot, w = z1 - z0, rim = V(3, 2, 1, 1), n = V(16, 12, 8, 8);
            q.Fill(cx - r - 1, 0, z0, cx + r + 1, cy + r + 1, z1, (x, y, z) =>
            {
                double u = x - cx, v = y - cy, d = Sqrt(u * u + v * v); if (d > r) return 0; double an = Atan2(v, u) / (2 * PI) * n + n; bool side = z < z0 + rim || z > z1 - rim; double f = an - Floor(an), arc = Min(f, 1 - f) * 2 * PI * d / n; if (d > r - V(9, 5, 2, 2) && arc < Vd(1.2, 0.8, 0.6, 0.6)) return wood[1]; if (side && d > r - V(8, 4, 2, 1)) return d > r - V(2, 1, 0, 0) ? wood[2] : wood[0]; if (!side && d > r - V(9, 5, 2, 2) && d < r - V(7, 4, 1, 1)) return wood[2];
                if (d < Vd(6, 3, 1.6, 1)) return side ? iron : wood[0]; if (side && d < r) { for (int k = 0; k < 4; k++) { double t = k * PI / 4 + 0.2; if (Abs(u * Sin(t) - v * Cos(t)) < Vd(1.8, 1, 0.6, 0.5)) return wood[0]; } } return 0;
            });
            int a0 = V(3, 2, 1, 1); q.Box((int)cx - a0, (int)cy - a0, z0 - V(8, 4, 2, 1), (int)cx + a0, (int)cy + a0, 0, wood[2]); foreach (int s in new[] { -1, 1 }) for (int y = 0; y < cy; y++) { int x = (int)Round(cx + s * (cy - y) * 0.3); q.Box(x - V(2, 1, 0, 0), y, z0 - V(7, 4, 2, 1), x + V(2, 1, 1, 1), y + 1, z0 - V(3, 2, 1, 0), wood[0]); }
            // the trough which brings the water
            int yt = (int)(cy + r) + V(3, 2, 1, 1), x1 = (int)cx + V(4, 2, 1, 0), len = (int)r + V(44, 22, 10, 4), tw = V(3, 1, 1, 1); if (Sc < 3) { q.Box(x1 - len, yt, z0, x1, yt + V(2, 1, 1, 1), z1, wood[1]); foreach (int z in new[] { z0, z1 - tw }) q.Box(x1 - len, yt, z, x1, yt + V(8, 4, 2, 1), z + tw, wood[2]); q.Box(x1 - len, yt + V(2, 1, 1, 1), z0 + tw, x1 - V(2, 1, 0, 0), yt + V(6, 3, 1, 1) + (Sc == 2 ? 1 : 0), z1 - tw, g.C(0x6fa3b8)); for (int x = x1 - len + V(3, 2, 1, 1); x < cx - r - V(4, 2, 1, 1); x += V(30, 15, 7, 4)) foreach (int z in new[] { z0, z1 - V(4, 2, 1, 1) }) q.Box(x, 0, z, x + V(4, 2, 1, 1), yt, z + V(4, 2, 1, 1), wood[0]); }
        }
        void Trade()
        {
            // a beam to hoist sacks, over the hatch in the gable
            if (kind != 7) foreach (var f in faces) foreach (var o in f.O) if (o.Kind == 4 && Sc < 3) { int c = (o.X0 + o.X1) / 2, y = o.Y1 + V(5, 3, 1, 1), n = V(26, 13, 6, 0), h = V(2, 1, 0, 0); f.G.Box(c - h, y, -n, c + Max(h, 1), y + V(5, 3, 1, 1), 0, wood[2]); if (Sc < 2) { f.G.Box(c - (Sc == 0 ? 1 : 0), y - V(22, 10, 0, 0), -n + V(4, 2, 0, 0), c + (Sc == 0 ? 0 : 1), y, -n + V(5, 3, 0, 0), g.C(0xb99f6b)); f.G.Box(c - V(2, 1, 0, 0), y - V(25, 12, 0, 0), -n + V(3, 1, 0, 0), c + V(2, 1, 0, 0), y - V(22, 10, 0, 0), -n + V(6, 4, 0, 0), iron); } }
            // sticks which hold the straw on the ridge
            if (kind == 18) foreach (var r in roofs) if (r.Cover == 6 && r.Planes.Count > 1 && !r.Small && Sc < 3) { bool ax = r.Axis == 0; int len = ax ? r.R.X1 - r.R.X0 : r.R.Z1 - r.R.Z0; for (int u = V(6, 3, 2, 0); u < len - V(4, 2, 1, 0); u += V(14, 7, 4, 3)) { int best = -9999, a0 = 0, a1 = 0, wide = ax ? r.R.Z1 - r.R.Z0 : r.R.X1 - r.R.X0; for (int v = 0; v < wide; v++) { int h = ax ? r.H[u, v] : r.H[v, u]; if (h > best) { best = h; a0 = a1 = v; } else if (h == best) a1 = v; } int n = V(12, 6, 3, 2), k = V(6, 3, 1, 1); { int x = r.R.X0 + (ax ? u : a0), z = r.R.Z0 + (ax ? a0 : u); if (Hidden(r, x, z, best) || a1 - a0 > V(5, 4, 3, 2) || (ax ? r.Pi[u, a0] : r.Pi[a0, u]) > 1 || bits.Exists(w => w.K == 6 && Sqrt(Sq(x - w.Cx) + Sq(z - w.Cz)) < w.R + n + V(6, 3, 2, 1))) continue; } for (int s = 0; s < 2; s++) for (int i = -k, old = 0; i < n; i++) { int v = s == 0 ? a0 - i : a1 + i; if (v < 0 || v >= wide) continue; int h = i < 0 ? best - i * V(1, 1, 1, 1) + V(1, 1, 0, 0) : ax ? r.H[u, v] : r.H[v, u]; int x = r.R.X0 + (ax ? u : v), z = r.R.Z0 + (ax ? v : u); int e = V(1, 0, 0, 0); g.Box(x, h + V(1, 0, 0, 0), z, x + (ax ? 1 + e : 1), Max(h + V(3, 2, 1, 1), old), z + (ax ? 1 : 1 + e), wood[2]); old = h + V(1, 0, 0, 0); } } }
            if (kind == 26 && Sc < 3) Forge();
        }
        void Forge()
        {
            var q = main.G.On(g, 0); int L = main.G.X1 - main.G.X0, x0 = L - V(66, 33, 16, 0), z1 = D * B - T, y = P; int w = V(36, 18, 9, 0), d = V(26, 13, 6, 0), h = V(15, 8, 4, 0); int Low() { int v = 99999; for (int i = x0; i < x0 + w; i++) v = Min(v, Lid(main.G.X0 + i, main.G.Z0 + z1 - 1)); return v; } while (z1 > D * B / 2 && Low() < y + V(48, 24, 12, 0)) z1--; int lid = Low(); Mason(q, x0, y, z1 - d, x0 + w, y + h, z1); q.Box(x0 + V(4, 2, 1, 0), y + h - 1, z1 - d + V(4, 2, 1, 0), x0 + w - V(4, 2, 1, 0), y + h, z1 - V(4, 2, 1, 0), g.C(0x2b2624)); for (int i = 0; i < V(60, 20, 5, 0); i++) q.Set(x0 + V(8, 4, 2, 0) + (int)(Dice(i * 3) * (w - V(16, 8, 4, 0))), y + h, z1 - d + V(8, 4, 2, 0) + (int)(Dice(i * 3 + 1) * (d - V(14, 7, 3, 0))), g.C(Dice(i * 3 + 2) < 0.5 ? 0xf08a2c : 0xd9481f));
            int hy = y + V(34, 17, 8, 0), top = Min(Y[1], lid); for (int j = 0; j < top - hy; j++) { int e = Min(j / 2, V(9, 4, 2, 0)); Mason(q, x0 + e, hy + j, z1 - d + e, x0 + w - e, hy + j + 1, z1); } foreach (int x in new[] { x0, x0 + w - V(4, 2, 1, 0) }) q.Box(x, y + h, z1 - V(6, 3, 1, 0), x + V(4, 2, 1, 0), hy, z1, stone);
            // the anvil on its block
            int ax = x0 + w / 2 - V(4, 2, 1, 0), az = z1 - d - V(26, 13, 6, 0); q.Box(ax, y, az, ax + V(8, 4, 2, 0), y + V(8, 4, 2, 0), az + V(8, 4, 2, 0), wood[0]); q.Box(ax + V(1, 1, 0, 0), y + V(8, 4, 2, 0), az + V(2, 1, 0, 0), ax + V(7, 3, 2, 0), y + V(11, 5, 2, 0), az + V(6, 3, 1, 0), iron); q.Box(ax - V(3, 2, 1, 0), y + V(11, 5, 2, 0), az + V(1, 1, 0, 0), ax + V(12, 6, 3, 0), y + V(14, 7, 3, 0), az + V(7, 3, 1, 0), iron);
        }

        // ---- around the house ----
        static readonly string[][] Signs = {
            new[] { "..........", ".######...", ".#oooo####", ".######..#", ".######..#", ".######..#", ".#########", ".######...", ".######...", ".........." }, new[] { "..........", "#########.", "##########", ".#######..", "...###....", "...###....", "..#####...", ".#######..", ".#######..", ".........." },
            new[] { "..........", "..####....", ".#....#...", ".#....#...", "..####....", "...##.....", "...##.....", "...####...", "...##.....", "...####..." }, new[] { "....##....", "..######..", ".##....##.", ".#.#..#.#.", ".#..##..#.", ".##.##.##.", "..##..##..", ".##....##.", ".########.", ".........." } };
        void Lantern(Pen q, int x, int y) // on a hook before the wall, x is its middle
        {
            if (Sc == 3) return; int d = V(8, 4, 2, 0); q.Box(x - (Sc == 0 ? 1 : 0), y, -d, x + 1, y + 1, 0, iron); if (Sc == 0) q.Box(x - 1, y - 5, -1, x + 1, y + 2, 0, iron); byte li = g.C(0xffd27a); if (Sc == 2) { q.Set(x, y - 1, -d, li); return; } int w = V(3, 1, 0, 0), h = V(7, 3, 0, 0), zc = -d; if (Sc == 0) q.Box(x - 1, y - 1, zc - 1, x + 1, y, zc + 1, iron); q.Box(x - w, y - V(3, 1, 0, 0), zc - w, x + w, y - V(1, 0, 0, 0), zc + w, iron); q.Box(x - w + V(1, 0, 0, 0), y - V(3, 1, 0, 0) - h, zc - w + V(1, 0, 0, 0), x + w - V(1, 0, 0, 0), y - V(3, 1, 0, 0), zc + w - V(1, 0, 0, 0), li); if (Sc == 0) { foreach (int X in new[] { x - w, x + w - 1 }) foreach (int Z in new[] { zc - w, zc + w - 1 }) q.Box(X, y - 3 - h, Z, X + 1, y - 3, Z + 1, iron); } q.Box(x - w, y - V(3, 1, 0, 0) - h - 1, zc - w, x + w, y - V(3, 1, 0, 0) - h, zc + w, iron);
        }
        void Yard()
        {
            if (l.Yard < 2 || Sc == 3 && l.Yard < 4 || count > 1 && index % 2 == 1) return; if (entry != null && Sc < 3 && l.Door != 7 && l.Door != 6) { int dw = entry.W, off = dw / 2 + V(l.Door == 4 ? 26 : l.Door == 2 ? 18 : 11, l.Door == 4 ? 13 : l.Door == 2 ? 9 : 6, 3, 1), y = entry.Y0 + V(36, 18, 8, 4); foreach (int s in new[] { -1, 1 }) { int x = entry.X0 + dw / 2 + s * off; if (x > V(3, 2, 1, 1) && x < front.L - V(3, 2, 1, 1) && !front.Holed(x, y - V(4, 2, 1, 1)) && front.G.Get(x, y, 0) != 0 && y < Y[1] - V(10, 5, 2, 1)) Lantern(front.G, x, y); } }
            if (l.Yard == 3 || l.Yard == 4 && (kind == 0 || kind == 25)) Sign();
            if (l.Yard == 4) Things();
        }
        void Sign()
        {
            Face f = null; foreach (var q0 in faces) if (q0.Turn == 0 && !q0.Attic && q0.K == Min(1, F - 1) && (q0.W == null || q0.W.Bay == 0) && (f == null || q0.Oz < f.Oz || q0.Oz == f.Oz && q0.Ox < f.Ox)) f = q0; if (f == null || Sc == 3) return;
            int x = -1, y = f.K > 0 ? Y[1] + V(30, 15, 7, 3) : Y[1] - V(14, 7, 3, 1), d = V(22, 12, 6, 3), h = V(16, 8, 4, 2), t = V(2, 1, 1, 1); var q = f.G; foreach (int at in new[] { V(3, 2, 1, 1), f.L - V(3, 2, 1, 1), f.L / 2 - V(24, 12, 6, 3), f.L / 2 + V(24, 12, 6, 3) }) if (x < 0 && at > 0 && at < f.L && q.Get(at - 1, y, 0) != 0 && q.Get(at - 1, y - V(10, 5, 0, 0), 0) != 0 && q.Get(at - 1, y, -V(8, 4, 2, 1)) == 0) x = at; if (x < 0) return; q.Box(x - 1, y, -d - V(3, 1, 1, 0), x + t - 1, y + V(2, 1, 1, 1), 0, iron); if (Sc < 2) for (int i = 0; i < V(12, 6, 0, 0); i++) q.Box(x - 1, y - V(12, 6, 0, 0) + i, -i - 1, x + t - 1, y - V(12, 6, 0, 0) + i + V(2, 1, 0, 0), -i, iron);
            int z0 = -d - V(1, 0, 0, 0), z1 = z0 + V(16, 9, 4, 2), y1 = y - V(3, 1, 0, 0); if (Sc < 2) foreach (int z in new[] { z0 + V(2, 1, 0, 0), z1 - V(3, 2, 0, 0) }) q.Box(x - 1, y1, z, x, y, z + 1, iron); q.Box(x - 1, y1 - h, z0, x + t - 1, y1, z1, wood[0]); if (Sc < 2) q.Box(x - 1, y1 - h + 1, z0 + 1, x + t - 1, y1 - 1, z1 - 1, board); if (Sc == 0) { var A = Signs[kind == 26 ? 1 : kind == 0 ? 0 : kind == 4 || kind == 25 ? 2 : 3]; for (int j = 0; j < 10; j++) for (int i = 0; i < 10; i++) if (A[j][i] != '.') { byte c = A[j][i] == 'o' ? tone2 : gold; q.Set(x - 2, y1 - 3 - j, z0 + 3 + i, c); q.Set(x + t - 1, y1 - 3 - j, z0 + 3 + i, c); } } else if (Sc == 1) { q.Box(x - 1, y1 - h + 2, z0 + 3, x + t - 1, y1 - 2, z1 - 3, gold); } else q.Set(x - 1, y1 - 2, z0 + 1, gold);
        }
        void Things()
        {
            // free places along the walls of the ground floor
            var free = new List<int[]>(); for (int i = 0; i < faces.Count; i++)
            {
                var f = faces[i]; if (f.K != 0 || f.Attic || l.Ground == 9 || f.Turn == 2 || f.L < V(30, 15, 8, 4)) continue; int from = -1; for (int s = 0; s <= f.L; s++)
                {
                    bool ok = s < f.L; if (ok) { if (entry != null && f == front && s > entry.X0 - V(26, 13, 6, 3) && s < entry.X1 + V(26, 13, 6, 3)) ok = false; foreach (var o in f.O) if (o.Kind > 0 && s > o.X0 - V(4, 2, 1, 1) && s < o.X1 + V(4, 2, 1, 1)) ok = false; if (ok) { Where(f, s, -V(8, 4, 2, 1), out int x, out int z); foreach (var b in busy) if (b[1] < V(20, 10, 5, 3) && x >= b[0] - 1 && x <= b[3] && z >= b[2] - 1 && z <= b[5]) ok = false; if (In(0, x, z)) ok = false; if (g.Get(x, V(3, 1, 0, 0), z) != 0) ok = false; } }
                    if (ok && from < 0) from = s; if (!ok && from >= 0) { if (s - from > V(18, 9, 4, 2)) free.Add(new[] { i, from + V(2, 1, 0, 0), s - V(2, 1, 0, 0) }); from = -1; }
                }
            }
            bool Place(int need, int turn, Action<Pen, int> draw) { int best = -1, score = 0; for (int i = 0; i < free.Count; i++) { int len = free[i][2] - free[i][1]; if (len < need) continue; int q = (faces[free[i][0]].Turn == turn ? 1000 : 500) - len / 8; if (q > score) { score = q; best = i; } } if (best < 0) return false; var u = free[best]; draw(faces[u[0]].G, u[1]); u[1] += need + V(4, 2, 1, 1); return true; }
            int pz = P > 0 ? V(3, 2, 1, 1) : 0;
            Place(V(36, 18, 9, 4), 0, (q, x) => { int L = V(36, 18, 9, 4), h = V(9, 5, 2, 1), d = V(10, 5, 2, 1), z = -pz - d; q.Box(x, h - V(2, 1, 1, 1), z, x + L, h, z + d, wood[1]); foreach (int X in new[] { x + V(3, 1, 0, 0), x + L - V(6, 3, 1, 1) }) q.Box(X, 0, z + V(1, 0, 0, 0), X + V(3, 2, 1, 1), h - V(2, 1, 1, 1), z + d - V(1, 0, 0, 0), wood[0]); if (Sc < 2) { q.Box(x, h + V(5, 3, 0, 0), z + d - V(2, 1, 0, 0), x + L, h + V(10, 5, 0, 0), z + d, wood[1]); foreach (int X in new[] { x + V(3, 1, 0, 0), x + L - V(6, 3, 1, 1) }) q.Box(X, h, z + d - V(2, 1, 0, 0), X + V(3, 2, 1, 1), h + V(5, 3, 0, 0), z + d, wood[0]); } });
            Place(V(30, 15, 5, 2), 0, (q, x) => { int n = Sc == 3 ? 1 : 2; for (int i = 0; i < n; i++) Barrel(q, x + V(7, 4, 1, 1) + i * V(15, 8, 3, 2), 0, -pz - V(7, 4, 1, 1)); if (Sc < 2) Barrel(q, x + V(14, 8, 0, 0), 0, -pz - V(20, 11, 0, 0)); });
            Place(V(40, 20, 9, 4), 1, (q, x) => { int L = V(40, 20, 9, 4), h = V(24, 12, 5, 2), d = V(12, 6, 3, 1), r = V(4, 2, 1, 1), z = -pz - d; byte bark = g.C(0x6a4a30), cut = g.C(0xd0a469), cut2 = g.C(0xb98a52); foreach (int X in new[] { x, x + L - V(2, 1, 1, 1) }) for (int i = 0; i < d; i++) q.Box(X, 0, z + i, X + V(2, 1, 1, 1), h + V(4, 2, 0, 0) + (i + V(4, 2, 1, 0)) / V(3, 2, 2, 1), z + i + 1, wood[0]); for (int i = 0; i < L - V(4, 2, 2, 2); i++) for (int y = 0; y < h; y++) { int row = y / r, k = i + (row & 1) * r / 2, u = k % r, v = y % r; bool rim = Sc == 0 && (u == 0 || v == 0); if (Sc == 0 && u == 0 && v == 0) continue; int dz = (int)(Hash(k / r, row, seed) * V(3, 2, 1, 1)); q.Box(x + V(2, 1, 1, 1) + i, y, z + dz, x + V(3, 2, 2, 2) + i, y + 1, z + d, rim ? bark : Hash(k / r, row, seed + 1) < 0.4 ? cut2 : cut); } if (Sc < 3) for (int j = 0; j < d + V(4, 2, 1, 0); j++) q.Box(x - V(2, 1, 0, 0), h + V(4, 2, 0, 0) + j / V(3, 2, 2, 1), z - V(4, 2, 1, 0) + j, x + L + V(2, 1, 0, 0), h + V(6, 3, 1, 1) + j / V(3, 2, 2, 1), z - V(4, 2, 1, 0) + j + 1, board2); });
            if (kind != 19 && Sc < 2) Place(V(28, 14, 0, 0), 3, (q, x) => { double r = Vd(13, 6.5, 0, 0); q.Fill(x, 0, -pz - V(4, 2, 0, 0), x + 2 * r + 1, 2 * r, -pz, (X, Y0, Z) => { double u = X - x - r, v = Y0 - r, d = Sqrt(u * u + v * v); if (d > r) return 0; if (d > r - 1) return iron; if (d > r - V(3, 2, 0, 0)) return wood[2]; if (d < Vd(3, 1.6, 0, 0)) return wood[0]; if (Z < -pz - V(3, 1, 0, 0) || Z > -pz - V(1, 0, 0, 0)) return 0; for (int k = 0; k < 4; k++) { double t = k * PI / 4; if (Abs(u * Sin(t) - v * Cos(t)) < Vd(1, 0.6, 0, 0)) return wood[0]; } return 0; }); });
        }
        void Barrel(Pen q, int cx, int y, int cz)
        {
            if (Sc > 1) { q.Box(cx - 1, y, cz - 1, cx + 1, y + V(0, 0, 4, 2), cz + 1, wood[0]); if (Sc == 2) q.Box(cx - 1, y + 1, cz - 1, cx + 1, y + 2, cz + 1, iron); return; } int h = V(18, 9, 0, 0); double r0 = Vd(5, 2.6, 0, 0), r1 = Vd(6.6, 3.5, 0, 0); q.Fill(cx - r1, y, cz - r1, cx + r1, y + h, cz + r1, (x, Y0, z) => { double k = (Y0 - y) / h * 2 - 1, r = r1 - (r1 - r0) * k * k, d = Sqrt(Sq(x - cx) + Sq(z - cz)); if (d > r) return 0; if (d < r - V(2, 1, 0, 0) && Y0 > y + h - 1) return 0; double j = Y0 - y; bool hoop = Sc == 0 ? j > 2 && j < 4 || j > 14 && j < 16 : j > 1 && j < 2 || j > 7 && j < 8; return hoop && d > r - 1.2 ? iron : (Mod((int)Floor(Atan2(z - cz, x - cx) * r1 / V(3, 2, 1, 1) + 40), 2) == 0 ? wood[0] : wood[1]); });
        }

        // ---- inside ----
        void Furnish()
        {
            if (Sc > 1) return; for (int k = 0; k < main.F; k++)
            {
                if (k == 0 && l.Ground == 9) continue; var r = main.At[k]; var n = new Rect(r.X0 + T, r.Z0 + T, r.X1 - T, r.Z1 - T); int y = Y[k], lx = n.X1 - n.X0, lz = n.Z1 - n.Z0; bool along = lz >= lx; var back = n.On(g, 2); var side = n.On(g, along ? 1 : 0); int m = lx / 2; int low = 99999; bool Free(Pen q, int s, int x0, int x1, int d, int h) { low = 99999; for (int x = x0; x < x1; x++) foreach (int z in new[] { 0, d / 2, d - 1 }) { if (q.Get(x, y + 1, z) != 0 || q.Get(x, y - 1, z) == 0) return false; Spot(n, s, x, z, out int ax, out int az); low = Min(low, Lid(ax, az)); } return low >= y + h; }
                byte cloth = shut, linen = g.C(0xe6e0d0);
                if (k == 0)
                {
                    if (far != null) continue; int hw = V(20, 10, 0, 0), hd = V(12, 6, 0, 0); if (Free(back, 2, m - hw, m + hw, hd, V(36, 18, 0, 0))) { Mason(back, m - hw, y, 0, m + hw, y + V(30, 15, 0, 0), hd); back.Box(m - V(12, 6, 0, 0), y + V(2, 1, 0, 0), V(2, 1, 0, 0), m + V(12, 6, 0, 0), y + V(20, 10, 0, 0), hd, 0); back.Box(m - hw - V(2, 1, 0, 0), y + V(30, 15, 0, 0), 0, m + hw + V(2, 1, 0, 0), y + V(33, 16, 0, 0), hd + V(2, 1, 0, 0), wood[1]); for (int j = 0; y + V(33, 16, 0, 0) + j < Min(Y[1] - Fs, low); j++) { int e = Min(hw / 2, j / 2 + V(3, 1, 0, 0)); back.Box(m - hw + e, y + V(33, 16, 0, 0) + j, 0, m + hw - e, y + V(34, 17, 0, 0) + j, Max(V(5, 3, 0, 0), hd - j / 3), stone); } for (int i = 0; i < V(5, 3, 0, 0); i++) back.Box(m - V(8, 4, 0, 0), y + V(2, 1, 0, 0) + i * V(2, 1, 0, 0), V(3, 2, 0, 0) + i % V(2, 1, 1, 1), m + V(8, 4, 0, 0), y + V(4, 2, 0, 0) + i * V(2, 1, 0, 0), V(6, 3, 0, 0) + i % V(2, 1, 1, 1), i > 1 ? g.C(0xf08a2c) : wood[0]); }
                    int tx = (n.X0 + n.X1) / 2, tz = n.Z0 + lz / 2, tl = V(32, 16, 0, 0), tw = V(16, 8, 0, 0), th = V(13, 6, 0, 0); var q = g.At(tx, y, tz, along ? 1 : 0); int busy2 = 0; for (int x = -tl / 2; x < tl / 2; x++) if (q.Get(x, 1, -tw) != 0 || q.Get(x, 1, tw) != 0 || q.Get(x, 1, 0) != 0) busy2++; if (busy2 == 0) { q.Box(-tl / 2, th - V(2, 1, 0, 0), -tw / 2, tl / 2, th, tw / 2, wood[1]); foreach (int x in new[] { -tl / 2 + 2, tl / 2 - 2 - V(3, 2, 0, 0) }) q.Box(x, 0, -tw / 2 + V(2, 1, 0, 0), x + V(3, 2, 0, 0), th - V(2, 1, 0, 0), tw / 2 - V(2, 1, 0, 0), wood[0]); foreach (int s in new[] { -1, 1 }) { int z = s < 0 ? -tw / 2 - V(9, 5, 0, 0) : tw / 2 + V(3, 2, 0, 0); q.Box(-tl / 2, V(6, 3, 0, 0), z, tl / 2, V(8, 4, 0, 0), z + V(6, 3, 0, 0), wood[2]); foreach (int x in new[] { -tl / 2 + 2, tl / 2 - 2 - V(3, 2, 0, 0) }) q.Box(x, 0, z, x + V(3, 2, 0, 0), V(6, 3, 0, 0), z + V(6, 3, 0, 0), wood[0]); } q.Box(-V(2, 1, 0, 0), th, -V(2, 1, 0, 0), V(2, 1, 0, 0), th + V(5, 3, 0, 0), V(2, 1, 0, 0), gold); }
                    int cw = V(30, 15, 0, 0), cd = V(9, 5, 0, 0), ch = V(34, 17, 0, 0), len = along ? lz : lx, cc = len / 4 - cw / 2; if (cc > 0 && Free(side, along ? 1 : 0, cc, cc + cw, cd, ch)) { side.Box(cc, y, 0, cc + cw, y + ch, cd, wood[0]); for (int i = 1; i < 4; i++) { int ya = y + ch * i / 4 + V(1, 1, 0, 0), yb = y + ch * (i + 1) / 4 - V(1, 0, 0, 0); side.Box(cc + V(2, 1, 0, 0), ya, V(2, 1, 0, 0), cc + cw - V(2, 1, 0, 0), yb, cd, 0); for (int x = cc + V(3, 2, 0, 0); x < cc + cw - V(4, 2, 0, 0); x += V(5, 3, 0, 0)) side.Box(x, ya, V(3, 2, 0, 0), x + V(3, 2, 0, 0), ya + V(4, 2, 0, 0), V(6, 4, 0, 0), Dice(x * 7 + i) < 0.5 ? linen : g.C(0xb0633f)); } }
                }
                else
                {
                    int bl = V(32, 16, 0, 0), bw = V(18, 9, 0, 0); foreach (int x in new[] { V(8, 4, 0, 0), lx - V(8, 4, 0, 0) - bw }) if (Free(back, 2, x, x + bw, bl, V(18, 9, 0, 0))) { back.Box(x, y, 0, x + bw, y + V(18, 9, 0, 0), V(2, 1, 0, 0), wood[0]); back.Box(x, y + V(3, 1, 0, 0), 0, x + bw, y + V(6, 3, 0, 0), bl, wood[1]); foreach (int X in new[] { x, x + bw - V(2, 1, 0, 0) }) back.Box(X, y, bl - V(2, 1, 0, 0), X + V(2, 1, 0, 0), y + V(10, 5, 0, 0), bl, wood[0]); back.Box(x + V(1, 1, 0, 0), y + V(6, 3, 0, 0), V(2, 1, 0, 0), x + bw - V(1, 1, 0, 0), y + V(9, 4, 0, 0) + (Sc == 1 ? 1 : 0), bl - V(2, 1, 0, 0), linen); back.Box(x + V(1, 0, 0, 0), y + V(6, 3, 0, 0), V(12, 6, 0, 0), x + bw - V(1, 0, 0, 0), y + V(10, 5, 0, 0), bl - V(2, 1, 0, 0), cloth); back.Box(x + V(3, 2, 0, 0), y + V(9, 4, 0, 0), V(3, 2, 0, 0), x + bw - V(3, 2, 0, 0), y + V(11, 6, 0, 0), V(9, 5, 0, 0), linen); }
                    int c0 = m - V(12, 6, 0, 0); if (Free(back, 2, c0, c0 + V(24, 12, 0, 0), V(12, 6, 0, 0), V(12, 6, 0, 0))) { back.Box(c0, y, V(1, 0, 0, 0), c0 + V(24, 12, 0, 0), y + V(11, 6, 0, 0), V(12, 6, 0, 0), wood[0]); foreach (int x in new[] { c0 + V(4, 2, 0, 0), c0 + V(18, 9, 0, 0) }) back.Box(x, y, V(12, 6, 0, 0), x + V(2, 1, 0, 0), y + V(11, 6, 0, 0), V(13, 7, 0, 0), iron); }
                    for (int x = n.X0 + lx / 4; x < n.X1 - lx / 4; x++) for (int z = n.Z0 + lz / 3; z < n.Z1 - lz / 3; z++) if (g.Get(x, y, z) == 0 && g.Get(x, y - 1, z) != 0) { bool e = x < n.X0 + lx / 4 + 2 || x >= n.X1 - lx / 4 - 2 || z < n.Z0 + lz / 3 + 2 || z >= n.Z1 - lz / 3 - 2; g.Set(x, y, z, e ? linen : cloth); }
                }
            }
        }
    }

    // ---- crooked with age: every layer is moved sideways a little, never by more than one voxel from the one below ----
    static void Crumbs(GeneratedShape s, int most)
    {
        // at the small sizes a part can lose the wall it hung on: such crumbs in the air go
        if (!s.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; int nx = x1 - x0 + 3, nz = z1 - z0 + 3; long vol = (long)nx * nz * (y1 - y0 + 3); if (vol > 200_000_000) return;
        var has = new ulong[(vol >> 6) + 1]; var all = new List<int>(); s.Visit((x, y, z, v) => { int i = ((y - y0 + 1) * nz + z - z0 + 1) * nx + x - x0 + 1; has[i >> 6] |= 1UL << (i & 63); all.Add(i); });
        var near = new List<int>(); for (int e = 0; e < 27; e++) if (e != 13) near.Add(((e / 9 - 1) * nz + e / 3 % 3 - 1) * nx + e % 3 - 1); var step = near.ToArray(); var stack = new Stack<int>(); var piece = new List<int>();
        foreach (int first in all)
        {
            if ((has[first >> 6] >> (first & 63) & 1) == 0) continue; piece.Clear(); has[first >> 6] &= ~(1UL << (first & 63)); stack.Push(first); bool ground = false;
            while (stack.Count > 0) { int i = stack.Pop(); if (piece.Count <= most) piece.Add(i); if (i / nx / nz - 1 + y0 <= 0) ground = true; foreach (int d in step) { int q = i + d; if ((has[q >> 6] >> (q & 63) & 1) == 0) continue; has[q >> 6] &= ~(1UL << (q & 63)); stack.Push(q); } }
            if (!ground && piece.Count <= most) foreach (int i in piece) s.Set(i % nx - 1 + x0, i / nx / nz - 1 + y0, i / nx % nz - 1 + z0, 0);
        }
    }
    // ---- no draught: where a slit narrower than k voxels leads from outside into a room (a place where a cube of one block fits), its mouth is filled; 64 voxels at a time ----
    static void Tight(GeneratedShape s, int k, int room)
    {
        if (!s.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; int m = k + 1, nx = x1 - x0 + 1 + 2 * m, nz = z1 - z0 + 1 + 2 * m, ny = y1 - y0 + 1 + m, W = nx + 63 >> 6, L = nz * W; if ((long)L * ny > 40_000_000) return; int all = L * ny;
        var air = new ulong[all]; ulong end = (nx & 63) == 0 ? ulong.MaxValue : (1UL << (nx & 63)) - 1; for (int i = 0; i < all; i++) air[i] = i % W == W - 1 ? end : ulong.MaxValue;
        s.Visit((x, y, z, v) => { int b = x - x0 + m; air[((y - y0) * nz + z - z0 + m) * W + (b >> 6)] &= ~(1UL << (b & 63)); });
        ulong Next(ulong[] a, int i, int j) => a[i] >> j | (i % W < W - 1 ? a[i + 1] << 64 - j : 0); ulong Back(ulong[] a, int i, int j) => a[i] << j | (i % W > 0 ? a[i - 1] >> 64 - j : 0);
        // Fit: the corners of all cubes that find room in the air; Fat: the cubes again from their corners
        ulong[] Fit(ulong[] a, int size) { var e = (ulong[])a.Clone(); for (int n = 1; n < size;) { int j = Min(n, size - n); n += j; for (int r = 0; r < all; r += W) { int l = r + W - 1; for (int w = r; w < l; w++) e[w] &= e[w] >> j | e[w + 1] << 64 - j; e[l] &= e[l] >> j; } for (int y = 0; y < all; y += L) { int i = y, stop = y + L - j * W; for (; i < stop; i++) e[i] &= e[i + j * W]; for (; i < y + L; i++) e[i] = 0; } { int i = 0, stop = all - j * L; for (; i < stop; i++) e[i] &= e[i + j * L]; for (; i < all; i++) e[i] = 0; } } return e; }
        ulong[] Fat(ulong[] a, int size) { var e = (ulong[])a.Clone(); for (int n = 1; n < size;) { int j = Min(n, size - n); n += j; for (int r = 0; r < all; r += W) { for (int w = r + W - 1; w > r; w--) e[w] |= e[w] << j | e[w - 1] >> 64 - j; e[r] |= e[r] << j; } for (int y = 0; y < all; y += L) for (int i = y + L - 1; i >= y + j * W; i--) e[i] |= e[i - j * W]; for (int i = all - 1; i >= j * L; i--) e[i] |= e[i - j * L]; } return e; }
        void Spread(ulong[] r, ulong[] p)
        {
            var wait = new bool[ny * nz]; var q = new Queue<int>(); for (int i = 0; i < all; i++) if (r[i] != 0 && !wait[i / W]) { wait[i / W] = true; q.Enqueue(i / W); }
            while (q.Count > 0)
            {
                int row = q.Dequeue(), i = row * W, z = row % nz; wait[row] = false; ulong c = 0;
                for (int w = i; w < i + W; w++) { ulong f = p[w], g = (r[w] | c) & f; for (int j = 1; j < 64; j *= 2) { g |= f & g << j; f &= f << j; } r[w] = g; c = g >> 63; } c = 0;
                for (int w = i + W - 1; w >= i; w--) { ulong f = p[w], g = (r[w] | c << 63) & f; for (int j = 1; j < 64; j *= 2) { g |= f & g >> j; f &= f >> j; } r[w] = g; c = g & 1; }
                void To(int o) { bool more = false; for (int w = 0; w < W; w++) { ulong add = r[i + w] & p[o * W + w] & ~r[o * W + w]; if (add == 0) continue; r[o * W + w] |= add; more = true; } if (more && !wait[o]) { wait[o] = true; q.Enqueue(o); } }
                if (z > 0) To(row - 1); if (z < nz - 1) To(row + 1); if (row >= nz) To(row - nz); if (row + nz < ny * nz) To(row + nz);
            }
        }
        var fit = Fit(air, k); var open = new ulong[all]; open[0] = 1; Spread(open, fit); open = Fat(open, k); for (int i = 0; i < all; i++) air[i] &= ~open[i];
        var rooms = Fit(air, room); Spread(rooms, air);
        for (int i = 0; i < all; i++)
        {
            if (rooms[i] == 0) continue; ulong t = Back(open, i, 1) | Next(open, i, 1); int z = i / W % nz; if (z > 0) t |= open[i - W]; if (z < nz - 1) t |= open[i + W]; if (i >= L) t |= open[i - L]; if (i + L < all) t |= open[i + L]; t &= rooms[i]; if (t == 0) continue;
            for (int b = 0; b < 64; b++) if ((t >> b & 1) != 0) { int x = i % W * 64 + b - m + x0, y = i / L + y0, d = z - m + z0; byte c = 0; int best = 0; for (int e = 0; e < 27; e++) { byte v = s.Get(x + e % 3 - 1, y + e / 9 - 1, d + e / 3 % 3 - 1); if (v == 0) continue; int n = 0; for (int f = 0; f < 27; f++) if (s.Get(x + f % 3 - 1, y + f / 9 - 1, d + f / 3 % 3 - 1) == v) n++; if (n > best) { best = n; c = v; } } if (c != 0) s.Set(x, y, d, c); }
        }
    }
    static void Lean(GeneratedShape s, int crook, int seed)
    {
        if (crook <= 0 || !s.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; double c = crook / 100.0, h = Max(1, y1), A = h * (0.045 * c + 0.055 * c * c); if (A < 0.5) return; int n = y1 + 2; var dx = new int[n + 1]; var dz = new int[n + 1]; double f = Hash(3, 5, seed) * 2 - 1, q = Hash(4, 5, seed) * 6;
        for (int y = 1; y <= n; y++) { double k = y / h, wave = Sin(k * 5.2 + q) - Sin(q); int wx = (int)Round(A * (wave * 0.55 + k * k * (f >= 0 ? 0.9 : -0.9))), wz = (int)Round(A * 0.45 * (Sin(k * 4.1 + q * 1.7) - Sin(q * 1.7))); dx[y] = Clamp(wx, dx[y - 1] - 1, dx[y - 1] + 1); dz[y] = dx[y] != dx[y - 1] ? dz[y - 1] : Clamp(wz, dz[y - 1] - 1, dz[y - 1] + 1); }
        var all = new List<(int x, int y, int z, byte c)>(); var edge = new List<(int x, int y, int z)>(); bool Parts(int y) => y > 0 && y <= n && (dx[y] != dx[y - 1] || dz[y] != dz[y - 1]);
        s.Visit((x, y, z, v) => { if (y < 0 || y > n) return; if (dx[y] != 0 || dz[y] != 0) all.Add((x, y, z, v)); if (Parts(y) || Parts(y + 1)) edge.Add((x, y, z)); });
        foreach (var v in all) s.Set(v.x, v.y, v.z, 0); foreach (var v in all) s.Set(v.x + dx[v.y], v.y, v.z + dz[v.y], v.c);
        // where two layers part, a thin post or a finial can lose its hold: a piece that touches nothing any more gets one voxel between it and its old neighbour
        int far = 2; for (int y = 0; y <= n; y++) far = Max(far, Max(Abs(dx[y]), Abs(dz[y])) + 2); int ox = x0 - far, oy = Min(0, y0) - 1, oz = z0 - far, nx = x1 - x0 + 2 * far + 1, nz = z1 - z0 + 2 * far + 1; var firm = new ulong[((long)nx * nz * (n + 2 - oy) >> 6) + 1];
        long At(int x, int y, int z) => ((long)(y - oy) * nz + z - oz) * nx + x - ox; bool Firm(long i) => (firm[i >> 6] >> (int)(i & 63) & 1) != 0; void Mark(long i) => firm[i >> 6] |= 1UL << (int)(i & 63);
        var piece = new List<(int x, int y, int z)>(); var seen = new HashSet<long>();
        bool Held()
        {
            for (int i = 0; i < piece.Count; i++) { var p = piece[i]; for (int e = 0; e < 27; e++) { int x = p.x + e % 3 - 1, y = p.y + e / 9 - 1, z = p.z + e / 3 % 3 - 1; if (s.Get(x, y, z) == 0) continue; long key = At(x, y, z); if (Firm(key)) return true; if (!seen.Add(key)) continue; piece.Add((x, y, z)); if (piece.Count > 400) return true; } }
            return false;
        }
        bool Tie()
        {
            foreach (var p in piece) for (int e = 0; e < 18; e++)
                {
                    int y = p.y + (e < 9 ? -1 : 1); if (y < 0 || y > n) continue; int x = p.x - dx[p.y] + e % 3 - 1 + dx[y], z = p.z - dz[p.y] + e / 3 % 3 - 1 + dz[y]; if (s.Get(x, y, z) == 0 || seen.Contains(At(x, y, z))) continue;
                    int gx = x - p.x, gz = z - p.z; s.Set(p.x + (Abs(gx) > 1 ? Sign(gx) : 0), p.y, p.z + (Abs(gz) > 1 ? Sign(gz) : 0), s.Get(p.x, p.y, p.z)); return true;
                }
            return false;
        }
        foreach (var v in edge) { int x = v.x + dx[v.y], z = v.z + dz[v.y]; long key = At(x, v.y, z); if (Firm(key)) continue; piece.Clear(); seen.Clear(); piece.Add((x, v.y, z)); seen.Add(key); if (!Held()) Tie(); foreach (var p in piece) Mark(At(p.x, p.y, p.z)); }
    }

    // ---- round and slanted shapes ----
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
    static double Rough(double x, double y, int seed) => Noise(x, y, seed) * 0.57 + Noise(x * 2.1, y * 2.1, seed + 7) * 0.29 + Noise(x * 4.3, y * 4.3, seed + 13) * 0.14;
}
