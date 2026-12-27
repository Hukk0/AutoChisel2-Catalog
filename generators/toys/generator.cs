using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ToysGenerator : IShapeGenerator
{
    public string Name => "Toys";
    public string DisplayName => Lang.L("Toys and nursery", "Игрушки и детская");
    public string Description => Lang.L(
        "Toys and nursery things: teddy bear, rocking horse, nutcracker, nesting dolls, tin robot, wooden train, building blocks, stacking rings, abacus, jack-in-the-box, humming top, puppet theatre, dolls' house, kite, toy box, balloons, arcade and pinball machines, cot, cradle, baby carriage, play tent.",
        "Игрушки и вещи для детской: плюшевый мишка, лошадка-качалка, щелкунчик, матрёшки, жестяной робот, деревянный поезд, кубики, пирамидка, счёты, чёртик из табакерки, юла, кукольный театр и домик, воздушный змей, ящик с игрушками, шары, игровой автомат и пинбол, кроватка, колыбель, коляска, вигвам.");

    public ShapeParameter[] Parameters => Common(ToyThings, "Toy", "Игрушка", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, ToyThings);

    static readonly string[] ToyThings = {
        "Teddy|Teddy bear|Плюшевый мишка|14 13 9a6a3f e6d7b4 b5342e|z0 0 0 5 5 6 1m;z1 1 -1 3 3 1 4m;o2 1 3 10 9 9 1;o4 2 2 6 6 3 4;o0 5 3 4 6 4 1m;o2 9 2 10 9 9 1;o5 10 0 4 4 4 4;6 12 -1 2 1 1 k;4 13 2 1 1 1 km;o1 15 5 4 4 3 1m;2 16 4 2 2 1 4m;4 8 1 2 2 2 5m;6 8 1 2 2 1 7",
        "Bunny|Plush bunny|Плюшевый заяц|10 12 c3c6ca f2efe8 e59aa8|0 0 0 4 3 6 1m;1 1 -1 2 1 1 5m;o0 0 1 10 9 9 1;o2 1 0 6 6 3 4;0 4 1 2 4 3 1m;o1 7 1 8 8 8 1;1 14 4 3 9 2 1m;2 15 3 1 7 1 5m;4 11 0 2 1 1 5;2 12 1 1 1 1 km;4 9 0 2 1 1 h;o3 2 9 4 4 3 4;+4 3 -1 2 5 2 o;+4 8 -1 2 1 2 e",
        "RockingHorse|Rocking horse|Лошадка-качалка|12 29 c99a62 b5342e 4a3020|1 1 5 2 1 19 4m;1 2 2 2 1 3 4m;1 2 24 2 1 3 4m;1 3 0 2 1 2 4m;1 3 27 2 1 2 4m;1 2 7 10 1 2 4;1 2 20 10 1 2 4;2 3 7 2 8 2 1m;2 3 20 2 8 2 1m;z2 9 6 8 8 17 1;2 16 11 8 1 7 4;1 11 12 1 6 4 4m;3 17 17 6 2 1 4;3 14 4 6 8 5 1;3 19 0 6 6 7 1;4 19 -2 4 4 2 1;3 25 5 1 2 1 1m;2 22 1 1 1 1 km;4 20 -3 1 1 1 km;5 15 9 2 11 2 5;5 25 2 2 1 6 5;5 11 23 2 5 2 5;5 6 24 2 6 2 5;0 20 6 12 1 1 4;2 21 -1 8 1 1 4",
        "Nutcracker|Nutcracker|Щелкунчик|10 8 b5342e 24365f cf9f35|0 0 0 10 1 8 w;2 5 2 2 4 3 hm;2 1 1 2 4 4 km;1 9 1 8 8 5 1;1 10 0 8 1 1 h;3 11 0 1 1 1 5m>0,2,0*3;0 16 1 2 1 5 5m;-1 10 2 2 6 3 1m;-1 8 2 2 2 3 fm;2 17 1 6 6 5 f;2 17 0 6 1 1 h;3 18 0 4 1 1 h;3 19 0 4 1 1 k;3 21 0 1 1 1 km;2 17 6 6 6 1 h;1 23 0 8 7 6 4;1 23 -1 8 1 1 5;4 26 -1 2 2 1 5;+4 30 2 2 2 2 r",
        "Matryoshka|Nesting dolls|Матрёшки|31 10 b5342e e9c03f 2f8f8c|o0 0 0 10 11 10 1;o1 9 1 8 8 8 4;!3 11 0 1 0 .ff./kffk/ffff/.rr.;!2 2 0 1 0 .hhhh./hehheh/hrrrrh/hhrrhh/.heeh./..hh..;o11 0 1 8 9 8 4;o12 7 2 6 7 6 1;!13 9 1 1 0 .ff./kffk/.rr.;!13 2 1 1 0 hhhh/hrrh/heeh/.hh.;o20 0 2 6 7 6 5;o21 5 3 4 6 4 y;!22 7 2 1 0 ff/ff;22 2 2 2 2 1 h;o27 0 3 4 5 4 v;o27 4 3 4 4 4 p;28 5 2 2 1 1 f",
        "Robot|Tin robot|Жестяной робот|12 10 2f8f8c b5342e c3c6ca|1 0 0 4 2 8 4m;2 2 3 2 4 3 5m;1 6 1 10 9 7 1;3 8 0 6 5 1 5;4 11 -1 1 1 1 r;6 11 -1 1 1 1 y;7 11 -1 1 1 1 e;4 9 -1 4 1 1 k;-1 10 3 2 4 3 5m;-1 7 2 2 3 4 1m;-1 6 1 2 1 2 4m;4 15 3 4 1 3 5;2 16 1 8 6 7 1;3 18 0 2 2 1 ym;4 17 0 4 1 1 k;1 18 3 1 2 3 5m;5 22 4 2 2 1 5;5 24 3 2 2 2 r;+5 10 8 2 1 2 5;+3 9 10 6 3 1 5",
        "Train|Wooden train|Деревянный поезд|12 54 b5342e 2f62a8 e9c03f|2 2 2 8 2 18 k;x1 0 3 1 5 5 5m;x1 0 9 1 5 5 5m;x1 0 15 1 5 5 5m;z2 4 2 8 7 12 1;z3 5 1 6 5 1 5;i4 10 4 4 4 4 k;i3 14 3 6 1 6 5;d4 10 9 4 3 4 5;1 4 14 10 10 7 4;0 14 13 12 1 9 1;3 9 13 2 3 1 Cm;0 9 16 1 3 3 Cm;3 1 0 6 2 2 5;5 2 20 2 1 3 k;2 2 23 8 2 13 k;x1 0 24 1 5 5 5m;x1 0 30 1 5 5 5m;1 4 23 10 5 13 e;2 6 24 8 4 11 0;+3 6 25 4 4 4 r;+5 6 30 4 5 4 y;+3 10 26 3 3 3 b;5 2 36 2 1 3 k;2 2 39 8 2 14 k;x1 0 40 1 5 5 5m;x1 0 47 1 5 5 5m;1 4 39 10 2 14 o;z2 6 39 4 4 14 wm;z4 9 39 4 4 14 l;1 4 41 1 7 1 5m>0,0,9*2",
        "Blocks|Building block castle|Замок из кубиков|24 12 b5342e 2f62a8 e9c03f|0 0 2 6 8 6 1;18 0 2 6 8 6 4;6 0 3 4 8 4 5;14 0 3 4 8 4 e;6 8 3 12 3 4 w;8 11 3 8 5 4 o;j7 16 2 10 5 6 1;i1 8 3 4 6 4 5;i19 8 3 4 6 4 1;c0 14 2 6 6 6 4;c18 14 2 6 6 6 e;10 13 2 4 2 1 h;+2 0 -4 3 3 3 e;+13 0 -3 3 3 3 v;+8 0 -5 4 2 2 y",
        "Letters|Alphabet cubes|Кубики с буквами|18 11 f2efe8 9a6a3f b5342e|0 0 2 8 8 8 4;1 1 1 6 6 1 1;!2 2 0 1 0 bbb./b..b/bbb./b..b/bbb.;9 0 0 8 8 8 4;10 1 -1 6 6 1 1;!11 2 -2 1 0 .rr./r..r/rrrr/r..r/r..r;4 8 1 8 8 8 4;5 9 0 6 6 1 1;!6 10 -1 1 0 .eee/e.../e.../e.../.eee;0 1 3 1 6 6 y;16 1 1 1 6 6 o;5 15 2 6 1 6 p",
        "Rings|Stacking rings|Пирамидка|14 14 b5342e e9c03f 2f62a8|i1 0 1 12 2 12 w;i0 2 0 14 3 14 1;i1 5 1 12 3 12 o;i2 8 2 10 3 10 4;i3 11 3 8 3 8 e;i4 14 4 6 3 6 5;o4 17 4 6 5 6 1",
        "Abacus|Abacus|Счёты|26 8 9a6a3f b5342e c3c6ca|0 0 3 2 22 2 1m;0 20 3 26 2 2 2;0 1 3 26 2 2 2;1 0 0 3 1 8 3m;2 5 3 22 1 1 5>0,3,0*5;x3 4 2 1 3 3 r>2,0,0*7;x3 7 2 1 3 3 o>2,0,0*4;x20 7 2 1 3 3 o>2,0,0*2;x3 10 2 1 3 3 y>2,0,0*6;x3 13 2 1 3 3 e>2,0,0*3;x17 13 2 1 3 3 e>2,0,0*3;x3 16 2 1 3 3 b>2,0,0*5;x21 16 2 1 3 3 b",
        "JackBox|Jack-in-the-box|Чёртик из табакерки|12 13 2f62a8 b5342e e9c03f|0 0 0 12 11 12 1;0 0 0 12 1 12 5;0 10 0 12 1 12 5;!3 3 -1 1 0 ..yy../.yyyy./yyyyyy/.yyyy./..yy..;0 11 11 12 11 1 4;1 12 10 10 9 1 y;5 11 5 2 7 2 g;f3 11 3 6 1 6 G>0,2,0*3;4 11 4 4 1 4 g>0,2,0*3;o2 17 2 8 8 8 f;5 20 0 2 2 2 r;3 22 1 1 1 1 km;4 18 1 4 1 1 r;f1 16 1 10 1 10 y;i2 16 2 8 1 8 y;c3 24 3 6 6 6 4;5 29 5 2 2 2 y;+12 5 5 3 1 1 5;+14 5 5 1 3 1 5",
        "Top|Humming top|Юла|14 14 b5342e e9c03f 2f62a8|6 0 6 2 2 2 5;u1 2 1 12 4 12 1;i0 6 0 14 3 14 4;f0 7 0 14 1 14 5;n1 9 1 12 4 12 1;i4 12 4 6 1 6 4;6 13 6 2 5 2 h;i4 18 4 6 2 6 5",
        "Puppets|Puppet theatre|Кукольный театр|32 14 7d3f2a b5342e cf9f35|0 0 2 32 12 12 1;1 1 1 30 10 1 3;!8 3 0 1 0 ......5...5....../.....55...55...../.5555.55.55.5555./..5555.555.5555../.....5555555...../......5...5......;0 12 2 3 22 3 1m;3 12 13 26 22 1 C;0 34 1 32 4 4 1;4 38 2 24 2 3 1;10 40 2 12 2 3 1;0 34 0 32 1 1 5;3 12 4 6 20 2 4m;4 12 3 1 20 1 8m>2,0,0*2;3 30 3 26 4 1 4;4 29 3 2 1 1 5>4,0,0*6;3 12 5 1 22 8 1m;+o19 22 11 6 6 1 y;+11 12 7 4 6 3 b;+o10 18 6 5 5 5 f;+10 21 6 5 3 5 y;+13 20 5 1 1 1 k;+11 20 5 1 1 1 k;+17 12 7 4 5 3 e;+o17 17 6 5 5 5 f;+c17 21 6 5 5 5 r;+18 19 5 1 1 1 k;+20 19 5 1 1 1 k",
        "DollHouse|Dolls' house|Кукольный домик|32 15 f2efe8 e59aa8 b5342e|0 0 0 32 1 14 w;0 1 0 1 24 14 1m;0 1 13 32 24 1 1;1 12 1 30 1 12 w;15 1 2 1 23 11 4;1 24 1 30 1 12 w;j-2 25 -1 36 13 16 5;j1 25 -1 30 10 1 1;z14 28 -2 4 4 1 C;5 16 12 5 5 1 C;21 16 12 5 5 1 C;6 5 12 4 4 1 C;+3 1 6 7 3 6 h;+3 4 6 7 1 4 b;+3 1 11 7 6 1 w;+11 1 9 3 5 3 w;+12 6 10 1 3 1 y;+19 1 4 7 1 6 r;+21 5 5 5 1 4 w;+23 1 6 1 4 1 w;+18 1 9 2 6 2 l;+27 1 8 3 9 4 w;+3 13 7 9 3 5 t;+3 16 11 9 2 1 t;+12 13 10 2 7 2 e;+18 13 8 4 4 4 h;+18 17 10 4 6 1 C;+24 13 8 5 9 4 l;+25 14 7 1 1 1 y;+27 14 7 1 1 1 y;24 30 6 3 10 4 g;23 39 5 5 1 6 S",
        "Kite|Kite|Воздушный змей|16 8 b5342e 2f62a8 e9c03f|i4 0 0 8 1 8 w;7 1 3 2 6 2 w;!0 6 3 1 0 .......11......./......1144....../.....111444...../....11114444..../...1111144444.../..111111444444../.11111114444444./55555555eeeeeeee/.5555555eeeeeee./..555555eeeeee../...55555eeeee.../....5555eeee..../.....555eee...../......55ee....../.......5e.......;l3 1 2 6 6 2 h;+0 1 1 3 1 2 1;+4 2 1 2 1 2 4;+4 4 1 3 1 2 5",
        "Cube|Puzzle cube|Кубик-головоломка|13 13 26262a b5342e e9c03f|0 0 0 13 13 13 1;1 1 0 3 3 1 *>4,0,0*3;1 5 0 3 3 1 *>4,0,0*3;1 9 0 3 3 1 *>4,0,0*3;1 12 1 3 1 3 *>4,0,0*3;1 12 5 3 1 3 *>4,0,0*3;1 12 9 3 1 3 *>4,0,0*3;0 1 1 1 3 3 *>0,0,4*3;0 5 1 1 3 3 *>0,0,4*3;0 9 1 1 3 3 *>0,0,4*3;12 1 1 1 3 3 *>0,0,4*3;12 5 1 1 3 3 *>0,0,4*3;12 9 1 1 3 3 *>0,0,4*3;1 1 12 3 3 1 *>4,0,0*3;1 5 12 3 3 1 *>4,0,0*3;1 9 12 3 3 1 *>4,0,0*3",
        "ToyBox|Box of toys|Ящик с игрушками|28 16 9a6a3f 2f8f8c e9c03f|0 0 0 28 12 16 1;1 1 1 26 12 14 0;1 1 1 26 7 14 3;0 4 -1 28 1 1 2;0 8 -1 28 1 1 2;!11 3 -2 1 0 ..55../555555/.5555./.5..5./5....5;0 12 15 28 13 1 4;1 13 14 26 11 1 9;+o2 7 3 8 8 8 r;+2 11 3 8 1 8 h;+10 7 4 7 7 7 y;+11 8 3 5 5 1 b;+o18 8 3 7 7 7 w;+o18 13 6 3 3 2 w;+o23 13 6 3 3 2 w;+19 12 3 1 1 1 k;+22 12 3 1 1 1 k;+20 10 2 3 2 2 H;+13 8 11 2 12 2 l;+11 14 11 6 1 2 5;+i4 9 11 5 9 3 e",
        "Sand|Bucket, spade and sandcastle|Ведёрко, совок и замок из песка|26 22 b5342e e9c03f 2f62a8|0 0 1 26 1 20 H;1 0 0 24 1 22 H;2 1 2 22 1 17 H;n2 2 10 7 7 7 4;n15 2 10 7 7 7 4;7 2 11 10 5 5 4;7 7 11 2 1 5 4>4,0,0*3;11 2 10 2 3 1 8;4 9 12 1 1 1 0;+5 8 13 1 5 1 w;+6 11 13 3 2 1 r;u2 2 2 7 7 7 1;f2 8 2 7 1 7 2;i3 7 3 5 1 5 H;+2 9 5 1 3 1 h;+8 9 5 1 3 1 h;+3 12 5 5 1 1 h;+16 2 2 3 1 5 5;+17 2 7 1 1 4 w;+o11 2 3 3 2 3 p",
        "Balloons|Bunch of balloons|Связка шаров|18 14 b5342e 2f62a8 e9c03f|5 0 4 6 5 5 1;5 0 6 6 5 1 h;7 0 4 2 5 5 h;l7 5 6 3 19 4 h;l8 5 6 8 24 7 h;l9 5 6 14 18 4 h;l8 5 6 5 14 10 h;l8 5 6 13 23 10 h;o0 19 1 7 8 7 1;o5 24 4 7 8 7 4;o11 18 1 7 8 7 5;o2 14 7 7 8 7 e;o11 23 7 7 8 7 o;1 24 1 1 1 1 h;12 23 1 1 1 1 h",
        "BalloonDog|Balloon dog|Собачка из шарика|8 23 b5342e b5342e b5342e|i0 0 6 4 8 4 1m;i0 0 17 4 8 4 1m;z1 6 7 6 6 13 1;i2 11 6 4 7 4 1;z2 17 0 4 4 8 1;3 18 -1 2 2 1 3;i0 17 7 3 6 3 1m;i3 11 19 2 6 2 1;o2 16 18 4 3 4 1;2 9 9 1 1 3 2",
        "ToyCastle|Toy castle|Игрушечный замок|20 18 c3c6ca 2f62a8 b5342e|0 0 1 20 1 16 e;1 0 0 18 1 18 e;2 1 3 16 8 12 1;2 9 3 2 1 1 1>4,0,0*4;2 9 14 2 1 1 1>4,0,0*4;i0 1 1 5 11 5 2q;f0 11 1 5 1 5 3q;c0 12 1 5 6 5 4q;8 1 2 4 6 1 3;9 1 1 2 5 1 W;7 9 6 6 9 6 2;f6 17 5 8 1 8 3;c6 18 5 8 7 8 5;9 13 5 2 2 1 k;2 7 0 1 2 1 km;+9 24 8 1 4 1 w;+10 26 8 3 2 1 y;+9 1 -1 2 1 2 l",
        "Dino|Plush dinosaur|Плюшевый динозавр|12 31 5c9440 94b85a e9c03f|i1 0 9 4 5 4 1m;i1 0 17 4 5 4 1m;1 0 8 1 1 1 hm;3 0 8 1 1 1 hm;o1 3 8 10 10 14 1;o3 3 7 6 7 10 4;4 9 5 4 10 5 1;4 10 4 4 7 1 4;o2 17 -1 8 7 9 1;2 21 2 1 1 1 km;4 20 -2 1 1 1 km;3 18 -1 6 1 1 4;z4 6 20 4 4 5 1;5 5 24 2 3 4 1;5 6 28 2 2 2 1;5 12 12 2 3 1 5>0,0,3*3;5 9 22 2 2 1 5;5 23 3 2 2 1 5>0,0,3*2;5 17 9 2 2 1 5;+o2 9 11 2 2 2 4m",
        "Elephant|Elephant on wheels|Слоник на колёсиках|10 20 8d9096 b5342e e9c03f|1 3 5 8 1 13 w;x0 0 5 1 5 5 4m;x0 0 13 1 5 5 4m;2 4 6 2 4 3 1m;2 4 14 2 4 3 1m;o1 7 5 8 8 13 1;o1 9 0 8 8 7 1;0 10 3 1 6 4 2m;-1 11 4 1 4 3 em;4 6 -1 2 6 2 1;4 5 -3 2 2 3 1;3 9 -1 1 1 2 hm;2 13 1 1 1 1 km;1 14 9 8 1 6 4;0 10 10 1 4 4 4m;0 9 10 1 1 4 5m;2 15 10 6 2 4 5;3 17 11 4 1 2 4;4 8 18 1 3 1 1;+5 3 2 1 1 3 h;+5 2 -1 1 1 3 h;+4 2 -2 3 1 1 r",
        "MarbleRun|Marble run|Горка для шариков|20 10 c99a62 2f62a8 b5342e|0 0 0 20 1 10 1;0 1 3 2 26 4 1m;l2 22 3 14 18 3 4>0,0,1*4;l17 16 3 5 12 3 5>0,0,1*4;l2 10 3 14 6 3 e>0,0,1*4;l17 4 3 5 2 3 y>0,0,1*4;l2 23 2 14 19 2 9;l17 17 2 5 13 2 7;l2 11 2 14 7 2 E;2 0 0 1 2 10 3;u0 26 1 7 4 7 r;2 24 3 3 2 4 1;+5 23 4 2 2 2 y;+12 15 4 2 2 2 e;+6 9 4 2 2 2 r;+4 1 7 2 2 2 v;+10 1 1 2 2 2 o",
        "Arcade|Arcade machine|Игровой автомат|14 18 2f62a8 e9c03f 26262a|1 0 2 12 10 16 5;0 0 1 1 13 17 1m;0 13 7 1 11 11 1m;0 24 3 1 5 15 1m;1 10 0 12 2 9 4;1 12 8 12 12 2 k;!2 13 7 1 0 ..e....e../...e..e.../..eeeeee../.ee.ee.ee./eeeeeeeeee/e.eeeeee.e/e.e....e.e/...ee.ee../........../r...h....y;1 24 4 12 5 14 1;1 24 3 12 5 1 8;2 25 2 10 3 1 h;!3 25 1 1 0 r.y.e.b./rry.eeb./r.y.e.bb;1 12 10 12 12 8 1;4 12 3 1 2 1 h;4 14 3 1 1 1 r;7 12 3 1 1 1 r;9 12 3 1 1 1 y;8 12 5 1 1 1 e;5 3 1 4 4 1 g;6 5 0 1 1 1 y;1 1 1 12 1 1 r",
        "Pinball|Pinball machine|Пинбол|14 30 b5342e 2f62a8 c3c6ca|1 0 2 2 9 2 5q;0 9 1 14 5 28 1;1 13 2 12 1 22 4;0 14 1 1 1 23 5m;0 14 1 14 1 1 5;+i3 14 13 3 2 3 r;+i8 14 15 3 2 3 y;+i5 14 19 3 2 3 e;4 14 5 2 1 1 rm;2 14 8 1 1 3 ym;+6 14 8 1 1 1 h;0 14 23 14 15 6 1;1 16 22 12 11 1 k;!1 17 21 1 0 ..y......y../.yyy.rr.yyy./..y.rrrr.y../....rhhr..../....rrrr..../..bb.rr.bb../.bbbb..bbbb./..bb....bb../h.h.h.h.h.h.;+2 11 -1 1 1 2 5;0 11 6 1 1 1 ym;4 10 0 6 3 1 5",
        "Crib|Baby cot|Детская кроватка|20 36 f2efe8 7fb2d0 e9c03f|0 0 0 2 20 2 1q;0 17 2 1 1 32 1m;0 6 2 1 1 32 1m;0 7 3 1 10 1 1m>0,0,3*11;2 6 0 16 15 1 1k;4 21 0 12 1 1 1k;!7 11 -1 1 0 .p..p./pppppp/pppppp/.pppp./..pp..;1 6 1 18 3 34 1;1 9 13 18 1 22 4;1 9 13 18 1 1 h;5 9 27 10 2 6 h;1 9 11 18 1 2 h;+o4 9 3 5 5 5 w;+4 13 4 1 2 1 w;+8 13 4 1 2 1 w;+9 20 34 1 18 1 5;+9 37 18 1 1 16 5;+9 32 18 1 5 1 h;+7 31 17 5 1 3 h;+7 28 17 1 3 1 h;+11 28 19 1 3 1 h;+o6 26 16 3 3 3 y;+o10 26 18 3 3 3 p",
        "Cradle|Cradle|Колыбель|18 26 9a6a3f f2efe8 e59aa8|!1 0 4 2 0 1..............1/11............11/.1111......1111./...1111111111...;!1 0 20 2 0 1..............1/11............11/.1111......1111./...1111111111...;2 4 2 14 9 22 1;3 6 3 12 8 20 0;2 10 1 14 1 1 3;3 5 3 12 3 20 h;3 8 3 12 1 13 4;3 9 14 12 1 1 5;5 8 17 8 2 5 h;z1 9 14 16 14 10 1;z3 9 13 12 12 9 0;3 5 14 12 5 9 h;5 9 17 8 2 5 h;+o7 9 16 4 4 4 f;+7 9 9 4 2 7 5;+!6 6 1 1 0 .5.5./55555/.555./..5..",
        "Pram|Baby carriage|Детская коляска|16 32 24365f f2efe8 c3c6ca|e0 0 3 1 7 7 5m;e0 0 18 1 9 9 5m;0 1 6 1 5 1 5m;0 3 4 1 1 5 5m;0 1 22 1 7 1 5m;0 4 19 1 1 7 5m;1 4 6 14 1 1 5;1 4 22 14 1 1 5;l2 4 6 2 9 13 5m;l2 4 22 2 9 13 5m;2 8 4 12 7 20 1;3 10 5 10 7 18 0;2 14 4 12 1 20 4;3 12 5 10 1 17 4;x2 12 14 12 12 13 1;x3 12 13 10 10 11 0;3 12 5 10 1 17 4;2 8 4 12 5 20 1;1 14 8 1 1 12 5m;3 13 5 10 2 9 9;+o6 13 15 4 4 4 f;l1 13 23 1 19 29 5m;1 19 29 14 1 1 k",
        "Teepee|Play tent|Вигвам|26 26 e6d7b4 b5342e 9a6a3f|n0 0 0 26 13 26 1;n5 13 5 16 9 16 1;c8 22 8 10 6 10 1;n2 0 2 22 12 22 0;i8 0 8 10 14 10 0;8 0 -1 10 12 8 0;9 12 1 8 2 6 0;10 14 2 6 2 5 0;f1 4 1 24 1 24 4;f2 7 2 22 1 22 5;7 0 -1 1 9 7 4m;8 9 1 1 4 4 4m;l10 24 10 17 33 17 5;l16 24 10 9 33 17 5;l10 24 16 17 33 9 5;l16 24 16 9 33 9 5;3 0 3 20 1 20 b;+4 1 9 7 3 5 y;+15 1 10 6 3 6 p",
        "RubberDuck|Rubber duck|Резиновая уточка|12 16 e9c03f db7a2b 26262a|o0 0 3 12 9 12 1;4 6 13 4 3 3 1;o2 7 0 8 8 8 1;4 10 -3 4 1 4 4;3 9 -2 6 1 3 4;3 12 0 1 1 1 5m;-1 3 6 1 4 6 3m;-1 4 5 1 2 8 3m" };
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
    static readonly string[] Floors = { "None|None|Нет", "Board|Board|Доска", "Round|Round plinth|Круглая подставка", "Plinth|Stone plinth|Каменный постамент", "Grass|Grass|Трава", "Rug|Rug|Коврик", "Tiles|Tiles|Плитка" };
    static int Hex(string s) => int.Parse(s, System.Globalization.NumberStyles.HexNumber);
    static double Num(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
    static double WideOf(string line) => Num(line.Split('|')[3].Split(' ')[0]);
    static double DeepOf(string line) => Num(line.Split('|')[3].Split(' ')[1]);
    /// <summary>Puts one thing in the middle of the hand; a colour below zero leaves the thing its own.</summary>
    static void Lay(Hand h, string line, int main = -1, int second = -1, int metal = -1)
    {
        var f = line.Split('|'); var q = f[3].Split(' ');
        h.Set3('1', '2', '3', main < 0 ? Hex(q[2]) : main).Set3('4', '9', '8', second < 0 ? Hex(q[3]) : second).Set3('5', '7', '6', metal < 0 ? Hex(q[4]) : metal);
        h.Draw(Num(q[0]), Num(q[1]), f[4]);
    }
    static int PaintOf(Args a, string id) => a[id] == 0 ? -1 : PaintRgb[a[id] - 1];
    static ShapeParameter[] Common(string[] kinds, string en, string ru, int floor, params ShapeParameter[] more)
    {
        var o = new List<ShapeParameter> { Menu("kind", en, ru, kinds), Slider("size", "Size, % (100: as in life)", "Размер, % (100: как в жизни)", 100, 25, 600), Slider("count", "How many in a row", "Сколько в ряд", 1, 1, 8), Slider("gap", "Gap between them, voxels", "Промежуток между ними, вокс.", 4, 0, 48),
            Menu("main", "Main colour", "Главный цвет", Paints), Menu("second", "Second colour", "Второй цвет", Paints), Menu("metal", "Metal and trim", "Металл и отделка", Paints) };
        o.AddRange(more); o.Add(Menu("floor", "Stands on", "Стоит на", Floors, floor)); o.Add(Check("loose", "Small things around", "Мелочи вокруг", true)); o.Add(Slider("seed", "Variant", "Вариант", 1, 1, 99)); return o.ToArray();
    }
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
    /// <summary>The chosen thing, once or several in a row, on the chosen floor.</summary>
    static GeneratedShape Show(Dictionary<string, object> p, ShapeParameter[] all, string[] list, Action<Hand, Args, int> after = null)
    {
        var a = new Args(p, all); var g = new Pen(); string line = list[a["kind"]]; int n = a["count"], kind = a["floor"]; double u = a["size"] / 100.0, w = WideOf(line), d = DeepOf(line), gap = a["gap"] / u;
        var h = new Hand(g, u) { bare = !a.On("loose") }; if (kind > 0) Ground(h, kind, Floor((w + gap) * n - gap + 0.5) + (kind == 5 ? 12 : 4), d + (kind == 5 ? 10 : 4));
        for (int i = 0; i < n; i++) { h.seed = a["seed"] + i * 7; var q = h.At((i - (n - 1) / 2.0) * -(w + gap), 0, 0); Lay(q, line, PaintOf(a, "main"), PaintOf(a, "second"), PaintOf(a, "metal")); after?.Invoke(q, a, i); }
        Join(g.S, Max(1, (int)Ceiling(u))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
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
