using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CutawayHouseGenerator : IShapeGenerator
{
    public string Name => "CutawayHouse";
    public string DisplayName => Lang.L("House with rooms inside", "Дом с комнатами внутри");
    public string Description => Lang.L(
        "A whole house like a doll's house: storeys of furnished rooms with stairs or a lift, a cellar in the ground, an attic, a roof with chimneys or a terrace. A family house, flats over shops, a hotel, an office, a school, a hospital, a shopping centre, a castle and more. The front is left out so that everything is seen, or it is closed with a real façade.",
        "Целый дом, как кукольный: этажи обставленных комнат с лестницей или лифтом, подвал в земле, чердак, крыша с трубами или террасой. Семейный дом, квартиры над магазинами, отель, офис, школа, больница, торговый центр, замок и другие. Передняя стена снята, чтобы всё было видно, или закрыта настоящим фасадом.");

    // id, names, rooms of the ground floor, of the middle floors, of the top, of the cellar (a letter before a name: h home, c café, s shop, p public), outer walls, their colour, the roof, its colour
    static readonly string[] Houses = {
        "Family|Family house|Семейный дом|hLiving,hKitchen,hDining|hBedroom,hKids,hBathroom,hStudy,hNursery|hAttic,hGames,hCraft|hGarage,sLaundry,cWineBar,hSauna|boards a9b8a4|Gable 6e4a3a",
        "Log|Log house|Дом из брёвен|hKitchen,hLiving,cPub|hBedroom,hKids,hStudy,hBathroom|hAttic,hCraft|cWineBar,hSauna|log a87f52|Gable 4a5a44",
        "Shops|Flats over shops|Квартиры над магазинами|cCoffee,sFlowers,cBakery,sBooks,sClothes|hLiving,hBedroom,hKitchen,hStudio,hKids|hCraft,hAttic,hStudy|cWineBar,sLaundry|brick 96523f|Mansard 484a50",
        "Hotel|Hotel|Отель|pReception,cRestaurant,cPub|pHotel,pHotel,hBathroom,pHotel|pSpa,cClub,pGym|sLaundry,cWineBar|plain e9dcc0|Mansard 3f4a5c",
        "Office|Office house|Офисный дом|pReception,cCoffee,pBank,pPost|pOffice,pMeeting,pServer,pLab|pOffice,pGym,cCoffee|pServer,hGarage|sheet 8fa3b0|Flat 6d747d",
        "School|School|Школа|pClass,cCanteen,hLibrary|pClass,pLab,pClass,hLibrary|pGym,hCraft,pClass|pServer,hGarage|brick b98a5a|Flat 6d747d",
        "Hospital|Hospital|Больница|pWaiting,sPharmacy,pLab|pWard,pWard,pLab,pWard|cCanteen,pOffice,pMeeting|sLaundry,pServer|plain e6ece8|Flat 8fb8b0",
        "Mall|Shopping centre|Торговый центр|sGrocery,sClothes,cIceCream,sToys|sElectronics,sShoes,sBooks,sJewellery,sSport|cBurgers,pCinema,pArcade,cCanteen|hGarage,pServer|sheet d8d4ca|Flat 6d747d",
        "Fun|House of games|Дом развлечений|pArcade,cDiner,pBilliards|pCinema,hGames,pBoxing,cParty|cClub,pRadio,pGym|cWineBar,pGym|brick 5a4a78|Flat 484a50",
        "Food|House of cafés|Дом кафе|cPizzeria,cBakery,cIceCream|cOriental,cSushi,cDiner,cCoffee|cRestaurant,cClub,cTeahouse|cWineBar,cPub|plain e6c9a8|Mansard 7d221f",
        "Mansion|Mansion|Особняк|pReception,hDining,hLiving|hLibrary,hBedroom,hStudy,sGallery,pBilliards|hNursery,hCraft,hAttic|hCinema,cWineBar,hSauna|stone b9a98c|Mansard 3f4a5c",
        "Castle|Castle|Замок|pThrone,cPub,hDining|hLibrary,hBedroom,pMuseum,hStudy|hAttic,sTailor|cWineBar,hSauna|stone 9a958a|Battlement 7a756a",
        "OldTown|Old town house|Старый городской дом|cPub,cBakery,sAntiques|hBedroom,sTailor,hStudy,hKitchen|hAttic,hCraft|cWineBar,hSauna|timber eadfc8|Gable a4523a",
        "Japan|Japanese house|Японский дом|cIzakaya,cSushi,cTeahouse|cTeahouse,hBedroom,hBathroom,cTeahouse|cTeahouse,hStudy|hSauna,cWineBar|timber f2ead6|Gable 3a4550",
        "Any|Everything mixed|Всё вперемешку|||||brick a9785a|Mansard 484a50" };
    static readonly string[] Roofs = { "Auto|As fits the house|Как подходит дому", "Gable|Gable|Двускатная", "Mansard|Mansard|Мансардная", "Flat|Flat, a terrace|Плоская с террасой", "Battlement|Battlements|Зубцы", "None|None|Нет" };
    static string RoomLine(string id)
    {
        string[] list = id[0] == 'h' ? HomeLines : id[0] == 'c' ? CafeLines : id[0] == 's' ? ShopLines : PublicLines; return Array.Find(list, s => s.StartsWith(id.Substring(1) + "|", StringComparison.Ordinal)) ?? HomeLines[0];
    }
    static string[] ListOf(char c) => c == 's' ? ShopThings : c == 'c' ? SeatThings : c == 'a' ? ApplianceThings : c == 'h' ? HomeThings : c == 'x' ? BoxThings : c == 'y' ? ToyThings : c == 'g' ? GymThings : c == 'b' ? BathThings : null;

    public ShapeParameter[] Parameters => new[]
    {
        Menu("kind", "House", "Дом", Houses), Slider("floors", "Storeys", "Этажи", 2, 1, 12), Slider("rooms", "Rooms on a storey", "Комнат на этаже", 2, 1, 6), Slider("size", "Size, % (100: as in life)", "Размер, % (100: как в жизни)", 50, 15, 150),
        Slider("width", "Width of a room, blocks of life size", "Ширина комнаты, блоков в натуре", 7, 4, 12), Slider("depth", "Depth, blocks of life size", "Глубина, блоков в натуре", 5, 3, 10), Menu("tall", "Height of a storey", "Высота этажа", new[] { "48|3 blocks|3 блока", "64|4 blocks|4 блока", "80|5 blocks|5 блоков" }),
        Menu("front", "Front wall", "Передняя стена", new[] { "Open|Left out|Снята", "Closed|A façade|Фасад" }), Menu("between", "Between the storeys", "Между этажами", new[] { "Stairs|Stairs|Лестница", "Lift|Lift|Лифт", "None|Nothing|Ничего" }), Slider("cellar", "Cellars", "Подвальных этажей", 1, 0, 3), Menu("roof", "Roof", "Крыша", Roofs), Check("attic", "Rooms under the roof", "Комнаты под крышей", true),
        Menu("ground", "Ground", "Земля", new[] { "Grass|Grass|Трава", "Pavement|Pavement|Тротуар", "Snow|Snow|Снег", "None|None|Нет" }, 3), Menu("outside", "Walls outside", "Стены снаружи", OutMenu), Menu("outcolour", "Colour outside", "Цвет снаружи", Paints), Menu("roofcolour", "Colour of the roof", "Цвет крыши", Paints), Menu("accent", "Curtains and rugs", "Шторы и ковры", Paints),
        Check("small", "Small things on the tables", "Мелочи на столах", true), Check("glass", "Glass in the windows", "Стёкла в окнах", true), Check("few", "Fewer colours", "Меньше цветов", false), Slider("seed", "Variant", "Вариант", 1, 1, 99)
    };
    static string[] OutMenu { get { var o = new string[OutKinds.Length + 1]; o[0] = "Auto|As it is|Как есть"; OutKinds.CopyTo(o, 1); return o; } }

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var g = new Pen(); g.Near[0] = a.On("few") ? 70 : 24; double u = a["size"] / 100.0; int seed = a["seed"], n = a["rooms"], floors = a["floors"], cellar = a["cellar"]; var f = Houses[a["kind"]].Split('|'); int V(double v) => Max(1, (int)Floor(v * u + 0.5));
        var ow = f[7].Split(' '); var rf = f[8].Split(' '); string outside = a["outside"] > 0 ? OutKinds[a["outside"] - 1].Split('|')[0] : ow[0], roof = a["roof"] > 0 ? Roofs[a["roof"]].Split('|')[0] : rf[0]; int outRgb = PaintOf(a, "outcolour"), roofRgb = PaintOf(a, "roofcolour"); if (outRgb < 0) outRgb = a["outside"] > 0 && ow[0] != outside ? OutColours[a["outside"] - 1] : Hex(ow[1]); if (roofRgb < 0) roofRgb = Hex(rf[1]);
        bool open = a["front"] == 0; string link = a["between"] == 0 ? "Stairs" : a["between"] == 1 ? "Lift" : ""; if (floors + cellar < 2 && !(a.On("attic") && roof == "Mansard")) link = ""; uint dice = (uint)(seed * 7919 + 31); int Next(int m) { dice = dice * 1103515245 + 12345; return m < 1 ? 0 : (int)((dice >> 16) % (uint)m); }
        int t = Max(2, V(2)), high = V(new[] { 46, 62, 78 }[a["tall"]]), storey = high + t, deep = V(a["depth"] * 16 - 4), shaft = link == "Stairs" ? V(40) / 2 * 2 : link == "Lift" ? V(28) / 2 * 2 : 0, rooms = V(a["width"] * 16) / 2 * 2 * n; // everything here in voxels
        int whole = rooms + (n - 1) * t + (shaft > 0 ? shaft + t : 0), left = whole / 2; int at = n / 2; if (link == "Stairs" && n == 1) at = 0; // the rooms before the shaft, from the left of who looks at the house
        GeneratorTools.CheckVoxelBudget((long)whole * t * (deep * (floors + cellar + 1L) + (floors + cellar) * (long)storey)); // far too big: say so before drawing
        // the rooms of every storey
        var used = new Dictionary<string, int>(); string Pick(string list, int i) { var q = list.Length > 0 ? list.Split(',') : null; if (q == null) { var all = new List<string>(); foreach (var s in HomeLines) all.Add("h" + s.Split('|')[0]); foreach (var s in CafeLines) all.Add("c" + s.Split('|')[0]); foreach (var s in ShopLines) all.Add("s" + s.Split('|')[0]); foreach (var s in PublicLines) all.Add("p" + s.Split('|')[0]); q = all.ToArray(); i = Next(1000); } int k = (i + seed - 1) % q.Length; string best = q[k]; for (int j = 0; j < q.Length; j++) { string c = q[(k + j) % q.Length]; if ((used.TryGetValue(c, out int was) ? was : 0) < (used.TryGetValue(best, out int b) ? b : 0)) best = c; } used[best] = (used.TryGetValue(best, out int m) ? m : 0) + 1; return best; }
        var h = new Hand(g, u); int under = roof == "Mansard" && a.On("attic") ? 1 : 0, all0 = floors + under;
        for (int s = -cellar; s < all0; s++)
        {
            bool top = s >= floors; int inset = top ? V(12) : 0, wide = whole - 2 * inset, free = wide - (n - 1) * t - (shaft > 0 ? shaft + t : 0), y = s * storey, x = whole / 2 - inset; // x runs from the left of who looks, that is from plus to minus
            string list = s < 0 ? f[6] : top || s == floors - 1 && floors > 2 && under == 0 && roof != "Gable" ? f[5] : s == 0 ? f[3] : f[4]; var w = new int[n]; int rest = free; for (int i = 0; i < n; i++) { w[i] = i == n - 1 ? rest : (free / n + (n > 1 ? (Next(5) - 2) * V(6) : 0)) / 2 * 2; rest -= w[i]; }
            for (int i = 0, k = 0; i <= n; i++)
            {
                if (i == at && shaft > 0) { Shaft(h, g, u, link, x - shaft, x, y, t, high, deep, s > -cellar, s < all0 - 1, i > 0, i < n, outside, outRgb, open, seed + s, a.On("glass"), s == 0); if (!open && s >= 0 && !top) Entrance(h.At((x - shaft / 2) / u, y / u, 0), g, (shaft + 2 * t) / u, high / u, t / u, s, outside, outRgb, PaintOf(a, "accent"), a.On("glass")); x -= shaft + t; }
                if (i == n) break; bool l = i > 0 || at == 0 && shaft > 0, r = i < n - 1 || at == n && shaft > 0; if (s < 0) { }
                string id = Pick(list, i), line = RoomLine(id); var look = new Look { Storey = true, OutKind = s < 0 ? "plain" : outside, Outside = s < 0 ? 0x8d8478 : outRgb, InnerLeft = l || s < 0 || top, InnerRight = r || s < 0 || top, NoBack = s < 0 || top, Doors = (l ? "L" : "") + (r ? "R" : ""), Accent = PaintOf(a, "accent"), Glass = a.On("glass"), Small = a.On("small") };
                DrawRoom(h.At((x - w[i] / 2) / u, y / u, 0), line, (w[i] + 2 * t) / u, (deep + t) / u, high / u, look, seed + s * 7 + i * 13); if (!open && s >= 0 && !top) Facade(h.At((x - w[i] / 2) / u, y / u, 0), g, line, id, (w[i] + 2 * t) / u, high / u, t / u, s, look, seed + s + i, s == 0 && shaft == 0 && i == 0);
                x -= w[i] + t; k++;
            }
        }
        int roofAt = floors * storey; Cover(h, g, u, roof, roofRgb, outside, outRgb, whole, deep, t, high, storey, roofAt, open, under > 0, a.On("attic"), f[5], seed, a.On("glass"), Next(100));
        Earth(g, u, new[] { "Grass", "Pavement", "Snow", "" }[a["ground"]], whole, deep, t, cellar * storey + (cellar > 0 ? t : 0), open);
        // the cut faces of the walls and floors
        if (open) { byte cut = g.C(0xe9e2d3); int y0 = -cellar * storey - t, y1 = roofAt; for (int s = -cellar; s <= floors; s++) for (int x = -whole / 2 - t; x < whole / 2 + t; x++) for (int y = s * storey - t; y < s * storey; y++) if (g.Get(x, y, 0) != 0) g.Set(x, y, 0, cut); for (int y = y0; y < y1; y++) foreach (int x0 in new[] { -whole / 2 - t, whole / 2 }) for (int x = x0; x < x0 + t; x++) if (g.Get(x, y, 0) != 0) g.Set(x, y, 0, cut); }
        Join(g.S, Max(1, (int)Ceiling(u))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
    }

    /// <summary>Stairs or a lift in a shaft from x0 to x1 (voxels) on the storey with its floor at y.</summary>
    static void Shaft(Hand h, Pen g, double u, string kind, int x0, int x1, int y, int t, int high, int deep, bool below, bool above, bool left, bool right, string outside, int outRgb, bool open, int seed, bool glass, bool ground)
    {
        int V(double v) => Max(1, (int)Floor(v * u + 0.5)); byte wall = g.C(0xe9e2d3), low = g.C(0x9fb0a4), rail = g.C(0x5f3d26), step = g.C(0xc99a62), dark = g.C(0x8f6a42), white = g.C(0xf2efe8), iron = g.C(0x6d747d), steel = g.C(0xc3c6ca); int w = x1 - x0, storey = high + t; bool lift = kind == "Lift"; if (lift) { wall = g.C(0x8d9096); low = g.C(0x7a7d84); }
        // the walls: the back one, and those at the sides if there is no room behind
        for (int j = 0; j < high; j++) { double yy = (j + 0.5) / u; for (int x = x0 - t; x < x1 + t; x++) { bool end = x < x0 || x >= x1; if (!end || x < x0 && !right || x >= x1 && !left) g.Set(x, y + j, deep, end ? g.C(OutAt(outside, outRgb, -(x + 0.5) / u, yy, seed)) : yy < 16 ? low : wall); if (!end || x < x0 && !right || x >= x1 && !left) g.Box(x, y + j, deep + 1, x + 1, y + j + 1, deep + t, g.C(y < 0 ? 0x8d8478 : OutAt(outside, outRgb, -(x + 0.5) / u, yy, seed))); } for (int z = 0; z < deep; z++) foreach (int side in new[] { 0, 1 }) if (side == 0 ? !left : !right) { g.Set(side == 0 ? x1 : x0 - 1, y + j, z, yy < 16 ? low : wall); if (side == 0) g.Box(x1 + 1, y + j, z, x1 + t, y + j + 1, z + 1, g.C(y < 0 ? 0x8d8478 : OutAt(outside, outRgb, (z + 0.5) / u, yy, seed))); else g.Box(x0 - t, y + j, z, x0 - 1, y + j + 1, z + 1, g.C(y < 0 ? 0x8d8478 : OutAt(outside, outRgb, (z + 0.5) / u, yy, seed))); } }
        int front = V(14), back = V(15), mid = (x0 + x1) / 2; if (lift)
        {
            if (!below) g.Box(x0 - t, y - t, 0, x1 + t, y, deep + t, iron); else { g.Box(x0 - t, y - t, 0, x1 + t, y, V(8), g.C(0xd8d4ca)); g.Box(x0 - t, y - t, deep, x1 + t, y, deep + t, wall); }
            foreach (int x in new[] { x0, x1 - V(2) }) g.Box(x, y - (below ? t : 0), deep / 2, x + V(2), y + storey - (above ? 0 : t), deep / 2 + V(2), steel); g.Box(mid - V(1), y - (below ? t : 0), deep / 2, mid + V(1), y + storey - (above ? 0 : t), deep / 2 + V(1), g.C(0x26262a));
            if (ground) { int z0 = V(6), z1 = deep - V(6), hi = V(38); g.Box(x0 + 1, y, z0, x1 - 1, y + hi, z1, g.C(0xc99a62)); g.Box(x0 + 1 + V(2), y + V(2), z0, x1 - 1 - V(2), y + hi - V(2), z1 - V(2), 0); g.Box(x0 + 1, y, z0, x1 - 1, y + V(2), z1, g.C(0x7d221f)); g.Box(x0 + 1 + V(4), y + V(14), z1 - V(3), x1 - 1 - V(4), y + V(32), z1 - V(2), g.C(0xa9d3df)); g.Box(x0 + 1 + V(4), y + hi - V(3), z0 + V(3), x1 - 1 - V(4), y + hi - V(2), z1 - V(4), g.C(0xffe9a0)); g.Box(x0 + 1 + V(2), y + V(14), z0 + V(6), x0 + 1 + V(3), y + V(24), z0 + V(10), steel); foreach (int x in new[] { x0 + 1, x1 - 1 - V(5) }) g.Box(x, y + V(2), z0, x + V(5), y + hi - V(2), z0 + 1, steel); g.Box(x0 + 1, y + hi, z0 + V(4), x1 - 1, y + hi + V(3), z1 - V(4), iron); }
            else { g.Box(x0, y + V(16), 0, x1, y + V(17), 1, g.C(0xe9c03f)); g.Box(x0, y + V(8), 0, x1, y + V(9), 1, g.C(0xe9c03f)); }
            return;
        }
        // the floor: the landing in front, a hole behind it if stairs come from below
        for (int x = x0 - t; x < x1 + t; x++) for (int z = 0; z < deep + t; z++) if (!below || z < front || x < x0 || x >= x1 || z >= deep) { if (z >= deep) { for (int j = y - t; j < y; j++) g.Set(x, j, z, g.C(y <= 0 ? 0x8d8478 : OutAt(outside, outRgb, -(x + 0.5) / u, (j + 0.5) / u, seed))); continue; } g.Box(x, y - t, z, x + 1, y - 1, z + 1, white); g.Set(x, y - 1, z, g.C(FloorAt("check", 0xe6d7b4, 0x7a5232, x / u, z / u, 1))); }
        if (below) { int m1 = mid; g.Box(m1 - V(1), y, front - V(1), x1, y + V(1), front, rail); for (int x = m1; x < x1; x += V(4)) g.Box(x, y, front - V(1), x + 1, y + V(13), front, rail); g.Box(m1 - V(1), y + V(13), front - V(1), x1, y + V(14), front, rail); }
        if (above)
        {
            // two flights: up to the landing at the back on the right of who looks, back to the front on the left
            int run = Max(2, deep - front - back), half = storey / 2, thick = Max(2, V(3)), sh = Max(1, V(3)); int Level(int d, int from, int rise) => from + (int)Ceiling((double)rise * d / run / sh) * sh;
            for (int z = front; z < deep - back; z++) { int d = z - front + 1, y1 = Min(half, Level(d, 0, half)), y2 = Min(storey, Level(run - (z - front), half, storey - half)); g.Box(x0, y + Max(0, y1 - sh - thick), z, mid, y + y1 - 1, z + 1, dark); g.Box(x0, y + y1 - 1, z, mid, y + y1, z + 1, step); g.Box(mid, y + Max(half - thick, y2 - sh - thick), z, x1, y + y2 - 1, z + 1, dark); g.Box(mid, y + y2 - 1, z, x1, y + y2, z + 1, step); if ((z - front) % V(5) == 0) g.Box(mid - 1, y + y1, z, mid, y + y1 + V(12), z + 1, rail); g.Box(mid - 1, y + y1 + V(12), z, mid, y + y1 + V(13), z + 1, rail); if (y2 + V(13) < storey + V(13)) { if ((z - front) % V(5) == 0) g.Box(mid, y + y2, z, mid + 1, y + y2 + V(12), z + 1, rail); g.Box(mid, y + y2 + V(12), z, mid + 1, y + y2 + V(13), z + 1, rail); } }
            g.Box(x0, y + half - thick, deep - back, x1, y + half - 1, deep, dark); g.Box(x0, y + half - 1, deep - back, x1, y + half, deep, step);
        }
        // a window over the landing, a lamp, and what stands in a hall
        if (y >= 0) { int wy = y + V(27), wh = Min(V(14), y + high - V(3) - wy), ww = Max(4, V(16)); if (wh > 3) { g.Box(mid - ww / 2 - 1, wy - 1, deep - 1, mid + ww / 2 + 1, wy + wh + 1, deep + t, white); g.Box(mid - ww / 2, wy, deep - 1, mid + ww / 2, wy + wh, deep + t, 0); if (glass) g.Box(mid - ww / 2, wy, deep + t / 2, mid + ww / 2, wy + wh, deep + t / 2 + 1, g.C(0xa9d3df)); g.Box(mid - 1, wy, deep, mid, wy + wh, deep + 1, white); } }
        if (!above) { var q = h.At(mid / u, (y + high) / u - 14, deep / u * 0.45); q.Set('1', 0xcf9f35).Set('2', 0xffe9a0); q.Draw(12, 12, "5 9 5 2 5 2 1;o0 0 0 12 10 12 2;1 4 1 10 1 10 1"); if (!below) { var it = AnyThing("hCoat"); if (it != null) Lay(h.At(mid / u, y / u, deep / u - 10), it); } else { var it = AnyThing("PlantT"); if (it != null) Lay(h.At(x0 / u + 9, y / u, 7), it); } }
    }

    /// <summary>The front of the stairs of a closed house: the entrance, long windows above it.</summary>
    static void Entrance(Hand h, Pen g0, double W, double H, double th, int s, string kind, int rgb, int accent, bool glass)
    {
        var g = h.g; double u = h.u; int t = Max(2, (int)Floor(th * u + 0.5)), X0 = (int)Floor(-W / 2 * u + 0.5), X1 = (int)Floor(W / 2 * u + 0.5), Y1 = (int)Floor(H * u + 0.5); for (int x = X0; x < X1; x++) for (int y = -t; y < Y1; y++) g.Box(x, y, -t, x + 1, y + 1, 0, g.C(OutAt(kind, rgb, (X1 - x - 0.5) / u, (y + 0.5) / u, 1)));
        string N(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture); var q = h.At(0, 0, -th); q.Set3('4', '9', '8', accent >= 0 ? accent : 0x7d221f).Set('5', 0xcf9f35).Set('6', 0xa9d3df); double c = Floor(W / 2); string deep = N(th + 2);
        q.Draw(W, 0, s == 0 ? $"{N(c - 11)} 0 -1 22 38 2 h;{N(c - 9)} 0 -2 18 35 {deep} 0;{N(c - 9)} 0 1 18 35 1 4;{N(c - 6)} 3 0 12 12 1 8;{N(c - 6)} 18 0 12 14 1 6;{N(c + 5)} 15 0 2 2 1 5;{N(c - 13)} 0 -6 26 1 6 g;{N(c - 13)} 39 -7 26 2 8 9;{N(c - 14)} 41 -8 28 1 9 4;{N(c - 15)} 24 -2 2 5 2 Z;{N(c + 13)} 24 -2 2 5 2 Z" : $"{N(c - 8)} 8 -1 16 34 2 h;{N(c - 6)} 10 -1 12 30 {deep} 0;" + (glass ? $"{N(c - 6)} 10 1 12 30 1 6;" : "") + $"{N(c - 1)} 10 0 2 30 1 h;{N(c - 6)} 20 0 12 1 1 h;{N(c - 6)} 30 0 12 1 1 h;{N(c - 9)} 7 -3 18 1 3 h;0 -2 -1 {N(W)} 2 1 h");
    }
    /// <summary>The front of one room of a closed house: a shop front at the bottom, windows or a balcony higher up.</summary>
    static void Facade(Hand h, Pen g0, string line, string id, double W, double H, double th, int s, Look k, int seed, bool door)
    {
        var g = h.g; double u = h.u; int t = Max(2, (int)Floor(th * u + 0.5)), X0 = (int)Floor(-W / 2 * u + 0.5), X1 = (int)Floor(W / 2 * u + 0.5), Y1 = (int)Floor(H * u + 0.5); for (int x = X0; x < X1; x++) for (int y = -t; y < Y1; y++) g.Box(x, y, -t, x + 1, y + 1, 0, g.C(OutAt(k.OutKind, k.Outside, (X1 - x - 0.5) / u, (y + 0.5) / u, 1)));
        string N(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture); var f = line.Split('|'); var look = new Look { View = "House", Outside = k.Outside, OutKind = k.OutKind, Accent = k.Accent, Glass = k.Glass }; var room = new Room(h, line, W, 20, H, seed) { Thick = th };
        if (s == 0 && id[0] != 'h' && (id[0] != 'p' || id == "pBank" || id == "pPost")) { look.View = "Shop"; Front(h, room, look, W, H, H, seed, f, 0); } else if (door) Front(h, room, look, W, H, H, seed, f, 0);
        else
        {
            var q = h.At(0, 0, -th); int accent = k.Accent >= 0 ? k.Accent : 0x35602f; q.Set3('1', '2', '3', k.Outside).Set3('4', '9', '8', accent).Set('5', 0xcf9f35).Set('6', 0xa9d3df).Set('7', 0x26262a); int n = Max(1, (int)((W - 6) / 40)); bool shut = (W - 6) / n > 38; var o = new System.Text.StringBuilder(); for (int i = 0; i < n; i++) { double c = Floor(3 + (W - 6) * (i + 0.5) / n); if (s > 0 && (i + seed) % 3 == 0) o.Append($"{N(c - 11)} 0 -1 22 38 2 h;{N(c - 9)} 1 -1 18 35 {N(th + 2)} 0;" + (k.Glass ? $"{N(c - 9)} 1 1 18 35 1 6;" : "") + $"{N(c - 1)} 1 0 2 35 1 h;{N(c - 9)} 12 0 18 1 1 h;{N(c - 9)} 25 0 18 1 1 h;{N(c - 15)} -2 -9 30 2 9 h;{N(c - 15)} 0 -9 1 11 1 7>2,0,0*15;{N(c - 15)} 0 -9 1 11 1 7>0,0,2*4;{N(c + 14)} 0 -9 1 11 1 7>0,0,2*4;{N(c - 15)} 11 -9 30 1 1 7;{N(c - 15)} 11 -9 1 1 9 7;{N(c + 14)} 11 -9 1 1 9 7;"); else o.Append(HouseWindow(c - 9, 13, k.Glass, shut, N(th + 2))); }
            o.Append($"0 -2 -1 {N(W)} 2 1 h"); q.Draw(W, 0, o.ToString());
        }
    }

    static void Cover(Hand h, Pen g, double u, string roof, int rgb, string outside, int outRgb, int whole, int deep, int t, int high, int storey, int y0, bool open, bool rooms, bool attic, string list, int seed, bool glass, int dice)
    {
        if (roof == "None") return; int V(double v) => Max(1, (int)Floor(v * u + 0.5)); int X = whole / 2 + t, Z0 = open ? 0 : -t, Z1 = deep + t; byte tile = g.C(rgb), tile2 = g.C(Tint(rgb, 0.82)), tile3 = g.C(Tint(rgb, 1.14)), white = g.C(0xf2efe8); byte Tiles(int along, int up) => up % V(5) == 0 ? tile2 : (along + (up / V(5) & 1) * V(3)) % V(6) == 0 ? tile2 : (along / V(6) * 7 + up / V(5) * 3) % 5 == 0 ? tile3 : tile;
        void Slab() { for (int x = -X; x < X; x++) for (int z = Z0; z < Z1; z++) { if (x < -X + t || x >= X - t || z >= deep || z < 0) { for (int j = y0 - t; j < y0; j++) g.Set(x, j, z, g.C(OutAt(outside, outRgb, (z >= deep || z < 0 ? -(x + 0.5) : z + 0.5) / u, (j + 0.5) / u, seed))); continue; } g.Box(x, y0 - t, z, x + 1, y0 - 1, z + 1, white); g.Set(x, y0 - 1, z, g.C(FloorAt("planks", 0xb98a5a, 0x7a5232, x / u, z / u, 1))); } }
        void Chimney(int x, int z, int y) { int w = V(9), d = V(8), top = y + V(20); byte b1 = g.C(0x96523f), b2 = g.C(0x7a4030), b3 = g.C(0xd8d4ca); for (int j = y - V(14); j < top; j++) g.Box(x, j, z, x + w, j + 1, z + d, j % V(4) == 0 ? b2 : b1); g.Box(x - 1, top, z - 1, x + w + 1, top + V(2), z + d + 1, b3); g.Box(x + V(2), top + V(2), z + V(2), x + w - V(2), top + V(5), z + d - V(2), b1); }
        if (roof == "Gable")
        {
            Slab(); int half = X + V(5), knee = V(13); double rise = Min(0.62, 84.0 * u / half); int thick = Max(2, V(4)); int At(int x) => (int)Floor(knee + (half - Abs(x + 0.5)) * rise); // the underside of the roof
            for (int x = -X; x < X; x++) { int top = At(x); for (int j = 0; j < top; j++) { double yy = (y0 + j + 0.5) / u; byte inn = g.C(WallAt("log", 0xc9a06a, 0xc9a06a, 0x7a5232, x / u, j / u, 9999, 1)), o = g.C(OutAt(outside, outRgb, -(x + 0.5) / u, yy, seed)); g.Set(x, y0 + j, deep, inn); g.Box(x, y0 + j, deep + 1, x + 1, y0 + j + 1, Z1, o); if (!open) { g.Box(x, y0 + j, -t, x + 1, y0 + j + 1, 0, g.C(OutAt(outside, outRgb, -(x + 0.5) / u, yy, seed))); } if (x < -X + t || x >= X - t) g.Box(x, y0 + j, Z0, x + 1, y0 + j + 1, Z1, o); } }
            int over = V(4); for (int x = -half; x < half; x++) { int b = At(x); for (int z = Z0 - (open ? 0 : over); z < Z1 + over; z++) { g.Box(x, y0 + b, z, x + 1, y0 + b + thick - 1, z + 1, tile2); g.Set(x, y0 + b + thick - 1, z, Tiles(z + 400, half - Abs(x) + 3)); } g.Box(x, y0 + b, Z0 - (open ? 0 : over), x + 1, y0 + b + thick, Z0 - (open ? 0 : over) + 1, white); g.Box(x, y0 + b, Z1 + over - 1, x + 1, y0 + b + thick, Z1 + over, white); }
            int ridge = y0 + At(0) + thick; g.Box(-V(2), ridge, Z0 - (open ? 0 : over), V(2), ridge + Max(1, V(2)), Z1 + over, tile2); Chimney(X / 2, deep / 2, y0 + At(X / 2) + thick); if (whole / u > 260) Chimney(-X * 2 / 3, deep / 3, y0 + At(X * 2 / 3) + thick);
            int need = V(40); double edge = half - (need - knee) / rise; if (attic && edge > V(34) && At(0) > need) { var ids = list.Length > 0 ? list.Split(',') : new[] { "hAttic", "hCraft", "hGames" }; string id = ids[(seed - 1) % ids.Length]; int w = (int)Min(edge, whole / 2.0 - t); var line = RoomLine(id); var r = new Room(h.At(0, y0 / u, 0), line, Floor(2 * w / u), Floor(deep / u), Floor(need / u), seed) { InnerLeft = true, InnerRight = true, Doors = "", Thick = t / u, Glass = glass, Hanging = true }; r.Fill(false); int gap = X - t - w; if (gap > V(18)) { string[] some = { "xTrunks", "xCrate", "xCardboard", "xChest", "xSuitcase", "xBarrel" }; for (int i = 0; i < 2; i++) { var it = AnyThing(some[(seed + i * 2) % 6]); Lay(h.At((i == 0 ? 1 : -1) * (w + gap * 0.45) / u, y0 / u, deep / u * 0.6), it); } } }
            else if (At(0) > V(24)) { for (int i = -1; i < 2; i += 2) { var it = AnyThing(i < 0 ? "xTrunks" : "xCrate"); Lay(h.At(i * Max(12, X * 0.25 / u), y0 / u, deep / u * 0.6), it); } }
            if (!open) { int wy = y0 + V(14), r = V(9); byte gl = g.C(0xa9d3df); for (int x = -r - V(2); x < r + V(2); x++) for (int j = -r - V(2); j < r + V(2); j++) { double d = Sqrt(Sq(x + 0.5) + Sq(j + 0.5)); if (d < r) { g.Box(x, wy + r + j, -t, x + 1, wy + r + j + 1, 0, 0); if (glass) g.Set(x, wy + r + j, -1, gl); if (x == 0 || x == -1 || j == 0) g.Set(x, wy + r + j, -t, white); } else if (d < r + V(2)) g.Set(x, wy + r + j, -t - 1, white); } }
            return;
        }
        if (roof == "Mansard")
        {
            int inset = V(12), top = rooms ? storey : V(20), thick = Max(2, V(3)); if (!rooms) Slab(); int In(int j) => (int)Floor(inset * (1 - Sqrt(Max(0, 1 - Sq((double)j / top)))) + (double)j / top * inset * 0.2);
            for (int j = 0; j < top; j++) { int i = In(j), xl = X - i; for (int z = Z0; z < Z1 - (rooms ? 0 : i); z++) foreach (int sx in new[] { -1, 1 }) for (int q = 0; q < (rooms ? Max(thick, inset - i + t - 1) : thick); q++) g.Set(sx > 0 ? xl - 1 - q : -xl + q, y0 + j, z, q == 0 ? Tiles(z + 400, j) : tile2); for (int x = -xl; x < xl; x++) { for (int q = 0; q < thick; q++) if (Z1 - i - 1 - q >= deep + (rooms ? t : 0) || !rooms) g.Set(x, y0 + j, Z1 - i - 1 - q, q == 0 ? Tiles(x + 4000, j) : tile2); if (!open) for (int q = 0; q < thick; q++) g.Set(x, y0 + j, Z0 + i + q, q == 0 ? Tiles(x + 4000, j) : tile2); } }
            int e = In(top - 1), y = y0 + top, eb = rooms ? 0 : e; g.Box(-X + e, y - (rooms ? t : 1), Z0, X - e, y, Z1 - eb, white); g.Box(-X + e - 1, y, Z0, X - e + 1, y + V(2), Z1 - eb + 1, tile2); g.Box(-X + e + V(3), y + V(2), Z0, X - e - V(3), y + V(3), Z1 - eb - V(3), tile); for (int x = -X + e; x < X - e; x += V(4)) g.Box(x, y + V(2), Z1 - eb - 1, x + 1, y + V(6), Z1 - eb, g.C(0x26262a)); g.Box(-X - V(2), y0 - V(2), Z0 - (open ? 0 : V(2)), X + V(2), y0, Z1 + V(2), white); // a cornice under it
            if (!open) { int n = Max(1, (int)(whole / u / 48)); var q = h.At(0, y0 / u, Z0 / u); q.Set('1', 0xf2efe8).Set('2', 0xa9d3df).Set3('4', '9', '8', rgb); string N(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture); for (int i = 0; i < n; i++) { double c = Floor((i + 0.5 - n / 2.0) * whole / u / n); var b = q.At(c, 3, -2); b.Draw(24, 0, "0 0 0 24 26 14 9;2 2 -1 20 22 2 1;4 4 -2 16 18 4 0;" + (glass ? "4 4 1 16 18 1 2;" : "4 4 1 16 18 1 k;") + "11 4 0 2 18 1 1;4 14 0 16 1 1 1;z0 24 -2 24 5 14 8;0 0 -3 24 2 3 1"); } }
            Chimney(X - e - V(20), deep / 2, y + V(3)); Chimney(-X + e + V(10), deep / 2, y + V(3)); return;
        }
        // flat: a parapet or battlements
        Slab(); int ph = V(roof == "Flat" ? 9 : 12); for (int x = -X; x < X; x++) for (int z = Z0; z < Z1; z++) { bool rim = x < -X + t || x >= X - t || z >= deep || !open && z < 0; if (!rim) { if (roof == "Flat") g.Set(x, y0 - 1, z, g.C(FloorAt("tiles", 0xb9b4a8, 0x9a958a, x / u, z / u, 1))); else g.Set(x, y0 - 1, z, g.C(FloorAt("stone", 0x9a958a, 0x7a756a, x / u, z / u, 1))); continue; } int tall = ph; if (roof == "Battlement") { int along = x < -X + t || x >= X - t ? z - Z0 : x + X; tall = along / V(8) % 2 == 0 ? ph + V(9) : ph; } for (int j = 0; j < tall; j++) g.Set(x, y0 + j, z, j >= tall - V(2) ? white : g.C(OutAt(outside, outRgb, (x < -X + t || x >= X - t ? z + 0.5 : -x - 0.5) / u, (y0 + j + 0.5) / u, seed))); }
        string terrace = roof == "Flat" ? "Terrace|||112 80 60|plain b9b4a8|plain b9b4a8 b9b4a8 b9b4a8|B=PalmR,Planter,aSolar,Planter|L=cHammock,Planter|R=cDeckChair,PlantT|M=TBistro&cWicker*2,cLounge|N=3|T=Cocktail,Fruit|P=PalmR,PlantT" : "Top|||112 80 60|plain b9b4a8|plain b9b4a8 b9b4a8 b9b4a8|B=xBarrel,xCrate|M=xChest,xBarrel|N=2"; if (attic || roof == "Flat") { var r = new Room(h.At(0, y0 / u, 0), terrace, Floor(whole / u), Floor(deep / u), 60, seed) { InnerLeft = true, InnerRight = true, Doors = "", Hanging = true }; r.Fill(true); }
        if (roof == "Battlement") foreach (int sx in new[] { -1, 1 }) { int x = sx * (X - V(6)), z = deep / 2; byte pole = g.C(0x5f3d26), red = g.C(0xb5342e), gold = g.C(0xe9c03f); g.Box(x, y0, z, x + V(2), y0 + V(52), z + V(2), pole); g.Box(x, y0 + V(52), z, x + V(2), y0 + V(54), z + V(2), gold); for (int i = 0; i < V(24); i++) for (int j = 0; j < V(14); j++) if (j > i * 0.28 && j < V(14) - i * 0.28) g.Box(x + (sx > 0 ? -1 - i : V(2) + i), y0 + V(36) + j + (int)Floor(Sin(i * 0.4) * u * 1.2), z, x + (sx > 0 ? -i : V(2) + i + 1), y0 + V(36) + j + 1 + (int)Floor(Sin(i * 0.4) * u * 1.2), z + 1, j > V(5) && j < V(9) ? gold : red); }
        if (roof == "Flat") { byte steel = g.C(0x8d9096); int ax = X - V(14); g.Box(ax, y0, deep - V(6), ax + 1, y0 + V(40), deep - V(6) + 1, steel); for (int k = 0; k < 4; k++) { int w = V(8 - k * 1.5); g.Box(ax - w, y0 + V(26 + k * 4), deep - V(6), ax + w + 1, y0 + V(26 + k * 4) + 1, deep - V(6) + 1, steel); } }
    }

    /// <summary>The ground the house stands on; at a cellar it is cut like a cake.</summary>
    static void Earth(Pen g, double u, string kind, int whole, int deep, int t, int down, bool open)
    {
        if (kind.Length == 0) return; int V(double v) => Max(1, (int)Floor(v * u + 0.5)); int m = V(14), X = whole / 2 + t, x0 = -X - m, x1 = X + m, z0 = open ? 0 : -t - m, z1 = deep + t + V(8), low = Max(down + V(5), V(10)); int Rnd(int a, int b, int c) { uint n = (uint)(a * 374761393 + b * 668265263 + c * 1274126177); n = (n ^ n >> 13) * 1274126177u; return (int)((n ^ n >> 16) & 255); }
        int grass = kind == "Snow" ? 0xf2f6fa : kind == "Pavement" ? 0xa9a498 : 0x6a9a4a; for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) for (int y = -low; y < 0; y++)
                {
                    bool house = x >= -X && x < X && z >= (open ? 0 : -t) && z < deep + t; if (house && y >= -Max(down, t)) continue; bool skin = x == x0 || x == x1 - 1 || z == z0 || z == z1 - 1 || y == -low || y == -1 || open && z == 0; if (!skin && !(y == -Max(down, t) - 1 || x == -X - 1 || x == X || z == deep + t || z == -t - 1)) { if (x0 + 2 < x && x < x1 - 3 && z > z0 + 1 && z < z1 - 2 && y < -2 && y > -low + 1) continue; }
                    int d = -y - 1; double wave = Sin(x * 0.11 / Max(0.3, u)) * 1.5 + Sin(z * 0.17) * 1; int rgb; if (d < V(2)) rgb = kind == "Pavement" ? FloorAt("tiles", 0xb9b4a8, 0x8d8878, x / u, z / u, 1) : Rnd(x, z, 3) < 60 ? Tint(grass, 0.92) : grass; else { double q = (d - V(2)) / u + wave * 2; rgb = q < 14 ? 0x7a5636 : q < 34 ? 0x8f6a44 : q < 60 ? 0x7d6a58 : 0x6a6460; if (Rnd(x / V(3), y / V(3), z / V(3)) < 14) rgb = 0xa39c8e; } g.Set(x, y, z, g.C(rgb));
                }
    }

    // ---- HomeLines ----
    static readonly string[] HomeLines = {
        "Living|Living room|Гостиная|112 80 48|herring b98a5a|panel e9e2d3 d3c6ae 5f3d26|B=hFloorLamp,hSofa#2f8f8c,hNight|L=hTvStand|R=hBookcase,cWing#2f8f8c|M=hCoffee|N=1|W=pic:Mountains:30:20,pic:Cat:16:20,WallClock,pic:Flowers:16:20,Ferns:26|V=R:Straight:26,L:Straight:26|H=LampBall:one|G=persian:60:36:b5342e:e6d7b4|P=PlantT,PalmR",
        "Bedroom|Bedroom|Спальня|112 80 48|planks b98a5a|paper e6dccb c9a9a0 5f3d26|B=hNight,hBed,hNight|L=hWardrobe,hDrawers|R=hDesk<cStool|W=pic:Sea:28:18,MirrorR,pic:Sakura:16:20,Sconce,Sconce|V=R:Tied:26:6e2530,B:Tied|H=LampRattan:one|G=round:44:44:e59aa8:f2efe8|P=PlantT,hMirror,cPouf",
        "Kids|Children's room|Детская|112 80 48|planks c99a62|stars 9fcbe6 f6e07a f2efe8|B=hBunk,hDrawers#7fb2d0,ToyShelf|L=yToyBox,yDollHouse|R=TDesk^LampS~BooksS<cStool,hBookcase|M=yTrain@1,yTeepee|N=2|W=Bunting,pic:Space:26:18,WallClock,pic:Whale:20:16,Books:26|V=L:Cafe:26:e9c03f|H=LampBall:one|G=round:50:50:e9c03f:5c9440|P=yRockingHorse,yTeddy,yDino",
        "Nursery|Baby's room|Комната малыша|96 72 48|carpet d9cfe6|paper f6eef6 c9a9d8 f2efe8|B=yCrib,hDrawers#f2efe8,yCradle|L=cRocking#f2efe8,yTeddy|R=yPram,yToyBox|W=pic:Moths:22:18,Bunting,pic:Balloons:18:18,WallClock|V=R:Straight:26:e59aa8|H=LampBall:one|G=round:40:40:e59aa8:f2efe8|P=yBunny,yElephant",
        "Kitchen|Kitchen|Кухня|112 80 48|check e6e2d8 8fae9c|tiled f6f0de e9e2d3 5f3d26|B=aFridgeRetro#2f8f8c,=cup:58#f2efe8/7a5232^Sink~Hob~Fruit,hPantry|L=aCooker|R=hSideboard|M=TSq#c99a62&cWindsor*4|T=Plate,Teapot,Fruit,Mug|W=Upper:27:0,Upper:27:0,Dishes,WallClock,Jars:26,pic:Fruit:18:16|V=R:Cafe:26:b5342e,L:Cafe:26:b5342e|H=LampDome#b5342e:tables|P=PlantS,xSacks|D=L",
        "Dining|Dining room|Столовая|112 80 48|herring 9a6a3f|panel d8c9ae 6e2530 4a3020|B=hSideboard,hWineRack|L=hBarCart|R=hSideboard|M=TLong#5f3d26&cDining#5f3d26/6e2530*6|T=Candle,Plate,Wine,Fruit,Vase|W=pic:Fruit:28:20:cf9f35,pic:Gent:16:22:cf9f35,Sconce,Sconce,MirrorR,Dishes|V=L:Tied:28:6e2530,R:Tied:28:6e2530|H=LampCrystal:tables|G=persian:76:48:6e2530:e6d7b4|P=PlantT,PalmR",
        "Bathroom|Bathroom|Ванная|96 72 48|check f2efe8 6fa9c4|tiled f2efe8 9fc8d8 2f62a8|B=bToilet,bVanity,bShower|L=bClawfoot|R=bTowels,bBasket|M=|W=WallClock,Ferns:26,MirrorR,bMirror:20,pic:Whale:20:16|V=R:Blind:24|H=LampBall:grid|G=round:26:26:7fb2d0:f2efe8|P=PlantT,PlantS",
        "Study|Study|Кабинет|112 80 48|herring 7a4a2c|panel 5a6a4c 5f3d26 3f2a1a|B=hBookcase,hBookcase,hBookcase|L=xSafe,Filing#5f3d26/7a5232|R=hBookcase,cClub#7d221f|M=TDesk#5f3d26^LampS~PapersS~PC&cOffice#4a3020*1|W=WorldMap,pic:Ship:26:18:cf9f35,Trophies:26,WallClock,Sconce|V=L:Tied:26:35602f|H=LampTiffany:one|G=persian:60:40:7d221f:cf9f35|P=GlobeR,hFloorLamp,PlantT",
        "Library|Library|Библиотека|128 96 56|herring 6a452b|panel 7a5a3c 5f3d26 3f2a1a|B=hBookcase+hBookcase,hBookcase+hBookcase|L=hBookcase+hBookcase|R=hBookcase+hBookcase|M=TDark^LampS~BooksS&cClub#35602f*2,cWing#7d221f|W=pic:Map:28:20:cf9f35,pic:Gent:18:24:cf9f35,Sconce,Sconce,WallClock,Sconce|H=LampCrystal:one|G=persian:72:48:35602f:cf9f35|P=GlobeR,hFloorLamp,PalmR",
        "Hall|Entrance hall|Прихожая|80 64 48|check e6d7b4 7a5232|panel e9e2d3 8fae9c 5f3d26|B=hShoes,hCoat|L=hUmbrellas|R=hMirror,hDrawers|W=Hooks:22,MirrorR,WallClock,pic:Village:22:16,Sconce|H=LampTiffany:one|G=persian:36:24:b5342e:e6d7b4|P=PlantT,xWheeled|D=L",
        "Games|Games room|Игровая комната|128 96 48|carpet 2a2c3a|half 3a3f5c 24262f db7a2b|B=yArcade#b5342e,TDesk#26262a^PC~LaptopS<cGaming,TDesk#26262a^PC~Phone<cGaming,yArcade#2f62a8|L=hTvStand|R=yPinball,cBeanBag#b5342e|M=gBilliards@1,cBeanBag|W=neon:GAME:4fd8ff,pic:Space:26:18,gDarts,pic:Retro:24:18,Records|H=LampStrip:tables,LampCage:grid|G=round:44:44:7a4b9a:26262a|P=cBeanBag,aFridgeRetro",
        "Cinema|Home cinema|Домашний кинотеатр|112 96 48|carpet 6e2530|half 4a2430 2a1c24 cf9f35|L=aHiFi,sPopcorn|R=hBarCart|M=cCinema#7d221f@2|W=pic:Space:72:30:26262a:11,Sconce,Sconce,pic:Retro:22:16,Sconce,Sconce|H=LampCage:grid|P=PlantT,cBeanBag",
        "Craft|Craft room|Мастерская|112 80 48|planks 9a7a5a|boards e6dccb c99a62 5f3d26|B=TWork,hOpen,aSewingTable<cStool|L=xTrunks,xCrate|R=TDesk^PapersS~LampS<cStool,yAbacus|M=TLong^PapersS~BooksS~Vase&cMilking*2|W=Tools:22,Notice,Tools:22,Books:26,pic:Moths:22:18,WallClock|H=LampCage:grid|P=xToolbox,PlantS,xSacks|V=L:Roman:26:6fa9c4",
        "Studio|Studio flat|Квартира-студия|144 96 48|planks b98a5a|brick c9b8a4 e6dccb 484a50|B=hBed#5f3d26/7fb2d0,Slats,=cup:50#484a50/c99a62^Sink~Hob,aFridgeRetro#db7a2b|L=hWardrobe,hNight|R=hSideboard,hBarCart|M=hSofa#db7a2b@2,hCoffee,TSq&cShell*2|T=Cup,Plate|W=neon:HOME:4fd8ff:c9b8a4,Upper:27,pic:City:26:18,WallTv:22,pic:Cat:16:20,WallClock|V=L:Straight:26:7fb2d0,R:Blind|H=LampCage:grid,LampRattan:tables|G=persian:48:34:7fb2d0:f2efe8|P=PlantT,PalmR,cBeanBag",
        "Garden|Winter garden|Зимний сад|112 80 52|stone c9c0ae a89f8c|boards eaf0e0 94b85a 5c7a4a|B=PalmR,Planter,PlantT,Planter|L=Planter,PlantT|R=PlantT,Planter|M=TBistro&cWicker*2,cEgg|T=Teapot,Cup,Vase|W=Ferns:26,Ferns:26|V=B:None:30,B:None:30,L:None:30,R:None:30,L:None:24|H=HangPlant:grid|G=round:44:44:94b85a:e6d7b4|P=PalmR,PlantT,PalmR,PlantS",
        "Sauna|Sauna|Сауна|96 72 44|planks c99a62|log c98f58 c98f58 7a5232|B=bWoodTub,bSaunaStove|L=cDeckChair,bBasket|R=bTowels,xBarrel|M=cPouf#c99a62|W=Hooks:20,WallClock,pic:Birches:22:16,Sconce|H=LampCage:one|P=xBarrel,PlantS|D=L",
        "Garage|Garage|Гараж|112 80 48|stone a3a19b 85837c|brick b9b4a8 d8d4ca 8d9096|B=TWork,Unit#8d9096/db7a2b,aFridgeRetro|L=aMower,xOilDrum|R=aGenerator,gBike|M=gBench,xToolbox|N=2|W=Tools:22,Tools:22,gSkateboard,gSurfboards,Tools:22,WallClock,neon:GARAGE:ffb347|H=LampStrip:grid|P=xJerrycan,xCardboard,gGolf",
        "Attic|Attic|Чердак|112 80 44|planks 7a5a3c|log a87f52 a87f52 5f3d26|B=xTrunks,hWardrobe,xCrate|L=xChest,cRocking|R=xCardboard,xOpenBox,aSewingTable|M=yRockingHorse,xTreasure|N=2|W=pic:Ship:22:16,MirrorR,Curios,Books:24|V=L:None:22,R:None:22|H=LampCage:one|G=persian:44:28:6e2530:cf9f35|P=hFloorLamp,xSuitcase,yCradle" };
    // ---- CafeLines ----
    static readonly string[] CafeLines = {
        "Coffee|Coffee shop|Кофейня|128 96 48|planks 9a6a3f|panel f2efe8 2f8f8c 5f3d26|B=-30+=cup:80#2f8f8c/c99a62^Mug~Bottle~Cup~Cup~Bottle|C==wood:44#2f8f8c/c99a62^Coffee~Grinder~Till+sPastry#5f3d26|CS=R|S=cBarStool#5f3d26/2f8f8c|M=T2#5f3d26&cShell*2|T=Cup,CakeS,Mug,Croissants|W=Cups:26:0,MenuB:26:0,ChalkB,pic:Flowers:16:22,pic:Birches:22:16,WallClock|V=L:Blind,R:Blind|H=LampDome#2f8f8c:bar,LampDome#2f8f8c:tables|P=PlantT,PlantS|L=TSq#5f3d26%cBooth#2f8f8c|D=R",
        "Oriental|Oriental café|Восточное кафе|128 96 48|mosaic e6d7b4 2f8f8c|tiled f0dcb0 2f8f8c cf9f35|B=Lattice,=arab:36^Teapot~Cup~Cup,Lattice|M=TCarved&cWicker*2|T=Teapot,Cup,Fruit|L=hCorner#b5342e/e6d7b4|R=Lattice,cPouf#b5342e|W=Dishes,Curios,Dishes,pic:Desert:26:18|V=L:Tied:24:2f8f8c|H=LampStar:tables,LampStar:bar|G=persian:60:40:b5342e:e6d7b4|P=PalmR,PlantT",
        "Izakaya|Japanese bar|Японский бар|128 112 48|planks 6a452b|shoji f2ead6 e6d7b4 4a2c1c|B=-34+=cup:84#4a3020/26262a^Teapot~RamenS~Bottle~Bottle~SushiS|C==white:80#e6d7b4/4a2c1c^SushiS~Beer~RamenS~SushiS|CS=R|S=cBarStool#4a2c1c/c99a62|L=TDark%cBooth#b5342e,TDark%cBooth#b5342e|R=Slats|M=TDark&cWindsor*2|T=RamenS,SushiS,Teapot,Beer|W=Bottles:26:0,Bottles:26:0,pic:Wave:30:20,pic:Koi:16:22|H=LampJapan:bar,LampBox:tables|P=PlantS,PlantT",
        "Sushi|Sushi bar|Суши-бар|112 96 48|tiles 8d9096 6d747d|boards f2efe8 c99a62 26262a|B==cup:70#26262a/c99a62^SushiS~SushiS~Teapot|C=sSushi+sSushi|S=cBarStool#26262a/b5342e|M=TSq#26262a&cBentwood*2|T=SushiS,RamenS,Teapot|L=Shoji|W=sign:SUSHI:f2efe8:b5342e,pic:Sakura:18:26,Cups,pic:Koi:18:26,Bottles|H=LampPaper:bar,LampPaper:tables|P=PlantT,PlantS",
        "Pizzeria|Pizzeria|Пиццерия|128 128 48|check d9cdb8 b0603f|brick a85a44 d8c8b0 4a3020|B=sPizza,=drawer:44^PizzaS~Bottle~PizzaS|C==brick:56^Till~PizzaS~PizzaS|M=TSq#f2efe8/b5342e&cBentwood*4,TCloth&cBentwood*4|T=PizzaS,Pasta,Wine,Salt|W=MenuB,sign:PIZZA:f2efe8:5c9440,Bottles,pic:Fruit:22:18,pic:Sea:26:18|H=LampTiffany:tables|V=L:Cafe:26:b5342e,R:Cafe:26:b5342e|P=PlantT,PlantS,xBarrel",
        "Bakery|Bakery|Пекарня|112 96 48|tiles e6d7b4 c9b18a|boards f6e8cc c99a62 7a5232|B=sBread,=drawer:36^BreadB~BreadB,sBread|C==wood:40#c99a62/7a5232^Till~Croissants+sPastry+sPastry|M=TBistro&cBentwood*2|T=Croissants,Cup,CakeS|L=xSacks|R=PlantS|W=MenuB:26:0,ChalkB,WallClock,pic:Fruit:20:16|V=R:Cafe:26:e9c03f,L:Cafe:26:e9c03f|H=LampCage:bar,LampRattan:tables",
        "Diner|American diner|Американский дайнер|144 112 48|check f2efe8 26262a|half a9d3df f2efe8 b5342e|B=-34+=cup:92#c3c6ca/8d9096^Coffee~Milkshake~Coffee~Mug~Mug|C==diner:92^Till~BurgerS~Milkshake~CakeS|CS=R|S=cBarStool#c3c6ca/b5342e|L=TSq#f2efe8/8d9096%cBooth#b5342e,TSq#f2efe8/8d9096%cBooth#b5342e|R=sJukebox|T=BurgerS,Milkshake,Salt,Sundae|W=neon:DINER:ff5fa2,MenuB,pic:Retro:26:18,WallClock,Records|H=LampBall:bar,LampBall:tables|M=TSq#f2efe8/8d9096&cBentwood#26262a/b5342e*2|V=L:Roman:26:b5342e",
        "Pub|Pub|Паб|128 112 48|planks 5f3d26|panel d9c39a 35602f 4a3020|B=-34+=wood:84^Bottle~Wine~Beer~Mug|C==wood:76#4a3020/c99a62^TapBeer~Beer~Beer~TapBeer|CS=R|S=cBarStool#4a3020/35602f|L=TDark%cBooth#35602f,TDark%cBooth#35602f|R=xBarrel|M=TSq#5f3d26&cWindsor*4,BarrelTable&cBarStool#4a3020/35602f*2|T=Beer,Beer,BurgerS,Cards|W=Bottles:26:0,Bottles:26:0,gDarts,pic:Dog:18:24,Curios,pic:Ship:26:18|H=LampTiffany:bar,LampDome#35602f:tables|V=L:Straight:26:7d221f|P=xBarrel|D=R",
        "Teahouse|Tea house|Чайный домик|112 96 48|tatami c9c08a 35602f|shoji f6f0e0 e6d7b4 5f3d26|B=Shoji,Apothecary,Shoji|M=TLow&Zabuton*4|T=Teapot,Cup,Cup|L=Planter,Slats|R=Planter|W=pic:Wave:28:20,pic:Sakura:16:24|H=LampPaper:tables|P=PlantT,PlantS",
        "IceCream|Ice-cream parlour|Кафе-мороженое|112 96 48|check f2efe8 9fd4c0|stripe f6d9e0 f2efe8 e59aa8|B=sSoftServe,=white:44#f2efe8/e59aa8^Sundae~Milkshake~Sundae,sSoftServe|C=sFreezer+=white:30#f2efe8/e59aa8^Till~Popcorn+sFreezer|M=TBistro&cBentwood#e59aa8/f2efe8*2|T=Sundae,Milkshake,CakeS|W=neon:ICE CREAM:ff5fa2:f6d9e0,MenuB,pic:Balloons:24:18,Jars,WallClock|V=L:Roman:26:e59aa8|H=LampBall:tables,LampBall:bar|P=PlantS",
        "Restaurant|Restaurant|Ресторан|144 128 56|carpet 6e2530|paper e6d7b4 cf9f35 5f3d26|B=hWineRack,hSideboard,hWineRack|M=TCloth#f2efe8/b5342e&cDining#5f3d26/b5342e*4|T=Wine,Candle,Plate,Pasta,Vase|L=hBarCart|W=pic:Fruit:28:20:cf9f35,Sconce,pic:Lady:20:28:cf9f35,Sconce,pic:Castle:28:20:cf9f35,Sconce,pic:Gent:20:28:cf9f35,Sconce,Sconce|V=L:Tied:28:6e2530,R:Tied:28:6e2530|H=LampCrystal:tables|P=PalmR,PalmR,PlantT",
        "Canteen|Canteen|Столовая|128 128 48|tiles d8d4ca b9b4a8|tiled f2efe8 9fc4b8 8d9096|B=aFridgeRetro,=cup:70#f2efe8/8d9096^Hob~Sink~Fruit,sDrinks|C==tile:96#f2efe8/6fa9c4^Pasta~Plate~RamenS~Plate~Fruit~Till|M=TLong#c3c6ca/8d9096&cStool*4|T=Pasta,Plate,Mug,RamenS|W=MenuB,WallClock,pic:Fruit:24:18,Notice|H=LampStrip:grid|L=sTrolley|V=R:Blind,L:Blind|P=PlantT",
        "Burgers|Burger bar|Бургерная|112 112 48|tiles 484a50 26262a|brick 8f4a38 b9a48a 26262a|B==cup:64#484a50/c3c6ca^Hob~BurgerS~BurgerS~Cooler,sDrinks|C==diner:72#e9c03f/26262a^Till~BurgerS~Till|M=THigh&cBarStool#26262a/e9c03f*2,TSq#26262a&cShell#e9c03f*2|T=BurgerS,Milkshake,Mug,Salt|R=sQueue|W=sign:BURGER:e9c03f:26262a,MenuB,MenuB,pic:City:26:18|H=LampCage:bar,LampCage:tables|P=PlantT",
        "WineBar|Wine cellar bar|Винный погребок|112 80 44|stone 8d8478 6a6258|brick 9a7a5a c9b18a 4a3020|B=xBarrel,hWineRack,hWineRack,xBarrel|M=BarrelTable&cBarStool#5f3d26/7d221f*2,TSq&cMilking*2|T=Wine,Candle,Bottle|L=xBarrel,xCrate|R=hWineRack|W=Bottles,Bottles,pic:Fruit:22:18,Sconce,Sconce,Sconce|H=LampCage:tables|P=xBarrel,xBarrel",
        "Club|Night club|Ночной клуб|128 112 48|check 2a2440 4a2d63|stars 1c1a2a 7a4b9a 26262a|B=-34+=gold:70^Cocktail~Bottle~Bottle~Cocktail|C==gold:76^Cocktail~Beer~Cocktail~Wine|CS=R|S=cBarStool#26262a/7a4b9a|L=hCorner#7a4b9a/e59aa8|R=aHiFi|M=THigh&cBarStool#26262a/e59aa8*2|T=Cocktail,Wine|W=neon:CLUB:4fd8ff:1c1a2a,Bottles:26:0,neon:DANCE:ff5fa2:1c1a2a:1,pic:Retro:26:18,Records|H=Disco:one,LampBall:bar|G=check:48:32:c25576:2f8f8c|P=PlantT",
        "Party|Birthday room|Детский праздник|112 80 48|planks c99a62|half fbe6b0 7fb2d0 f2efe8|B=yBalloons,xGifts,sGumballs,yBalloons|M=TLong#f2efe8/e59aa8&cShell#e9c03f*4|T=CakeS,Popcorn,Milkshake,Fruit|L=yToyBox,yTeepee|R=sPopcorn,yTeddy|W=Bunting,Bunting,Bunting,pic:Balloons:26:20|H=LampBall:grid|G=round:44:44:e9c03f:e59aa8|V=L:Straight:24:e59aa8|P=yBalloons,yBalloons,yTeddy" };
    // ---- ShopLines ----
    static readonly string[] ShopLines = {
        "Clothes|Clothes shop|Магазин одежды|128 96 48|planks c99a62|panel f2efe8 e6d7b4 5f3d26|B=sRail,sFitting,sRail|L=sRail,sDressForm|R=sRail,hMirror|M=Folded,sDress,Folded,sSuit|C==white:32#f2efe8/5f3d26^Till|CS=R|W=neon:FASHION:e59aa8:f2efe8,pic:Lady:18:26,MirrorR,sHats:26,pic:City:24:18|H=LampDome#26262a:grid|G=round:40:40:e59aa8:f2efe8|P=PlantT,sDressForm|V=L:Straight:26:e59aa8",
        "Shoes|Shoe shop|Магазин обуви|112 80 48|herring b98a5a|plain e9e2d3 e9e2d3 5f3d26|B=sShoes,-6,sShoes|L=sShoes|M=cPouf#7d221f,Zabuton#6e2530,cPouf#7d221f|N=4|C==wood:32^Till|CS=R|W=ShoeWall:26,ShoeWall:26,sign:SHOES:cf9f35:26262a,MirrorR,pic:Dog:16:20|H=LampBall:grid|G=persian:56:32:6e2530:e6d7b4|R=hMirror|P=PlantT,PlantS",
        "Flowers|Flower shop|Цветочный магазин|112 80 48|tiles d8d4ca a9a498|boards eef0dc 94b85a 5f3d26|B=sFlowers,=wood:40#94b85a/7a5232^Vase~Till~Vase,sFlowers|L=Planter,PlantS|R=PalmR,Planter|M=sFlowers,PlantT,PalmR|T=Vase|W=Ferns:26,Ferns:26,ChalkB,pic:Flowers:18:24,Ferns:26,pic:Sakura:20:16|H=HangPlant:grid|V=L:Cafe:26:94b85a|P=PlantT,PalmR,PlantS,PlantT",
        "Toys|Toy shop|Магазин игрушек|128 96 48|check 7fb2d0 e9c03f|stars fbe6b0 db7a2b b5342e|B=ToyShelf,yTeddy,ToyShelf#e59aa8|L=ToyShelf#94b85a,yBalloons|R=ToyShelf,yToyBox|C==white:40#e9c03f/b5342e^Till~Toys|CS=R|M=yTrain@1,yRockingHorse,yToyCastle,yTeepee,yRobot|N=3|W=Bunting,sign:TOYS:f2efe8:b5342e,Bunting,yKite:26,pic:Balloons:24:18|H=LampBall:grid|P=yBunny,yElephant,yNutcracker|G=round:44:44:b5342e:f2efe8",
        "Grocery|Food shop|Продуктовый магазин|144 112 48|tiles e6e2d8 c3bfb4|half f2efe8 94b85a 35602f|B=ColdWall,ColdWall,sDrinks|L=xCrate,xFruit,Unit|R=Unit#f2efe8/2f62a8,sFreezer|M=sShelves,Unit,sShelves|C==cup:40#c3c6ca/26262a^Till~Cooler|CS=R|W=sign:MARKET:f2efe8:35602f,Goods:26,WallClock,pic:Fruit:26:18,Notice|H=LampStrip:grid|P=sBaskets,sTrolley,sScales",
        "Books|Book shop|Книжный магазин|128 96 48|herring 9a6a3f|panel e6d7b4 35602f 4a3020|B=hBookcase,hBookcase,hBookcase|L=hBookcase,cWing#35602f|R=hBookcase,hBookcase|M=BookTable,cClub#7d221f,BookTable|C==wood:36^Till~BooksS|CS=R|W=sign:BOOKS:e9c03f:35602f,Books:26,Books:26,pic:Map:26:18,WallClock,pic:Gent:16:22|H=LampTiffany:grid|G=persian:56:36:7d221f:e6d7b4|P=GlobeR,PlantT,hFloorLamp",
        "Electronics|Electronics|Электроника|128 96 48|tiles 8d9096 6d747d|plain e9ecef e9ecef 2f62a8|B==white:100#f2efe8/2f62a8^PC~LaptopS~Phone~LaptopS~PC|L=aFridgeWide,aWasher+aWasher|R=aHiFi,aPrinter|M=TLong#f2efe8/2f62a8^LaptopS~Phone~LaptopS|C==gold:32#26262a/2f62a8^Till|CS=R|W=WallTv:24,WallTv:24,WallTv:24,sign:TECHNO:4fd8ff:26262a,aAirCon|H=LampStrip:grid|P=aStandFan,aVacuum,aCamera",
        "Jewellery|Jeweller|Ювелирный|112 80 48|carpet 24365f|paper e6d7b4 cf9f35 4a3020|B=Display,Jewels,Display|L=Jewels|R=xSafe,Jewels|M=Podium^Vase,Rope,Podium^Vase|C=Jewels+=gold:24^Till|CS=R|W=pic:Lady:18:24:cf9f35,Sconce,Sconce,MirrorR,WallClock,Sconce,pic:Flowers:18:22:cf9f35|H=LampCrystal:one|G=persian:56:36:6e2530:cf9f35|P=PlantT,PalmR",
        "Furniture|Furniture shop|Мебельный магазин|144 112 48|planks b98a5a|plain ece4d6 ece4d6 5f3d26|B=hSofa,hFloorLamp,hWardrobe,hDrawers|L=hBed,hNight|R=hBookcase,cWing,hSideboard|M=hDining,hCoffee,cClub,cRocking|C=hDesk^PC|CS=R|W=pic:Wolf:26:20,pic:Bird:18:24,pic:Mountains:28:20,MirrorR,WallClock,pic:Birches:18:24,sign:HOME:5f3d26:f2efe8|H=LampRattan:grid,LampBall:tables|G=persian:48:30:7fb2d0:f2efe8|P=PlantT,cBeanBag,hMirror",
        "Pharmacy|Pharmacy|Аптека|112 80 48|tiles f2efe8 c9d8c4|half f2efe8 bfe0c0 5c9440|B=Apothecary,Unit#f2efe8/5c9440,Unit#f2efe8/5c9440|C==white:60#f2efe8/5c9440^Till~Bottle~Salt~Bottle|L=Display,cShell|R=sScales,cShell+cShell|W=sign:PHARMACY:f2efe8:5c9440,Goods:26,xFirstAid,WallClock,Goods:26,Jars:26|H=LampStrip:grid|P=PlantT,aCooler",
        "Music|Music shop|Музыкальный магазин|128 96 48|planks 7a5232|brick 96523f d8c8b0 26262a|B=aHiFi,aRadio,aBoomBox,sJukebox|L=cStool,cStool|R=aHiFi|C==wood:40#26262a/7a5232^Till~Phone|CS=R|M=BookTable,cStool#26262a,BookTable|W=GuitarWall:20,Records:22,GuitarWall:20,Records:22,neon:MUSIC:ffb347,pic:Retro:26:18|H=LampCage:grid|P=PlantT,xBarrel|G=persian:52:34:6e2530:cf9f35",
        "Barber|Barber shop|Барбершоп|112 80 48|check f2efe8 26262a|tiled e9e2d3 35602f cf9f35|B==drawer:92#5f3d26/f2efe8^Bottle~Bottle~Salt~Bottle~Vase~Bottle|M=cBarber#7d221f,cBarber#7d221f,cBarber#7d221f|L=cClub#4a3020,PlantS|R=sBarberPole,hCoat|W=MirrorR:24:0,MirrorR:24:0,MirrorR:24:0,sign:BARBER:cf9f35:26262a:1,pic:Gent:18:24,WallClock,Bottles:26|H=LampBall:grid|P=sBarberPole,PlantT|V=L:Blind",
        "Sport|Sports shop|Спорттовары|128 96 48|tiles 484a50 26262a|half f2efe8 db7a2b 26262a|B=gSurfboards,gSkis,gBalls,gGolf|L=gDumbbells,gPlates|R=gBike,gHangBag|M=gPingPong,gTreadmill,gYoga|C==diner:36#db7a2b/f2efe8^Till|CS=R|W=sign:SPORT:f2efe8:db7a2b,gDarts,ShoeWall:26,pic:Mountains:26:18,gSkateboard|H=LampStrip:grid|P=gKettlebells,gHoop,gBalls",
        "Antiques|Antique shop|Антикварная лавка|128 96 48|herring 7a4a2c|paper 6a7a5a cf9f35 4a3020|B=Display,Apothecary,hMirror|L=aSewingTable,xTrunks|R=xTreasure,aRetroPC,hWineRack|C==wood:36^Till~Phone~Skull|CS=R|M=TCarved^Vase~Candle~Skull,cWing#7d221f,TCarved^Phone~Teapot,cThrone|W=Curios,pic:Ship:26:18:cf9f35,WallClock,pic:Lady:16:22:cf9f35,MirrorR,Trophies:26,pic:Castle:24:18:cf9f35,Sconce|H=LampTiffany:grid|G=persian:60:40:7d221f:e6d7b4|P=GlobeR,xChest,hFloorLamp",
        "Sweets|Sweet shop|Кондитерская лавка|112 80 48|check f2efe8 e59aa8|stripe fbe6ee e59aa8 b5342e|B=sGumballs,=white:50#f2efe8/e59aa8^CakeS~Sundae~CakeS~Popcorn,sGumballs|L=sCandyfloss,sPopcorn|R=ToyShelf#e59aa8|C=sPastry#e59aa8+=white:28#f2efe8/e59aa8^Till|CS=R|M=TBistro&cBentwood#e59aa8/f2efe8*2|T=CakeS,Sundae|W=neon:CANDY:ff5fa2:fbe6ee,Jars:26,Jars:26,pic:Heart:18:18,ChalkB|H=LampBall:grid|P=yBalloons,PlantS",
        "Hardware|Hardware shop|Хозяйственный магазин|128 96 48|planks 8d8478|boards d8d0c0 b06a43 484a50|B=Unit#8d9096/db7a2b,TWork,Unit#8d9096/db7a2b|L=aGenerator,xOilDrum|R=aMower,xToolbox|C==wood:36^Till~Phone|CS=R|M=sShelves,TWork,xCrate|W=Tools:22,Tools:22,sign:TOOLS:e9c03f:26262a,Tools:22,Goods:26,Notice|H=LampCage:grid|P=xJerrycan,xBarrel,xToolbox",
        "Gallery|Art gallery|Картинная галерея|144 96 56|herring c99a62|plain f6f3ec f6f3ec e6e2d8|B=Rope|M=Podium^Vase,cPouf#26262a,Podium^Skull|N=4|L=|R=|W=pic:Stars:36:28:cf9f35,pic:Wave:36:26:26262a,pic:Blocks:28:28:26262a,pic:Lady:22:30:cf9f35,pic:Circles:28:28:f2efe8,pic:Cat:22:30:cf9f35,pic:Koi:26:26:26262a,pic:Deer:32:24:26262a,pic:Fruit:28:20:cf9f35|H=LampStrip:grid|P=PlantT,PalmR",
        "Laundry|Laundry|Прачечная|112 80 48|check f2efe8 9fc8d8|half f2efe8 9fc8d8 2f62a8|B=aWasher+aWasher+aWasher+aWasher,aLaundry+aLaundry|L=cShell#db7a2b+cShell#db7a2b|R=aLaundry,aIron|M=TLong#f2efe8/8d9096^BooksS~BooksS|W=neon:LAUNDRY:4fd8ff,WallClock,ChalkB,pic:Whale:24:18,Goods:26|H=LampStrip:grid|P=bBasket,PlantT,aCooler|V=L:Blind",
        "Pets|Pet shop|Зоомагазин|112 80 48|tiles d9e6d0 b0c0a4|half f6efd8 94b85a 5f3d26|B==cup:80#f2efe8/5c9440^Aquarium~Aquarium~Aquarium~Aquarium|L=xBirdCage,xBirdCage,hPetBed|R=Unit#f2efe8/db7a2b,xCarrier|C==white:32#94b85a/5f3d26^Till|CS=R|M=hPetBed,ToyShelf,xCarrier|W=sign:PETS:f2efe8:5c9440,pic:Dog:18:22,pic:Cat:18:22,Goods:26,pic:Koi:22:18|H=LampBall:grid|P=PlantT,xBirdCage,PlantS",
        "Tailor|Tailor|Ателье|112 80 48|planks 9a6a3f|panel e6d7b4 6e2530 4a3020|B=sDressForm,=drawer:44^BooksS~BooksS~LampS,sSuit|L=aSewingTable<cStool,sRail|R=hMirror,sRail|M=TLong^BooksS~BooksS~BooksS,sDress|W=pic:Lady:18:24,Goods:26,sHats:26,WallClock,pic:Gent:18:24|H=LampDome#6e2530:grid|G=persian:48:30:6e2530:cf9f35|P=sDressForm,PlantT,aIron|V=L:Tied:26:6e2530" };
    // ---- PublicLines ----
    static readonly string[] PublicLines = {
        "Class|Classroom|Школьный класс|128 112 48|planks b98a5a|half f2efe8 9fc4a0 5f3d26|C=TDesk^PapersS~BooksS~LampS|L=hBookcase,Filing|R=hBookcase,PlantS|M=cSchool@2,cSchool@2|W=Blackboard:13:0,WorldMap,WallClock,pic:Mushrooms:20:16,Notice,pic:Whale:22:16|V=L:Straight:28:5c9440,L:Straight:28:5c9440|H=LampStrip:grid|P=GlobeR,PlantT,PlantT|D=R",
        "Office|Office|Офис|144 112 48|carpet 6d7a8a|plain f2efe8 f2efe8 484a50|B=Filing+Filing,aCopier,hBookcase|L=aCooler,Filing+Filing|R=aPrinter,cClub|M=TDesk#c99a62/f2efe8^PC~PapersS&cOffice*1,TDesk#c99a62/f2efe8^LaptopS~PapersS~LampS&cOffice*1|W=Whiteboard,WallClock,Notice,pic:City:28:18,WorldMap,aAirCon|V=L:Blind:30,R:Blind:30|H=LampStrip:grid|P=PlantT,PalmR,PlantT",
        "Meeting|Meeting room|Переговорная|112 80 48|carpet 484a50|boards f2efe8 c99a62 26262a|B=hSideboard|M=TLong#5f3d26^LaptopS~PapersS~LaptopS&cOffice*4|L=aCooler|R=Flipchart|W=WallTv:22:0,Whiteboard,WallClock,pic:Blocks:24:24,aAirCon|V=L:Blind:28,R:Blind:28|H=LampStrip:grid|P=PlantT,PalmR",
        "Gym|Gym|Тренажёрный зал|144 112 48|mats 484a50 26262a|half f2efe8 db7a2b 26262a|B=gCables,gDumbbells,gTower|L=gBarbells,gPlates|R=gLockers,gWallBars|M=gTreadmill,gBike,gBench,gElliptical,gRower,gCage|W=neon:GYM:ffb347,WallTv:24,WallClock,pic:Mountains:26:18,WallTv:24|H=LampStrip:grid|P=gKettlebells,gBalls,aCooler",
        "Boxing|Boxing hall|Боксёрский зал|128 112 48|planks 7a5232|brick 8f4a38 b9a48a 26262a|B=gHangBag,gLockers,gHangBag|L=gDummy,gPlates|R=gBarbells,gDummy|M=gRing|W=sign:BOXING:f2efe8:b5342e,pic:Lady:18:22,WallClock,Trophies:26|H=LampStrip:grid|P=gKettlebells,cStool,aCooler",
        "Ward|Hospital ward|Больничная палата|128 88 48|tiles e6ece8 b9c6c0|tiled f2f4f0 bfdcd8 8fb8b0|B=HospBed+Drip,HospBed+Drip,HospBed+Drip|L=bWashstand,Filing|R=cWheelchair,bToilet|M=|W=WallTv:24,WallClock,xFirstAid,pic:Birches:22:16,Notice|V=L:Blind,R:Blind|H=LampStrip:grid|P=PlantT,PlantS",
        "Hotel|Hotel room|Номер отеля|112 80 48|carpet 7d5a4a|paper e6dccb cf9f35 5f3d26|B=hNight,hBed#5f3d26/6e2530,hNight|L=hWardrobe|R=TDesk#5f3d26^LampS~Phone<cDining,hMirror|M=|W=pic:Sea:30:20:cf9f35,Sconce,Sconce,WallTv:22,pic:City:24:18,aAirCon|V=L:Tied:26:6e2530,R:Tied:26:6e2530|H=LampCrystal:one|G=persian:52:30:6e2530:cf9f35|P=xWheeled,PlantT,cClub",
        "Reception|Hotel reception|Стойка регистрации|144 96 52|mosaic f2efe8 26262a|panel e6d7b4 5f3d26 cf9f35|B=hBookcase,Apothecary,hBookcase|C==gold:76#5f3d26/f2efe8^Phone~PC~Vase~Menu|L=cClub#6e2530,cClub#6e2530|R=xWheeled,sPostcards|M=hCoffee,Rope|W=sign:HOTEL:cf9f35:4a3020,WallClock,WallClock,pic:Castle:28:20:cf9f35,Sconce,Sconce,MirrorR|V=L:Tied:28:6e2530|H=LampCrystal:grid|G=persian:64:32:6e2530:cf9f35|P=PalmR,PlantT,PalmR",
        "Museum|Museum hall|Зал музея|144 112 56|stone d8d0c0 b0a894|panel 7a3a34 5f3d26 cf9f35|B=Pillar,Display,Pillar,Display,Pillar|L=Display|R=Display|M=Podium^Skull,xTreasure,Podium^Vase,cPouf#7d221f,Podium^GlobeR|N=6|W=pic:Castle:30:22:cf9f35,Curios,pic:Gent:20:28:cf9f35,pic:Ship:30:22:cf9f35,pic:Lady:20:28:cf9f35,Curios,pic:Map:28:20:cf9f35|H=LampCrystal:grid|G=persian:72:36:6e2530:cf9f35|P=Rope,PalmR,PlantT",
        "Arcade|Arcade hall|Зал игровых автоматов|128 96 48|check 2a2440 1c1a2a|stars 24203a 7a4b9a 26262a|B=yArcade#b5342e+yArcade#2f62a8+yArcade#5c9440,sClaw,yArcade#e9c03f+yArcade#7a4b9a|L=yPinball+yPinball#2f62a8,sGumballs|R=sPhotoBooth,sClaw|M=gKicker,gBilliards@1|W=neon:ARCADE:ff5fa2:24203a,pic:Retro:26:18,pic:Space:26:18,neon:PLAY:4fd8ff:24203a:1|H=LampCage:grid,LampStrip:tables|P=sGumballs,sPopcorn,cBeanBag",
        "Cinema|Cinema hall|Кинозал|144 128 56|carpet 6e2530|half 4a2430 2a1c24 cf9f35|B=|M=cCinema#7d221f@2|L=sPopcorn|R=|W=pic:Space:100:36:26262a:11,Sconce,Sconce,Sconce,Sconce,pic:Retro:26:20,pic:Whale:26:20|H=LampCage:grid|P=PlantT,sGumballs",
        "Billiards|Billiard room|Бильярдная|128 112 48|herring 6a452b|panel 35503c 5f3d26 3f2a1a|B==wood:60#4a3020/35602f^TapBeer~Beer~Bottle~Bottle,xBarrel|L=cClub#7d221f,cClub#7d221f|R=cClub#7d221f|M=gBilliards@1,gBilliards@1|W=Bottles:26:0,gDarts,pic:Dog:20:26:cf9f35,WallClock,gDarts,pic:Ship:26:18:cf9f35|H=LampTiffany:tables|P=hCoat,PlantT,xBarrel",
        "Bank|Bank|Банк|144 96 52|mosaic e6e2d8 8d9096|panel f2efe8 8d8478 cf9f35|B=xSafe+xSafe,Filing+Filing+Filing,xSafe|C==stone:96#d8d0c0/5f3d26^Till~PC~LampS~Till~PC|L=sAtm,sAtm|R=TDesk^LampS~PapersS<cClub|M=Rope|N=2|W=sign:BANK:cf9f35:24365f,WallClock,pic:Gent:20:26:cf9f35,Notice,Sconce,Sconce|H=LampBall:grid|P=PalmR,PlantT,PalmR|V=L:Blind",
        "Post|Post office|Почта|128 96 48|tiles d8d4ca b0aa9c|half f2efe8 e9c03f 2f62a8|B=Unit#c99a62/2f62a8,xParcels,Unit#c99a62/2f62a8|C==white:84#f2efe8/2f62a8^Till~PapersS~Phone~Till|L=xPostBox,sPostcards|R=sScales,xParcels|M=THigh^PapersS,sQueue|W=sign:POST:e9c03f:2f62a8,WorldMap,WallClock,Notice|H=LampStrip:grid|P=PlantT,xPostBox,xCardboard",
        "Lab|Laboratory|Лаборатория|128 96 48|tiles e6ece8 b9c6c0|tiled f2f4f0 dfe8e6 6fa9c4|B==cup:92#f2efe8/484a50^Microscope~Sink~Bottle~LaptopS~Bottle|L=aFridgeWide,aServer|R=Unit#f2efe8/6fa9c4,xSafe|M=TLong#f2efe8/8d9096^Microscope~Bottle~LaptopS~Bottle&cStool*2|W=Whiteboard,Goods:26,WallClock,Jars:26,pic:Moths:22:18,xFirstAid|H=LampStrip:grid|P=PlantT,aCooler|V=R:Blind",
        "Server|Server room|Серверная|112 80 48|tiles 8d9096 5a5c62|plain dfe4e8 dfe4e8 2f62a8|B=aServer+aServer+aServer+aServer+aServer|L=aServer+aServer|R=TDesk#8d9096/26262a^PC~LaptopS<cGaming|M=aServer,aServer,aServer|W=aAirCon,WallTv:26,aAirCon,WallClock|H=LampStrip:grid|P=aCooler,xToolbox",
        "Throne|Throne hall|Тронный зал|128 128 64|stone 9a958a 7a756a|panel b9b0a0 8d8478 cf9f35|B=Pillar#e6d7b4/cf9f35,xGold,cThrone#cf9f35/7d221f,xTreasure,Pillar#e6d7b4/cf9f35|L=Pillar#e6d7b4/cf9f35,Pillar#e6d7b4/cf9f35,Pillar#e6d7b4/cf9f35|R=Pillar#e6d7b4/cf9f35,Pillar#e6d7b4/cf9f35,Pillar#e6d7b4/cf9f35|M=|W=Curios,pic:Gent:24:32:cf9f35,pic:Lady:24:32:cf9f35,Curios,Sconce,Sconce,Sconce,Sconce,pic:Castle:32:24:cf9f35|V=L:Tied:28:7d221f,R:Tied:28:7d221f|H=LampCrystal:grid|G=plain:28:110:9a2430:cf9f35|P=xGold,xChest",
        "Factory|Workshop hall|Цех|144 112 56|stone a3a19b 85837c|brick 96705a c9b8a4 484a50|B=TWork,aBoiler,TWork,Unit#8d9096/db7a2b|L=xOilDrum,xCrate,aGenerator|R=TWork,xCardboard|M=TWork,xCrate,TWork,xParcels|W=Tools:22,Tools:22,WallClock,Tools:22,Notice,Tools:22|V=L:None:30,R:None:30|H=LampDome#35602f:grid|P=xJerrycan,xToolbox,xBarrel",
        "Spa|Spa|Спа|128 96 48|tiles c9b8a4 a89684|boards e6e0d0 5f3d26 9fc4b8|B=bTowels,bJacuzzi,bTowels|L=cLounge#f2efe8,Planter|R=bWoodTub,bBasket|M=cChaise#f2efe8,cLounge#f2efe8|N=2|W=pic:Sakura:20:26,Ferns:26,pic:Koi:26:20,Sconce,Sconce|H=LampPaper:grid|G=round:44:44:9fc4b8:f2efe8|P=PalmR,PlantT,PalmR",
        "Radio|Recording studio|Студия звукозаписи|112 80 48|carpet 4a3a5c|half 5a4a78 3a2c50 26262a|B=TDesk#26262a^PC~Phone~PC<cGaming,aHiFi|L=GlassWall|R=aHiFi,cStool#b5342e|M=cStool#b5342e,aCamera|W=neon:ON AIR:ff4f4f,GuitarWall:20,Records:22,Records:22,pic:Retro:24:18,WallClock|H=LampCage:grid|G=round:44:44:b5342e:26262a|P=PlantT,cBeanBag",
        "Waiting|Waiting room|Зал ожидания|144 96 52|tiles d8d4ca b0aa9c|panel e9e2d3 35602f 5f3d26|B=sVending,cCinema#35602f,sAtm|L=cCinema#35602f|R=sNews,sPhoneBox|M=cCinema#35602f@2,cCinema#35602f|N=4|W=WallClock,WorldMap,WallTv:26,pic:Mountains:28:20,Notice|V=L:None:30,R:None:30|H=LampBall:grid|P=xWheeled,PlantT,xSuitcase|D=R" };
    // ---- rooms put together from ready things ----
    /// <summary>
    /// A room is one line: "Id|English|Русский|width depth height|floor kind rgb rgb|wall kind rgb rgb rgb|B=...|L=...|...". The sizes are voxels of life size.
    /// B, L and R: what stands along the back, the left and the right wall (seen from the front): groups with "," between them are spread over the wall, things of a
    /// group ("+") stand side by side. "Name^a~b~c" puts small things on top, "=style:60^a~b" is a counter 60 long, "-12" a gap. C: a counter in front of the back
    /// wall, S: the stools at it. M: what fills the middle: "table and chair*4" is written "T2&amp;cShell*4", "table%seat" two seats with a table between, "desk&lt;chair" a chair in front of a thing at a wall.
    /// T: small things for the tables, W: what hangs on the walls ("pic:Cat:24:32" is a painting), V: windows with their curtains, H: lamps, P: plants for the
    /// corners, G: rugs, X: what stands free in the corners at the front. A small letter before a name is the list it comes from; "#aabbcc/ddeeff" after it gives
    /// its colours, "@2" turns it.
    /// </summary>
    static string AnyThing(string id)
    {
        var list = id.Length > 1 && char.IsLower(id[0]) ? ListOf(id[0]) : null; if (list != null) return Array.Find(list, s => s.StartsWith(id.Substring(1) + "|", StringComparison.Ordinal));
        return Array.Find(RoomThings, s => s.StartsWith(id + "|", StringComparison.Ordinal)) ?? Array.Find(TinyThings, s => s.StartsWith(id + "|", StringComparison.Ordinal));
    }
    sealed class Item { public string Id = "", Style = "", Line; public string[] Top = new string[0]; public int Main = -1, Second = -1, Turn; public double W, D, T, Face; public bool Gap, Counter, Bare; public double Scale = 1; public Item Chair; public string Pair; public double Deep => D + (Chair == null ? 0 : Chair.D - 4); }

    sealed class Room
    {
        public readonly double W, D, H; public readonly Hand h; public string Words = ""; public bool Glass = true, Small = true; public int Accent = -1, Wood = -1;
        readonly Pen g; readonly double u; readonly string line; readonly int seed; readonly bool[,] busy; readonly double[][] tall = new double[4][]; readonly List<double[]>[] hung = { new List<double[]>(), new List<double[]>(), new List<double[]>(), new List<double[]>() }; readonly List<double[]> tables = new List<double[]>(), lamps = new List<double[]>(); uint dice; double counterFront = -1;
        /// <summary>The inside of the room: W wide, D deep, H high, in voxels of life size; the pen's zero is the middle of its front edge on the floor.</summary>
        public Room(Hand h, string line, double w, double d, double high, int seed)
        {
            this.h = h; g = h.g; u = h.u; this.line = line; this.seed = seed; W = w; D = d; H = high; busy = new bool[(int)w + 2, (int)d + 2]; dice = (uint)(seed * 7919 + 101); h.seed = seed;
            for (int i = 0; i < 4; i++) tall[i] = new double[(int)Max(w, d) + 2];
        }
        int Next(int n) { dice = dice * 1103515245 + 12345; return n < 1 ? 0 : (int)((dice >> 16) % (uint)n); }
        public string Part(string name) { foreach (var s in line.Split('|')) if (s.StartsWith(name + "=", StringComparison.Ordinal)) return s.Substring(name.Length + 1); return ""; }
        static int I(double v) => (int)Floor(v + 0.5);

        // ---- reading ----
        Item Read(string s)
        {
            var o = new Item(); s = s.Trim(); if (s.Length == 0) return null; int sit = s.IndexOf('<'); if (sit > 0) { o.Chair = Read(s.Substring(sit + 1)); s = s.Substring(0, sit); }
            if (s.IndexOf('%') > 0) { o.Pair = s; Set(s, 0, 0, false, out double pw, out double pd); if (pw == 0) return null; o.W = pd; o.D = pw; o.T = 23; return o; } int up = s.IndexOf('^'); if (up >= 0) { o.Top = s.Substring(up + 1).Split('~'); s = s.Substring(0, up); }
            if (s[0] == '-') { o.Gap = true; o.W = s.Length > 1 ? Num(s.Substring(1)) : 0; return o; }
            int t = s.IndexOf('@'); if (t > 0) { o.Turn = s[t + 1] - '0'; s = s.Substring(0, t); }
            int c = s.IndexOf('#'); if (c > 0) { var q = s.Substring(c + 1).Split('/'); if (q[0].Length > 0) o.Main = Hex(q[0]); if (q.Length > 1) o.Second = Hex(q[1]); s = s.Substring(0, c); }
            if (s[0] == '=') { var q = s.Substring(1).Split(':'); o.Counter = true; o.Style = q[0]; o.W = Num(q[1]); o.D = q.Length > 2 ? Num(q[2]) : 16; o.T = 16; o.Id = "="; return o; }
            o.Id = s; o.Line = AnyThing(s); if (o.Line == null) return null; o.W = WideOf(o.Line); o.D = DeepOf(o.Line); o.T = Tall(o.Line, false); if (o.T > H - 1) { o.T = Tall(o.Line, false, true); o.Line = Without(o.Line, o.T - 1); o.Bare = true; if (o.T > H - 1 && H > 20) { o.Scale = (H - 1) / o.T; o.T = H - 1; o.W = Ceiling(o.W * o.Scale); o.D = Ceiling(o.D * o.Scale); } } if ((o.Turn & 1) == 1) { double e = o.W; o.W = o.D; o.D = e; } return o;
        }
        /// <summary>The thing without the loose parts that lie above the height top.</summary>
        static string Without(string thing, double top)
        {
            int at = thing.LastIndexOf('|'); var keep = new List<string>(); foreach (string s in thing.Substring(at + 1).Split(';')) { string t = s.Trim(); if (t.Length > 1 && t[0] == '+') { var q = t.Substring(1).TrimStart('!').Split(' '); if (q.Length > 2 && Num(q[1]) >= top) continue; } keep.Add(s); } return thing.Substring(0, at + 1) + string.Join(";", keep);
        }
        /// <summary>How high a thing is, or (middle) how high its middle is: where something may stand on it.</summary>
        public static double Tall(string thing, bool middle, bool bare = false)
        {
            var f = thing.Split('|'); double w = WideOf(thing) / 2, d = DeepOf(thing) / 2, top = 0;
            foreach (string s in f[4].Split(';'))
            {
                string t = s.Trim(); if (t.Length == 0) continue; if (t[0] == '+') { if (middle || bare) continue; t = t.Substring(1); } char k = t[0]; if (k == '!' || char.IsLetter(k)) t = t.Substring(1); else k = ' '; int cut = t.IndexOf('{'); if (cut >= 0) continue;
                var q = t.Split(' '); if (k == '!') { if (!middle) top = Max(top, Num(q[1]) + (q[4] == "1" ? 1 : q[5].Split('/').Length)); continue; }
                if (q[6][0] == '0') continue; double y = Num(q[1]), b = Num(q[4]); if (k == 'l') { if (!middle) top = Max(top, Max(y, b) + 1); continue; }
                int more = q[6].IndexOf('>'); if (more > 0) { var r = q[6].Substring(more + 1).Split('*'); double dy = Num(r[0].Split(',')[1]); if (dy > 0) y += dy * (Num(r[1]) - 1); }
                if (middle) { double x = Num(q[0]), z = Num(q[2]); if (x > w - 1 || x + Num(q[3]) < w + 1 || z > d - 1 || z + Num(q[5]) < d + 1) continue; }
                top = Max(top, y + b);
            }
            return top;
        }

        // ---- the floor and the walls as maps ----
        bool Free(double x0, double z0, double x1, double z1) { int a = I(x0 + W / 2), b = I(x1 + W / 2), c = I(z0), d = I(z1); if (a < 0 || c < 0 || b > I(W) || d > I(D)) return false; for (int x = a; x < b; x++) for (int z = c; z < d; z++) if (busy[x, z]) return false; return true; }
        void Take(double x0, double z0, double x1, double z1) { for (int x = Max(0, I(x0 + W / 2)); x < Min(I(W), I(x1 + W / 2)); x++) for (int z = Max(0, I(z0)); z < Min(I(D), I(z1)); z++) busy[x, z] = true; }
        double Long(int wall) => (wall & 1) == 0 ? W : D;
        /// <summary>A place at a wall (0 back, 1 left, 2 front, 3 right): s along it from the left of who looks at it, t from the wall.</summary>
        void Spot(int wall, double s, double t, out double x, out double z) { x = wall == 0 ? W / 2 - s : wall == 1 ? W / 2 - t : wall == 2 ? -W / 2 + s : -W / 2 + t; z = wall == 0 ? D - t : wall == 1 ? s : wall == 2 ? t : D - s; }
        bool FreeAt(int wall, double s, double w, double d) { Spot(wall, s, 0, out double x0, out double z0); Spot(wall, s + w, d, out double x1, out double z1); return Free(Min(x0, x1), Min(z0, z1), Max(x0, x1), Max(z0, z1)); }
        void TakeAt(int wall, double s, double w, double d, double high) { Spot(wall, s, 0, out double x0, out double z0); Spot(wall, s + w, d, out double x1, out double z1); Take(Min(x0, x1), Min(z0, z1), Max(x0, x1), Max(z0, z1)); for (int i = Max(0, I(s)); i < Min(tall[wall].Length, I(s + w)); i++) tall[wall][i] = Max(tall[wall][i], high); }

        // ---- putting ----
        void Put(Item it, double x, double y, double z, int turn)
        {
            if (it == null || it.Gap) return; if (it.Pair != null) { var keep = Turned; Turned = turn == 0; Set(it.Pair, x, z, true, out _, out _); Turned = keep; return; } if (it.Chair != null) { double off = it.D / 2 + it.Chair.D / 2 - 4; var b = h.At(x, y, z, turn).At(0, 0, -off, 2); b.seed = seed + Next(50); Lay(b, it.Chair.Line, it.Chair.Main, it.Chair.Second); } var q = h.At(x, y, z, turn + it.Turn); q.seed = seed + Next(50); if (it.Counter) { Counter(h.At(x, y, z, turn), it); return; }
            if (it.Bare) { q = new Hand(q, q.u * it.Scale); q.seed = seed; } Lay(q, it.Line, it.Main, it.Second); if (it.Top.Length > 0) OnTop(h.At(x, y, z, turn), it, Tall(it.Line, true), it.W, it.D);
        }
        bool Turned; // a pair of seats stands along the back wall
        // small things in a row on what is w wide and d deep
        void OnTop(Hand q, Item it, double top, double w, double d)
        {
            double all = 0; var some = new List<Item>(); foreach (string s in it.Top) { var o = Read(s); if (o == null) continue; if (all + o.W > w) continue; all += o.W; some.Add(o); } if (some.Count == 0) return; double gap = Min(16, (w - all) / some.Count), at = w / 2 - (w - all - gap * some.Count) / 2 - gap / 2;
            foreach (var o in some) { at -= o.W / 2; if (!o.Gap) { var b = q.At(at, top, o.D >= d ? 0 : Min(0.0, (d - o.D) / 2 - 1), o.Turn); b.seed = seed + Next(50); Lay(b, o.Line, o.Main, o.Second); } at -= o.W / 2 + gap; }
        }
        void Counter(Hand q, Item it)
        {
            string W0 = N2(it.W), D0 = N2(it.D), In = N2(it.W - 2); double w = it.W, d = it.D; int n8 = Max(1, (int)(w / 8)), n4 = Max(1, (int)(w / 4)); double o8 = Floor((w - n8 * 8) / 2);
            void Set(int a, int b, int c) => q.Set3('1', '2', '3', it.Main >= 0 ? it.Main : a).Set3('4', '9', '8', it.Second >= 0 ? it.Second : b).Set3('5', '7', '6', c);
            switch (it.Style)
            {
                case "tile": Set(0xf2efe8, 0x2f8f8c, 0x5f3d26); q.Draw(w, d, $"0 0 1 {W0} 2 {N2(d - 1)} k;0 2 1 {W0} 12 {N2(d - 1)} 1;0 5 1 {W0} 1 1 3;0 8 1 {W0} 1 1 3;0 11 1 {W0} 1 1 3;{o8 + 1} 2 1 1 12 1 3>4,0,0*{n4};0 9 1 {W0} 2 1 4;0 14 0 {W0} 2 {D0} 5"); break;
                case "arab": Set(0xf2efe8, 0x2f8f8c, 0xcf9f35); q.Draw(w, d, $"0 0 1 {W0} 2 {N2(d - 1)} N;0 2 1 {W0} 12 {N2(d - 1)} 1;0 2 1 {W0} 1 1 5;0 13 1 {W0} 1 1 5;0 14 0 {W0} 2 {D0} N;" + Row(n8, o8, "3 4 1 2 8 1 4;1 7 1 6 2 1 4;2 5 1 1 1 1 5;5 5 1 1 1 1 5;2 10 1 1 1 1 5;5 10 1 1 1 1 5;0 4 1 1 2 1 r;0 10 1 1 2 1 r")); break;
                case "diner": Set(0xb5342e, 0xf2efe8, 0xc3c6ca); q.Draw(w, d, $"0 0 1 {W0} 2 {N2(d - 1)} k;0 2 1 {W0} 12 {N2(d - 1)} 1;0 4 0 {W0} 1 1 5>0,3,0*3;0 14 0 {W0} 1 {D0} 5;0 15 0 {W0} 1 {D0} 4;0 14 0 {W0} 1 1 5"); break;
                case "white": Set(0xf2efe8, 0xc99a62, 0xcf9f35); q.Draw(w, d, $"0 0 1 {W0} 2 {N2(d - 1)} 4;0 2 1 {W0} 12 {N2(d - 1)} 1;{N2(o8)} 3 0 7 10 1 1>8,0,0*{n8};0 14 0 {W0} 2 {D0} 4"); break;
                case "stone": Set(0x8d9096, 0x484a50, 0xcf9f35); q.Draw(w, d, $"0 0 1 {W0} 14 {N2(d - 1)} 1;0 4 1 {W0} 1 1 3;0 9 1 {W0} 1 1 3;{N2(o8 + 2)} 0 1 1 4 1 3>8,0,0*{n8};{N2(o8 + 6)} 5 1 1 4 1 3>8,0,0*{n8};{N2(o8 + 3)} 10 1 1 4 1 3>8,0,0*{n8};0 14 0 {W0} 2 {D0} 4"); break;
                case "cup": Set(0xf2efe8, 0x5f3d26, 0x8d9096); { int n = Max(1, (int)Round(w / 14)); double p = Floor(w / n); q.Draw(w, d, $"0 0 2 {W0} 2 {N2(d - 2)} K;0 2 1 {W0} 12 {N2(d - 1)} 3;1 3 0 {N2(p - 2)} 10 2 1>{N2(p)},0,0*{n};{N2(p - 4)} 8 0 1 4 1 5>{N2(p)},0,0*{n};0 14 0 {W0} 2 {D0} 4"); } break;
                case "drawer": Set(0xc99a62, 0x5f3d26, 0xcf9f35); { int n = Max(1, (int)Round(w / 14)); double p = Floor(w / n); q.Draw(w, d, $"0 0 2 {W0} 2 {N2(d - 2)} K;0 2 1 {W0} 12 {N2(d - 1)} 3;1 3 1 {N2(p - 2)} 5 1 1>{N2(p)},0,0*{n};1 9 1 {N2(p - 2)} 4 1 1>{N2(p)},0,0*{n};{N2(Floor(p / 2) - 1)} 5 0 2 1 1 5>{N2(p)},0,0*{n};{N2(Floor(p / 2) - 1)} 11 0 2 1 1 5>{N2(p)},0,0*{n};0 14 0 {W0} 2 {D0} 4"); } break;
                case "brick": Set(0x96523f, 0x5f3d26, 0xcf9f35); q.Draw(w, d, $"0 0 1 {W0} 14 {N2(d - 1)} 1;0 2 1 {W0} 1 1 H;0 5 1 {W0} 1 1 H;0 8 1 {W0} 1 1 H;0 11 1 {W0} 1 1 H;{N2(o8 + 1)} 0 1 1 2 1 H>8,0,0*{n8};{N2(o8 + 5)} 3 1 1 2 1 H>8,0,0*{n8};{N2(o8 + 1)} 6 1 1 2 1 H>8,0,0*{n8};{N2(o8 + 5)} 9 1 1 2 1 H>8,0,0*{n8};{N2(o8 + 1)} 12 1 1 2 1 H>8,0,0*{n8};0 14 0 {W0} 2 {D0} 4"); break;
                case "gold": Set(0x26262a, 0xf2efe8, 0xcf9f35); q.Draw(w, d, $"0 0 1 {W0} 1 {N2(d - 1)} 5;0 1 1 {W0} 13 {N2(d - 1)} 1;{N2(o8 + 3)} 2 1 1 11 1 5>8,0,0*{n8};{N2(o8 + 5)} 2 1 1 11 1 5>8,0,0*{n8};0 13 0 {W0} 1 {D0} 5;0 14 0 {W0} 2 {D0} 4;l2 1 0 2 5 0 5"); break;
                default: Set(0x7a5232, 0x4a3020, 0xcf9f35); q.Draw(w, d, $"0 0 1 {W0} 2 {N2(d - 1)} 4;0 2 1 {W0} 12 {N2(d - 1)} 1;{N2(o8)} 3 0 6 10 1 2>8,0,0*{n8};{N2(o8 + 1)} 4 0 4 8 1 1>8,0,0*{n8};0 14 0 {W0} 2 {D0} 4"); break;
            }
            if (it.Top.Length > 0) OnTop(q, it, 16, w, d);
        }
        static string N2(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture);
        static string Row(int n, double from, string parts) { var o = new System.Text.StringBuilder(); foreach (string p in parts.Split(';')) { var q = p.Split(' '); o.Append(N2(Num(q[0]) + from)); for (int i = 1; i < 7; i++) o.Append(' ').Append(q[i]); o.Append($">8,0,0*{n};"); } return o.ToString(); }

        // things along a wall: groups spread over its free part
        void Along(int wall, string groups, double from = 0, double to = -1)
        {
            if (groups.Length == 0) return; var all = new List<List<Item>>(); foreach (string s in groups.Split(',')) { var o = new List<Item>(); foreach (string t in s.Split('+')) { var it = Read(t); if (it != null) o.Add(it); } if (o.Count > 0) all.Add(o); }
            if (to < 0) to = Long(wall); double Wide(List<Item> o) { double w = 0; foreach (var it in o) w += it.W; return w; }
            // the longest free piece
            double best = 0, at = 0, run = 0; for (double s = from; s <= to; s++) { if (s < to && FreeAt(wall, s, 1, 12)) run++; else { if (run > best) { best = run; at = s - run; } run = 0; } }
            double total; while (true) { total = 0; foreach (var o in all) total += Wide(o); if (all.Count == 0 || total + (all.Count - 1) * 2 <= best) break; if (all.Count == 1) { if (all[0].Count == 1) { if (all[0][0].Counter && best > 20) { all[0][0].W = Floor(best); continue; } return; } all[0].RemoveAt(all[0].Count - 1); continue; } all.RemoveAt(all.Count - 1); }
            if (all.Count == 0) return; double gap = all.Count > 1 ? Min(18, (best - total) / (all.Count - 1)) : 0, p = at + (best - total - gap * (all.Count - 1)) / 2;
            foreach (var o in all) { foreach (var it in o) { if (!it.Gap) { if (!FreeAt(wall, p, it.W, it.Deep)) { p += it.W; continue; } Spot(wall, p + it.W / 2, it.D / 2, out double x, out double z); Put(it, x, 0, z, wall); double top = it.T; foreach (string t in it.Top) { var e = Read(t); if (e != null && !e.Gap) top = Max(top, it.T + e.T); } TakeAt(wall, p, it.W, it.Deep, top); } p += it.W; } p += gap; }
        }
        // a table with chairs, or one thing; sizes with the chairs drawn up
        void Set(string s, double x, double z, bool draw, out double w, out double d)
        {
            var q = s.Split('&', '%'); var t = Read(q[0]); w = d = 0; if (t == null || t.Gap) return; if (q.Length == 1) { w = t.W; d = t.D; if (draw) { Put(t, x, 0, z, 0); Mark(x, z, t); } return; }
            var name = q[1].Split('*'); var c = Read(name[0]); int n = name.Length > 1 ? (int)Num(name[1]) : 2; if (c == null) return; double tuck = c.D > 15 ? 2 : 4;
            if (s.IndexOf('%') > 0) { w = Max(t.W, c.W); d = c.D * 2 + t.D - 2; if (!draw) return; double off = (t.D + c.D) / 2 - 1; if (Turned) { Put(c, x + off, 0, z, 1); Put(c, x - off, 0, z, 3); Put(t, x, 0, z, 1); } else { Put(c, x, 0, z - off, 2); Put(c, x, 0, z + off, 0); Put(t, x, 0, z, 0); } Dress(t, x, z); return; }
            int side = t.W > 30 ? Max(1, (int)((t.W - 2) / (c.W + 2))) : 1; bool ends = n >= side * 2 + 2 || t.W <= 30 && n != 1; bool rows = t.W > 30 || n > 2; if (n == 2 && t.W > 30) side = 1;
            w = t.W + (ends ? 2 * (c.D - tuck) : 0); d = t.D + (rows ? (n == 1 ? 1 : 2) * (c.D - tuck) : 0); if (!draw) return;
            if (n == 1) { Put(c, x, 0, z + (t.D + c.D) / 2 - tuck, 0); }
            else { if (rows) for (int i = 0; i < side; i++) { double p = side == 1 ? 0 : (i - (side - 1) / 2.0) * (t.W / side); Put(c, x + p, 0, z - (t.D + c.D) / 2 + tuck, 2); Put(c, x + p, 0, z + (t.D + c.D) / 2 - tuck, 0); } if (ends) { Put(c, x + (t.W + c.D) / 2 - tuck, 0, z, 1); Put(c, x - (t.W + c.D) / 2 + tuck, 0, z, 3); } }
            Put(t, x, 0, z, 0); Dress(t, x, z);
        }
        void Mark(double x, double z, Item t) { if (t.W > 14 && t.T <= 24) tables.Add(new[] { x, z, t.T }); }
        // cups and plates on a table
        void Dress(Item t, double x, double z)
        {
            tables.Add(new[] { x, z, t.T }); if (!Small || t.Top.Length > 0) return; var list = Part("T").Split(','); if (list[0].Length == 0) return; double top = Tall(t.Line, true); int n = Max(1, (int)(t.W / 16)); if (n == 1 && t.W >= 18) n = 2; if (u < 0.35) n = Max(1, n / 2);
            for (int i = 0; i < n; i++) { var it = Read(list[(Next(list.Length) + i) % list.Length]); if (it == null || it.D > t.D) continue; double p = (i - (n - 1) / 2.0) * (t.W - 4) / n; var q = h.At(x - p, top, z + (n == 2 ? (i == 0 ? -2 : 2) : Next(5) - 2), 0, Next(2) == 0); q.seed = seed + Next(50); Lay(q, it.Line, it.Main, it.Second); }
        }
        void Middle()
        {
            var sets = Part("M").Split(','); if (sets[0].Length == 0) return; int most = 99; string few = Part("N"); if (few.Length > 0) { var own = line.Split('|')[3].Split(' '); most = Max(1, (int)Round(Num(few) * W * D / (Num(own[0]) - 4) / (Num(own[1]) - 2))); } double sw = 0, sd = 0; foreach (string s in sets) { Set(s, 0, 0, false, out double w, out double d); sw = Max(sw, w); sd = Max(sd, d); } if (sw == 0) return;
            double x0 = -W / 2, x1 = W / 2, z0 = 2, z1 = D, mx = 0; for (int pass = 0; pass < 2; pass++) { z1 = D; double half = pass == 0 ? 4 : Min(sw / 2, (x1 - x0) / 2 - 1); while (z1 > z0 + 8 && !Free(mx - half, z1 - 1, mx + half, z1)) z1--; double za = z1 * 0.2, zb = z1 * 0.8; x0 = -W / 2; x1 = W / 2; while (x0 < mx && !Free(x0, za, x0 + 1, zb)) x0++; while (x1 > mx && !Free(x1 - 1, za, x1, zb)) x1--; mx = (x0 + x1) / 2; } double gap = 7, rx = x1 - x0 - 4, rz = z1 - z0 - 5;
            int nx = Max(0, (int)((rx + gap) / (sw + gap))), nz = Max(0, (int)((rz + gap) / (sd + gap))); if (nx * nz == 0) { foreach (string s in sets) { Set(s, 0, 0, false, out double w, out double d); if (w <= rx && d <= rz) { sw = w; sd = d; nx = Max(1, (int)((rx + gap) / (sw + gap))); nz = Max(1, (int)((rz + gap) / (sd + gap))); sets = new[] { s }; break; } } if (nx * nz == 0) return; }
            nx = Min(nx, 6); nz = Min(nz, 6); while (nx * nz > most && nx * nz > 1) if (nx > nz && (nx - 1) * nz >= most || nz == 1) nx--; else if (nx > 1 && (nx - 1) * nz >= most && nx >= nz) nx--; else nz--; double gx = nx > 1 ? Min(20, (rx - nx * sw) / (nx - 1)) : 0, gz = nz > 1 ? Min(18, (rz - nz * sd) / (nz - 1)) : 0; int k = 0;
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { string s = sets[k++ % sets.Length]; if (s == "-") continue; double x = (x0 + x1) / 2 + ((nx - 1) / 2.0 - i) * (sw + gx), z = z1 - 5 - (rz - nz * sd - (nz - 1) * gz) / 2 - sd / 2 - j * (sd + gz); Set(s, x, z, false, out double w, out double d); if (w == 0 || !Free(x - w / 2, z - d / 2, x + w / 2, z + d / 2)) continue; Set(s, x, z, true, out w, out d); Take(x - w / 2 - 2, z - d / 2 - 2, x + w / 2 + 2, z + d / 2 + 2); }
        }

        // ---- on the walls ----
        /// <summary>Finds where a thing w by high can hang, as near the height y as it goes: the middle of the longest free piece.</summary>
        bool Hang(double w, double high, double y, double least, int only, out int wall, out double s, out double at)
        {
            double best = -1; wall = 0; s = at = 0; foreach (int k in new[] { 0, 1, 3 })
            {
                if (only >= 0 && k != only) continue; double from = 0, len = Long(k); for (double p = 1; p <= len; p++)
                {
                    double low = Max(y, least); bool on = p < len - 1; if (on) { double top = tall[k][I(p)] + 1; if (top > low) low = top; on = low + high <= H - 1 && low <= y + 12; if (on) foreach (var q in hung[k]) if (p + 1 > q[0] - 2 && p < q[1] + 2 && low < q[3] + 1 && low + high > q[2] - 1) { on = false; break; } }
                    if (on) { if (from == 0) from = p; continue; }
                    if (from > 0) { double run = p - from, score = (run - w) * (k == 0 ? 1.25 : 1); if (run >= w + 1 && score > best) { best = score; wall = k; s = from + (run - w) / 2; } from = 0; }
                }
            }
            if (best < 0) return false; at = Max(y, least); for (int i = I(s); i < I(s + w); i++) at = Max(at, tall[wall][Min(i, tall[wall].Length - 1)] + 1); if (at + high > H - 1) return false; foreach (var q in hung[wall]) if (s + w > q[0] - 1 && s < q[1] + 1 && at < q[3] && at + high > q[2]) return false; hung[wall].Add(new[] { s, s + w, at, at + high }); return true;
        }
        void Walls()
        {
            foreach (string s in Part("V").Split(',')) { if (s.Length == 0) continue; var q = s.Split(':'); int only = q[0].IndexOf('L') >= 0 ? 1 : q[0].IndexOf('R') >= 0 ? 3 : q[0].IndexOf('B') >= 0 ? 0 : -1; if (only == 1 && InnerLeft || only == 3 && InnerRight) only = 0; if (only == 0 && NoBack) continue; double w = q.Length > 2 ? Num(q[2]) : 28, high = Min(H - 18, 24); if (Hang(w + 6, high + 4, 15, 13, only, out int wall, out double at, out double y)) Window(wall, at + 3, y + 1, w, high, q.Length > 1 ? q[1] : "None", q.Length > 3 ? Hex(q[3]) : Accent); }
            foreach (string s in Part("W").Split(','))
            {
                if (s.Length == 0) continue; var p = s.Split(':'); int wall; double at, y;
                if (p[0] == "pic") { double w = Num(p[2]), high = Num(p[3]); bool set = p.Length > 5; if (!Hang(w + 2, high + 2, set ? Num(p[5]) : Max(18, 27 - high / 2), 2, set ? 0 : -1, out wall, out at, out y)) continue; Picture(wall, at + 1, y + 1, w, high, p[1], p.Length > 4 ? Hex(p[4]) : 0x5f3d26); continue; }
                if (p[0] == "neon" || p[0] == "sign")
                {
                    string words = Words.Length > 0 && p.Length < 5 ? Words : p[1]; var rows = Letters(words); double w = 0; foreach (string r in rows) w = Max(w, r.Length); double one = Max(1, I(u)) / u, bw = w * one + 6, bh = rows.Length * one + 6; if (!Hang(bw, bh, Max(20, H - bh - 4), 2, 0, out wall, out at, out y) && !Hang(bw, bh, 24, 2, -1, out wall, out at, out y)) continue;
                    Spot(wall, at + bw / 2, 1, out double nx, out double nz); var q = h.At(nx, y, nz, wall); int rgb = p.Length > 2 ? Hex(p[2]) : 0xff5fa2, back = p.Length > 3 ? Hex(p[3]) : 0x1c1c20; q.Set('1', back).Set('2', p[0] == "neon" ? Blend(back, rgb, 0.4) : back); q.Draw(bw, 2, $"0 0 1 {N2(bw)} {N2(bh)} 1 1;1 1 1 {N2(bw - 2)} {N2(bh - 2)} 1 2"); Write(q, rows, (int)w, I(3 * u), -I(u), rgb); continue;
                }
                var it = Read(p[0]); if (it == null) continue; double low = p.Length > 1 ? Num(p[1]) : it.T > 30 ? 6 : it.T < 9 ? H - it.T - 5 : Max(18, 30 - it.T / 2); if (it.D > 6 && it.T <= 30) low = Max(low, 26); low = Min(low, H - 2 - it.T); if (low < 0 || !Hang(it.W, it.T, low, 2, p.Length > 2 ? (int)Num(p[2]) : -1, out wall, out at, out y)) continue; Spot(wall, at + it.W / 2, it.D / 2, out double x, out double z); Put(it, x, y, z, wall);
            }
        }
        /// <summary>Rows of # as letters, a voxel (from life size on: I(u) voxels) for each, the lowest row at y, its front at z.</summary>
        public static void Write(Hand q, string[] rows, int wide, int y, int z, int rgb) { int k = Max(1, I(q.u)); byte c = q.g.C(rgb); int x0 = wide * k / 2; for (int j = 0; j < rows.Length; j++) for (int i = 0; i < rows[j].Length; i++) if (rows[j][i] == '#') q.g.Box(x0 - (i + 1) * k, y + (rows.Length - 1 - j) * k, z, x0 - i * k, y + (rows.Length - j) * k, z + k, c); }
        void Picture(int wall, double s, double y, double w, double high, string kind, int frame)
        {
            Spot(wall, s + w / 2, 0, out double x, out double z); var q = h.At(x, y, z, wall); int W1 = Max(4, I(w * u)), H1 = Max(4, I(high * u)); var c = new Canvas(W1, H1, 1, seed + I(s)); c.Paint(kind); byte rim = g.C(frame), rim2 = g.C(Tint(frame, 1.25)); int x0 = -(W1 / 2), t = Max(1, I(u)), z0 = -t; var pen = q.g; pen.Near[0] = Max(pen.Near[0], 40);
            for (int i = 0; i < W1; i++) for (int j = 0; j < H1; j++) pen.Box(x0 + W1 - 1 - i, j, z0 + 1, x0 + W1 - i, j + 1, 1, pen.C(c[i, j])); pen.Box(x0 - t, -t, z0, x0 + W1 + t, 0, 1, rim); pen.Box(x0 - t, H1, z0, x0 + W1 + t, H1 + t, 1, rim2); pen.Box(x0 - t, 0, z0, x0, H1, 1, rim); pen.Box(x0 + W1, 0, z0, x0 + W1 + t, H1, 1, rim); pen.Near[0] = near;
        }
        public readonly List<double[]>[] Holes = { new List<double[]>(), new List<double[]>(), new List<double[]>(), new List<double[]>() }; public bool Hole(int wall, double s, double y) { foreach (var q in Holes[wall]) if (s > q[0] && s < q[1] && y > q[2] && y < q[3]) return true; return false; }
        public int near; public double Thick = 2; // of the walls
        void Window(int wall, double s, double y, double w, double high, string cloth, int rgb)
        {
            Holes[wall].Add(new[] { s - 2, s + w + 2, y - 2, y + high + 2 }); Spot(wall, s + w / 2, 0, out double x, out double z); var q = h.At(x, y, z, wall); if (rgb < 0) rgb = 0xb5342e; q.Set3('1', '2', '3', rgb).Set3('4', '9', '8', 0xf2efe8).Set('5', 0xcf9f35).Set('6', 0xa9d3df).Set('7', 0xc3e2ea); string W0 = N2(w), H0 = N2(high); double half = Floor(w / 2);
            // the hole in the wall behind (the wall is 2 thick), then the frame and the glass in it
            q.Draw(w, 0, $"0 0 -2 {W0} {H0} {N2(4 + Thick)} 0;0 0 0 {W0} {H0} {N2(Thick)} 4;2 2 -2 {N2(w - 4)} {N2(high - 4)} {N2(4 + Thick)} 0" + (Glass ? $";2 2 1 {N2(w - 4)} {N2(high - 4)} 1 6;4 5 1 2 {N2(high - 12)} 1 7;{N2(half + 5)} 7 1 2 {N2(high - 14)} 1 7" : "") + $";{N2(half - 1)} 2 0 2 {N2(high - 4)} 2 4;2 {N2(Floor(high * 0.62))} 0 {N2(w - 4)} 1 2 4;-1 -1 -2 {N2(w + 2)} 1 4 4"); double top = Min(high + 3, H - y - 1); string T = N2(top);
            switch (cloth)
            {
                case "Straight": case "Long": { double low = cloth == "Long" ? -y + 1 : -4; string L = N2(top - low - 1), Y = N2(low); q.Draw(w + 6, 0, $"-1 {N2(top - 1)} -3 {N2(w + 8)} 1 1 5;0 {Y} -3 2 {L} 1 1>4,0,0*2;2 {Y} -2 2 {L} 1 3>4,0,0*2;{N2(w + 4)} {Y} -3 2 {L} 1 1>-4,0,0*2;{N2(w + 2)} {Y} -2 2 {L} 1 3>-4,0,0*2;0 {Y} -3 8 1 2 2p;{N2(w - 2)} {Y} -3 8 1 2 2p;0 {N2(top - 1)} -2 1 1 2 5m"); break; }
                case "Tied": q.Draw(w + 6, 0, $"-1 {N2(top - 1)} -3 {N2(w + 8)} 1 1 5;0 {N2(top - 1)} -2 1 1 2 5m;0 {N2(top - 7)} -3 {N2(half + 1)} 6 2 1m;0 {N2(top - 12)} -3 {N2(Floor(half * 0.7))} 5 2 3m;0 {N2(top - 17)} -3 {N2(Floor(half * 0.45))} 5 2 1m;0 8 -3 4 {N2(Max(1, top - 25))} 2 3m;0 6 -4 5 2 3 5m;0 -3 -3 6 9 2 1m;2 -3 -3 1 {N2(top - 6)} 1 3m"); break;
                case "Cafe": q.Draw(w + 2, 0, $"0 {N2(Floor(high * 0.55))} -3 {N2(w + 2)} 1 1 5;0 {N2(Floor(high * 0.55))} -2 1 1 2 5m;0 0 -3 {N2(w + 2)} {N2(Floor(high * 0.55))} 1 1;2 0 -3 1 {N2(Floor(high * 0.55))} 1 3>4,0,0*{(int)(w / 4)};0 0 -3 {N2(w + 2)} 1 1 4;0 {N2(high - 3)} -3 {N2(w + 2)} 5 1 1;0 {N2(high - 3)} -3 {N2(w + 2)} 1 1 4;2 {N2(high - 2)} -3 1 4 1 3>4,0,0*{(int)(w / 4)};0 {N2(high + 1)} -2 1 1 2 1m"); break;
                case "Blind": q.Draw(w + 2, 0, $"0 {N2(high)} -2 {N2(w + 2)} 2 2 4;0 {N2(Floor(high * 0.4))} -2 {N2(w + 2)} 1 2 4>0,2,0*{(int)(high * 0.3)};3 {N2(Floor(high * 0.4))} -2 1 {N2(Ceiling(high * 0.6))} 1 5m"); break;
                case "Roman": q.Draw(w + 2, 0, $"0 {N2(high)} -2 {N2(w + 2)} 2 2 5;0 {N2(Floor(high * 0.45))} -1 {N2(w + 2)} {N2(Ceiling(high * 0.55))} 1 1;0 {N2(Floor(high * 0.45))} -2 {N2(w + 2)} 2 1 1>0,4,0*{(int)(high * 0.14)};0 {N2(Floor(high * 0.45))} -2 {N2(w + 2)} 1 1 2"); break;
            }
        }

        // ---- on the ceiling ----
        void Lamps(bool ceiling)
        {
            foreach (string s in Part("H").Split(','))
            {
                if (s.Length == 0) continue; var q = s.Split(':'); var it = Read(q[0]); if (it == null) continue; var at = new List<double[]>(); string where = q.Length > 1 ? q[1] : "tables";
                if (where == "tables" && tables.Count > 0) at.AddRange(tables); else if (where == "bar" && counterFront > 0) { int n = Max(1, (int)(counterWide / 26)); for (int i = 0; i < n; i++) at.Add(new[] { counterAt + ((n - 1) / 2.0 - i) * 26, counterFront + 8, 16 }); } else if (where == "bar") continue;
                if (at.Count == 0) { int nx = Max(1, (int)(W / Max(56, it.W + 20))), nz = Max(1, (int)(D / Max(60, it.D + 24))); if (where == "one") nx = nz = 1; for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) at.Add(new[] { ((nx - 1) / 2.0 - i) * W / nx, D * (j + 0.5) / nz, 0.0 }); }
                double y = H - it.T; var beams = new List<double>(); foreach (var p in at) { double low = p.Length > 2 && where != "one" ? p[2] + 12 : 26; if (y < low || Abs(p[0]) + it.W / 2 > W / 2 - 1 || p[1] - it.D / 2 < 1 || p[1] + it.D / 2 > D - 1) continue; bool near1 = false; foreach (var o in lamps) if (Abs(o[0] - p[0]) < it.W + 2 && Abs(o[1] - p[1]) < it.D + 2) near1 = true; if (near1) continue; lamps.Add(p); double drop = 0; Put(it, p[0], y - drop, p[1], 0); if (!ceiling && !beams.Exists(b => Abs(b - p[1]) < 1.5)) beams.Add(p[1]); }
                if (!ceiling) foreach (double z in beams) { var b = h.At(0, H, z); b.Set('1', Beams).Set('2', Tint(Beams, 0.85)); b.Draw(W, 2, $"0 0 0 {N2(W)} 2 2 1;0 0 0 {N2(W)} 1 2 2"); }
            }
        }
        public int Beams = 0x5f3d26; public string Doors; /* instead of D= */ public bool InnerLeft, InnerRight, NoBack, Hanging; // Hanging: nothing goes on the walls; a neighbour behind the wall: no windows in it

        public void Fill(bool ceiling)
        {
            near = g.Near[0]; string door = Doors ?? Part("D"); foreach (char c0 in door) Door(c0 == 'R' ? 3 : 1);
            Along(0, Part("B")); string c = Part("C"); if (c.Length > 0) Bar(c);
            Along(1, Part("L")); Along(3, Part("R")); foreach (string s in Part("G").Split(',')) if (s.Length > 0) Rug(s);
            Middle(); foreach (string s in Part("P").Split(',')) { var it = Read(s); if (it == null) continue; foreach (var p in new[] { new[] { W / 2 - it.W / 2 - 1, D - it.D / 2 - 1 }, new[] { -W / 2 + it.W / 2 + 1, D - it.D / 2 - 1 }, new[] { W / 2 - it.W / 2 - 1, it.D / 2 + 2 }, new[] { -W / 2 + it.W / 2 + 1, it.D / 2 + 2 }, new[] { W / 2 - it.W / 2 - 1, D / 2 }, new[] { -W / 2 + it.W / 2 + 1, D / 2 } }) if (Free(p[0] - it.W / 2, p[1] - it.D / 2, p[0] + it.W / 2, p[1] + it.D / 2)) { Put(it, p[0], 0, p[1], 0); Take(p[0] - it.W / 2, p[1] - it.D / 2, p[0] + it.W / 2, p[1] + it.D / 2); for (int k = 0; k < 4; k += k == 1 ? 2 : 1) if (k != 2) { double along = k == 0 ? W / 2 - p[0] : k == 1 ? p[1] : D - p[1], off = k == 0 ? D - p[1] : k == 1 ? W / 2 - p[0] : p[0] + W / 2; if (off < it.D) for (int i = Max(0, I(along - it.W / 2)); i < Min(tall[k].Length, I(along + it.W / 2)); i++) tall[k][i] = Max(tall[k][i], it.T); } break; } }
            if (!Hanging) Walls(); Lamps(ceiling);
        }
        // the counter in front of the back wall: a group of things side by side, stools at its longest part
        void Bar(string c)
        {
            double back = 0; for (int i = 0; i < I(W); i++) for (int z = I(D * 0.55); z < I(D); z++) if (busy[i, z]) { back = Max(back, D - z); break; } var all = new List<Item>(); double w = 0, deep = 0; foreach (string s in c.Split('+')) { var it = Read(s); if (it == null) continue; if (w + it.W > W - 16) { if (!it.Counter || W - 16 - w < 20) continue; it.W = Floor(W - 16 - w); } all.Add(it); w += it.W; deep = Max(deep, it.D); } if (all.Count == 0) return;
            double z1 = D - back - 13, front = z1 - deep; string at = Part("CS"); if (front < 14) { Along(0, c); return; } double x = at == "L" ? W / 2 - 2 : at == "R" ? -W / 2 + w + 2 : w / 2, left = x; var st = Read(Part("S"));
            foreach (var it in all) { x -= it.W / 2; if (!it.Gap) { Put(it, x, 0, front + it.D / 2 + (it.Counter ? deep - it.D : 0) * 0, 0); if (it.Counter && st != null && front > st.D + 8) { int n = Max(1, (int)(it.W / (st.W + 5))); for (int i = 0; i < n; i++) Put(st, x + ((n - 1) / 2.0 - i) * it.W / n, 0, front - st.D / 2 + 1, 2); } } x -= it.W / 2; }
            Take(left - w, front - (st != null && front > st.D + 8 ? st.D + 3 : 5), left, D); counterFront = front; counterAt = left - w / 2; counterWide = w;
        }
        double counterAt, counterWide;
        void Door(int wall)
        {
            double s = wall == 1 ? 5 : D - 23; Spot(wall, s + 9, 0, out double x, out double z); var q = h.At(x, 0, z, wall); q.Set3('1', '2', '3', Wood >= 0 ? Wood : 0x7a5232).Set('5', 0xcf9f35).Set('4', 0xf2efe8); double high = Min(35, H - 4); Holes[wall].Add(new[] { s - 1, s + 19, -1, high + 3 });
            q.Draw(18, 0, $"0 0 -2 18 {N2(high + 2)} {N2(4 + Thick)} 0;0 0 -1 18 {N2(high + 2)} {N2(1 + Thick)} 4;2 0 -1 14 {N2(high)} {N2(1 + Thick)} 0;2 0 0 14 {N2(high)} 1 1;4 3 0 10 {N2(Floor(high * 0.4))} 1 3;4 {N2(Floor(high * 0.5))} 0 10 {N2(Floor(high * 0.4))} 1 3;13 {N2(Floor(high * 0.45))} -1 1 2 1 5"); for (int i = I(s); i < I(s + 18); i++) tall[wall][i] = 99; TakeAt(wall, s, 18, 12, 99); hung[wall].Add(new[] { s - 1, s + 19, 0, high + 3 });
        }
        // painted into the floor
        void Rug(string s)
        {
            var q = s.Split(':'); double w = Min(W - 8, Num(q[1])), d = Min(D - 8, Num(q[2])), cx = q.Length > 5 ? Num(q[5]) * W / 2 : 0, cz = q.Length > 6 ? Num(q[6]) * D : D * 0.46; int a = q.Length > 3 && q[3].Length > 0 ? Hex(q[3]) : Accent >= 0 ? Accent : 0xb5342e, b = q.Length > 4 && q[4].Length > 0 ? Hex(q[4]) : 0xe6d7b4; byte c1 = g.C(a), c2 = g.C(b), c3 = g.C(Tint(a, 0.75)); bool round = q[0] == "round"; int x0 = I((cx - w / 2) * u), x1 = I((cx + w / 2) * u), z0 = I((cz - d / 2) * u), z1 = I((cz + d / 2) * u), t = Max(1, I(u));
            for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++)
                {
                    double px = (x + 0.5) / u - cx, pz = (z + 0.5) / u - cz, rx = w / 2 - Abs(px), rz = d / 2 - Abs(pz), e = Min(rx, rz), far = Sqrt(Sq(px / (w / 2)) + Sq(pz / (d / 2))); if (round && far > 1) continue; if (round) e = (1 - far) * Min(w, d) / 2; byte c;
                    switch (q[0]) { case "stripe": c = (int)Floor((px + 400) / 4) % 2 == 0 ? c1 : c2; break; case "check": c = ((int)Floor((px + 400) / 6) + (int)Floor((pz + 400) / 6)) % 2 == 0 ? c1 : c2; break; case "round": c = (int)(e / 3) % 3 == 1 ? c2 : (int)(e / 3) % 3 == 2 ? c3 : c1; break; case "plain": c = e < 2 ? c3 : c1; break; default: { double m = Abs(px) / 7 + Abs(pz) / 7, f = m - Floor(m); c = e < 1 ? c3 : e < 3 ? c1 : e < 4 ? c2 : e < 6 ? c3 : f < 0.22 ? c2 : f > 0.8 ? c3 : c1; break; } }
                    g.Box(x, -t, z, x + 1, 0, z + 1, c);
                }
        }
    }

    // ---- the shell of a room ----
    /// <summary>The colour of a floor at x, z, in voxels of life size.</summary>
    static int FloorAt(string kind, int a, int b, double x, double z, int seed)
    {
        int X = (int)Floor(x + 2000), Z = (int)Floor(z + 2000); int H1(int i, int j) { uint n = (uint)(i * 374761393 + j * 668265263 + seed * 97); n = (n ^ n >> 13) * 1274126177u; return (int)((n ^ n >> 16) & 1023); }
        switch (kind)
        {
            case "planks": { int row = X / 5, off = H1(row, 1) % 24, k = H1(row, (Z + off) / 24); return X % 5 == 4 || (Z + off) % 24 == 0 ? Tint(a, 0.72) : k % 3 == 0 ? Tint(a, 1.1) : k % 3 == 1 ? a : Tint(a, 0.91); }
            case "herring": { int p = (X + Z) / 12, q = (X - Z + 6000) / 4; return ((X + Z) / 12 & 1) == 0 ? (((X - Z + 6000) % 8) < 4 ? a : Tint(a, 0.88)) : (((X - Z + 6000) % 8) < 4 ? Tint(a, 1.08) : Tint(a, 0.96 - 0.03 * ((p + q) & 1))); }
            case "check": return ((X / 8 + Z / 8) & 1) == 0 ? a : b;
            case "tiles": return X % 8 == 7 || Z % 8 == 7 ? b : (H1(X / 8, Z / 8) & 3) == 0 ? Tint(a, 0.95) : a;
            case "mosaic": { int i = X % 16, j = Z % 16, d = Abs(i - 8) + Abs(j - 8); return d < 3 ? b : d == 7 || d == 8 ? b : i == 0 || j == 0 ? Tint(b, 0.8) : (i < 3 || i > 13) && (j < 3 || j > 13) ? Blend(a, b, 0.5) : a; }
            case "tatami": { int row = Z / 16, i = (X + (row & 1) * 16) % 32; return Z % 16 == 0 || i == 0 ? b : (Z & 1) == 0 ? a : Tint(a, 0.95); }
            case "carpet": return (H1(X, Z) & 7) == 0 ? Tint(a, 0.9) : a;
            case "stone": { int row = Z / 10, i = (X + H1(row, 3) % 14); return Z % 10 == 9 || i % 14 == 13 ? b : H1(i / 14, row) % 4 == 0 ? Tint(a, 0.9) : H1(i / 14, row) % 4 == 1 ? Tint(a, 1.07) : a; }
            case "mats": return X % 32 == 0 || Z % 32 == 0 ? Tint(b, 0.8) : ((X / 32 + Z / 32) & 1) == 0 ? a : b;
            default: return (H1(X / 3, Z / 3) & 7) == 0 ? Tint(a, 0.95) : a;
        }
    }
    /// <summary>The colour of a wall: s along it, y up from the floor of a room H high. a: the wall, b: its lower part, c: skirting and rails.</summary>
    static int WallAt(string kind, int a, int b, int c, double s, double y, double H, int seed)
    {
        int S = (int)Floor(s + 2000), Y = (int)Floor(y); if (y < 3 && kind != "tiled" && kind != "brick" && kind != "log") return y >= 2 ? Tint(c, 1.12) : c; if (y > H - 2) return kind == "log" ? a : c;
        switch (kind)
        {
            case "panel": if (y < 15) return y >= 14 ? Tint(c, 1.12) : S % 10 == 0 ? Tint(b, 0.78) : S % 10 > 2 && S % 10 < 9 && Y > 4 && Y < 13 ? Tint(b, 1.08) : b; return a;
            case "boards": if (y < 17) return y >= 16 ? c : S % 4 == 0 ? Tint(b, 0.82) : b; return a;
            case "stripe": return S % 8 < 4 ? a : b;
            case "paper": { int i = S % 10, j = (Y + (S / 10 & 1) * 5) % 10; int d = Abs(i - 5) + Abs(j - 5); return d < 2 ? b : d == 3 && (i == 5 || j == 5) ? Tint(b, 1.1) : a; }
            case "tiled": if (y < 24) return y >= 23 ? c : S % 6 == 5 || Y % 6 == 5 ? Tint(b, 0.86) : b; return a;
            case "brick": { int row = Y / 4, i = (S + (row & 1) * 4) % 8; return Y % 4 == 3 || i == 7 ? b : ((S + (row & 1) * 4) / 8 * 7 + row * 5 + seed) % 5 == 0 ? Tint(a, 0.86) : (row * 3 + (S + (row & 1) * 4) / 8) % 4 == 0 ? Tint(a, 1.1) : a; }
            case "log": return Y % 6 == 5 ? Tint(a, 0.7) : Y % 6 == 0 ? Tint(a, 1.1) : a;
            case "shoji": { int i = S % 32; if (i < 2) return c; return y >= 38 ? a : y >= 36 || y >= 11 && y < 12 ? c : y < 11 ? (i % 15 == 2 || i == 31 ? c : b) : i % 8 == 1 || Y % 8 == 3 ? c : a; }
            case "half": return y < 20 ? b : y < 21 ? c : a;
            case "stars": return (S * 7 + Y * 13 + S * Y) % 53 == 0 ? b : a;
            default: return a;
        }
    }
    // ---- a room as a generator ----
    static readonly string[] OutKinds = { "plain|Plaster|Штукатурка", "brick|Brick|Кирпич", "boards|Boards|Доски", "stone|Stone|Камень", "log|Logs|Брёвна", "timber|Half-timbered|Фахверк", "sheet|Sheet metal|Профлист" };
    static readonly int[] OutColours = { 0xb9a48a, 0x96523f, 0xa9b8a4, 0xa39c8e, 0xa87f52, 0xeadfc8, 0x8fa3b0 };
    /// <summary>The colour of an outer wall: s along it, y up, both in voxels of life size.</summary>
    static int OutAt(string kind, int a, double s, double y, int seed)
    {
        int S = (int)Floor(s + 2000), Y = (int)Floor(y + 96); switch (kind)
        {
            case "brick": return WallAt("brick", a, Blend(a, 0xe6dccb, 0.4), a, s, y + 96, 9999, seed);
            case "boards": return Y % 5 == 4 ? Tint(a, 0.78) : Y % 5 == 0 ? Tint(a, 1.07) : a;
            case "log": return Y % 6 == 5 ? Tint(a, 0.7) : Y % 6 == 0 ? Tint(a, 1.1) : a;
            case "stone": { int row = Y / 8, i = S + (row * 7 + seed) % 5 * 3; return Y % 8 == 7 || i % 15 == 14 ? Tint(a, 0.76) : (i / 15 * 5 + row * 3) % 4 == 0 ? Tint(a, 0.92) : (i / 15 * 3 + row * 7) % 5 == 0 ? Tint(a, 1.08) : a; }
            case "timber": { int i = S % 24, j = Y % 24; return i < 3 || j < 3 || (S / 24 + Y / 24) % 3 == 0 && Abs(i - j) < 2 || (S / 24 + Y / 24) % 3 == 1 && Abs(i + j - 26) < 2 ? 0x5f3d26 : a; }
            case "sheet": return S % 4 == 0 ? Tint(a, 0.8) : S % 4 == 2 ? Tint(a, 1.08) : a;
            default: return a;
        }
    }
    /// <summary>How the shell of a room is to look; null or below zero: as its line says.</summary>
    sealed class Look { public string View = "Open", Wall, Floor, Words = ""; public int WallMain = -1, WallSecond = -1, FloorMain = -1, Accent = -1, Outside = 0xb9a48a; public string OutKind = "plain", Doors; public bool InnerLeft, InnerRight, Storey, NoBack; // Storey: a floor of a house, H is the inside height, another floor lies on the walls; NoBack: no windows in the back wall
        public bool Ceiling, Glass = true, Small = true, Shell = true; }
    /// <summary>A room W by D by H outside, the middle of its front edge (the floor on which one stands) at the zero of the hand.</summary>
    static Room DrawRoom(Hand h, string line, double W, double D, double H, Look k, int seed)
    {
        var f = line.Split('|'); var fl = f[4].Split(' '); var wl = f[5].Split(' '); string floor = k.Floor ?? fl[0], wall = k.Wall ?? wl[0]; int fa = k.FloorMain >= 0 ? k.FloorMain : Hex(fl[1]), fb = fl.Length > 2 ? Hex(fl[2]) : Tint(fa, 0.8), wa = k.WallMain >= 0 ? k.WallMain : Hex(wl[1]), wb = k.WallSecond >= 0 ? k.WallSecond : Hex(wl[2]), wc = Hex(wl[3]);
        bool closed = k.View == "Shop" || k.View == "House", none = k.View == "None"; double u = h.u; int I(double v) => (int)Floor(v + 0.5); int t = Max(2, I(2 * u)); double th = t / u, w = W - 2 * th, d = D - (closed ? 2 : 1) * th, high = k.Storey ? H : H - (k.Ceiling ? 2 : 1) * th; var g = h.g; int x0 = I(-w / 2 * u), x1 = I(w / 2 * u), z1 = I(d * u), y1 = Max(3, I(high * u)), top = k.Ceiling ? y1 + t : y1, z0 = closed ? -t : 0;
        if (!none)
        {
            byte under = g.C(k.Storey ? 0xf2efe8 : Tint(fa, 0.8)), cap = g.C(wc); for (int x = x0 - t; x < x1 + t; x++) for (int z = z0; z < z1 + t; z++) { if (k.Storey && (z >= z1 || x >= x1 && !k.InnerLeft || x < x0 && !k.InnerRight)) { for (int y = -t; y < 0; y++) g.Set(x, y, z, g.C(OutAt(k.OutKind, k.Outside, (z >= z1 ? x1 - x - 0.5 : z + 0.5) / u, (y + 0.5) / u, seed))); continue; } g.Box(x, -t, z, x + 1, -1, z + 1, under); bool rim = x < x0 || x >= x1 || z >= z1 || z < 0; g.Box(x, -1, z, x + 1, 0, z + 1, rim && !k.Storey ? g.C(Tint(k.Outside, 0.78)) : g.C(FloorAt(floor, fa, fb, (x + 0.5) / u, (z + 0.5) / u, seed))); }
            byte Out(double s, double y) => g.C(wall == "log" && k.OutKind == "plain" ? WallAt("log", wa, wb, wc, s, y, high, seed) : OutAt(k.OutKind, k.Outside, s, y, seed)); bool two = k.View == "Corner";
            for (int y = 0; y < top; y++)
            {
                double Y = (y + 0.5) / u; for (int x = x0 - t; x < x1 + t; x++) { double s = (x1 - x - 0.5) / u; bool end = x < x0 || x >= x1; if (end && two && x < x0) continue; g.Set(x, y, z1, end || y >= y1 ? Out(s, Y) : g.C(WallAt(wall, wa, wb, wc, s, Y, high, seed))); if (t > 1) g.Box(x, y, z1 + 1, x + 1, y + 1, z1 + t, Out(s, Y)); }
                for (int z = z0; z < z1; z++) { double s = (z + 0.5) / u; byte inn = y >= y1 || z < 0 ? Out(s, Y) : g.C(WallAt(wall, wa, wb, wc, s, Y, high, seed)); g.Set(x1, y, z, inn); if (!two) g.Set(x0 - 1, y, z, y >= y1 || z < 0 ? Out(s, Y) : g.C(WallAt(wall, wa, wb, wc, d - s, Y, high, seed))); if (t > 1) { g.Box(x1 + 1, y, z, x1 + t - (k.InnerLeft && k.Storey ? 1 : 0), y + 1, z + 1, Out(s, Y)); if (!two) g.Box(x0 - t + (k.InnerRight && k.Storey ? 1 : 0), y, z, x0 - 1, y + 1, z + 1, Out(s, Y)); } }
            }
            if (k.Storey) { } else if (!k.Ceiling) { g.Box(x0 - (two ? 0 : t), y1 - 1, z1, x1 + t, y1, z1 + t, cap); g.Box(x1, y1 - 1, z0, x1 + t, y1, z1, cap); if (!two) g.Box(x0 - t, y1 - 1, z0, x0, y1, z1, cap); if (!closed) { g.Box(x1, 0, 0, x1 + t, y1, Max(1, t / 2), cap); if (!two) g.Box(x0 - t, 0, 0, x0, y1, Max(1, t / 2), cap); } }
            else { byte white = g.C(0xf2efe8); g.Box(x0, y1, 0, x1, y1 + 1, z1, white); if (t > 1) g.Box(x0, y1 + 1, 0, x1, y1 + t, z1, g.C(0x8d9096)); if (closed) { byte edge = g.C(k.Outside), lid = g.C(Tint(k.Outside, 1.14)); int e = Max(1, I(3 * u)); foreach (var b in new[] { new[] { x0 - t, z0, x1 + t, z0 + t }, new[] { x0 - t, z1, x1 + t, z1 + t }, new[] { x0 - t, z0, x0, z1 + t }, new[] { x1, z0, x1 + t, z1 + t } }) { g.Box(b[0], y1 + t, b[1], b[2], y1 + t + e, b[3], edge); g.Box(b[0], y1 + t + e, b[1], b[2], y1 + t + e + Max(1, I(u)), b[3], lid); } if (w > 40 && d > 40) { byte iron = g.C(0xc3c6ca), dark = g.C(0x6d747d); int cx = I(w * 0.2 * u), cz = I(d * 0.6 * u), rad = Max(2, I(7 * u)), q1 = Max(2, I(9 * u)); g.Box(cx - rad, y1 + t, cz - rad, cx + rad, y1 + t + q1, cz + rad, iron); g.Box(cx - rad, y1 + t + q1 / 3, cz - rad, cx + rad, y1 + t + q1 / 3 + Max(1, I(u)), cz + rad, dark); g.Box(cx - rad / 2, y1 + t + q1, cz - rad / 2, cx + rad / 2, y1 + t + q1 + Max(1, I(u)), cz + rad / 2, dark); } } }
        }
        var r = new Room(h, line, w, d, high, seed) { Words = k.Words, Glass = k.Glass, Small = k.Small, Accent = k.Accent, Thick = th, Doors = k.Doors, InnerLeft = k.InnerLeft, InnerRight = k.InnerRight, NoBack = k.NoBack }; if (closed) { for (int x = x0 - t; x < x1 + t; x++) for (int y = 0; y < top; y++) g.Box(x, y, z0, x + 1, y + 1, 0, g.C(OutAt(k.OutKind, k.Outside, (x1 - x) / u, (y + 0.5) / u, seed))); Front(h, r, k, W, H, high, seed, f, wa); } r.Fill(k.Ceiling || none || k.Storey);
        if (!none && t > 1) for (int y = 0; y < y1; y++) { double Y = (y + 0.5) / u; byte Skin(double s) => g.C(wall == "log" && k.OutKind == "plain" ? WallAt("log", wa, wb, wc, s, Y, high, seed) : OutAt(k.OutKind, k.Outside, s, Y, seed)); for (int x = x0; x < x1; x++) { double s = (x1 - x - 0.5) / u; if (!r.Hole(0, s, Y)) g.Set(x, y, z1 + t - 1, Skin(s)); } for (int z = 0; z < z1; z++) { double s = (z + 0.5) / u; if (!k.InnerLeft && !r.Hole(1, s, Y)) g.Set(x1 + t - 1, y, z, Skin(s)); if (!k.InnerRight && k.View != "Corner" && !r.Hole(3, d - s, Y)) g.Set(x0 - t, y, z, Skin(s)); } }
        return r;
    }
    /// <summary>The parts of a window 18 by 22 with a frame, a sill and shutters in the front of a wall; its opening starts at x, y + 2.</summary>
    static string HouseWindow(double x, double y, bool glass, bool shutters, string deep)
    {
        string N(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture); return $"{N(x - 2)} {N(y)} -1 22 26 2 h;{N(x)} {N(y + 2)} -1 18 22 {deep} 0;" + (glass ? $"{N(x)} {N(y + 2)} 1 18 22 1 6;" : "") + $"{N(x + 8)} {N(y + 2)} 0 2 22 1 h;{N(x)} {N(y + 14)} 0 18 1 1 h;" + (shutters ? $"{N(x - 8)} {N(y)} -1 5 26 1 4;{N(x + 21)} {N(y)} -1 5 26 1 4;{N(x - 7)} {N(y + 2)} -1 3 1 1 8>0,3,0*8;{N(x + 22)} {N(y + 2)} -1 3 1 1 8>0,3,0*8;" : "") + $"{N(x - 3)} {N(y - 1)} -3 24 1 3 h;";
    }
    /// <summary>The front wall: a shop window with a sign and an awning, or a house front.</summary>
    static void Front(Hand h, Room r, Look k, double W, double H, double high, int seed, string[] f, int wa)
    {
        string N(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture); double w = W, th = r.Thick; string deep = N(th + 2); var q = h.At(0, 0, -th); int accent = k.Accent >= 0 ? k.Accent : new[] { 0x35602f, 0x7d221f, 0x24365f, 0x2f8f8c, 0x4a3020 }[seed % 5]; q.Set3('1', '2', '3', k.Outside).Set3('4', '9', '8', accent).Set('5', 0xcf9f35).Set('6', 0xa9d3df).Set('7', 0xc3e2ea); double left = Floor(w / 2); bool shop = k.View == "Shop";
        if (shop)
        {
            double sh = Min(36, high - 11), door = Floor((w - 20) / 2) + (w > 90 ? Floor(w / 4) : 0); var o = new System.Text.StringBuilder(); o.Append($"0 0 -1 {N(w)} {N(sh + 2)} 1 4;0 0 0 {N(w)} {N(sh + 2)} 2 4;{N(door)} 0 -1 20 {N(sh)} {deep} 0;{N(door)} 0 0 1 {N(sh)} 1 5;{N(door + 19)} 0 0 1 {N(sh)} 1 5;");
            void Pane(double a, double b) { double pw = b - a; if (pw < 12) return; int n = Max(1, (int)Round(pw / 26)); double each = Floor(pw / n); for (int i = 0; i < n; i++) { double x = a + i * each; o.Append($"{N(x + 2)} 8 -1 {N(each - 3)} {N(sh - 9)} {deep} 0;"); if (k.Glass) o.Append($"{N(x + 2)} 8 0 {N(each - 3)} {N(sh - 9)} 1 6;l{N(x + 4)} {N(sh - 16)} 0 {N(x + 11)} {N(sh - 5)} 0 7;"); o.Append($"{N(x + 2)} {N(sh - 8)} 0 {N(each - 3)} 1 1 4;{N(x + 3)} 2 -1 {N(each - 5)} 4 1 9;"); } } Pane(0, door - 1); Pane(door + 21, w); q.Draw(w, 0, o.ToString());
            string words = k.Words.Length > 0 ? k.Words : Lang.L(f[1], f[2]).ToUpperInvariant(); var rows = Letters(words); int tw = 0, one = Max(1, (int)Floor(h.u + 0.5)); foreach (string s in rows) tw = Max(tw, s.Length); double band = H - 4 - sh; q.Draw(w, 0, $"0 {N(sh + 2)} -1 {N(w)} {N(Max(1, band))} 1 8;0 {N(sh + 2)} -2 {N(w)} 1 1 5");
            if (tw * one <= (w - 6) * h.u && rows.Length * one <= (band - 1) * h.u) Room.Write(q, rows, tw, (int)Floor((sh + 3) * h.u + ((band - 1) * h.u - rows.Length * one) / 2 + 0.5), (int)Floor(-2 * h.u - one + 0.5), 0xcf9f35);
            q.Draw(w, 0, $"0 {N(H - 3)} -1 {N(w)} 1 1 1"); if (seed % 3 != 0) { var aw = new System.Text.StringBuilder(); for (int i = 0; i * 4 < w - 3; i++) for (int j = 0; j < 7; j++) aw.Append($"{i * 4} {N(sh + 1 - Floor(j * 0.6))} {-2 - j} 4 1 1 {(i % 2 == 0 ? '4' : 'h')};"); for (int i = 0; i * 4 < w - 3; i++) aw.Append($"{i * 4} {N(sh - 5)} -8 4 3 1 {(i % 2 == 0 ? '4' : 'h')};"); q.Draw(w, 0, aw.ToString()); }
        }
        else
        {
            var o = new System.Text.StringBuilder(); double door = Floor(w / 2 - 9), half = door - 3; o.Append($"0 0 -1 {N(w)} 5 1 g;{N(door - 2)} 0 -1 22 37 2 h;{N(door)} 0 -2 18 35 {N(th + 4)} 0;{N(door)} 0 1 18 35 1 4;{N(door + 3)} 3 0 12 13 1 8;{N(door + 3)} 19 0 12 13 1 8;{N(door + 14)} 16 0 2 2 1 5;{N(door - 4)} 0 -6 26 0 5 1;"); int n = (int)(half / 38); bool shut = n > 0 && half - n * 38 < 16; if (!shut) n = (int)(half / 25); if (n > 0) for (int side = 0; side < 2; side++) for (int i = 0; i < n; i++) { double x = Floor((side == 0 ? 0 : door + 21) + (i + 0.5) * half / n) - 9; o.Append(HouseWindow(x, 13, k.Glass, shut, deep)); }
            o.Append($"0 {N(H - 4)} -2 {N(w)} 2 2 h"); q.Draw(w, 0, o.ToString());
        }
    }
    static readonly string[] RoomThings = {
        "T2|Round table|Круглый столик|18 18 9a6a3f 5f3d26 cf9f35|i0 14 0 18 2 18 1;i2 13 2 14 1 14 3;i8 2 8 2 11 2 4;i5 1 5 8 1 8 4;i4 0 4 10 1 10 4",
        "TSq|Square table|Квадратный стол|20 20 9a6a3f 5f3d26 cf9f35|0 14 0 20 2 20 1;1 12 1 18 2 18 3;1 0 1 2 12 2 4q",
        "TBistro|Marble bistro table|Мраморный столик|16 16 f2efe8 26262a cf9f35|i0 15 0 16 1 16 1;i1 14 1 14 1 14 5;i7 2 7 2 12 2 4;l7 5 7 2 0 2 4;l8 5 7 13 0 2 4;l7 5 8 2 0 13 4;l8 5 8 13 0 13 4",
        "TLong|Long table|Длинный стол|44 20 9a6a3f 5f3d26 cf9f35|0 14 0 44 2 20 1;0 15 3 44 1 1 3>0,0,4*4;2 12 2 40 2 16 3;2 0 2 3 12 3 4q;3 4 4 1 2 12 4m;4 4 9 36 2 2 4",
        "TDark|Table on two legs|Стол на двух ногах|34 20 4a3020 7a5232 cf9f35|0 14 0 34 2 20 1;1 13 1 32 1 18 2;6 3 8 4 10 4 1m;4 1 4 8 2 12 1m;3 0 3 10 1 14 3m;10 6 9 14 2 2 2",
        "TCarved|Table with carved legs|Стол с резными ногами|24 20 35602f 5c9440 cf9f35|0 14 0 24 2 20 1;1 13 1 22 1 18 2;2 11 3 20 2 14 3;3 0 4 3 11 3 1q;2 8 3 5 3 5 2q;2 0 3 5 1 5 3q;9 11 2 6 1 1 5k",
        "TLow|Low Japanese table|Низкий японский столик|28 20 4a2a20 b5342e cf9f35|0 6 0 28 2 20 1;1 5 1 26 1 18 3;2 0 2 3 5 3 1q;2 3 5 1 1 10 4m;5 3 2 18 1 1 4k",
        "TCloth|Table with a cloth|Стол со скатертью|26 26 f2efe8 b5342e cf9f35|i0 15 0 26 1 26 1;i0 4 0 26 11 26 1;g0 4 0 26 11 26 3;i0 4 0 26 1 26 4;i1 4 1 24 11 24 0;i11 1 11 4 14 4 N;i7 0 7 12 1 12 N",
        "THigh|High bar table|Высокий барный столик|16 16 26262a c99a62 8d9096|i0 21 0 16 2 16 4;i1 20 1 14 1 14 8;i7 1 7 2 19 2 5;i3 0 3 10 1 10 1;f4 8 4 8 1 8 5;4 8 7 8 1 2 5",
        "TDesk|Writing desk|Письменный стол|40 20 9a6a3f 5f3d26 cf9f35|0 14 0 40 2 20 1;1 0 2 11 14 17 3;1 1 1 11 4 1 2>0,4,0*3;6 2 0 1 1 1 5>0,4,0*3;36 0 2 3 14 17 3;12 7 17 24 7 1 3",
        "TWork|Workbench|Верстак|44 20 c99a62 5f3d26 8d9096|0 13 0 44 3 20 1;2 0 2 4 13 4 4q;2 3 3 40 2 14 4;+4 16 4 6 5 8 5;+5 21 5 4 2 6 K;+4 18 2 6 1 2 6;+34 16 6 2 1 9 w;+33 16 4 4 3 3 K;+16 16 12 9 4 5 r;+18 20 14 5 1 1 k;+8 5 5 10 7 9 l;+24 5 6 9 5 8 r;+20 16 4 8 1 4 H",
        "Bottles|Shelf with bottles|Полка с бутылками|32 7 5f3d26 35602f cf9f35|0 0 6 32 24 1 3;0 0 0 32 1 6 1>0,8,0*3;0 0 0 1 24 6 1m;3 1 2 2 4 2 E>7,0,0*4;3 5 2 1 2 1 E>7,0,0*4;6 1 2 2 4 2 R>7,0,0*4;6 5 2 1 1 1 Y>7,0,0*4;2 9 2 2 3 2 y>5,0,0*6;2 12 2 1 2 1 h>5,0,0*6;5 9 2 1 5 1 b>10,0,0*3;2 17 2 2 4 2 O>6,0,0*5;2 21 2 1 2 1 n>6,0,0*5;5 17 2 1 3 2 h>6,0,0*5",
        "Cups|Shelf with cups|Полка с чашками|28 8 9a6a3f 2f8f8c cf9f35|0 0 7 28 17 1 3;0 0 1 28 1 6 1>0,9,0*2;0 0 1 1 15 6 1m;2 1 2 4 3 4 h>6,0,0*4;6 2 3 1 1 2 h>6,0,0*4;2 10 2 4 3 4 4>6,0,0*4;6 11 3 1 1 2 4>6,0,0*4;3 13 3 2 1 2 h>12,0,0*2",
        "Books|Shelf with books|Полка с книгами|32 7 5f3d26 b5342e cf9f35|0 0 6 32 19 1 3;0 0 0 32 1 6 1>0,9,0*3;0 0 0 1 19 6 1m;1 1 1 2 7 5 *>2,0,0*11;23 1 1 8 2 5 b;24 3 1 6 2 5 r;1 10 1 2 6 5 *>2,0,0*6;14 10 2 1 5 1 Y;17 10 1 2 7 5 *>2,0,0*7;+3 19 2 4 3 4 h;+3 22 2 5 3 3 e;+20 19 2 3 5 3 b",
        "Jars|Shelf with jars|Полка с банками|28 8 c99a62 b5342e cf9f35|0 0 7 28 19 1 3;0 0 1 28 1 6 1;0 9 1 28 1 6 1;0 0 1 1 18 6 1m;i2 1 2 4 4 4 r>12,0,0*2;i8 1 2 4 4 4 y>12,0,0*2;i2 5 2 4 1 4 w>6,0,0*4;i2 10 2 4 4 4 e>12,0,0*2;i8 10 2 4 4 4 O>12,0,0*2;i2 14 2 4 1 4 h>6,0,0*4",
        "Dishes|Shelf with plates|Полка с тарелками|32 6 2f8f8c f2efe8 cf9f35|0 0 5 32 26 1 3;0 0 0 32 1 5 1;0 12 0 32 1 5 1;0 24 0 32 2 6 1;0 0 0 1 25 5 1m;1 3 2 30 1 1 5>0,12,0*2;z2 1 3 9 9 1 h>9,0,0*3;z4 3 2 5 5 1 b>9,0,0*3;z2 13 3 9 9 1 H>9,0,0*3;z4 15 2 5 5 1 r>9,0,0*3",
        "Goods|Shelf with boxes|Полка с коробками|36 9 f2efe8 b5342e 8d9096|0 0 8 36 27 1 3;0 0 1 36 1 7 1>0,9,0*3;0 0 1 1 26 7 1m;1 1 2 5 6 5 *>6,0,0*5;32 1 2 3 4 5 y;1 10 2 4 5 5 *>5,0,0*7;2 19 2 3 6 4 *>4,0,0*8",
        "ShoeWall|Shelves with shoes|Полки с обувью|40 9 c99a62 b5342e cf9f35|0 0 8 40 35 1 3;0 0 0 40 1 8 1>0,9,0*4;0 0 0 1 35 8 1m;2 1 1 5 1 6 r>7,0,0*5;2 2 4 5 2 3 r>7,0,0*5;4 1 1 1 3 6 0>7,0,0*5;3 10 1 5 1 6 k>7,0,0*5;3 11 4 5 2 3 k>7,0,0*5;5 10 1 1 3 6 0>7,0,0*5;2 19 1 5 1 6 b>7,0,0*5;2 20 4 5 2 3 b>7,0,0*5;4 19 1 1 3 6 0>7,0,0*5;3 28 1 5 1 6 O>7,0,0*5;3 29 4 5 4 3 O>7,0,0*5;5 28 1 1 5 6 0>7,0,0*5",
        "Records|Records on the wall|Пластинки на стене|40 2 26262a b5342e cf9f35|0 11 1 40 1 1 1;2 0 1 1 24 1 1m;19 0 1 2 24 1 1;1 0 1 11 11 1 r>14,0,0*3;1 12 1 11 11 1 b>14,0,0*3;z3 2 0 7 7 1 k>14,0,0*3;z3 14 0 7 7 1 k>14,0,0*3;5 4 0 3 3 1 y>14,0,0*3;5 16 0 3 3 1 h>14,0,0*3",
        "Tools|Board with tools|Доска с инструментом|36 3 c99a62 b5342e 8d9096|0 0 2 36 26 1 1;0 0 1 36 1 2 3;0 25 1 36 1 2 3;5 8 1 1 10 1 w;3 18 1 5 2 1 K;11 15 1 9 4 1 G;11 14 1 8 1 1 S;20 14 1 3 6 1 r;26 6 1 1 12 1 5;25 17 1 3 3 1 5;25 4 1 3 3 1 5;30 8 1 1 6 1 5;30 14 1 1 4 1 y;33 8 1 1 6 1 5;33 14 1 1 4 1 r;11 3 1 1 5 1 r;15 3 1 1 5 1 r;12 8 1 3 4 1 K;z17 3 1 6 6 1 y;19 5 1 2 2 1 k;4 2 1 3 4 1 b",
        "Hooks|Coats on hooks|Одежда на крючках|38 8 5f3d26 cf9f35 cf9f35|0 20 7 38 4 1 1;4 20 5 1 1 2 5>9,0,0*4;1 2 4 8 16 4 B;3 18 5 4 3 2 B;4 3 3 2 14 1 G;12 5 4 2 15 3 r;15 9 4 2 11 3 r;12 19 4 5 2 3 r;19 20 3 8 1 5 N;20 21 4 6 3 3 N;30 6 4 6 7 3 O;30 13 5 1 7 1 O;35 13 5 1 7 1 O;30 20 5 6 1 1 O",
        "Ferns|Shelf with plants|Полка с растениями|34 8 9a6a3f 5c9440 b0603f|0 6 1 34 1 7 1;3 0 6 1 6 2 3;30 0 6 1 6 2 3;u2 7 2 5 4 5 5;o1 10 1 8 6 7 e;u11 7 2 5 4 5 h;11 11 2 5 1 5 E;12 12 3 1 6 1 E;14 12 4 1 7 1 a;11 12 5 1 5 1 e;u20 7 2 5 4 5 t;o19 10 1 7 5 7 a;18 4 1 1 7 1 a;25 2 1 1 9 1 a;21 3 0 1 8 1 e;i28 7 2 4 4 4 y;i28 11 2 4 5 4 E;29 16 3 1 1 1 p",
        "Trophies|Shelf with cups and medals|Полка с кубками|34 8 5f3d26 cf9f35 e9c03f|0 6 1 34 1 7 1;0 0 7 34 20 1 3;i3 7 2 3 1 3 k;4 8 3 1 2 1 5;u2 10 1 5 4 5 5;i11 7 2 4 1 4 k;12 8 3 1 3 1 G;u10 11 1 6 5 6 G;i20 7 2 3 1 3 k;21 8 3 1 2 1 O;u19 10 1 5 4 5 O;29 7 2 2 6 2 5;28 11 2 4 1 2 5;4 1 6 1 5 1 r>5,0,0*6;z3 0 6 3 3 1 5>5,0,0*6",
        "GuitarWall|Guitars on the wall|Гитары на стене|46 4 5f3d26 b5342e cf9f35|0 26 3 46 3 1 1;o2 0 1 10 9 2 r;o3 6 1 8 7 2 r;6 10 1 2 16 1 N;5 26 1 4 4 2 k;6 4 0 2 2 1 k;o18 0 1 10 9 2 O;o19 6 1 8 7 2 O;22 10 1 2 16 1 N;21 26 1 4 4 2 k;22 4 0 2 2 1 k;34 0 1 10 5 2 b;33 5 1 3 5 2 b;42 5 1 3 5 2 b;35 5 1 8 3 2 b;38 8 1 2 18 1 n;37 26 1 4 4 2 b;36 3 0 6 1 1 G",
        "Upper|Wall cupboards|Навесные шкафы|32 10 f2efe8 c99a62 8d9096|0 0 1 32 18 9 3;1 1 0 15 16 1 1;17 1 0 14 16 1 1;13 3 0 1 4 1 5;18 3 0 1 4 1 5;0 17 0 32 1 10 4",
        "Unit|Tall shelves with goods|Стеллаж с товаром|36 12 f2efe8 b5342e 8d9096|0 0 11 36 44 1 3;0 0 1 36 2 10 3;0 2 0 36 1 11 1>0,10,0*5;0 0 0 1 43 11 1m;1 3 2 6 7 8 *>7,0,0*5;1 13 2 4 6 7 *>5,0,0*7;i2 23 2 5 6 5 *>7,0,0*5;1 33 2 3 7 6 *>4,0,0*8;0 2 0 36 1 1 4>0,10,0*4",
        "Apothecary|Chest with many drawers|Комод с ящичками|36 14 5f3d26 c99a62 cf9f35|0 0 1 36 40 13 1;0 40 0 36 2 14 2;1 2 0 6 5 1 4>0,6,0*6;8 2 0 6 5 1 4>0,6,0*6;15 2 0 6 5 1 4>0,6,0*6;22 2 0 6 5 1 4>0,6,0*6;29 2 0 6 5 1 4>0,6,0*6;3 4 0 2 1 1 5>0,6,0*6;10 4 0 2 1 1 5>0,6,0*6;17 4 0 2 1 1 5>0,6,0*6;24 4 0 2 1 1 5>0,6,0*6;31 4 0 2 1 1 5>0,6,0*6",
        "Display|Glass cabinet|Витрина|28 14 5f3d26 c3c6ca cf9f35|0 0 0 28 8 14 1;2 2 0 24 4 1 3;0 42 0 28 3 14 1;0 8 13 28 34 1 3;0 8 0 1 34 13 1m;1 19 1 26 1 12 c>0,11,0*2;i4 8 5 4 5 4 Y;i12 8 5 5 3 5 h;i20 8 5 4 7 4 b;4 20 5 4 5 4 r;12 20 5 4 7 3 h;19 20 5 5 4 5 e;i4 31 5 5 4 5 C;12 31 5 3 7 3 Y;i19 31 5 4 5 4 p",
        "ColdWall|Open shop fridge|Холодильная горка|44 18 f2efe8 2f62a8 8d9096|0 0 1 44 6 17 1;0 0 16 44 46 2 1;0 42 1 44 4 15 4;0 6 1 1 36 15 1m;1 6 3 42 1 13 G>0,9,0*4;1 41 3 42 1 1 z;0 6 1 44 1 2 r;2 7 4 3 6 8 h>4,0,0*10;1 16 5 4 4 8 *>5,0,0*8;1 25 6 3 5 7 o>4,0,0*10;1 34 7 4 4 6 *>5,0,0*8;1 15 2 42 1 1 y>0,9,0*3;2 2 0 40 1 1 4",
        "Filing|Filing cabinet|Картотека|14 16 8d9096 c3c6ca 26262a|0 0 1 14 30 15 3;1 1 0 12 9 1 1>0,10,0*3;5 4 0 4 1 1 5>0,10,0*3;4 7 0 6 2 1 h>0,10,0*3",
        "ToyShelf|Shelves with toys|Стеллаж с игрушками|40 12 7fb2d0 e9c03f f2efe8|0 0 11 40 40 1 3;0 0 0 40 2 11 1;0 13 0 40 1 11 1>0,13,0*3;0 0 0 1 40 11 1m;o3 2 2 8 7 7 O;o4 8 3 6 5 6 O;5 10 2 1 1 1 k;8 10 2 1 1 1 k;14 2 2 8 4 7 r;14 2 3 2 2 1 k;20 2 3 2 2 1 k;16 6 3 4 2 5 r;o24 2 2 6 6 6 b;31 2 2 6 6 6 y;32 8 3 4 4 4 e;3 14 3 4 4 4 y;7 14 3 4 4 4 b;5 18 3 4 4 4 r;14 14 3 5 7 4 G;15 21 3 3 3 3 G;15 22 2 1 1 1 r;17 22 2 1 1 1 r;o23 14 2 7 7 7 e;32 14 3 5 5 5 p;33 19 4 3 4 3 f;33 23 4 3 1 3 Y;3 27 2 12 4 4 r;4 31 3 3 3 3 k;9 31 2 5 4 4 r;19 27 2 9 2 7 w;23 29 5 1 7 1 w;20 30 4 7 5 1 h;32 27 3 6 8 5 v;32 31 2 6 1 1 y",
        "Folded|Table with folded clothes|Стол со стопками одежды|40 22 c99a62 5f3d26 cf9f35|0 14 0 40 2 22 1;1 0 1 2 14 2 4q;1 4 1 38 1 20 4;3 16 2 9 1 8 *>0,1,0*5;15 16 2 9 1 8 *>0,1,0*3;27 16 2 9 1 8 *>0,1,0*6;3 16 12 9 1 8 *>0,1,0*4;15 16 12 9 1 8 *>0,1,0*6;27 16 12 9 1 8 *>0,1,0*3;4 5 4 11 2 10 *>0,2,0*3;24 5 4 11 2 10 *>0,2,0*2",
        "BookTable|Table with books|Стол с книгами|36 22 5f3d26 9a6a3f cf9f35|0 14 0 36 2 22 1;1 0 1 3 14 3 4q;1 12 1 34 2 20 3;3 16 2 6 2 8 *>0,2,0*3;11 16 2 6 2 8 *>0,2,0*2;19 16 2 6 2 8 *>0,2,0*4;27 16 2 6 2 8 *>0,2,0*1;3 16 13 6 8 2 *>8,0,0*4;4 18 12 4 1 1 h>8,0,0*4;1 16 15 34 1 5 3",
        "Jewels|Jewellery counter|Витрина с украшениями|36 16 5f3d26 cf9f35 cf9f35|0 0 0 36 13 16 1;2 2 0 9 9 1 3>11,0,0*3;0 13 0 36 1 16 5;1 14 1 34 1 14 B;0 14 0 1 7 16 5m;0 20 0 36 1 1 5k;1 20 1 34 1 14 c;4 15 3 3 2 3 Y;10 15 4 2 2 2 h;14 15 3 5 1 4 Y;22 15 4 2 3 2 r;28 15 3 4 2 3 G;5 15 9 4 1 3 h;13 15 9 2 3 2 b;18 15 9 5 1 3 Y;27 15 9 3 3 3 p",
        "BarrelTable|Barrel with a table top|Столик-бочка|18 18 9a6a3f 26262a cf9f35|i0 21 0 18 2 18 2;i2 0 2 14 21 14 1;i1 3 1 16 15 16 1;i1 4 1 16 1 16 4p;i1 16 1 16 1 16 4p;i2 1 2 14 1 14 4p;i2 19 2 14 1 14 4p",
        "MenuB|Menu board|Доска с меню|34 2 26262a f2efe8 cf9f35|0 0 1 34 18 1 1;0 0 0 34 1 1 n;0 17 0 34 1 1 n;0 0 0 1 18 1 nm;12 14 0 10 2 1 y;3 11 0 9 1 1 h>0,-3,0*4;14 11 0 2 1 1 o>0,-3,0*4;19 11 0 8 1 1 h>0,-3,0*4;29 11 0 2 1 1 o>0,-3,0*4",
        "ChalkB|Chalk drawing|Рисунок мелом|18 2 26262a 9a6a3f cf9f35|0 0 1 18 24 1 1;0 0 0 18 1 1 4;0 23 0 18 1 1 4;0 0 0 1 24 1 4m;!4 9 0 1 0 ..h..h....../..h..h....../............/hhhhhhhh..../hOOOOOOhhh../hOOOOOOh.h../hOOOOOOh.h../hOOOOOOhhh../.hOOOOh...../..hhhh......;3 5 0 12 1 1 y;5 3 0 8 1 1 h",
        "WallClock|Wall clock|Настенные часы|12 2 26262a f2efe8 26262a|z0 0 1 12 12 1 1;z1 1 0 10 10 1 4;6 5 0 1 5 1 k;3 5 0 4 1 1 k;5 9 0 2 1 1 r",
        "Blackboard|School blackboard|Школьная доска|56 3 35602f 9a6a3f f2efe8|0 0 1 56 27 2 4;1 1 1 54 25 1 1;0 0 0 56 1 1 4;!3 14 1 1 0 .hh..h.h.hh..hhh.h.h/h..h.h.h...h.....h.h/..h...h..hh..hhh.hhh/.h...h.h.h.........h/hhhh.h.h.hhh.hhh...h;!30 5 1 1 0 ...y.../..yyy../.yyyyy./yyyyyyy/.h...h./.h.h.h./.hhhhh.;!42 9 1 1 0 ..c../.ccc./c.c.c/..c../..c../..c..;6 6 1 16 1 1 h;6 9 1 12 1 1 h;+10 1 0 5 1 1 h;+40 1 0 6 2 1 y",
        "WorldMap|World map|Карта мира|46 2 6fa9c4 5c9440 7a5232|0 0 1 46 26 1 1;0 0 0 46 1 1 5;0 25 0 46 1 1 5;0 0 0 1 26 1 5m;!2 3 0 1 0 ..........hhhhh.........................../...ee.ee..hhhhh......ee....eeeeeeeeee...../.eeeeeeeeeehhhh....eeeee.eeeeeeeeeeeeeeee./.eeeeeeeee..hh.....ee.eeeeeeeeeeeeeeeeee../...eeeeeee........eeeeeeeeeeeeeeeeeeee.e../....eeeeee.......e.eeeeeeeeeeeeeeeeeee..../....eeeeee.......eeeeeeeeeeeeeeeeeeee.e.../.....eeee.........ee.eee.yyeeeeeeeeee...../.....ee..........yyyyyyyyyy.eeeeeeee....../......ee........yyyyyyyyyyy..eee.ee.e...../.......eee......yyyyyyyeyy...ee...e......./.........eeee....eeeeeeeee....e...ee.e..../.........eeeeee......eeeee.......e.ee.ee../.........eeeeee......eeee............e..../..........eeeee......eeee.e.......yyyy..../..........eeee.......eee..e......yyyyyy.../..........eee.........ee.........yyyyyy.../..........ee..........e...........y..yy..e/..........e............................e../..hhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhh...",
        "MirrorR|Round mirror|Круглое зеркало|18 2 cf9f35 a9d3df cf9f35|z0 0 0 18 18 2 1;z2 2 0 14 14 1 4;5 8 0 1 4 1 h;6 11 0 2 2 1 h;9 5 0 1 2 1 h",
        "Sconce|Wall lamp|Бра|6 7 cf9f35 ffe9a0 cf9f35|1 0 6 4 5 1 1;2 2 3 2 1 3 1;2 3 2 2 1 2 1;i1 4 0 4 1 4 1;i0 5 0 6 4 6 4",
        "WallTv|TV on the wall|Телевизор на стене|44 3 26262a 2f62a8 26262a|0 0 1 44 26 2 1;1 1 1 42 24 1 4;1 1 1 42 7 1 E;1 8 1 42 3 1 e;8 11 1 9 3 1 e;10 14 1 5 2 1 e;z31 17 1 5 5 1 y;20 19 1 7 1 1 h",
        "Bunting|Garland of flags|Гирлянда флажков|60 1 f2efe8 b5342e cf9f35|0 6 0 60 1 1 1;1 4 0 4 2 1 r>30,0,0*2;2 2 0 2 2 1 r>30,0,0*2;7 4 0 4 2 1 y>30,0,0*2;8 2 0 2 2 1 y>30,0,0*2;13 4 0 4 2 1 b>30,0,0*2;14 2 0 2 2 1 b>30,0,0*2;19 4 0 4 2 1 e>30,0,0*2;20 2 0 2 2 1 e>30,0,0*2;25 4 0 4 2 1 o>30,0,0*2;26 2 0 2 2 1 o>30,0,0*2",
        "Whiteboard|Whiteboard|Белая доска|44 3 f2efe8 2f62a8 8d9096|0 1 1 44 24 2 5;1 2 1 42 22 1 1;0 0 0 44 1 3 5;5 18 1 14 1 1 b;5 15 1 18 1 1 b;5 12 1 10 1 1 b;28 6 1 3 5 1 r;32 6 1 3 9 1 e;36 6 1 3 13 1 b;26 5 1 15 1 1 k;+10 1 0 4 1 1 r;+16 1 0 4 1 1 b",
        "Notice|Notice board|Доска объявлений|32 2 c99a62 9a6a3f cf9f35|0 0 1 32 22 1 1;0 0 0 32 1 1 4;0 21 0 32 1 1 4;0 0 0 1 22 1 4m;3 11 0 7 8 1 h;12 13 0 6 6 1 y;20 9 0 8 10 1 c;4 3 0 9 6 1 p;16 3 0 6 5 1 h;25 3 0 4 4 1 e;6 18 0 1 1 1 r;14 18 0 1 1 1 r;23 18 0 1 1 1 r;8 8 0 1 1 1 b;18 7 0 1 1 1 b",
        "Curios|Masks and shields|Маски и щиты|36 3 9a6a3f b5342e cf9f35|z0 2 1 12 12 2 1;z3 5 0 6 6 1 4;5 7 0 2 2 1 5;14 0 1 8 16 2 4;15 1 0 6 14 1 9;15 10 0 2 2 1 k;19 10 0 2 2 1 k;16 4 0 4 2 1 k;17 6 0 2 4 1 5;13 13 1 10 3 1 Y;24 2 1 12 12 2 2;25 3 0 10 10 1 b;29 3 0 2 10 1 5;25 7 0 10 2 1 5;11 7 2 14 1 1 3",
        "LampDome|Dome lamp|Лампа-купол|12 12 2f8f8c ffe9a0 26262a|d0 1 0 12 6 12 1;i1 0 1 10 1 10 4;i4 6 4 4 2 4 5;5 8 5 2 10 2 5",
        "LampBall|Glass ball lamp|Лампа-шар|10 10 ffe9a0 f2efe8 cf9f35|o0 0 0 10 10 10 1;i3 9 3 4 2 4 5;4 11 4 2 9 2 5",
        "LampPaper|Paper lantern|Бумажный фонарь|14 14 f2efe8 ffe9a0 26262a|o0 0 0 14 12 14 1;i0 3 0 14 1 14 3p>0,3,0*3;i5 11 5 4 1 4 5;6 12 6 2 8 2 5",
        "LampJapan|Japanese lantern|Японский фонарь|12 12 b5342e f2efe8 26262a|i3 0 3 6 1 6 5;i1 1 1 10 14 10 1;i0 3 0 12 10 12 1;i0 4 0 12 1 12 3p>0,3,0*3;4 5 0 4 6 1 h;5 6 0 2 1 1 k;5 9 0 2 1 1 k;i3 15 3 6 1 6 5;5 16 5 2 6 2 5",
        "LampBox|Black box lantern|Чёрный фонарь-коробка|10 10 26262a ffe9a0 26262a|0 0 0 10 1 10 1;1 1 1 8 10 8 4;0 1 0 1 10 1 1q;0 6 0 10 1 10 1;5 1 0 1 10 1 1k;0 1 5 1 10 1 1m;0 11 0 10 1 10 1;2 12 2 6 1 6 1;4 13 4 2 8 2 1",
        "LampCage|Bulb in a cage|Лампочка в клетке|8 8 26262a ffb347 26262a|o2 2 2 4 5 4 4;0 0 3 1 8 2 1m;3 0 0 2 8 1 1k;0 0 3 8 1 2 1;3 0 0 2 1 8 1;i1 7 1 6 2 6 1;3 9 3 2 11 2 1",
        "LampStrip|Long tube lamp|Длинная лампа|40 6 c3c6ca f2efe8 8d9096|0 1 0 40 2 6 1;1 0 1 38 1 4 z;6 3 2 1 9 1 5m",
        "LampRattan|Rattan lamp|Плетёная лампа|18 18 c99a62 ffe9a0 5f3d26|d0 1 0 18 9 18 1;g0 1 0 18 9 18 3;i0 1 0 18 1 18 3;i5 0 5 8 1 8 4;i7 9 7 4 1 4 5;8 10 8 2 9 2 5",
        "LampStar|Moroccan lantern|Восточный фонарь|12 12 cf9f35 6fa9c4 cf9f35|5 0 5 2 1 2 1;u1 1 1 10 5 10 1;n1 6 1 10 5 10 1;g1 1 1 10 10 10 4;i0 6 0 12 1 12 3;i4 11 4 4 1 4 1;5 12 5 2 8 2 3",
        "LampCrystal|Crystal chandelier|Хрустальная люстра|26 26 cf9f35 c3e2ea cf9f35|12 1 12 2 22 2 1;o11 0 11 4 3 4 4;f1 6 1 24 1 24 1;1 6 12 24 1 2 1;12 6 1 2 1 24 1;f1 4 1 24 2 24 4;g1 4 1 24 2 24 0;1 7 12 2 3 2 hm;12 7 1 2 3 2 hk;4 7 4 2 3 2 hq;1 10 12 2 2 2 zm;12 10 1 2 2 2 zk;4 10 4 2 2 2 zq;f7 13 7 12 1 12 1;7 13 12 12 1 2 1;12 13 7 2 1 12 1;f7 11 7 12 2 12 4;g7 11 7 12 2 12 0;i10 20 10 6 1 6 1",
        "Disco|Disco ball|Диско-шар|12 12 c3c6ca f2efe8 26262a|o0 0 0 12 12 12 1;g0 0 0 12 12 12 4;i0 3 0 12 1 12 3p>0,3,0*3;5 12 5 2 6 2 5",
        "LampTiffany|Stained-glass lamp|Витражная лампа|16 16 5c9440 e9c03f cf9f35|d0 1 0 16 7 16 1;g0 1 0 16 7 16 4;i0 1 0 16 1 16 r;i5 0 5 6 1 6 z;i6 7 6 4 2 4 5;7 9 7 2 10 2 5",
        "HangPlant|Hanging plant|Подвесное растение|14 14 f2efe8 5c9440 cf9f35|u2 8 2 10 6 10 1;d0 13 0 14 4 14 e;1 4 3 1 10 1 E;12 2 6 1 12 1 e;4 6 0 1 8 1 e;9 3 13 1 11 1 E;0 7 8 1 7 1 a;l2 14 7 6 25 7 5;l11 14 7 7 25 7 5;6 25 6 2 3 2 5",
        "Shoji|Shoji screen|Сёдзи|28 2 f2efe8 5f3d26 5f3d26|0 0 0 28 44 2 4;2 10 0 24 32 2 1;7 10 0 1 32 2 4>6,0,0*3;2 17 0 24 1 2 4>0,8,0*3",
        "Slats|Slatted screen|Реечная перегородка|28 3 5f3d26 9a6a3f 26262a|0 0 0 28 2 3 1;0 42 0 28 2 3 1;1 2 1 2 40 1 4>4,0,0*7",
        "Lattice|Carved arch|Резная арка|36 4 2f8f8c c99a62 cf9f35|0 0 0 36 46 4 1;z5 13 0 26 26 4 5;z6 14 0 24 24 4 0;8 0 0 20 20 4 5;9 0 0 18 20 4 0;6 0 0 2 18 4 4m;5 18 0 4 2 4 5m;2 41 0 2 3 4 4>5,0,0*7;2 24 0 1 14 4 3m;0 45 0 36 1 4 5",
        "Pillar|Column|Колонна|10 10 f2efe8 cf9f35 cf9f35|0 0 0 10 2 10 3;1 2 1 8 1 8 1;i2 3 2 6 37 6 1;1 40 1 8 2 8 1;0 42 0 10 2 10 4",
        "Planter|Planter box|Ящик с растениями|30 10 5f3d26 5c9440 cf9f35|0 0 0 30 10 10 1;0 8 0 30 1 10 2;1 9 1 28 1 8 N;o1 10 1 8 8 8 e;o8 10 1 7 10 8 E;o14 10 1 8 7 8 e;o21 10 1 8 9 8 a;4 14 1 1 1 1 r;16 14 1 1 1 1 y;24 15 1 1 1 1 r",
        "GlassWall|Glass partition|Стеклянная перегородка|32 2 a9d3df 26262a 26262a|0 0 0 32 44 1 1;0 0 0 1 44 2 4m;0 0 0 32 2 2 4;0 42 0 32 2 2 4;15 2 0 2 40 2 4;l4 22 0 11 32 0 h;l19 10 0 27 22 0 h",
        "Rope|Rope barrier|Столбики с канатом|30 6 cf9f35 b5342e cf9f35|i0 0 0 6 1 6 1m;2 1 2 2 14 2 1m;o1 15 1 4 4 4 1m;l4 13 2 14 9 2 r;l14 9 2 25 13 2 r",
        "PlantS|Plant in a pot|Растение в горшке|12 12 b0603f 5c9440 cf9f35|u2 0 2 8 6 8 1;i1 5 1 10 2 10 2;i3 7 3 6 1 6 N;o1 8 1 10 8 10 e;0 10 5 2 2 2 E;10 11 4 2 2 3 a;4 12 0 3 2 2 E;5 15 5 2 3 2 a;3 9 10 3 3 2 e;8 9 1 2 2 2 a",
        "PlantT|Tall plant|Высокое растение|18 18 f2efe8 35602f cf9f35|u4 0 4 10 9 10 1;i5 8 5 8 1 8 N;8 9 8 2 12 2 n;o1 16 4 9 7 9 e;o8 18 6 9 8 8 E;o4 23 3 10 8 9 a;o3 20 9 8 7 8 E;7 30 7 3 3 3 e",
        "PalmR|Palm|Комнатная пальма|26 26 5f3d26 5c9440 cf9f35|8 0 8 10 10 10 1;9 10 9 8 1 8 N;i12 11 12 2 15 2 n;l12 26 12 5 31 12 e;l5 31 12 0 26 12 e;l13 26 12 20 31 12 e;l20 31 12 25 26 12 e;l12 26 12 12 31 5 E;l12 31 5 12 26 0 E;l12 26 13 12 31 20 E;l12 31 20 12 26 25 E;l12 27 12 7 33 7 a;l7 33 7 3 29 3 a;l13 27 12 18 33 7 a;l18 33 7 22 29 3 a;l12 27 13 7 33 18 a;l7 33 18 3 29 22 a;l13 27 13 18 33 18 a;l18 33 18 22 29 22 a",
        "GlobeR|Globe|Глобус|10 10 6fa9c4 5c9440 cf9f35|i2 0 2 6 1 6 5;4 1 4 2 2 2 5;o1 3 1 8 8 8 1;2 6 1 3 3 2 4p;5 5 1 2 2 2 4p;6 7 3 3 2 3 4p;2 4 6 3 3 3 4p;1 5 4 1 3 2 4p;4 11 4 2 1 2 5",
        "Flipchart|Flipchart|Флипчарт|20 16 f2efe8 2f62a8 8d9096|0 12 4 20 22 1 1;0 33 3 20 2 2 5;l2 33 5 0 0 1 5;l17 33 5 19 0 1 5;l9 33 5 9 0 15 5;3 15 4 2 4 1 b;7 15 4 2 8 1 b;11 15 4 2 6 1 r;15 15 4 2 11 1 e;3 29 4 10 1 1 k",
        "HospBed|Hospital bed|Больничная койка|20 40 f2efe8 7fb2d0 c3c6ca|1 0 2 1 8 1 5q;1 8 1 18 2 38 5;1 10 1 18 3 38 1;1 11 1 18 3 24 4;1 13 23 18 1 3 h;4 13 29 12 3 8 h;0 8 39 20 14 1 5;1 12 39 18 8 1 1;0 8 0 20 9 1 5;1 10 0 18 5 1 1;0 14 12 1 1 14 5m;0 9 12 1 5 1 5m;0 9 25 1 5 1 5m",
        "Drip|Drip stand|Капельница|10 10 c3c6ca c3e2ea c3c6ca|4 1 4 1 34 1 1;0 0 4 10 1 1 1;4 0 0 1 1 10 1;2 34 4 6 1 1 1;1 27 3 3 7 2 4;2 25 4 1 2 1 h;7 29 4 1 5 1 1",
        "Zabuton|Floor cushion|Подушка на полу|14 14 b5342e cf9f35 cf9f35|1 0 1 12 3 12 1;0 1 0 14 1 14 3;2 3 2 10 1 10 2;6 4 6 2 1 2 4;0 0 0 1 1 1 4q",
        "Podium|Small podium|Подиум|16 16 f2efe8 c3c6ca cf9f35|0 0 0 16 2 16 3;1 2 1 14 13 14 1;0 15 0 16 1 16 5",
        "Sink|Sink for a counter|Мойка|18 14 c3c6ca 8d9096 8d9096|0 0 0 18 1 14 1;1 -4 1 16 4 11 5;2 -3 2 14 4 9 0;8 0 12 2 7 1 5;8 6 8 2 1 5 5;8 5 8 2 1 1 5;5 1 12 2 1 1 r;11 1 12 2 1 1 b",
        "Hob|Hob for a counter|Варочная панель|18 14 26262a b5342e 8d9096|0 0 0 18 1 14 1;i2 0 2 5 1 5 4>9,0,0*2;i2 0 8 5 1 5 6>9,0,0*2;i2 1 8 5 4 5 G;6 3 10 3 1 1 k;6 0 0 1 1 1 h>2,0,0*4" };
    static readonly string[] TinyThings = {
        "Cup|a|a|6 5 f2efe8 6a3a24 cf9f35|i0 0 0 5 1 5 1;1 1 1 3 2 3 1;2 2 2 1 1 1 4;4 1 2 1 2 1 1",
        "Mug|a|a|5 4 b5342e 6a3a24 cf9f35|0 0 0 3 4 3 1;1 3 1 1 1 1 4;3 1 1 1 2 1 1",
        "Beer|a|a|5 4 e9c03f f2efe8 cf9f35|0 0 0 3 4 3 1;0 4 0 3 1 3 h;3 1 1 1 3 1 c;1 5 1 1 1 1 h",
        "Wine|a|a|3 3 a9d3df 7d221f cf9f35|0 0 0 3 1 3 1;1 1 1 1 2 1 1;0 3 0 3 2 3 4;0 5 0 3 1 3 1;1 5 1 1 1 1 0",
        "Bottle|a|a|2 2 35602f f2efe8 cf9f35|0 0 0 2 5 2 1;0 2 0 2 2 1 4;0 5 0 1 3 1 1",
        "Cocktail|a|a|5 3 c3e2ea db7a2b 5c9440|1 0 0 3 1 3 1;2 1 1 1 2 1 1;1 3 0 3 1 3 4;0 4 0 5 1 3 4;4 5 1 1 2 1 r",
        "Plate|a|a|7 7 f2efe8 b5342e 5c9440|i0 0 0 7 1 7 1;1 1 2 3 2 3 O;4 1 1 2 1 2 5;4 1 4 2 1 2 y",
        "Pasta|a|a|7 7 f2efe8 e9c03f b5342e|i0 0 0 7 1 7 1;i1 1 1 5 1 5 4;2 2 2 3 1 3 5;3 3 3 1 1 1 e",
        "PizzaS|a|a|11 11 c98a4b e9c03f b5342e|i0 0 0 11 1 11 1;i1 1 1 9 1 9 4;3 1 2 2 1 2 5;7 1 4 2 1 2 5;4 1 7 2 1 2 5;2 1 5 1 1 1 e;6 1 2 1 1 1 e;8 1 8 1 1 1 e",
        "BurgerS|a|a|10 5 c98a4b 5c9440 7a3b26|0 0 0 5 1 5 1;0 1 0 5 1 5 5;0 2 0 5 1 5 4;0 3 0 5 1 5 1;1 4 1 3 1 3 1;7 0 1 3 3 3 r;7 3 1 1 2 1 y;9 3 1 1 1 1 y;8 3 3 1 2 1 y",
        "CakeS|a|a|7 7 f2efe8 e59aa8 b5342e|i0 0 0 7 1 7 G;1 1 1 5 3 5 4;1 4 1 5 1 5 1;3 5 3 1 1 1 5;1 2 1 5 1 5 1;4 1 1 2 4 2 0",
        "Croissants|a|a|8 5 f2efe8 d99a4a cf9f35|0 0 0 8 1 5 1;1 1 1 3 1 1 4;1 1 2 1 1 1 4;5 1 2 2 1 2 4;2 1 3 2 1 1 4;2 2 1 1 1 1 4",
        "SushiS|a|a|10 5 5f3d26 f2efe8 db7a2b|0 0 0 10 1 5 1;1 1 1 2 1 1 4>3,0,0*3;1 2 1 2 1 1 5>3,0,0*3;1 1 3 1 1 1 k>2,0,0*4;1 2 3 1 1 1 h>2,0,0*4",
        "RamenS|a|a|7 6 b5342e e9c03f 26262a|1 0 1 4 1 4 k;0 1 0 6 2 6 1;1 3 1 4 1 4 4;1 3 1 2 1 1 h;3 3 3 2 1 1 e;0 4 2 7 1 1 n",
        "Teapot|a|a|8 5 f2efe8 2f62a8 cf9f35|1 0 0 5 3 5 1;1 1 0 5 1 5 4;2 3 1 3 1 3 1;3 4 2 1 1 1 4;6 1 2 1 1 1 1;7 2 2 1 1 1 1;0 1 2 1 2 1 1",
        "Candle|a|a|3 3 cf9f35 f2efe8 ffb347|0 0 0 3 1 3 1;1 1 1 1 3 1 4;1 4 1 1 1 1 5",
        "Vase|a|a|5 5 2f62a8 e59aa8 5c9440|1 0 1 3 3 3 1;2 3 2 1 3 1 5;1 3 3 1 2 1 5;1 6 1 3 2 3 4;2 7 2 1 1 1 y;0 5 3 2 2 2 r",
        "Fruit|a|a|8 7 9a6a3f b5342e db7a2b|1 0 1 6 1 5 1;0 1 0 8 1 7 1;1 2 1 3 2 3 4;4 2 1 3 2 3 5;2 2 4 3 2 2 a;4 4 2 2 1 2 y;5 2 4 2 2 2 v",
        "BooksS|a|a|7 6 b5342e 2f62a8 cf9f35|0 0 0 7 1 6 1;0 1 0 6 1 6 h;0 2 0 7 1 6 4;1 3 0 5 1 5 y",
        "LaptopS|a|a|10 8 8d9096 2f62a8 26262a|0 0 0 10 1 7 1;1 1 1 8 1 3 k;0 1 6 10 7 1 1;1 2 5 8 5 1 4;2 3 5 4 2 1 c",
        "PapersS|a|a|8 8 f2efe8 e9c03f 2f62a8|0 0 0 5 1 7 1;4 0 1 4 1 6 H;1 1 2 3 1 1 5;5 1 3 1 1 3 r",
        "LampS|a|a|6 6 cf9f35 ffe9a0 cf9f35|1 0 1 4 1 4 1;2 1 2 2 4 2 1;0 5 0 6 4 6 4;0 5 0 6 1 6 1",
        "PC|a|a|16 10 26262a 2f62a8 8d9096|5 0 5 6 1 4 1;7 1 6 2 3 2 1;0 3 5 16 10 1 1;1 4 4 14 8 1 4;3 6 4 6 4 1 c;2 0 0 10 1 3 5;13 0 1 2 1 2 5",
        "Menu|a|a|4 3 b5342e f2efe8 cf9f35|0 0 0 4 1 3 1;0 1 1 4 5 1 1;1 2 0 2 3 1 4",
        "Salt|a|a|5 2 f2efe8 26262a b5342e|0 0 0 1 2 1 1;2 0 0 1 2 1 4;4 0 0 1 3 1 5;4 0 1 1 1 1 5",
        "Popcorn|a|a|4 4 b5342e f2efe8 e9c03f|0 0 0 4 4 4 1;1 0 0 1 4 4 4;3 0 0 1 4 4 4;0 4 0 4 1 4 h;1 5 1 2 1 2 5",
        "Sundae|a|a|4 4 a9d3df e59aa8 b5342e|1 0 1 2 1 2 1;0 1 0 4 2 4 1;0 3 0 4 1 4 h;1 4 1 2 1 2 4;1 5 1 1 1 1 5;3 4 2 1 3 1 n",
        "Milkshake|a|a|3 3 e59aa8 f2efe8 b5342e|0 0 0 3 4 3 1;0 4 0 3 1 3 h;1 5 1 1 1 1 5;2 5 2 1 2 1 r",
        "Cards|a|a|8 8 b5342e f2efe8 2f62a8|1 0 1 2 1 3 4;5 0 4 2 1 3 4;3 0 3 2 1 2 1;0 0 5 1 1 1 y;6 0 1 1 2 1 r;1 0 6 1 3 1 5",
        "Toys|a|a|9 7 b5342e e9c03f 2f62a8|0 0 1 3 3 3 1;3 0 1 3 3 3 4;1 3 1 3 3 3 5;7 0 3 2 3 3 e",
        "Microscope|a|a|5 6 26262a c3c6ca 8d9096|0 0 0 5 1 6 1;2 1 4 1 6 1 1;1 6 1 3 1 4 1;1 4 1 2 4 2 4;1 2 0 3 1 3 5",
        "Phone|a|a|6 5 26262a f2efe8 cf9f35|0 0 0 6 2 5 1;1 2 1 4 1 3 4;0 3 1 6 1 2 1",
        "Till|a|a|10 9 26262a 2f8f8c 8d9096|0 0 0 10 3 9 1;1 3 5 8 5 1 1;2 4 4 6 3 1 4;1 1 0 8 1 1 5",
        "Cooler|a|a|12 8 c3c6ca f2efe8 cf9f35|0 0 0 12 1 8 1;0 1 0 1 7 8 c;11 1 0 1 7 8 c;0 8 0 12 1 8 1;1 1 2 3 3 4 4;5 1 2 3 2 4 O;8 1 2 3 3 4 p;0 4 1 12 1 7 1;1 5 2 4 2 4 O;6 5 2 4 2 4 y",
        "Coffee|a|a|14 9 c3c6ca 26262a b5342e|0 0 0 14 2 9 4;0 2 5 14 6 4 1;0 7 1 14 4 8 1;0 11 2 14 1 7 4;3 5 2 2 2 2 k;9 5 2 2 2 2 k;3 2 2 2 2 2 h;9 2 2 2 2 2 h;1 9 0 12 1 1 5;2 12 3 3 2 3 h;6 12 3 3 2 3 h",
        "Grinder|a|a|5 7 26262a c3e2ea 8d9096|0 0 0 5 5 7 1;1 5 2 3 1 4 5;0 6 1 5 4 5 4;1 2 0 3 1 1 h",
        "TapBeer|a|a|10 4 cf9f35 26262a cf9f35|1 0 1 2 6 2 1;7 0 1 2 6 2 1;1 5 1 8 2 2 1;2 4 0 1 1 1 1;5 4 0 1 1 1 1;7 4 0 1 1 1 1;2 7 1 1 3 1 k;5 7 1 1 3 1 r;7 7 1 1 3 1 k",
        "BreadB|a|a|12 7 c99a62 d99a4a 5f3d26|0 0 0 12 1 7 1;0 1 0 12 2 1 3k;0 1 0 1 2 7 3m;x1 1 1 10 4 3 4;x2 1 4 8 4 2 4;3 4 2 1 1 1 H>3,0,0*3",
        "Aquarium|a|a|16 9 6fa9c4 f2efe8 26262a|0 0 0 16 1 9 5;0 1 0 16 9 9 1;1 1 0 14 1 9 H;3 5 0 3 2 1 o;9 7 0 3 1 1 y;12 2 0 1 5 1 e;7 2 0 1 3 1 E;0 10 0 16 1 9 5",
        "Skull|a|a|5 5 f2efe8 26262a cf9f35|0 2 0 5 3 5 1;1 0 1 3 2 4 1;1 3 0 1 1 1 4;3 3 0 1 1 1 4;2 1 0 1 1 1 4" };
    static readonly string[] ShopThings = {
        "Counter|Counter with a till|Прилавок с кассой|48 16 9a6a3f e6d7b4 cf9f35|1 0 2 46 1 13 k;0 1 1 48 13 15 1;2 3 0 14 9 1 2>15,0,0*3;8 7 -1 2 1 1 5>15,0,0*3;0 14 0 48 2 16 4;8 16 5 11 2 8 K;8 18 7 11 5 2 K;9 19 9 9 3 1 C;10 18 6 7 1 1 r;+i31 16 5 4 1 4 5;+32 17 6 2 1 2 5;+u22 16 4 6 3 6 l;+22 19 4 2 2 2 *>2,0,0*3;+22 19 6 2 2 2 *>2,0,0*3;+38 16 4 7 1 6 h;+39 17 5 1 1 4 b;+14 5 15 1 1 1 5",
        "Pastry|Pastry case|Витрина с выпечкой|36 20 7a5232 26262a c3c6ca|1 0 3 34 1 16 k;0 1 2 36 9 18 1;2 3 1 9 5 1 2>11.5,0,0*3;0 10 1 36 1 19 4;0 11 1 1 11 1 4m;0 22 2 1 2 2 4m;0 24 4 36 2 16 1;0 11 2 1 11 17 cm;0 22 4 1 2 15 cm;0 11 19 36 13 1 3;1 17 7 34 1 12 5;1 23 5 34 1 1 y;+i3 11 5 9 4 9 P;+i4 15 6 7 1 7 h;+6 16 8 3 1 3 r;+i14 11 5 9 3 9 N;+i14 14 5 9 1 9 H;+17 15 7 1 1 1 r>2,0,2*2;+i25 11 5 9 5 9 y;+i25 13 5 9 1 9 h;+28 16 8 3 1 3 b;+3 18 9 3 2 3 o>5.4,0,0*6;+3 20 9 3 1 3 *>5.4,0,0*6;+6 11 3 3 2 1 h>11,0,0*3",
        "Grinder|Coffee grinder|Кофемолка|10 12 2f8f8c c3c6ca 26262a|1 0 1 8 2 10 5;2 2 5 6 9 6 1;3 7 2 4 3 3 4;4 6 1 2 1 5 5;4 5 2 2 1 2 h;u1 11 3 8 5 8 c;u2 11 3 6 4 6 N;1 16 3 8 1 8 5;3 17 5 4 1 4 5;7 9 4 2 1 1 r;+2 2 1 6 1 3 N",
        "Drinks|Drinks fridge|Холодильник с напитками|22 14 b5342e f2efe8 c3c6ca|1 0 1 20 2 12 k;0 2 0 22 38 14 1;1 4 0 20 28 10 0;1 4 9 20 28 1 h;1 4 0 20 1 1 5;1 31 0 20 1 1 5;1 4 0 1 28 1 5m;1 11 2 20 1 7 5>0,7,0*3;3 34 -1 16 5 1 4;4 35 -2 14 1 1 1;4 37 -2 14 1 1 1;21 14 -1 1 9 1 5;+3 4 3 2 5 2 *>3,0,0*6;+3 9 3 2 1 2 h>3,0,0*6;+3 12 3 2 4 2 *>3,0,0*6;+3 16 3 2 1 2 y>3,0,0*6;+3 19 3 3 4 3 *>4,0,0*4;+3 26 3 2 3 2 *>3,0,0*6;+3 29 3 2 1 2 h>3,0,0*6",
        "Freezer|Ice cream freezer|Морозильник с мороженым|34 20 f2efe8 2f62a8 c3c6ca|1 0 1 32 1 18 k;0 1 0 34 13 20 1;0 3 -1 34 2 1 4;0 14 0 34 2 20 5;2 9 2 30 7 16 0;2 9 2 30 1 16 g;+3 10 3 6 4 6 p>7.4,0,0*4;+3 10 11 6 4 6 h>7.4,0,0*4;+3 13 3 6 1 6 P;+10 13 3 6 1 6 N;+18 13 3 6 1 6 y;+25 13 3 6 1 6 a;+3 13 11 6 1 6 z;+10 13 11 6 1 6 H;+18 13 11 6 1 6 v;+25 13 11 6 1 6 o;+5 14 5 2 3 1 5;+20 14 13 2 3 1 5;!13 5 -1 1 0 .ppp../ppppp./phppp./ooooo./.ooo../..o...;0 16 9 34 1 2 5",
        "Vending|Vending machine|Торговый автомат|22 18 2f62a8 b5342e c3c6ca|1 0 1 20 2 16 k;0 2 0 22 36 18 1;1 12 0 14 23 6 0;1 12 5 14 23 1 k;1 11 -1 14 1 1 5;1 35 -1 14 1 1 5;1 12 -1 1 23 1 5;14 12 -1 1 23 1 5;2 17 1 12 1 5 5>0,6,0*3;2 4 -1 12 5 1 k;3 5 -2 10 3 1 g;16 24 -1 5 9 1 k;17 29 -2 3 3 1 C;17 25 -2 1 1 1 h>1,0,0*3;17 27 -2 1 1 1 h>1,0,0*3;17 20 -1 3 2 1 5;17 15 -1 3 3 1 k;1 36 -1 20 2 1 4;+3 13 2 2 3 3 *>3,0,0*4;+3 18 2 2 4 3 *>3,0,0*4;+3 24 2 2 4 3 *>3,0,0*4;+3 30 2 2 4 3 *>3,0,0*4",
        "Claw|Claw machine|Автомат с игрушками|20 20 e59aa8 7a4b9a c3c6ca|1 0 1 18 1 18 k;0 1 0 20 11 20 1;0 12 0 20 1 20 4;0 13 0 1 19 1 5q;0 32 0 20 5 20 1;2 33 -1 16 3 1 h;3 34 -2 2 1 1 r>4,0,0*4;1 13 19 18 19 1 b;4 3 -1 7 5 1 k;13 3 -1 4 5 1 4;12 13 -3 6 1 4 5;12 11 -2 6 2 2 1;14 14 -2 1 3 1 r;16 14 -2 1 1 1 y;8 25 9 1 7 1 5;6 23 7 5 2 5 5;6 20 7 1 3 1 5>4,0,0*2;+o2 13 3 6 6 6 F;+3 18 4 1 2 1 F>3,0,0*2;+3 16 2 1 1 1 k>2,0,0*2;+o9 13 4 6 6 6 y;+o13 13 10 6 6 6 b;+o4 13 11 7 6 7 e;+11 16 3 1 1 1 k;+13 17 3 2 1 1 o;+o8 14 12 5 6 5 r",
        "Gumballs|Gumball machine|Автомат с жвачками|12 12 b5342e c3c6ca cf9f35|i1 0 1 10 2 10 1;i3 2 3 6 2 6 1;i4 4 4 4 6 4 5;i2 10 2 8 2 8 1;1 12 1 10 4 10 1;4 13 0 4 2 1 4;5 13 -1 2 2 1 5;o0 16 0 12 10 12 c;+3 17 0 1 1 1 *>2,0,0*3;+2 18 0 1 1 1 *>2,0,0*4;+3 19 0 1 1 1 *>2,0,0*3;+0 18 3 1 1 1 *>0,0,2*3;+0 19 4 1 1 1 *>0,0,2*3;+11 18 3 1 1 1 *>0,0,2*3;+11 19 4 1 1 1 *>0,0,2*3;i2 25 2 8 2 8 1;i4 27 4 4 1 4 5",
        "Shelves|Shop shelves|Магазинный стеллаж|40 14 f2efe8 5c9440 8d9096|0 0 0 40 2 14 2;0 2 11 40 30 1 1;0 2 11 1 32 2 5m;1 10 2 38 1 9 1;1 18 3 38 1 8 1;1 26 4 38 1 7 1;0 1 -1 40 1 1 4;1 10 1 38 1 1 4;1 18 2 38 1 1 4;1 26 3 38 1 1 4;6 32 11 28 4 2 4;8 33 10 24 1 1 h;+2 2 3 4 6 6 *>5.2,0,0*7;+3 5 2 2 1 1 h>5.2,0,0*7;+2 11 4 3 4 4 *>4.1,0,0*9;+2 13 3 3 1 1 h>4.1,0,0*9;+2 19 5 2 4 3 *>3,0,0*12;+2 23 6 2 1 1 h>3,0,0*12;+3 27 6 5 3 4 *>7,0,0*5;+4 30 6 3 1 3 h>7,0,0*5",
        "Rail|Clothes rail|Вешалка с одеждой|38 14 aab1b9 9a6a3f 26262a|1 0 0 2 1 14 1m;1 1 6 2 27 2 1m;0 28 6 38 1 2 1;1 5 6 36 1 2 1;+4 26 5 1 1 4 4>3,0,0*10;+4 27 6 1 1 1 5>3,0,0*10;+3 {13~11~15} 3 2 13 8 *>3,0,0*3;+12 {9~13} 3 2 17 8 *>3,0,0*4;+24 {12~14~10} 3 2 14 8 *>3,0,0*3;+5 6 5 3 2 5 k>8,0,0*4;+32 0 2 5 4 8 b;+32 4 2 5 1 8 h",
        "DressForm|Dressmaker's form|Портновский манекен|12 12 e6d7b4 9a6a3f cf9f35|0 0 5 12 1 2 4;5 0 0 2 1 12 4;5 1 5 2 8 2 4;i0 9 1 12 5 10 1;i1 14 2 10 2 8 1;i2 16 3 8 3 6 1;i1 19 2 10 2 8 1;i0 21 1 12 4 9 1;i1 25 2 10 2 7 1;i4 27 4 4 2 4 2;5 29 5 2 1 2 4;f2 17 3 8 1 6 3;+3 19 0 1 7 1 ym;+3 26 1 1 1 1 ym;+8 12 0 1 1 1 r",
        "Dress|Dress on a stand|Платье на манекене|18 16 b5342e f2efe8 cf9f35|i5 0 4 8 1 8 g;8 1 7 2 6 2 g;n1 5 0 16 7 16 1;n3 12 2 12 5 12 1;i6 16 5 6 4 6 4;u5 19 4 8 6 8 1;4 22 6 2 4 4 1m;i7 25 6 4 1 4 F;8 26 7 2 2 2 F;f1 5 0 16 1 16 4;f2 9 1 14 1 14 4;8 21 4 2 2 1 4",
        "Suit|Suit on a stand|Костюм на манекене|16 12 24365f f2efe8 b5342e|i4 0 2 8 1 8 g;5 1 5 3 11 3 3m;5 1 4 3 1 4 km;4 12 4 8 2 5 1;3 14 3 10 11 6 1;1 14 4 2 11 4 3m;1 13 4 2 1 4 hm;6 16 2 4 9 1 4;7 17 1 2 7 1 5;5 23 2 1 2 1 2m;6 15 2 1 9 1 2m;6 25 4 4 1 4 h;7 26 5 2 2 2 F;4 27 3 8 1 7 k;5 28 4 6 4 5 k;5 28 4 6 1 5 5;11 20 2 1 1 1 5",
        "Shoes|Shoe shelves|Полка с обувью|34 12 9a6a3f f2efe8 cf9f35|0 0 1 1 28 11 3m;0 27 0 34 1 12 1;1 0 2 32 1 10 1;1 9 3 32 1 9 1;1 18 4 32 1 8 1;0 1 11 34 26 1 2;+3 1 4 2 2 6 *>3,0,0*2;+11 1 4 2 5 3 N>3,0,0*2;+11 1 3 2 2 6 N>3,0,0*2;+19 1 4 2 2 6 *>3,0,0*2;+27 1 4 2 4 3 k>3,0,0*2;+27 1 3 2 2 6 k>3,0,0*2;+3 10 5 2 2 6 k>3,0,0*2;+11 10 5 2 2 6 *>3,0,0*2;+19 10 6 2 4 3 r>3,0,0*2;+19 10 4 2 2 6 r>3,0,0*2;+27 10 5 2 2 6 *>3,0,0*2;+3 19 6 2 2 5 *>3,0,0*2;+11 19 6 2 2 5 h>3,0,0*2;+20 19 5 7 3 5 F;+20 22 5 7 1 5 o",
        "Hats|Hats on a stand|Шляпы на стойке|30 14 6a452b b5342e cf9f35|0 0 2 30 2 10 1;1 2 6 28 1 2 2;5 2 6 2 8 2 1;14 2 6 2 16 2 1;23 2 6 2 6 2 1;i1 10 2 10 1 10 k;i3 11 4 6 4 6 k;i3 11 4 6 1 6 4;i8 18 0 14 1 14 l;i11 19 3 8 3 8 l;i11 19 3 8 1 8 b;i20 8 3 8 3 8 e;20 8 1 8 1 4 e;+i3 2 2 6 3 6 4;+i17 2 1 8 1 8 h;+i19 3 3 4 2 4 h",
        "Menu|Menu board|Меню на стене|46 3 6a452b 26262a f2efe8|0 0 1 46 22 2 1;1 1 0 14 20 1 4>15,0,0*3;0 21 0 46 1 1 2;0 0 0 46 1 1 2;!3 13 -1 1 0 ..hhhh..../..hhhhhh../..hhhh.h../..hhhhh.../...hh...../.hhhhhh...;!17 13 -1 1 0 ....oo..../...oooo.../..oorooo../..oooorro./.yyyyyyyy./..........;!32 13 -1 1 0 ...pppp.../..pppppp../..pppphp../...yyyy.../....yy..../..........;3 10 -1 8 1 1 h>15,0,0*3;3 7 -1 6 1 1 g>15,0,0*3;3 4 -1 8 1 1 g>15,0,0*3;11 7 -1 2 1 1 y>15,0,0*3;12 4 -1 1 1 1 y>15,0,0*3",
        "Trolley|Shopping trolley|Тележка|16 24 c3c6ca b5342e 26262a|2 0 2 1 2 2 5m;3 0 19 1 2 2 5m;2 2 2 1 2 20 1m;3 3 2 10 1 1 1;1 7 1 14 1 20 1;1 8 1 14 9 1 0;1 8 1 1 8 1 1m;1 8 20 1 6 1 1m;1 10 1 1 1 20 1m;1 13 1 1 1 20 1m;1 15 1 1 1 20 1m;1 10 0 14 1 1 1;1 13 0 14 1 1 1;1 15 0 14 1 1 1;4 8 0 1 8 1 1>3,0,0*4;1 8 6 1 7 1 1m>0,0,5*3;1 14 21 14 1 1 1;2 4 20 1 12 1 1m;0 15 21 16 2 1 4;1 14 0 1 2 1 5m;+3 8 3 5 5 5 *;+9 8 4 4 7 4 *;+3 8 10 4 4 7 *;+8 8 11 6 3 5 e;+9 11 12 2 3 2 r",
        "Baskets|Shopping baskets|Корзинки|18 14 b5342e 26262a c3c6ca|0 0 0 2 1 14 5m;2 0 6 14 1 2 5;1 1 1 16 6 12 1;2 7 0 14 1 14 2;1 7 1 16 1 12 2;1 9 1 16 1 12 2;1 11 1 16 1 12 2;1 13 1 16 1 12 2;2 8 2 14 1 10 1;2 10 2 14 1 10 1;2 12 2 14 1 10 1;2 13 2 14 1 10 0;3 2 0 1 4 1 2>2,0,0*6;1 14 6 1 4 1 4m;1 18 6 16 1 1 4;6 18 5 6 1 3 5",
        "Scales|Shop scales|Весы с циферблатом|18 14 b5342e f2efe8 cf9f35|1 0 1 16 2 12 k;1 2 1 16 3 12 1;3 5 5 12 1 6 1;3 6 5 2 4 4 5;1 10 1 7 1 11 5;0 11 0 9 1 13 5;1 11 1 7 1 11 0;11 5 6 4 4 4 1;z9 8 5 10 10 4 1;z10 9 4 8 8 1 4;13 13 3 1 3 1 k;14 14 3 1 1 1 r;11 13 3 1 1 1 k;16 13 3 1 1 1 k;14 16 3 1 1 1 k;+o1 11 2 4 4 4 r;+o4 11 6 4 4 4 z;+o2 11 7 3 3 3 o",
        "Flowers|Flower stand|Цветочный прилавок|38 20 9a6a3f 8d9096 e59aa8|0 0 9 38 9 11 1;0 0 0 38 3 9 2;0 2 -1 38 1 1 3;0 8 8 38 1 12 3;u1 3 1 7 6 7 4>9.4,0,0*4;u1 9 11 7 6 7 4>9.4,0,0*4;+o0 8 0 9 6 9 e>9.4,0,0*4;+o0 14 10 9 7 9 E>9.4,0,0*4;+1 12 1 2 2 2 r>3,0,3*3;+6 12 1 2 2 2 r;+1 12 6 2 2 2 r;+10 12 1 2 2 2 y>3,0,3*3;+15 12 1 2 2 2 y;+10 12 6 2 2 2 y;+20 12 1 2 2 2 h>3,0,3*3;+25 12 1 2 2 2 h;+20 12 6 2 2 2 v;+29 12 1 2 2 2 o>3,0,3*3;+34 12 1 2 2 2 p;+29 12 6 2 2 2 o;+1 19 11 2 2 2 p>3,0,2*3;+6 19 11 2 2 2 P;+10 19 11 2 2 2 v>3,0,2*3;+15 19 11 2 2 2 h;+20 19 11 2 2 2 r>3,0,2*3;+25 19 11 2 2 2 h;+29 19 11 2 2 2 y>3,0,2*3;+34 19 11 2 2 2 y",
        "Bread|Bread rack|Хлебный стеллаж|36 14 9a6a3f 6a452b e6d7b4|0 0 2 2 38 12 3m;0 38 1 36 2 13 1;0 2 12 36 36 2 2;2 3 2 32 1 10 1;2 13 3 32 1 9 1;2 23 4 32 1 8 1;+o3 4 3 9 6 8 O;+4 8 4 1 1 6 H>3,0,0*3;+o13 4 3 9 6 8 l;+14 8 4 1 1 6 h>3,0,0*3;+o23 4 3 9 6 8 N;+24 8 4 1 1 6 l>3,0,0*3;+x3 14 4 14 4 4 F;+x3 14 8 14 4 4 o;+x19 14 4 13 4 4 l;+x19 14 8 13 4 4 F;+u4 24 5 9 4 7 l;+4 25 6 2 12 2 F>3,1,0*3;+5 25 9 2 11 2 O>3,0,0*3;+u20 24 5 11 3 7 l;+o20 26 5 5 4 4 y;+o24 26 5 5 4 4 F;+o27 26 8 4 4 4 y;+0 39 0 36 1 1 5",
        "BarberPole|Barber's pole|Шест парикмахерской|12 14 c3c6ca b5342e 2f62a8|3 6 11 6 20 3 6;4 9 8 4 2 4 1;4 23 8 4 2 4 1;i1 7 1 10 2 8 1;i1 25 1 10 2 8 1;i2 9 2 8 16 6 h;!2 9 1 1 0 .44hh55./44hh55hh/4hh55hh4/hh55hh44/h55hh44h/55hh44hh/5hh44hh5/hh44hh55/h44hh55h/44hh55hh/4hh55hh4/hh55hh44/h55hh44h/55hh44hh/5hh44hh5/.h44hh5.;2 10 3 1 2 4 4m>0,6,0*3;2 12 3 1 2 4 5m>0,6,0*2;d2 27 2 8 3 6 1;5 30 4 2 1 2 1",
        "Jukebox|Jukebox|Музыкальный автомат|20 14 7d3f2a e9c03f c3c6ca|1 0 1 18 1 12 k;0 1 1 20 19 13 1;z0 10 1 20 20 13 1;r0 10 0 20 20 1 4;0 2 0 1 18 1 4m;r1 11 0 18 18 1 r;1 2 0 1 18 1 rm;r2 12 0 16 16 1 o;2 2 0 1 18 1 om;4 19 0 12 6 1 C;5 20 -1 10 2 1 k;6 22 -1 2 1 1 5>3,0,0*3;3 15 -1 14 3 2 5;4 16 -2 2 1 1 r>2.5,0,0*5;4 3 0 12 11 1 5;5 4 -1 1 9 1 1>2,0,0*5;8 7 -2 4 3 1 4",
        "Popcorn|Popcorn cart|Тележка с попкорном|20 16 b5342e f2efe8 cf9f35|e-1 0 4 2 8 8 k;e19 0 4 2 8 8 k;-1 1 7 1 6 2 5m;-1 3 5 1 2 6 5m;1 5 1 18 9 14 1;2 7 0 16 5 1 4;4 8 -1 2 3 1 1>5,0,0*3;0 14 0 20 1 16 5;1 15 1 1 13 1 5q;1 28 0 18 2 16 1;0 30 1 20 1 14 4;3 31 3 14 2 10 1;1 15 14 18 13 1 C;8 24 7 4 3 4 5;9 27 8 1 1 1 5;+o2 14 3 16 8 11 y;+4 19 2 2 1 2 h>4,0,0*4;+3 18 4 2 1 2 h>5,1,1*3;+6 21 6 2 1 2 h>4,0,1*2;+3 15 2 3 4 2 4;+3 19 2 3 1 2 y;0 13 -3 2 1 4 wm",
        "SoftServe|Soft ice cream machine|Аппарат мягкого мороженого|14 18 f2efe8 2f62a8 c3c6ca|1 0 1 12 1 16 k;0 1 2 14 30 16 1;1 2 1 12 6 1 5;1 9 0 12 2 3 5;2 10 -1 10 0 3 k;1 20 0 12 5 2 5;4 17 0 2 3 2 5>4,0,0*2;4 23 -1 1 3 1 k>4,0,0*2;1 26 1 12 4 1 4;3 27 0 8 2 1 h;!4 27 -1 1 0 .pp./pppp/.oo.;+3 11 0 3 3 2 o;+3 14 0 3 2 2 H;+4 16 0 1 1 1 H;1 31 3 12 1 14 5;+u2 32 6 4 5 4 l>5,0,0*2",
        "News|Newspaper stand|Газетная стойка|30 14 35602f 484a50 e6d7b4|0 0 0 2 30 14 3m;2 0 3 26 2 11 1;2 2 12 26 28 2 1;0 30 1 30 2 13 1;4 31 0 22 3 1 5;!6 32 -1 1 0 hhh.hh.h.h.hhh;2 10 7 26 1 6 1;2 18 9 26 1 4 1;+3 2 4 6 6 2 h>6.4,0,0*4;+4 6 3 4 1 1 k>6.4,0,0*4;+4 3 3 4 2 1 g>6.4,0,0*4;+3 11 8 4 6 2 *>5,0,0*5;+4 14 7 2 2 1 h>5,0,0*5;+3 19 10 4 6 1 *>5,0,0*5;+4 23 9 2 1 1 h>5,0,0*5;2 25 9 26 1 3 1",
        "Postcards|Postcard spinner|Стойка с открытками|16 16 26262a b5342e c3c6ca|i2 0 2 12 1 12 1;7 1 7 2 34 2 5;3 6 3 10 1 10 1>0,7,0*4;3 5 2 10 1 1 5k>0,7,0*4;2 5 3 1 1 10 5m>0,7,0*4;4 7 4 8 25 8 0;7 1 7 2 34 2 5;+4 7 3 3 5 1 *k>5,0,0*2;+4 14 3 3 5 1 *k>5,0,0*2;+4 21 3 3 5 1 *k>5,0,0*2;+4 28 3 3 5 1 *k>5,0,0*2;+3 7 4 1 5 3 *m>0,0,5*2;+3 14 4 1 5 3 *m>0,0,5*2;+3 21 4 1 5 3 *m>0,0,5*2;+3 28 4 1 5 3 *m>0,0,5*2;3 34 3 10 1 10 1;4 35 7 8 4 2 4",
        "Bar|Bar with beer taps|Барная стойка|44 16 6a452b 3a2c28 cf9f35|1 0 3 42 1 12 k;0 1 2 44 16 14 1;2 3 1 9 11 1 2>10.3,0,0*4;0 17 0 44 2 16 4;0 4 -1 44 1 1 5;4 2 0 1 2 1 5>17.5,0,0*3;14 19 6 16 1 4 5;16 20 7 2 6 2 5>5,0,0*3;16 25 5 2 1 2 5>5,0,0*3;16 27 6 2 5 1 r;21 27 6 2 5 1 e;26 27 6 2 5 1 b;15 26 7 14 1 2 5;+5 19 4 3 4 3 y;+5 23 4 3 1 3 h;+8 20 5 1 2 1 c;+34 19 5 3 3 3 y;+34 22 5 3 2 3 h;+37 20 6 1 2 1 c;+38 19 10 2 6 2 e;+38 25 10 1 2 1 e",
        "Sushi|Sushi counter|Витрина с суши|40 16 3a2c28 e6d7b4 b5342e|0 0 2 40 13 14 1;1 1 1 1 11 1 2>3.8,0,0*11;0 13 0 40 2 16 4;1 15 5 38 6 9 0;1 15 4 1 6 10 2m;1 21 4 38 1 11 2;1 15 13 38 6 1 C;2 15 5 36 1 8 h;+3 16 6 3 1 2 h>4,0,0*9;+3 17 6 3 1 2 o>8,0,0*5;+7 17 6 3 1 2 r>8,0,0*4;+3 16 10 2 2 2 k>4,0,0*9;+3 18 10 2 0 2 h>4,0,0*9;+4 15 1 4 1 3 5;+5 16 2 1 1 1 k>1,0,0*2;+30 15 1 6 1 2 w;+u20 15 1 3 3 3 h;+i12 15 1 2 4 2 k",
        "Pizza|Pizza oven|Печь для пиццы|36 34 f2efe8 b06a43 484a50|0 0 0 36 12 34 1;0 11 -2 36 2 36 g;5 1 -1 26 8 3 0;5 1 2 26 8 1 k;+x6 1 0 24 3 3 w;+x7 4 0 22 3 3 N;+x6 1 -1 11 2 2 l;2 13 2 32 10 32 1;d2 13 2 32 22 32 1;10 13 0 16 10 6 4;z10 15 0 16 16 6 4;12 13 -1 12 8 16 0;z12 15 -1 12 12 16 0;12 13 14 12 12 1 k;12 13 -1 12 0 15 g;+15 13 11 6 2 3 N;+15 15 11 2 4 2 o>2,0,0*3;+16 17 12 1 3 1 y>2,0,0*2;14 30 12 8 14 8 1;13 43 11 10 2 10 4;+i14 13 2 8 1 7 y;+i15 14 3 6 0 5 r;+l30 1 -2 33 34 4 w;+30 30 3 6 8 1 5",
        "Queue|Rope barrier|Ограждение с канатом|42 8 cf9f35 b5342e cf9f35|i0 0 0 8 1 8 1;i1 1 1 6 1 6 1;3 2 3 2 12 2 1;i2 13 2 4 1 4 1;o2 14 2 4 4 4 1;i34 0 0 8 1 8 1;i35 1 1 6 1 6 1;37 2 3 2 12 2 1;i36 13 2 4 1 4 1;o36 14 2 4 4 4 1;5 12 3 3 2 2 4;8 11 3 3 2 2 4;11 10 3 3 2 2 4;14 9 3 4 2 2 4;18 8 3 6 2 2 4;24 9 3 4 2 2 4;28 10 3 3 2 2 4;31 11 3 3 2 2 4;34 12 3 3 2 2 4",
        "Fitting|Fitting room|Примерочная|28 22 e6d7b4 b5342e cf9f35|0 0 0 2 38 22 1m;0 0 20 28 38 2 1;0 38 0 28 2 22 2;2 0 2 24 1 18 l;2 34 1 24 1 1 5;2 3 1 2 31 2 4>4,0,0*4;4 3 2 2 31 1 8>4,0,0*4;3 34 0 1 2 1 5>4,0,0*4;19 8 19 6 24 1 5;20 9 18 4 22 1 C;19 6 13 7 2 6 w;19 1 14 1 5 4 w;25 1 14 1 5 4 w;+8 39 -1 12 4 1 4;+!10 40 -2 1 0 h.h.h.h.;+22 1 6 2 2 4 k>3,0,0*2",
        "Candyfloss|Candy floss cart|Сахарная вата|20 18 e59aa8 f2efe8 c3c6ca|e0 0 5 2 8 8 k;e18 0 5 2 8 8 k;0 1 8 1 6 2 5m;0 3 6 1 2 6 5m;1 4 2 18 9 14 1;2 6 1 2 6 1 4>4,0,0*4;0 13 1 20 1 16 4;u2 14 2 16 5 14 5;i4 17 4 12 2 10 0;i4 16 4 12 1 10 g;i8 16 7 4 3 4 5;+o4 17 4 12 7 10 1;+9 20 0 1 9 1 w;+o6 26 -3 7 8 7 1;+o7 28 -2 5 5 5 2;2 13 15 1 20 1 5m;1 33 3 18 2 14 1;0 32 2 2 1 16 4m>4,0,0*2;8 32 2 4 1 16 4",
        "Atm|Cash machine|Банкомат|16 14 2f62a8 c3c6ca 5c9440|0 0 0 16 30 14 1;1 1 -1 14 8 1 3;1 10 -2 14 2 3 4;s1 10 -2 14 4 4 4;2 15 -1 12 8 2 k;3 16 -2 8 6 1 C;4 20 -3 5 1 1 h;4 18 -3 3 1 1 5;12 19 -2 1 2 1 e;12 16 -2 2 1 1 k;3 12 -3 1 1 1 k>2,0,0*3;3 11 -4 1 1 1 k>2,0,0*3;10 11 -3 4 1 2 k;1 25 -1 14 4 1 h;2 26 -2 5 2 1 5;8 26 -2 6 1 1 1;+10 11 -5 3 1 3 5",
        "PhotoBooth|Photo booth|Фотобудка|36 20 b5342e f2efe8 26262a|0 0 0 36 38 20 1;13 2 0 21 34 18 0;13 1 1 21 1 18 g;13 30 1 21 1 1 5;25 6 1 2 24 2 4>3,0,0*3;26 6 2 2 24 1 8>3,0,0*3;16 1 9 6 9 6 k;i15 10 8 8 2 8 r;2 8 -1 9 20 1 4;3 9 -2 3 4 1 F>4,0,0*2;3 14 -2 3 4 1 H>4,0,0*2;3 19 -2 3 4 1 F>4,0,0*2;3 11 -3 1 1 1 k>4,5,0*2;5 11 -3 1 1 1 k>4,5,0*2;3 20 -3 1 1 1 k;5 20 -3 1 1 1 k;3 3 -1 7 3 1 5;1 33 -1 34 4 1 4;!6 34 -2 1 0 111.1.1.111.111.111/111.111.1.1..1..1.1/1...1.1.111..1..111",
        "PhoneBox|Telephone box|Телефонная будка|20 20 b5342e 7d221f e6d7b4|0 0 0 20 2 20 2;1 2 1 18 6 18 1;1 8 1 3 30 3 1q;1 36 1 18 6 18 1;0 40 0 20 2 20 1;2 42 2 16 2 16 1;4 44 4 12 1 12 2;3 37 0 14 3 1 5;4 38 -1 1 1 1 k>2,0,0*6;4 8 1 1 28 1 1k>5.5,0,0*3;1 8 4 1 28 1 1m>0,0,5.5*3;4 13 1 12 1 1 1k>0,5,0*5;1 13 4 1 1 12 1m>0,5,0*5;4 8 2 12 28 1 ck;2 8 4 1 28 12 cm;4 8 2 12 28 1 0;4 8 17 12 28 1 k;7 18 14 6 9 3 k;8 23 13 4 3 1 5;6 20 13 1 6 2 k;3 40 -1 14 1 1 5" };
    static readonly string[] SeatThings = {
        "Dining|Carved chair|Стул с резной спинкой|12 12 9a6a3f b5342e cf9f35|1 0 1 2 8 2 3q;0 8 0 12 2 12 1;1 7 1 10 1 10 3;1 10 10 10 13 2 1;2 23 10 8 1 2 2;3 12 10 6 1 2 0;3 20 10 6 1 2 0;3 14 10 1 5 2 0m;5 14 10 2 5 2 2;4 15 10 4 3 2 1;5 16 10 2 1 2 0;+1 10 1 10 1 8 4",
        "Windsor|Windsor chair|Виндзорский стул|14 14 6a452b b5342e cf9f35|i0 8 1 14 2 13 1;l3 7 3 1 0 0 3m;l3 7 11 1 0 13 3m;3 4 2 8 1 1 3;3 4 11 8 1 1 3;1 10 11 1 10 1 2m;3 10 12 1 13 1 2>2,0,0*4;10 10 12 1 13 1 2;2 23 12 10 2 1 1;0 16 3 1 1 9 1m;0 10 4 1 6 1 2m;0 16 11 14 1 1 1",
        "Bentwood|Bentwood café chair|Венский стул|14 14 4a3020 c99a62 cf9f35|i1 9 1 12 2 12 1;i2 11 2 10 1 10 4;1 0 2 1 9 1 1m;1 0 11 1 9 1 1m;f1 5 1 12 1 12 1;r1 10 12 12 15 1 1;r3 10 12 8 12 1 1;2 10 12 1 5 1 1m;+l4 13 12 9 19 12 3;+l9 13 12 4 19 12 3",
        "Shell|Shell chair|Стул-ракушка|14 14 f2efe8 9a6a3f 26262a|l4 7 4 1 0 1 4m;l4 7 10 1 0 13 4m;4 5 4 6 1 6 5;2 8 0 10 2 12 1;1 9 0 1 2 11 1m;0 10 2 1 3 10 1m;2 10 11 10 9 2 1;1 11 10 1 7 2 1m;3 19 12 8 2 1 1;0 12 7 1 2 5 1m;3 9 1 8 1 9 2",
        "Wicker|Wicker armchair|Плетёное кресло|16 15 c99a62 b5342e 6a452b|1 0 1 2 4 2 5q;0 4 0 16 5 15 1;0 6 0 16 1 1 3k;0 6 0 1 1 15 3m;2 9 1 12 1 11 4;0 9 0 2 3 12 1m;0 12 3 2 2 10 1m;0 14 7 2 3 7 1m;0 17 10 2 4 5 1m;1 9 12 14 14 2 1;2 23 12 12 2 2 1;3 11 11 1 1 1 3>3,0,0*4;4 14 11 1 1 1 3>3,0,0*3;3 17 11 1 1 1 3>3,0,0*4;4 20 11 1 1 1 3>3,0,0*3",
        "BarStool|Round bar stool|Барный стул круглый|12 12 aab1b9 b5342e c3c6ca|i1 0 1 10 1 10 1;i4 1 4 4 1 4 1;5 2 5 2 16 2 1;f2 7 2 8 1 8 1;5 7 2 2 1 8 1;i1 18 1 10 1 10 5;i0 19 0 12 3 12 4;i2 22 2 8 0 8 9",
        "Milking|Three-legged stool|Табурет на трёх ножках|12 12 9a6a3f 6a452b cf9f35|i0 8 0 12 2 12 1;i1 10 1 10 0 10 2;l3 7 3 1 0 0 4;l8 7 3 10 0 0 4;l6 7 9 6 0 11 4;5 9 5 2 1 2 0",
        "Stool|Kitchen stool|Табуретка|12 12 f2efe8 9a6a3f cf9f35|1 0 1 2 9 2 1q;2 3 1 8 1 1 1k;1 5 2 1 1 8 1m;1 7 1 10 2 10 3;0 9 0 12 2 12 4;5 10 4 2 1 4 0",
        "Club|Leather club chair|Кожаное клубное кресло|24 22 6a2f22 4a3020 cf9f35|1 0 1 2 2 2 4q;1 2 1 22 5 20 3;0 3 1 5 9 20 1m;z0 9 0 6 6 21 1m;z1 10 -1 4 4 1 2m;5 7 0 14 4 16 2;4 7 16 16 11 5 1;x3 15 15 18 6 6 1;7 12 15 1 1 1 5>3,0,0*4;9 15 14 1 1 1 5>3,0,0*3;1 4 0 1 1 1 5m>0,2,0*3",
        "Wing|Wing chair|Кресло с ушами|22 20 35602f 6a452b cf9f35|1 0 1 2 4 2 4q;1 4 1 20 4 18 3;5 8 0 12 3 14 2;1 8 1 4 6 16 1m;z1 12 0 4 4 16 1m;3 8 14 16 18 4 1;1 14 10 3 13 7 1m;2 26 12 3 2 5 1m;4 26 14 14 3 4 1;6 13 13 1 1 1 5>3,0,0*4;8 17 13 1 1 1 5>3,0,0*3;6 21 13 1 1 1 5>3,0,0*4;+7 11 11 8 6 2 y",
        "Rocking|Rocking chair|Кресло-качалка|16 26 9a6a3f b5342e cf9f35|1 0 6 2 1 12 3m;1 1 2 2 1 4 3m;1 1 18 2 1 4 3m;1 2 0 2 1 2 3m;1 2 22 2 1 3 3m;1 1 6 2 9 2 1m;1 1 16 2 9 2 1m;1 10 4 14 2 14 1;1 12 6 1 5 1 1m;0 17 4 2 1 14 1m;1 12 17 2 14 2 1m;3 13 18 1 12 1 2>2,0,0*5;2 25 17 12 3 2 1;+3 12 5 10 1 11 4;+3 13 16 10 8 1 4;+3 15 15 10 1 1 9;+3 18 15 10 1 1 9",
        "BeanBag|Bean bag|Кресло-мешок|22 22 db7a2b 2f8f8c f2efe8|o0 -3 0 22 14 22 1;o2 2 8 18 16 13 1;o5 8 0 12 8 11 2;l11 14 20 11 2 21 3;l4 13 18 1 3 14 3m;11 17 15 1 2 1 3;0 -3 0 22 3 22 0",
        "Office|Office chair|Офисное кресло|18 18 26262a 484a50 c3c6ca|8 2 1 2 1 16 5;1 2 8 16 1 2 5;8 0 0 2 2 2 k;8 0 16 2 2 2 k;0 0 8 2 2 2 km;8 3 8 2 6 2 5;2 9 1 14 3 14 1;3 12 2 12 1 12 4;8 11 15 2 5 1 5;3 14 14 12 13 2 1;4 27 14 10 1 2 1;4 16 13 10 1 1 4>0,3,0*4;1 10 7 1 5 2 5m;0 15 4 2 1 8 1m",
        "Gaming|Gaming chair|Игровое кресло|20 20 26262a b5342e 8d9096|9 2 1 2 1 18 5;1 2 9 18 1 2 5;9 0 0 2 2 2 k;9 0 18 2 2 2 k;0 0 9 2 2 2 rm;9 3 9 2 5 2 5;3 8 2 14 3 14 1;2 9 1 2 3 14 4m;3 11 14 14 14 3 1;2 13 13 2 8 3 4m;1 15 13 1 5 2 4m;4 25 14 12 6 3 1;3 26 14 1 4 2 4m;7 27 13 6 3 1 4;6 12 13 8 4 1 4;9 14 13 2 9 1 4;1 9 8 1 6 2 5m;0 15 5 2 1 8 1m",
        "DeckChair|Beach deck chair|Шезлонг|18 30 c99a62 2f62a8 f2efe8|0 0 2 1 1 24 1m;l1 1 25 1 11 3 1m;l1 1 3 1 24 27 1m;2 11 2 14 1 1 1;2 24 27 14 1 1 1;l1 12 14 1 0 22 2m;3 10 3 12 1 3 4;3 8 6 12 2 2 4;3 7 8 12 1 4 4;3 8 12 12 1 3 4;3 9 15 12 2 2 4;3 11 17 12 2 2 4;3 13 19 12 3 2 4;3 16 21 12 3 2 4;3 19 23 12 3 2 4;3 22 25 12 2 2 4;5 10 3 2 1 3 5m;5 8 6 2 2 2 5m;5 7 8 2 1 4 5m;5 8 12 2 1 3 5m;5 9 15 2 2 2 5m;5 11 17 2 2 2 5m;5 13 19 2 3 2 5m;5 16 21 2 3 2 5m;5 19 23 2 3 2 5m;5 22 25 2 2 2 5m;+4 20 22 10 3 2 y",
        "Garden|Garden slat chair|Садовое кресло из реек|22 24 7fb2d0 5c9440 cf9f35|1 0 2 2 13 2 1m;1 0 17 2 13 2 1m;0 13 0 4 1 19 2m;3 8 1 16 1 1 1;3 8 2 16 2 3 1;3 7 5 16 2 3 2;3 6 8 16 2 3 1;3 5 11 16 2 3 2;3 4 14 16 2 3 1;3 5 16 3 21 2 1m;6 5 16 2 22 2 2m;8 5 16 3 23 2 1m;4 16 18 14 1 1 3;4 24 18 14 1 1 3;+7 9 13 8 7 3 y;+1 14 4 2 3 2 o",
        "Throne|Throne|Трон|24 22 cf9f35 7d221f e9c03f|0 0 0 24 2 22 g;2 2 0 20 2 20 G;4 4 3 3 5 3 1q;4 4 4 16 5 14 3;5 9 4 14 2 13 4;3 9 3 3 8 3 1m;3 16 3 3 2 14 1m;o3 17 2 3 3 3 5m;4 9 17 16 26 3 1;6 11 16 12 19 1 4;3 9 17 2 28 3 2m;o2 37 16 4 4 4 5m;8 35 17 8 5 3 1;10 40 17 4 3 3 1;11 43 18 2 2 1 5;11 38 16 2 2 1 r;8 14 15 1 1 1 5>4,0,0*3;10 18 15 1 1 1 5>4,0,0*2;8 22 15 1 1 1 5>4,0,0*3;10 26 15 1 1 1 5>4,0,0*2;8 30 15 1 1 1 5>4,0,0*3",
        "Egg|Hanging egg chair|Подвесное кресло-яйцо|26 26 c99a62 e6d7b4 484a50|f2 0 2 22 2 22 5;12 1 2 2 1 22 5;12 1 22 2 38 2 5;12 39 13 2 2 11 5;12 41 16 2 1 6 5;12 32 12 2 8 2 5;o2 7 4 22 27 18 1;o4 9 2 18 22 16 0;5 10 7 1 1 1 0;o5 8 5 16 7 14 4;l3 14 5 3 26 9 3m;l6 7 6 5 30 10 3m;+9 13 13 8 7 3 y",
        "Booth|Diner booth|Диванчик в кафе|28 14 b5342e 26262a c3c6ca|1 0 1 26 2 12 4;0 2 0 28 7 14 1;0 8 -1 28 2 11 2;1 10 10 26 10 3 1;0 9 12 28 11 2 3;1 12 9 26 1 1 3;1 15 9 26 1 1 3;0 19 9 28 3 5 1;1 22 10 26 0 3 2;0 4 -1 28 1 1 5",
        "Pouf|Pouf|Пуф|16 16 7a4b9a cf9f35 cf9f35|i2 0 2 12 1 12 4;i0 1 0 16 9 16 1;i1 10 1 14 1 14 2;f0 5 0 16 1 16 4;7 11 7 2 1 2 5;4 11 7 1 0 2 3m;+!5 11 5 1 1 .3..3./3....3/....../3....3/.3..3.",
        "Wheelchair|Wheelchair|Инвалидное кресло|22 26 26262a 2f62a8 c3c6ca|e0 0 8 2 17 17 1m;x0 7 15 2 3 3 5m;2 8 15 1 4 2 5m;0 8 9 1 1 15 5m;0 1 16 1 15 1 5m;3 11 5 16 2 14 4;3 13 18 16 13 2 4;3 13 18 1 13 2 5m;3 12 4 1 6 1 5m;3 18 4 1 1 14 1m;2 24 19 1 1 5 1m;3 4 2 1 9 1 5m;e2 0 1 1 5 5 1m;4 3 -2 6 1 4 5m;3 10 5 1 1 14 5m",
        "Barber|Barber's chair|Парикмахерское кресло|22 28 b5342e f2efe8 c3c6ca|i5 0 8 12 1 12 5;i7 1 10 8 2 8 5;i9 3 12 4 6 4 5;4 9 6 14 4 14 1;3 10 6 1 4 14 4m;1 14 7 3 2 11 1m;1 11 8 1 3 2 5m;1 11 16 1 3 2 5m;5 13 18 12 13 3 1;5 13 17 1 13 1 4m;9 26 19 4 4 1 5;7 29 18 8 5 3 1;6 5 0 10 1 4 5;6 6 -1 10 1 2 5;7 6 4 1 5 2 5m;5 9 4 12 5 2 1;12 6 13 11 1 1 5",
        "Cinema|Cinema seats|Кресла кинотеатра|44 18 7d221f 26262a cf9f35|1 0 6 1 9 8 4>14,0,0*4;0 9 2 3 2 12 4>14,0,0*4;1 11 3 1 0 2 k>14,0,0*4;3 5 2 11 4 11 1>14,0,0*3;3 9 2 11 1 11 2>14,0,0*3;3 8 13 11 17 3 1>14,0,0*3;3 11 12 11 11 1 2>14,0,0*3;4 25 13 9 1 3 1>14,0,0*3;7 23 12 3 1 1 5>14,0,0*3;2 0 9 40 2 2 k;+20 10 6 6 6 6 r;+21 16 7 4 2 4 y;+29 11 3 2 4 2 h;+29 13 3 2 1 2 r",
        "School|School desk|Школьная парта|24 30 9a6a3f 35602f 8d9096|1 0 1 1 12 1 4m;1 0 12 1 12 1 4m;1 0 1 1 1 12 4m;2 11 2 20 1 1 4;0 13 0 24 1 14 1;1 10 1 22 3 12 3;1 10 13 22 3 1 0;2 11 2 20 1 11 0;0 14 0 24 1 2 2;5 0 18 1 8 1 4m;5 0 28 1 18 1 4m;5 0 18 1 1 10 4m;4 8 17 16 1 12 1;4 14 28 16 5 1 1;+3 14 5 6 1 5 h;+3 15 5 6 0 1 r;+12 14 6 5 2 4 b;+12 16 6 5 1 4 r;+20 14 3 1 1 5 y;+18 14 1 2 1 1 k;+-1 3 5 2 8 7 r",
        "Lounge|Steel and leather lounge|Кресло «Барселона»|24 24 26262a 484a50 c3c6ca|l2 0 20 2 12 2 5m;l2 0 3 2 22 21 5m;2 0 2 20 1 1 5;2 0 20 20 1 1 5;1 9 1 22 4 15 1;1 9 15 22 3 3 1;1 12 16 22 4 3 1;1 15 18 22 9 3 1;4 13 2 1 1 13 4>4,0,0*5;2 13 5 20 1 1 4>0,0,4*3;4 14 17 1 9 1 4>4,0,0*5;2 17 17 20 1 1 4>0,3,0*2",
        "Hammock|Hammock on a stand|Гамак на стойке|60 20 9a6a3f 2f8f8c e6d7b4|6 0 2 3 2 16 1m;6 0 9 48 2 2 1;l8 1 10 1 24 10 1m;l9 1 10 2 24 10 1m;2 22 10 4 1 1 5m;5 21 10 1 1 1 5m;5 20 7 4 1 6 4m;8 18 5 4 2 10 4m;12 15 4 4 3 12 4m;16 13 3 6 2 14 4m;22 11 3 16 2 14 4;22 12 3 4 1 14 5m;8 18 5 1 1 10 5m;28 13 3 4 0 14 5;13 16 3 3 1 1 5m;22 13 2 16 1 1 5k;+11 17 6 5 3 8 h;+26 13 8 7 1 5 r",
        "Chaise|Chaise longue|Кушетка|48 20 7a4b9a cf9f35 cf9f35|2 0 2 2 5 2 5q;1 5 1 46 3 18 3;1 8 1 46 4 18 1;2 12 2 44 1 16 2;z1 12 1 7 7 18 1;1 9 1 5 6 18 1;z1 13 0 5 5 1 5;8 12 16 30 9 3 1;8 20 16 14 3 3 1;22 19 16 8 3 3 1;38 12 16 5 5 3 1;1 7 0 46 1 1 5;11 15 15 1 1 1 5>5,0,0*6;13 18 15 1 1 1 5>5,0,0*3;+x7 13 3 5 5 12 4",
    };
    static readonly string[] ApplianceThings = {
        "FridgeRetro|Retro fridge|Ретро-холодильник|16 18 7fb2d0 f2efe8 c3c6ca|1 0 2 14 2 14 k;0 2 2 16 31 16 1;1 33 3 14 1 14 1;0 2 1 16 20 1 1;0 23 1 16 10 1 1;0 22 2 16 1 1 3;1 2 0 14 20 1 2;1 23 0 14 10 1 2;12 13 -1 1 7 1 5;12 24 -1 1 5 1 5;3 29 -1 4 1 1 5;+4 14 -1 3 4 1 h;+5 17 -2 1 1 1 r;+3 10 -1 2 2 1 y;+8 17 -1 2 2 1 r",
        "FridgeWide|Side-by-side fridge|Двухдверный холодильник|28 18 c3c6ca 484a50 8d9096|1 0 2 26 2 15 k;0 2 2 28 42 16 1;0 2 1 14 42 1 1;14 2 1 14 42 1 1;13 2 1 1 42 1 3m;11 12 0 1 20 1 5m;17 20 0 8 11 1 4;18 21 0 6 6 1 0;18 28 0 6 2 1 C;18 21 0 6 1 1 5;20 26 0 2 2 1 5;0 44 2 28 1 16 3;+4 24 0 3 4 1 h;+4 28 0 1 1 1 r;+7 20 0 2 2 1 y",
        "Cooker|Cooker|Плита с духовкой|16 17 f2efe8 26262a c3c6ca|1 0 2 14 1 14 k;0 1 1 16 14 16 1;0 15 0 16 1 17 5;2 3 0 12 7 1 4;3 4 -1 10 5 1 K;4 5 -2 8 3 1 o;2 11 -1 12 1 1 5;2 11 0 1 1 1 5>11,0,0*2;2 13 0 1 1 1 4>2,0,0*3;9 13 0 1 1 1 4>2,0,0*3;0 16 16 16 5 1 5;f2 16 3 5 1 5 4;f9 16 3 5 1 5 4;f2 16 9 5 1 5 4;f9 16 9 5 1 5 4;+i9 17 9 6 5 6 r;+i9 22 9 6 1 6 G;+11 23 11 2 1 2 k;+i2 17 3 6 2 6 K;+4 17 -2 1 1 5 k;+4 18 5 2 1 2 y",
        "Washer|Washing machine|Стиральная машина|16 17 f2efe8 484a50 7fb2d0|1 0 2 14 1 14 k;0 1 1 16 16 16 1;r2 3 0 11 11 1 g;z3 4 0 9 9 1 4;z4 5 -1 7 7 1 5;5 6 -1 3 2 1 h;8 8 -1 2 2 1 r;1 14 0 6 2 1 G;9 14 0 3 2 1 4;9 15 -1 2 1 1 e;13 14 0 2 2 1 4;13 15 -1 1 1 1 h;0 17 1 16 1 16 G;+2 18 5 4 5 3 b;+2 23 5 4 1 3 h;+9 18 4 6 2 7 h;+9 20 4 6 1 7 p",
        "Laundry|Washer and dryer tower|Стиральная и сушильная колонна|16 17 c3c6ca 484a50 7fb2d0|0 0 1 16 17 16 1;r2 2 0 11 11 1 S;z3 3 0 9 9 1 4;z4 4 -1 7 7 1 5;1 14 0 5 2 1 h;9 14 0 5 2 1 k;10 15 -1 3 1 1 e;0 17 1 16 1 16 3;0 18 1 16 17 16 1;r2 20 0 11 11 1 S;z3 21 0 9 9 1 k;5 23 -1 5 3 1 o;1 32 0 5 2 1 h;9 32 0 5 2 1 k;10 33 -1 3 1 1 r;+3 35 5 9 5 8 w;+4 38 6 7 3 6 h",
        "Vacuum|Vacuum cleaner|Пылесос|18 30 b5342e 26262a c3c6ca|z3 2 14 11 9 15 1;3 2 15 11 3 13 1;e2 0 20 2 8 8 4;e13 0 20 2 8 8 4;6 11 17 5 1 8 4;6 11 18 5 2 1 4;6 11 24 5 2 1 4;6 12 18 5 1 7 4;7 5 13 3 3 2 4;8 6 7 1 1 6 4;8 6 7 1 8 1 4;l8 14 7 8 20 4 4;l8 20 4 8 2 -3 5;l9 20 4 9 2 -3 5;3 0 -5 12 2 3 4;4 2 -4 10 0 2 5;3 1 -5 12 1 3 1",
        "Iron|Iron and ironing board|Утюг и гладильная доска|40 12 7fb2d0 c3c6ca b5342e|l6 0 1 30 14 1 4;l30 0 1 6 14 1 4;l6 0 10 30 14 10 4;l30 0 10 6 14 10 4;6 0 1 1 1 10 4;30 0 1 1 1 10 4;0 15 0 34 2 12 1;34 15 1 4 2 10 1;38 15 3 2 2 6 1;2 17 1 3 0 10 9>8,0,0*4;+3 17 3 9 1 6 K;+4 18 3 7 2 6 5;+12 17 4 2 1 4 K;+5 22 5 5 1 2 5;+5 20 5 1 2 2 5;+9 20 5 1 2 2 5;+16 17 0 12 1 12 h;+20 17 -1 4 0 1 h;+16 13 -1 12 5 1 h;+21 18 3 2 0 6 b",
        "SewingTable|Treadle sewing machine|Ножная швейная машинка|32 16 26262a cf9f35 9a6a3f|0 16 0 32 2 16 5;2 14 1 28 2 14 5;6 14 0 6 2 1 W;20 14 0 6 2 1 W;8 14 -1 2 1 1 4;22 14 -1 2 1 1 4;3 0 2 2 2 12 1m;4 2 3 1 12 1 1m;4 2 12 1 12 1 1m;l4 2 3 4 13 12 1m;l4 13 3 4 2 12 1m;4 6 8 24 1 1 1;8 2 3 16 1 9 1;9 2 5 14 1 1 0;9 2 8 14 1 1 0;e24 3 4 1 10 10 1;24 7 4 1 1 10 1;24 3 8 1 10 1 1;9 18 4 16 1 7 1;10 19 6 4 6 3 1;10 24 6 13 3 3 1;20 20 6 3 4 3 1;21 19 7 1 2 1 g;e9 21 4 1 7 7 4;12 25 5 7 1 1 4;+12 27 7 1 3 1 r;+15 19 4 8 1 6 e",
        "StandFan|Standing fan|Напольный вентилятор|16 16 f2efe8 7fb2d0 484a50|7 0 1 2 1 14 5;1 0 7 14 1 2 5;i5 1 5 6 1 6 1;7 2 7 2 16 2 5;5 16 5 6 5 6 1;4 13 5 1 1 1 k;r1 12 2 14 14 1 5;r4 15 2 8 8 1 5;1 18 2 14 1 1 5;8 12 2 1 14 1 5;4 21 3 4 3 1 4;9 20 3 3 4 1 4;8 14 3 4 3 1 4;4 14 3 3 4 1 4;7 18 1 2 2 5 1;r1 12 4 14 14 1 5",
        "AirCon|Air conditioner|Кондиционер|28 8 f2efe8 c3c6ca 5c9440|0 0 7 28 9 1 g;0 1 1 28 9 6 1;1 10 2 26 1 5 1;1 0 2 26 1 5 1;2 2 0 24 1 1 4;2 4 0 24 5 1 2;2 1 0 24 1 1 k;20 5 -1 3 2 1 k;20 6 -1 2 1 1 5;+3 -1 1 1 2 1 C>5,0,0*5;+4 -3 1 1 2 1 c>5,0,0*5",
        "Radio|Valve radio|Ламповый приёмник|18 10 7d3f2a e6d7b4 cf9f35|1 0 1 2 1 8 kq;0 1 1 18 10 9 1;1 11 1 16 1 9 1;3 12 1 12 1 9 1;8 3 0 9 7 1 4;8 3 -1 1 7 1 Y>2,0,0*5;1 8 0 6 2 1 h;3 8 -1 1 2 1 r;1 4 0 2 2 1 5;5 4 0 2 2 1 5;1 2 0 16 1 1 5;+3 13 3 12 1 5 h;+7 14 4 3 4 3 y;+l13 13 8 17 22 8 5",
        "Phone|Rotary telephone|Дисковый телефон|14 12 b5342e f2efe8 cf9f35|1 0 0 12 2 11 1;2 2 1 10 2 9 1;3 4 3 8 2 6 1;3 6 5 2 1 2 1m;0 7 4 14 1 4 3;0 5 4 3 3 4 3m;s4 2 0 6 5 4 1;!4 2 -1 1 0 .4444./4k44k4/445544/445544/4k44k4/.4444.;+0 0 8 2 1 1 k;+-1 0 6 1 1 3 k",
        "PC|Computer with a screen|Компьютер с монитором|34 16 26262a c3c6ca 2f62a8|13 0 7 8 1 6 4;16 1 9 2 5 2 4;7 5 7 20 13 2 1;8 6 6 18 11 1 5;!11 8 5 1 0 ...yy......./..yyyy....../...yy..eee../......eeeee./.eeeeeeeeeee/.eeeeeeeeeee;9 14 5 3 2 1 h;6 0 0 16 1 5 4;7 1 1 14 1 1 h>0,0,2*2;23 0 1 3 1 4 4;24 1 1 1 0 1 r;0 0 2 6 14 14 1;1 1 1 4 12 1 3;2 10 0 2 1 1 e;1 8 0 4 1 1 4;1 3 0 1 4 1 v>1.5,0,0*3;+29 0 3 3 4 3 h;+29 4 3 3 0 3 N;+28 1 4 1 2 1 h",
        "RetroPC|Old home computer|Старый компьютер|20 20 e6d7b4 26262a 5c9440|1 0 6 18 5 13 1;2 2 5 7 2 1 3;3 3 4 5 0 1 4;12 2 5 5 1 1 3>0,1,0*2;13 3 4 1 1 1 5;3 5 9 14 1 9 3;2 6 7 16 13 6 1;4 7 13 12 10 5 1;3 7 6 14 11 1 1;4 8 5 12 9 1 4;!5 9 4 1 0 .555555.../........../.55.5555../........../.5555...../........../.5.5......;15 7 5 1 1 1 r;1 0 0 18 1 4 1;2 1 0 16 1 1 9>0,0,2*2;4 1 3 11 1 0 h",
        "Printer|Printer|Принтер|18 16 f2efe8 484a50 2f62a8|0 0 3 18 7 12 1;1 7 4 16 2 10 1;2 9 12 14 5 1 4;3 9 11 12 6 1 h;2 3 2 14 2 1 4;3 3 -2 12 1 6 h;3 2 -1 12 1 5 3;3 4 -2 9 0 1 g;12 7 3 4 1 1 5;2 7 3 1 1 1 e;4 7 3 1 1 1 r;+4 4 -1 6 1 1 r;+4 4 1 8 1 1 b",
        "Copier|Office copier|Офисный копир|22 20 f2efe8 484a50 7fb2d0|1 0 2 20 1 17 k;0 1 1 22 14 19 1;1 2 0 20 3 1 3>0,4,0*3;8 3 -1 6 1 1 4>0,4,0*3;0 15 1 22 3 19 4;0 18 1 22 3 19 1;1 21 3 20 2 16 4;-1 18 -1 8 1 3 1;0 19 -1 6 0 2 5;12 16 0 8 1 1 h;22 16 5 5 1 10 1;22 17 6 5 1 8 h;+3 23 4 8 2 6 h;+12 23 5 6 1 8 b",
        "Camera|Old camera on a tripod|Старинный фотоаппарат|18 24 7d3f2a 26262a cf9f35|l3 0 2 8 18 10 w;l14 0 2 9 18 10 w;l8 0 21 8 18 12 w;l5 7 4 12 7 4 w;5 18 5 8 1 14 1;4 19 15 10 10 3 1;5 20 13 8 8 2 4;6 21 10 6 6 3 k;5 20 11 8 8 1 4;5 20 9 8 8 1 4;5 19 7 8 9 2 1;z7 22 4 4 4 3 5;z8 23 3 2 2 1 C;13 24 7 1 1 1 5;4 28 16 10 1 4 k;+3 18 18 12 12 1 k;+3 16 19 12 12 1 k;+13 18 8 1 2 1 r",
        "HiFi|Stereo system|Музыкальный центр|46 14 9a6a3f 26262a c3c6ca|0 0 1 11 26 12 1m;1 1 0 9 24 1 4m;r2 2 -1 7 7 1 5m;z3 3 -1 5 5 1 Km;r2 11 -1 7 7 1 5m;z3 12 -1 5 5 1 Km;4 21 -1 3 3 1 5m;14 0 1 18 2 12 1;14 2 2 18 4 11 4;15 3 1 9 2 1 C;27 3 1 3 2 1 5;14 7 2 18 4 11 5;14 6 2 18 1 10 1;15 8 1 1 2 1 k>2,0,0*5;27 8 1 3 2 1 k;14 11 2 18 2 11 1;13 13 1 20 2 13 1;i17 15 2 11 1 11 k;i21 16 6 3 1 3 r;29 15 11 2 2 2 5;l29 17 11 25 17 6 5",
        "BoomBox|Boom box|Магнитофон|22 7 484a50 c3c6ca b5342e|0 0 0 22 11 7 1;0 9 -1 22 1 1 4;r1 1 -1 7 7 1 4;z2 2 -1 5 5 1 k;4 4 -2 1 1 1 5;r14 1 -1 7 7 1 4;z15 2 -1 5 5 1 k;17 4 -2 1 1 1 5;9 2 -1 4 3 1 k;9 3 -2 4 1 1 h;9 6 -1 4 1 1 C;9 8 -1 1 1 1 5>2,0,0*2;5 11 1 1 1 1 5>2,0,0*6;0 11 3 1 3 1 4m;0 14 3 22 1 1 4;+l20 11 5 28 21 5 5",
        "Boiler|Water heater|Водонагреватель|14 12 f2efe8 2f62a8 b5342e|2 4 10 10 20 2 g;i1 3 0 12 22 11 1;d1 25 0 12 2 11 1;i2 1 1 10 2 9 3;5 8 -1 4 4 1 h;6 9 -2 2 1 1 r;5 14 -1 4 1 1 4;4 -4 4 1 5 1 4;9 -4 4 1 5 1 5;4 -4 4 1 1 6 4;9 -4 4 1 1 6 5",
        "Cooler|Water cooler|Кулер с водой|12 13 f2efe8 7fb2d0 b5342e|0 0 1 12 20 12 1;1 2 0 10 6 1 2;2 10 0 8 6 1 3;3 10 -1 6 1 1 g;3 13 -1 2 2 1 4;7 13 -1 2 2 1 5;1 17 0 10 2 1 G;i3 20 4 6 1 6 g;i1 21 2 10 12 10 4;f1 24 2 10 1 10 C;f1 28 2 10 1 10 C;i3 33 4 6 1 6 9;+3 11 -1 3 2 1 h;+12 3 3 2 9 3 h",
        "Generator|Petrol generator|Бензиновый генератор|24 16 b5342e 26262a c3c6ca|1 0 1 1 16 1 4q;1 0 1 1 1 14 4m;1 15 1 1 1 14 4m;1 15 1 22 1 1 4k;1 1 1 22 1 1 4k;4 0 3 3 2 10 k;17 0 3 3 2 10 k;3 2 3 8 8 10 5;4 3 2 1 6 1 K>2,0,0*3;11 2 3 10 7 10 K;12 3 2 8 5 1 4;13 4 1 2 2 1 h;17 4 1 2 2 1 h;15 6 1 1 1 1 r;3 10 3 18 5 10 1;i10 15 7 3 1 3 4;5 11 2 6 2 1 h;+21 3 6 2 3 3 g",
        "Mower|Lawn mower|Газонокосилка|18 34 5c9440 26262a c3c6ca|e0 0 1 2 6 6 4m;e0 0 13 2 7 7 4m;2 2 1 14 4 18 1;1 3 5 16 2 10 1;i5 6 5 8 4 8 4;i6 10 6 6 1 6 r;8 11 8 2 1 2 k;4 2 19 10 7 8 K;4 9 19 10 1 9 k;l3 5 18 3 22 32 5m;3 22 32 12 1 1 4;3 14 26 12 1 1 5;+2 0 -3 14 1 4 e;+4 1 -2 1 1 1 e>4,0,0*3",
        "Server|Server rack|Серверная стойка|18 20 26262a 484a50 7fb2d0|0 0 0 18 38 20 1;1 1 -1 16 36 1 k;2 2 -1 14 3 1 4>0,4,0*9;3 3 -2 1 1 1 e>0,4,0*9;5 3 -2 1 1 1 e>0,4,0*8;7 3 -2 1 1 1 y>0,8,0*4;10 3 -2 5 1 1 g>0,4,0*9;5 35 -2 1 1 1 r;3 19 -2 1 7 1 5;4 15 -2 1 8 1 y;15 7 -2 1 12 1 b",
        "Solar|Solar panel|Солнечная панель|34 20 24365f 7fb2d0 c3c6ca|3 0 15 2 16 2 5m;3 0 4 2 5 2 5m;l4 0 5 4 0 15 5m;s1 4 2 32 14 15 5;s1 5 1 32 14 15 1;l1 5 1 1 18 14 5>8,0,0*4;l32 5 1 32 18 14 5;1 5 1 32 1 1 5;1 9 4 32 1 1 5;1 13 9 32 1 1 5;1 18 14 32 1 2 5" };
    static readonly string[] HomeThings = {
        "Bed|Double bed|Двуспальная кровать|36 40 9a6a3f 7fb2d0 f2efe8|1 0 1 3 5 3 3q;0 3 0 36 5 40 1;0 8 0 36 2 2 1;0 0 37 36 22 3 1;2 11 36 15 8 1 3;19 11 36 15 8 1 3;1 7 2 34 5 35 5;1 9 2 34 4 23 4;0 5 4 1 6 21 4m;1 13 20 34 1 5 h;0 9 20 1 5 5 hm;4 12 28 12 4 7 5;20 12 28 12 4 7 5;5 16 29 10 1 5 h;21 16 29 10 1 5 h;+12 13 25 12 5 3 9;+3 13 6 30 1 6 8;+13 13 11 5 3 6 o;+14 16 9 4 3 3 o",
        "Bunk|Bunk bed|Двухъярусная кровать|20 40 9a6a3f 5c9440 b5342e|0 0 0 2 38 2 1q;0 4 2 2 3 36 1m;2 4 0 16 3 2 1k;0 22 2 2 3 36 1m;2 22 0 16 3 2 1k;0 28 2 1 2 36 1m;2 28 0 16 2 1 1k;2 33 38 16 2 1 1;0 32 2 1 1 26 1m;2 7 2 16 3 36 h;2 8 2 16 3 22 4;4 10 30 12 3 6 h;2 25 2 16 3 36 h;2 26 2 16 3 22 5;4 28 30 12 3 6 h;-2 0 8 1 32 1 1;-2 0 17 1 32 1 1;-2 5 9 1 1 8 1>0,6,0*5;-2 30 8 3 1 1 1;-2 30 17 3 1 1 1;+8 11 10 5 6 4 F;+8 17 10 1 1 1 F;+12 17 10 1 1 1 F;+4 0 -3 6 2 3 b",
        "Night|Bedside table with a lamp|Тумбочка с лампой|14 12 9a6a3f f2efe8 cf9f35|1 0 1 2 3 2 3q;0 3 0 14 11 12 1;1 9 -1 12 4 1 2;1 4 -1 12 4 1 2;6 11 -2 2 1 1 5;6 6 -2 2 1 1 5;0 14 -1 14 1 13 1;i5 15 4 5 1 5 5;7 16 6 1 5 1 5;n3 20 2 9 6 9 4;i4 19 3 7 1 7 z;+1 15 1 4 2 3 r;+1 17 1 4 1 3 b;+11 15 2 2 3 2 c",
        "Wardrobe|Wardrobe|Шкаф-купе|40 16 9a6a3f f2efe8 cf9f35|1 0 2 38 2 13 k;0 2 1 40 44 15 1;0 46 0 40 2 16 1;1 3 0 13 42 1 2;14 3 0 12 42 1 c;26 3 0 13 42 1 2;13 3 -0 1 42 1 5;26 3 0 1 42 1 5;11 20 -1 1 8 1 5;28 20 -1 1 8 1 5;17 34 0 5 6 1 h;+4 48 4 12 6 9 l;+20 48 5 9 4 8 h;+22 52 6 5 3 5 b",
        "Open|Open wardrobe|Открытый гардероб|36 16 f2efe8 9a6a3f 26262a|0 0 1 2 46 15 1m;17 0 1 2 46 15 1;0 0 1 36 2 15 1;0 44 1 36 2 15 1;0 0 15 36 46 1 3;2 12 2 15 1 13 1;2 23 2 15 1 13 1;2 34 2 15 1 13 1;19 38 8 15 1 1 5;19 12 2 15 1 13 1;+3 2 3 6 6 10 4;+10 2 3 6 7 10 4;+3 13 4 6 2 9 b;+3 15 4 6 2 9 t;+3 17 4 6 1 9 h;+10 13 4 6 3 9 r;+10 16 4 6 2 9 p;+3 24 4 6 3 9 h;+10 24 4 6 5 9 v;+4 35 4 11 6 9 l;+20 20 5 1 18 8 *>2,0,0*7;+20 2 4 4 3 7 k>5,0,0*3;+20 5 8 4 2 3 k>5,0,0*3",
        "Drawers|Chest of drawers|Комод|32 16 9a6a3f f2efe8 cf9f35|1 0 2 2 3 2 3q;0 3 1 32 21 15 1;0 24 0 32 1 16 1;1 4 0 30 6 1 2;1 11 0 30 6 1 2;1 18 0 14 5 1 2;17 18 0 14 5 1 2;7 7 -1 2 1 1 5;23 7 -1 2 1 1 5;7 14 -1 2 1 1 5;23 14 -1 2 1 1 5;7 20 -1 2 1 1 5;23 20 -1 2 1 1 5;+10 25 11 12 14 1 5;+11 26 10 10 12 1 C;+3 25 5 5 4 5 4;+4 29 6 1 5 1 e;+6 29 7 1 6 1 e;+5 34 6 3 2 3 p;+24 25 5 5 2 4 r;+25 27 6 3 1 2 y",
        "Bookcase|Bookcase|Книжный стеллаж|32 13 6a452b 9a6a3f cf9f35|0 0 1 2 48 12 1m;0 0 1 32 2 12 1;0 47 0 32 2 13 1;0 0 12 32 48 1 3;2 12 1 28 1 11 1>0,11,0*4;+3 2 3 2 9 8 *>2,0,0*9;+22 2 3 8 3 8 *>0,3,0*2;+3 13 3 2 8 8 *>2,0,0*6;+16 13 4 5 6 5 4;+18 19 6 1 3 1 e;+22 13 3 2 9 8 *>2,0,0*4;+3 24 3 8 3 8 *>0,3,0*2;+13 24 3 2 8 8 *>2,0,0*8;+3 35 3 2 9 8 *>2,0,0*8;+20 35 4 9 8 2 5;+21 36 3 7 6 1 C;+6 49 4 8 5 6 l;+20 49 4 4 3 4 h;+21 52 5 2 6 2 e",
        "Desk|Writing desk|Письменный стол|36 18 9a6a3f 26262a cf9f35|0 0 1 12 14 16 1;1 9 0 10 4 1 2;1 5 0 10 3 1 2;1 1 0 10 3 1 2;5 11 -1 2 1 1 5;5 6 -1 2 1 1 5;5 2 -1 2 1 1 5;33 0 1 2 14 2 1;33 0 15 2 14 2 1;12 5 15 21 9 1 3;0 14 0 36 2 18 1;12 12 1 21 2 1 2;+14 16 11 14 10 1 4;+15 17 10 12 8 1 C;+19 16 10 4 1 3 4;+14 16 5 11 1 3 h;+27 16 5 2 1 3 k;+2 16 10 5 1 5 4;+4 17 12 1 8 1 5;+l4 25 12 6 27 8 5;+5 25 6 4 2 4 4;+2 16 3 6 1 5 h;+30 16 11 4 5 4 r;+31 21 12 1 3 1 y;+33 21 13 1 2 1 b",
        "Sofa|Sofa|Диван|44 20 8d9096 e9c03f 6a452b|2 0 2 3 3 3 5q;1 3 1 42 6 18 3;0 5 0 5 9 20 1m;5 8 0 17 4 15 2;22 8 0 17 4 15 1;5 12 14 34 9 5 1;5 12 13 17 8 1 2;22 12 13 17 8 1 2;0 13 0 5 1 20 2m;+6 12 10 8 7 3 4;+30 12 10 8 7 3 9;+24 12 9 7 6 3 h;+0 14 6 6 1 7 r;+-1 7 6 1 7 7 r",
        "Corner|Corner sofa|Угловой диван|60 44 2f8f8c e9c03f 6a452b|2 0 2 3 3 3 5;15 0 2 3 3 3 5;55 0 26 3 3 3 5;2 0 38 3 3 3 5m;0 3 24 60 6 20 3;0 3 0 20 6 26 3;1 8 1 19 4 24 2;1 8 25 19 4 12 1;20 8 24 17 4 13 2;37 8 24 17 4 13 1;0 8 37 60 13 7 1;54 5 24 6 9 19 1;1 12 36 18 8 1 2;20 12 36 17 8 1 2;37 12 36 17 8 1 2;-2 5 20 3 13 24 1;+3 12 32 8 7 4 4;+44 12 32 8 7 4 9;+24 12 32 7 6 4 h;+4 12 6 12 1 14 h;+3 12 8 14 1 1 r;+3 12 16 14 1 1 r",
        "Coffee|Coffee table|Журнальный столик|32 18 9a6a3f f2efe8 26262a|2 0 2 2 8 2 5q;2 3 2 28 1 14 3;0 8 0 32 2 18 1;+4 10 4 9 1 6 r;+5 11 5 8 1 6 b;+16 10 6 4 3 4 h;+17 13 7 2 0 2 N;+24 10 7 5 4 5 4;+25 14 8 1 4 1 e;+27 14 9 1 5 1 e;+26 17 8 3 2 3 p;+6 4 5 12 2 8 *;+7 6 6 10 1 6 *",
        "Dining|Dining table laid for four|Обеденный стол на четверых|40 24 9a6a3f f2efe8 cf9f35|2 0 2 3 14 3 3q;4 11 4 32 3 16 3;0 14 0 40 2 24 1;13 16 0 14 0 24 4;13 11 -1 14 5 1 4k;i5 16 2 7 1 7 4;i28 16 2 7 1 7 4;i5 16 15 7 1 7 4;i28 16 15 7 1 7 4;+7 17 4 3 1 3 y;+30 17 4 3 1 3 r;+7 17 17 3 1 3 e;+30 17 17 3 1 3 y;+3 16 3 1 1 5 5;+26 16 3 1 1 5 5;+13 16 16 1 1 5 5;+36 16 16 1 1 5 5;+15 17 8 4 5 4 5;+16 22 9 2 3 2 h;+16 25 9 1 1 1 Z;+22 17 11 5 4 5 w;+22 20 11 5 2 5 e;+23 22 12 2 2 2 r;+2 16 9 2 4 2 c;+37 16 12 2 4 2 c",
        "Sideboard|Sideboard|Сервант|48 16 6a452b f2efe8 cf9f35|2 0 3 2 4 2 5q;0 4 1 48 14 15 1;0 18 0 48 1 16 1;1 5 0 15 12 1 2;17 5 0 14 5 1 3;17 11 0 14 6 1 3;32 5 0 15 12 1 2;14 10 -1 1 3 1 5;33 10 -1 1 3 1 5;22 7 -1 4 1 1 5;22 14 -1 4 1 1 5;+4 19 5 8 5 6 4;+6 24 7 4 1 3 5;+18 19 11 14 11 1 5;+19 20 10 12 9 1 C;+36 19 5 3 8 3 c;+35 26 4 5 4 5 r;+41 19 6 4 5 4 5;+42 24 7 2 2 2 5",
        "TvStand|Television on a stand|Телевизор на тумбе|56 14 9a6a3f 26262a c3c6ca|2 0 2 2 3 2 5q;0 3 0 56 7 14 1;1 4 -1 17 5 1 2;38 4 -1 17 5 1 2;19 4 -1 18 5 1 k;8 6 -2 3 1 1 5;45 6 -2 3 1 1 5;20 5 -2 9 2 1 K;22 10 5 12 1 6 4;26 11 7 4 2 2 4;6 13 6 44 27 2 4;7 14 5 42 25 1 b;!20 17 4 1 0 .......yy......./......yyyy....../.......yy......./................/....e......e..../...eee....eee.../..eeeeeeeeeeeee./.eeeeeeeeeeeeeee/eeeeeeeeeeeeeeee;28 13 5 1 1 1 r;+1 10 4 4 9 4 4;+52 10 4 3 4 3 h;+53 14 5 1 5 1 e;+31 10 3 5 1 2 k",
        "FloorLamp|Floor lamp|Торшер|16 16 cf9f35 f2efe8 26262a|i3 0 3 10 1 10 1;i5 1 5 6 1 6 1;7 2 7 2 28 2 1;n2 26 2 12 9 12 4;f2 26 2 12 1 12 5;i4 27 4 8 1 8 z;7 35 7 2 1 2 1;l8 25 4 8 21 4 5;8 20 4 1 1 1 1",
        "Coat|Coat stand|Вешалка для одежды|18 18 6a452b b5342e cf9f35|8 0 2 2 2 14 1;2 0 8 14 2 2 1;8 2 8 2 34 2 1;i7 35 7 4 1 4 5;o7 36 7 4 3 4 1;l9 32 8 3 35 8 1;l9 32 9 15 35 9 1;l8 32 9 8 35 3 1;l9 32 9 9 35 15 1;l9 26 8 5 28 8 1;l9 26 9 13 28 9 1;+2 14 6 6 20 5 4;+1 16 6 1 14 4 4;+4 13 5 1 20 1 5;+11 18 7 5 16 5 b;+12 19 6 1 14 1 h;+i4 35 1 9 1 8 k;+i6 36 3 5 3 5 k;+8 2 3 1 26 1 g;+8 28 3 1 1 3 g",
        "Umbrellas|Umbrella stand|Подставка для зонтов|12 12 cf9f35 2f62a8 b5342e|i1 0 1 10 1 10 1;i1 1 1 10 9 10 1;i2 1 2 8 10 8 0;f1 9 1 10 1 10 6;f1 4 1 10 1 10 6;+3 1 4 2 16 2 4;+3 17 4 1 4 1 w;+2 20 4 2 1 1 w;+6 1 3 2 18 2 5;+6 19 3 1 4 1 k;+6 22 3 3 1 1 k;+7 1 7 2 15 2 e;+8 16 7 1 4 1 y;+4 1 7 1 22 1 w;+3 22 7 3 1 1 w",
        "Mirror|Standing mirror|Напольное зеркало|18 14 cf9f35 6a452b 7fb2d0|1 0 2 2 2 11 4m;1 2 6 2 26 2 4m;1 28 6 2 1 2 1m;0 14 6 18 2 2 4;z2 5 5 14 36 2 1;z3 6 4 12 34 1 C;z3 6 7 12 34 1 4;11 28 3 3 5 1 c;8 32 3 3 4 1 c;6 40 5 6 3 2 1;8 42 5 2 2 2 r;+13 0 4 4 2 3 r",
        "Shoes|Hall bench|Банкетка в прихожей|34 14 9a6a3f 7a4b9a 26262a|0 0 1 2 11 12 1m;0 5 1 34 1 12 1;0 10 0 34 2 14 1;1 12 1 32 2 12 4;16 0 1 2 10 12 1;+3 0 3 2 2 6 k>3,0,0*2;+9 0 3 2 2 6 r>3,0,0*2;+20 0 3 2 2 6 h>3,0,0*2;+26 0 3 2 5 3 N>3,0,0*2;+26 0 2 2 2 6 N>3,0,0*2;+3 6 3 5 3 8 l;+10 6 3 5 2 7 b;+19 6 3 11 3 8 4;+4 14 4 9 5 4 y;+20 14 4 7 3 6 k;+26 14 5 1 1 4 r",
        "Vanity|Aquarium on a stand|Аквариум на тумбе|36 14 26262a 7fb2d0 c3c6ca|0 0 0 36 14 14 1;1 1 -1 16 12 1 2;19 1 -1 16 12 1 2;15 6 -2 1 3 1 5;20 6 -2 1 3 1 5;0 14 0 36 1 14 K;0 15 0 1 16 14 cm;0 15 0 36 16 1 c;0 15 13 36 16 1 4;1 15 1 34 14 12 C;0 31 0 36 2 14 1;2 15 0 32 2 1 H;4 17 0 1 7 1 e;6 17 0 1 5 1 E;8 17 0 1 8 1 e;28 17 0 1 9 1 E;30 17 0 1 6 1 e;11 21 0 4 2 1 o;10 22 0 1 1 1 h;15 22 0 1 2 1 o;21 25 0 3 2 1 y;24 25 0 1 1 1 y;18 19 0 3 1 1 r;16 17 0 5 2 1 g;24 18 0 1 1 1 h>0,3,0*4",
        "PetBed|Dog in its bed|Собака на лежанке|26 20 2f62a8 f2efe8 9a6a3f|i0 0 0 26 5 20 1;i2 2 2 22 4 16 0;i2 1 2 22 2 16 4;8 4 -1 10 1 4 9;o6 2 5 14 8 11 5;o3 3 2 8 7 7 5;4 4 1 4 3 2 h;5 6 0 2 1 1 k;4 7 2 1 1 1 k;8 7 2 1 1 1 k;2 5 4 1 4 3 N;10 6 3 1 3 3 N;l19 5 12 21 8 7 5;l19 6 12 21 9 7 5;+21 0 -2 6 2 2 h;+20 0 -3 2 4 1 h;+26 0 -3 2 4 1 h;+12 0 -4 4 4 4 r",
        "WineRack|Wine rack|Винный стеллаж|26 14 9a6a3f 6a452b 35602f|0 0 0 2 30 14 1m;0 0 0 26 2 14 1;0 28 0 26 2 14 1;0 0 13 26 30 1 3;2 7 1 22 1 12 4;2 13 1 22 1 12 4;2 19 1 22 1 12 4;2 25 1 22 1 12 4;z3 2 1 4 4 11 k;4 3 -1 2 2 2 r;z8 2 1 4 4 11 N;9 3 -1 2 2 2 5;z13 2 1 4 4 11 k;14 3 -1 2 2 2 y;z3 8 1 4 4 11 R;4 9 -1 2 2 2 5;z8 8 1 4 4 11 5;9 9 -1 2 2 2 y;z13 8 1 4 4 11 R;14 9 -1 2 2 2 G;z18 8 1 4 4 11 5;19 9 -1 2 2 2 r;z3 14 1 4 4 11 N;4 15 -1 2 2 2 y;z8 14 1 4 4 11 k;9 15 -1 2 2 2 G;z18 14 1 4 4 11 k;19 15 -1 2 2 2 5;z3 20 1 4 4 11 5;4 21 -1 2 2 2 G;z8 20 1 4 4 11 R;9 21 -1 2 2 2 r;z13 20 1 4 4 11 5;14 21 -1 2 2 2 5;z18 20 1 4 4 11 R;19 21 -1 2 2 2 y;z3 26 1 4 4 11 k;4 27 -1 2 2 2 r;z13 26 1 4 4 11 k;14 27 -1 2 2 2 y;z18 26 1 4 4 11 N;19 27 -1 2 2 2 G;+3 30 4 3 7 3 c;+8 30 5 3 7 3 c;+17 30 4 5 8 5 k;+18 38 5 3 3 3 y",
        "BarCart|Drinks trolley|Барная тележка|30 16 cf9f35 a9d3df b5342e|e1 0 1 1 4 4 km;e1 0 11 1 4 4 km;2 3 2 1 22 1 1q;2 7 2 26 1 12 1;3 8 3 24 0 10 4;2 19 2 26 1 12 1;3 19 3 24 1 10 4;2 23 2 1 1 12 1m;2 23 13 26 1 1 1;29 23 2 1 1 12 1;28 23 2 1 1 1 1;28 23 13 1 1 1 1;+5 20 4 3 8 3 E;+6 28 5 1 3 1 k;+10 20 5 4 6 4 5;+11 26 6 2 3 2 y;+16 20 4 3 4 3 c;+21 20 4 3 4 3 c;+17 20 9 5 5 4 G;+24 20 8 3 7 3 b;+25 27 9 1 2 1 h;+5 8 4 3 7 3 r;+9 8 4 3 7 3 k;+14 8 4 9 5 7 w;+15 10 3 1 2 1 0",
        "Kitchen|Kitchen units|Кухонный гарнитур|64 18 f2efe8 9a6a3f c3c6ca|0 0 3 64 2 14 k;0 2 2 64 12 16 1;0 14 0 64 2 18 4;1 3 1 14 10 1 2;16 3 1 14 10 1 2;31 3 1 16 10 1 k;32 4 0 14 5 1 o;48 3 1 15 3 1 2;48 7 1 15 3 1 2;48 11 1 15 2 1 2;13 7 0 1 4 1 5;17 7 0 1 4 1 5;32 12 0 14 1 1 5;54 4 0 4 1 1 5;54 8 0 4 1 1 5;54 11 0 4 1 1 5;31 16 3 16 0 13 k;f32 16 4 6 1 6 K>7,0,0*2;f32 16 10 6 1 6 K>7,0,0*2;6 15 4 16 1 10 G;7 14 5 14 2 8 S;13 16 15 2 7 1 5;13 22 11 2 1 5 5;13 20 11 2 2 1 5;0 16 17 64 14 1 h;0 16 16 64 1 1 g>0,4,0*3;0 30 6 30 16 12 1;1 31 5 14 14 1 2;16 31 5 14 14 1 2;14 32 4 1 3 1 5;17 32 4 1 3 1 5;48 30 6 16 16 12 1;49 31 5 14 14 1 2;50 32 4 1 3 1 5;30 28 6 18 2 12 5;n32 30 7 14 6 10 5;35 36 9 8 10 7 5;0 46 5 64 1 13 4;+i33 17 5 5 4 5 r;+i33 21 5 5 1 5 G;+50 16 6 6 2 8 w;+51 18 8 3 2 3 r;+57 16 11 4 6 4 h;+58 22 12 1 3 1 w;+2 16 10 3 6 3 e;+26 16 12 3 4 3 h;+27 20 13 1 3 1 e",
        "Pantry|Pantry shelf|Полка с припасами|34 13 9a6a3f f2efe8 cf9f35|0 0 1 2 44 12 1m;0 1 1 34 1 12 1>0,10,0*5;0 0 12 34 44 1 3;0 41 0 34 1 13 1;+3 2 3 8 7 8 l;+4 9 4 6 1 6 N;+13 2 3 8 8 8 w;+14 10 4 2 2 6 l>3,0,0*2;+23 2 3 8 6 8 H;+o24 7 4 6 3 6 z;+3 12 3 4 6 4 r>5,0,0*3;+3 18 3 4 1 4 5>5,0,0*3;+19 12 3 5 7 6 h;+20 14 2 3 3 1 b;+26 12 3 5 5 6 y;+3 22 3 3 7 3 E>4,0,0*3;+4 29 4 1 2 1 k>4,0,0*3;+16 22 3 6 5 7 o;+24 22 3 6 7 7 4;+25 24 2 4 3 1 r;+3 32 3 5 5 5 4>6,0,0*5;+3 35 3 5 1 5 b>6,0,0*5;+6 42 4 9 5 7 l;+19 42 4 7 6 7 G;+22 48 7 2 2 2 k",
        "Rug|Rug with a pattern|Ковёр с узором|48 32 b5342e e6d7b4 24365f|0 0 1 48 1 30 1;1 0 0 1 1 32 4>2,0,0*23;3 0 3 42 1 26 4;4 0 4 40 1 24 5;6 0 6 36 1 20 1;!12 0 7 1 1 ...........44.........../..........4444........../....5....444444....5..../...555..44455444..555.../..55555444555544455555../.5555544455115544455555./555554445511115544455555/555554445511115544455555/.5555544455115544455555./..55555444555544455555../...555..44455444..555.../....5....444444....5..../..........4444........../...........44...........;7 0 7 3 1 3 4q;8 0 8 1 1 1 5q" };
    static readonly string[] BoxThings = {
        "Gifts|Heap of gifts|Гора подарков|34 24 b5342e e9c03f 2f62a8|1 0 6 14 12 14 1;7 0 5 2 12 1 4;7 12 6 2 1 14 4;1 12 12 14 1 2 4;0 0 12 1 12 2 4;17 0 8 16 9 14 5;24 0 7 2 9 1 h;24 9 8 2 1 14 h;17 9 14 16 1 2 h;33 0 14 1 9 2 h;5 13 9 10 8 10 e;9 13 8 2 8 1 r;9 21 9 2 1 10 r;5 21 13 10 1 2 r;4 13 13 1 8 2 r;7 22 13 2 2 2 r;11 22 13 2 2 2 r;9 22 13 2 1 2 R;20 10 10 9 6 9 v;24 10 9 1 6 1 y;24 16 10 1 1 9 y;20 16 14 9 1 1 y;22 17 14 2 2 1 y;25 17 14 2 2 1 y;11 0 -1 8 5 6 h;14 0 -2 2 5 1 r;14 5 -1 2 1 6 r;11 5 1 8 1 2 r;+i24 0 1 6 5 6 o;+i24 5 1 6 1 6 y;+4 0 0 4 4 4 p;+5 4 1 2 1 2 h",
        "Crate|Wooden crate|Деревянный ящик|16 16 c99a62 9a6a3f 26262a|1 1 1 14 14 14 1;1 1 1 14 1 14 3>0,4,0*4;0 0 0 16 2 2 4k;0 14 0 16 2 2 4k;0 0 0 2 2 16 4m;0 14 0 2 2 16 4m;0 0 0 2 16 2 4q;l2 2 0 13 13 0 4;l2 3 0 12 13 0 4;l13 2 0 2 13 0 4;l0 2 2 0 13 13 4m;l0 3 2 0 13 12 4m;0 0 0 1 1 1 5q;0 15 0 1 1 1 5q",
        "Barrel|Barrel|Бочка|16 16 9a6a3f 6a452b 484a50|i1 0 1 14 16 14 1;i0 4 0 16 8 16 1;f1 2 1 14 1 14 5;f0 5 0 16 1 16 5;f0 10 0 16 1 16 5;f1 13 1 14 1 14 5;i2 15 2 12 1 12 0;i2 14 2 12 1 12 4;7 7 -1 2 2 1 3;+7 4 -2 2 2 3 5;+7 6 -2 2 1 1 5",
        "Chest|Wooden chest|Сундук|18 14 9a6a3f 6a452b cf9f35|0 0 0 18 9 14 1;0 9 0 18 1 14 5;x0 6 0 18 9 14 1;0 0 0 2 9 14 4m;0 10 1 2 3 12 4m;3 14 4 12 1 6 1;0 0 0 18 1 14 4;0 4 -0 18 1 14 3;7 8 -1 4 4 1 5;8 9 -2 2 1 1 k;1 2 -1 1 1 1 5m;1 7 -1 1 1 1 5m;-1 5 5 1 2 4 5m",
        "Treasure|Open treasure chest|Сундук с сокровищами|22 18 6a452b 9a6a3f cf9f35|0 0 2 22 9 14 1;1 1 3 20 8 12 0;1 1 3 20 5 12 5;0 0 2 2 9 14 5m;0 0 1 22 1 1 5;0 8 1 22 1 1 5;9 5 1 4 4 1 5;10 6 0 2 2 1 k;x0 9 13 22 12 6 1;x2 10 12 18 10 5 0;x0 9 13 2 12 6 5m;d2 5 3 18 7 11 5;d4 8 5 14 5 8 7;+6 11 6 2 2 2 r;+14 11 5 2 2 2 e;+10 13 8 2 2 2 b;+4 9 4 3 1 1 h>1.5,0,0*3;+i12 11 8 4 4 4 5;+f12 14 8 4 1 4 7;+3 9 8 1 5 1 5;+17 9 9 1 4 1 G;+-3 0 0 2 1 2 5;+-1 0 -2 2 1 2 5;+23 0 1 2 1 2 5;+19 0 -1 2 2 2 r;+8 0 -1 2 1 2 7",
        "Safe|Safe|Сейф|16 16 484a50 8d9096 cf9f35|1 0 1 3 1 3 kq;0 1 0 16 16 16 1;1 2 -1 13 14 1 2;2 3 -1 11 12 1 1;14 3 -1 1 3 1 5;14 12 -1 1 3 1 5;r8 7 -2 5 5 1 5;10 9 -2 1 1 1 5;4 8 -2 3 1 1 4;4 8 -3 1 1 1 4;5 11 -2 4 1 1 G;3 5 -2 8 1 1 3",
        "Cardboard|Cardboard box|Картонная коробка|16 14 c19a6b a87f50 d9bd8f|0 0 0 16 12 14 1;0 11 6 16 1 2 5;7 0 0 2 12 1 5;7 12 0 2 0 14 5;0 12 6 16 0 2 5;0 8 6 1 4 2 5m;1 2 0 4 4 1 h;2 3 -0 2 1 1 k;11 7 0 1 3 1 r;13 7 0 1 3 1 r;11 6 0 3 1 1 r",
        "OpenBox|Box with odds and ends|Коробка со скарбом|22 20 c19a6b a87f50 d9bd8f|2 0 3 18 11 14 1;3 1 4 16 11 12 0;3 1 4 16 6 12 2;l2 11 2 2 9 -1 1>1,0,0*18;l2 11 17 2 9 20 1>1,0,0*18;l1 11 3 -2 9 3 1>0,0,1*14;l20 11 3 23 9 3 1>0,0,1*14;6 2 2 4 3 1 h;12 6 2 1 3 1 r;14 6 2 1 3 1 r;+4 7 5 6 7 2 b;+4 7 8 6 8 2 r;+4 7 11 6 6 3 e;+o11 7 5 6 6 6 y;+12 7 12 1 14 1 g;+u10 21 10 5 4 5 h;+16 7 5 3 9 3 w;+16 16 5 3 2 3 E;+15 7 10 4 6 5 p",
        "Suitcase|Old suitcase|Старый чемодан|20 8 7a4a2a c99a62 cf9f35|0 0 0 20 14 8 1;0 0 3 20 14 2 3;0 0 0 2 2 8 4m;0 12 0 2 2 8 4m;4 0 -1 2 14 1 4m;4 14 0 2 1 8 4m;5 9 -2 1 2 1 5m;7 14 3 1 2 2 4m;7 16 3 6 1 2 4;8 4 -1 4 4 1 h;9 5 -1 2 2 1 b;1 6 -1 3 3 1 r;2 7 -1 1 1 1 y",
        "Wheeled|Wheeled suitcase|Чемодан на колёсах|14 9 2f8f8c c3c6ca 26262a|1 0 1 2 2 2 5q;0 2 0 14 20 9 1;1 3 -1 1 18 1 2>2,0,0*6;0 11 3 14 1 2 5;6 22 4 2 1 2 5;4 22 6 1 9 1 4m;4 30 6 6 2 1 5;4 7 -1 6 5 1 2;0 16 3 1 3 2 5;5 9 -2 4 2 1 h;+9 17 -2 3 3 1 y;+2 5 -2 3 2 1 r",
        "Trunks|Pile of luggage|Гора багажа|30 20 7a4a2a c99a62 cf9f35|0 0 2 30 12 17 1;0 0 2 2 12 17 4m;0 0 2 30 1 17 4;0 11 2 30 1 17 4;13 7 1 4 4 1 5;6 0 1 2 12 1 4m;3 12 4 22 8 14 E;3 12 4 2 8 14 w;23 12 4 2 8 14 w;13 17 3 3 2 1 5;7 20 6 15 6 11 r;7 20 10 15 6 2 R;13 26 9 4 2 1 k;13 27 9 4 1 4 k;+i19 26 8 7 5 7 h;+i19 28 8 7 1 7 b;+-1 0 0 3 8 2 b;+20 12 1 7 5 3 y;+22 17 2 3 1 1 y;+9 5 1 3 3 1 h;+19 3 1 3 3 1 b",
        "Fruit|Crate of apples|Ящик яблок|22 15 c99a62 b5342e 5c9440|0 0 0 22 1 15 3;0 1 0 22 3 1 1k;0 5 0 22 3 1 1k;0 1 0 1 3 15 1m;0 5 0 1 3 15 1m;1 1 1 1 7 1 3q;1 1 1 20 5 13 N;o1 4 1 5 5 5 4>5,0,0*4;o1 4 5 5 5 5 4>5,0,0*4;o1 4 9 5 5 5 4>5,0,0*4;o3 7 3 5 5 5 9>5,0,0*3;o3 7 7 5 5 5 9>5,0,0*3;5 12 5 1 1 1 N>5,0,0*3;5 12 9 1 1 1 N>5,0,0*3;+6 13 5 2 1 1 5;+16 13 9 2 1 1 5",
        "Toolbox|Toolbox|Ящик с инструментами|22 12 b5342e 484a50 c3c6ca|0 0 0 22 8 12 1;0 0 0 22 1 12 3;1 7 1 20 2 10 0;1 3 1 20 4 10 K;0 8 4 1 6 4 4m;x0 12 4 22 3 3 4;4 6 -1 2 2 1 5m;+3 7 2 1 8 1 5;+2 14 2 3 2 1 5;+6 7 2 1 7 1 w;+5 13 2 3 2 2 K;+9 7 2 2 6 1 y;+9 12 2 2 3 1 5;+13 7 2 6 4 1 5;+18 7 2 2 5 2 w;+l4 7 9 17 11 9 r",
        "Jerrycan|Jerrycans|Канистры|26 8 5c9440 b5342e 26262a|0 0 0 12 15 8 1;1 15 1 10 1 6 1;l1 2 -1 10 12 -1 2;l1 12 -1 10 2 -1 2;1 1 -1 10 1 1 2;1 13 -1 10 1 1 2;3 16 2 1 2 1 5;3 16 5 1 2 1 5;3 18 2 6 1 1 1;3 18 5 6 1 1 1;8 16 2 1 2 1 5;8 16 5 1 2 1 5;0 14 2 2 3 4 5;14 0 0 12 13 8 4;15 13 1 9 1 6 4;l15 2 -1 24 10 -1 9;l15 10 -1 24 2 -1 9;17 14 3 5 2 2 5;23 13 3 3 3 2 k;+25 15 3 1 1 2 y",
        "OilDrum|Oil drum|Железная бочка|16 16 2f62a8 e9c03f 26262a|i0 0 0 16 20 16 1;f0 6 0 16 1 16 2;f0 13 0 16 1 16 2;i1 19 1 14 1 14 3;f0 19 0 16 1 16 2;i3 19 9 3 1 3 5;i10 19 3 2 1 2 5;!5 7 -1 1 0 ..55../.5445./544445/544445/554455;+-2 0 -2 7 0 5 k;5 1 0 2 5 1 3",
        "PostBox|Red pillar box|Почтовая тумба|14 14 b5342e 26262a f2efe8|i1 0 1 12 3 12 4;i1 3 1 12 18 12 1;i0 21 0 14 2 14 1;d0 23 0 14 3 14 1;f1 20 1 12 1 12 3;3 17 0 8 2 1 1;4 18 -1 6 1 1 4;4 11 0 6 4 1 5;5 12 -1 4 1 1 4;5 14 -1 4 0 1 1;6 6 0 2 3 1 5;+5 0 -4 4 0 3 h",
        "Parcels|Stack of parcels|Стопка посылок|22 18 c19a6b a87f50 b5342e|0 0 1 22 10 16 1;9 0 0 2 10 1 3;9 10 1 2 1 16 3;0 5 0 22 1 1 h;0 10 8 22 1 1 h;1 2 0 5 3 1 h;17 6 0 3 3 1 5;3 11 3 16 8 12 2;10 11 2 2 8 1 5;10 19 3 2 1 12 5;3 19 8 16 1 2 5;8 20 8 2 2 2 5;12 20 8 2 2 2 5;5 13 2 3 3 1 h;+20 0 -5 6 5 5 h;+22 0 -6 1 5 1 b;+22 5 -5 1 1 5 b;+4 0 -4 8 2 4 9;+7 2 -4 1 1 4 r",
        "Jewels|Jewellery box|Шкатулка|16 12 7d3f2a 7d221f cf9f35|1 0 0 2 1 2 5q;0 1 0 16 7 12 1;1 2 1 14 7 10 0;1 2 1 14 5 10 4;0 7 0 16 1 1 5;0 1 0 1 7 1 5q;6 5 -1 4 3 1 5;7 6 -2 2 1 1 r;0 8 11 16 9 1 1;1 9 10 14 7 1 c;5 13 9 3 2 1 h;0 17 10 16 1 2 5;+3 7 3 2 1 1 h>2,0,1*4;+11 7 6 2 2 2 r;+4 7 7 3 1 3 5;+5 8 8 1 1 1 e;+13 6 0 1 1 1 h>0,-1,0*4;+8 7 8 2 3 1 5;+8 10 8 2 1 1 b",
        "Shopping|Shopping bags|Пакеты с покупками|26 12 e59aa8 26262a cf9f35|0 0 2 12 14 8 1;1 13 3 10 1 6 0;3 14 2 1 4 1 4;8 14 2 1 4 1 4;3 18 2 6 1 1 4;!3 4 1 1 0 .h..h./hhhhhh/hhhhhh/.hhhh./..hh..;+2 13 5 4 4 3 h;14 0 1 11 17 7 4;15 16 2 9 1 5 0;16 17 1 1 4 1 5;22 17 1 1 4 1 5;16 21 1 7 1 1 5;16 7 0 7 4 1 5;+16 16 3 3 4 3 r;+20 16 3 3 3 3 h",
        "Sacks|Sacks of grain|Мешки с зерном|28 18 d9bd8f a87f50 e9c03f|o0 -2 4 14 16 12 1;1 0 5 12 4 10 1;4 13 8 6 3 4 1;5 13 8 4 1 4 4;o14 -1 3 14 13 12 1;15 0 4 12 4 10 1;f16 10 4 10 3 10 2;i17 10 5 8 2 8 5;!4 4 3 1 0 .4..4./.4444./..44../.4444./.4..4.;+18 12 6 3 2 5 w;+18 13 9 1 5 1 w;+13 0 0 6 1 3 5;+16 1 0 2 1 2 5;1 -2 4 26 2 12 0",
        "BirdCage|Bird cage|Клетка с попугаем|14 14 cf9f35 e9c03f 5c9440|i0 0 0 14 2 14 1;1 2 6 1 13 2 1m;6 2 1 2 13 1 1k;3 2 2 1 14 1 1q;2 2 3 1 13 1 1q;f0 8 0 14 1 14 1;f0 14 0 14 1 14 1;f2 16 2 10 1 10 1;f4 17 4 6 1 6 1;6 18 6 2 1 2 1;r5 19 6 4 4 1 1;2 5 6 10 1 1 w;5 6 5 3 5 4 5;5 11 4 3 3 4 4;5 12 3 1 1 1 k;7 12 3 1 1 1 k;6 11 3 1 1 1 o;6 4 9 1 3 1 b;4 7 5 1 3 3 b;8 7 5 1 3 3 b",
        "Carrier|Cat carrier|Переноска с котом|14 18 7fb2d0 f2efe8 db7a2b|0 0 1 14 6 17 4;0 6 1 14 6 17 1;1 12 2 12 1 15 1;0 5 0 14 2 18 2;2 2 1 10 8 13 0;2 2 14 10 8 1 k;5 13 6 1 2 1 k;8 13 6 1 2 1 k;5 14 6 4 1 1 k;o3 2 3 8 7 9 5;3 8 4 2 2 1 5;9 8 4 2 2 1 5;4 6 3 1 1 1 e;9 6 3 1 1 1 e;6 5 2 2 1 1 p;2 2 0 1 8 1 G>3,0,0*4;2 6 0 10 1 1 G;0 8 5 1 2 1 k>0,0,3*4;13 8 5 1 2 1 k>0,0,3*4",
        "FirstAid|First-aid box|Аптечка|16 8 b5342e f2efe8 c3c6ca|0 0 0 16 11 8 4;0 0 3 16 11 1 1;6 2 -1 4 7 1 1;4 4 -1 8 3 1 1;6 11 3 1 1 2 1m;6 12 3 4 1 2 1;3 9 -1 1 1 1 5m;0 0 0 1 1 8 9q;+17 0 1 3 3 3 h;+18 3 2 1 1 1 r",
        "Gold|Pot of gold|Горшок с золотом|18 16 26262a cf9f35 e9c03f|3 0 3 3 3 3 1;12 0 3 3 3 3 1;7 0 11 4 3 3 1;o1 1 0 16 13 16 1;i3 12 2 12 2 12 1;f2 13 1 14 1 14 2;i4 12 3 10 2 10 0;d3 12 2 12 5 12 4;+6 16 5 2 1 2 5;+10 15 4 2 1 2 5;+8 16 8 2 1 2 9;+0 0 -2 2 1 2 5;+15 0 -1 2 1 2 4;+17 0 2 2 1 2 5;+7 0 -3 2 1 2 9;+3 0 -4 2 0 2 5" };
    static readonly string[] ToyThings = {
        "Teddy|Teddy bear|Плюшевый мишка|14 13 9a6a3f e6d7b4 b5342e|z0 0 0 5 5 6 1m;z1 1 -1 3 3 1 4m;o2 1 3 10 9 9 1;o4 2 2 6 6 3 4;o0 5 3 4 6 4 1m;o2 9 2 10 9 9 1;o5 10 0 4 4 4 4;6 12 -1 2 1 1 k;4 13 2 1 1 1 km;o1 15 5 4 4 3 1m;2 16 4 2 2 1 4m;4 8 1 2 2 2 5m;6 8 1 2 2 1 7",
        "Bunny|Plush bunny|Плюшевый заяц|10 12 c3c6ca f2efe8 e59aa8|0 0 0 4 3 6 1m;1 1 -1 2 1 1 5m;o0 0 1 10 9 9 1;o2 1 0 6 6 3 4;0 4 1 2 4 3 1m;o1 7 1 8 8 8 1;1 14 4 3 9 2 1m;2 15 3 1 7 1 5m;4 11 0 2 1 1 5;2 12 1 1 1 1 km;4 9 0 2 1 1 h;o3 2 9 4 4 3 4;+4 3 -1 2 5 2 o;+4 8 -1 2 1 2 e",
        "RockingHorse|Rocking horse|Лошадка-качалка|12 29 c99a62 b5342e 4a3020|1 1 5 2 1 19 4m;1 2 2 2 1 3 4m;1 2 24 2 1 3 4m;1 3 0 2 1 2 4m;1 3 27 2 1 2 4m;1 2 7 10 1 2 4;1 2 20 10 1 2 4;2 3 7 2 8 2 1m;2 3 20 2 8 2 1m;z2 9 6 8 8 17 1;2 16 11 8 1 7 4;1 11 12 1 6 4 4m;3 17 17 6 2 1 4;3 14 4 6 8 5 1;3 19 0 6 6 7 1;4 19 -2 4 4 2 1;3 25 5 1 2 1 1m;2 22 1 1 1 1 km;4 20 -3 1 1 1 km;5 15 9 2 11 2 5;5 25 2 2 1 6 5;5 11 23 2 5 2 5;5 6 24 2 6 2 5;0 20 6 12 1 1 4;2 21 -1 8 1 1 4",
        "Nutcracker|Nutcracker|Щелкунчик|10 8 b5342e 24365f cf9f35|0 0 0 10 1 8 w;2 5 2 2 4 3 hm;2 1 1 2 4 4 km;1 9 1 8 8 5 1;1 10 0 8 1 1 h;3 11 0 1 1 1 5m>0,2,0*3;0 16 1 2 1 5 5m;-1 10 2 2 6 3 1m;-1 8 2 2 2 3 fm;2 17 1 6 6 5 f;2 17 0 6 1 1 h;3 18 0 4 1 1 h;3 19 0 4 1 1 k;3 21 0 1 1 1 km;2 17 6 6 6 1 h;1 23 0 8 7 6 4;1 23 -1 8 1 1 5;4 26 -1 2 2 1 5;+4 30 2 2 2 2 r",
        "Robot|Tin robot|Жестяной робот|12 10 2f8f8c b5342e c3c6ca|1 0 0 4 2 8 4m;2 2 3 2 4 3 5m;1 6 1 10 9 7 1;3 8 0 6 5 1 5;4 11 -1 1 1 1 r;6 11 -1 1 1 1 y;7 11 -1 1 1 1 e;4 9 -1 4 1 1 k;-1 10 3 2 4 3 5m;-1 7 2 2 3 4 1m;-1 6 1 2 1 2 4m;4 15 3 4 1 3 5;2 16 1 8 6 7 1;3 18 0 2 2 1 ym;4 17 0 4 1 1 k;1 18 3 1 2 3 5m;5 22 4 2 2 1 5;5 24 3 2 2 2 r;+5 10 8 2 1 2 5;+3 9 10 6 3 1 5",
        "Train|Wooden train|Деревянный поезд|12 54 b5342e 2f62a8 e9c03f|2 2 2 8 2 18 k;x1 0 3 1 5 5 5m;x1 0 9 1 5 5 5m;x1 0 15 1 5 5 5m;z2 4 2 8 7 12 1;z3 5 1 6 5 1 5;i4 10 4 4 4 4 k;i3 14 3 6 1 6 5;d4 10 9 4 3 4 5;1 4 14 10 10 7 4;0 14 13 12 1 9 1;3 9 13 2 3 1 Cm;0 9 16 1 3 3 Cm;3 1 0 6 2 2 5;5 2 20 2 1 3 k;2 2 23 8 2 13 k;x1 0 24 1 5 5 5m;x1 0 30 1 5 5 5m;1 4 23 10 5 13 e;2 6 24 8 4 11 0;+3 6 25 4 4 4 r;+5 6 30 4 5 4 y;+3 10 26 3 3 3 b;5 2 36 2 1 3 k;2 2 39 8 2 14 k;x1 0 40 1 5 5 5m;x1 0 47 1 5 5 5m;1 4 39 10 2 14 o;z2 6 39 4 4 14 wm;z4 9 39 4 4 14 l;1 4 41 1 7 1 5m>0,0,9*2",
        "Blocks|Building block castle|Замок из кубиков|24 12 b5342e 2f62a8 e9c03f|0 0 2 6 8 6 1;18 0 2 6 8 6 4;6 0 3 4 8 4 5;14 0 3 4 8 4 e;6 8 3 12 3 4 w;8 11 3 8 5 4 o;j7 16 2 10 5 6 1;i1 8 3 4 6 4 5;i19 8 3 4 6 4 1;c0 14 2 6 6 6 4;c18 14 2 6 6 6 e;10 13 2 4 2 1 h;+2 0 -4 3 3 3 e;+13 0 -3 3 3 3 v;+8 0 -5 4 2 2 y",
        "Letters|Alphabet cubes|Кубики с буквами|18 11 f2efe8 9a6a3f b5342e|0 0 2 8 8 8 4;1 1 1 6 6 1 1;!2 2 0 1 0 bbb./b..b/bbb./b..b/bbb.;9 0 0 8 8 8 4;10 1 -1 6 6 1 1;!11 2 -2 1 0 .rr./r..r/rrrr/r..r/r..r;4 8 1 8 8 8 4;5 9 0 6 6 1 1;!6 10 -1 1 0 .eee/e.../e.../e.../.eee;0 1 3 1 6 6 y;16 1 1 1 6 6 o;5 15 2 6 1 6 p",
        "Abacus|Abacus|Счёты|26 8 9a6a3f b5342e c3c6ca|0 0 3 2 22 2 1m;0 20 3 26 2 2 2;0 1 3 26 2 2 2;1 0 0 3 1 8 3m;2 5 3 22 1 1 5>0,3,0*5;x3 4 2 1 3 3 r>2,0,0*7;x3 7 2 1 3 3 o>2,0,0*4;x20 7 2 1 3 3 o>2,0,0*2;x3 10 2 1 3 3 y>2,0,0*6;x3 13 2 1 3 3 e>2,0,0*3;x17 13 2 1 3 3 e>2,0,0*3;x3 16 2 1 3 3 b>2,0,0*5;x21 16 2 1 3 3 b",
        "Top|Humming top|Юла|14 14 b5342e e9c03f 2f62a8|6 0 6 2 2 2 5;u1 2 1 12 4 12 1;i0 6 0 14 3 14 4;f0 7 0 14 1 14 5;n1 9 1 12 4 12 1;i4 12 4 6 1 6 4;6 13 6 2 5 2 h;i4 18 4 6 2 6 5",
        "DollHouse|Dolls' house|Кукольный домик|32 15 f2efe8 e59aa8 b5342e|0 0 0 32 1 14 w;0 1 0 1 24 14 1m;0 1 13 32 24 1 1;1 12 1 30 1 12 w;15 1 2 1 23 11 4;1 24 1 30 1 12 w;j-2 25 -1 36 13 16 5;j1 25 -1 30 10 1 1;z14 28 -2 4 4 1 C;5 16 12 5 5 1 C;21 16 12 5 5 1 C;6 5 12 4 4 1 C;+3 1 6 7 3 6 h;+3 4 6 7 1 4 b;+3 1 11 7 6 1 w;+11 1 9 3 5 3 w;+12 6 10 1 3 1 y;+19 1 4 7 1 6 r;+21 5 5 5 1 4 w;+23 1 6 1 4 1 w;+18 1 9 2 6 2 l;+27 1 8 3 9 4 w;+3 13 7 9 3 5 t;+3 16 11 9 2 1 t;+12 13 10 2 7 2 e;+18 13 8 4 4 4 h;+18 17 10 4 6 1 C;+24 13 8 5 9 4 l;+25 14 7 1 1 1 y;+27 14 7 1 1 1 y;24 30 6 3 10 4 g;23 39 5 5 1 6 S",
        "Kite|Kite|Воздушный змей|16 8 b5342e 2f62a8 e9c03f|i4 0 0 8 1 8 w;7 1 3 2 6 2 w;!0 6 3 1 0 .......11......./......1144....../.....111444...../....11114444..../...1111144444.../..111111444444../.11111114444444./55555555eeeeeeee/.5555555eeeeeee./..555555eeeeee../...55555eeeee.../....5555eeee..../.....555eee...../......55ee....../.......5e.......;l3 1 2 6 6 2 h;+0 1 1 3 1 2 1;+4 2 1 2 1 2 4;+4 4 1 3 1 2 5",
        "ToyBox|Box of toys|Ящик с игрушками|28 16 9a6a3f 2f8f8c e9c03f|0 0 0 28 12 16 1;1 1 1 26 12 14 0;1 1 1 26 7 14 3;0 4 -1 28 1 1 2;0 8 -1 28 1 1 2;!11 3 -2 1 0 ..55../555555/.5555./.5..5./5....5;0 12 15 28 13 1 4;1 13 14 26 11 1 9;+o2 7 3 8 8 8 r;+2 11 3 8 1 8 h;+10 7 4 7 7 7 y;+11 8 3 5 5 1 b;+o18 8 3 7 7 7 w;+o18 13 6 3 3 2 w;+o23 13 6 3 3 2 w;+19 12 3 1 1 1 k;+22 12 3 1 1 1 k;+20 10 2 3 2 2 H;+13 8 11 2 12 2 l;+11 14 11 6 1 2 5;+i4 9 11 5 9 3 e",
        "Balloons|Bunch of balloons|Связка шаров|18 14 b5342e 2f62a8 e9c03f|5 0 4 6 5 5 1;5 0 6 6 5 1 h;7 0 4 2 5 5 h;l7 5 6 3 19 4 h;l8 5 6 8 24 7 h;l9 5 6 14 18 4 h;l8 5 6 5 14 10 h;l8 5 6 13 23 10 h;o0 19 1 7 8 7 1;o5 24 4 7 8 7 4;o11 18 1 7 8 7 5;o2 14 7 7 8 7 e;o11 23 7 7 8 7 o;1 24 1 1 1 1 h;12 23 1 1 1 1 h",
        "ToyCastle|Toy castle|Игрушечный замок|20 18 c3c6ca 2f62a8 b5342e|0 0 1 20 1 16 e;1 0 0 18 1 18 e;2 1 3 16 8 12 1;2 9 3 2 1 1 1>4,0,0*4;2 9 14 2 1 1 1>4,0,0*4;i0 1 1 5 11 5 2q;f0 11 1 5 1 5 3q;c0 12 1 5 6 5 4q;8 1 2 4 6 1 3;9 1 1 2 5 1 W;7 9 6 6 9 6 2;f6 17 5 8 1 8 3;c6 18 5 8 7 8 5;9 13 5 2 2 1 k;2 7 0 1 2 1 km;+9 24 8 1 4 1 w;+10 26 8 3 2 1 y;+9 1 -1 2 1 2 l",
        "Dino|Plush dinosaur|Плюшевый динозавр|12 31 5c9440 94b85a e9c03f|i1 0 9 4 5 4 1m;i1 0 17 4 5 4 1m;1 0 8 1 1 1 hm;3 0 8 1 1 1 hm;o1 3 8 10 10 14 1;o3 3 7 6 7 10 4;4 9 5 4 10 5 1;4 10 4 4 7 1 4;o2 17 -1 8 7 9 1;2 21 2 1 1 1 km;4 20 -2 1 1 1 km;3 18 -1 6 1 1 4;z4 6 20 4 4 5 1;5 5 24 2 3 4 1;5 6 28 2 2 2 1;5 12 12 2 3 1 5>0,0,3*3;5 9 22 2 2 1 5;5 23 3 2 2 1 5>0,0,3*2;5 17 9 2 2 1 5;+o2 9 11 2 2 2 4m",
        "Elephant|Elephant on wheels|Слоник на колёсиках|10 20 8d9096 b5342e e9c03f|1 3 5 8 1 13 w;x0 0 5 1 5 5 4m;x0 0 13 1 5 5 4m;2 4 6 2 4 3 1m;2 4 14 2 4 3 1m;o1 7 5 8 8 13 1;o1 9 0 8 8 7 1;0 10 3 1 6 4 2m;-1 11 4 1 4 3 em;4 6 -1 2 6 2 1;4 5 -3 2 2 3 1;3 9 -1 1 1 2 hm;2 13 1 1 1 1 km;1 14 9 8 1 6 4;0 10 10 1 4 4 4m;0 9 10 1 1 4 5m;2 15 10 6 2 4 5;3 17 11 4 1 2 4;4 8 18 1 3 1 1;+5 3 2 1 1 3 h;+5 2 -1 1 1 3 h;+4 2 -2 3 1 1 r",
        "Arcade|Arcade machine|Игровой автомат|14 18 2f62a8 e9c03f 26262a|1 0 2 12 10 16 5;0 0 1 1 13 17 1m;0 13 7 1 11 11 1m;0 24 3 1 5 15 1m;1 10 0 12 2 9 4;1 12 8 12 12 2 k;!2 13 7 1 0 ..e....e../...e..e.../..eeeeee../.ee.ee.ee./eeeeeeeeee/e.eeeeee.e/e.e....e.e/...ee.ee../........../r...h....y;1 24 4 12 5 14 1;1 24 3 12 5 1 8;2 25 2 10 3 1 h;!3 25 1 1 0 r.y.e.b./rry.eeb./r.y.e.bb;1 12 10 12 12 8 1;4 12 3 1 2 1 h;4 14 3 1 1 1 r;7 12 3 1 1 1 r;9 12 3 1 1 1 y;8 12 5 1 1 1 e;5 3 1 4 4 1 g;6 5 0 1 1 1 y;1 1 1 12 1 1 r",
        "Pinball|Pinball machine|Пинбол|14 30 b5342e 2f62a8 c3c6ca|1 0 2 2 9 2 5q;0 9 1 14 5 28 1;1 13 2 12 1 22 4;0 14 1 1 1 23 5m;0 14 1 14 1 1 5;+i3 14 13 3 2 3 r;+i8 14 15 3 2 3 y;+i5 14 19 3 2 3 e;4 14 5 2 1 1 rm;2 14 8 1 1 3 ym;+6 14 8 1 1 1 h;0 14 23 14 15 6 1;1 16 22 12 11 1 k;!1 17 21 1 0 ..y......y../.yyy.rr.yyy./..y.rrrr.y../....rhhr..../....rrrr..../..bb.rr.bb../.bbbb..bbbb./..bb....bb../h.h.h.h.h.h.;+2 11 -1 1 1 2 5;0 11 6 1 1 1 ym;4 10 0 6 3 1 5",
        "Crib|Baby cot|Детская кроватка|20 36 f2efe8 7fb2d0 e9c03f|0 0 0 2 20 2 1q;0 17 2 1 1 32 1m;0 6 2 1 1 32 1m;0 7 3 1 10 1 1m>0,0,3*11;2 6 0 16 15 1 1k;4 21 0 12 1 1 1k;!7 11 -1 1 0 .p..p./pppppp/pppppp/.pppp./..pp..;1 6 1 18 3 34 1;1 9 13 18 1 22 4;1 9 13 18 1 1 h;5 9 27 10 2 6 h;1 9 11 18 1 2 h;+o4 9 3 5 5 5 w;+4 13 4 1 2 1 w;+8 13 4 1 2 1 w;+9 20 34 1 18 1 5;+9 37 18 1 1 16 5;+9 32 18 1 5 1 h;+7 31 17 5 1 3 h;+7 28 17 1 3 1 h;+11 28 19 1 3 1 h;+o6 26 16 3 3 3 y;+o10 26 18 3 3 3 p",
        "Cradle|Cradle|Колыбель|18 26 9a6a3f f2efe8 e59aa8|!1 0 4 2 0 1..............1/11............11/.1111......1111./...1111111111...;!1 0 20 2 0 1..............1/11............11/.1111......1111./...1111111111...;2 4 2 14 9 22 1;3 6 3 12 8 20 0;2 10 1 14 1 1 3;3 5 3 12 3 20 h;3 8 3 12 1 13 4;3 9 14 12 1 1 5;5 8 17 8 2 5 h;z1 9 14 16 14 10 1;z3 9 13 12 12 9 0;3 5 14 12 5 9 h;5 9 17 8 2 5 h;+o7 9 16 4 4 4 f;+7 9 9 4 2 7 5;+!6 6 1 1 0 .5.5./55555/.555./..5..",
        "Pram|Baby carriage|Детская коляска|16 32 24365f f2efe8 c3c6ca|e0 0 3 1 7 7 5m;e0 0 18 1 9 9 5m;0 1 6 1 5 1 5m;0 3 4 1 1 5 5m;0 1 22 1 7 1 5m;0 4 19 1 1 7 5m;1 4 6 14 1 1 5;1 4 22 14 1 1 5;l2 4 6 2 9 13 5m;l2 4 22 2 9 13 5m;2 8 4 12 7 20 1;3 10 5 10 7 18 0;2 14 4 12 1 20 4;3 12 5 10 1 17 4;x2 12 14 12 12 13 1;x3 12 13 10 10 11 0;3 12 5 10 1 17 4;2 8 4 12 5 20 1;1 14 8 1 1 12 5m;3 13 5 10 2 9 9;+o6 13 15 4 4 4 f;l1 13 23 1 19 29 5m;1 19 29 14 1 1 k",
        "Teepee|Play tent|Вигвам|26 26 e6d7b4 b5342e 9a6a3f|n0 0 0 26 13 26 1;n5 13 5 16 9 16 1;c8 22 8 10 6 10 1;n2 0 2 22 12 22 0;i8 0 8 10 14 10 0;8 0 -1 10 12 8 0;9 12 1 8 2 6 0;10 14 2 6 2 5 0;f1 4 1 24 1 24 4;f2 7 2 22 1 22 5;7 0 -1 1 9 7 4m;8 9 1 1 4 4 4m;l10 24 10 17 33 17 5;l16 24 10 9 33 17 5;l10 24 16 17 33 9 5;l16 24 16 9 33 9 5;3 0 3 20 1 20 b;+4 1 9 7 3 5 y;+15 1 10 6 3 6 p",
    };
    static readonly string[] GymThings = {
        "Treadmill|Treadmill|Беговая дорожка|16 32 484a50 b5342e 8d9096|1 0 1 2 1 2 kq;0 1 0 16 3 32 1;0 4 0 2 1 28 3m;2 4 0 12 1 27 k;7 4 2 2 1 3 G>0,0,6*4;1 4 26 14 2 6 2;1 6 27 2 13 2 1m;1 18 24 14 4 4 1;1 22 25 14 1 3 2;2 19 23 12 2 1 k;3 20 22 4 1 1 r;9 20 22 2 1 1 e;12 19 22 1 1 1 y;1 15 17 2 2 10 5m;1 14 16 2 3 2 km;7 17 23 2 1 1 r",
        "Bike|Exercise bike|Велотренажёр|14 26 484a50 b5342e aab1b9|1 0 1 12 2 3 3;1 0 22 12 2 3 3;6 2 2 2 2 22 1;e6 3 14 2 11 11 5;x5 5 16 4 7 7 3;6 4 8 2 9 2 1;4 13 5 6 2 8 4;5 15 5 4 1 3 9;6 10 18 2 10 2 1;1 20 15 12 1 2 k;1 20 11 1 1 5 km;5 20 17 4 5 2 3;5 21 16 4 3 1 C;4 7 11 1 1 6 g;3 6 9 2 1 3 k;9 10 14 1 1 4 g;9 12 16 2 1 3 k",
        "Bench|Bench press|Жим лёжа|40 30 484a50 b5342e aab1b9|18 0 3 4 8 2 1;13 0 3 14 1 2 1;18 6 3 4 2 24 1;15 8 0 10 3 26 4;15 10 0 10 1 26 9;10 0 25 3 22 3 1m;9 0 18 5 2 12 1m;13 4 25 14 2 3 1;10 19 23 3 1 2 5m;0 20 22 40 1 1 5;x3 15 17 2 11 11 km;x1 16 18 2 9 9 4m;x5 18 20 1 5 5 5m",
        "Cage|Squat rack|Силовая рама|34 30 484a50 b5342e aab1b9|3 0 2 3 44 3 1q;3 41 2 28 3 3 1k;3 41 2 3 3 26 1m;3 0 2 3 2 26 1m;6 0 25 22 2 3 1;4 6 1 1 1 1 km>0,4,0*9;6 42 14 22 1 1 5;3 14 5 3 2 20 4m;3 26 0 3 2 2 4m;-5 28 0 44 1 1 5;x-3 21 -7 2 14 14 km;x-5 23 -5 2 10 10 4m;x-1 26 -2 1 5 5 5m;6 0 5 22 1 20 k",
        "Barbells|Barbell stand|Стойка со штангами|44 18 484a50 9a6a3f aab1b9|7 0 0 3 2 18 1m;7 2 8 3 22 3 1m;7 6 2 3 2 6 1m;7 13 4 3 2 4 1m;7 20 6 3 2 2 1m;10 2 8 24 2 2 1;0 8 2 44 1 1 5;x3 4 -2 3 9 9 km;0 15 4 44 1 1 5;x3 12 1 3 7 7 rm;0 22 6 44 1 1 5;x3 20 4 3 5 5 bm;6 8 2 1 1 1 5m",
        "Dumbbells|Dumbbell rack|Стойка с гантелями|44 16 484a50 b5342e aab1b9|0 0 0 2 2 16 1m;0 2 9 2 18 4 1m;0 8 2 44 1 9 1;0 16 7 44 1 7 1;0 0 10 44 2 2 1;+z3 9 2 4 4 2 k>5,0,0*8;+4 10 4 2 2 3 5>5,0,0*8;+z3 9 7 4 4 2 k>5,0,0*8;+z3 17 7 3 3 2 4>5,0,0*8;+4 18 9 1 1 3 5>5,0,0*8;+z3 17 12 3 3 2 4>5,0,0*8",
        "Plates|Plate tree|Стойка для блинов|16 16 9a6a3f 484a50 aab1b9|0 0 6 16 2 4 1;6 0 0 4 2 16 1;6 2 6 4 20 4 1;7 22 7 2 1 2 2;0 6 7 16 2 2 5;0 15 7 16 2 2 5;x2 1 2 3 12 12 4m;x1 4 5 1 6 6 3m;x3 12 4 2 8 8 rm;x2 14 6 1 4 4 hm",
        "Kettlebells|Kettlebells|Гири|30 9 26262a b5342e aab1b9|i0 0 2 5 1 5 1;o0 0 2 5 5 5 1;r1 4 4 3 3 1 5;1 2 1 3 1 1 h;o6 0 2 6 6 6 4;r7 5 4 4 3 1 5;8 2 1 2 2 1 h;o13 0 1 7 7 7 b;r14 6 4 5 4 1 5;15 3 0 3 1 1 h;o21 0 0 9 8 9 1;r23 7 4 5 4 2 5;24 3 -1 3 2 1 h",
        "HangBag|Punching bag on a frame|Груша на раме|20 26 484a50 b5342e aab1b9|0 0 0 3 2 26 1m;3 0 22 14 2 3 1;8 2 22 4 40 3 1;8 39 7 4 3 15 1;l9 28 22 9 38 13 1;9 34 8 2 5 2 5;6 33 9 8 1 1 5;6 32 9 1 1 2 5;13 32 9 1 1 2 5;i5 12 3 10 21 10 4;i5 30 3 10 2 10 3;i5 21 3 10 1 10 h;i6 11 4 8 1 8 3;+i1 2 21 5 2 5 k;+i14 2 21 5 2 5 k",
        "Dummy|Standing bag|Напольная груша|14 14 484a50 b5342e aab1b9|i0 0 0 14 4 14 1;i1 4 1 12 1 12 3;i5 5 5 4 3 4 5;i2 8 2 10 20 10 4;d2 28 2 10 3 10 4;i2 22 2 10 1 10 h;i2 12 2 10 1 10 h;i2 8 2 10 1 10 3;+o-3 0 -6 5 5 5 4;+-2 0 -2 3 4 2 h;+o4 0 -7 5 5 5 4;+5 0 -3 3 4 2 h",
        "Rower|Rowing machine|Гребной тренажёр|14 42 484a50 db7a2b aab1b9|2 0 2 10 1 2 k;6 1 2 2 5 2 1;6 6 2 2 2 28 5;3 8 9 8 2 7 4;4 7 11 6 1 3 3;1 0 28 12 2 2 3;5 2 28 4 5 12 1;x4 2 29 6 13 12 1;x3 5 32 8 7 6 3;1 5 25 5 6 1 km;2 6 24 3 1 1 4m;2 10 26 10 1 1 w;6 14 31 2 5 2 1;4 18 29 6 4 2 3;5 19 28 4 2 1 C",
        "Cables|Cable machine|Блочный тренажёр|52 16 484a50 b5342e aab1b9|0 0 0 9 2 16 1m;0 2 6 2 44 3 1m;7 2 6 2 44 3 1m;0 45 6 52 3 3 1;2 3 6 5 14 3 km;2 5 5 5 1 1 gm>0,2,0*6;4 17 7 1 27 1 5m;3 42 5 3 3 2 5m;l5 42 5 17 25 2 5m;16 23 1 4 2 1 4m;22 43 4 8 1 1 4;22 43 4 1 3 3 5;29 43 4 1 3 3 5;20 46 5 12 1 1 h",
        "Elliptical|Elliptical|Эллипс|16 34 484a50 b5342e aab1b9|2 0 1 12 2 3 3;2 0 30 12 2 3 3;7 2 2 2 2 28 1;x4 3 20 8 12 12 3;x5 6 23 6 6 6 5;7 13 24 2 16 2 1;1 6 7 4 1 9 k;11 10 9 4 1 9 k;l2 7 14 5 9 24 5;l13 11 14 10 9 24 5;l4 8 21 2 28 17 5;l11 11 21 13 28 19 5;1 26 16 2 4 2 4;13 26 18 2 4 2 4;5 27 23 6 5 2 3;6 28 22 4 3 1 C",
        "Tower|Pull-up tower|Турник с брусьями|26 26 484a50 b5342e aab1b9|3 0 0 3 2 26 1m;6 0 22 14 2 3 1;3 2 20 3 42 3 1m;6 18 20 14 2 3 1;l4 42 20 4 42 14 1m;2 43 13 22 1 1 5;0 42 13 3 2 2 km;3 22 5 3 2 15 1m;3 24 5 3 1 10 4m;3 25 5 1 4 1 km;11 19 20 4 8 1 1;9 21 18 8 14 2 4;10 22 17 6 12 1 9;4 2 0 18 2 2 1",
        "WallBars|Wall bars|Шведская стенка|22 6 c99a62 b5342e aab1b9|0 0 2 2 48 4 1m;10 0 3 2 48 3 1;x2 3 2 18 1 1 2>0,4,0*11;x2 46 0 18 1 1 2;0 45 0 2 2 2 1m;0 48 1 22 1 5 3;+7 27 1 8 1 1 4;+7 21 0 1 6 1 4;+14 21 0 1 6 1 4;+7 20 -1 8 1 3 4",
        "Beam|Balance beam|Бревно|56 14 c99a62 484a50 aab1b9|0 15 5 56 4 4 1;0 15 5 1 4 4 3m;5 0 0 3 2 14 4m;5 2 6 3 13 2 4m;l6 2 2 6 13 5 4m;l6 2 11 6 13 8 4m;+8 0 2 40 1 10 b",
        "Ring|Boxing ring|Боксёрский ринг|60 60 2f62a8 b5342e aab1b9|0 0 0 60 8 60 1;0 6 0 60 2 60 2;1 8 1 58 1 58 H;2 9 2 2 20 2 5q;2 12 2 3 14 3 4q;4 14 2 52 1 1 rk;4 14 2 1 1 56 rm;4 19 2 52 1 1 hk;4 19 2 1 1 56 hm;4 24 2 52 1 1 bk;4 24 2 1 1 56 bm;44 0 -4 10 5 4 g;44 0 -8 10 2 4 g;z24 1 -1 6 6 1 h;z25 2 -2 4 4 1 4;28 9 28 4 1 4 4;+i50 9 8 5 5 5 w;+4 9 50 3 4 3 h;+4 13 50 1 3 1 b",
        "PingPong|Table tennis|Настольный теннис|26 46 2f62a8 484a50 aab1b9|0 14 0 26 2 46 1;0 15 0 1 1 46 hm;0 15 0 26 1 1 hk;13 15 1 1 1 44 h;-1 16 22 28 3 1 h;-1 18 22 28 1 1 k;-1 14 22 1 5 1 5m;3 0 6 2 14 2 4q;3 0 6 20 1 2 4k;12 2 8 2 12 30 4;+z5 16 8 5 1 5 r;+i5 16 8 5 1 5 r;+7 16 5 1 1 3 w;+i16 16 34 5 1 5 k;+18 16 39 1 1 3 w;+20 16 12 1 1 1 h",
        "Billiards|Billiard table|Бильярд|30 50 7d3f2a 35602f cf9f35|2 0 2 5 11 5 1q;3 0 3 3 1 3 5q;0 10 0 30 5 50 1;1 9 1 28 1 48 3;2 14 2 26 1 46 4;0 15 0 3 1 50 2m;0 15 0 30 1 3 2k;3 15 3 24 1 1 8k;3 15 3 1 1 44 8m;1 15 1 3 1 3 kq;1 15 24 3 1 2 km;6 15 1 1 1 1 5>6,0,0*4;+14 15 34 1 1 1 y;+13 15 35 1 1 1 r;+15 15 35 1 1 1 b;+12 15 36 1 1 1 o;+14 15 36 1 1 1 k;+16 15 36 1 1 1 e;+11 15 37 1 1 1 v;+13 15 37 1 1 1 R;+15 15 37 1 1 1 y;+17 15 37 1 1 1 b;+16 15 14 1 1 1 h;+l9 16 -2 15 16 12 w;+20 15 20 1 1 1 r",
        "Kicker|Table football|Настольный футбол|26 40 6a452b 5c9440 aab1b9|1 0 1 3 9 3 1q;0 9 0 26 7 40 1;2 12 2 22 4 36 0;2 11 2 22 1 36 4;2 11 19 22 1 1 h;i9 11 16 8 1 8 h;i10 11 17 6 1 6 4;9 12 1 8 3 1 k;9 12 38 8 3 1 k;-3 14 5 32 1 1 5>0,0,4*8;-5 13 5 2 2 1 k>0,0,8*4;29 13 9 2 2 1 k>0,0,8*4;12 12 5 2 3 1 r;7 12 9 2 3 1 rm;5 12 17 2 3 1 r>5,0,0*4;5 12 13 2 3 1 b>7,0,0*3;5 12 21 2 3 1 b>5,0,0*4;5 12 25 2 3 1 r>7,0,0*3;7 12 29 2 3 1 bm;12 12 33 2 3 1 b;0 16 0 2 1 40 2m;0 16 0 26 1 2 2k;13 12 20 1 1 1 h",
        "Hoop|Basketball hoop|Баскетбольная стойка|28 26 484a50 b5342e aab1b9|4 0 12 20 4 14 1;5 4 13 18 1 12 3;12 4 18 4 40 4 1;12 42 10 4 3 10 1;0 38 8 28 18 2 h;0 38 7 28 1 1 4;0 55 7 28 1 1 4;0 38 7 1 18 1 4m;9 42 7 10 1 1 4;9 49 7 10 1 1 4;9 42 7 1 8 1 4m;f9 41 -2 10 1 10 o;10 36 -1 1 5 1 h>3,0,0*3;10 36 6 1 5 1 h>3,0,0*3;9 36 2 1 5 1 hm;11 35 0 6 1 6 h;12 35 1 4 1 4 0;+o4 5 14 6 6 6 o;+7 5 14 1 6 6 k",
        "Darts|Dart board|Дартс|22 5 6a452b 26262a cf9f35|0 0 3 22 24 2 1;1 1 2 20 22 1 3;z3 4 1 16 16 1 4;z5 6 0 12 12 1 H;10 6 0 2 12 1 k;5 11 0 12 2 1 k;7 8 0 1 1 1 rq;6 9 0 1 1 1 em;6 14 0 1 1 1 rm;8 7 0 1 1 1 em;8 16 0 1 1 1 em;7 15 0 1 1 1 rm;10 11 -1 2 2 1 r;f0 0 0 1 1 1 0;+13 13 -3 1 1 3 5;+13 13 -4 1 1 1 y;+9 8 -3 1 1 3 5;+9 8 -4 1 1 1 b;1 24 2 20 1 3 2",
        "Lockers|Changing room lockers|Шкафчики раздевалки|48 30 2f62a8 9a6a3f aab1b9|0 0 14 48 34 14 3;1 1 13 14 15 1 1>16,0,0*3;1 17 13 14 15 1 1>16,0,0*3;4 11 12 8 1 1 3>16,0,0*3;4 13 12 8 1 1 3>16,0,0*3;4 27 12 8 1 1 3>16,0,0*3;4 29 12 8 1 1 3>16,0,0*3;13 7 12 1 2 1 5>16,0,0*3;13 23 12 1 2 1 5>16,0,0*3;0 34 13 48 1 16 2;2 8 0 44 1 2 4;2 8 3 44 1 2 4;2 8 6 44 1 2 4;5 0 1 2 8 6 5m;+30 9 1 8 5 5 r;+33 14 3 2 1 1 k;+12 9 1 7 2 5 h;+40 0 2 3 2 5 h;+36 0 2 3 2 5 h;+4 35 18 9 4 6 o",
        "Podium|Winners' podium|Пьедестал почёта|48 16 f2efe8 2f62a8 cf9f35|16 0 0 16 16 16 1;32 0 0 16 11 16 1;0 0 0 16 7 16 1;16 15 -1 16 1 17 4;32 10 -1 16 1 17 4;0 6 -1 16 1 17 4;!22 4 -1 1 0 .55./555./.55./.55./.55./.55./5555;!37 2 -1 1 0 .55./5..5/..5./.5../5555;!5 1 -1 1 0 555./..5./.55./..5./555.;+22 16 6 4 1 4 k;+23 17 7 2 2 2 5;+u21 19 5 6 4 6 5;+20 20 7 1 2 2 5m",
        "Yoga|Yoga mat and ball|Коврик и мяч|34 32 7a4b9a 2f8f8c aab1b9|18 0 0 14 1 28 1;x18 0 28 14 4 4 1;x18 1 29 1 2 2 3;x31 1 29 1 2 2 3;o1 0 14 14 14 14 4;1 7 20 14 1 2 9;+3 0 2 9 5 5 p;+20 1 4 3 4 3 b;+20 5 4 3 1 3 h;+4 5 3 3 3 3 k;+6 0 8 5 1 5 h",
        "Skateboard|Skateboard|Скейтборд|8 26 c99a62 b5342e aab1b9|1 3 3 6 1 20 1;1 4 0 6 1 3 1;1 4 23 6 1 3 1;1 4 3 6 0 20 k;2 4 4 4 1 18 k;3 2 5 2 1 3 5;3 2 18 2 1 3 5;0 0 5 2 3 3 4m;0 0 18 2 3 3 4m",
        "Surfboards|Surfboards|Сёрфборды|34 10 e9c03f 2f8f8c f2efe8|0 0 3 34 2 6 w;2 2 7 30 1 1 W;!2 2 4 2 0 ....11..../...1111.../..111111../..114411../.11144111./.11144111./1111441111/1111441111/1144444411/1111441111/1111441111/1111441111/1111441111/1111441111/1111441111/1144444411/1111441111/1111441111/1111441111/.11144111./.11144111./.11144111./..114411../..114411../..111111../...1111...;!12 2 4 2 0 ....hh..../...hhhh.../..hhhhhh../..hh44hh../.hhh44hhh./.hhh44hhh./hhhh44hhhh/hhhh44hhhh/hhhh44hhhh/4444444444/4444444444/hhhh44hhhh/hhhh44hhhh/hhhh44hhhh/4444444444/hhhh44hhhh/.hhh44hhh./.hhh44hhh./..hh44hh../..hhhhhh../...hhhh...;!22 2 4 2 0 ....rr..../...rrrr.../..rrrrrr../..rryyrr../.rrryyrrr./.rrryyrrr./rrrryyrrrr/rrrryyrrrr/rryyyyyyrr/rryyyyyyrr/rrrryyrrrr/rrrryyrrrr/rrrryyrrrr/rrrryyrrrr/rrrryyrrrr/.rrryyrrr./.rrryyrrr./.rrryyrrr./..rryyrr../..rrrrrr../..rrrrrr../...rrrr...",
        "Skis|Skis on a rack|Лыжи на стойке|34 12 9a6a3f b5342e 26262a|0 0 0 2 2 12 1m;0 2 4 2 26 3 1m;2 24 4 30 2 2 1;2 5 4 30 2 2 1;4 1 2 2 38 1 4>6,0,0*2;4 39 1 2 2 1 4>6,0,0*2;4 18 1 2 4 1 k>6,0,0*2;18 1 2 2 38 1 b>6,0,0*2;18 39 1 2 2 1 b>6,0,0*2;18 18 1 2 4 1 k>6,0,0*2;7 2 2 1 30 1 g;7 30 1 1 4 2 k;13 2 2 1 30 1 g;13 30 1 1 4 2 k;f12 4 1 3 1 3 k;f6 4 1 3 1 3 k;28 2 2 1 30 1 g;28 30 1 1 4 2 k;f27 5 1 3 1 3 k",
        "Golf|Golf bag|Сумка для гольфа|16 12 7d3f2a e6d7b4 aab1b9|n3 0 2 9 26 8 1;i3 24 2 9 2 8 4;i3 2 2 9 1 8 4;4 8 0 6 9 2 2;5 14 -1 4 1 1 4;12 6 4 1 14 2 4;l12 0 9 9 16 6 5;5 26 4 1 8 1 5;4 34 3 3 2 1 5;8 26 3 1 9 1 5;7 35 2 3 2 1 5;9 26 6 1 7 1 5;9 33 5 3 2 2 w;5 26 7 1 6 1 5;4 32 6 3 3 3 r;+0 0 0 1 1 1 h;+1 0 3 1 1 1 h",
        "Balls|Ball basket|Корзина с мячами|20 16 484a50 db7a2b aab1b9|i1 0 1 2 2 2 kq;0 2 0 1 16 1 5q;0 2 0 20 1 16 1;0 17 0 20 1 1 5k;0 17 0 1 1 16 5m;0 9 0 20 1 1 5k;0 9 0 1 1 16 5m;4 2 0 1 15 1 5k>4,0,0*4;0 2 4 1 15 1 5m>0,0,4*3;o1 3 1 7 7 7 4;o8 3 2 6 6 6 h;o13 3 1 6 6 6 y;o2 3 8 6 6 6 b;o9 3 8 7 7 7 4;o3 9 3 7 7 7 h;5 11 2 3 3 1 k;o10 9 4 7 7 7 4;13 9 4 1 7 7 k;o6 13 7 6 6 6 e;o12 14 8 6 6 6 r;o1 10 9 6 6 6 4" };
    static readonly string[] BathThings = {
        "Clawfoot|Claw-foot tub|Ванна на львиных лапах|18 36 f2efe8 f2efe8 cf9f35|2 0 4 2 4 2 5q;1 0 3 2 2 2 5q;1 5 2 16 8 32 1;2 4 4 14 1 28 1;4 3 6 10 1 24 1;0 12 1 18 2 34 1;1 12 0 16 2 36 1;3 6 4 12 8 28 0;3 6 4 12 6 28 C;+4 11 5 10 2 12 h;+6 13 7 3 1 3 h;+9 13 11 2 1 2 c;+5 13 13 1 1 1 c;8 5 36 2 12 1 5;5 16 36 8 1 1 5;5 17 36 1 1 1 5m;8 17 34 2 1 3 5;8 15 33 2 2 1 5;+-2 12 14 22 1 5 w;+2 13 15 3 2 3 e;+13 13 15 4 1 3 r",
        "Jacuzzi|Round hot tub|Круглое джакузи|34 34 f2efe8 9a6a3f 7fb2d0|i0 0 0 34 13 34 4;f0 3 0 34 1 34 8;f0 9 0 34 1 34 8;i0 13 0 34 2 34 1;i3 5 3 28 10 28 0;i3 4 3 28 8 28 5;i4 12 4 7 1 7 h;i20 12 8 6 1 6 h;i10 12 20 8 1 8 h;i22 12 21 5 1 5 h;16 15 1 2 1 1 k;+10 0 -5 14 4 5 w;+10 4 -3 14 4 3 l;+o14 12 13 4 4 5 y;+o15 15 12 3 3 3 y;+16 16 11 1 1 1 o;+1 15 15 2 5 2 e;+1 20 15 1 3 1 e;+30 15 16 3 1 4 r",
        "WoodTub|Wooden soaking tub|Деревянная купель|28 28 9a6a3f c99a62 484a50|i2 0 2 24 16 24 1;f2 3 2 24 1 24 5;f2 12 2 24 1 24 5;i4 4 4 20 12 20 0;i4 2 4 20 12 20 C;4 0 2 1 16 1 3>3,0,0*7;f2 15 2 24 1 24 4;+8 0 -7 12 3 3 4;+8 3 -4 12 3 3 4;+8 6 -2 12 3 3 4;+20 16 12 6 1 3 4;+21 17 12 3 2 3 h;+7 14 9 3 1 3 h;+12 14 15 2 1 2 h;+9 14 6 1 5 1 0",
        "Shower|Shower cabin|Душевая кабина|20 20 f2efe8 7fb2d0 c3c6ca|0 0 0 20 3 20 1;1 3 18 18 34 1 4;18 3 1 1 34 17 4;1 6 17 17 1 1 9>0,4,0*8;17 6 1 1 1 17 9>0,4,0*8;0 3 0 1 34 1 5;0 3 19 20 34 1 1;19 3 0 1 34 20 1;0 36 0 20 2 20 1;1 3 0 18 33 1 c;0 3 1 1 33 17 c;9 3 -1 1 33 1 5;8 17 -1 1 5 1 5;10 17 -1 1 5 1 5;6 3 0 7 33 1 0;14 20 17 1 14 1 5;13 33 13 3 1 5 5;12 32 12 5 1 5 5;13 20 16 3 2 1 5;+14 13 16 4 1 2 5;+15 14 16 2 3 1 e;+9 3 9 2 0 2 5",
        "Vanity|Basin cabinet with a mirror|Тумба с раковиной и зеркалом|28 16 9a6a3f f2efe8 cf9f35|1 0 2 26 2 13 k;0 2 1 28 12 15 1;1 3 0 12 10 1 2;15 3 0 12 10 1 2;11 8 -1 1 3 1 5;16 8 -1 1 3 1 5;0 14 0 28 2 16 4;b7 16 3 14 4 10 4;b8 17 4 12 3 8 c;13 16 13 2 6 1 5;13 21 10 2 1 4 5;0 16 15 28 2 1 4;3 21 15 22 22 1 5;4 22 14 20 20 1 C;5 36 13 4 5 1 c;8 32 13 3 3 1 c;2 42 13 24 2 2 5;4 40 12 4 3 3 z>8,0,0*3;+1 16 3 3 4 3 h;+2 20 4 1 3 1 b;+2 20 5 0 2 0 r;+23 16 3 3 3 3 e;+24 19 4 1 2 1 h",
        "Stone|Stone bowl on a table|Каменная чаша на столе|30 16 6a452b 8d9096 26262a|1 0 1 3 13 3 1q;1 5 1 28 1 14 3;0 13 0 30 3 16 1;b9 16 2 12 6 12 4;i11 21 4 8 1 8 0;i11 20 4 8 1 8 C;14 16 14 2 10 1 5;14 25 9 2 1 5 5;+5 6 4 8 4 8 h;+5 7 3 8 1 1 C;+17 6 4 9 5 8 l;+17 7 3 9 1 1 w;+17 9 3 9 1 1 w;+3 16 6 3 1 4 h;+3 17 7 3 2 2 p;+24 16 4 3 1 3 n;+24 17 5 1 3 1 e;+26 17 4 1 4 1 e;+25 17 6 1 2 1 e",
        "Toilet|Toilet|Унитаз|12 22 f2efe8 f2efe8 c3c6ca|3 0 8 6 3 12 1;2 3 7 8 4 13 1;i1 7 2 10 3 14 1;i1 10 1 10 1 15 4;i3 9 4 6 2 9 0;i3 8 4 6 1 9 C;1 10 13 10 1 3 1;1 11 14 10 11 2 4;0 10 16 12 12 6 1;0 22 15 12 1 7 1;5 23 18 2 1 2 5;+1 23 17 3 3 3 h;+2 26 18 1 0 1 l;+9 23 17 2 4 2 e;+9 27 17 2 1 2 p",
        "Mirror|Mirror cabinet|Шкафчик с зеркалом|24 8 f2efe8 7fb2d0 cf9f35|0 0 2 24 24 6 1;1 1 1 11 22 1 c;12 1 1 11 22 1 c;0 0 1 24 1 1 1;0 23 1 24 1 1 1;0 0 1 1 24 1 1m;11 0 1 2 24 1 1;10 10 0 1 4 1 5;13 10 0 1 4 1 5;3 15 0 3 5 1 h;6 18 0 2 3 1 h;0 -3 1 24 1 7 1;+3 -2 2 2 4 2 e;+7 -2 2 2 3 2 p;+18 -2 2 3 3 3 h;+19 1 3 1 2 1 r;2 24 2 20 2 3 5;4 23 -1 3 3 2 z>6.5,0,0*3",
        "Towels|Shelf with towels|Этажерка с полотенцами|22 14 c99a62 7fb2d0 e59aa8|0 0 1 1 30 1 1q;0 1 1 22 1 12 1>0,9,0*4;0 0 1 1 30 1 1q;1 2 2 9 2 10 h;1 4 2 9 2 10 5;1 6 2 9 2 10 h;12 2 2 8 6 10 w;12 3 1 8 1 1 l;12 5 1 8 1 1 l;z1 11 2 5 5 10 4;z6 11 2 5 5 10 h;z11 11 2 5 5 10 4;z4 15 2 5 4 10 5;16 11 4 4 5 4 e;17 16 5 2 2 2 h;2 20 3 3 5 3 p;6 20 3 2 6 2 b;9 20 3 3 4 3 y;14 20 3 6 3 6 h;15 23 4 4 1 4 e;+3 29 3 4 2 5 n;+3 31 4 1 4 1 e;+5 31 5 1 6 1 e;+6 31 4 1 3 1 e",
        "Basket|Laundry basket|Корзина для белья|16 14 c99a62 7fb2d0 f2efe8|1 0 1 14 14 12 1;0 2 0 16 1 14 3;0 6 0 16 1 14 3;0 10 0 16 1 14 3;0 14 0 16 2 14 1;1 14 1 14 2 12 0;+2 14 2 7 4 6 4;+8 14 5 6 3 7 5;+6 15 1 5 3 5 r;+3 12 -1 4 4 1 5;+3 9 -1 3 4 1 4;+-3 0 -3 3 2 5 h;+-4 0 -2 5 1 3 4",
        "Washstand|Washstand with a jug|Умывальный столик с кувшином|22 14 6a452b f2efe8 cf9f35|1 0 1 2 15 2 1q;2 4 2 18 1 10 2;0 15 0 22 2 14 1;0 17 13 22 6 1 1;6 23 13 10 2 1 1;b4 17 1 12 5 11 4;i5 21 2 10 1 9 C;f4 21 1 12 1 11 b;o16 17 4 5 6 5 4;17 22 5 3 4 3 4;16 25 5 1 1 3 4;20 20 6 1 5 1 4;f16 19 4 5 1 5 b;+5 5 3 11 3 8 h;+5 6 2 11 1 1 b;0 10 1 1 1 12 5;+-1 5 3 1 6 7 h",
        "SaunaStove|Sauna stove and bench|Печь и полок в бане|40 26 c99a62 9a6a3f 26262a|0 0 25 40 38 1 4;0 1 24 40 1 1 8>0,4,0*9;0 0 0 40 1 26 4;0 1 5 26 8 1 1>0,0,12*1;1 1 6 2 8 18 4;23 1 6 2 8 18 4;0 9 5 26 2 9 1;0 9 7 26 2 1 0;0 9 11 26 2 1 0;1 1 14 2 18 10 4;23 1 14 2 18 10 4;0 19 14 26 2 11 1;0 19 17 26 2 1 0;0 19 21 26 2 1 0;28 1 10 11 13 12 5;30 3 9 7 6 1 6;31 4 8 5 4 1 o;28 14 10 11 2 12 K;o29 15 11 4 3 4 g;o33 15 12 4 3 4 S;o30 15 16 4 3 4 S;o34 15 17 4 3 4 g;32 16 19 3 22 3 5;27 1 9 1 20 1 4;27 1 21 1 20 1 4;27 12 9 1 1 12 4;27 20 9 1 1 12 4;+i14 11 7 6 5 6 4;+19 11 9 1 9 1 4;+4 21 16 8 1 6 h;+6 22 17 4 2 4 r;+o3 11 7 5 3 5 e;+5 12 5 1 1 3 w",
    };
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
    // ---- round and slanted shapes ----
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
    // ---- things built by hand, voxel by voxel ----
    /// <summary>
    /// A thing as a person builds it in life size: 16 voxels are a metre, a table is 16 high, the player 32. Draw() takes a list of parts "x y z w h d c" with ";"
    /// between them: the corner (low, front) and the size in voxels, then a letter of the colour (0 cuts out). Before x may stand the shape: o ball, d dome, b bowl,
    /// i upright bar, x and z bars lying along these axes, c cone, n and u bars that get narrow above or below, a and j gables with the ridge along x or z,
    /// s a slope that rises to the back, r, e and f rings seen from the front, the side and above, l a line to the point w h d,
    /// g paints every second of 12 gores (seen from above) of what is already there.
    /// After the colour: m the same on the other side, k the same at the back, q in all four corners, p only paints what is already there,
    /// and ">x,y,z*n": n times, each moved by x, y, z.
    /// "!x y z deep face rows" is a picture of letters, see Picture(). "{a~b~c}" takes one of them by the variant, the colour * is any bright one,
    /// a part that starts with + is left out when bare is set.
    /// </summary>
    sealed class Hand
    {
        public readonly Pen g; public readonly double u;
        readonly Dictionary<char, byte> ink;
        /// <summary>How much wider everything is drawn than it is written.</summary>
        public double wide = 1;
        /// <summary>What the variant picks, and whether the loose things (parts with +) are left out.</summary>
        public int seed = 1; public bool bare;
        // wood, stone, metal, cloth: the common colours; digits and other signs are given by the generator
        const string Letters = "wWlkKgGsShHrRoOyYeEtTbBcCvVpPfFnNaAzZ";
        static readonly int[] Rgb = { 0x9a6a3f, 0x5f3d26, 0xc99a62, 0x26262a, 0x484a50, 0x8d9096, 0xc3c6ca, 0xaab1b9, 0x6d747d, 0xf2efe8, 0xe6d7b4, 0xb5342e, 0x7d221f, 0xdb7a2b, 0xb06a43, 0xe9c03f, 0xcf9f35,
            0x5c9440, 0x35602f, 0x2f8f8c, 0x1e5a5c, 0x2f62a8, 0x24365f, 0xa9d3df, 0x6fa9c4, 0x7a4b9a, 0x4a2d63, 0xe59aa8, 0xc25576, 0xe7b994, 0xb98261, 0x7a5232, 0x4a3020, 0x94b85a, 0x6f8238, 0xffe9a0, 0xffb347 };
        public Hand(Pen g, double u = 1) { this.g = g; this.u = u; ink = new Dictionary<char, byte>(); }
        Hand(Hand h, Pen p) { g = p; u = h.u; wide = h.wide; ink = h.ink; seed = h.seed; bare = h.bare; }
        public Hand(Hand h, double u) { g = h.g; this.u = u; ink = h.ink; seed = h.seed; bare = h.bare; }
        /// <summary>The same hand at another place (in voxels of life size), turned like a pen.</summary>
        public Hand At(double x, double y, double z, int turn = 0, bool flip = false) => new Hand(this, g.At(I(x * u * wide), I(y * u), I(z * u), turn, flip));
        public Hand Set(char c, int rgb) { ink[c] = g.C(rgb); return this; }
        /// <summary>A colour with its light and dark shades: Set3('1', '2', '3', rgb).</summary>
        public Hand Set3(char c, char light, char dark, int rgb) => Set(c, rgb).Set(light, Tint(rgb, 1.17)).Set(dark, Tint(rgb, 0.76));
        public byte C(char c)
        {
            if (c == '0' || c == '.') return 0;
            if (!ink.TryGetValue(c, out byte b)) { int i = Letters.IndexOf(c); ink[c] = b = g.C(i < 0 ? 0xff00ff : Rgb[i]); }
            return b;
        }
        static int I(double v) => (int)Floor(v + 0.5);
        static double N(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        /// <summary>The thing is w wide and d deep; its middle stands at the zero of the pen (with corner: its corner does).</summary>
        public void Draw(double w, double d, string parts, bool corner = false)
        {
            double v = u * wide; int W = I(w * v), D = I(d * u), ox = corner ? 0 : -(W / 2), oz = corner ? 0 : -(D / 2), lot = 0;
            for (int e; (e = parts.IndexOf('}')) > 0;)
            {
                int b = parts.LastIndexOf('{', e); var some = parts.Substring(b + 1, e - b - 1).Split('~');
                parts = parts.Substring(0, b) + some[(int)(Dice(lot++, 11) * some.Length)] + parts.Substring(e + 1);
            }
            // a part that empties what is under the ground: nothing of this thing is drawn there (a floor under it stays whole)
            int least = g.Least[0]; foreach (string s in parts.Split(';')) { var q = s.Trim().Split(' '); if (q.Length == 7 && q[6][0] == '0' && s.Trim()[0] != '!' && N(q[1]) < 0 && N(q[1]) + N(q[4]) <= 0) g.Least[0] = Max(least, g.Level); }
            foreach (string s in parts.Split(';'))
            {
                string t = s.Trim(); lot++; if (t.Length == 0) continue;
                if (t[0] == '+') { if (bare) continue; t = t.Substring(1); }
                char shape = t[0] == '!' || char.IsLetter(t[0]) ? t[0] : ' '; if (shape != ' ') t = t.Substring(1);
                var q = t.Split(' '); double x = N(q[0]), y = N(q[1]), z = N(q[2]);
                if (shape == '!') { Picture(x, y, z, N(q[3]), q[5], (int)N(q[4]), ox, oz); continue; }
                double a = N(q[3]), b = N(q[4]), c = N(q[5]), dx = 0, dy = 0, dz = 0; int times = 1, more = q[6].IndexOf('>'); string mark = more < 0 ? q[6] : q[6].Substring(0, more);
                if (more > 0) { var r = q[6].Substring(more + 1).Split('*'); var p = r[0].Split(','); dx = N(p[0]); dy = N(p[1]); dz = N(p[2]); times = (int)N(r[1]); }
                bool m = mark.IndexOf('m', 1) > 0 || mark.IndexOf('q', 1) > 0, back = mark.IndexOf('k', 1) > 0 || mark.IndexOf('q', 1) > 0, paint = shape == 'g' || mark.IndexOf('p', 1) > 0;
                for (int n = 0; n < times; n++, x += dx, y += dy, z += dz)
                {
                    byte k = mark[0] == '*' ? C(Bright[(int)(Dice(lot * 31 + n, 7) * Bright.Length)]) : C(mark[0]);
                    for (int i = 0; i < (m ? 2 : 1); i++) for (int j = 0; j < (back ? 2 : 1); j++)
                        {
                            if (shape == 'l') { Bar(x, y, z, a + n * dx, b + n * dy, c + n * dz, k, i > 0, j > 0, W, D, ox, oz); continue; }
                            int x0 = I(x * v), y0 = I(y * u), z0 = I(z * u), x1 = Max(x0 + 1, I((x + a) * v)), y1 = Max(y0 + 1, I((y + b) * u)), z1 = Max(z0 + 1, I((z + c) * u));
                            if (i > 0) { int e = W - x1; x1 = W - x0; x0 = e; }
                            if (j > 0) { int e = D - z1; z1 = D - z0; z0 = e; }
                            Part(shape, x0 + ox, y0, z0 + oz, x1 + ox, y1, z1 + oz, k, paint);
                        }
                }
            }
            g.Least[0] = least;
        }
        const string Bright = "rRoOyYeEtTbBvVpPhH";
        double Dice(int i, int salt) { uint n = (uint)(i * 374761393 + seed * 668265263 + salt * 2147483629); n = (n ^ n >> 13) * 1274126177u; n ^= n >> 16; n *= 2246822519u; n ^= n >> 13; return (n & 0xffffff) / 16777216.0; }
        void Bar(double x, double y, double z, double a, double b, double c, byte k, bool m, bool back, int W, int D, int ox, int oz)
        {
            double X(double v) => (m ? W - (v + 0.5) * u * wide : (v + 0.5) * u * wide) + ox; double Z(double v) => (back ? D - (v + 0.5) * u : (v + 0.5) * u) + oz;
            Rod(g, X(x), (y + 0.5) * u, Z(z), X(a), (b + 0.5) * u, Z(c), 0.5 * u, 0.5 * u, k);
        }
        void Part(char shape, int x0, int y0, int z0, int x1, int y1, int z1, byte c, bool paint)
        {
            if (shape == ' ' && !paint) { g.Box(x0, y0, z0, x1, y1, z1, c); return; }
            double cx = (x0 + x1) / 2.0, cy = (y0 + y1) / 2.0, cz = (z0 + z1) / 2.0, rx = (x1 - x0) / 2.0, ry = (y1 - y0) / 2.0, rz = (z1 - z0) / 2.0, h = y1 - y0, wall = Max(1, u) + 0.01;
            int put = c == 0 ? -1 : c;
            bool Round2(double p, double q, double r, double s) => r > 0 && s > 0 && Sq(p / r) + Sq(q / s) <= 1;
            bool Ring(double p, double q, double r, double s) => Round2(p, q, r, s) && !Round2(p, q, r - wall, s - wall);
            g.Fill(x0, y0, z0, x1, y1, z1, (x, y, z) =>
            {
                double p = x - cx, q = y - cy, r = z - cz, t = (y - y0) / h; bool on;
                switch (shape)
                {
                    case 'o': on = Sq(p / rx) + Sq(q / ry) + Sq(r / rz) <= 1; break;
                    case 'd': on = Sq(p / rx) + Sq((y - y0) / h) + Sq(r / rz) <= 1; break;
                    case 'b': on = Sq(p / rx) + Sq((y1 - y) / h) + Sq(r / rz) <= 1; break;
                    case 'i': on = Round2(p, r, rx, rz); break;
                    case 'x': on = Round2(q, r, ry, rz); break;
                    case 'z': on = Round2(p, q, rx, ry); break;
                    case 'c': on = Round2(p, r, Max(0.75, rx * (1 - t)), Max(0.75, rz * (1 - t))); break;
                    case 'n': on = Round2(p, r, Max(0.75, rx * (1 - 0.4 * t)), Max(0.75, rz * (1 - 0.4 * t))); break;
                    case 'u': on = Round2(p, r, Max(0.75, rx * (0.6 + 0.4 * t)), Max(0.75, rz * (0.6 + 0.4 * t))); break;
                    case 'a': on = Abs(r) <= Max(0.5 + (z1 - z0 & 1) * 0.5, rz * (1 - t) + 0.25); break;
                    case 'j': on = Abs(p) <= Max(0.5 + (x1 - x0 & 1) * 0.5, rx * (1 - t) + 0.25); break;
                    case 's': on = (z - z0) / (z1 - z0) >= t - 0.5 / h; break;
                    case 'r': on = Ring(p, q, rx, ry); break;
                    case 'e': on = Ring(r, q, rz, ry); break;
                    case 'f': on = Ring(p, r, rx, rz); break;
                    case 'g': on = ((int)Floor(Atan2(p, -r) / PI * 6 + 12.5) & 1) == 0; break;
                    default: on = true; break;
                }
                return on && (!paint || g.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) != 0) ? put : 0;
            });
        }
        /// <summary>
        /// A picture of letters, rows from the top with "/" between them, "." is empty. face 0: seen from the front (the first letter is on the left of the
        /// viewer), 1: lying, the last row in front, 2: seen from the side, the first letter in front. x, y, z – its low corner, deep – how thick it is.
        /// Bigger sizes get smooth slants instead of big squares.
        /// </summary>
        public void Picture(double x, double y, double z, double deep, string rows, int face = 0, int dx = 0, int dz = 0)
        {
            var r = rows.Split('/'); int h = r.Length, w = 0; foreach (var s in r) w = Max(w, s.Length);
            var m = new char[w, h]; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) m[i, h - 1 - j] = i < r[j].Length ? r[j][i] : '.';
            int k = 1; if (u > 1.3) for (; k < 8 && k < u; k *= 2) m = Twice(m);
            int W = Max(1, I(w * u)), H = Max(1, I(h * u)), T = Max(1, I(deep * u)), ox = I(x * u) + dx, oy = I(y * u), oz = I(z * u) + dz;
            for (int i = 0; i < W; i++) for (int j = 0; j < H; j++)
                {
                    char ch = m[Min(w * k - 1, (int)((i + 0.5) * w * k / W)), Min(h * k - 1, (int)((j + 0.5) * h * k / H))]; if (ch == '.' || ch == ' ') continue; byte c = C(ch);
                    if (face == 0) g.Box(ox + W - 1 - i, oy + j, oz, ox + W - i, oy + j + 1, oz + T, c); else if (face == 1) g.Box(ox + W - 1 - i, oy, oz + j, ox + W - i, oy + T, oz + j + 1, c); else g.Box(ox, oy + j, oz + i, ox + T, oy + j + 1, oz + i + 1, c);
                }
        }
        /// <summary>A small clock face, n voxels wide, its low corner at x, y and its front at z, with a rim round it.</summary>
        public void Dial(double x, double y, double z, int n, char rim, char face, char hand, double hour = 10, double minute = 10)
        {
            int N = Max(3, I(n * u)), ox = I(x * u), oy = I(y * u), oz = I(z * u); double c = N / 2.0;
            for (int i = -1; i <= N; i++) for (int j = -1; j <= N; j++)
                {
                    double q = Sqrt(Sq(i + 0.5 - c) + Sq(j + 0.5 - c)); bool inside = i >= 0 && j >= 0 && i < N && j < N, corner = (i < 0 || i >= N) && (j < 0 || j >= N);
                    if (N > 4 ? q <= c + 0.05 : inside) g.Set(ox + i, oy + j, oz, C(face)); else if (N > 4 ? q <= c + 1.05 : !corner) g.Set(ox + i, oy + j, oz, C(rim));
                }
            void Pointer(double turn, double len) { if (N < 8) turn = Round(turn / PI * 4) * PI / 4; for (double t = 0.4; t < len; t += 0.4) g.Set(ox + (int)Floor(c - Sin(turn) * t), oy + (int)Floor(c + Cos(turn) * t), oz, C(hand)); }
            Pointer((hour % 12 + minute / 60) / 12 * 2 * PI, Max(1.2, c * 0.62)); Pointer(minute / 60 * 2 * PI, c * 0.95);
        }
        // twice as big, slants stay slants
        public static char[,] Twice(char[,] m)
        {
            int w = m.GetLength(0), h = m.GetLength(1); var o = new char[w * 2, h * 2]; char At(int i, int j) => i < 0 || j < 0 || i >= w || j >= h ? '.' : m[i, j];
            for (int i = 0; i < w; i++) for (int j = 0; j < h; j++)
                {
                    char p = m[i, j], a = At(i, j + 1), b = At(i + 1, j), c = At(i - 1, j), d = At(i, j - 1);
                    o[2 * i, 2 * j + 1] = c == a && c != d && a != b ? a : p; o[2 * i + 1, 2 * j + 1] = a == b && a != c && b != d ? b : p;
                    o[2 * i, 2 * j] = d == c && d != b && c != a ? c : p; o[2 * i + 1, 2 * j] = b == d && b != a && d != c ? d : p;
                }
            return o;
        }
    }
    // ---- a list of things to choose from ----
    // A thing is one line: "Id|English|Русский|width depth main second metal|parts", the colours are six hex digits. In the parts 1 2 3 stand for the main
    // colour with its light and dark shade, 4 9 8 for the second one, 5 7 6 for the metal; the rest is told at Hand.
    static readonly string[] Paints = { "Auto|As it is|Как есть", "White|White|Белый", "Cream|Cream|Кремовый", "Silver|Light grey|Светло-серый", "Grey|Grey|Серый", "Graphite|Graphite|Графит", "Black|Black|Чёрный", "Red|Red|Красный", "Wine|Wine red|Бордовый", "Orange|Orange|Оранжевый", "Clay|Terracotta|Терракота", "Yellow|Yellow|Жёлтый", "Gold|Gold|Золотой", "Lime|Lime|Салатовый", "Green|Green|Зелёный", "Forest|Dark green|Тёмно-зелёный", "Teal|Teal|Бирюзовый", "Sky|Sky blue|Голубой", "Blue|Blue|Синий", "Navy|Navy|Тёмно-синий", "Violet|Violet|Фиолетовый", "Pink|Pink|Розовый", "Beige|Beige|Бежевый", "Pine|Pine|Сосна", "Oak|Oak|Дуб", "Walnut|Walnut|Орех", "Mahogany|Mahogany|Красное дерево", "Ebony|Ebony|Чёрное дерево", "Steel|Steel|Сталь", "Copper|Copper|Медь" };
    static readonly int[] PaintRgb = { 0xf2efe8, 0xe6d7b4, 0xc3c6ca, 0x8d9096, 0x484a50, 0x26262a, 0xb5342e, 0x6e2530, 0xdb7a2b, 0xb0603f, 0xe9c03f, 0xcf9f35, 0x94b85a, 0x5c9440, 0x35602f, 0x2f8f8c, 0x7fb2d0, 0x2f62a8, 0x24365f, 0x7a4b9a, 0xe59aa8, 0xc9b18a, 0xc99a62, 0x9a6a3f, 0x6a452b, 0x7d3f2a, 0x3a2c28, 0xaab1b9, 0xb06a43 };
    static int Hex(string s) => int.Parse(s, System.Globalization.NumberStyles.HexNumber);
    static double Num(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
    static double WideOf(string line) => Num(line.Split('|')[3].Split(' ')[0]);
    static double DeepOf(string line) => Num(line.Split('|')[3].Split(' ')[1]);
    /// <summary>Puts one thing in the middle of the hand; a colour below zero leaves the thing its own.</summary>
    static void Lay(Hand h, string line, int main = -1, int second = -1, int metal = -1)
    {
        var f = line.Split('|'); var q = f[3].Split(' ');
        h.Set3('1', '2', '3', main < 0 ? Hex(q[2]) : main).Set3('4', '9', '8', second < 0 ? Hex(q[3]) : second).Set3('5', '7', '6', metal < 0 ? Hex(q[4]) : metal);
        h.Draw(Num(q[0]), Num(q[1]), f[4]);
    }
    static int PaintOf(Args a, string id) => a[id] == 0 ? -1 : PaintRgb[a[id] - 1];
    /// <summary>What stands under the things: w by d voxels, its top at the zero.</summary>
    static void Ground(Hand h, int kind, double w, double d)
    {
        string W = w.ToString(System.Globalization.CultureInfo.InvariantCulture), D = d.ToString(System.Globalization.CultureInfo.InvariantCulture); double m = Max(w, d);
        if (kind == 1) h.Draw(w, d, $"0 -2 0 {W} 2 {D} W;1 -1 1 {w - 2} 1 {d - 2} w");
        else if (kind == 2) h.Draw(m, m, $"i0 -2 0 {m} 1 {m} W;i1 -1 1 {m - 2} 1 {m - 2} w");
        else if (kind == 3) h.Draw(w, d, $"0 -8 0 {W} 1 {D} g;1 -7 1 {w - 2} 5 {d - 2} G;0 -2 0 {W} 1 {D} g;1 -1 1 {w - 2} 1 {d - 2} G");
        else if (kind == 4) h.Draw(w, d, $"0 -1 1 {W} 1 {d - 2} e;1 -1 0 {w - 2} 1 {D} e;1 -2 1 {w - 2} 1 {d - 2} n;+0 0 1 1 1 1 E;+{w - 2} 0 2 1 1 1 E;+1 0 {d - 2} 1 2 1 E;+{w - 3} 0 {d - 2} 1 1 1 y");
        else if (kind == 5) h.Draw(w + 2, d, $"1 -1 0 {W} 1 {D} r;2 -1 1 {w - 2} 1 {d - 2} H;3 -1 2 {w - 4} 1 {d - 4} b;0 -1 0 1 1 1 Hm>0,0,2*{(int)(d / 2 + 0.5)}");
        else if (kind == 6) { var s = new System.Text.StringBuilder(); for (int i = 0; i * 4 < w; i++) for (int j = 0; j * 4 < d; j++) s.Append($"{i * 4} -1 {j * 4} {Min(4, w - i * 4)} 1 {Min(4, d - j * 4)} {((i + j) % 2 == 0 ? 'h' : 'g')};"); h.Draw(w, d, s.ToString()); }
    }
    // ---- nothing hangs in the air by a hair ----
    /// <summary>Pieces which touch nothing (not even by an edge) and do not stand on the ground are drawn on down to the ground or up to their neighbour when it is at most far voxels away; what is further away hangs there on purpose, only crumbs of no more voxels than that are taken away.</summary>
    static void Join(GeneratedShape s, int far, int crumbs = 0)
    {
        int[] dx = { 1, -1, 0, 0, 0, 0 }, dy = { 0, 0, 1, -1, 0, 0 }, dz = { 0, 0, 0, 0, 1, -1 };
        for (int pass = 0; pass < 3; pass++)
        {
            int x0 = int.MaxValue, y0 = x0, z0 = x0, x1 = int.MinValue, y1 = x1, z1 = x1; long n = 0; s.Visit((x, y, z, c) => { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; if (z < z0) z0 = z; if (z > z1) z1 = z; n++; });
            if (n < 2 || n > 4000000) return; x0--; y0--; z0--; long W = x1 - x0 + 2, H = y1 - y0 + 2, D = z1 - z0 + 2; if (W * H * D > 50000000) return; int w = (int)W, wh = (int)(W * H);
            // the pieces, touching by an edge or a corner is enough
            var id = new ushort[W * H * D]; s.Visit((x, y, z, c) => id[x - x0 + (y - y0) * w + (z - z0) * wh] = ushort.MaxValue); var near = new List<int>(); for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) for (int c = -1; c <= 1; c++) if (a != 0 || b != 0 || c != 0) near.Add(a + b * w + c * wh);
            var all = new int[n]; int m = 0; var from = new List<int> { 0 }; var low = new List<int> { 0 }; var step = near.ToArray(); for (int i = 0; i < id.Length; i++) { if (id[i] != ushort.MaxValue) continue; if (from.Count > 60000) return; ushort k = (ushort)from.Count; int st = m, lo = int.MaxValue; id[i] = k; all[m++] = i; for (int j = st; j < m; j++) { int q = all[j]; lo = Min(lo, q / w % (int)H); foreach (int t in step) if (id[q + t] == ushort.MaxValue) { id[q + t] = k; all[m++] = q + t; } } from.Add(st); low.Add(lo + y0); }
            if (from.Count <= 2) return; int ground = y0 + 1 < -3 ? y0 + 1 : Max(y0 + 1, 0); bool changed = false; from.Add(m);
            for (int k = 1; k < from.Count - 1; k++)
            {
                if (low[k] <= ground) continue; int best = far + 1; int X(int q) => q % w; int Y(int q) => q / w % (int)H; int Z(int q) => q / wh; ushort At(int x, int y, int z) => x < 0 || y < 0 || z < 0 || x >= w || y >= H || z >= D ? (ushort)0 : id[x + y * w + z * wh];
                // a hair above the ground: down
                int drop = low[k] - ground; if (drop <= Min(far, 2)) { for (int j = from[k]; j < from[k + 1]; j++) if (Y(all[j]) + y0 == low[k]) for (int t = 1; t <= drop; t++) s.Set(X(all[j]) + x0, low[k] - t, Z(all[j]) + z0, s.Get(X(all[j]) + x0, low[k], Z(all[j]) + z0)); changed = true; continue; }
                // straight on, wherever the neighbour is nearest
                for (int go = 0; go < 2; go++) { for (int j = from[k]; j < from[k + 1]; j++) { int q = all[j], x = X(q), y = Y(q), z = Z(q); for (int d = 0; d < 6; d++) for (int r = 1; r <= best + go; r++) { ushort o = At(x + dx[d] * r, y + dy[d] * r, z + dz[d] * r); if (o == 0) continue; if (o != k && r > 1) { if (go == 0) best = r - 1; else if (r - 1 == best) { byte c = s.Get(x + x0, y + y0, z + z0); for (int t = 1; t < r; t++) s.Set(x + dx[d] * t + x0, y + dy[d] * t + y0, z + dz[d] * t + z0, c); changed = true; } } break; } } if (best > far) break; }
                if (best <= far) continue;
                // or aslant from the nearest place
                int R = far + 1; if ((long)(from[k + 1] - from[k]) * (2 * R + 1) * (2 * R + 1) * (2 * R + 1) > 40000000) continue; int bd = R + 1, bq = 0, ba = 0, bb = 0, bc = 0; for (int j = from[k]; j < from[k + 1]; j++) { int q = all[j], x = X(q), y = Y(q), z = Z(q); for (int a = -R; a <= R; a++) for (int b = -R; b <= R; b++) for (int c = -R; c <= R; c++) { int e = Max(Abs(a), Max(Abs(b), Abs(c))); if (e >= bd) continue; ushort o = At(x + a, y + b, z + c); if (o != 0 && o != k) { bd = e; bq = q; ba = a; bb = b; bc = c; } } }
                if (bd <= R) { byte c = s.Get(X(bq) + x0, Y(bq) + y0, Z(bq) + z0); for (int t = 1; t < bd; t++) s.Set(X(bq) + x0 + (int)Round(ba * t / (double)bd), Y(bq) + y0 + (int)Round(bb * t / (double)bd), Z(bq) + z0 + (int)Round(bc * t / (double)bd), c); changed = true; }
                else if (from[k + 1] - from[k] <= crumbs) for (int j = from[k]; j < from[k + 1]; j++) s.Set(X(all[j]) + x0, Y(all[j]) + y0, Z(all[j]) + z0, 0);
            }
            if (!changed) return;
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
    // ---- the paint ----
    sealed class Canvas
    {
        public readonly int W, H; readonly int[,] px; readonly byte[,] up; readonly int seed, b; uint dice; int w, h; // w and h are counted in strokes
        public Canvas(int W, int H, int brush, int seed) { seed &= 0x7fffffff; this.W = W; this.H = H; b = Max(1, Min(brush, Min(W, H) / 8)); this.seed = seed; dice = (uint)(seed * 48271 + 11); w = Max(1, (W + b - 1) / b); h = Max(1, (H + b - 1) / b); px = new int[w, h]; up = new byte[w, h]; }
        public int this[int x, int y] => px[Clamp(x / b, 0, w - 1), Clamp(y / b, 0, h - 1)];
        public int Up(int x, int y) => up[Clamp(x / b, 0, w - 1), Clamp(y / b, 0, h - 1)];
        double Next() { dice = dice * 1103515245 + 12345; return ((dice >> 8) & 0xffff) / 65536.0; }
        double Next(double a, double c) => a + (c - a) * Next();
        double S => Min(w, h); // the unit of what must stay round
        void Dot(int x, int y, int c, int u) { if (x < 0 || y < 0 || x >= w || y >= h) return; px[x, y] = c; up[x, y] = (byte)u; }
        // every place by its u, v (0..1, v goes up); -1 leaves it
        void Each(Func<double, double, int> f, int u = 0) { for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) { int c = f((x + 0.5) / w, (y + 0.5) / h); if (c >= 0) Dot(x, y, c, u); } }
        static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
        // a colour of the row at t (0..1), neighbours are mixed by dots like strokes
        int Mix(double u, double v, double t, params int[] ramp) { int x = (int)(u * w), y = (int)(v * h); double q = Clamp(t, 0, 0.9999) * (ramp.Length - 1); int i = (int)q; return ramp[q - i > (Bayer[(x & 3) + (y & 3) * 4] + 0.5) / 16 ? i + 1 : i]; }
        void Disc(double cx, double cy, double r, int c, int u = 1, double flat = 1) { double X = cx * w, Y = cy * h, R = Max(0.6, r * S); for (int x = (int)(X - R) - 1; x <= X + R; x++) for (int y = (int)(Y - R * flat) - 1; y <= Y + R * flat; y++) if (Sq(x + 0.5 - X) + Sq((y + 0.5 - Y) / flat) <= R * R) Dot(x, y, c, u); }
        void Ring(double cx, double cy, double r, double t, int c, int u = 1) { double X = cx * w, Y = cy * h, R = r * S, T = Max(0.55, t * S); for (int x = (int)(X - R) - 2; x <= X + R + 1; x++) for (int y = (int)(Y - R) - 2; y <= Y + R + 1; y++) if (Abs(Sqrt(Sq(x + 0.5 - X) + Sq(y + 0.5 - Y)) - R) <= T) Dot(x, y, c, u); }
        void Rect(double x0, double y0, double x1, double y1, int c, int u = 1) { int a = (int)Round(x0 * w), d = Max(a + 1, (int)Round(x1 * w)), e = (int)Round(y0 * h), f = Max(e + 1, (int)Round(y1 * h)); for (int x = a; x < d; x++) for (int y = e; y < f; y++) Dot(x, y, c, u); }
        void Stroke(double x0, double y0, double x1, double y1, double t, int c, int u = 1) { double X = (x1 - x0) * w, Y = (y1 - y0) * h; int n = (int)(Sqrt(X * X + Y * Y) * 2) + 1; double r = Max(0.5, t * S / 2); for (int i = 0; i <= n; i++) { double x = x0 * w + X * i / n, y = y0 * h + Y * i / n; if (r < 0.75) { Dot((int)Floor(x), (int)Floor(y), c, u); continue; } for (int a = (int)Floor(x - r + 0.5); a < x + r; a++) for (int d = (int)Floor(y - r + 0.5); d < y + r; d++) Dot(a, d, c, u); } }
        // a cone with its top at x, y
        void Fir(double x, double y, double t, int c, int c2, int u) { int X = (int)(x * w), T = Max(3, (int)(t * h)), Y = (int)(y * h); int tier = Max(2, (int)Round(T / 3.0)); for (int i = 0; i < T; i++) { int r = (int)Round(i * 0.2 + (i % tier) * Max(0.45, 1.3 / tier) * Max(1, T / 16.0)); for (int a = -r; a <= r; a++) Dot(X + a, Y - i, a < 0 ? c : c2, u); } Dot(X, Y - T, 0x4a3020, u); }
        double Hill(double u, double f, int k) => 0.5 + 0.28 * Sin(u * f * 2.1 + seed * 1.7 + k * 2.3) + 0.16 * Sin(u * f * 4.7 + seed * 0.9 + k) + 0.06 * Sin(u * f * 11 + k * 5 + seed);
        double Peak(double u, double f, int k) { double x = u * f + (seed % 17) * 0.37 + k * 0.61, a = Abs(x - Floor(x) - 0.5) * 2, x2 = u * f * 2.3 + (seed % 11) * 0.53 + k, c = Abs(x2 - Floor(x2) - 0.5) * 2; int cell = (int)Floor(x); double tall = 0.62 + 0.38 * Abs(Sin(cell * 12.9 + k * 3 + seed)); return a * tall * 0.78 + c * 0.22; }
        // a picture of letters, the middle of its lower edge at x, y, its width as a part of the canvas
        void Stamp(string rows, double x, double y, double wide, string keys, int[] cols, int u = 1, bool flip = false) { var r = rows.Split('/'); int H0 = r.Length, W0 = 0; foreach (var s in r) W0 = Max(W0, s.Length); int W1 = Max(3, (int)Round(wide * w)), H1 = Max(3, (int)Round(W1 * (double)H0 / W0)), X = (int)Round(x * w - W1 / 2.0), Y = (int)Round(y * h); for (int i = 0; i < W1; i++) for (int j = 0; j < H1; j++) { int a = (int)((i + 0.5) * W0 / W1), d = H0 - 1 - (int)((j + 0.5) * H0 / H1); if (flip) a = W0 - 1 - a; char ch = a < r[d].Length ? r[d][a] : '.'; int k = keys.IndexOf(ch); if (k >= 0) Dot(X + i, Y + j, cols[k], u); } }
        void Moon(double x, double y, double r, int c, int shade) { Disc(x, y, r, c, 0); for (int i = 0; i < 4; i++) { double v = Next() * 6.28, q = Next() * r * 0.6; Disc(x + Cos(v) * q * S / w, y + Sin(v) * q * S / h, r * (0.1 + 0.12 * Next()), shade, 0); } }
        void Scatter(int n, double y0, int c, int c2) { for (int i = 0; i < n; i++) Dot((int)(Next() * w), (int)((y0 + (1 - y0) * Next()) * h), i % 4 == 0 ? c2 : c, 0); }
        void Flower(double x, double y, double r, int c, int mid, int u) { double R = r * S; if (R < 1.6) { Disc(x, y, r, c, u); Dot((int)(x * w), (int)(y * h), mid, u); return; } double X = x * w, Y = y * h; int k = 5 + (int)(Next() * 3); for (int i = (int)(X - R) - 1; i <= X + R; i++) for (int j = (int)(Y - R) - 1; j <= Y + R; j++) { double a = i + 0.5 - X, d = j + 0.5 - Y, q = Sqrt(a * a + d * d); if (q <= R * (0.76 + 0.24 * Cos(Atan2(d, a) * k))) Dot(i, j, q < R * 0.32 ? mid : q > R * 0.72 ? Tint(c, 1.14) : c, u + (q < R * 0.32 ? 1 : 0)); } }

        public void Paint(string kind)
        {
            bool dawn = seed % 2 == 0; int L = seed % 3;
            switch (kind)
            {
                case "Mountains":
                    {
                        double lake = 0.3; Each((u, v) => Mix(u, v, (v - lake) / (1 - lake), dawn ? new[] { 0xf6dcae, 0xf0b98c, 0xcf9fae, 0x7f9fc8 } : new[] { 0xe6eef0, 0xb9d6e6, 0x8fbcdc, 0x5f96c8 })); double sx = Next(0.2, 0.8); Disc(sx, 0.74, 0.085, 0xffeeb0, 0);
                        Each((u, v) => { double t = lake + 0.52 * Peak(u, 1.6, 1); return v < t && v > lake ? v > t - 0.13 - 0.05 * Sin(u * 40) ? 0xf2efe8 : Mix(u, v, Peak(u * 2.1 + v, 2, 3), 0x7f8fa8, 0x6a7a96) : -1; }, 1);
                        Each((u, v) => { double t = lake + 0.26 * Peak(u, 2.7, 2); return v < t && v > lake ? Mix(u, v, (v - lake) / 0.24, 0x3f5a50, 0x5a7a6a) : -1; }, 1);
                        Each((u, v) => { if (v > lake) return -1; double m = lake + (lake - v) * 1.4, t = lake + 0.52 * Peak(u, 1.6, 1), t2 = lake + 0.26 * Peak(u, 2.7, 2); return (int)(v * h) % 3 == 0 && Abs(u - sx) < 0.12 ? 0xffeeb0 : m < t2 ? 0x35504c : m < t ? 0x6f86a0 : dawn ? 0xd9a58e : 0x8fb8d2; });
                        { int n = Max(2, (int)Round(w / S * 2.6)); for (int i = 0; i < 2 * n; i++) { double x = i < n ? (i + Next(0.2, 0.8)) / n * 0.34 : 0.7 + (i - n + Next(0.2, 0.8)) / n * 0.3, t = i % 2 == 0 ? Next(0.34, 0.44) : Next(0.2, 0.3); Fir(x, 0.06 + t, t, i % 2 == 0 ? 0x24402c : 0x2f5a34, i % 2 == 0 ? 0x35602f : 0x4a7a3e, 2); } } Each((u, v) => v < 0.07 + 0.03 * Sin(u * 9) ? 0x2c4a2c : -1, 2);
                    }
                    break;
                case "Sea":
                    {
                        double s = 0.42, sx = Next(0.3, 0.7); Each((u, v) => v > s ? Mix(u, v, (v - s) / (1 - s), 0xffd27a, 0xf59a5a, 0xc9607a, 0x5a4a86) : Mix(u, v, v / s, 0x1f3a66, 0x2f5a8a, 0xc97a6a)); Disc(sx, s + 0.05, 0.16, 0xffe9a0, 0); Each((u, v) => v < s && (int)(v * h) % 2 == 0 && Abs(u - sx) < 0.05 + (s - v) * 0.35 * Abs(Sin(v * 60)) ? 0xffd27a : v < s && (Sin(u * 30 + v * 90) > 0.93) ? 0x6f8fc0 : -1);
                        for (int i = 0; i < 3; i++) { double y = Next(0.66, 0.92), x = Next(0.05, 0.75); Rect(x, y, x + 0.2, y + 0.035, 0xf2b0a0, 0); Rect(x + 0.05, y + 0.035, x + 0.16, y + 0.06, 0xf6cdb0, 0); } double bx = sx < 0.5 ? 0.78 : 0.22; Stamp("....1......./....11....../....111...../..2.1111..../.22.11111.../222.111111../....3......./3333333333../.33333333...", bx, s - 0.1, 0.24, "123", new[] { 0xf2efe8, 0xe6d7b4, 0x6a3a2a }, 2);
                        for (int i = 0; i < 4; i++) { double x = Next(0.1, 0.9), y = Next(0.6, 0.85); Stamp("1...1/.1.1./..1..", x, y, 0.07, "1", new[] { 0x3a2c4a }, 1); }
                    }
                    break;
                case "Birches":
                    {
                        Each((u, v) => { double q = Hill(u + v * 0.3, 7, 3) + Hill(v, 9, 2) - 0.5; return v < 0.2 ? Mix(u, v, q, 0xb0702a, 0xd9a03a, 0xe9c03f) : Mix(u, v, q * 0.8 + v * 0.3, L == 0 ? new[] { 0xc9822a, 0xe0a83a, 0xf0cf5a, 0xf6e6a0 } : L == 1 ? new[] { 0x35602f, 0x5c9440, 0x94b85a, 0xd3e0a0 } : new[] { 0xa03a2a, 0xd0602f, 0xe9a03f, 0xf2d28a }); });
                        int n = 5 + (int)(w / Max(8.0, S * 0.35)); for (int i = 0; i < n; i++) { double x = (i + Next(0.15, 0.85)) / n, t = Next(0.045, 0.085) * (i % 2 == 0 ? 1.25 : 0.75), y0 = i % 2 == 0 ? 0.02 : 0.14; int un = i % 2 == 0 ? 2 : 1; int a = (int)(x * w), d = Max(1, (int)Round(t * S)); for (int y = (int)(y0 * h); y < h; y++) for (int q = 0; q < d; q++) { bool mark = (int)((y * 7 + a * 13 + (y / 3) * 5) % 11) < 2 && (q < Max(1, d * 2 / 3) == (y % 2 == 0)); Dot(a + q, y, mark ? 0x3a3634 : q == d - 1 && d > 1 ? 0xc9c4b8 : 0xf4f1ea, un); } if (i % 2 == 0) Stroke(x + d / (double)w, Next(0.5, 0.7), x + Next(0.05, 0.12), Next(0.72, 0.9), 0.01, 0xd8d4ca, un); }
                        for (int i = 0; i < w * h / 26; i++) { int x = (int)(Next() * w), y = (int)(Next() * h); Dot(x, y, L == 0 ? (i % 2 == 0 ? 0xf6dc6a : 0xd9882a) : L == 1 ? (i % 2 == 0 ? 0xa8cc6a : 0x4a7a36) : (i % 2 == 0 ? 0xe9803a : 0xf2c05a), 3); }
                    }
                    break;
                case "Desert": { Each((u, v) => Mix(u, v, (v - 0.3) / 0.7, 0xffe2a8, 0xf6b87a, 0xe08a6a, 0xa85a6a)); Disc(Next(0.2, 0.8), 0.7, 0.13, 0xfff2c4, 0); double px = Next(0.2, 0.6); Each((u, v) => { double t = 0.62 - Abs(u - px) * 1.15, t2 = 0.5 - Abs(u - px - 0.26) * 1.15; return v < t ? (u < px ? 0xd9a05a : 0xa8703a) : v < t2 ? (u < px + 0.26 ? 0xd9a05a : 0xa8703a) : -1; }, 1); Each((u, v) => { double t = 0.24 + 0.14 * Hill(u, 1.6, 1), t2 = 0.08 + 0.13 * Hill(u, 2.2, 4); return v < t2 ? Mix(u, v, v / t2, 0xb9763a, 0xe0a55a) : v < t ? Mix(u, v, (v - t2) / (t - t2), 0xe0a860, 0xf4cf8a) : -1; }, 2); Stamp("...11.../...12.../1..12.../12.12..1/12.12.12/12.12.12/11112.12/.2212112/...1222./...12.../...12.../...12...", px > 0.4 ? 0.16 : 0.84, 0.05, Min(0.22, 0.24 * S / w), "12", new[] { 0x4f8a45, 0x35602f }, 3); } break;
                case "Village":
                    {
                        Each((u, v) => Mix(u, v, v, 0x5a6a9a, 0x3a4a7e, 0x24305a, 0x161e3e)); Moon(Next(0.15, 0.85), 0.8, 0.1, 0xf6f0d0, 0xd9d0a8); Scatter(w * h / 34, 0.5, 0xf2efe8, 0xffe9a0); Each((u, v) => { double t = 0.4 + 0.2 * Hill(u, 1.5, 2); return v < t ? Mix(u, v, v / t, 0xb9c6e0, 0x8f9fc6) : -1; }, 1);
                        for (int i = 0; i < 6; i++) Fir(Next(), Next(0.46, 0.62), Next(0.14, 0.24), 0x2c4a4a, 0xdfe6f2, 1); Each((u, v) => { double t = 0.18 + 0.12 * Hill(u, 1.1, 5); return v < t ? Mix(u, v, v / t, 0xe8eef8, 0xf6f8fc) : -1; }, 2);
                        int n = Max(2, (int)Round(w / S * 2.4)); for (int i = 0; i < n; i++) { double x = (i + 0.5) / n + Next(-0.03, 0.03), y = 0.16 + Next(0, 0.1), ww = 0.24 * S / w, hh = 0.15; int wall = new[] { 0x7a4a34, 0x8a6a4a, 0x6a4a5a }[(int)(Next() * 3)]; Rect(x - ww / 2, y, x + ww / 2, y + hh, wall, 3); for (double t = 0; t <= 1; t += 0.5 / Max(1, h * 0.13)) Rect(x - ww * 0.62 * (1 - t), y + hh + t * 0.13, x + ww * 0.62 * (1 - t) + 0.001, y + hh + t * 0.13 + 1.0 / h, 0xf2f5fb, 3); Rect(x - ww * 0.3, y + hh * 0.35, x - ww * 0.08, y + hh * 0.8, 0xffd76a, 3); Rect(x + ww * 0.1, y, x + ww * 0.32, y + hh * 0.7, 0x4a2c20, 3); Rect(x + ww * 0.2, y + hh + 0.05, x + ww * 0.32, y + hh + 0.17, 0x5a3a30, 3); }
                    }
                    break;
                case "Stars":
                    {
                        var c = new List<double[]>(); for (int i = 0; i < 9; i++) c.Add(new[] { Next(0.05, 0.95) * w, Next(0.5, 0.97) * h, Next(0.06, 0.13) * S }); double mx = 0.45 * w, my = 0.66 * h;
                        Each((u, v) => { double x = u * w, y = v * h, a = Atan2(y - my, x - mx), d = Sqrt(Sq(x - mx) + Sq(y - my)) / S; double q = Sin(d * 26 - a * 2 + Sin(u * 9 + v * 4) * 1.6) * 0.5 + 0.5; int col = Mix(u, v, q, 0x1f3a7a, 0x2f5fa8, 0x5a93c8, 0xa9d3e6); foreach (var s in c) { double r = Sqrt(Sq(x - s[0]) + Sq(y - s[1])) / s[2]; if (r < 0.45) return 0xfff2b0; if (r < 1) return (int)(r * 9) % 2 == 0 ? 0xf2cf4a : 0xe0b03a; if (r < 1.5 && (int)(r * 8) % 2 == 0) return 0x9fc4b0; } return col; });
                        Disc(0.86, 0.86, 0.13, 0xf6c23a, 1); Disc(0.89, 0.88, 0.09, 0x3f74b8, 0); Each((u, v) => { double t = 0.24 + 0.16 * Hill(u, 1.7, 3); return v < t ? Mix(u, v, v / t, 0x1c2c4a, 0x2f4f7a) : -1; }, 1); int n = 8; for (int i = 0; i < n; i++) { double x = 0.3 + 0.65 * i / n; Rect(x, 0.06 + 0.03 * (i % 3), x + 0.055, 0.15 + 0.03 * (i % 3), 0x3a4a6a, 2); Rect(x + 0.02, 0.09 + 0.03 * (i % 3), x + 0.035, 0.12 + 0.03 * (i % 3), 0xffd76a, 2); } Stroke(0.62, 0.1, 0.62, 0.38, 0.015, 0x3a4a6a, 2);
                        Each((u, v) => { double t = v / 0.86, r = 0.1 * Sin(Min(1, t) * PI * 0.94 + 0.1) * (0.8 + 0.2 * Sin(v * 40)); return v < 0.86 && Abs(u - 0.14 - 0.012 * Sin(v * 18)) < r * S / w * 1.1 ? ((int)(u * w * 1.7 + Sin(v * 25) * 2) % 3 == 0 ? 0x2f4a2c : 0x1a2a20) : -1; }, 3);
                    }
                    break;
                case "Flowers":
                    {
                        int bg = new[] { 0x7a8f86, 0x3a3440, 0xc9b18a }[L]; Each((u, v) => v < 0.2 ? Mix(u, v, v * 5, 0x6a452b, 0x8a5f3a) : Mix(u, v, 1 - Sqrt(Sq(u - 0.5) + Sq(v - 0.6)), Tint(bg, 0.7), bg, Tint(bg, 1.15))); double x0 = 0.5, k = Min(1, S * 1.25 / w); int[] vase = { 0x2f62a8, 0xb5603f, 0xf2efe8 }; int vc = vase[(seed / 3) % 3];
                        for (int i = 0; i < 16; i++) { double x = x0 + (Next() - 0.5) * 0.8 * k, y = Next(0.46, 0.9); Stroke(x0, 0.38, x, y, 0.02, 0x4a7a36, 1); Disc(x + 0.03 * k, y - 0.07, 0.045, i % 2 == 0 ? 0x5c9440 : 0x35602f, 1, 0.6); }
                        Each((u, v) => { double t = (v - 0.1) / 0.34; if (t < 0 || t > 1) return -1; double r = (t < 0.12 ? 0.1 : t > 0.86 ? 0.11 : 0.08 + 0.09 * Sin((t - 0.05) * PI)) * k; double q = (u - x0) / r; return Abs(q) > 1 ? -1 : q < -0.35 ? Tint(vc, 1.2) : q > 0.55 ? Tint(vc, 0.75) : t > 0.42 && t < 0.52 ? 0xe9c03f : vc; }, 2);
                        int[] cols = { 0xb5342e, 0xe9c03f, 0xe59aa8, 0xf2efe8, 0x7a4b9a, 0xdb7a2b, 0x5f8fd0 }; int n = 13 + (int)(S / 12); for (int i = 0; i < n; i++) { double f = Sqrt((i + 0.5) / n), v = i * 2.4 + seed; Flower(x0 + Cos(v) * f * 0.36 * k, 0.68 + Sin(v) * f * 0.24, Next(0.065, 0.1), cols[(i * 3 + seed) % 7], i % 7 == 1 ? 0x7a5232 : 0xe9c03f, 3); } for (int i = 0; i < 3; i++) Disc(0.5 + (Next() - 0.5) * 0.8, 0.09, 0.025, cols[(seed + i) % 7], 1);
                    }
                    break;
                case "Fruit":
                    {
                        Each((u, v) => v < 0.34 ? Mix(u, v, v * 3, 0xd8d4ca, 0xf2efe8) : Mix(u, v, (v - 0.34) * 1.3 + Hill(u, 3, 1) * 0.3, 0x3a2c28, 0x5a4030, 0x7a5a3a)); double k = Min(1, S * 1.3 / w); double X(double q) => 0.5 + q * k; Each((u, v) => v < 0.34 && ((int)(u * w + v * h * 0.7) % Max(3, w / 6) == 0) ? 0xc3bdb0 : -1);
                        Each((u, v) => { double t = (v - 0.16) / 0.2, q = Abs(u - 0.5) / k; return t > 0 && t < 1 && q < 0.2 + 0.18 * Sqrt(t) ? (t > 0.82 ? 0xcf9f35 : q < 0.1 ? 0x6fa9c4 : 0x3f74a0) : -1; }, 1); Rect(X(-0.12), 0.1, X(0.12), 0.17, 0x2f5a80, 1);
                        Disc(X(-0.2), 0.46, 0.13, 0xb5342e, 2); Disc(X(-0.24), 0.5, 0.04, 0xdb6a5a, 2); Disc(X(0.03), 0.5, 0.14, 0xe9a03f, 2); Disc(X(0), 0.55, 0.04, 0xf6cf7a, 2); Disc(X(0.24), 0.45, 0.12, 0x94b85a, 2); Disc(X(0.21), 0.49, 0.035, 0xc9e08a, 2); Disc(X(-0.08), 0.64, 0.1, 0xd9c04a, 2, 1.25); Stroke(X(-0.08), 0.76, X(-0.06), 0.82, 0.02, 0x4a3020, 2); Stroke(X(-0.2), 0.58, X(-0.19), 0.64, 0.02, 0x4a3020, 2);
                        for (int i = 0; i < 14; i++) Disc(X(0.3 + 0.05 * (i % 4) - 0.02 * (i / 4)), 0.4 - 0.055 * (i / 4) + 0.02, 0.036, i % 3 == 0 ? 0x9a6ab8 : 0x5a3a7a, 3); Disc(X(-0.36), 0.14, 0.08, 0xb5342e, 2); Disc(X(-0.38), 0.17, 0.025, 0xdb6a5a, 2); Disc(X(0.02), 0.09, 0.055, 0xe9c03f, 2, 0.8);
                    }
                    break;
                case "Lady": case "Gent":
                    {
                        bool lady = kind == "Lady"; double k = Min(1, S / w * 1.05); double X(double q) => 0.5 + q * k; Each((u, v) => lady ? v > 0.55 ? Mix(u, v, v, 0x9aa870, 0xc3c08a, 0xb9c4a0) : Mix(u, v, v * 1.8, 0x5a5a34, 0x7a8048, 0x8f9a60) : Mix(u, v, 1.1 - 1.3 * Sqrt(Sq(u - 0.5) + Sq(v - 0.55)), 0x241c1a, 0x4a3428, 0x6a4c36)); if (lady) { Each((u, v) => v < 0.62 + 0.1 * Hill(u, 2, 1) && v > 0.55 ? 0x7f9078 : v < 0.5 && Abs(u - 0.12 - 0.08 * Sin(v * 14)) < 0.03 ? 0xb9a06a : -1); }
                        int skin = new[] { 0xe7c09a, 0xf0cfb0, 0xc98f62 }[L], dress = new[] { 0x3a3a2a, 0x6e2530, 0x24365f }[(seed / 3) % 3], hair = new[] { 0x3a2820, 0x6a452b, 0x26262a, 0xb9823a }[(seed / 2) % 4];
                        Each((u, v) => { double q = Abs(u - 0.5) / k, t = v / 0.44; return t < 1 && q < 0.44 * Sqrt(Max(0, 1 - Pow(t, 3.2))) ? (q < 0.13 * t && t > 0.55 && lady ? skin : ((int)(u * w * 0.8) % 4 == 0 ? Tint(dress, 1.25) : dress)) : -1; }, 1); if (lady) Each((u, v) => Sq((u - 0.5) / k / 0.2) + Sq((v - 0.64) / 0.25) < 1 || Abs(u - 0.5) / k < 0.21 && v > 0.36 && v < 0.62 ? hair : -1, 1);
                        Rect(X(-0.06), 0.38, X(0.06), 0.5, Tint(skin, 0.86), 1); Each((u, v) => { double q = Sq((u - 0.5) / k / 0.138) + Sq((v - 0.62) / 0.175); return q < 1 ? (u - 0.5) / k > 0.075 ? Tint(skin, 0.9) : skin : -1; }, 2);
                        double e = Max(0.045, 1.0 / (w * k)); foreach (int s in new[] { -1, 1 }) { Rect(X(s * 0.06 - e / 2), 0.64, X(s * 0.06 + e / 2), 0.64 + Max(0.03, 1.0 / h), 0x2a2420, 2); Rect(X(s * 0.06 - e * 0.7), 0.695, X(s * 0.06 + e * 0.7), 0.71, Tint(hair, 0.9), 2); } Stroke(X(0.005), 0.64, X(0.012), 0.575, 0.012, Tint(skin, 0.78), 3); Rect(X(-0.04), 0.525, X(0.04), 0.525 + Max(0.018, 1.0 / h), 0xa85048, 2);
                        if (lady) { Each((u, v) => { double q = Abs(u - 0.5) / k; return v > 0.7 + 0.075 * (1 - q / 0.14) && v < 0.8 && q < 0.15 || q > 0.115 && q < 0.2 && v > 0.42 && v < 0.74 ? hair : -1; }, 2); Each((u, v) => Sq((u - 0.5) / k / 0.2) + Sq((v - 0.13) / 0.055) < 1 ? (u < 0.5 ? skin : Tint(skin, 0.9)) : -1, 2); Disc(0.5, 0.4, 0.022, 0xcf9f35, 2); }
                        else { Rect(X(-0.07), 0.3, X(0.07), 0.43, 0xf2efe8, 2); Stamp("11.11/11211/11.11", 0.5, 0.36, 0.17 * k, "12", new[] { 0xb5342e, 0x7d221f }, 3); Stamp("..11111../.1111111./11.111.11", 0.5, 0.545, 0.16 * k, "1", new[] { hair }, 3); Rect(X(-0.2), 0.755, X(0.2), 0.785, 0x26262a, 3); Rect(X(-0.13), 0.78, X(0.13), 0.96, 0x26262a, 3); Rect(X(-0.13), 0.79, X(0.13), 0.825, 0xb5342e, 3); if (L == 0) Ring(X(0.06), 0.655, 0.055, 0.006, 0xcf9f35, 3); }
                    }
                    break;
                case "Cat": case "Dog":
                    {
                        bool cat = kind == "Cat"; double k = Min(1, S / w * 1.05); double X(double q) => 0.5 + q * k; Each((u, v) => Mix(u, v, 1.15 - 1.3 * Sqrt(Sq(u - 0.5) + Sq(v - 0.55)), 0x2a1c1c, L == 0 ? 0x5a2430 : L == 1 ? 0x2c4a3a : 0x2a3860, L == 0 ? 0x8a3a3a : L == 1 ? 0x4f7a5a : 0x4f64a0));
                        int fur = cat ? new[] { 0xdb8a3a, 0x8d9096, 0xf2efe8 }[(seed / 3) % 3] : new[] { 0xc98a4b, 0xe6d7b4, 0x6a452b }[(seed / 3) % 3], coat = new[] { 0x24365f, 0x7d221f, 0x35602f }[L];
                        Each((u, v) => { double q = Abs(u - 0.5) / k, t = v / 0.36; return t < 1 && q < 0.42 * Sqrt(Max(0, 1 - t * t * 0.7)) ? q < 0.03 ? 0xcf9f35 : coat : -1; }, 1); foreach (int s in new[] { -1, 1 }) { Rect(X(s * 0.24 - 0.05), 0.2, X(s * 0.24 + 0.05), 0.27, 0xcf9f35, 2); Rect(X(s * 0.24 - 0.05), 0.15, X(s * 0.24 + 0.05), 0.2, 0xe9c03f, 2); } for (int i = -3; i <= 3; i++) Disc(X(i * 0.062), 0.355 - 0.02 * Abs(i % 2), 0.055, i % 2 == 0 ? 0xf6f3ec : 0xd8d4ca, 2);
                        if (cat) foreach (int s in new[] { -1, 1 }) Each((u, v) => { double q = (u - 0.5) / k * s, t = (v - 0.7) / 0.17; return t > 0 && t < 1 && q > 0.05 + t * 0.06 && q < 0.19 - t * 0.05 ? (q > 0.09 + t * 0.04 && q < 0.16 - t * 0.04 ? 0xe59aa8 : fur) : -1; }, 2); else foreach (int s in new[] { -1, 1 }) Each((u, v) => Sq(((u - 0.5) / k * s - 0.2) / 0.06) + Sq((v - 0.58) / 0.15) < 1 ? Tint(fur, 0.62) : -1, 3);
                        Each((u, v) => Sq((u - 0.5) / k / 0.205) + Sq((v - 0.59) / 0.19) < 1 ? (cat && v > 0.68 && ((int)((u - 0.5) / k * 22 + 40) % 2 == 0) && Abs(u - 0.5) / k < 0.12 ? Tint(fur, 0.75) : fur) : -1, 2); Each((u, v) => Sq((u - 0.5) / k / 0.11) + Sq((v - 0.51) / 0.075) < 1 ? Tint(fur, 1.28) : -1, 3);
                        double e = Max(0.035, 1.0 / (w * k)); foreach (int s in new[] { -1, 1 }) { Disc(X(s * 0.095), 0.615, 0.038, cat ? 0x94b85a : 0xf6f3ec, 3); Rect(X(s * 0.095 - e / 2), 0.59, X(s * 0.095 + e / 2), 0.645, 0x1c1a1a, 3); } Rect(X(-0.03), 0.53, X(0.03), 0.56, cat ? 0xe59aa8 : 0x26262a, 4); Stroke(0.5, 0.53, X(0), 0.48, 0.01, 0x4a3028, 3); foreach (int s in new[] { -1, 1 }) { Stroke(0.5, 0.48, X(s * 0.045), 0.47, 0.01, 0x4a3028, 3); if (cat) for (int i = 0; i < 2; i++) Stroke(X(s * 0.2), 0.56 - i * 0.075, X(s * 0.31), 0.575 - i * 0.1, 0.004, 0xe6e0d0, 1); }
                        if (seed % 4 == 1) { Rect(X(-0.12), 0.765, X(0.12), 0.8, 0xcf9f35, 3); for (int i = -2; i <= 2; i++) Rect(X(i * 0.05 - 0.012), 0.8, X(i * 0.05 + 0.012), 0.86, 0xe9c03f, 3); } else if (seed % 4 == 3) { Rect(X(-0.17), 0.76, X(0.17), 0.785, 0x26262a, 3); Rect(X(-0.1), 0.78, X(0.1), 0.92, 0x26262a, 3); Rect(X(-0.1), 0.79, X(0.1), 0.82, 0xb5342e, 3); }
                    }
                    break;
                case "Wolf": { Each((u, v) => Mix(u, v, v, L == 1 ? new[] { 0x6a3a5a, 0x4a2c5a, 0x241c3e } : new[] { 0x4f6f9a, 0x2c4670, 0x141e3a })); Scatter(w * h / 45, 0.35, 0xf2efe8, 0xffe9a0); Moon(0.5, 0.6, 0.29, 0xf4efcf, 0xdcd2a4); Each((u, v) => { double t = 0.27 + 0.12 * Hill(u, 1.8, 2); return v < t ? 0x2a3a5a : -1; }, 1); for (int i = 0; i < 12; i++) { double x = i < 6 ? Next(0, 0.28) : Next(0.74, 1); Fir(x, Next(0.34, 0.6), Next(0.2, 0.36), 0x16202c, 0x1e2c3a, 2); } Each((u, v) => { double t = 0.1 + 0.13 * Sin(Min(1, Max(0, (u - 0.05) / 0.9)) * PI) + 0.02 * Sin(u * 31); return v < t ? 0x0e1420 : -1; }, 3); Stamp(".........1....../........11....../.......111....../......1111....../.....11111....../....111111....../......11111...../.......11111..../.......111111.../.......1111111../........111111../........1111111./........1111111./.......11.111111/.......11..111.1/.......1...11.11/......11..111.1.", 0.52, 0.2, Min(0.36, 0.42 * S / w), "1", new[] { 0x0e1420 }, 4, seed % 2 == 0); } break;
                case "Bird":
                    {
                        Each((u, v) => Mix(u, v, 0.4 + 0.3 * Hill(u, 2, 1) + 0.3 * v, 0xd8e6d0, 0xeef0dc, 0xf6e6d8)); for (int i = 0; i < 7; i++) { double x = Next(), y = Next(); Disc(x, y, Next(0.05, 0.12), Next() < 0.5 ? 0xd0e0c0 : 0xf2d8d0, 0); } double fx = 0.2; Stroke(0.02, 0.02, fx, 0.42, 0.025, 0x5c9440, 1); Stroke(0.02, 0.02, 0.36, 0.2, 0.02, 0x5c9440, 1); Disc(0.13, 0.2, 0.07, 0x4a7a36, 1, 0.5); Disc(0.24, 0.12, 0.07, 0x6fa04e, 1, 0.5); Flower(fx, 0.47, 0.17, 0xc8325a, 0xe9c03f, 2); Flower(0.38, 0.2, 0.11, 0xdb7a2b, 0xe9c03f, 2);
                        Stamp("..............55....../............5555....../..........55545......./.........554455......./.....11..55445......../....1111.5545........./....1k111554........../aaa111111111........../....r111111111......../....rrh11111122......./.....rhh111112222...../......hhhhh1112.222.../.......hhhh....2..222./........................".TrimEnd('/', '.'), 0.68, 0.36, Min(0.62, 0.72 * S / w), "125kahr4", new[] { 0x2f8f6a, 0x1e5a5c, 0x6fc0b0, 0x1c1a1a, 0x26262a, 0xf2efe8, 0xb5342e, 0x3f74b8 }, 3);
                    }
                    break;
                case "Whale": { Each((u, v) => v > 0.36 ? Mix(u, v, (v - 0.36) / 0.64, 0xe9a08a, 0x8a6a9a, 0x3a4a80, 0x1c2850) : Mix(u, v, v / 0.36, 0x0e2440, 0x1c4468, 0x3a6a8a)); Scatter(w * h / 50, 0.6, 0xf2efe8, 0xffe9a0); Moon(0.8, 0.8, 0.09, 0xf6f0d0, 0xd9d0a8); Each((u, v) => v < 0.36 && Sin(u * 24 + v * 70 + seed) > 0.86 ? 0x7fb0c4 : -1); Stamp(".............11111....../..........111111111...../........1111111111111.../......11111111111111h1../.....1111111111111hhh../....11111111111111hh.../....1111111111.11h3h..../...11111111..111hhh...../...1111111....11hh....../..1111111......1........./..111111................./.111111................../.11111...................", 0.46, 0.35, Min(0.72, 0.85 * S / w), "1h3", new[] { 0x24486e, 0xc3d3dc, 0x8fa8b8 }, 2); for (int i = 0; i < 26; i++) { double v = Next() * PI, q = Next(0.05, 0.26); Dot((int)((0.25 + Cos(v) * q * S / w) * w), (int)((0.33 + Sin(v) * q * 0.7) * h), i % 3 == 0 ? 0xa9d3df : 0xf2efe8, 3); } Each((u, v) => { double t = 0.3 + 0.05 * Sin(u * 11 + seed); return v < t && v > t - 0.05 ? ((int)(u * w) % 3 == 0 ? 0xf2efe8 : 0x7fb0c4) : v < t ? Mix(u, v, v / t, 0x0e2440, 0x1f4a70) : -1; }, 3); } break;
                case "Deer": { int[][] tones = { new[] { 0xe8ddc4, 0xc9c0a8, 0x9aa090, 0x6a7a70, 0x3a4a44 }, new[] { 0xf2d8b8, 0xe0b090, 0xb08070, 0x7a5a5a, 0x3e3038 }, new[] { 0xd3e0ea, 0xa8bccc, 0x7f96ac, 0x55708a, 0x2c4058 } }; var c = tones[L]; Each((u, v) => Mix(u, v, 1 - v * 0.8, c[0], c[0], c[1])); Disc(0.5, 0.68, 0.14, Tint(c[0], 1.08), 0); for (int k = 1; k <= 3; k++) for (int i = 0; i < 9; i++) { double x = (i + Next(0, 1)) / 9.0, t = Next(0.006, 0.02) * (k + 1); if (k == 3 && x > 0.28 && x < 0.76) continue; Rect(x, 0.12 * (4 - k) * 0.4, x + t * S / w, 1, c[k], k - 1); for (int j = 0; j < k + 1; j++) { double y = Next(0.4, 0.95), s = Next() < 0.5 ? -1 : 1; Stroke(x, y, x + s * 0.05 * k * 0.6, y + 0.06, 0.008 * k, c[k], k - 1); } } Each((u, v) => { double t = 0.12 + 0.06 * Hill(u, 2, 2); return v < t ? c[4] : -1; }, 3); Stamp("1.1....1.1../1.1.1..1.1.1/.11.1..1.11./..111..111../...1....1.../....1111..../...11111..../....1111..../.....111..../.....11111111/......1111111/......1111111/......1111111/......1.1.1.1/......1.1.1.1/......1.1.1.1", 0.5, 0.13, Min(0.34, 0.4 * S / w), "1", new[] { c[4] }, 4, seed % 2 == 0); } break;
                case "City":
                    {
                        Each((u, v) => Mix(u, v, (v - 0.2) / 0.8, dawn ? new[] { 0xf59a5a, 0xc9607a, 0x5a4a86, 0x24305a } : new[] { 0x7a80b8, 0x4a5a98, 0x24305a, 0x141a34 })); Scatter(w * h / 60, 0.6, 0xf2efe8, 0xffe9a0); Moon(Next(0.15, 0.85), 0.84, 0.07, 0xf6f0d0, 0xd9d0a8);
                        for (int k = 0; k < 2; k++) { int x = -(int)(Next() * 3); while (x < w) { int bw = Max(2, (int)(S * Next(0.09, 0.19))), top = (int)(h * (k == 0 ? Next(0.45, 0.86) : Next(0.3, 0.6))); int col = k == 0 ? (dawn ? 0x4a3a66 : 0x2a3560) : 0x10142a; for (int i = 0; i < bw; i++) for (int y = (int)(h * 0.2); y < top; y++) { bool win = i > 0 && i < bw - 1 && i % 2 == 1 && y % 2 == 0 && y < top - 1; Dot(x + i, y, win && Next() < (k == 0 ? 0.5 : 0.75) ? (Next() < 0.75 ? 0xffd76a : 0xa9d3df) : col, k + 1); } if (Next() < 0.35) for (int y = top; y < top + h * 0.09; y++) Dot(x + bw / 2, y, col, k + 1); x += bw + (k == 0 ? 0 : (int)(Next() * 2)); } }
                        for (int x = 0; x < w; x++) for (int y = 0; y < (int)(h * 0.2); y++) { int m = Min(h - 1, (int)(h * 0.4) - y); int c = px[x, m]; Dot(x, y, (x + y * 2) % 5 == 0 ? Tint(c, 0.95) : Blend(c, 0x1c2850, 0.55), 0); } Rect(0, 0.185, 1, 0.21, 0x3a3440, 3);
                    }
                    break;
                case "Lighthouse": { double s = 0.3, lx = seed % 2 == 0 ? 0.7 : 0.3; bool night = L == 1; Each((u, v) => v > s ? Mix(u, v, (v - s) / (1 - s), night ? new[] { 0x3a5a8a, 0x24305a, 0x141a34 } : new[] { 0xf6e6c0, 0xb9d6e6, 0x6fa9d0 }) : Mix(u, v, v / s, 0x1f4a6a, 0x3a7a9a)); if (night) { Scatter(w * h / 50, 0.5, 0xf2efe8, 0xffe9a0); Each((u, v) => { double d = lx < 0.5 ? u - lx : lx - u; return d > 0 && Abs(v - 0.79 - d * 0.12) < d * 0.2 ? Mix(u, v, 1 - d, 0x4a5a80, 0xf2e6a0) : -1; }); } else for (int i = 0; i < 3; i++) { double x = Next(), y = Next(0.6, 0.95); Disc(x, y, 0.06, 0xf6f8fa, 0, 0.6); Disc(x + 0.06, y - 0.01, 0.045, 0xf6f8fa, 0, 0.6); } Each((u, v) => v < s && Sin(u * 26 + v * 80) > 0.85 ? 0xd3e8ee : -1); Each((u, v) => { double q = Abs(u - lx) * w / S, t = 0.36 - q * q * 1.8 + 0.03 * Sin(u * 50); return v < t ? Mix(u, v, v * 2.4 + 0.2 * Sin(u * 40), 0x4a4a50, 0x7a7a7c) : -1; }, 1); Each((u, v) => { double t = (v - 0.32) / 0.42, q = (u - lx) * w / S; return t > 0 && t < 1 && Abs(q) < 0.085 - 0.03 * t ? ((int)(t * 5) % 2 == 0 ? (q > 0.03 ? 0x8f2a26 : 0xb5342e) : (q > 0.03 ? 0xcfc9bd : 0xf2efe8)) : -1; }, 2); double kx = S / w; Rect(lx - 0.075 * kx, 0.735, lx + 0.075 * kx, 0.76, 0x26262a, 3); Rect(lx - 0.045 * kx, 0.76, lx + 0.045 * kx, 0.83, 0xffe28a, 3); Each((u, v) => { double t = (v - 0.83) / 0.08; return t > 0 && t < 1 && Abs(u - lx) / kx < 0.065 * (1 - t) + 0.01 ? 0xb5342e : -1; }, 3); Rect(lx - 0.02 * kx, 0.33, lx + 0.02 * kx, 0.4, 0x3a2820, 3); double hx = lx + (lx < 0.5 ? 0.17 : -0.17) * kx; Rect(hx - 0.07 * kx, 0.28, hx + 0.07 * kx, 0.38, 0xf2efe8, 2); for (int i = 0; i < 4; i++) Rect(hx - (0.085 - i * 0.02) * kx, 0.38 + i * 0.022, hx + (0.085 - i * 0.02) * kx, 0.402 + i * 0.022, 0x8f2a26, 2); } break;
                case "Castle": { Each((u, v) => Mix(u, v, v, dawn ? new[] { 0xffe0a8, 0xf0a878, 0xa87a9a, 0x5a6a9a } : new[] { 0xe6f0f2, 0xa9d0e6, 0x5f96c8 })); Disc(0.2, 0.75, 0.09, 0xfff2c4, 0); Each((u, v) => { double t = 0.42 + 0.22 * Peak(u, 2, 1); return v < t ? Mix(u, v, v, 0x8a9ab0, 0xa8b4c6) : -1; }); Each((u, v) => { double t = 0.36 - Sq((u - 0.56) * 1.35) + 0.03 * Sin(u * 20); return v < t || v < 0.16 + 0.06 * Hill(u, 2, 3) ? Mix(u, v, v * 2.6 + 0.15 * Sin(u * 30), 0x35602f, 0x5c9440, 0x86ad58) : -1; }, 1); double k = S / w; double X(double q) => 0.56 + q * k; int st = 0xb9b4a8, sh = 0x8f8a80; Rect(X(-0.2), 0.3, X(0.2), 0.5, st, 2); for (int i = 0; i < 6; i++) Rect(X(-0.2 + i * 0.075), 0.5, X(-0.165 + i * 0.075), 0.53, st, 2); foreach (var q in new[] { new[] { -0.23, 0.62, 0.05 }, new[] { 0.23, 0.58, 0.05 }, new[] { -0.07, 0.72, 0.055 }, new[] { 0.1, 0.66, 0.04 } }) { Rect(X(q[0] - q[2]), 0.28, X(q[0] + q[2]), q[1], st, 3); Rect(X(q[0] + q[2] * 0.4), 0.28, X(q[0] + q[2]), q[1], sh, 3); int rc = L == 0 ? 0x8f2a26 : L == 1 ? 0x2f4f8a : 0x4a5a50; Each((u, v) => { double t = (v - q[1]) / 0.17; return t > 0 && t < 1 && Abs(u - X(q[0])) / k < q[2] * 1.35 * (1 - t) + 0.006 ? rc : -1; }, 3); Rect(X(q[0] - 0.012), q[1] - 0.1, X(q[0] + 0.012), q[1] - 0.05, 0x3a3440, 3); Rect(X(q[0]), q[1] + 0.17, X(q[0] + 0.05), q[1] + 0.2, 0xe9c03f, 3); } Rect(X(-0.04), 0.28, X(0.04), 0.39, 0x4a3020, 3); Each((u, v) => { double t = v / 0.28, c = 0.5 + 0.1 * Sin(t * 5 + seed) * (1 - t); return v < 0.28 && Abs(u - (c + (X(0) - 0.5) * t)) < 0.05 * (1.3 - t) * k + 0.004 ? 0xe0c890 : -1; }, 1); for (int i = 0; i < 6; i++) Fir(Next(), Next(0.14, 0.3), Next(0.12, 0.2), 0x24402c, 0x35602f, 3); } break;
                case "Blocks": { int[] c = { 0xb5342e, 0x2f62a8, 0xe9c03f, 0xf2efe8, 0xf2efe8, 0xf2efe8, 0x26262a, 0xc3c6ca }; void Part(double x0, double y0, double x1, double y1, int deep) { bool wide = (x1 - x0) * w > (y1 - y0) * h; double len = wide ? (x1 - x0) * w : (y1 - y0) * h; if (deep > 0 && len > S * 0.24 && Next() < 0.92) { double t = Next(0.3, 0.7); if (wide) { double m = x0 + (x1 - x0) * t; Part(x0, y0, m, y1, deep - 1); Part(m, y0, x1, y1, deep - 1); } else { double m = y0 + (y1 - y0) * t; Part(x0, y0, x1, m, deep - 1); Part(x0, m, x1, y1, deep - 1); } return; } int k = (int)(Next() * 8); Rect(x0, y0, x1, y1, c[k], k < 3 ? 2 : 0); lines.Add(new[] { x0, y0, x1, y1 }); } lines.Clear(); Part(0, 0, 1, 1, 4); double tw = Max(1.0, S * 0.035); foreach (var q in lines) { if (q[0] > 0.001) Rect(q[0] - tw / w / 2, q[1], q[0] + tw / w / 2, q[3], 0x1c1a1a, 1); if (q[1] > 0.001) Rect(q[0], q[1] - tw / h / 2, q[2], q[1] + tw / h / 2, 0x1c1a1a, 1); } } break;
                case "Circles": { int[] c = { 0xb5342e, 0xe9c03f, 0x2f62a8, 0x5c9440, 0xdb7a2b, 0x7a4b9a, 0xf2efe8, 0x26262a, 0x2f8f8c, 0xe59aa8, 0xa9d3df }; int nx = Max(1, (int)Round(w / Max(6, S / 3))), ny = Max(1, (int)Round(h / Max(6, S / 3))); for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) { Rect(i / (double)nx, j / (double)ny, (i + 1) / (double)nx, (j + 1) / (double)ny, c[(int)(Next() * 11)], 0); double r = 0.5 / Max(nx * S / w, ny * S / h); double x = (i + 0.5) / nx, y = (j + 0.5) / ny; for (int k = 0; k < 4; k++) Disc(x, y, r * (0.94 - k * 0.24), c[(int)(Next() * 11)], k); } } break;
                case "Wave":
                    {
                        Each((u, v) => Mix(u, v, v, 0xe6d7b4, 0xefe3c8, 0xd9cfb0)); Each((u, v) => { double t = 0.5 - Abs(u - 0.66) * 1.0; return v < t ? v > t - 0.12 - 0.03 * Sin(u * 60) ? 0xf6f3ea : 0x5a7a9a : -1; }, 1); int n = (int)(w * 2.2);
                        for (int i = 0; i <= n; i++) { double u = i / (double)n; double crest = u < 0.46 ? 0.3 + 0.62 * Pow(Sin(Min(1, u / 0.46) * PI * 0.5 + 0.12) , 2.2) - (u > 0.36 ? (u - 0.36) * 1.6 : 0) : 0.2 + 0.34 * Pow(Max(0, (0.72 - u) / 0.26), 3) + 0.05 * Sin(u * 17 + seed); for (double v = 0; v < crest; v += 0.5 / h) { double d = crest - v; int c = d < 0.045 ? 0xf6f3ea : d < 0.1 && (int)(u * w * 1.4) % 3 == 0 ? 0xf6f3ea : ((int)((v + u * 0.75) * h * 0.55) % 3 == 0) ? 0x7fa8c4 : v < 0.12 ? 0x1c3358 : 0x2c5488; Dot((int)(u * w), (int)(v * h), c, u < 0.5 ? 3 : 2); } }
                        for (int i = 0; i < 9; i++) { double v = 0.9 + i * 0.32, r = 0.11 + 0.02 * (i % 3); double x = 0.45 + Cos(v) * r * S / w * 1.1, y = 0.76 + Sin(v) * r; Disc(x, y, 0.045, 0xf6f3ea, 4); } for (int i = 0; i < 26; i++) Dot((int)((0.42 + Next() * 0.26) * w), (int)((0.5 + Next() * 0.42) * h), 0xf6f3ea, 3); Stamp("1.........1/11.1.1.1.11/.111111111.", 0.72, 0.2, 0.26, "1", new[] { 0xc9a05a }, 3); Rect(0.05, 0.72, 0.05 + Max(0.03, 2.0 / w), 0.95, 0xb5342e, 2);
                    }
                    break;
                case "Retro": { int[][] c = { new[] { 0x241c4a, 0x5a2c7a, 0xc8427a, 0xf08a4a }, new[] { 0x10303a, 0x1f6a70, 0x5fb09a, 0xf2d08a }, new[] { 0x2a1c2c, 0x7a2c3a, 0xd9603a, 0xf6c25a } }; var q = c[L]; Each((u, v) => v > 0.34 ? Mix(u, v, (v - 0.34) / 0.66, q[2], q[1], q[0]) : q[0]); Scatter(w * h / 55, 0.7, 0xf2efe8, 0xffe9a0); double R = 0.33; Each((u, v) => { double d = Sq((u - 0.5) * w / S) + Sq((v - 0.52) * h / S); if (d > R * R || v < 0.34) return -1; double t = (v - 0.52) * h / S / R; return t < 0.3 && (int)((t + 1) * 9) % 3 == 0 ? -1 : Mix(u, v, (t + 1) / 2, q[2], q[3], 0xffe9a0); }, 1); Each((u, v) => { double t = 0.34 + 0.14 * Peak(u, 3, 1) * Min(1, Abs(u - 0.5) * 4); return v < t && v > 0.34 ? Tint(q[0], 0.8) : -1; }, 1); { int n = Max(2, Min(7, (int)(0.34 * h / 2.6))); for (int i = 0; i < n; i++) { double y = 0.34 * Pow(1 - i / (double)n, 1.5) - 1.0 / h; if (y > 0) Rect(0, y, 1, y + 1.0 / h, q[2], 1); } int m = Max(3, Min(9, w / 9)); for (int i = -m; i <= m; i++) Stroke(0.5 + i * 0.5 / m * 0.62, 0.335, 0.5 + i * 0.5 / m * 1.9, 0, 0.004, q[2], 1); } foreach (double x in new[] { 0.12, 0.88 }) { Stroke(x, 0.1, x + (x < 0.5 ? 0.03 : -0.03), 0.62, 0.028, 0x140e20, 3); double tx = x + (x < 0.5 ? 0.03 : -0.03); for (int i = 0; i < 7; i++) { double v = i * 0.52 - 0.05, r = 0.17; for (double t = 0; t <= 1; t += 0.04) { int X = (int)(tx * w + Cos(v) * r * t * S), Y = (int)(0.62 * h + (Sin(v) * r * t - 0.13 * t * t + 0.05 * t) * S); Dot(X, Y, 0x140e20, 3); Dot(X, Y - 1, 0x140e20, 3); } } } } break;
                case "Space": { Each((u, v) => { double q = Hill(u + v * 0.6, 2.2, 1) * Hill(v - u * 0.4, 2.6, 4) * 2.4; return Mix(u, v, q, 0x0c0e20, 0x161a38, 0x3a2458, 0x6a3a7a); }); Scatter(w * h / 16, 0, 0xf2efe8, 0xffe9a0); double r = 0.24; int[] base0 = { 0xc98a4b, 0x3f8aa8, 0xb5534a }; double cx = 0.42, cy = 0.5; int pc = base0[L]; Each((u, v) => { double x = (u - cx) * w / S / r, y = (v - cy) * h / S / r; if (x * x + y * y > 1) return -1; double q = Sin(y * 7 + Sin(x * 3 + seed) * 0.7); int c = q > 0.4 ? Tint(pc, 1.25) : q < -0.4 ? Tint(pc, 0.78) : pc; return x - y > 0.75 ? Tint(c, 0.6) : c; }, 2); Each((u, v) => { double x = (u - cx) * w / S / r, y = (v - cy) * h / S / r, X = x * 0.94 + y * 0.34, Y = -x * 0.34 + y * 0.94, d = Sqrt(X * X + Y * Y * 11); if (d < 1.35 || d > 1.95 || x * x + y * y < 1 && Y > 0) return -1; return d < 1.55 ? 0xe6d7b4 : d < 1.65 ? 0x6a5a4a : 0xc9a05a; }, 3); Disc(0.82, 0.76, 0.085, 0xc3c6ca, 2); Disc(0.84, 0.74, 0.03, 0x8d9096, 2); Disc(0.8, 0.8, 0.02, 0x8d9096, 2); Disc(0.12, 0.84, 0.05, 0x5c9440, 2); Disc(0.14, 0.85, 0.02, 0x2f62a8, 2); Stamp(".1../111./1c1./111./2.2./.3..", 0.78, 0.18, Min(0.12, 0.13 * S / w), "1c23", new[] { 0xf2efe8, 0x6fa9c4, 0xb5342e, 0xffb347 }, 3); } break;
                case "Map": { Each((u, v) => { double e = Min(Min(u * w, (1 - u) * w), Min(v * h, (1 - v) * h)); return e < 1.2 + Hill(u + v, 9, 1) * S * 0.03 ? 0xa8804a : Mix(u, v, Hill(u, 5, 2) * Hill(v, 4, 3) * 2, 0xd9bd82, 0xe6d0a0, 0xefdeb4); }); Each((u, v) => { double a = Hill(u, 2.6, 5) + Hill(v, 2.9, 6) - 0.12 - 1.5 * (Sq(u - 0.45) + Sq(v - 0.5)); return a > 1.02 ? (a < 1.07 ? 0x7a5a34 : Hill(u * 2, 5, 7) + Hill(v * 2, 5, 8) > 1.32 ? 0x86985a : 0xb9b070) : -1; }, 1); double px = 0.14, py = 0.2; double tx = Next(0.6, 0.8), ty = Next(0.55, 0.78); int m = (int)(S * 1.1); for (int i = 0; i <= m; i++) { double t = i / (double)m, x = px + (tx - px) * t + 0.09 * Sin(t * 8 + seed), y = py + (ty - py) * t + 0.07 * Sin(t * 6); if (i % 4 < 2 && i < m - 2) Dot((int)(x * w), (int)(y * h), 0x8f2a26, 2); if (i == m) { tx = x; ty = y; } } Stamp("1...1/.1.1./..1../.1.1./1...1", tx, ty - 0.05, Max(0.09 * S / w, 5.0 / w), "1", new[] { 0xb5342e }, 3); for (int i = 0; i < 4; i++) { double x = 0.38 + i * 0.07, y = 0.42 + 0.05 * (i % 2); Stamp("..1../.121./12221", x, y, Max(0.08 * S / w, 4.0 / w), "12", new[] { 0x5a4028, 0xb09060 }, 2); } Stamp("...1.../...1.../..121../1122211/..121../...1.../...1...", 0.84, 0.12, Max(0.15 * S / w, 7.0 / w), "12", new[] { 0x5a4028, 0xb5342e }, 2); Stamp("...1..../..11..../..111.../2222222./.22222..", 0.2, 0.7, Max(0.16 * S / w, 6.0 / w), "12", new[] { 0xf6f0dc, 0x6a452b }, 2); } break;
                case "Mushrooms": { Each((u, v) => Mix(u, v, v + 0.25 * Hill(u, 4, 1) - 0.1, 0x24402c, 0x3f6a3a, 0x7a9a5a, 0xc3d08a)); for (int i = 0; i < 5; i++) { double x = Next(); Rect(x, 0.2, x + Next(0.03, 0.07), 1, i % 2 == 0 ? 0x3a4a34 : 0x4a5a3e, 0); } int n = Max(3, (int)Round(w / S * 3.2)); for (int i = 0; i < n; i++) { double x = (i + 0.5) / n + Next(-0.04, 0.04), r = Next(0.12, 0.21), y = Next(0.32, 0.6); int c = i % 4 == 3 ? 0xc98a4b : 0xc8322a; Each((u, v) => { double q = Abs(u - x) * w / S; return v < y && v > 0.05 && q < r * (0.24 + 0.1 * (1 - v / y)) ? (u > x + r * 0.08 * S / w ? 0xd3cbb8 : 0xf2ecdc) : -1; }, 2); Each((u, v) => { double a = (u - x) * w / S / r, d = (v - y) * h / S / r; return d > -0.12 && d < 0.02 && Abs(a) < 0.86 ? 0xe6d7b4 : d >= 0 && a * a + d * d * 1.7 < 1 ? (a > 0.5 ? Tint(c, 0.78) : c) : -1; }, 3); if (c == 0xc8322a) for (int j = 0; j < 7; j++) { double v = 0.3 + j * 0.42, q = j % 2 == 0 ? 0.7 : 0.38; Disc(x + Cos(v) * q * r * S / w, y + Sin(v) * q * 0.72 * r * S / h, r * 0.11, 0xf6f3ea, 4); } } for (int i = 0; i < w * 1.4; i++) { double x = Next(); Stroke(x, 0, x + Next(-0.03, 0.03), Next(0.06, 0.2), 0.008, i % 3 == 0 ? 0x86ad58 : i % 3 == 1 ? 0x5c9440 : 0x35602f, 4); } } break;
                case "Sakura": { Each((u, v) => Mix(u, v, v, L == 0 ? new[] { 0xf6ece0, 0xeef0ec, 0xcfe0e8 } : L == 1 ? new[] { 0x3a4a6a, 0x24305a } : new[] { 0xf2e2b8, 0xe9cf9a })); Disc(0.68, 0.66, 0.24, L == 1 ? 0xf6f0d0 : L == 2 ? 0xc8322a : 0xf2c8c0, 0); int br = 0x4a3028; double x0 = 0, y0 = 0.24; var tips = new List<double[]>(); for (int i = 1; i <= 7; i++) { double x = i / 7.0 * 0.92, y = 0.24 + 0.4 * Pow(i / 7.0, 0.8) + 0.05 * Sin(i * 2.3 + seed); Stroke(x0, y0, x, y, 0.06 * (1.2 - i / 8.0), br, 2); if (i > 1) { double s = i % 2 == 0 ? 1 : -1, ex = x + Next(0.05, 0.16), ey = y + s * Next(0.12, 0.26); Stroke(x, y, ex, ey, 0.02, br, 2); tips.Add(new[] { ex, ey }); tips.Add(new[] { (x + ex) / 2, (y + ey) / 2 }); } tips.Add(new[] { x, y }); x0 = x; y0 = y; } foreach (var q in tips) for (int j = 0; j < 2; j++) Flower(q[0] + Next(-0.05, 0.05), q[1] + Next(-0.06, 0.06), Next(0.045, 0.075), j == 0 ? 0xf0b0c0 : 0xf8d4dc, 0xc25576, 3); for (int i = 0; i < 9; i++) Dot((int)(Next() * w), (int)(Next() * 0.5 * h), 0xf0b0c0, 1); } break;
                case "Koi": { Each((u, v) => Mix(u, v, 0.5 + 0.3 * Sin(u * 7 + v * 5 + seed) * Sin(v * 9), 0x1c5a5c, 0x2f7a78, 0x4a9a90)); foreach (var q in new[] { new[] { 0.3, 0.7, 0.3 }, new[] { 0.72, 0.3, 0.26 } }) for (int i = 1; i < 4; i++) Ring(q[0], q[1], q[2] * i / 3, 0.004, 0x7fc0b4, 0); void Fish(double x, double y, double turn, int c1, int c2) { double len = 0.44 * S; for (double t = 0; t <= 1; t += 0.5 / len) { double bend = turn + Sin(t * 3.2) * 0.55, X = x * w - Cos(bend) * len * (t - 0.4), Y = y * h - Sin(bend) * len * (t - 0.4), r = len * (t < 0.72 ? 0.13 * Sqrt(Max(0, Sin(Min(1, t / 0.72 * 0.93 + 0.07) * PI))) + 0.012 : 0.03 + (t - 0.72) * 0.36); for (double s = -r; s <= r; s += 0.5) { double px2 = X - Sin(bend) * s, py2 = Y + Cos(bend) * s; bool patch = Sin(t * 13 + seed + c2 % 7) + Sin(s / len * 22 + t * 6) > 0.55; Dot((int)px2, (int)py2, t > 0.72 ? ((int)(s * 1.5) % 2 == 0 ? c1 : Tint(c1, 0.86)) : patch ? c2 : c1, 2); } if (Abs(t - 0.24) < 0.03) foreach (int s in new[] { -1, 1 }) for (double q = 0; q < len * 0.17; q += 0.5) Dot((int)(X - Sin(bend) * s * (r + q) - Cos(bend) * q * 0.6), (int)(Y + Cos(bend) * s * (r + q) - Sin(bend) * q * 0.6), Tint(c1, 0.86), 2); if (Abs(t - 0.07) < 0.5 / len) foreach (int s in new[] { -1, 1 }) Dot((int)(X - Sin(bend) * s * r * 0.7), (int)(Y + Cos(bend) * s * r * 0.7), 0x1c1a1a, 3); } } Fish(0.36, 0.62, 0.6, 0xf4f0e6, 0xd8482a); Fish(0.64, 0.38, 3.7, L == 0 ? 0xe9a83a : 0xf4f0e6, L == 0 ? 0xf4f0e6 : 0x26262a); foreach (var q in new[] { new[] { 0.86, 0.82, 0.12 }, new[] { 0.1, 0.16, 0.1 }, new[] { 0.95, 0.62, 0.07 } }) { Disc(q[0], q[1], q[2], 0x5c9440, 3); Stroke(q[0], q[1], q[0] + q[2] * 0.9 * S / w, q[1] + 0.02, 0.012, 0x35602f, 3); } Flower(0.84, 0.86, 0.06, 0xf0b0c0, 0xe9c03f, 4); } break;
                case "Ship": { double s = 0.27; Each((u, v) => Mix(u, v, (v - s) / (1 - s), L == 1 ? new[] { 0x8a90a0, 0x5a6478, 0x3a4258 } : new[] { 0xf6e6c4, 0xd9dcd0, 0x8fb8d0 })); for (int i = 0; i < 5; i++) { double x = Next(), y = Next(0.62, 0.95); int c = L == 1 ? 0x757d90 : 0xf6f4ea; Disc(x, y, 0.08, c, 0, 0.5); Disc(x + 0.08, y + 0.01, 0.06, c, 0, 0.5); } double k = S / w; Stamp("..........r............../..........4....r........./..........4....4.....r..../.......hhhhhh..4.....4..../......hhhhhhhhhhhhh..4..../......hhhhhhhhhhhhhhhhhhh./.......hhhhhh.hhhhhhhhhhhh/..........4..hhhhhhh.hhhhh/....hhhhhhhhhh.4..hhhhhhh./...hhhhhhhhhhhhhhhhh..4..../..hhhhhhhhhhhhhhhhhhhhhhhh./...hhhhhhhhhhhhhhhhhhhhhhhh/....hhhhhhhhhhhhhhhhhhhhh../..........4....4......4..../1.........4....4......411../11..11111111111111111111111/.1111y1y1y1y1y1y1y1y11111./..1111111111111111111111../...222222222222222222222...", 0.5, s - 0.07, Min(0.72, 0.82 * k), "14hr2y", new[] { 0x7a4a2c, 0x4a3020, 0xf2ead6, 0xb5342e, 0x4a2c1c, 0xe9c03f }, 3, seed % 2 == 0); Each((u, v) => { double t = s - 0.03 + 0.035 * Sin(u * 14 + seed); return v < t ? (v > t - 0.03 ? 0xd3e8ee : Mix(u, v, v / t + 0.2 * Sin(u * 24 + v * 40), 0x16344f, 0x24587a, 0x3f7f9c)) : -1; }, 4); for (int i = 0; i < 4; i++) Stamp("1...1/.1.1./..1..", Next(0.05, 0.95), Next(0.6, 0.9), 0.05, "1", new[] { 0x4a4a50 }, 1); } break;
                case "Balloons": { Each((u, v) => Mix(u, v, v, 0xf6e2c0, 0xcfe2ea, 0x7fb4dc)); Each((u, v) => { double t = 0.3 + 0.12 * Hill(u, 1.7, 1), t2 = 0.14 + 0.14 * Hill(u, 1.9, 4); return v < t2 ? Mix(u, v, v / t2, 0x3f7a3a, 0x6fa04e) : v < t ? Mix(u, v, (v - t2) / 0.2, 0x7fae6a, 0xa8c88a) : -1; }, 1); int[] c = { 0xb5342e, 0xe9c03f, 0x2f62a8, 0xf2efe8, 0x5c9440, 0xdb7a2b, 0x7a4b9a }; int n = 5; for (int i = 0; i < n; i++) { double r = i == 0 ? 0.19 : Next(0.06, 0.13), x = i == 0 ? 0.34 : 0.55 + (i % 2) * 0.24 + Next(-0.06, 0.06), y = i == 0 ? 0.62 : 0.45 + i * 0.1; int a = c[(i * 2 + seed) % 7], d = c[(i * 2 + seed + 3) % 7]; Each((u, v) => { double X = (u - x) * w / S / r, Y = (v - y) * h / S / r; bool ball = Y > -0.3 ? X * X + Y * Y < 1 : Y > -1.15 && Abs(X) < 0.95 + (Y + 0.3) * 0.75; if (ball) { double q = X / Sqrt(Max(0.05, 1 - Min(0.95, Y * Y * 0.7))); return (int)Floor((q + 1) * 2.5) % 2 == 0 ? a : d; } return Y > -1.75 && Y < -1.35 && Abs(X) < 0.24 ? 0x7a5232 : Y <= -1.1 && Y > -1.4 && (Abs(Abs(X) - 0.2) < 0.08) ? 0x4a3020 : -1; }, i == 0 ? 3 : 2); } for (int i = 0; i < 5; i++) Fir(Next(), Next(0.14, 0.26), Next(0.08, 0.14), 0x24402c, 0x35602f, 3); } break;
                case "Waterfall": { Each((u, v) => Mix(u, v, v, 0xd8ecd8, 0xc0dfe6, 0x8fc0dc)); Each((u, v) => { double t = 0.78 + 0.1 * Hill(u, 2, 1), q = Abs(u - 0.5) * w / S; return v < t && q > 0.13 + 0.03 * Sin(v * 22) ? Mix(u, v, 0.4 * Hill(u, 7, 2) + 0.5 * Hill(v, 6, 3), 0x3a4a3e, 0x5a6a58, 0x7a8a70) : -1; }, 2); Each((u, v) => { double q = (u - 0.5) * w / S; return v < 0.84 && v > 0.16 && Abs(q) < 0.15 ? ((int)(u * w) * 7 % 5 + (int)(v * h) / 5) % 3 == 0 ? 0xa9d3df : 0xf2f8fa : -1; }, 1); Each((u, v) => v < 0.18 ? Mix(u, v, v * 5 + 0.2 * Sin(u * 30), 0x1f5a6a, 0x4f9aa8, 0xa9d3df) : -1); for (int i = 0; i < 18; i++) Disc(0.5 + Next(-0.2, 0.2) * S / w, 0.17 + Next(-0.03, 0.05), 0.035, 0xf2f8fa, 2); for (int i = 0; i < 26; i++) { double x = Next(); if (Abs(x - 0.5) * w / S < 0.16) continue; Disc(x, Next(0.1, 0.95), Next(0.04, 0.09), i % 3 == 0 ? 0x5c9440 : i % 3 == 1 ? 0x35602f : 0x86ad58, 3); } Each((u, v) => { double a = (u - 0.5) * w / S, d = v * h / S * 0.9, r = Sqrt(a * a + d * d); return r > 0.42 && r < 0.5 && Abs(a) > 0.1 ? new[] { 0xd9605a, 0xe9a04a, 0xe9d45a, 0x6fb06a, 0x5f8fd0 }[Min(4, (int)((0.5 - r) / 0.016))] : -1; }, 0); } break;
                case "Moths": { Each((u, v) => Mix(u, v, 0.5 + 0.2 * Sin(u * 40) * Sin(v * 37), 0xe9dfc8, 0xf2ead6)); int nx = Max(1, (int)Round(w / Max(9.0, S / 2.2))), ny = Max(1, (int)Round(h / Max(8.0, S / 2.2))); int[] c = { 0x2f62a8, 0xdb7a2b, 0xb5342e, 0x5c9440, 0x7a4b9a, 0xe9c03f, 0x2f8f8c, 0xe59aa8 }; for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) { int a = c[(int)(Next() * 8)], d = c[(int)(Next() * 8)]; string s = Next() < 0.5 ? "1.....k.....1/111...k...111/1121..k..1211/11221.k.12211/.1112.k.2111./..1112k2111../..2211k1122../.22121k12122./.2211.k.1122./..22..k..22.." : ".11...k...11./1111..k..1111/12111.k.11121/11111.k.11111/.11112k21111./..1112k2111../.11122k22111./.121.2k2.121./.11...k...11./..1.......1.."; Stamp(s, (i + 0.5) / nx, (j + 0.18) / ny, 0.78 / nx, "12k", new[] { a, d, 0x26262a }, 2); } } break;
                default: { int[][] c = { new[] { 0xf6e6e0, 0xc8322a }, new[] { 0x24365f, 0xe59aa8 }, new[] { 0xe9c03f, 0xb5342e } }; var q = c[L]; Each((u, v) => { double X = (u - 0.5) * w / S * 2.5, Y = (v - 0.46) * h / S * 2.6; double a = X * X + Y * Y - 0.62; double f = a * a * a - X * X * Y * Y * Y; if (f < 0) return ((int)(X * 9 + 50) + (int)(Y * 9 + 50)) % 7 == 0 ? Tint(q[1], 1.2) : X + Y < -0.5 ? Tint(q[1], 0.85) : q[1]; return f < 0.05 ? Tint(q[1], 1.3) : ((int)(Sqrt(X * X + Y * Y) * 5) & 1) == 0 ? q[0] : Tint(q[0], 0.93); }); Each((u, v) => { double X = (u - 0.5) * w / S * 2.5, Y = (v - 0.46) * h / S * 2.6, a = X * X + Y * Y - 0.62; return -1; }); for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) if (px[x, y] == q[1] || px[x, y] == Tint(q[1], 1.2) || px[x, y] == Tint(q[1], 0.85)) up[x, y] = 2; } break;
            }
        }
        readonly List<double[]> lines = new List<double[]>();
    }
}
