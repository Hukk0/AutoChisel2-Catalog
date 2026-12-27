using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class GreenhouseGenerator : IShapeGenerator
{
    public string Name => "Greenhouse";
    public string DisplayName => Lang.L("Greenhouse", "Теплица");
    public string Description => Lang.L(
        "Greenhouses built by the rules of the game: at full size the inside counts as a greenhouse room and crops get +5 °C. The glass is thick enough to be a wall, every section is at most 14 blocks long, the beds are left free. Put real doors into the openings, they close the room. Materials are real blocks of the game. The smaller scales are models without that effect.",
        "Теплицы по правилам игры: в полный рост внутри получается комната-теплица, и грядкам идёт +5 °C. Стекло достаточно толстое, чтобы считаться стеной, секции не длиннее 14 блоков, места под грядки пустые. В проёмы поставьте обычные двери, они закрывают комнату. Материалы — настоящие блоки игры. Меньшие масштабы — макеты, они теплицей не считаются.");

    static readonly string[] Kinds = {
        "Span|Gabled glasshouse|Двускатная теплица", "Victorian|Victorian glasshouse|Викторианская с фонарём", "LeanTo|Lean-to at a wall|Пристенная односкатная", "ThreeQuarter|Three-quarter span at a wall|Пристенная с коротким задним скатом", "Orangery|Orangery|Оранжерея с каменными арками", "PalmHouse|Palm house|Пальмовая оранжерея", "WinterGarden|Winter garden hall|Зимний сад с высоким нефом", "Cross|Cross-shaped with a lantern|Крестовая с фонарём",
        "Conservatory|Conservatory at a house wall|Зимний сад у стены дома", "Dome|Round, with a dome|Круглая с куполом", "Octagon|Octagonal pavilion|Восьмигранный павильон", "Geodesic|Geodesic dome|Геодезический купол", "Tunnel|Tunnel|Арочная", "Gothic|Pointed arch|Стрельчатая арочная", "Venlo|Dutch, several roofs|Голландская с несколькими крышами", "Mansard|Mansard roof|С ломаной крышей", "Tent|Tent down to the ground|Шалаш до самой земли" };
    static readonly string[] Scales = { "Full|Full size, works as a greenhouse|В полный рост, работает как теплица", "Half|Half size 1:2, model|Половина 1:2, макет", "Table|Table model 1:4|Макет на стол 1:4", "Mini|Miniature 1:8|Миниатюра 1:8" };
    static readonly string[] Slopes = { "Auto|As the kind has it|Как у вида", "Low|Low, 1 : 2|Пологая, 1 : 2", "Middle|45°|45°", "Steep|Steep, 2 : 1|Крутая, 2 : 1" };
    static readonly string[] Plinths = { "Auto|As the kind has it|Как у вида", "None|Glass down to the ground|Стекло до земли", "Low|Half a block|Полблока", "One|1 block|1 блок", "Two|2 blocks|2 блока" };
    static readonly string[] Panes = { "Auto|As the kind has it|Как у вида", "Narrow|Narrow panes|Узкие стёкла", "Wide|Two panes per block|По два стекла на блок", "Large|Large panes|Большие стёкла", "Small|Small panes|Мелкая расстекловка", "Arched|Narrow with round tops|Узкие с арочками", "Pointed|Narrow with pointed tops|Узкие стрельчатые", "Diamond|Leaded diamonds|Ромбики в свинце" };
    static readonly string[] Doors = { "Auto|Opening to suit the width|Проём по ширине", "One|Opening for one door, 1 x 2|Проём под одну дверь 1 × 2", "Two|Opening for two doors, 2 x 2|Проём под две двери 2 × 2", "Closed|Chiselled door, does not open|Дверь из чизла, не открывается", "None|No way in|Без входа" };
    static readonly string[] Ways = { "One|At one end|С одного конца", "Both|At both ends|С обоих концов" };
    static readonly string[] Porches = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Hood|Small glass roof over the door|Стеклянный навес над дверью", "Portico|Portico on columns|Портик на столбиках" };
    static readonly string[] Tops = { "Auto|As the kind has it|Как у вида", "None|None|Нет", "Finials|Finials|Шпили по концам", "Crest|Iron lace along the ridge|Кованый гребень", "Both|Finials and iron lace|Шпили и гребень", "Vane|Weather vane|Флюгер" };
    static readonly string[] Insides = { "Beds|Paths and free beds level with the ground|Дорожки и грядки вровень с землёй", "Raised|Raised beds, one block of soil goes in|Высокие грядки, внутрь кладётся блок земли", "Water|Raised beds and a tank for water|Высокие грядки и бак для воды", "Shelves|Shelves with pots and tools|Стеллажи с горшками и инструментом", "Paved|Only a paved floor|Только мощёный пол", "Empty|Nothing|Ничего" };
    const string Frames = "Auto Plaster Chalk Lead Iron Steel Copper Bronze BlackBronze OldCopper DaubGreen GreenMarble Oak Birch Larch Pine Acacia Walnut Ebony Redwood Cypress Aged";
    const string Stones = "Auto RedBrick OrangeBrick TanBrick BrownBrick CreamBrick BlackBrick Clinker Chalk ChalkBricks ChalkCobble Limestone LimeBricks Sandstone SandBricks Granite GraniteBricks GraniteCobble Andesite AndesiteBricks Basalt Travertine WhiteMarble Plaster";
    const string Glasses = "Glass Quartz GreenGlass BlueGlass VioletGlass RedGlass YellowGlass BrownGlass SmokyGlass PinkGlass VintageGlass";

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Greenhouse", "Теплица", Kinds), Menu("scale", "Scale", "Масштаб", Scales), Slider("width", "Width inside, blocks (0: as the kind)", "Ширина внутри, блоков (0 — как у вида)", 0, 0, 14), Slider("length", "Length inside, blocks (0: as the kind). Longer than 14 is divided into sections", "Длина внутри, блоков (0 — как у вида). Длиннее 14 делится на секции", 0, 0, 59),
        Slider("high", "Height of the glass walls, blocks (0: as the kind)", "Высота стен, блоков (0 — как у вида)", 0, 0, 8), Menu("slope", "Roof slope", "Уклон крыши", Slopes), Menu("plinth", "Low wall under the glass", "Цоколь под стеклом", Plinths), Menu("panes", "Panes", "Переплёт", Panes),
        Menu("door", "Way in", "Вход", Doors), Menu("ways", "Doors", "Двери", Ways), Menu("porch", "Over the door", "Над входом", Porches), Menu("top", "On the ridge", "На коньке", Tops), Check("vents", "Raised roof windows", "Приподнятые форточки на крыше", true), Menu("inside", "Inside", "Внутри", Insides),
        Menu("frame", "Frame", "Каркас", Some(Frames)), Menu("glass", "Glass", "Стекло", Some(Glasses)), Menu("trim", "Coloured panes on top", "Цветные стёкла сверху", Some("Auto " + Glasses)), Menu("stone", "Stone of the low wall", "Камень цоколя", Some(Stones)), Menu("cap", "Stone trim", "Каменная отделка", Some(Stones)), Menu("path", "Paths", "Дорожки", Some(Stones)), Menu("metal", "Ridge, finials, fittings", "Конёк, шпили, фурнитура", Some(Frames)), Check("mirror", "Mirrored", "Зеркально", false) };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var pen = new Pen(a["scale"]); new House(a, pen).Build();
        pen.S.BlockAligned = a["scale"] == 0; GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());
        return pen.S;
    }

    // ---- the house: x goes across, z along it, the front looks to -z. Counted in voxels from the inner corner; the walls stand in the cells round it. ----
    sealed class House
    {
        readonly Args a; Pen g; readonly int Q, U, H, kind; int W, L, Hw, WX, LZ, E0, nx, nz, ph, slope, cap;
        bool[,] plan; bool polar; double R, C; int faces;                     // round plans: radius, middle, number of flat sides
        int[,] top, eave, purl; byte[,] rib, gab, solid; bool[,] flat, vent;   // per column of voxels, moved by U
        readonly bool[] masonry = new bool[4]; readonly List<int> splits = new List<int>(); readonly List<(int side, int lo, int hi)> doors = new List<(int, int, int)>();
        readonly List<(int x, int z0, int z1, int y, bool alongX)> ridges = new List<(int, int, int, int, bool)>(); readonly List<(int x, int z, int y)> tips = new List<(int, int, int)>();
        int ny; int[,,] vol; int[,,,] layer; bool[,,] room, shut; byte[,,] cut; bool closed; int pane; byte F, G, T, S, P, M, D, SC;
        int V(int f, int h, int q, int m) => g.V(f, h, q, m);
        int B(double b) => (int)Round(b * U);
        public House(Args a, Pen p) { this.a = a; g = p; Q = p.Q; U = p.U; H = U / 2; kind = a["kind"]; }

        // ---- sizes ----
        void Size(int w, int l, int h)
        {
            W = a["width"] > 0 ? Max(3, a["width"]) : w; if (kind > 7 && kind < 12) W = Max(5, W); if (kind != 2 && kind != 3 && kind != 14) { if (a["door"] == 1 && (W & 1) == 0) W--; if (a["door"] == 2 && (W & 1) == 1) W++; } L = a["length"] > 0 ? Max(3, a["length"]) : l; Hw = a["high"] > 0 ? a["high"] : h; slope = a["slope"] > 0 ? a["slope"] : slope;
        }
        void Start()
        {
            if (polar && a["door"] != 4) Hw = Max(Hw, 2); if (!polar && a["door"] != 4 && kind != 12 && kind != 13 && kind != 16) Hw = Max(Hw, 2);
            WX = W * U; LZ = L * U; E0 = Hw * U; nx = WX + 2 * U; nz = LZ + 2 * U; C = WX / 2.0;
            top = new int[nx, nz]; eave = new int[nx, nz]; purl = new int[nx, nz]; rib = new byte[nx, nz]; gab = new byte[nx, nz]; solid = new byte[nx, nz]; flat = new bool[nx, nz]; vent = new bool[nx, nz];
            if (plan == null) { plan = new bool[W, L]; for (int i = 0; i < W; i++) for (int j = 0; j < L; j++) plan[i, j] = true; }
        }
        /// <summary>Sections of at most 14 blocks with a glass wall between them.</summary>
        void Sections(int from, int to) { int n = (to - from + 1 + 14) / 15, free = to - from - (n - 1), z = from; for (int i = 0; i + 1 < n; i++) { z += free * (i + 1) / n - free * i / n; splits.Add(z++); } }
        double Pitch => slope == 1 ? 0.5 : slope == 3 ? 2 : 1;
        /// <summary>Straight slope: how high the roof is over the eaves, e voxels in; a flat one begins half a block up, so that every block of it stays thick enough.</summary>
        double Straight(double e) => slope == 1 ? H + e * 0.5 : e * Pitch;
        /// <summary>Takes the roof lower until the inside is not higher than the game allows for one room.</summary>
        void Fit(Func<double> rise) { while (Hw + rise() > 13 && slope > 1) slope--; while (Hw + rise() > 13 && Hw > 1) Hw--; }

        // ---- roofs ----
        /// <summary>Rafters and bars: the same on both halves, m counts from the nearer end.</summary>
        int Bar(int m)
        {
            if (Q > 1) return m % 4 == 3 ? 1 : 0; int t = m & 15; if (t == 0 && m > 0 || t == 15) return 2;
            switch (pane) { case 2: return t == 7 || t == 8 ? 1 : 0; case 3: return 0; default: return t == 5 || t == 10 ? 1 : 0; }
        }
        /// <summary>A roof over cells x0..x1, z0..z1. axis 0: the ridge runs along z, 1: along x, 2: falls to all sides, 3: rises to +x. rise(e): height over y0, e voxels in from the eaves.</summary>
        void Roof(double cx0, double cz0, double cx1, double cz1, int axis, int y0, Func<double, double> rise, int gables = -1)
        {
            int x0 = B(cx0), z0 = B(cz0), x1 = B(cx1), z1 = B(cz1), most = axis == 3 ? x1 - x0 : axis == 0 ? (x1 - x0 + 1) / 2 : axis == 1 ? (z1 - z0 + 1) / 2 : (Min(x1 - x0, z1 - z0) + 1) / 2;
            var h = new int[most + 2]; var line = new int[most + 2]; double arc = 0; int step = Q > 1 ? 1000 : 16;
            for (int e = 1; e <= most; e++) { double was = rise(e - 1), now = rise(e), len = Sqrt(1 + Sq(now - was)); h[e] = y0 + (int)Floor(now + 1e-6); if (e > 1 && (int)((arc + len) / step) > (int)(arc / step)) line[e] = y0 + (int)Floor(was + (now - was) * ((int)((arc + len) / step) * step - arc) / len); arc += len; }
            int g0 = gables >= 0 ? gables : axis == 0 ? 5 : axis == 1 ? 10 : axis == 3 ? 13 : 0;
            for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++)
                {
                    int dx = Min(x - x0, x1 - 1 - x) + 1, dz = Min(z - z0, z1 - 1 - z) + 1, e = axis == 0 ? dx : axis == 1 ? dz : axis == 3 ? x - x0 + 1 : Min(dx, dz), i = x + U, k = z + U;
                    if (h[e] <= top[i, k]) continue;
                    bool along = axis == 0 || axis == 3 || axis == 2 && dx < dz; int s = along ? dz : dx, r = Bar(s - 1);
                    if (axis == 2 && Abs(dx - dz) < V(2, 1, 1, 1)) r = 2;
                    top[i, k] = h[e]; eave[i, k] = y0; rib[i, k] = (byte)r; gab[i, k] = (byte)g0; purl[i, k] = line[e]; solid[i, k] = 0;
                    int bay16 = (s - 1) / 16, at = (s - 1) & 15; vent[i, k] = vents && Q < 2 && axis != 2 && most > V(40, 20, 0, 0) && (bay16 & 1) == 1 && at > 0 && at < 15 && e > most - V(24, 14, 0, 0) && e < most - V(6, 4, 0, 0) && (axis != 3 || e < most - 8);
                }
        }
        /// <summary>A roof over a round or many-sided plan; e: how far in from the wall.</summary>
        void RoundRoof(int y0, Func<double, double> rise, int ribs, double hole = 0)
        {
            for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++)
                {
                    double r = Out(i - U + 0.5, k - U + 0.5, out double an, out double rr), e = R - r; if (e <= 0) continue; double t = rise(e + 0.5);
                    top[i, k] = y0 + (int)Floor(t); eave[i, k] = y0; gab[i, k] = 0; double w = an / (2 * PI) * ribs, away = Abs(w - Round(w)) * 2 * PI / ribs * rr;
                    if (faces > 0) { Side(i - U + 0.5, k - U + 0.5, out double u, out double half); bool back = bay && k - U >= C; double hip = back ? 99 : half - Abs(u), at = back ? half - u : R * Tan(PI / faces) - Abs(u); rib[i, k] = Q > 1 ? back ? (byte)Bar(Max(0, (int)at)) : (byte)(hip < (Q == 2 ? 0.95 : 0.75) || Q == 2 && Abs(u) < 0.6 && r > 3 ? 1 : 0) : hip < V(2, 1, 1, 1) ? (byte)2 : (byte)Bar(Max(0, (int)at)); }
                    else rib[i, k] = away < (Q > 1 ? 0.5 : 1.0) && rr > V(12, 6, 3, 2) ? (byte)2 : (byte)0;
                    if (rr <= V(12, 6, 3, 2) && faces == 0) rib[i, k] = (byte)(rr > V(10, 4, 2, 1) ? 2 : 0);
                }
            int step = Q > 1 ? 1000 : 16; double arc = 0; for (double e = 0.5; e < R; e++) { double len = Sqrt(1 + Sq(rise(e + 0.5) - rise(e - 0.5 < 0 ? 0 : e - 0.5))); if ((int)((arc + len) / step) > (int)(arc / step) && R - e > V(12, 6, 3, 2) && e > V(5, 3, 1, 1)) Ring(R - e, y0 + (int)Floor(rise(e))); arc += len; }
        }
        void Ring(double r, int y) { for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++) if (Abs(Out(i - U + 0.5, k - U + 0.5, out _, out _) - r) <= 0.6) purl[i, k] = y; }
        /// <summary>Distance from the middle, measured to the sides of a many-sided plan; an: angle from the front.</summary>
        double Out(double x, double z, out double an, out double rr)
        {
            double dx = x - C, dz = z - C; if (bay && dz > 0) { an = dx < 0 ? -PI / 2 : PI / 2; return rr = Abs(dx); }
            rr = Sqrt(dx * dx + dz * dz); an = Atan2(dx, -dz);
            // a round house has a flat piece of wall for the door
            if (faces == 0) { double ad = Abs(dz), way = ((W & 1) == 1 ? 0.5 : 1) * U + V(4, 2, 1, 1); if (Abs(dx) > way || a["door"] == 4 || dz > 0 && a["ways"] == 0 || ad < R * 0.6) return rr; return ad + (rr - ad) * Clamp((R * 0.9 - ad) / (R * 0.3), 0, 1); }
            double w = 2 * PI / faces, b = an - Round(an / w) * w; return rr * Cos(b);
        }
        bool Side(double x, double z, out double u, out double half)
        {
            double r = Out(x, z, out double an, out double rr), w = 2 * PI / faces, b = an - Round(an / w) * w; if (bay && z > C) { u = z - C; half = LZ - C; return true; } u = rr * Sin(b); half = r * Tan(w / 2); return true;
        }

        // ---- walls ----
        struct Spot { public int side, u, n, o, ix, iz; public bool corner; public double away; }
        bool In(int i, int j) => i >= 0 && j >= 0 && i < W && j < L && plan[i, j];
        static int Cell(int v, int u) => v >= 0 ? v / u : -((u - 1 - v) / u);
        /// <summary>The wall in front of a column of voxels: its side, the place u along it and how far out it is, counted from 1 at the inner face.</summary>
        bool Edge(int x, int z, out Spot s)
        {
            s = new Spot { o = 99 };
            if (polar)
            {
                double r = Out(x + 0.5, z + 0.5, out double an, out double rr); s.o = (int)Ceiling(r - R); if (s.o < 1 || s.o > U) return false; double k = (R - 0.7) / Max(1, r); s.ix = Clamp((int)Floor(C + (x + 0.5 - C) * k), 0, WX - 1); s.iz = Clamp((int)Floor(C + (z + 0.5 - C) * k), 0, LZ - 1);
                if (faces > 0) { Side(x + 0.5, z + 0.5, out double u, out double half); double at = R * Tan(PI / faces); s.n = (int)Round(at) * 2; s.u = Clamp((int)Floor(u + at), 0, s.n - 1); s.away = at - Abs(u); if (bay && Abs(Abs(an) - PI / 2) < PI / 8) { double on = z + 0.5 - C, end = LZ - C; s.n = (int)Round(at + end); s.u = Clamp((int)Floor(on + at), 0, s.n - 1); s.away = Min(on + at, end - on); } s.corner = s.away < V(3, 2, 1, 1); }
                else { int n = Max(8, (int)Round(2 * PI * R / 16 / 4) * 4); if (Q > 1) n = Max(8, (int)Round(2 * PI * R / 4 / 4) * 4); double w = an / (2 * PI) * n, f = w - Floor(w); s.n = 16; s.away = Min(f, 1 - f) * 2 * PI * R / n; s.u = (int)(f * 16); }
                return true;
            }
            int i = Cell(x, U), j = Cell(z, U); if (In(i, j)) return false;
            int bo = 99, bs = 0; void Try(int side, int o) { if (o >= bo) return; bo = o; bs = side; }
            if (In(i + 1, j)) Try(1, (i + 1) * U - x); if (In(i - 1, j)) Try(3, x - i * U + 1); if (In(i, j + 1)) Try(0, (j + 1) * U - z); if (In(i, j - 1)) Try(2, z - j * U + 1); s.o = bo; s.side = bs;
            if (s.o < 99)
            {
                bool alongZ = (s.side & 1) == 1; int di = s.side == 1 ? 1 : s.side == 3 ? -1 : 0, dj = s.side == 0 ? 1 : s.side == 2 ? -1 : 0, lo = alongZ ? j : i, hi = lo;
                bool Same(int q) => alongZ ? In(i + di, q) && !In(i, q) : In(q, j + dj) && !In(q, j);
                while (Same(lo - 1)) lo--; while (Same(hi + 1)) hi++; s.u = (alongZ ? z : x) - lo * U; s.n = (hi - lo + 1) * U;
                s.ix = s.side == 1 ? (i + 1) * U : s.side == 3 ? i * U - 1 : x; s.iz = s.side == 0 ? (j + 1) * U : s.side == 2 ? j * U - 1 : z; return true;
            }
            for (int di = -1; di < 2; di += 2) for (int dj = -1; dj < 2; dj += 2) if (In(i + di, j + dj))
                    {
                        int ox = di > 0 ? (i + 1) * U - x : x - i * U + 1, oz = dj > 0 ? (j + 1) * U - z : z - j * U + 1; int o = Max(ox, oz); if (o >= s.o) continue;
                        s.o = o; s.corner = true; s.side = di > 0 ? 1 : 3; s.ix = di > 0 ? (i + 1) * U : i * U - 1; s.iz = dj > 0 ? (j + 1) * U : j * U - 1; s.u = -1; s.away = Min(ox, oz); s.n = dj > 0 ? 0 : 2;
                    }
            return s.o < 99;
        }
        /// <summary>The wall round the house: low stone wall, sill, posts, panes, gutter; gables go up to the roof.</summary>
        void Walls()
        {
            int jamb = V(3, 2, 1, 1), head = V(4, 2, 1, 1), plate = V(5, 3, 1, 1), post = H + V(3, 1, 1, 0), sill = H + V(4, 2, 1, 1);
            for (int x = -U; x < WX + U; x++) for (int z = -U; z < LZ + U; z++)
                {
                    if (!Edge(x, z, out var s)) continue; int i = s.ix + U, k = s.iz + U, E = eave[i, k]; bool gable = !s.corner && !polar && (gab[i, k] >> s.side & 1) != 0; int hi = gable ? top[i, k] : E;
                    if (s.corner && !polar)
                    {
                        // two walls meet: stone goes on round the corner, otherwise a square post
                        int sz = s.n; if (masonry[s.side] || masonry[sz]) { Stone(x, z, s, masonry[s.side] ? s.side : sz, Max(top[i, k], E), true); continue; }
                        int low0 = Max(ph, hi < 1 ? V(9, 5, 2, 1) : 0), body = H + V(2, 1, 0, 0), sunk = (int)s.away;
                        for (int y = 0; y < low0; y++) if (s.o <= Reach(y)) g.Set(x, y, z, Low(y));
                        for (int y = low0; y < hi; y++) { bool foot = y < low0 + V(5, 3, 1, 1), cap1 = y >= hi - V(5, 3, 1, 1), neck = y >= hi - V(8, 5, 1, 1) && y < hi - V(7, 4, 1, 1); int reach = cap1 ? H + V(y >= hi - 2 ? 6 : 4, y >= hi - 1 ? 3 : 2, 1, 1) : foot || neck ? body + V(1, 1, 1, 0) : Q == 0 && s.o == body && sunk > 3 && sunk < body - 1 ? body - 1 : body; if (s.o <= reach && !(Q == 0 && s.o == body && sunk > 3 && sunk < body - 1 && !foot && !cap1 && !neck)) g.Set(x, y, z, F); } continue;
                    }
                    if (!polar && masonry[s.side]) { Stone(x, z, s, s.side, hi, false); continue; }
                    int w = polar ? x : (s.side & 1) == 0 ? x : z, near = 99; bool gap = false; (int side, int lo, int hi) door = default;
                    foreach (var d in doors) { bool here = polar ? (d.side == 0 ? z < C - R * 0.7 : z > C + R * 0.7) : d.side == s.side && (s.side != 1 && s.side != 3 || true); if (!here) continue; int away = w < d.lo ? d.lo - w : w >= d.hi ? w - d.hi + 1 : 0; if (away < near) { near = away; door = d; } }
                    gap = near == 0; int m = polar ? 0 : Min(s.u, s.n - 1 - s.u), bar = polar ? s.corner ? 2 : faces > 0 ? Bar(Min(s.u, s.n - 1 - s.u)) : Round16(s.away) : Bar(m), t = polar && faces == 0 ? s.u : m & 15;
                    if (!polar && Q > 1 && Bar(m) == 1) bar = 2; if (polar && Q > 1 && bar == 1) bar = 2;
                    int lintel = 2 * U + head; int limit = gable ? hi : E; if (limit < 1) { for (int y = 0; y < V(9, 5, 2, 1); y++) if (s.o <= Reach(y) && (Q < 2 || y < 2)) g.Set(x, y, z, Low(y)); continue; } if (near <= jamb + V(2, 1, 0, 0)) limit = Max(limit, Min(lintel + V(2, 1, 0, 0), limit + (polar ? 99 : 0)));
                    for (int y = 0; y < limit; y++)
                    {
                        byte c = G; int reach = H;
                        if (gap && y < 2 * U) { if (closed) { c = Leaf(w - door.lo, door.hi - door.lo, y, out reach); if (s.o <= reach) g.Set(x, y, z, c); } continue; }
                        if (near <= jamb && y < lintel) { if (s.o <= U) g.Set(x, y, z, F); continue; }
                        if (near == 0 && y >= 2 * U && y < lintel || near <= jamb + V(2, 1, 0, 0) && y >= 2 * U && y < lintel + V(2, 1, 0, 0) && near > jamb) { if (s.o <= U) g.Set(x, y, z, F); continue; }
                        if (y < ph) { c = Low(y); reach = Reach(y); }
                        else if (y < ph + V(2, 1, 1, 0)) { c = F; reach = sill; }
                        else if (gable && y >= hi - V(5, 3, 1, 1)) { c = F; reach = H + (y >= hi - V(2, 1, 1, 1) ? V(6, 3, 1, 1) : V(5, 2, 1, 1)); }
                        else if (gable ? y >= E - V(3, 2, 1, 1) && y < E : y >= E - plate) { c = F; reach = H + (y >= E - V(2, 1, 1, 1) ? V(6, 3, 1, 1) : V(4, 2, 1, 1)); if (gable) reach = H + V(4, 2, 1, 1); }
                        else if (Q < 2 && E > E0 + 2 && y < E && (y >= E0 - V(3, 2, 1, 1) && y < E0 || y > E0 && (E - y) % (2 * U) < V(2, 1, 1, 1) && y > E0 + U / 2)) { c = F; reach = H + V(3, 2, 1, 1); }
                        else if (bar == 2) { c = F; reach = post; }
                        else if (Q < 2 && Hw > 2 && !gable && E > 3 * U - 1 && y >= E - U - 1 && y < E - U + 1 - Q || Q < 2 && gable && y < E && Hw > 2 && y >= E - U - 1 && y < E - U + 1 - Q) { c = F; reach = H + V(2, 1, 0, 0); }
                        else if (gable && y >= E && Q < 2) { c = Fan(s.u + 0.5 - s.n / 2.0, y + 0.5 - E, hi - E, bar); if (c == F) reach = H + V(1, 0, 0, 0); }
                        else
                        {
                            int up = (gable ? E - V(3, 2, 1, 1) : E - plate) - y - 1, stage = Q < 2 && Hw > 2 && E > 3 * U - 1 ? U : 0; bool upper = stage > 0 && up < stage; if (upper) { } else if (stage > 0) up = E - U - 2 - y;
                            c = Pane(t, y, up, bar, upper || stage == 0); if (c == F) reach = H + V(1, 0, 0, 0);
                        }
                        if (s.o <= reach) g.Set(x, y, z, c);
                    }
                }
        }
        int Round16(double away) => Q > 1 ? (away < 0.6 ? 1 : 0) : away < 1.05 ? 2 : Abs(away - 5.5) < 0.55 && pane != 3 ? 1 : 0;
        /// <summary>What a pane shows: t its place in the 16 voxels between two posts, up: how far below the upper edge.</summary>
        byte Pane(int t, int y, int up, int bar, bool upper)
        {
            byte glass = upper && SC != 0 ? SC : G; if (Q > 1) return bar > 0 ? F : glass;
            switch (pane)
            {
                case 4: if ((y - ph) % 8 == 1) return F; break;
                case 5: case 6: { double d = Abs(t - 7.5); if (d < 7) { int spring = 8 + (pane == 6 ? 3 : 0) - 0, h = Rise(pane == 5 ? 2 : 3, 7, d); int at = spring - 1 - up; if (up < spring && at >= h) return at < h + 1 + (d > 5 ? 2 : 0) ? F : SC != 0 ? SC : G; } break; }
                case 7: return (t + y & 7) == 0 || (t - y & 7) == 0 ? F : glass;
            }
            return bar > 0 ? F : glass;
        }
        /// <summary>The gable over the eaves: a sunburst of bars.</summary>
        byte Fan(double dx, double dy, double h, int bar)
        {
            if (pane == 7) return ((int)Floor(dx) + (int)dy & 7) == 0 || ((int)Floor(dx) - (int)dy & 7) == 0 ? F : G; if (pane == 3) return G;
            double r = Sqrt(dx * dx + dy * dy), r1 = V(16, 9, 4, 2), an = Atan2(dy, Abs(dx)), w = PI / 8; if (Abs(r - r1) < 0.75 || Abs(r - r1 * 2.5) < 0.75) return F; if (r < r1) return SC != 0 ? SC : G;
            double b = an - Round(an / w) * w; return r * Abs(Sin(b)) < 0.62 ? F : G;
        }
        int Reach(int y) { if (y < V(3, 2, 0, 0)) return U - V(1, 0, 0, 0); return y >= ph - V(2, 1, 1, 0) ? U - V(1, 0, 0, 0) : U - V(3, 1, 1, 0); }
        byte Low(int y) => y >= ph - V(2, 1, 1, 0) && ph > 2 ? T : S;
        /// <summary>A door leaf that stays shut: frame, panels below, panes above.</summary>
        byte Leaf(int u, int w, int y, out int reach)
        {
            int one = w > U + 1 ? w / 2 : w, t = u % one, m = Min(t, one - 1 - t), rail = V(2, 1, 1, 1); reach = H + V(1, 1, 0, 0); bool low = y < U * 3 / 4;
            if (m < rail || y < rail + V(1, 0, 0, 0) || y >= 2 * U - rail || Abs(y - U * 3 / 4) < rail) { if (Q < 2 && y >= U - 2 && y < U + 2 && (w > one ? Abs(u - w / 2.0 + 0.5) < 3 && Abs(u - w / 2.0 + 0.5) > 1 : t == 1)) { reach = H + 3; return M; } return D; }
            if (low) { reach = H; return D; } reach = H; return Q < 2 && (Abs(t - one / 2.0 + 0.5) < 0.6 || (y - U * 3 / 4) % V(6, 4, 9, 9) == 0) ? D : G;
        }
        /// <summary>A stone wall: the one a lean-to stands at, and the arcades of the orangery.</summary>
        void Stone(int x, int z, Spot s, int side, int hi, bool corner)
        {
            if (kind == 4) { Arcade(x, z, s, side, hi, corner); return; }
            int thick = V(13, 7, 3, 2), over = V(6, 3, 1, 1), capH = V(4, 2, 1, 1); hi += over;
            for (int y = 0; y < hi; y++)
            {
                int reach = thick; byte c = S; bool cap = y >= hi - capH; if (cap) { c = T; reach = U; } else if (y < V(6, 3, 1, 1)) reach = U;
                if (!corner && !cap && Q < 2) { int m = Min(s.u, s.n - 1 - s.u) % (4 * U); if (m < V(5, 3, 0, 0) || m >= 4 * U - V(5, 3, 0, 0)) reach = U; }
                if (corner && s.o <= U) reach = U; if (s.o <= reach && (s.o > 0)) g.Set(x, y, z, c);
            }
        }
        void Arcade(int x, int z, Spot s, int side, int hi, bool corner)
        {
            int corn = V(7, 4, 2, 1), pw = V(5, 3, 1, 1), n = s.n, w = (side & 1) == 0 ? x : z, near = 99; (int side, int lo, int hi) door = default; if (!corner) foreach (var q in doors) if (q.side == side) { int away = w < q.lo ? q.lo - w : w >= q.hi ? w - q.hi + 1 : 0; if (away < near) { near = away; door = q; } }
            int bays = Max(1, (int)Round(n / (double)U / 2.7)); if ((side & 1) == 0 && (bays & 1) == 0) bays = Max(1, bays - 1); double at = 0, bw = 0; int b = 0, l0 = 0, l1 = n;
            if (!corner) { int m = s.u; for (b = 0; b < bays; b++) { l0 = n * b / bays; l1 = n * (b + 1) / bays; if (b >= bays - b) { l0 = n - n * (bays - b) / bays; l1 = n - n * (bays - b - 1) / bays; } if (m < l1) break; } at = m - (l0 + l1) / 2.0 + 0.5; bw = (l1 - l0) / 2.0 - pw; }
            for (int y = 0; y < hi; y++)
            {
                byte c = S; int reach = H + V(3, 1, 1, 0); int fromTop = hi - 1 - y;
                if (fromTop < corn) { c = T; reach = U - (fromTop < V(3, 2, 1, 1) ? 0 : fromTop < V(5, 3, 1, 1) ? V(2, 1, 0, 0) : V(4, 2, 1, 0)); }
                else if (corner || Abs(at) > bw) { bool foot = y < ph + V(3, 1, 0, 0), head = fromTop < corn + V(4, 2, 1, 0); c = foot || head ? T : T; reach = U - (foot || head ? V(1, 0, 0, 0) : V(3, 1, 0, 0)); }
                else if (near == 0 && y < 2 * U) { if (closed) { c = Leaf(w - door.lo, door.hi - door.lo, y, out reach); if (s.o <= reach) g.Set(x, y, z, c); } continue; }
                else if (near <= V(3, 2, 1, 1) && y < 2 * U + V(4, 2, 1, 1)) { c = F; reach = U - V(2, 1, 0, 0); }
                else
                {
                    double d = Abs(at); int spring = hi - corn - V(5, 2, 1, 0) - (int)Ceiling(bw), ring = V(3, 2, 1, 0), foot = near <= V(3, 2, 1, 1) ? 0 : ph, over = y - spring; int open = Rise(2, bw, d), outer = Rise(2, bw, d, ring);
                    if (y < foot) { c = y >= foot - V(2, 1, 1, 0) ? T : S; reach = c == T ? U - V(2, 1, 0, 0) : H + V(4, 2, 1, 0); }
                    else if (over < 0 ? d > bw - 0.01 : over >= open) { bool arch = over < outer || over < 0; c = arch ? T : S; reach = arch ? H + V(5, 2, 1, 0) : H + V(3, 1, 1, 0); if (Q < 2 && d < V(2.01, 1.01, 0, 0) && over >= open && over < outer + V(2, 1, 0, 0)) { c = T; reach = H + V(7, 3, 1, 0); } }
                    else
                    {
                        double r = Sqrt(d * d + Sq(over + 0.5)), an = Atan2(over + 0.5, d); bool bar = over >= 0 ? Q < 2 && (Abs(r - bw * 0.42) < 0.7 || r > bw * 0.42 && r * Abs(Sin(an - Round(an / (PI / 6)) * (PI / 6))) < 0.6) : Q < 2 ? Abs(d - bw * 0.36) < 0.55 || (spring - y) % V(9, 6, 5, 9) == 0 : Q == 2 && (d < 0.6 || over == -1);
                        if (d > bw - V(2, 1, 0, 0) || over >= 0 && r > bw - V(1.6, 0.8, 0, 0) || over < 0 && over >= -V(2, 1, 0, 0)) bar = true; c = bar ? F : over >= 0 && SC != 0 ? SC : G; reach = H + (bar ? V(1, 0, 0, 0) : 0);
                    }
                }
                if (s.o <= reach) g.Set(x, y, z, c);
            }
            // the balustrade on top: pedestals over the pilasters, balusters between them
            int up = V(13, 7, 4, 2), back = V(3, 2, 1, 1), front = U - V(4, 2, 1, 1); if (s.o < back || s.o > front) return;
            bool ped = corner || Abs(at) > bw; double off = Abs(s.o - (back + front) / 2.0), span = (front - back) / 2.0;
            for (int y = 0; y < up; y++)
            {
                bool rail = y >= up - V(3, 2, 1, 1) || y < V(2, 1, 1, 0); double b2 = at - Floor(at / V(4, 3, 2, 2)) * V(4, 3, 2, 2); bool belly = Q == 0 && (y > 3 && y < 7 || y == 9), post = !rail && !ped && Q < 3 && (Q > 0 ? b2 < 1 : b2 < (belly ? 3 : 2) && (belly || b2 >= 0.5));
                if (ped || rail || post && off <= V(1.6, 0.6, 0.6, 0.6)) if (ped || off <= span - V(1, 0, 0, 0)) g.Set(x, hi + y, z, T);
            }
        }
        void Urn(int x, int z, int y)
        {
            if (Q > 1) { g.Box(x - 1, y, z - 1, x + 1, y + 4 - Q, z + 1, T); return; } int[] r = Q == 0 ? new[] { 3, 2, 1, 2, 4, 5, 5, 5, 4, 5 } : new[] { 2, 1, 2, 3, 2 };
            for (int i = 0; i < r.Length; i++) for (int dx = -r[i]; dx < r[i]; dx++) for (int dz = -r[i]; dz < r[i]; dz++) if (Sq(dx + 0.5) + Sq(dz + 0.5) < Sq(r[i]) + 0.3) g.Set(x + dx, y + i, z + dz, T);
        }
        double V(double f, double h, double q, double m) => Q == 0 ? f : Q == 1 ? h : Q == 2 ? q : m;

        // ---- the rule of the game: a block is a wall when a whole side of it (224 of 256 voxels) or the opposite one is there and half of the block is filled ----
        // Blocks which lie completely inside are the room; where one of them would touch a block that is no wall, it becomes glass itself.
        static readonly int[] DX = { -1, 1, 0, 0, 0, 0 }, DY = { 0, 0, -1, 1, 0, 0 }, DZ = { 0, 0, 0, 0, -1, 1 };
        bool[,] inner; int[,] whole;
        bool Holds(int x, int y, int z, int f)
        {
            if (x < 0 || y < 0 || z < 0 || x >= W + 2 || y >= ny || z >= L + 2) return false; if (shut[x, y, z]) return true;
            return vol[x, y, z] * 2 >= U * U * U && (layer[x, y, z, f] * 8 >= U * U * 7 || layer[x, y, z, f ^ 1] * 8 >= U * U * 7);
        }
        void Half(int x, int y, int z, int keep) { cut[x, y, z] = (byte)(keep + 1); vol[x, y, z] = U * U * H; for (int f = 0; f < 6; f++) layer[x, y, z, f] = f == keep ? U * U : f == (keep ^ 1) ? 0 : U * H; }
        void Seal()
        {
            whole = new int[nx, nz]; inner = new bool[nx, nz]; int most = 0;
            for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++)
                {
                    if (top[i, k] > 0) { inner[i, k] = true; whole[i, k] = top[i, k]; }
                    else if (Edge(i - U, k - U, out var s) && (polar || !s.corner))
                    {
                        bool stone = Back(k - U) || !polar && masonry[s.side], gable = !polar && (gab[s.ix + U, s.iz + U] >> s.side & 1) != 0; int thick = stone && kind != 4 ? V(13, 7, 3, 2) : H;
                        if (s.o <= thick) whole[i, k] = Back(k - U) ? top[Clamp(i, U, U + WX - 1), U + LZ - 1] : gable ? top[s.ix + U, s.iz + U] : eave[s.ix + U, s.iz + U];
                    }
                    if (Back(k - U) && k - U - LZ < V(13, 7, 3, 2)) whole[i, k] = Max(whole[i, k], top[Clamp(i, U, U + WX - 1), U + LZ - 1]);
                    most = Max(most, whole[i, k]);
                }
            ny = Max(3, (most + U - 1) / U); vol = new int[W + 2, ny, L + 2]; layer = new int[W + 2, ny, L + 2, 6]; room = new bool[W + 2, ny, L + 2]; shut = new bool[W + 2, ny, L + 2]; cut = new byte[W + 2, ny, L + 2];
            for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++)
                {
                    int cx = i / U, cz = k / U, mx = i % U, mz = k % U;
                    for (int cy = 0; cy < ny; cy++) { int t = Clamp(whole[i, k] - cy * U, 0, U); if (t == 0) break; vol[cx, cy, cz] += t; if (mx == 0) layer[cx, cy, cz, 0] += t; if (mx == U - 1) layer[cx, cy, cz, 1] += t; layer[cx, cy, cz, 2]++; if (t == U) layer[cx, cy, cz, 3]++; if (mz == 0) layer[cx, cy, cz, 4] += t; if (mz == U - 1) layer[cx, cy, cz, 5] += t; }
                }
            foreach (var d in doors) for (int w = d.lo / U; w < d.hi / U; w++) for (int y = 0; y < 2; y++) { if (d.side == 0) shut[w + 1, y, 0] = true; else if (d.side == 2) shut[w + 1, y, L + 1] = true; else shut[d.side == 1 ? 0 : W + 1, y, w + 1] = true; }
            var wait = new Queue<(int, int, int)>();
            for (int x = 1; x <= W; x++) for (int z = 1; z <= L; z++) for (int y = 0; y < ny; y++)
                    {
                        if (vol[x, y, z] != U * U * U) continue; bool all = true; for (int i = 0; i < U && all; i++) for (int k = 0; k < U && all; k++) all = inner[x * U + i, z * U + k] && solid[x * U + i, z * U + k] == 0;
                        if (all) { if (splits.Contains(z - 1)) Half(x, y, z, 4); else { room[x, y, z] = true; wait.Enqueue((x, y, z)); } }
                    }
            // a way through each glass wall between two sections
            foreach (int z in splits) { int lo = 99, hi = -1; for (int x = 1; x <= W; x++) if (cut[x, 0, z + 1] > 0) { lo = Min(lo, x); hi = Max(hi, x); } int n = hi - lo + 1, w = (n & 1) == 1 ? 1 : 2; if (n > 0) for (int x = lo + (n - w) / 2; x < lo + (n - w) / 2 + w; x++) for (int y = 0; y < 2; y++) shut[x, y, z + 1] = true; }
            while (wait.Count > 0)
            {
                var (x, y, z) = wait.Dequeue(); if (!room[x, y, z]) continue; bool ok = true;
                for (int f = 0; f < 6 && ok; f++) { if (f == 2 && y == 0) continue; int p = x + DX[f], q = y + DY[f], r = z + DZ[f]; ok = q < ny && room[p, q, r] || Holds(p, q, r, f ^ 1); }
                if (ok) continue; room[x, y, z] = false; for (int f = 0; f < 6; f++) { int p = x + DX[f], q = y + DY[f], r = z + DZ[f]; if (q >= 0 && q < ny && room[p, q, r]) wait.Enqueue((p, q, r)); }
            }
            Thin();
        }
        /// <summary>Whole blocks of glass become half as thick where the room stays closed.</summary>
        void Thin()
        {
            for (int pass = 0; pass < 2; pass++) for (int y = ny - 1; y >= 0; y--) for (int x = 1; x <= W; x++) for (int z = 1; z <= L; z++)
                        {
                            if (room[x, y, z] || cut[x, y, z] > 0 || vol[x, y, z] != U * U * U || shut[x, y, z]) continue; bool stone = false; for (int i = 0; i < U; i += U - 1) for (int k = 0; k < U; k += U - 1) stone |= solid[x * U + i, z * U + k] != 0; if (stone) continue;
                            foreach (int keep in new[] { 3, 0, 1, 4, 5 })
                            {
                                int p = x + DX[keep], q = y + DY[keep], r = z + DZ[keep]; if (q < ny && (room[p, q, r] || vol[p, q, r] == U * U * U)) continue; bool ok = true;
                                if (keep != 3) for (int i = 0; i < U && ok; i++) for (int k = 0; k < U && ok; k++) if (keep == 0 && i >= H || keep == 1 && i < H || keep == 4 && k >= H || keep == 5 && k < H) ok = inner[x * U + i, z * U + k];
                                for (int f = 0; f < 6 && ok; f++) { if (f >> 1 == keep >> 1 || f == 2 && y == 0) continue; int i = x + DX[f], j = y + DY[f], k = z + DZ[f]; ok = Holds(i, j, k, f ^ 1) || j < ny && (room[i, j, k] || cut[i, j, k] > 0 && !splits.Contains(k - 1)); }
                                if (ok) { Half(x, y, z, keep); break; }
                            }
                        }
        }
        bool vents; bool Back(int z) => bay && z >= LZ;
        bool bay;
        // ---- glass and bars of the roof ----
        void Fill()
        {
            var low = new int[nx, nz]; for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++) { int m = 9999; for (int f = 0; f < 6; f++) if (DY[f] == 0) { int p = i + DX[f], q = k + DZ[f]; m = Min(m, p < 0 || q < 0 || p >= nx || q >= nz ? 0 : whole[p, q]); } low[i, k] = m; }
            for (int x = 0; x < W + 2; x++) for (int z = 0; z < L + 2; z++) for (int y = 0; y < ny; y++)
                    {
                        if (room[x, y, z] || shut[x, y, z] || vol[x, y, z] == 0) continue; int c = cut[x, y, z]; bool split = c == 5 && splits.Contains(z - 1);
                        for (int i = x * U; i < x * U + U; i++) for (int k = z * U; k < z * U + U; k++)
                            {
                                if (!inner[i, k]) continue; int mx = i % U, mz = k % U; if (c == 1 && mx >= H || c == 2 && mx < H || c == 5 && mz >= H || c == 6 && mz < H) continue; int t = top[i, k], drop = t - low[i, k];
                                for (int v = y * U + (c == 4 ? H : 0); v < Min(t, y * U + U); v++)
                                {
                                    byte q = split ? Between(i, v, z) : planes != null ? Strut(i, v, k, t) : solid[i, k] == 1 ? T : solid[i, k] == 2 ? S : solid[i, k] == 3 ? M : rib[i, k] > 0 ? F : purl[i, k] > 0 && v <= purl[i, k] && v > purl[i, k] - V(2, 2, 1, 1) && v >= Min(low[i, k], t) - V(3, 2, 1, 1) ? F : drop > V(10, 5, 3, 2) && (v >= t - V(4, 2, 1, 1) || v >= low[i, k] && v < low[i, k] + V(3, 2, 1, 0)) ? F : G;
                                    g.Set(i - U, v, k - U, q);
                                }
                            }
                    }
            // rafters stand out a little, roof windows more
            for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++)
                {
                    if (!inner[i, k] || solid[i, k] != 0) continue; int x = i - U, z = k - U, t = top[i, k]; if (Q < 3 && (planes == null || t - low[i, k] < 3 && Q < 2) && (rib[i, k] == 2 || Q == 2 && rib[i, k] == 1)) g.Set(x, t, z, F);
                    if (vent[i, k]) { bool rim = false; for (int f = 0; f < 6; f++) if (DY[f] == 0 && !vent[i + DX[f], k + DZ[f]]) rim = true; g.Set(x, t, z, rim ? F : G); if (rim) g.Set(x, t + 1, z, F); }
                }
        }
        List<double[]> planes;
        /// <summary>The bars of the geodesic dome: where two of its flat triangles meet.</summary>
        byte Strut(int i, int v, int k, int t)
        {
            double big = R * 1.015, x = (i - U + 0.5 - C) / big, y = (v + 0.5 - E0) / big, z = (k - U + 0.5 - C) / big, m1 = -9, m2 = -9; int a1 = 0, a2 = 0; if (v < E0) return F; if (x * x + y * y + z * z < 0.8) return G;
            for (int q = 0; q < planes.Count; q++) { var n = planes[q]; double m = n[0] * x + n[1] * y + n[2] * z - n[3]; if (m > m1) { m2 = m1; a2 = a1; m1 = m; a1 = q; } else if (m > m2) { m2 = m; a2 = q; } }
            var p = planes[a1]; var s = planes[a2]; return (m1 - m2) / Max(1e-6, Sqrt(Sq(p[0] - s[0]) + Sq(p[1] - s[1]) + Sq(p[2] - s[2]))) * big < V(1.25, 0.9, 0.7, 0.5) ? F : G;
        }
        /// <summary>The glass wall between two sections.</summary>
        byte Between(int i, int y, int cz)
        {
            int x = i - U, lo = 99, hi = -1; for (int c = 1; c <= W; c++) if (cut[c, 0, cz] == 5) { lo = Min(lo, c); hi = Max(hi, c); } if (hi < 0) return G; int n = hi - lo + 1, w = (n & 1) == 1 ? 1 : 2, d0 = (lo - 1 + (n - w) / 2) * U, d1 = d0 + w * U, near = x < d0 ? d0 - x : x >= d1 ? x - d1 + 1 : 0;
            if (near <= V(3, 2, 1, 1) && y < 2 * U + V(4, 2, 1, 1)) return F; if (y < ph) return Low(y); if (y < ph + V(2, 1, 1, 0) || y >= E0 - V(3, 2, 1, 1) && y < E0) return F; int m = Min(x - (lo - 1) * U, hi * U - 1 - x); return Bar(Max(0, m)) > 0 ? F : G;
        }

        // ---- ridge, finials, lace ----
        void Bump(int x, int z, int y, params int[] rows) { for (int i = 0; i + 1 < rows.Length; i += 2) { g.Box(x - rows[i], y, z - rows[i], x + rows[i], y + rows[i + 1], z + rows[i], M); y += rows[i + 1]; } }
        void Finial(int x, int z, int y) { if (Q == 0) Bump(x, z, y, 3, 2, 1, 3, 2, 1, 3, 2, 2, 1, 1, 7); else if (Q == 1) Bump(x, z, y, 2, 1, 1, 2, 2, 1, 1, 4); else Bump(x, z, y, 1, Q == 2 ? 3 : 2); }
        static readonly string[] Lace = { "#.......", "#...#...", "#..#.#..", "#.#...#.", "#..#.#..", "#...#...", "########" }, SmallLace = { "#.......", "#..#.#..", "#...#...", "########" };
        /// <summary>The beam on a ridge; lace: iron work on it.</summary>
        void Ridge(int x, int z0, int z1, int y, bool alongX, bool lace)
        {
            void Dot(int s, int up, int off, byte c) { int px = alongX ? s : x + off, pz = alongX ? x + off : s; int i = px + U, k = pz + U; if (i < 0 || k < 0 || i >= nx || k >= nz || whole[i, k] <= y + up) g.Set(px, y + up, pz, c); }
            int half = V(2, 2, 1, 1); for (int s = z0; s < z1; s++) for (int off = -half; off < half; off++) for (int up = -1; up < V(2, 1, 1, 1); up++) Dot(s, up, off, M);
            if (!lace || Q > 2) return; var rows = Q == 0 ? Lace : SmallLace; int n = z1 - z0;
            if (Q == 2) { for (int s = z0; s < z1; s++) { int m = Min(s - z0, z1 - 1 - s); Dot(s, 1, -1, m % 2 == 0 ? M : (byte)0); Dot(s, 1, 0, m % 2 == 0 ? M : (byte)0); } return; }
            for (int s = z0; s < z1; s++) { int m = Abs(2 * s - z0 - z1 + 1) / 2; bool part = m / 8 * 8 + 6 > (n - 1) / 2 && m % 8 > 0; for (int r = part ? rows.Length : 0; r < rows.Length; r++) if (rows[rows.Length - 1 - r][m % 8] == '#') { Dot(s, V(2, 1, 1, 1) + r, -1, M); Dot(s, V(2, 1, 1, 1) + r, 0, M); } }
        }
        void Vane(int x, int z, int y)
        {
            if (Q > 1) { Bump(x, z, y, 1, 2); g.Box(x - 3, y + 2, z - 1, x + 3, y + 3, z + 1, M); return; }
            int k = V(2, 1, 1, 1); Bump(x, z, y, 2 * k, k, 1, 12 * k); g.Box(x - 5 * k, y + 5 * k, z - 1, x + 5 * k, y + 5 * k + 1, z + 1, M); g.Box(x - 1, y + 5 * k, z - 5 * k, x + 1, y + 5 * k + 1, z + 5 * k, M);
            int yy = y + 9 * k; g.Box(x - 7 * k, yy, z - 1, x + 7 * k, yy + k, z + 1, M); for (int i = 0; i < 3 * k; i++) { g.Box(x + 7 * k - 3 * k + i, yy - (3 * k - 1 - i), z - 1, x + 7 * k - 3 * k + i + 1, yy + k + (3 * k - 1 - i), z + 1, M); g.Box(x - 7 * k + i, yy - 2 * k, z - 1, x - 7 * k + i + 1, yy + 3 * k, z + 1, M); }
        }
        // ---- at the door ----
        /// <summary>A small glass roof over the door; q: x along the opening, the wall behind z = 0.</summary>
        void Hood(Pen q, int w, bool posts)
        {
            int over = V(6, 3, 1, 1), x0 = -over, x1 = w + over, n = x1 - x0, y0 = 2 * U + V(6, 3, 1, 1), deep = posts ? V(24, 12, 6, 3) : V(14, 7, 3, 2), rib = V(9, 5, 3, 2); bool steep = n < V(36, 18, 9, 6);
            for (int x = x0; x < x1; x++)
            {
                int m = Min(x - x0, x1 - 1 - x), h = y0 + (steep ? m : m / 2);
                for (int z = -deep; z < H; z++) { byte c = m == 0 || (n / 2 - 1 - m) % rib == 0 || z < -deep + V(2, 1, 1, 1) ? F : G; g0(x, h, z, c); g0(x, h + 1, z, c); }
                for (int y = y0 - V(2, 1, 1, 0); y < h; y++) g0(x, y, -deep, y < y0 || m % V(4, 3, 2, 2) == 1 ? F : SC != 0 ? SC : G);
            }
            void g0(int x, int y, int z, byte c) => q.Set(x, y, z, c);
            int peak = y0 + (steep ? n / 2 - 1 : (n / 2 - 1) / 2) + 2; q.Box(n / 2 + x0 - 1, peak, -deep, n / 2 + x0 + 1, peak + V(2, 1, 1, 1), H, M); if (Q < 2) q.Box(n / 2 + x0 - 1, peak, -deep, n / 2 + x0 + 1, peak + V(7, 4, 0, 0), -deep + 2, M);
            for (int s = 0; s < 2; s++)
            {
                int x = s == 0 ? x0 : x1 - V(2, 1, 1, 1), t = V(2, 1, 1, 1);
                q.Box(x, y0 - V(2, 1, 1, 0), -deep, x + t, y0, H, F);
                if (posts) { q.Box(x, 0, -deep, x + t, y0, -deep + t, F); if (Q < 2) { int b = s == 0 ? x - 1 : x - 1; q.Box(b, 0, -deep - 1, b + t + 2, V(4, 2, 0, 0), -deep + t + 1, T); q.Box(b, y0 - V(5, 3, 0, 0), -deep - 1, b + t + 2, y0 - V(3, 2, 0, 0), -deep + t + 1, M); } }
                else if (Q < 2) { double r = deep - 2; q.Fill(x, y0 - r - 1, -deep, x + t, y0, H, (a, y, z) => { double d = Sqrt(Sq(z + deep - 2 < 0 ? 0 : z + deep - 2) + Sq(y - (y0 - r - 1))); return Abs(d - r) < 0.8 && z < 1 || z > 0 && z < H && y > y0 - r - 1 && y < y0 - r + 1 || z > -1 && z < 1 && y > y0 - r - 1 ? M : (byte)0; }); }
            }
        }

        // ---- inside ----
        bool Free(int i, int j) => i >= 0 && j >= 0 && i < W && j < L && room[i + 1, 0, j + 1];
        bool Way(int i, int j)
        {
            double c = (W - 1) / 2.0; int half = (W & 1) == 1 ? 1 : 2; bool mid = Abs(i - c) < half / 2.0 + 0.1;
            if (polar || kind == 7 || kind == 5) { int z0 = kind == 5 ? wing + 1 : 0, n = kind == 5 ? W : bay ? 0 : L; return mid || n >= 7 && j >= z0 && j < z0 + n && Abs(j - z0 - (n - 1) / 2.0) < ((n & 1) == 1 ? 0.6 : 1.1) || bay && j == L - 1; }
            if (kind == 2 || kind == 3) return i == W - 1 || W > 7 && i == W / 2 - 1; if (W <= 10) return mid;
            bool end = j == 0 || j == L - 1; foreach (int s in splits) end |= Abs(j - s) == 1; return i == 3 || i == W - 4 || end;
        }
        void Inside()
        {
            int mode = a["inside"]; if (mode == 5) return; byte wood = Mat(g, "Oak"); int slab = V(16, 8, 4, 2);
            for (int i = 0; i < W; i++) for (int j = 0; j < L; j++)
                {
                    if (!Free(i, j)) continue;
                    bool way = mode >= 3 || Way(i, j); if (!way) continue; if (mode == 2 && Tank(i, j)) continue; Pave(i, j); if (mode >= 3) continue;
                    // the edge of the bed stands on the path, the bed itself stays free
                    // (above the paving: more than 192 voxels at the bottom of a block would make it dark for the game)
                    int hi = mode == 0 ? V(3, 2, 1, 0) : V(12, 6, 3, 2), t = V(2, 1, 1, 1), lo = V(1, 0, 0, 0); byte c = mode == 0 ? T : wood; if (hi == 0) continue;
                    for (int f = 0; f < 6; f++)
                    {
                        if (DY[f] != 0) continue; int p = i + DX[f], q = j + DZ[f]; if (!Free(p, q) || Way(p, q) && !(mode == 2 && Tank(p, q))) continue; bool tank = mode == 2 && Tank(p, q); byte cc = tank ? T : c;
                        int x0 = i * U + (f == 1 ? U - t : 0), x1 = i * U + (f == 0 ? t : U), z0 = j * U + (f == 5 ? U - t : 0), z1 = j * U + (f == 4 ? t : U); g.Box(x0, lo, z0, x1, hi, z1, cc);
                        if (mode > 0 && Q < 2 && !tank) for (int e = 0; e < 2; e++) { int px = f < 2 ? f == 0 ? x0 : x1 - t - 1 : e == 0 ? x0 : x1 - 2, pz = f < 2 ? e == 0 ? z0 : z1 - 2 : f == 4 ? z0 : z1 - t - 1; g.Box(px, lo, pz, px + (f < 2 ? t + 1 : 2), hi, pz + (f < 2 ? 2 : t + 1), wood); }
                    }
                }
            if (mode == 3) Shelves(wood);
        }
        /// <summary>The place for water is the middle of the last row, or of the whole house when it has a cross path.</summary>
        bool Tank(int i, int j) { double c = (W - 1) / 2.0; if (Abs(i - c) > ((W & 1) == 1 ? 0.1 : 0.6)) return false; if (polar || kind == 7) return !bay && Abs(j - (L - 1) / 2.0) < ((L & 1) == 1 ? 0.1 : 0.6); return j == L - 1 && a["ways"] == 0 && kind != 2 && kind != 3 && kind != 5; }
        void Pave(int i, int j)
        {
            for (int x = 0; x < U; x++) for (int z = 0; z < U; z++)
                {
                    int gx = i * U + x, gz = j * U + z; if (Q == 0) { int row = gz >> 3, u = gx + (row & 1) * 4, one = u >> 3; u &= 7; int v = gz & 7; if (v == 7 || u == 7 || (u == 0 || u == 6) && (v == 0 || v == 6)) continue; g.Set(gx, 0, gz, (one * 7 + row * 3) % 5 == 0 ? T : P); }
                    else if (Q == 1) { if ((gz & 3) == 3 && (gx & 3) == 3) continue; g.Set(gx, 0, gz, P); } else g.Set(gx, 0, gz, P);
                }
        }
        void Shelves(byte wood)
        {
            int d = V(12, 6, 3, 2), h = V(12, 6, 3, 2), t = V(2, 1, 1, 1); byte pot = Mat(g, "TileRed"), can = Mat(g, "Steel"), soil = Mat(g, "DaubBrown");
            for (int side = 0; side < 2; side++) for (int j = 0; j < L; j++)
                {
                    int i = side == 0 ? 0 : W - 1; if (!Free(i, j) || side == 1 && (kind == 2 || kind == 3)) continue; var q = side == 0 ? g.At(0, 0, (j + 1) * U, 1) : g.At(WX, 0, j * U, 3);
                    q = side == 0 ? g.At(0, 0, j * U, 3, true) : g.At(WX, 0, j * U, 3);   // x along the wall, z away from it
                    q.Box(0, h - t, 0, U, h, d, wood); if (Q < 2) for (int s = V(3, 2, 0, 0); s < d; s += V(4, 3, 9, 9)) q.Box(0, h - t, s, U, h, s + 1, 0); q.Box(0, h - t, d - t, U, h, d, wood); q.Box(0, 0, d - t, t, h - t, d, wood); q.Box(0, 0, 0, t, h - t, t, wood); if (Q < 2) q.Box(0, V(4, 2, 0, 0), 0, U, V(5, 3, 0, 0), d - 1, wood);
                    for (int n = 0; n < (Q < 2 ? 2 : 1); n++)
                    {
                        int x = n * H + V(4, 2, 2, 1), z = V(5, 3, 1, 1), what = (j * 5 + n * 3 + side * 2) % 7, r = V(what < 3 ? 3 : 2, 1, 1, 1), y = h;
                        if (what == 6 && Q < 2) { q.Box(x - 2, y, z - 2, x + 2, y + V(5, 3, 1, 1), z + 2, can); q.Box(x + 2, y + V(3, 2, 0, 0), z - 1, x + V(5, 3, 1, 1), y + V(4, 3, 1, 1), z + 1, can); continue; }
                        int ph1 = V(what < 3 ? 5 : 4, 3, 1, 1); q.Box(x - r, y, z - r, x + r, y + ph1, z + r, pot); if (Q == 0) { for (int e = 0; e < 4; e++) q.Box(e % 2 == 0 ? x - r : x + r - 1, y, e < 2 ? z - r : z + r - 1, e % 2 == 0 ? x - r + 1 : x + r, y + ph1 - 2, e < 2 ? z - r + 1 : z + r, 0); q.Box(x - r + 1, y + ph1 - 1, z - r + 1, x + r - 1, y + ph1, z + r - 1, soil); }
                    }
                }
        }
        /// <summary>Thin iron columns under the valleys and the walls of a high nave; x0: the first voxel of the column.</summary>
        void Columns(int x0, int every)
        {
            int t = V(2, 1, 1, 1) * (Q < 2 ? 2 : 1), i = Cell(x0, U); for (int j = 0; j < L; j++)
            {
                int from = 0; foreach (int s in splits) if (s < j) from = s + 1; int to = L; foreach (int s in splits) if (s > j) { to = s; break; } int n = to - from; if (n < 1 || splits.Contains(j)) continue; int k = Min(j - from, to - 1 - j); if (k % every != 1 % every || !Free(i, j)) continue;
                int z = j * U + H - t / 2, y = 1; while (y < ny && room[i + 1, y, j + 1]) y++; int hi = y * U; if (y < ny && cut[i + 1, y, j + 1] == 4) hi += H; int x = x0;
                g.Box(x, 0, z, x + t, hi, z + t, M); if (Q > 1) continue; g.Box(x - 1, 0, z - 1, x + t + 1, V(4, 2, 0, 0), z + t + 1, M); g.Box(x - 1, hi - V(3, 2, 0, 0), z - 1, x + t + 1, hi, z + t + 1, M); g.Box(x - 1, hi - V(12, 6, 0, 0), z - 1, x + t + 1, hi - V(10, 5, 0, 0), z + t + 1, M);
                for (int e = 1; e < V(9, 5, 0, 0); e++) { int drop = (int)Round(V(9, 5, 0, 0) - Sqrt(Max(0, Sq(V(9, 5, 0, 0)) - Sq(V(9, 5, 0, 0) - e)))); foreach (int s in new[] { -1, 1 }) g.Box(x + t / 2 - 1, hi - 2 - drop, s < 0 ? z - e : z + t - 1 + e, x + t / 2 + 1, hi - drop, (s < 0 ? z - e : z + t - 1 + e) + 1, M); }
            }
        }

        // ---- the kinds ----
        int wing;
        void Entrance(int side, int middle2) { int mode = a["door"]; if (mode == 4) return; int n = mode == 1 || mode == 3 && (middle2 & 1) == 1 ? 1 : mode == 2 ? 2 : (middle2 & 1) == 1 ? 1 : 2, lo = (middle2 - n) / 2; if ((middle2 - n) % 2 != 0) lo = (middle2 - n + 1) / 2; doors.Add((side, Max(0, lo) * U, (Max(0, lo) + n) * U)); }
        static readonly string[] Usual = {   // frame, low wall, stone trim, metal, panes, plinth, porch, top
            "Plaster RedBrick Limestone Lead 1 2 1 2", "Plaster RedBrick Limestone Plaster 5 2 2 4", "Oak OrangeBrick Sandstone Lead 2 2 1 2", "DaubGreen TanBrick Limestone DaubGreen 1 2 1 3", "Plaster Limestone Chalk Lead 1 2 1 2", "Plaster GraniteBricks Limestone Plaster 1 2 2 4", "Lead RedBrick Sandstone Lead 5 2 3 4", "Plaster ChalkBricks Chalk Lead 6 2 2 5",
            "Plaster RedBrick Limestone Plaster 5 2 1 4", "Steel Sandstone Limestone Copper 1 3 3 5", "DaubGreen LimeBricks Limestone Bronze 6 2 2 2", "Steel Andesite AndesiteBricks Steel 3 3 2 1", "Steel AndesiteBricks Andesite Steel 2 2 1 1", "Larch GraniteCobble Granite Lead 6 2 2 2", "Steel AndesiteBricks Andesite Steel 3 2 1 1", "Oak GraniteBricks Granite Copper 4 2 2 4", "Birch GraniteCobble Granite BlackBronze 2 1 1 2" };
        public void Build()
        {
            var u = Usual[kind].Split(' '); F = Pick(g, a, "frame", u[0]); S = Pick(g, a, "stone", u[1]); T = Pick(g, a, "cap", u[2]); M = Pick(g, a, "metal", u[3]); P = Pick(g, a, "path", "GraniteBricks"); G = Mat(g, a.Text("glass")); SC = a["trim"] == 0 ? (byte)0 : Mat(g, a.Text("trim")); D = a["frame"] == 0 && u[0] == "Steel" ? F : a["door"] == 3 ? Mat(g, "Oak") : F;
            pane = a["panes"] > 0 ? a["panes"] : int.Parse(u[4]); int pl = a["plinth"] > 0 ? a["plinth"] : int.Parse(u[5]); ph = pl == 1 ? 0 : pl == 2 ? V(9, 5, 2, 1) : pl == 3 ? U : 2 * U; closed = a["door"] == 3; slope = 2;
            if (kind == 2 || kind == 3 || kind == 5) g = g.At(0, 0, 0, 3); if (a.On("mirror")) g = g.At(0, 0, 0, 0, true);
            g.Least[0] = 0; vents = a.On("vents"); Shape(); ph = Min(ph, Max(0, E0 - V(12, 6, 3, 1))); if (kind != 16 || Hw > 0) { } else ph = V(9, 5, 2, 1);
            Seal(); Walls(); if (bay) House2(); Fill(); if (kind == 4) { int o = H - V(1, 1, 0, 0), uy = E0 + V(13, 7, 4, 2); foreach (int x in new[] { -o, WX + o }) foreach (int z in new[] { -o, LZ + o }) Urn(x, z, uy); }
            int tp = a["top"] > 0 ? a["top"] : int.Parse(u[7]); bool lace = tp == 3 || tp == 4, ends = tp == 2 || tp == 4;
            foreach (var r in ridges) { Ridge(r.x, r.z0, r.z1, r.y, r.alongX, lace); if (ends) foreach (int z in new[] { r.z0 + V(1, 1, 1, 1), r.z1 - V(1, 1, 1, 1) }) { int px = r.alongX ? z : r.x, pz = r.alongX ? r.x : z; if (whole[Clamp(px + U, 0, nx - 1), Clamp(pz + U, 0, nz - 1)] <= r.y + 1) Finial(px, pz, r.y); } }
            if (tp > 1) foreach (var t in tips) if (tp == 5) Vane(t.x, t.z, t.y); else Finial(t.x, t.z, t.y); if (tp == 5 && tips.Count == 0 && ridges.Count > 0) { var r = ridges[ridges.Count - 1]; int z = (r.z0 + r.z1) / 2; Vane(r.alongX ? z : r.x, r.alongX ? r.x : z, r.y + V(2, 1, 1, 1)); }
            if (cupola.r > 0) Cup(); int porch = a["porch"] > 0 ? a["porch"] : int.Parse(u[6]); if (porch > 1) foreach (var d in doors) if (E0 > 2 * U + V(6, 3, 1, 0) || kind == 16) Hood(d.side == 0 ? g.At(d.lo, 0, -U) : d.side == 1 ? g.At(-U, 0, d.hi, 1) : d.side == 2 ? g.At(d.hi, 0, LZ + U, 2) : g.At(WX + U, 0, d.lo, 3), d.hi - d.lo, porch == 3);
            Inside();
        }
        void Line(double x, double z0, double z1, bool alongX) { int px = B(x), a0 = B(z0), a1 = B(z1), mid = (a0 + a1) / 2; ridges.Add((px, a0, a1, top[(alongX ? mid : px) + U, (alongX ? px : mid) + U], alongX)); }
        void Ends() { Entrance(0, W); if (a["ways"] == 1) Entrance(2, W); }
        void Shape()
        {
            switch (kind)
            {
                case 0: case 1:
                    {
                        if (kind == 0) Size(7, 11, 3); else Size(9, 13, 3); int lw = (W & 1) == 1 ? 3 : 2, side = (W - lw) / 2; bool lantern = kind == 1 && W > 5 && L > 4; Fit(() => lantern ? Straight(side * U) / U + 1 + Straight(lw * U / 2.0) / U : Straight(WX2()) / U); Start(); Sections(0, L); Roof(0, 0, W, L, 0, E0, Straight); Line(W / 2.0, -0.5, L + 0.5, false);
                        if (lantern) { ridges.Clear(); Line(W / 2.0, -0.5, 1, false); Line(W / 2.0, L - 1, L + 0.5, false); Roof(side - 0.5, 0.5, W - side + 0.5, L - 0.5, 0, E0 + (int)Straight(side * U) / U * U + U, e => e <= H ? 0 : Straight(e - H)); Line(W / 2.0, 0.5, L - 0.5, false); }
                        Ends(); break;
                    }
                case 2: Size(5, 12, 2); Fit(() => Straight(W * U) / U + 1); Start(); masonry[3] = true; Sections(0, L); Roof(0, 0, W, L, 3, E0, Straight); Entrance(0, 2 * W - 1); if (a["ways"] == 1) Entrance(2, 2 * W - 1); break;
                case 3:
                    {
                        Size(7, 12, 2); int b = Max(1, (int)Round(W * 0.3)); Fit(() => Straight((W - b) * U) / U); Start(); masonry[3] = true; Sections(0, L); double r = (W - b) * U; Roof(0, 0, W, L, 3, E0, e => e <= r ? Straight(e) : Straight(2 * r - e + 1)); Line(W - b, -0.5, L + 0.5, false); Entrance(0, 2 * W - 1); if (a["ways"] == 1) Entrance(2, 2 * W - 1); break;
                    }
                case 4:
                    {
                        Size(9, 14, 4); int m = W > 8 ? 2 : 1; if (L < 2 * m + 3) m = 1; int lw = W - 2 * m; Fit(() => 1 + Straight(Min(lw, L - 2 * m) * U / 2.0) / U + 1); Start(); for (int i = 0; i < 4; i++) masonry[i] = true; Sections(0, L);
                        for (int x = 0; x < WX; x++) for (int z = 0; z < LZ; z++) { top[x + U, z + U] = E0 + V(9, 5, 3, 1); eave[x + U, z + U] = E0; solid[x + U, z + U] = 3; }
                        Roof(m - 0.5, m - 0.5, W - m + 0.5, L - m + 0.5, 2, E0 + U + V(4, 2, 1, 0), e => e <= H ? 0 : Straight(e - H)); double hip = m + lw / 2.0; if (L - m - lw / 2.0 > hip) Line(W / 2.0, hip, L - hip, false); else tips.Add((WX / 2, LZ / 2, top[WX / 2 + U, LZ / 2 + U])); Ends(); break;
                    }
                case 5:
                    {
                        Size(12, 32, 3); W = Max(8, W); L = Max(W, L); wing = (L - W - 2) / 2; if (wing < 3) wing = 0; L = wing > 0 ? 2 * wing + 2 + W : W; wing = wing > 0 ? wing : -1; int o = 2, w0 = wing > 0 ? wing + 1 : 0, q = W / 4; double r = (W / 2.0 - o) * U, r2 = (W / 2.0 - q) * U;
                        while (Hw + q * 1.2 + 1 + (W / 2.0 - q) * 0.85 > 13) Hw--; plan = new bool[W, L]; for (int i = 0; i < W; i++) for (int j = 0; j < L; j++) plan[i, j] = j >= w0 && j < w0 + W || i >= o && i < W - o; Start();
                        double Quarter(double e, double wide, double high) => high * Sqrt(Max(0, 1 - Sq(1 - Min(1, e / wide)))); int low = Max(1, Hw - 1) * U;
                        if (wing > 0) { Sections(0, wing); splits.Add(wing); splits.Add(w0 + W); Sections(w0 + W + 1, L); Roof(o, 0, W - o, w0, 0, low, e => Quarter(e, r, r * 0.95)); Roof(o, w0 + W, W - o, L, 0, low, e => Quarter(e, r, r * 0.95)); Line(W / 2.0, -0.5, w0 - 0.5, false); Line(W / 2.0, w0 + W + 0.5, L + 0.5, false); }
                        int up = E0 + (int)(q * 1.2 * U); Roof(-0.5, w0 - 0.5, W + 0.5, w0 + W + 0.5, 2, E0, e => e <= H ? 0 : Quarter(e - H, (q + 0.5) * U, q * 1.2 * U), 0); Roof(q - 0.5, w0 + q - 0.5, W - q + 0.5, w0 + W - q + 0.5, 2, up / U * U + U, e => e <= H ? 0 : Quarter(e - H, r2, r2 * 0.85));
                        tips.Add((WX / 2, (w0 * 2 + W) * U / 2, top[WX / 2 + U, (w0 * 2 + W) * U / 2 + U])); Entrance(1, 2 * w0 + W); if (a["ways"] == 1) Entrance(3, 2 * w0 + W); E0 = wing > 0 ? low : E0; break;
                    }
                case 6:
                    {
                        Size(14, 14, 3); W = Max(9, W); int n = W < 12 ? 3 : 4; double r = (W / 2.0 - n) * U; slope = a["slope"] > 0 ? Min(2, a["slope"]) : 1; Fit(() => (Straight(n * U - H) + 1.5 * U + r) / U); Start(); Sections(0, L); Roof(0, 0, W, L, 0, E0, Straight);
                        int y = E0 + ((int)Straight(n * U - H) + U - 1) / U * U + U; Roof(n - 0.5, 0, W - n + 0.5, L, 0, y, e => e <= H ? 0 : Sqrt(Max(0, r * r - Sq(r - (e - H))))); Line(W / 2.0, -0.5, L + 0.5, false); Ends(); break;
                    }
                case 7:
                    {
                        Size(14, 14, 3); W = Max(9, W); L = Max(9, Min(L, 14)); int m = Max(2, (int)Round(W * 0.22)), aw = W - 2 * m, m2 = (L - aw) / 2; if (m2 < 1) { m2 = 1; } int al = L - 2 * m2; plan = new bool[W, L]; for (int i = 0; i < W; i++) for (int j = 0; j < L; j++) plan[i, j] = i >= m && i < W - m || j >= m2 && j < L - m2; Fit(() => Straight(Max(aw, al) * U / 2.0) / U + 1 + Straight((aw - 2) * U / 2.0) / U); Start();
                        Roof(m, 0, W - m, L, 0, E0, Straight); Roof(0, m2, W, L - m2, 1, E0, Straight); int y = E0 + ((int)Straight(Min(aw, al) * U / 2.0) + U - 1) / U * U + H; Line(W / 2.0, -0.5, m2 + 1, false); Line(W / 2.0, L - m2 - 1, L + 0.5, false); Line(L / 2.0, -0.5, m + 1, true); Line(L / 2.0, W - m - 1, W + 0.5, true);
                        Roof(m + 0.5, m2 + 0.5, W - m - 0.5, L - m2 - 0.5, 2, y, e => e <= H ? 0 : Straight(e - H)); tips.Add((WX / 2, LZ / 2, top[WX / 2 + U, LZ / 2 + U])); Ends(); break;
                    }
                case 8: Size(9, 8, 3); polar = bay = true; faces = 8; L = Min(14, Max(L, (W + 1) / 2 + 1)); Fit(() => Straight(WX2()) / U); Start(); R = WX2(); RoundRoof(E0, Straight, 8); masonry[2] = true; Line(W / 2.0, W / 2.0, L, false); Entrance(0, W); break;
                case 9:
                    {
                        Size(13, 0, 3); L = W; polar = true; Fit(() => W * 0.42); Start(); R = WX2(); double high = Min(R * 0.86, (13 - Hw) * U); RoundRoof(E0, e => high * Sqrt(Max(0, 1 - Sq(1 - Min(1, e / R)))), Q == 3 ? 8 : Max(8, (int)Round(PI * W / 8) * 4)); Cupola(); Ends(); break;
                    }
                case 10: Size(9, 0, 3); L = W; polar = true; faces = 8; Fit(() => Straight(WX2()) / U); Start(); R = WX2(); RoundRoof(E0, Straight, 8); Cupola(); Ends(); break;
                case 11: Size(13, 0, 2); L = W; polar = true; Fit(() => W * 0.5); Start(); R = WX2(); Geodesic(); tips.Add((WX / 2, LZ / 2, top[WX / 2 + U, LZ / 2 + U])); Ends(); break;
                case 12: { Size(7, 13, 1); double r = W * U / 2.0; Fit(() => W / 2.0); Start(); Sections(0, L); Roof(0, 0, W, L, 0, E0, e => Sqrt(Max(0, r * r - Sq(r - e)))); Line(W / 2.0, -0.5, L + 0.5, false); Ends(); break; }
                case 13: { Size(8, 13, 1); double r = W * U / 2.0, off = r * 0.5; while (Hw + Sqrt(r * r + 2 * r * off) / U > 13 && off > 1) off *= 0.8; Start(); Sections(0, L); Roof(0, 0, W, L, 0, E0, e => Sqrt(Max(0, Sq(r + off) - Sq(r - e + off)))); Line(W / 2.0, -0.5, L + 0.5, false); Ends(); break; }
                case 14:
                    {
                        Size(12, 14, 3); int s = W; foreach (int q in new[] { 4, 3, 5, 2, 7 }) if (W % q == 0 && W > q) { s = q; break; } if (s == W && W > 7) { W--; s = W % 4 == 0 ? 4 : W % 3 == 0 ? 3 : W % 5 == 0 ? 5 : 2; } slope = a["slope"] > 0 ? Min(2, a["slope"]) : 1; Fit(() => Straight(s * U / 2.0) / U); Start(); Sections(0, L);
                        for (int i = 0; i < W / s; i++) { Roof(i * s, 0, (i + 1) * s, L, 0, E0, Straight); Line((i + 0.5) * s, -0.5, L + 0.5, false); } Ends(); break;
                    }
                case 15: { Size(8, 12, 2); double q = Max(1, Round(W / 5.0)) * U; Fit(() => (2 * q + H + (W * U / 2.0 - q) / 2) / U); Start(); Sections(0, L); Roof(0, 0, W, L, 0, E0, e => e <= q ? 2 * e : 2 * q + H + (e - q) / 2); Line(W / 2.0, -0.5, L + 0.5, false); Ends(); break; }
                case 16: Size(8, 11, 0); if (a["high"] == 0) Hw = 0; slope = a["slope"] > 0 ? a["slope"] : 3; W = Max(slope == 3 ? 5 : slope == 2 ? 8 : 12, W); Fit(() => Straight(WX2()) / U); Start(); Sections(0, L); Roof(0, 0, W, L, 0, E0, Straight); Line(W / 2.0, -0.5, L + 0.5, false); Ends(); break;
            }
        }
        double WX2() => W * U / 2.0;
        /// <summary>The little lantern on top of a round house.</summary>
        void Cupola() { int y = top[WX / 2 + U, LZ / 2 + U], r = V(12, 6, 3, 1); tips.Add((WX / 2, LZ / 2, y + V(14, 7, 3, 1))); cupola = (y, r); }
        (int y, int r) cupola;
        void Cup()
        {
            int x = WX / 2, z = LZ / 2, r = cupola.r, y1 = cupola.y + V(5, 3, 1, 0), y2 = cupola.y + V(14, 7, 3, 1); double n = Q > 1 ? 4 : 8;
            for (int dx = -r - 2; dx < r + 2; dx++) for (int dz = -r - 2; dz < r + 2; dz++)
                {
                    double px = dx + 0.5, pz = dz + 0.5, d = Sqrt(px * px + pz * pz), w = Atan2(px, pz) / (2 * PI) * n; if (faces > 0) { double q = Atan2(px, -pz), b = q - Round(q / (PI / 4)) * (PI / 4); d *= Cos(b); }
                    if (d > r + V(2, 1, 1, 0)) continue; int from = top[Clamp(x + dx + U, 0, nx - 1), Clamp(z + dz + U, 0, nz - 1)]; bool post = Abs(w - Round(w)) * 2 * PI / n * d < V(1.2, 0.8, 0.6, 0.6);
                    if (d <= r && d > r - V(2, 1.5, 1, 1)) for (int y = from; y < y1; y++) g.Set(x + dx, y, z + dz, post || y >= y1 - V(2, 1, 1, 1) || y < from + V(2, 1, 0, 0) ? F : SC != 0 ? SC : G);
                    double over = r + V(2, 1, 1, 0); int h = (int)Round((y2 - y1) * Sqrt(Max(0, 1 - Sq(d / (over + 0.6))))); for (int y = y1 + (d > r - 2 ? 0 : Max(0, h - V(3, 2, 1, 1))); y < y1 + Max(1, h); y++) g.Set(x + dx, y, z + dz, M);
                }
        }
        /// <summary>The wall of the house a conservatory stands at.</summary>
        void House2()
        {
            int peak = 0; for (int x = 0; x < WX; x++) peak = Max(peak, top[x + U, LZ + U - 1]); int thick = V(13, 7, 3, 2), hi = peak + V(12, 6, 3, 2), capH = V(4, 2, 1, 1);
            for (int x = -U; x < WX + U; x++) for (int y = 0; y < hi; y++) { int m = Min(x + U, WX + U - 1 - x); bool cap = y >= hi - capH, foot = y < V(6, 3, 1, 1); byte c = cap ? T : S; int deep = cap || foot ? U : thick; if (Q < 2 && !cap && m < V(6, 3, 0, 0) && (y / V(8, 4, 2, 2) & 1) == 0) c = T; g.Box(x, y, LZ, x + 1, y + 1, LZ + deep, c); }
        }
        /// <summary>A dome of flat triangles: every edge of an icosahedron divided in three.</summary>
        void Geodesic()
        {
            var v = new List<double[]> { new double[] { 0, 1, 0 } }; double la = Atan(0.5); for (int i = 0; i < 5; i++) v.Add(new[] { Cos(la) * Sin(i * 2 * PI / 5), Sin(la), Cos(la) * Cos(i * 2 * PI / 5) }); for (int i = 0; i < 5; i++) v.Add(new[] { Cos(la) * Sin((i + 0.5) * 2 * PI / 5), -Sin(la), Cos(la) * Cos((i + 0.5) * 2 * PI / 5) });
            var face = new List<double[]>(); int f = Q > 1 ? 2 : W > 8 ? 3 : 2;
            void Split(int a, int b, int c)
            {
                double[] At(int i, int j) { var r = new double[3]; for (int d = 0; d < 3; d++) r[d] = v[a][d] + (v[b][d] - v[a][d]) * i / f + (v[c][d] - v[a][d]) * j / f; double l = Sqrt(r[0] * r[0] + r[1] * r[1] + r[2] * r[2]); for (int d = 0; d < 3; d++) r[d] /= l; return r; }
                void Add(double[] p, double[] q, double[] s) { double ax = q[0] - p[0], ay = q[1] - p[1], az = q[2] - p[2], bx = s[0] - p[0], by = s[1] - p[1], bz = s[2] - p[2], nx = ay * bz - az * by, ny = az * bx - ax * bz, nz = ax * by - ay * bx, l = Sqrt(nx * nx + ny * ny + nz * nz), d = (nx * p[0] + ny * p[1] + nz * p[2]) / l; if (d < 0) { l = -l; d = -d; } if (Max(p[1], Max(q[1], s[1])) > 0.02) face.Add(new[] { nx / l, ny / l, nz / l, d }); }
                for (int i = 0; i < f; i++) for (int j = 0; j < f - i; j++) { Add(At(i, j), At(i + 1, j), At(i, j + 1)); if (i + j < f - 1) Add(At(i + 1, j), At(i + 1, j + 1), At(i, j + 1)); }
            }
            for (int i = 0; i < 5; i++) { int n = (i + 1) % 5; Split(0, 1 + i, 1 + n); Split(1 + i, 6 + i, 1 + n); Split(1 + n, 6 + i, 6 + n); }
            double big = R * 1.015; planes = face;
            for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++)
                {
                    double x = i - U + 0.5, z = k - U + 0.5; if (Out(x, z, out _, out _) >= R) continue; x = (x - C) / big; z = (z - C) / big; double h1 = 9, h2 = 9; int a1 = 0, a2 = 0; bool on = true;
                    for (int q = 0; q < face.Count; q++) { var n = face[q]; if (n[1] < 0.03) { if (n[0] * x + n[2] * z > n[3]) on = false; continue; } double h = (n[3] - n[0] * x - n[2] * z) / n[1]; if (h < h1) { h2 = h1; a2 = a1; h1 = h; a1 = q; } else if (h < h2) { h2 = h; a2 = q; } }
                    if (!on) h1 = 0; int t = E0 + Max(1, (int)Round(h1 * big)); top[i, k] = t; eave[i, k] = E0; var p = face[a1]; var s = face[a2]; double gx = p[0] / p[1] - s[0] / s[1], gz = p[2] / p[1] - s[2] / s[1], away = (h2 - h1) / Max(1e-6, Sqrt(gx * gx + gz * gz)) * big; rib[i, k] = away < (Q > 1 ? 0.7 : 1.3) ? (byte)2 : (byte)0;
                }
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
}
