using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class SiegeEngineGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 36, 40, 24, 20, 24, 48, 20 };
    public string Name => "Siege Engine";
    public string DisplayName => Lang.L("Siege engines and cranes", "Осадные машины и краны");
    public string Description => Lang.L(
        "Medieval machines of timber: treadwheel crane, trebuchet, catapult, ballista, ram, siege tower, mantlet. Size is the height of the frame in voxels, 16 per block. Shoots to the front.",
        "Средневековые деревянные машины: кран с топчаковым колесом, требушет, катапульта, баллиста, таран, осадная башня, щит на колёсах. Размер — высота рамы в вокселях, 16 на блок. Стреляют вперёд.");

    static readonly string[] Kinds = { "Crane|Treadwheel crane|Кран с колесом-топчаком", "Trebuchet|Trebuchet|Требушет", "Catapult|Catapult|Катапульта", "Ballista|Ballista|Баллиста", "Ram|Battering ram|Таран под навесом", "Tower|Siege tower|Осадная башня", "Mantlet|Mantlet on wheels|Щит на колёсах" };
    static readonly string[] Woods = { "Oak|Oak|Дуб", "Pine|Pine|Сосна", "Dark|Dark wood|Тёмное дерево", "Grey|Weathered grey|Серое, старое", "Red|Reddish wood|Красноватое дерево" };
    static readonly int[] WoodRgb = { 0x94693f, 0xb98d58, 0x573a27, 0x83796c, 0x7d4630 };
    static readonly string[] Skins = { "Hide|Raw hides|Шкуры", "Planks|Planks|Доски", "Iron|Iron plates|Железные листы", "Thatch|Wet straw|Мокрая солома" };
    static readonly string[] States = { "Loaded|Loaded|Заряжена", "Shot|After the shot|После выстрела" };
    static readonly string[] Flags = { "None|None|Нет", "Red|Red|Красный", "Blue|Blue|Синий", "Green|Green|Зелёный", "Yellow|Yellow|Жёлтый", "Black|Black|Чёрный" };
    static readonly int[] FlagRgb = { 0, 0xb02a26, 0x2d4f93, 0x3f7a40, 0xd9b13a, 0x29292d };
    static readonly string[] Bases = { "None|None|Нет", "Earth|Patch of ground|Клочок земли", "Stone|Stone slab|Каменная плита" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Machine", "Машина", Kinds), Slider("size", "Height of the frame, voxels (0: as in life)", "Высота рамы, вокс. (0: как в жизни)", 0, 0, 256), Menu("state", "State", "Состояние", States), Menu("wood", "Timber", "Дерево", Woods),
        Menu("skin", "Covering", "Обшивка", Skins), Check("wheels", "On wheels", "На колёсах", true), Slider("thick", "Thickness of the beams, %", "Толщина брусьев, %", 100, 60, 170), Menu("flag", "Flag", "Флаг", Flags), Check("ammo", "Spare shots beside it", "Запас снарядов рядом", true), Menu("base", "Base", "Основание", Bases) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Machine(new Args(p, Parameters)).Build();

    sealed class Machine
    {
        readonly Args a; readonly Pen g = new Pen(); readonly double u, b; readonly int kind; readonly bool shot, wheels; readonly byte iron, iron2, rope, stone, stone2, hide, hide2; readonly byte[] wood, light;
        public Machine(Args a)
        {
            this.a = a; kind = a["kind"]; u = a.Life("size", 12, LifeSize) / 64.0; b = Max(1.6, 4.2 * u * a["thick"] / 100); shot = a["state"] == 1; wheels = a.On("wheels");
            int w = WoodRgb[a["wood"]]; wood = g.Wood(w); light = g.Wood(Tint(w, 1.22)); iron = g.C(0x3b3d40); iron2 = g.C(0x5b5e62); rope = g.C(0xc2a874); stone = g.C(0x8d8b84); stone2 = g.C(0x74726c);
            int[] s = { 0x8b6b4c, Tint(w, 0.8), 0x5c6064, 0xb29a5c }, t = { 0x7a5b3f, Tint(w, 0.7), 0x4c5054, 0x998248 }; hide = g.C(s[a["skin"]]); hide2 = g.C(t[a["skin"]]);
        }
        static int I(double v) => (int)Round(v);
        void S(double x0, double y0, double z0, double x1, double y1, double z1, double k = 1) => Strut(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, b * k, wood);
        void B(double x0, double y0, double z0, double x1, double y1, double z1, byte[] c = null) => g.Beam(I(x0 * u), I(y0 * u), I(z0 * u), Max(I(x0 * u) + 1, I(x1 * u)), Max(I(y0 * u) + 1, I(y1 * u)), Max(I(z0 * u) + 1, I(z1 * u)), c ?? wood);
        void Both(Action<int> f) { f(-1); f(1); }

        public GeneratedShape Build()
        {
            switch (kind) { case 0: Crane(); break; case 1: Trebuchet(); break; case 2: Catapult(); break; case 3: Ballista(); break; case 4: Ram(); break; case 5: Tower(); break; default: Mantlet(); break; }
            Crumbs(g.S, 3); g.S.TryGetBounds(out int x0, out int y0, out int z0, out int x1, out _, out int z1);
            if (a.On("ammo") && kind > 0 && kind < 4) Ammo(x1 + 2, (z0 + z1) / 2);
            g.S.TryGetBounds(out x0, out y0, out z0, out x1, out _, out z1); int m = I(5 * u) + 1, bs = a["base"];
            if (bs == 1)
            {
                byte soil = g.C(0x7a5a3c), grass = g.C(0x73863f); double cx = (x0 + x1 + 1) / 2.0, cz = (z0 + z1 + 1) / 2.0, rx = (x1 - x0) / 2.0 + m, rz = (z1 - z0) / 2.0 + m; int h = Max(2, I(3 * u));
                g.Fill(cx - rx * 1.1, y0 - h, cz - rz * 1.1, cx + rx * 1.1, y0, cz + rz * 1.1, (x, y, z) => { double q = Pow(Pow(Abs((x - cx) / rx), 4) + Pow(Abs((z - cz) / rz), 4), 0.25), t = Atan2(z - cz, x - cx); q *= 1 + 0.05 * Sin(t * 5) + 0.03 * Sin(t * 11 + 1); return q > 1 - (y0 - y) * 0.012 ? 0 : y > y0 - 1 ? Sin(x * 0.11 + Sin(z * 0.08) * 2) + Sin(z * 0.13) > 0.7 ? soil : grass : soil; });
            }
            if (bs == 2) { int h = Max(2, I(4 * u)); g.Box(x0 - m, y0 - h, z0 - m, x1 + m + 1, y0 - 1, z1 + m + 1, stone2); g.Box(x0 - m - 1, y0 - 1, z0 - m - 1, x1 + m + 2, y0, z1 + m + 2, stone); }
            GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }

        void Wheels(double half, double z, double r, double wide)
        {
            if (!wheels) return;
            Both(s => Wheel(g, s > 0 ? half * u : -(half + wide) * u, s > 0 ? (half + wide) * u : -half * u, r * u, z * u, r * u, 0, iron, iron2, light));
            Rod(g, -half * u, r * u, z * u, half * u, r * u, z * u, Max(1, 1.4 * u), Max(1, 1.4 * u), wood[1], true);
        }
        void Flag(double x, double y, double z, double h)
        {
            if (a["flag"] == 0) return; byte c = g.C(FlagRgb[a["flag"]]); Rod(g, x * u, y * u, z * u, x * u, (y + h) * u, z * u, Max(0.75, 0.8 * u), Max(0.7, 0.6 * u), wood[0]);
            int px = I(x * u), py = I((y + h) * u) - 1, len = I(15 * u), high = Max(3, I(9 * u)); for (int i = 1; i <= len; i++) { int cut = i > len * 0.65 ? (int)((i - len * 0.65) * 0.9) : 0; int w = (int)Round(Sin(i * 0.35 / u) * Max(1, u)); for (int k = 0; k < high; k++) if (Abs(k - high / 2) >= cut) { g.Set(px + i, py - k, I(z * u) + w, c); g.Set(px + i, py - k, I(z * u) + (int)Round(Sin((i - 1) * 0.35 / u) * Max(1, u)), c); } }
        }
        void Shot(double x, double y, double z, double r) { g.Fill((x - r) * u, (y - r) * u, (z - r) * u, (x + r) * u, (y + r) * u, (z + r) * u, (px, py, pz) => { double q = Sq(px - x * u) + Sq(py - y * u) + Sq(pz - z * u); return q > r * u * r * u ? 0 : py > y * u + r * u * 0.3 ? stone : stone2; }); }
        void Ammo(int x, int z)
        {
            if (kind == 3) { for (int i = 0; i < 4; i++) { double px = x / u + 3 + i * 4, y = 2; Rod(g, px * u, y * u, z - 16 * u, px * u, y * u, z + 14 * u, Max(0.8, 1.1 * u), Max(0.8, 1.1 * u), light[2]); Rod(g, px * u, y * u, z - 17 * u, px * u, y * u, z - 22 * u, 2 * u, 0.6, iron); g.Box(I(px * u - 2 * u), I(y * u), z + I(10 * u), I(px * u + 2 * u), I(y * u) + 1, z + I(15 * u), g.C(0xb03a30)); } return; }
            double r = kind == 1 ? 5 : 3.6; for (int i = 0; i < 3; i++) Shot(x / u + r + (i & 1) * r * 1.9 + 1, r * 0.95, z / u + (i - 1) * r * 2.05, r); Shot(x / u + r * 1.9 + 1, r * 2.3, z / u, r * 0.95);
        }
        void Ropes(double x0, double y0, double z0, double x1, double y1, double z1, double w = 0.8) => Rod(g, x0 * u, y0 * u, z0 * u, x1 * u, y1 * u, z1 * u, Max(0.72, w * u), Max(0.72, w * u), rope);

        // Frame with a turning mast and a wheel in which men walk (Museum: the big crane).
        void Crane()
        {
            double w = 26, h = 34;
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { B(x * w - 3, 0, z * w - 3, x * w + 3, h, z * w + 3); B(x * w - 4.5, 0, z * w - 4.5, x * w + 4.5, 3, z * w + 4.5); }
            Both(s => { B(-w - 6, h - 6, s * w - 2.5, w + 6, h, s * w + 2.5); B(s * w - 2.5, h, -w - 6, s * w + 2.5, h + 5, w + 6); B(-w, 7, s * w - 2, w, 11, s * w + 2); B(s * w - 2, 11, -w, s * w + 2, 15, w); });
            Both(s => { Both(q => { S(q * w, h - 19, s * w, q * (w - 14), h - 5, s * w, 0.8); S(s * w, h - 14, q * w, s * w, h + 1, q * (w - 14), 0.8); }); });
            // round table on which everything turns
            Rod(g, 0, (h + 5) * u, 0, 0, (h + 8) * u, 0, 25 * u, 25 * u, wood[1], true); Rod(g, 0, (h + 8) * u, 0, 0, (h + 10) * u, 0, 21 * u, 21 * u, light[1], true); Rod(g, 0, 6 * u, 0, 0, (h + 6) * u, 0, 4.2 * u, 4.2 * u, wood[0], true); Both(s => { B(-w, 6, s * 4 - 2, w, 10, s * 4 + 2); });
            double y = h + 10;
            // two posts and the slanted jib
            Both(s => { B(s * 6.5 - 2.5, y, -3, s * 6.5 + 2.5, y + 58, 3); S(s * 6.5, y + 2, -3, s * 3.2, y + 78, -46, 1); S(s * 6.5, y + 54, 2, s * 6.5, y + 2, 24, 0.9); B(s * 6.5 - 2.5, y, -20, s * 6.5 + 2.5, y + 4, 26); S(s * 6.5, y + 30, 0, s * 5, y + 36, -20, 0.8); });
            for (int i = 0; i < 4; i++) B(-6, y + 12 + i * 13, -2, 6, y + 15 + i * 13, 2);
            B(-9, y + 56, -3.4, 9, y + 60, 3.4, light); Ropes(0, y + 58, 0, 0, y + 77, -45, 0.9);
            Both(s => Wheel(g, s > 0 ? 0.6 * u : -2.2 * u, s > 0 ? 2.2 * u : -0.6 * u, (y + 78) * u, -47 * u, 4.6 * u, 0, iron, iron2, light)); B(-5, y + 76.5, -48.5, 5, y + 79.5, -45.5);
            // the walking wheel
            double r = 25, cy = y + 28, cz = 30, x0 = 10, x1 = 26;
            foreach (double x in new[] { x0, x1 })
                g.Fill((x - 1.4) * u, (cy - r) * u, (cz - r) * u, (x + 1.4) * u, (cy + r) * u, (cz + r) * u, (px, py, pz) => { double dy = py / u - cy, dz = pz / u - cz, q = Sqrt(dy * dy + dz * dz); if (q > r) return 0; if (q > r - 3.4) return wood[2]; double k = Max(1.5, 1.4 / Max(0.5, u)); return Abs(dy - 5) < k || Abs(dy + 5) < k || Abs(dz - 5) < k || Abs(dz + 5) < k ? wood[Abs(Abs(dz) - 5) < k ? 0 : 2] : 0; });
            int slats = 40; g.Fill((x0 - 1) * u, (cy - r) * u, (cz - r) * u, (x1 + 1) * u, (cy + r) * u, (cz + r) * u, (px, py, pz) => { double dy = py / u - cy, dz = pz / u - cz, q = Sqrt(dy * dy + dz * dz); if (q > r - 0.4 || q < r - 0.4 - Max(1.2 / u, 1.4)) return 0; double t = (Atan2(dy, dz) + PI) / (2 * PI) * slats; return t - Floor(t) < 0.6 ? light[1] : 0; });
            Rod(g, -11 * u, cy * u, cz * u, (x1 + 4) * u, cy * u, cz * u, 2.4 * u, 2.4 * u, wood[1], true); Rod(g, -5 * u, cy * u, cz * u, 5 * u, cy * u, cz * u, 3.4 * u, 3.4 * u, rope, true);
            Both(s => { S(s * 6.5, y + 2, 24, s * 6.5, cy + 3, cz, 0.9); S(s * 6.5, y + 45, 0, s * 6.5, cy, cz, 0.9); }); S(x1 + 3, y, cz, x1 + 3, cy + 3, cz, 0.9); B(-9, y, cz - 2.5, x1 + 6, y + 4, cz + 2.5); Ropes(0, cy + 2, cz, 0, y + 59, 1);
            // load on the hook
            double ly = shot ? y - 20 : y + 10; Ropes(0, y + 78, -52, 0, ly + 14, -52, 0.9); Rod(g, 0, (ly + 14) * u, -52 * u, 0, (ly + 10) * u, -52 * u, Max(1, 1.5 * u), Max(1, 1.5 * u), iron); Both(s => Ropes(0, ly + 12, -52, s * 8.6, ly - 1, -52, 0.7));
            g.Box(I(-9 * u), I((ly - 12) * u), I(-59 * u), I(9 * u), I(ly * u), I(-45 * u), stone); g.Box(I(-9 * u) - 0, I((ly - 7) * u), I(-59 * u), I(9 * u), I((ly - 6) * u), I(-59 * u) + 1, stone2);
            if (wheels) { } Flag(0, y + 60, 0, 22);
        }

        void Trebuchet()
        {
            double low = wheels ? 9 : 0, x = 13, top = low + 60, front = -30, back = 42;
            Both(s => { B(s * x - 3, low, front - 4, s * x + 3, low + 6, back + 6); S(s * x, low + 4, -24, s * x, top - 1, 0, 1.05); S(s * x, low + 4, 24, s * x, top - 1, 0, 1.05); B(s * x - 2.4, low + 6, -2.4, s * x + 2.4, top, 2.4); B(s * x - 2.2, low + 26, -14, s * x + 2.2, low + 30, 14); B(s * x - 3.6, top - 5, -4.5, s * x + 3.6, top + 3, 4.5); B(s * x + (s > 0 ? 3.6 : -4.6), top - 3, -2, s * x + (s > 0 ? 4.6 : -3.6), top + 1, 2, new[] { iron, iron, iron }); });
            foreach (double z in new[] { front, -10, 12, 28, back }) B(-x - 6, low + 1, z - 2.5, x + 6, low + 5.4, z + 2.5);
            Both(s => { S(s * (x + 16), low + 4, 0, s * (x + 2), low + 34, 0, 0.8); B(s * (x + 9) - 9, low + 1, -2.4, s * (x + 9) + 9, low + 5, 2.4); });
            for (double z = -9; z < back; z += 3) B(-5, low + 5.4, z, 5, low + 6.6, z + 2.6, light);    // trough
            double e = shot ? 1.05 : -0.62, lng = 62, shrt = 17, dz = -Cos(e), dy = Sin(e); if (!shot) { dz = Cos(e); dy = Sin(e); } else dz = -Cos(e);
            double ez = dz * lng, ey = top + dy * lng, wz = -dz * shrt, wy = top - dy * shrt;
            Strut(g, 0, wy * u, wz * u, 0, (top + dy * lng * 0.45) * u, dz * lng * 0.45 * u, b * 1.35, wood); Strut(g, 0, (top + dy * lng * 0.4) * u, dz * lng * 0.4 * u, 0, ey * u, ez * u, b * 0.95, wood);
            for (double t = -0.5; t < 0.8; t += 0.32) { double q = t < 0 ? t * shrt * 1.4 : t * lng; Strut(g, 0, (top + dy * (q - 0.8)) * u, dz * (q - 0.8) * u, 0, (top + dy * (q + 0.8)) * u, dz * (q + 0.8) * u, b * (q < lng * 0.42 ? 1.35 : 0.95) + 1.4, new[] { iron, iron, iron }); }
            Rod(g, -(x + 5) * u, top * u, 0, (x + 5) * u, top * u, 0, 1.9 * u, 1.9 * u, iron2, true);
            // counterweight box
            double by = wy - 6; Both(s => B(s * 4.6 - 1.2, by - 6, wz - 1.6, s * 4.6 + 1.2, wy + 2, wz + 1.6)); Rod(g, -6 * u, wy * u, wz * u, 6 * u, wy * u, wz * u, 1.4 * u, 1.4 * u, iron, true);
            B(-9, by - 20, wz - 9, 9, by - 5, wz + 9, new[] { light[0], light[0], light[0] }); for (int i = 0; i < 4; i++) B(-9.6, by - 20 + i * 4, wz - 9.6, 9.6, by - 19.2 + i * 4, wz + 9.6, wood); Both(s => B(s * 6 - 1, by - 20.6, wz - 10, s * 6 + 1, by - 4.6, wz + 10, new[] { iron, iron, iron }));
            for (int i = 0; i < 5; i++) Shot(-6 + 3 * i, by - 4.6, wz + (i % 2 == 0 ? -4 : 3), 3.4);
            // sling
            if (!shot) { double sz = 3, sy = low + 10; Both(s => Ropes(s * 1.2, ey, ez, s * 2.5, low + 7.4, 26)); Both(s => Ropes(s * 2.5, low + 7.4, 26, s * 3, low + 8, sz + 6)); g.Fill(-5 * u, (low + 6) * u, (sz - 5) * u, 5 * u, (low + 9) * u, (sz + 7) * u, (px, py, pz) => Sq(px / u / 5) + Sq((pz / u - sz - 1) / 6) < 1 && py / u < low + 8 ? hide : 0); Shot(0, sy + 1.6, sz, 4.6); }
            else { Both(s => Ropes(s, ey, ez, s * 3, ey - 22, ez - 14)); g.Fill(-4 * u, (ey - 25) * u, (ez - 18) * u, 4 * u, (ey - 21) * u, (ez - 11) * u, (px, py, pz) => Sq(px / u / 4) + Sq((pz / u - ez + 14.5) / 4) < 1 && Abs(py / u - ey + 23) < 1.2 ? hide : 0); }
            // windlass at the back
            Both(s => { B(s * x - 2.4, low + 6, back - 7, s * x + 2.4, low + 18, back - 2); Wheel(g, (s * (x + 4.2) - 1.2) * u, (s * (x + 4.2) + 1.2) * u, (low + 15) * u, (back - 4.5) * u, 9 * u, 8, 0, iron, wood); }); Rod(g, -(x + 5) * u, (low + 15) * u, (back - 4.5) * u, (x + 5) * u, (low + 15) * u, (back - 4.5) * u, 2.4 * u, 2.4 * u, wood[1], true); Rod(g, -5 * u, (low + 15) * u, (back - 4.5) * u, 5 * u, (low + 15) * u, (back - 4.5) * u, 3.4 * u, 3.4 * u, rope, true);
            if (!shot) Ropes(0, low + 17, back - 5, 0, ey - 1, ez - 2);
            Wheels(x + 6, front + 8, 9, 4); Wheels(x + 6, back - 8, 9, 4); Flag(x, top + 3, 0, 22);
        }

        void Catapult()
        {
            double low = wheels ? 9 : 0, x = 15;
            Both(s => { B(s * x - 3, low, -30, s * x + 3, low + 8, 34); B(s * x - 2.6, low + 8, -8, s * x + 2.6, low + 40, -1); S(s * x, low + 6, -26, s * x, low + 34, -5, 0.95); S(s * x, low + 6, 24, s * x, low + 34, -4, 0.95); });
            foreach (double z in new[] { -28.0, 10, 29 }) B(-x, low + 1.5, z - 2.6, x, low + 7, z + 2.6); B(-x - 5, low + 38, -8.6, x + 5, low + 44, -0.4); Rod(g, -10 * u, (low + 41) * u, 1.5 * u, 10 * u, (low + 41) * u, 1.5 * u, 3.6 * u, 3.6 * u, hide, true);
            foreach (double q in new[] { -7.0, 0, 7 }) Rod(g, (q - 0.8) * u, (low + 41) * u, 1.5 * u, (q + 0.8) * u, (low + 41) * u, 1.5 * u, 4 * u, 4 * u, rope, true);
            // twisted rope between the sills and the arm in it
            Rod(g, -(x + 4) * u, (low + 6) * u, 2 * u, (x + 4) * u, (low + 6) * u, 2 * u, 4.6 * u, 4.6 * u, rope, true); Both(s => { Rod(g, (s * (x + 4) - 1.2) * u, (low + 6) * u, 2 * u, (s * (x + 4) + 1.2) * u, (low + 6) * u, 2 * u, 5.6 * u, 5.6 * u, iron, true); });
            for (int i = -6; i <= 6; i++) Rod(g, i * 2 * u, (low + 6) * u, 2 * u, (i * 2 + 0.7) * u, (low + 6) * u, 2 * u, 5 * u, 5 * u, hide2, true);
            double e = shot ? 1.42 : 0.30, l = 47, ez = 2 + Cos(e) * l, ey = low + 7 + Sin(e) * l; if (shot) ez = 2 + 1.5; if (shot) ey = low + 7 + l * 0.98;
            S(0, low + 7, 2, 0, ey, ez, 1.15); double cz = ez + (shot ? 0.6 : 4), cy = ey + (shot ? 5 : 1.5), rr = 7.2;
            g.Fill((-rr) * u, (cy - rr) * u, (cz - rr) * u, rr * u, (cy + rr) * u, (cz + rr) * u, (px, py, pz) => { double dx = px / u, dy = py / u - cy, dz = pz / u - cz, q = Sqrt(dx * dx + dy * dy + dz * dz), up = shot ? dy * 0.1 - dz : dy * 0.95 - dz * 0.3; return q < rr && q > rr - Max(1.6, 1.5 / u) && up < 0.8 ? light[1] : 0; });
            if (!shot) Shot(0, cy + 1.6, cz, 4.8);
            Both(s => B(s * x - 2, low + 8, 24, s * x + 2, low + 16, 29)); Rod(g, -(x + 4) * u, (low + 13) * u, 26.5 * u, (x + 4) * u, (low + 13) * u, 26.5 * u, 2.4 * u, 2.4 * u, wood[1], true); Both(s => { for (int i = 0; i < 2; i++) S(s * (x + 4), low + 13 + (i == 0 ? 9 : 0), 26.5 - (i == 1 ? 9 : 0), s * (x + 4), low + 13 - (i == 0 ? 9 : 0), 26.5 + (i == 1 ? 9 : 0), 0.5); }); if (!shot) Ropes(0, low + 14, 26.5, 0, ey - 2, ez - 6); Rod(g, -3 * u, (low + 13) * u, 26.5 * u, 3 * u, (low + 13) * u, 26.5 * u, 3.4 * u, 3.4 * u, rope, true);
            Wheels(x + 3.6, -20, 9, 4); Wheels(x + 3.6, 24, 9, 4); Flag(-x, low + 44, -4, 20);
        }

        void Ballista()
        {
            double low = wheels ? 9 : 0, y = low + 34;
            if (wheels) { Both(s => { B(s * 9 - 2.4, low, -16, s * 9 + 2.4, low + 6, 26); }); B(-10, low + 1, -15, 10, low + 5, -10); B(-10, low + 1, 18, 10, low + 5, 23); B(-6, low + 4, -6, 6, low + 8, 14); Wheels(12, -10, 10, 3.6); Wheels(12, 18, 10, 3.6); }
            else foreach (int i in new[] { 0, 1, 2 }) { double t = i * 2 * PI / 3 + PI / 2; S(0, 20, 4, Cos(t) * 20, 1.5, 4 + Sin(t) * 20, 1); }
            B(-3.4, wheels ? low + 6 : 12, 0.6, 3.4, y - 2, 7.4); Both(s => S(s * 9, low + 5, 4, s * 2, y - 9, 4, 0.7)); Rod(g, 0, (y - 3) * u, 4 * u, 0, (y - 1) * u, 4 * u, 5.5 * u, 5.5 * u, iron, true);
            // stock with the slider
            B(-4, y - 1, -24, 4, y + 5, 38); B(-2.2, y + 5, -26, 2.2, y + 7, 36, light); B(-0.6, y + 6.2, -26, 0.6, y + 7, 36, wood);
            // two ropes in the frame and the bow arms
            foreach (double q in new[] { y - 5, y + 13 }) B(-15, q, -26, 15, q + 4, -17); Both(s => { foreach (double q in new[] { 4.6, 14 }) B(s * q - 1.4, y - 5, -25, s * q + 1.4, y + 17, -18); Rod(g, s * 9.4 * u, (y - 7) * u, -21.5 * u, s * 9.4 * u, (y + 19) * u, -21.5 * u, 2.7 * u, 2.7 * u, rope, true); foreach (double q in new[] { y - 7.4, y + 17 }) Rod(g, s * 9.4 * u, q * u, -21.5 * u, s * 9.4 * u, (q + 2) * u, -21.5 * u, 4 * u, 4 * u, iron, true); });
            double tip = shot ? -30 : -8, tx = shot ? 38 : 35; Both(s => { double px = s * 9.4, pz = -21.5; for (int i = 1; i <= 6; i++) { double t = i / 6.0, x = s * (9.4 + (tx - 9.4) * t), z = -21.5 + (tip + 21.5) * t * t; Strut(g, px * u, (y + 6) * u, pz * u, x * u, (y + 6) * u, z * u, b * (1.1 - 0.5 * t), wood, 1.1); px = x; pz = z; } Ropes(s * tx, y + 6.6, tip, 0, y + 8, shot ? -24 : 22, 0.7); });
            double bz = shot ? 0 : 20; if (!shot) { Rod(g, 0, (y + 8) * u, bz * u, 0, (y + 8) * u, (bz - 52) * u, Max(0.9, 1.3 * u), Max(0.9, 1.3 * u), light[2]); Rod(g, 0, (y + 8) * u, (bz - 51) * u, 0, (y + 8) * u, (bz - 60) * u, 2.8 * u, 0.6, iron); byte fl = g.C(0xb03a30); g.Box(I(-3.4 * u), I((y + 8) * u), I((bz - 8) * u), I(3.4 * u), I((y + 8) * u) + Max(1, I(0.8 * u)), I(bz * u), fl); g.Box(-Max(1, I(0.5 * u)), I((y + 8) * u), I((bz - 8) * u), Max(1, I(0.5 * u)), I((y + 12) * u), I(bz * u), fl); }
            Rod(g, -9 * u, (y + 2) * u, 33 * u, 9 * u, (y + 2) * u, 33 * u, 1.8 * u, 1.8 * u, wood[1], true); Both(s => { S(s * 9, y - 5, 33, s * 9, y + 9, 33, 0.55); S(s * 9, y + 2, 26, s * 9, y + 2, 40, 0.55); }); Flag(-14, y + 17, -21.5, 18);
        }

        // Roof of rafters covered with hides; half width, length, height at the wall and at the ridge.
        void Roofing(double half, double z0, double z1, double eave, double ridge)
        {
            int n = I((half + 4) * u), a0 = I(z0 * u), a1 = I(z1 * u), th = Max(2, I(2.4 * u)); double slope = (ridge - eave) / half;
            for (int i = 0; i < n; i++)
            {
                int y = I((ridge - slope * (i + 0.5) / u) * u), row = Max(3, I(7 * u)), step = (int)Ceiling(slope); bool seam = i % row == row - 1;
                foreach (int s in new[] { -1, 1 }) for (int z = a0; z < a1; z++) { bool cut = (z - a0 + (i / row & 1) * row) % (row * 2) == 0; int x = s > 0 ? i : -i - 1; g.Box(x, y - th - step + 1, z, x + 1, y + (seam ? 0 : 1), z + 1, a["skin"] == 1 ? (z - a0) / Max(2, row / 2) % 2 == 0 ? hide : hide2 : cut || seam ? hide2 : (i / row + (z - a0) / (row * 2)) % 3 == 0 ? hide2 : hide); }
            }
            B(-1.6, ridge - 1, z0 - 1, 1.6, ridge + 2.4, z1 + 1); foreach (double z in new[] { z0, (z0 + z1) / 2 - 1, z1 - 2 }) Both(s => Strut(g, 0, (ridge - 4) * u, (z + 1) * u, s * (half + 2) * u, (eave - 4 - slope * 2) * u, (z + 1) * u, b * 0.7, wood));
        }

        void Ram()
        {
            double low = wheels ? 6 : 0, x = 19, h = low + 34; Both(s => { B(s * x - 3, low, -36, s * x + 3, low + 6, 36); foreach (double z in new[] { -33.0, -11, 11, 33 }) B(s * x - 2.4, low + 6, z - 2.4, s * x + 2.4, h, z + 2.4); B(s * x - 2.8, h - 1, -37, s * x + 2.8, h + 3.4, 37); S(s * x, low + 8, -30, s * x, h - 2, -13, 0.8); S(s * x, low + 8, 30, s * x, h - 2, 13, 0.8); });
            foreach (double z in new[] { -33.0, 0, 33 }) { B(-x, low + 1, z - 2.4, x, low + 5, z + 2.4); B(-x, h - 1, z - 2.4, x, h + 3, z + 2.4); } Roofing(x + 3, -40, 40, h + 1, h + 25);
            // the ram on ropes
            double y = low + 17, front = shot ? -62 : -50; Rod(g, 0, y * u, front * u, 0, y * u, (front + 90) * u, 4.8 * u, 4.6 * u, light[2], true); for (double z = front + 14; z < front + 90; z += 13) Rod(g, 0, y * u, z * u, 0, y * u, (z + 1.6) * u, 5.5 * u, 5.5 * u, iron, true);
            Rod(g, 0, y * u, (front - 1) * u, 0, y * u, (front + 9) * u, 6.4 * u, 6.4 * u, iron, true); Ball(g, 0, y * u, (front - 2) * u, 5.4 * u, 5.4 * u, 6.5 * u, iron2);    // a ram's head with curled horns
            Both(s => { double px = 0, py = 0, pz = 0; for (int i = 0; i <= 14; i++) { double t = i / 14.0 * 5, r = 5.2 - t * 0.75, z = front + 1 + Sin(t) * r + 2, yy = y + 2 + Cos(t) * r, xx = s * (4.6 + t * 0.75); if (i > 0) Rod(g, px * u, py * u, pz * u, xx * u, yy * u, z * u, Max(0.9, (1.7 - t * 0.15) * u), Max(0.8, (1.6 - t * 0.15) * u), g.C(0xb8a878)); px = xx; py = yy; pz = z; } Rod(g, s * 3.4 * u, (y + 1.6) * u, (front - 6.4) * u, s * 3.4 * u, (y + 1.6) * u, (front - 5) * u, Max(0.7, 0.9 * u), Max(0.7, 0.9 * u), g.C(0xd8b04a)); });
            foreach (double z in new[] { -22.0, 0, 22 }) Both(s => { Ropes(s * 5, y - 1, z + (shot ? -4 : 3), s * 6, h, z); });
            Both(s => { }); Wheels(x + 3.4, -26, 8, 4); Wheels(x + 3.4, 0, 8, 4); Wheels(x + 3.4, 26, 8, 4); Flag(0, h + 26, 36, 16);
        }

        void Tower()
        {
            double low = wheels ? 7 : 0, w = 21, d = 21, st = 27; int floors = 4; double top = low + 5 + floors * st;
            Both(s => { B(s * w - 3, low, -d - 7, s * w + 3, low + 6, d + 7); }); foreach (double z in new[] { -d, 0, d }) B(-w, low, z - 2.6, w, low + 6, z + 2.6);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) B(x * w - 2.8, low + 6, z * d - 2.8, x * w + 2.8, top + 8, z * d + 2.8);
            for (int f = 0; f <= floors; f++)
            {
                double y = low + 5 + f * st; for (double x = -w; x < w - 0.1; x += 5) { bool hole = false; g.Box(I(x * u), I(y * u), I(-d * u), I((x + 5) * u), I((y + 2) * u), I(d * u), I((x + w) / 5) % 2 == 0 ? light[2] : wood[2]); }
                if (f > 0) { Both(s => { B(-w - 3, y - 2, s * d - 2.4, w + 3, y + 2, s * d + 2.4); B(s * w - 2.4, y - 2, -d - 3, s * w + 2.4, y + 2, d + 3); }); g.Box(I(6 * u), I((y - 2) * u), I(6 * u), I(15 * u), I((y + 3) * u), I(18 * u), 0); }
                if (f < floors) { for (int i = 0; i < 9; i++) B(6.5, y + 2 + i * 3, 11.4, 14.5, y + 3.2 + i * 3, 12.8, light); Both(s => B(10.5 + s * 4.4 - 0.8, y + 1, 11, 10.5 + s * 4.4 + 0.8, y + st + 5, 13.2)); }
            }
            // covering of the front and the sides, open at the back
            int th = Max(1, I(1.6 * u)), row = Max(3, I(7 * u)); double yb = low + 7, bridge = low + 5 + 3 * st;
            for (int y = I(yb * u); y < I((top + 4) * u); y++)
            {
                int r = (y - I(yb * u)) / row; bool seam = (y - I(yb * u)) % row == 0; double yy = y / u, inF = (yy - low - 5) % st;
                for (int i = I((-w - 2) * u); i < I((w + 2) * u); i++)
                {
                    bool cut = (i + 4096 + (r & 1) * row) % (row * 2) == 0; byte c = seam || cut ? hide2 : (r + (i + 4096) / (row * 2)) % 3 == 0 ? hide2 : hide; double x = i / u; if (a["skin"] == 1) c = (i + 4096) / Max(2, row / 2) % 2 == 0 ? hide : hide2;
                    bool slit = inF > 10 && inF < 19 && (Abs(Abs(x) - 11) < 1.3); bool gate = yy > bridge + 2 && yy < bridge + 24 && Abs(x) < 13;
                    if (!gate && !(slit && yy < bridge)) g.Box(i, y, I((-d - 2.8) * u) - th, i + 1, y + 1, I((-d - 2.8) * u), c);
                    if (!slit) Both(s => { int x0 = s > 0 ? I((w + 2.8) * u) : I((-w - 2.8) * u) - th; g.Box(x0, y, i, x0 + th, y + 1, i + 1, c); });
                }
            }
            // battlements and the bridge
            for (int s = 0; s < 2; s++) for (double q = -w; q < w; q += 9) { double x = q; B(x, top + 4, (s == 0 ? -d - 3 : d - 0) - 0.4, x + 5.4, top + 13, (s == 0 ? -d : d + 3) + 0.4, light); B(s == 0 ? -w - 3 : w, top + 4, x, s == 0 ? -w : w + 3, top + 13, x + 5.4, light); }
            Both(s => { B(-w - 3, top + 2, s * d - 2.4, w + 3, top + 5, s * d + 2.4); B(s * w - 2.4, top + 2, -d - 3, s * w + 2.4, top + 5, d + 3); });
            if (shot) { B(-12, bridge, -d - 34, 12, bridge + 2.4, -d - 2, light); for (int i = 0; i < 5; i++) B(-13, bridge - 1, -d - 32 + i * 7, 13, bridge + 0.4, -d - 30 + i * 7); Both(s => Ropes(s * 11, bridge + 3, -d - 32, s * 11, bridge + 23, -d - 3)); }
            else { B(-12, bridge + 2, -d - 6.4, 12, bridge + 30, -d - 4, light); for (int i = 0; i < 4; i++) B(-13, bridge + 5 + i * 7, -d - 7.4, 13, bridge + 7 + i * 7, -d - 6); Both(s => B(s * 9 - 1, bridge + 2, -d - 7.6, s * 9 + 1, bridge + 30, -d - 6, new[] { iron, iron, iron })); }
            Wheels(w + 5, -16, 9, 4.4); Wheels(w + 5, 16, 9, 4.4); Flag(-w, top + 8, d, 22);
        }

        void Mantlet()
        {
            double low = wheels ? 3 : 0, w = 24; int n = 8; for (int i = 0; i < n; i++) { double x = -w + i * 2 * w / n; B(x, low, -4, x + 2 * w / n, low + 44 + (i % 2) * 3, i % 2 == 0 ? 0 : -0.8, i % 2 == 0 ? wood : light); }
            foreach (double q in new[] { 8.0, 22, 36 }) { g.Box(I(-w * u), I((low + q) * u), I(-4 * u) - Max(1, I(u)), I(w * u), I((low + q + 3) * u), I(-4 * u), iron); }
            for (int i = 0; i < 3; i++) for (int k = 0; k < 6; k++) { double q = new[] { 8.0, 22, 36 }[i] + 1.5; Rod(g, (-w + 5 + k * 7.6) * u, (low + q) * u, -6.4 * u, (-w + 5 + k * 7.6) * u, (low + q) * u, -4 * u, Max(0.9, 1.1 * u), Max(0.9, 1.1 * u), iron2, true); }
            g.Box(I(-7 * u), I((low + 27) * u), I(-5 * u), I(7 * u), I((low + 31) * u), I(2 * u), 0); Both(s => { S(s * 17, low + 36, 0, s * 17, low + 3, 32, 0.9); B(s * 17 - 2, low + 1, -2, s * 17 + 2, low + 5, 34); }); B(-17, low + 1, 28, 17, low + 5, 32); if (wheels) Wheels(19.4, 14, 8, 4);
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
    // ---- carpentry ----
    /// <summary>Square beam w thick between two points; wood: colours for upright, along x, along z.</summary>
    static void Strut(Pen g, double x0, double y0, double z0, double x1, double y1, double z1, double w, byte[] wood, double flat = 1)
    {
        double dx = x1 - x0, dy = y1 - y0, dz = z1 - z0, l = Max(1e-6, Sqrt(dx * dx + dy * dy + dz * dz)), h = Sqrt(dx * dx + dz * dz), r = w / 2, rv = r * flat; dx /= l; dy /= l; dz /= l; h /= l;
        double hx = h < 1e-6 ? 1 : -dz / h, hz = h < 1e-6 ? 0 : dx / h, ux = dy * hz, uy = dz * hx - dx * hz, uz = -dy * hx, m = r * 1.5 + 1;
        byte c = Abs(dy) > 0.75 ? wood[0] : Abs(dx) >= Abs(dz) ? wood[1] : wood[2];
        g.Fill(Min(x0, x1) - m, Min(y0, y1) - m, Min(z0, z1) - m, Max(x0, x1) + m, Max(y0, y1) + m, Max(z0, z1) + m, (x, y, z) =>
        {
            x -= x0; y -= y0; z -= z0; double t = x * dx + y * dy + z * dz; if (t < 0 || t > l) return 0;
            return Abs(x * hx + z * hz) <= r && Abs(x * ux + y * uy + z * uz) <= rv ? c : 0;
        });
    }
    /// <summary>Wheel in the plane z-y between x0 and x1. spokes 0: made of planks.</summary>
    static void Wheel(Pen g, double x0, double x1, double cy, double cz, double r, int spokes, byte tyre, byte hub, byte[] wood)
    {
        double t = Max(1.6, r * 0.17), iron = tyre == 0 ? 0 : Max(1, r * 0.07), h = Max(1.5, r * 0.2), mid = (x0 + x1) / 2, bar = Max(0.72, r * 0.055), plank = Max(2, r * 0.42);
        g.Fill(x0, cy - r, cz - r, x1, cy + r, cz + r, (x, y, z) =>
        {
            double q = Sqrt(Sq(y - cy) + Sq(z - cz)); if (q > r) return 0;
            if (q > r - iron) return tyre;
            if (q < h) return hub;
            if (spokes == 0) return Abs(y - cy) < Max(1, r * 0.12) && Abs(x - mid) > (x1 - x0) / 2 - 1 && q < r * 0.8 ? wood[0] : (int)Floor((z - cz + 100 * plank) / plank) % 2 == 0 ? wood[1] : wood[2];
            if (q > r - t - iron) return wood[2];
            if (Abs(x - mid) > Max(0.6, (x1 - x0) * 0.3)) return 0;
            for (int i = 0; i < spokes; i++) { double b = 2 * PI * (i + 0.5) / spokes; if ((z - cz) * Cos(b) + (y - cy) * Sin(b) > 0 && Abs(-(z - cz) * Sin(b) + (y - cy) * Cos(b)) <= bar) return wood[0]; }
            return 0;
        });
        double o = Max(1, r * 0.06); Rod(g, x0 - o, cy, cz, x1 + o, cy, cz, h * 0.6, h * 0.6, hub, true);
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
