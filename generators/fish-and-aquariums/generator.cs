using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class FishGenerator : IShapeGenerator
{
    public string Name => "Fish";
    public string DisplayName => Lang.L("Fish and aquariums", "Рыбки и аквариумы");
    public string Description => Lang.L(
        "Goldfish, clownfish, angelfish, koi, sharks, whales, jellyfish, a turtle and other sea life: alone, on a stand, as a trophy on the wall, over a coral reef, in a bowl or in an aquarium with plants, stones and a castle.",
        "Золотая рыбка, рыба-клоун, скалярия, карпы кои, акулы, киты, медузы, черепаха и другие обитатели моря: сами по себе, на подставке, трофеем на стене, над кораллами, в круглом или обычном аквариуме с растениями, камнями и замком.");

    // "Id|English|Русский|main second third|thick|rows from the top", the head looks to the left of the viewer. Digits and small letters are the body, it swells to the
    // given thickness; capital letters are fins one voxel thick: A main, D its dark shade, B second, E its dark shade, C third, W white, K black.
    // With H and the size instead of the thickness come parts for the hand, see there; L is a picture that lies.
    static readonly string[] Kinds = {
        "Goldfish|Goldfish|Золотая рыбка|e8862c f2c14a f2c14a|5|.......AA......../.....AAAAA......./....11111....AA../..111111111.AAAA./.1k111111111AAAA./1111111111111AAA./.11111111111.AAA./.4444444444..AAAA/..44444444....AAA/...AA..AA......A.",
        "Clown|Clownfish|Рыба-клоун|e8742c f2efe8 26262a|4|......KAAAK..../....1h11h11AA../..111hh1hh11.AK/.1k11hh1hh11hAK/.1111hh1hh11hAK/..111hh1hh11.AK/....1h11h11..../.....KAAK......",
        "Tang|Blue tang|Голубой хирург|2f62d8 26262a e9c03f|3|.....DDDDDDD..../...1111111111.../..11kkkkkkk111C./.1k41111kkkkkCCC/.111111111kk1CCC/..1111kkkkkk1CCC/...111111111..C./....DDDDDDD.....",
        "Butterfly|Butterflyfish|Рыба-бабочка|e9c03f f2efe8 26262a|3|.....AAAAA.../....111111A../...k1hhhh11../..kh1hhhh11../.kkhhhhhh11AA/hhkhhhhhh11AA/.kkhhhhhh11AA/..khhhhhh11../...hhhhh111../....111111A../.....AAAAA...",
        "Angel|Angelfish|Скалярия|c3c6ca 26262a e9c03f|3|.........WW../........WW.../.......WW..../......AAB..../.....114...../....14141..../..1114141BA../.1k1141414AA./.1111141414AA./..1114141BA../....14141..../.....114...../......AAB..../.......WW..../........WW.../.........WW..",
        "Betta|Betta|Петушок|b5342e 2f62a8 6e2530|4|......DAAAA......./.....DAAAAAA..AAB./....DAAAAAA..AAAAB/..11114411..AAAAAB/.1k11444411AAAAAAB/.1111144411AAAAAAB/..11111111..AAAAAB/...BDAAAAAA.AAAAAB/...B.DAAAAAAAAAAAB/...B..DAAAAA..AAAB/.......DAAB....AB./........DB........",
        "Neon|Neon tetra|Неон|6d747d b5342e 3fb4d8|2|....DD....../.111111111A./.k55555555AA/1111444444AA/.hhh44444.A./....hh......",
        "Guppy|Guppy|Гуппи|aab1b9 db7a2b 2f62a8|3|.....B...BBB./..1111..BBCBB/.1k11144BCBCB/.1111444BBCBB/..h111..BCBCB/....A....BBB.",
        "Puffer|Pufferfish|Рыба-ёж|c9a24a f2efe8 7a5232|9|....5..5..5.../...11111115.../.51151151111../..11111111111./51hk1511511511A/.1hk11111111111AA/.1111111111111AA/.444444511511A./5.44444444445.../..44444444...../...54444.5...../.....5.........",
        "Shark|Shark|Акула|7d8a96 f2efe8 26262a|7|...............A............../..............AAA..........A../.............AAAA.........AA../............11111........AAA../.....111111111111111....AAA.../..1111111111111111111111AA..../.11k11111111111111111111AA..../111111111313111111111111AA..../.2hhhhhh1313hhhhhhh.....AAA.../..rhrhhhhhhhhhhh.A.......AA.../....hhhhhhAAhh...........A..../..........AAA................./...........AA.................",
        "Hammer|Hammerhead|Рыба-молот|8a949e f2efe8 26262a|7|.............A................/............AAA............A../...........AAAA...........AA../..........11111..........AAA../..11111111111111111.....AAA.../1111111111111111111111AAA..../11111111111111111111111AA..../k11h1hhh1313hhhhhhhh1.AAA..../..hhhhhhhhhhhhhhh.A....AAA.../......hhhhAAhhh..........AA.../..........AAA............A..../...........AA.................",
        "Whale|Blue whale|Синий кит|3f6f9c f2efe8 a9d3df|13|......C..C..................../.......CC...................../.......CC...................../......111111111.............../....1111111111111111........AA/..1111111111111111111......AAA/.111111111111111111111....AAA./.1111111111111111111111..AAA../.11k1111111111111111111111A.../.4444111111111111111111111AA../.44343444411A11111111111.AAA../..4343434344AA1111111.....AA../...4444444444AA111.........A../.....4444444.AA...............",
        "Orca|Orca|Косатка|26262a f2efe8 484a50|10|..............A............./.............AAA............/............AAAA........A.../......1111111111111.....AA../....111111111111111111.AAA../..1hh111111111111111111AA.../.1khh11111111111111111AA..../.11111111111111hh1111.AA..../.hhhhhh11111111hhh11..AAA.../..hhhhhhhhhhhhhhh......AA.../....hhhhhAAhhhh.........A.../.........AAA................/..........AA................",
        "Dolphin|Dolphin|Дельфин|6f8ea8 f2efe8 26262a|6|............A............./...........AAA............/......11111111111........./....1111111111111111....A./...11k11111111111111111AA./.1111111111111111111111AA./11hhhhhh1111111111111..AAA/..hhhhhhhhhhhh11......AA../.....hhhAAhhh........A..../.........AA.............../..........A...............",
        "Seahorse|Seahorse|Морской конёк|e9a03f b5642e f2efe8|3|..1A1..../.11111.../1111k1A../1111111../11..111../....1444./...11444B/...1144BB/...11444B/....1144./....114../.....11../.....11../.1...11../.1..11.../.1111..../..11.....",
        "Koi|Koi|Карп кои|f2efe8 db4a2b 26262a|5|.......WWWW........./...111444111kk...WW./.1144444411114411WWWW/.1k4444111111441WWW./.1111411114111111WWWW/...1111144111....WW./.....WW...W.........",
        "Pike|Pike|Щука|6f8238 e6d7b4 9c3b2c|4|.................CC....../.....11111111111111C..C../..1111151151151151111.CC./11k111111111111111111CC../h1h1151151151151111..CC../...44444444444444....C.../.......C......CC.........",
        "Tuna|Tuna|Тунец|3f5a7c c3c6ca e9c03f|6|.........D........C../........DD.C....CC../....11111111111..CC../..111111111111111CC.../.1k11111111111111C..../.4444444444444444CC.../..44444444444444..CC../....DD44444444....CC../.....D...C.C......C..",
        "Sword|Swordfish|Рыба-меч|3f5a7c c3c6ca 26262a|5|...............A............../..............AAA..........A../.............AAAA.........AA../............11111111....AAA.../..........11111111111111AA..../DDDDDDDD11k11111111111111A..../.......D4444444444444444.AA.../...........444444444.....AAA../.............AA.A........AA../..............A...........A..",
        "Angler|Anglerfish|Удильщик|4a3a4c 7a4b7c ffe9a0|9|...555............/...555....A......./....D....AAA....../....DDDDDA1111...../.......11111111.A../..h.11111111111AA../.h.111k11111111AAA./.hh1111111111111AA./.h.h.111111111.AA../.hhhh11111111..A.../1111111111111...../.11111111A......../....1111AA.........",
        "Discus|Discus|Дискус|2fa0a8 db7a2b f2efe8|3|....BBBBB..../...4444444B../..414141414B./.44141414144../.4k1414141414B/441414141414BB/.44141414141BB/.441414141414B/.44141414144../..414141414B./...4444444B../....BBBBB....",
        "Idol|Moorish idol|Мавританский идол|f2efe8 26262a e9c03f|3|.........WW..../........WW...../.......WW....../......WW......./.....11A......./....4115...K.../...44115544.KK./..54411554455KW/5544k1155445.K./..544115544.KKK/...44115544.KK./....411544...../.....11544...../......BB.....",
        "Lionfish|Lionfish|Крылатка|b5442e f2efe8 6e2530|4|....W..W..W...../....A..A.WA.W.../..B.A.WA.A.A..../...B4114114A.AW../.B1411411411.AAW./.1k411411411AAWAW/.14114114114AAAWA/..1411411411.AAW./...4AW4AW4...AW../..WA.WA.WA....../.W..W..W........",
        "Sunfish|Ocean sunfish|Луна-рыба|8d99a6 c3c6ca 26262a|5|...........A.../..........AA.../..........AA.../.........AAA.../.....111111AA../...1111111111A./..11k111111111D./.111111113111DD./.h1111111311DDD./.111111113111DD./..44444111111D./...4444411111../.....444111AA../.........AAA.../..........AA.../..........AA.../...........A...",
        "Catfish|Catfish|Сом|5a4a3c c9b18a 3a2c28|7|.........A............/........AA........A.../....111111111.....AA../.11k1111111111111AAA../K111111111111111AAAA../.K44444411111111.AAA../K..44444444111...AA.../.K.K...A...AAAAA....../..K.....A..............",
        "Eel|Moray eel|Мурена|7a8a3c 4a5a26 e9c03f|4|..1111..................../.111111.......11111....../1k1111AA...A1111111....../h11311111..1111..1111..../.h1111411111411....1111../h111..1141111......141AA./.11.....11111........111A./...........1..........11../.......................1..",
        "Skeleton|Fish bones|Скелет рыбы|f2efe8 c3c6ca 26262a|2|..111...W..W..W..W./.11111..W..W..W..WWW/11k11111W11W11W11WW./1111111111111111111WW/h1h111..W..W..W..WWW/.111....W..W..W..W../........W..W........",
        "Squid|Squid|Кальмар|db7a6a f2cfc0 26262a|6|.................AA...../...............AAAA...../......11111111111AAA..../AAAA1h1141141141111AA.../.AAA1k11111111111111A.../AAA.1h1141141141111AA.../.AAAA11111111111AAA..../AAA............AAAA...../.................AA.....",
        "Jelly|Jellyfish|Медуза|b98fd0 e59aa8 f2efe8|H12 12|d0 9 0 12 8 12 1;i2 8 2 8 2 8 4;f0 9 0 12 1 12 4;g0 9 0 12 8 12 2;1 2 1 1 8 1 1q;2 1 5 1 9 1 4m;5 3 1 1 7 1 4k;4 0 4 1 9 1 5q;5 5 5 2 4 2 5;1 1 0 1 2 1 1q;2 0 4 1 2 1 4k",
        "Turtle|Sea turtle|Морская черепаха|5c9440 7a5232 e6d7b4|H20 22|i5 3 6 10 2 13 5;d4 4 5 12 5 15 4;0 5 9 20 3 1 8p;0 5 14 20 3 1 8p;9 4 5 2 6 15 8p;o7 3 0 6 5 6 1;7 5 1 1 1 1 km;l5 4 7 0 3 10 1m>0,0,1*3;l5 4 8 1 3 14 1m>0,0,1*2;l6 4 18 3 3 21 1m>1,0,0*3;9 4 20 2 1 2 1",
        "Ray|Manta ray|Скат|3a4656 f2efe8 6d747d|L4|..........1...1........../.........11.1.11........./........111111111......../.......11k11111k11......./.....111441111144111...../...1114441111111444111.../.11111411111111111411111./1111111111111111111111111/11..11111111111111111..11/1......1111111111111....1/..........11111........../...........111.........../............D............/............D............/............D............/............D............/............D............",
        "Star|Starfish|Морская звезда|e8743a f2c14a b5342e|L3|......1....../.....141...../.....111...../....11411..../1111114111111/.14141414141./..114444411../...1141411.../...1111111.../..141...141../..111...111../.11.......11.",
        "Clam|Giant clam with a pearl|Ракушка с жемчужиной|b98fb0 e6d7b4 f2efe8|H16 12|b0 0 0 16 5 12 1;i1 4 1 14 1 10 4;2 0 0 1 4 12 3p>4,0,0*4;d0 9 4 16 6 8 1;2 9 4 1 6 8 3p>4,0,0*4;1 5 9 14 5 2 4;4 5 10 8 5 2 1;o5 5 2 6 6 6 5;6 9 2 2 1 1 G" };
    static readonly string[] Places = { "None|Alone|Сама по себе", "Stand|On a stand|На подставке", "Plaque|Trophy on a board|Трофей на доске", "Reef|Over a coral reef|Над кораллами", "Bowl|Round bowl|Круглый аквариум", "Tank|Aquarium|Аквариум", "Cabinet|Aquarium on a cabinet|Аквариум на тумбе", "Column|Water column|Колонна с водой" };
    static readonly string[] Decors = { "Mix|By the variant|По варианту", "None|Nothing|Ничего", "Castle|Castle|Замок", "Chest|Treasure chest|Сундук с сокровищем", "Amphora|Amphora|Амфора", "Skull|Skull|Череп", "Helmet|Diver's helmet|Шлем водолаза", "Arch|Stone arch|Каменная арка", "Wreck|Sunken ship|Затонувший корабль" };
    static readonly string[] DecorParts = { "",
        "12 10|0 0 0 12 6 8 1;0 6 0 1 1 1 1>2,0,0*6;i0 0 0 4 10 4 2;c0 10 0 4 4 4 r;i8 0 2 4 13 4 2;c8 13 2 4 5 4 b;5 0 -1 2 4 2 k;1 6 0 1 2 1 k;9 9 2 1 2 1 k",
        "10 7|0 0 0 10 4 7 n;0 3 0 10 1 7 5;0 0 0 1 4 7 5m;4 2 -1 2 2 1 5;1 4 1 8 1 5 y;2 5 2 1 1 1 r>3,0,0*2;4 5 3 1 1 1 e;s0 4 5 10 5 2 n;0 8 5 10 1 1 5",
        "6 6|u1 0 1 4 2 4 O;o0 1 0 6 7 6 O;f0 4 0 6 1 6 k;2 8 2 2 2 2 O;f1 10 1 4 1 4 O;0 6 2 1 3 1 Om",
        "8 8|o0 2 0 8 7 8 h;1 0 0 6 3 5 h;1 4 0 2 2 1 km;3 3 0 2 1 1 k;1 0 0 1 1 1 k>2,0,0*3",
        "10 10|o1 2 1 8 8 8 5;i0 0 0 10 3 10 5;f0 2 0 10 1 10 O;z3 4 0 4 4 2 C;r2 3 0 6 6 1 O;x0 4 3 10 3 3 O",
        "14 5|0 0 0 4 8 5 K;10 0 0 4 7 5 K;1 7 0 12 4 5 g;0 0 1 5 9 3 g;3 6 0 2 3 5 0;4 10 1 5 2 3 K;12 7 1 1 2 1 e",
        "18 7|2 0 0 14 2 7 N;1 2 0 15 3 7 n;0 4 0 18 1 7 N;14 5 0 4 3 7 n;5 5 3 1 9 1 N;2 11 3 7 1 1 N;3 7 3 5 4 1 h;6 8 3 2 1 1 0;0 5 3 1 2 1 N;4 2 0 2 2 1 k" };

    public ShapeParameter[] Parameters => new[]
    {
        Menu("kind", "Who swims", "Кто плавает", Kinds), Slider("size", "Size, % (100: a toy one block long)", "Размер, % (100: игрушка в блок длиной)", 100, 30, 600), Menu("place", "Where", "Где", Places),
        Slider("count", "How many", "Сколько", 1, 1, 16), Check("mix", "Different kinds", "Разные виды", false), Menu("decor", "At the bottom", "На дне", Decors), Slider("plants", "Plants and corals", "Растений и кораллов", 5, 0, 24),
        Slider("room", "Room around the fish, %", "Простор вокруг рыбок, %", 100, 60, 300), Menu("main", "Main colour", "Главный цвет", Paints), Menu("second", "Second colour", "Второй цвет", Paints), Menu("third", "Third colour", "Третий цвет", Paints), Menu("frame", "Frame and stand", "Рама и подставка", Paints),
        Slider("seed", "Variant", "Вариант", 1, 1, 99)
    };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var g = new Pen(); double u = a["size"] / 100.0, room = a["room"] / 100.0; int n = a["count"], seed = a["seed"]; string place = IdOf(Places[a["place"]]);
        var h = new Hand(g, u) { seed = seed };
        double Dice(int i, int k) { uint v = (uint)(i * 374761393 + k * 668265263 + seed * 69069); v = (v ^ v >> 13) * 1274126177u; v ^= v >> 16; v *= 2246822519u; v ^= v >> 13; return (v & 0xffffff) / 16777216.0; }
        var who = new string[n]; double L = 0, H = 0, B = 0; // the biggest of them
        for (int i = 0; i < n; i++) { who[i] = Kinds[i > 0 && a.On("mix") ? (int)(Dice(i, 1) * Kinds.Length) : a["kind"]]; Sizes(who[i], out double l, out double t, out double b); L = Max(L, l); H = Max(H, t); B = Max(B, b); }
        void One(int i, Hand at, bool left) => Swim(at, who[i], i > 0 && a.On("mix") ? -1 : PaintOf(a, "main"), i > 0 && a.On("mix") ? -1 : PaintOf(a, "second"), i > 0 && a.On("mix") ? -1 : PaintOf(a, "third"), left);
        int frame = a["frame"] > 0 ? PaintRgb[a["frame"] - 1] : place == "Plaque" ? 0x6a452b : place == "Stand" ? 0x484a50 : 0x26262a;
        // where each of them swims: rows with gaps, a little moved
        int cols = (int)Ceiling(Sqrt(n * (place == "Column" ? 0.3 : place == "Bowl" ? 0.8 : 1.7))), rows = (n + cols - 1) / cols; double cw = L * (n > 1 ? 1.12 : 1) + 3, ch = H * (n > 1 ? 1.05 : 1) + 2, W = cols * cw * room, T = rows * ch * room;
        void School(double y0, double z0, double deep, Func<int, double> lift = null)
        {
            for (int i = 0; i < n; i++)
            {
                int c = i % cols, r = i / cols; double inRow = r == rows - 1 ? n - r * cols : cols, x = -(c - (inRow - 1) / 2.0) * cw * room, y = y0 + (rows - 1 - r) * ch * room + (n > 1 ? (Dice(i, 2) - 0.5) * 2 : 0) + (c % 2) * (n > 1 ? H * 0.2 : 0);
                One(i, h.At(x, Max(0, y), z0 + (n > 1 ? (Dice(i, 3) - 0.5) * Max(0, deep - B) : 0)), n > 1 && Dice(i, 4) < 0.25);
            }
        }
        h.Set3('1', '2', '3', frame).Set3('5', '7', '6', 0xcf9f35);
        switch (place)
        {
            case "Stand":
                for (int i = 0; i < n; i++) { Sizes(who[i], out _, out double t, out _); var q = h.At(-(i - (n - 1) / 2.0) * cw * room, 0, 0); q.Set3('1', '2', '3', frame); q.Draw(8, 8, "i0 0 0 8 1 8 1;i1 1 1 6 1 6 2;3 2 3 2 " + S(7 + H * 0.35) + " 2 3"); One(i, q.At(0, 7, 0), false); }
                break;
            case "Plaque":
                for (int i = 0; i < n; i++)
                {
                    var q = h.At(-(i - (n - 1) / 2.0) * (cw + 6) * room, 0, 0); q.Set3('1', '2', '3', frame); double w = L + 6, t = H + 8;
                    q.At(0, 0, B / 2 + 1).Draw(w, 0, $"1 0 0 {S(w - 2)} {S(t)} 1 1;0 1 0 {S(w)} {S(t - 2)} 1 1;1 1 -1 {S(w - 2)} {S(t - 2)} 1 2;2 2 -1 {S(w - 4)} {S(t - 4)} 1 1;{S(w / 2 - 4)} 1 -2 8 2 1 5"); One(i, q.At(0, 5, 0), false);
                }
                break;
            case "Reef": { double w = W + 8, d = Max(14, B + 10); Bed(h, w, d, 2, a["plants"], a["decor"], H * 0.8 + 6, Dice, true); Prop(h, n, cols, cw * room, Dice); School(8, 0, d - 4); } break;
            case "Bowl":
                {
                    double m = Max(18, Max(L * 1.25 + 6, Max(n > 1 ? W / 0.85 : 0, T / 0.6))), low = 1; string M = S(m), t = S(m * 0.86); h.Set('9', 0xa9d3df).Set('8', 0xd3e8ee);
                    h.Draw(m, m, $"i{S(m * 0.25)} 0 {S(m * 0.25)} {S(m * 0.5)} 1 {S(m * 0.5)} 8;o0 {S(low)} 0 {M} {M} {M} 9;0 {S(low + m * 0.84)} 0 {M} {S(m * 0.2)} {M} 0;f{S(m * 0.13)} {S(low + m * 0.84)} {S(m * 0.13)} {S(m * 0.74)} 1 {S(m * 0.74)} 8;0 0 0 {M} {S(low + m * 0.2)} {M} Hp;0 {S(low + m * 0.76)} 0 {M} 1 {M} 8p");
                    // the fish look out of the water at the front, the plants on both sides of them
                    for (int i = 0; i < a["plants"]; i++) { double x = (i % 2 == 0 ? 1 : -1) * m * (0.2 + 0.18 * Dice(i, 6)), z = -Sqrt(Max(1, m * m / 4 - x * x)) * 0.93, t2 = m * (0.2 + 0.3 * Dice(i, 7)); h.At(x, low + m * 0.17, z).Draw(1, 1, $"0 0 0 1 {S(t2)} 1 {(i % 3 == 0 ? 'E' : 'e')}"); }
                    double y = low + m * 0.27; for (int i = 0; i < n; i++) { int c = i % cols, r = i / cols; double inRow = r == rows - 1 ? n - r * cols : cols, x = -(c - (inRow - 1) / 2.0) * cw * room, yy = y + (rows - 1 - r) * ch * room, dy = low + m / 2 - yy - H / 2; One(i, h.At(x, yy, -Sqrt(Max(4, m * m / 4 - x * x - dy * dy)) + 0.5), false); }
                    h.At(m * 0.25, low + m * 0.5, -m * 0.42).Draw(1, 1, "0 0 0 1 1 1 h;0 3 0 1 1 1 h;1 5 0 1 1 1 h");
                }
                break;
            case "Tank": case "Cabinet":
                {
                    double w = Max(24, W + 6), t = Max(16, T + 9), d = Max(14, Min(40, B * 1.6 + 8)), low = place == "Cabinet" ? 15 : 0; string sw = S(w), st = S(t), sd = S(d); var q = h.At(0, low, 0);
                    if (low > 0) h.Draw(w, d, $"0 0 1 {sw} 1 {S(d - 1)} 3;0 1 0 {sw} 14 {sd} 1;1 2 -1 {S(w / 2 - 1.5)} 12 1 2m;{S(w / 2 - 3)} 7 -2 1 3 1 5m");
                    q.Set('9', 0x7fb9cf).Set('8', 0x5f9fba);
                    q.Draw(w, d, $"0 0 0 {sw} 2 {sd} 1;1 2 {S(d - 1)} {S(w - 2)} {S(t - 2)} 1 8;0 2 1 1 {S(t - 2)} {S(d - 1)} 9m;1 2 {S(d - 1)} {S(w - 2)} {S((t - 2) * 0.3)} 1 Cp;0 2 0 1 {S(t - 2)} 1 1q;0 {st} 0 {sw} 2 {sd} 1;2 {S(t - 0.6)} 2 {S(w - 4)} 1 2 z;1 {S(t + 2)} 2 {S(w - 2)} 1 {S(d - 4)} 3");
                    var bed = q.At(0, 2, 0.5); Bed(bed, w - 2, d - 2, 1, a["plants"], a["decor"], t * 0.62, Dice, false); var up = h; h = q; School(5, 0, d - 4); h = up;
                    for (int i = 0; i < 6; i++) q.At(w * (Dice(0, 9) - 0.5) * 0.7 + (i % 2), 5 + i * (t - 8) / 6, d * 0.35).Draw(1, 1, "0 0 0 1 1 1 h");
                }
                break;
            case "Column":
                {
                    double r = Max(12, Max(L, W) + 4), t = Max(32, T + 14); string R = S(r), rr = S(r + 4); h.Set('9', 0xa9d3df).Set3('1', '2', '3', frame);
                    h.Draw(r + 4, r + 4, $"i0 0 0 {rr} 3 {rr} 1;i1 3 1 {S(r + 2)} 1 {S(r + 2)} 2;i2 4 2 {R} {S(t - 8)} {R} 9;0 4 0 {rr} 2 {rr} Hp;i1 {S(t - 4)} 1 {S(r + 2)} 1 {S(r + 2)} 2;i0 {S(t - 3)} 0 {rr} 3 {rr} 1");
                    for (int i = 0; i < n; i++) { double y = 8 + (t - 14 - H) * (n > 1 ? i / (n - 1.0) : 0.5), turn = i * 2.4; int side = i % 4; Sizes(who[i], out _, out _, out double b); One(i, h.At(side == 1 ? r / 2 : side == 3 ? -r / 2 : 0, y, side == 0 ? -r / 2 : side == 2 ? r / 2 : 0, side == 1 ? 3 : side == 3 ? 1 : side), false); }
                    for (int i = 0; i < a["plants"]; i++) { double v = Dice(i, 6) * 2 * PI; h.At(Cos(v) * r * 0.49, 5, Sin(v) * r * 0.49).Draw(1, 1, $"0 0 0 1 {S(4 + Dice(i, 7) * t * 0.35)} 1 {(i % 3 == 0 ? 'E' : 'e')}"); }
                    for (int i = 0; i < 8; i++) { double v = Dice(i, 8) * 2 * PI; h.At(Cos(v) * r * 0.49, 8 + Dice(i, 9) * (t - 16), Sin(v) * r * 0.49).Draw(1, 1, "0 0 0 1 1 1 h"); }
                }
                break;
            default: School(0, 0, B * 2); break;
        }
        GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
    }
    static string S(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    static void Sizes(string line, out double l, out double t, out double b)
    {
        var f = line.Split('|');
        if (f[4][0] == 'H') { var q = f[4].Substring(1).Split(' '); l = Num(q[0]); b = Num(q[1]); t = f[0] == "Jelly" ? 17 : f[0] == "Clam" ? 15 : 10; return; }
        var r = f[5].Split('/'); l = 0; foreach (var s in r) l = Max(l, s.Length); t = r.Length; b = Num(f[4].TrimStart('L')); if (f[4][0] == 'L') { double w = t; t = b; b = w; }
    }

    /// <summary>One animal: its lower middle stands at the zero of the hand.</summary>
    static void Swim(Hand h, string line, int main, int second, int third, bool left)
    {
        var f = line.Split('|'); var c = f[3].Split(' '); double u = h.u; Pen g = h.g;
        h.Set3('1', '2', '3', main < 0 ? Hex(c[0]) : main).Set3('4', '9', '8', second < 0 ? Hex(c[1]) : second).Set3('5', '7', '6', third < 0 ? Hex(c[2]) : third);
        if (f[4][0] == 'H') { var q = f[4].Substring(1).Split(' '); h.Draw(Num(q[0]), Num(q[1]), f[5]); return; }
        bool lying = f[4][0] == 'L'; double thick = Num(f[4].TrimStart('L')); var rows = f[5].Split('/'); int H = rows.Length, W = 0; foreach (var s in rows) W = Max(W, s.Length);
        var m = new char[W, H]; for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) { char ch = i < rows[j].Length ? rows[j][i] : '.'; m[left ? W - 1 - i : i, H - 1 - j] = ch; }
        var eyes = new List<int[]>(); for (int i = 0; i < W; i++) for (int j = 0; j < H; j++) if (m[i, j] == 'k' && eyes.Count == 0) eyes.Add(new[] { i, j });
        int k = 1; if (u > 1.3) for (; k < 8 && k < u; k *= 2) m = Hand.Twice(m);
        int w = Max(2, (int)Round(W * u)), t = Max(2, (int)Round(H * u)); int B = Max(1, (int)Round(thick * u)); var on = new char[w, t]; var body = new bool[w, t];
        for (int i = 0; i < w; i++) for (int j = 0; j < t; j++) { char ch = m[Min(W * k - 1, (int)((i + 0.5) * W * k / w)), Min(H * k - 1, (int)((j + 0.5) * H * k / t))]; on[i, j] = ch; body[i, j] = ch != '.' && !(ch >= 'A' && ch <= 'Z'); }
        // how far each place of the body is from its edge
        var far = new double[w, t]; double most = 0.5; int reach = (int)(t / 2.0 + 2);
        for (int i = 0; i < w; i++) for (int j = 0; j < t; j++) if (body[i, j])
                {
                    double best = reach; for (int x = -reach; x <= reach; x++) for (int y = -reach; y <= reach; y++) { double q = x * x + y * y; if (q >= best * best) continue; int xx = i + x, yy = j + y; if (xx < 0 || yy < 0 || xx >= w || yy >= t || !body[xx, yy]) best = Sqrt(q); }
                    far[i, j] = best - 0.5; most = Max(most, far[i, j]);
                }
        for (int i = 0; i < w; i++) for (int j = 0; j < t; j++)
            {
                char ch = on[i, j]; if (ch == '.') continue; int deep = 1; byte ink;
                if (body[i, j]) { double q = Min(1, far[i, j] / most); deep = Max(1, B - 2 * (int)Round((B - B * Sqrt(1 - (1 - q) * (1 - q))) / 2)); ink = h.C(ch); if (f[0] == "Puffer" && ch == '5') { deep = Max(1, deep) + 2 * Max(1, (int)u); } }
                else ink = h.C(ch == 'A' ? '1' : ch == 'D' ? '3' : ch == 'B' ? '4' : ch == 'E' ? '8' : ch == 'C' ? '5' : ch == 'W' ? 'h' : 'k');
                if (!body[i, j] && B % 2 == 0) deep = u >= 1.8 ? 2 * Max(1, (int)(u / 2)) : 2; else if (!body[i, j]) deep = 1 + 2 * (int)((u - 0.6) / 2); deep = Min(deep, Max(B, 1) + (ch == '5' && f[0] == "Puffer" ? 4 : 0));
                int x0 = w - w / 2 - 1 - i, z0 = -((deep + 1) / 2);
                if (lying) g.Box(x0, 0, t / 2 - 1 - j - (t + 1) % 2 + 0, x0 + 1, Max(1, (deep + 1) / 2 + (body[i, j] ? 0 : 0)), t / 2 - j - (t + 1) % 2, ink); else g.Box(x0, j, z0, x0 + 1, j + 1, z0 + deep, ink);
            }
        if (f[0] == "Hammer") h.Draw(W, 0, left ? "0 5 -6 3 2 12 1;0 5 -7 2 2 1 k;0 5 6 2 2 1 k" : $"{W - 3} 5 -6 3 2 12 1;{W - 2} 5 -7 2 2 1 k;{W - 2} 5 6 2 2 1 k");
        // the eye is there at any size
        foreach (var e in eyes) if (!lying) { int i = Min(w - 1, (int)((e[0] + 0.5) * w / W)), j = Min(t - 1, (int)((e[1] + 0.5) * t / H)), x = w - w / 2 - 1 - i; if (body[i, j]) for (int z = -B; z <= B; z++) if (g.Get(x, j, z) != 0) g.Set(x, j, z, h.C('k')); }
    }

    /// <summary>The bottom of the sea w by d: sand, stones, plants, corals and something lost; its top is at the zero.</summary>
    static void Bed(Hand h, double w, double d, int deep, int plants, int decor, double tall, Func<int, int, double> dice, bool wild)
    {
        double Mid(int i, int k, double r) => (dice(i, k) - 0.5) * r;
        if (wild) { h.Draw(w, d, $"i0 {-deep} 0 {S(w)} {deep} {S(d)} H;i2 0 {S(d * 0.2)} {S(w - 4)} 1 {S(d * 0.6)} H"); } else h.Draw(w, d, $"0 {-deep + 1} 0 {S(w)} {deep} {S(d)} H;1 1 {S(d * 0.4)} {S(w * 0.45)} 1 {S(d * 0.6)} H;{S(w * 0.5)} 1 {S(d * 0.6)} {S(w * 0.45)} 1 {S(d * 0.4)} l");
        for (int i = 0; i < w / 6; i++) { double x = Mid(i, 21, w * 0.86), z = Mid(i, 22, d * 0.7); h.At(x, 0, z).Draw(3, 3, i % 3 == 0 ? "0 0 0 1 1 1 f" : i % 3 == 1 ? "0 0 0 3 1 2 g;1 1 0 1 1 1 G" : "0 0 0 2 1 2 K"); }
        int pick = decor == 0 ? 1 + (int)(dice(0, 23) * DecorParts.Length) % (DecorParts.Length - 1) : decor - 1;
        if (pick > 0) { var q = DecorParts[pick].Split('|'); var s = q[0].Split(' '); double k = Min(1.4, Min(w * 0.5 / Num(s[0]), Max(0.5, tall / 16))); h.Set3('1', '2', '3', 0x8d9096).Set3('5', '7', '6', 0xcf9f35); new Hand(h.At((dice(1, 23) < 0.5 ? 1 : -1) * w * 0.24, 0.6, d * 0.12), h.u * k).Draw(Num(s[0]), Num(s[1]), q[1]); }
        for (int i = 0; i < plants; i++)
        {
            double x = (i % 2 == 0 ? 1 : -1) * w * (0.12 + 0.34 * dice(i, 24)), z = d * (0.05 + 0.32 * dice(i, 25)) * (dice(i, 26) < 0.7 ? 1 : -1), t = Max(3, tall * (0.35 + 0.65 * dice(i, 27))); var q = h.At(x, 0, z); int kind = (int)(dice(i, 28) * (wild ? 6 : 4)); char c = "eEaAt"[(int)(dice(i, 29) * 5)], b = "rpoyvP"[(int)(dice(i, 30) * 6)];
            if (kind == 0) { var s = new System.Text.StringBuilder(); for (int y = 0; y < t; y += 2) s.Append($"{(y / 2 + i) % 2} {y} 0 1 2 1 {c};"); q.Draw(2, 1, s.ToString()); }
            else if (kind == 1) { var s = new System.Text.StringBuilder($"1 0 1 1 {S(t)} 1 {c};"); for (int y = 2; y < t; y += 2) s.Append(y % 4 == 0 ? $"0 {y} 1 3 1 1 {c};" : $"1 {y} 0 1 1 3 {c};"); q.Draw(3, 3, s.ToString()); }
            else if (kind == 2) q.Draw(4, 3, $"0 0 1 1 {S(t * 0.6)} 1 {c};1 0 0 1 {S(t)} 1 {c};2 0 2 1 {S(t * 0.8)} 1 {c};3 0 1 1 {S(t * 0.45)} 1 {c}");
            else if (kind == 3) q.Draw(6, 2, $"2 0 0 2 {S(t * 0.4)} 1 {b};0 {S(t * 0.3)} 0 6 1 1 {b};0 {S(t * 0.3)} 0 1 {S(t * 0.4)} 1 {b}m;2 {S(t * 0.4)} 0 1 {S(t * 0.35)} 1 {b};4 {S(t * 0.3)} 0 1 {S(t * 0.25)} 1 {b}"); // branchy coral
            else if (kind == 4) q.Draw(7, 7, $"o0 -2 0 7 7 7 {b};1 2 0 1 1 7 hp>2,0,0*3"); // brain coral
            else q.Draw(6, 6, $"i0 0 0 3 {S(t * 0.4)} 3 {b};i1 {S(t * 0.4 - 1)} 1 1 1 1 k;i3 0 2 3 {S(t * 0.6)} 3 {b};i4 {S(t * 0.6 - 1)} 3 1 1 1 k;i1 0 3 2 {S(t * 0.25)} 2 {b}"); // tubes
        }
    }
    static void Prop(Hand h, int n, int cols, double cw, Func<int, int, double> dice)
    {
        // a coral under each of the lowest fish holds it
        int rows = (n + cols - 1) / cols, first = (rows - 1) * cols;
        for (int i = first; i < n; i++) { double x = -(i - first - (n - first - 1) / 2.0) * cw; char b = "rpoyv"[(int)(dice(i, 31) * 5)]; h.At(x, 0, 0).Draw(5, 3, $"2 0 1 1 9 1 {b};0 3 1 5 1 1 {b};0 3 1 1 3 1 {b};4 3 1 1 2 1 {b};1 0 0 3 1 3 {b}"); }
    }

    // ---- hats, faces, clothes and things to hold ----
    static string IdOf(string line) => line.Substring(0, line.IndexOf('|'));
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
    static int Hex(string s) => int.Parse(s, System.Globalization.NumberStyles.HexNumber);
    static double Num(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
    static int PaintOf(Args a, string id) => a[id] == 0 ? -1 : PaintRgb[a[id] - 1];
    // ---- nothing hangs in the air by a hair ----
}
