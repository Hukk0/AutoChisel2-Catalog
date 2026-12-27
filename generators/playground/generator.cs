using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class PlaygroundGenerator : IShapeGenerator
{
    public string Name => "Playground";
    public string DisplayName => Lang.L("Playground and fair", "Детская площадка и парк");
    public string Description => Lang.L(
        "Playground and amusement park in the size of the player: swings, slide, see-saw, roundabout, climbing dome, monkey bars, sandpit, spring horse, play tower, climbing wall, rope pyramid, hopscotch, playhouse; a Ferris wheel, a carousel with horses, teacups, a swing boat, a bouncy castle.",
        "Детская площадка и парк аттракционов в рост игрока: качели, горка, балансир, вертушка, купол для лазания, рукоход, песочница с грибком, качалка на пружине, игровая башня, скалодром, верёвочная пирамида, классики, домик; колесо обозрения, карусель с лошадками, «Чашки», качели-лодочка, надувной замок.");

    public ShapeParameter[] Parameters => Common(PlayThings, "What", "Что", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, PlayThings);

    static readonly string[] PlayThings = {
        "Swings|Swings|Качели|54 30 2f62a8 e9c03f c3c6ca|l2 0 1 5 37 13 1m>1,0,0*2;l2 0 28 5 37 16 1m>1,0,0*2;4 14 6 1 2 18 1m;3 37 13 48 3 3 1;0 37 12 3 3 5 4m;14 7 14 1 30 1 5;22 7 14 1 30 1 5;13 5 12 11 2 5 4;14 36 13 1 1 3 k;22 36 13 1 1 3 k;31 11 14 1 26 1 5;39 11 14 1 26 1 5;30 7 11 11 2 7 r;30 9 11 1 4 7 r;40 9 11 1 4 7 r;30 9 17 11 6 1 r;30 9 11 11 2 1 r;31 36 13 1 1 3 k;39 36 13 1 1 3 k;+12 0 8 13 0 13 H;+29 0 8 13 0 13 H",
        "Slide|Slide|Горка|18 58 b5342e e9c03f 2f62a8|3 0 40 2 48 2 5m;3 0 50 2 48 2 5m;3 28 40 12 2 12 5;l5 3 5 5 28 40 4>1,0,0*8;l5 2 5 5 27 40 4>1,0,0*8;5 2 0 8 2 6 4;l4 4 5 4 30 40 1m>0,1,0*2;4 2 0 1 3 6 1m;4 0 2 1 2 2 5m;l4 0 22 4 15 22 5m;5 4 51 8 1 1 1>0,4,0*6;l3 30 52 3 0 57 0;4 30 41 1 6 9 1m>0,0,0*1;3 36 41 1 1 10 5m;2 46 38 14 2 16 1;j2 48 38 14 6 16 1;8 50 37 2 2 1 4;+3 0 -6 12 1 6 H;+5 1 -5 3 2 3 b;+10 1 -4 3 1 3 y",
        "SeeSaw|See-saw|Качели-балансир|58 14 e9c03f b5342e 2f62a8|20 0 3 18 1 8 g;j24 1 4 10 9 6 5;27 8 3 4 3 8 k;l1 5 5 56 14 5 1>0,0,1*4;l1 4 5 56 13 5 4>0,0,1*4;1 6 4 7 1 6 4;50 14 4 7 1 6 4;9 7 6 1 6 1 5;9 12 4 1 1 6 5;48 14 6 1 5 1 5;48 18 4 1 1 6 5;3 0 5 3 4 4 k;+2 7 5 5 7 4 b;+2 14 5 5 5 5 f;+2 18 5 5 2 5 N;+7 16 5 0 1 1 k;+f51 15 5 4 1 4 r",
        "Merry|Playground roundabout|Карусель-вертушка|38 38 b5342e e9c03f 2f62a8|i15 0 15 8 2 8 g;i1 2 1 36 2 36 1;f1 3 1 36 1 36 4;f7 3 7 24 1 24 4;i16 4 16 6 12 6 5;i14 16 14 10 1 10 4;f5 13 5 28 1 28 5;18 13 5 2 1 28 5;5 13 18 28 1 2 5;5 4 18 1 9 2 5m;18 4 5 2 9 1 5k;9 4 9 1 9 1 5q;8 6 14 4 1 10 2m;14 6 8 10 1 4 2k;8 4 18 2 2 2 5m;18 4 8 2 2 2 5k;+20 7 26 4 6 4 e;+20 13 26 4 4 4 f;+20 17 26 4 1 4 N",
        "Dome|Climbing dome|Купол для лазания|50 50 b5342e e9c03f 2f62a8|l1 0 25 3 10 25 1m;l3 10 25 9 18 25 1m;l9 18 25 21 24 25 1m;l25 0 1 25 10 3 1k;l25 10 3 25 18 9 1k;l25 18 9 25 24 21 1k;l8 0 8 10 10 10 5q;l10 10 10 14 18 14 5q;l14 18 14 22 24 22 5q;f3 10 3 44 1 44 4;f9 18 9 32 1 32 4;f20 24 20 10 1 10 4;f0 0 0 50 1 50 5;l3 10 25 8 0 8 5q;l25 10 3 8 0 8 5q;l10 10 10 9 18 25 1q;l10 10 10 25 18 9 1q;l14 18 14 21 24 25 5q;l14 18 14 25 24 21 5q",
        "Monkey|Monkey bars|Рукоход|22 56 e9c03f 2f62a8 b5342e|0 0 2 2 40 2 1q;0 0 12 2 40 2 1m;0 0 42 2 40 2 1m;0 38 2 2 2 52 1m;2 38 6 18 1 1 4>0,0,4*12;2 4 2 18 1 1 5>0,5,0*7;2 4 53 18 1 1 5>0,5,0*7;1 20 2 1 1 12 4m;1 20 42 1 1 12 4m;+9 20 22 1 18 1 h;+12 20 22 1 18 1 h;+r8 14 22 6 7 1 r",
        "Sandpit|Sandpit with a parasol|Песочница с грибком|42 42 9a6a3f b5342e f2efe8|0 0 0 42 4 3 1k;0 0 0 3 4 42 1m;0 4 0 8 1 8 4q;0 4 0 42 1 3 1k;0 4 0 3 1 42 1m;3 0 3 36 3 36 H;20 3 20 2 28 2 w;c5 28 5 32 10 32 4;g5 28 5 32 10 32 5;f5 28 5 32 1 32 5;20 38 20 2 2 2 5;+n8 3 26 6 6 6 y;+n16 3 27 5 5 5 y;+8 8 29 1 5 1 w;+9 11 29 3 2 1 r;+u26 3 10 6 6 6 b;+f26 9 10 6 1 6 h;+l12 3 10 16 3 14 r;+10 3 7 3 1 3 r;+28 3 28 6 3 8 y;+28 5 28 3 3 3 b;+e27 3 28 1 3 3 k;+f30 3 20 4 1 4 g",
        "Spring|Spring horse|Качалка на пружине|14 30 e9c03f b5342e 26262a|2 0 10 10 1 10 g;f3 1 11 8 1 8 5>0,2,0*4;5 1 13 4 9 4 5;1 9 10 12 1 10 k;3 10 9 8 6 16 1;4 13 4 6 8 7 1;4 17 -1 6 6 8 1;4 17 -4 6 4 4 2;5 19 -5 1 1 1 km;4 17 -4 6 1 4 1;3 20 2 1 1 1 km;4 23 4 2 2 1 1m;6 16 10 2 8 2 4;6 23 2 2 1 9 4;4 17 0 6 1 1 4;3 16 13 8 2 8 4;3 18 19 8 4 2 4;6 11 25 2 4 2 4;6 7 26 2 5 2 4;0 19 9 14 1 1 5;0 19 9 2 1 1 rm;0 11 13 14 1 2 k;2 10 9 1 5 5 2m;2 10 19 1 5 5 2m;2 9 8 2 2 3 km;2 9 21 2 2 3 km;4 21 0 6 1 1 4;3 17 1 1 1 1 5m",
        "Tower|Play tower with a slide|Игровая башня с горкой|64 40 9a6a3f 5c9440 e9c03f|36 0 8 2 44 2 1;58 0 8 2 44 2 1;36 0 30 2 44 2 1;58 0 30 2 44 2 1;36 20 8 24 2 24 3;36 30 8 24 1 1 1;36 30 31 24 1 1 1;59 30 8 1 1 24 1;36 30 8 1 1 6 1;36 30 26 1 1 6 1;38 22 31 20 8 1 1>0,0,0*1;40 22 8 1 8 1 1>3,0,0*2;52 22 8 1 8 1 1>3,0,0*2;44 22 8 0 8 1 5;j34 44 6 28 12 28 4;34 43 6 28 1 28 1;36 22 31 24 8 1 b;45 24 32 6 4 0 C;l6 4 14 35 21 14 5>0,0,1*12;l6 3 14 35 20 14 5>0,0,1*12;l6 5 13 35 23 13 r>0,1,0*2;l6 5 26 35 23 26 r>0,1,0*2;1 3 14 6 2 12 5;1 3 13 5 3 1 r;1 3 26 5 3 1 r;2 0 18 2 3 4 1;20 0 19 2 11 2 1;44 3 6 8 1 2 1>0,4,0*4;l44 0 5 44 20 7 1;l51 0 5 51 20 7 1;60 4 8 1 16 24 3;+61 6 11 1 2 2 *>0,0,7*3;+61 11 14 1 2 2 *>0,0,7*3;+61 16 11 1 2 2 *>0,0,7*3;38 0 10 20 1 20 H;40 1 12 8 1 6 y;47 56 18 2 6 2 1;47 59 19 1 3 5 r",
        "ClimbWall|Climbing wall|Скалодром|48 12 7fb2d0 484a50 9a6a3f|0 0 5 48 44 3 1;4 0 8 2 40 2 4m;l4 38 9 4 0 11 4m;0 0 0 48 1 5 b;8 1 4 14 10 1 2;24 12 4 16 16 1 2;6 26 4 14 14 1 2;28 34 4 16 8 1 2;3 3 3 2 2 2 *>6,0,0*8;5 8 3 3 2 2 *>8,0,0*5;2 13 3 2 3 2 *>6,0,0*8;7 18 3 2 2 2 *>7,0,0*6;4 23 3 3 2 2 *>6,0,0*7;3 28 3 2 2 2 *>8,0,0*6;6 33 3 2 3 2 *>7,0,0*6;4 38 3 3 2 2 *>9,0,0*5;2 42 3 44 1 1 5;22 40 2 4 4 3 k;+24 6 2 1 36 1 r",
        "Pyramid|Rope pyramid|Верёвочная пирамида|50 50 b5342e 2f62a8 c3c6ca|24 0 24 2 48 2 5;24 48 24 2 2 2 r;1 0 1 3 2 3 g;l25 46 25 2 1 2 1q;l25 46 25 25 0 2 1k;l25 46 25 2 0 25 1m;6 8 6 38 1 1 4k;6 8 6 1 1 38 4m;10 16 10 30 1 1 4k;10 16 10 1 1 30 4m;14 24 14 22 1 1 4k;14 24 14 1 1 22 4m;18 32 18 14 1 1 4k;18 32 18 1 1 14 4m;21 39 21 8 1 1 4k;21 39 21 1 1 8 4m;l14 16 10 14 8 6 1q;l10 16 14 6 8 14 1q;l20 16 10 18 8 6 1q;l10 16 20 6 8 18 1q;l18 24 14 16 16 10 1q;l14 24 18 10 16 16 1q;i0 -1 0 50 1 50 H",
        "Tunnel|Tunnel pipe|Труба-тоннель|26 42 5c9440 e9c03f b5342e|0 0 0 26 1 42 e;z2 1 1 22 22 40 1;z1 0 6 24 24 5 4;z1 0 19 24 24 5 5;z1 0 32 24 24 5 4;z4 3 0 18 18 42 0;x0 9 12 26 6 6 0;x0 9 25 26 6 6 0;0 0 0 26 1 42 e;6 2 1 14 1 40 3;+o9 3 -4 6 6 6 r;+11 9 -3 2 0 4 h;+2 1 0 1 3 1 E;+23 1 38 2 4 2 E",
        "NestSwing|Basket swing|Качели-гнездо|50 32 9a6a3f 2f62a8 26262a|l3 0 1 6 36 14 1m>1,0,0*2;l3 0 30 6 36 17 1m>1,0,0*2;5 36 14 40 3 3 1;4 35 13 4 5 5 k;42 35 13 4 5 5 k;f14 8 4 22 2 22 4;i15 8 5 20 1 20 0;15 8 7 20 1 1 5>0,0,3*6;18 8 5 1 1 20 5>3,0,0*5;l16 10 8 20 36 15 5m;l16 10 21 20 36 15 5m;20 35 14 1 1 3 km;+o22 9 13 7 6 6 r;+22 14 13 2 3 1 e",
        "Hopscotch|Hopscotch|Классики|22 64 8d9096 f2efe8 b5342e|0 0 0 22 1 64 1;7 1 1 8 0 7 r;7 1 9 8 0 7 o;7 1 17 8 0 7 y;2 1 25 8 0 7 e;12 1 25 8 0 7 b;7 1 33 8 0 7 v;2 1 41 8 0 7 p;12 1 41 8 0 7 t;7 1 49 8 0 7 r;d7 1 57 8 0 6 y;!9 2 2 0 1 .4./44./.4./.4./444;!9 2 10 0 1 444/..4/444/4../444;!9 2 18 0 1 444/..4/444/..4/444;!14 2 26 0 1 4.4/4.4/444/..4/..4;!4 2 26 0 1 444/4../444/..4/444;!9 2 34 0 1 444/4../444/4.4/444;!14 2 42 0 1 444/..4/.4./.4./.4.;!4 2 42 0 1 444/4.4/444/4.4/444;!9 2 50 0 1 444/4.4/444/..4/444;+0 1 3 3 1 3 S;+18 1 60 1 1 3 h;+20 1 58 2 1 1 p",
        "Playhouse|Playhouse|Игровой домик|30 30 e9c03f b5342e 5c9440|0 0 0 30 1 30 5;4 1 5 22 20 1 1k;4 1 5 1 20 20 1m;5 1 6 20 20 18 0;4 1 5 22 20 1 1k;3 1 4 2 20 2 hq;j3 21 4 24 11 22 1;j5 21 4 20 9 22 0;j4 21 5 22 11 1 1k;l1 19 3 14 32 3 4>0,0,1*24;l1 20 3 14 33 3 4>0,0,1*24;l28 19 3 15 32 3 4>0,0,1*24;l28 20 3 15 33 3 4>0,0,1*24;11 1 4 9 14 3 0;11 1 4 9 14 1 b;12 1 4 7 13 1 0;z13 24 4 4 4 2 0;6 9 4 4 5 3 0;6 8 3 4 1 2 h;21 8 4 4 6 3 0;21 7 3 4 1 2 h;3 9 10 3 6 8 0m;3 8 10 1 1 8 hm;+20 1 0 8 3 2 w;+21 4 0 1 2 1 r>3,0,0*3;+22 4 1 1 2 1 y>3,0,0*2;+3 1 1 4 2 3 b;22 24 18 3 10 3 r;6 5 22 18 1 2 w",
        "Ferris|Ferris wheel|Колесо обозрения|60 30 f2efe8 b5342e c3c6ca|8 0 0 44 2 30 g;12 2 1 36 1 28 b;l14 2 4 29 37 6 1m>1,0,0*2;l14 2 25 29 37 23 1m>1,0,0*2;14 2 4 2 1 22 1m;r5 13 8 50 50 1 4;r6 14 8 48 48 1 4;r5 13 21 50 50 1 4;r6 14 21 48 48 1 4;r14 22 8 32 32 1 5;r14 22 21 32 32 1 5;z26 34 5 8 8 20 5;z27 35 4 6 6 22 r;l5.5 37.5 8 53.5 37.5 8 1;l5.5 37.5 21 53.5 37.5 21 1;l12.53 20.53 8 46.47 54.47 8 1;l12.53 20.53 21 46.47 54.47 21 1;l29.5 13.5 8 29.5 61.5 8 1;l29.5 13.5 21 29.5 61.5 21 1;l46.47 20.53 8 12.53 54.47 8 1;l46.47 20.53 21 12.53 54.47 21 1;53 37 8 2 2 14 k;49 35 9 10 2 12 r;50 28 10 1 7 1 h;57 28 10 1 7 1 h;50 28 19 1 7 1 h;57 28 19 1 7 1 h;50 27 10 8 4 10 r;51 28 11 6 4 8 0;46 54 8 2 2 14 k;42 52 9 10 2 12 y;43 45 10 1 7 1 h;50 45 10 1 7 1 h;43 45 19 1 7 1 h;50 45 19 1 7 1 h;43 44 10 8 4 10 y;44 45 11 6 4 8 0;29 61 8 2 2 14 k;25 59 9 10 2 12 b;26 52 10 1 7 1 h;33 52 10 1 7 1 h;26 52 19 1 7 1 h;33 52 19 1 7 1 h;26 51 10 8 4 10 b;27 52 11 6 4 8 0;12 54 8 2 2 14 k;8 52 9 10 2 12 e;9 45 10 1 7 1 h;16 45 10 1 7 1 h;9 45 19 1 7 1 h;16 45 19 1 7 1 h;9 44 10 8 4 10 e;10 45 11 6 4 8 0;5 37 8 2 2 14 k;1 35 9 10 2 12 o;2 28 10 1 7 1 h;9 28 10 1 7 1 h;2 28 19 1 7 1 h;9 28 19 1 7 1 h;2 27 10 8 4 10 o;3 28 11 6 4 8 0;12 20 8 2 2 14 k;8 18 9 10 2 12 v;9 11 10 1 7 1 h;16 11 10 1 7 1 h;9 11 19 1 7 1 h;16 11 19 1 7 1 h;9 10 10 8 4 10 v;10 11 11 6 4 8 0;29 13 8 2 2 14 k;25 11 9 10 2 12 p;26 4 10 1 7 1 h;33 4 10 1 7 1 h;26 4 19 1 7 1 h;33 4 19 1 7 1 h;26 3 10 8 4 10 p;27 4 11 6 4 8 0;46 20 8 2 2 14 k;42 18 9 10 2 12 t;43 11 10 1 7 1 h;50 11 10 1 7 1 h;43 11 19 1 7 1 h;50 11 19 1 7 1 h;43 10 10 8 4 10 t;44 11 11 6 4 8 0",
        "Carousel|Carousel with horses|Карусель с лошадками|52 52 b5342e f2efe8 cf9f35|i0 0 0 52 2 52 4;i1 2 1 50 1 50 w;f0 1 0 52 1 52 5;i19 3 19 14 27 14 1;20 3 18 2 27 1 5>5,0,0*3;20 3 33 2 27 1 5>5,0,0*3;18 3 20 1 27 2 5>0,0,5*3;33 3 20 1 27 2 5>0,0,5*3;f19 28 19 14 1 14 5;c0 32 0 52 14 52 1;g0 32 0 52 14 52 4;i0 30 0 52 2 52 4;i1 29 1 50 2 50 0;f0 29 0 52 1 52 5;f2 34 2 48 1 48 5;f9 38 9 34 1 34 5;25 45 25 2 3 2 5;27 46 25 4 2 1 r;26 3 6 1 28 1 5k;22 11 5 8 4 3 hk;21 14 5 2 5 3 hk;18 17 5 4 3 3 hk;22 8 5 1 3 3 hk;23 9 5 1 2 3 hk;28 8 5 1 3 3 hk;29 9 5 1 2 3 hk;30 11 6 1 4 1 rk;23 16 6 1 4 1 rk;25 15 5 3 1 3 rk;26 3 6 1 28 1 5k;6 3 26 1 28 1 5m;5 11 22 3 4 8 lm;5 14 21 3 5 2 lm;5 17 18 3 3 4 lm;5 8 22 3 3 1 lm;5 9 23 3 2 1 lm;5 8 28 3 3 1 lm;5 9 29 3 2 1 lm;6 11 30 1 4 1 bm;6 16 23 1 4 1 bm;5 15 25 3 1 3 bm;12 3 12 1 28 1 5q;8 11 11 8 4 3 nq;7 14 11 2 5 3 nq;4 17 11 4 3 3 nq;8 8 11 1 3 3 nq;9 9 11 1 2 3 nq;14 8 11 1 3 3 nq;15 9 11 1 2 3 nq;16 11 12 1 4 1 yq;9 16 12 1 4 1 yq;11 15 11 3 1 3 yq;12 3 12 1 28 1 5q",
        "TyreSwing|Tyre swing on a tree|Тарзанка с покрышкой|48 36 6a452b 5c9440 26262a|i2 0 6 22 1 22 e;n5 1 10 14 5 14 1;i8 1 13 8 36 8 1;l11 32 16 38 37 16 1>0,1,0*3;l11 32 17 38 37 17 1>0,1,0*3;l8 26 16 1 32 14 1>0,1,0*2;33 14 16 1 24 1 w;e33 4 11 2 11 11 5;e33 5 12 2 9 9 5;33 14 15 2 2 3 w;o0 32 4 26 14 26 4;o14 36 2 28 13 26 9;o4 42 6 28 11 22 4;o8 34 14 24 14 20 8;+36 0 10 6 1 5 g;+8 1 6 2 1 2 r;+18 1 22 2 2 2 r;+17 0 22 4 1 4 h",
        "Boat|Swing boat|Качели-лодочка|54 26 b5342e e9c03f 2f62a8|l10 0 3 26 38 5 5m>1,0,0*2;l10 0 22 26 38 20 5m>1,0,0*2;10 0 3 34 1 2 5k;25 36 2 4 4 22 4;r23 34 2 8 8 1 4k;l14 10 8 26 37 8 1m;l14 10 17 26 37 17 1m;!8 6 8 10 0 1....................................1/11..................................11/111................................111/.1111............................1111./..11111111111111111111111111111111111/...111111111111111111111111111111111../....1111111111111111111111111111111.../.......1111111111111111111111111......;14 12 9 28 4 8 0;10 12 9 34 1 8 0;!8 10 7 1 0 4....................................4/44..................................44/444................................444/.4444............................4444.;14 9 9 28 1 8 w;16 9 9 3 4 8 5;36 9 9 3 4 8 5;26 9 9 3 4 8 5;!4 12 11 4 0 .11./1111/11k1/1111/..11;45 14 11 4 9 4 0;22 5 7 12 0 0 5;+17 13 11 3 5 3 y;+17 18 11 3 3 3 f",
        "Bouncy|Bouncy castle|Надувной замок|46 46 b5342e e9c03f 2f62a8|0 0 0 46 7 46 1;0 6 0 46 1 46 4;5 7 5 36 1 36 5;5 8 38 36 14 4 4;4 8 5 4 12 34 4m;5 22 38 4 3 4 r>8,0,0*5;4 20 8 4 3 4 rm>0,0,8*4;i1 7 1 8 22 8 1q;i0 26 0 10 2 10 4q;c0 28 0 10 10 10 5q;i1 14 1 8 2 8 4q;i1 20 1 8 2 8 5q;4 37 4 2 3 2 4q;s14 0 -10 18 7 10 5;14 0 -10 2 5 10 4m;z9 24 3 28 10 4 5;z13 21 2 20 9 6 0;9 24 3 28 1 4 0;!18 34 2 2 0 ....44..../...4444.../4444444444/.44444444./..444444../..44..44..;+i12 8 14 5 7 5 e;+o12 15 14 5 5 5 f;+12 18 14 5 2 5 N;+o26 8 22 6 6 6 v",
        "Teacups|Teacup ride|Карусель «Чашки»|54 54 b5342e f2efe8 e9c03f|i0 0 0 54 2 54 1;f0 1 0 54 1 54 5;i3 2 3 48 1 48 4;f10 2 10 34 1 34 5;i21 3 21 12 1 12 5;o19 3 19 16 14 16 h;i23 16 23 8 2 8 5;26 18 26 2 2 2 r;l19 7 27 13 14 27 h>0,1,0*2;l19 7 26 13 14 26 h>0,1,0*2;r33 6 26 8 8 2 h;f19 9 19 16 1 16 r;i4 3 4 16 1 16 h;u5 4 5 14 8 14 p;u6 6 6 12 6 12 0;i8 6 8 8 2 8 w;i10 6 10 4 4 4 5;f5 11 5 14 1 14 h;f5 8 5 14 1 14 h;r17 5 11 6 6 2 p;i34 3 4 16 1 16 h;u35 4 5 14 8 14 C;u36 6 6 12 6 12 0;i38 6 8 8 2 8 w;i40 6 10 4 4 4 5;f35 11 5 14 1 14 y;f35 8 5 14 1 14 y;r47 5 11 6 6 2 C;i4 3 34 16 1 16 h;u5 4 35 14 8 14 a;u6 6 36 12 6 12 0;i8 6 38 8 2 8 w;i10 6 40 4 4 4 5;f5 11 35 14 1 14 h;f5 8 35 14 1 14 h;r17 5 41 6 6 2 a;i34 3 34 16 1 16 h;u35 4 35 14 8 14 y;u36 6 36 12 6 12 0;i38 6 38 8 2 8 w;i40 6 40 4 4 4 5;f35 11 35 14 1 14 r;f35 8 35 14 1 14 r;r47 5 41 6 6 2 y",
        "Bridge|Balance bridge|Мостик-балансир|18 58 9a6a3f b5342e 5c9440|2 0 1 2 18 2 1m;2 0 14 2 18 2 1m;2 0 42 2 18 2 1m;2 0 55 2 18 2 1m;2 8 1 14 2 15 1;2 8 42 14 2 15 1;2 16 3 2 1 12 4m;2 16 44 2 1 12 4m;2 18 1 2 1 2 5m;2 18 14 2 1 2 5m;2 18 42 2 1 2 5m;2 18 55 2 1 2 5m;3 8 16 12 1 2 w>0,-1,4*1;3 7 19 12 1 2 w;3 6 22 12 1 2 w;3 5 25 12 1 2 w;3 5 28 12 1 2 w;3 5 31 12 1 2 w;3 6 34 12 1 2 w;3 7 37 12 1 2 w;3 8 40 12 1 2 w;l3 8 15 3 5 26 km;l3 5 26 3 5 31 km;l3 5 31 3 8 42 km;l2 16 16 2 12 27 hm;l2 12 27 2 12 30 hm;l2 12 30 2 16 41 hm;2 6 25 1 7 1 hm;2 6 32 1 7 1 hm;s4 0 -8 10 8 9 1;4 2 -6 10 1 1 5;0 -1 0 18 1 58 e",
        "Rocket|Climbing rocket|Ракета-лазалка|30 30 b5342e 2f62a8 c3c6ca|f6 6 6 18 1 18 1;f5 14 5 20 1 20 4;f5 22 5 20 1 20 1;f6 30 6 18 1 18 4;f6 37 6 18 1 18 1;i7 38 7 16 1 16 5;f7 38 7 16 1 16 1;c8 39 8 14 12 14 1;14 50 14 2 4 2 5;i6 14 6 18 1 18 w;15 6 6 1 32 1 5k;6 6 15 1 32 1 5m;8 6 8 1 32 1 5q;14 0 14 2 14 2 5;12 15 12 6 0 6 0;l15 0 0 15 16 5 4k>0,1,0*3;l0 0 15 5 16 15 4m>0,1,0*3;l15 0 1 15 5 6 5k;l1 0 15 6 5 15 5m;14 0 0 2 1 2 4k;0 0 14 2 1 2 4m;11 15 5 8 9 1 0;12 4 0 6 1 2 h;11 6 6 1 9 1 5m>0,0,0*1;11 7 5 8 1 1 r>0,3,0*3;11 5 5 1 10 1 5;18 5 5 1 10 1 5" };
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
