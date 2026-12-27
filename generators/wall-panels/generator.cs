using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class PanelsGenerator : IShapeGenerator
{
    public string Name => "WallPanels";
    public string DisplayName => Lang.L("Wall panels, mouldings, ceilings", "Стеновые панели, лепнина, потолки");
    public string Description => Lang.L(
        "Finishing for rooms: wainscot, gilded French panelling, beadboard, linenfold and Gothic arcades, wallpaper, painted tiles, slats, honeycomb, tufted leather, faceted stone, a frieze, a niche with a shell, a gilded mirror; for ceilings a rose, coffers, beams and cornices. They are thin and go on a wall or under a ceiling in a row.",
        "Отделка комнат: филёнки, французские панели с позолотой, вагонка, готические складки и аркады, обои, изразцы, рейки, соты, каретная стяжка, гранёный камень, фриз, ниша с раковиной, зеркало в золочёной раме; для потолка розетка, кессоны, балки и карнизы. Тонкие, ставятся на стену или под потолок в ряд.");

    static readonly string[] Kinds = { "Raised|Raised panels|Филёнки", "Boiserie|French, gilded|Французские с позолотой", "Bead|Beadboard|Вагонка", "Batten|Board and batten|Доски с рейками", "Linen|Linenfold, Gothic|Готические складки", "Arcade|Gothic arcade|Готическая аркада", "Paper|Wallpaper|Обои", "Tiles|Painted tiles|Изразцы", "Slats|Slats, modern|Рейки, современные", "Hex|Honeycomb|Объёмные соты", "Tufted|Tufted leather|Каретная стяжка", "Facets|Faceted stone|Гранёный камень", "Frieze|Frieze|Фриз", "Niche|Niche with a shell|Ниша с раковиной", "Mirror|Gilded mirror|Зеркало в золочёной раме", "Cornice|Cornice|Карниз", "Rose|Ceiling rose|Потолочная розетка", "Coffers|Coffered ceiling|Кессонный потолок", "Beams|Beamed ceiling|Балочный потолок" };
    static readonly string[] Colours = { "Auto|Auto|Авто", "White|White|Белый", "Cream|Cream|Кремовый", "Sage|Pale green|Бледно-зелёный", "Sky|Pale blue|Бледно-голубой", "Rose|Dusty rose|Пыльная роза", "Grey|Grey|Серый", "Oak|Oak|Дуб", "Walnut|Walnut|Орех", "Mahogany|Mahogany|Красное дерево", "Green|Dark green|Тёмно-зелёный", "Navy|Navy blue|Тёмно-синий", "Wine|Wine red|Винный", "Black|Black|Чёрный" };
    static readonly int[] ColourRgb = { 0xeeebe2, 0xe6dcc2, 0xb9c7af, 0xb3c6d3, 0xcfa9a2, 0x9a9c9e, 0xa9784a, 0x6f4a30, 0x7a3a28, 0x2f5343, 0x2c3f63, 0x74252f, 0x2e2d33 };
    static readonly int[] Mains = { 7, 1, 3, 1, 8, 7, 10, 1, 7, 6, 12, 2, 1, 2, 1, 1, 1, 8, 8 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Finish", "Отделка", Kinds), Slider("width", "Width, voxels", "Ширина, вокс.", 48, 8, 320), Slider("height", "Height (length), voxels", "Высота (длина), вокс.", 48, 8, 160), Slider("cell", "Pattern size, voxels", "Размер узора, вокс.", 16, 6, 64), Slider("deep", "Relief, %", "Рельеф, %", 100, 50, 300), Slider("rows", "Rows", "Рядов", 2, 1, 4),
        Menu("main", "Main colour", "Главный цвет", Colours), Menu("second", "Second colour", "Второй цвет", Colours), Menu("gilt", "Ornaments", "Орнамент", new[] { "Gold|Gold|Золото", "Same|Like the wall|В цвет стены", "White|White|Белый", "Copper|Copper|Медь", "Silver|Silver|Серебро" }), Menu("motif", "Motif", "Мотив", new[] { "A|First|Первый", "B|Second|Второй", "C|Third|Третий", "D|Fourth|Четвёртый" }), Check("foot", "Skirting", "Плинтус", true), Check("cap", "Rail on top", "Карниз сверху", true), Check("lamps", "Wall lights", "Бра", false), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Finish(new Args(p, Parameters)).Build();

    sealed class Finish
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, W, H, seed, motif; readonly double k, rl, f, hb, hc; readonly bool flat; readonly byte m0, m1, m2, m3, s0, s1, s2, o0, o1, o2, wh, ink, lamp, blu, blu1, yel, grn, red, pink, gls, gls1; double e; byte c;
        public Finish(Args a)
        {
            this.a = a; kind = a["kind"]; W = a["width"]; H = a["height"]; seed = a["seed"]; motif = a["motif"]; f = a["cell"]; rl = a["deep"] / 100.0; flat = kind >= 16; k = kind == 15 || kind == 12 ? H / 24.0 : Clamp(H / 48.0, 0.5, 2.5); hb = a.On("foot") && kind < 12 ? Max(3, 5 * k) : 0; hc = a.On("cap") && kind < 12 ? Max(3, 5 * k) : 0; int v = ColourRgb[(a["main"] == 0 ? Mains[kind] : a["main"]) - 1]; m0 = g.C(v); m1 = g.C(Tint(v, 1.10)); m2 = g.C(Tint(v, 0.80)); m3 = g.C(Tint(v, 0.62)); v = a["second"] == 0 ? kind == 6 ? 0x7d9a86 : kind == 17 ? 0x2c4a78 : kind == 5 ? 0x5d3b26 : kind == 9 ? 0xa9784a : kind == 18 ? 0xc79a62 : kind == 8 ? 0x2e2d33 : kind == 13 ? 0xb8a88a : 0xd9cfb8 : ColourRgb[a["second"] - 1]; s0 = g.C(v); s1 = g.C(Tint(v, 1.12)); s2 = g.C(Tint(v, 0.80)); v = new[] { 0xd6a63f, ColourRgb[(a["main"] == 0 ? Mains[kind] : a["main"]) - 1], 0xf3efe6, 0xb87346, 0xb9bfc4 }[a["gilt"]]; o0 = g.C(a["gilt"] == 1 ? Tint(v, 0.92) : v); o1 = g.C(Tint(v, 1.14)); o2 = g.C(Tint(v, 0.76)); wh = g.C(0xf2eee4); ink = g.C(0x35343a); lamp = g.C(0xffd873); blu = g.C(0x2f5a9c); blu1 = g.C(0x6f95c8); yel = g.C(0xe2b245); grn = g.C(0x4d8a5a); red = g.C(0xb0453a); pink = g.C(0xd98a7c); gls = g.C(0xbcd0d8); gls1 = g.C(0xdbe7ea);
        }
        static double Frac(double v) => v - Floor(v);
        static int I(double v) => (int)Round(v);
        double Px => 1.0;
        /// <summary>A place counted from the middle of its cell; n gives the cell.</summary>
        static double Mid(double v, double step, out int n) { double q = v / step; n = (int)Floor(q); return (q - n - 0.5) * step; }
        static int Cells(double len, double step) => Max(1, (int)Round(len / step));

        // the face at a place: how far it stands out and its colour
        void Face(double u, double v)
        {
            e = 1; c = m0; if (v < hb) { double t = v / hb; e = t > 0.8 ? 2 : 3; c = t > 0.8 ? m1 : t < 0.2 ? m2 : m0; return; } if (v > H - hc) { double t = (v - H + hc) / hc; e = t < 0.25 ? 2 : t < 0.6 ? 3 : 4; c = t < 0.25 ? kind == 1 ? o0 : m2 : t > 0.6 ? m1 : m0; return; } double y = v - hb, h = H - hc - hb; switch (kind)
            {
                case 0: { int n = Cells(W, Max(8, f * 1.25)), nr = Min(a["rows"], Max(1, (int)(h / 10))); double pw = W / (double)n, px = Mid(u, pw, out _), st = Max(1.5, 2.2 * k), y0 = 0, y1 = h; double[] cut = nr == 1 ? new[] { 0, 1.0 } : nr == 2 ? new[] { 0, 0.38, 1 } : nr == 3 ? new[] { 0, 0.30, 0.82, 1 } : new[] { 0, 0.25, 0.5, 0.75, 1 }; for (int i = 0; i < nr; i++) if (y >= cut[i] * h && y < cut[i + 1] * h) { y0 = cut[i] * h; y1 = cut[i + 1] * h; } double d = Min(pw / 2 - Abs(px) - st, Min(y - y0 - st, y1 - st - y)); e = 2; if (d > 0) { if (d < 1) { e = 1; c = m3; } else if (d < 1 + Max(1, 1.8 * k)) { e = 2; c = m2; } else { e = 3; c = d < 2.2 + Max(1, 1.8 * k) ? m1 : m0; } } break; }
                case 1: Gilded(u, y, h); break;
                case 2: { double bw = Max(3, f / 4); double q = Frac(u / bw) * bw; if (q < 1) { e = 1; c = m2; } else { e = 2; c = m0; } if (Abs(y - h * 0.5) < 1 && motif == 1) { e = 3; c = m1; } break; }
                case 3: { double bw = Max(6, f), q = Abs(Mid(u, W / (double)Cells(W, bw), out _)), half = W / (double)Cells(W, bw) / 2; bool bat = half - q < Max(1, 1.2 * k); if (motif == 1 && Abs(y - h * 0.66) < Max(1, 1.2 * k) || motif == 2 && (Abs(y - h * 0.33) < Max(1, 1.2 * k) || Abs(y - h * 0.66) < Max(1, 1.2 * k))) bat = true; if (motif == 3) { double z = Mid(u, W / (double)Cells(W, bw), out int nx); double r = (y / h - 0.5) * 2 * half * (nx % 2 == 0 ? 1 : -1); if (Abs(z - r) < 1.4 * k + 0.4) bat = true; } e = bat ? 2 : 1; c = bat ? m1 : m0; break; }
                case 4: { double pw = W / (double)Cells(W, Max(10, f)), px = Mid(u, pw, out _), st = Max(1.5, 1.6 * k), nr = Max(1, Min(a["rows"], (int)(h / 16))), rh = h / nr, ry = Mid(y, rh, out _), d = Min(pw / 2 - Abs(px) - st, rh / 2 - Abs(ry) - st); e = 3; c = m0; if (d < 0) break; if (d < 1) { e = 2; c = m2; break; } double fw = (pw - 2 * st - 2) / 3, q = Abs(Frac((px + pw / 2 - st - 1) / fw) - 0.5) * 2, lim = rh / 2 - st - 1.6 - fw * 0.5 * (1 - q); if (Abs(ry) > lim) { e = 1; c = m3; break; } e = q < 0.34 ? 3 : q < 0.8 ? 2 : 1; c = q < 0.34 ? m1 : q < 0.8 ? m0 : m2; if (lim - Abs(ry) < 1.1) { c = m1; e = Max(2, e); } break; }
                case 5: { double bw = W / (double)Cells(W, Max(10, f)), px = Mid(u, bw, out int nb), ax = Abs(px), hw = bw / 2, col = Max(1.2, 1.3 * k), band = Max(8, bw * 0.62), top = h - band, spr = top - hw * 1.05; if (top < h * 0.4) { band = 0; top = h; spr = h - hw * 1.1; } e = 2; c = m0; if (y > top) { double qy = y - top - band / 2, rr = Min(band, bw) / 2 - 1, q = Sqrt(px * px + qy * qy), t = Atan2(qy, px), qf = rr * 0.80 * (0.76 + 0.24 * Cos(t * 4)); if (y - top < 1.2) { e = 3; c = m1; } else if (Abs(q - rr) < 0.8) { e = 3; c = m1; } else if (q < qf) { e = 1; c = s0; } break; } if (hw - ax < col) { e = 4; c = m1; if (Abs(y - spr) < Max(1, 1.3 * k) || y < 2 * k) { e = 4.6; c = m0; } if (y > spr + 1.3 * k) { e = 3; } break; } if (hw - ax < col * 2 && (Abs(y - spr) < Max(1, 1.3 * k) || y < 2 * k)) { e = 4; c = m0; break; } double R = hw * 1.5, o = R - hw + col, arc = y < spr ? hw - col - ax : R - col - Sqrt(Sq(ax + o - col) + Sq(y - spr)); if (arc < 0) { e = 2; c = m0; break; } if (arc < Max(1, 1.1 * k)) { e = 3; c = m1; break; } double cy = spr + hw * 0.18, q1 = Sqrt(px * px + Sq(y - cy)), t1 = Atan2(y - cy, px); bool tre = q1 < hw * 0.62 * (0.80 + 0.20 * Cos(3 * (t1 - PI / 2))) || ax < hw * 0.44 && y < cy; e = tre ? 1 : 2; c = tre ? s0 : m2; if (motif == 1 && tre && y < spr && ax < 0.7) { e = 2; c = m1; } break; }
                case 6: { double dado = motif == 3 ? 0 : h * 0.34; if (y < dado) { double pw = W / (double)Cells(W, Max(8, f)), px = Mid(u, pw, out _), d = Min(pw / 2 - Abs(px) - 1.6 * k, Min(y - 1, dado - 3 * k - y)); e = y > dado - 2.2 * k ? 3 : 2; c = y > dado - 2.2 * k ? wh : d > 0 && d < 1 ? g.C(0xcfc8b6) : wh; if (d > 0) e = d < 1 ? 1 : 2; break; } double fx = Max(8, f), fy = fx * 1.4, cx = Mid(u, fx, out _), cy = Mid(y - dado, fy, out _), q = Sqrt(cx * cx + cy * cy), t = Atan2(cy, cx); if (motif == 0 || motif == 3) { char d = Flower(cx, cy, fx / 16, Damask); double og = Abs(Abs(cx) - fx * (0.5 - 0.46 * Sq(Cos(cy / fy * PI)))); c = d == 'o' ? o0 : d == '#' ? s1 : d == '+' ? s2 : s0; if (d == '.' && Abs(Abs(cx) - fx / 2) + Abs(Abs(cy) - fy / 2) < fx * 0.14) c = o0; } else if (motif == 1) { double sx = Frac(u / fx); c = sx < 0.5 ? s0 : s1; if (Abs(sx - 0.5) * fx < 0.6 || sx * fx < 0.6) c = o0; } else { double x1 = cx, y1 = Mid(y - dado, fx, out int row); x1 = Mid(u + (row & 1) * fx / 2, fx, out _); char d = Flower(x1, y1, fx / 16, Spray); c = d == 'o' ? yel : d == '#' ? red : d == '+' ? pink : d == 'v' ? grn : s1; } break; }
                case 7: Tile(u, y, h); break;
                case 8: { double sw = Max(2, f / 7), gap = Max(1, f / 12), st = sw + gap; int i = (int)Floor(u / st); double q = Frac(u / st) * st; double lim = motif == 0 ? 2 : motif == 1 ? 0.62 + 0.26 * Sin(i * 0.36 + seed) : motif == 2 ? 0.40 + 0.5 * Abs(Frac(i / 17.0 + seed * 0.13) - 0.5) * 2 : 0.35 + 0.6 * Hash(i, 3, seed); e = 1; c = s0; if (q < sw && y < lim * h) { e = 3; c = Hash(i, 7, seed) > 0.62 ? m1 : Hash(i, 7, seed) < 0.24 ? m2 : m0; } else if (motif > 0 && q < sw && y < lim * h + Max(1, 1.2 * k)) { e = 2; c = lamp; } break; }
                case 9: { double R = Max(4, f / 2), hx = R * Sqrt(3), best = 1e9, bx = 0, by = 0; int id = 0; int r0 = (int)Floor(y / (R * 1.5)); for (int r = r0 - 1; r <= r0 + 1; r++) for (int i = -1; i <= 1; i++) { double o = (r & 1) == 0 ? 0 : 0.5; double cx = (Floor(u / hx) + i + o) * hx + hx / 2, cy = r * R * 1.5 + R * 0.75, d = Sq(u - cx) + Sq(y - cy); if (d < best) { best = d; bx = u - cx; by = y - cy; id = (int)Round(cx / hx * 2) * 131 + r * 17; } } double h1 = Max(Abs(bx), Max(Abs(bx * 0.5 + by * 0.866), Abs(bx * 0.5 - by * 0.866))), ed = hx / 2 - h1, n = Hash(id, 5, seed); int lv = motif == 1 ? 1 + (int)(4 * (0.5 + 0.5 * Sin((u - bx) * 0.09 + (y - by) * 0.06))) : 1 + (int)(n * 4); e = lv + 1; c = Hash(id, 9, seed) > 0.86 ? s0 : Hash(id, 9, seed) > 0.78 && motif != 2 ? o0 : lv < 2 ? m2 : lv > 3 ? m1 : m0; if (ed < 0.7) { e = Max(1, lv); c = m3; } else if (motif == 2 && ed > R * 0.34) { e = 1; c = m2; } break; }
                case 10: { double q1 = u / f, q2 = y / (f * 1.35), p = Frac(q1 + q2 + 100), q = Frac(q1 - q2 + 100), dp = 0.5 - Abs(p - 0.5), dq = 0.5 - Abs(q - 0.5), m = Min(dp, dq) * f * 0.8; e = 1 + 3 * Sin(Min(1, m / (f * 0.26)) * PI / 2); c = m < 0.62 ? m3 : m < f * 0.10 ? m2 : m > f * 0.26 ? m1 : m0; if (Max(dp, dq) * f < Max(1.3, f * 0.085)) { e = 2; c = o0; } break; }
                case 11: { double fx = motif == 1 ? f * 2 : f, fy = motif == 2 ? f * 0.6 : f, cy = Mid(y, fy, out int row), cx = Mid(u + (motif == 1 || motif == 3 ? (row & 1) * fx / 2 : 0), fx, out int col), dx = fx / 2 - Abs(cx), dy = fy / 2 - Abs(cy), d = Min(dx, dy); if (d < 0.6) { e = 1; c = m3; break; } double lim = Min(fx, fy) / 2 * (motif == 3 ? 0.4 : 1); e = 1 + Min(d, lim) * 0.55; c = d >= lim - 0.1 ? m1 : dx < dy ? cx > 0 ? m2 : m0 : cy > 0 ? m1 : m3; break; }
                case 12: Band(u, v); break; case 15: Moulding(u, v); break; case 16: Rose(u - W / 2.0, v - H / 2.0); break;
                case 17: { double nx = Cells(W, Max(10, f)), ny = Cells(H, Max(10, f)), px = Mid(u, W / nx, out int ix), py = Mid(v, H / ny, out int iy), d = Min(W / nx / 2 - Abs(px), H / ny / 2 - Abs(py)), b = Max(1.4, f * 0.10), s = Max(1, f * 0.075); if (d < b) { e = 6; c = d < 0.6 && false ? m2 : m0; if (W / nx / 2 - Abs(px) < b && H / ny / 2 - Abs(py) < b) { e = 7; c = o0; } } else if (d < b + s) { e = 5; c = m1; } else if (d < b + 2 * s) { e = 4; c = o0; } else if (d < b + 3 * s) { e = 3; c = m0; } else { e = 1; c = s0; double q = Sqrt(px * px + py * py), t = Atan2(py, px), R = Min(W / nx, H / ny) / 2 - b - 3 * s; if (motif == 0) { if (q < R * 0.80 * (0.72 + 0.28 * Cos(t * 8))) { e = q < R * 0.28 ? 4 : 2.6; c = q < R * 0.28 ? o1 : Cos(t * 8) > 0.2 ? o0 : o2; } } else if (motif == 1) { if (Abs(px) + Abs(py) < R * 0.3 || (Abs(px) < 0.8 || Abs(py) < 0.8) && q < R * 0.6) c = o1; } else if (motif == 2) { if (Abs(q - R * 0.66) < 0.8 || q < R * 0.3) { e = 2; c = o0; } } } break; }
                default: { double bw = Max(3, f * 0.28), step = Max(bw + 4, f), px = Mid(v, H / (double)Cells(H, step), out _), pl = Max(3, f / 4); if (Abs(px) < bw / 2) { bool ch = bw / 2 - Abs(px) < 1; e = ch ? 5 : 6; c = ch ? m2 : Frac(u / 21 + 0.3 * Sin(v)) < 0.06 ? m2 : m0; double orn = Mid(u, f, out _); if (motif == 1 && !ch && Abs(orn) + Abs(px) * 1.4 < bw * 0.45) c = o0; if (motif == 2) { double nb = Mid(u, Max(24, f * 2.4), out _); if (Abs(nb) < bw * 0.6) { e = 8; c = Abs(nb) > bw * 0.6 - 1 ? m2 : m1; } } } else { e = 1; double q = Frac(u / pl) * pl; c = q < 1 ? s2 : (int)Floor(u / pl) % 3 == 0 ? s1 : s0; if (Abs(px) < bw / 2 + 1) { e = 3; c = m2; } } break; }
            }
        }
        void Gilded(double u, double y, double h)
        {
            int n = Cells(W, Max(20, f * 2)); double un = W / (double)n, q = Frac(u / un) * un, wide = un * 0.68; bool nar = q >= wide; double pw = nar ? un - wide : wide, px = nar ? q - wide - pw / 2 : q - pw / 2, st = Max(1.4, 1.5 * k); e = 2; c = m0; int nr = Min(a["rows"], h > 34 ? 2 : 1); double cut = nr == 2 ? h * 0.30 : 0, y0 = y < cut ? 0 : cut, y1 = y < cut ? cut : h; double ax = Abs(px), dx = pw / 2 - ax - st, dy = Min(y - y0, y1 - y) - st, r = Min(Max(2.4, 3.4 * k), Min(pw, y1 - y0) * 0.24), d = Min(dx, dy); if (dx < r && dy < r) d = Min(d, Sqrt(Sq(Max(0, dx)) + Sq(Max(0, dy))) - r); if (d < 0) return; if (d < Max(1, 0.9 * k)) { e = 3; c = o0; return; } if (d < Max(2, 1.9 * k)) { e = 1; c = m2; return; } e = 1; c = m1; double my = (y0 + y1) / 2, vy = y - my, ph = (y1 - y0) / 2 - st, w2 = pw / 2 - st; if (y < cut) { double q1 = Sqrt(px * px + vy * vy), t1 = Atan2(vy, px), R1 = Min(w2, ph) * 0.62; if (q1 < R1 * (0.7 + 0.3 * Cos(t1 * 6))) { e = 2; c = q1 < R1 * 0.3 ? o1 : o0; } else if (Abs(vy) < 0.6 && ax < w2 * 0.7) { e = 2; c = o0; } return; }
            double ay = ph - Abs(vy); if (nar) { double s = ph - 3.4 * k, un2 = Max(7, 8 * k); if (Abs(vy) < s) { double t = Frac(vy / un2) * un2; int lf = (int)Floor(vy / un2); if (ax < 0.7) { c = o0; e = 2; } else if (w2 > 4 && ax < w2 - 1.2 && Abs(t - ax * 0.9 - 0.8) < 1.0) { c = (lf & 1) == 0 ? o0 : o1; e = 2; } if (Abs(vy) < 2.2 * k && ax + Abs(vy) < 2.4 * k) { c = o1; e = 2; } } return; }
            double sy = ay - 2.4 * k, R = Min(w2 * 0.42, 6.4 * k), q2 = Sqrt(px * px + sy * sy), t2 = Atan2(sy, px); if (sy > -0.6 && q2 < R * (0.9 + 0.1 * Cos(t2 * 14))) { c = q2 < R * 0.28 ? o1 : Frac(t2 / PI * 7) < 0.3 ? o2 : o0; e = q2 < R * 0.28 ? 3 : 2; return; } foreach (double m in new[] { 1.5, 2.3 }) { double cx = ax - R * m, cy = sy - R * (m == 1.5 ? 0.42 : 0.24), rr = R * (m == 1.5 ? 0.40 : 0.26), q3 = Sqrt(cx * cx + cy * cy); if (R * (m + 0.4) < w2 && (Abs(q3 - rr) < 0.75 && !(cx < 0 && cy < -rr * 0.3) || q3 < rr * 0.36)) { c = o0; e = 2; return; } } if (motif > 0) { double q4 = Sqrt(px * px + vy * vy), R4 = Min(w2, ph) * 0.46, t4 = Atan2(vy, px); if (motif == 1) { if (Abs(q4 - R4) < 0.9) { c = o0; e = 3; } else if (q4 < R4) { c = s0; if (q4 < R4 * 0.6 * (0.7 + 0.3 * Cos(t4 * 5))) c = q4 < R4 * 0.18 ? yel : wh; } } else if (motif == 2 && Abs(px) < w2 - 3 * k && ay > R + 5 * k) { double fx = Max(6, f * 0.6), a1 = Mid(px + 100 * fx, fx, out int ii), b1 = Mid(vy + 100 * fx, fx, out int jj); if (Abs(a1) + Abs(b1) < 1.4) c = o0; } else if (motif == 3) { double g1 = Abs(vy + ph * 0.1 - 0.035 / k * px * px * 1.0 + 2 * k); if (g1 < 1.4 * k && ax < w2 * 0.72) { c = (I(px / 1.6) + I(vy / 1.6) & 1) == 0 ? grn : I(px / 2) % 3 == 0 ? red : grn; e = 2; } } }
        }
        void Tile(double u, double y, double h)
        {
            double t = Max(8, f), px = Mid(u, W / (double)Cells(W, t), out _), py = Mid(y, h / Cells(h, t), out int row), hx = W / (double)Cells(W, t) / 2, hy = h / Cells(h, t) / 2, ax = Abs(px), ay = Abs(py), d = Min(hx - ax, hy - ay); e = 2; int nr = Cells(h, t); bool border = nr > 2 && (row == 0 || row == nr - 1); if (d < 0.5) { e = 1; c = g.C(0xcfcac0); return; } double q = Sqrt(px * px + py * py), an = Atan2(py, px), cn = Sqrt(Sq(hx - ax) + Sq(hy - ay)); c = wh; if (border) { double w = py - hy * 0.40 * Sin(px / hx * PI); c = Abs(w) < hy * 0.22 ? blu : Abs(w) < hy * 0.42 ? blu1 : hy - ay < Max(1.6, hy * 0.22) ? yel : wh; return; }
            if (motif == 0) { double p = hx * 0.62 * (0.62 + 0.38 * Cos(an * 4)); c = q < hx * 0.16 ? yel : q < p ? blu : Abs(q - hx * 0.74) < Max(0.6, hx * 0.07) ? blu1 : cn < hx * 0.34 ? cn < hx * 0.16 ? yel : blu : wh; } else if (motif == 1) { double s8 = Min(Max(ax, ay), (ax + ay) / 1.4142); c = s8 < hx * 0.18 ? yel : s8 < hx * 0.40 ? blu : s8 < hx * 0.52 ? wh : s8 < hx * 0.66 ? grn : ax + ay > hx * 1.5 ? red : wh; } else if (motif == 2) { double r = Abs(cn - hx); c = r < hx * 0.14 ? blu : r < hx * 0.26 ? blu1 : q < hx * 0.22 ? red : q < hx * 0.32 ? yel : wh; } else { bool b = Abs(px + py) < hx * 0.22 || Abs(px - py) < hx * 0.22; c = b ? blu : q < hx * 0.3 ? yel : ax > ay ? blu1 : wh; if (q < hx * 0.2) c = red; }
        }
        static readonly string[] Damask = { ".....#.....", "....###....", "..#.#o#.#..", ".##.#o#.##.", ".###.#.###.", "..###.###..", "#..##.##..#", "##..#o#..##", ".####o####.", "..##.o.##..", "...#.o.#...", "..##.o.##..", ".##..#..##.", "..#.###.#..", ".....#....." };
        static readonly string[] Spray = { "...+#+...", "..+###+..", "..##o##..", "..+###+..", "v..+#+..v", "vv..v..vv", ".vv.v.vv.", "...vvv...", "....v...." };
        static char Flower(double x, double y, double u, string[] p) { int i = (int)Floor(x / u + p[0].Length / 2.0), j = (int)Floor(p.Length / 2.0 - y / u); return j < 0 || j >= p.Length || i < 0 || i >= p[0].Length ? '.' : p[j][i]; }
        static readonly string[] Key = { "#######.", "#.....#.", "#.###.#.", "#.#...#.", "#.#####.", "#.......", "########" };
        void Band(double u, double v)
        {
            double t = v / H; e = 2; c = m0; if (t < 0.06 || t > 0.94) { e = 4; c = m1; return; } if (t < 0.12) { e = 3; c = m2; return; } if (t < 0.20) { double st = Max(4, H * 0.12), q = Frac(u / st); e = q < 0.6 ? 4 : 3; c = q < 0.6 ? m1 : q > 0.72 && q < 0.88 ? o0 : m2; return; } if (t > 0.82) { double st = Max(4, H * 0.14), q = Abs(Frac(u / st) - 0.5) * 2, z = (t - 0.82) / 0.12; e = q < 0.62 ? 4 : 2; c = q < 0.62 ? m1 : q > 0.9 && z < 0.7 ? o0 : m2; return; } if (t < 0.24 || t > 0.78) { e = 3; c = m0; return; }
            double y0 = H * 0.24, bh = H * 0.54, y = v - y0; c = s0; e = 1; if (motif == 0) { double un = bh / 7; double w = 8 * un; int n = Cells(W, w); w = W / (double)n; int col = Clamp((int)(Frac(u / w) * 8), 0, 7), row = Clamp((int)((1 - y / bh) * 7), 0, 6); if (Key[row][col] == '#') { c = o0; e = 3; } }
            else if (motif == 1) { double w = W / (double)Cells(W, bh * 1.3), px = Mid(u, w, out _), A = bh * 0.27, s = A * Cos(u / w * 2 * PI), yy = y - bh / 2, w1 = bh * 0.13; bool over = Sin(u / w * 2 * PI) > 0; double d1 = Abs(yy - s), d2 = Abs(yy + s); if ((over ? d1 : d2) < w1 || (over ? d2 : d1) < w1) { double d = (over ? d1 : d2) < w1 ? (over ? d1 : d2) : (over ? d2 : d1); e = 3; c = d > w1 - 1 ? o2 : o0; } else { double p2 = Mid(u, w / 2, out _), q = Sqrt(p2 * p2 + yy * yy); if (q < bh * 0.10) { e = 3; c = o1; } } }
            else if (motif == 2) { double w = W / (double)Cells(W, bh * 1.15), px = Mid(u, w, out int id), q = Sqrt(px * px + Sq(y - bh * 0.12)), an = Atan2(y - bh * 0.12, px); if (id % 2 == 0) { double R = bh * 0.80 * (0.78 + 0.22 * Abs(Sin(an * 4.5))) * (0.72 + 0.28 * Sin(an)); if (an > 0 && q < R) { c = Abs(Sin(an * 4.5)) < 0.25 ? s0 : q < bh * 0.16 ? o1 : o0; e = c == s0 ? 1 : 3; } } else { double ax = Abs(px), b = Abs(ax - (w * 0.10 + w * 0.30 * Pow(Max(0, y / bh), 1.6))); if (y < bh * 0.86 && b < Max(0.9, bh * 0.07)) { c = o0; e = 3; } else if (ax < w * 0.10 * Sin(Clamp(y / (bh * 0.9), 0, 1) * PI) + 0.4 && y < bh * 0.9) { c = o1; e = 3; } } if (y < bh * 0.10) { c = o0; e = 2; } }
            else { double w = W / (double)Cells(W, bh * 1.8), px = Mid(u, w, out _), ax = Abs(px), sag = bh * (0.26 + 0.50 * Sq(ax / (w / 2))), th = bh * (0.17 - 0.09 * ax / (w / 2)); double d = Abs(y - sag); if (d < th) { int i = I(u / Max(1.6, H * 0.05)), j = I(y / Max(1.6, H * 0.05)); double r = Hash(i, j, seed); c = r > 0.86 ? red : r > 0.74 ? yel : r > 0.36 ? grn : g.C(0x3a6e48); e = d < th * 0.6 ? 4 : 3; } else if (w / 2 - ax < bh * 0.17 && y > bh * 0.62) { c = o0; e = 4; } else if (Abs(w / 2 - ax - bh * 0.05 * Sin(y * 0.8)) < Max(0.8, bh * 0.05) && y > bh * 0.16) { c = o0; e = 2; } }
        }
        void Moulding(double u, double v)
        {
            double t = v / H, D = H * 0.85; double st = Max(3, H * 0.13); e = 1; c = m0; if (t < 0.05) { e = 2; c = m1; } else if (t < 0.20) { double q = Frac(u / (st * 1.6)); e = D * (0.12 + 0.10 * (t - 0.05) / 0.15); c = motif == 1 && q < 0.5 ? o0 : m0; } else if (t < 0.25) { e = D * 0.26; c = o0; } else if (t < 0.38) { double q = Frac(u / st); bool den = q < 0.55; e = den ? D * 0.42 : D * 0.26; c = den ? m1 : m2; } else if (t < 0.43) { e = D * 0.46; c = m0; } else if (t < 0.62) { double z = (t - 0.43) / 0.19, w = st * 1.7, q = Abs(Mid(u, w, out _)) / w * 2; bool egg = Sq(q / 0.66) + Sq(z - 0.9) < 1; e = D * (0.46 + 0.14 * z) + (egg ? 1 : 0); c = egg ? m1 : q > 0.88 ? o0 : m2; } else if (t < 0.67) { e = D * 0.72; c = o0; } else if (t < 0.84) { e = D * 0.86; c = t < 0.70 ? m2 : m0; double q = Mid(u, st * 3.2, out _); if (motif >= 2 && Abs(q) + Abs(t - 0.76) * H < st * 0.5) c = o0; } else if (t < 0.92) { e = D * 0.94; c = m1; } else { e = D; c = m0; }
        }
        void Rose(double x, double y)
        {
            double R = Min(W, H) / 2.0, q = Sqrt(x * x + y * y), z = q / R, t = Atan2(y, x) / (2 * PI); if (motif == 1 && z < 1.0) { double lob = 0.92 + 0.08 * Abs(Cos(t * PI * 12)); z = z / lob; } if (z >= 1) { e = 0; return; } int n = R > 28 ? 16 : 12; double p1 = Abs(Frac(t * n) - 0.5) * 2, p2 = Abs(Frac(t * n + 0.5) - 0.5) * 2; e = 1; c = m0; if (z > 0.93) { e = 3; c = m1; } else if (z > 0.88) { e = 2; c = m2; } else if (z > 0.80) { double b = Frac(t * n * 3); e = b < 0.6 ? 3 : 2; c = b < 0.6 ? o0 : m2; } else if (z > 0.76) { e = 3; c = m1; } else if (z > 0.44) { double w = (z - 0.44) / 0.32; bool lf = p1 < 1 - Pow(w, 2.2) * 0.98; bool vein = p1 < 0.16; e = lf ? 3 + (w > 0.55 ? 1 : 0) : 1; c = lf ? vein ? o0 : p1 > 0.7 ? m2 : m1 : s0; } else if (z > 0.38) { e = 4; c = o0; } else if (z > 0.17) { double w = (z - 0.17) / 0.21; bool lf = p2 < 1 - Pow(w, 3) * 0.8 || w < 0.2; e = lf ? 5 : 3; c = lf ? p2 < 0.2 ? o0 : m1 : m2; } else if (z > 0.11) { e = 6; c = o0; } else { e = 7; c = o1; }
        }

        void Put(int u, int v, int z0, int z1, byte col) { if (z1 <= z0) return; if (flat) g.Box(W / 2 - 1 - u, -z1, v - H / 2, W / 2 - u, -z0, v - H / 2 + 1, col); else g.Box(W / 2 - 1 - u, v, -z1, W / 2 - u, v + 1, -z0, col); }
        public GeneratedShape Build()
        {
            if (kind == 13) Niche(); else if (kind == 14) Mirror(); else for (int u = 0; u < W; u++) for (int v = 0; v < H; v++) { Face(u + 0.5, v + 0.5); if (e <= 0) continue; int z = Max(1, I(1 + (e - 1) * rl * (kind == 15 ? 1 : flat ? 1 : 1))); Put(u, v, 0, z, c); } if (kind == 16) { Put(W / 2 - 1, H / 2 - 1, 0, 0, o1); int d = Max(1, I(Min(W, H) / 40.0)); g.Box(-d, -I(1 + 6 * rl) - 2 * d, -d, d, -1, d, o1); }
            if (a.On("lamps") && !flat && kind != 13 && kind != 12 && kind != 15) { int n = Max(1, I(W / Max(24.0, 40 * k))); for (int i = 0; i < n; i++) Light(I((i + 0.5) * W / n) - W / 2, I(H * 0.64)); }
            GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        void Light(int x, int y)
        {
            double s = Max(0.8, k); int z = 0; while (z < 40 && g.Get(x, y, -z - 1) != 0) z++; double z0 = -z; void B(double x0, double y0, double d0, double x1, double y1, double d1, byte col) => g.Box(x + I(x0 * s), y + I(y0 * s), I(z0 - d1 * s), Max(x + I(x0 * s) + 1, x + I(x1 * s)), Max(y + I(y0 * s) + 1, y + I(y1 * s)), Max(I(z0 - d1 * s) + 1, I(z0 - d0 * s)), col); B(-1.5, -5, 0, 1.5, 3, 1, o0); foreach (int q in new[] { -1, 1 }) { double cx = q * 4.4; B(Min(0, cx), -3, 1, Max(1, cx + 0.6), -2, 2.4, o0); B(cx - 0.6, -3, 1, cx + 0.6, 0, 2.4, o0); B(cx - 1.6, 0, 0.4, cx + 1.6, 1, 3.2, o1); B(cx - 0.8, 1, 1, cx + 0.8, 5.4, 2.6, wh); B(cx - 0.6, 5.4, 1.2, cx + 0.6, 7.6, 2.4, lamp); } B(-1, -6, 0.6, 1, -4, 1.8, o1);
        }
        void Niche()
        {
            int D = Max(6, I(Min(W * 0.26, H * 0.24) * Min(1.6, rl))), hw = Max(4, I(W * 0.27)); double sp = H * 0.62 - 1, y0 = Round(H * 0.17), R = hw; if (sp + R > H * 0.93) { sp = H * 0.93 - R; } g.Box(-W / 2, 0, 0, W / 2, H, D + 1, m0); g.Fill(-R, y0, 0, R, sp + R, D, (x, y, z) => { double q = y < sp ? Abs(x) : Sqrt(x * x + Sq(y - sp)), rz = z / D, r = Sqrt(Sq(q / R) + rz * rz); if (r < 1) return -1; return 0; }); g.Fill(-R - 1, y0, 0, R + 1, sp + R + 1, D + 1, (x, y, z) => { double q = y < sp ? Abs(x) : Sqrt(x * x + Sq(y - sp)), r = Sqrt(Sq(q / R) + Sq(z / D)); if (r < 1 || r > 1 + 2.4 / R) return 0; if (y < sp) return s0; if (y < sp + 1.4) return o0; double t = Atan2(y - sp, x) / PI * 7; return Frac(t) < 0.26 ? s2 : s1; });
            double a1 = Max(1.2, 1.6 * k); g.Fill(-R - a1 * 2.2, y0, -a1 * 1.2, R + a1 * 2.2, sp + R + a1 * 2.2, 0, (x, y, z) => { double q = y < sp ? Abs(x) - R : Sqrt(x * x + Sq(y - sp)) - R; if (q < 0 || q > a1 * 2) return 0; return q < a1 * 0.7 ? o0 : z < -a1 * 0.8 && q > a1 * 1.4 ? 0 : m1; }); int b = Max(2, I(3 * k)); g.Box(-hw - b * 2, I(y0) - b, -b, hw + b * 2, I(y0), 0, m1); g.Box(-hw - b, I(y0) - 2 * b, -b / 2 - 1, hw + b, I(y0) - b, 0, m2); foreach (int s in new[] { -1, 1 }) { int px = s * (hw + b * 3); int pw = Max(1, I(2 * k)); if (Abs(px) + pw > W / 2) continue; g.Box(px - pw, b * 2, -Max(1, b / 2), px + pw, H - b * 2, 0, m1); g.Box(px, b * 3, -Max(1, b / 2), px + 1, H - b * 3, -Max(1, b / 2) + 1, m2); g.Box(px - pw - 1, b, -b, px + pw + 1, b * 2, 0, m1); g.Box(px - pw - 1, H - b * 2 - 1, -b, px + pw + 1, H - b * 2 + 1, 0, o0); } g.Box(-W / 2, H - b * 2 + 1, -b, W / 2, H - b, 0, m0); g.Box(-W / 2, H - b, -b - 2, W / 2, H, 0, m1); g.Box(-W / 2, 0, -b, W / 2, b, 0, m2); g.Box(-W / 2, b, -Max(1, b / 2), W / 2, b + 1, 0, m1); int kw = Max(1, I(2 * k)); g.Box(-kw, I(sp + R) - 1, -b - 1, kw, I(sp + R + a1 * 2.6), 0, o0);
            double zc = D * 0.38, vh = (sp + R * 0.5 - y0) * 0.92, r0 = Min(R * 0.42, D * 0.5); if (motif == 0 || motif == 3) { byte v0 = motif == 0 ? blu : s0, v1 = motif == 0 ? wh : o0; Lathe(g, 0, zc, new[] { y0, r0 * 0.6, y0 + vh * 0.04, r0 * 0.62, y0 + vh * 0.06, r0 * 0.4, y0 + vh * 0.24, r0 * 0.92, y0 + vh * 0.38, r0, y0 + vh * 0.50, r0 * 0.72, y0 + vh * 0.56, r0 * 0.44, y0 + vh * 0.62, r0 * 0.62 }, v0, 0, (y, t) => y < y0 + vh * 0.05 || y > y0 + vh * 0.58 || Abs(y - y0 - vh * 0.48) < 0.8 ? o0 : y > y0 + vh * 0.16 && y < y0 + vh * 0.44 && Frac(t / (2 * PI) * 7 + y * 0.12) < 0.42 ? v1 : v0); for (int i = 0; i < 11; i++) { double t = i * 2.4 + seed, r = r0 * (0.2 + 0.7 * Hash(i, 1, seed)), y = y0 + vh * (0.72 + 0.26 * Hash(i, 2, seed)), x = Cos(t) * r, z = zc + Sin(t) * r * 0.8; Rod(g, 0, y0 + vh * 0.58, zc, x, y, z, 0.7, 0.7, grn); double b1 = Max(1.2, 1.7 * k); Ball(g, x, y, z, b1, b1, b1, i % 3 == 0 ? red : i % 3 == 1 ? wh : yel); } }
            else if (motif == 1) { Lathe(g, 0, zc, new[] { y0, r0 * 0.8, y0 + vh * 0.05, r0 * 0.7, y0 + vh * 0.08, r0 * 0.24, y0 + vh * 0.34, r0 * 0.18, y0 + vh * 0.36, r0 * 0.5, y0 + vh * 0.40, r0 * 0.5 }, o0); foreach (int s in new[] { -1, 0, 1 }) { double x = s * r0 * 0.95, y = y0 + vh * (s == 0 ? 0.40 : 0.34); if (s != 0) { Rod(g, 0, y0 + vh * 0.26, zc, x, y0 + vh * 0.28, zc, 0.9 * k, 0.9 * k, o0); Rod(g, x, y0 + vh * 0.28, zc, x, y, zc, 0.9 * k, 0.9 * k, o0); } Lathe(g, x, zc, new[] { y - 1, r0 * 0.34, y + 1, r0 * 0.34 }, o1); Lathe(g, x, zc, new[] { y, Max(0.9, r0 * 0.18), y + vh * 0.30, Max(0.9, r0 * 0.17) }, wh); Ball(g, x, y + vh * 0.35, zc, Max(0.9, r0 * 0.15), Max(1.2, vh * 0.055), Max(0.9, r0 * 0.15), lamp); } }
            else
            {
                Lathe(g, 0, zc, new[] { y0, r0 * 0.78, y0 + vh * 0.05, r0 * 0.70, y0 + vh * 0.07, r0 * 0.46, y0 + vh * 0.16, r0 * 0.40, y0 + vh * 0.18, r0 * 0.66, y0 + vh * 0.21, r0 * 0.66 }, o0); double by = y0 + vh * 0.21, bh = vh * 0.30, hr = vh * 0.135, hy = by + bh + hr * 1.55;
                g.Fill(-r0 * 1.5, by, zc - r0, r0 * 1.5, by + bh, zc + r0, (x, y, z) => { double t = (y - by) / bh, w = r0 * (t < 0.62 ? 0.42 + 0.92 * t / 0.62 : 1.34 - 0.86 * Pow((t - 0.62) / 0.38, 1.3)), d = r0 * (0.46 + 0.16 * Sin(t * PI)); if (Sq(x / w) + Sq((z - zc) / d) >= 1) return 0; double fold = (x + (y - by) * 0.5) / Max(3.4, r0 * 0.5); return t < 0.80 && Frac(fold) < 0.30 ? m2 : m1; });
                Rod(g, 0, by + bh * 0.8, zc, 0, hy - hr * 0.7, zc, hr * 0.50, hr * 0.46, m1); double fr = zc - hr * 0.98; g.Fill(-hr, hy - hr * 1.2, zc - hr * 1.3, hr, hy + hr * 1.25, zc + hr * 1.2, (x, y, z) => { double v = (y - hy) / hr, w = hr * (v < 0 ? 0.80 - 0.34 * Sq(v / 1.2) * 1.3 : 0.80), q = Sq(x / w) + Sq((z - zc) / (hr * 0.98)) + Sq(v / 1.18); if (q >= 1) { return Abs(x) < Max(0.8, hr * 0.16) && v < 0.12 && v > -0.34 && z > fr - hr * 0.22 && z < zc ? m1 : 0; } bool hair = v > 0.52 || z > zc + hr * 0.05 && v > -0.55; if (hair) return Frac(v * 3.2 + Abs(x) / hr * 1.2) < 0.3 ? m3 : m2; if (z < zc - hr * 0.3 && v > 0.06 && v < 0.32 && Abs(x) > hr * 0.18 && Abs(x) < hr * 0.56) return m3; if (z < zc && v < -0.46 && v > -0.62 && Abs(x) < hr * 0.28) return m2; return m1; });
            }
        }
        void Mirror()
        {
            double R = Min(W / 2.0, H / 2.0), s = Min(W / 48.0, H / 64.0), fw = Max(2, 4.4 * s), top = Max(4, 9 * s), hw = W / 2.0 - 1, h1 = H - top; double Dist(double x, double y) { if (motif == 0) { double cy = h1 / 2; return 1 - Sqrt(Sq(x / hw) + Sq((y - cy) / (h1 / 2))); } if (motif == 1) { double sp = h1 - hw; return y < sp ? Min(hw - Abs(x), y) / hw : (hw - Sqrt(x * x + Sq(y - sp))) / hw; } if (motif == 2) return Min(hw - Abs(x), Min(y, h1 - y)) / hw; double an = Atan2(y - h1 / 2, x), q = Sqrt(x * x + Sq(y - h1 / 2)), r1 = Min(hw, h1 / 2); return (r1 * (0.80 + 0.20 * Abs(Cos(an * 8))) - q) / hw; } for (int i = -W / 2; i < W / 2; i++) for (int j = 0; j < H; j++) { double x = i + 0.5, y = j + 0.5, d = Dist(x, y) * hw * (motif == 0 ? Min(hw, h1 / 2) / hw : 1); if (d < 0) continue; int z; byte cc; if (d < fw) { double t = d / fw, al = Atan2(y - h1 / 2, x) * 9; z = t < 0.25 ? 2 : t < 0.7 ? 3 : 2; cc = t < 0.25 ? o2 : t < 0.7 ? Frac(al / PI * 1.5) < 0.42 ? o1 : o0 : o2; if (motif == 3) { z = 2; cc = Abs(Cos(Atan2(y - h1 / 2, x) * 8)) > 0.6 ? o0 : o2; } } else { z = 1; cc = Frac((x + y * 0.7) / Max(20, 26 * s)) < 0.24 ? gls1 : gls; } z = Max(1, I(1 + (z - 1) * rl)); g.Box(i, j, -z, i + 1, j + 1, 1, cc); }
            if (motif != 3) { double cy = h1 - fw * 0.4, r = top * 0.98; g.Fill(-r * 2.4, cy - r * 0.5, -I(3 * rl) - 1, r * 2.4, cy + r * 1.05, 1, (x, y, z) => { double q = Sqrt(x * x + Sq(y - cy)), t = Atan2(y - cy, x) / PI; if (y > cy - 0.5 && q < r * (0.92 + 0.08 * Cos(t * PI * 14)) && z > -I(3 * rl)) return q < r * 0.26 ? o1 : Frac(t * 7) < 0.3 ? o2 : o0; double ax = Abs(x) - r * 1.36, ay = y - cy - r * 0.10, q2 = Sqrt(ax * ax + ay * ay); if (z > -I(2 * rl) - 1 && (Abs(q2 - r * 0.36) < Max(0.8, r * 0.12) || q2 < r * 0.16 || ax < 0 && q2 < r * 0.36 && Abs(ay) < Max(0.6, r * 0.07))) return o0; if (motif == 1) return 0; double wx = Abs(x) - r * 2.0, wy = y - cy + r * 0.16, q3 = Sqrt(wx * wx + wy * wy); return z > -I(2 * rl) - 1 && (Abs(q3 - r * 0.22) < Max(0.7, r * 0.09)) ? o0 : 0; }); g.Fill(-top, 0, -I(3 * rl), top, fw * 1.6, 0, (x, y, z) => { double q = Sqrt(x * x + Sq(y - fw * 0.5)); return q < fw * 1.0 ? q < fw * 0.4 ? o1 : o0 : 0; }); } Crumbs(g.S, 4);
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
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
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
