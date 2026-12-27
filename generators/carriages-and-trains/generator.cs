using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class RidesGenerator : IShapeGenerator
{
    public string Name => "Rides";
    public string DisplayName => Lang.L("Carriages, trains and boats", "Кареты, поезда и лодки");
    public string Description => Lang.L(
        "Things to ride in the size of the player: royal and pumpkin coaches, a cab, a stagecoach, covered and hay wagons, a caravan, Santa's sleigh, sled, rickshaw, wheelbarrow, bicycles, scooters, a motorcycle; a steam locomotive with a carriage, a tram, a handcar, a mine cart; rowing boat, gondola, canoe, submarine, swan boat; palanquin and chariot.",
        "На чём ездят, в рост игрока: королевская карета и карета-тыква, кэб, дилижанс, фургон, воз с сеном, кибитка, сани Деда Мороза, санки, рикша, тачка, велосипеды, самокат, мотороллер, мотоцикл; паровоз с вагоном, трамвай, дрезина, вагонетка; лодка, гондола, каноэ, подводная лодка, лодка-лебедь; паланкин и колесница.");

    public ShapeParameter[] Parameters => Common(RideThings, "Vehicle", "Транспорт", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, RideThings);

    static readonly string[] RideThings = {
        "Coach|Royal coach|Королевская карета|32 76 b5342e e9c03f cf9f35|e1 0 9 2 14 14 5m;e1 1 10 2 12 12 5m;1 6 10 1 1 12 5m;1 1 15 1 12 1 5m;l1 2.65 11.65 1 10.35 19.35 5m;l1 2.65 19.35 1 10.35 11.65 5m;x1 5 14 2 4 4 km;e1 0 49 2 18 18 5m;e1 1 50 2 16 16 5m;1 8 50 1 2 16 5m;1 1 57 1 16 2 5m;l1 3.25 52.25 1 13.75 62.75 5m;l1 3.25 62.75 1 13.75 52.25 5m;x1 7 56 2 4 4 km;3 6 15 26 2 2 k;3 8 57 26 2 2 k;14 8 15 4 2 43 W;14 10 26 4 3 3 k;14 10 50 4 3 3 k;7 11 28 18 2 24 3;6 13 26 20 2 28 1;5 15 25 22 20 30 1;5 14 25 22 1 30 5;5 23 25 22 1 30 5;4 15 34 1 19 10 2m;5 25 27 1 8 5 Cm;4 25 36 1 7 6 Cm;5 25 46 1 8 5 Cm;4 21 42 1 1 1 5m;4 17 36 1 4 4 5m;3 34 23 26 2 34 4;5 36 25 22 2 30 4;8 38 29 16 1 22 4;d13 39 37 6 4 6 5;15 43 39 2 3 2 5;14 44 39 4 1 2 5;o3 36 23 4 4 4 5m;o3 36 53 4 4 4 5m;3 25 24 2 5 2 zm;3 30 24 2 1 2 5m;8 25 24 16 8 1 C;8 25 55 16 8 1 C;7 13 9 18 2 12 3;7 15 16 18 9 4 4;7 15 11 18 3 6 4;7 22 16 18 1 4 5;8 11 4 16 6 2 1;10 8 15 2 5 3 km;9 11 6 2 2 5 1m;3 9 36 4 1 6 5m;6 9 38 1 4 2 5m;10 12 54 12 3 12 4;10 6 -6 2 2 22 Wm;10 8 -7 12 1 1 5",
        "PumpkinCoach|Pumpkin coach|Карета-тыква|34 64 db7a2b f2efe8 e9c03f|e2 0 7 2 14 14 5m;e2 1 8 2 12 12 5m;2 6 8 1 1 12 5m;2 1 13 1 12 1 5m;l2 2.65 9.65 2 10.35 17.35 5m;l2 2.65 17.35 2 10.35 9.65 5m;x2 5 12 2 4 4 km;e2 0 40 2 16 16 5m;e2 1 41 2 14 14 5m;2 7 41 1 1 14 5m;2 1 47 1 14 1 5m;l2 2.95 42.95 2 12.05 52.05 5m;l2 2.95 52.05 2 12.05 42.95 5m;x2 6 46 2 4 4 km;4 6 13 26 2 2 5;4 7 47 26 2 2 5;15 6 14 4 2 34 5;14 8 22 6 2 16 5;l5 8 13 5 14 18 5m;12 8 12 2 3 3 5m;o7 9 17 20 28 26 1;o4 9 19 16 26 22 2;o14 9 19 16 26 22 2;o9 9 15 16 26 18 2;o9 9 27 16 26 18 3;x3 17 24 28 13 13 0;x6 16 23 22 15 15 1;x3 17 24 28 13 13 C;x9 14 20 16 18 20 z;5 10 25 24 18 11 1;4 11 26 26 16 9 4;4 20 28 26 6 5 C;4 18 32 26 1 1 5;13 23 13 8 6 3 C;12 22 14 10 8 1 5;15 36 28 4 4 4 E;l16 40 29 20 44 33 E;l16 40 30 11 42 26 e;f8 12 18 18 1 24 5;l5 10 20 1 20 15 e;f0 19 13 4 4 4 e;l28 10 20 32 20 15 e;f30 19 13 4 4 4 e;10 11 5 14 2 9 3;10 13 11 14 6 2 4;10 13 7 14 2 5 4;+i15 15 7 4 6 4 h;+o15 21 7 4 4 4 f;+15 24 7 4 2 4 k",
        "Hansom|Hansom cab|Кэб «хэнсом»|28 54 26262a 7d221f cf9f35|e0 0 19 2 22 22 rm;e0 1 20 2 20 20 rm;0 10 20 1 2 20 rm;0 1 29 1 20 2 rm;l0 3.85 22.85 0 17.15 36.15 rm;l0 3.85 36.15 0 17.15 22.85 rm;x0 9 28 2 4 4 km;2 10 29 24 2 2 k;4 11 14 20 2 28 1;4 13 26 20 20 14 1;4 13 16 20 3 10 1;6 16 26 16 14 12 0;6 15 27 16 4 10 4;6 19 35 16 10 3 4;4 32 15 20 2 27 1;4 16 16 2 17 10 1m;4 18 18 2 11 7 0m;4 24 28 2 7 7 Cm;4 16 15 2 14 1 1m;4 13 14 20 9 1 1;5 14 13 18 6 1 3;9 26 41 10 2 6 4;9 28 45 10 8 2 1;8 13 40 12 1 6 5;l8 13 45 8 27 45 5m;3 24 16 1 4 3 zm;3 28 16 1 1 3 5m;l5 11 14 5 13 -10 Wm;l5 12 14 5 14 -10 Wm;+10 28 41 4 5 4 k",
        "Landau|Open carriage|Открытая коляска|28 62 24365f 7a4a2a cf9f35|e1 0 7 2 14 14 5m;e1 1 8 2 12 12 5m;1 6 8 1 1 12 5m;1 1 13 1 12 1 5m;l1 2.65 9.65 1 10.35 17.35 5m;l1 2.65 17.35 1 10.35 9.65 5m;x1 5 12 2 4 4 km;e1 0 39 2 18 18 5m;e1 1 40 2 16 16 5m;1 8 40 1 2 16 5m;1 1 47 1 16 2 5m;l1 3.25 42.25 1 13.75 52.75 5m;l1 3.25 52.75 1 13.75 42.25 5m;x1 7 46 2 4 4 km;3 6 13 22 2 2 k;3 8 47 22 2 2 k;12 8 14 4 2 34 k;12 10 26 4 1 14 k;7 11 24 14 2 18 1;5 13 18 18 2 34 1;5 15 16 18 5 38 1;6 15 18 16 9 34 0;6 15 18 16 3 34 3;6 17 18 16 4 8 4;6 21 18 16 5 2 4;6 17 42 16 4 8 4;6 21 49 16 6 3 4;5 20 16 18 5 2 1;5 20 52 18 8 2 1;5 20 44 1 6 8 1m;5 20 18 1 3 5 1m;4 15 29 1 7 9 3m;4 18 30 1 1 1 5m;5 19 16 18 1 1 5;l5 28 53 5 22 44 5m;3 9 30 4 1 7 5m;6 9 32 1 4 2 5m;6 26 46 16 3 9 k;6 28 50 16 2 6 k;6 13 6 16 2 10 3;6 15 11 16 4 4 4;6 19 14 16 6 2 4;7 11 2 14 6 2 1;3 21 14 2 4 2 zm;l12 7 13 12 8 -12 Wm;7 11 4 2 2 4 1m;12 8 -12 4 1 1 5",
        "Stagecoach|Stagecoach|Дилижанс Дикого Запада|30 74 b5342e e9c03f 6a452b|e1 0 8 2 16 16 4m;e1 1 9 2 14 14 4m;1 7 9 1 1 14 4m;1 1 15 1 14 1 4m;l1 2.95 10.95 1 12.05 20.05 4m;l1 2.95 20.05 1 12.05 10.95 4m;x1 6 14 2 4 4 km;e1 0 48 2 20 20 4m;e1 1 49 2 18 18 4m;1 9 49 1 2 18 4m;1 1 57 1 18 2 4m;l1 3.55 51.55 1 15.45 63.45 4m;l1 3.55 63.45 1 15.45 51.55 4m;x1 8 56 2 4 4 km;3 7 15 24 2 2 W;3 9 57 24 2 2 W;13 9 16 4 2 42 W;13 11 26 4 2 4 k;13 11 50 4 2 4 k;5 13 24 20 3 32 5;4 16 22 22 18 36 1;6 18 24 18 14 32 0;4 16 22 22 1 36 4;4 24 22 22 1 36 4;4 26 25 1 7 7 0m;4 26 48 1 7 7 0m;4 26 25 1 3 7 9m;4 26 48 1 3 7 9m;3 17 36 1 16 9 2m;3 26 37 1 6 7 0m;3 21 43 1 1 1 5m;4 18 27 1 4 5 4m;4 18 48 1 4 5 4m;3 34 20 24 2 40 5;3 36 22 1 3 34 km;3 38 22 24 1 1 k;5 36 24 9 7 12 w;15 36 25 9 5 10 E;6 36 38 8 6 8 O;16 36 38 8 8 12 w;5 42 28 9 1 1 k;16 40 40 8 1 1 k;6 20 12 18 2 9 5;6 22 18 18 7 4 4;5 13 9 20 8 2 5;5 15 11 2 6 10 5m;4 13 56 22 1 12 5;5 14 60 20 9 7 Y;4 22 23 1 3 2 zm;3 10 38 3 1 6 km;5 10 40 1 3 2 km;l13 8 15 13 9 -10 Wm",
        "Wagon|Covered wagon|Фургон переселенцев|32 66 f2efe8 9a6a3f 6a452b|e1 0 6 2 16 16 5m;e1 1 7 2 14 14 5m;1 7 7 1 1 14 5m;1 1 13 1 14 1 5m;l1 2.95 8.95 1 12.05 18.05 5m;l1 2.95 18.05 1 12.05 8.95 5m;x1 6 12 2 4 4 km;e1 0 40 2 20 20 5m;e1 1 41 2 18 18 5m;1 9 41 1 2 18 5m;1 1 49 1 18 2 5m;l1 3.55 43.55 1 15.45 55.45 5m;l1 3.55 55.45 1 15.45 43.55 5m;x1 8 48 2 4 4 km;3 7 13 26 2 2 5;3 9 49 26 2 2 5;14 8 10 4 2 44 5;5 12 6 22 2 52 4;5 14 6 22 7 52 4;6 14 8 20 7 48 0;5 15 6 22 1 52 5;5 18 6 22 1 52 5;4 12 12 1 10 2 5m;4 12 30 1 10 2 5m;4 12 48 1 10 2 5m;z4 10 4 24 34 56 1;z6 12 3 20 30 58 0;4 10 4 24 11 56 0;5 12 6 22 2 52 4;5 14 6 22 7 52 4;6 14 8 20 7 48 0;4 21 14 1 8 1 3m>0,0,10*4;z4 10 13 24 34 1 9;z4 10 31 24 34 1 9;z4 10 49 24 34 1 9;z6 12 3 20 30 58 0;6 14 6 20 7 52 0;5 12 6 22 9 1 4;5 12 57 22 9 1 4;5 12 6 22 2 52 4;4 12 24 1 9 6 5m;x1 13 24 3 7 7 9m;+7 14 40 8 8 10 w;+17 14 36 7 6 8 H;+16 14 46 8 10 8 l;6 16 9 20 2 6 5;l14 8 13 14 9 -10 5m;+27 5 38 3 5 5 G",
        "Vardo|Gypsy caravan|Цыганская кибитка|34 60 35602f e9c03f b5342e|e2 0 5 2 16 16 5m;e2 1 6 2 14 14 5m;2 7 6 1 1 14 5m;2 1 12 1 14 1 5m;l2 2.95 7.95 2 12.05 17.05 5m;l2 2.95 17.05 2 12.05 7.95 5m;x2 6 11 2 4 4 km;e2 0 36 2 20 20 5m;e2 1 37 2 18 18 5m;2 9 37 1 2 18 5m;2 1 45 1 18 2 5m;l2 3.55 39.55 2 15.45 51.45 5m;l2 3.55 51.45 2 15.45 39.55 5m;x2 8 44 2 4 4 km;4 7 12 26 2 2 W;4 9 45 26 2 2 W;10 9 12 2 3 2 Wm;10 11 45 2 1 2 Wm;8 12 6 18 2 48 4;6 14 10 22 16 42 1;4 22 10 26 10 42 1;8 15 11 18 17 40 0;4 22 10 26 1 42 4;6 14 10 1 1 42 4m;4 31 9 26 1 44 4;z3 26 6 28 16 50 2;3 20 6 28 12 50 0;6 14 10 22 16 42 1;4 22 10 26 10 42 1;4 22 10 26 1 42 4;4 31 8 26 1 46 4;4 24 16 1 6 8 Cm;4 23 15 1 8 1 4m;4 23 24 1 8 1 4m;4 23 15 1 1 10 4m;4 24 36 1 6 8 Cm;4 23 35 1 8 1 4m;4 23 44 1 8 1 4m;4 23 35 1 1 10 4m;6 15 16 1 5 30 3m;6 16 19 1 2 2 4m>0,0,8*4;11 14 9 12 17 1 5;12 15 8 5 15 1 4;17 15 8 5 15 1 4;13 23 7 3 5 1 C;18 23 7 3 5 1 C;12 32 9 10 5 1 C;l12 2 0 12 14 6 wm;12 5 1 10 1 2 w>0,4,2*3;6 14 5 4 6 1 4m;8 13 4 18 1 6 4;24 40 38 3 9 3 k;23 48 37 5 1 5 k;l14 7 12 14 8 -12 Wm;+7 24 8 2 4 2 r;+25 24 8 2 4 2 r;7 23 8 3 1 2 4;24 23 8 3 1 2 4;+l16 32 52 16 22 54 w",
        "FarmCart|Farm cart|Деревенская телега|26 52 9a6a3f 6a452b 484a50|e0 0 7 2 14 14 4m;e0 1 8 2 12 12 4m;0 6 8 1 1 12 4m;0 1 13 1 12 1 4m;l0 2.65 9.65 0 10.35 17.35 4m;l0 2.65 17.35 0 10.35 9.65 4m;x0 5 12 2 4 4 km;e0 0 31 2 14 14 4m;e0 1 32 2 12 12 4m;0 6 32 1 1 12 4m;0 1 37 1 12 1 4m;l0 2.65 33.65 0 10.35 41.35 4m;l0 2.65 41.35 0 10.35 33.65 4m;x0 5 36 2 4 4 km;2 6 13 22 2 2 4;2 6 37 22 2 2 4;11 6 10 4 2 32 4;3 9 4 20 1 44 1;4 9 4 1 1 44 2>4,0,0*5;3 10 4 1 3 44 3m;l3 12 4 1 19 2 1m;l3 12 47 1 19 49 1m;l3 12 18 1 18 18 1m;l3 12 33 1 18 33 1m;1 18 2 1 1 48 1m;2 15 3 1 1 46 1m;l6 8 5 5 10 -14 4m;4 10 -14 18 1 1 4;+o5 10 8 9 9 9 H;+o13 10 9 9 8 9 l;+9 18 11 2 2 2 l;+17 17 12 2 2 2 l;+5 10 22 16 5 10 y;+7 15 24 12 2 7 y;+4 10 36 8 7 8 w;+14 10 35 8 6 9 l;+15 16 36 3 3 3 r;+18 16 38 3 3 3 r;+15 16 40 3 3 3 e",
        "HayCart|Hay wagon|Воз с сеном|34 60 d9b84a 9a6a3f 6a452b|e3 0 6 2 16 16 5m;e3 1 7 2 14 14 5m;3 7 7 1 1 14 5m;3 1 13 1 14 1 5m;l3 2.95 8.95 3 12.05 18.05 5m;l3 2.95 18.05 3 12.05 8.95 5m;x3 6 12 2 4 4 km;e3 0 38 2 16 16 5m;e3 1 39 2 14 14 5m;3 7 39 1 1 14 5m;3 1 45 1 14 1 5m;l3 2.95 40.95 3 12.05 50.05 5m;l3 2.95 50.05 3 12.05 40.95 5m;x3 6 44 2 4 4 km;5 7 13 24 2 2 5;5 7 45 24 2 2 5;15 7 12 4 2 36 5;6 10 4 22 2 52 4;l6 12 4 2 24 2 4m;l6 12 55 2 24 57 4m;l6 12 20 2 22 20 4m;l6 12 38 2 22 38 4m;2 22 3 1 1 54 4m;4 17 4 1 1 52 4m;5 12 5 24 6 50 1;3 18 4 28 8 52 1;2 24 6 30 5 48 2;4 29 8 26 5 44 1;7 34 12 20 4 36 2;11 38 18 12 3 24 1;3 16 12 1 6 1 3m>0,0,9*4;5 30 7 24 1 1 3;8 35 11 18 1 1 3;2 26 14 1 3 1 1m>0,0,8*4;+l22 40 26 30 52 14 w;+28 52 14 5 1 1 G;+28 53 14 1 3 1 G>2,0,0*3;+l12 40 34 12 44 34 b;+11 40 32 4 2 6 b;+11 42 36 4 5 3 r;+12 47 36 4 4 4 f;+10 50 35 7 1 6 l;+12 51 36 4 2 4 l;l12 8 13 12 9 -12 5m;12 9 -12 10 1 1 5",
        "SantaSleigh|Santa's sleigh|Сани Деда Мороза|30 58 b5342e e9c03f f2efe8|2 0 8 2 2 44 4m;2 2 4 2 2 4 4m;2 4 1 2 3 4 4m;2 7 0 2 4 2 4m;2 11 1 2 2 3 4m;2 2 14 2 6 2 4m;2 2 42 2 6 2 4m;2 7 14 26 1 2 4;2 7 42 26 1 2 4;4 8 10 22 2 40 3;3 10 8 24 5 46 1;3 15 8 24 3 6 1;3 18 6 24 4 4 1;3 22 5 24 3 3 1;4 25 4 22 1 3 4;3 15 40 24 6 15 1;3 21 44 24 5 12 1;3 26 48 24 4 9 1;5 12 11 20 14 32 0;5 12 11 20 1 32 W;5 12 30 20 6 9 4;5 18 38 20 9 3 4;4 30 49 22 1 8 4;3 15 14 24 1 26 4;3 12 14 1 2 26 4m;2 14 20 1 1 1 5m>0,0,6*4;+o6 20 42 18 18 14 r;+i12 34 46 7 4 7 h;+7 13 13 7 7 7 e;+10 13 13 1 7 7 r;+16 13 14 7 5 6 b;+19 13 14 1 5 6 y;+8 20 14 5 4 5 y;+10 20 14 1 4 5 r;+17 18 15 4 4 4 v;+12 38 48 6 5 3 b;+14 38 48 2 5 3 y;+11 36 49 1 7 1 r;+11 43 48 1 1 2 h;l8 15 8 8 14 -8 5m",
        "Sled|Little sled|Санки|12 28 9a6a3f b5342e e9c03f|1 0 4 1 1 22 4m;1 1 2 1 1 3 4m;1 2 1 1 2 2 4m;1 4 2 1 2 1 4m;1 1 7 1 4 1 4m;1 1 20 1 4 1 4m;1 5 7 10 1 1 1;1 5 20 10 1 1 1;1 6 4 1 1 22 1m>2,0,0*2;5 6 4 2 1 22 1;1 6 2 10 1 2 1;+l2 7 2 5 3 -8 h;+l9 7 2 6 3 -8 h;+4 3 -9 4 1 1 h;+2 7 16 8 5 8 2;+2 9 15 8 1 10 b;+5 7 16 1 5 9 b",
        "Rickshaw|Rickshaw|Рикша|26 52 b5342e e9c03f 26262a|e1 0 24 2 20 20 4m;e1 1 25 2 18 18 4m;1 9 25 1 2 18 4m;1 1 33 1 18 2 4m;l1 3.55 27.55 1 15.45 39.45 4m;l1 3.55 39.45 1 15.45 27.55 4m;x1 8 32 2 4 4 5m;3 9 33 20 2 2 5;5 11 24 16 3 18 1;5 14 32 16 4 10 3;6 18 32 14 3 10 4;5 14 40 16 16 3 1;5 18 30 2 5 11 1m;6 21 38 14 8 2 4;7 11 18 12 1 8 5;x4 26 24 18 14 20 1;x5 26 26 16 12 16 0;4 22 22 18 8 24 0;5 14 40 16 16 3 1;5 18 30 2 5 11 1m;6 18 32 14 3 10 4;6 21 38 14 8 2 4;l5 22 40 4 32 30 5m;4 32 24 18 1 1 4>0,4,5*2;l5 12 26 5 15 -4 Wm;l5 11 26 5 14 -4 Wm;5 14 -4 16 1 1 W;5 0 20 1 11 1 5m;+7 21 33 5 3 4 y;+4 27 23 1 5 2 rm",
        "Wheelbarrow|Wheelbarrow|Тачка|16 34 5c9440 9a6a3f 26262a|x7 0 1 2 8 8 5;x6 3 4 4 2 2 G;l4 4 4 2 10 30 4m;l4 3 4 2 9 30 4m;2 8 28 2 2 6 5m;3 0 22 1 8 2 5m;3 0 25 1 8 1 5m;3 7 9 10 1 14 1;2 8 8 12 2 17 1;1 10 7 14 2 20 1;0 12 6 16 1 22 3;2 10 9 12 3 17 0;2 9 9 12 2 16 N;+3 11 10 10 2 13 N;+4 13 11 4 3 4 r;+9 13 12 4 4 4 y;+5 13 17 4 3 4 p;+10 13 18 3 2 3 v;+5 12 15 1 2 1 e;+l12 13 21 12 25 24 w;+11 24 23 3 1 1 w;+7 13 14 2 2 2 e",
        "Bicycle|Bicycle|Велосипед|14 34 2f62a8 7a4a2a c3c6ca|e6 0 0 1 13 13 k;e6 1 1 1 11 11 5;e6 0 20 1 13 13 k;e6 1 21 1 11 11 5;6 6 1 1 1 11 G;6 1 6 1 11 1 G;6 6 21 1 1 11 G;6 1 26 1 11 1 G;l6 6 26 6 5 15 1;l6 5 15 6 15 9 1;l6 5 15 6 15 19 1;l6 15 19 6 15 9 1;l6 14 9 6 6 6 1;l6 6 26 6 14 19 1;6 15 19 1 3 1 5;4 18 17 5 1 6 4;6 15 9 1 5 1 5;2 20 8 10 1 1 5;2 20 9 1 1 3 km;x5 4 14 3 3 3 5;4 3 13 1 1 3 k;8 5 15 1 1 3 k;5 14 24 3 1 8 5;l5 7 26 5 13 28 5m;+4 15 24 5 4 7 l;+5 19 25 3 1 5 e;+5 15 3 4 1 6 5;+4 16 2 6 4 5 l;+5 20 3 1 2 1 r;+7 20 4 1 2 1 y;6 8 -1 1 5 1 5;3 0 26 3 1 1 5",
        "PennyFarthing|Penny-farthing|Пенни-фартинг|12 34 26262a 7a4a2a cf9f35|e5 0 0 1 24 24 1;e5 1 1 1 22 22 5;5 11 1 1 1 22 5;5 1 11 1 22 1 5;l5 4 4 5 19 19 5;l5 19 4 5 4 19 5;x4 10 10 3 4 4 1;e5 0 24 1 9 9 1;5 4 25 1 1 7 5;5 1 28 1 7 1 5;l5 12 11 5 25 12 1;l5 25 12 5 24 20 1;l5 24 20 5 5 28 1;3 25 12 5 1 5 4;1 24 9 9 1 1 1;l5 24 10 5 25 12 1;1 23 9 1 2 1 4m;2 11 9 2 1 2 1;7 11 12 2 1 2 1;4 0 26 1 1 1 1",
        "Tricycle|Child's tricycle|Трёхколёсный велосипед|16 22 b5342e f2efe8 2f62a8|e7 0 0 2 9 9 k;e7 1 1 2 7 7 4;7 4 1 2 1 7 4;7 1 4 2 7 1 4;x4 4 4 8 1 1 G;3 4 3 2 1 3 5;11 4 3 2 1 3 5;e2 0 14 2 7 7 km;e2 1 15 2 5 5 4m;2 3 17 12 1 1 G;l7 5 17 7 12 6 1>1,0,0*2;7 8 4 2 8 2 1;3 16 4 10 1 1 G;2 16 4 2 1 1 5m;6 10 13 4 1 5 5;7 6 14 2 4 2 1;4 4 16 8 1 5 1;+7 14 2 2 2 2 z;+2 13 5 1 3 1 ym",
        "Kick|Kick scooter|Самокат|10 24 2f8f8c 26262a c3c6ca|x4 0 0 2 5 5 k;x4 0 18 2 5 5 k;4 2 1 2 1 1 G;4 2 20 2 1 1 G;3 3 5 4 1 14 1;3 4 6 4 0 12 4;4 3 2 2 3 4 1;l4 5 2 4 18 4 5>1,0,0*2;1 18 4 8 1 1 4;1 18 4 1 1 1 rm;3 5 18 4 1 4 5;+0 16 4 1 2 1 em;2 0 13 2 3 1 5",
        "Moped|Motor scooter|Мотороллер|16 34 7fb2d0 f2efe8 26262a|x6 0 1 3 9 9 k;x6 2 3 3 5 5 G;x6 0 23 3 9 9 k;x6 2 25 3 5 5 G;5 6 0 5 3 8 1;5 7 -1 5 1 9 1;3 5 8 9 13 2 1;2 7 8 11 8 1 2;3 4 9 9 2 10 1;4 6 10 7 0 8 5;3 4 18 9 9 10 1;x3 6 20 9 9 12 1;3 7 20 9 2 12 1;2 6 20 1 4 6 4;12 6 20 1 4 6 4;5 15 16 5 2 14 4;5 15 17 5 2 6 5;5 13 17 5 2 12 1;6 17 6 3 4 3 1;6 18 5 3 3 1 z;1 20 7 13 1 1 G;0 20 7 2 1 1 5;13 20 7 2 1 1 5;+2 21 7 1 4 1 G;+1 24 7 3 2 1 C;+12 21 7 1 4 1 G;+11 24 7 3 2 1 C;5 17 28 5 1 5 G;+4 18 27 7 5 6 w;6 9 32 3 2 1 r;4 0 15 1 4 1 5;l10 4 16 13 0 17 5",
        "Motorbike|Motorcycle|Мотоцикл|16 42 b5342e 26262a c3c6ca|x6 0 1 3 12 12 k;x6 3 4 3 6 6 5;x6 0 28 3 12 12 k;x6 3 31 3 6 6 5;5 5 6 1 1 1 5m;l5 6 7 5 20 14 5;l9 6 7 9 20 14 5;5 11 2 5 1 9 1;5 5 15 5 8 12 K;4 6 17 7 3 7 5;4 10 18 7 1 5 G;5 13 14 5 5 11 1;4 14 15 7 3 9 1;6 17 15 3 1 8 2;5 13 24 5 3 13 4;4 15 25 7 1 6 4;5 10 24 5 3 8 1;5 12 31 5 2 8 1;6 14 38 3 2 1 r;x5 15 9 5 5 4 5;6 16 8 3 3 1 z;1 21 14 13 1 1 5;0 21 15 3 1 2 4;12 21 15 3 1 2 4;+1 22 13 1 2 1 5;+13 22 13 1 2 1 5;11 4 20 1 2 18 5;11 4 36 1 2 5 5;3 4 24 2 1 1 5;l4 5 22 1 0 23 5;l6 6 33 5 13 28 5;l9 6 33 9 13 28 5",
        "Locomotive|Steam locomotive|Паровоз|34 88 26262a b5342e cf9f35|3 0 -4 2 2 96 Sm;0 -1 0 34 1 2 W>0,0,8*11;0 -1 88 34 1 2 W;e3 2 9 2 10 10 4m;3 6 10 1 1 8 4m;3 3 13 1 8 1 4m;l3 4.05 11.05 3 8.95 15.95 4m;l3 4.05 15.95 3 8.95 11.05 4m;x3 5 12 2 4 4 km;e3 2 20 2 16 16 4m;e3 3 21 2 14 14 4m;3 9 21 1 1 14 4m;3 3 27 1 14 1 4m;l3 4.95 22.95 3 14.05 32.05 4m;l3 4.95 32.05 3 14.05 22.95 4m;x3 8 26 2 4 4 km;e3 2 38 2 16 16 4m;e3 3 39 2 14 14 4m;3 9 39 1 1 14 4m;3 3 45 1 14 1 4m;l3 4.95 40.95 3 14.05 50.05 4m;l3 4.95 50.05 3 14.05 40.95 4m;x3 8 44 2 4 4 km;e3 2 56 2 16 16 4m;e3 3 57 2 14 14 4m;3 9 57 1 1 14 4m;3 3 63 1 14 1 4m;l3 4.95 58.95 3 14.05 68.05 4m;l3 4.95 68.05 3 14.05 58.95 4m;x3 8 62 2 4 4 km;2 8 26 1 2 42 5m;5 6 8 24 2 74 K;5 11 6 24 2 78 1;4 13 8 1 1 50 4m;z8 13 10 18 18 48 1;z8 13 8 18 18 2 K;z10 15 7 14 14 1 1;16 21 6 2 2 1 5;z8 13 22 18 18 1 5;z8 13 38 18 18 1 5;z8 13 54 18 18 1 5;i14 30 13 6 9 6 1;i13 38 12 8 2 8 1;i12 40 11 10 1 10 5;d14 30 27 6 5 6 5;d13 30 43 8 6 8 1;i16 35 45 2 2 2 5;i19 30 52 2 4 2 5;5 13 58 24 24 22 1;7 14 62 20 21 20 0;5 26 62 1 8 6 Cm;5 26 71 1 8 6 Cm;9 28 58 6 6 1 C;19 28 58 6 6 1 C;3 37 55 28 2 30 4;6 39 57 22 2 26 4;9 41 60 16 1 20 4;5 13 57 24 1 1 4;9 15 62 16 10 1 k;14 17 63 6 5 1 o;3 8 4 28 5 2 4;5 9 2 3 3 2 5m;5 2 -2 24 1 6 4;l5 6 3 5 2 -3 4>3,0,0*9;13 31 6 8 6 5 k;14 32 5 6 4 1 z;4 18 9 3 1 46 5m;4 14 80 26 2 6 K",
        "Carriage|Railway carriage|Пассажирский вагон|34 84 35602f e6d7b4 cf9f35|3 0 -2 2 2 88 Sm;0 -1 0 34 1 2 W>0,0,8*11;e3 2 9 2 10 10 Gm;3 6 10 1 1 8 Gm;3 3 13 1 8 1 Gm;l3 4.05 11.05 3 8.95 15.95 Gm;l3 4.05 15.95 3 8.95 11.05 Gm;x3 5 12 2 4 4 km;e3 2 21 2 10 10 Gm;3 6 22 1 1 8 Gm;3 3 25 1 8 1 Gm;l3 4.05 23.05 3 8.95 27.95 Gm;l3 4.05 27.95 3 8.95 23.05 Gm;x3 5 24 2 4 4 km;e3 2 53 2 10 10 Gm;3 6 54 1 1 8 Gm;3 3 57 1 8 1 Gm;l3 4.05 55.05 3 8.95 59.95 Gm;l3 4.05 59.95 3 8.95 55.05 Gm;x3 5 56 2 4 4 km;e3 2 65 2 10 10 Gm;3 6 66 1 1 8 Gm;3 3 69 1 8 1 Gm;l3 4.05 67.05 3 8.95 71.95 Gm;l3 4.05 71.95 3 8.95 67.05 Gm;x3 5 68 2 4 4 km;5 5 8 24 3 24 k;5 5 52 24 3 24 k;4 10 0 26 2 84 k;4 12 6 26 24 72 1;6 13 7 22 22 70 0;4 21 6 26 1 72 5;4 33 6 26 1 72 5;4 12 6 26 1 72 5;4 23 10 1 9 7 Cm>0,0,9.5*7;4 28 10 1 1 7 4m>0,0,9.5*7;8 14 9 6 8 4 r>0,0,9*7;20 14 9 6 8 4 r>0,0,9*7;4 13 40 1 7 6 4m;3 36 -1 28 2 86 K;5 38 -1 24 2 86 K;9 40 -1 16 2 86 k;12 42 8 10 1 68 k;4 12 0 1 9 1 5m;4 21 0 26 1 1 5;5 12 0 1 9 1 5>2,0,0*4;22 12 0 1 9 1 5>2,0,0*4;4 21 0 1 1 6 5m;4 12 0 1 24 1 5m;13 13 5 8 18 1 W;15 23 5 4 6 1 C;4 12 83 1 24 1 5m;4 21 83 26 1 1 5;5 12 83 1 9 1 5>2,0,0*12;4 21 78 1 1 6 5m;13 4 -1 8 6 3 k;14 32 -1 6 4 2 z",
        "Tram|Old tram|Старый трамвай|32 76 b5342e f2efe8 cf9f35|4 0 -2 2 2 80 Sm;0 -1 -2 32 1 80 g;e4 2 19 2 10 10 Gm;4 6 20 1 1 8 Gm;4 3 23 1 8 1 Gm;l4 4.05 21.05 4 8.95 25.95 Gm;l4 4.05 25.95 4 8.95 21.05 Gm;x4 5 22 2 4 4 km;e4 2 47 2 10 10 Gm;4 6 48 1 1 8 Gm;4 3 51 1 8 1 Gm;l4 4.05 49.05 4 8.95 53.95 Gm;l4 4.05 53.95 4 8.95 49.05 Gm;x4 5 50 2 4 4 km;4 5 8 24 3 60 k;3 8 4 26 2 68 k;3 10 4 26 12 68 1;3 22 4 26 13 68 4;5 11 6 22 23 64 0;3 21 4 26 1 68 5;3 24 8 1 9 7 Cm>0,0,9*7;5 24 4 6 9 1 C;13 24 4 6 9 1 C;21 24 4 6 9 1 C;5 24 71 6 9 1 C;13 24 71 6 9 1 C;21 24 71 6 9 1 C;2 35 2 28 2 72 K;4 37 6 24 2 64 K;8 39 12 16 2 52 h;l15 41 38 15 52 54 k;l16 41 38 16 52 54 k;12 52 54 8 1 1 k;13 14 3 6 4 1 z;12 13 2 8 1 1 5;10 36 0 12 4 3 k;!11 37 -1 1 0 yy..y..yy./.y..y.y..y/yy..y..yy.;3 10 8 1 22 7 3m;2 12 10 1 1 1 5m;2 8 5 28 1 3 w;7 11 12 6 9 4 w>0,0,9*6;19 11 12 6 9 4 w>0,0,9*6;5 8 0 22 2 4 k",
        "Handcar|Railway handcar|Дрезина|30 34 9a6a3f b5342e 26262a|3 0 -4 2 2 42 Sm;0 -1 -2 30 1 3 W>0,0,8*5;e3 2 3 2 10 10 5m;3 6 4 1 1 8 5m;3 3 7 1 8 1 5m;l3 4.05 5.05 3 8.95 9.95 5m;l3 4.05 9.95 3 8.95 5.05 5m;x3 5 6 2 4 4 km;e3 2 21 2 10 10 5m;3 6 22 1 1 8 5m;3 3 25 1 8 1 5m;l3 4.05 23.05 3 8.95 27.95 5m;l3 4.05 27.95 3 8.95 23.05 5m;x3 5 24 2 4 4 km;3 9 2 24 2 30 1;3 9 2 24 1 30 3;4 11 3 1 1 28 1>3,0,0*8;11 11 13 2 14 2 4;17 11 13 2 14 2 4;11 11 19 2 14 2 4;17 11 19 2 14 2 4;l12 25 14 12 13 13 0;11 24 15 8 2 4 5;l15 22 6 15 27 28 5;l14 22 6 14 27 28 5;9 22 5 12 1 1 1;9 27 28 12 1 1 1;+5 12 24 6 5 6 K;+20 12 4 5 4 5 z;+21 16 5 3 2 3 5",
        "MineCart|Mine cart|Шахтная вагонетка|22 30 8d9096 9a6a3f 484a50|4 0 -2 1 2 34 Sm;0 -1 0 22 1 3 4>0,0,9*4;x3 2 4 2 6 6 5m;x3 2 20 2 6 6 5m;5 4 6 12 2 2 k;5 4 22 12 2 2 k;4 7 3 14 2 24 5;3 9 2 16 4 26 1;2 13 1 18 5 28 1;1 18 0 20 1 30 5;3 11 2 16 8 26 0;3 11 2 16 5 26 n;1 9 8 20 9 1 5;1 9 21 20 9 1 5;2 10 1 1 1 1 7m;+d3 15 3 16 6 24 K;+5 18 6 3 3 3 y;+12 19 8 3 3 3 y;+8 20 14 4 3 3 y;+4 18 18 3 3 3 C;+13 18 19 3 4 3 C;+9 20 9 2 2 2 r;+6 19 22 3 2 3 G;l16 19 20 20 30 24 w;l18 31 20 21 28 28 G",
        "RowBoat|Rowing boat|Лодка с вёслами|24 52 2f62a8 f2efe8 9a6a3f|8 0 8 8 2 36 3;6 2 5 12 2 42 1;4 4 3 16 2 46 1;3 6 2 18 2 47 1;3 8 1 18 1 48 4;6 4 7 12 5 39 0;5 6 5 14 3 43 0;8 3 8 8 1 36 5;8 6 1 8 3 1 1;10 5 0 4 4 1 1;10 8 -1 4 2 2 4;9 8 0 6 1 1 4;4 6 0 3 3 3 0m;3 8 1 2 1 2 0m;4 8 1 2 1 2 4m;4 7 14 16 1 5 5;4 7 27 16 1 5 5;4 7 42 16 1 5 5;+l5 9 24 -6 5 20 5;+-8 4 18 3 1 4 5;+l18 9 24 29 5 20 5;+27 4 18 3 1 4 5;+f10 8 38 5 1 5 l;+7 4 34 4 2 4 r",
        "Gondola|Gondola|Гондола|18 92 26262a b5342e cf9f35|6 0 24 6 1 44 1;5 1 16 8 1 60 1;4 2 12 10 2 68 1;4 4 8 10 2 76 1;5 4 14 8 3 64 0;5 3 18 8 1 56 4;6 5 4 6 3 5 1;7 7 2 4 4 3 1;8 10 1 2 8 2 1;8 12 0 2 7 1 5;8 12 -1 2 1 2 5>0,2,0*4;6 5 82 6 3 5 1;7 8 86 4 4 2 1;8 11 87 2 5 2 1;4 6 8 10 1 76 5;5 6 14 8 1 64 0;5 4 40 8 4 8 4;5 8 46 8 5 3 4;4 8 40 1 3 7 5m;5 5 30 8 1 4 4;6 6 74 6 1 8 w;+7 7 77 1 6 2 k;+10 7 77 1 6 2 k;+7 13 77 4 7 2 h;+7 15 76 4 1 1 k;+7 17 76 4 1 1 k;+7 20 76 4 4 4 f;+6 23 75 6 1 6 l;+7 24 76 4 1 4 l;+7 24 76 4 0 4 r;+l3 16 76 -2 0 82 w;+l3 17 76 3 22 74 w;+11 16 75 3 1 3 h;+4 16 74 3 1 4 h",
        "Canoe|Canoe|Каноэ|14 52 b5342e f2efe8 9a6a3f|4 0 8 6 1 36 1;3 1 5 8 1 42 1;2 2 4 10 2 44 1;4 1 8 6 1 36 5;3 2 6 8 3 40 0;2 4 4 10 1 44 4;3 4 6 8 1 40 0;5 1 2 4 4 4 1;6 2 1 2 6 2 1;6 6 0 2 3 2 1;5 1 46 4 4 4 1;6 2 49 2 6 2 1;6 6 50 2 3 2 1;5 5 2 4 1 3 4;5 5 47 4 1 3 4;3 4 14 8 1 3 5;3 4 34 8 1 3 5;1 3 18 1 1 1 4m>0,0,4*4;1 3 10 1 1 2 ym;1 3 40 1 1 2 ym;+l3 5 16 11 5 38 5;+10 5 37 4 1 5 5;+1 5 13 3 1 5 5",
        "Submarine|Submarine|Подводная лодка|26 62 e9c03f b5342e cf9f35|4 0 14 3 1 32 5m;4 1 18 2 4 2 5m;4 1 40 2 4 2 5m;o3 2 0 20 20 60 1;z3 2 12 20 20 34 1;z5 5 1 14 14 3 5;z6 6 0 12 12 2 C;z3 2 11 20 20 1 5;z3 2 46 20 20 1 5;x2 9 17 22 7 7 5;x1 10 18 24 5 5 C;x2 9 29 22 7 7 5;x1 10 30 24 5 5 C;8 21 20 10 8 16 4;8 28 19 10 1 18 5;x7 23 23 12 4 4 C;x7 23 30 12 4 4 C;12 29 24 2 9 2 5;12 37 21 2 2 5 5;12 37 20 2 2 1 C;9 29 30 1 4 1 5;9 32 26 1 1 4 5;12 14 58 2 9 5 4;12 0 58 2 9 5 4;0 10 56 26 2 5 4;z11 9 59 4 4 5 5;12 5 63 2 12 1 5;7 10 63 12 2 1 5",
        "Palanquin|Palanquin|Паланкин|26 74 7d221f e9c03f cf9f35|3 10 0 2 2 74 wm;3 10 0 2 2 2 5m;3 10 72 2 2 2 5m;4 0 22 2 8 2 5m;4 0 50 2 8 2 5m;3 8 20 20 3 34 1;3 11 20 20 1 34 5;4 12 21 2 18 2 5m;4 12 51 2 18 2 5m;4 12 21 18 5 1 4;4 12 21 1 6 32 4m;5 12 24 16 4 28 1;5 16 44 16 8 6 4;5 13 25 16 3 24 4;3 30 19 20 2 36 1;a4 32 20 18 0 0 1;5 32 22 16 3 30 1;7 35 25 12 2 24 1;10 37 29 6 2 16 1;o11 39 35 4 5 4 5;2 28 18 22 2 1 5;2 28 55 22 2 1 5;2 28 18 1 2 38 5m;2 26 20 1 2 1 5m>0,0,4*9;4 16 22 1 14 4 rm;4 16 48 1 14 4 rm;o2 30 17 3 3 3 5m;o2 30 54 3 3 3 5m;+7 16 30 5 3 5 y;+14 16 30 5 3 5 v",
        "Chariot|War chariot|Колесница|28 36 b5342e cf9f35 6a452b|e0 0 11 2 18 18 4m;e0 1 12 2 16 16 4m;0 8 12 1 2 16 4m;0 1 19 1 16 2 4m;l0 3.25 14.25 0 13.75 24.75 4m;l0 3.25 24.75 0 13.75 14.25 4m;x0 7 18 2 4 4 km;2 8 19 24 2 2 5;5 10 10 18 2 20 5;5 12 9 18 12 2 1;5 12 11 2 11 14 1m;5 12 25 2 7 4 1m;4 23 8 20 1 4 4;5 22 12 2 1 13 4m;5 18 25 2 1 4 4m;5 12 8 18 1 1 4;!9 14 8 1 0 ....44..../.4..44..4./..4.44.4../...4444.../4444554444/...4444.../..4.44.4../.4..44..4.;13 10 -14 2 2 24 5;6 12 -12 16 1 1 5;l6 12 -12 6 9 -14 5m;+l20 12 24 22 34 26 w;+22 33 25 1 4 1 G;+8 12 26 1 14 1 w;+7 26 26 3 3 1 G;+8 29 26 1 2 1 G",
        "SwanBoat|Swan boat|Лодка-лебедь|26 50 f2efe8 db7a2b 2f62a8|7 0 8 12 1 34 2;5 1 5 16 2 40 1;4 3 3 18 3 44 1;3 6 4 20 4 42 1;5 5 12 16 6 28 0;5 4 12 16 1 28 4;3 8 14 1 5 30 1m;2 9 18 1 5 24 1m;2 12 26 1 4 18 1m;3 14 34 1 4 12 1m;10 10 4 6 6 6 1;11 14 2 4 10 4 1;11 22 1 4 6 4 1;11 27 0 4 5 5 1;10 28 -1 6 5 7 1;11 28 -4 4 2 3 4;11 30 -3 4 1 2 k;9 30 1 1 1 1 km;10 30 0 1 1 1 km;9 10 40 8 6 5 1;11 14 42 4 5 4 1;5 6 20 16 3 5 5;5 9 25 16 5 2 5;5 6 32 16 3 5 5;5 9 37 16 5 2 5;+13 5 15 1 8 1 G;+11 13 14 5 1 1 k",
        "Unicycle|Unicycle|Моноцикл|10 14 b5342e e9c03f 26262a|e4 0 0 2 13 13 5;e4 1 1 2 11 11 5;4 6 1 1 1 11 G;4 1 6 1 11 1 G;l4 3 3 4 9 9 G;l4 9 3 4 3 9 G;x3 5 5 4 3 3 4;3 6 6 1 9 1 1;6 6 6 1 9 1 1;3 14 6 4 2 1 1;4 16 6 2 5 1 G;3 21 3 4 2 7 4;3 22 3 4 1 1 4;1 7 4 2 1 3 5;7 5 6 2 1 3 5" };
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
