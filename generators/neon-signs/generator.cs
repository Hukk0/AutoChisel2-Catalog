using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class NeonGenerator : IShapeGenerator
{
    public string Name => "Neon";
    public string DisplayName => Lang.L("Neon signs", "Неоновые вывески");
    public string Description => Lang.L(
        "Signs of glowing tubes: any words and forty-five drawings from a coffee cup and a flamingo to a rocket and a skull. A frame of tube, an arrow with bulbs, a board, glass or bricks behind, chains, posts or a bracket, a cable with a plug. Some tubes may be burnt out.",
        "Вывески из светящихся трубок: любые слова и сорок пять рисунков от чашки кофе и фламинго до ракеты и черепа. Рамка из трубки, стрелка с лампочками, доска, стекло или кирпич сзади, цепи, столбы или кронштейн, провод с вилкой. Часть трубок может не гореть.");

    // a drawing of 16 x 16: colour (1 2 3) and L line, S smooth line, C closed smooth line, O ellipse (centre, radii), A arc (centre, radii, from, to in degrees), D dot; y goes up
    static readonly string[] Signs = {
        "Text|Words|Надпись|", "Coffee|Coffee|Кофе|1L 3,9 3,3 5,1 9,1 11,3 11,9 3,9|1S 11,8 14,8 14,4 11,4|2S 5,11 6,12.5 5,14 6,15.5|2S 8.5,11 9.5,12.5 8.5,14 9.5,15.5|3L 1,0 13,0",
        "Cocktail|Cocktail|Коктейль|1L 1,14 8,7 15,14 1,14|1L 8,7 8,1|1L 4,0 12,0|2O 11,12 1.5,1.5|3L 11,14 14,16|2L 4,12 12,12", "Beer|Beer|Пиво|1L 3,11 3,0 11,0 11,11|1S 11,9 14.5,9 14.5,3 11,3|2C 2,12 3.5,15 6,14.4 8,16 10,14.4 12,14 12,11.6 8,11 5,10.8|3L 5.5,2 5.5,8|3L 8.5,2 8.5,8",
        "Pizza|Pizza|Пицца|1L 2,13 8,0 14,13|2S 1,13 4,15 8,15.7 12,15 15,13|1S 2,13 8,14 14,13|3O 8,10.5 1.5,1.5|3O 6.5,6.5 1,1|3O 9.5,6 1,1", "Burger|Burger|Бургер|1S 1,10 2,14 8,15.5 14,14 15,10|1L 1,10 15,10|2S 1,7.5 3,6.5 5,8 7,6.5 9,8 11,6.5 13,8 15,7|3L 1,5 15,5|1S 1,3.5 2,1 4,0 12,0 14,1 15,3.5|1L 1,3.5 15,3.5|2D 5,13|2D 8,14|2D 11,13",
        "Ice|Ice cream|Мороженое|1L 4,7 8,-0 12,7|1L 4,7 12,7|2S 3,8 3.4,12 8,12.6 12.6,12 13,8|3S 5,12.5 5,15 8,16 11,15 11,12.5|1L 6,4 9.6,7|1D 8,3", "Donut|Doughnut|Пончик|1O 8,8 7.5,7.5|1O 8,8 2.5,2.5|2D 4,11|3D 7,13|2D 11,12|3D 13,8|2D 11,4|3D 7,3|2D 3,6", "Sushi|Fish|Рыба|1C 0.5,8 4,11.6 8,12 12,9.4 13,8 12,6.6 8,4 4,4.4|1L 12,8 15.5,12 15.5,4 12,8|2D 3.6,9|2S 6,11.5 7,8 6,4.5|3L 9,8 11,8",
        "Ramen|Noodle bowl|Миска лапши|1S 1,8 2,3 5,0.6 11,0.6 14,3 15,8|1L 0.5,8 15.5,8|2S 3,9.5 5,11.5 7,9.5 9,11.5 11,9.5 13,11.5|3L 6,12 14,16|3L 8,11 15.5,14|2L 5,0 11,0", "Cherry|Cherries|Вишенки|1O 4,3.5 3.4,3.4|1O 12,4.5 3.4,3.4|2S 4.5,7 6,12 10,15.5|2S 12,8 11.6,12 10,15.5|2C 10,15.5 13,16 15.5,13.6 13,12.8", "Cake|Cake|Торт|1L 2,0 14,0 14,7 2,7 2,0|2S 2,7 4,5 6,7 8,5 10,7 12,5 14,7|3L 5,8 5,11|3L 8,8 8,11|3L 11,8 11,11|2D 5,13|2D 8,13|2D 11,13|1L 0,0 16,0",
        "Heart|Heart|Сердце|1C 8,0.5 1.5,7 0.6,11 3,14.6 6,14.4 8,11.8 10,14.4 13,14.6 15.4,11 14.5,7", "Star|Star|Звезда|1L 8,16 10,10.4 16,10.4 11.2,6.6 13,0.6 8,4.2 3,0.6 4.8,6.6 0,10.4 6,10.4 8,16", "Bolt|Lightning|Молния|1L 10,16 3,7 7.5,7 5,0 13,9.4 8.5,9.4 10,16", "Moon|Moon and stars|Луна и звёзды|1S 10,15.6 4,14 1,8 4,2 10,0.4|1S 10,15.6 6.6,11 6.6,5 10,0.4|2L 12.5,14 12.5,10|2L 10.5,12 14.5,12|3L 14,6 14,3|3L 12.5,4.5 15.5,4.5", "Sun|Sun|Солнце|1O 8,8 3.5,3.5|2L 8,13 8,16|2L 8,3 8,0|2L 13,8 16,8|2L 3,8 0,8|2L 11.6,11.6 14,14|2L 4.4,11.6 2,14|2L 11.6,4.4 14,2|2L 4.4,4.4 2,2",
        "Rainbow|Rainbow|Радуга|1A 8,3 7.5,11 0,180|2A 8,3 5.5,8.4 0,180|3A 8,3 3.5,5.8 0,180|4C -1,1 -0.4,3 2,3.8 4,2.6 4,0.6 1,0|4C 12,0.6 12,2.6 14,3.8 16.4,3 17,1 15,0", "Cactus|Cactus|Кактус|1S 6,0 6,13 8,15.6 10,13 10,0|1S 6,6 2.6,6 2,8 2,11|1S 6,3.6 1,3.6 0,6 0,11 1,12 2,11|1S 10,8 13,8 13.6,10 13.6,13|1S 10,5.6 15,5.6 16,8 16,13 14.8,14 13.6,13|2D 8,3|2D 8,6|2D 8,9|3L 3,0 13,0", "Palm|Palm|Пальма|2S 7,0 7.4,5 9,10|2S 9.4,0 9.4,5 10,10|1S 9,10 5,12.6 1,9.4|1S 9,10 7,14.6 2.6,14|1S 9,10 11,15.4 15,14.4|1S 9,10 13,12.4 16,9|3S 0,0 5,1 11,0 16,1", "Flamingo|Flamingo|Фламинго|1C 5,7 8,5.6 12,6.4 15,9 11,10.6 7,10|1S 5.4,8 3,10.4 5,13 5.6,15 4,16 2.4,15|3L 2.4,15 1,13|2L 9,6 9,0 7,0|2L 10.5,6 10.5,3 7,3",
        "Flower|Flower|Цветок|1O 8,14 1.8,1.8|1O 11.2,11.6 1.8,1.8|1O 4.8,11.6 1.8,1.8|1O 10,8.4 1.8,1.8|1O 6,8.4 1.8,1.8|2D 8,11.2|2D 8,10.4|3L 8,6.4 8,0|3C 8,2 11,5.4 14,5 12,2.4|3C 8,1 5,4.4 2,4 4,1.4", "Rose|Rose|Роза|1C 3.6,13 5,8.6 8,7 11,8.6 12.4,13 10,15.6 8,14.6 6,15.6|1S 5.6,12.6 8,10.6 10.4,12.6|1D 8,12.4|2L 8,7 8,0|2C 8,3 11,6 14,5.4 11.4,2.8|2C 8,1.6 5.4,4.4 2.6,4 4.8,1.4", "Mushroom|Mushroom|Гриб|1S 1,8 2,13 8,16 14,13 15,8|1L 1,8 15,8|2S 5.6,8 6,3 5,0|2S 10.4,8 10,3 11,0|2L 5,0 11,0|3O 5,11.6 1.2,1.2|3O 10.6,12 1.6,1.6",
        "Cat|Cat|Кот|1L 2,7 2,15.6 5.6,12.4 10.4,12.4 14,15.6 14,7|1S 14,7 12,2 8,1 4,2 2,7|2D 5.4,8|2D 5.4,9|2D 10.6,8|2D 10.6,9|3L 7.4,6 8.6,6|3S 6,4 7,3.4 8,5 9,3.4 10,4|2L -1,6 1.4,5.6|2L 14.6,5.6 17,6", "Skull|Skull|Череп|1C 1,10 3,14.6 8,16 13,14.6 15,10 13.4,5.6 8,4.4 2.6,5.6|1L 4,5 4,0 12,0 12,5|1L 6.6,0 6.6,3|1L 9.4,0 9.4,3|2O 5,9.6 1.7,1.7|2O 11,9.6 1.7,1.7|2L 7.4,6.6 8.6,6.6", "Ghost|Ghost|Привидение|1S 2,0.6 2,10 4,14.6 8,16 12,14.6 14,10 14,0.6|1S 2,0.6 4,2.6 6,0.6 8,2.6 10,0.6 12,2.6 14,0.6|2L 5.6,9 5.6,11|2L 10.4,9 10.4,11|3O 8,6 1,1", "Butterfly|Butterfly|Бабочка|1C 8,9 4,15.6 0.6,14 1,9.6 5,8|1C 8,9 12,15.6 15.4,14 15,9.6 11,8|2C 8,8 4,7 1.6,4 4,0.6 7,4|2C 8,8 12,7 14.4,4 12,0.6 9,4|3L 8,3 8,12|3S 8,12 7,15 5.6,16|3S 8,12 9,15 10.4,16", "Dino|Dinosaur|Динозавр|1L 9,15 15,15 15,11 11,11 11,9 13,9|1L 9,15 8,14 8,9 5,6 2,6 0,10|1L 0,10 0,5 4,2 4,0 6,0 6,2 8,2 8,0 10,0 10,4 11,6 11,9|2D 10.6,13|3L 12,11 12,12",
        "Planet|Planet|Планета|1O 8,8 5,5|2S 3.6,7 0,4 1,3 8,6 15,11 16,13 14.6,13.4 11.8,11.6|3D 2,14|3D 14,2|3D 13,15|3D 1,11", "Rocket|Rocket|Ракета|1S 5,3 5,10 8,16 11,10 11,3|1L 5,3 11,3|2O 8,9.4 1.5,1.5|2L 5,6 2,3 2,1 5,3|2L 11,6 14,3 14,1 11,3|3S 6.4,3 6.4,1 8,-1 9.6,1 9.6,3", "Ufo|Flying saucer|Летающая тарелка|1C 0.5,9 4,11.6 12,11.6 15.5,9 12,6.6 4,6.6|2S 4.6,11.6 5,14.6 8,16 11,14.6 11.4,11.6|3L 5,6 2,0|3L 11,6 14,0|3L 8,5.6 8,0|2D 4,9|2D 8,8.6|2D 12,9", "Eye|Eye|Глаз|1S 0,8 4,12 8,13.4 12,12 16,8|1S 0,8 4,4 8,2.6 12,4 16,8|2O 8,8 3.4,3.4|3D 8,8|3D 8,9|1L 8,14.6 8,16|1L 3,13 2,15|1L 13,13 14,15",
        "Music|Notes|Ноты|1O 3,2.4 2.5,2|1O 12,3.4 2.5,2|1L 5.4,3 5.4,14 14.4,15.6 14.4,4|2L 5.4,11.4 14.4,13", "Guitar|Guitar|Гитара|1C 1,4 3,7.6 5.6,7.2 7,9 9,8.8 9.6,6.6 7.8,5.2 8,2.6 5,0.6 2,1.4|2L 8.6,7.8 13.4,13|2L 12.6,14.4 15.6,15.6 14.6,12.4|3O 5.4,4.6 1.2,1.2", "Mic|Microphone|Микрофон|1O 10.6,11.4 4.4,4.4|1L 7.6,8.6 0.6,0.6 2.4,-0 9.6,7|2L 8,12 13,12|2L 10.6,8 10.6,15|3S 1,0 4,-1 7,1 11,-1 15,1", "Game|Gamepad|Геймпад|1C 2.4,12 6,11 10,11 13.6,12 15.8,6 14.6,1.8 11,5 5,5 1.4,1.8 0.2,6|2L 4.4,10 4.4,6.6|2L 2.7,8.3 6,8.3|3D 10.4,8|3D 13,8|3D 11.7,9.4|3D 11.7,6.8", "Vinyl|Record|Пластинка|1O 8,8 7.6,7.6|2O 8,8 2.8,2.8|3D 8,8|1A 8,8 5.2,5.2 20,70|1A 8,8 5.2,5.2 200,250", "Phones|Headphones|Наушники|1A 8,8 7,7.6 0,180|2C 0,7 0,2 2,1 4,2 4,7 2,8|2C 12,7 12,2 14,1 16,2 16,7 14,8",
        "Scissors|Scissors|Ножницы|1O 3.4,3 2.6,2.6|1O 12.6,3 2.6,2.6|2L 5,5 13,16|2L 11,5 3,16|3D 8,9", "Bed|Bed|Кровать|1L 0,14 0,0|1L 0,3 16,3 16,0|1S 16,3 16,7 13,8 6,8|2C 1.6,5 1.6,7.6 5,7.6 5,5|3L 8,11 11,11 8,14 11,14|3L 13,13 15,13 13,15.4 15,15.4", "Bike|Bicycle|Велосипед|1O 3,3.6 3.4,3.4|1O 13,3.6 3.4,3.4|2L 3,3.6 5.6,9.6 11,9.6 7.4,3.6 3,3.6|2L 7.4,3.6 5,11|2L 13,3.6 10.6,12 13,12.6|3L 3.6,11.4 6.4,11.4", "Anchor|Anchor|Якорь|1O 8,14.2 1.6,1.6|1L 8,12.4 8,0|2L 4,10 12,10|1S 1,6 2,2 8,0 14,2 15,6|1L 0,4 1,6 3,5|1L 13,5 15,6 16,4", "Crown|Crown|Корона|1L 1,3 1,12 5,8 8,14 11,8 15,12 15,3 1,3|2L 1,0.6 15,0.6|3D 1,14|3D 8,16|3D 15,14|3D 8,5.4", "Diamond|Diamond|Бриллиант|1L 4,14 12,14 16,9.4 8,0 0,9.4 4,14|2L 0,9.4 16,9.4|2L 8,0 5,9.4 8,14 11,9.4 8,0", "Dice|Dice|Кости|1L 0,5 7,2 10,9 3,12 0,5|2D 3,6|2D 5,7|2D 7,8|3L 9,14 15,14 15,8 11,8|3D 13,11", "Cross|Pharmacy|Аптека|1L 5.4,0 10.6,0 10.6,5.4 16,5.4 16,10.6 10.6,10.6 10.6,16 5.4,16 5.4,10.6 0,10.6 0,5.4 5.4,5.4 5.4,0|2L 8,3 8,13|2L 3,8 13,8",
        "Peace|Victory hand|Знак победы|1L 4,0 3.4,5 4,8 2.6,15 4.6,16 6.6,9.6 8,9.6 10.4,16 12.4,15 10.6,8.6|1S 10.6,8.6 13,8 12.4,5 11,0|1L 4,0 11,0|2S 4.4,7 7,8 10,7.4 8,5 6,6", "Lips|Lips|Губы|1C 0.4,8.6 4,12 6.4,12.8 8,11.6 9.6,12.8 12,12 15.6,8.6 12,4.6 8,3.4 4,4.6|2S 0.4,8.6 4,8.8 8,8 12,8.8 15.6,8.6", "Arrow|Arrow|Стрелка|1L 0,10.6 9,10.6 9,14.6 16,8 9,1.4 9,5.4 0,5.4 0,10.6|2L 3,8 12,8" };
    static readonly string[] FramesList = { "None|None|Нет", "Box|Rounded frame|Скруглённая рамка", "Double|Double frame|Двойная рамка", "Round|Circle|Круг", "Arrow|Arrow with bulbs|Стрелка с лампочками", "Bulbs|Bulbs around|Лампочки по кругу", "Lines|Lines above and below|Линии сверху и снизу", "Burst|Rays|Лучи" };
    static readonly string[] Backs = { "Board|Black board|Чёрная доска", "Glass|Glass|Стекло", "Shape|Board cut to shape|Доска по контуру", "Brick|Brick wall|Кирпичная стена", "Wood|Planks|Доски", "Grid|Wire grid|Сетка", "None|None|Нет" };
    static readonly string[] Mounts = { "Wall|On a wall|На стене", "Chains|Hangs on chains|Висит на цепях", "Posts|On two posts|На двух столбах", "Stand|On a stand|На подставке", "Side|On a bracket, from the side|На кронштейне сбоку" };

    public ShapeParameter[] Parameters => new[]
    {
        Menu("kind", "Drawing", "Рисунок", Signs, 1), new ShapeParameter { Id = "text", Label = Lang.L("Words", "Надпись"), Type = ParameterType.TextInput, Default = "OPEN" }, Slider("size", "Height of the drawing, voxels", "Высота рисунка, вокс.", 17, 8, 160), Slider("tube", "Thickness of the tube, voxels", "Толщина трубки, вокс.", 1, 1, 8), Slider("letters", "Height of the words, voxels", "Высота букв, вокс.", 7, 7, 112), Check("words", "Words under the drawing", "Надпись под рисунком", false),
        Menu("main", "Colour", "Цвет", Paints), Menu("second", "Second colour", "Второй цвет", Paints), Menu("third", "Third colour", "Третий цвет", Paints), Menu("frame", "Frame", "Рамка", FramesList), Menu("back", "Behind", "Сзади", Backs), Menu("mount", "Mounting", "Крепление", Mounts), Check("glow", "Light around the tubes", "Свет вокруг трубок", true), Check("cable", "Cable with a plug", "Провод с вилкой", false), Slider("off", "Burnt out, %", "Не горит, %", 0, 0, 100), Slider("seed", "Variant", "Вариант", 1, 1, 99)
    };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var g = new Pen(); var line = Signs[a["kind"]].Split('|'); string kind = line[0], text = a.Text("text"), frame = Id(FramesList, a["frame"]), back = Id(Backs, a["back"]), mount = Id(Mounts, a["mount"]); if (text.Length == 0) text = "OPEN"; if (text.Length > 40) text = text.Substring(0, 40);
        int size = a["size"], tube = a["tube"], seed = a["seed"]; int[] own = Sets[(a["kind"] * 5 + seed - 1) % Sets.Length]; int Hue(string id, int i) => a[id] > 0 ? PaintRgb[a[id] - 1] : own[i];
        int[] rgb = { Hue("main", 0), Hue("second", 1), Hue("third", 2), 0xf2efe8 }; bool written = kind == "Text" || a.On("words");
        // the plan: 0 nothing, 1..4 tubes; the number of the tube goes to `which`
        double k = size / 17.0; int gap = Max(2, tube + 1); var rows = written ? Letters(text) : new string[0]; int unit = Max(1, (int)Round((kind == "Text" ? Max(a["letters"], size * 0.5) : a["letters"]) / 7.0)), tw = 0; foreach (var r in rows) tw = Max(tw, r.Length); tw *= unit; int th = rows.Length * unit;
        int pw = kind == "Text" ? 0 : (int)Ceiling(19 * k) + tube, ph = kind == "Text" ? 0 : (int)Ceiling(18 * k) + tube - 1, pad = frame == "None" ? Max(2, tube * 2) : frame == "Double" ? 5 * tube + 4 : frame == "Lines" || frame == "Box" ? 3 * tube + 3 : 3 * tube + 4, W, H;
        int inner = Max(pw, tw), high = ph + th + (ph > 0 && th > 0 ? gap : 0); double round = 0; if (frame == "Round" || frame == "Burst") { round = Sqrt(Sq(inner / 2.0) + Sq(high / 2.0)) * (kind == "Text" ? 1 : 0.88) + tube + 1; pad = (int)Ceiling(round) + tube + 2 + (frame == "Burst" ? Max(3, (int)(round * 0.3)) : 0); W = H = 2 * pad; }
        else { W = inner + 2 * pad; H = high + 2 * pad; }
        if (frame == "Arrow") { W += H / 2 + 2; }
        var plan = new byte[W, H]; var which = new int[W, H]; int n = 0; int left = (W - (frame == "Arrow" ? H / 2 + 2 : 0) - pw) / 2, low = (H - high) / 2 + th + (ph > 0 && th > 0 ? gap : 0);
        void Dot(double x, double y, int c) { double r = tube / 2.0; int x0 = (int)Floor(x - r + 0.5), y0 = (int)Floor(y - r + 0.5); for (int i = x0; i < x0 + tube; i++) for (int j = y0; j < y0 + tube; j++) if (i >= 0 && j >= 0 && i < W && j < H && (tube < 3 || Sq(i + 0.5 - x) + Sq(j + 0.5 - y) <= r * r + 0.5)) { plan[i, j] = (byte)c; which[i, j] = n; } }
        void Seg(double x0, double y0, double x1, double y1, int c) { double len = Max(Abs(x1 - x0), Abs(y1 - y0)); int m = Max(1, (int)Ceiling(len)); for (int i = 0; i <= m; i++) Dot(x0 + (x1 - x0) * i / m, y0 + (y1 - y0) * i / m, c); }
        double PX(double x) => left + (x + 1.5) * k + tube / 2.0; double PY(double y) => low + (y + 1) * k + tube / 2.0;
        if (kind != "Text") foreach (var part in line) { if (part.Length < 3 || !char.IsDigit(part[0]) || !char.IsUpper(part[1]) || part[2] != ' ') continue; n++; Shape(part, PX, PY, k, Seg, Dot); }
        if (written) { int x0 = left + (pw - tw) / 2, y0 = (H - high) / 2; for (int r = 0; r < rows.Length; r++) for (int i = 0; i < rows[r].Length; i++) if (rows[r][i] == '#') for (int b = 0; b < unit; b++) for (int c = 0; c < unit; c++) { int X = x0 + i * unit + b, Y = y0 + (rows.Length - 1 - r) * unit + c; if (X >= 0 && Y >= 0 && X < W && Y < H) { plan[X, Y] = (byte)(kind == "Text" ? 1 : 2); which[X, Y] = 100 + i / 6; } } }
        double cx = W / 2.0, cy = H / 2.0; n = 60; int body = frame == "Arrow" ? W - H / 2 - 2 : W; var bulbs = new List<int[]>();
        void Rounded(double d, int c) { double x0 = d + tube / 2.0, x1 = body - x0, y0 = x0, y1 = H - x0, r = Max(1, Min(H * 0.16, 6 * tube)); Seg(x0 + r, y0, x1 - r, y0, c); Seg(x0 + r, y1, x1 - r, y1, c); Seg(x0, y0 + r, x0, y1 - r, c); Seg(x1, y0 + r, x1, y1 - r, c); int m = (int)(r * 2) + 2; for (int i = 0; i <= m; i++) { double v = i * PI / 2 / m, s = r - Sin(v) * r, q = r - Cos(v) * r; Dot(x0 + s, y0 + q, c); Dot(x1 - s, y0 + q, c); Dot(x0 + s, y1 - q, c); Dot(x1 - s, y1 - q, c); } }
        switch (frame)
        {
            case "Box": Rounded(1, 2); break;
            case "Double": Rounded(1, 2); n++; Rounded(2 * tube + 2, 3); break;
            case "Lines": Seg(1 + tube / 2.0, 1 + tube / 2.0, W - 1 - tube / 2.0, 1 + tube / 2.0, 2); Seg(1 + tube / 2.0, H - 1 - tube / 2.0, W - 1 - tube / 2.0, H - 1 - tube / 2.0, 2); break;
            case "Round": case "Burst": { int m = (int)(round * 7) + 8; for (int i = 0; i < m; i++) Dot(cx + Cos(i * 2 * PI / m) * round, cy + Sin(i * 2 * PI / m) * round, 2); if (frame == "Burst") for (int i = 0; i < 16; i++) { double v = i * PI / 8, r0 = round + tube + 1, r1 = pad - 1 - tube / 2.0 - (i % 2) * Max(1, round * 0.12); Seg(cx + Cos(v) * r0, cy + Sin(v) * r0, cx + Cos(v) * r1, cy + Sin(v) * r1, 3); } break; }
            case "Arrow":
                {
                    double e = 1 + tube / 2.0, mid = H / 2.0, in0 = H * 0.2, tip = W - e, neck = body; Seg(e, H * 0.12, neck, H * 0.12, 2); Seg(e, H * 0.88, neck, H * 0.88, 2); Seg(e, H * 0.12, e, H * 0.88, 2); Seg(neck, H * 0.12, neck, e, 2); Seg(neck, H * 0.88, neck, H - e, 2); Seg(neck, e, tip, mid, 2); Seg(neck, H - e, tip, mid, 2); int st = Max(3, 2 * tube + 1); for (double x = e + st; x < neck - 1; x += st) { bulbs.Add(new[] { (int)x, (int)(H * 0.12) + tube + 1 }); bulbs.Add(new[] { (int)x, (int)(H * 0.88) - tube - 1 }); }
                    for (double t = 0.12; t < 0.94; t += st / Max(4.0, H * 0.62)) { bulbs.Add(new[] { (int)(neck + 1 + (tip - neck - 3) * t), (int)(e + tube + 2 + (mid - e - tube - 2) * t) }); bulbs.Add(new[] { (int)(neck + 1 + (tip - neck - 3) * t), (int)(H - e - tube - 2 - (mid - e - tube - 2) * t) }); } if (in0 < 0) return g.S; break;
                }
            case "Bulbs": { int st = Max(3, 2 * tube + 1), b = Max(1, tube); for (int x = b; x < W - b; x += st) { bulbs.Add(new[] { x, b }); bulbs.Add(new[] { x, H - 1 - b }); } for (int y = b + st; y < H - 1 - b; y += st) { bulbs.Add(new[] { b, y }); bulbs.Add(new[] { W - 1 - b, y }); } break; }
        }
        // how far from the tubes: for the light and for the cut board
        var far = new int[W, H]; int reach = 2 * tube + 2; for (int x = 0; x < W; x++) for (int y = 0; y < H; y++) { far[x, y] = 99; } for (int x = 0; x < W; x++) for (int y = 0; y < H; y++) if (plan[x, y] > 0) for (int i = Max(0, x - reach); i <= Min(W - 1, x + reach); i++) for (int j = Max(0, y - reach); j <= Min(H - 1, y + reach); j++) { int d = (int)Round(Sqrt(Sq(i - x) + Sq(j - y))); if (d < far[i, j]) { far[i, j] = d; if (d > 0 && plan[i, j] == 0) which[i, j] = which[x, y] * 8 + plan[x, y]; } }
        int up = mount == "Posts" ? H : mount == "Stand" ? Max(3, H / 6) : a.On("cable") ? Max(4, H / 4) : 0, zb = tube + 1, bt = back == "Brick" ? 3 : back == "Wood" ? 2 : back == "None" ? 0 : Max(1, tube); bool Lit(int id) => a["off"] == 0 || (id * 37 + seed * 11 + id * id * 5) % 100 >= a["off"]; bool glow = a.On("glow");
        byte[] lit = new byte[5], core = new byte[5], dead = new byte[5]; for (int i = 0; i < 4; i++) { lit[i + 1] = g.C(rgb[i]); core[i + 1] = g.C(Blend(rgb[i], 0xffffff, 0.55)); dead[i + 1] = g.C(Blend(Tint(rgb[i], 0.5), 0x5a5c60, 0.6)); } int board = back == "Glass" ? 0xa9d3df : back == "Brick" ? 0x8a4a3a : back == "Wood" ? 0x7a5232 : 0x1c1c20; byte wire = g.C(0x26262a), metal = g.C(0x8d9096), bulb = g.C(0xffe9a0), socket = g.C(0xcf9f35);
        bool Inside(int x, int y) { if (back == "Shape") return far[x, y] <= tube + 1; if (frame == "Round") return Sq(x + 0.5 - cx) + Sq(y + 0.5 - cy) <= Sq(round + tube + 1.5); if (frame == "Burst") return Sq(x + 0.5 - cx) + Sq(y + 0.5 - cy) <= Sq(pad); if (frame == "Arrow" && back != "Brick" && back != "Wood" && back != "Grid") return x < body + tube ? y >= H * 0.12 - 1 - tube / 2.0 && y <= H * 0.88 + tube / 2.0 || x >= body - tube && x < body + tube && true : Abs(y + 0.5 - H / 2.0) <= (H / 2.0) * (1 - (x - body - tube) / (double)(H / 2 + 2 - tube)) + 0.5; int q = Min(x, W - 1 - x) + Min(y, H - 1 - y); return q >= (back == "Brick" || back == "Wood" || back == "Grid" ? 0 : 2); }
        for (int x = 0; x < W; x++) for (int y = 0; y < H; y++)
            {
                int X = W - 1 - x - W / 2, Y = up + y; // the drawing starts on the left of the viewer
                if (plan[x, y] > 0) { int c = plan[x, y]; bool on = Lit(which[x, y]); byte ink = on ? lit[c] : dead[c]; if (back == "None") g.Box(X, Y, -tube, X + 1, Y + 1, 0, ink); else { g.Box(X, Y, -zb - (tube - 1), X + 1, Y + 1, -zb + 1, ink); if (tube > 2 && on && x > 0 && x < W - 1 && y > 0 && y < H - 1 && plan[x - 1, y] > 0 && plan[x + 1, y] > 0 && plan[x, y - 1] > 0 && plan[x, y + 1] > 0) g.Box(X, Y, -zb - tube + 1, X + 1, Y + 1, -zb - tube + 2, core[c]); } }
                if (bt == 0 || !Inside(x, y)) continue; int col = board; bool cut = false;
                switch (back)
                {
                    case "Brick": { int row = y / 3, m = (x + (row & 1) * 3) % 6; bool joint = y % 3 == 2 || m == 5; col = joint ? 0x6a625a : (row * 7 + (x + (row & 1) * 3) / 6 * 5) % 4 == 0 ? 0x7a3f32 : 0x96523f; for (int z = joint ? 1 : 0; z < bt; z++) g.Set(X, Y, z, g.C(Shine(col, x, y))); cut = true; break; }
                    case "Wood": { int row = y / 5; col = y % 5 == 4 ? 0x3f2a1a : (row * 5 + x / 9) % 3 == 0 ? 0x6a452b : 0x7f5636; break; }
                    case "Grid": if (x % 4 != 0 && y % 4 != 0 && x != W - 1 && y != H - 1) cut = true; else col = 0x26262a; break;
                    case "Glass": if ((x + y) % 11 == 0) col = 0xc3e2ea; break;
                }
                if (!cut) g.Box(X, Y, 0, X + 1, Y + 1, bt, g.C(Shine(col, x, y))); // short glass legs hold the tube
                if (plan[x, y] > 0 && (x * 3 + y * 5) % 11 == 0) g.Box(X, Y, -zb + 1, X + 1, Y + 1, 0, g.C(0xc3c6ca));
            }
        int Shine(int col, int x, int y) { if (!glow || far[x, y] == 0 || far[x, y] > reach) return col; int id = which[x, y]; if (!Lit(id / 8)) return col; return Blend(col, rgb[Max(1, id % 8) - 1], far[x, y] <= tube ? 0.5 : far[x, y] <= tube + 1 ? 0.3 : 0.14); }
        if (back != "None") Legs(g, plan, W, H, up, zb, g.C(0xc3c6ca)); foreach (var q in bulbs) { int b = Max(1, tube), X = W - 1 - q[0] - W / 2; int o = b / 2; if (back != "None") g.Box(X - o, up + q[1] - o, -1, X - o + b, up + q[1] - o + b, 0, socket); if (back != "None" || true) g.Box(X - o, up + q[1] - o, back == "None" ? -b : -1 - b, X - o + b, up + q[1] - o + b, back == "None" ? 0 : -1, (q[0] * 7 + q[1]) % 100 < a["off"] ? metal : bulb); }
        int xl = W - 1 - W / 2 + 1, xr = -(W / 2), t2 = Max(1, tube); // the mounting
        switch (mount)
        {
            case "Chains": { int len = Max(6, H / 2); foreach (int x in new[] { xr + W / 6, xl - W / 6 - t2 }) { int y0 = up + H - 1; while (y0 > up && g.Get(x, y0, 0) == 0) y0--; for (int y = y0; y < up + H + len; y++) if ((y - y0) % 4 < 2) g.Box(x, y, 0, x + t2, y + 1, t2, metal); else { g.Box(x - t2, y, 0, x + 2 * t2, y + 1, t2, metal); g.Box(x, y, 0, x + t2, y + 1, t2, 0); } } g.Box(xr + W / 6 - 2 * t2, up + H + len, -t2, xl - W / 6 + 2 * t2, up + H + len + t2, 2 * t2, wire); break; }
            case "Posts": { int b = Max(2, H / 12); foreach (int x in new[] { xr + b, xl - 2 * b }) { g.Box(x, 0, bt, x + b, up + H - Max(1, H / 8), bt + b, metal); g.Box(x - b, 0, bt - b, x + 2 * b, Max(1, b / 2), bt + 2 * b, wire); g.Box(x, up + H / 4, 0, x + b, up + H / 4 + 1, bt + b, metal); } break; }
            case "Stand": { int b = Max(1, H / 14), d = Max(4, H / 5); g.Box(-(W / 4), 0, -d / 2, W / 4, b, d / 2 + bt, wire); foreach (int x in new[] { -(W / 6), W / 6 - b }) { int y0 = up; while (y0 < up + H - 1 && g.Get(x, y0, 0) == 0) y0++; g.Box(x, b, 0, x + b, y0 + 1, Max(1, bt), wire); } break; }
            case "Side": { int b = Max(1, H / 14), l = Max(4, W / 5); g.Box(xl + l, up + H / 8, -2 * b, xl + l + b, up + H * 7 / 8, 3 * b, wire); foreach (int y in new[] { up + H / 4, up + H * 3 / 4 }) { int x0 = xl - 1; while (x0 > 0 && g.Get(x0, y, 0) == 0) x0--; g.Box(x0, y, 0, xl + l, y + b, b, wire); } g.Box(xl, up + H / 2, 0, xl + l, up + H / 2 + 1, 1, metal); break; }
        }
        if (a.On("cable"))
        {
            // from the lower corner down to the floor and along it to the plug
            int x = xr + Max(2, W / 8), y0 = up; while (y0 < up + H - 1 && g.Get(x, y0, 0) == 0) y0++; int floor = 0; for (int y = y0; y > floor; y--) g.Box(x + (int)Round(Sin((y0 - y) * 0.5)), y, 0, x + (int)Round(Sin((y0 - y) * 0.5)) + 1, y + 1, 1, wire); int bend = x + (int)Round(Sin((y0 - floor) * 0.5)), end = xr - 6; g.Box(Min(bend, x), floor, 0, Max(bend, x) + 1, floor + 2, 1, wire); g.Box(end, floor, 0, x + 1, floor + 1, 1, wire); g.Box(end - 3, floor, -1, end, floor + 3, 2, wire); g.Box(end - 5, floor + 2, 0, end - 3, floor + 3, 1, metal); g.Box(end - 5, floor, 0, end - 3, floor + 1, 1, metal);
        }
        GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
    }
    static readonly int[][] Sets = { new[] { 0xff5fa2, 0x4fd8ff, 0xffd84f }, new[] { 0x4fd8ff, 0xff5fa2, 0xffd84f }, new[] { 0xff4f4f, 0xffd84f, 0x5fe08a }, new[] { 0x5fe08a, 0xff5fa2, 0xffd84f }, new[] { 0xffb347, 0x4fd8ff, 0xff5fa2 }, new[] { 0xb57aff, 0x5fe08a, 0xffd84f }, new[] { 0xffd84f, 0xff5f5f, 0x4fd8ff } };
    static string Id(string[] list, int i) => list[i].Substring(0, list[i].IndexOf('|'));

    // every separate piece of tube gets at least one leg to the board
    static void Legs(Pen g, byte[,] plan, int W, int H, int up, int zb, byte c)
    {
        var seen = new bool[W, H]; var todo = new Stack<int[]>();
        for (int x = 0; x < W; x++) for (int y = 0; y < H; y++)
            {
                if (plan[x, y] == 0 || seen[x, y]) continue; seen[x, y] = true; todo.Push(new[] { x, y }); bool held = false; int[] best = null;
                while (todo.Count > 0) { var q = todo.Pop(); int X = W - 1 - q[0] - W / 2; if (g.Get(X, up + q[1], 0) != 0) { best = q; if (zb < 2 || g.Get(X, up + q[1], -1) != 0) held = true; } for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) { int a = q[0] + i, b = q[1] + j; if (a < 0 || b < 0 || a >= W || b >= H || i != 0 && j != 0 || plan[a, b] == 0 || seen[a, b]) continue; seen[a, b] = true; todo.Push(new[] { a, b }); } }
                if (!held && best != null) { int X = W - 1 - best[0] - W / 2; g.Box(X, up + best[1], -zb + 1, X + 1, up + best[1] + 1, 0, c); }
            }
    }

    static void Shape(string part, Func<double, double> X, Func<double, double> Y, double k, Action<double, double, double, double, int> Seg, Action<double, double, int> Dot)
    {
        int c = part[0] - '0'; char form = part[1]; var pts = new List<double[]>(); foreach (var s in part.Substring(3).Split(' ')) { var q = s.Split(','); pts.Add(new[] { double.Parse(q[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture) }); }
        if (form == 'D') { Dot(X(pts[0][0]), Y(pts[0][1]), c); return; }
        if (form == 'L') { for (int i = 1; i < pts.Count; i++) Seg(X(pts[i - 1][0]), Y(pts[i - 1][1]), X(pts[i][0]), Y(pts[i][1]), c); return; }
        if (form == 'O' || form == 'A') { double from = form == 'A' ? pts[2][0] * PI / 180 : 0, to = form == 'A' ? pts[2][1] * PI / 180 : 2 * PI; int m = Max(8, (int)((pts[1][0] + pts[1][1]) * k * Abs(to - from))); for (int i = 0; i <= m; i++) { double v = from + (to - from) * i / m; Dot(X(pts[0][0] + Cos(v) * pts[1][0]), Y(pts[0][1] + Sin(v) * pts[1][1]), c); } return; }
        // a smooth line through the points
        int n = pts.Count; bool shut = form == 'C'; double[] At(int i) => shut ? pts[(i % n + n) % n] : pts[Clamp(i, 0, n - 1)]; double px = X(pts[0][0]), py = Y(pts[0][1]);
        for (int i = 0; i < (shut ? n : n - 1); i++) { double[] a = At(i - 1), b = At(i), d = At(i + 1), e = At(i + 2); int m = Max(3, (int)(Max(Abs(d[0] - b[0]), Abs(d[1] - b[1])) * k * 1.5)); for (int j = 1; j <= m; j++) { double t = j / (double)m, t2 = t * t, t3 = t2 * t; double P(int q) => 0.5 * (2 * b[q] + (d[q] - a[q]) * t + (2 * a[q] - 5 * b[q] + 4 * d[q] - e[q]) * t2 + (3 * b[q] - a[q] - 3 * d[q] + e[q]) * t3); double nx = X(P(0)), ny = Y(P(1)); Seg(px, py, nx, ny, c); px = nx; py = ny; } }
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
    static int Blend(int a, int b, double t)
    {
        int Ch(int s) => Clamp((int)Round(((a >> s) & 255) * (1 - t) + ((b >> s) & 255) * t), 0, 255) << s;
        return Ch(16) | Ch(8) | Ch(0);
    }
    static double Sq(double v) => v * v;
    // ---- round and slanted shapes ----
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
}
