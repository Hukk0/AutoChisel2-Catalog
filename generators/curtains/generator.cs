using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CurtainsGenerator : IShapeGenerator
{
    public string Name => "Curtains";
    public string DisplayName => Lang.L("Curtains and blinds", "Шторы и жалюзи");
    public string Description => Lang.L(
        "Curtains with real folds: straight, tied back, with swags, café and theatre curtains, tulle; roller, Roman and slat blinds, vertical and bamboo blinds, bead curtains, noren and shutters. They open by per cent, with patterns, a rail and a window behind.",
        "Шторы с настоящими складками: прямые, с подхватами, с ламбрекеном, кафе и театральные, тюль; рулонные, римские и обычные жалюзи, вертикальные, бамбуковые, занавески из бусин, норэн и ставни. Открываются на сколько нужно, с узорами, карнизом и окном сзади.");

    static readonly string[] Kinds = { "Straight|Straight curtains|Прямые шторы", "Tied|Tied back|С подхватами", "One|One side|На одну сторону", "Tulle|Curtains and tulle|Шторы с тюлем", "Swags|Swags and tails|Со свагами и косами", "Valance|Scalloped valance|Ламбрекен с фестонами", "Cafe|Café curtains|Кафе-шторы", "Theatre|Theatre curtain|Театральный занавес",
        "Roman|Roman blind|Римская штора", "Roller|Roller blind|Рулонная штора", "Slats|Slat blinds|Жалюзи", "Vertical|Vertical blinds|Вертикальные жалюзи", "Pleated|Pleated blind|Плиссе", "Bamboo|Bamboo blind|Бамбуковая штора", "Beads|Bead curtain|Занавеска из бусин", "Macrame|Macrame|Макраме", "Noren|Noren|Норэн", "Shower|Shower curtain|Штора для ванной", "Shutters|Shutters|Ставни" };
    static readonly string[] Patterns = { "Plain|Plain|Гладкая", "Stripes|Stripes|Полосы", "Rows|Rows across|Поперечные полосы", "Checks|Checks|Клетка", "Dots|Dots|Горошек", "Flowers|Flowers|Цветы", "Diamonds|Diamonds|Ромбы", "Ombre|From light to dark|Градиент", "Border|Border along the edge|Кайма по краю", "Leaves|Leaves|Листья", "Stars|Stars|Звёзды", "Damask|Damask|Дамаск" };
    static readonly string[] Rails = { "Pole|Pole with balls|Карниз с шарами", "Wood|Wooden pole with rings|Деревянный с кольцами", "Flat|Flat rail|Плоский", "Box|Box pelmet|Короб", "None|None|Без карниза" };
    static readonly string[] Windows = { "None|None|Нет", "Plain|Window|Окно", "Cross|Window with bars|Окно с переплётом", "Sky|Window with a view|Окно с видом", "Night|Window at night|Окно ночью", "Arch|Arched window|Арочное окно" };

    public ShapeParameter[] Parameters => new[]
    {
        Menu("kind", "Kind", "Вид", Kinds), Slider("width", "Width, voxels", "Ширина, вокс.", 48, 12, 320), Slider("height", "Height, voxels", "Высота, вокс.", 48, 12, 256), Slider("open", "Open, %", "Открыты, %", 35, 0, 100), Slider("fold", "Width of a fold, voxels", "Ширина складки, вокс.", 4, 2, 24), Slider("depth", "Depth of the folds, voxels", "Глубина складок, вокс.", 2, 1, 12),
        Menu("pattern", "Pattern", "Узор", Patterns), Slider("scale", "Size of the pattern, voxels", "Размер узора, вокс.", 8, 4, 48), Menu("main", "Colour", "Цвет", Paints), Menu("second", "Second colour", "Второй цвет", Paints), Menu("trim", "Fringe, ties and rail", "Бахрома, подхваты и карниз", Paints), Check("fringe", "Fringe along the edge", "Бахрома по краю", false),
        Menu("rail", "Rail", "Карниз", Rails), Menu("window", "Behind", "Сзади", Windows, 3), Slider("seed", "Variant", "Вариант", 1, 1, 99)
    };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var g = new Pen(); int W = a["width"], H = a["height"], fold = a["fold"], deep = a["depth"], seed = a["seed"]; double open = a["open"] / 100.0; string kind = Id(Kinds, a["kind"]), rail = Id(Rails, a["rail"]);
        int own = kind == "Theatre" ? 0x8f2430 : kind == "Bamboo" || kind == "Shutters" ? 0xc99a62 : kind == "Slats" || kind == "Vertical" || kind == "Macrame" ? 0xf2efe8 : kind == "Valance" ? 0x2f8f8c : kind == "Noren" ? 0x24365f : kind == "Shower" ? 0xa9d3df : 0xb5342e;
        int rgb = a["main"] > 0 ? PaintRgb[a["main"] - 1] : own, other = a["second"] > 0 ? PaintRgb[a["second"] - 1] : kind == "Shower" ? 0xe9c03f : 0xf2efe8, trim = a["trim"] > 0 ? PaintRgb[a["trim"] - 1] : kind == "Shutters" ? 0x484a50 : 0xcf9f35;
        var cloth = new Cloth(a, g, rgb, other, seed, W, H); byte gold = g.C(trim), goldDark = g.C(Tint(trim, 0.78)); bool fringe = a.On("fringe") || kind == "Theatre" || kind == "Valance" || kind == "Swags"; double size = Max(1, H / 48.0); int s = Max(1, (int)Round(size));
        // the wall side is at z = 0, the cloth hangs in front of it; x runs from 0 to W
        int x0 = -(W / 2), top = H, zc = -deep - s; Behind(g, Id(Windows, a["window"]), x0, W, H, s, seed);
        // one piece of cloth between left(y) and right(y): full is how wide it would be if flat, the folds get narrow when it is gathered
        void Piece(Func<int, double> left, Func<int, double> right, double full, int y0, int y1, int z, double shift, bool lace = false, Func<int, double> amp = null)
        {
            for (int y = y0; y < y1; y++)
            {
                double l = left(y), r = right(y), w = Max(1, r - l); int n = Max(1, (int)Round(full / (fold * 2.2)));
                for (int x = (int)Round(l); x < (int)Round(r); x++)
                {
                    double t = (x + 0.5 - l) / w, wave = 0.5 + 0.5 * Cos(t * n * 2 * PI + shift), am = amp == null ? 1 : amp(y); int d = (int)Round(wave * (deep - 1) * am), zz = z + (deep - 1) - d;
                    if (lace && ((x + y) & 1) == 0 && y > y0 + s && y % (6 * s) != 0) continue;
                    byte c = cloth.At(t * full + shift * 9, y - y0, y1 - y0, wave * am, t); if (fringe && y - y0 < 2 * s) c = y - y0 < s && ((x / s) & 1) == 0 ? (byte)0 : gold; if (c == 0) continue;
                    g.Box(x0 + x, y, zz, x0 + x + 1, y + 1, z + deep, c);
                }
            }
        }
        int cover = (int)Round(W * (0.5 - 0.36 * open)); bool boxes = rail == "Box"; int hang = top - (rail == "None" ? 0 : s);
        void Rail(int front, int over = 0)
        {
            int l = x0 - over - s, r = x0 + W + over + s, y = top - s; byte wood = g.C(a["trim"] > 0 ? trim : 0x6a452b);
            if (rail == "Pole" || rail == "Wood") { byte c = rail == "Wood" ? wood : gold; g.Box(l, y, front - s, r, y + s, front, c); foreach (int e in new[] { l, r }) Ball(g, e + (e < 0 ? 0 : 0), y + s * 0.5, front - s * 0.5, 1.35 * s + 0.2, 1.35 * s + 0.2, 1.35 * s + 0.2, c); g.Box(x0 + s, y, front, x0 + 2 * s, y + s, 0, c); g.Box(x0 + W - 2 * s, y, front, x0 + W - s, y + s, 0, c); if (rail == "Wood") for (int x = 0; x < W; x += Max(3, fold)) if (kind == "Theatre" || x < cover || x > W - cover || cover * 2 > W - 2) g.Box(x0 + x, y - s, front - s, x0 + x + s, y + 2 * s, front, gold); }
            else if (rail == "Flat") g.Box(l + s, y, front - s, r - s, y + s, 0, a["trim"] > 0 ? gold : g.C(0xf2efe8));
            else if (boxes) { int b = 5 * s; g.Box(l, top - b, front - 2 * s, r, top + s, front - s, wood); g.Box(l, top - b, front - 2 * s, l + s, top + s, 0, wood); g.Box(r - s, top - b, front - 2 * s, r, top + s, 0, wood); g.Box(l, top, front - 2 * s, r, top + s, 0, wood); g.Box(l - s, top + s, front - 3 * s, r + s, top + 2 * s, 0, g.C(Tint(a["trim"] > 0 ? trim : 0x6a452b, 1.15))); g.Box(l, top - b, front - 3 * s, r, top - b + s, front - 2 * s, gold); }
        }
        // a cloth pulled to the side by a tie at the height t
        void Tied(int y0, bool leftSide, int z, double t = 0.38, double narrow = 0.16)
        {
            int ty = y0 + (int)((hang - y0) * t); double half = W * 0.5 * (1 - open * 0.35), tie = Max(3, W * narrow * (1 - open * 0.4));
            double Edge(int y) { double q; if (y >= ty) { q = (y - ty) / (double)Max(1, hang - ty); return tie + (half - tie) * Pow(q, 0.62); } q = (ty - y) / (double)Max(1, ty - y0); return tie + tie * 0.75 * Pow(q, 0.8); }
            if (leftSide) Piece(y => 0, Edge, half * 1.3, y0, hang, z, 0, false, y => Abs(y - ty) < 2 * s ? 0.3 : 1); else Piece(y => W - Edge(y), y => W, half * 1.3, y0, hang, z, 0, false, y => Abs(y - ty) < 2 * s ? 0.3 : 1);
            int e = (int)Round(tie), b = 2 * s; g.Box(leftSide ? x0 - s : x0 + W - e - s, ty - b / 2, z - s, leftSide ? x0 + e + s : x0 + W + s, ty + b - b / 2, z + deep, gold); int m = leftSide ? x0 + e - s : x0 + W - e; g.Box(m, ty - 4 * s, z - s, m + s, ty, z, gold); g.Box(m - (s + 1) / 2, ty - 7 * s, z - s, m + s + (s + 1) / 2, ty - 4 * s, z, goldDark);
        }
        // scallops with a fringe: n arcs of the height t under the rail
        void Scallops(int n, int t, int z, bool drape)
        {
            for (int x = 0; x < W; x++)
            {
                double q = (x + 0.5) / W * n, v = q - Floor(q), arc = Sin(PI * v); int low = top - (int)Round(t * (0.45 + 0.55 * arc));
                for (int y = low; y < top; y++) { double k = drape ? Sqrt(Sq((v - 0.5) * 2) * 0.55 + Sq((top - y) / (double)Max(1, t))) : 0; double wave = drape ? 0.5 + 0.5 * Cos(k * t / Max(1.5, fold * 0.75) * 2 * PI) : 0.5 + 0.5 * Cos((x + 0.5) / Max(3, fold) * PI); int d = (int)Round(wave * Max(1, deep - 1)); byte c = cloth.At(x, y - low, t, wave, v); if (y < low + 2 * s) c = y < low + s && ((x / s) & 1) == 0 ? (byte)0 : gold; if (c != 0) g.Box(x0 + x, y, z - d, x0 + x + 1, y + 1, z + 1, c); }
            }
            if (!drape) return; for (int i = 0; i <= n; i++) { int x = x0 + (int)Round(W * i / (double)n); x = Min(x0 + W - 3 * s, Max(x0, x - s)); g.Box(x, top - t / 3, z - deep - s, x + 3 * s, top, z, gold); g.Box(x, top - t / 3 - 2 * s, z - deep - s, x + 3 * s, top - t / 3, z - deep, goldDark); }
        }
        switch (kind)
        {
            case "Straight": case "Tulle":
                if (kind == "Tulle") { var white = new Cloth(a, g, 0xf2efe8, 0xe6e2d8, seed, W, H) { plain = true }; var keep = cloth; cloth = white; bool f0 = fringe; fringe = false; Piece(y => 0, y => W, W * 1.4, s, hang, zc + deep, 0.7, true); cloth = keep; fringe = f0; }
                { int z = kind == "Tulle" ? zc - s : zc; Piece(y => 0, y => cover, W * 0.62, 0, hang, z, 0); Piece(y => W - cover, y => W, W * 0.62, 0, hang, z, 0); Rail(z + deep / 2); }
                break;
            case "Tied": Tied(0, true, zc); Tied(0, false, zc); Rail(zc + deep / 2); break;
            case "One": { double w = W * (1 - 0.68 * open); Piece(y => W - w, y => W, W * 1.25, 0, hang, zc, 0); Rail(zc + deep / 2); } break;
            case "Swags": Tied(0, true, zc, 0.32, 0.13); Tied(0, false, zc, 0.32, 0.13); Rail(zc + deep / 2); { int n = Max(1, (int)Round(W / (26.0 * size))), t = Max(5, (int)(H * 0.24)); Scallops(n, t, zc - 1, true); foreach (bool left in new[] { true, false }) for (int i = 0; i < 4; i++) { int w = Max(2, 2 * s), x = left ? x0 + i * w : x0 + W - (i + 1) * w, low = top - (int)(H * (0.46 - 0.075 * i)); for (int y = low; y < top; y++) { byte c = y < low + s ? gold : cloth.At(i * w, y - low, H, (i & 1) == 0 ? 1 : 0.2, 0.5); g.Box(x, y, zc - deep - 1 - (i & 1) * s, x + w, y + 1, zc, c); } } } break;
            case "Valance": { int n = Max(2, (int)Round(W / (12.0 * size))), t = Max(5, (int)Min(H, 18 * size)); Scallops(n, t, zc + deep - 1, false); g.Box(x0, top - 3 * s, zc - s, x0 + W, top - 2 * s, zc + deep, gold); Rail(zc + deep / 2); } break;
            case "Cafe": { int m = (int)(H * 0.56); g.Box(x0 - s, m, zc + deep / 2 - s, x0 + W + s, m + s, zc + deep / 2, gold); int c0 = cover; Piece(y => 0, y => c0, W * 0.62, 0, m, zc, 0); Piece(y => W - c0, y => W, W * 0.62, 0, m, zc, 0); for (int x = 0; x < W; x += Max(3, fold)) if (x < c0 || x >= W - c0) g.Box(x0 + x, m - s, zc, x0 + x + s, m + 2 * s, zc + deep, gold); int v = Max(4, (int)(H * 0.2)); Piece(y => 0, y => W, W * 1.2, top - v, hang, zc, 0); Rail(zc + deep / 2); } break;
            case "Theatre": { Tied(0, true, zc, 0.3, 0.12); Tied(0, false, zc, 0.3, 0.12); int n = Max(3, (int)Round(W / (18.0 * size))), t = Max(6, (int)(H * 0.2)); Scallops(n, t, zc - 1, true); Rail(zc + deep / 2); g.Box(x0 - 2 * s, 0, zc, x0 - s, top, 0, goldDark); g.Box(x0 + W + s, 0, zc, x0 + W + 2 * s, top, 0, goldDark); } break;
            case "Roman":
                {
                    int low = (int)(H * 0.86 * open), n = Max(3, H / (9 * s)), step = Max(3, H / n); int bunch = Min(top - low - 2 * s, (int)(open * n) * 2 * s); for (int y = low; y < hang; y++) { int q = y - low - bunch; double v = q < 0 ? ((y - low) % (2 * s)) / (2.0 * s) : (q % step) / (double)step; int d = q < 0 ? 2 * s + (v < 0.5 ? s : 0) : v < 0.12 ? s * 2 : v < 0.3 ? s : 0; for (int x = 0; x < W; x++) { byte c = cloth.At(x, q < 0 ? y - low : H - (hang - y), H, v < 0.12 ? 1 : 0.55, 0.5); if (y < low + s) c = gold; g.Box(x0 + x, y, -s - d, x0 + x + 1, y + 1, -s + 1 + (d > 0 ? 0 : 0), c); } } Rail(-s);
                    for (int i = 1; i < 4; i++) g.Box(x0 + W * i / 4, low, -s, x0 + W * i / 4 + s, hang, 0, goldDark);
                }
                break;
            case "Roller": { int low = (int)(H * 0.9 * open), r = 2 * s; for (int y = low; y < top - s; y++) for (int x = 0; x < W; x++) g.Box(x0 + x, y, -s, x0 + x + 1, y + 1, 0, cloth.At(x, y - low, H, 0.6, 0.5)); g.Fill(x0 - s, top - 2 * r, -2 * r, x0 + W + s, top, 0, (x, y, z) => Sq(y - top + r) + Sq(z + r) <= r * r + 0.3 ? cloth.At(x - x0, y, H, 0.8, 0.5) : 0); g.Box(x0 - s, low, -2 * s, x0 + W + s, low + s, 0, gold); g.Box(x0 - 2 * s, top - 2 * r, -2 * r, x0 - s, top, 0, goldDark); g.Box(x0 + W + s, top - 2 * r, -2 * r, x0 + W + 2 * s, top, 0, goldDark); int m = W / 2; g.Box(x0 + m, low - 4 * s, -s, x0 + m + s, low, 0, gold); g.Box(x0 + m - s, low - 6 * s, -s, x0 + m + 2 * s, low - 4 * s, 0, goldDark); g.Box(x0 + s, Max(0, H / 3), -2 * r, x0 + 2 * s, top - r, -2 * r + s, g.C(0xf2efe8)); if (low - 6 * s < 0) { } } break;
            case "Slats": { int low = (int)(H * 0.84 * open), step = Max(2, 3 * s), tight = s + 1 > 1 ? s : 1, n = (int)((top - 3 * s) / step), up = (int)(open * n); int y = top - 3 * s, i = 0; g.Box(x0, y, -3 * s, x0 + W, top, 0, gold == 0 ? gold : cloth.Flat(0)); for (y -= step; i < n - up && y >= 0; i++, y -= step) { g.Box(x0, y, -2 * s, x0 + W, y + Max(1, s / 2), 0, cloth.Flat(i)); g.Box(x0, y + Max(1, s / 2), -s, x0 + W, y + Max(1, s / 2) + (s > 1 ? 1 : 0), 0, cloth.Flat(i)); } int end = Max(0, y + step - up * (tight + 0) - 2 * s); for (int j = 0; j < up; j++) g.Box(x0, Max(0, y + step - (j + 1) * tight), -2 * s, x0 + W, Max(1, y + step - j * tight), 0, cloth.Flat(j)); g.Box(x0, end, -2 * s, x0 + W, end + s, 0, goldDark); foreach (double q in W > 40 ? new[] { 0.14, 0.5, 0.86 } : new[] { 0.2, 0.8 }) g.Box(x0 + (int)(W * q), end, -2 * s - 1, x0 + (int)(W * q) + s, top - 3 * s, -2 * s, gold); } break;
            case "Vertical": { int w = Max(2, fold), step = w + (open > 0.02 ? 1 : 0), all = (int)(W * (1 - 0.75 * open)); g.Box(x0, top - 2 * s, -2 * s, x0 + W, top, 0, goldDark); for (int x = 0, i = 0; x + w <= W; x += open > 0.3 && x > all ? 100000 : step, i++) g.Box(x0 + x, s, -s - (i & 1), x0 + x + w, top - 2 * s, -s + 1 - (i & 1), cloth.Flat(i)); g.Box(x0, s, -s - 1, x0 + Min(W, all + step), 2 * s, -s, gold); g.Box(x0 + W - 2 * s, H / 4, -2 * s, x0 + W - s, top - 2 * s, -s, gold); } break;
            case "Pleated": { int low = (int)(H * 0.88 * open); for (int y = low; y < top - s; y++) { int q = (y - low) % (2 * Max(1, s)); g.Box(x0, y, -s - (q < s ? 1 : 0), x0 + W, y + 1, 0, cloth.At(0, y - low, H, q < s ? 0.95 : 0.35, 0.5)); } g.Box(x0, low, -2 * s, x0 + W, low + s, 0, gold); g.Box(x0, top - s, -2 * s, x0 + W, top, 0, gold); } break;
            case "Bamboo": { int low = (int)(H * 0.86 * open); for (int y = low; y < top - s; y++) { int q = (y - low) / Max(1, s); byte c = cloth.Flat(q); g.Box(x0, y, -s - (q & 1), x0 + W, y + 1, 0, c); } if (open > 0.03) { double r = Min(H * 0.12, s * (1.5 + 3 * open)); g.Fill(x0, low, -2 * r, x0 + W, low + 2 * r, 0, (x, y, z) => { double d = Sqrt(Sq(y - low - r) + Sq(z + r)); return d > r ? 0 : ((int)(d / Max(1, s)) & 1) == 0 ? cloth.Flat(0) : cloth.Flat(1); }); } g.Box(x0, top - s, -2 * s, x0 + W, top, 0, goldDark); foreach (double q in new[] { 0.2, 0.8 }) g.Box(x0 + (int)(W * q), low, -s - 2, x0 + (int)(W * q) + s, top - s, -s, cloth.Second()); } break;
            case "Beads": BeadPicture(g, x0, W, H, s, seed, open, cloth, gold); break;
            case "Macrame":
                {
                    byte c = cloth.Flat(0), d = cloth.Flat(1), e = cloth.Second(); int unit = 4 * s, z = -s; g.Box(x0 - s, top - s, z - s, x0 + W + s, top, 0, g.C(0x7a5232));
                    for (int x = 0; x < W; x++) for (int y = 0; y < H - s; y++) { double u = Abs((x + 0.5) / W - 0.5) * 2, low = H * (0.12 + 0.5 * open + 0.3 * u) , net = H * (0.42 + 0.35 * open + 0.2 * (1 - u)); int q = H - 1 - y; if (y < low) continue; bool on = y > net ? ((x + q) % (2 * unit) < s || ((x - q) % (2 * unit) + 2 * unit) % (2 * unit) < s || y > H - 3 * s) : x % (2 * s) < s; if (!on) continue; bool knot = y > net && (x + q) % (2 * unit) < s && ((x - q) % (2 * unit) + 2 * unit) % (2 * unit) < s; g.Box(x0 + x, y, knot ? z - s : z, x0 + x + 1, y + 1, z + s, knot ? e : y < low + 4 * s ? e : ((x / s) & 1) == 0 ? c : d); }
                }
                break;
            case "Noren":
                {
                    int n = Max(2, (int)Round(W / (16.0 * size))), low = (int)(H * (0.25 + 0.6 * open)); g.Box(x0 - 2 * s, top - s, -s, x0 + W + 2 * s, top, 0, g.C(0x7a5232)); double cx = W / 2.0, cy = (low + top) / 2.0, r = Min(W, top - low) * 0.32;
                    for (int x = 0; x < W; x++) for (int y = low; y < top - s; y++) { double v = (x + 0.5) / W * n, q = v - Floor(v); if (y < top - (top - low) / 5.0 && (q < 0.5 / (W / (double)n) || q > 1 - 0.5 / (W / (double)n)) && x > 0 && x < W - 1) continue; double d = Sqrt(Sq(x + 0.5 - cx) + Sq(y + 0.5 - cy)); int form = seed % 4; double wx = x - cx, wy = y - cy; bool on = form == 1 ? d < r && !(d > r * 0.72 && d < r * 0.86) : form == 2 ? Abs(wy - r * 0.35 * Sin(wx / r * 3.4)) < r * 0.13 || Abs(wy + r * 0.5 - r * 0.35 * Sin(wx / r * 3.4)) < r * 0.13 || Abs(wy - r * 0.5 - r * 0.35 * Sin(wx / r * 3.4)) < r * 0.13 : form == 3 ? d < r * (0.62 + 0.3 * Abs(Cos(Atan2(wy, wx) * 2.5))) && d > r * 0.2 : d < r && d > r * 0.62 || d < r * 0.2; g.Box(x0 + x, y, -s, x0 + x + 1, y + 1, -s + 1, on ? cloth.Second() : cloth.At(x, y - low, H, 0.55, 0.5)); }
                }
                break;
            case "Shower":
                {
                    int rows = Max(1, 1); double w = W * (1 - 0.7 * open); g.Box(x0 - s, top - s, zc, x0 + W + s, top, zc + s, g.C(0xc3c6ca)); g.Box(x0 - 2 * s, top - 2 * s, zc - s, x0 - s, top + s, zc + 2 * s, goldDark); g.Box(x0 + W + s, top - 2 * s, zc - s, x0 + W + 2 * s, top + s, zc + 2 * s, goldDark); Piece(y => 0, y => w, W * 1.1, 2 * s, top - 3 * s, zc, 0); for (double x = fold; x < w; x += Max(3, w / Max(3, W / 8.0))) { int X = x0 + (int)x; g.Box(X, top - 3 * s, zc, X + s, top - s, zc + s, gold); }
                    // little ducks on it
                    var h = new Hand(g, size); h.Set('1', other); int nx = Max(1, (int)(w / (14 * size))), ny = Max(1, (int)(H / (15 * size))); if (Id(Patterns, a["pattern"]) == "Plain") for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) h.At((x0 + (i + 0.5) * w / nx) / size + (j % 2 == 0 ? -1.5 : 1.5), (5 + j * 14), (zc - 1) / size).Picture(-4, 0, 0, 1, ".11...../1k11..../o1111..1/.1111111/..11111."); rows++;
                }
                break;
            case "Shutters":
                {
                    int w = W / 2, th = 2 * s, bar = 3 * s; double angle = open; int seen = Max(th, (int)Round(w * Cos(open * PI / 2))), out0 = (int)Round(w * Sin(open * PI / 2) * 0.98);
                    foreach (int side in new[] { -1, 1 }) for (int i = 0; i < w; i++) for (int y = 0; y < H; y++) { double t = (i + 0.5) / w; bool edge = i < bar || i >= w - bar || y < bar || y >= H - bar || Abs(y - H * 0.55) < bar * 0.6; int slat = (y / Max(1, s)) % 3; if (!edge && slat == 2) continue; byte c = edge ? cloth.Flat(0) : slat == 0 ? cloth.Flat(1) : cloth.Flat(2); int along = open < 0.5 ? (int)(t * seen) : (int)(t * th * 0) + 0; int X, Z; if (open < 0.02) { X = side < 0 ? x0 + i : x0 + W - 1 - i; Z = -th; } else if (open > 0.98) { X = side < 0 ? x0 - 1 - i : x0 + W + i; Z = -th; } else { double v = open * PI; X = side < 0 ? x0 + (int)Round(i * Cos(v)) : x0 + W - 1 - (int)Round(i * Cos(v)); Z = -th - (int)Round(i * Sin(v)); } int dp = edge ? th : s; g.Box(X, y, Z, X + 1, y + 1, Z + dp, c); }
                    foreach (int side in new[] { -1, 1 }) foreach (double q in new[] { 0.15, 0.85 }) { int X = side < 0 ? x0 - s : x0 + W; g.Box(X, (int)(H * q), -th - s, X + s, (int)(H * q) + 3 * s, 0, gold); }
                }
                break;
        }
        GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
    }
    static string Id(string[] list, int i) => list[i].Substring(0, list[i].IndexOf('|'));

    // the colours of the cloth: shades by the folds, the pattern goes along the flat cloth
    sealed class Cloth
    {
        readonly Pen g; readonly byte[] main, second; readonly string pattern; readonly double k; readonly int seed, W, H, rgb, other; public bool plain;
        public Cloth(Args a, Pen g, int rgb, int other, int seed, int W, int H) { this.g = g; this.rgb = rgb; this.other = other; main = Shades(rgb); second = Shades(other); pattern = Id(Patterns, a["pattern"]); k = a["scale"]; this.seed = seed; this.W = W; this.H = H; }
        byte[] Shades(int c) => new[] { g.C(Tint(c, 0.74)), g.C(Tint(c, 0.88)), g.C(c), g.C(Tint(c, 1.12)) };
        public byte Flat(int i) => pattern == "Stripes" || pattern == "Rows" || pattern == "Checks" ? (i % 4 < 2 ? main : second)[2] : main[1 + (i * 7 + seed) % 3];
        public byte Second() => second[2];
        public byte At(double s, double y, double h, double light, double t)
        {
            var c = main; int shade = light < 0.25 ? 0 : light < 0.5 ? 1 : light < 0.85 ? 2 : 3; if (plain) return main[shade]; double a = s / k - Floor(s / k), b = y / k - Floor(y / k), u = a - 0.5, v = b - 0.5; int row = (int)Floor(y / k), col = (int)Floor(s / k);
            switch (pattern)
            {
                case "Stripes": if (a < 0.4) c = second; break;
                case "Rows": if (b < 0.4) c = second; break;
                case "Checks": { bool p = a < 0.4, q = b < 0.4; if (p && q) return second[shade]; if (p || q) return g.C(Tint(Blend(rgb, other, 0.45), shade == 0 ? 0.8 : shade == 1 ? 0.92 : 1)); } break;
                case "Dots": { double w = (s + (row & 1) * k / 2) / k; w -= Floor(w) + 0.5; if (w * w + v * v < 0.07) c = second; } break;
                case "Flowers": { double w = (s + (row & 1) * k / 2) / k; w -= Floor(w) + 0.5; double d = Sqrt(w * w + v * v), e = Atan2(v, w); if (d < 0.1) return g.C(0xe9c03f); if (d < 0.2 + 0.14 * Cos(e * 5)) c = second; else if (v < -0.2 && Abs(w) < 0.07) return g.C(0x5c9440); } break;
                case "Diamonds": if (Abs(Abs(u) + Abs(v) - 0.42) < 0.09 || Abs(u) + Abs(v) < 0.12) c = second; break;
                case "Ombre": return g.C(Tint(Blend(rgb, other, Floor(Clamp(y / h, 0, 1) * 7) / 7), shade == 0 ? 0.8 : shade == 1 ? 0.92 : shade == 2 ? 1 : 1.06));
                case "Border": { double e = Max(1, k * 0.25); if (y > e * 1.2 && y < e * 2.6 || t > 0.86 && t < 0.95) c = second; } break;
                case "Leaves": { double w = u * ((row & 1) == 0 ? 1 : -1); if (Abs(v * 0.9 - w) < 0.07 || Sq((v + w) / 0.6) + Sq((v - w - 0.24) / 0.22) < 0.35 || Sq((v + w - 0.1) / 0.6) + Sq((v - w + 0.24) / 0.22) < 0.35) c = second; } break;
                case "Stars": { double w = (s + (row & 1) * k / 2) / k; w -= Floor(w) + 0.5; if (Abs(w) + Abs(v) < 0.14 || Abs(w) < 0.06 && Abs(v) < 0.32 || Abs(v) < 0.06 && Abs(w) < 0.32) c = second; } break;
                case "Damask": { double w = (s + (row & 1) * k / 2) / k; w = Abs(w - Floor(w) - 0.5); double m = 0.32 * Sqrt(Max(0, Cos(v * PI))) * (0.6 + 0.4 * Cos(v * 6 * PI)); if (w < m && !(w < 0.07 && Abs(v) < 0.2)) return g.C(Tint(Blend(rgb, other, 0.35), shade == 0 ? 0.8 : shade == 1 ? 0.9 : 1)); } break;
            }
            return c[shade];
        }
    }

    static void BeadPicture(Pen g, int x0, int W, int H, int s, int seed, double open, Cloth cloth, byte gold)
    {
        // strings with beads; together the beads make a picture: a sun over the sea, a palm, hearts or bands
        g.Box(x0 - s, H - 2 * s, -2 * s, x0 + W + s, H, 0, g.C(0x9a6a3f)); byte cord = g.C(0xe6d7b4), sun = g.C(0xe9c03f), sky = g.C(0xdb7a2b), sky2 = g.C(0xe59aa8), sea = g.C(0x2f62a8), sea2 = g.C(0x6fa9c4), black = g.C(0x35602f), red = g.C(0xb5342e); int step = 2 * s, form = seed % 4;
        for (int x = 0; x < W; x += step)
        {
            double t = (x + 0.5) / W, side = Abs(t - 0.5) * 2; int low = (int)(H * open * 0.72 * Sqrt(Max(0, 1 - side * side)));
            for (int y = low; y < H - 2 * s; y++)
            {
                double v = y / (double)H, dx = (t - 0.5) * W, dy = y - H * 0.52, d = Sqrt(dx * dx + dy * dy); int q = (y / s) % 4; byte c;
                if (form == 1) { double px = (t - 0.62) * W, trunk = Abs(px + Sq(v - 0.5) * W * 0.5); double lx = px + Sq(0.72 - 0.5) * W * 0.5, ly = y - H * 0.72; c = trunk < Max(1, W * 0.03) && v < 0.72 ? g.C(0x7a5232) : ly > -H * 0.14 && ly < H * 0.1 && Abs(ly - (0.10 * H - Sq(lx / (W * 0.36)) * H * 0.22) * (Abs(Sin(lx * 0.35)) * 0.5 + 0.5)) < H * 0.035 ? black : v < 0.12 ? g.C(0xe6d7b4) : v < 0.3 ? sea : Sqrt(Sq((t - 0.25) * W) + Sq(y - H * 0.62)) < Min(W, H) * 0.13 ? sun : v < 0.55 ? sky : sky2; }
                else if (form == 2) { double hx = (t * 3 - Floor(t * 3) - 0.5) * 2.4, hy = (v * 3 - Floor(v * 3) - 0.45) * 2.6; double w = hx * hx + hy * hy - 0.55; c = w * w * w - hx * hx * hy * hy * hy < 0 ? red : cloth.Second(); }
                else if (form == 3) c = ((int)(v * 12 + Abs(t - 0.5) * 8) & 1) == 0 ? cloth.Flat(0) : cloth.Second();
                else c = d < Min(W, H) * 0.2 && v > 0.36 ? sun : v < 0.36 ? (((int)(v * 40) + (int)(t * 6)) % 3 == 0 ? sea2 : sea) : v < 0.62 ? sky : sky2;
                g.Box(x0 + x, y, -s - (q == 0 ? 0 : 0), x0 + x + s, y + 1, -s + Max(1, s), q == 3 ? cord : c); if (q == 1 && s > 1) g.Box(x0 + x, y, -s - 1, x0 + x + s, y + 1, -s, c);
            }
            g.Box(x0 + x, low, -s, x0 + x + s, low + s, 0, gold);
        }
    }

    static void Behind(Pen g, string kind, int x0, int W, int H, int s, int seed)
    {
        if (kind == "None") return; int m = Max(2, 2 * s), low = Max(3 * s, H / 5), l = x0 + Max(1, W / 10), r = x0 + W - Max(1, W / 10), top = H - Max(2, 2 * s); if (r - l < 3 * m || top - low < 3 * m) { low = s; l = x0; r = x0 + W; }
        byte frame = g.C(0xf2efe8), shade = g.C(0xd8d4ca), glass = g.C(0xa9d3df), light = g.C(0xd3e8ee); double cx = (l + r) / 2.0, half = (r - l) / 2.0; bool arch = kind == "Arch";
        bool In(double x, double y, double d) => x > l + d && x < r - d && y > low + d && (arch ? (y < top - half * 0.8 || Sq((x - cx) / (half - d)) + Sq((y - top + half * 0.8) / (half * 0.8 - d)) < 1) : y < top - d);
        for (int x = l; x < r; x++) for (int y = low; y < top; y++)
            {
                double X = x + 0.5, Y = y + 0.5; if (!In(X, Y, 0)) continue; bool rim = !In(X, Y, m); int bar = Max(1, s); bool cross = (kind != "Plain") && (Abs(X - cx) < bar * 0.75 + 0.1 || (kind == "Cross" || arch) && Abs(Y - low - (top - low) * 0.58) < bar * 0.75 + 0.1); byte c; double u = (X - l) / (r - l), v = (Y - low) / (top - low);
                if (rim) c = frame; else if (cross) c = shade;
                else if (kind == "Sky") { double hill = 0.22 + 0.1 * Sin(u * 6 + seed), hill2 = 0.34 + 0.09 * Sin(u * 4.1 + 2 + seed); c = v < hill ? g.C(0x5c9440) : v < hill2 ? g.C(0x7fae6a) : Sq((u - 0.72) * (r - l)) + Sq((v - 0.78) * (top - low)) < Sq(Min(r - l, top - low) * 0.09) ? g.C(0xf2d060) : Cloud(u, v, seed) ? frame : v > 0.72 ? g.C(0x8fc4e0) : light; }
                else if (kind == "Night") { int b = (int)(u * 9), hgt = (b * 7 + seed * 3) % 5; double roof = 0.2 + hgt * 0.07; c = v < roof ? (((int)(u * 36) + (int)(v * 24) * 3 + b) % 5 == 0 && (int)(u * 36) % 2 == 0 ? g.C(0xffd76a) : g.C(0x1a2238)) : Sq((u - 0.28) * (r - l)) + Sq((v - 0.78) * (top - low)) < Sq(Min(r - l, top - low) * 0.09) ? g.C(0xf2efe8) : (x * 7 + y * 13 + seed) % 41 == 0 ? g.C(0xffe9a0) : g.C(0x2c3a63); }
                else { double q = X - l + (Y - low); c = ((int)(q / Max(3, W / 9.0)) % 5) == 1 ? light : glass; }
                g.Box(x, y, 0, x + 1, y + 1, rim || cross ? m : 1, c); if (rim || cross) g.Box(x, y, -0, x + 1, y + 1, m, c);
            }
        g.Box(l - s, low - s, -s, r + s, low, m, frame);
    }
    static bool Cloud(double u, double v, int seed) { double a = 0.3 + (seed % 5) * 0.03; return Sq((u - a) / 0.14) + Sq((v - 0.62) / 0.05) < 1 || Sq((u - a - 0.04) / 0.07) + Sq((v - 0.66) / 0.06) < 1; }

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
    // ---- nothing hangs in the air by a hair ----
}
