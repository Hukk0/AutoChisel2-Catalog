using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class AircraftGenerator : IShapeGenerator
{
    public string Name => "Aircraft";
    public string DisplayName => Lang.L("Aircraft and spacecraft", "Самолёты и ракеты");
    public string Description => Lang.L(
        "Models of flying machines: biplane, triplane, wartime and jet fighters, airliner, glider, seaplane, helicopter, hot-air balloon, airship, flying ship, retro rocket, shuttle on the pad, moon lander, flying saucer, satellite, quadcopter, paper plane, parachutist, Leonardo's machine, hang glider.",
        "Модели всего, что летает: биплан, триплан, истребители, лайнер, планёр, гидросамолёт, вертолёт, воздушный шар, дирижабль, летучий корабль, ретро-ракета, шаттл на старте, лунный модуль, летающая тарелка, спутник, квадрокоптер, бумажный самолётик, парашютист, машина Леонардо, дельтаплан.");

    public ShapeParameter[] Parameters => Common(FlyThings, "Machine", "Машина", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, FlyThings);

    static readonly string[] FlyThings = {
        "Biplane|Biplane|Биплан|50 38 b5342e f2efe8 cf9f35|z21 5 2 8 8 14 1;z22 6 14 6 6 20 1;22 8 26 6 3 10 1;z21 5 0 8 8 2 5;z23 7 -2 4 4 2 k;24 1 -2 2 16 1 w;23 8 -2 4 2 1 k;0 5 5 50 1 9 1;0 15 4 50 1 9 1;0 5 5 50 1 1 4;0 15 4 50 1 1 4;6 6 6 1 9 1 wm;6 6 12 1 9 1 wm;16 6 6 1 9 1 wm;16 6 12 1 9 1 wm;l7 6 9 15 14 9 5m;l7 14 9 15 6 9 5m;1 16 7 8 0 3 hm;i2 16 6 7 0 6 4m;i4 16 8 3 0 2 bm;22 12 15 6 1 6 0;23 11 15 4 3 4 k;22 13 14 6 2 1 C;+o23 12 16 4 4 4 l;+24 13 15 2 1 1 k;+23 11 20 1 1 5 r;16 9 31 18 1 5 1;24 10 31 2 8 5 4;24 11 34 2 6 2 1;16 9 35 18 1 1 4;l20 0 6 22 5 6 5m;x19 0 4 2 5 5 km;20 2 6 10 1 1 5;24 6 35 2 2 2 k;l24 7 35 24 3 37 5;24 2 36 2 1 2 k",
        "Triplane|Triplane|Триплан|42 34 b5342e 26262a f2efe8|z17 5 2 8 8 12 1;z18 6 13 6 6 18 1;z17 5 0 8 8 2 g;z19 7 -1 4 4 1 k;20 1 -2 2 16 1 w;0 4 4 42 1 7 1;1 11 3 40 1 7 1;0 18 2 42 1 8 1;6 5 6 1 14 1 wm;6 5 8 1 14 1 wm;17 13 4 1 5 1 wm;18 12 13 6 1 5 0;19 10 13 4 3 4 k;18 13 12 6 1 1 C;+o19 12 14 4 4 4 f;+19 15 14 4 1 4 k;12 9 27 18 1 6 1;20 9 28 2 8 5 h;!20 10 28 0 2 .4./444/.4.;1 19 4 5 0 5 hm;3 19 4 1 0 5 km;1 19 6 5 0 1 km;l16 0 6 18 5 6 5m;x15 0 4 2 5 5 km;16 2 6 10 1 1 5;l20 7 30 20 1 32 5",
        "Fighter|Wartime fighter|Истребитель|48 42 6f8238 e6d7b4 26262a|z20 5 1 8 8 16 1;z21 5 16 6 7 12 1;z22 6 27 4 5 12 1;z20 5 0 8 8 1 5;z22 7 -2 4 4 2 b;23 0 -2 2 18 1 5;22 8 -3 4 2 1 b;23 0 -2 2 2 1 y;23 16 -2 2 2 1 y;2 5 9 44 2 9 1;0 5 11 48 2 6 1;2 5 9 44 1 9 4;i4 7 11 6 0 6 4m;!5 7 12 0 1 .r../rrrr/.rr./r..r;!39 7 12 0 1 .r../rrrr/.rr./r..r;8 4 8 1 1 4 5m;11 4 8 1 1 4 5m;21 12 15 6 3 8 C;21 12 17 6 3 1 1;21 12 20 6 3 1 1;22 15 16 4 1 6 C;13 8 34 22 1 6 1;23 9 34 2 8 6 1;23 14 36 2 3 3 r;13 8 39 22 1 1 4;x13 0 9 2 5 5 5m;14 3 11 1 3 1 gm;23 4 37 2 2 2 5;21 6 4 1 1 6 gm;!21 6 22 0 2 y..y/.yy./y..y",
        "Airliner|Airliner|Пассажирский самолёт|64 66 f2efe8 2f62a8 c3c6ca|z27 7 4 10 10 50 1;z28 8 1 8 8 4 1;z29 8 -1 6 6 3 1;z28 9 52 8 8 6 1;z29 11 57 6 6 6 1;z30 12 62 4 4 3 1;27 11 6 10 1 48 4;27 13 8 1 1 1 km>0,0,2*22;28 14 1 8 2 1 k;29 13 -1 6 0 0 k;l27 8 22 2 10 40 1m>0,0,1*10;l27 7 22 2 9 40 5m>0,0,1*8;1 10 41 2 4 7 4m;z12 4 26 6 6 9 1m;z12 4 25 6 6 1 4m;z13 5 24 4 4 2 km;14 9 29 2 2 5 5m;l31 16 50 31 28 62 4>0,0,1*9;l32 16 50 32 28 62 4>0,0,1*9;l28 15 56 18 16 63 1m>0,0,1*6;31 0 6 2 7 2 5;30 0 5 4 3 3 k;25 0 32 2 7 2 5m;24 0 30 4 4 6 km;27 9 10 1 5 3 3m;27 9 44 1 5 3 3m",
        "Glider|Glider|Планёр|72 32 f2efe8 b5342e c3c6ca|33 0 8 6 1 6 g;35 1 10 2 6 2 g;z33 6 0 6 6 14 1;z34 7 13 4 4 8 1;35 8 20 2 2 12 1;34 11 2 4 2 8 C;34 12 4 4 1 4 C;0 12 8 72 1 6 1;0 12 8 72 1 1 4;0 13 9 6 0 5 rm;34 11 10 4 2 4 1;27 14 27 18 1 4 1;35 8 27 2 7 5 1;35 12 30 2 2 2 4;32 8 3 8 1 8 4;34 5 6 4 1 3 k",
        "Seaplane|Seaplane|Гидросамолёт|56 44 e9c03f f2efe8 2f62a8|z15 0 2 6 5 30 4m;16 0 0 4 4 3 4m;16 1 -1 4 2 1 5m;l18 5 8 24 12 8 gm;l18 5 24 25 13 24 gm;18 5 8 20 1 1 g;18 5 24 20 1 1 g;z23 10 2 10 10 18 1;z24 11 19 8 8 10 1;z25 12 28 6 6 12 1;z23 10 0 10 10 2 k;z26 13 -2 4 4 2 5;27 6 -2 2 18 1 g;23 13 4 10 1 30 5;23 18 8 10 4 12 1;23 18 7 10 4 1 C;22 18 10 1 3 3 Cm;22 18 15 1 3 3 Cm;0 22 7 56 2 11 1;0 22 7 56 1 1 5;0 22 7 6 2 11 5m;l24 12 12 10 21 12 gm;14 18 38 28 1 6 1;14 18 43 28 1 1 5;27 16 36 2 10 8 1;27 22 38 2 4 6 5",
        "Helicopter|Helicopter|Вертолёт|50 58 b5342e f2efe8 26262a|15 0 6 2 1 28 5m;l17 1 12 20 5 14 5m;l17 1 26 20 5 24 5m;o17 4 4 16 17 26 1;o18 5 2 14 14 20 C;18 5 13 14 14 13 1;16 7 14 1 9 7 Cm;16 7 14 1 9 1 4m;17 7 23 1 6 5 4m;25 6 3 1 12 12 1>0,0,0*1;18 12 2 14 0 0 1;z22 11 28 6 6 10 1;z23 12 38 4 4 12 1;24 13 48 2 3 6 1;l24 14 50 24 23 56 1>0,0,1*4;l25 14 50 25 23 56 1>0,0,1*4;18 15 50 14 1 3 4;22 20 14 6 3 8 1;24 23 17 2 4 2 5;23 26 16 4 1 4 g;0 27 17 50 1 2 5;24 27 -7 2 1 50 5;0 27 17 4 1 2 ym;24 27 -7 2 1 4 y;24 27 39 2 1 4 y;26 22 55 1 1 1 g;27 17 55 1 11 2 5;27 22 50 1 2 12 5;!16 9 24 0 2 .4./444/.4.;+20 5 8 4 6 4 b;+20 11 8 4 4 4 f;+19 13 7 6 3 6 h",
        "Balloon|Hot-air balloon|Воздушный шар|36 36 b5342e e9c03f c99a62|13 0 13 10 7 10 5;14 1 14 8 7 8 0;13 6 13 10 1 1 Wk;13 6 13 1 1 10 Wm;13 2 13 10 1 10 W;14 1 14 8 6 8 0;14 0 14 8 1 8 5;13 7 13 1 7 1 wq;l13 13 13 11 18 11 wq;17 11 17 2 2 2 g;17 13 17 2 3 2 Z;o0 16 0 36 36 36 1;u7 14 7 22 10 22 1;i12 13 12 12 4 12 0;o3 19 3 30 30 30 0;u9 14 9 18 10 18 0;g0 13 0 36 40 36 4;0 32 0 36 1 36 hp;0 35 0 36 1 36 hp;0 33 0 36 2 36 3p;i13 50 13 10 3 10 5;f10 14 10 16 1 16 h;+15 1 16 3 10 3 b;+o15 9 16 3 3 3 f;+14 11 15 5 1 5 w;+12 2 12 2 4 2 l;+22 3 21 3 4 3 l;+22 2 12 1 6 1 r",
        "Airship|Airship|Дирижабль|26 72 c3c6ca b5342e 484a50|o1 10 0 24 24 66 1;z1 10 14 24 24 34 1;z0 9 20 26 26 1 5;z0 9 30 26 26 1 5;z0 9 40 26 26 1 5;1 21 6 24 2 54 4;12 20 54 2 18 14 4;12 20 66 2 14 5 4;0 21 56 26 2 12 4;12 6 58 2 14 8 4;12 34 56 2 5 6 4;12 4 60 2 6 4 4;z11 20 -1 4 4 2 5;9 4 20 8 7 22 5;10 3 22 6 1 18 k;8 7 21 1 3 3 Cm>0,0,5*4;10 7 19 6 3 1 C;9 10 21 8 2 20 5;l9 9 18 9 12 16 5m;4 8 34 3 3 5 5m;7 9 35 2 1 2 5m;5 5 33 1 9 1 km;l8 4 24 9 0 24 km;12 0 24 2 4 14 0;+l10 3 40 10 0 41 w;+l15 3 40 15 0 41 w",
        "SteamShip|Flying ship|Летучий корабль|36 78 9a6a3f b5342e cf9f35|12 0 14 12 2 44 3;9 2 10 18 3 52 1;7 5 6 22 4 58 1;6 9 4 24 4 60 1;6 8 4 24 1 60 5;8 7 8 20 6 54 0;8 7 8 20 1 54 w;12 5 2 12 6 4 1;14 9 -1 8 4 4 1;l17 12 -1 17 16 -10 W>1,0,0*2;8 13 52 20 8 12 1;6 12 50 24 1 14 5;10 15 63 4 4 1 z>6,0,0*3;8 21 52 20 1 12 w;8 22 63 20 3 1 1;8 22 52 1 3 12 1m;6 13 6 1 2 44 1m;6 15 6 1 1 44 5m;17 8 14 2 24 2 W;17 8 40 2 24 2 W;o4 30 2 28 24 62 h;z4 30 16 28 24 34 h;z3 29 18 30 26 2 4;z3 29 31 30 26 2 4;z3 29 44 30 26 2 4;z15 40 0 6 6 2 5;l6 14 12 5 38 14 wm;l6 14 26 5 38 26 wm;l6 14 44 5 38 44 wm;17 38 60 2 16 10 4;8 41 60 20 2 10 4;l18 30 64 18 25 63 W;2 10 40 4 4 6 5m;x0 7 38 2 10 10 5m;x-1 11 42 1 2 2 km;0 11 32 1 2 22 km;17 21 58 2 5 2 W;r14 22 57 8 8 1 w;+10 8 24 5 5 5 w;+20 8 28 5 6 5 l",
        "Rocket|Retro rocket|Ретро-ракета|30 30 b5342e f2efe8 c3c6ca|i11 0 11 8 4 8 k;i10 4 10 10 3 10 5;o7 5 7 16 40 16 4;i7 14 7 16 18 16 4;c9 40 9 12 14 12 1;14 53 14 2 6 2 5;f7 14 7 16 1 16 1;f7 31 7 16 1 16 1;i8 38 8 14 2 14 1;z12 24 6 6 6 2 5;z13 25 5 4 4 2 C;z13 16 6 4 4 2 5;z14 17 5 2 2 2 C;l14 18 6 14 0 0 1k>0,1,0*6;l15 18 6 15 0 0 1k>0,1,0*6;l6 18 14 0 0 14 1m>0,1,0*6;l6 18 15 0 0 15 1m>0,1,0*6;14 0 0 2 2 2 5k;0 0 14 2 2 2 5m;+i12 0 12 6 1 6 Z",
        "Shuttle|Shuttle on the pad|Шаттл на старте|40 40 f2efe8 b5342e db7a2b|0 0 0 40 3 40 g;14 3 12 12 1 16 k;i13 6 18 14 44 14 5;d13 50 18 14 9 14 5;i6 5 21 7 44 7 1m;c6 49 21 7 7 7 1m;u6 4 21 7 3 7 gm;f6 14 21 7 1 7 km;f6 38 21 7 1 7 km;15 8 8 10 34 10 1;15 8 6 10 32 2 1;d15 42 7 10 10 11 1;16 44 6 8 2 3 k;17 8 5 6 28 1 9;l14 10 10 4 10 10 1m>0,1,0*8;l14 18 10 6 18 10 1m;l14 22 10 8 18 10 1m>0,1,0*3;4 10 9 2 7 2 km;16 4 8 3 4 3 gm;18 5 11 4 3 4 g;19 10 1 2 12 5 1;17 27 5 6 2 0 b;18 30 5 4 2 0 r;33 3 22 1 56 1 rk>0,0,0*1;32 3 24 6 1 6 r;32 3 24 1 58 1 r;37 3 24 1 58 1 r;32 3 29 1 58 1 r;37 3 29 1 58 1 r;32 8 24 6 1 6 r>0,6,0*9;27 52 26 6 1 2 r;27 30 26 6 1 2 r;32 60 24 6 1 6 r;34 61 26 2 6 2 r;+i10 3 13 5 3 5 h;+i24 3 13 5 4 5 h;+8 3 20 4 5 4 h;+28 3 20 4 4 4 h",
        "Lander|Moon lander|Лунный модуль|42 42 cf9f35 c3c6ca 484a50|0 -1 0 42 1 42 g;i4 0 5 5 1 5 S;i30 0 28 7 1 7 S;13 8 13 16 9 16 1;11 9 15 20 7 12 1;15 9 11 12 7 20 1;l13 14 13 5 1 5 4q;l13 9 13 6 2 6 4q;i3 0 3 5 1 5 4q;u17 4 17 8 5 8 5;18 17 17 6 1 6 5;14 17 14 14 9 14 4;z15 18 11 12 8 5 4;17 20 10 2 3 1 k;23 20 10 2 3 1 k;17 14 10 8 3 1 k;l18 13 10 18 1 5 g;l23 13 10 23 1 5 g;18 3 6 6 1 1 g>0,3,1*4;i24 26 16 4 1 4 5;25 26 17 1 5 1 5;b22 30 14 7 3 7 h;14 24 26 3 4 2 5;16 26 20 1 6 1 5;12 20 18 2 3 4 5;+36 0 34 1 16 1 h;+30 10 34 6 6 1 b;+30 13 34 6 1 1 h;+30 11 34 6 1 1 r;+3 0 32 4 9 3 h;+3 9 32 4 4 4 h;+3 10 31 4 2 1 C",
        "Ufo|Flying saucer|Летающая тарелка|40 40 c3c6ca 5c9440 e9c03f|i14 0 14 12 1 12 4;f14 0 14 12 1 12 9;n16 1 16 8 14 8 z;i12 13 12 16 2 16 5;b0 14 0 40 6 40 1;f0 19 0 40 2 40 3;d0 21 0 40 6 40 1;i11 25 11 18 1 18 5;o12 20 12 16 17 16 C;b0 14 0 40 6 40 1;f0 20 0 40 1 40 k;19 20 -1 2 2 2 rk;-1 20 19 2 2 2 rm;5 20 5 2 2 2 5q;11 20 1 2 2 2 bq;1 20 11 2 2 2 bq;f6 24 6 28 1 28 4;19 36 19 2 5 2 5;18 41 18 4 3 4 r;+16 0 18 6 7 3 h;+17 5 17 4 3 4 h;+17 6 16 4 1 1 k",
        "Satellite|Satellite|Спутник|66 24 2f62a8 cf9f35 c3c6ca|28 0 8 10 1 8 g;32 1 11 2 10 2 g;28 10 6 10 12 12 4;28 13 5 10 1 1 5;28 18 5 10 1 1 5;30 22 9 6 2 6 5;b27 24 6 12 4 12 h;32 24 11 2 7 2 5;32 30 11 2 2 2 r;24 15 11 4 2 2 5m;0 10 11 24 12 1 5m;1 11 10 4 4 1 1m>6,0,0*4;1 17 10 4 4 1 1m>6,0,0*4;z31 14 3 4 4 3 k;z32 15 2 2 2 1 C;l29 10 8 24 5 4 5;30 11 5 2 1 1 r;+36 11 5 1 1 1 e",
        "Drone|Quadcopter|Квадрокоптер|30 30 26262a db7a2b c3c6ca|10 4 9 10 4 12 1;11 7 10 8 2 10 4;12 5 7 6 3 2 5;14 4 5 3 3 3 k;14 5 4 1 1 1 C;l5 6 5 12 6 12 1q;l5 5 5 12 5 12 1q;4 4 4 3 4 3 1q;5 8 5 1 1 1 5q;0 9 5 11 1 1 5m;0 9 24 11 1 1 5m;5 9 0 1 1 11 5m;5 9 19 1 1 11 5m;9 0 7 1 1 16 5m;l9 0 11 11 4 11 5m;l9 0 18 11 4 18 5m;f0 7 0 11 1 11 4q;13 9 13 4 1 3 r;11 6 21 2 1 0 e;17 6 21 2 1 0 e",
        "PaperPlane|Paper plane|Бумажный самолётик|22 30 f2efe8 c3c6ca b5342e|8 0 13 6 1 8 g;10 1 16 2 4 3 g;10 8 4 2 1 25 2;10 7 8 2 1 21 2;10 6 12 2 1 17 2;10 5 16 2 1 13 2;10 4 20 2 1 9 2;9 9 2 1 1 27 1m;8 9 4 1 1 25 1m;7 10 6 1 1 23 1m;6 10 9 1 1 20 1m;5 10 11 1 1 18 1m;4 11 13 1 1 16 1m;3 11 16 1 1 13 1m;2 11 18 1 1 11 1m;1 12 20 1 1 9 1m;10 9 0 1 1 4 1m;10 8 3 2 1 2 2;8 10 28 1 1 1 5m;7 10 28 1 1 1 5m;6 11 28 1 1 1 5m;5 11 28 1 1 1 5m;4 11 28 1 1 1 5m;3 12 28 1 1 1 5m;2 12 28 1 1 1 5m;1 12 28 1 1 1 5m",
        "Parachute|Parachutist|Парашютист|34 34 b5342e f2efe8 2f62a8|15 0 14 2 7 4 5;18 0 14 2 7 4 5;14 0 13 3 2 5 k;18 0 13 3 2 5 k;14 7 14 7 9 4 5;l13 14 15 11 24 15 5;l21 14 15 23 24 15 5;14 9 18 7 6 2 o;14 11 13 7 1 1 k;o14 16 13 7 6 6 f;14 20 13 7 3 6 y;14 18 12 7 2 1 k;d0 38 0 34 14 34 1;d2 37 2 30 13 30 0;l14 16 16 2 38 16 h;l20 16 16 31 38 16 h;l17 17 14 16 38 2 h;l17 17 18 16 38 31 h;l14 16 14 6 38 6 h;l20 16 14 27 38 6 h;l14 16 18 6 38 27 h;l20 16 18 27 38 27 h;g0 37 0 34 16 34 4;i14 51 14 6 1 6 5",
        "Jet|Jet fighter|Реактивный истребитель|42 60 8d9096 484a50 b5342e|z17 5 10 8 8 42 1;z18 6 2 6 6 10 1;z19 7 -4 4 4 7 4;20 8 -8 2 2 5 5;14 5 20 14 6 30 1;z14 5 48 7 7 8 4m;z15 6 55 5 5 1 om;18 12 10 6 3 14 C;18 12 14 6 3 1 1;19 12 22 4 2 12 1;l14 7 22 0 7 44 1m>0,0,1*8;l14 7 28 2 7 46 1m>0,0,1*7;l14 7 36 6 7 46 1m;0 7 44 14 1 6 1m;l13 9 42 9 20 54 4m>0,0,1*7;9 18 52 2 3 6 5m;l14 7 50 4 7 58 1m>0,0,1*5;z1 6 36 2 2 12 hm;z5 4 32 3 3 14 hm;5 4 30 3 2 2 5m;6 6 38 1 1 4 gm;13 6 19 1 4 2 km;20 0 12 2 5 2 g;x20 0 10 2 5 5 k;15 0 40 2 5 2 gm;x14 0 38 2 5 5 km;!14 8 26 0 2 .5../5555/.55.;3 8 44 5 0 5 5m",
        "DaVinci|Leonardo's flying machine|Летательная машина Леонардо|66 40 c99a62 e6d7b4 6a452b|32 0 10 2 5 1 5k>0,0,0*1;28 0 14 1 8 1 5m;28 0 26 1 8 1 5m;28 0 14 1 1 13 5m;28 8 14 10 1 1 5;28 8 26 10 1 1 5;30 8 6 6 1 28 1;30 8 6 1 2 28 1m;32 9 2 2 1 38 1;30 9 12 1 9 1 5m;30 18 12 6 1 1 5;30 9 22 1 9 1 5m;30 18 22 6 1 1 5;l30 18 12 1 24 18 1m;l30 18 12 6 22 8 1m;l30 18 22 3 22 30 1m;l30 18 22 14 19 34 1m;l30 17 13 2 23 18 4m;l30 17 14 3 23 20 4m;l30 17 15 3 22 22 4m;l30 17 16 3 22 24 4m;l30 17 17 3 22 26 4m;l30 17 18 3 21 28 4m;l30 17 19 5 21 30 4m;l30 17 20 9 20 31 4m;l30 17 21 12 19 32 4m;l30 17 12 3 23 15 4m;l30 17 12 5 23 12 4m;l30 17 12 7 22 10 4m;l24 18 13 14 20 31 1m;l16 21 13 6 22 28 1m;l33 10 32 24 11 42 1m>0,0,0*1;26 11 34 14 1 8 4;25 11 41 16 1 1 1;33 10 32 1 2 10 1;+30 9 14 6 3 14 w;+o31 10 9 4 4 4 f;+31 12 9 4 2 4 r;x26 3 18 14 5 5 5;x25 4 19 16 3 3 1",
        "HangGlider|Hang glider|Дельтаплан|64 34 b5342e e9c03f 2f62a8|28 0 14 8 1 8 g;31 1 17 2 12 2 g;31 13 12 2 1 7 g;l31 22 2 1 24 28 k>0,0,0*1;l32 22 2 62 24 28 k;l31 22 2 1 24 28 1m;l31 22 4 2 24 28 1m;l31 22 6 4 24 28 1m;l31 22 8 6 24 28 4m;l31 22 10 8 24 28 4m;l31 22 12 10 24 28 1m;l31 22 14 12 24 28 1m;l31 22 16 14 24 28 1m;l31 22 18 16 24 28 4m;l31 22 20 18 24 28 4m;l31 22 22 20 24 28 1m;l31 22 24 21 24 28 1m;l31 22 26 23 24 28 1m;l31 22 28 25 24 28 4m;l31 22 3 2 24 28 1m;l31 22 5 3 24 28 1m;l31 22 7 5 24 28 1m;l31 22 9 7 24 28 4m;l31 22 11 9 24 28 4m;l31 22 13 11 24 28 1m;l31 22 15 13 24 28 1m;l31 22 17 15 24 28 1m;l31 22 19 17 24 28 4m;l31 22 21 19 24 28 4m;l31 22 23 21 24 28 1m;l31 22 25 22 24 28 1m;l31 22 27 24 24 28 1m;32 22 2 1 2 28 5;l31 23 14 24 13 12 gm;l31 23 16 24 13 12 gm;24 13 12 16 1 1 g;31 13 11 2 10 1 5;+29 14 12 6 4 16 5;+30 14 28 2 3 6 km;+o30 14 8 5 5 5 f;+30 16 7 5 3 6 y;+l29 16 12 26 14 12 5;+l35 16 12 38 14 12 5" };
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
