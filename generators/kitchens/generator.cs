using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class KitchenGenerator : IShapeGenerator
{
    public string Name => "Kitchen";
    public string DisplayName => Lang.L("Kitchens", "Кухни");
    public string Description => Lang.L(
        "A fitted kitchen in one piece: straight, corner, U-shaped or with an island. Six styles from a rustic one with a hearth to a modern one, stoves (range, hearth, gas, Russian stove), sinks, refrigerators, wall cabinets or shelves with dishes, tiles, a window and kitchen things. Drawn to the scale of the game: 16 voxels are one block.",
        "Кухонный гарнитур целиком: прямой, угловой, буквой П или с островом. Шесть стилей от деревенского с очагом до современного, плиты (чугунная, очаг, газовая, русская печь), мойки, холодильники, шкафчики или полки с посудой, плитка, окно и утварь. В масштабе игры: 16 вокселей — один блок.");

    static readonly string[] Styles = { "Country|Country|Кантри", "Classic|Classic|Классика", "Rustic|Rustic|Деревенский", "Provence|Provence|Прованс", "Modern|Modern|Современный", "Loft|Loft|Лофт" };
    static readonly string[] Doors = { "Auto|Auto|Авто", "Cream|Cream|Кремовый", "White|White|Белый", "Sage|Sage green|Шалфей", "Blue|Dusty blue|Пыльно-голубой", "Navy|Navy|Тёмно-синий", "Grey|Grey|Серый", "Oak|Oak|Дуб", "Walnut|Walnut|Орех", "Red|Red|Красный", "Black|Black|Чёрный" };
    static readonly int[] DoorRgb = { 0xe9dcb8, 0xeeebe3, 0x9db08a, 0x8fb0c2, 0x33486b, 0x8d9296, 0xb08350, 0x6d4830, 0x9c3530, 0x35343a };
    static readonly string[] Tops = { "Auto|Auto|Авто", "Oak|Oak|Дуб", "Marble|White marble|Белый мрамор", "Granite|Black granite|Чёрный гранит", "Green|Green marble|Зелёный мрамор", "Slate|Slate|Сланец", "Clay|Terracotta|Терракота" };
    static readonly int[] TopRgb = { 0xa97b48, 0xe4e2dd, 0x3a3a40, 0x4f7d62, 0x6b7078, 0xb8714a };
    static readonly string[] Tiles = { "Auto|Auto|Авто", "None|None|Нет", "White|White tiles|Белая плитка", "Delft|Blue painted tiles|Синяя роспись", "Green|Green tiles|Зелёная плитка", "Brick|Brick|Кирпич", "Stone|Stone|Камень", "Planks|Planks|Доски" };

    public ShapeParameter[] Parameters => new[] {
        Menu("style", "Style", "Стиль", Styles), Menu("layout", "Layout", "Планировка", new[] { "Straight|Straight|Прямая", "Left|Corner left|Угловая слева", "Right|Corner right|Угловая справа", "U|U-shaped|Буквой П", "Island|Straight, island|Прямая и остров", "CornerIsland|Corner, island|Угловая и остров" }), Slider("length", "Length, voxels", "Длина, вокс.", 80, 32, 320), Slider("side", "Side length, voxels", "Длина боковой части, вокс.", 48, 24, 240), Slider("counter", "Height of the counter", "Высота столешницы", 15, 11, 20),
        Menu("door", "Doors", "Дверцы", Doors), Menu("top", "Counter", "Столешница", Tops), Menu("tiles", "Backsplash", "Фартук", Tiles), Menu("stove", "Stove", "Плита", new[] { "Auto|Auto|Авто", "Range|Cast-iron range|Чугунная плита", "Hearth|Hearth|Очаг", "Gas|Cooker with oven|Плита с духовкой", "Russian|Russian stove|Русская печь", "None|None|Нет" }), Menu("sink", "Sink", "Мойка", new[] { "Auto|Auto|Авто", "Farm|Farmhouse|Фермерская", "Copper|Copper|Медная", "Steel|Steel|Стальная", "None|None|Нет" }), Menu("cold", "Cold store", "Холодильник", new[] { "Auto|Auto|Авто", "Retro|Retro refrigerator|Ретрохолодильник", "Icebox|Wooden icebox|Деревянный ледник", "Steel|Steel refrigerator|Стальной холодильник", "Pantry|Tall cupboard|Высокий шкаф", "None|None|Нет" }), Menu("upper", "Above", "Сверху", new[] { "Auto|Auto|Авто", "Cabinets|Cabinets|Шкафчики", "Glass|Glass cabinets|Шкафчики со стеклом", "Shelves|Shelves|Полки", "None|Nothing|Ничего" }),
        Check("window", "Window over the sink", "Окно над мойкой", true), Check("wall", "Wall behind", "Стена сзади", true), Slider("things", "Kitchen things", "Утварь", 7, 0, 10), Slider("seed", "Variant", "Вариант", 1, 1, 99) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Room(new Args(p, Parameters)).Build();

    sealed class Room
    {
        readonly Args a; readonly Pen g = new Pen(); readonly int style, H, D = 16, seed, L, S, stove, sink, cold, upper, tile, layout; readonly byte d0, d1, d2, t0, t1, body, dark, iron, iron1, brass, steel, steel1, steel2, white, glass, plaster, plaster1, fire, fire1, coal, copper, copper1, clay, green, green1, red, bread, water, oak, oak1, oak2; int roll; readonly int upY, upTop; readonly bool wall; readonly List<(int x, int w, Pen p)> windows = new List<(int, int, Pen)>();
        public Room(Args a)
        {
            this.a = a; style = a["style"]; H = a["counter"]; seed = a["seed"]; L = a["length"]; S = a["side"]; layout = a["layout"]; wall = a.On("wall"); int c = a["door"]; if (c == 0) c = new[] { 1, 2, 7, 4, 6, 8 }[style]; int rgb = DoorRgb[c - 1]; d0 = g.C(rgb); d1 = g.C(Tint(rgb, c == 10 ? 1.4 : 0.90)); d2 = g.C(Tint(rgb, c == 10 ? 0.7 : 0.74)); int t = a["top"]; if (t == 0) t = new[] { 4, 2, 1, 1, 3, 1 }[style]; rgb = TopRgb[t - 1]; t0 = g.C(rgb); t1 = g.C(Tint(rgb, t == 3 ? 1.35 : t == 2 ? 0.90 : 1.12)); body = d1; dark = g.C(0x3b2f2a); iron = g.C(0x35363c); iron1 = g.C(0x4d4f57); brass = g.C(0xcfa14a); steel = g.C(0xb9bec5); steel1 = g.C(0xd7dbe0); steel2 = g.C(0x8c9199); white = g.C(0xf3f0e8); glass = g.C(0xb8d9e2); plaster = g.C(0xe6dfd0); plaster1 = g.C(0xdad2c0); fire = g.C(0xff9a2e); fire1 = g.C(0xffd34d); coal = g.C(0x1e1c1f); copper = g.C(0xc27a4a); copper1 = g.C(0xdb9a68); clay = g.C(0xb5643e); green = g.C(0x5f8a45); green1 = g.C(0x7fae58); red = g.C(0xb23a30); bread = g.C(0xc88a45); water = g.C(0x6fb3cf); oak = g.C(0x9a6d3f); oak1 = g.C(0xad7f4d); oak2 = g.C(0x7c5530);
            stove = a["stove"]; if (stove == 0) stove = new[] { 1, 1, 2, 1, 3, 3 }[style]; sink = a["sink"]; if (sink == 0) sink = new[] { 1, 1, 2, 1, 3, 3 }[style]; cold = a["cold"]; if (cold == 0) cold = new[] { 2, 4, 5, 1, 3, 3 }[style]; upper = a["upper"]; if (upper == 0) upper = new[] { 1, 2, 3, 3, 1, 3 }[style]; tile = a["tiles"]; if (tile == 0) tile = new[] { 2, 2, 6, 3, 2, 5 }[style]; upY = H + 12; upTop = upY + 17; roll = seed * 7919;
        }
        int Next(int n) { roll++; return (int)(Hash(roll, 17, seed) * n) % Max(1, n); }
        void Round(Pen p, double cx, double cz, double[] prof, byte c, Func<double, double, byte> paint = null) => Lathe(p, cx, cz, prof, c, 0, paint);

        // ---- fronts ----
        void Door(Pen p, int x0, int y0, int x1, int y1, int z, bool left)
        {
            int w = x1 - x0, h = y1 - y0; if (w < 3 || h < 3) { p.Box(x0, y0, z, x1, y1, z + 1, d0); return; }
            for (int x = x0; x < x1; x++) for (int y = y0; y < y1; y++) { int e = Min(Min(x - x0, x1 - 1 - x), Min(y - y0, y1 - 1 - y)); byte c = d0; int dz = 0; switch (style) { case 0: if (e >= 2) { c = d1; dz = 1; } if (e == 0 && w > 7 && h > 6) { int cx = Min(x - x0, x1 - 1 - x), cy = Min(y - y0, y1 - 1 - y); if (cx + cy < 3 && cx < 3 && cy < 3) c = iron1; } break; case 1: if (e == 2) { c = d2; dz = 1; } else if (e > 2) c = d0; break; case 2: { int k = (x - x0) / 3; c = k % 2 == 0 ? d0 : d1; if (h > 6 && (y == y0 + 2 || y == y1 - 3) && (left ? x - x0 : x1 - 1 - x) < w * 2 / 3) c = iron; break; } case 3: if (e >= 2) { c = (x - x0) % 2 == 0 ? d1 : d0; dz = 1; } break; case 4: if (y == y1 - 1) c = steel2; break; default: if (e == 0) c = iron; else c = (x - x0) % 4 == 0 ? d1 : d0; break; } p.Set(x, y, z + dz, c); if (dz == 0) p.Set(x, y, z + 1, body); }
            int kx = left ? x1 - 2 : x0 + 1, ky = y0 + h * 2 / 3; if (style == 4) return; if (style == 5) { p.Box(kx, y0 + h / 2 - 1, z - 1, kx + 1, y0 + h / 2 + 3, z, iron1); return; } p.Set(kx, ky, z - 1, style == 2 ? iron : style == 3 ? white : brass);
        }
        void Drawer(Pen p, int x0, int y0, int x1, int y1, int z) { int w = x1 - x0; for (int x = x0; x < x1; x++) for (int y = y0; y < y1; y++) { bool e = x == x0 || x == x1 - 1 || y == y0 || y == y1 - 1; p.Set(x, y, z, style == 5 && e ? iron : style == 4 && y == y1 - 1 ? steel2 : style == 2 ? d1 : e || y1 - y0 < 4 ? d0 : style == 1 ? d0 : d1); p.Set(x, y, z + 1, body); } if (style == 4) return; int m = (x0 + x1) / 2, yy = (y0 + y1) / 2; p.Box(m - 1, yy, z - 1, m + 1 + w % 2, yy + 1, z, style == 2 || style == 5 ? iron : style == 3 ? white : brass); }
        void Counter(Pen p, int x0, int x1, int z0, int z1) { for (int x = x0; x < x1; x++) for (int z = z0; z < z1; z++) for (int y = H - 2; y < H; y++) { p.Where(x, z, out int wx, out int wz); bool vein = a["top"] is 1 || t0 == g.C(TopRgb[0]) ? ((wz + 400) / 4) % 2 == 0 : Noise(wx / 5.0 + 60, wz / 5.0 + 60, seed) > 0.66; p.Set(x, y, z, vein ? t1 : t0); } }
        void Plinth(Pen p, int x0, int x1) { p.Box(x0, 0, 2, x1, 2, D, style == 2 ? oak2 : style == 4 || style == 5 ? iron : d2); p.Box(x0, 2, 1, x1, H - 2, D, body); }
        void Base(Pen p, int x, int w, int kind)
        {
            Plinth(p, x, x + w); Counter(p, x, x + w, -1, D); int y1 = H - 2; int inner = w - 1; if (kind == 0) { int n = 3, h = (y1 - 2) / n; for (int i = 0; i < n; i++) Drawer(p, x + 1, 2 + i * h, x + w, i == n - 1 ? y1 - 1 : 2 + (i + 1) * h - 1 + (h > 3 ? 0 : 1), 0); return; }
            if (kind == 2) { p.Box(x + 1, 3, 0, x + w, y1 - 1, D - 2, 0); p.Box(x, 2, 0, x + 1, y1, D, d0); p.Box(x + w - 1, 2, 0, x + w, y1, D, d0); p.Box(x, 2, 0, x + w, 3, D - 1, d0); int mid = 2 + (y1 - 2) / 2; p.Box(x, mid, 1, x + w, mid + 1, D - 1, d0); for (int i = 0; x + 3 + i * 5 < x + w - 2; i++) { Thing(p, x + 3 + i * 5, 3, 5, 1 + Next(4), mid - 4); if (y1 - mid > 4) Thing(p, x + 3 + i * 5, mid + 1, 5, Next(4), y1 - mid - 2); } p.Box(x, y1 - 1, 0, x + w, y1, 1, d0); return; }
            if (kind == 3) { for (int cx = x + 1; cx < x + w - 1; cx++) for (int y = 2; y < y1 - 1; y++) { p.Set(cx, y, (cx % 3 == 0) ? 1 : 0, cx % 3 == 0 ? d2 : ((cx + y) / 3) % 3 == 0 ? red : white); if (cx % 3 != 0) p.Set(cx, y, 1, white); } p.Box(x, y1 - 1, -0, x + w, y1, 1, brass); return; }
            int dy = y1; if (H >= 13) { Drawer(p, x + 1, y1 - 4, x + w, y1 - 1, 0); dy = y1 - 4; } bool two = inner >= 12; if (two) { Door(p, x + 1, 2, x + 1 + inner / 2, dy - (dy == y1 ? 1 : 1), 0, true); Door(p, x + 1 + inner / 2 + (inner % 2 == 0 ? 0 : 1) , 2, x + w, dy - 1, 0, false); } else Door(p, x + 1, 2, x + w, dy - 1, 0, Next(2) == 0);
        }
        void Splash(Pen p, int x0, int x1, int y1)
        {
            if (tile == 1) return; int z = D - 1; byte b0 = g.C(tile == 5 ? 0xa3523f : tile == 6 ? 0x9a958b : tile == 4 ? 0x7fa88f : tile == 7 ? 0xa97b48 : 0xf0eee8), b1 = g.C(tile == 5 ? 0xb4634c : tile == 6 ? 0xaca79c : tile == 4 ? 0x93bba2 : tile == 7 ? 0xb98a55 : 0xe2dfd6), j = g.C(tile == 5 ? 0xd2c4b0 : tile == 6 ? 0x7a756c : tile == 4 ? 0xdfe7df : 0xc9c5ba), bl = g.C(0x3f66a0);
            for (int x = x0; x < x1; x++) for (int y = H; y < y1; y++) { int v = y - H; byte c; if (tile == 7) c = (v / 4) % 2 == 0 ? b0 : b1; else if (tile == 2 || tile == 4) { bool jo = v % 4 == 3 || (x + (v / 4 % 2) * 4 + 800) % 8 == 7; c = jo ? j : ((x + 800 + v / 4 % 2 * 4) / 8 * 5 + v / 4 * 3) % 4 == 0 ? b1 : b0; } else if (tile == 3) { int m = (x + 800) % 6, n = v % 6; int k = (x + 800) / 6 + v / 6; c = m == 5 || n == 5 ? j : k % 2 == 0 ? (m == 2 || n == 2) && m != n ? bl : m == 2 ? fire1 : b0 : m + n == 4 || m == n ? bl : b0; } else { int row = v / 4; int s = tile == 6 ? 9 : 8; bool jo = v % 4 == 3 || (x + row % 2 * (s / 2) + 900) % s == s - 1; c = jo ? j : Hash((x + row % 2 * (s / 2) + 900) / s, row, seed) > 0.6 ? b1 : b0; } p.Set(x, y, z, c); }
        }

        // ---- above the counter ----
        void Above(Pen p, int x, int w)
        {
            if (upper == 4) return; int z0 = D - 8; if (upper == 3) { for (int k = 0; k < 2; k++) { int y = upY + k * 9 - 1; p.Box(x, y, z0 + 1, x + w, y + 1, D, style == 5 ? oak : style == 2 ? oak1 : d0); if (style != 5) p.Box(x, y - 1, z0 + 1, x + w, y, z0 + 2, style == 2 ? oak2 : d2); else { p.Box(x, y - 1, z0 + 1, x + 1, y + 1, D, iron); p.Box(x + w - 1, y - 1, z0 + 1, x + w, y + 1, D, iron); } if (style != 5) for (int i = 0; i < 4; i++) { p.Box(x + 1, y - 1 - i, D - 5 + i, x + 2, y - i, D, style == 2 ? oak2 : d2); } if (a["things"] > 0) Dishes(p, x + 1, y + 1, w - 2, D - 5, k); } if (style != 3) Hanging(p, x + 2, upY - 2, w - 3, z0 + 3); return; }
            p.Box(x, upY, z0 + 1, x + w, upTop, D, body); if (upper == 2 && style != 2) { p.Box(x + 1, upY + 1, z0 + 1, x + w - 1, upTop - 1, D - 1, 0); p.Box(x + 1, upY + 1, D - 2, x + w - 1, upTop - 1, D - 1, d1); int mid = upY + 8; p.Box(x + 1, mid, z0 + 2, x + w - 1, mid + 1, D - 1, d1); if (a["things"] > 0) { Dishes(p, x + 1, upY + 1, w - 2, D - 5, 0); Dishes(p, x + 1, mid + 1, w - 2, D - 5, 1); } int n = w >= 14 ? 2 : 1; for (int i = 0; i < n; i++) { int a0 = x + i * w / n, a1 = x + (i + 1) * w / n; for (int px = a0; px < a1; px++) for (int y = upY; y < upTop; y++) { int e = Min(Min(px - a0, a1 - 1 - px), Min(y - upY, upTop - 1 - y)); if (e < 1 || e == 1 && y > upTop - 3) p.Set(px, y, z0, d0); else if (px == (a0 + a1) / 2 || y == mid) p.Set(px, y, z0, d1); } p.Set(i == 0 && n == 2 ? a1 - 1 : a0, upY + 5, z0 - 1, brass); } }
            else { int n = w >= 14 ? 2 : 1; for (int i = 0; i < n; i++) Door(p, x + i * w / n + (i == 0 ? 0 : 0), upY, x + (i + 1) * w / n - (style == 4 ? 0 : 0), upTop, z0, i == 0); }
            if (style != 4) { p.Box(x, upTop, z0 - 1, x + w, upTop + 1, D, d0); p.Box(x, upTop + 1, z0 - 2, x + w, upTop + 2, D, style == 1 ? brass : d1); } if (style == 1) p.Box(x, upTop + 2, z0 - 2, x + w, upTop + 3, D, d0); p.Box(x, upY - 1, z0, x + w, upY, D, d2); if (style != 4) Hanging(p, x + 2, upY - 2, w - 3, z0 + 2);
        }
        void Dishes(Pen p, int x, int y, int w, int z, int row) { int at = x + 1; while (at + 4 <= x + w) { int k = (Next(6) + row * 2) % 6; if (Next(10) >= a["things"] + 2) { at += 5; continue; } byte c = new[] { white, water, clay, white, copper, green1 }[Next(6)]; if (k < 2) { for (int i = -3; i <= 3; i++) for (int j = -3; j <= 3; j++) if (i * i + j * j <= 10) p.Set(at + 3 + i, y + 3 + j, z + 3, i * i + j * j <= 3 ? white : i * i + j * j <= 6 ? white : k == 0 ? g.C(0x3f66a0) : c); at += 7; if (at > x + w) return; } else if (k == 2) { for (int i = 0; i < 4; i++) p.Box(at, y + i, z, at + 5, y + i + 1, z + 5, i % 2 == 0 ? white : g.C(0xdcd8cc)); p.Box(at, y, z, at + 1, y + 4, z + 1, 0); p.Box(at + 4, y, z, at + 5, y + 4, z + 1, 0); at += 6; } else if (k == 3) { for (int i = 0; i < 2 && at + 4 <= x + w; i++) { p.Box(at, y, z + 1, at + 3, y + 3, z + 4, c); p.Set(at + 1, y + 2, z + 2, dark); p.Set(at + 3, y + 1, z + 2, c); at += 5; } } else if (k == 4) { p.Box(at, y, z + 1, at + 4, y + 5, z + 5, c); p.Box(at, y + 5, z + 1, at + 4, y + 6, z + 5, oak2); p.Box(at + 1, y + 2, z, at + 3, y + 4, z + 1, white); at += 5; } else { p.Box(at + 1, y, z + 1, at + 4, y + 4, z + 4, c); p.Box(at + 2, y + 4, z + 2, at + 3, y + 7, z + 3, c); at += 5; } } }
        void Hanging(Pen p, int x, int y, int w, int z) { if (a["things"] < 3 || w < 8) return; p.Box(x, y, z, x + w - 1, y + 1, z + 1, style == 1 ? brass : iron); p.Set(x, y + 1, z, iron); p.Set(x + w - 2, y + 1, z, iron); for (int at = x + 1; at + 3 < x + w; at += 5) { int k = Next(6); if (Next(10) >= a["things"]) continue; int yy = y - 1; switch (k) { case 0: case 1: p.Box(at + 1, yy - 3, z, at + 2, yy + 1, z + 1, iron); for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) if (i * i + j * j <= 5) p.Set(at + 1 + i, yy - 5 + j, z, k == 0 ? iron1 : copper); break; case 2: p.Box(at + 1, yy - 5, z, at + 2, yy + 1, z + 1, steel2); p.Box(at, yy - 7, z, at + 3, yy - 5, z + 1, steel); break; case 3: p.Box(at + 1, yy - 1, z, at + 2, yy + 1, z + 1, oak1); p.Box(at, yy - 5, z, at + 3, yy - 1, z + 1, green); p.Box(at - 1, yy - 4, z, at + 4, yy - 3, z + 1, green1); break; case 4: p.Box(at + 1, yy - 7, z, at + 2, yy + 1, z + 1, oak1); for (int i = 0; i < 3; i++) p.Box(at, yy - 2 - i * 2, z, at + 3, yy - 1 - i * 2, z + 1, white); break; default: p.Box(at + 1, yy - 4, z, at + 2, yy + 1, z + 1, oak2); p.Box(at, yy - 7, z, at + 3, yy - 4, z + 1, oak1); break; } } }

        // ---- one thing that stands in 5 x 5 voxels, not higher than high ----
        void Thing(Pen p, int x, int y, int z, int kind, int high)
        {
            if (high < 2) return; switch (kind) { case 0: Round(p, x, z, new[] { y, 1.6, y + Min(3.0, high), 2.4, y + Min(4.0, high), 2.2 }, clay); break; case 1: p.Box(x - 1, y, z - 1, x + 1, y + Min(4, high), z + 1, glass); p.Box(x - 1, y + Min(4, high) - 1, z - 1, x + 1, y + Min(4, high), z + 1, oak2); p.Box(x - 1, y, z - 1, x + 1, y + Min(4, high) - 2, z + 1, Next(2) == 0 ? red : fire1); break; case 2: Round(p, x, z, new[] { y, 1.5, y + Min(3.0, high), 2.4 }, copper1); break; case 3: p.Box(x - 2, y, z - 2, x + 2, y + Min(3, high), z + 2, oak1); p.Box(x - 1, y + Min(3, high) - 1, z - 1, x + 1, y + Min(3, high) + (high > 3 ? 1 : 0), z + 1, Next(2) == 0 ? green1 : red); break; default: p.Box(x - 1, y, z - 1, x + 1, y + Min(5, high), z + 1, white); break; }
        }
        void OnCounter(Pen p, int x, int w)
        {
            int at = x + 1; while (at + 7 <= x + w) { if (Next(11) >= a["things"]) { at += 6; continue; } int z = 7, y = H; switch (Next(12)) {
                    case 0: p.Box(at, y, 3, at + 7, y + 1, 8, oak1); p.Box(at + 1, y + 1, 4, at + 5, y + 3, 7, bread); p.Box(at + 2, y + 3, 5, at + 4, y + 4, 6, bread); p.Box(at + 5, y + 1, 4, at + 6, y + 2, 7, steel1); break;
                    case 1: Round(p, at + 3, z, new[] { y, 1.6, y + 1.0, 2.2, y + 3.0, 3.2 }, white); foreach (var (i, k, c) in new[] { (-1, -1, red), (1, 0, green1), (0, 1, red), (-1, 1, fire1) }) p.Box(at + 2 + i, y + 2, z - 1 + k, at + 4 + i, y + 4, z + 1 + k, c); break;
                    case 2: for (int i = 0; i < 3; i++) { p.Box(at + i * 3, y, 10, at + i * 3 + 2, y + 5 - i, 12, i % 2 == 0 ? white : clay); p.Box(at + i * 3, y + 5 - i, 10, at + i * 3 + 2, y + 6 - i, 12, oak2); } break;
                    case 3: Kettle(p, at + 3, y, z); break;
                    case 4: p.Box(at + 1, y, 6, at + 6, y + 1, 11, white); p.Box(at + 2, y + 1, 7, at + 5, y + 3, 10, fire1); p.Box(at + 2, y + 1, 7, at + 3, y + 3, 8, 0); break;
                    case 5: p.Box(at + 2, y, 8, at + 4, y + 6, 10, green); p.Box(at + 2, y + 6, 8, at + 4, y + 8, 10, green); p.Box(at + 2, y + 2, 7, at + 4, y + 4, 8, white); p.Box(at + 5, y, 9, at + 7, y + 4, 11, red); break;
                    case 6: Round(p, at + 3, z, new[] { y, 1.8, y + 2.0, 2.2, y + 4.0, 2.6 }, steel2); p.Box(at + 4, y + 3, z, at + 5, y + 7, z + 1, oak1); break;
                    case 7: p.Box(at + 1, y, 8, at + 6, y + 4, 12, oak1); for (int i = 0; i < 4; i++) p.Set(at + 2 + i, y + 4, 9, i % 2 == 0 ? steel2 : dark); for (int i = 0; i < 4; i++) p.Box(at + 2 + i, y + 5, 9, at + 3 + i, y + 7, 10, dark); break;
                    case 8: p.Box(at + 2, y, 8, at + 5, y + 4, 11, clay); p.Box(at + 1, y + 4, 7, at + 6, y + 6, 12, green); p.Box(at + 2, y + 6, 8, at + 5, y + 8, 11, green1); break;
                    case 9: for (int i = 0; i < 4; i++) p.Box(at + 1, y + i, 5, at + 6, y + i + 1, 10, i % 2 == 0 ? white : g.C(0xdcd8cc)); break;
                    case 10: p.Box(at, y, 3, at + 7, y + 1, 9, oak); p.Box(at + 1, y + 1, 4, at + 3, y + 2, 8, green1); p.Box(at + 4, y + 1, 5, at + 5, y + 2, 7, red); p.Box(at + 5, y + 1, 5, at + 6, y + 2, 8, steel1); break;
                    default: p.Box(at + 2, y, 6, at + 5, y + 4, 9, d2); p.Box(at + 5, y + 1, 7, at + 6, y + 3, 8, d2); p.Set(at + 3, y + 3, 7, dark); break;
                } at += 8 + Next(3); }
        }
        void Kettle(Pen p, int x, int y, int z) { byte c = style == 3 ? water : style == 2 ? iron1 : copper; Round(p, x, z, new[] { y, 2.6, y + 2.0, 3.0, y + 4.0, 2.0 }, c); p.Set(x, y + 4, z, dark); p.Set(x - 1, y + 4, z, dark); p.Box(x - 5, y + 2, z, x - 2, y + 3, z + 1, c); p.Set(x - 5, y + 3, z, c); p.Box(x - 2, y + 6, z, x + 2, y + 7, z + 1, oak2); p.Box(x - 3, y + 3, z, x - 2, y + 6, z + 1, c); p.Box(x + 2, y + 3, z, x + 3, y + 6, z + 1, c); }
        void Pot(Pen p, int x, int y, int z, byte c, bool lid) { Round(p, x, z, new[] { y, 2.7, y + 4.0, 2.9 }, c); if (lid) { Round(p, x, z, new[] { y + 4.0, 2.9, y + 5.0, 1.6 }, steel2); p.Box(x - 1, y + 5, z, x + 1, y + 6, z + 1, dark); } else p.Box(x - 2, y + 3, z - 2, x + 2, y + 4, z + 2, clay); p.Set(x - 4, y + 3, z, c); p.Set(x + 3, y + 3, z, c); }

        // ---- sinks, stoves, cold stores ----
        void Sink(Pen p, int x, int w)
        {
            Base(p, x, w, style == 3 ? 3 : 1); byte c = sink == 1 ? white : sink == 2 ? copper : steel, c1 = sink == 1 ? g.C(0xdedad0) : sink == 2 ? copper1 : steel2; int x0 = x + 2, x1 = x + w - 2; int z0 = sink == 3 ? 2 : -2, z1 = D - 4, y0 = H - (sink == 3 ? 3 : 6); if (sink != 3) { p.Box(x0, y0, z0, x1, H + 1, z1, c); for (int i = x0 + 2; i < x1 - 2 && sink == 1; i++) p.Set(i, H - 3, z0 - 0, c1); } else p.Box(x0, H - 1, z0, x1, H, z1, c); p.Box(x0 + 1, y0 + 1, z0 + 1, x1 - 1, H + 1, z1 - 1, 0); p.Box(x0 + 1, y0 + 1, z0 + 1, x1 - 1, y0 + 2, z1 - 1, water); int m = (x0 + x1) / 2; byte t = sink == 3 ? steel1 : brass; p.Box(m, H, D - 3, m + 1, H + 6, D - 2, t); p.Box(m, H + 6, D - 9, m + 1, H + 7, D - 2, t); p.Set(m, H + 5, D - 9, t); p.Box(m - 3, H + 1, D - 3, m + 4, H + 2, D - 2, t); p.Box(m - 3, H, D - 3, m - 2, H + 3, D - 2, t); p.Box(m + 3, H, D - 3, m + 4, H + 3, D - 2, t); if (a["things"] > 4) { p.Box(x1 - 3, H + 1 - (sink == 3 ? 1 : 0), D - 3, x1 - 1, H + 5, D - 1, green1); p.Box(x1 - 2, H + 5, D - 2, x1 - 1, H + 7, D - 1, white); }
        }
        void Window(Pen p, int x, int w)
        {
            int y0 = H + 5, y1 = upTop, z = D - 1; int x0 = x + 1, x1 = x + w - 1; byte f = style == 4 || style == 5 ? iron : style == 2 ? oak2 : white; p.Box(x0 - 1, y0 - 1, z - 1, x1 + 1, y1 + 1, z + (wall ? 3 : 1), f); p.Box(x0 + 1, y0 + 1, z - 1, x1 - 1, y1 - 1, z + 3, 0); p.Box(x0 + 1, y0 + 1, z, x1 - 1, y1 - 1, z + 1, glass); int m = (x0 + x1) / 2; p.Box(m, y0, z - 1, m + 1, y1, z + 1, f); if (style != 4) p.Box(x0, y0 + (y1 - y0) * 2 / 3, z - 1, x1, y0 + (y1 - y0) * 2 / 3 + 1, z + 1, f); p.Box(x0 - 2, y0 - 2, z - 3, x1 + 2, y0 - 1, z + 1, f); if (style == 4) return; byte cu = style == 0 ? red : style == 5 ? steel2 : style == 3 ? d0 : style == 2 ? g.C(0xcdb98f) : white; for (int i = x0 - 1; i <= x1; i++) { int e = Min(i - x0 + 1, x1 - i), low = e < 3 ? y0 + 2 : y1 - 5 + Min(2, e / 4); if (style == 5) low = y1 - 3; for (int y = low; y < y1 + 1; y++) p.Set(i, y, z - 2 - (i % 2 == 0 ? 0 : 1), i % 2 == 0 ? g.C(0xf3f0e8) : cu); if (e >= 3 || style == 5) { } } p.Box(x0 - 2, y1 + 1, z - 3, x1 + 2, y1 + 2, z - 1, style == 1 ? brass : iron); if (a["things"] > 5 && w > 13) { p.Box(x0 + 2, y0 - 1, z - 3, x0 + 5, y0 + 2, z - 1, clay); p.Box(x0 + 1, y0 + 2, z - 3, x0 + 6, y0 + 5, z - 1, green); p.Set(x0 + 3, y0 + 5, z - 2, red); }
        }
        int StoveWidth => stove == 1 ? 24 : stove == 2 ? 38 : stove == 3 ? 17 : stove == 4 ? 42 : 0;
        void Stove(Pen p, int x)
        {
            int w = StoveWidth; if (stove == 5) return; int hood = upTop + 2;
            if (stove == 1)
            {
                p.Box(x + 1, 3, 0, x + w - 1, H, D, iron); foreach (int k in new[] { x + 1, x + w - 3 }) { p.Box(k, 0, 0, k + 2, 3, 2, iron1); p.Box(k, 0, D - 3, k + 2, 3, D - 1, iron1); } p.Box(x, H - 1, -1, x + w, H, D, iron1); p.Box(x + 1, H - 3, -2, x + w - 1, H - 2, -1, steel1); p.Set(x + 2, H - 3, -1, steel); p.Set(x + w - 3, H - 3, -1, steel);
                p.Box(x + 2, 4, -1, x + 14, H - 4, 0, iron1); p.Box(x + 3, 5, -1, x + 13, H - 5, 0, iron); p.Box(x + 5, H - 6, -2, x + 11, H - 5, -1, steel1); p.Box(x + 6, 6, -1, x + 10, 8, 0, steel2); p.Box(x + 15, H - 8, -1, x + w - 2, H - 4, 0, iron1); for (int i = x + 16; i < x + w - 3; i += 2) p.Box(i, H - 7, -1, i + 1, H - 5, 0, fire); p.Box(x + 15, 4, -1, x + w - 2, H - 9, 0, iron1); p.Set(x + 18, 5, -2, steel1);
                foreach (var (i, k) in new[] { (6, 5), (17, 5), (6, 11), (17, 11) }) for (int q = -2; q <= 2; q++) for (int r = -2; r <= 2; r++) if (q * q + r * r <= 5) p.Set(x + i + q, H - 1, k + r, q * q + r * r <= 1 ? iron1 : coal); p.Box(x + 1, H, D - 2, x + w - 1, H + 9, D - 1, iron); p.Box(x + 1, H + 9, D - 6, x + w - 1, H + 10, D - 1, iron1); p.Box(x + 1, H + 10, D - 6, x + w - 1, H + 11, D - 5, steel1); p.Box(x + 9, H + 10, D - 5, x + 14, hood + 8, D - 1, iron); p.Box(x + 8, H + 20, D - 6, x + 15, H + 21, D - 1, steel2); if (a["things"] > 1) { Pot(p, x + 6, H, 5, copper, true); Kettle(p, x + 17, H, 9); } if (a["things"] > 5) { Thing(p, x + 4, H + 10, D - 3, 4, 4); Thing(p, x + 19, H + 10, D - 3, 3, 3); } return;
            }
            if (stove == 2 || stove == 4)
            {
                bool rus = stove == 4; byte s0 = g.C(rus ? 0xece6d8 : 0x9b958a), s1 = g.C(rus ? 0xe0d9c8 : 0xaea89c), s2 = g.C(rus ? 0xd0c8b4 : 0x827c72); int top = upTop + 14, z0 = -4; double cx = x + w / 2.0, half = rus ? 9 : 12.5; int fy = rus ? H - 3 : 2, ay = rus ? H + 3 : 15;
                p.Fill(x, 0, z0, x + w, top, D, (px, y, z) => { double t = Clamp((y - (rus ? 34 : 26)) / 16, 0, 1), hw = w / 2.0 - t * (rus ? 9 : 9), front = z0 + t * (rus ? 7 : 6); if (Abs(px - cx) > hw || z < front) return 0; double q = Abs(px - cx), arch = y < ay ? half - q : half - Sqrt(q * q + Sq(y - ay) * (rus ? 1.6 : 2.4)); if (arch > 0 && y > fy && z < D - 3) return 0; if (y < 2 && !rus && q > half) return s2; int row = (int)(y / 4), bl = (int)((px + row % 2 * 4 + (z < front + 1 ? 0 : z)) / 8); bool jo = !rus && ((int)y % 4 == 3 || (int)(px + row % 2 * 4) % 8 == 7); if (arch > -2.4 && y > fy) return rus ? g.C(0xb5643e) : jo ? s2 : s1; if (rus) { bool belt = y > 26 && y < 32 || y > top - 5; if (belt) { int m = (int)(px + 600) % 6, n = (int)(y > 32 ? y - top + 5 : y - 26) % 6; return m == 5 || n == 5 ? s2 : (m == 2 || n == 2) && !(m == 2 && n == 2) ? g.C(0x3f66a0) : m == n || m + n == 4 ? water : white; } return (int)(y / 9) % 2 == 0 ? s0 : s0; } return jo ? s2 : Hash(bl, row, seed) > 0.62 ? s1 : s0; });
                for (int px = (int)(cx - half); px <= cx + half; px++) for (int y = fy; y < ay + half; y++) if (p.Get(px, y, D - 4) == 0 && p.Get(px, y, D - 3) != 0) p.Set(px, y, D - 3, coal); p.Box((int)(cx - half) + 1, fy, 0, (int)(cx + half) - 1, fy + 1, D - 3, coal); int f = (int)cx; for (int i = 0; i < 3; i++) { p.Box(f - 5 + i, fy + 1 + i * 2 % 4, 5 + i * 2, f + 5 - i, fy + 3 + i * 2 % 4, 7 + i * 2, oak2); } foreach (var (i, h) in new[] { (-4, 3), (-2, 6), (0, 8), (1, 5), (3, 3) }) { p.Box(f + i, fy + 2, 8, f + i + 2, fy + 2 + Min(h, rus ? 5 : 8), 10, h > 5 ? fire1 : fire); }
                if (!rus) { p.Box(x - 1, 27, z0 - 2, x + w + 1, 30, 2, oak2); p.Box(x - 2, 30, z0 - 3, x + w + 2, 31, 2, oak); for (int i = 0; i < 5 && a["things"] > 1; i++) Thing(p, x + 5 + i * 7, 31, z0, i % 4, 5); p.Box(f, 21, 6, f + 1, 27, 7, iron); Round(p, f + 0.5, 6.5, new[] { 11.0, 2.4, 13, 4.6, 17, 4.8, 19, 4.0, 20, 4.8 }, iron); p.Box(f - 5, 20, 6, f - 4, 23, 7, iron1); p.Box(f + 5, 20, 6, f + 6, 23, 7, iron1); p.Box(f - 5, 23, 6, f + 6, 24, 7, iron1); p.Box(f - 3, 19, 4, f + 4, 20, 9, g.C(0x9c6a3a)); p.Box(x + 1, 0, z0 - 3, x + 6, 6, z0 + 0, oak1); for (int i = 0; i < 4; i++) p.Box(x + 1, i * 2, z0 - 4 + i % 2, x + 6, i * 2 + 1, z0 - 1, i % 2 == 0 ? oak2 : oak1); }
                else { p.Box(f - 12, H - 5, z0 - 3, f + 12, H - 3, 0, s2); p.Box(f - 12, H - 5, z0 - 3, f + 12, H - 4, 0, s1); p.Box(f - 7, 1, z0, f + 7, 9, 6, 0); for (int i = 0; i < 9; i++) p.Box(f - 6 + i % 3 * 4, 1 + i / 3 * 2, 0, f - 3 + i % 3 * 4, 2 + i / 3 * 2, 6, i % 2 == 0 ? oak1 : oak2); p.Box(f - 7, 1, 5, f + 7, 9, 6, coal); if (a["things"] > 1) { Round(p, f - 8, z0 + 0.5, new[] { H - 3.0, 1.6, H - 1.0, 2.8, H + 1.0, 2.6, H + 2.0, 3.0 }, iron1); Round(p, f + 8, z0 + 0.5, new[] { H - 3.0, 1.8, H - 1.0, 3.0, H + 2.0, 2.0, H + 3.0, 2.4 }, clay); } p.Box(x + w - 6, 0, z0 - 1, x + w - 5, 34, z0, oak1); p.Box(x + w - 8, 34, z0 - 1, x + w - 3, 35, z0, iron); p.Box(x + w - 8, 35, z0 - 1, x + w - 7, 38, z0, iron); p.Box(x + w - 4, 35, z0 - 1, x + w - 3, 38, z0, iron); p.Box(x + 3, H + 10, z0, x + 9, H + 16, z0 + 4, coal); p.Box(x + 4, H + 10, z0 + 1, x + 8, H + 13, z0 + 3, clay); }
                return;
            }
            { byte e0 = style == 4 || style == 5 ? steel : d0, e1 = style == 4 || style == 5 ? steel2 : d2; p.Box(x, 0, 2, x + w, 2, D, iron); p.Box(x, 2, 0, x + w, H, D, e0); p.Box(x + 1, 3, -1, x + w - 1, H - 4, 0, e1); p.Box(x + 3, 4, -1, x + w - 3, H - 7, 0, coal); p.Box(x + 5, 5, -1, x + w - 5, 6, 0, fire); p.Box(x + 2, H - 6, -2, x + w - 2, H - 5, -1, steel1); for (int i = x + 2; i < x + w - 1; i += 3) p.Set(i, H - 2, -1, i == x + 8 ? red : iron); p.Box(x, H - 1, 0, x + w, H, D, iron1); foreach (var (i, k) in new[] { (4, 4), (12, 4), (4, 11), (12, 11) }) { p.Box(x + i - 2, H, k, x + i + 3, H + 1, k + 1, coal); p.Box(x + i, H, k - 2, x + i + 1, H + 1, k + 3, coal); } p.Box(x, H, D - 1, x + w, H + 4, D, e0); if (a["things"] > 1) { Pot(p, x + 5, H + 1, 11, red, true); p.Box(x + 10, H + 1, 2, x + 15, H + 2, 7, iron); p.Box(x + 11, H + 1, 3, x + 14, H + 2, 6, iron1); p.Box(x + 12, H + 1, -2, x + 13, H + 2, 2, dark); } }
            // hood
            { int y0 = upY + 1; byte c = style == 4 || style == 5 ? steel : d0, c2 = style == 4 || style == 5 ? steel2 : d2; for (int y = y0; y < upTop + 14; y++) { int k = y < y0 + 3 ? 0 : Min((w - 7) / 2, (y - y0 - 2) * 2 / 2), zf = y < y0 + 3 ? D - 12 : Min(D - 6, D - 12 + (y - y0 - 2)); p.Box(x + k, y, zf, x + w - k, y + 1, D, y == y0 ? c2 : c); } p.Box(x + 1, y0 - 1 + 1, D - 11, x + w - 1, y0 + 1, D - 1, c2); }
        }
        int ColdWidth => cold == 5 ? 0 : 17;
        void Cold(Pen p, int x)
        {
            int w = 17, top = cold == 4 || cold == 3 ? upTop + 2 : 31; if (cold == 1) { byte c = style == 3 ? water : g.C(0x9ccfc4), c1 = g.C(0x86b8ae); if (style != 3 && a["door"] == 9) { c = red; c1 = d1; } p.Box(x, 2, 0, x + w, top, D, c); p.Box(x + 1, 0, 2, x + w - 1, 2, D - 1, iron); foreach (int k in new[] { x, x + w - 1 }) { p.Box(k, top - 1, 0, k + 1, top, D, 0); p.Box(k, 2, 0, k + 1, top, 1, 0); } p.Box(x, top - 1, 0, x + w, top, 1, 0); p.Box(x + 1, 2, -1, x + w - 1, top - 2, 0, c); p.Box(x + 1, 22, -1, x + w - 1, 23, 0, c1); p.Box(x + 1, 22, 0, x + w - 1, 23, 1, c1); p.Box(x + w - 5, 14, -2, x + w - 4, 20, -1, steel1); p.Box(x + w - 5, 24, -2, x + w - 4, 28, -1, steel1); p.Box(x + 3, 26, -2, x + 8, 27, -1, steel1); return; }
            if (cold == 2) { p.Box(x, 2, 1, x + w, top, D, oak); foreach (int k in new[] { x, x + w - 2 }) { p.Box(k, 0, 1, k + 2, 2, 3, oak2); p.Box(k, 0, D - 2, k + 2, 2, D, oak2); } p.Box(x - 1, top, 0, x + w + 1, top + 1, D, oak1); foreach (var (x0, y0, x1, y1) in new[] { (1, 3, 16, 14), (1, 15, 8, 30), (9, 15, 16, 30) }) { p.Box(x + x0, y0, 0, x + x1, y1, 1, oak1); p.Box(x + x0 + 2, y0 + 2, 0, x + x1 - 2, y1 - 2, 1, oak2); p.Box(x + x0, y0 + 2, -1, x + x0 + 2, y0 + 3, 0, brass); p.Box(x + x0, y1 - 3, -1, x + x0 + 2, y1 - 2, 0, brass); p.Box(x + x1 - 2, (y0 + y1) / 2, -1, x + x1, (y0 + y1) / 2 + 2, 0, brass); } p.Box(x + 5, top - 3, -1, x + 12, top - 2, 0, brass); return; }
            if (cold == 3) { p.Box(x, 0, 0, x + w, top, D, steel); p.Box(x, 0, 2, x + w, 2, D, iron); p.Box(x, 0, 0, x + w, 2, 2, 0); p.Box(x + w / 2, 14, 0, x + w / 2 + 1, top, 1, steel2); p.Box(x, 13, 0, x + w, 14, 1, steel2); p.Box(x + w / 2 - 2, 18, -1, x + w / 2 - 1, 30, 0, steel1); p.Box(x + w / 2 + 2, 18, -1, x + w / 2 + 3, 30, 0, steel1); p.Box(x + 4, 10, -1, x + w - 4, 11, 0, steel1); p.Box(x + 2, 24, 0, x + 6, 30, 1, coal); return; }
            p.Box(x, 0, 2, x + w, 2, D, d2); p.Box(x, 2, 1, x + w, top, D, body); Door(p, x, 2, x + w / 2, 20, 0, true); Door(p, x + w / 2, 2, x + w, 20, 0, false); Door(p, x, 21, x + w / 2, top - 1, 0, true); Door(p, x + w / 2, 21, x + w, top - 1, 0, false); if (style != 4) { p.Box(x - 1, top, -1, x + w + 1, top + 1, D, d0); p.Box(x - 1, top + 1, -2, x + w + 1, top + 2, D, style == 1 ? brass : d1); }
        }

        // ---- a run of cupboards along a wall: x from x0 to x1 ----
        void Run(Pen p, int x0, int x1, bool hasStove, bool hasSink, bool hasCold, bool above)
        {
            int free = x1 - x0; int cw = hasCold ? ColdWidth : 0, sw = hasStove ? StoveWidth : 0, kw = hasSink && sink != 4 ? 20 : 0; if (cw + 10 > free) cw = 0; if (cw + sw > free) sw = 0; if (cw + sw + kw > free) kw = Min(kw, free - cw - sw) >= 14 ? free - cw - sw : 0; int rest = free - cw - sw - kw, n = rest < 5 ? 0 : Max(1, (int)Math.Round(rest / 15.0)); int at = x0; if (cw > 0) { Cold(p, at); at += cw; } if (rest > 0 && rest < 5) { kw += kw > 0 ? rest : 0; }
            int before = n == 0 ? 0 : (int)Math.Round(n * (sw > 0 && kw > 0 ? 0.34 : 0.5)), middle = sw > 0 && kw > 0 ? (int)Math.Round(n * 0.34) : 0, done = 0; if (n >= 2 && sw > 0 && kw > 0) { before = Max(1, before); middle = Max(n > 2 ? 1 : 0, middle); }
            void Mods(int count) { for (int i = 0; i < count; i++) { int w = (rest * (done + 1)) / n - (rest * done) / n; int kind = (done + seed) % 4 == 0 ? 0 : (done + seed) % 4 == 2 && (style == 2 || style == 3 || style == 5) ? 2 : 1; Base(p, at, w, kind); Splash(p, at, at + w, upper == 4 || !above ? H + 12 : upY); if (above) Above(p, at, w); OnCounter(p, at, w); at += w; done++; } }
            Mods(before); if (sw > 0) { if (stove != 2 && stove != 4) Splash(p, at, at + sw, upY + 6); Stove(p, at); at += sw; Mods(middle); } if (kw > 0) { Splash(p, at, at + kw, a.On("window") ? H + 5 : upY); Sink(p, at, kw); if (a.On("window") && above) windows.Add((at, kw, p)); else if (above) Above(p, at, kw); at += kw; } Mods(n - done);
        }
        void Wall(Pen p, int x0, int x1) { if (!wall) return; int top = upTop + 14; for (int x = x0; x < x1; x++) for (int y = 0; y < top; y++) for (int z = D; z < D + 2; z++) p.Set(x, y, z, y < 3 && z == D ? white : Noise(x / 9.0 + 50, y / 7.0 + 50, seed) > 0.66 ? plaster1 : plaster); }
        void Corner(Pen p, int x) { Plinth(p, x, x + D); Counter(p, x, x + D, 0, D); }

        public GeneratedShape Build()
        {
            GeneratorTools.CheckVoxelBudget((L + S * 2L) * 700); bool left = layout is 1 or 3 or 5, right = layout is 2 or 3, isl = layout is 4 or 5; int x0 = right ? D : 0, x1 = left ? L - D : L; bool sides = left || right; Wall(g, right ? -2 : 0, left ? L + 2 : L);
            // the viewer's left is +x, so a corner on the left stands at the far end of the run
            Run(g, x0, x1, true, !sides, !sides || L > 130, true); if (left) { var p = g.At(L - D, 0, 0, 1); Corner(g, L - D); Splash(g, L - D, L, upY); if (upper != 4 && upper != 3) { g.Box(L - D, upY, D - 7, L, upTop, D, body); } Wall(p, 0, S); Run(p, 0, S, false, true, sides && L <= 130 && S > 70, true); p.Box(S - 1, 0, 1, S, H - 2, D, d0); for (int z = 0; z < D && tile != 1; z++) for (int y = H; y < H + 12; y++) p.Set(-1 - z, y, D - 1, p.Get(0, y, D - 1)); }
            if (right) { var p = g.At(D, 0, -S, 3); Corner(g, 0); Splash(g, 0, D, upY); if (upper != 4 && upper != 3) g.Box(0, upY, D - 7, D, upTop, D, body); Wall(p, 0, S); Run(p, 0, S, false, !left, false, true); p.Box(0, 0, 1, 1, H - 2, D, d0); for (int z = 0; z < D && tile != 1; z++) for (int y = H; y < H + 12; y++) p.Set(S + z, y, D - 1, p.Get(S - 1, y, D - 1)); }
            foreach (var (x, w, p) in windows) Window(p, x, w);
            if (isl) { int w = Clamp((int)(L * 0.5), 32, 96), ix = (x1 + x0 - w) / 2; var p = g.At(ix, 0, -D - 26); int n = Max(2, (int)Math.Round(w / 16.0)); for (int i = 0; i < n; i++) Base(p, w * i / n, w * (i + 1) / n - w * i / n, i == n / 2 && style != 4 ? 2 : 1); Counter(p, -1, w + 1, -3, D + 1); p.Box(0, 2, D - 1, w, H - 2, D, d0); OnCounter(p, 4, w - 8); for (int i = 0; i < n; i++) { int sx = w * (2 * i + 1) / (2 * n), sz = -9; int sh = H - 5; foreach (var (q, r) in new[] { (-3, -3), (2, -3), (-3, 2), (2, 2) }) p.Box(sx + q, 0, sz + r, sx + q + 1, sh, sz + r + 1, style == 5 || style == 4 ? iron : oak2); p.Box(sx - 3, 3, sz - 3, sx + 3, 4, sz - 2, oak2); p.Box(sx - 3, 3, sz + 2, sx + 3, 4, sz + 3, oak2); p.Box(sx - 4, sh, sz - 4, sx + 4, sh + 1, sz + 4, oak1); p.Box(sx - 3, sh + 1, sz - 3, sx + 3, sh + 2, sz + 3, style == 0 ? red : style == 3 ? d0 : oak1); } }
            Crumbs(g.S, 4); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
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
