using System;
using System.Collections.Generic;
using AutomaticChiselling;
using static System.Math;

public class ChristmasTreeGenerator : IShapeGenerator
#if AUTOCHISEL_WEB
    , IBranchGenerator
#endif
{
    public string Name => "Christmas Tree";
    public string DisplayName => Lang.L(Name, "Новогодняя ёлка");
    public string Description => Lang.L(
        "Height includes the topper. Detail sets the number of layers drawn before scaling. Fine detail takes more memory. Keep the seed to reuse the same tree.",
        "Высота включает верхушку. Детализация задаёт число слоёв перед увеличением. Высокая детализация требует больше памяти. Сохраните зерно, чтобы повторить ёлку.");

    const int MaxHeight = 16384;

    static ShapeParameter Range(string id, string en, string ru, int value, int min, int max) =>
        new ShapeParameter { Id = id, Label = Lang.L(en, ru), Default = value, Min = min, Max = max };

    static ShapeParameter Choice(string id, string en, string ru, string values, string labels)
    {
        string[] items = values.Split('|');
        return new ShapeParameter { Id = id, Label = Lang.L(en, ru), Type = ParameterType.Dropdown,
            Default = items[0], DropdownValues = items, DropdownLabels = Lang.L(items, labels.Split('|')) };
    }

    public ShapeParameter[] Parameters => new[]
    {
        Choice("style", "Tree", "Вид дерева",
            "Classic|Nordmann fir|Blue spruce|Serbian spruce|Noble fir|Weeping spruce|Scots pine|Forest spruce|Slim|Flocked",
            "Праздничная|Пихта Нордмана|Голубая ель|Сербская ель|Пихта благородная|Плакучая ель|Сосна обыкновенная|Лесная ель|Узкая интерьерная|Белоснежная"),
        Range("height", "Height, voxels", "Высота, вокс.", 112, 32, MaxHeight),
        Choice("detail", "Large tree detail", "Детализация больших ёлок",
            "Standard (512)|Fine (1024)|Fast (256)", "Обычная (512)|Высокая (1024)|Быстрая (256)"),
        Range("width", "Crown width, %", "Ширина кроны, %", 100, 55, 140),
        Range("seed", "Variant (seed)", "Вариант (зерно)", 7, 0, 99999),
        new ShapeParameter { Id = "decorate", Label = Lang.L("Decorations", "Украшения"), Type = ParameterType.Checkbox, Default = true },
        Choice("theme", "Colors", "Цвета украшений",
            "Ruby and gold|Ice and silver|Vintage carnival|Candy cane|Champagne|Peacock|Plum and rose|Gingerbread",
            "Рубин и золото|Лёд и серебро|Ретро-ассорти|Леденцы|Шампань|Павлинье перо|Слива и роза|Имбирный пряник"),
        Choice("toys", "Ornaments", "Игрушки", "Assorted|Baubles|Drops|Bells|Bows|None",
            "Ассорти|Шары|Сосульки|Колокольчики|Банты|Нет"),
        Range("amount", "Ornament density, %", "Частота игрушек, %", 100, 0, 200),
        Range("size", "Ornament size, %", "Размер игрушек, %", 100, 60, 165),
        Choice("garland", "Garland", "Гирлянда", "Lights|Ribbon|Beads|Festoon|None",
            "Огоньки|Лента с каймой|Бусы|Фестоны|Нет"),
        Range("turns", "Turns / rows", "Витки / ряды", 3, 1, 7),
        Choice("top", "Topper", "Верхушка", "Star|Snowflake|Finial|Bow|None", "Звезда|Снежинка|Шпиль|Бант|Нет"),
        Range("snow", "Snow, %", "Снег, %", 0, 0, 100),
        Choice("base", "Base", "Основание", "Cross|Tub|Trunk", "Крестовина|Кадка|Ствол"),
        Range("tiers", "Tiers (0–3 auto)", "Ярусы (0–3 авто)", 0, 0, 24),
        Range("branches", "Boughs per tier (0–3 auto)", "Ветвей в ярусе (0–3 авто)", 0, 0, 24),
        Range("density", "Needle density, %", "Пышность хвои, %", 100, 45, 155),
        Range("lift", "Tip lift, %", "Подъём веток, %", 0, -50, 50),
        Range("stem", "Clear trunk, %", "Открытый ствол, %", 12, 5, 35)
    };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Tree(p).Build();

    readonly record struct V(double X, double Y, double Z)
    {
        public static V operator +(V a, V b) => new V(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static V operator -(V a, V b) => new V(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static V operator *(V a, double t) => new V(a.X * t, a.Y * t, a.Z * t);
        public double Length => Sqrt(X * X + Y * Y + Z * Z);
        public V RoundToGrid() => new V(Round(X), Round(Y), Round(Z));
    }

    static readonly V Up = new V(0, 1, 0);
    static V Radial(double a) => new V(Cos(a), 0, Sin(a));
    static int R(double x) => (int)Round(x);

    // The bottom radius is relative to tree height below the ornament.
    readonly record struct Habit(double Radius, double Taper, int Tiers, int Boughs,
        double Slope, double Curl, double Hang, double Spread, double Irregularity, int Green);

    static Habit Profile(string s) => s switch
    {
        //                     radius, taper, tiers, boughs, slope, curl, hang, spread, variation, needles
        "Nordmann fir"   => new(.46, .82, 13, 16, -.16, .22, .04, 1.20, .09, 0),
        "Blue spruce"    => new(.40, .94, 12, 14, -.08, .26, .08, 1.06, .10, 1),
        "Serbian spruce" => new(.235,.67, 15, 11, -.49, .59, .24, .86, .13, 2),
        "Noble fir"      => new(.43, .84,  7, 11,  .02, .14, .00, .92, .10, 1),
        "Weeping spruce" => new(.27, .61, 10, 10, -.24,-.39, .79, .74, .18, 2),
        "Scots pine"     => new(.43, .66,  8,  8,  .02, .38, .01, 1.16, .22, 3),
        "Forest spruce"  => new(.37, .81, 10, 10, -.37, .24, .32, .87, .21, 0),
        "Slim"           => new(.20, .73, 15, 15, -.16, .22, .06, 1.12, .06, 2),
        "Flocked"        => new(.47, .97, 15, 17, -.20, .14, .07, 1.18, .07, 4),
        _                => new(.39, .96, 12, 15, -.25, .19, .10, 1.08, .09, 0)
    };

    const byte Wood = 1, Bark = 2, Dark = 3, Green = 4, Tip = 5, Snow = 6,
               Metal = 7, Light = 8, Red = 9, Accent = 10, Third = 11, Fourth = 12, Wire = 13;

#if AUTOCHISEL_WEB
    public IBranchBuild Prepare(Dictionary<string, object> values) => new Tree(values);
#endif

    sealed class Tree
#if AUTOCHISEL_WEB
        : IBranchBuild
#endif
    {
        readonly Dictionary<string, object> p;
        readonly Random growth, decor;
        readonly int h, crown, start, center, seed, snow;
        readonly double radius, density, lift, unit;
        readonly string style, topper, stand;
        readonly Habit habit;
        readonly bool decorated;
        readonly GeneratedShape shape;
        // One working row per occupied (x,y). Lookups during decoration never
        // expand the output model, even at the maximum height.
        readonly byte[][] rows;
        readonly int height, side, alignment;
        readonly int[] edge;
        readonly long budget;
        readonly bool checkDuringGrowth;
        long minimumCount;

        int Value(string key, int d, int lo, int hi) => Clamp(p.GetInt(key, d), lo, hi);
        double Jitter(double width) => (2 * growth.NextDouble() - 1) * width;

        public Tree(Dictionary<string, object> parameters)
        {
            p = parameters;
            seed = Value("seed", 7, 0, 99999);
            growth = new Random(seed);
            decor = new Random(seed * 7919 + 31);
            style = p.GetString("style", "Classic");
            habit = Profile(style);
            stand = p.GetString("base", "Cross");
            decorated = p.GetBool("decorate", true);
            topper = decorated ? p.GetString("top", "Star") : "None";
            height = Value("height", 112, 32, MaxHeight);
            int detail = p.GetString("detail") switch
            {
                "Fine (1024)" => 1024, "Fast (256)" => 256, _ => 512
            };
            h = Min(height, detail);
            crown = h - 1 - (topper == "None" ? 0 : Max(8, R(h * .154)));
            start = Max(R(crown * Value("stem", 12, 5, 35) / 100.0), stand == "Tub" ? R(h * .115) : 2);
            radius = crown * habit.Radius * Value("width", 100, 55, 140) / 100;
            density = Value("density", 100, 45, 155) * .01;
            lift = Value("lift", 0, -50, 50) * .01;
            snow = Value("snow", 0, 0, 100);
            unit = Max(.52, h / 144.0);
            center = (int)Ceiling(radius * 1.25 + unit * 12 + 3);
            side = center * 2 + 1;

            // Distribute extra layers evenly so a one-voxel change in height
            // never halves the detail. At 16K every edge lies on a block face.
            alignment = 1;
            while (2 * alignment * h <= height) alignment *= 2;
            int steps = (height + alignment - 1) / alignment;
            edge = new int[Max(side, h) + 1];
            for (int i = 0; i < edge.Length; i++)
                edge[i] = (i * steps + h/2) / h * alignment;
            budget = GeneratorTools.VoxelBudget;
            checkDuringGrowth = (long)edge[side] * edge[side] * height > budget;
            rows = new byte[side * h][];
            shape = GeneratedShape.Sparse();
        }

        void Palette()
        {
            int[] needles = habit.Green switch
            {
                1 => new[] { 0x1d4657, 0x357382, 0x72afb4 },
                2 => new[] { 0x103a33, 0x16604c, 0x439373 },
                3 => new[] { 0x244329, 0x447435, 0x8aad46 },
                4 => new[] { 0x8495ae, 0xc2d2df, 0xf2f6f9 },
                _ => new[] { 0x103c29, 0x176438, 0x499447 }
            };
            // Metal trim, sparkle, then four alternating glass colors.
            int[] colors = p.GetString("theme", "Ruby and gold") switch
            {
                "Ice and silver"   => new[] { 0xcad9ee, 0xffffff, 0x1664ed, 0x59edff, 0x8580ff, 0xe8faff },
                "Vintage carnival" => new[] { 0xffbc30, 0xfff7b7, 0xe32642, 0x0be4d2, 0xbd3cfa, 0xff8021 },
                "Candy cane"       => new[] { 0xed2841, 0xfffafa, 0xeb1134, 0xfff4e8, 0x64efcb, 0xf54261 },
                "Champagne"        => new[] { 0xe8b765, 0xfff8de, 0xffd594, 0xfff0e2, 0xd7834b, 0xe9b0a3 },
                "Peacock"          => new[] { 0xffbd37, 0xfffacc, 0x04cfd8, 0x3666fc, 0xa848e8, 0x0eecd2 },
                "Plum and rose"    => new[] { 0xffbc99, 0xfff3e1, 0xba2a79, 0xfe86ae, 0x8f3fc4, 0xfdbfd7 },
                "Gingerbread"      => new[] { 0xe28336, 0xfff3cd, 0xc34b23, 0xfab353, 0xfaebc8, 0xd92926 },
                _                  => new[] { 0xffb51c, 0xfff1aa, 0xec1031, 0xffcd3a, 0xb7092c, 0xff4031 }
            };
            int[] rgb = { 0, 0x613624, 0xa16338, needles[0], needles[1], needles[2], 0xf1faff,
                          colors[0], colors[1], colors[2], colors[3], colors[4], colors[5], 0x42302b };
            for (int i = 1; i < rgb.Length; i++)
                shape.Palette[i] = new byte[] { (byte)(rgb[i] >> 16), (byte)(rgb[i] >> 8), (byte)rgb[i], 255 };
        }

        byte Get(int x, int y, int z) => rows[y * side + x + center]?[z + center] ?? 0;

        void Put(int x, int y, int z, byte color) => Paint(x, y, z, z, color);

        // Paint an inclusive interval. If the budget might be exceeded, stop
        // early using a lower bound that excludes overlaps and repeated strokes.
        void Paint(int x, int y, int from, int to, byte color)
        {
            if (y < 0 || y >= h || Abs(x) > center) return;
            from = Max(from, -center);
            to = Min(to, center);
            if (from > to) return;
            byte[] row = rows[y * side + x + center] ??= new byte[side];
            var span = row.AsSpan(from + center, to - from + 1);
            if (checkDuringGrowth)
            {
                minimumCount += (long)span.Count((byte)0) * alignment * alignment * Min(alignment, height-edge[y]);
                if (minimumCount > budget) GeneratorTools.CheckVoxelBudget(minimumCount, budget);
            }
            span.Fill(color);
        }

        // Overlapping ellipsoids of a stroke have the same colour. Accumulate
        // their union per row and write each continuous interval just once.
        int[] pending;
        readonly List<int> touched = new List<int>();
        bool batching;

        // Inside the grid each horizontal slice has one common Z centre.
        // Only disjoint intervals need the original coordinates for painting.
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        void MergeSpan(int i, int lo, int hi, byte color)
        {
            int last = pending[i];
            if (last == 0) touched.Add(i);
            else
            {
                int a = last & 65535, b = last >> 16;
                if (a > hi || b < lo) Paint(i % side - center, i / side, a-center, b-center-1, color);
                else { lo = Min(lo,a); hi = Max(hi,b); }
            }
            pending[i] = lo | hi << 16;
        }

        void Oval(V pos, double r, double ry, byte color)
        {
            int x = R(pos.X), y = R(pos.Y), z = R(pos.Z);
            int n = (int)r, m = (int)ry;
            bool interior = batching && Abs(x) + n <= center && Abs(z) + n <= center;
            double denom = Max(.01, ry * ry);
            for (int j = Max(-m,-y); j <= Min(m,h-1-y); j++)
            {
                double rr = r * r * (1 - j * j / denom) + .001;
                int width = Min(n, (int)Sqrt(rr));
                if (interior)
                {
                    int row = (y+j)*side + x + center, mid = z + center;
                    MergeSpan(row, mid-width, mid+width+1, color);
                    for (int i = 1; i <= width; i++)
                    {
                        int dz = Min(n, (int)Sqrt(rr-i*i));
                        int lo = mid-dz, hi = mid+dz+1;
                        MergeSpan(row+i, lo, hi, color);
                        MergeSpan(row-i, lo, hi, color);
                    }
                }
                else
                {
                    // A direct write has the same colour as any buffered part of this stroke.
                    Paint(x, y+j, z-width, z+width, color);
                    for (int i = 1; i <= width; i++)
                    {
                        int dz = Min(n, (int)Sqrt(rr-i*i));
                        Paint(x+i, y+j, z-dz, z+dz, color);
                        Paint(x-i, y+j, z-dz, z+dz, color);
                    }
                }
            }
        }

        // Walk one axis at a time, even for a thread just one voxel thick.
        void Stroke(V a, V b, byte color, double r = 0, double end = 0, double flatten = 1)
        {
#if AUTOCHISEL_WEB
            if (plan != null)
            {
                plan.Add(a.X); plan.Add(a.Y); plan.Add(a.Z);
                plan.Add(b.X); plan.Add(b.Y); plan.Add(b.Z);
                plan.Add(color); plan.Add(r); plan.Add(end); plan.Add(flatten);
                return;
            }
#endif
            V d = b - a;
            int steps = 1 + (int)Ceiling(d.Length * 1.4);
            int x = R(a.X), y = R(a.Y), z = R(a.Z);
            batching = steps >= 6 && r >= 3 && side < 32768 && !checkDuringGrowth;
            if (batching) pending ??= new int[rows.Length];
            Oval(a, r, r * flatten, color);
            for (int i = 1; i <= steps; i++)
            {
                double t = (double)i / steps;
                V q = a + d * t;
                int xx = R(q.X), yy = R(q.Y), zz = R(q.Z);
                if (xx == x && yy == y && zz == z) continue;
                if (xx != x) Put(x = xx, y, z, color);
                if (yy != y) Put(x, y = yy, z, color);
                z = zz;
                double size = r + (end - r) * t;
                Oval(q, size, size * flatten, color);
            }
            if (batching)
            {
                batching = false;
                foreach (int index in touched)
                {
                    int v = pending[index];
                    Paint(index % side - center, index / side, (v & 65535)-center, (v >> 16)-center-1, color);
                    pending[index] = 0;
                }
                touched.Clear();
            }
        }


        void Foot()
        {
            double tr = Max(1, crown * .027);
            Stroke(default, Up * crown, Wood, tr, .45);
            if (stand == "Cross")
            {
                int depth = Max(1, R(unit * 2.4)), span = R(14 * unit);
                for (int y = 0; y < depth; y++)
                    for (int x = -span; x <= span; x++)
                        for (int z = -R(tr); z <= R(tr); z++)
                        {
                            Put(x, y, z, Bark);
                            Put(z, y, x, Bark);
                        }
                Oval(Up * depth, tr * 1.6, depth * .7, Bark);
            }
            if (stand == "Tub")
            {
                int height = R(h * .085);
                for (int y = 0; y <= height; y++)
                {
                    bool band = y == 1 || y >= height - (int)(unit * .75);
                    double r = height * .67 + y * .22 + (band ? unit : 0);
                    Oval(Up * y, r, 0, band ? Wood : Bark);
                    if (y == height) Oval(Up * y, r - 1.5 * unit, 0, Wood);
                }
            }
        }

        void Grow()
        {
            int tiers = Value("tiers", 0, 0, 24), branches = Value("branches", 0, 0, 24);
            if (tiers < 4) tiers = Max(4, R(habit.Tiers * Pow(crown / 125.0, .55)));
            if (branches < 4) branches = Max(6, R(habit.Boughs * Pow(radius / 46, .28)));
            double phase = Jitter(PI);
            for (int i = 0; i < tiers; i++)
            {
                double t = i / (double)tiers;
                double length = radius * Pow(1 - t, habit.Taper);
                int n = Max(1, R(branches * (1 - .57 * t)));
                phase += 2.4 + Jitter(.35);
                for (int j = 0; j < n; j++)
                {
                    double a = phase + Tau * (j + Jitter(.16)) / n;
                    double len = length * (1 + Jitter(habit.Irregularity));
                    double level = start + (crown - start) * t;
                    double delta = (habit.Slope + habit.Curl + lift * .65 + .20 * t + Jitter(habit.Irregularity)) * len;
                    delta = Clamp(delta, -.33 * (crown - level), .37 * (crown - level));
                    // Keep the lowest skirts clear of the stand even on a short, broad tree.
                    double y = level + Jitter(unit * 2) - Min(0, delta) * .73 - Max(0, delta)*.28;
                    y = Clamp(y, start, crown - 1);
                    Bough(a, y, len, Clamp(delta, start - y - unit * 3, crown - y - 1), t);
                }
            }
            // Terminal leader and the new growth around it.
            double leader = Min(crown - start, Max(4 * unit, (crown - start) * 1.35 / tiers));
            Stroke(Up * (crown - leader), Up * crown, Green, unit * 1.8, .25);
            for (int j = 0; j < 9; j++)
                Stroke(Up * (crown - leader * (1 - .055*j)),
                    Radial(phase + j*2.4) * Min(radius*.22, leader*.38) * (1 - j*.08)
                    + Up * (crown - leader * (.5 - j*.045)), Tip, unit * 1.35, .5);
        }

        void Bough(double angle, double y, double len, double rise, double t)
        {
            V dir = Radial(angle), side = Radial(angle + PI / 2);
            double swing = Jitter(.11), curl = habit.Curl * len;
            V Branch(double f) => dir * (len * f) + side * (swing * len * f * f) +
                Up * Clamp(y + f * (rise - curl * (1 - f)), Max(1, start * .63), crown);
            bool pine = style == "Scots pine";
            double thick = Max(1, (1 - .44 * t) * habit.Spread * (unit * 2.2 + .35) * Sqrt(density));
            int sections = Max(3, R(len * (.28 + .12 * density) / Max(.8, unit)));
            double fan = Min(len * .51, 16 * unit) * habit.Spread;
            for (int i = 0; i < sections; i++)
            {
                double f = (double)i / sections;
                V root = Branch(f), next = Branch((i + 1.0) / sections);
                bool bare = f < (pine ? .40 : .13);
                double size = bare ? thick * .48 : thick * (1.16 - .65 * f);
                Stroke(root, next, bare ? Wood : f < .53 ? Dark : Green, size, size * .96);
                if (bare) continue;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    double span = fan * Sqrt(1 - f) * (1 + Jitter(.18));
                    double reach = Min(len * (1 - f) * .74, span * (.68 + Jitter(.21)));
                    double drop = habit.Hang * Min(len, unit * 28) * (.6 + Jitter(.28));
                    double dy = span * ((pine ? .52 : .19) + Jitter(.30)) - drop;
                    V end = root + dir * reach + side * (sign * span * (pine ? .75 : .93))
                        + Up * Clamp(dy, Max(1, start * .60) - root.Y, crown - root.Y);
                    V mid = (root + end) * .5 + Up * Min(drop * .32, (crown - Max(root.Y, end.Y)) * .5);
                    byte color = growth.Next(5) == 0 ? Dark : Green;
                    double w = thick * (.83 + Jitter(.18));
                    Stroke(root, mid, color, w * 1.12, w, .85);
                    Stroke(mid, end, growth.Next(3) == 0 ? Tip : Green, w, w * (pine ? .85 : .37));
                    // Split the sprays into little upturned shoots, or trailing branchlets.
                    if (growth.NextDouble() < density * .87)
                    {
                        V fork = mid + dir * (span * .49) + side * (span * sign * .12);
                        double liftEnd = span * (pine ? .53 : .34) - drop * .84;
                        fork += Up * Clamp(liftEnd, Max(1, start * .58) - mid.Y, crown - mid.Y);
                        Stroke(mid, fork, growth.Next(2) == 0 ? Green : Tip, w * .87, w * .36);
                    }
                }
            }
        }

        void Snowfall()
        {
            if (snow == 0) return;
            int depth = Max(1, R(unit * (1 + snow * .018)));
            for (int y = crown - 1; y >= 1; y--)
                for (int x = -center; x <= center; x++)
                {
                    byte[] row = rows[y * side + x + center];
                    if (row == null) continue;
                    for (int z = -center; z <= center; z++)
                    {
                        byte c = row[z+center];
                        if (c < Dark || c > Tip || Get(x,y+1,z) != 0) continue;
                        double patch = Sin(x * .45 / unit + seed) + Cos(z * .49 / unit);
                        double cover = .5 + (patch + Sin((x+z+y) * .32 / unit) + Cos(y*.63/unit)) * .125;
                        if (cover > snow * .01) continue;
                        for (int j = 1; j <= depth && y+j <= crown; j++)
                        {
                            if (Get(x,y+j,z) != 0) break;
                            Put(x, y+j, z, Snow);
                        }
                    }
                }
        }


        // Cylindrical depth map of the finished branches. Each nonempty bin
        // stores a real attachment voxel, including on irregular, open trees.
        readonly record struct Hook(V Point, double Radius, double Angle);
        readonly List<Hook> hooks = new List<Hook>();

        void FindHooks()
        {
            int bins = Max(24, R(radius * 3));
            var rim = new Hook[bins];
            // X and Z determine the angle for every layer of the tree.
            var bin = new int[side * side];
            double minRadius = Max(2, radius * .075);
            for (int x = -center; x <= center; x++)
            for (int z = -center; z <= center; z++)
                bin[(x+center)*side + z+center] = Sqrt(x*x + z*z) < minRadius
                    ? -1 : R((Atan2(z, x) / Tau + .5) * bins) % bins;
            for (int y = Max(1, start - R(4 * unit)); y < crown; y++)
            {
                Array.Clear(rim);
                for (int x = -center; x <= center; x++)
                {
                    byte[] row = rows[y * side + x + center];
                    if (row == null) continue;
                    for (int z = -center; z <= center; z++)
                    {
                        byte c = row[z+center];
                        if (c < Dark || c > Snow) continue;
                        int k = bin[(x+center)*side + z+center];
                        if (k < 0) continue;
                        double r = Sqrt(x*x + z*z);
                        if (r > rim[k].Radius) rim[k] = new Hook(new V(x,y,z), r, Atan2(z, x));
                    }
                }
                foreach (Hook hook in rim) if (hook.Radius > 0) hooks.Add(hook);
            }
        }

        Hook OuterBranch(double angle, double y)
        {
            double best = double.NegativeInfinity;
            Hook result = default;
            foreach (Hook hook in hooks)
            {
                double dy = Abs(hook.Point.Y - y);
                double da = Abs(angle - hook.Angle);
                da = Min(da, Tau - da);
                double score = hook.Radius - 1.25 * dy - 1.2 * da * Max(radius * .28, hook.Radius);
                if (score <= best) continue;
                best = score;
                result = hook;
            }
            return result;
        }

        readonly List<V> stringPoints = new List<V>();

        // The branch determining the outside of a loop can be several tiers
        // away on an open pine. Tie the string to the closest actual spray.
        void Tie(V point, Hook outer, bool required)
        {
            V anchor = outer.Point;
            double distance = (point - anchor).Length;
            if (distance > 3 * unit)
            {
                foreach (Hook hook in hooks)
                {
                    if (Abs(point.Y - hook.Point.Y) >= distance) continue;
                    double d = (point - hook.Point).Length;
                    if (d < distance)
                    {
                        distance = d;
                        anchor = hook.Point;
                    }
                }
            }
            if (required || distance <= Max(3, 6 * unit))
                Stroke(anchor, point, distance > 4 * unit ? Wire : Metal);
        }

        void Garland(string type)
        {
            if (type == "None") return;
            int rows = Min(Value("turns", 3, 1, 7), Max(1, (crown - start) / 7));
            bool loops = type == "Festoon", ribbon = type == "Ribbon", beads = type == "Beads";
            double first = decor.NextDouble() * Tau;
            double wire = ribbon ? Max(1, unit * 1.15) : unit * .55;
            int segments = 6 * Clamp(R(radius * .10), 3, 8);
            var bulbs = new List<(V Point, double Size, byte Color)>();
            for (int row = 0; row < (loops ? rows : 1); row++)
            {
                int n = loops ? segments : rows * segments;
                var knots = new (Hook Hook, double Angle, double Y)[n+1];
                for (int i = 0; i <= n; i++)
                {
                    double f = (double)i / n;
                    double a = (first + Tau * i / segments) % Tau;
                    if (a > PI) a -= Tau;
                    double t = loops ? (row + .55) / rows : .06 + .79 * f;
                    double y = start + (crown - start) * t;
                    if (loops) y += Min(radius * .10, (crown - start) * .23 / rows) * Cos(Tau * f * 6);
                    knots[i] = (OuterBranch(a, y), a, y);
                }
                V prev = default;
                double gap = 0;
                for (int i = 0; i <= n; i++)
                {
                    // Span gaps between sparse boughs instead of folding the ribbon inward.
                    var (hook, a, y) = knots[i];
                    double left = knots[i > 0 ? i-1 : loops ? n-1 : 0].Hook.Radius;
                    double right = knots[i < n ? i+1 : loops ? 1 : n].Hook.Radius;
                    double reach = Max(hook.Radius - .6*unit, (left + 2*hook.Radius + right) * .25);
                    V point = (Radial(a) * (reach + wire + .8) +
                        Up * (y + Clamp((hook.Point.Y - y)*.18, -unit, unit))).RoundToGrid();
                    if (i % 3 == 0) Tie(point, hook, i == 0 || i == n);
                    if (i > 0)
                    {
                        V d = point - prev;
                        int steps = Max(1, R(d.Length));
                        V last = prev;
                        for (int j = 1; j <= steps; j++)
                        {
                            V next = prev + d * ((double)j / steps);
                            if (ribbon)
                            {
                                int width = Max(1, R(unit * 2));
                                for (int k = -width; k <= width; k++)
                                    Stroke(last + Up*k, next + Up*k, Abs(k) == width ? Metal : Light, wire, wire, .55);
                            }
                            else
                            {
                                Stroke(last, next, beads || loops ? Metal : Wire, wire, wire);
                                gap -= (next - last).Length;
                                if (gap <= 0)
                                {
                                    double bulb = Max(1, unit * (beads ? 1.72 : 1.44));
                                    byte glass = beads ? (decor.Next(2) == 0 ? Light : Metal)
                                        : decor.Next(3) == 0 ? (byte)decor.Next(Red, Fourth + 1) : Light;
                                    bulbs.Add((next, bulb, glass));
                                    gap += Max(3, unit * (beads ? 3.8 : 6.2));
                                }
                            }
                            stringPoints.Add(next);
                            last = next;
                        }
                    }
                    prev = point;
                }
            }
            foreach (var bulb in bulbs) Oval(bulb.Point, bulb.Size, bulb.Size, bulb.Color);
        }

        void Bow(V pos, V across, double r, byte color)
        {
            foreach (int sign in new[] { -1, 1 })
            {
                V wing = across * (sign * r);
                Stroke(pos, pos + wing * .87 + Up * (r * .23), color, r * .22, r * .61);
                V tail = pos + wing * .60 - Up * r;
                Stroke(pos, tail, color, r * .19, r * .25);
                Stroke(tail, tail + wing * .25 - Up * (.17*r), color, r * .25, r * .18);
            }
            Oval(pos, r * .40, r * .44, Metal);
        }

        void Toy(V at, V outward, double r, string type, byte color, int pattern)
        {
            V across = new V(-outward.Z, 0, outward.X);
            int m = Max(1, R(r));
            if (type == "Bows")
            {
                Bow(at, across, Max(1.4, r * .94), color);
                return;
            }
            for (int y = -m; y <= m; y++)
            {
                double t = (double)y / m;
                double w = type switch
                {
                    "Drops" => r * (.76 - .59 * Abs(t)),
                    "Bells" => r * (t < -.6 ? 1.02 : .75 - .23*t - .19*t*t),
                    _ => (m + .22) * Sqrt(Max(.12, 1 - t*t*.93))
                };
                bool stripe = type == "Bells" ? y == -m : m >= 3 && pattern == 0 && y == 0;
                Oval(at + Up*y, w, 0, stripe ? Metal : color);
            }
            if (type == "Drops") Stroke(at - Up*m, at - Up*R(m*1.72), color, r*.30, .3);
            if (type == "Bells") Oval(at - Up*(m+1), r*.30, r*.32, Metal);
            Oval(at + Up*(m+1), r*.38, r*.22, Metal);
            if (m >= 2)
            {
                V glint = at + Up*Max(1, R(m*.4)) + (outward * .84 - across * .38) * (type == "Baubles" ? r : r*.58);
                Stroke(at + Up*Max(1, R(m*.4)), glint, color);
                Oval(glint, r * .21, r * .21, Light);
            }
        }

        void Ornaments(string type)
        {
            int amount = Value("amount", 100, 0, 200);
            if (type == "None" || amount == 0) return;
            double size = Max(1.1, unit * 3.5 * Value("size", 100, 60, 165) / 100);
            int target = Max(1, R(amount * .01 * radius * (crown - start) / (6.3 * size * size)));
            var placed = new List<(V Center, double Size)>();
            string[] mix = { "Baubles", "Baubles", "Drops", "Bells", "Baubles", "Bows" };
            for (int i = 0; i < target * 25 && placed.Count < target; i++)
            {
                Hook hook = hooks[decor.Next(hooks.Count)];
                double t = (hook.Point.Y - start) / (crown - start);
                if (t > .89 || hook.Radius < radius * Pow(1-t, habit.Taper) * .66) continue;
                double r = Max(1, Round(size * (.85 + .38 * decor.NextDouble() - .25*t)));
                V dir = Radial(hook.Angle);
                string kind = type == "Assorted" ? mix[placed.Count % mix.Length] : type;
                V at = (hook.Point + dir * (r + .85) - Up * (kind == "Bows" ? 0 : r + 1)).RoundToGrid();
                if (at.Y < 2*r + 1 || at.Y + r + 1 >= crown) continue;
                if (Max(Abs(at.X), Abs(at.Z)) + 1.6*r + 1 > center) continue;
                // Reject recessed locations and leave room for the cord, the garland and adjacent ornaments.
                V check = at + dir * (r + 1);
                if (Get(R(at.X),R(at.Y),R(at.Z)) != 0 ||
                    Get(R(check.X),R(at.Y),R(check.Z)) != 0) continue;
                bool clear = true;
                foreach (var other in placed)
                    if ((other.Center - at).Length < (r + other.Size) * 1.53 + 1) { clear = false; break; }
                if (!clear) continue;
                foreach (V bulb in stringPoints)
                    if ((bulb - at).Length < r + 2*unit + 1) { clear = false; break; }
                if (!clear) continue;
                placed.Add((at, r));
                Stroke(hook.Point, at + Up * (kind == "Bows" ? 0 : r), Metal);
                byte color = (byte)(Red + decor.Next(4));
                Toy(at, dir, r, kind, color, decor.Next(3));
            }
        }


        void Top()
        {
            if (topper == "None") return;
            int space = h - 1 - crown;
            int r = (space - 1) / 2;
            V mid = Up * (h - 1 - r);
            Stroke(Up*crown, mid, Metal, unit*1.24, unit);
            if (topper == "Finial")
            {
                V globe = Up * (crown + R(space * .36));
                Stroke(globe, Up*(h-1), Metal, r*.44, .23);
                Oval(globe, r*.62, r*.62, Red);
                Oval(globe, r*.66, r*.13, Metal);
                Oval(globe + Up*(r*.87), r*.31, r*.31, Light);
            }
            else if (topper == "Bow")
            {
                Bow(mid, Radial(0), r, Red);
                Stroke(mid, Up * (h-1), Metal, unit, .3);
                Oval(Up * (h-1), .5, 0, Light);
            }
            else if (r == 3)
            {
                bool ice = topper == "Snowflake";
                string[] pixels = ice
                    ? new[] { "#..#..#", ".#.#.#.", "..###..", "#######", "..###..", ".#.#.#.", "#..#..#" }
                    : new[] { "...#...", "...#...", "..###..", "#######", ".#####.", "..###..", ".#...#." };
                for (int row = 0; row < 7; row++)
                    for (int col = 0; col < 7; col++)
                    {
                        if (pixels[row][col] != '#') continue;
                        V end = mid + new V(col-3, 3-row, 0);
                        Stroke(mid, end, ice ? Snow : Metal);
                    }
                Oval(mid, 1, 0, ice ? Accent : Light);
            }
            else if (topper == "Snowflake")
            {
                for (int i = 0; i < 6; i++)
                {
                    double a = i * Tau / 6;
                    V arm = new V(Sin(a), Cos(a), 0);
                    Stroke(mid, mid + arm*r, Snow, unit * 1.25, unit * .6);
                    foreach (int sign in new[] { -1, 1 })
                    {
                        V twig = new V(Sin(a + sign*.96), Cos(a + sign*.96), 0);
                        V fork = mid + arm * (r*.56);
                        Stroke(fork, fork + twig*(r*.42), Snow, unit*.85, .5);
                    }
                }
                Oval(mid, r*.27, r*.27, Accent);
            }
            else
            {
                // Fill ten triangular facets. The raised central ridge catches the light.
                V Corner(int i)
                {
                    double a = i * PI / 5;
                    return mid + new V(Sin(a), Cos(a), 0) * (i % 2 == 0 ? r : .45*r);
                }
                for (int i = 0; i < 10; i++)
                {
                    V a = Corner(i), b = Corner(i+1);
                    for (int j = 0; j <= 2*r; j++)
                    {
                        double f = j / (2.0*r);
                        V left = mid + (a-mid)*f, right = mid + (b-mid)*f;
                        int depth = R((1-f) * r*.31);
                        for (int z = -depth; z <= depth; z++)
                        {
                            V offset = new V(0,0,z);
                            Stroke(left + offset, right + offset, i%2 == 0 ? Light : Metal);
                        }
                    }
                }
                Oval(mid, r*.37, r*.22, Metal);
                Stroke(mid + new V(0,0,-R(.39*r)), mid + new V(0,0,R(.39*r)), Light, r*.14, r*.14);
            }
        }

        readonly record struct Run(int From, int To, byte Color);

        void EmitRows()
        {
            // Count each compressed run once, weighted by its actual width and
            // height, instead of visiting every expanded row twice at 16K.
            var packed = new Run[rows.Length][];
            var runs = new List<Run>();
            int left = side, right = 0;
            long count = 0;
            for (int i = 0; i < rows.Length; i++)
            {
                byte[] row = rows[i];
                if (row == null) continue;
                left = Min(left, i % side);
                right = Max(right, i % side + 1);
                int x = i % side, y = i / side;
                long area = (edge[x+1] - edge[x]) * (Min(height, edge[y+1]) - edge[y]);
                runs.Clear();
                for (int z = 0; z < side;)
                {
                    int first = z;
                    byte color = row[z++];
                    while (z < side && row[z] == color) z++;
                    if (color == 0) continue;
                    runs.Add(new Run(edge[first], edge[z], color));
                    count += area * (edge[z] - edge[first]);
                }
                packed[i] = runs.ToArray();
                rows[i] = null;
            }

            GeneratorTools.CheckVoxelBudget(count, budget);
            // The parallel row callback only reads immutable tables.
            var index = new int[edge[edge.Length - 1]];
            for (int i = 0; i < edge.Length - 1; i++)
                Array.Fill(index, i, edge[i], edge[i+1] - edge[i]);
            shape.FillRows(edge[left], 0, edge[right], height, (x, y, target) =>
            {
                Run[] line = packed[index[y] * side + index[x]];
                if (line == null) return;
                foreach (Run run in line) target.Add(run.From, run.To, run.Color);
            });
        }

#if AUTOCHISEL_WEB
        List<double> plan;

        // Decide branch order and hooks once, using the game's seeded RNG.
        // Workers rasterize disjoint height bands in that same stroke order.
        public double[] Plan()
        {
            if (h < 384) return Array.Empty<double>();
            Palette();
            Foot();
            plan = new List<double> { side, h };
            Grow();
            double[] result = plan.ToArray();
            plan = null;
            return result;
        }

        // Each nonempty row has a little-endian index, start and length.
        // Zeroes inside the interval leave any pre-existing trunk intact.
        public void Apply(byte[] band)
        {
            for (int pos = 0; pos < band.Length;)
            {
                int index = BitConverter.ToInt32(band, pos);
                int start = BitConverter.ToUInt16(band, pos + 4);
                int size = BitConverter.ToUInt16(band, pos + 6);
                pos += 8;
                var src = band.AsSpan(pos, size);
                pos += size;
                bool existing = rows[index] != null;
                var dst = (rows[index] ??= new byte[side]).AsSpan(start, size);
                if (!existing && !checkDuringGrowth) { src.CopyTo(dst); continue; }
                int added = 0;
                for (int i = 0; i < size; i++)
                    if (src[i] != 0)
                    {
                        if (dst[i] == 0) added++;
                        dst[i] = src[i];
                    }
                if (checkDuringGrowth)
                {
                    minimumCount += (long)added * alignment * alignment * Min(alignment, height-edge[index / side]);
                    if (minimumCount > budget) GeneratorTools.CheckVoxelBudget(minimumCount, budget);
                }
            }
        }
#endif
        public GeneratedShape Build()
        {
            Palette();
            Foot();
            Grow();
            return Finish();
        }

        public GeneratedShape Finish()
        {
            Snowfall();
            if (decorated)
            {
                FindHooks();
                if (hooks.Count != 0)
                {
                    Garland(p.GetString("garland", "Lights"));
                    Ornaments(p.GetString("toys", "Assorted"));
                }
                Top();
            }
#if AUTOCHISEL_WEB
            if (alignment >= 16 && edge[h] == height)
                return BlockGrid.Build(shape, rows, side, edge, budget);
#endif
            EmitRows();
            return shape;
        }
    }
}

