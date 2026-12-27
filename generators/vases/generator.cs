using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class VaseGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 16, 14, 12, 7, 15, 14, 13, 12, 16, 12, 24, 11, 6, 15, 14, 15, 16, 14 };
    public string Name => "Vase";
    public string DisplayName => Lang.L("Vases, jugs and bouquets", "Вазы, кувшины и букеты");
    public string Description => Lang.L(
        "Greek amphorae, Chinese porcelain and bronze, garden and stone urns, square jars, jugs and bottles with painted patterns and flowers. Height is the vase itself in voxels, 16 per block, without flowers and stand.",
        "Греческие амфоры, китайские фарфор и бронза, садовые и каменные урны, гранёные вазы, кувшины и бутылки с росписью и цветами. Высота — сама ваза в вокселях, 16 на блок, без цветов и подставки.");

    static readonly string[] Kinds = {
        "Amphora|Greek amphora|Греческая амфора", "Krater|Greek krater|Греческий кратер", "Jug|Greek jug, oinochoe|Греческий кувшин, ойнохойя", "Kylix|Greek cup, kylix|Греческая чаша, килик", "Meiping|Chinese, wide shoulders|Китайская широкоплечая", "Bottle|Chinese, bottle|Китайская бутылкой", "Gourd|Chinese, double gourd|Китайская тыквой", "Ginger|Jar with a lid|Банка с крышкой",
        "Urn|Garden urn|Садовая урна", "Milk|Milk jug, krinka|Крынка", "Tall|Tall and slender|Высокая узкая", "Ball|Ball|Шар", "Bowl|Bowl|Чаша", "Twisted|Twisted|Витая", "Faceted|Faceted, modern|Гранёная современная", "Wine|Straw bottle, fiasco|Бутыль в оплётке", "Stone|Square stone urn with a lid|Квадратная каменная урна с крышкой", "Hu|Chinese bronze, square hu|Китайский бронзовый сосуд ху" };
    static readonly string[] Sections = { "Round|Round|Круглая", "Square|Square|Квадратная", "Six|Six-sided|Шестигранная", "Eight|Eight-sided|Восьмигранная" };
    static readonly string[] Colours = {
        "Auto|Auto|Авто", "Black|Black on terracotta|Чёрным по терракоте", "RedFigure|Terracotta on black|Терракотой по чёрному", "BlueWhite|Blue on white|Синим по белому", "Celadon|Celadon green|Селадон", "Clay|Plain clay|Простая глина", "Marble|White marble|Белый мрамор", "Turquoise|Turquoise and gold|Бирюза с золотом", "Gold|Black and gold|Чёрная с золотом", "Red|Red lacquer|Красный лак", "Sand|Sand and brown|Песочная с коричневым", "Glass|Green glass|Зелёное стекло", "Bronze|Bronze|Бронза", "Slate|Dark slate and ochre|Тёмный сланец с охрой" };
    // base, pattern, accent, light
    static readonly int[][] Sets = {
        new[] { 0xc0703f, 0x2a2422, 0xe5cfa4, 0xd98a55 }, new[] { 0x2b2625, 0xc8743f, 0xe5cfa4, 0x4a4240 }, new[] { 0xeeece4, 0x2f55a0, 0x7ea1d4, 0xffffff }, new[] { 0x9dbfa4, 0x6b957b, 0xd9e6cf, 0xb9d3b9 }, new[] { 0xb0683f, 0x8a4c2d, 0xcf8a5a, 0xc37d50 }, new[] { 0xdedad0, 0xb3ada0, 0xc6a65c, 0xf2efe8 },
        new[] { 0x2f8f93, 0xd3a94c, 0x1d5f66, 0x5bb3b3 }, new[] { 0x2a2a2e, 0xd0a448, 0x7d6431, 0x47474d }, new[] { 0x9c2b26, 0x2a2020, 0xd6a94b, 0xbd4a3c }, new[] { 0xd8c095, 0x7c5030, 0xa87a49, 0xeadbb8 }, new[] { 0x3f7a55, 0x2c5b3f, 0x8fc09b, 0x68a37b }, new[] { 0x7d5e35, 0x4d6b5a, 0xb78c4c, 0xa07b45 }, new[] { 0x4a4e4c, 0x9a4f2e, 0xc9b48c, 0x636865 } };
    static readonly string[] Patterns = { "Auto|Auto|Авто", "None|Plain|Без узора", "Greek|Greek key and lines|Меандр и полосы", "Flowers|Flowers and leaves|Цветы и листья", "Stripes|Rings|Кольца", "Ribs|Ribs|Рёбра", "Zigzag|Zigzag|Зигзаг", "Waves|Waves|Волны", "Net|Net of diamonds|Сетка ромбов", "Drip|Running glaze|Потёки глазури", "Gold|Mended with gold, kintsugi|Кинцуги, золотые швы", "Checks|Checks|Клетка", "Scales|Scales|Чешуя", "Facets|Triangles|Треугольники", "Squares|Bands of squares|Пояса из квадратиков" };
    static readonly string[] Contents = { "None|Empty|Пусто", "Roses|Roses|Розы", "Tulips|Tulips|Тюльпаны", "Sunflowers|Sunflowers|Подсолнухи", "Daisies|Daisies|Ромашки", "Sakura|Cherry branch|Ветка сакуры", "Lavender|Lavender|Лаванда", "Reeds|Reeds|Камыш", "Feathers|Peacock feathers|Павлиньи перья", "Leaves|Big leaves|Крупные листья", "Dry|Dry branches|Сухие ветки" };
    static readonly string[] Stands = { "None|None|Нет", "Wood|Low wooden stand|Деревянная подставка", "Block|Stone pedestal|Каменный постамент", "Column|Short column|Невысокая колонна" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Shape", "Форма", Kinds), Slider("height", "Height, voxels (0: as in life)", "Высота, вокс. (0: как в жизни)", 0, 0, 256), Slider("wide", "Thickness, %", "Толщина, %", 100, 50, 180), Menu("section", "Section", "Сечение", Sections), Menu("colours", "Colours", "Цвета", Colours), Menu("pattern", "Pattern", "Узор", Patterns), Slider("scale", "Size of the pattern, %", "Крупность узора, %", 100, 50, 300),
        Menu("handles", "Handles", "Ручки", new[] { "Auto|Auto|Авто", "None|None|Нет", "One|One|Одна", "Two|Two|Две", "Rings|Rings|Кольца" }), Menu("flowers", "In the vase", "В вазе", Contents), Slider("count", "Number of flowers", "Число цветов", 7, 1, 25), Slider("spread", "How far they lean, %", "Развал букета, %", 100, 10, 200), Slider("broken", "Broken, %", "Разбита, %", 0, 0, 80), Menu("stand", "Stand", "Подставка", Stands), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Pot(new Args(p, Parameters)).Build();

    sealed class Pot
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int kind, H, seed; readonly double u, k; readonly byte body, paint, acc, light, dark; readonly double[] prof; readonly int section, pattern; double belly, by; double solid => kind == 3 ? H * 0.46 : kind == 12 ? H * 0.20 : kind == 8 ? H * 0.30 : kind == 1 ? H * 0.20 : kind == 0 ? H * 0.16 : kind == 16 ? H * 0.14 : H * 0.05;
        // height and radius in shares of the height
        static readonly double[][] Shapes = {
            new[] { 0, .14, .03, .155, .07, .09, .16, .15, .36, .27, .54, .325, .68, .29, .76, .15, .80, .105, .90, .10, .95, .15, 1, .17 }, new[] { 0, .20, .04, .21, .09, .12, .13, .11, .20, .22, .32, .30, .55, .31, .74, .33, .90, .39, .96, .43, 1, .44 },
            new[] { 0, .19, .03, .20, .07, .15, .20, .23, .42, .32, .58, .31, .70, .20, .78, .125, .90, .13, 1, .17 }, new[] { 0, .32, .06, .33, .12, .10, .34, .085, .42, .16, .50, .46, .62, .74, .80, .86, 1, .90 },
            new[] { 0, .19, .05, .185, .20, .20, .45, .27, .68, .345, .80, .33, .88, .20, .92, .105, .96, .10, 1, .135 }, new[] { 0, .20, .04, .20, .08, .22, .24, .335, .38, .33, .52, .20, .62, .10, .86, .075, .96, .10, 1, .12 }, new[] { 0, .19, .04, .19, .14, .28, .28, .325, .42, .28, .54, .15, .58, .145, .68, .20, .76, .215, .86, .15, .93, .075, 1, .09 }, new[] { 0, .24, .05, .24, .22, .30, .50, .40, .68, .41, .78, .34, .83, .22, .90, .20, 1, .20 },
            new[] { 0, .26, .05, .26, .09, .13, .20, .09, .26, .14, .32, .27, .48, .34, .72, .35, .80, .30, .90, .33, .96, .44, 1, .46 }, new[] { 0, .22, .04, .23, .24, .34, .42, .37, .58, .30, .70, .20, .84, .20, .95, .26, 1, .27 }, new[] { 0, .16, .03, .16, .30, .17, .62, .21, .78, .20, .90, .115, 1, .15 }, new[] { 0, .20, .04, .24, .22, .43, .46, .50, .70, .42, .84, .22, .90, .17, .96, .18, 1, .20 },
            new[] { 0, .34, .08, .34, .14, .28, .24, .46, .50, .74, .80, .88, 1, .92 }, new[] { 0, .20, .04, .20, .16, .25, .36, .33, .58, .31, .76, .19, .88, .17, 1, .26 }, new[] { 0, .14, .34, .36, .36, .36, .74, .20, .76, .20, 1, .26 }, new[] { 0, .22, .04, .25, .20, .34, .38, .36, .52, .28, .64, .13, .72, .075, .94, .068, .95, .085, 1, .085 },
            new[] { 0, .40, .11, .40, .111, .50, .82, .50, .821, .45, .90, .45, .901, .39, 1, .39 }, new[] { 0, .24, .05, .25, .09, .205, .15, .21, .34, .34, .50, .365, .66, .27, .80, .17, .90, .16, 1, .20 } };
        public Pot(Args a)
        {
            this.a = a; kind = a["kind"]; H = a.Life("height", 5, LifeSize); seed = a["seed"]; u = H / 40.0; k = a["scale"] / 100.0; section = a["section"] != 0 ? a["section"] : kind == 14 ? 2 : kind > 15 ? 1 : 0; int c = a["colours"]; if (c == 0) c = new[] { 1, 2, 1, 1, 3, 4, 3, 3, 6, 5, 9, 7, 3, 7, 10, 11, 13, 12 }[kind]; var s = Sets[c - 1]; body = g.C(s[0]); paint = g.C(s[1]); acc = g.C(s[2]); light = g.C(s[3]); dark = g.C(Tint(s[0], 0.62));
            int q = a["pattern"]; if (q == 0) q = new[] { 2, 2, 2, 2, 3, 9, 3, 3, 5, 4, 10, 8, 7, 5, 13, 1, 14, 2 }[kind]; pattern = q - 1; var p = Shapes[kind]; prof = new double[p.Length]; double w = a["wide"] / 100.0; if (kind == 3 || kind == 12) w *= 0.78; for (int i = 0; i < p.Length; i += 2) { prof[i] = p[i] * H; prof[i + 1] = p[i + 1] * H * w; } if (kind != 14 && kind != 16) prof = Smooth(prof, 6); for (int i = 0; i <= 40; i++) { double br = R(H * i / 40.0); if (br > belly) { belly = br; by = H * i / 40.0; } } double[] at = { 0, .56, 0, .78, 0, 0, 0, 0, .58, 0, 0, 0, .62, 0, 0, 0, .46, 0 }; if (at[kind] > 0) { by = at[kind] * H; belly = R(by); }
        }
        static int I(double v) => (int)Round(v);
        double R(double y) => Radius(prof, Max(0, Min(H, y)));
        double Metric(double x, double z)
        {
            double ax = Abs(x), az = Abs(z); switch (section) { case 1: return kind == 16 ? Max(ax, az) : Max(Max(ax, az) * 1.10, (ax + az) * 0.62); case 2: return Max(az, ax * 0.866 + az * 0.5) * 1.06; case 3: return Max(Max(ax, az), (ax + az) * 0.7071) * 1.04; default: return Sqrt(x * x + z * z); }
        }

        // ---- painting ----
        static readonly string[] Key = { "#.####", "#.#...", "#.###.", "#...#.", "#####." };
        // colour on the wall: height, angle, radius there
        byte Paint(double y, double t, double r)
        {
            // on a square jar the pattern runs evenly along the faces
            if (section == 1) { double f = Round(t / (PI / 2)) * PI / 2; t = f + Tan(t - f) * PI / 4; }
            double v = y / H; if (kind == 16 && (v < 0.13 || v > 0.80)) return v > 0.80 && v < 0.83 ? light : body; if (y < Max(1.5, H * 0.035) && kind != 3) return paint; if (pattern == 0) return body; int c1 = Max(1, I(u * k)); double around = 2 * PI * Max(r, 1);
            if (kind == 15 && v < 0.50) return ((int)Floor(t / (2 * PI) * Max(8, I(around / (3 * c1)))) + (int)(y / Max(2, 2.2 * c1)) & 1) == 0 ? g.C(0xc9a765) : g.C(0xab8747);
            switch (pattern)
            {
                case 1:
                    { // key on the belly between lines, tongues on the shoulder, rays at the foot
                        int c = Max(1, I(H / 40.0 * k)); double y0 = by - 2.5 * c, d = y - y0; if (d >= 0 && d < 5 * c) { int n = Max(2, I(around / (6.0 * c))); double s = t / (2 * PI) * n; int cx = (int)((s - Floor(s)) * 6); return Key[(int)(d / c)][cx] == '#' ? paint : body; } if (d >= -c && d < 0 || d >= 5 * c && d < 6 * c) return body; if (d >= -2 * c && d < -c || d >= 6 * c && d < 7 * c) return paint;
                        double foot = H * (kind == 3 ? 0.40 : 0.13), top = kind == 3 ? H * 0.98 : H * 0.72; if (y > top) return y > H * 0.94 || y < top + c ? paint : kind == 2 || kind == 0 ? paint : body; int m = Max(6, I(2 * PI * belly / (4.4 * c))); double f = t / (2 * PI) * m; f = Abs(f - Floor(f) - 0.5) * 2; if (y < y0 - 3 * c && y > foot) { double q = (y - foot) / Max(1, y0 - 3 * c - foot); return f < 1 - q ? paint : body; } if (y <= foot) return paint; if (y > y0 + 8 * c) { double q = (y - y0 - 8 * c) / Max(1, top - y0 - 8 * c); return q > 0.90 ? paint : f < 0.62 ? q < 0.12 ? body : paint : body; } return body;
                    }
                case 2:
                    { // big flowers round the belly, scrolls between
                        double zone = Max(H * 0.13, belly * 0.62); double dy = y - by; if (Abs(dy) > zone * 1.25 || kind == 3 && v < 0.45) { double e = Abs(Abs(dy) - zone * 1.36); if (e < 0.8 * c1) return paint; if (v > 0.93) return paint; double lea = Abs(Sin(t * Max(4, I(belly / (3.2 * c1))))); if (dy < 0 && y < by - zone * 1.5) { double q = (by - zone * 1.5 - y) / Max(1, by - zone * 1.5 - H * 0.05); return lea > 0.25 + q * 0.75 ? paint : body; } if (dy > 0 && dy < zone * 1.5 + 5 * c1) return lea > (dy - zone * 1.5) / (5 * c1) ? acc : body; return body; }
                        int n = Max(3, I(2 * PI * belly / (zone * 2.25))); double s = t / (2 * PI) * n; int i = (int)Floor(s); double lx = (s - i - 0.5) * 2 * PI * belly / n, d = Sqrt(lx * lx + dy * dy), b = Atan2(dy, lx), rr = zone * 0.80; double pet = rr * (0.78 + 0.22 * Cos(b * 5 + 0.3)); if (d < rr * 0.22) return acc; if (d < rr * 0.32) return light; if (d < pet) return d > pet - 1.0 * Max(1, c1 * 0.8) ? paint : Abs(Sin(b * 2.5 + 0.15)) < 0.16 ? paint : ((i & 1) == 0 ? acc : paint); double wave = zone * 0.72 * Sin((s) * 2 * PI + PI / 2); if (Abs(dy - wave) < 0.8 * c1) return paint; double ex = Abs(s - Round(s)) * 2 * PI * belly / n, ey = Abs(Abs(dy) - zone * 0.60); return ex * 0.6 + ey < 2.0 * c1 ? acc : body;
                    }
                case 3: { double q = Max(2, 4.4 * u * k); int m = (int)(y / q) % 4; double f = y % q; return f < q * 0.42 ? m == 0 ? paint : m == 1 ? acc : m == 2 ? light : acc : body; }
                case 4: { int n = Max(6, I(2 * PI * belly / Max(2.6, 5.2 * u * k))); double tw = kind == 13 ? v * 3.6 : 0, s = (t / (2 * PI)) * n + tw * n / 6; return v > 0.94 || v < 0.05 ? paint : s - Floor(s) < 0.5 ? body : kind == 13 ? acc : light; }
                case 5: { int n = Max(5, I(2 * PI * belly / Max(4, 9 * u * k))); double s = t / (2 * PI) * n; double z = Abs(s - Floor(s) - 0.5) * 2; double q = (y / Max(3, 6.4 * u * k) + z * 0.9); int m = Mod((int)Floor(q * 2), 6); return m == 0 ? paint : m == 2 ? acc : m == 4 ? light : body; }
                case 6: { int n = Max(4, I(2 * PI * belly / Max(6, 12 * u * k))); double s = t / (2 * PI) * n, q = y / Max(2.4, 4.6 * u * k) + 0.55 * Sin(s * 2 * PI) + 0.0; int m = Mod((int)Floor(q * 2), 6); return m == 0 ? paint : m == 3 ? acc : body; }
                case 7: { int n = Max(5, I(2 * PI * belly / Max(4, 8.4 * u * k))); double s = t / (2 * PI) * n, q = y / Max(4, 8.4 * u * k); double p = s + q, r2 = s - q, d1 = Abs(p - Round(p)), d2 = Abs(r2 - Round(r2)); if (Min(d1, d2) < 0.13) return paint; double cx = Abs(p - Floor(p) - 0.5) + Abs(r2 - Floor(r2) - 0.5); return cx < 0.30 ? acc : body; }
                case 8: { double wob = Sin(t * 3 + seed) * 0.5 + Sin(t * 7 + seed * 2) * 0.35 + Sin(t * 13 + 1) * 0.2, e = H * (0.56 + 0.13 * wob), e2 = e + H * 0.045; return y > e2 ? paint : y > e ? acc : body; }
                case 9: { double best = 9; for (int i = 0; i < 7; i++) { double x0 = Hash(i, 1, seed) * 6.28, y0 = Hash(i, 2, seed), slope = (Hash(i, 3, seed) - 0.5) * 3.2, wob = Sin((t - x0) * 5 + i) * 0.05; double dt = t - x0; dt -= Round(dt / (2 * PI)) * 2 * PI; if (Abs(dt) > 1.6 + Hash(i, 4, seed)) continue; best = Min(best, Abs(v - y0 - dt * slope * 0.22 - wob) * H / Sqrt(1 + slope * slope * 0.1)); } return best < Max(0.62, 0.5 * u) ? g.C(0xe0b34a) : v > 0.93 ? light : body; }
                case 10: { int n = Max(3, I(2 * PI * belly / Max(4, 8 * u * k) / 2)) * 2; int i = (int)Floor(t / (2 * PI) * n), j = (int)(y / Max(3, 5.4 * u * k)); return v > 0.95 ? paint : (i + j & 1) == 0 ? body : j % 3 == 0 ? acc : paint; }
                case 13: { double c = Max(1, H / 40.0 * 2 * k), w = Max(1, I(c)); int j = (int)Floor((y - by) / w + 0.5 + 400); if ((j & 1) != 0 || Abs(y - by) > 7.4 * w || v > 0.78) return body; int n = Max(4, 2 * I(2 * PI * Max(r, 1) * (section == 1 ? 1.27 : 1) / (4 * w))) * 2; return (Mod((int)Floor(t / (2 * PI) * n + 0.5 + 1e-6), 2) == 0) ? paint : acc; }
                case 12: { int n = section == 0 ? 8 : section == 1 ? 8 : section == 2 ? 6 : 8; double h = Max(4, H * 0.18 * k); int j = (int)Floor(y / h); double s = t / (2 * PI) * n + (j & 1) * 0.5, f = Abs(Frac(s) - 0.5) * 2, q = Frac(y / h); int i = Mod((int)Floor(s), n); return f < 1 - q ? (i + j) % 3 == 0 ? light : body : (i + j) % 4 == 1 ? acc : (j & 1) == 0 ? paint : light; }
                default: { double q = Max(3, 5.0 * u * k); int j = (int)Floor(y / q); int n = Max(5, I(2 * PI * belly / (q * 1.7))); double best = -1; int kind0 = 0; for (int i = j + 1; i >= j - 1; i--) { double s = t / (2 * PI) * n + (i & 1) * 0.5; double fx = (s - Floor(s) - 0.5) * 2, fy = (y - i * q) / q; if (fy < 0 && fx * fx + Sq(fy / 1.0 + 0.0) > 1) continue; if (fy >= 0 && fy > 1.0) continue; double d = Sqrt(fx * fx + Sq(1 - fy)); if (fy <= 1 && d < 1.02) { best = d; kind0 = i; break; } } return best < 0 ? paint : best > 0.80 ? paint : ((kind0 & 1) == 0 ? body : acc); }
            }
        }
        static int Mod(int v, int m) => (v % m + m) % m;

        public GeneratedShape Build()
        {
            double top = 0; for (double y = 0; y <= H; y++) top = Max(top, R(y)); GeneratorTools.CheckVoxelBudget((long)(top * top * 3.2 * H * 0.35)); double wall = Max(1.3, H * 0.035); if (kind == 3 || kind == 12) wall = Max(1.3, H * 0.05); bool lid = kind == 7 || kind == 16; double br = a["broken"] / 100.0; byte inside = g.C(Tint(Sets0(), 0.72)); double e0 = 1.16;
            double Edge(double t) => br <= 0 ? H + 1 : H * (1 - br * (0.55 + 0.45 * Sin(t * 2 + seed) * 0.6 + 0.28 * (Abs(Frac(t * 1.75 + seed * 0.37) - 0.5) * 2) + 0.20 * (Abs(Frac(t * 3.1 + seed * 0.71) - 0.5) * 2)));
            g.Fill(-top * e0, 0, -top * e0, top * e0, H, top * e0, (x, y, z) =>
            {
                double q = Metric(x, z), r = Max(0.8, R(y)); if (q > r) return 0; double t = Atan2(z, x) + PI; if (kind == 13) { double tw = y / H * 1.4; double rib = 0.05 * Cos((t + tw * 2) * 8); if (q > r * (0.965 + rib)) return 0; } if (y > Edge(t)) return 0; double rm = Min(R(y + 1), Min(r, R(y - 1))), r1 = rm - wall; if (y > solid && q < Max(r1, r * 0.35)) return 0; return q < rm - Max(1.0, wall * 0.75) && y < H - 1.01 ? inside : Paint(y, t, r);
            });
            Handles(); if (kind == 16 && br <= 0) { double r = R(H), h = Max(2, 3.4 * u), gap = Max(1, 0.9 * u); g.Fill(-r * 1.2, H, -r * 1.2, r * 1.2, H + gap + h, r * 1.2, (x, y, z) => { double q = Metric(x, z), d = y - H; return d < gap ? q < Max(r * 0.9, r - 0.8) ? dark : 0 : q < r * 1.14 - (d > gap + h - Max(1, 0.8 * u) ? Max(1, 0.8 * u) : 0) ? d > gap + h - Max(1, 0.8 * u) ? light : body : 0; }); }
            else if (lid && br <= 0) { double r = R(H) + 1.2 * u; Lathe(g, 0, 0, Smooth(new[] { H, r, H + 1.6 * u, r, H + 1.6 * u, r * 0.94, H + 4.6 * u, r * 0.66, H + 6 * u, r * 0.2 }), body, 0, (y, t) => Abs(y - H - 1.0 * u) < 0.8 * u ? paint : Abs(y - H - 3.4 * u) < 0.5 * u ? acc : body); Ball(g, 0, H + 7.4 * u, 0, 1.9 * u, 1.9 * u, 1.9 * u, paint); }
            if (br > 0) Shards(top, br); if (kind == 15 && a["flowers"] == 0 && br <= 0) Lathe(g, 0, 0, new[] { H - 2 * u, R(H) * 0.72, H + 1.8 * u, R(H) * 0.8 }, g.C(0xb98d5c)); if (!lid && br < 0.5) Bouquet(); int st = a["stand"]; if (st > 0) Stand(st, R(0) * (kind == 16 ? 0.72 : 1)); Crumbs(g.S, 8); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        int Sets0() { int c = a["colours"]; if (c == 0) c = new[] { 1, 2, 1, 1, 3, 4, 3, 3, 6, 5, 9, 7, 3, 7, 10, 11, 13, 12 }[kind]; return Sets[c - 1][0]; }
        static double Frac(double v) => v - Floor(v);

        void Shards(double top, double br)
        {
            int st = a["stand"], yb = st == 0 ? 0 : st == 1 ? -Max(3, I(4.6 * u)) : st == 2 ? -I(H * 0.85) : I(-H); int n = 3 + (int)(br * 7); for (int i = 0; i < n; i++) { double t = Hash(i, 7, seed) * 6.28, q = top * (1.25 + 0.7 * Hash(i, 8, seed)), s = (2.4 + 3.2 * Hash(i, 9, seed)) * u, cx = Cos(t) * q, cz = Sin(t) * q, b = Hash(i, 10, seed) * 3; double w = Max(1, 1.1 * u); g.Fill(cx - s, yb, cz - s, cx + s, yb + w, cz + s, (x, y, z) => { double dx = x - cx, dz = z - cz, lx = dx * Cos(b) + dz * Sin(b), lz = -dx * Sin(b) + dz * Cos(b); return Abs(lx) + Abs(lz) * 1.5 < s && lx + lz * 0.4 < s * 0.6 ? Abs(lx) < 0.3 * s ? paint : body : 0; }); }
        }

        void Handles()
        {
            int h = a["handles"]; if (h == 0) h = new[] { 3, 3, 2, 3, 1, 1, 1, 1, 3, 1, 1, 1, 1, 1, 1, 1, 1, 4 }[kind]; if (h == 1 || a["broken"] > 45) return; if (h == 4) { foreach (int s in new[] { -1, 1 }) { double y = H * 0.66, r = 3.6 * u, x = s * (R(y) + 0.4); g.Fill(x - 1.6 * u, y - 2 * r, -r - u, x + 1.6 * u, y + u, r + u, (px, py, pz) => { double q = Sqrt(Sq(py - y + r) + pz * pz); return Abs(q - r) < Max(0.75, 0.8 * u) && Abs(px - x - s * 0.8) < Max(0.8, 0.9 * u) ? acc : 0; }); Ball(g, x, y, 0, 1.6 * u, 1.6 * u, 1.6 * u, paint); } return; }
            foreach (int s in h == 2 ? new[] { 1 } : new[] { -1, 1 })
            {
                double[] p; double w = Max(1.1, 1.25 * u); if (kind == 3) { double qx = 0, qy = 0, qz = 0, r0 = R(H * 0.86) - 1; for (int i = 0; i <= 18; i++) { double b = -PI / 2 + i * PI / 18, x = r0 + Cos(b) * 7 * u, y = H * 0.86 + Cos(b) * 4.5 * u, z = Sin(b) * 5.4 * u; if (i > 0) Rod(g, s * qx, qy, qz, s * x, y, z, w, w, paint); qx = x; qy = y; qz = z; } continue; } if (kind == 1 || kind == 8) p = new[] { R(H * 0.40), .40, 0, R(H * 0.5) * 1.28, .46, 0, R(H * 0.5) * 1.34, .62, 0, R(H * 0.70) * 1.0, .70, 0 }; else if (kind == 0) p = new[] { R(H * 0.66), .66, 0, R(H * 0.55) * 1.02, .80, 0, R(H * 0.55) * 0.90, .92, 0, R(H * 0.90), .93, 0 }; else p = new[] { R(H * 0.52), .52, 0, R(H * 0.45) * 1.30, .66, 0, R(H * 0.45) * 1.20, .92, 0, R(H), .985, 0 };
                double px = 0, py = 0; int n = 26; for (int i = 0; i <= n; i++) { double t = i / (double)n * 3; int j = Min(2, (int)t); t -= j; double P(int q, int o) => p[Max(0, Min(3, q)) * 3 + o]; double C(int o) => 0.5 * (2 * P(j, o) + (P(j + 1, o) - P(j - 1, o)) * t + (2 * P(j - 1, o) - 5 * P(j, o) + 4 * P(j + 1, o) - P(j + 2, o)) * t * t + (3 * P(j, o) - P(j - 1, o) - 3 * P(j + 1, o) + P(j + 2, o)) * t * t * t); double x = C(0) - w * 0.2, y = C(1) * H; if (i > 0) Rod(g, s * px, py, 0, s * x, y, 0, w, w, kind == 8 || kind == 1 || kind == 0 || kind < 4 ? paint : body); px = x; py = y; }
            }
        }

        // ---- what stands in it ----
        void Bouquet()
        {
            int f = a["flowers"]; if (f == 0) return; int n = a["count"]; double mouth = Max(0.6, R(H) - Max(1.3, H * 0.035) - 0.4), lean = a["spread"] / 100.0, us = Max(0.55, u); byte stem = g.C(0x4f7a38), stem2 = g.C(0x6b9a47), wood = g.C(0x5d4231);
            if (f == 5 || f == 10) { int m = Max(1, (n + 1) / 3); for (int i = 0; i < m; i++) { double t = i * 2.4 + seed, l = H * (0.62 + 0.25 * Hash(i, 1, seed)); Rod(g, 0, Max(Max(0.7, us), solid - 1), 0, Cos(t) * mouth * 0.35, H * 0.92, Sin(t) * mouth * 0.35, Max(0.6, us), Max(0.6, us), wood); Branch(Cos(t) * mouth * 0.35, H * 0.92, Sin(t) * mouth * 0.35, t, 0.26 * lean, l, Max(1, 1.2 * us), 0, wood, f == 5, i + seed * 7); } return; }
            for (int i = 0; i < n; i++)
            {
                double q = n == 1 ? 0 : Sqrt((i + 0.4) / n), t = i * 2.39996 + seed * 0.7, tilt = q * 0.85 * lean, l = H * (f == 7 || f == 8 ? 0.95 : f == 6 ? 0.62 : f == 9 ? 0.60 : 0.52) * (1.06 - 0.28 * q) * (0.92 + 0.16 * Hash(i, 3, seed)); double x0 = Cos(t) * mouth * q * 0.8, z0 = Sin(t) * mouth * q * 0.8, dx = Sin(tilt) * Cos(t), dz = Sin(tilt) * Sin(t), dy = Cos(tilt); double px = x0 * 0.3, py = Max(0.7, solid - 1), pz = z0 * 0.3; int steps = 10; double x = px, y = py, z = pz; Rod(g, px, py, pz, x0, H, z0, 0.6, 0.6, stem); px = x0; py = H; pz = z0;
                for (int s = 1; s <= steps; s++) { double v = s / (double)steps; x = x0 + dx * l * v * (0.75 + 0.25 * v); z = z0 + dz * l * v * (0.75 + 0.25 * v); y = H + dy * l * v - tilt * l * 0.10 * v * v; Rod(g, px, py, pz, x, y, z, Max(0.6, 0.55 * us), Max(0.6, 0.5 * us), f == 7 ? stem2 : f == 8 ? g.C(0xb9b06a) : stem); px = x; py = y; pz = z; if ((s == 4 || s == 7) && f < 5 && f != 4 || s == 5 && f == 2) LeafAt(x, y, z, t + (s == 4 ? 1.2 : -1.2), 5.2 * us, 1.7 * us, 0.5, i % 2 == 0 ? stem : stem2); }
                Bloom(f, x, y, z, Cos(t) * Sin(tilt), dy, Sin(t) * Sin(tilt), us, i, t);
            }
        }
        void LeafAt(double x, double y, double z, double t, double len, double w, double up, byte c)
        {
            double co = Cos(t), si = Sin(t); int n = Max(3, (int)(len * 1.5)); for (int i = 0; i <= n; i++) { double v = i / (double)n, e = w * Sin(PI * Min(1, v * 0.92 + 0.06)), cx = x + co * v * len, cz = z + si * v * len, cy = y + Sin(v * 2.2) * len * up * 0.6; for (double s = -e; s <= e; s += 0.5) g.Set((int)Floor(cx - si * s), (int)Floor(cy), (int)Floor(cz + co * s), c); }
        }
        void Bloom(int f, double x, double y, double z, double nx, double ny, double nz, double s, int i, double t)
        {
            int[] roses = { 0xc22f3a, 0xe58ca0, 0xf2e6d8, 0xb0243a, 0xe8b04a }, tul = { 0xd8402f, 0xf0b83c, 0xe88fb0, 0xf4efe4, 0x8a4fa0 };
            if (f == 1) { int c = roses[(i + seed) % (seed % 3 == 0 ? 5 : 2)]; byte c0 = g.C(c), c1 = g.C(Tint(c, 0.80)); double r = 3.6 * s; g.Fill(x - r, y - r, z - r, x + r, y + r, z + r, (px, py, pz) => { double dx = px - x, dy = py - y - 0.6 * s, dz = pz - z, q = Sqrt(dx * dx + dy * dy * 1.25 + dz * dz) / r; if (q > 1) return 0; double sp = Atan2(dz, dx) / PI + Sqrt(dx * dx + dz * dz) / r * 2.2 + dy / r; return Frac(sp) < 0.30 ? c1 : c0; }); Lathe(g, x, z, new[] { y - r, 0.6 * s, y - r * 0.5, 2.0 * s }, g.C(0x4f7a38)); }
            if (f == 2) { int c = tul[(i + seed) % 5]; byte c0 = g.C(c), c1 = g.C(Tint(c, 0.84)); double r = 2.7 * s, h = 7.4 * s; g.Fill(x - r, y - s, z - r, x + r, y + h, z + r, (px, py, pz) => { double v = (py - y + s) / h, q = Sqrt(Sq(px - x) + Sq(pz - z)), b = Atan2(pz - z, px - x), e = r * (v < 0.45 ? Sqrt(Max(0, v / 0.45)) : 1 - 0.22 * (v - 0.45)); double tip = 0.80 + 0.20 * Abs(Cos(b * 1.5)); return q < e && v < tip && !(v > 0.62 && q < e - 1.2) ? Abs(Sin(b * 1.5)) < 0.3 ? c1 : c0 : 0; }); }
            if (f == 3 || f == 4)
            {
                double r = (f == 3 ? 6.4 : 3.6) * s, h = f == 3 ? 0.52 : 0.38, l = Sqrt(nx * nx + 0.30 + nz * nz); double ax = nx, ay = 0.45, az = nz; if (Abs(nx) + Abs(nz) < 0.12) { ax = 0.1; az = -0.8; } l = Sqrt(ax * ax + ay * ay + az * az); ax /= l; ay /= l; az /= l; byte pet = g.C(f == 3 ? 0xf2b52c : 0xf6f3ea), pet2 = g.C(f == 3 ? 0xd9922a : 0xdfdccf), eye = g.C(f == 3 ? 0x54351f : 0xf0b429), eye2 = g.C(f == 3 ? 0x7a5230 : 0xd99a22); int n = f == 3 ? 14 : 9;
                g.Fill(x - r, y - r, z - r, x + r, y + r, z + r, (px, py, pz) => { double dx = px - x, dy = py - y, dz = pz - z, d = dx * ax + dy * ay + dz * az; double qx = dx - d * ax, qy = dy - d * ay, qz = dz - d * az, q = Sqrt(qx * qx + qy * qy + qz * qz) / r; if (q > 1 || Abs(d) > Max(0.8, 0.75 * s) + (q < h ? 0.9 * s : 0)) return 0; if (q < h) return d > 0 ? q > h * 0.62 ? eye2 : eye : g.C(0x4f7a38); double ux = -az, uz = ax, ul = Sqrt(ux * ux + uz * uz) + 1e-9; ux /= ul; uz /= ul; double vx = ay * uz, vy = az * ux - ax * uz, vz = -ay * ux; double b = Atan2(dx * vx + dy * vy + dz * vz, dx * ux + dz * uz) / (2 * PI) * n; b = Abs(b - Floor(b) - 0.5) * 2; return b < 0.86 - Sq((q - h) / (1 - h)) * 0.75 ? b < 0.30 ? pet : pet2 : 0; });
            }
            if (f == 6) { byte v0 = g.C(0x7a5bb0), v1 = g.C(0x9d84cf); for (int j = 0; j < 7; j++) { double yy = y - 3 * s + j * 1.7 * s, r = Max(0.8, (1.7 - j * 0.17) * s); g.Fill(x + nx * j * 1.2 * s - r, yy, z + nz * j * 1.2 * s - r, x + nx * j * 1.2 * s + r, yy + 1.4 * s, z + nz * j * 1.2 * s + r, (px, py, pz) => Sq(px - x - nx * j * 1.2 * s) + Sq(pz - z - nz * j * 1.2 * s) < r * r ? j % 2 == 0 ? v0 : v1 : 0); } }
            if (f == 7) { byte br = g.C(0x6b4327); Rod(g, x, y - 1 * s, z, x + nx * 7 * s, y + 7 * s, z + nz * 7 * s, Max(0.9, 1.5 * s), Max(0.9, 1.5 * s), br); Rod(g, x + nx * 7 * s, y + 7 * s, z + nz * 7 * s, x + nx * 10 * s, y + 10 * s, z + nz * 10 * s, 0.6, 0.6, g.C(0x6b9a47)); if (i % 2 == 0) { double len = H * 0.7; for (double v = 0; v < 1; v += 0.4 / len) { double e = Max(0.6, 0.9 * s * (1 - v)); double lx = Cos(t + 0.7) * v * v * len * 0.45, lz = Sin(t + 0.7) * v * v * len * 0.45; g.Set((int)Floor(lx), (int)Floor(H + v * len * (1 - 0.25 * v)), (int)Floor(lz), g.C(0x6b9a47)); } } }
            if (f == 8) { double r = 3.6 * s, h = 6 * s; double b = t; g.Fill(x - r, y - h, z - r, x + r, y + h, z + r, (px, py, pz) => { double lx = -(px - x) * Sin(b) + (pz - z) * Cos(b), d = (px - x) * Cos(b) + (pz - z) * Sin(b), q = Sqrt(Sq(lx / r) + Sq((py - y) / h)); if (Abs(d - (py - y) * 0.25) > Max(0.75, 0.6 * s) || q > 1) return 0; return q < 0.26 ? g.C(0x24305e) : q < 0.48 ? g.C(0x2f8f93) : q < 0.68 ? g.C(0xc79a3a) : ((int)Floor(py + Abs(lx)) & 1) == 0 ? g.C(0x4a8a4a) : g.C(0x6fae52); }); for (double v = 0.25; v < 0.9; v += 0.05) { double yy = H + (y - H) * v; foreach (int d in new[] { -1, 1 }) for (int w = 1; w <= Max(1, (int)(1.6 * s)); w++) { double cx = x * v + -Sin(b) * d * w, cz = z * v + Cos(b) * d * w; g.Set((int)Floor(cx), (int)Floor(yy + w * 0.6), (int)Floor(cz), g.C(0x6fae52)); } } }
            if (f == 9) { double len = 13 * s, w = 5.6 * s, co = Cos(t), si = Sin(t); byte l0 = g.C(0x3f7a3c), l1 = g.C(0x5d9a4c); g.Fill(x - len, y - len, z - len, x + len, y + len, z + len, (px, py, pz) => { double al = (px - x) * co + (pz - z) * si, sd = -(px - x) * si + (pz - z) * co, v = (al + 3 * s) / len; if (v < 0 || v > 1) return 0; double hh = y + 3.4 * s * Sin(v * 2.6) - v * v * 5 * s + Abs(sd) * 0.25; if (Abs(py - hh) > 0.85) return 0; double e = w * Sin(PI * Pow(v, 0.75)); if (Abs(sd) > e) return 0; double cut = Frac((al + Abs(sd) * 0.8) / (3.4 * s)); if (Abs(sd) > e * 0.42 && cut < 0.30 && w > 4) return 0; return Abs(sd) < 0.6 || cut > 0.86 ? l1 : l0; }); }
        }
        void Branch(double x, double y, double z, double t, double tilt, double len, double w, int depth, byte wood, bool blossom, int key)
        {
            int n = 7; double px = x, py = y, pz = z; byte p0 = g.C(0xf2b9c9), p1 = g.C(0xe58fa9), p2 = g.C(0xfbe9ee); for (int i = 1; i <= n; i++)
            {
                double b = t + Sin(i * 1.7 + key) * 0.35, k0 = tilt + 0.16 * Sin(i * 1.1 + key * 0.6) + (depth == 0 ? i * 0.05 : 0), l = len / n; double qx = px + Cos(b) * Sin(k0) * l, qy = py + Cos(k0) * l, qz = pz + Sin(b) * Sin(k0) * l, w1 = Max(0.6, w * (1 - 0.6 * i / n)); Rod(g, px, py, pz, qx, qy, qz, Max(0.6, w * (1 - 0.6 * (i - 1) / n)), w1, wood);
                if (depth < 2 && i >= (depth == 0 ? 4 : 2) && i < n) Branch(qx, qy, qz, t + (i % 2 == 0 ? 1.3 : -1.2) + Hash(key, i, 3) * 0.8, tilt + 0.55 + 0.25 * Hash(key, i, 4), len * (depth == 0 ? 0.42 : 0.40), w1 * 0.75, depth + 1, wood, blossom, key * 3 + i);
                if (blossom && (depth > 0 || i > 4) && (i % 2 == 1 || i == n)) { double r = Max(1.0, 1.55 * Max(0.55, u)), ox = qx + (Hash(key, i, 5) - 0.5) * r, oz = qz + (Hash(key, i, 6) - 0.5) * r; Ball(g, ox, qy + r * 0.5, oz, r, r * 0.9, r, Hash(key, i, 7) < 0.6 ? p0 : p2); g.Set((int)Floor(ox), (int)Floor(qy + r * 1.2), (int)Floor(oz), p1); } px = qx; py = qy; pz = qz;
            }
        }

        void Stand(int st, double r0)
        {
            if (st == 1) { byte w0 = g.C(0x4a2f22), w1 = g.C(0x5f3e2c); double r = r0 * 1.35 + 1; int h = Max(3, I(4.6 * u)); Lathe(g, 0, 0, new[] { -h * 0.45, r, 0, r }, w1); Lathe(g, 0, 0, new[] { -h * 0.45 - Max(1, 0.8 * u), r * 0.86, -h * 0.45, r * 0.86 }, w0); for (int i = 0; i < 4; i++) { double t = i * PI / 2 + PI / 4, x = Cos(t) * r * 0.80, z = Sin(t) * r * 0.80; Rod(g, x, -h * 0.5, z, x * 1.12, -h, z * 1.12, Max(1, 1.4 * u), Max(1, 1.2 * u), w0, true); } }
            if (st == 2) { byte s0 = g.C(0x9a978f), s1 = g.C(0xb1aea6), s2 = g.C(0x807d76); int r = I(r0 * 1.25 + 2 * u), h = I(H * 0.85), t = Max(1, I(1.6 * u)); g.Box(-r, -h, -r, r, 0, r, s0); foreach (int i in new[] { 0, 1 }) { g.Box(-r - t * (2 - i), i == 0 ? -t : -2 * t, -r - t * (2 - i), r + t * (2 - i), i == 0 ? 0 : -t, r + t * (2 - i), s1); g.Box(-r - t * (2 - i), i == 0 ? -h : -h + 2 * t, -r - t * (2 - i), r + t * (2 - i), i == 0 ? -h + 2 * t : -h + 3 * t, r + t * (2 - i), s1); } if (r > 4 && h > 14) for (int q = 0; q < 4; q++) { var p = g.At(0, 0, 0, q); int y0 = -h + 5 * t, y1 = -4 * t; p.Box(-r + 2 * t, y0, -r, r - 2 * t, y1, -r + 1, 0); p.Box(-r + 2 * t, y0, -r + 1, r - 2 * t, y1, -r + 2, s2); } }
            if (st == 3) { byte s0 = g.C(0xd9d5ca), s1 = g.C(0xe9e6dd), s2 = g.C(0xbdb8ab); double r = r0 * 1.15 + 1.6 * u; double h = H * 1.0; int e = I(r * 1.45); g.Box(-e, I(-2.4 * u), -e, e, 0, e, s1); Lathe(g, 0, 0, new[] { -5 * u, r, -2.4 * u, r * 1.35 }, s1); Lathe(g, 0, 0, new[] { -h + 5 * u, r * 1.06, -5 * u, r * 0.92 }, s0, 0, (y, t) => Frac(t / (2 * PI) * 12) < 0.34 ? s2 : s0); Lathe(g, 0, 0, new[] { -h + 2.4 * u, r * 1.35, -h + 5 * u, r * 1.15 }, s1); g.Box(-e, I(-h), -e, e, I(-h + 2.4 * u), e, s1); }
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
