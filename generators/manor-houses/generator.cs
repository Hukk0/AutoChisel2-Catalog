using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ManorHouseGenerator : IShapeGenerator
{
    public string Name => "Manor House";
    public string DisplayName => Lang.L("Manor house, villa, château", "Особняк, вилла, шато");
    public string Description => Lang.L(
        "Houses in nine styles with towers, bay windows, terraces, dormers and a conservatory, hollow, with floors and stairs inside. Sizes are in blocks of the full-size house; the scale makes a doll's house or a table model of it. A full-size house needs a higher \"Max voxels\" in the settings.",
        "Дома в девяти стилях: башни, эркеры, террасы, слуховые окна, зимний сад; внутри этажи и лестницы. Размеры — в блоках дома в полный рост, масштаб делает из него кукольный дом или макет на стол. Для полного роста поднимите «Макс. вокселей» в настройках.");

    static readonly string[] Styles = {
        "Chateau|Château (light plaster, white corners, shingles)|Шато (светлая штукатурка, белые углы, гонт)", "Timber|Half-timbered|Фахверк", "Gothic|Gothic manor (grey stone)|Готический особняк (серый камень)",
        "Brick|English brick house|Английский кирпичный", "Villa|Mediterranean villa|Средиземноморская вилла", "Dark|Dark mansion|Мрачный особняк",
        "Chalet|Alpine chalet|Альпийское шале", "Nordic|Nordic painted boards|Северный дощатый", "Fairy|Fairy-tale palace|Сказочный дворец" };
    static readonly string[] Scales = { "Full|Full size (walk inside)|В полный рост (можно войти)", "Half|Half size 1:2|Половина 1:2", "Table|Table model 1:4|Макет на стол 1:4" };
    static readonly string[] Plans = { "T|With a front gable|С выступом посередине", "Plain|Plain|Прямоугольный", "L|L-shaped|Углом (Г)", "U|U-shaped with a court|С двором (П)", "Cross|Cross-shaped|Крестом" };
    static readonly string[] Roofs = { "Auto|Auto|Авто", "Gable|Gable|Двускатная", "Hip|Hipped|Вальмовая", "HalfHip|Half-hipped|Полувальмовая", "Mansard|Mansard|Мансардная" };
    static readonly string[] Pitches = { "Auto|Auto|Авто", "Low|Low|Пологая", "Normal|Normal|Обычная", "Steep|Steep|Крутая" };
    static readonly string[] Covers = { "Auto|Auto|Авто", "Shingles|Shingles|Гонт", "Pantiles|Wavy tiles|Волнистая черепица", "Slate|Smooth slate|Гладкий сланец", "Thatch|Thatch|Солома" };
    static readonly string[] Towers = { "Diamond|Square, turned to the corner|Квадратная, углом вперёд", "Round|Round|Круглая", "Octagon|Eight-sided|Восьмигранная", "Square|Square|Квадратная", "None|None|Нет" };
    static readonly string[] Tops = { "Auto|Auto|Авто", "Spire|Pointed roof|Острая крыша", "Dome|Dome|Купол", "Battlements|Battlements|Зубцы" };
    static readonly string[] Places = { "Right|Right corner|Справа", "Left|Left corner|Слева", "Both|Both corners|С двух сторон" };
    static readonly string[] Bays = { "Round|Round with a terrace|Круглый с террасой", "Facet|Three-sided with a terrace|Гранёный с террасой", "None|None|Нет" };
    static readonly string[] Doors = { "Steps|Steps with a canopy|Крыльцо с козырьком", "Portico|Columns and a balcony|Колонны с балконом", "Terrace|Terrace with a balustrade|Терраса с балюстрадой", "Veranda|Wooden veranda|Деревянная веранда" };
    static readonly string[] Shapes = { "Auto|Auto|Авто", "Rect|Rectangular|Прямоугольные", "Arch|Round-arched|Арочные", "Pointed|Pointed|Стрельчатые" };
    static readonly string[] Dorms = { "Auto|Auto|Авто", "Gable|Gabled|С фронтоном", "Round|Round-topped|С круглым верхом", "Shed|Sloping|Наклонные", "None|None|Нет" };
    static readonly string[] Finishes = { "Auto|Auto|Авто", "Plaster|Plaster|Штукатурка", "Stone|Cut stone|Тёсаный камень", "Brick|Brick|Кирпич", "Timber|Timber frame|Фахверк", "Logs|Logs|Брёвна", "Boards|Upright boards|Вертикальные доски" };
    static readonly string[] Colours = { "Auto|Auto|Авто", "White|White|Белый", "Cream|Cream|Кремовый", "Sand|Sand|Песочный", "Ochre|Ochre|Охра", "Pink|Rose|Розовый", "Red|Brick red|Кирпично-красный", "Green|Green|Зелёный", "Blue|Blue|Синий", "Grey|Grey|Серый", "Dark|Dark grey|Тёмно-серый", "Black|Black|Чёрный", "Brown|Brown|Коричневый", "Terracotta|Terracotta|Терракотовый" };
    static readonly int[] ColourRgb = { 0, 0xe6e3da, 0xdccfae, 0xb9a78c, 0xc79a4f, 0xcf9d8c, 0x8d4634, 0x4e6a45, 0x41628f, 0x8d8c86, 0x4d5056, 0x2c2c30, 0x5d402b, 0xb4633b };
    static readonly string[] Insides = { "Floors|Floors and stairs|Этажи и лестницы", "Rooms|Rooms with panelling|Комнаты с панелями", "Shell|Empty shell|Пустая коробка" };
    static readonly string[] Lights = { "Day|Clear glass|Прозрачные", "Lit|Lit windows|Светятся", "Open|No glass|Без стёкол" };

    public ShapeParameter[] Parameters => new[] {
        Menu("style", "Style", "Стиль", Styles), Menu("scale", "Scale", "Масштаб", Scales, 1), Menu("plan", "Plan", "План", Plans),
        Slider("width", "Width, blocks", "Ширина, блоков", 13, 8, 36), Slider("depth", "Depth, blocks", "Глубина, блоков", 8, 6, 16),
        Slider("floors", "Floors under the roof", "Этажей под крышей", 2, 1, 5), Slider("storey", "Storey height, blocks", "Высота этажа, блоков", 4, 3, 6), Slider("plinth", "Plinth height, blocks", "Высота цоколя, блоков", 1, 0, 3),
        Menu("roof", "Roof", "Крыша", Roofs), Menu("pitch", "Roof slope", "Уклон крыши", Pitches), Menu("cover", "Roof covering", "Покрытие крыши", Covers),
        Menu("tower", "Tower", "Башня", Towers), Menu("place", "Tower stands", "Место башни", Places), Slider("towerwidth", "Tower width, blocks", "Ширина башни, блоков", 4, 3, 9), Slider("towerup", "Tower floors above the walls", "Этажей башни выше стен", 2, 0, 5), Menu("towertop", "Tower top", "Верх башни", Tops),
        Menu("bay", "Bay window", "Эркер", Bays), Menu("door", "Entrance", "Вход", Doors), Check("balcony", "Balcony over the entrance", "Балкон над входом", true), Check("conservatory", "Conservatory at the side", "Зимний сад сбоку", true),
        Menu("windows", "Windows", "Окна", Shapes), Check("shutters", "Shutters", "Ставни", false), Menu("glass", "Glass", "Стёкла", Lights), Menu("dormers", "Dormers in the roof", "Слуховые окна", Dorms), Slider("chimneys", "Chimneys", "Дымовых труб", 2, 0, 4),
        Menu("finish", "Walls", "Стены", Finishes), Menu("wall", "Wall colour", "Цвет стен", Colours), Menu("trim", "Trim colour", "Цвет отделки", Colours), Menu("rooftop", "Roof colour", "Цвет крыши", Colours),
        Menu("inside", "Inside", "Внутри", Insides) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new House(new Args(p, Parameters)).Build();

    // A window or a door in a wall. Shape: 0 straight top, 1 round arch, 2 pointed, 3 circle. Kind: 0 window, 1 door, 2 open passage, 3 glass door.
    sealed class Open { public double C, W; public int Y0, Y1, Shape, Kind; public bool Shut; }
    // A wall: a runs along it (0..L), d goes in from its surface. In0, In1: an inner corner of the house at that end.
    sealed class Face { public Pen G; public int L, Turn; public bool In0, In1, Edge = true; public double Slim = 1; public readonly List<Open> O = new List<Open>(); public double[][] Posts; public double Nx, Nz, Cx, Cz; }
    sealed class Rect { public int X0, Z0, X1, Z1, Axis; public bool Cut; }     // roof over a wing, in voxels; Cut: its far end dies in the main roof
    sealed class Round { public double X, Z, R, Turn; public int N, To, Up, CornerX, CornerZ, Side; public Face[] F; }   // tower or bay: N sides, 0 = round

    sealed class House
    {
        readonly Args a; readonly Pen g = new Pen();
        double u; int B, P, H, F, T, W, D, X0, X1, Eave, Ov, Verge, Tv;
        int style, finish, shape, cover, roofShape, pitch; bool quoins, shutters;
        byte wall, wall2, joint, trim, frame, glass, door, door2, plinth, plinth2, shut, shut2, roof, roof2, ridge, floor, floor2, inner, wains, ceil, iron, gold; byte[] wood;
        readonly List<int[]> cells = new List<int[]>(); readonly List<Rect> roofs = new List<Rect>(); readonly List<Face> faces = new List<Face>();
        readonly List<Round> rounds = new List<Round>(); readonly List<int[]> busy = new List<int[]>();
        int[] prof; bool[] lip; int[] course;
        int rx, rz, nx, nz; int[] top, along, at; bool[] verge;
        Face front; Open entry; int doorX, doorZ;

        public House(Args a) { this.a = a; }
        int U(double v) => Max(1, (int)Round(v * u));

        public GeneratedShape Build()
        {
            u = new[] { 1, 0.5, 0.25 }[a["scale"]]; B = (int)(16 * u);
            Look(); Plan();
            Roof(); Sides(); Openings();
            foreach (var f in faces) Wall(f);
            Floors(); Cover(); Dormers(); Chimneys(); Entrance();
            foreach (var r in rounds) if (r.To > 0) Turret(r); else Bay(r);
            Conservatory();
            Crumbs(g.S);
            GeneratorTools.CheckVoxelBudget(g.S.CountSolid());
            return g.S;
        }

        // ---- style ----
        void Look()
        {
            style = a["style"];
            // walls, trim, window frames, roof, plinth, shutters and doors; finish, window shape, slope, roof shape, covering, white corners
            int[][] s = {
                new[] { 0xb0a295, 0xc9c8bf, 0x8c5d30, 0x5d402b, 0x8f8a80, 0x6b4426, 1, 0, 3, 1, 1, 1 }, new[] { 0xd9ceb4, 0x4a3323, 0x6b4a30, 0x8a4431, 0x8c877c, 0x5d7050, 4, 0, 3, 3, 1, 0 },
                new[] { 0x8d8c86, 0xb1aea3, 0x4a3a30, 0x3f4750, 0x77766f, 0x4a3323, 2, 2, 3, 1, 3, 1 }, new[] { 0x8d4634, 0xd9d4c5, 0xe6e3da, 0x4c5157, 0xa39c8d, 0x2f4a3c, 3, 0, 2, 2, 3, 1 },
                new[] { 0xe2cfa6, 0xc7a677, 0x6f4a2c, 0xb4633b, 0xbba887, 0x4e6a55, 1, 1, 1, 2, 2, 0 }, new[] { 0x53525a, 0x7a7680, 0x2c2322, 0x2a2c33, 0x3f3e45, 0x3a2222, 2, 2, 3, 4, 1, 1 },
                new[] { 0x8a5c36, 0xa87a48, 0xd9d0bb, 0x64574a, 0x918d83, 0x6d3a26, 5, 0, 1, 1, 1, 0 }, new[] { 0x8a3527, 0xe8e4da, 0xe8e4da, 0x4a4844, 0x85827b, 0x33475a, 6, 0, 2, 1, 1, 0 },
                new[] { 0xe9e6de, 0xc9b27a, 0x7a5a38, 0x3f5f93, 0xb9b5a9, 0x3f5f93, 1, 1, 3, 1, 1, 1 } };
            var c = s[style];
            int Rgb(string id, int def) => a[id] == 0 ? def : ColourRgb[a[id]];
            int w = Rgb("wall", c[0]), t = Rgb("trim", c[1]), r = Rgb("rooftop", c[3]);
            finish = a["finish"] == 0 ? c[6] : a["finish"]; shape = a["windows"] == 0 ? c[7] : a["windows"] - 1; pitch = a["pitch"] == 0 ? c[8] : a["pitch"];
            roofShape = a["roof"] == 0 ? c[9] : a["roof"]; cover = a["cover"] == 0 ? c[10] : a["cover"]; quoins = c[11] == 1 && finish != 4 && finish != 5; shutters = a.On("shutters");
            if (cover == 4 && a["rooftop"] == 0) r = 0xb79a5c;
            wall = g.C(w); wall2 = g.C(Tint(w, 0.88)); joint = g.C(finish == 3 ? 0xb7a896 : Tint(w, 0.74)); trim = g.C(t); frame = g.C(c[2]);
            glass = a["glass"] == 1 ? g.C(0xf3cf78) : a["glass"] == 2 ? (byte)0 : g.C(style == 5 ? 0x8fa3ad : 0xb5c3c6);
            door = g.C(c[5]); door2 = g.C(Tint(c[5], 1.2)); shut = door; shut2 = door2; plinth = g.C(c[4]); plinth2 = g.C(Tint(c[4], 1.14));
            roof = g.C(r); roof2 = g.C(Tint(r, 0.84)); ridge = g.C(Tint(r, 1.14));
            floor = g.C(0x94693f); floor2 = g.C(0x7f5833); inner = g.C(0xcfc3ab); wains = g.C(0xe4ddcb); ceil = g.C(0xddd6c6); iron = g.C(0x2f3032); gold = g.C(0xc9a24a);
            wood = g.Wood(finish == 4 && a["trim"] != 0 ? t : style == 1 ? 0x4a3323 : 0x6e4a2d);
            if (finish == 4) trim = wood[0];
        }

        // ---- plan, in blocks ----
        bool In(int x, int z) { foreach (var c in cells) if (x >= c[0] && x < c[2] && z >= c[1] && z < c[3]) return true; return false; }

        void Plan()
        {
            W = a["width"]; D = Min(a["depth"], W); F = a["floors"]; H = a["storey"] * B; T = U(9);
            P = a["plinth"] == 0 ? U(6) : a["plinth"] * B; X0 = -(W / 2); X1 = X0 + W;
            double floorsArea = W * D * (F + 1.0) * B * B * U(4), sides = 2.0 * (W + D) * B * T * (F * H + P) * 0.7;
            if (a["inside"] == 2) floorsArea /= 4; GeneratorTools.CheckVoxelBudget((long)((floorsArea + sides) * 0.6));
            cells.Add(new[] { X0, 0, X1, D });
            int side = a["place"] == 1 ? -1 : 1, plan = a["plan"], len = Max(3, D / 2);    // side: where the wing goes (+x is on the left of the viewer)
            int mid = D * B / 2;
            void Wing(int x0, int x1, int z0, int z1)
            {
                cells.Add(new[] { x0, Min(z0, 0), x1, Max(z1, D) });
                if (z0 < 0) roofs.Add(new Rect { X0 = x0 * B, X1 = x1 * B, Z0 = z0 * B, Z1 = mid, Axis = 1, Cut = true });
                if (z1 > D) roofs.Add(new Rect { X0 = x0 * B, X1 = x1 * B, Z0 = mid, Z1 = z1 * B, Axis = 3, Cut = true });
            }
            roofs.Add(new Rect { X0 = X0 * B, X1 = X1 * B, Z0 = 0, Z1 = D * B, Axis = 0 });
            int tw = Clamp((int)Round(W * 0.36), 4, D); if ((tw & 1) != (W & 1)) tw += tw < D ? 1 : -1;
            int c0 = X0 + (W - tw) / 2;
            if (plan == 0) Wing(c0, c0 + tw, -2, 0);
            if (plan == 4) Wing(c0, c0 + tw, -Max(2, D / 3), D + Max(2, D / 3));
            int lw = Clamp(D * 2 / 3, 4, Max(4, W / 2));
            if (plan == 2) { if (side > 0) Wing(X1 - lw, X1, -len, 0); else Wing(X0, X0 + lw, -len, 0); }
            int uw = Clamp(W * 3 / 10, 3, D);
            if (plan == 3) { Wing(X0, X0 + uw, -len, 0); Wing(X1 - uw, X1, -len, 0); }
        }

        // ---- roof: the height over every column, the highest wing wins, so valleys come by themselves ----
        // Steps of the slope from the eaves up: how wide and how high, the first ones flatter like a bell.
        void Slope(int kind, int size, out int[] h, out bool[] first, out int[] number)
        {
            int[][] full = { new[] { 4, 2 }, new[] { 3, 3 }, new[] { 2, 4 } }, half = { new[] { 2, 1 }, new[] { 2, 2 }, new[] { 1, 2 } }, small = { new[] { 2, 1 }, new[] { 1, 1 }, new[] { 1, 2 } };
            var set = u == 1 ? full : u == 0.5 ? half : small; var list = new List<int[]>();
            bool mansard = kind == 4; int k = Clamp(kind, 1, 3) - 1;
            if (!mansard && k == 2) list.AddRange(u == 1 ? new[] { new[] { 6, 3 }, new[] { 5, 3 }, new[] { 4, 3 }, new[] { 3, 3 } } : u == 0.5 ? new[] { new[] { 3, 2 }, new[] { 2, 1 }, new[] { 2, 2 } } : new[] { new[] { 2, 1 } });
            if (!mansard && k == 1) list.AddRange(u == 1 ? new[] { new[] { 5, 2 }, new[] { 4, 2 } } : new[] { new[] { 2, 1 } });
            if (mansard) { list.AddRange(u == 1 ? new[] { new[] { 5, 2 }, new[] { 3, 3 } } : new[] { new[] { 2, 1 } }); for (int y = 0; y < H * 0.85; y += u == 1 ? 4 : 3) list.Add(new[] { 1, u == 1 ? 4 : 3 }); }
            h = new int[size]; first = new bool[size]; number = new int[size];
            for (int e = 0, i = 0, y = 0; e < size; i++)
            {
                var s = i < list.Count ? list[i] : mansard ? set[0] : set[k]; y += s[1];
                for (int q = 0; q < s[0] && e < size; q++, e++) { h[e] = y; first[e] = q == 0; number[e] = i; }
            }
        }

        void Roof()
        {
            bool mansard = roofShape == 4; Ov = U(style == 6 ? 18 : 9); Verge = roofShape == 1 || roofShape == 3 ? U(style == 6 ? 16 : 8) : Ov;
            Slope(mansard ? 4 : pitch, (Max(W, D) * B) / 2 + Ov + 8, out prof, out lip, out course);
            Tv = Max(U(mansard ? 7 : pitch == 3 ? 9 : pitch == 2 ? 7 : 6), (u == 1 ? pitch == 3 || mansard ? 4 : 3 : 2) + 1); if (cover == 4) Tv += U(4);
            Eave = P + F * H + Tv - prof[Ov];
            int x0 = int.MaxValue, z0 = x0, x1 = int.MinValue, z1 = x1;
            foreach (var c in cells) { x0 = Min(x0, c[0]); z0 = Min(z0, c[1]); x1 = Max(x1, c[2]); z1 = Max(z1, c[3]); }
            int m = Max(Ov, Verge) + 4; rx = x0 * B - m; rz = z0 * B - m; nx = (x1 - x0) * B + 2 * m; nz = (z1 - z0) * B + 2 * m;
            top = new int[nx * nz]; along = new int[nx * nz]; at = new int[nx * nz]; verge = new bool[nx * nz];
            foreach (var r in roofs)
            {
                bool turned = r.Axis != 0; bool hip = roofShape == 2 || mansard; double cut = roofShape == 3 ? (turned ? r.X1 - r.X0 : r.Z1 - r.Z0) * 0.5 * 0.55 : -1;
                int ex0 = r.Axis == 0 ? Verge : Ov, ez0 = r.Axis == 0 ? Ov : r.Axis == 3 ? 0 : Verge, ez1 = r.Axis == 0 ? Ov : r.Axis == 1 ? 0 : Verge;
                for (int x = r.X0 - ex0; x < r.X1 + ex0; x++)
                    for (int z = r.Z0 - ez0; z < r.Z1 + ez1; z++)
                    {
                        int sx = Min(x - (r.X0 - ex0), r.X1 + ex0 - 1 - x), sz = r.Axis == 1 ? z - (r.Z0 - ez0) : r.Axis == 3 ? r.Z1 + ez1 - 1 - z : Min(z - (r.Z0 - ez0), r.Z1 + ez1 - 1 - z);
                        int e = turned ? sx : sz, end = turned ? sz : sx; bool onEnd = false;
                        if (hip && end < e) { e = end; onEnd = true; } else if (cut >= 0 && end + cut < e) { e = (int)(end + cut); onEnd = true; }
                        int i = (x - rx) * nz + z - rz, h = Eave + prof[e];
                        if (h <= top[i]) continue;
                        top[i] = h; at[i] = e; along[i] = turned != onEnd ? z : x; verge[i] = !hip && !onEnd && end < Max(1, U(2));
                    }
            }
        }
        int Top(int x, int z) { x -= rx; z -= rz; return x < 0 || z < 0 || x >= nx || z >= nz ? 0 : top[x * nz + z]; }

        void Cover()
        {
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    int k = i * nz + j, h = top[k]; if (h == 0) continue;
                    int x = i + rx, z = j + rz, e = at[k], s = along[k] + 4096; byte c = roof; int low = h - Tv;
                    bool peak = i > 0 && j > 0 && i < nx - 1 && j < nz - 1 && (h >= top[k - 1] && h >= top[k + 1] && h >= top[k - nz] && h >= top[k + nz]) && (top[k - 1] < h || top[k + 1] < h || top[k - nz] < h || top[k + nz] < h || e >= prof.Length);
                    if (cover == 1 && u > 0.3) { int w = U(6); if (lip[e] && (s + (course[e] & 1) * (w / 2)) % w == 0) { h--; } else if (lip[e] && (course[e] & 1) == 1 && u == 1) c = roof2; }
                    if (cover == 2) { int w = Max(2, U(4)); if (s % w < w / 2) h++; else if (lip[e]) c = roof2; }
                    if (cover == 3 && lip[e] && (course[e] & 1) == 1) c = roof2;
                    if (cover == 4 && lip[e] && course[e] % 5 == 4) c = roof2;
                    if (verge[k] && cover != 4) { c = finish == 4 || style >= 6 && style < 8 ? trim : roof2; low -= U(1); h = Max(h, top[k]); }
                    if (peak && e > Ov) { h = top[k] + U(2); c = ridge; }
                    g.Box(x, low, z, x + 1, h, z + 1, c);
                    // ends of rafters under the eaves
                    if (e < Ov - 1 && !verge[k] && u > 0.3 && (style == 1 || style >= 6) && s % (B / 2) < U(3)) g.Box(x, low - U(3), z, x + 1, low, z + 1, wood[1]);
                }
        }

        // ---- walls ----
        void Sides()
        {
            int x0 = 99, z0 = 99, x1 = -99, z1 = -99; foreach (var c in cells) { x0 = Min(x0, c[0]); z0 = Min(z0, c[1]); x1 = Max(x1, c[2]); z1 = Max(z1, c[3]); }
            void Add(int i, int j, int wx, int wz, int turn, bool in0, bool in1) => faces.Add(new Face { G = g.At(wx * B, 0, wz * B, turn), L = (j - i) * B, Turn = turn, In0 = in0, In1 = in1 });
            for (int z = z0; z < z1; z++)
                foreach (int t in new[] { -1, 1 })
                    for (int i = x0, j; i < x1; i = j + 1)
                    {
                        for (j = i; j < x1 && In(j, z) && !In(j, z + t); j++) { }
                        if (j == i) continue;
                        if (t < 0) Add(i, j, i, z, 0, In(i - 1, z - 1), In(j, z - 1)); else Add(i, j, j, z + 1, 2, In(j, z + 1), In(i - 1, z + 1));
                    }
            for (int x = x0; x < x1; x++)
                foreach (int t in new[] { -1, 1 })
                    for (int i = z0, j; i < z1; i = j + 1)
                    {
                        for (j = i; j < z1 && In(x, j) && !In(x + t, j); j++) { }
                        if (j == i) continue;
                        if (t < 0) Add(i, j, x, j, 1, In(x - 1, j), In(x - 1, i - 1)); else Add(i, j, x + 1, i, 3, In(x + 1, i - 1), In(x + 1, j));
                    }
        }

        /// <summary>Under the roof at a place of a wall.</summary>
        int Under(Face f, int s, int d) { f.G.Where(s, d, out int x, out int z); int h = Top(x, z); return h > 0 ? h - Tv : P + F * H; }

        // Is something else (tower, bay, porch) in front of this place?
        bool Busy(int x, int z, int y)
        {
            foreach (var r in rounds) if (Far(r, x + 0.5, z + 0.5) < U(5) && y < (r.To > 0 ? 9999 : r.Up + U(3))) return true;
            foreach (var b in busy) if (x >= b[0] && z >= b[1] && x < b[2] && z < b[3] && y >= b[4] && y < b[5]) return true;
            return false;
        }
        bool Free(Face f, Open o)
        {
            double m = o.W + U(4);
            foreach (double s in new[] { o.C - m, o.C, o.C + m }) foreach (int y in new[] { o.Y0, o.Y1 }) { f.G.Where((int)Floor(s), -U(4), out int x, out int z); if (Busy(x, z, y)) return false; }
            return true;
        }

        void Openings()
        {
            // the door is in the middle of the front wall nearest to the axis of the house
            double cx = (X0 + X1) * B / 2.0; double best = 1e9;
            foreach (var f in faces) if (f.Turn == 0 && f.L >= 3 * B)
                { f.G.Where(f.L / 2, 0, out int x, out int z); double q = Abs(x - cx) + z * 0.5; if (q < best) { best = q; front = f; doorX = x; doorZ = z; } }
            int side = a["place"] == 1 ? 1 : -1;                 // tower: -x is on the right of the viewer
            if (a["tower"] < 4)
            {
                double r = a["towerwidth"] * B / 2.0; int kind = a["tower"];
                foreach (int s in a["place"] == 2 ? new[] { -1, 1 } : new[] { side })
                {
                    int bx = s < 0 ? X0 : X1 - 1, bz = 99; foreach (var c in cells) if (bx >= c[0] && bx < c[2]) bz = Min(bz, c[1]);
                    double inn = Min(r * 0.35, 1.0 * B);
                    rounds.Add(new Round { X = Round((s < 0 ? X0 : X1) * B - s * inn), Z = Round(bz * B + inn), R = kind == 0 ? r * 0.94 : r, N = kind == 1 ? 0 : kind == 2 ? 8 : 4, Turn = kind == 0 ? PI / 4 : 0, CornerX = (s < 0 ? X0 : X1) * B, CornerZ = bz * B, Side = s, Up = P + (F + a["towerup"]) * H, To = 1 });
                }
            }
            Round bay = null; Face bayFace = null; double bayAt = 0;
            if (a["bay"] < 2)
            {
                double want = cx + (a["place"] == 2 ? 1 : -side) * W * B * 0.31, r = 0; best = 1e9;
                foreach (var f in faces)
                    if (f.Turn == 0 && f.L >= 3.4 * B && (f != front || f.L > 9 * B && a["door"] != 3))
                    { f.G.Where(f.L / 2, 0, out int x, out int z); double c = f == front ? want : x, q = Abs(c - want); if (q < best) { best = q; bayFace = f; bayAt = c; r = Min(2.4 * B, f == front ? f.L * 0.16 : f.L * 0.5 - U(4)); } }
                if (bayFace != null)
                {
                    bayFace.G.Where(0, 0, out int fx, out int fz); double s = Round(bayAt) - fx; s = Clamp(s, r + U(3), bayFace.L - r - U(3));
                    bay = new Round { X = fx + s, Z = fz, R = r, N = a["bay"] == 1 ? 8 : 0, Up = P + H, To = 0 };
                    if (!Busy((int)bay.X, (int)(bay.Z - r), P)) { rounds.Add(bay); bayFace.O.Add(new Open { C = s, W = r - U(10), Y0 = P, Y1 = P + (int)(H * 0.76), Shape = 1 == shape ? 1 : 0, Kind = 2 }); bayAt = s; } else bay = null;
                }
            }
            if (a.On("conservatory"))
            {
                int s = a["place"] == 1 ? -1 : 1; Face f = null; foreach (var q in faces) if (q.Turn == (s < 0 ? 1 : 3) && (f == null || q.L > f.L)) f = q;
                int len = Min(f.L - 2 * U(8), 7 * B), from = f.Turn == 1 ? U(8) : f.L - len - U(8);        // nearer to the back
                glasshouse = f; ghFrom = from; ghLen = len; ghOut = Min(4 * B, 4 * B);
                f.G.Where(from, -1, out int xa, out int za); f.G.Where(from + len - 1, -ghOut, out int xb, out int zb);
                busy.Add(new[] { Min(xa, xb), Min(za, zb), Max(xa, xb) + 1, Max(za, zb) + 1, 0, P + H - U(4) });
                f.O.Add(new Open { C = from + len / 2.0, W = U(12), Y0 = P, Y1 = P + (int)(H * 0.68), Kind = 2 });
            }
            // door and what stands before it
            int dw = U(style == 6 ? 9 : 13), dh = Min(U(44), H - U(12)); entry = new Open { C = front.L / 2.0, W = dw, Y0 = P, Y1 = P + dh, Kind = 1, Shape = shape };
            if (shape == 1) entry.Y1 = Min(entry.Y1 + U(6), P + H - U(8)); front.O.Add(entry);
            int kindDoor = a["door"], pd = kindDoor == 3 ? U(40) : U(36), pw = kindDoor == 1 ? U(36) : kindDoor == 3 ? front.L / 2 : U(22);
            if (kindDoor == 1 || kindDoor == 3) busy.Add(new[] { doorX - pw, doorZ - pd, doorX + pw, doorZ, P + H - U(12), P + H + U(4) });
            foreach (var f in faces)
            {
                double gap = B * (style == 1 || style == 6 ? 2.6 : 2.9), w = Min(U(style == 1 || style == 6 ? 8 : shape == 0 ? 10 : 9), f.L * 0.2);
                int n = Max(1, (int)Floor(f.L / gap)); if (f == front && (n & 1) == 0) n--; if (f.L < 2 * B) n = 0;
                var x = new double[n]; for (int i = 0; i < n; i++) x[i] = Round(f.L * (i + 0.5) / n * 2) / 2; if (n > 0 && f.L % 2 == 0) for (int i = 0; i < n; i++) x[i] = Round(x[i]);
                for (int k = 0; k < F; k++)
                    foreach (double c in x)
                    {
                        int sill = P + k * H + (int)(H * (k == 0 ? 0.19 : 0.20)), head = P + k * H + (int)(H * (style == 1 || style == 6 ? 0.76 : 0.84));
                        var o = new Open { C = c, W = w, Y0 = sill, Y1 = head, Shape = k > 0 && shape == 1 && style != 8 ? 0 : shape, Shut = shutters && 4 * w + U(12) < f.L / (double)n };
                        bool taken = false; foreach (var q in f.O) if (Abs(q.C - c) < q.W + w + U(8) && q.Y1 + U(4) > o.Y0 && q.Y0 < o.Y1) taken = true;
                        if (k == 1 && f == bayFace && bay != null && Abs(c - bayAt) < w + U(8)) { o.C = bayAt; o.Y0 = P + H + U(2); o.Kind = 3; o.Y1 = Max(o.Y1, o.Y0 + U(38)); }
                        else if (k == 1 && f == front && c == x[n / 2] && kindDoor != 3 && (a.On("balcony") || kindDoor == 1)) { o.C = entry.C; o.Y0 = P + H + U(2); o.Kind = 3; }
                        else if (!Free(f, o)) continue;
                        if (!taken) f.O.Add(o);
                    }
                // windows of the gable: as many as fit under the slope
                for (int k = F; k < F + 6; k++)
                {
                    int y0 = P + k * H + (int)(H * 0.2), y1 = P + k * H + (int)(H * 0.72); bool done = false;
                    for (int cnt = 3; cnt > 0 && !done; cnt--)
                    {
                        var set = new List<Open>(); double sw = w * (k == F ? 0.9 : 0.7); if (u < 0.3) sw = Max(1.5, sw); sw = Max(1, Round(sw));
                        for (int i = 0; i < cnt; i++) { double c = f.L / 2.0 + (i - (cnt - 1) / 2.0) * Round(2 * sw + U(14)); if (f.L % 2 != 0) c = Floor(c) + 0.5; set.Add(new Open { C = c, W = sw, Y0 = y0, Y1 = cnt == 1 && k == F ? y1 + U(4) : y1, Shape = shape == 0 ? 0 : shape }); }
                        bool fits = true;
                        foreach (var o in set) for (int s = (int)(o.C - sw - U(6)); s <= o.C + sw + U(6); s++) if (s < 0 || s >= f.L || Under(f, s, 0) < o.Y1 + U(6)) { fits = false; break; }
                        if (!fits) continue;
                        done = true; foreach (var o in set) if (Free(f, o)) f.O.Add(o);
                    }
                    if (done) continue;
                    int cy = P + k * H + U(10); double rr = U(8);                                                    // a round window high in the gable
                    if (u > 0.3 && f.L > 4 * B) { bool fits = true; for (int s = (int)(f.L / 2.0 - rr - U(5)); s <= f.L / 2.0 + rr + U(5); s++) if (Under(f, s, 0) < cy + rr * 2 + U(5)) fits = false; var o = new Open { C = f.L / 2.0, W = rr, Y0 = cy, Y1 = (int)(cy + 2 * rr), Shape = 3 }; if (fits && Free(f, o)) f.O.Add(o); }
                    break;
                }
                Posts(f);
            }
        }
        Face glasshouse; int ghFrom, ghLen, ghOut;

        // Timber frame: where the posts of every storey stand.
        void Posts(Face f)
        {
            if (finish != 4) return;
            f.Posts = new double[F + 6][];
            for (int k = 0; k < f.Posts.Length; k++)
            {
                var p = new List<double> { U(2), f.L - U(2) }; var win = new List<Open>(); int lo = P + k * H, hi = lo + H;
                foreach (var o in f.O) if (o.Y0 >= lo && o.Y0 < hi && o.Shape != 3) win.Add(o);
                win.Sort((q, r) => q.C.CompareTo(r.C)); double last = U(2);
                foreach (var o in win) { double l = o.C - o.W - U(4) / 2.0, r = o.C + o.W + U(4) / 2.0; if (l - last > 1.7 * B) p.Add((l + last) / 2); p.Add(l); p.Add(r); last = r; }
                double rest = f.L - U(2) - last; int more = (int)(rest / (1.5 * B)); for (int i = 1; i <= more; i++) p.Add(last + rest * i / (more + 1));
                p.Sort(); f.Posts[k] = p.ToArray();
            }
        }

        // Half the width of an opening at the height y, grown by some voxels all round; -1 above and below it.
        static double Half(Open o, double y, double grow)
        {
            double w = o.W + grow, bottom = o.Y0 - (o.Kind == 0 ? grow : 0);
            if (y < bottom || y > o.Y1 + grow) return -1;
            if (o.Shape == 1) { double s = o.Y1 - o.W; return y <= s ? w : Sqrt(Max(0, w * w - Sq(y - s))); }
            if (o.Shape == 2) { double r = 1.7 * o.W, s = o.Y1 - Sqrt(r * r - Sq(r - o.W)); return y <= s ? w : Max(-1, Sqrt(Max(0, Sq(r + grow) - Sq(y - s))) - (r - o.W)); }
            if (o.Shape == 3) return Sqrt(Max(-1e-9, w * w - Sq(y - (o.Y0 + o.Y1) / 2.0)) + 1e-9);
            return w;
        }

        // What an opening puts at this place of the wall: 0 nothing, -1 air, or a colour.
        int Hole(Face f, Open o, double s, int y, double d)
        {
            double x = Abs(s - o.C), yy = y + 0.5, h = Half(o, yy, 0); int sur = U(style == 6 || style == 7 ? 3 : 4), fr = U(2), back = U(3), deep = Max(1, U(2));
            if (x < h)
            {
                if (o.Kind == 2 || d < back || d >= back + deep + f.Slim - 1) return d < T ? -1 : 0;
                if (o.Kind == 1) return Leaf(o, s - o.C, yy, d - back);
                bool rim = x >= Half(o, yy, -fr) || yy < o.Y0 + fr; if (rim) return frame;
                double tall = o.Y1 - o.Y0, tr = o.Shape == 3 ? (o.Y0 + o.Y1) / 2.0 : o.Shape == 0 ? o.Y0 + Round(tall * 0.68) : o.Y1 - Round(o.W * (o.Shape == 1 ? 1.0 : 1.3));
                double thin = u == 1 ? 1 : 0.5; bool cross = x < thin || Abs(yy - tr) < thin;
                if (cross) return frame;
                if (d >= back + (deep + f.Slim - 1 - f.Slim) / 2.0 + f.Slim + 0.01 || d < back + (deep - 1) / 2.0 - 0.01) return -1;
                if (u == 1)     // thin bars
                {
                    double px = (x - 1) % 6; if (px >= 5 && x < o.W - fr) return frame;
                    if (yy < tr) { if ((tr - yy) % 9 >= 8) return frame; } else if (o.Shape == 2 && (Abs(s - o.C + yy) % 6 < 1 || Abs(s - o.C - yy) % 6 < 1)) return frame;
                    if (o.Shape == 3 && Abs(x + Abs(yy - tr) - o.W * 0.62) < 0.8) return frame;
                }
                return glass == 0 ? -1 : glass;
            }
            if (x < Half(o, yy, sur) || o.Shape == 0 && yy > o.Y1 && yy < o.Y1 + sur && x < o.W + sur) return d >= -1 ? finish == 4 && f.Slim == 1 ? wood[yy > o.Y1 ? 1 : 0] : trim : 0;
            if (o.Kind == 0 && o.Shape != 3 && y < o.Y0 && y >= o.Y0 - sur && x < o.W + sur + 1) return d >= -2 ? finish == 4 ? wood[1] : trim : 0;
            if (o.Shape == 0 && quoins && y >= o.Y1 + sur && y < o.Y1 + sur + U(2) && x < o.W + sur + U(2)) return d >= -2 ? trim : 0;                       // small cornice
            if (o.Shape == 1 && quoins && x < U(3) && y >= o.Y1 && y < o.Y1 + sur + U(3)) return d >= -2 ? trim : 0;                                      // keystone
            if (o.Shut && o.Kind == 0 && yy > o.Y0 && yy < (o.Shape == 0 ? o.Y1 : o.Y1 - o.W * 0.3) && x >= o.W + sur + 0.5 && x < 2 * o.W + sur + 0.5)
            {
                if (d >= 0) return 0; if (d < -1) return 0;
                double q = x - o.W - sur - 0.5; bool rim = q < fr || q >= o.W - fr || yy < o.Y0 + fr || yy > (o.Shape == 0 ? o.Y1 : o.Y1 - o.W * 0.3) - fr || Abs(yy - (o.Y0 + o.Y1) / 2.0) < fr / 2.0;
                return rim || y % 2 == 0 ? shut : shut2;
            }
            return 0;
        }

        int Leaf(Open o, double x, double y, double d)
        {
            double ax = Abs(x), top = o.Shape == 0 ? o.Y1 - U(9) : o.Y1 - o.W; int fr = U(2);
            if (y > top) { if (y < top + fr || ax >= Half(o, y, -fr)) return frame; if (d >= 1 || u < 1) return ax < (u == 1 ? 1 : 0.5) || u == 1 && o.Shape != 0 && (Atan2(y - top, ax) * 6 / PI + 0.5) % 1 < 0.14 ? frame : glass == 0 ? -1 : glass; return -1; }
            if (ax >= o.W - fr) return frame;
            bool two = o.W > U(10); double px = two ? ax : ax, wide = two ? o.W - fr : o.W - fr, py = y - o.Y0;
            if (two && ax < 0.6) return iron;
            if (d < 1 && u > 0.3)
            {
                if (Abs(px - (two ? U(3) : wide - U(3))) < 0.6 && Abs(py - U(19)) < U(2)) return gold;
                double m = two ? px : Abs(px * 2 - wide) + 0; bool hole = (two ? px > U(3) && px < wide - U(2) : px < wide - U(3) && px > U(1)) && (py > U(4) && py < U(14) || py > U(18) && py < top - o.Y0 - U(3));
                if (hole && u == 1) return -1;
            }
            return d >= 1 ? door2 : door;
        }

        // The wall itself: plinth, belts, corners and the finish.
        int Skin(Face f, double s, int y, double d)
        {
            double c0 = f.In0 ? 999 : s, c1 = f.In1 ? 999 : f.L - s, end = f.Edge ? Min(c0, c1) : 999; bool fine = u > 0.3;
            int ch = U(6) + 1, cw = U(15) + 1;
            if (y < P)
            {
                if (y >= P - U(3)) return d >= -2 ? plinth2 : 0;
                if (fine && y == P - U(3) - 1) return d >= 0 ? plinth : 0;
                bool j = fine && (y % ch == ch - 1 || (s + 4096 + (y / ch & 1) * cw / 2) % cw >= cw - 1);
                return d >= (j ? 0 : -1) ? plinth : 0;
            }
            if (d >= T - 1 && a["inside"] == 1) return Panel(s, (y - P) % H);
            if (d >= T - 1) return inner;
            int k = (y - P) / H, r = (y - P) % H, wallTop = P + F * H;
            if (finish == 4) return Timber(f, s, y, d, k, r);
            // belts between the storeys, cornice under the eaves
            bool plain = finish >= 5;
            for (int q = 1; q <= F; q++)
            {
                int line = P + q * H;
                if (q == F && !plain) { int g0 = y - (line - U(7)); if (g0 >= 0 && y < line + U(1)) { int o = g0 < U(2) ? 1 : g0 < U(4) ? 2 : 3; if (g0 >= U(2) && g0 < U(4) && fine && (s + 4096) % U(4) < U(2)) o = 1; return d >= -Max(1, o * Min(1, u * 2)) ? trim : 0; } }
                else if (y >= line - U(plain ? 4 : 3) && y < line + U(1)) return d >= (y == line - U(plain ? 4 : 3) && fine ? -1 : -2 + (u < 1 ? 1 : 0)) ? plain ? wood[1] : trim : 0;
            }
            if (quoins && fine)
            {
                int row = (y - P) / ch; double w = U((row & 1) == 0 ? 12 : 8);
                if (end < w) return (y - P) % ch == ch - 1 ? (d >= 0 ? trim : 0) : d >= -1 ? trim : 0;
            }
            else if ((plain || quoins) && end < U(4)) return d >= -1 ? plain ? style == 7 ? trim : wood[0] : trim : 0;
            if (d < 0 && finish != 6) return 0;
            switch (finish)
            {
                case 2:
                    { bool j = fine && ((y - P) % ch == ch - 1 || (s + 4096 + ((y - P) / ch & 1) * cw / 2) % cw >= cw - 1); return j ? d < 1 && u == 1 ? 0 : wall2 : wall; }
                case 3:
                    { int bh = Max(2, U(4)), bw = Max(4, U(8)); bool j = u == 1 && (y % bh == bh - 1 || (s + 4096 + (y / bh & 1) * bw / 2) % bw >= bw - 1); return u == 1 ? j ? joint : wall : (y / 2 & 1) == 0 && fine ? wall2 : wall; }
                case 5:
                    { int lh = Max(2, U(7)); if (k == 0 && F > 1) return g.C(0xddd6c6); return y % lh == lh - 1 ? d < 1 ? 0 : wall2 : wall; }
                case 6:
                    { int bw = Max(3, U(8)); bool b = (s + 4096) % bw < Max(1, U(2)); return d < -1 ? 0 : d < 0 ? b ? wall : 0 : wall; }
            }
            return wall;
        }

        // Panelling inside: a frieze, a rail and framed boards below.
        int Panel(double s, int r)
        {
            int h = U(24); if (r >= H - U(4) - U(5)) return wains;
            if (r >= h) return inner; if (r >= h - U(2) || r < U(3)) return wains;
            double q = (s + 4096) % U(16); return q < U(3) ? wains : u == 1 && (q < U(3) + 1 || q >= U(16) - 1 || r < U(3) + 2 || r >= h - U(2) - 2) ? ceil : wains;
        }

        int Timber(Face f, double s, int y, double d, int k, int r)
        {
            bool stone = k == 0 && F > 1 && f.Edge; double post = U(5) / 2.0;
            if (stone) { if (y >= P + H - U(5)) return d >= -2 ? wood[1] : 0; if (Min(f.In0 ? 999 : s, f.In1 ? 999 : f.L - s) < U(5)) return d >= -1 ? plinth2 : 0; return d >= 0 ? wall : 0; }
            if (d < 0) return 0; if (d >= 1) return wall;
            int sill = (int)(H * 0.20) - U(4), head = (int)(H * 0.76); var p = f.Posts?[Min(k, f.Posts.Length - 1)];
            if (r < U(4) || r >= H - U(5)) return wood[1];
            if (r >= sill && r < sill + U(4) || r >= head && r < head + U(4)) return wood[1];
            if (p == null) { double e = Min(s, f.L - s); return e < U(4) || Abs(s - f.L / 2.0) < post && f.L > 2.5 * B ? wood[0] : Abs(Abs(s - f.L / 2.0) / (f.L / 2.0) - (r - sill) / (double)Max(1, head - sill)) * f.L * 0.4 < post && r > sill && r < head ? wood[0] : (byte)0; }
            for (int i = 0; i < p.Length; i++) if (Abs(s - p[i]) < post) return wood[0];
            for (int i = 0; i + 1 < p.Length; i++)
            {
                if (s < p[i] || s > p[i + 1]) continue;
                double w = p[i + 1] - p[i], q = (s - p[i]) / w; if (w < U(9)) return 0;
                double lo = U(4), hi = sill, bar = U(4) * 0.62;
                if (r < sill) { double v = (r - lo) / Max(1, hi - lo), m = (hi - lo) / Sqrt(w * w + Sq(hi - lo)) * w; return Min(Abs(q - v), Abs(q + v - 1)) * m < bar * 0.8 ? wood[0] : (byte)0; }   // St Andrew's cross below the sill
                if (r > head) return 0;
                bool window = false; foreach (var o in f.O) if (o.C > p[i] && o.C < p[i + 1] && o.Y0 >= P + k * H && o.Y0 < P + (k + 1) * H) window = true;
                if (window) return 0;
                { double v = (r - sill) / (double)Max(1, head - sill), m = (head - sill) / Sqrt(w * w + Sq(head - sill)) * w; bool left = p[i] + w / 2 < f.L / 2.0; return Abs(q - (left ? v : 1 - v)) * m < bar ? wood[0] : (byte)0; }
            }
            return 0;
        }

        void Wall(Face f)
        {
            var near = new List<Open>();
            for (int i = f.In0 ? -T : -3; i < f.L + (f.In1 ? T : 3); i++)
            {
                near.Clear(); foreach (var o in f.O) if (Abs(i + 0.5 - o.C) < 2 * o.W + U(10)) near.Add(o);
                for (int j = -3; j < T; j++)
                {
                    if (i < 0 && (f.In0 ? j < 0 : j >= 0) || i >= f.L && (f.In1 ? j < 0 : j >= 0)) continue;
                    if (!f.In0 && i >= 0 && i < j || !f.In1 && i < f.L && f.L - 1 - i < j) continue;     // belongs to the wall round the corner
                    int up = Under(f, i, Max(j, i < 0 || i >= f.L ? j : j)); if (j < 0) up = Min(up, Under(f, Clamp(i, 0, f.L - 1), 0) + 2);
                    for (int y = 0; y < up; y++) { int c = Paint(f, near, i + 0.5, y, j + 0.5); if (c > 0) f.G.Set(i, y, j, (byte)c); }
                }
            }
        }
        int Paint(Face f, List<Open> near, double s, int y, double d)
        {
            foreach (var o in near) { int c = Hole(f, o, s, y, d); if (c != 0) return c; }
            return Skin(f, s, y, d);
        }

        // ---- floors, stairs, rooms ----
        void Floors()
        {
            int mode = a["inside"], st = U(5), plank = Max(2, U(5));
            for (int k = 0; k <= F; k++)
            {
                if (mode == 2 && k > 0) break;
                int y = P + k * H;
                foreach (var c in cells)
                    for (int x = c[0] * B + T - 1; x < c[2] * B - T + 1; x++)
                    {
                        g.Box(x, y - st, c[1] * B + T - 1, x + 1, y - 1, c[3] * B - T + 1, k == 0 ? plinth : ceil);
                        g.Box(x, y - 1, c[1] * B + T - 1, x + 1, y, c[3] * B - T + 1, (x + 4096) / plank % 2 == 0 ? floor : floor2);
                    }
            }
            if (mode == 2) return;
            // one flight of stairs along the back wall for every storey
            int run = H, step = Max(1, U(4)), wide = U(18), x0 = (X0 + X1) * B / 2 - run / 2, z1 = D * B - T, z0 = z1 - wide, n = H / step; bool cross = a["plan"] == 4; if (cross) { x0 = X0 * B + T + U(20); }
            if (W * B < run + 3 * B) return;
            for (int k = 0; k < F; k++)
            {
                int y = P + k * H, next = y + H; g.Box(x0, next - st, z0, x0 + run, next, z1, 0);
                for (int i = 0; i < n; i++) { g.Box(x0 + i * step, Max(y, y + (i - 2) * step), z0, x0 + (i + 1) * step, y + (i + 1) * step, z1, wood[1]); }
                byte post = g.C(0xe4ddcb); int rail = U(15);
                for (int i = 0; i < n; i += 2) g.Box(x0 + i * step, y + (i + 1) * step, z0, x0 + i * step + 1, y + (i + 1) * step + rail, z0 + 1, post);
                for (int i = 0; i < n; i++) g.Box(x0 + i * step, y + (i + 1) * step + rail - 1, z0 - 1, x0 + (i + 1) * step, y + (i + 1) * step + rail + step, z0 + 1, wood[1]);
                for (int x = x0 - 1; x < x0 + run; x += U(4)) g.Box(x, next, z0 - 1, x + 1, next + rail, z0, post);
                g.Box(x0 - 1, next + rail - 1, z0 - 1, x0 + run, next + rail + 1, z0, wood[1]);
                for (int z = z0; z < z1; z += U(4)) g.Box(x0 - 1, next, z, x0, next + rail, z + 1, post);
                g.Box(x0 - 1, next + rail - 1, z0, x0, next + rail + 1, z1, wood[1]);
            }
            if (mode != 1) return;
            // rooms: two walls beside the hall, set between the windows
            var back = faces.Find(f => f.Turn == 2); int half = Max(run / 2 + U(14), W * B / 6), pt = U(5);
            foreach (int s in new[] { -1, 1 })
            {
                double want = (X0 + X1) * B / 2.0 + s * half, px = want, q = 1e9;
                foreach (var f in faces) if (f.Turn == 0 || f.Turn == 2) for (int i = 0; i + 1 < f.O.Count; i++) if (f.O[i].Y0 < P + H && f.O[i + 1].Y0 < P + H) { f.G.Where((int)((f.O[i].C + f.O[i + 1].C) / 2), 0, out int wx, out _); if (Abs(wx - want) < q && Abs(wx - want) < B) { q = Abs(wx - want); px = wx; } }
                int x = (int)px; if (x - X0 * B < 2 * B || X1 * B - x < 2 * B) continue;
                for (int k = 0; k < F; k++)
                {
                    int y = P + k * H; int zd = T + U(26);
                    for (int z = T; z < D * B - T; z++) for (int r = 0; r < H - st; r++)
                        {
                            bool way = Abs(z + 0.5 - zd) < U(8) && r < U(37), jamb = Abs(z + 0.5 - zd) < U(11) && r < U(40);
                            if (way) continue;
                            if (jamb) { g.Box(x - 1, y + r, z, x + pt + 1, y + r + 1, z + 1, wood[0]); continue; }
                            g.Box(x, y + r, z, x + pt, y + r + 1, z + 1, (byte)Panel(z, r));
                        }
                }
            }
        }

        // ---- on the roof ----
        void Dormers()
        {
            int kind = a["dormers"]; if (kind == 0) kind = style == 6 || pitch == 1 && roofShape != 4 ? 4 : style == 4 || style == 5 ? 2 : 1; if (kind == 4) return;
            foreach (var f in faces)
            {
                if (f.L < 4 * B || Under(f, f.L / 2, 0) > P + F * H + U(6)) continue;                // a gable
                double w = U(8), hw = w + U(7); var spots = new List<double>(); foreach (var o in f.O) if (o.Y0 >= P + (F - 1) * H && o.Y0 < P + F * H && o.Shape != 3) spots.Add(o.C);
                if (spots.Count == 0) for (double c = f.L / 6.0; c < f.L; c += f.L / 3.0) spots.Add(Round(c)); spots.Sort();
                double before = -999; int o2 = U(4), front = U(4), side = U(3), skin = Max(2, U(5));
                foreach (double c in spots)
                {
                    if (c - before < 2 * hw + U(18) || c < hw + U(8) || c > f.L - hw - U(8)) continue;
                    int sill = 0; for (int i = (int)(c - hw); i < c + hw; i++) { f.G.Where(i, front - 1, out int wx, out int wz); sill = Max(sill, Top(wx, wz)); }
                    int y0 = sill + U(3), y1 = y0 + U(kind == 3 ? 18 : 26), wt = y1 + U(4); double sl = pitch == 3 ? 1.5 : 1;
                    int Rise(double x, int d) => kind == 1 ? wt + skin + (int)((hw + o2 - x) * sl) : kind == 2 ? wt + skin + (int)Sqrt(Max(0, Sq(hw + o2) - x * x)) * 3 / 4 : wt + skin + (d + o2) / 3;
                    int limit = 0; for (int d = 0; d < D * B / 2 + 2; d++) { f.G.Where((int)c, d, out int wx, out int wz); limit = Max(limit, Top(wx, wz)); }
                    bool taken = false; foreach (int s in new[] { -1, 0, 1 }) foreach (int d in new[] { -U(3), U(16) }) { f.G.Where((int)(c + s * (hw + U(4))), d, out int wx, out int wz); taken |= Busy(wx, wz, y0); }
                    if (Rise(0, front) + U(4) > limit || taken) continue;
                    before = c; var win = new Open { C = c, W = w, Y0 = y0, Y1 = y1, Shape = kind == 2 ? 1 : shape }; var near = new List<Open> { win };
                    for (int i = (int)(c - hw - o2); i < c + hw + o2; i++)
                        for (int d = front - o2; d < D * B / 2 + B; d++)
                        {
                            f.G.Where(i, d, out int wx, out int wz); int main = Top(wx, wz); double x = Abs(i + 0.5 - c); int r = Rise(x, d); if (main == 0 || r <= main) { if (d > front) break; continue; }
                            bool body = x < hw && d >= front;
                            if (body)
                            {
                                if (x < hw - side && d >= front + U(6)) f.G.Box(i, main - Tv, d, i + 1, main + U(2) + 1, d + 1, 0);
                                else for (int y = main - 1; y < r - skin; y++)
                                    {
                                        int q = d < front + U(6) ? Hole(f, win, i + 0.5, y, d - front + 0.5) : 0; if (q == -1) continue;
                                        f.G.Set(i, y, d, q > 0 ? (byte)q : finish == 4 ? x > hw - U(3) && d < front + 2 ? wood[0] : wall : finish == 3 || finish == 2 ? trim : wall);
                                    }
                            }
                            if (!body && d < front && x < w + U(5)) for (int y = y0 - U(4); y < y1 + U(4); y++) { int q = Hole(f, win, i + 0.5, y, d - front + 0.5); if (q > 0 && d >= front - 2 && (y >= y0 || x < w + U(4))) f.G.Set(i, y, d, (byte)q); }
                            bool edge = d < front - o2 + U(2); f.G.Box(i, Max(main, r - skin), d, i + 1, r + (x < 1 && kind == 1 ? U(2) : 0), d + 1, edge ? finish == 4 || style >= 6 && style < 8 ? trim : roof2 : x < 1 && kind == 1 ? ridge : roof);
                        }
                }
            }
        }

        void Chimneys()
        {
            int n = a["chimneys"], w = U(6), l = U(9), ridgeY = 0; int zm = D * B / 2;
            for (int i = 0; i < n; i++)
            {
                double t = n == 1 ? 0.72 : n == 2 ? 0.2 + 0.6 * i : (i + 0.5) / n; int x = (int)(X0 * B + W * B * t), z = zm + ((i & 1) == 0 ? U(14) : U(10)); ridgeY = Top(x, zm); if (ridgeY == 0) continue; if (Busy(x, z, ridgeY)) continue;
                int y0 = P + F * H, y1 = ridgeY + U(20); byte c = finish == 3 ? wall : plinth, cap = finish == 3 ? trim : plinth2; int ch = U(6) + 1;
                for (int y = y0; y < y1; y++) { bool j = u > 0.3 && y % ch == ch - 1; g.Box(x - l + (j ? 1 : 0), y, z - w + (j ? 1 : 0), x + l - (j ? 1 : 0), y + 1, z + w - (j ? 1 : 0), c); }
                g.Box(x - l - 1, y1, z - w - 1, x + l + 1, y1 + U(2), z + w + 1, cap); g.Box(x - l - U(2), y1 + U(2), z - w - U(2), x + l + U(2), y1 + U(4), z + w + U(2), cap);
                foreach (int s in new[] { -1, 1 }) { double px = x + s * l * 0.5; Lathe(g, px, z, new double[] { y1 + U(4), U(3), y1 + U(9), U(2.4), y1 + U(9), U(3), y1 + U(10), U(3) }, g.C(0xa9603f), 0); }
            }
        }

        // ---- towers and bays ----
        static double Far(Round r, double x, double z)        // distance to its wall, less than 0 inside
        {
            x -= r.X; z -= r.Z; if (r.N == 0) return Sqrt(x * x + z * z) - r.R;
            double m = -1e9; for (int k = 0; k < r.N; k++) { double b = r.Turn + k * 2 * PI / r.N; m = Max(m, x * Sin(b) - z * Cos(b)); }
            return m - r.R;
        }
        // side k looks to the angle Turn + k * 360 / n, 0 = to the front
        int SideOf(Round r, double x, double z, out double s, out double len)
        {
            int n = r.N == 0 ? 8 : r.N; x -= r.X; z -= r.Z; double b = Atan2(x, -z) - r.Turn; int k = (int)Round(b / (2 * PI / n)); double q = r.Turn + k * 2 * PI / n;
            len = r.N == 0 ? 2 * PI * r.R / 8 : 2 * r.R * Tan(PI / n); s = len / 2 + (r.N == 0 ? (b + r.Turn - q) * r.R : x * Cos(q) + z * Sin(q));
            return ((k % n) + n) % n;
        }

        void Turret(Round r)
        {
            int n = r.N == 0 ? 8 : r.N, topKind = a["towertop"]; if (topKind == 0) topKind = style == 2 ? 1 : 1; int storeys = (r.Up - P) / H, bulge = F + a["towerup"] > 1 && a["towerup"] > 0 ? U(3) : 0, last = r.Up - H;
            double len = r.N == 0 ? 2 * PI * r.R / 8 : 2 * r.R * Tan(PI / n); bool flat = r.N == 4 && r.Turn == 0;
            var f = new Face[n];
            for (int k = 0; k < n; k++)
            {
                f[k] = new Face { G = g, L = (int)Round(len), Slim = flat || r.N == 0 && k % 2 == 0 ? 1 : 1.5, Edge = r.N != 0, In0 = r.N == 0, In1 = r.N == 0 };
                double b = r.Turn + k * 2 * PI / n, ox = Sin(b), oz = -Cos(b); double w = Clamp(Round(len * (n == 8 ? 0.27 : 0.16)), 1.5, U(8)); int cnt = n == 4 && len > 4.4 * B ? 2 : 1;
                for (int s = 0; s < storeys; s++)
                {
                    int y0 = P + s * H + (int)(H * 0.2), y1 = P + s * H + (int)(H * (s == storeys - 1 ? 0.78 : 0.74)); double px = r.X + ox * (r.R + U(5)), pz = r.Z + oz * (r.R + U(5));
                    if (n == 8 && s < storeys - 1 && ((k + s) & 1) == 1) continue;
                    f[k].G.Where((int)Floor(px), (int)Floor(pz), out int wx, out int wz); int roofHere = Top(wx, wz);
                    if (roofHere > 0 && y0 - U(4) < roofHere) { bool inside = roofHere > 0; if (inside) continue; }
                    bool hit = false; foreach (var q in busy) if (wx >= q[0] - U(6) && wz >= q[1] - U(6) && wx < q[2] + U(6) && wz < q[3] + U(6) && y1 > q[4] && y0 < q[5]) hit = true; if (hit) continue;
                    for (int i = 0; i < cnt; i++) f[k].O.Add(new Open { C = len / 2 + (i - (cnt - 1) / 2.0) * len * 0.46, W = w, Y0 = y0, Y1 = y1, Shape = s == storeys - 1 && shape == 0 ? 1 : shape });
                }
                f[k].L = (int)Round(len); if (finish == 4) f[k].Posts = null;
            }
            r.F = f; bool wallTop = topKind == 3; int parapet = wallTop ? U(16) : 0; int m = (int)Ceiling(r.R * (r.N == 4 ? 1.42 : 1.09)) + U(14);
            Slope(topKind == 2 ? 3 : pitch == 1 ? 1 : 3, m + 40, out var ph, out var pl, out var pc); int over = topKind == 2 ? U(3) : U(7); double rr = r.R + bulge + over;
            int door = (int)Round(Atan2(r.X - (X0 + X1) * B / 2.0, -(r.Z - D * B * 0.5)) / PI * 180);
            double into = Atan2((X0 + X1) * B / 2.0 - r.X, -(D * B * 0.45 - r.Z)); int steps = Max(8, H / Max(1, U(4)));
            for (int x = (int)r.X - m; x < r.X + m; x++)
                for (int z = (int)r.Z - m; z < r.Z + m; z++)
                {
                    double sd = Far(r, x + 0.5, z + 0.5); if (sd > bulge + U(14)) continue;
                    int k = SideOf(r, x + 0.5, z + 0.5, out double s, out _);
                    if (sd < 0) g.Box(x, 0, z, x + 1, r.Up + 4, z + 1, 0);
                    else if ((x + 0.5 - r.CornerX) * r.Side > 0 && z < r.CornerZ) g.Box(x, P + F * H - U(16), z, x + 1, Eave + prof[Ov] + H, z + 1, 0);     // eaves cut off by the tower
                    bool room = In((int)Floor(x / (double)B), (int)Floor(z / (double)B));
                    if (sd < bulge + 3)
                        for (int y = 0; y < r.Up + parapet; y++)
                        {
                            int b = y >= last ? bulge : y >= last - 2 * bulge ? (y - last + 2 * bulge) / 2 : 0; double d = b - sd; if (d < -3 || d >= T) continue;
                            if (y >= r.Up) { if (d < U(4) && (y < r.Up + U(7) || (s + 4096) % (len / Max(1, Round(len / U(18)))) < len / Max(1, Round(len / U(18))) * 0.56)) g.Set(x, y, z, y == r.Up + U(7) - 1 ? trim : wall); continue; }
                            if (y >= r.Up - U(7) || y >= last - U(3) && y < last + U(1) || y >= P && (y - P) % H >= H - U(3)) { int o = y >= r.Up - U(7) ? y >= r.Up - U(3) ? 2 : 1 : 1; if (y >= r.Up - U(7) || y > P + U(4)) { if (d >= -o) g.Set(x, y, z, finish == 4 ? wood[1] : trim); continue; } }
                            // way into the house
                            if (sd < 0 && y >= P && (y - P) / H < F && (y - P) % H < U(38)) { double ax = Abs(Sin(Atan2(x + 0.5 - r.X, -(z + 0.5 - r.Z)) - into)) * Sqrt(Sq(x + 0.5 - r.X) + Sq(z + 0.5 - r.Z)); if (Cos(Atan2(x + 0.5 - r.X, -(z + 0.5 - r.Z)) - into) > 0 && ax < U(8)) continue; }
                            if (room && y >= P && y < P + F * H && d < T - 1) { if (d >= 0) g.Set(x, y, z, a["inside"] == 1 ? (byte)Panel(s, (y - P) % H) : inner); continue; }
                            int c = Paint(f[k], f[k].O, s, y, d); if (c > 0) g.Set(x, y, z, (byte)c);
                        }
                    // stairs winding round a post, floor of the upper room, roof
                    double dist = Sqrt(Sq(x + 0.5 - r.X) + Sq(z + 0.5 - r.Z));
                    if (sd < -T && a["inside"] != 2)
                    {
                        double ang = (Atan2(x + 0.5 - r.X, -(z + 0.5 - r.Z)) - into) / (2 * PI); ang -= Floor(ang); int step = (int)(ang * steps), hs = H / steps;
                        if (dist < U(3)) g.Box(x, P - U(5), z, x + 1, last, z + 1, wood[0]);
                        else for (int q = 0; q < storeys - 1; q++) g.Box(x, P + q * H + step * hs - hs, z, x + 1, P + q * H + (step + 1) * hs - (step == steps - 1 ? 0 : 0), z + 1, wood[1]);
                        if (storeys > 1 && (step < steps * 0.62 || dist < U(3))) g.Box(x, last - U(4), z, x + 1, last, z + 1, floor);
                        g.Box(x, P - U(5), z, x + 1, P, z + 1, floor2);
                    }
                    if (sd < bulge + 1 - T) g.Box(x, r.Up - U(4), z, x + 1, r.Up, z + 1, wallTop ? plinth2 : ceil);
                    if (wallTop) continue;
                    double e = rr - r.R - sd; if (e < 0) continue; int ei = (int)e; int h = r.Up + ph[Min(ei, ph.Length - 1)]; int skin = Max(U(8), u == 1 ? 6 : 3); byte col = roof;
                    if (topKind == 2) { double q = Max(0, 1 - Sq((rr - e) / rr)); h = r.Up + U(4) + (int)(Sqrt(q) * rr * 1.05); double q2 = Max(0, 1 - Sq((rr - e + 1.5) / rr)); skin = Max(skin, (int)((Sqrt(q) - Sqrt(q2)) * rr * 1.05) + U(4)); if (e < U(3) + 1.5) skin = h - r.Up; if (e < U(3)) { h = r.Up + U(4); col = trim; } }
                    else { if (pl[Min(ei, pl.Length - 1)]) col = (pc[Min(ei, pc.Length - 1)] & 1) == 1 ? roof2 : roof; if (cover == 1 && u > 0.3 && pl[Min(ei, pl.Length - 1)] && ((int)(s + 4096) + (pc[Min(ei, pc.Length - 1)] & 1) * U(3)) % U(6) == 0 && e > U(3)) h--; }
                    g.Box(x, Max(r.Up, h - skin), z, x + 1, h, z + 1, col);
                }
            if (wallTop) return;
            int peak = 0; for (int y = r.Up; y < r.Up + 40 * B; y++) if (g.Get((int)Floor(r.X), y, (int)Floor(r.Z)) != 0) peak = y;
            double t0 = peak + 1; Lathe(g, r.X, r.Z, new[] { t0 - U(4), U(3), t0, U(2.2), t0 + U(2), U(1.2), t0 + U(4), U(1.2), t0 + U(6), U(2.6), t0 + U(8), U(2.6), t0 + U(10), Max(0.8, 0.9 * u), t0 + U(22), Max(0.75, 0.75 * u) }, gold);
            if (u > 0.3) { int fx = (int)Floor(r.X), fy = (int)t0 + U(14); for (int i = 1; i < U(12); i++) g.Box(fx + i, fy + (i > U(9) ? 1 : 0), (int)Floor(r.Z), fx + i + 1, fy + U(6) - (i > U(9) ? 1 : 0), (int)Floor(r.Z) + 1, gold); }
        }

        void Bay(Round r)
        {
            int up = r.Up, m = (int)Ceiling(r.R * 1.1) + 6; int n = r.N == 0 ? 8 : r.N; double len = r.N == 0 ? 2 * PI * r.R / 8 : 2 * r.R * Tan(PI / n);
            var f = new Face[n]; for (int k = 0; k < n; k++) { f[k] = new Face { G = g, L = (int)Round(len), Slim = k % 2 == 0 ? 1 : 1.5, Edge = r.N != 0, In0 = r.N == 0, In1 = r.N == 0 }; if (k <= 1 || k == n - 1 || true) f[k].O.Add(new Open { C = len / 2, W = Max(1.5, Round(len * 0.28)), Y0 = P + (int)(H * 0.17), Y1 = P + (int)(H * 0.80), Shape = shape }); }
            bool terrace = F > 1; int z1 = (int)r.Z; Slope(2, m + 20, out var ph, out var pl, out var pc); byte old = trim;
            for (int x = (int)r.X - m; x < r.X + m; x++)
                for (int z = z1 - m; z < z1; z++)
                {
                    double sd = Far(r, x + 0.5, z + 0.5); if (sd > U(8)) continue; int k = SideOf(r, x + 0.5, z + 0.5, out double s, out _); if (g.Get(x, P + 1, z) != 0) continue;
                    if (sd < 0) { g.Box(x, P - U(5), z, x + 1, P, z + 1, (x + 4096) / U(5) % 2 == 0 ? floor : floor2); g.Box(x, up - U(5), z, x + 1, up + (terrace ? U(1) : 0), z + 1, plinth2); }
                    for (int y = 0; y < up; y++)
                    {
                        double d = -sd; if (d < -3 || d >= T * 0.8) continue;
                        if (y >= up - U(6)) { int o = y >= up - U(3) ? 3 : y >= up - U(4) ? 2 : 1; if (d >= -Max(1, o * Min(1, 2 * u))) g.Set(x, y, z, finish == 4 ? wood[1] : trim); continue; }
                        bool side = k == 2 || k == n - 2; var near = f[k].O; int c = side ? Skin(f[k], s, y, d) : Paint(f[k], near, s, y, d); if (c > 0) g.Set(x, y, z, (byte)c);
                    }
                    if (terrace)
                    {
                        // balustrade of turned posts
                        if (sd <= 0 && sd > -U(4)) { double q = (s + 4096) % (len / 2) / (len / 2); bool post = q < U(5) / len * 2; int h = U(14); g.Box(x, up, z, x + 1, up + U(2), z + 1, trim); g.Box(x, up + h - U(3), z, x + 1, up + h, z + 1, trim); if (post) g.Box(x, up, z, x + 1, up + h + U(1), z + 1, trim); else if (sd > -U(3) && sd < -U(1) * 0.5 && (s + 4096) % U(5) < U(2)) g.Box(x, up + U(2), z, x + 1, up + h - U(3), z + 1, trim); }
                    }
                    else { double e = U(5) - sd; if (e >= 0) { int h = up + ph[Min((int)e, ph.Length - 1)]; g.Box(x, Max(up, h - U(7)), z, x + 1, h, z + 1, pl[(int)e] && (pc[(int)e] & 1) == 1 ? roof2 : roof); } }
                }
        }

        // ---- before the door ----
        void Rail(Pen q, int x0, int z0, int x1, int z1, int y, int kind)      // railing on a line: 0 stone balusters, 1 wrought iron, 2 wood
        {
            int h = U(15), n = Max(x1 - x0, z1 - z0); bool ax = x1 - x0 >= z1 - z0; byte c = kind == 0 ? trim : kind == 1 ? iron : wood[0]; int w = kind == 0 ? U(4) : kind == 1 ? 1 : U(3);
            void Bar(int f, int t, int lo, int hi, int inset, byte col) { if (ax) q.Box(x0 + f, y + lo, z0 + inset, x0 + t, y + hi, z0 + w - inset, col); else q.Box(x0 + inset, y + lo, z0 + f, x0 + w - inset, y + hi, z0 + t, col); }
            Bar(0, n, h - U(2), h, 0, kind == 2 ? wood[ax ? 1 : 2] : c); Bar(0, n, 0, U(2), 0, kind == 2 ? wood[ax ? 1 : 2] : c);
            int post = kind == 0 ? U(24) : U(20), gap = kind == 0 ? U(5) : U(3) + 1; int posts = Max(1, (int)Round(n / (double)post));
            for (int i = 0; i <= posts; i++) { int f = Min(n - Max(1, U(4)), i * n / posts); f = Max(0, f); Bar(f, f + Max(1, U(kind == 1 ? 2 : 4)), 0, h + U(2), 0, c); }
            for (int i = 0; i < n; i++)
            {
                if (kind != 1) { if (i % gap < U(2)) Bar(i, i + 1, U(2), h - U(2), kind == 0 && u == 1 ? 1 : 0, c); continue; }
                int m = i % U(10); if (m == 0 || u < 1 && m % 2 == 0) Bar(i, i + 1, U(2), h - U(2), 0, c);
                else if (u == 1) { double t = m / 10.0 * 2 * PI; int v = (int)Round(6.5 + 3.5 * Sin(t)), v2 = (int)Round(6.5 - 3.5 * Sin(t)); Bar(i, i + 1, v, v + 2, 0, c); Bar(i, i + 1, v2, v2 + 2, 0, c); }
            }
        }
        void Flight(Pen q, int half, int from, int high)      // steps down to the front, from the edge at depth from
        {
            int st = Max(1, U(4)), n = (int)Ceiling(high / (double)st), tread = U(6);
            for (int i = 1; i < n; i++) q.Box(-half, 0, -from - i * tread, half, high - i * st, -from - (i - 1) * tread + (i == 1 ? 1 : 0), i % 2 == 0 ? plinth : plinth2);
        }

        void Entrance()
        {
            var q = front.G.At((int)entry.C, 0, 0); int kind = a["door"], h = P + (int)(H * 0.8), top = P + H; bool balcony = F > 1 && (a.On("balcony") || kind == 1);
            int dw = (int)entry.W + U(9), dep = U(20);
            void Balcony(int half, int deep)
            {
                q.Box(-half, top - U(3), -deep, half, top + U(1), 0, trim); q.Box(-half - 1, top - U(1), -deep - 1, half + 1, top + U(1), 0, trim);
                int rk = style == 1 || style == 6 || style == 7 ? 2 : 1, w = rk == 1 ? 1 : U(3), y = top + U(1);
                Rail(q, -half, -deep, half, -deep + w, y, rk); Rail(q, -half, -deep, -half + w, 0, y, rk); Rail(q, half - w, -deep, half, 0, y, rk);
            }
            if (kind == 0)
            {
                q.Box(-dw, 0, -dep, dw, P, 0, plinth2); if (P > U(8)) q.Box(-dw + 1, 0, -dep + 1, dw - 1, P - U(3), 0, plinth); Flight(q, dw - U(3), dep, P);
                if (balcony) { Balcony(dw, U(18)); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < U(14); i++) q.Box(s * (dw - U(4)) - U(2), top - U(3) - U(12) + i * U(12) / Max(1, U(14)), -i - 1, s * (dw - U(4)) + U(2), top - U(3), -i, trim); }
                else
                {
                    int y = Min(entry.Y1 + U(8), top - U(8));                // canopy on two brackets
                    for (int i = 0; i < U(20); i++) { int r = y + (U(20) - i) * 2 / 5; q.Box(-dw - U(2), r, -i - 1, dw + U(2), r + U(3), -i, i % U(4) == 0 ? roof2 : roof); }
                    foreach (int s in new[] { -1, 1 }) { int x = s * (dw - U(3)); for (int i = 0; i < U(16); i++) q.Box(x - U(1), y - U(14) + i * U(14) / Max(1, U(16)), -i - 1, x + U(1), y - U(14) + i * U(14) / Max(1, U(16)) + U(4), -i, wood[1]); q.Box(x - U(1), y - U(16), -U(2), x + U(1), y + U(3), 0, wood[0]); }
                }
            }
            if (kind == 1)
            {
                int half = U(36), deep = U(34); q.Box(-half, 0, -deep, half, P, 0, plinth); q.Box(-half - 1, P - U(3), -deep - 1, half + 1, P, 0, plinth2); Flight(q, half - U(10), deep, P);
                foreach (int s in new[] { -1, 1 }) foreach (double x in new[] { half - U(6), U(16) + 0.0 })
                    {
                        double cx = s * x, cz = -deep + U(6), r = U(4); int y0 = P, y1 = top - U(8); if (x < U(18) && dw > U(18)) cx = s * (U(18));
                        q.Box((int)(cx - r - U(1)), y0, (int)(cz - r - U(1)), (int)(cx + r + U(1)), y0 + U(3), (int)(cz + r + U(1)), trim);
                        Lathe(q, cx, cz, new[] { y0 + U(3), r + 0.6, y0 + U(5), r, y0 + (y1 - y0) * 0.4, r, y1 - U(5), r * 0.86, y1 - U(5), r + 0.4, y1 - U(3), r + 0.6 }, trim);
                        q.Box((int)(cx - r - U(1)), y1 - U(3), (int)(cz - r - U(1)), (int)(cx + r + U(1)), y1, (int)(cz + r + U(1)), trim);
                    }
                q.Box(-half, top - U(8), -deep, half, top - U(3), 0, wall); q.Box(-half, top - U(8), -deep - 1, half, top - U(6), -deep, trim); Balcony(half, deep);
            }
            if (kind == 2)
            {
                int half = Min(front.L / 2 - U(2), U(70)), deep = U(52); q.Box(-half, 0, -deep, half, P, 0, plinth);
                int cs = U(8); for (int x = -half; x < half; x += cs) for (int z = -deep; z < 0; z += cs) if (((x + 4096) / cs + (z + 4096) / cs) % 2 == 0) q.Box(x, P - 1, z, Min(half, x + cs), P, Min(0, z + cs), plinth2);
                q.Box(-half - 1, P - U(3), -deep - 1, half + 1, P - 1, 0, plinth2); int way = U(22); Flight(q, way, deep + 1, P);
                int w = U(4); Rail(q, -half, -deep, -way, -deep + w, P, 0); Rail(q, way, -deep, half, -deep + w, P, 0); Rail(q, -half, -deep, -half + w, 0, P, 0); Rail(q, half - w, -deep, half, 0, P, 0);
                foreach (int s in new[] { -1, 1 }) foreach (int x in new[] { way + U(2), half - U(2) }) { Lathe(q, s * x, -deep + U(2), Smooth(new[] { P + U(17), 1.6 * u + 0.4, P + U(19), U(3) * 1.0, P + U(23), U(4) * 1.0, P + U(26), U(3) * 1.0 }), g.C(0xa9603f)); Ball(q, s * x, P + U(29), -deep + U(2), U(5), U(4), U(5), g.C(0x4e7a3c)); }
                if (balcony) { Balcony(dw, U(18)); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < U(14); i++) q.Box(s * (dw - U(4)) - U(2), top - U(3) - U(12) + i * U(12) / Max(1, U(14)), -i - 1, s * (dw - U(4)) + U(2), top - U(3), -i, trim); }
            }
            if (kind == 3)
            {
                int half = front.L / 2, deep = U(38); q.Box(-half, P - U(4), -deep, half, P, 0, wood[1]); for (int x = -half; x < half; x += U(4)) q.Box(x, P - 1, -deep, x + 1, P, 0, wood[2]);
                int posts = Max(2, (int)Round(half * 2.0 / (2.6 * B))) | 1, y1 = Min(P + U(46), top - U(12)), way = U(18);
                for (int i = 0; i <= posts; i++) { int x = Min(half - U(5), -half + i * (2 * half - U(5)) / posts); q.Box(x, 0, -deep, x + U(5), y1, -deep + U(5), wood[0]); for (int k = 1; k < U(9); k++) { q.Box(x + U(5) + k - 1, y1 - U(9) + k, -deep + U(1), x + U(5) + k, y1, -deep + U(4), wood[1]); q.Box(x - k, y1 - U(9) + k, -deep + U(1), x - k + 1, y1, -deep + U(4), wood[1]); } }
                q.Box(-half, y1 - U(1), -deep - 1, half, y1 + U(4), -deep + U(5) + 1, wood[1]); Rail(q, -half, -deep, -way, -deep + U(3), P, 2); Rail(q, way, -deep, half, -deep + U(3), P, 2); Rail(q, -half, -deep, -half + U(3), 0, P, 2); Rail(q, half - U(3), -deep, half, 0, P, 2);
                for (int i = 0; i < deep + U(6); i++) { int y = y1 + U(4) + (deep + U(6) - 1 - i) * U(12) / (deep + U(6)); q.Box(-half - U(4), y - U(1), -i - 1, half + U(4), y + U(3), -i, i % U(6) == 0 ? roof2 : roof); }
                Flight(q, way, deep, P);
            }
        }

        // ---- glass annex ----
        void Conservatory()
        {
            var f = glasshouse; if (f == null) return; var q = f.G.At(ghFrom, 0, 0); int L = ghLen, O = ghOut, low = P + U(9), y1 = P + Min(U(42), H - U(20)), y2 = P + H - U(7), pw = U(4); byte post = style == 0 || style == 1 || style == 6 ? wood[0] : trim, pane = glass == 0 ? (byte)0 : glass; byte cross = style == 0 || style == 1 || style == 6 ? wood[1] : trim;
            q.Box(0, 0, -O, L, P, 0, plinth); q.Box(-1, P - U(2), -O - 1, L + 1, P, 0, plinth2); int cs = U(8); for (int x = 0; x < L; x += cs) for (int z = -O; z < 0; z += cs) q.Box(x, P - 1, z, Min(L, x + cs), P, Min(0, z + cs), (x / cs + (z + 4096) / cs) % 2 == 0 ? plinth2 : wains);
            void Side(Pen s, int len, bool slope)      // a wall of posts and glass; the front at z = 0 looks to -z
            {
                int n = Max(1, (int)Round(len / (1.6 * B)));
                s.Box(0, P, 0, len, low, pw, plinth); s.Box(0, low - U(2), -1, len, low, pw, plinth2);
                for (int i = 0; i <= n; i++) { int x = Min(len - pw, i * (len - pw) / n); int up = slope ? y1 + (y2 - y1) * x / len : y1; s.Box(x, low, 0, x + pw, up, pw, post); }
                for (int x = 0; x < len; x++)
                {
                    int up = slope ? y1 + (y2 - y1) * x / len : y1; s.Box(x, up - U(3), 0, x + 1, up, pw, cross); int w = (len - pw) / n, k = x % Max(1, w); bool bar = u == 1 && Abs(k - pw - (w - pw) / 2) < 1; int mid = pw / 2;
                    if (k < pw) continue;
                    for (int y = low; y < up - U(3); y++)
                    {
                        // carved garland under the beam, bars, glass
                        double t = (k - pw + 0.5) / Max(1, w - pw), arch = up - U(3) - U(9) * (0.35 + 0.65 * Pow(Abs(2 * t - 1), 1.6)); bool lace = u > 0.3 && y > arch && !slope;
                        if (lace) { if (y < arch + 1.6 || (k + y) % U(4) < U(2) * 0.8) s.Box(x, y, U(1), x + 1, y + 1, Max(U(1) + 1, pw - U(1)), cross); }
                        else if (bar || Abs(y - low - U(20)) < 0.6) s.Set(x, y, mid, cross); else if (pane != 0) s.Set(x, y, mid, pane);
                    }
                }
            }
            Side(q.At(0, 0, -O), L, false);
            // ends: they climb to the house
            for (int e = 0; e < 2; e++)
            {
                var s = e == 0 ? q.At(0, 0, -O, 1, true) : q.At(L, 0, -O, 3); Side(s, O, true);
            }
            int bars = Max(2, (int)Round(L / (0.75 * B)));
            for (int i = 0; i < O + U(4); i++)
            {
                int z = -O - U(4) + i, y = y1 + (y2 - y1) * Max(0, i - U(4)) / O; int yn = y1 + (y2 - y1) * Max(0, i + 1 - U(4)) / O;
                for (int x = -U(2); x < L + U(2); x++) { bool b = (x + U(2)) * bars / (L + 2 * U(2)) != (x + 1 + U(2)) * bars / (L + 2 * U(2)) || x < 0 || x >= L || i < U(2); if (b) q.Box(x, y, z, x + 1, Max(y + U(2), yn + 1), z + 1, cross); else if (pane != 0) q.Box(x, y, z, x + 1, Max(y + 1, yn), z + 1, pane); }
            }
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
    static double Sq(double v) => v * v;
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
    /// <summary>
    /// Nothing hangs in the air: crumbs (up to max voxels that touch nothing by a face) go away; bigger loose pieces, up to
    /// tie voxels, are tied when they touch the rest by an edge or a corner or stand one voxel away, and else fall on what is below.
    /// </summary>
    static void Crumbs(GeneratedShape s, int max = 6, int tie = 1600, bool fall = true)
    {
        int[] dx = { 1, -1, 0, 0, 0, 0 }, dy = { 0, 0, 1, -1, 0, 0 }, dz = { 0, 0, 0, 0, 1, -1 };
        var thin = new List<(int x, int y, int z)>();       // a small piece always has a voxel with two neighbours or fewer
        int low = int.MaxValue;
        s.Visit((x, y, z, c) =>
        {
            if (y < low) low = y; int n = 0; for (int i = 0; i < 6 && n < 3; i++) if (s.Get(x + dx[i], y + dy[i], z + dz[i]) != 0) n++;
            if (n < 3) thin.Add((x, y, z));
        });
        if (thin.Count > 1000000) tie = max;
        static long Key(int x, int y, int z) => ((long)(x + 100000) << 40) + ((long)(y + 100000) << 20) + z + 100000;
        var body = new HashSet<long>(); var mine = new HashSet<long>(); var piece = new List<(int x, int y, int z)>(); var links = new List<(int x, int y, int z, byte c)>();
        for (int pass = 0; pass < 8; pass++)
        {
            body.Clear(); links.Clear(); bool fell = false; int seeds = thin.Count;
            for (int t = 0; t < seeds; t++)
            {
                var v = thin[t]; if (s.Get(v.x, v.y, v.z) == 0 || body.Contains(Key(v.x, v.y, v.z))) continue;
                piece.Clear(); mine.Clear(); piece.Add(v); mine.Add(Key(v.x, v.y, v.z)); bool loose = true;
                for (int q = 0; q < piece.Count && loose; q++)
                    for (int i = 0; i < 6 && loose; i++)
                    {
                        int x = piece[q].x + dx[i], y = piece[q].y + dy[i], z = piece[q].z + dz[i];
                        if (s.Get(x, y, z) == 0 || !mine.Add(Key(x, y, z))) continue;
                        loose = !body.Contains(Key(x, y, z)) && piece.Count < Math.Max(max, tie); piece.Add((x, y, z));
                    }
                if (loose && piece.Count <= max) { foreach (var (x, y, z) in piece) s.Set(x, y, z, 0); continue; }
                if (loose && !piece.Exists(w => w.y <= low + 1) && !Link() && fall && Fall()) { fell = true; thin.Add(piece[0]); }      // what stands on the ground may stay apart
                foreach (var (x, y, z) in piece) body.Add(Key(x, y, z));
            }
            foreach (var (x, y, z, c) in links) s.Set(x, y, z, c);
            if (links.Count == 0 && !fell) break;
        }
        bool Link()
        {
            for (int far = 2; far <= 3; far++)
                foreach (var (x, y, z) in piece)
                {
                    byte c = s.Get(x, y, z);
                    for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) for (int k = -1; k <= 1; k++)
                            {
                                if (i * i + j * j + k * k != far || s.Get(x + i, y + j, z + k) == 0 || mine.Contains(Key(x + i, y + j, z + k))) continue;
                                if (j != 0) links.Add((x, y + j, z, c)); else links.Add((x + i, y, z, c));
                                if (far == 3) links.Add((x + i, y + j, z, c));
                                return true;
                            }
                }
            foreach (var (x, y, z) in piece)
                for (int i = 0; i < 6; i++)
                    if (s.Get(x + 2 * dx[i], y + 2 * dy[i], z + 2 * dz[i]) != 0 && !mine.Contains(Key(x + 2 * dx[i], y + 2 * dy[i], z + 2 * dz[i]))) { links.Add((x + dx[i], y + dy[i], z + dz[i], s.Get(x, y, z))); return true; }
            return false;
        }
        bool Fall()
        {
            int far = 48, down = far, foot = int.MaxValue; foreach (var w in piece) foot = Math.Min(foot, w.y);
            foreach (var (x, y, z) in piece)
                for (int i = 1; i < down; i++) if (s.Get(x, y - i, z) != 0 && !mine.Contains(Key(x, y - i, z))) { down = i; break; }
            down = Math.Min(down, foot - low + 1); if (down >= far || down < 2) return false;
            var was = new List<byte>(); foreach (var (x, y, z) in piece) { was.Add(s.Get(x, y, z)); s.Set(x, y, z, 0); }
            for (int i = 0; i < piece.Count; i++) { var (x, y, z) = piece[i]; piece[i] = (x, y - down + 1, z); s.Set(x, y - down + 1, z, was[i]); }
            return true;
        }
    }
}
