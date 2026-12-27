using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CityWallGenerator : IShapeGenerator
{
    public string Name => "CityWall";
    public string DisplayName => Lang.L("City walls and gates", "Городские стены и ворота");
    public string Description => Lang.L(
        "Walls, towers and gates of sixteen towns: Obergrad, Carcassonne, York, Rothenburg, the Holstentor of Lübeck, the barbican of Kraków, Tallinn, a Russian kremlin, Ávila, Constantinople, Nuremberg, Dubrovnik, a brick gate of the north, Xi'an, a star fort, a wooden ostrog. As a gate with walls, a stretch of wall, a corner, one tower or a whole ring round a town. Towers, roofs, battlements, wooden galleries, wall walks, loopholes, barbican, moat and bridge, banners and ruins can be changed. Materials are real blocks of the game.",
        "Стены, башни и ворота шестнадцати городов: Оберград, Каркассон, Йорк, Ротенбург, Хольстентор в Любеке, барбакан Кракова, Таллин, русский кремль, Авила, Константинополь, Нюрнберг, Дубровник, северные кирпичные ворота, Сиань, звёздная крепость, деревянный острог. Можно сделать ворота со стенами, кусок стены, угол, одну башню или целое кольцо вокруг города. Меняются башни, крыши, зубцы, деревянные галереи, боевой ход, бойницы, барбакан, ров с мостом, знамёна и разрушенность. Материалы — настоящие блоки игры.");

    static readonly string[] Kinds = {
        "Obergrad|Obergrad: slots over the gate, horned towers|Оберград: щели над воротами, башни с «рогами»", "Carcassonne|Carcassonne: beaked towers, witches' hats|Каркассон: башни-клювы, колпаки", "York|York: a bar with bartizans and a barbican|Йорк: ворота с башенками и барбаканом", "Rothenburg|Rothenburg: tall gate tower, roofed walk|Ротенбург: высокая башня, крытый ход", "Holstentor|Lübeck: the Holstentor|Любек: Хольстентор", "Krakow|Kraków: Florian's gate and round barbican|Краков: Флорианские ворота и круглый барбакан", "Tallinn|Tallinn: slender towers with red cones|Таллин: стройные башни под красными конусами", "Kremlin|Russian kremlin: swallowtails and tents|Русский кремль: «ласточкины хвосты» и шатры",
        "Avila|Ávila: close half-round towers|Авила: частые полукруглые башни", "Byzantium|Constantinople: stone with bands of brick|Константинополь: камень с поясами кирпича", "Nuremberg|Nuremberg: huge round towers|Нюрнберг: огромные круглые башни", "Dubrovnik|Dubrovnik: sloping walls, crowned tower|Дубровник: наклонные стены, башня с короной", "Brick|Brick gate of the north|Северные кирпичные ворота", "Xian|Xi'an: gate with a pavilion|Сиань: ворота с павильоном", "Star|Star fort: portal, drawbridge, sentry boxes|Звёздная крепость: портал, подъёмный мост", "Ostrog|Wooden ostrog of logs|Деревянный острог из брёвен" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    static readonly string[] Plans = { "Auto|As the kind has it|Как у вида", "Gate|Gate with walls and towers|Ворота со стенами и башнями", "Wall|A stretch of wall|Кусок стены", "Corner|A corner|Угол", "Tower|One tower|Одна башня", "Only|Only the gate|Только ворота", "Town|A ring round a town|Кольцо вокруг города" };
    static readonly string[] Gates = { "Auto|As the kind has it|Как у вида", "House|Gatehouse with slots|Надвратная с щелями", "Twin|Between two towers|Между двух башен", "Tower|Through a tower|Сквозь башню", "Stages|Tower in stages|Ярусная башня", "Gabled|Two towers and a gable|Две башни и щипец", "Arch|Plain arch in the wall|Простая арка в стене", "High|High arch between towers|Высокая арка между башнями", "Hall|Pavilion on a platform|Павильон на платформе", "Portal|Portal with columns|Портал с колоннами" };
    static readonly string[] Shapes = { "Auto|As the kind has it|Как у вида", "Square|Square|Квадратные", "Round|Round|Круглые", "Half|Half-round|Полукруглые", "Octagon|Eight-sided|Восьмигранные", "Beak|Beaked|«Клювом»" };
    static readonly string[] Tops = { "Auto|As the kind has it|Как у вида", "Battle|Open, with battlements|Открытые, с зубцами", "Roof|Plain roof|Простая крыша", "Hat|Witch's hat|Острый колпак с изгибом", "Tent|High tent with a lookout|Шатёр с вышкой", "Bell|Bell roof with a lantern|Колокол с фонариком", "Turret|Platform with a turret|Площадка с башенкой", "Crown|Wide crown on corbels|Широкая корона на кронштейнах", "Drum|Low wide cone|Пологий широкий конус", "Hall|Pavilion|Павильон" };
    static readonly string[] Everys = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Ends|At the ends|По концам", "Few|Also between, far apart|И между ними, редко", "Many|Close together|Часто" };
    static readonly string[] Merlons0 = { "Auto|As the kind has it|Как у вида", "Flat|Plain|Простые", "Pointed|With pointed caps|С острыми шапками", "Swallow|Swallowtails|«Ласточкин хвост»", "Round|Round|Скруглённые", "Stepped|Stepped|Ступенчатые", "Pyramid|Pyramids|Пирамидками", "Slits|With slits|С прорезями", "Saddle|With little roofs|С крышечками", "Bullet|Tall and rounded|Высокие с круглым верхом", "Slope|Thick sloping parapet|Толстый скошенный бруствер" };
    static readonly string[] Unders = { "Auto|As the kind has it|Как у вида", "None|Nothing|Ничего", "Mould|A moulding|Карниз", "Arches|Little arches|Арочный поясок", "Brackets|Machicolation on brackets|Машикули на кронштейнах", "Slots|Long slots|Длинные щели" };
    static readonly string[] Hoards = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Towers|On the towers|На башнях", "All|On towers and walls|На башнях и стенах" };
    static readonly string[] Walks = { "Auto|As the kind has it|Как у вида", "Open|Open|Открытый", "Roofed|Under a roof|Под крышей" };
    static readonly string[] Loops0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Slits|Slits|Щели", "Cross|Crosses|Крестом", "Key|Keyholes|Замочной скважиной", "Guns|For cannons|Пушечные", "Windows|Small windows|Окошки" };
    static readonly string[] Faces = { "Auto|As the kind has it|Как у вида", "Plain|Plain|Гладкие", "Strips|With strips|С полосами", "Buttress|With buttresses|С контрфорсами", "Batter|Sloping foot|Скошенное подножие" };
    static readonly string[] Backs = { "Auto|As the kind has it|Как у вида", "Plain|Plain|Гладкая", "Arches|Row of arches|Ряд арок", "Gallery|Wooden gallery|Деревянная галерея" };
    static readonly string[] Skins = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Patches|Patches of kindred stone|Пятна родственного камня", "Bands|Bands of brick|Пояса кирпича", "Corners|Stones at the corners|Камни по углам", "Diamonds|Diamonds of dark brick|Ромбы тёмного кирпича", "Rustic|Rough blocks|Рустованные блоки", "Rows|Rows of dark brick|Ряды тёмного кирпича", "Logs|Logs|Брёвна", "Two|Stone below, brick above|Снизу камень, выше кирпич" };
    static readonly string[] Barbicans = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Court|Walled way|Коридор со стенами", "Round|Round fort|Круглая крепостца" };
    static readonly string[] YesNo = { "Auto|As the kind has it|Как у вида", "Yes|Yes|Да", "No|No|Нет" };
    static readonly string[] Bridges = { "Auto|As the kind has it|Как у вида", "None|No moat|Без рва", "Stone|Moat, stone bridge|Ров, каменный мост", "Draw|Moat, drawbridge|Ров, подъёмный мост" };
    static readonly string[] Doors = { "Open|Open|Распахнуты", "Closed|Closed|Закрыты", "None|No leaves|Без створок" };
    static readonly string[] Grates = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Raised|Raised|Поднята", "Half|Half down|Наполовину", "Down|Down|Опущена" };
    static readonly string[] Insides = { "Stairs|Floors, stairs|Этажи и лестницы", "Empty|Empty|Пусто" };
    const string Stones = "Auto Claystone ClayBricks Sandstone SandBricks Limestone LimeBricks Chalk ChalkBricks ChalkCobble Granite GraniteBricks GraniteCobble GraniteAged Andesite AndesiteBricks AndesiteCobble Basalt BasaltBricks Shale ShaleBricks Slate Conglomerate Phyllite PhylliteBricks Bauxite BauxiteBricks Travertine WhiteMarble GreenMarble RedMarble RedBrick OrangeBrick TanBrick BrownBrick CreamBrick BlackBrick Clinker Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubAsh Oak Larch Pine Walnut Redwood Aged";
    const string Covers = "Auto TileGray TileRed TileOrange TileBrown TileBlack TileCream TileTan TileCopper Slate Shale Lead OldCopper Copper GreenMarble Aged Oak Larch Walnut";
    const string Woods = "Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Purpleheart Cypress Aged";
    const string Cloths = "Auto TileRed Purpleheart Plaster DaubYellow DaubOrange DaubGreen Andesite GreenMarble Shale RedGlass BlueGlass GreenGlass YellowGlass VioletGlass";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Menu("scale", "Scale", "Масштаб", Scales, 2), Menu("plan", "What to build", "Что построить", Plans), Slider("len", "Length of the walls, blocks (0: as the kind)", "Длина стен, блоков (0 — как у вида)", 0, 0, 40), Slider("wallh", "Height of the walls, blocks (0: as the kind)", "Высота стен, блоков (0 — как у вида)", 0, 0, 14), Slider("thick", "Thickness of the walls, blocks (0: as the kind)", "Толщина стен, блоков (0 — как у вида)", 0, 0, 6),
        Menu("gate", "Gate", "Ворота", Gates), Slider("way", "Width of the way, blocks (0: as the kind)", "Ширина проезда, блоков (0 — как у вида)", 0, 0, 5), Menu("doors", "Leaves of the gate", "Створки ворот", Doors), Menu("grate", "Portcullis", "Решётка", Grates), Menu("every", "Towers along the wall", "Башни вдоль стены", Everys), Menu("shape", "Shape of the towers", "Форма башен", Shapes), Slider("wide", "Width of the towers, %", "Ширина башен, %", 100, 60, 160), Slider("high", "Height of the towers, %", "Высота башен, %", 100, 60, 160), Menu("top", "Tops of the towers", "Верх башен", Tops),
        Menu("merlon", "Battlements", "Зубцы", Merlons0), Menu("under", "Under the battlements", "Под зубцами", Unders), Menu("hoard", "Wooden fighting gallery", "Деревянная боевая галерея", Hoards), Menu("walk", "Wall walk", "Боевой ход", Walks), Menu("loops", "Loopholes", "Бойницы", Loops0), Menu("face", "Outer side of the walls", "Наружная сторона стен", Faces), Menu("back", "Inner side of the walls", "Внутренняя сторона стен", Backs), Menu("skin", "Pattern of the stone", "Узор камня", Skins),
        Menu("barbican", "Barbican before the gate", "Барбакан перед воротами", Barbicans), Menu("outer", "Second, lower wall outside", "Вторая, низкая стена снаружи", YesNo), Menu("bridge", "Moat and bridge", "Ров и мост", Bridges), Menu("banners", "Banners", "Знамёна", YesNo), Menu("arms", "Coat of arms over the gate", "Герб над воротами", YesNo), new ShapeParameter { Id = "text", Label = Lang.L("Words on banners and gate", "Надпись на знамёнах и воротах"), Type = ParameterType.TextInput, Placeholder = Lang.L("name of the town", "название города"), Default = "" }, Slider("ruin", "Ruined, %", "Разрушенность, %", 0, 0, 100), Slider("seed", "Another random pick", "Другой случайный вариант", 1, 1, 99), Menu("street", "Paved road", "Мощёная дорога", YesNo), Menu("inside", "Inside the towers", "Внутри башен", Insides),
        Menu("wall", "Walls", "Стены", Some(Stones)), Menu("trim", "Trim", "Отделка", Some(Stones)), Menu("dark", "Second stone of the pattern", "Второй камень узора", Some(Stones)), Menu("cover", "Roofs", "Крыши", Some(Covers)), Menu("wood", "Wood", "Дерево", Some(Woods)), Menu("cloth", "Cloth", "Ткань", Some(Cloths)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new City(a, a.On("mirror") ? pen.Mirror() : pen).Build();
        pen.S.BlockAligned = a["scale"] == 0; GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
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
    // ---- towers and walls of any convex outline. k: how deep a voxel lies behind the face (0 the first one, less than 0 before it); s: its place along the face, which at the front (-z) runs to +x ----
    sealed class Ring
    {
        public readonly double[] Px, Pz, Dx, Dz, Ln, From; public readonly double Cx, Cz, R, Len; public readonly bool Disc, Open; public readonly int N, X, Z, W, D, Core; readonly int m, deep; readonly short[] K; readonly float[] S; 
        /// <summary>The flat or evenly bent stretches between two sharp corners.</summary>
        public readonly List<(double a, double b)> Runs = new List<(double, double)>();
        public readonly double TopX, TopZ;
        /// <summary>A round one.</summary>
        public Ring(int margin, double cx, double cz, double r) : this(margin, null, null, 0, cx, cz, r) { }
        /// <summary>With corners, the first of them a sharp one. wall over 0: one straight wall, so deep, open at both ends.</summary>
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
        /// <summary>The same outline, o voxels further out.</summary>
        public Ring Grow(double o)
        {
            if (Disc) return new Ring(m, Cx, Cz, R + o); if (Open) return new Ring(m, Px, new[] { Pz[0] - o, Pz[1] - o }, deep + (int)o); var x = new double[N]; var z = new double[N];
            for (int i = 0; i < N; i++) { int p = (i + N - 1) % N; double a = Dz[p], b = -Dx[p], c = Dz[i], d = -Dx[i], q = o / (1 + a * c + b * d); x[i] = Px[i] + q * (a + c); z[i] = Pz[i] + q * (b + d); } return new Ring(m, x, z);
        }
        public void Each(int from, int to, Action<int, int, int, double> act) { for (int i = 0; i < K.Length; i++) { int k = K[i]; if (k >= from && k < to) act(X + i % W, Z + i / W, k, S[i]); } }
        /// <summary>All that lies from..to (not including) deep, between two heights.</summary>
        public void Fill(Pen g, int y0, int y1, int from, int to, byte c)
        {
            if (y1 > y0) for (int z = 0; z < D; z++) for (int x = 0; x < W; x++) { int k = K[z * W + x]; if (k < from || k >= to) continue; int e = x + 1; while (e < W && (k = K[z * W + e]) >= from && k < to) e++; g.Box(X + x, y0, Z + z, X + e, y1, Z + z + 1, c); x = e; }
        }
        public int Deep(int x, int z) { x -= X; z -= Z; return x >= 0 && z >= 0 && x < W && z < D ? K[z * W + x] : -9999; }
        /// <summary>Where along the face one looks to this side: 0 the front, PI / 2 to +x, PI the back.</summary>
        public double At(double an) { if (Disc) return (an < 0 ? an + 2 * PI : an) * R; double best = -9, s = 0; for (int i = 0; i < N; i++) { double q = Dz[i] * Sin(an) + Dx[i] * Cos(an); if (q > best + 1e-6) { best = q; s = From[i] + Ln[i] / 2; } } return s; }
        /// <summary>How far the next sharp corner is.</summary>
        public double Corner(double s) { double q = 1e9; if (!Open) foreach (var (a, b) in Runs) if (s >= a - 1e-3 && s <= b + 1e-3) q = Min(q, Min(s - a, b - s)); return q; }
        /// <summary>Things in a row along the face, each wide voxels broad, about gap between two; one at every sharp corner. True: one of them is here. u: 0..1 across it or across the gap, i: its number.</summary>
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
        /// <summary>Lays an opening in the face; s0: its middle.</summary>
        public void Put(Pen g, double s0, int y0, Win o, int thick)
        {
            int n = o.step.Length, top = o.Top + n + 1, low = Max(o.sill, o.all || o.head == 9 ? n : 0); double ext = o.r + Max(n, o.sill > 0 ? o.sw : 0) + 1;
            Each(-o.so - 3, thick, (x, z, k, s) => { double u = s - s0; if (!Open) { if (u > Len / 2) u -= Len; else if (u < -Len / 2) u += Len; } if (Abs(u) > ext) return; for (int y = -low; y < top; y++) { int look = o.Look(u, y); if (look < 0) continue; int c = o.At(look, u, y, k, thick); if (c != 0) g.Set(x, y0 + y, z, c < 0 ? (byte)0 : (byte)c); } });
        }
    }

    // ---- a town wall. x along it, y up, z into the town: its outer face lies at z = 0, the way through the gate begins at x = 0 ----
    sealed class City
    {
        readonly Args a; Pen g; readonly Pen home; readonly int Q, U, sh, kind, seed; int look = 7, sign = 4, win = 6, t, fl, hn, yp, over, bw, props = 1; bool stained; double pitch = 1; Func<int, int> rows; string text; string[] u;
        byte S, S2, S3, S4, T, D, F, R, R2, K, K2, G, M, W, W2, P, B0, C, C2;
        /// <summary>The wall: its height, thickness and the level of its walk; gy: the level of the way; way: its width, hs: the spring of its arch.</summary>
        int wh, wt, len, top, gy, way, hs, head, gate, grate, every, shape, tn, above, tops, mer, un, hoard, walk, loops, face, back, skin, barb, outer, bridge, gshape, gn, gup, gtop, tun, plan, cut0, ruin; bool banners, arms, street, inside;
        int V(int f, int h, int q, int m) => g.V(f, h, q, m);
        int B(double b) => (int)Round(b * U);
        int Or(string id, int usual) => a[id] > 0 ? a[id] : usual;
        public City(Args a, Pen p) { this.a = a; g = home = p; Q = p.Q; U = p.U; sh = 4 - Q; kind = a["kind"]; seed = a["seed"]; }
        // What each kind has, numbers of menus count from 1: height, thickness, length of a wall, gate, width, head and spring of the way, portcullis, towers: where, shape, width, height over the walk, top; battlements, under them, wooden gallery, walk, loopholes, outer side, inner side, pattern,
        // barbican, outer wall, bridge, banners, arms, road; gate: shape, width and height of its towers, their tops; plan, sign on the tops, under the battlements of towers
        static readonly string[] Usual = {
            "8 3 9 1 3 1 3 2 2 1 6 3 1 2 2 1 1 2 2 1 2 1 2 1 1 2 1 1 8 1 1 1 4 2", "8 3 8 2 3 3 3 2 2 2 6 5 3 7 1 2 1 2 4 1 2 1 2 1 2 2 1 5 6 7 3 1 3 1", "6 2 8 3 3 2 3 2 2 3 5 2 1 1 2 1 1 3 1 2 2 2 2 1 2 1 1 1 7 6 1 1 4 2", "6 2 9 3 3 3 3 2 2 2 5 4 2 1 1 1 2 2 1 2 4 1 2 1 2 1 1 1 7 13 2 1 1 3",
            "5 2 6 5 3 2 3 2 2 2 5 3 2 1 3 1 1 5 1 1 7 1 2 1 2 1 1 2 9 8 2 5 3 3", "8 3 8 3 3 3 3 2 2 3 6 4 2 7 4 1 1 2 1 1 9 3 2 1 2 1 1 1 7 9 5 1 3 4", "8 2 9 2 3 2 3 2 2 3 6 4 2 1 1 1 2 2 1 2 2 1 2 1 2 2 1 2 5 5 2 1 1 3", "8 3 9 4 3 2 4 2 2 2 6 3 4 3 1 1 1 2 4 2 1 1 2 1 2 1 1 1 9 5 4 1 2 4",
            "9 3 14 7 3 2 4 1 4 3 5 1 1 6 1 1 1 1 1 1 2 1 2 1 2 2 1 3 6 3 1 1 4 1", "9 4 10 2 3 2 4 2 2 1 6 4 1 1 1 1 1 6 1 2 3 1 1 1 1 2 1 1 7 5 1 1 0 2", "7 3 9 6 3 2 3 2 2 2 10 6 8 10 2 1 2 5 1 1 6 1 1 2 2 1 1 1 7 3 2 1 1 2", "10 4 9 6 3 2 3 1 2 2 9 3 7 4 3 1 1 5 4 1 1 1 2 2 2 1 1 3 7 3 1 1 4 3",
            "6 2 8 4 3 3 3 2 2 3 5 3 2 5 3 1 1 2 1 1 5 1 2 1 2 1 1 1 8 7 1 1 1 3", "9 6 11 8 4 2 3 1 2 1 8 0 9 7 1 1 1 1 4 1 7 1 2 1 1 2 1 1 18 9 9 1 4 1", "6 5 10 9 3 7 3 1 2 5 11 0 6 10 2 1 1 5 4 1 4 1 2 3 2 1 1 1 9 4 2 1 3 2", "5 2 9 3 3 0 3 1 2 1 5 3 4 2 1 1 1 2 1 3 8 1 2 1 2 2 1 1 7 4 4 1 1 1" };
        static readonly string[] Blocks0 = {   // walls | trim | second stone | roofs | wood | cloth
            "GraniteBricks|Granite|GraniteAged|TileBrown|Oak|Plaster", "Limestone|SandBricks|Sandstone|Shale|Oak|TileRed", "ChalkBricks|Chalk|LimeBricks|Lead|Oak|TileRed", "LimeBricks|Sandstone|SandBricks|TileRed|Walnut|TileRed", "RedBrick|OrangeBrick|BlackBrick|Shale|Walnut|TileRed", "LimeBricks|Limestone|RedBrick|TileCopper|Walnut|TileRed", "LimeBricks|Limestone|Phyllite|TileRed|Oak|Andesite", "RedBrick|Chalk|BrownBrick|GreenMarble|Walnut|TileRed",
            "Granite|GraniteBricks|Conglomerate|TileOrange|Oak|TileRed", "Limestone|Chalk|RedBrick|TileOrange|Oak|Purpleheart", "ClayBricks|Sandstone|Claystone|TileBrown|Walnut|TileRed", "Travertine|Limestone|LimeBricks|TileOrange|Oak|TileRed", "RedBrick|Plaster|BlackBrick|TileRed|Walnut|Andesite", "GraniteBricks|Chalk|Andesite|TileGray|Acacia|TileRed", "RedBrick|Limestone|SandBricks|Slate|Walnut|Andesite", "Larch|Pine|Oak|Aged|Walnut|TileRed" };
        /// <summary>Stones that go well together: the patches in a wall are of its own family.</summary>
        static readonly string[] Kin0 = { "Granite GraniteBricks GraniteAged GraniteCobble", "Andesite AndesiteBricks AndesiteCobble", "Chalk ChalkBricks ChalkCobble", "Limestone LimeBricks Travertine", "Sandstone SandBricks", "Claystone ClayBricks Conglomerate", "Basalt BasaltBricks", "Shale ShaleBricks Slate", "Phyllite PhylliteBricks", "Bauxite BauxiteBricks", "RedBrick OrangeBrick BrownBrick", "TanBrick BrownBrick", "BlackBrick Clinker", "Larch Birch", "Pine Oak", "Oak Walnut", "DaubLight DaubTan", "DaubYellow DaubTan" };
        static string Kin(string id, int k) { foreach (var f in Kin0) { var q = f.Split(' '); int i = Array.IndexOf(q, id); if (i >= 0) return q[(i + 1 + k % (q.Length - 1)) % q.Length]; } return id; }
        bool covered;
        /// <summary>How high a place has to be emptied for a tower that ends at y: over the roofs of the walks as well.</summary>
        int Over(int y) => Max(y, covered ? top + B(7) : 0);
        void Setup()
        {
            u = Usual[kind].Split(' '); var b = Blocks0[kind].Split('|'); int N(int i) => int.Parse(u[i]); string Id(string menu, int i) => a.Text(menu) == "Auto" ? b[i] : a.Text(menu); double wide = a["wide"] / 100.0, hi = a["high"] / 100.0;
            S = Mat(g, Id("wall", 0)); S2 = Mat(g, Kin(Id("wall", 0), 0)); S4 = Mat(g, Kin(Id("wall", 0), 1)); T = Mat(g, Id("trim", 1)); D = Mat(g, Id("dark", 2)); S3 = D; R = R2 = K = K2 = Mat(g, Id("cover", 3)); W = Mat(g, Id("wood", 4)); W2 = Mat(g, Kin(Id("wood", 4), 0) == Id("wood", 4) ? "Oak" : Kin(Id("wood", 4), 0)); C = Mat(g, Id("cloth", 5)); C2 = Mat(g, Id("cloth", 5) == "Plaster" ? "Shale" : "Plaster"); F = S; Mate = D; Back = D;
            G = Mat(g, "SmokyGlass"); M = Mat(g, "Lead"); Sash = Mat(g, "Lead"); Shut = W; P = Mat(g, "GraniteCobble"); B0 = Mat(g, "Iron");
            plan = Or("plan", N(31)); wh = B(a["wallh"] > 0 ? Max(3, a["wallh"]) : N(0)); wt = B(a["thick"] > 0 ? Max(1, a["thick"]) : N(1)); len = B(a["len"] > 0 ? Max(3, a["len"]) : plan == 6 ? 12 : N(2)); gate = Or("gate", N(3)); way = B(a["way"] > 0 ? a["way"] : N(4)); head = N(5); hs = B(N(6)); grate = Or("grate", N(7)); every = Or("every", plan == 2 && a["plan"] == 2 ? 1 : N(8));
            shape = Or("shape", N(9)); tn = B(Max(3, Round(N(10) * wide))); above = B(Max(0, Round(N(11) * hi))); tops = Or("top", N(12)); mer = Or("merlon", N(13)); un = Or("under", N(14)); tun = Or("under", N(33)); hoard = Or("hoard", N(15)); walk = Or("walk", N(16)); loops = Or("loops", N(17)); face = Or("face", N(18)); back = Or("back", N(19)); skin = Or("skin", N(20)); barb = Or("barbican", N(21)); outer = Or("outer", N(22)); bridge = Or("bridge", N(23)); banners = Or("banners", N(24)) == 1; arms = Or("arms", N(25)) == 1; street = Or("street", N(26)) == 1; ruin = a["ruin"]; inside = a["inside"] == 0;
            gshape = Or("shape", N(27)); gn = B(Max(4, Round(N(28) * wide))); gup = B(Max(1, Round(N(29) * hi))); gtop = Or("top", N(30)); sign = N(32); gy = bridge > 1 ? B(3) : 0; top = gy + wh; text = a.Text("text"); if (text.Length > 0 && a["banners"] == 0) banners = true; open = true; tall = 1; hs = Max(B(2), Min(hs, wh - B(1) - Top(head, way) - V(16, 8, 4, 2))); cut0 = gy + (int)Round(wh * 0.5) / U * U;
            // a covered walk ends at towers higher than itself; an arch that does not fit under the walk gets flatter
            covered = walk == 2 || hoard == 3; if (covered) { above = Max(above, B(3)); gup = Max(gup, B(3)); } int Lid0() => gy + hs + Top(head, way) + V(14, 7, 3, 2); if (gate > 6) for (int i = 0; i < 2 && Lid0() > top - V(4, 2, 1, 1); i++) { head = i == 0 ? 1 : 0; hs = Max(B(2), Min(B(N(6)), wh - V(16, 8, 4, 2) - Top(head, way))); } else gup = Max(gup, (Lid0() + U - top + U - 1) / U * U);
            if (wh < B(4) && un > 3) un = 2; t = U; fl = gy; hn = top; yp = gy; over = V(6, 3, 1, 1); bw = U; rows = Rows(1.1, V(4, 2, 1, 1)); if (tn > B(12)) tn = B(12); if (wt > B(6)) wt = B(6);
        }
        // ---- outlines ----
        /// <summary>The outline of a tower n wide whose front lies at zf and whose back at zb. kind: 1 square, 2 round, 3 half-round, 4 eight-sided, 5 beaked.</summary>
        Ring Outline(int kd, int x0, int n, int zf, int zb)
        {
            int m = B(2.4); double cx = x0 + n / 2.0, r = n / 2.0; int x1 = x0 + n; if (kd == 2) return new Ring(m, cx, zf + r, r); if (kd == 4) { double c = n * 0.2929; int z1 = zf + n; return new Ring(m, new[] { x0 + c, x1 - c, x1, x1, x1 - c, x0 + c, x0, x0 }, new[] { zf, zf, zf + c, z1 - c, z1, z1, z1 - c, zf + c }); }
            if (kd < 3) return new Ring(m, new double[] { x0, x1, x1, x0 }, new double[] { zf, zf, zb, zb }); var px = new List<double> { x0 }; var pz = new List<double> { zb }; int seg = 12;
            if (kd == 3) for (int i = 0; i <= seg; i++) { double w = PI * i / seg; px.Add(cx - r * Cos(w)); pz.Add(zf + r - r * Sin(w)); }
            else if (kind == 14) { px.Add(x0); pz.Add(zf + n * 0.5); px.Add(cx); pz.Add(zf); px.Add(x1); pz.Add(zf + n * 0.5); }
            else { double nose = r * 1.45; for (int i = 0; i <= seg; i++) { double w = -1 + 2.0 * i / seg, q = Abs(w); px.Add(cx + r * w); pz.Add(zf + nose * (0.25 * q * q + 0.75 * (1 - Sqrt(Max(0, 1 - q * q))))); } }
            px.Add(x1); pz.Add(zb); return new Ring(m, px.ToArray(), pz.ToArray());
        }
        // ---- the stones ----
        int ca = int.MinValue, cb = int.MaxValue;
        /// <summary>The usual stone at a height: some walls are of stone below and of brick above.</summary>
        byte Stone(int y) => skin == 9 && y >= cut0 ? D : S;
        void Fill(Ring r, int y0, int y1, int from, int to, byte c) { if (ca == int.MinValue) { r.Fill(g, y0, y1, from, to, c); return; } if (y1 > y0) r.Each(from, to, (x, z, k, s) => { if (x >= ca && x < cb) g.Box(x, y0, z, x + 1, y1, z + 1, c); }); }
        /// <summary>A wall that follows an outline, from..to voxels behind its face, with the pattern of its stones.</summary>
        void Body(Ring r, int y0, int y1, int from, int to)
        {
            if (y1 <= y0) return; if (skin == 9 && cut0 > y0 && cut0 < y1) { Fill(r, y0, cut0, from, to, S); Fill(r, cut0, y1, from, to, D); if (Q < 3) Fill(r, cut0 - V(4, 2, 1, 1), cut0, from - V(2, 1, 0, 0), from + 1, T); } else Fill(r, y0, y1, from, to, Stone(y0)); bool In(int x) => x >= ca && x < cb;
            switch (skin)
            {
                case 2: r.Each(from, to, (x, z, k, s) => { if (In(x)) for (int b = y0 >> sh; b << sh < y1; b++) { double h = Hash01((x >> sh) * 3 + seed, b * 5 + 1, z >> sh); if (h < 0.24) g.Box(x, Max(y0, b << sh), z, x + 1, Min(y1, b + 1 << sh), z + 1, h < 0.055 ? S3 : h < 0.15 ? S2 : S4); } }); break;
                case 3: { int per = V(48, 24, 12, 6), bh = V(16, 8, 3, 2); for (int y = gy + V(32, 16, 8, 4) - 9 * per; y < y1; y += per) Fill(r, Max(y0, y), Min(y1, y + bh), from, to, D); break; }
                case 4: r.Each(from - V(1, 1, 0, 0), to, (x, z, k, s) => { double c = r.Corner(s); if (c < U && In(x)) for (int b = y0 >> sh; b << sh < y1; b++) if (c < ((b & 1) == 0 ? U : U / 2)) g.Box(x, Max(y0, b << sh), z, x + 1, Min(y1, b + 1 << sh), z + 1, T); }); break;
                case 5:
                    { int st = V(4, 2, 1, 1), m = V(16, 16, 12, 8); double f = r.Disc ? Max(1, Round(r.Len / (st * m))) * st * m / r.Len : 1; r.Each(from, Min(to, from + V(4, 2, 1, 1)), (x, z, k, s) => { if (!In(x)) return; int p = (int)Floor((s * f + (r.Disc || r.Open ? 0 : 0.01)) / st); for (int b = y0 / st; b * st < y1; b++) if ((p + b) % m == 0 || (p - b + 4096 * m) % m == 0) g.Box(x, Max(y0, b * st), z, x + 1, Min(y1, b * st + st), z + 1, D); }); break; }
                case 6:
                    if (Q > 1) { r.Each(from, Min(to, from + 1), (x, z, k, s) => { if (In(x)) for (int b = y0 / 2; b * 2 < y1; b++) if (Hash01((int)(s / 4 + (b & 1) * 0.5), b, 5 + (int)Floor(r.Cx)) < 0.3) g.Box(x, Max(y0, b * 2), z, x + 1, Min(y1, b * 2 + 2), z + 1, S4); }); break; }
                    { int ch = U / 2, l = U; r.Each(from, from + 1, (x, z, k, s) => { if (In(x)) for (int b = y0 / ch; b * ch < y1; b++) { double q = s + (b & 1) * l / 2; bool post = q - Floor(q / l) * l < 1; if (post) g.Box(x, Max(y0, b * ch), z, x + 1, Min(y1, b * ch + ch), z + 1, 0); else if (b * ch >= y0) g.Set(x, b * ch, z, 0); } }); break; }
                case 7: { int per = V(12, 6, 3, 3), bh = V(4, 2, 1, 1); for (int y = (y0 / per) * per; y < y1; y += per) if (y + bh > y0) Fill(r, Max(y0, y), Min(y1, y + bh), from, Min(to, from + V(4, 2, 1, 1)), D); break; }
                case 8: { int per = V(12, 6, 3, 2); for (int y = (y0 / per) * per; y < y1; y += per) { if (y < y0) continue; Fill(r, y, Min(y1, y + V(2, 1, 1, 1)), from, from + V(3, 2, 1, 1), W); if (Q < 2) Fill(r, y, Min(y1, y + 1), from, from + V(2, 1, 0, 0), 0); if (Q == 0) { Fill(r, y + 1, Min(y1, y + 2), from, from + 1, 0); Fill(r, y + per - 1, Min(y1, y + per), from, from + 1, 0); } } break; }
            }
        }
        // ---- what crowns a wall ----
        /// <summary>Carries the parapet out over the face of a wall; y: the walk. Gives how far it stands out. kind: 1 not at all, 2 a moulding, 3 little arches, 4 brackets with openings between them, 5 long slots.</summary>
        int Under0(Ring r, int y, int kd)
        {
            bool In(int x) => x >= ca && x < cb; if (kd > 3 && y - gy < B(4)) kd = 2; if (kd < 2) { if (Q < 3) Fill(r, y - V(4, 2, 1, 1), y, -V(2, 1, 1, 0), 0, T); return 0; }
            if (kd == 2) { var o2 = Outs("112234", "1122", "11", "1"); for (int i = 0; i < o2.Length; i++) Fill(r, y - o2.Length + i, y - o2.Length + i + 1, -o2[i], 0, T); return o2[^1]; }
            int o = kd == 3 ? V(5, 3, 1, 1) : kd == 4 ? V(12, 6, 2, 1) : V(9, 5, 2, 1), wide = kd == 3 ? V(4, 2, 1, 1) : kd == 4 ? V(7, 4, 2, 1) : V(6, 3, 1, 1), gap = kd == 3 ? V(10, 6, 3, 1) : kd == 4 ? V(11, 6, 2, 2) : V(8, 5, 2, 1), h = kd == 3 ? V(15, 8, 3, 2) : kd == 4 ? V(26, 13, 5, 2) : V(44, 22, 10, 5), arch = kd == 3 ? V(8, 4, 2, 1) : kd == 4 ? V(9, 5, 1, 1) : V(8, 4, 1, 1), lid = V(4, 2, 1, 1), pt = V(8, 4, 2, 1); byte c = kd == 5 ? S : T;
            r.Each(-o, 0, (x, z, k, s) =>
            {
                if (!In(x)) return; int d = -k; bool on = r.On(s, wide, gap, out double p, out _); if (on) { int low = kd == 3 ? h - (int)(Sq(d / (double)o) * (h - arch) * 0.9) : kd == 4 ? h - (d - 1) * 3 / o * (h / 3) : h - (int)Round((d - 1) / (double)o * V(12, 6, 3, 1)); g.Box(x, y - Max(lid, low), z, x + 1, y, z + 1, kd == 5 ? Stone(y) : T); return; }
                double v = Abs(2 * p - 1); int a0 = lid + (int)Round((arch - lid) * (1 - Sqrt(Max(0, 1 - v * v)))); if (kd == 4 && Q < 2 && d <= o - pt) return; g.Box(x, y - a0, z, x + 1, y, z + 1, kd == 5 ? Stone(y) : T);
            });
            return o;
        }
        /// <summary>The parapet and its merlons; y: the walk, o: how far its face stands before the wall. kind: see the menu.</summary>
        void Parapet0(Ring r, int y, int o, int kd)
        {
            int ph = V(16, 8, 4, 2), pt = V(8, 4, 2, 1); bool In(int x) => x >= ca && x < cb; if (kd == 10)
            {
                // a thick breastwork that falls to the outside, with openings for guns
                int th = V(22, 11, 5, 3), hh = V(24, 12, 6, 3), gw = V(9, 5, 2, 1); byte c0 = Stone(y); r.Each(-o, th - o, (x, z, k, s) => { if (!In(x)) return; int kk = k + o; int up = hh - (int)((th - kk) * V(9, 9, 10, 10) / 22.0); bool hole = !r.On(s, V(60, 30, 14, 7), gw + (th - kk) * V(4, 4, 4, 3) / 10, out _, out _); if (hole) up = Min(up, V(12, 6, 2, 1)); g.Box(x, y, z, x + 1, y + up, z + 1, c0); g.Box(x, y + up - V(3, 2, 1, 1), z, x + 1, y + up, z + 1, T); }); return;
            }
            Body(r, y, y + ph, -o, -o + pt); if (Q < 2) { Fill(r, y, y + V(3, 2, 0, 0), -o - V(2, 1, 0, 0), -o, T); Fill(r, y + ph - V(2, 1, 0, 0), y + ph, -o - 1, -o, T); }
            int mw = Pick0(kd, "16 8 4 2,14 7 3 3,20 10 5 3,16 8 4 3,28 14 7 3,16 8 4 2,28 13 7 3,18 9 4 2,14 7 3 2"), gap = Pick0(kd, "12 6 3 2,10 5 3 2,12 6 3 2,8 4 2 2,6 3 2 1,12 6 3 2,8 4 2 1,10 5 3 2,8 4 2 1"), h = Pick0(kd, "16 8 4 2,14 7 3 2,24 12 6 3,20 10 4 2,24 12 6 3,14 7 3 2,20 10 5 3,12 6 3 2,28 14 6 3"); int cap = V(2, 1, 1, kd == 3 || kd == 1 ? 0 : 0), yb = y + ph;
            r.Each(-o, -o + pt, (x, z, k, s) =>
            {
                if (!In(x) || !r.On(s, mw, gap, out double p, out _)) return; int kk = k + o, hh = h; double v = Abs(2 * p - 1); byte c = Stone(yb), tip = T; bool corner = !r.Disc && !r.Open && r.Corner(s) < mw - 0.01; if (corner && kd != 3) v = Min(1, r.Corner(s) / mw); int lid = cap;
                switch (kd)
                {
                    case 2: if (corner) { hh += V(12, 6, 3, 1); break; } hh += Q > 1 ? v < 0.4 ? V(0, 0, 2, 1) : 0 : v < 0.22 ? V(12, 6, 0, 0) : v < 0.6 ? V(7, 3, 0, 0) : V(1, 0, 0, 0); if (v >= 0.6 && Q < 2) lid = V(3, 2, 0, 0); if (Q < 2 && v < 0.6 && (kk < 1 || kk >= pt - 1)) hh = h; break;
                    case 3: hh = (int)Round(h * (0.6 + 0.4 * Pow(v, 1.15)) + 0.2); break;
                    case 4: case 9: hh = h - (int)Round((1 - Sqrt(Max(0, 1 - v * v))) * mw * 0.5); lid = V(3, 2, 1, 0); break;
                    case 5: hh = v < 0.36 ? h : v < 0.7 ? h * 2 / 3 : h / 3; break;
                    case 6: { double e = (1 - v) * mw / 2, f = Min(kk + 0.5, pt - 0.5 - kk) * mw / pt; hh = h + (int)Round(Min(e, f) * V(1, 1, 1, 0)); lid = V(3, 2, 2, 0); break; }
                    case 7: if (v * mw / 2 < V(2, 1, 1, 1) * 0.76 && (Q < 3 || r.Open || r.N == 4)) { int a0 = h / 5, b0 = h - Max(1, h / 4); g.Box(x, yb, z, x + 1, yb + a0, z + 1, c); g.Box(x, yb + b0, z, x + 1, yb + h, z + 1, cap > 0 && h - cap >= b0 ? T : c); return; } break;
                    case 8: hh = h + (int)Round(Min(kk + 1, pt - kk) * V(10, 10, 10, 0) / 10.0) - V(1, 1, 0, 0); lid = V(3, 2, 1, 1); tip = R; break;
                }
                g.Box(x, yb, z, x + 1, yb + hh, z + 1, c); if (lid > 0) g.Box(x, yb + hh - lid, z, x + 1, yb + hh, z + 1, tip);
            });
            if (kd == 1 && Q < 2) r.Each(-o - 1, -o + pt + 1, (x, z, k, s) => { if (In(x) && r.On(s, mw, gap, out _, out _)) g.Box(x, yb + h - V(3, 2, 0, 0), z, x + 1, yb + h, z + 1, T); }); if (kd == 8 && Q < 3) r.Each(-o - 1, -o + pt + 1, (x, z, k, s) => { if (In(x) && r.On(s, mw, gap, out _, out _) && (k < -o || k >= -o + pt)) g.Box(x, yb + h - V(3, 2, 1, 0), z, x + 1, yb + h, z + 1, R); });
        }
        int Pick0(int kd, string list) => int.Parse(list.Split(',')[kd - 1].Split(' ')[Q]);
        /// <summary>A walk round the top of an outline: brackets, floor, parapet and merlons.</summary>
        int Crest(Ring r, int y, int under, int kd, byte floor) { int o = Under0(r, y, under); Fill(r, y - V(8, 4, 2, 1), y, 0, 9999, floor); Parapet0(r, y, o, kd); return o; }
        // ---- roofs ----
        /// <summary>How high a roof is by the distance from its eaves. style: 2 plain, 3 a witch's hat, 4 tent, 5 bell, 8 low.</summary>
        Func<int, int> Lift(int style, int core, double steep)
        {
            int run = V(4, 2, 1, 1); switch (style)
            {
                case 3: { double m = Max(run, Min(core * 0.34, V(18, 9, 4, 2))); return e => { double q = (e / run + 1) * run; return Max(1, (int)Round(q <= m ? q * 0.85 : m * 0.85 + (q - m) * 2.5 * steep)); }; }
                case 4: return Rows(2.7 * steep, run);
                case 5: { double h = core * 1.75 * steep; return e => { double q = Min(1, (e / run + 0.7) * run / (double)core); return Max(1, (int)Round(h * (q < 0.18 ? 0.44 * q : q < 0.52 ? 0.08 + 0.4 * Sqrt(Max(0, 1 - Sq(1 - (q - 0.18) / 0.34))) : 0.48 + 0.52 * Pow((q - 0.52) / 0.48, 1.7)))); }; }
                case 8: return Rows(0.62 * steep, run);
                default: return Rows(1.55 * steep, run);
            }
        }
        /// <summary>A roof over an outline, its walls end at y and are th thick. Gives the height of its point.</summary>
        int Dach(Ring u, int y, int style, byte c, double steep, int th, bool tip = true, int ov = -1)
        {
            if (ov < 0) ov = V(7, 4, 1, 1); var e = u.Grow(ov); var lift = Lift(style, e.Core, steep); int thick = V(5, 3, 2, 1), most = 0, neck = V(14, 7, 4, 2), last = style == 5 && e.Core > 3 * neck ? e.Core - neck : 9999; e.Each(0, 9999, (x, z, k, s) => { k = Min(k, last); int tp = lift(k), lo = k > 0 ? Min(tp - thick, lift(k - 1) - 1) : Max(0, tp - thick); if (k >= ov && k < ov + th) lo = 0; most = Max(most, tp); g.Box(x, y + Max(0, lo), z, x + 1, y + tp, z + 1, c); }); if (Q < 2) e.Fill(g, y - V(3, 2, 0, 0), y, V(3, 2, 0, 0), ov, W2);
            if (last < 9999) { Lookout(e.TopX, e.TopZ, y + most, neck * 2 - V(6, 3, 2, 0), false, c, steep * 0.8); return y + most; } if (tip) Tip(e.TopX, e.TopZ, y + most, 1, style == 8 ? 0.8 : 1); return y + most;
        }
        /// <summary>A dormer on a round, square or eight-sided roof; far: from the middle to the eaves, turn: the side it looks to.</summary>
        void Gaube(double cx, double cz, double far, int y, Func<int, int> lift, int turn, int back, int wide, int high, byte c)
        {
            var q = g.At((int)Round(cx), 0, (int)Round(cz), turn); int z0 = -(int)Round(far) + back, y0 = y + lift(back) - V(4, 2, 1, 1), half = wide / 2, f = V(3, 2, 1, 1), cap = half + 1 + V(2, 1, 1, 0); for (int z = z0; z < 0; z++) { int e = z + (int)Round(far), roof = y + lift(e); if (roof > y0 + high + cap) break; for (int x = -half - V(2, 1, 1, 0); x < half + V(2, 1, 1, 0); x++) { int d = x < 0 ? -x : x + 1, tp = y0 + high + half + V(2, 1, 1, 0) - d + 1; if (d <= half) { bool shell = z < z0 + f || d > half - f; if (shell) q.Box(x, y0, z, x + 1, tp, z + 1, Stone(y0)); else if (tp - f > roof) q.Box(x, roof - 1, z, x + 1, tp - f, z + 1, 0); } q.Box(x, tp - f + (Q > 1 ? 1 : 0), z - (Q < 2 && z == z0 ? 1 : 0), x + 1, tp + 1, z + 1, c); } }
            int ow = Max(1, V(5, 3, 1, 1)); q.Box(-ow + (Q > 1 ? 0 : 0), y0 + V(5, 3, 2, 1), z0, Q > 1 ? 1 : ow, y0 + high - V(2, 1, 0, 0) + (Q > 2 ? 1 : 0), z0 + f, 0); if (Q > 1) q.Box(-1, y0 + V(5, 3, 2, 1), z0 + 1, 1, y0 + high, z0 + 2, G);
        }
        /// <summary>A little open house for the watch on a flat place n wide, under a tent of its own.</summary>
        void Lookout(double cx, double cz, int y, int n, bool square, byte c, double steep)
        {
            n = Max(V(20, 10, 6, 4), n / 2 * 2); square |= n < V(1, 1, 9, 9); int x0 = (int)Round(cx) - n / 2, z0 = (int)Round(cz) - n / 2, h = V(30, 15, 6, 3), p = V(4, 2, 1, 1), low = V(8, 4, 2, 1); var r = Outline(square ? 1 : 4, x0, n, z0, z0 + n); r.Fill(g, y - V(3, 2, 1, 1), y, 0, 9999, W2); r.Fill(g, y, y + low, 0, p, W); r.Fill(g, y + h - V(4, 2, 1, 1), y + h, 0, p, W);
            r.Each(0, p, (x, z, k, s) => { if (r.Corner(s) < (square ? p : V(3, 2, 1, 1)) + 0.01 || square && n > V(24, 12, 8, 9) && Abs(r.Corner(s) - n / 2.0) < p / 2.0 + 0.01) g.Box(x, y + low, z, x + 1, y + h, z + 1, W); }); Dach(r, y + h, 4, c, steep * 0.75, p, true, V(4, 2, 1, 1));
        }
        /// <summary>A high tent on a drum of its own, with a lookout near its point.</summary>
        void Zelt(Ring r, int y, byte c, double steep, int inset, int drum)
        {
            inset = Min(inset, r.Core / 3); var d = r.Grow(-inset); int th = V(8, 4, 2, 1); Body(d, y, y + drum, 0, th); if (drum > V(20, 10, 5, 2)) Around(d, V(34, 17, 9, 6), (s0, i) => { double w = V(6, 3, 1, 1); var o = new Win { r = Q > 1 ? 0.6 : w, head = Q > 1 ? 0 : 2, back = V(4, 2, 1, 1), T = T, inside = (p, q) => 0, step = Q < 2 ? new[] { -1 } : new int[0] }; o.h = Max(1, drum - V(12, 6, 2, 1) - (int)(Q > 1 ? 0 : w)); d.Put(g, s0, y + V(5, 3, 1, 1), o, th); });
            var e = d.Grow(V(6, 3, 1, 1)); var lift = Lift(4, e.Core, steep); int y1 = y + drum, thick = V(6, 3, 2, 1), neck = Max(V(11, 6, 3, 2), (int)(e.Core * 0.3)), last = e.Core - neck, most = lift(last), ov = V(6, 3, 1, 1); if (Q < 3) e.Fill(g, y1 - V(3, 2, 1, 0), y1, V(2, 1, 0, 0), ov, T);
            e.Each(0, 9999, (x, z, k, s) => { int q = Min(k, last), tp = lift(q), lo = q > 0 ? Min(tp - thick, lift(q - 1) - 1) : Max(0, tp - thick); if (k >= ov && k < ov + th) lo = 0; bool edge = Q < 3 && !e.Disc && e.Corner(s) < V(3, 1.6, 0.8, 0) && !e.Open && e.N < 9; g.Box(x, y1 + Max(0, lo), z, x + 1, y1 + tp, z + 1, edge ? T : c); });
            if (Q < 3 && e.R + e.N > 0 && e.N < 9) for (int s = 0; s < 4; s++) if (e.Disc || Abs(e.TopX - e.Cx) < 1 && Abs(e.TopZ - e.Cz) < 1) { double far = e.Disc ? e.R : s % 2 == 0 ? e.Cz - (e.Z + B(2.4)) : e.Cx - (e.X + B(2.4)); int wd = V(12, 6, 4, 0); if (far > B(1.4) && e.Core > B(1.9)) Gaube(e.Cx, e.Cz, far, y1, lift, s, (int)(e.Core * 0.16), wd, V(12, 6, 3, 0), c); }
            Lookout(e.TopX, e.TopZ, y1 + most, neck * 2, e.N == 4, c, steep);
        }
        /// <summary>A place for every so many voxels along each stretch of an outline; act: the place and its number.</summary>
        void Around(Ring r, double step, Action<double, int> act) { if (r.Disc) { int n = Max(4, (int)Round(r.Len / step / 4) * 4); for (int i = 0; i < n; i++) act(i * r.Len / n + (Q > 0 ? 0.5 : 0), i); return; } int c = 0; double e = skin == 4 && Q < 3 ? U * 0.9 : 0; foreach (var (a1, b1) in r.Runs) { bool big = b1 - a1 > 4 * U; double a0 = big ? a1 + e : a1, l = (big ? b1 - e : b1) - a0; int n = Max(1, (int)Round(l / step)); if (l < step * 0.45) continue; for (int i = 0; i < n; i++, c++) { double s = a0 + (i + 0.5) * l / n; act(Floor(s) + (Q > 0 ? 0.5 : 0), c); } } }
        // ---- loopholes ----
        /// <summary>A loophole in a wall th thick; s0: its place along the face, y: its foot. kind: 2 slit, 3 cross, 4 keyhole, 5 for a cannon, 6 little window.</summary>
        /// <summary>Where a way leads through the head of a low tower: no window there.</summary>
        Func<Ring, double, int, bool> lane;
        void Loop(Ring r, double s0, int y, int kd, int th, bool frame = true)
        {
            if (kd < 2 || !r.Open && r.Core <= th || lane != null && lane(r, s0, y)) return; s0 = Floor(s0 + 0.01); double w = V(1.5, 0.6, 0.6, 0.6); int h = V(26, 13, 5, 3); if (kd != 6) s0 += 0.5; var o = new Win { r = w, h = h, head = 0, back = 0, glass = th, T = T, T2 = S, G = G, B = M, M = S, S = T, inside = (p, q) => 0 }; if (Q < 2 && frame) o.step = Q == 0 ? new[] { 0, 0, 0 } : new[] { 0 };
            if (kd == 3) { double far = V(7.5, 3.6, 1.6, 1.6); int yy = V(15, 8, 3, 1), t0 = V(3, 1, 1, 1); o.step = new int[0]; o.r = far; o.inside = (p, q) => Abs(p) < w + 0.01 || q >= yy && q < yy + t0 ? 0 : -1; if (Q == 0) o.inside = (p, q) => Abs(p) < w || q >= yy && q < yy + t0 ? 0 : Abs(p) < w + 2 || q >= yy - 2 && q < yy + t0 + 2 ? 16 + 4 : -1; for (int i = 0; i < 16; i++) o.doorPaint[i] = T; o.back = 1; }
            else if (kd == 4) { double far = V(4.6, 2.6, 1.6, 1.6); o.step = new int[0]; o.r = far; int cy = V(5, 3, 1, 1); if (Q > 1) o.inside = (p, q) => Abs(p) < 0.6 || q == 0 ? 0 : -1; else o.inside = (p, q) => Abs(p) < w || p * p + Sq(q + 0.5 - cy) < far * far ? 0 : Abs(p) < w + 1.5 ? 20 : -1; for (int i = 0; i < 16; i++) o.doorPaint[i] = T; o.back = 1; }
            else if (kd == 5) { double a0 = V(10.5, 5.6, 2.6, 1.6), b0 = V(4.5, 2.6, 0.6, 0.6); int hh = V(11, 6, 2, 1), m = V(3, 2, 0, 0); o.r = a0; o.h = hh; o.head = Q < 2 ? 1 : 0; o.back = V(4, 2, 1, 0); o.glass = Max(1, th - o.back); o.G = D == S ? M : D; o.inside = (p, q) => Q > 1 ? Abs(p) < a0 - 0.9 ? 0 : 1 : Abs(p) < b0 && q >= m && q < m + V(7, 4, 0, 0) ? 0 : 1; }
            else if (kd == 6) { bool even = Q < 2; double wr = V(6, 3, 1, 0.6); if (!even && Q == 3) s0 += 0.5; o = new Win { r = wr, head = Q > 1 ? 0 : 2, back = V(5, 3, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = S, G = G, B = M, M = T, S = T, cols = V(2, 2, 1, 1), rows = V(7, 4, 0, 0), sill = V(3, 2, 1, 0), so = V(3, 2, 1, 0), sw = V(3, 2, 1, 0), step = Q == 0 ? new[] { -1, -1, -1 } : Q == 1 ? new[] { -1 } : Q == 2 ? new[] { 0 } : new int[0], wedge = Q < 2 ? 9 : 0 }; o.h = Max(1, V(20, 10, 4, 2) - (Q > 1 ? 0 : (int)wr)); }
            r.Put(g, s0, y, o, th);
        }
        // ---- wooden fighting galleries ----
        int HoardOut => V(18, 9, 4, 3); int HoardHigh => V(38, 19, 9, 5);
        /// <summary>A wooden gallery hung out before the top of a wall; y: its floor. Its roof is drawn by whoever calls.</summary>
        void Hoard0(Ring r, int y)
        {
            int hd = HoardOut, h = HoardHigh, th = V(3, 2, 1, 1), bt = V(6, 3, 1, 1); bool In(int x) => x >= ca && x < cb; double gap = V(18, 9, 5, 3); int wide = V(5, 3, 1, 1);
            r.Each(-hd - V(3, 1, 0, 0), U / 2, (x, z, k, s) => { if (!In(x) || !r.On(s, wide, gap, out _, out _)) return; g.Box(x, y - bt - V(2, 1, 1, 1), z, x + 1, y - V(2, 1, 1, 1), z + 1, W2); if (k < 0 && k >= -hd + V(2, 1, 1, 1)) { int low = y - bt - (hd + k - V(2, 1, 1, 1)) * V(12, 12, 12, 8) / 10 - V(2, 1, 1, 1); g.Box(x, low - V(5, 3, 1, 1), z, x + 1, low + V(1, 1, 1, 1), z + 1, W2); } });
            Fill(r, y - V(2, 1, 1, 1), y, -hd, 0, W); int pw = V(6, 3, 2, 1), y0 = y + V(16, 8, 4, 2), y1 = y + V(28, 14, 6, 3); r.Each(-hd, -hd + th, (x, z, k, s) => { if (!In(x)) return; bool post = r.On(s, V(5, 3, 1, 1), V(28, 14, 7, 5), out double p, out _); byte c = post ? W2 : ((int)Floor(s / pw) & 1) == 0 || Q == 3 ? W : W2; if (Q == 2) c = post ? W2 : W; bool hole = !post && Abs(p - 0.5) < V(0.2, 0.2, 0.2, 0.2); g.Box(x, y, z, x + 1, y + h, z + 1, c); if (hole) g.Box(x, y0, z, x + 1, y1, z + 1, 0); });
            if (Q < 2) { Fill(r, y0 - V(3, 2, 0, 0), y0, -hd - 1, -hd, W2); Fill(r, y1, y1 + V(3, 2, 0, 0), -hd - 1, -hd, W2); }
        }
        // ---- towers ----
        /// <summary>What stands on the walls of a tower that end at y. under: how its parapet is carried.</summary>
        void Tops(Ring r, int y, int tp, int under, int kd, bool hoards, byte cover, double steep, bool flag)
        {
            int th = V(8, 4, 2, 1); double cx = r.TopX, cz = r.TopZ; switch (tp)
            {
                case 1: { Crest(r, y, under, kd, W); if (flag) Flag(cx, cz, y, B(3.6)); break; }
                case 4: if (skin == 8) { Fill(r, y - V(6, 3, 1, 1), y, 0, 9999, W2); var q8 = r.Grow(V(9, 5, 2, 1)); Fill(r, y - V(6, 3, 1, 1), y, -V(9, 5, 2, 1), 0, W2); Body(q8, y, y + V(34, 17, 8, 5), 0, th); Around(q8, B(2.2), (s0, i) => Loop(q8, s0, y + V(12, 6, 3, 1), 5, th)); Zelt(q8, y + V(34, 17, 8, 5), cover, steep, 0, 0); break; } Crest(r, y, under, kd, W); Zelt(r, y, cover, steep, V(8, 4, 2, 1) + V(14, 7, 3, 1), V(44, 22, 10, 5)); break;
                case 6: { Crest(r, y, under, kd, P); double rr = Max(V(16, 8, 4, 2), Round(Min(r.Core * 0.5, B(1.7)))); Watch(cx, cz, y, rr, V(62, 31, 15, 7), cover); break; }
                case 7:
                    {
                        // a wide crown on high brackets, a narrower drum with battlements of its own on it
                        int o = V(14, 7, 3, 2), h = V(30, 15, 7, 3), wide = V(8, 4, 2, 1), gap = V(14, 7, 3, 2); r.Each(-o, 0, (x, z, k, s) => { int d = -k; bool on = r.On(s, wide, gap, out double p, out _); double v = Abs(2 * p - 1); int low = on ? h - (int)(Sq(d / (double)o) * h * 0.55) : V(6, 3, 1, 1) + (int)(V(9, 5, 2, 0) * (1 - Sqrt(Max(0, 1 - v * v)))); g.Box(x, y - low, z, x + 1, y, z + 1, on ? T : Stone(y)); }); var q = r.Grow(o); Body(q, y, y + V(20, 10, 5, 2), 0, th); Fill(q, y - V(6, 3, 1, 1), y, o, 9999, P); Around(q, B(2), (s0, i) => { if ((i & 1) == 0) Loop(q, s0, y + V(6, 3, 1, 1), 5, th); }); Fill(q, y + V(17, 8, 4, 2), y + V(20, 10, 5, 2), -V(3, 2, 1, 0), 0, T); Parapet0(q, y + V(20, 10, 5, 2) - V(4, 2, 0, 0), 0, kd);
                        if (r.Core - V(14, 7, 3, 2) < th) { if (flag) Flag(cx, cz, y, B(3.6)); break; }   // no room for a drum on a shallow gate
                        var d2 = r.Grow(-V(14, 7, 3, 2)); int h2 = V(56, 28, 14, 7); Body(d2, y, y + h2, 0, th); Around(d2, B(2.4), (s0, i) => Loop(d2, s0, y + V(24, 12, 6, 3), 2, th)); Crest(d2, y + h2, 2, kd, P); if (flag) Flag(cx, cz, y + h2, B(3)); break;
                    }
                case 9: { int n = r.N == 4 && r.Dx[0] == 1 ? 0 : 1; Crest(r, y, under, kd, P); double q = r.Core * (n == 0 ? 0.62 : 0.55); int hx = (int)Round(q / 2) * 2, hz = r.N == 4 && !r.Disc ? (int)Round((r.Ln[1] / 2 - r.Core + q) / 2) * 2 : hx; if (r.N == 4 && !r.Disc) hx = (int)Round((r.Ln[0] / 2 - r.Core + q) / 2) * 2; Hall((int)Round(r.Cx) - hx, (int)Round(r.Cz) - hz, (int)Round(r.Cx) + hx, (int)Round(r.Cz) + hz, y, 1, cover); break; }
                default:
                    {
                        // a storey for the watch under a roof
                        int hh = V(40, 20, 9, 5); Ring q; if (hoards) { Fill(r, y - V(6, 3, 1, 1), y, 0, 9999, W); Body(r, y, y + HoardHigh - V(12, 6, 3, 1), 0, th); Hoard0(r, y); q = r.Grow(HoardOut); hh = HoardHigh; Dach(q, y + hh, tp, cover, steep, V(3, 2, 1, 1), true, V(4, 2, 1, 1)); Fill(r, y + hh - V(12, 6, 3, 1), y + hh + V(10, 5, 3, 1), 0, V(5, 3, 1, 1), W2); break; }
                        int o = Under0(r, y, under); Fill(r, y - V(6, 3, 1, 1), y, 0, 9999, W); q = o > 0 ? r.Grow(o) : r; Body(q, y, y + hh, 0, th); int wk = kind == 3 || kind == 6 || kind == 10 ? 6 : loops < 2 ? 6 : loops == 3 ? 3 : 2; Around(q, B(tp == 8 ? 2.6 : 2), (s0, i) => Loop(q, s0, y + V(12, 6, 3, 2), wk, th)); if (Q < 3) Fill(q, y + hh - V(3, 2, 1, 0), y + hh, -V(2, 1, 0, 0), 1, T);
                        int yt = Dach(q, y + hh, tp, cover, steep, th, tp != 8); if (tp == 8) { int nn = V(22, 11, 6, 4) / 2 * 2; Lookout(cx, cz, yt - V(4, 2, 1, 1), nn, false, cover, 0.6); } break;
                    }
            }
        }
        /// <summary>A slender turret standing on a platform.</summary>
        void Watch(double cx, double cz, int y, double r, int h, byte cover) { var w = Q < 3 ? new Row { head = Q < 2 ? 2 : 0, wide = 0.35, high = 1.1, open = true, sill = 0 } : null; Turret(cx, cz, r, 0, y, y + h, false, 0, w, new[] { y + h / 2 }, Stone(y), cover); }
        /// <summary>A flag on a pole.</summary>
        void Flag(double cx, double cz, int y, int h) { if (banners) masts.Add((g, (int)Round(cx), (int)Round(cz), y, h)); }
        readonly List<(Pen w, int x, int z, int y, int h)> masts = new List<(Pen, int, int, int, int)>();
        /// <summary>The flags come last, each on the nearest piece of floor that is still there.</summary>
        void Masts()
        {
            foreach (var (w, cx, cz, y, h) in masts)
            {
                int p = V(2, 1, 1, 1), l = V(26, 13, 6, 3), hh = V(16, 8, 4, 2), x = cx, z = cz; bool ok = false;
                for (int r = 0; r <= B(2) && !ok; r++) for (int i = -r; i <= r && !ok; i++) for (int j = -r; j <= r && !ok; j++) if (Max(Abs(i), Abs(j)) == r && w.Get(cx + i, y - 1, cz + j) != 0 && w.Get(cx + i + p - 1, y - 1, cz + j + p - 1) != 0 && w.Get(cx + i, y, cz + j) == 0 && w.Get(cx + i + p - 1, y + U, cz + j + p - 1) == 0) { x = cx + i; z = cz + j; ok = true; }
                if (!ok) continue; w.Box(x, y, z, x + p, y + h, z + p, W2); if (Q == 0) w.Box(x - 1, y + h, z - 1, x + p + 1, y + h + 2, z + p + 1, B0);
                for (int i = 0; i < l; i++) { int d = Q < 2 ? (int)Round(Sin(i * V(0.3, 0.6, 0, 0)) * V(1.6, 0.8, 0, 0) * Min(1, i / 6.0)) : 0, drop = i / V(9, 5, 4, 9), y1 = y + h - V(1, 1, 0, 0) - drop; int e = Q < 2 && i > l - V(8, 4, 0, 0) ? 1 : 0; for (int k = 0; k < hh; k++) { if (e == 1 && Abs(k - hh / 2.0 + 0.5) < (i - (l - V(8, 4, 0, 0)))) continue; byte c = k >= hh / 3 && k < hh - hh / 3 ? C2 : C; w.Box(x + p + i, y1 - hh + k, z + d, x + p + i + 1, y1 - hh + k + 1, z + d + (Q < 2 ? 2 : 1), c); } }
            }
        }
        /// <summary>Steps that climb inside a tower along its walls, from the floor ya to the floor yb, and the hole in the upper floor; end: the side they come up at.</summary>
        void Winding(Ring r, int ya, int yb, double end, int floorT)
        {
            var st = r.Grow(-1.5 * U); int rise = V(8, 4, 2, 1), run = V(8, 4, 2, 1), n = (yb - ya) / rise; double len = n * run, e0 = st.At(end) + U * 0.5; if (len > st.Len - U) return; st.Each(-U / 2, U / 2, (x, z, k, s) => { double d = e0 - s; d -= Floor(d / st.Len) * st.Len; if (d >= len) return; int i = n - 1 - (int)(d / run), tread = ya + (i + 1) * rise; if (yb - tread < B(2.6)) g.Box(x, yb - floorT - V(6, 3, 1, 1), z, x + 1, yb, z + 1, 0); g.Box(x, Max(ya, tread - V(9, 5, 3, 2)), z, x + 1, tread, z + 1, W2); });
        }
        /// <summary>A ladder at the back wall and a hatch.</summary>
        void Ladder(int x, int z, int ya, int yb, int floorT) { int w = V(12, 6, 3, 2); g.Box(x, yb - floorT - V(6, 3, 1, 1), z - V(16, 8, 4, 2), x + w, yb, z, 0); for (int s = 0; s < 2; s++) g.Box(s == 0 ? x : x + w - V(2, 1, 1, 1), ya, z - V(3, 2, 1, 1), s == 0 ? x + V(2, 1, 1, 1) : x + w, yb + V(10, 5, 2, 1), z - V(1, 1, 0, 0), W2); for (int y = ya + V(4, 2, 1, 1); y < yb + V(8, 4, 2, 1); y += V(5, 3, 2, 2)) g.Box(x, y, z - V(3, 2, 1, 1), x + w, y + 1, z - V(1, 1, 0, 0), W2); g.Box(x, yb - 1, z - V(1, 1, 1, 1), x + w, yb, z, W2); }
        /// <summary>The floors of a tower and the way up. ys: the levels, the first is the ground.</summary>
        void Inside0(Ring r, int[] ys, int zb, bool front0 = true)
        {
            if (Q > 1 || !inside) return; int ft = V(4, 2, 1, 1); for (int i = 1; i < ys.Length - 1; i++) { r.Fill(g, ys[i] - ft, ys[i], U, 9999, W); r.Each(U, 9999, (x, z, k, s) => { if (((x % U) + U) % U < V(5, 3, 1, 1)) g.Box(x, ys[i] - ft - V(6, 3, 1, 1), z, x + 1, ys[i] - ft, z + 1, W2); }); }
            bool wide = r.Core >= 2.4 * U && r.N < 9 || r.Disc && r.R >= 2.4 * U; for (int i = 1; i < ys.Length; i++) { int ft2 = i == ys.Length - 1 ? V(8, 4, 2, 1) : ft; if (wide && (r.Disc || r.N < 9)) Winding(r, ys[i - 1], ys[i], (i & 1) == 1 == front0 ? 0 : PI, ft2); else Ladder((int)r.Cx - V(6, 3, 1, 1) + ((i & 1) == 0 ? V(18, 9, 4, 2) : -V(18, 9, 4, 2)) * (r.Core > 2 * U ? 1 : 0), zb - U, ys[i - 1], ys[i], ft2); }
        }
        /// <summary>A tower of the wall, x0 its left side. joins: 1 the wall comes from the left, 2 from the right. Gives its outline.</summary>
        int nose;
        Ring Turm(int x0, int kd, int n, int up, int tp, int joins, int under, bool hoards, double steep = 1, bool corner = false)
        {
            if (corner && (kd == 3 || kd == 5)) kd = 2; double r0 = n / 2.0 / U; int pr = kd == 3 ? Max(1, (int)Floor(r0)) + (n > B(6) ? 1 : 0) : kd == 5 ? (int)Ceiling(r0 * 1.45) : Max(1, (int)Round((n - wt) / (double)U * 0.62)); int zf = -pr * U, zb = kd == 3 || kd == 5 ? Max(wt, zf + (int)(n * (kd == 5 ? 1.1 : 1)) / U * U) : zf + n, y1 = top + up; if (corner) { zf = x0; zb = x0 + n; } else { if (zb < U * 2) zb = U * 2; if (kd == 1 && zb < wt) zb = wt; } var r = Outline(kd, x0, n, zf, zb); nose = Min(nose, zf - V(16, 8, 4, 2));
            r.Fill(g, 0, Over(y1 + B(3)), 0, 9999, 0); Body(r, 0, y1, 0, U); Foot(r, 0, y1); if (up >= 2 * U && Q < 3) Fill(r, top - V(3, 2, 1, 0), top, -V(2, 1, 1, 0), 1, T);
            // storeys
            var ys = new List<int> { gy }; int m = Max(1, (int)Round(wh / (4.0 * U))); for (int i = 1; i < m; i++) ys.Add(gy + (int)Round(wh * i / (double)m / U) * U); ys.Add(top); if (up >= B(6)) { int m2 = (int)Round(up / (4.0 * U)); for (int i = 1; i < m2; i++) ys.Add(top + (int)Round(up * i / (double)m2 / U) * U); } if (up > 0) ys.Add(y1); if (gy > 0) r.Fill(g, gy - V(4, 2, 1, 1), gy, U, 9999, P);
            int dz = wt > U ? Min(U, wt - V(6, 3, 1, 1) - U) : 0, mg = V(11, 6, 3, 2); if (Q < 3 && wt > U && up < 3 * U) lane = (q, s0, y) => { if (y < y1) return false; double x = q.Cx + q.R * Sin(s0 / Max(1, q.R)), z = q.Cz - q.R * Cos(s0 / Max(1, q.R)); if (!q.Disc) { int i = q.N - 1; while (i > 0 && q.From[i] > s0) i--; x = q.Px[i] + q.Dx[i] * (s0 - q.From[i]); z = q.Pz[i] + q.Dz[i] * (s0 - q.From[i]); } bool Along(double v) => v > dz - mg && v < dz + U + mg; return (joins & 1) > 0 && x < q.Cx && Along(z) || (joins & 2) > 0 && x > q.Cx && Along(z) || (joins & 4) > 0 && z > q.Cz && Along(x); };
            Tops(r, y1, tp, under, mer, hoards, R, steep, true); lane = null; int low = gy > 0 && loops == 5 ? V(4, 2, 1, 0) - B(1) : 0;
            for (int i = 0; i < ys.Count - 1 && loops > 1; i++)
            {
                int y = ys[i] + V(16, 8, 4, 2) + (i == 0 ? V(8, 4, 2, 1) : 0); if (ys[i + 1] - y < V(30, 15, 6, 3) && loops != 5) y = ys[i] + V(10, 5, 2, 1); bool high = ys[i] >= top; if (ys[i + 1] - ys[i] < 2 * U) continue;
                if (kd == 1) { bool two = n > B(5) && (i & 1) == 1; if (two) { Loop(r, n * 0.28, y, loops, U); Loop(r, n * 0.72, y, loops, U); } else Loop(r, r.At(0), y, loops, U); if (-zf >= B(1.5)) { Loop(r, r.From[1] - zf / 2, y, loops, U); Loop(r, r.From[3] + r.Ln[3] + zf / 2, y, loops, U); } if (high) Loop(r, r.At(PI) + ((n / U & 1) == 0 ? 0 : 0), y, loops, U); }
                else { double[] an = (i & 1) == 0 && kd != 5 ? new[] { 0.0 } : new[] { -0.8, 0.8 }; if (kd == 4) an = new[] { -PI / 4, 0, PI / 4 }; foreach (double q in an) Loop(r, kd == 2 ? r.At(q) : kd == 4 ? r.At(q) : Bow(r, q), y, loops, U); if (high) Loop(r, r.At(PI), y, loops, U); }
            }
            // ways on to the wall, and out at the back
            if (Q < 3 && wt > U) for (int s = 0; s < 3; s++)
                {
                    if ((joins >> s & 1) == 0) continue; int s1 = s; bool Lane(int x, int z) => s1 == 2 ? x >= dz && x < dz + U && z >= r.Cz : z >= dz && z < (up < 3 * U && zb < wt ? wt : dz + U) && (s1 == 0 ? x < r.Cx : x >= r.Cx); int post = V(6, 3, 1, 1); bool Before(int x, int z) => (s1 == 2 ? x : z) < Min(dz + U, wt - post); if (up >= 3 * U) { r.Each(-post, 9999, (x, z, k, q) => { if (Lane(x, z) && (k >= 0 || Before(x, z))) g.Box(x, top, z, x + 1, top + B(2), z + 1, 0); }); continue; }
                    // a low tower: a gap in its parapet and a few steps up to it from the walk
                    int rise = V(8, 4, 2, 1), c = up / rise; int far = walk == 1 ? B(1.2) : post, clear = tp == 7 ? B(4.4) : tp == 1 || tp == 4 || tp == 6 ? B(3.4) : tp == 9 ? B(3) : B(2); r.Each(-far, V(12, 6, 3, 2), (x, z, k, q) => { if (Lane(x, z) && (k >= -V(4, 2, 1, 0) || walk == 1 || Before(x, z))) g.Box(x, y1, z, x + 1, y1 + clear, z + 1, 0); }); r.Each(-B(1.2), 0, (x, z, k, q) => { if (!Lane(x, z)) return; int e = s1 == 0 ? x0 - 1 - x : s1 == 1 ? x - x0 - n : z - x0 - n, i = e < 0 ? 1 : e / rise + 1, h = up - i * rise; if (h > 0) g.Box(x, top, z, x + 1, top + h, z + 1, S2); });
                }
            Inside0(r, ys.ToArray(), zb);
            int bx = (int)Floor(x0 / (double)U + n / U / 2) * U; if (!corner) { if (kd != 2) g.Box(bx, gy, zb - U - V(3, 2, 1, 1), bx + U, gy + 2 * U, zb + V(6, 3, 1, 1), 0); else g.Box(bx, gy, zb - U * 2, bx + U, gy + 2 * U, zb + V(6, 3, 1, 1), 0); if (Q < 2 && kd != 2) { g.Box(bx, gy + 2 * U, zb - U, bx + U, gy + 2 * U + V(4, 2, 0, 0), zb + V(1, 1, 0, 0), T); } }
            return r;
        }
        /// <summary>A place on the bend of a half-round front: the angle from its middle.</summary>
        static double Bow(Ring r, double an) => r.N < 9 ? an < 0 ? r.From[1] + r.Ln[1] / 2 : r.From[2] + r.Ln[2] / 2 : r.From[1] + (r.From[13] - r.From[1]) * (0.5 + an / PI);
        /// <summary>The sloping foot of a tower or a wall.</summary>
        void Foot(Ring r, int y0, int y1)
        {
            if (face == 4 || gy > 0) { int h = Min(gy + B(2.5), (y1 - y0) / 2), o = V(12, 6, 3, 2); if (kind == 11 || kind == 13 || kind == 14) { h = gy + (int)(wh * 0.7); o = V(16, 8, 4, 2); } for (int i = 1; i <= o; i++) { int e = h * (o - i + 1) / o; if (e > 0) Fill(r, y0, y0 + e, -i, 1 - i, Stone(y0)); } if (Q < 3) Fill(r, y0 + h, y0 + h + V(3, 2, 1, 1), -V(2, 1, 1, 0), 0, T); return; }
            if (skin != 8) { int h = V(10, 5, 2, 1), o = V(3, 2, 1, 0); Fill(r, y0, y0 + h, -o, 0, skin == 9 ? S : T == S ? S2 : S); if (Q < 2) Fill(r, y0 + h, y0 + h + V(2, 1, 0, 0), -o + 1, 0, T); }
        }
        // ---- the wall between two towers ----
        int gapA = int.MinValue, gapB = int.MinValue, inA, inB;
        /// <summary>A stretch of wall from x0 to x1. ends: 1 its left end is free, 2 its right one; stair: steps on the inner side climb to the right (1), to the left (2).</summary>
        void Curtain(int x0, int x1, int ends, int stair, int e0 = 0, int e1 = 0)
        {
            if (x1 <= x0) return; if (skin == 8) { Palisade(x0, x1, ends, stair, e0, e1); return; } int X0 = x0 - e0, X1 = x1 + e1; int th = Min(U, wt), n = x1 - x0, m = B(2.4), mw = mer == 10 ? V(60, 30, 14, 7) : Pick0(mer, "16 8 4 2,14 7 3 3,20 10 5 3,16 8 4 3,28 14 7 3,16 8 4 2,28 13 7 3,18 9 4 2,14 7 3 2"); var rear = g.At(x0 + x1, 0, wt, 2); var front = g;
            var r = new Ring(m, new double[] { X0, X1 }, new double[] { 0, 0 }, wt); var rm = new Ring(m, new double[] { x0 - ((ends & 1) != 0 ? mw / 2 : 0), x1 + ((ends & 2) != 0 ? mw / 2 : 0) }, new double[] { 0, 0 }, wt);
            Body(r, 0, top, 0, th); if (wt > U) { g = rear; var rb = new Ring(m, new double[] { x0 - e1, x1 + e0 }, new double[] { 0, 0 }, wt); Body(rb, 0, top, 0, Min(U, wt - U)); g = front; if (wt > 2 * U) { g.Box(X0, top - V(8, 4, 2, 1), th, X1, top, wt - th, S); for (int s = 0; s < 2; s++) if ((ends >> s & 1) != 0) { int xa = s == 0 ? x0 : x1 - th; g.Box(xa, 0, th, xa + th, top, wt - th, S); } } }
            bool wood = kind == 0 || kind == 3 || kind == 6 || kind == 1; g.Box(X0, top - V(2, 1, 1, 1), 0, X1, top, wt, wood ? W : P); if (Q < 2 && wood) for (int x = x0; x < x1; x++) if ((x & V(7, 3, 1, 1)) == 0) g.Box(x, top - 1, V(8, 4, 2, 1), x + 1, top, wt, W2); Foot(r, 0, top);
            // the outer side
            int lift0 = un == 5 ? V(44, 22, 10, 5) : un == 4 ? V(26, 13, 5, 2) : un == 3 ? V(15, 8, 3, 2) : V(6, 4, 1, 1), yt = top - lift0; if (face == 2) { int x = x0 + U * (1 + (int)(Hash01(x0 >> sh, seed, 3) * 2.2)), i = 0; while (x < x1 - U) { int w0 = Hash01(x >> sh, seed, 7) < 0.4 ? V(12, 6, 3, 2) : U, o = V(6, 3, 1, 1); Strip(x, w0, yt, o); x += U * (2 + (int)(Hash01(x >> sh, seed, 5) * 2.9)); if (++i > 60) break; } }
            if (face == 3) { int c = Max(1, (int)Round(n / (4.0 * U))); for (int i = 0; i <= c; i++) { int w0 = V(18, 9, 4, 2), x = x0 + Clamp((int)Round(i * n / (double)c) - w0 / 2, 0, n - w0); if (i == 0 && (ends & 1) == 0 || i == c && (ends & 2) == 0) continue; Buttress(g, x, x + w0, 0, Stone(0), T, Q > 1 ? 1 : 2, Q > 1 ? 0 : 1, V(3, 2, 1, 1), (gy + (int)(wh * 0.45), V(22, 11, 5, 3)), (Min(yt - V(14, 7, 3, 2), gy + (int)(wh * 0.8)), V(11, 6, 2, 1))); } }
            if (loops > 1) { bool low = loops == 5; int c = Max(1, (int)Round(n / (4.0 * U))); for (int i = 0; i < c; i++) { double s0 = (i + 0.5) * n / c; int y = low ? gy + B(1.5) : Max(gy + B(1), Min(gy + (int)(wh * 0.55), yt - V(40, 20, 8, 4))); if (face == 2) { int x = x0 + (int)s0; bool Bad(int q) { for (int k = -V(6, 3, 1, 1); k <= V(6, 3, 1, 1); k++) if (g.Get(q + k, y + 2, -V(4, 2, 1, 1)) != 0) return true; return false; } int d = 0; while (d < 2 * U && Bad(x + d) && Bad(x - d)) d++; s0 = Bad(x + d) ? x - d - x0 : x + d - x0; } Loop(r, s0 + e0, y, loops, th); } }
            // the top
            if (e0 + e1 > 0) rm = new Ring(m, new double[] { x0 - (e0 > 0 ? e0 : (ends & 1) != 0 ? mw / 2 : 0), x1 + (e1 > 0 ? e1 : (ends & 2) != 0 ? mw / 2 : 0) }, new double[] { 0, 0 }, wt); ca = X0; cb = X1; if (hoard == 3) { Hoard0(rm, top); Cover0(X0, X1, -HoardOut, HoardHigh, ends); }
            else if (walk == 2) { int o = Under0(rm, top, un), hh = V(38, 19, 9, 5), tw = V(8, 4, 2, 1); Body(rm, top, top + hh, -o, -o + tw); if (o > 0) Fill(rm, top - V(4, 2, 1, 1), top, -o, 0, Stone(top)); int c = Max(1, (int)Round(n / (2.0 * U))); var ro = o > 0 ? new Ring(m, new double[] { X0, X1 }, new double[] { -o, -o }, wt) : r; for (int i = 0; i < c; i++) Loop(ro, (i + 0.5) * n / c + e0, top + V(12, 6, 3, 1), kind == 10 && (i & 1) == 0 ? 5 : 2, tw); if (Q < 3) Fill(rm, top + V(2, 1, 0, 0), top + V(5, 3, 1, 1), -o - V(2, 1, 1, 1), -o, T); Cover0(X0, X1, -o, hh, ends); }
            else { int o = Under0(rm, top, un); if (o > 0) Fill(rm, top - V(4, 2, 1, 1), top, un == 4 && Q < 2 ? -o : -o, un == 4 && Q < 2 ? -o + V(8, 4, 2, 1) : 0, Stone(top)); Parapet0(rm, top, o, mer); }
            ca = int.MinValue; cb = int.MaxValue; inA = e0; inB = e1; if (wt > U) Rear(x0, x1, ends, stair, rear);
        }
        /// <summary>A flat strip on the outer side of a wall, spreading in steps under what stands out over it.</summary>
        void Strip(int x, int w0, int yt, int o)
        {
            byte c = Stone(0); g.Box(x, 0, -o, x + w0, yt, 0, c); if (skin == 9 && yt > cut0) g.Box(x, cut0, -o, x + w0, yt, 0, D); if (skin == 2) for (int b = 0; b << sh < yt; b++) { double h = Hash01((x >> sh) + 77, b, seed); if (h < 0.3) g.Box(x, b << sh, -o, x + w0, Min(yt, b + 1 << sh), 0, h < 0.1 ? S3 : h < 0.2 ? S2 : S4); }
            if (Q > 2) return; int f = V(3, 2, 1, 0); g.Box(x - f, 0, -o - f, x + w0 + f, gy + V(20, 10, 4, 2), 0, c); if (Q < 2) { g.Box(x - 1, gy + V(20, 10, 0, 0), -o - 1, x + w0 + 1, gy + V(22, 11, 0, 0), 0, T); for (int i = 1; i < 3; i++) g.Box(x - i, yt - V(12, 6, 0, 0) + i * V(4, 2, 0, 0), -o - i, x + w0 + i, yt, 0, T); }
        }
        readonly List<int> stands = new List<int>(); int beam;
        /// <summary>The roof of a covered walk with its posts on the inner side; front: where its outer wall stands.</summary>
        void Cover0(int x0, int x1, int front, int hh, int ends)
        {
            stands.Clear(); beam = top + hh - V(5, 3, 1, 1);
            int ov = V(6, 3, 1, 1), n = x1 - x0, z0 = front - ov, z1 = wt + ov, y = top + hh, th = V(5, 3, 2, 1); var lift = Rows(0.85, V(4, 2, 1, 1)); int c = Max(1, (int)Round(n / (3.0 * U))), pw = V(5, 3, 1, 1); for (int i = 0; i <= c; i++) { int x = x0 + Clamp((int)Round(i * n / (double)c) - pw / 2, 0, n - pw); stands.Add(x); g.Box(x, top, wt - pw, x + pw, y, wt, W2); if (Q < 2 && i > 0 && i < c) for (int s = -1; s < 2; s += 2) for (int k = 0; k < V(12, 6, 0, 0); k++) { int xx = s < 0 ? x - k - 1 : x + pw + k; if (xx >= x0 && xx < x1) g.Box(xx, y - V(17, 8, 0, 0) + k, wt - pw + 1, xx + 1, y - V(13, 6, 0, 0) + k, wt - 1, W2); } if (Q < 3) g.Box(x, y - V(4, 2, 1, 1), front, x + pw, y, wt, W2); }
            g.Box(x0, y - V(5, 3, 1, 1), wt - pw, x1, y, wt, W2); g.Box(x0, top + V(14, 7, 3, 2), wt - pw + V(1, 1, 0, 0), x1, top + V(17, 8, 4, 3), wt - V(1, 0, 0, 0), W2); if (Q < 2) for (int x = x0 + V(3, 2, 0, 0); x < x1; x += V(6, 3, 0, 0)) g.Box(x, top, wt - pw + V(2, 1, 0, 0), x + V(2, 1, 0, 0), top + V(14, 7, 0, 0), wt - V(1, 1, 0, 0), W2);
            Roof(g, x0, z0, x1, z1, y, true, lift, th, R); int half = (z1 - z0) / 2; for (int s = 0; s < 2; s++) { int xa = s == 0 ? x0 : x1 - V(3, 2, 1, 1); for (int z = front; z < wt; z++) { int e = Min(z - z0, z1 - 1 - z), up = lift(e) - th + 1; if (e >= ov && up > 0) g.Box(xa, y - V(3, 2, 1, 1), z, xa + V(3, 2, 1, 1), y + up, z + 1, W); } } if (Q < 2) { g.Box(x0, y + lift(half - 1) - 1, z0 + half - V(3, 2, 0, 0), x1, y + lift(half - 1) + V(2, 1, 0, 0), z0 + half + V(3, 2, 0, 0), R); }
        }
        /// <summary>The side of the wall that looks to the town; q: a pen that stands before it.</summary>
        void Rear(int x0, int x1, int ends, int stair, Pen q)
        {
            int n = x1 - x0, th = Min(U, wt - U), rise = V(8, 4, 2, 1), steps = wh / rise, run = rise; int s0 = x0, s1 = x0; gapA = gapB = int.MinValue;
            if (stair > 0)
            {
                // steps along the wall; t counts from the end they come up at. One flight, or two that turn on a landing
                bool two = steps * run + 2 * U > n; int k2 = two ? steps / 2 : steps - 1, far = U + k2 * run + (two ? U : 0); byte tr = T == S ? S2 : T; void Bit(int t0, int t1, int y1, int lane) { int a0 = stair == 1 ? x1 - t1 : x0 + t0, z = wt + lane * U; g.Box(a0, 0, z, a0 + t1 - t0, y1, z + U, S); if (Q < 3) g.Box(a0, y1 - V(2, 1, 1, 0), z, a0 + t1 - t0, y1, z + U + V(1, 0, 0, 0), tr); }
                if (far <= n) { Bit(0, U, top, 0); for (int i = 0; i < k2; i++) Bit(U + i * run, U + (i + 1) * run, top - (i + 1) * rise, 0); if (two) { int yl = top - k2 * rise; Bit(far - U, far, yl, 0); Bit(far - U, far, yl, 1); for (int i = 0; yl - (i + 1) * rise > gy && far - U - (i + 1) * run >= 0; i++) Bit(far - U - (i + 1) * run, far - U - i * run, yl - (i + 1) * rise, 1); } gapA = stair == 1 ? x1 - U : x0 - inA; gapB = stair == 1 ? x1 + inB : x0 + U; s0 = stair == 1 ? x1 - far : x0; s1 = s0 + far; }
            }
            if (back == 2 && wh > B(3))
            {
                int aw = B(2.5), pier = B(1), c = Max(1, (n + pier) / (aw + pier)); if (n < aw + V(8, 4, 2, 1)) return; double rr = aw / 2.0; int up = Rise(2, rr, 0.5), h = wh - B(1) - up; var o = new Win { r = rr, h = Max(U, h), head = 2, back = th - V(4, 2, 1, 1), glass = V(4, 2, 1, 1), inside = (p, y) => 1, G = Stone(top - U), T = T, T2 = S, wedge = Q < 2 ? 15 : 0, step = Q == 0 ? new[] { -1, -1, -1, -1 } : Q == 1 ? new[] { 0, 0 } : Q == 2 ? new[] { 0 } : new int[0] };
                for (int i = 0; i < c; i++) { int a0 = Spread(c, n - 2 * V(8, 4, 2, 1), aw, i) + V(8, 4, 2, 1), xm = x0 + x1 - (x0 + a0 + aw / 2); if (xm + aw / 2 > s0 - 1 && xm - aw / 2 < s1 + 1) continue; Put(q, 2 * (x0 + a0) + aw, gy, o, th); }
            }
            if (back == 3 && hoard != 3 && walk != 2)
            {
                // the walk made wider by boards on posts
                int gd = V(22, 11, 5, 3), pw = V(6, 3, 1, 1), c = Max(1, (int)Round(n / (3.0 * U))); g.Box(x0, top - V(4, 2, 1, 1), wt, x1, top, wt + gd, W); for (int i = 0; i <= c; i++) { int x = x0 + Clamp((int)Round(i * n / (double)c) - pw / 2, 0, n - pw); if (x + pw > s0 && x < s1) continue; g.Box(x, 0, wt + gd - pw, x + pw, top - V(4, 2, 1, 1), wt + gd, W2); g.Box(x, top - V(10, 5, 2, 1), wt, x + pw, top - V(4, 2, 1, 1), wt + gd, W2); for (int k = 0; k < V(14, 7, 3, 0); k++) g.Box(x + V(1, 1, 0, 0), top - V(10, 5, 2, 1) - k - V(4, 2, 1, 1), wt + gd - pw - k - 1, x + pw - V(1, 1, 0, 0), top - V(9, 5, 2, 1) - k, wt + gd - pw - k, W2); } if (stair == 0 || gapA == int.MinValue || true) RailIn(x0, x1, wt + gd - V(3, 2, 1, 1)); if (gapA > int.MinValue) g.Box(gapA, top, wt + gd - V(3, 2, 1, 1), gapB, top + V(20, 10, 5, 3), wt + gd, 0);
            }
            else if (hoard != 3 && walk != 2) { if (kind == 0 || kind == 1 || kind == 12) RailIn(x0, x1, wt - V(4, 2, 1, 1)); else { int hh = V(9, 5, 2, 1), pw = V(6, 3, 1, 1); g.Box(x0, top, wt - pw, x1, top + hh, wt, Stone(top)); if (Q < 2) g.Box(x0, top + hh, wt - pw - 1, x1, top + hh + V(2, 1, 0, 0), wt + 1, T); if (gapA > int.MinValue) g.Box(gapA, top, wt - pw - 1, gapB, top + hh + V(2, 1, 0, 0), wt + 1, 0); } }
            else if (gapA > int.MinValue)
            {
                // the way in from the steps: free up to the beam; a post in it goes with its braces, one at its edge stays whole
                int pw = V(5, 3, 1, 1), arm = V(12, 6, 0, 0); g.Box(gapA, top, wt - pw, gapB, beam, wt, 0);
                foreach (int x in stands) if (x < gapB && x + pw > gapA) { if (2 * x + pw <= 2 * gapA || 2 * x + pw >= 2 * gapB) g.Box(x, top, wt - pw, x + pw, beam, wt, W2); else g.Box(x - arm, beam - V(12, 5, 0, 0), wt - pw, x + pw + arm, beam, wt, 0); }
            }
        }
        /// <summary>A wooden railing along the inner edge of the walk.</summary>
        void RailIn(int x0, int x1, int z)
        {
            if (gapA > int.MinValue && gapA < x1 && gapB > x0) { int a0 = gapA, b0 = gapB; gapA = int.MinValue; RailIn(x0, a0, z); RailIn(b0, x1, z); gapA = a0; gapB = b0; return; } if (x1 - x0 < V(6, 3, 2, 2)) return;
            int h = V(16, 8, 4, 2), pw = V(3, 2, 1, 1), n = x1 - x0, c = Max(1, (int)Round(n / V(28.0, 14, 7, 4))); for (int i = 0; i <= c; i++) { int x = x0 + Clamp((int)Round(i * n / (double)c) - pw / 2, 0, n - pw); g.Box(x, top, z, x + pw, top + h + V(1, 1, 0, 0), z + pw, W2); } void Bar(int y, int hh) { g.Box(x0, y, z, x1, y + hh, z + pw - V(1, 1, 0, 0), W2); } Bar(top + h - V(3, 2, 1, 1), V(3, 2, 1, 1)); if (Q < 3) Bar(top + V(6, 3, 1, 0), V(2, 1, 1, 1));
        }
        /// <summary>A fence of pointed logs with a walk of boards behind it.</summary>
        void Palisade(int x0, int x1, int ends, int stair, int e0, int e1)
        {
            int xa = x0, xb = x1; x0 -= e0; x1 += e1;
            int d = V(12, 6, 3, 2), n = x1 - x0, c = Max(2, (int)Round(n / (double)d)), over0 = V(28, 14, 7, 4); for (int i = 0; i < c; i++)
            {
                int a0 = x0 + i * n / c, a1 = x0 + (i + 1) * n / c, w0 = a1 - a0, up = top + over0 + (int)Round((Hash01(i, seed, x0 >> sh) - 0.5) * V(7, 4, 2, 1)); double h = Hash01(i, 7, seed); byte s0 = h < 0.4 ? S : h < 0.75 ? S2 : D; double r = w0 / 2.0;
                for (int x = 0; x < w0; x++) for (int z = 0; z < d; z++) { double u0 = Abs(x + 0.5 - r), v0 = Abs(z + 0.5 - d / 2.0), q = Q > 1 ? Max(u0, v0) : Sqrt(u0 * u0 + v0 * v0); if (Q == 0 && q > r + 0.3 || Q == 1 && u0 + v0 > r + 1.6) continue; int tip = Q == 3 ? (x == 0 ? 0 : 1) : (int)((r - q) * V(2.2, 2.2, 1.6, 1)); g.Box(a0 + x, 0, z, a0 + x + 1, up + tip, z + 1, s0); }
                if (loops > 1 && i % 5 == 2) { int hw = V(3, 2, 1, 1), xm = a0 + w0 / 2 - hw / 2; g.Box(xm, top + V(16, 8, 3, 2), 0, xm + hw + (hw & 0), top + V(24, 12, 5, 3), d, 0); }
            }
            foreach (int y in new[] { gy + (int)(wh * 0.3), top - V(10, 5, 2, 1) }) g.Box(x0, y, d - V(1, 1, 0, 0), x1, y + V(6, 3, 1, 1), d + V(4, 2, 1, 1), W2); int z1 = Max(wt, d + B(1.4)), pw = V(6, 3, 1, 1), m = Max(1, (int)Round(n / (3.0 * U))); g.Box(x0, top - V(4, 2, 1, 1), d - V(1, 1, 0, 0), x1, top, z1, W);
            for (int i = 0; i <= m; i++) { int x = x0 + Clamp((int)Round(i * n / (double)m) - pw / 2, 0, n - pw); g.Box(x, 0, z1 - pw, x + pw, top - V(4, 2, 1, 1), z1, W2); g.Box(x, top - V(10, 5, 2, 1), d, x + pw, top - V(4, 2, 1, 1), z1, W2); }
            gapA = gapB = int.MinValue; if (stair > 0) { int rise = V(8, 4, 2, 1), st = wh / rise - 1, l = st * rise; bool right = stair == 1; if (l + 2 * U < xb - xa) { void Bit(int t0, int t1, int ya, int yb, int za, int zb, byte c) { int a0 = right ? xb - t1 : xa + t0; g.Box(a0, ya, za, a0 + t1 - t0, yb, zb, c); } Bit(0, U, top - V(4, 2, 1, 1), top, z1, z1 + U, W); Bit(U - pw, U, 0, top - V(4, 2, 1, 1), z1 + U - pw, z1 + U, W2); for (int i = 0; i < st; i++) { int y = top - (i + 1) * rise, t0 = U + i * rise; Bit(t0, t0 + rise, y - V(5, 3, 1, 1), y, z1, z1 + U, W); Bit(t0, t0 + rise, Max(0, y - V(14, 7, 3, 2)), y, z1 + U - V(3, 2, 1, 1), z1 + U, W2); Bit(t0, t0 + rise, Max(0, y - V(14, 7, 3, 2)), y, z1, z1 + V(3, 2, 1, 1), W2); } gapA = right ? xb - U : xa; gapB = gapA + U; } }
            RailIn(x0, x1, z1 - V(3, 2, 1, 1));
        }
        // ---- signs ----
        /// <summary>Whether what is written along the x of this pen is seen the wrong way round.</summary>
        static bool Left(Pen w) { w.Where(0, 0, out int ax, out int az); w.Where(1, 0, out int bx, out int bz); w.Where(0, 1, out int cx, out int cz); return (bx - ax) * (cz - az) - (bz - az) * (cx - ax) > 0; }
        /// <summary>A picture of '#' on a wall, k voxels for every dot.</summary>
        void Stamp(Pen w, int cx2, int y, string[] pic, int k, int z0, int z1, byte c) { bool left = Left(w); int n = pic[0].Length, x0 = (cx2 - n * k) / 2; for (int r = 0; r < pic.Length; r++) for (int x = 0; x < n; x++) if (pic[r][left ? n - 1 - x : x] == '#') w.Box(x0 + x * k, y + (pic.Length - 1 - r) * k, z0, x0 + (x + 1) * k, y + (pic.Length - r) * k, z1, c); }
        static readonly string[] Signs1 = { "#.#...#.# ###...### ###.#.### ######### #.#####.# ####.#### ###...### ###...### ###...###", "...##.... ..####.#. ...###.## ..######. .####.... #.####... ..####... ..##.##.. .##..##..", "...###... ...###... ...###... ######### ######### ######### ...###... ...###... ...###...", ".##...##. ##.#.#.## #.#####.# ######### #.#####.# #..###..# ..#.#.#.. .#.###.#. ...#.#...",
            "....#.... ...###... .#.###.#. ##.###.## ##.###.## .#######. ...###... ..#####.. ....#....", "####.#### #..#.#..# ####.#### #..#.#..# ####.#### #.......# #.......# #.......# #......##", "..###.... ..#.#.... ..###.... ...#..... ...#..... ...#..... ...###... ...#..... ...###...", "....#.... ....#.... ...###... ######### .#######. ..#####.. ..#####.. .###.###. .#.....#.", "######### ......... ######### ######### ......... ######### ######### ......... #########" };
        static readonly int[] SignOf = { 1, 0, 2, 0, 3, 0, 2, 3, 0, 3, 3, 8, 3, 5, 4, 7 };
        /// <summary>A shield on a wall; y: its point, h: its height, what: its picture.</summary>
        void Arms(Pen w, int cx2, int y, int h, int what, bool plate = false)
        {
            int n = Max(2, h * 9 / 10); if (((n ^ cx2) & 1) == 1) n++; int x0 = (cx2 - n) / 2, o = V(2, 1, 1, 1); byte field = C == S ? C2 : C, gold = Mat(g, C == Mat(g, "Plaster") ? "Shale" : "Gold"); if (plate) { w.Box(x0 - V(4, 2, 1, 1), y - V(3, 2, 1, 1), -o, x0 + n + V(4, 2, 1, 1), y + h + V(3, 2, 1, 1), 1, T); w.Box(x0 - V(2, 1, 0, 0), y - V(1, 1, 0, 0), -o, x0 + n + V(2, 1, 0, 0), y + h + V(1, 1, 0, 0), 0, 0); }
            for (int yy = 0; yy < h; yy++) { double v = (yy + 0.5) / h, half = v > 0.5 ? n / 2.0 : n / 2.0 * Sqrt(Max(0, 1 - Sq((0.5 - v) / 0.5) * 0.98)); int d = Max(0, (int)Round(n / 2.0 - half)); if (h < 5) d = yy == 0 && n > 2 ? 1 : 0; w.Box(x0 + d, y + yy, -o, x0 + n - d, y + yy + 1, 1, field); if (Q < 2) { w.Box(x0 + d, y + yy, -o, x0 + d + V(2, 1, 0, 0), y + yy + 1, 1, gold); w.Box(x0 + n - d - V(2, 1, 0, 0), y + yy, -o, x0 + n - d, y + yy + 1, 1, gold); } }
            if (Q < 2) { w.Box(x0, y + h - V(2, 1, 0, 0), -o, x0 + n, y + h, 1, gold); w.Box(x0, y, -o, x0 + n, y + 1, 1, 0 == 0 ? w.Get(x0 + n / 2, y, 0) == 0 ? gold : S : gold); w.Box(cx2 / 2 - 1, y, -o, (cx2 + 1) / 2 + 1, y + 1, 1, gold); }
            int k = Max(1, n / 11); if (n >= 11) Stamp(w, cx2 + ((9 * k ^ cx2) & 1), y + (int)(h * 0.54) - 9 * k / 2 + k / 2, Signs1[what].Split(' '), k, -o - V(1, 1, 0, 0), -o + 1, gold); else if (Q > 1 && n > 3) { int m = 1 + (cx2 & 1 ^ 1); w.Box((cx2 - m) / 2, y + 1, -o, (cx2 + m) / 2, y + h, 1, gold); if (h > 4) w.Box(x0, y + h - 3, -o, x0 + n, y + h - 2, 1, gold); }
        }
        /// <summary>A long cloth hanging on a wall from yt down, with letters under one another or a picture.</summary>
        void Tuch(Pen w, int cx2, int yt, int n, int h, int what, string s0)
        {
            if (((n ^ cx2) & 1) == 1) n++; int x0 = (cx2 - n) / 2, z0 = -V(8, 4, 2, 1), z1 = z0 + 1, y0 = yt - h, b = V(2, 1, 1, 0); while (z0 > -40 && Hit()) { z0--; z1--; } bool Hit() { for (int x = x0; x < x0 + n; x += Max(1, n - 1)) for (int y = y0; y < yt; y += Max(1, h / 9)) if (w.Get(x, y, z0) != 0) return true; return false; } byte ink = Mat(g, C == Mat(g, "Plaster") || C == Mat(g, "DaubYellow") ? "Shale" : "Gold");
            for (int x = 0; x < n; x++) { int e = Min(x, n - 1 - x), cut = Q < 3 ? Max(0, Min(e, n / 2 - e) * V(6, 6, 6, 0) / 10) : 0; w.Box(x0 + x, y0 + cut, z0, x0 + x + 1, yt, z1, C); if (e < b) w.Box(x0 + x, y0 + cut, z0, x0 + x + 1, yt, z1, ink); else if (b > 0) w.Box(x0 + x, y0 + cut, z0, x0 + x + 1, y0 + cut + b, z1, ink); } if (b > 0) w.Box(x0, yt - b, z0, x0 + n, yt, z1, ink);
            w.Box(x0 - V(3, 2, 1, 0), yt, z0, x0 + n + V(3, 2, 1, 0), yt + V(2, 1, 1, 1), z1, W2); for (int s = 0; s < 2; s++) { int x = s == 0 ? x0 : x0 + n - V(2, 1, 1, 1); int far = z1; while (far < V(4, 2, 1, 1) && w.Get(x, yt, far) == 0) far++; w.Box(x, yt, z1, x + V(2, 1, 1, 1), yt + V(2, 1, 1, 1), far, B0); }
            int k = Max(1, (n - 2 * b - 2) / 5); if (s0.Length > 0 && n - 2 * b >= 5) { var rows0 = new List<string[]>(); foreach (char ch in s0) { var q = Letters(ch.ToString()); if (ch != ' ' && q[0].Length > 0) rows0.Add(q); } int each = 8 * k, room = h - 2 * b - n / 3; if (rows0.Count > 0) { while (k > 1 && rows0.Count * 8 * k > room) { k--; each = 8 * k; } if (rows0.Count * each <= room + k) { int y = yt - b - (room - rows0.Count * each) / 2 - V(2, 1, 0, 0); foreach (var q in rows0) { Stamp(w, cx2 + ((q[0].Length * k ^ cx2) & 1), y - 7 * k, q, k, z0, z1, ink); y -= each; } return; } } }
            int kk = (n - 2 * b) / 10; if (kk > 0) { int m = Max(1, (h - n / 2) / (14 * kk)); for (int i = 0; i < Min(2, m); i++) Stamp(w, cx2 + ((9 * kk ^ cx2) & 1), yt - b - V(5, 3, 1, 0) - 9 * kk - i * 14 * kk, Signs1[i == 0 ? 0 : what].Split(' '), kk, z0, z1, ink); } else if (Q > 1 && n > 4) { w.Box(cx2 / 2 - 1, yt - b - 6, z0, (cx2 + 1) / 2 + 1, yt - b - 2, z1, ink); w.Box(x0 + b, yt - b - 5, z0, x0 + n - b, yt - b - 3, z1, ink); }
        }
        // ---- the way through ----
        /// <summary>The way through a wall from z0 to z1: vault, rings of stones, portcullis, leaves.</summary>
        void Way(int z0, int z1, int y, bool plain = false, int hs0 = 0, int hd = -1)
        {
            if (hs0 == 0) hs0 = hs; if (hd < 0) hd = head; int rise = Top(hd, way), lid = hs0 + rise; double r = way / 2.0; byte c = Stone(y); g.Box(-U, 0, z0, way + U, y + lid + V(8, 4, 2, 1), z1, c); if (y > 0) g.Box(0, 0, z0, way, y, z1, P); for (int x = 0; x < way; x++) g.Box(x, y, z0 - B(1), x + 1, y + hs0 + Rise(hd, r, Abs(x + 0.5 - r)), z1 + B(1), 0);
            bool wood = skin == 8; var o = new Win { r = r, h = hs0, head = hd, inside = (p, q) => 0, T = wood ? W2 : T, T2 = wood ? W2 : T == D ? S : D == S ? S2 : skin == 5 || skin == 7 || skin == 3 ? D : S == T ? S2 : S, wedge = Q < 2 && hd > 0 && !wood ? (int)(way / U) * 4 + 3 : 0, key = Q < 2 && !wood, back = V(4, 2, 1, 1), glass = 0, step = plain ? new int[0] : Q == 0 ? new[] { 3, 3, -1, -1, -1, -1, -1, -2 } : Q == 1 ? new[] { 1, -1, -1, -1 } : Q == 2 ? new[] { -1 } : new[] { 0 } }; Put(g.At(0, 0, z0), way, y, o, V(8, 4, 2, 1)); Put(g.At(way, 0, z1, 2), way, y, o, V(8, 4, 2, 1));
            bool deep = z1 - z0 >= 2 * U; int gz = z0 + (deep ? V(16, 8, 4, 2) : V(6, 3, 1, 0)), bt = V(2, 1, 1, 1), per = V(6, 3, 2, 2), low = grate == 4 ? 0 : grate == 3 ? hs0 / 2 : lid - V(13, 7, 4, 2); byte bar = kind == 15 || kind == 2 ? W2 : B0; int doorH(int x) => hs0 + Rise(hd, r, Abs(x + 0.5 - r)); if (grate > 1) for (int x = 0; x < way; x++) { int d = Min(x, way - 1 - x), h = doorH(x); if (d % per == (Q > 1 ? 1 : V(2, 1, 0, 0)) || Q == 0 && d % per == 3) g.Box(x, y + low, gz, x + 1, y + h, gz + bt, bar); for (int yy = low + V(5, 3, 1, 1); yy < h; yy += per + V(1, 1, 1, 0)) g.Box(x, y + yy, gz, x + 1, y + Min(h, yy + V(2, 1, 1, 1)), gz + bt, bar); }
            if (Q < 3 && grate > 1 && grate < 4) for (int s = 0; s < 2; s++) g.Box(s == 0 ? 0 : way - V(1, 1, 0, 0), y, gz - V(1, 0, 0, 0), s == 0 ? V(1, 1, 0, 0) : way, y + hs0, gz + bt + V(1, 0, 0, 0), M);
            int dz = gz + (deep ? V(10, 5, 2, 1) : V(4, 2, 1, 1)), th = V(3, 2, 1, 1); if (a["doors"] == 2) return; byte ir = Mat(g, "Iron"); bool shut = a["doors"] == 1; int half = way / 2; if (!shut && dz + half > z1) half = Max(U, z1 - dz);
            for (int s = 0; s < 2; s++) for (int i = 0; i < half; i++)
                {
                    int x = s == 0 ? i : way - 1 - i, h = shut ? doorH(x) : hs0 - V(1, 1, 0, 0); byte pl = (i / V(5, 3, 2, 1) & 1) == 0 ? W : W2; bool Band0(int yy) => Abs(yy - h * 0.2) < V(2, 1, 1, 0) || Abs(yy - hs0 * 0.75) < V(2, 1, 1, 0); for (int yy = V(1, 1, 0, 0); yy < h; yy++) { bool iron = Q < 3 && Band0(yy) && i < half - V(3, 2, 1, 0), stud = Q == 0 && i % 5 == 2 && yy % 8 == 4; if (shut) g.Box(x, y + yy, dz - (Q < 2 && (iron || stud) ? 1 : 0), x + 1, y + yy + 1, dz + th, iron || stud ? ir : pl); else { int xa = s == 0 ? 0 : way - th; g.Box(xa, y + yy, dz + i, xa + th, y + yy + 1, dz + i + 1, iron ? ir : pl); if (Q < 2 && (iron || stud)) g.Box(s == 0 ? th : way - th - 1, y + yy, dz + i, s == 0 ? th + 1 : way - th, y + yy + 1, dz + i + 1, ir); } }
                }
            if (Q < 2) { if (shut) for (int s = 0; s < 2; s++) g.Box(s == 0 ? 0 : way - 1, y, dz, s == 0 ? 1 : way, y + hs0, dz + th, W2); else for (int s = 0; s < 2; s++) for (int k = 0; k < 2; k++) { int yh = y + (int)(k == 0 ? hs0 * 0.2 : hs0 * 0.75), xa = s == 0 ? 0 : way - th; g.Box(xa, yh - 1, dz - 1, xa + th, yh + 1, dz, ir); } }
        }
        /// <summary>A chain or a rope between two places in one plane across the wall.</summary>
        void Chain(int x, int y0, int z0, int y1, int z1, byte c, int thick = 1) { int n = Max(Abs(y1 - y0), Abs(z1 - z0)); int py = y0, pz = z0; for (int i = 0; i <= n; i++) { int y = y0 + (int)Round((y1 - y0) * i / (double)n), z = z0 + (int)Round((z1 - z0) * i / (double)n); g.Box(x, Min(y, py), z, x + thick, Max(y, py) + 1, z + 1, c); g.Box(x, py, Min(z, pz), x + thick, py + 1, Max(z, pz) + 1, c); py = y; pz = z; } }
        /// <summary>A bridge of boards before a gate; z0: the face of the gate, l: its length.</summary>
        void Deck(int z0, int l, int y, bool chains, int hold)
        {
            int th = V(4, 2, 1, 1), x0 = -V(2, 1, 0, 0), x1 = way + V(2, 1, 0, 0); g.Box(x0, y - th, z0 - l, x1, y, z0, W); if (Q < 3) { int p = V(8, 4, 2, 2); for (int z = z0 - l; z < z0; z += p) g.Box(x0, y - th, z, x1, y, z + V(1, 1, 1, 1), W2); for (int s = 0; s < 2; s++) { int x = s == 0 ? x0 : x1 - V(5, 3, 1, 1); g.Box(x, y - th, z0 - l, x + V(5, 3, 1, 1), y + V(2, 1, 1, 0), z0, W2); } }
            if (chains && Q < 3) for (int s = 0; s < 2; s++) { int x = s == 0 ? x0 + V(1, 1, 0, 0) : x1 - V(3, 2, 1, 1); Chain(x, y + V(1, 0, 0, 0), z0 - l + V(3, 2, 1, 1), hold, z0, B0, V(2, 1, 1, 1)); if (Q < 2) g.Box(x - 1, hold - 2, z0 - 2, x + V(3, 2, 0, 0), hold + V(3, 2, 0, 0), z0 + 1, B0); }
        }
        // ---- gates ----
        int gx0, gx1;
        void Extent()
        {
            int n = gn; bool one = gate == 3 || gate == 4 || gate == 8; if (one) { n = Max(n, gate == 8 ? Max(B(9), way + 4 * U) : way + 2 * U); if (((n - way) / U & 1) == 1) n += U; gx0 = (way - n) / 2; gx1 = gx0 + n; } else { int k = gate == 1 ? 3 * U : gate == 9 ? 3 * U : gate == 6 ? U : gate == 5 ? 2 * U + n : U + n; gx0 = -k; gx1 = way + k; }
        }
        Ring Box0(int x0, int z0, int x1, int z1) => new Ring(B(2.4), new double[] { x0, x1, x1, x0 }, new double[] { z0, z0, z1, z1 });
        /// <summary>Doors from a building over the gate on to the walk of the walls.</summary>
        void Passes(int x0, int x1, int y1) { if (Q > 2 || wt <= U || plan == 5) return; int dz = Min(U, wt - V(6, 3, 1, 1) - U), up = y1 - top; if (up < 3 * U) { int rise = V(8, 4, 2, 1), d = V(12, 6, 3, 2); for (int s = 0; s < 2; s++) { int xa = s == 0 ? x0 - d : x1 - d; g.Box(xa, y1, dz, xa + 2 * d, y1 + B(3.4), dz + U, 0); for (int i = 1; i * rise < up; i++) { int q = i * rise, h = up - q; g.Box(s == 0 ? x0 - q : x1 + q - rise, top, dz, s == 0 ? x0 - q + rise : x1 + q, top + h, dz + U, S2); } } return; } for (int s = 0; s < 2; s++) { int xa = s == 0 ? x0 - V(6, 3, 1, 1) : x1 - U - V(2, 1, 1, 0); g.Box(xa, top, dz, xa + U + V(8, 4, 2, 1), top + 2 * U, dz + U, 0); } }
        void DoGate()
        {
            switch (gate) { case 2: Twin(); break; case 3: GateTower(false); break; case 4: GateTower(true); break; case 5: Gabled0(); break; case 6: Arch0(); break; case 7: High0(); break; case 8: Pavilion(); break; case 9: Portal0(); break; default: House(); break; }
            if (banners) { int n = V(28, 14, 7, 3), yt = top - V(16, 8, 3, 1) - (un > 3 ? V(24, 12, 5, 2) : un == 3 ? V(12, 6, 3, 1) : 0), h = Min(yt - gy - B(0.7), B(5.5)); if (h < B(1.4)) return; if (Q == 0 && n % 2 == 1) n++; if (gate != 5) for (int s = 0; s < 2; s++) { int cx = s == 0 ? gx0 - B(1.3) : gx1 + B(1.3); if (plan == 5) { if (gate == 2 || gate == 7 || gate == 3 || gate == 4) continue; cx = s == 0 ? gx0 + B(1) : gx1 - B(1); } var word = text.Split(new[] { '|', ' ' }, 2, StringSplitOptions.RemoveEmptyEntries); if (word.Length == 1) word = word[0].Length > 5 ? new[] { word[0].Substring(0, (word[0].Length + 1) / 2), word[0].Substring((word[0].Length + 1) / 2) } : new[] { word[0], word[0] }; Tuch(g, 2 * cx, yt, n, h, SignOf[kind], word.Length == 0 ? "" : word[(s == 1) == Left(g) ? 0 : 1]); } }
        }
        /// <summary>A block over the way with long slots above the arch and strips at its sides.</summary>
        void House()
        {
            int x0 = gx0, x1 = gx1, z0 = -2 * U, z1 = wt + U, y1 = top + gup; var r = Box0(x0, z0, x1, z1); r.Fill(g, 0, Over(y1 + B(2)), 0, 9999, 0); Body(r, 0, y1, 0, U); Foot(r, 0, y1); int u0 = a["under"] == 0 ? 5 : a["under"], w0 = V(18, 9, 4, 2), o = V(9, 5, 2, 1); Crest(r, y1, u0, mer, W); int ys = y1 - (u0 == 5 ? V(44, 22, 10, 5) : V(26, 13, 5, 2)), lid = gy + hs + Top(head, way) + V(14, 7, 3, 2);
            var g0 = g; foreach (bool rear in new[] { false, true }) { var q = rear ? g0.At(x0 + x1, 0, z1, 2) : g0.At(0, 0, z0); g = q; for (int s = 0; s < 2; s++) { int x = s == 0 ? -U - w0 + V(2, 1, 0, 0) : way + U - V(2, 1, 0, 0); if (rear) x = x0 + x1 - x - w0; Strip(x, w0, Max(ys, Min(lid, y1)), o); } } g = g0; Way(z0, z1, gy); if (loops > 1) foreach (double e in new[] { 0.55, 2.45 }) Loop(r, e < 1 ? B(e) : r.Ln[0] - B(3 - e), gy + B(2.4), loops, U);
            if (Q < 3) for (int s = 0; s < 2; s++) Loop(r, r.From[2] + r.Ln[2] / 2 + (s == 0 ? -B(1.4) : B(1.4)), lid + V(4, 2, 1, 1), 6, U); if (bridge < 2) Deck(z0 - V(2, 1, 0, 0), B(3.4), V(4, 2, 1, 1), true, gy + hs + V(8, 4, 2, 1)); if (arms && y1 - lid > B(2)) Arms(g.At(0, 0, z0), way, lid, V(26, 13, 6, 3), SignOf[kind]);
            for (int s = 0; s < 2 && gup >= U / 2 && gup < 2 * U; s++) for (int i = 0; i < gup / V(8, 4, 2, 1); i++) { int st = V(8, 4, 2, 1), l = (gup / st - i) * st; g.Box(s == 0 ? x0 - l : x1, top + i * st, V(10, 5, 2, 1), s == 0 ? x0 : x1 + l, top + (i + 1) * st, wt - V(5, 3, 1, 1), W); } if (Q < 3) Flag(x0 + V(12, 6, 3, 2), z1 - V(10, 5, 3, 2), y1, B(4.4));
        }
        /// <summary>The way between two towers.</summary>
        void Twin()
        {
            int z0 = -U, z1 = wt, ym = top + Max(B(1), gup / 2 / U * U), lid = gy + hs + Top(head, way) + V(12, 6, 3, 2); if (kind == 1) z0 = -2 * U; if (kind == 6) ym = top; g.Box(-U, 0, z0, way + U, Over(ym + B(2)), z1, 0); var r = Box0(-U, z0, way + U, z1); Body(r, 0, ym, 0, U); g.Box(-U, ym - V(8, 4, 2, 1), z0, way + U, ym, z1, S);
            if (kind == 1 || kind == 4) { int hh = V(20, 10, 5, 2), yr = ym + hh; Body(r, ym, yr, 0, V(8, 4, 2, 1)); int ov = V(6, 3, 1, 1); Roof(g, -U - B(1), z0 - ov, way + U + B(1), z1 + ov, yr, true, Rows(1.9, V(4, 2, 1, 1)), V(5, 3, 2, 1), R); if (Q < 3) for (int i = 0; i < 2; i++) Loop(r, r.Ln[0] * (0.3 + 0.4 * i), ym - V(8, 4, 1, 1), 6, U); }
            else { Crest(r, ym, a["under"] > 0 ? un : tun, mer, W); int d = V(12, 6, 3, 2); for (int s = 0; s < 2; s++) g.Box(s == 0 ? -U - d : way + U - d, ym, z0 - d, s == 0 ? d - U : way + U + d, ym + B(3.4), z1 + d, 0); }
            foreach (int s in new[] { 0, 1 }) Turm(s == 0 ? -U - gn : way + U, gshape, gn, gup, gtop, plan < 5 ? 3 : 2 - s, tun, hoard > 1); Way(z0, z1, gy); var f = g.At(0, 0, z0); int room = ym - lid; if (room > B(1.6) && (kind == 1 || arms)) { if (kind == 1 && Q < 3) { int h = V(34, 17, 8, 0), dp = V(8, 4, 2, 0); Niche(f, way, lid + V(4, 2, 1, 0), 1.1, h, S, dp); Saint(f, way, lid + V(4, 2, 1, 0), dp, h - V(9, 5, 2, 0), T); } else Arms(f, way, lid + V(4, 2, 1, 1), Min(room - V(10, 5, 2, 1), V(30, 15, 7, 4)), SignOf[kind]); }
            if (kind == 1 && grate > 0 && Q < 2) foreach (int s in new[] { 0, 1 }) { }
        }
        /// <summary>The way through a tower; stages: a second, narrower tower stands on the first.</summary>
        void GateTower(bool stages)
        {
            int x0 = gx0, x1 = gx1, n = x1 - x0, z0 = -2 * U, z1 = Max(wt + U, z0 + n), lid = gy + hs + Top(head, way) + V(12, 6, 3, 2), y1 = stages ? Max(top, (lid + U) / U * U) + U : top + gup; var r = Box0(x0, z0, x1, z1); r.Fill(g, 0, Over(y1 + B(3)), 0, 9999, 0); Body(r, 0, y1, 0, U); Foot(r, 0, y1); var ys = new List<int> { Max(top, (lid + U) / U * U) }; if (!stages) { int m = Max(1, (int)Round((y1 - ys[0]) / (4.0 * U))); for (int i = 1; i <= m; i++) ys.Add(ys[0] + (int)Round((y1 - ys[0]) * i / (double)m / U) * U); } else ys.Add(y1);
            bool white = kind == 7 || kind == 12; if (Q < 3) for (int i = 0; i < ys.Count - 1; i++) { int y = ys[i]; Fill(r, y - V(4, 2, 1, 1), y, -V(3, 2, 1, 1), 1, T); }
            if (Q < 2 && inside) for (int i = 0; i < ys.Count - 1; i++) { r.Fill(g, ys[i] - V(4, 2, 1, 1), ys[i], U, 9999, W); if (i > 0) Ladder((x0 + x1) / 2 + ((i & 1) == 0 ? V(8, 4, 0, 0) : -V(20, 10, 0, 0)), z1 - U, ys[i - 1], ys[i], V(4, 2, 1, 1)); }
            var f = g.At(0, 0, z0); var b = g.At(x0 + x1, 0, z1, 2); int c2 = x0 + x1;
            for (int i = 0; i < ys.Count - 1; i++) { int y = ys[i] + B(1.1), room = ys[i + 1] - ys[i]; if (room < B(2.6)) continue; int kd = kind == 2 || kind == 5 ? 3 : 6; bool two = n >= 7 * U; for (int s = 0; s < 4; s++) { double m = r.From[s] + r.Ln[s] / 2; bool dial = i == ys.Count - 2 && kind == 3 && (s & 1) == 0; if (dial && ys.Count > 2) continue; if (two && kd == 6) { Loop(r, m - B(1.3), y, kd, U); Loop(r, m + B(1.3), y, kd, U); } else Loop(r, m, y, kd, U); } }
            if (kind == 3 && ys.Count > 2) foreach (var q in new[] { f, b }) Dial(q, c2, 2 * (y1 - B(2.3)), V(20, 10, 5, 2), Mat(g, "Plaster"), T, Mat(g, "Lead"), V(2, 1, 1, 1));
            if (kind == 12 && Q < 3) foreach (var q in new[] { f, b }) Blinds(q, x0, x1, lid + V(2, 1, 0, 0), y1 - V(26, 13, 5, 2), way);
            if (stages)
            {
                Crest(r, y1, kind == 12 ? 3 : a["under"] > 0 ? un : tun, mer, W); int kd2 = kind == 12 ? gshape == 1 ? 4 : gshape : gshape == 1 ? 1 : gshape == 3 || gshape == 5 ? 4 : gshape, n2 = n - 2 * (kind == 12 ? V(20, 10, 5, 3) : V(24, 12, 6, 3)), xs = x0 + (n - n2) / 2, zs = z0 + (z1 - z0 - n2) / 2, y2 = y1 + gup; var r2 = Outline(kd2, xs, n2, zs, zs + n2); Body(r2, y1, y2, 0, V(12, 6, 3, 2)); if (Q < 3) { Fill(r2, y1 + gup / 2, y1 + gup / 2 + V(4, 2, 1, 1), -V(2, 1, 1, 1), 1, T); Fill(r2, y2 - V(4, 2, 1, 1), y2, -V(3, 2, 1, 1), 1, T); }
                int th2 = V(12, 6, 3, 2); if (kind == 12) { Around(r2, kd2 == 4 ? 9999 : B(1.6), (s0, i) => { double wr = V(9, 5, 2, 1); int up = Rise(3, wr, 0.5), h = gup - V(20, 10, 4, 2) - up; var o = new Win { r = wr, h = Max(1, h), head = Q > 1 ? 2 : 3, back = V(4, 2, 1, 1), glass = 1, G = T, T = S, inside = (p, q) => 1, step = new int[0] }; r2.Put(g, s0 - (Q > 0 ? 0.5 : 0), y1 + V(8, 4, 2, 1), o, th2); if (Q < 3 && (i & 1) == 0) Loop(r2, s0 - (Q > 0 ? 0.5 : 0), y1 + gup / 3, 2, th2, false); }); }
                else { if (Q < 3) for (int s = 0; s < 4; s++) { double m = kd2 == 1 ? r2.From[s] + r2.Ln[s] / 2 : r2.At(s * PI / 2); Loop(r2, m - B(0.9), y1 + V(22, 11, 5, 3), 6, th2); Loop(r2, m + B(0.9), y1 + V(22, 11, 5, 3), 6, th2); } if (Q < 3 && kd2 == 1 && gup >= B(4)) foreach (int s in new[] { 0, 2 }) Dial(Face(g, xs, zs, xs + n2, zs + n2, s), n2, 2 * (y2 - B(1.35)), V(17, 9, 4, 2), Mat(g, "Shale"), Mat(g, "Gold"), Mat(g, "Gold"), V(2, 1, 1, 1)); }
                if (gtop == 4) { r2.Fill(g, y2 - V(6, 3, 1, 1), y2, 0, 9999, W); Zelt(r2, y2, R, 1, V(6, 3, 1, 0), V(8, 4, 2, 1)); if (Q < 3 && kd2 == 1) foreach (int s in new[] { 0, 1, 2, 3 }) Pinnacle(g, 2 * ((s & 1) == 0 ? xs + V(5, 3, 1, 0) : xs + n2 - V(5, 3, 1, 0)), 2 * (s < 2 ? zs + V(5, 3, 1, 0) : zs + n2 - V(5, 3, 1, 0)), y2, V(5, 3, 1, 1), V(12, 6, 2, 1), V(20, 10, 4, 2), T, T); } else Tops(r2, y2, gtop, kind == 12 ? 3 : 2, mer, false, R, 1, false); if (gtop == 1 && kind == 12) { double q = n2 / 2.0 - V(18, 9, 5, 3); K = S; look = 9; Spire(xs + n2 / 2.0, zs + n2 / 2.0, y2, q, (int)(q * 2.9), 8, false, S, Q < 2 ? D : S); K = R; look = 7; }
            }
            else Tops(r, y1, gtop, tun, mer, hoard > 1, R, 1, true);
            Way(z0, z1, gy); if (!stages || gup > 0) Passes(x0, x1, y1);
            if (gtop == 1 && !stages)
            {
                // round turrets at the corners
                double rr = V(17, 9, 4, 2); var row = Q < 3 ? new Row { head = 0, wide = 0.2, high = 1.4, sill = 0, open = true } : null; foreach (int s in new[] { 0, 1, 2, 3 }) { double cx = (s & 1) == 0 ? x0 + V(2, 1, 0, 0) : x1 - V(2, 1, 0, 0), cz = s < 2 ? z0 + V(2, 1, 0, 0) : z1 - V(2, 1, 0, 0); g.Box((int)(cx - rr) - 2, y1, (int)(cz - rr) - 2, (int)(cx + rr) + 2, y1 + B(3.6), (int)(cz + rr) + 2, 0); Turret(cx, cz, rr, 0, y1 - B(3.6), y1 + V(20, 10, 5, 2), true, 3, row, new int[0], S, R); if (Q < 3 && kind == 2) Drum(g, (int)cx, (int)cz, y1 + V(20, 10, 5, 2), y1 + V(32, 16, 7, 0), V(8, 4, 2, 1), 0, 8, S); if (Q < 3 && kind == 2) Saint(g, 2 * (int)cx, y1 + V(32, 16, 7, 0), (int)cz + V(4, 2, 1, 0), V(26, 13, 6, 0), T); }
            }
            if (arms && Q < 3) { int hh = Min(V(32, 16, 7, 0), ys[0] + B(2) - lid); if (kind == 12) hh = 0; if (hh > V(12, 6, 4, 0)) { if (kind == 7) { int nw = V(22, 11, 5, 0); f.Box((way - nw) / 2 - V(2, 1, 0, 0), lid, -V(2, 1, 1, 0), (way + nw + 1) / 2 + V(2, 1, 0, 0), lid + V(34, 17, 8, 0), 1, T); f.Box((way - nw) / 2 + V(1, 1, 1, 0), lid + V(3, 2, 1, 0), -V(2, 1, 1, 0), (way + nw + 1) / 2 - V(1, 1, 1, 0), lid + V(31, 15, 7, 0), 1, Mat(g, "Gold")); if (Q < 2) Saint(f, way, lid + V(4, 2, 0, 0), 0, V(24, 12, 0, 0), Mat(g, "RedBrick")); else f.Box(way / 2 - 1, lid + 2, -1, (way + 1) / 2 + 1, lid + 5, 1, D); } else if (kind == 2 && Q < 2) { for (int s = -1; s < 2; s++) Arms(f, way + 2 * s * V(26, 13, 0, 0), lid + (s == 0 ? V(12, 6, 0, 0) : 0), V(22, 11, 0, 0), s == 0 ? 0 : 2); } else for (int i = 0; i < (Q < 2 ? 2 : 1); i++) Arms(f.At(0, 0, -i * V(3, 2, 0, 0)), way, lid + V(2, 1, 0, 0), hh, SignOf[kind]); } }
        }
        /// <summary>Tall blind arches over a way and beside it.</summary>
        void Blinds(Pen q, int x0, int x1, int lid, int yt, int w0)
        {
            int n = x1 - x0, c2 = x0 + x1, p = V(28, 14, 7, 0), wd = V(16, 8, 4, 0), m = n / p; if (((wd ^ c2) & 1) == 1) wd++; for (int i = 0; i < m; i++) { int cx2 = c2 + (2 * i - m + 1) * p, xa = (cx2 - wd) / 2, xb = xa + wd; if (xa < x0 + V(8, 4, 2, 0) || xb > x1 - V(8, 4, 2, 0)) continue; bool over0 = xb > -V(10, 5, 2, 0) && xa < w0 + V(10, 5, 2, 0); int y0 = over0 ? lid + V(4, 2, 1, 0) : gy + B(1.4), h = yt - y0; if (h < B(1)) continue; double r = wd / 2.0; var o = new Win { r = r, head = 3, back = V(5, 3, 1, 1), glass = 1, G = T, T = S, inside = (a0, b0) => 1, step = new int[0], h = h - Rise(3, r, 0.5) }; if (Q < 2) o.inside = (a0, b0) => Abs(a0) < V(1.2, 0.6, 0, 0) && b0 < o.h + r * 0.4 ? 3 : 1; o.M = S; o.mull = 1; Put(q, cx2, y0, o, V(6, 4, 2, 1)); }
        }
        /// <summary>Two stout round towers with a stepped gable between them, rows of blind arches and bands of terracotta.</summary>
        void Gabled0()
        {
            int c0 = -2 * U, c1 = way + 2 * U, y1 = top + gup, lid = gy + hs + Top(head, way), z0 = -2 * U, z1 = Max(wt + U, z0 + gn * 3 / 4 / U * U), zt = Min(-2 * U, z1 - gn), th = V(8, 4, 2, 1); var ys = new List<int> { gy, Max(gy + B(4), (lid + V(16, 8, 4, 2) + (text.Length > 0 ? V(4, 9, 6, 0) : 0) + U - 1) / U * U) }; int m = Max(1, (int)Round((y1 - ys[1]) / (3.3 * U))), a1 = ys[1]; for (int i = 1; i <= m; i++) ys.Add(a1 + (int)Round((y1 - a1) * i / (double)m)); y1 = ys[^1];
            void Storeys(Ring r, double step, Func<int, double, bool> skip)
            {
                for (int i = 1; i < ys.Count; i++)
                {
                    int y = ys[i], bh = V(12, 6, 3, 1); Fill(r, y - bh, y, -V(2, 1, 1, 0), 1, T); if (Q < 2) { Fill(r, y - bh + V(3, 1, 0, 0), y - V(3, 1, 0, 0), -V(2, 1, 0, 0), 0, 0); int per = V(12, 6, 0, 0), hh = bh - V(6, 2, 0, 0); double f = r.Disc ? Max(1, Round(r.Len / per)) * per / r.Len : 1; r.Each(-1, 0, (x, z, k, s) => { double q = s * f / per; q = Abs(q - Floor(q) - 0.5) * per; for (int v = 0; v < hh; v++) if (q + Abs(v + 0.5 - hh / 2.0) < V(3, 2, 0, 0) || q > per / 2.0 - 1.1) g.Set(x, y - bh + V(3, 1, 0, 0) + v, z, T); }); } if (i == ys.Count - 1) break;
                    int room = ys[i + 1] - bh - y; double wr = V(8, 4, 2, 1); var o = new Win { r = wr, head = Q > 1 ? 2 : i % 2 == 1 ? 1 : 2, back = V(4, 2, 1, 1), glass = V(2, 1, 1, 1), T = D, T2 = S, G = D, M = T, S = T, step = Q == 0 ? new[] { 0, 0 } : Q == 1 ? new[] { 0 } : new int[0] }; o.h = Max(1, room - V(12, 6, 3, 1) - Rise(o.head, wr, 0.5)); byte white = Mat(g, "Plaster"); Around(r, step, (s0, n) => { if (skip != null && skip(i, s0)) return; s0 = Floor(s0); var o2 = o.Copy(); bool glass0 = n % 3 == 1; o2.G = glass0 ? G : white; int h2 = o2.h; o2.inside = (p, v) => Q < 2 && (Abs(p) < V(1, 0.6, 0, 0) || glass0 && v == h2 / 2) ? 2 : 1; o2.B = glass0 ? white : S; r.Put(g, s0, y + V(6, 3, 1, 1), o2, th); });
                }
            }
            var mid = Box0(c0, z0, c1, z1); mid.Fill(g, 0, y1 + B(4), 0, 9999, 0); Body(mid, 0, y1, 0, U); Foot(mid, 0, y1); Storeys(mid, V(26, 13, 6, 4), (i, s) => !(s < mid.Ln[0] || s > mid.From[2] && s < mid.From[3])); if (Q < 2 && inside) for (int i = 1; i < ys.Count - 1; i++) mid.Fill(g, ys[i] - V(4, 2, 1, 1), ys[i], U, 9999, W);
            // the roof between two stepped gables
            int w0 = c1 - c0, ov = V(5, 3, 1, 1); var lift = Rows(1.9, V(4, 2, 1, 1)); int rise0 = lift(w0 / 2 - 1), gt = V(12, 6, 3, 2); Roof(g, c0, z0 + gt - 1, c1, z1 - gt + 1, y1, false, lift, V(5, 3, 2, 1), R); foreach (bool rear in new[] { false, true })
            {
                var q = rear ? g.At(c1, 0, z1, 2) : g.At(c0, 0, z0); int st = Max(3, w0 / V(28, 14, 7, 3) / 2 + 1); var up = Gable(1, w0, rise0 + V(16, 8, 4, 2), st); for (int x = 0; x < w0; x++) up[x] = Max(up[x], lift(Min(x, w0 - 1 - x)) + V(4, 2, 1, 1)); Raise(q, up, y1, 0, gt, Stone(y1), T, V(3, 2, 1, 1), V(2, 1, 0, 0), true);
                if (Q < 3) for (int i = 0; i < st; i++) for (int s = 0; s < 2; s++) { int nw = V(12, 6, 3, 0), x = w0 / 2 + (s == 0 ? -1 : 1) * i * w0 / 2 / st, cx2 = 2 * x; if (i == 0 && s == 1) continue; if ((nw & 1) == 1) cx2++; int low = Min(up[Clamp(x - nw / 2 - 1, 0, w0 - 1)], up[Clamp(x + nw / 2 + 1, 0, w0 - 1)]) - V(10, 5, 2, 0); if (low < V(18, 9, 4, 0) || x < nw || x > w0 - nw) continue; Niche(q, cx2, y1 + V(6, 3, 1, 0), nw / (double)U, low - V(6, 3, 1, 0), i == 0 ? Mat(g, "Plaster") : Mat(g, "Plaster"), V(4, 2, 1, 1)); }
                // pinnacles on the steps
                for (int i = 0; i < 3; i++) { int x = i == 0 ? w0 / 2 : i == 1 ? V(7, 4, 2, 1) : w0 - V(7, 4, 2, 1), y = y1 + up[Clamp(x, 0, w0 - 1)]; var k = g; g = q; Turret(x, gt / 2, V(6, 3, 1.5, 1), 8, y - 1, y + V(26, 13, 5, 2), false, 5, null, new int[0], Stone(y1), R); g = k; }
            }
            foreach (int s in new[] { 0, 1 }) { var r = new Ring(B(2.4), s == 0 ? gx0 + gn / 2.0 : gx1 - gn / 2.0, zt + gn / 2.0, gn / 2.0); r.Fill(g, 0, y1 + B(8), 0, 9999, 0); Body(r, 0, y1, 0, U); Foot(r, 0, y1); double inA = s == 0 ? PI / 2 : 3 * PI / 2; Storeys(r, V(26, 13, 6, 4), (i, s0) => { double d = Abs(s0 / r.R - inA); return d < 0.72 && z0 > zt + 2; }); if (loops > 1) foreach (double an in new[] { -0.9, -0.3, 0.3, 0.9 }) Loop(r, r.At(an), gy + B(1.7), loops == 2 ? 5 : loops, U); if (Q < 2 && inside) for (int i = 1; i < ys.Count - 1; i++) { r.Fill(g, ys[i] - V(4, 2, 1, 1), ys[i], U, 9999, W); Winding(r, ys[i - 1], ys[i], (i & 1) == 1 ? 0 : PI, V(4, 2, 1, 1)); } int tp = gtop == 1 || gtop == 6 || gtop == 7 || gtop == 9 ? gtop : 0; if (tp > 0) Tops(r, y1, tp, tun, mer, false, R, 1, false); else Dach(r, y1, gtop, R, 1.32, U); if (Q < 3 && gy == 0) { int bx = (int)Floor(r.Cx / U) * U; g.Box(bx, gy, zt + gn - 2 * U, bx + U, gy + 2 * U, zt + gn + 2, 0); } }
            Way(z0, z1, gy); var f = g.At(0, 0, z0); string s1 = text.Length > 0 ? text : kind == 4 && Q == 0 ? "CONCORDIA DOMI|FORIS PAX" : ""; int yy = lid + V(14, 7, 3, 1); byte gold = Mat(g, "Gold"); if (s1.Length > 0) foreach (string one in s1.Split('|')) { var pic = Letters(one); int k = (w0 - 4) / Max(1, pic[0].Length); if (k > 0 && Q < 3) { k = Min(k, 2); int at = yy + (s1.Contains("|") && one == s1.Split('|')[0] ? 9 * k : 0); if (at + 7 * k < ys[1] + V(0, 0, 9, 0)) Stamp(f, way + ((pic[0].Length * k ^ way) & 1), at, pic, k, -1, 0, gold); } }
            if (arms && Q < 3) for (int s = 0; s < 2; s++) Arms(f, s == 0 ? -B(1) : 2 * way + B(1), gy + hs - V(6, 3, 1, 0), V(20, 10, 5, 0), SignOf[kind]);
        }
        /// <summary>A plain arch with a little house or a raised piece of wall over it.</summary>
        void Arch0()
        {
            int x0 = gx0, x1 = gx1, z0 = -U, z1 = wt, y1 = top + gup, lid = gy + hs + Top(head, way) + V(12, 6, 3, 2); var r = Box0(x0, z0, x1, z1); r.Fill(g, 0, Over(y1 + B(2)), 0, 9999, 0); Body(r, 0, y1, 0, U); Foot(r, 0, y1); if (Q < 3) Fill(r, top - V(3, 2, 1, 1), top, -V(2, 1, 1, 1), 1, T); if (Q < 2 && inside) r.Fill(g, top - V(4, 2, 1, 1), top, U, 9999, W); Tops(r, y1, gtop == 8 ? 2 : gtop, un, mer, false, R, 0.8, false);
            if (gup >= 2 * U) { for (int s = 0; s < 2; s++) { double m = r.From[2 * s] + r.Ln[2 * s] / 2; if (r.Ln[2 * s] < B(5)) { if (s > 0 || !arms) Loop(r, m, top + V(12, 6, 3, 1), 6, U); } else if (s == 0 && arms) { Loop(r, m - B(2), top + V(12, 6, 3, 1), 6, U); Loop(r, m + B(2), top + V(12, 6, 3, 1), 6, U); } else { Loop(r, m - B(1), top + V(12, 6, 3, 1), 6, U); Loop(r, m + B(1), top + V(12, 6, 3, 1), 6, U); } } Passes(x0, x1, y1); }
            Way(z0, z1, gy); var f = g.At(0, 0, z0); if (bridge == 3 && Q < 3) for (int s = 0; s < 2; s++) { int x = s == 0 ? -V(7, 4, 2, 1) : way + V(4, 2, 1, 1); f.Box(x, gy + hs, 0, x + V(3, 2, 1, 1), top + V(4, 2, 1, 1), V(8, 4, 2, 1), 0); }
            if (!arms) return; int room = Min(y1 - V(20, 10, 4, 2), lid + V(52, 26, 11, 6)) - lid; if (room < V(16, 8, 5, 3)) return; if (kind == 11 && Q < 3) { int dp = V(8, 4, 2, 1), n = V(24, 12, 6, 0); if (Q < 2) { f.Box((way - n) / 2 - V(8, 4, 0, 0), lid, -V(3, 2, 0, 0), (way + n) / 2 + V(8, 4, 0, 0), lid + room, 0, T); } var o = f.At(0, 0, Q < 2 ? -V(3, 2, 0, 0) : 0); Niche(o, way, lid + V(5, 3, 1, 0), n / (double)U * 0.8, room - V(9, 5, 1, 0), S, dp); Saint(o, way, lid + V(5, 3, 1, 0), dp, (int)(room * 0.68), T); } else Arms(f, way, lid + V(2, 1, 0, 0), Min(room, V(34, 17, 8, 4)), SignOf[kind], Q < 3);
        }
        /// <summary>Two towers joined high up by an arch that carries battlements; the way lies in the wall behind.</summary>
        void High0()
        {
            int y1 = top + gup, x0 = -U, x1 = way + U, lid = gy + hs + Top(head, way) + V(12, 6, 3, 2); var r = Box0(x0, 0, x1, wt); r.Fill(g, 0, Over(y1), 0, 9999, 0); Body(r, 0, top, 0, Min(U, wt / 2)); g.Box(x0, top - V(8, 4, 2, 1), 0, x1, top, wt, P); var w = new Ring(B(2), new double[] { x0, x1 }, new double[] { 0, 0 }, wt); ca = x0; cb = x1; Parapet0(w, top, Under0(w, top, un), mer); ca = int.MinValue; cb = int.MaxValue;
            foreach (int s in new[] { 0, 1 }) Turm(s == 0 ? x0 - gn : x1, gshape, gn, gup, gtop, plan == 5 ? 0 : s + 1, tun, hoard > 1); Way(0, wt, gy); if (arms && top - lid > B(1)) Arms(g, way, lid, V(26, 13, 6, 3), SignOf[kind]);
            // the high arch
            int bz = -B(gshape == 1 ? 1.5 : 1.75), bd = B(1.5), wide = x1 - x0 + 2 * U; double rr = (x1 - x0) / 2.0; int spring = y1 - V(10, 5, 2, 1) - Rise(2, rr, 0.5); var g0 = g; g = g0.At(0, 0, bz); for (int x = x0 - U; x < x1 + U; x++) { double d = Abs(x + 0.5 - (x0 + x1) / 2.0); int low = d > rr ? spring - V(8, 4, 2, 1) : spring + Rise(2, rr, d); for (int z = 0; z < bd; z++) if (g.Get(x, low, z) == 0 || d < rr) { g.Box(x, low, z, x + 1, y1, z + 1, S); if (z == 0 && d <= rr + V(6, 3, 1, 1) && Q < 3) { int t1 = spring + Rise(2, rr, Min(d, rr + 5), V(6, 3, 1, 1)); if (t1 > low) g.Box(x, low, z, x + 1, Min(y1, t1), z + 1, (int)Floor(Atan2(spring + rr - spring, d * Sign0(x + 0.5 - (x0 + x1) / 2.0)) * 9) % 2 == 0 || Q > 1 ? T : S2); } } }
            var top0 = new Ring(B(2), new double[] { x0, x1 }, new double[] { 0, 0 }, bd); ca = x0; cb = x1; g.Box(x0, y1 - V(2, 1, 1, 1), 0, x1, y1, bd, P); Parapet0(top0, y1, 0, mer); ca = int.MinValue; cb = int.MaxValue; g = g0; if (bd + bz < 0 || true) RailIn2(x0, x1, y1, bz + bd - V(4, 2, 1, 1));
        }
        static int Sign0(double v) => v < 0 ? -1 : 1;
        void RailIn2(int x0, int x1, int y, int z) { int was = top; gapA = int.MinValue; top = y; RailIn(x0, x1, z); top = was; }
        // ---- a pavilion with turned-up eaves ----
        /// <summary>A platform with the way through it and a hall on its top.</summary>
        void Pavilion()
        {
            int x0 = gx0, x1 = gx1, z0 = -2 * U, z1 = wt + 2 * U, lid = gy + hs + Top(head, way) + V(12, 6, 3, 2); var r = Box0(x0, z0, x1, z1); r.Fill(g, 0, Over(top + B(4)), 0, 9999, 0); Body(r, 0, top, 0, U); Foot(r, 0, top); Crest(r, top, un, mer, P); int far = covered || hoard == 3 ? V(4, 2, 1, 1) : V(12, 6, 3, 3); if (Q < 3) for (int s = 0; s < 2; s++) g.Box(s == 0 ? x0 - far : x1 - V(12, 6, 3, 2), top, V(16, 8, 3, 2), s == 0 ? x0 + V(12, 6, 3, 2) : x1 + far, top + B(covered || hoard == 3 ? 2.5 : 3), wt - V(8, 4, 2, 1), 0); Way(z0, z1, gy); int n = Min(x1 - x0 - B(5), B(14)); int hx = (n / 2) / V(8, 4, 2, 1) * V(8, 4, 2, 1), hz = Max(B(2), (z1 - z0) / 2 - B(2.6)), cx = (x0 + x1) / 2, cz = (z0 + z1) / 2; Hall(cx - hx, cz - hz, cx + hx, cz + hz, top, gup >= B(7) ? 3 : 2, R); var f = g.At(0, 0, z0); int room = top - lid;
            if (room > B(1.2)) { int bh = V(18, 9, 5, 3), bw0 = V(56, 28, 13, 6); if ((bw0 ^ way) % 2 != 0) bw0++; string[] pic = text.Length > 0 ? Letters(text) : null; if (pic != null) while (bw0 < pic[0].Length + V(6, 4, 2, 2)) bw0 += 2; if (bw0 > x1 - x0 - B(3)) return; f.Box((way - bw0) / 2, lid + V(4, 2, 1, 1), -V(3, 2, 2, 2), (way + bw0) / 2, lid + V(4, 2, 1, 1) + bh, 0, W2); f.Box((way - bw0) / 2 + 1, lid + V(4, 2, 1, 1) + 1, -V(3, 2, 2, 2), (way + bw0) / 2 - 1, lid + V(3, 1, 0, 0) + bh, -V(2, 1, 1, 1), Mat(g, "BlueGlass") == 0 ? W2 : Mat(g, "Shale")); byte gold = Mat(g, "Gold"); if (pic != null) { if (bh > 8) Stamp(f, way + ((pic[0].Length ^ way) & 1), lid + V(4, 2, 1, 1) + (bh - 7) / 2, pic, 1, -V(4, 3, 3, 3), -V(3, 2, 2, 2), gold); } else for (int i = -1; i < 2; i++) { int k = V(1, 1, 0, 0); if (Q == 0) Stamp(f, way + ((9 ^ way) & 1) + i * 34, lid + 4 + 4, Signs1[5].Split(' '), k, -4, -3, gold); else f.Box(way / 2 + i * V(0, 8, 4, 2) - V(0, 2, 1, 1), lid + V(0, 4, 2, 2), -3, way / 2 + i * V(0, 8, 4, 2) + V(0, 2, 1, 0), lid + V(0, 9, 5, 3), -2, gold); } }
        }
        /// <summary>A wooden hall with a walk of columns round it; every storey under a roof with turned-up corners. x0..z1: its walls.</summary>
        void Hall(int x0, int z0, int x1, int z1, int y, int tiers, byte cover)
        {
            while (tiers > 1 && Min(x1 - x0, z1 - z0) - 2 * (tiers - 1) * V(12, 6, 3, 1) < B(2.4)) tiers--;
            int pod = V(6, 3, 1, 1), vr = Min(B(1.25), Max(V(10, 5, 2, 1), (Min(x1 - x0, z1 - z0)) / 4)), ov = V(16, 8, 4, 2); byte lat = Mat(g, "GreenMarble"), pl = Mat(g, "Plaster"); if (Min(x1 - x0, z1 - z0) < B(2.4)) { vr = 0; } g.Box(x0 - vr - V(4, 2, 1, 0), y, z0 - vr - V(4, 2, 1, 0), x1 + vr + V(4, 2, 1, 0), y + pod, z1 + vr + V(4, 2, 1, 0), T); y += pod; int cr = V(5, 3, 1, 1), h = B(3), a0 = x0, a1 = x1, b0 = z0, b1 = z1;
            for (int i = 0; i < tiers; i++)
            {
                bool last = i == tiers - 1; if (i > 0) { h = B(2); } int nx = Max(2, (int)Round((a1 - a0) / (2.0 * U))), nz = Max(1, (int)Round((b1 - b0) / (2.0 * U))), th = V(5, 3, 1, 1); g.Box(a0, y, b0, a1, y + h, b1, 0); Shell(g, a0, b0, a1, b1, y, y + h, th, W2); if (i > 0) { g.Box(a0, y - V(4, 2, 1, 1), b0, a1, y, b1, W2); }
                for (int s = 0; s < 4; s++)
                {
                    var q = Face(g, a0, b0, a1, b1, s); int n = (s & 1) == 0 ? a1 - a0 : b1 - b0, c = (s & 1) == 0 ? nx : nz; for (int k = 0; k < c; k++) { int xa = Edge(n, c, k) + cr, xb = Edge(n, c, k + 1) - cr; if (k == 0) xa = cr + V(1, 0, 0, 0); if (xb - xa < V(6, 3, 1, 1)) continue; int lo = y + (i == 0 ? V(12, 6, 2, 1) : V(5, 3, 1, 1)), hi = y + h - V(10, 5, 2, 1); bool door = i == 0 && (s & 1) == 0 && k == c / 2; if (door) lo = y; q.Box(xa, lo, 0, xb, hi, th, 0); if (door) { if (Q < 3) { q.Box(xa, hi - V(8, 4, 1, 0), 0, xb, hi, th, lat); } continue; } for (int x = xa; x < xb; x++) for (int yy = lo; yy < hi; yy++) { int e = Min(x - xa, xb - 1 - x), v = yy - lo; int p = V(5, 3, 2, 2); bool bar = Q > 1 ? ((x + yy) & 1) == 0 : e % p == 0 || v % p == 0 || yy == hi - 1; q.Box(x, yy, Q > 1 ? 0 : th / 2, x + 1, yy + 1, Q > 1 ? 1 : th / 2 + 1, bar ? lat : Mat(g, "Quartz")); } }
                    for (int k = 0; k <= c; k++) { int x = Clamp(Edge(n, c, k) - cr, 0, n - 2 * cr); q.Box(x, y, -V(1, 1, 0, 0), x + 2 * cr - (Q > 1 ? 1 : 0), y + h, th, W); }
                    q.Box(0, y + h - V(8, 4, 1, 1), -V(1, 1, 0, 0), n, y + h, th, W);
                    if (i == 0 && vr > 0) { int m = n + 2 * vr, xs = -vr, cc = c + (vr >= U ? 0 : 0); for (int k = 0; k <= cc; k++) { int x = xs + Clamp(Edge(m, cc, k) - cr, 0, m - 2 * cr); int w2 = Q > 1 ? 1 : 2 * cr; if (Q > 1 && k == cc) x = xs + m - 1; q.Box(x, y, -vr, x + w2, y + h, -vr + w2, W); if (Q < 2) q.Box(x - 1, y, -vr - 1, x + w2 + 1, y + V(4, 2, 0, 0), -vr + w2 + 1, T); } q.Box(xs, y + h - V(8, 4, 1, 1), -vr, xs + m, y + h, -vr + V(6, 3, 1, 1), W); if (Q < 2) for (int k = 0; k < cc; k++) { int xa = xs + Edge(m, cc, k), xb = xs + Edge(m, cc, k + 1); if ((s & 1) == 0 && k == cc / 2) continue; q.Box(xa, y + V(12, 6, 0, 0), -vr + V(2, 1, 0, 0), xb, y + V(14, 7, 0, 0), -vr + V(4, 2, 0, 0), W); for (int x = xa; x < xb; x += V(6, 3, 0, 0)) q.Box(x, y, -vr + V(2, 1, 0, 0), x + V(2, 1, 0, 0), y + V(12, 6, 0, 0), -vr + V(4, 2, 0, 0), W); } }
                }
                // brackets under the eaves
                int out0 = i == 0 ? vr : 0; y += h; int bh = V(10, 5, 1, 1); if (Q < 3) { g.Box(a0 - out0, y, b0 - out0, a1 + out0, y + bh, b1 + out0, W2); for (int s = 0; s < 4; s++) { var q = Face(g, a0 - out0, b0 - out0, a1 + out0, b1 + out0, s); int n = ((s & 1) == 0 ? a1 - a0 : b1 - b0) + 2 * out0; for (int x = 0; x < n; x++) { int p = V(12, 6, 2, 2), e = Min(x, n - 1 - x) % p; if (Q == 2) { if (e == 0) q.Box(x, y, -1, x + 1, y + 1, 0, lat); continue; } if (e < p / 2) { q.Box(x, y + bh / 2, -V(6, 3, 0, 0), x + 1, y + bh, 0, lat); if (e > 0 && e < p / 2 - 1) q.Box(x, y, -V(3, 2, 0, 0), x + 1, y + bh / 2, 0, pl); } } } y += bh; }
                int inset = last ? 0 : V(12, 6, 3, 1), i0 = a0 + inset, i1 = a1 - inset, j0 = b0 + inset, j1 = b1 - inset; y = Eaves(a0 - out0, b0 - out0, a1 + out0, b1 + out0, y, ov, last, i0, j0, i1, j1, cover); a0 = i0; a1 = i1; b0 = j0; b1 = j1;
            }
        }
        /// <summary>A roof with turned-up corners over walls x0..z1. whole: a hipped roof with gables on it; otherwise a skirt that leans on the walls i0..j1 above it. Gives the height at which it ends.</summary>
        int Eaves(int x0, int z0, int x1, int z1, int y, int ov, bool whole, int i0, int j0, int i1, int j1, byte c)
        {
            int ax = x0 - ov, bx = x1 + ov, az = z0 - ov, bz = z1 + ov; bool alongX = bx - ax >= bz - az; int half = Min(bx - ax, bz - az) / 2, thick = V(5, 3, 1, 1), cu = V(12, 6, 3, 1), l = Max(B(2), half), gs = whole ? Max(ov + V(12, 6, 3, 1), half * 5 / 10) : 9999, run = V(3, 2, 1, 1), most = 0; double e9 = Max(1, half); int Lf(int e) { double q = Min(e, half) / run * run + run; return Max(1, (int)Round(q * 0.42 + q * q * 0.5 / e9)); }
            for (int x = ax; x < bx; x++) for (int z = az; z < bz; z++)
                {
                    int p = Min(x - ax, bx - 1 - x), q = Min(z - az, bz - 1 - z), e = Min(p, q), f = Max(p, q), end = alongX ? p : q, side = alongX ? q : p; if (!whole && x >= i0 && x < i1 && z >= j0 && z < j1) continue; bool gable = whole && end >= gs; int d = gable ? side : e; double up = cu * Pow(Max(0, 1 - f / (double)l), 2.2) * Max(0, 1 - e / (ov * 1.6)); int t0 = Lf(d) + (int)Round(up), lo = Min(t0 - thick, d > 0 ? Lf(d - 1) + (int)Round(up) - 1 : 99); if (gable && end == gs && side > gs - 1) lo = Min(lo, Lf(gs - 1) - 1); if (up > 0.3) lo = Min(lo, Lf(d) + (int)Round(cu * Pow(Max(0, 1 - (f + 1) / (double)l), 2.2) * Max(0, 1 - e / (ov * 1.6))) - 1);
                    if (whole && (alongX ? x >= x0 && x < x1 && (z == z0 || z == z1 - 1) : z >= z0 && z < z1 && (x == x0 || x == x1 - 1))) lo = Min(lo, 0); if (Q > 1) lo = Min(lo, t0 - 1); bool hipR = Q < 3 && !gable && Abs(p - q) < V(3, 2, 1, 1) && e < gs + 2; byte cc = c; if (gable && end == gs && side > gs + V(3, 2, 1, 1)) { g.Box(x, y + lo, z, x + 1, y + t0 - V(6, 3, 1, 1), z + 1, W); lo = t0 - V(6, 3, 1, 1); } g.Box(x, y + lo, z, x + 1, y + t0 + (hipR ? V(3, 1, Q == 2 ? 0 : 0, 0) : 0), z + 1, cc); if (Q < 2 && !hipR && !gable && (alongX && q <= p || !alongX && q <= p ? (x - ax) : (z - az)) % V(6, 3, 1, 1) == 0) g.Set(x, y + t0 - 1, z, 0 == 0 ? c : c); most = Max(most, t0);
                    if (e < V(3, 2, 1, 0) && Q < 3) g.Box(x, y + t0 - thick, z, x + 1, y + t0 - thick + V(2, 1, 1, 1), z + 1, W2);
                }
            // walls up to the roof, the ridge and its beasts
            if (whole) { int rw = V(4, 2, 1, 1), rh = V(8, 4, 1, 1), ra = (alongX ? ax : az) + gs - V(2, 1, 0, 0), rb = (alongX ? bx : bz) - gs + V(2, 1, 0, 0), mid = alongX ? (ax + bx) / 2 : (az + bz) / 2, hr = V(12, 6, 3, 1); ra = Min(ra, mid - hr); rb = Max(rb, mid + hr); int m2 = alongX ? az + bz : ax + bx, y1 = y + Lf(half - 1); byte rc = D == c ? T : D; int m0 = (m2 - rw - (m2 & 1)) / 2, m1 = m0 + rw + (m2 & 1) + (Q > 1 && (m2 & 1) == 0 ? 1 : 0); void Bit(int a0, int a1, int ya, int yb) { if (alongX) g.Box(a0, ya, m0, a1, yb, m1, rc); else g.Box(m0, ya, a0, m1, yb, a1, rc); } Bit(ra, rb, y1 - V(3, 2, 1, 1), y1 + rh); if (Q < 3) for (int s = 0; s < 2; s++) { int e = s == 0 ? ra : rb; for (int k = 0; k < V(10, 5, 2, 0); k++) { int xx = s == 0 ? e + k : e - k - 1; Bit(xx, xx + 1, y1 + rh - 1, y1 + rh + V(12, 6, 2, 0) - Abs(k - V(3, 1, 0, 0)) * V(12, 12, 10, 0) / 10); } } return y1; }
            int ea = Min(i0 - ax, j0 - az); g.Box(i0, y - V(4, 2, 1, 1), j0, i1, y + Lf(Max(0, ea - 1)), j1, W2); return y + Lf(Max(0, ea - 1));
        }
        // ---- the portal of a fort ----
        void Portal0()
        {
            int x0 = gx0, x1 = gx1, z0 = -U, z1 = Max(wt, 3 * U), n = x1 - x0, lid = gy + hs + Top(head, way), ye = Max(lid + V(10, 5, 3, 2), top - V(24, 12, 5, 3)); var r = Box0(x0, z0, x1, z1); r.Fill(g, 0, Over(top + B(4)), 0, 9999, 0); Body(r, 0, top, 0, U); Foot(r, 0, top); g.Box(x0, top - V(8, 4, 2, 1), z0, x1, top, z1, S); var f = g.At(x0, 0, z0); byte wasT = T; if (Q < 2) Rustic(f, n, gy + V(12, 6, 0, 0), ye); Way(z0, z1, gy); if (Q > 1) for (int y = gy + 2; y < ye; y += 2) for (int s = 0; s < 2; s++) { int pw = V(0, 0, 3, 1); f.Box(s == 0 ? -x0 - 1 - pw - 1 : -x0 + way + 1 + 1, y, 0, s == 0 ? -x0 - 2 : -x0 + way + 2 + pw, y + 1, 1, T); }
            // paired columns on high feet, an entablature with triglyphs, a gable with arms
            int foot = V(24, 12, 5, 2), cr = V(6, 3, 1, 1), cw = Q > 1 ? V(0, 0, 2, 1) : 2 * cr; var at = new[] { B(0.55), B(1.95) }; foreach (int s in new[] { 0, 1 }) { int pa = s == 0 ? at[0] - cr - V(4, 2, 1, 0) : n - at[1] - cr - V(4, 2, 1, 0), pb = s == 0 ? at[1] + cr + V(4, 2, 1, 0) : n - at[0] + cr + V(4, 2, 1, 0), d = V(14, 7, 3, 1); f.Box(pa, 0, -d, pb, gy + foot, 0, S); if (Q < 3) { f.Box(pa - V(1, 1, 0, 0), gy + foot - V(4, 2, 1, 1), -d - V(2, 1, 0, 0), pb + V(1, 1, 0, 0), gy + foot, 0, T); f.Box(pa - V(1, 1, 0, 0), gy, -d - V(2, 1, 0, 0), pb + V(1, 1, 0, 0), gy + V(4, 2, 0, 0), 0, T); } foreach (int q in at) { int cx = s == 0 ? q : n - q; if (Q < 2) Column(f, cx, -V(7, 4, 0, 0), gy + foot, ye, cr, 0, T); else f.Box(cx - cw / 2, gy + foot, -V(0, 0, 2, 1), cx - cw / 2 + cw, ye, 0, T); } }
            int[] o0 = Q == 0 ? new[] { 14, 14, 14, 15, 13, 13, 13, 13, 13, 13, 13, 15, 16, 17, 18, 19 } : Q == 1 ? new[] { 7, 7, 8, 6, 6, 6, 8, 9 } : Q == 2 ? new[] { 3, 3, 4 } : new[] { 1, 2 }; int eh = o0.Length; for (int i = 0; i < eh; i++) f.Box(0, ye + i, -o0[i], n, ye + i + 1, 0, T); if (Q < 2) for (int x = n / 2 % V(12, 6, 0, 0); x < n; x += V(12, 6, 0, 0)) f.Box(x - V(2, 1, 0, 0), ye + V(4, 3, 0, 0), -V(14, 7, 0, 0), x + V(2, 1, 0, 0), ye + V(11, 6, 0, 0), 0, S2);
            int yp0 = ye + eh, ga = B(1.2), rise = V(34, 17, 8, 4); f.Box(ga, yp0, -V(3, 2, 1, 1), n - ga, yp0 + V(8, 4, 2, 1), V(16, 8, 4, 2), S); Triangle(f, ga - V(4, 2, 1, 0), n - ga + V(4, 2, 1, 0), yp0 + V(8, 4, 2, 1), -V(5, 3, 1, 1), V(16, 8, 4, 2), rise, !arms); f.Box(0, yp0, V(0, 0, 0, 0), n, Max(yp0, top), V(16, 8, 4, 2), S); if (arms) Arms(f.At(0, 0, -V(3, 2, 1, 1)), n, yp0 + V(10, 5, 2, 1), Min(V(24, 12, 5, 3), rise - V(8, 4, 2, 1)), SignOf[kind]);
            foreach (int s in new[] { 0, 1 }) { int cx = s == 0 ? at[0] : n - at[0]; f.Box(cx - V(5, 3, 1, 1), yp0, -V(12, 6, 3, 2), cx + V(5, 3, 1, 0), yp0 + V(8, 4, 1, 1), 0, T); for (int i = 0; i < V(26, 13, 6, 3); i++) { double e = V(4, 2, 1, 0.5) * (1 - i / V(30.0, 15, 8, 9)); int a0 = (int)Round(cx - e), b0 = Max(a0 + 1, (int)Round(cx + e)), zc = -V(6, 3, 1, 1); f.Box(a0, yp0 + V(8, 4, 1, 1) + i, (int)Round(zc - e), b0, yp0 + V(9, 5, 2, 2) + i, Max((int)Round(zc - e) + 1, (int)Round(zc + e)), T); } if (Q < 2) Ballat((x0 + cx) * 2, 2 * (z0 - V(6, 3, 0, 0)), yp0 + V(34, 17, 0, 0), V(3, 1.5, 0, 0), Mat(g, "Gold")); }
            if (bridge == 3 && Q < 3) { int l = B(3.6), yb = lid + V(5, 3, 2, 0); foreach (int s in new[] { 0, 1 }) { int x = s == 0 ? V(3, 2, 1, 0) : way - V(9, 5, 2, 0); g.Box(x, yb, z0 - l, x + V(6, 3, 1, 0), yb + V(6, 3, 1, 0), z0 + V(6, 3, 1, 0), W2); Chain(x + V(2, 1, 0, 0), gy, z0 - l + V(2, 1, 0, 0), yb, z0 - l + V(2, 1, 0, 0), B0, V(2, 1, 1, 0)); } }
        }
        // ---- before the gate ----
        /// <summary>A lane between two walls with a gate of its own at its end; z1: where it meets the main gate. Gives how far it goes.</summary>
        int Court(int z1)
        {
            int l = B(7), z0 = z1 - l, hb = Max(Max(B(3), Min(wh - U, B(4))), (Top(head, way) + B(1.5) + U - 1) / U * U), y1 = gy + hb, m = B(2), pt = V(8, 4, 2, 1); foreach (int s in new[] { 0, 1 }) { int xa = s == 0 ? -2 * U : way + U; var r = Box0(xa, z0, xa + U, z1 + U / 2); Body(r, 0, y1, 0, 9999); Foot(r, 0, y1); if (Q < 3) Fill(r, y1 - V(3, 2, 1, 1), y1, -V(2, 1, 1, 0), 0, T); var q = Box0(xa, z0, xa + U, z1); Parapet0(new Ring(m, new double[] { 0, l }, new double[] { 0, 0 }, U), 0, 0, 1, s == 0 ? g.At(xa, y1, z1, 1) : g.At(xa + U, y1, z0, 3)); }
            // the outer gate
            int x0 = -3 * U, x1 = way + 3 * U, zf = z0 - 2 * U, yt = y1 + U, was = hs, h0 = Min(hs, hb - Top(head, way) - V(8, 4, 2, 1)); var b = Box0(x0, zf, x1, z0 + V(1, 1, 1, 1)); Body(b, 0, yt, 0, U); Foot(b, 0, yt); Crest(b, yt, un > 1 ? un > 3 ? 3 : un : 2, mer == 10 ? 1 : mer, P); int gr = grate; if (grate > 1) grate = 1; Way(zf, z0 + 1, gy, false, Max(U, h0)); grate = gr;
            double rr = V(15, 8, 4, 2); foreach (int s in new[] { 0, 1 }) { double cx = s == 0 ? x0 + V(2, 1, 0, 0) : x1 - V(2, 1, 0, 0), cz = zf + V(2, 1, 0, 0); g.Box((int)(cx - rr) - 2, yt, (int)(cz - rr) - 2, (int)(cx + rr) + 2, yt + B(3.6), (int)(cz + rr) + 2, 0); Turret(cx, cz, rr, 0, yt - B(2.6), yt + V(16, 8, 4, 2), true, 3, Q < 3 ? new Row { head = 0, wide = 0.2, high = 1, sill = 0, open = true } : null, new int[0], S, R); if (loops > 1) Loop(b, s == 0 ? B(1.1) : b.Ln[0] - B(1.1), gy + B(1.6), loops, U); }
            if (arms && Q < 3) Arms(g.At(0, 0, zf), way, gy + Max(U, h0) + Top(head, way) + V(14, 7, 3, 1), Min(V(22, 11, 5, 0), yt - gy - Max(U, h0) - Top(head, way) - V(18, 9, 4, 1)), SignOf[kind]); return zf;
        }
        void Parapet0(Ring r, int y, int o, int kd, Pen q) { var was = g; g = q; int c0 = cut0; cut0 = skin == 9 ? -99999 : cut0; Parapet0(r, y, o, kd); cut0 = c0; g = was; }
        /// <summary>A round fort before the gate with seven turrets and a covered neck. z1: where it meets the main gate.</summary>
        int Barbican0(int z1)
        {
            double cx = way / 2.0; int neck = B(3), rr = B(7.5), zc = z1 - neck - rr + B(1), hb = Max(Max(B(4), Min(wh - U, B(6))), (Top(head, way) + B(1.5) + V(16, 8, 4, 2) + U - 1) / U * U), y1 = gy + hb, th = V(8, 4, 2, 1); foreach (int s in new[] { 0, 1 }) { int xa = s == 0 ? -2 * U : way + U; var w = Box0(xa, zc + rr - 2 * U, xa + U, z1 + U / 2); Body(w, 0, y1 - U, 0, 9999); Parapet0(new Ring(B(2), new double[] { 0, neck + 2 * U }, new double[] { 0, 0 }, U), 0, 0, 1, s == 0 ? g.At(xa, y1 - U, z1, 1) : g.At(xa + U, y1 - U, z1 - neck - 2 * U, 3)); }
            var r = new Ring(B(2.4), cx, zc, rr); r.Fill(g, 0, y1 + B(3), 0, 9999, 0); Body(r, 0, y1, 0, U); Foot(r, 0, y1); int o = Under0(r, y1, 4), hh = V(34, 17, 8, 4), ring = B(2.2); Fill(r, y1 - V(6, 3, 1, 1), y1, -(Q < 2 ? 0 : o), ring, W); if (Q < 2) for (int i = 0; i < 24; i++) { double an = (i + 0.5) * PI / 12; int px = (int)Round(cx + Sin(an) * (rr - ring + 3)), pz = (int)Round(zc - Cos(an) * (rr - ring + 3)); if (Abs(px - cx) < way / 2 + U / 2) continue; g.Box(px - V(3, 2, 0, 0), 0, pz - V(3, 2, 0, 0), px + V(3, 2, 0, 0), y1 - V(6, 3, 0, 0), pz + V(3, 2, 0, 0), W2); }
            var top0 = r.Grow(o); int was = skin; Body(top0, y1, y1 + hh, 0, th); Around(top0, B(2.4), (s0, i) => Loop(top0, s0, y1 + V(10, 5, 2, 1), 5, th)); int me = mer; Parapet0(top0, y1 + hh - V(6, 3, 1, 0), 0, 7); if (Q < 2) Fill(top0, y1 + hh - V(10, 5, 0, 0), y1 + hh - V(6, 3, 0, 0), 0, V(16, 8, 0, 0), W);
            for (int k = 0; k < 2; k++) Around(r, B(2.6), (s0, i) => { double an = s0 / rr; if (Abs(an - Round(an / PI) * PI) * rr < way / 2 + B(1.2)) return; if ((i & 1) == k) Loop(r, s0, gy + B(1.3) + k * B(2.2), 5, U); });
            double tr = V(17, 9, 4, 2); for (int i = 0; i < 7; i++) { double an = i * 2 * PI / 7; int tx = (int)Round(cx + Sin(an) * (rr + o - V(6, 3, 1, 1))), tz = (int)Round(zc - Cos(an) * (rr + o - V(6, 3, 1, 1))); int y0 = y1 - V(20, 10, 4, 2); g.Box(tx - (int)tr, y0, tz - (int)tr, tx + (int)tr, y1 + hh + V(6, 3, 1, 1), tz + (int)tr, 0); Turret(tx, tz, tr, i % 2 == 0 ? 8 : 0, y0 - (int)(tr * 0.6), y1 + hh + V(34, 17, 8, 4), true, i % 2 == 0 ? 5 : 0, Q < 3 ? new Row { head = 2, wide = 0.3, high = 1, sill = 0, open = true } : null, new[] { y1 + hh + V(6, 3, 1, 1) }, Stone(y1), R); }
            // the ways in and out
            int hs0 = Min(hs, hb - Top(head, way) - V(16, 8, 4, 2)); int gr = grate, zf = zc - rr; grate = 1; int zq = zf + (int)Ceiling(rr - Sqrt(Max(0, Sq(rr) - Sq(way / 2.0 + U)))); var keep = Box0(-2 * U, zf - V(8, 4, 2, 1), way + 2 * U, zf + 2 * U); Body(keep, 0, gy + hs0 + Top(head, way) + V(14, 7, 3, 2), 0, 9999); Way(zf - V(8, 4, 2, 1), zf + 2 * U, gy, false, hs0); if (arms && Q < 3) Arms(g.At(0, 0, zf - V(8, 4, 2, 1)), way, gy + hs0 + Top(head, way) + V(2, 1, 0, 0), V(12, 6, 3, 0), SignOf[kind]); grate = gr; for (int x = 0; x < way; x++) { double d = Abs(x + 0.5 - way / 2.0); g.Box(x, gy, zc + rr - 3 * U, x + 1, gy + hs0 + Rise(head, way / 2.0, d), z1, 0); } return zf - V(8, 4, 2, 1);
        }
        /// <summary>A second wall outside, lower and thinner, with a way of its own.</summary>
        void Outer0(int x0, int x1, bool free)
        {
            int zo = -B(5), was = wh, wasT = wt, wasM = mer, wasU = un, wasW = walk, wasB = back, wasH = hoard, wasF = face, wasL = loops, tp = top, c0 = cut0; wh = Max(B(3), (int)(wh * 0.6 / U) * U); top = gy + wh; wt = 2 * U; mer = mer == 10 ? 10 : mer; un = Min(un, 2); walk = 1; back = 1; hoard = 1; face = kind == 9 ? 1 : face; cut0 = gy + wh / 2 / U * U; if (loops == 6) loops = 2; var g0 = g; g = g0.At(0, 0, zo); int fr = free ? 3 : 0, a0 = -2 * U, a1 = way + 2 * U; Curtain(x0, a0, fr & 1, 0); Curtain(a1, x1, fr & 2, 0);
            int tw = B(4), step = B(9); foreach (int s in new[] { 0, 1 }) { int la = s == 0 ? a0 - x0 : x1 - a1, c = Max(0, (la - B(3)) / step); for (int i = 0; i < c; i++) { int d = (la * (2 * i + 1) / (2 * c) - tw / 2) / U * U, x = s == 0 ? a0 - d - tw : a1 + d; Turm(x, 3, tw, 0, 1, 0, un, false); } }
            // its gate: an arch in a raised piece
            int h0 = hs; var r = Box0(a0, -U, a1, wt); int y1 = top + U; r.Fill(g, 0, y1, 0, 9999, 0); Body(r, 0, y1, 0, U); Foot(r, 0, y1); Crest(r, y1, 2, mer == 10 ? 1 : mer, P); int gr = grate; grate = 1; Way(-U, wt, gy, false, Max(U, Min(hs, y1 - gy - Top(head, way) - V(16, 8, 4, 2)))); grate = gr; hs = h0; g = g0; wh = was; wt = wasT; mer = wasM; un = wasU; walk = wasW; back = wasB; hoard = wasH; face = wasF; loops = wasL; top = tp; cut0 = c0;
        }
        /// <summary>The ditch before the wall: its outer edge, and a bridge over it from z0, the face of the gate.</summary>
        void Moat(int x0, int x1, int z0)
        {
            int zb = Min(z0 - B(7), nose - 3 * U) / U * U, th = U, side = V(5, 3, 1, 1); g.Box(x0, 0, zb - th, x1, gy - V(2, 1, 0, 0), zb, S2); if (Q < 3) g.Box(x0, gy - V(2, 1, 1, 0), zb - th - V(1, 0, 0, 0), x1, gy, zb + V(2, 1, 1, 0), T); else g.Box(x0, gy - 1, zb - th, x1, gy, zb, S2); int a0 = -V(12, 6, 3, 1), a1 = way + V(12, 6, 3, 1), open0 = bridge == 3 ? B(3) : 0, from = z0 - open0, n = from - zb, c = Max(1, (int)Round(n / (3.4 * U)));
            // arches of the bridge
            int slab = V(8, 4, 2, 1); double pier = V(16, 8, 4, 2), span = (n - (c - 1) * pier - (open0 > 0 ? pier : 0)) / c, rr = span / 2; for (int z = zb; z < from; z++) { double q = z + 0.5 - zb, f = q % (span + pier); bool solid = f >= span; int up = solid ? 0 : Max(0, Min(gy - slab, (int)(Sqrt(Max(0, 1 - Sq((f - rr) / rr))) * Min(rr, gy - slab)) + Max(0, gy - slab - (int)rr))); g.Box(a0, up, z, a1, gy, z + 1, S); if (Q < 3 && !solid && up < gy - slab + 1) { g.Box(a0 - V(1, 1, 0, 0), up, z, a0, Min(gy, up + V(5, 3, 1, 1)), z + 1, T); g.Box(a1, up, z, a1 + V(1, 1, 0, 0), Min(gy, up + V(5, 3, 1, 1)), z + 1, T); } }
            for (int i = 0; i < c && Q < 3; i++) { if (i == c - 1 && open0 == 0) break; int za = zb + (int)Round(span + i * (span + pier)), zc = za + (int)pier; for (int k = 0; k < (int)pier / 2; k++) { g.Box(a0 - k - 1, 0, za + k, a0, gy - slab - V(4, 2, 1, 1) - k, zc - k, S); g.Box(a1, 0, za + k, a1 + k + 1, gy - slab - V(4, 2, 1, 1) - k, zc - k, S); } }
            int hh = V(14, 7, 3, 2); foreach (int s in new[] { 0, 1 }) { int xa = s == 0 ? a0 : a1 - side; g.Box(xa, gy, zb - th, xa + side, gy + hh, from, S); if (Q < 3) g.Box(xa - V(1, 1, 0, 0), gy + hh, zb - th - V(1, 1, 0, 0), xa + side + V(1, 1, 0, 0), gy + hh + V(3, 2, 1, 0), from, T); if (Q < 2) { int px = xa - V(2, 1, 0, 0); g.Box(px, gy, zb - th - V(4, 2, 0, 0), px + side + V(4, 2, 0, 0), gy + V(24, 12, 0, 0), zb - th + V(6, 3, 0, 0), S); Ballat(2 * px + side + V(4, 2, 0, 0), 2 * (zb - th) + V(2, 1, 0, 0), gy + V(24, 12, 0, 0), V(5, 2.5, 0, 0), T); } } g.Box(a0 + side, gy - V(2, 1, 1, 0), zb - th, a1 - side, gy, from, P);
            if (open0 > 0) { int hold = gy + hs + V(10, 5, 2, 1); Deck(z0, open0, gy, gate != 9 && a["doors"] != 1, hold); if (a["doors"] == 1 && false) { } }
        }
        /// <summary>The ground of the town behind a wall that stands over a ditch.</summary>
        void Ground0(int x0, int x1) { if (gy == 0 || Q == 0) return; int z0 = wt, z1 = wt + B(3); for (int z = z0; z < z1; z++) for (int x = x0; x < x1; x++) { bool rim = z == z1 - 1 || x == x0 || x == x1 - 1; if (rim && z < z1) { for (int y = 0; y < gy; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, S2); } else for (int y = gy - V(4, 2, 1, 1); y < gy; y++) if (g.Get(x, y, z) == 0) g.Set(x, y, z, P); } }
        /// <summary>Paving before the gate, in it and behind it.</summary>
        void Road(int z0, int z1) { if (!street) return; int th = V(2, 1, 1, 1), e = V(8, 4, 2, 1); int y0 = gy > 0 ? gy : 0; for (int x = -e; x < way + e; x++) for (int z = z0; z < z1; z++) { if (g.Get(x, y0, z) != 0 || gy > 0 && g.Get(x, gy - 1, z) == 0) continue; bool curb = x < 0 || x >= way; g.Box(x, y0, z, x + 1, y0 + th, z + 1, curb ? T : Hash01(x >> sh, z >> sh, 9) < 0.3 ? S2 : P); } }
        // ---- the whole ----
        /// <summary>Walls and towers from x0 to x1. towards: which end touches the gate (1 the right, 2 the left, 0 none); e0, e1: how far the wall goes on into what stands at its ends.</summary>
        void Stretch(int x0, int x1, int free, int towards, int e0, int e1)
        {
            int n = x1 - x0, c = 0, need = every == 4 ? B(4) : B(6); if (every > 2) { c = (n - need) / (tn + need); if (every == 3) c = Min(c, Max(1, n / B(14))); c = Max(0, c); } int rest = (n - c * tn) / U, x = x0; var at = new int[c]; for (int i = 0; i <= c; i++)
            {
                int l = (rest * (i + 1) / (c + 1) - rest * i / (c + 1)) * U; if (i == c) l = x1 - x; int st = towards == 1 && i == c ? 1 : towards == 2 && i == 0 ? 2 : 0; Curtain(x, x + l, (i == 0 ? free & 1 : 0) | (i == c ? free & 2 : 0), st, i == 0 ? e0 : tn / 2, i == c ? e1 : tn / 2); x += l; if (i < c) { at[i] = x; x += tn; }
            }
            foreach (int q in at) Turm(q, shape, tn, above, tops, 3, tun, hoard > 1);
        }
        void EndTower(int x, int joins) => Turm(x, shape, tn, above, tops, joins, tun, hoard > 1);
        public void Build()
        {
            Setup(); Extent(); int zg = gate == 6 || gate == 9 ? -U : gate == 7 ? 0 : gate == 2 ? kind == 1 ? -2 * U : -U : -2 * U; bool ends = every > 1; int in0 = gate == 2 || gate == 5 || gate == 7 ? gn / 2 : covered && (gate == 6 || gate > 7) ? 0 : U;
            switch (plan)
            {
                case 2: { Stretch(0, len, ends ? 0 : 3, len > B(6) ? 1 : 0, ends ? tn / 2 : 0, ends ? tn / 2 : 0); if (ends) { EndTower(-tn, 2); EndTower(len, 1); } break; }
                case 3: { int e = tn / 2; Stretch(0, len, 2, 2, wt, 0); var g0 = g; g = g0.At(0, 0, len, 1); Stretch(0, len, 1, 0, 0, 0); g = g0; int pr = Max(U, (int)Round((tn - wt) / (double)U * 0.62) * U); if (ends) Turm(-pr, shape, tn, above, tops, 6, tun, hoard > 1, 1, true); break; }
                case 4: { int st = shape; Turm(0, st, tn, Max(above, U), tops, 0, tun, hoard > 1); break; }
                case 5: { DoGate(); Before(gx0 - U, gx1 + U, zg); break; }
                case 6: Town(zg, in0); break;
                default:
                    {
                        int xl = gx0 - len, xr = gx1 + len; if (outer == 1) Outer0(xl - (ends ? tn : 0), xr + (ends ? tn : 0), true); Stretch(xl, gx0, ends ? 0 : 1, 1, ends ? tn / 2 : 0, in0); Stretch(gx1, xr, ends ? 0 : 2, 2, in0, ends ? tn / 2 : 0); if (ends) { EndTower(xl - tn, 2); EndTower(xr, 1); } DoGate(); Before(xl - (ends ? tn : 0), xr + (ends ? tn : 0), zg); if (gy > 0) Ground0(xl - (ends ? tn : 0), xr + (ends ? tn : 0)); break;
                    }
            }
            Masts(); if (ruin > 0) Ruins();
        }
        /// <summary>What lies before the gate and the road through it.</summary>
        void Before(int x0, int x1, int zg)
        {
            int z0 = zg; if (outer == 1 && plan == 1) z0 = -B(6); else if (barb == 2) z0 = Court(zg); else if (barb == 3) z0 = Barbican0(zg); if (gy > 0) Moat(Min(x0, -B(3)), Max(x1, way + B(3)), z0); Road((gy > 0 ? Min(z0 - B(7), nose - 3 * U) / U * U - U : z0 - B(5)), Max(wt, B(5)) + B(3));
        }
        /// <summary>Four walls round a town.</summary>
        void Town(int zg, int in0)
        {
            int pr = Max(U, (int)Round((tn - wt) / (double)U * 0.62) * U), f = Max(Max(B(3), (len / 2) / U * U), every > 1 ? tn - pr + 2 * U : 0), xl = gx0 - f, xr = gx1 + f, l = xr - xl; var g0 = g; bool ends = every > 1; Stretch(xl, gx0, 0, 1, 0, in0); Stretch(gx1, xr, 0, 2, in0, 0); var pens = new[] { g0.At(xr, 0, 0, 3), g0.At(xr, 0, l, 2), g0.At(xl, 0, l, 1) }; foreach (var q in pens) { g = q; Stretch(0, l, 0, 0, 0, 0); } if (ends) foreach (var q in new[] { g0.At(xl, 0, 0), pens[0], pens[1], pens[2] }) { g = q; Turm(-pr, shape, tn, above, tops, 6, tun, hoard > 1, 1, true); } g = g0; DoGate(); Before(xl - U, xr + U, zg);
        }
        // ---- ruins ----
        /// <summary>Takes away what lies above a broken line, then all that no longer hangs together, and heaps rubble at the foot.</summary>
        void Ruins()
        {
            if (!home.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; int nx = x1 - x0 + 1, ny = y1 - y0 + 1, nz = z1 - z0 + 1, hi = Max(top, 1); double k = ruin / 100.0; double Wave(double x, double z, int s0) { double gx = Floor(x), gz = Floor(z), fx = x - gx, fz = z - gz; fx = fx * fx * (3 - 2 * fx); fz = fz * fz * (3 - 2 * fz); double A(int i, int j) => Hash01((int)gx + i, (int)gz + j, s0 + seed * 7); return (A(0, 0) * (1 - fx) + A(1, 0) * fx) * (1 - fz) + (A(0, 1) * (1 - fx) + A(1, 1) * fx) * fz; }
            var cut = new int[nx * nz]; int st = V(4, 2, 1, 1); for (int x = 0; x < nx; x++) for (int z = 0; z < nz; z++) { double px = (double)(x / st * st) / U, pz = (double)(z / st * st) / U; double w = Wave(px / 5, pz / 5, 1) * 0.62 + Wave(px / 1.7, pz / 1.7, 2) * 0.26 + Wave(px / 0.6, pz / 0.6, 3) * 0.12; double h = (1.75 - k * 1.35 - (1 - w) * (0.5 + k * 0.9)) * hi; cut[x * nz + z] = (int)Max(V(8, 4, 2, 1), h); }
            var s = home.S; var solid = new System.Collections.BitArray(nx * ny * nz); long gone = 0; var drop = new List<(int, int, int)>(); s.Visit((x, y, z, c) => { int i = (x - x0) * nz + z - z0; if (y - y0 >= cut[i]) { drop.Add((x, y, z)); gone++; } else solid[((x - x0) * ny + y - y0) * nz + z - z0] = true; }); foreach (var (x, y, z) in drop) s.Set(x, y, z, 0); drop.Clear();
            // what does not reach the ground falls
            var seen = new System.Collections.BitArray(solid.Length); var todo = new Stack<int>(); void Go(int i) { if (solid[i] && !seen[i]) { seen[i] = true; todo.Push(i); } } for (int x = 0; x < nx; x++) for (int z = 0; z < nz; z++) for (int y = 0; y < 1; y++) Go((x * ny + y) * nz + z); while (todo.Count > 0) { int i = todo.Pop(), z = i % nz, y = i / nz % ny, x = i / nz / ny; if (z > 0) Go(i - 1); if (z < nz - 1) Go(i + 1); if (y > 0) Go(i - nz); if (y < ny - 1) Go(i + nz); if (x > 0) Go(i - ny * nz); if (x < nx - 1) Go(i + ny * nz); }
            s.Visit((x, y, z, c) => { if (!seen[((x - x0) * ny + y - y0) * nz + z - z0]) drop.Add((x, y, z)); }); foreach (var (x, y, z) in drop) s.Set(x, y, z, 0);
            // rubble
            int heaps = (int)(k * nx / U * 1.4); for (int i = 0; i < heaps; i++) { int hx = x0 + (int)(Hash01(i, seed, 21) * nx), hz = z0 + (int)(Hash01(i, seed, 22) * nz); int g0 = -1; for (int r = 0; r < B(2.5) && g0 < 0; r++) foreach (int d in new[] { -r, r }) if (hz + d >= z0 && hz + d <= z1 && s.Get(hx, y0, hz + d) != 0) { g0 = hz + d; break; } if (g0 < 0) continue; double rr = B(0.5 + Hash01(i, seed, 23) * 0.9), hh = rr * 0.6; byte c = Hash01(i, 5, seed) < 0.6 ? S : S2; for (int x = (int)-rr; x <= rr; x++) for (int z = (int)-rr; z <= rr; z++) { double d = Sqrt(x * x + z * z) / rr; if (d > 1) continue; int up = (int)Round(hh * (1 - d) * (0.6 + 0.8 * Hash01((hx + x) / st, (g0 + z) / st, 4))); if (up < 1) continue; for (int y = 0; y < up; y++) if (s.Get(hx + x, y0 + y, g0 + z) == 0) s.Set(hx + x, y0 + y, g0 + z, c); } }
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
        /// <summary>A dome. style 0: a half ball with ribs and a lantern, 1: an onion, 2: a small dome with a ball.</summary>
        void Domed(double cx, double cz, int y, double r, int sides, double high, int style)
        {
            if (style == 1) { Onion(cx, cz, y, r * 1.12, (int)(r * 2.5 * high), 0, K, K); return; } int h = (int)(r * 1.08 * high); double least = 1, top = style == 0 ? 0.24 : 0.05; Cap(g, cx, cz, y, h, sides, yy => { double k = yy / (double)h; return Max(least, r * Max(top, Sqrt(Max(0, 1 - k * k * (1 - top * top))))); }, V(6, 3, 2, 1), K, sides > 0 ? T : (byte)0, V(1.6, 1, 0.5, 0.4), sides > 0 ? null : (an, yy) => { double w = PI / 4, b = an / w - 0.5; return Q < 3 && Abs(b - Round(b)) * w * r * Sqrt(Max(0.05, 1 - Sq(yy / (double)h))) < V(1.8, 1, 0.6, 0.5) ? T : K; }); y += h - 1; if (style == 2) { Tip(cx, cz, y, 1, 0.8); return; }
            double lr = Max(V(5, 3, 2, 1), Round(r * 0.22)); int lh = (int)(lr * 2.4); Drum(g, cx, cz, y, y + V(4, 2, 1, 1), lr + V(3, 2, 1, 0), 0, 8, T); y += V(4, 2, 1, 1); Drum(g, cx, cz, y, y + lh, lr, V(4, 2, 1, 1), 8, T); if (lr > V(7, 4, 3, 3)) for (int s = 0; s < 8; s++) { var o = new Win { r = Max(1, Round(lr * 0.22)), head = 2, back = 1, T = T, inside = (u, yy) => 0 }; o.h = Max(1, lh - V(5, 3, 1, 1) - (int)o.r); PutRound(g, cx, cz, lr, 8, s * PI / 4, y + V(2, 1, 0, 0), o, V(5, 3, 2, 2)); } y += lh; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), lr + V(3, 2, 1, 1), 0, 8, T); y += V(3, 2, 1, 1); int ch = (int)(lr * 1.9); Cap(g, cx, cz, y, ch, 8, yy => Max(least, (lr + V(2, 1, 0, 0)) * Sqrt(Max(0, 1 - Sq(yy / (double)ch)))), 2, K); Tip(cx, cz, y + ch, 1, r > B(3) ? 1.2 : 0.9);
        }
        /// <summary>A tent: an eight-sided spire with rows of little windows, an onion on top.</summary>
        void Tent(double cx, double cz, int y, double r) { int h = (int)(r * 3.4 * tall); double least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; Drum(g, cx, cz, y, y + V(4, 2, 1, 1), r + V(4, 2, 1, 1), 0, 8, T); y += V(4, 2, 1, 1); double neck = Max(V(7, 4, 2, 1), r * 0.2); int run = V(4, 2, 1, 1); Cap(g, cx, cz, y, h, 8, yy => Max(least, r + V(3, 2, 1, 0) - (r + V(3, 2, 1, 0) - neck) * (yy / run * run) / (double)h), V(6, 3, 2, 1), R, T, V(1.8, 1, 0.5, 0.4)); if (Q < 3) for (int k = 0; k < 2; k++) for (int s = 0; s < 4; s++) { int yy = (int)(h * (0.12 + k * 0.3)); double q = r - (r - neck) * yy / h; var w = g.At((int)Round(cx), 0, (int)Round(cz), s + 0); int wd = V(14, 7, 3, 1) - 2 * k, z = -(int)Round(q) - V(3, 2, 1, 1); wd = Max(2, wd / 2 * 2); int hh = V(18, 9, 4, 2); w.Box(-wd / 2, y + yy, z, wd / 2, y + yy + hh, z + V(16, 8, 3, 2), T); for (int i = 0; i <= wd / 2; i++) w.Box(-wd / 2 + i, y + yy + hh + i, z, wd / 2 - i, y + yy + hh + i + 1, z + V(16, 8, 3, 2), T); w.Box(-wd / 4, y + yy + V(4, 2, 1, 0), z, wd / 4, y + yy + hh - V(2, 1, 0, 0), z + V(4, 2, 1, 1), D == T ? F : D); } y += h; Drum(g, cx, cz, y, y + (int)(neck * 1.4), neck, 0, 0, S); y += (int)(neck * 1.4); Onion(cx, cz, y, neck * 1.5, (int)(neck * 3.6), 0, K, K); }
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
        /// <summary>Joints pressed into the stones of a wall.</summary>
        void Rustic(Pen w, int n, int y0, int y1) { if (Q > 1) return; int h = V(10, 5, 0, 0), l = V(24, 12, 0, 0); for (int y = y0, i = 0; y < y1; y += h, i++) { for (int x = 0; x < n; x++) if (w.Get(x, y, 0) == S && w.Get(x, y, -1) == 0) w.Set(x, y, 0, 0); for (int x = n / 2 % l + ((i & 1) == 0 ? 0 : l / 2) - l; x < n; x += l) for (int yy = y; yy < Min(y1, y + h); yy++) if (x >= 0 && w.Get(x, yy, 0) == S && w.Get(x, yy, -1) == 0) w.Set(x, yy, 0, 0); } }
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
}
