using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ChessGenerator : IShapeGenerator
{
    public string Name => "Chess";
    public string DisplayName => Lang.L("Chess and draughts", "Шахматы и шашки");
    public string Description => Lang.L(
        "A board with the pieces set up or in a famous final position, a single piece of any size, draughts. The square size sets everything: a king is about 1.7 squares tall. 16 voxels = 1 block, so 16 gives one block per square.",
        "Доска с расставленными фигурами или с финалом знаменитой партии, одна фигура любого размера, шашки. Всё задаёт размер клетки: король высотой примерно 1,7 клетки. 16 вокселей = 1 блок, при 16 одна клетка занимает один блок.");

    static readonly string[] Whats = { "Set|Board with pieces|Доска с фигурами", "Row|All pieces in a row|Все фигуры в ряд", "King|King|Король", "Queen|Queen|Ферзь", "Bishop|Bishop|Слон", "Knight|Knight|Конь", "Rook|Rook|Ладья", "Pawn|Pawn|Пешка", "Draughts|Draughts|Шашки", "Empty|Empty board|Пустая доска" };
    static readonly string[] Styles = { "Staunton|Classic, Staunton|Классические, Стаунтон", "Medieval|Medieval figures|Средневековые фигурки", "Bauhaus|Cubes, Bauhaus|Кубические, Баухаус", "Simple|Smooth, modern|Гладкие современные" };
    static readonly string[] Sides = { "Wood|Light and dark wood|Светлое и тёмное дерево", "Marble|White and black marble|Белый и чёрный мрамор", "Red|Ivory and red|Слоновая кость и красный", "Metal|Gold and silver|Золото и серебро", "Fire|Ice and fire|Лёд и пламя", "Jade|Ivory and jade|Слоновая кость и нефрит", "Rust|Brass and rust|Латунь и ржавчина" };
    static readonly int[][] SideRgb = { new[] { 0xd9b47c, 0x5e3524 }, new[] { 0xe6e3dc, 0x35353a }, new[] { 0xebe0c6, 0x9e2f2a }, new[] { 0xd6ab45, 0xb4b9c0 }, new[] { 0xa9d3e6, 0xd0602c }, new[] { 0xebe3cd, 0x4d8a68 }, new[] { 0xc29a4c, 0x7d4a33 } };
    static readonly string[] Boards = { "Wood|Maple and walnut|Клён и орех", "Marble|White and grey marble|Белый и серый мрамор", "Black|White and black|Белая и чёрная", "Green|Cream and green|Кремовая и зелёная", "Red|Cream and red|Кремовая и красная", "Garden|Slabs and grass|Плиты и трава", "Ice|Ice and slate|Лёд и сланец" };
    // light square, dark square, frame, line
    static readonly int[][] BoardRgb = { new[] { 0xd8b887, 0x7b4f33, 0x55321f, 0xc99a4f }, new[] { 0xe4e1da, 0x8d8f94, 0x5d5f66, 0xc9b27a }, new[] { 0xecebe6, 0x2f2f33, 0x4a3022, 0xcaa24c }, new[] { 0xeae3c8, 0x5b8a56, 0x6a4429, 0xe0d4a8 }, new[] { 0xeadfc4, 0xa03a31, 0x43291f, 0xd0a850 }, new[] { 0xc3beb1, 0x5f8a45, 0x8d877a, 0xa8a294 }, new[] { 0xc6e2ec, 0x4e6478, 0x39495a, 0xe8f4f8 } };
    static readonly string[] Stands = { "Frame|Board with a frame|Доска в раме", "Squares|Only squares, floor|Только клетки, пол", "Table|Table on four legs|Стол на четырёх ножках", "Pedestal|Stone pedestal|Каменная тумба" };
    static readonly string[] Positions = {
        "Start|Start|Начало партии", "Italian|Italian opening|Итальянская партия", "Fool|Fool's mate|Дурацкий мат", "Scholar|Scholar's mate|Детский мат", "Opera|Morphy's Opera Game, 1858|Оперная партия Морфи, 1858", "Immortal|Immortal Game, 1851|Бессмертная партия, 1851", "Pawn|Last pawn|Последняя пешка", "Checks|All pieces in the middle game|Середина игры" };
    static readonly string[] Fens = {
        "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR", "r1bqkbnr/pppp1ppp/2n5/4p3/2B1P3/5N2/PPPP1PPP/RNBQK2R", "rnb1kbnr/pppp1ppp/8/4p3/6Pq/5P2/PPPPP2P/RNBQKBNR", "r1bqkb1r/pppp1Qpp/2n2n2/4p3/2B1P3/8/PPPP1PPP/RNB1K1NR",
        "1n1Rkb1r/p4ppp/4q3/4p1B1/4P3/8/PPP2PPP/2K5", "r1bk3r/p2pBpNp/n4n2/1p1NP2P/6P1/3P4/P1P1K3/q5b1", "8/5k2/8/8/3K4/8/4P3/8", "r2q1rk1/pp2bppp/2n1bn2/3p4/3N4/2N1B3/PPP1BPPP/R2Q1RK1" };

    // Squares of a board that stands on a table, and pieces a block high.
    static readonly int[] LifeSize = { 2, 6, 9, 9, 10, 10, 11, 12, 2, 2 };
    public ShapeParameter[] Parameters => new[] {
        Menu("what", "What to make", "Что сделать", Whats), Slider("cell", "Square size, voxels (0: as in life)", "Клетка, вокс. (0: как в жизни)", 0, 0, 96), Slider("tall", "Height of the pieces, %", "Высота фигур, %", 100, 60, 180), Menu("style", "Pieces", "Фигуры", Styles), Menu("sides", "Colours of the pieces", "Цвета фигур", Sides), Menu("side", "Single piece", "Одиночная фигура", new[] { "Light|Light|Светлая", "Dark|Dark|Тёмная" }),
        Menu("position", "Position", "Позиция", Positions), Menu("board", "Board", "Доска", Boards), Menu("stand", "Board stands", "Как стоит доска", Stands, 2), Check("letters", "Letters and digits on the frame", "Буквы и цифры на раме", true) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Set(new Args(p, Parameters)).Build();

    sealed class Set
    {
        readonly Args a; readonly Pen g = new Pen(); readonly double c, tall; readonly int style; readonly byte[] main = new byte[2], light = new byte[2], dark = new byte[2], cloak = new byte[2]; readonly byte black, gold, skin, steel, white; byte sq0, sq1, frame, line;
        public Set(Args a)
        {
            this.a = a; c = a.Life("cell", 1, LifeSize, "what"); tall = a["tall"] / 100.0; style = a["style"]; for (int i = 0; i < 2; i++) { int rgb = SideRgb[a["sides"]][i]; main[i] = g.C(rgb); light[i] = g.C(Tint(rgb, 1.17)); dark[i] = g.C(Tint(rgb, 0.74)); cloak[i] = g.C(Tint(rgb, i == 0 ? 0.60 : 0.55)); } black = g.C(0x26242a); gold = g.C(0xd9ae48); skin = g.C(0xdcae88); steel = g.C(0x9ba1a8); white = g.C(0xefebe0);
        }
        static int I(double v) => (int)Round(v);

        public GeneratedShape Build()
        {
            int what = a["what"]; GeneratorTools.CheckVoxelBudget((long)(what >= 2 && what <= 7 ? c * c * c * 0.35 * tall : c * c * c * (what == 9 ? 14 : 20)));
            if (what >= 2 && what <= 7) { Piece(g, "KQBNRP"[what - 2], a["side"]); return Done(); }
            var b = BoardRgb[a["board"]]; sq0 = g.C(b[0]); sq1 = g.C(b[1]); frame = g.C(b[2]); line = g.C(b[3]);
            if (what == 1)
            {
                int w = I(c * 3.6), d = I(c * 1.25), h = Max(2, I(c * 0.22)); g.Box(-w, -h, -d, w, 0, d, frame); int t = Max(1, I(c * 0.09)); g.Box(-w + t, -1, -d + t, w - t, 0, d - t, line); g.Box(-w + 2 * t, -1, -d + 2 * t, w - 2 * t, 0, d - 2 * t, sq0); for (int i = 0; i < 6; i++) for (int s = 0; s < 2; s++) Piece(g.At(I((2.5 - i) * c * 1.1), 0, I((s - 0.5) * c * 1.15)), "KQBNRP"[i], s); return Done();
            }
            Board(); if (what == 8) { for (int j = 0; j < 8; j++) for (int i = 0; i < 8; i++) if ((i + j) % 2 == 0 && (j < 3 || j > 4)) Disc(g.At(X(i), 0, X(7 - j)), j < 3 ? 0 : 1, i + j == 6 && j == 3); }
            if (what == 0) { string[] rows = Fens[a["position"]].Split('/'); for (int r = 0; r < 8; r++) { int i = 0; foreach (char ch in rows[r]) { if (char.IsDigit(ch)) { i += ch - '0'; continue; } int s = char.IsUpper(ch) ? 0 : 1; Piece(g.At(X(i), 0, X(r), s == 0 && c != 1 && c != 3 ? 2 : 0), char.ToUpperInvariant(ch), s); i++; } } }
            return Done();
        }
        GeneratedShape Done() { Crumbs(g.S, 3); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S; }
        // centre of file i seen from the light side, which stands at the front; also used for ranks from the back
        int X(int i) => (int)Floor((3.5 - i) * c + 0.001);

        // ---- board ----
        static readonly string[] Letter = { ".#.,#.#,###,#.#,#.#", "##.,#.#,##.,#.#,##.", ".##,#..,#..,#..,.##", "##.,#.#,#.#,#.#,##.", "###,#..,##.,#..,###", "###,#..,##.,#..,#..", ".##,#..,#.#,#.#,.##", "#.#,#.#,###,#.#,#.#" }, Digit = { ".#.,##.,.#.,.#.,###", "##.,..#,.#.,#..,###", "##.,..#,.#.,..#,##.", "#.#,#.#,###,..#,..#", "###,#..,##.,..#,##.", ".##,#..,###,#.#,###", "###,..#,.#.,#..,#..", "###,#.#,###,#.#,###" };
        void Board()
        {
            int half = (int)Round(4 * c), stand = a["stand"], th = Max(2, I(c * 0.24)), rim = stand == 1 ? 0 : Max(3, I(c * (a.On("letters") && c >= 9 ? 0.62 : 0.40))), e = half + rim; bool garden = a["board"] == 5;
            g.Fill(-half, -th, -half, half, 0, half, (x, y, z) => { int i = (int)Floor((half - x) / c), j = (int)Floor((z + half) / c); bool d = (i + j) % 2 == 0; if (garden && y > -1) { double fx = (half - x) / c - i, fz = (z + half) / c - j; if (!d && (fx * c < 0.9 || fz * c < 0.9)) return sq1; } return d ? sq1 : sq0; }); if (rim > 0)
            {
                foreach (int q in new[] { 0, 1, 2, 3 }) { var p = g.At(0, 0, 0, q); int o = q % 2; p.Box(-e, -th, -e, e, 0, -half, frame); int l = Max(1, I(c * 0.06)); p.Box(-half - l, -1, -half - l, half + l, 0, -half, line); if (stand != 3) p.Box(-e, -th - Max(1, th / 3), -e, e, -th, e, frame); }
                if (a.On("letters") && c >= 9 && rim >= 6) { int k = Max(1, I((rim - 2) / 7.0)); for (int side = 0; side < 4; side++) { var p = g.At(0, 0, 0, side); for (int i = 0; i < 8; i++) { string s = side == 0 ? Letter[i] : side == 2 ? Letter[7 - i] : side == 3 ? Digit[7 - i] : Digit[i]; double cx = (3.5 - i) * c; var rows = s.Split(','); for (int r = 0; r < 5 * k; r++) for (int q = 0; q < 3 * k; q++) if (rows[r / k][q / k] == '#') p.Set((int)Floor(cx + 1.5 * k) - 1 - q, -1, -half - (rim + 5 * k) / 2 + 5 * k - 1 - r, line); } } }
            }
            int low = -th - (rim > 0 && stand != 3 ? Max(1, th / 3) : 0);
            if (stand == 2)
            {
                int h = Max(I(c * 3.4), 14 + low), w = Max(c < 3 ? 2 : 3, I(c * 0.62)), ap = Max(2, I(c * 0.75)), inn = Max(1, I(c * 0.2)); g.Box(-e + inn, low - ap, -e + inn, e - inn, low, e - inn, frame); g.Box(-e + inn + 2, low - ap, -e + inn + 2, e - inn - 2, low - 2, e - inn - 2, 0); foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) { double px = sx * (e - inn - w / 2.0), pz = sz * (e - inn - w / 2.0); g.Box(I(px - w / 2.0), low - ap - 1, I(pz - w / 2.0), I(px + w / 2.0), low, I(pz + w / 2.0), frame); Lathe(g, px, pz, Smooth(new[] { low - h, w * 0.34, low - h + w * 0.5, w * 0.52, low - h + w * 1.0, w * 0.30, low - h * 0.55, w * 0.46, low - ap - w * 0.8, w * 0.30, low - ap - w * 0.4, w * 0.56, low - ap, w * 0.42 }), frame, 0, (y, t) => Abs(y - (low - ap - w * 0.4)) < 0.7 ? line : frame); }
                foreach (int q in new[] { 0, 2 }) { var p = g.At(0, 0, 0, q); int dw = I(c * 1.2), y0 = low - ap + 1; p.Box(-dw, y0, -e + inn - 1, dw, low - 1, -e + inn + 1, line); p.Box(-dw + 1, y0 + 1, -e + inn - 1, dw - 1, low - 2, -e + inn, frame); p.Box(-1, (y0 + low) / 2 - 1, -e + inn - 2, 1, (y0 + low) / 2 + 1, -e + inn, gold); }
            }
            if (stand == 3) { int h = I(c * 3.0), s = Max(1, I(c * 0.16)); byte st0 = g.C(0x96938b), st1 = g.C(0xaeaba3), st2 = g.C(0x7c7972); int r = I(e * 0.62); g.Box(-e, low - s * 2, -e, e, low, e, st1); g.Box(-r - s * 2, low - s * 4, -r - s * 2, r + s * 2, low - s * 2, r + s * 2, st0); g.Box(-r, low - h, -r, r, low - s * 4, r, st0); g.Box(-r - s * 2, low - h, -r - s * 2, r + s * 2, low - h + s * 3, r + s * 2, st1); foreach (int q in new[] { 0, 1, 2, 3 }) { var p = g.At(0, 0, 0, q); int y0 = low - h + s * 5, y1 = low - s * 6; if (y1 - y0 > 4) { p.Box(-r + 2 * s, y0, -r, r - 2 * s, y1, -r + 1, 0); p.Box(-r + 2 * s, y0, -r + 1, r - 2 * s, y1, -r + 2, st2); } } }
        }
        void Disc(Pen p, int s, bool king)
        {
            double r = c * 0.39, h = Max(2, c * 0.24); int n = king ? 2 : 1; for (int i = 0; i < n; i++) { double y0 = i * h; Lathe(p, 0, 0, new[] { y0, r * 0.94, y0 + h * 0.3, r, y0 + h * 0.75, r, y0 + h, r * 0.92 }, main[s], 0, (y, t) => y > y0 + h * 0.36 && y < y0 + h * 0.64 && h > 3 ? dark[s] : main[s]); int top = (int)Ceiling(y0 + h) - 1; p.Fill(-r, top, -r, r, top + 1, r, (x, y, z) => { double q = Sqrt(x * x + z * z) / r; return q < 0.90 && q > 0.74 ? dark[s] : q < 0.30 ? light[s] : 0; }); }
        }

        // ---- pieces: the front looks to -z ----
        // On a small board a piece is a column of a few voxels: its height, its top and a head for the knight tell what it is.
        void Tiny(Pen p, char ch, int s)
        {
            int n = (int)c, k = "PRNBQK".IndexOf(ch), h = n == 1 ? new[] { 1, 2, 2, 2, 3, 3 }[k] : n < 4 ? new[] { 1, 2, 2, 3, 3, 4 }[k] + (n == 3 ? 1 : 0) : new[] { 3, 4, 4, 5, 6, 6 }[k]; h = Max(1, I(h * tall)); byte top = k > 3 ? gold : k == 3 || k == 0 && n > 2 ? light[s] : main[s]; int x0 = n == 4 ? -1 : 0, w = n == 4 ? 2 : 1;
            p.Box(x0, 0, x0, x0 + w, h, x0 + w, main[s]); if (h > 1) p.Box(x0, h - 1, x0, x0 + w, h, x0 + w, top);
            if (n == 3) { if (k > 0) { p.Box(-1, 0, 0, 2, 1, 1, dark[s]); p.Box(0, 0, -1, 1, 1, 2, dark[s]); } if (k == 1) { p.Box(-1, h - 1, 0, 2, h, 1, main[s]); p.Box(0, h - 1, -1, 1, h, 2, main[s]); } }
            if (k == 2 && n > 1) p.Box(x0, h - 1, x0 - 1, x0 + w, h, x0, main[s]); if (k == 5 && n > 2) { if (n == 4) p.Box(-1, h, 0, 1, h + 1, 1, gold); else p.Set(0, h, 0, gold); } if (k == 1 && n == 4) { p.Set(-1, h, -1, main[s]); p.Set(0, h, 0, main[s]); }
        }
        void Piece(Pen p, char kind, int s)
        { if (c < 5) { Tiny(p, kind, s); return; }
            double r = c * 0.385, h; switch (kind) { case 'K': h = 1.72; break; case 'Q': h = 1.55; r *= 0.97; break; case 'B': h = 1.30; r *= 0.88; break; case 'N': h = 1.24; r *= 0.92; break; case 'R': h = 1.06; r *= 0.94; break; default: h = 0.94; r *= 0.80; break; }
            h *= c * tall; if (style == 2) { Cubes(p, kind, s, c * 0.60, tall); return; } if (style == 1) { Figure(p, kind, s, r, h); return; } Turned(p, kind, s, r, h, style == 3);
        }
        static double[] P(double r, double h, params double[] v) { var o = new double[v.Length]; for (int i = 0; i < v.Length; i += 2) { o[i] = v[i] * h; o[i + 1] = v[i + 1] * r; } return o; }
        void Turned(Pen p, char kind, int s, double r, double h, bool simple)
        {
            byte m = main[s], d = dark[s], l = light[s]; double foot = Max(1, h * 0.045); Func<double, double, byte> paint = (y, t) => y < foot ? d : m; double[] body;
            if (simple) { body = kind == 'P' ? P(r, h, 0, 1, .10, 1, .60, .34, .68, .34) : kind == 'R' ? P(r, h, 0, 1, .10, 1, .62, .62, .78, .62, .78, .86, 1, .86) : kind == 'N' ? P(r, h, 0, 1, .10, 1, .30, .72) : P(r, h, 0, 1, .08, 1, .62, .32, .70, .34, .84, .62, .90, .62); }
            else switch (kind)
                {
                    case 'K': body = P(r, h, 0, 1, .045, 1, .065, .90, .10, .95, .13, .78, .18, .60, .27, .44, .42, .35, .55, .35, .57, .62, .605, .66, .62, .50, .645, .58, .665, .42, .80, .62, .84, .66, .86, .56, .885, .26, .89, .2); break;
                    case 'Q': body = P(r, h, 0, 1, .05, 1, .07, .90, .11, .95, .14, .78, .19, .58, .28, .43, .44, .33, .60, .33, .62, .60, .655, .64, .67, .46, .70, .54, .72, .40, .86, .64, .905, .74, .92, .70); break;
                    case 'B': body = P(r, h, 0, 1, .06, 1, .08, .90, .125, .95, .16, .76, .22, .56, .32, .42, .50, .33, .59, .33, .61, .62, .65, .64, .67, .42, .72, .50, .79, .58, .86, .50, .92, .28, .94, .12); break;
                    case 'R': body = P(r, h, 0, 1, .07, 1, .09, .90, .14, .95, .18, .80, .26, .66, .40, .57, .62, .54, .64, .76, .69, .78, .71, .64, .76, .70, .78, .82, 1, .84); break;
                    case 'N': body = P(r, h, 0, 1, .06, 1, .08, .90, .13, .95, .165, .80, .20, .74, .22, .84, .27, .84, .28, .6); break;
                    default: body = P(r, h, 0, 1, .08, 1, .10, .90, .16, .95, .21, .72, .30, .50, .46, .36, .57, .34, .59, .66, .645, .68, .66, .36, .72, .36); break;
                }
            Lathe(p, 0, 0, body, m, 0, paint); double u = h / 24;
            if (kind == 'P') { double b = h * 0.175 + (simple ? 0.3 : 0); Ball(p, 0, h - b, 0, b, b, b, m); }
            if (kind == 'K') { if (simple) Ball(p, 0, h * 0.90, 0, r * 0.42, h * 0.05, r * 0.42, l); double w = Max(0.9, h * 0.028), y0 = h * 0.87, y1 = h; int e = Max(1, I(w)); int x0 = -(e / 2); p.Box(x0, I(y0), x0, x0 + e, I(y1), x0 + e, l); int arm = Max(1, I(h * 0.038)), ym = I(h * 0.945); p.Box(x0 - arm, ym - e / 2, x0, x0 + e + arm, ym - e / 2 + e, x0 + e, l); }
            if (kind == 'Q') { double rr = r * (simple ? 0.62 : 0.74), y0 = h * 0.90; p.Fill(-rr - 1, h * (simple ? 0.84 : 0.885), -rr - 1, rr + 1, h * 0.945, rr + 1, (x, y, z) => { double q = Sqrt(x * x + z * z); if (q > rr || q < rr - Max(1, r * 0.20)) return 0; double t = Atan2(z, x) / (2 * PI) * 8; return Abs(t - Round(t)) < 0.27 || y < h * 0.905 && !simple ? l : 0; }); Lathe(p, 0, 0, new[] { h * 0.90, r * 0.50, h * 0.935, r * 0.36, h * 0.955, r * 0.18 }, m); double b = Max(0.9, h * 0.033); Ball(p, 0, h - b, 0, b, b, b, l); }
            if (kind == 'B') { if (simple) Ball(p, 0, h * 0.82, 0, r * 0.60, h * 0.13, r * 0.60, m); double b = Max(0.8, h * 0.035); Ball(p, 0, h - b, 0, b, b, b, l); double cut = Max(0.55, h * 0.022); p.Fill(-r, h * 0.74, -r, r, h * 0.92, 0, (x, y, z) => { double q = (y - h * 0.80) - (-x) * 0.95; return Abs(q) < cut && z < -r * 0.10 && x < r * 0.40 && p.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) != 0 ? h > 26 ? -1 : d : 0; }); }
            if (kind == 'R') { double rr = r * (simple ? 0.86 : 0.84), y0 = h * 0.88; p.Fill(-rr, y0, -rr, rr, h, rr, (x, y, z) => { double q = Sqrt(x * x + z * z); if (q < rr - Max(1.05, r * 0.26)) return -1; double t = Atan2(z, x) / (2 * PI) * (r < 9 ? 4 : 6); return Abs(t - Round(t)) < 0.17 && y > h * 0.90 ? -1 : 0; }); }
            if (kind == 'N') Horse(p, r, h, m, d, l, simple, 0);
        }
        static readonly double[] Head = { -.62, .24, -.76, .38, -.76, .55, -.64, .71, -.44, .84, -.20, .92, -.08, 1.0, .07, .925, .24, .87, .46, .77, .74, .655, .90, .565, .88, .49, .74, .445, .54, .46, .40, .515, .24, .52, .26, .43, .44, .35, .46, .24 };
        static readonly double[] ManeLine = { -.10, .97, -.30, .885, -.52, .775, -.69, .63, -.76, .46, -.72, .34 };
        static bool Inside(double[] o, double x, double y) { bool b = false; for (int i = 0, j = o.Length - 2; i < o.Length; j = i, i += 2) if (o[i + 1] > y != o[j + 1] > y && x < (o[j] - o[i]) * (y - o[i + 1]) / (o[j + 1] - o[i + 1]) + o[i]) b = !b; return b; }
        static double Away(double[] o, double kx, double ky, double x, double y, bool closed) { double best = 1e9; int n = o.Length; for (int i = 0; i < n - (closed ? 0 : 2); i += 2) { int j = (i + 2) % n; double ax = o[i] * kx, ay = o[i + 1] * ky, bx = o[j] * kx - ax, by = o[j + 1] * ky - ay, t = Max(0, Min(1, ((x - ax) * bx + (y - ay) * by) / (bx * bx + by * by + 1e-9))); best = Min(best, Sq(x - ax - bx * t) + Sq(y - ay - by * t)); } return Sqrt(best); }
        // a horse head from its side outline, thinner towards the edges
        void Horse(Pen p, double r, double h, byte m, byte d, byte l, bool simple, int dress)
        {
            double fat = r * 0.44; p.Fill(0, h * 0.24, -r, 1, h, r, (_, y, z) => { double fx = -z / r, fy = y / h; if (!Inside(Head, fx, fy)) return 0; double e = Away(Head, r, h, -z, y, true), w = fat * (0.42 + 0.58 * Min(1, e / (r * 0.26))); bool nose = fx > 0.42 && fy < 0.72; if (nose) w *= 0.80; if (fy > 0.93) w = Max(w, r * 0.30); double mane = simple ? 9 : Away(ManeLine, r, h, -z, y, false); bool hair = mane < Max(0.8, r * 0.15); if (hair) w = Max(1.0, w * 0.74); int n = Max(1, I(w)); int iy = (int)Floor(y), iz = (int)Floor(z); for (int x = -n; x < n; x++) { bool skinSide = x == -n || x == n - 1; byte q = hair ? d : m; if (dress > 0 && !hair) { if (Abs(fx * 0.9 + (fy - 0.70) * 1.6 - 0.18) < 0.055 || Abs(fx - 0.62) < 0.05 && fy < 0.75) q = gold; else if (fy < 0.42) q = cloak[dress - 1]; } if (fy > 0.93 && Abs(x + 0.5) < r * 0.10) continue; p.Set(x, iy, iz, q); } return 0; });
            // eyes, nostrils and the mouth
            foreach (int s in new[] { -1, 1 }) { void Dot(double fx, double fy, double size, byte q) { p.Fill(s < 0 ? -r : 0, fy * h - size, -fx * r - size, s < 0 ? 0 : r, fy * h + size, -fx * r + size, (x, y, z) => { if (Sq(y - fy * h) + Sq(z + fx * r) > size * size) return 0; int ix = (int)Floor(x), iy = (int)Floor(y), iz = (int)Floor(z); return p.Get(ix, iy, iz) != 0 && p.Get(ix + s, iy, iz) == 0 ? q : 0; }); } Dot(.24, .775, Max(0.72, r * 0.085), r < 7 ? d : black); Dot(.76, .575, Max(0.6, r * 0.05), d); if (r > 7) for (double t = 0; t < 1; t += 0.8 / r) Dot(.86 - t * 0.32, .495 + t * 0.02, 0.6, d); }
        }

        // after the set of the Bauhaus: the shape tells how the piece moves
        void Cubes(Pen p, char kind, int s, double w, double k)
        {
            byte m = main[s], l = light[s], d = dark[s]; int n = Max(3, I(w)), b = n / 2; int hh = Max(3, I(n * k)); void Cube(int x0, int y0, int z0, int x1, int y1, int z1) { p.Box(x0, y0, z0, x1, y1, z1, m); p.Box(x0, y0, z0, x1, y0 + 1, z1, y0 == 0 ? d : m); }
            switch (kind)
            {
                case 'P': { int q = Max(3, I(n * 0.66)); Cube(-q / 2, 0, -q / 2, q - q / 2, I(q * k), q - q / 2); break; }
                case 'R': Cube(-b, 0, -b, n - b, hh, n - b); break;
                case 'N': { int f = n / 2; Cube(-b, 0, -b, n - b, hh / 2 + 1, n - b); p.Box(-b, hh / 2 + 1, -b, n - b, I(hh * 1.35), -b + f, l); break; }
                case 'B': { double hb = hh * 1.45, t = Max(1.2, n * 0.20); p.Fill(-b, 0, -b, n - b, hb, n - b, (x, y, z) => { double qx = (x - (n - 2 * b) / 2.0) / (n / 2.0), qy = y / hb * 2 - 1; return Abs(Abs(qx) - Abs(qy)) * n / 2 < t ? y < 1 ? d : m : 0; }); break; }
                case 'Q': { Cube(-b, 0, -b, n - b, hh, n - b); double q = n * 0.42; Ball(p, (n - 2 * b) / 2.0, hh + q * 0.92, (n - 2 * b) / 2.0, q, q, q, l); break; }
                default: { Cube(-b, 0, -b, n - b, hh, n - b); double q = n * 0.42, o = (n - 2 * b) / 2.0; p.Fill(-b, hh, -b, n - b, hh + I(n * 0.62 * k), n - b, (x, y, z) => Abs(x - o) + Abs(z - o) < q * 1.22 ? l : 0); break; }
            }
        }

        // little people: gown, belt, face and what they hold
        void Figure(Pen p, char kind, int s, double r, double h)
        {
            byte m = main[s], d = dark[s], l = light[s], ck = cloak[s]; double u = h / 26, hair = 0; int foot = Max(1, I(h * 0.06)); Lathe(p, 0, 0, new[] { 0, r, foot, r }, ck);
            if (kind == 'N') { Lathe(p, 0, 0, new[] { foot, r * 0.86, h * 0.25, r * 0.62 }, d); Horse(p, r, h, m, d, l, false, s + 1); return; }
            if (kind == 'R')
            {
                Lathe(p, 0, 0, new[] { foot, r * 0.86, h * 0.72, r * 0.70, h * 0.74, r * 0.92, h, r * 0.92 }, m, 0, (y, t) => { int row = (int)(y / Max(2, h * 0.095)); double q = t / (2 * PI) * 8 + (row & 1) * 0.5; return y > h * 0.72 && y < h * 0.79 ? l : (q - Floor(q)) * 2 * PI * r / 8 < 0.9 || y % Max(2, h * 0.095) < 1 && h > 24 ? d : m; }); double rr = r * 0.92; p.Fill(-rr, h * 0.84, -rr, rr, h, rr, (x, y, z) => { double q = Sqrt(x * x + z * z); if (q < rr - Max(1.05, r * 0.24)) return -1; double t = Atan2(z, x) / (2 * PI) * (r < 9 ? 4 : 6); return Abs(t - Round(t)) < 0.17 && y > h * 0.89 ? -1 : 0; }); int dw = Max(1, I(r * 0.24)); p.Fill(-dw, foot, -r, dw, h * 0.34, 0, (x, y, z) => Sqrt(x * x + z * z) > r * 0.52 && p.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) != 0 && (y < h * 0.26 || Abs(x) < dw - 0.6 || dw < 2) ? ck : 0); foreach (int q in new[] { 0, 1, 2, 3 }) { var w = p.At(0, 0, 0, q); w.Fill(-0.5 * Max(1, u), h * 0.48, -r, 0.5 * Max(1, u) + 0.01, h * 0.62, -r * 0.4, (x, y, z) => w.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) != 0 ? black : 0); } return;
            }
            double sh = h * (kind == 'P' ? 0.60 : 0.64), hr = kind == 'P' ? h * 0.115 : h * 0.088, hy = sh + hr * 0.95, ar = Max(0.9, 1.35 * u); var gown = P(r, h, 0, .84, .20, .66, .40, .50, kind == 'P' ? .56 : .60, .54, kind == 'P' ? .60 : .64, .34); bool pawn = kind == 'P';
            Lathe(p, 0, 0, gown, m, 0, (y, t) => { double q = t / PI * 180; if (y < foot) return ck; if (Abs(y - h * 0.40) < Max(0.6, 0.7 * u)) return gold; if (y < h * 0.10 && !pawn) return gold; bool front = Abs(Abs(t) - PI / 2) < 0.42 && t < 0; return pawn && y > h * 0.40 ? steel : front && !pawn ? y > h * 0.40 ? l : l : m; });
            if (!pawn) Lathe(p, 0, r * 0.16, P(r, h, .04, .92, .30, .72, .60, .58, .645, .36), ck, 0, null); if (!pawn) Lathe(p, 0, -r * 0.10, gown, m, 0, (y, t) => { bool front = t < 0 && Abs(t + PI / 2) < 0.50; return y < foot ? ck : y < h * 0.10 || Abs(y - h * 0.40) < Max(0.6, 0.7 * u) ? gold : front ? l : m; });
            Ball(p, 0, hy, 0, hr, hr * 1.08, hr, skin); foreach (int q in new[] { -1, 1 }) p.Set(q > 0 ? I(hr * 0.38) : -I(hr * 0.38) - 1, I(hy + hr * 0.15), -I(hr * 0.98) , black);
            // arms meet in front
            foreach (int q in new[] { -1, 1 }) { double ex = q * r * 0.56, ey = h * 0.49; Rod(p, q * r * 0.46, sh - ar, 0, ex, ey, -r * 0.20, ar, ar * 0.9, pawn ? steel : ck); Rod(p, ex, ey, -r * 0.20, q * (kind == 'B' || pawn ? r * 0.50 : r * 0.10), h * 0.46, -r * 0.66, ar * 0.9, ar * 0.8, pawn ? steel : ck); Ball(p, q * (kind == 'B' || pawn ? r * 0.50 : r * 0.10), h * 0.46, -r * 0.72, ar * 0.9, ar * 0.9, ar * 0.9, skin); }
            double top = hy + hr;
            if (kind == 'K') { p.Fill(-hr * 1.1, hy - hr * 1.7, -hr * 1.5, hr * 1.1, hy - hr * 0.10, -hr * 0.2, (x, y, z) => Abs(x) < hr * (0.35 + 0.6 * (y - hy + hr * 1.7) / (hr * 1.6)) && z > -hr * 1.25 && Sqrt(x * x + z * z) > hr * 0.55 ? white : 0); Crown(p, hy + hr * 0.35, h * 0.995, hr * 1.12, gold); int e = Max(1, I(0.9 * u)); int bz = -I(r * 0.72) - e; p.Box(-(e / 2), foot, bz, -(e / 2) + e, I(h * 0.44), bz + e, steel); int gd = Max(1, I(1.7 * u)); p.Box(-(e / 2) - gd, I(h * 0.43), bz, -(e / 2) + e + gd, I(h * 0.43) + e, bz + e, gold); p.Box(-(e / 2), I(h * 0.44), bz, -(e / 2) + e, I(h * 0.52), bz + e, gold); }
            if (kind == 'Q') { byte hc = g.C(s == 0 ? 0xc9973f : 0x4a2f22); p.Fill(-hr * 1.25, h * 0.46, -hr, hr * 1.25, hy + hr * 0.9, hr * 1.4, (x, y, z) => { double q = Sqrt(x * x + z * z); return q < hr * 1.22 && z > -hr * 0.30 && (y > hy - hr * 0.8 || z > 0) && p.Get((int)Floor(x), (int)Floor(y), (int)Floor(z)) != skin ? hc : 0; }); Crown(p, hy + hr * 0.45, h * 0.96, hr * 1.02, gold); Ball(p, 0, h * 0.50, -r * 0.80, Max(0.9, 1.3 * u), Max(0.9, 1.3 * u), Max(0.9, 1.0 * u), g.C(0xc0392f)); }
            if (kind == 'B') { p.Fill(-hr * 1.1, hy + hr * 0.30, -hr * 1.1, hr * 1.1, h, hr * 1.1, (x, y, z) => { double v = (y - hy - hr * 0.30) / (h - hy - hr * 0.30), w = hr * 1.05 * (v < 0.45 ? 1 : Sqrt(Max(0, 1 - Sq((v - 0.45) / 0.55)))); if (Abs(x) > w || Abs(z) > hr * 1.02 * (1 - v * 0.75) || Abs(z) < 0.5 && v > 0.62 && hr > 3) return 0; return Abs(x) < Max(0.55, hr * 0.18) || v < 0.18 ? gold : white; }); double sx = -r * 0.62; int e = 0; Rod(p, sx, foot, -r * 0.78, sx, h * 0.80, -r * 0.78, Max(0.6, 0.55 * u), Max(0.6, 0.55 * u), gold); for (double t = -0.4; t < 4.6; t += 0.15) { double q = 2.1 * u * (1 - t * 0.09) + 0.4; Rod(p, sx - q + Cos(t) * q + e, h * 0.80 + Sin(t) * q, -r * 0.78, sx - q + Cos(t + 0.15) * q, h * 0.80 + Sin(t + 0.15) * q, -r * 0.78, Max(0.6, 0.55 * u), Max(0.6, 0.55 * u), gold); } }
            if (pawn) { p.Fill(-hr * 1.3, hy - hr * 0.2, -hr * 1.3, hr * 1.3, top + hr * 0.6, hr * 1.3, (x, y, z) => { double q = Sqrt(x * x + z * z + Sq(Max(0, y - hy - hr * 0.25) * 0.86)); if (q > hr * 1.20) return 0; if (y < hy + hr * 0.38 && z < 0 && Abs(x) < hr * 0.80 && !(Abs(x) < 0.5 && hr > 2.6)) return 0; return steel; }); double sx = -r * 0.62; Rod(p, sx, foot, -r * 0.72, sx, h * 0.93, -r * 0.72, 0.6, 0.6, g.C(0x7a5233)); p.Set((int)Floor(sx), I(h * 0.93), (int)Floor(-r * 0.72), steel); p.Set((int)Floor(sx), I(h * 0.93) + 1, (int)Floor(-r * 0.72), steel); double sy = h * 0.34, sr = r * 0.52; p.Fill(r * 0.20, sy - sr * 1.3, -r * 0.95, r * 0.20 + 2 * sr, sy + sr, -r * 0.95 + Max(1, 1.1 * u), (x, y, z) => { double dx = Abs(x - r * 0.20 - sr) / sr, dy = (y - sy) / sr; bool inn = dy > 0 ? dx < 1 : dx < Sqrt(Max(0, 1 + dy / 1.3)); if (!inn) return 0; return dx < 0.22 || Abs(dy - 0.25) < 0.22 ? l : ck; }); }
        }
        void Crown(Pen p, double y0, double y1, double r, byte q) { p.Fill(-r - 0.5, y0, -r - 0.5, r + 0.5, y1, r + 0.5, (x, y, z) => { double e = Sqrt(x * x + z * z), v = (y - y0) / (y1 - y0); if (e > r + v * 0.6 || e < r - Max(1.0, r * 0.32)) return 0; double t = Atan2(z, x) / (2 * PI) * (r < 4 ? 4 : 6); t = Abs(t - Round(t)) * 2; return v < 0.42 || t < 1.15 - v ? q : 0; }); }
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
