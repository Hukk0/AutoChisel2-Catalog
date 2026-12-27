using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class MiniHousesGenerator : IShapeGenerator
{
    public string Name => "MiniHouses";
    public string DisplayName => Lang.L("Little houses", "Домики");
    public string Description => Lang.L(
        "Little houses: birdhouses and feeders, doghouse, cat tree, gingerbread, mushroom, teapot, pumpkin, boot and snail houses, lighthouse, hut on chicken legs, igloo, yurt, tree house, beehives, chicken coop, canal house, log cabin, church, chalet, barn, greenhouse, tent, fairy door.",
        "Маленькие домики: скворечники и кормушки, собачья будка, когтеточка, пряничный, мухомор, чайник, тыква, башмак и улитка, маяк, избушка на курьих ножках, иглу, юрта, домик на дереве, ульи, курятник, дом у канала, изба, церквушка, шале, амбар, теплица, палатка, дверца для феи.");

    public ShapeParameter[] Parameters => Common(MiniThings, "House", "Домик", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, MiniThings);

    static readonly string[] MiniThings = {
        "Birdhouse|Birdhouse|Скворечник|16 16 9a6a3f b5342e 5c9440|2 0 3 12 11 10 1;j2 11 3 12 6 10 1;l0 10 1 7 17 1 4>0,0,1*14;l0 11 1 7 18 1 4>0,0,1*14;l15 10 1 8 17 1 4>0,0,1*14;l15 11 1 8 18 1 4>0,0,1*14;z6 6 2 4 4 2 k;7 4 0 2 1 3 w;2 0 2 12 1 12 3;2 5 3 12 1 10 3;+o6 7 1 4 3 4 y;+7 8 0 2 1 1 o;+6 9 1 1 1 1 k;+9 9 1 1 1 1 k",
        "OnPost|Birdhouse on a post|Скворечник на столбе|18 18 7fb2d0 f2efe8 9a6a3f|3 0 3 12 1 12 e;8 0 8 2 20 2 5;l8 14 8 4 19 8 5;l9 14 8 13 19 8 5;3 20 3 12 1 12 4;4 21 4 10 10 10 1;j4 31 4 10 5 10 1;l2 30 2 8 36 2 r>0,0,1*14;l2 31 2 8 37 2 r>0,0,1*14;l15 30 2 9 36 2 r>0,0,1*14;l15 31 2 9 37 2 r>0,0,1*14;z7 25 3 4 4 1 k;8 23 1 2 1 3 5;4 21 3 1 10 1 4m;+8 24 0 2 2 3 r;+8 26 -0 2 1 2 r;+8 25 -1 2 1 1 y;+4 1 4 2 2 2 p;+12 1 11 2 3 1 E;+5 1 12 1 2 1 y",
        "Feeder|Bird table|Кормушка для птиц|20 20 9a6a3f 6a452b e6d7b4|5 0 9 10 1 2 1;9 0 5 2 1 10 1;9 1 9 2 14 2 1;l9 6 9 6 14 9 4;l10 6 9 13 14 9 4;2 14 2 16 1 16 1;2 15 2 16 1 1 4k;2 15 2 1 1 16 4m;3 15 3 14 1 14 5;3 15 3 1 9 1 1q;a0 23 0 20 8 20 4;a1 24 1 18 6 18 0;1 23 1 18 1 18 1;a0 24 0 20 8 20 4;+o5 16 5 4 4 5 r;+5 17 4 1 1 1 y;+6 17 10 1 1 3 K;+o12 16 9 4 4 5 b;+15 18 11 1 1 1 y;+10 15 14 2 1 2 F",
        "Doghouse|Doghouse|Собачья будка|20 24 b5342e f2efe8 9a6a3f|1 0 4 18 1 19 5;2 1 5 16 11 17 1;j2 12 5 16 8 17 1;2 4 5 16 1 17 3;2 8 5 16 1 17 3;l0 11 3 9 20 3 4>0,0,1*20;l0 12 3 9 21 3 4>0,0,1*20;l19 11 3 10 20 3 4>0,0,1*20;l19 12 3 10 21 3 4>0,0,1*20;5 1 5 10 7 14 0;z5 3 5 10 10 14 0;5 1 18 10 10 1 k;!7 14 4 1 0 .w..w./wwwwww/.w..w.;+6 1 1 3 2 5 l;+11 1 1 3 2 5 l;+o6 3 3 8 6 6 l;+7 4 1 6 3 3 h;+9 6 0 2 1 1 k;+7 7 3 1 1 1 km;+5 5 5 2 4 2 N;+13 5 5 2 4 2 N;+i17 0 0 5 2 5 b;+18 1 1 3 1 3 O",
        "CatTree|Cat tree|Домик-когтеточка|24 20 e6d7b4 c99a62 7fb2d0|0 0 0 24 2 20 1;3 2 7 12 10 12 1;3 12 7 12 1 12 3;z6 3 6 6 7 8 k;i17 2 3 4 28 4 2;i17 3 3 4 1 4 3>0,2,0*13;13 30 0 11 1 11 1;13 31 0 11 2 11 5;14 32 1 9 1 9 0;i5 13 11 4 14 4 2;i5 14 11 4 1 4 3>0,2,0*6;1 27 8 12 1 11 1;1 28 8 12 1 1 5;1 28 18 12 1 1 5;1 28 8 1 1 11 5;12 28 8 1 1 11 5;+o4 28 10 7 5 7 o;+o5 31 8 5 5 5 o;+5 35 9 1 2 1 o;+9 35 9 1 2 1 o;+6 33 7 1 1 1 e;+8 33 7 1 1 1 e;+14 22 1 1 8 1 g;+13 20 0 3 3 3 r;+l11 29 15 14 24 17 o",
        "Gingerbread|Gingerbread house|Пряничный домик|26 24 b06a3a f2efe8 b5342e|0 0 0 26 1 24 h;4 1 4 18 12 16 1;j4 13 4 18 9 16 1;l1 11 2 12 22 2 1>0,0,1*20;l1 12 2 12 23 2 h>0,0,1*20;l24 11 2 13 22 2 1>0,0,1*20;l24 12 2 13 23 2 h>0,0,1*20;4 1 4 1 12 1 4q;10 1 3 6 8 1 N;11 1 3 4 7 1 r;12 5 2 1 1 1 y;z10 7 3 6 4 1 4;6 6 3 3 4 1 z;17 6 3 3 4 1 z;5 5 3 5 1 1 4;16 5 3 5 1 1 4;!11 15 3 1 0 .55./5555/.55.;4 11 3 1 1 1 5>3,0,0*7;+1 14 5 1 1 2 e>3,3,0*3;+22 14 5 1 1 2 y>-3,3,0*3;+1 14 12 1 1 2 v>3,3,0*3;+22 14 12 1 1 2 e>-3,3,0*3;+2 1 1 1 7 1 5;+2 8 1 2 1 1 5;+22 1 1 1 7 1 5;+21 8 1 2 1 1 5;+3 1 1 2 2 2 e;+20 1 1 2 2 2 o;18 17 14 3 8 3 1;17 24 13 5 1 5 4;8 1 0 10 0 4 w",
        "Mushroom|Mushroom house|Домик-мухомор|26 26 b5342e f2efe8 9a6a3f|i2 0 2 22 1 22 e;u6 1 6 14 14 14 4;i5 1 5 16 5 16 4;d0 13 0 26 13 26 1;i2 12 2 22 1 22 9;10 1 4 6 9 2 5;z10 7 4 6 5 2 5;11 1 3 4 8 1 3;14 4 2 1 1 1 y;18 6 5 3 3 1 z;4 16 1 3 3 1 4;12 18 1 3 2 1 4;20 15 3 2 3 1 4;8 23 3 3 1 3 4;15 24 9 3 1 3 4;0 15 11 1 3 3 4;25 16 13 1 3 3 4;3 21 7 2 1 3 4;+20 20 14 3 6 3 g;+19 26 13 5 1 5 g;+11 1 0 4 0 3 g;+6 1 5 1 2 1 r;+6 3 5 1 1 1 y;+21 1 5 2 2 2 E;+22 1 18 3 3 3 E",
        "Tower|Little tower house|Домик-башенка|18 20 e6d7b4 2f62a8 9a6a3f|i0 0 1 18 1 18 e;i3 1 4 12 20 12 1;i2 1 3 14 3 14 g;i2 14 3 14 1 14 5;7 1 2 4 8 2 5;8 2 1 2 6 1 3;c1 21 2 16 14 16 4;i1 20 2 16 1 16 5;8 34 9 2 3 2 y;8 16 3 2 3 1 k;7 15 3 4 1 1 5;3 10 5 1 3 1 k;14 8 8 1 3 2 k;+6 1 0 6 0 2 g;13 23 4 3 6 3 g;13 29 4 3 1 3 r;+3 1 1 2 2 2 E;+13 1 1 2 2 2 E;+13 3 1 1 1 1 r;+4 5 4 2 5 1 e;+5 10 4 1 3 1 e",
        "Lighthouse|Lighthouse|Маяк|26 26 f2efe8 b5342e 484a50|o0 -4 0 26 9 26 g;0 -4 0 26 4 26 0;i4 3 4 18 2 18 S;n6 5 6 14 9 14 1;n7 14 7 12 8 12 4;i8 22 8 10 6 10 1;i8 28 8 10 5 10 4;i6 33 6 14 1 14 5;f6 35 6 14 1 14 5;6 34 12 1 1 2 5m;12 34 6 2 1 1 5k;8 34 8 1 1 1 5q;i9 34 9 8 6 8 C;10 34 10 6 5 6 y;9 34 12 1 6 2 5m;12 34 9 2 6 1 5k;d8 40 8 10 5 10 4;12 45 12 2 3 2 5;11 5 5 4 6 2 w;12 16 6 2 3 1 k;12 24 7 2 3 1 k;+18 4 7 6 6 7 1;+j17 10 6 8 4 9 4;+20 4 6 2 4 1 w;+22 7 6 1 2 1 C;+2 2 3 3 2 3 S;+6 3 1 2 1 2 h",
        "ChickenLegs|Hut on chicken legs|Избушка на курьих ножках|28 28 7a5232 c99a62 b5342e|3 0 6 2 1 5 y;8 0 6 2 1 5 y;5 0 4 3 1 7 y;5 1 9 3 9 3 y;20 0 6 2 1 5 y;24 0 6 2 1 5 y;21 0 4 3 1 7 y;21 1 9 3 9 3 y;5 8 8 3 4 6 o;21 8 8 3 4 6 o;3 11 4 22 2 20 4;4 13 5 20 11 18 1;4 14 5 20 1 18 3>0,2,0*5;3 13 4 2 11 2 4q;j4 24 5 20 10 18 1;l1 22 3 13 34 3 e>0,0,1*22;l1 23 3 13 35 3 E>0,0,1*22;l26 22 3 14 34 3 e>0,0,1*22;l26 23 3 14 35 3 E>0,0,1*22;12 13 4 5 8 1 4;13 13 3 3 7 1 N;6 16 4 4 4 1 z;5 15 4 6 6 1 5;6 16 3 4 4 1 z;8 16 2 0 4 1 5;19 16 4 4 4 1 z;18 15 3 6 1 1 5;18 20 3 6 1 1 5;12 26 4 4 4 1 z;11 25 4 6 1 1 5;11 30 4 6 1 1 5;12 34 2 4 3 2 5;13 36 1 2 2 2 5;+20 29 14 4 8 4 g;+19 37 13 6 1 6 k;l14 12 2 14 0 -4 w;l17 12 2 17 0 -4 w;14 3 -2 3 1 1 w>0,3,1*4",
        "Igloo|Igloo|Иглу|28 32 f2efe8 c9e2ea 7fb2d0|i0 0 4 28 1 28 1;d2 0 6 24 15 24 4;f2 3 6 24 1 24 1;f3 7 7 22 1 22 1;f5 11 9 18 1 18 1;d4 1 8 20 12 20 0;z8 0 0 12 10 9 4;8 0 0 12 5 9 4;z10 1 0 8 7 12 0;10 1 0 8 4 14 0;10 0 0 8 1 14 1;14 1 12 1 14 1 0;+x12 1 16 4 2 2 w;+12 2 16 3 3 2 Z;+2 1 3 4 4 4 1;+3 4 4 2 2 2 1;+22 0 1 1 9 1 w;+23 0 2 1 8 1 w;+21 8 1 4 1 2 w;8 5 0 1 1 9 1m;12 9 0 4 1 9 1",
        "Yurt|Yurt|Юрта|30 30 f2efe8 b5342e cf9f35|i0 0 0 30 1 30 e;i2 1 2 26 9 26 1;f2 8 2 26 2 26 4;f2 3 2 26 1 26 4;d2 10 2 26 7 26 1;f3 12 3 24 1 24 5;f6 15 6 18 1 18 4;i11 16 11 8 2 8 5;i12 17 12 6 1 6 k;11 1 1 8 10 3 5;12 1 0 3 9 1 4;15 1 0 3 9 1 4;13 4 -1 1 3 1 5;16 4 -1 1 3 1 5;l15 17 6 15 1 0 0;4 5 7 1 1 1 5m;+14 18 14 2 6 2 g;+12 1 -2 6 0 2 r;+23 1 0 3 3 3 w;+24 4 1 1 2 1 g;+5 1 1 3 2 3 k",
        "TreeHouse|Tree house|Домик на дереве|36 34 9a6a3f 5c9440 b5342e|i4 0 3 28 1 28 e;i12 0 12 12 3 12 N;i14 2 14 8 34 8 N;l17 14 17 6 20 14 N;l18 14 18 30 20 16 N;l17 15 18 7 20 28 N;5 20 5 26 2 26 1;5 22 5 26 3 1 w;5 22 5 1 3 26 wm;5 24 5 26 1 1 3;8 22 9 18 12 16 1;8 24 9 18 1 16 3>0,3,0*4;a6 34 7 24 9 20 5;a6 33 7 24 8 20 0;8 22 9 18 13 16 1;a6 34 7 24 9 20 5;10 23 8 5 9 1 W;11 26 7 1 1 1 y;18 26 8 5 5 1 z;17 25 8 7 1 1 h;20 26 7 1 5 1 h;12 0 4 1 22 1 w;17 0 4 1 22 1 w;13 2 4 4 1 1 w>0,3,0*7;o2 40 14 16 12 16 4;o18 38 12 16 13 16 9;o9 42 6 16 12 14 e;o12 36 20 16 14 12 8;+30 10 4 1 12 1 h;+28 9 3 5 1 3 r;+i4 1 26 5 3 5 E;+29 1 24 2 1 2 r",
        "Teapot|Teapot house|Домик-чайник|32 22 7fb2d0 f2efe8 b5342e|i8 0 2 16 1 18 e;o6 0 1 20 18 20 1;i10 16 5 12 2 12 5;d10 18 5 12 4 12 5;14 22 9 4 3 4 5;l7 6 10 1 15 10 1;l7 7 10 1 16 10 1;l7 6 11 1 15 11 1;l7 7 11 1 16 11 1;l7 8 10 1 17 10 1;l7 8 11 1 17 11 1;r24 6 10 8 9 2 5;13 0 0 6 8 3 4;z13 5 0 6 5 3 4;14 1 -1 4 7 1 w;17 4 -2 1 1 1 y;9 8 1 3 3 2 z;20 8 1 3 3 2 z;8 7 1 5 1 1 4;19 7 1 5 1 1 4;!14 12 0 1 0 .r../rrr./.r..;+9 1 0 2 2 2 E;+21 1 0 2 2 2 E;+9 3 0 1 1 1 y;+22 3 0 1 1 1 p;0 17 10 3 1 2 5",
        "Pumpkin|Pumpkin house|Домик-тыква|24 24 db7a2b b85e1c 5c9440|i0 0 0 24 1 24 e;o1 1 5 12 17 14 1;o11 1 5 12 17 14 1;o5 1 1 14 17 12 1;o5 1 11 14 17 12 4;o3 1 3 9 17 9 4;o12 1 3 9 17 9 4;11 17 10 3 4 3 5;12 20 9 3 2 3 5;9 1 0 6 8 4 N;z9 6 0 6 5 4 N;10 1 -1 4 7 1 w;13 4 -2 1 1 1 y;5 9 1 3 3 2 z;16 9 1 3 3 2 z;11 12 0 2 2 2 z;l11 18 9 5 17 4 5;4 15 3 3 1 3 5;l12 19 14 20 15 17 5;+16 12 15 2 9 2 g;+15 21 14 4 1 4 k;+2 1 2 3 3 3 o;+3 4 3 1 1 1 5;+19 1 1 2 1 2 k",
        "Boot|Boot house|Домик-башмак|20 32 9a6a3f b5342e cf9f35|0 0 0 20 2 30 3;1 2 1 18 5 28 1;x1 3 0 18 8 12 1;2 7 14 16 16 15 1;1 21 13 18 3 17 4;4 14 13 12 1 1 5>0,3,0*3;5 9 11 10 2 4 1;9 8 10 2 13 4 3;7 2 0 6 0 0 0;6 2 28 8 9 3 5;7 2 30 6 8 1 W;11 5 31 1 1 1 y;1 9 18 1 4 4 zm;1 8 17 1 1 6 5m;a1 24 12 18 9 19 b;a2 23 13 16 8 17 0;2 23 14 16 1 15 4;13 27 24 4 9 4 g;12 36 23 6 1 6 k;4 5 -0 2 2 2 5;14 5 0 2 2 2 5;+3 0 32 14 1 1 e",
        "Beehive|Beehive|Улей|18 18 7fb2d0 f2efe8 e9c03f|2 0 3 2 3 2 wq;1 3 2 16 1 15 w;2 4 3 14 7 12 1;2 11 3 14 6 12 4;1 10 2 16 1 14 3;1 17 2 16 1 14 w;0 18 1 18 2 16 g;5 5 2 8 1 1 k;4 4 0 10 1 3 w;7 13 2 4 1 1 5;+3 6 -1 1 1 1 y;+2 6 -1 1 1 1 k;+12 9 0 1 1 1 y;+13 9 0 1 1 1 k;+14 14 0 1 1 1 y;+-1 11 5 1 1 1 y;0 0 0 18 1 18 e;+15 1 1 1 3 1 e;+15 4 1 1 1 1 p;+1 1 1 1 2 1 e;+1 3 1 1 1 1 y",
        "Skep|Straw beehive|Соломенный улей|18 18 d9b84a b8922e 9a6a3f|i1 0 1 16 1 16 5;2 1 2 2 3 2 5q;i0 4 0 18 1 18 5;i2 5 2 14 2 14 1;i1 7 1 16 2 16 4;i1 9 1 16 2 16 1;i1 11 1 16 2 16 4;i2 13 2 14 2 14 1;i3 15 3 12 1 12 4;i4 16 4 10 1 10 1;i6 17 6 6 1 6 4;7 18 7 4 1 4 1;z7 7 0 4 4 2 k;+3 12 -1 1 1 1 y;+2 12 -1 1 1 1 k;+13 15 0 1 1 1 y;+14 15 0 1 1 1 k;+9 5 0 1 1 1 y;+15 5 3 3 5 3 Y;+15 10 3 3 1 3 b",
        "Coop|Chicken coop|Курятник|34 24 b5342e f2efe8 9a6a3f|0 0 0 34 1 24 e;18 1 6 2 4 2 5;30 1 6 2 4 2 5;18 1 20 2 4 2 5;30 1 20 2 4 2 5;17 5 5 16 12 18 1;j17 17 5 16 7 18 1;17 5 5 1 12 1 4;32 5 5 1 12 1 4;l15 16 3 25 25 3 K>0,0,1*22;l15 17 3 25 26 3 K>0,0,1*22;l34 16 3 25 25 3 K>0,0,1*22;l34 17 3 25 26 3 K>0,0,1*22;22 6 4 6 8 1 k;21 5 4 8 1 1 4;21 14 4 8 1 1 4;l23 5 4 23 1 -1 5>1,0,0*4;23 18 4 4 3 1 k;1 1 4 1 12 1 5;1 1 21 1 12 1 5;9 1 4 1 12 1 5;9 1 21 1 12 1 5;1 12 4 17 1 1 5;1 12 21 17 1 1 5;1 12 4 1 1 18 5;1 2 4 16 1 1 G>0,3,0*4;1 2 4 1 1 18 G>0,3,0*4;3 1 4 1 12 1 G>3,0,0*5;+o6 1 10 5 5 6 h;+6 5 8 3 3 3 h;+7 6 7 1 1 1 y;+7 8 9 1 1 2 r;+7 4 15 1 4 1 h;+12 1 0 2 3 3 y;+25 8 3 2 3 2 N;+25 10 2 1 1 1 y;+25 11 3 1 1 1 r",
        "Hutch|Rabbit hutch|Кроличья клетка|30 16 9a6a3f f2efe8 5c9440|1 0 2 2 22 2 3q;1 6 1 28 1 14 1;1 20 1 28 1 14 1;s0 21 -1 30 4 17 5;0 21 -1 30 1 17 5;1 7 14 28 13 1 3;1 7 1 1 13 14 1m;18 7 1 1 13 14 1;19 7 1 10 13 1 1;20 8 0 8 11 1 3;21 13 -1 1 2 1 k;2 7 1 1 13 1 G>3,0,0*6;1 10 1 17 1 1 G>0,4,0*3;1 7 1 28 1 13 y;+o5 8 5 7 6 8 h;+o6 10 3 5 5 5 h;+7 14 5 1 4 1 h;+9 14 5 1 4 1 h;+7 12 2 1 1 1 k;+9 12 2 1 1 1 k;+13 8 4 2 2 4 o;+15 8 4 1 1 1 5;+3 1 3 10 4 8 y;+18 1 3 8 5 8 w",
        "Canal|Canal house|Дом у канала|18 18 7d3f2a f2efe8 35602f|0 0 0 18 1 18 g;1 1 2 16 30 15 1;1 1 1 16 9 1 3;1 10 1 16 1 1 4;4 31 2 10 3 15 1;5 34 2 8 3 15 1;6 37 2 6 2 15 1;1 31 1 3 1 2 4m;4 34 1 1 1 2 4m;5 37 1 1 1 2 4m;6 39 1 6 1 2 4;8 38 -1 2 1 3 w;10 1 0 5 8 1 5;12 2 -1 1 6 1 y;11 9 0 4 1 1 C;3 3 0 5 6 1 4;4 4 0 3 4 1 C;3 13 1 3 5 1 4>5,0,0*3;4 13 0 1 5 1 C>5,0,0*3;3 21 1 3 5 1 4>5,0,0*3;4 21 0 1 5 1 C>5,0,0*3;8 29 1 3 5 1 4;9 29 0 1 5 1 C;2 13 1 1 5 1 5>5,0,0*3;6 13 1 1 5 1 5>5,0,0*3;10 0 -1 5 1 2 g;+3 1 -0 5 2 1 w;+3 3 -1 5 1 1 r;s2 31 15 14 6 0 0",
        "Izba|Log cabin with carved windows|Изба с наличниками|34 32 9a6a3f f2efe8 2f62a8|1 0 1 32 1 30 e;3 1 5 28 14 24 1;3 2 5 28 1 24 3>0,2,0*7;2 1 4 3 14 3 1q;j3 15 5 28 14 24 1;l0 13 2 16 29 2 5>0,0,1*29;l0 14 2 16 30 2 6>0,0,1*29;l33 13 2 17 29 2 5>0,0,1*29;l33 14 2 17 30 2 6>0,0,1*29;l1 13 1 16 28 1 4;l32 13 1 17 28 1 4;16 24 1 2 6 1 4;6 5 4 5 6 1 C;5 4 3 7 1 1 4;5 11 3 7 2 1 4;5 5 3 1 6 1 5;11 5 3 1 6 1 5;8 5 3 1 6 1 4;15 5 4 5 6 1 C;14 4 3 7 1 1 4;14 11 3 7 2 1 4;14 5 3 1 6 1 5;20 5 3 1 6 1 5;17 5 3 1 6 1 4;23 1 4 6 10 1 5;24 1 3 4 9 1 W;27 5 2 1 1 1 y;22 1 0 8 1 4 l;15 18 4 5 5 1 C;14 17 3 7 1 1 4;14 23 3 7 1 1 4;14 18 3 1 5 1 5;20 18 3 1 5 1 5;+21 25 18 5 9 5 h;+20 33 17 7 1 7 r;+3 1 1 6 1 2 E;+3 2 1 1 2 1 r>2,0,0*3",
        "Chapel|Little church|Церквушка|22 38 f2efe8 2f62a8 cf9f35|0 0 0 22 1 38 e;3 1 12 16 16 22 1;i6 1 30 10 14 7 1;j2 17 11 18 8 24 4;5 1 2 12 28 12 1;4 28 1 14 1 14 9;4 14 1 14 1 14 9;c4 29 1 14 12 14 4;o8 38 5 6 7 6 5;10 44 7 2 6 2 5;8 47 7 6 1 2 5;8 1 1 6 9 1 w;z8 7 1 6 5 1 w;10 1 0 2 9 1 W;9 19 1 4 6 1 k;9 20 1 4 1 1 0;10 20 3 2 4 2 5;9 19 0 1 7 1 9;12 19 0 1 7 1 9;2 5 15 1 7 3 Cm>0,0,7*3;2 4 14 1 1 5 9m>0,0,7*3;o9 26 20 4 5 4 5;10 24 21 2 3 2 1;10 30 21 2 4 2 5;+7 1 -1 8 0 2 g;+1 1 5 3 5 3 E;+18 1 5 3 5 3 E",
        "Chalet|Alpine chalet|Альпийское шале|36 32 9a6a3f f2efe8 b5342e|0 0 0 36 1 32 h;4 1 6 28 9 22 4;3 9 5 30 2 24 3;4 11 6 28 8 22 1;j4 19 6 28 9 22 1;l0 16 2 17 26 2 K>0,0,1*28;l0 17 2 17 27 2 h>0,0,1*28;l35 16 2 18 26 2 K>0,0,1*28;l35 17 2 18 27 2 h>0,0,1*28;3 11 3 30 1 3 w;3 12 3 30 3 1 w;3 14 3 30 1 1 3;4 12 3 1 2 1 0>2,0,0*14;14 1 5 7 8 1 W;15 1 4 5 7 1 w;6 3 5 5 4 1 C;5 3 5 1 4 1 r;11 3 5 1 4 1 r;25 3 5 5 4 1 C;24 3 5 1 4 1 r;30 3 5 1 4 1 r;8 12 5 5 5 1 z;23 12 5 5 5 1 z;15 12 5 6 6 1 W;15 21 5 6 3 1 z;+4 15 2 2 1 1 r>4,0,0*8;+5 15 2 2 1 1 e>4,0,0*7;24 22 16 5 9 5 g;23 31 15 7 1 7 h;+2 1 1 4 6 4 E;+3 7 2 2 3 2 E;+30 1 2 4 2 3 w",
        "Barn|Barn|Амбар|32 36 b5342e f2efe8 484a50|0 0 0 32 1 36 e;3 1 5 26 12 28 1;3 3 5 26 1 28 2>0,3,0*4;3 1 4 1 12 1 4m;j3 13 5 26 6 28 0;l1 12 3 7 20 3 5>0,0,1*32;l1 13 3 7 21 3 5>0,0,1*32;l30 12 3 24 20 3 5>0,0,1*32;l30 13 3 24 21 3 5>0,0,1*32;l7 20 3 16 25 3 5>0,0,1*32;l24 20 3 15 25 3 5>0,0,1*32;l7 21 3 16 26 3 7>0,0,1*32;l24 21 3 15 26 3 7>0,0,1*32;4 13 5 24 4 28 1;6 17 5 20 3 28 1;8 20 5 16 2 28 1;11 22 5 10 2 28 1;10 1 4 12 11 1 4;11 1 3 10 10 1 1;l11 1 2 20 10 2 4;l20 1 2 11 10 2 4;15 1 2 2 10 1 4;13 15 4 6 6 1 4;14 16 3 4 4 1 k;+14 16 2 4 2 2 y;+4 1 0 6 4 4 y;+24 1 1 5 3 3 w;16 26 18 1 6 1 5;14 30 18 4 2 1 y",
        "Greenhouse|Little greenhouse|Тепличка|26 32 f2efe8 a9d3df 5c9440|0 0 0 26 1 32 n;2 1 3 22 4 26 w;3 1 4 20 4 24 n;2 5 3 22 9 1 4k;2 5 3 1 9 26 4m;j2 14 3 22 8 1 4;j2 14 28 22 8 1 4;l1 13 3 12 22 3 4>0,0,1*26;l24 13 3 13 22 3 4>0,0,1*26;2 5 3 1 9 1 1q;2 5 9 1 9 1 1m>0,0,6*3;l1 14 3 12 23 3 1>0,0,6*5;l24 14 3 13 23 3 1>0,0,6*5;2 13 3 22 1 1 1k;2 13 3 1 1 26 1m;12 22 3 2 1 26 1;9 1 2 8 13 1 1;10 1 1 6 12 1 4;12 1 0 2 12 1 1;+o4 5 6 6 6 6 5;+o16 5 8 6 5 6 6;+o4 5 14 6 7 6 5;+o16 5 16 6 7 6 5;+o5 5 21 5 5 5 6;+o15 5 22 7 6 5 5;+6 10 8 2 2 2 r;+18 11 18 2 2 2 r;+5 10 16 2 2 2 y;+22 1 0 3 4 3 b",
        "Tent|Camping tent|Палатка|26 32 5c9440 db7a2b e6d7b4|0 0 0 26 1 32 n;j1 1 4 24 16 26 1;j4 1 3 18 12 22 0;j1 1 4 24 16 1 4;j5 1 3 16 12 3 0;l5 1 3 1 10 1 9>0,1,0*4;l20 1 3 24 10 1 9>0,1,0*4;12 1 3 2 17 1 w;12 1 30 2 16 1 w;l12 16 2 12 1 -2 h;l12 16 31 12 1 34 h;+7 1 8 5 2 14 b;+7 3 18 5 1 4 h;+14 1 8 5 2 14 r;+14 3 18 5 1 4 h;+20 1 0 3 5 3 r;+20 6 0 3 1 3 k;+3 1 -2 4 1 4 g;+4 1 -1 2 3 2 Z;+4 3 -2 1 1 1 y",
        "Snail|Snail with a house|Улитка с домиком|14 34 c99a62 b5342e f2efe8|z3 0 1 8 5 28 1;4 0 27 6 2 5 1;z3 1 -2 8 8 6 1;4 9 -2 1 5 1 1;9 9 -2 1 5 1 1;3 14 -3 2 2 2 h;9 14 -3 2 2 2 h;4 14 -4 1 1 1 k;9 14 -4 1 1 1 k;6 4 -3 2 1 1 r;x1 4 7 12 18 18 4;x0 7 10 14 12 12 9;x-1 10 13 16 6 6 4;4 5 6 6 7 1 w;5 5 5 4 6 1 W;x4 17 14 6 9 4 g;5 25 14 4 1 4 k;5 13 6 4 3 1 z",
        "FairyDoor|Fairy door|Дверца для феи|18 8 9a6a3f 5c9440 e9c03f|0 0 0 18 1 8 e;2 1 3 14 12 4 g;z2 6 3 14 14 4 g;4 1 2 10 10 2 1;z4 6 2 10 10 2 1;6 1 1 1 13 1 3>3,0,0*3;5 4 1 8 1 1 k;5 10 1 8 1 1 k;12 7 0 1 1 1 5;z8 11 1 2 2 1 z;4 0 -1 10 1 3 g;+1 1 1 2 6 2 4;+1 7 2 2 6 2 4;+15 1 2 2 4 2 4;+0 9 2 1 1 1 p;+2 5 0 1 1 1 y;+3 14 2 1 1 1 p;+15 1 0 2 2 2 h;+14 3 -1 4 2 4 r;+15 4 -1 1 1 1 h;+3 1 -1 1 1 1 y",
        "Lantern|Candle house|Домик-подсвечник|14 12 f2efe8 cf9f35 b5342e|0 0 0 14 1 12 3;1 1 1 12 16 10 1;3 1 3 8 14 7 0;3 1 3 8 15 1 Z;j0 17 0 14 8 12 5;3 3 1 3 4 2 Z;8 3 1 3 4 2 Z;3 9 1 3 4 2 Z;8 9 1 3 4 2 Z;4 3 1 1 4 1 1>5,0,0*2;4 9 1 1 4 1 1>5,0,0*2;1 4 3 1 4 5 Zm;1 9 3 1 4 5 Zm;z6 18 0 2 2 1 Z;9 21 6 2 5 2 1;1 8 0 12 1 1 4" };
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
