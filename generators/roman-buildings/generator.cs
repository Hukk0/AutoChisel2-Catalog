using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class RomanBuildingsGenerator : IShapeGenerator
{
    public string Name => "Roman Buildings";
    public string DisplayName => Lang.L("Buildings of the Roman Empire", "Здания Римской империи");
    public string Description => Lang.L(
        "Temples, baths, arenas, arches, houses, forts and tombs of the Roman Empire. Hollow, with rooms and stairs, a player can walk in at full size. Order of the columns, walls, roof, ornament, colours and decay are chosen separately. Sizes are in blocks of the full-size building, the scale makes a smaller model of it, drawn anew for few voxels.",
        "Храмы, термы, арены, арки, дома, лагеря и гробницы Римской империи. Внутри залы и лестницы, в полный рост можно войти. Ордер колонн, кладка, крыша, украшения, цвета и разрушения выбираются отдельно. Размеры — в блоках здания в полный рост, масштаб делает модель поменьше, нарисованную заново под малое число вокселей.");

    static readonly string[] Kinds = {
        "Temple|Temple on a podium|Храм на подиуме", "Peripteral|Temple with columns all round|Храм с колоннами вокруг", "RoundTemple|Round temple|Круглый храм", "Pantheon|Pantheon|Пантеон с куполом", "Fanum|Gallo-Roman temple|Галло-римский храм", "Shrine|Wayside shrine|Придорожное святилище",
        "Basilica|Basilica|Базилика", "Aula|Throne hall|Тронный зал", "Curia|Senate house|Курия (сенат)", "Library|Library|Библиотека", "Baths|Baths|Термы", "Macellum|Market with a round pavilion|Рынок с ротондой", "Stoa|Colonnade with shops|Портик с лавками", "Forum|Forum with a temple|Форум с храмом",
        "Amphitheatre|Amphitheatre|Амфитеатр", "Arena|Square arena|Прямоугольная арена", "Theatre|Theatre|Театр", "Circus|Circus for chariot races|Цирк (ипподром)",
        "Arch|Triumphal arch|Триумфальная арка", "TripleArch|Triumphal arch, three bays|Триумфальная арка, три пролёта", "Tetrapylon|Four-way arch|Четырёхсторонняя арка", "SpiralColumn|Column with a spiral frieze|Колонна со спиральным рельефом", "Nymphaeum|Fountain front|Нимфей", "Aqueduct|Aqueduct|Акведук", "Bridge|Bridge|Мост", "Lighthouse|Lighthouse|Маяк",
        "Mausoleum|Round mausoleum|Круглый мавзолей", "TowerTomb|Pillar tomb|Гробница-столп", "Cenotaph|Tiered tomb|Ярусная гробница",
        "TownHouse|Town house|Городской дом", "Domus|House with an atrium|Домус с атриумом", "Insula|Block of flats|Инсула", "Craticium|Timber-framed house|Дом с деревянным каркасом", "Villa|Country villa|Загородная вилла", "Palace|Palace|Дворец",
        "Taberna|Snack bar|Харчевня (термополий)", "Bakery|Bakery|Пекарня", "Winery|Winery|Винодельня", "Horreum|Warehouse|Склад (хорреум)",
        "FortGate|Fort gate|Ворота лагеря", "CityGate|City gate|Городские ворота", "CityWall|City wall|Городская стена", "Watchtower|Watchtower|Сторожевая башня", "Principia|Headquarters|Штаб легиона", "Barracks|Barracks|Казарма", "Granary|Granary|Зернохранилище" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    const string Auto = "Auto|As the kind has it|Как у вида";
    static readonly string[] Orders = { Auto, "Tuscan|Tuscan|Тосканский", "Doric|Doric|Дорический", "Ionic|Ionic|Ионический", "Corinthian|Corinthian|Коринфский", "Composite|Composite|Композитный" };
    static readonly string[] Shafts = { Auto, "Smooth|Smooth|Гладкие", "Fluted|Fluted|С желобками", "Painted|Painted foot, fluted above|Низ окрашен, выше желобки", "Marble|Coloured marble|Цветной мрамор", "Twisted|Twisted|Витые", "Bossed|Rough drums|Грубые барабаны" };
    static readonly string[] Bases = { Auto, "None|None|Нет", "Steps|Three steps|Три ступени", "1|1 block|1 блок", "2|2 blocks|2 блока", "3|3 blocks|3 блока", "4|4 blocks|4 блока" };
    static readonly string[] Skins = { Auto, "Marble|Cut stone|Тёсаный камень", "Rustic|Rough blocks|Рустованный камень", "Brick|Brick|Кирпич", "Bands|Stone with brick bands|Камень с кирпичными поясами", "Net|Diamond net|Сетчатая кладка", "Rubble|Rough stone|Дикий камень", "Plaster|Plaster|Штукатурка", "Socle|Plaster with a painted foot|Штукатурка с цветным низом", "Timber|Timber frame|Деревянный каркас" };
    static readonly string[] Friezes = { Auto, "Plain|Plain|Гладкий", "Text|Inscription|Надпись", "Triglyphs|Triglyphs|Триглифы", "Garlands|Garlands|Гирлянды", "Scroll|Leaf scroll|Завитки с листьями", "Meander|Meander|Меандр" };
    static readonly string[] Pediments = { Auto, "None|None|Нет", "Wreath|Wreath|Венок", "Eagle|Eagle|Орёл", "Shield|Shield|Щит", "Sun|Sun|Солнце", "Griffin|Griffins|Грифоны", "Bull|Bull's head|Голова быка", "Sheaf|Sheaf of corn|Сноп" };
    static readonly string[] Acros = { Auto, "None|None|Нет", "Palmettes|Palmettes|Пальметты", "Statues|Statues|Статуи", "Eagles|Eagles|Орлы", "Chariot|Four-horse chariot|Квадрига", "Urns|Urns|Вазы" };
    static readonly string[] Roofs = { Auto, "Gable|Gable|Двускатная", "Hip|Hipped|Вальмовая", "Flat|Flat, with a parapet|Плоская с парапетом" };
    static readonly string[] Slopes = { Auto, "Low|Low, 1 : 3|Пологая, 1 : 3", "Middle|1 : 2|1 : 2", "Steep|2 : 3|2 : 3", "Gable|Steep, 1 : 1|Крутая, 1 : 1" };
    static readonly string[] Covers = { Auto, "Tiles|Roman tiles|Римская черепица", "Marble|Marble tiles|Мраморная черепица", "Bronze|Bronze plates|Бронзовые листы", "Shingles|Shingles|Гонт", "Thatch|Thatch|Солома" };
    static readonly string[] Windows = { Auto, "None|None|Нет", "Round|Round-topped|С полукруглым верхом", "Square|Square|Прямоугольные", "Lattice|Stone lattice|Каменная решётка", "Slits|Slits|Узкие щели", "Shutters|Wooden shutters|Деревянные ставни" };
    static readonly string[] Lights = { "Day|Clear glass|Прозрачные", "Lit|Lit windows|Светятся", "Dark|Dark glass|Тёмные", "Open|No glass|Без стёкол" };
    static readonly string[] Doors = { Auto, "Bronze|Bronze|Бронзовые", "Wood|Wooden|Деревянные", "Curtain|Curtains|Занавеси", "Open|Open|Открыты" };
    static readonly string[] Many = { Auto, "None|None|Нет", "Some|A few|Немного", "Many|Many|Много" };
    static readonly string[] Paints = { Auto, "Plain|Bare stone|Голый камень", "Painted|Red and blue|Красный и синий", "Gilded|Gilded|Позолота" };
    static readonly string[] Yards = { Auto, "None|Nothing|Ничего", "Altar|Altar and fire bowls|Алтарь и чаши с огнём", "Banners|Banners and lamps|Знамёна и светильники", "Goods|Amphorae and sacks|Амфоры и мешки", "Garden|Potted trees and benches|Деревья в кадках и скамьи" };
    static readonly string[] Insides = { "Floors|Halls, floors and stairs|Залы, этажи и лестницы", "Rooms|Furnished|С обстановкой", "Shell|Empty shell|Пустая коробка" };
    static readonly string[] StoneNames = { Auto, "White|White marble|Белый мрамор", "Cream|Cream limestone|Кремовый известняк", "Travertine|Travertine|Травертин", "Sand|Sandstone|Песчаник", "Honey|Honey stone|Медовый камень", "Rose|Rose stone|Розовый камень", "Red|Red sandstone|Красный песчаник", "Grey|Grey stone|Серый камень", "Tufa|Brown tufa|Бурый туф", "Dark|Dark basalt|Тёмный базальт" };
    static readonly int[] StoneRgb = { 0, 0xe8e4da, 0xdccfae, 0xcbbd9c, 0xcfae74, 0xd9b267, 0xd3a893, 0xa8654c, 0xa9a69c, 0x9a8468, 0x5f5e5c };
    static readonly string[] WallNames = { Auto, "White|White|Белый", "Cream|Cream|Кремовый", "Ochre|Ochre|Охра", "Yellow|Yellow|Жёлтый", "Orange|Orange|Оранжевый", "Peach|Peach|Персиковый", "Rose|Rose|Розовый", "Red|Pompeian red|Помпейский красный", "Green|Sage green|Шалфейный", "Blue|Pale blue|Голубой", "Grey|Grey|Серый", "Dark|Near black|Почти чёрный", "Mixed|Every house its own|У каждого дома свой" };
    static readonly int[] WallRgb = { 0, 0xebe6da, 0xe3d8bd, 0xc9973f, 0xe0bb5c, 0xc87a48, 0xdf9f7a, 0xcf9a8c, 0x98392b, 0x8f9a68, 0x9db4ba, 0xa9a69c, 0x4b4a48, 0 };
    static readonly string[] RoofNames = { Auto, "Terracotta|Terracotta|Терракотовая", "Red|Red|Красная", "Orange|Orange|Оранжевая", "Brown|Brown|Коричневая", "Old|Old, mixed|Старая, пёстрая", "White|White|Белая", "Bronze|Green bronze|Позеленевшая бронза", "Gold|Gilded|Позолоченная", "Lead|Lead grey|Свинцово-серая" };
    static readonly int[] RoofRgb = { 0, 0xb5633f, 0x9c4a35, 0xc77a45, 0x7d4c36, 0xa8694a, 0xded9cc, 0x5f8a74, 0xc99a3a, 0x7c8086 };
    static readonly string[] PaintNames = { Auto, "Red|Pompeian red|Помпейский красный", "Wine|Wine red|Бордовый", "Ochre|Ochre|Охра", "Blue|Egyptian blue|Египетский синий", "Green|Green|Зелёный", "Purple|Purple|Пурпурный", "Black|Black|Чёрный", "Gold|Gold|Золотой" };
    static readonly int[] PaintRgb = { 0, 0x9b3427, 0x6d2a2c, 0xc58a34, 0x2f5f94, 0x3f7a55, 0x6b2f5b, 0x34302e, 0xd0a03a };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Building", "Здание", Kinds), Menu("scale", "Scale", "Масштаб", Scales), Check("mirror", "Mirrored", "Зеркально", false),
        Slider("width", "Width, blocks (0: as the kind)", "Ширина, блоков (0 — как у вида)", 0, 0, 80), Slider("depth", "Depth, blocks (0: as the kind)", "Глубина, блоков (0 — как у вида)", 0, 0, 100),
        Slider("high", "Column or storey height, blocks (0: as the kind)", "Высота колонн или этажа, блоков (0 — как у вида)", 0, 0, 24), Slider("floors", "Storeys or tiers (0: as the kind)", "Этажей или ярусов (0 — как у вида)", 0, 0, 7), Slider("columns", "Columns or bays along the front (0: to suit the size)", "Колонн или пролётов по фасаду (0 — по размеру здания)", 0, 0, 16), Slider("row", "Houses in a row (town houses, flats, shops)", "Домов в ряд (городские дома, инсулы, лавки)", 1, 1, 6),
        Menu("order", "Order of the columns", "Ордер колонн", Orders), Menu("shaft", "Shafts of the columns", "Стволы колонн", Shafts), Menu("base", "Podium", "Подиум", Bases), Menu("skin", "Walls", "Стены", Skins),
        Menu("frieze", "Frieze", "Фриз", Friezes), new ShapeParameter { Id = "text", Label = Lang.L("Inscription (empty: as the kind)", "Надпись (пусто — как у вида)"), Type = ParameterType.TextInput, Default = "", MaxLength = 60 },
        Menu("pediment", "In the gable", "Во фронтоне", Pediments), Menu("top", "On the roof edge", "На краю крыши", Acros), Menu("roof", "Roof", "Крыша", Roofs), Menu("slope", "Roof slope", "Уклон крыши", Slopes), Menu("cover", "Roof covering", "Покрытие крыши", Covers),
        Menu("windows", "Windows", "Окна", Windows), Menu("glass", "Glass", "Стёкла", Lights), Menu("door", "Doors", "Двери", Doors), Menu("statues", "Statues", "Статуи", Many), Menu("paint", "Painted ornament", "Роспись украшений", Paints), Menu("yard", "In front of the building", "Перед зданием", Yards, 1),
        Menu("stone", "Stone", "Камень", StoneNames), Menu("wall", "Plaster colour", "Цвет штукатурки", WallNames), Menu("rooftop", "Roof colour", "Цвет крыши", RoofNames), Menu("accent", "Second colour", "Второй цвет", PaintNames),
        Slider("ruin", "Ruined, %", "Разрушено, %", 0, 0, 100), Menu("inside", "Inside", "Внутри", Insides), Slider("seed", "Variant (1: the usual look, others: other ornament, colours and details)", "Вариант (1 — обычный вид, дальше другие украшения, цвета и детали)", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(); int kind = a["kind"], n = kind == 29 || kind == 31 || kind == 32 || kind == 35 || kind == 36 ? a["row"] : 1, x = 0, before = 0;
        for (int i = 0; i < n; i++)
        {
            var b = new Rome(a, i, n, a["scale"]); int w = b.Wide; if (i > 0) x += before / 2 + w / 2; before = w; if (i == 0) Weigh(a, n);
            b.Build(pen.At(x, 0, 0, 0, a.On("mirror")));
        }
        if (a["ruin"] > 0) Ruin(pen, a["ruin"] / 100.0, a["seed"], 16 >> a["scale"]);
        if (a["scale"] > 0) Crumbs(pen.S, a["scale"] == 1 ? 200 : 60);
        GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }

    /// <summary>Refuses what would be far too big before it is built: the table model has about a sixtieth of the voxels.</summary>
    static void Weigh(Args a, int n)
    {
        if (a["scale"] > 1 || a["width"] == 0 && a["depth"] == 0 && a["high"] == 0 && a["floors"] == 0 && a["columns"] == 0 && n < 2) return; long sum = 0; for (int i = 0; i < n; i++) { var p = new Pen(); new Rome(a, i, n, 2).Build(p); sum += p.S.CountSolid(); GeneratorTools.CheckVoxelBudget(sum * (a["scale"] == 0 ? a["kind"] == 21 ? 42 : 50 : 13) / (a["scale"] == 0 ? 1 : 2)); }
    }

    // ---- what a kind is made of when the menus say "as the kind has it"; the numbers are places in the menus ----
    sealed class Look
    {
        public double W = 14, D = 20, H = 7; public int F = 1, N = 6, Order = 4, Shaft = 2, Base = 4, Skin = 1, Frieze = 1, Ped = 1, Acro = 1, Roof = 1, Slope = 2, Cover = 1, Win = 2, Door = 1, Stat = 1, Paint = 1, Yard = 1;
        public int Stone = 0xdccfae, Wall = 0xe3d8bd, Tile = 0xb5633f, Accent = 0x9b3427, Brick = 0xb06a4a;
    }
    static Look Kind(int k)
    {
        switch (k)
        {
            case 0: return new Look { W = 14, D = 21, H = 7, N = 6, Order = 4, Shaft = 2, Base = 4, Frieze = 5, Ped = 3, Acro = 2, Stone = 0xe3dac2, Yard = 2, Paint = 1, Win = 1 };
            case 1: return new Look { W = 17, D = 26, H = 7, N = 6, Order = 5, Shaft = 2, Base = 2, Frieze = 4, Ped = 4, Acro = 2, Stone = 0xe8e4da, Yard = 1, Win = 1 };
            case 2: return new Look { W = 13, D = 13, H = 5.5, N = 14, Order = 4, Shaft = 2, Base = 2, Frieze = 4, Acro = 2, Stone = 0xe3dac2, Win = 3 };
            case 3: return new Look { W = 21, D = 30, H = 8, N = 8, Order = 4, Shaft = 4, Base = 2, Skin = 3, Frieze = 2, Ped = 3, Stone = 0xdccfae, Cover = 1, Acro = 1, Win = 1, Brick = 0xb98a68 };
            case 4: return new Look { W = 12, D = 12, H = 3, N = 6, Order = 1, Shaft = 1, Base = 1, Skin = 8, Win = 2, Door = 2, Stone = 0xcbbd9c, Wall = 0xebe6da, Slope = 3 };
            case 5: return new Look { W = 5, D = 4, H = 3.25, N = 2, Order = 4, Shaft = 2, Base = 3, Frieze = 1, Ped = 2, Acro = 2, Yard = 2, Stat = 2, Win = 1, Stone = 0xe3dac2 };
            case 6: return new Look { W = 19, D = 28, H = 5, N = 7, Order = 3, Shaft = 1, Base = 2, Skin = 7, Frieze = 1, Ped = 2, Win = 2, Stone = 0xdccfae, Wall = 0xe3d8bd };
            case 7: return new Look { W = 14, D = 28, H = 14, N = 5, Order = 1, Base = 1, Skin = 3, Win = 2, Door = 1, Stone = 0xcbbd9c, Brick = 0xb8714e, Ped = 1 };
            case 8: return new Look { W = 12, D = 15, H = 12, N = 6, Order = 3, Shaft = 1, Base = 2, Skin = 7, Win = 2, Door = 1, Ped = 1, Stone = 0xdccfae, Wall = 0xe3d8bd, Frieze = 1 };
            case 9: return new Look { W = 17, D = 12, H = 5, F = 2, N = 8, Order = 5, Shaft = 4, Base = 3, Skin = 1, Frieze = 5, Stat = 3, Door = 1, Win = 3, Roof = 2, Slope = 1, Stone = 0xe3dac2 };
            case 10: return new Look { W = 26, D = 20, H = 5, N = 6, Order = 1, Shaft = 1, Base = 1, Skin = 7, Win = 2, Stone = 0xcbbd9c, Wall = 0xdab49a, Yard = 1, Door = 2, Accent = 0x9b3427 };
            case 11: return new Look { W = 24, D = 24, H = 4, N = 12, Order = 3, Shaft = 3, Base = 1, Skin = 7, Win = 3, Stone = 0xe3dac2, Wall = 0xdf9f7a, Frieze = 1 };
            case 12: return new Look { W = 28, D = 9, H = 4.5, N = 10, Order = 2, Shaft = 3, Base = 2, Skin = 8, Frieze = 3, Win = 3, Stone = 0xe3dac2, Wall = 0xe3d8bd, Door = 2 };
            case 13: return new Look { W = 34, D = 46, H = 5, N = 6, Order = 4, Shaft = 2, Base = 4, Skin = 1, Frieze = 2, Ped = 3, Acro = 3, Stat = 3, Stone = 0xe3dac2, Yard = 2 };
            case 14: return new Look { W = 42, D = 34, H = 4.5, F = 2, N = 28, Order = 2, Shaft = 1, Skin = 1, Stone = 0xcbbd9c, Base = 1 };
            case 15: return new Look { W = 29, D = 37, H = 4.5, F = 2, N = 7, Order = 1, Shaft = 1, Skin = 1, Stone = 0xdccfae, Base = 1, Yard = 3 };
            case 16: return new Look { W = 36, D = 26, H = 4.25, F = 2, N = 17, Order = 4, Shaft = 4, Skin = 1, Stone = 0xd9caa6, Base = 1, Stat = 2 };
            case 17: return new Look { W = 26, D = 64, H = 3.5, F = 1, N = 9, Order = 2, Shaft = 1, Skin = 3, Stone = 0xdccfae, Base = 1, Stat = 2 };
            case 18: return new Look { W = 13, D = 5, H = 7, N = 4, Order = 5, Shaft = 2, Skin = 1, Frieze = 2, Acro = 5, Stone = 0xe3dac2, Base = 1, Stat = 2 };
            case 19: return new Look { W = 21, D = 6, H = 7, N = 4, Order = 4, Shaft = 4, Skin = 1, Frieze = 2, Acro = 1, Stone = 0xe3dac2, Base = 1, Stat = 3 };
            case 20: return new Look { W = 12, D = 12, H = 7, N = 4, Order = 4, Shaft = 1, Skin = 1, Frieze = 4, Acro = 4, Stone = 0xe3dac2, Base = 1, Stat = 3 };
            case 21: return new Look { W = 6, D = 6, H = 20, N = 1, Order = 2, Shaft = 1, Skin = 1, Stone = 0xe8e4da, Acro = 3, Base = 5 };
            case 22: return new Look { W = 20, D = 9, H = 4.5, F = 2, N = 8, Order = 4, Shaft = 4, Skin = 1, Frieze = 5, Ped = 2, Stat = 3, Stone = 0xe3dac2, Base = 3 };
            case 23: return new Look { W = 34, D = 2.5, H = 7, F = 2, N = 5, Order = 1, Skin = 2, Stone = 0xcbbd9c };
            case 24: return new Look { W = 34, D = 6, H = 5, F = 1, N = 3, Order = 1, Skin = 1, Stone = 0xdccfae, Stat = 1 };
            case 25: return new Look { W = 11, D = 11, H = 7, F = 4, N = 4, Order = 2, Skin = 1, Win = 2, Stone = 0xdccfae, Base = 3, Yard = 1, Door = 2 };
            case 26: return new Look { W = 17, D = 17, H = 7, F = 1, N = 12, Order = 2, Skin = 1, Frieze = 4, Stone = 0xd9caa6, Base = 5, Yard = 2, Stat = 2 };
            case 27: return new Look { W = 6, D = 5, H = 6, F = 3, N = 2, Order = 4, Skin = 1, Frieze = 2, Ped = 2, Stone = 0xc9a987, Base = 2, Stat = 1, Acro = 4 };
            case 28: return new Look { W = 7, D = 7, H = 5, F = 3, N = 10, Order = 4, Shaft = 2, Skin = 1, Frieze = 5, Stone = 0xdccfae, Base = 2, Stat = 2, Acro = 1 };
            case 29: return new Look { W = 12, D = 9, H = 4, F = 2, N = 3, Order = 2, Shaft = 1, Skin = 7, Win = 2, Door = 2, Slope = 4, Stone = 0xd9caa6, Wall = 0xc87a48, Base = 1, Tile = 0x9c4a35 };
            case 30: return new Look { W = 17, D = 30, H = 4, F = 1, N = 4, Order = 2, Shaft = 3, Skin = 8, Win = 3, Door = 2, Stone = 0xe3dac2, Wall = 0xe3d8bd, Base = 1 };
            case 31: return new Look { W = 18, D = 13, H = 3.5, F = 4, N = 5, Order = 1, Skin = 3, Win = 2, Door = 2, Stone = 0xcbbd9c, Wall = 0xe0bb5c, Base = 1, Roof = 2, Brick = 0xb8714e };
            case 32: return new Look { W = 8, D = 10, H = 3.25, F = 2, N = 3, Order = 1, Shaft = 3, Skin = 9, Win = 6, Door = 2, Stone = 0xcbbd9c, Wall = 0xe3d8bd, Base = 1 };
            case 33: return new Look { W = 30, D = 15, H = 3.75, F = 2, N = 8, Order = 1, Shaft = 3, Skin = 8, Win = 3, Door = 2, Stone = 0xcbbd9c, Wall = 0xebe6da, Base = 3, Yard = 1 };
            case 34: return new Look { W = 34, D = 16, H = 4.75, F = 2, N = 4, Order = 4, Shaft = 4, Skin = 1, Win = 2, Door = 1, Frieze = 5, Ped = 4, Acro = 3, Stone = 0xe3dac2, Wall = 0xe3d8bd, Base = 2, Stat = 2, Yard = 3 };
            case 35: return new Look { W = 8, D = 8, H = 3.5, F = 2, N = 2, Order = 1, Skin = 8, Win = 6, Door = 2, Stone = 0xcbbd9c, Wall = 0xdf9f7a, Base = 1 };
            case 36: return new Look { W = 12, D = 14, H = 3.75, F = 1, N = 3, Order = 1, Skin = 4, Win = 3, Door = 2, Stone = 0xcbbd9c, Wall = 0xe3d8bd, Base = 1 };
            case 37: return new Look { W = 20, D = 16, H = 4.5, F = 1, N = 4, Order = 1, Skin = 7, Win = 2, Door = 2, Stone = 0xdccfae, Wall = 0xe3d8bd, Base = 2, Yard = 4 };
            case 38: return new Look { W = 20, D = 20, H = 4.25, F = 2, N = 5, Order = 5, Shaft = 1, Skin = 3, Win = 5, Door = 2, Frieze = 2, Ped = 1, Stone = 0xdccfae, Base = 1, Brick = 0xb8714e };
            case 39: return new Look { W = 19, D = 7, H = 4, F = 3, N = 2, Order = 1, Skin = 6, Win = 2, Door = 2, Stone = 0xb4a68a, Roof = 3, Yard = 3, Base = 1 };
            case 40: return new Look { W = 28, D = 12, H = 5, F = 3, N = 2, Order = 1, Shaft = 6, Skin = 1, Win = 2, Door = 4, Stone = 0xa89c86, Roof = 3, Base = 1 };
            case 41: return new Look { W = 34, D = 3, H = 7, F = 1, N = 2, Order = 1, Skin = 4, Win = 5, Door = 2, Stone = 0xcbbd9c, Roof = 3, Base = 1 };
            case 42: return new Look { W = 6, D = 6, H = 3.5, F = 3, N = 1, Order = 1, Skin = 8, Win = 2, Door = 2, Stone = 0xb4a68a, Wall = 0xebe6da, Roof = 2, Slope = 3, Base = 1 };
            case 43: return new Look { W = 24, D = 28, H = 4, F = 1, N = 6, Order = 1, Shaft = 3, Skin = 8, Win = 3, Door = 2, Stone = 0xcbbd9c, Wall = 0xebe6da, Base = 1, Yard = 3, Stat = 2 };
            case 44: return new Look { W = 36, D = 9, H = 3, F = 1, N = 8, Order = 1, Skin = 9, Win = 6, Door = 2, Stone = 0xb4a68a, Wall = 0xebe6da, Base = 1, Slope = 2 };
            default: return new Look { W = 9, D = 20, H = 5, F = 1, N = 3, Order = 1, Skin = 6, Win = 5, Door = 2, Stone = 0xb4a68a, Base = 3 };
        }
    }

    // ---- the parts a building is put together from ----
    sealed class Rect
    {
        public readonly int X0, Z0, X1, Z1;
        public Rect(int x0, int z0, int x1, int z1) { X0 = x0; Z0 = z0; X1 = x1; Z1 = z1; }
        public int Lx => X1 - X0; public int Lz => Z1 - Z0; public int Mx => (X0 + X1) / 2; public int Mz => (Z0 + Z1) / 2;
        public bool Has(int x, int z) => x >= X0 && x < X1 && z >= Z0 && z < Z1;
        public int Long(int s) => (s & 1) == 0 ? X1 - X0 : Z1 - Z0;
        public Rect Grow(int e) => new Rect(X0 - e, Z0 - e, X1 + e, Z1 + e);
        public Rect Grow(int front, int right, int back, int left) => new Rect(X0 - right, Z0 - front, X1 + left, Z1 + back);
        /// <summary>A pen on the wall of this side: x runs along it, z goes in. Sides: 0 front (-z), 1 -x (the right hand of the viewer), 2 back, 3 +x.</summary>
        public Pen On(Pen g, int s) => g.At(s < 2 ? X0 : X1, 0, s == 0 || s == 3 ? Z0 : Z1, s);
        /// <summary>How far inside from the side.</summary>
        public int Up(int s, int x, int z) => s == 0 ? z - Z0 : s == 1 ? x - X0 : s == 2 ? Z1 - 1 - z : X1 - 1 - x;
    }
    /// <summary>One layer of voxels of a moulding: it reaches P out of the wall; with teeth T wide and G apart it reaches only Q between them.</summary>
    struct Row { public int P, Q, T, G; public byte C, C2; public Row(int p, byte c, int t = 0, int g = 0, int q = 0, byte c2 = 0) { P = p; C = c; T = t; G = g; Q = q; C2 = c2; } }
    struct Bx { public int X0, Y0, Z0, X1, Y1, Z1; public byte C; }
    static int Mod(int v, int n) => ((v % n) + n) % n;

    sealed class Rome
    {
        readonly Args a; readonly Look l; Pen g; readonly int Sc, B, seed, kind, index, count;
        int W, D, F, N, H, P, T, Fs, E, Dm, Step, Tread;
        byte stone, stone2, stone3, shade, wall, wall2, foot, foot2, brick, brick2, brick3, joint, roof, roof2, roof3, ridge, gold, bronze, bronze2, bronze3, red, blue, black, white, glass, lead, water, water2, inner, inner2, line, leaf, leaf2, fire, fire2, linen, iron, clay, clay2, skin, vein, vein2, vein3, letter; byte[] wood, plank;

        public int Wide => W + 2 * (kind == 29 ? V(8, 4, 2, 1) : 0);
        /// <summary>A size chosen by hand for every scale: full, half, table, miniature.</summary>
        int V(int f, int h, int q, int m) => Sc == 0 ? f : Sc == 1 ? h : Sc == 2 ? q : m;
        double Vd(double f, double h, double q, double m) => Sc == 0 ? f : Sc == 1 ? h : Sc == 2 ? q : m;
        /// <summary>Voxels of the full size at this scale, at least one.</summary>
        int U(double v) => Max(1, (int)Round(v * B / 16.0));
        double Dice(int n) => Hash(n, 7 + index * 13, seed * 31 + kind);
        int Pick(int n, int of) => (int)(Dice(n) * of) % of;
        /// <summary>The words of the menu, or those that stood on such a building.</summary>
        string Words { get { string t = (a.Text("text") ?? "").Trim(); if (t.Length > 0) return t; switch (kind) { case 0: case 13: return "IOVI OPTIMO MAXIMO"; case 1: return "VENERI FELICI ET ROMAE AETERNAE"; case 2: return "HERCVLI VICTORI"; case 3: return "M AGRIPPA L F COS TERTIVM FECIT"; case 5: return "LARIBVS AVGVSTIS"; case 8: return "CVRIA IVLIA"; case 9: return "TI IVLIO CELSO POLEMAEANO"; case 10: return "THERMAE AVGVSTAE"; case 11: return "MACELLVM"; case 18: return "SENATVS POPVLVSQVE ROMANVS DIVO TITO DIVI VESPASIANI F VESPASIANO AVGVSTO"; case 19: return "IMP CAES FL CONSTANTINO MAXIMO P F AVGVSTO S P Q R"; case 21: return "SENATVS POPVLVSQVE ROMANVS IMP CAESARI DIVI NERVAE F TRAIANO AVG"; case 26: return "CAECILIAE Q CRETICI F METELLAE CRASSI"; case 27: return "D M SECVNDINIO SECVRO"; case 38: return "HORREA EPAGATHIANA"; case 39: return "LEG XXII PR P F"; case 43: return "LEG VIII AVG"; default: return "SENATVS POPVLVSQVE ROMANVS"; } } }
        bool Rooms => a["inside"] == 1; bool Shell => a["inside"] == 2;
        static int Even(int v) => v + (v & 1);
        /// <summary>Stores and towers have bare walls and floors inside.</summary>
        bool Bare => kind == 37 || kind == 45 || kind >= 39 && kind <= 42;

        public Rome(Args a, int index, int count, int scale)
        {
            this.a = a; this.index = index; this.count = count; kind = a["kind"]; l = Kind(kind); seed = a["seed"]; Sc = scale; B = V(16, 8, 4, 2); if (seed > 1 || index > 0) Vary();
            void Take(string id, ref int v) { if (a[id] > 0) v = a[id]; }
            int cover = l.Cover; Take("order", ref l.Order); Take("shaft", ref l.Shaft); Take("base", ref l.Base); Take("skin", ref l.Skin); Take("frieze", ref l.Frieze); Take("pediment", ref l.Ped); Take("top", ref l.Acro); Take("roof", ref l.Roof); Take("slope", ref l.Slope); Take("cover", ref l.Cover);
            Take("windows", ref l.Win); Take("door", ref l.Door); Take("statues", ref l.Stat); Take("paint", ref l.Paint); Take("yard", ref l.Yard);
            if (l.Cover != cover) l.Tile = l.Cover == 1 ? 0xb5633f : l.Cover == 2 ? 0xded9cc : l.Cover == 3 ? 0x5f8a74 : l.Cover == 4 ? 0x7a6048 : 0xb39655;
            if (a["stone"] > 0) l.Stone = StoneRgb[a["stone"]]; if (a["rooftop"] > 0) l.Tile = RoofRgb[a["rooftop"]]; if (a["accent"] > 0) l.Accent = PaintRgb[a["accent"]]; int paint = a["wall"]; if (paint > 0 && paint < WallRgb.Length - 1) l.Wall = WallRgb[paint];
            double w = a["width"] > 0 ? a["width"] : l.W, d = a["depth"] > 0 ? a["depth"] : l.D, h = a["high"] > 0 ? a["high"] : l.H; F = a["floors"] > 0 ? a["floors"] : l.F; N = a["columns"];
            if (count > 1 && index > 0 || paint == WallRgb.Length - 1) { int[] mix = { 0xc87a48, 0xe0bb5c, 0xcf9a8c, 0x8f9a68, 0xe3d8bd, 0x9db4ba, 0xdf9f7a, 0x98392b }; if (paint == 0 && (kind == 29 || kind == 35 || kind == 31) || paint == WallRgb.Length - 1) l.Wall = mix[(index * 3 + seed) % mix.Length]; }
            if (count > 1 && index > 0) { if (a["floors"] == 0 && kind != 36) F = Clamp(F + Pick(1, 3) - 1, 1, 6); if (a["width"] == 0 && kind != 36) w = Max(5, w + Pick(2, 3) - 1); if (a["accent"] == 0) l.Accent = new[] { 0x9b3427, 0x6d2a2c, 0x3f7a55, 0x2f5f94, 0xc58a34 }[Pick(4, 5)]; }
            w = Max(w, l.W * 0.45); d = Max(d, l.D * 0.45); h = Max(h, kind == 21 ? 4 : l.H * 0.5); if (N == 0) N = Fit(w, d, h); W = Even((int)Round(w * B)); D = Even((int)Round(d * B)); H = Max(2, (int)Round(h * B)); if (kind == 16) D = Max(D, Even(W / 2 + 7 * B)); if (kind == 3) D = Max(D, Even(W + 5 * B)); if (kind == 17) D = Max(D, Even(W * 3 / 2));
            T = V(8, 4, 2, 1); Fs = V(4, 2, 1, 1); Step = V(4, 2, 1, 1); Tread = V(5, 3, 1, 1); P = l.Base == 1 ? V(4, 2, 1, 1) : l.Base == 2 ? 3 * V(4, 2, 1, 1) : (l.Base - 2) * B;
            // no more bays than there is room for
            if (kind >= 29 && kind <= 33 || kind >= 35 && kind <= 38 || kind == 44) N = Min(N, Max(1, W / V(38, 19, 9, 5))); if (kind == 15 || kind == 17) N = Min(N, Max(3, W / V(36, 18, 9, 5))); if (kind == 14 || kind == 16) N = Min(N, Max(7, (int)(PI * (W + (kind == 14 ? D : 0)) / 2 / V(36, 18, 9, 5)))); if (kind >= 14 && kind <= 17) N = Max(N, (int)Ceiling((kind == 14 ? PI * (W + D) / 2 : kind == 16 ? PI * W / 2 : W) / (H * 1.5))); if (kind == 23 || kind == 24) N = Min(N, Max(1, W / V(48, 24, 12, 6)));
            Dm = Thick(H, l.Order); E = High(H); if (kind < 14 && kind != 2 && kind != 7 && kind != 10 && kind != 11 || kind == 34 || kind == 43 || kind == 45) N = Min(N, 1 + Max(1, (int)((W * (kind == 3 ? 0.78 : kind == 13 ? 0.45 : kind == 34 ? 0.4 : kind == 43 ? 0.3 : 1) - Dm) / (Dm * 1.6))));
        }
        /// <summary>Columns, arches and bays follow the size when their number is left open.</summary>
        int Fit(double w, double d, double h)
        {
            double kx = w / l.W, kz = d / l.D, kh = h / l.H; int n = l.N;
            switch (kind)
            {
                case 18: case 19: case 20: case 21: case 27: case 39: case 40: case 42: return n;
                case 2: case 26: case 28: return Max(6, (int)Round(n * kx / kh));
                case 14: return Max(7, (int)Round(n * (kx + kz) / 2 / kh)); case 16: return Max(7, (int)Round(n * kx / kh));
                case 7: return Max(2, (int)Round(n * kz));
                case 15: case 23: case 24: return Max(1, (int)Round(n * kx / kh));
                case 17: case 25: case 29: case 30: case 31: case 32: case 33: case 35: case 36: case 37: case 38: case 41: case 44: return Max(1, (int)Round(n * kx));
            }
            int m = 1 + Max(1, (int)Round((n - 1) * kx / kh)); return n % 2 == 0 ? m + (m & 1) : m;
        }
        /// <summary>Another building of the same kind: ornament, stone, plaster, roof and details that go together. What the menus fix is put back after this.</summary>
        void Vary()
        {
            int At(int n, params int[] of) => of[Pick(n + 70, of.Length)]; bool army = kind >= 39 || kind == 23 || kind == 24, home = kind >= 29 && kind <= 38 && kind != 34, show = kind >= 14 && kind <= 17, holy = kind < 6 || kind == 13, arch = kind >= 18 && kind <= 20;
            l.Order = army || home ? At(1, 1, 1, 2, 3, l.Order) : At(1, 2, 3, 4, 4, 5, l.Order); l.Shaft = l.Shaft == 6 ? At(2, 6, 6, 1) : l.Shaft == 3 || home ? At(2, 1, 2, 3, 3) : l.Shaft == 4 ? At(2, 4, 4, 1, 2) : At(2, 1, 2, 2, 4, kind == 5 || kind == 22 ? 5 : 2);
            if (l.Frieze != 2 || At(3, 0, 1, 2) == 0) l.Frieze = l.Order == 2 ? At(4, 3, 3, 3, 4) : home || army ? At(4, 1, 1, 6, 4) : At(4, 1, 4, 5, 6, 5, 4);
            if (l.Ped > 1) l.Ped = At(5, 2, 3, 4, 5, 6, 7, 8); else if (kind == 1 || kind == 6 || kind == 8 || kind == 12) l.Ped = At(5, 1, 2, 4, 5); if (l.Acro > 1 && kind != 21) l.Acro = arch ? At(6, 1, 3, 4, 5) : holy ? At(6, 2, 2, 3, 4, 6) : kind == 34 ? At(6, 3, 4, 6) : At(6, l.Acro, 2, 4, 6);
            if (l.Stat > 1) l.Stat = At(7, 2, 3, l.Stat); if (holy || arch || kind == 9 || kind == 34 || kind == 22) l.Paint = At(8, 1, 1, 2, 3); if (l.Yard > 1 || holy || army) l.Yard = holy ? At(9, 1, 2, 2, 3) : army ? At(9, 1, 3, 3, 4) : At(9, 1, 3, l.Yard, l.Yard); else if (home) l.Yard = At(9, 1, 1, 4);
            if (l.Win == 2 || l.Win == 3 || l.Win == 6) l.Win = army ? At(10, 2, 2, 5) : home ? At(10, 2, 3, 6) : At(10, 2, 2, 3); if (l.Door < 3 && !army) l.Door = home ? At(11, 2, 2, 3) : At(11, 1, 2);
            // walls that suit the kind
            l.Skin = kind == 4 ? At(12, 8, 7, 6, 4) : kind == 7 || kind == 38 || kind == 25 ? At(12, 3, 3, 4, 1) : kind == 6 || kind == 8 || kind >= 10 && kind <= 12 ? At(12, 7, 8, 3, 4, 1) : kind == 14 || kind == 16 ? At(12, 1, 1, 3) : kind == 15 || kind == 17 ? At(12, 1, 3, 4) : kind == 29 ? At(12, 7, 8, 3) : kind == 30 || kind == 33 || kind == 35 ? At(12, 8, 7, 8, 3) : kind == 31 ? At(12, 3, 7, 8, 4) : kind == 34 ? At(12, 1, 1, 7) : kind == 36 || kind == 37 ? At(12, 4, 3, 7, 5) : kind == 39 || kind == 45 ? At(12, 6, 1, 2, 4) : kind == 40 ? At(12, 1, 2, 4) : kind == 41 ? At(12, 4, 6, 1, 5) : kind == 42 || kind == 43 ? At(12, 8, 7, 6) : kind == 44 ? At(12, 9, 8, 6) : kind == 23 ? At(12, 2, 1, 4) : kind == 26 ? At(12, 1, 2) : l.Skin;
            if (l.Roof < 3 && !show) l.Roof = home && kind != 30 && kind != 36 ? At(13, 1, 2) : l.Roof; if (kind == 39 || kind == 40 || kind == 41) l.Roof = seed % 3 == 0 ? 2 : 3; if (kind != 4 && l.Slope < 4) l.Slope = At(14, 1, 2, 2, home ? 3 : 1); else if (kind == 29) l.Slope = At(14, 4, 3, 2);
            l.Cover = holy && kind != 4 ? At(15, 1, 1, 2, 3) : kind == 4 || kind == 32 || kind == 44 ? At(15, 1, 1, 4, 5) : l.Cover; l.Tile = l.Cover == 2 ? 0xded9cc : l.Cover == 3 ? 0x5f8a74 : l.Cover == 4 ? 0x7a6048 : l.Cover == 5 ? 0xb39655 : At(16, 0xb5633f, 0x9c4a35, 0xa8694a, 0xc77a45);
            l.Stone = army ? At(17, 0xb4a68a, 0xcbbd9c, 0xa9a69c, 0x9a8468) : At(17, 0xe8e4da, 0xe3dac2, 0xdccfae, 0xcbbd9c, 0xcfae74, 0xd3a893, l.Stone); l.Accent = At(18, 0x9b3427, 0x9b3427, 0x6d2a2c, 0x2f5f94, 0x3f7a55, 0xc58a34); l.Brick = At(19, 0xb8714e, 0xb06a4a, 0xa85a3e, 0xb98a68); l.Wall = army ? At(20, 0xebe6da, 0xe3d8bd) : At(20, 0xe3d8bd, 0xebe6da, 0xdf9f7a, 0xe0bb5c, 0xc87a48, 0xcf9a8c, 0x9db4ba, 0x8f9a68);
            int more = kind == 31 ? At(21, 3, 4, 5) : kind == 29 || kind == 42 ? At(21, 2, 3, l.F) : kind == 35 || kind == 32 ? At(21, 1, 2, 2) : kind == 23 ? At(21, 1, 2, 3) : kind == 24 ? 1 + seed % 2 : kind == 25 ? At(21, 3, 4, 5) : l.F; if (index == 0) l.F = more;
        }
        /// <summary>The thickness of a column so high.</summary>
        int Thick(int h, int order)
        {
            double d = h / new[] { 0, 7.0, 7.5, 8.5, 9.4, 9.4 }[order]; if (Sc == 3) return d < 1.6 ? 1 : d < 2.6 ? 2 : (int)Round(d); if (Sc == 2) return Max(2, (int)Round(d)); int n = 2 * (int)Round(d / 2); return Clamp(n, 4, 26);
        }
        /// <summary>The height of the entablature above it.</summary>
        int High(int h) => Max(V(12, 6, 3, 2), (int)Round(h * 0.2));

        void Colours()
        {
            byte C(int rgb) => g.C(rgb); int s = l.Stone, b = l.Brick;
            stone = C(s); stone2 = C(Tint(s, 1.07)); stone3 = C(Tint(s, 0.89)); shade = C(Tint(s, 0.74)); wall = C(l.Wall); wall2 = C(Tint(l.Wall, 0.92)); foot = C(l.Accent); foot2 = C(Tint(l.Accent, 0.82));
            brick = C(b); brick2 = C(Tint(b, 0.87)); brick3 = C(Tint(b, 1.13)); joint = C(Blend(b, 0xd8ccb4, 0.5)); roof = C(l.Tile); roof2 = C(Tint(l.Tile, 0.88)); roof3 = C(Tint(l.Tile, 1.12)); ridge = C(Tint(l.Tile, 1.03));
            gold = C(0xcf9f3c); bronze = C(0x7d5f38); bronze2 = C(0x96753f); bronze3 = C(0x5e482d); red = C(0x9b3427); blue = C(0x2f5f94); black = C(0x35322f); white = C(0xefebe0); lead = C(0x5a4a3a); water = C(0x6aa7b5); water2 = C(0x86bcc6);
            int gl = a["glass"]; glass = gl == 3 ? (byte)0 : C(gl == 1 ? 0xf3cf78 : gl == 2 ? 0x3c434a : 0x93a9ab); inner = C(0xe2d7c0); inner2 = C(0x8f3528); line = C(0xd3a94c); leaf = C(0x4f7a3a); leaf2 = C(0x3f6630); fire = C(0xf2a13a); fire2 = C(0xf9d768); linen = C(0xe9e2d2); iron = C(0x3a3c3e); clay = C(0xb86f4a); clay2 = C(0x9c5839); skin = C(0xd7a583);
            wood = g.Wood(0x7a5434); plank = new[] { C(0x9a6f45), C(0x8a623c) }; int v = new[] { 0xc79a5a, 0x98a292, 0xb7867b, 0xa7a4a0 }[(kind + seed) % 4]; vein = C(v); vein2 = C(Tint(v, 0.87)); vein3 = C(Tint(v, 1.14)); letter = l.Paint == 2 ? red : l.Paint == 3 ? gold : C(0x7a4a2e);
        }

        // ---- what the walls are made of: the colour of a place and how deep it lies ----
        byte Ashlar(int s, int y, int rh, int w)
        {
            int row = Mod(y, 1 << 20) / rh, q = s + 8192 + ((row & 1) == 0 ? w / 4 : w * 3 / 4); if (Sc < 2 && (Mod(y, rh) == 0 || q % w == 0)) return stone3; double v = Hash(q / w, row, seed); return v < 0.2 ? stone2 : stone;
        }
        byte Bricks(int s, int y)
        {
            int rh = V(3, 2, 1, 1), w = V(10, 5, 3, 2), row = Mod(y, 1 << 20) / rh, q = s + 8192 + (row & 1) * w / 2; if (Sc == 0 && Mod(y, rh) == 0) return joint; double v = Hash(q / w, row, seed + 1); return v < 0.27 ? brick2 : v > 0.8 ? brick3 : brick;
        }
        byte Rubble(int s, int y, out int d)
        {
            // stones of all shapes: every stone is the nearest to its own middle
            int k = V(9, 5, 3, 2), i = Mod(s, 1 << 16) / k, j = Mod(y, 1 << 16) / k; double best = 1e9, next = 1e9; int id = 0; d = 0;
            for (int u = i - 1; u <= i + 1; u++) for (int v = j - 1; v <= j + 1; v++) { double x = (u + 0.2 + 0.6 * Hash(u, v, seed + 2)) * k, z = (v + 0.2 + 0.6 * Hash(u, v, seed + 3)) * k, q = Sq(Mod(s, 1 << 16) + 0.5 - x) + Sq((Mod(y, 1 << 16) + 0.5 - z) * 1.3); if (q < best) { next = best; best = q; id = u * 131 + v; } else if (q < next) next = q; }
            if (Sc < 2 && Sqrt(next) - Sqrt(best) < V(1, 1, 0, 0) * (Sc == 0 ? 1.15 : 0.6)) { d = Sc == 0 ? 1 : 0; return stone3; } double t = Hash(id, 5, seed); return t < 0.28 ? stone2 : t > 0.76 ? shade : t > 0.6 ? stone3 : stone;
        }
        byte Net(int s, int y)
        {
            int k = V(8, 5, 3, 2), p = Mod(s + y, 1 << 20), q = Mod(s - y, 1 << 20); if (Sc < 2 && (p % k == 0 || q % k == 0)) return stone3; double t = Hash(p / k, q / k, seed + 4); return t < 0.3 ? stone2 : t > 0.8 ? shade : t > 0.62 ? stone3 : stone;
        }
        /// <summary>The bare wall: k one of the kinds of the menu, s along it, y above its foot, high its height.</summary>
        byte Skin(int k, int s, int y, int len, int high, out int d)
        {
            d = 0; int e = Min(s, len - 1 - s);
            switch (k)
            {
                case 1: return Ashlar(s, y, V(9, 5, 3, 2), V(22, 12, 7, 4));
                case 2: { int rh = V(12, 6, 3, 2), w = V(26, 13, 7, 4), row = y / rh, q = s + 8192 + (row & 1) * w / 2, x = q % w, z = y % rh; if (z == 0 || x == 0) { d = Sc < 2 ? 1 : 0; return shade; } double v = Hash(q / w, row, seed); if (Sc == 0 && z > 2 && x > 2 && x < w - 2 && z < rh - 2 && Noise(s / 3.0, y / 3.0, seed) > 0.42) d = -1; return v < 0.3 ? stone2 : v > 0.72 ? stone3 : stone; }
                case 3: return Bricks(s, y);
                case 4: { int p = V(26, 13, 7, 4), b = V(6, 4, 2, 1); return Mod(y, p) >= p - b ? Bricks(s, y) : Ashlar(s, y, V(5, 3, 2, 1), V(10, 6, 4, 2)); }
                case 5: { int p = V(12, 6, 3, 2), q = V((y / p & 1) == 0 ? 14 : 8, (y / p & 1) == 0 ? 7 : 4, (y / p & 1) == 0 ? 3 : 2, 1); return e < q || y < V(6, 3, 1, 1) ? Bricks(s, y) : Net(s, y); }
                case 6: return Rubble(s, y, out d);
                case 8: { int f = Max(1, Min(high / 3, V(20, 10, 5, 2))), b = V(2, 1, 1, 0); if (y < f) return y < V(3, 1, 0, 0) ? foot2 : foot; if (Sc == 0 && (y == f + 2 || y == f + 3)) return line; return y < f + b && Sc > 0 ? line : wall; }
                case 9:
                    {
                        int b = V(4, 2, 1, 1), n = Max(1, (int)Round(len / (double)V(24, 12, 7, 4))), m = Max(1, (int)Round(high / (double)V(22, 11, 6, 4))); bool post = false; for (int i = 0; i <= n && !post; i++) { int x = i * (len - b) / n; post = s >= x && s < x + b; }
                        bool rail = false; for (int i = 0; i <= m && !rail; i++) { int x = i * (high - b) / m; rail = y >= x && y < x + b; } if (post || rail) { d = -V(1, 0, 0, 0); return post ? wood[0] : wood[1]; } return wall;
                    }
                default: return wall;
            }
        }
        byte Core(int k) => k == 2 ? shade : k == 3 || k == 4 ? brick : k == 1 || k == 5 || k == 6 ? stone3 : wall;
        /// <summary>The painted plaster inside: a dado, panels between bands, a light upper zone.</summary>
        byte Fresco(int s, int y, int len, int high)
        {
            int dado = Min(high / 4, V(14, 7, 3, 1)), top = Min(high - 1, Max(dado + 2, Min(high * 7 / 10, V(88, 44, 22, 11)))), n = Max(1, (int)Round(len / (double)V(40, 20, 10, 6))), w = Max(1, len / n), x = Mod(s - (len - n * w) / 2, w), e = Min(x, w - 1 - x), b = V(3, 1, 1, 0);
            if (y < dado) return Sc < 2 && y >= dado - V(2, 1, 0, 0) ? line : black; if (y >= top) return y < top + V(2, 1, 1, 0) ? line : inner; if (e < b) return Mod(s - (len - n * w) / 2, w) == e ? line : black; int k = Mod((s - (len - n * w) / 2) / w, 2); return k == 0 ? inner2 : g.C(0xcf9a3e);
        }
        byte Lining(int mode, int s, int y, int len, int high, byte own) => mode == 0 ? own : mode == 1 ? inner : Fresco(s, y, len, high);
        /// <summary>A straight wall on a pen: x0..x1 along it, t thick, the skin outside, the lining inside (0 the bare core, 1 light plaster, 2 painted, 3 as outside); ends: only the outside near both ends.</summary>
        void Wall(Pen q, int x0, int x1, int y0, int y1, int t, int k, int lining = 1, int ends = 0)
        {
            int len = x1 - x0, high = y1 - y0; if (len <= 0 || high <= 0) return; byte core = Core(k); if (t > 1 && ends == 0) q.Box(x0, y0, 1, x1, y1, t, core);
            for (int s = 0; s < len; s++)
            {
                if (ends > 0 && s >= ends && s < len - ends) continue; int from = 0; byte c = 0; int d = 0;
                for (int y = 0; y <= high; y++) { int e = 0; byte n = y < high ? Skin(k, s, y, len, high, out e) : (byte)0; if (y > 0 && (n != c || e != d)) { if (d < 1) q.Box(x0 + s, y0 + from, d, x0 + s + 1, y0 + y, 1, c); else q.Box(x0 + s, y0 + from, 0, x0 + s + 1, y0 + y, 1, 0); if (d > 0) q.Box(x0 + s, y0 + from, 1, x0 + s + 1, y0 + y, 2, c); from = y; } c = n; d = e; }
                if (ends > 0 || t < 2 || lining == 0 || lining < 3 && len > 2 * t && (s < t || s >= len - t)) continue; from = 0; c = 0;
                for (int y = 0; y <= high; y++) { byte n = y >= high ? (byte)0 : lining == 3 ? Skin(k, s, y, len, high, out _) : Lining(lining, len > 2 * t ? s - t : s, y, len > 2 * t ? len - 2 * t : len, high, core); if (y > 0 && n != c) { q.Box(x0 + s, y0 + from, t - 1, x0 + s + 1, y0 + y, t, c); from = y; } c = n; }
            }
        }
        /// <summary>Four walls; mask: bits of the sides.</summary>
        void Walls(Rect r, int y0, int y1, int t, int k, int lining = 1, int mask = 15) { foreach (int s in new[] { 1, 3, 0, 2 }) if ((mask >> s & 1) != 0) Wall(r.On(g, s), 0, r.Long(s), y0, y1, t, k, lining); if (t > 1 && (mask & 5) != 0) foreach (int s in new[] { 1, 3 }) if ((mask >> s & 1) != 0) Wall(r.On(g, s), 0, r.Long(s), y0, y1, t, k, 0, t); }

        // ---- floors ----
        /// <summary>A floor up to the height y. Style: 0 slabs, 1 marble squares, 2 black and white mosaic with a border, 3 planks, 4 plain.</summary>
        void Pave(Rect r, int y, int thick, int style, Func<int, int, bool> where = null)
        {
            int k = V(16, 8, 4, 2);
            if (thick > 1) { if (where == null) g.Box(r.X0, y - thick, r.Z0, r.X1, y - 1, r.Z1, style == 3 ? wood[0] : stone3); else for (int x = r.X0; x < r.X1; x++) for (int z = r.Z0; z < r.Z1; z++) if (where(x, z)) g.Box(x, y - thick, z, x + 1, y - 1, z + 1, style == 3 ? wood[0] : stone3); }
            for (int x = r.X0; x < r.X1; x++) for (int z = r.Z0; z < r.Z1; z++) if (where == null || where(x, z)) g.Set(x, y - 1, z, Paving(r, x, z, style, k));
        }
        byte Paving(Rect r, int x, int z, int style, int k)
        {
            int u = x - r.Mx + 64 * k, v = z - r.Mz + 64 * k, e = Min(Min(x - r.X0, r.X1 - 1 - x), Min(z - r.Z0, r.Z1 - 1 - z));
            if (style == 3) { int p = V(5, 3, 2, 1); return plank[Mod(r.Lx < r.Lz ? x : z, 2 * p) < p ? 0 : 1]; }
            if (style == 4) return stone; if (style == 0) { int row = v / k; if (Sc < 2 && (v % k == 0 || (u + (row & 1) * k / 2) % k == 0)) return stone3; return Hash((u + (row & 1) * k / 2) / k, row, seed) < 0.25 ? stone2 : stone; }
            if (style == 1) { int m = V(12, 6, 3, 2), i = u / m, j = v / m; if (e < V(4, 2, 1, 0)) return foot; bool odd = ((i + j) & 1) != 0; if (Sc == 0 && !odd) { int p = Abs(u % m * 2 - m + 1) + Abs(v % m * 2 - m + 1); if (p < 7) return foot; } return odd ? vein : white; }
            { int b = V(3, 2, 1, 0); if (e >= b && e < 2 * b || Sc == 0 && e == 8) return black; int m = V(10, 6, 4, 3), p = Mod(u, m), q = Mod(v, m); if (e > 2 * b + 2) { int o = Abs(2 * p - m + 1) + Abs(2 * q - m + 1); if (Sc == 0 ? o < 4 || o >= m - 1 && o < m + 1 : Sc == 1 ? o < 3 : p == 0 && q == 0) return black; } return white; }
        }
        /// <summary>A coffered ceiling hanging below the height y.</summary>
        void Coffers(Rect r, int y, int thick)
        {
            if (r.Lx < 2 || r.Lz < 2) return; int k = V(16, 8, 5, 4), nx = Max(1, (int)Round(r.Lx / (double)k)), nz = Max(1, (int)Round(r.Lz / (double)k)); g.Box(r.X0, y - thick, r.Z0, r.X1, y, r.Z1, stone); if (Sc > 1 || thick < 2) return;
            for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { int x0 = r.X0 + r.Lx * i / nx, x1 = r.X0 + r.Lx * (i + 1) / nx, z0 = r.Z0 + r.Lz * j / nz, z1 = r.Z0 + r.Lz * (j + 1) / nz, b = V(2, 1, 0, 0); if (x1 - x0 < 3 * b + 1 || z1 - z0 < 3 * b + 1) continue; g.Box(x0 + b, y - thick, z0 + b, x1 - b, y - 1, z1 - b, 0); g.Box(x0 + b, y - 1, z0 + b, x1 - b, y, z1 - b, blue); if (thick > 3) { g.Box(x0 + b, y - 2, z0 + b, x1 - b, y - 1, z1 - b, stone3); g.Box(x0 + 2 * b, y - 2, z0 + 2 * b, x1 - 2 * b, y - 1, z1 - 2 * b, 0); } int cx = (x0 + x1) / 2, cz = (z0 + z1) / 2; g.Box(cx - 1, y - 2, cz - 1, cx + 1, y - 1, cz + 1, gold); }
        }
        /// <summary>A flight of steps rising inwards from the front edge z0 of the pen: n steps, x0..x1 wide.</summary>
        void Flight(Pen q, int x0, int x1, int y0, int y1, int zTop, bool solid = true)
        {
            int n = Max(1, (int)Round((y1 - y0) / (double)Step)); for (int i = 0; i < n; i++) { int y = y1 - (y1 - y0) * i / n, z = zTop - i * Tread; if (i == 0) continue; q.Box(x0, solid ? y0 : Max(y0, y - 2 * Step), z, x1, y - 1, z + Tread, stone); q.Box(x0, y - 1, z, x1, y, z + Tread, stone2); }
        }
        int Run(int h) => (Max(1, (int)Round(h / (double)Step)) - 1) * Tread;

        // ---- columns ----
        readonly Dictionary<string, List<Bx>> made = new Dictionary<string, List<Bx>>();
        static bool Disc(int i, int j, int d) { double r = d / 2.0 + (d >= 12 ? 0.4 : d >= 8 ? 0.3 : d == 3 ? -0.2 : 0.1); return Sq(i + 0.5 - d / 2.0) + Sq(j + 0.5 - d / 2.0) <= r * r; }
        /// <summary>How far base and capital reach beyond the shaft.</summary>
        int Pad(int d) => d >= 14 ? 3 : d >= 8 ? 2 : d >= 3 ? 1 : d == 2 && Sc < 3 ? 1 : 0;
        int BaseHigh(int d) => d >= 14 ? 7 : d >= 6 ? d / 2 : d >= 4 ? 2 : d >= 3 ? 1 : 0;
        int CapHigh(int d, int order) => order < 3 ? (d >= 8 ? d / 2 : d >= 5 ? 3 : d >= 3 ? 2 : 1) : order == 3 ? (d >= 8 ? Max(4, d / 2) : d >= 4 ? 3 : d >= 3 ? 2 : 1) : d >= 8 ? d + 2 : d >= 4 ? d + 1 : d == 3 ? 3 : 2;
        /// <summary>A column; x, z the first voxel of the square its shaft stands in, clip: nothing is drawn deeper than this (for half columns on a wall).</summary>
        void Column(Pen q, int x, int y, int z, int h, int d, int order, int shaft, int clip = 9999, bool based = true)
        {
            string key = h + " " + d + " " + order + " " + shaft + " " + based; if (!made.TryGetValue(key, out var m)) { m = new List<Bx>(); Shape(m, h, d, order, shaft, based); made[key] = m; }
            foreach (var b in m) { int z1 = Min(z + b.Z1, clip); if (z + b.Z0 < z1) q.Box(x + b.X0, y + b.Y0, z + b.Z0, x + b.X1, y + b.Y1, z1, b.C); }
        }
        static readonly string[][] Scrolls = { new[] { ".####.", ".....#", "###..#", "#.#..#", "#....#", ".####." }, new[] { "..###..", ".....#.", ".###..#", "#..#..#", "#.....#", ".#...#.", "..###.." }, new[] { "..####..", "......#.", ".####..#", "#....#.#", "#.##.#.#", "#..##..#", ".#....#.", "..####.." } };
        // the right-hand scroll of an Ionic capital, j counts from the top
        static bool Scroll(int i, int j, int n)
        {
            if (n < 6) { int e = Min(Min(i, n - 1 - i), Min(j, n - 1 - j)); return e == 0 || n == 5 && e == 2; } if (n < 9) return Scrolls[n - 6][j][i] == '#';
            double u = i + 0.5 - n / 2.0, v = j + 0.5 - n / 2.0, r = Sqrt(u * u + v * v), p = n / 4.0, an = Atan2(u, -v) / (2 * PI); if (an < 0) an += 1; if (r < p * 0.55) return true; double q = (n / 2.0 - r) / p - an; return q - Floor(q) < 0.5;
        }
        void Shape(List<Bx> m, int h, int d, int order, int shaft, bool based)
        {
            void Put(int x0, int y0, int z0, int x1, int y1, int z1, byte c) { if (x1 > x0 && y1 > y0 && z1 > z0) m.Add(new Bx { X0 = x0, Y0 = y0, Z0 = z0, X1 = x1, Y1 = y1, Z1 = z1, C = c }); }
            void Slab(int dd, int y0, int y1, byte c, bool round = true, int cut = 0) { int o = (dd - d) / 2; for (int j = 0; j < dd; j++) { int i0 = round ? 0 : Max(0, cut - Min(j, dd - 1 - j)); if (round) while (i0 < dd && !Disc(i0, j, dd)) i0++; if (dd - 2 * i0 > 0) Put(i0 - o, y0, j - o, dd - i0 - o, y1, j - o + 1, c); } }
            int hb = based ? Min(BaseHigh(d), h / 4) : 0, hc = Min(CapHigh(d, order), h / 2), pad = Pad(d), w = d + 2 * pad, y0 = hb, y1 = h - hc; bool dye = shaft == 4; byte body = dye ? vein : stone;
            // the shaft
            for (int j = 0; j < d; j++)
                for (int i = 0; i < d; i++)
                {
                    if (!Disc(i, j, d)) continue; bool I(int p, int r) => p >= 0 && r >= 0 && p < d && r < d && Disc(p, r, d); bool edge = !I(i - 1, j) || !I(i + 1, j) || !I(i, j - 1) || !I(i, j + 1); double u = i + 0.5 - d / 2.0, v = j + 0.5 - d / 2.0; int k = (int)Floor(Min(Abs(u), Abs(v)));
                    if (!edge) { Put(i, y0, j, i + 1, y1, j + 1, body); continue; }
                    if (shaft == 4) { int from = y0; byte c = 0; for (int y = y0; y <= y1; y++) { double n = Noise((u + 0.6 * v) / Vd(4, 2.4, 2, 2) + 40 + Noise(y / 9.0, u / 5, seed) * 2, y / Vd(7, 4, 3, 2), seed + 21); byte e = y == y1 ? (byte)0 : n > 0.68 ? vein3 : n < 0.3 ? vein2 : vein; if (y > y0 && e != c) { Put(i, from, j, i + 1, y, j + 1, c); from = y; } c = e; } continue; }
                    if (shaft == 5) { double t = Atan2(v, u) / (2 * PI) * 5; int from = y0; int c = -1; for (int y = y0; y <= y1; y++) { double f = t + y / (d * 0.55); int e = y == y1 ? -2 : y < y0 + 1 || y > y1 - 2 ? 1 : f - Floor(f) < 0.42 ? 0 : 1; if (y > y0 && e != c) { if (c == 1 || d < 8) Put(i, from, j, i + 1, y, j + 1, c == 1 ? stone2 : stone3); from = y; } c = e; } continue; }
                    int mid = shaft == 3 ? y0 + (y1 - y0) * 2 / 5 : y0 + (d >= 8 ? 1 : 0), end = y1 - (d >= 8 ? 1 : 0); bool flute = (shaft == 2 || shaft == 3) && d >= 5 && (k & 1) == 1; byte low = shaft == 3 ? foot : stone;
                    if (mid > y0) Put(i, y0, j, i + 1, mid, j + 1, low); if (!flute) Put(i, mid, j, i + 1, y1, j + 1, stone); else { if (d < 8) Put(i, mid, j, i + 1, y1, j + 1, shade); else if (end < y1) Put(i, end, j, i + 1, y1, j + 1, stone); }
                }
            if (shaft == 6) { int p = Max(2, d * 5 / 8); for (int y = y0 + p; y + p <= y1; y += 2 * p) { Slab(d + (d >= 4 ? 2 : 0), y, y + p, d >= 4 ? stone3 : stone2); if (d >= 8) { Slab(d + 2, y, y + 1, shade); Slab(d + 2, y + p - 1, y + p, stone); } } }
            if (shaft == 3 && d >= 8) Slab(d + 2, y0 + (y1 - y0) * 2 / 5 - 1, y0 + (y1 - y0) * 2 / 5 + 1, line);
            // the base
            if (order == 1 || order == 2) { if (hb >= 4) { Slab(w, 0, hb / 2, stone, false); Slab(w, hb / 2, hb - 1, stone2); Slab(d + 2, hb - 1, hb, stone); } else if (hb == 3) { Slab(w, 0, 1, stone, false); Slab(w, 1, 2, stone2); Slab(d, 2, 3, stone); } else if (hb == 2) { Slab(w, 0, 1, stone, false); Slab(w, 1, 2, stone2); } else if (hb == 1) Slab(w, 0, 1, stone2, false); }
            else if (hb >= 6) { Slab(w, 0, 2, stone, false); Slab(w, 2, 4, stone2); Slab(d, 4, 5, stone3); if (hb > 6) Slab(d + 2, 4, 5, stone3); Slab(d + 2, 5, hb, stone2); }
            else if (hb == 5) { Slab(w, 0, 1, stone, false); Slab(w, 1, 3, stone2); Slab(d, 3, 4, stone3); Slab(d + 2, 4, 5, stone2); }
            else if (hb == 4) { Slab(w, 0, 1, stone, false); Slab(w, 1, 2, stone2); Slab(d, 2, 3, stone3); Slab(d + 2, 3, 4, stone2); }
            else if (hb == 3) { Slab(w, 0, 1, stone, false); Slab(w, 1, 2, stone2); Slab(d, 2, 3, stone3); } else if (hb == 2) { Slab(w, 0, 1, stone, false); Slab(w, 1, 2, stone2); } else if (hb == 1) Slab(w, 0, 1, stone2, false);
            // the capital
            byte rich = l.Paint == 3 ? gold : stone2, deep = l.Paint == 2 ? blue : l.Paint == 3 ? stone : stone3; int t0 = y1;
            if (order < 3)
            {
                if (hc >= 4) { int ab = hc >= 6 ? 2 : 1; w = d + (hc >= 6 ? 4 : 2); Slab(d + 2, t0, t0 + 1, stone2); Slab(d, t0 + 1, h - ab - 1, stone); if (hc >= 7) Slab(d + 2, h - ab - 2, h - ab - 1, stone); Slab(d + 2, h - ab - 1, h - ab, order == 2 ? rich : stone); Slab(w, h - ab, h, stone2, false); }
                else if (hc == 3) { Slab(d, t0, t0 + 1, stone3); Slab(d + 2, t0 + 1, t0 + 2, stone); Slab(d + 2, t0 + 2, h, stone2, false); } else if (hc == 2) { Slab(d, t0, t0 + 1, stone3); Slab(w, t0 + 1, h, stone2, false); } else Slab(d == 1 ? 3 : w, t0, h, stone2, false, d == 1 ? 1 : 0);
            }
            else if (order == 3)
            {
                if (hc >= 4)
                {
                    int dv = hc - 1, o = pad; Slab(d + 2, t0, h - 1, stone); for (int i = 0; i < d; i++) { byte c = (i + d / 2) % 3 == 1 ? shade : rich; Put(i, h - 3, -1, i + 1, h - 2, 0, c); Put(i, h - 3, d, i + 1, h - 2, d + 1, c); }
                    foreach (int s in new[] { -o, d + o - dv }) for (int i = 0; i < dv; i++) for (int j = 0; j < dv; j++) { if (!Disc(i, j, dv)) continue; bool on = Scroll(s < 0 ? dv - 1 - i : i, dv - 1 - j, dv); int yy = h - 1 - dv + j; Put(s + i, yy, 0, s + i + 1, yy + 1, d, stone); Put(s + i, yy, on ? -2 : -1, s + i + 1, yy + 1, 0, on ? rich : shade); Put(s + i, yy, d, s + i + 1, yy + 1, on ? d + 2 : d + 1, on ? rich : shade); }
                    Slab(d + 4, h - 1, h, stone2, false);
                }
                else if (hc == 3) { Slab(d, t0, h - 1, stone); foreach (int s in new[] { -1, d - 1 }) { Put(s, t0, -1, s + 2, h - 1, d + 1, rich); Put(s == -1 ? 0 : s, t0 + 1, -1, s == -1 ? 1 : s + 1, h - 1, 0, shade); } Slab(d + 2, h - 1, h, stone2, false); }
                else if (hc == 2) { Slab(d, t0, t0 + 1, stone3); Put(-1, t0, 0, 0, h, d, rich); Put(d, t0, 0, d + 1, h, d, rich); Slab(w, t0 + 1, h, stone2, false); } else Slab(d == 1 ? 3 : w, t0, h, stone2, false, d == 1 ? 1 : 0);
            }
            else if (d >= 4)
            {
                int ab = d >= 12 ? 2 : 1, s2 = d >= 8 ? (int)(d * 0.75) : d / 2 + (d >= 6 ? 2 : 1), n = 2 * s2 + (d & 1), o = (n - d) / 2, bell = hc - ab; bool mix = order == 5; if (d >= 8) Slab(d + 2, t0, t0 + 1, stone2);
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                    {
                        double u = i + 0.5 - n / 2.0, v = j + 0.5 - n / 2.0, r = Sqrt(u * u + v * v), an = Atan2(v, u) / (PI / 4), r0 = d / 2.0 + (d >= 8 ? 0.3 : 0.1), a1 = Abs(an - 0.5 - Round(an - 0.5)), a2 = Abs(an - Round(an)), dg = Abs(Abs(u) - Abs(v)); int run = 0; byte c = 0;
                        for (int y = d >= 8 ? 1 : 0; y <= bell; y++)
                        {
                            double t = (y + 0.5) / bell, big = d >= 8 ? 1 : 0.62, rb = r0 + Max(0, t - 0.55) * 2.4 * big; byte e = 0;
                            if (y < bell)
                            {
                                if (r <= rb) e = deep; double top1 = mix ? 0.36 : 0.42, top2 = mix ? 0.62 : 0.72;
                                if (t > 0.2 && t < top2 && a2 < 0.40 - Max(0, t - top2 + 0.16) * 1.3 && r <= r0 + (t > top2 - 0.16 ? 2.5 : 1.35) * big) e = d >= 10 && a2 < 0.07 ? stone : rich;
                                if (t < top1 && a1 < 0.42 - Max(0, t - top1 + 0.15) * 1.6 && r <= r0 + (t > top1 - 0.14 ? 2.3 : 1.4) * big) e = d >= 10 && a1 < 0.07 ? stone : rich;
                                if (t > top2 - (mix ? 0.04 : 0) && dg < (mix ? 2.1 : 1.6) * (d >= 8 ? 1 : 0.7) && r <= s2 * 1.41 - 0.7 && r > rb - 1) e = mix && Sc == 0 && t < 0.92 && t > 0.7 && dg < 0.8 ? shade : rich; if (mix && t > 0.64 && t < 0.78 && r <= rb + 0.6 && e == deep) e = ((int)Floor(an * 3 + 40) & 1) == 0 ? rich : stone;
                            }
                            if (e != c) { if (c != 0) Put(i - o, t0 + run, j - o, i - o + 1, t0 + y, j - o + 1, c); run = y; c = e; }
                        }
                        double q = Min(Abs(u), Abs(v)) / s2, lim = s2 - (d >= 8 ? 2 : 1) * (1 - q * q) + 0.01; if (Max(Abs(u), Abs(v)) <= lim && Abs(u) + Abs(v) <= 2 * s2 - (d >= 8 ? 1.5 : 0.5)) Put(i - o, h - ab, j - o, i - o + 1, h, j - o + 1, stone2);
                        if (d >= 8 && Min(Abs(u), Abs(v)) < 1.1 && Max(Abs(u), Abs(v)) < s2 && Max(Abs(u), Abs(v)) > s2 - 2.6) Put(i - o, h - ab - (d >= 12 ? 0 : 0), j - o, i - o + 1, h, j - o + 1, l.Paint == 1 ? stone : gold);
                    }
            }
            else if (d == 3) { Slab(d, t0, t0 + 1, stone3); Slab(5, t0 + 1, t0 + 2, rich); Slab(5, t0 + 2, h, stone2, false); } else if (d == 2) { Slab(2, t0, t0 + 1, rich); Slab(4, h - 1, h, stone2, false, 1); } else { Slab(1, t0, t0 + 1, rich); Slab(3, h - 1, h, stone2, false, 1); }
        }
        /// <summary>The first voxels of n columns d wide which stand evenly over len, the outer ones flush with the ends; the halves mirror each other.</summary>
        static int[] Spots(int len, int n, int d)
        {
            if (n <= 1) return new[] { (len - d) / 2 }; var r = new int[n]; for (int i = 0; i < (n + 1) / 2; i++) { r[i] = (int)Round(i * (len - d) / (double)(n - 1)); r[n - 1 - i] = len - d - r[i]; } if ((n & 1) == 1) r[n / 2] = (len - d) / 2; return r;
        }
        /// <summary>A flat pilaster on a wall, w wide and p proud of it.</summary>
        void Pilaster(Pen q, int x, int y, int w, int h, int p, int order, int shaft)
        {
            int hb = w >= 8 ? w / 2 - 1 : w >= 4 ? 2 : w >= 3 ? 1 : 0, hc = order >= 4 ? (w >= 8 ? w + 1 : w >= 4 ? w : w >= 3 ? 2 : 1) : w >= 8 ? Max(3, w / 2) : w >= 4 ? 2 : 1, e = w >= 8 ? 2 : w >= 3 ? 1 : 0; if (h < hb + hc + 2) { hb = 0; hc = Min(hc, 1); } byte rich = l.Paint == 3 ? gold : stone2, body = shaft == 4 ? vein : stone; int y1 = y + h - hc;
            q.Box(x, y + hb, -p, x + w, y1, 1, body); if (shaft == 4) { for (int i = 0; i < w; i++) for (int j = y + hb; j < y1; j++) { double n = Noise(i / 3.0 + Noise(j / 8.0, i / 5.0, seed) * 2, j / Vd(6, 4, 3, 2), seed + 31); if (n > 0.66 || n < 0.32) q.Set(x + i, j, -p, n > 0.66 ? vein3 : vein2); } }
            if ((shaft == 2 || shaft == 3) && w >= 5) for (int i = 1; i < w - 1; i++) if ((Min(i, w - 1 - i) & 1) == 1 && !(w % 4 == 0 && (i == w / 2 || i == w / 2 - 1))) { int from = shaft == 3 ? y + hb + (y1 - y - hb) / 3 : y + hb + 1; if (p > 1) q.Box(x + i, from, -p, x + i + 1, y1 - 1, -p + 1, 0); else q.Box(x + i, from, -p, x + i + 1, y1 - 1, -p + 1, stone3); }
            if (shaft == 3) q.Box(x, y + hb, -p, x + w, y + hb + (y1 - y - hb) / 3, 1, foot);
            if (hb > 0) { q.Box(x - e, y, -p - e, x + w + e, y + (hb + 1) / 2, 1, stone); if (hb > 1) q.Box(x - e, y + (hb + 1) / 2, -p - e, x + w + e, y + hb - (hb > 2 ? 1 : 0), 1, stone2); if (hb > 2) q.Box(x - 1, y + hb - 1, -p - 1, x + w + 1, y + hb, 1, stone2); }
            if (order < 4 || hc < 3) { q.Box(x, y1, -p, x + w, y + h, 1, stone); if (hc > 2) q.Box(x - 1, y1, -p - 1, x + w + 1, y1 + 1, 1, stone2); q.Box(x - e, y + h - Max(1, hc / 3), -p - e, x + w + e, y + h, 1, stone2); if (hc > 3) q.Box(x - 1, y + h - Max(1, hc / 3) - 1, -p - 1, x + w + 1, y + h - Max(1, hc / 3), 1, stone); return; }
            q.Box(x, y1, -p, x + w, y + h, 1, l.Paint == 2 ? blue : stone3); int ab = w >= 10 ? 2 : 1, n2 = Max(2, (int)Round(w / 4.0)), bell2 = hc - ab;
            for (int i = -e; i < w + e; i++) for (int j = 0; j < bell2; j++) { double t = (j + 0.5) / bell2, u = (i + 0.5) / w * n2, a1 = Abs(u - Floor(u) - 0.5), a2 = Abs(u - Round(u)); int o = 0; if (t < 0.72 && t > 0.25 && a2 < 0.36 - Max(0, t - 0.56) * 1.2) o = t > 0.56 ? 2 : 1; if (t < 0.42 && a1 < 0.4 - Max(0, t - 0.28) * 1.4) o = t > 0.28 ? 2 : 1; double cx = Min(i + 0.5 + e, w + e - i - 0.5); if (t > 0.72 && cx < e + 1.5) o = 2; if (o > 0 && (i >= 0 && i < w || t > 0.72)) q.Box(x + i, y1 + j, -p - Min(o, e), x + i + 1, y1 + j + 1, 1, rich); }
            q.Box(x - e, y + h - ab, -p - e, x + w + e, y + h, 1, stone2); if (l.Paint > 1) q.Box(x + w / 2 - 1, y + h - ab, -p - e - (Sc == 0 ? 1 : 0), x + w / 2 + 1, y + h, -p, gold);
        }

        // ---- mouldings and what the columns carry ----
        void Crown(Pen q, int x0, int x1, int y, List<Row> rows, int t, bool left, bool right)
        {
            int len = x1 - x0; for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i]; int pa = left ? r.P : 0, pb = right ? r.P : 0; if (r.T == 0) { q.Box(x0 - pa, y + i, -r.P, x1 + pb, y + i + 1, t, r.C); continue; }
                q.Box(x0 - (left ? r.Q : 0), y + i, -r.Q, x1 + (right ? r.Q : 0), y + i + 1, t, r.C2 != 0 ? r.C2 : r.C); int from = int.MinValue; for (int s = x0 - pa; s <= x1 + pb; s++) { bool tooth = s < x1 + pb && Tooth(s - x0, len, r); if (tooth && from == int.MinValue) from = s; if (!tooth && from != int.MinValue) { q.Box(from, y + i, -r.P, s, y + i + 1, Min(t, 1), r.C); from = int.MinValue; } }
            }
        }
        static bool Tooth(int s, int len, Row r)
        {
            if (s < 0) return s < r.T - r.P; if (s >= len) return s >= len + r.P - r.T; int p = r.T + r.G; double u = s + 0.5 - len / 2.0; if (((r.T ^ len) & 1) != 0) u -= 0.5; u -= p * Round(u / p); return Abs(u) < r.T / 2.0;
        }
        /// <summary>Mouldings round a rectangle; mask: bits of the sides, their free ends are mitred.</summary>
        void Ring(Rect r, int y, List<Row> rows, int t, int mask = 15) { for (int s = 0; s < 4; s++) if ((mask >> s & 1) != 0) Crown(r.On(g, s), 0, r.Long(s), y, rows, t, (mask >> ((s + 1) & 3) & 1) != 0, (mask >> ((s + 3) & 3) & 1) != 0); }
        List<Row> Cornice(int h, int order)
        {
            var r = new List<Row>(); byte c = stone, hi = stone2, lo = stone3, back = l.Paint == 2 ? red : stone3, top = l.Paint == 3 ? gold : stone2; void A(int p, byte k, int n = 1) { for (int i = 0; i < n; i++) r.Add(new Row(p, k)); } void Z(int p, int q, int t, int g, byte k, int n = 1) { for (int i = 0; i < n; i++) r.Add(new Row(p, k, t, g, q, back)); }
            int tw = V(2, 1, 1, 1), gp = V(2, 1, 1, 1); bool teeth = order > 1 && Sc < 3; if (h <= 0) return r;
            if (h == 1) { A(1, hi); return r; } if (h == 2) { if (teeth && Sc > 0) Z(1, 0, tw, gp, c); else A(1, c); A(Sc > 1 ? 1 : 2, hi); return r; }
            if (h == 3) { if (teeth) Z(1, 0, tw, gp, c); else A(1, c); A(2, c); A(2, top); return r; }
            if (h == 4) { A(1, lo); if (teeth) Z(2, 1, tw, gp, c); else A(2, c); A(3, c); A(3, top); return r; }
            if (h == 5) { A(1, lo); if (teeth) Z(2, 1, tw, gp, c); else A(2, c); A(3, c); A(4, c); A(4, top); return r; }
            int left = h - 5; A(1, hi); if (teeth) Z(3, 1, tw, gp, c, 2); else { A(2, c); A(2, lo); } if (order > 3 && left >= 3) { A(4, hi); Z(6, 4, 3, 5, hi, 2); left -= 3; A(7, c, 1 + left); A(8, top); } else if (order == 2 && left >= 2) { Z(5, 3, 6, 4, hi, 1); left--; A(6, c, 1 + left); A(6, top); } else { if (left >= 2) { A(3, lo); left--; } A(5, c, 1 + left); A(6, top); } return r;
        }
        List<Row> Beam(int h, int order)
        {
            var r = new List<Row>(); for (int i = 0; i < h; i++) { bool crown = i == h - 1 && h > 1; int p = crown ? (h >= 6 ? 2 : Sc < 3 ? 1 : 0) : h >= 7 && order > 2 && i >= (h - 1) / 2 ? 1 : 0; r.Add(new Row(p, crown ? stone2 : h >= 7 && order > 2 && i == (h - 1) / 2 ? stone3 : stone)); } return r;
        }
        /// <summary>Heights of architrave, frieze and cornice.</summary>
        int[] Split(int e, int frieze) { int c = Max(1, (int)Round(e * 0.4)), f = Max(1, (int)Round(e * (frieze == 2 || frieze == 4 ? 0.36 : 0.32))); if (frieze == 2 && Sc < 2 && e >= 14) f = Max(f, e >= 22 ? 9 : 7); if (frieze == 6 && Sc < 2 && e >= 12) f = Max(f, e >= 21 ? 8 : 5); if (e < 3) { f = 0; c = Min(c, e); } return new[] { Max(e - c - f, e < 2 ? 0 : 1), f, c }; }
        int Out(int e, int order) { var c = Cornice(Split(e, 1)[2], order); return c.Count == 0 ? 0 : c[c.Count - 1].P; }
        /// <summary>Architrave, frieze and cornice round a rectangle from the height y, e high.</summary>
        void Entab(Rect r, int y, int e, int t, int order, int frieze, int mask = 15, string text = null, double bay = 0, int front = 1)
        {
            var h = Split(e, frieze); var rows = Beam(h[0], order); byte fr = l.Paint == 2 && frieze != 2 ? blue : l.Paint == 2 ? white : stone; for (int i = 0; i < h[1]; i++) rows.Add(new Row(0, fr)); rows.AddRange(Cornice(h[2], order)); Ring(r, y, rows, t, mask);
            for (int s = 0; s < 4; s++) if ((mask >> s & 1) != 0) { var q = r.On(g, s); int f = frieze == 2 && (front >> s & 1) == 0 ? 1 : frieze; Ornament(r.Long(s), y + h[0], h[1], f, text ?? Words, bay, (x, j, o, c) => { if (o > 0) q.Box(x, j, -o, x + 1, j + 1, 0, c); else q.Set(x, j, 0, c); }); }
        }
        /// <summary>What decorates a frieze n long and h high from the height y; put(place, height, how far out, colour).</summary>
        void Ornament(int n, int y, int h, int f, string text, double bay, Action<int, int, int, byte> put)
        {
            byte up = l.Paint == 3 ? gold : l.Paint == 2 ? line : stone2, dk = l.Paint == 2 ? blue : stone3; if (h < 2 || f == 1) return;
            if (f == 2)
            {
                int room = bay < 0 ? (int)(n * -bay) : n - 2;
                string[] rows = null; int size = 1; string s = (text ?? "").Trim(); while (s.Length > 0) { rows = h >= 9 ? Letters(s) : h >= 5 ? TinyLetters(s) : null; if (rows == null || rows[0].Length <= room) break; if (h >= 9) { rows = TinyLetters(s); if (rows[0].Length <= room) break; } int cut = s.LastIndexOf(' '); s = cut > 0 ? s.Substring(0, cut) : s.Substring(0, s.Length - 1); }
                if (s.Length == 0) return; if (rows == null) { int len = Min(Min(n - 4, room), s.Length * V(3, 3, 2, 1)), x0 = (n - len) / 2; for (int i = 0; i < len; i++) { int k = i / V(3, 3, 2, 1); if (Sc < 3 && i % V(3, 3, 2, 1) == V(2, 2, 1, 1) || k < s.Length && s[k] == ' ' || Sc == 3 && Hash(i, 3, seed) < 0.3) continue; for (int j = h > 2 ? 1 : 0; j < (h > 2 ? h - 1 : h); j++) put(x0 + i, y + j, 0, letter); } return; }
                while ((size + 1) * rows.Length <= h - 2 && (size + 1) * rows[0].Length <= room - 2) size++; int w = rows[0].Length * size, at = (n - w) / 2, up0 = (h - rows.Length * size) / 2; for (int r = 0; r < rows.Length * size; r++) for (int i = 0; i < w; i++) if (rows[r / size][i / size] == '#') put(at + w - 1 - i, y + up0 + rows.Length * size - 1 - r, 0, letter); return;
            }
            if (f == 3)
            {
                int w = Max(1, h * 3 / 4) | 1, p = Max(w + 2, bay > 0 ? 0 : h * 2); int m = bay > 0 ? Max(1, (int)Round(n / (bay / Max(1, Round(bay / (h * 2.0)))))) : Max(1, n / p); byte face = l.Paint == 2 ? blue : stone2, field = l.Paint == 2 ? red : stone; for (int i = 0; i < n; i++) for (int j = 0; j < h; j++) put(i, y + j, 0, field);
                for (int k = 0; k <= m; k++) { int x = (int)Round(k * (n - w) / (double)m); if (2 * k > m) x = n - w - (int)Round((m - k) * (n - w) / (double)m); for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) { bool cut = w >= 5 && (i & 1) == 1 && j < h - 1; if (!cut) put(x + i, y + j, Sc < 2 ? 1 : 0, face); else put(x + i, y + j, 0, shade); } if (k == m) break; int x2 = (int)Round((k + 1) * (n - w) / (double)m); if (2 * (k + 1) > m) x2 = n - w - (int)Round((m - k - 1) * (n - w) / (double)m); double c = (x + w + x2) / 2.0, r = Min(h, x2 - x - w) * 0.36; if (h >= 5) for (int i = (int)(c - r); i <= c + r; i++) for (int j = 0; j < h; j++) { double q = Sqrt(Sq(i + 0.5 - c) + Sq(j + 0.5 - h / 2.0)); if (q <= r) put(i, y + j, Sc == 0 ? 1 : 0, q < r * 0.4 ? gold : up); } } return;
            }
            if (f == 4)
            {
                int m = Max(1, (int)Round(n / (h * 2.2))); double p = n / (double)m; byte green = l.Paint == 1 ? stone2 : leaf, tie = l.Paint == 1 ? shade : gold; if (h < 4) { for (int i = 0; i < n; i++) if (Mod(i, V(4, 4, 4, 3)) < 2) put(i, y + (h - 1) / 2, 0, dk); return; }
                for (int i = 0; i < n; i++) { double u = (i + 0.5) / p, t = 2 * (u - Floor(u)) - 1, sag = (h - 2) * (1 - t * t) * 0.72; int c = y + h - 2 - (int)Round(sag), th = Abs(t) < 0.5 ? V(3, 2, 2, 1) : V(2, 1, 1, 1); for (int j = 0; j < th; j++) if (c - j >= y) put(i, c - j, Sc < 2 ? (j == th / 2 && Sc == 0 ? 2 : 1) : 0, Hash(i / 2, j, seed) < 0.3 ? stone3 : green); if (Abs(t) > 1 - V(3, 2, 1, 1) / p) for (int j = 1; j < h; j++) put(i, y + j, Sc < 2 ? 1 : 0, j > h - V(5, 3, 2, 1) ? tie : up); if (h >= 8 && Abs(t) < 3 / p) for (int j = 0; j < 3; j++) put(i, y + h - 2 - j, 1, tie); }
                return;
            }
            if (f == 5)
            {
                double p = Max(4, h * 1.9); int m = Max(1, (int)Round(n / p)); p = n / (double)m; double mid = h / 2.0, amp = h * 0.3; if (h < 4) { for (int i = 0; i < n; i++) if ((i / 2 & 1) == 0) put(i, y + (i / 2 % 4 == 0 ? h - 1 : 0), 0, dk); return; }
                for (int i = 0; i < n; i++) for (int j = 0; j < h; j++) { double u = (i + 0.5 - n / 2.0) / p * 2, k = Floor(u), t = u - k; bool odd = Mod((int)k, 2) == 1; double cx = (t - 0.5) * p / 2, cy = j + 0.5 - (odd ? h * 0.44 : h * 0.56), r = Sqrt(cx * cx + cy * cy), wave = mid + amp * Sin(u * PI + PI) * 1.3; if (r < h * 0.13) put(i, y + j, Sc < 2 ? 1 : 0, l.Paint == 1 ? shade : gold); else if (Abs(r - h * 0.3) < Vd(0.8, 0.55, 0.5, 0.5) && !(cx > 0 && Abs(cy) < 1)) put(i, y + j, Sc < 2 ? 1 : 0, up); else if (Abs(j + 0.5 - wave) < Vd(0.9, 0.6, 0.5, 0.5)) put(i, y + j, Sc < 2 ? 1 : 0, up); }
                return;
            }
            { string[] key = h >= 7 ? new[] { "#######.", "#.....#.", "#.###.#.", "#.#.#.#.", "#.#...#.", "#.#####.", "#.......", "########" } : h >= 5 ? new[] { "#####.", "#...#.", "#.###.", "#.....", "######" } : new[] { "###.", "#.#.", "#.##" }; int kh = Min(h, key.Length), o = Max(0, (h - kh) / 2), w = key[0].Length; for (int i = 0; i < n; i++) for (int j = 0; j < kh; j++) if (key[key.Length - 1 - j][Mod(n - 1 - i, w)] == '#') put(i, y + o + j, Sc < 2 ? 1 : 0, l.Paint == 1 && Sc > 1 ? dk : up); }
        }

        // ---- round buildings ----
        /// <summary>Where a place stands on a circle: counted from the back, the front (-z) lies in the middle, 0..1.</summary>
        static double Turn(double x, double z) => (Atan2(x, -z) + PI) / (2 * PI);
        void Ringed(double cx, double cz, double R, int y, List<Row> rows, int t)
        {
            int most = 0; foreach (var r in rows) most = Max(most, Max(r.P, r.Q)); double o = R + most;
            for (int x = (int)Floor(cx - o); x < cx + o; x++) for (int z = (int)Floor(cz - o); z < cz + o; z++)
                {
                    double u = x + 0.5 - cx, v = z + 0.5 - cz, d = Sqrt(u * u + v * v); if (d >= o || d < R - t || only != null && !only(x, z)) continue; double an = Turn(u, v) * 2 * PI * R; for (int i = 0; i < rows.Count; i++) { var r = rows[i]; int p = r.P; bool gap = false; if (r.T > 0) { double k = Max(1, Round(2 * PI * R / (r.T + r.G))), w = an / (2 * PI * R) * k; gap = Abs(w - Round(w)) >= 0.5 * r.T / (r.T + r.G); if (gap) p = r.Q; } if (d < R + p) g.Set(x, y + i, z, gap && r.C2 != 0 ? r.C2 : r.C); }
                }
        }
        void EntabRound(double cx, double cz, double R, int y, int e, int t, int order, int frieze, string text = null)
        {
            var h = Split(e, frieze); var rows = Beam(h[0], order); byte fr = l.Paint == 2 && frieze != 2 ? blue : stone; for (int i = 0; i < h[1]; i++) rows.Add(new Row(0, fr)); rows.AddRange(Cornice(h[2], order)); Ringed(cx, cz, R, y, rows, t); Around(cx, cz, R, y + h[0], h[1], frieze, text);
        }
        void Around(double cx, double cz, double R, int y, int h, int frieze, string text = null)
        {
            int n = Even((int)Round(2 * PI * R)); var at = new List<int[]>[3, n]; double o = R + 2;
            for (int x = (int)Floor(cx - o); x < cx + o; x++) for (int z = (int)Floor(cz - o); z < cz + o; z++) { double u = x + 0.5 - cx, v = z + 0.5 - cz, d = Sqrt(u * u + v * v); int k = (int)Floor(d - R) + 1; if (k < 0 || k > 2) continue; int s = Clamp((int)(Turn(u, v) * n), 0, n - 1); (at[k, s] = at[k, s] ?? new List<int[]>()).Add(new[] { x, z }); }
            Ornament(n, y, h, frieze, text ?? Words, -0.4, (s, j, q, c) => { if (s < 0 || s >= n) return; for (int k = Min(q, 1); k <= q; k++) if (at[k, s] != null) foreach (var p in at[k, s]) g.Set(p[0], j, p[1], c); });
        }
        /// <summary>A wall round a circle, holes: false where it is open.</summary>
        void Drum(double cx, double cz, double R, int y0, int y1, int t, int k, int lining, Func<double, int, bool> solid = null)
        {
            int n = (int)Round(2 * PI * R), high = y1 - y0; byte core = Core(k);
            for (int x = (int)Floor(cx - R); x < cx + R; x++) for (int z = (int)Floor(cz - R); z < cz + R; z++)
                {
                    double u = x + 0.5 - cx, v = z + 0.5 - cz, d = Sqrt(u * u + v * v); if (d >= R || d < R - t || only != null && !only(x, z)) continue; double an = Turn(u, v); int s = Clamp((int)(an * n), 0, n - 1); bool outer = d >= R - 1, inside = d < R - t + 1;
                    for (int y = 0; y < high; y++) { if (solid != null && !solid(an, y0 + y)) continue; byte c = core; int e = 0; if (outer) c = Skin(k, s, y, n, high, out e); else if (inside && lining > 0) c = Lining(lining, s, y, (int)(2 * PI * (R - t)), high, core); if (e > 0) continue; g.Set(x, y0 + y, z, c); }
                }
        }
        /// <summary>A round slab with steps: r0 the radius on top.</summary>
        void Round0(double cx, double cz, double R, int y0, int y1, Func<int, int, byte> top, byte body)
        {
            for (int x = (int)Floor(cx - R); x < cx + R; x++) for (int z = (int)Floor(cz - R); z < cz + R; z++) { double d = Sq(x + 0.5 - cx) + Sq(z + 0.5 - cz); if (d >= R * R || only != null && !only(x, z)) continue; if (y1 - y0 > 1) g.Box(x, y0, z, x + 1, y1 - 1, z + 1, body); g.Set(x, y1 - 1, z, top(x, z)); }
        }

        // ---- roofs ----
        static readonly int[] Num = { 0, 1, 1, 2, 1 }, Den = { 1, 3, 2, 3, 1 };
        int Rise(int e, int slope = 0) { if (slope == 0) slope = l.Slope; return e * Num[slope] / Den[slope]; }
        int Slab0 => l.Cover == 5 ? V(9, 5, 2, 1) : V(4, 2, 1, 1);
        /// <summary>The covering at a place: u along the eaves from the middle, e up the slope; up: how much it stands out.</summary>
        byte Tile(int u, int e, out int up)
        {
            up = 0; int c = l.Cover;
            if (c <= 2)
            {
                int p = V(8, 4, 4, 2), m = Mod(u, p), k = Min(m, p - 1 - m), row = V(9, 5, 3, 3); if (Sc == 0) up = k == 0 ? 2 : k == 1 ? 1 : 0; else if (Sc < 3) up = k == 0 ? 1 : 0; bool rib = Sc == 0 ? k < 2 : Sc < 3 ? k == 0 : m == 0; double t = Hash((int)Floor((double)u / p) * 2 + (rib ? 1 : 0), e / row, seed + 8); if (Sc < 2 && e % row == 0) return rib ? roof : roof2;
                return Sc == 3 ? (rib ? roof3 : t < 0.3 ? roof2 : roof) : t < 0.16 ? roof2 : t > 0.82 || rib && t > 0.5 ? roof3 : roof;
            }
            if (c == 3) { int p = V(14, 8, 5, 4), m = Mod(u, p); double t = Rough(u / Vd(16, 8, 5, 3) + 50, e / Vd(26, 13, 8, 4) + 50, seed + 8); if (m == 0 && Sc < 3) { up = Sc < 2 ? 1 : 0; return roof3; } if (Sc < 2 && e % V(24, 13, 8, 4) == 0) return roof2; return t < 0.4 ? roof2 : t > 0.62 ? roof3 : roof; }
            if (c == 4) { int row = V(6, 3, 2, 1), w = V(6, 3, 2, 1), r = e / row, q = Mod(u + (r & 1) * w / 2, 1 << 16); double t = Hash(q / w, r, seed + 8); if (Sc == 0) { up = e % row < 3 ? 1 : 0; if (q % w == 0) return roof2; } return t < 0.3 ? roof2 : t > 0.75 ? roof3 : roof; }
            { double t = Hash(u, e / V(7, 4, 2, 2) + (u * 5 & 7), seed + 8), w = Noise(u / Vd(9, 5, 3, 2) + 30, e / Vd(12, 6, 4, 3) + 30, seed); up = Sc < 2 ? (int)(w * 2.2) : 0; return t < 0.34 ? roof2 : t > 0.74 ? roof3 : roof; }
        }
        void Cover(int x, int z, int bottom, int h, int e, int u, bool top)
        {
            byte c = Tile(u, e, out int up); int th = Slab0, y0 = Min(h - th + 1, bottom); if (top) { up = V(2, 1, 1, 0) + (l.Cover < 3 ? 1 : 0) * V(1, 0, 0, 0); c = ridge; } g.Box(x, y0, z, x + 1, h, z + 1, Sc == 0 ? wood[2] : roof2); if (th > 2) g.Box(x, h - 1, z, x + 1, h, z + 1, roof2); g.Box(x, h, z, x + 1, h + 1 + up, z + 1, c);
        }
        /// <summary>A roof over the rectangle of its own edges, y the height of the covering at the eaves; mask: the sides the water runs to. Returns the height of the ridge.</summary>
        int Roof(Rect r, int y, int mask, int slope = 0, Func<int, int, bool> where = null)
        {
            if (slope == 0) slope = l.Slope; int peak = y, w = V(3, 1, 1, 0);
            for (int x = r.X0; x < r.X1; x++) for (int z = r.Z0; z < r.Z1; z++)
                {
                    if (where != null && !where(x, z)) continue; int e = int.MaxValue, second = int.MaxValue, side = 0; for (int s = 0; s < 4; s++) if ((mask >> s & 1) != 0) { int q = r.Up(s, x, z); if (q < e) { second = e; e = q; side = s; } else if (q < second) second = q; }
                    int h = y + Rise(e, slope), u = (side & 1) == 0 ? x - r.Mx : z - r.Mz; bool top = second != int.MaxValue && second - e <= w && e > V(6, 3, 1, 1); Cover(x, z, y + Rise(Max(0, e - 1), slope), h, e, u, top); peak = Max(peak, h);
                }
            return peak;
        }
        /// <summary>The height of the covering of such a roof.</summary>
        int Over(Rect r, int y, int mask, int x, int z, int slope = 0) { int e = int.MaxValue; for (int s = 0; s < 4; s++) if ((mask >> s & 1) != 0) e = Min(e, r.Up(s, x, z)); return y + Rise(e, slope); }
        /// <summary>A roof that falls inwards to a hole.</summary>
        void RoofIn(Rect r, Rect hole, int y, int slope = 0, Func<int, int, bool> where = null)
        {
            for (int x = r.X0; x < r.X1; x++) for (int z = r.Z0; z < r.Z1; z++) { if (hole.Has(x, z) || where != null && !where(x, z)) continue; int e = -1, second = -99, side = 0; for (int s = 0; s < 4; s++) { int q = -1 - hole.Up(s, x, z); if (q > e) { second = e; e = q; side = s; } else if (q > second) second = q; } if (e < 0) continue; int u = (side & 1) == 0 ? x - r.Mx : z - r.Mz; Cover(x, z, y + Rise(Max(0, e - 1), slope), y + Rise(e, slope), e, u, e - second <= V(1, 0, 0, 0) && e > V(6, 3, 1, 1)); }
        }
        /// <summary>Upright tiles which close the ends of the ribs along the eaves.</summary>
        void Antefixes(Rect r, int side, int y)
        {
            if (l.Cover > 2 || Sc > 2) return; var q = r.On(g, side); int len = r.Long(side), p = V(8, 4, 4, 2), top = y + 1; byte c = l.Cover == 1 ? clay : stone2, d = l.Cover == 1 ? clay2 : stone3;
            for (int x = 0; x < len; x++) { int u = (side == 0 || side == 3 ? x : len - 1 - x) - len / 2, m = Mod(u, p), k = Min(m, p - 1 - m); if (Sc == 0) { if (k > 1 || x < 4 || x >= len - 4) continue; q.Box(x, y, 0, x + 1, top + (k == 0 ? 5 : 4), 2, k == 0 ? c : d); if (k == 0) q.Set(x, y + 2, 0, d); } else if (k == 0 && x > 1 && x < len - 2) q.Box(x, y, 0, x + 1, top + V(0, 2, 1, 0), 1, c); }
        }
        // figures for gables and banners, drawn in a square from -100 to 100, see the class Figure
        static readonly string[] Emblems = {
            "R 18 a S -9,70 -16,86 -4,100 6,88 4,70 @ 0 6 100 10 R 18 S -9,66 -20,74 -14,88 -2,82 2,68 @ 0 6 100 0 b R 18 L 2 2 -4,70 -6,92 @ 0 6 100 10 c P -16,-58 16,-58 22,-78 -22,-78 M L 6 5 4,-68 24,-86 44,-84 56,-100 N O 0 86 9 9",
            "M a L 9 7 12,8 32,22 48,46 60,72 76,78 82,66 L 7 5 70,72 98,46 L 8 5 62,64 98,18 L 8 5 54,52 92,-10 L 8 5 44,38 80,-30 L 8 5 34,24 60,-42 L 8 5 22,14 38,-42 S 0,34 16,26 20,6 14,-20 0,-40 -14,-20 L 8 6 0,-36 0,-96 L 8 5 4,-36 20,-88 L 8 5 6,-38 38,-72 L 9 6 10,-22 30,-46 N a L 11 9 0,24 -4,46 -2,62 O -2 74 15 13 S -10,84 -28,82 -40,66 -26,70 -12,62 P 6,86 22,88 13,78 24,74 12,68 M c L 4 2 30,-46 50,-48 L 4 2 30,-46 46,-62 L 4 2 30,-46 28,-66 b O 0 -40 12 4 L 2 2 10,14 0,6 L 2 2 10,-2 0,-10 L 2 2 8,-16 0,-24 N b O -9 77 3 3 c L 3 2 -26,68 -34,58",
            "c M L 5 4 40,88 80,-88 L 5 4 60,88 28,-96 N a O 0 0 74 74 b O 0 0 60 60 a O 0 0 54 54 c R 8 P -8,22 0,52 8,22 @ 0 0 100 0 O 0 0 20 20 b O 0 0 9 9",
            "a R 8 P -13,48 0,99 13,48 @ 0 0 100 22.5 R 8 S -10,46 -14,62 -2,76 4,92 8,76 2,66 10,46 @ 0 0 100 0 O 0 0 52 52 b L 3 3 -46,0 -44,20 -26,42 0,48 26,42 44,20 46,0 44,-20 26,-42 0,-48 -26,-42 -44,-20 -46,0 O -17 12 5 6 O 17 12 5 6 L 3 3 -20,-18 0,-26 20,-18 L 3 3 0,10 -4,-6 4,-6 L 3 2 -26,24 -10,24 L 3 2 26,24 10,24",
            "a L 6 5 32,-30 60,-40 78,-20 64,-2 72,12 S 70,8 84,14 90,28 80,40 72,30 62,24 S 2,26 14,54 12,78 26,98 30,78 42,90 46,70 60,78 60,58 72,58 68,40 76,32 60,20 40,8 20,4 L 16 14 -8,34 10,6 24,-26 S -14,40 10,36 28,18 38,-6 46,-28 34,-48 10,-46 2,-26 -10,-6 -24,12 -30,30 L 9 6 -12,28 -36,20 -50,30 L 9 6 -6,6 -32,-10 -50,-2 L 17 10 22,-30 -6,-40 -22,-50 L 9 7 -20,-50 -14,-64 -18,-74 L 6 6 -18,-76 -38,-78 L 17 11 28,-34 38,-56 L 9 7 38,-58 26,-74 28,-88 L 6 6 26,-90 4,-92 L 13 11 -14,34 -20,58 O -26 70 17 15 P -20,80 -2,100 -4,76 b O -30 73 4 4 L 2 2 14,30 26,58 28,82 L 2 2 22,22 40,50 44,74 L 2 2 32,18 52,38 60,62",
            "M a S 0,42 20,42 32,24 26,2 20,-30 22,-52 12,-68 0,-70 -12,-68 -22,-52 -20,-30 -26,2 -32,24 -20,42 S 28,28 48,32 66,24 56,12 34,10 c L 11 3 18,40 46,44 70,60 76,82 66,98 b O 18 10 5 5 O 9 -56 4 5 L 2 2 14,-62 0,-66 L 2 2 32,22 52,22 L 2 2 8,40 6,28",
            "M a L 4 5 0,-12 0,40 L 4 5 3,-12 16,40 L 4 5 6,-12 34,36 L 4 5 9,-12 52,26 O 0 66 9 28 S 14,38 14,66 26,94 34,70 28,42 S 32,34 38,62 56,84 60,58 48,34 S 50,24 62,48 82,64 82,40 66,22 L 5 5 0,-24 0,-90 L 5 5 3,-24 16,-88 L 5 5 6,-24 32,-84 L 5 5 9,-24 48,-76 N c P -20,-10 20,-10 20,-26 -20,-26" };
        /// <summary>A figure n x n on a wall, its lower corner at x, y; o: how far it stands out.</summary>
        void Emblem(Pen q, int x, int y, int n, int which, int o, byte body, byte mark, byte second, bool flip = false)
        {
            if (n < 12) { Small(q, x, y, n, which, o, body, second); return; } var im = new Figure(Emblems[which]).Raster(n, flip); for (int r = 0; r < n; r++) for (int i = 0; i < n; i++) { char k = im[r, i]; if (k == 0) continue; byte c = k == 'a' ? body : k == 'c' ? second : mark; int d = k == 'b' && o > 1 ? o - 1 : o; if (d > 0) q.Box(x + n - 1 - i, y + n - 1 - r, -d, x + n - i, y + n - r, 0, c); else q.Set(x + n - 1 - i, y + n - 1 - r, 0, c); }
        }
        void Small(Pen q, int x, int y, int n, int which, int o, byte body, byte second)
        {
            string[] m = n >= 9 ? (which == 1 || which == 4 ? new[] { "#...#...#", "##.###.##", "#########", ".#######.", "...###...", "..#.#.#.." } : which == 5 ? new[] { "##.....##", ".##...##.", "..#####..", "..#.#.#..", "...###...", "...###..." } : null) : n >= 5 ? (which == 1 || which == 4 ? new[] { "#...#", "#####", ".###.", "#.#.#" } : which == 5 ? new[] { "#...#", "#####", ".#.#.", ".###." } : null) : null;
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { byte c = 0; if (m != null) { int u = i - (n - m[0].Length) / 2, v = j - (n - m.Length) / 2; if (u >= 0 && v >= 0 && u < m[0].Length && v < m.Length && m[m.Length - 1 - v][u] == '#') c = body; } else { double d = Sqrt(Sq(i + 0.5 - n / 2.0) + Sq(j + 0.5 - n / 2.0)), r = n / 2.0; if (d <= r) c = d > r - 1.3 ? body : which == 0 ? (byte)0 : d < 1 ? body : second; } if (c != 0) q.Box(x + i, y + j, -o, x + i + 1, y + j + 1, 0, c); }
        }
        /// <summary>The gable of a roof over r (edges of the wall) on that side: raking cornice, field and figure. y: the covering at the eaves, over: the eaves beyond the wall.</summary>
        void Pediment(Rect r, int side, int y, int over, int hc, int t, int figure, int order, int slope = 0, int skin = 0)
        {
            var q = r.On(g, side); int len = r.Long(side), th = Slab0, rec = V(2, 1, 0, 0), edge = V(3, 2, 1, 1); if (slope == 0) slope = l.Slope; var rows = Cornice(hc, order); byte field = skin > 0 ? (byte)0 : l.Paint == 2 ? blue : stone; if (hc == 0) edge = 0;
            for (int x = -over; x < len + over; x++)
            {
                int e = Min(x + over, len + over - 1 - x), h = y + Rise(e, slope), low = y + Rise(Max(0, e - 1), slope), at = h - th;
                if (edge > 0) q.Box(x, Min(low, h - th + 1), -over, x + 1, h + 1 + V(1, 1, 0, 0), -over + edge, l.Paint == 3 ? gold : stone2);
                for (int k = rows.Count - 2; k >= 0; k--, at--) { if (at < y - over) break; var w = rows[k]; int p = w.T == 0 || Tooth(x, len, w) ? w.P : w.Q; if (x < -p || x >= len + p || at < y && k < rows.Count - 2) continue; q.Box(x, Max(y - (at < y ? 0 : 0), at), -p, x + 1, Max(at + 1, y), t, p == w.Q && w.C2 != 0 ? w.C2 : w.C); }
                if (x < 0 || x >= len || at < y) continue; if (skin == 0) q.Box(x, y - 1, rec, x + 1, at + 1, t, field); else { byte old = 0; int from = y - 1; for (int j = y - 1; j <= at + 1; j++) { byte c = j <= at ? Skin(skin == 8 ? 7 : skin, x, j, len, 9999, out _) : (byte)0; if (j > y - 1 && c != old) { q.Box(x, from, 0, x + 1, j, t, old); from = j; } old = c; } }
            }
            int high = Rise(len / 2 + over, slope) - th - rows.Count; if (figure < 2 || high < 4) return; double k0 = Num[slope] / (double)Den[slope]; int n = (int)(high * len * k0 * 2 / (high + len * k0) * 0.62); if (figure == 2 || figure == 4 || figure == 5) n = (int)(n * 1.06); n = Min(n, high - 1); if (n < 3) return; if (((n ^ len) & 1) != 0) n--; int o = V(2, 1, 1, 1) + (Sc < 2 ? 0 : 0); byte body = l.Paint == 1 ? stone2 : gold, mark = l.Paint == 1 ? shade : red, second = l.Paint == 1 ? stone3 : line; var f = q.At(0, 0, rec);
            int y1 = y + Max(0, (high - n) / V(6, 6, 8, 8)); if (figure == 6 && n > 8) { int gap = Max(2, n / 5); foreach (int s in new[] { 0, 1 }) Emblem(f, s == 0 ? len / 2 + gap / 2 : len / 2 - gap / 2 - n, y1, n, 4, o, body, mark, second, s == 1); f.Box(len / 2 - 1, y1, -o, len / 2 + 1, y1 + n * 2 / 3, 0, second); f.Box(len / 2 - 2, y1 + n * 2 / 3, -o, len / 2 + 2, y1 + n * 2 / 3 + 2, 0, body); } else Emblem(f, (len - n) / 2, y1, n, figure - 2, o, body, mark, second);
            // scrolls which grow smaller towards the corners
            if (Sc > 1) return; double from0 = n / 2.0 + V(3, 2, 0, 0); if (figure == 6) from0 = n * 1.2 + V(3, 2, 0, 0); bool turned = false;
            while (true) { double free = (len / 2.0 - from0) * k0 + (over * k0 - th - rows.Count + 1), R = 0.44 * free / (1 + 0.88 * k0); if (R < Vd(3, 1.9, 0, 0)) break; double c0 = from0 + R, c1 = y + R + V(1, 0, 0, 0), w = Vd(1.3, 0.8, 0, 0); foreach (int s in new[] { -1, 1 }) for (int i = (int)(len / 2.0 + s * c0 - R) - 1; i <= len / 2.0 + s * c0 + R + 1; i++) for (int j = y; j < c1 + R + 1; j++) { double u = (i + 0.5 - len / 2.0) * s - c0, v = j + 0.5 - c1, d = Sqrt(u * u + v * v), an = (Atan2(turned ? -v : v, u) / (2 * PI) + 1) % 1; bool ring = d <= R && d > R - w || d <= R * 0.62 && d > R * 0.62 - w * 0.9 && an > 0.15 || d < R * 0.26; if (ring) f.Box(i, j, -V(1, 1, 0, 0), i + 1, j + 1, 0, d < R * 0.26 ? second : body); } from0 += 2 * R + V(1, 1, 0, 0); turned = !turned; }
        }
        /// <summary>A pointed roof on a circle. Returns its top.</summary>
        int Cone(double cx, double cz, int y, double R, double steep)
        {
            int peak = y; double n0 = Max(4, Round(2 * PI * R / V(8, 5, 4, 3)));
            for (int x = (int)Floor(cx - R); x < cx + R; x++) for (int z = (int)Floor(cz - R); z < cz + R; z++)
                {
                    double u = x + 0.5 - cx, v = z + 0.5 - cz, d = Sqrt(u * u + v * v); if (d >= R || only != null && !only(x, z)) continue; int e = (int)(R - d), h = y + (int)((R - d) * steep), low = y + (int)(Max(0, R - d - 1.42) * steep), up = 0; double n = n0; while (2 * PI * d / n < V(6, 4, 3, 2) && n > 7) n /= 2; double k = Turn(u, v) * n, off = Abs(k - Round(k)) * 2 * PI * d / n; byte c;
                    if (l.Cover <= 2) { bool rib = off < Vd(2, 1.1, 0.9, 0.7); up = rib ? V(off < 1 ? 2 : 1, 1, 1, 0) : 0; double t = Hash((int)Round(k), e / V(9, 5, 3, 3), seed); c = Sc < 2 && e % V(9, 5, 3, 3) == 0 ? roof2 : rib ? roof3 : t < 0.25 ? roof2 : roof; } else c = Tile((int)(Turn(u, v) * 2 * PI * R), e, out up);
                    g.Box(x, Min(h - Slab0 + 1, low), z, x + 1, h, z + 1, Sc == 0 ? wood[2] : roof2); g.Box(x, h, z, x + 1, h + 1 + up, z + 1, c); peak = Max(peak, h);
                }
            return peak;
        }
        /// <summary>A dome: R outside, t thick, y where it springs, eye the radius of the hole in its top; steps: rings round its foot from the height rim above the spring; coffers inside.</summary>
        void Dome(double cx, double cz, int y, double R, int t, double eye, int steps, bool coffers, double flat = 1, int rim = 0)
        {
            double Ri = R - t, Ro = steps > 0 ? Ri + Max(V(7, 4, 2, 1), t * 0.45) : R; int dep = V(3, 1, 0, 0), sh = V(6, 3, 2, 1), sw = V(8, 4, 2, 1);
            for (int x = (int)Floor(cx - R); x < cx + R; x++) for (int z = (int)Floor(cz - R); z < cz + R; z++)
                {
                    double u = x + 0.5 - cx, v = z + 0.5 - cz, d = Sqrt(u * u + v * v); if (d >= R || d < eye || only != null && !only(x, z)) continue; double top = Sqrt(Max(0, Ro * Ro - d * d)) * flat; bool step = false; if (steps > 0) { int i = Clamp((int)((R - d) / sw), 0, steps); if (top <= rim + i * sh) { top = rim + i * sh; step = true; } }
                    double inn = d < Ri ? Sqrt(Ri * Ri - d * d) * flat : -1; int h1 = Max(1, (int)Round(top)), h0 = inn < 0 ? 0 : Max(0, (int)Round(inn)); if (h0 >= h1) h0 = h1 - 1;
                    if (step && Sc == 3) step = R - d < 2; int e = (int)(R - d + top * 0.8), arc = (int)(Turn(u, v) * 2 * PI * R); byte c = step ? stone2 : Tile(l.Cover < 3 ? (int)(arc * Max(0.25, Pow(2, Floor(Log2(Max(0.1, d / R)))))) : arc, e, out _); int up = 0; if (!step && l.Cover < 3) { double n0 = Round(2 * PI * R / V(8, 5, 4, 3)), n = n0; while (2 * PI * d / n < V(6, 4, 3, 2) && n > 7) n /= 2; double k = Turn(u, v) * n, off = Abs(k - Round(k)) * 2 * PI * d / n; bool rib = off < Vd(2, 1.1, 0.9, 0.7); up = rib ? V(1, 1, 0, 0) : 0; c = rib ? roof3 : Hash((int)Round(k), e / V(9, 5, 3, 3), seed) < 0.3 ? roof2 : roof; } if (eye > 0 && d < eye + V(6, 3, 2, 1)) { c = bronze2; up = V(2, 1, 0, 0); }
                    if (rim == 0) g.Box(x, y + h0, z, x + 1, y + h1 - 1, z + 1, coffers ? stone : stone3); else if (inn >= 0 || d < Ri + dep + V(4, 3, 2, 1)) { int j = h0; while (j < h1 - 1 && Sqrt(d * d + Sq((j + 0.5) / flat)) < Ri + dep + V(4, 3, 2, 1)) j++; g.Box(x, y + h0, z, x + 1, y + Max(j, h0 + 1), z + 1, stone); } g.Box(x, y + h1 - 1, z, x + 1, y + h1 + up, z + 1, c); if (step) g.Box(x, y + Max(h0, h1 - sh - V(3, 2, 1, 1)), z, x + 1, y + h1 - 1, z + 1, stone); else if (rim > 0) g.Box(x, y + Max(h0, h1 - V(5, 3, 2, 1)), z, x + 1, y + h1 - 1, z + 1, stone3);
                    if (inn >= 0 || rim > 0 && d < Ri + dep) { if (inn >= 0) g.Set(x, y + h0, z, stone2); if (coffers && dep > 0) for (int j = h0; j < h1 - 2; j++) { double q = Sqrt(d * d + Sq((j + 0.5) / flat)); if (q >= Ri + dep) break; double el = Atan2((j + 0.5) / flat, d) / (PI / 2); if (el < 0.05 || el > 0.8) continue; int rows = 5; double rr = Pow((el - 0.05) / 0.75, 0.9) * rows, fr = rr - Floor(rr), col = Turn(u, v) * 28; fr = Abs(fr - 0.5); double az = Abs(col - Floor(col) - 0.5); double m = q < Ri + dep / 2.0 ? 0.4 : 0.28; if (fr < m && az < m) g.Set(x, y + j, z, 0); else if (q >= Ri + dep - 1) g.Set(x, y + j, z, blue); } }
                }
        }

        // ---- arches, windows, doors ----
        /// <summary>An opening with a round head from z0 to z1. ys: where the arch springs. ring: how wide the arch stones are, o: how far they stand out. style: 0 none, 1 cut stones, 2 mouldings, 3 bricks.</summary>
        void Arch(Pen q, int x0, int w, int y0, int ys, int z0, int z1, int ring, int o, int style, bool key = true, bool imp = true)
        {
            double hw = w / 2.0, c = x0 + hw, R = hw + ring; int n = Max(5, (int)Round(PI * (hw + ring / 2.0) / V(style == 3 ? 3 : 8, style == 3 ? 2 : 5, 3, 2)) | 1);
            for (int s = x0 - ring; s < x0 + w + ring; s++)
            {
                double u = s + 0.5 - c; bool within = s >= x0 && s < x0 + w; int cut = z0 == 0 ? -1 : z0; if (within && ys > y0) q.Box(s, y0, cut, s + 1, ys, z1, 0);
                for (int y = ys; y < ys + R + 1; y++)
                {
                    double v = y + 0.5 - ys, d = Sqrt(u * u + v * v); if (d < hw) { q.Box(s, y, cut, s + 1, y + 1, z1, 0); continue; } if (d >= R || style == 0) continue; double k = Atan2(v, u) / PI * n; int i = (int)Floor(k); byte b;
                    if (style == 3) b = (i & 1) == 0 ? brick : Sc == 0 ? brick3 : brick2; else if (style == 2) { double e = d - hw; b = e > ring - Vd(1.5, 1, 1, 1) ? stone2 : ring >= 4 && e > ring / 2.0 - 0.5 && e < ring / 2.0 + 0.5 ? stone3 : stone; } else { bool joint = Sc < 2 && Min(k - i, i + 1 - k) * PI * d / n < 0.5; b = joint ? stone3 : (i & 1) == 0 ? stone2 : stone; }
                    int p = style == 2 && d - hw > ring - Vd(1.5, 1, 1, 1) ? o + V(1, 0, 0, 0) : o; q.Box(s, y, -p, s + 1, y + 1, Max(1, Min(z1, V(6, 3, 2, 1))), b);
                }
            }
            if (style == 0) return; if (key && Sc < 3) { int kw = V(6, 4, 2, 0) + (w & 1), y1 = ys + (int)Ceiling(hw), t = ring + V(3, 1, 1, 0); for (int j = 0; j < t; j++) { int e = kw / 2 + (Sc == 0 ? j * 2 / Max(1, t) : 0); q.Box((int)Floor(c) - e, y1 - V(1, 0, 0, 0) + j, -o - V(2, 1, 1, 0), (int)Floor(c) + e + (w & 1), y1 - V(1, 0, 0, 0) + j + 1, 1, stone2); } }
            if (imp && ys - y0 > V(12, 6, 3, 2)) { int hi = V(4, 2, 1, 1); foreach (int s in new[] { x0 - ring, x0 + w }) { q.Box(s, y0, -o, s + ring, ys - hi, 1, style == 3 ? brick : stone); if (Sc == 3) continue; q.Box(s - 1, ys - hi, -o - V(1, 1, 0, 0), s + ring + 1, ys, 1, stone2); if (Sc == 0) q.Box(s - 2, ys - 2, -o - 2, s + ring + 2, ys, 1, stone2); } }
        }
        /// <summary>A window; type as in the menu. rim: a stone frame round it.</summary>
        void Window(Pen q, int x0, int w, int y0, int h, int t, int type, int rim = 1)
        {
            if (type < 2 || w < 1 || h < 1) return; if (type == 5) { int w2 = Max(1, Min(w, V(4, 2, 1, 1))); x0 += (w - w2) / 2; w = w2; h = Min(h, w * V(7, 7, 6, 4)); rim = 0; } bool round = type == 2 || type == 4; double hw = w / 2.0, c = x0 + hw; int ys = round ? y0 + h - (int)Ceiling(hw) : y0 + h, at = Min(t - 1, V(3, 2, 1, 0)), e = V(3, 2, 1, 0), o = V(1, 1, 0, 0), fr = V(1, 1, 0, 0);
            bool In(int s, int y) => s >= x0 && s < x0 + w && y >= y0 && (y < ys || round && Sq(s + 0.5 - c) + Sq(y + 0.5 - ys) < hw * hw);
            if (rim == 1 && e > 0) for (int s = x0 - e; s < x0 + w + e; s++) for (int y = y0 - (type == 6 ? 0 : 0); y < y0 + h + e; y++) { if (In(s, y)) continue; double u = s + 0.5 - c, v = y + 0.5 - ys, d = Sqrt(u * u + v * v); if (round ? y < ys || d < hw + e : true) q.Box(s, y, -o, s + 1, y + 1, 1, round && y >= ys && Sc == 0 && (int)Floor(Atan2(v, u) / PI * 9) % 2 == 0 ? stone : stone2); }
            int px = Max(2, (int)Round(w / Vd(5, 3.4, 2.5, 9))), py = Max(1, (int)Round(h / Vd(6, 4.4, 3.5, 9)));
            for (int s = x0; s < x0 + w; s++) for (int y = y0; y < y0 + h; y++)
                {
                    if (!In(s, y)) continue; q.Box(s, y, -o, s + 1, y + 1, t, 0); bool edge = fr > 0 && type != 5 && (!In(s - 1, y) || !In(s + 1, y) || !In(s, y - 1) || !In(s, y + 1)); byte b = glass; int d = at;
                    if (type == 5) { if (Sc < 2) b = 0; } else if (type == 4) { int k = V(6, 4, 2, 2), p = Mod(s - x0 + (w & 1) + y - y0, k), r = Mod(s - x0 - (y - y0) + 1024 * k - w + 1, k); bool bar = Sc < 2 ? p == 0 || r == 0 : Sc == 2 && ((s + y) & 1) == 0; if (edge || bar) { b = stone2; d = at - 1; } }
                    else if (edge) { b = lead; d = at - 1; }
                    else { bool bar = false; for (int i = 1; i < px && !bar; i++) { int k = (int)Round(Min(i, px - i) * w / (double)px); bar = i * 2 < px ? s - x0 == k : i * 2 > px ? x0 + w - 1 - s == k : (w & 1) == 1 ? s - x0 == w / 2 : s - x0 == w / 2 || s - x0 == w / 2 - 1 && Sc == 0; } for (int i = 1; i < py && !bar && Sc < 2; i++) bar = y - y0 == (int)Round(i * h / (double)py); if (Sc == 3) bar = false; if (bar) { b = lead; d = at - (Sc == 0 ? 1 : 0); } }
                    d = Max(0, d); if (b != 0) q.Box(s, y, d, s + 1, y + 1, d + 1, b);
                }
            if (type == 6) { int k = Max(1, w / 2), th = V(2, 1, 1, 1); foreach (int s in new[] { 0, 1 }) { int a0 = s == 0 ? x0 - k - V(1, 0, 0, 0) : x0 + w + V(1, 0, 0, 0); for (int i = 0; i < k; i++) for (int j = 0; j < h; j++) { bool f = i < V(1, 1, 0, 0) || i >= k - V(1, 1, 0, 0) || j < V(2, 1, 0, 0) || j >= h - V(2, 1, 0, 0) || Abs(j - h / 2) < V(1, 1, 0, 0); q.Box(a0 + i, y0 + j, -th, a0 + i + 1, y0 + j + 1, 0, f ? foot2 : foot); if (!f && Sc == 0) q.Set(a0 + i, y0 + j, -th, j % 3 == 0 ? foot2 : foot); } } }
            else if (Sc < 3 && type != 5) { q.Box(x0 - e - V(1, 0, 0, 0), y0 - V(3, 2, 1, 0), -V(3, 2, 1, 0), x0 + w + e + V(1, 0, 0, 0), y0, 1, stone2); if (Sc == 0) foreach (int s in new[] { x0 - 2, x0 + w - 2 }) q.Box(s, y0 - 6, -2, s + 4, y0 - 3, 1, stone); }
            if (rim == 1 && !round && type == 3 && Sc < 2) { q.Box(x0 - e - 1, y0 + h + e, -o - 1, x0 + w + e + 1, y0 + h + e + 1, 1, stone); q.Box(x0 - e - V(3, 1, 0, 0), y0 + h + e + 1, -o - V(3, 1, 0, 0), x0 + w + e + V(3, 1, 0, 0), y0 + h + e + V(3, 2, 0, 0), 1, stone2); }
            if (rim == 1 && round && Sc < 2 && type == 2) q.Box((int)Floor(c) - V(2, 1, 0, 0), y0 + h - V(1, 0, 0, 0), -o - 1, (int)Ceiling(c) + V(2, 1, 0, 0), y0 + h + e + V(2, 1, 0, 0), 1, stone2);
        }
        /// <summary>A door; type 1 bronze, 2 wood, 3 curtain, 4 open. head: 0 straight with a cornice, 1 round, 2 a plain wooden lintel.</summary>
        void Door(Pen q, int x0, int w, int y0, int h, int t, int type, int head = 0)
        {
            int e = V(w >= 24 ? 5 : 4, 2, 1, 0), o = V(2, 1, 1, 0), at = Min(t - 1, V(4, 2, 1, 0)), lt = V(2, 1, 1, 1); bool round = head == 1; double hw = w / 2.0, c = x0 + hw; int ys = round ? y0 + h - (int)Ceiling(hw) : y0 + h;
            bool In(int s, int y) => s >= x0 && s < x0 + w && y >= y0 && (y < ys || round && Sq(s + 0.5 - c) + Sq(y + 0.5 - ys) < hw * hw);
            if (e > 0 && head != 2) for (int s = x0 - e; s < x0 + w + e; s++) for (int y = y0; y < y0 + h + e; y++) { if (In(s, y)) continue; double u = s + 0.5 - c, v = y + 0.5 - ys, d = Sqrt(u * u + v * v); if (round && y >= ys && d >= hw + e) continue; double k = round && y >= ys ? d - hw : Max(Max(x0 - s, s - x0 - w + 1), y - y0 - h + 1); q.Box(s, y, -o + (k <= e / 2.0 && Sc == 0 ? 1 : 0), s + 1, y + 1, 1, k > e - 1 ? stone2 : stone); }
            if (head == 2 && Sc < 3) q.Box(x0 - e, y0 + h, -V(1, 0, 0, 0), x0 + w + e, y0 + h + V(4, 2, 1, 0), 1, wood[1]);
            for (int s = x0; s < x0 + w; s++) for (int y = y0; y < y0 + h; y++) if (In(s, y)) q.Box(s, y, -o, s + 1, y + 1, t, 0); if (y0 > 0) q.Box(x0, y0 - 1, -o, x0 + w, y0, t, stone2);
            if (head == 0 && Sc < 2) { int y = y0 + h + e; q.Box(x0 - e, y, -o, x0 + w + e, y + V(3, 1, 0, 0), 1, stone); q.Box(x0 - e - 1, y + V(3, 1, 0, 0), -o - 1, x0 + w + e + 1, y + V(4, 2, 0, 0), 1, stone3); q.Box(x0 - e - V(3, 1, 0, 0), y + V(4, 2, 0, 0), -o - V(4, 2, 0, 0), x0 + w + e + V(3, 1, 0, 0), y + V(6, 3, 0, 0), 1, stone2); if (Sc == 0) foreach (int s in new[] { x0 - e, x0 + w }) { q.Box(s, y - 5, -o - 3, s + e, y + 3, 1, stone2); q.Box(s, y - 8, -o - 1, s + e, y - 5, 1, stone2); } }
            if (round && w >= V(14, 8, 5, 4) && type < 4) { for (int s = x0; s < x0 + w; s++) for (int y = ys; y < y0 + h; y++) if (In(s, y)) { bool bar = y < ys + V(2, 1, 1, 1) || !In(s, y + 1) && Sc < 2 || Sc < 2 && Mod(s - x0, V(5, 3, 2, 2)) == V(2, 1, 1, 1); byte b = bar ? lead : glass; if (b != 0) q.Box(s, y, at, s + 1, y + 1, at + 1, b); } h = ys - y0; }
            else if (round && type < 4) { ys = y0 + h; }
            if (type == 4 || Sc == 3 && w < 2) { if (Sc == 3) for (int y = y0; y < y0 + h; y++) q.Set(x0, y, 0, black); if (Sc == 0 && w >= 20 && type == 4) { Leaf(q, x0, y0, w / 2, h, at, lt, l.Door == 1 ? 1 : 2, 1); Leaf(q, x0 + w, y0, w / 2, h, at, lt, 2, 2); } return; }
            bool two = w >= V(22, 11, 6, 3), ajar = Sc == 0 && a["door"] == 0 && type < 3; if (type == 3) { for (int s = 0; s < w; s++) { int k = Min(s, w - 1 - s); double open = Sc < 2 ? w * 0.16 : 0; for (int y = 0; y < h; y++) { double part = Sc < 2 ? Max(0, open * (1 - Pow(Abs(y - h * 0.38) / (h * 0.62), 2))) * 1.6 : 0; if (Abs(s + 0.5 - w / 2.0) < part) continue; if (!In(x0 + s, y0 + y)) continue; bool fold = Mod(s, V(4, 3, 2, 2)) < V(2, 1, 1, 1); q.Box(x0 + s, y0 + y, at + (fold && Sc < 2 ? 0 : 1), x0 + s + 1, y0 + y + 1, at + 2, y < V(3, 2, 1, 0) || Abs(y - h * 0.38) < V(2, 1, 0, 0) && Sc < 2 ? line : fold ? foot : foot2); } } return; }
            if (!two) { if (ajar && w >= 12) Leaf(q, x0 + w, y0, w, h, at, lt, type, 2); else Leaf(q, x0, y0, w, h, at, lt, type, 0, round ? (Func<int, int, bool>)In : null); return; }
            Leaf(q, x0, y0, w / 2, h, at, lt, type, 0, round ? (Func<int, int, bool>)In : null, true); if (ajar) Leaf(q, x0 + w, y0, w / 2, h, at, lt, type, 2); else Leaf(q, x0 + w / 2, y0, w - w / 2, h, at, lt, type, 0, round ? (Func<int, int, bool>)In : null);
        }
        /// <summary>One leaf; stand: 0 closed, 1 open at the jamb x0, 2 open at the jamb that ends at x0.</summary>
        void Leaf(Pen q, int x0, int y0, int w, int h, int at, int t, int type, int stand, Func<int, int, bool> In = null, bool handleRight = false)
        {
            for (int i = 0; i < w; i++) for (int j = 0; j < h; j++)
                {
                    if (In != null && !In(x0 + i, y0 + j)) continue; int k = Min(i, w - 1 - i), b = V(2, 1, 0, 0), dep = 0; byte c;
                    if (type == 1) { double[] f = { 0, 0.3, 0.42, 1 }; int m = 0; double y = j / (double)h; for (int n = 1; n < 4; n++) if (y >= f[n]) m = n; int lo = (int)Round(f[Min(m, 2)] * h), hi = (int)Round(f[Min(m, 2) + 1] * h), e = Min(k, Min(j - lo, hi - 1 - j)); c = e < b ? bronze2 : e == b && Sc < 2 ? bronze3 : bronze; if (Sc < 2 && e >= b) dep = Sc == 0 ? 1 : 0; if (Sc == 0 && k == 0 && (j - lo) % 5 == 1) c = gold; if (Sc == 0 && w >= 14 && e >= b + 2 && e < b + 3) { c = bronze2; dep = 0; } if (Sc > 1) c = (j == h / 3 || k == 0 && w > 2) ? bronze2 : bronze; }
                    else { int p = V(5, 3, 2, 1); c = (i % p == p - 1 && w > p && Sc < 3) ? wood[2] : wood[0]; if (Sc < 2 && (Abs(j - h / 6) < V(2, 1, 1, 1) || Abs(j - h * 5 / 6) < V(2, 1, 1, 1) || Abs(j - h / 2) < V(2, 1, 1, 1))) { c = wood[1]; if (Sc == 0 && i % 5 == 2 && Mod(j, 2) == 0) c = iron; } else if (Sc == 0) dep = 1; }
                    int hx = handleRight ? w - V(4, 2, 1, 1) : V(3, 1, 0, 0); if (Sc < 2 && Abs(j - h * 2 / 5) < V(2, 1, 1, 1) && i >= hx && i < hx + V(2, 1, 1, 1)) { c = gold; dep = Sc == 0 ? -1 : 0; }
                    if (stand == 0) q.Box(x0 + i, y0 + j, at + dep, x0 + i + 1, y0 + j + 1, at + t, c); else if (stand == 1) q.Box(x0, y0 + j, at + i, x0 + t - Max(0, dep), y0 + j + 1, at + i + 1, c); else q.Box(x0 - t + Max(0, dep), y0 + j, at + i, x0, y0 + j + 1, at + i + 1, c);
                }
        }

        // ---- statues and ornaments of the roof edge ----
        void Pedestal(Pen q, int x, int y, int z, int w, int h, byte body = 0)
        {
            if (body == 0) body = stone; int a0 = x - w / 2, b0 = z - w / 2, a1 = a0 + w, b1 = b0 + w, m = h >= 8 && w >= 6 ? 2 : h >= 3 && w > 2 ? 1 : 0; q.Box(a0, y, b0, a1, y + h, b1, body); if (m == 0) { q.Box(a0, y + h - 1, b0, a1, y + h, b1, stone2); return; }
            int e = w >= 6 ? 1 : 0; q.Box(a0 - e, y, b0 - e, a1 + e, y + m, b1 + e, stone2); q.Box(a0 - e, y + h - m, b0 - e, a1 + e, y + h, b1 + e, stone2); if (m == 2 && Sc == 0) { q.Box(a0 - 2, y + h - 1, b0 - 2, a1 + 2, y + h, b1 + 2, stone2); q.Box(a0 - 2, y, b0 - 2, a1 + 2, y + 1, b1 + 2, stone); }
        }
        /// <summary>A figure in a cloak h high whose middle stands at x, z (between two voxels) and looks to -z. look: 0 speaker in a toga, 1 general with a spear, 2 goddess with helmet, spear and shield, 3 winged Victory with a wreath, 4 woman with a jug, 5 god with a staff.</summary>
        void Statue(Pen q, int x, int y, int z, int h, int look, byte body = 0, byte dark = 0, byte trim = 0)
        {
            if (body == 0) body = stone2; if (dark == 0) dark = body == stone2 ? stone3 : body; if (trim == 0) trim = body == stone2 ? l.Paint > 1 ? gold : body : gold; if (h < 3) { q.Box(x, y, z, x + 1, y + Max(1, h), z + 1, body); return; }
            if (h < 7) { int w = h >= 5 ? 2 : 1; q.Box(x - w + (w == 1 ? 1 : 1), y, z - 0, x + 1, y + h - (w == 2 ? 2 : 1), z + 1, dark); q.Box(x - 1, y + h * 2 / 5, z, x + 1, y + h - (h >= 5 ? 1 : 1), z + 1, body); q.Set(x - (h & 1), y + h - 1, z, body); if (look == 3 && h >= 5) { q.Set(x - 2, y + h - 2, z + 1, trim); q.Set(x + 1, y + h - 2, z + 1, trim); q.Box(x - 1, y + h - 3, z + 1, x + 1, y + h - 1, z + 2, body); } return; }
            if (h < 14)
            {
                int hd = h >= 10 ? 2 : 2, sh = y + h - hd, w = 4, w2 = 4; q.Box(x - 1, y, z - 1, x + 1, sh, z + 1, body); q.Box(x - w2 / 2, y, z - 1, x + w2 / 2, y + h / 2, z + 1, body); for (int j = 0; j < h / 2; j++) { q.Set(x - 1, y + j, z - 1, dark); if (w2 == 4) q.Set(x + 1, y + j, z - 1, dark); } q.Box(x - w / 2, sh - Max(2, h / 4), z - 1, x + w / 2, sh, z + 1, body); q.Box(x - 1, sh, z - 1, x + 1, sh + hd, z + 1, body); q.Box(x - w / 2, y + h / 2, z - 1, x - w / 2 + 1, sh - 1, z, dark);
                if (look == 0) q.Box(x + w / 2 - 1, sh - 2, z - 3, x + w / 2, sh - 1, z - 1, body); if (look == 2 && h >= 11) q.Box(x + w / 2, y, z - 1, x + w / 2 + 1, y + h + 1, z, trim); if (look == 2) { q.Box(x - w / 2 - 1, y + h / 4, z - 2, x + 1 - w / 2 + 1, y + h * 3 / 5, z - 1, trim); q.Box(x - 1, sh + hd, z - 1, x + 1, sh + hd + 1, z + 1, trim); }
                if (look == 3) { foreach (int s in new[] { -1, 1 }) for (int j = 0; j < h / 2; j++) { int a0 = s < 0 ? x - 1 - (j + 2) / 2 : x + 1; q.Box(s < 0 ? Max(x - 4, a0) : x + 1, sh - h / 4 + j - 1, z + 1, s < 0 ? x : Min(x + 4, x + 1 + (j + 2) / 2), sh - h / 4 + j, z + 2, dark); } q.Box(x + w / 2 - 1, sh - 1, z - 3, x + w / 2, sh, z - 1, body); q.Box(x + w / 2 - 1, sh, z - 3, x + w / 2, sh + 1, z - 2, trim); } if (look == 4) q.Box(x - w / 2, sh - 1, z - 2, x - w / 2 + 2, sh + 2, z, trim); return;
            }
            // from 14 voxels on a real figure of limbs and folds
            double k = h / 32.0; double X(double v) => x + v * k; double Y(double v) => y + v * k; double Z(double v) => z + v * k; var p = q; bool lady = look == 2 || look == 3 || look == 4; int sd = seed + look * 7;
            // the gown: an oval that narrows at the waist, with folds
            double[] wide = lady ? new[] { 0, 5.2, 3, 5.0, 12, 4.2, 17, 3.3, 20, 3.6, 23, 4.4, 25, 4.6, 26.2, 2.4 } : new[] { 0, 4.6, 3, 4.6, 12, 4.4, 17, 4.0, 21, 4.8, 24, 5.4, 25.4, 5.0, 26.4, 2.2 };
            p.Fill(X(-6), y, Z(-5), X(6), Y(26.4), Z(5), (a0, b0, c0) =>
            {
                double yy = (b0 - y) / k, r = Radius(wide, yy), u = (a0 - x) / k, v = (c0 - z) / k, an = Atan2(v, u); if (look == 1 && yy < 13) return 0; double fold = Sin(an * (lady ? 9 : 7) + yy * (lady ? 0.05 : 0.16) + sd), rr = r * (1 + (yy < 18 ? 0.06 * fold : 0)); if (Sq(u / rr) + Sq(v / (rr * 0.68)) > 1) return 0;
                if (yy < 18 && fold < -0.35) return dark; if (!lady && look != 1 && Abs(yy - 11 - (u + 5) * 1.25) < 0.8 && v < 0) return dark; if (lady && Abs(yy - 18.4) < 0.7) return trim; return body;
            });
            if (look == 1) { foreach (int s in new[] { -1, 1 }) { Rod(p, X(s * 2.1), y, Z(-0.3), X(s * 2.0), Y(12), Z(0), 1.5 * k, 1.9 * k, body); p.Box((int)Round(X(s * 2.1) - 1.5 * k), y, (int)Round(Z(-2.9)), (int)Round(X(s * 2.1) + 1.5 * k), y + Max(1, (int)(1.6 * k)), (int)Round(Z(1.4)), dark); } p.Fill(X(-5), Y(10), Z(-4), X(5), Y(16.5), Z(4), (a0, b0, c0) => { double u = (a0 - x) / k, v = (c0 - z) / k; if (Sq(u / 4.4) + Sq(v / 3.1) > 1) return 0; return Mod((int)Floor((u + 20) / 1.5), 2) == 0 ? trim : dark; }); p.Fill(X(-5.4), Y(3), Z(1.6), X(5.4), Y(25.5), Z(4), (a0, b0, c0) => Abs((a0 - x) / k) < 4.9 && (c0 - z) / k > 2.2 + 0.4 * Sin((a0 - x) / k * 1.7) - 0.6 ? (Mod((int)Floor((a0 - x) / k + 40), 3) == 0 ? dark : body) : 0); Rod(p, X(-4.6), Y(17.4), Z(-2.4), X(4.6), Y(17.4), Z(-2.4), 0.6 * k, 0.6 * k, trim); }
            // the head
            Rod(p, x, Y(25.6), z, x, Y(27.4), z, 1.5 * k, 1.4 * k, body); Ball(p, x, Y(29.2), Z(-0.25), 2.05 * k, 2.55 * k, 2.35 * k, body); p.Fill(X(-2.6), Y(28.4), Z(-2.6), X(2.6), Y(32.2), Z(2.8), (a0, b0, c0) => { double u = (a0 - x) / k, v = (c0 - z) / k, w = (b0 - y) / k - 29.3; if (Sq(u / 2.4) + Sq(v / 2.7) + Sq(w / 2.8) > 1) return 0; return v > -0.9 || w > 1.5 ? (look == 1 || look == 2 ? trim : dark) : 0; }); if (h >= 26) { p.Set((int)Floor(X(-0.9)), (int)Floor(Y(29.4)), (int)Floor(Z(-2.5)), body == stone2 ? shade : black); p.Set((int)Floor(X(0.9)), (int)Floor(Y(29.4)), (int)Floor(Z(-2.5)), body == stone2 ? shade : black); }
            if (look == 2) p.Fill(X(-0.7), Y(30), Z(-2.4), X(0.7), Y(34.4), Z(3.4), (a0, b0, c0) => { double v = (c0 - z) / k - 0.3, w = (b0 - y) / k - 30.6, r = Sqrt(v * v + w * w); return Abs((a0 - x) / k) < 0.75 && r < 3.7 && r > 2 && w > -0.6 ? red == trim ? trim : l.Paint > 1 ? red : dark : 0; });
            // the arms: +x is the hand that holds something
            double ax = lady ? 4.2 : 4.9, ar = lady ? 1.15 : 1.35; void Limb(double x0, double y0, double z0, double x1, double y1, double z1, double r) => Rod(p, X(x0), Y(y0), Z(z0), X(x1), Y(y1), Z(z1), r * k, r * 0.85 * k, body);
            if (look == 0) { Limb(ax, 24.2, 0, 6.6, 20.5, -2.4, ar); Limb(6.6, 20.5, -2.4, 6.4, 23.6, -6, ar * 0.9); Limb(-ax, 24.2, 0, -5.4, 18.4, -1, ar); Limb(-5.4, 18.4, -1, -3.4, 16.8, -4.2, ar * 0.9); Rod(p, X(-4.8), Y(16.8), Z(-4.6), X(-1.8), Y(17.8), Z(-4.8), 0.75 * k, 0.75 * k, dark); }
            else if (look == 1 || look == 5 || look == 2) { Limb(ax, 24.2, 0, 7, 21, -1, ar); Limb(7, 21, -1, 7.4, 25.4, -2.2, ar * 0.9); Rod(p, X(7.6), y, Z(-2.6), X(7.6), Y(look == 5 ? 31 : 35), Z(-2.6), 0.5 * k, 0.5 * k, trim); if (look != 5) p.Fill(X(6.6), Y(33.5), Z(-3.2), X(8.6), Y(37.5), Z(-2), (a0, b0, c0) => Abs((a0 - X(7.6)) / k) < (37.4 - (b0 - y) / k) * 0.3 ? trim : 0); Limb(-ax, 24.2, 0, -5.8, 18.6, 0.2, ar); Limb(-5.8, 18.6, 0.2, -4.8, 15.4, -1.6, ar * 0.9); if (look == 2) p.Fill(X(-10), Y(0.6), Z(-3.4), X(-1), Y(11), Z(-1.8), (a0, b0, c0) => { double r = Sqrt(Sq((a0 - x) / k + 5.4) + Sq((b0 - y) / k - 5.6)); return r > 5 ? 0 : r > 4.1 || r < 1.2 ? trim : body; }); }
            else if (look == 3) { Limb(ax, 24, 0, 6.2, 25.6, -3, ar); Limb(6.2, 25.6, -3, 6.2, 28.4, -5.8, ar * 0.9); p.Fill(X(3.4), Y(27), Z(-6.8), X(9), Y(33), Z(-5.4), (a0, b0, c0) => { double r = Sqrt(Sq((a0 - x) / k - 6.2) + Sq((b0 - y) / k - 30)); return r < 2.6 && r > 1.4 ? trim : 0; }); Limb(-ax, 24, 0, -5.6, 18.6, -1, ar); Limb(-5.6, 18.6, -1, -4.6, 15.6, -3, ar * 0.9); foreach (int s in new[] { -1, 1 }) p.Fill(X(s < 0 ? -13 : 1), Y(11), Z(1.6), X(s < 0 ? -1 : 13), Y(34), Z(3.4), (a0, b0, c0) => { double u = Abs((a0 - x) / k) - 1.4, w = (b0 - y) / k; double hi = 23 + 9.5 * Sin(Min(1, u / 8) * PI / 2), lo = 21 - (u < 5 ? 1.2 * u : 6 - (u - 5) * 3.4) - Mod((int)(u * 1.1), 2); if (u < 0 || u > 9.6 || w > hi || w < lo) return 0; return Mod((int)Floor(u * 0.9), 2) == 0 ? body : dark; }); }
            else { Limb(ax, 24, 0, 6.2, 22, -1.6, ar); Limb(6.2, 22, -1.6, 4.4, 27.6, -2, ar * 0.9); Ball(p, X(4.6), Y(29.6), Z(0.2), 2.2 * k, 3 * k, 2.2 * k, trim); Rod(p, X(4.6), Y(32), Z(0.2), X(4.6), Y(34), Z(0.2), 0.9 * k, 1.3 * k, trim); Limb(-ax, 24, 0, -5.4, 18, -0.6, ar); Limb(-5.4, 18, -0.6, -4.8, 13.6, -1.4, ar * 0.9); }
        }
        /// <summary>A palmette on the edge of a roof, h high, looking to -z.</summary>
        void Palmette(Pen q, int x, int y, int z, int h)
        {
            byte c = l.Paint > 1 ? gold : stone2, d = l.Paint > 1 ? red : stone3; if (h < 4) { q.Box(x - 1, y, z, x + 1, y + h, z + 1, c); return; } double k = h / 16.0; int t = Max(1, (int)Round(3 * k)); q.Box((int)Round(x - 5 * k), y, z, (int)Round(x + 5 * k), y + Max(1, (int)Round(2 * k)), z + t, stone);
            q.Fill(x - 8 * k, y, z, x + 8 * k, y + h, z + t, (a0, b0, c0) => { double u = (a0 - x) / k, v = (b0 - y) / k - 4, r = Sqrt(u * u + v * v), an = Atan2(u, v); if (v < -2.4) return 0; if (r < 2.2) return d; double n = an / 0.52, f = Abs(n - Round(n)), lim = 12 - Abs(Round(n)) * 1.7; if (Abs(an) > 1.95 || r > lim) return 0; double w = 0.44 - 0.1 * Max(0, r / lim - 0.75) * 4; if (f < w * 0.75) return c; return r < lim * 0.72 ? d : 0; });
        }
        /// <summary>An eagle with half-open wings, h high to the head.</summary>
        void Bird(Pen q, int x, int y, int z, int h, byte c = 0)
        {
            if (c == 0) c = l.Paint > 1 ? gold : bronze2; byte d = c == gold ? bronze : bronze3; if (h < 6) { q.Box(x - 1, y, z, x + 1, y + h - 1, z + 1, c); q.Box(x - 1, y + h - 1, z - (h > 3 ? 1 : 0), x + (h > 4 ? 0 : 1), y + h, z + 1, c); if (h > 2) { q.Box(x - 1 - h / 3, y + h / 2 - 1, z, x - 1, y + h - 1, z + 1, d); q.Box(x + 1, y + h / 2 - 1, z, x + 1 + h / 3, y + h - 1, z + 1, d); } return; } double k = h / 18.0;
            Ball(q, x, y + 7.5 * k, z + 0.5 * k, 3.1 * k, 5.4 * k, 2.9 * k, c); Ball(q, x, y + 14.8 * k, z - 1.2 * k, 1.9 * k, 2.2 * k, 2.3 * k, c); Rod(q, x, y + 11 * k, z - 0.2 * k, x, y + 14 * k, z - 0.8 * k, 2 * k, 1.6 * k, c); Rod(q, x, y + 14.6 * k, z - 3 * k, x, y + 13.6 * k, z - 4.4 * k, 0.9 * k, 0.6 * k, gold); foreach (int s in new[] { -1, 1 }) { Rod(q, x + s * 1.6 * k, y, z, x + s * 1.6 * k, y + 4 * k, z, 0.9 * k, 1.2 * k, gold); q.Fill(s < 0 ? x - 12 * k : x + 2 * k, y + 2 * k, z - 0.8 * k, s < 0 ? x - 2 * k : x + 12 * k, y + 18 * k, z + 1.4 * k, (a0, b0, c0) => { double u = Abs(a0 - x) / k - 2, v = (b0 - y) / k; double hi = 11.5 + 6.5 * Sin(Min(1, u / 7) * PI / 2), lo = u < 4 ? 8.5 - u * 0.7 : 5.7 + (u - 4) * 1.5; lo -= Mod((int)(u * 1.2), 2) * 1.4; return u < 9.4 && v < hi && v > lo ? (Mod((int)(u * 1.2), 2) == 0 ? c : d) : 0; }); }
            q.Fill(x - 2.2 * k, y + 0.5 * k, z + 1.4 * k, x + 2.2 * k, y + 5 * k, z + 4 * k, (a0, b0, c0) => (b0 - y) / k + 1.1 * (c0 - z) / k < 6.4 ? d : 0);
        }
        void Urn(Pen q, int x, int y, int z, int h) { byte c = l.Paint > 1 ? gold : stone2; if (h < 5) { q.Box(x - 1, y, z - 1, x + 1, y + h, z + 1, c); return; } double k = h / 16.0; Lathe(q, x, z, new[] { y, 3.4 * k, y + 1.6 * k, 3.2 * k, y + 2.2 * k, 1.5 * k, y + 3.6 * k, 1.5 * k, y + 6 * k, 4 * k, y + 9 * k, 4.8 * k, y + 10.4 * k, 3 * k, y + 11 * k, 2.4 * k, y + 11.6 * k, 4.2 * k, y + 12.6 * k, 4 * k, y + 14.4 * k, 1.6 * k, y + 16 * k, 0.7 * k }, c, 0, (b0, an) => Sc == 0 && b0 > y + 8.6 * k && b0 < y + 9.8 * k ? stone3 : c); }
        void Horse(Pen q, double x, double y, double z, double k, byte c, byte d, bool rear)
        {
            // k: voxels per unit, 26 units to the ears; it looks to -z
            double tilt = rear ? 4 : 0; Rod(q, x, y + (14 + tilt) * k, z - 5 * k, x, y + 14 * k, z + 6 * k, 3.3 * k, 3.5 * k, c); Rod(q, x, y + (15.5 + tilt) * k, z - 6.5 * k, x, y + (22 + tilt) * k, z - 9.5 * k, 2.5 * k, 1.7 * k, c); Rod(q, x, y + (22.6 + tilt) * k, z - 9.4 * k, x, y + (20 + tilt) * k, z - 13.4 * k, 1.7 * k, 1.2 * k, c); Rod(q, x, y + (17 + tilt) * k, z - 6 * k, x, y + (24.6 + tilt) * k, z - 8.6 * k, 0.8 * k, 0.9 * k, d);
            foreach (int s in new[] { -1, 1 }) { double fx = x + s * 1.9 * k; if (rear || s < 0) { Rod(q, fx, y + (12.6 + tilt) * k, z - 6 * k, fx, y + (10 + tilt) * k, z - 10 * k, 1.3 * k, 1 * k, c); Rod(q, fx, y + (10 + tilt) * k, z - 10 * k, fx, y + (5.5 + tilt) * k, z - 9 * k, 1 * k, 0.9 * k, c); } else Rod(q, fx, y + 12 * k, z - 6 * k, fx, y, z - 6 * k, 1.4 * k, 1 * k, c); Rod(q, fx, y + 12 * k, z + 6 * k, fx, y + 6 * k, z + 8 * k, 1.8 * k, 1.1 * k, c); Rod(q, fx, y + 6 * k, z + 8 * k, fx, y, z + 6.6 * k, 1.1 * k, 1 * k, c); }
            Rod(q, x, y + 16 * k, z + 9 * k, x, y + 7 * k, z + 12 * k, 1.2 * k, 0.8 * k, d);
        }
        /// <summary>A chariot with four horses and its driver, w wide.</summary>
        void Quadriga(Pen q, int x, int y, int z, int w)
        {
            byte c = l.Paint > 1 ? gold : bronze2, d = l.Paint > 1 ? bronze : bronze3; double k = w / 34.0; if (w < 12) { int n = w >= 7 ? 4 : 2; for (int i = 0; i < n; i++) { int hx = x - n + i * 2 + (n == 2 ? 0 : 0); q.Box(hx, y, z - 1, hx + 1, y + Max(2, w / 3), z + 1, i % 2 == 0 ? c : d); q.Box(hx, y + Max(1, w / 4), z - 2, hx + 1, y + Max(2, w / 3) + 1, z - 1, i % 2 == 0 ? c : d); } q.Box(x - 1, y, z + 1, x + 1, y + Max(3, w / 2), z + 2, c); return; }
            for (int i = 0; i < 4; i++) Horse(q, x + (i - 1.5) * 8.2 * k, y, z - 2 * k, k, i % 2 == 0 ? c : c, d, i == 0 || i == 3 || Sc < 1); q.Fill(x - 7 * k, y + 4 * k, z + 12 * k, x + 7 * k, y + 16 * k, z + 22 * k, (a0, b0, c0) => { double u = (a0 - x) / k, v = (c0 - z) / k, h = (b0 - y) / k; double r = Sqrt(u * u + Sq(v - 19)); if (v > 19 ? Abs(u) > 6 || Abs(u) < 5 && h > 6 : r > 6.6 || r < 5.4 && h > 6) return 0; return h > 15 || h < 6 ? d : c; });
            foreach (int s in new[] { -1, 1 }) q.Fill(x + s * 8.2 * k - k, y, z + 13 * k, x + s * 8.2 * k + k, y + 11 * k, z + 25 * k, (a0, b0, c0) => { double r = Sqrt(Sq((b0 - y) / k - 5.4) + Sq((c0 - z) / k - 19)), an = Atan2((b0 - y) / k - 5.4, (c0 - z) / k - 19); return r > 5.5 ? 0 : r > 4.2 || r < 1.4 || Abs(an / (PI / 4) - Round(an / (PI / 4))) < 0.22 ? d : 0; }); q.Fill(x - 8.6 * k, y + 4.4 * k, z + 18.2 * k, x + 8.6 * k, y + 6.4 * k, z + 19.8 * k, (a0, b0, c0) => d); q.Fill(x - 0.9 * k, y + 12 * k, z - 7 * k, x + 0.9 * k, y + 13.8 * k, z + 14 * k, (a0, b0, c0) => d); q.Fill(x - 13 * k, y + 15 * k, z - 7.6 * k, x + 13 * k, y + 16.8 * k, z - 6 * k, (a0, b0, c0) => d); Statue(q, x, y + (int)Round(6 * k), (int)Round(z + 18.6 * k), (int)Round(26 * k), 3, c, d, gold);
        }
        /// <summary>What stands on the corners and the top of a gable. y: the height of the roof edge there.</summary>
        void Acroterion(Pen q, int x, int y, int z, int h, bool middle, int width)
        {
            int k = l.Acro; if (k < 2) return; int w = Max(2, Even(h * 2 / 5)); int b = V(4, 2, 1, 1); if (k == 5 && !middle) k = 4; q.Box(x - w / 2, y - V(3, 2, 1, 1), z, x + w / 2, y + b, z + w, stone2); y += b; if (k == 2) Palmette(q, x, y, z + V(1, 1, 0, 0), h); else if (k == 3) Statue(q, x, y, z + w / 2, middle ? h + V(4, 2, 1, 0) : h, middle ? 3 : x > 0 ? 1 : 2); else if (k == 4) Bird(q, x, y, z + w / 2, h); else if (k == 6) Urn(q, x, y, z + w / 2, h); else { int m = Min(width, h * 2); q.Box(x - m / 2 - 1, y - b, z, x + m / 2 + 1, y, z + (int)(m * 1.2), stone2); Quadriga(q, x, y, z + (int)(m * 0.42), m); }
        }
        // ---- things that stand about ----
        void Altar(Pen q, int x, int y, int z) { int w = V(14, 7, 4, 2), h = V(18, 9, 4, 2); Pedestal(q, x, y, z, w, h); if (Sc < 2) { int n = V(5, 3, 0, 0); Emblem(q.At(0, 0, z - w / 2), x - (n | 1), y + h / 2 - n, Even(n * 2), 5, Sc == 0 ? 1 : 0, stone2, shade, stone3); foreach (int s in new[] { -1, 1 }) q.Box(x + s * (w / 2 - 1) - 1, y + h, z - w / 2, x + s * (w / 2 - 1) + 1, y + h + V(2, 1, 0, 0), z + w / 2, stone2); } Flame(q, x, y + h, z, V(9, 5, 2, 1)); }
        void Flame(Pen q, int x, int y, int z, int h) { if (h < 4) { q.Box(x - (h > 1 ? 1 : 0), y, z - (h > 1 ? 1 : 0), x + 1, y + Max(1, h - 1), z + 1, fire); q.Set(x, y + h - 1, z, fire2); return; } double k = h / 9.0; q.Fill(x - 3 * k, y, z - 3 * k, x + 3 * k, y + h, z + 3 * k, (a0, b0, c0) => { double t = (b0 - y) / h, r = 2.7 * k * (t < 0.25 ? 0.7 + t * 1.2 : (1 - t) / 0.75) + 0.3, u = a0 - x + Sin(t * 5) * 0.8 * k, v = c0 - z; double d = Sqrt(u * u + v * v); return d > r ? 0 : d < r * 0.55 || t < 0.2 ? fire2 : fire; }); }
        /// <summary>A bowl of fire on three legs.</summary>
        void Brazier(Pen q, int x, int y, int z, int h) { if (h < 6) { q.Box(x - (Sc == 3 ? 0 : 1), y, z - (Sc == 3 ? 0 : 1), x + 1, y + h - 1, z + 1, bronze); Flame(q, x, y + h - 1, z, V(4, 3, 2, 1)); return; } double k = h / 20.0; for (int i = 0; i < 3; i++) { double an = PI / 2 * -1 + i * 2 * PI / 3; Rod(q, x + 3.6 * k * Cos(an), y, z + 3.6 * k * Sin(an), x + 2.6 * k * Cos(an), y + 15 * k, z + 2.6 * k * Sin(an), 0.6, 0.6, bronze2); } Lathe(q, x, z, new[] { y + 13 * k, 2 * k, y + 15 * k, 4.4 * k, y + 18 * k, 5.4 * k, y + 19 * k, 5 * k }, bronze, 0, (b0, an) => b0 > y + 17.6 * k ? gold : bronze); Flame(q, x, (int)(y + 18 * k), z, (int)(9 * k)); }
        void Lamp(Pen q, int x, int y, int z, int h) { q.Box(x - V(3, 2, 1, 1), y, z - V(3, 2, 1, 1), x + V(3, 2, 1, 0), y + V(2, 1, 1, 0), z + V(3, 2, 1, 0), bronze); q.Box(x - V(1, 1, 0, 0), y, z - V(1, 1, 0, 0), x + V(1, 0, 1, 1), y + h, z + V(1, 0, 1, 1), bronze3); Flame(q, x, y + h + V(1, 0, 0, 0), z, V(6, 4, 2, 1)); q.Box(x - V(3, 2, 1, 0), y + h - 1, z - V(3, 2, 1, 0), x + V(3, 2, 1, 1), y + h + V(1, 0, 0, 0), z + V(3, 2, 1, 1), gold); }
        /// <summary>A standard with a cloth: a pole, a crossbar, an eagle on top.</summary>
        void Banner(Pen q, int x, int y, int z, int h, int figure = 0)
        {
            int w = V(20, 10, 4, 2), len = Min(h * 6 / 10, V(38, 19, 8, 4)); q.Box(x - V(1, 0, 0, 0), y, z, x + 1, y + h, z + V(2, 1, 1, 1), wood[0]); if (Sc < 3) q.Box(x - w / 2 - 1, y + h - V(6, 3, 1, 1), z, x + w / 2 + 1, y + h - V(4, 2, 0, 0), z + V(2, 1, 1, 1), gold); Bird(q, x, y + h, z + V(1, 0, 0, 0), V(12, 6, 3, 2), gold); int y1 = y + h - V(6, 3, 1, 1); Cloth(q, x, y1 - len, z - V(1, 1, 0, 0), w, len, figure); foreach (int s in new[] { x - V(3, 2, 1, 0) }) q.Box(s, y, z - V(2, 1, 0, 0), x + V(3, 2, 1, 1), y + V(3, 2, 1, 1), z + V(4, 2, 1, 1), stone);
        }
        void Cloth(Pen q, int x, int y, int z, int w, int h, int figure, int to = -9999)
        {
            if (to > z + 1) { q.Box(x - w / 2 - 1, y + h, z, x + w / 2 + 1, y + h + 1, z + 1, wood[0]); q.Box(x - 1, y + h, z + 1, x + 1, y + h + 1, to, wood[0]); }
            for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) { int k = Min(i, w - 1 - i), e = Min(k, h - 1 - j); if (j < V(4, 2, 1, 0) && Mod(i, V(4, 2, 2, 2)) >= V(3, 1, 1, 1)) continue; byte c = e < V(2, 1, 0, 0) || j < V(6, 3, 0, 0) && j >= V(4, 2, 0, 0) ? gold : foot; q.Set(x - w / 2 + i, y + j, z, c); }
            if (Sc > 1) { q.Set(x - 1, y + h / 2, z, gold); if (Sc == 2) q.Set(x, y + h / 2, z, gold); return; } int n = Even(w - V(6, 4, 0, 0)); Emblem(q.At(0, 0, z), x - n / 2, y + h - n - V(4, 2, 0, 0), n, figure, 0, gold, foot2, line); if (Sc == 0) { var t = TinyLetters("SPQR"); int tw = t[0].Length; if (tw <= w) for (int r = 0; r < 5; r++) for (int i = 0; i < tw; i++) if (t[r][i] == '#') q.Set(x + tw / 2 - 1 - i, y + 12 - r, z, gold); }
        }
        void Amphora(Pen q, int x, int y, int z, int h, byte c = 0) { if (c == 0) c = clay; if (h < 5) { q.Box(x - (h > 2 ? 1 : 0), y, z - (h > 2 ? 1 : 0), x + 1, y + h - 1, z + 1, c); q.Set(x, y + h - 1, z, clay2); return; } double k = h / 18.0; Lathe(q, x, z, new[] { y, 1 * k, y + 3 * k, 2 * k, y + 8 * k, 4 * k, y + 12 * k, 4.2 * k, y + 14 * k, 2 * k, y + 15 * k, 1.3 * k, y + 17 * k, 1.3 * k, y + 17.1 * k, 2 * k, y + h, 2 * k }, c, 0, (b0, an) => b0 > y + 10.6 * k && b0 < y + 11.8 * k ? clay2 : c); foreach (int s in new[] { -1, 1 }) { Rod(q, x + s * 2.6 * k, y + 13.4 * k, z, x + s * 3.2 * k, y + 16 * k, z, 0.5, 0.5, clay2); Rod(q, x + s * 3.2 * k, y + 16 * k, z, x + s * 1.4 * k, y + 16.8 * k, z, 0.5, 0.5, clay2); } }
        void Jar(Pen q, int x, int y, int z, int h) { double k = h / 18.0; if (h < 5) { q.Box(x - 1, y, z - 1, x + 1, y + h, z + 1, clay); return; } Lathe(q, x, z, new[] { y, 3 * k, y + 6 * k, 7 * k, y + 11 * k, 7.6 * k, y + 15 * k, 5.4 * k, y + 16 * k, 4.4 * k, y + 16.1 * k, 5.6 * k, y + h, 5.6 * k }, clay, 0, (b0, an) => b0 > y + 16 * k ? clay2 : b0 > y + 10 * k && b0 < y + 11.2 * k ? clay2 : clay); q.Fill(x - 4 * k, y + h - 2 * k, z - 4 * k, x + 4 * k, y + h, z + 4 * k, (a0, b0, c0) => Sq(a0 - x) + Sq(c0 - z) < Sq(3.8 * k) ? -1 : 0); }
        void Sack(Pen q, int x, int y, int z, int h) { byte c = g.C(0xc9b083), d = g.C(0xa98f63); if (h < 4) { q.Box(x - 1, y, z - 1, x + 1, y + h, z + 1, c); return; } double k = h / 12.0; Lathe(q, x, z, new[] { y, 4 * k, y + 5 * k, 4.8 * k, y + 8.6 * k, 3 * k, y + 9.4 * k, 1.6 * k, y + 10 * k, 1.8 * k, y + h, 2.8 * k }, c, 0, (b0, an) => b0 > y + 8.8 * k && b0 < y + 10 * k ? d : Mod((int)(an * 3 + 20), 3) == 0 ? d : c); }
        void Bench(Pen q, int x, int y, int z, int w) { int h = V(8, 4, 2, 1), d = V(8, 4, 2, 1); q.Box(x - w / 2, y + h - V(2, 1, 1, 1), z, x + w / 2, y + h, z + d, stone2); if (Sc < 3) foreach (int s in new[] { x - w / 2 + V(3, 1, 0, 0), x + w / 2 - V(6, 3, 1, 1) }) q.Box(s, y, z + V(1, 0, 0, 0), s + V(3, 2, 1, 1), y + h - V(2, 1, 1, 1), z + d - V(1, 0, 0, 0), stone); }
        void Shrub(Pen q, int x, int y, int z, int h, int look) { int p = V(10, 5, 3, 2), ph = V(9, 5, 2, 1); q.Box(x - p / 2, y, z - p / 2, x - p / 2 + p, y + ph, z - p / 2 + p, clay); if (Sc < 2) q.Box(x - p / 2 - 1, y + ph - V(2, 1, 0, 0), z - p / 2 - 1, x - p / 2 + p + 1, y + ph, z - p / 2 + p + 1, clay2); double top = y + h, y0 = y + ph; double r = V(8, 4, 2, 1) * 0.95; if (Sc == 3) { q.Box(x - 1, y + ph, z - 1, x + 1, y + h, z + 1, leaf); return; } if (look == 1) { q.Box(x - 1, (int)y0, z - 1, x + 1, (int)(top - 2 * r) + 2, z + 1, wood[0]); y0 = top - 2 * r; } q.Fill(x - r, y0, z - r, x + r, top, z + r, (a0, b0, c0) => { double t = (b0 - y0) / (top - y0), m = look == 1 ? r * Sqrt(Max(0, 1 - Sq(2 * t - 1))) : r * 0.72 * (t < 0.15 ? 0.6 + t * 2.7 : Pow(1 - t, 0.6) * 1.1); double d = Sqrt(Sq(a0 - x) + Sq(c0 - z)); return d < m * (0.82 + 0.25 * Hash((int)(a0 * 3 + b0 * 17), (int)(c0 * 5), seed)) ? (Hash((int)a0, (int)(b0 * 31 + c0), seed) < 0.4 ? leaf2 : leaf) : 0; }); }

        // ---- pieces every building uses ----
        Rect Site => new Rect(-W / 2, 0, W / 2, D);
        void On(Pen q, Action f) { var old = g; g = q; f(); g = old; }
        void Frame(Rect r, int y0, int y1, int t, byte c)
        {
            if (r.Lx <= 2 * t || r.Lz <= 2 * t) { g.Box(r.X0, y0, r.Z0, r.X1, y1, r.Z1, c); return; } g.Box(r.X0, y0, r.Z0, r.X1, y1, r.Z0 + t, c); g.Box(r.X0, y0, r.Z1 - t, r.X1, y1, r.Z1, c); g.Box(r.X0, y0, r.Z0 + t, r.X0 + t, y1, r.Z1 - t, c); g.Box(r.X1 - t, y0, r.Z0 + t, r.X1, y1, r.Z1 - t, c);
        }
        List<Row> Sock() { var r = new List<Row>(); foreach (int p in Sc == 0 ? new[] { 4, 4, 3, 2, 1 } : Sc == 1 ? new[] { 2, 2, 1 } : new[] { 1 }) r.Add(new Row(p, p == 1 && Sc < 2 ? stone3 : stone2)); return r; }
        /// <summary>A solid block with mouldings at its foot and on top.</summary>
        void Mass(Rect r, int y0, int y1, int k = 1, bool cap = true, bool sock = true)
        {
            if (y1 <= y0 || r.Lx < 1 || r.Lz < 1) return; g.Box(r.X0, y0, r.Z0, r.X1, y1, r.Z1, Core(k)); Walls(r, y0, y1, 1, k, 0); g.Box(r.X0, y1 - 1, r.Z0, r.X1, y1, r.Z1, stone2); int hi = V(5, 3, 1, 1); if (y1 - y0 < 3 * hi) hi = 1; if (y1 - y0 < 3) return; if (cap) Ring(r, y1 - hi, Cornice(hi, 1), 1); if (sock && y1 - y0 > 3 * hi && Sc < 3) Ring(r, y0, Sock(), 1);
        }
        int StoneSkin => l.Skin > 0 && l.Skin < 7 ? l.Skin : 1;
        /// <summary>What a building stands on up to the height y: steps all round or a podium; r the edge of its top.</summary>
        void Base(Rect r, int y, int floor, int k = 0)
        {
            if (y <= 0) return; int tr = V(6, 3, 1, 1), n = Max(1, (int)Round(y / (double)Step)); if (k == 0) k = StoneSkin == 3 ? 3 : 1;
            if (l.Base <= 2 || y <= Step) { for (int i = 0; i < n; i++) { var s = r.Grow((n - 1 - i) * tr); int y0 = y * i / n, y1 = y * (i + 1) / n; Frame(s, y0, y1, tr + V(6, 3, 2, 1), stone); Frame(s, y1 - 1, y1, tr + 1, stone2); } }
            else { int hi = V(5, 3, 1, 1); Walls(r, 0, y, Min(T, V(8, 4, 2, 1)), k, 0); Ring(r, y - hi, Cornice(hi, 1), 1); if (y > 3 * hi) Ring(r, 0, Sock(), 1); }
            Pave(r, y, Fs, floor);
        }
        /// <summary>Steps up to the height y on a side of r, from x0 to x1 along it, between two walls cw thick. Returns how far they reach.</summary>
        int Steps(Rect r, int side, int y, int x0, int x1, int cw, int figures = 0)
        {
            var q = r.On(g, side); int run = Run(y); if (y <= Step) { q.Box(x0, 0, -V(8, 4, 2, 1), x1, Max(1, y / 2), 0, stone2); return V(8, 4, 2, 1); } Flight(q, x0, x1, 0, y, 0); if (cw < 1) return run; int reach = run + V(6, 3, 1, 0);
            On(q, () => { foreach (int s in new[] { x0 - cw, x1 }) { Mass(new Rect(s, -reach, s + cw, 0), 0, y); int cx = s + cw / 2, cz = -reach + Max(1, cw / 2); int h = V(32, 16, 8, 5); if (figures == 1) Brazier(g, cx, y, cz, V(20, 10, 5, 3)); else if (figures == 2) { Pedestal(g, cx, y, cz, Even(Max(2, cw * 3 / 4)), V(8, 4, 1, 1)); Statue(g, cx, y + V(8, 4, 1, 1), cz, h, s < x0 ? 1 : 2); } else if (figures == 3) Lion(g, cx, y, cz, V(20, 10, 5, 3)); } }); return reach;
        }
        /// <summary>A lying lion, h high to its mane.</summary>
        void Lion(Pen q, int x, int y, int z, int h)
        {
            byte c = l.Paint > 1 ? gold : stone2, d = l.Paint > 1 ? bronze : stone3; if (h < 6) { q.Box(x - 1, y, z - 1, x + 1, y + Max(1, h / 2), z + h - 1, c); q.Box(x - 1, y + h / 2, z - 1, x + 1, y + h, z + 1, d); return; } double k = h / 20.0; Ball(q, x, y + 6 * k, z + 13 * k, 5 * k, 6 * k, 8 * k, c); Ball(q, x, y + 9 * k, z + 3 * k, 4.6 * k, 6.5 * k, 6 * k, c); Ball(q, x, y + 14 * k, z + 1 * k, 5.6 * k, 6 * k, 4 * k, d); Ball(q, x, y + 14 * k, z - 2.4 * k, 3.4 * k, 3.8 * k, 3 * k, c); q.Box((int)Round(x - 1.6 * k), (int)Round(y + 11 * k), (int)Round(z - 6 * k), (int)Round(x + 1.6 * k), (int)Round(y + 14 * k), (int)Round(z - 3 * k), c);
            foreach (int s in new[] { -1, 1 }) { Rod(q, x + s * 3 * k, y + 1.6 * k, z - 5 * k, x + s * 3 * k, y + 1.8 * k, z + 4 * k, 1.7 * k, 1.9 * k, c); Rod(q, x + s * 4.4 * k, y + 2 * k, z + 9 * k, x + s * 4.4 * k, y + 3 * k, z + 16 * k, 1.8 * k, 2.6 * k, c); if (k > 0.8) q.Set((int)Floor(x + s * 1.5 * k), (int)(y + 15 * k), (int)Floor(z - 5 * k), d == bronze ? black : shade); } Rod(q, x, y + 3 * k, z + 20 * k, x + 5 * k, y + 1 * k, z + 14 * k, 0.9 * k, 0.9 * k, c);
        }
        /// <summary>A roof over walls r from the height y as the menu says; axis 0: the ridge runs from the front to the back. Returns the height of its top.</summary>
        // the tops of the walls grow up to the underside of the roof, so that no slit stays under a steep eave
        void Seal(Rect a, int t, int y, int mask, int k)
        {
            byte c = k == 9 ? wood[1] : Core(k); int lim = V(110, 55, 28, 14);
            for (int x = a.X0; x < a.X1; x++) for (int z = a.Z0; z < a.Z1; z++)
                {
                    bool on = false; for (int s = 0; s < 4 && !on; s++) on = (mask >> s & 1) != 0 && a.Up(s, x, z) < t; if (!on || only != null && !only(x, z) || g.Get(x, y - 1, z) == 0 || g.Get(x, y, z) != 0) continue;
                    int h = 1; while (h < lim && g.Get(x, y + h, z) == 0) h++; if (h < lim) g.Box(x, y, z, x + 1, y + h, z + 1, c);
                }
        }
        int Top(Rect r, int y, int over, int hc, int axis, int ped, int skin = 0, int kindOf = 0, int back = 1, int slope = 0)
        {
            if (kindOf == 0) kindOf = l.Roof; if (kindOf == 3) { Flat(r, y, over, V(14, 7, 3, 2), 1); return y + V(14, 7, 3, 2); } var R = r.Grow(over); if (kindOf == 2) { for (int s = 0; s < 4; s++) Antefixes(R, s, y); int hip = Roof(R, y, 15, slope); Seal(r, T, y, 15, skin); return hip; }
            int peak = Roof(R, y, axis == 0 ? 10 : 5, slope); int f = axis == 0 ? 0 : 1; Pediment(r, f, y, over, hc, T, ped, l.Order, slope, skin); Pediment(r, f + 2, y, over, hc, T, back, l.Order, slope, skin); Antefixes(R, f == 0 ? 1 : 0, y); Antefixes(R, f == 0 ? 3 : 2, y); Seal(r, T, y, axis == 0 ? 10 : 5, skin); return peak;
        }
        /// <summary>A flat roof with a low wall round it.</summary>
        void Flat(Rect r, int y, int over, int high, int k, bool teeth = false)
        {
            int t = V(5, 3, 1, 1), e = Max(0, over - V(3, 1, 0, 0)); Pave(r.Grow(e), y + 1, V(5, 3, 2, 1), 0); var w = r; Walls(w, y, y + high, t, k == 0 ? StoneSkin : k, 3); int c = V(3, 2, 1, 1); Ring(w, y + high - c, Cornice(c, 1), t); if (teeth) Merlons(w, y + high, V(14, 7, 3, 2), t, k == 0 ? StoneSkin : k);
        }
        void Merlons(Rect r, int y, int h, int t, int k, int mask = 15)
        {
            int w = V(16, 8, 4, 2); byte c = k == 3 ? brick : k > 6 ? wall : stone; for (int s = 0; s < 4; s++) { if ((mask >> s & 1) == 0) continue; var q = r.On(g, s); int len = r.Long(s), n = Max(1, (int)Round((len - w) / (double)(w * 2))); for (int i = 0; i <= n; i++) { int x = i * 2 > n ? len - w - (int)Round((n - i) * (len - w) / (double)n) : (int)Round(i * (len - w) / (double)n); q.Box(x, y, 0, x + w, y + h, t, c); q.Box(x - V(1, 1, 0, 0), y + h, -V(1, 1, 0, 0), x + w + V(1, 1, 0, 0), y + h + V(3, 2, 1, 1), t + V(1, 1, 0, 0), stone2); } }
        }
        /// <summary>The figures on the edge of the front gable (and of the back one).</summary>
        void Edge(Rect r, int y, int over, int h, int axis = 0, bool both = true)
        {
            if (l.Acro < 2 || l.Roof != 1) return; h = Max(V(14, 7, 4, 2), Even(h)); int f = axis == 0 ? 0 : 1, len = r.Long(f), w = Max(2, Even(h * 2 / 5)); for (int s = f; s < 4; s += 2) { if (s != f && !both) break; var q = r.On(g, s); int up = V(3, 2, 1, 1); q = q.At(len / 2, 0, -over); if (Sc == 3 && len < 14) { q.Box(-1, y + Rise(len / 2 + over - 1) + 1, 0, 1, y + Rise(len / 2 + over - 1) + 3, 1, l.Paint > 1 ? gold : stone2); continue; } Acroterion(q, 0, y + Rise(len / 2 + over - 1) + up, 0, h + V(6, 3, 1, 0), true, len / 3); foreach (int m in new[] { -1, 1 }) Acroterion(q, m * (len / 2 + over - w / 2), y + up, 0, h, false, h); }
        }
        /// <summary>What stands before a building, as the menu says; x the middle, z the free line, half how far to the sides.</summary>
        void Yard(int x, int z, int half)
        {
            int k = l.Yard, a1 = V(14, 7, 4, 3); if (k < 2) return; var s2 = new[] { -1, 1 };
            if (k == 2) { Altar(g, x, 0, z - V(14, 7, 4, 2)); foreach (int s in s2) if (half > V(20, 10, 6, 4)) Brazier(g, x + s * (half - a1 / 2), 0, z - V(12, 6, 3, 2), V(24, 12, 6, 3)); }
            else if (k == 3) { foreach (int s in s2) { Banner(g, x + s * (half - V(12, 6, 3, 1)), 0, z - V(8, 4, 2, 1), V(72, 36, 18, 9), s < 0 ? 1 : 0); if (half > V(64, 32, 16, 8)) Lamp(g, x + s * (half - V(38, 19, 10, 5)), 0, z - V(8, 4, 2, 1), V(44, 22, 11, 6)); } }
            else if (k == 4) { int p = x - half + V(10, 5, 3, 2); foreach (int i in new[] { 0, 1, 2 }) { Amphora(g, p, 0, z - V(8, 4, 2, 1) - (i & 1) * V(6, 3, 1, 1), V(18, 9, 4, 2)); p += V(11, 6, 3, 2); } p = x + half - V(12, 6, 3, 1); Jar(g, p, 0, z - V(12, 6, 3, 1), V(20, 10, 5, 3)); p -= V(18, 9, 5, 3); Sack(g, p, 0, z - V(8, 4, 2, 1), V(13, 7, 3, 2)); if (half > V(56, 28, 14, 7)) { p -= V(12, 6, 3, 2); Sack(g, p, 0, z - V(9, 5, 2, 1), V(12, 6, 3, 2)); } }
            else foreach (int s in s2) { Shrub(g, x + s * (half - V(10, 5, 3, 1)), 0, z - V(10, 5, 3, 1), V(44, 22, 11, 6), (seed & 1)); if (half > V(72, 36, 18, 9)) Bench(g, x + s * (half - V(42, 21, 11, 6)), 0, z - V(14, 7, 4, 2), V(30, 15, 7, 4)); }
        }

        // ---- temples ----
        /// <summary>A temple whose columns stand on the edge of st. mode 0: a porch and half columns on the walls, 1: columns all round, 2: only a porch, plain walls. porch: how many bays deep.</summary>
        void Temple(Rect st, int y, int h, int n, int mode, int porch)
        {
            int d = Thick(h, l.Order), e = High(h), o = Out(e, l.Order), t = Max(T, V(10, 5, 2, 1)); var xs = Spots(st.Lx, n, d); double bay = n > 1 ? (st.Lx - d) / (double)(n - 1) : st.Lx; int m = Max(porch + 2, (int)Round((st.Lz - d) / bay) + 1); var zs = Spots(st.Lz, m, d); var sp = Split(e, l.Frieze); int top = y + h + sp[0], th = mode == 1 ? d : Max(d, d / 2 + t);
            int side = mode == 1 ? xs[Min(1, n - 1)] + (d - t) / 2 : mode == 0 ? d / 2 : 0; var c = new Rect(st.X0 + side, st.Z0 + zs[Min(porch, m - 2)] + (mode == 1 ? (d - t) / 2 : d / 2), st.X1 - side, st.Z1 - (mode == 1 ? zs[1] + (d - t) / 2 : side)); int k = l.Skin; Walls(c, y, top, t, k, Shell ? 0 : 2);
            void Line(int s, int from, int to, int clip) { var q = st.On(g, s); var at = (s & 1) == 0 ? xs : zs; for (int i = Max(0, from); i <= to && i < at.Length; i++) Column(q, at[i], y, 0, h, d, l.Order, l.Shaft, clip); }
            if (l.Win > 1) foreach (int s in new[] { 1, 3 }) { var q = c.On(g, s); int w = Even((int)Min(bay * 0.34, V(20, 10, 5, 2))), wh = Min(w * 2, h / 2); for (int j = porch; j + 1 < m; j++) { int zc = st.Z0 + (zs[j] + zs[j + 1] + d) / 2, x = s == 1 ? c.Z1 - zc : zc - c.Z0; if (x > t + w && x < c.Lz - t - w) Window(q, x - w / 2, w, y + h * 2 / 5, wh, t, l.Win); } }
            if (mode == 1) { Line(0, 0, n - 1, 9999); Line(2, 0, n - 1, 9999); Line(1, 1, m - 2, 9999); Line(3, 1, m - 2, 9999); if (porch > 1) foreach (int i in new[] { 1, n - 2 }) Column(st.On(g, 0), xs[i], y, zs[1], h, d, l.Order, l.Shaft); }
            else { Line(0, 0, n - 1, 9999); for (int j = 1; j < porch; j++) { Column(st.On(g, 0), xs[0], y, zs[j], h, d, l.Order, l.Shaft); Column(st.On(g, 0), xs[n - 1], y, zs[j], h, d, l.Order, l.Shaft); if (porch > 2 && n > 5 && j == porch - 1) foreach (int i in new[] { 1, n - 2 }) Column(st.On(g, 0), xs[i], y, zs[j], h, d, l.Order, l.Shaft); } if (mode == 0) { int clip = d / 2 + t - 1; Line(2, 0, n - 1, clip); Line(1, 1, m - 1 - porch, clip); Line(3, porch, m - 2, clip); } else foreach (int s in new[] { 1, 3 }) foreach (int x in new[] { 0, c.Lz - d }) Pilaster(c.On(g, s), x, y, d, h, V(2, 1, 1, 1), l.Order, l.Shaft == 4 ? 1 : l.Shaft); }
            Entab(st, y + h, e, th, l.Order, l.Frieze, 15, null, bay); if (!Shell) Coffers(st.Grow(-Max(1, th - 1)), top, V(4, 2, 1, 1)); int dh = Even(Min(h * 3 / 4, V(88, 44, 22, 11))), dw = Max(V(12, 6, 3, 2), Even(Min(c.Lx / 3, (int)(dh * 0.46)))); Door(c.On(g, 0), c.Lx / 2 - dw / 2, dw, y, dh, t, l.Door);
            if (!Shell && Sc < 2) { var i = c.Grow(-t); Pave(i, y, 1, 1); Cult(i, y, h); }
            Top(st, y + h + e, o, Max(1, sp[2] - 1), 0, l.Ped); Edge(st, y + h + e, o, h / 5);
        }
        /// <summary>The god at the back of his hall.</summary>
        void Cult(Rect r, int y, int h)
        {
            int s = Min(h * 11 / 20, V(72, 36, 0, 0)), w = Even(Max(V(14, 7, 0, 0), s * 9 / 20)), x = r.Mx, z = r.Z1 - w / 2 - V(8, 4, 0, 0); if (r.Lz < 3 * w || r.Lx < 2 * w) return; Mass(new Rect(x - w, z - w / 2 - V(6, 3, 0, 0), x + w, r.Z1), y, y + V(8, 4, 0, 0)); Pedestal(g, x, y + V(8, 4, 0, 0), z, w, V(14, 7, 0, 0)); Statue(g, x, y + V(22, 11, 0, 0), z, s, Pick(31, 2) == 0 ? 2 : 5, white, line, gold); foreach (int q in new[] { -1, 1 }) Brazier(g, x + q * (w + V(10, 5, 0, 0)), y, z - w / 2 - V(10, 5, 0, 0), V(24, 12, 0, 0));
            if (Rooms) { Altar(g, x, y, z - w - V(20, 10, 0, 0)); foreach (int q in new[] { 1, 3 }) { var p = r.On(g, q); int len = r.Lz; for (int i = 1; i < 4; i++) { int a0 = len * i / 4; if (q == 1 ? a0 < w * 2 : len - a0 < w * 2) continue; Pedestal(p, a0, y, V(8, 4, 0, 0), V(12, 6, 0, 0), V(20, 10, 0, 0)); if ((i & 1) == 0) Urn(p, a0, y + V(20, 10, 0, 0), V(8, 4, 0, 0), V(20, 10, 0, 0)); else Statue(p, a0, y + V(20, 10, 0, 0), V(8, 4, 0, 0), V(28, 14, 0, 0), i + q); } } }
        }
        void TempleSite(int mode, int porch)
        {
            int pad = Pad(Thick(H, l.Order)) + V(2, 1, 0, 0), up = l.Base > 2 ? pad : pad + V(2, 1, 1, 1); var st = Site; Base(st.Grow(up), P, 0); Temple(st, P, H, Max(2, N), mode, porch); int z = -up; if (P > Step) { int cw = Max(V(14, 7, 3, 1), Even(Min(W / 9, V(26, 13, 6, 3)))); var r = st.Grow(up); if (l.Base == 2) z -= Run(P); else z -= Steps(r, 0, P, cw, r.Lx - cw, cw, l.Stat > 1 ? l.Stat == 3 ? 2 : 3 : 1); } Yard(0, z - V(6, 3, 2, 1), W / 2);
        }
        void RoundTemple()
        {
            double R = W / 2.0; int d = Thick(H, l.Order), e = High(H), o = Out(e, l.Order), n = Max(4, Even(N)), pad = Pad(d) + V(3, 2, 1, 0), tr = V(6, 3, 1, 1), y = P; double Rc = R - d / 2.0, rw = R - d - Max(V(20, 10, 5, 2), R * 0.13); var sp = Split(e, l.Frieze); byte Slabs(int x, int z) { double q = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)); return (int)(q / V(12, 6, 3, 2)) % 2 == 0 ? stone2 : stone; }
            // steps or a round podium
            On(g.At(0, 0, D / 2), () =>
            {
                if (l.Base <= 2) { int k = Max(1, (int)Round(y / (double)Step)); for (int i = 0; i < k; i++) Round0(0, 0, R + pad + (k - 1 - i) * tr, y * i / k, y * (i + 1) / k, Slabs, stone); }
                else { double Rp = R + pad; Drum(0, 0, Rp, 0, y, V(8, 4, 2, 1), StoneSkin == 3 ? 3 : 1, 0); Round0(0, 0, Rp - 1, y - Fs, y, Slabs, stone3); int hi = V(5, 3, 1, 1); Ringed(0, 0, Rp, y - hi, Cornice(hi, 1), V(6, 3, 2, 1)); if (Sc < 3) Ringed(0, 0, Rp, 0, Sock(), 1); var q = g.At(0, 0, -(int)Rp + V(4, 2, 1, 0)); int sw = Even(Max(V(40, 20, 10, 4), W / 3)), cw = V(12, 6, 3, 1); On(q, () => Steps(new Rect(-sw / 2 - cw, 0, sw / 2 + cw, 8), 0, y, cw, sw + cw, cw, l.Stat > 1 ? 3 : 1)); }
                bool Hole(double an, int j) => true; if (rw > V(24, 12, 6, 3)) { Drum(0, 0, rw, y, y + H + sp[0], T, l.Skin, Shell ? 0 : 2, Hole); int dh = Even(Min(H * 3 / 4, V(64, 32, 16, 8))), dw = Even(Max(V(16, 8, 4, 2), dh * 9 / 20)); int zf = -(int)Round(Sqrt(rw * rw - dw * dw / 4.0)); Door(g.At(0, 0, zf), -dw / 2, dw, y, dh, T + 2, l.Door); if (l.Win > 1) for (int s = 1; s < 4; s++) { int w = V(14, 7, 4, 2), wh = Min(w * 2, H * 2 / 5), zw = (int)Round(Sqrt(rw * rw - w * w / 4.0)); var q = s == 1 ? g.At(-zw, 0, 0, 1) : s == 2 ? g.At(0, 0, zw, 2) : g.At(zw, 0, 0, 3); Window(q, -w / 2, w, y + H * 2 / 5, wh, T + 2, l.Win); } if (!Shell && Sc < 2) { Round0(0, 0, rw - T, y - 1, y, (x, z) => { double q = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)); int k = (int)(q / V(10, 5, 2, 1)); return ((int)(Turn(x + 0.5, z + 0.5) * 24) + k & 1) == 0 ? white : k < 1 ? foot : vein; }, stone); Pedestal(g, 0, y, V(6, 3, 0, 0), V(20, 10, 0, 0), V(16, 8, 0, 0)); Statue(g, 0, y + V(16, 8, 0, 0), V(6, 3, 0, 0), Min(H / 2, V(48, 24, 0, 0)), 2, white, line, gold); } }
                else { Pedestal(g, 0, y, 0, V(20, 10, 5, 2), V(16, 8, 4, 2)); Statue(g, 0, y + V(16, 8, 4, 2), 0, Min(H * 3 / 5, V(56, 28, 14, 7)), 2, white, line, gold); }
                for (int i = 0; i < n; i++) { double an = (i + 0.5) * 2 * PI / n; int x = (int)Round(Rc * Sin(an) - d / 2.0), z = (int)Round(-Rc * Cos(an) - d / 2.0); Column(g, x, y, z, H, d, l.Order, l.Shaft); }
                EntabRound(0, 0, R, y + H, e, Max(d, V(8, 4, 2, 1)), l.Order, l.Frieze); if (!Shell) Round0(0, 0, R - V(2, 1, 1, 0), y + H + sp[0] - V(4, 2, 1, 1), y + H + sp[0], (x, z) => stone, stone);
                int peak; int yr = y + H + e; if (l.Roof == 3 || l.Cover == 3) { Dome(0, 0, yr, R + o - V(6, 3, 1, 0), V(8, 4, 2, 1), 0, l.Roof == 3 ? 2 : 0, true, 0.8); peak = yr + (int)R; while (peak > yr && g.Get(0, peak - 1, 0) == 0) peak--; } else peak = Cone(0, 0, yr, R + o, Num[l.Slope] / (double)Den[l.Slope]); int uh = Even(Max(V(20, 10, 5, 3), H / 4)); if (l.Acro == 3) Statue(g, 0, peak, 0, uh, 3); else if (l.Acro == 4) Bird(g, 0, peak, 0, uh); else { byte c = l.Paint > 1 ? gold : bronze2; if (uh < 8) g.Box(-1, peak, -1, 1, peak + uh, 1, c); else Lathe(g, 0, 0, new[] { peak - 1.0, uh * 0.3, peak + uh * 0.12, uh * 0.3, peak + uh * 0.2, uh * 0.12, peak + uh * 0.3, uh * 0.12, peak + uh * 0.5, uh * 0.3, peak + uh * 0.75, uh * 0.24, peak + uh, uh * 0.04 }, c); }
            });
            Yard(0, D / 2 - (int)R - pad - Run(P) - V(12, 6, 3, 2), W / 3);
        }
        void Pantheon()
        {
            double R = W / 2.0; int d = Thick(H, l.Order), e = High(H), o = Out(e, l.Order), t = Max(V(20, 10, 5, 2), (int)(R / 7.5)), t1 = V(8, 4, 2, 1), t2 = V(6, 3, 2, 1), zc = D - (int)R, y = P; double Ri = R - t; int spring = y + (int)Ri, rim = (int)(R * 0.34), n = Max(4, N), k = l.Skin; var c = g.At(0, 0, zc); byte Circles(int x, int z) { int m = V(20, 10, 5, 3), i = Mod(x + m / 2, m), j = Mod(z + m / 2, m); double q = Sqrt(Sq(i + 0.5 - m / 2.0) + Sq(j + 0.5 - m / 2.0)); bool odd = ((int)Floor((x + m / 2.0) / m) + (int)Floor((z + m / 2.0) / m) & 1) != 0; if (Sc < 2 && (i == 0 || j == 0)) return stone3; return odd ? (q < m * 0.36 ? vein : white) : Max(Abs(i + 0.5 - m / 2.0), Abs(j + 0.5 - m / 2.0)) < m * 0.32 ? foot : line; }
            // the round hall: two shells, niches between them
            int pw = Even(Min((int)(W * 0.78), W - V(24, 12, 6, 2))); double niche = 0.034, nh = Ri * 0.52; bool Alcove(double an, int j) { double f = an * 8, q = Abs(f - Round(f)) / 8; int i = Mod((int)Round(f), 8); if (i == 4) return false; if (q > niche * (i % 2 == 0 ? 0.9 : 1)) return false; return j < y + nh || i % 2 == 0 && Sq(q / niche / 0.9) + Sq((j - y - nh) / (niche * 0.9 * 2 * PI * Ri)) < 1; }
            On(c, () =>
            {
                Drum(0, 0, R, 0, spring + rim, t1, k, 0, null); if (!Shell) { Drum(0, 0, Ri + t2, y, spring + 1, t2, 1, 0, (an, j) => !Alcove(an, j)); for (int i = 0; i < 8; i++) if (i != 4) { double a0 = i / 8.0 * 2 * PI - PI; foreach (int s in new[] { -1, 1 }) { double q = a0 + s * niche * 2 * PI; for (double r = Ri + 1; r < R - t1 + 1; r += 0.5) g.Box((int)Floor(r * Sin(q)), y, (int)Floor(-r * Cos(q)), (int)Floor(r * Sin(q)) + 1, spring, (int)Floor(-r * Cos(q)) + 1, stone); } } }
                Round0(0, 0, R + V(6, 3, 1, 1), 0, Max(1, y / 2), (x, z) => stone2, stone); Round0(0, 0, R - 1, Max(0, y - Fs), y, Circles, stone3); int hi = V(6, 3, 2, 1); foreach (int j in new[] { spring - (int)(R * 0.42), spring, spring + rim }) Ringed(0, 0, R, j - hi, Cornice(hi, 3), 1);
                if (Sc < 2 && k == 3) { int m = 12; double w = 2 * PI * R / m; for (int x = (int)-R; x < R; x++) for (int z = (int)-R; z < R; z++) { double q = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)); if (q >= R || q < R - 1) continue; double u = Turn(x + 0.5, z + 0.5) * m; u = (u - Floor(u) - 0.5) * w; for (int b = 0; b < 2; b++) { int y0 = b == 0 ? spring - (int)(R * 0.42) : spring; double rr = b == 0 ? w * 0.4 : w * 0.3; for (int j = y0; j < y0 + rr; j++) { double v = Sqrt(u * u + Sq(j + 0.5 - y0)); if (v < rr && v > rr - V(7, 4, 0, 0)) g.Set(x, j, z, Sc == 0 && Mod((int)(Atan2(j - y0, u) * rr / 3), 2) == 0 ? brick2 : brick3); } } } }
                Dome(0, 0, spring, R, t, Ri * 0.2, V(5, 5, 4, 3), true, 1, rim);
                if (!Shell && Sc < 2) { // columns before the niches, the order of the wall and the band above it
                    int h = (int)(nh * 0.94), dd = Thick(h, 4); for (int i = 0; i < 8; i++) if (i != 4) foreach (int s in new[] { -1, 1 }) { double q = i / 8.0 * 2 * PI - PI + s * niche * 0.36 * 2 * PI; if (i % 2 == 0 && i != 4) q = i / 8.0 * 2 * PI - PI + s * niche * 1.25 * 2 * PI; double r = i % 2 == 0 ? Ri - dd * 0.6 : Ri + dd * 0.2; Column(g, (int)Round(r * Sin(q) - dd / 2.0), y, (int)Round(-r * Cos(q) - dd / 2.0), h, dd, 4, 4); } Statue(g.At(0, 0, (int)Ri + (t - t1 - t2) / 2 + 2, 0), 0, y + V(16, 8, 0, 0), 0, V(48, 24, 0, 0), 5, white, line, gold); Pedestal(g, 0, y, (int)Ri + (t - t1 - t2) / 2 + 2, V(16, 8, 0, 0), V(16, 8, 0, 0));
                    for (int x = (int)-Ri - 2; x < Ri + 2; x++) for (int z = (int)-Ri - 2; z < Ri + 2; z++) { double q = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)); if (q < Ri - V(3, 2, 0, 0) || q > Ri + 1) continue; double an = Turn(x + 0.5, z + 0.5), f = an * 64; bool door = Abs(an - 0.5) < 0.03; if (!door || y + nh * 1.2 < spring) { int j = y + (int)(nh * (door ? 1.32 : 1.0)); if (!Alcove(an, j)) g.Box(x, j, z, x + 1, j + V(6, 3, 0, 0), z + 1, stone2); g.Box(x, spring - V(6, 3, 0, 0), z, x + 1, spring, z + 1, stone2); if (q > Ri) for (int v = y + (int)(nh * 1.1); v < spring - V(6, 3, 0, 0); v++) if (Abs(f - Floor(f) - 0.5) < 0.34) g.Set(x, v, z, ((int)Floor(f) & 1) == 0 ? vein : foot); } }
                }
            });
            // the block between hall and porch, and the porch
            int zb = zc - (int)Sqrt(R * R - pw * pw / 4.0) + V(6, 3, 2, 1), z1 = Min(zb, zc - (int)Ri + V(4, 2, 1, 1)); int front = Max(V(56, 28, 14, 7), zc - (int)R - V(16, 8, 4, 2)); var st = new Rect(-pw / 2, 0, pw / 2, front); int up = Pad(d) + V(4, 2, 1, 1); int yt = y + H + e; var link = new Rect(-pw / 2 + d / 2, front - d / 2, pw / 2 - d / 2, Max(front + 2, zb)); Walls(link, 0, yt + V(28, 14, 7, 4), T, k, 0, 11); foreach (int s in new[] { 1, 3 }) if (link.Lz > V(20, 10, 5, 3)) { }
            Base(new Rect(st.X0 - up, -up, st.X1 + up, zc - (int)Ri + 2), y, 0); var xs = Spots(pw, n, d); double bay = (pw - d) / (double)(n - 1); int rows = Max(1, (int)Round((front - d) / (bay * 1.05))); var zs = Spots(front, rows + 1, d); for (int j = 0; j < rows; j++) for (int i = 0; i < n; i++) if (j == 0 || i == 0 || i == n - 1 || n >= 8 && (i == 2 || i == n - 3)) Column(st.On(g, 0), xs[i], y, zs[j], H, d, l.Order, l.Shaft);
            foreach (int i in new[] { 0, n - 1, n >= 8 ? 2 : 0, n >= 8 ? n - 3 : n - 1 }) Pilaster(link.On(g, 0), xs[i] - d / 2, y, d, H, V(2, 1, 1, 1), l.Order, l.Shaft == 4 ? 1 : l.Shaft); Entab(st, y + H, e, d, l.Order, l.Frieze, 11, null, bay); var sp = Split(e, l.Frieze); if (!Shell) Coffers(new Rect(st.X0 + d - 1, d - 1, st.X1 - d + 1, link.Z0 + 1), y + H + sp[0], V(4, 2, 1, 1)); int dh = Even(H * 4 / 5), dw = Even(dh / 2), deep = zc - (int)Ri + t2 - link.Z0; var dq = link.On(g, 0); int mx = link.Lx / 2;
            // the passage with the great door
            Mass(new Rect(-dw / 2 - T, link.Z0, dw / 2 + T, link.Z0 + deep), y, y + dh + T + V(10, 5, 2, 1), 1, false, false); dq.Box(mx - dw / 2, y, -1, mx + dw / 2, y + dh, deep + V(6, 3, 2, 1), 0); Door(dq, mx - dw / 2, dw, y, dh, T, l.Door); Pave(new Rect(-dw / 2, link.Z0, dw / 2, link.Z0 + deep + 1), y, 1, 1); foreach (int s in new[] { -1, 1 }) { int w = Even((int)(bay * 1.1)); int cx = (int)Round(s * bay * (n >= 8 ? 2.5 : 1.6)); if (n < 6 || Abs(cx) + w / 2 > link.Lx / 2 - T) continue; dq.Box(mx + cx - w / 2, y + V(10, 5, 2, 1), 0, mx + cx + w / 2, y + H * 3 / 4, T - 1, 0); if (l.Stat > 1) { Pedestal(dq, mx + cx, y, 0, V(16, 8, 4, 2), V(14, 7, 3, 2)); Statue(dq, mx + cx, y + V(14, 7, 3, 2), 0, Min(H / 2, V(56, 28, 14, 7)), s < 0 ? 1 : 0); } }
            var body = new Rect(st.X0, 0, st.X1, link.Z1); Frame(new Rect(link.X0, link.Z0, link.X1, Max(link.Z0 + 2 * T, link.Z1)), yt, yt + 1, T, stone2); int back = Max(link.Z0 + T, zb); Roof(new Rect(st.X0 - o, -o, st.X1 + o, link.Z0 + 1), yt, 10); Pediment(st, 0, yt, o, Max(1, sp[2] - 1), T, l.Ped, l.Order); Antefixes(new Rect(st.X0 - o, -o, st.X1 + o, link.Z0), 1, yt); Antefixes(new Rect(st.X0 - o, -o, st.X1 + o, link.Z0), 3, yt);
            // the block rises above the porch with a second gable
            int y2 = yt + Rise(pw / 2 + o) - Rise(link.Lx / 2); int hb = Max(V(20, 10, 5, 3), V(28, 14, 7, 4)); Entab(link, yt + hb - V(8, 4, 2, 1), V(8, 4, 2, 1), T, 1, 1, 11); Roof(new Rect(link.X0 - V(3, 2, 1, 1), link.Z0 - V(3, 2, 1, 1), link.X1 + V(3, 2, 1, 1), link.Z1), yt + hb, 10, 0, (x, z) => Sqrt(Sq(x + 0.5) + Sq(z + 0.5 - zc)) >= R - 1); Pediment(link, 0, yt + hb, V(3, 2, 1, 1), V(4, 2, 1, 1), T, 1, 1); Edge(st, yt, o, H / 5, 0, false); if (y > Step) { } Yard(0, -up - Run(P) * V(6, 3, 1, 1) / Max(1, Tread) - V(8, 4, 2, 1), W / 2);
        }
        void Fanum()
        {
            int c = Even((int)(W * 0.48)), o = V(8, 4, 2, 1), t = T, pl = V(14, 7, 3, 2), y = P, d = Thick(H - pl, l.Order); var r = Site; var cell = new Rect(-c / 2, D / 2 - c / 2, c / 2, D / 2 + c / 2); Base(r.Grow(V(3, 2, 1, 0)), y, 0); int n = Max(2, N); var xs = Spots(W, n, d); var zs = Spots(D, n, d); int gap = (n - 1) / 2; double bay = (W - d) / (double)(n - 1);
            // a low wall with columns on it, open in the middle of the front
            for (int s = 0; s < 4; s++) { var q = r.On(g, s); int len = r.Long(s); var at = (s & 1) == 0 ? xs : zs; int a0 = s == 0 ? at[gap] + d : len / 2, a1 = s == 0 ? at[n - 1 - gap] : len / 2; if (s == 0 && (n & 1) == 1) { a0 = at[gap - 1] + d; a1 = at[gap + 1]; } Wall(q, 0, a0, y, y + pl, V(8, 4, 2, 1), l.Skin == 8 ? 7 : l.Skin, 0); Wall(q, a1, len, y, y + pl, V(8, 4, 2, 1), l.Skin == 8 ? 7 : l.Skin, 0); q.Box(-1, y + pl - 1, -1, a0, y + pl, V(9, 5, 2, 1), foot); q.Box(a1, y + pl - 1, -1, len + 1, y + pl, V(9, 5, 2, 1), foot); for (int i = 0; i < n; i++) { bool low = s == 0 && at[i] + d > a0 && at[i] < a1; if (i < n - 1 && !low) Column(q, at[i], y + pl, V(0, 0, 0, 0), H - pl, d, l.Order, l.Shaft); if (s == 0 && (i == gap || i == n - 1 - gap) && (n & 1) == 0) { } } }
            int bh = V(8, 4, 2, 1); Ring(r, y + H, new List<Row> { new Row(0, wood[1]) }, d); for (int i = 1; i < bh; i++) Ring(r, y + H + i, new List<Row> { new Row(i == bh - 1 ? 1 : 0, wood[1]) }, d); int top = y + H + bh, high = Max((int)(H * 2.3), H + bh + Rise((W - c) / 2 + o) + V(44, 22, 11, 6)); Walls(cell, y, y + high, t, l.Skin, Shell ? 0 : 2); var R = r.Grow(o); Roof(R, top, 15, 0, (x, z) => !cell.Has(x, z)); for (int s = 0; s < 4; s++) Antefixes(R, s, top);
            for (int s = 0; s < 4; s++) { var q = cell.On(g, s); int w = V(12, 6, 3, 2), wh = V(18, 9, 5, 2), wy = y + high - V(34, 17, 8, 4); foreach (int f in new[] { 1, 3 }) if (l.Win > 1) Window(q, c * f / 4 - w / 2, w, wy, wh, t, l.Win); Ring(cell, y + high - V(4, 2, 1, 1), Cornice(V(4, 2, 1, 1), 2), t); } int dh = Even(Min(H, V(52, 26, 13, 7))), dw = Even(Max(V(20, 10, 5, 2), dh * 2 / 5)); Door(cell.On(g, 0), c / 2 - dw / 2, dw, y, dh, t, l.Door); int peak = Top(cell, y + high, V(6, 3, 2, 1), V(3, 2, 1, 1), 0, 1, 0, a["roof"] > 0 ? 0 : 2); g.Box(-V(2, 1, 1, 1), peak, D / 2 - V(2, 1, 1, 1), V(2, 1, 1, 1), peak + V(10, 5, 3, 2), D / 2 + V(2, 1, 1, 1), clay2); if (!Shell && Sc < 2) { var i = cell.Grow(-t); Pave(i, y, 1, 2); Cult(i, y, H * 5 / 4); Coffers(i, y + high - V(4, 2, 1, 1), V(4, 2, 1, 1)); } Yard(0, -V(8, 4, 2, 1), W / 2);
        }
        void Shrine()
        {
            var r = Site; int y = P, d = Thick(H, l.Order), e = High(H), o = Out(e, l.Order), t = V(6, 3, 2, 1), pad = Pad(d) + V(2, 1, 0, 0), n = Max(2, N); Mass(r.Grow(pad), 0, y, StoneSkin); var c = new Rect(r.X0 + d / 2, d + V(6, 3, 1, 1), r.X1 - d / 2, D); Walls(c, y, y + H, t, l.Skin, 0, 14); Wall(c.On(g, 0), 0, c.Lx, y, y + H, c.Lz - t, l.Skin, 0); g.Box(c.X0 + t, y, c.Z0 + 1, c.X1 - t, y + H, c.Z1 - t, stone); int nw = Even(Min(c.Lx - 2 * d - V(8, 4, 2, 0), H * 9 / 20)), ys = y + V(10, 5, 2, 1) + H * 9 / 20;
            var q = c.On(g, 0); Arch(q, c.Lx / 2 - nw / 2, nw, y + V(10, 5, 2, 1), ys, 0, Max(2, c.Lz - t - V(4, 2, 1, 0)), V(4, 2, 1, 1), V(1, 1, 0, 0), 2); int s0 = y + V(10, 5, 2, 1); Statue(q, c.Lx / 2, s0, Max(1, (c.Lz - t) / 2), Min(ys + nw / 2 - s0 - V(4, 2, 1, 1), V(40, 20, 10, 6)), Pick(3, 2) == 0 ? 2 : 4); var xs = Spots(W, n, d); foreach (int x in xs) Column(r.On(g, 0), x, y, 0, H, d, l.Order, l.Shaft); foreach (int s in new[] { 1, 3 }) foreach (int x in new[] { 0, c.Lz - d }) Pilaster(c.On(g, s), x, y, d, H, V(2, 1, 1, 1), l.Order, l.Shaft == 4 ? 1 : l.Shaft); Entab(r, y + H, e, Max(d, d / 2 + t), l.Order, l.Frieze); Coffers(r.Grow(-d + 1), y + H + Split(e, l.Frieze)[0], V(3, 2, 1, 1)); Top(r, y + H + e, o, Max(1, Split(e, l.Frieze)[2] - 1), 0, l.Ped); Edge(r, y + H + e, o, H / 4); Yard(0, -pad - V(6, 3, 1, 1), W / 2 + V(10, 5, 3, 2));
        }

        // ---- walls, walks, courts and storeys ----
        Func<int, int, bool> only;
        void Half(Func<int, int, bool> f, Action draw) { var old = only; only = f; draw(); only = old; }
        void Strip(Pen q, int i, int y0, int y1, int k, int len, int t)
        {
            if (y1 <= y0) return; if (t > 1) q.Box(i, y0, 1, i + 1, y1, t, i > 0 && i < len - 1 ? Core(k) : k == 4 || k < 3 || k == 5 || k == 6 ? stone : Core(k)); byte old = 0; int from = y0; for (int j = y0; j <= y1; j++) { byte c = j < y1 ? Skin(k, i, j, len, 9999, out _) : (byte)0; if (j > y0 && c != old) { q.Box(i, from, 0, i + 1, j, 1, old); from = j; } old = c; }
        }
        /// <summary>The wall that closes the space under a roof on this side of r.</summary>
        void Under(Rect r, int side, Rect roof, int y, int mask, int t, int k, int slope = 0)
        {
            if (k == 8) k = 7; int len = r.Long(side); var q = r.On(g, side); for (int i = 0; i < len; i++) { int x = side == 0 ? r.X0 + i : side == 1 ? r.X0 : side == 2 ? r.X1 - 1 - i : r.X1 - 1, z = side == 0 ? r.Z0 : side == 1 ? r.Z1 - 1 - i : side == 2 ? r.Z1 - 1 : r.Z0 + i; Strip(q, i, y - 1, Over(roof, y, mask, x, z, slope) - Slab0 + 1, k, len, t); }
        }
        /// <summary>A roof that falls to one side of r, its ends closed by walls of the skin k. Returns its height at the wall behind it.</summary>
        int Lean(Rect r, int y, int side, int over, int t, int k, int slope = 0)
        {
            int e = k == 0 ? 0 : V(3, 2, 1, 1); int[] f = { e, e, e, e }; f[side] = over; f[(side + 2) & 3] = 0; var R = r.Grow(f[0], f[1], f[2], f[3]); if (k > 0) foreach (int s in new[] { (side + 1) & 3, (side + 3) & 3 }) Under(r, s, R, y, 1 << side, t, k, slope); Antefixes(R, side, y); int peak = Roof(R, y, 1 << side, slope); Seal(r, T, y, 1 << side, k); return peak;
        }
        /// <summary>A cornice right under the height y. Returns how far it stands out.</summary>
        int Eave(Rect r, int y, int h, int t, int mask = 15) { var c = Cornice(h, l.Order); Ring(r, y - h, c, t, mask); return c.Count == 0 ? 0 : c[c.Count - 1].P; }
        void Line(Rect r, int s, int y, int h, int n, int from = 0, int to = 999, int order = 0, int shaft = 0)
        {
            if (order == 0) order = l.Order; if (shaft == 0) shaft = l.Shaft; int d = Thick(h, order); var at = Spots(r.Long(s), n, d); var q = r.On(g, s); for (int i = from; i < n && i <= to; i++) Column(q, at[i], y, 0, h, d, order, shaft);
        }
        /// <summary>A covered walk over r with n columns on one side and a lean-to roof. Returns the height of the roof at the wall.</summary>
        int Walk(Rect r, int side, int y, int h, int n, int k = 7, int frieze = 1)
        {
            int e = High(h), d = Thick(h, l.Order), o = Out(e, l.Order), t = Max(d, V(6, 3, 1, 1)); int s1 = (side + 1) & 3, s2 = (side + 3) & 3; Line(r, side, y, h, n); Entab(r, y + h, e, t, l.Order, frieze, 1 << side | 1 << s1 | 1 << s2, null, 0, 1 << side); return Lean(r, y + h + e, side, o, t, k);
        }
        void RingIn(Rect c, int y, List<Row> rows, int t, int mask)
        {
            for (int s = 0; s < 4; s++) { if ((mask >> s & 1) == 0) continue; var q = c.On(g, s); int len = c.Long(s), a0 = (mask >> ((s + 1) & 3) & 1) != 0 ? -t : 0, a1 = (mask >> ((s + 3) & 3) & 1) != 0 ? len + t : len; for (int i = 0; i < rows.Count; i++) { var r = rows[i]; if (r.T == 0) { q.Box(a0, y + i, -t, a1, y + i + 1, r.P, r.C); continue; } q.Box(a0, y + i, -t, a1, y + i + 1, r.Q, r.C2 != 0 ? r.C2 : r.C); for (int x = 0; x < len; x++) if (Tooth(x, len, r)) q.Box(x, y + i, 0, x + 1, y + i + 1, r.P, r.C); } }
        }
        /// <summary>A court c: columns round it carry a roof that falls inwards from the walls w away; mask: its sides that have such a walk. Returns the height of the roof at the walls.</summary>
        int Court(Rect c, int w, int y, int h, int nx, int nz, int mask = 15, int frieze = 1, Func<int, int, bool> where = null, bool roofed = true)
        {
            int d = Thick(h, l.Order), e = High(h), o = Out(e, l.Order); var at = c.Grow(d); for (int s = 0; s < 4; s++) if ((mask >> s & 1) != 0) { int n = (s & 1) == 0 ? nx : nz; Line(at, s, y, h, n, 0, (mask >> ((s + 3) & 3) & 1) != 0 ? n - 2 : n); }
            var sp = Split(e, frieze); var rows = Beam(sp[0], l.Order); byte fr = l.Paint == 2 ? blue : stone; for (int i = 0; i < sp[1]; i++) rows.Add(new Row(0, fr)); rows.AddRange(Cornice(sp[2], l.Order)); RingIn(c, y + h, rows, d, mask);
            if (frieze > 2) for (int s = 0; s < 4; s++) if ((mask >> s & 1) != 0) { var q = c.On(g, s); Ornament(c.Long(s), y + h + sp[0], sp[1], frieze, "", 0, (x, j, p, b) => { if (p > 0) q.Box(x, j, 0, x + 1, j + 1, p, b); else q.Set(x, j, -1, b); }); }
            if (roofed) RoofIn(c.Grow(w), c.Grow(-o), y + h + e, 0, where); return y + h + e + Rise(w + o - 1);
        }
        /// <summary>A roof over the ring between R and a court, falling to both sides.</summary>
        int RoofRing(Rect R, int y, params Rect[] holes)
        {
            int peak = y; for (int x = R.X0; x < R.X1; x++) for (int z = R.Z0; z < R.Z1; z++)
                {
                    if (only != null && !only(x, z)) continue; int e1 = int.MaxValue, s1 = 0, sec = int.MaxValue, e2 = int.MaxValue, s2 = 0; for (int s = 0; s < 4; s++) { int q = R.Up(s, x, z); if (q < e1) { sec = e1; e1 = q; s1 = s; } else if (q < sec) sec = q; } foreach (var hole in holes) { int e3 = -1, s3 = 0; for (int s = 0; s < 4; s++) { int q = -1 - hole.Up(s, x, z); if (q > e3) { e3 = q; s3 = s; } } if (e3 < e2) { e2 = e3; s2 = s3; } } if (e2 < 0) continue;
                    int e = Min(e1, e2), side = e1 < e2 ? s1 : s2; bool top = Abs(e1 - e2) <= V(2, 1, 1, 0) || e1 < e2 && sec - e1 <= V(1, 1, 0, 0) && e > V(6, 3, 1, 1); Cover(x, z, y + Rise(Max(0, e - 1)), y + Rise(e), e, (side & 1) == 0 ? x - R.Mx : z - R.Mz, top); peak = Max(peak, y + Rise(e));
                }
            return peak;
        }
        /// <summary>A round-topped window through a round wall; an: where on the circle, see Turn.</summary>
        void Slot(double cx, double cz, double R, int t, double an, int w, int y0, int h, bool open = false)
        {
            double hw = w / 2.0; int ys = y0 + h - (int)Ceiling(hw), e = V(3, 2, 1, 0);
            for (int x = (int)Floor(cx - R); x < cx + R; x++) for (int z = (int)Floor(cz - R); z < cz + R; z++)
                {
                    double u = x + 0.5 - cx, v = z + 0.5 - cz, d = Sqrt(u * u + v * v); if (d >= R || d < R - t) continue; double q = Turn(u, v) - an; q -= Round(q); double s = q * 2 * PI * R; if (Abs(s) >= hw + e) continue;
                    for (int y = y0 - V(3, 2, 1, 0); y < y0 + h + e; y++) { double j = y + 0.5 - ys; bool inn = Abs(s) < hw && y >= y0 && (j < 0 || s * s + j * j < hw * hw); if (inn) { bool lay = d >= R - V(5, 3, 2, 1) && d < R - V(5, 3, 2, 1) + 1.42; int px = Max(2, (int)Round(w / Vd(5, 3.4, 9, 9))); double pu = (s + hw) / w * px; byte c = open || !lay ? (byte)0 : Sc < 2 && (Abs(s) > hw - 1.3 || Abs(pu - Round(pu)) * w / px < 0.62 || (y - y0) % V(6, 4, 9, 9) == 0 || j > 0 && s * s + j * j > Sq(hw - 1.3)) ? lead : glass; g.Set(x, y, z, c); } else if (d >= R - 1.2 && e > 0 && (j < 0 || Sqrt(s * s + j * j) < hw + e)) g.Set(x, y, z, stone2); }
                }
        }
        /// <summary>The middle of bay i of n; both halves mirror each other.</summary>
        static int Mid(int len, int n, int i, int inset = 0) { int j = Min(i, n - 1 - i), c = (int)Round(inset + (len - 2.0 * inset) * (j + 0.5) / n); return i * 2 == n - 1 ? len / 2 : i == j ? c : len - c; }
        /// <summary>The openings of one storey of a wall. what(bay): 0 none, 1 window, 2 door, 3 shop with a straight lintel, 4 arched shop, 5 small high window, 6 blind arch, 7 niche with a statue, 8 open arch, 9 door with a window over it.</summary>
        void Bays(Rect r, int s, int y, int h, int t, int n, Func<int, int> what, int inset = 0)
        {
            var q = r.On(g, s); int len = r.Long(s); double bw = (len - 2.0 * inset) / n; for (int i = 0; i < n; i++)
            {
                int k = what(i), c = Mid(len, n, i, inset); if (k <= 0) continue; int ww = Even(Max(2, (int)Min(bw * 0.5, V(18, 9, 4, 2)))), wh = Max(2, Min(h * 46 / 100, V(32, 16, 8, 4))), dh = Min(h * 8 / 10, V(46, 23, 12, 6)), dw = Even(Max(2, (int)Min(bw * 0.7, Max(V(18, 9, 4, 2), dh * 0.46)))); if (l.Win == 3 || l.Win == 6) wh = Min(wh, V(24, 12, 6, 3));
                if (k == 1) Window(q, c - ww / 2, ww, y + Max(h * 32 / 100, 0), wh, t, l.Win); else if (k == 5) { int w = Even(Max(2, ww * 3 / 4)); if (l.Win > 1) Window(q, c - w / 2, w, y + h * 62 / 100, Max(1, Min(h / 4, w)), t, l.Win == 5 ? 5 : 4); }
                else if (k == 2 || k == 9) { Door(q, c - dw / 2, dw, y, k == 9 ? Min(dh, h * 6 / 10) : dh, t, l.Door, l.Skin == 9 ? 2 : l.Win == 2 && k == 2 ? 1 : 0); if (k == 9) Window(q, c - ww / 2, ww, y + h * 6 / 10 + V(14, 7, 3, 2), Max(1, h / 5), t, 4); }
                else if (k == 3 || k == 4) Shop(q, c, (int)(bw * 0.74), y, h, t, k == 4, i); else { int w = Even((int)(bw * (k == 8 ? 0.64 : 0.5))), ys = Min(y + h * 62 / 100, y + h - w / 2 - V(8, 4, 2, 1)); int y0 = k == 8 ? y : y + V(10, 5, 2, 1), dep = k == 8 ? t : Max(1, t * 6 / 10); if (w < 2 || ys <= y0) continue; Arch(q, c - w / 2, w, y0, ys, 0, dep, V(4, 2, 1, 1), V(1, 1, 0, 0), l.Skin == 3 ? 3 : 1); if (k != 8 && dep < t) Behind(q, c - w / 2, w, y0, ys, dep, k == 7 ? 7 : l.Skin == 4 ? 3 : l.Skin); if (k == 7) Statue(q, c, y0, Max(1, dep / 2), Min(ys + w / 2 - y0 - V(4, 2, 1, 1), V(38, 19, 9, 5)), Pick(i + 41, 6)); }
            }
        }
        /// <summary>What is seen at the back of a blind arch.</summary>
        void Behind(Pen q, int x0, int w, int y0, int ys, int z, int k) { if (k == 8) k = 7; double hw = w / 2.0; for (int s = x0; s < x0 + w; s++) for (int y = y0; y < ys + hw; y++) { double u = s + 0.5 - x0 - hw, v = y + 0.5 - ys; if (v < 0 || u * u + v * v < hw * hw) q.Set(s, y, z, Skin(k, s, y, 1 << 20, 9999, out _)); } }
        /// <summary>The open front of a shop w wide: a counter with jars let into it, a way in beside it, goods.</summary>
        void Shop(Pen q, int c, int w, int y, int h, int t, bool round, int i)
        {
            w = Even(Max(V(20, 10, 5, 3), w)); int x0 = c - w / 2, top = y + h * 72 / 100; if (round) { int ys = Min(y + h * 58 / 100, y + h - w / 2 - V(7, 4, 2, 1)); top = ys; Arch(q, x0, w, y, ys, 0, t, V(5, 3, 1, 1), V(1, 1, 0, 0), l.Skin == 3 ? 3 : 1); } else { q.Box(x0, y, -1, x0 + w, top, t, 0); q.Box(x0 - V(4, 2, 1, 0), top, -V(1, 1, 0, 0), x0 + w + V(4, 2, 1, 0), top + V(6, 3, 1, 1), t, wood[1]); if (Sc == 0) q.Box(x0 - 4, top + 3, -1, x0 + w + 4, top + 4, 0, wood[2]); }
            q.Box(x0, y - 1, 0, x0 + w, y, t, stone2); if (Sc == 3) { q.Box(x0, y, t, x0 + w, top, t + 1, black); q.Box(x0, y, 0, x0 + Max(1, w * 6 / 10), y + 2, 1, foot); return; } bool left = (i & 1) == 0; int way = Min(w * 4 / 10, V(18, 9, 4, 2)), cw = w - way, cx = left ? x0 + way : x0, hi = V(15, 8, 4, 2), dp = Min(t + V(4, 2, 1, 0), V(12, 6, 3, 1));
            q.Box(cx, y, 0, cx + cw, y + hi - V(2, 1, 1, 1), dp, foot); if (Sc < 2) { for (int x = 0; x < cw; x += V(12, 6, 3, 2)) q.Box(cx + x, y + 1, 0, cx + Min(cw, x + V(2, 1, 1, 1)), y + hi - V(2, 1, 1, 1), 1, line); } q.Box(cx, y + hi - V(2, 1, 1, 1), -V(1, 1, 0, 0), cx + cw, y + hi, dp + V(1, 0, 0, 0), stone2);
            int n = Max(1, cw / V(14, 7, 4, 3)); for (int j = 0; j < n; j++) { int jx = cx + cw * (2 * j + 1) / (2 * n), jz = dp / 2; if (Sc < 2 && (j + i) % 3 != 2) { q.Fill(jx - Vd(4, 2, 1, 1), y + hi - 2, jz - Vd(4, 2, 1, 1), jx + Vd(4, 2, 1, 1), y + hi + 1, jz + Vd(4, 2, 1, 1), (a0, b0, c0) => { double d = Sqrt(Sq(a0 - jx) + Sq(c0 - jz)); return d > Vd(4, 2, 1, 1) ? 0 : b0 > y + hi ? d > Vd(2.6, 1.2, 1, 1) ? clay : 0 : d > Vd(2.6, 1.2, 1, 1) ? clay : black; }); } else Amphora(q, jx, y + hi, jz, V(12, 6, 3, 2), (j & 1) == 0 ? clay : stone2); }
            if (Sc < 2 && round == false && l.Yard != 2) { int len = V(16, 8, 0, 0); for (int z = 0; z < len; z++) for (int x = x0; x < x0 + w; x++) q.Box(x, top - V(2, 1, 0, 0) - z / 2, -z - 1, x + 1, top - V(1, 0, 0, 0) - z / 2 + V(0, 1, 0, 0), -z, Mod((x - c + 64 * V(12, 6, 1, 1)) / V(6, 3, 1, 1), 2) == 0 ? foot : linen); }
        }
        /// <summary>Stairs along a side of the room r from the floor y0 to the floor y1, with a hole above them and a rail round it.</summary>
        void Stairs(Rect r, int side, int y0, int y1)
        {
            if (Sc > 1 || Shell) return; int n = Max(2, (y1 - y0 + Step - 1) / Step), w = V(16, 8, 0, 0), len = r.Long(side), tr = Min(Tread, (len - V(18, 9, 0, 0)) / n), gap = V(38, 19, 0, 0); if (tr < V(2, 1, 0, 0) || r.Long(side + 1) < w * 2) return; var q = r.On(g, side); int hole = n * tr;
            for (int i = 0; i < n; i++) { int y = y0 + (y1 - y0) * (i + 1) / n, x = i * tr; if (y > y1 - Fs - gap) hole = Min(hole, x); q.Box(x, Max(y0, y - 3 * Step), 0, x + tr, y - 1, w, wood[1]); q.Box(x, y - 1, 0, x + tr, y, w, plank[0]); }
            q.Box(hole, y1 - Fs - V(6, 3, 0, 0), 0, n * tr, y1, w, 0); for (int i = 0; i < n; i++) { int y = y0 + (y1 - y0) * (i + 1) / n, x = i * tr; if (y > y1 - Fs - V(6, 3, 0, 0) - 1) { q.Box(x, Max(y0, y - 3 * Step), 0, x + tr, y - 1, w, wood[1]); q.Box(x, y - 1, 0, x + tr, y, w, plank[0]); } }
            int rail = V(14, 7, 0, 0), p = V(2, 1, 0, 0); for (int x = hole - p; x <= n * tr - p; x += V(8, 4, 0, 0)) q.Box(x, y1, w, x + p, y1 + rail, w + p, wood[1]); q.Box(hole - p, y1 + rail, w, n * tr, y1 + rail + p, w + p, wood[0]); q.Box(hole - p, y1, 0, hole, y1 + rail, p, wood[1]); q.Box(hole - p, y1 + rail, 0, hole, y1 + rail + p, w + p, wood[0]);
        }

        // ---- what stands in the rooms ----
        void Couch(Pen q, int x, int y, int z) { if (Sc > 1) return; int w = V(30, 15, 0, 0), d = V(14, 7, 0, 0); foreach (int s in new[] { x, x + w - V(3, 2, 0, 0) }) foreach (int e in new[] { z, z + d - V(3, 2, 0, 0) }) q.Box(s, y, e, s + V(3, 2, 0, 0), y + V(6, 3, 0, 0), e + V(3, 2, 0, 0), bronze2); q.Box(x, y + V(4, 2, 0, 0), z, x + w, y + V(6, 3, 0, 0), z + d, wood[0]); q.Box(x + V(1, 0, 0, 0), y + V(6, 3, 0, 0), z, x + w - V(1, 0, 0, 0), y + V(9, 5, 0, 0), z + d, foot); q.Box(x, y + V(6, 3, 0, 0), z, x + V(2, 1, 0, 0), y + V(14, 7, 0, 0), z + d, wood[0]); q.Box(x + V(2, 1, 0, 0), y + V(9, 5, 0, 0), z + V(2, 1, 0, 0), x + V(7, 4, 0, 0), y + V(12, 6, 0, 0), z + d - V(2, 1, 0, 0), line); }
        void Table(Pen q, int x, int y, int z, int w, int d) { if (Sc > 1) return; int h = V(12, 6, 0, 0), b = V(2, 1, 0, 0); foreach (int s in new[] { x, x + w - b }) foreach (int e in new[] { z, z + d - b }) q.Box(s, y, e, s + b, y + h, e + b, wood[1]); q.Box(x - b / 2, y + h, z - b / 2, x + w + b / 2, y + h + b, z + d + b / 2, wood[0]); int j = x + w / 2; Amphora(q, j, y + h + b, z + d / 2, V(9, 5, 0, 0), stone2); q.Box(x + V(4, 2, 0, 0), y + h + b, z + d / 2 - V(2, 1, 0, 0), x + V(8, 4, 0, 0), y + h + b + V(2, 1, 0, 0), z + d / 2 + V(2, 1, 0, 0), line); }
        void Shelf(Pen q, int x, int y, int z, int w, int h, int what)
        {
            // shelves on a wall at z = 0: jars, loaves or book rolls
            if (Sc > 1) return; int b = V(2, 1, 0, 0), d = V(9, 5, 0, 0), n = Max(1, h / V(16, 8, 0, 0)); q.Box(x, y, z, x + b, y + h, z + d, wood[1]); q.Box(x + w - b, y, z, x + w, y + h, z + d, wood[1]); for (int i = 0; i <= n; i++) { int v = y + (h - b) * i / n; q.Box(x, v, z, x + w, v + b, z + d, wood[0]); if (i == n) break; int free = (h - b) / n - b; if (what == 2) { int s = V(3, 2, 0, 0); for (int u = 0; u + s <= w - 2 * b; u += s) for (int k = 0; k + s <= free - V(2, 1, 0, 0); k += s) if (Hash(u + i * 57, k, seed + x) < 0.86) { q.Box(x + b + u, v + b + k, z, x + b + u + s, v + b + k + s, z + d - 1, linen); q.Box(x + b + u + (s > 2 ? 1 : 0), v + b + k + (s > 2 ? 1 : 0), z, x + b + u + (s > 2 ? 2 : 1), v + b + k + (s > 2 ? 2 : 1), z + d, Hash(u, k + i * 9, seed) < 0.5 ? foot : wood[1]); } } else { int m = Max(1, (w - 2 * b) / V(9, 5, 0, 0)); for (int k = 0; k < m; k++) { int cx = x + b + (w - 2 * b) * (2 * k + 1) / (2 * m); if (Hash(k, i, seed + x) < 0.15) continue; if (what == 1) Ball(q, cx, v + b + Vd(1.5, 0.8, 0, 0), z + d / 2.0, Vd(3.6, 1.9, 0, 0), Vd(2.4, 1.3, 0, 0), Vd(3.6, 1.9, 0, 0), g.C(0xb98242)); else Amphora(q, cx, v + b, z + d / 2, Min(free, V(12, 6, 0, 0)), Hash(k, i, seed) < 0.6 ? clay : stone2); } } }
        }
        void Chest(Pen q, int x, int y, int z) { if (Sc > 1) return; int w = V(20, 10, 0, 0), d = V(11, 6, 0, 0), h = V(10, 5, 0, 0); q.Box(x, y, z, x + w, y + h, z + d, wood[0]); foreach (int s in new[] { x + V(3, 1, 0, 0), x + w - V(5, 2, 0, 0) }) q.Box(s, y, z - 1, s + V(2, 1, 0, 0), y + h + 1, z + d, bronze2); q.Box(x - 1, y + h - V(3, 2, 0, 0), z - 1, x + w + 1, y + h - V(2, 1, 0, 0), z + d, wood[1]); }
        void Pool(Rect r, int y, int rim)
        {
            int b = V(5, 3, 1, 1); if (r.Lx < 3 * b || r.Lz < 3 * b) return; Frame(r, y, y + rim, b, stone2); Frame(r.Grow(-1), y, y + Max(1, rim - V(3, 1, 1, 1)), Max(1, b - 2), stone3); for (int x = r.X0 + b; x < r.X1 - b; x++) for (int z = r.Z0 + b; z < r.Z1 - b; z++) g.Box(x, y, z, x + 1, y + Max(1, rim - V(3, 2, 1, 1)), z + 1, Sin(x / Vd(5, 2.6, 1.6, 1) + Sin(z / Vd(7, 3.5, 2, 1)) * 1.3) > 0.72 ? water2 : water); if (Sc < 2) Ring(r, y + rim - V(2, 1, 0, 0), new List<Row> { new Row(1, stone2) }, 1);
        }
        /// <summary>A chimney in a back corner of the house r from the floor y to above the eaves at the height top, a hearth at its foot; right: at the viewer's right hand.</summary>
        void Flue(Rect r, bool right, int y, int top, int w)
        {
            if (w < 1) return; int x = right ? r.X0 + T + w / 2 : r.X1 - T - w + w / 2, z = r.Z1 - T - w + w / 2, x0 = x - w / 2, z0 = z - w / 2; Chimney(x, Shell || Sc > 1 ? top : y, top + Rise(T + w) + V(34, 17, 8, 4), z, w); if (Shell || Sc > 1) return; int hw = w * 6 / 10, hh = w * 7 / 10; g.Box(x0, y, z0 - V(5, 3, 0, 0), x0 + w, y + V(6, 3, 0, 0), z0, brick2); g.Box(x0 + (w - hw) / 2, y + V(6, 3, 0, 0), z0 - 0, x0 + (w + hw) / 2, y + V(6, 3, 0, 0) + hh, z0 + w - V(4, 2, 0, 0), 0); g.Box(x0 + (w - hw) / 2, y + V(6, 3, 0, 0), z0 + w - V(4, 2, 0, 0), x0 + (w + hw) / 2, y + V(6, 3, 0, 0) + hh, z0 + w - V(3, 1, 0, 0), black); g.Box(x0 - 1, y + V(6, 3, 0, 0) + hh, z0 - V(2, 1, 0, 0), x0 + w + 1, y + V(8, 4, 0, 0) + hh, z0, stone2); Flame(g, x, y + V(6, 3, 0, 0), z0 + w / 3, V(8, 5, 0, 0));
        }
        void Chimney(int x, int y0, int y1, int z, int w) { var r = new Rect(x - w / 2, z - w / 2, x - w / 2 + w, z - w / 2 + w); Walls(r, y0, y1, Max(1, w / 4), 3, 0); if (Sc < 3) { Ring(r, y1 - V(6, 3, 2, 0), new List<Row> { new Row(1, brick2), new Row(V(2, 1, 1, 1), brick3) }, 1); g.Box(r.X0 + w / 4, y1 - V(4, 2, 1, 1), r.Z0 + w / 4, r.X1 - w / 4, y1 - V(3, 1, 0, 0), r.Z1 - w / 4, black); } }

        // ---- public halls ----
        /// <summary>A half-round end behind the wall z1: r inside, its own roof, an opening into the hall.</summary>
        void Apse(int x, int z1, int r, int y, int y1, int t, int k, int windows, int ws)
        {
            double cz = z1 - t; Half((u, v) => v >= z1, () => { Drum(x, cz, r + t, y, y1, t, k, Shell ? 0 : 2); Ringed(x, cz, r + t, y1 - V(5, 3, 1, 1), Cornice(V(5, 3, 1, 1), l.Order), 1); Dome(x, cz, y1, r + t, t, 0, 0, false, 0.62); Round0(x, cz, r + t, y - Fs, y, (u, v) => stone2, stone); for (int i = 0; i < windows; i++) { double an = windows == 1 ? 0 : (i - (windows - 1) / 2.0) * 0.36 / windows; Slot(x, cz, r + t, t, an, ws, y + (y1 - y) * 4 / 10, Min((y1 - y) / 2, ws * 2)); } });
            var q = g.At(x, 0, z1 - t); int ring = V(6, 3, 1, 1), ys = Max(y + V(10, 5, 2, 1), y1 - (int)(r * 0.42) - ring); if (Shell) { q.Box(-r, y, 0, r, ys, t, 0); return; } Arch(q, -r, 2 * r, y, ys, 0, t, ring, V(1, 1, 0, 0), 2, false);
        }
        /// <summary>Beams across a hall under its roof.</summary>
        void Ties(Rect r, int y, int n, int rise, int axis = 0)
        {
            if (Sc > 1 || Shell) return; int b = V(6, 3, 0, 0); if (axis == 1) { for (int i = 1; i <= n; i++) { int x = r.X0 + r.Lx * i / (n + 1) - b / 2; g.Box(x, y, r.Z0, x + b, y + b, r.Z1, wood[1]); g.Box(x, y + b, r.Mz - b / 2, x + b, y + Max(b + 1, rise - b), r.Mz + b / 2, wood[1]); } return; } for (int i = 1; i <= n; i++) { int z = r.Z0 + r.Lz * i / (n + 1) - b / 2; g.Box(r.X0, y, z, r.X1, y + b, z + b, wood[1]); g.Box(-b / 2 + r.Mx, y + b, z, b / 2 + r.Mx, y + Max(b + 1, rise - b), z + b, wood[1]); }
        }
        void Basilica()
        {
            int y = P, o = V(6, 3, 2, 1), t = T, hc = V(7, 4, 2, 1), nw = Even(W * 52 / 100), aw = (W - nw) / 2, ra = Min(nw * 36 / 100, H * 11 / 10), pd = V(56, 28, 14, 7), k = l.Skin, lin = Shell ? 0 : 2, n = Max(3, N); var r = new Rect(-W / 2, pd, W / 2, D - ra - t); var nave = new Rect(-nw / 2, pd, nw / 2, r.Z1); Base(new Rect(r.X0 - V(3, 2, 1, 1), -V(5, 3, 1, 1), r.X1 + V(3, 2, 1, 1), r.Z1 + V(3, 2, 1, 1)), y, 0);
            int ha = H, top = y + ha, y1 = top + Rise(aw + o) + V(6, 3, 2, 1), wz = V(38, 19, 10, 5), y2 = y1 + wz + V(12, 6, 3, 2), hp = H * 7 / 10, e = High(hp), kw = k == 8 ? 7 : k; Walls(r, y, top, t, k, lin); int dn = Thick(hp, l.Order), be = V(9, 5, 2, 1);
            foreach (int s in new[] { 1, 3 })
            {
                var q = nave.On(g, s); Wall(q, 0, nave.Lz, y + hp + be, y2, t, kw, 1); q.Box(t, y + hp, 0, nave.Lz - t, y + hp + be, t, stone); q.Box(t, y + hp + be - V(2, 1, 1, 1), -V(1, 1, 0, 0), nave.Lz - t, y + hp + be, t + V(1, 1, 0, 0), stone2); var at = Spots(nave.Lz, n + 1, dn); if (!Shell) for (int i = 1; i < n; i++) Column(q, at[i], y, (t - dn) / 2, hp, dn, l.Order, l.Shaft); if (l.Win > 1) for (int i = 0; i < n; i++) { int w = Even(V(18, 9, 4, 2)), c = Mid(nave.Lz, n, i); Window(q, c - w / 2, w, y1 + V(4, 2, 1, 0), wz - V(6, 3, 1, 1), t, l.Win); }
                var ar = s == 3 ? new Rect(nave.X1, r.Z0, r.X1, r.Z1) : new Rect(r.X0, r.Z0, nave.X0, r.Z1); Eave(r, top, V(5, 3, 1, 1), 1, 1 << s); Lean(ar, top, s, o, t, k); if (l.Win > 1) Bays(r, s, y, ha, t, n, i => 1);
            }
            Walls(nave, y, y2, t, kw, lin, 5); if (Shell) { } Eave(nave, y2, hc, t); int peak = Top(nave, y2, o, hc, 0, l.Ped, kw); if (l.Roof != 3) Ties(nave.Grow(-t), y2 - hc, n - 1, Rise(nw / 2 - t));
            // the walk before the doors, three doors, three windows
            int ph = Min(H * 62 / 100, ha - Rise(pd) + V(8, 4, 2, 1)); int roofAt = Walk(new Rect(r.X0, 0, r.X1, pd), 0, y, ph, Even(Max(4, W / V(48, 24, 12, 6))), kw, l.Frieze); var f = r.On(g, 0); int dh = Min(ph * 9 / 10, V(56, 28, 14, 7)), dw = Even(dh / 2); Door(f, W / 2 - dw / 2, dw, y, dh, t, l.Door); foreach (int c in new[] { aw / 2 + t / 2, W - aw / 2 - t / 2 }) Door(f, c - Even(dw * 7 / 10) / 2, Even(dw * 7 / 10), y, dh * 8 / 10, t, l.Door);
            if (l.Win > 1) { var q = nave.On(g, 0); int from = roofAt + V(8, 4, 2, 1), w = Even(Min(nw / 6, V(22, 11, 5, 2))), h = Min(y2 - hc - from - V(6, 3, 1, 1), w * 2); if (h > w) for (int i = 0; i < 3; i++) { int c = Mid(nw, 3, i, nw / 8); Window(q, c - w / 2, w, from, h + (i == 1 && y2 - hc - from - h > V(10, 5, 2, 1) ? V(6, 3, 1, 0) : 0), t, l.Win); } }
            Apse(0, r.Z1, ra, y, y + ha * 9 / 10, t, kw, 3, V(14, 7, 4, 2)); if (!Shell) { Pave(new Rect(nave.X0 + t, nave.Z0 + t, nave.X1 - t, nave.Z1), y, 1, 1); foreach (int s in new[] { -1, 1 }) Pave(s < 0 ? new Rect(r.X0 + t, r.Z0 + t, nave.X0, r.Z1 - t) : new Rect(nave.X1, r.Z0 + t, r.X1 - t, r.Z1 - t), y, 1, 2); }
            if (Sc < 2 && !Shell) { int ys = y + V(8, 4, 0, 0); Mass(new Rect(-ra + 2, r.Z1 - t, ra - 2, r.Z1 + ra / 2), y, ys, 1, false, false); Pedestal(g, 0, ys, r.Z1 + V(6, 3, 0, 0), V(20, 10, 0, 0), V(12, 6, 0, 0)); Statue(g, 0, ys + V(12, 6, 0, 0), r.Z1 + V(6, 3, 0, 0), V(48, 24, 0, 0), 0); if (Rooms) { for (int i = 0; i < 3; i++) foreach (int s in new[] { -1, 1 }) Bench(g, s * nw / 5, y, r.Z1 - V(44, 22, 0, 0) - i * V(24, 12, 0, 0), V(40, 20, 0, 0)); foreach (int s in new[] { -1, 1 }) Brazier(g, s * (ra - V(8, 4, 0, 0)), y, r.Z1 - V(14, 7, 0, 0), V(28, 14, 0, 0)); } }
            Yard(0, -V(8, 4, 2, 1) - Run(y), W / 2);
        }
        void Aula()
        {
            int y = P, dep = V(6, 3, 2, 1), t = V(10, 5, 2, 1), k = l.Skin, ra = Min(W * 30 / 100, H * 8 / 10), n = Max(2, N); var r = new Rect(-W / 2, 0, W / 2, D - ra - t); var ri = r.Grow(-dep); int top = y + H, arch = V(5, 3, 1, 1); Base(r.Grow(V(3, 2, 1, 0)), y, 0); Walls(ri, y, top, t, k == 8 ? 7 : k, Shell ? 0 : 2);
            for (int s = 0; s < 4; s++)
            {
                // tall blind arches, two rows of windows in them
                var q = r.On(g, s); int len = r.Long(s), m = (s & 1) == 0 ? 3 : n; double bw = len / (double)m; int fr = len / 2 - ra - t - dep - V(6, 3, 1, 0), w = s == 2 ? Max(0, fr * 7 / 20 * 2) : Even((int)(bw * 0.66)), ys = top - V(22, 11, 5, 3) - w / 2; Wall(q, 0, len, y, top, dep, k, 0); for (int i = 0; i < m; i++) { if (s == 2 && (i == 1 || w < V(10, 5, 2, 2))) continue; int c = s != 2 ? Mid(len, m, i, V(6, 3, 1, 0)) : i == 0 ? V(5, 3, 1, 0) + fr / 2 : len - V(5, 3, 1, 0) - fr / 2; Arch(q, c - w / 2, w, y + V(8, 4, 2, 1), ys, 0, dep, arch, 0, k == 3 || k == 4 ? 3 : 1, false, false); } var p = ri.On(g, s); int ww = Even(Max(2, w * 6 / 10)), wh = Min(H * 25 / 100, ww * 2); if (s != 2) for (int row = 0; row < 2; row++) for (int i = 0; i < m; i++) { if (s == 0 && row == 0 && i == 1 || l.Win < 2) continue; int c = Mid(len, m, i, V(6, 3, 1, 0)) - dep; Window(p, c - ww / 2, ww, y + H * (row == 0 ? 22 : 57) / 100, wh, t, l.Win); }
                Ring(r, y + H * 50 / 100, new List<Row> { new Row(V(1, 1, 0, 0), stone2), new Row(V(2, 1, 0, 0), stone2) }, 1); if (s == 0) { int dh = Even(Min(H * 36 / 100, V(72, 36, 18, 9))), dw = Even(dh / 2); var f = r.On(g, 0); f.Box(len / 2 - dw / 2 - V(8, 4, 1, 1), y, 0, len / 2 + dw / 2 + V(8, 4, 1, 1), y + dh + V(8, 4, 1, 1), dep, stone); f.Box(len / 2 - dw / 2, y, 0, len / 2 + dw / 2, y + dh, dep + t, 0); Door(f, len / 2 - dw / 2, dw, y, dh, dep + t, l.Door); }
            }
            int hc = V(8, 5, 2, 1), o = Max(V(7, 4, 2, 1), Eave(r, top, hc, dep)); Top(r, top, o, hc, 0, l.Ped, k == 8 ? 7 : k); Edge(r, top, o, V(24, 12, 6, 3)); Apse(0, r.Z1, ra, y, y + H * 82 / 100, t + dep, k == 8 ? 7 : k, 3, V(20, 10, 5, 2)); if (Shell || Sc > 1) return; var hall = ri.Grow(-t); Pave(hall, y, 1, 1); Coffers(hall, top - V(2, 1, 0, 0), V(5, 3, 0, 0)); int yd = y + V(12, 6, 0, 0), zd = r.Z1 - t - dep; Mass(new Rect(-ra + 2, zd, ra - 2, zd + ra / 2 + t), y, yd, 1, false, false); Flight(g.At(0, 0, zd), -ra + 4, ra - 4, y, yd, 0);
            // the throne under its canopy
            int zt = zd + ra / 2; g.Box(-V(14, 7, 0, 0), yd, zt - V(10, 5, 0, 0), V(14, 7, 0, 0), yd + V(9, 5, 0, 0), zt + V(10, 5, 0, 0), foot); g.Box(-V(14, 7, 0, 0), yd, zt + V(7, 4, 0, 0), V(14, 7, 0, 0), yd + V(36, 18, 0, 0), zt + V(10, 5, 0, 0), gold); g.Box(-V(10, 5, 0, 0), yd + V(9, 5, 0, 0), zt + V(6, 3, 0, 0), V(10, 5, 0, 0), yd + V(32, 16, 0, 0), zt + V(7, 4, 0, 0), foot); foreach (int s in new[] { -1, 1 }) { g.Box(s * V(12, 6, 0, 0) - V(2, 1, 0, 0), yd + V(9, 5, 0, 0), zt - V(10, 5, 0, 0), s * V(12, 6, 0, 0) + V(2, 1, 0, 0), yd + V(16, 8, 0, 0), zt + V(7, 4, 0, 0), gold); Banner(g, s * (W / 3), y, zd - V(16, 8, 0, 0), V(80, 40, 0, 0), s < 0 ? 1 : 0); }
            Bird(g, 0, yd + V(36, 18, 0, 0), zt + V(8, 4, 0, 0), V(12, 6, 0, 0), gold); if (Rooms) for (int i = 0; i < n; i++) foreach (int s in new[] { -1, 1 }) Brazier(g, s * (hall.Lx / 2 - V(14, 7, 0, 0)), y, hall.Z0 + hall.Lz * (2 * i + 1) / (2 * n), V(26, 13, 0, 0));
        }
        void Curia()
        {
            int y = P, t = V(10, 5, 2, 1), k = l.Skin, top = y + H, hc = V(9, 5, 2, 1), pd = V(40, 20, 10, 5), pier = V(22, 11, 5, 2), px = V(5, 3, 1, 1), ks = k == 8 ? 7 : k; var r = new Rect(-W / 2, pd, W / 2, D); Base(new Rect(r.X0 - V(5, 3, 1, 1), -V(5, 3, 1, 1), r.X1 + V(5, 3, 1, 1), D + V(5, 3, 1, 1)), y, 0); Walls(r, y, top, t, ks, Shell ? 0 : 2); int foot0 = Min(H / 4, V(44, 22, 11, 5)); Walls(r, y, y + foot0, 1, 1, 0); Ring(r, y + foot0, new List<Row> { new Row(V(2, 1, 1, 0), stone2) }, 1);
            foreach (int s in new[] { 1, 3, 0, 2 }) foreach (int x in new[] { 0, r.Long(s) - pier }) { var q = r.On(g, s); q.Box(x, y, -px, x + pier, top, 0, wall); Wall(q.At(0, 0, -px), x, x + pier, y, top, 1, ks, 0); Wall(q.At(0, 0, -px), x, x + pier, y, y + foot0, 1, 1, 0); }
            int o = Max(px + V(2, 1, 1, 0), px + Eave(r.Grow(px), top, hc, px + 1)); Eave(r, top, hc, t); Top(r, top, o, hc, 0, l.Ped, ks); Edge(r, top, o, V(24, 12, 6, 3)); var f = r.On(g, 0); int ww = Even(Min(W / 9, V(22, 11, 5, 3))), wh = ww * 2, wy = top - hc - wh - V(22, 11, 5, 3); if (l.Win > 1) { for (int i = 0; i < 3; i++) Window(f, W / 2 + (i - 1) * W * 22 / 100 - ww / 2, ww, wy, wh, t, l.Win); foreach (int s in new[] { 1, 3 }) for (int i = 0; i < 3; i++) Window(r.On(g, s), Mid(r.Lz, 3, i, pier) - ww / 2, ww, wy, wh, t, l.Win); }
            int ph = V(68, 34, 17, 8), n = Even(Max(2, N)), dh = Even(ph * 9 / 10), dw = Even(dh * 52 / 100); int at = Walk(new Rect(r.X0 + V(4, 2, 1, 0), 0, r.X1 - V(4, 2, 1, 0), pd), 0, y, ph, n, ks, l.Frieze); Door(f, W / 2 - dw / 2, dw, y, dh, t, l.Door); if (Shell || Sc > 1) { Yard(0, -V(8, 4, 2, 1) - Run(y), W / 2); return; }
            var hall = r.Grow(-t); Pave(hall, y, 1, 1); Coffers(hall, top - 1, V(5, 3, 0, 0)); int sd = V(20, 10, 0, 0), sh = V(6, 3, 0, 0); for (int i = 0; i < 3; i++) foreach (int s in new[] { -1, 1 }) { int w = (3 - i) * sd; var b = s < 0 ? new Rect(hall.X0, hall.Z0 + V(30, 15, 0, 0), hall.X0 + w, hall.Z1) : new Rect(hall.X1 - w, hall.Z0 + V(30, 15, 0, 0), hall.X1, hall.Z1); g.Box(b.X0, y, b.Z0, b.X1, y + (i + 1) * sh - 1, b.Z1, stone); g.Box(b.X0, y + (i + 1) * sh - 1, b.Z0, b.X1, y + (i + 1) * sh, b.Z1, stone2); int back = s < 0 ? hall.X0 + w - sd : hall.X1 - w; if (Rooms) for (int z = b.Z0 + V(4, 2, 0, 0); z + V(18, 9, 0, 0) < b.Z1; z += V(24, 12, 0, 0)) { int yy = y + (i + 1) * sh; g.Box(back + V(3, 2, 0, 0), yy, z, back + V(13, 7, 0, 0), yy + V(8, 4, 0, 0), z + V(14, 7, 0, 0), wood[0]); g.Box(back + V(2, 1, 0, 0), yy + V(8, 4, 0, 0), z - 1, back + V(14, 8, 0, 0), yy + V(9, 5, 0, 0), z + V(15, 8, 0, 0), foot); } }
            Mass(new Rect(-V(30, 15, 0, 0), hall.Z1 - V(30, 15, 0, 0), V(30, 15, 0, 0), hall.Z1), y, y + V(12, 6, 0, 0)); Pedestal(g, 0, y + V(12, 6, 0, 0), hall.Z1 - V(14, 7, 0, 0), V(20, 10, 0, 0), V(20, 10, 0, 0)); Statue(g, 0, y + V(32, 16, 0, 0), hall.Z1 - V(14, 7, 0, 0), V(52, 26, 0, 0), 3, gold, bronze, line); Yard(0, -V(8, 4, 2, 1) - Run(y), W / 2);
        }
        void Library()
        {
            int y = P, d = Thick(H, l.Order), e = High(H), o = Out(e, l.Order), pad = Pad(d) + V(2, 1, 0, 0), dep = d + V(12, 6, 3, 1), t = V(10, 5, 2, 1), h2 = H * 84 / 100, d2 = Thick(h2, l.Order), e2 = High(h2), na = Clamp(N / 2, 2, 8), k = l.Skin; bool two = F > 1; var r = new Rect(-W / 2, dep, W / 2, D); int top1 = y + H + e, top2 = two ? top1 + h2 + e2 : top1;
            Base(new Rect(r.X0 - pad, -pad, r.X1 + pad, D + pad), y, 0); int z0 = -pad; if (P > Step && l.Base > 2) { int cw = V(16, 8, 4, 1); z0 -= Steps(new Rect(r.X0 - pad, -pad, r.X1 + pad, D), 0, y, cw, W + 2 * pad - cw, cw, l.Stat > 2 ? 2 : l.Stat > 1 ? 3 : 0); } Walls(r, y, top2, t, k, Shell ? 0 : 1); Entab(r, y + H, e, t, l.Order, l.Frieze, 15, null, 0, 0); if (two) Entab(r, top1 + h2, e2, t, l.Order, 1);
            Screen(r, y, two ? 2 : 1, na, dep, t, true);
            int ov = Out(two ? e2 : e, l.Order); Top(r, top2, ov, V(6, 3, 1, 1), 1, 1); if (Shell || Sc > 1) return; var hall = r.Grow(-t); Pave(hall, y, 1, 1); Coffers(hall, top2 - 1, V(5, 3, 0, 0)); int gw = V(22, 11, 0, 0);
            // cupboards for the rolls below and on a gallery
            for (int lv = 0; lv < (two ? 2 : 1); lv++) foreach (int s in new[] { 1, 2, 3 }) { var q = hall.On(g, s); int len = hall.Long(s), m = Max(1, len / V(44, 22, 0, 0)), yy = lv == 0 ? y : top1; for (int i = 0; i < m; i++) { int c = Mid(len, m, i, V(14, 7, 0, 0)); if (lv == 0 && s == 2 && Abs(c - len / 2) < V(24, 12, 0, 0)) continue; if (lv == 0 && s == 3 && two) continue; Shelf(q, c - V(15, 8, 0, 0), yy, 0, V(30, 16, 0, 0), V(50, 25, 0, 0), 2); } if (lv == 1) { g.Box(hall.X0, top1 - Fs, hall.Z0, hall.X0, top1, hall.Z0, 0); q.Box(0, top1 - Fs - V(3, 1, 0, 0), 0, len, top1 - 1, gw, wood[1]); q.Box(0, top1 - 1, 0, len, top1, gw, plank[0]); q.Box(gw - 2, top1 + V(14, 7, 0, 0), gw - V(2, 1, 0, 0), len - gw + 2, top1 + V(16, 8, 0, 0), gw, wood[0]); for (int x = gw; x < len - gw; x += V(8, 4, 0, 0)) q.Box(x, top1, gw - V(2, 1, 0, 0), x + V(2, 1, 0, 0), top1 + V(14, 7, 0, 0), gw, bronze2); int hp = top1 - Fs - V(3, 1, 0, 0) - y; for (int i = 0; i < 4; i++) { int dc = Thick(hp, 3); if (hp > 8) Column(q, gw - dc + i * (len - 2 * gw + dc) / 3, y, gw - dc, hp, dc, 3, 1); } } }
            if (two) Stairs(hall, 3, y, top1); Mass(new Rect(-V(12, 6, 0, 0), hall.Z1 - V(20, 10, 0, 0), V(12, 6, 0, 0), hall.Z1), y, y + V(18, 9, 0, 0)); Statue(g, 0, y + V(18, 9, 0, 0), hall.Z1 - V(10, 5, 0, 0), V(46, 23, 0, 0), 2, white, line, gold); if (Rooms) { Table(g, -V(20, 10, 0, 0), y, hall.Mz - V(8, 4, 0, 0), V(40, 20, 0, 0), V(16, 8, 0, 0)); foreach (int s in new[] { -1, 1 }) Bench(g, 0, y, hall.Mz + s * V(20, 10, 0, 0) - V(4, 2, 0, 0), V(36, 18, 0, 0)); }
        }

        /// <summary>A barrel vault over r from the height y; axis 0: from the front to the back. light: a big window of three lights in both ends.</summary>
        void Vault(Rect r, int y, int t, int k, int axis, bool light)
        {
            int f = axis == 0 ? 0 : 1, len = r.Long(f), dep = r.Long(f + 1), o = V(4, 2, 1, 0), at = V(3, 2, 1, 0), tw = V(8, 4, 2, 1), b = V(5, 3, 1, 1); double R = len / 2.0, Ri = R - t, Rw = Ri - V(9, 5, 2, 1); var q = r.On(g, f);
            for (int s = 0; s < len; s++)
            {
                double u = Abs(s + 0.5 - R), un = Min(R, u + 1); int h1 = Max(1, (int)Round(Sqrt(R * R - u * u))), h0 = u < Ri ? (int)Round(Sqrt(Ri * Ri - u * u)) : 0, low = Max(0, (int)Round(Sqrt(R * R - un * un)) - 1), e = (int)(R * (PI / 2 - Asin(Min(1, u / R)))); if (h0 >= h1) h0 = h1 - 1;
                q.Box(s, y + Min(h0, low), -o, s + 1, y + h1 - 1, dep + o, stone3); q.Box(s, y + h0, 0, s + 1, y + h0 + 1, dep, inner); for (int z = -o; z < dep + o; z++) { byte c = Tile(z - dep / 2, e, out int up); q.Box(s, y + h1 - 1, z, s + 1, y + h1 + up, z + 1, z < -o + V(3, 2, 1, 0) || z >= dep + o - V(3, 2, 1, 0) ? stone2 : c); }
                if (u >= Ri) continue; foreach (var p in new[] { q, r.On(g, f + 2) }) { Strip(p, s, y - 1, y + h0, k, len, tw); if (light) for (int j = b; j < h0; j++) { double d = Sqrt(u * u + Sq(j + 0.5 - b)); if (d >= Rw) { if (d < Rw + V(4, 2, 1, 0)) p.Box(s, y + j, -V(1, 1, 0, 0), s + 1, y + j + 1, 1, k == 3 ? brick2 : stone2); continue; } p.Box(s, y + j, 0, s + 1, y + j + 1, tw, 0); bool post = Abs(u - Rw * 0.36) < Vd(2.6, 1.4, 0.8, 0.5); byte c = post ? stone2 : Sc < 3 && (Mod(j - b, V(9, 5, 3, 2)) == 0 || Mod(s - len / 2, V(8, 5, 3, 2)) == 0) ? lead : glass; if (c != 0) p.Box(s, y + j, post ? 0 : at, s + 1, y + j + 1, post ? tw : at + 1, c); } if (light) p.Box(s, y + b - V(2, 1, 1, 1), -V(2, 1, 0, 0), s + 1, y + b, 1, stone2); }
            }
        }
        void RoundPool(double cx, double cz, double R, int y, int rim)
        {
            for (int x = (int)Floor(cx - R); x < cx + R; x++) for (int z = (int)Floor(cz - R); z < cz + R; z++) { double d = Sqrt(Sq(x + 0.5 - cx) + Sq(z + 0.5 - cz)); if (d >= R) continue; bool edge = d >= R - V(5, 3, 1, 1); g.Box(x, y, z, x + 1, y + (edge ? rim : Max(1, rim - V(3, 2, 1, 1))), z + 1, edge ? stone2 : Sin(d / Vd(3.2, 1.8, 1.2, 0.8)) > 0.75 ? water2 : water); }
        }
        void Baths()
        {
            int y = P, t = T, k = l.Skin, ks = k == 8 ? 7 : k, hw = Even(W * 42 / 100), pd = V(52, 26, 13, 6), lin = Shell ? 0 : 2, R = Min(W * 17 / 100, D * 32 / 100), hc = V(7, 4, 2, 1), th = V(10, 5, 2, 1), ht = y + H * 17 / 10, cx = -W / 2 + R; var hall = new Rect(-hw / 2, pd, hw / 2, D); int cz = hall.Mz + V(12, 6, 3, 1), px = V(20, 10, 5, 2);
            var walk = new Rect(hall.X0 - px, 0, hall.X1 + px, pd); var wing = new Rect(hall.X1 - V(2, 1, 1, 1), pd + V(36, 18, 9, 4), W / 2, D - V(20, 10, 5, 2)); var link = new Rect(cx, cz - R * 6 / 10, hall.X0 + V(2, 1, 1, 1), cz + R * 6 / 10); int e2 = V(3, 2, 1, 0); foreach (var b in new[] { new Rect(walk.X0, 0, walk.X1, D), wing, link }) Base(b.Grow(e2), y, 0); Round0(cx, cz, R + e2, 0, y, (x, z) => stone2, stone);
            // the warm wing
            Walls(wing, y, y + H, t, k, lin); int o = Max(V(6, 3, 2, 1), Eave(wing, y + H, hc, t)); Top(wing, y + H, o, hc, 1, l.Ped, ks, l.Roof == 3 ? 3 : 1); foreach (int s in new[] { 0, 2, 3 }) Bays(wing, s, y, H, t, s == 3 ? 3 : 2, i => 1); int lh = H * 9 / 10; Walls(link, y, y + lh, t, k, lin, 5); Flat(link, y + lh, 0, V(10, 5, 2, 1), ks); foreach (int s in new[] { 0, 2 }) Bays(link, s, y, lh, t, 1, i => 1);
            // the round hot room
            int yr = y + H * 5 / 4; Drum(cx, cz, R, y, yr, t, k, lin); Ringed(cx, cz, R, yr - hc, Cornice(hc, l.Order), t); Dome(cx, cz, yr, R + V(2, 1, 0, 0), t, 0, 0, true, 0.82); int ww = V(18, 9, 4, 2); if (l.Win > 1) foreach (double an in new[] { 0.0, 0.125, 0.25, 0.375, 0.5 }) Slot(cx, cz, R, t, an, ww, y + H * 4 / 10, Min(H / 2, ww * 2));
            // the hall in the middle
            Walls(hall, y, ht, th, k, lin); Vault(hall, ht, V(6, 3, 2, 1), ks, 0, l.Win > 1); Eave(hall, ht, hc, th, 10); Ring(hall, ht - V(2, 1, 1, 1), new List<Row> { new Row(V(2, 1, 1, 0), stone2), new Row(V(3, 2, 1, 1), stone2) }, th, 5); int hp = H * 78 / 100; Walk(walk, 0, y, hp, Even(Max(2, N)), ks, l.Frieze); var f = hall.On(g, 0); int dh = Even(Min(hp * 9 / 10, V(52, 26, 13, 7))), dw = Even(dh * 6 / 10); Door(f, hw / 2 - dw / 2, dw, y, dh, th, l.Door, 1); if (l.Win > 1) foreach (int c in new[] { hw / 5, hw - hw / 5 }) Window(f, c - ww / 2, ww, y + V(16, 8, 4, 2), Min(hp - V(24, 12, 6, 3), ww * 2), th, l.Win);
            int aw = Even(Min(V(36, 18, 9, 4), R)), ys = y + V(34, 17, 8, 4); if (!Shell) { var q = hall.On(g, 1); Arch(q, D - cz - aw / 2, aw, y, ys, 0, th + V(6, 3, 1, 1), V(3, 2, 1, 1), 0, 0); q = g.At(cx + R, 0, cz, 3); q.Box(-aw / 2, y, -V(8, 4, 2, 1), aw / 2, ys, t + V(4, 2, 1, 1), 0); Arch(q, -aw / 2, aw, y, ys, 0, t + V(4, 2, 1, 1), V(3, 2, 1, 1), 0, 0); q = hall.On(g, 3); int a3 = Even(Min(aw, wing.Lz - 2 * t - V(10, 5, 2, 2))); if (a3 > V(9, 4, 1, 0)) Arch(q, wing.Mz - pd - a3 / 2, a3, y, ys, -t, th, V(3, 2, 1, 1), 0, 0); }
            { var q = hall.On(g, 2); int pw = V(12, 6, 3, 1), ph = ht - y - V(6, 3, 2, 1); foreach (int x in new[] { 0, hw / 3 - pw / 2, hw - hw / 3 - pw + pw / 2, hw - pw }) Pilaster(q, x, y, pw, ph, V(3, 2, 1, 1), l.Order, 1); if (l.Win > 1) for (int i = 0; i < 3; i++) Window(q, Mid(hw, 3, i) - ww / 2, ww, y + H * 45 / 100, Min(H * 9 / 10, ww * 5 / 2), th, l.Win); }
            // the furnace behind, the open-air pool in front
            var oven = new Rect(cx + R * 2 / 10, cz + R * 8 / 10, link.X1, Min(D, cz + R * 8 / 10 + V(44, 22, 11, 5))); if (oven.Lz > V(20, 10, 5, 2)) { int oh = H * 6 / 10; Walls(oven, 0, oh, t, 3, 0); Lean(oven, oh, 2, V(4, 2, 1, 1), t, 3); Door(oven.On(g, 2), oven.Lx / 2, V(18, 9, 4, 2), 0, V(36, 18, 9, 4), t, 2, 2); Chimney(oven.X0 + V(14, 7, 4, 2), 0, yr + R * 82 / 100 + V(12, 6, 3, 2), oven.Z0 + V(20, 10, 5, 2), V(18, 9, 5, 2)); }
            var bath = new Rect(walk.X1 + V(14, 7, 3, 2), V(4, 2, 1, 0), W / 2, wing.Z0 - V(14, 7, 3, 1)); if (bath.Lz > V(20, 10, 5, 3)) { Pool(bath, 0, V(8, 4, 2, 1)); if (Sc < 2) { Statue(g, bath.X1 - V(10, 5, 0, 0), V(8, 4, 0, 0), bath.Z1 - V(4, 2, 0, 0), V(34, 17, 0, 0), 4); g.Box(bath.X1 - V(18, 9, 0, 0), 0, bath.Z1 - V(9, 5, 0, 0), bath.X1, V(8, 4, 0, 0), bath.Z1 + V(4, 2, 0, 0), stone2); } }
            Yard(0, -V(8, 4, 2, 1) - Run(y), walk.Lx / 2); if (Shell || Sc > 1) return; int rim = V(12, 6, 0, 0); var hi = hall.Grow(-th); Pave(hi, y, 1, 2); Pave(wing.Grow(-t), y, 1, 1); Pave(link.Grow(-t, 0, -t, 0), y, 1, 1); Round0(cx, cz, R - t, y - 1, y, (x, z) => ((int)(Sqrt(Sq(x - cx) + Sq(z - cz)) / V(8, 4, 0, 0)) & 1) == 0 ? white : foot, stone);
            void Dip(Rect p) { Pool(p, y, rim); Flight(g.At(0, 0, p.Z0), p.Mx - V(14, 7, 0, 0), p.Mx + V(14, 7, 0, 0), y, y + rim, 0); } Dip(new Rect(hi.X0 + V(10, 5, 0, 0), hi.Z1 - Min(V(90, 45, 0, 0), hi.Lz / 2), hi.X1 - V(10, 5, 0, 0), hi.Z1)); Dip(new Rect(wing.X1 - t - V(64, 32, 0, 0), wing.Mz, wing.X1 - t, wing.Z1 - t)); RoundPool(cx, cz, R * 0.55, y, rim); g.Box(cx - V(10, 5, 0, 0), y, cz - (int)(R * 0.55) - V(5, 3, 0, 0), cx + V(10, 5, 0, 0), y + rim / 2, cz - (int)(R * 0.5), stone2);
            foreach (int s in new[] { -1, 1 }) { Bench(g, s * (hi.Lx / 2 - V(22, 11, 0, 0)), y, hi.Z0 + V(4, 2, 0, 0), V(36, 18, 0, 0)); if (Rooms) { Statue(g, s * (hi.Lx / 2 - V(12, 6, 0, 0)), y, hi.Mz, V(40, 20, 0, 0), s < 0 ? 4 : 5); Amphora(g, s * V(40, 20, 0, 0), y, hi.Z0 + V(10, 5, 0, 0), V(18, 9, 0, 0)); } }
        }
        void Macellum()
        {
            int y = P, t = T, k = l.Skin, ks = k == 8 ? 7 : k, sd = Max(V(40, 20, 10, 5), Min(W, D) * 17 / 100), wd = Max(V(24, 12, 6, 3), Min(W, D) * 9 / 100), o = V(5, 3, 2, 1), n = Max(3, W / V(56, 28, 14, 7)) | 1, m = Max(3, D / V(56, 28, 14, 7)), gw = V(40, 20, 10, 5); var r = Site; Base(r.Grow(V(3, 2, 1, 0)), y, 0); var c = r.Grow(-sd - wd); int hs = H + V(16, 8, 4, 2), top = y + hs, nc = Max(4, N / 2);
            int e = High(H), oo = Out(e, l.Order); Walls(r, y, top, t, k, Shell ? 0 : 1); if (c.Lx < V(40, 20, 10, 5) || c.Lz < V(40, 20, 10, 5)) { Top(r, top, o, V(5, 3, 1, 1), 0, l.Ped, ks); return; }
            // the walk round the court; the ring of shops has a roof that falls to both sides
            var hole = c.Grow(-oo); Court(c, wd, y, H, nc, nc, 15, l.Frieze, null, false); int yr = y + H + e; var R = r.Grow(o); top = Min(yr, top); if (yr > y + hs) { Walls(r, y + hs, yr, t, ks, 0); top = yr; } RoofRing(R, yr, hole); Seal(r, t, yr, 15, ks); for (int s = 0; s < 4; s++) Antefixes(R, s, yr); Eave(r, yr, V(5, 3, 1, 1), t); var inn = r.Grow(-sd); if (!Shell) Walls(inn, y, yr + V(2, 1, 1, 0), t, ks, 0);
            for (int s = 0; s < 4; s++) { int b = (s & 1) == 0 ? n : m; Bays(r, s, y, H + V(6, 3, 1, 1), t, b, i => s == 0 && i == n / 2 ? 0 : s == 0 ? 4 : s == 2 ? 5 : 1); if (Shell) continue; Bays(inn, s, y, H, t, Max(1, b - 2), i => s == 0 && i == (n - 2) / 2 ? 0 : 3); if (Sc < 2) { var q = r.On(g, s); int len = r.Long(s); for (int i = 1; i < b; i++) { int x = i * len / b - V(2, 1, 0, 0); if (x < sd || x > len - sd) continue; if (s == 0 && Abs(x - len / 2) < gw) continue; q.Box(x, y, t, x + V(4, 2, 0, 0), yr, sd, inner); if (Rooms || i % 2 == 0) Shelf(q, x + V(6, 3, 0, 0), y, sd - V(14, 7, 0, 0), V(28, 14, 0, 0), V(44, 22, 0, 0), i % 3 == 0 ? 1 : 0); } } }
            // the gate
            var f = r.On(g, 0); int gx = W / 2 - gw / 2, gh = y + V(34, 17, 9, 4); foreach (int x in new[] { gx - V(14, 7, 3, 1), gx + gw + V(4, 2, 0, 0) }) Pilaster(f, x, y, V(10, 5, 3, 1), H, V(3, 2, 1, 1), l.Order, 1); f.Box(gx - V(4, 2, 1, 0), y, 0, gx + gw + V(4, 2, 1, 0), y + H, t, ks == 7 ? wall : stone); foreach (var q in new[] { f, inn.On(g, 0) }) { if (Shell && q != f) break; int x0 = q == f ? gx : inn.Lx / 2 - gw / 2; Arch(q, x0, gw, y, gh, 0, t, V(5, 3, 1, 1), V(1, 1, 0, 0), 1); } if (!Shell) foreach (int s in new[] { -gw / 2 - t, gw / 2 }) g.Box(s, y, t, s + t, yr, sd, inner); int gy = y + H + V(1, 1, 0, 0), gl = gw + V(36, 18, 8, 3); var gr = new Rect(-gl / 2, -V(4, 2, 1, 1), gl / 2, t + V(20, 10, 5, 2)); g.Box(gr.X0, gy, gr.Z0, gr.X1, gy + V(8, 4, 2, 1), gr.Z1, stone); Eave(gr, gy + V(8, 4, 2, 1), V(5, 3, 1, 1), 1, 11); int go = V(5, 3, 1, 1); Roof(new Rect(gr.X0 - go, gr.Z0 - go, gr.X1 + go, gr.Z1 + V(30, 15, 7, 3)), gy + V(8, 4, 2, 1), 10); Pediment(gr, 0, gy + V(8, 4, 2, 1), go, V(4, 2, 1, 1), t, l.Ped, l.Order, 0, ks);
            // the round pavilion with a basin
            Pavilion(0, r.Mz, y, Min(c.Lx, c.Lz) * 0.27, H); Yard(0, -V(8, 4, 2, 1) - Run(y), W / 3);
        }
        /// <summary>A small round pavilion over a basin.</summary>
        void Pavilion(int cx, int cz, int y, double R, int h)
        {
            if (R < V(24, 12, 6, 3)) { Pool(new Rect(cx - V(16, 8, 4, 2), cz - V(16, 8, 4, 2), cx + V(16, 8, 4, 2), cz + V(16, 8, 4, 2)), y, V(8, 4, 2, 1)); return; } int d = Thick(h, l.Order), e = High(h) * 8 / 10, o = Out(e, l.Order), n = Max(6, Even((int)(2 * PI * R / V(38, 19, 10, 5)))), st = V(8, 4, 2, 1); On(g.At(cx, 0, cz), () =>
            {
                for (int i = 0; i < 2; i++) Round0(0, 0, R + Pad(d) + V(8, 4, 2, 1) - i * V(6, 3, 1, 1), y + st * i / 2, y + st * (i + 1) / 2, (x, z) => ((int)Sqrt(x * x + z * z) / V(8, 4, 2, 1) & 1) == 0 ? stone2 : stone, stone); for (int i = 0; i < n; i++) { double an = (i + 0.5) * 2 * PI / n, Rc = R - d / 2.0; Column(g, (int)Round(Rc * Sin(an) - d / 2.0), y + st, (int)Round(-Rc * Cos(an) - d / 2.0), h - st, d, l.Order, l.Shaft); }
                EntabRound(0, 0, R, y + h, e, Max(d, V(5, 3, 1, 1)), l.Order, l.Frieze == 2 ? 4 : l.Frieze, ""); int peak = Cone(0, 0, y + h + e, R + o, 0.6); g.Box(-V(3, 2, 1, 1), peak - 1, -V(3, 2, 1, 1), V(3, 2, 1, 1), peak + V(4, 2, 1, 1), V(3, 2, 1, 1), stone2); Urn(g, 0, peak + V(4, 2, 1, 0), 0, V(16, 8, 4, 2)); RoundPool(0, 0, R * 0.55, y + st, V(9, 5, 2, 1)); Statue(g, 0, y + st + V(14, 7, 3, 1), 0, V(32, 16, 8, 4), 4); g.Box(-V(6, 3, 1, 1), y + st, -V(6, 3, 1, 1), V(6, 3, 1, 1), y + st + V(14, 7, 3, 1), V(6, 3, 1, 1), stone2);
            });
        }
        void Stoa()
        {
            int y = P, k = l.Skin, zb = D * 46 / 100, d = Thick(H, l.Order), e = High(H), o = Out(e, l.Order), pad = Pad(d) + V(2, 1, 0, 0), n = Max(3, N), m = Max(2, (int)Round(W / (double)V(64, 32, 16, 8))); var r = Site; var shops = new Rect(r.X0, zb, r.X1, D); Base(r.Grow(pad), y, 0); var sp = Split(e, l.Frieze); int fl = Clamp(F, 1, 3), at = y;
            for (int f = 0; f < fl; f++)
            {
                int h = f == 0 ? H : H * 82 / 100, dd = Thick(h, l.Order), top = at + h; Line(r, 0, at, h, n); foreach (int s in new[] { 1, 3 }) { var q = shops.On(g, s); Pilaster(q, s == 1 ? shops.Lz - dd : 0, at, dd, h, V(2, 1, 1, 1), l.Order, l.Shaft == 4 ? 1 : l.Shaft); } Walls(shops, at, top + sp[0], T, f == 0 ? k : ks0(k), Shell ? 0 : 1); Bays(shops, 0, at, h, T, m, i => f > 0 ? i % 2 == 0 ? 1 : 2 : i == m / 2 && (m & 1) == 1 ? 9 : 3); Bays(shops, 2, at, h, T, m, i => 5); foreach (int s in new[] { 1, 3 }) Bays(shops, s, at, h, T, 1, i => 1); Entab(r, top, e, Max(dd, V(6, 3, 1, 1)), l.Order, l.Frieze, 15, null, n > 1 ? (W - dd) / (double)(n - 1) : 0);
                if (!Shell && Sc < 2) { for (int i = 1; i < m; i++) { int x = r.X0 + W * i / m; g.Box(x - V(3, 2, 0, 0), at, zb + T, x + V(3, 2, 0, 0), top + sp[0], D - T, inner); } for (int i = 0; i < m; i++) Shelf(shops.On(g, 2), Mid(W, m, i) - V(18, 9, 0, 0), at, T, V(36, 18, 0, 0), V(42, 21, 0, 0), i % 3); }
                if (f < fl - 1) { Pave(new Rect(r.X0 + 1, 1, r.X1 - 1, D - 1), top + e, V(4, 2, 1, 1), 0); var q = r.On(g, 0); foreach (var (p, len) in new[] { (q, W), (r.On(g, 1).At(D - zb, 0, 0), zb), (r.On(g, 3), zb) }) { int rh = V(14, 7, 3, 2), b = V(2, 1, 1, 1); for (int x = 0; x < len; x++) for (int j = 0; j < rh; j++) { int w = V(12, 6, 3, 2), i = x % w; if (j < b || j >= rh - b || Sc < 2 && (Abs(i - j * w / rh) < 1 || Abs(w - 1 - i - j * w / rh) < 1) || Sc > 1 && i == 0) p.Set(x, top + e + j, V(2, 1, 0, 0), stone2); } } if (!Shell) Stairs(new Rect(shops.X1 - T - V(110, 55, 0, 0), zb + T, shops.X1 - T, D - T), 2, at, top + e); at = top + e; } else at = top + e;
            }
            Top(r, at, o, Max(1, sp[2] - 1), 1, l.Ped); if (l.Roof == 1) Edge(r, at, o, H / 5, 1); Yard(0, -pad - Run(y) - V(8, 4, 2, 1), W / 2);
        }
        static int ks0(int k) => k == 8 ? 7 : k;
        void Forum()
        {
            int y = V(4, 2, 1, 1), t = T, wd = V(56, 28, 14, 7), k = l.Skin, gw = Even(Min(W * 34 / 100, V(200, 100, 50, 25))), gd = V(56, 28, 14, 7); var r = Site; Pave(r.Grow(V(3, 2, 1, 0)), y, y, 0); var c = new Rect(r.X0 + t + wd, t + wd, r.X1 - t - wd, r.Z1); int e = High(H), o = Out(e, l.Order), nx = Even(Max(4, c.Lx / V(44, 22, 11, 5))), nz = Max(4, c.Lz / V(44, 22, 11, 5)); int top = Court(c, wd, y, H, nx, nz, 11, 1, (x, z) => z < r.Z1 - 1);
            Walls(r, y, top + V(8, 4, 2, 1), t, k, Shell ? 0 : 2); Eave(r, top + V(8, 4, 2, 1), V(5, 3, 1, 1), t); for (int s = 0; s < 4; s++) { var q = r.On(g, s); int len = r.Long(s), m = Max(2, len / V(80, 40, 20, 10)), w = V(10, 5, 2, 1); for (int i = 0; i <= m; i++) { int x = 2 * i > m ? len - w - (m - i) * (len - w) / m : i * (len - w) / m; if (s == 0 && Abs(x + w / 2 - len / 2) < gw / 2 + w) continue; Pilaster(q, x, y, w, top - y + V(3, 2, 1, 0), V(2, 1, 1, 1), l.Order, 1); } }
            // the gate: an arch of honour that breaks through the front walk
            var ga = new Rect(-gw / 2, -gd / 3, gw / 2, gd * 2 / 3); int gh = Max(H * 13 / 10, top - y - V(20, 10, 5, 2)); int ow = Triumph(ga, y, gh, 1, 4, false, true); g.Box(-ow / 2, y, ga.Z0 - 1, ow / 2, y + V(48, 24, 12, 6), c.Z0 - V(1, 1, 0, 0) - Thick(H, l.Order), 0);
            // the temple on its podium at the end
            int up = Pad(Thick(H, l.Order)) + V(2, 1, 0, 0), tw = Even(Min(c.Lx * 62 / 100, V(240, 120, 60, 30))), td = Min(c.Lz * 56 / 100, tw * 15 / 10); var st = new Rect(-tw / 2, r.Z1 - t - V(6, 3, 1, 1) - up - td, tw / 2, r.Z1 - t - V(6, 3, 1, 1) - up); int cw = V(20, 10, 5, 2); On(g.At(0, y, 0), () => { Base(st.Grow(up), P, 0); var q = st.Grow(up); if (l.Base > 2) Steps(q, 0, P, cw, q.Lx - cw, cw, l.Stat > 1 ? 2 : 1); }); Temple(st, y + P, H, Max(4, N), 0, 2); int zf = st.Z0 - up - Run(P) - V(10, 5, 2, 1);
            On(g.At(0, y, 0), () => Yard(0, zf, tw / 2)); if (l.Stat > 1) { int zs = c.Z0 + (zf - c.Z0) * 4 / 10; Pedestal(g, 0, y, zs, V(30, 15, 8, 4), V(28, 14, 7, 3)); if (Sc < 3) Horse(g, 0, y + V(28, 14, 7, 3), zs, Vd(1.7, 0.85, 0.42, 0.2), l.Paint > 1 ? gold : bronze2, bronze3, true); if (Sc < 2) Statue(g, 0, y + V(44, 22, 0, 0), zs + V(4, 2, 0, 0), V(28, 14, 0, 0), 0, l.Paint > 1 ? gold : bronze2, bronze3, gold); if (l.Stat > 2) for (int i = 0; i < nz - 1; i += 2) { int z = c.Z0 + (c.Lz) * (2 * i + 3) / (2 * nz); if (z > r.Z1 - V(60, 30, 15, 8)) break; foreach (int s in new[] { 1, 3 }) { var q = c.On(g, s); int x = s == 1 ? c.Z1 - z : z - c.Z0; Pedestal(q, x, y, V(10, 5, 3, 1), V(12, 6, 3, 2), V(14, 7, 3, 2)); Statue(q.At(x, 0, V(10, 5, 3, 1), 2), 0, y + V(14, 7, 3, 2), 0, V(34, 17, 9, 5), i % 6); } } }
        }

        // ---- arches of honour ----
        /// <summary>An inscription in a frame: as many lines as fit.</summary>
        void Board(Pen q, int x0, int w, int y0, int h, string text)
        {
            int b = V(3, 2, 1, 1), o = V(2, 1, 1, 0); q.Box(x0, y0, -o, x0 + w, y0 + h, 1, stone2); if (h < 3 || w < 6) return; q.Box(x0 + b, y0 + b, -o, x0 + w - b, y0 + h - b, 0, 0); q.Box(x0 + b, y0 + b, 0, x0 + w - b, y0 + h - b, 1, stone); int free = w - 2 * b - V(4, 2, 0, 0), tall = h - 2 * b; var words = (text ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); if (words.Length == 0) return;
            for (int font = 0; font < 2; font++)
            {
                var lines = new List<string[]>(); string now = ""; bool fits = true; foreach (var word in words) { string next = now.Length == 0 ? word : now + " " + word; var rows = font == 0 ? Letters(next) : TinyLetters(next); if (rows[0].Length <= free) { now = next; continue; } if (now.Length == 0) { fits = false; break; } lines.Add(font == 0 ? Letters(now) : TinyLetters(now)); now = word; if ((font == 0 ? Letters(word) : TinyLetters(word))[0].Length > free) { fits = false; break; } } if (!fits) continue; lines.Add(font == 0 ? Letters(now) : TinyLetters(now));
                int lh = lines[0].Length, gap = Min(4, Max(1, (tall - lines.Count * lh) / (lines.Count + 1))); if (lines.Count * lh + (lines.Count - 1) > tall) continue; int size = 1, wide = 0; foreach (var r in lines) wide = Max(wide, r[0].Length); while ((size + 1) * wide <= free && (size + 1) * (lines.Count * (lh + 1) + 1) <= tall) size++; gap = Min(4 * size, Max(1, (tall - lines.Count * lh * size) / (lines.Count + 1))); int all = lines.Count * lh * size + (lines.Count - 1) * gap, y = y0 + b + (tall + all) / 2; foreach (var r in lines) { int lw = r[0].Length * size, x = x0 + (w - lw) / 2; for (int j = 0; j < lh * size; j++) for (int i = 0; i < lw; i++) if (r[j / size][i / size] == '#') q.Set(x + lw - 1 - i, y - 1 - j, 0, letter); y -= lh * size + gap; } return;
            }
            for (int j = y0 + b + (tall > 2 ? 1 : 0); j < y0 + h - b; j += 2) for (int i = 0; i < free; i++) if (Hash(i / 2, j, seed) > 0.25) q.Set(x0 + b + V(2, 1, 0, 0) + i, j, 0, letter);
        }
        /// <summary>An arch of honour on r: n openings (1 or 3) in its front, cross: one from side to side as well. Returns the width of the middle opening.</summary>
        int Triumph(Rect r, int y, int h, int n, int cols, bool cross, bool attic)
        {
            int k = StoneSkin, hp = Max(V(10, 5, 3, 1), h * 20 / 100), hc = h - hp, d = Thick(hc, l.Order), e = High(hc), o = Out(e, l.Order), pad = Pad(d), ring = V(6, 3, 2, 1); bool free = (n == 3 || l.Shaft == 4 || l.Stat > 2) && l.Order > 0; int pr = cols < 1 ? 0 : free ? d + V(3, 2, 1, 1) : Max(1, d * 6 / 10), main = 0; var ar = r.Grow(-V(3, 2, 1, 0)); int ya = y + h + e, ha = Max(V(24, 12, 6, 3), h * 42 / 100);
            Mass(r, y, y + hp, k); g.Box(r.X0, y + hp, r.Z0, r.X1, y + h + e, r.Z1, Core(k)); Walls(r, y + hp, y + h, V(3, 2, 1, 1), k, 0); Entab(r, y + h, e, V(4, 2, 1, 1), l.Order, l.Frieze == 2 && attic ? 1 : l.Frieze, 15, null, 0, 0); if (attic) { g.Box(ar.X0, ya, ar.Z0, ar.X1, ya + ha, ar.Z1, Core(k)); Walls(ar, ya, ya + ha, V(3, 2, 1, 1), k, 0); int c1 = V(6, 3, 2, 1); Ring(ar, ya, Sock(), 1); Ring(ar, ya + ha - c1, Cornice(c1, l.Order), V(3, 2, 1, 1)); Pave(ar, ya + ha, 1, 0); }
            for (int f = 0; f < 4; f++)
            {
                var q = r.On(g, f); int len = r.Long(f), dep = r.Long(f + 1); bool face = (f & 1) == 0 || cross; int ow = !face ? 0 : n == 3 ? Even(len * 28 / 100) : Even(len * (cross ? 42 : 40) / 100), sw = n == 3 && face ? Even(Min(len * 15 / 100, h * 8 / 10)) : 0; ow = Min(ow, Max(2, 2 * (h - hp - ring) - V(20, 10, 4, 2) & ~1)); if (f == 0) main = ow; int ys = y + h - V(6, 3, 1, 1) - ring - ow / 2, y0 = y; if (face && ys < y + hp) { ys = y + hp + 1; }
                if (face) { q.Box(len / 2 - ow / 2, y, -V(9, 5, 3, 2), len / 2 + ow / 2, y + hp + 1, 1, 0); Arch(q, len / 2 - ow / 2, ow, y0, ys, 0, dep, ring, V(1, 1, 1, 0), 2, true, true); if (f == 0 || cross && f == 1) Soffit(q, len / 2, ys, ow / 2, dep); }
                int side = n == 3 ? (len - ow) / 2 - (len - ow - 2 * sw) / 4 - sw / 2 : 0; if (sw > 0) foreach (int c in new[] { side - 0, len - side }) { int s2 = y + h * 40 / 100; q.Box(c - sw / 2, y, -V(9, 5, 3, 2), c + sw / 2, y + hp + 1, 1, 0); Arch(q, c - sw / 2, sw, y0, s2, 0, dep, V(4, 2, 1, 1), V(1, 1, 0, 0), 2, true, true); int ey = s2 + sw / 2 + V(12, 6, 2, 1), en = Min(sw, y + h - ey - V(6, 3, 1, 1)); if (en > 4) { q.Box(c - sw / 2 - V(2, 1, 0, 0), ey - V(3, 2, 1, 1), -1, c + sw / 2 + V(2, 1, 0, 0), ey - V(1, 1, 0, 0), 1, stone2); if (((en ^ sw) & 1) != 0) en--; Emblem(q, c - en / 2, ey, en, f == 0 ? 2 : 0, V(2, 1, 1, 1), stone2, shade, stone3); } }
                if (n == 1 && face) { int en = Even((int)((ow / 2 + ring) * 0.3)); if (Sc < 3 && en > 4) foreach (int s in new[] { -1, 1 }) { int c = len / 2 + s * (ow / 2 + ring - en / 2); Emblem(q, c - en / 2, y + h - V(4, 2, 1, 1) - en, en, 0, V(2, 1, 1, 1), stone2, shade, stone3); } }
                // columns on pedestals, the blocks they carry, statues or strips on the attic
                var xs = new List<int>(); if (cols > 0) { if (n == 3) { if (face) { int pier = (len - ow - 2 * sw) / 4; xs.Add(pier / 2 - d / 2); xs.Add(pier + sw + pier + (pier) / 2 - d / 2 - pier + 0); } else { xs.Add(V(4, 2, 1, 0)); } } else if (face) { int pw = (len - ow) / 2; if (cols >= 4 && pw > 2 * d + V(10, 5, 2, 0)) { xs.Add(pad + V(1, 1, 0, 0)); xs.Add(pw - d - ring - pad); } else xs.Add(pw / 2 - d / 2); } else xs.Add(pad + V(1, 1, 0, 0)); }
                int half = xs.Count; for (int i = 0; i < half; i++) xs.Add(len - d - xs[i]);
                foreach (int x in xs)
                {
                    if (!face && len < 4 * d) break; int p = pr; On(q, () => { Mass(new Rect(x - pad, -p - pad, x + d + pad, 1), y, y + hp); Entab(new Rect(x, -p, x + d, 1), y + h, e, p + 1, l.Order, 1, 11, null, 0, 0); }); Column(q, x, y + hp, -p, hc, d, l.Order, l.Shaft, 1); if (free) Pilaster(q, x, y + hp, d, hc, V(1, 1, 0, 0), l.Order, 1);
                    if (!attic) continue; int cx = x + d / 2; if (l.Stat > 1 && free) Statue(q, cx, ya, -p + d / 2, Even(Min(ha * 11 / 10, V(56, 28, 14, 7))), (x * 7 + f) % 2 == 0 ? 1 : 0, l.Paint > 1 ? gold : (byte)0); else if (Sc < 3) q.Box(cx - d / 2, ya, 0, cx - d / 2 + d, ya + ha - V(6, 3, 2, 1), V(2, 1, 1, 1), stone2);
                }
                if (!attic) continue; int by = ya + V(8, 4, 2, 1), bh = ha - V(18, 9, 5, 2); if (face && bh > 1) { int bw = n == 3 ? Even(Min(len * 42 / 100, len - 2 * (xs.Count > 1 ? xs[1] + d + V(10, 5, 2, 1) : 0))) : Even(Min(len - V(12, 6, 3, 2), ow + V(30, 15, 7, 3))); if (n == 1 && cols >= 4 && xs.Count > 3 && free) bw = Min(bw, xs[2 + (xs.Count == 4 ? 1 : 0)] < 0 ? bw : len - 2 * (xs[1] + d + V(8, 4, 2, 1))); if (bw > V(20, 10, 5, 3)) Board(ar.On(g, f), ar.Long(f) / 2 - bw / 2, bw, by, bh, Words); if (n == 3 && Sc < 3) foreach (int c in new[] { side, len - side }) { int w = Even(sw + V(8, 4, 1, 1)); var p = ar.On(g, f); int ax = c - (len - ar.Long(f)) / 2; p.Box(ax - w / 2, by, -V(1, 1, 0, 0), ax + w / 2, by + bh, 1, stone2); int en = Even(Min(w - V(6, 3, 1, 1), bh - V(4, 2, 0, 0))); if (en > 4) Emblem(p.At(0, 0, -V(1, 1, 0, 0)), ax - en / 2, by + (bh - en) / 2, en, 1, V(1, 1, 1, 1), stone, shade, stone3); } }
                else if (!cross && Sc < 2) { int en = Even(Min(len / 2, h / 4)); q.Box(len / 2 - en / 2 - V(4, 2, 0, 0), y + hp + hc / 2 - en / 2 - V(4, 2, 0, 0), -1, len / 2 + en / 2 + V(4, 2, 0, 0), y + hp + hc / 2 + en / 2 + V(4, 2, 0, 0), 1, stone2); Emblem(q.At(0, 0, -1), len / 2 - en / 2, y + hp + hc / 2 - en / 2, en, 0, 1, stone, shade, stone3); }
            }
            if (!attic) return main; int yt = ya + ha, tw = Even(Min(r.Lx / 3, Min(V(64, 32, 16, 8), r.Lz))); if (l.Acro == 5) { g.Box(-tw / 2 - V(2, 1, 0, 0) + r.Mx, yt, r.Mz - tw / 2, r.Mx + tw / 2 + V(2, 1, 0, 0), yt + V(6, 3, 1, 1), r.Mz + tw / 2, stone2); Quadriga(g, r.Mx, yt + V(6, 3, 1, 1), r.Mz - tw / 8, tw); foreach (int s in new[] { -1, 1 }) Bird(g, r.Mx + s * (ar.Lx / 2 - V(10, 5, 3, 1)), yt, r.Mz, V(20, 10, 5, 3), l.Paint > 1 ? gold : bronze2); } else if (l.Acro > 1) { int hh = V(30, 15, 8, 4); foreach (int s in new[] { -1, 1 }) foreach (int z in cross ? new[] { ar.Z0 + V(8, 4, 2, 1), ar.Z1 - V(8, 4, 2, 1) } : new[] { r.Mz }) Finial(r.Mx + s * (ar.Lx / 2 - V(8, 4, 2, 1)), yt, z, hh, s < 0 ? 1 : 2); if (cross) Finial(r.Mx, yt, r.Mz, hh * 14 / 10, 3); else Finial(r.Mx, yt, r.Mz, hh, 3); } return main;
        }
        /// <summary>The figure chosen for roof edges, on a small foot.</summary>
        void Finial(int x, int y, int z, int h, int look) { int w = Even(Max(2, h * 4 / 10)), b = V(5, 3, 1, 1), k = l.Acro; if (k < 2) return; Pedestal(g, x, y, z, w, b); y += b; if (k == 2) Palmette(g, x, y, z, h); else if (k == 4) Bird(g, x, y, z, h, l.Paint > 1 ? gold : bronze2); else if (k == 6) Urn(g, x, y, z, h); else Statue(g, x, y, z, h, look, l.Paint > 1 ? gold : (byte)0); }
        /// <summary>Coffers in the vault of a passage: c its middle, R its radius.</summary>
        void Soffit(Pen q, int c, int ys, int R, int dep)
        {
            if (Sc > 1) return; int k = V(12, 6, 0, 0), b = V(2, 1, 0, 0), n = Max(3, (int)Round(PI * R / k)) | 1; for (int s = -R - 3; s < R + 3; s++) for (int j = 0; j < R + 3; j++) { double d = Sqrt(Sq(s + 0.5) + Sq(j + 0.5)); if (d < R || d >= R + b + 1) continue; double an = Atan2(j + 0.5, s + 0.5) / PI * n, f = an - Floor(an); bool rib = Min(f, 1 - f) * PI * R / n < b; for (int z = V(6, 3, 0, 0); z < dep - V(6, 3, 0, 0); z++) { int m = Mod(z - dep / 2, k); bool r2 = m < b || m >= k - b; if (rib || r2) { if (d < R + 1) q.Set(c + s, ys + j, z, stone2); continue; } if (d < R + b) q.Set(c + s, ys + j, z, 0); else q.Set(c + s, ys + j, z, Abs(m - k / 2) < b && Abs(f - 0.5) * PI * R / n < b ? (l.Paint > 1 ? gold : stone2) : l.Paint > 1 ? blue : shade); } }
        }
        void ArchSite(int n, bool cross) { int y = P; var r = Site; Base(r.Grow(V(12, 6, 3, 2) + Pad(Dm)), y, 0); if (cross) { int w = Even(W * 42 / 100); Pave(r, y, 1, 0); } Triumph(r, y, H, n, l.N, cross, l.Roof != 2); Yard(0, -V(28, 14, 7, 4), W / 2); }

        /// <summary>A show front before the wall r: storeys of columns in pairs with blocks and gables of their own, below na of them, above between those. doors: doors in the lower gaps, else niches everywhere. Returns its top.</summary>
        int Screen(Rect r, int y, int fl, int na, int dep, int t, bool doors)
        {
            var f = r.On(g, 0); int len = r.Lx, at = y; double bw = len / (double)na;
            for (int lv = 0; lv < fl; lv++)
            {
                int h = lv == 0 ? H : (int)(H * Pow(0.86, lv)), d = Thick(h, l.Order), e = High(h), aw = Even((int)(bw * 0.52)), nw = Even(Max(V(14, 7, 3, 2), aw - 2 * d - V(4, 2, 1, 0))), n = (lv & 1) == 0 ? na : na - 1, top = at + h + e; bool last = lv == fl - 1;
                void House(int c, int w, bool gable) { var er = new Rect(r.X0 + c - w / 2, r.Z0 - dep, r.X0 + c + w / 2, r.Z0 + 1); foreach (int x in w > d ? new[] { 0, w - d } : new[] { 0 }) { Column(er.On(g, 0), x, at, 0, h, d, l.Order, l.Shaft); Pilaster(f, c - w / 2 + x, at, d, h, V(2, 1, 1, 0), l.Order, l.Shaft == 4 ? 4 : 1); } Entab(er, at + h, e, dep, l.Order, l.Frieze == 2 ? 5 : l.Frieze, 11, null, 0, 0); if (!gable) return; int oo = Out(e, l.Order); Roof(new Rect(er.X0 - oo, er.Z0 - oo, er.X1 + oo, r.Z0), top, 10, 2); Pediment(er, 0, top, oo, Max(1, Split(e, l.Frieze)[2] - 1), dep, Sc < 2 ? 2 : 1, l.Order, 2); }
                void Hole(int c, int look, bool door)
                {
                    if (door) { int dh = Even(h * 62 / 100), dw = Even(Min((int)((bw - aw) * 0.8), Max(V(12, 6, 3, 2), dh / 2))); if (c == len / 2) dh = Even(h * 7 / 10); Door(f, c - dw / 2, dw, at, dh, t, l.Door); int wy = at + dh + V(18, 9, 3, 2), wh = at + h - wy - V(4, 2, 1, 1); if (wh > 1 && l.Win > 1) Window(f, c - dw / 2, dw, wy, wh, t, 4); return; }
                    int y0 = at + V(8, 4, 1, 1), ys = at + h * 60 / 100; if (Sc == 3) f.Box(c - nw / 2, y0, 0, c + nw / 2, ys + 1, 1, stone3); else Arch(f, c - nw / 2, nw, y0, ys, 0, t - V(3, 2, 1, 0), V(3, 2, 1, 0), V(1, 1, 0, 0), 2, false, false); if (l.Stat > 1) { bool on = nw < V(20, 10, 5, 3); int z = Sc == 3 ? -1 : on ? -(dep - d) / 2 : Max(1, t / 2 - 1), foot0 = on ? at : y0; Pedestal(f, c, foot0, z, V(12, 6, 3, 2), V(8, 4, 1, 1)); Statue(f, c, foot0 + V(8, 4, 1, 1), z, Min(ys + nw / 2 - foot0 - V(12, 6, 2, 1), V(48, 24, 12, 6)), look); } else if (l.Win > 1 && doors && lv > 0) Window(f, c - nw / 2, nw, at + h * 3 / 10, h * 45 / 100, t, l.Win);
                }
                for (int i = 0; i < n; i++)
                {
                    int c = (lv & 1) == 0 ? Mid(len, na, i) : (Mid(len, na, i) + Mid(len, na, i + 1)) / 2; Hole(c, (i * 2 + lv * 3 + 2) % 6, false); House(c, aw, last && fl > 1); if ((lv & 1) == 0 && i == na - 1) continue; int m = (lv & 1) == 0 ? (c + Mid(len, na, i + 1)) / 2 : Mid(len, na, i + 1); if ((lv & 1) == 1 && i == n - 1) continue;
                    if (lv == 0) Hole(m, 0, doors); else if (l.Win > 1 && doors) { int w = Even(Min(nw, V(18, 9, 4, 2))); Window(f, m - w / 2, w, at + h * 3 / 10, h * 45 / 100, t, l.Win); }
                }
                if ((lv & 1) == 1) foreach (int c in new[] { d / 2 + (Mid(len, na, 0) - aw / 2), len - d / 2 - (Mid(len, na, 0) - aw / 2) }) { House(c, d, false); if (last && l.Stat > 1) Statue(g, r.X0 + c, top, r.Z0 - dep + d / 2 + 1, V(30, 15, 8, 4), 1); }
                at = top;
            }
            return at;
        }

        // ---- bowls of seats ----
        /// <summary>Where a place lies in a bowl: d inwards from its outer line, u from the middle of its bay, b to the nearest pier, s along the line from the gate; aisle: there is a stair at that pier.</summary>
        delegate void Place(double x, double z, out double d, out double u, out double b, out double s, out bool aisle);
        /// <summary>Storeys of arcades round tiers of seats: fl storeys, the seats bd deep from the outer line to the arena, the arena wall ph high. gate(x, z): how far from the middle line of a way in. cut(z): how far from the end of the seats.</summary>
        void Bowl(Rect box, Place at, int y, int fl, int bd, int ph, int attic, double open, Func<int, int, double> gate, Func<int, double> cut = null, double half = 1e9, int gw = 0, bool pave = false)
        {
            int k = StoneSkin == 1 && l.Skin > 6 ? 7 : l.Skin, tw = V(10, 5, 2, 1), t2 = V(6, 3, 2, 1), d0 = Thick(H, l.Order), e = High(H), lv = H + e, pad = Pad(d0), hb = BaseHigh(d0), hc = CapHigh(d0, Min(3, l.Order)), o = Out(e, l.Order), pr = Max(o, d0 / 2 + pad); if (gw == 0) gw = V(30, 15, 7, 3);
            var sp = Split(e, 1); var rows = Beam(sp[0], l.Order); for (int i = 0; i < sp[1]; i++) rows.Add(new Row(0, stone)); rows.AddRange(Cornice(sp[2], l.Order)); var cap = Cornice(V(5, 3, 1, 1), 1); int ds = tw + gw + t2, yc = fl == 1 ? y + lv : y + (fl - 1) * lv, wt = y + fl * lv + attic; double rd = Vd(13, 7, 4, 2); int nr = Max(1, (int)((bd - t2 - ds) / rd)); rd = (bd - t2 - ds) / (double)nr; double rh = (yc - y - ph) / (double)nr;
            int ow = Even((int)(open * 0.56)), wayW = V(34, 17, 8, 4), wayH = V(30, 15, 8, 4), ring = V(5, 3, 1, 1), run = lv / Step * Tread, gap = V(38, 19, 0, 0), hcol = Max(V(34, 17, 9, 4), H * 72 / 100), bh = V(7, 4, 2, 1), dc = Thick(hcol, Min(3, l.Order)), slab = V(8, 4, 2, 1), ov = V(4, 2, 1, 1), big = wt + V(16, 8, 4, 2) + Rise(gw + t2); var c = new byte[big + 8]; byte sand = g.C(0xdcc391), sand2 = g.C(0xd0b47e); int crown = y + wayH + wayW / 2 + V(5, 3, 1, 1);
            void Fill(int a0, int a1, byte v) { for (int j = Max(0, a0); j < a1 && j < c.Length; j++) c[j] = v; }
            for (int x = box.X0 - pr; x < box.X1 + pr; x++) for (int z = box.Z0 - pr; z < box.Z1 + pr; z++)
                {
                    double end = cut == null ? 1e9 : cut(z); if (end < 0) continue; at(x + 0.5, z + 0.5, out double d, out double u, out double b, out double s, out bool aisle); if (d < -pr) continue;
                    if (d >= bd) { g.Box(x, 0, z, x + 1, y - 1, z + 1, stone3); g.Set(x, y - 1, z, pave ? Paving(box, x, z, 1, V(16, 8, 4, 2)) : Noise(x / Vd(9, 5, 3, 2) + 40, z / Vd(9, 5, 3, 2) + 40, seed) < 0.42 ? sand2 : sand); continue; }
                    Array.Clear(c, 0, c.Length); double lat = gate(x, z); bool way = lat < wayW / 2.0, by = lat < wayW / 2.0 + t2; int si = (int)s; double au = Abs(u);
                    if (d < 0)
                    {
                        double q = -d; if (q <= V(3, 2, 1, 1)) Fill(0, y + V(6, 3, 1, 1), stone2);
                        for (int f = 0; f < fl; f++) { int yf = y + f * lv; double rr = Sqrt(b * b + Sq(q - 0.5)), bx = Max(b, q); if (rr <= d0 / 2.0) Fill(yf + hb, yf + H - hc, l.Shaft == 3 && f == 0 ? foot : l.Shaft == 4 ? (Hash(si / 2, f, seed) < 0.3 ? vein2 : vein) : l.Shaft == 2 && d0 >= 6 && (si & 1) == 1 ? stone3 : stone); if (bx <= d0 / 2.0 + pad) { Fill(yf, yf + hb, stone2); Fill(yf + H - hc, yf + H, stone2); } for (int i = 0; i < rows.Count; i++) { var r = rows[i]; int p = r.T == 0 || Mod(si, r.T + r.G) < r.T ? r.P : r.Q; if (q <= p) c[yf + H + i] = p == r.Q && r.C2 != 0 ? r.C2 : r.C; } if (q <= V(1, 1, 0, 0) && !(f == 0 && way)) { int ys = yf + H - V(8, 4, 2, 1) - ow / 2 - ring; for (int j = ys - V(4, 2, 1, 1); j < yf + H; j++) { double v = j + 0.5 - ys, dd = v < 0 ? au : Sqrt(u * u + v * v); if (dd >= ow / 2.0 && dd < ow / 2.0 + ring) c[j] = v < 0 || Mod((int)(Atan2(Max(0, v), au) * ow / V(12, 7, 6, 4)), 2) == 0 ? stone2 : stone; } } }
                        for (int i = 0; i < cap.Count; i++) if (q <= cap[i].P) c[wt - cap.Count + i] = cap[i].C; if (attic > 0 && Sc < 2 && b < V(3, 2, 0, 0) && q <= V(4, 2, 0, 0)) { Fill(wt - V(22, 11, 0, 0), wt - V(16, 8, 0, 0), stone2); } if (attic > 0 && Sc < 2 && b < 1 && q > V(1, 0, 0, 0) && q <= V(3, 1, 0, 0) && l.Acro < 2) Fill(wt - V(16, 8, 0, 0), wt + V(34, 17, 0, 0), wood[1]);
                    }
                    else if (d < tw)
                    {
                        Fill(0, y, stone3); for (int j = y; j < wt; j++) c[j] = d < 1 ? Skin(k, si, j - y, 1 << 20, 9999, out _) : d >= tw - 1 ? stone : Core(k); for (int i = 0; i < cap.Count; i++) c[wt - 1 - i] = stone2;
                        for (int f = 0; f < fl; f++) { int yf = y + f * lv, ys = yf + H - V(8, 4, 2, 1) - ow / 2 - ring; if (f == 0 && by) continue; int from = f == 0 ? yf : yf + V(12, 6, 3, 1); for (int j = from; j < ys + ow / 2 + ring; j++) { double v = j + 0.5 - ys, dd = v < 0 ? au : Sqrt(u * u + v * v); if (dd < ow / 2.0) c[j] = 0; } if (f > 0 && au < ow / 2.0) c[from - 1] = stone2; }
                        if (attic > V(14, 7, 4, 2) && au < Vd(7, 3.5, 1.6, 0.8)) { int m = y + fl * lv + (attic - cap.Count) / 2; for (int j = m - V(6, 3, 1, 1); j < m + V(6, 3, 1, 1); j++) c[j] = Sc > 2 ? shade : (byte)0; }
                    }
                    else
                    {
                        int hs = yc; Fill(0, y, stone3); c[y - 1] = stone; if (d < ds - t2)
                        {
                            for (int f = 0; f < Max(1, fl - 1); f++) { int tp = y + (f + 1) * lv, spring = tp - Fs - V(3, 2, 1, 1) - gw / 2; double m = tw + gw / 2.0; for (int j = spring; j < tp; j++) if (j >= tp - Fs || Sq(d - m) + Sq(j + 0.5 - spring) >= Sq(gw / 2.0)) c[j] = j == tp - 1 ? (Hash(si / V(16, 8, 4, 2), (int)(d / V(16, 8, 4, 2)), seed) < 0.3 ? stone2 : stone) : inner; }
                            if (Sc < 2 && !Shell) for (int f = 0; f < Max(1, fl - 1); f++)
                                {
                                    // stairs along the inner side of the gallery, on both sides of the gates
                                    double a0 = wayW / 2.0 + V(14, 7, 0, 0) + f * (run + V(30, 15, 0, 0)), q = Min(s, half - s) - a0; int yf = y + f * lv, n = lv / Step; if (q < 0 || q >= run + V(2, 1, 0, 0)) continue; int st = yf + (int)Round(lv * (Min(n - 1, (int)(q / Tread)) + 1) / (double)n); bool hole = st + gap > yf + lv; if (d >= tw + gw / 2.0 && q < run) { for (int j = st; j < Min(c.Length, st + gap); j++) if (j < yf + lv || j > yf + lv + V(18, 9, 0, 0)) c[j] = 0; Fill(Max(yf, st - V(10, 5, 0, 0)), st - 1, stone3); c[st - 1] = stone2; } else if (hole && d >= tw + gw / 2.0 - V(2, 1, 0, 0) && d < tw + gw / 2.0 && ((int)q % V(8, 4, 0, 0) < V(2, 1, 0, 0))) Fill(yf + lv, yf + lv + V(14, 7, 0, 0), wood[1]); if (hole && d >= tw + gw / 2.0 - V(2, 1, 0, 0) && d < tw + gw / 2.0) Fill(yf + lv + V(14, 7, 0, 0), yf + lv + V(16, 8, 0, 0), wood[0]);
                                }
                        }
                        else if (d < ds) { Fill(y, yc, stone); if (!by && au < Vd(9, 4.5, 2, 1) && Sc < 3) Fill(y, y + V(38, 19, 9, 4), 0); if (fl > 1) { double rr = Sqrt(b * b + Sq(d + 0.5 - (ds - t2 / 2.0))), bx = Max(b, Abs(d + 0.5 - (ds - t2 / 2.0))); if (rr <= Max(0.8, dc / 2.0)) Fill(yc, yc + hcol, l.Shaft == 3 ? stone2 : stone); if (bx <= dc / 2.0 + 1) { Fill(yc, yc + V(2, 1, 1, 0), stone2); Fill(yc + hcol - V(3, 2, 1, 1), yc + hcol, stone2); } Fill(yc + hcol, yc + hcol + bh, stone2); } }
                        else if (d < bd - t2)
                        {
                            double f = (bd - t2 - d) / rd; int r = Min(nr - 1, (int)f); hs = y + ph + (int)Round((r + 1) * rh); f -= r; bool ail = aisle && b < Vd(8, 4, 1.6, 0.9); if (ail && f < 0.5) hs -= (int)Round(rh / 2); int th = Max(slab, (int)rh + V(3, 2, 1, 1)); if (b < Vd(4, 2, 1, 0.8)) Fill(y, hs, stone3); else Fill(Max(y, hs - th), hs, stone3); c[hs - 1] = ail ? stone3 : f < Vd(2, 1, 1, 1) / rd ? stone2 : f > 0.6 && Sc < 2 ? stone3 : stone; if (rh > 3 && f < 1.01 / rd) Fill(hs - (int)rh, hs - 1, stone);
                        }
                        else { hs = y + ph; Fill(0, y + ph + V(11, 6, 2, 1), stone); c[y + ph + V(11, 6, 2, 1) - 1] = stone2; if (d >= bd - 1.4) { int w = V(40, 20, 10, 5), q = Mod(si, w), m = Min(q, w - 1 - q); for (int j = y + V(5, 3, 1, 1); j < y + ph + V(6, 3, 1, 0); j++) c[j] = Min(m, Min(j - y - V(5, 3, 1, 1), y + ph + V(5, 2, 0, -1) - j)) < V(2, 1, 1, 0) ? line : (si / w & 1) == 0 ? foot : vein; } }
                        // the ways in under the seats
                        if (by && d >= ds - t2) { if (hs < crown || d >= bd - t2) { Fill(y, crown, stone); c[crown - 1] = stone2; if (lat >= wayW / 2.0 + t2 - V(3, 2, 1, 1) || d >= bd - V(3, 2, 1, 1)) Fill(crown, crown + V(11, 6, 2, 1), stone2); } }
                        if (end < t2 && d >= tw) { Fill(0, Max(hs, crown * 0) + V(11, 6, 2, 1), stone); c[hs + V(11, 6, 2, 1) - 1] = stone2; }
                        if (fl > 1 && d < ds + ov) { int e0 = (int)(ds + ov - d), h = yc + hcol + bh + Rise(e0), top = Tile(si, e0, out int up); Fill(h - Slab0 + 1, h, wood[2]); Fill(h, h + 1 + up, (byte)top); }
                    }
                    if (by && (d < tw || d >= ds - t2)) for (int j = y; j < crown + 2; j++) { double v = j + 0.5 - y - wayH, dd = v < 0 ? lat : Sqrt(lat * lat + v * v); if (dd < wayW / 2.0) c[j] = d >= bd - V(4, 2, 1, 1) && d < bd - V(2, 1, 0, 0) && !(a["door"] == 0 && Sc == 0 && v < 0 && lat < wayW / 2.0 - 4) && Sc < 3 ? (Mod((int)lat, V(5, 3, 2, 2)) < V(2, 1, 1, 1) || Mod(j - y, V(9, 5, 3, 3)) < V(2, 1, 1, 1) ? wood[1] : (byte)0) : (byte)0; else if (d < 1 && dd < wayW / 2.0 + ring && d >= -1) c[j] = stone2; }
                    byte old = 0; int start = 0; for (int j = 0; j <= c.Length; j++) { byte v = j < c.Length ? c[j] : (byte)0; if (v == old) continue; if (old != 0) g.Box(x, start, z, x + 1, j, z + 1, old); old = v; start = j; }
                }
        }
        /// <summary>The box of the one who pays for the games: a roof on four columns.</summary>
        void Tribune(Rect r, int y, int h)
        {
            int d = Thick(h, 4), e = High(h), o = Out(e, 4); Pave(r, y, V(3, 2, 1, 1), 1); foreach (int s in new[] { 0, 2 }) Line(r, s, y, h, 2, 0, 9, 4, 4); Entab(r, y + h, e, Max(d, V(6, 3, 1, 1)), 4, 5); var R = r.Grow(o); int peak = Roof(R, y + h + e, 10); foreach (int s in new[] { 0, 2 }) Pediment(r, s, y + h + e, o, Max(1, Split(e, 5)[2] - 1), T, 3, 4); Bird(g, r.Mx, peak, r.Z0 + V(4, 2, 1, 1), V(18, 9, 5, 3), gold); Cloth(g, r.Mx, y - V(34, 17, 8, 4), r.Z0 - 1, V(28, 14, 6, 4), V(34, 17, 8, 4), 1);
            if (Sc > 1) return; g.Box(r.Mx - V(8, 4, 0, 0), y, r.Mz, r.Mx + V(8, 4, 0, 0), y + V(8, 4, 0, 0), r.Mz + V(12, 6, 0, 0), foot); g.Box(r.Mx - V(8, 4, 0, 0), y, r.Mz + V(10, 5, 0, 0), r.Mx + V(8, 4, 0, 0), y + V(24, 12, 0, 0), r.Mz + V(13, 7, 0, 0), gold);
        }
        void Amphitheatre()
        {
            double a1 = W / 2.0, b1 = D / 2.0; int y = V(4, 2, 1, 1), fl = Clamp(F, 1, 4), m = Max(2, (int)Round(Max(12, N) / 4.0)), bd = Min((int)(b1 * (fl > 2 ? 0.74 : 0.66)), (int)b1 - V(40, 20, 10, 5)); const int K = 512; var arc = new double[K + 1]; for (int i = 1; i <= K; i++) { double p0 = (i - 1) * PI / 2 / K, p1 = i * PI / 2 / K; arc[i] = arc[i - 1] + Sqrt(Sq(a1 * (Sin(p1) - Sin(p0))) + Sq(b1 * (Cos(p1) - Cos(p0)))); }
            double Q = arc[K], bw = Q / m; void At(double x, double z, out double d, out double u, out double b, out double s, out bool aisle)
            {
                // the nearest point of the ellipse
                double px = Abs(x), pz = Abs(z - b1), tx = 0.7071, tz = 0.7071; for (int i = 0; i < 4; i++) { double ex = (a1 * a1 - b1 * b1) * tx * tx * tx / a1, ez = (b1 * b1 - a1 * a1) * tz * tz * tz / b1, rr = Sqrt(Sq(a1 * tx - ex) + Sq(b1 * tz - ez)), q = Max(1e-6, Sqrt(Sq(px - ex) + Sq(pz - ez))); tx = Clamp(((px - ex) * rr / q + ex) / a1, 0, 1); tz = Clamp(((pz - ez) * rr / q + ez) / b1, 0, 1); double t = Max(1e-9, Sqrt(tx * tx + tz * tz)); tx /= t; tz /= t; }
                double f = Atan2(tx, tz) / (PI / 2) * K; int k = Clamp((int)f, 0, K - 1); double v = (arc[k] + (arc[k + 1] - arc[k]) * (f - k)); d = Sqrt(Sq(px - a1 * tx) + Sq(pz - b1 * tz)); if (Sq(px / a1) + Sq(pz / b1) > 1) d = -d; double w = v / bw, n = Round(w); u = (w - n) * bw; b = bw / 2 - Abs(u); aisle = ((int)Floor(w) & 1) == 0; s = z < b1 ? v : 2 * Q - v;
            }
            Bowl(new Rect(-W / 2, 0, W / 2, D), At, y, fl, bd, V(26, 13, 7, 3), V(34, 17, 9, 4), bw, (x, z) => Min(Abs(x + 0.5), z > b1 - W * 0.12 && z < b1 + W * 0.12 ? Abs(z + 0.5 - b1) : 1e9), null, 2 * Q); int z1 = D - bd + V(4, 2, 1, 1); if (l.Stat > 0) Tribune(new Rect(-V(34, 17, 9, 4), z1, V(34, 17, 9, 4), z1 + V(48, 24, 12, 6)), y + V(30 + 17 + 5, 26, 13, 7), V(44, 22, 11, 6)); Yard(0, -V(16, 8, 4, 2), V(64, 32, 16, 8));
        }
        void Arena()
        {
            int y = V(4, 2, 1, 1), fl = Clamp(F, 1, 4), nx = Max(3, N) | 1, nz = Max(3, (int)Round(D / (W / (double)nx))) | 1, bd = Min(Min(W, D) * (fl > 2 ? 36 : 31) / 100, Min(W, D) / 2 - V(40, 20, 10, 5)); double bx = W / (double)nx, bz = D / (double)nz;
            void At(double x, double z, out double d, out double u, out double b, out double s, out bool aisle)
            {
                double dx = W / 2.0 - Abs(x), dz = D / 2.0 - Abs(z - D / 2.0); d = Min(dx, dz); bool front = dz < dx; double p = front ? x : z - D / 2.0, bw = front ? bx : bz, w = p / bw, n = Round(w); u = (w - n) * bw; b = bw / 2 - Abs(u); aisle = ((int)Floor(Abs(w)) & 1) == 0; s = !front ? W / 2.0 + z : z < D / 2.0 ? Abs(x) : W + D - Abs(x);
            }
            Bowl(new Rect(-W / 2, 0, W / 2, D), At, y, fl, bd, V(26, 13, 7, 3), V(20, 10, 5, 2), Min(bx, bz), (x, z) => Min(Abs(x + 0.5), Abs(z + 0.5 - D / 2.0) < W * 0.2 ? Abs(z + 0.5 - D / 2.0) : 1e9), null, W + D); int z1 = D - bd + V(4, 2, 1, 1); Tribune(new Rect(-V(34, 17, 9, 4), z1, V(34, 17, 9, 4), z1 + V(48, 24, 12, 6)), y + V(52, 26, 13, 7), V(44, 22, 11, 6)); int top = y + fl * (H + E); foreach (int s in new[] { -1, 1 }) { int x = (int)Round(s * bx / 2); Cloth(g, x, y + H * 28 / 100, -(Dm + 1) / 2 - V(2, 1, 1, 1), V(20, 10, 4, 2), H * 6 / 10, s < 0 ? 1 : 0, 0); } Yard(0, -V(16, 8, 4, 2) - Dm, W / 2);
        }
        void Theatre()
        {
            int R = W / 2, y = V(4, 2, 1, 1), fl = Clamp(F, 1, 3), m = Max(3, N) | 1, bd = R * 62 / 100, zc = R, t = V(10, 5, 2, 1); double half = PI / 2 * R, bw = 2 * half / m;
            void At(double x, double z, out double d, out double u, out double b, out double s, out bool aisle) { double r = Sqrt(x * x + Sq(z - zc)), an = Abs(Atan2(x, zc - z)); d = R - r; s = an * R; double w = s / bw, n = Round(w); u = (w - n) * bw; b = bw / 2 - Abs(u); aisle = ((int)Floor(w) & 1) == 0; }
            Bowl(new Rect(-R, 0, R, zc), At, y, fl, bd, V(14, 7, 4, 2), V(14, 7, 4, 2), bw, (x, z) => z < zc ? Abs(x + 0.5) : 1e9, z => zc - z - 0.5, 1e9, 0, true); int stage = V(48, 24, 12, 6), zs = zc + V(14, 7, 3, 1), zw = Min(D - V(40, 20, 10, 5), zs + stage), sh = V(16, 8, 4, 2), dep = Thick(H, l.Order) + V(12, 6, 3, 1); Pave(new Rect(-R, zc, R, D), y, y, 0);
            // the stage with its low front wall, the show wall behind it and the house for the players
            Mass(new Rect(-R * 7 / 10, zs, R * 7 / 10, zw + 2), y, y + sh, 1, true, false); Pave(new Rect(-R * 7 / 10, zs, R * 7 / 10, zw + 2), y + sh, 1, 3); int fn = Even(Max(3, R / V(40, 20, 10, 5))) + 1; if (Sc < 3) for (int i = 0; i < fn; i++) { int c = Mid(R * 14 / 10, fn, i) - R * 7 / 10; g.Box(c - V(9, 5, 2, 0), y + V(2, 1, 0, 0), zs, c + V(9, 5, 2, 0), y + sh - V(4, 2, 1, 0), zs + V(4, 2, 1, 0), 0); g.Box(c - V(9, 5, 2, 0), y + V(2, 1, 0, 0), zs + V(3, 1, 0, 0), c + V(9, 5, 2, 0), y + sh - V(4, 2, 1, 0), zs + V(4, 2, 1, 0), i % 2 == 0 ? foot : vein); } foreach (int s in new[] { -1, 1 }) Flight(g.At(s * R / 2, 0, zs), -V(12, 6, 3, 1), V(12, 6, 3, 1), y, y + sh, 0);
            int ws = R * 14 / 10, yb = y + sh, na = Clamp((int)Round(ws / Vd(96, 48, 24, 12)), 2, 8); var house = new Rect(-R * 7 / 10, zw, R * 7 / 10, D); int e = High(H), topw = yb; for (int i = 0; i < Max(2, fl); i++) { int h = i == 0 ? H : (int)(H * Pow(0.86, i)); topw += h + High(h); } Walls(new Rect(-R, zw, R, D), y, topw, t, l.Skin, Shell ? 0 : 1); Screen(house, yb, Max(2, fl), na, dep, t, true); foreach (int s in new[] { 0, 2 }) Ring(new Rect(-R, zw, R, D), topw - V(8, 4, 2, 1), Cornice(V(8, 4, 2, 1), l.Order), t, 15); var hr = new Rect(-R, zw, R, D); int o = V(8, 4, 2, 1); Top(hr, topw, o, V(6, 3, 1, 1), 1, 1, StoneSkin); for (int lv = 0; lv < Max(2, fl); lv++) { Bays(hr, 2, y + lv * (H + e), H, t, na * 2 + 1, i => lv == 0 && i % 3 == 1 ? 2 : lv == 0 ? 6 : 1); foreach (int s in new[] { 1, 3 }) Bays(hr, s, y + lv * (H + e), H, t, 1, i => lv == 0 ? 2 : 1); if (lv > 0 && !Shell) Pave(hr.Grow(-t), y + lv * (H + e), Fs, 3); }
            // side entrances between the seats and the stage
            foreach (int s in new[] { -1, 1 }) { int x0 = R * 7 / 10, x1 = R; var r = s < 0 ? new Rect(-x1, zc, -x0, zw) : new Rect(x0, zc, x1, zw); int hh = H + V(8, 4, 2, 1); Walls(r, y, y + hh, V(6, 3, 1, 1), l.Skin, 0, 15); int aw = Even(Min(r.Lz * 5 / 10, V(34, 17, 8, 4))); foreach (int f in new[] { 1, 3 }) Arch(r.On(g, f), r.Lz / 2 - aw / 2, aw, y, y + V(32, 16, 8, 4), 0, V(6, 3, 1, 1), V(4, 2, 1, 1), V(1, 1, 0, 0), 1); Flat(r, y + hh, V(3, 2, 1, 1), V(12, 6, 2, 1), l.Skin); } Yard(0, -V(16, 8, 4, 2), V(64, 32, 16, 8));
        }
        void Circus()
        {
            int R = W / 2, y = V(4, 2, 1, 1), bd = W * 24 / 100, zc = D - R, gd = V(44, 22, 11, 5), t = T, n = Max(3, N) | 1; double half = PI / 2 * R, bw = 2 * half / (Max(3, (int)Round(2 * half / Vd(64, 32, 16, 8))) | 1); int m = Max(1, (int)Round((zc - gd) / bw)); double bs = (zc - gd - bw / 2 * 0) / m;
            void At(double x, double z, out double d, out double u, out double b, out double s, out bool aisle) { double w; if (z < zc) { d = R - Abs(x); double p = (zc - z) / bs; s = half + zc - z; w = p + 0.5; double k = Round(w); u = (w - k) * bs; b = bs / 2 - Abs(u); aisle = ((int)Floor(w) & 1) == 0; return; } double r = Sqrt(x * x + Sq(z - zc)); d = R - r; s = Abs(Atan2(x, z - zc)) * R; w = s / bw; double q = Round(w); u = (w - q) * bw; b = bw / 2 - Abs(u); aisle = ((int)Floor(w) & 1) == 0; }
            Bowl(new Rect(-R, gd, R, D), At, y, Clamp(F, 1, 2), bd, V(20, 10, 5, 2), V(10, 5, 2, 1), Min(bw, bs), (x, z) => z > zc ? Abs(x + 0.5) : 1e9, z => z - gd + 0.5, 1e9, V(20, 10, 5, 2)); var gr = new Rect(-R, 0, R, gd); Pave(gr, y, y, 0);
            // the starting boxes with a tower at each end
            int tw = Even(bd * 8 / 10), gh = H, top = y + gh, span = W - 2 * tw; var boxes = new Rect(-span / 2, V(4, 2, 1, 0), span / 2, gd); Walls(boxes, y, top, t, l.Skin, 0, 5); double cell = span / (double)n; for (int i = 0; i < n; i++) { int c = Mid(span, n, i), w = Even((int)(cell * 0.68)); int ys = top - w / 2 - V(10, 5, 2, 1); if (ys <= y) ys = y + 1; foreach (int s in new[] { 0, 2 }) { var q = boxes.On(g, s); Arch(q, c - w / 2, w, y, ys, 0, t, V(4, 2, 1, 1), V(1, 1, 0, 0), l.Skin == 3 ? 3 : 1); if (s == 2 && i != n / 2 && Sc < 3) for (int x = 0; x < w; x++) for (int j = y; j < ys + w / 2; j++) { if (Mod(x, V(5, 3, 2, 2)) < V(2, 1, 1, 1) || Mod(j - y, V(10, 5, 3, 3)) < V(2, 1, 1, 1)) if (j < ys || Sq(x + 0.5 - w / 2.0) + Sq(j + 0.5 - ys) < Sq(w / 2.0)) q.Set(c - w / 2 + x, j, t / 2, wood[(x / 5 + j / 10) % 2]); } } if (i > 0) g.Box(boxes.X0 + (int)Round(i * cell) - V(2, 1, 1, 0), y, boxes.Z0 + t, boxes.X0 + (int)Round(i * cell) + V(2, 1, 0, 1), top, boxes.Z1 - t, stone3); } Eave(boxes, top, V(6, 3, 1, 1), t, 5); Pave(boxes, top + V(2, 1, 1, 1), V(4, 2, 1, 1), 0); foreach (int s in new[] { 0, 2 }) Wall(boxes.On(g, s), 0, span, top, top + V(12, 6, 3, 2), V(4, 2, 1, 1), 1, 0);
            foreach (int s in new[] { -1, 1 }) { var tr = s < 0 ? new Rect(-R, 0, -R + tw, gd) : new Rect(R - tw, 0, R, gd); int h2 = gh * 17 / 10; Walls(tr, y, y + h2, t, l.Skin, Shell ? 0 : 1); Bays(tr, 0, y, gh, t, 1, i => 2); Bays(tr, 0, y + gh, h2 - gh, t, 1, i => 1); Bays(tr, 2, y + gh, h2 - gh, t, 1, i => 1); foreach (int f in new[] { 1, 3 }) Bays(tr, f, y + gh, h2 - gh, t, 1, i => 5); Ring(tr, y + gh, new List<Row> { new Row(1, stone2), new Row(V(2, 1, 1, 1), stone2) }, 1); int o = Max(1, Eave(tr, y + h2, V(6, 3, 1, 1), t)); Roof(tr.Grow(o), y + h2, 15); }
            // the barrier in the middle: turning posts, an obelisk, lap counters, statues
            int z0 = gd + (D - gd) * 22 / 100, z1 = D - bd - (D - gd) * 13 / 100, sw = V(12, 6, 3, 1), sh = V(12, 6, 3, 2), mz = (z0 + z1) / 2; Mass(new Rect(-sw, z0, sw, z1), y, y + sh); foreach (var (z, s) in new[] { (z0 - V(12, 6, 3, 2), 1), (z1 + V(12, 6, 3, 2), -1) }) { int rr = V(16, 8, 4, 2); Round0(0, z, rr, y, y + sh, (a0, b0) => stone2, stone3); foreach (int p in new[] { -1, 0, 1 }) { int cx = p * V(9, 5, 2, 1), cz = z - (p == 0 ? s * V(5, 3, 1, 0) : -s * V(3, 2, 1, 0)); if (Sc < 3) Lathe(g, cx, cz, new[] { y + sh, Vd(4, 2.2, 1.3, 1), y + sh + Vd(34, 17, 9, 4), Vd(1.6, 1, 0.8, 0.8), y + sh + Vd(38, 19, 10, 5), 0.6 }, l.Paint > 1 ? gold : bronze2); else g.Box(0, y + sh, z, 1, y + sh + 4, z + 1, bronze2); } }
            Obelisk(0, mz, y + sh, V(14, 7, 4, 2), V(128, 64, 32, 16)); if (Sc < 3) foreach (int s in new[] { -1, 1 }) { int z = mz + s * (z1 - z0) * 28 / 100; var q = g.At(0, 0, z, 1); foreach (int x in new[] { -V(20, 10, 5, 0), V(16, 8, 4, 0) }) q.Box(x, y + sh, -V(2, 1, 1, 0), x + V(4, 2, 1, 0), y + sh + V(34, 17, 8, 0), V(2, 1, 0, 0), stone2); q.Box(-V(22, 11, 5, 0), y + sh + V(34, 17, 8, 0), -V(3, 2, 1, 0), V(22, 11, 5, 0), y + sh + V(38, 19, 9, 0), V(3, 2, 0, 0), stone2); for (int i = 0; i < (Sc < 2 ? 7 : 3); i++) Ball(q, (i - (Sc < 2 ? 3 : 1)) * Vd(5.6, 2.9, 3, 0), y + sh + Vd(40.4, 20.4, 9.6, 0), 0, Vd(2, 1.1, 0.8, 0), Vd(2.8, 1.5, 0.9, 0), Vd(2, 1.1, 0.8, 0), gold); foreach (int k in new[] { -1, 1 }) { int z2 = mz + s * (z1 - z0) * (28 + k * 14) / 100; Pedestal(g, 0, y + sh, z2, V(12, 6, 3, 0), V(20, 10, 4, 0)); if (l.Stat > 1) Statue(g, 0, y + sh + V(20, 10, 4, 0), z2, V(34, 17, 9, 0), k < 0 ? 3 : 5, l.Paint > 1 ? gold : (byte)0); else Urn(g, 0, y + sh + V(20, 10, 4, 0), z2, V(16, 8, 4, 0)); } }
            Yard(0, -V(10, 5, 2, 1), span / 2);
        }
        void Obelisk(int x, int z, int y, int w, int h) { Pedestal(g, x, y, z, w + V(8, 4, 2, 0), V(20, 10, 4, 2)); int y0 = y + V(20, 10, 4, 2); byte c = vein, d = vein2; for (int j = 0; j < h; j++) { int tip = h - w, k = j < tip ? (int)Round(w / 2.0 * (1 - 0.3 * j / tip)) : (int)Round(w * 0.35 * (h - j) / (double)w); k = Max(1, k); g.Box(x - k, y0 + j, z - k, x + k, y0 + j + 1, z + k, j >= tip ? gold : c); if (j < tip && Sc < 2 && j > 4) for (int s = 0; s < 4; s++) { var q = new Rect(x - k, z - k, x + k, z + k).On(g, s); for (int i = 1; i < 2 * k - 1; i++) if (Hash(i / V(2, 1, 1, 1), j / V(3, 2, 1, 1) + s * 97, seed + 3) < 0.42 && j / V(3, 2, 1, 1) % 3 != 0) q.Set(i, y0 + j, 0, d); } } }
        void Nymphaeum()
        {
            int y = P, t = V(14, 7, 3, 2), dep = Thick(H, l.Order) + V(12, 6, 3, 1), pd = Min(D * 5 / 10, V(76, 38, 19, 9)), na = Clamp(N / 2, 2, 8), wing = Even(Min(V(40, 20, 10, 5), W / 7)), fl = Clamp(F, 1, 3); int zw = pd + dep; var r = new Rect(-W / 2 + wing, zw, W / 2 - wing, Max(zw + t + 2, Min(D, zw + V(30, 15, 7, 3)))); Base(new Rect(-W / 2, 0, W / 2, r.Z1).Grow(V(4, 2, 1, 1)), y, 0); int h = 0; for (int i = 0; i < fl; i++) { int hi = i == 0 ? H : (int)(H * Pow(0.86, i)); h += hi + High(hi); } int top = y + h;
            Walls(r, y, top, t, StoneSkin, 0); g.Box(r.X0 + 1, y, r.Z0 + t, r.X1 - 1, top, r.Z1 - 1, stone3); Screen(r, y, fl, na, dep, t, false); int o = Eave(r, top, V(8, 4, 2, 1), 1, 14); Pave(r, top + 1, 2, 0);
            // the wings and the basins
            foreach (int s in new[] { -1, 1 }) { var w = s < 0 ? new Rect(-W / 2, pd * 3 / 10, -W / 2 + wing, r.Z1) : new Rect(W / 2 - wing, pd * 3 / 10, W / 2, r.Z1); int hw = y + H + High(H); Mass(w, y, hw, StoneSkin); Entab(w, y + H, High(H), T, l.Order, l.Frieze == 2 ? 5 : l.Frieze, 15, null, 0, 0); var f = w.On(g, 0); int pw = Min(Thick(H, l.Order), wing / 4); foreach (int x in new[] { 0, wing - pw }) Pilaster(f, x, y, pw, H, V(2, 1, 1, 1), l.Order, l.Shaft); int nw = Even(wing - 2 * pw - V(4, 2, 0, 0)); if (nw >= V(12, 6, 3, 2) && l.Stat > 1) { Arch(f, wing / 2 - nw / 2, nw, y + V(12, 6, 3, 1), y + H * 56 / 100, 0, V(8, 4, 2, 1), V(2, 1, 1, 0), 0, 2, false, false); Statue(f, wing / 2, y + V(12, 6, 3, 1), V(4, 2, 1, 1), Min(Min(H / 2, nw * 2), V(40, 20, 10, 5)), 4); } if (l.Acro > 1 || l.Stat > 1) Finial(w.Mx, hw, w.Mz, V(28, 14, 7, 4), 3); }
            int rim = V(16, 8, 4, 2); Pool(new Rect(r.X0, pd * 35 / 100, r.X1, r.Z0 - dep), y, rim); Pool(new Rect(-W / 2 + V(6, 3, 1, 1), 0, W / 2 - V(6, 3, 1, 1), pd * 35 / 100), y, rim * 6 / 10); int n = na * 2 - 1; for (int i = 0; i < n; i++) { int c = r.X0 + Mid(r.Lx, n, i), z = r.Z0 - dep; if (Sc < 2) { int[] ws = Sc == 0 ? new[] { 2, 3, 4, 4, 4, 4, 3, 2 } : new[] { 1, 2, 2, 1 }; for (int j = 0; j < ws.Length; j++) g.Box(c - ws[j], y + rim + j, z - 1, c + ws[j], y + rim + j + 1, z + 1, j == 0 || j == ws.Length - 1 ? bronze3 : bronze2); if (Sc == 0) { g.Box(c - 1, y + rim + 1, z - 2, c + 1, y + rim + 4, z - 1, gold); foreach (int e in new[] { -3, 2 }) g.Set(c + e, y + rim + 5, z - 1, black); } } for (int j = 0; j < V(12, 6, 3, 2); j++) g.Box(c - V(1, 1, 0, 0), y + rim - V(3, 2, 1, 1), z - V(2, 1, 1, 1) - j / V(4, 3, 3, 3), c + 1, y + rim + V(4, 2, 1, 1) - j * V(7, 4, 2, 2) / V(12, 6, 3, 2), z - V(1, 0, 0, 0) - j / V(4, 3, 3, 3), water2); } Yard(0, -V(8, 4, 2, 1) - (l.Base == 2 ? Run(y) : 0), W / 2);
        }

        // ---- monuments and works of engineers ----
        static readonly string[][] Troop = {
            new[] { "..##...", "..##...", ".####..", "#####.#", "#####.#", "#####.#", "#####.#", ".###..#", ".###..#", ".#.#..#", ".#.#..#", "##.##.#" }, new[] { "..##..#", "..##..#", ".####.#", ".######", ".####.#", ".####.#", ".####.#", "..###.#", "..#.#.#", "..#.#.#", ".##.##.", "......." },
            new[] { ".......", "...##..", "...##..", "..###..", ".#.##..", "##.###.", "#######", "..#####", "..####.", "..#..#.", "..#..#.", ".##.##." }, new[] { "..###..", ".#####.", "#######", "#######", ".#####.", "..###..", "...#...", "...#...", "...#...", "...#...", "..###..", "......." }, new[] { "#.#.#.#", "#######", "#######", ".#####.", ".##.##.", ".#####.", ".#####.", ".##.##.", ".#####.", ".##.##.", ".##.##.", "#######" } };
        /// <summary>A band of small figures on a wall: put(place, height above the foot).</summary>
        bool March(int s, int j, int h) { int m = Max(1, h / 12), w = 8 * m, i = Mod(s, 1 << 20) / w, u = Mod(s, w) / m, v = 11 - j / m; if (h < 12) { int p = V(5, 5, 3, 2); return Mod(s, p) < p - 1 - (Mod(s / p, 3) == 0 ? 1 : 0) && j < h * (Mod(s / p, 2) == 0 ? 0.9 : 0.7) && j > 0; } if (u > 6 || v < 0) return false; double t = Hash(i, 11, seed); return Troop[t < 0.36 ? 0 : t < 0.66 ? 1 : t < 0.82 ? 2 : t < 0.92 ? 3 : 4][v][u] == '#'; }
        void Figures(Pen q, int x0, int w, int y0, int h) { byte b = l.Paint == 2 ? blue : stone3, c = l.Paint == 3 ? gold : stone2; q.Box(x0, y0, 0, x0 + w, y0 + h, 1, b); for (int s = 0; s < w; s++) for (int j = 0; j < h; j++) if (March(s, j, h)) q.Box(x0 + s, y0 + j, Sc < 2 ? -1 : 0, x0 + s + 1, y0 + j + 1, 1, l.Paint == 2 && Hash(s / 8, j / 5, seed) < 0.3 ? red : c); }
        void SpiralColumn()
        {
            int bw = Even(W * 86 / 100), R = Max(V(10, 5, 3, 1), W / 4), y0 = V(8, 4, 2, 1), y = y0 + Max(P, V(24, 12, 6, 3)), h = H, t = V(5, 3, 1, 1), bh = V(14, 7, 3, 1), chh = V(16, 8, 4, 1), top = y + h; for (int i = 0; i < 2; i++) { int w = W / 2 + V(4, 2, 1, 0) - i * V(6, 3, 1, 0); g.Box(-w, y0 * i / 2, -w, w, y0 * (i + 1) / 2, w, stone2); }
            var b = new Rect(-bw / 2, -bw / 2, bw / 2, bw / 2); Mass(b, y0, y, StoneSkin); for (int s = 0; s < 4; s++) { var q = b.On(g, s); int hh = y - y0, w = bw - V(16, 8, 4, 2); if (s != 0 && hh > V(20, 10, 5, 3)) Figures(q, V(8, 4, 2, 1), w, y0 + V(8, 4, 2, 1), hh - V(18, 9, 4, 2)); if (s == 0) { int dh = Min(hh * 7 / 10, V(34, 17, 8, 4)); if (hh - dh > V(16, 8, 4, 2)) Board(q, V(8, 4, 2, 1), w, y0 + dh + V(6, 3, 1, 1), hh - dh - V(14, 7, 3, 2), Words); Door(q, bw / 2 - V(8, 4, 2, 1), V(16, 8, 4, 2), y0, dh, V(6, 3, 1, 1), l.Door); } }
            foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) if (Sc < 3) Bird(g, i * (bw / 2 - V(7, 4, 2, 1)), y, j * (bw / 2 - V(7, 4, 2, 1)), V(16, 8, 4, 2), l.Paint > 1 ? gold : stone2);
            // the shaft: a band of soldiers winds up round it, inside runs a stair
            bool walk = Sc < 2 && !Shell && R > V(16, 8, 0, 0); double circ = 2 * PI * R, band = Vd(19, 13, 7, 4), n0 = Vd(4.2, 2.2, 1, 1); int y1 = y + bh, y2 = top - chh; for (int x = -R - 2; x < R + 2; x++) for (int z = -R - 2; z < R + 2; z++)
                {
                    double d = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)), an = Turn(x + 0.5, z + 0.5); if (d >= R + 1) continue; if (d < R && (!walk || d >= R - t || d < n0)) g.Box(x, y, z, x + 1, y2, z + 1, d >= R - t ? stone3 : stone); if (d >= R - 1) for (int j = y1; j < y2; j++) { double v = (j - y1) / band - an, f = v - Floor(v); int k = (int)(f * band), bd = (int)band - V(2, 1, 1, 1); bool lip = k >= bd, on = !lip && March((int)((Floor(v) + an) * circ), k, Max(1, bd - V(1, 0, 0, 0))); if (v < 0 || v > (y2 - y1) / band - 1) { lip = true; on = false; } byte c = lip ? stone2 : on ? l.Paint == 3 ? gold : l.Paint == 2 ? (Hash((int)(an * circ / 8), (int)v, seed) < 0.5 ? red : line) : stone2 : l.Paint == 2 ? blue : stone3; if (d >= R) { if (lip || on && Sc < 2) g.Set(x, j, z, c); } else g.Set(x, j, z, c); }
                    if (walk && d < R - t && d >= n0) { g.Box(x, y0, z, x + 1, top, z + 1, 0); int m = V(14, 12, 0, 0); double st = an * m; for (int j = 0; j < 40; j++) { int sy = y0 + (int)(((int)Floor(st) + (j - 1) * m + 1) * (double)Step); if (sy <= y0 || sy > top) continue; g.Box(x, Max(y0, sy - V(7, 4, 0, 0)), z, x + 1, sy, z + 1, stone); g.Set(x, sy - 1, z, stone2); } }
                }
            if (walk) { g.Box(-V(8, 4, 0, 0), y0, b.Z0 + V(6, 3, 0, 0), V(8, 4, 0, 0), y0 + V(32, 16, 0, 0), -R + t + V(6, 3, 0, 0), 0); for (int j = y + V(50, 25, 0, 0); j < y2 - V(20, 10, 0, 0); j += V(64, 32, 0, 0)) for (int s = 0; s < 4; s++) g.At(0, 0, 0, s).Box(-V(1, 1, 0, 0), j, -R - 2, V(1, 1, 0, 0), j + V(8, 4, 0, 0), -R + t + 1, 0); }
            void Lathed(double[] rr, int from) { for (int i = 0; i < rr.Length; i++) Round0(0, 0, R + rr[i], from + i, from + i + 1, (x, z) => stone2, stone2); } if (!walk) { } On(g, () => { for (int x = -R - V(8, 4, 2, 1); x < R + V(8, 4, 2, 1); x++) for (int z = -R - V(8, 4, 2, 1); z < R + V(8, 4, 2, 1); z++) { double d = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)); for (int j = 0; j < bh; j++) { double f = j / (double)bh, r = R + (f < 0.7 ? Vd(5, 2.6, 1.3, 0.6) * Sin(PI * Min(1, f / 0.7 + 0.12)) + 1 : 1); if (d < r && d >= R - 0.5) g.Set(x, y + j, z, f < 0.7 && Sc < 2 && ((int)(Turn(x + 0.5, z + 0.5) * 48) + j / 3 & 1) == 0 ? stone3 : stone2); } int cap = chh * 6 / 10; for (int j = 0; j < cap; j++) { double r = R + 1 + Vd(6, 3, 1.4, 0.6) * Sin(PI / 2 * (j + 1) / cap); if (d < r && (d >= R - 0.5 || j == cap - 1 && !walk)) g.Set(x, y2 + j, z, Sc < 2 && ((int)(Turn(x + 0.5, z + 0.5) * 40) & 1) == 0 && j > cap / 4 ? stone3 : stone2); } } });
            int aw = R + V(8, 4, 2, 1), ya = y2 + chh * 6 / 10; var ab = new Rect(-aw, -aw, aw, aw); for (int x = -aw; x < aw; x++) for (int z = -aw; z < aw; z++) if (!walk || Sq(x + 0.5) + Sq(z + 0.5) >= Sq(R - t)) g.Box(x, ya, z, x + 1, top, z + 1, stone2); if (Sc < 3) { Frame(ab, top + V(14, 7, 3, 0), top + V(16, 8, 4, 0), V(2, 1, 1, 1), bronze2); for (int s = 0; s < 4; s++) for (int i = 0; i < 2 * aw; i += V(6, 3, 2, 1)) ab.On(g, s).Box(i, top, 0, i + 1, top + V(14, 7, 3, 0), V(2, 1, 1, 1), bronze2); }
            int pw = Even(R * 9 / 10), py = top + (walk ? V(40, 20, 0, 0) : 0); if (walk) { for (int x = -R; x < R; x++) for (int z = -R; z < R; z++) { double d = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)); if (d >= R - 1) continue; bool door = z < 0 && Abs(x + 0.5) < V(6, 3, 0, 0); if (d >= R - t) { if (!door) g.Box(x, top, z, x + 1, py, z + 1, stone); } g.Box(x, py - V(4, 2, 0, 0), z, x + 1, py, z + 1, stone2); } }
            Pedestal(g, 0, py, 0, pw, V(10, 5, 3, 1)); if (l.Acro == 4) Bird(g, 0, py + V(10, 5, 3, 1), 0, V(48, 24, 12, 6), l.Paint > 1 ? gold : bronze2); else Statue(g, 0, py + V(10, 5, 3, 1), 0, V(64, 32, 16, 8), 1, l.Paint == 1 ? bronze2 : gold, bronze3, gold); Yard(0, -W / 2 - V(10, 5, 3, 2), W / 2 + V(14, 7, 3, 2));
        }
        void Aqueduct()
        {
            int n = Max(1, N), fl = Clamp(F, 1, 4), k = l.Skin, y = 0; double span = W / (double)n; for (int f = 0; f < fl; f++)
            {
                bool last = f == fl - 1; int h = f == 0 ? H : (int)(H * Pow(0.62, f)), dep = Even(D + (fl - 1 - f) * V(10, 5, 2, 1)), m = f == 2 ? n * 2 : n; double sp = W / (double)m; int pier = Max(2, Even((int)(sp * (f == 0 ? 0.26 : 0.22)))), ow = Even((int)sp - pier), ring = V(9, 5, 2, 1), ys = Max(y + 1, y + h - ow / 2 - ring - V(3, 2, 1, 0)); var r = new Rect(-W / 2, -dep / 2, W / 2, dep / 2); int k2 = k == 8 || k == 9 ? 7 : k; g.Box(r.X0, y, r.Z0 + 1, r.X1, y + h, r.Z1 - 1, Core(k2)); Walls(r, y, y + h, 1, k2, 0, 10); Walls(r, y, y + h, V(2, 1, 1, 1), k2, 0, 5);
                foreach (int s in new[] { 0, 2 }) { var q = r.On(g, s); for (int i = 0; i < m; i++) Arch(q, Mid(W, m, i) - ow / 2, ow, y, ys, 0, dep, ring, 0, k == 3 || k == 4 ? 3 : 1, false, false); for (int i = 0; i <= m; i++) { int c = (int)Round(i * sp), x0 = Max(0, c - pier / 2 - V(3, 2, 1, 0)), x1 = Min(W, c + pier / 2 + V(3, 2, 1, 0)); q.Box(x0, ys - V(5, 3, 1, 1), -V(3, 2, 1, 1), x1, ys, dep / 2, stone2); if (f == 0) for (int j = 1; j < 3; j++) { int yy = ys * j / 3; q.Box(x0, yy, -V(2, 1, 1, 0) * (3 - j), x1, yy + V(3, 2, 1, 1), dep / 2, stone2); if (Sc < 3) Wall(q.At(0, 0, -V(2, 1, 1, 0) * (3 - j)), Max(0, c - pier / 2), Min(W, c + pier / 2), ys * (j - 1) / 3, yy, V(2, 1, 1, 0) * (3 - j) + 1, k2, 0); } } }
                y += h; int c1 = V(6, 3, 1, 1); foreach (int s in new[] { 0, 2 }) { var q = r.On(g, s); var rows = Cornice(c1, 1); for (int i = 0; i < rows.Count; i++) q.Box(0, y - c1 + i, -rows[i].P, W, y - c1 + i + 1, 1, rows[i].C); } if (!last) continue;
                // the water runs on top
                int t = Max(1, dep / 4), hw = V(20, 10, 5, 3); g.Box(r.X0, y, r.Z0, r.X1, y + V(3, 2, 1, 1), r.Z1, stone); foreach (int s in new[] { 0, 2 }) { Wall(r.On(g, s), 0, W, y, y + hw, t, k2, 0); r.On(g, s).Box(0, y + hw, -V(2, 1, 0, 0), W, y + hw + V(3, 2, 1, 1), t + V(1, 0, 0, 0), stone2); } for (int x = r.X0; x < r.X1; x++) for (int z = r.Z0 + t; z < r.Z1 - t; z++) { g.Box(x, y, z, x + 1, y + hw * 6 / 10, z + 1, Sin(x / Vd(9, 5, 3, 2) + Sin(z / Vd(4, 2, 1.4, 1)) * 1.5) > 0.7 ? water2 : water); }
            }
        }
        void Bridge()
        {
            int n = Clamp(N, 1, 9), y0 = V(10, 5, 2, 1), pw = V(30, 15, 8, 4), top = H + V(12, 6, 3, 2), k = StoneSkin, ends = Max(V(40, 20, 10, 5), W * 9 / 100), ring = V(8, 4, 2, 1); double sum = 0; double Size(int i) => 1 - 0.13 * Abs(i - (n - 1) / 2.0); for (int i = 0; i < n; i++) sum += Size(i); double free = W - 2 * ends - (n - 1) * pw; var cx = new double[n]; var hw = new double[n]; double at = -W / 2.0 + ends; for (int i = 0; i < n; i++) { hw[i] = free * Size(i) / sum / 2; cx[i] = at + hw[i]; at += 2 * hw[i] + pw; }
            double low = Max(V(8, 4, 2, 1), top * 0.28); int Road(double x) => (int)Round(low + (top - low) * (1 - Pow(Abs(x) / (W / 2.0), 2.2))); double Flat1(int i) { double room = Road(Abs(cx[i]) + hw[i] * 0.6) - y0 - ring - V(3, 2, 1, 0); return Min(1, room / hw[i]); }
            for (int x = -W / 2; x < W / 2; x++)
            {
                int yr = Road(x + 0.5), open = 0, edge = 0; for (int i = 0; i < n; i++) { double u = (x + 0.5 - cx[i]) / hw[i]; if (Abs(u) < 1) open = y0 + (int)Round(Sqrt(1 - u * u) * hw[i] * Flat1(i)); double v = (x + 0.5 - cx[i]) / (hw[i] + ring); if (Abs(v) < 1) edge = Max(edge, y0 + (int)Round(Sqrt(1 - v * v) * (hw[i] * Flat1(i) + ring))); }
                g.Box(x, open, 1 - D / 2, x + 1, yr, D / 2 - 1, stone3); if (open > 0) g.Box(x, open, 1 - D / 2, x + 1, Min(yr, open + 1), D / 2 - 1, stone); foreach (int s in new[] { 0, 2 }) { var q = g.At(0, 0, s == 0 ? -D / 2 : D / 2, s); int xx = s == 0 ? x : -x - 1; for (int j = open; j < yr; j++) { byte c = Skin(k, x + W, j, 1 << 20, 9999, out int dd); if (j < edge) { double u = j - open; c = Sc < 2 && Mod((int)((x + W) * 1.0 + (j - y0) * 0.5), V(8, 5, 3, 2)) == 0 ? stone3 : stone2; } if (dd < 1 || Sc > 1) q.Box(xx, j, j < edge && Sc < 3 ? -1 : 0, xx + 1, j + 1, 1, c); } q.Box(xx, yr - V(3, 2, 1, 1), -V(2, 1, 1, 1), xx + 1, yr, 1, stone2); int ph = V(14, 7, 3, 2); q.Box(xx, yr, 0, xx + 1, yr + ph, V(6, 3, 1, 1), stone); q.Box(xx, yr + ph, -V(1, 1, 0, 0), xx + 1, yr + ph + V(3, 1, 1, 0), V(7, 4, 1, 1), stone2); }
                for (int z = -D / 2 + V(6, 3, 1, 1); z < D / 2 - V(6, 3, 1, 1); z++) { bool walk = Abs(z + 0.5) > D / 2.0 - V(22, 11, 5, 2); int hh = yr + (walk ? V(3, 2, 1, 0) : 0); if (walk) g.Box(x, yr, z, x + 1, hh, z + 1, stone2); g.Set(x, hh - 1, z, walk ? (Mod(x, V(20, 10, 5, 3)) == 0 && Sc < 2 ? stone3 : stone2) : Rubble(x + 999, z + 999, out _)); }
            }
            // pointed piers against the current, floodholes and posts above them
            for (int i = 0; i + 1 < n; i++)
            {
                double c = (cx[i] + hw[i] + cx[i + 1] - hw[i + 1]) / 2; int cc = (int)Round(c), len = pw * 6 / 10, up = y0 + (int)(Min(hw[i] * Flat1(i), hw[i + 1] * Flat1(i + 1)) * 0.62), yr = Road(c); foreach (int s in new[] { 0, 2 }) { var q = g.At(cc, 0, s == 0 ? -D / 2 : D / 2, s); for (int d = 0; d < len; d++) { int w = Max(1, pw / 2 * (len - d) / len); for (int x = -w; x < w; x++) { int cap = Min((w - (x < 0 ? -x - 1 : x)) * 3 / 2, (len - d) * 3 / 2); q.Box(x, 0, -d - 1, x + 1, up, -d, k == 3 ? Bricks(x + 500, 0) : (Hash((x + 99) / V(9, 5, 3, 2), d / V(9, 5, 3, 2), seed) < 0.3 ? stone2 : stone)); q.Box(x, up, -d - 1, x + 1, up + Max(1, cap / 2), -d, stone2); } if (Sc < 2) for (int j = V(8, 5, 1, 1); j < up; j += V(9, 5, 3, 2)) foreach (int x in new[] { -w, w - 1 }) q.Set(x, j, -d - 1, stone3); } int hole = Even(pw * 4 / 10), hy = up + len / 3 + V(8, 4, 2, 1); if (yr - hy > hole + V(14, 7, 3, 2) && Sc < 3) Arch(q, -hole / 2, hole, hy, yr - V(8, 4, 2, 1) - hole / 2 - V(3, 2, 1, 1), 0, D, V(3, 2, 1, 1), V(1, 1, 0, 0), 1, false, false); int ph = V(18, 9, 4, 2); Pedestal(q, 0, yr, V(4, 2, 1, 1), V(16, 8, 4, 2), ph); int st = V(34, 17, 9, 5); if (l.Stat > 1) Statue(q.At(0, 0, V(4, 2, 1, 1), 0), 0, yr + ph, 0, st, (i * 2 + s) % 6); else if (l.Acro > 1) { var old = l.Acro; On(q, () => Finial(0, yr + ph, V(4, 2, 1, 1), V(20, 10, 5, 3), 1)); } }
            }
            if (F > 1) { int gw = Even(D + V(12, 6, 3, 1)), gd = V(34, 17, 9, 4), yr = Road(0) + V(3, 2, 1, 0); On(g.At(0, 0, 0, 1), () => Triumph(new Rect(-gw / 2, -gd / 2, gw / 2, gd / 2), Road(gd / 2.0) - V(2, 1, 1, 1), Max(H * 8 / 10, V(66, 33, 17, 9)), 1, 2, false, true)); }
        }
        void Lighthouse()
        {
            int fl = Clamp(F, 2, 6), k = l.Skin, y = P, t = T; Base(Site.Grow(V(5, 3, 1, 1)), y, 0); int zs = -V(5, 3, 1, 1); if (l.Base > 2 && P > Step) { var r = Site.Grow(V(5, 3, 1, 1)); int w = Even(W * 34 / 100), c = V(10, 5, 2, 1); zs -= Steps(r, 0, P, r.Lx / 2 - w / 2, r.Lx / 2 + w / 2, c, 1); }
            double wide = W; int cz = D / 2, h = H; for (int f = 0; f < fl - 1; f++)
            {
                int hw = Even((int)wide) / 2; var r = new Rect(-hw, cz - hw, hw, cz + hw); Walls(r, y, y + h, t, f == 0 && k == 1 ? 2 : k, Shell ? 0 : 1); int pw = V(12, 6, 3, 2); if (f > 0) for (int s = 0; s < 4; s++) foreach (int x in new[] { 0, r.Long(s) - pw }) Pilaster(r.On(g, s), x, y, pw, h - V(6, 3, 1, 1), V(2, 1, 1, 1), l.Order, 1);
                int n = f == 0 ? 3 : 2, half = h / 2; for (int s = 0; s < 4; s++) for (int row = 0; row < (h > V(80, 40, 20, 10) ? 2 : 1); row++) Bays(r, s, y + row * half, h > V(80, 40, 20, 10) ? half : h, t, n, i => f == 0 && s == 0 && row == 0 && i == 1 ? 0 : 1, pw); if (f == 0) { int dh = Min(h * 5 / 10, V(48, 24, 12, 6)), dw = Even(dh / 2); Door(r.On(g, 0), hw - dw / 2, dw, y, dh, t, l.Door, 1); } Ring(r, y + half, new List<Row> { new Row(V(1, 1, 0, 0), stone2), new Row(V(2, 1, 1, 0), stone2) }, 1);
                int o = Eave(r, y + h, V(8, 4, 2, 1), t), ph = V(14, 7, 3, 2); Pave(r.Grow(-t), y, 1, 0); Pave(r.Grow(o - 1), y + h, Fs + V(1, 0, 0, 0), 0); var rail = r.Grow(o - V(1, 1, 1, 1)); Walls(rail, y + h, y + h + ph, V(4, 2, 1, 1), StoneSkin, 3); if (f % 2 == 0) Merlons(rail, y + h + ph, V(8, 4, 2, 1), V(4, 2, 1, 1), StoneSkin); else Ring(rail, y + h + ph - 1, new List<Row> { new Row(1, stone2) }, 1); Stairs(r.Grow(-t), 1 + f % 2 * 2, y, y + h); if (f + 1 < fl) { } y += h; h = (int)(h * 0.74); double next = wide * 0.72; foreach (int s in new[] { 0 }) { } wide = next;
            }
            // the round storey with its door, on top the fire under a roof on columns
            double R = wide * 0.5; h = Max(h, V(44, 22, 11, 5)); On(g.At(0, 0, cz), () =>
            {
                Drum(0, 0, R, y, y + h, V(6, 3, 1, 1), k, Shell ? 0 : 1); foreach (double an in new[] { 0.0, 0.25, 0.75 }) if (l.Win > 1) Slot(0, 0, R, V(6, 3, 1, 1), an, V(12, 6, 3, 1), y + h * 4 / 10, h * 4 / 10); int dw = V(18, 9, 4, 2); Slot(0, 0, R, V(6, 3, 1, 1), 0.5, dw, y, Min(h * 8 / 10, V(40, 20, 9, 4)), true); int ch = V(7, 4, 2, 1); Ringed(0, 0, R, y + h - ch, Cornice(ch, l.Order), V(6, 3, 1, 1)); double Ro = R + V(5, 3, 1, 1); Round0(0, 0, Ro, y + h - 1, y + h + V(2, 1, 1, 0), (x, z) => stone2, stone2); y += h + V(2, 1, 1, 0); int hc = Max(V(38, 19, 10, 5), h * 6 / 10), d = Thick(hc, 3), n = Max(4, Even((int)(2 * PI * R / V(28, 14, 7, 4)))); int q = 0; for (int i = 0; i < n; i++) { double an = (i + 0.5) * 2 * PI / n, Rc = R - d / 2.0; Column(g, (int)Round(Rc * Sin(an) - d / 2.0), y, (int)Round(-Rc * Cos(an) - d / 2.0), hc, d, l.Order, 1); }
                int fw = Even(Max(2, (int)(R * 0.7))); Pedestal(g, 0, y, 0, fw, hc / 4); Flame(g, 0, y + hc / 4, 0, hc * 55 / 100); foreach (int s in new[] { -1, 1 }) if (Sc < 2) Flame(g, s * fw / 3, y + hc / 4, s * fw / 5, hc * 30 / 100); EntabRound(0, 0, R, y + hc, High(hc), Max(d, V(5, 3, 1, 1)), l.Order, 1); int peak = Cone(0, 0, y + hc + High(hc), R + Out(High(hc), l.Order), 0.75); Pedestal(g, 0, peak - 1, 0, V(10, 5, 3, 2), V(6, 3, 2, 1)); if (l.Acro == 4) Bird(g, 0, peak + V(5, 2, 1, 0), 0, V(26, 13, 6, 3), gold); else Statue(g, 0, peak + V(5, 2, 1, 0), 0, V(36, 18, 9, 5), 5, l.Paint == 1 ? bronze2 : gold, bronze3, gold); q++;
            }); Yard(0, zs - V(6, 3, 2, 1), W / 2);
        }
        void Mausoleum()
        {
            int y = Max(P, V(10, 5, 2, 1)), t = V(10, 5, 2, 1), cz = D / 2; double R = Min(W, D) * 0.44; var r = Site; Mass(r, 0, y, StoneSkin); int e = High(H) * 12 / 10, n = Max(0, N), d = Thick(H, l.Order), dh = Min(V(46, 23, 12, 6), y + H / 2), dw = Even(dh / 2), y1 = y + H; bool tall = y >= dh + V(8, 4, 2, 1);
            On(g.At(0, 0, cz), () =>
            {
                Drum(0, 0, R, y, y1, t, l.Skin == 1 ? 1 : l.Skin, 0); Ringed(0, 0, R, y, Sock(), 1); EntabRound(0, 0, R, y1, e, t, l.Order, l.Frieze); if (n > 0) for (int i = 0; i < n; i++) { double an = (i + 0.5) * 2 * PI / n, Rc = R + d * 0.1; double cx = Rc * Sin(an), cc = -Rc * Cos(an); Column(g, (int)Round(cx - d / 2.0), y, (int)Round(cc - d / 2.0), H, d, l.Order, l.Shaft); } Round0(0, 0, R, y1 + e - 1, y1 + e, (x, z) => stone2, stone); int peak; if (l.Roof == 3) { peak = y1 + e; for (int i = 0; i < 3; i++) Drum(0, 0, R * (0.8 - i * 0.24), peak + i * V(12, 6, 3, 1), peak + (i + 1) * V(12, 6, 3, 1), 9999, StoneSkin, 0); peak += 3 * V(12, 6, 3, 1); } else peak = Cone(0, 0, y1 + e, R + Out(e, l.Order), Num[l.Slope] / (double)Den[l.Slope]); int pw = Even(Max(V(16, 8, 4, 2), (int)(R * 0.24))); Pedestal(g, 0, peak - V(6, 3, 1, 1), 0, pw, V(20, 10, 4, 2)); int up = peak + V(14, 7, 3, 1); if (l.Acro == 5) Quadriga(g, 0, up, -V(8, 4, 2, 1), Even(pw * 2)); else if (l.Acro == 4) Bird(g, 0, up, 0, V(40, 20, 10, 5), gold); else if (l.Acro == 6) Urn(g, 0, up, 0, V(36, 18, 9, 5)); else Statue(g, 0, up, 0, V(52, 26, 13, 7), 0, l.Paint > 1 ? gold : (byte)0);
            });
            // the door, the inscription, the way to the tomb chamber
            int y0 = tall ? V(4, 2, 1, 0) : y; int front = tall ? 0 : cz - (int)Sqrt(R * R - dw * dw / 4.0); var q = g.At(0, 0, front); int bw = Even(Min(W * 4 / 10, n > 2 ? (int)(2 * R * Sin(PI / n)) - d - V(6, 3, 1, 1) : V(110, 55, 28, 14))), bh = V(34, 17, 8, 4); int yb = tall ? y + V(20, 10, 4, 2) : y0 + dh + V(16, 8, 3, 2); int fr = cz - (int)Round(Sqrt(Max(1, R * R - bw * bw / 4.0))); g.Box(-bw / 2, yb, cz - (int)R - V(1, 1, 0, 0), bw / 2, yb + bh, fr + 2, stone); Board(g.At(0, 0, cz - (int)R - V(1, 1, 0, 0)), -bw / 2, bw, yb, bh, Words); if (Sc < 2 && !Shell) { double Rr = R * 0.5; int ch = V(56, 28, 0, 0); for (int x = (int)-Rr; x < Rr; x++) for (int z = (int)-Rr; z < Rr; z++) { double dd = Sqrt(Sq(x + 0.5) + Sq(z + 0.5)); if (dd < Rr) { int hh = ch + (int)(Sqrt(Rr * Rr - dd * dd) * 0.5); g.Box(x, y0, cz + z, x + 1, Min(y1 - 4, y0 + hh), cz + z + 1, 0); } } int inn = (int)(cz - Rr * 0.9); g.Box(-dw / 2, y0, front, dw / 2, y0 + dh, inn, 0); if (y0 < y && !tall) { } for (int x = (int)-R; x < R; x++) for (int z = 0; z < 2 * R; z++) { double dd = Sqrt(Sq(x + 0.5) + Sq(z + 0.5 - R)); int zz = z + cz - (int)R; if (dd < R - t && dd >= Rr && !(Abs(x + 0.5) < dw / 2.0 && z < R)) { double a1 = Turn(x + 0.5, z + 0.5 - R) * 16; if (Abs(a1 - Round(a1)) * 2 * PI * dd / 16 < V(3, 2, 0, 0) || dd < Rr + V(6, 3, 0, 0)) g.Box(x, y, zz, x + 1, y1, zz + 1, stone3); } if (dd < Rr) g.Set(x, y0 - 1, zz, ((int)dd / V(10, 5, 1, 1) & 1) == 0 ? white : foot); } foreach (int s in new[] { -1, 1 }) g.Box(s < 0 ? -dw / 2 - 4 : dw / 2, y0, front + t - 1, s < 0 ? -dw / 2 : dw / 2 + 4, y0 + dh + 4, inn, stone); g.Box(-dw / 2, y0 + dh, front + t - 1, dw / 2, y0 + dh + 4, inn, stone); g.Box(-dw / 2, y0 - 1, front, dw / 2, y0, inn, stone2); Pedestal(g, 0, y0, cz, V(20, 10, 0, 0), V(8, 4, 0, 0)); g.Box(-V(14, 7, 0, 0), y0 + V(8, 4, 0, 0), cz - V(26, 13, 0, 0), V(14, 7, 0, 0), y0 + V(24, 12, 0, 0), cz + V(26, 13, 0, 0), white); g.Box(-V(16, 8, 0, 0), y0 + V(24, 12, 0, 0), cz - V(28, 14, 0, 0), V(16, 8, 0, 0), y0 + V(28, 14, 0, 0), cz + V(28, 14, 0, 0), stone2); g.Box(-V(10, 5, 0, 0), y0 + V(28, 14, 0, 0), cz - V(24, 12, 0, 0), V(10, 5, 0, 0), y0 + V(32, 16, 0, 0), cz + V(24, 12, 0, 0), stone2); foreach (int s in new[] { -1, 1 }) Brazier(g, s * V(28, 14, 0, 0), y0, cz - V(24, 12, 0, 0), V(24, 12, 0, 0)); }
            q.Box(-dw / 2 - V(4, 2, 1, 0), y0, 0, dw / 2 + V(4, 2, 1, 0), y0 + dh + V(6, 3, 1, 1), 1, stone); Door(q, -dw / 2, dw, y0, dh, Min(t, V(8, 4, 2, 1)), l.Door); if (!tall && y > Step) { int c = V(12, 6, 3, 1); Steps(r, 0, y, W / 2 - dw / 2 - V(14, 7, 3, 1), W / 2 + dw / 2 + V(14, 7, 3, 1), c, 1); }
            if (l.Stat > 1 && Sc < 3) foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) Statue(g, i * (W / 2 - V(12, 6, 3, 1)), y, cz + j * (D / 2 - V(12, 6, 3, 1)), V(38, 19, 9, 5), i + j == 0 ? 4 : 1); Yard(0, -V(10, 5, 2, 1) - (tall || y <= Step ? 0 : Run(y)), W / 3);
        }
        void TowerTomb()
        {
            int y = 0; int st = V(5, 3, 1, 1); for (int i = 0; i < 3; i++) { var s = Site.Grow((3 - i) * V(6, 3, 1, 1)); g.Box(s.X0, y, s.Z0, s.X1, y + st, s.Z1, stone); g.Box(s.X0, y + st - 1, s.Z0, s.X1, y + st, s.Z1, stone2); y += st; } int k = StoneSkin, b = V(24, 12, 6, 3); Mass(Site, y, y + b, k); for (int s = 0; s < 4; s++) Figures(Site.On(g, s), V(6, 3, 1, 1), Site.Long(s) - V(12, 6, 2, 2), y + V(7, 4, 1, 1), b - V(13, 7, 2, 2)); y += b; var r = Site.Grow(-V(5, 3, 1, 1)); int e = High(H), o = Out(e, l.Order), pw = Thick(H, l.Order) + V(1, 1, 0, 0); g.Box(r.X0, y, r.Z0, r.X1, y + H + e, r.Z1, Core(k)); Walls(r, y, y + H, 1, k, 0); Entab(r, y + H, e, 1, l.Order, l.Frieze == 2 ? 5 : l.Frieze, 15);
            for (int s = 0; s < 4; s++) { var q = r.On(g, s); int len = r.Long(s), w = len - 2 * pw - V(4, 2, 2, 0), x0 = (len - w) / 2, ih = s == 0 ? H * 30 / 100 : 0; foreach (int x in new[] { 0, len - pw }) Pilaster(q, x, y, pw, H, V(2, 1, 1, 1), l.Order, l.Shaft == 4 ? 4 : 2); if (ih > 0) Board(q, x0, w, y + V(3, 2, 1, 0), ih, Words); int fy = y + ih + V(6, 3, 1, 1), fh = y + H - fy - V(3, 2, 1, 1); q.Box(x0, fy, 0, x0 + w, fy + fh, V(4, 2, 1, 0), 0); if (Sc < 3) q.Box(x0, fy, V(4, 2, 1, 0), x0 + w, fy + fh, V(5, 3, 2, 1), l.Paint == 2 ? blue : stone3); int n = Max(1, w / V(24, 12, 7, 4)); if (Sc < 3) for (int i = 0; i < n; i++) Statue(q, x0 + Mid(w, n, i), fy, V(3, 2, 1, 1), Min(fh - 1, V(44, 22, 12, 6)), (i * 2 + s) % 5 == 1 ? 4 : i % 2 == 0 ? 0 : 4); }
            y += H + e; int ah = Max(V(20, 10, 5, 3), H * 34 / 100); var ar = r.Grow(-V(3, 2, 0, 0)); Mass(ar, y, y + ah, k); for (int s = 0; s < 4; s++) Figures(ar.On(g, s), V(6, 3, 1, 1), ar.Long(s) - V(12, 6, 2, 2), y + V(5, 3, 1, 1), ah - V(12, 6, 2, 2)); y += ah;
            // four little gables, a roof that swings up to a point, the eagle
            for (int s = 0; s < 4; s++) { int len = ar.Long(s), gh = len * 26 / 100; var q = ar.On(g, s); for (int x = 0; x < len; x++) { double u = (x + 0.5) / len * 2 - 1; int hh = Max(1, (int)(gh * Sqrt(Max(0, 1 - u * u)))); q.Box(x, y, -V(2, 1, 1, 0), x + 1, y + hh, V(6, 3, 1, 1), stone); q.Box(x, y + hh - V(3, 2, 1, 1), -V(3, 2, 1, 1), x + 1, y + hh, V(6, 3, 1, 1), stone2); } int en = Even(gh * 6 / 10); if (en > 3 && Sc < 3) Emblem(q.At(0, 0, -V(2, 1, 1, 0)), len / 2 - en / 2, y + V(2, 1, 0, 0), en, s % 2 == 0 ? 3 : 0, 1, l.Paint > 1 ? gold : stone2, shade, stone3); } int rh = W * 9 / 10, a0 = ar.Lx / 2, b0 = ar.Lz / 2, mz = ar.Mz; for (int j = 0; j < rh; j++) { double f = 1 - j / (double)rh, w = Pow(f, 1.9) * 0.86 + 0.14; int x = Max(1, (int)(a0 * w)), z = Max(1, (int)(b0 * w)); byte c = Tile(j * 3, j, out _); g.Box(-x, y + j, mz - z, x, y + j + 1, mz + z, j % V(7, 4, 2, 2) == 0 && Sc < 3 ? stone2 : stone); if (Sc < 2) for (int s = 0; s < 4; s++) { var q = new Rect(-x, mz - z, x, mz + z).On(g, s); int len = s % 2 == 0 ? 2 * x : 2 * z, p = V(8, 4, 0, 0); for (int i = 0; i < len; i++) if (Mod(i - len / 2 + (j / V(7, 4, 1, 1) & 1) * p / 2, p) == 0) q.Set(i, y + j, 0, stone3); } }
            y += rh; Pedestal(g, 0, y - 1, mz, V(16, 8, 4, 2), V(10, 5, 2, 1)); Finial(0, y + V(8, 4, 1, 0), mz, V(28, 14, 7, 4), 3); Yard(0, -V(24, 12, 5, 4), W / 2 + V(14, 7, 3, 2));
        }
        void Cenotaph()
        {
            int y = 0, st = V(6, 3, 1, 1), k = StoneSkin; for (int i = 0; i < 2; i++) { var s = Site.Grow((2 - i) * V(8, 4, 2, 1)); g.Box(s.X0, y, s.Z0, s.X1, y + st, s.Z1, stone); g.Box(s.X0, y + st - 1, s.Z0, s.X1, y + st, s.Z1, stone2); y += st; } int b = Max(V(40, 20, 10, 5), H * 7 / 10); Mass(Site, y, y + b, k); int pw = V(8, 4, 2, 1); for (int s = 0; s < 4; s++) { var q = Site.On(g, s); int len = Site.Long(s); Figures(q, pw + V(4, 2, 1, 0), len - 2 * pw - V(8, 4, 2, 0), y + V(8, 4, 1, 1), b * 6 / 10); foreach (int x in new[] { 0, len - pw }) Pilaster(q, x, y + V(6, 3, 1, 1), pw, b - V(11, 6, 2, 2), V(1, 1, 1, 1), l.Order, 1); Ornament(len - 2 * pw, y + V(9, 5, 1, 1) + b * 6 / 10, b - b * 6 / 10 - V(16, 8, 2, 2), 4, "", 0, (x, j, o, c) => { if (o > 0) q.Box(pw + x, j, -o, pw + x + 1, j + 1, 0, c); else q.Set(pw + x, j, 0, c); }); }
            y += b; var r = Site.Grow(-V(8, 4, 2, 1)); int h = H * 11 / 10, old = l.Stat; l.Stat = 1; Triumph(r, y, h, 1, 2, true, false); l.Stat = old; int hc0 = h - Max(V(10, 5, 3, 1), h * 20 / 100); y += h + High(hc0); g.Box(r.X0 + V(3, 2, 1, 0), y, r.Z0 + V(3, 2, 1, 0), r.X1 - V(3, 2, 1, 0), y + V(6, 3, 1, 1), r.Z1 - V(3, 2, 1, 0), stone2); y += V(6, 3, 1, 1);
            // a round top storey with two men in togas
            double R = r.Lx * 0.42; int hc = H * 78 / 100, d = Thick(hc, l.Order), n = Max(4, Even(N)), e = High(hc); On(g.At(0, 0, r.Mz), () => { Round0(0, 0, R + V(3, 2, 1, 0), y, y + V(5, 3, 1, 1), (x, z) => stone2, stone); int y1 = y + V(5, 3, 1, 1); for (int i = 0; i < n; i++) { double an = (i + 0.5) * 2 * PI / n, Rc = R - d / 2.0; Column(g, (int)Round(Rc * Sin(an) - d / 2.0), y1, (int)Round(-Rc * Cos(an) - d / 2.0), hc, d, l.Order, l.Shaft); } if (l.Stat > 1) foreach (int s in new[] { -1, 1 }) Statue(g, s * V(8, 4, 2, 1), y1, 0, Min(hc * 7 / 10, V(40, 20, 10, 5)), 0); EntabRound(0, 0, R, y1 + hc, e, Max(d, V(5, 3, 1, 1)), l.Order, l.Frieze == 2 ? 4 : l.Frieze, ""); int peak = Cone(0, 0, y1 + hc + e, R + Out(e, l.Order), 0.85); if (l.Acro > 1) Finial(0, peak - 1, 0, V(24, 12, 6, 3), 3); else Urn(g, 0, peak - 1, 0, V(20, 10, 5, 3)); }); Yard(0, -V(26, 13, 6, 4), W / 2 + V(12, 6, 3, 2));
        }

        // ---- houses ----
        /// <summary>Two rows of teeth that carry a storey standing out by p, right under the height y.</summary>
        void Corbels(Rect r, int y, int p) { int h = V(5, 3, 1, 1), w = V(5, 3, 1, 1), n = Max(1, Min(2, p)); var rows = new List<Row>(); for (int i = 0; i < n; i++) { int o = Max(1, p * (i + 1) / n); for (int j = 0; j < h; j++) rows.Add(new Row(o, stone2, w, w, p * i / n, stone3)); rows.Add(new Row(o, stone2)); } Ring(r, y - rows.Count, rows, 1); }
        /// <summary>Storeys of rooms on r. what(side, storey, bay): see Bays. jut: how far each storey stands out over the one below. Returns the height of the eaves, r becomes the top storey.</summary>
        bool climb = true;
        int Storeys(ref Rect r, int y, int fl, int h0, int h1, int nx, int nz, int k0, int k1, int jut, Func<int, int, int, int> what, bool cells = true)
        {
            for (int f = 0; f < fl; f++)
            {
                int h = f == 0 ? h0 : h1, k = f == 0 ? k0 : k1, top = y + h, ff = f; Walls(r, y, top, T, k, Shell ? 0 : f == 0 && !Bare ? 2 : 1); for (int s = 0; s < 4; s++) { int ss = s; Bays(r, s, y, h, T, (s & 1) == 0 ? nx : nz, i => what(ss, ff, i), V(6, 3, 1, 0)); }
                var room = r.Grow(-T); if (!Shell && f == 0 && y > 0 && y <= Max(P, V(8, 4, 2, 1))) Pave(room, y, 1, kind == 45 ? 3 : Bare ? 0 : 2); if (!Shell && Sc < 2 && cells) Cells(room, y, h, Max(1, nx), f); if (f == fl - 1) { y = top; break; }
                var next = r.Grow(jut); if (!Shell) { Pave(next, top, Fs, 3); if (Sc < 2) for (int x = room.X0 + V(8, 4, 0, 0); x < room.X1; x += V(20, 10, 0, 0)) g.Box(x, top - Fs - V(4, 2, 0, 0), room.Z0, x + V(5, 3, 0, 0), top - Fs, room.Z1, wood[1]); if (climb) Stairs(room, 2, y, top); } if (jut > 0) Corbels(r, top, jut); else if (k < 9) Ring(r, top - V(4, 2, 1, 1), new List<Row> { new Row(1, stone3), new Row(V(2, 1, 1, 1), stone2), new Row(V(3, 2, 1, 1), stone2) }.GetRange(0, V(3, 2, 1, 1)), 1); r = next; y = top;
            }
            return y;
        }
        /// <summary>Rooms side by side with a passage behind them, where the stairs are.</summary>
        void Cells(Rect r, int y, int h, int n, int f)
        {
            int pass = V(38, 19, 0, 0), t = V(4, 2, 0, 0), dep = r.Lz - pass, dw = V(16, 8, 0, 0), dh = Min(h * 7 / 10, V(38, 19, 0, 0)); n = Min(n, r.Lx / V(52, 26, 0, 0)); if (dep < V(52, 26, 0, 0) || n < 1) { if (Rooms) Furnish(r, y, h, f, f == 0); return; }
            g.Box(r.X0, y, r.Z0 + dep - t, r.X1, y + h - Fs, r.Z0 + dep, inner); for (int i = 0; i < n; i++) { int x0 = r.X0 + r.Lx * i / n, x1 = r.X0 + r.Lx * (i + 1) / n; if (i > 0) g.Box(x0 - t / 2, y, r.Z0, x0 - t / 2 + t, y + h - Fs, r.Z0 + dep, inner); int c = (x0 + x1) / 2; g.Box(c - dw / 2, y, r.Z0 + dep - t, c + dw / 2, y + dh, r.Z0 + dep, 0); g.Box(c - dw / 2 - t / 2, y + dh, r.Z0 + dep - t - 1, c + dw / 2 + t / 2, y + dh + t, r.Z0 + dep + 1, wood[1]); if (Rooms) Furnish(new Rect(x0 + t / 2, r.Z0, x1 - t / 2, r.Z0 + dep - t), y, h, f * 3 + i, f == 0); }
        }
        void Furnish(Rect r, int y, int h, int k, bool f0 = false)
        {
            if (Sc > 1 || r.Lx < V(40, 20, 0, 0) || r.Lz < V(40, 20, 0, 0)) return; var a1 = r.On(g, 1); var b1 = r.On(g, 3); int len = r.Lz, look = Mod(k + seed, 4); if (f0 && (kind == 29 || kind == 31 || kind == 35)) look = 2 + (k & 1); switch (look)
            {
                case 0: Couch(b1, V(4, 2, 0, 0), y, 0); Couch(a1, len - V(34, 17, 0, 0), y, 0); if (r.Lx > V(64, 32, 0, 0)) Table(g, r.Mx - V(8, 4, 0, 0), y, r.Mz - V(6, 3, 0, 0), V(16, 8, 0, 0), V(12, 6, 0, 0)); break;
                case 1: Couch(b1, V(4, 2, 0, 0), y, 0); Chest(a1, len / 2 - V(10, 5, 0, 0), y, 0); Lamp(g, r.X1 - V(8, 4, 0, 0), y, r.Z1 - V(12, 6, 0, 0), V(28, 14, 0, 0)); break;
                case 2: Shelf(a1, len / 2 - V(16, 8, 0, 0), y, 0, V(32, 16, 0, 0), Min(h * 7 / 10, V(40, 20, 0, 0)), 0); Table(b1, len / 2 - V(14, 7, 0, 0), y, V(3, 2, 0, 0), V(28, 14, 0, 0), V(13, 7, 0, 0)); break;
                default: Shelf(b1, len / 2 - V(14, 7, 0, 0), y, 0, V(28, 14, 0, 0), Min(h * 7 / 10, V(38, 19, 0, 0)), 1); Jar(g, r.X0 + V(10, 5, 0, 0), y, r.Mz, V(20, 10, 0, 0)); Amphora(g, r.X0 + V(8, 4, 0, 0), y, r.Mz + V(16, 8, 0, 0), V(18, 9, 0, 0)); Sack(g, r.X0 + V(9, 5, 0, 0), y, r.Mz - V(15, 8, 0, 0), V(13, 7, 0, 0)); break;
            }
        }
        /// <summary>A balcony on brackets: x0..x1 along the wall of the pen, its floor at y.</summary>
        void Balcony(Pen q, int x0, int x1, int y, int dep, bool roofed, int h)
        {
            int b = V(3, 2, 1, 1), rh = V(14, 7, 3, 2); q.Box(x0, y - b, -dep, x1, y, 0, wood[0]); int n = Max(2, (int)Round((x1 - x0) / (double)V(28, 14, 7, 4))); for (int i = 0; i <= n; i++) { int x = Min(x1 - b, x0 + (x1 - x0) * i / n); for (int j = 0; j < dep; j++) q.Box(x, y - b - (dep - j) * 8 / 10, -j - 1, x + b, y - b, -j, wood[1]); q.Box(x, y, -dep, x + b, y + (roofed ? h : rh), -dep + b, wood[1]); } q.Box(x0, y + rh - b + 1, -dep, x1, y + rh + 1, -dep + b, wood[0]); if (Sc == 2) for (int x = x0 + 1; x < x1; x += 2) q.Box(x, y, -dep, x + 1, y + rh - 1, -dep + 1, wood[1]); else if (Sc < 2) for (int i = 0; i < n; i++) { int p0 = Min(x1 - b, x0 + (x1 - x0) * i / n) + b, p1 = Min(x1 - b, x0 + (x1 - x0) * (i + 1) / n), w = p1 - p0, hi = rh - b + 1, th = V(2, 1, 0, 0); for (int x = 0; x < w; x++) { int j = (int)Round(x * (hi - th) / (double)Max(1, w - 1)); foreach (int e in new[] { p0 + x, p1 - 1 - x }) q.Box(e, y + j, -dep + b / 2, e + 1, y + j + th, -dep + b / 2 + 1, wood[1]); } } foreach (int x in new[] { x0, x1 - b }) q.Box(x, y + rh - b + 1, -dep, x + b, y + rh + 1, 0, wood[0]); if (roofed) q.Box(x0, y + h - b, -dep, x1, y + h, -dep + b, wood[1]);
        }
        void TownHouse()
        {
            // the houses of a busy street: arches below, plaster above on rows of teeth, a steep gable
            int y = P, fl = Clamp(F, 1, 6), n = Max(1, N), nz = Max(1, (int)Round(D / Vd(64, 32, 16, 8))), jut = V(6, 3, 1, 1), h1 = H * 88 / 100, k1 = l.Skin, k0 = k1 >= 7 ? 1 : k1, pw = V(14, 7, 3, 2), pp = V(4, 2, 1, 1); var r = Site; Base(r.Grow(pp + V(2, 1, 0, 0)), y, 0); int mid = n / 2, shops = Pick(21, 3); Storeys(ref r, y, fl, H, h1, n, nz, k0, k1, jut, (s, f, i) => f > 0 ? 1 : s == 0 ? i == mid ? 2 : shops == 0 ? 7 : 4 : s == 2 ? i == mid ? 9 : 1 : i % 2 == 0 ? 6 : 1); var low = Site; int at = y; for (int f = 0; f < fl; f++)
            {
                int h = f == 0 ? H : h1, ch = f < fl - 1 ? V(13, 8, 2, 1) : V(6, 3, 1, 1); for (int s = 0; s < 4; s++) { var q = low.On(g, s); int len = low.Long(s), m = (s & 1) == 0 ? n : nz; for (int i = 0; i <= m; i++) { int c = i == 0 ? 0 : i == m ? len : i * 2 == m ? len / 2 : i * 2 < m ? (int)Round(V(6, 3, 1, 0) + (len - 2.0 * V(6, 3, 1, 0)) * i / m) : len - (int)Round(V(6, 3, 1, 0) + (len - 2.0 * V(6, 3, 1, 0)) * (m - i) / m), w = f == 0 ? pw : V(12, 6, 3, 1), a0 = Clamp(c - w / 2, 0, len - w); if (Sc == 3 && f > 0 && i > 0 && i < m) continue; if (f == 0) { q.Box(a0, at, -pp, a0 + w, at + h - ch, 1, stone); q.Box(a0 - V(1, 1, 0, 0), at, -pp - V(1, 1, 0, 0), a0 + w + V(1, 1, 0, 0), at + V(8, 4, 1, 1), 1, stone2); if (Sc < 3) q.Box(a0 - V(1, 1, 0, 0), at + h - ch - V(5, 3, 1, 1), -pp - V(1, 1, 0, 0), a0 + w + V(1, 1, 0, 0), at + h - ch, 1, stone2); if (Sc == 0) q.Box(a0 + 4, at + 14, -pp, a0 + w - 4, at + h - ch - 9, -pp + 1, 0); } else { int e = V(3, 1, 0, 0); q.Box(a0, at, -V(1, 1, 1, 1), a0 + w, at + h - ch, 1, stone); q.Box(a0 + e, at, -V(3, 2, 1, 1), a0 + w - e, at + h - ch, 1, stone2); if (Sc < 3) { q.Box(a0 - 0, at, -V(4, 2, 1, 1), a0 + w, at + V(5, 3, 1, 1), 1, stone2); q.Box(a0, at + h - ch - V(4, 2, 1, 1), -V(4, 2, 1, 1), a0 + w, at + h - ch, 1, stone2); } } } }
                at += h; if (f < fl - 1) low = low.Grow(jut);
            }
            int hc = V(6, 3, 1, 1), o = Max(V(7, 4, 2, 1), Eave(r, at, hc, T)); bool side = W > D && Pick(23, 3) == 2 && a["roof"] == 0; int peak = Top(r, at, o, hc, side ? 1 : 0, Max(1, l.Ped), ks0(k1)); if (l.Roof == 1) { int half = (side ? r.Lz : r.Lx) / 2, gh = Rise(half); foreach (int s in side ? new[] { 1, 3 } : new[] { 0, 2 }) { var q = r.On(g, s); int len = r.Long(s), w = Even(Min(V(18, 9, 4, 2), len / 6)); if (l.Ped < 2 && gh > V(40, 20, 10, 5) && l.Win > 1) Window(q, len / 2 - w / 2, w, at + gh * 24 / 100, Min(gh * 4 / 10, w * 2), T, l.Win); } if (side && Sc < 3) Edge(r, at, o, V(14, 7, 4, 2), 1); if (!side) Edge(r, at, o, V(14, 7, 4, 2)); } if (Pick(24, 2) == 0 && fl > 1) { var q = Site.Grow(jut).On(g, 0); if (n > 2 || Sc < 2) Cloth(q, Site.Grow(jut).Lx / 2 + (int)(W / (double)n / 2) * (n % 2 == 1 ? 1 : 0), y + H + V(14, 7, 3, 2), -V(5, 3, 2, 2), V(18, 9, 4, 2), V(36, 18, 7, 3), Pick(25, 6), 0); } Yard(0, -V(14, 7, 3, 2), W / 2);
        }
        void Insula()
        {
            int y = P, fl = Clamp(F, 1, 7), n = Max(2, N), nz = Max(2, (int)Round(D / Vd(60, 30, 15, 8))), h1 = H * 86 / 100, k = l.Skin, mid = n / 2, bd = V(16, 8, 4, 2); var r = Site; Base(r.Grow(V(3, 2, 1, 0)), y, 0); int gh = H + (fl > 1 ? V(18, 9, 4, 2) : 0); int top = Storeys(ref r, y, fl, gh, h1, n, nz, k, k, 0, (s, f, i) => f > 0 ? 1 : s == 0 ? i == mid ? 0 : 3 : s == 2 ? i == mid ? 2 : 5 : s == 3 && i == 0 ? 3 : 5);
            var q = r.On(g, 0); double bw = (W - 2.0 * V(6, 3, 1, 0)) / n; if (fl > 1) for (int i = 0; i < n; i++) if (i != mid && Sc < 3) { int c = Mid(W, n, i, V(6, 3, 1, 0)), w = V(12, 6, 3, 1); Window(q, c - w / 2, w, y + H * 80 / 100 + V(8, 4, 1, 1), V(12, 6, 3, 1), T, 3, 0); }
            // the house door between half columns under a little gable
            int dw = Even(Min((int)(bw * 0.5), V(24, 12, 6, 3))), dh = V(44, 22, 11, 6), cx = W / 2 + ((n & 1) == 0 ? (int)(bw / 2) : 0); cx = Mid(W, n, mid, V(6, 3, 1, 0)); int pd = V(8, 4, 2, 1), ph = dh + V(10, 5, 2, 1), gw = dw + 2 * pd + V(8, 4, 2, 2); Door(q, cx - dw / 2, dw, y, dh, T, l.Door, 1); foreach (int x in new[] { cx - gw / 2, cx + gw / 2 - pd }) Column(q, x, y, -pd / 2, ph, pd, Max(1, l.Order), 1, 1); var er = new Rect(-W / 2 + cx - gw / 2, -pd / 2, -W / 2 + cx + gw / 2, 1); int eh = V(10, 5, 2, 1), eo = Out(eh, l.Order); Entab(er, y + ph, eh, pd, l.Order, 1, 11, null, 0, 0); if (Sc < 3) { Roof(new Rect(er.X0 - eo, er.Z0 - eo, er.X1 + eo, 1), y + ph + eh, 10, 2); Pediment(er, 0, y + ph + eh, eo, V(4, 2, 1, 1), pd, 1, l.Order, 2, ks0(k)); }
            if (fl > 1) { int by = y + gh; foreach (int s in new[] { 0, 3 }) { var p = r.On(g, s); int len = r.Long(s), b = V(5, 3, 1, 1); p.Box(0, by - b, -bd, len, by, 0, stone); p.Box(0, by - V(2, 1, 1, 1), -bd - V(1, 1, 0, 0), len, by, 0, stone2); for (int x = V(4, 2, 1, 1); x < len - b; x += V(16, 8, 4, 2)) for (int j = 0; j < bd * 3 / 4; j++) p.Box(x, by - b - (bd * 3 / 4 - j) / 2 - 1, -j - 1, x + V(5, 3, 1, 1), by - b, -j, stone3); int rh = V(14, 7, 3, 2); p.Box(0, by + rh - V(2, 1, 1, 1), -bd, len, by + rh, -bd + V(2, 1, 1, 1), wood[0]); for (int x = 0; x < len; x += V(6, 3, 2, 2)) p.Box(x, by, -bd, x + V(2, 1, 1, 1), by + rh, -bd + V(2, 1, 1, 1), wood[1]); if (Sc < 2 && l.Yard == 5) for (int i = 0; i < (s == 0 ? n : nz); i++) if (i % 2 == 1) Shrub(p, Mid(len, s == 0 ? n : nz, i, V(6, 3, 0, 0)) + V(20, 10, 0, 0), by, -bd / 2, V(20, 10, 0, 0), 1); } }
            int o = Max(V(8, 4, 2, 1), Eave(r, top, V(7, 4, 2, 1), T)); int peak = Top(r, top, o, V(5, 3, 1, 1), W >= D ? 1 : 0, 1, ks0(k)); Yard(0, -V(20, 10, 5, 2), W / 2);
        }
        void Craticium()
        {
            int y = P, fl = Clamp(F, 1, 5), n = Max(2, N), nz = Max(2, (int)Round(D / Vd(56, 28, 14, 7))), pd = V(36, 18, 9, 4), h1 = H * 92 / 100, k = l.Skin; var full = Site; Base(full.Grow(V(3, 2, 1, 0)), y, 0); var r = new Rect(full.X0, pd, full.X1, full.Z1); if (fl > 1) { Walls(r, y, y + H, T, k == 9 ? 8 : k, Shell ? 0 : 2); for (int s = 0; s < 4; s++) { int ss = s; Bays(r, s, y, H, T, (s & 1) == 0 ? n : nz, i => ss == 0 ? i == n / 2 ? 2 : 1 : ss == 2 ? i == 0 ? 2 : 1 : i % 2 == 0 ? 1 : 0); } if (!Shell) { Pave(r.Grow(-T), y, 1, 2); if (Sc < 2) Cells(r.Grow(-T), y, H, n, 0); }
                // the front of the upper storeys rests on columns
                int hb = V(6, 3, 1, 1), hc = H - hb - Fs, d = Thick(hc, l.Order); var at = Spots(W, n + 1, d); for (int i = 0; i <= n; i++) if (Abs(at[i] + d / 2 - W / 2) > 0) Column(full.On(g, 0), at[i], y, 0, hc, d, l.Order, l.Shaft); foreach (int s in new[] { 1, 3 }) { var q = full.On(g, s); q.Box(s == 1 ? D - pd : 0, y + hc, 0, s == 1 ? D : pd, y + H - Fs, T, wood[1]); } full.On(g, 0).Box(0, y + hc, 0, W, y + H - Fs, T, wood[1]); }
            var up = fl > 1 ? full : r; int yy = fl > 1 ? y + H : y; if (fl > 1) { Pave(up, yy, Fs, 3); if (!Shell && Sc < 2) { g.Box(up.X0 + T, yy - Fs, r.Z1 - T - V(16, 8, 0, 0), up.X0 + T, yy, r.Z1 - T, 0); Stairs(r.Grow(-T), 2, y, yy); } } int nn = Max(1, fl - 1); int top = Storeys(ref up, yy, nn, fl > 1 ? h1 : H, h1, n, nz, k, k, 0, (s, f, i) => fl == 1 && f == 0 && s == 0 && i == n / 2 ? 2 : s == 0 && f == 0 && fl > 1 ? i == n / 2 ? 2 : 1 : (i + f) % 2 == 0 ? 1 : 0); if (fl > 1) Balcony(up.On(g, 0), 0, W, yy, V(18, 9, 4, 2), false, h1); int o = V(8, 4, 2, 1); Top(up, top, o, V(4, 2, 1, 1), Pick(11, 2) == 0 ? 0 : 1, 1, ks0(k)); Yard(0, -V(26, 13, 6, 3), W / 2);
        }
        void Domus()
        {
            int y = P, k = l.Skin, t = T, za = D * (D < V(340, 170, 85, 42) ? 64 : 46) / 100, sw = Clamp(W * 22 / 100, V(44, 22, 11, 5), V(64, 32, 16, 8)), n = Max(3, N) | 1; var r = Site; Base(r.Grow(V(3, 2, 1, 0)), y, 0); int e = High(H), oo = Out(e, l.Order), top = y + H + e; Walls(r, y, top, t, k, Shell ? 0 : 2); for (int s = 0; s < 4; s++) { int m = (s & 1) == 0 ? n : Max(3, (int)Round(D / Vd(72, 36, 18, 9))), ss = s; Bays(r, s, y, H, t, m, i => ss == 0 ? i == m / 2 ? 2 : i == 0 || i == m - 1 ? 3 : 0 : ss == 2 ? i == m / 2 ? 2 : 5 : i % 2 == 0 ? 5 : 0); }
            int w1 = Min(V(64, 32, 16, 8), W - 2 * sw - V(20, 10, 5, 2)), fz = sw; var c1 = new Rect(-w1 / 2, fz + (za - fz) / 2 - w1 * 4 / 10, w1 / 2, fz + (za - fz) / 2 + w1 * 4 / 10); int ww = V(34, 17, 9, 4); var c2 = new Rect(-W / 2 + t + ww, za + t + ww, W / 2 - t - ww, D - sw - ww); int d = Thick(H, l.Order); Court(c1, 0, y, H, 2, 2, 15, 1, null, false); int nx = Max(2, c2.Lx / V(42, 21, 11, 5) + 1), nz2 = Max(2, c2.Lz / V(42, 21, 11, 5) + 1); if (c2.Lz > V(20, 10, 5, 3)) Court(c2, 0, y, H, nx, nz2, 15, l.Frieze == 1 ? 1 : l.Frieze, null, false);
            int o = Max(V(6, 3, 2, 1), Eave(r, top, V(6, 3, 1, 1), t)); var R = r.Grow(o); if (c2.Lz > V(20, 10, 5, 3)) RoofRing(R, top, c1.Grow(-oo), c2.Grow(-oo)); else RoofRing(R, top, c1.Grow(-oo)); Seal(r, t, top, 15, k); for (int s = 0; s < 4; s++) Antefixes(R, s, top); Pool(c1.Grow(-V(4, 2, 1, 0)), y, V(5, 3, 1, 1)); if (Sc < 2) { Pedestal(g, 0, y, c1.Mz, V(10, 5, 0, 0), V(7, 4, 0, 0)); Statue(g, 0, y + V(7, 4, 0, 0), c1.Mz, V(24, 12, 0, 0), 4, bronze2, bronze3, gold); } if (c2.Lz > V(40, 20, 10, 5)) { int pw = Min(c2.Lx * 4 / 10, V(60, 30, 15, 8)); Pool(new Rect(-pw / 2, c2.Mz - c2.Lz * 28 / 100, pw / 2, c2.Mz + c2.Lz * 28 / 100), y, V(8, 4, 2, 1)); foreach (int s in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) { int x = s * (c2.Lx / 2 - V(14, 7, 3, 2)), z = c2.Mz + j * (c2.Lz / 2 - V(14, 7, 3, 2)); if (l.Yard == 5) Shrub(g, x, y, z, V(36, 18, 9, 5), 1); else if (Sc < 3) { Pedestal(g, x, y, z, V(10, 5, 3, 1), V(14, 7, 3, 1)); if (l.Stat > 1) Statue(g, x, y + V(14, 7, 3, 1), z, V(30, 15, 8, 4), (s + 1) * 2 + (j + 1) / 2); else Urn(g, x, y + V(14, 7, 3, 1), z, V(14, 7, 4, 2)); } } }
            if (!Shell && Sc < 2)
            {
                // rooms on both sides of the atrium, the study behind it, the dining room at the end
                int dw = V(18, 9, 0, 0), dh = V(40, 20, 0, 0), wt = V(5, 3, 0, 0), hh = H + e; void Way(int x0, int z0, int x1, int z1, bool alongX, int m) { g.Box(x0, y, z0, x1, y + hh, z1, inner); var rr = new Rect(x0, z0, x1, z1); int len = alongX ? rr.Lx : rr.Lz; for (int s = 0; s < 4; s++) if ((s & 1) == (alongX ? 0 : 1)) { var q = rr.On(g, s); for (int i = 0; i < len; i++) for (int j = 0; j < hh; j++) q.Set(i, y + j, 0, Fresco(i, j, len, hh)); } for (int i = 0; i < m; i++) { int c = (alongX ? x0 : z0) + Mid(len, m, i); if (alongX) g.Box(c - dw / 2, y, z0, c + dw / 2, y + dh, z1, 0); else g.Box(x0, y, c - dw / 2, x1, y + dh, c + dw / 2, 0); } }
                foreach (int s in new[] { -1, 1 }) { int x0 = s < 0 ? -W / 2 + sw - wt : W / 2 - sw; Way(x0, t, x0 + wt, za, false, 3); int cell = (za - fz) / 2; for (int i = 0; i < 2; i++) { int z = fz + i * cell; g.Box(s < 0 ? -W / 2 + t : x0, y, z - wt, s < 0 ? x0 : W / 2 - t, y + hh, z, inner); var rm = s < 0 ? new Rect(-W / 2 + t, z, x0, z + cell - wt) : new Rect(x0 + wt, z, W / 2 - t, z + cell - wt); if (Rooms) Furnish(rm, y, H, i + s + 3); } }
                Way(-W / 2 + sw, fz - wt, W / 2 - sw, fz, true, 1); Way(-W / 2 + t, za - wt, W / 2 - t, za, true, 3); g.Box(-V(26, 13, 0, 0), y, za - wt, V(26, 13, 0, 0), y + V(48, 24, 0, 0), za, 0); Way(-W / 2 + t, D - sw, W / 2 - t, D - sw + wt, true, 3); if (Rooms) { Table(g, -V(16, 8, 0, 0), y, za - V(34, 17, 0, 0), V(32, 16, 0, 0), V(12, 6, 0, 0)); int zz = D - sw / 2 - V(4, 2, 0, 0); Couch(g, -V(16, 8, 0, 0), y, D - t - V(15, 8, 0, 0)); foreach (int s in new[] { -1, 1 }) Couch(g.At(s * V(40, 20, 0, 0), 0, zz - V(15, 8, 0, 0), s < 0 ? 1 : 3), s < 0 ? -V(30, 15, 0, 0) : 0, y, 0); } Pave(new Rect(r.X0 + t, t, r.X1 - t, c1.Z0 - V(4, 2, 0, 0)), y, 1, 2);
            }
            Yard(0, -V(10, 5, 2, 1), W / 2);
        }
        /// <summary>A block with its own roof. back: what stands at its other gable. Returns the height of its ridge.</summary>
        int Tower(Rect r, int y, int fl, int h, int nx, int nz, int k0, int k1, Func<int, int, int, int> what, int kindOf, int axis, bool cells = true, int ped = 1, bool clear = false) { if (clear && !Shell) { var c = Cornice(V(6, 3, 1, 1), l.Order); int oo = Max(V(7, 4, 2, 1), c.Count > 0 ? c[c.Count - 1].P : 0), kk = kindOf == 0 ? l.Roof : kindOf, y1 = y + h + (fl - 1) * (h * 9 / 10); if (kk == 3) g.Box(r.X0 + T, y, r.Z0 + T, r.X1 - T, y1, r.Z1 - T, 0); else Clear(r.Grow(-T), y, r.Grow(oo), y1, kk == 2 ? 15 : axis == 0 ? 10 : 5); } int top = Storeys(ref r, y, fl, h, h * 9 / 10, nx, nz, k0, k1, 0, what, cells), o = Max(V(7, 4, 2, 1), Eave(r, top, V(6, 3, 1, 1), T)); return Top(r, top, o, V(5, 3, 1, 1), axis, ped, ks0(k1), kindOf); }
        /// <summary>A corner room of a villa: couches round a table, a study with book rolls, upstairs a bedroom. far: the side opposite the door.</summary>
        void Corner(Rect r, int y, int h, int far, int f)
        {
            if (!Rooms || Sc > 1 || r.Lx < V(50, 25, 0, 0) || r.Lz < V(90, 45, 0, 0)) return; bool left = far == 1; var q = r.On(g, far); var q0 = r.On(g, 0); int len = r.Lz, cw = V(30, 15, 0, 0), cd = V(14, 7, 0, 0), lx = left ? r.X1 - V(8, 4, 0, 0) : r.X0 + V(8, 4, 0, 0);
            if (f > 0) { Couch(q, len / 2 - cw / 2, y, 0); Chest(q0, r.Lx / 2 - V(10, 5, 0, 0), y, 0); Lamp(g, lx, y, r.Z0 + V(8, 4, 0, 0), V(28, 14, 0, 0)); return; }
            if (left)
            {
                int ux = cw + V(6, 3, 0, 0), uz = cw + 2 * cd; var u = new Rect(r.X0, r.Z0 + V(6, 3, 0, 0), r.X0 + ux, r.Z0 + V(6, 3, 0, 0) + uz); Couch(u.On(g, 1), cd, y, 0); Couch(u.On(g, 0), 0, y, 0); Couch(u.On(g, 2), ux - cw, y, 0); Table(g, u.X0 + cd + V(5, 3, 0, 0), y, u.Mz - V(6, 3, 0, 0), V(12, 6, 0, 0), V(12, 6, 0, 0)); Jar(g, lx, y, r.Z1 - V(30, 15, 0, 0), V(20, 10, 0, 0));
            }
            else { Shelf(q, len / 2 - V(16, 8, 0, 0), y, 0, V(32, 16, 0, 0), Min(h * 7 / 10, V(40, 20, 0, 0)), 2); Table(g, r.Mx - V(8, 4, 0, 0), y, r.Mz - V(26, 13, 0, 0), V(13, 7, 0, 0), V(28, 14, 0, 0)); Bench(q.At(0, 0, r.Lx / 2 + V(12, 6, 0, 0)), len / 2 + V(12, 6, 0, 0), y, 0, V(18, 9, 0, 0)); Chest(q0, r.Lx / 2 - V(10, 5, 0, 0), y, 0); }
            Lamp(g, lx, y, r.Z0 + V(8, 4, 0, 0), V(28, 14, 0, 0));
        }
        void Villa()
        {
            int y = P, k = l.Skin, tw = Even(Max(V(72, 36, 18, 9), W * 21 / 100)), pd = V(48, 24, 12, 6), fl = Clamp(F, 1, 3), n = Max(3, N), mid = W - 2 * tw, dp = V(20, 10, 5, 2); var all = new Rect(-W / 2, 0, W / 2, D); Base(all.Grow(V(3, 2, 1, 0)), y, 0); var hall = new Rect(-W / 2 + tw / 2, pd + dp, W / 2 - tw / 2, D); int m = Max(3, mid / V(64, 32, 16, 8)) | 1, bays = m + 2; Tower(hall, y, fl, H, bays, 2, k, ks0(k), (s, f, i) => s == 0 && f == 0 ? i == bays / 2 ? 2 : 1 : s == 0 || s == 2 ? (s == 2 && f == 0 && i == bays / 2 ? 2 : 1) : 0, 1, 1);
            foreach (int s in new[] { -1, 1 }) { var tr = s < 0 ? new Rect(-W / 2, 0, -W / 2 + tw, pd + dp + V(64, 32, 16, 8)) : new Rect(W / 2 - tw, 0, W / 2, pd + dp + V(64, 32, 16, 8)); Tower(tr, y, fl, H + V(6, 3, 1, 1), 1, 2, k, ks0(k), (d, f, i) => d == 2 ? f > 0 ? 2 : 0 : d == (s < 0 ? 3 : 1) && f == 0 ? i == (s < 0 ? 0 : 1) ? 2 : 0 : 1, a["roof"] > 0 ? 0 : 1, 0, false, l.Ped, true); int th = H + V(6, 3, 1, 1); if (!Shell) for (int f = 0; f < fl; f++) Corner(tr.Grow(-T), y + (f == 0 ? 0 : th + (f - 1) * (th * 9 / 10)), th, s < 0 ? 1 : 3, f); }
            int hp = H * 80 / 100; var walk = new Rect(-mid / 2 - 1, V(8, 4, 2, 1), mid / 2 + 1, pd + dp); int e = High(hp), dc = Thick(hp, l.Order); { var at = Spots(mid, n, dc); var q = g.At(-mid / 2, 0, walk.Z0); int pl = V(12, 6, 3, 1); for (int i = 0; i < n; i++) Column(q, at[i], y, 0, hp, dc, l.Order, l.Shaft); int gap = V(30, 15, 8, 4); for (int i = 0; i + 1 < n; i++) if (2 * i != n - 2 && Abs(at[i] + at[i + 1] + dc - mid) > gap) { int x0 = at[i] + dc, x1 = at[i + 1]; q.Box(x0, y, dc / 2 - V(2, 1, 1, 0), x1, y + pl, dc / 2 + V(2, 1, 0, 1), wall); q.Box(x0, y + pl, dc / 2 - V(3, 2, 1, 0), x1, y + pl + V(2, 1, 1, 1), dc / 2 + V(3, 2, 0, 1), foot); } Entab(new Rect(walk.X0, walk.Z0, walk.X1, walk.Z1), y + hp, e, Max(dc, V(6, 3, 1, 1)), l.Order, l.Frieze, 1); int o = Out(e, l.Order); var R = new Rect(walk.X0, walk.Z0 - o, walk.X1, walk.Z1); Antefixes(R, 0, y + hp + e); Roof(R, y + hp + e, 1); }
            int sw = V(56, 28, 14, 7), c0 = V(10, 5, 2, 1); int reach = 0; if (y > Step) reach = Steps(all.Grow(V(3, 2, 1, 0)), 0, y, W / 2 + V(3, 2, 1, 0) - sw / 2, W / 2 + V(3, 2, 1, 0) + sw / 2, c0, 0); if (Sc < 3 && l.Roof < 3) Flue(hall, true, y, y + H + (fl - 1) * (H * 9 / 10), V(16, 8, 4, 0)); Yard(0, -reach - V(8, 4, 2, 1), W * 4 / 10);
        }
        /// <summary>Three couches round a table laid for dinner, open to the front.</summary>
        void Dine(int cx, int cz, int y)
        {
            int w = V(38, 19, 0, 0), d = V(30, 15, 0, 0), c = V(15, 7, 0, 0); var r = new Rect(cx - w, cz - d, cx + w, cz + d); g.Box(r.X0 + V(8, 4, 0, 0), y, r.Z0, r.X1 - V(8, 4, 0, 0), y + 1, r.Z1 - V(6, 3, 0, 0), foot2); Couch(r.On(g, 2), r.Lx / 2 - c, y, 0); Couch(r.On(g, 1), r.Lz / 2 - c - V(6, 3, 0, 0), y, 0); Couch(r.On(g, 3), r.Lz / 2 - c + V(6, 3, 0, 0), y, 0); Table(g, cx - V(10, 5, 0, 0), y, cz - V(8, 4, 0, 0), V(20, 10, 0, 0), V(14, 7, 0, 0));
        }
        void Palace()
        {
            int y = P, k = l.Skin, fl = Clamp(F, 1, 4), tw = Even(W * 19 / 100), hw = Even(W * 40 / 100), dz = V(40, 20, 10, 5), pd = V(50, 25, 12, 6), h1 = H * 9 / 10; Base(new Rect(-W / 2, 0, W / 2, D).Grow(V(4, 2, 1, 1)), y, 0); var wing = new Rect(-W / 2 + tw / 2, pd + dz, W / 2 - tw / 2, D - V(10, 5, 2, 1)); int m = Max(5, W / V(58, 29, 15, 7)) | 1; var body = wing; climb = false; int top = Storeys(ref body, y, fl, H, h1, m, 3, k, k, 0, (s, f, i) => s == 0 && f == 0 ? 8 : s == 2 && f == 0 && i == m / 2 ? 2 : s == 0 || s == 2 ? 1 : 0, false); climb = true; for (int f = 0; f < fl; f++) { int yf = y + (f == 0 ? 0 : H + (f - 1) * h1), h = f == 0 ? H : h1; var q = body.On(g, 0); double bw = (body.Lx - 2.0 * V(6, 3, 1, 0)) / m; int d = V(8, 4, 2, 1); for (int i = 0; i <= m; i++) Pilaster(q, Clamp((int)Round(V(6, 3, 1, 0) + i * bw) - d / 2, 0, body.Lx - d), yf, d, h - V(5, 3, 1, 1), V(2, 1, 1, 1), l.Order, 1); if (f == 0 && !Shell) { Wall(new Rect(body.X0 + T, body.Z0 + V(34, 17, 8, 4), body.X1 - T, body.Z1).On(g, 0), 0, body.Lx - 2 * T, y, y + H - Fs, V(5, 3, 1, 1), 7, 2); Bays(new Rect(body.X0 + T, body.Z0 + V(34, 17, 8, 4), body.X1 - T, body.Z1), 0, y, H, V(5, 3, 1, 1), m, i => i % 2 == (m / 2) % 2 ? 2 : 0); } } int o = Max(V(8, 4, 2, 1), Eave(body, top, V(8, 4, 2, 1), T)); Top(body, top, o, V(6, 3, 1, 1), 1, 1, ks0(k), a["roof"] > 0 ? 0 : 1);
            foreach (int s in new[] { -1, 1 }) { var tr = s < 0 ? new Rect(-W / 2, pd - V(20, 10, 5, 2), -W / 2 + tw, D) : new Rect(W / 2 - tw, pd - V(20, 10, 5, 2), W / 2, D); var tt = tr; if (!Shell) g.Box(tr.X0 + T, y, tr.Z0 + T, tr.X1 - T, y + H + fl * h1, tr.Z1 - T, 0); int t2 = Storeys(ref tt, y, fl + 1, H, h1, 2, 3, k, k, 0, (d, f, i) => d == (s < 0 ? 3 : 1) && f < fl ? i == 1 ? 2 : 0 : f == 0 && d == 0 ? 7 : 1, false); for (int c = 0; c < 4; c++) foreach (int x in new[] { 0, tr.Long(c) - V(10, 5, 2, 1) }) Pilaster(tr.On(g, c), x, y, V(10, 5, 2, 1), H - V(5, 3, 1, 1), V(3, 2, 1, 1), l.Order, l.Shaft == 4 ? 4 : 1); int oo = Max(V(8, 4, 2, 1), Eave(tr, t2, V(8, 4, 2, 1), T)); Top(tr, t2, oo, V(6, 3, 1, 1), 0, 1, ks0(k), a["roof"] > 0 ? 0 : 2); }
            if (Rooms && Sc < 2)
            {
                // the great hall: a runner between the doors, couches round tables, fire bowls and statues along the walls
                var hall = new Rect(-W / 2 + tw + V(4, 2, 0, 0), body.Z0 + V(40, 20, 0, 0) + T, W / 2 - tw - V(4, 2, 0, 0), body.Z1 - T); g.Box(-V(14, 7, 0, 0), y, hall.Z0, V(14, 7, 0, 0), y + 1, hall.Z1, foot); foreach (int s in new[] { -V(14, 7, 0, 0), V(12, 6, 0, 0) }) g.Box(s, y, hall.Z0, s + V(2, 1, 0, 0), y + 1, hall.Z1, line);
                int half = hall.X1 - V(20, 10, 0, 0), sets = Clamp(half / V(104, 52, 0, 0), 1, 3); if (hall.Lz >= V(76, 38, 0, 0) && half >= V(90, 45, 0, 0)) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < sets; i++) { int cx = s * (V(20, 10, 0, 0) + half * (2 * i + 1) / (2 * sets)); Dine(cx, hall.Mz + V(4, 2, 0, 0), y); if (i < sets - 1) Brazier(g, s * (V(20, 10, 0, 0) + half * (i + 1) / sets), y, hall.Mz, V(26, 13, 0, 0)); }
                foreach (int s in new[] { -1, 1 }) foreach (int back in new[] { 0, 1 }) { int x = s * V(24, 12, 0, 0), z = back == 0 ? hall.Z0 + V(12, 6, 0, 0) : hall.Z1 - V(10, 5, 0, 0); if (back == 0) Brazier(g, x, y, z, V(26, 13, 0, 0)); else { Pedestal(g, x, y, z, V(14, 7, 0, 0), V(12, 6, 0, 0)); Statue(g, x, y + V(12, 6, 0, 0), z, V(34, 17, 0, 0), s > 0 ? 2 : 4); } }
            }
            // the show side: columns as high as the house, a gable, statues
            int hh = Max(H, (int)(H * (fl > 1 ? 1.62 : 1))), n = Max(4, Even(N + 2)); var st = new Rect(-hw / 2, 0, hw / 2, wing.Z0 + V(10, 5, 2, 1)); int dd = Thick(hh, l.Order), e = High(hh), eo = Out(e, l.Order); Line(st, 0, y, hh, n); foreach (int s in new[] { 1, 3 }) { var q = st.On(g, s); Column(q, s == 1 ? st.Lz - dd - V(10, 5, 2, 1) : V(10, 5, 2, 1), y, 0, hh, dd, l.Order, l.Shaft, 9999); } Entab(st, y + hh, e, Max(dd, V(8, 4, 2, 1)), l.Order, l.Frieze, 11); if (!Shell) Coffers(new Rect(st.X0 + dd, dd, st.X1 - dd, wing.Z0), y + hh + Split(e, l.Frieze)[0], V(4, 2, 1, 1)); int yt = y + hh + e; int zb = wing.Mz; Roof(new Rect(st.X0 - eo, -eo, st.X1 + eo, zb), yt, 10); Under(new Rect(st.X0, 0, st.X1, zb), 2, new Rect(st.X0 - eo, -eo, st.X1 + eo, zb), yt, 10, V(4, 2, 1, 1), ks0(k)); Pediment(st, 0, yt, eo, Max(1, Split(e, l.Frieze)[2] - 1), T, l.Ped, l.Order); Edge(st, yt, eo, V(28, 14, 7, 4), 0, false); int dh = V(64, 32, 16, 8), dw = Even(dh / 2); var bq = body.On(g, 0); int cw = dw + V(20, 10, 5, 2); bq.Box(body.Lx / 2 - cw / 2, y, 0, body.Lx / 2 + cw / 2, y + dh + V(12, 6, 3, 1), T, stone); Door(bq, body.Lx / 2 - dw / 2, dw, y, Min(dh, H + (fl > 1 ? H / 3 : -V(8, 4, 2, 1))), T, l.Door);
            if (l.Stat > 1) foreach (int s in new[] { -1, 1 }) { Pedestal(g, s * (hw / 2 + V(26, 13, 6, 3)), y, V(20, 10, 5, 2), V(20, 10, 5, 2), V(20, 10, 4, 2)); Lion(g, s * (hw / 2 + V(26, 13, 6, 3)), y + V(20, 10, 4, 2), V(14, 7, 4, 2), V(26, 13, 6, 3)); } Yard(0, -Run(y) - V(14, 7, 3, 2), W * 4 / 10);
        }

        // ---- shops, workshops and stores ----
        static readonly string[][] Signs = {
            new[] { "...####...", "....##....", "..#.##.#..", "..######..", "..######..", "..######..", "...####...", "...####...", "....##....", "....##...." }, new[] { "..........", "...####...", ".###..###.", "##..##..##", "#..####..#", "#..####..#", "##..##..##", ".###..###.", "...####...", ".........." },
            new[] { "..........", "##########", ".########.", ".########.", "..######..", "...####...", "....##....", "....##....", "...####...", "..######.." }, new[] { "..........", "#....###..", "##..#####.", "###.######", ".#########", "###.######", "##..#####.", "#....###..", "..........", ".........." } };
        /// <summary>A painted board on an iron arm: 0 jar, 1 loaf, 2 cup, 3 fish. The pen stands on the wall.</summary>
        void Sign(Pen q, int x, int y, int look)
        {
            if (Sc == 3) return; int w = V(14, 7, 4, 0), z1 = -V(6, 3, 1, 0), z0 = z1 - w, a0 = x - V(1, 0, 0, 0), a1 = x + 1; q.Box(x, y + w + V(2, 1, 0, 0), z0 - V(2, 1, 0, 0), a1, y + w + V(4, 2, 1, 0), 0, iron); if (Sc == 0) foreach (int z in new[] { z0 + 2, z1 - 3 }) q.Box(x, y + w, z, a1, y + w + 2, z + 1, iron); else if (Sc == 1) q.Box(x, y + w, z0 + 3, a1, y + w + 1, z0 + 4, iron);
            q.Box(a0, y, z0, a1, y + w, z1, wood[1]); q.Box(a0, y + 1, z0 + 1, a1, y + w - 1, z1 - 1, linen); byte c = look == 0 ? clay : look == 1 ? g.C(0xb98242) : look == 2 ? red : blue; if (Sc == 0) { for (int i = 0; i < 10; i++) for (int j = 0; j < 10; j++) if (Signs[look][9 - j][i] == '#') q.Box(a0, y + 2 + j, z0 + 2 + i, a1, y + 3 + j, z0 + 3 + i, c); } else q.Box(a0, y + 2 - V(0, 0, 1, 0), z0 + 2 - V(0, 0, 1, 0), a1, y + w - 2 + V(0, 0, 1, 0), z1 - 2 + V(0, 0, 1, 0), c);
        }
        /// <summary>A mill of lava stone: a bell that is turned on a cone with a beam.</summary>
        void Mill(Pen q, int x, int y, int z, int h)
        {
            byte lava = g.C(0x6a6662), dark = g.C(0x4f4c4a); if (h < 9) { int w = V(3, 3, 2, 1); q.Box(x - w, y, z - w, x + w, y + 1, z + w, stone3); q.Box(x - Max(1, w - 1), y + 1, z - Max(1, w - 1), x + Max(1, w - 1), y + h, z + Max(1, w - 1), lava); return; }
            double k = h / 28.0; Lathe(q, x, z, new[] { y, 11 * k, y + 5 * k, 11 * k, y + 5.1 * k, 8.4 * k, y + 9 * k, 8 * k, y + 17 * k, 4.6 * k, y + h, 9.4 * k }, lava, 0, (b0, an) => b0 < y + 5 * k ? stone3 : b0 > y + h - 2 * k ? dark : lava); q.Fill(x - 8 * k, y + h - 5 * k, z - 8 * k, x + 8 * k, y + h, z + 8 * k, (a0, b0, c0) => Sq(a0 - x) + Sq(c0 - z) < Sq(4.6 * k + (b0 - y - 17 * k) / (11 * k) * 4.8 * k - 1.6 * k) ? -1 : 0);
            int t = V(2, 1, 1, 1), by = y + (int)(16 * k); q.Box(x - (int)(19 * k), by, z - t / 2, x + (int)(19 * k), by + t, z - t / 2 + t, wood[0]);
        }
        /// <summary>A domed oven of brick w wide, its mouth to the front of the pen, a fire inside.</summary>
        void Oven(Pen q, int x, int y, int z, int w)
        {
            int R = w / 2, b = Max(1, w * 3 / 10), mw = Even(Max(2, w * 34 / 100)); if (w < 8) { q.Box(x - R, y, z, x + R, y + b + 1, z + w, brick); q.Box(x - Max(1, R - 1), y + b + 1, z + 1, x + Max(1, R - 1), y + b + 2, z + w - 1, brick2); q.Box(x - 1, y + b, z - 0, x + 1, y + b + 1, z + 1, fire); return; }
            On(q, () => Walls(new Rect(x - R, z, x + R, z + w), y, y + b, 1, 3, 0)); q.Box(x - R + 1, y, z + 1, x + R - 1, y + b, z + w - 1, brick); q.Box(x - R - 1, y + b - V(2, 1, 1, 1), z - V(2, 1, 1, 0), x + R + 1, y + b, z + w, stone2); double hi = R * 0.86; q.Fill(x - R, y + b, z, x + R, y + b + hi + 1, z + w, (a0, b0, c0) => { double u = (a0 - x) / R, v = (b0 - y - b) / hi, s = (c0 - z - R) / R, d = u * u + v * v + s * s; if (d >= 1) return 0; return Hash((int)(Atan2(u, s) * R / V(7, 4, 2, 2) + 40), (int)(b0 - y) / V(3, 2, 1, 1), seed) < 0.3 ? brick2 : brick; });
            int ys = y + b + Max(1, w / 9); Arch(q, x - mw / 2, mw, y + b, ys, z, z + w * 62 / 100, V(5, 3, 1, 1), V(1, 1, 0, 0), 3, false, false); q.Box(x - mw / 2 - V(5, 3, 1, 1), y + b, z, x - mw / 2, ys, z + V(8, 4, 2, 2), brick2); q.Box(x + mw / 2, y + b, z, x + mw / 2 + V(5, 3, 1, 1), ys, z + V(8, 4, 2, 2), brick2); q.Box(x - mw / 2, y + b, z + w * 62 / 100 - 1, x + mw / 2, ys + mw / 2, z + w * 62 / 100, black); if (Sc < 2) foreach (int s in new[] { -1, 0, 1 }) Flame(q, x + s * mw / 4, y + b, z + w * 48 / 100, V(9, 5, 0, 0) - Abs(s) * 2); else q.Box(x - 1, y + b, z + 1, x + 1, y + b + 1, z + 2, fire);
        }
        /// <summary>Tiles on top of a free wall t thick.</summary>
        void Coping(Rect r, int y, int t, int mask = 15)
        {
            int o = V(3, 2, 1, 0), p = V(8, 4, 2, 2); for (int s = 0; s < 4; s++) { if ((mask >> s & 1) == 0) continue; var q = r.On(g, s); int len = r.Long(s); for (int x = 0; x < len; x++) for (int z = -o; z < t + o; z++) { int e = Min(z + o, t + o - 1 - z), h = 1 + e / 2; bool rib = Sc < 3 && Mod(x - len / 2, p) < Max(1, p / 4), mid = e >= (t + 2 * o - 1) / 2; double v = Hash((x + 4096) / p, s, seed + 8); q.Box(x, y, z, x + 1, y + h + (rib || mid ? 1 : 0), z + 1, mid ? ridge : rib ? roof3 : v < 0.25 ? roof2 : roof); } }
        }
        /// <summary>A jar sunk in the ground with its lid.</summary>
        void Dolium(int x, int y, int z, int r)
        {
            if (r < 2) { g.Box(x - 1, y, z - 1, x + 1, y + 1, z + 1, clay); return; } int h = V(5, 3, 1, 1); for (int i = -r; i < r; i++) for (int j = -r; j < r; j++) { double d = Sqrt(Sq(i + 0.5) + Sq(j + 0.5)) / r; if (d >= 1) continue; int e = Max(1, (int)Round(h * Sqrt(1 - d * d) + 0.2)); g.Box(x + i, y, z + j, x + i + 1, y + e, z + j + 1, clay); if (d < 0.62) g.Box(x + i, y + e, z + j, x + i + 1, y + e + V(2, 1, 1, 1), z + j + 1, d > 0.46 && Sc < 2 ? clay2 : wood[0]); }
        }
        /// <summary>A barrel standing on its end.</summary>
        void Cask(Pen q, int x, int y, int z, int h) { if (h < 6) { q.Box(x - 1, y, z - 1, x + 1, y + Min(h, 3), z + 1, wood[0]); return; } double r = h * 0.36; Lathe(q, x, z, new[] { y, r * 0.84, y + h * 0.5, r, y + h, r * 0.84 }, wood[0], 0, (b0, an) => { double f = (b0 - y) / h; return Abs(f - 0.16) < 0.055 || Abs(f - 0.84) < 0.055 ? iron : ((int)(an * 6 + 40) & 1) == 0 ? wood[0] : wood[1]; }); }
        /// <summary>A crate of boards.</summary>
        void Crate(Pen q, int x, int y, int z, int w) { q.Box(x, y, z, x + w, y + w, z + w, wood[1]); if (w < 6) return; int b = w >= 12 ? 2 : 1; for (int i = 0; i < w; i++) for (int j = 0; j < w; j++) { bool f = i < b || j < b || i >= w - b || j >= w - b || Abs(i - j) < b; if (!f) continue; q.Set(x + i, y + j, z, wood[0]); q.Set(x + i, y + j, z + w - 1, wood[0]); q.Set(x, y + j, z + i, wood[0]); q.Set(x + w - 1, y + j, z + i, wood[0]); if (i < b || j < b || i >= w - b || j >= w - b) q.Set(x + i, y + w - 1, z + j, wood[0]); } }
        /// <summary>Goods that fill a store room.</summary>
        void Stock(Rect r, int y, int h, int k)
        {
            if (Sc > 1 || r.Lx < V(24, 12, 0, 0) || r.Lz < V(24, 12, 0, 0)) return; int u = V(14, 7, 0, 0), nx = r.Lx / u, nz = r.Lz / u; for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { bool edge = i == 0 || j == 0 || i == nx - 1 || j == nz - 1; if (!edge || Hash(i + k * 7, j, seed) < 0.3 || i == nx / 2 || j == nz / 2) continue; int x = r.X0 + i * u + u / 2 + (r.Lx - nx * u) / 2, z = r.Z0 + j * u + u / 2 + (r.Lz - nz * u) / 2; switch (Mod(k, 4)) { case 0: Sack(g, x, y, z, V(12, 6, 0, 0)); break; case 1: Amphora(g, x, y, z, V(18, 9, 0, 0), Hash(i, j, seed) < 0.7 ? clay : stone2); break; case 2: { int w = V(12, 6, 0, 0); Crate(g, x - w / 2, y, z - w / 2, w); if (Hash(i, j + 3, seed) < 0.4) Crate(g, x - w / 2 + 1, y + w, z - w / 2 + 1, w - 2); break; } default: Cask(g, x, y, z, V(16, 8, 0, 0)); break; } }
        }
        /// <summary>Empties the space in r from y up to the underside of the roof over the edges R.</summary>
        void Clear(Rect r, int y, Rect R, int yr, int mask, int slope = 0) { for (int x = r.X0; x < r.X1; x++) for (int z = r.Z0; z < r.Z1; z++) g.Box(x, y, z, x + 1, Over(R, yr, mask, x, z, slope) - Slab0, z + 1, 0); }
        /// <summary>The wall t thick round a court c that looks into it; second: which of its sides is seen.</summary>
        static (Rect, int) Into(Rect c, int s, int t) => (s == 0 ? new Rect(c.X0 - t, c.Z0 - t, c.X1 + t, c.Z0) : s == 1 ? new Rect(c.X0 - t, c.Z0 - t, c.X0, c.Z1 + t) : s == 2 ? new Rect(c.X0 - t, c.Z1, c.X1 + t, c.Z1 + t) : new Rect(c.X1, c.Z0 - t, c.X1 + t, c.Z1 + t), (s + 2) & 3);
        /// <summary>A door between two half columns under a little gable. Returns the height of its top.</summary>
        int Portal(Pen q, int cx, int y, int dw, int dh, int t, string text)
        {
            int pd = Max(V(8, 4, 2, 1), Even(dh / 7)), gap = V(4, 2, 1, 1), ph = dh + V(8, 4, 2, 1), gw = dw + 2 * pd + 2 * gap, eh = Max(V(10, 5, 2, 1), High(ph) * 8 / 10); q.Box(cx - gw / 2, y, 0, cx + gw / 2, y + ph + eh, 1, stone); Door(q, cx - dw / 2, dw, y, dh, t, l.Door, 1); foreach (int x in new[] { cx - gw / 2, cx + gw / 2 - pd }) { q.Box(x - V(1, 1, 0, 0), y, -pd / 2 - V(2, 1, 0, 0), x + pd + V(1, 1, 0, 0), y + V(3, 2, 1, 0), 1, stone2); Column(q, x, y, -pd / 2, ph, pd, l.Order, l.Shaft, 1); } int top = y + ph + eh; On(q, () =>
            {
                var er = new Rect(cx - gw / 2, -pd / 2, cx + gw / 2, 1); Entab(er, y + ph, eh, pd, l.Order, 1, 11, null, 0, 0); if (text != null && Sc < 3) { int bh = V(26, 13, 6, 0); Board(g.At(0, 0, -V(2, 1, 1, 0)), cx - gw / 2, gw, top, bh, text); top += bh; er = new Rect(er.X0, -V(3, 2, 1, 1), er.X1, 1); }
                int eo = Out(eh, l.Order), hc = V(4, 2, 1, 1); if (Sc < 3) { if (text != null) Eave(er, top, hc, 1, 11); Roof(new Rect(er.X0 - eo, er.Z0 - eo, er.X1 + eo, 1), top, 10, 2); Pediment(er, 0, top, eo, hc, pd, Max(1, l.Ped), l.Order, 2, ks0(l.Skin)); top += Rise(gw / 2 + eo, 2); }
            }); return top;
        }
        void Taberna()
        {
            int y = P, fl = Clamp(F, 1, 5), n = Max(1, N), nz = Max(1, (int)Round(D / Vd(56, 28, 14, 7))), k = l.Skin, h1 = H * 88 / 100; var r = Site; Base(r.Grow(V(3, 2, 1, 0)), y, 0); bool gallery = fl > 1 && Pick(31, 2) == 1; int top = Storeys(ref r, y, fl, H, h1, n, nz, k, ks0(k), 0, (s, f, i) => s == 0 ? f == 0 ? n > 1 && i == n - 1 ? 2 : 3 : gallery && f == 1 && i == n - 1 ? 2 : 1 : s == 2 ? f == 0 && i == 0 ? 2 : 1 : (i + f) % 2 == 1 ? 1 : 0); var q = r.On(g, 0);
            if (gallery) Balcony(q, 0, W, y + H, V(16, 8, 4, 2), false, h1); Sign(q, n > 1 ? W - V(6, 3, 1, 0) - (int)((W - 2.0 * V(6, 3, 1, 0)) / n) : V(3, 2, 1, 0), y + H * 46 / 100, Pick(33, 4)); int o = Max(V(7, 4, 2, 1), Eave(r, top, V(6, 3, 1, 1), T)), axis = count > 1 ? 1 : Pick(32, 2); int peak = Top(r, top, o, V(5, 3, 1, 1), axis, Max(1, l.Ped), ks0(k)); if (l.Roof < 3) Flue(r, true, y, top, V(14, 7, 3, 2)); Yard(0, -V(22, 11, 5, 3), W / 2);
        }
        void Bakery()
        {
            int y = P, k = l.Skin, n = Max(2, N), fl = Clamp(F, 1, 4), dz = Even(D * 44 / 100), t = T, hw = H * 74 / 100, mid = n / 2; Base(Site.Grow(V(3, 2, 1, 0)), y, 0); var shop = new Rect(-W / 2, 0, W / 2, dz);
            // behind the shop a yard with the mills, at its end the oven under a roof
            var yard = new Rect(-W / 2, dz - t, W / 2, D); int od = Min(V(66, 33, 17, 9), (D - dz) * 6 / 10), ow = Even(Min(W * 36 / 100, od - t - V(4, 2, 1, 1))), ox = W / 5; Walls(yard, y, y + hw, t, k, 1, 14); Door(yard.On(g, 2), W / 2 - ox - V(9, 5, 2, 1), V(18, 9, 4, 2), y, Min(hw - V(8, 4, 1, 1), V(40, 20, 10, 5)), t, l.Door); Coping(new Rect(-W / 2, dz, W / 2, D - od), y + hw, t, 10);
            int o = V(6, 3, 1, 1), e = V(3, 2, 1, 1), at = y + hw; var lr = new Rect(-W / 2, D - od, W / 2, D); int back = Lean(lr, at, 0, o, t, k, 1); Under(lr, 2, new Rect(lr.X0 - e, lr.Z0 - o, lr.X1 + e, lr.Z1), at, 1, t, k, 1); int pw = V(6, 3, 1, 1), np = Max(2, (int)Round(W / Vd(60, 30, 15, 8))); for (int i = 1; i < np; i++) g.Box(-W / 2 + W * i / np - pw / 2, y, D - od, -W / 2 + W * i / np - pw / 2 + pw, at, D - od + pw, wood[1]); g.Box(-W / 2 + t, at - V(6, 3, 1, 1), D - od, W / 2 - t, at, D - od + pw, wood[0]);
            Oven(g, -ox, y, D - t - ow, ow); Chimney(-ox, y + ow * 6 / 10, back + V(16, 8, 4, 2), D - t - ow / 2 + V(4, 2, 0, 0), Max(V(14, 7, 3, 2), ow / 4)); int zm = (dz + D - od) / 2, mills = W > V(150, 75, 38, 19) ? 3 : 2; for (int i = 0; i < mills; i++) Mill(g, -W / 2 + t + (W - 2 * t) * (2 * i + 1) / (2 * mills), y, zm, V(28, 14, 7, 3)); if (Sc < 2) { Table(g, ox + V(4, 2, 0, 0), y, D - od + V(24, 12, 0, 0), V(34, 17, 0, 0), V(14, 7, 0, 0)); for (int i = 0; i < 3; i++) Sack(g, W / 2 - t - V(8, 4, 0, 0), y, D - t - V(10, 5, 0, 0) - i * V(13, 7, 0, 0), V(13, 7, 0, 0)); if (Rooms) Shelf(yard.On(g, 2).At(0, 0, t), W / 2 - ox - V(50, 25, 0, 0), y, 0, V(34, 17, 0, 0), V(38, 19, 0, 0), 1); }
            int top = Storeys(ref shop, y, fl, H, H * 88 / 100, n, 2, k, ks0(k), 0, (s, f, i) => s == 0 ? f > 0 ? 1 : i == mid ? 2 : 3 : s == 2 ? f > 0 ? 1 : i == mid ? 8 : 0 : f > 0 || i == (s == 1 ? 1 : 0) ? 1 : 0, false); if (Sc < 2 && !Shell) foreach (int s in new[] { 1, 3 }) Shelf(shop.On(g, s).At(0, 0, t), s == 1 ? V(12, 6, 0, 0) : dz - V(46, 23, 0, 0), y, 0, V(34, 17, 0, 0), V(42, 21, 0, 0), 1); if (Rooms && Sc < 2 && dz > V(70, 35, 0, 0)) foreach (int s in new[] { -1, 1 }) { int w = Min(W / 4, V(40, 20, 0, 0)), d = V(16, 8, 0, 0), x0 = s * W * 27 / 100 - w / 2, z0 = dz / 2 - d / 2 + V(2, 1, 0, 0), ty = y + V(14, 7, 0, 0); Table(g, x0, y, z0, w, d); for (int i = 0; i < 4; i++) foreach (int line2 in new[] { 0, 1 }) if (i == 0 || i == 3 || Sc == 0) Ball(g, x0 + w * (2 * i + 1) / 8.0, ty + Vd(1.6, 0.9, 0, 0), z0 + d * (2 * line2 + 1) / 4.0, Vd(3.4, 1.9, 0, 0), Vd(2.6, 1.4, 0, 0), Vd(3.4, 1.9, 0, 0), g.C(0xb98242)); } int oo = Max(V(7, 4, 2, 1), Eave(shop, top, V(6, 3, 1, 1), t)); Top(shop, top, oo, V(5, 3, 1, 1), 1, 1, ks0(k)); Sign(shop.On(g, 0), W / 2 - V(20, 10, 5, 2), y + H * 60 / 100, 1); Yard(0, -V(22, 11, 5, 3), W / 2);
        }
        void Press(int x, int y, int z, int len, int h)
        {
            // a long beam between two posts presses the basket, a screw with a stone pulls its other end down
            if (Sc > 1) return; int p = V(8, 4, 0, 0); foreach (int s in new[] { -1, 1 }) g.Box(x, y, z + s * p - p / 2, x + p, y + h, z + s * p + p / 2, wood[1]); g.Box(x - V(2, 1, 0, 0), y + h - p, z - 2 * p, x + p + V(2, 1, 0, 0), y + h, z + 2 * p, wood[0]); double y0 = y + h * 0.6, y1 = y + h * 0.5; Rod(g, x + p / 2, y0, z, x + len, y1, z, p * 0.55, p * 0.45, wood[0]);
            int bx = x + len * 3 / 10, r = V(13, 7, 0, 0), bh = (int)(h * 0.34); Round0(bx, z, r + V(4, 2, 0, 0), y, y + V(6, 3, 0, 0), (a0, b0) => stone2, stone); for (int i = 0; i < 4; i++) { Round0(bx, z, r - V(1, 0, 0, 0), y + V(6, 3, 0, 0) + bh * i / 4, y + V(6, 3, 0, 0) + bh * (i + 1) / 4, (a0, b0) => g.C(0xb79a5e), g.C(0xc9ad70)); } Round0(bx, z, r, y + V(6, 3, 0, 0) + bh, (int)(y0 - p * 0.55), (a0, b0) => wood[0], wood[1]); int sx = x + len - p; Round0(sx, z, V(10, 5, 0, 0), y, y + V(12, 6, 0, 0), (a0, b0) => stone2, stone3); for (int j = V(12, 6, 0, 0); j < h * 8 / 10; j++) { int w = V(3, 2, 0, 0) - (Sc == 0 && j % 4 < 2 ? 1 : 0); g.Box(sx - w, y + j, z - w, sx + w, y + j + 1, z + w, wood[1]); } int vx = bx, vz = z - r - V(16, 8, 0, 0); g.Box(vx - V(2, 1, 0, 0), y + V(5, 3, 0, 0), vz, vx + V(2, 1, 0, 0), y + V(6, 3, 0, 0) + 1, z - r, stone2); Jar(g, vx, y, vz - V(4, 2, 0, 0), V(6, 6, 0, 0));
        }
        void Winery()
        {
            int y = P, k = l.Skin, k1 = ks0(k), sw = Even(Max(V(60, 30, 15, 8), W * 21 / 100)), dz = Even(D * 42 / 100), t = T, fl = Clamp(F, 1, 3), zh = D - dz, cw = W - 2 * sw, m = Max(3, (int)Round(W / Vd(60, 30, 15, 8))) | 1, nz = Max(2, (int)Round(zh / Vd(56, 28, 14, 7))), hh = H + V(12, 6, 3, 1), up = V(30, 15, 8, 4); Base(Site.Grow(V(4, 2, 1, 0)), y, 0); var hall = new Rect(-W / 2, zh, W / 2, D);
            foreach (int s in new[] { -1, 1 }) { int inn = s < 0 ? 3 : 1; var w = s < 0 ? new Rect(-W / 2, 0, -W / 2 + sw, zh + up) : new Rect(W / 2 - sw, 0, W / 2, zh + up); Tower(w, y, fl, H, 1, nz, k, k1, (d, f, i) => d == 2 ? 0 : d == inn ? f == 0 && i == (s < 0 ? 0 : nz - 1) ? 2 : i == (s < 0 ? nz - 1 : 0) ? 0 : 1 : 1, a["roof"] > 0 ? 0 : 1, 0, false); if (Rooms) Stock(new Rect(w.X0 + t, t + V(24, 12, 0, 0), w.X1 - t, zh - V(4, 2, 0, 0)), y, H, s < 0 ? 1 : 2); }
            // the press house across the end of the court
            Tower(hall, y, fl, hh, m, 2, k, k1, (d, f, i) => d == 0 ? f > 0 ? 1 : i == m / 2 ? 9 : 0 : d == 2 ? f == 0 && i == m / 2 ? 2 : 1 : 1, a["roof"] > 0 ? 0 : 1, 1, false, 1, true); { var q = hall.On(g, 0); int bw = W / m; if (cw > 2 * bw) foreach (int s in new[] { -1, 1 }) Window(q, W / 2 + s * bw - V(9, 5, 2, 1), V(18, 9, 4, 2), y + hh * 34 / 100, Min(hh * 4 / 10, V(30, 15, 8, 4)), t, l.Win); }
            if (Rooms) { Press(-W / 2 + t + V(20, 10, 0, 0), y, zh + dz / 2, Min(W / 2 - V(40, 20, 0, 0), V(150, 75, 0, 0)), Min(hh - V(6, 3, 0, 0), V(66, 33, 0, 0))); for (int i = 0; i < 4; i++) for (int j = 0; j < 2; j++) if (Sc < 2) Cask(g, W / 2 - t - V(14, 7, 0, 0) - i * V(16, 8, 0, 0), y, D - t - V(12, 6, 0, 0) - j * V(16, 8, 0, 0), V(20, 10, 0, 0)); Pool(new Rect(W / 2 - t - V(70, 35, 0, 0), zh + t + V(8, 4, 0, 0), W / 2 - t - V(14, 7, 0, 0), zh + t + V(44, 22, 0, 0)), y, V(8, 4, 0, 0)); }
            // the court: jars sunk in the ground, a walk before the press house, the gate
            int wd = V(28, 14, 7, 4), n = Max(2, N); if (cw > V(90, 45, 22, 11)) Walk(new Rect(-cw / 2, zh - wd, cw / 2, zh), 0, y, H * 72 / 100, n + (n & 1), 0, 1); var gate = new Rect(-cw / 2, V(8, 4, 2, 1), cw / 2, V(8, 4, 2, 1) + t); int gw = Even(Min(cw * 36 / 100, V(40, 20, 10, 5))), gh = V(50, 25, 12, 6), hg = Min(H, V(46, 23, 11, 6)), st = V(8, 4, 2, 1), c = cw / 2; var gq = gate.On(g, 0); Walls(gate, y, y + hg, t, k1, 0, 1); int half = gw / 2 + V(26, 13, 6, 3); for (int i = 0; i < 3; i++) { int h0 = half - i * V(9, 5, 2, 1); Wall(gq, c - h0, c + h0, y + hg + i * st, y + hg + (i + 1) * st, t, k1, 0); gq.Box(c - h0 - V(1, 1, 0, 0), y + hg + (i + 1) * st - V(2, 1, 1, 1), -V(2, 1, 1, 0), c + h0 + V(1, 1, 0, 0), y + hg + (i + 1) * st, t + V(2, 1, 1, 0), stone2); } Door(gq, c - gw / 2, gw, y, gh, t, l.Door, 1); foreach (int s in new[] { 0, 1 }) { int x0 = s == 0 ? 0 : c + half + V(1, 1, 0, 0), x1 = s == 0 ? c - half - V(1, 1, 0, 0) : cw; if (x1 - x0 > 2) Coping(new Rect(-c + x0, gate.Z0, -c + x1, gate.Z1), y + hg, t, 1); } gq.Box(0, y, -V(2, 1, 1, 0), c - gw / 2 - V(5, 2, 1, 0), y + V(14, 7, 3, 1), 1, brick); gq.Box(c + gw / 2 + V(5, 2, 1, 0), y, -V(2, 1, 1, 0), cw, y + V(14, 7, 3, 1), 1, brick);
            int gx = V(25, 13, 7, 4), rr = V(10, 5, 3, 1), path = V(22, 11, 5, 3), z0 = gate.Z1 + V(18, 9, 4, 2), z1 = zh - wd - V(10, 5, 2, 1); for (int z = z0 + rr; z + rr <= z1; z += gx) for (int x = path + rr; x + rr <= cw / 2 - V(10, 5, 2, 1); x += gx) foreach (int s in new[] { -1, 1 }) Dolium(s * x, y, z, rr); Yard(0, -V(18, 9, 4, 2), W / 2);
        }
        void Horreum()
        {
            int y = P, fl = Clamp(F, 1, 4), k = l.Skin, t = T, n = Max(3, N) | 1, h1 = H * 9 / 10, wt = V(6, 3, 1, 1), cell = Min(V(52, 26, 13, 6), Min(W, D) * 18 / 100), gal = V(34, 17, 9, 5), pt = V(8, 4, 2, 1), pass = V(40, 20, 10, 4); int nz = Max(2, (int)Round(D / (W / (double)n))); var r = Site; var inn = r.Grow(-t - cell); var c = inn.Grow(-wt - gal); bool court = c.Lx > V(40, 20, 10, 5) && c.Lz > V(40, 20, 10, 5); int nc = Max(2, (int)Round(c.Lx / Vd(44, 22, 11, 6))) | 1, mc = Max(2, (int)Round(c.Lz / Vd(44, 22, 11, 6))), top = y; Base(r.Grow(V(3, 2, 1, 0)), y, 0);
            for (int f = 0; f < fl; f++)
            {
                int yf = top, h = f == 0 ? H : h1; top += h; Walls(r, yf, top, t, k, Shell ? 0 : 1); for (int s = 0; s < 4; s++) { int ss = s, ff = f; Bays(r, s, yf, h, t, (s & 1) == 0 ? n : nz, i => ss == 0 && i == n / 2 ? ff == 0 || Sc < 2 && ff == 1 ? 0 : 1 : ss == 0 && ff == 0 ? 3 : 1); if (f < fl - 1) { } } if (f < fl - 1) Eave(r, top, V(5, 3, 1, 1), t); if (Shell) continue; if (f > 0) Pave(r.Grow(-t), yf, Fs, 3, (x, z) => !court || !c.Grow(pt).Has(x, z)); int hi = f < fl - 1 ? h - Fs : h;
                for (int s = 0; s < 4; s++)
                {
                    int ss = s, ff = f, b = (s & 1) == 0 ? n : nz; var (wr, side) = Into(inn, s, wt); Wall(wr.On(g, side), 0, wr.Long(side), yf, yf + hi, wt, 7, 1); Bays(wr, side, yf, h, wt, Max(1, b - 2), i => ss == 0 && ff == 0 && i == (b - 2) / 2 ? 0 : 2); if (court) { var (cr, cs) = Into(c, s, pt); Wall(cr.On(g, cs), 0, cr.Long(cs), yf, top, pt, k, 0); Bays(cr, cs, yf, h, pt, (s & 1) == 0 ? nc : mc, i => 8, pt); var q = cr.On(g, cs); if (f > 0) { int rh = V(14, 7, 3, 2), u = V(2, 1, 1, 1); q.Box(1, yf + rh - u, pt / 2, cr.Long(cs) - 1, yf + rh, pt / 2 + u, wood[0]); if (Sc < 3) for (int x = pt; x < cr.Long(cs) - pt; x += V(6, 3, 2, 2)) q.Box(x, yf, pt / 2, x + u, yf + rh, pt / 2 + u, wood[1]); } }
                    if (Sc < 2) { var q = r.On(g, s); int len = r.Long(s); for (int i = 1; i < b; i++) { int x = i * len / b, w2 = V(2, 1, 0, 0); if (s == 0 && f == 0 && (i == n / 2 || i == n / 2 + 1)) continue; q.Box(x - w2, yf, t, x + w2, yf + hi, t + cell, inner); if (i == 1 || i == b - 1) q.Box(x - w2, yf, t + cell / 2 - V(9, 5, 0, 0), x + w2, yf + V(40, 20, 0, 0), t + cell / 2 + V(9, 5, 0, 0), 0); } if (Rooms) for (int i = 0; i < b; i++) if (s != 0 || f > 0 || i != n / 2) { var w = r.Grow(-t); On(q, () => Stock(new Rect(i * len / b + V(3, 2, 0, 0) + (i == 0 ? t : 0), t, (i + 1) * len / b - V(3, 2, 0, 0) - (i == b - 1 ? t : 0), t + cell), yf, h, i + ss * 3 + ff)); } }
                }
                if (f < fl - 1 && court) { Stairs(new Rect(inn.X0, c.Z1 + pt, inn.X1, inn.Z1), 2, yf, top); }
            }
            // the entrance and the passage to the court
            if (!Shell) { g.Box(-pass / 2, y, t, pass / 2, y + H - Fs, c.Z0 - gal + 1, 0); foreach (int s in new[] { -pass / 2 - V(4, 2, 1, 1), pass / 2 }) g.Box(s, y, t, s + V(4, 2, 1, 1), y + H - Fs, inn.Z0, inner); }
            int o = Max(V(8, 4, 2, 1), Eave(r, top, V(7, 4, 2, 1), t)); if (l.Roof == 3 || !court) Top(r, top, o, V(5, 3, 1, 1), 0, 1, ks0(k), court ? 3 : 0); else { int ci = V(5, 3, 1, 1), oi = V(5, 3, 1, 1); RingIn(c, top - ci, Cornice(ci, l.Order), pt, 15); RoofRing(r.Grow(o), top, c.Grow(-oi)); Seal(r, t, top, 15, k); for (int s = 0; s < 4; s++) Antefixes(r.Grow(o), s, top); } if (court && l.Roof == 3) g.Box(c.X0, top - 1, c.Z0, c.X1, top + V(30, 15, 7, 3), c.Z1, 0);
            int dh = Min(H * 8 / 10, V(54, 27, 14, 7)), dw = Even(Min(dh * 6 / 10, V(32, 16, 8, 4))); Portal(r.On(g, 0), W / 2, y, dw, dh, t, l.Frieze == 2 ? Words : null); if (court && Sc < 3) { Pedestal(g, 0, y, c.Mz, V(14, 7, 4, 2), V(14, 7, 3, 1)); Statue(g, 0, y + V(14, 7, 3, 1), c.Mz, V(34, 17, 9, 4), 3); } Yard(0, -V(22, 11, 5, 3), W / 2);
        }

        // ---- walls, gates and camps ----
        /// <summary>A tower with a half-round front over the plan r. bays: windows of the round part. what(side, storey, bay): see Bays, for the round front (side 0) 1 a window, 5 a slit. Returns the height of its walls.</summary>
        int Bastion(Rect r, int y, int fl, int h0, int h1, int k, int bays, int nz, bool cols, Func<int, int, int, int> what)
        {
            double R = r.Lx / 2.0; int cx = r.Mx, cz = r.Z0 + r.Lx / 2, t = T, he = V(9, 5, 2, 1); var b = new Rect(r.X0, cz, r.X1, r.Z1); bool In(int x, int z) => z >= cz ? x >= r.X0 + t - 1 && x < r.X1 - t + 1 && z < r.Z1 - t + 1 : Sq(x + 0.5 - cx) + Sq(z + 0.5 - cz) < Sq(R - t + 1);
            for (int f = 0; f < fl; f++)
            {
                int h = f == 0 ? h0 : h1, top = y + h, d = Thick(h - he, l.Order), ff = f; Walls(b, y, top, t, k, Shell ? 0 : 1, 14); var c = Cornice(he, l.Order); Half((x, z) => z < cz, () => { Drum(cx, cz, R, y, top, t, k, Shell ? 0 : 1); Ringed(cx, cz, R, top - he, c, t); }); Ring(b, top - he, c, t, 14); if (cols && Sc < 3) { var low = b.Grow(0, d / 2, d / 2, d / 2); for (int s = 1; s < 4; s++) Line(low, s, y, h - he, s == 2 ? 3 : nz + 1); }
                for (int i = 0; i < bays; i++) { int w = what(0, f, i); double an = 0.25 + 0.5 * (i + 0.5) / bays; if (w == 5) Slot(cx, cz, R, t, an, V(4, 2, 1, 1), y + h * 36 / 100, Max(1, h * 34 / 100), true); else if (w > 0 && l.Win > 1) Slot(cx, cz, R, t, an, V(18, 9, 4, 2), y + h * 28 / 100, Max(2, Min(h * 48 / 100, V(38, 19, 10, 5))), l.Win == 5 || a["glass"] == 3); } for (int s = 1; s < 4; s++) { int ss = s; Bays(b, s, y, h, t, s == 2 ? 2 : nz, i => what(ss, ff, i), cols ? d / 2 : 0); }
                if (cols) for (int i = 0; i <= bays; i++) { double an = (0.25 + 0.5 * i / bays) * 2 * PI, Rc = R + d * 0.06; Half((x, z) => true, () => Column(g, (int)Round(cx - Rc * Sin(an) - d / 2.0), y, (int)Round(cz + Rc * Cos(an) - d / 2.0), h - he, d, l.Order, l.Shaft)); }
                if (!Shell) { if (f == 0) Pave(r, Max(1, y), 1, 0, In); Pave(r, top, Fs, f < fl - 1 ? 3 : 0, In); if (f < fl - 1) Stairs(new Rect(r.X0 + t, cz, r.X1 - t, r.Z1 - t), 2, y, top); } y = top;
            }
            return y;
        }
        /// <summary>The top of such a tower: a parapet with merlons, or a roof that is round in front.</summary>
        int Crest(Rect r, int y, int over)
        {
            double R = r.Lx / 2.0; int cx = r.Mx, cz = r.Z0 + r.Lx / 2, ph = V(16, 8, 4, 2), mh = V(12, 6, 3, 2), t = V(6, 3, 1, 1); var b = new Rect(r.X0, cz, r.X1, r.Z1); if (l.Roof < 3) { Half((x, z) => z < cz, () => Cone(cx, cz, y, R + over, Num[l.Slope] / (double)Den[l.Slope])); var e = b.Grow(0, over, over, over); for (int s = 1; s < 4; s++) Antefixes(e, s, y); return Roof(e, y, 14); }
            int n = Max(2, (int)Round(PI * R / V(32, 16, 8, 4))); Half((x, z) => z < cz, () => { Round0(cx, cz, R, y - 1, y + 1, (x, z) => stone, stone); Drum(cx, cz, R, y, y + ph, t, l.Skin == 3 ? 3 : StoneSkin, 0); Ringed(cx, cz, R, y + ph - V(2, 1, 1, 1), new List<Row> { new Row(1, stone2) }, t); Drum(cx, cz, R, y + ph, y + ph + mh, t, 1, 0, (an, j) => Abs((an - 0.25) * 2 * n - Round((an - 0.25) * 2 * n)) < 0.27); Drum(cx, cz, R + V(1, 1, 0, 0), y + ph + mh, y + ph + mh + V(3, 2, 1, 1), t + V(2, 1, 0, 0), 1, 0, (an, j) => Abs((an - 0.25) * 2 * n - Round((an - 0.25) * 2 * n)) < 0.27 + 0.2 / V(16, 8, 4, 4)); }); Pave(b, y + 1, V(3, 2, 1, 1), 0); Walls(b, y, y + ph, t, l.Skin == 3 ? 3 : StoneSkin, 3, 14); Merlons(b, y + ph, mh, t, StoneSkin, 14); return y + ph + mh;
        }
        void FortGate()
        {
            int y = P, k = l.Skin, k1 = ks0(k), fl = Clamp(F, 2, 6), t = T, n = Clamp(N, 1, 4), tw = Even(Max(V(56, 28, 14, 8), W * 29 / 100)), cw = W - 2 * tw, set = V(14, 7, 4, 2), h1 = H * 86 / 100, ph = V(14, 7, 3, 2), y2 = y + H + h1, m = Max(2, n * 2); Base(Site.Grow(V(3, 2, 1, 0)), y, 0); var c = new Rect(-cw / 2 - t, set, cw / 2 + t, D - V(6, 3, 1, 1)); int pw = Even((int)(cw / (double)n * 0.66)), ring = V(8, 4, 2, 1), ys = y + Max(V(12, 6, 3, 2), Min(H - pw / 2 - ring - V(6, 3, 1, 1), V(44, 22, 11, 5)));
            // the ways through, above them a room with arched windows
            Walls(c, y, y2, t, k, Shell ? 0 : 1, 5); foreach (int s in new[] { 0, 2 }) { var q = c.On(g, s); Eave(c, y + H, V(5, 3, 1, 1), t, 1 << s); Bays(c, s, y + H, h1, t, m, i => 1, t + V(4, 2, 1, 0)); for (int i = 0; i < n; i++) { int x = t + Mid(cw, n, i); Arch(q, x - pw / 2, pw, y, ys, 0, t, ring, V(1, 1, 1, 0), k == 3 ? 3 : 1); if (s == 0 && l.Door < 4 && !Shell) { int at = t - V(1, 1, 0, 0), lt = V(3, 2, 1, 1), hd = ys + pw / 2 - y - V(8, 4, 2, 1); q.Box(x - pw / 2, y + hd, t, x + pw / 2, y + hd + V(5, 3, 1, 1), t + V(6, 3, 1, 1), wood[1]); Leaf(q, x - pw / 2, y, pw / 2, hd, at, lt, l.Door == 3 ? 2 : l.Door, 1); Leaf(q, x + pw / 2, y, pw / 2, hd, at, lt, l.Door == 3 ? 2 : l.Door, 2); } } }
            if (!Shell) { for (int i = 1; i < n; i++) { int x = c.X0 + t + cw * i / n, sp = (int)(cw / (double)n) - pw; g.Box(x - sp / 2, y, c.Z0 + t, x + sp / 2, y + H - Fs, c.Z1 - t, k1 == 7 ? wall : stone); } Pave(c.Grow(-t, 0, -t, 0), y + H, Fs, 3); } if (Sc < 3) { int bw = Min(cw * 6 / 10, V(96, 48, 24, 0)); if (h1 * 32 / 100 > V(14, 7, 5, 0)) Board(c.On(g, 0), c.Lx / 2 - bw / 2, bw, y + H + V(1, 1, 0, 0), h1 * 32 / 100 - V(3, 2, 1, 0), Words); }
            if (l.Roof == 3) Flat(c, y2, 0, ph, k == 3 ? 3 : 0, true); else { int o = Max(V(7, 4, 2, 1), Eave(c, y2, V(6, 3, 1, 1), t, 5)); Top(c, y2, o, V(5, 3, 1, 1), 1, 1, k1, 1); }
            foreach (int s in new[] { -1, 1 })
            {
                var r = s < 0 ? new Rect(-W / 2, 0, -W / 2 + tw, D) : new Rect(W / 2 - tw, 0, W / 2, D); int inn = s < 0 ? 3 : 1, far = s < 0 ? 1 : 0; g.Box(r.X0, y, r.Z0, r.X1, y + H + (fl - 1) * h1, r.Z1, 0); int top = Storeys(ref r, y, fl, H, h1, 2, 2, k, k1, 0, (d, f, i) => d == inn ? f < 2 ? i == far ? 2 : 0 : f == 2 ? i == far ? 2 : 1 : 1 : f == 0 ? d == 2 ? 0 : 5 : 1, false); if (Rooms && Sc < 2) for (int f = 0; f < fl; f++) Arms(r.Grow(-t), y + (f == 0 ? 0 : H + (f - 1) * h1), f);
                if (l.Roof == 3) { Eave(r, top, V(6, 3, 1, 1), t); Flat(r, top, 0, ph, k == 3 ? 3 : 0, true); } else { int o = Max(V(8, 4, 2, 1), Eave(r, top, V(7, 4, 2, 1), t)); Top(r, top, o, V(5, 3, 1, 1), 0, 1, k1, 2); }
            }
            Yard(0, -V(16, 8, 4, 2), W * 45 / 100);
        }
        /// <summary>Shields, spears and a bed for the guards.</summary>
        void Arms(Rect r, int y, int k)
        {
            if (Sc > 1 || r.Lx < V(44, 22, 0, 0) || r.Lz < V(44, 22, 0, 0)) return; var q = r.On(g, 0); int w = V(34, 17, 0, 0), x0 = V(4, 2, 0, 0); q.Box(x0, y, 0, x0 + w, y + V(2, 1, 0, 0), V(8, 4, 0, 0), wood[1]); foreach (int j in new[] { V(16, 8, 0, 0), V(28, 14, 0, 0) }) q.Box(x0, y + j, V(2, 1, 0, 0), x0 + w, y + j + V(2, 1, 0, 0), V(4, 2, 0, 0), wood[0]); for (int i = 0; i < 4; i++) { int x = x0 + V(3, 2, 0, 0) + i * V(9, 4, 0, 0); q.Box(x, y + V(2, 1, 0, 0), V(4, 2, 0, 0), x + V(1, 1, 0, 0), y + V(38, 19, 0, 0), V(5, 3, 0, 0), wood[0]); q.Box(x, y + V(38, 19, 0, 0), V(4, 2, 0, 0), x + V(1, 1, 0, 0), y + V(44, 22, 0, 0), V(5, 3, 0, 0), iron); }
            var p = r.On(g, 1); int len = r.Long(1); for (int i = 0; i < 2; i++) Scutum(p, V(12, 6, 0, 0) + i * V(17, 9, 0, 0), y + V(14, 7, 0, 0), 0); Couch(r.On(g, 3), len - V(36, 18, 0, 0), y, V(2, 1, 0, 0)); if (k == 0) Table(g, r.Mx - V(8, 4, 0, 0), y, r.Mz - V(6, 3, 0, 0), V(16, 8, 0, 0), V(12, 6, 0, 0));
        }
        /// <summary>A legionary's shield on a wall.</summary>
        void Scutum(Pen q, int x, int y, int z) { int w = V(12, 6, 3, 0), h = V(20, 10, 5, 0), t = V(2, 1, 1, 0); if (Sc > 2) return; q.Box(x - w / 2, y, z, x - w / 2 + w, y + h, z + t, red); if (Sc > 1) { q.Set(x, y + h / 2, z + t, gold); return; } q.Box(x - w / 2, y, z, x - w / 2 + w, y + 1, z + t, gold); q.Box(x - w / 2, y + h - 1, z, x - w / 2 + w, y + h, z + t, gold); q.Box(x - V(1, 1, 0, 0), y + V(3, 2, 0, 0), z + t - 1, x + V(1, 0, 0, 0), y + h - V(3, 2, 0, 0), z + t, gold); q.Box(x - V(4, 2, 0, 0), y + h / 2 - 1, z + t - 1, x + V(4, 2, 0, 0), y + h / 2 + V(1, 0, 0, 0), z + t, gold); q.Box(x - V(2, 1, 0, 0), y + h / 2 - V(2, 1, 0, 0), z + t, x + V(2, 1, 0, 0), y + h / 2 + V(2, 1, 0, 0), z + t + V(2, 1, 0, 0), bronze2); }
        void CityGate()
        {
            // two round-fronted towers with rows of half columns, between them two gateways and galleries
            int y = P, k = l.Skin, fl = Clamp(F, 1, 5), n = Clamp(N, 1, 3), t = T, tw = Even(W * 30 / 100), cw = W - 2 * tw, set = tw * 36 / 100, h1 = H * 84 / 100, he = V(9, 5, 2, 1), nz = Max(2, (int)Round((D - tw / 2) / Vd(48, 24, 12, 6))); Base(Site.Grow(V(4, 2, 1, 0)), y, 0); var c = new Rect(-cw / 2 - t, set, cw / 2 + t, D - V(14, 7, 3, 1)); int bay = (int)(cw / (double)n), pw = Even(Min(bay * 62 / 100, V(64, 32, 16, 8))), ring = V(8, 4, 2, 1), ys = y + Max(V(12, 6, 3, 2), Min(H - he - pw / 2 - ring - V(3, 2, 0, 0), V(52, 26, 13, 6))), m = Max(2, (int)Round(cw / Vd(44, 22, 11, 6))); if (m % n != 0) m += n - m % n; int yf = y;
            for (int f = 0; f < fl; f++)
            {
                int h = f == 0 ? H : h1, d = Thick(h - he, l.Order), top = yf + h; Walls(c, yf, top, t, k, Shell ? 0 : 1, 5); Ring(c, top - he, Cornice(he, l.Order), t, 5); foreach (int s in new[] { 0, 2 }) { var q = c.On(g, s); if (f > 0) Bays(c, s, yf, h, t, m, i => 1, t); else for (int i = 0; i < n; i++) { int x = t + Mid(cw, n, i); Arch(q, x - pw / 2, pw, y, ys, 0, t, ring, V(1, 1, 0, 0), 1); if (l.Door < 4 && s == 0) { Leaf(q, x - pw / 2, y, pw / 2, ys - y, t - 1, V(3, 2, 1, 1), l.Door == 3 ? 2 : l.Door, 1); Leaf(q, x + pw / 2, y, pw / 2, ys - y, t - 1, V(3, 2, 1, 1), l.Door == 3 ? 2 : l.Door, 2); } } int nn = f == 0 ? n : m; double step = cw / (double)nn; for (int i = 0; i <= nn; i++) Column(q, (int)Round(t + i * step - d / 2.0), yf, -d / 2, h - he, d, l.Order, l.Shaft, 1); }
                if (!Shell) { if (f > 0) Pave(c.Grow(-t, 0, -t, 0), yf, Fs, 3); else for (int i = 1; i < n; i++) { int x = c.X0 + t + cw * i / n, sp = bay - pw; g.Box(x - sp / 2, y, c.Z0 + t, x + sp / 2, top - Fs, c.Z1 - t, stone); } } yf = top;
            }
            int cr = V(16, 8, 4, 2); if (l.Roof == 3) { Pave(c, yf + 1, V(5, 3, 2, 1), 0); Walls(c, yf, yf + cr, V(6, 3, 1, 1), StoneSkin, 3, 5); Merlons(c, yf + cr, V(12, 6, 3, 2), V(6, 3, 1, 1), StoneSkin, 5); } else Top(c, yf, V(7, 4, 2, 1), V(5, 3, 1, 1), 1, 1, ks0(k), 1);
            foreach (int s in new[] { -1, 1 }) { var r = s < 0 ? new Rect(-W / 2, 0, -W / 2 + tw, D) : new Rect(W / 2 - tw, 0, W / 2, D); int inn = s < 0 ? 3 : 1; g.Box(r.X0 + t, y, r.Z0 + tw / 2, r.X1 - t, yf + h1, r.Z1 - t, 0); int top = Bastion(r, y, fl + 1, H, h1, k, 5, nz, Dm > 1, (d, f, i) => d == inn ? f < fl ? i == (s < 0 ? nz - 1 : 0) && f <= fl ? 2 : 0 : f == fl && i == (s < 0 ? nz - 1 : 0) ? 2 : 1 : f == 0 ? d == 0 ? 6 * 0 + 5 : 0 : 1); Crest(r, top, V(8, 4, 2, 1)); }
            Yard(0, -V(16, 8, 4, 2), W * 4 / 10);
        }
        void CityWall()
        {
            int k = l.Skin, n = Clamp(N, 1, 6), t = T, ph = V(18, 9, 4, 3), mh = V(16, 8, 4, 2), pl = V(14, 7, 3, 2), po = V(6, 3, 1, 1), hu = V(60, 30, 15, 8), up = Clamp(F, 1, 4), nl = Max(1, (int)Round(H / Vd(58, 29, 14, 7))); var w = new Rect(-W / 2, 0, W / 2, D); bool round = seed % 2 == 0; double sp = W / (double)n; int tw = Even(Min(V(108, 54, 27, 14), (int)(sp * 0.62))), fr = V(46, 23, 11, 5), bk = V(12, 6, 3, 1);
            // a hollow wall with a plinth, blind arches on the town side and a walk on top
            Walls(w, 0, H, t, k, 0); g.Box(w.X0 + t, 0, w.Z0 + t, w.X1 - t, 1, w.Z1 - t, stone3); foreach (int s in new[] { 0, 2 }) { var q = w.On(g, s); q.Box(0, 0, -po, W, pl, 1, stone); q.Box(0, pl, -po / 2, W, pl + V(4, 2, 1, 1), 1, stone2); if (Sc < 2) for (int x = 0; x < W; x += V(22, 11, 0, 0)) q.Box(x, 0, -po, x + 1, pl, -po + 1, stone3); } int o = Eave(w, H, V(7, 4, 2, 1), t, 5); { var q = w.On(g, 2); int na = Max(1, (int)Round(W / Vd(48, 24, 12, 6))), aw = Even((int)(W / (double)na * 0.66)), a1 = Max(1, t * 6 / 10), yt = H - V(22, 11, 5, 3) - aw / 2, y0 = pl + V(6, 3, 1, 1); if (yt > y0) for (int i = 0; i < na; i++) { int x = Mid(W, na, i) - aw / 2; Arch(q, x, aw, y0, yt, 0, a1, V(5, 3, 1, 1), V(1, 1, 0, 0), k == 3 || k == 4 ? 3 : 1, false, false); if (a1 < t) Behind(q, x, aw, y0, yt, a1, k == 4 ? 3 : k); } }
            Pave(w.Grow(o - 1, 0, o - 1, 0), H + 1, V(6, 3, 2, 1), 0); int pt = V(8, 4, 2, 1); Wall(w.On(g, 0), 0, W, H + 1, H + ph, pt, k, 3); w.On(g, 0).Box(0, H + ph - V(2, 1, 1, 1), -V(1, 1, 0, 0), W, H + ph, pt + V(1, 1, 0, 0), stone2); Merlons(w, H + ph, mh, pt, k, 1); { var q = w.On(g, 2); int rh = V(10, 5, 2, 1); Wall(q, 0, W, H + 1, H + rh, V(4, 2, 1, 1), k, 3); q.Box(0, H + rh, -V(1, 1, 0, 0), W, H + rh + V(2, 1, 1, 0), V(5, 3, 1, 1), stone2); }
            for (int i = 0; i < n; i++)
            {
                int cx = -W / 2 + Mid(W, n, i); var r = new Rect(cx - tw / 2, -fr, cx + tw / 2, D + bk); int hl = H / nl; g.Box(r.X0, 0, r.Z0, r.X1, H + hu * up, r.Z1, 0); g.Box(r.X0, 0, w.Z0 - po, r.X1, 1, w.Z1 + po, stone3); int fl = nl + up; Func<int, int, int, int> what = (s, f, j) => f == nl && (s == 1 || s == 3) ? j == (s == 1 ? 0 : 1) ? 2 : 0 : f < nl ? s == 2 ? f == 0 && j == 0 ? 2 : 0 : s == 0 && f > 0 ? 5 : 0 : l.Win == 5 ? 5 : 1; int[] hs = new int[2]; int top;
                if (round) { if (tw / 2 > r.Lz - V(40, 20, 10, 4)) r = new Rect(r.X0, D + bk - tw / 2 - V(40, 20, 10, 4), r.X1, r.Z1); top = 0; for (int f = 0; f < 2; f++) { int g0 = f == 0 ? 0 : nl; top = Bastion(r, top, f == 0 ? nl : up, f == 0 ? hl : hu, f == 0 ? hl : hu, k, f == 0 ? 3 : 5, 2, false, (s, u, j) => s == 0 ? u + g0 < nl ? u > 0 ? 5 : 0 : l.Win == 5 ? 5 : 1 : what(s, u + g0, s == 2 ? j : j)); if (f == 0) { if (top < H) { Walls(new Rect(r.X0, r.Z0 + tw / 2, r.X1, r.Z1), top, H, t, k, 1, 14); Half((x, z) => z < r.Z0 + tw / 2, () => Drum(cx, r.Z0 + tw / 2, tw / 2.0, top, H, t, k, 1)); top = H; } if (!Shell) Stairs(new Rect(r.X0 + t, r.Z0 + tw / 2, r.X1 - t, r.Z1 - t), 2, H - hl, H); } } Crest(r, top, V(8, 4, 2, 1)); }
                else { var a0 = r; top = Storeys(ref a0, 0, nl, hl, hl, 2, 2, k, k, 0, (s, f, j) => what(s, f, j), false); if (top < H) { Walls(r, top, H, t, k, 1); top = H; } if (!Shell) { Pave(r.Grow(-t), H, Fs, 3); Stairs(r.Grow(-t), 2, H - hl, H); } Eave(r, H, V(5, 3, 1, 1), t); top = Storeys(ref a0, H, up, hu, hu, 2, 2, k, k, 0, (s, f, j) => what(s, f + nl, j), false); if (l.Roof == 3) { Eave(r, top, V(6, 3, 1, 1), t); Flat(r, top, 0, V(14, 7, 3, 2), k == 3 ? 3 : 0, true); } else { int oo = Max(V(8, 4, 2, 1), Eave(r, top, V(7, 4, 2, 1), t)); Top(r, top, oo, V(5, 3, 1, 1), 0, 1, ks0(k)); } for (int s = 0; s < 4; s++) { if (s == 2) continue; var q = r.On(g, s); int len = r.Long(s), a1 = s == 0 ? len : fr; q.Box(s == 1 ? len - a1 : 0, 0, -po, s == 1 ? len : a1, pl, 1, stone); q.Box(s == 1 ? len - a1 : 0, pl, -po / 2, s == 1 ? len : a1, pl + V(4, 2, 1, 1), 1, stone2); } }
            }
            Yard(0, -fr - V(20, 10, 5, 3), W / 4);
        }
        void Watchtower()
        {
            // the towers of the limes: the door upstairs, a timber gallery round the top storey
            int y = P, fl = Clamp(F, 2, 6), k = l.Skin, k1 = ks0(k), t = T, h1 = H * 92 / 100, dep = V(16, 8, 4, 2); var r = Site; Base(r.Grow(V(4, 2, 1, 0)), y, 0); int yg = y + H + (fl - 2) * h1, top = Storeys(ref r, y, fl, H, h1, 1, 1, k, k1, 0, (s, f, i) => f == fl - 1 ? s == 0 || s == 2 ? 2 : 1 : f == 1 && s == 0 ? 2 : f == 0 ? s == 0 ? 0 : 5 : 5, false); if (fl == 2) { }
            foreach (int s in new[] { 0, 2, 1, 3 }) { bool wide = (s & 1) == 0; Balcony(r.On(g, s), wide ? -dep : 0, r.Long(s) + (wide ? dep : 0), yg, dep, true, top - yg); } var R = r.Grow(dep); int o = V(8, 4, 2, 1); if (l.Roof < 3) Frame(R, top - V(3, 2, 1, 1), top + Max(1, Rise(o)), V(3, 2, 1, 1), wood[1]); int peak = Top(R, top, o, V(4, 2, 1, 1), 0, 1, k1); if (l.Roof < 3 && !Shell) Pave(r.Grow(-t), top, Fs, 3); if (l.Roof == 2 && Sc < 3) { int pr = V(5, 3, 1, 1); Pedestal(g, 0, peak, r.Mz, pr + 1, V(4, 2, 1, 1), roof); g.Box(-1, peak + V(4, 2, 1, 1), r.Mz - 1, 1, peak + V(14, 7, 3, 1), r.Mz + 1, wood[1]); }
            // the ladder to the door, the torch that gives the signals
            if (fl > 2 && Sc < 3) { int x = 0, w = V(8, 4, 2, 0), run = V(16, 8, 4, 0); for (int j = 0; j < H; j++) { int z = -(H - j) * run / H - V(2, 1, 1, 0); foreach (int e in new[] { x - w, x + w - V(2, 1, 1, 0) }) g.Box(e, y + j, z, e + V(2, 1, 1, 0), y + j + 1, z + V(2, 1, 1, 0), wood[1]); if (j % V(6, 3, 2, 1) == V(3, 1, 1, 0)) g.Box(x - w, y + j, z, x + w, y + j + V(2, 1, 1, 0), z + 1, wood[0]); } } { int x = W / 2 - V(6, 3, 1, 1), yt = yg + V(26, 13, 6, 3), L = V(26, 13, 6, 3); Rod(g, x, yt - V(10, 5, 2, 1), -dep, x, yt, -dep - L, V(1, 1, 1, 1) * 0.9, V(1, 1, 1, 1) * 0.9, wood[1]); g.Box(x - V(3, 2, 1, 1), yt, -dep - L - V(3, 2, 1, 1), x + V(3, 2, 1, 0), yt + V(5, 3, 1, 1), -dep - L + V(3, 2, 1, 0), iron); Flame(g, x, yt + V(4, 2, 1, 1), -dep - L, V(13, 7, 3, 2)); }
            if (Rooms) for (int f = 0; f < fl; f++) Arms(r.Grow(-t), y + (f == 0 ? 0 : H + (f - 1) * h1), f); Yard(0, -dep - V(20, 10, 5, 3), W);
        }
        void Principia()
        {
            int y = P, k = l.Skin, k1 = ks0(k), t = T, sd = Max(V(48, 24, 12, 6), W * 15 / 100), wd = V(30, 15, 8, 4), hd = Even(D * 26 / 100), bd = Even(D * 15 / 100), zb = D - hd - bd, n = Max(4, Even(N)), he = High(H), oo = Out(he, l.Order), o = V(6, 3, 2, 1); Base(Site.Grow(V(3, 2, 1, 0)), y, 0); var c = new Rect(-W / 2 + sd + wd, t + wd, W / 2 - sd - wd, zb); int yr = y + H + he, big = W * 4; var fr = new Rect(-W / 2, 0, W / 2, zb + t); int nx = Max(3, (int)Round(W / Vd(56, 28, 14, 7))) | 1, nz = Max(2, (int)Round(zb / Vd(56, 28, 14, 7)));
            // the court with its walks, armouries on both sides
            Walls(fr, y, yr, t, k, Shell ? 0 : 1, 11); foreach (int s in new[] { 0, 1, 3 }) { int ss = s; Eave(fr, yr, V(6, 3, 1, 1), t, 1 << s); Bays(fr, s, y, H, t, s == 0 ? nx : nz, i => ss == 0 && Abs(i - nx / 2) < 1 ? 0 : 5); } Court(c, wd, y, H, n, Max(3, (int)Round(c.Lz / Vd(40, 20, 10, 5)) + 1), 11, l.Frieze, null, false); var box = new Rect(-W / 2 - o, -o, W / 2 + o, zb + big); Half((x, z) => z < zb, () => RoofRing(box, yr, new Rect(c.X0 + oo, c.Z0 + oo, c.X1 - oo, zb + big))); Seal(fr, t, yr, 11, k);
            if (!Shell) foreach (int s in new[] { -1, 1 }) { int x0 = s < 0 ? -W / 2 + sd - V(6, 3, 1, 1) : W / 2 - sd, w = V(6, 3, 1, 1); var wr = new Rect(x0, t, x0 + w, zb); int side = s < 0 ? 3 : 1; Wall(wr.On(g, side), 0, wr.Lz, y, yr, w, k, 1); Bays(wr, side, y, H, w, nz, i => 2); if (Sc < 2) for (int i = 1; i < nz; i++) g.Box(s < 0 ? -W / 2 + t : x0 + w, y, t + (zb - t) * i / nz - V(2, 1, 0, 0), s < 0 ? x0 : W / 2 - t, yr, t + (zb - t) * i / nz + V(2, 1, 0, 0), inner); if (Rooms) for (int i = 0; i < nz; i++) Arms(new Rect(s < 0 ? -W / 2 + t : x0 + w, t + (zb - t) * i / nz + V(3, 2, 0, 0), s < 0 ? x0 : W / 2 - t, t + (zb - t) * (i + 1) / nz - V(3, 2, 0, 0)), y, i); }
            // the gate with a gable on columns
            { var q = fr.On(g, 0); int gw = Even(Min(W / nx, V(44, 22, 11, 6))), ys = y + Max(2, Min(H - gw / 2 - V(4, 2, 1, 1), V(38, 19, 10, 5))), pd = V(26, 13, 6, 3), pw = gw + V(52, 26, 13, 6); Arch(q, W / 2 - gw / 2, gw, y, ys, 0, t, V(6, 3, 1, 1), V(1, 1, 0, 0), 1); if (l.Door < 4 && Sc < 3) { Leaf(q, W / 2 - gw / 2, y, gw / 2, ys - y, t - 1, V(3, 2, 1, 1), l.Door == 3 ? 2 : l.Door, 1); Leaf(q, W / 2 + gw / 2, y, gw / 2, ys - y, t - 1, V(3, 2, 1, 1), l.Door == 3 ? 2 : l.Door, 2); } var pr = new Rect(-pw / 2, -pd, pw / 2, 1); int d = Thick(H, l.Order); foreach (int x in new[] { 0, d + V(5, 3, 1, 1), pw - 2 * d - V(5, 3, 1, 1), pw - d }) Column(pr.On(g, 0), x, y, 0, H, d, l.Order, l.Shaft); Base(new Rect(-pw / 2 - V(4, 2, 1, 0), -pd - V(4, 2, 1, 0), pw / 2 + V(4, 2, 1, 0), 2), y, 0); Entab(pr, y + H, he, Max(d, V(6, 3, 1, 1)), l.Order, Sc < 3 ? 2 : 1, 11, null, 0, 1); var pe = new Rect(pr.X0 - oo, pr.Z0 - oo, pr.X1 + oo, V(10, 5, 2, 1) + Rise(pw / 2) * 2); Half((x, z) => true, () => Roof(pe, yr, 10)); Pediment(pr, 0, yr, oo, Max(1, Split(he, 2)[2] - 1), V(6, 3, 1, 1), l.Ped > 1 ? l.Ped : 3, l.Order, 0, k1); }
            // the cross hall, high, with windows under its roof
            int hh = H * 2, ex = V(12, 6, 3, 1), m = Max(3, (int)Round((W + 2 * ex) / Vd(66, 33, 16, 8))) | 1; var hall = new Rect(-W / 2 - ex, zb, W / 2 + ex, zb + hd); var room = new Rect(-W / 2, zb + hd - t, W / 2, D); int hb = H * 92 / 100; if (!Shell) g.Box(hall.X0 + t, y, hall.Z0 + t, hall.X1 - t, y + hh, hall.Z1 - t, 0); int mm = Max(3, (int)Round(W / Vd(60, 30, 15, 8))) | 1; Walls(room, y, y + hb, t, k, Shell ? 0 : 1, 14); Bays(room, 2, y, hb, t, mm, i => 5); Lean(room, y + hb, 2, V(6, 3, 2, 1), t, k); Eave(room, y + hb, V(5, 3, 1, 1), t, 4);
            Walls(hall, y, y + hh, t, k, Shell ? 0 : 2); for (int s = 0; s < 4; s++) { int ss = s, b = (s & 1) == 0 ? m : 2; Bays(hall, s, y, H, t, b, i => ss == 0 ? Abs(i - m / 2) <= 1 && (c.Lx > 3 * W / m || i == m / 2) ? 8 : 0 : ss == 2 ? 0 : i == 0 ? 2 : 0); Bays(hall, s, y + H * 118 / 100, H * 78 / 100, t, b, i => 1); } int oh = Max(V(8, 4, 2, 1), Eave(hall, y + hh, V(7, 4, 2, 1), t)); Top(hall, y + hh, oh, V(5, 3, 1, 1), 1, 1, k1); if (!Shell) { Pave(hall.Grow(-t), y, 1, 1); if (Sc < 3) Ties(hall.Grow(-t), y + hh - V(5, 3, 1, 1), m - 1, Rise(hd / 2 - t), 1); }
            // the shrine of the standards behind it
            int sw = Even(Max(V(56, 28, 14, 7), W / mm)), sh = H * 13 / 10; if (!Shell) { var q = hall.On(g, 2).At(0, 0, t); g.Box(-sw / 2 + t, y, hall.Z1 - t, sw / 2 - t, y + sh - V(6, 3, 1, 1), D - t, 0); foreach (int s in new[] { -sw / 2, sw / 2 - t }) g.Box(s, y, hall.Z1, s + t, y + sh, D, wall); } var ad = new Rect(-sw / 2, hall.Z1 - 1, sw / 2, D + V(20, 10, 5, 2)); Walls(ad, y, y + sh, t, k, Shell ? 0 : 2, 14); if (!Shell) { g.Box(ad.X0 + t, y, hall.Z1 - t, ad.X1 - t, y + sh, ad.Z1 - t, 0); var dq = new Rect(hall.X0, hall.Z1 - t, hall.X1, hall.Z1).On(g, 0); int aw = sw - 2 * t, yy = y + Min(sh - aw / 2 - V(6, 3, 1, 1), H * 7 / 10); if (yy > y) Arch(dq, hall.Lx / 2 - aw / 2, aw, y, yy, 0, t, V(5, 3, 1, 1), V(1, 1, 0, 0), 2); Pave(ad.Grow(-t), y + V(4, 2, 1, 0), V(4, 2, 1, 1), 1); if (Sc < 3) { int zz = ad.Z1 - t - V(12, 6, 3, 1), yp = y + V(4, 2, 1, 0); Pedestal(g, 0, yp, zz, V(14, 7, 4, 2), V(12, 6, 3, 1)); Statue(g, 0, yp + V(12, 6, 3, 1), zz, V(36, 18, 9, 4), 1, l.Paint > 1 ? gold : (byte)0); if (Sc < 2) foreach (int s in new[] { -1, 1 }) Banner(g, s * (aw / 2 - V(8, 4, 0, 0)), yp, zz, V(48, 24, 0, 0), s < 0 ? 1 : 0); } for (int i = 0; i < mm; i++) if (i != mm / 2 && Sc < 2) { var q = new Rect(-W / 2, hall.Z1 - t, W / 2, hall.Z1).On(g, 0); int x = Mid(W, mm, i); Door(q, x - V(9, 5, 0, 0), V(18, 9, 0, 0), y, V(40, 20, 0, 0), t, l.Door == 4 ? 4 : 2); if (i > 0 && i != mm / 2 + 1) g.Box(-W / 2 + W * i / mm - 2, y, hall.Z1, -W / 2 + W * i / mm + 2, y + hb, D - t, inner); if (Rooms) Furnish(new Rect(-W / 2 + W * i / mm + V(4, 2, 0, 0), hall.Z1, -W / 2 + W * (i + 1) / mm - V(4, 2, 0, 0), D - t), y, hb, 2 + i % 2); } }
            { int os = V(5, 3, 1, 1), ys = y + sh; Eave(ad, ys, V(5, 3, 1, 1), t, 14); var R = new Rect(ad.X0 - os, hall.Z1, ad.X1 + os, ad.Z1 + os); Roof(R, ys, 10); Pediment(ad, 2, ys, os, V(4, 2, 1, 1), t, 1, l.Order, 0, k1); }
            if (Sc < 3 && c.Lz > V(80, 40, 20, 10)) { Pedestal(g, 0, y, c.Mz, V(20, 10, 5, 2), V(18, 9, 4, 2)); if (l.Stat > 1) Statue(g, 0, y + V(18, 9, 4, 2), c.Mz, V(44, 22, 11, 5), 1, l.Paint > 1 ? gold : (byte)0); int wx = c.X1 - V(26, 13, 7, 4), wz = c.Z1 - V(34, 17, 9, 5); Round0(wx, wz, V(11, 6, 3, 2), y, y + V(12, 6, 3, 1), (x, z) => stone2, stone); if (Sc < 2) { Round0(wx, wz, V(8, 4, 0, 0), y, y + V(12, 6, 0, 0), (x, z) => 0, 0); Round0(wx, wz, V(8, 4, 0, 0), y, y + V(4, 2, 0, 0), (x, z) => water, water); } } Yard(0, -V(44, 22, 11, 6), W * 4 / 10);
        }
        void Barracks()
        {
            int y = P, k = l.Skin, k1 = ks0(k), t = V(6, 4, 2, 1), n = Max(2, N), fl = Clamp(F, 1, 3), ow = Even(W * 24 / 100), pd = V(28, 14, 7, 3), hb = V(6, 3, 1, 1); Base(Site.Grow(V(3, 2, 1, 0)), y, 0); int back = V(8, 4, 2, 1); var men = new Rect(-W / 2, pd, W / 2 - ow + t, D - back); double bw = (men.Lx - t) / (double)n; int dw = Even(Max(2, (int)Min(bw * 0.3, V(18, 9, 4, 2)))), dh = Min(H * 86 / 100, V(40, 20, 10, 5)); int top = y;
            for (int f = 0; f < fl; f++)
            {
                int yf = top; top += H; Walls(men, yf, top, t, k, Shell ? 0 : 1); var q = men.On(g, 0); for (int i = 0; i < n; i++) { int c = (int)Round((i + 0.5) * bw), w = Even(Max(2, (int)Min(bw * 0.24, V(14, 7, 3, 2)))); if (f == 0) Door(q, (int)(c - bw * 0.2) - dw / 2, dw, yf, dh, t, l.Door, 2); else Window(q, (int)(c - bw * 0.2) - w / 2, w, yf + H * 34 / 100, Min(H * 4 / 10, w * 3 / 2), t, l.Win); Window(q, (int)(c + bw * 0.24) - w / 2, w, yf + H * 34 / 100, Min(H * 4 / 10, w * 3 / 2), t, l.Win); } Bays(men, 2, yf, H, t, n, i => 5); Bays(men, 1, yf, H, t, 2, i => 1); if (Shell) continue; if (f > 0) Pave(men.Grow(-t), yf, Fs, 3); else Pave(men.Grow(-t), y, 1, 4);
                if (Sc < 2) for (int i = 0; i < n; i++) { int x0 = men.X0 + (int)Round(i * bw), x1 = men.X0 + (int)Round((i + 1) * bw), p = V(4, 2, 0, 0), zm = men.Z0 + t + (men.Lz - 2 * t) * 4 / 10; if (i > 0) g.Box(x0, yf, men.Z0 + t, x0 + p, top - (f < fl - 1 ? Fs : 0), men.Z1 - t, inner); g.Box(x0 + (i > 0 ? p : t), yf, zm, x1, top - (f < fl - 1 ? Fs : 0), zm + p, inner); int dx = (x0 + x1) / 2 + V(8, 4, 0, 0); g.Box(dx, yf, zm, dx + V(16, 8, 0, 0), yf + V(38, 19, 0, 0), zm + p, 0); if (Rooms) { var rr = new Rect(x0 + (i > 0 ? p : t), zm + p, x1, men.Z1 - t); Bunk(rr.On(g, 2), V(2, 1, 0, 0), yf, 0); if (rr.Lz > V(36, 18, 0, 0)) Bunk(rr.On(g, 1), V(2, 1, 0, 0), yf, 0); Scutum(new Rect(x0 + (i > 0 ? p : t), men.Z0 + t, x1, zm).On(g, 2), V(10, 5, 0, 0), yf + V(12, 6, 0, 0), 0); } }
            }
            // the covered way before the doors
            { var q = new Rect(-W / 2, 0, W / 2 - ow, pd).On(g, 0); int len = W - ow, hp = H - V(6, 3, 1, 1), np = n + 1; for (int i = 0; i < np; i++) { int x = i == n ? len - hb : (int)Round(i * (len - hb) / (double)n); q.Box(x - V(1, 1, 0, 0), y, -V(1, 1, 0, 0), x + hb + V(1, 1, 0, 0), y + V(5, 3, 1, 0), hb + V(1, 1, 0, 0), stone2); q.Box(x, y, 0, x + hb, y + hp, hb, wood[0]); if (Sc < 2) for (int j = 0; j < V(12, 6, 0, 0); j++) foreach (int s in new[] { -1, 1 }) { int e = s < 0 ? x - j - 1 : x + hb + j; if (e >= 0 && e < len) q.Box(e, y + hp - V(12, 6, 0, 0) + j, V(1, 0, 0, 0), e + 1, y + hp - V(12, 6, 0, 0) + j + V(4, 2, 0, 0), hb - V(1, 0, 0, 0), wood[1]); } } q.Box(0, y + hp, 0, len, y + H, hb, wood[1]); for (int i = 0; i <= n && Sc < 3; i++) { int x = i == n ? len - hb : (int)Round(i * (len - hb) / (double)n); q.Box(x, y + hp, 0, x + hb, y + H, pd, wood[1]); } }
            int o = V(8, 4, 2, 1); if (fl == 1) { var all = new Rect(-W / 2, 0, W / 2 - ow + t, D - back); Top(all, y + H, o, V(4, 2, 1, 1), 1, 1, k1, l.Roof == 2 ? 1 : 0); } else { Lean(new Rect(-W / 2, 0, W / 2 - ow, pd), y + H, 0, o, t, 0, 1); int oo = Max(o, Eave(men, top, V(5, 3, 1, 1), t)); Top(men, top, oo, V(4, 2, 1, 1), 1, 1, k1, l.Roof == 2 ? 1 : 0); }
            // the house of the centurion at the end
            var end = new Rect(W / 2 - ow, 0, W / 2, D); Tower(end, y, fl, H + V(8, 4, 2, 1), 2, Max(2, D / V(56, 28, 14, 7)), k, k1, (s, f, i) => s == 0 && f == 0 ? i == 0 ? 2 : 1 : s == 1 ? 0 : 1, 0, 0, true, 1, true); if (l.Roof < 3) { int he = H + V(8, 4, 2, 1); Flue(end, false, y, y + he + (fl - 1) * (he * 9 / 10), V(14, 7, 3, 2)); } Yard(0, -V(16, 8, 4, 2), W * 4 / 10);
        }
        void Bunk(Pen q, int x, int y, int z) { if (Sc > 1) return; int w = V(30, 15, 0, 0), d = V(14, 7, 0, 0), p = V(2, 1, 0, 0); foreach (int s in new[] { x, x + w - p }) foreach (int e in new[] { z, z + d - p }) q.Box(s, y, e, s + p, y + V(28, 14, 0, 0), e + p, wood[1]); foreach (int j in new[] { V(5, 2, 0, 0), V(20, 10, 0, 0) }) { q.Box(x, y + j, z, x + w, y + j + p, z + d, wood[0]); q.Box(x + p, y + j + p, z, x + w - p, y + j + p + V(2, 1, 0, 0), z + d, j < V(10, 5, 0, 0) ? foot : g.C(0x8d8268)); q.Box(x + p, y + j + p + V(2, 1, 0, 0), z + 1, x + V(7, 4, 0, 0), y + j + p + V(4, 2, 0, 0), z + d - 1, linen); } }
        void Granary()
        {
            // thick walls with buttresses, the floor stands on little piers above the damp ground
            int y = Max(P, V(8, 4, 2, 1)), k = l.Skin, k1 = ks0(k), t = T, fl = Clamp(F, 1, 3), n = Max(2, N), pd = V(44, 22, 11, 5), nb = Max(2, (int)Round((D - pd) / Vd(44, 22, 11, 6))), bp = V(10, 5, 2, 1), bw = V(14, 7, 4, 2); var r = new Rect(-W / 2, pd, W / 2, D); var box = new Rect(-W / 2, 0, W / 2, D); int e = V(4, 2, 1, 0); Walls(box.Grow(e), 0, y, t, k == 8 || k == 9 ? 6 : k, 0); g.Box(box.X0 - e + t, 0, box.Z0 - e + t, box.X1 + e - t, 1, box.Z1 + e - t, stone3); if (Sc < 2) for (int x = box.X0 + t + V(14, 7, 0, 0); x < box.X1 - t - V(6, 3, 0, 0); x += V(20, 10, 0, 0)) for (int z = t + V(14, 7, 0, 0); z < D - t - V(6, 3, 0, 0); z += V(20, 10, 0, 0)) g.Box(x, 0, z, x + V(8, 4, 0, 0), y - Fs, z + V(8, 4, 0, 0), stone); Pave(box.Grow(e), y, Fs, 0); Ring(box.Grow(e), y - V(3, 2, 1, 1), new List<Row> { new Row(V(1, 1, 0, 0), stone3), new Row(V(2, 1, 1, 0), stone2), new Row(V(2, 1, 1, 0), stone2) }.GetRange(0, V(3, 2, 1, 1)), 1);
            int top = y + H + (fl - 1) * (H * 8 / 10); var a0 = r; Storeys(ref a0, y, fl, H, H * 8 / 10, n | 1, nb, k, k1, 0, (s, f, i) => s == 0 ? f == 0 && i == (n | 1) / 2 ? 0 : f == 0 ? 0 : 5 : s == 2 ? i == (n | 1) / 2 && f == 0 ? 2 : 0 : 5, false); foreach (int s in new[] { 1, 3 }) { var q = r.On(g, s); int len = r.Lz; for (int i = 0; i <= nb; i++) { int x = i == 0 ? 0 : i == nb ? len - bw : (int)Round(i * len / (double)nb) - bw / 2, ht = top - y - V(12, 6, 3, 2); Wall(q.At(0, 0, -bp), x, x + bw, 0, y + ht, bp + 1, k1 == 7 ? 6 : k, 0); for (int j = 0; j < bp; j++) q.Box(x - V(1, 1, 0, 0), y + ht, -j - 1, x + bw + V(1, 1, 0, 0), y + ht + Max(1, bp - j), -j, stone2); } for (int i = 0; i < nb; i++) { int x = Mid(len, nb, i), vw = V(5, 3, 1, 1), vh = V(7, 4, 1, 1); q.Box(x - vw / 2, V(4, 2, 0, 0), -e, x - vw / 2 + vw, V(4, 2, 0, 0) + vh, t - e, 0); if (Sc > 1) q.Box(x - vw / 2, 0, -e + 1, x - vw / 2 + vw, vh, -e + 2, black); } }
            // the ramp of the carts, a porch on columns, the double door
            int hp = H * 84 / 100, he = High(hp), oo = Out(he, l.Order), nc = Max(2, n + 1 + (n & 1) - (n & 1)); if ((nc & 1) == 1) nc++; int d = Thick(hp, l.Order); Line(box, 0, y, hp, nc); Entab(new Rect(box.X0, 0, box.X1, pd + 1), y + hp, he, Max(d, V(6, 3, 1, 1)), l.Order, 1, 11, null, 0, 1); int gw = Even(Min(W / 3, V(40, 20, 10, 5))), gh = Min(H * 7 / 10, V(52, 26, 13, 7)); Door(r.On(g, 0), W / 2 - gw / 2, gw, y, gh, t, l.Door, 1); int o = Max(V(8, 4, 2, 1), Max(oo, Eave(r, top, V(6, 3, 1, 1), t, 14)));
            if (fl == 1 && l.Roof == 1) { int yt = y + hp + he; if (yt < top) { Walls(new Rect(box.X0, 0, box.X1, pd + t), yt, top, V(6, 3, 1, 1), k1, 0, 11); Eave(new Rect(box.X0, 0, box.X1, pd + t), top, V(5, 3, 1, 1), 1, 11); yt = top; } else if (yt > top) Walls(r, top, yt, t, k1, 0, 15); { int dd = Max(d, V(6, 3, 1, 1)), yc = y + hp + he; var pc = new Rect(box.X0 + dd, dd, box.X1 - dd, pd); g.Box(pc.X0, yc - V(2, 1, 1, 1), pc.Z0, pc.X1, yc, pc.Z1, plank[0]); if (Sc < 2) for (int x = pc.X0 + V(8, 4, 0, 0); x < pc.X1 - V(6, 3, 0, 0); x += V(20, 10, 0, 0)) g.Box(x, yc - V(6, 3, 0, 0), pc.Z0, x + V(4, 2, 0, 0), yc - V(2, 1, 0, 0), pc.Z1, wood[1]); } Top(box, yt, o, V(5, 3, 1, 1), 0, Max(l.Ped, 8), k1, 1); } else { Lean(new Rect(box.X0, 0, box.X1, pd), y + hp + he, 0, oo, 1, k1, 1); Top(r, top, o, V(5, 3, 1, 1), 0, Max(l.Ped, 8), k1); }
            int sw = Min(W * 6 / 10, V(72, 36, 18, 9)), rr = Steps(box.Grow(e), 0, y, W / 2 + e - sw / 2, W / 2 + e + sw / 2, V(8, 4, 2, 1)); if (Sc < 2 && !Shell) { var q = r.Grow(-t); int cell = V(40, 20, 0, 0), wy = V(20, 10, 0, 0), dep = (q.Lx - V(34, 17, 0, 0)) / 2; for (int z = q.Z0 + V(24, 12, 0, 0); z + cell <= q.Z1 - V(10, 5, 0, 0); z += cell) foreach (int s in new[] { -1, 1 }) { int x0 = s < 0 ? q.X0 : q.X1 - dep, xf = s < 0 ? q.X0 + dep - V(3, 2, 0, 0) : q.X1 - dep; g.Box(x0, y, z, x0 + dep, y + wy, z + V(3, 2, 0, 0), wood[1]); g.Box(xf, y, z, xf + V(3, 2, 0, 0), y + wy, z + cell, wood[0]); byte corn = g.C(0xd2ab58), corn2 = g.C(0xbf9645); int fill = (int)(wy * (0.45 + 0.45 * Hash(z, s, seed))); for (int x = x0; x < x0 + dep; x++) for (int zz = z + V(3, 2, 0, 0); zz < z + cell; zz++) { if (s < 0 ? x >= xf : x < xf + V(3, 2, 0, 0)) continue; int hh = Min(wy - 1, fill + (int)(Rough(x / 7.0 + 40, zz / 7.0 + 40, seed) * V(6, 3, 0, 0))); g.Box(x, y, zz, x + 1, y + hh - 1, zz + 1, corn2); g.Set(x, y + hh - 1, zz, Hash(x, zz, 3) < 0.35 ? corn2 : corn); } } for (int i = 0; i < 3; i++) Sack(g, q.X0 + V(9, 5, 0, 0) + i * V(12, 6, 0, 0), y, q.Z0 + V(9, 5, 0, 0), V(13, 7, 0, 0)); } Yard(0, -rr - V(12, 6, 3, 2), W / 2);
        }

        public void Build(Pen at)
        {
            g = at; Colours(); switch (kind)
            {
                case 0: TempleSite(0, 3); break; case 1: TempleSite(1, 2); break; case 2: RoundTemple(); break; case 3: Pantheon(); break; case 4: Fanum(); break; case 5: Shrine(); break; case 6: Basilica(); break; case 7: Aula(); break; case 8: Curia(); break; case 9: Library(); break; case 10: Baths(); break; case 11: Macellum(); break; case 12: Stoa(); break; case 13: Forum(); break; case 14: Amphitheatre(); break; case 15: Arena(); break; case 16: Theatre(); break; case 17: Circus(); break; case 21: SpiralColumn(); break; case 22: Nymphaeum(); break; case 23: Aqueduct(); break; case 24: Bridge(); break; case 25: Lighthouse(); break; case 26: Mausoleum(); break; case 27: TowerTomb(); break; case 28: Cenotaph(); break; case 29: TownHouse(); break; case 30: Domus(); break; case 31: Insula(); break; case 32: Craticium(); break; case 33: Villa(); break; case 34: Palace(); break; case 35: Taberna(); break; case 36: Bakery(); break; case 37: Winery(); break; case 38: Horreum(); break; case 39: FortGate(); break; case 40: CityGate(); break; case 41: CityWall(); break; case 42: Watchtower(); break; case 43: Principia(); break; case 44: Barracks(); break; case 45: Granary(); break; case 18: ArchSite(1, false); break; case 19: ArchSite(3, false); break; case 20: ArchSite(1, true); break;
            }
        }
    }

    // ---- what time has left of it ----
    static void Ruin(Pen g, double k, int seed, int u)
    {
        if (!g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; double h = y1 + 1; var s = g.S; int nx = x1 - x0 + 1, nz = z1 - z0 + 1; var low = new int[nx, nz];
        // the higher, the less is left; the broken edge follows soft hills with a jagged rim
        for (int x = 0; x < nx; x++) for (int z = 0; z < nz; z++) { double a = Rough(x / (4.2 * u) + 9, z / (4.2 * u) + 9, seed), b = Noise(x / (0.5 * u + 1) + 3, z / (0.5 * u + 1) + 3, seed + 5); low[x, z] = (int)(h * (1.18 - 1.15 * k + (a - 0.5) * (0.5 + 1.1 * k) * Min(1, k * 3)) + (b - 0.5) * u * 1.4); }
        var gone = new List<(int, int, int)>(); s.Visit((x, y, z, c) => { if (y > 0 && y >= low[x - x0, z - z0]) gone.Add((x, y, z)); }); foreach (var p in gone) s.Set(p.Item1, p.Item2, p.Item3, 0); Crumbs(s, 60 * u * u * u); gone.Clear(); s.Visit((x, y, z, c) => { if (y > 0) return; for (int i = -1; i < 2; i++) for (int j = 0; j < 2; j++) for (int m = -1; m < 2; m++) if ((i != 0 || j != 0 || m != 0) && s.Get(x + i, y + j, z + m) != 0) return; gone.Add((x, y, z)); }); foreach (var p in gone) s.Set(p.Item1, p.Item2, p.Item3, 0);
    }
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
