using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class DollsGenerator : IShapeGenerator
{
    public string Name => "Dolls";
    public string DisplayName => Lang.L("Little people (dolls)", "Человечки (куклы)");
    public string Description => Lang.L(
        "Dolls with a big head, one and a half blocks high: a cook, a knight, a witch, a spaceman, a pirate, a princess and many more. The hair, hat, clothes, pose and the thing in the hand can all be changed.",
        "Куколки с большой головой, полтора блока ростом: повар, рыцарь, ведьма, космонавт, пират, принцесса и многие другие. Причёску, шапку, одежду, позу и вещь в руке можно менять.");

    // "Id|English|Русский|top legs shoes sleeves second metal|clothes: 1 top, 4 second, 5 metal|hat|thing|worn|hair|legs: L or a long robe R"
    static readonly string[] Kinds = {
        "Casual|T-shirt and jeans|Футболка и джинсы|b5342e 2f62a8 f2efe8 e7b994 f2efe8 cf9f35|0 6 0 6 1 4 3;2 9 -1 2 2 1 4|None|None|None|Short|L",
        "Girl|Girl in a dress|Девочка в платье|e59aa8 e7b994 b5342e e7b994 f2efe8 e9c03f|-1 4 -1 8 3 6 1;-1 4 -1 8 1 6 4;0 7 0 6 1 4 4;1 12 -1 4 1 1 4|Bow|Balloon|None|Tails|L",
        "Cook|Cook|Повар|f2efe8 484a50 26262a f2efe8 b5342e 26262a|0 4 -1 6 6 1 h;0 12 0 6 1 4 4;2 11 -1 2 1 1 4;1 10 -1 1 1 1 5m;0 6 0 6 1 4 h|Chef|Pan|None|Short|L",
        "Builder|Builder|Строитель|db7a2b 2f62a8 7a5232 b5342e e9c03f cf9f35|0 8 -1 6 1 1 4;0 8 4 6 1 1 4;1 6 -1 1 7 1 4m;0 6 0 6 1 4 n;2 6 -1 2 1 1 5|Hard|Hammer|None|Short|L",
        "Farmer|Farmer|Фермер|b5342e 2f62a8 7a5232 b5342e 2f62a8 e9c03f|1 6 -1 4 5 1 4;0 6 0 6 2 4 4;1 11 0 1 2 4 4m;1 10 -1 1 1 1 5m;2 7 -1 2 2 1 B|Straw|Fork|None|Beard|L",
        "Doctor|Doctor|Врач|f2efe8 2f8f8c f2efe8 f2efe8 26262a b5342e|-1 3 1 8 10 4 1;-1 3 -1 3 10 2 1m;2 6 0 2 7 1 2;1 9 -2 1 3 1 4;4 10 -2 1 2 1 4;1 8 -2 2 1 1 7;4 6 -2 1 1 1 r|Nurse|Case|None|Short|L",
        "Police|Police officer|Полицейский|24365f 24365f 26262a 24365f 26262a e9c03f|0 6 0 6 1 4 k;2 6 -1 2 1 1 5;1 10 -1 1 2 1 5;4 10 -1 1 1 1 h;0 5 -0 1 2 1 k|Police|None|None|Short|L",
        "Fire|Firefighter|Пожарный|484a50 484a50 26262a 484a50 e9c03f c3c6ca|0 8 -1 6 1 1 4;0 7 -1 6 1 1 5;0 8 4 6 1 1 4;-2 8 0 2 1 4 4m;0 1 0 2 1 3 4m;2 9 -1 2 4 1 4|Fire|Axe|None|Moustache|L",
        "Knight|Knight|Рыцарь|aab1b9 8d9096 6d747d 8d9096 b5342e cf9f35|0 3 -1 6 9 1 4;0 3 4 6 9 1 4;2 7 -2 2 1 1 5;2 6 -2 1 3 1 5;0 6 0 6 1 4 5;-2 12 0 2 2 4 1m|Knight|Sword|None|Short|L",
        "King|King|Король|7d221f 7d221f cf9f35 7d221f f2efe8 cf9f35|-1 0 -1 8 10 6 1;2 0 -2 2 12 1 4;-1 0 -1 8 1 6 4;-1 11 -1 8 2 6 4;0 6 -1 6 1 1 5;1 12 -2 1 1 1 k>3,0,0*2|Crown|Staff|Cape|Beard|R",
        "Princess|Princess|Принцесса|e59aa8 e59aa8 f2efe8 f2efe8 f2efe8 cf9f35|-1 0 -1 8 7 6 1;-2 0 -2 10 4 8 1;-2 0 -2 10 1 8 4;0 7 0 6 6 4 2;0 7 0 6 1 4 5;2 10 -1 2 2 1 5;0 3 -3 2 1 1 4>4,0,0*2|Crown|Flower|None|Long|R",
        "Wizard|Wizard|Волшебник|24365f 24365f 7a5232 24365f e9c03f cf9f35|-1 0 -1 8 7 6 1;-1 0 -1 8 1 6 4;0 6 0 6 1 4 n;1 3 -2 1 1 1 4;4 2 -2 1 1 1 4;2 9 -1 1 1 1 4;-3 7 0 3 4 4 1m;-1 0 0 0 0 0 4|Wizard|Staff|None|Long beard|R",
        "Witch|Witch|Ведьма|4a2d63 26262a 26262a 4a2d63 26262a e9c03f|-1 3 -1 8 4 6 1;0 7 0 6 1 4 4;2 7 -1 2 1 1 5;0 0 0 2 1 3 4m;0 2 0 2 1 3 4m;-1 3 -1 8 1 6 4|Witch|Broom|None|Long|L",
        "Pirate|Pirate|Пират|f2efe8 7a5232 26262a 7d221f b5342e cf9f35|0 7 0 6 1 4 4;0 9 0 6 1 4 4;0 11 0 6 1 4 4;-1 4 1 8 9 4 7d;-1 4 -1 2 9 2 Rm;0 6 0 6 1 4 k;2 6 -1 2 1 1 5|Pirate|Sword|None|Beard|L",
        "Ninja|Ninja|Ниндзя|26262a 26262a 26262a 26262a b5342e 8d9096|0 7 0 6 1 4 4;1 4 -1 1 3 1 4;1 11 -1 1 2 1 3;2 10 -1 2 1 1 3|None|Sword|Hood|None|L",
        "Astronaut|Spaceman|Космонавт|f2efe8 f2efe8 c3c6ca f2efe8 db7a2b 8d9096|-1 6 4 8 8 4 5;1 8 -1 4 3 1 5;2 9 -2 1 1 1 r;3 9 -2 1 1 1 e;0 6 0 6 1 4 5;-2 9 1 2 1 2 4m;0 3 0 2 1 3 4m;-1 6 1 0 0 0 4|Space|Flag|None|Short|L",
        "Hero|Superhero|Супергерой|2f62a8 2f62a8 b5342e 2f62a8 b5342e e9c03f|0 6 0 6 1 4 5;0 4 0 6 2 3 4;!1 9 -1 1 0 5555/5445/.55.|None|None|Cape|Short|L",
        "Santa|Santa Claus|Дед Мороз|b5342e b5342e 26262a b5342e f2efe8 cf9f35|-1 2 -1 8 5 6 1;-1 2 -1 8 1 6 4;0 7 0 6 1 4 k;2 7 -1 2 1 1 5;2 3 -2 2 10 1 4;-2 6 0 2 1 4 4m|Santa|Gift|None|Long beard|L",
        "Suit|Gentleman in a suit|Господин в костюме|26262a 26262a 26262a 26262a f2efe8 b5342e|0 4 1 6 2 3 1;2 8 -1 2 5 1 4;1 11 -1 1 2 1 3;4 11 -1 1 2 1 3;4 10 -1 1 1 1 r;-2 6 0 2 1 2 4m|Bowler|Case|Tie|Moustache|L",
        "Bride|Bride|Невеста|f2efe8 f2efe8 f2efe8 e7b994 e6d7b4 cf9f35|-1 0 -1 8 7 6 1;-2 0 -2 10 4 9 1;-3 0 0 12 2 9 1;0 6 0 6 1 4 4;1 12 -1 4 1 1 5;-3 0 0 12 1 9 4|Flower|Bouquet|Veil|Long|R",
        "Pupil|Pupil|Школьник|f2efe8 24365f 26262a f2efe8 24365f b5342e|0 7 0 6 1 4 4;1 7 -1 1 6 1 4m;0 7 4 6 6 1 4;2 11 -1 2 1 1 5;2 10 -1 1 1 1 5|None|Book|Backpack|Short|L",
        "Artist|Artist|Художник|f2efe8 26262a 7a5232 f2efe8 24365f b5342e|0 7 0 6 1 4 4>0,2,0*3;-2 8 0 2 1 2 4m;-2 10 0 2 1 2 4m;1 12 -1 4 1 1 5;2 11 -1 1 1 1 5|Beret|Palette|None|Bob|L",
        "Musician|Musician|Музыкант|26262a 24365f b5342e 26262a b5342e c3c6ca|2 6 -1 2 7 1 4;0 6 0 6 1 4 5;1 12 -1 1 1 1 5m;3 9 -2 1 2 1 5|Phones|Guitar|None|Mohawk|L",
        "Detective|Detective|Сыщик|c9b18a 484a50 7a5232 c9b18a 7a5232 26262a|-1 3 1 8 9 4 1;-1 3 -1 3 9 2 1m;2 8 -1 2 5 1 h;2 9 -2 1 3 1 r;-1 7 -1 8 1 6 4;3 7 -2 1 1 1 5;0 12 -1 6 2 6 1|Bowler|Magnifier|None|Moustache|L",
        "Viking|Viking|Викинг|7a5232 6a452b 4a3020 e7b994 c99a62 8d9096|-1 11 -1 8 2 6 4;0 6 0 6 1 4 k;2 6 -1 2 1 1 5;0 4 0 6 2 4 1;-1 12 -1 1 1 1 l>2,0,0*4;0 0 0 2 3 3 4m|Viking|Axe|None|Beard|L",
        "Cowboy|Cowboy|Ковбой|c98a4b 2f62a8 7a5232 b5342e 7a5232 e9c03f|0 6 -1 2 7 1 4m;0 6 4 6 7 1 4;0 6 0 6 1 4 N;2 6 -1 2 1 1 5;1 12 -1 4 1 1 r;2 11 -1 2 1 1 r;4 10 -2 1 1 1 5|Cowboy|Guitar|None|Moustache|L",
        "Samurai|Samurai|Самурай|7d221f 26262a 26262a 26262a 26262a cf9f35|0 8 -1 6 5 1 4;0 9 -1 6 1 1 1;0 11 -1 6 1 1 1;-1 3 -1 8 4 6 1;-1 4 -1 8 1 6 5;0 7 0 6 1 4 5;-3 11 0 3 2 4 1m;-3 9 0 2 2 4 4m|Samurai|Sword|None|None|L",
        "Kimono|Girl in a kimono|Девушка в кимоно|b5342e b5342e 26262a b5342e cf9f35 f2efe8|-1 0 0 8 7 4 1;-1 0 -1 8 1 5 5;-1 7 -1 8 3 6 4;1 8 4 4 3 2 5;1 11 -1 2 2 1 5;3 11 -1 2 2 1 5;-3 6 0 3 5 3 1m;0 3 -1 2 2 1 p;4 4 -1 1 1 1 p;-2 9 -1 1 1 1 h|Flower|Umbrella|None|Bun|R",
        "Clown|Clown|Клоун|e9c03f 2f62a8 b5342e 5c9440 b5342e f2efe8|-1 3 -1 8 5 6 1;0 3 -1 2 2 1 r;4 5 -1 2 2 1 b;1 10 -1 1 1 1 e;-1 12 -1 8 1 6 5;2 9 -1 2 2 1 r;0 6 4 2 2 1 p;0 0 -3 2 2 3 rm|Party|Balloon|Nose|Curly|L",
        "Vampire|Vampire|Вампир|26262a 26262a 26262a 26262a f2efe8 b5342e|2 7 -1 2 6 1 4;1 7 -1 1 5 1 R;4 7 -1 1 5 1 R;2 11 -2 2 1 1 r;-1 12 3 8 4 2 k;-1 12 2 1 3 2 rm;0 13 3 6 2 1 r|None|Cup|Cape|Back|L",
        "Angel|Angel|Ангел|f2efe8 f2efe8 e7b994 f2efe8 e9c03f cf9f35|-1 1 -1 8 6 6 1;0 7 0 6 1 4 4;-3 7 0 3 3 4 1m;-1 1 -1 8 1 6 4|Halo|Wand|Wings|Curly|L",
        "Sailor|Sailor|Моряк|f2efe8 24365f 26262a f2efe8 2f62a8 cf9f35|0 11 -1 6 2 1 4m;0 10 4 6 3 1 4;2 10 -1 2 2 1 h;2 9 -1 1 1 1 r;3 8 -1 1 2 1 r;0 6 0 6 1 4 k;-2 7 0 2 1 2 4m;0 8 0 6 1 4 9p|Sailor|Anchor|None|Short|L",
        "Robot|Robot|Робот|aab1b9 8d9096 484a50 8d9096 b5342e e9c03f|0 6 -1 6 7 6 1;1 8 -2 4 3 1 K;1 9 -3 1 1 1 r;2 9 -3 1 1 1 y;3 9 -3 1 1 1 e;-1 11 1 1 1 1 5m;2 12 0 2 2 3 5;-2 8 0 2 1 2 K m|None|None|Tin|None|L",
        "Skeleton|Skeleton|Скелет|26262a 26262a f2efe8 26262a f2efe8 f2efe8|2 6 -1 2 7 1 4;0 8 -1 6 1 1 4;0 10 -1 6 1 1 4;0 12 -1 6 1 1 4;1 6 -1 4 1 1 4;0 1 -0 1 5 1 4m;-2 7 0 1 5 1 4m|None|Lantern|Skull|None|L",
        "Dino|Dinosaur pyjamas|Пижама-динозавр|5c9440 5c9440 35602f 5c9440 e6d7b4 e9c03f|-1 4 -1 8 9 6 1;1 4 -2 4 7 1 4;2 0 5 2 5 2 1;2 0 6 2 2 4 1;3 6 5 1 2 1 5>0,3,0*2;3 3 7 1 1 1 5|None|Icecream|Dino|Short|L" };
    static readonly string[] Hairs = { "Auto|As the person has it|Как у героя", "None|Bald|Лысый", "Short|Short|Короткие", "Back|Combed back|Зачёсанные назад", "Bob|Bob|Каре", "Long|Long|Длинные", "Pony|Ponytail|Хвост", "Tails|Two tails|Два хвостика", "Bun|Bun|Пучок", "Curly|Curly|Кудри", "Mohawk|Mohawk|Ирокез", "Beard|Short with a beard|Короткие и борода", "Long beard|Long beard|Длинная борода", "Moustache|Short with a moustache|Короткие и усы" };
    static readonly string[] HairTones = { "Auto|By the variant|По варианту", "Brown|Brown|Каштановые", "Dark|Dark brown|Тёмно-каштановые", "Black|Black|Чёрные", "Blond|Blond|Светлые", "Red|Ginger|Рыжие", "Grey|Grey|Седые", "White|White|Белые", "Pink|Pink|Розовые", "Blue|Blue|Синие", "Green|Green|Зелёные" };
    static readonly int[] HairRgb = { 0x6a452b, 0x4a3020, 0x26262a, 0xe2bd62, 0xc2622d, 0x8d9096, 0xf2efe8, 0xe59aa8, 0x3f74b8, 0x5c9440 };
    static readonly string[] Skins = { "Auto|By the variant|По варианту", "Fair|Fair|Светлая", "Peach|Peach|Персиковая", "Tan|Tanned|Загорелая", "Brown|Brown|Коричневая", "Dark|Dark|Тёмная", "Green|Green (goblin)|Зелёная (гоблин)", "Blue|Blue (from the stars)|Голубая (со звёзд)" };
    static readonly int[] SkinRgb = { 0xf3cfb0, 0xe7b994, 0xcf9a6c, 0x9c6a44, 0x6b442c, 0x8fb067, 0x8fb8d6 };
    static readonly string[] Poses = { "Stand|Standing|Стоит", "Wave|Waving|Машет рукой", "Up|Both hands up|Руки вверх", "Open|Arms wide|Руки в стороны", "Front|Holding in front of it|Держит перед собой", "Hips|Hands on the hips|Руки в боки", "Walk|Walking|Идёт", "Sit|Sitting|Сидит" };
    const string Own = "Auto|As the person has it|Как у героя";
    static string[] HatsAuto => Join(Own, Hats); static string[] WearsAuto => Join(Own, Wears); static string[] HoldsAuto => Join(Own, Holds);
    static string[] Join(string first, string[] rest) { var o = new string[rest.Length + 1]; o[0] = first; rest.CopyTo(o, 1); return o; }

    public ShapeParameter[] Parameters => new[]
    {
        Menu("kind", "Who it is", "Кто это", Kinds), Slider("size", "Size, % (100: one and a half blocks)", "Размер, % (100: полтора блока)", 100, 25, 600), Slider("head", "Head, %", "Голова, %", 100, 60, 150),
        Menu("pose", "Pose", "Поза", Poses), Menu("hair", "Hair", "Причёска", Hairs), Menu("tone", "Colour of the hair", "Цвет волос", HairTones), Menu("skin", "Skin", "Кожа", Skins), Menu("look", "Eyes", "Глаза", Looks, 1),
        Menu("hat", "Hat", "Шапка", HatsAuto), Menu("wear", "What it wears", "Что надето", WearsAuto), Menu("hold", "In the hand", "В руке", HoldsAuto), Menu("main", "Colour of the clothes", "Цвет одежды", Paints), Menu("second", "Second colour", "Второй цвет", Paints),
        Slider("count", "How many", "Сколько", 1, 1, 12), Slider("gap", "Gap between them, voxels", "Промежуток между ними, вокс.", 4, 0, 48), Check("mix", "Everyone is different", "Все разные", true), Menu("floor", "Stands on", "Стоит на", Floors), Slider("seed", "Variant", "Вариант", 1, 1, 99)
    };

    public GeneratedShape Generate(Dictionary<string, object> p)
    {
        var a = new Args(p, Parameters); var g = new Pen(); double u = a["size"] / 100.0; int n = a["count"], floor = a["floor"]; double step = 18 + a["gap"] / u;
        var h = new Hand(g, u) { seed = a["seed"] }; if (floor > 0) Ground(h, floor, Floor(step * (n - 1) + 20.5), 18);
        double Dice(int i, int k) { uint v = (uint)(i * 374761393 + k * 668265263 + a["seed"] * 69069); v = (v ^ v >> 13) * 1274126177u; v ^= v >> 16; return (v & 0xffff) / 65536.0; }
        for (int i = 0; i < n; i++)
        {
            bool other = i > 0 && a.On("mix"); var f = Kinds[other ? (a["kind"] + 1 + (int)(Dice(i, 1) * (Kinds.Length - 1))) % Kinds.Length : a["kind"]].Split('|');
            string Of(string id, string[] all, string own) => other || a[id] == 0 ? own : IdOf(all[a[id]]);
            string hair = Of("hair", Hairs, f[8]), pose = other ? IdOf(Poses[(int)(Dice(i, 2) * 6)]) : IdOf(Poses[a["pose"]]);
            int tone = !other && a["tone"] > 0 ? HairRgb[a["tone"] - 1] : hair.EndsWith("beard") && (f[0] == "Santa" || f[0] == "Wizard") ? 0xf2efe8 : HairRgb[(int)(Dice(i, 3) * 6)], skin = !other && a["skin"] > 0 ? SkinRgb[a["skin"] - 1] : SkinRgb[(int)(Dice(i, 4) * 4.5)];
            Person(h.At((i - (n - 1) / 2.0) * -step, 0, 0), f, pose, a["head"] / 100.0, hair, tone, skin, IdOf(Looks[a["look"]]), Array.Find(Hats, s => IdOf(s) == Of("hat", HatsAuto, f[5])), Of("wear", WearsAuto, f[7]), Array.Find(Holds, s => IdOf(s) == Of("hold", HoldsAuto, f[6])), other ? -1 : PaintOf(a, "main"), other ? -1 : PaintOf(a, "second"));
        }
        Join(g.S, Max(1, (int)Ceiling(u))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
    }

    static void Person(Hand h, string[] f, string pose, double head, string hair, int tone, int skin, string look, string hat, string wear, string hold, int main, int second)
    {
        var rgb = Array.ConvertAll(f[3].Split(' '), Hex); string suit = f[7], id = f[0]; bool robe = f[9] == "R", cover = suit == "Hood" || suit == "Dino";
        int top = main < 0 ? rgb[0] : main; bool arms = rgb[3] == rgb[0], bare = rgb[3] == 0xe7b994, legsBare = rgb[1] == 0xe7b994, legsTop = rgb[1] == rgb[0];
        void Ink() { h.Set3('1', '2', '3', top).Set3('4', '9', '8', second < 0 ? rgb[4] : second).Set3('5', '7', '6', rgb[5]); }
        Ink(); h.Set('j', legsBare ? skin : legsTop ? top : rgb[1]).Set('q', rgb[2]).Set('u', bare ? skin : arms ? top : rgb[3]).Set3('x', 'X', 'D', skin).Set3('i', 'I', 'd', tone);
        // the letters: j legs, q shoes, u sleeves, x skin, i hair
        double b = 0, back = 2; // how much lower the body is when it sits
        if (pose == "Sit") { b = robe ? -3 : -4; h.Draw(6, 4, robe ? "-1 0 -5 8 4 8 1;0 1 -7 2 2 2 qm" : "0 0 -4 2 2 8 jm;0 0 -6 2 3 2 qm"); }
        else if (robe) h.Draw(6, 4, "0 0 -2 2 1 3 qm");
        else if (pose == "Walk") h.Draw(6, 4, "0 2 -1 2 4 3 j;0 0 -3 2 2 4 q;4 2 1 2 4 3 j;4 0 1 2 2 4 q;0 5 0 6 1 4 j");
        else h.Draw(6, 4, "0 0 0 2 6 3 jm;0 0 -1 2 2 4 qm;0 5 0 6 1 3 j");
        // when it sits the long clothes end at the seat: what would be under the floor is left out
        var body = h.At(0, b, 0); body.Draw(6, 4, "0 6 0 6 7 4 1"); Ink();
        foreach (string s in f[4].Split(';')) { var q = s.Split(' '); if (pose == "Sit" && s[0] != '!' && Num(q[1]) + b < 0) { double lo = Num(q[1]), hi = lo + Num(q[4]); if (hi + b <= 0) continue; q[1] = (-b).ToString(System.Globalization.CultureInfo.InvariantCulture); q[4] = (hi + b).ToString(System.Globalization.CultureInfo.InvariantCulture); body.Draw(6, 4, string.Join(" ", q)); } else body.Draw(6, 4, s); }
        // arms: r is the hand that holds, on the right of the viewer
        double hx = -6, hy = 6, hz = -1; bool holds = IdOf(hold) != "None";
        switch (pose)
        {
            case "Wave": body.Draw(6, 4, holds ? "-2 8 -2 2 2 5 u;-2 8 -4 2 2 2 x" : "-2 7 1 2 6 2 u;-2 6 1 2 1 2 x"); body.Draw(6, 4, "6 11 1 3 2 2 u;8 12 1 2 5 2 u;8 17 1 2 2 2 x"); hy = 8; hz = -5.5; break;
            case "Up": body.Draw(6, 4, "-3 11 1 3 2 2 um;-4 12 1 2 6 2 um;-4 18 1 2 2 2 xm"); hx = -6; hy = 18; hz = 0; break;
            case "Open": body.Draw(6, 4, "-6 11 1 6 2 2 um;-8 11 1 2 2 2 xm"); hx = -10; hy = 11; hz = 0; break;
            case "Front": body.Draw(6, 4, "-2 9 -2 2 2 5 um;-1 9 -4 2 2 2 xm;-2 10 1 2 3 2 um"); hx = 0; hy = 9; hz = -6; break;
            case "Hips": body.Draw(6, 4, "-2 11 1 2 2 2 um;-4 9 1 2 3 2 um;-3 7 1 2 2 2 um;-1 7 0 2 2 2 xm"); if (holds) { hx = -7; hy = 7; hz = -2; } break;
            case "Walk": body.Draw(6, 4, "-2 11 1 2 2 2 um;-2 8 -1 2 4 2 u;-2 7 -3 2 2 2 x;6 8 3 2 4 2 u;6 7 4 2 2 2 x"); hy = 7; hz = -5; break;
            case "Sit": body.Draw(6, 4, "-2 11 1 2 2 2 um;-2 8 -1 2 3 3 um;-1 7 -3 2 2 2 xm"); hx = 0; hy = 7.5; hz = -5; break;
            default: body.Draw(6, 4, holds ? "-2 7 1 2 6 2 um;6 6 1 2 1 2 x;-2 7 -2 2 2 4 u;-2 7 -4 2 2 2 x" : "-2 7 1 2 6 2 um;-2 6 1 2 1 2 xm"); if (holds) { hy = 7; hz = -5.5; } break;
        }
        // the head: 10 wide, 9 high, 9 deep, about its lower middle
        double y = 13 + b; var t = new Hand(h.At(0, y, 0), h.u * head); var face = t.At(0, 0, -5); string W = "0 0 0 10 9 9 ";
        if (suit == "Tin") face.Draw(10, 0, W + "1;1 6 -1 8 2 1 k;2 6 -1 2 2 1 cm;2 2 -1 6 2 1 K;3 2 -1 1 2 1 h>2,0,0*3;-1 3 3 1 3 3 5m;4 9 4 2 3 1 5;4 12 4 2 2 1 r");
        else if (suit == "Skull") { face.Draw(10, 0, W + "4;1 3 0 3 3 1 km;4 2 0 2 1 1 k;1 0 0 8 1 1 k;2 0 0 1 1 1 4>2,0,0*3;0 0 5 1 2 4 0m"); }
        else
        {
            face.Draw(10, 0, W + "x"); double ex = 2, ey = 3; Eyes(face, 10, ex, ey, look, 'k'); if (!cover) face.Draw(10, 0, "-1 3 4 1 2 2 xm"); face.Draw(10, 0, look == "Angry" ? "4 1 0 2 1 1 R" : "4 1 0 2 1 1 P;1 2 0 1 1 1 pm");
            if (cover)
            {
                face.Draw(10, 0, suit == "Hood" ? "0 5 -1 10 5 1 1;0 0 -1 10 3 1 1;-1 0 -1 1 10 11 1m;-1 0 9 12 10 1 1;-1 9 -1 12 1 11 1;-1 7 -1 12 1 11 4;2 7 10 2 1 2 4;1 4 10 2 4 1 4"
                    : "0 7 -1 10 3 1 1;-1 0 -1 1 10 11 1m;-1 0 9 12 10 1 1;-1 9 -1 12 2 11 1;0 -1 -1 10 1 11 1;1 10 -2 3 3 3 1m;2 11 -3 1 2 1 km;2 9 -3 6 1 2 1;3 8 -2 1 1 1 h>3,0,0*2;5 11 2 1 2 2 5>0,0,3*3;5 7 10 1 2 1 5;5 3 10 1 2 1 5");
            }
            else Hair(face, hair, IdOf(hat) != "None" && "Bow Flower Wreath Halo Ears Antlers Phones Kokoshnik".IndexOf(IdOf(hat), StringComparison.Ordinal) < 0);
            if (id == "Clown") face.Draw(10, 0, "4 2 -1 2 2 1 r;2 5 0 2 1 1 bm"); if (id == "Pirate") face.Draw(10, 0, "1 3 -1 3 2 1 k;4 5 -1 1 1 1 k;5 6 -1 5 1 1 k"); if (id == "Vampire") face.Draw(10, 0, "3 0 0 1 1 1 hm"); if (id == "Viking") face.Draw(10, 0, "1 -1 -2 2 3 1 im");
            if (id == "Bride" || suit == "Veil") face.Draw(10, 0, "-1 -4 9 12 14 1 h;-1 9 3 12 1 7 h;-1 2 6 1 8 4 hm;0 -8 10 10 6 1 h");
            string on = cover || suit == "Veil" || suit == "Nose" ? "None" : wear; if (on != "None") Dress(h.At(0, y, 0), face, on, 6, 4, y, 10, ex, ey);
        }
        if (IdOf(hat) != "None" && suit != "Skull" && suit != "Tin" || IdOf(hat) != f[5]) Put(new Hand(t.At(0, 9, -0.5), t.u * (hat.StartsWith("Knight") || hat.StartsWith("Space") ? 1.2 : 1.25)), hat);
        if (holds) Put(h.At(hx, Max(0, hy + b - Grip(hold) + 1), hz), hold);
    }

    /// <summary>Hair on a head 10 x 9 x 9; under a hat only what looks out of it.</summary>
    static void Hair(Hand f, string kind, bool hat)
    {
        string cap = hat ? "0 7 8 10 2 2 i;-1 4 4 1 5 6 im" : "-1 8 -1 12 2 11 i;0 10 0 10 1 9 i;-1 4 3 1 5 7 im;0 3 9 10 6 1 i;-1 7 -1 3 1 1 i;6 7 -1 5 1 1 i";
        switch (kind)
        {
            case "None": return;
            case "Short": f.Draw(10, 0, cap); break;
            case "Back": f.Draw(10, 0, hat ? cap : "0 9 0 10 1 9 i;-1 5 2 1 4 8 im;0 2 9 10 7 1 i;0 8 0 10 1 1 i;4 7 0 2 1 1 i;2 10 2 6 1 7 i"); break;
            case "Bob": f.Draw(10, 0, cap); f.Draw(10, 0, "-1 1 2 1 7 8 im;0 1 9 10 7 1 i;-1 1 1 1 5 1 Im"); if (!hat) f.Draw(10, 0, "0 7 -1 10 1 1 i"); break;
            case "Long": f.Draw(10, 0, cap); f.Draw(10, 0, "-1 -3 2 1 11 8 im;0 -5 9 10 13 1 i;1 -7 9 8 2 1 i;-1 -3 1 1 9 1 Im"); break;
            case "Pony": f.Draw(10, 0, cap); f.Draw(10, 0, "3 5 10 4 4 2 i;3 -2 11 4 8 2 i;4 -4 11 2 2 2 i;4 6 10 2 1 1 r"); break;
            case "Tails": f.Draw(10, 0, cap); f.Draw(10, 0, "-4 5 4 3 3 3 im;-5 -1 4 3 7 3 im;-4 -2 4 1 1 2 im;-2 6 5 1 1 1 rm"); break;
            case "Bun": f.Draw(10, 0, cap); f.Draw(10, 0, hat ? "3 3 10 4 4 3 i" : "3 10 4 4 1 4 i;o2 10 3 6 5 6 i;1 12 5 8 1 1 r"); break;
            case "Curly": f.Draw(10, 0, cap); f.Draw(10, 0, "o-3 5 1 4 5 5 im;o-3 2 4 4 5 5 im;o0 3 7 10 7 5 i"); if (!hat) f.Draw(10, 0, "o-2 7 -2 6 6 6 im;o1 9 1 8 4 8 i;o-2 7 4 6 6 6 im;o2 7 -2 6 4 4 I"); break;
            case "Mohawk": f.Draw(10, 0, "0 4 9 10 2 1 d;-1 4 4 1 3 5 dm;0 9 1 10 1 8 d"); if (!hat) f.Draw(10, 0, "4 9 0 2 4 9 i;4 13 1 2 1 6 I;4 7 0 2 2 1 i;4 4 9 2 6 1 i"); else f.Draw(10, 0, "4 4 9 2 4 2 i"); break;
            case "Beard": f.Draw(10, 0, cap); f.Draw(10, 0, "0 0 -1 10 2 1 i;-1 0 -1 1 5 5 im;1 -2 -1 8 2 2 i;2 2 -1 6 1 1 i;4 1 -1 2 1 1 P;3 -3 -1 4 1 1 i"); break;
            case "Long beard": f.Draw(10, 0, cap); f.Draw(10, 0, "0 0 -1 10 2 1 i;-1 0 -1 1 5 5 im;1 -3 -1 8 3 2 i;2 2 -2 6 1 1 i;4 1 -1 2 1 1 P;2 -6 -1 6 3 2 i;3 -8 -1 4 2 1 i;2 -5 -2 1 4 1 I>3,0,0*2;1 2 -1 1 1 1 im"); break;
            default: f.Draw(10, 0, cap); f.Draw(10, 0, "2 2 -1 6 1 1 i;1 1 -1 2 1 1 im"); break;
        }
    }

    // ---- hats, faces, clothes and things to hold ----
    // "Id|English|Русский|width depth main second grip|parts": a hat is made for a head 8 wide and stands with its middle on top of it,
    // a thing to hold stands on the ground, grip is the height where a hand takes it.
    static readonly string[] Hats = {
        "None|No hat|Без шапки|8 8 000000 000000 0|",
        "Bowler|Bowler|Котелок|10 10 26262a b5342e 0|i0 0 0 10 1 10 1;i2 1 2 6 1 6 4;d2 2 2 6 3 6 1",
        "TopHat|Top hat|Цилиндр|10 10 26262a b5342e 0|i0 0 0 10 1 10 1;i2 1 2 6 6 6 1;i2 1 2 6 1 6 4",
        "Cap|Baseball cap|Кепка|8 8 b5342e f2efe8 0|0 0 0 8 2 8 1;1 2 1 6 1 6 1;1 0 -3 6 1 3 1;3 3 3 2 1 2 4;3 1 -1 2 1 1 4",
        "Beanie|Bobble hat|Шапка с помпоном|10 10 2f62a8 f2efe8 0|0 -2 0 10 2 10 4;0 0 0 10 1 10 1;1 1 1 8 1 8 1;2 2 2 6 1 6 1;o3 3 3 4 3 4 4;0 -2 0 1 2 1 8>2,0,0*5",
        "Ushanka|Ushanka|Ушанка|10 10 7a5232 4a3020 0|0 0 0 10 3 10 1;1 3 1 8 1 8 1;1 0 -1 8 3 1 4;0 -6 3 1 6 4 4m;0 0 2 1 2 6 4m;4 1 -2 2 1 1 r;4 0 -2 1 1 1 r;5 2 -2 1 1 1 r",
        "Straw|Straw hat|Соломенная шляпа|12 12 e9c03f b5342e 0|i0 0 0 12 1 12 1;i3 1 3 6 1 6 4;d3 2 3 6 2 6 1",
        "Cowboy|Cowboy hat|Ковбойская шляпа|12 10 7a5232 26262a 0|1 0 1 10 1 8 1;0 1 1 1 1 8 1m;3 1 2 6 1 6 4;3 2 2 6 2 6 1;4 4 2 1 1 6 1m",
        "Sombrero|Sombrero|Сомбреро|16 16 e6d7b4 b5342e 0|i0 0 0 16 1 16 1;f0 1 0 16 1 16 4;c5 1 5 6 6 6 1;i5 1 5 6 1 6 4;f2 1 2 12 0 12 4p",
        "Witch|Witch's hat|Шляпа ведьмы|12 12 4a2d63 e9c03f 0|i0 0 0 12 1 12 1;i3 1 3 6 1 6 4;c3 2 3 6 5 6 1;5 6 5 2 2 2 1;6 8 5 2 1 2 1;7 9 5 2 1 1 1;5 1 2 2 1 1 5",
        "Wizard|Wizard's hat|Колпак волшебника|10 10 24365f e9c03f 0|i0 0 0 10 1 10 1;c1 1 1 8 10 8 1;4 2 0 1 1 5 4p;7 3 0 1 1 5 4p;5 5 0 1 1 5 4p;0 4 5 5 1 1 4p;3 7 0 1 1 10 4p;4 11 4 2 1 2 4",
        "Santa|Santa's hat|Колпак Деда Мороза|10 10 b5342e f2efe8 0|0 -1 0 10 2 10 4;c1 1 1 8 5 8 1;4 5 4 3 2 2 1;6 5 4 3 1 2 1;o8 3 4 3 3 3 4",
        "Party|Party cone|Праздничный колпак|6 6 e59aa8 e9c03f 0|c0 0 0 6 8 6 1;i0 0 0 6 1 6 4;0 3 0 6 1 6 4p;0 6 0 6 1 6 4p;2 8 2 2 2 2 r",
        "Cake|Birthday cake|Торт со свечками|8 8 e59aa8 f2efe8 0|i0 0 0 8 4 8 4;i0 2 0 8 2 8 1;1 1 0 1 1 8 1p>2,0,0*3;0 1 1 8 1 1 1p>0,0,2*3;2 4 2 1 2 1 cq;2 6 2 1 1 1 Zq;3 4 3 2 1 2 r",
        "Chef|Chef's hat|Поварской колпак|10 10 f2efe8 e6d7b4 0|i1 0 1 8 3 8 1;i1 0 1 8 1 8 4;o0 2 0 10 6 10 1;2 3 0 1 3 10 4p>3,0,0*3",
        "Crown|Crown|Корона|8 8 cf9f35 b5342e 0|0 0 0 8 2 8 1;1 0 1 6 2 6 0;0 2 0 1 2 1 1q;3 2 0 2 2 1 1k;0 2 3 1 2 2 1m;3 1 0 2 1 1 4k;0 1 3 1 1 2 4m",
        "Kokoshnik|Kokoshnik|Кокошник|12 8 b5342e cf9f35 0|!0 -3 1 1 0 ....4444..../..44111144../.4111551114./.4115555114./411555555114/411115511114/4111111111.4/4411....1144;0 -3 2 12 1 1 0;1 -3 1 1 1 1 hm",
        "Phones|Headphones|Наушники|12 6 26262a b5342e 0|1 0 2 10 1 2 1;1 -6 2 1 6 2 1m;0 -6 1 2 4 4 4m",
        "Flower|Flower|Цветок|5 5 e59aa8 e9c03f 0|2 0 2 1 2 1 e;!0 1 0 1 1 .1.1./11111/.141./11111/.1.1.;2 2 2 1 1 1 4",
        "Wreath|Flower wreath|Венок|10 10 5c9440 e9c03f 0|0 -1 0 10 1 10 1;0 0 0 10 1 10 1;1 0 1 8 1 8 0;1 0 0 2 2 1 *>3,0,0*3;1 0 9 2 2 1 *>3,0,0*3;0 0 2 1 2 2 *>0,0,3*3;9 0 2 1 2 2 *>0,0,3*3",
        "Bow|Bow|Бант|8 4 b5342e 7d221f 0|0 0 1 3 4 2 1m;1 1 1 2 2 2 3m;3 1 0 2 2 4 4",
        "Ears|Bunny ears|Заячьи ушки|8 4 f2efe8 e59aa8 0|1 0 1 2 6 1 1m;1 1 0 1 4 1 4m;0 0 1 8 1 1 4",
        "Antlers|Antlers|Рожки оленя|10 4 7a5232 b5342e 0|2 0 1 1 5 1 1m;1 2 1 1 1 1 1m;0 2 1 1 3 1 1m;3 4 1 1 2 1 1m;1 0 1 8 1 1 4",
        "Halo|Halo|Нимб|8 8 e9c03f f2efe8 0|f0 4 0 8 1 8 1;3 0 7 1 4 1 4",
        "Beret|Beret|Берет|10 10 b5342e 7d221f 0|i0 0 0 10 2 10 1;i1 2 1 8 1 8 1;4 3 4 1 1 1 4;i1 0 1 8 1 8 4",
        "Fez|Fez|Феска|6 6 7d221f 26262a 0|n0 0 0 6 4 6 1;2 4 2 2 1 2 4;-1 3 2 1 2 1 4;-1 1 2 1 2 1 5;0 4 2 2 1 1 4",
        "Graduate|Graduation cap|Шапка выпускника|12 12 26262a e9c03f 0|2 0 2 8 2 8 1;0 2 0 12 1 12 1;5 3 5 2 1 2 4;0 3 5 5 1 1 4;-1 0 5 1 4 1 4",
        "Propeller|Propeller cap|Кепка с пропеллером|8 8 e9c03f b5342e 0|0 0 0 8 2 8 1;1 2 1 6 1 6 1;0 0 2 8 3 2 4p;0 0 6 8 3 2 4p;1 0 -2 6 1 2 b;3 3 3 2 2 2 k;-1 5 3 10 1 2 4",
        "Pirate|Pirate hat|Пиратская шляпа|12 8 26262a f2efe8 0|2 0 1 8 2 6 1;0 1 0 12 2 2 1;1 3 0 10 1 2 1;3 4 0 6 1 2 1;0 1 6 12 2 1 1;1 3 6 10 1 1 1;!4 1 -1 1 0 .44./4444/4114/.44.",
        "Viking|Viking helmet|Шлем викинга|14 10 8d9096 cf9f35 0|3 0 1 8 2 8 1;4 2 2 6 1 6 1;3 0 0 8 1 1 4;6 0 0 2 4 1 4;1 0 4 2 2 2 Hm;0 1 4 1 3 2 Hm;0 4 4 1 1 1 hm",
        "Knight|Knight's helmet|Рыцарский шлем|10 10 aab1b9 b5342e 0|0 -8 0 10 9 10 1;1 1 1 8 1 8 1;1 -4 0 8 1 1 k;4 -8 -1 2 6 1 2;1 -7 0 1 1 1 k>2,0,0*2;6 -7 0 1 1 1 k>2,0,0*2;4 2 1 2 3 9 4;4 0 9 2 2 2 4",
        "Samurai|Samurai helmet|Самурайский шлем|12 10 7d221f cf9f35 0|d1 -1 0 10 5 10 1;1 -1 0 10 2 10 1;0 -4 4 1 4 6 1m;1 -4 9 10 4 1 1;!1 0 -1 1 0 4........4/44......44/.44....44./.44444444./...4444...",
        "Space|Space helmet|Шлем космонавта|10 10 f2efe8 db7a2b 0|0 0 0 10 1 10 1;0 -8 9 10 8 1 1;0 -8 4 1 8 6 1m;0 -8 0 1 8 1 1m;0 -8 0 10 1 10 1;1 1 1 8 1 8 1;4 1 0 2 1 1 z;4 1 1 2 1 8 4",
        "Hard|Hard hat|Строительная каска|10 10 e9c03f f2efe8 0|0 0 0 10 1 10 1;1 1 1 8 1 8 1;2 2 2 6 1 6 1;1 0 -1 8 1 1 1;4 0 1 2 4 8 4p;4 3 2 2 1 6 4",
        "Fire|Fire helmet|Каска пожарного|10 14 b5342e e9c03f 0|0 0 0 10 1 14 1;1 1 1 8 1 8 1;2 2 2 6 1 6 1;4 2 1 2 2 8 1;!3 1 0 1 0 .44./4444/4444;1 0 14 8 1 1 1",
        "Police|Police cap|Фуражка|10 10 24365f e9c03f 0|1 0 1 8 1 8 k;0 1 0 10 2 10 1;1 0 -1 8 1 2 k;4 1 -1 2 2 1 4",
        "Nurse|Cap with a cross|Шапочка с крестом|8 8 f2efe8 b5342e 0|0 0 0 8 2 6 1;0 2 0 8 1 3 1;!2 0 -1 1 0 .44./4444/4444/.44.",
        "Sailor|Sailor's cap|Бескозырка|10 10 f2efe8 24365f 0|1 0 1 8 1 8 4;i0 1 0 10 1 10 1;i1 2 1 8 1 8 1;3 -4 9 1 4 1 4;6 -3 9 1 3 1 4;4 3 4 2 1 2 r",
        "Mushroom|Mushroom cap|Гриб|12 12 b5342e f2efe8 0|d0 -1 0 12 6 12 1;i1 -2 1 10 1 10 H;2 1 0 2 2 12 4p;7 2 0 2 1 12 4p;0 1 4 12 2 2 4p;0 0 8 12 1 2 4p;5 4 4 2 1 2 4",
        "Pumpkin|Pumpkin|Тыква|8 8 db7a2b 35602f 0|o0 0 0 8 6 8 1;2 1 0 1 4 1 3>3,0,0*2;0 1 2 1 4 1 3>0,0,3*2;7 1 2 1 4 1 3>0,0,3*2;3 5 3 2 2 2 4;3 7 2 1 1 2 4",
        "Tangerine|Tangerine|Мандаринка|4 4 db7a2b 5c9440 0|o0 0 0 4 4 4 1;1 3 1 2 1 2 1;1 4 1 1 1 1 n;2 4 1 2 1 1 4",
        "Duckling|Duckling|Утёнок|5 7 e9c03f db7a2b 0|0 0 2 5 3 5 1;1 2 1 3 4 3 1;2 3 0 1 1 1 4;1 4 1 1 1 1 km;2 3 6 1 1 1 2;0 1 3 1 1 3 3m",
        "Cactus|Pot with a cactus|Горшок с кактусом|6 6 b06a43 5c9440 0|u0 0 0 6 4 6 1;f0 3 0 6 1 6 3;2 4 2 2 5 2 4;1 5 2 1 1 1 4;0 5 2 1 2 1 4;4 6 2 1 1 1 4;2 9 2 2 1 1 p" };
    static readonly string[] Wears = { "None|Nothing|Ничего", "BowTie|Bow tie|Бабочка", "Tie|Tie|Галстук", "Scarf|Scarf|Шарф", "Collar|Collar with a bell|Ошейник с колокольчиком", "Glasses|Glasses|Очки", "Sun|Sunglasses|Тёмные очки", "Monocle|Monocle|Монокль", "Moustache|Moustache|Усы",
        "Mask|Mask of a hero|Маска героя", "Cape|Cape|Плащ", "Backpack|Backpack|Рюкзак", "Wings|Wings|Крылья", "Bat|Bat wings|Крылья летучей мыши", "Medal|Medal|Медаль", "Garland|Garland of flowers|Гирлянда из цветов", "Ring|Swim ring|Надувной круг", "Tutu|Tutu|Балетная пачка", "Jet|Jetpack|Реактивный ранец" };
    static readonly string[] Holds = {
        "None|Nothing|Ничего|4 4 000000 000000 0|",
        "Flower|Flower|Цветок|5 2 e59aa8 e9c03f 3|2 0 1 1 7 1 e;3 3 1 1 1 1 e;!0 7 0 1 0 .1.1./11111/.141./11111/.1.1.;2 9 -1 1 1 1 4",
        "Bouquet|Bouquet|Букет|7 6 f2efe8 e59aa8 2|n2 0 1 3 3 3 e;u1 3 1 5 3 4 1;o0 5 0 7 4 6 E;1 8 1 2 1 2 *>2,0,0*3;0 6 2 1 2 2 *>6,0,0*2;1 8 3 2 1 2 *>2,0,0*3;1 6 -0 2 2 1 *>3,0,0*2",
        "Balloon|Balloon|Воздушный шарик|7 7 b5342e f2efe8 2|3 0 3 1 16 1 h;o0 16 0 7 8 7 1;3 15 3 1 1 1 3;1 20 0 2 2 3 4p",
        "Icecream|Ice cream|Мороженое|5 5 e59aa8 c99a62 2|2 0 2 1 2 1 4;1 2 1 3 2 3 4;o0 4 0 5 4 5 1;1 8 1 3 1 3 h;2 9 2 1 1 1 r",
        "Cup|Cup of coffee|Чашка кофе|6 5 f2efe8 7a5232 1|0 0 0 5 5 5 1;1 4 1 3 1 3 N;5 1 2 1 3 1 1;0 2 0 5 1 5 4p;+2 6 2 1 2 1 h",
        "Book|Book|Книга|6 3 b5342e cf9f35 1|0 0 0 6 7 3 1;1 0 1 5 7 1 h;1 0 0 5 7 1 1;2 3 -1 3 2 1 4",
        "Gift|Present|Подарок|7 7 b5342e e9c03f 1|0 0 0 7 5 7 1;3 0 0 1 5 7 4;0 0 3 7 5 1 4;1 5 3 2 2 1 4m;3 5 3 1 1 1 4",
        "Case|Suitcase|Чемоданчик|9 3 7a5232 cf9f35 6|0 0 0 9 6 3 1;1 0 0 1 6 3 4m;3 6 1 3 1 1 0;3 6 1 1 1 1 3>2,0,0*2;3 7 1 3 1 1 3",
        "Sword|Sword|Меч|5 1 aab1b9 cf9f35 1|2 0 0 1 3 1 n;0 3 0 5 1 1 4;1 4 0 3 9 1 1;2 13 0 1 2 1 1;2 4 0 1 9 1 2",
        "Shield|Shield|Щит|8 2 b5342e cf9f35 3|!0 0 0 1 0 44444444/41155114/41155114/45555554/45555554/41155114/41155114/.415514./..4554../...44...;3 3 1 2 3 1 n",
        "Axe|Axe|Топор|6 1 aab1b9 7a5232 3|1 0 0 1 13 1 4;2 8 0 2 4 1 1;4 7 0 1 6 1 1;0 9 0 1 2 1 1",
        "Hammer|Hammer|Молоток|5 3 484a50 9a6a3f 2|2 0 1 1 8 1 4;0 8 0 5 3 3 1",
        "Fork|Pitchfork|Вилы|5 1 8d9096 9a6a3f 5|2 0 0 1 13 1 4;0 13 0 5 1 1 1;0 14 0 1 4 1 1;2 14 0 1 4 1 1;4 14 0 1 4 1 1",
        "Broom|Broom|Метла|5 3 e9c03f 9a6a3f 9|n0 0 0 5 6 3 1;1 5 0 3 1 3 r;2 6 1 1 14 1 4",
        "Staff|Magic staff|Посох|5 5 7a5232 6fa9c4 8|2 0 2 1 18 1 1;0 18 2 1 3 1 1m;1 17 2 3 1 1 1;o1 18 1 3 3 3 4",
        "Wand|Star wand|Палочка со звездой|7 1 e9c03f f2efe8 1|3 0 0 1 7 1 4;!0 7 0 1 0 ...1.../...1.../1111111/.11111./.11111./11...11",
        "Pan|Frying pan with an egg|Сковорода с яичницей|7 2 26262a f2efe8 1|3 0 1 1 5 1 1;z0 5 0 7 7 2 1;z1 6 -1 5 5 1 4;3 8 -2 1 1 1 y",
        "Guitar|Guitar|Гитара|7 3 b5342e e6d7b4 9|z0 0 0 7 7 2 1;z1 5 0 5 5 2 1;3 3 -1 1 13 1 N;3 3 -1 1 1 1 4;2 4 -1 3 2 1 k;2 16 0 3 3 1 N;1 17 0 1 1 1 hm;3 6 0 1 11 1 N",
        "Umbrella|Umbrella|Зонтик|11 11 b5342e f2efe8 3|d0 20 0 11 4 11 1;g0 20 0 11 4 11 4;d1 20 1 9 3 9 0;5 0 5 1 25 1 n;4 0 5 1 1 1 n",
        "Lantern|Lantern|Фонарь|5 5 26262a ffb347 6|0 0 0 5 1 5 1;0 1 0 1 4 1 1q;1 1 1 3 4 3 4;0 5 0 5 1 5 1;1 6 1 3 1 3 1;2 7 2 1 1 1 1",
        "Rod|Fishing rod|Удочка|3 10 9a6a3f f2efe8 4|1 0 8 1 8 1 1;l1 8 8 1 17 1 1;1 6 1 1 11 1 4;1 5 1 1 1 1 r;0 5 7 3 2 2 K",
        "Magnifier|Magnifying glass|Лупа|6 1 cf9f35 a9d3df 1|2 0 0 2 5 1 n;z0 5 0 6 6 1 4;r0 5 0 6 6 1 1",
        "Palette|Palette and brush|Палитра и кисть|9 3 c99a62 7a5232 2|z0 0 1 9 7 1 1;1 3 0 1 1 1 r;3 5 0 1 1 1 y;5 5 0 1 1 1 b;7 3 0 1 1 1 e;4 1 0 2 1 1 h;l2 1 -1 7 9 -1 4;7 9 -1 1 2 1 r",
        "Flag|Flag|Флажок|9 1 b5342e f2efe8 3|8 0 0 1 16 1 n;0 10 0 8 6 1 1;0 12 0 8 2 1 4;8 16 0 1 1 1 5",
        "Sign|Sign with a heart|Табличка с сердцем|9 2 f2efe8 b5342e 3|4 0 1 1 7 1 w;0 6 1 9 8 1 w;0 7 0 9 6 1 1;!1 7 -1 1 0 .44.44./4444444/.44444./..444../...4...",
        "Anchor|Anchor|Якорь|9 2 484a50 cf9f35 8|4 0 0 1 10 1 1;1 0 0 7 1 1 1;0 1 0 1 2 1 1m;1 2 0 1 1 1 1m;2 8 0 5 1 1 4;r3 10 0 3 3 1 1",
        "Ball|Ball|Мяч|5 5 b5342e f2efe8 0|o0 0 0 5 5 5 1;0 2 0 5 1 5 4p",
        "Bone|Bone|Косточка|7 2 f2efe8 c3c6ca 0|1 1 0 5 1 2 1;0 0 0 2 1 2 1m;0 2 0 2 1 2 1m",
        "Bowl|Bowl of food|Миска с едой|7 7 2f62a8 7a5232 0|n0 0 0 7 3 7 1;i1 2 1 5 1 5 4;2 3 2 2 1 2 4;3 1 0 1 1 1 h",
        "Fish|Fish|Рыбка|8 2 6fa9c4 2f62a8 1|!0 0 0 2 0 ..1111..4/.1111114./1k1111144/.1111114./..1111..4",
        "Carrot|Carrot|Морковка|3 3 db7a2b 5c9440 3|1 0 1 1 2 1 1;c0 1 0 3 0 3 1;0 2 0 3 5 3 1;0 4 0 3 1 1 3;0 7 1 1 3 1 4;1 7 1 1 4 1 4;2 7 1 1 2 1 4" };
    static readonly string[] Looks = { "Dots|Dots|Точки", "Big|Big and shiny|Большие блестящие", "Happy|Happy|Весёлые", "Sleepy|Sleepy|Сонные", "Angry|Angry|Сердитые", "Hearts|In love|Влюблённые", "Cross|Dizzy|Крестики" };
    static string IdOf(string line) => line.Substring(0, line.IndexOf('|'));
    static double Grip(string line) => Num(line.Split('|')[3].Split(' ')[4]);
    static void Put(Hand h, string line, int main = -1, int second = -1)
    {
        var f = line.Split('|'); if (f[4].Length == 0) return; var q = f[3].Split(' ');
        h.Set3('1', '2', '3', main < 0 ? Hex(q[2]) : main).Set3('4', '9', '8', second < 0 ? Hex(q[3]) : second).Set3('5', '7', '6', 0xcf9f35); h.Draw(Num(q[0]), Num(q[1]), f[4]);
    }
    /// <summary>The eyes on a face w wide: the zero of the hand is the middle of its lower edge, x and y tell where the eyes are.</summary>
    static void Eyes(Hand h, double w, double x, double y, string look, char c, char light = 'h')
    {
        switch (look)
        {
            case "Dots": h.Draw(w, 0, $"{x} {y} 0 1 1 1 {c}m"); break;
            case "Big": h.Draw(w, 0, $"{x} {y} 0 2 2 1 {c}m;{x} {y + 1} 0 1 1 1 {light}m"); break;
            case "Happy": h.Draw(w, 0, $"{x - 1} {y} 0 1 1 1 {c}m;{x} {y + 1} 0 1 1 1 {c}m;{x + 1} {y} 0 1 1 1 {c}m"); break;
            case "Sleepy": h.Draw(w, 0, $"{x - 1} {y} 0 3 1 1 {c}m"); break;
            case "Angry": h.Draw(w, 0, $"{x} {y} 0 2 1 1 {c}m;{x - 1} {y + 2} 0 1 1 1 {c}m;{x} {y + 1} 0 1 1 1 {c}m;{x + 1} {y} 0 1 1 1 rm"); break;
            case "Hearts": h.Draw(w, 0, $"{x} {y} 0 2 2 1 rm;{x} {y + 1} 0 1 1 1 Pm"); break;
            default: h.Draw(w, 0, $"{x - 1} {y - 1} 0 1 1 1 {c}m;{x + 1} {y - 1} 0 1 1 1 {c}m;{x} {y} 0 1 1 1 {c}m;{x - 1} {y + 1} 0 1 1 1 {c}m;{x + 1} {y + 1} 0 1 1 1 {c}m"); break;
        }
    }
    static string Flip(string rows) => string.Join("/", Array.ConvertAll(rows.Split('/'), r => { var a = r.ToCharArray(); Array.Reverse(a); return new string(a); }));
    /// <summary>
    /// What is worn. neck: the middle of the neck (w wide, d deep), low above the ground. face: the middle of the lower edge of the face, which is fw wide,
    /// with the eyes at ex and ey.
    /// </summary>
    static void Dress(Hand neck, Hand face, string wear, double w, double d, double low, double fw, double ex, double ey, int main = -1, int second = -1)
    {
        void Ink(int m, int s) { neck.Set3('1', '2', '3', main < 0 ? m : main).Set3('4', '9', '8', second < 0 ? s : second).Set3('5', '7', '6', 0xcf9f35); }
        string N(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture); double front = -d / 2 - 1, W = w + 2, D = d + 2, half = fw / 2;
        void Wing(string rows, int width) { neck.At(0, -low * 0.75, d / 2).Draw(0, 0, $"!{N(-width)} 0 1 1 0 {rows};!0 0 1 1 0 {Flip(rows)};-1 3 0 2 3 1 3"); }
        switch (wear)
        {
            case "BowTie": Ink(0xb5342e, 0x7d221f); neck.At(0, -3, front).Draw(6, 0, "0 0 0 2 3 1 1m;2 1 0 2 1 1 4"); break;
            case "Tie": Ink(0xb5342e, 0x7d221f); neck.At(0, -7, front).Draw(2, 0, "0 1 0 2 5 1 1;0 0 0 1 1 1 1;0 6 0 2 1 1 4;0 3 0 2 1 1 2"); break;
            case "Scarf": Ink(0xb5342e, 0xf2efe8); neck.Draw(W, D, $"0 -2 0 {N(W)} 2 {N(D)} 1;0 -2 0 1 2 {N(D)} 4>3,0,0*{(int)(W / 3) + 1}"); neck.At(w / 4, -8, front - 1).Draw(2, 0, "0 0 0 2 7 1 1;0 0 0 2 1 1 4;0 3 0 2 1 1 4"); break;
            case "Collar": Ink(0xb5342e, 0xcf9f35); neck.Draw(W, D, $"0 -1 0 {N(W)} 1 {N(D)} 1"); neck.At(0, -3, front - 1).Draw(2, 0, "0 0 0 2 2 1 4"); break;
            case "Glasses": Ink(0x26262a, 0xa9d3df); face.At(0, 0, -1).Draw(fw, 0, $"r{N(ex - 1)} {N(ey - 1)} 0 4 4 1 1m;{N(half - 1)} {N(ey + 1)} 0 2 1 1 1;-1 {N(ey + 1)} 1 1 1 3 1m;-1 {N(ey + 1)} 0 {N(ex)} 1 1 1m"); break;
            case "Sun": Ink(0x26262a, 0x484a50); face.At(0, 0, -1).Draw(fw, 0, $"{N(ex - 1)} {N(ey - 1)} 0 3 2 1 1m;{N(ex - 1)} {N(ey)} 0 1 1 1 4m;-1 {N(ey + 1)} 0 {N(fw + 2)} 1 1 1;-1 {N(ey + 1)} 1 1 1 3 1m"); break;
            case "Monocle": Ink(0xcf9f35, 0xa9d3df); face.At(0, 0, -1).Draw(fw, 0, $"r{N(ex - 1)} {N(ey - 1)} 0 4 4 1 1;{N(ex - 1)} {N(ey - 4)} 0 1 4 1 1"); break;
            case "Moustache": Ink(0x4a3020, 0x4a3020); face.At(0, 0, -1).Draw(fw, 0, $"{N(half - 3)} {N(ey - 3)} 0 3 1 1 1m;{N(half - 4)} {N(ey - 2)} 0 1 1 1 1m;{N(half - 3)} {N(ey - 3)} -1 6 1 1 1"); break;
            case "Mask": Ink(0x26262a, 0xf2efe8); face.Draw(fw, 0, $"0 {N(ey - 1)} -1 {N(ex)} 3 1 1m;{N(half - 1)} {N(ey)} -1 2 2 1 1;-1 {N(ey - 1)} -1 1 3 5 1m;{N(ex)} {N(ey + 1)} -1 {N(half - ex)} 1 1 1m"); break;
            case "Cape": Ink(0xb5342e, 0xe9c03f); double l = Max(3, low - 1); neck.At(0, -l, d / 2).Draw(W, 0, $"0 1 0 {N(W)} {N(l)} 1 1;-1 0 1 {N(W + 2)} {N(l * 0.6)} 1 1;-1 0 1 {N(W + 2)} 1 1 4;0 {N(l)} 0 {N(W)} 1 1 4"); neck.At(0, -1, front).Draw(w, 0, "0 0 0 1 1 1 4m"); break;
            case "Backpack": Ink(0x2f62a8, 0xe9c03f); neck.At(0, -8, d / 2).Draw(8, 0, "0 0 0 8 7 4 1;1 7 0 6 1 3 1;1 1 4 6 3 1 4;3 2 5 2 1 1 k;3 8 1 2 1 1 k"); neck.At(0, -6, front).Draw(w, 0, "1 0 0 1 6 1 3m"); break;
            case "Wings": Ink(0xf2efe8, 0xc3c6ca); Wing("......11/....1111/..111111/.1111111/11111111/14141411/.1.14141/......1.", 9); break;
            case "Bat": Ink(0x26262a, 0x4a2d63); Wing("1......../11.....11/141...111/14411.111/144441111/144441111/1.44.4411/...4..4.1", 10); break;
            case "Medal": Ink(0x2f62a8, 0xcf9f35); neck.At(0, -7, front).Draw(4, 0, "0 4 0 1 3 1 1m;1 3 0 2 2 1 1;0 0 0 4 3 1 4;1 1 0 2 1 1 r"); break;
            case "Garland": Ink(0x5c9440, 0xe9c03f); { var s = new System.Text.StringBuilder($"0 -2 0 {N(W)} 1 {N(D)} 1;"); for (int i = 0; i < W; i += 2) s.Append($"{i} -2 -1 2 2 1 *;{i} -2 {N(D)} 2 2 1 *;"); for (int i = 0; i < D; i += 2) s.Append($"-1 -2 {i} 1 2 2 *;{N(W)} -2 {i} 1 2 2 *;"); neck.Draw(W, D, s.ToString()); } break;
            case "Ring": Ink(0xb5342e, 0xf2efe8); { double a = Max(w, d) + 8; string q = $"0 {N(-low * 0.62)} 0 {N(a)} 3 {N(a)}"; neck.Draw(a, a, $"i{q} 1;g{q} 4"); } break;
            case "Tutu": Ink(0xe59aa8, 0xf2efe8); { double a = Max(w, d) + 7; neck.Draw(a, a, $"i0 {N(-low * 0.6)} 0 {N(a)} 1 {N(a)} 1;i1 {N(-low * 0.6 + 1)} 1 {N(a - 2)} 1 {N(a - 2)} 4;f0 {N(-low * 0.6)} 0 {N(a)} 1 {N(a)} 2"); } break;
            case "Jet": Ink(0xaab1b9, 0xb5342e); neck.At(0, -8, d / 2).Draw(8, 0, "i0 0 0 4 8 4 1m;i0 6 0 4 1 4 4m;c0 8 0 4 2 4 4m;i1 -2 1 2 2 2 Zm;1 -3 1 1 1 1 rm;3 3 1 2 2 2 k"); neck.At(0, -6, front).Draw(w, 0, "1 0 0 1 6 1 km"); break;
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
    static readonly string[] Floors = { "None|None|Нет", "Board|Board|Доска", "Round|Round plinth|Круглая подставка", "Plinth|Stone plinth|Каменный постамент", "Grass|Grass|Трава", "Rug|Rug|Коврик", "Tiles|Tiles|Плитка" };
    static int Hex(string s) => int.Parse(s, System.Globalization.NumberStyles.HexNumber);
    static double Num(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
    static int PaintOf(Args a, string id) => a[id] == 0 ? -1 : PaintRgb[a[id] - 1];
    /// <summary>What stands under the things: w by d voxels, its top at the zero.</summary>
    static void Ground(Hand h, int kind, double w, double d)
    {
        string W = w.ToString(System.Globalization.CultureInfo.InvariantCulture), D = d.ToString(System.Globalization.CultureInfo.InvariantCulture); double m = Max(w, d);
        if (kind == 1) h.Draw(w, d, $"0 -2 0 {W} 2 {D} W;1 -1 1 {w - 2} 1 {d - 2} w");
        else if (kind == 2) h.Draw(m, m, $"i0 -2 0 {m} 1 {m} W;i1 -1 1 {m - 2} 1 {m - 2} w");
        else if (kind == 3) h.Draw(w, d, $"0 -8 0 {W} 1 {D} g;1 -7 1 {w - 2} 5 {d - 2} G;0 -2 0 {W} 1 {D} g;1 -1 1 {w - 2} 1 {d - 2} G");
        else if (kind == 4) h.Draw(w, d, $"0 -1 1 {W} 1 {d - 2} e;1 -1 0 {w - 2} 1 {D} e;1 -2 1 {w - 2} 1 {d - 2} n;+0 0 1 1 1 1 E;+{w - 2} 0 2 1 1 1 E;+1 0 {d - 2} 1 2 1 E;+{w - 3} 0 {d - 2} 1 1 1 y");
        else if (kind == 5) h.Draw(w + 2, d, $"1 -1 0 {W} 1 {D} r;2 -1 1 {w - 2} 1 {d - 2} H;3 -1 2 {w - 4} 1 {d - 4} b;0 -1 0 1 1 1 Hm>0,0,2*{(int)(d / 2 + 0.5)}");
        else if (kind == 6) { var s = new System.Text.StringBuilder(); for (int i = 0; i * 4 < w; i++) for (int j = 0; j * 4 < d; j++) s.Append($"{i * 4} -1 {j * 4} {Min(4, w - i * 4)} 1 {Min(4, d - j * 4)} {((i + j) % 2 == 0 ? 'h' : 'g')};"); h.Draw(w, d, s.ToString()); }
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
