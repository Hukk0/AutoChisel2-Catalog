using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CastleGenerator : IShapeGenerator
{
    public string Name => "Castle";
    public string DisplayName => Lang.L("Castle", "Замок");
    public string Description => Lang.L("Whole castles of 27 kinds: hill castles, a wooden castle on a mound, Norman towers, castles in a moat, a crusader fortress, castles of France, Spain, Italy, Germany, Scotland, Ireland and Eastern Europe, a kremlin and an ostrog. Walls, towers, gates, roofs, rock, ruins and rooms inside can be changed. In full size a castle is 8 to 45 million voxels: raise \"Max voxels\" or take the half size.", "Замки целиком, 27 видов: горные замки, деревянный замок на насыпи, нормандский донжон, замки во рву, крепость крестоносцев, замки Франции, Испании, Италии, Германии, Шотландии, Ирландии и Восточной Европы, кремль и острог. Меняются стены, башни, ворота, крыши, скала, разрушенность и комнаты внутри. В полный рост замок — 8–45 миллионов вокселей: поднимите «Макс. вокселей» или возьмите половинный размер.");

    static readonly string[] Kinds = {
        "Hill|Hill castle with steep roofs|Горный замок с шатровыми крышами", "Big|Big castle with two wards|Большой замок с двумя дворами", "Motte|Wooden castle on a mound|Деревянный замок на насыпи", "Norman|Norman great tower|Нормандский донжон", "Shell|Round castle on a mound|Круглый замок на холме", "Bodiam|Square castle in a moat|Квадратный замок во рву", "Conwy|Welsh castle with round towers|Валлийский замок с круглыми башнями", "Beaumaris|Castle within a castle|Замок в замке", "Krak|Crusader fortress|Крепость крестоносцев",
        "Rhine|Castle on the Rhine|Рейнский замок", "Eltz|Castle of dwelling towers|Замок из жилых башен", "Pierrefonds|French castle with galleries|Французский замок с галереями", "Segovia|Alcázar on a crag|Алькасар на утёсе", "Coca|Mudéjar castle of brick|Кирпичный замок мудехар", "Sirmione|Italian castle with a dock|Итальянский замок с гаванью", "DelMonte|Eight-sided castle|Восьмиугольный замок", "Malbork|Castle of a knightly order|Орденский замок", "Mir|Castle with painted niches|Литовский замок с нишами",
        "Podolia|Fortress with shingled hats|Подольская крепость", "Khotyn|Fortress with patterned walls|Крепость с узорными стенами", "Muiden|Dutch castle in the water|Голландский замок на воде", "Scottish|Scottish tower house|Шотландский замок-башня", "Irish|Irish tower house|Ирландский замок-башня", "Corvin|Transylvanian castle|Трансильванский замок", "Nordic|Northern island castle|Северный замок на острове", "Kremlin|Russian kremlin|Русский кремль", "Ostrog|Wooden fort of the pioneers|Деревянный острог" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    static readonly string[] Grounds = { "Auto|As the kind has it|Как у вида", "None|Nothing|Ничего", "Paved|Paved courts|Мощёные дворы", "Rock|Rock|Скала", "Ditch|Dry moat|Сухой ров", "Moat|Moat with water|Ров с водой", "Lake|Rock in a lake|Скала в озере" };
    static readonly string[] Gates = { "Auto|As the kind has it|Как у вида", "Arch|Arch in the wall|Арка в стене", "Twin|Between two towers|Между двух башен", "Tower|Through a tower|Сквозь башню", "House|Gatehouse with two towers|Надвратный дом с башнями" };
    static readonly string[] Shapes = { "Auto|As the kind has it|Как у вида", "Square|Square|Квадратные", "Round|Round|Круглые", "Half|Half-round|Полукруглые", "Octagon|Eight-sided|Восьмигранные", "Beak|Beaked|«Клювом»", "Hexagon|Six-sided|Шестигранные" };
    static readonly string[] Tops0 = { "Auto|As the kind has it|Как у вида", "Battle|Open, with battlements|Открытые, с зубцами", "Roof|Plain roof|Простая крыша", "Hat|Witch's hat|Острый колпак с изгибом", "Tent|High tent with a lookout|Шатёр с вышкой", "Bell|Bell roof with a lantern|Колокол с фонариком", "Turret|Platform with a turret|Площадка с башенкой", "Crown|Wide crown on corbels|Широкая корона на кронштейнах", "Low|Low roof|Пологая крыша", "Flare|Steep roof with a flat skirt|Крутая крыша с пологими краями", "Gallery|Gallery and cone|Галерея и конус", "Slim|A slimmer tower on it|Башня поуже сверху", "Turrets|Ring of turrets|Венец из башенок", "Gables|Stepped gables|Ступенчатые щипцы", "Dome|Dome|Купол", "Needle|Needle|Игла", "Horns|Horns|Рога", "Kiosk|Open kiosk with a dome|Беседка с куполом", "Onion|Onion dome|Луковица" };
    static readonly string[] Hoards = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Towers|On the towers|На башнях", "All|On towers and walls|На башнях и стенах" };
    static readonly string[] Walks = { "Auto|As the kind has it|Как у вида", "Open|Open|Открытый", "Roofed|Under a roof|Под крышей" };
    static readonly string[] Merlons0 = { "Auto|As the kind has it|Как у вида", "Flat|Plain|Простые", "Pointed|With pointed caps|С острыми шапками", "Swallow|Swallowtails|«Ласточкин хвост»", "Round|Round|Скруглённые", "Stepped|Stepped|Ступенчатые", "Pyramid|Pyramids|Пирамидками", "Slits|With slits|С прорезями", "Saddle|With little roofs|С крышечками", "Bullet|Tall and rounded|Высокие с круглым верхом", "Slope|Thick sloping parapet|Толстый скошенный бруствер", "Fangs|Fangs|Клыки" };
    static readonly string[] Unders = { "Auto|As the kind has it|Как у вида", "None|Nothing|Ничего", "Mould|A moulding|Карниз", "Arches|Little arches|Арочный поясок", "Brackets|Machicolation on brackets|Машикули на кронштейнах", "Slots|Long slots|Длинные щели" };
    static readonly string[] Loops0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Slits|Slits|Щели", "Cross|Crosses|Крестом", "Key|Keyholes|Замочной скважиной", "Guns|For cannons|Пушечные", "Windows|Small windows|Окошки" };
    static readonly string[] Faces = { "Auto|As the kind has it|Как у вида", "Plain|Plain|Гладкие", "Strips|With strips|С полосами", "Buttress|With buttresses|С контрфорсами", "Batter|Sloping foot|Скошенное подножие", "Panels|Sunk panels|С нишами" };
    static readonly string[] Skins = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Patches|Patches of kindred stone|Пятна родственного камня", "Bands|Bands of brick|Пояса кирпича", "Corners|Stones at the corners|Камни по углам", "Diamonds|Diamonds of dark brick|Ромбы тёмного кирпича", "Rustic|Rough blocks|Рустованные блоки", "Rows|Rows of dark brick|Ряды тёмного кирпича", "Logs|Logs|Брёвна", "Two|Stone below, brick above|Снизу камень, выше кирпич", "Weather|Weathered foot|Потемневшее подножие", "Zigzag|Zigzags|Зигзаги", "Stripes|Wide stripes|Широкие полосы" };
    static readonly string[] YesNo = { "Auto|As the kind has it|Как у вида", "Yes|Yes|Да", "No|No|Нет" };
    static readonly string[] Doors = { "Open|Open|Распахнуты", "Closed|Closed|Закрыты", "None|No leaves|Без створок" };
    static readonly string[] Grates = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Raised|Raised|Поднята", "Half|Half down|Наполовину", "Down|Down|Опущена" };
    static readonly string[] Insides = { "All|Floors, stairs, furniture|Этажи, лестницы, мебель", "Empty|Empty|Пусто" };
    static readonly string[] Signs0 = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Lion|Lion|Лев", "Eagle|Eagle|Орёл", "Lily|Lily|Лилия", "Cross|Cross|Крест", "Key|Key|Ключ", "Tower|Tower|Башня", "Star|Star|Звезда", "Ring|Ring|Кольцо", "Skull|Skull|Череп" };
    const string Stones = "Auto Limestone LimeBricks LimeCobble Chalk ChalkBricks ChalkCobble Sandstone SandBricks SandCobble Claystone ClayBricks ClayCobble Mudbrick MudDark Rammed Granite GraniteBricks GraniteCobble GraniteAged Andesite AndesiteBricks AndesiteCobble Basalt BasaltBricks BasaltCobble Shale ShaleBricks Slate Conglomerate Phyllite PhylliteBricks PhylliteCobble Bauxite BauxiteBricks Travertine WhiteMarble GreenMarble RedMarble RedBrick OrangeBrick TanBrick BrownBrick CreamBrick BlackBrick Clinker Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubAsh Oak Larch Pine Walnut Aged";
    const string Covers = "Auto TileGray TileRed TileOrange TileBrown TileBlack TileCream TileTan TileCopper Slate Shale ShaleCobble Lead OldCopper Copper GreenMarble Aged Oak Larch Walnut Hay";
    const string Woods = "Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Purpleheart Cypress Aged";
    const string Cloths = "Auto TileRed Purpleheart Plaster DaubYellow DaubOrange DaubGreen Andesite GreenMarble Shale RedGlass BlueGlass GreenGlass YellowGlass VioletGlass";
    const string Rocks = "Auto Granite GraniteCobble Limestone LimeCobble Sandstone SandCobble Claystone Andesite Basalt BasaltCobble Shale Slate Phyllite Suevite Peridotite Conglomerate Chalk Bauxite Dirt";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Kind", "Вид", Kinds), Menu("scale", "Scale", "Масштаб", Scales, 2), Slider("size", "Size of the plan, %", "Размер плана, %", 100, 60, 160), Slider("wallh", "Height of the walls, %", "Высота стен, %", 100, 60, 180), Slider("thick", "Thickness of the walls, blocks (0: as the kind)", "Толщина стен, блоков (0 — как у вида)", 0, 0, 4),
        Menu("shape", "Shape of the towers", "Форма башен", Shapes), Slider("wide", "Width of the towers, %", "Ширина башен, %", 100, 60, 160), Slider("high", "Height of the towers, %", "Высота башен, %", 100, 60, 180), Menu("tops", "Tops of the towers", "Верх башен", Tops0), Menu("hoard", "Wooden galleries", "Дощатые галереи", Hoards), Menu("walk", "Wall walk", "Боевой ход", Walks),
        Menu("gate", "Gate", "Ворота", Gates), Slider("way", "Width of the way, blocks (0: as the kind)", "Ширина проезда, блоков (0 — как у вида)", 0, 0, 5), Menu("doors", "Leaves of the gate", "Створки ворот", Doors), Menu("grate", "Portcullis", "Решётка", Grates),
        Menu("merlon", "Battlements", "Зубцы", Merlons0), Menu("under", "Under the battlements", "Под зубцами", Unders), Menu("loops", "Loopholes", "Бойницы", Loops0), Menu("face", "Outer side of the walls", "Наружная сторона стен", Faces), Menu("skin", "Pattern of the stone", "Узор камня", Skins),
        Menu("ground", "What it stands on", "На чём стоит", Grounds), Slider("base", "Height of the rock, blocks (0: as the kind)", "Высота скалы, блоков (0 — как у вида)", 0, 0, 16), Menu("yard", "Houses and things in the courts", "Постройки во дворах", YesNo), Menu("banners", "Flags", "Флаги", YesNo), Menu("arms", "Coat of arms", "Герб", Signs0), Slider("ruin", "Ruined, %", "Разрушенность, %", 0, 0, 100), Slider("seed", "Another random pick", "Другой случайный вариант", 1, 1, 99), Menu("inside", "Inside", "Внутри", Insides),
        Menu("wall", "Walls", "Стены", Some(Stones)), Menu("trim", "Trim", "Отделка", Some(Stones)), Menu("dark", "Second stone of the pattern", "Второй камень узора", Some(Stones)), Menu("cover", "Roofs", "Крыши", Some(Covers)), Menu("wood", "Wood", "Дерево", Some(Woods)), Menu("plaster", "Plaster between beams", "Штукатурка между балками", Some(Stones)), Menu("cloth", "Cloth", "Ткань", Some(Cloths)), Menu("rock", "Rock", "Скала", Some(Rocks)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new Fort(a, a.On("mirror") ? pen.Mirror() : pen).Build();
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
    static int Blend(int a, int b, double t)
    {
        int Ch(int s) => Clamp((int)Round(((a >> s) & 255) * (1 - t) + ((b >> s) & 255) * t), 0, 255) << s;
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
    static void Buttress(Pen w, int x0, int x1, int y0, byte c, byte cap, int steep, int over, int slab, params (int y, int far)[] stage)
    {
        int y = y0; for (int i = 0; i < stage.Length; i++)
        {
            int f = stage[i].far, next = i + 1 < stage.Length ? stage[i + 1].far : 0, top = stage[i].y; w.Box(x0, y, -f, x1, top, 0, c);
            for (int k = 0; k <= f - next; k++) { int up = top + k * steep; if (k < f - next) w.Box(x0, top, -(f - k), x1, up + steep, 0, c); w.Box(x0 - over, up, -(f - k) - over, x1 + over, up + (k < f - next ? steep : 0) + slab, -(f - k) + (k < f - next ? 1 : 0), cap); }
            y = top;
        }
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
    static void Under(Pen w, int n, int y, int over, Func<int, int> lift, int thick, int t, byte c) { for (int x = 0; x < n; x++) { int e = Min(x, n - 1 - x) + over; w.Box(x, y, 0, x + 1, y + lift(e) - thick, t, c); } }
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
    static void Stack(Pen g, int x0, int z0, int x1, int z1, int y0, int y1, byte c, byte cap, byte pot)
    {
        g.Box(x0, y0, z0, x1, y1, z1, c); int k = g.V(2, 1, 1, 0); if (g.Q < 2) g.Box(x0 - 1, y1 - g.V(9, 5, 0, 0), z0 - 1, x1 + 1, y1 - g.V(7, 4, 0, 0), z1 + 1, c); g.Box(x0 - (k > 0 ? 1 : 0), y1 - k, z0 - (k > 0 ? 1 : 0), x1 + (k > 0 ? 1 : 0), y1, z1 + (k > 0 ? 1 : 0), cap); if (g.Q < 2) g.Box(x0 - 2 + g.Q, y1, z0 - 2 + g.Q, x1 + 2 - g.Q, y1 + g.V(2, 1, 0, 0), z1 + 2 - g.Q, cap);
        if (pot == 0) return; int y = y1 + g.V(2, 1, 0, 0), p = g.V(4, 2, 1, 1), h = g.V(7, 4, 2, 1); bool alongX = x1 - x0 >= z1 - z0; int len = alongX ? x1 - x0 : z1 - z0, n = Max(1, (len + g.V(3, 2, 1, 1)) / (p + g.V(3, 2, 1, 1)));
        for (int i = 0; i < n; i++) { int s = Spread(n, len - g.V(2, 0, 0, 0), p, i) + g.V(1, 0, 0, 0), a = alongX ? x0 + s : x0 + (x1 - x0 - p) / 2, b = alongX ? z0 + (z1 - z0 - p) / 2 : z0 + s; g.Box(a, y, b, a + p, y + h, b + p, pot); if (g.Q == 0) { g.Box(a - 1, y + h - 2, b - 1, a + p + 1, y + h - 1, b + p + 1, pot); g.Box(a + 1, y + h - 3, b + 1, a + p - 1, y + h, b + p - 1, 0); } }
    }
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
        public void Put(Pen g, double s0, int y0, Win o, int thick)
        {
            int n = o.step.Length, top = o.Top + n + 1, low = Max(o.sill, o.all || o.head == 9 ? n : 0); double ext = o.r + Max(n, o.sill > 0 ? o.sw : 0) + 1;
            Each(-o.so - 3, thick, (x, z, k, s) => { double u = s - s0; if (!Open) { if (u > Len / 2) u -= Len; else if (u < -Len / 2) u += Len; } if (Abs(u) > ext) return; for (int y = -low; y < top; y++) { int look = o.Look(u, y); if (look < 0) continue; int c = o.At(look, u, y, k, thick); if (c != 0) g.Set(x, y0 + y, z, c < 0 ? (byte)0 : (byte)c); } });
        }
    }

    sealed class Fort
    {
        public Fort(Args a, Pen p) { this.a = a; g = home = p; flip = a.On("mirror"); Q = p.Q; U = p.U; sh = 4 - Q; kind = a["kind"]; seed = a["seed"]; }
        // battlements, under them on walls and on towers, loopholes, windows high up, outer side, pattern, shape and tops of the towers, wooden galleries on towers and on walls, roofed walk, way: width, spring, head; ground, its height, flags, arms, sign on the tops, windows (6: round, else pointed)
        static readonly string[] Usual = {
            "1 3 3 2 0 1 10 1 9 0 0 0 3 3 2 3 5 1 1 4 1", "1 3 4 2 0 1 10 1 1 0 0 0 3 3 2 3 6 1 2 4 1", "1 1 1 2 0 1 8 1 2 1 0 0 3 3 0 2 0 1 0 4 1", "1 1 1 2 6 1 2 1 1 0 0 0 3 3 2 2 0 1 2 4 7", "1 2 2 2 6 2 2 1 1 0 0 0 2 3 2 2 0 1 3 4 7", "1 1 4 4 0 1 2 2 1 0 0 0 2 3 3 5 3 1 3 4 1",
            "1 1 3 2 0 4 2 2 6 0 0 0 3 3 3 3 4 1 1 4 1", "1 1 1 2 0 4 2 2 1 0 0 0 2 3 3 5 3 1 1 4 1", "4 2 4 2 0 4 2 2 1 0 0 0 3 3 3 3 5 1 4 4 1",
            "1 3 3 2 6 1 10 1 3 0 0 0 2 3 3 3 9 1 2 1 7", "1 1 1 1 0 1 2 1 3 0 0 0 2 3 2 3 7 0 0 1 1", "1 4 4 2 6 1 1 2 10 0 0 0 3 4 3 4 3 1 3 1 1", "1 3 3 2 6 1 5 2 15 0 0 0 2 3 2 3 11 1 6 1 7", "8 3 3 4 0 1 5 4 12 0 0 0 2 3 2 4 4 1 2 4 7", "3 2 4 2 0 1 4 1 1 0 0 0 2 3 2 5 2 1 2 4 7", "12 2 2 1 0 1 1 4 1 0 0 0 2 3 3 3 3 0 1 4 1", "2 3 3 2 6 1 5 1 13 0 0 0 2 4 3 4 3 1 4 4 1", "1 3 3 5 6 7 9 7 2 0 0 1 2 3 2 5 2 1 5 1 7",
            "1 2 3 5 6 1 2 2 3 0 0 0 2 3 2 3 6 1 5 1 7", "1 2 2 2 6 1 11 2 2 0 0 0 2 3 2 2 0 1 3 1 7", "1 3 3 2 6 1 4 2 2 0 0 1 2 3 2 5 2 1 1 1 7", "1 3 3 1 6 1 1 2 2 0 0 0 2 2 2 2 0 0 2 1 7", "5 2 2 2 6 4 2 1 1 0 0 0 2 3 3 2 0 1 1 4 1", "1 3 4 2 6 1 2 2 3 0 0 0 2 3 3 3 8 1 4 1 1", "1 2 2 5 6 1 10 2 8 1 0 0 2 3 2 6 3 1 7 4 7", "3 2 3 2 6 1 1 1 4 0 0 0 3 3 2 2 0 0 7 1 1", "1 1 1 2 0 1 8 1 2 1 0 0 3 3 0 2 0 0 0 4 1" };
        static readonly string[] Blocks0 = {   // walls | trim | second stone | roofs | wood | cloth | plaster | rock
            "Mudbrick|LimeCobble|ClayCobble|ShaleCobble|Walnut|TileRed|DaubLight|Claystone", "Rammed|LimeCobble|LimeAged|TileOrange|Walnut|TileRed|DaubYellow|Granite", "Oak|Walnut|Ebony|Hay|Walnut|TileRed|DaubTan|Dirt", "Limestone|LimeBricks|LimeAged|TileGray|Oak|TileRed|DaubLight|Limestone", "Limestone|LimeBricks|LimeAged|TileRed|Oak|DaubOrange|DaubLight|Dirt", "Sandstone|Limestone|SandCobble|TileGray|Oak|Andesite|DaubLight|Granite",
            "GraniteBricks|Granite|GraniteAged|Lead|Oak|TileRed|DaubLight|GraniteCobble", "Suevite|Limestone|AndesiteCobble|Lead|Oak|TileRed|DaubLight|Granite", "Limestone|Travertine|LimeCobble|SandBricks|Oak|Plaster|DaubLight|Limestone",
            "Plaster|LimeBricks|PhylliteCobble|Slate|Walnut|TileRed|Plaster|GraniteCobble", "Rammed|LimeBricks|LimeAged|Slate|Walnut|TileRed|Plaster|Suevite", "Limestone|ChalkBricks|LimeBricks|TileGray|Oak|Andesite|DaubLight|Limestone", "Sandstone|Limestone|SandBricks|Slate|Oak|TileRed|DaubLight|LimeCobble", "OrangeBrick|CreamBrick|CreamBrick|TileRed|Walnut|Purpleheart|DaubLight|Sandstone", "Limestone|RedBrick|RedBrick|TileRed|Oak|TileRed|DaubLight|Limestone", "Limestone|Travertine|RedMarble|TileTan|Oak|TileRed|DaubLight|Limestone", "RedBrick|OrangeBrick|BlackBrick|TileRed|Walnut|Plaster|Plaster|Granite", "GraniteCobble|OrangeBrick|RedBrick|TileRed|Walnut|TileRed|Plaster|Granite",
            "LimeBricks|Limestone|LimeCobble|TileTan|Oak|Andesite|DaubLight|Limestone", "LimeBricks|Limestone|RedBrick|TileBrown|Oak|DaubYellow|DaubLight|Limestone", "RedBrick|Chalk|BrownBrick|TileGray|Oak|TileRed|DaubLight|Granite", "DaubPink|Granite|GraniteBricks|Slate|Walnut|Andesite|DaubLight|Granite", "LimeCobble|LimeBricks|LimeAged|Shale|Oak|DaubGreen|DaubLight|Limestone", "Rammed|LimeBricks|LimeCobble|TileOrange|Walnut|TileRed|DaubLight|Limestone", "Granite|GraniteBricks|GraniteCobble|TileBrown|Walnut|Andesite|DaubLight|Granite", "RedBrick|Chalk|BrownBrick|GreenMarble|Walnut|TileRed|Plaster|Granite", "Walnut|Oak|Ebony|Aged|Oak|TileRed|DaubTan|Dirt" };
        void Setup()
        {
            var u = Array.ConvertAll(Usual[kind].Split(' '), int.Parse); var b = Blocks0[kind].Split('|'); if (a["skin"] == 8 && kind != 2 && kind != 26) { b[0] = "Oak"; b[1] = "Walnut"; b[2] = "Ebony"; } string Id(string menu, int i) => a.Text(menu) == "Auto" ? b[i] : a.Text(menu); string w = Id("wall", 0), d = Id("wood", 4), c = Id("cloth", 5), k = Id("rock", 7), r = Id("cover", 3);
            S = Mat(g, w); S2 = Mat(g, Kin(w, 0)); S4 = Mat(g, Kin(w, 1)); T = Mat(g, Id("trim", 1)); D = S3 = Mate = Back = Mat(g, Id("dark", 2)); F = S; R = K = K2 = Mat(g, r); R2 = Mat(g, r == "TileGray" ? "Shale" : r == "TileRed" ? "TileOrange" : r == "TileBrown" ? "TileOrange" : r == "TileOrange" ? "TileBrown" : r == "ShaleCobble" ? "Shale" : r == "Slate" ? "TileBlack" : r == "Shale" ? "ShaleCobble" : r); W = Mat(g, d); W2 = Mat(g, Kin(d, 0) == d ? "Oak" : Kin(d, 0)); L = Mat(g, Id("plaster", 6)); C = Mat(g, c); C2 = Mat(g, c == "Plaster" ? "Shale" : "Plaster"); Rk = Mat(g, k); Rk2 = Mat(g, Kin(k, 0)); Rk3 = Mat(g, Kin(k, 1)); Wa = Mat(g, "BlueGlass"); G = Mat(g, "SmokyGlass"); M = Sash = Mat(g, "Lead"); Shut = W; P = Mat(g, kind == 2 ? "Dirt" : "GraniteCobble"); B0 = Mat(g, "Iron");
            size = a["size"] / 100.0; wallK = a["wallh"] / 100.0; wideK = a["wide"] / 100.0; highK = a["high"] / 100.0; mer = Or("merlon", u[0]); un = Or("under", u[1]); tun = Or("under", u[2]); loops = Or("loops", u[3]); upper = a["loops"] > 0 ? 0 : u[4]; face = Or("face", u[5]); skin = Or("skin", u[6]); shape = u[7]; tops = u[8]; hoards = a["hoard"] > 0 ? a["hoard"] > 1 : u[9] == 1; gallery = a["hoard"] > 0 ? a["hoard"] == 3 : u[10] == 1; roofed = Or("walk", u[11] + 1) == 2;
            way = B(a["way"] > 0 ? a["way"] : u[12]); hs = B(u[13]); head = u[14]; grate = Or("grate", 2); ground = a["ground"] > 0 ? a["ground"] : Q > 1 && u[15] == 7 ? 7 : 1; int hh = a["base"] > 0 ? a["base"] : u[15] > 2 ? u[16] : 6; base0 = ground < 3 ? 0 : ground == 4 || ground == 5 ? B(Min(4, Max(2, hh))) : ground == 6 ? B(Min(hh, 5)) : B(hh); banners = Or("banners", u[17] == 1 ? 1 : 2) == 1; arms = a["arms"] > 0 ? a["arms"] - 1 : u[18]; sign = u[19]; win = u[20]; inside = a["inside"] == 0; open = true; t = U; pitch = 1; yp = fl = hn = 0; over = V(6, 3, 1, 1); bw = U; rows = Rows(1.1, V(4, 2, 1, 1)); cut0 = base0 + B(3); Rd = C; Au = Mat(g, "Gold");
        }
        bool yard => Or("yard", 1) == 1;
        public void Build()
        {
            Setup(); home.Least[0] = 0; switch (kind) { case 0: Hill0(); break; case 1: Big0(); break; case 2: Motte(); break; case 3: Norman(); break; case 4: Shell0(); break; case 5: Bodiam(); break; case 6: Conwy(); break; case 7: Beaumaris(); break; case 8: Krak(); break; case 9: Rhine(); break; case 10: Eltz(); break; case 11: Pierrefonds(); break; case 12: Segovia(); break; case 13: Coca(); break; case 14: Sirmione(); break; case 15: DelMonte(); break; case 16: Malbork(); break; case 17: Mir(); break; case 18: Podolia(); break; case 19: Khotyn(); break; case 20: Muiden(); break; case 21: Scottish(); break; case 22: Irish(); break; case 23: Corvin(); break; case 24: Nordic(); break; case 25: Kremlin(); break; case 26: Ostrog(); break; }
            if (yard) Do(6, Things); Do(0, () => { if (ground == 3 || ground == 6) Hill(); else { if (ground == 4 || ground == 5) Moat(ground == 5); Pave(); } if (a["ruin"] > 0) home.S.Visit((x, y, z, m) => { var q = (Cell(x), Cell(z)); if (!earth.TryGetValue(q, out int e) || e < y) earth[q] = y; }); }); DoAfter(); DoAll(); g = home; if (a["ruin"] > 0) Ruins(a["ruin"] / 100.0); Crumbs(V(200000, 30000, 6000, 900)); if (Q > 1 && a["ruin"] == 0) Hollow();
        }
        void DoAfter() { Do(5, () => { foreach (var (on, p, r, y1) in links.ToArray()) Link(on, p, r, y1); }); Do(5, () => { Roads(); if (ground == 6) { g = home; Lake(); } }); }
        // ---- the kinds ----
        void Hill0()
        {
            var w = Ward("-14,-17 12,-17 19,-8 19,8 10,17 -12,17 -19,6 -19,-8", 6, 2); Gate(w, 0.62, 2, 5, 12, 1, 9); Towers(w, "2", 5, 12, 1, 9); Towers(w, "0", 7, 10, 1, 1); Towers(w, "6", 9, 12, 1, 9, 1, 1); Stair(w, 7.3, 1);
            var u = Ward("2,1 17,1 17,16 2,16", 6, 2, 3, 3); Gate(u, 0.3, 1, outer: false); Towers(u, "0", 5, 13, 1, 9); Tower(u, 13, 12, 10, 18, 1, 9, 1, 1); Haus(w, new Bau { x0 = -11, z0 = 7, x1 = 8, z1 = 16, st = "5 4", steep = 1.35, use = 1 });
            if (yard) { Shed(w, 7.6, 7, 3, 2); Well(w, -4, -3); }
        }
        void Big0()
        {
            var w = Ward("-20,-14 2,-18 14,-14 18,-4 14,10 -16,10 -22,0", 7, 2); Gate(w, 0.45, 2, 6, 13, 1, 1); Towers(w, "6", 6, 12, 1, 9, 1, 1); Towers(w, "0 2", 6, 12, 1, 1); Towers(w, "5", 6, 11, 1, 9, 1, 1); Stair(w, 6.4, -1);
            var u = Ward("0,-4 20,-3 23,10 15,19 -1,19 -5,8", 8, 2, 3, 3); Gate(u, 5.6, 3, 6, 13, 1, 9, 1, 1, outer: false); Tower(u, 16, 11, 10, 24, 1, 9, 1, 1); Towers(u, "1 4", 6, 13, 1, 1); Towers(u, "0", 6, 13, 1, 9, 1, 1);
            Haus(u, new Bau { x0 = 1, z0 = 10, x1 = 11, z1 = 18, at = "b", st = "5 4", wood = 1, steep = 1.5, plaster = Mat(g, "DaubGreen"), stacks = 1, use = 1 }); Haus(w, new Bau { x0 = -16, z0 = 3, x1 = -7, z1 = 9, at = "b", st = "4 3", wood = 1, dorm = 2, dk = 0, stacks = 1, use = 3 });
            if (yard) { Haus(w, new Bau { x0 = -19, z0 = -9, x1 = -14, z1 = -2, st = "4 3", wood = 1, alongX = false, plaster = Mat(g, "DaubLight"), use = 3 }); Shed(w, 0.85, 7, 3, 2); Well(w, -9, -3); }
        }
        void Motte()
        {
            var w = Ward("-12,-19 12,-19 17,-10 12,1 -12,1 -17,-10", 4, 1); Gate(w, 0.5, 3, 5, 8, 1, 2, 0.8, 1); Mound(0, 12, 15, 7, 9); var m = Ward("-3,6 3,6 6,9 6,15 3,18 -3,18 -6,15 -6,9", 3, 1, 9, 1); Gate(m, 0.5, 1, outer: false); Tower(m, 0, 13, 6, 12, 1, 2, 1, 1); Climb(0, -3, 0, 0, 6, 9, 3, true);
            Haus(w, new Bau { x0 = -14, z0 = -11, x1 = -7, z1 = -2, st = "4", alongX = false, steep = 1.5, use = 1 }); if (yard) { Haus(w, new Bau { x0 = 7, z0 = -14, x1 = 13, z1 = -8, st = "3", steep = 1.5, use = 3 }); Shed(w, 1.6, 6, 3, 2); Well(w, 4, -7); }
        }
        void Norman()
        {
            var w = Ward("-17,-15 17,-15 21,0 14,16 -14,16 -21,0", 6, 2); Gate(w, 0.5, 3, 7, 11, 1, 1); Towers(w, "0 1 2 3 4 5", 5, 9, 1, 1); Haus(w, new Bau { x0 = -7, z0 = -3, x1 = 7, z1 = 11, st = "5 5 5 4", roof = 5, piers = 1, use = 1, door = 9 }); foreach (var (x, z) in new[] { (-6, -2), (6, -2), (-6, 10), (6, 10) }) Tower(w, x, z, 4, 23, 1, 1, own: true);
        }
        void Shell0()
        {
            Mound(0, 3, 21, 14, 5); var w = Ward("-4,-10 4,-10 10,-7 13,0 13,6 10,13 4,16 -4,16 -10,13 -13,6 -13,0 -10,-7", 8, 2, 5, 3); Gate(w, 0.5, 3, 6, 12, 1, 1, outer: false); Tower(w, 0, 16, 8, 11, 1, 1); Range(w, 5, 3.5, true, s => s < 0.13 || s > 0.98); Climb(0, -21, 0, 0, -12, 5, 4, false); Stair(w, 6.1, 1);
        }
        void Bodiam()
        {
            var w = Ward("-13,-13 13,-13 13,13 -13,13", 9, 2); Gate(w, 0.5, 2, 6, 14, 1, 1); Towers(w, "0 1 2 3", 7, 14, 2, 1); Towers(w, "1.5 2.5 3.5", 5, 13, 1, 1);
        }
        void Conwy()
        {
            var w = Ward("-21,-8 -7,-10 7,-10 21,-8 21,8 7,10 -7,10 -21,8", 9, 2); Gate(w, 7.5, 1, barb: 5); Towers(w, "0 1 2 3 4 5 6 7", 8, 14, 2, 6); Cross(w, 8, 9, 8, -9, 8, 2, 9); Haus(w, new Bau { x0 = -17, z0 = -9, x1 = 4, z1 = -3, at = "f", st = "5", roof = 1, steep = 1.1, use = 1 }); Haus(w, new Bau { x0 = 10, z0 = 3, x1 = 20, z1 = 9, at = "b", st = "4 4", roof = 1, steep = 1.1, use = 3 }); Stair(w, 6.5, 1); if (yard) Well(w, -8, 2);
        }
        void Beaumaris()
        {
            var o = Ward("-16,-22 16,-22 22,-16 22,16 16,22 -16,22 -22,16 -22,-16", 5, 2); Gate(o, 0.42, 2, 4, 9, 2, 1); Towers(o, "0 1 2 3 4 5 6 7 1.5 5.5 3.5 6.33 6.67 2.33 2.67", 4, 8, 2, 1);
            var w = Ward("-13,-13 13,-13 13,13 -13,13", 10, 2); Gate(w, 0.5, 4, 6, 14, 2, 1, outer: false); Gate(w, 2.5, 4, 6, 14, 2, 1, outer: false); Towers(w, "0 1 2 3", 7, 13, 2, 1); Towers(w, "1.5 3.5", 7, 13, 2, 1); if (yard) { Well(w, 3, 0); Haus(w, new Bau { x0 = -12, z0 = -8, x1 = -5, z1 = 8, at = "l", st = "5", steep = 1.1, alongX = false, use = 1 }); Haus(w, new Bau { x0 = 6, z0 = -8, x1 = 12, z1 = 8, at = "r", st = "5", steep = 1.1, alongX = false, use = 3 }); }
        }
        void Krak()
        {
            var o = Ward("-18,-16 8,-18 20,-10 22,6 14,18 -12,18 -22,6 -22,-8", 7, 2); Gate(o, 0.75, 3, 7, 11, 1, 1); Towers(o, "0 1 2 3 4 5 6 7 4.5", 5, 9, 2, 1); face = 6; var w = Ward("-12,-8 9,-10 14,0 11,13 -11,13 -15,3", 9, 3, 4, 4); Gate(w, 0.4, 3, 6, 13, 1, 1, outer: false); Towers(w, "3 4", 9, 15, 2, 1); Towers(w, "3.5", 8, 17, 1, 1); Towers(w, "1 2 5", 6, 12, 1, 1); face = 1;
            Haus(w, new Bau { x0 = -10, z0 = -3, x1 = -4, z1 = 8, st = "7", roof = 5, alongX = false, use = 2, apse = 3 }); Haus(w, new Bau { x0 = 2, z0 = 0, x1 = 9, z1 = 8, st = "7", roof = 5, use = 1 });
        }
        void Rhine()
        {
            var o = Ward("-14,-17 8,-17 18,-8 19,8 9,19 -11,19 -19,8 -19,-7", 4, 2); Gate(o, 0.3, 3, 6, 9, 1, 2); Towers(o, "2 3 5 6 7", 4, 8, 2, 3);
            var w = Ward("-11,-8 7,-10 13,-1 12,11 2,15 -9,13 -13,2", 6, 2, 4, 4); Gate(w, 0.35, 1, outer: false); Tower(w, -3, 3, 6, 19, 1, 11, 1, 0, true); Haus(w, new Bau { x0 = 3, z0 = 0, x1 = 13, z1 = 12, st = "5 4 4", roof = 2, steep = 1.7, corner = 1, wood = 2, dorm = 2, stacks = 2, use = 1, alongX = false });
            Haus(w, new Bau { x0 = -13, z0 = -6, x1 = -6, z1 = 3, st = "4 4 3", wood = 1, alongX = false, steep = 1.7, dorm = 1, stacks = 1, use = 3 }); Tower(w, -7, 10, 7, 12, 2, 3, 1.1); if (yard) Well(w, 0, -4);
        }
        void Eltz()
        {
            var w = Ward("-9,-16 7,-16 15,-9 16,7 8,15 -8,15 -16,7 -16,-9", 4, 1); Gate(w, 0.42, 3, 5, 9, 1, 2, 1.2); void H(int x0, int z0, int x1, int z1, string st, int roof, int wood, bool ax, int corner, int dorm, double steep = 1.9) => Haus(w, new Bau { x0 = x0, z0 = z0, x1 = x1, z1 = z1, st = st, roof = roof, wood = wood, alongX = ax, corner = corner, dorm = dorm, steep = steep, stacks = 1, turretWide = 1.2, use = 3, step = 2.6, rare = 0.18 });
            H(-14, -9, -5, -1, "5 4 4 4 3", 2, 4, true, 1, 1); H(4, 3, 13, 12, "5 4 4 4 4", 2, 9, true, 6, 2); H(-7, 5, 4, 13, "5 4 4 4 3", 1, 3, true, 0, 2); H(5, -9, 13, 2, "5 4 4 3", 1, 2, false, 1, 1); H(-14, 0, -7, 8, "5 4 4 4 4 3", 2, 5, false, 0, 1); H(-4, -10, 4, -4, "4 4 3", 1, 1, false, 0, 1); Tower(w, 4, 2, 4, 25, 4, 15, 1, 0, true);
        }
        void Pierrefonds()
        {
            var w = Ward("-17,-19 17,-19 17,19 -17,19", 11, 2); Gate(w, 0.7, 2, 6, 17, 2, 10); Towers(w, "0 1 2 3", 9, 18, 2, 10); Towers(w, "1.5 2.5 3.5", 8, 17, 2, 10);
            Haus(w, new Bau { x0 = -13, z0 = 9, x1 = 13, z1 = 18, at = "b", st = "5 5 5", roof = 2, steep = 2, dorm = 4, stacks = 2, use = 1 }); Haus(w, new Bau { x0 = 8, z0 = -12, x1 = 16, z1 = 8, at = "r", st = "5 5 4", roof = 2, steep = 2, dorm = 3, stacks = 2, alongX = false, use = 3 }); Haus(w, new Bau { x0 = -15, z0 = -13, x1 = -4, z1 = -3, st = "6 6 6 5", roof = 2, steep = 2, corner = 1, stacks = 1, use = 3 });
            Haus(w, new Bau { x0 = -14, z0 = 0, x1 = -8, z1 = 7, st = "10", roof = 1, steep = 2, alongX = false, apse = 1, use = 2 });
        }
        void Segovia()
        {
            var w = Ward("-5,-22 5,-22 10,-11 12,5 12,17 -12,17 -12,5 -10,-11", 7, 2); Tower(w, 0, -17, 8, 14, 1, 3, 1.1); foreach (int s in new[] { -1, 1 }) { Tower(w, s * 5, -20, 4, 13, 2, 15); Tower(w, s * 9, -10, 5, 13, 2, 3, 1.2); Tower(w, s * 11, 4, 4, 14, 2, 15); }
            Haus(w, new Bau { x0 = -8, z0 = -13, x1 = 8, z1 = 6, st = "5 5 3", roof = 1, steep = 1.2, alongX = false, dorm = 4, use = 1 }); Haus(w, new Bau { x0 = -12, z0 = 6, x1 = 12, z1 = 15, st = "6 6 6 5", roof = 5, corner = 4, mx = 3, mz = 1, turretWide = 1.3, use = 3 }); Gate(w, 4.5, 1);
        }
        void Coca()
        {
            var o = Ward("-18,-18 18,-18 18,18 -18,18", 6, 3); Gate(o, 0.5, 2, 5, 10, 4, 12); Towers(o, "0 1 2 3", 8, 10, 4, 12); Towers(o, "1.5 2.5 3.5", 6, 9, 4, 12); var w = Ward("-11,-11 11,-11 11,11 -11,11", 9, 3); Gate(w, 0.5, 1, outer: false); Towers(w, "0 1 3", 7, 14, 4, 12); Towers(w, "2", 10, 18, 1, 12); if (yard) Well(w, 0, 0);
        }
        void Sirmione()
        {
            bank = "-17,-17 32,-17 32,17 -17,17"; var w = Ward("-9,-9 9,-9 9,9 -9,9", 7, 2); Gate(w, 0.62, 3, 5, 11, 1, 1); Towers(w, "0 1 2 3", 5, 12, 1, 1); Tower(w, -3, 1, 6, 22, 1, 1); wet = true; var d = Ward("9,-7 25,-7 25,7 9,7", 4, 2); wet = false; Towers(d, "1 2", 5, 9, 1, 1); Do(5, () => { Use(d); g = Side(d, 1.5, B(4)); int w0 = way; way = B(4); hs = B(1); low = 0; int gr = grate; grate = 1; int dd = gy; g.Box(0, base0 - V(12, 6, 3, 1), -V(6, 3, 1, 1), way, gy + B(2.4), wt + V(6, 3, 1, 1), 0); way = w0; grate = gr; }); if (yard) { Well(w, 3, 3); Stair(w, 2.7, 1); }
        }
        void DelMonte()
        {
            var w = Ward("-6,-14 6,-14 14,-6 14,6 6,14 -6,14 -14,6 -14,-6", 13, 7); Towers(w, "0 1 2 3 4 5 6 7", 7, 14, 4, 1, 1, 0, 1); Use(w); var q = Side(w, 0.5, way); ways.Add((q, 0, gy, 0));
            Do(4, () => { for (int i = 0; i < 8; i++) { double s = w.r.From[i] + w.r.Ln[i] / 2; if (i > 0) Loop(w.r, s, gy + B(3), 6, Wall0); Loop(w.r, s, gy + B(8), 7, Wall0); var c = w.r.Grow(-wt); double s1 = c.From[i] + c.Ln[i] / 2; int e0 = Max(1, (int)(U * 0.7)); c.Each(-Wall0, 0, (x, z, k, s2) => { double u = Abs(s2 - s1); if (u < e0 && i % 3 == 0) g.Box(x, gy, z, x + 1, gy + B(2.4), z + 1, k < -Wall0 / 2 ? W2 : (byte)0); else if (u < e0 * 0.8) foreach (double q in new[] { 3.4, 8.4 }) g.Box(x, gy + B(q), z, x + 1, gy + B(q + 1.6), z + 1, k < -Wall0 / 2 ? G : (byte)0); }); } Fill(w.r, gy + B(6.4), gy + B(6.4) + V(4, 2, 1, 1), -V(3, 2, 1, 1), 0, T); g = q; Way(0, wt, gy); int e = V(8, 4, 2, 1), y = gy + hs + Top(head, way) + V(12, 6, 2, 1), o = V(6, 3, 1, 1); foreach (int x in new[] { -e - V(12, 6, 3, 1), way + e }) g.Box(x, gy, -o, x + V(12, 6, 3, 1), y, 0, T); int a0 = -e - V(16, 8, 4, 2), n = way - 2 * a0; g.Box(a0, y, -o - V(2, 1, 0, 0), a0 + n, y + V(5, 3, 1, 1), 0, T); for (int x = 0; x < n; x++) { int h = (int)((Min(x, n - 1 - x) + 1) * 0.55); g.Box(a0 + x, y + V(5, 3, 1, 1), -o, a0 + x + 1, y + V(7, 4, 2, 1) + h, 0, T); } });
        }
        void Malbork()
        {
            var o = Ward("-21,-20 21,-20 21,20 -21,20", 5, 2); Gate(o, 0.4, 3, 7, 11, 1, 13); Towers(o, "0 1 2 3 1.5 3.5", 5, 9, 1, 2); Bau H(int x0, int z0, int x1, int z1, bool ax) => new Bau { x0 = x0, z0 = z0, x1 = x1, z1 = z1, st = "5 5 4 3", roof = 3, steep = 1.5, alongX = ax, use = 1, step = 2.6 }; Haus(o, H(-13, -11, 13, -3, true)); Haus(o, H(-13, 7, 13, 15, true)); var l = H(-13, -3, -5, 7, false); l.e0 = l.e1 = 4; Haus(o, l); l = H(5, -3, 13, 7, false); l.e0 = l.e1 = 4; Haus(o, l);
            foreach (var (x, z) in new[] { (-12, -10), (12, -10), (-12, 14), (12, 14) }) Tower(o, x, z, 3, 21, 1, 2, 1, 0, true); Tower(o, 12, 2, 6, 30, 1, 13, 1, 0, true); Haus(o, new Bau { x0 = 14, z0 = 7, x1 = 19, z1 = 14, st = "13", roof = 1, steep = 1.6, apse = 4, use = 2 });
        }
        void Mir()
        {
            var w = Ward("-14,-13 14,-13 14,13 -14,13", 8, 2); Gate(w, 0.5, 3, 8, 18, 7, 2); Towers(w, "0 1 2 3", 8, 16, 7, 2); Haus(w, new Bau { x0 = -10, z0 = 5, x1 = 14, z1 = 13, at = "B", st = "5 5 4", roof = 1, steep = 1.4, wall = L, skin = 1, dorm = 4, dk = 0, stacks = 3, use = 1 }); Haus(w, new Bau { x0 = 6, z0 = -9, x1 = 14, z1 = 5, at = "R", st = "5 5 4", roof = 1, steep = 1.4, wall = L, skin = 1, alongX = false, e1 = 4, dorm = 2, dk = 0, stacks = 1, use = 3 }); if (yard) Well(w, -5, 0); Stair(w, 3.4, 1);
        }
        void Podolia()
        {
            var w = Ward("-21,-5 -10,-11 8,-11 21,-6 23,4 12,11 -9,12 -22,6", 7, 2); Gate(w, 0.6, 3, 7, 13, 1, 3, 1.1); Towers(w, "1 3 5", 7, 12, 2, 3, 1.5); Towers(w, "0 4 7", 6, 14, 2, 3, 1.7); Towers(w, "2 6", 6, 11, 1, 2, 1.3); Towers(w, "5.5", 6, 10, 2, 3, 1.4); Haus(w, new Bau { x0 = -6, z0 = 3, x1 = 7, z1 = 11, at = "b", st = "5", roof = 2, steep = 1.4, use = 1 }); if (yard) { Well(w, 2, -4); Shed(w, 2.5, 8, 3, 2); Haus(w, new Bau { x0 = 9, z0 = -4, x1 = 15, z1 = 2, st = "4", steep = 1.4, use = 3 }); } Stair(w, 1.4, -1);
        }
        void Khotyn()
        {
            var w = Ward("-9,-17 9,-17 13,-2 10,16 -10,16 -13,-2", 14, 3); Gate(w, 0.5, 3, 9, 19, 1, 2, 1.1); Towers(w, "3 4", 9, 19, 2, 2, 1.2); Towers(w, "2 5", 9, 18, 2, 2, 1.1); Towers(w, "1 0", 6, 17, 2, 2, 1.2); skin = 7; Haus(w, new Bau { x0 = -6, z0 = 5, x1 = 6, z1 = 13, at = "b", st = "5 5", roof = 2, steep = 1.4, use = 1 }); skin = 1; if (yard) Haus(w, new Bau { x0 = -10, z0 = -7, x1 = -4, z1 = 1, st = "7", roof = 1, steep = 1.5, alongX = false, use = 2 });
        }
        void Muiden()
        {
            var w = Ward("-12,-12 12,-12 12,12 -12,12", 7, 2); Gate(w, 0.5, 3, 7, 12, 1, 2, 1.1); Towers(w, "0 1 2 3", 7, 13, 2, 2, 1.25); Haus(w, new Bau { x0 = -8, z0 = 3, x1 = 8, z1 = 12, at = "B", st = "5 4 4", roof = 3, steep = 1.5, dorm = 3, stacks = 2, use = 1 }); if (yard) Well(w, 3, -3); Stair(w, 3.5, 1);
        }
        void Scottish()
        {
            var w = Ward("-13,-15 13,-15 13,13 -13,13", 3, 1); Gate(w, 0.35, 1); Towers(w, "0 1", 4, 5, 2, 2, 1.2); Bau H(int x0, int z0, int x1, int z1, string st, bool ax) => new Bau { x0 = x0, z0 = z0, x1 = x1, z1 = z1, st = st, roof = 3, steep = 1.5, alongX = ax, corner = 1, turretWide = 1.5, stacks = 1, use = 3, step = 2.8, rare = 0.35, up = new Row { head = 0, wide = 0.8, high = 1.5, sill = 1.1, cols = 2, rows = 1 } }; Haus(w, H(-7, -1, 6, 9, "5 4 4 4 4", true)); Haus(w, H(0, -9, 8, 0, "5 4 4 4 3", false)); Tower(w, -1, -2, 4, 25, 2, 14, 1.2, 0, true); if (yard) { Well(w, -8, -8); Shed(w, 1.5, 7, 3, 2); }
        }
        void Irish()
        {
            var w = Ward("-17,-20 17,-20 17,14 -17,14", 4, 1); Gate(w, 0.5, 3, 5, 8, 1, 1); Towers(w, "0 1 2 3", 5, 7, 2, 8); Haus(w, new Bau { x0 = -7, z0 = -8, x1 = 7, z1 = 9, st = "6 6 6", roof = 5, use = 1, step = 3.2, raise = 1, rare = 0.2 }); foreach (var (x, z) in new[] { (-6, -8), (6, -8), (-6, 9), (6, 9) }) Tower(w, x, z, 5, 22, 1, 1, 1, 0, true); Haus(w, new Bau { x0 = -5, z0 = -5, x1 = 5, z1 = 6, st = "18 1", roof = 1, steep = 1.2, alongX = false, step = 99, low = new Row { wide = 0 }, up = new Row { wide = 0 }, door = 9 });
            Do(4, () => { Use(w); for (int s = 0; s < 2; s++) { g = s == 0 ? home.At(0, 0, X(-9)) : home.At(0, 0, X(10), 2); int a0 = X(-6), a1 = X(6), d = B(1.4); double r = (a1 - a0) / 2.0 - B(2.4); int y1 = gy + (int)Round(19 * highK) * U, y0 = y1 - B(1) - (int)r; for (int x = a0; x < a1; x++) { double u = Abs(x + 0.5); int lo = u > r ? y0 - B(2) : y0 + Rise(2, r, u); if (lo < y1) g.Box(x, lo, 0, x + 1, y1, d, S); if (u > r - 1 && u < r + V(8, 4, 2, 1)) { } } Parapet0(new Ring(B(2), new double[] { a0, a1 }, new double[] { 0, 0 }, d), y1, 0, mer); } }); if (yard) { Well(w, -11, -8); Shed(w, 1.5, 8, 3, 2); Haus(w, new Bau { x0 = 10, z0 = -16, x1 = 15, z1 = -8, st = "4", alongX = false, steep = 1.4, cover = Mat(g, "Hay"), use = 3 }); }
        }
        void Corvin()
        {
            var w = Ward("-12,-14 9,-15 16,-5 14,11 2,17 -12,13 -17,0", 8, 2); Gate(w, 0.62, 3, 7, 16, 1, 3, 1.1, span: 20); Towers(w, "6", 8, 17, 2, 3, 1.2); Towers(w, "0", 7, 14, 2, 3, 1.2); Towers(w, "2", 6, 13, 2, 3, 1.3); Towers(w, "4", 9, 19, 1, 3, 1.1); Towers(w, "3", 6, 13, 2, 3, 1.3); Haus(w, new Bau { x0 = 6, z0 = -9, x1 = 14, z1 = 9, st = "5 5 4", roof = 2, steep = 1.9, alongX = false, corner = 1, mz = 3, turretWide = 1.2, dorm = 2, use = 1 }); Haus(w, new Bau { x0 = -11, z0 = 4, x1 = 3, z1 = 12, st = "5 5 3", roof = 2, steep = 1.9, dorm = 3, stacks = 1, use = 3 }); Haus(w, new Bau { x0 = -13, z0 = -9, x1 = -7, z1 = 0, st = "9", roof = 1, steep = 1.8, alongX = false, apse = 3, use = 2 }); if (yard) Well(w, 0, -3);
        }
        void Nordic()
        {
            var w = Ward("-9,-4 9,-6 14,5 6,14 -8,13 -13,5", 10, 2, 1, 3); Towers(w, "0 1 3", 10, 15, 2, 8, 1, 1); Haus(w, new Bau { x0 = -6, z0 = 5, x1 = 5, z1 = 12, at = "b", st = "5 4", roof = 2, steep = 1.2, use = 1 }); var o = Ward("-11,-17 8,-18 15,-8 9,-1 -9,-1 -15,-8", 6, 2); Towers(o, "0 1", 8, 9, 2, 8); Gate(o, 0.5, 1); Gate(w, 0.55, 1, outer: false); if (yard) { Well(o, 3, -9); Haus(o, new Bau { x0 = -12, z0 = -12, x1 = -6, z1 = -5, st = "4", roof = 1, alongX = false, steep = 1.2, use = 3 }); }
        }
        void Kremlin()
        {
            var w = Ward("-21,-17 17,-17 22,-6 18,16 -16,17 -24,2", 7, 2); Gate(w, 0.45, 3, 7, 16, 1, 4, 1.5); Towers(w, "0 3", 7, 13, 2, 4, 1.5); Towers(w, "1 2 4 5", 6, 12, 1, 4, 1.6); Towers(w, "3.5", 6, 11, 1, 4, 1.4); Sobor(w, -7, 5, 9, 9, L, Au); byte s0 = S, r0 = R; S = L; R = Au; Tower(w, 2, 10, 4, 21, 4, 18, 1, 0, true); S = s0; R = r0;
            Haus(w, new Bau { x0 = 7, z0 = 3, x1 = 17, z1 = 12, st = "4 4 3", roof = 2, steep = 1.6, wall = L, skin = 1, dorm = 2, stacks = 2, use = 1 }); if (yard) { Well(w, 6, -7); Haus(w, new Bau { x0 = -20, z0 = -9, x1 = -14, z1 = -2, st = "4 3", steep = 1.4, alongX = false, wall = L, skin = 1, use = 3 }); } Stair(w, 5.4, -1);
        }
        void Ostrog()
        {
            var w = Ward("-17,-14 17,-14 17,14 -17,14", 4, 1); Gate(w, 0.5, 3, 6, 11, 1, 4, 1.5); Towers(w, "0 2", 6, 9, 1, 2, 1.6, 1); Towers(w, "1 3", 6, 9, 4, 2, 1.6, 1); sign = 0; Haus(w, new Bau { x0 = -9, z0 = 1, x1 = -3, z1 = 12, st = "5", steep = 1.5, alongX = false, use = 2 }); Tower(w, -6, 4, 6, 12, 7, 2, 2.6, 0, true); sign = 1;
            Haus(w, new Bau { x0 = 3, z0 = 5, x1 = 13, z1 = 12, st = "4 3", steep = 1.2, stacks = 1, use = 1 }); if (yard) { Haus(w, new Bau { x0 = 8, z0 = -10, x1 = 15, z1 = -4, st = "4", steep = 1.2, stacks = 1, use = 3 }); Haus(w, new Bau { x0 = -15, z0 = -10, x1 = -9, z1 = -3, st = "4", steep = 1.2, alongX = false, use = 3 }); Well(w, 3, -2); }
        }
        // ---- masonry: walls of any outline, what crowns them, loopholes. Sizes in voxels are given for each scale, sizes in blocks go through B ----
        readonly Args a; Pen g; readonly Pen home; readonly int Q, U, sh, seed, kind; readonly bool flip;
        int look = 7, sign = 4, win = 6, t, fl, hn, yp, over, bw, props = 1; bool stained; double pitch = 1; Func<int, int> rows; byte S, S2, S3, S4, T, D, F, R, R2, K, K2, G, M, W, W2, P, B0, C, C2, L, Rk, Rk2, Rk3, Wa;
        int low, gy, top, wt, mer = 1, un = 1, tun = 1, loops = 2, skin = 1, face = 1, shape = 1, tops = 1, way, hs, head = 2, grate = 2, cut0 = int.MaxValue; bool hoards, gallery, roofed, inside;
        Func<int, int, bool> clip;
        int V(int f, int h, int q, int m) => Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m;
        int B(double b) => (int)Round(b * U);
        int Or(string id, int usual) => a[id] > 0 ? a[id] : usual;
        bool In(int x, int z) => clip == null || clip(x, z);
        static readonly string[] Kin0 = { "Granite GraniteBricks GraniteAged GraniteCobble", "Andesite AndesiteBricks AndesiteCobble", "Chalk ChalkBricks ChalkCobble", "Limestone LimeBricks LimeCobble LimeAged", "Mudbrick LimeCobble ClayCobble", "Rammed LimeCobble LimeAged", "Sandstone SandBricks SandCobble", "Claystone ClayBricks ClayCobble Conglomerate", "Basalt BasaltBricks BasaltCobble", "Shale ShaleBricks Slate", "Phyllite PhylliteBricks PhylliteCobble", "Bauxite BauxiteBricks", "RedBrick OrangeBrick BrownBrick", "TanBrick BrownBrick", "BlackBrick Clinker", "Larch Birch", "Oak Walnut", "Pine Oak", "Walnut Ebony", "Suevite GraniteCobble Granite", "Aged Ebony", "Plaster ChalkCobble LimeCobble", "DaubLight DaubTan", "DaubYellow DaubTan", "DaubPink DaubOrange", "WhiteMarble Chalk ChalkBricks", "Travertine LimeCobble Limestone" };
        static string Kin(string id, int k) { foreach (var f in Kin0) { var q = f.Split(' '); int i = Array.IndexOf(q, id); if (i >= 0) return q[(i + 1 + k % (q.Length - 1)) % q.Length]; } return id; }
        double Wave(double x, double z, int s0) { double gx = Floor(x), gz = Floor(z), fx = x - gx, fz = z - gz; fx = fx * fx * (3 - 2 * fx); fz = fz * fz * (3 - 2 * fz); double A(int i, int j) => Hash01((int)gx + i, (int)gz + j, s0 + seed * 7); return (A(0, 0) * (1 - fx) + A(1, 0) * fx) * (1 - fz) + (A(0, 1) * (1 - fx) + A(1, 1) * fx) * fz; }
        byte Stone(int y) => skin == 9 && y >= cut0 ? D : S;
        void Fill(Ring r, int y0, int y1, int from, int to, byte c) { if (clip == null) { r.Fill(g, y0, y1, from, to, c); return; } if (y1 > y0) r.Each(from, to, (x, z, k, s) => { if (clip(x, z)) g.Box(x, y0, z, x + 1, y1, z + 1, c); }); }
        void Body(Ring r, int y0, int y1, int from, int to)
        {
            if (y1 <= y0) return; if (skin == 9 && cut0 > y0 && cut0 < y1) { Fill(r, y0, cut0, from, to, S); Fill(r, cut0, y1, from, to, D); if (Q < 3) Fill(r, cut0 - V(4, 2, 1, 1), cut0, from - V(2, 1, 0, 0), from + 1, T); } else Fill(r, y0, y1, from, to, Stone(y0)); int fa = Q == 0 ? to : Min(to, from + V(16, 8, 2, 1));
            switch (skin)
            {
                case 2: r.Each(from, fa, (x, z, k, s) => { if (In(x, z)) for (int b = y0 >> sh; b << sh < y1; b++) { double h = Hash01((x >> sh) * 3 + seed, b * 5 + 1, z >> sh); if (h < 0.24) g.Box(x, Max(y0, b << sh), z, x + 1, Min(y1, b + 1 << sh), z + 1, h < 0.055 ? S3 : h < 0.15 ? S2 : S4); } }); break;
                case 3: { int per = V(48, 24, 12, 6), bh = V(16, 8, 3, 2); for (int y = gy + V(32, 16, 8, 4) - 9 * per; y < y1; y += per) Fill(r, Max(y0, y), Min(y1, y + bh), from, fa, D); break; }
                case 4: r.Each(from - V(1, 1, 0, 0), fa, (x, z, k, s) => { double c = r.Corner(s); if (c < U && In(x, z)) for (int b = y0 >> sh; b << sh < y1; b++) if (c < ((b & 1) == 0 ? U : U / 2)) g.Box(x, Max(y0, b << sh), z, x + 1, Min(y1, b + 1 << sh), z + 1, T); }); break;
                case 5:
                    { int st = V(4, 2, 1, 1), m = V(16, 16, 12, 8); double f = r.Disc ? Max(1, Round(r.Len / (st * m))) * st * m / r.Len : 1; r.Each(from, fa, (x, z, k, s) => { if (!In(x, z)) return; int p = (int)Floor((s * f + (r.Disc || r.Open ? 0 : 0.01)) / st); for (int b = y0 / st; b * st < y1; b++) if ((p + b) % m == 0 || (p - b + 4096 * m) % m == 0) g.Box(x, Max(y0, b * st), z, x + 1, Min(y1, b * st + st), z + 1, D); }); break; }
                case 6:
                    if (Q > 1) { r.Each(from, from + 1, (x, z, k, s) => { if (In(x, z)) for (int b = y0 / 2; b * 2 < y1; b++) if (Hash01((int)(s / 4 + (b & 1) * 0.5), b, 5 + (int)Floor(r.Cx)) < 0.3) g.Box(x, Max(y0, b * 2), z, x + 1, Min(y1, b * 2 + 2), z + 1, S4); }); break; }
                    { int ch = U / 2, l = U; r.Each(from, from + 1, (x, z, k, s) => { if (In(x, z)) for (int b = y0 / ch; b * ch < y1; b++) { double q = s + (b & 1) * l / 2; bool post = q - Floor(q / l) * l < 1; if (post) g.Box(x, Max(y0, b * ch), z, x + 1, Min(y1, b * ch + ch), z + 1, 0); else if (b * ch >= y0) g.Set(x, b * ch, z, 0); } }); break; }
                case 7: { int per = V(12, 6, 3, 3), bh = V(4, 2, 1, 1); for (int y = (y0 / per) * per; y < y1; y += per) if (y + bh > y0) Fill(r, Max(y0, y), Min(y1, y + bh), from, fa, D); break; }
                case 8: { int per = V(12, 6, 3, 2); for (int y = (y0 / per) * per; y < y1; y += per) { if (y < y0) continue; Fill(r, y, Min(y1, y + V(2, 1, 1, 1)), from, from + V(3, 2, 1, 1), W2 == S || Q > 1 ? D : W2); if (Q < 2) Fill(r, y, Min(y1, y + 1), from, from + V(2, 1, 0, 0), 0); if (Q == 0) { Fill(r, y + 1, Min(y1, y + 2), from, from + 1, 0); Fill(r, y + per - 1, Min(y1, y + per), from, from + 1, 0); } } break; }
                case 10:
                    { int st = V(16, 4, 1, 1); r.Each(from, fa, (x, z, k, s) => { if (!In(x, z)) return; double q = Q == 0 ? Floor((x + z) / (double)U) * U : Floor(s / st) * st; for (int y = y0; y < y1; y += st) { double v = (y - gy) / (double)B(5.2) + (Wave(q / B(2.4), y / (double)B(1.8), 31) - 0.5) * 1.2 + (Wave(q / B(0.7), y / (double)B(0.6), 32) - 0.5) * 0.3; if (v > 1.5) break; if (v < 0.52) g.Box(x, y, z, x + 1, Min(y1, y + st), z + 1, v < 0.16 ? S4 : S2); } }); break; }
                case 11:
                    { int st = V(4, 2, 1, 1), m = V(12, 12, 10, 8), per = V(14, 14, 12, 9); double f = r.Disc ? Max(1, Round(r.Len / (st * m))) * st * m / r.Len : 1; r.Each(from, fa, (x, z, k, s) => { if (!In(x, z)) return; int p = (int)Floor(s * f / st), w = Abs((p % m + m) % m - m / 2); for (int b = Max(y0, gy + B(2)) / st; b * st < y1; b++) if ((b + w) % per < V(2, 2, 1, 1)) g.Box(x, Max(y0, b * st), z, x + 1, Min(y1, b * st + st), z + 1, D); }); break; }
                case 12: { int per = V(32, 16, 8, 4); for (int y = y0 / per * per; y < y1; y += per) if (y + per / 2 > y0) Fill(r, Max(y0, y), Min(y1, y + per / 2), from, fa, D); break; }
            }
        }
        int Under0(Ring r, int y, int kd)
        {
            if (kd < 2) { if (Q < 3) Fill(r, y - V(4, 2, 1, 1), y, -V(2, 1, 1, 0), 0, T); return 0; } if (kd == 2) { var o2 = Outs("112234", "1122", "11", "1"); for (int i = 0; i < o2.Length; i++) Fill(r, y - o2.Length + i, y - o2.Length + i + 1, -o2[i], 0, T); return o2[^1]; }
            int o = kd == 3 ? V(5, 3, 1, 1) : kd == 4 ? V(12, 6, 2, 1) : V(9, 5, 2, 1), wide = kd == 3 ? V(4, 2, 1, 1) : kd == 4 ? V(7, 4, 2, 1) : V(6, 3, 1, 1), gap = kd == 3 ? V(10, 6, 3, 1) : kd == 4 ? V(11, 6, 2, 2) : V(8, 5, 2, 1), h = kd == 3 ? V(15, 8, 3, 2) : kd == 4 ? V(26, 13, 5, 2) : V(44, 22, 10, 5), arch = kd == 3 ? V(8, 4, 2, 1) : kd == 4 ? V(9, 5, 1, 1) : V(8, 4, 1, 1), lid = V(4, 2, 1, 1), pt = V(8, 4, 2, 1); byte c = kd == 5 ? S : T;
            r.Each(-o, 0, (x, z, k, s) =>
            {
                if (!In(x, z)) return; int d = -k; bool on = r.On(s, wide, gap, out double p, out _); if (on) { int lo = kd == 3 ? h - (int)(Sq(d / (double)o) * (h - arch) * 0.9) : kd == 4 ? h - (d - 1) * 3 / o * (h / 3) : h - (int)Round((d - 1) / (double)o * V(12, 6, 3, 1)); g.Box(x, y - Max(lid, lo), z, x + 1, y, z + 1, kd == 5 ? Stone(y) : T); return; }
                double v = Abs(2 * p - 1); int a0 = lid + (int)Round((arch - lid) * (1 - Sqrt(Max(0, 1 - v * v)))); if (kd == 4 && Q < 2 && d <= o - pt) return; g.Box(x, y - a0, z, x + 1, y, z + 1, kd == 5 ? Stone(y) : T);
            });
            return o;
        }
        void Parapet0(Ring r, int y, int o, int kd)
        {
            int ph = V(16, 8, 4, 2), pt = V(8, 4, 2, 1); if (kd == 10)
            {
                int th = V(22, 11, 5, 3), hh = V(24, 12, 6, 3), gw = V(9, 5, 2, 1); byte c0 = Stone(y); r.Each(-o, th - o, (x, z, k, s) => { if (!In(x, z)) return; int kk = k + o; int up = hh - (int)((th - kk) * V(9, 9, 10, 10) / 22.0); bool hole = !r.On(s, V(60, 30, 14, 7), gw + (th - kk) * V(4, 4, 4, 3) / 10, out _, out _); if (hole) up = Min(up, V(12, 6, 2, 1)); g.Box(x, y, z, x + 1, y + up, z + 1, c0); g.Box(x, y + up - V(3, 2, 1, 1), z, x + 1, y + up, z + 1, T); }); return;
            }
            Body(r, y, y + ph, -o, -o + pt); if (kd == 12) { Fill(r, y + ph - V(3, 2, 1, 1), y + ph, -o - V(1, 1, 0, 0), -o + pt, T); return; } if (Q < 2) { Fill(r, y, y + V(3, 2, 0, 0), -o - V(2, 1, 0, 0), -o, T); Fill(r, y + ph - V(2, 1, 0, 0), y + ph, -o - 1, -o, T); }
            int mw = Pick0(kd, "16 8 4 2,14 7 3 3,20 10 5 3,16 8 4 3,28 14 7 3,16 8 4 2,28 13 7 3,18 9 4 2,14 7 3 2,0 0 0 0,14 7 3 1"), gap = Pick0(kd, "12 6 3 2,10 5 3 2,12 6 3 2,8 4 2 2,6 3 2 1,12 6 3 2,8 4 2 1,10 5 3 2,8 4 2 1,0 0 0 0,5 3 2 1"), h = Pick0(kd, "16 8 4 2,14 7 3 2,24 12 6 3,20 10 4 2,24 12 6 3,14 7 3 2,20 10 5 3,12 6 3 2,28 14 6 3,0 0 0 0,24 12 6 2"); int cap = V(2, 1, 1, kd == 3 || kd == 1 ? 0 : 0), yb = y + ph;
            r.Each(-o, -o + pt, (x, z, k, s) =>
            {
                if (!In(x, z) || !r.On(s, mw, gap, out double p, out _)) return; int kk = k + o, hh = h; double v = Abs(2 * p - 1); byte c = Stone(yb), tip = T; bool corner = !r.Disc && !r.Open && r.Corner(s) < mw - 0.01; if (corner && kd != 3) v = Min(1, r.Corner(s) / mw); int lid = cap;
                switch (kd)
                {
                    case 2: if (corner) { hh += V(12, 6, 3, 1); break; } hh += Q > 1 ? v < 0.4 ? V(0, 0, 2, 1) : 0 : v < 0.22 ? V(12, 6, 0, 0) : v < 0.6 ? V(7, 3, 0, 0) : V(1, 0, 0, 0); if (v >= 0.6 && Q < 2) lid = V(3, 2, 0, 0); if (Q < 2 && v < 0.6 && (kk < 1 || kk >= pt - 1)) hh = h; break;
                    case 3: hh = (int)Round(h * (0.6 + 0.4 * Pow(v, 1.15)) + 0.2); break;
                    case 4: case 9: hh = h - (int)Round((1 - Sqrt(Max(0, 1 - v * v))) * mw * 0.5); lid = V(3, 2, 1, 0); break;
                    case 5: hh = v < 0.36 ? h : v < 0.7 ? h * 2 / 3 : h / 3; break;
                    case 6: { double e = (1 - v) * mw / 2, f = Min(kk + 0.5, pt - 0.5 - kk) * mw / pt; hh = h + (int)Round(Min(e, f) * V(1, 1, 1, 0)); lid = V(3, 2, 2, 0); break; }
                    case 7: if (v * mw / 2 < V(2, 1, 1, 1) * 0.76 && (Q < 3 || r.Open || r.N == 4)) { int a0 = h / 5, b0 = h - Max(1, h / 4); g.Box(x, yb, z, x + 1, yb + a0, z + 1, c); g.Box(x, yb + b0, z, x + 1, yb + h, z + 1, cap > 0 && h - cap >= b0 ? T : c); return; } break;
                    case 8: hh = h + (int)Round(Min(kk + 1, pt - kk) * V(10, 10, 10, 0) / 10.0) - V(1, 1, 0, 0); lid = V(3, 2, 1, 1); tip = R; break;
                    case 11: hh = Max(1, (int)Round(h * (corner ? 1.5 : 1) * (1 - Max(v, Q < 2 ? Abs(2 * (kk + 0.5) / pt - 1) * 0.7 : 0) * 0.92))); break;
                }
                g.Box(x, yb, z, x + 1, yb + hh, z + 1, c); if (lid > 0) g.Box(x, yb + hh - lid, z, x + 1, yb + hh, z + 1, tip);
            });
            if (kd == 1 && Q < 2) r.Each(-o - 1, -o + pt + 1, (x, z, k, s) => { if (In(x, z) && r.On(s, mw, gap, out _, out _)) g.Box(x, yb + h - V(3, 2, 0, 0), z, x + 1, yb + h, z + 1, T); }); if (kd == 8 && Q < 3) r.Each(-o - 1, -o + pt + 1, (x, z, k, s) => { if (In(x, z) && r.On(s, mw, gap, out _, out _) && (k < -o || k >= -o + pt)) g.Box(x, yb + h - V(3, 2, 1, 0), z, x + 1, yb + h, z + 1, R); });
        }
        int Pick0(int kd, string list) => int.Parse(list.Split(',')[kd - 1].Split(' ')[Q]);
        int Crest(Ring r, int y, int under, int kd, byte floor) { int o = Under0(r, y, under); Fill(r, y - V(6, 3, 2, 1), y, 0, 9999, floor); Parapet0(r, y, o, kd); return o; }
        void Foot(Ring r, int y0, int y1)
        {
            if (face == 4 || face == 6) { int h = face == 6 ? (int)((y1 - gy) * 0.62) : Min(B(2.6), (y1 - gy) / 2), o = face == 6 ? V(22, 11, 6, 3) : V(12, 6, 3, 2); for (int i = 1; i <= o; i++) { int e = h * (o - i + 1) / o; if (e > 0) Fill(r, y0, gy + e, -i, 1 - i, skin == 10 ? S2 : S); } if (Q < 3) Fill(r, gy + h, gy + h + V(3, 2, 1, 1), -V(2, 1, 1, 0), 0, T); return; }
            if (skin == 8) return; { int h = V(10, 5, 2, 1), o = V(3, 2, 1, 0); Fill(r, y0, gy + h, -o, 0, skin == 10 ? S : T == S ? S2 : S); if (Q < 2) Fill(r, gy + h, gy + h + V(2, 1, 0, 0), -o + 1, 0, skin == 10 ? S : T); }
        }
        void Ribs(Ring r, int y0, int yt)
        {
            if (face == 2) { int o = V(5, 3, 1, 1), wide = V(16, 8, 4, 2); r.Each(-o, 0, (x, z, k, s) => { if (In(x, z) && r.On(s, wide, B(3.4), out _, out _)) g.Box(x, y0, z, x + 1, yt, z + 1, S); }); }
            if (face == 3) { int o = V(20, 10, 4, 2), wide = V(18, 9, 4, 2); r.Each(-o, 0, (x, z, k, s) => { if (!In(x, z) || !r.On(s, wide, B(3.6), out _, out _)) return; int d = -k, y = yt - B(0.6) - d * V(24, 12, 6, 3) / o * V(2, 2, 2, 2) / 2 - (d > o / 2 ? (yt - gy) / 3 : 0); y = Max(y, y0 + V(12, 6, 3, 2)); g.Box(x, y0, z, x + 1, y, z + 1, S); g.Box(x, y - V(4, 2, 1, 1), z, x + 1, y, z + 1, T); }); }
        }
        // ---- roofs over an outline ----
        Func<int, int> Lift(int style, int core, double steep)
        {
            int run = V(4, 2, 1, 1); switch (style)
            {
                case 3: { double m = Max(run, Min(core * 0.34, V(18, 9, 4, 2))); return e => { double q = (e / run + 1) * run; return Max(1, (int)Round(q <= m ? q * 0.85 : m * 0.85 + (q - m) * 2.5 * steep)); }; }
                case 4: return Rows(2.7 * steep, run);
                case 5: { double h = core * 1.75 * steep; return e => { double q = Min(1, (e / run + 0.7) * run / (double)core); return Max(1, (int)Round(h * (q < 0.18 ? 0.44 * q : q < 0.52 ? 0.08 + 0.4 * Sqrt(Max(0, 1 - Sq(1 - (q - 0.18) / 0.34))) : 0.48 + 0.52 * Pow((q - 0.52) / 0.48, 1.7)))); }; }
                case 8: return Rows(0.62 * steep, run);
                case 9: { double m = Round(core * 0.36 / run) * run; return e => { double q = (e / run + 1) * run; return Max(1, (int)Round(q <= m ? q * 0.55 : m * 0.55 + (q - m) * 1.5 * steep)); }; }
                default: return Rows(1.55 * steep, run);
            }
        }
        int Dach(Ring u, int y, int style, byte c, double steep, int th, bool tip = true, int ov = -1)
        {
            if (ov < 0) ov = style == 9 ? V(12, 6, 2, 1) : V(7, 4, 1, 1); var e = u.Grow(ov); var lift = Lift(style, e.Core, steep); int thick = V(5, 3, 2, 1), most = 0, neck = V(14, 7, 4, 2), last = style == 5 && e.Core > 3 * neck ? e.Core - neck : 9999, run = V(4, 2, 1, 1);
            e.Each(0, 9999, (x, z, k, s) => { k = Min(k, last); int tp = lift(k), lo = k > 0 ? Min(tp - thick, lift(Max(0, k - (e.N == 4 ? 1 : 2))) - 1) : Max(0, tp - thick); if (k >= ov && k < ov + th) lo = 0; most = Max(most, tp); g.Box(x, y + Max(0, lo), z, x + 1, y + tp, z + 1, R2 != c && Hash01((int)(s / V(6, 3, 2, 2)) + 77, k / run, seed) < 0.16 ? R2 : c); }); if (Q < 2) e.Fill(g, y - V(3, 2, 0, 0), y, V(3, 2, 0, 0), ov, W2);
            if (last < 9999) { Lookout(e.TopX, e.TopZ, y + most, neck * 2 - V(6, 3, 2, 0), false, c, steep * 0.8); return y + most; } if (tip) Tip(e.TopX, e.TopZ, y + most, 1, style == 8 ? 0.8 : 1); return y + most;
        }
        void Gaube(double cx, double cz, double far, int y, Func<int, int> lift, int turn, int back, int wide, int high, byte c, byte wall = 0)
        {
            if (wall == 0) wall = Stone(y); var q = g.At((int)Round(cx), 0, (int)Round(cz), turn); int z0 = -(int)Round(far) + back, y0 = y + lift(back) - V(4, 2, 1, 1), half = wide / 2, f = V(3, 2, 1, 1), cap = half + 1 + V(2, 1, 1, 0); for (int z = z0; z < 0; z++) { int e = z + (int)Round(far), roof = y + lift(e); if (roof > y0 + high + cap) break; for (int x = -half - V(2, 1, 1, 0); x < half + V(2, 1, 1, 0); x++) { int d = x < 0 ? -x : x + 1, tp = y0 + high + half + V(2, 1, 1, 0) - d + 1; if (d <= half) { bool shell = z < z0 + f || d > half - f; if (shell) q.Box(x, y0, z, x + 1, tp, z + 1, wall); else if (tp - f > roof) q.Box(x, roof - 1, z, x + 1, tp - f, z + 1, 0); } q.Box(x, tp - f + (Q > 1 ? 1 : 0), z - (Q < 2 && z == z0 ? 1 : 0), x + 1, tp + 1, z + 1, c); } }
            int ow = Max(1, V(5, 3, 1, 1)); q.Box(-ow, y0 + V(5, 3, 2, 1), z0, Q > 1 ? 1 : ow, y0 + high - V(2, 1, 0, 0) + (Q > 2 ? 1 : 0), z0 + f, 0); if (Q > 1) q.Box(-1, y0 + V(5, 3, 2, 1), z0 + 1, 1, y0 + high, z0 + 2, G);
        }
        void Lookout(double cx, double cz, int y, int n, bool square, byte c, double steep)
        {
            n = Max(V(20, 10, 6, 4), n / 2 * 2); square |= n < V(1, 1, 9, 9); int x0 = (int)Round(cx) - n / 2, z0 = (int)Round(cz) - n / 2, h = V(30, 15, 6, 3), p = V(4, 2, 1, 1), lo = V(8, 4, 2, 1); var r = Outline(square ? 1 : 4, x0 + n / 2.0, z0 + n / 2.0, n); r.Fill(g, y - V(3, 2, 1, 1), y, 0, 9999, W2); r.Fill(g, y, y + lo, 0, p, W); r.Fill(g, y + h - V(4, 2, 1, 1), y + h, 0, p, W);
            r.Each(0, p, (x, z, k, s) => { if (r.Corner(s) < (square ? p : V(3, 2, 1, 1)) + 0.01 || square && n > V(24, 12, 8, 9) && Abs(r.Corner(s) - n / 2.0) < p / 2.0 + 0.01) g.Box(x, y + lo, z, x + 1, y + h, z + 1, W); }); Dach(r, y + h, 4, c, steep * 0.75, p, true, V(4, 2, 1, 1));
        }
        Ring Outline(int kd, double cx, double cz, double n, int turn = 0)
        {
            int m = B(2.4); double r = n / 2; if (kd == 2) return new Ring(m, cx, cz, r); var px = new List<double>(); var pz = new List<double>(); void Add(double x, double z) { for (int i = 0; i < turn; i++) (x, z) = (-z, x); px.Add(cx + x); pz.Add(cz + z); }
            if (kd == 4) { double c = r * 0.41421; foreach (var (x, z) in new[] { (-c, -r), (c, -r), (r, -c), (r, c), (c, r), (-c, r), (-r, c), (-r, -c) }) Add(x, z); }
            else if (kd == 6) for (int i = 0; i < 6; i++) { double w = (i - 0.5) * PI / 3; Add(r / 0.866 * Sin(w), -r / 0.866 * Cos(w)); }
            else if (kd == 3 || kd == 5) { Add(-r, r); int seg = 12; for (int i = 0; i <= seg; i++) { double w = -1 + 2.0 * i / seg, q = Abs(w); if (kd == 3) Add(-r * Cos(PI * i / seg), -r * Sin(PI * i / seg)); else Add(r * w, -r + r * 1.3 * (0.25 * q * q + 0.75 * (1 - Sqrt(Max(0, 1 - q * q)))) - r * 0.3); } Add(r, r); }
            else { Add(-r, -r); Add(r, -r); Add(r, r); Add(-r, r); } return new Ring(m, px.ToArray(), pz.ToArray());
        }
        void Around(Ring r, double step, Action<double, int> act) { if (r.Disc) { int n = Max(4, (int)Round(r.Len / step / 4) * 4); for (int i = 0; i < n; i++) act(i * r.Len / n + (Q > 0 ? 0.5 : 0), i); return; } int c = 0; double e = skin == 4 && Q < 3 ? U * 0.9 : 0; foreach (var (a1, b1) in r.Runs) { bool big = b1 - a1 > 4 * U; double a0 = big ? a1 + e : a1, l = (big ? b1 - e : b1) - a0; int n = Max(1, (int)Round(l / step)); if (l < step * 0.45) continue; for (int i = 0; i < n; i++, c++) { double s = a0 + (i + 0.5) * l / n; act(Floor(s) + (Q > 0 ? 0.5 : 0), c); } } }
        void Loop(Ring r, double s0, int y, int kd, int th, bool frame = true)
        {
            if (kd < 2 || !r.Open && r.Core <= th) return; s0 = Floor(s0 + 0.01); double w = V(1.5, 0.6, 0.6, 0.6); int h = V(26, 13, 5, 3); if (kd < 6) s0 += 0.5; var o = new Win { r = w, h = h, head = 0, back = 0, glass = th, T = T, T2 = S, G = G, B = M, M = S, S = T, inside = (p, q) => 0 }; if (Q < 2 && frame) o.step = Q == 0 ? new[] { 0, 0, 0 } : new[] { 0 };
            if (kd == 3) { double far = V(7.5, 3.6, 1.6, 1.6); int yy = V(15, 8, 3, 1), t0 = V(3, 1, 1, 1); o.step = new int[0]; o.r = far; o.inside = (p, q) => Abs(p) < w + 0.01 || q >= yy && q < yy + t0 ? 0 : -1; if (Q == 0) o.inside = (p, q) => Abs(p) < w || q >= yy && q < yy + t0 ? 0 : Abs(p) < w + 2 || q >= yy - 2 && q < yy + t0 + 2 ? 16 + 4 : -1; for (int i = 0; i < 16; i++) o.doorPaint[i] = T; o.back = 1; }
            else if (kd == 4) { double far = V(4.6, 2.6, 1.6, 1.6); o.step = new int[0]; o.r = far; int cy = V(5, 3, 1, 1); if (Q > 1) o.inside = (p, q) => Abs(p) < 0.6 || q == 0 ? 0 : -1; else o.inside = (p, q) => Abs(p) < w || p * p + Sq(q + 0.5 - cy) < far * far ? 0 : Abs(p) < w + 1.5 ? 20 : -1; for (int i = 0; i < 16; i++) o.doorPaint[i] = T; o.back = 1; }
            else if (kd == 5) { double a0 = V(10.5, 5.6, 2.6, 1.6), b0 = V(4.5, 2.6, 0.6, 0.6); int hh = V(11, 6, 2, 1), m = V(3, 2, 0, 0); o.r = a0; o.h = hh; o.head = Q < 2 ? 1 : 0; o.back = V(4, 2, 1, 0); o.glass = Max(1, th - o.back); o.G = D == S ? M : D; o.inside = (p, q) => Q > 1 ? Abs(p) < a0 - 0.9 ? 0 : 1 : Abs(p) < b0 && q >= m && q < m + V(7, 4, 0, 0) ? 0 : 1; }
            else if (kd == 6 || kd == 7) { double wr = kd == 7 ? V(14, 7, 2.5, 1) : V(6, 3, 1, 0.6); if (kd == 6 && Q == 3 || kd == 7 && Q == 2) s0 += 0.5; o = new Win { r = wr, head = Q > 1 ? 0 : win < 6 ? 3 : 2, back = V(5, 3, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = S, G = G, B = M, M = T, S = T, cols = V(2, 2, 1, 1), lights = kd == 7 && Q < 3 ? 2 : 1, kind = kd == 7 && Q < 2 ? 1 : 0, mull = V(3, 2, 1, 1), rows = V(9, 5, 0, 0), sill = V(3, 2, 1, 0), so = V(3, 2, 1, 0), sw = V(3, 2, 1, 0), step = Q == 0 ? new[] { -1, -1, -1 } : Q == 1 ? new[] { -1 } : Q == 2 ? new[] { 0 } : new int[0], wedge = Q < 2 && kd == 6 ? 9 : 0 }; o.h = Max(1, (kd == 7 ? V(30, 15, 5, 2) : V(20, 10, 4, 2)) - (Q > 1 ? 0 : (int)wr)); if (kd == 7) o.cols = 1; if (kd == 7 && Q == 2) o.Whole(0); }
            else if (kd == 8) { o.r = V(2.5, 1.5, 0.6, 0.6); o.h = V(6, 3, 1, 1); o.glass = Min(th, V(10, 5, 2, 1)); }
            r.Put(g, s0, y, o, th);
        }
        void Blend(Ring r, int y, int high, double step, int th) { if (high < V(12, 6, 3, 2)) return; double wr = V(8, 4, 1.5, 1); Around(r, step, (s0, i) => { double s = Floor(s0) + (Q == 2 ? 0.5 : 0); var o = new Win { r = wr, head = win < 6 ? 3 : 2, back = V(3, 2, 1, 1), glass = 1, G = L, T = T, step = Q == 0 ? new[] { -1 } : new int[0], inside = (u, v) => 1 }; o.h = Max(1, high - Rise(o.head, wr, 0)); if (!Shut0(r, s, y, y + high)) r.Put(g, s, y, o, th); }); }
        bool Shut0(Ring r, double s, int y0, int y1, double far = 0.8) { foreach (double d in new[] { V(5, 3, 2, 2) + 0.5, B(far) + 0.5 }) { r.Point(s, d, out double x, out double z); for (int y = y0; y <= y1; y += Max(1, (y1 - y0) / 3)) if (g.Get((int)Floor(x), y, (int)Floor(z)) != 0) return true; } return false; }
        // ---- wood hung out round the top ----
        Ring Brett(Ring r, int y, int h, int o, bool floor = true)
        {
            var q = r.Grow(o); int th = V(4, 2, 1, 1), p = V(4, 2, 1, 1), lo = V(5, 3, 1, 1), tw = V(4, 2, 1, 1), e = V(1, 1, 0, 0); r.Each(-o, 0, (x, z, k, s) => { if (In(x, z) && r.On(s, tw, V(5, 3, 1, 1), out _, out _)) g.Box(x, y - lo - (-k <= o / 2 ? V(4, 2, 1, 0) : 0), z, x + 1, y, z + 1, W2); }); if (floor) Fill(q, y - V(2, 1, 1, 1), y, 0, 9999, W); else Fill(r, y - V(2, 1, 1, 1), y, -o, 0, W);
            Fill(q, y, y + h, 0, th, W); Fill(q, y - V(2, 1, 0, 0), y + V(3, 2, 0, 0), -e, th, W2); Fill(q, y + h - V(4, 2, 1, 1), y + h, -e, th, W2); if (Q < 3) q.Each(-e, th, (x, z, k, s) => { if (In(x, z) && (q.Corner(s) < p + 0.01 || Q < 2 && q.On(s, p, B(2.6), out _, out _))) g.Box(x, y, z, x + 1, y + h, z + 1, W2); });
            int wh2 = V(9, 5, 2, 1), y0 = y + V(16, 8, 4, 2), f = V(2, 1, 0, 0); double hw = V(3.6, 1.6, 0.6, 0.6); Around(q, B(2.4), (s0, i) => { double s = s0 + (Q == 0 ? 0.5 : 0); q.Each(-e - 1, th, (x, z, k, s1) => { double u = Abs(s1 - s); if (u > q.Len / 2) u = q.Len - u; if (!In(x, z) || u > hw + f) return; if (u <= hw) g.Box(x, y0, z, x + 1, y0 + wh2, z + 1, 0); else if (Q < 2 && k >= -e) g.Box(x, y0 - f, z, x + 1, y0 + wh2 + f, z + 1, W2); if (Q < 2 && k < 0 && u <= hw + f) { g.Box(x, y0 - f, z, x + 1, y0, z + 1, W2); g.Box(x, y0 + wh2, z, x + 1, y0 + wh2 + f, z + 1, W2); } }); });
            return q;
        }
        int HoardOut => V(12, 6, 2, 1); int HoardHigh => V(42, 21, 10, 5);
        // ---- courts and their walls ----
        sealed class Yard { public Ring r; public int low, gy, top, wt; public double[] px, pz; public bool wet; }
        readonly List<Yard> yards = new List<Yard>();
        readonly List<(double x, double z, double r, int gy)> feet = new List<(double, double, double, int)>();
        readonly List<(int phase, Action act)> todo = new List<(int, Action)>();
        bool wet; double size = 1, wideK = 1, highK = 1, wallK = 1; int base0;
        void Do(int phase, Action act)
        {
            var c = (low, gy, top, wt, mer, un, tun, loops, skin, face, hoards, gallery, roofed, g, upper); var m = (S, S2, S3, S4, T, D, R, R2, K, W, W2, L); var w = (way, hs, head, grate, cut0, win, tall);
            todo.Add((phase, () => { (low, gy, top, wt, mer, un, tun, loops, skin, face, hoards, gallery, roofed, g, upper) = c; (S, S2, S3, S4, T, D, R, R2, K, W, W2, L) = m; (way, hs, head, grate, cut0, win, tall) = w; act(); }));
        }
        void DoAll() { for (int p = 0; p < 9; p++) for (int i = 0; i < todo.Count; i++) if (todo[i].phase == p) { var q = todo[i].act; q(); } }
        int X(double v) => (v < 0 ? -1 : 1) * (int)Floor(Abs(v) * size + 0.5) * U;
        int Left0(double v, int n) { double b = Abs(v) * size - n / 2.0 / U; int k = (int)Floor(b + 0.5) * U; return v == 0 ? -n / 2 : v > 0 ? k : -k - n; }
        Yard Ward(string pts, double high, double thick, double ground = 0, double below = 2, bool wall = true)
        {
            var q = pts.Split(' '); int n = q.Length; var w = new Yard { px = new double[n], pz = new double[n] }; for (int i = 0; i < n; i++) { var c = q[i].Split(','); w.px[i] = X(int.Parse(c[0])); w.pz[i] = X(int.Parse(c[1])); }
            w.r = new Ring(B(2.4), w.px, w.pz); w.gy = base0 + B(ground); w.low = Max(0, w.gy - B(below)); w.top = w.gy + Max(3, (int)Round(high * wallK)) * U; w.wt = B(a["thick"] > 0 ? a["thick"] : thick); w.wet = wet; yards.Add(w); Use(w); if (wall) Do(1, () => Curtain(w)); return w;
        }
        void Use(Yard w) { low = w.low; gy = w.gy; top = w.top; wt = w.wt; }
        bool Near(double x, double z, double far) { foreach (var f in feet) if (Sq(x - f.x) + Sq(z - f.z) < Sq(f.r + far)) return true; return false; }
        void Curtain(Yard w)
        {
            var r = w.r; int o1 = V(16, 8, 2, 1), o2 = V(16, 8, 2, 1), lid = V(8, 4, 2, 1); if (skin == 8) { Palisade(w); return; } if (wt > o1 + o2 + V(6, 3, 1, 1)) { Body(r, low, top, 0, o1); Fill(r, low, top, wt - o2, wt, S); Fill(r, top - lid, top, o1, wt - o2, S); } else Body(r, low, top, 0, wt);
            Fill(r, top - V(2, 1, 1, 1), top, 0, wt, P); Foot(r, low, top); int lift0 = gallery ? V(10, 5, 2, 1) : un == 5 ? V(44, 22, 10, 5) : un == 4 ? V(26, 13, 5, 2) : un == 3 ? V(15, 8, 3, 2) : V(6, 4, 1, 1), yt = top - lift0; Ribs(r, low, yt);
            if (face == 7) Blend(r, yt - B(1.7), B(1.3), B(1.4), o1); if (loops > 1) Around(r, B(4.4), (s0, i) => { r.Point(s0, 0, out double x, out double z); if (Near(x, z, B(1.2))) return; int y = loops == 5 ? gy + B(1.5) : Max(gy + B(1.2), Min(gy + (int)((top - gy) * 0.5), yt - V(40, 20, 8, 4))); if (face > 1 && face < 4) { bool hit = false; for (int e = -V(5, 3, 1, 1); e <= V(5, 3, 1, 1); e += V(5, 3, 1, 1)) { r.Point(s0 + e, V(3, 2, 1, 1) - 0.5, out double ax, out double az); hit |= g.Get((int)Floor(ax), y + 2, (int)Floor(az)) != 0; } if (hit) return; } Loop(r, s0, y, loops, o1); });
            if (gallery) { int hd = HoardOut, h = HoardHigh; Brett(r, top, h, hd, false); Covered(r, top, top + h, -hd, wt); return; }
            int o = Under0(r, top, un); if (o > 0) Fill(r, top - V(4, 2, 1, 1), top, -o, un == 4 && Q < 2 ? -o + V(8, 4, 2, 1) : 0, Stone(top));
            if (roofed) { int hh = V(38, 19, 9, 5), tw = V(8, 4, 2, 1); Body(r, top, top + hh, -o, -o + tw); var ro = o > 0 ? r.Grow(o) : r; Around(ro, B(2), (s0, i) => Loop(ro, s0, top + V(12, 6, 3, 1), loops == 5 ? 2 : loops, tw)); if (Q < 3) Fill(r, top + V(2, 1, 0, 0), top + V(5, 3, 1, 1), -o - V(2, 1, 1, 1), -o, T); Covered(r, top, top + hh, -o, wt); return; }
            Parapet0(r, top, o, mer); if (wt > U) Rim(r, top, wt);
        }
        void Covered(Ring r, int y0, int y, int from, int to)
        {
            int ov = V(6, 3, 1, 1), th = V(5, 3, 2, 1), a0 = from - ov, b0 = to + ov, pw = V(4, 2, 1, 1); var lift = Rows(0.85, V(4, 2, 1, 1)); r.Each(to - pw, to, (x, z, k, s) => { if (In(x, z)) g.Box(x, r.On(s, pw, B(2.7), out _, out _) ? y0 : y - V(4, 2, 1, 1), z, x + 1, y, z + 1, W2); }); Rim(r, y0, to);
            r.Each(a0, b0, (x, z, k, s) => { if (!In(x, z)) return; int e = Min(k - a0, b0 - 1 - k), tp = lift(e), lo = e > 0 ? Min(tp - th, lift(e - 1) - 1) : tp - th; g.Box(x, y + lo, z, x + 1, y + tp, z + 1, R); });
        }
        void Rim(Ring r, int y, int to) { if (mer == 12) { Fill(r, y, y + V(12, 6, 3, 2), to - V(5, 3, 1, 1), to, T); return; } int pw = V(3, 2, 1, 1), h = V(16, 8, 4, 2); r.Each(to - pw, to, (x, z, k, s) => { if (!In(x, z)) return; if (r.On(s, pw, V(26, 13, 6, 3), out _, out _)) { g.Box(x, y, z, x + 1, y + h + V(1, 1, 0, 0), z + 1, W2); return; } g.Box(x, y + h - V(3, 2, 1, 1), z, x + 1, y + h, z + 1, W2); if (Q < 3) g.Box(x, y + V(6, 3, 1, 0), z, x + 1, y + V(8, 4, 2, 1), z + 1, W2); }); }
        void Palisade(Yard w)
        {
            var r = w.r; int d = V(12, 6, 3, 2), over0 = V(28, 14, 7, 4); double one = d; double f = Max(1, Round(r.Len / one)) * one / r.Len; r.Each(0, d, (x, z, k, s) => { if (!In(x, z)) return; double q = s * f / one; int i = (int)Floor(q); double u = Abs(q - i - 0.5) * 2, v = Abs(2 * (k + 0.5) / d - 1), m = Q > 1 ? Max(u, v) : Sqrt(u * u + v * v); if (Q < 2 && m > 1.16) return; double c = Hash01(i, 7, seed); int up = top + over0 + (int)Round((Hash01(i, seed, 3) - 0.5) * V(7, 4, 2, 1)); g.Box(x, low, z, x + 1, up + (int)((1 - Min(1, m)) * V(11, 6, 2, 1)), z + 1, c < 0.14 ? D : (i & 1) == 0 ? S : S2); });
            foreach (int y in new[] { gy + (int)((top - gy) * 0.3), top - V(10, 5, 2, 1) }) Fill(r, y, y + V(6, 3, 1, 1), d, d + V(4, 2, 1, 1), W2); int z1 = Max(wt, d + B(1.4)), pw = V(5, 3, 1, 1); Fill(r, top - V(4, 2, 1, 1), top, d, z1, W); r.Each(z1 - pw, z1, (x, z, k, s) => { if (In(x, z) && r.On(s, pw, B(2.6), out _, out _)) g.Box(x, gy, z, x + 1, top, z + 1, W2); }); Rim(r, top, z1); w.wt = z1;
        }
        static double Along(Yard w, double p) { int i = (int)Floor(p) % w.r.N; return w.r.From[i] + (p - Floor(p)) * w.r.Ln[i]; }
        void Stair(Yard w, double p, int dir)
        {
            Use(w); double s0 = Along(w, p); Do(2, () =>
            {
                var r = w.r; int rise = V(8, 4, 2, 1), t0 = w.wt, n = (top - gy) / rise; double Down(double s) { double d = (s - s0) * dir; if (d > r.Len / 2) d -= r.Len; else if (d < -r.Len / 2) d += r.Len; return d; }
                bool wood = skin == 8; r.Each(t0, t0 + U, (x, z, k, s) => { double d = Down(s); if (d < 0) return; int i = d < U ? 0 : (int)((d - U) / rise) + 1, y = top - i * rise; if (y <= gy) return; g.Box(x, wood ? y - V(5, 3, 1, 1) : gy, z, x + 1, y, z + 1, wood ? W : S); if (Q < 3 && !wood) g.Box(x, y - V(2, 1, 1, 0), z, x + 1, y, z + 1, T); if (wood && (k == t0 || k == t0 + U - 1)) g.Box(x, Max(gy, y - V(12, 6, 3, 2)), z, x + 1, y, z + 1, W2); });
                r.Each(t0 - V(4, 2, 1, 1), t0, (x, z, k, s) => { double d = Down(s); if (d >= 0 && d < U) g.Box(x, top, z, x + 1, top + B(1.3), z + 1, 0); });
            });
        }
        // ---- towers ----
        int Wide(double b, int even = 0) { int n = Max(3, (int)Round(b * wideK)); if (even > 0 && (n & 1) == 1) n++; return n * U; }
        int Wall0 => V(16, 8, 2, 1);
        void Towers(Yard w, string at, double wide, double high, int sp = 0, int tp = 0, double steep = 1, int hd = -1, double push = 0, bool own = false)
        {
            foreach (var s in at.Split(' ')) { int dot = s.IndexOf('.'); int i = int.Parse(dot < 0 ? s : s.Substring(0, dot)); double f = dot < 0 ? 0 : int.Parse(s.Substring(dot + 1)) / Pow(10, s.Length - dot - 1); int m = w.px.Length, j = (i + 1) % m, h = (i + m - 1) % m; double x = w.px[i] + f * (w.px[j] - w.px[i]), z = w.pz[i] + f * (w.pz[j] - w.pz[i]), nx = w.r.Dz[i], nz = -w.r.Dx[i]; if (f == 0) { nx += w.r.Dz[h]; nz -= w.r.Dx[h]; double l = Sqrt(nx * nx + nz * nz); nx /= l; nz /= l; }
                double o = B(push) - (f == 0 ? w.wt * 0.6 : w.wt * 0.5); Tower(w, (x + nx * o) / U / size, (z + nz * o) / U / size, wide, high, sp, tp, steep, hd, own, f == 0 ? 0 : Abs(nx) > Abs(nz) ? nx > 0 ? 3 : 1 : nz > 0 ? 2 : 0); }
        }
        void Tower(Yard w, double x, double z, double wide, double high, int sp = 0, int tp = 0, double steep = 1, int hd = -1, bool own = false, int turn = 0, Row row = null)
        {
            Use(w); if (sp == 0) sp = shape; if (tp == 0) tp = tops; if (!own) { if (a["shape"] > 0) sp = a["shape"]; if (a["tops"] > 0) tp = a["tops"]; } int n = Wide(wide), x0 = Left0(x, n), z0 = Left0(z, n); int y1 = gy + (int)Round(high * highK) * U; if (y1 < top + 3 * U && w.r != null && high * U > top - gy) y1 = top + 3 * U; else if (y1 < top) y1 = top; bool wd = hd < 0 ? hoards : hd > 0;
            if (a["hoard"] > 0 && !own) wd = a["hoard"] > 1; if (wd && tp == 1) tp = 9; feet.Add((x0 + n / 2.0, z0 + n / 2.0, n / 2.0, gy)); Do(3, () => Turm(w, x0, z0, n, y1, sp, tp, steep, wd, turn, row));
        }
        readonly List<(Yard on, Pen p, Ring r, int y1)> links = new List<(Yard, Pen, Ring, int)>();
        List<int> Levels(int y0, int y1, int also, double one = 4.2) { var l = new List<int> { y0 }; void Part(int a0, int b0) { int m = Max(1, (int)Round((b0 - a0) / (one * U))); for (int i = 1; i <= m; i++) l.Add(a0 + (int)Round((b0 - a0) * i / (double)m / U) * U); } if (also > y0 + 2 * U && also < y1 - 2 * U) { Part(y0, also); Part(also, y1); } else Part(y0, y1); return l; }
        void Turm(Yard on, int x0, int z0, int n, int y1, int kd, int tp, double steep, bool hd, int turn, Row row)
        {
            double cx = x0 + n / 2.0, cz = z0 + n / 2.0; bool turned = kd == 7; if (turned) kd = 1; var r = Outline(kd, cx, cz, n, turn); var ru = turned ? Outline(4, cx, cz, n - 2 * V(2, 1, 0, 0)) : r; int th = Wall0, ym = turned ? Max(top + U, gy + (int)Round((y1 - gy) * 0.55 / U) * U) : y1; r.Fill(g, gy, y1 + B(6), 0, 9999, 0); Body(r, low, ym, 0, th); if (turned) { Body(ru, ym, y1, 0, th); if (Q < 3) Fill(ru, ym, ym + V(3, 2, 1, 1), -V(3, 2, 1, 1), 0, T); r.Each(0, 9999, (x, z, k, s) => { int d = -ru.Deep(x, z); if (d > 0 && d < 99) g.Box(x, ym, z, x + 1, ym + Max(1, B(1.6) - d * V(16, 16, 16, 16) / 10), z + 1, R); }); } Foot(r, low, ym); if (gy > low) Fill(r, gy - V(4, 2, 1, 1), gy, th, 9999, P); if (y1 - top >= 2 * U && Q < 3 && skin != 8) Fill(r, top - V(3, 2, 1, 0), top, -V(2, 1, 1, 0), 1, T);
            if (face == 5 && kd == 1) for (int s = 0; s < 4; s++) Panel(Face(g, x0, z0, x0 + n, z0 + n, s), n, y1); if (face == 3 && kd == 1 && n >= 5 * U && Q < 3) for (int s = 0; s < 4; s++) Stepped(Face(g, x0, z0, x0 + n, z0 + n, s), n, (int)((y1 - gy) * 0.55));
            var ys = Levels(gy, y1, turned ? ym : top); Tops(ru, y1, tp, R, steep, hd, true, turn); if (face == 7) for (int i = 0; i < ys.Count - 1; i++) Blend(ys[i] >= ym ? ru : r, ys[i + 1] - B(1.6), B(1.2), B(1.3), th); int k7 = kd; for (int i = 0; i < ys.Count - 1; i++)
            {
                if (ys[i + 1] - ys[i] < 2 * U) continue; bool high = ys[i] >= top; int y = ys[i] + V(17, 8, 4, 2) + (i == 0 ? V(8, 4, 2, 1) : 0), hh = V(26, 13, 5, 3), kl = high && upper > 0 ? upper : loops; if (kl < 2 && row == null) continue; if (face == 5 && kd == 1 && i == ys.Count - 2) continue;
                if (row != null && kd == 1) { for (int s = 0; s < 4; s++) { var w0 = Face(g, x0, z0, x0 + n, z0 + n, s); int k = Max(1, (int)Round(n / (3.4 * U))); for (int b = 0; b < k; b++) { int c2 = Mid(n, k, b); double sp = r.From[s] + c2 / 2.0; if (s % 2 == 1) sp = r.From[s == 1 ? 3 : 1] + c2 / 2.0; if (Shut0(r, sp, ys[i] + B(0.8), ys[i] + B(2.6))) continue; Window(w0, c2, ys[i] + Max(1, B(row.sill)), n / k, row, th, (b & 1) == 1); } } continue; }
                var rr = ys[i] >= ym ? ru : r; kd = turned && ys[i] >= ym ? 4 : k7; int m = kd == 1 ? 4 : kd == 4 ? 8 : kd == 6 ? 6 : n >= B(8) ? 8 : 4; double off = kd == 2 && (i & 1) == 1 ? PI / m : 0; for (int j = 0; j < m; j++) { double an = j * 2 * PI / m + off; if (kd == 4 && ((i + j) & 1) == 1) continue; double s0 = rr.At(an > PI ? an - 2 * PI : an); bool two = kd == 1 && n >= 6 * U && ((i & 1) == 1 || high); foreach (double e in two ? new[] { -n * 0.24, n * 0.24 } : new[] { 0.0 }) if (!Shut0(rr, s0 + e, y, y + hh)) Loop(rr, s0 + e, y, kl, th); }
            }
            kd = k7; if (on != null) { links.Add((on, g, r, y1)); Doorway(r, on, kd, n); } if (inside && Q < 2) { Rooms0(r, ys, th, kd, tp); if (r.Core - th > B(1.8)) Do(6, () => { int e = (int)((r.Core - th) * (r.N == 4 ? 1 : 0.74)); for (int i = 0; i < ys.Count - 1; i++) Along0((int)Round(r.Cx) - e, (int)Round(r.Cz) - e, (int)Round(r.Cx) + e, (int)Round(r.Cz) + e, ys[i], ys[i + 1], i == 0 ? "FCF" : "RTDC", i + (int)Abs(r.Cx * 3 + r.Cz * 5) / U); }); }
        }
        int upper;
        void Panel(Pen w, int n, int y1)
        {
            int e = Max(V(16, 8, 3, 2), n / 6), d = V(3, 2, 1, 1), y0 = gy + B(0.8), yt = y1 - V(14, 7, 3, 2), m = n - 2 * e; if (m < B(1.6) || Q > 2) return; double r = m / 2.0; for (int x = 0; x < m; x++) { double u = Abs(x + 0.5 - r) / r; int lid = u > 0.62 ? (int)(r * 0.62) : u > 0.42 ? (int)(r * 0.32) : (int)(r * 0.16 * (1 - Sqrt(Max(0, 1 - Sq(u / 0.42))))); if (w.Get(e + x, y0 + B(1), -1) != 0) continue; w.Box(e + x, y0, 0, e + x + 1, yt - lid, d, 0); if (Q < 2) w.Box(e + x, y0 - 1, 0, e + x + 1, y0, d, S); }
            int sw = V(5, 3, 1, 1), sh2 = V(24, 12, 5, 3), ys0 = yt - (int)(r * 0.32) - sh2 - V(3, 1, 0, 0); foreach (int s in new[] { -1, 1 }) { int c = n / 2 + s * (int)(m * 0.2); w.Box(c - sw / 2 - (s < 0 ? sw & 1 : 0), ys0, 0, c - sw / 2 - (s < 0 ? sw & 1 : 0) + sw, ys0 + sh2, Wall0, 0); }
        }
        void Stepped(Pen w, int n, int high) { int wd = V(22, 11, 5, 3), st = V(26, 13, 6, 3), c = Max(2, high / st), o = V(22, 11, 5, 3), x = (n - wd) / 2; if (w.Get(n / 2, gy + B(1), -V(4, 2, 1, 1)) != 0) return; for (int i = 0; i < c; i++) { int f = Max(1, o * (c - i) / c), y = gy + i * st; w.Box(x, i == 0 ? low : y, -f, x + wd, y + st, 0, S); w.Box(x, y + st - V(3, 2, 1, 1), -f, x + wd, y + st, 0, T); } }
        void Doorway(Ring r, Yard on, int kd, int n)
        {
            if (Q > 2 || on.r.N == 0) return; double best = 1e9; int side = -1; for (int s = 0; s < 4; s++) { double sn = s == 0 ? 0 : s == 1 ? 1 : s == 2 ? 0 : -1, cs = s == 0 ? -1 : s == 2 ? 1 : 0; double x = r.Cx + sn * (n / 2.0 + U), z = r.Cz + cs * (n / 2.0 + U); Main(g, (int)Floor(x), (int)Floor(z), out int mx, out int mz); double d = on.r.Out(mx + 0.5, mz + 0.5); if (d < -on.wt && d < best && !Shut0(r, r.At(s == 3 ? -PI / 2 : s * PI / 2), gy + V(4, 2, 1, 1), gy + B(1.8), 1.2)) { best = d; side = s; } }
            if (side < 0) return; double s0 = r.At(side == 3 ? -PI / 2 : side * PI / 2); int w = U + (Q > 1 ? 0 : 0); if ((n / U & 1) == 0) s0 += U / 2; var o = new Win { r = w / 2.0, h = 2 * U - (Q < 2 ? V(4, 2, 0, 0) : 1), head = Q < 2 ? 1 : 0, back = V(6, 3, 1, 1), glass = V(3, 2, 1, 1), T = T, T2 = S, M = T, G = W, step = Q == 0 ? new[] { 0, 0, 0 } : Q == 1 ? new[] { 0 } : new int[0], inside = (p, q) => Q < 2 ? 0 : 1 }; o.G = W2; r.Put(g, s0, gy, o, Wall0);
        }
        void Link(Yard on, Pen p, Ring r, int y1)
        {
            if (Q > 2 || on.wt <= U) return; int l0 = on.wt - U, post = V(3, 2, 1, 1); bool plat = y1 <= on.top; r.Each(plat ? -V(12, 6, 3, 2) : -post, plat ? V(12, 6, 3, 2) : Wall0 + 1, (x, z, k, s) => { p.Where(x, z, out int wx, out int wz); if (flip) wx = -wx - 1; int d = on.r.Deep(wx, wz); if (d < l0 || d >= on.wt || k < 0 && !plat && d >= on.wt - V(3, 2, 1, 1)) return; p.Box(x, on.top, z, x + 1, on.top + (plat ? B(3) : 2 * U), z + 1, 0); });
        }
        void Rooms0(Ring r, List<int> ys, int th, int kd, int tp)
        {
            int ft = V(4, 2, 1, 1); for (int i = 1; i < ys.Count - 1; i++) { r.Fill(g, ys[i] - ft, ys[i], th, 9999, W); r.Each(th, 9999, (x, z, k, s) => { if (((x % U) + U) % U < V(5, 3, 1, 1)) g.Box(x, ys[i] - ft - V(6, 3, 1, 1), z, x + 1, ys[i] - ft, z + 1, W2); }); }
            bool wide = r.Core >= 2.4 * U; int last = tp == 1 || tp == 6 || tp == 7 || tp == 11 || tp == 12 ? ys.Count : ys.Count - 1; for (int i = 1; i < last; i++) { int ft2 = i == ys.Count - 1 ? V(6, 3, 2, 1) : ft; if (wide) Winding(r, ys[i - 1], ys[i], (i & 1) == 1 ? 0 : PI, ft2); else Ladder((int)r.Cx - V(6, 3, 1, 1), (int)r.Cz + r.Core - th, ys[i - 1], ys[i], ft2); }
        }
        void Winding(Ring r, int ya, int yb, double end, int floorT)
        {
            var st = r.Grow(-1.5 * U); int rise = V(8, 4, 2, 1), run = V(8, 4, 2, 1), n = (yb - ya) / rise; double len = n * run, e0 = st.At(end) + U * 0.5; if (len > st.Len - U) return; st.Each(-U / 2, U / 2, (x, z, k, s) => { double d = e0 - s; d -= Floor(d / st.Len) * st.Len; if (d >= len) return; int i = n - 1 - (int)(d / run), tread = ya + (i + 1) * rise; if (yb - tread < B(2.6)) g.Box(x, yb - floorT - V(6, 3, 1, 1), z, x + 1, yb, z + 1, 0); g.Box(x, Max(ya, tread - V(9, 5, 3, 2)), z, x + 1, tread, z + 1, W2); });
        }
        void Ladder(int x, int z, int ya, int yb, int floorT) { int w = V(12, 6, 3, 2); g.Box(x, yb - floorT - V(6, 3, 1, 1), z - V(16, 8, 4, 2), x + w, yb, z, 0); for (int s = 0; s < 2; s++) g.Box(s == 0 ? x : x + w - V(2, 1, 1, 1), ya, z - V(3, 2, 1, 1), s == 0 ? x + V(2, 1, 1, 1) : x + w, yb + V(10, 5, 2, 1), z - V(1, 1, 0, 0), W2); for (int y = ya + V(4, 2, 1, 1); y < yb + V(8, 4, 2, 1); y += V(5, 3, 2, 2)) g.Box(x, y, z - V(3, 2, 1, 1), x + w, y + 1, z - V(1, 1, 0, 0), W2); g.Box(x, yb - 1, z - V(1, 1, 1, 1), x + w, yb, z, W2); }
        void Tops(Ring r, int y, int tp, byte cover, double steep, bool hd, bool flag, int turn = 0)
        {
            int th = V(8, 4, 2, 1); double cx = r.TopX, cz = r.TopZ; if (hd && a["hoard"] > 1 && a["tops"] == 0 && (tp == 1 || tp == 6 || tp == 11)) tp = 2; if (hd && (tp == 2 || tp == 3 || tp == 5 || tp == 8 || tp == 9)) { Fill(r, y - V(6, 3, 1, 1), y, 0, 9999, W); Dach(Brett(r, y, HoardHigh, HoardOut), y + HoardHigh, tp, cover, steep, V(4, 2, 1, 1)); return; }
            switch (tp)
            {
                case 1: Crest(r, y, tun, mer, P); if (flag) Flag(cx, cz, y, B(3.6)); break;
                case 4: Crest(r, y, tun, mer, P); Zelt(r, y, cover, steep, V(8, 4, 2, 1) + V(14, 7, 3, 1), V(44, 22, 10, 5)); break;
                case 6: { Crest(r, y, tun, mer, P); double rr = Max(V(16, 8, 4, 2), Round(Min(r.Core * 0.46, B(1.7)))); double q = r.Core - rr - V(14, 7, 3, 2); if (q < 0) q = 0; double an = Atan2(-cx, cz) + PI; double px = Round(cx + Sin(an) * q * 0.8), pz = Round(cz - Cos(an) * q * 0.8); Turret(px, pz, rr, 0, y, y + V(62, 31, 14, 7), false, 3, Q < 3 ? new Row { head = Q < 2 ? 2 : 0, wide = 0.35, high = 1.1, open = true, sill = 0 } : null, new int[0], Stone(y), cover); if (flag) Flag(px, pz, y + V(62, 31, 14, 7), B(2.6)); break; }
                case 7:
                    {
                        int o = V(14, 7, 3, 2), h = V(30, 15, 7, 3), wide = V(8, 4, 2, 1), gap = V(14, 7, 3, 2); r.Each(-o, 0, (x, z, k, s) => { int d = -k; bool on = r.On(s, wide, gap, out double p, out _); double v = Abs(2 * p - 1); int lo = on ? h - (int)(Sq(d / (double)o) * h * 0.55) : V(6, 3, 1, 1) + (int)(V(9, 5, 2, 0) * (1 - Sqrt(Max(0, 1 - v * v)))); g.Box(x, y - lo, z, x + 1, y, z + 1, on ? T : Stone(y)); }); var q = r.Grow(o); Body(q, y, y + V(20, 10, 5, 2), 0, th); Fill(q, y - V(6, 3, 1, 1), y, o, 9999, P); Around(q, B(2), (s0, i) => { if ((i & 1) == 0) Loop(q, s0, y + V(6, 3, 1, 1), 5, th); }); Fill(q, y + V(17, 8, 4, 2), y + V(20, 10, 5, 2), -V(3, 2, 1, 0), 0, T); Parapet0(q, y + V(20, 10, 5, 2) - V(4, 2, 0, 0), 0, mer);
                        if (r.Core - V(14, 7, 3, 2) < th) { if (flag) Flag(cx, cz, y, B(3.6)); break; } var d2 = r.Grow(-V(14, 7, 3, 2)); int h2 = V(56, 28, 14, 7); Body(d2, y, y + h2, 0, th); Around(d2, B(2.4), (s0, i) => Loop(d2, s0, y + V(24, 12, 6, 3), 2, th)); Crest(d2, y + h2, 2, mer, P); if (flag) Flag(cx, cz, y + h2, B(3)); break;
                    }
                case 10:
                    {
                        int o = Under0(r, y, 4), gh = V(36, 18, 8, 4), ins = Min(V(14, 7, 3, 2), r.Core / 4), ov = V(5, 3, 1, 1); Fill(r, y - V(6, 3, 1, 1), y, -(Q < 2 ? 0 : o), 9999, W); var q = r.Grow(o); Body(q, y, y + gh, 0, th); Around(q, B(1.7), (s0, i) => Loop(q, s0, y + V(12, 6, 3, 1), (i & 1) == 0 ? 8 : 2, th, false)); var e = q.Grow(ov); int far = ov + o + ins, thick = V(5, 3, 2, 1); var lift = Rows(1, V(4, 2, 1, 1)); e.Each(0, far + 2, (x, z, k, s) => { int tp0 = lift(Min(k, far)), lo = k > 0 ? Min(tp0 - thick, lift(k - 1) - 1) : tp0 - thick; if (k >= ov && k < ov + th) lo = 0; g.Box(x, y + gh + Max(0, lo), z, x + 1, y + gh + tp0, z + 1, cover); });
                        var d = r.Grow(-ins); int yd = y + gh + lift(far), dh = V(28, 14, 6, 3); Body(d, y, yd + dh, 0, th); Around(d, B(1.8), (s0, i) => Loop(d, s0, yd + V(8, 4, 2, 1), Q < 2 ? 6 : 8, th, false)); if (Q < 3) Fill(d, yd + dh - V(3, 2, 1, 0), yd + dh, -V(3, 2, 1, 0), 1, T); Dach(d, yd + dh, 2, cover, steep * 1.2, th); break;
                    }
                case 11:
                    {
                        Crest(r, y, tun, mer, P); double q = Max(V(18, 9, 4, 3), Round(r.Core * 0.56)); int h = B(4.6); var d = new Ring(B(2.4), cx, cz, q); Body(d, y, y + h, 0, th); if (Q < 3) Fill(d, y + h / 2, y + h / 2 + V(3, 2, 1, 0), -V(2, 1, 1, 0), 1, T); Around(d, B(2), (s0, i) => { if ((i & 1) == 0) Loop(d, s0, y + h / 2 + V(8, 4, 2, 1), 6, th); }); if (steep > 1) Dach(d, y + h, 3, cover, 1, th); else { Crest(d, y + h, 3, mer, P); if (flag) Flag(cx, cz, y + h, B(3)); } break;
                    }
                case 12:
                    {
                        Crest(r, y, 3, mer, P); double q = Max(V(12, 6, 3, 2), r.Core * 0.2); int lo = y - V(56, 28, 12, 6), hi = y + V(26, 13, 6, 3); int c = r.Disc ? 8 : r.N == 4 ? 3 : 1; void One(double s) { r.Point(s, 0, out double x, out double z); x = Round(x); z = Round(z); g.Box((int)(x - q), y - V(4, 2, 1, 1), (int)(z - q), (int)(x + q), hi, (int)(z + q), 0); Turret(x, z, q, 0, lo, hi, true, 3, Q < 3 ? new Row { head = 0, wide = 0.2, high = 1.2, sill = 0, open = true } : null, new[] { y - V(6, 3, 1, 1) }, Stone(y), cover); }
                        if (r.Disc) for (int i = 0; i < 8; i++) One((i + 0.5) * r.Len / 8); else for (int i = 0; i < r.N; i++) for (int j = 0; j < c; j++) One(r.From[i] + r.Ln[i] * j / c); if (flag) Flag(cx, cz, y, B(4)); break;
                    }
                case 13: { int n = (int)Round(r.Core * 2.0); int x0 = (int)Round(cx - n / 2.0), z0 = (int)Round(cz - n / 2.0); int was = look; byte rr = R; R = cover; th0 = th; over = V(6, 3, 1, 1); look = 3; Topped(x0, z0, n, y, 4, (turn & 1) == 0); look = was; R = rr; break; }
                case 17: { Crest(r, y, tun, mer, P); Kiosk(cx, cz, y, Max(V(16, 8, 3, 2), Round(Min(r.Core * 0.6, B(2.4)))), steep, cover); break; }
                case 14: case 18: { if (Q < 3) Fill(r, y - V(4, 2, 1, 1), y, -V(3, 2, 1, 1), 1, T); Fill(r, y - V(4, 2, 1, 1), y, 0, 9999, P); int h = V(12, 6, 3, 1); double q = r.Core - V(2, 1, 0, 0); Drum(g, cx, cz, y, y + h, q, 0, r.N == 4 ? 8 : r.Disc ? 0 : 8, Stone(y)); byte was = K; K = cover; Domed(cx, cz, y + h, q, r.Disc ? 0 : 8, steep, tp == 18 ? 1 : 2); K = was; break; }
                case 15: { if (Q < 3) Fill(r, y - V(6, 3, 1, 1), y, -V(4, 2, 1, 1), 1, T); double q = r.Core + V(4, 2, 1, 0); byte was = K; K = cover; Drum(g, cx, cz, y, y + V(3, 2, 1, 1), q, 0, r.N == 4 ? 4 : r.Disc ? 0 : 8, cover); int h = (int)(q * 5.2 * steep), run = V(4, 2, 1, 1); Cap(g, cx, cz, y, h, r.N == 4 ? 4 : r.Disc ? 0 : 8, yy => Max(1, q * (1 - yy / run * run / (double)h)), V(5, 3, 2, 1), cover); Tip(cx, cz, y + h, 1, 1.2); K = was; break; }
                case 16:
                    {
                        int o = Under0(r, y, 4); Fill(r, y - V(6, 3, 2, 1), y, -(Q < 2 ? 0 : o), 9999, P); Parapet0(r, y, o, 11); int c = r.Core > B(3) ? 8 : 4, h = (int)(r.Core * 2.1 * steep); for (int i = 0; i < c; i++) { double an = i * 2 * PI / c + (r.N == 4 ? PI / 4 : 0), far = r.Core * (r.N == 4 && c == 4 ? 1.32 : 1.02); bool big = (i & 1) == 0 || c == 4; int hh = big ? h : h * 6 / 10; for (int yy = -h / 3; yy < hh; yy++) { double k = yy < 0 ? 0 : yy / (double)hh, w = Max(0.5, V(7, 3.5, 1.7, 1) * (yy < 0 ? 1 + yy / (double)h * 2 : 1 - k)), q = far + V(6, 3, 1.5, 1) * Sin(Min(1, k * 1.35 + 0.1) * PI) * 1.4 - k * k * r.Core * 0.35; double x = cx + Sin(an) * q, z = cz - Cos(an) * q; g.Box((int)Round(x - w), y + yy, (int)Round(z - w), Max((int)Round(x - w) + 1, (int)Round(x + w)), y + yy + 1, Max((int)Round(z - w) + 1, (int)Round(z + w)), k > 0.8 ? T : S); } }
                        if (flag) Flag(cx, cz, y, B(3)); break;
                    }
                default:
                    {
                        // a storey for the watch under a roof
                        int hh = V(38, 19, 9, 5), o = Under0(r, y, tun); Fill(r, y - V(6, 3, 1, 1), y, 0, 9999, W); var q = o > 0 ? r.Grow(o) : r; Body(q, y, y + hh, 0, th); int wk = upper > 0 ? upper : loops < 2 || loops == 8 ? 6 : loops; Around(q, B(tp == 8 ? 2.6 : 2.1), (s0, i) => Loop(q, s0, y + V(12, 6, 3, 2), wk, th)); if (Q < 3) Fill(q, y + hh - V(3, 2, 1, 0), y + hh, -V(2, 1, 0, 0), 1, T);
                        int yt = Dach(q, y + hh, tp, cover, steep, th); if (dormers && tp < 4 && r.Core > B(2) && Q < 3) { var e = q.Grow(V(7, 4, 1, 1)); var lift = Lift(tp, e.Core, steep); for (int s = 0; s < 4; s++) if (e.Disc || e.N == 4 || e.N == 8) Gaube(e.Cx, e.Cz, e.Disc ? e.R : e.Core, y + hh, lift, s, (int)(e.Core * 0.3), V(14, 7, 4, 0), V(14, 7, 3, 0), cover); } break;
                    }
            }
        }
        bool dormers;
        void Zelt(Ring r, int y, byte c, double steep, int inset, int drum)
        {
            inset = Min(inset, r.Core / 3); var d = r.Grow(-inset); int th = V(8, 4, 2, 1); Body(d, y, y + drum, 0, th); if (drum > V(20, 10, 5, 2)) Around(d, V(34, 17, 9, 6), (s0, i) => Loop(d, s0, y + V(12, 6, 3, 1), 6, th, false)); var e = d.Grow(V(6, 3, 1, 1)); var lift = Lift(4, e.Core, steep); int y1 = y + drum, thick = V(6, 3, 2, 1), neck = Max(V(11, 6, 3, 2), (int)(e.Core * 0.3)), last = e.Core - neck, most = lift(last), ov = V(6, 3, 1, 1); if (Q < 3) e.Fill(g, y1 - V(3, 2, 1, 0), y1, V(2, 1, 0, 0), ov, T);
            e.Each(0, 9999, (x, z, k, s) => { int q = Min(k, last), tp = lift(q), lo = q > 0 ? Min(tp - thick, lift(q - 1) - 1) : Max(0, tp - thick); if (k >= ov && k < ov + th) lo = 0; g.Box(x, y1 + Max(0, lo), z, x + 1, y1 + tp, z + 1, c); }); Lookout(e.TopX, e.TopZ, y1 + most, neck * 2, e.N == 4, c, steep);
        }
        // ---- flags ----
        bool banners;
        void Flag(double cx0, double cz0, int y, int h)
        {
            if (!banners) return; int cx = (int)Round(cx0), cz = (int)Round(cz0); var w = g; Do(7, () =>
            {
                int p = V(2, 1, 1, 1), l = V(26, 13, 6, 3), hh = V(16, 8, 4, 2), x = cx, z = cz; bool ok = false; for (int r = 0; r <= B(2) && !ok; r++) for (int i = -r; i <= r && !ok; i++) for (int j = -r; j <= r && !ok; j++) if (Max(Abs(i), Abs(j)) == r && w.Get(cx + i, y - 1, cz + j) != 0 && w.Get(cx + i + p - 1, y - 1, cz + j + p - 1) != 0 && w.Get(cx + i, y, cz + j) == 0 && w.Get(cx + i + p - 1, y + U, cz + j + p - 1) == 0) { x = cx + i; z = cz + j; ok = true; }
                if (!ok) return; w.Box(x, y, z, x + p, y + h, z + p, W2); if (Q == 0) w.Box(x - 1, y + h, z - 1, x + p + 1, y + h + 2, z + p + 1, B0); for (int i = 0; i < l; i++) { int d = Q < 2 ? (int)Round(Sin(i * V(0.3, 0.6, 0, 0)) * V(1.6, 0.8, 0, 0) * Min(1, i / 6.0)) : 0, drop = i / V(9, 5, 4, 9), y1 = y + h - V(1, 1, 0, 0) - drop, e = Q < 2 && i > l - V(8, 4, 0, 0) ? 1 : 0; for (int k = 0; k < hh; k++) { if (e == 1 && Abs(k - hh / 2.0 + 0.5) < i - (l - V(8, 4, 0, 0))) continue; w.Box(x + p + i, y1 - hh + k, z + d, x + p + i + 1, y1 - hh + k + 1, z + d + (Q < 2 ? 2 : 1), k >= hh / 3 && k < hh - hh / 3 ? C2 : C); } }
            });
        }
        // ---- gates ----
        Ring Box0(int x0, int z0, int x1, int z1) => new Ring(B(2.4), new double[] { x0, x1, x1, x0 }, new double[] { z0, z0, z1, z1 });
        Pen Side(Yard w, double p, int wide) { int i = (int)Floor(p), j = (i + 1) % w.px.Length; double f = p - i, dx = w.r.Dx[i], dz = w.r.Dz[i], x = w.px[i] + f * (w.px[j] - w.px[i]), z = w.pz[i] + f * (w.pz[j] - w.pz[i]); int turn = Abs(dx) > Abs(dz) ? dx > 0 ? 0 : 2 : dz > 0 ? 3 : 1; double Snap(double c, int s) { double v = c - s * wide / 2.0; return Abs(c) < 0.5 ? v : Round(v / U) * U; } return home.At((int)(turn == 0 ? Snap(x, 1) : turn == 2 ? Snap(x, -1) : Round(x / U) * U), 0, (int)(turn == 3 ? Snap(z, 1) : turn == 1 ? Snap(z, -1) : Round(z / U) * U), turn); }
        void Main(Pen p, int x, int z, out int mx, out int mz) { p.Where(x, z, out mx, out mz); if (flip) mx = -mx - 1; }
        void Gate(Yard w, double p, int kd, double tw = 5, double tall = 0, int sp = 0, int tp = 0, double steep = 1, int hd = -1, bool outer = true, double barb = 0, double span = 0)
        {
            Use(w); if (outer && a["gate"] > 0) kd = a["gate"]; if (sp == 0) sp = shape; if (tp == 0) tp = tops; if (a["shape"] > 0) sp = a["shape"]; if (a["tops"] > 0) tp = a["tops"]; bool wd = a["hoard"] > 0 ? a["hoard"] > 1 : hd < 0 ? hoards : hd > 0; if (wd && tp == 1) tp = 9; int n = Wide(tw), y1 = Max(tall > 0 ? gy + (int)Round(tall * highK) * U : 0, top + (kd == 1 ? U : 3 * U)); var q = Side(w, p, way); axes.Add((q, gy)); int lid = gy + hs + Top(head, way) + V(12, 6, 3, 2); if (kd == 3) y1 = Max(y1, (lid + U) / U * U + 3 * U);
            Main(q, way / 2, wt / 2, out int cx, out int cz); feet.Add((cx, cz, kd == 2 || kd == 4 ? n + way / 2 : kd == 3 ? Max(n / 2, way / 2 + U) : way / 2 + U, gy)); int zf = kd == 1 ? -V(8, 4, 2, 1) : kd == 3 ? -Max(U, (int)Round(n * 0.3 / U) * U) : -U; Do(4, () => { g = q; if (kd == 1) Bogen(w); else if (kd == 3) Tore(w, n, y1, tp, steep, wd, zf); else Twin(w, n, y1, sp, tp, steep, wd, kd == 4); if (barb > 0) Outwork(zf, B(barb)); }); if (barb > 0) for (int i = 1; i <= (int)barb; i += 2) { Main(q, way / 2, zf - B(i), out int bx, out int bz); feet.Add((bx, bz, way / 2 + 2 * U, gy)); } if (outer) ways.Add((q, zf - B(barb), gy, B(span)));
        }
        readonly List<(Pen q, int gy)> axes = new List<(Pen, int)>();
        readonly List<(Pen q, int z, int gy, int span)> ways = new List<(Pen, int, int, int)>();
        void Bogen(Yard w)
        {
            int x0 = -U, x1 = way + U, z0 = -V(8, 4, 2, 1), lid = gy + hs + Top(head, way) + V(12, 6, 3, 2), y1 = (Max(Max(top, lid), arms > 0 ? lid + V(18, 9, 5, 4) : 0) + U + V(4, 2, 1, 1)) / U * U; var r = Box0(x0, z0, x1, wt); r.Fill(g, gy, y1 + B(2), 0, 9999, 0); Body(r, low, y1, 0, U); g.Box(x0, y1 - V(6, 3, 2, 1), z0, x1, y1, wt, P); int o = Under0(r, y1, un > 2 ? 3 : un); Parapet0(r, y1, o, mer); if (y1 > top + U) links.Add((w, g, r, y1)); Way(z0, wt, gy); if (arms > 0 && y1 - lid > V(20, 10, 5, 3)) Arms(g.At(0, 0, z0), way, lid + V(1, 1, 0, 0), Min(V(26, 13, 6, 3), y1 - lid - V(6, 3, 1, 1)), arms - 1);
        }
        void Tore(Yard w, int n, int y1, int tp, double steep, bool hd, int z0)
        {
            if (((n - way) / U & 1) == 1) n += U; n = Max(n, way + 2 * U); int x0 = (way - n) / 2, lid = gy + hs + Top(head, way) + V(12, 6, 3, 2); int was = loops; Turm(w, x0, z0, n, y1, 1, tp, steep, hd, 0, null); Way(z0, z0 + n, gy); if (arms > 0 && Q < 3) Arms(g.At(0, 0, z0), way, lid + V(2, 1, 0, 0), Min(V(30, 15, 7, 0), Max(top, lid) + B(1.6) - lid), arms - 1);
        }
        void Twin(Yard w, int n, int y1, int kd, int tp, double steep, bool hd, bool deep)
        {
            int z0 = -U, z1 = deep ? Max(wt, B(6)) : Max(wt, 2 * U), lid = gy + hs + Top(head, way) + V(12, 6, 3, 2), ym = Max(deep ? top + 2 * U : top, (lid + (arms > 0 ? V(26, 13, 6, 5) : V(8, 4, 2, 1)) + U - 1) / U * U); g.Box(-U, gy, z0, way + U, ym + B(3), z1, 0); var r = Box0(-U, z0, way + U, z1); Body(r, low, ym, 0, U); if (deep) for (int s = 0; s < 2; s++) { var h = Box0(s == 0 ? -U - n : way + U, U, s == 0 ? -U : way + U + n, z1); h.Fill(g, gy, y1, 0, 9999, 0); Body(h, low, ym, 0, Wall0); h.Fill(g, ym - V(6, 3, 2, 1), ym, 0, 9999, P); }
            g.Box(-U, ym - V(6, 3, 2, 1), z0, way + U, ym, z1, P); if (deep) { var all = Box0(-U - n, 0, way + U + n, z1); Parapet0(all, ym, 0, mer); } var f = new Ring(B(2), new double[] { -U, way + U }, new double[] { z0, z0 }, z1 - z0); int o = Under0(f, ym, tun); Parapet0(f, ym, o, mer); if (!deep) Rim(f, ym, z1 - z0); if (ym > top + 2 * U) links.Add((w, g, r, ym));
            int zf = -(int)Round(n * (kd == 1 ? 0.35 : 0.46) / U) * U; if (zf > -U) zf = -U; foreach (int s in new[] { 0, 1 }) Turm(w, s == 0 ? kd == 1 ? -U - n : -n : kd == 1 ? way + U : way, zf, n, y1, kd, tp, steep, hd, 0, null); Way(z0, z1, gy); if (arms > 0 && ym - lid > V(18, 9, 5, 3)) Arms(g.At(0, 0, z0), way, lid + V(1, 1, 0, 0), Min(V(30, 15, 7, 4), ym - lid - V(12, 6, 2, 1)), arms - 1);
        }
        void Way(int z0, int z1, int y, int hs0 = 0)
        {
            if (hs0 == 0) hs0 = hs; int rise = Top(head, way), lid = hs0 + rise; double r = way / 2.0; byte c = Stone(y); g.Box(-U, low, z0, way + U, y + lid + V(8, 4, 2, 1), z1, c); if (y > low) g.Box(0, Max(low, y - U), z0, way, y, z1, P); for (int x = 0; x < way; x++) g.Box(x, y, z0 - B(1), x + 1, y + hs0 + Rise(head, r, Abs(x + 0.5 - r)), z1 + B(1), 0);
            bool wood = skin == 8; var o = new Win { r = r, h = hs0, head = head, inside = (p, q) => 0, T = wood ? W2 : T, T2 = wood ? W2 : T == D ? S : D == S ? S2 : skin == 5 || skin == 7 || skin == 3 ? D : S == T ? S2 : S, wedge = Q < 2 && head > 0 && !wood ? (int)(way / U) * 4 + 3 : 0, key = Q < 2 && !wood, back = V(4, 2, 1, 1), glass = 0, step = Q == 0 ? new[] { 3, 3, -1, -1, -1, -1, -1, -2 } : Q == 1 ? new[] { 1, -1, -1, -1 } : Q == 2 ? new[] { -1 } : new[] { 0 } }; Put(g.At(0, 0, z0), way, y, o, V(8, 4, 2, 1)); Put(g.At(way, 0, z1, 2), way, y, o, V(8, 4, 2, 1));
            bool deep = z1 - z0 >= 2 * U; int gz = z0 + (deep ? V(16, 8, 4, 2) : V(6, 3, 1, 0)), bt = V(2, 1, 1, 1), per = V(6, 3, 2, 2), lo = grate == 4 ? 0 : grate == 3 ? hs0 / 2 : lid - V(13, 7, 4, 2); byte bar = wood ? W2 : B0; int doorH(int x) => hs0 + Rise(head, r, Abs(x + 0.5 - r)); if (grate > 1) for (int x = 0; x < way; x++) { int d = Min(x, way - 1 - x), h = doorH(x); if (d % per == (Q > 1 ? 1 : V(2, 1, 0, 0)) || Q == 0 && d % per == 3) g.Box(x, y + lo, gz, x + 1, y + h, gz + bt, bar); for (int yy = lo + V(5, 3, 1, 1); yy < h; yy += per + V(1, 1, 1, 0)) g.Box(x, y + yy, gz, x + 1, y + Min(h, yy + V(2, 1, 1, 1)), gz + bt, bar); }
            if (Q < 3 && grate > 1 && grate < 4) for (int s = 0; s < 2; s++) g.Box(s == 0 ? 0 : way - V(1, 1, 0, 0), y, gz - V(1, 0, 0, 0), s == 0 ? V(1, 1, 0, 0) : way, y + hs0, gz + bt + V(1, 0, 0, 0), M);
            int dz = gz + (deep ? V(10, 5, 2, 1) : V(4, 2, 1, 1)), th = V(3, 2, 1, 1), doors = a["doors"]; if (doors == 2) return; byte ir = Mat(g, "Iron"); bool shut = doors == 1; int half = way / 2; if (!shut && dz + half > z1) half = Max(U, z1 - dz);
            for (int s = 0; s < 2; s++) for (int i = 0; i < half; i++)
                {
                    int x = s == 0 ? i : way - 1 - i, h = shut ? doorH(x) : hs0 - V(1, 1, 0, 0); byte pl = (i / V(5, 3, 2, 1) & 1) == 0 ? W : W2; bool Band0(int yy) => Abs(yy - h * 0.2) < V(2, 1, 1, 0) || Abs(yy - hs0 * 0.75) < V(2, 1, 1, 0); for (int yy = V(1, 1, 0, 0); yy < h; yy++) { bool iron = Q < 3 && Band0(yy) && i < half - V(3, 2, 1, 0), stud = Q == 0 && i % 5 == 2 && yy % 8 == 4; if (shut) g.Box(x, y + yy, dz - (Q < 2 && (iron || stud) ? 1 : 0), x + 1, y + yy + 1, dz + th, iron || stud ? ir : pl); else { int xa = s == 0 ? 0 : way - th; g.Box(xa, y + yy, dz + i, xa + th, y + yy + 1, dz + i + 1, iron ? ir : pl); if (Q < 2 && (iron || stud)) g.Box(s == 0 ? th : way - th - 1, y + yy, dz + i, s == 0 ? th + 1 : way - th, y + yy + 1, dz + i + 1, ir); } }
                }
        }
        // ---- arms ----
        int arms;
        void Stamp(Pen w, int cx2, int y, string[] pic, int k, int z0, int z1, byte c) { bool left = Left(w); int n = pic[0].Length, x0 = (cx2 - n * k) / 2; for (int r = 0; r < pic.Length; r++) for (int x = 0; x < n; x++) if (pic[r][left ? n - 1 - x : x] == '#') w.Box(x0 + x * k, y + (pic.Length - 1 - r) * k, z0, x0 + (x + 1) * k, y + (pic.Length - r) * k, z1, c); }
        static bool Left(Pen w) { w.Where(0, 0, out int ax, out int az); w.Where(1, 0, out int bx, out int bz); w.Where(0, 1, out int cx, out int cz); return (bx - ax) * (cz - az) - (bz - az) * (cx - ax) > 0; }
        static readonly string[] Signs1 = { "...##.... ..####.#. ...###.## ..######. .####.... #.####... ..####... ..##.##.. .##..##..", ".##...##. ##.#.#.## #.#####.# ######### #.#####.# #..###..# ..#.#.#.. .#.###.#. ...#.#...", "....#.... ...###... .#.###.#. ##.###.## ##.###.## .#######. ...###... ..#####.. ....#....", "...###... ...###... ...###... ######### ######### ######### ...###... ...###... ...###...",
            "..###.... ..#.#.... ..###.... ...#..... ...#..... ...#..... ...###... ...#..... ...###...", "#.#...#.# ###...### ###.#.### ######### #.#####.# ####.#### ###...### ###...### ###...###", "....#.... ....#.... ...###... ######### .#######. ..#####.. ..#####.. .###.###. .#.....#.", "..#####.. .#######. ##.....## #......## #......## ##.....## .#######. ..#####.. .........", ".#.....#. ##.....## ##.###.## .#######. ..#####.. ..#.#.#.. ..#####.. ...###... ....#...." };
        void Arms(Pen w, int cx2, int y, int h, int what)
        {
            int n = Max(2, h * 9 / 10); if (((n ^ cx2) & 1) == 1) n++; int x0 = (cx2 - n) / 2, o = V(2, 1, 1, 1); byte field = C == S ? C2 : C, gold = Mat(g, C == Mat(g, "Plaster") ? "Shale" : "Gold"); int back = 0; while (back < U && w.Get(cx2 / 2, y + h / 2, back) == 0) back++; back++;
            for (int yy = 0; yy < h; yy++) { double v = (yy + 0.5) / h, half = v > 0.5 ? n / 2.0 : n / 2.0 * Sqrt(Max(0, 1 - Sq((0.5 - v) / 0.5) * 0.98)); int d = Max(0, (int)Round(n / 2.0 - half)); if (h < 5) d = yy == 0 && n > 2 ? 1 : 0; w.Box(x0 + d, y + yy, -o, x0 + n - d, y + yy + 1, back, field); if (Q < 2) { w.Box(x0 + d, y + yy, -o, x0 + d + V(2, 1, 0, 0), y + yy + 1, 1, gold); w.Box(x0 + n - d - V(2, 1, 0, 0), y + yy, -o, x0 + n - d, y + yy + 1, 1, gold); } }
            if (Q < 2) { w.Box(x0, y + h - V(2, 1, 0, 0), -o, x0 + n, y + h, 1, gold); w.Box(cx2 / 2 - 1, y, -o, (cx2 + 1) / 2 + 1, y + 1, 1, gold); }
            int k = Max(1, n / 11); if (n >= 11) Stamp(w, cx2 + ((9 * k ^ cx2) & 1), y + (int)(h * 0.54) - 9 * k / 2 + k / 2, Signs1[what].Split(' '), k, -o - V(1, 1, 0, 0), -o + 1, gold); else if (Q > 1 && n > 3) { int m = 1 + (cx2 & 1 ^ 1); w.Box((cx2 - m) / 2, y + 1, -o, (cx2 + m) / 2, y + h, 1, gold); if (h > 4) w.Box(x0, y + h - 3, -o, x0 + n, y + h - 2, 1, gold); }
        }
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
        // ---- what the castle stands on ----
        int ground; double moatW = 6, cliff = 2;
        void Hill()
        {
            int c = U, st = V(8, 4, 2, 1), th = V(14, 7, 2, 1); double x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9; int most = 0; foreach (var w in yards) { most = Max(most, w.gy); foreach (double v in w.px) { x0 = Min(x0, v); x1 = Max(x1, v); } foreach (double v in w.pz) { z0 = Min(z0, v); z1 = Max(z1, v); } } foreach (var f in feet) { x0 = Min(x0, f.x - f.r); x1 = Max(x1, f.x + f.r); z0 = Min(z0, f.z - f.r); z1 = Max(z1, f.z + f.r); }
            int far = (int)(most / cliff * 1.9) + B(4), ax = (int)Floor((x0 - far) / c) * c, az = (int)Floor((z0 - far) / c) * c, nx = (int)((x1 + far - ax) / c) + 2, nz = (int)((z1 + far - az) / c) + 2; var h = new int[nx, nz]; var court = new bool[nx, nz]; for (int i = 1; i < nx - 1; i++) for (int j = 1; j < nz - 1; j++)
                {
                    double x = ax + (i + 0.5) * c, z = az + (j + 0.5) * c, best = -1; int within = -1; double soft = 0.5 + 1.1 * Wave(i / 7.0, j / 7.0, 41), ledge = Wave(i / 3.5, j / 3.5, 43); double Down(double d, int y) { d -= U * (0.7 + 0.8 * ledge); if (d <= 0) return y; double q = d * cliff * soft / U, k = Floor(q / 2.2), f = q / 2.2 - k; return y - (k + Pow(f, 0.45)) * 2.2 * U + (Hash01(i, j, seed) - 0.62) * U * Min(1.6, d / U); }
                    foreach (var w in yards) { double d = w.r.Out(x, z); if (d <= 0) within = Max(within, w.gy); else best = Max(best, Down(d, w.gy)); } foreach (var f in feet) { double d = Sqrt(Sq(x - f.x) + Sq(z - f.z)) - f.r * 1.15; if (d < B(8)) best = Max(best, Down(Max(0, d), f.gy)); } h[i, j] = within >= 0 ? within : Max(0, (int)Floor(best / st) * st); court[i, j] = within >= 0;
                }
            for (int e = 0; e < 2; e++) for (int i = 1; i < nx - 1; i++) for (int j = 1; j < nz - 1; j++) if (h[i, j] > 0) { int m = 0; for (int p = -1; p < 2; p++) for (int q = -1; q < 2; q++) if (h[i + p, j + q] > 0) m++; if (m < 5) h[i, j] = 0; }
            for (int i = 1; i < nx - 1; i++) for (int j = 1; j < nz - 1; j++) { int y = h[i, j], lo = y, xx = ax + i * c, zz = az + j * c, pt = V(2, 1, 1, 1); if (y <= 0) continue; for (int p = -1; p < 2; p++) for (int q = -1; q < 2; q++) lo = Min(lo, h[i + p, j + q]); for (int yy = Max(0, lo == y ? y - V(5, 3, 1, 1) : lo - th); yy < y;) { int e = Min(y, (yy / U + 1) * U); double q = Wave(i / 2.1 + yy / (double)B(3), j / 2.1, 44) * 0.7 + Hash01(i, j, yy / U) * 0.3; g.Box(xx, yy, zz, xx + c, e, zz + c, q < 0.36 ? Rk2 : q > 0.66 ? Rk3 : Rk); yy = e; } if (court[i, j]) g.Box(xx, y - pt, zz, xx + c, y, zz + c, Hash01(i, j, 9) < 0.25 ? S2 : P); }
        }
        void Lake() { double x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9; foreach (var f in feet) { x0 = Min(x0, f.x - f.r); x1 = Max(x1, f.x + f.r); z0 = Min(z0, f.z - f.r); z1 = Max(z1, f.z + f.r); } double cx = (x0 + x1) / 2, cz = (z0 + z1) / 2, rx = (x1 - x0) / 2 + B(7), rz = (z1 - z0) / 2 + B(7); int h = V(3, 2, 1, 1), c = V(4, 2, 1, 1); for (int x = (int)Floor((cx - rx) / c) * c; x < cx + rx; x += c) for (int z = (int)Floor((cz - rz) / c) * c; z < cz + rz; z += c) { double q = Sqrt(Sq((x - cx) / rx) + Sq((z - cz) / rz)); if (q > 0.9 + 0.1 * Wave(x / (double)B(3), z / (double)B(3), 51)) continue; for (int i = 0; i < c; i++) for (int j = 0; j < c; j++) for (int y = 0; y < h; y++) if (g.Get(x + i, y, z + j) == 0) g.Set(x + i, y, z + j, Wa); } }
        string bank;
        void Moat(bool water)
        {
            var r = yards[0].r; int far = B(moatW), bot = V(4, 2, 1, 1), lip = V(2, 1, 1, 0); var e = r.Grow(far); if (bank != null) { var q = bank.Split(' '); e = new Ring(B(2.4), Array.ConvertAll(q, s => (double)X(int.Parse(s.Split(',')[0]))), Array.ConvertAll(q, s => (double)X(int.Parse(s.Split(',')[1])))); far = 9999; } Fill(e, 0, bot, 0, bank != null ? 9999 : far + yards[0].wt, S2); Fill(e, 0, base0, -U, 0, S2); if (Q < 3) Fill(e, base0 - V(3, 2, 1, 0), base0, -U - lip, lip, T); if (water) { int yw = base0 - V(12, 6, 3, 1); Fill(e, yw - V(3, 2, 1, 1), yw, 0, bank != null ? 9999 : far + yards[0].wt / 2, Wa); }
        }
        void Pave() { int th = V(4, 2, 1, 1); foreach (var w in yards) { if (w.wet) continue; if (w.gy == 0) { if (ground == 2) w.r.Each(0, 9999, (x, z, k, s) => { if (g.Get(x, 0, z) == 0) g.Box(x, 0, z, x + 1, V(2, 1, 1, 1), z + 1, Hash01(x >> sh, z >> sh, 9) < 0.25 ? S2 : P); }); } else w.r.Fill(g, w.gy - th, w.gy, 0, 9999, P); } }
        void Roads()
        {
            foreach (var (q, z0, y, l) in ways) { g = q; if (l > 0 && y > U) Span(z0, y, l); else if (ground == 4 || ground == 5) Bridge(z0, y); else if (ground == 3 && y > U) Ramp(z0, y); else if (ground == 6) Ramp(z0, y); else if (ground == 2) { int th = V(2, 1, 1, 1); g.Box(0, 0, z0 - B(3), way, th, z0, P); } }
        }
        void Span(int z0, int y0, int l)
        {
            int a0 = -V(10, 5, 2, 1), a1 = way + V(10, 5, 2, 1), th = V(6, 3, 1, 1), step = B(4.4), n = Max(1, l / step), pw = V(24, 12, 5, 3); for (int i = 1; i <= n; i++) { int zc = z0 - i * l / n; for (int y = 0; y < y0 - th - V(8, 4, 2, 1); y++) { int e = (y0 - y) / V(18, 18, 18, 18), e2 = i == n ? B(1) : 0; g.Box(a0 - e, y, zc - pw / 2 - e, a1 + e, y + 1, zc + pw / 2 + e + e2, S); } g.Box(a0 - V(2, 1, 1, 0), y0 - th - V(8, 4, 2, 1), zc - pw / 2 - V(3, 2, 1, 0), a1 + V(2, 1, 1, 0), y0 - th, zc + pw / 2 + V(3, 2, 1, 0), T); }
            g.Box(a0, y0 - th, z0 - l - pw / 2, a1, y0, z0, W); int h = V(16, 8, 4, 2), p = V(3, 2, 1, 1); for (int z = z0 - l - pw / 2; z < z0; z++) foreach (int x in new[] { a0, a1 - p }) { if ((z - z0 + 9000) % V(24, 12, 5, 4) < p) g.Box(x, y0, z, x + p, y0 + h, z + 1, W2); g.Box(x, y0 + h - V(3, 2, 1, 1), z, x + p, y0 + h, z + 1, W2); }
        }
        void Ramp(int z0, int y0) { int rise = V(4, 2, 1, 1), run = V(8, 4, 2, 2), a0 = -V(12, 6, 3, 1), a1 = way + V(12, 6, 3, 1), th = V(8, 4, 2, 1), side = V(5, 3, 1, 1), hh = V(10, 5, 2, 1), z = z0, y = y0, first = B(1.5); for (int d = 0; y > 0; d++) { y = y0 - (d < first ? 0 : (d - first) / run + 1) * rise; z = z0 - 1 - d; if (y <= 0) break; g.Box(a0, y, z, a1, y + B(4), z + 1, 0); g.Box(a0, Max(0, y - th), z, a1, y, z + 1, P); for (int s = 0; s < 2; s++) { int xa = s == 0 ? a0 : a1 - side; g.Box(xa, 0, z, xa + side, y + hh, z + 1, S); g.Box(xa, y + hh, z, xa + side, y + hh + V(2, 1, 1, 0), z + 1, T); } } }
        void Bridge(int z0, int y0)
        {
            int side = V(5, 3, 1, 1), a0 = -V(12, 6, 3, 1), a1 = way + V(12, 6, 3, 1), zb = -B(moatW), open0 = z0 - zb > B(4) ? B(2.6) : z0 - zb, from = z0 - open0, n = from - zb, slab = V(8, 4, 2, 1); if (n > 0) { int c = Max(1, (int)Round(n / (3.2 * U))); double pier = V(16, 8, 4, 2), span = (n - c * pier) / c, rr = span / 2; for (int z = zb; z < from; z++) { double q = z + 0.5 - zb, f = q % (span + pier); bool solid = f >= span; int up = solid ? 0 : Max(0, Min(y0 - slab, (int)(Sqrt(Max(0, 1 - Sq((f - rr) / rr))) * Min(rr, y0 - slab)) + Max(0, y0 - slab - (int)rr))); g.Box(a0, up, z, a1, y0, z + 1, S); if (Q < 3 && !solid && up < y0 - slab + 1) { g.Box(a0 - V(1, 1, 0, 0), up, z, a0, Min(y0, up + V(5, 3, 1, 1)), z + 1, T); g.Box(a1, up, z, a1 + V(1, 1, 0, 0), Min(y0, up + V(5, 3, 1, 1)), z + 1, T); } } }
            int hh = V(14, 7, 3, 2); foreach (int s in new[] { 0, 1 }) { int xa = s == 0 ? a0 : a1 - side; g.Box(xa, y0, zb - U, xa + side, y0 + hh, from, S); if (Q < 3) g.Box(xa - V(1, 1, 0, 0), y0 + hh, zb - U - V(1, 1, 0, 0), xa + side + V(1, 1, 0, 0), y0 + hh + V(3, 2, 1, 0), from, T); } g.Box(a0 + side, y0 - V(2, 1, 1, 0), zb - U, a1 - side, y0, from, P); Deck(z0, open0, y0, y0 + hs + V(10, 5, 2, 1));
        }
        void Chain(int x, int y0, int z0, int y1, int z1, byte c, int thick = 1) { int n = Max(Abs(y1 - y0), Abs(z1 - z0)); int py = y0, pz = z0; for (int i = 0; i <= n; i++) { int y = y0 + (int)Round((y1 - y0) * i / (double)n), z = z0 + (int)Round((z1 - z0) * i / (double)n); g.Box(x, Min(y, py), z, x + thick, Max(y, py) + 1, z + 1, c); g.Box(x, py, Min(z, pz), x + thick, py + 1, Max(z, pz) + 1, c); py = y; pz = z; } }
        void Deck(int z0, int l, int y, int hold)
        {
            int th = V(4, 2, 1, 1), x0 = -V(2, 1, 0, 0), x1 = way + V(2, 1, 0, 0); g.Box(x0, y - th, z0 - l, x1, y, z0, W); if (Q < 3) { int p = V(8, 4, 2, 2); for (int z = z0 - l; z < z0; z += p) g.Box(x0, y - th, z, x1, y, z + V(1, 1, 1, 1), W2); }
            if (Q < 3) for (int s = 0; s < 2; s++) { int x = s == 0 ? x0 + V(1, 1, 0, 0) : x1 - V(3, 2, 1, 1); Chain(x, y + V(1, 0, 0, 0), z0 - l + V(3, 2, 1, 1), hold, z0, B0, V(2, 1, 1, 1)); if (Q < 2) g.Box(x - 1, hold - 2, z0 - 2, x + V(3, 2, 0, 0), hold + V(3, 2, 0, 0), z0 + 1, B0); }
        }
        // ---- houses of a castle ----
        sealed class Bau { public double x0, z0, x1, z1, e0, e1, rare, steep = 1.3, raise, turretWide = 1.1; public string at = "", st = "4 4"; public int mx, mz, roof = 1, wood = 99, dorm, dk = 7, stacks, apse, piers, use, skin = -1, door = -1, corner, courses = 1, under = 2; public bool alongX = true, tall = true, own; public Row low, up; public byte wall, cover, plaster; public double step = 3.2; public Action<Pen, int[], int, int, int, int> more; }
        Row rowLow = new Row { head = 0, wide = 0.45, high = 1.2, sill = 1.5, frame = 1, cols = 1, rows = 1 }, rowUp = new Row { head = 2, wide = 1.1, high = 2, sill = 1, frame = 1, cols = 2, rows = 2 };
        void Haus(Yard w, Bau b)
        {
            Use(w); bool Has(char c) => b.at.IndexOf(c) >= 0; int e = Max(0, wt - U), x0 = X(b.x0) + (Has('l') ? e : 0), x1 = X(b.x1) - (Has('r') ? e : 0), z0 = X(b.z0) + (Has('f') ? e : 0), z1 = X(b.z1) - (Has('b') ? e : 0); if (x1 - x0 < 3 * U || z1 - z0 < 3 * U) return; var ys = new List<int> { gy + B(b.raise) }; foreach (var s in b.st.Split(' ')) ys.Add(ys[^1] + Max(2, (int)Round(int.Parse(s) * (b.tall ? highK : 1))) * U);
            double q = Min(x1 - x0, z1 - z0) / 2.0; int m = Max(1, (int)Round(Max(x1 - x0, z1 - z0) / (2 * q))); for (int i = 0; i < m; i++) { double f = m == 1 ? 0.5 : i / (m - 1.0); feet.Add((x0 + q + f * (x1 - x0 - 2 * q), z0 + q + f * (z1 - z0 - 2 * q), q * 0.95, gy)); } var y = ys.ToArray(); Do(2, () => Haus0(w, x0, z0, x1, z1, y, b));
        }
        bool Shut1(Pen w, int cx2, int half, int y0, int y1) { foreach (int z in new[] { -V(4, 2, 2, 1) - 1, -B(0.9) }) foreach (int x in new[] { cx2 / 2 - half, cx2 / 2, (cx2 + 1) / 2 + half - 1 }) for (int y = y0; y <= y1; y += Max(1, (y1 - y0) / 2)) if (w.Get(x, y, z) != 0) return true; return false; }
        Func<int, int, int, byte> Tiles(byte c) { if (R2 == c || R2 == 0) return null; int run = V(4, 2, 1, 1), l = V(6, 3, 2, 2); return (p, e, s) => Hash01((p + 9000) / l + s * 517, e / run, seed) < 0.16 ? R2 : c; }
        void Haus0(Yard w, int x0, int z0, int x1, int z1, int[] ys, Bau b)
        {
            int th = Wall0, y0 = ys[0], n = ys.Length - 1, y1 = ys[n], lx = x1 - x0, lz = z1 - z0; byte cover = b.cover > 0 ? b.cover : R, s0 = S; int k0 = skin; if (b.skin >= 0) skin = b.skin; if (b.wall > 0) S = b.wall; byte l0 = L; if (b.plaster > 0) L = b.plaster; bool Has(char c) => b.at.IndexOf(c) >= 0;
            if (y1 > top) { int a = top - B(1.8), c = top + B(3.5), o = B(1); if (Has('B')) g.Box(x0, a, z1, x1, c, z1 + o, 0); if (Has('F')) g.Box(x0, a, z0 - o, x1, c, z0, 0); if (Has('L')) g.Box(x0 - o, a, z0, x0, c, z1, 0); if (Has('R')) g.Box(x1, a, z0, x1 + o, c, z1, 0); }
            var r = Box0(x0, z0, x1, z1); int yw = ys[Clamp(b.wood, 0, n)], jet = V(5, 3, 1, 1), ov = V(8, 4, 2, 1); r.Fill(g, gy, y1 + (b.roof == 5 || b.roof == 7 ? B(2) : B(1) + (int)(Min(lx, lz) * 0.5 * b.steep)), 0, 9999, 0); if (b.apse > 0) Apse(w, x0, z0, x1, z1, ys, b, cover); Body(r, low, yw, 0, th); if (b.apse > 0) r.Fill(g, gy, y1, th, 9999, 0); { int h = V(10, 5, 2, 1); Fill(r, low, gy + h, -V(3, 2, 1, 0), 0, skin == 10 ? S4 : T == S ? S2 : S); if (Q < 2) Fill(r, gy + h, gy + h + V(2, 1, 0, 0), -V(2, 1, 0, 0), 0, T); }
            r.Fill(g, y0 - V(4, 2, 1, 1), y0, th, 9999, y0 > gy || gy > low ? P : (byte)0); if (b.courses > 0 && Q < 3) for (int i = 1; i <= n; i++) if (ys[i] <= yw && (i < n || b.roof != 5)) Fill(r, ys[i] - V(4, 2, 1, 1), ys[i], -V(2, 1, 1, 0), 1, T);
            var pl = new Plan(x0 - B(1), z0 - B(1), x1 + B(1), z1 + B(1)); for (int s = 0; s < 4; s++)
            {
                var f = Face(g, x0, z0, x1, z1, s); int len = s % 2 == 0 ? lx : lz, k = Max(1, (int)Round(len / (b.step * U))); if (b.piers > 0) for (int e = 0; e <= k; e++) { int x = Edge(len, k, e); if (!Shut1(f, 2 * Clamp(x, U, len - U), 1, gy + U, gy + 2 * U)) Pier(f, len, x, gy, yw - V(4, 2, 1, 1), b.piers, false); }
                for (int i = 0; i < n; i++) { if (ys[i] >= yw) { continue; } var row = i == 0 ? b.low ?? rowLow : b.up ?? rowUp; if (row.wide <= 0) continue; for (int c = 0; c < k; c++) { if (b.rare > 0 && Hash01(c + 7 * s, i, seed + 90) < b.rare) continue; int c2 = Mid(len, k, c), y = ys[i] + Max(1, B(row.sill)), hh = B(row.high), half = Max(1, B(row.wide) / 2); double hig = row.high; if (y + hh > ys[i + 1] - V(8, 4, 1, 1)) hig = (ys[i + 1] - V(8, 4, 1, 1) - y) / (double)U; if (hig < 0.6 || Shut1(f, c2, half, y, y + hh)) continue; Window(f, c2, y, len / k, hig == row.high ? row : row.With(q => q.high = hig), th, (Min(c, k - 1 - c) & 1) == 1); } }
            }
            // storeys of timber
            int gx0 = x0, gx1 = x1, gz0 = z0, gz1 = z1; if (b.wood < n) { gx0 -= jet; gx1 += jet; gz0 -= jet; gz1 += jet; var rj = Box0(gx0, gz0, gx1, gz1); rj.Fill(g, yw, y1 + B(1), 0, 9999, 0); Fill(rj, yw, y1, 0, V(6, 3, 1, 1), L); Fill(rj, yw - V(3, 2, 1, 1), yw, 0, jet + th, W2); for (int s = 0; s < 4; s++) { var f = Face(g, gx0, gz0, gx1, gz1, s); int len = s % 2 == 0 ? gx1 - gx0 : gz1 - gz0; for (int i = b.wood; i < n; i++) Fach(f, len, ys[i], ys[i + 1], i, true); if (Q < 3) r.Each(-jet, 0, (x, z, d, p) => { if (r.On(p, V(5, 3, 1, 1), B(1.2), out _, out _)) g.Box(x, yw - V(3, 2, 1, 1) - V(10, 5, 2, 0) * (jet + 1 + d) / jet, z, x + 1, yw, z + 1, W2); }); } }
            bool timber = b.wood < n; byte gw = timber ? L : S; int gt = timber ? V(6, 3, 1, 1) : th; if (b.roof == 7) { S = s0; skin = k0; L = l0; return; } if (b.roof == 5) { Crest(r, y1, b.under, mer, P); if (b.corner > 0) Corners(x0, z0, x1, z1, y1, b, cover); Finish(); return; }
            // the roof
            bool ax = b.alongX; int thick = V(5, 3, 2, 1), sp = ax ? gz1 - gz0 : gx1 - gx0, run = V(4, 2, 1, 1); var lift = Rows(b.steep, run); int ends = b.roof == 2 ? 3 : b.roof == 4 ? 3 : 0, eo = b.roof == 1 ? V(6, 3, 1, 1) : b.roof == 2 || b.roof == 4 ? ov : -V(2, 1, 1, 1), from = b.roof == 4 ? (int)(sp * 0.24) : 0; if (!timber && Q < 3 && b.roof != 5) Fill(Box0(x0, z0, x1, z1), y1 - V(5, 3, 1, 1), y1, -V(4, 2, 1, 1), 0, T);
            int f0 = b.e0 > 0 ? B(b.e0) : eo, f1 = b.e1 > 0 ? B(b.e1) : eo; Roof(g, ax ? gx0 - f0 : gx0 - ov, ax ? gz0 - ov : gz0 - f0, ax ? gx1 + f1 : gx1 + ov, ax ? gz1 + ov : gz1 + f1, y1, ax, lift, thick, cover, ends, b.roof == 4 ? 1.1 : 1.15, from, Tiles(cover)); Box0(gx0, gz0, gx1, gz1).Each(0, gt, (x, z, d, p) => { int y = y1; while (y < y1 + 2 * U && g.Get(x, y, z) == 0) y++; if (y > y1 && y < y1 + 2 * U) g.Box(x, y1, z, x + 1, y, z + 1, gw); }); int peak = y1 + lift((sp + 2 * ov) / 2 - 1);
            for (int s = ax ? 1 : 0; s < 4 && b.roof != 2; s += 2)
            {
                if (b.e0 > 0 && (s == 0 || s == 1) || b.e1 > 0 && s > 1) continue; var f = Face(g, gx0, gz0, gx1, gz1, s); if (b.roof == 3 || b.roof == 6) { int rise = lift(sp / 2 - 1 + ov) + V(10, 5, 2, 1); var up = Gable(b.roof == 3 ? 1 : 6, sp, rise, Max(3, sp / V(28, 14, 6, 4) / 2 + 1)); for (int x = 0; x < sp; x++) up[x] = Max(up[x], lift(Min(x, sp - 1 - x) + ov) + V(3, 2, 1, 1)); Raise(f, up, y1, 0, gt, S, T, V(4, 2, 1, 1), V(2, 1, 0, 0), b.roof == 3); if (Q < 3) { int nw = V(12, 6, 3, 0), c = Max(1, sp / V(44, 22, 10, 9)); for (int i = 0; i < c; i++) { int c2 = Mid(sp, c, i), lid = Min(up[Clamp(c2 / 2 - nw / 2, 0, sp - 1)], up[Clamp(c2 / 2 + nw / 2, 0, sp - 1)]) - V(16, 8, 3, 0); if (lid > V(20, 10, 4, 0)) Niche(f, c2, y1 + V(10, 5, 2, 0), nw / (double)U, Min(lid, B(4)), T == L ? S2 : L, V(4, 2, 1, 1)); } } }
                else
                {
                    int cut = b.roof == 4 ? y1 + lift(from) : 99999; for (int x = 0; x < sp; x++) { int hh = Min(cut, y1 + lift(Min(x, sp - 1 - x) + ov) - thick); f.Box(x, y1, 0, x + 1, hh, gt, gw); } if (timber && Q < 3) { int po = V(6, 3, 1, 1), o = V(2, 1, 1, 0), m = Max(2, (int)Round(sp / (1.5 * U))); for (int e = 1; e < m; e++) { int x = Edge(sp, m, e) - po / 2, hh = Min(cut, y1 + lift(Min(x, sp - po - x) + ov) - thick); f.Box(x, y1, -o, x + po, hh, 0, W2); } for (int y = y1; y < Min(cut, peak - B(1)); y += B(2.2)) { int e = 0; while (e < sp / 2 && y1 + lift(e + ov) - thick < y + po) e++; if (sp - 2 * e > U) f.Box(e, y, -o, sp - e, y + po, 0, W2); } }
                    if (Q < 3 && sp > B(5) && !timber) { int c2 = sp, yy = y1 + B(1); if (lift(sp / 2 - B(1) + ov) > B(3) && !Shut1(f, c2, V(6, 3, 1, 1), yy, yy + B(1.5))) Window(f, c2, yy, sp / 3, (b.up ?? rowUp).With(q => { q.wide = Min(q.wide, 0.9); q.high = Min(q.high, 1.6); q.hood = 0; q.lights = 1; }), gt); }
                }
            }
            if (Q < 3) { int hw = V(3, 2, 1, 1), rl = ax ? gx1 - gx0 : gz1 - gz0, inset = b.roof == 2 ? (int)(sp / 2 / 1.15) : b.roof == 4 ? (int)((sp / 2 - from) / 1.1) : 0; if (rl - 2 * inset > 4 * hw) { int c = ax ? (gz0 + gz1) / 2 : (gx0 + gx1) / 2; if (ax) g.Box(gx0 + inset, peak - 1, c - hw, gx1 - inset, peak + V(2, 1, 1, 0), c + hw, cover); else g.Box(c - hw, peak - 1, gz0 + inset, c + hw, peak + V(2, 1, 1, 0), gz1 - inset, cover); if (b.roof == 2) foreach (int e in new[] { 0, 1 }) { int p = e == 0 ? inset : rl - inset; Tip(ax ? gx0 + p : c, ax ? c : gz0 + p, peak + V(1, 1, 0, 0), 1, 0.7); } } }
            if (b.dorm > 0 && Q < 3) for (int s = ax ? 0 : 1; s < 4; s += 2) { var f = Face(g, gx0, gz0, gx1, gz1, s); int len = ax ? gx1 - gx0 : gz1 - gz0; t = gt; for (int i = 0; i < b.dorm; i++) { int c2 = Mid(len, b.dorm, i); if (Shut1(f, c2, U, y1 + U, y1 + 2 * U)) continue; Dormer(f, c2, B(1.7), B(1.5), V(12, 6, 2, 1), y1, ov, lift, b.dk, (b.up ?? rowUp).With(q => { q.wide = 0.8; q.high = 1.2; q.sill = 0; q.hood = 0; q.lights = 1; }), timber ? L : S, cover); } t = Wall0; }
            if (b.stacks > 0) for (int i = 0; i < b.stacks; i++) { int len = ax ? gx1 - gx0 : gz1 - gz0, a = Mid(len, b.stacks, i) / 2 + (b.stacks == 1 ? len / 5 : 0), sw = V(20, 10, 4, 2), sd = V(12, 6, 3, 2), c = (ax ? (gz0 + gz1) / 2 : (gx0 + gx1) / 2) + ((i & 1) == 0 ? 1 : -1) * V(10, 5, 2, 1), hi = peak + V(20, 10, 4, 2); if (ax) Stack(g, gx0 + a - sw / 2, c - sd / 2, gx0 + a + sw / 2, c + sd / 2, y1 + lift(sp / 3), hi, S, T, 0); else Stack(g, c - sd / 2, gz0 + a - sw / 2, c + sd / 2, gz0 + a + sw / 2, y1 + lift(sp / 3), hi, S, T, 0); }
            if (b.corner > 0) Corners(gx0, gz0, gx1, gz1, y1, b, cover); Finish();
            void Finish()
            {
                S = s0; skin = k0; L = l0; b.more?.Invoke(g, ys, x0, z0, x1, z1); if (b.door < 9) { int side = b.door; if (side < 0) { double best = -1; for (int s = 0; s < 4; s++) { var f = Face(g, x0, z0, x1, z1, s); int len = s % 2 == 0 ? lx : lz; f.Where(len / 2, -B(1.5), out int wx, out int wz); if (flip) wx = -wx - 1; double d = w.r.Out(wx, wz); if (d < -w.wt && -d > best && !Shut1(f, len, U / 2, gy + 1, gy + 2 * U)) { best = -d; side = s; } } } if (side >= 0) { var f = Face(g, x0, z0, x1, z1, side); int len = side % 2 == 0 ? lx : lz, k = Max(1, (int)Round(len / (b.step * U))), c2 = Mid(len, k, k / 2), dw = lx * lz > B(9) * B(9) ? 2 * U : U; if (c2 / U % 2 != dw / U % 2 && Q < 2) c2 += U; f.Box(c2 / 2 - U, y0, -V(6, 3, 1, 1), (c2 + 1) / 2 + U, y0 + B(2.6), 0, 0); bool was = open; open = Q < 2; Door(f, c2, y0, dw, B(2.2), Q > 1 ? 0 : head == 3 ? 3 : 2, 0, th, 1, false); open = was; if (y0 > gy) { int st = V(8, 4, 2, 1), m = (y0 - gy) / st; for (int i = 0; i < m; i++) f.Box((c2 - dw) / 2 - V(8, 4, 1, 1), gy, -(m - i) * st - V(8, 4, 1, 1), (c2 + dw) / 2 + V(8, 4, 1, 1), gy + (i + 1) * st, 0, T); } } }
                if (inside && Q < 2 && b.roof != 7) { int[] yy = ys; Do(5, () => Furnish(x0 + th, z0 + th, x1 - th, z1 - th, yy, b.use)); }
            }
        }
        void Corners(int x0, int z0, int x1, int z1, int y1, Bau b, byte cover)
        {
            double r = Max(V(14, 7, 4, 2), Round(b.turretWide * U)); int lo = y1 - B(3.6), hi = y1 + B(1.4); var at = new List<(int x, int z)> { (x0, z0), (x1, z0), (x0, z1), (x1, z1) }; for (int i = 1; i <= b.mx; i++) { int x = x0 + Edge(x1 - x0, b.mx + 1, i); at.Add((x, z0)); at.Add((x, z1)); } for (int i = 1; i <= b.mz; i++) { int z = z0 + Edge(z1 - z0, b.mz + 1, i); at.Add((x0, z)); at.Add((x1, z)); } foreach (var (x, z) in at) { bool free = true; foreach (int d in new[] { 1, -1 }) free &= g.Get(x == x0 ? x - V(7, 4, 2, 1) : x == x1 ? x1 + V(6, 3, 1, 0) : x, y1 + d * U, z == z0 ? z - V(7, 4, 2, 1) : z == z1 ? z1 + V(6, 3, 1, 0) : z) == 0; if (!free) continue; g.Box((int)(x - r), y1, (int)(z - r), (int)(x + r), hi, (int)(z + r), 0); Turret(x, z, r, 0, lo, hi, true, b.corner - 1, new Row { head = 0, wide = 0.45, high = 1, sill = 1, rows = 1 }, new[] { y1 - V(2, 1, 0, 0) }, S, cover); }
        }
        void Apse(Yard w, int x0, int z0, int x1, int z1, int[] ys, Bau b, byte cover)
        {
            int s = b.apse - 1, n = s % 2 == 0 ? x1 - x0 : z1 - z0; double cx = s == 1 ? x0 : s == 3 ? x1 : (x0 + x1) / 2.0, cz = s == 0 ? z0 : s == 2 ? z1 : (z0 + z1) / 2.0; var r = Outline(4, cx, cz, n); int y1 = ys[^1], th = Wall0, ov = V(8, 4, 2, 1); r.Fill(g, gy, y1 + B(3), 0, 9999, 0); Body(r, low, y1, 0, th); Fill(r, low, gy + V(10, 5, 2, 1), -V(3, 2, 1, 0), 0, T == S ? S2 : S); if (Q < 3) Fill(r, y1 - V(5, 3, 1, 1), y1, -V(4, 2, 1, 1), 0, T); double an = s == 0 ? 0 : s == 1 ? -PI / 2 : s == 2 ? PI : PI / 2; for (int i = -1; i < 2; i++) { double q = an + i * PI / 4, s0 = r.At(q > PI ? q - 2 * PI : q); int hh = Min(y1 - gy - B(1.8), B(4)); double wr = V(9, 5, 2, 1) - (Q == 2 ? 0.5 : 0); var o = new Win { r = wr, head = win > 5 ? 2 : 3, back = V(6, 3, 1, 1), glass = V(2, 1, 1, 1), T = T, T2 = S, G = G, B = M, M = T, S = T, sill = V(3, 2, 1, 0), so = V(3, 2, 1, 0), sw = V(3, 2, 1, 0), rows = V(10, 5, 0, 0), step = Q == 0 ? new[] { 2, -1, -1 } : Q == 1 ? new[] { -1 } : new int[0] }; o.h = Max(1, hh - Rise(o.head, wr, 0)); r.Put(g, s0 + (Q > 1 ? 0.5 : 0), gy + B(1.4), o, th); if (props > 2 && Q < 3 && i < 2) { double e = an + (i + 0.5) * PI / 4; } } Dach(r, y1, 2, cover, b.steep / 1.55, th, true, ov);
        }
        void Fach(Pen w, int len, int y0, int y1, int i, bool windows)
        {
            int po = V(6, 3, 1, 1), o = V(2, 1, 1, 0), m = Max(2, (int)Round(len / (1.45 * U))), rail = y0 + B(1.1); w.Box(0, y0, -o, len, y0 + po, 0, W2); w.Box(0, y1 - po, -o, len, y1, 0, W2); if (Q < 3) w.Box(0, rail, -o, len, rail + V(4, 2, 1, 0), 0, W2); for (int e = 0; e <= m; e++) { int x = Clamp(Edge(len, m, e) - po / 2, 0, len - po); w.Box(e == 0 ? -o : x, y0, -o, e == m ? len + o : x + po, y1, 0, W2); }
            for (int e = 0; e < m; e++)
            {
                int xa = Clamp(Edge(len, m, e) - po / 2, 0, len - po) + po, xb = Clamp(Edge(len, m, e + 1) - po / 2, 0, len - po), c = Min(e, m - 1 - e), n = xb - xa; if (n < 1) continue; if (windows && (c & 1) == 1 || m == 2 && windows) { int ya = rail + V(4, 2, 1, 1), yb = Min(y1 - po - V(4, 2, 1, 0), ya + B(1.5)), gz = V(2, 1, 0, 0); if (yb - ya < 1 || Shut1(w, xa + xb, 1, ya, yb)) continue; w.Box(xa, ya, 0, xb, yb, V(6, 3, 1, 1), 0); w.Box(xa, ya, gz, xb, yb, gz + 1, G); if (Q < 2) { int f = V(2, 1, 0, 0); w.Box(xa, ya, 0, xa + f, yb, gz + 1, W); w.Box(xb - f, ya, 0, xb, yb, gz + 1, W); w.Box(xa, ya, 0, xb, ya + f, gz + 1, W); w.Box(xa, yb - f, 0, xb, yb, gz + 1, W); w.Box((xa + xb) / 2 - 1, ya, 0, (xa + xb) / 2 + (Q == 0 ? 1 : 0), yb, gz + 1, W); } }
                if (Q > 2) continue; int lo = y0 + po, hi = c == 0 && !(m == 2) ? y1 - po : rail; bool up = e < m / 2 == ((i & 1) == 0), cross = (c & 1) == 1 && (i & 1) == 0; for (int x = xa; x < xb; x++) { double u = (x + 0.5 - xa) / n; int pw = Max(1, po - V(2, 1, 0, 0)), sl = (int)Ceiling((hi - lo) / (double)n); int ya = lo + (int)(u * (hi - lo)), yb = lo + (int)((1 - u) * (hi - lo)); if (up || cross) w.Box(x, Max(lo, ya - pw / 2), -o, x + 1, Min(hi, ya + Max(pw - pw / 2, sl)), 0, W2); if (!up || cross) w.Box(x, Max(lo, yb - pw / 2), -o, x + 1, Min(hi, yb + Max(pw - pw / 2, sl)), 0, W2); }
            }
        }
        // ---- in the courts ----
        void Shed(Yard w, double p, double len, double deep, int what)
        {
            Use(w); double s0 = Along(w, p), half = B(len) / 2.0; Do(2, () =>
            {
                var r = w.r; int d0 = w.wt, d1 = d0 + B(deep), hi = gy + B(3.4), lo = gy + B(2.3), th = V(4, 2, 1, 1), pw = V(5, 3, 1, 1), ov = V(6, 3, 1, 1); if (hi > top) { hi = top; } double Off0(double s) { double d = s - s0; if (d > r.Len / 2) d -= r.Len; else if (d < -r.Len / 2) d += r.Len; return d; } bool hit = false; r.Each(d0, d1, (x, z, k, s) => { if (Abs(Off0(s)) < half && g.Get(x, gy + U, z) != 0) hit = true; }); if (hit) return;
                r.Each(d0, d1 + ov, (x, z, k, s) => { double q = Off0(s); if (Abs(q) > half + ov) return; int y = hi - (hi - lo) * (k - d0) / (d1 - d0), run = V(4, 2, 1, 1); y = hi - (hi - lo) * ((k - d0) / run * run) / (d1 - d0); g.Box(x, y - th, z, x + 1, y, z + 1, R2 != 0 && Hash01((int)(s / V(6, 3, 2, 2)), k / run, 5) < 0.16 ? R2 : R); if (Abs(q) < half && k >= d1 - pw && k < d1) { bool post = Abs(q) > half - pw || Abs(q - Round(q / B(2.4)) * B(2.4)) < pw / 2.0; g.Box(x, post ? gy : y - th - V(5, 3, 1, 1), z, x + 1, y - th, z + 1, W2); } });
                if (what == 2) r.Each(d0, d1, (x, z, k, s) => { double q = Off0(s); if (Abs(q) > half) return; bool bar = Abs(q - Round(q / B(2)) * B(2)) < V(1.6, 1, 0.6, 0.6); if (bar && k < d1 - U / 2) g.Box(x, gy, z, x + 1, gy + B(1.1), z + 1, W); else if (k < d0 + U * 0.7) g.Box(x, gy, z, x + 1, gy + B(0.6), z + 1, Mat(g, "TileTan")); });
                if (what == 1) for (int i = 0; i < (int)(len / 1.3); i++) { double s = s0 - half + B(0.8) + i * B(1.3), h = Hash01(i, seed, 61); r.Point(s < 0 ? s + r.Len : s, -d0 - B(0.7 + 0.5 * h), out double x, out double z); int c = V(6, 3, 1, 1), hh = V(14, 7, 3, 2); if (h < 0.55) { Drum(g, Round(x), Round(z), gy, gy + hh, c + (Q > 1 ? 0.5 : 0), 0, 0, W); if (Q < 2) Drum(g, Round(x), Round(z), gy + hh / 3, gy + hh / 3 + V(2, 1, 0, 0), c + 0.6, 0, 0, B0); } else g.Box((int)x - c, gy, (int)z - c, (int)x + c, gy + V(12, 6, 3, 1), (int)z + c, Mat(g, h < 0.8 ? "TileTan" : "Oak")); }
                if (what == 3) { r.Point(s0, -d0 - B(0.8), out double x, out double z); int c = V(12, 6, 3, 1), ax = (int)Round(x), az = (int)Round(z); g.Box(ax - c, gy, az - c, ax + c, gy + V(14, 7, 3, 2), az + c, S2); g.Box(ax - c + V(3, 2, 1, 0), gy + V(12, 6, 2, 1), az - c + V(3, 2, 1, 0), ax + c - V(3, 2, 1, 0), gy + V(14, 7, 3, 2), az + c - V(3, 2, 1, 0), Mat(g, "RedGlass")); g.Box(ax - c + V(3, 2, 0, 0), gy + V(28, 14, 6, 4), az - c + V(3, 2, 0, 0), ax + c - V(3, 2, 0, 0), hi + B(1.6), az + c - V(3, 2, 0, 0), S2); }
            });
        }
        void Well(Yard w, double x, double z) { Use(w); int cx = X(x), cz = X(z); wellAt = true; Do(6, () => Brunnen(cx, cz, gy)); }
        void Brunnen(int cx, int cz, int gy)
        {
            double r = V(14, 7, 3, 2); int h = V(13, 7, 3, 2), up = V(36, 18, 8, 5), p = V(3, 2, 1, 1); for (int i = -B(1); i < B(1); i++) if (g.Get(cx + i, gy + U, cz) != 0 || g.Get(cx, gy + U, cz + i) != 0) return; Drum(g, cx, cz, gy, gy + h, r, V(5, 3, 1, 1), 0, S2); Drum(g, cx, cz, gy + h - V(2, 1, 1, 0), gy + h, r + V(1, 1, 0, 0), V(6, 4, 1, 1), 0, T); Drum(g, cx, cz, gy, gy + V(4, 2, 1, 1), r - V(5, 3, 1, 1), 0, 0, Wa); int q = (int)r; foreach (int s in new[] { -q, q - p }) g.Box(cx + s, gy, cz - p / 2 - (p & 1), cx + s + p, gy + up, cz + (p + 1) / 2, W2); g.Box(cx - q, gy + up - V(8, 4, 2, 1), cz - 1, cx + q, gy + up - V(5, 3, 1, 0), cz + 1, W); Roof(g, cx - q - V(4, 2, 1, 1), cz - q - V(2, 1, 0, 0), cx + q + V(4, 2, 1, 1), cz + q + V(2, 1, 0, 0), gy + up, true, Rows(0.9, V(3, 2, 1, 1)), V(3, 2, 1, 1), R); foreach (int s in new[] { -q, q - 1 }) for (int y = gy + up; y < gy + up + U && g.Get(cx + s, y, cz) == 0; y++) g.Set(cx + s, y, cz, W2); if (Q < 2) g.Box(cx, gy + h, cz, cx + 1, gy + up - 4, cz + 1, W2); 
        }
        // ---- mounds, cross walls, works before a gate, round ranges ----
        void Mound(double x, double z, double r0, double r1, double high, double y0 = 0)
        {
            int cx = X(x), cz = X(z), c = V(8, 4, 2, 1), st = V(8, 4, 2, 1), g0 = base0 + B(y0), h = B(high), th = V(12, 6, 2, 1); double a0 = B(r0) * size, a1 = B(r1) * size; Do(0, () => { int At(int i, int j) { double px = i * c + c / 2.0, pz = j * c + c / 2.0, d = Sqrt(px * px + pz * pz), q = d <= a1 ? h : h * (a0 - d) / (a0 - a1); if (d > a1 + 2) q += (Wave(i / 6.0 + 50, j / 6.0 + 50, 47) - 0.5) * B(1.2) * Min(1, (d - a1) / U) * Clamp((a0 - d) / B(1.5), 0, 1); return d > a0 ? 0 : Max(0, (int)(q / st) * st); } int n = (int)(a0 / c) + 2; for (int i = -n; i < n; i++) for (int j = -n; j < n; j++) { int y = At(i, j); if (y <= 0) continue; int lo = Min(Min(At(i - 1, j), At(i + 1, j)), Min(At(i, j - 1), At(i, j + 1))); double q = Wave(i * c / (double)B(1.6) + 90, j * c / (double)B(1.6) + y / (double)B(1.4) + 90, 48); int from = Max(0, lo - th); if (lo == y) from = y - V(5, 3, 1, 1); g.Box(cx + i * c, g0 + from, cz + j * c, cx + i * c + c, g0 + y, cz + j * c + c, q < 0.34 ? Rk2 : q > 0.7 ? Rk3 : Rk); } });
        }
        void Climb(double x0, double z0, double y0, double x1, double z1, double y1, double wide, bool wood)
        {
            int ax = X(x0), az = X(z0), bx = X(x1), bz = X(z1), ya = base0 + B(y0), yb = base0 + B(y1), w = B(wide) / 2; bool alongX = Abs(bx - ax) > Abs(bz - az); int len = alongX ? Abs(bx - ax) : Abs(bz - az), dir = (alongX ? bx - ax : bz - az) < 0 ? -1 : 1; Do(1, () => { int rise = V(8, 4, 2, 1), n = Max(1, (yb - ya) / rise), th = V(6, 3, 1, 1), rail = V(15, 8, 4, 2), p = V(3, 2, 1, 1); for (int i = 0; i < len; i++) { int y = ya + Min(n, i * n / Max(1, len) + 1) * rise, u = (alongX ? ax : az) + (dir > 0 ? i : -i - 1); void Bit(int e0, int e1, int lo, int hi, byte c) { if (alongX) g.Box(u, lo, az + e0, u + 1, hi, az + e1, c); else g.Box(ax + e0, lo, u, ax + e1, hi, u + 1, c); } Bit(-w, w, y, y + B(3), 0); Bit(-w, w, wood ? y - th : Max(0, y - B(1)), y, wood ? W : P); bool post = i % B(1.6) < p; for (int s = 0; s < 2; s++) { int e = s == 0 ? -w : w - p; if (wood) { Bit(e, e + p, y + rail - V(3, 2, 1, 1), y + rail, W2); if (post) Bit(e, e + p, Max(0, y - B(2.5)), y + rail, W2); } else { Bit(e, e + V(5, 3, 1, 1), Max(0, y - B(2)), y + V(9, 5, 2, 1), S); } } } });
        }
        void Cross(Yard w, double x0, double z0, double x1, double z1, double high, double thick, double gate = -1)
        {
            Use(w); int ax = X(x0), az = X(z0), bx = X(x1), bz = X(z1); int tk = B(thick), hh = (int)Round(high * wallK) * U; Do(1, () =>
            {
                bool alongX = Abs(bx - ax) >= Abs(bz - az); int len = alongX ? Abs(bx - ax) : Abs(bz - az); g = alongX ? ax < bx ? home.At(ax, 0, az) : home.At(ax, 0, az, 2) : az < bz ? home.At(ax, 0, az, 3) : home.At(ax, 0, az, 1); int t0 = top; top = gy + hh; var r = new Ring(B(2), new double[] { 0, len }, new double[] { 0, 0 }, tk); Body(r, low, top, 0, tk); Fill(r, top - V(2, 1, 1, 1), top, 0, tk, P); int o = Under0(r, top, un > 3 ? 3 : un); Parapet0(r, top, o, mer); if (tk > U) Rim(r, top, tk); if (gate >= 0) { int x = X(gate) - way / 2; var q = g; g = q.At(x, 0, 0); int gr = grate; grate = 1; Way(0, tk, gy, Min(hs, hh - Top(head, way) - U / 2)); grate = gr; } else if (loops > 1) Around(r, B(4), (s, i) => Loop(r, s, gy + B(1.6), loops, tk)); top = t0;
            });
        }
        void Outwork(int zf, int l)
        {
            int z0 = zf - l, hb = Max(B(4), (Top(head, way) + B(2.6) + U - 1) / U * U), y1 = gy + hb, m = B(2); foreach (int s in new[] { 0, 1 }) { int xa = s == 0 ? -2 * U : way + U; Body(Box0(xa, z0, xa + U, zf + U / 2), low, y1, 0, 9999); Parapet0(new Ring(m, new double[] { 0, l }, new double[] { 0, 0 }, U), 0, 0, 1, s == 0 ? g.At(xa, y1, zf, 1) : g.At(xa + U, y1, z0, 3)); }
            int x0 = -2 * U - U / 2, x1 = way + 2 * U + U / 2, z1 = z0 + U + U / 2, yt = y1 + U; var b = Box0(x0, z0, x1, z1); Body(b, low, yt, 0, 9999); Crest(b, yt, un > 1 ? un > 3 ? 3 : un : 2, mer == 10 ? 1 : mer, P); int gr = grate; grate = 1; Way(z0, z1, gy, Max(U, Min(hs, hb - Top(head, way) - V(8, 4, 2, 1)))); grate = gr;
        }
        void Parapet0(Ring r, int y, int o, int kd, Pen q) { var was = g; g = q; int c0 = cut0; cut0 = skin == 9 ? -99999 : cut0; Parapet0(r, y, o, kd); cut0 = c0; g = was; }
        void Range(Yard w, double deep, double high, bool wood, Func<double, bool> skip = null)
        {
            Use(w); Do(2, () =>
            {
                var r = w.r; int d0 = w.wt, d1 = d0 + B(deep), lo = gy + B(high), hi = Min(top + V(6, 3, 1, 1), lo + (int)(B(deep) * 0.8)), th = V(8, 4, 2, 1), tk = V(5, 3, 1, 1), ov = V(8, 4, 2, 1), run = V(4, 2, 1, 1); bool On0(double s) => skip == null || !skip(s / r.Len); r.Each(d0, d1 + ov, (x, z, k, s) => { if (!On0(s)) return; int kk = (k - d0) / run * run, y = hi - (hi - lo) * kk / (d1 - d0); g.Box(x, y - tk, z, x + 1, y, z + 1, R2 != 0 && Hash01((int)(s / V(6, 3, 2, 2)), k / run, 5) < 0.16 ? R2 : R); if (k >= d1 - th && k < d1) g.Box(x, gy, z, x + 1, y - tk, z + 1, wood ? L : S); if (k < d1 - th && k >= d0 && Q < 2 && inside) g.Box(x, gy, z, x + 1, gy + 1, z + 1, P); });
                var q = r.Grow(-d1); int po = V(6, 3, 1, 1), oo = V(2, 1, 1, 0), y1 = lo - tk; double one = B(1.6); int cnt = Max(8, (int)Round(q.Len / one)); r.Each(d1 - th, d1 + oo, (x, z, k, s) => { if (!On0(s)) return; double u = s / r.Len * cnt, f = u - Floor(u), wide = r.Len / cnt * (1 - 2 * PI * d1 / r.Len); int i = (int)Floor(u) % cnt; if (wood && (f * wide < po || Q < 3 && (k >= d1 - 1))) { bool post = f * wide < po; if (post) g.Box(x, gy, z, x + 1, y1, z + 1, W2); else { g.Box(x, gy, z, x + 1, gy + po, z + 1, W2); g.Box(x, y1 - po, z, x + 1, y1, z + 1, W2); } if (post) return; } if (k >= d1) return; bool door = i % 6 == 2, win0 = i % 6 != 2 && (i & 1) == 0; double g0 = f * wide, a0 = po + V(3, 2, 0, 0), b0 = wide - V(3, 2, 0, 0); if (g0 < a0 || g0 > b0) return; if (door) g.Box(x, gy, z, x + 1, gy + Min(B(2), y1 - gy - po), z + 1, k == d1 - th || k < d1 - V(3, 2, 1, 1) ? W : (byte)0); else if (win0) { g.Box(x, gy + B(1), z, x + 1, gy + B(1.9), z + 1, k < d1 - V(3, 2, 1, 1) ? G : (byte)0); } });
            });
        }
        // ---- openings, turrets, points: light versions of what the kits mason and civic have, with the same names ----
        sealed class Row { public int head = 2, lights = 1, pic, cols = 2, rows = 2, frame = 1, hood; public double wide = 1.2, high = 2.2, sill = 0.9; public bool shut, cross, open; public Row With(Action<Row> f) { var r = (Row)MemberwiseClone(); f(r); return r; } }
        byte Sash, Shut, Back, Mate; bool open; double tall = 1; int th0;
        int[] Outs(string f, string h, string q, string m) => Array.ConvertAll((Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m).ToCharArray(), c => c - '0');
        static int Mid(int n, int k, int i) { if (i > k - 1 - i) return 2 * n - Mid(n, k, k - 1 - i); return i == k - 1 - i ? n : (int)Round((2 * i + 1) * n / (double)k); }
        static int Edge(int n, int k, int i) => 2 * i > k ? n - Edge(n, k, k - i) : 2 * i == k ? n / 2 : (int)Round(i * n / (double)k);
        void Window(Pen w, int cx2, int y, int gap, Row k, int th, bool odd = false)
        {
            int lim = gap > 0 ? Max(1, gap - V(10, 5, 2, 1)) : 9999, n = Min(lim, Max(V(5, 3, 1, 1), (int)Round(k.wide * U))); if (((n ^ cx2) & 1) == 1) n += n > 1 && (n > k.wide * U || n >= lim) ? -1 : 1; double r = n / 2.0, ev = (n & 1) == 0 ? 0.5 : 0; int head = k.head, high = Max(V(6, 3, 2, 1), (int)Round(k.high * U)), lights = Q > 2 ? 1 : Clamp((n + V(2, 1, 1, 1)) / V(9, 5, 3, 9), 1, k.lights); if (Q > 2 && n < 3) head = 0; int up = Rise(head, r, ev); if (up > high * 0.7) { if (head > 2) head = n > 3 ? 2 : 0; up = Rise(head, r, ev); }
            var o = new Win { r = r, head = head, h = Max(1, high - up), back = Max(0, Min(V(6, 3, 1, 1), th - V(2, 1, 1, 1))), glass = V(2, 1, 1, 1), G = G, B = Sash, M = T, T = T, T2 = S, S = T, lights = lights, kind = lights > 1 ? k.pic : 0, mull = Q == 0 ? 2 : 1.1, sill = V(3, 2, 1, 0), so = V(3, 2, 1, 0), sw = V(3, 2, 1, 0) }; bool room = gap <= 0 || n + V(8, 4, 2, 2) <= gap; if (Q < 2) { o.frame = 1; if (lights == 1 && k.cols > 1 && n > V(11, 6, 0, 0)) o.cols = k.cols; if (k.rows > 0) o.rows = Max(V(5, 4, 0, 0), (high + k.rows) / (k.rows + 1)); }
            o.step = !room || k.frame == 0 ? new int[0] : k.frame == 2 ? Q == 0 ? new[] { 4, 4, 2, -1, -1 } : Q == 1 ? new[] { 2, -1 } : Q == 2 ? new[] { 0 } : new int[0] : Q == 0 ? new[] { -1, -1, -2 } : Q == 1 ? new[] { -1, -1 } : Q == 2 && n > 2 ? new[] { 0 } : new int[0]; if (Q == 2 && lights > 1 && n < 14) o.Whole(k.pic > 0 && head > 1 ? 1 : 0); if (k.frame == 4 && Q < 2) o.wedge = 11; if (k.open) { o.inside = (u, yy) => 0; o.sill = 0; } else if (k.cross && Q < 3 && lights > 1) { var pic = o.Copy(); int ty = (int)(o.h * 0.6), tt = V(2, 1, 1, 1); o.inside = (u, yy) => yy >= ty && yy < ty + tt ? 3 : pic.In(u, yy); } Put(w, cx2, y, o, th);
            if (k.shut) { int w2 = n + 2 * o.step.Length, sw = Min(Max(1, n / 2), gap > 0 ? (gap - w2) / 2 : 99); if (sw > 0) foreach (int x0 in new[] { (cx2 - w2) / 2 - sw, (cx2 + w2) / 2 }) { w.Box(x0, y, -V(2, 1, 1, 1), x0 + sw, y + o.h, 0, Shut); if (Q < 2) for (int i = 0; i < sw; i++) for (int yy = 0; yy < o.h; yy++) if (((i + yy) / V(4, 2, 1, 1) & 1) == 0) w.Set(x0 + i, y + yy, -V(2, 1, 1, 1), C2); } }
        }
        void Niche(Pen w, int cx2, int y, double wide, int high, byte back, int deep, bool ring = true) { int n = Max(1, (int)Round(wide * U)); if (((n ^ cx2) & 1) == 1) n++; var o = new Win { r = n / 2.0, head = win > 5 ? 2 : 3, back = deep, glass = 1, G = back, T = T, step = ring && Q < 2 ? new[] { -1 } : new int[0], inside = (u, v) => 1 }; o.h = Max(1, high - Rise(o.head, o.r, (n & 1) == 0 ? 0.5 : 0)); Put(w, cx2, y, o, deep + 1); }
        void Pier(Pen w, int n, int x, int y0, int y1, int kind, bool figure = true) { int wide = V(14, 7, 3, 2), a0 = Clamp(x - wide / 2, 0, n - wide), o = kind == 5 ? V(18, 9, 4, 2) : V(4, 2, 1, 1); if (y1 - y0 < U) return; if (kind == 5) { for (int d = 0; d < o; d++) w.Box(a0, low, -d - 1, a0 + wide, y1 - B(0.4) - d * V(24, 12, 6, 3) / o - (d > o / 2 ? (y1 - y0) * 2 / 5 : 0), -d, S); return; } w.Box(x < wide ? -o : a0, y0, -o, x > n - wide ? n + o : a0 + wide, y1, 0, T == S ? S2 : S); }
        void Door(Pen w, int cx2, int y, int wide, int doorH, int head, int style, int th, int frame = 1, bool light = true, bool key = false) { double r = wide / 2.0; var o = new Win { r = r, h = Max(1, doorH - Rise(head, r, (wide & 1) == 0 ? 0.5 : 0)), head = head, back = V(6, 3, 1, 1), glass = V(3, 2, 1, 1), T = T, T2 = S, G = W2, wedge = Q < 2 && head > 0 ? 9 : 0, step = Q == 0 ? new[] { 0, -1, -1, -2 } : Q == 1 ? new[] { -1, -1 } : Q == 2 ? new[] { 0 } : new int[0], inside = (u, v) => open ? 0 : 1 }; Put(w, cx2, y, o, th); }
        void Ballat(int cx2, int cz2, int y, double r, byte c) { int n = Max(1, (int)Round(2 * r)); for (int i = 0; i < n; i++) { double v = i + 0.5 - r, k = Sqrt(Max(0, r * r - v * v)); int a = (int)Round(cx2 / 2.0 - k), b = (int)Round(cz2 / 2.0 - k); g.Box(a, y + i, b, cx2 - a, y + i + 1, cz2 - b, c); } }
        void Tip(double cx, double cz, int y, double least, double big = 1)
        {
            int a2 = (int)Round(2 * cx), b2 = (int)Round(2 * cz), p = V(2, 1, 1, 1), x = (int)Floor((a2 - p) / 2.0), z = (int)Floor((b2 - p) / 2.0); if (Q > 1) { byte c = g.Get(x, y - 1, z); int up = Q == 2 ? 3 : 2; g.Box(x, y, z, x + 1, y + up, z + 1, c != 0 ? c : K); if (sign == 0) { g.Box(x, y + up, z, x + 1, y + up + 2, z + 1, B0); if (Q == 2) g.Box(x - 1, y + up, z, x + 2, y + up + 1, z + 1, B0); } return; }
            Ballat(a2, b2, y - V(3, 2, 0, 0), V(3, 2, 0, 0), B0); y += V(2, 1, 0, 0); int h = (int)Round(V(20, 10, 0, 0) * big), arm = V(5, 3, 0, 0); g.Box(x, y, z, x + p, y + h, z + p, B0); if (sign == 0) g.Box(x - arm, y + h * 3 / 5, z, x + p + arm, y + h * 3 / 5 + p, z + p, B0); else if (sign == 1) for (int i = 0; i < V(12, 6, 0, 0); i++) g.Box(x + p + i, y + h - V(9, 5, 0, 0) + i / 3, z, x + p + i + 1, y + h - i / 3, z + p, B0);
        }
        void Domed(double cx, double cz, int y, double r, int sides, double high, int style)
        {
            int h = (int)(r * 1.08 * high); if (style == 1) { h = (int)(r * 2.4 * high); Cap(g, cx, cz, y, h, sides, yy => { double k = (yy + 0.5) / h, q = k < 0.34 ? 0.76 + 0.36 * Sin(k / 0.34 * PI / 2) : k < 0.72 ? 0.56 + 0.56 * Cos((k - 0.34) / 0.38 * PI * 0.72) : 0.2 * Pow((1 - k) / 0.28, 1.2); return Max(1, r * (k >= 0.34 && k < 0.72 ? Max(q, 0.2) : q)); }, V(5, 3, 2, 1), K); Tip(cx, cz, y + h, 1); return; }
            Cap(g, cx, cz, y, h, sides, yy => Max(1, r * (high > 1.9 ? Pow(Max(0, 1 - (yy + 0.5) / h), 0.62) * (1 + 0.3 * Sin(PI * Min(1, (yy + 0.5) / h * 1.25))) : Max(0.06, Sqrt(Max(0, 1 - Sq(yy / (double)h)))))), V(6, 3, 2, 1), K, sides > 0 && style != 3 ? T : (byte)0, V(1.6, 1, 0.5, 0.4)); if (style == 0) { double lr = Max(V(5, 3, 2, 1), Round(r * 0.24)); int lh = (int)(lr * 2); Drum(g, cx, cz, y + h - 1, y + h + lh, lr, 0, 0, T); Cap(g, cx, cz, y + h + lh, (int)(lr * 1.2) + 1, 0, yy => Max(1, (lr + V(2, 1, 1, 0)) * Sqrt(Max(0, 1 - Sq(yy / (lr * 1.2 + 1))))), 2, K); y += lh + (int)(lr * 1.2) + 1; } Tip(cx, cz, y + h, 1, 0.8);
        }
        double V(double f, double h, double q, double m) => Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m;
        void Turret(double cx, double cz, double r, int sides, int y0, int y1, bool hangs, int top, Row k, int[] levels, byte wall, byte cover, Func<double, bool> free = null)
        {
            int foot = hangs ? (int)(r * 1.2) : 0; for (int i = 0; i < foot; i++) { double q = r * Sqrt((i + 1.0) / foot); if (Q == 0) q = Round(q / 2) * 2; Drum(g, cx, cz, y0 + i, y0 + i + 1, Max(1, Min(r, q)), 0, sides, i > foot - V(4, 3, 2, 2) ? T : wall); } int yb = y0 + foot; if (hangs) Drum(g, cx, cz, yb, yb + V(4, 2, 1, 1), r + V(2, 1, 0, 0), 0, sides, T); Drum(g, cx, cz, yb, y1, r, 0, sides, wall); if (r > V(14, 8, 5, 4)) Drum(g, cx, cz, yb + V(4, 2, 1, 1), y1, r - V(6, 3, 2, 1), 0, sides, 0);
            foreach (int y in levels) if (y > yb + V(8, 4, 2, 1) && y < y1 - V(8, 4, 2, 1)) Drum(g, cx, cz, y - V(3, 2, 1, 1), y, r + V(2, 1, 1, 0), V(5, 3, 2, 1), sides, T); Drum(g, cx, cz, y1 - V(5, 3, 1, 1), y1, r + V(3, 2, 1, 1), 0, sides, T);
            if (k != null && r > V(9, 5, 3, 2)) { int m = r > V(20, 11, 6, 9) || sides > 0 ? 8 : 4; for (int i = -1; i < levels.Length; i++) { int a0 = Max(i < 0 ? yb : levels[i], yb), b0 = Min(i + 1 < levels.Length ? levels[i + 1] : y1, y1), high = Min(B(k.high), b0 - a0 - V(20, 10, 4, 2)); if (high < V(8, 4, 2, 1)) continue; for (int s = 0; s < m; s++) { double an = s * 2 * PI / m; if (free != null && !free(an)) continue; int n = Max(1, (int)Round(k.wide * U)); if (((n ^ (int)Round(2 * cx)) & 1) == 1 && (s & 1) == 0) n = Max(1, n - 1); double wr = n / 2.0; int hd = n < 3 ? 0 : k.head; var o = new Win { r = wr, head = hd, h = Max(1, high - Rise(hd, wr, (n & 1) == 0 ? 0.5 : 0)), back = r <= V(14, 8, 5, 4) ? 1 : V(4, 2, 1, 1), glass = 1, G = G, B = Sash, M = T, T = T, T2 = S, S = T, step = Q == 0 ? new[] { -1, -1 } : Q == 1 ? new[] { -1 } : new int[0] }; if (k.open) o.inside = (u, yy) => 0; PutRound(g, cx, cz, r, sides, an, a0 + V(10, 5, 2, 1), o, V(6, 3, 2, 1)); } } }
            byte was = K; K = cover; if (top == 3)
            {
                double o = r + V(3, 2, 1, 1); Drum(g, cx, cz, y1, y1 + V(12, 6, 2, 1), o, V(6, 3, 1, 1), sides, S); int m = Max(4, (int)Round(2 * PI * o / V(22, 11, 5, 3)) / 2 * 2), e = (int)o + 2; for (int x = (int)cx - e; x <= cx + e; x++) for (int z = (int)cz - e; z <= cz + e; z++) { double dx = x + 0.5 - cx, dz = z + 0.5 - cz, d = Off(dx, dz, sides); if (d > o || d <= o - V(6, 3, 1, 1)) continue; double f = (Atan2(dx, dz) / (2 * PI) + 1) * m + 0.25; if (f - Floor(f) < 0.58) g.Box(x, y1 + V(12, 6, 2, 1), z, x + 1, y1 + V(26, 13, 4, 2), z + 1, S); }
            }
            else if (top == 1 || top == 6) Domed(cx, cz, y1, r * 1.04, sides, tall, top == 1 ? 1 : 2); else { int h = (int)(r * (top == 5 ? 4.6 : 2.7) * tall), run = V(4, 2, 1, 1); double o = r + V(5, 3, 1, 1), least = Abs(cx - Floor(cx)) < 0.1 ? 1 : 0.5; Drum(g, cx, cz, y1, y1 + 1, o, 0, sides, cover); Cap(g, cx, cz, y1, h, sides, yy => Max(least, o * (1 - yy / run * run / (double)h)), V(5, 3, 2, 1), cover); Tip(cx, cz, y1 + h, least, 0.8); } K = was;
        }
        void Topped(int x0, int z0, int n, int y, int k, bool facing)
        {
            int run = V(4, 2, 1, 1), x1 = x0 + n, z1 = z0 + n; var lift = Rows(1.45 * tall, run); if (!facing) Roof(g, x0 + th0, z0 - over, x1 - th0, z1 + over, y, true, lift, V(5, 3, 2, 1), R); else Roof(g, x0 - over, z0 + th0, x1 + over, z1 - th0, y, false, lift, V(5, 3, 2, 1), R); var up = Gable(1, n, lift(n / 2 - 1 + over) + V(10, 5, 2, 1), Max(3, n / V(24, 12, 6, 3) / 2 + 1)); for (int s = facing ? 0 : 1; s < 4; s += 2) { var w = Face(g, x0, z0, x1, z1, s); Raise(w, up, y, 0, th0, S, T, V(4, 2, 1, 1), V(2, 1, 0, 0), true); if (Q < 3) for (int i = -1; i < 2; i++) { int c2 = n + 2 * i * (n / 4), lid = up[Clamp(c2 / 2 + i * n / 12, 0, n - 1)] - V(16, 8, 3, 1); if (lid > V(20, 10, 4, 0)) Niche(w, c2, y + V(8, 4, 1, 1), n / 9.0 / U, lid, L, V(4, 2, 1, 1), Q == 0); } }
        }
        void Dormer(Pen w, int cx2, int wide, int wallH, int from, int yb, int eaves, Func<int, int> lift, int kind, Row k, byte wall, byte cover, int rowsOf = 1, double steep = 1.2)
        {
            int half = wide / 2, a0 = cx2 / 2, ct = V(4, 2, 1, 1), o = V(3, 2, 1, 1), th = V(4, 2, 1, 1), y0 = yb + lift(from + eaves) - 1; double pk = kind == 7 ? 2.1 : steep; for (int z = from - o; z < from + B(12); z++) { int rb = yb + lift(z + eaves); if (rb > y0 + wallH + (int)((half + o) * pk) + th) break; for (int x = -half - o; x < half + o; x++) { int d = x < 0 ? -x - 1 : x, tp = y0 + wallH + (int)((half + o - d) * pk); bool front = z >= from && z < from + ct, cheek = d < half && d >= half - ct; if (d < half && z >= from) { if (front || cheek) w.Box(a0 + x, Max(y0 - V(4, 2, 1, 1), rb - V(8, 4, 2, 1)), z, a0 + x + 1, tp, z + 1, wall); else w.Box(a0 + x, rb - 1, z, a0 + x + 1, tp, z + 1, 0); } if (tp + th > rb) w.Box(a0 + x, Max(tp - (kind == 7 ? 1 : 0), rb - 1), z, a0 + x + 1, tp + th, z + 1, cover); } } if (k != null) Window(w.At(0, 0, from), 2 * a0, y0 + V(5, 3, 1, 1), wide, k, ct);
        }
        void Floors(int x0, int z0, int x1, int z1, int[] y, bool stairs, int posts, bool last = false)
        {
            int th = V(4, 2, 1, 1), sw = Max(1, B(1.5)), rise = V(8, 4, 2, 1), run = rise, bw2 = V(6, 3, 1, 1); for (int i = 1; i < y.Length; i++)
            {
                g.Box(x0, y[i] - th, z0, x1, y[i], z1, W); for (int s = 0; s < 4; s++) { var f = Face(g, x0, z0, x1, z1, s); for (int c = 0; c < (s % 2 == 0 ? x1 - x0 : z1 - z0); c++) { int d = 0; while (d < 2 * U && f.Get(c, y[i] - 1, -1 - d) == 0) d++; if (d > 0 && d < 2 * U) f.Box(c, y[i] - th, -d, c + 1, y[i], 0, W); } } int m = Max(1, (x1 - x0) / B(2)); for (int k = 1; k < m; k++) { int x = x0 + Edge(x1 - x0, m, k); g.Box(x - bw2 / 2, y[i] - th - bw2, z0, x - bw2 / 2 + bw2, y[i] - th, z1, W2); }
                for (int k = 1; k < posts; k++) { int x = x0 + Edge(x1 - x0, posts, k), z = (z0 + z1) / 2, p = V(6, 3, 1, 1), hh = y[i] - th - V(12, 6, 2, 1); g.Box(x0, hh, z - p, x1, y[i] - th, z + p, W2); g.Box(x - p, y[i - 1], z - p, x + p, hh, z + p, i == 1 ? T : W2); }
            }
            if (stairs) for (int i = 1; i < y.Length; i++) { int high = y[i] - y[i - 1], n = high / rise, a = x0 + B(1); if (a + n * run > x1 - B(1) || i == y.Length - 1 && !last) continue; g.Box(a, y[i] - th - V(12, 6, 2, 1), z1 - sw, a + n * run, y[i], z1, 0); for (int k = 0; k < n; k++) g.Box(a + k * run, y[i - 1] + Max(0, (k - 1) * rise), z1 - sw, a + (k + 1) * run, y[i - 1] + (k + 1) * rise, z1, W2); }
        }
        // ---- inside: only where one can walk in ----
        byte Rd, Au;
        bool Free(Pen w, int x0, int x1, int z0, int z1, int y, int h) { int st = V(4, 2, 1, 1); for (int x = x0; x < x1 + st; x += st) for (int z = z0; z < z1 + st; z += st) { int xx = Min(x, x1 - 1), zz = Min(z, z1 - 1); if (w.Get(xx, y - 1, zz) == 0) return false; for (int i = 1; i < h; i += st) if (w.Get(xx, y + i, zz) != 0) return false; } return true; }
        void Furnish(int x0, int z0, int x1, int z1, int[] ys, int use)
        {
            int n = ys.Length - 1; if (use == 2) { Prayer(x0, z0, x1, z1, ys[0]); return; } int posts = z1 - z0 > B(8) || x1 - x0 > B(12) ? Max(2, (x1 - x0) / B(5)) : 0; Floors(x0, z0, x1, z1, ys, x1 - x0 > B(6), posts); if (use == 1) Feast(x0, z0, x1, z1, ys[0], ys[1]);
            for (int i = 0; i < n; i++) Along0(x0, z0, x1, z1, ys[i], ys[i + 1], use == 1 && i == 0 ? "HRFR" : i == 0 ? "HFSFC" : i % 2 == 1 ? "DCSDT" : "DTCDR", i);
        }
        void Along0(int x0, int z0, int x1, int z1, int y, int yt, string set, int i) { int m = i * 3 + seed; for (int s = 0; s < 4; s++) { var w = Face(g, x0, z0, x1, z1, s); int len = s % 2 == 0 ? x1 - x0 : z1 - z0; for (int c = B(1.5); c < len - B(1.2); c += B(2.5)) One(w, c, y, yt - y, set[m++ % set.Length]); } }
        void One(Pen w, int c, int y, int h, char k)
        {
            int p = V(2, 1, 1, 1), d = B(k == 'D' ? 2.2 : k == 'T' ? 1.9 : k == 'H' ? 0.8 : 0.6), hw = B(k == 'T' || k == 'H' ? 1 : k == 'C' ? 0.6 : 0.8), hh = B(k == 'H' ? 2.5 : k == 'S' || k == 'R' ? 2 : 1.1); if (!Free(w, c - hw, c + hw, 0, d + B(0.4), y, hh)) return; if (k == 'H' || k == 'S' || k == 'R') foreach (double q in new[] { 0.6, 1.4 }) foreach (int e in new[] { -hw + 1, 0, hw - 1 }) { byte b = w.Get(c + e, y + B(q), -1); if (b == 0 || b == G) return; }
            switch (k)
            {
                case 'H': { w.Box(c - hw, y, 0, c + hw, y + B(1.3), d, S2); w.Box(c - B(0.65), y + p, 0, c + B(0.65), y + B(0.95), d, 0); w.Box(c - B(0.65), y, 0, c + B(0.65), y + p, d + B(0.3), T); w.Box(c - hw - p, y + B(1.15), 0, c + hw + p, y + B(1.3), d + p, T); w.Box(c - B(0.4), y + p, B(0.1), c + B(0.4), y + p * 2, B(0.4), W2); w.Box(c - B(0.25), y + p * 2, B(0.15), c + B(0.2), y + p * 2 + V(5, 3, 1, 1), B(0.35), Mat(g, "RedGlass")); w.Box(c - B(0.1), y + p * 2, B(0.2), c + B(0.1), y + p * 2 + V(8, 4, 1, 1), B(0.3), Mat(g, "YellowGlass")); for (int i = 0; y + B(1.3) + i < y + h - V(4, 2, 1, 1); i++) { int e = Min(hw - B(0.4), i / 3), f = Min(d - B(0.3), i / 4); w.Box(c - hw + e, y + B(1.3) + i, 0, c + hw - e, y + B(1.3) + i + 1, d - f, S2); } break; }
                case 'D': { int bh = V(7, 4, 1, 1); w.Box(c - hw, y, 0, c + hw, y + bh, d, W2); w.Box(c - hw + p, y + bh, p, c + hw - p, y + bh + p, d - p, C2); w.Box(c - hw, y + bh, B(0.7), c + hw, y + bh + p + (Q == 0 ? 1 : 0), d, Rd); foreach (int x in new[] { c - hw, c + hw - p }) foreach (int z in new[] { 0, d - p }) w.Box(x, y, z, x + p, y + B(1.9), z + p, W2); if (h > B(2.4)) { w.Box(c - hw, y + B(1.9), 0, c + hw, y + B(1.9) + p, d, Rd); w.Box(c - hw, y + B(1.7), 0, c + hw, y + B(1.9), p, Rd); } break; }
                case 'C': w.Box(c - hw, y, p, c + hw, y + V(10, 5, 1, 1), d, W); w.Box(c - hw, y + V(8, 4, 1, 1), p - 1, c + hw, y + V(12, 6, 2, 1), d + 1, W2); w.Box(c - p, y + V(6, 3, 1, 1), d, c + p, y + V(10, 5, 1, 1), d + 1, B0); break;
                case 'S': foreach (int x in new[] { c - hw, c + hw - p }) w.Box(x, y, 0, x + p, y + hh, d, W2); for (int i = 0; i < 4; i++) { int yy = y + p + i * (hh - p) / 4; w.Box(c - hw, yy, 0, c + hw, yy + p, d, W); for (int x = c - hw + 2 * p; x < c + hw - 2 * p; x += V(5, 3, 1, 1)) if (Hash01(x, i, seed) < 0.7) w.Box(x, yy + p, p, x + V(3, 2, 1, 1), yy + p + V(4, 2, 1, 1), p + V(3, 2, 1, 1), Hash01(x, i, 5) < 0.5 ? T : Hash01(x, i, 6) < 0.5 ? Rd : Au); } break;
                case 'F': for (int i = 0; i < 2; i++) { int x = c + (i == 0 ? -1 : 1) * V(7, 4, 1, 1), z = V(8, 4, 1, 1), r = V(6, 3, 1, 1), bh = V(15, 8, 2, 1); Drum(w, x, z, y, y + bh, r, 0, 0, W); Drum(w, x, z, y + bh / 4, y + bh / 4 + p, r + 0.6, 0, 0, B0); Drum(w, x, z, y + bh * 3 / 4, y + bh * 3 / 4 + p, r + 0.6, 0, 0, B0); } break;
                case 'R': foreach (double q in new[] { 0.5, 1.5 }) w.Box(c - hw, y + B(q), 0, c + hw, y + B(q) + p, V(4, 2, 1, 1), W2); for (int x = c - hw + p; x < c + hw - p; x += V(5, 3, 1, 1)) { int i = (x - c + hw) / V(5, 3, 1, 1); int t0 = i % 3 == 2 ? B(1.3) : B(1.9); w.Box(x, y, p, x + 1, y + t0, p + 1, i % 3 == 2 ? B0 : W); w.Box(x - (Q == 0 ? 1 : 0), y + t0 - V(6, 3, 1, 1), p, x + (Q == 0 ? 2 : 1), y + t0 - 1, p + 1, B0); } break;
                case 'T': { int z = B(1.1); Tisch(w, c - hw + p, c + hw - p, z - V(6, 3, 1, 1), z + V(6, 3, 1, 1), y); w.Box(c - V(5, 3, 1, 1), y, B(0.15), c + V(5, 3, 1, 1), y + V(8, 4, 1, 1), B(0.55), W2); w.Box(c - V(5, 3, 1, 1), y, B(0.15), c + V(5, 3, 1, 1), y + V(17, 9, 2, 1), B(0.15) + p, W2); break; }
            }
        }
        void Tisch(Pen w, int x0, int x1, int z0, int z1, int y) { int p = V(2, 1, 1, 1), h = V(14, 7, 2, 1); w.Box(x0, y + h - p, z0, x1, y + h, z1, W); bool ax = x1 - x0 > z1 - z0; int len = ax ? x1 - x0 : z1 - z0, m = Max(2, len / B(2) + 1); for (int i = 0; i < m; i++) { int e = Spread(m, len - 2 * p, p, i) + p; if (ax) w.Box(x0 + e, y, z0 + p, x0 + e + p, y + h - p, z1 - p, W2); else w.Box(x0 + p, y, z0 + e, x1 - p, y + h - p, z0 + e + p, W2); } for (int e = B(0.6); e < len - B(0.4); e += B(0.9)) { int xx = ax ? x0 + e : (x0 + x1) / 2, zz = ax ? (z0 + z1) / 2 : z0 + e; double q = Hash01(e, y, seed); w.Box(xx - p, y + h, zz - p, xx + p, y + h + (q < 0.5 ? V(4, 2, 1, 1) : 1), zz + p, q < 0.3 ? Au : q < 0.6 ? T : B0); } }
        void Feast(int x0, int z0, int x1, int z1, int y, int yt)
        {
            bool ax = x1 - x0 >= z1 - z0; var w = ax ? g.At(x1, 0, z0, 3) : g.At(x0, 0, z1, 2); int wide = ax ? z1 - z0 : x1 - x0, len = ax ? x1 - x0 : z1 - z0; w = ax ? g.At(x1, 0, z0, 3, false) : g.At(x1, 0, z1, 2, false); int c = wide / 2, p = V(2, 1, 1, 1), st = V(6, 3, 1, 1), b = V(9, 5, 1, 1), dz = B(2.4); void Bx(int a0, int ya, int c0, int a1, int yb, int c1, byte m) => w.Box(a0, ya, c0, a1, yb, c1, m);
            if (Free(w, c - B(1.4), c + B(1.4), 0, dz, y, B(2.4))) { Bx(c - B(1.8), y, 0, c + B(1.8), y + st, dz, W2); int s = y + st; Bx(c - b, s, B(0.3), c + b, s + V(8, 4, 1, 1), B(1.2), W); Bx(c - b, s, B(0.3), c + b, s + B(1.7), B(0.3) + p, W); foreach (int x in new[] { c - b, c + b - p }) Bx(x, s, B(0.3), x + p, s + V(13, 7, 2, 1), B(1.2), W2); Bx(c - b + p, s + V(8, 4, 1, 1), B(0.3) + p, c + b - p, s + V(9, 5, 2, 1), B(1.2), Rd); Bx(c - p, s + B(1.7), B(0.3), c + p, s + B(1.9), B(0.3) + p, Au); if (yt - s > B(3)) { Bx(c - B(0.9), s + B(0.2), 0, c + B(0.9), s + B(2.8), 1, Rd); Bx(c - B(1), s + B(2.7), 0, c + B(1), s + B(2.9), B(0.9), Rd); } }
            foreach (int e in wide > B(6) ? new[] { -1, 1 } : new[] { 0 }) { int xc = c + e * (int)(wide * 0.2), tw = V(8, 4, 1, 1), z0b = dz + B(1), z1b = len - B(1.6); while (z1b - z0b > B(2) && !Free(w, xc - tw - B(0.7), xc + tw + B(0.7), z0b, z1b, y, B(1.5))) { z0b += B(0.5); z1b -= B(0.5); } if (z1b - z0b <= B(2)) continue; Tisch(w, xc - tw, xc + tw, z0b, z1b, y); foreach (int s in new[] { -1, 1 }) { int bx = xc + s * (tw + B(0.4)), bw = V(3, 2, 1, 1), bh = V(8, 4, 1, 1); Bx(bx - bw, y + bh - p, z0b, bx + bw, y + bh, z1b, W); for (int z = z0b + p; z < z1b; z += B(1.8)) Bx(bx - bw + 1, y, z, bx + bw - 1, y + bh - p, z + p, W2); } }
            for (int z = B(4); z < len - B(2); z += B(5)) Light(w, c, z, y, yt);
        }
        void Light(Pen w, int cx, int cz, int y, int yt) { int i = B(2.4); if (w.Get(cx, y + i, cz) != 0) return; int up = 0; while (up < B(14) && w.Get(cx, y + i + up, cz) == 0) up++; if (up == B(14) || up < U / 2) return; w.Box(cx, y + i, cz, cx + V(1, 1, 1, 1), y + i + up, cz + 1, B0); double r = B(0.8); int p = V(2, 1, 1, 1); Drum(w, cx, cz, y + i, y + i + p, r, p, 0, B0); w.Box(cx - (int)r, y + i, cz, cx + (int)r, y + i + p, cz + p, B0); w.Box(cx, y + i, cz - (int)r, cx + p, y + i + p, cz + (int)r, B0); for (int s = 0; s < 8; s++) { int x = (int)Floor(cx + Sin(s * PI / 4) * (r - 1)), z = (int)Floor(cz + Cos(s * PI / 4) * (r - 1)); w.Box(x, y + i + p, z, x + p, y + i + p + V(4, 2, 1, 1), z + p, Mat(g, "YellowGlass")); } }
        void Prayer(int x0, int z0, int x1, int z1, int y)
        {
            bool ax = x1 - x0 > z1 - z0; int len = ax ? x1 - x0 : z1 - z0, wide = ax ? z1 - z0 : x1 - x0, p = V(2, 1, 1, 1), h = V(16, 8, 2, 1), bh = V(8, 4, 1, 1); foreach (int s in ax ? new[] { 1, 3 } : new[] { 0, 2 }) { var w = Face(g, x0, z0, x1, z1, s); if (!Free(w, wide / 2 - B(1), wide / 2 + B(1), B(0.4), B(1.3), y, B(1.6)) || w.Get(wide / 2, y + 1, -1) == 0 && w.Get(wide / 2, y + 1, -B(0.6)) == 0 && w.Get(wide / 2, y - 1, -B(2)) == 0) continue; int c = wide / 2; w.Box(c - B(1), y, B(0.4), c + B(1), y + h, B(1.1), T); w.Box(c - B(1.05), y + h, B(0.35), c + B(1.05), y + h + p, B(1.15), C2); w.Box(c - p / 2, y + h + p, B(0.6), c - p / 2 + p, y + h + B(0.9), B(0.6) + p, Au); w.Box(c - B(0.25), y + h + B(0.6), B(0.6), c + B(0.25), y + h + B(0.6) + p, B(0.6) + p, Au); for (int z = B(2.6); z < len - B(1.4); z += B(1.2)) foreach (int e in new[] { -1, 1 }) { int a0 = e < 0 ? c - wide / 2 + B(0.4) : c + B(0.5), a1 = e < 0 ? c - B(0.5) : c + wide / 2 - B(0.4); if (a1 - a0 < U || !Free(w, a0, a1, z, z + B(0.5), y, U)) continue; w.Box(a0, y + bh - p, z, a1, y + bh, z + B(0.4), W); w.Box(a0, y, z + B(0.4), a1, y + V(15, 8, 1, 1), z + B(0.4) + p, W); foreach (int x in new[] { a0, a1 - p }) w.Box(x, y, z, x + p, y + bh, z + B(0.4), W2); } return; }
        }
        readonly Dictionary<(int, int), int> earth = new();
        int Cell(int x) => (int)Floor(x / (double)V(4, 2, 1, 1));
        int Low(int x, int z) => earth.TryGetValue((Cell(x), Cell(z)), out int e) ? Max(e, base0) : base0;
        void Ruins(double k)
        {
            var s = home.S; if (!s.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1)) return; int c = V(4, 2, 1, 1), nx = (x1 - x0) / c + 1, nz = (z1 - z0) / c + 1, ny = y1 - y0 + 1; var most = new int[nx, nz]; s.Visit((x, y, z, m) => { int i = (x - x0) / c, j = (z - z0) / c; if (y > most[i, j]) most[i, j] = y; }); var cut = new int[nx, nz]; int r = Max(1, B(1.5) / c); 
            for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { int h = 0; for (int p = -r; p <= r; p += r) for (int q = -r; q <= r; q += r) if (i + p >= 0 && j + q >= 0 && i + p < nx && j + q < nz) h = Max(h, most[i + p, j + q]); int low0 = Low(x0 + i * c, z0 + j * c) + B(1); double u = i * c / (double)U, v = j * c / (double)U, f = Wave(u / 7, v / 7, 71) * 0.8 + Wave(u / 2.2, v / 2.2, 72) * 0.2, lim = 1.02 - k * 0.85, e = Wave(u / 0.7, v / 0.7, 73); cut[i, j] = f < lim ? 99999 : h - (int)((h - low0) * Min(0.95, 0.12 + (f - lim) * 2.4 + e * 0.12)); }
            var drop = new List<(int, int, int)>(); s.Visit((x, y, z, m) => { if (y <= Low(x, z) + V(6, 3, 1, 1)) return; int i = (x - x0) / c, j = (z - z0) / c; bool roof = m == R || m == R2; if (y >= cut[i, j] || roof && Wave(x / (double)B(1.9) + 40, z / (double)B(1.9) + y / (double)B(2.6) + 40, 74) > 1.05 - k * 0.75) drop.Add((x, y, z)); }); foreach (var (x, y, z) in drop) s.Set(x, y, z, 0);
            // what does not reach the ground falls
            int mx = x1 - x0 + 1, mz = z1 - z0 + 1; if ((long)mx * ny * mz > int.MaxValue) return; var solid = new System.Collections.BitArray(mx * ny * mz); s.Visit((x, y, z, m) => solid[((x - x0) * ny + y - y0) * mz + z - z0] = true); var seen = new System.Collections.BitArray(solid.Length); var go = new Stack<int>(); void Go(int i) { if (solid[i] && !seen[i]) { seen[i] = true; go.Push(i); } } for (int x = 0; x < mx; x++) for (int z = 0; z < mz; z++) Go(x * ny * mz + z);
            while (go.Count > 0) { int i = go.Pop(), z = i % mz, y = i / mz % ny, x = i / mz / ny; if (z > 0) Go(i - 1); if (z < mz - 1) Go(i + 1); if (y > 0) Go(i - mz); if (y < ny - 1) Go(i + mz); if (x > 0) Go(i - ny * mz); if (x < mx - 1) Go(i + ny * mz); } drop.Clear(); s.Visit((x, y, z, m) => { if (!seen[((x - x0) * ny + y - y0) * mz + z - z0]) drop.Add((x, y, z)); }); foreach (var (x, y, z) in drop) s.Set(x, y, z, 0);
            // rubble round what has fallen
            int n = (int)(k * nx * c / U * 1.6); for (int i = 0; i < n; i++) { int ci = (int)(Hash01(i, seed, 81) * nx), cj = (int)(Hash01(i, seed, 82) * nz); if (cut[ci, cj] == 99999) continue; int hx = x0 + ci * c, hz = z0 + cj * c, y = Min(cut[ci, cj] - 1, y1); while (y > 0 && s.Get(hx, y - 1, hz) == 0) y--; if (y > Low(hx, hz) + B(9)) continue; double rr = B(0.6 + Hash01(i, seed, 83) * 1.1); for (int x = (int)-rr; x <= rr; x++) for (int z = (int)-rr; z <= rr; z++) { double d = Sqrt(x * x + z * z) / rr; if (d > 1) continue; int up = (int)Round(rr * 0.7 * (1 - d) * (0.5 + 0.9 * Hash01((hx + x) / c, (hz + z) / c, 4))); byte b = Hash01((hx + x) / c, (hz + z) / c, 6) < 0.6 ? S : S2; for (int e = 0; e < up; e++) if (s.Get(hx + x, y + e, hz + z) == 0 && s.Get(hx + x, y + e - 1, hz + z) != 0) s.Set(hx + x, y + e, hz + z, b); } }
        }
        void Kiosk(double cx, double cz, int y, double q, double steep, byte cover)
        {
            int pl = V(4, 2, 1, 1), h = B(2.1), p = V(4, 2, 1, 1), e = V(3, 2, 1, 1); Drum(g, cx, cz, y, y + pl, q + V(2, 1, 0, 0), 0, 8, T); int m = Q > 1 ? 4 : 8; for (int i = 0; i < m; i++) { double an = (i + 0.5) * 2 * PI / m, rr = (q - p / 2.0) * (m == 4 ? 1.1 : 1); int px = (int)Round(cx + Sin(an) * rr - p / 2.0), pz = (int)Round(cz - Cos(an) * rr - p / 2.0); g.Box(px, y + pl, pz, px + p, y + h, pz + p, T); }
            if (Q < 2) Drum(g, cx, cz, y + h - V(5, 3, 0, 0), y + h, q, V(4, 2, 0, 0), 8, T); Drum(g, cx, cz, y + h, y + h + e, q + V(7, 4, 1, 1), 0, 8, T); byte was = K; K = cover; Domed(cx, cz, y + h + e, q, 0, steep, 2); K = was;
        }
        void Sobor(Yard w, double x, double z, int n, double high, byte wall, byte domes)
        {
            Use(w); int nv = n * U, x0 = X(x) - nv / 2, z0 = X(z) - nv / 2, y1 = gy + (int)Round(high * highK) * U; feet.Add((x0 + nv / 2.0, z0 + nv / 2.0, nv * 0.6, gy)); Do(2, () =>
            {
                double cx = x0 + nv / 2.0, cz = z0 + nv / 2.0; int s0 = sign, bay = nv / 3, th = Wall0; sign = 0; var r = Box0(x0, z0, x0 + nv, z0 + nv); r.Fill(g, gy, y1 + B(4), 0, 9999, 0); foreach (int i in new[] { -1, 0, 1 }) { double ar = bay * 0.46; int ah = (int)((y1 - gy) * (i == 0 ? 0.74 : 0.64)); byte was = K; K = domes; Drum(g, cx + i * bay, z0 + nv, gy, gy + ah, ar, 0, 0, wall); Drum(g, cx + i * bay, z0 + nv, gy + ah - V(4, 2, 1, 1), gy + ah, ar + V(2, 1, 1, 0), 0, 0, T); Domed(cx + i * bay, z0 + nv, gy + ah, ar, 0, 0.7, 2); K = was; }
                r.Fill(g, gy, y1 + B(1), 0, 9999, 0); r.Fill(g, low, y1, 0, th, wall); Fill(r, low, gy + V(12, 6, 2, 1), -V(3, 2, 1, 0), 0, T); r.Fill(g, y1 - V(4, 2, 1, 1), y1, 0, 9999, wall); double hr = bay / 2.0; int pw = V(9, 5, 2, 1), o = V(3, 2, 1, 1);
                for (int s = 0; s < 4; s++) { var f = Face(g, x0, z0, x0 + nv, z0 + nv, s); for (int i = 0; i < 4; i++) f.Box(Clamp(Edge(nv, 3, i) - pw / 2, 0, nv - pw), gy, -o, Clamp(Edge(nv, 3, i) - pw / 2, 0, nv - pw) + pw, y1, 0, wall); for (int i = 0; i < 3; i++) { int a0 = Edge(nv, 3, i), a1 = Edge(nv, 3, i + 1); for (int xx = a0; xx < a1; xx++) { double u = xx + 0.5 - (a0 + a1) / 2.0; int h = (int)Round(Sqrt(Max(0, hr * hr - u * u)) * 0.9); f.Box(xx, y1 - V(2, 1, 0, 0), -o, xx + 1, y1 + h, V(8, 4, 2, 1), wall); f.Box(xx, y1 + h, -o - V(1, 1, 0, 0), xx + 1, y1 + h + V(3, 2, 1, 1), nv / 2, domes == Au ? R : domes); } int c2 = Mid(nv, 3, i); if (s == 0 && i == 1) Door(f, c2, gy, Max(2, B(1.4)), B(2.3), 2, 0, th, 1, false); else if (s != 2) Niche(f, c2, gy + B(1.6), 0.5, B(high * 0.42), G, V(4, 2, 1, 1), Q < 2); if (s != 2) f.Box(a0, gy + (y1 - gy) * 45 / 100, -V(2, 1, 0, 0), a1, gy + (y1 - gy) * 45 / 100 + V(4, 2, 1, 1), 1, T); } }
                int yd = y1 + (int)(hr * 0.9); r.Fill(g, y1, yd, V(8, 4, 2, 1), 9999, wall); void Dom(double dx, double dz, double rr, double h) => Turret(Round(cx + dx), Round(cz + dz), Max(V(14, 7, 3, 1.5), Round(rr)), 0, yd - V(4, 2, 1, 1), yd + B(h), false, 1, Q < 3 ? new Row { head = 2, wide = 0.3, high = h * 0.6, sill = 0 } : null, new int[0], wall, domes); double q = nv * 0.31; foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Dom(a * q, b * q, nv * 0.115, 1.6); Dom(0, 0, nv * 0.175, 2.6); sign = s0;
            });
        }
        bool wellAt;
        void Things()
        {
            byte hay = Mat(g, "Hay"); int n0 = 0; foreach (var w in yards)
            {
                n0++; if (w.wet || w.r == null) continue; double x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9; foreach (double v in w.px) { x0 = Min(x0, v); x1 = Max(x1, v); } foreach (double v in w.pz) { z0 = Min(z0, v); z1 = Max(z1, v); } int most = Clamp((int)((x1 - x0) * (z1 - z0) / (95.0 * U * U)), 2, 10), done = 0, y = w.gy == 0 && ground == 2 ? V(2, 1, 1, 1) : w.gy, s = Max(1, U / 4);
                for (int i = 0; i < 120 && done < most; i++)
                {
                    int x = (int)Floor((x0 + Hash01(i, n0, seed + 31) * (x1 - x0)) / U) * U, z = (int)Floor((z0 + Hash01(i, n0, seed + 32) * (z1 - z0)) / U) * U; if (w.r.Out(x, z) > -(w.wt + B(2))) continue; bool free = true; foreach (var (q, gy0) in axes) if (gy0 == w.gy) for (int d = 0; d < 10 && free; d++) { Main(q, way / 2, B(d), out int mx, out int mz); free = Sqrt(Sq(x - mx) + Sq(z - mz)) > way / 2 + B(1.7); } foreach (var f in feet) free &= Sqrt(Sq(x - f.x) + Sq(z - f.z)) > f.r + B(1.6); int e = B(1.6); for (int a = -e; a <= e && free; a += s) for (int b = -e; b <= e && free; b += s) { if (y > 0 && g.Get(x + a, y - 1, z + b) == 0) free = false; for (int c = 0; c < B(3) && free; c += s) free = g.Get(x + a, y + c, z + b) == 0; } if (!free) continue;
                    done++; if (!wellAt && Q < 3) { wellAt = true; Brunnen(x, z, y); continue; } Ding(g.At(x, y, z, (int)(Hash01(i, 5, seed) * 4)), (int)(Hash01(done, n0, seed + 33) * 6), hay);
                }
            }
        }
        void Ding(Pen p, int what, byte hay)
        {
            int q = V(2, 1, 1, 1); void Disc(int z0, int z1, double cx, double cy, double r, byte c) { for (int x = (int)Floor(cx - r); x <= cx + r; x++) for (int y = (int)Floor(cy - r); y <= cy + r; y++) if (Sq(x + 0.5 - cx) + Sq(y + 0.5 - cy) <= r * r + 0.1) p.Box(x, y, z0, x + 1, y + 1, z1, c); }
            switch (what)
            {
                case 0: { int h = V(15, 8, 3, 2), r = V(6, 3, 1, 1), d = V(8, 4, 2, 1); foreach (var (x, z, lie) in new[] { (-d, 0, false), (d, d / 2, false), (0, -d - r / 2, true) }) if (!lie) { Drum(p, x, z, 0, h, r + 0.4, 0, 0, W); if (Q < 2) foreach (int y in new[] { h / 5, h * 7 / 10 }) Drum(p, x, z, y, y + q, r + 1, 0, 0, B0); } else for (int i = 0; i < h; i++) for (int a = -r; a < r; a++) for (int b = 0; b < 2 * r; b++) if (Sq(a + 0.5) + Sq(b + 0.5 - r) <= r * r + 0.3) p.Set(x - h / 2 + i, b, z + a, Q < 2 && (i / q == 1 || i / q == h / q - 2) ? B0 : W); break; }
                case 1: { int a = V(14, 7, 3, 2); foreach (var (x, y, z) in new[] { (-a - q, 0, -a / 2), (0, 0, -a / 2), (-a / 2 - q, a, -a / 2) }) { p.Box(x, y, z, x + a, y + a, z + a, W2); if (Q < 2) for (int s = 0; s < 4; s++) Face(p, x, z, x + a, z + a, s).Box(q, y + q, 0, a - q, y + a - q, 1, W); else if (Q == 2) p.Box(x + 1, y, z, x + 2, y + a, z + a, W); } break; }
                case 2: { int l = V(20, 10, 5, 2), h = V(12, 6, 3, 1), d = V(12, 6, 3, 2); foreach (var (x, y, z) in new[] { (-l / 2, 0, -d), (-l / 2 + q, 0, 0), (-l / 2 + q, h, -d / 2) }) { p.Box(x, y, z, x + l, y + h, z + d, hay); if (Q < 2) foreach (int e in new[] { l / 4, l * 3 / 4 }) Shell(p, x + e, z - 0, x + e + 1, z + d, y, y + h, 1, W2); } break; }
                case 3: { int l = V(30, 15, 7, 3), d = V(18, 9, 4, 2), y = V(10, 5, 2, 1), r = V(9, 5, 2, 1); p.Box(-l / 2, y, -d / 2, l / 2, y + q, d - d / 2, W); for (int s = 0; s < 2; s++) { int z = s == 0 ? -d / 2 : d - d / 2 - q; p.Box(-l / 2, y, z, l / 2, y + V(9, 5, 2, 1), z + q, W); Disc(s == 0 ? -d / 2 - V(3, 2, 1, 0) : d - d / 2, s == 0 ? -d / 2 : d - d / 2 + V(3, 2, 1, 0), 0, r, r, W2); p.Box(l / 2, y, z + (s == 0 ? q : -q), l / 2 + V(14, 7, 3, 1), y + q, z + q + (s == 0 ? q : -q), W2); if (Q < 3) p.Box(l / 2 + V(11, 5, 2, 0), 0, z + (s == 0 ? q : -q), l / 2 + V(11, 5, 2, 0) + q, y, z + q + (s == 0 ? q : -q), W2); } p.Box(-q / 2, r - q / 2, -d / 2, q - q / 2, r + q, d - d / 2, W2); if (Q < 3) p.Box(-l / 2 + q, y + q, -d / 2 + q, l / 4, y + V(8, 4, 2, 1), d - d / 2 - q, hay); break; }
                case 4: { double r = V(10, 5, 2, 1); int y = V(18, 9, 4, 2), t = V(4, 2, 1, 1); foreach (int x in new[] { (int)-r + q, (int)r - 2 * q }) p.Box(x, 0, 0, x + q, y + (int)r / 2, q, W2); if (Q < 2) p.Box(-q / 2, 0, V(8, 4, 1, 1), q, y, V(8, 4, 1, 1) + q, W2); Disc(-t, 0, 0, y, r, hay); if (Q < 3) { Disc(-t - (Q == 0 ? 1 : 0), Q == 0 ? -t : -t + 1, 0, y, r * 0.7, L); Disc(-t - (Q == 0 ? 1 : 0), Q == 0 ? -t : -t + 1, 0, y, r * 0.36, C); } if (Q < 2) p.Box(-q / 2, 0, t, q, V(3, 2, 0, 0), V(9, 5, 0, 0), W2); break; }
                default: { int l = V(26, 13, 6, 3), h = V(18, 9, 4, 2); foreach (int x in new[] { -l / 2, l / 2 - q }) { p.Box(x, 0, 0, x + q, h, q, W2); p.Box(x, 0, -V(5, 3, 1, 0), x + q, q, V(7, 4, 1, 1), W2); } p.Box(-l / 2, h - q, 0, l / 2, h, q, W); for (int x = -l / 2 + V(4, 2, 1, 1); x < l / 2 - q; x += V(5, 3, 2, 2)) { p.Box(x, 0, -1, x + 1, h + V(10, 5, 2, 1), 0, W); p.Box(x, h + V(10, 5, 2, 1), -1, x + 1, h + V(14, 7, 3, 2), 0, B0); } break; }
            }
        }
    }
}
