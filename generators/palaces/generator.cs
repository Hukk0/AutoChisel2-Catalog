using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class PalaceGenerator : IShapeGenerator
{
    public string Name => "Palace";
    public string DisplayName => Lang.L("Palace, station, department store", "Дворец, вокзал, универмаг");
    public string Description => Lang.L(
        "Grand buildings with every window drawn: a department store with an arcade and a clock, a railway station, a royal palace, a grand hotel, an opera house, a museum with a portico, a parliament with a dome, a town hall with a tower, a château and more. The size is set by the width of one window bay in voxels; bays, storeys, corners, centre, roof and colours are free.",
        "Парадные здания, где прорисовано каждое окно: универмаг с аркадой и часами, вокзал, королевский дворец, гранд-отель, опера, музей с портиком, парламент с куполом, ратуша с башней, замок на Луаре и другие. Размер задаёт ширина одного оконного шага в вокселях; число окон, этажи, углы, центр, крыша и цвета свободны.");

    // id, names, bays along the front, along the side, main storeys, an attic storey; ground floor, order, windows, corners, centre, roof, dormers, colours: walls base trim roof frames glass doors
    static readonly string[] Kinds = {
        "Store|Department store|Универмаг|11 7 2 1|Arcade|Pilasters|Pairs|Pavilion|Clock|Mansard|Round|d6a762 e3e4e2 e9c88c 5a594c 26262a 6f8c9c 5f3d26",
        "Station|Railway station|Вокзал|11 5 1 1|Arcade|Pilasters|Arched|Cupola|Arch|Mansard|None|e3d3ae cfc4ac f2ead6 5c7f78 35424a 7fa0ae 5f3d26",
        "Royal|Royal palace|Королевский дворец|13 6 1 1|Base|Columns|Pediments|None|Gable|Balustrade|None|ecd9a6 d9c9a4 fbf5e6 8a8d94 f2efe8 5f7f95 7a5232",
        "Winter|Winter palace|Зимний дворец|13 6 1 1|Base|Columns|Pediments|Pavilion|Gable|Balustrade|None|7fb8a4 a9cdbf fbf7ea 7fa08c f2efe8 4f6f86 5f3d26",
        "Hotel|Grand hotel|Гранд-отель|11 4 3 0|Shops|None|Balconies|Cupola|Gable|Mansard|Gabled|a9503c e6dccb f2e6d0 46545e f2efe8 6f8c9c 5f3d26",
        "Opera|Opera house|Опера|9 7 1 1|Arcade|Columns|Arched|Cupola|Dome|Hip|None|e6d7b4 d8c49a f7efdc 6fa58f cf9f35 5a6f7c 7d221f",
        "Museum|Museum|Музей|11 5 1 0|Base|Columns|Pediments|None|Portico|Balustrade|None|e6e0d2 d3cbb8 f4f0e6 9aa0a6 5f5a50 6a7c88 5f3d26",
        "Capitol|Parliament|Парламент|13 5 2 0|Base|Pilasters|Pediments|None|Dome|Balustrade|None|efebe0 dcd6c6 fbf8f0 8a8d94 6d747d 5f7f95 5f3d26",
        "TownHall|Town hall|Ратуша|9 4 2 0|Arcade|None|Pairs|Turret|Tower|Steep|Gabled|a4533c c9b18a e6d7b4 4a5a64 f2efe8 6f8c9c 5f3d26",
        "Chateau|Château|Замок на Луаре|9 4 2 0|Base|None|Pairs|Round|Gable|Steep|Gabled|efe6d0 d8cdb2 fbf5e6 46586e f2efe8 6a7c88 5f3d26",
        "Venice|Venetian palace|Венецианский дворец|7 4 2 0|Arcade|None|Pointed|None|None|Crest|None|dba285 e9dcc8 fbf2e2 a4523a f2efe8 4f6f78 5f3d26",
        "University|University|Университет|11 4 2 0|Base|None|Plain|None|Cupola|Hip|Gabled|9c4d3a d8d0c0 f4efe4 5a5f66 fbf7ea 6a8296 24365f",
        "Block|House with shops|Доходный дом|7 4 3 0|Shops|Pilasters|Balconies|Turret|None|Mansard|Gabled|d9c3a0 b9a98c f2e6d0 4a5058 f2efe8 6f8c9c 35602f" };
    static readonly string[] Grounds = { "Auto|As it is|Как есть", "Arcade|Tall arches|Высокие арки", "Base|Rusticated base|Рустованный цоколь", "Shops|Shop windows|Витрины" }, Orders = { "Auto|As it is|Как есть", "None|None|Нет", "Pilasters|Pilasters|Пилястры", "Columns|Columns|Колонны" },
        Panes = { "Auto|As it is|Как есть", "Plain|Plain|Простые", "Pediments|With pediments|С сандриками", "Arched|Round arches|Полукруглые", "Pointed|Pointed arches|Стрельчатые", "Pairs|Two and two|Парные", "Balconies|With balconies|С балконами" }, Corners = { "Auto|As it is|Как есть", "None|None|Нет", "Pavilion|Pavilions|Павильоны", "Cupola|Domed pavilions|Павильоны с куполами", "Round|Round towers|Круглые башни", "Turret|Pointed turrets|Острые башенки" },
        Centres = { "Auto|As it is|Как есть", "None|Nothing|Ничего", "Clock|Clock gable|Фронтон с часами", "Gable|Pediment|Треугольный фронтон", "Portico|Portico with stairs|Портик с лестницей", "Dome|Dome|Купол", "Tower|Clock tower|Башня с часами", "Arch|Great arch|Большая арка", "Cupola|Bell turret|Башенка на крыше" }, Roofs = { "Auto|As it is|Как есть", "Mansard|Mansard|Мансардная", "Hip|Low hipped|Пологая вальмовая", "Steep|Steep|Крутая", "Balustrade|Flat, balustrade and statues|Плоская, балюстрада и статуи", "Crest|Flat, a crest|Плоская, резной гребень" }, Dormers = { "Auto|As it is|Как есть", "None|None|Нет", "Round|Round|Круглые", "Gabled|Gabled|Щипцовые" };

    public ShapeParameter[] Parameters => new[]
    {
        Menu("kind", "Building", "Здание", Kinds), Slider("bay", "Width of a window bay, voxels", "Ширина оконного шага, вокселей", 12, 6, 48), Slider("length", "Bays along the front (0: its own)", "Окон по фасаду (0: своё)", 0, 0, 40), Slider("depth", "Bays along the side (0: its own)", "Окон сбоку (0: своё)", 0, 0, 30), Slider("floors", "Main storeys (0: its own)", "Главных этажей (0: своё)", 0, 0, 12),
        Menu("ground", "Ground floor", "Первый этаж", Grounds), Menu("windows", "Windows", "Окна", Panes), Menu("order", "Between the windows", "Между окнами", Orders), Menu("corner", "Corners", "Углы", Corners), Menu("centre", "Centre", "Центр", Centres), Menu("roof", "Roof", "Крыша", Roofs), Menu("dormers", "Windows in the roof", "Окна в крыше", Dormers),
        Menu("court", "Inside", "Внутри", new[] { "Auto|A courtyard if there is room|Двор, если есть место", "Glass|A court under glass|Двор под стеклом", "Filled|No court|Без двора" }), Check("slabs", "Floors inside", "Перекрытия внутри", false), Menu("around", "Around it", "Вокруг", new[] { "Garden|Pavement and garden|Тротуар и сад", "Square|Paved square|Площадь", "None|Nothing|Ничего" }, 2), Slider("lit", "Lit windows, %", "Светятся окна, %", 12, 0, 100), Check("flags", "Flags", "Флаги", true),
        Menu("stone", "Colour of the walls", "Цвет стен", Paints), Menu("base", "Colour of the ground floor", "Цвет первого этажа", Paints), Menu("trim", "Colour of the ornaments", "Цвет украшений", Paints), Menu("tiles", "Colour of the roof", "Цвет крыши", Paints), Slider("seed", "Variant", "Вариант", 1, 1, 99)
    };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var g = new Pen(); var f = Kinds[a["kind"]].Split('|'); var n = f[3].Split(' '); string Of(string id, string[] list, string own) => a[id] > 0 ? list[a[id]].Split('|')[0] : own; var c = f[11].Split(' '); int Col(string id, int i) { int v = PaintOf(a, id); return v < 0 ? Hex(c[i]) : v; }
        var b = new Grand(g, a["bay"], a["seed"]) { Nx = a["length"] > 0 ? Max(3, a["length"]) : (int)Num(n[0]), Nz = a["depth"] > 0 ? Max(2, a["depth"]) : (int)Num(n[1]), Floors = a["floors"] > 0 ? a["floors"] : (int)Num(n[2]), Attic = n[3] == "1", Ground = Of("ground", Grounds, f[4]), Order = Of("order", Orders, f[5]), Panes = Of("windows", PalaceGenerator.Panes, f[6]), Corner = Of("corner", Corners, f[7]), Centre = Of("centre", Centres, f[8]), Roof = Of("roof", Roofs, f[9]), Dormer = Of("dormers", Dormers, f[10]), Glazed = a["court"] == 1, Filled = a["court"] == 2, Slabs = a.On("slabs"), Around = new[] { "Garden", "Square", "" }[a["around"]], Lit = a["lit"], Flags = a.On("flags") };
        b.Colours(Col("stone", 0), Col("base", 1), Col("trim", 2), Col("tiles", 3), Hex(c[4]), Hex(c[5]), Hex(c[6])); GeneratorTools.CheckVoxelBudget(b.Least()); b.Build(); Join(g.S, Max(1, a["bay"] / 10), 4); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
    }

    /// <summary>A grand building; every size is in voxels, the bay b (one window with the wall beside it) is the measure of all.</summary>
    sealed class Grand
    {
        readonly Pen g; readonly int b, seed; public int Nx, Nz, Floors, Lit; public bool Attic, Glazed, Filled, Slabs, Flags; public string Ground, Order, Panes, Corner, Centre, Roof, Dormer, Around;
        byte A, A2, A3, B, B2, B3, C, C2, R, R2, R3, I, G, G2, Dr, Go, K, W; int L, D, e, pr, X0, X1, Hg, Hm, Ha, E, pw, pb, wing; bool court; const int T = 2;
        public Grand(Pen g, int bay, int seed) { this.g = g; b = bay; this.seed = seed; }
        int Q(double v) => Max(1, (int)Floor(b * v + 0.5));
        public void Colours(int a, int bs, int c, int r, int i, int gl, int d) { A = g.C(a); A2 = g.C(Tint(a, 0.88)); A3 = g.C(Tint(a, 1.07)); B = g.C(bs); B2 = g.C(Tint(bs, 0.84)); B3 = g.C(Tint(bs, 1.05)); C = g.C(c); C2 = g.C(Tint(c, 0.86)); R = g.C(r); R2 = g.C(Tint(r, 0.8)); R3 = g.C(Tint(r, 1.16)); I = g.C(i); G = g.C(gl); G2 = g.C(0xffe2a0); Dr = g.C(d); Go = g.C(0xd9ab3c); K = g.C(0x2a2c30); W = g.C(0xf2efe8); }
        int Rnd(int i, int j) { uint n = (uint)(i * 374761393 + j * 668265263 + seed * 974711); n = (n ^ n >> 13) * 1274126177u; return (int)((n ^ n >> 16) % 100); }
        void Plan() { e = Max(1, b / 6); pr = Max(1, b / 6); L = Nx * b + 2 * e; D = Nz * b + 2 * e; X0 = -L / 2; X1 = X0 + L; Hg = Ground == "Arcade" ? Q(1.5) : Q(1.0); Hm = Q(Order == "Columns" && Floors == 1 ? 1.42 : Panes == "Pediments" ? 1.22 : 1.12); Ha = Attic ? Q(0.66) : 0; E = Hg + Floors * Hm + Ha + Max(1, Q(0.16)); pb = Nx >= 8 ? 2 : 1; pw = pb * b + 2 * e; wing = Max(2 * b, pb * b) + e; court = !Filled && Nz >= 5 && Nx >= 6 && D - 2 * wing >= b; }
        public long Least() { Plan(); return 2L * (L + D) * E * T * 4 / 5 + (long)L * D * 3 / 4; }

        // the four walls of a box as pens: along it x runs 0..length-1, z = 0 is its outer layer, greater z is inside
        Pen Side(int wall, int from, int len, int at) => wall == 0 ? g.At(from, 0, at, 0) : wall == 1 ? g.At(at, 0, from + len - 1, 1) : wall == 2 ? g.At(from + len - 1, 0, at, 2) : g.At(at, 0, from, 3);
        public void Build()
        {
            Plan(); bool pav = Corner == "Pavilion" || Corner == "Cupola"; int mid = Centre == "None" ? 0 : Centre == "Arch" || Centre == "Portico" || Centre == "Gable" || Centre == "Dome" ? Min(Nx - (pav ? 2 * pb : 0), Nx >= 9 ? 3 + (Nx & 1 ^ 1) : 1 + (Nx & 1 ^ 1)) : 1 + (Nx & 1 ^ 1); if (mid < 1) mid = 1;
            // the long walls and the short ones, the court
            Face(Side(0, X0, L, 0), L, Nx, false, true); Face(Side(2, X0, L, D - 1), L, Nx, false, false); Face(Side(1, 0, D, X0), D, Nz, false, false); Face(Side(3, 0, D, X1 - 1), D, Nz, false, false);
            int cx0 = X0 + wing, cx1 = X1 - wing, cz0 = wing, cz1 = D - wing; if (court) { int cl = cx1 - cx0, cd = cz1 - cz0, nx = Max(1, cl / b), nz = Max(1, cd / b); string gr = Ground, or = Order; Ground = "Base"; Order = Order == "None" ? "None" : "Pilasters"; Face(Side(2, cx0, cl, cz0 - 1), cl, nx, true, false); Face(Side(0, cx0, cl, cz1), cl, nx, true, false); Face(Side(3, cz0, cd, cx0 - 1), cd, nz, true, false); Face(Side(1, cz0, cd, cx1), cd, nz, true, false); Ground = gr; Order = or; Yard(cx0, cz0, cx1, cz1); }
            if (Slabs) for (int s = 0; s <= Floors + (Attic ? 1 : 0); s++) { int y = s == 0 ? 0 : Hg + (s - 1) * Hm; byte fl = g.C(s == 0 ? 0xb9b4a8 : 0xb98a5a); for (int x = X0 + T; x < X1 - T; x++) for (int z = T; z < D - T; z++) if (!court || x < cx0 - T || x >= cx1 + T || z < cz0 - T || z >= cz1 + T) g.Set(x, y, z, fl); }
            // the roof as a map of heights
            Roofs(cx0, cz0, cx1, cz1); if (Roof == "Balustrade" || Roof == "Crest") Rim();
            if (Dormer != "None" && (Roof == "Mansard" || Roof == "Hip" || Roof == "Steep")) { for (int i = 0; i < Nx; i++) { if (pav && (i < pb || i >= Nx - pb) || (Corner == "Round" || Corner == "Turret") && (i == 0 || i == Nx - 1) || Abs(i - (Nx - 1) / 2.0) < mid / 2.0 && Centre != "None") continue; if (Nx > 14 && i % 2 == 1) continue; int c = e + (int)Round((i + 0.5) * b); Light(Side(0, X0, L, 0), c, false); Light(Side(2, X0, L, D - 1), L - 1 - c, false); } if (Nz > 4) for (int i = pav ? pb : 1; i < Nz - (pav ? pb : 1); i++) { int c = e + (int)Round((i + 0.5) * b); Light(Side(1, 0, D, X0), D - 1 - c, false); Light(Side(3, 0, D, X1 - 1), c, false); } }
            if (pav) foreach (int sx in new[] { 0, 1 }) foreach (int sz in new[] { 0, 1 }) Pavilion(sx, sz);
            if (Corner == "Round" || Corner == "Turret") foreach (int sx in new[] { 0, 1 }) foreach (int sz in new[] { 0, 1 }) Tower(sx == 0 ? X0 : X1 - 1, sz == 0 ? 0 : D - 1, Corner == "Round" ? Q(0.72) : Q(0.4), Corner == "Round");
            Middle(mid); Yards(mid);
        }

        // ---- a wall with its windows ----
        void Face(Pen f, int len, int n, bool inner, bool front, int storeys = -1)
        {
            double bay = (len - 2.0 * e) / n; int At(double i) => e + (int)Floor(i * bay + 0.5); int doorAt = front ? n / 2 : -1;
            // the ground floor
            int jr = Max(2, b / 5); for (int x = 0; x < len; x++) for (int y = 0; y < Hg; y++) { byte c = b < 8 ? (y % 2 == 1 ? B2 : B) : y % jr == jr - 1 || (x + y / jr % 2 * jr) % (2 * jr) == 0 ? B2 : (x / jr * 3 + y / jr * 5) % 7 == 0 ? B3 : B; f.Set(x, y, 0, c); f.Set(x, y, 1, B2); }
            for (int i = 0; i < n; i++)
            {
                int x0 = At(i), x1 = At(i + 1), cx = (x0 + x1) / 2, w = x1 - x0; if (Ground == "Arcade") Arch(f, x0 + (w - Q(0.6)) / 2, 0, Q(0.6), Q(1.32), i == doorAt || front && n > 6 && (i == doorAt - 2 || i == doorAt + 2));
                else if (Ground == "Shops") Shop(f, x0, x1, i, i == doorAt); else if (i == doorAt && !inner) Arch(f, x0 + (w - Q(0.44)) / 2, 0, Q(0.44), Q(0.82), true); else Pane(f, x0 + (w - Q(0.36)) / 2, Q(0.34), Q(0.36), Q(0.46), "Plain", i, 0, false);
            }
            Band(f, len, Hg - 1, 1, b >= 16 ? 2 : 1, C); int y0 = Hg;
            // the main storeys
            for (int s = 0; s < Floors; s++)
            {
                for (int x = 0; x < len; x++) for (int y = y0; y < y0 + Hm; y++) { f.Set(x, y, 0, x < e || x >= len - e ? (b >= 8 && (y - y0) / Max(1, b / 7) % 2 == 0 ? C : C2) : A); f.Set(x, y, 1, A2); }
                for (int i = 0; i < n; i++)
                {
                    int x0 = At(i), x1 = At(i + 1), w = x1 - x0; int ww = Q(0.42), hh = Q(Order == "Columns" && Floors == 1 ? 0.92 : 0.72), wy = y0 + Q(0.2); bool top = s == Floors - 1; if (Panes == "Pairs" && b >= 10) { int each = Max(2, Q(0.26)), gap = Max(1, b / 10), x = x0 + (w - 2 * each - gap) / 2; Pane(f, x, wy, each, hh, s == 0 ? "Pair" : "Plain", i * 2, s + 1, s == 0); Pane(f, x + each + gap, wy, each, hh, s == 0 ? "Pair" : "Plain", i * 2 + 1, s + 1, s == 0); }
                    else { string kind = Panes == "Balconies" ? ((i + s) % 2 == 0 ? "Balcony" : s == 0 ? "Pediments" : "Plain") : Panes == "Pediments" ? (top && s > 0 ? "Plain" : i % 2 == 0 ? "Pediments" : "Curved") : Panes == "Pairs" ? "Plain" : Panes; Pane(f, x0 + (w - ww) / 2, wy, ww, hh, kind, i, s + 1, s == 0 && Panes != "Balconies"); }
                }
                y0 += Hm; Band(f, len, y0 - 1, 1, 1, s == Floors - 1 && Attic ? C : C2);
            }
            // pilasters or columns through all the main storeys
            if (Order != "None" && Floors > 0) for (int i = 0; i <= n; i++) { int x = Min(len - 1, Max(0, At(i))); if (i == 0) x = e / 2; if (i == n) x = len - 1 - e / 2; if (Order == "Columns" && !inner) Column(f, x, Hg, Hg + Floors * Hm - 1, Max(1, b / 7)); else Pilaster(f, x, Hg, Hg + Floors * Hm - 1, Max(1, b / 7)); }
            if (Attic)
            {
                for (int x = 0; x < len; x++) for (int y = y0; y < y0 + Ha; y++) { f.Set(x, y, 0, A); f.Set(x, y, 1, A2); }
                for (int i = 0; i < n; i++) { int x0 = At(i), x1 = At(i + 1), w = x1 - x0, ww = Q(0.36), hh = Q(0.36); Pane(f, x0 + (w - ww) / 2, y0 + Q(0.16), ww, hh, "Square", i, 7, false); if (i > 0 && b >= 12) { f.Box(x0 - 1, y0 + Q(0.18), -1, x0 + 1, y0 + Q(0.5), 0, C); } }
                y0 += Ha;
            }
            // the main cornice with dentils
            int ch = E - y0; f.Box(0, y0, 0, len, E, T, C); int step = Max(1, b / 12); Band(f, len, E - 1, 1, 1 + step, C); if (ch > 1 || b >= 10) for (int x = 0; x < len; x += 2) f.Box(x, E - 2, -step, x + 1, E - 1, 0, C2); if (b >= 14) Band(f, len, y0 - 1, 1, 1, C2);
        }
        void Band(Pen f, int len, int y, int h, int out1, byte c) => f.Box(-out1, y, -out1, len + out1, y + h, 0, c);
        void Pilaster(Pen f, int x, int y0, int y1, int w) { int a = x - w / 2; f.Box(a, y0, -1, a + w, y1, 0, C); if (b < 10) return; f.Box(a - 1, y0, -1, a + w + 1, y0 + Max(1, b / 12), 0, C2); f.Box(a - 1, y1 - Max(1, b / 8), -1, a + w + 1, y1, 0, C2); if (b >= 16) f.Box(a - 1, y1 - 1, -2, a + w + 1, y1, 0, C); }
        void Column(Pen f, int x, int y0, int y1, int w)
        {
            int r = Max(1, w), a = x - r / 2; if (b >= 14) { double R0 = r * 0.62 + 0.3; int d = (int)Ceiling(R0 * 2); for (int i = -d; i <= d; i++) for (int k = -d; k <= 0; k++) if (Sq(i) + Sq(k + d / 2.0) <= Sq(R0)) f.Box(x + i, y0, k, x + i + 1, y1, k + 1, (i & 1) == 0 ? C : C2); f.Box(x - d / 2 - 1, y0, -d, x + d / 2 + 2, y0 + Max(1, b / 10), 0, C2); f.Box(x - d / 2 - 1, y1 - Max(1, b / 9), -d, x + d / 2 + 2, y1, 0, b >= 20 ? Go : C2); return; }
            f.Box(a, y0, -1 - (b >= 10 ? 1 : 0), a + r, y1, 0, C); f.Box(a - (b >= 10 ? 1 : 0), y0, -1, a + r + (b >= 10 ? 1 : 0), y0 + 1, 0, C2); f.Box(a - (b >= 10 ? 1 : 0), y1 - 1, -1 - (b >= 10 ? 1 : 0), a + r + (b >= 10 ? 1 : 0), y1, 0, C2);
        }
        // a window: its opening is w by h from x, y
        void Pane(Pen f, int x, int y, int w, int h, string kind, int i, int s, bool rail)
        {
            bool round = kind == "Arched", point = kind == "Pointed", lit = Rnd(i * 31 + s * 7, w * 3 + h + i) < Lit; byte gl = lit ? G2 : G; int t = b >= 10 ? 1 : 0; double r = w / 2.0;
            bool In(int px, int py, int grow) { if (px < -grow || px >= w + grow || py < -grow || py >= h + grow) return false; if (!round && !point) return true; double cx = px + 0.5 - r, cy = py + 0.5 - (h - r); if (cy <= 0) return true; return round ? Sqrt(cx * cx + cy * cy) <= r + grow : Abs(cx) + cy * 0.72 <= r * 0.98 + grow; }
            for (int px = -t; px < w + t; px++) for (int py = -t; py < h + t; py++) { if (In(px, py, 0)) { f.Set(x + px, y + py, 0, 0); f.Set(x + px, y + py, 1, gl); } else if (In(px, py, t)) f.Set(x + px, y + py, 0, C); }
            // glazing bars
            if (w >= 5 || w == 3) { for (int py = 0; py < h; py++) { if (w >= 9) { foreach (int px in new[] { w / 3, w - 1 - w / 3 }) if (In(px, py, 0)) f.Set(x + px, y + py, 1, I); } else for (int px = (w - 1) / 2; px <= w / 2; px++) if (In(px, py, 0) && (w & 1) == 1 || w >= 6 && In(px, py, 0)) f.Set(x + px, y + py, 1, I); } }
            if (h >= 6 && w >= 2) { int by = h * 2 / 3; for (int px = 0; px < w; px++) if (In(px, by, 0)) f.Set(x + px, y + by, 1, I); if (h >= 14) for (int px = 0; px < w; px++) if (In(px, h / 3, 0)) f.Set(x + px, y + h / 3, 1, I); }
            if (b < 8) return; int o = b >= 12 ? 1 : 0; f.Box(x - t - o + (t == 0 ? 0 : 0), y - t - (b >= 16 ? 1 : 0), -1, x + w + t + o, y - t + (t == 0 ? 0 : 1), 0, C);
            if (kind == "Pediments" || kind == "Curved" || kind == "Pair") { int py = y + h + t, half = w / 2 + 1 + o; f.Box(x - 1 - o, py, -1, x + w + 1 + o, py + 1, 0, C); if (b >= 12 && kind != "Pair") for (int k = 1; k <= Max(1, b / 8); k++) { int cut = kind == "Pediments" ? k * 2 : (int)Round(k * k * 1.6 / Max(1, b / 12.0)); if (w + 2 + 2 * o - 2 * cut > 0) f.Box(x - 1 - o + cut, py + k, -1, x + w + 1 + o - cut, py + k + 1, 0, k == 1 && kind == "Pediments" ? C2 : C); } }
            if ((round || point) && b >= 10) { int k = b >= 16 ? 2 : 1, m = x + (w - k) / 2; f.Box(m, y + h - (point ? 1 : 0), -1, m + k, y + h + 1 + (point ? 1 : 0), 0, C); }
            if (kind == "Balcony") { int o2 = Max(1, b / 8), y1 = y - t; f.Box(x - 2, y1 - 1, -1 - o2, x + w + 2, y1, 0, C); for (int q = x - 2; q < x + w + 2; q++) { if (b < 12 || (q - x & 1) == 0) f.Box(q, y1, -1 - o2, q + 1, y1 + Max(1, b / 6), -o2, K); f.Set(q, y1 + Max(1, b / 6), -1 - o2, K); } for (int z = -o2; z < 0; z++) foreach (int q in new[] { x - 2, x + w + 1 }) { f.Set(q, y1 + Max(1, b / 6), z, K); if (b < 12 || (z & 1) == 0) f.Box(q, y1, z, q + 1, y1 + Max(1, b / 6), z + 1, K); } }
            else if (rail && b >= 12) { int low = y - t - Max(2, b / 8); for (int q = x - 1; q < x + w + 1; q++) f.Box(q, low, -1, q + 1, y - t, 0, (q - x & 1) == 0 ? C : A2); f.Box(x - 1, y - t - 1, -1, x + w + 1, y - t, 0, C); }
        }
        // a tall arch with glazing bars or a door
        void Arch(Pen f, int x, int y, int w, int h, bool door)
        {
            double r = w / 2.0; int v = Max(1, b / 8); double Far(int px, int py) { double cx = px + 0.5 - r, cy = py + 0.5 - (h - r); return cy <= 0 ? (Abs(cx) < r ? 0 : Abs(cx)) : Sqrt(cx * cx + cy * cy); }
            for (int px = -v; px < w + v; px++) for (int py = 0; py < h + v; py++) { double d = Far(px, py); if (px >= 0 && px < w && d < r + 0.1) { f.Set(x + px, y + py, 0, 0); f.Set(x + px, y + py, 1, G); } else if (d < r + v + 0.1 && py >= h - r - 1) { double an = Atan2(py + 0.5 - (h - r), px + 0.5 - r); f.Set(x + px, y + py, 0, (int)Floor(an / PI * 9 + 40) % 2 == 0 ? C : B3); if (b >= 14) f.Set(x + px, y + py, -1, (int)Floor(an / PI * 9 + 40) % 2 == 0 ? C : B2); } else if (px < 0 || px >= w) { if (b >= 10) f.Set(x + px, y + py, 0, B3); } }
            int dh = door ? Min(h * 11 / 20, Q(0.62)) : 0; bool Hole(int px, int py) => px >= 0 && px < w && py < h && Far(px, py) < r + 0.1; for (int py = 0; py < h; py++) for (int px = 0; px < w; px++) { if (!Hole(px, py)) continue; bool bar = w >= 9 ? px == w / 3 || px == w - 1 - w / 3 : w >= 4 && (px == (w - 1) / 2 || px == w / 2) && ((w & 1) == 1 || w >= 6); if (py < dh) f.Set(x + px, y + py, 1, py == dh - 1 || w >= 6 && (px == w / 2 && (w & 1) == 1) ? K : py > dh / 3 && b >= 12 && px % Max(2, w / 2) > 0 && py < dh - 2 ? G2 : Dr); else if (bar || py == dh && door || py == (int)(h * 0.62) || !door && py == (int)(h * 0.3) || py == 0) f.Set(x + px, y + py, 1, K); }
            int k = b >= 14 ? 2 + (w & 1 ^ 1) - 1 : 1 + (w & 1 ^ 1); k = Max(1, k); f.Box(x + (w - k) / 2, y + h - 1, -1, x + (w - k) / 2 + k, y + h + v, 0, C);
        }
        static readonly int[] Awnings = { 0xb5342e, 0x35602f, 0x24365f, 0xcf9f35, 0x2f8f8c, 0x7a4b9a };
        void Shop(Pen f, int x0, int x1, int i, bool door)
        {
            int y1 = Hg - 2 - Max(1, b / 8), w = x1 - x0, m = Max(1, b / 10); byte aw = g.C(Awnings[(i / 2 + seed) % 6]); f.Box(x0 + m, 1, 0, x1 - m, y1, 1, 0); f.Box(x0 + m, 0, 1, x1 - m, y1, 2, Rnd(i, 77) < 55 ? G2 : G); f.Box(x0 + m, 1, 1, x1 - m, 1 + Max(1, b / 8), 2, Dr); for (int x = x0 + m; x < x1 - m; x += Max(3, b / 3)) f.Box(x, 1, 1, x + 1, y1, 2, K); f.Box(x0 + m, y1 - Max(1, b / 7), 1, x1 - m, y1 - Max(1, b / 7) + 1, 2, K); f.Box(x0, y1, -1, x1, y1 + Max(1, b / 8), 0, Dr);
            if (i % 2 == 0 || b < 9) for (int k = 0; k < Max(2, b / 5); k++) for (int x = x0 + m; x < x1 - m; x++) f.Set(x, y1 - 1 - k / 2, -1 - k, (x - x0) / Max(1, b / 8) % 2 == 0 ? aw : W); if (door || i % 3 == 1) { int dw = Max(2, b / 3), dx = x0 + (w - dw) / 2; f.Box(dx, 0, 0, dx + dw, Hg * 2 / 3, 1, 0); f.Box(dx, 0, 1, dx + dw, Hg * 2 / 3, 2, Dr); if (b >= 10) f.Box(dx + 1, Hg / 5, 1, dx + dw - 1, Hg * 2 / 3 - 1, 2, G2); }
        }

        // ---- roofs ----
        int Height(int d) { switch (Roof) { case "Mansard": { int i1 = Max(2, Q(0.34)), h1 = Q(0.95); return d < i1 ? 1 + (int)(h1 * Pow((d + 0.5) / i1, 0.9)) : h1 + 1 + (int)((d - i1) * 0.36); } case "Hip": return 1 + (int)(d * 0.5); case "Steep": return 1 + (int)Min(d * 1.45, b * 2.1); default: return 0; } }
        byte Tile(int x, int y, int z) => y % Max(2, b / 5) == 0 ? R2 : (x * 7 + z * 11 + y * 5) % 23 == 0 ? R3 : R;
        void Shell(int x0, int z0, int x1, int z1, int y0, Func<int, int, int> high, Func<int, int, int, byte> colour)
        {
            // a skin over a map of heights; nothing where it is 0 or less
            for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) { int h = high(x, z); if (h <= 0) continue; int low = h - 1; foreach (var q in new[] { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } }) low = Min(low, Max(0, high(x + q[0], z + q[1]))); for (int y = low; y < h; y++) g.Set(x, y0 + y, z, colour(x, y, z)); }
        }
        void Roofs(int cx0, int cz0, int cx1, int cz1)
        {
            int Inside(int x, int z) { int d = Min(Min(x - X0, X1 - 1 - x), Min(z, D - 1 - z)); if (d < 0) return -1; if (court) { int q = Max(Max(cx0 - 1 - x, x - cx1), Max(cz0 - 1 - z, z - cz1)); if (q < 0) return -1; d = Min(d, q); } return d; }
            if (Roof == "Balustrade" || Roof == "Crest") { byte gr = g.C(Roof == "Crest" ? 0xc9b89a : 0x9a9c9e); for (int x = X0; x < X1; x++) for (int z = 0; z < D; z++) if (Inside(x, z) >= 0) g.Set(x, E - 1, z, gr);
                // glass lights and vents on the flat roof
                int m = Max(1, (Nx - 2) / 2), sw = Q(0.95), sd = Max(3, Q(0.5)); foreach (int side in court ? new[] { 0, 1 } : new[] { 2 }) for (int i = 0; i < m; i++) { int x = X0 + (int)((i + 0.5) * (L - 2 * b) / m) + b, z = side == 2 ? D / 2 : side == 0 ? wing * 6 / 10 : D - wing * 6 / 10; if (Centre != "None" && side != 1 && Abs(x - (X0 + X1) / 2) < Q(2.4)) continue; if ((i & 1) == 1) { int v = Max(1, Q(0.16)); g.Box(x, E, z, x + v, E + Max(1, Q(0.2)), z + v, g.C(0x7c8084)); continue; } for (int k = 0; k < sd; k++) for (int q = 0; q < sw; q++) { int hh = Min(k, sd - 1 - k) / 2 + 1; bool rim = k == 0 || k == sd - 1 || q == 0 || q == sw - 1 || q % Max(3, b / 4) == 0; g.Box(x - sw / 2 + q, E, z - sd / 2 + k, x - sw / 2 + q + 1, E + hh, z - sd / 2 + k + 1, rim ? K : G); } } return; }
            Shell(X0, 0, X1, D, E, (x, z) => { int d = Inside(x, z); return d < 0 ? 0 : Height(d); }, Tile);
            // a dark ridge line and chimneys
            int n = Max(1, Nx / 5); for (int i = 0; i < n; i++) foreach (int side in new[] { 0, 1 }) { int x = X0 + (int)((i + 0.5) * L / n) + Q(0.3), z = side == 0 ? (court ? wing * 6 / 10 : D / 3) : (court ? D - wing * 6 / 10 : D - D / 3), w = Q(0.3), d = Q(0.22), y = E + Height(Max(0, Inside(x, z))); byte br = g.C(0xa8604a); g.Box(x, y - Q(0.4), z, x + w, y + Q(0.45), z + d, br); g.Box(x - 1, y + Q(0.45), z - 1, x + w + 1, y + Q(0.45) + 1, z + d + 1, C2); for (int k = 0; k + 1 < w; k += 2) g.Box(x + k, y + Q(0.45) + 1, z + d / 2, x + k + 1, y + Q(0.45) + 1 + Max(1, b / 8), z + d / 2 + 1, br); }
        }
        // a window in the roof above the middle c of a bay
        void Light(Pen f, int c, bool big)
        {
            int w = Max(3, Q(big ? 0.62 : 0.42)) | 1, h = Q(big ? 0.75 : 0.5), x = c - w / 2, deep = 2; while (deep < b * 2 && Height(deep) < h + 1) deep++; int z0 = Roof == "Mansard" ? 0 : Max(0, Q(0.15)), y = E + (Roof == "Mansard" ? 0 : Height(z0)) ; f.Box(x, y, z0, x + w, y + h, z0 + deep, C); bool lit = Rnd(c, 55) < Lit;
            if (Dormer == "Round") { double r = w / 2.0; for (int i = -1; i <= w; i++) for (int j = 0; j <= w / 2 + 1; j++) { double d = Sqrt(Sq(i + 0.5 - r) + Sq(j + 0.5)); if (d < r + 1) f.Box(x + i, y + h + j, z0 - (d > r - 0.5 ? 1 : 0), x + i + 1, y + h + j + 1, z0 + deep, d > r - 0.2 ? R2 : C); } double q = Max(0.8, r - 1); int m = y + h - (int)(r / 2); for (int i = 0; i < w; i++) for (int j = -w; j <= w; j++) if (Sq(i + 0.5 - r) + Sq(j) < q * q) f.Set(x + i, m + j, z0, lit ? G2 : G); if (w >= 7) { f.Box(x + w / 2, m - (int)q, z0, x + w / 2 + 1, m + (int)q + 1, z0 + 1, I); f.Box(x + 1, m, z0, x + w - 1, m + 1, z0 + 1, I); } }
            else { for (int j = 0; j <= w / 2 + 1; j++) f.Box(x - 1 + j, y + h + j, z0 - 1, x + w + 1 - j, y + h + j + 1, z0 + deep + j, j == 0 ? C2 : R2); f.Box(x + 1, y + 1, z0, x + w - 1, y + h, z0 + 1, lit ? G2 : G); if (w >= 5) f.Box(x + w / 2, y + 1, z0, x + w / 2 + 1, y + h, z0 + 1, I); if (h >= 5) f.Box(x + 1, y + h * 2 / 3, z0, x + w - 1, y + h * 2 / 3 + 1, z0 + 1, I); }
            f.Box(x - 1, y, z0 - 1, x + w + 1, y + 1, z0, C);
        }
        // a balustrade with statues or vases, or a crest of pointed leaves, round a flat roof
        void Rim()
        {
            for (int w = 0; w < 4; w++) { bool ns = (w & 1) == 0; int len = ns ? L : D; var f = Side(w, ns ? X0 : 0, len, w == 0 ? 0 : w == 1 ? X0 : w == 2 ? D - 1 : X1 - 1); int h = Max(2, Q(0.24)), n = ns ? Nx : Nz; if (Roof == "Crest") { int p = Max(3, b / 3) | 1; for (int x = 0; x < len; x++) { int k = Abs(x % p - p / 2); int t = Max(1, (p / 2 + 1 - k) * 2 - (k == 0 ? 0 : 1)); f.Box(x, E, 0, x + 1, E + t, 1, k == 0 ? C : C2); } continue; } for (int x = 0; x < len; x++) f.Box(x, E, 0, x + 1, E + h - 1, 1, (x & 1) == 0 || b < 8 ? C : (byte)0); f.Box(0, E + h - 1, 0, len, E + h, 1, C); f.Box(0, E, 0, len, E + 1, 1, C); for (int i = 0; i <= n; i++) { int x = Min(len - 2, Max(0, e + i * b - 1)); f.Box(x, E, 0, x + 2, E + h + 1, 2, C); if (b >= 8 && (i & 1) == 0) Figure(f, x, E + h + 1, i); } }
        }
        void Figure(Pen f, int x, int y, int i) { int h = Q(0.42); if (h < 5) { f.Box(x, y, 0, x + 1, y + h, 1, C); return; } if (i % 4 == 0) { f.Box(x, y, 0, x + 2, y + 1, 2, C2); f.Box(x - 1, y + 1, -1, x + 3, y + h / 2, 3, C); f.Box(x, y + h / 2, 0, x + 2, y + h / 2 + 1, 2, C2); return; } f.Box(x, y, 0, x + 2, y + h * 3 / 5, 1, C); f.Box(x - 1, y + h * 2 / 5, 0, x + 3, y + h * 3 / 5, 1, C2); f.Box(x, y + h * 3 / 5, 0, x + 2, y + h * 4 / 5, 1, C); if (i % 3 == 1) f.Box(x + 3, y + h / 3, 0, x + 4, y + h + 1, 1, C2); }

        // ---- corners ----
        void Pavilion(int sx, int sz)
        {
            int x0 = sx == 0 ? X0 - pr : X1 - pw, x1 = sx == 0 ? X0 + pw : X1 + pr, z0 = sz == 0 ? -pr : D - Min(pw, D / 2), z1 = sz == 0 ? Min(pw, D / 2) : D + pr; bool deep = D >= 2 * pw + b; if (!deep) { if (sz == 1) return; z1 = D + pr; } int w = x1 - x0, d = z1 - z0, nw = pb, nd = Max(1, (int)Round((d - 2.0 * e) / b)); g.Box(x0, 0, z0, x1, E, z1, 0);
            void One(int wall, bool whole) { int from = (wall & 1) == 0 ? x0 : z0, len = (wall & 1) == 0 ? w : d; var f = Side(wall, from, len, wall == 0 ? z0 : wall == 1 ? x0 : wall == 2 ? z1 - 1 : x1 - 1); if (whole) { string gr = Ground; if (gr == "Arcade") Ground = "Base2"; Face(f, len, (wall & 1) == 0 ? nw : nd, false, false); if (gr == "Arcade") { double bay = (len - 2.0 * e) / ((wall & 1) == 0 ? nw : nd); for (int i = 0; i < ((wall & 1) == 0 ? nw : nd); i++) { int c = e + (int)((i + 0.5) * bay); Pane(f, c - Q(0.16), Q(0.95), Q(0.32), Q(0.32), "Square", i, 9, false); } } Ground = gr; } else for (int x = 0; x < len; x++) for (int y = 0; y < E; y++) f.Box(x, y, 0, x + 1, y + 1, T, y < Hg ? B : y == E - 1 ? C : A); }
            One(0, sz == 0 || !deep); One(2, sz == 1 || !deep); One(1, sx == 0); One(3, sx == 1);
            int cx = (x0 + x1 - 1) / 2, cz = (z0 + z1 - 1) / 2; if (Corner == "Cupola") { g.Box(x0, E - 1, z0, x1, E, z1, C); int r = Min(w, d) / 2 - 1; g.Box(x0, E, z0, x1, E + b * 5, z1, 0); Dome(cx, cz, E, r, Q(0.3), 0.95, false); return; }
            if (Roof == "Balustrade" || Roof == "Crest") { g.Box(x0, E, z0, x1, E + b * 5, z1, 0); g.Box(x0, E - 1, z0, x1, E, z1, g.C(0x9a9c9e)); int h = Max(2, Q(0.24)); for (int x = x0; x < x1; x++) foreach (int z in new[] { z0, z1 - 1 }) { g.Box(x, E, z, x + 1, E + h - 1, z + 1, (x & 1) == 0 || b < 8 ? C : (byte)0); g.Set(x, E + h - 1, z, C); } for (int z = z0; z < z1; z++) foreach (int x in new[] { x0, x1 - 1 }) { g.Box(x, E, z, x + 1, E + h - 1, z + 1, (z & 1) == 0 || b < 8 ? C : (byte)0); g.Set(x, E + h - 1, z, C); } return; }
            int i1 = Min(Min(w, d) / 2 - Max(1, b / 5), Q(0.72)), h1 = Q(1.9); int High(int x, int z) { int q = Min(Min(x - x0, x1 - 1 - x), Min(z - z0, z1 - 1 - z)); return q < 0 ? 0 : q >= i1 ? h1 : 1 + (int)((h1 - 1) * Pow((q + 0.5) / i1, 1.12)); }
            for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) g.Box(x, E + High(x, z), z, x + 1, E + b * 5, z + 1, 0); // the roof of the wings goes on under this one
            Shell(x0, z0, x1, z1, E, High, Tile); int y1 = E + h1; g.Box(x0 + i1, y1 - 1, z0 + i1, x1 - i1, y1, z1 - i1, R3); g.Box(x0 + i1 - 1, y1 - 1 - Max(1, b / 12), z0 + i1 - 1, x1 - i1 + 1, y1 - 1, z1 - i1 + 1, C2);
            for (int x = x0 + i1; x < x1 - i1; x++) foreach (int z in new[] { z0 + i1, z1 - i1 - 1 }) { if ((x & 1) == 0) g.Set(x, y1, z, K); } for (int z = z0 + i1; z < z1 - i1; z++) foreach (int x in new[] { x0 + i1, x1 - i1 - 1 }) if ((z & 1) == 0) g.Set(x, y1, z, K); int s = Q(0.75); g.Box(cx, y1, cz, cx + 1, y1 + s, cz + 1, K); g.Set(cx, y1 + s, cz, Go); if (b >= 12) g.Box(cx - 1, y1, cz - 1, cx + 2, y1 + 2, cz + 2, R2);
            if (Dormer != "None") { string was = Roof; if (sz == 0 || !deep) Big(Side(0, x0, w, z0), w / 2, i1, h1); if (sz == 1 || !deep) Big(Side(2, x0, w, z1 - 1), w - 1 - w / 2, i1, h1); if (sx == 0) Big(Side(1, z0, d, x0), d / 2, i1, h1); else Big(Side(3, z0, d, x1 - 1), d / 2, i1, h1); }
        }
        // the window in the steep roof of a pavilion
        void Big(Pen f, int c, int i1, int h1)
        {
            int w = Q(0.62) | 1, h = Q(0.55), x = c - w / 2, deep = Max(2, (int)(i1 * 0.75)); f.Box(x - 1, E, 0, x + w + 1, E + h, deep, C); double r = w / 2.0; bool lit = Rnd(c, h1) < Lit; if (Dormer == "Gabled") { for (int j = 0; j <= w / 2 + 1; j++) f.Box(x - 2 + j, E + h + j, -1, x + w + 2 - j, E + h + j + 1, deep + j, j == 0 ? C : R2); f.Box(x + 1, E + 1, 0, x + w - 1, E + h, 1, lit ? G2 : G); f.Box(x + w / 2, E + 1, 0, x + w / 2 + 1, E + h, 1, I); f.Box(x + 1, E + h * 3 / 5, 0, x + w - 1, E + h * 3 / 5 + 1, 1, I); for (int q = x - 2; q < x + w + 2; q++) { f.Set(q, E + Max(1, b / 6), -2, K); if ((q & 1) == 0) f.Box(q, E, -2, q + 1, E + Max(1, b / 6), -1, K); } return; }
            for (int i = -2; i <= w + 1; i++) for (int j = 0; j <= w / 2 + 2; j++) { double d = Sqrt(Sq(i + 0.5 - r) + Sq(j + 0.5)); if (d < r + 2) f.Box(x + i, E + h + j, d > r ? -1 : 0, x + i + 1, E + h + j + 1, deep + 1, d > r + 1 ? R2 : C); } for (int i = -1; i <= w; i++) for (int j = -w; j <= w; j++) { double d = Sqrt(Sq(i + 0.5 - r) + Sq(j)); if (d < r - 0.6) f.Set(x + i, E + h + j, 0, lit ? G2 : G); else if (d < r + 0.5) f.Set(x + i, E + h + j, -1, C2); } if (w >= 7) { f.Box(x + w / 2, E + h - w / 2 + 1, 0, x + w / 2 + 1, E + h + w / 2, 1, I); f.Box(x + 1, E + h, 0, x + w - 1, E + h + 1, 1, I); } f.Box(x - 2, E, -1, x + w + 2, E + 1, 0, C);
        }
        // a dome on a drum
        void Dome(int cx, int cz, int y, int r, int drum, double tall, bool windows)
        {
            for (int x = -r - 1; x <= r + 1; x++) for (int z = -r - 1; z <= r + 1; z++) { double d = Sqrt(x * x + z * z); if (d > r + 0.4 || d < r - 1.6) continue; double an = (Atan2(z, x) / PI + 1) * 12; int k = (int)Floor(an + 0.5) % 2; for (int j = 0; j < drum; j++) g.Set(cx + x, y + j, cz + z, j == drum - 1 || j == 0 ? C : windows && k == 0 && j > drum / 5 && j < drum * 4 / 5 && r > 5 ? G : k == 0 ? A : C); if (d > r - 0.6) { g.Set(cx + x + Sign(x) * (Abs(x) > Abs(z) ? 1 : 0), y + drum - 1, cz + z + Sign(z) * (Abs(z) >= Abs(x) ? 1 : 0), C); } }
            int h = Max(2, (int)(r * tall)); int yd = y + drum; int High(int x, int z) { double d = Sqrt(x * x + z * z) / (r + 0.3); return d >= 1 ? 0 : 1 + (int)(h * Sqrt(1 - d * d)); } Shell(-r - 1, -r - 1, r + 2, r + 2, 0, High, (x, yy, z) => 0); for (int x = -r - 1; x <= r + 1; x++) for (int z = -r - 1; z <= r + 1; z++) { int hh = High(x, z); if (hh <= 0) continue; int low = Min(hh - 1, Min(Min(High(x + 1, z), High(x - 1, z)), Min(High(x, z + 1), High(x, z - 1)))); double an = (Atan2(z, x) / PI + 1) * 6; bool rib = r > 5 && Abs(an - Round(an)) < 0.9 / Max(1.5, Sqrt(x * x + z * z)) * 1.4; for (int j = low; j < hh; j++) g.Set(cx + x, yd + j, cz + z, rib ? R3 : j % Max(3, b / 4) == 0 ? R2 : R); }
            // the lantern
            int lr = Max(1, r / 5), ly = yd + h, lh = Max(2, r / 3); for (int x = -lr; x <= lr; x++) for (int z = -lr; z <= lr; z++) { double d = Sqrt(x * x + z * z); if (d > lr + 0.4) continue; g.Box(cx + x, ly, cz + z, cx + x + 1, ly + lh, cz + z + 1, d > lr - 0.7 && ((x + z) & 1) == 0 || lr < 2 ? C : G); int top = (int)Round((lr + 0.6 - d) * 1.3); g.Box(cx + x, ly + lh, cz + z, cx + x + 1, ly + lh + 1 + top, cz + z + 1, R2); } int py = ly + lh + 1 + (int)Round((lr + 0.6) * 1.3), ph = Max(2, Q(0.3)); g.Box(cx, py, cz, cx + 1, py + ph, cz + 1, Go); g.Set(cx + 1, py + ph - 2, cz, Go); g.Set(cx - 1, py + ph - 2, cz, Go);
        }
        // round towers at the corners, with cones; the small ones hang on the upper storeys
        void Tower(int cx, int cz, int r, bool down)
        {
            int y0 = down ? 0 : Hg + Q(0.1), top = E + Q(down ? 0.5 : 0.25), cone = Q(down ? 2.0 : 1.4); for (int x = -r - 1; x <= r + 1; x++) for (int z = -r - 1; z <= r + 1; z++)
                {
                    double d = Sqrt(x * x + z * z); if (d > r + 1.4) continue; if (!down && d <= r + 0.4) { int k = (int)Round((r + 0.4 - d) * 1.2); g.Box(cx + x, y0 - k - 1 < Hg - r ? Hg - r : y0 - Min(k, r) - 1 + 0, cz + z, cx + x + 1, y0, cz + z + 1, C2); }
                    if (d <= r + 0.4 && d > r - 1.8) { double an = Atan2(z, x) / PI * 4 + 8; int side = (int)Round(an) % 8; bool mid = Abs(an - Round(an)) < 0.9 / r * 1.0 + 0.05; for (int y = y0; y < top; y++) { int s = y < Hg ? -1 : (y - Hg) % Hm; bool pane = mid && (y >= Hg ? s > Hm / 4 && s < Hm * 3 / 4 && y < E : y > Q(0.35) && y < Q(0.75)) && d > r - 0.7; g.Set(cx + x, y, cz + z, pane ? G : y < Hg ? (y % Max(2, b / 5) == 0 ? B2 : B) : A); } }
                    if (d > r - 0.6) { g.Set(cx + x, top - 1, cz + z, C); if (down || b >= 10) g.Set(cx + x, Hg - 1, cz + z, down ? C : (byte)g.Get(cx + x, Hg - 1, cz + z)); for (int s = 1; s <= Floors; s++) if (d <= r + 1.4) g.Set(cx + x, Hg + s * Hm - 1, cz + z, C2); }
                }
            int High(int x, int z) { double d = Sqrt(x * x + z * z); return d > r + 1.4 ? 0 : 1 + (int)(cone * Pow(1 - d / (r + 1.5), 1.08)); } for (int x = -r - 2; x <= r + 2; x++) for (int z = -r - 2; z <= r + 2; z++) { int hh = High(x, z); if (hh <= 0) continue; int low = Min(hh - 1, Min(Min(High(x + 1, z), High(x - 1, z)), Min(High(x, z + 1), High(x, z - 1)))); for (int j = low; j < hh; j++) g.Set(cx + x, top + j, cz + z, Tile(x + 40, j, z + 40)); }
            int py = top + cone; g.Box(cx, py, cz, cx + 1, py + Max(2, Q(0.25)), cz + 1, Go); if (Flags && down) Flag(cx, py + Max(2, Q(0.25)), cz, 1);
        }
        void Flag(int x, int y, int z, int dir) { int h = Max(3, Q(0.7)), w = Max(3, Q(0.6)), fh = Max(2, Q(0.34)); g.Box(x, y, z, x + 1, y + h, z + 1, K); byte c = g.C(new[] { 0xb5342e, 0x24365f, 0x35602f, 0xe9c03f }[seed % 4]); for (int i = 1; i <= w; i++) for (int j = 0; j < fh; j++) g.Set(x + dir * i, y + h - fh + j + (i % 4 == 2 ? 1 : 0), z, fh >= 3 && j >= fh / 3 && j < fh - fh / 3 ? Go : c); }

        // ---- the centre ----
        void Middle(int mid)
        {
            if (Centre == "None") return; int w = mid * b + 2 * e, x0 = X0 + (L - w) / 2, x1 = x0 + w, cx = (x0 + x1 - 1) / 2; bool wide = w % 2 == 0; int z0 = -pr;
            if (Centre != "Cupola" && Centre != "Clock" && Centre != "Portico") { g.Box(x0, 0, z0, x1, E, pr + T, 0); Face(Side(0, x0, w, z0), w, mid, false, true); foreach (int x in new[] { x0, x1 - T }) for (int y = 0; y < E; y++) g.Box(x, y, z0 + 1, x + T, y + 1, T, y < Hg ? B : y == E - 1 ? C : A); if (Roof == "Balustrade" || Roof == "Crest") g.Box(x0, E - 1, z0, x1, E, pr + T, g.C(0x9a9c9e)); else g.Box(x0, E - 1, z0, x1, E, 0, C); }
            var f = Side(0, x0, w, z0); int half = w / 2;
            if (Centre == "Clock") { ClockGable(Side(0, x0, w, 0), w, false); ClockGable(Side(2, x0, w, D - 1), w, false); }
            else if (Centre == "Gable") { Pediment(f, w, E, Q(0.5), true); if (Roof == "Mansard" || Roof == "Steep") { } if (Flags) Flag(cx, E + (int)(w / 2 * 0.42) - 1, z0 + 1, 1); }
            else if (Centre == "Portico" || Centre == "Dome")
            {
                if (Centre == "Dome") { int r = Max(4, Min(Min(w / 2, D / 2 - 1), Q(2.0))), cz = court ? Min(wing / 2 + b / 2, D / 2) : D / 2; if (court) cz = Max(cz, r); int by = E + (Roof == "Balustrade" || Roof == "Crest" ? 0 : Min(Q(0.7), Height(Min(cz, wing / 2)))); g.Box(cx - r - 1, E - 1, cz - r - 1, cx + r + 2, by + 1, cz + r + 2, A); g.Box(cx - r - 2, by, cz - r - 2, cx + r + 3, by + 1, cz + r + 3, C); Dome(cx, cz, by + 1, r, Q(1.0), 1.12, true); }
                Portico(x0, w, mid, cx);
            }
            else if (Centre == "Tower") ClockTower(cx, w);
            else if (Centre == "Arch")
            {
                // a great arched window through all storeys with a clock over it
                int aw = w - 2 * Max(2, Q(0.34)), ah = E - Q(0.45), ax = (w - aw) / 2; double r = aw / 2.0; for (int x = 0; x < w; x++) for (int y = 0; y < E + Q(0.9); y++) { double dx = x + 0.5 - w / 2.0; if (y >= E && y > E + Q(0.9) - Sq(dx / (w / 2.0)) * Q(0.9)) continue; f.Box(x, y, 0, x + 1, y + 1, T, y % Max(2, b / 5) == 0 && y < Hg ? B2 : y < Hg ? B : A); double cy = y - (ah - r), d = cy > 0 ? Sqrt(dx * dx + cy * cy) : Abs(dx); if (d < r && y < ah) { f.Set(x, y, 0, 0); bool bar = ((int)Floor(dx + 1000) % Max(3, b / 3) == 0) || y % Max(4, b / 2) == 0 || cy > 0 && Abs(d - r * 0.6) < 0.6; f.Set(x, y, 1, y < Q(0.6) && Abs(dx) < aw * 0.42 && (int)Floor(dx + 1000) % Q(0.7) > 1 ? Dr : bar ? I : G); } else if (d < r + Max(1, b / 8) && y >= ah - r) f.Box(x, y, -1, x + 1, y + 1, 0, C); }
                for (int x = 0; x < w; x++) { int y = E + (int)(Q(0.9) - Sq((x + 0.5 - w / 2.0) / (w / 2.0)) * Q(0.9)); f.Box(x, y - 1, -2, x + 1, y + 1, T + 1, C); g.Box(x0 + x, E - 1, z0 + T, x0 + x + 1, y, Min(D / 2, 2 * b), 0); g.Box(x0 + x, y - 1, z0 + T, x0 + x + 1, y, Min(D / 2, 2 * b), R); } Clock(f, w / 2, E + Q(0.18), Max(2, Q(0.34)), -1); if (Flags) { Flag(x0, E + 1, z0, 1); Flag(x1 - 1, E + 1, z0, 1); }
            }
            else if (Centre == "Cupola") { int r = Max(2, Q(0.62)), cz = court ? wing / 2 : D / 2, y = E + (Roof == "Balustrade" || Roof == "Crest" ? 0 : Height(Min(cz, wing / 2)) - 1); g.Box(cx - r, E, cz - r, cx + r + 1, y + Q(0.7), cz + r + 1, 0); g.Box(cx - r, y - Q(0.5), cz - r, cx + r + 1, y + Q(0.5), cz + r + 1, C); for (int k = 0; k < 4; k++) Clock(Side(k, (k & 1) == 0 ? cx - r : cz - r, 2 * r + 1, k == 0 ? cz - r : k == 1 ? cx - r : k == 2 ? cz + r : cx + r), r, y - Q(0.1), Max(1, r - 1), 0); int y1 = y + Q(0.5); g.Box(cx - r - 1, y1, cz - r - 1, cx + r + 2, y1 + 1, cz + r + 2, C2); int r2 = Max(1, r - 1), bh = Q(0.8); foreach (int x in new[] { cx - r2, cx + r2 }) foreach (int z in new[] { cz - r2, cz + r2 }) g.Box(x, y1 + 1, z, x + 1, y1 + 1 + bh, z + 1, C); g.Box(cx, y1 + bh / 2, cz, cx + 1, y1 + 1 + bh, cz + 1, Go); g.Box(cx - r2, y1 + bh, cz - r2, cx + r2 + 1, y1 + 1 + bh, cz + r2 + 1, C); Dome(cx, cz, y1 + 1 + bh, r2 + 1, 1, 1.1, false); }
        }
        void Pediment(Pen f, int w, int y, int deep, bool ornament)
        {
            for (int j = 0; j <= (int)(w / 2 * 0.42) + 1; j++) { int cut = (int)(j / 0.42); if (w - 2 * cut < 1) break; f.Box(cut, y + j, 0, w - cut, y + j + 1, 1, A); f.Box(cut - 1, y + j, -1, cut + 2, y + j + 1, deep, C); f.Box(w - cut - 2, y + j, -1, w - cut + 1, y + j + 1, deep, C); f.Box(cut, y + j, 1, w - cut, y + j + 1, deep, j == 0 ? C : A2); } f.Box(-1, y, -1, w + 1, y + 1, deep, C);
            if (!ornament || b < 8) return; int m = w / 2, r = Max(1, Q(0.16)); for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) if (i * i + j * j <= r * r + 1) f.Set(m + i, y + 1 + r + j, -1, i * i + j * j <= (r - 1) * (r - 1) ? Go : C); for (int i = r + 2; i < w / 2 - Q(0.6); i++) if (i % 2 == 0) { f.Set(m + i, y + 1 + (i / 2) % 2, -1, C); f.Set(m - i, y + 1 + (i / 2) % 2, -1, C); }
        }
        void Clock(Pen f, int c, int y, int r, int z) { for (int i = -r - 1; i <= r + 1; i++) for (int j = -r - 1; j <= r + 1; j++) { double d = Sqrt(i * i + j * j); if (d <= r + 0.4) f.Set(c + i, y + r + j, z, d > r - 0.6 && r >= 2 ? Go : W); } for (int k = 0; k <= Max(1, r - 1); k++) { f.Set(c, y + r + k, z, K); if (k <= r / 2) f.Set(c + k, y + r, z, K); } }
        // the clock in a gable with volutes and a golden crown
        void ClockGable(Pen f, int w, bool small)
        {
            int cw = Q(1.0) | 1, x = (w - cw) / 2, r = Max(2, Q(0.32)), h = Q(1.15), deep = Q(0.5); f.Box(x, E - 1, 0, x + cw, E + h, deep, A); f.Box(x, E - 1, -1, x + Max(1, b / 8), E + h, 0, C); f.Box(x + cw - Max(1, b / 8), E - 1, -1, x + cw, E + h, 0, C); double R0 = cw / 2.0 + 1; for (int i = -1; i <= cw; i++) for (int j = 0; j <= R0 * 0.8; j++) { double d = Sqrt(Sq(i + 0.5 - cw / 2.0) + Sq(j / 0.75)); if (d < R0) f.Box(x + i, E + h + j, -1, x + i + 1, E + h + j + 1, deep, d > R0 - 1.5 ? C : R); } Clock(f, x + cw / 2, E + h / 2 - r + Max(0, b / 10), r, -1);
            for (int k = 0; k < Q(0.55); k++) { int hh = (int)(h * 0.75 * Sq(1 - k / (double)Q(0.55))) + 1; f.Box(x - 1 - k, E, 0, x - k, E + hh, 2, k % 3 == 2 ? C2 : C); f.Box(x + cw + k, E, 0, x + cw + k + 1, E + hh, 2, k % 3 == 2 ? C2 : C); } int cy = E + h + (int)(R0 * 0.8), m = x + cw / 2, cr = Max(1, Q(0.16)); f.Box(m - cr, cy, 0, m + cr + 1, cy + 1, 2 * cr + 1, Go); for (int i = -cr; i <= cr; i++) if ((i + cr) % 2 == 0) { f.Box(m + i, cy + 1, 0, m + i + 1, cy + 1 + Max(1, cr), 1, Go); f.Box(m + i, cy + 1, 2 * cr, m + i + 1, cy + 1 + Max(1, cr), 2 * cr + 1, Go); }
        }
        // free columns before the middle, stairs, a triangular pediment
        void Portico(int x0, int w, int mid, int cx)
        {
            int deep = Q(0.95), step = Hg / 2, top = E; g.Box(x0, 0, -pr, x0 + w, 1, 0, B); var f = Side(0, x0, w, -deep - pr); int st = Hg - 1; g.Box(x0, 0, -deep - pr, x0 + w, st, -pr, B); g.Box(x0 - 1, st - 1, -deep - pr - 1, x0 + w + 1, st, -pr, C); int run = Hg; for (int k = 0; k < run; k++) { int y = st - 1 - (int)((k + 1.0) * st / run); g.Box(x0 + e, 0, -deep - pr - 1 - k, x0 + w - e, Max(1, y + 1), -deep - pr - k, (k & 1) == 0 ? C : C2); } foreach (int x in new[] { x0 - 1, x0 + w - e }) g.Box(x, 0, -deep - pr - run, x + e + 1, Max(2, st / 2), -deep - pr, B);
            int n = Max(4, mid * 2) & ~1; double gap = (w - 2.0 * e) / (n - 1), r = Max(0.9, b * 0.13); int yc = top - Max(2, Q(0.24)); for (int i = 0; i < n; i++) { int c = e + (int)Round(i * gap); c = Min(w - 1 - (int)r, Max((int)r, c)); int R1 = (int)Ceiling(r); for (int a = -R1; a <= R1; a++) for (int k = -R1; k <= R1; k++) if (Sq(a) + Sq(k) <= Sq(r + 0.15)) f.Box(c + a, st, R1 + k, c + a + 1, yc, R1 + k + 1, b >= 14 && (a & 1) == 1 ? C2 : C); f.Box(c - R1, st, 0, c + R1 + 1, st + Max(1, b / 12), 2 * R1 + 1, C2); f.Box(c - R1, yc - Max(1, b / 10), 0, c + R1 + 1, yc, 2 * R1 + 1, C2); }
            f.Box(0, yc, 0, w, top, deep + pr, A); f.Box(-1, top - 1, -1, w + 1, top, deep + pr, C); f.Box(0, yc, -1, w, yc + 1, 0, C); Pediment(f, w, top, deep + Q(0.4), true); if (Flags && Centre == "Portico") Flag(cx, top + (int)(w / 2 * 0.42) - 1, -deep - pr + 1, 1);
        }
        void ClockTower(int cx, int w)
        {
            int r = Max(3, Q(0.85)), z0 = -pr - 1, x0 = cx - r, s = 2 * r + 1, top = E + Q(2.3); g.Box(x0, 0, z0, x0 + s, top, z0 + s, 0); for (int k = 0; k < 4; k++)
            {
                var f = Side(k, (k & 1) == 0 ? x0 : z0, s, k == 0 ? z0 : k == 1 ? x0 : k == 2 ? z0 + s - 1 : x0 + s - 1); int q = Max(1, b / 7); for (int x = 0; x < s; x++) for (int y = 0; y < top; y++) f.Box(x, y, 0, x + 1, y + 1, T, x < q || x >= s - q ? (y / Max(1, b / 7) % 2 == 0 ? C : C2) : y < Hg ? (y % Max(2, b / 5) == 0 ? B2 : B) : A);
                if (k == 0) Arch(f, (s - Q(0.8)) / 2, 0, Q(0.8), Min(Hg - 2, Q(1.1)), true); for (int i = 0; i < Floors; i++) Pane(f, (s - Q(0.42)) / 2, Hg + i * Hm + Q(0.2), Q(0.42), Q(0.7), "Arched", i, k, false); int y1 = E + Q(0.25); foreach (int x in new[] { s / 2 - Q(0.3) - 1, s / 2 + 1 }) Pane(f, x + (Q(0.3) > 2 ? 0 : 0), y1, Q(0.3), Q(0.75), "Arched", x, 20 + k, false); Clock(f, s / 2, E + Q(1.25), Min(r - 1, Q(0.5)), -1); foreach (int y in new[] { Hg - 1, E - 1, E + Q(1.15), top - 1 }) f.Box(-1, y, -1, s + 1, y + 1, 0, C);
            }
            int t2 = Q(0.5); g.Box(x0 - 1, top, z0 - 1, x0 + s + 1, top + 1, z0 + s + 1, C2); foreach (int x in new[] { x0 - 1, x0 + s }) foreach (int z in new[] { z0 - 1, z0 + s }) { g.Box(x, top, z, x + 1, top + t2, z + 1, C); g.Set(x, top + t2, z, Go); } int cone = Q(2.4); int High(int x, int z) { int d = Min(Min(x - x0, x0 + s - 1 - x), Min(z - z0, z0 + s - 1 - z)); return d < 0 ? 0 : 1 + (int)(cone * Pow((d + 0.5) / (r + 0.5), 1.15)); } Shell(x0, z0, x0 + s, z0 + s, top + 1, High, Tile); int py = top + cone; g.Box(cx, py, z0 + r, cx + 1, py + Q(0.4), z0 + r + 1, Go); if (Flags) Flag(cx, py + Q(0.4), z0 + r, 1);
        }

        // ---- the court and the ground ----
        void Yard(int x0, int z0, int x1, int z1)
        {
            byte p1 = g.C(0xc9c2b2), p2 = g.C(0xb3ab9a), gr = g.C(0x6a9a4a); for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) { bool lawn = !Glazed && Around != "Square" && Min(x - x0, x1 - 1 - x) > b / 2 && Min(z - z0, z1 - 1 - z) > b / 2 && Abs(x - (x0 + x1) / 2) > b / 5 && Abs(z - (z0 + z1) / 2) > b / 5; g.Set(x, 0, z, lawn ? gr : ((x / Max(2, b / 4) + z / Max(2, b / 4)) & 1) == 0 ? p1 : p2); }
            if (Glazed) { int w = z1 - z0, y = Hg + Floors * Hm / 2; bool along = x1 - x0 >= w; int n = along ? z1 - z0 : x1 - x0; for (int i = 0; i < n; i++) { int h = y + (int)(Min(i, n - 1 - i) * 0.55); if (along) for (int x = x0; x < x1; x++) g.Set(x, h, z0 + i, x % Max(3, b / 3) == 0 || i % Max(4, b / 2) == 0 ? K : G); else for (int z = z0; z < z1; z++) g.Set(x0 + i, h, z, z % Max(3, b / 3) == 0 || i % Max(4, b / 2) == 0 ? K : G); } return; }
            int cx = (x0 + x1) / 2, cz = (z0 + z1) / 2, r = Max(2, Q(0.4)); byte wa = g.C(0x8fd0e6); for (int x = -r; x <= r; x++) for (int z = -r; z <= r; z++) { double d = Sqrt(x * x + z * z); if (d <= r + 0.3) { g.Box(cx + x, 1, cz + z, cx + x + 1, d > r - 0.8 ? 3 : 2, cz + z + 1, d > r - 0.8 ? C : wa); } } g.Box(cx, 1, cz, cx + 1, 2 + Q(0.4), cz + 1, C); g.Box(cx - 1, 2 + Q(0.25), cz - 1, cx + 2, 3 + Q(0.25), cz + 2, C); g.Set(cx, 2 + Q(0.4), cz, wa);
        }
        void Yards(int mid)
        {
            if (Around == "") return; int m = Q(Around == "Garden" ? 1.5 : 1.1), far = Centre == "Portico" || Centre == "Dome" ? Q(0.95) + pr + Hg + Q(0.6) : m; far = Max(far, m); int x0 = X0 - m, x1 = X1 + m, z0 = -far, z1 = D + m; byte p1 = g.C(0xc9c2b2), p2 = g.C(0xb3ab9a), kerb = g.C(0x8d8d88), gr = g.C(0x6a9a4a), hed = g.C(0x3f7036), hed2 = g.C(0x4f8442); int cs = Max(2, b / 4);
            for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) { bool edge = x == x0 || x == x1 - 1 || z == z0 || z == z1 - 1; if (x >= X0 + 1 && x < X1 - 1 && z >= 1 && z < D - 1) { if (g.Get(x, 0, z) == 0 && Slabs) continue; g.Set(x, -1, z, p2); continue; } g.Set(x, -1, z, edge ? kerb : (((x + 4000) / cs + (z + 4000) / cs) & 1) == 0 ? p1 : p2); }
            if (Around != "Garden") { for (int i = 0; i < Max(2, Nx / 2); i++) { int x = X0 + (int)((i + 0.5) * L / Max(2, Nx / 2)); Lantern(x, z0 + 2); } return; }
            // lawns with hedges and small trees along the front and the sides, a way to the door
            int way = Max(Q(0.8), (Centre == "Portico" || Centre == "Dome" ? mid * b + 2 * e : 0) / 2 + 2), lo = Max(pr + 3, Q(0.5)); void Bed(int bx0, int bz0, int bx1, int bz1) { if (bx1 - bx0 < 4 || bz1 - bz0 < 3) return; g.Box(bx0, 0, bz0, bx1, 1, bz1, gr); int hh = Max(1, b / 8) + 1; for (int x = bx0; x < bx1; x++) for (int z = bz0; z < bz1; z++) if (x == bx0 || x == bx1 - 1 || z == bz0 || z == bz1 - 1) g.Box(x, 0, z, x + 1, hh, z + 1, ((x + z) & 1) == 0 ? hed : hed2); bool lng = bx1 - bx0 > bz1 - bz0; int len = lng ? bx1 - bx0 : bz1 - bz0, n = Max(1, len / Max(6, (int)(b * 1.4))); for (int i = 0; i < n; i++) { int at = (int)((i + 0.5) * len / n), tx = lng ? bx0 + at : (bx0 + bx1) / 2, tz = lng ? (bz0 + bz1) / 2 : bz0 + at; Tree(tx, tz); } }
            int cx = (X0 + X1) / 2; Bed(x0 + 2, z0 + 2, cx - way, -lo); Bed(cx + way, z0 + 2, x1 - 2, -lo); Bed(x0 + 2, D + lo, x1 - 2, z1 - 2); Bed(x0 + 2, Q(0.4), X0 - lo, D - Q(0.4)); Bed(X1 + lo, Q(0.4), x1 - 2, D - Q(0.4)); Lantern(cx - way + 1, z0 + 2); Lantern(cx + way - 2, z0 + 2);
        }
        void Tree(int x, int z) { int h = Q(0.45), r = Max(1, Q(0.26)); byte l1 = g.C(0x4f8a3e), l2 = g.C(0x3d7034); g.Box(x, 1, z, x + 1, 1 + h, z + 1, g.C(0x6b4a2e)); for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) for (int k = -r; k <= r; k++) if (i * i + j * j + k * k <= r * r + 1) g.Set(x + i, 1 + h + r + j, z + k, (i * 3 + j * 5 + k * 7 & 3) == 0 ? l2 : l1); }
        void Lantern(int x, int z) { int h = Q(0.6); g.Box(x, 0, z, x + 1, h, z + 1, K); g.Set(x, h, z, G2); g.Set(x, h + 1, z, K); if (b >= 12) { g.Set(x, h + 1, z, G2); g.Set(x, h + 2, z, K); } }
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
    static double Sq(double v) => v * v;
    // ---- round and slanted shapes ----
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
    static readonly string[] Floors = { "None|None|Нет", "Board|Board|Доска", "Round|Round plinth|Круглая подставка", "Plinth|Stone plinth|Каменный постамент", "Grass|Grass|Трава", "Rug|Rug|Коврик", "Tiles|Tiles|Плитка" };
    static int Hex(string s) => int.Parse(s, System.Globalization.NumberStyles.HexNumber);
    static double Num(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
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
}
