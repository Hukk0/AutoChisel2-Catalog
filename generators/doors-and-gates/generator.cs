using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class GateGenerator : IShapeGenerator
{
    public string Name => "Gate";
    public string DisplayName => Lang.L("Doors and gates", "Двери и ворота");
    public string Description => Lang.L(
        "Doors with their surrounds: Georgian with a fanlight, Gothic, palace, barn, castle gates with a portcullis, a moon gate, Moorish, Russian terem, Art Nouveau and Art Deco, a vault, a round burrow door, a dwarven gate, wrought iron gates and more. The shape of the opening, the surround and the top window can be mixed freely; closed, ajar or open.",
        "Двери вместе с порталом: георгианская с веером, готическая, дворцовая, амбарная, замковые ворота с решёткой, лунные ворота, мавританская, терем, модерн и ар-деко, сейф, круглая дверь норы, ворота гномов, кованые ворота и другие. Форму проёма, обрамление и верхнее окно можно смешивать; закрыта, приоткрыта или открыта.");

    static readonly string[] Kinds = { "Panel|Georgian|Георгианская", "Cottage|Cottage|Деревенская", "Gothic|Gothic|Готическая", "Palace|Palace|Дворцовая", "Barn|Barn|Амбарная", "Castle|Castle with a portcullis|Замковая с решёткой", "China|Chinese, studded|Китайская с шипами", "Nouveau|Art Nouveau|Модерн", "Vault|Vault|Сейф", "Dungeon|Dungeon|Темница", "Shoji|Shoji|Сёдзи", "Deco|Art Deco|Ар-деко", "French|French, glazed|Французская, стеклянная", "Burrow|Round burrow door|Круглая дверь норы", "Saloon|Saloon|Салун", "Iron|Wrought iron gates|Кованые ворота", "Dwarf|Dwarven|Гномья", "Moor|Moorish|Мавританская", "Terem|Russian terem|Терем" };
    static readonly int[] Forms = { 1, 5, 2, 1, 0, 1, 0, 5, 3, 1, 0, 0, 1, 3, 0, 0, 6, 4, 1 };
    static readonly int[] Sides = { 4, 7, 5, 4, 7, 8, 9, 2, 3, 3, 7, 14, 2, 12, 7, 13, 15, 10, 11 };
    static readonly int[] Tops = { 1, 0, 2, 3, 0, 0, 0, 5, 0, 0, 0, 0, 1, 0, 0, 0, 0, 4, 0 };
    static readonly int[] Paints = { 0x2f5a48, 0x8f6239, 0x6d4729, 0xece6d6, 0x9c342b, 0x75502f, 0xa92f27, 0x5b7d5e, 0x7d848e, 0x6b4a2e, 0xb8915c, 0x2b2a31, 0xefece4, 0x3f7a45, 0xa77a48, 0x34363d, 0x6f747c, 0x4c8a86, 0xb0443a };
    static readonly string[] Colours = { "Auto|Auto|Авто", "Oak|Oak|Дуб", "Dark|Dark oak|Тёмный дуб", "Red|Red|Красный", "Green|Green|Зелёный", "Blue|Blue|Синий", "Black|Black|Чёрный", "White|White|Белый", "Yellow|Yellow|Жёлтый", "Turquoise|Turquoise|Бирюзовый", "Grey|Grey|Серый" };
    static readonly int[] ColourRgb = { 0xa2723f, 0x5e4028, 0xa23029, 0x2f6146, 0x2f5287, 0x2c2b31, 0xefebe1, 0xd8a83a, 0x4a9a96, 0x858b93 };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Door", "Дверь", Kinds), Slider("width", "Opening width, voxels", "Ширина проёма, вокс.", 16, 6, 128), Slider("height", "Opening height, voxels", "Высота проёма, вокс.", 32, 12, 192), Slider("deep", "Wall thickness, voxels", "Толщина стены, вокс.", 6, 2, 48), Menu("leaves", "Leaves", "Створки", new[] { "Auto|Auto|Авто", "One|One|Одна", "Two|Two|Две" }), Menu("open", "Position", "Положение", new[] { "Closed|Closed|Закрыта", "Ajar|Ajar|Приоткрыта", "Half|One leaf open|Открыта одна створка", "Open|Open|Открыта" }),
        Menu("form", "Opening", "Проём", new[] { "Auto|Auto|Авто", "Flat|Straight|Прямой", "Round|Round arch|Полукруглая арка", "Pointed|Pointed arch|Стрельчатая арка", "Circle|Circle|Круг", "Keyhole|Horseshoe arch|Подковообразная арка", "Low|Low arch|Пологая арка", "Cut|Cut corners|Срезанные углы" }), Menu("frame", "Surround", "Обрамление", new[] { "Auto|Auto|Авто", "None|None|Нет", "Casing|Wooden casing|Деревянный наличник", "Stone|Stone blocks|Каменные блоки", "Columns|Columns, pediment|Колонны, фронтон", "Gothic|Gothic portal|Готический портал", "Brick|Brick|Кирпич", "Timber|Timber posts|Столбы и балка", "Castle|Castle wall|Замковая стена", "China|Chinese, tiled roof|Китайское, с крышей", "Moor|Moorish tiles|Мавританские изразцы", "Terem|Carved, painted|Резной, расписной", "Earth|Hill with grass|Холм с травой", "Pillars|Gate pillars|Столбы ворот", "Deco|Stepped, Art Deco|Ступенчатое, ар-деко", "Dwarf|Dwarven, runes|Гномье, с рунами" }), Menu("top", "Window above", "Окно сверху", new[] { "Auto|Auto|Авто", "None|None|Нет", "Fan|Fanlight|Веер", "Tracery|Tracery|Готический переплёт", "Shell|Carved shell|Резная раковина", "Lattice|Lattice|Решётка", "Stained|Stained glass|Витраж" }),
        Menu("paint", "Door colour", "Цвет двери", Colours), Menu("trim", "Frame colour", "Цвет рамы", Colours), Menu("stone", "Stone", "Камень", new[] { "Auto|Auto|Авто", "Light|Light|Светлый", "Grey|Grey|Серый", "Sand|Sandstone|Песчаник", "Brick|Red brick|Красный кирпич", "White|White|Белый", "Dark|Dark|Тёмный" }), Menu("metal", "Metal", "Металл", new[] { "Auto|Auto|Авто", "Iron|Black iron|Чёрное железо", "Brass|Brass|Латунь", "Steel|Steel|Сталь", "Patina|Green copper|Медь с патиной" }),
        Slider("steps", "Steps", "Ступени", 1, 0, 8), Check("lamps", "Lanterns", "Фонари", true), Check("wreath", "Wreath", "Венок", false), new ShapeParameter { Id = "text", Label = Lang.L("Name, number", "Название, номер"), Type = ParameterType.TextInput, Placeholder = Lang.L("a slash (/) starts a new line", "косая черта (/) — новая строка"), Default = "" }, Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Door(new Args(p, Parameters)).Build();

    sealed class Door
    {
        readonly Args a; readonly Pen g = new Pen(); readonly Pen b; readonly int kind, W, H, n, form, side, top, DP, T, zd, seed, lift; readonly double k, w, h, hd, sp, R, cyc, Px; readonly byte d0, d1, d2, t0, t1, t2, m0, m1, s0, s1, s2, br0, br1, mo, gold, gold1, gl, gl1, wh, red, grn, grn1, blu, ink, lamp, cyan, wd, wd1;
        int e, p, how; byte c; bool thin; Pen q; double reach, crown, arch0;
        public Door(Args a)
        {
            this.a = a; kind = a["kind"]; seed = a["seed"]; W = Max(6, a["width"] / 2) * 2; H = a["height"]; form = a["form"] == 0 ? Forms[kind] : a["form"] - 1; side = a["frame"] == 0 ? Sides[kind] : a["frame"]; top = a["top"] == 0 ? Tops[kind] : a["top"] - 1; if (form == 3) { H = Max(H * 0 + (int)(W * 0.96), 12); if (kind == 8 || kind == 13) top = 0; }
            k = form == 3 ? W / 40.0 : Max(H / 48.0, W / 72.0); Px = 1 / k; w = W / k; h = H / k; DP = a["deep"]; T = Max(2, I((kind == 8 ? 6 : kind == 15 || kind == 10 ? 1.7 : 3) * k)); zd = Clamp(I(DP * 0.42 - T / 2.0), 0, 999); R = w / 2; cyc = R - (2 * R - h); n = a["leaves"] == 0 ? kind == 8 || kind == 13 || kind == 9 || kind == 1 ? 1 : w < 20 && kind != 14 && kind != 15 ? 1 : 2 : a["leaves"];
            sp = form == 1 ? Max(h * 0.3, h - w / 2) : form == 2 ? Max(h * 0.3, h - w * 0.82) : form == 4 ? Max(h * 0.3, h - w * 0.56) : form == 5 ? h - Min(w * 0.14, h * 0.2) : form == 6 ? h - Min(w * 0.22, h * 0.3) : h; hd = top == 0 || form == 3 && kind == 8 ? h : form == 0 || form == 5 || form == 6 ? h * 0.8 : form == 3 ? h * 0.66 : Min(sp, h * 0.82); if (kind == 14) hd = h; lift = a["steps"] * Max(1, I(2.2 * Min(k, 2)));
            int v = a["paint"] == 0 ? Paints[kind] : ColourRgb[a["paint"] - 1]; d0 = g.C(v); d1 = g.C(Tint(v, 1.12)); d2 = g.C(Tint(v, 0.72)); v = a["trim"] == 0 ? side == 14 ? 0x35343c : side == 11 ? 0xe9dfc8 : side == 7 || side == 12 ? 0x74502f : kind == 7 ? 0x4e6b50 : 0xeeeae0 : ColourRgb[a["trim"] - 1]; t0 = g.C(v); t1 = g.C(Tint(v, 1.12)); t2 = g.C(Tint(v, 0.78)); int st = a["stone"] == 0 ? side == 4 || side == 5 ? 1 : side == 13 ? 4 : side == 10 ? 3 : side == 9 ? 5 : side == 15 ? 6 : 2 : a["stone"]; v = new[] { 0xd6cfc0, 0x9a978f, 0xcdb27f, 0xa2543f, 0xeeeae0, 0x565a63 }[st - 1]; s0 = g.C(v); s1 = g.C(Tint(v, 1.09)); s2 = g.C(Tint(v, 0.80));
            int mt = a["metal"] == 0 ? kind == 0 || kind == 3 || kind == 6 || kind == 7 || kind == 11 || kind == 12 || kind == 13 || kind == 17 || kind == 18 ? 2 : kind == 8 ? 2 : 1 : a["metal"]; v = new[] { 0x3a3b42, 0xd3a13c, 0xa6adb6, 0x6fae94 }[mt - 1]; m0 = g.C(v); m1 = g.C(Tint(v, 1.26)); br0 = g.C(0xa2543f); br1 = g.C(0xb1654d); mo = g.C(0xcbbfa9); gold = g.C(0xd9a73d); gold1 = g.C(0xf0c95e); gl = g.C(0xb3d6de); gl1 = g.C(0xcfe8ec); wh = g.C(0xf1ede3); red = g.C(0xb8352f); grn = g.C(0x4d8a42); grn1 = g.C(0x68a353); blu = g.C(0x3a67a8); ink = g.C(0x35343a); lamp = g.C(0xffd873); cyan = g.C(0x7fe4ee); wd = g.C(0x8a6038); wd1 = g.C(0x6b4829); b = g.At(0, lift, 0);
        }
        static int I(double v) => (int)Round(v);
        static double Frac(double v) => v - Floor(v);
        /// <summary>How far a place is outside the opening; inside it is below 0.</summary>
        double O(double x, double y)
        {
            double ax = Abs(x), hw = w / 2; switch (form)
            {
                case 1: return y <= sp ? ax - hw : Sqrt(x * x + Sq((y - sp) * hw / (h - sp))) - hw; case 2: { if (y <= sp) return ax - hw; double r = h - sp, o = (r * r - hw * hw) / (2 * hw); return Sqrt(Sq(ax + o) + Sq(y - sp)) - hw - o; } case 3: return Max(Sqrt(x * x + Sq(y - cyc)) - R, -y);
                case 4: { double r = (h - sp) * 0.62, cy = h - r; r = Max(r, hw * 1.02); cy = h - r; double ca = Sqrt(x * x + Sq(y - cy)) - r; return y > cy ? ca : y > cy - r * 0.62 ? Min(ca, ax - hw * 0.86) : ax - hw * 0.86; } case 5: { double r = h - sp, q1 = (hw * hw + r * r) / (2 * r); return Max(ax - hw, y > sp * 0.8 ? Sqrt(x * x + Sq(y - h + q1)) - q1 : -99); } case 6: { double cut = Min(w * 0.22, h * 0.3); return Max(Max(ax - hw, y - h), (ax + y - hw - h + cut) / 1.4142); } default: return Max(ax - hw, y - h);
            }
        }

        // ---- the face of a leaf: colour, how far it stands out, thin for glass, 0 for nothing ----
        static double Box2(double x, double y, double x0, double y0, double x1, double y1) => Min(Min(x - x0, x1 - x), Min(y - y0, y1 - y));
        double Ln => Max(0.55, 0.56 * Px);
        bool Near(double v) => Abs(v) < Ln;
        void Planks(double x, double pw) { pw = Max(pw, 3 * Px); double f = Frac((x + 200) / pw); int i = (int)Floor((x + 200) / pw); if (f < Max(0.16, 1.01 * Px / pw)) { e = -1; c = d2; } else c = i * 7 % 3 == 0 ? d1 : d0; }
        void Field(double d) { if (d <= 0) return; if (d < Max(0.9, Px)) { e = -1; c = d2; } else if (d < Max(2, 2 * Px)) { e = -1; c = d0; } else if (d < Max(3, 3 * Px)) { e = 0; c = d1; } else { e = 0; c = d0; } }
        void Strap(double u, double y, double hw, double v, double len, bool curls, double room = 99)
        {
            double dy = y - v; if (u < hw * len && Abs(dy) < Max(1.1, Px) * (1 - 0.35 * u / hw)) { e = 1; c = Frac(u / Max(4, 3 * Px)) < Max(0.24, 1.01 * Px / Max(4, 3 * Px)) && Abs(dy) < 0.6 ? m1 : m0; } double tu = u - hw * len; if (Sq(tu / 2.6) + Sq(dy / 2.2) < 1) { e = 1; c = m0; } if (!curls) return; for (int i = 0; i < 3; i++) { double r = Min((3.6 - i * 0.7) * Min(1.3, hw / 15), room * 0.23), cu = hw * (0.24 + i * 0.25); foreach (int s in new[] { -1, 1 }) { double qx = u - cu, qy = dy - s * r, q1 = Sqrt(qx * qx + qy * qy); if (Abs(q1 - r) < Ln * 1.05 && !(qx > 0.3 * r && s * qy < 0.1 * r && s * qy > -0.8 * r) || Sq(qx - r * 0.72) + Sq(qy + s * r * 0.1) < Sq(Max(0.9, Px * 0.8)) && r > 2) { e = 1; c = m0; } } }
        }
        void Skin(double x, double y)
        {
            e = 0; thin = false; c = d0; double hw = w / n, u = n == 2 ? w / 2 - Abs(x) : x + w / 2, lx = n == 2 ? Abs(x) - w / 4 : x, bd = Min(Min(-O(x, y), y), hd - y); if (n == 2) bd = Min(bd, Abs(x)); double mid = hd / 2;
            switch (kind)
            {
                case 0: { double[] r = { 0.05, 0.36, 0.42, 0.76, 0.81, 0.95 }; for (int i = 0; i < 6; i += 2) if (y > r[i] * hd && y < r[i + 1] * hd) { double d = n == 1 ? Min(Abs(x) - 1.5, w / 2 - 3.2 - Abs(x)) : Min(u - 3.2, hw - 3.2 - u); Field(Min(Min(d, bd - 2.6), Min(y - r[i] * hd, r[i + 1] * hd - y))); } break; }
                case 1: { Planks(x, 4.4); double d = Box2(lx, y, -4.6, hd * 0.6, 4.6, hd * 0.6 + 9.2); if (d > 0) { if (d < Max(1.2, Px)) { e = 1; c = d2; } else { thin = true; double f = Max(3.2, 3.01 * Px); c = Px > 0.55 ? Near(lx) || Near(y - hd * 0.6 - 4.6) ? d2 : gl : Frac((lx + y) / f) < 1.42 * Px / f || Frac((lx - y + 90) / f) < 1.42 * Px / f ? m0 : gl; if (Px > 0.55 && c == d2) { thin = false; e = -1; } } } Strap(u, y, hw, hd * 0.16, 0.76, false); Strap(u, y, hw, hd * 0.88, 0.76, false); break; }
                case 2: { Planks(x, 3.6); if (bd < 1.6) { c = d2; e = 0; } int ns = Clamp(I(hd / 13), 2, 5); for (int i = 0; i < ns; i++) Strap(u, y, hw, hd * (i + 0.5) / ns, 0.8, true, hd / ns); double nu = Frac(u / 5) * 5 - 2.5, nv = Frac(y / 5) * 5 - 2.5; if (e == 0 && c != d2 && Px < 0.9 && nu * nu + nv * nv < 0.5) c = m0; break; }
                case 3: { double[] r = { 0.05, 0.30, 0.35, 0.94 }; for (int i = 0; i < 4; i += 2) { double d = Min(Min(u - 2.8, hw - 2.8 - u), Min(Min(y - r[i] * hd, r[i + 1] * hd - y), bd - 2.4)); if (d <= 0) continue; double cy = (r[i] + r[i + 1]) / 2 * hd, ph = (r[i + 1] - r[i]) / 2 * hd, pw = hw / 2 - 2.8, ax = Abs(u - hw / 2), ay = Abs(y - cy); c = d0; e = 0; if (d < Max(0.8, Px)) { c = gold; e = 1; } else if (d < 2.2) { c = d1; e = -1; } double corner = Sqrt(Sq(pw - ax - 2.4) + Sq(ph - ay - 2.4)); if (d > 1.2 && Abs(corner - 2.6) < Ln && pw > 4) { c = gold; e = 0; } double ox = u - hw / 2, oy = y - cy, an = Atan2(oy, ox), q1 = Sqrt(ox * ox + oy * oy), rr = Min(pw, ph) * 0.52; if (q1 < rr * (0.78 + 0.22 * Cos(an * 6))) { c = q1 < rr * 0.34 ? gold1 : Frac(an / PI * 6) < 0.5 ? gold : gold1; e = 1; } if (i == 2 && ax < Ln * 1.2 && ay > rr && ay < ph * 0.66) { c = gold; e = 0; } if (i == 2 && Sq(ax - 1.8) + Sq(ay - ph * 0.52) < 2.2) { c = gold; e = 0; } } break; }
                case 4: { Planks(x, 5); double rail = Min(Abs(y - mid), 99); double half = (hd - 3) / 2, sy = y > mid ? y - mid : y; double d1x = Abs(lx * half / (hw / 2) - (sy - half / 2) * 1.0 * 2 * 0.5 * 2) / Sqrt(1 + Sq(half / (hw / 2))); double d2x = Abs(lx * half / (hw / 2) + (sy - half / 2) * 2) / Sqrt(1 + Sq(half / (hw / 2))); if (Min(d1x, d2x) < Max(0.9, 0.8 * Px)) { e = 1; c = wh; } if (bd < Max(1.8, Px) || rail < Max(1, Px)) { e = 1; c = wh; } break; }
                case 5: { Planks(x, 4.2); double f = Max(9, 6 * Px), v = Frac((y + 2) / f) * f; if (v < Max(2, 2 * Px)) { e = 1; c = Frac(u / Max(4, 3 * Px)) < 1.05 * Px / Max(4, 3 * Px) + 0.05 && Abs(v - 1) < Ln ? m1 : m0; } if (bd < 1.8) { e = 1; c = m0; } break; }
                case 6: { if (bd < 2) { c = d2; break; } double f = Max(5, 4 * Px), nx = Frac((u - 2) / f) * f - f / 2, ny = Frac((y - 2) / f) * f - f / 2, q1 = nx * nx + ny * ny; if (q1 < Sq(Max(1.5, 1.02 * Px))) { c = q1 < 0.5 ? gold1 : gold; e = q1 < 0.8 ? 2 : 1; } break; }
                case 7:
                    { if (bd < 2.4) break; double vy = y / hd, edge = 0.30 * hd + 5 * Sin(u / hw * PI * 0.9); if (y < edge) { double d = Min(bd - 2.4, edge - y); if (d < Max(1, Px)) { c = d2; e = -1; } else if (Near(Sqrt(Sq(u - hw * 0.5) + Sq(y - edge + hd * 0.17)) - hw * 0.28) || Near(u - hw * 0.5 - 2.4 * Sin(y * 0.4))) { c = d1; e = 1; } break; } if (y < edge + Max(1.8, Px)) break; thin = true; double sx = u - hw * 0.5 - 2.6 * Sin(vy * 7.5), top1 = hd * 0.80; c = (int)Floor((y + 4 * Sin(u * 0.4)) / 7) % 2 == 0 ? g.C(0xe9e2b8) : g.C(0xd9dfb6); double fy = y - top1, q1 = Sqrt(sx * sx + fy * fy), an = Atan2(fy, sx); if (q1 < 4.6 * (0.72 + 0.28 * Abs(Cos(an * 2.5)))) { c = q1 < 1.4 ? gold1 : Frac(an / PI * 2.5) < 0.5 ? red : g.C(0xd0605a); break; } if (y < top1) { if (Near(sx)) { c = grn; thin = false; e = -1; break; } foreach (double lv in new[] { 0.44, 0.58, 0.68 }) { int s = lv == 0.58 ? -1 : 1; double lx1 = (sx * s - 2.6) / 3.0, ly1 = (y - lv * hd - (sx * s) * 0.9) / 1.5; if (lx1 * lx1 + ly1 * ly1 < 1) { c = lv == 0.58 ? grn1 : grn; } } } if (Near(Abs(u - hw / 2) - hw * 0.36 - 1.4 * Sin(vy * 9)) || Near(q1 - 6.4)) { c = d2; thin = false; e = -1; } break; }
                case 8: { double q1 = Sqrt(x * x + Sq(y - cyc)), an = Atan2(y - cyc, x) / (2 * PI), f = q1 / R; if (f > 0.9) { c = d2; e = 0; } else if (f > 0.7) { c = d0; e = 1; double t = Frac(an * 12) - 0.5; if (Sq(t * 2 * PI * R * 0.8 / 12) + Sq(q1 - R * 0.8) < Sq(Max(1.3, Px))) { c = m0; e = 2; } } else if (f > 0.63) { c = d1; e = 2; } else if (f > 0.24) { c = d2; e = 0; double t = Abs(Frac(an * 8) - 0.5) * 2 * PI * q1 / 8; if (t < Max(1.5, 1.01 * Px)) { c = d1; e = 1; } } else { c = d0; e = 1; } break; }
                case 9: { Planks(x, 4.4); double d = Box2(lx, y, -Min(5, hw * 0.32), hd * 0.62, Min(5, hw * 0.32), hd * 0.62 + 8); foreach (double v in new[] { 0.12, 0.5, 0.92 }) if (Abs(y - v * hd) < Max(1.5, Px)) { e = 1; c = Frac(u / 4) < 0.26 ? m1 : m0; } if (d > -1.6) { if (d < 0.2) { e = 1; c = m0; } else { double f = Max(3, 3.01 * Px); thin = true; c = Frac((lx + 60) / f) < 1.05 * Px / f || Near(y - hd * 0.62 - 4) ? m0 : (byte)0; } } if (bd < 1.4) { e = 1; c = m0; } break; }
                case 10: { double low = hd * 0.2; if (bd < Max(1.6, Px) || Abs(y - low) < Max(0.9, 0.6 * Px)) { c = d0; break; } thin = true; if (y < low) { c = d1; break; } double fx = (hw - 3.2) / Max(1, Round((hw - 3.2) / Max(5.4, 4 * Px))), fy = Max(5.2, 4 * Px); c = Frac((u - 1.6) / fx) < 1.02 * Px / fx || Frac((y - low) / fy) < 1.02 * Px / fy ? d2 : wh; break; }
                case 11: { if (bd < 1.6) { c = gold; e = 1; break; } if (bd < 2.8) break; double an = Atan2(y - hd * 0.16, Abs(x) + 0.01) / PI * 2, q1 = Sqrt(x * x + Sq(y - hd * 0.16)); if (y > hd * 0.16 && Frac(an * 7 + 0.18) < 0.36 && q1 > w * 0.16) { c = q1 > hd * 0.62 && Frac(q1 / 6) < 0.5 ? gold1 : gold; e = 1; } else if (y > hd * 0.16 && Abs(q1 - w * 0.16) < 1.2) { c = gold1; e = 1; } else if (y < hd * 0.13 && Frac((y + Abs(Frac(x / 6) - 0.5) * 6) / 3.4) < 0.4) c = gold; break; }
                case 12: { double low = hd * 0.24; if (bd < 2.2 || Abs(y - low) < 1.4) break; if (y < low) { Field(Min(bd - 2.2, low - 1.4 - y)); break; } double fx = (hw - 4.4) / 2, fy = (hd - low - 3.6) / 4; if (Frac((u - 2.2) / fx + 0.5 * Px / fx) < 1.02 * Px / fx || Frac((y - low - 1.4) / fy + 0.5 * Px / fy) < 1.02 * Px / fy) { e = -1; break; } thin = true; c = Frac((u + y) / 13) < 0.3 ? gl1 : gl; break; }
                case 13: { Planks(x, 5); double q1 = Sqrt(x * x + Sq(y - cyc)); if (form == 3 ? q1 > R - 2.2 : bd < 2.2) { c = d1; e = 0; } foreach (double v in new[] { 0.3, 0.7 }) Strap(u - 1.4, y, hw, hd * v, 0.7, false); break; }
                case 14: { double y0 = h * 0.30, y1 = h * 0.70 + 3.4 * Sq(u / hw) * Sign(0.5) + 2 * Sin(u / hw * PI), d = Min(Min(y - y0 + 2 * Sin(u / hw * PI), y1 - y), Min(u - 0.4, hw - u - 0.3)); if (d < 0) { c = 0; break; } if (d < 2 || Abs(y - h * 0.5) < 1) break; double f = Max(2.4, 2.01 * Px); e = Frac(y / f) < 0.5 ? -1 : 0; c = Frac(y / f) < 0.5 ? d2 : d1; break; }
                case 15:
                    { double tp = hd * 0.80 + 0.20 * hd * Pow(Max(0, u / hw), 1.6) - 3; c = 0; double f = Max(3.4, 3.01 * Px); bool bar = hw - u > 2.2 && Frac((u - 0.4) / f + 0.5 * Px / f) < 1.05 * Px / f || hw - u > 2.2 && Px < 0.6 && Frac((u - 0.4) / f + 0.5 * Px / f) < 0.32; double[] rl = { hd * 0.06, hd * 0.30, hd * 0.40 }; if (u < Max(1.6, Px) || hw - u < Max(0.8, Px)) { if (y < tp + 2) c = m0; } foreach (double v in rl) if (Abs(y - v) < Max(0.8, 0.6 * Px)) c = m0; if (Abs(y - tp) < Max(0.9, 0.62 * Px * (1 + 0.3 * u / hw))) c = m0; if (c == 0 && y < tp + 3.6 && y > hd * 0.40 && bar) c = y > tp + 1 ? gold : m0; if (c == 0 && y < rl[1] && y > rl[0]) { double cell = (hw - 2.9) / Max(1, Round((hw - 2.9) / (rl[1] - rl[0]))), cu = (Frac((u - 1.6) / cell) - 0.5) * cell, cv = y - (rl[0] + rl[1]) / 2, q1 = Sqrt(cu * cu + cv * cv), r1 = Min(cell, rl[1] - rl[0]) / 2; if (Abs(q1 - r1 + 0.6) < Ln * 1.1 || Abs(Abs(cu) - Abs(cv)) < Ln * 1.45 && q1 < r1 || q1 < 1.3) c = q1 < 1.3 ? gold : m0; } if (c == 0 && y > rl[1] && y < rl[2]) { double cell = Max(4.6, 4 * Px), cu = (Frac((u - 1.6) / cell) - 0.5) * cell, cv = y - (rl[1] + rl[2]) / 2; double q1 = Sqrt(cu * cu + cv * cv); if (Abs(q1 - Min(cell, rl[2] - rl[1]) * 0.44) < Ln) c = m0; } break; }
                case 16: { double q1 = Min(-O(x, y), y); if (q1 < 2) { c = d2; e = 0; break; } bool line = Abs(q1 - 4.2) < Ln || Abs(q1 - 9) < Ln; double ax = Abs(x), v = y - hd * 0.54; double star = Max(Max(ax, Abs(v)), (ax + Abs(v)) / 1.4142); if (Abs(star - w * 0.2) < Ln * 1.1 || Abs(ax + Abs(v) - w * 0.13) < Ln * 1.2) line = true; if (ax < Ln * 0.9 && Abs(v) > w * 0.2 && q1 > 9) line = true; if (Abs(ax - Abs(v) * 0.5 + w * 0.02) < Ln && Abs(v) > w * 0.2 && q1 > 9) line = true; if (n == 2 && ax < 0.5 * Px + 0.05) { c = d2; e = -1; break; } if (line) { c = cyan; e = 0; } else { c = q1 < 9 && q1 > 4.2 ? d1 : d0; e = q1 < 9 && q1 > 4.2 ? 1 : 0; } break; }
                case 17: { if (bd < 1.8) { c = d2; e = 1; break; } double f = Max(9.6, 8 * Px), sx = (Frac(x / f + 0.5) - 0.5) * f, sy = (Frac((y - 2) / f) - 0.5) * f, s = Max(Max(Abs(sx), Abs(sy)), 0), s8 = Min(Max(Abs(sx), Abs(sy)), (Abs(sx) + Abs(sy)) / 1.4142); if (Abs(s8 - f * 0.30) < Ln) { c = d2; e = 1; } else if (sx * sx + sy * sy < Sq(Max(1.4, Px))) { c = gold; e = 1; } else if (s8 < f * 0.3) c = d1; else { double kx = f / 2 - Abs(sx), ky = f / 2 - Abs(sy); if (kx + ky < Max(1.4, Px)) { c = gold; e = 1; } else if (Near(kx) || Near(ky)) { c = d2; e = 0; } } break; }
                default: { if (bd < 2.4) { c = t0; e = 1; if (Abs(bd - 1.2) < Ln && Frac((y + u) / 5) < 0.5) c = gold; break; } double cy = Abs(y - mid) - hd * 0.25, d = Min(bd - 2.4, Abs(y - mid) - 1.2); if (d < 0) { c = t0; e = 1; break; } double f = Max(3.4, 3 * Px); int i = (int)Floor((y * (y > mid ? 1 : -1) + Abs(lx)) / f + 100); if (Frac((y * (y > mid ? 1 : -1) + Abs(lx)) / f + 100) < Max(0.2, 1.01 * Px / f)) { c = d2; e = -1; } else c = i % 2 == 0 ? d0 : d1; double q1 = Sqrt(lx * lx + cy * cy), an = Atan2(cy, lx), rr = Min(hw * 0.32, hd * 0.17); if (q1 < rr * (0.74 + 0.26 * Cos(an * 8))) { c = q1 < rr * 0.24 ? red : q1 < rr * 0.46 ? gold1 : Frac(an / PI * 4 + 0.25) < 0.5 ? gold : wh; e = 1; } break; }
            }
            if (e < 0 && T <= 2) e = 0; if (T + 2 * e < 1) e = 0;
        }
        // ---- handles and what else hangs on a leaf: u from the hinge, z out of the leaf ----
        void Vox(int i, int j, int z, byte col) { if (how == 1) { int i2 = (int)(i / 1.4142); q.Set(i2, j, z + i2, col); } else q.Set(i, j, z, col); }
        void Bq(double u0, double y0, double z0, double u1, double y1, double z1, byte col, bool back = true) { int i0 = I(u0 * k), j0 = I(y0 * k), k0 = I(z0 * k), i1 = Max(i0 + 1, I(u1 * k)), j1 = Max(j0 + 1, I(y1 * k)), k1 = Max(k0 + 1, I(z1 * k)); for (int i = i0; i < i1; i++) for (int j = j0; j < j1; j++) for (int z = k0; z < k1; z++) { Vox(i, j, -z - 1, col); if (back) Vox(i, j, T + z, col); } }
        void Dq(double u, double y, double r, double z0, double z1, byte col, bool back = true, double hole = 0) { r = Max(r, 0.8 * Px); int k0 = I(z0 * k), k1 = Max(k0 + 1, I(z1 * k)); for (int i = (int)Floor((u - r) * k); i <= (u + r) * k; i++) for (int j = (int)Floor((y - r) * k); j <= (y + r) * k; j++) { double d = Sqrt(Sq((i + 0.5) / k - u) + Sq((j + 0.5) / k - y)); if (d > r || d < hole) continue; for (int z = k0; z < k1; z++) { Vox(i, j, -z - 1, col); if (back) Vox(i, j, T + z, col); } } }
        void Extras(int s)
        {
            double hw = w / n, u = hw - (n == 2 ? 2.8 : 3.4), y = hd * 0.44; bool main = n == 1 || s > 0; switch (kind)
            {
                case 0: case 12: case 3: if (kind == 3) { Bq(u - 0.9, y - 3, 0, u + 0.9, y + 3, 0.8, gold); Dq(u, y + 1, 1.2, 0.8, 2.4, gold1); } else { Dq(u, y, 1.6, -2, 0.8, m0); Dq(u, y, 1.2, 0.8, 2.6, m1); } if (kind == 0 && main) { double cu = hw / 2; if (!a.On("wreath")) { Dq(cu, hd * 0.66, 2.2, -2, 1, m0, false); Dq(cu, hd * 0.66 - 2.4, 2.2, 1, 2, m1, false, 1.2); } Bq(cu - 3.4, hd * 0.385 - 0.9, -2, cu + 3.4, hd * 0.385 + 0.9, 0.8, m0, false); } break;
                case 1: case 2: case 9: case 13: if (kind == 13) { Dq(form == 3 ? w / 2 : u, form == 3 ? cyc : y, 2.4, 0, 0.8, m0); Dq(form == 3 ? w / 2 : u, form == 3 ? cyc : y, 1.7, 0.8, 3, m1); break; } Bq(u - 1.4, y - 2, 0, u + 1.4, y + 2.4, 0.9, m0); Dq(u, y - 1.6, 2.4, 0.9, 1.9, m1, true, 1.4); break;
                case 4: foreach (double v in new[] { 0.2, 0.8 }) Bq(0, hd * v - 1, 0, hw * 0.4, hd * v + 1, 1.6, m0, false); Bq(u - 0.6, y - 4, 1.2, u + 0.6, y + 4, 2.2, m0); Bq(u - 0.6, y - 4, 0, u + 0.6, y - 3, 1.2, m0); Bq(u - 0.6, y + 3, 0, u + 0.6, y + 4, 1.2, m0); break;
                case 5: Dq(u - 1.4, y, 2.6, 0, 1.4, m0); Dq(u - 1.4, y - 2.6, 2.8, 1.4, 2.4, m1, true, 1.7); break;
                case 6: Dq(u - 1.6, y + 1, 3.6, 0, 1.4, gold); Dq(u - 1.6, y + 1.6, 2.2, 1.4, 2.6, gold1); foreach (int f in new[] { -1, 1 }) Dq(u - 1.6 + f * 1.2, y + 2.6, 0.6, 2.6, 3.2, ink); Dq(u - 1.6, y - 1.4, 2.6, 1.6, 2.6, gold, true, 1.6); break;
                case 7: Bq(u - 0.7, y - 5, 0.8, u + 0.7, y + 3, 1.8, m0); Bq(u - 0.7, y - 5, 0, u + 0.7, y - 4, 1, m0); Bq(u - 0.7, y + 2, 0, u + 0.7, y + 3, 1, m0); break;
                case 8: { double cy = cyc, rw = w * 0.18; Dq(w / 2, cy, 2.6, -2, 5.6, m0); Dq(w / 2, cy, 1.4, 5.6, 6.4, m1, false); Dq(w / 2, cy, rw + 0.7, 3.4, 4.8, m0, false, rw - Max(0.9, 0.6 * Px)); for (int i = 0; i < 4; i++) { double t = i * PI / 2 + PI / 4; for (double r = 2; r < rw + 2.6; r += 0.4 * Px) Dq(w / 2 + Cos(t) * r, cy + Sin(t) * r, r > rw + 0.9 ? 1.2 : 0.7, 3.4, 4.6, r > rw + 0.9 ? red : m1, false); } Bq(-1.5, cy - w * 0.26, -1, 1.5, cy + w * 0.26, 3, m0, false); break; }
                case 10: Dq(u + 0.6, y, 1.3, 0, 0.4, ink); break; case 11: Bq(u, y - 9, 0.9, u + 1.2, y + 9, 2, gold1); foreach (int f in new[] { -1, 1 }) Bq(u, y + f * 8 - 0.6, 0, u + 1.2, y + f * 8 + 0.6, 1, gold1); break;
                case 15: if (main) { Bq(hw - 2.6, hd * 0.33, 0, hw, hd * 0.38, 0.8, gold); } break; case 16: break; case 17: Dq(u - 1, y, 2.0, 0, 1, m0); Dq(u - 1, y - 2, 2.2, 1, 2, m1, true, 1.2); break;
                case 18: Dq(u - 0.4, y, 1.8, 0, 1, m0); Dq(u - 0.4, y - 1.8, 2.0, 1, 2, m1, true, 1.1); break;
            }
            if (a.On("wreath") && kind != 14 && kind != 15 && kind != 8) { double cu = hw / 2, cy = Min(hd * 0.70, hd - hw * 0.42), r = Min(hw * 0.36, 7), z0 = kind == 5 || kind == 6 ? 1.4 : 0.6; for (int i = 0; i < 26; i++) { double t = i * PI / 13; Dq(cu + Cos(t) * r * 0.76, cy + Sin(t) * r * 0.76, r * (0.24 + 0.1 * Hash(i, 3, seed)), -2, z0 + 1.6 + (i % 2) * 0.6, i % 3 == 0 ? grn1 : grn, false); if (i % 4 == 1) Dq(cu + Cos(t) * r * 0.76, cy + Sin(t) * r * 0.76, 0.9, z0 + 2.0, z0 + 3.0, red, false); } foreach (int f in new[] { -1, 1 }) for (int i = 0; i < 4; i++) Bq(cu + (f > 0 ? i * 0.8 : -i * 0.8 - 0.8), cy - r * 0.86 - 0.5 - i * 0.4, z0 + 1.8, cu + (f > 0 ? i * 0.8 + 0.8 : -i * 0.8), cy - r * 0.86 + 0.5 + i * 0.4, z0 + 3, red, false); }
        }
        void Leaf(int s)
        {
            Pen m = s < 0 ? b : b.Mirror(); int lw = W / n, o = a["open"], jh = I(hd * k); how = o == 0 || o == 2 && s < 0 && n == 2 ? 0 : o == 1 ? 1 : 2; if (kind == 10) how = 0; if (kind == 10 && o > 0 && s > 0) return; bool slide = kind == 10 && n == 2; int zz = zd + (slide && s > 0 ? T + 1 : 0); q = how == 2 ? m.At(-W / 2 + (T + (kind == 8 ? 2 : 1)), 0, zz, 3) : m.At(-W / 2, 0, zz); int cols = how == 1 ? (int)Ceiling(lw / 1.4142) : lw;
            for (int i2 = 0; i2 < cols; i2++) { int i = how == 1 ? Min(lw - 1, (int)((i2 + 0.5) * 1.4142)) : i2; for (int j = 0; j < jh; j++) { double x = (-W / 2.0 + i + 0.5) / k, y = (j + 0.5) / k; if (O(x, y) > (how == 0 ? 0 : -0.4 * Px)) continue; Skin(s < 0 ? x : -x, y); if (c == 0) continue; int z0 = -e, z1 = T + e, sh = how == 1 ? i2 : 0; if (thin) { z0 = (T - 1) / 2; z1 = z0 + Max(1, T / 3); } if (how == 1) z1 += Max(1, I(T * 0.42)); q.Box(i2, j, z0 + sh, i2 + 1, j + 1, z1 + sh, c); } } Extras(s);
        }

        // ---- the fixed part above the leaves ----
        void Above()
        {
            if (hd >= h - 0.5) return; int zz = zd, y0 = I(hd * k); bool stone = top == 2; for (int i = -W / 2; i < W / 2; i++) for (int j = y0; j < H; j++)
                {
                    double x = (i + 0.5) / k, y = (j + 0.5) / k, ins = -O(x, y); if (ins < 0) continue; double v = y - hd, bd = Min(ins, v), q1 = Sqrt(x * x + v * v), an = Atan2(v, x) / PI, Rr = Max(w / 2, h - hd); int ee = 0; byte cc = t0; bool th = false; double fr = Max(1.8, Px); if (bd >= fr) switch (top)
                        {
                            case 1: { double seg = Frac(an * 6 + 0.5) - 0.5; if (q1 < Rr * 0.24) { cc = t1; ee = 1; } else if (Abs(seg) * PI * q1 / 6 < Ln * 1.05 || Abs(q1 - Rr * 0.62) < Ln) ee = 0; else { th = true; cc = gl; } break; }
                            case 2: { cc = s0; double sub = w / 4, ax = Abs(Abs(x) - sub), hs = (h - hd) * 0.42, r = sub - 0.9, arch = v < hs * 0.4 ? r - ax : r * 1.4 - Sqrt(Sq(ax + r * 0.4) + Sq(v - hs * 0.4)); double cy = (h - hd) * 0.60, rr = Min(w * 0.17, (h - hd) * 0.24), c1 = Sqrt(x * x + Sq(v - cy)), pa = Atan2(v - cy, x); double qf = rr * (0.80 + 0.2 * Cos(pa * 4)) - c1; if (arch > 0.3 && v < cy - rr * 0.6 || arch > 0.3 && Abs(x) > rr * 0.9) { th = true; int ci = ((int)Floor((x + 40) / 3.2) + (int)Floor(v / 3.2)) % 4; cc = Frac((x + 40) / 3.2) < 0.22 || Frac(v / 3.2) < 0.22 ? ink : ci == 0 ? red : ci == 1 ? blu : ci == 2 ? gold1 : gl; } else if (qf > 0) { th = true; cc = c1 < rr * 0.3 ? gold1 : Frac(pa / PI * 4 + 0.25) < 0.5 ? red : blu; } else ee = 0; break; }
                            case 3: { double seg = Frac(an * 9 + 0.5); if (q1 < Rr * 0.2) { cc = gold1; ee = 2; } else if (q1 < Rr * 0.92 * (0.9 + 0.1 * Abs(Sin(an * 9 * PI)))) { cc = seg < 0.26 ? t2 : seg < 0.5 ? gold : gold1; ee = seg < 0.26 ? -1 : 1; } else cc = t1; break; }
                            case 4: { double f = Max(6, 5 * Px); cc = t0; bool la = Frac((x + y) / f) < 1.42 * Px / f, lb = Frac((x - y + 90) / f) < 1.42 * Px / f; if (la && lb) cc = gold; else if (!la && !lb) cc = 0; ee = la && lb ? 0 : -1; break; }
                            default: { th = true; double seg = an * 9; cc = q1 < Rr * 0.22 ? gold1 : Abs(q1 - Rr * 0.22) < Ln * 1.6 ? ink : (int)Floor(seg) % 3 == 0 ? g.C(0xe9e2b8) : (int)Floor(seg) % 3 == 1 ? g.C(0xf0cf7a) : g.C(0xe6a868); if (Frac(seg) * PI * q1 / 9 < 1.02 * Px) { cc = ink; } if (q1 > Rr * 0.66 && Abs(Frac(seg / 1.5) - 0.5) * PI * q1 / 6 < 1.7) cc = red; break; }
                        }
                    if (cc == 0) continue; int z0 = zz - ee, z1 = zz + T + ee; if (th) { z0 = zz + (T - 1) / 2; z1 = z0 + Max(1, T / 3); } b.Box(i, j, z0, i + 1, j + 1, Max(z0 + 1, z1), cc);
                }
        }

        // ---- the surround: a column through the wall for every place, p sets how far it stands out ----
        void Wall(double mx, double y1, Func<double, double, double, byte> f, bool back = true) { int X = (int)Ceiling((w / 2 + mx) * k), Y = I(y1 * k); reach = Max(reach, X / k); crown = Max(crown, y1); for (int i = -X; i < X; i++) for (int j = 0; j < Y; j++) { double x = (i + 0.5) / k, y = (j + 0.5) / k, d = O(x, y); if (d <= 0) continue; p = 0; byte cc = f(x, y, d); if (cc != 0) b.Box(i, j, -p, i + 1, j + 1, DP + (back ? p : 0), cc); } }
        int V(double v) => Max(1, I(v * k));
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte cc) { int ax = I(x0 * k), ay = I(y0 * k), az = I(z0 * k); b.Box(ax, ay, az, Max(ax + 1, I(x1 * k)), Max(ay + 1, I(y1 * k)), Max(az + 1, I(z1 * k)), cc); }
        void Ro(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte cc, bool flat = false) => Rod(b, x0 * k, y0 * k, z0 * k, x1 * k, y1 * k, z1 * k, Max(0.9, r0 * k), Max(0.9, r1 * k), cc, flat);
        void Lt(double x, double z, double[] pr, byte cc, Func<double, double, byte> paint = null) { var o = (double[])pr.Clone(); for (int i = 0; i < o.Length; i++) o[i] = i % 2 == 1 ? Max(0.7, o[i] * k) : o[i] * k; Lathe(b, x * k, z * k, o, cc, 0, paint == null ? null : (y, t) => paint(y / k, t)); }
        double Dz => DP / k;
        double Ang(double x, double y) => form == 3 ? Atan2(y - cyc, x) / PI : Atan2(y - Min(sp, h - 0.1), x) / PI;
        byte Block(double x, double y, double bw, double bh) { bw = Max(bw, 4 * Px); bh = Max(bh, 3 * Px); int row = (int)Floor(y / bh); double fx = x / bw + (row & 1) * 0.5 + 100; if (Frac(y / bh) < 1.02 * Px / bh || Frac(fx) < 1.02 * Px / bw) return s2; return Hash((int)Floor(fx), row, seed) > 0.6 ? s1 : s0; }
        // blocks round the opening
        byte Quoins(double x, double y, double d, double len, bool key)
        {
            bool arch = form != 0 && form != 6 && (form == 3 || y > sp); if (!arch) { double bh = Max(6.4, 4 * Px); int row = (int)Floor(y / bh); if (y > h) { double sl = x / (1 + (y - h) * 0.035), bw = Max(5, 4 * Px); if (d > len || Abs(x) > w / 2 + len) return 0; if (key && Abs(sl) < 2.8) { p = V(2); return s1; } if (Frac(sl / bw + 0.5) < 1.02 * Px / bw) { p = 0; return s2; } p = V(1); return ((int)Floor(sl / bw + 100.5) & 1) == 0 ? s0 : s1; } if (d > (row % 2 == 0 ? len : len * 0.66)) return 0; if (Frac(y / bh) < 1.02 * Px / bh) { p = 0; return s2; } p = V(1); return row % 2 == 0 ? s0 : s1; }
            double t = Ang(x, y), nn = Max(5, I((w / 2 * PI) / 6.6) / 2 * 2 + 1), seg = t * nn; int id = (int)Floor(seg + 200); double q1 = w / 2 + d; if (key && Abs(t - 0.5) * PI * q1 < 2.6 + d * 0.14 && d < len + 2.6) { p = V(2.4); return s1; } if (d > (id % 2 == 0 ? len : len * 0.76)) return 0; if (Frac(seg) * PI * q1 / nn < 1.02 * Px) { p = 0; return s2; } p = V(1); return id % 2 == 0 ? s0 : s1;
        }
        void Pillar(double x, double z, double y0, double y1, double r, byte c0, byte c1, byte cap) { double len = y1 - y0; Bx(x - r * 1.45, y0, z - r * 1.45, x + r * 1.45, y0 + 2, z + r * 1.45, cap); Lt(x, z, new[] { y0 + 2, r * 1.4, y0 + 3.4, r * 1.3, y0 + 4, r, y0 + len * 0.4, r, y1 - 5.4, r * 0.86, y1 - 5, r * 1.05, y1 - 4.2, r * 0.9, y1 - 1.8, r * 1.35 }, c0, (y, t) => y < y0 + 4 || y > y1 - 5.4 ? cap : Frac(t / (2 * PI) * 10) < 0.36 ? c1 : c0); Bx(x - r * 1.5, y1 - 1.8, z - r * 1.5, x + r * 1.5, y1, z + r * 1.5, cap); }

        void Surround()
        {
            double hw = w / 2, dz = Dz; reach = hw; crown = h; switch (side)
            {
                case 2: Wall(6.4, h + (form == 0 ? 9 : 6), (x, y, d) => { if (form == 0 && y > h + 5) { double o = y > h + 7.4 ? 2 : y > h + 6.2 ? 1 : 0; p = V(2 + o); return Abs(x) < hw + 5 + o * 0.7 ? y > h + 7.4 ? t1 : t0 : (byte)0; } bool pl = y < 5; if (d > (pl ? 5.8 : 5)) return 0; p = pl ? V(2.6) : d > 3.8 ? V(2.4) : d < 1 ? V(0.8) : V(1.4); return pl ? t0 : d > 3.8 ? t1 : d > 1 && d < 1 + Px * 1.02 ? t2 : t0; }); break;
                case 3: Wall(10, form == 0 ? h + 9 : h + 12, (x, y, d) => Quoins(x, y, d, 8.4, true)); break;
                case 4: Columns(); break; case 5: Portal(); break;
                case 6: Wall(8, h + 8, (x, y, d) => { bool arch = form != 0 && form != 6 && (form == 3 || y > sp) || y > h; if (d > 7) return 0; p = V(0.8); double bh = Max(2.7, 3 * Px); if (arch) { double t = form == 0 || form == 6 ? x / 2.8 : Ang(x, y) * PI * (hw + 3.5) / 2.8; if (Frac(t + 200) < 0.36 * Px + 0.06 || Abs(d - 3.6) < 0.5 * Px) { p = 0; return mo; } return ((int)Floor(t + 200) + (d > 3.6 ? 1 : 0)) % 2 == 0 ? br0 : br1; } int row = (int)Floor(y / bh); if (d > (row / 2 % 2 == 0 ? 7 : 5)) return 0; if (Frac(y / bh) < 1.02 * Px / bh || Frac(d / 3.5 + row % 2 * 0.5) < 1.02 * Px / 3.5) { p = 0; return mo; } return Hash(row, (int)(d / 3.5) + (x > 0 ? 9 : 0), seed) > 0.5 ? br0 : br1; }); break;
                case 7: Timber(); break; case 8: Castle(); break; case 9: China(); break; case 10: Moor(); break; case 11: Terem(); break; case 12: Hill(); break; case 13: Pillars(); break;
                case 14: Wall(9.4, h + 18, (x, y, d) => { double ax = Abs(x), lim = y > h + 12 ? hw * 0.3 : y > h + 6 ? hw * 0.62 : hw + 9; if (y > h && ax > lim) return 0; double q1 = y > h ? Min(lim - ax + (y > h + 6 ? 0 : 3), 99) : 99; if (y <= h + 6 && d > 9) return 0; int step = y > h + 6 ? 3 : Min(3, (int)(d / 3) + 1); p = V(step * 0.9); if (y > h && Abs(Frac((ax + 1) / 5) - 0.5) < 0.16 && y < h + 16.6) { p += 1; return gold; } double m = d % 3; return m < Max(0.7, 1.01 * Px) ? gold : t0; }); foreach (int s in new[] { -1, 1 }) Bx(s * (hw + 4.5) - 5.6, 0, -4.4, s * (hw + 4.5) + 5.6, 4.4, dz + 2, t0); break;
                case 15: Dwarf(); break;
            }
        }
        void Columns()
        {
            double hw = w / 2, dz = Dz, cx = hw + 6.4, y1 = h + 4, yb = y1 + 9; Wall(11.6, y1 + 0.5, (x, y, d) => { double ax = Abs(x); if (d < 3.4) { p = V(d > 2.4 ? 1.4 : 0.8); return d > 2.4 ? t1 : t0; } if (form != 0 && y > h - 2 && ax < 2.8) { p = V(2.4); return t1; } return ax > hw + 10.4 ? (byte)0 : s0; }); foreach (int s in new[] { -1, 1 }) Pillar(s * cx, -3.4, 0, y1, 2.9, t0, t2, t1);
            Bx(-cx - 5, y1, -7.4, cx + 5, y1 + 3, dz, t0); Bx(-cx - 5.6, y1 + 3, -8, cx + 5.6, y1 + 3.8, dz, t1); Bx(-cx - 4.6, y1 + 3.8, -7, cx + 4.6, y1 + 6.6, dz, t0); for (double x = -cx - 4; x < cx + 3.6; x += Max(2.6, 2.01 * Px)) Bx(x, y1 + 6.6, -8, x + Max(1.3, Px), y1 + 7.8, -6, t0); Bx(-cx - 4.6, y1 + 6.6, -7, cx + 4.6, y1 + 7.8, dz, t2); Bx(-cx - 6.6, y1 + 7.8, -9, cx + 6.6, yb, dz, t1); double B = cx + 6.6, rise = B * 0.42; b.Fill(-B * k, yb * k, -9 * k, B * k, (yb + rise + 2) * k, DP, (x0, y0, z0) => { double x = x0 / k, v = y0 / k - yb, tp = (B - Abs(x)) * 0.42, z = z0 / k; if (v > tp + 1.2) return 0; if (v > tp - 1.6) return z > -9 ? t1 : 0; return z > -6.4 ? s0 : 0; }); double cy = yb + rise * 0.36; for (int i = 0; i < 2; i++) Rod(b, 0, cy * k, -6.4 * k, 0, cy * k, (-7.6 - i * 0.8) * k, (i == 0 ? 3.4 : 2.2) * k, (i == 0 ? 3.4 : 2.2) * k, i == 0 ? gold : gold1, true); foreach (double x in new[] { -B + 1.4, 0, B - 1.4 }) { double y = yb + (B - Abs(x)) * 0.42 + 0.8; Lt(x, -7, new[] { y, 1.6, y + 1.2, 1.0, y + 2, 1.7, y + 4, 2.0, y + 5.4, 1.2, y + 7, 0.6 }, gold); } reach = B; crown = yb + rise;
        }
        void Portal()
        {
            double hw = w / 2; bool arch = form == 1 || form == 2 || form == 4; double s = arch ? sp : h * 0.7; Wall(16, h + 26, (x, y, d) => { double ax = Abs(x), gb = h + 23 - ax * 1.18; int o = (int)(d / 3); if (d < 12) { double f = d % 3; p = V(1.0 + o * 1.5) - (f < 1.0 ? 1 : 0); if (Abs(y - s) < 1.7) { p += 1; return s1; } if (y < 3.4) { p += 1; return s2; } if (o == 1 && f > 1 && y > s && Frac(Ang(x, y) * 14) < 0.42) { p += 1; return gold; } return f < 1.0 ? s2 : o % 2 == 0 ? s0 : s1; } if (ax > hw + 12) { return 0; } if (y > gb || y < s) return 0; p = V(5.4); if (gb - y < 2.6) { p += 1; return s1; } double cy = h + 13.4, q1 = Sqrt(x * x + Sq(y - cy)), t = Atan2(y - cy, x); if (y > h + 6 && q1 < 4.4) { if (q1 < 3.4 * (0.75 + 0.25 * Cos(t * 3 - PI / 2))) { p -= 2; return blu; } p += q1 > 3.6 ? 1 : 0; return s1; } return s0; });
            foreach (int e1 in new[] { -1, 1 }) { double x = e1 * (hw + 12.6), top1 = h + 8; Bx(x - 2.6, 0, -6.6, x + 2.6, top1 * 0.5, Dz, s0); Bx(x - 3.2, 0, -7.4, x + 3.2, 4, Dz, s2); Bx(x - 3.2, top1 * 0.5, -7.2, x + 3.2, top1 * 0.5 + 1.6, Dz, s1); Bx(x - 2, top1 * 0.5 + 1.6, -5.8, x + 2, top1, Dz * 0.8, s0); Bx(x - 2.8, top1, -6.6, x + 2.8, top1 + 1.6, Dz * 0.8, s1); for (int i = 0; i < 12; i++) { double r = 2.2 * (1 - i / 12.0); Bx(x - r, top1 + 1.6 + i, -3.6 - r, x + r, top1 + 2.6 + i, -3.6 + r, i % 4 == 3 ? s1 : s0); } Ball(b, x * k, (top1 + 13.8) * k, -3.6 * k, 1.6 * k, 1.6 * k, 1.6 * k, gold); }
            for (double ax = 3; ax < hw + 11; ax += 4.4) foreach (int e1 in new[] { -1, 1 }) { double y = h + 23 - ax * 1.18; Ball(b, e1 * ax * k, (y + 0.8) * k, -4.6 * k, 1.4 * k, 1.5 * k, 1.6 * k, s1); } Lt(0, -4.6, new[] { h + 21, 1.4, h + 25, 1.1, h + 26, 2.6, h + 27.4, 2.6, h + 28, 1.2, h + 30, 1.8, h + 32, 0.6 }, gold); crown = h + 30; reach = hw + 15.8;
        }
        void Timber()
        {
            double hw = w / 2, dz = Dz; if (form != 0) { Wall(7, h + 7, (x, y, d) => { if (d > 6) return 0; bool arch = form == 3 || y > sp; double t = arch ? Ang(x, y) * 7 : y / 16; p = V(1.4); if (Frac(t + 100) * (arch ? hw * PI / 7 : 16) < Max(1, Px)) { p = V(1.4) - 1; return t2; } return d < 1 ? t2 : (int)Floor(t + 100) % 2 == 0 ? t0 : t1; }); }
            else { foreach (int s in new[] { -1, 1 }) { double x = s * (hw + 3.2); Bx(x - 3.2, 0, -2, x + 3.2, h, dz + 2, t0); Bx(x - 3.8, 0, -2.6, x + 3.8, 3.4, dz + 2.6, s0); Bx(x - 3.4, h * 0.3, -2.2, x + 3.4, h * 0.3 + 1.6, dz + 2.2, t2); for (int i = 0; i < 8; i++) { double q1 = 8 - i; if (kind != 10 && kind != 14) Bx(s > 0 ? hw - q1 : -hw, h - i - 1, dz * 0.1, s > 0 ? hw : -hw + q1, h - i, dz * 0.36, t1); } } Bx(-hw - 10, h, -2.8, hw + 10, h + 6.4, dz + 2.8, t1); Bx(-hw - 11, h + 6.4, -4, hw + 11, h + 8, dz + 4, t2); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 2; i++) Bx(s * (hw + 3.2) + (i == 0 ? -1.8 : 1), h + 2.4, -3.4, s * (hw + 3.2) + (i == 0 ? -0.8 : 2), h + 3.6, -2.8, t2); reach = hw + 11; crown = h + 8; if (kind == 14) { Bx(-hw * 0.9, h + 8, -1.4, hw * 0.9, h + 17, 1.4, t0); Bx(-hw * 0.9 - 1, h + 16, -2, hw * 0.9 + 1, h + 18, 2, t2); crown = h + 18; } }
        }
        void Castle()
        {
            double hw = w / 2, m = 15, y1 = h + 11, dz = Dz; Wall(m, y1, (x, y, d) => { byte q1 = Quoins(x, y, d, 7, true); if (q1 != 0) return q1; p = 0; double ax = Abs(x) - hw - 9.4; if (Abs(ax) < 0.9 && Abs(y - h * 0.62) < 6 || Abs(ax) < 2.2 && Abs(y - h * 0.62) < 0.9) return ink; return Block(x, y, 9, 5.4); }); double X = hw + m; for (double x = -X; x < X - 1; x += Max(5, 4 * Px)) { Bx(x + 0.8, y1 - 3.4, -1.4, x + 3.6, y1 - 1.6, dz + 1.4, s1); Bx(x + 0.8, y1 - 1.6, -2.8, x + 3.6, y1, dz + 2.8, s1); } b.Fill(-(X + 0.6) * k, y1 * k, -3.6 * k, (X + 0.6) * k, (y1 + 4) * k, (dz + 3.6) * k, (x, y, z) => Block(z < 0 || z > DP ? x / k : z / k, y / k, 9, 4)); double pw = 2 * (X + 0.6) / (2 * Max(2, I(X / 6.4)) + 1); for (double x = -X - 0.6; x < X; x += 2 * pw) foreach (double z in new[] { -3.6, dz + 0.8 }) { Bx(x, y1 + 4, z, x + pw, y1 + 10, z + 2.8, s0); Bx(x - 0.3, y1 + 10, z - 0.3, x + pw + 0.3, y1 + 11, z + 3.1, s1); } reach = X; crown = y1 + 11;
        }
        void Grate()
        {
            int o = a["open"]; double low = o == 0 ? h * 0.55 : h * 0.72; int z0 = Max(0, zd - V(4.4)), t = V(1.5); for (int i = -W / 2; i < W / 2; i++) for (int j = I(low * k) - V(3); j < H; j++) { double x = (i + 0.5) / k, y = (j + 0.5) / k; if (O(x, y) > 0) continue; double f = Max(5, 4 * Px), fx = Frac(x / f + 0.5) - 0.5; bool v = Abs(fx) * f < Max(0.9, 0.56 * Px), u = y > low && Frac((y - low) / f) * f < Max(1.7, Px); if (y < low && Abs(fx) * f > Max(0.56 * Px, 0.9 * (y - low + 3) / 3)) v = false; if (v || u) b.Box(i, j, z0, i + 1, j + 1, z0 + t, v && u ? m1 : m0); }
        }
        void China()
        {
            double hw = w / 2, dz = Dz; if (form == 3) { double X0 = hw + 8, Y0 = h + 6; Wall(8, Y0, (x, y, d) => { if (d < 2.6) { p = V(1); return Frac(Ang(x, y) * 12) < 0.05 ? s2 : g.C(0x8d9196); } if (y < 3.4) { p = V(0.8); return g.C(0x8d9196); } return s0; }); Tiles(X0 + 3, Y0, dz + 5, 6); reach = X0 + 3; crown = Y0 + 8; return; }
            double cx = hw + 3.4, y1 = h; foreach (int s in new[] { -1, 1 }) { Lt(s * cx, dz / 2, new[] { 0, 4.4, 2, 4.4, 3, 3.2, 3.4, 3.0, y1 + 9, 2.9 }, red, (y, t) => y < 3.2 ? s0 : y > y1 + 1 && y < y1 + 2.4 ? gold : red); Bx(s > 0 ? hw : -hw - 3, 0, dz * 0.3, s > 0 ? hw + 3 : -hw, y1, dz * 0.7, d2); } if (form != 0) Wall(3.4, h + 0.5, (x, y, d) => d2); b.Fill(-(cx + 5) * k, y1 * k, (dz / 2 - 2.4) * k, (cx + 5) * k, (y1 + 9) * k, (dz / 2 + 2.4) * k, (x0, y0, z0) => { double x = x0 / k, v = y0 / k - y1; if (v < 1 || v > 8) return gold; double f = Frac(x / 14 + 0.5), dd = Abs(f - 0.5) * 14 + Abs(v - 4.5); return dd < 1.4 ? gold : dd < 3.2 ? red : dd < 4.4 ? wh : (int)Floor(x / 14 + 100.5) % 2 == 0 ? grn : blu; }); for (double x = -cx; x <= cx + 0.1; x += 2 * cx / Max(2, I(2 * cx / 10))) for (int i = 0; i < 3; i++) Bx(x - 1.4 - i * 1.3, y1 + 9 + i * 1.7, dz / 2 - 2.4 - i * 2.0, x + 1.4 + i * 1.3, y1 + 10.7 + i * 1.7, dz / 2 + 2.4 + i * 2.0, i == 1 ? blu : grn); Bx(-cx - 3, y1 + 9, dz / 2 - 1.4, cx + 3, y1 + 26, dz / 2 + 1.4, red); Tiles(cx + 11, y1 + 14, 26, 15); reach = cx + 11; crown = y1 + 30;
        }
        // a tiled roof along the wall with raised corners
        void Tiles(double X, double y0, double wide, double rise)
        {
            byte r0 = g.C(0x3f7d62), r1 = g.C(0x4f9576), r2 = g.C(0x2f5e4a), y = gold; double mz = Dz / 2, hz = wide / 2; b.Fill(-X * k, (y0 - 1) * k, (mz - hz) * k, X * k, (y0 + rise + 8) * k, (mz + hz) * k, (x0, yy, z0) => { double x = x0 / k, v = yy / k - y0, z = Abs(z0 / k - mz), t = 1 - z / hz, up = 4.4 * Pow(Max(0, (Abs(x) - X * 0.62) / (X * 0.38)), 2) * (0.35 + 0.65 * z / hz) * Min(1, rise / 9), tp = rise * Pow(t, 1.35) + 1.4 + up; double th = 2.0 + 1.4 * Px + rise * 0.10 * t; if (v > tp) return 0; if (v < tp - th) return Abs(x) < X - 5 && Abs(x) > X - 6.6 && v > 0 && rise > 9 ? red : 0; if (Abs(x) > X - 1.8) return y; double f = Max(3.2, 3 * Px), q1 = Frac(x / f + 0.5); if (z > hz - 1.4) return q1 < 0.5 ? y : r2; return q1 < 0.42 ? r1 : v > tp - 1.1 * Px - 0.4 && q1 < 0.5 ? r0 : r2; }); Bx(-X + 2, y0 + rise + 0.6, mz - 1.2, X - 2, y0 + rise + 3.4, mz + 1.2, y); foreach (int s in new[] { -1, 1 }) { double[] pr = { s * (X - 6), y0 + rise + 1, s * (X - 1), y0 + rise + 1, s * (X + 0.4), y0 + rise + 7.4, s * (X - 3), y0 + rise + 5.8, s * (X - 4), y0 + rise + 3.4 }; for (int i = 0; i < pr.Length; i++) pr[i] *= k; if (rise > 9) Prism(b, 2, (mz - 1.2) * k, (mz + 1.2) * k, pr, y); }
        }
        void Moor()
        {
            double hw = w / 2, X = hw + 9, y1 = h + 10; byte t3 = g.C(0x2f8a86); Wall(9, y1, (x, y, d) => { double ax = Abs(x), ed = Min(X - ax, y1 - y); if (ed < 2) { p = V(1.6); return ed < Max(0.8, Px) ? t0 : gold; } if (d < 6 && (form != 0 && y > sp - 1 || form == 3)) { p = V(0.8); double t = Ang(x, y) * 17; return d < 1.2 ? t0 : (int)Floor(t + 100) % 2 == 0 ? red : wh; } if (d < 2) { p = V(0.8); return t0; } double f = Max(9, 8 * Px), sx = (Frac(x / f + 0.5) - 0.5) * f, sy = (Frac(y / f) - 0.5) * f, s8 = Min(Max(Abs(sx), Abs(sy)), (Abs(sx) + Abs(sy)) / 1.4142); if (Abs(s8 - f * 0.34) < Ln) return wh; if (s8 < f * 0.13) return gold; if (s8 < f * 0.34) return blu; double kx = f / 2 - Abs(sx), ky = f / 2 - Abs(sy); return kx + ky < f * 0.2 ? gold : t3; }); double st = Max(5.4, 5 * Px); int nn = Max(3, I(2 * X / st) / 2 * 2 + 1); st = 2 * X / nn; for (int i = 0; i < nn; i += 2) for (int j = 0; j < 3; j++) Bx(-X + i * st + j * st * 0.16, y1 + j * 1.9, 0, -X + (i + 1) * st - j * st * 0.16, y1 + (j + 1) * 1.9, Dz, t0); reach = X; crown = y1 + 6;
        }
        void Terem()
        {
            double hw = w / 2, dz = Dz, y1 = h + 3; Wall(3, y1, (x, y, d) => { p = V(0.8); return d < 1.2 ? red : t0; }); foreach (int s in new[] { -1, 1 }) { double x = s * (hw + 5); Bx(x - 3.4, 0, -4.6, x + 3.4, 5, dz, red); Bx(x - 2.4, 1, -5, x + 2.4, 4, -4.6, gold); double[] pr = { 5, 2.2, 7, 2.8, 8, 1.6, h * 0.3, 3.4, h * 0.36, 1.7, h * 0.40, 3.0, h * 0.44, 1.7, h * 0.72, 3.4, h - 4, 1.6, h - 2, 2.8, y1, 2.4 }; Lt(x, -1.2, pr, t0, (y, t) => { double f = Frac(t / (2 * PI) * 5 + y / 9); return Abs(y - h * 0.40) < 1.6 || y > h - 3.4 || y < 7.4 ? gold : f < 0.22 ? red : f < 0.44 ? grn : wh; }); Bx(x - 2.6, 5, 0, x + 2.6, y1, dz, red); } double X = hw + 9.4; Bx(-X, y1, -5.4, X, y1 + 2, dz, t0); b.Fill(-X * k, (y1 + 2) * k, -4.4 * k, X * k, (y1 + 7) * k, DP, (x0, y0, z0) => { double x = x0 / k, v = y0 / k - y1 - 2, f = Abs(Frac(x / 7 + 0.5) - 0.5) * 7; return Sq(f) + Sq(v - 2.5) < 2.4 ? gold : Abs(f + Abs(v - 2.5) - 3.2) < Ln * 1.2 ? wh : grn; }); Bx(-X - 1, y1 + 7, -6, X + 1, y1 + 9, dz, red); double yk = y1 + 9, r0 = X * 0.92, ht = X * 1.02; b.Fill(-r0 * 1.05 * k, yk * k, -5 * k, r0 * 1.05 * k, (yk + ht + 2) * k, DP, (x0, y0, z0) => { double x = x0 / k, v = (y0 / k - yk) / ht, z = z0 / k; if (v > 1) return 0; double half = r0 * (v < 0.42 ? 1.0 + 0.05 * Sin(v / 0.42 * PI) : v < 0.80 ? Sqrt(Max(0, 1 - Sq((v - 0.42) / 0.52))) * 0.98 + 0.02 : 0.68 * Pow((1 - v) / 0.2, 1.5) * 0.9 + 0.04); double d = half - Abs(x); if (d < 0) return 0; if (d < 2.4 || v * ht < 1) return z > -5 ? d < Max(1, Px) ? gold : red : 0; if (z < -3) return 0; double q1 = Sqrt(x * x + Sq(v * ht)), an = Atan2(v * ht, x) / PI; if (q1 < r0 * 0.24) return gold1; if (q1 < r0 * 0.64) return Frac(an * 9) < 0.5 ? gold : t0; return d < 3.4 ? wh : Frac(an * 7 + 0.5) < 0.3 && q1 < r0 * 0.84 ? red : grn; }); Lt(0, -1, new[] { yk + ht - 1.4, 1.2, yk + ht + 1.4, 2.2, yk + ht + 3.4, 1.0, yk + ht + 6, 0.6 }, gold); reach = X + 1; crown = yk + ht;
        }
        void Hill()
        {
            double hw = w / 2, X = hw + 15, y1 = h + 13; byte so = g.C(0x6b4d33), gr0 = g.C(0x5b8f3f), gr1 = g.C(0x6fa64c), gr2 = g.C(0x4a7834); Wall(15, y1, (x, y, d) => { double edge = y1 * Sqrt(Max(0, 1 - Sq(x / (X * 1.04)))) * (0.94 + 0.08 * Noise(x * 0.12 + 40, 3, seed)); if (d < 3.6) { p = V(2); double t = Ang(x, y) * 9; return Frac(t + 100) < 0.04 + 0.2 * Px / 3 ? t2 : d < 1 ? t2 : (int)Floor(t + 100) % 2 == 0 ? t0 : t1; } if (d < 7.6) { double t = Ang(x, y) * PI * (hw + 5.6) / 5.4 + 100, rr = 3.0 + 0.9 * Hash((int)Floor(t), 5, seed); if (Frac(t) > 0.12 && d < 3.6 + rr) { p = V(0.8 + 1.0 * Hash((int)Floor(t), 9, seed)); return Hash((int)Floor(t), 2, seed) > 0.5 ? s0 : s1; } return y > edge ? (byte)0 : so; } if (y > edge) return 0; double q1 = Noise(x * 0.22 + 30, y * 0.22 + 30, seed); p = V(1.6 * q1); return edge - y < 3 || q1 > 0.42 ? q1 > 0.62 ? gr1 : gr0 : gr2; }); for (int i = 0; i < 26; i++) { double t = (0.06 + 0.88 * Hash(i, 1, seed)) * PI, r = hw + 8.6 + 5 * Hash(i, 2, seed), x = Cos(t) * r, y = cyc + Sin(t) * r; if (form != 3) y = Hash(i, 4, seed) * h; if (form != 3) x = (i % 2 == 0 ? 1 : -1) * (hw + 9 + 4 * Hash(i, 2, seed)); if (O(x, y) < 8 || y < 1) continue; byte cc = new[] { wh, gold1, red, g.C(0xd98ab0), g.C(0x8a6fc0) }[i % 5]; int zf = 0; while (zf > -V(3) && b.Get(I(x * k), I(y * k), zf - 1) != 0) zf--; if (b.Get(I(x * k), I(y * k), zf) == 0) continue; int s = Max(1, I(0.8 * k)); b.Box(I(x * k) - s, I(y * k), zf - 1, I(x * k) + s, I(y * k) + s, zf, cc); b.Box(I(x * k) - (s + 1) / 2, I(y * k) - s, zf - 1, I(x * k) + s / 2 + (s > 1 ? 0 : 1) * 0 + 0, I(y * k) + 2 * s, zf, cc); } reach = X; crown = y1;
        }
        void Pillars()
        {
            double hw = w / 2, dz = Dz, cx = hw + 5.4, hp = h * 0.80; foreach (int s in new[] { -1, 1 }) { double x = s * cx; b.Fill((x - 5.4) * k, 0, (dz / 2 - 5.4) * k, (x + 5.4) * k, hp * k, (dz / 2 + 5.4) * k, (x0, y0, z0) => { double xx = x0 / k - x, y = y0 / k, z = z0 / k - dz / 2; if (y < 5 || y > hp - 3) return y < 1 || y > hp - 1.4 || y > 4 && y < 5 ? s1 : s0; double o = Max(Abs(xx), Abs(z)); if (o > 4.8) return 0; bool xs = Abs(z) > Abs(xx); double al = xs ? xx : z, bh = Max(2.7, 3 * Px); int row = (int)Floor(y / bh); bool st = a["stone"] != 0 && a["stone"] != 4; if (Abs(al) > 3.2 && row / 3 % 2 == 0) return Frac(y / bh / 3) < 0.36 * Px / 2 ? s2 : g.C(0xd6cfc0); if (st) return Block(al, y, 5, 5); return Frac(y / bh) < 1.02 * Px / bh || Frac(al / 4.6 + row % 2 * 0.5 + 9) < 1.02 * Px / 4.6 ? mo : Hash(row, (int)Floor(al / 4.6 + row % 2 * 0.5 + 9), seed) > 0.5 ? br0 : br1; }); byte lp = g.C(0xd6cfc0); Bx(x - 6.6, hp, dz / 2 - 6.6, x + 6.6, hp + 1.6, dz / 2 + 6.6, lp); Bx(x - 5.4, hp + 1.6, dz / 2 - 5.4, x + 5.4, hp + 3, dz / 2 + 5.4, lp); if (a.On("lamps")) Lantern(x, hp + 3, dz / 2, true); else { Lt(x, dz / 2, new[] { hp + 3, 2.6, hp + 4, 1.4, hp + 5, 1.4 }, lp); Ball(b, x * k, (hp + 8.4) * k, DP / 2.0, 4 * k, 4 * k, 4 * k, lp); } } if (!string.IsNullOrWhiteSpace(a.Text("text"))) { double px = 0, py = 0, x1 = hw + 2, rise = Max(9, h * 1.02 - hp + 3); for (int i = 0; i <= 24; i++) { double t = i / 12.0 - 1, x = t * x1, y = hp + 2 + rise * (1 - t * t); if (i > 0) { Ro(px, py, dz / 2, x, y, dz / 2, 0.9, 0.9, m0); Ro(px, py - 3, dz / 2, x, y - 3, dz / 2, 0.7, 0.7, m0); if (i % 2 == 0) Ro(x, y - 3, dz / 2, x, y, dz / 2, 0.7, 0.7, m0); } px = x; py = y; } arch0 = hp + 2 + rise - 5; } reach = hw + 12; crown = hp + 14;
        }
        void Dwarf()
        {
            double hw = w / 2, dz = Dz; byte rn = cyan; Wall(14, h + 18, (x, y, d) => { double ax = Abs(x), tp = h + 17 - Max(0, ax - hw * 0.34) * 0.62, sd = hw + 12 - y * 0.03; if (ax > sd || y > tp) return 0; double ed = Min(sd - ax, (tp - y) * 0.85); if (d < 2.4) { p = V(1); return s1; } if (ed < 2.6) { p = V(3.2); return s1; } if (ed < 3.6) { p = V(1); return s2; } if (y > h + 3 && ax < 9) { double v = y - h - 9; double q1 = Max(ax, Abs(v) * 1.3); if (q1 < 7) { p = V(2.4); bool ham = ax < 1 && v < 1.6 && v > -4.6 || Abs(v - 2.4) < 1.6 && ax < 3.8; return ham ? gold : q1 > 6 ? gold : s2; } } p = V(1.8); return s0; }); double y0 = h * 0.1, step = Max(8.4, 8 * Px); int i = 0; for (double y = y0; y < h * 0.9; y += step, i++) foreach (int s in new[] { -1, 1 }) { var rows = Signs[(i * 3 + (s > 0 ? 5 : 0) + seed) % Signs.Length].Split(','); double x = s * (hw + 5.6), u = Max(1, Floor(k)); for (int r = 0; r < rows.Length; r++) for (int j = 0; j < rows[r].Length; j++) if (rows[r][j] == '#') { int px = I(x * k) + (int)((rows[r].Length / 2.0 - j - 1) * u), py = I(y * k) + (int)((rows.Length - r - 1) * u); int zf = -V(5); while (zf < 1 && b.Get(px, py, zf) == 0) zf++; if (zf < 1) b.Box(px, py, zf, px + (int)u, py + (int)u, zf + 1, rn); } } foreach (int s in new[] { -1, 1 }) { Bx(s * (hw + 7.4) - 7.4, 0, -6, s * (hw + 7.4) + 7.4, 4, dz, s1); Bx(s * (hw + 7.4) - 6.4, 4, -5, s * (hw + 7.4) + 6.4, 5.6, dz, s2); } reach = hw + 14.8; crown = h + 17;
        }
        void Lantern(double x, double y, double z, bool stand)
        {
            if (stand) { Bx(x - 2.6, y, z - 2.6, x + 2.6, y + 1, z + 2.6, ink); Bx(x - 2, y + 1, z - 2, x + 2, y + 7, z + 2, lamp); foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) Bx(i > 0 ? x + 2 - Max(0.7, Px) : x - 2, y + 1, j > 0 ? z + 2 - Max(0.7, Px) : z - 2, i > 0 ? x + 2 : x - 2 + Max(0.7, Px), y + 7, j > 0 ? z + 2 : z - 2 + Max(0.7, Px), ink); Bx(x - 3, y + 7, z - 3, x + 3, y + 8, z + 3, ink); Bx(x - 1.8, y + 8, z - 1.8, x + 1.8, y + 9.4, z + 1.8, ink); Bx(x - 0.6, y + 9.4, z - 0.6, x + 0.6, y + 11, z + 0.6, gold); return; }
            Bx(x - 0.6, y + 2, z - 4.6, x + 0.6, y + 3.2, z + 0.4, ink); Bx(x - 1.4, y - 1, z - 0.8, x + 1.4, y + 4, z + 0.2, ink); double q1 = z - 4.4; Bx(x - 0.5, y + 1, q1 - 0.5, x + 0.5, y + 2, q1 + 0.5, ink); Bx(x - 2.2, y, q1 - 2.2, x + 2.2, y + 1, q1 + 2.2, ink); Bx(x - 1.7, y - 5, q1 - 1.7, x + 1.7, y, q1 + 1.7, lamp); Bx(x - 2.2, y - 6, q1 - 2.2, x + 2.2, y - 5, q1 + 2.2, ink);
        }
        void Lamps()
        {
            if (!a.On("lamps") || side == 13 || side == 1) return; foreach (int s in new[] { -1, 1 }) { double x = side == 9 && form != 3 ? w / 2 + 3.4 : side == 12 ? w / 2 + 5 : reach > w / 2 + 12 ? w / 2 + (side == 8 ? 4 : 6.4) : (w / 2 + reach) / 2, y = Min(h * 0.68, sp + 4); int zf = -V(16), px = I(s * x * k), py = I((y + 2) * k); while (zf < DP && b.Get(px, py, zf) == 0 && b.Get(px - 1, py, zf) == 0) zf++; if (zf >= DP) continue; Lantern(s * x, y, zf / k, false); }
        }
        void Board()
        {
            string text = a.Text("text"); if (string.IsNullOrWhiteSpace(text)) return; var lines = Layout(text, Max(26, W * 1.25), Max(1, (int)(k * 1.1)), out int z); if (lines.Count == 0) return; int bw = 0, bh = 0; foreach (var l in lines) { bw = Max(bw, l[0].Length * z); bh += (l.Length + 1) * z; } bh -= z; int m = Max(2, I(1.6 * k)), X = (bw + 2 * m + 1) / 2, y0 = I((h + (side == 4 ? 4.2 : side == 9 ? 1 : side == 13 ? arch0 - h : 1.6)) * k), y1 = y0 + bh + 2 * m; int zf = -V(18); while (zf < DP) { bool hit = false; for (int i = -X; i < X && !hit; i += 1) for (int j = y0; j < y1 && !hit; j += 1) if (b.Get(i, j, zf) != 0) hit = true; if (hit) break; zf++; } if (zf >= DP) zf = zd; b.Box(-X, y0, zf - 2, X, y1, Max(zf + 1, Min(DP, zf + V(6))), gold); b.Box(-X + 1, y0 + 1, zf - 2, X - 1, y1 - 1, zf - 1, ink); int yy = y1 - m; foreach (var l in lines) { int lw = l[0].Length * z; for (int r = 0; r < l.Length; r++) for (int i = 0; i < l[r].Length; i++) if (l[r][i] == '#') b.Box(lw / 2 - i * z - z, yy - (r + 1) * z, zf - 2, lw / 2 - i * z, yy - r * z, zf - 1, gold1); yy -= (l.Length + 1) * z; }
        }
        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((long)((W + 20 * k) * (H + 16 * k) * DP * 0.45)); Surround(); Above(); if (kind == 5) Grate(); if (n == 2) Leaf(-1); Leaf(n == 2 ? 1 : -1); Lamps(); Board(); int N = a["steps"]; if (N > 0) { double X = Max(reach, w / 2 + 2), rise = lift / k / N; double zb = -Max(3, side == 4 ? 9.6 : side == 5 || side == 15 ? 8 : side == 9 && form != 3 ? 6 : 5); byte q0 = side == 13 ? g.C(0x9a978f) : s0, q1 = side == 13 ? g.C(0xaaa79f) : s1; b.Box(-I((X + 1) * k), -lift, I(zb * k), I((X + 1) * k), 0, DP + V(3), q0); b.Box(-I((X + 1) * k), -Max(1, I(0.7 * k)), I(zb * k), I((X + 1) * k), 0, DP + V(3), q1); for (int i = 0; i < N - 1 + 1; i++) { int y1 = lift - (i + 1) * (lift / N); if (y1 <= 0) break; double grow = (i + 1) * 3.4, sx = Min(X + 1, w / 2 + 6) + grow * 0.5; b.Box(-I(sx * k), -lift, I((zb - grow) * k), I(sx * k), y1 - lift, I(zb * k), q0); b.Box(-I(sx * k), y1 - lift - Max(1, I(0.7 * k)), I((zb - grow) * k), I(sx * k), y1 - lift, I(zb * k), q1); } }
            Crumbs(g.S, 5); Join(g.S, 1); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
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
    /// <summary>Flat outline { a0, b0, a1, b1, ... } pulled along an axis from one place to another: axis 0 (z, y), 1 (x, z), 2 (x, y).</summary>
    static void Prism(Pen g, int axis, double from, double to, double[] p, byte c)
    {
        double a0 = double.MaxValue, a1 = double.MinValue, b0 = a0, b1 = a1;
        for (int i = 0; i < p.Length; i += 2) { a0 = Min(a0, p[i]); a1 = Max(a1, p[i]); b0 = Min(b0, p[i + 1]); b1 = Max(b1, p[i + 1]); }
        bool In(double a, double b)
        {
            bool o = false;
            for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
                if (p[i + 1] > b != p[j + 1] > b && a < (p[j] - p[i]) * (b - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) o = !o;
            return o;
        }
        if (axis == 0) g.Fill(from, b0, a0, to, b1, a1, (x, y, z) => In(z, y) ? c : 0);
        else if (axis == 1) g.Fill(a0, from, b0, a1, to, b1, (x, y, z) => In(x, z) ? c : 0);
        else g.Fill(a0, b0, from, a1, b1, to, (x, y, z) => In(x, y) ? c : 0);
    }
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
    }
    /// <summary>Soft random hills between 0 and 1, about one hill per unit.</summary>
    static double Noise(double x, double y, int seed)
    {
        int i = (int)Floor(x), j = (int)Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
        double a = Hash(i, j, seed), b = Hash(i + 1, j, seed), c = Hash(i, j + 1, seed), d = Hash(i + 1, j + 1, seed);
        return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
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
    // Small letters 5 high: the letter, its width and its five rows, the dots of a row as one digit 0..V.
    const string TinyFont = "A325755 B365656 C334443 D365556 E374647 F374644 G334553 H355755 I111111 J311152 K355655 L344447 M5HRLHH N49DB99 O325552 P365644 Q469967 R365655 S334216 T372222 U355557 V355552 W5HHLLA X355255 Y355222 Z371247 "
        + "0375557 1326227 2361247 3361216 4355711 5374616 6334652 7371222 8325252 9325316 .100001 ,200012 !111101 ?361202 -300700 '111000 :101010 +302720 &44A4A5 (212221 )221112 "
        + "А325755 Б374656 В365656 Г374444 Д566AVH Е374647 Ё374647 Ж5LELLL З361216 И499BD9 Й499BD9 К355655 Л437999 М5HRLHH Н355755 О325552 П375555 Р365644 С334443 Т372222 У355316 Ф5ELLE4 Х355255 Ц4999F1 Ч355711 Ш5LLLLV Щ5LLLLV Ъ466232 Ы5HHTLT Ь344656 Э361316 Ю5INLNI"
        + " Я335355 %351245 ";
    /// <summary>One line of small text as five rows of '#'.</summary>
    static string[] TinyLetters(string text)
    {
        var rows = new string[5];
        foreach (char ch in (text ?? "").ToUpperInvariant())
        {
            string bits = ch == ' ' ? "200000" : null;
            foreach (string s in TinyFont.Split(' ')) if (bits == null && s.Length > 6 && s[0] == ch) bits = s.Substring(1);
            if (bits == null) continue;
            int w = bits[0] - '0';
            for (int r = 0; r < 5; r++)
            {
                int v = "0123456789ABCDEFGHIJKLMNOPQRSTUV".IndexOf(bits[1 + r]);
                if (rows[r]?.Length > 0) rows[r] += ".";
                for (int b = w - 1; b >= 0; b--) rows[r] += (v >> b & 1) != 0 ? '#' : '.';
            }
        }
        for (int r = 0; r < 5; r++) rows[r] = rows[r] ?? "";
        return rows;
    }
    /// <summary>Lines of text (a slash begins a new one) in the largest letters that fit the width, cut off when even the small ones do not.</summary>
    static List<string[]> Layout(string text, double width, int most, out int size)
    {
        var parts = (text ?? "").Split('/', '\n'); size = 1;
        foreach (bool small in new[] { false, true })
        {
            var all = new List<string[]>(); int wide = 1;
            var lines = new List<string>();
            foreach (var s in parts)
            {
                string now = "";
                if (small) foreach (var word in s.Trim().Split(' ')) { string next = now.Length == 0 ? word : now + " " + word; if (now.Length > 0 && TinyLetters(next)[0].Length > width) { lines.Add(now); next = word; } now = next; }
                lines.Add(small ? now : s.Trim());
            }
            foreach (var s in lines)
            {
                var line = s; var rows = small ? TinyLetters(line) : Letters(line);
                while (small && rows[0].Length > width && line.Length > 1) { line = line.Substring(0, line.Length - 1); rows = TinyLetters(line); }
                wide = Max(wide, rows[0].Length); all.Add(rows);
            }
            if (wide > width && !small) continue;
            size = Clamp((int)(width / wide), 1, most); return all;
        }
        return new List<string[]>();
    }
    // ---- signs ----
    static readonly string[] Signs = { "#.#,##.,#.#,##.,#..", ".#.,#.#,#.#,#.#,#.#", "#..,##.,#.#,##.,#..", "##.,#.#,##.,#.#,#.#", "..#,.#.,#..,.#.,..#", "#.#,#.#,.#.,#.#,#.#", "##.,#.#,##.,#..,#..", "#.#,###,#.#,###,#.#", ".#.,.##,##.,.#.,.#.", ".#.,###,#.#,.#.,.#.", "#..,##.,.##,..#,..#", "#.#,###,###,#.#,#.#", ".#.,#.#,.#.,#.#,#.#", "###,#..,##.,#..,###" };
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
