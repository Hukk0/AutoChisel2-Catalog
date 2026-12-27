using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class JapaneseCastleGenerator : IShapeGenerator
{
    public string Name => "JapaneseCastle";
    public string DisplayName => Lang.L("Japanese castle", "Японский замок");
    public string Description => Lang.L("Japanese castles of 17 kinds: white, black and golden keeps with their small keeps, gates, walls and corner towers, a red palace of Okinawa, a wooden fort. Stone feet, roofs, gables, windows and walls can be changed; at full size there are rooms with stairs and furniture. In full size a castle is 5 to 40 million voxels: raise \"Max voxels\" or take the half size.", "Японские замки, 17 видов: белые, чёрные и золотые главные башни с малыми башнями, воротами, оградами и угловыми башнями, красный дворец Окинавы, деревянный форт. Меняются каменные цоколи, крыши, фронтоны, окна и стены; в полный рост внутри комнаты с лестницами и мебелью. В полный рост замок — 5–40 миллионов вокселей: поднимите «Макс. вокселей» или возьмите половинный размер.");

    static readonly string[] Kinds = {
        "Himeji|White castle with small keeps|Белый замок с малыми башнями", "Matsumoto|Black castle in a moat|Чёрный замок во рву", "Osaka|Castle with green roofs and gold|Замок с зелёными крышами и золотом", "Nagoya|Two keeps joined by a bridge|Две башни, соединённые мостом", "Kumamoto|Black castle on a fan-shaped foot|Чёрный замок на веерном цоколе", "Inuyama|Old castle with a lookout|Старый замок с вышкой",
        "Hikone|Keep with many gables|Башня со множеством фронтонов", "Matsue|Black castle with an entrance wing|Чёрный замок с входной пристройкой", "Hirosaki|White tower by a red bridge|Белая башня у красного моста", "Marugame|Tower above terraces of stone|Башня над каменными террасами", "Aizu|White castle with red roofs|Белый замок с красными крышами", "Azuchi|Golden castle with an eight-sided storey|Золотой замок с восьмигранным ярусом",
        "Edo|Castle of the shogun|Замок сёгуна", "Shuri|Red palace of Okinawa|Красный дворец Окинавы", "Fort|Wooden fort on a hill|Деревянный форт на холме", "Turret|Corner tower with walls|Угловая башня со стенами", "Gate|Gate court|Двор с двумя воротами" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    static readonly string[] Walls0 = { "Auto|As the kind has it|Как у вида", "White|White plaster|Белая штукатурка", "Half|Dark boards below, white above|Снизу тёмные доски, сверху белые", "Boards|Dark boards|Тёмные доски", "Timber|Bare timber|Некрашеное дерево", "Red|Red posts|Красные столбы", "Gold|Gold|Золото" };
    static readonly string[] Wins = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Bars|With bars|С решёткой", "Bell|Bell-shaped|Колоколом", "Shutters|Shutters propped open|С поднятыми ставнями", "Rows|Long rows|Длинными рядами", "White|With plastered bars|С белёной решёткой" };
    static readonly string[] Gables0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет" };
    static readonly string[] Ups = { "Auto|As the kind has it|Как у вида", "Flat|Straight|Прямые", "Slight|Slightly raised|Чуть приподняты", "Raised|Raised|Приподняты", "High|Strongly raised|Сильно приподняты" };
    static readonly string[] Bows = { "Auto|As the kind has it|Как у вида", "Straight|Straight|Прямой", "Curved|Curved|Изогнутый", "Fan|Like a fan|Веером" };
    static readonly string[] Fishy = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Tile|Of tile|Из черепицы", "Gold|Golden|Золотые" };
    static readonly string[] Rails = { "Auto|As the kind has it|Как у вида", "Dark|Dark|Тёмные", "Red|Red|Красные" };
    static readonly string[] Courts = { "Auto|As the kind has it|Как у вида", "Alone|The keep alone|Только главная башня", "Open|Courts without walls|Дворы без стен" };
    static readonly string[] Doors = { "Open|Open|Распахнуты", "Closed|Closed|Закрыты", "None|No leaves|Без створок" };
    static readonly string[] Grounds = { "Auto|As the kind has it|Как у вида", "None|Nothing|Ничего", "Rock|Rock|Скала", "Moat|Moat with water|Ров с водой", "Lake|Rock in a lake|Скала в озере" };
    static readonly string[] YesNo = { "Auto|As the kind has it|Как у вида", "Yes|Yes|Да", "No|No|Нет" };
    static readonly string[] Insides = { "All|Floors, stairs, furniture|Этажи, лестницы, мебель", "Empty|Empty|Пусто" };
    const string Stones = "Auto Granite GraniteCobble GraniteAged GraniteBricks Andesite AndesiteCobble Suevite Limestone LimeCobble Chalk Basalt BasaltCobble Shale Slate Phyllite PhylliteCobble Sandstone SandCobble Claystone Conglomerate";
    const string Plasters = "Auto Plaster Chalk ChalkBricks WhiteMarble DaubLight DaubTan DaubYellow DaubPink DaubAsh Limestone";
    const string Boards0 = "Auto Aged Ebony Walnut Oak Larch Pine Acacia Redwood Purpleheart Basalt BlackBrick";
    const string Covers = "Auto Shale Slate Basalt TileGray TileBlack Andesite TileRed TileOrange TileBrown TileCopper OldCopper GreenMarble Lead Copper Hay";
    const string Woods = "Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Cypress Aged";
    const string Cloths = "Auto TileRed Acacia Bauxite Purpleheart Ebony DaubOrange DaubGreen Andesite Plaster";
    const string Rocks = "Auto Granite GraniteCobble Limestone Sandstone Claystone Andesite Basalt Shale Slate Phyllite Suevite Peridotite Conglomerate Dirt";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds, 3), Menu("scale", "Scale", "Масштаб", Scales, 2), Slider("size", "Size of the plan, %", "Размер плана, %", 100, 60, 160), Slider("high", "Height of the storeys, %", "Высота этажей, %", 100, 80, 150), Slider("stone", "Height of the stone feet, %", "Высота каменных цоколей, %", 100, 30, 200),
        Menu("bow", "Slope of the stone", "Склон цоколя", Bows), Menu("walls", "Walls", "Стены", Walls0), Menu("win", "Windows", "Окна", Wins), Menu("gables", "Gables on the roofs", "Фронтоны на крышах", Gables0), Menu("up", "Corners of the roofs", "Углы крыш", Ups), Slider("eaves", "Width of the eaves, %", "Вынос крыш, %", 100, 50, 150), Slider("pitch", "Steepness of the roofs, %", "Крутизна крыш, %", 100, 70, 140), Menu("fish", "Fish on the ridge", "Рыбы на коньке", Fishy), Menu("rail", "Railings", "Перила", Rails),
        Menu("court", "Courts", "Дворы", Courts), Menu("doors", "Leaves of the doors", "Створки ворот и дверей", Doors), Menu("ground", "What it stands on", "На чём стоит", Grounds), Slider("base", "Height of the rock, blocks (0: as the kind)", "Высота скалы, блоков (0 — как у вида)", 0, 0, 16), Menu("banners", "Flags", "Флаги", YesNo), Slider("seed", "Another random pick", "Другой случайный вариант", 1, 1, 99), Menu("inside", "Inside", "Внутри", Insides),
        Menu("rock1", "Stone of the feet", "Камень цоколей", Some(Stones)), Menu("plaster", "Plaster", "Штукатурка", Some(Plasters)), Menu("boards", "Boards", "Доски", Some(Boards0)), Menu("cover", "Tiles", "Черепица", Some(Covers)), Menu("wood", "Wood", "Дерево", Some(Woods)), Menu("cloth", "Lacquer and cloth", "Лак и ткань", Some(Cloths)), Menu("rock", "Rock", "Скала", Some(Rocks)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new Shiro(a, a.On("mirror") ? pen.Mirror() : pen).Build();
        pen.S.BlockAligned = a["scale"] == 0; GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }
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
        "Glass|glass-plain|8fb9c9|Clear glass|Прозрачное стекло", "Quartz|glass-quartz|c4bab4|Quartz glass|Кварцевое стекло", "GreenGlass|glass-green|7d9a3a|Green glass|Зелёное стекло", "BlueGlass|glass-blue|2c7f99|Blue glass|Синее стекло", "VioletGlass|glass-violet|8c5f8c|Violet glass|Фиолетовое стекло", "RedGlass|glass-red|af3f3f|Red glass|Красное стекло", "YellowGlass|glass-yellow|c4b04a|Yellow glass|Жёлтое стекло", "BrownGlass|glass-brown|8a5222|Brown glass|Коричневое стекло", "SmokyGlass|glass-smoky|534c49|Smoky glass|Дымчатое стекло", "PinkGlass|glass-pink|c27096|Pink glass|Розовое стекло", "VintageGlass|glass-vintage|c7b3a6|Old glass|Старинное стекло",
        "LimeCobble|cobblestone-limestone|8f8669|Limestone cobble|Известняковый булыжник", "LimeAged|drystone-limestone|857b5a|Dry limestone wall|Сухая кладка из известняка", "Mudbrick|mudbrick-light|8e8263|Light mudbrick|Светлый саман", "MudDark|mudbrick-dark|62573e|Dark mudbrick|Тёмный саман", "Rammed|rammed-light-plain|837967|Rammed earth|Землебит", "SandCobble|cobblestone-sandstone|b5905b|Sandstone cobble|Песчаниковый булыжник", "SandAged|agedstonebricks-sandstone|9e7941|Old sandstone bricks|Старый песчаниковый кирпич",
        "ClayCobble|cobblestone-claystone|7f6644|Claystone cobble|Аргиллитовый булыжник", "BasaltCobble|cobblestone-basalt|363939|Basalt cobble|Базальтовый булыжник", "PhylliteCobble|cobblestone-phyllite|706966|Phyllite cobble|Филлитовый булыжник", "ShaleCobble|cobblestone-shale|4a4c4c|Shale cobble|Сланцевый булыжник", "Suevite|rock-suevite|7f7d71|Suevite|Зювит", "Peridotite|rock-peridotite|6d6b4a|Peridotite|Перидотит", "Chert|cobblestone-chert|5f4633|Chert cobble|Кремнистый булыжник", "Dirt|packeddirt|735b36|Packed dirt|Утрамбованная земля", "Hay|hay-normal-ud|79693e|Hay|Сено" };
    static string[] BlockRow(string id) { foreach (var b in Blocks) if (b.StartsWith(id + "|")) return b.Split('|'); throw new Exception("no block " + id); }
    static string[] Some(string ids) => Array.ConvertAll(ids.Split(' '), id => { if (id == "Auto") return "Auto|As the kind has it|Как у вида"; var b = BlockRow(id); return b[0] + "|" + b[3] + "|" + b[4]; });
    static byte Mat(Pen g, string id) { var b = BlockRow(id); return g.Named(b[1], Convert.ToInt32(b[2], 16)); }
    // ---- towers and walls of any convex outline. k: how deep a voxel lies behind the face (0 the first one, less than 0 before it); s: its place along the face, which at the front (-z) runs to +x ----
    sealed class Ring
    {
        public readonly double[] Px, Pz, Dx, Dz, Ln, From; public readonly double Cx, Cz, R, Len; public readonly bool Disc, Open; public readonly int N, X, Z, W, D, Core; readonly int m, deep; readonly short[] K; readonly float[] S; 
        public readonly List<(double a, double b)> Runs = new List<(double, double)>();
        public readonly double TopX, TopZ;
        public Ring(int margin, double cx, double cz, double r) : this(margin, null, null, 0, cx, cz, r) { }
        public Ring(int margin, double[] px, double[] pz, int wall = 0) : this(margin, px, pz, wall, 0, 0, 0) { }
        Ring(int margin, double[] px, double[] pz, int wall, double cx, double cz, double r)
        {
            m = margin; deep = wall; Px = px; Pz = pz; Disc = px == null; Open = wall > 0; Cx = cx; Cz = cz; R = r; if (Disc) { Len = 2 * PI * r; X = (int)Floor(cx - r) - m; Z = (int)Floor(cz - r) - m; W = (int)Ceiling(cx + r) + m - X; D = (int)Ceiling(cz + r) + m - Z; }
            else
            {
                int n = px.Length; N = Open ? 1 : n; Dx = new double[N]; Dz = new double[N]; Ln = new double[N]; From = new double[N]; double x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9; foreach (double v in px) { x0 = Min(x0, v); x1 = Max(x1, v); } foreach (double v in pz) { z0 = Min(z0, v); z1 = Max(z1, v); }
                for (int i = 0; i < N; i++) { double dx = px[(i + 1) % n] - px[i], dz = pz[(i + 1) % n] - pz[i]; Ln[i] = Sqrt(dx * dx + dz * dz); Dx[i] = dx / Ln[i]; Dz[i] = dz / Ln[i]; From[i] = Len; Len += Ln[i]; } Cx = (x0 + x1) / 2; Cz = (z0 + z1) / 2; int a = 0; for (int i = 1; i < N; i++) if (Dx[i] * Dx[i - 1] + Dz[i] * Dz[i - 1] < 0.8) { Runs.Add((From[a], From[i])); a = i; } Runs.Add((From[a], Len));
                X = (int)Floor(x0) - (Open ? 0 : m); Z = (int)Floor(z0) - m; W = (int)Ceiling(x1) + (Open ? 0 : m) - X; D = (Open ? (int)Floor(z0) + wall : (int)Ceiling(z1) + m) - Z;
            }
            K = new short[W * D]; S = new float[W * D]; for (int i = 0; i < K.Length; i++) { Place(X + i % W + 0.5, Z + i / W + 0.5, out double d, out double s); K[i] = (short)(-(int)Floor(d) - 1); S[i] = (float)s; Core = Max(Core, K[i] + 1); }
            double lx = 1e9, hx = -1e9, lz = 1e9, hz = -1e9; for (int i = 0; i < K.Length; i++) if (K[i] == Core - 1) { lx = Min(lx, X + i % W); hx = Max(hx, X + i % W + 1); lz = Min(lz, Z + i / W); hz = Max(hz, Z + i / W + 1); } TopX = Disc ? Cx : (lx + hx) / 2; TopZ = Disc ? Cz : (lz + hz) / 2;
        }
        void Place(double x, double z, out double d, out double s)
        {
            if (Disc) { double an = Atan2(x - Cx, Cz - z); d = Sqrt(Sq(x - Cx) + Sq(z - Cz)) - R; s = (an < 0 ? an + 2 * PI : an) * R; return; }
            int e = 0; d = -1e9; for (int i = 0; i < N; i++) { double q = Dz[i] * (x - Px[i]) - Dx[i] * (z - Pz[i]); if (q > d + 1e-6) { d = q; e = i; } } s = From[e] + Max(0, Min(Ln[e], (x - Px[e]) * Dx[e] + (z - Pz[e]) * Dz[e]));
        }
        public Ring Grow(double o)
        {
            if (Disc) return new Ring(m, Cx, Cz, R + o); if (Open) return new Ring(m, Px, new[] { Pz[0] - o, Pz[1] - o }, deep + (int)o); var x = new double[N]; var z = new double[N];
            for (int i = 0; i < N; i++) { int p = (i + N - 1) % N; double a = Dz[p], b = -Dx[p], c = Dz[i], d = -Dx[i], q = o / (1 + a * c + b * d); x[i] = Px[i] + q * (a + c); z[i] = Pz[i] + q * (b + d); } return new Ring(m, x, z);
        }
        public double Out(double x, double z) { Place(x, z, out double d, out _); return d; }
        public void Point(double s, double o, out double x, out double z) { if (Disc) { double an = s / R; x = Cx + Sin(an) * (R + o); z = Cz - Cos(an) * (R + o); return; } int i = N - 1; while (i > 0 && From[i] > s) i--; double q = s - From[i]; x = Px[i] + Dx[i] * q + Dz[i] * o; z = Pz[i] + Dz[i] * q - Dx[i] * o; }
        public void Each(int from, int to, Action<int, int, int, double> act) { for (int i = 0; i < K.Length; i++) { int k = K[i]; if (k >= from && k < to) act(X + i % W, Z + i / W, k, S[i]); } }
        public void Fill(Pen g, int y0, int y1, int from, int to, byte c)
        {
            if (y1 > y0) for (int z = 0; z < D; z++) for (int x = 0; x < W; x++) { int k = K[z * W + x]; if (k < from || k >= to) continue; int e = x + 1; while (e < W && (k = K[z * W + e]) >= from && k < to) e++; g.Box(X + x, y0, Z + z, X + e, y1, Z + z + 1, c); x = e; }
        }
        public int Deep(int x, int z) { x -= X; z -= Z; return x >= 0 && z >= 0 && x < W && z < D ? K[z * W + x] : -9999; }
        public double At(double an) { if (Disc) return (an < 0 ? an + 2 * PI : an) * R; double best = -9, s = 0; for (int i = 0; i < N; i++) { double q = Dz[i] * Sin(an) + Dx[i] * Cos(an); if (q > best + 1e-6) { best = q; s = From[i] + Ln[i] / 2; } } return s; }
        public double Corner(double s) { double q = 1e9; if (!Open) foreach (var (a, b) in Runs) if (s >= a - 1e-3 && s <= b + 1e-3) q = Min(q, Min(s - a, b - s)); return q; }
        public bool On(double s, double wide, double gap, out double u, out int i)
        {
            u = 0; i = 0; if (Disc) { int n = Max(4, (int)Floor(Len / (wide + gap) + 0.5)); double one = Len / n, f = (s + wide / 2) / one; f -= Floor(f / n) * n; i = (int)f % n; double t = (f - Floor(f)) * one; if (t < wide) { u = t / wide; return true; } u = (t - wide) / (one - wide); return false; }
            for (int r = 0; r < Runs.Count; r++)
            {
                var (a, b) = Runs[r]; if (s < a - 1e-3 || s > b + 1e-3) continue; double t = s - a, len = b - a; i = r * 1000; if (len < wide * 1.6) { u = t / len; return true; } int n = Max(2, (int)Floor((len + gap) / (wide + gap) + 0.5)); double one = (len - wide) / (n - 1);
                double St(int j) => 2 * j <= n - 1 ? Floor(j * one + 0.5) : len - wide - Floor((n - 1 - j) * one + 0.5); int c = Min(n - 1, (int)(t / one) + 1); while (c > 0 && St(c) > t) c--; i += c; t -= St(c); if (t < wide || c == n - 1) { u = Min(0.999, t / wide); return true; } u = (t - wide) / Max(1, St(c + 1) - St(c) - wide); return false;
            }
            return false;
        }
    }
    // ---- pieces of buildings. The pen of a wall: x along it, y up, z into it; 0 is its face, z < 0 stands in front of it ----
    static Pen Face(Pen g, int x0, int z0, int x1, int z1, int s) => s == 0 ? g.At(x0, 0, z0) : s == 1 ? g.At(x0, 0, z1, 1) : s == 2 ? g.At(x1, 0, z1, 2) : g.At(x1, 0, z0, 3);
    static double Hash01(int a, int b, int c = 0) { uint h = (uint)(a * 374761393 + b * 668265263 + c * 2147483 + 1013904223); h = (h ^ h >> 13) * 1274126177; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }

    static double Off(double dx, double dz, int sides) { double a = Abs(dx), b = Abs(dz); return sides == 0 ? Sqrt(a * a + b * b) : sides == 4 ? Max(a, b) : Max(Max(a, b), (a + b) * 0.70710678); }

    static void Shell(Pen g, int x0, int z0, int x1, int z1, int y0, int y1, int t, byte c) { g.Box(x0, y0, z0, x1, y1, z0 + t, c); g.Box(x0, y0, z1 - t, x1, y1, z1, c); g.Box(x0, y0, z0 + t, x0 + t, y1, z1 - t, c); g.Box(x1 - t, y0, z0 + t, x1, y1, z1 - t, c); }
    static Func<int, int> Rows(double pitch, int run) => e => (int)Round(pitch * run * (e / run + 1));
    static void Drum(Pen g, double cx, double cz, int y0, int y1, double r, double thick, int sides, byte c)
    {
        int k = (int)Ceiling(r * 1.09) + 1; for (int x = (int)Floor(cx) - k; x <= cx + k; x++) for (int z = (int)Floor(cz) - k; z <= cz + k; z++) { double d = Off(x + 0.5 - cx, z + 0.5 - cz, sides); if (d <= r && (thick <= 0 || d > r - thick)) g.Box(x, y0, z, x + 1, y1, z + 1, c); }
    }
    static void Steps(Pen w, int cx2, int wide, int n, int rise, int run, int side, int landing, byte c) { for (int i = 0; i < n; i++) { int k = n - 1 - i, a = (cx2 - wide) / 2 - k * side, b = (cx2 + wide) / 2 + k * side; w.Box(a, i * rise, -landing - k * run, b, (i + 1) * rise, 0, c); } }

    sealed class Shiro
    {
        readonly Args a; readonly Pen home; Pen g; readonly int Q, U, kind, seed; int V(int full, int half, int table, int mini) => home.V(full, half, table, mini); int B(double blocks) => home.B(blocks);
        byte S, S2, S3, S4, L, K, K2, R, R2, R3, E, T, W, W2, C, Au, Orn, P, G, Gb, Gb2, Rk, Rk2, Rk3, Wa, B0, Ht, Gn; int walls, wall0, winK, win0, gables, ornament, doors, ground, base0; bool railRed, inside, banners; double size, highK, stoneK, ovK, upK, pitch, leanK, bow, heiK = 1, cliff = 2;
        public Shiro(Args a, Pen p) { this.a = a; g = home = p; Q = p.Q; U = p.U; kind = a["kind"]; seed = a["seed"]; }
        // walls win fish red rails, bow %, lean %, corners up (tenths of a block), eaves (tenths), pitch %, ground, base, flags
        static readonly string[] Usual = { "1 6 1 0 45 34 8 16 50 2 5 0", "2 5 1 1 30 40 5 15 48 3 0 0", "1 6 2 0 40 36 7 16 50 1 0 1", "1 6 2 0 40 34 7 16 50 1 0 1", "2 4 1 0 88 48 6 15 50 1 0 1", "4 2 1 0 30 36 6 15 50 2 7 0",
            "1 3 1 0 40 36 8 15 50 1 0 0", "2 4 1 0 40 36 6 15 50 1 0 1", "1 6 1 1 35 34 7 15 50 3 0 0", "1 6 1 0 80 38 7 14 50 1 0 0", "1 6 1 0 40 36 7 15 50 1 0 1", "2 3 2 1 45 36 8 16 52 2 4 1", "2 2 2 0 35 30 7 17 48 1 0 1", "5 2 2 1 20 14 9 17 46 1 0 0", "4 4 0 0 20 30 2 13 62 2 7 1", "1 6 1 0 45 32 7 15 50 1 0 0", "1 6 1 0 40 26 7 15 50 3 0 1" };
        // stone|corner stones|plaster|boards|tiles|ridges|edges of the gables|under the eaves|wood|dark wood|lacquer|gables|lattice|rock
        static readonly string[] Blocks0 = { "Granite|Limestone|Plaster|Aged|Shale|Basalt|Plaster|Plaster|Larch|Walnut|TileRed|Plaster|Andesite|Limestone", "GraniteCobble|Granite|Plaster|Aged|Shale|Basalt|Walnut|Plaster|Oak|Ebony|Acacia|Ebony|Walnut|Granite", "Granite|Limestone|Plaster|Aged|GreenMarble|TileCopper|Gold|Plaster|Larch|Ebony|TileRed|Ebony|Gold|Granite", "Andesite|Granite|Plaster|Aged|Andesite|Shale|Gold|Plaster|Larch|Walnut|TileRed|Plaster|OldCopper|Andesite", "GraniteAged|Granite|Plaster|Aged|TileGray|TileBlack|Plaster|Plaster|Oak|Aged|TileRed|Ebony|Walnut|GraniteAged", "GraniteCobble|Granite|Plaster|Walnut|Shale|Slate|Walnut|Plaster|Oak|Ebony|TileRed|Plaster|Walnut|Claystone",
            "Andesite|Limestone|Plaster|Aged|Slate|Shale|Ebony|Plaster|Larch|Ebony|TileRed|Ebony|Gold|Granite", "Basalt|Andesite|Plaster|Aged|TileGray|TileBlack|Walnut|Aged|Oak|Ebony|TileRed|Ebony|Walnut|Basalt", "Granite|Limestone|Plaster|Walnut|GreenMarble|TileCopper|Plaster|Plaster|Larch|Walnut|TileRed|Plaster|TileCopper|Granite", "Limestone|LimeBricks|Plaster|Walnut|Shale|Basalt|Plaster|Plaster|Larch|Walnut|TileRed|Plaster|Andesite|Limestone", "Andesite|Granite|Plaster|Walnut|TileRed|TileOrange|Plaster|Plaster|Larch|Walnut|TileRed|Plaster|TileOrange|Andesite", "Granite|Limestone|Plaster|Ebony|Andesite|Basalt|Gold|TileRed|Larch|Ebony|TileRed|Ebony|Gold|Granite",
            "Andesite|Granite|Plaster|Basalt|TileCopper|OldCopper|Gold|Plaster|Oak|Ebony|TileRed|Ebony|Gold|Andesite", "Limestone|Chalk|Plaster|Acacia|TileRed|TileOrange|TileRed|TileRed|Redwood|Acacia|TileRed|TileRed|Gold|Limestone", "GraniteCobble|Granite|DaubTan|Walnut|Hay|Walnut|Walnut|Oak|Oak|Walnut|Bauxite|Walnut|Oak|Claystone", "Granite|Limestone|Plaster|Aged|Shale|Basalt|Plaster|Plaster|Larch|Walnut|TileRed|Plaster|Andesite|Granite", "Andesite|Limestone|Plaster|Aged|Shale|Basalt|Plaster|Plaster|Oak|Ebony|TileRed|Plaster|Andesite|Granite" };
        int Or(string id, int usual) => a[id] > 0 ? a[id] : usual;
        void Setup()
        {
            var u = Array.ConvertAll(Usual[kind].Split(' '), int.Parse); var b = Blocks0[kind].Split('|'); string Id(string menu, int i) => a.Text(menu) == "Auto" ? b[i] : a.Text(menu); byte M(string id) => Mat(g, id);
            string st = Id("rock1", 0); S = M(st); S2 = M(Kin(st, 0)); S3 = M(Kin(st, 1)); S4 = M(a.Text("rock1") == "Auto" ? b[1] : Kin(st, 2)); L = M(Id("plaster", 2)); string bo = Id("boards", 3); K = M(bo); K2 = M(Kin(bo, 0)); string ti = Id("cover", 4); R = M(ti); R2 = M(a.Text("cover") == "Auto" ? b[5] : ti == "Shale" ? "Basalt" : ti == "Slate" ? "Shale" : ti == "Basalt" ? "Shale" : ti == "TileRed" ? "TileOrange" : ti == "TileGray" ? "TileBlack" : ti == "GreenMarble" ? "OldCopper" : ti == "Hay" ? "TileTan" : "Basalt"); R3 = M(ti == "Shale" || ti == "Slate" ? "Basalt" : ti == "GreenMarble" ? "TileCream" : ti == "TileCream" ? "GreenMarble" : ti == "Andesite" ? "AndesiteBricks" : ti == "TileRed" ? "TileOrange" : ti == "TileGray" ? "TileBlack" : ti == "TileOrange" || ti == "TileCopper" ? "TileBrown" : ti == "TileBrown" ? "TileOrange" : ti == "OldCopper" ? "TileBrown" : ti == "Hay" ? "TileTan" : ti == "Copper" ? "TileRed" : ti);
            T = M(b[6] == "Plaster" ? Id("plaster", 2) : b[6]); E = M(b[7] == "Plaster" ? Id("plaster", 2) : b[7]); string wo = Id("wood", 8); W = M(wo); W2 = M(a.Text("wood") == "Auto" ? b[9] : Kin(wo, 0)); C = M(Id("cloth", 10)); Gb = M(b[11] == "Plaster" ? Id("plaster", 2) : b[11]); Gb2 = M(b[12]); Au = M("Gold"); string rk = Id("rock", 13); Rk = M(rk); Rk2 = M(Kin(rk, 0)); Rk3 = M(Kin(rk, 1)); P = M(Kin(st, 0)); G = M("Lead"); Wa = M("BlueGlass"); B0 = M("Iron"); Ht = M("Hay"); Gn = M("DaubGreen");
            size = a["size"] / 100.0; highK = a["high"] / 100.0; stoneK = a["stone"] / 100.0; walls = a["walls"]; wall0 = Or("walls", u[0]); winK = a["win"]; win0 = Or("win", u[1]); ornament = a["fish"] > 0 ? a["fish"] - 1 : u[2]; railRed = Or("rail", u[3] + 1) == 2; Orn = ornament == 2 ? Au : T == L ? R2 : T; gables = a["gables"];
            bow = a["bow"] > 0 ? new[] { 0, 0.5, 0.85 }[a["bow"] - 1] : u[4] / 100.0; leanK = u[5] / 100.0; upK = B(a["up"] > 0 ? new[] { 0, 0.5, 1.1, 2 }[a["up"] - 1] : u[6] / 10.0); ovK = u[7] / 10.0 * a["eaves"] / 100.0; pitch = u[8] / 100.0 * a["pitch"] / 100.0; ground = a["ground"] > 0 ? a["ground"] : 1; int hh = a["base"] > 0 ? a["base"] : u[10] > 0 ? u[10] : 5; base0 = ground == 2 || ground == 4 ? B(hh) : 0; banners = Or("banners", u[11] == 1 ? 1 : 2) == 1; doors = a["doors"]; inside = a["inside"] == 0;
        }
        bool alone => a["court"] == 1; bool walled => a["court"] == 0;
        // ---- courts ----
        sealed class Hof { public Ring r; public double[] px, pz; public int gy, y; }
        readonly List<Hof> yards = new(); readonly List<(double x, double z, double r, int gy)> feet = new();
        /// <summary>A court on a stone foot; its corners in blocks, the front edge first, then clockwise as seen from above the way x grows.</summary>
        Hof Court(string corners, int y0, double h, double lean = 0)
        {
            if (lean == 0) lean = leanK; var p = corners.Split(' '); int n = p.Length; var x = new double[n]; var z = new double[n]; for (int i = 0; i < n; i++) { var q = p[i].Split(','); x[i] = X(Real(q[0])); z[i] = X(Real(q[1])); } int hv = B(h * stoneK), far = (int)Round(hv * lean); var r = new Ring(far + V(20, 12, 8, 6), x, z); Foot(r, y0, y0 + hv, U, lean); Floor0(r, y0 + hv); var b = r.Grow(far); yards.Add(new Hof { r = b, px = b.Px, pz = b.Pz, gy = y0 }); return new Hof { r = r, px = x, pz = z, gy = y0, y = y0 + hv };
        }
        static double Real(string s) => s[0] == '-' ? -Num(s.Substring(1)) : Num(s);
        /// <summary>The walls of a court; gaps: places without them, x0, z0, x1, z1 in blocks.</summary>
        void Walls(Hof h, params double[] gaps) { if (!walled) return; Hei(h.r, h.y, (x, z, s) => { for (int i = 0; i + 3 < gaps.Length; i += 4) if (x > X(gaps[i]) && z > X(gaps[i + 1]) && x < X(gaps[i + 2]) && z < X(gaps[i + 3])) return true; return false; }); }
        public void Build()
        {
            Setup(); home.Least[0] = 0; switch (kind) { case 0: Himeji(); break; case 1: Matsumoto(); break; case 2: Osaka(); break; case 3: Nagoya(); break; case 4: Kumamoto(); break; case 5: Inuyama(); break; case 6: Hikone(); break; case 7: Matsue(); break; case 8: Hirosaki(); break; case 9: Marugame(); break; case 10: Aizu(); break; case 11: Azuchi(); break; case 12: Edo(); break; case 13: Shuri(); break; case 14: Fort(); break; case 15: Turret0(); break; default: Gates(); break; }
            foreach (var f in late) f(); g = home; foreach (var f in rooms) f(); g = home; foreach (var f in last) f(); g = home; if (ground == 2 || ground == 4) Hill(); if (ground == 4) Lake(); if (ground == 3) { int x0 = 99999, x1 = -99999, z0 = 99999, z1 = -99999; foreach (var y in yards) { foreach (double v in y.px) { x0 = Min(x0, (int)Floor(v)); x1 = Max(x1, (int)Ceiling(v)); } foreach (double v in y.pz) { z0 = Min(z0, (int)Floor(v)); z1 = Max(z1, (int)Ceiling(v)); } } Graben(x0, z0, x1, z1, B(5), B(2.5)); }
            Crumbs(V(20000, 4000, 900, 200)); if (Q > 1) Hollow();
        }
        // ---- kinds: x grows to the left of the picture, the front looks to -z ----
        /// <summary>The keep alone or the whole castle: true when only the keep is wanted.</summary>
        bool Only(Func<int, Turm> keep, double x, double z, double r) { if (!alone) return false; int y = base0; if (ground == 3) y = Court(Num2(x - r, z - r) + " " + Num2(x + r, z - r) + " " + Num2(x + r, z + r) + " " + Num2(x - r, z + r), base0, 3.4 / Max(0.6, stoneK)).y; else feet.Add((X(x), X(z), B(r), base0)); keep(y); return true; }
        static string Num2(double x, double z) => (int)Round(x) + "," + (int)Round(z);
        Pen At0(double z) => g.At(0, 0, X(z));
        /// <summary>A bridge over the moat and steps down behind it.</summary>
        void Uebergang(Pen w, int c2, int y) { int len = B(8) + (int)(y * leanK); Bruecke(w, c2, 3, y, len, 0); Stufen(w.At(0, 0, -len), c2, Even(3), 0, y, B(1)); }
        void Himeji()
        {
            Turm Main(int y) => Keep(-7, 6, 18, 14, y, 5, "4.6/0.6 4.4/1.5/0K8+2K8+1A11+3A11 4.2/1.4/0AA6+2AA6 3.8/1.3/0K6+2K6 3.8", 'x', 1); if (Only(Main, -7, 6, 12)) return;
            var o = Court("-25,-22 21,-22 25,-18 25,16 19,22 -21,22 -25,18", base0, 4); var i = Court("-19,-6 15,-6 19,-2 19,20 -19,20", o.y, 4);
            Walls(o, -7, -23, 7, -17); Walls(i, 4, -7, 10, -3); Korai(g.At(0, 0, X(-6) + V(8, 4, 1, 1)), 2 * X(7), i.y, 3); Stufen(g.At(0, 0, X(-6)), 2 * X(7), Even(3), o.y, i.y, 0);
            KeepAt(X(1), X(2), X(10), X(7), i.y, B(5 * stoneK), "4/0.4 3.6"); KeepAt(X(9), X(5), X(14), X(14), i.y, B(5 * stoneK), "4/0.4 3.6", 'z'); KeepAt(X(-7), X(14), X(10), X(18.5), i.y, B(5 * stoneK), "4/0.4 3.6");
            Main(i.y); Keep(12, 3, 9, 8, i.y, 5, "4/0.5 3.8/1/0K5 3.6", 'x'); Keep(12, 15.5, 9, 9, i.y, 5, "4/0.5 3.8/1/1A5+3A5 3.6", 'z'); Keep(-9, 16.5, 8, 7, i.y, 5, "4/0.5 3.6/0.9/2A5 3.4", 'x');
            Keep(-21, -18, 7, 7, o.y, 0, "3.6/0.8 3.4", 'z'); Tormon(At0(-22), 0, o.y, 3, 3, 5, "3.4/", 1); Stufen(At0(-22), 0, Even(3), base0, o.y, 0);
        }
        void Matsumoto()
        {
            Turm Main(int y) => Keep(0, 0, 17, 15, y, 1, "4/0.5 3.9/1.2/0A7+2A7 3.8/1.2/1A7+3A7 3.6/1.1/0K6+2K6 3.5", 'x', 3); if (Only(Main, 0, 0, 11)) return;
            var c = Court("-22,-9 20,-9 20,12 -22,12", base0, 4.5); KeepAt(X(7), X(-3), X(12), X(3), c.y, B(stoneK), "3.8/0.4 3.4"); Main(c.y); Keep(14.5, 0, 9, 9, c.y, 1, "4/0.6 3.8/1/3A5 3.6", 'z'); Keep(-11, -2.5, 7, 8, c.y, 1, "3.8/0.6 3.6", 'x'); Keep(-17.5, -2.5, 6.5, 6.5, c.y, 1, "3.6/r/w4/f5", 'x'); if (walled) Balkon(X(-17.5) - Even(6.5) / 2, X(-2.5) - Even(6.5) / 2, X(-17.5) + Even(6.5) / 2, X(-2.5) + Even(6.5) / 2, c.y + B(stoneK));
            Walls(c, -23, -10, 21, 5, -4, 9, 4, 13); if (walled) Korai(g.At(0, 0, X(12), 2), 0, c.y, 3); if (ground == 3) Uebergang(g.At(0, 0, X(12), 2), 0, c.y);
        }
        void Osaka()
        {
            Turm Main(int y) => Keep(0, 2, 20, 17, y, 6, "5/1.1/0A10+2A10+1A9+3A9 4.5/1.2 4.4/1.2/0AA6+2AA6+1K6+3K6 4.2/1.2/0K7+2K7 3.8/r/w3/f5", 'x', 1); if (Only(Main, 0, 2, 13)) return;
            var c = Court("-20,-19 20,-19 20,18 -20,18", base0, 6); Walls(c, -4, -20, 4, -16); Main(c.y); Keep(-16.5, -15.5, 7, 7, c.y, 0, "3.8/0.8 3.6", 'x'); Keep(16.5, -15.5, 7, 7, c.y, 0, "3.8/0.8 3.6", 'x'); Korai(g.At(0, 0, X(-19) + V(8, 4, 1, 1)), 0, c.y, 4); Stufen(At0(-19), 0, Even(4), base0, c.y, 0);
        }
        void Nagoya()
        {
            Turm Main(int y) => Keep(-8, 2, 20, 17, y, 5, "4.8/0.6 4.6/1.4/0A9+2A9+1A9+3A9 4.4/1.2/0AA6+2AA6 4.2/1.2/0K7+2K7 3.8", 'x', 0); if (Only(Main, -8, 2, 13)) return;
            var c = Court("-22,-14 23,-14 23,14 -22,14", base0, 2.5); int h = B(5 * stoneK); { var r = Box0(X(1), X(-1), X(11), X(4)); Foot(r, c.y, c.y + h, U, 0.1); Floor0(r, c.y + h); if (Q < 4) foreach (int z in new[] { X(-1), X(4) }) { var w = z == X(-1) ? g.At(X(1), 0, z) : g.At(X(11), 0, z, 2); int n = X(11) - X(1), wh = B(2); w.Box(0, c.y + h, 0, n, c.y + h + wh, V(8, 4, 1, 1), L); for (int x = B(1.2); x < n - B(0.6); x += B(1.5)) w.Box(x, c.y + h + wh / 2, 0, x + V(5, 3, 1, 1), c.y + h + wh / 2 + V(7, 4, 1, 1), Q < 2 ? V(8, 4, 1, 1) : 1, Q < 2 ? (byte)0 : G); Sattel(w, 0, -V(6, 3, 1, 1), n, V(14, 7, 2, 2), c.y + h + wh, 0.6, false); } }
            Main(c.y); Keep(15, 1, 12, 10, c.y, 5, "4.4/0.8/0A6+2A6 4.2/1.2 3.8", 'x', 1); Walls(c, -4, -15, 4, -12); Korai(g.At(0, 0, X(-14) + V(8, 4, 1, 1)), 0, c.y, 3); Stufen(At0(-14), 0, Even(3), base0, c.y, 0);
        }
        void Kumamoto()
        {
            Turm Main(int y) => Keep(-4, 2, 19, 17, y, 6, "4.6/1.2/0A12+2A12+1A11+3A11 4.4/3.4/0K7+2K7+1AA6+3AA6 4/0.4/0K5+2K5 3.6/r/f2", 'x', 0); if (Only(Main, -4, 2, 14)) return;
            var c = Court("-21,-17 17,-17 21,-13 21,16 -21,16", base0, 5); Main(c.y); Keep(11, 6, 11, 11, c.y, 6, "4.4/1/3A7 4/2.4/0K6 3.8", 'z', 0); Keep(-17, -13, 7, 8, c.y, 0, "4/0.8 3.6", 'z'); Keep(16, -11.5, 8, 7, c.y, 0, "4/0.8 3.6", 'x'); Walls(c, -7, -18, 7, -12); Tormon(At0(-17), 0, c.y, 3, 3, 5, "3.4/", 1); Stufen(At0(-17), 0, Even(3), base0, c.y, 0);
        }
        void Inuyama()
        {
            Turm Main(int y) => Keep(0, 3, 15, 13, y, 4, "4/0.3/w4 3.8/3.4/x/w1 4.4/0.3/0K6+2K6/w1/b 3.4/r/w4/f3", 'z', 1); if (Only(Main, 0, 3, 10)) return;
            var c = Court("-13,-10 11,-10 14,-6 14,13 -13,13", base0, 2.5, 0.2); Main(c.y); Keep(-9.5, -1, 6, 7, c.y, 3, "3.6/w4", 'z'); Walls(c, -3, -11, 4, -7); Korai(g.At(0, 0, X(-10) + V(8, 4, 1, 1)), 0, c.y, 3); Stufen(At0(-10), 0, Even(3), base0, c.y, 0);
        }
        void Hikone()
        {
            Turm Main(int y) => Keep(-2, 2, 16, 11, y, 4.5, "4.2/1.2/0AA6+2AA6+1K6+3K6/f6 4/1.2/0K7+2K7+1A7+3A7 3.8/r", 'x', 0); if (Only(Main, -2, 2, 11)) return;
            var c = Court("-15,-10 14,-10 17,-7 17,11 -15,11", base0, 3); KeepAt(X(5), X(1), X(14), X(6), c.y, B(3 * stoneK), "3.6"); Main(c.y); Keep(13.5, 1, 6, 9, c.y, 3, "3.8/0.6/f6 3.4/f6", 'z', 1); Walls(c, -4, -11, 4, -7); Korai(g.At(0, 0, X(-10) + V(8, 4, 1, 1)), 0, c.y, 3); Stufen(At0(-10), 0, Even(3), base0, c.y, 0);
        }
        void Matsue()
        {
            Turm Main(int y) => Keep(0, 3, 18, 16, y, 4.5, "4.4/0.4 4.2/3.6/x 4.6/0.5/0K7+2K7+1A5+3A5/w1/f3 3.6/r", 'x', 0); if (Only(Main, 0, 3, 13)) return;
            var c = Court("-17,-15 17,-15 17,14 -17,14", base0, 3.5); Main(c.y); Keep(0, -7.5, 9, 7, c.y, 2, "4/f4", 'z', 1); Keep(-13.5, -11.5, 7, 7, c.y, 0, "3.8/0.8 3.4", 'x'); Walls(c, -4, -16, 4, -12); Korai(g.At(0, 0, X(-15) + V(8, 4, 1, 1)), 0, c.y, 4); Stufen(At0(-15), 0, Even(4), base0, c.y, 0);
        }
        void Hirosaki()
        {
            Turm Main(int y) => Keep(-8, -4, 11, 10, y, 1, "4/0.8/0A6+1A6 3.8/0.8/0A5+1A5 3.6", 'x', 3); if (Only(Main, -8, -4, 8)) return;
            var c = Court("-14,-10 14,-10 14,10 -14,10", base0, 5); Main(c.y); Walls(c, 3, -11, 9, -7); Korai(g.At(0, 0, X(-10) + V(8, 4, 1, 1)), 2 * X(6), c.y, 3); if (ground == 3) Uebergang(At0(-10), 2 * X(6), c.y); else Stufen(At0(-10), 2 * X(6), Even(3), base0, c.y, 0); Keep(11, 7, 5, 5, c.y, 0, "3.4", 'x');
        }
        void Marugame()
        {
            Turm Main(int y) => Keep(0, 6, 11, 9, y, 1, "4/0.7/1A5+3A5 3.8/0.8/0K5+2K5 3.6", 'x', 1); if (Only(Main, 0, 6, 8)) return;
            var a0 = Court("-19,-13 19,-13 19,19 -19,19", base0, 6); var b = Court("-14,-4 14,-4 14,17 -14,17", a0.y, 6); var c = Court("-10,-1 10,-1 10,15 -10,15", b.y, 5); Main(c.y); Walls(c, -3, -2, 3, 2); Walls(a0, -6, -14, 6, -9); Tormon(At0(-13), 0, a0.y, 3, 2.5, 4, "3.2/", 1); Stufen(At0(-13), 0, Even(3), base0, a0.y, 0); Treppen(b, 11, a0.y); Treppen(c, -7.5, b.y); Keep(-15.5, -9.5, 6, 6, a0.y, 0, "3.4/0.7 3.2", 'x');
        }
        /// <summary>Steps up a terrace along its front, from the ground at y; x: where they arrive.</summary>
        void Treppen(Hof h, double x, int y) { double z = 1e9; foreach (double v in h.pz) z = Min(z, v); Stufen(g.At(0, 0, (int)z), 2 * X(x), Even(3), y, h.y, 0); }
        void Aizu()
        {
            Turm Main(int y) => Keep(-5, 3, 18, 16, y, 5, "4.6/1.1 4.4/1.1/0A9+2A9 4.2/1.1/1A7+3A7 4/1.1/0K6+2K6 3.6/r", 'x', 0); if (Only(Main, -5, 3, 12)) return;
            var c = Court("-20,-15 20,-15 20,15 -20,15", base0, 4); KeepAt(X(3), X(-2), X(18), X(3), c.y, B(2 * stoneK), "3.8"); KeepAt(X(13), X(-13), X(18), X(-1), c.y, B(2 * stoneK), "3.8", 'z'); Main(c.y); Keep(15.5, 0.5, 8, 8, c.y, 2, "4/0.7 3.8/0.9 3.4", 'x'); Keep(15.5, -11.5, 7, 7, c.y, 2, "3.8/0.8 3.4", 'x'); Walls(c, -7, -16, 21, -10, 10, -11, 21, 4); Tormon(At0(-15), 0, c.y, 3, 3, 5, "3.4/", 1); Stufen(At0(-15), 0, Even(3), base0, c.y, 0); if (walled) Hei(new Ring(20, new double[] { X(7), X(14), X(14), X(7) }, new double[] { X(-15), X(-15), X(-14), X(-14) }), c.y, (x, z, s) => z > X(-14.6));
        }
        void Azuchi()
        {
            Turm Main(int y) => Keep(0, 2, 19, 17, y, 5, "4.6/0.8/0A9+2A9 4.4/3.2/x/w1 4.2/0.6/0K7+2K7/w1 5/0.6/e/w5 3.8/r/w6", 'x', 1); if (Only(Main, 0, 2, 13)) return;
            var a0 = Court("-19,-17 15,-17 19,-13 19,15 -19,15", base0, 4); var c = Court("-14,-10 14,-10 14,13 -14,13", a0.y, 3); Main(c.y); Walls(a0, -7, -18, 7, -12); Tormon(At0(-17), 0, a0.y, 3, 3, 5, "3.4/", 1); Stufen(At0(-17), 0, Even(3), base0, a0.y, 0); Stufen(At0(-10), 0, Even(4), a0.y, c.y, 0); Keep(-15, -13, 7, 7, a0.y, 0, "3.8/0.8 3.4", 'x'); Keep(15, -9.5, 7, 7, a0.y, 0, "3.8/0.8 3.4", 'z');
        }
        void Edo()
        {
            Turm Main(int y) => Keep(0, 3, 22, 19, y, 4, "5/1.2/0A9+2A9+1A9+3A9 4.8/1.2/0AA7+2AA7+1AA6+3AA6 4.6/1.2/0K8+2K8+1K8+3K8 4.4/1.2 4", 'x', 0); if (Only(Main, 0, 3, 15)) return;
            var c = Court("-22,-20 22,-20 22,17 -22,17", base0, 4.5); Main(c.y); Keep(0, -9.5, 9, 7, c.y, 2.5, "4", 'z', 1); Walls(c, -8, -21, 8, -15); Tormon(At0(-20), 0, c.y, 4, 3.5, 5, "3.8/", 2); Stufen(At0(-20), 0, Even(4), base0, c.y, 0); Keep(-18, -16, 8, 8, c.y, 0, "4/0.8/0K5 3.8/0.9 3.4", 'x'); Keep(18, -16, 8, 8, c.y, 0, "4/0.8/0K5 3.8/0.9 3.4", 'x');
        }
        void Shuri()
        {
            Turm Main(int y) => Keep(0, 9, 24, 13, y, 1.5, "4.4/1/0K7 4.4/1.2/0K8", 'x', 1); if (Only(Main, 0, 9, 14)) return;
            var c = Court("-15,-15 15,-15 19,-11 20,12 16,18 -16,18 -20,12 -19,-11", base0, 3.5, 0.12); int y = c.y; for (int x = X(-12); x < X(12); x++) for (int z = X(-9); z < X(2.5); z++) if (((x + 400 * U) / B(1) & 1) == 0) g.Box(x, y - 1, z, x + 1, y, z + 1, C); Main(y); Keep(-14.5, -3, 6.5, 13, y, 0.6, "4/f2", 'z', 4); Keep(14.5, -3, 6.5, 13, y, 0.6, "4/w4/f2", 'z', 2); Tormon(At0(-15), 0, y, 3, 2.5, 4, "3.6/w5", ornament); Stufen(At0(-15), 0, Even(3), base0, y, 0);
            if (walled) { int h = B(1.6), t = V(12, 6, 2, 1); c.r.Each(0, t, (x, z, k, s) => { if (z < X(-13) && Abs(x) < X(5)) return; for (int yy = y; yy < y + h; yy += V(8, 4, 2, 1)) if (g.Get(x, yy, z) == 0) g.Box(x, yy, z, x + 1, Min(y + h, yy + V(8, 4, 2, 1)), z + 1, Block(c.r, s, yy, out _)); }); }
        }
        void Turret0()
        {
            var c = Court("-9,-7 7,-7 7,9 -9,9", base0, 5); Keep(-4, -2, 10, 10, c.y, 0, "4/0.7/0A6+1A5 3.8/0.9/1K5 3.6", 'x', 3); Walls(c, -10, -8, 1.5, 3.5, 1, 7, 6, 10); if (walled) Korai(g.At(0, 0, X(9), 2), -2 * X(3.5), c.y, 2);
        }
        void Gates()
        {
            var c = Court("-15,-9 15,-9 15,15 -15,15", base0, 4.5); Walls(c, -3, -10, 3, -7, -7, 9, 7, 16); Korai(g.At(0, 0, X(-9) + V(8, 4, 1, 1)), 0, c.y, 3); if (ground == 3) Uebergang(At0(-9), 0, c.y); else Stufen(At0(-9), 0, Even(3), base0, c.y, 0); Keep(-11, -5, 7, 7, c.y, 0, "3.8/0.8/0A5 3.4", 'x');
            var k = Tormon(g.At(0, 0, X(9)), 0, c.y, 4, 5, 6, "3.8/0A6", 1);
        }
        /// <summary>A fort of the age of wars: palisades, a gate with a deck, watchtowers of posts, thatched houses.</summary>
        void Fort()
        {
            var c = Court(alone ? "-5,-5 5,-5 5,5 -5,5" : "-16,-14 12,-14 17,-8 17,11 11,16 -12,16 -17,10 -17,-9", base0, 1.2, 0.3); int y = c.y; if (alone) { Hochwacht(0, 0, y, 10); return; } if (walled) Palisade(c.r, y, -4, 4); Hochwacht(-12.5, -10, y, 8); Hochwacht(12.5, 9, y, 10); 
            // the gate: two posts, a deck with a parapet over it
            { var w = At0(-14); int hw = Even(3) / 2, p = V(10, 5, 2, 1), h = B(3.2), dk = B(2.2), ph = B(1.2); foreach (int s in new[] { -1, 1 }) foreach (int z in new[] { 0, dk - p }) w.Box(s < 0 ? -hw - p : hw, y, z, s < 0 ? -hw : hw + p, y + h + (z == 0 ? ph : 0), z + p, W2); w.Box(-hw - p - B(0.6), y + h - V(4, 2, 1, 1), 0, hw + p + B(0.6), y + h, dk, W); foreach (int z in new[] { 0, dk - V(3, 2, 1, 1) }) w.Box(-hw - p - B(0.6), y + h, z, hw + p + B(0.6), y + h + ph, z + V(3, 2, 1, 1), K); if (doors < 2) Leaves(w, -hw, hw, y, h - V(6, 3, 1, 1), p, doors == 0); Sattel(w, -hw - p - B(1.2), dk / 2 - B(1.9), hw + p + B(1.2), dk / 2 + B(1.9), y + h + B(2.4), 0.6, true); foreach (int s in new[] { -1, 1 }) foreach (int z in new[] { 0, dk - p }) w.Box(s < 0 ? -hw - p : hw, y + h, z, s < 0 ? -hw - p + V(6, 3, 1, 1) : hw + p, y + h + B(3), z + V(6, 3, 1, 1), W2); }
            Stufen(At0(-14), 0, Even(3), base0, y, 0); Keep(1, 7, 13, 9, y, 0.5, "3.6/w4", 'x', 1, 0); Keep(-10, 9, 7, 8, y, 0.3, "3/w1", 'z', 1, 0); Keep(9.5, -4, 6, 9, y, 0.3, "3/w1", 'z', 2, 0); foreach (int s in new[] { -1, 0, 1 }) Nobori(X(s * 5 - 1), X(-1), y);
        }
        /// <summary>Pointed logs in a row along the edge of a court, but not before its gate (x from a to b).</summary>
        void Palisade(Ring r, int y, double a, double b)
        {
            int back = V(6, 3, 1, 0), t = V(9, 5, 2, 1), h = B(2.6); r.Each(back, back + t, (x, z, k, s) => { if (z < X(-11) && x >= X(a) && x < X(b)) return; double one = V(9, 5, 2, 2), f = s / one; int i = (int)Floor(f); double u = Abs(f - i - 0.5) * 2, v = Abs(2.0 * (k - back + 0.5) / t - 1); if (Q < 2 && u * u + v * v > 1.25) return; int up = (int)(V(5, 3, 1, 1) * Hash01(i, 3, seed)) + (int)((1 - Max(u, v)) * V(6, 3, 0, 0)); g.Box(x, y, z, x + 1, y + h + up, z + 1, Hash01(i, 9, seed) < 0.3 ? W2 : (i & 1) == 0 ? W : K); });
            foreach (double q in new[] { 0.5, 1.7 }) r.Each(back + t, back + t + V(3, 2, 1, 1), (x, z, k, s) => { if (z < X(-11) && x >= X(a) && x < X(b)) return; g.Box(x, y + B(q), z, x + 1, y + B(q) + V(4, 2, 1, 1), z + 1, W2); });
        }
        /// <summary>A watchtower: four leaning posts with crosses, a platform with a parapet, a roof, a ladder.</summary>
        void Hochwacht(double cx, double cz, int y, double high)
        {
            int h = B(high * highK), r = Even(4) / 2, p = V(6, 3, 1, 1), x0 = X(cx), z0 = X(cz), sp = V(16, 8, 3, 1), pf = B(2.4), par = B(1); int Out(int yy) => (int)Round(sp * (1 - (yy - y) / (double)h)); for (int yy = y; yy < y + h; yy++) { int o = r + Out(yy); foreach (int sx in new[] { -o, o - p }) foreach (int sz in new[] { -o, o - p }) g.Box(x0 + sx, yy, z0 + sz, x0 + sx + p, yy + 1, z0 + sz + p, W2); if (Q < 3) { double f = (yy - y) / (double)B(2.6); int m = (int)f; f -= m; int cr = (int)Round((2 * o - p) * f); for (int s = 0; s < 4; s++) { var w = Face(g, x0 - o, z0 - o, x0 + o, z0 + o, s); w.Box(cr, yy, 0, cr + V(4, 2, 1, 1), yy + 1, V(4, 2, 1, 1), W); w.Box(2 * o - p - cr, yy, 0, 2 * o - p - cr + V(4, 2, 1, 1), yy + 1, V(4, 2, 1, 1), W); if (f < V(4, 2, 1, 1) / (double)B(2.6)) w.Box(0, yy, 0, 2 * o, yy + 1, V(4, 2, 1, 1), W2); } } }
            int q = r + V(6, 3, 1, 1), top = y + h; g.Box(x0 - q, top - V(4, 2, 1, 1), z0 - q, x0 + q, top, z0 + q, W); Shell(g, x0 - q, z0 - q, x0 + q, z0 + q, top, top + par, V(3, 2, 1, 1), K); foreach (int sx in new[] { -q, q - p }) foreach (int sz in new[] { -q, q - p }) g.Box(x0 + sx, top, z0 + sz, x0 + sx + p, top + pf, z0 + sz + p, W2); Irimoya(g.At(x0 - q, 0, z0 - q), 2 * q, 2 * q, top + pf, B(0.7), pitch * 1.4, B(0.9), 0); foreach (int sx in new[] { -q, q - p }) foreach (int sz in new[] { -q, q - p }) for (int i = 0; i < p; i++) for (int j = 0; j < p; j++) for (int yy = top + pf; yy < top + pf + B(2) && g.Get(x0 + sx + i, yy, z0 + sz + j) == 0; yy++) g.Set(x0 + sx + i, yy, z0 + sz + j, W2); if (Q < 2) { int o = r + V(3, 2, 0, 0); for (int yy = y; yy < top + V(12, 6, 0, 0); yy++) foreach (int s in new[] { -B(0.5), B(0.5) - 2 }) g.Box(x0 + s, yy, z0 + o + Out(Min(yy, top)) , x0 + s + 2, yy + 1, z0 + o + Out(Min(yy, top)) + 2, W); for (int yy = y + V(4, 2, 0, 0); yy < top; yy += V(6, 3, 0, 0)) g.Box(x0 - B(0.5), yy, z0 + o + Out(yy), x0 + B(0.5), yy + V(2, 1, 0, 0), z0 + o + Out(yy) + 2, W2); }
        }
        // ---- stone feet of courts and keeps ----
        static int Edge0(Ring r, double s) { int i = r.N - 1; while (i > 0 && r.From[i] > s + 1e-3) i--; return i; }
        byte Block(Ring r, double s, int y, out bool joint)
        {
            int rh = V(13, 7, 3, 2), len = V(24, 12, 5, 3); int row = (int)Floor((y + (Q < 2 ? Round(Wave(s / (2.2 * U), y / (4.0 * U), 5) * V(5, 2, 0, 0)) : 0)) / (double)rh), edge = Edge0(r, s); double q = r.Corner(s); joint = false; int far = ((row + edge) & 1) == 0 ? V(34, 17, 7, 4) : V(17, 9, 4, 2); int yy = y - row * rh; if (q < far) { joint = q > far - 1.2; return S4; }
            double f = (s + Hash01(row, edge, 3) * len) / len, i = Floor(f), cut = Hash01((int)i, row, 7) * 0.5 - 0.25; if (f - i < cut) i--; double h = Hash01((int)i, row, seed); joint = Abs(f - Floor(f) - Max(0, cut)) * len < 1.2 && Q < 2; return h < 0.46 ? S : h < 0.72 ? S2 : h < 0.9 ? S3 : S4;
        }
        double Lean(double t) => (1 - bow) * t + bow * t * t;
        void Foot(Ring r, int y0, int y1, int inner, double lean)
        {
            int h = y1 - y0; if (h <= 0) return; int far = (int)Round(h * lean); var top = new int[far + 2]; for (int j = 1; j <= far + 1; j++) { int y = y1; while (y > y0 && far * Lean((y1 - y) / (double)h) < j - 0.5) y--; top[j] = j > far ? y0 : y; } top[0] = y1;
            r.Each(-far, inner, (x, z, k, s) => { int j = Max(0, -k), yt = top[j], seen = k < 0 ? top[j + 1] : k == 0 ? top[1] : y1; for (int y = y0; y < yt;) { byte c = Block(r, s, y, out bool jo); int e = y + 1; while (e < yt && Block(r, s, e, out bool j2) == c && j2 == jo && (e >= seen) == (y >= seen)) e++; if (!(jo && y >= seen && Q == 0 && y < y1 - 2)) g.Box(x, y, z, x + 1, e, z + 1, c); y = e; } });
        }
        void Floor0(Ring r, int y) => r.Fill(g, y - V(6, 3, 2, 1), y, 0, 9999, P);
        // ---- roofs ----
        const int None = int.MinValue;
        static double Sag(double e, double far, double pitch, double bend) => pitch * e * (1 - bend + bend * e / far);
        int Rib(int a2) => Q > 1 ? 0 : (Abs(a2) + V(4, 2, 0, 0)) / 2 % V(8, 4, 1, 1) < V(4, 2, 1, 1) ? V(2, 1, 0, 0) : 0;
        byte Zieg(int a2) => Q > 1 && Abs(a2) / 2 % 2 == 0 ? R3 : R;
        void Skin(Pen p, int x0, int z0, int x1, int z1, Func<int, int, int> top, Func<int, int, (int up, byte c)> tile, int th, Func<int, int, byte> under)
        {
            int nx = x1 - x0, nz = z1 - z0, tl = V(3, 2, 1, 1); var h = new int[nx + 2, nz + 2]; for (int i = 0; i < nx + 2; i++) for (int j = 0; j < nz + 2; j++) h[i, j] = i == 0 || j == 0 || i > nx || j > nz ? None : top(x0 + i - 1, z0 + j - 1);
            for (int i = 1; i <= nx; i++) for (int j = 1; j <= nz; j++) { int t = h[i, j]; if (t == None) continue; int lo = t - th, near = t; void N(int v) { if (v != None) near = Min(near, v); } N(h[i - 1, j]); N(h[i + 1, j]); N(h[i, j - 1]); N(h[i, j + 1]); lo = Min(lo, near - 1); int x = x0 + i - 1, z = z0 + j - 1; var (up, c) = tile(x, z); byte b = under(x, z); int cut = Max(lo, Min(t - tl, near - 1)); if (b != 0) p.Box(x, lo, z, x + 1, cut, z + 1, b); p.Box(x, b != 0 ? cut : lo, z, x + 1, t + up, z + 1, c); }
        }
        double Turned(int dx, int dz, int far, int reach) { int m = Max(dx, dz), e = Min(dx, dz); return m >= reach || e >= far ? 0 : upK * Sq(1 - m / (double)reach) * (1 - e / (double)far); }
        void Skirt(int x0, int z0, int x1, int z1, int y, int ov, int inn, double pitch)
        {
            int ax = x0 - ov, az = z0 - ov, bx = x1 + ov, bz = z1 + ov, far = ov + inn, th = V(8, 4, 2, 1), reach = Min(B(5), Min(bx - ax, bz - az) / 2), hw = V(4, 2, 1, 1); double b0 = Sag(ov, far, pitch, 0.3); int D(int v, int a, int b) => Min(v - a, b - 1 - v);
            int Top(int x, int z) { int dx = D(x, ax, bx), dz = D(z, az, bz), e = Min(dx, dz); return e > far + V(2, 1, 1, 1) ? None : y + th + (int)Round(Sag(e, far, pitch, 0.3) - b0 + Turned(dx, dz, far, reach)); }
            Skin(g, ax, az, bx, bz, Top, (x, z) => { int dx = D(x, ax, bx), dz = D(z, az, bz); if (Abs(dx - dz) < hw) return (V(6, 3, 1, 1) + (Max(dx, dz) < V(8, 4, 2, 1) ? V(3, 2, 1, 0) : 0), R2); return (Rib(dz < dx ? 2 * x + 1 - ax - bx : 2 * z + 1 - az - bz), Min(dx, dz) < V(3, 2, 0, 0) ? R2 : Zieg(dz < dx ? 2 * x + 1 - ax - bx : 2 * z + 1 - az - bz)); }, th, (x, z) => Min(D(x, ax, bx), D(z, az, bz)) < ov ? E : R);
            if (Q < 2) Rafters(ax, az, bx, bz, ov, Top, th);
        }
        void Rafters(int ax, int az, int bx, int bz, int ov, Func<int, int, int> top, int th)
        {
            int p = V(10, 5, 0, 0), w = V(5, 2, 0, 0), d = V(4, 2, 0, 0); for (int x = ax; x < bx; x++) for (int z = az; z < bz; z++) { int dx = Min(x - ax, bx - 1 - x), dz = Min(z - az, bz - 1 - z), e = Min(dx, dz); if (e < V(4, 2, 0, 0) || e >= ov) continue; int a2 = Abs(dz < dx ? 2 * x + 1 - ax - bx : 2 * z + 1 - az - bz) / 2; if (a2 % p >= w) continue; int t = top(x, z); if (t != None) g.Box(x, t - th - d, z, x + 1, t - th, z + 1, E); }
        }
        void Irimoya(Pen p, int n, int m, int y, int ov, double pitch, int gi, int fish)
        {
            int ax = -ov, az = -ov, bx = n + ov, bz = m + ov, half = (bz - az) / 2, th = V(8, 4, 2, 1), reach = Min(B(5), Min(bx - ax, bz - az) / 2), hw = V(4, 2, 1, 1), vo = V(14, 7, 3, 1), tl = V(3, 2, 1, 1); double b0 = Sag(ov, half, pitch, 0.34); int D(int v, int a, int b) => Min(v - a, b - 1 - v); int F(int e) => y + th + (int)Round(Sag(e, half, pitch, 0.34) - b0);
            int Top(int x, int z) { int dx = D(x, ax, bx), dz = D(z, az, bz); return y + th + (int)Round(Sag(dx < gi ? Min(dx, dz) : dz, half, pitch, 0.34) - b0 + Turned(dx, dz, half, reach)); }
            var was = g; g = p; Skin(p, ax, az, bx, bz, Top, (x, z) => { int dx = D(x, ax, bx), dz = D(z, az, bz); if (dx < gi && Abs(dx - dz) < hw) return (V(6, 3, 1, 1) + (Max(dx, dz) < V(8, 4, 2, 1) ? V(3, 2, 1, 0) : 0), R2); return (Rib(dz < dx || dx >= gi ? 2 * x + 1 - ax - bx : 2 * z + 1 - az - bz), Min(dx, dz) < V(3, 2, 0, 0) ? R2 : Zieg(dz < dx || dx >= gi ? 2 * x + 1 - ax - bx : 2 * z + 1 - az - bz)); }, th, (x, z) => Min(D(x, ax, bx), D(z, az, bz)) < ov ? E : R); if (Q < 2) Rafters(ax, az, bx, bz, ov, Top, th);
            // the gables: a wall with a lattice, the edge of the roof before it with boards
            int bb = V(9, 5, 2, 1), bt = V(3, 2, 1, 1); for (int s = 0; s < 2; s++)
            {
                for (int z = az + gi; z < bz - gi; z++) { int dz = D(z, az, bz), t = F(dz), lo = F(gi) - V(4, 2, 1, 1); for (int k = 0; k < gi - 0; k++) { } int gx = s == 0 ? ax + gi : bx - gi - 1; for (int yy = lo; yy < t - th; yy++) { int a2 = Abs(2 * z + 1 - az - bz) / 2; bool bar = Q < 2 && (a2 % V(6, 3, 1, 1) < V(3, 1, 1, 1) || (yy - lo) % V(6, 3, 1, 1) < V(2, 1, 1, 1)); p.Set(gx, yy, z, Gb); if (bar && t - th - yy > V(6, 3, 0, 0)) p.Set(s == 0 ? gx - 1 : gx + 1, yy, z, Gb2); } }
                int va = s == 0 ? ax + gi - vo : bx - gi, vb = va + vo; for (int z = az; z < bz; z++) { int dz = D(z, az, bz); if (dz <= gi - vo) continue; int t = F(dz), near = F(dz - 1); for (int x = va; x < vb; x++) { int dx = D(x, ax, bx); if (F(Min(dx, dz)) >= t) continue; int o = dx - (gi - vo), lo = Min(t - V(5, 3, 1, 1), near - 1); p.Box(x, Max(lo, F(Min(dx, dz))), z, x + 1, t, z + 1, R); if (o < bt) p.Box(x, Max(F(Min(dx, dz)), Min(t - bb, near - bb + 1)), z, x + 1, t - tl, z + 1, T); if (o < V(5, 3, 1, 1)) p.Box(x, t, z, x + 1, t + V(3, 2, 1, 0), z + 1, R2); } }
                // the hanging ornament
                int cz2 = az + bz, xf = s == 0 ? va - (Q == 0 ? 1 : 0) : vb - 1 + (Q == 0 ? 1 : 0), yo = F(half - 1) - bb; if (Q < 3) { int ow = V(9, 5, 2, 0), oh = V(16, 8, 3, 0); for (int i = 0; i < oh; i++) { double v = i / (double)oh, wd = v < 0.35 ? 1 - v * 0.7 : v < 0.6 ? 0.55 + (v - 0.35) * 1.4 : 0.9 * (1 - (v - 0.6) / 0.42); int k = (int)Round(ow * wd / 2); if ((cz2 & 1) == 0) p.Box(xf, yo - i, cz2 / 2 - Max(1, k), xf + 1, yo - i + 1, cz2 / 2 + Max(1, k), Orn); else p.Box(xf, yo - i, cz2 / 2 - k, xf + 1, yo - i + 1, cz2 / 2 + 1 + k, Orn); } }
            }
            Ridge(p, ax + gi - vo - V(3, 2, 1, 0), bx - gi + vo + V(3, 2, 1, 0), az + bz, F(half - 1), fish); g = was;
        }
        void Ridge(Pen p, int x0, int x1, int cz2, int y, int fish)
        {
            int w = V(8, 4, 2, 2) + (cz2 & 1), h = V(13, 7, 2, 1), z0 = (cz2 - w) / 2; p.Box(x0, y - 2, z0, x1, y + h, z0 + w, R2); if (Q < 2) { int l = V(2, 1, 0, 0); p.Box(x0, y + h, z0 - 1, x1, y + h + l, z0 + w + 1, R); foreach (int yy in new[] { h / 3, h * 2 / 3 }) { p.Box(x0 + 1, y + yy, z0 - 1, x1 - 1, y + yy + 1, z0 + w + 1, T); } } else if (Q == 2 && T != E) p.Box(x0, y + h - 1, z0, x1, y + h, z0 + w, R);
            for (int s = 0; s < 2; s++) { int o = V(4, 2, 0, 0); if (Q < 2) p.Box(s == 0 ? x0 - o / 2 : x1 - o / 2, y - V(3, 1, 0, 0), z0 - o / 2, s == 0 ? x0 + o / 2 : x1 + o / 2, y + h + V(4, 2, 0, 0), z0 + w + o / 2, R2); if (fish > 0) Fish(s == 0 ? p.At(x0 + V(4, 2, 0, 0), y + h + V(2, 1, 0, 0), 0) : p.At(x1 - V(4, 2, 0, 0), y + h + V(2, 1, 0, 0), cz2, 2), cz2, fish); }
        }
        static readonly string[] Fishes = {
            "............######...|...........##@@###...|..........##@@.##....|.........###.........|........###..........|.......####..........|......#####..........|.....#####...........|....@#####...........|...@#####............|..@######............|..######.............|.@#####..............|.######..............|@######..............|#######..............|########.............|##o######............|#########............|@########............|.@@#####.............|..######.............",
            "......###.|.....#@#..|....##....|....##....|...##.....|..@##.....|..###.....|.@###.....|.###......|####......|#o###.....|@####.....", "..##|.##.|.#..|##..|###.", ".#|#." };
        void Fish(Pen p, int cz2, int kd)
        {
            var rows = Fishes[Q].Split('|'); byte m = kd == 2 ? Au : R, dark = kd == 2 ? Mat(g, "Bronze") : R2; for (int r = 0; r < rows.Length; r++) for (int i = 0; i < rows[r].Length; i++) { char ch = rows[r][i]; if (ch == '.') continue; int y = rows.Length - 1 - r, w = Q == 0 ? (r > 11 ? 6 : r > 5 ? 4 : 2) : Q == 1 ? (r > 7 ? 4 : 2) : 2; if ((cz2 & 1) == 1) w = Max(1, w - 1); int z0 = (cz2 - w) / 2; p.Box(i, y, z0, i + 1, y + 1, z0 + w, ch == '#' ? m : dark); }
        }
        void Hafu(Pen w, int c2, int n, int y, int zf, int zb, int kd, int most)
        {
            if (((n ^ c2) & 1) == 1) n--; int hf = n / 2, x0 = (c2 - n) / 2, th = V(6, 3, 1, 1), bt = V(3, 2, 1, 1), vo = V(9, 5, 2, 1), bb = V(8, 4, 1, 1); double rise = Min(most, kd == 1 ? hf * 0.82 : hf * 0.52); if (rise < 2 || hf < 2) return;
            int H(int e) { double q = Min(1, (e + 0.5) / hf); return y + (int)Round(kd == 1 ? rise * (0.62 * q + 0.38 * q * q) : rise * (q < 0.16 ? 0.10 * (1 - q / 0.16) : 0.5 - 0.5 * Cos(PI * (q - 0.16) / 0.84))); }
            for (int i = 0; i < n; i++)
            {
                int e = Min(i, n - 1 - i), t = H(e), near = Min(t, Min(H(Max(0, e - 1)), H(Min(hf - 1, e + 1)))), lo = Min(t - th, near - 1), x = x0 + i; for (int z = zf; z < zb; z++) { int rib = Q < 3 && (z - zf) % V(8, 4, 3, 1) < V(4, 2, 1, 1) ? V(2, 1, 1, 0) : 0; if (z - zf < V(4, 2, 1, 0)) rib = V(3, 2, 1, 0); if (e > hf - 1 - V(4, 2, 1, 1)) rib = V(6, 3, 1, 1); int from = lo; w.Box(x, from, z, x + 1, t + rib, z + 1, e > hf - 1 - V(4, 2, 1, 1) || z - zf < V(4, 2, 0, 0) ? R2 : R); }
                int bl = Min(t - V(3, 2, 1, 1) - bb, near - bb); w.Box(x, bl, zf, x + 1, t - V(3, 2, 1, 1), zf + bt, T); if (Q == 0) w.Box(x, t - 7, zf - 1, x + 1, t - 5, zf, Orn);
                for (int yy = y - B(1); yy < t - th; yy++) { bool bar = Q < 2 && (Abs(2 * i + 1 - n) / 2 % V(6, 3, 1, 1) < V(3, 1, 1, 1) || (yy + 4000) % V(6, 3, 1, 1) < V(2, 1, 1, 1)); w.Set(x, yy, zf + vo, Gb); if (bar && t - th - yy > V(5, 3, 0, 0) && yy > y) w.Set(x, yy, zf + vo - 1, Gb2); }
                if (zb > zf + vo) w.Box(x, y - V(3, 2, 1, 1), zf + vo, x + 1, lo, zf + vo + 1, Gb);
            }
            if (Q < 3) { int ow = V(9, 5, 2, 0), oh = V(14, 7, 2, 0), yo = H(hf - 1) - V(3, 2, 1, 1) - bb; if ((c2 & 1) == 1) ow |= 1; for (int i = 0; i < oh; i++) { double v = i / (double)oh, wd = v < 0.35 ? 1 - v * 0.7 : v < 0.6 ? 0.55 + (v - 0.35) * 1.4 : 0.9 * (1 - (v - 0.6) / 0.42); int k = Max(1, (int)Round(ow * wd)); if (((k ^ c2) & 1) == 1) k++; w.Box((c2 - k) / 2, yo - i, zf - (Q == 0 ? 1 : 0), (c2 - k) / 2 + k, yo - i + 1, zf + (Q == 0 ? 0 : 1), Orn); } }
        }
        // ---- storeys of a keep ----
        sealed class Rang { public double h, inn; public string gab = ""; public char great; public bool rail, eight, blind; public int wall, win; }
        Rang[] Tiers(string s) => Array.ConvertAll(s.Split(' '), q => { var t = new Rang { inn = 1.5 }; var p = q.Split('/'); t.h = Num(p[0]); for (int i = 1; i < p.Length; i++) { string v = p[i]; if (v == "") continue; if (v == "x" || v == "z") t.great = v[0]; else if (v == "r") t.rail = true; else if (v == "e") t.eight = true; else if (v == "b") t.blind = true; else if (v[0] == 'w') t.wall = v[1] - '0'; else if (v[0] == 'f') t.win = v[1] - '0'; else if (char.IsDigit(v[0]) && (v.Length < 2 || !char.IsLetter(v[1]))) t.inn = Num(v); else t.gab = v; } return t; });
        static double Num(string s) { double v = 0, f = 0; foreach (char c in s) if (c == '.') f = 1; else { v = v * 10 + c - '0'; f *= 10; } return f > 0 ? v / f : v; }
        int Even(double blocks) => Q < 2 ? 2 * U * Max(1, (int)Round(blocks * size / 2)) : 2 * Max(2, (int)Round(blocks * size * U / 2));
        int X(double v) => Q < 2 ? U * (int)Round(v * size) : (int)Round(v * size * U);
        readonly List<Action> late = new(), rooms = new(), last = new();
        static Ring Box0(int x0, int z0, int x1, int z1) => new Ring(80, new double[] { x0, x1, x1, x0 }, new double[] { z0, z0, z1, z1 });
        sealed class Turm { public int x0, z0, x1, z1, y, top, sh; public readonly List<(int x0, int z0, int x1, int z1, int y0, int y1, bool eight)> st = new(); public Pen Side(Pen g, int s) => Face(g, x0, z0, x1, z1, s); }
        Turm Keep(double cx, double cz, double w, double d, int y, double stone, string tiers, char ridge = 'x', int door = 0, int fish = -1, double eaves = 1)
        {
            int wv = Even(w), dv = Even(d), x0 = X(cx) - wv / 2, z0 = X(cz) - dv / 2; return KeepAt(x0, z0, x0 + wv, z0 + dv, y, B(stone * stoneK), tiers, ridge, door, fish, eaves);
        }
        Turm KeepAt(int x0, int z0, int x1, int z1, int y, int sh, string tiers, char ridge = 'x', int door = 0, int fish = -1, double eaves = 1)
        {
            var t = Tiers(tiers); int wv = x1 - x0, dv = z1 - z0, y0 = y + sh, wt = Q < 2 ? U : V(16, 8, 2, 1); var k = new Turm { x0 = x0, z0 = z0, x1 = x1, z1 = z1, y = y0, sh = sh }; int fishy = fish >= 0 ? fish : ornament;
            int ov = B(ovK * eaves), lip = V(5, 3, 1, 0); if (sh > 0) { var r = Box0(x0 - lip, z0 - lip, x1 + lip, z1 + lip); Foot(r, y, y0, U + lip, leanK); Floor0(r, y0); if (inside && Q < 2 && sh > B(2.4)) r.Fill(g, y, y + V(4, 2, 1, 1), U + lip, 9999, P); } var g0 = g;
            int seen = y0; for (int i = 0; i < t.Length; i++)
            {
                var q = t[i]; bool end = i == t.Length - 1; int h = B(q.h * highK), y1 = y0 + h, a0 = x0, b0 = z0, a1 = x1, b1 = z1, vis = seen, style = q.wall > 0 && walls == 0 ? q.wall : wall0, fw = q.win > 0 && winK == 0 ? q.win : win0; bool eight = q.eight; k.st.Add((a0, b0, a1, b1, y0, y1, eight));
                g.Box(a0 + (eight ? wt : 0), y0, b0 + (eight ? wt : 0), a1 - (eight ? wt : 0), y1, b1 - (eight ? wt : 0), 0); if (eight) Achteck(a0, b0, a1, b1, y0, y1, wt, style); else Wand(a0, b0, a1, b1, y0, y1, wt, style, vis); if (q.rail && i > 0) { int yb = Max(y0, seen); Balkon(a0, b0, a1, b1, yb); vis = yb + V(3, 2, 1, 0); }
                if (i > 0) g.Box(a0, y0 - V(4, 2, 1, 1), b0, a1, y0, b1, W);
                int inn = end ? 0 : B(q.inn * size), eo = end ? (int)Round(ov * 1.05) : ov, nn = a1 - a0, mm = b1 - b0; double pt = pitch; if (!q.blind) { int vv = vis, yy1 = y1, st0 = style, i0 = i; var gg = g; late.Add(() => { var was = g; g = gg; Fenster(a0, b0, a1, b1, vv, yy1, wt, fw, st0, i0, eight); g = was; }); }
                if (end) { bool ax = ridge == 'x'; int gi = eo + B(0.15); if (eight) Hip8(a0, b0, a1, b1, y1, eo, pt); else Irimoya(ax ? g.At(a0, 0, b0) : g.At(a0, 0, b1, 1), ax ? nn : mm, ax ? mm : nn, y1, eo, pt * 1.4, gi, fishy); Gables(q.gab, a0, b0, a1, b1, y1, eo, Min(nn, mm) / 2, 99999, pt * 1.4, Min(nn, mm) / 2 + eo, 0.34); }
                else if (q.great != 0) { bool ax = q.great == 'x'; Irimoya(ax ? g.At(a0, 0, b0) : g.At(a0, 0, b1, 1), ax ? nn : mm, ax ? mm : nn, y1, eo, pt * 1.25, eo + B(0.15), 0); Gables(q.gab, a0, b0, a1, b1, y1, eo, inn, y1 + B((t[i + 1].h + (i + 2 < t.Length ? t[i + 2].h * 0.6 : 0)) * highK), pt * 1.25, Min(nn, mm) / 2 + eo, 0.34); seen = y1 + V(8, 4, 2, 1); }
                else { Skirt(a0, b0, a1, b1, y1, eo, inn, pt); seen = y1 + V(8, 4, 2, 1) + (int)Round(Sag(eo + inn, eo + inn, pt, 0.3) - Sag(eo, eo + inn, pt, 0.3)); Gables(q.gab, a0, b0, a1, b1, y1, eo, inn, y1 + (int)(B(t[i + 1].h * highK) - ov * pt * 0.7), pt, eo + inn, 0.3); }
                x0 += inn; z0 += inn; x1 -= inn; z1 -= inn; if (x1 - x0 < V(48, 24, 10, 5) || z1 - z0 < V(48, 24, 10, 5)) { x0 -= inn / 2; z0 -= inn / 2; x1 += inn / 2; z1 += inn / 2; } y0 = y1;
            }
            k.top = y0; if (door > 0) { int s = door - 1; var gg = g; late.Add(() => { var was = g; g = gg; var f = k.Side(g, s); int len = s % 2 == 0 ? wv : dv; if (sh > B(2.6)) Portal(f, len, y, B(2.4), B(2.4), sh, lip); else { if (sh > 0) Stufen(f, len, B(3), y, y + sh, (int)(sh * leanK) + lip); Tuer(f, len, y + sh, B(2), B(2.3), wt); } g = was; }); }
            if (inside && Q < 2) { var gg = g; rooms.Add(() => { var was = g; g = gg; Innen(k, y, wt); g = was; }); } return k;
        }
        void Gables(string s, int x0, int z0, int x1, int z1, int y, int ov, int back, int upTo, double pt, int far, double bend)
        {
            if (s == "" || gables == 1) return; foreach (var one in s.Split('+')) { int side = one[0] - '0', n = 1; while (char.IsLetter(one[n])) n++; string kinds = one.Substring(1, n - 1); double wide = Num(one.Substring(n)); var w = Face(g, x0, z0, x1, z1, side); int len = side % 2 == 0 ? x1 - x0 : z1 - z0, wv = Min(B(wide * size), len / kinds.Length), front = V(9, 5, 2, 1), zf = front - ov, yb = y + V(8, 4, 2, 1) + (int)Round(Sag(front, far, pt, bend) - Sag(ov, far, pt, bend)); for (int i = 0; i < kinds.Length; i++) Hafu(w, len * (2 * i + 1) / kinds.Length, wv, yb, zf, back, kinds[i] == 'K' ? 2 : 1, upTo - yb - V(8, 4, 2, 1)); }
        }
        // ---- walls ----
        void Wand(int x0, int z0, int x1, int z1, int y0, int y1, int t, int style, int seen)
        {
            int yb = style == 2 ? seen + Max(V(8, 4, 2, 1), (int)((y1 - ovK * U * pitch - seen) * 0.5)) : style == 3 ? y1 - Max(V(12, 6, 1, 1), (int)((y1 - seen) * 0.16)) : y0; byte body = style == 6 ? Au : style == 4 ? W : L; Shell(g, x0, z0, x1, z1, y0, y1 + V(6, 3, 1, 1), t, body);
            for (int s = 0; s < 4; s++) Verkleiden(Face(g, x0, z0, x1, z1, s), s % 2 == 0 ? x1 - x0 : z1 - z0, y0, y1, yb, seen, style);
        }
        void Verkleiden(Pen w, int n, int y0, int y1, int yb, int seen, int style)
        {
            if (style == 2 || style == 3)
            {
                w.Box(0, y0, 0, n, yb, V(3, 2, 1, 1), K); if (Q < 2) { int lap = V(6, 4, 0, 0), b = V(2, 1, 0, 0), m = Max(2, n / U); for (int y = seen; y < yb; y += lap) w.Box(-1, y + 1, -1, n + 1, Min(yb, y + lap), 0, K); for (int i = 0; i <= m; i++) { int x = i * (n - b) / m; w.Box(x, seen, -V(2, 1, 0, 0) - (Q == 0 ? 0 : 1), x + b, yb, 0, K2); } w.Box(-1, yb, -V(3, 2, 0, 0), n + 1, yb + V(3, 2, 0, 0), 0, K2); }
            }
            if (style > 3) { byte p = style == 5 ? C : style == 6 ? K : W2; int b = V(6, 3, 1, 1), m = Max(2, (int)Round(n / (2.0 * U))), o = V(2, 1, 0, 0); for (int i = 0; i <= m; i++) { int x = i * (n - b) / m; w.Box(x, y0, -o, x + b, y1, 1, p); } if (Q < 3) foreach (int y in new[] { seen + V(2, 1, 0, 0), (seen + y1) / 2 + V(10, 5, 2, 1), y1 - V(8, 4, 1, 1) }) w.Box(0, y, -o, n, y + V(5, 3, 1, 1), 1, p); }
            if (style < 3 && Q == 0) { w.Box(-1, y1 - 14, -1, n + 1, y1 - 11, 0, L); w.Box(-2, y1 - 11, -2, n + 2, y1, 0, L); }
        }
        void Achteck(int x0, int z0, int x1, int z1, int y0, int y1, int t, int style)
        {
            var r = Acht(x0, z0, x1, z1); byte p = style == 5 ? C : style == 6 ? K : W2; r.Fill(g, y0, y1 + V(6, 3, 1, 1), 0, t, style == 6 ? Au : style == 3 ? K : L); int b = V(7, 4, 1, 1); r.Each(-V(2, 1, 0, 0), 1, (x, z, k, s) => { double q = r.Corner(s); int e = Edge0(r, s); double u = s - r.From[e]; if (q < b || Q < 3 && Abs(u - r.Ln[e] / 2) < b / 2.0 && r.Ln[e] > B(3)) g.Box(x, y0, z, x + 1, y1, z + 1, p); else foreach (int y in new[] { y0 + (y1 - y0) / 3, y1 - V(8, 4, 1, 1) }) if (Q < 3) g.Box(x, y, z, x + 1, y + V(5, 3, 1, 1), z + 1, p); });
        }
        static Ring Acht(int x0, int z0, int x1, int z1) { double cx = (x1 - x0) * 0.29, cz = (z1 - z0) * 0.29; return new Ring(80, new[] { x0 + cx, x1 - cx, x1, x1, x1 - cx, x0 + cx, x0, x0 }, new[] { z0, z0, z0 + cz, z1 - cz, z1, z1, z1 - cz, z0 + cz }); }
        void Hip8(int x0, int z0, int x1, int z1, int y, int ov, double pt) { var r = Acht(x0, z0, x1, z1); int half = r.Core + ov, th = V(8, 4, 2, 1); double b0 = Sag(ov, half, pt, 0.34); r.Each(-ov, 9999, (x, z, k, s) => { int e = k + ov, t = y + th + (int)Round(Sag(e, half, pt, 0.34) - b0), n = e > 0 ? y + th + (int)Round(Sag(e - 1, half, pt, 0.34) - b0) : t; bool hip = r.Corner(s) < V(4, 2, 1, 1); g.Box(x, Min(t - th, n - 1), z, x + 1, t + (hip ? V(6, 3, 1, 1) : Rib((int)(2 * s))), z + 1, hip ? R2 : R); }); }
        void Balkon(int x0, int z0, int x1, int z1, int y)
        {
            int o = V(15, 8, 3, 2), t = V(4, 2, 1, 1), h = V(17, 9, 3, 1), p = V(3, 2, 1, 1); byte m = railRed ? C : K == L ? W2 : K; Shell(g, x0 - o, z0 - o, x1 + o, z1 + o, y - t, y, o, W); if (Q < 3) for (int s = 0; s < 4; s++) { var w = Face(g, x0, z0, x1, z1, s); int n = s % 2 == 0 ? x1 - x0 : z1 - z0; w.Box(-o, y + h - p, -o, n + o, y + h, -o + p, m); if (Q < 2) w.Box(-o, y + h / 2 - 1, -o, n + o, y + h / 2 - 1 + V(2, 1, 0, 0), -o + V(2, 1, 0, 0), m); int c = Max(2, (n + 2 * o) / B(1.5)); for (int i = 0; i <= c; i++) { int x = -o + i * (n + 2 * o - p) / c; w.Box(x, y, -o, x + p, y + h + (i == 0 || i == c ? V(5, 3, 1, 1) : 0), -o + p, m); if (Q < 2 && (i == 0 || i == c)) w.Box(x, y + h + V(5, 3, 0, 0), -o, x + p, y + h + V(7, 4, 0, 0), -o + p, Au); } }
        }
        // ---- windows ----
        bool Leer(Pen w, int c2, int wd, int y0, int y1, int far) { for (int z = 1; z <= far; z += Max(1, far / 4)) foreach (int x in new[] { (c2 - wd) / 2, c2 / 2, (c2 + wd) / 2 - 1 }) foreach (int y in new[] { y0, (y0 + y1) / 2, y1 - 1 }) if (w.Get(x, y, -z) != 0) return false; return true; }
        void Fenster(int x0, int z0, int x1, int z1, int seen, int y1, int t, int kd, int style, int floor, bool eight)
        {
            if (style == 2) y1 = seen + Max(V(8, 4, 2, 1), (int)((y1 - ovK * U * pitch - seen) * 0.5)) + V(12, 6, 1, 0); int room = y1 - seen - V(14, 7, 1, 0); if (kd == 1 || room < V(14, 7, 2, 1)) return; int h = Min(room - V(6, 3, 1, 0), V(26, 13, 5, 2)), wd = V(22, 12, 5, 2); if (kd == 3) { h = Min(room - V(4, 2, 0, 0), V(34, 17, 6, 3)); wd = V(20, 11, 5, 2); } if (kd == 5) wd = V(44, 23, 9, 4); int y = seen + (room - h) / 2 + V(5, 3, 1, 0); if (h < V(9, 5, 2, 1)) return;
            for (int s = 0; s < 4; s++)
            {
                var w = Face(g, x0, z0, x1, z1, s); int len = s % 2 == 0 ? x1 - x0 : z1 - z0, a = eight ? (int)(len * 0.29) : 0, free = len - 2 * a, c = Max(1, (int)Round(free / (B(kd == 5 ? 4 : 2.9) + (double)V(4, 2, 0, 0)))); for (int i = 0; i < c; i++) { int c2 = 2 * a + (i < c - 1 - i ? free * (2 * i + 1) / c : i == c - 1 - i ? free : 2 * free - free * (2 * (c - 1 - i) + 1) / c); if (Leer(w, c2, wd, y, y + h * 3 / 4, B(0.8))) Fen(w, c2, y, wd, h, kd, t, style); }
                if (floor == 0 && Q < 3 && !eight) for (int i = 1; i < c; i++) { int c2 = (int)(free * 2.0 * i / c); if (Leer(w, c2, V(10, 5, 2, 0), y, y + V(10, 5, 1, 0), B(0.8))) Scharte(w, c2, y - V(4, 2, 0, 0), i, t); }
            }
        }
        void Fen(Pen w, int c2, int y, int wd, int h, int kd, int t, int style)
        {
            if (((wd ^ c2) & 1) == 1) wd++; int x0 = (c2 - wd) / 2, deep = Q < 2 ? inside ? t : V(8, 4, 1, 1) : 1; byte fr = kd == 6 ? L : kd == 3 ? K : W2, bar = kd == 6 ? L : kd == 3 ? W2 : W, back = inside && Q < 2 ? (byte)0 : G; int f = V(2, 1, 0, 0);
            int Half(int i) { if (kd != 3) return wd; double v = (i + 0.5) / h; double q = v < 0.5 ? 1 - 0.1 * v : v < 0.82 ? 0.95 - Sq((v - 0.5) / 0.32) * 0.34 : 0.61 * (1 - (v - 0.82) / 0.2); int r = 2 * (int)Round(wd * q / 2) + (wd & 1); return Max(1 + (wd + 1) % 2, r); }
            for (int i = -f; i < h + f; i++) { int r = Half(Clamp(i, 0, h - 1)), a = (c2 - r) / 2; if (f > 0) { w.Box(a - f, y + i, -1, a + r + f, y + i + 1, V(4, 2, 0, 0), fr); if (Q == 0 && kd == 3) { w.Box(a - f, y + i, -2, a, y + i + 1, 0, fr); w.Box(a + r, y + i, -2, a + r + f, y + i + 1, 0, fr); } } if (i >= 0 && i < h) { w.Box(a, y + i, -1, a + r, y + i + 1, 0, 0); w.Box(a, y + i, 0, a + r, y + i + 1, deep, back); if (back == G && Q < 2) w.Box(a, y + i, 0, a + r, y + i + 1, V(4, 2, 0, 0), 0); } }
            int p = V(6, 3, 2, 9), bw = V(3, 1, 1, 0), z0 = V(3, 1, 0, 0), z1 = V(6, 2, 1, 0); if (kd != 4 && Q < 3) for (int x = 0; x < wd; x++) { int e = Min(x, wd - 1 - x); if (e % p < p - bw) continue; for (int i = 0; i < h; i++) { int r = Half(i); if (e >= (wd - r) / 2) w.Box(x0 + x, y + i, z0, x0 + x + 1, y + i + 1, z1, bar); } }
            if (kd == 4) { int far = V(14, 7, 2, 1); if (Q < 3) for (int j = 0; j <= far; j++) { int yy = y + h - (int)Round(j * 0.8); w.Box(x0 - f, yy - V(2, 1, 1, 1), -j - 1, x0 + wd + f, yy + V(1, 1, 0, 0), -j, style == 3 || style == 2 ? K : W); } else w.Box(x0, y + h, -1, x0 + wd, y + h + 1, 0, K); if (Q < 2) foreach (int x in new[] { x0 + 1, x0 + wd - 2 }) for (int j = 0; j <= far; j++) w.Set(x, y + (int)(j * (h - far * 0.8) / far), -j - 1, W2); }
        }
        void Scharte(Pen w, int c2, int y, int i, int t) { int n = V(8, 4, 1, 0), r = V(2, 1, 0, 0); if (((n ^ c2) & 1) == 1) n++; for (int yy = 0; yy < n; yy++) for (int x = 0; x < n; x++) { double u = Abs(x + 0.5 - n / 2.0), v = yy + 0.5; if (Q < 2 && (i % 3 == 0 ? u > (n - v) * 0.5 : i % 3 == 1 && Sqrt(u * u + Sq(v - n / 2.0)) > n / 2.0)) continue; w.Box((c2 - n) / 2 + x, y + yy, 0, (c2 - n) / 2 + x + 1, y + yy + 1, Q < 2 ? inside ? t : r + 2 : 1, inside && Q < 2 ? (byte)0 : G); } }
        // ---- doors, gates, walls, bridges ----
        void Leaves(Pen w, int x0, int x1, int y, int h, int z, bool open)
        {
            int t = V(4, 2, 1, 1), half = (x1 - x0) / 2; for (int s = 0; s < 2; s++) { void Bx(int a, int ya, int b, int yb, int o, byte m) { if (open) { int e = s == 0 ? x0 : x1 - t; w.Box(e - (o > 0 && s == 1 ? o : 0), ya, z + a, e + t + (o > 0 && s == 0 ? o : 0), yb, z + b, m); } else w.Box(s == 0 ? x0 + a : x1 - b, ya, z - o, s == 0 ? x0 + b : x1 - a, yb, z + t, m); } Bx(0, y, half, y + h, 0, W); if (Q < 2) { foreach (double q in new[] { 0.12, 0.45, 0.78 }) Bx(0, y + (int)(h * q), half, y + (int)(h * q) + V(4, 2, 0, 0), 1, B0); for (int a = V(3, 2, 0, 0); a < half; a += V(9, 6, 0, 0)) Bx(a, y, a + V(2, 1, 0, 0), y + h, 1, B0); } }
        }
        void Tuer(Pen w, int c2, int y, int wd, int h, int t)
        {
            if (((wd ^ c2) & 1) == 1) wd++; int x0 = (c2 - wd) / 2, x1 = x0 + wd, p = V(5, 3, 1, 1), o = V(3, 2, 1, 1); w.Box(x0 - p, y, -B(1.4), x1 + p, y + h, 0, 0); w.Box(x0 - p, y, -o, x1 + p, y + h + p, V(4, 2, 1, 1), W2); w.Box(x0, y, -o, x1, y + h, inside || Q > 1 ? t : V(8, 4, 1, 1), 0); if (Q > 1 || !inside) w.Box(x0, y, V(5, 3, 1, 1) - 1, x1, y + h, V(8, 4, 1, 1), Q > 2 ? G : W); else Leaves(w, x0, x1, y, h, V(6, 3, 0, 0), doors == 0); if (Q < 3) Vordach(w, x0 - p - V(6, 3, 1, 1), x1 + p + V(6, 3, 1, 1), y + h + p, V(18, 9, 3, 2));
        }
        void Vordach(Pen w, int x0, int x1, int y, int far) { for (int z = -far; z < 0; z++) for (int x = x0; x < x1; x++) { int e = z + far, t = y + V(3, 2, 1, 1) + (int)(e * 0.55), n = y + V(3, 2, 1, 1) + (int)(Max(0, e - 1) * 0.55); int a2 = 2 * x + 1 - x0 - x1; bool end = Min(x - x0, x1 - 1 - x) < V(3, 2, 0, 0); w.Box(x, Min(t - V(4, 2, 1, 1), n - 1), z, x + 1, t + (end ? V(3, 2, 0, 0) : Rib(a2)), z + 1, end ? R2 : R); } }
        void Portal(Pen w, int c2, int y, int wd, int h, int sh, int lip)
        {
            if (((wd ^ c2) & 1) == 1) wd++; int far = lip + (int)Round(sh * leanK), x0 = (c2 - wd) / 2, x1 = x0 + wd, p = V(9, 5, 2, 1), fr = -far - V(3, 2, 1, 1), up = V(11, 6, 2, 1); w.Box(x0 - p, y, fr, x1 + p, y + h + up, -lip + U, S4); w.Box(x0 - p - V(6, 3, 1, 1), y + h, fr - V(2, 1, 0, 0), x1 + p + V(6, 3, 1, 1), y + h + up, fr + V(12, 6, 2, 1), W2); foreach (int x in new[] { x0 - p, x1 }) w.Box(x, y, fr - V(1, 1, 0, 0), x + p, y + h, fr + V(12, 6, 2, 1), W2); w.Box(x0, y, fr - V(1, 1, 0, 0), x1, y + h, inside && Q < 2 ? U + lip : fr + V(26, 13, 3, 2), 0); if (inside && Q < 2) Leaves(w, x0, x1, y, h, fr + V(13, 7, 0, 0), doors == 0); else w.Box(x0, y, fr + V(12, 6, 2, 1), x1, y + h, fr + V(16, 8, 3, 2), W);
        }
        void Stufen(Pen w, int c2, int wd, int ya, int yb, int o)
        {
            if (((wd ^ c2) & 1) == 1) wd++; int rise = V(8, 4, 1, 1), run = V(8, 4, 1, 1), n = Max(1, (int)Round((yb - ya) / (double)rise)), x0 = (c2 - wd) / 2, x1 = x0 + wd, ch = V(8, 4, 1, 1), up = V(6, 3, 1, 0); w.Box(x0, ya, -o, x1, yb, 0, P); for (int i = 0; i < n; i++) { int top = yb - (yb - ya) * (i + 1) / (n + 1) , z = -o - i * run; w.Box(x0, ya, z - run, x1, top, z, P); foreach (int x in new[] { x0 - ch, x1 }) w.Box(x, ya, z - run, x + ch, top + up + V(4, 2, 0, 0), z, (i & 1) == 0 ? S : S2); } foreach (int x in new[] { x0 - ch, x1 }) w.Box(x, ya, -o, x + ch, yb + up, 0, S4);
        }
        void Sattel(Pen p, int x0, int z0, int x1, int z1, int y, double pt, bool ends)
        {
            int half = (z1 - z0) / 2, th = V(6, 3, 1, 1), tl = V(3, 2, 1, 1); int F(int e) => y + th + (int)Round(Sag(e, half, pt, 0.3)); for (int z = z0; z < z1; z++) { int e = Min(z - z0, z1 - 1 - z), t = F(e), n = e > 0 ? F(e - 1) : t, lo = Min(t - th, n - 1); for (int x = x0; x < x1; x++) { int en = Min(x - x0, x1 - 1 - x); bool edge = ends && en < V(4, 2, 0, 0); p.Box(x, lo, z, x + 1, t + (edge ? V(3, 2, 0, 0) : Rib(2 * x + 1 - x0 - x1)), z + 1, edge ? R2 : R); if (ends && en < V(3, 2, 1, 0)) p.Box(x, lo - V(4, 2, 0, 0), z, x + 1, t - tl, z + 1, T); } }
            int w = V(6, 4, 2, 2) + ((z0 + z1) & 1), c = (z0 + z1 - w) / 2; p.Box(x0 - V(2, 1, 0, 0), F(half - 1) - 2, c, x1 + V(2, 1, 0, 0), F(half - 1) + V(8, 4, 1, 1), c + w, R2);
        }
        void Hei(Ring r, int y, Func<double, double, double, bool> skip)
        {
            int back = V(6, 3, 1, 0), t = V(8, 4, 2, 1), h = B(2.1 * heiK), st = V(7, 4, 1, 1), ro = V(9, 5, 1, 1), mid2 = 2 * back + t, yb = wall0 == 1 || wall0 > 4 ? y + st : y + st + (int)((h - st) * 0.55); byte low = wall0 == 1 || wall0 > 4 ? L : wall0 == 4 ? W : K;
            r.Each(back - ro, back + t + ro, (x, z, k, s) =>
            {
                if (skip(x + 0.5, z + 0.5, s)) return; if (k >= back && k < back + t) { g.Box(x, y, z, x + 1, y + st, z + 1, S4); g.Box(x, y + st, z, x + 1, y + h, z + 1, L); if (yb > y + st) g.Box(x, y + st, z, x + 1, yb, z + 1, low); int e = Edge0(r, s); double u = s - r.From[e], one = B(2.6), f = u / one; int i = (int)Floor(f); double v = (f - i - 0.5) * one; int n = V(9, 5, 1, 0); if (Q < 3 && Abs(v) < n / 2.0 && r.Corner(s) > U) for (int yy = 0; yy < n; yy++) { double q = yy + 0.5; if (Q < 2 && (i % 3 == 0 ? Abs(v) > (n - q) * 0.5 : i % 3 == 1 && Sqrt(v * v + Sq(q - n / 2.0)) > n / 2.0)) continue; g.Set(x, y + B(1.15) + yy, z, Q < 2 ? (byte)0 : k == back ? G : L); } }
                int d2 = Abs(2 * k + 1 - mid2), e2 = t + 2 * ro - d2, top = y + h + V(3, 2, 1, 1) + (int)(e2 / 2 * 0.62), ne = y + h + V(3, 2, 1, 1) + (int)(Max(0, e2 / 2 - 1) * 0.62), lo = Min(top - V(4, 2, 1, 1), ne - 1); if (k >= back && k < back + t) g.Box(x, y + h, z, x + 1, lo, z + 1, L); g.Box(x, lo, z, x + 1, top + (d2 < V(6, 4, 2, 2) ? V(5, 3, 1, 0) : Q < 2 && (int)Floor(s) % V(8, 4, 3, 1) < V(4, 2, 1, 1) ? V(2, 1, 1, 0) : 0), z + 1, d2 < V(6, 4, 2, 2) ? R2 : R);
                if (Q < 2 && k == back + t && r.On(s, V(5, 3, 0, 0), B(2.4), out _, out _)) g.Box(x, y, z, x + 1, y + h, z + 1, W2);
            });
        }
        Turm Tormon(Pen w, int c2, int y, double wide, double flank, double deep, string tiers, int fish)
        {
            var was = g; g = w; int way = Even(wide), fl = B(flank * size), dp = Even(deep), sg = B(3.3), m = c2 / 2, x0 = m - way / 2 - fl, x1 = m + way / 2 + fl, p = V(14, 7, 3, 1); g.Box(x0, y, 0, x1, y + sg + B(1), dp, 0); foreach (int s in new[] { 0, 1 }) { var r = Box0(s == 0 ? x0 : m + way / 2 + p, 0, s == 0 ? m - way / 2 - p : x1, dp); Foot(r, y, y + sg, 9999, 0.08); }
            foreach (int s in new[] { 0, 1 }) { int a = s == 0 ? m - way / 2 - p : m + way / 2; g.Box(a, y, -V(4, 2, 1, 0), a + p, y + sg, p, W2); g.Box(a, y, dp - p, a + p, y + sg, dp, W2); g.Box(s == 0 ? a : a + p - V(4, 2, 1, 1), y, p, s == 0 ? a + V(4, 2, 1, 1) : a + p, y + sg, dp - p, W); if (Q < 2) foreach (double q in new[] { 0.2, 1.4, 2.4 }) g.Box(a - 1, y + B(q), -V(5, 3, 0, 0), a + p + 1, y + B(q) + V(3, 2, 0, 0), p + 1, B0); }
            int lt = V(12, 6, 2, 1); foreach (int z in new[] { -V(4, 2, 1, 0), dp - p }) g.Box(m - way / 2 - p, y + sg - lt, z, m + way / 2 + p, y + sg, z + p, W2); g.Box(m - way / 2 - p, y + sg - V(3, 2, 1, 1), 0, m + way / 2 + p, y + sg, dp, W2); if (Q < 3 || doors == 1) { if (doors < 2) Leaves(g, m - way / 2, m + way / 2, y, sg - lt, p, doors == 0); }
            int o = V(6, 3, 1, 0); g.Box(x0 - o, y + sg, -o, x1 + o, y + sg + V(6, 3, 1, 1), dp + o, W2); if (Q < 2) for (int x = x0; x < x1; x += U) g.Box(x + V(5, 3, 0, 0), y + sg - V(5, 3, 0, 0), -o - V(3, 2, 0, 0), x + V(11, 6, 0, 0), y + sg, 0, W2); var k = KeepAt(x0, 0, x1, dp, y + sg + V(6, 3, 1, 1), 0, tiers, 'x', 0, fish); foreach (int s in new[] { -1, 1 }) Nobori(m + s * (way / 2 + B(1.2)), dp + B(2), y); g = was; return k;
        }
        void Korai(Pen w, int c2, int y, double wide)
        {
            int way = Even(wide), m = c2 / 2, p = V(12, 6, 2, 1), h = B(3), lt = V(10, 5, 2, 1), o = B(1.2), dz = V(20, 10, 4, 2); foreach (int s in new[] { 0, 1 }) { int a = s == 0 ? m - way / 2 - p : m + way / 2; w.Box(a, y, 0, a + p, y + h, p, W2); w.Box(a + V(2, 1, 0, 0), y, B(1.6), a + p - V(2, 1, 0, 0), y + h - V(16, 8, 2, 1), B(1.6) + V(8, 4, 1, 1), W2); if (Q < 3) Sattel(w.At(a + p / 2 + (s == 0 ? 0 : 0), 0, p, 1), 0 - B(1.5), -V(12, 6, 2, 1), 0, V(12, 6, 2, 1), y + h - V(16, 8, 2, 1), 0.6, true); }
            w.Box(m - way / 2 - p - V(6, 3, 1, 0), y + h - lt, 0, m + way / 2 + p + V(6, 3, 1, 0), y + h, p, W2); if (doors < 2 && Q < 3) Leaves(w, m - way / 2, m + way / 2, y, h - lt - V(4, 2, 0, 0), p / 2, doors == 0); Sattel(w, m - way / 2 - p - o, p / 2 - dz, m + way / 2 + p + o, p / 2 + dz, y + h, 0.62, true); var was = g; g = w; foreach (int s in new[] { -1, 1 }) Nobori(m + s * (way / 2 + B(2)), B(3), y); g = was;
        }
        void Bruecke(Pen w, int c2, double wide, int y, int len, int low)
        {
            int wd = Even(wide), m = c2 / 2, x0 = m - wd / 2, x1 = m + wd / 2, t = V(5, 3, 1, 1), p = V(5, 3, 1, 1), rh = V(16, 8, 3, 1); byte rail = railRed ? C : W2; double arch = Min(B(1), len * 0.06); int Up(int z) => (int)Round(arch * (1 - Sq(2 * (z + 0.5) / len - 1))); int bay = Max(1, (int)Round(len / (3.0 * U)));
            for (int z = 0; z < len; z++) { int yy = y + Up(z); w.Box(x0, yy - t, -z - 1, x1, yy, -z, W); if (Q < 2 && z % V(8, 4, 1, 1) == 0) w.Box(x0, yy - 1, -z - 1, x1, yy, -z, W2); if (Q < 3) foreach (int x in new[] { x0, x1 - p }) { w.Box(x, yy + rh - V(4, 2, 1, 1), -z - 1, x + p, yy + rh, -z, rail); if (Q < 2) w.Box(x + 1, yy + rh / 2 - 1, -z - 1, x + p - 1, yy + rh / 2 + 1, -z, rail); } }
            for (int i = 0; i <= bay; i++) { int z = Min(len - p, i * len / bay), yy = y + Up(z); foreach (int x in new[] { x0, x1 - p }) { w.Box(x, i > 0 && i < bay ? low : yy - t, -z - p, x + p, yy + rh + V(4, 2, 1, 1), -z, rail); if (Q < 3) w.Box(x, yy + rh + V(4, 2, 1, 1), -z - p, x + p, yy + rh + V(8, 4, 2, 1), -z, Au); } if (i > 0 && i < bay) w.Box(x0, yy - t - V(5, 3, 1, 1), -z - p, x1, yy - t, -z, W2); }
        }
        void Graben(int x0, int z0, int x1, int z1, int far, int top)
        {
            int b = B(1), fl = V(4, 2, 1, 1), wl = Max(fl + 1, top - B(1.4)); x0 -= far; z0 -= far; x1 += far; z1 += far; for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) { if (g.Get(x, 0, z) == 0) g.Set(x, 0, z, S3); for (int y = 1; y < fl; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, S3); for (int y = wl - V(2, 1, 1, 1); y < wl; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, Wa); if (Q < 2) for (int y = fl; y < wl - V(2, 1, 1, 1); y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, Wa); }
            var r = Box0(x0 - b, z0 - b, x1 + b, z1 + b); r.Each(0, b, (x, z, k, s) => { for (int y = 0; y < top; y += V(8, 4, 2, 1)) g.Box(x, y, z, x + 1, Min(top, y + V(8, 4, 2, 1)), z + 1, y + V(8, 4, 2, 1) >= top ? S4 : Block(r, s, y, out _)); });
        }
        void Nobori(int x, int z, int y) { if (!banners) return; int h = B(5), wd = V(12, 6, 3, 1), p = V(2, 1, 1, 1), fh = B(3.6); g.Box(x, y, z, x + p, y + h, z + p, W2); g.Box(x + p, y + h - fh, z, x + p + wd, y + h - V(2, 1, 0, 0), z + Max(1, p / 2), C); g.Box(x, y + h - V(3, 2, 1, 1), z, x + p + wd, y + h - V(1, 1, 0, 0), z + p, W2); if (Q < 3) { int r = V(4, 2, 1, 0); for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) { double d = Sqrt(i * i + j * j); if (d <= r + 0.3 && (Q > 0 || d > 2.2 || d < 1.2)) g.Box(x + p + wd / 2 + i, y + h - fh + fh * 3 / 4 + j, z, x + p + wd / 2 + i + 1, y + h - fh + fh * 3 / 4 + j + 1, z + Max(1, p / 2), L); } } }
        // ---- inside ----
        bool Free(Pen w, int x0, int x1, int z0, int z1, int y, int h) { int st = V(4, 2, 1, 1); for (int x = x0; x < x1 + st; x += st) for (int z = z0; z < z1 + st; z += st) { int xx = Min(x, x1 - 1), zz = Min(z, z1 - 1); if (w.Get(xx, y - 1, zz) == 0) return false; for (int i = V(2, 1, 0, 0); i < h; i += st) if (w.Get(xx, y + i, zz) != 0) return false; } return true; }
        void Innen(Turm k, int y, int wt)
        {
            int ft = V(4, 2, 1, 1), n = k.st.Count; if (k.sh > B(2.4)) { var c = k.st[0]; Boden(c.x0 + wt, c.z0 + wt, c.x1 - wt, c.z1 - wt, y, c.y0, k.sh > B(6) ? 2 : 1, 1); }
            if (k.sh > 0) { var c = k.st[0]; for (int x = c.x0 + wt; x < c.x1 - wt; x++) for (int z = c.z0 + wt; z < c.z1 - wt; z++) if (g.Get(x, c.y0 - 1, z) == P) g.Box(x, c.y0 - V(4, 2, 1, 1), z, x + 1, c.y0, z + 1, W); }
            for (int i = 0; i < n; i++) { var c = k.st[i]; var u = i + 1 < n ? k.st[i + 1] : c; int e = c.eight ? (int)((c.x1 - c.x0) * 0.12) : 0; Raum(c.x0 + wt + e, c.z0 + wt + e, c.x1 - wt - e, c.z1 - wt - e, c.y0, c.y1, i + 1 < n ? (u.x0 + wt, u.z0 + wt, u.x1 - wt, u.z1 - wt) : (0, 0, 0, 0), i, i == n - 1); }
        }
        void Boden(int x0, int z0, int x1, int z1, int ya, int yb, int m, int side) { for (int i = 0; i < m; i++) { int a = ya + (yb - ya) * i / m, b = ya + (yb - ya) * (i + 1) / m; if (i > 0) g.Box(x0, a - V(4, 2, 1, 1), z0, x1, a, z1, W); Treppe(x0, z0, x1, z1, a, b, i + side); } for (int i = 0; i < m; i++) Entlang(x0, z0, x1, z1, ya + (yb - ya) * i / m, ya + (yb - ya) * (i + 1) / m, "FCF", i); }
        void Raum(int x0, int z0, int x1, int z1, int y, int y1, (int x0, int z0, int x1, int z1) up, int i, bool top)
        {
            bool stairs = up.x1 > up.x0; if (stairs) Treppe(up.x0, up.z0, up.x1, up.z1, y, y1, i); int p = V(8, 4, 1, 1), bh = V(10, 5, 1, 1), m = Max(1, (int)Round((x1 - x0) / (4.0 * U))), l = Max(1, (int)Round((z1 - z0) / (4.0 * U)));
            for (int a = 1; a < m; a++) { int x = x0 + a * (x1 - x0) / m - p / 2; for (int b = 1; b < l; b++) { int z = z0 + b * (z1 - z0) / l - p / 2; if (Free(g, x - 2, x + p + 2, z - 2, z + p + 2, y, B(2))) g.Box(x, y, z, x + p, y1 - V(4, 2, 1, 1), z + p, W2); } for (int z = z0; z < z1; z++) for (int x2 = x; x2 < x + p; x2++) if (g.Get(x2, y1, z) != 0 && g.Get(x2, y1 - V(4, 2, 1, 1) - bh, z) == 0) g.Box(x2, y1 - V(4, 2, 1, 1) - bh, z, x2 + 1, y1 - V(4, 2, 1, 1), z + 1, W2); }
            if (i > 0) Matten(x0 + U, z0 + U, x1 - U, z1 - U, y); Entlang(x0, z0, x1, z1, y, y1, top ? "KBTL" : i == 0 ? "CFRS" : i % 2 == 1 ? "RYGC" : "LUTB", i); int cx = (x0 + x1) / 2, cz = (z0 + z1) / 2; if (Free(g, cx - B(1), cx + B(1), cz - B(1), cz + B(1), y + (i > 0 ? 1 : 0), U)) { if (i % 2 == 0) Tisch0(g, cx, cz, y + (i > 0 ? 1 : 0)); else Trommel(g, cx, cz, y + (i > 0 ? 1 : 0)); }
        }
        void Matten(int x0, int z0, int x1, int z1, int y) { for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) { if (g.Get(x, y - 1, z) == 0 || g.Get(x, y, z) != 0) continue; int a = x - x0, b = z - z0, r = b / U, o = (r & 1) * U, u = (a + o) % (2 * U), v = b % U; bool edge = Q < 2 && (v < V(1, 1, 0, 0) || u < V(1, 0, 0, 0)); g.Set(x, y, z, edge ? K : Ht); } }
        void Treppe(int x0, int z0, int x1, int z1, int ya, int yb, int turn)
        {
            bool ax = x1 - x0 >= z1 - z0; var p = ax ? (turn & 1) == 0 ? g.At(x0, 0, z0, 0) : g.At(x1, 0, z1, 2) : (turn & 1) == 0 ? g.At(x0, 0, z1, 1) : g.At(x1, 0, z0, 3); int len = ax ? x1 - x0 : z1 - z0, rise = V(8, 4, 1, 1), n = (yb - ya) / rise, run = Min(V(8, 4, 1, 1), Max(1, (len - U / 2) / Max(1, n))), wd = B(1.2), ft = V(4, 2, 1, 1), bw = V(10, 5, 1, 1);
            for (int i = 0; i < n; i++) { int top = ya + (i + 1) * rise, x = (i + 1) * run; if (i == n - 1) top = yb; p.Box(x - run, Max(ya, top - rise - V(6, 3, 1, 1)), 0, x, top - V(3, 2, 1, 1), wd, W2); p.Box(x - run, top - V(3, 2, 1, 1), 0, x, top, wd, W); if (yb - top < B(2.5)) p.Box(x - run, yb - ft - bw, 0, x, yb, wd, 0); if (yb - top < B(2.5)) { p.Box(x - run, Max(ya, top - rise - V(6, 3, 1, 1)), 0, x, top - V(3, 2, 1, 1), wd, W2); p.Box(x - run, top - V(3, 2, 1, 1), 0, x, top, wd, W); } }
        }
        void Entlang(int x0, int z0, int x1, int z1, int y, int y1, string set, int i) { int m = i * 3 + seed; for (int s = 0; s < 4; s++) { var w = Face(g, x0, z0, x1, z1, s); int len = s % 2 == 0 ? x1 - x0 : z1 - z0; for (int c = B(1.6); c < len - B(1.2); c += B(2.6)) Ding(w, c, y, y1 - y, set[(m++ % set.Length + set.Length) % set.Length]); } }
        void Ding(Pen w, int c, int y, int h, char k)
        {
            int p = V(2, 1, 1, 1), d = B(k == 'U' ? 1.9 : k == 'T' ? 1.6 : k == 'F' ? 0.95 : 0.6), hw = B(k == 'T' || k == 'B' || k == 'K' ? 1.05 : k == 'L' || k == 'Y' ? 0.45 : k == 'U' ? 0.55 : 0.85), hh = B(k == 'R' || k == 'S' || k == 'G' || k == 'Y' || k == 'K' ? 2 : 1.2); if (!Free(w, c - hw, c + hw, V(2, 1, 0, 0), d + B(0.35), y, hh)) return; bool wall = true; foreach (double q in new[] { 0.6, 1.4 }) foreach (int e in new[] { -hw + 1, 0, hw - 1 }) wall &= w.Get(c + e, y + B(q), -1) != 0; if (!wall && "RSGK".IndexOf(k) >= 0) return; w.Box(c - hw, y, 0, c + hw, y + 1, d, 0);
            switch (k)
            {
                case 'C': w.Box(c - hw, y, p, c + hw, y + V(11, 6, 1, 1), d, W); w.Box(c - hw - 1, y + V(9, 5, 1, 1), p - 1, c + hw + 1, y + V(12, 7, 2, 1), d + 1, W2); foreach (int x in new[] { c - hw + V(4, 2, 0, 0), c + hw - V(6, 3, 0, 0) }) w.Box(x, y, d, x + p, y + V(9, 5, 1, 1), d + 1, B0); break;
                case 'S': foreach (int x in new[] { c - hw, c + hw - p }) w.Box(x, y, 0, x + p, y + hh, d, W2); for (int i = 0; i < 4; i++) { int yy = y + p + i * (hh - p) / 4; w.Box(c - hw, yy, 0, c + hw, yy + p, d, W); for (int x = c - hw + 2 * p; x < c + hw - 2 * p; x += V(5, 3, 1, 1)) if (Hash01(x, i, seed) < 0.7) w.Box(x, yy + p, p, x + V(3, 2, 1, 1), yy + p + V(4, 2, 1, 1), p + V(3, 2, 1, 1), Hash01(x, i, 5) < 0.5 ? S4 : Hash01(x, i, 6) < 0.5 ? C : K); } break;
                case 'F': for (int i = 0; i < 2; i++) { int x = c + (i == 0 ? -1 : 1) * V(7, 4, 1, 1), z = V(8, 4, 1, 1), bh = V(13, 7, 2, 1); Drum(w, x, z, y, y + bh, V(6, 3, 1, 1) + 0.3, 0, 0, Ht); foreach (int yy in new[] { bh / 5, bh / 2, bh * 4 / 5 }) Drum(w, x, z, y + yy, y + yy + 1, V(6, 3, 1, 1) + 1, 0, 0, K); w.Box(x - V(3, 2, 0, 0), y + bh / 3, V(8, 4, 1, 1) + V(6, 3, 1, 1), x + V(3, 2, 0, 0), y + bh * 3 / 4, V(8, 4, 1, 1) + V(7, 4, 1, 1), L); } break;
                case 'R': foreach (double q in new[] { 0.45, 1.35 }) w.Box(c - hw, y + B(q), 0, c + hw, y + B(q) + p, V(4, 2, 1, 1), W2); for (int x = c - hw + p; x < c + hw - p; x += V(5, 3, 1, 1)) { w.Box(x, y, p, x + 1, y + B(1.75), p + 1, C); w.Box(x, y + B(1.75), p, x + 1, y + B(1.98), p + 1, B0); } break;
                case 'G': foreach (double q in new[] { 0.3, 1.1 }) w.Box(c - hw, y + B(q), 0, c + hw, y + B(q) + p, V(5, 3, 1, 1), W2); for (int x = c - hw + p; x < c + hw - p; x += V(5, 3, 1, 1)) { w.Box(x, y + B(0.1), p, x + p, y + B(0.65), p + p, W); w.Box(x, y + B(0.6), p, x + 1, y + B(1.7), p + 1, B0); } break;
                case 'Y': { int b = V(9, 5, 1, 1); w.Box(c - hw, y, p, c + hw, y + b, d, W2); int t = V(4, 2, 1, 1); w.Box(c - t, y + b, V(4, 2, 0, 0), c + t, y + b + V(9, 5, 1, 1), V(8, 4, 1, 1), K); for (int i = 0; i < V(9, 5, 1, 1); i += V(3, 2, 1, 1)) w.Box(c - t, y + b + i, V(4, 2, 0, 0) - 1, c + t, y + b + i + 1, V(9, 5, 1, 1), C); foreach (int s in new[] { -1, 1 }) w.Box(s < 0 ? c - t - V(2, 1, 0, 0) : c + t, y + b + V(4, 2, 0, 0), V(4, 2, 0, 0), s < 0 ? c - t : c + t + V(2, 1, 0, 0), y + b + V(9, 5, 1, 1), V(8, 4, 1, 1), C); int hy = y + b + V(10, 5, 1, 1); w.Box(c - p, hy - 1, V(5, 2, 0, 0), c + p, hy + V(3, 2, 1, 1), V(7, 4, 1, 1), K); w.Box(c - p - 1, hy + V(3, 2, 0, 0), V(4, 1, 0, 0), c + p + 1, hy + V(6, 3, 1, 1), V(8, 4, 1, 1), B0); if (Q == 0) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) w.Set(c + (s < 0 ? -2 - i / 2 : 1 + i / 2), hy + 5 + i, 8, Au); break; }
                case 'B': { int fold = V(6, 3, 1, 1), bh = V(20, 10, 2, 1); for (int x = -hw; x < hw; x++) { int i = (x + hw) / fold, u = (x + hw) % fold, z = V(6, 3, 0, 0) + ((i & 1) == 0 ? u : fold - 1 - u) / 2; bool edge = u == 0 || u == fold - 1; w.Box(c + x, y, z, c + x + 1, y + bh, z + 1, edge ? K : Au); if (!edge) w.Box(c + x, y + bh / 2 + (int)(Sin(x * 0.5) * V(3, 1, 0, 0)), z, c + x + 1, y + bh / 2 + V(3, 2, 1, 1) + (int)(Sin(x * 0.5) * V(3, 1, 0, 0)), z + 1, Hash01(x / 3, 2, seed) < 0.5 ? Gn : W2); w.Box(c + x, y + bh, z, c + x + 1, y + bh + 1, z + 1, K); } break; }
                case 'K': w.Box(c - hw, y, 0, c + hw, y + V(4, 2, 1, 1), d, W2); w.Box(c - V(5, 3, 1, 1), y + B(0.6), 0, c + V(5, 3, 1, 1), y + B(1.8), 1, L); w.Box(c - V(3, 1, 0, 0), y + B(0.8), 1, c + V(3, 1, 0, 0), y + B(1.6), 2, C); w.Box(c - V(6, 3, 1, 1), y + B(1.8), 0, c + V(6, 3, 1, 1), y + B(1.8) + p, p + 1, W2); w.Box(c + hw - V(6, 3, 1, 1), y + V(4, 2, 1, 1), V(3, 1, 0, 0), c + hw - V(2, 1, 0, 0), y + V(9, 5, 2, 1), V(7, 3, 1, 1), S4); break;
                case 'T': Tisch0(w, c, B(0.85), y); break;
                case 'L': Lampe(w, c, V(6, 3, 0, 0), y); break;
                case 'U': w.Box(c - hw, y, p, c + hw, y + V(3, 2, 1, 1), d, L); w.Box(c - hw, y + V(3, 2, 1, 1), B(0.6), c + hw, y + V(5, 3, 1, 1), d, C); w.Box(c - V(4, 2, 1, 1), y + V(3, 2, 1, 1), p + 1, c + V(4, 2, 1, 1), y + V(6, 3, 1, 1), p + V(6, 3, 1, 1), K); break;
            }
        }
        void Tisch0(Pen w, int cx, int cz, int y) { int a = V(10, 5, 1, 1), b = V(7, 4, 1, 1), h = V(7, 4, 1, 1), p = V(2, 1, 1, 1); w.Box(cx - a, y + h - p, cz - b, cx + a, y + h, cz + b, W2); foreach (int x in new[] { cx - a, cx + a - p }) foreach (int z in new[] { cz - b, cz + b - p }) w.Box(x, y, z, x + p, y + h - p, z + p, W2); foreach (int s in new[] { -1, 1 }) { int x = cx + s * (a + V(6, 3, 1, 1)); w.Box(x - V(4, 2, 1, 1), y, cz - V(4, 2, 1, 1), x + V(4, 2, 1, 1), y + p, cz + V(4, 2, 1, 1), C); w.Box(cx + s * V(5, 2, 0, 0), y + h, cz, cx + s * V(5, 2, 0, 0) + p, y + h + p, cz + p, S4); } w.Box(cx - 1, y + h, cz - 1, cx + p, y + h + V(4, 2, 1, 1), cz + p, K); }
        void Lampe(Pen w, int cx, int z, int y) { int r = V(4, 2, 1, 1), h = V(15, 8, 1, 1); w.Box(cx - r, y, z, cx + r, y + 1, z + 2 * r, K); w.Box(cx - r + 1, y + V(4, 2, 0, 0), z + 1, cx + r - 1, y + h - 1, z + 2 * r - 1, Mat(g, "YellowGlass")); foreach (int x in new[] { cx - r, cx + r - 1 }) foreach (int zz in new[] { z, z + 2 * r - 1 }) w.Box(x, y, zz, x + 1, y + h, zz + 1, K); foreach (int yy in new[] { y + V(3, 1, 0, 0), y + h - 1 }) Shell(w, cx - r, z, cx + r, z + 2 * r, yy, yy + 1, 1, K); }
        void Trommel(Pen w, int cx, int cz, int y) { double r = V(10, 5, 1, 1); int l = V(8, 4, 1, 1), cy = y + V(15, 8, 2, 1); for (int x = (int)-r - 1; x <= r; x++) for (int v = (int)-r - 1; v <= r; v++) { double d = Sqrt(Sq(x + 0.5) + Sq(v + 0.5)); if (d > r) continue; w.Box(cx + x, cy + v, cz - l, cx + x + 1, cy + v + 1, cz + l, d > r - V(2, 1, 0, 0) ? C : W); w.Box(cx + x, cy + v, cz - l - 1, cx + x + 1, cy + v + 1, cz - l, d < V(3, 1, 0, 0) ? K : L); w.Box(cx + x, cy + v, cz + l, cx + x + 1, cy + v + 1, cz + l + 1, d < V(3, 1, 0, 0) ? K : L); } foreach (int s in new[] { -1, 1 }) w.Box(cx + (s < 0 ? -(int)r - 1 : (int)r - V(3, 2, 1, 1)), y, cz - V(4, 2, 1, 1), cx + (s < 0 ? -(int)r + V(3, 2, 1, 1) : (int)r + 1), cy - V(4, 2, 1, 1), cz + V(4, 2, 1, 1), W2); w.Box(cx - (int)r, y, cz - V(3, 1, 1, 1), cx + (int)r, y + V(4, 2, 1, 1), cz + V(3, 1, 1, 1), W2); }
        void Hill()
        {
            int c = U, st = V(8, 4, 2, 1), th = V(14, 7, 2, 1); double x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9; int most = 0; foreach (var w in yards) { most = Max(most, w.gy); foreach (double v in w.px) { x0 = Min(x0, v); x1 = Max(x1, v); } foreach (double v in w.pz) { z0 = Min(z0, v); z1 = Max(z1, v); } } foreach (var f in feet) { x0 = Min(x0, f.x - f.r); x1 = Max(x1, f.x + f.r); z0 = Min(z0, f.z - f.r); z1 = Max(z1, f.z + f.r); }
            int far = (int)(most / cliff * 1.9) + B(4), ax = (int)Floor((x0 - far) / c) * c, az = (int)Floor((z0 - far) / c) * c, nx = (int)((x1 + far - ax) / c) + 2, nz = (int)((z1 + far - az) / c) + 2; var h = new int[nx, nz]; var court = new bool[nx, nz]; for (int i = 1; i < nx - 1; i++) for (int j = 1; j < nz - 1; j++)
                {
                    double x = ax + (i + 0.5) * c, z = az + (j + 0.5) * c, best = -1; int within = -1; double soft = 0.5 + 1.1 * Wave(i / 7.0, j / 7.0, 41), ledge = Wave(i / 3.5, j / 3.5, 43); double Down(double d, int y) { d -= U * (0.7 + 0.8 * ledge); if (d <= 0) return y; double q = d * cliff * soft / U, k = Floor(q / 2.2), f = q / 2.2 - k; return y - (k + Pow(f, 0.45)) * 2.2 * U + (Hash01(i, j, seed) - 0.62) * U * Min(1.6, d / U); }
                    foreach (var w in yards) { double d = w.r.Out(x, z); if (d <= 0) within = Max(within, w.gy); else best = Max(best, Down(d, w.gy)); } foreach (var f in feet) { double d = Sqrt(Sq(x - f.x) + Sq(z - f.z)) - f.r * 1.15; if (d < B(8)) best = Max(best, Down(Max(0, d), f.gy)); } h[i, j] = within >= 0 ? within : Max(0, (int)Floor(best / st) * st); court[i, j] = within >= 0;
                }
            for (int e = 0; e < 2; e++) for (int i = 1; i < nx - 1; i++) for (int j = 1; j < nz - 1; j++) if (h[i, j] > 0) { int m = 0; for (int p = -1; p < 2; p++) for (int q = -1; q < 2; q++) if (h[i + p, j + q] > 0) m++; if (m < 5) h[i, j] = 0; }
            for (int i = 1; i < nx - 1; i++) for (int j = 1; j < nz - 1; j++) { int y = h[i, j], lo = y, xx = ax + i * c, zz = az + j * c, pt = V(2, 1, 1, 1); if (y <= 0) continue; for (int p = -1; p < 2; p++) for (int q = -1; q < 2; q++) lo = Min(lo, h[i + p, j + q]); for (int yy = Max(0, lo == y ? y - V(5, 3, 1, 1) : lo - th); yy < y;) { int e = Min(y, (yy / U + 1) * U); double q = Wave(i / 2.1 + yy / (double)B(3), j / 2.1, 44) * 0.7 + Hash01(i, j, yy / U) * 0.3; Fels(xx, yy, zz, xx + c, e, zz + c, q < 0.36 ? Rk2 : q > 0.66 ? Rk3 : Rk); yy = e; } }
        }
        void Lake() { double x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9; foreach (var f in feet) { x0 = Min(x0, f.x - f.r); x1 = Max(x1, f.x + f.r); z0 = Min(z0, f.z - f.r); z1 = Max(z1, f.z + f.r); } double cx = (x0 + x1) / 2, cz = (z0 + z1) / 2, rx = (x1 - x0) / 2 + B(7), rz = (z1 - z0) / 2 + B(7); int h = V(3, 2, 1, 1), c = V(4, 2, 1, 1); for (int x = (int)Floor((cx - rx) / c) * c; x < cx + rx; x += c) for (int z = (int)Floor((cz - rz) / c) * c; z < cz + rz; z += c) { double q = Sqrt(Sq((x - cx) / rx) + Sq((z - cz) / rz)); if (q > 0.9 + 0.1 * Wave(x / (double)B(3), z / (double)B(3), 51)) continue; for (int i = 0; i < c; i++) for (int j = 0; j < c; j++) for (int y = 0; y < h; y++) if (g.Get(x + i, y, z + j) == 0) g.Set(x + i, y, z + j, Wa); } }
        void Hollow() { var s = home.S; var cut = new List<(int, int, int)>(); s.Visit((x, y, z, c) => { for (int d = 1; d < 3; d++) if (s.Get(x - d, y, z) == 0 || s.Get(x + d, y, z) == 0 || s.Get(x, y - d, z) == 0 || s.Get(x, y + d, z) == 0 || s.Get(x, y, z - d) == 0 || s.Get(x, y, z + d) == 0) return; cut.Add((x, y, z)); }); foreach (var (x, y, z) in cut) s.Set(x, y, z, 0); }
        void Crumbs(int most)
        {
            if (!home.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; int nx = x1 - x0 + 3, ny = y1 - y0 + 3, nz = z1 - z0 + 3; if ((long)nx * ny * nz > int.MaxValue) return; var s = home.S; var big = new System.Collections.BitArray(nx * ny * nz); var seen = new HashSet<int>(); var line = new List<int>(); var gone = new List<int>(); s.Visit((x, y, z, c) =>
            {
                int i0 = ((x - x0 + 1) * ny + y - y0 + 1) * nz + z - z0 + 1; if (big[i0] || seen.Contains(i0)) return; line.Clear(); line.Add(i0); var here = new HashSet<int> { i0 }; bool ok = false; for (int k = 0; k < line.Count && !ok; k++) { int i = line[k], zz = i % nz, yy = i / nz % ny, xx = i / nz / ny; if (yy == 1) { ok = true; break; } for (int a0 = -1; a0 < 2 && !ok; a0++) for (int b0 = -1; b0 < 2 && !ok; b0++) for (int c0 = -1; c0 < 2; c0++) { int j = ((xx + a0) * ny + yy + b0) * nz + zz + c0; if (big[j]) { ok = true; break; } if (here.Contains(j) || s.Get(xx + a0 - 1 + x0, yy + b0 - 1 + y0, zz + c0 - 1 + z0) == 0) continue; here.Add(j); line.Add(j); if (line.Count > most) { ok = true; break; } } }
                if (ok) foreach (int i in line) big[i] = true; else foreach (int i in line) { seen.Add(i); gone.Add(i); }
            });
            foreach (int i in gone) s.Set(i / nz / ny - 1 + x0, i / nz % ny - 1 + y0, i % nz - 1 + z0, 0);
        }
        double Wave(double x, double z, int s0) { double gx = Floor(x), gz = Floor(z), fx = x - gx, fz = z - gz; fx = fx * fx * (3 - 2 * fx); fz = fz * fz * (3 - 2 * fz); double A(int i, int j) => Hash01((int)gx + i, (int)gz + j, s0 + seed * 7); return (A(0, 0) * (1 - fx) + A(1, 0) * fx) * (1 - fz) + (A(0, 1) * (1 - fx) + A(1, 1) * fx) * fz; }
        static readonly string[] Kin0 = { "Granite GraniteBricks GraniteAged GraniteCobble", "Andesite AndesiteBricks AndesiteCobble", "Chalk ChalkBricks ChalkCobble", "Limestone LimeBricks LimeCobble LimeAged", "Mudbrick LimeCobble ClayCobble", "Rammed LimeCobble LimeAged", "Sandstone SandBricks SandCobble", "Claystone ClayBricks ClayCobble Conglomerate", "Basalt BasaltBricks BasaltCobble", "Shale ShaleBricks Slate", "Phyllite PhylliteBricks PhylliteCobble", "Bauxite BauxiteBricks", "RedBrick OrangeBrick BrownBrick", "TanBrick BrownBrick", "BlackBrick Clinker", "Larch Birch", "Oak Walnut", "Pine Oak", "Walnut Ebony", "Suevite GraniteCobble Granite", "Aged Ebony", "Plaster ChalkCobble LimeCobble", "DaubLight DaubTan", "DaubYellow DaubTan", "DaubPink DaubOrange", "WhiteMarble Chalk ChalkBricks", "Travertine LimeCobble Limestone" };
        static string Kin(string id, int k) { foreach (var f in Kin0) { var q = f.Split(' '); int i = Array.IndexOf(q, id); if (i >= 0) return q[(i + 1 + k % (q.Length - 1)) % q.Length]; } return id; }
        void Fels(int x0, int y0, int z0, int x1, int y1, int z1, byte c) { for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) for (int y = y0; y < y1; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, c); }
    }
}
