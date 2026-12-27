using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CannonGenerator : IShapeGenerator
{
    // Life size of every kind in voxels: a block is a metre and the player two blocks high.
    static readonly int[] LifeSize = { 28, 28, 30, 18, 16, 28, 44, 18, 22, 28 };
    public string Name => "Cannon";
    public string DisplayName => Lang.L("Cannon", "Пушка");
    public string Description => Lang.L(
        "Guns from the medieval bombard to the Gatling: ship, field, fortress, mortar, monument. Size is the length of the barrel in voxels, 16 per block. The muzzle looks to the front.",
        "Орудия от средневековой бомбарды до картечницы: корабельные, полевые, крепостные, мортира, памятник. Размер — длина ствола в вокселях, 16 на блок. Дуло смотрит вперёд.");

    static readonly string[] Kinds = {
        "Naval|Naval gun on a truck carriage|Корабельная на станке с катками", "Field|Field gun on big wheels|Полевая на больших колёсах",
        "Fortress|Fortress gun on a sliding platform|Крепостная на поворотной платформе", "Carronade|Carronade (short naval gun)|Карронада (короткая корабельная)",
        "Mortar|Mortar|Мортира", "Bombard|Medieval bombard with hoops|Средневековая бомбарда с обручами",
        "Giant|Ornate giant (like the Tsar Cannon)|Парадная (как Царь-пушка)", "Swivel|Swivel gun on a post|Фальконет на вертлюге",
        "Gatling|Gatling gun|Картечница Гатлинга", "Monument|Old barrel on stone supports|Ствол-памятник на камне" };
    static readonly string[] Metals = { "Auto|Auto|Авто", "Iron|Black iron|Чёрный чугун", "Bronze|Bronze|Бронза", "Patina|Bronze with patina|Бронза с патиной", "Brass|Polished brass|Начищенная латунь", "Steel|Steel|Сталь", "Rust|Rusty iron|Ржавое железо" };
    static readonly int[] MetalRgb = { 0, 0x3a3c3d, 0x8a5a2c, 0x4f7d6a, 0xc29a3f, 0x7c858c, 0x7a4630 };
    static readonly string[] Paints = { "Auto|Auto|Авто", "Oak|Oak|Дуб", "Dark|Dark wood|Тёмное дерево", "Red|Red paint|Красная краска", "Green|Green paint|Зелёная краска", "Grey|Grey paint|Серая краска", "Yellow|Ochre paint|Охра", "Black|Black|Чёрная" };
    static readonly int[] PaintRgb = { 0, 0x9b7046, 0x5a3c28, 0x8f2f28, 0x4b5d3a, 0x747b80, 0xb98a3c, 0x2e2d2c };
    static readonly string[] Decors = { "Bands|Bands|Пояски", "Plain|Plain|Без украшений", "Dolphins|Bands and lifting handles|Пояски и ручки-«дельфины»", "Crest|Bands and a coat of arms|Пояски и герб" };
    static readonly string[] Balls = { "None|None|Нет", "Small|A few|Несколько", "Pyramid|Pyramid|Пирамида", "Two|Two pyramids|Две пирамиды" };
    static readonly string[] Bases = { "None|None|Нет", "Deck|Ship's deck|Корабельная палуба", "Slab|Stone slab|Каменная плита", "Steps|Stone plinth with steps|Каменный постамент со ступенями" };

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "Gun", "Орудие", Kinds),
        Slider("size", "Barrel length, voxels (0: as in life)", "Длина ствола, вокс. (0: как в жизни)", 0, 0, 160),
        Slider("bulk", "Barrel thickness, %", "Толщина ствола, %", 100, 60, 170),
        Slider("angle", "Barrel elevation, degrees", "Наклон ствола, градусы", 5, 0, 70),
        Menu("metal", "Barrel", "Ствол", Metals),
        Menu("wood", "Carriage", "Лафет", Paints),
        Menu("decor", "Barrel decoration", "Украшение ствола", Decors),
        Menu("balls", "Cannonballs", "Ядра", Balls, 1),
        Check("tools", "Rammer, bucket and powder keg", "Банник, ведро и бочонок пороха", false),
        Menu("base", "Base", "Основание", Bases) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Gun(new Args(p, Parameters)).Build();

    sealed class Gun
    {
        readonly Args a; readonly Pen g = new Pen();
        readonly double u, thick; readonly int kind; double tilt;
        byte metal, trim, dark, iron; byte[] wood;
        public Gun(Args a) { this.a = a; kind = a["kind"]; u = a.Life("size", 10, LifeSize) / 40.0; thick = a["bulk"] / 100.0; tilt = a["angle"]; }
        static int I(double v) => (int)Round(v);

        public GeneratedShape Build()
        {
            int m = a["metal"], w = a["wood"];
            if (m == 0) m = new[] { 1, 2, 1, 1, 2, 6, 3, 4, 4, 1 }[kind];
            if (w == 0) w = new[] { 1, 4, 3, 2, 1, 2, 7, 2, 1, 1 }[kind];
            metal = g.C(MetalRgb[m]); trim = g.C(Tint(MetalRgb[m], m == 1 ? 1.45 : 1.22)); dark = g.C(0x17181a); iron = g.C(0x4a4c4e);
            wood = g.Wood(PaintRgb[w]);
            switch (kind)
            {
                case 0: Naval(1.0); break;
                case 1: Field(); break;
                case 2: Fortress(); break;
                case 3: Carronade(); break;
                case 4: Mortar(); break;
                case 5: Bombard(); break;
                case 6: Giant(); break;
                case 7: Swivel(); break;
                case 8: Gatling(); break;
                default: OnStone(); break;
            }
            g.S.TryGetBounds(out int x0, out _, out int z0, out int x1, out _, out int z1);
            Extras(x0, z0, x1 + 1, z1 + 1);
            Level(g.S); Crumbs(g.S, 2); GeneratorTools.CheckVoxelBudget(g.S.CountSolid());
            return g.S;
        }

        // The barrel: a turned profile along its own axis. Up to 30 degrees every slice is a true circle that
        // climbs step by step (clean steps); above that it is really turned.
        void Barrel(double cy, double cz, double[] prof, double bore, double boreFrom, Func<double, double, double, byte> paint = null)
        {
            double r = 0; for (int i = 1; i < prof.Length; i += 2) r = Max(r, prof[i]);
            double t0 = prof[0], t1 = prof[prof.Length - 2], e = tilt * PI / 180, reach = Max(-t0, t1) + r;
            bool turned = tilt > 30;
            g.Fill(-r - 1, cy - reach, cz - reach, r + 1, cy + reach, cz + reach, (x, y, z) =>
            {
                double s = cz - z, t, h;
                if (turned) { t = s * Cos(e) + (y - cy) * Sin(e); h = (y - cy) * Cos(e) - s * Sin(e); }
                else { t = s; h = y - cy - Round(s * Tan(e)); }
                double q = Sqrt(x * x + h * h), m = Radius(prof, t);
                if (q > m || m <= 0) return 0;
                if (q < bore && t > boreFrom) return t > t1 - 2.2 * Max(1, bore * 0.6) ? -1 : dark;
                byte c = paint == null ? (byte)0 : paint(t, h, x);
                return c != 0 ? c : metal;
            });
        }

        // A gun of the 18th century: cascabel, breech, three thicknesses with rings between them, swell at the muzzle.
        double[] Classic(double len, double back, double rb, out double bore, List<double> rings)
        {
            double f = len - back, k = Max(1, rb * 0.13); bore = Max(1.05, rb * 0.42);
            void Ring(double t) => rings.Add(t);
            var q = new List<double>();
            void P(double t, double r) { q.Add(t); q.Add(r); }
            double n = Max(1.2, rb * 0.34);
            P(-back - 3.6 * n, n * 0.6); P(-back - 2.8 * n, n * 1.15); P(-back - 2.0 * n, n * 1.15); P(-back - 1.3 * n, n * 0.65); P(-back - 0.6 * n, n * 0.8);
            P(-back - 0.6 * n, rb * 0.62); P(-back, rb * 0.98); P(-back, rb + k); P(-back + 1.6 * k, rb + k); P(-back + 1.6 * k, rb);
            double a1 = -back + len * 0.30, a2 = -back + len * 0.50, a3 = f - len * 0.085;
            P(a1, rb * 0.95); P(a1, rb * 0.95 + k); P(a1 + k, rb * 0.95 + k); P(a1 + k, rb * 0.88);
            P(a2, rb * 0.86); P(a2, rb * 0.86 + k); P(a2 + k, rb * 0.86 + k); P(a2 + k, rb * 0.79);
            P(a3, rb * 0.62); P(a3, rb * 0.62 + k * 0.8); P(a3 + k, rb * 0.62 + k * 0.8); P(a3 + k, rb * 0.62);
            P(f - k * 1.2, rb * 0.86); P(f, rb * 0.80);
            Ring(-back); Ring(a1); Ring(a2); Ring(a3);
            return q.ToArray();
        }

        void Gunbarrel(double cy, double cz, double len, double back, double rb)
        {
            var rings = new List<double>(); var prof = Classic(len, back, rb, out double bore, rings);
            double k = Max(1, rb * 0.13); int decor = a["decor"];
            Barrel(cy, cz, prof, bore, -back + rb * 1.2, (t, h, x) =>
            {
                if (decor != 1) foreach (double q in rings) if (t >= q && t < q + 1.6 * k) return trim;
                if (h > rb * 0.4 && Abs(x) < 0.8 && Abs(t + back - 3 * k) < 1) return dark;                                    // touch hole
                if (decor == 3 && h > 0 && Abs(t + back - len * 0.18) < rb * 0.62 - Abs(x) * 0.45 && Abs(x) < rb * 0.55) return trim;   // shield
                return 0;
            });
            if (decor == 2) // two handles over the point of balance
                foreach (int s in new[] { -1, 1 })
                    for (double t = -len * 0.02; t <= len * 0.10; t += 0.5)
                    {
                        double h = rb * 0.93 + Sin((t + len * 0.02) / (len * 0.12) * PI) * Max(1.6, rb * 0.42);
                        int x = s > 0 ? I(rb * 0.34) : -I(rb * 0.34) - 1;
                        for (double d = Max(rb * 0.6, h - 1.2); d <= h; d++) g.Set(x, I(cy + d - 0.5 + t * Tan(tilt * PI / 180)), I(cz - t - 0.5), trim);
                    }
        }

        void Trunnion(double cy, double cz, double half, double r) => Rod(g, -half, cy, cz, half, cy, cz, r, r, trim, true);

        // Wheel in the plane z-y.
        void Wheel(double x0, double x1, double cy, double cz, double r, int spokes, byte tyre, byte[] w, double rim = 0)
        {
            double t = rim > 0 ? rim : Max(1.7, r * 0.17), hub = Max(1.8, r * 0.2), mid = (x0 + x1) / 2, bar = Max(0.72, r * 0.055);
            g.Fill(x0, cy - r, cz - r, x1, cy + r, cz + r, (x, y, z) =>
            {
                double q = Sqrt(Sq(y - cy) + Sq(z - cz));
                if (q > r) return 0;
                if (q > r - Max(1, r * 0.07)) return tyre;
                if (q > r - t - Max(1, r * 0.07)) return w[2];
                if (q < hub) return w[1];
                if (Abs(x - mid) > Max(0.6, (x1 - x0) * 0.3)) return 0;
                for (int i = 0; i < spokes; i++)
                {
                    double b = 2 * PI * (i + 0.5) / spokes, along = (z - cz) * Cos(b) + (y - cy) * Sin(b), side = -(z - cz) * Sin(b) + (y - cy) * Cos(b);
                    if (along > 0 && Abs(side) <= bar) return w[0];
                }
                return 0;
            });
            Rod(g, x0 - Max(1, u), cy, cz, x1 + Max(1, u), cy, cz, hub * 0.72, hub * 0.72, iron, true);
        }

        void Disc(double x0, double x1, double cy, double cz, double r)
        {
            Rod(g, x0, cy, cz, x1, cy, cz, r, r, wood[2], true);
            Rod(g, x0 - 1, cy, cz, x1 + 1, cy, cz, Max(0.9, r * 0.38), Max(0.9, r * 0.38), iron, true);
        }

        void Naval(double lift)
        {
            double len = 40 * u, back = len * 0.43, rb = 5.6 * u * thick, y = 13.5 * u * lift;
            int gap = Max(2, I(rb * 0.92)), side = gap + Max(2, I(3 * u)), low = I(3.2 * u);
            // stepped cheeks
            double[] tops = { y + 0.2 * u, y - 3.2 * u, y - 5.6 * u, y - 8 * u }; double[] ends = { 4.5 * u, 9.5 * u, 14.5 * u, 19.5 * u };
            foreach (int s in new[] { 0, 1 })
            {
                var h = s == 0 ? g : g.Mirror();
                double from = -14 * u;
                for (int i = 0; i < 4; i++) { h.Beam(gap, low, I(from), side, I(tops[i]), I(ends[i]), new[] { wood[2], wood[1], wood[2] }); from = ends[i]; }
                h.Box(gap, I(y), -I(2.4 * u), side, I(y + 2.2 * u), I(2.4 * u) , iron);                                   // cap square over the trunnion
                int pz = I(6 * u); h.Box(side, I(low + 2 * u), pz, side + 1, I(low + 5.5 * u), pz + I(3 * u), iron); h.Set(side + 1, I(low + 3.6 * u), pz + I(1.4 * u), iron);
                h.Box(gap, low + I(2 * u), -I(14 * u) - 1, side, low + I(5 * u), -I(14 * u), iron);
            }
            g.Box(-gap, low, I(-13 * u), gap, low + I(2.2 * u), I(18 * u), wood[2]);                                          // bed
            g.Box(-gap, low, I(-13 * u), gap, I(y - rb - 0.5 * u), I(-10.5 * u), wood[1]);                                       // front transom
            double rear = back - 3 * u, sag = rear * Tan(tilt * PI / 180), under = y - sag - rb * 0.95;
            if (under > low + 2.2 * u) Prism(g, 0, -Max(2, gap * 0.6), Max(2, gap * 0.6), new[] { rear - 9 * u, low + 2 * u, rear + 3 * u, low + 2 * u, rear + 3 * u, under + 0.6, rear - 1 * u, under + 0.6 }, wood[1]);   // quoin
            foreach (double z in new[] { -10.5 * u, 15 * u })
            {
                double r = z < 0 ? 3.9 * u : 3.4 * u;
                g.Box(-side - 1, I(r - 1.3 * u), I(z - 1.5 * u), side + 1, Max(low + 1, I(r + 1.3 * u)), I(z + 1.5 * u), wood[1]);
                foreach (int s in new[] { -1, 1 }) Disc(s > 0 ? side + 0.6 : -side - 0.6 - Max(2, 2.6 * u), s > 0 ? side + 0.6 + Max(2, 2.6 * u) : -side - 0.6, r, z, Max(2.2, r));
            }
            Gunbarrel(y, 0, len, back, rb);
            Trunnion(y, 0, side + 0.5, Max(1.4, 1.7 * u));
        }

        void Field()
        {
            double len = 40 * u, back = len * 0.40, rb = 4.8 * u * thick, r = 14 * u, y = r + 3.2 * u;
            int gap = Max(2, I(rb * 0.92)), side = gap + Max(2, I(2.4 * u)), wide = Max(2, I(2.6 * u)), wx = side + Max(1, I(1.4 * u));
            // trail: two cheeks that close into one beam on the ground
            double tail = 38 * u;
            foreach (int s in new[] { 0, 1 })
            {
                var h = s == 0 ? g : g.Mirror();
                Prism(h, 0, gap, side, new[] { -6.5 * u, y - rb - 3 * u, -6.5 * u, y - 0.4 * u, -4 * u, y + 0.4 * u, 6 * u, y + 0.2 * u, tail * 0.55, y * 0.62, tail * 0.55, y * 0.62 - 4.2 * u, 6 * u, y - rb - 3 * u }, wood[2]);
                h.Box(gap, I(y + 0.2 * u), -I(2.2 * u), side, I(y + 2 * u), I(2.2 * u), iron);
                Prism(h, 0, side, side + 1, new[] { 3 * u, y - 4.4 * u, 5 * u, y - 4.4 * u, 5 * u, y - 0.2 * u, 3 * u, y - 0.2 * u }, iron);
            }
            Prism(g, 0, -Max(1, I(2.2 * u)), Max(1, I(2.2 * u)), new[] { tail * 0.34, y * 0.80, tail * 0.55, y * 0.64, tail, 3.4 * u, tail + 3 * u, 2.6 * u, tail + 3 * u, 0, tail - 2 * u, 0, tail * 0.5, y * 0.62 - 4 * u, tail * 0.34, y * 0.62 - 2 * u }, wood[2]);
            foreach (double q in new[] { 0.40, 0.55 }) g.Box(-side, I(y * 0.62 - 2.6 * u), I(tail * q), side, I(y * 0.62 + 0.4 * u), I(tail * q + 2.2 * u), wood[1]);
            Rod(g, 0, 1.5 * u, tail + 1.5 * u, 0, 4.6 * u, tail + 5 * u, Max(0.8, 0.9 * u), Max(0.8, 0.9 * u), iron);                    // towing eye
            // axle, wheels, elevating screw
            g.Box(-wx, I(r - 1.6 * u), I(-1.8 * u), wx, I(r + 1.4 * u), I(1.8 * u), wood[1]);
            g.Box(-gap, I(y - rb - 3 * u), I(-6 * u), gap, I(y - rb - 0.6 * u), I(-3.4 * u), wood[1]);
            double rear = back - 4 * u, screw = y - rear * Tan(tilt * PI / 180) - rb * 0.9;
            Rod(g, 0, y * 0.62 - 1 * u, rear, 0, Max(y * 0.62, screw + 0.6), rear, Max(0.8, 1.0 * u), Max(0.8, 1.0 * u), iron);
            foreach (int s in new[] { -1, 1 }) { double x = s > 0 ? wx : -wx - wide; Wheel(x, x + wide, r, 0, r, 12, iron, wood); }
            Gunbarrel(y, 0, len, back, rb);
            Trunnion(y, 0, side, Max(1.2, 1.5 * u));
        }

        void Fortress()
        {
            // sloped wooden slide with a front pivot, the carriage of the naval gun without rear wheels on it
            double len = 40 * u, back = len * 0.43, rb = 5.4 * u * thick, y = 24 * u;
            int gap = Max(2, I(rb * 0.92)), side = gap + Max(2, I(3 * u)); byte st = g.C(0x8f8b80), st2 = g.C(0xa39f93);
            foreach (int s in new[] { 0, 1 })
            {
                var h = s == 0 ? g : g.Mirror();
                Prism(h, 0, gap - 1, side, new[] { -19 * u, 6 * u, 30 * u, 9.4 * u, 30 * u, 13 * u, -19 * u, 9.6 * u }, wood[2]);
                Prism(h, 0, gap, side - 1, new[] { -13 * u, 9.4 * u, -12 * u, y - 4 * u, -4 * u, y + 0.4 * u, 4 * u, y + 0.4 * u, 11 * u, y - 5 * u, 17 * u, 11.6 * u }, wood[1]);
                Prism(h, 0, side - 1, side, new[] { -7 * u, 11 * u, -5 * u, 11 * u, 1 * u, y - 1 * u, -1 * u, y - 1 * u }, iron);
                Prism(h, 0, side - 1, side, new[] { 9 * u, 12 * u, 11 * u, 12 * u, 3 * u, y - 1 * u, 1 * u, y - 1 * u }, iron);
                h.Box(gap, I(y + 0.4 * u), -I(2.4 * u), side - 1, I(y + 2.2 * u), I(2.4 * u), iron);
                h.Box(gap, 0, I(23 * u), side, I(9.6 * u), I(26 * u), wood[0]);
            }
            foreach (double z in new[] { -18.5, -4, 11, 27 }) g.Box(-gap, I(6 * u + (z + 19) * 0.07 * u), I(z * u), gap, I(8.6 * u + (z + 19) * 0.07 * u), I(z * u + 3 * u), wood[1]);
            foreach (int s in new[] { -1, 1 }) Disc(s > 0 ? side : -side - Max(2, 2.4 * u), s > 0 ? side + Max(2, 2.4 * u) : -side, 3.2 * u, 24.5 * u, 3.2 * u);
            Rod(g, 0, 0, -15 * u, 0, 7 * u, -15 * u, 4.6 * u, 4.6 * u, iron, true);
            g.Fill(-9 * u, 0, -24 * u, 9 * u, 3 * u, -6 * u, (x, yy, z) => Sqrt(x * x + Sq(z + 15 * u)) < 9 * u ? (yy > 2 * u ? st2 : st) : 0);
            double rear = back - 5 * u, under = y - rear * Tan(tilt * PI / 180) - rb * 0.9;
            Rod(g, 0, 11 * u, rear, 0, Max(12 * u, under + 0.6), rear, Max(0.8, 1.1 * u), Max(0.8, 1.1 * u), iron);
            Rod(g, -3 * u, 13.4 * u, rear, 3 * u, 13.4 * u, rear, 0.75, 0.75, iron, true);
            g.Box(-gap, I(10.4 * u), I(rear - 2 * u), gap, I(12.4 * u), I(rear + 2 * u), wood[1]);
            Gunbarrel(y, 0, len, back, rb);
            Trunnion(y, 0, side - 0.5, Max(1.4, 1.7 * u));
        }

        void Carronade()
        {
            double len = 30 * u, back = len * 0.46, rb = 6.6 * u * thick, y = 17 * u;
            int gap = Max(3, I(rb * 0.55)), side = gap + Max(2, I(3 * u));
            g.Box(-side, I(2.6 * u), I(-15 * u), side, I(5.6 * u), I(22 * u), wood[2]);
            for (int s = -1; s <= 1; s += 2) g.Box(s > 0 ? side - I(2 * u) : -side, I(5.6 * u), I(-15 * u), s > 0 ? side : -side + I(2 * u), I(7 * u), I(22 * u), wood[1]);
            g.Box(-side + I(2 * u), I(5.6 * u), I(-10 * u), side - I(2 * u), I(8.4 * u), I(14 * u), wood[1]);
            // iron lug under the barrel instead of trunnions
            Prism(g, 0, -Max(1.5, 2.2 * u), Max(1.5, 2.2 * u), new[] { -4.5 * u, 8.4 * u, 4.5 * u, 8.4 * u, 2 * u, y - rb * 0.6, -2 * u, y - rb * 0.6 }, iron);
            Rod(g, -4 * u, 11.2 * u, 0, 4 * u, 11.2 * u, 0, 1.3 * u, 1.3 * u, trim, true);
            double rear = back - 1 * u, under = y - rear * Tan(tilt * PI / 180) - rb * 0.7;
            Rod(g, 0, 8 * u, rear, 0, Max(9 * u, under + 0.6), rear, Max(0.8, 1.2 * u), Max(0.8, 1.2 * u), iron);
            Rod(g, -3.2 * u, 10 * u, rear, 3.2 * u, 10 * u, rear, 0.75, 0.75, iron, true);
            foreach (int s in new[] { -1, 1 })
            {
                Disc(s * side - (s < 0 ? 2.6 * u : 0), s * side + (s > 0 ? 2.6 * u : 0), 3.2 * u, 17 * u, 3.2 * u);
                Rod(g, s * (side - 2 * u), 0, -12 * u, s * (side - 2 * u), 2.7 * u, -12 * u, 1.6 * u, 1.6 * u, iron, true);
                Rod(g, s * side, 6 * u, 6 * u, s * (side + 1.4 * u), 6 * u, 6 * u, 1.6 * u, 1.6 * u, iron, true);
            }
            Gunbarrel(y, 0, len, back, rb);
        }

        void Mortar()
        {
            double e = Max(35, tilt); tilt = e; double rb = 9 * u * thick, len = 26 * u, back = 9 * u, y = 15 * u;
            int side = I(rb + 5 * u), gap = I(rb * 0.86);
            // solid bed of thick beams, held by straps
            for (int i = 0; i < 3; i++) g.Box(-side, I(i * 2.6 * u), I(-17 * u), side, I((i + 1) * 2.6 * u), I(17 * u), wood[i % 2 == 0 ? 2 : 1]);
            foreach (int s in new[] { 0, 1 })
            {
                var h = s == 0 ? g : g.Mirror();
                Prism(h, 0, gap, side - I(1 * u), new[] { -14 * u, 7.8 * u, -11 * u, y - 1 * u, -4 * u, y + 2.6 * u, 4 * u, y + 2.6 * u, 11 * u, y - 1 * u, 14 * u, 7.8 * u }, wood[2]);
                Rod(h, side - 1 * u, y - 0.5 * u, 0, side + 0.8 * u, y - 0.5 * u, 0, 3 * u, 3 * u, iron, true);
                h.Box(I(gap), I(y + 2.2 * u), I(-4 * u), side - I(u), I(y + 3.4 * u), I(4 * u), iron);
                foreach (double z in new[] { -11.5 * u, 11.5 * u })
                {
                    h.Box(side, 0, I(z - 1.1 * u), side + 1, I(7.8 * u), I(z + 1.1 * u), iron);
                    Rod(h, side + 1, 3.9 * u, z, side + 1 + Max(1, 1.2 * u), 3.9 * u, z, Max(1, 1.3 * u), Max(1, 1.3 * u), iron, true);
                }
            }
            double f = len - back, k = Max(1, u);
            var prof = new[] { -back, rb * 0.35, -back + 2 * u, rb * 0.72, -back + 5 * u, rb * 0.88, 0, rb * 0.88, 0, rb * 0.95 + k * 0.4, k * 1.4, rb * 0.95 + k * 0.4, k * 1.4, rb * 0.92, f * 0.45, rb * 0.92, f * 0.45, rb + k * 0.4, f * 0.45 + k, rb + k * 0.4, f * 0.45 + k, rb * 0.95, f - 2.4 * k, rb * 0.95, f - 2.4 * k, rb + k * 0.6, f, rb + k * 0.6 };
            int decor = a["decor"];
            Barrel(y, 0, prof, rb * 0.60, 1 * u, (t, h, x) => decor != 1 && (t >= 0 && t < 1.4 * k || t >= f * 0.45 && t < f * 0.45 + k || t > f - 2.4 * k) ? trim
                : decor == 3 && h > 0 && Abs(t - f * 0.27) < 2.6 * u && Abs(x) < 3 * u - Abs(t - f * 0.27) * 0.5 ? trim : (byte)0);
            Trunnion(y, 0, side, 2.6 * u);
        }

        void Bombard()
        {
            double len = 46 * u, back = 18 * u, rb = 7.2 * u * thick, rc = rb * 0.66, f = len - back; tilt = Min(tilt, 20);
            double y = 6 * u + rb; int side = I(rb + 2.4 * u); double k = Max(1, 1.1 * u);
            var q = new List<double>(); void P(double t, double r) { q.Add(t); q.Add(r); }
            P(-back - 2 * u, rc * 0.5); P(-back - 2 * u, rc * 0.62); P(-back, rc);
            for (double t = -back; t < -2 * u; t += 5 * u) { P(t, rc + k); P(t + k * 1.3, rc + k); P(t + k * 1.3, rc); P(Min(t + 5 * u, -2 * u), rc); }
            P(-2 * u, rb * 0.95);
            for (double t = -1.5 * u; t < f - 5 * u; t += 4.4 * u) { P(t, rb + k * 0.8); P(t + k * 1.3, rb + k * 0.8); P(t + k * 1.3, rb * 0.95); P(t + 4.4 * u, rb * 0.95); }
            P(f - 3.4 * u, rb * 0.95); P(f - 3.4 * u, rb + k * 1.6); P(f, rb + k * 1.6);
            var prof = q.ToArray(); for (int i = 2; i < prof.Length; i += 2) prof[i] = Max(prof[i], prof[i - 2]);
            // sledge of heavy beams
            foreach (int s in new[] { 0, 1 })
            {
                var h = s == 0 ? g : g.Mirror(); int x0 = I(rb * 0.55);
                h.Beam(x0, I(2.6 * u), I(-f * 0.62), side, I(6.6 * u), I(back + 9 * u), wood);
                foreach (double z in new[] { -f * 0.5, -2 * u, back * 0.8 }) { h.Beam(side - I(2.6 * u), I(6 * u), I(z), side, I(y + 1.5 * u), I(z + 3 * u), wood); Prism(h, 0, side - 2 * u, side, new[] { z + 3 * u, 6.6 * u, z + 9 * u, 6.6 * u, z + 3 * u, y - 0.5 * u }, wood[2]); }
            }
            foreach (double z in new[] { -f * 0.55, -1 * u, back + 4 * u }) g.Beam(-side - I(2.4 * u), 0, I(z), side + I(2.4 * u), I(2.7 * u), I(z + 3.4 * u), wood);
            g.Box(-side, I(6 * u), I(back + 3.4 * u), side, I(y + 3 * u), I(back + 7 * u), wood[1]);       // recoil stop
            Barrel(y, 0, prof, rb * 0.62, 2 * u, (t, h, x) => { double r = Radius(prof, t); return a["decor"] != 1 && (r > rb + 0.4 * k || t < -2 * u && r > rc + 0.4 * k) ? trim : (byte)0; });
            byte rope = g.C(0xb79a68);
            foreach (double z in new[] { -f * 0.5 + 1.5 * u, back * 0.8 + 1.5 * u }) // lashings over the barrel
            {
                double r = Radius(prof, -z) + 0.9, c = y + Round(-z * Tan(tilt * PI / 180));
                g.Fill(-side, 6 * u, z - 1, side, c + r + 1, z + 1, (x, yy, zz) => { double d = yy < c ? Abs(x) : Sqrt(x * x + Sq(yy - c)); return d <= r + 0.6 && d > r - 0.6 && g.Get((int)Floor(x), (int)Floor(yy), (int)Floor(zz)) == 0 ? rope : 0; });
            }
        }

        void Giant()
        {
            // stout barrel with ornamental belts on a cast carriage with a scroll front
            double len = 40 * u, back = len * 0.45, rb = 8 * u * thick, r = 11 * u, y = r + 6.5 * u; tilt = Min(tilt, 20);
            int gap = I(rb * 0.8), side = gap + I(3.4 * u), wide = Max(3, I(3.4 * u)), wx = side + I(1.2 * u); byte cast = wood[2], cast2 = wood[1];
            foreach (int s in new[] { 0, 1 })
            {
                var h = s == 0 ? g : g.Mirror();
                Prism(h, 0, gap, side, new[] { -19 * u, y - 9 * u, -20.5 * u, y - 5 * u, -18 * u, y - 1.5 * u, -13 * u, y - 0.5 * u, -5 * u, y + 0.6 * u, 6 * u, y + 0.6 * u, 14 * u, y - 5 * u, 25 * u, 7 * u, 28 * u, 5 * u, 28 * u, 0, 22 * u, 0, 12 * u, y - 13 * u, -8 * u, y - 13 * u }, cast);
                // leaf scrolls and rosettes on the cheeks
                for (int i = 0; i < 5; i++) { double z = (-14 + i * 7) * u, yy = y - (i < 3 ? 6.4 : i == 3 ? 8.6 : 12) * u; Rod(h, side, yy, z, side + 1, yy, z, 2.5 * u, 2.5 * u, trim, true); Rod(h, side, yy, z, side + 1, yy, z, 1.2 * u, 1.2 * u, cast2, true); }
                h.Box(gap, I(y + 0.6 * u), I(-2.6 * u), side, I(y + 2.6 * u), I(2.6 * u), iron);
            }
            Wheel(wx, wx + wide, r, -4 * u, r, 8, cast2, new[] { cast2, cast, cast }, 2.4 * u); Wheel(-wx - wide, -wx, r, -4 * u, r, 8, cast2, new[] { cast2, cast, cast }, 2.4 * u);
            g.Box(-wx, I(r - 2 * u), I(-6 * u), wx, I(r + 2 * u), I(-2 * u), cast2);
            // the mask of a lion between the cheeks
            double ly = y - 5 * u, lz = -17 * u;
            Ball(g, 0, ly, lz, gap + 0.5, 6.4 * u, 5 * u, cast2); Ball(g, 0, ly - 0.6 * u, lz - 3.6 * u, 3.6 * u, 3.8 * u, 3.2 * u, cast);
            foreach (int s in new[] { -1, 1 }) { Ball(g, s * 2.2 * u, ly + 1.8 * u, lz - 5 * u, 0.9 * u, 0.9 * u, 1.2 * u, trim); Ball(g, s * 4.6 * u, ly + 4.8 * u, lz - 1.6 * u, 1.7 * u, 1.7 * u, 1.7 * u, cast); }
            Ball(g, 0, ly - 1.6 * u, lz - 6.2 * u, 1.7 * u, 1.3 * u, 1.4 * u, trim);
            foreach (double z in new[] { 16 * u, 24 * u }) g.Box(-gap, I(z > 20 * u ? 1 * u : 3 * u), I(z), gap, I(z > 20 * u ? 4 * u : 6.5 * u), I(z + 2.6 * u), cast2);
            double f = len - back, k = Max(1, u);
            var prof = new[] { -back - 3 * u, rb * 0.3, -back - 1.4 * u, rb * 0.42, -back - 1.4 * u, rb * 0.7, -back, rb * 0.9, -back, rb + k, -back + 2 * k, rb + k, -back + 2 * k, rb * 0.92, -7 * u, rb * 0.92, -7 * u, rb + k * 0.7, -5 * u, rb + k * 0.7, -5 * u, rb * 0.94, 5 * u, rb * 0.94, 5 * u, rb + k * 0.9, 7 * u, rb + k * 0.9, 7 * u, rb * 0.95, f - 5 * u, rb * 0.97, f - 5 * u, rb + k * 1.2, f, rb + k * 1.2 };
            Barrel(y, 0, prof, rb * 0.62, 0, (t, h, x) =>
            {
                double q = Radius(prof, t); if (a["decor"] == 1) return 0;
                if (q > rb + 0.4 * k) return trim;
                double ang = Atan2(h, x) * 6 / PI; bool leaf = (t > 7 * u && t < 12 * u || t > -12 * u && t < -7.5 * u) && Abs(ang - Round(ang)) < 0.36 - Abs((t > 0 ? t - 9.4 * u : t + 9.6 * u)) / (9 * u);
                return leaf || h > rb * 0.5 && Abs(x) < 3.4 * u && Abs(t) < 3.6 * u - Abs(x) * 0.4 ? trim : (byte)0;
            });
            Trunnion(y, 0, side, 2.2 * u);
            foreach (int s in new[] { -1, 1 }) for (double t = 8 * u; t < 13 * u; t += 0.5) { double h = rb * 0.9 + Sin((t - 8 * u) / (5 * u) * PI) * 2.6 * u; for (double d = h - 1.4 * u; d <= h; d++) g.Set(s > 0 ? I(rb * 0.4) : -I(rb * 0.4) - 1, I(y + d + t * Tan(tilt * PI / 180) - 0.5), I(-t - 0.5), trim); }
        }

        void Swivel()
        {
            double len = 24 * u, back = len * 0.4, rb = 2.7 * u * thick, y = 27 * u; int w = Max(2, I(3 * u));
            g.Box(-w - I(2 * u), 0, -w - I(2 * u), w + I(2 * u), I(2 * u), w + I(2 * u), wood[1]);
            g.Box(-w, I(2 * u), -w, w, I(17 * u), w, wood[0]);
            g.Box(-w - 1, I(15 * u), -w - 1, w + 1, I(18 * u), w + 1, wood[1]);
            g.Box(-w - 1, I(5 * u), -w - 1, w + 1, I(6.4 * u), w + 1, iron);
            Rod(g, 0, 18 * u, 0, 0, 21 * u, 0, Max(1, 1.2 * u), Max(1, 1.2 * u), iron, true);
            double fork = rb + 1.4 * u;
            foreach (int s in new[] { -1, 1 }) { Rod(g, 0, 21 * u, 0, s * fork, 23 * u, 0, Max(0.9, u), Max(0.9, u), iron); Rod(g, s * fork, 23 * u, 0, s * fork, y + 0.8 * u, 0, Max(0.9, u), Max(0.9, u), iron); }
            Gunbarrel(y, 0, len, back, rb);
            Trunnion(y, 0, fork + 0.8 * u, Max(0.9, 1.0 * u));
            double e = Tan(Min(tilt, 30) * PI / 180); if (tilt > 30) e = Tan(tilt * PI / 180);
            double b0 = back + 2 * u, b1 = back + 13 * u; if (tilt <= 30) Rod(g, 0, y - b0 * e, b0, 0, y - b1 * e - 1 * u, b1, Max(0.8, 0.9 * u), Max(0.8, 0.8 * u), wood[2]);
        }

        void Gatling()
        {
            double len = 34 * u, back = len * 0.36, rb = 4.4 * u * thick, r = 14 * u, y = r + 5.5 * u, f = len - back; tilt = Min(tilt, 30);
            int gap = Max(3, I(rb + 1)), side = gap + Max(2, I(2 * u)), wide = Max(2, I(2.4 * u)), wx = side + Max(1, I(1.4 * u)); double tail = 34 * u;
            Prism(g, 0, -I(2.4 * u), I(2.4 * u), new[] { -4 * u, y - 9 * u, -4 * u, y - 5.4 * u, 6 * u, y - 5.4 * u, tail, 3.2 * u, tail + 3 * u, 2.6 * u, tail + 3 * u, 0, tail - 2 * u, 0, 6 * u, y - 10 * u }, wood[2]);
            g.Box(-wx, I(r - 1.6 * u), I(-1.8 * u), wx, I(r + 1.6 * u), I(1.8 * u), wood[1]);
            foreach (int s in new[] { 0, 1 }) { var h = s == 0 ? g : g.Mirror(); Prism(h, 0, gap, side, new[] { -5 * u, r, 5 * u, r, 2 * u, y + 1.6 * u, -2 * u, y + 1.6 * u }, iron); }
            foreach (int s in new[] { -1, 1 }) { double x = s > 0 ? wx : -wx - wide; Wheel(x, x + wide, r, 0, r, 12, iron, wood); }
            byte steel = g.C(0x6d7479); double ring = rb * 0.62, br = Max(1.05, rb * 0.30);
            Barrel(y, 0, new[] { -back - 3 * u, rb * 0.5, -back - 1 * u, rb * 0.8, -back, rb, 2 * u, rb, 2 * u, rb + 0.8, 4 * u, rb + 0.8, 4 * u, rb * 0.95, f - 5 * u, rb * 0.95, f - 5 * u, rb * 1.02, f - 3 * u, rb * 1.02, f - 3 * u, rb * 0.95, f, rb * 0.95 }, 0, 1e9, (t, h, x) =>
            {
                if (t < 4 * u) return t > 2 * u ? trim : metal;
                if (t > f - 5 * u && t < f - 3 * u) return trim;
                double best = 9e9; for (int i = 0; i < 6; i++) { double b = i * PI / 3 + PI / 6; best = Min(best, Sqrt(Sq(x - ring * Cos(b)) + Sq(h - ring * Sin(b)))); }
                if (best <= br) return t > f - 1.2 && best < br * 0.5 ? dark : steel;
                return Sqrt(x * x + h * h) < Max(0.8, rb * 0.18) ? iron : (byte)255;
            });
            Empty255();
            double my = y + rb; double e = Tan(tilt * PI / 180);
            g.Box(-I(1.6 * u), I(my - 1), I(1 * u), I(1.6 * u), I(my + 11 * u), I(4.4 * u), trim); g.Box(-I(1.6 * u), I(my + 11 * u), I(1 * u), I(1.6 * u), I(my + 12 * u), I(4.4 * u), iron);   // magazine
            double cz = back * 0.7; int cy = I(y - cz * e); Rod(g, rb, cy, cz, side + 3 * u, cy, cz, Max(0.8, u), Max(0.8, u), iron, true); Rod(g, side + 2.4 * u, cy, cz, side + 2.4 * u, cy - 4 * u, cz, Max(0.8, 0.8 * u), Max(0.8, 0.8 * u), iron); Rod(g, side + 2 * u, cy - 4 * u, cz, side + 5 * u, cy - 4 * u, cz, Max(0.9, 1.1 * u), Max(0.9, 1.1 * u), wood[0], true);
            Trunnion(y, 0, side, Max(1.2, 1.4 * u));
        }
        void Empty255()
        {
            var l = new List<(int, int, int)>(); g.S.Visit((x, y, z, c) => { if (c == 255) l.Add((x, y, z)); });
            foreach (var (x, y, z) in l) g.S.Set(x, y, z, 0);
        }

        void OnStone()
        {
            double len = 44 * u, back = len * 0.45, rb = 5.6 * u * thick, y = 17 * u + rb; tilt = Min(tilt, 15);
            byte st = g.C(0x9a968b), lt = g.C(0xb1ada1), sh = g.C(0x837f75); int w = I(rb + 4 * u);
            g.Box(-w - I(3 * u), 0, I(-17 * u), w + I(3 * u), I(3 * u), I(19 * u), sh);
            g.Box(-w - I(1.4 * u), I(3 * u), I(-15.4 * u), w + I(1.4 * u), I(5 * u), I(17.4 * u), lt);
            g.Box(-w, I(5 * u), I(-14 * u), w, I(9 * u), I(16 * u), st);
            foreach (double z in new[] { -10 * u, 10 * u })
            {
                double c = y + Round(-z * Tan(tilt * PI / 180));
                double top = c + 0.5; Prism(g, 2, I(z - 2.6 * u), I(z + 2.6 * u), new[] { -w * 0.92, 9 * u, w * 0.92, 9 * u, w * 0.74, top, -w * 0.74, top }, lt);
            }
            byte plate = g.C(0xb08d45);
            g.Box(-I(5 * u), I(5.8 * u), I(-14 * u) - 1, I(5 * u), I(8.4 * u), I(-14 * u), plate);
            Gunbarrel(y, 0, len, back, rb);
            Trunnion(y, 0, rb + 2.4 * u, 1.8 * u);
        }

        void Extras(int x0, int z0, int x1, int z1)
        {
            byte ball = g.C(0x2f3133), hoop = g.C(0x55585a); double r = Max(1.7, 2.1 * u * Sqrt(thick)); int side = x1 + I(3 * u) + 1, far = side;
            void Pile(double cx, double cz, int n)
            {
                double y = r, step = Ceiling(2 * r); far = Max(far, (int)Ceiling(cx + n * step / 2 + r));
                for (int l = 0; l < n; l++, y += Max(1, Round(r * 1.42)))
                    for (int i = 0; i < n - l; i++) for (int k = 0; k < n - l; k++)
                            Ball(g, cx + (i - (n - l - 1) / 2.0) * step, y, cz + (k - (n - l - 1) / 2.0) * step, r, r, r, ball);
            }
            int balls = a["balls"]; double mid = (z0 + z1) / 2.0;
            if (balls == 1) { double s = Ceiling(2 * r); Pile(side + r, mid - s, 1); Pile(side + r + s, mid - s * 0.4, 1); Pile(side + r, mid + s * 0.2, 1); }
            if (balls >= 2) Pile(side + 2 * r, mid - 2 * r, 3);
            if (balls == 3) { double cx = x0 - I(3 * u) - 1 - 3 * r; Pile(cx, mid - 2 * r, 3); x0 = (int)Floor(cx - 3 * r); }
            if (a.On("tools"))
            {
                double cx = side + 4 * u, cz = mid + 13 * u + 3 * r;
                Lathe(g, cx, cz, new[] { 0, 3.4 * u, 2.5 * u, 4 * u, 5 * u, 4.2 * u, 7.5 * u, 4 * u, 10 * u, 3.4 * u }, wood[0], 0, (y, t) => Abs(y - 2 * u) < 0.7 * u || Abs(y - 8 * u) < 0.7 * u ? hoop : wood[0]);
                double bx = cx, bz = cz + 11 * u; Lathe(g, bx, bz, new[] { 0, 2.3 * u, 6 * u, 3.2 * u }, wood[1], 1, (y, t) => Abs(y - 4.4 * u) < 0.6 * u ? hoop : wood[1]);
                for (double t = 0; t <= PI; t += 0.12) g.Set(I(bx + Cos(t) * 2.9 * u - 0.5), I(6 * u + Sin(t) * 3.4 * u - 0.5), I(bz - 0.5), hoop);
                double rz = mid - 6 * u - 3 * r, rx = side + 1.6 * u; // rammer lies on the ground
                Rod(g, rx, 1.2, rz, rx, 1.2, rz - 26 * u, Max(0.75, 0.8 * u), Max(0.75, 0.8 * u), wood[2]); Rod(g, rx, Max(1.3, 1.6 * u), rz - 26 * u, rx, Max(1.3, 1.6 * u), rz - 31 * u, Max(1.3, 1.7 * u), Max(1.3, 1.7 * u), g.C(0xc9bda4));
                far = Max(far, (int)Ceiling(cx + 5 * u)); z1 = Max(z1, (int)Ceiling(bz + 4 * u)); z0 = Min(z0, (int)Floor(rz - 33 * u));
            }
            int b = a["base"]; if (b == 0) return;
            int m = I(4 * u) + 1; x1 = balls > 0 || a.On("tools") ? Max(x1, far) : x1;
            x0 -= m; z0 -= m; x1 += m; z1 += m; int h = Max(2, I(3 * u));
            if (b == 1)
            {
                byte p1 = g.C(0xa98658), p2 = g.C(0x9a784d), seam = g.C(0x5a452e); int w = Max(3, I(4 * u));
                for (int x = x0; x < x1; x++) { int k = Abs(x - x0) / w; bool gap = (x - x0) % w == w - 1; g.Box(x, -h, z0, x + 1, gap ? -1 : 0, z1, gap ? seam : k % 3 == 1 ? p2 : p1); }
            }
            else
            {
                byte s1 = g.C(0x94918a), s2 = g.C(0xa8a59d);
                int n = b == 3 ? 3 : 1;
                for (int i = 0; i < n; i++) { int o = i * Max(2, I(4 * u)); g.Box(x0 - o, -h * (i + 1), z0 - o, x1 + o, -h * i - 1, z1 + o, s1); g.Box(x0 - o - 1, -h * i - 1, z0 - o - 1, x1 + o + 1, -h * i, z1 + o + 1, s2); }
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
    /// <summary>What stands on the ground (y = 0) stands flat: when only a few ends stick out a little under it, they are cut off.</summary>
    static void Level(GeneratedShape s, int deep = 3)
    {
        var wide = new int[deep + 3]; int low = 0; var ends = new List<(int x, int y, int z)>();
        s.Visit((x, y, z, c) => { if (y < low) low = y; if (y >= -deep && y < 3) wide[y + deep]++; if (y < 0 && y >= -deep) ends.Add((x, y, z)); });
        int under = 0, on = 0; for (int i = 0; i < wide.Length; i++) if (i < deep) under = Math.Max(under, wide[i]); else on = Math.Max(on, wide[i]);
        if (low < 0 && low >= -deep && under * 2 < on) foreach (var (x, y, z) in ends) s.Set(x, y, z, 0);
    }
}
