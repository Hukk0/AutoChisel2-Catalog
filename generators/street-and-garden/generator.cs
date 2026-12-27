using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class StreetGenerator : IShapeGenerator
{
    public string Name => "Street";
    public string DisplayName => Lang.L("Street and garden", "Улица и двор");
    public string Description => Lang.L(
        "Street and yard things in the size of the player: hydrant, bins, skip, signpost, bus stop, traffic light, road signs, barriers, cones, bollards, bike rack, advertising column, kiosk, ticket machine, parcel lockers, telescope, flagpole, pump, well, planter, drinking fountain, bird bath, sundial, snowman, scarecrow, campfire.",
        "Вещи для улицы и двора в рост игрока: гидрант, урны и баки, указатель, остановка, светофор, дорожные знаки, шлагбаум, ограждение, конусы, столбики с цепью, велопарковка, рекламная тумба, киоск, билетный автомат, постамат, смотровой бинокль, флагшток, колонка, колодец, вазон, фонтанчик, купальня для птиц, солнечные часы, снеговик, пугало, костёр.");

    public ShapeParameter[] Parameters => Common(StreetThings, "What", "Что", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, StreetThings);

    static readonly string[] StreetThings = {
        "Hydrant|Fire hydrant|Пожарный гидрант|14 12 b5342e f2efe8 c3c6ca|i2 0 1 10 2 10 1;i3 2 2 8 9 8 1;i2 10 1 10 1 10 3;d3 11 2 8 3 8 1;6 14 5 2 1 2 5;x1 6 4 12 4 4 1;x0 7 5 14 2 2 5;z5 5 0 4 4 3 1;z6 6 -1 2 2 1 5;f3 4 2 8 1 8 4;+l5 5 -1 1 0 -4 5;+0 0 -5 3 0 2 C",
        "Bin|Litter bin|Урна|14 14 35602f cf9f35 26262a|i2 0 2 10 1 10 5;i1 1 1 12 13 12 1;4 3 0 1 9 1 3>2,0,0*3;1 3 4 1 9 1 3m>0,0,2*3;f0 13 0 14 1 14 4;2 14 2 1 4 1 5q;i1 18 1 12 1 12 1;d2 19 2 10 2 10 1;6 21 6 2 1 2 4;+o4 13 4 5 3 5 h;+7 14 4 2 3 2 r;5 7 0 4 4 1 4;+-1 0 2 2 2 2 h",
        "Recycling|Recycling bins|Раздельный сбор|50 14 2f62a8 5c9440 e9c03f|0 0 1 11 16 12 1;13 0 1 11 16 12 4;26 0 1 11 16 12 5;39 0 1 11 16 12 r;0 16 0 11 3 14 3;13 16 0 11 3 14 8;26 16 0 11 3 14 6;39 16 0 11 3 14 R;2 17 -1 7 1 1 k>13,0,0*4;!3 5 0 1 0 .hhh./h...h/h.h.h/h...h/.hhh.;!16 5 0 1 0 ..h../.hhh./hhhhh/.hhh./..h..;!29 5 0 1 0 h.h.h/.hhh./hhhhh/.hhh./h.h.h;!42 5 0 1 0 .hhh./.h.h./.hhh./.h.h./.hhh.;+8 0 -3 4 4 2 l;+30 0 -3 2 4 2 c",
        "Wheelie|Wheelie bin|Мусорный бак на колёсах|14 16 5c9440 35602f 26262a|1 1 3 12 3 10 1;0 4 2 14 14 12 1;0 17 1 14 2 13 4;0 19 2 14 1 11 1;x0 0 12 2 4 4 5m;1 16 14 12 2 2 4;2 18 15 10 1 1 5;!4 8 1 1 0 .hhhh./h....h/h.hh.h/h....h/.hhhh.;1 5 1 1 12 1 3m;+5 15 0 4 5 2 k",
        "Dumpster|Skip with rubbish|Мусорный контейнер|42 26 35602f e9c03f 26262a|2 0 3 3 2 3 5q;1 2 2 40 15 22 1;0 15 1 42 3 24 3;2 5 1 1 11 1 3>5,0,0*8;3 13 3 36 6 20 0;3 13 3 36 2 20 k;-1 9 9 2 3 8 5m;10 8 1 22 5 1 4;!12 9 0 1 0 k..k..k..k..k..k/.kk.kk.kk.kk.kk./k..k..k..k..k..k;+4 13 4 9 8 9 k;+11 14 12 10 9 8 k;+13 15 4 7 6 6 w;+13 21 4 7 1 6 l;+22 13 6 10 7 8 K;+24 19 8 5 6 5 l;+31 14 5 6 6 14 k;+20 14 14 10 8 6 r;+34 19 10 1 9 1 w;+31 28 10 7 1 1 w;+6 21 6 5 1 3 h;+-1 0 -3 5 4 4 k",
        "Signpost|Signpost|Указатель|30 8 9a6a3f f2efe8 cf9f35|10 0 0 9 1 8 g;13 1 2 3 40 3 1;13 41 2 3 1 3 5;14 42 3 1 1 1 5;16 33 1 11 5 1 2;27 34 1 1 3 1 2;28 35 1 1 1 1 2;17 35 0 9 1 1 k;2 26 1 11 5 1 2;1 27 1 1 3 1 2;0 28 1 1 1 1 2;4 28 0 8 1 1 k;16 19 1 10 5 1 2;26 20 1 1 3 1 2;27 21 1 1 1 1 2;17 21 0 8 1 1 k;3 13 1 10 4 1 4;4 15 0 8 1 1 r;+11 1 1 3 2 2 E;+16 1 4 2 2 2 e;+12 2 0 1 1 1 y;+16 41 2 3 2 3 K;+18 42 1 2 2 2 K;+19 42 0 1 1 1 y",
        "BusStop|Bus stop|Автобусная остановка|60 24 c3c6ca 2f62a8 9a6a3f|0 0 0 60 2 24 g;2 2 20 2 38 2 1;40 2 20 2 38 2 1;21 2 20 2 38 2 1;4 6 20 17 32 1 c;23 6 20 17 32 1 c;4 5 20 36 1 1 1;4 38 20 36 1 1 1;2 2 6 2 38 1 1;2 6 7 1 30 13 c;0 40 3 44 2 21 4;0 40 2 44 2 1 9;0 42 5 44 1 17 h;7 9 13 28 2 7 5;9 2 15 2 7 3 K;31 2 15 2 7 3 K;7 11 19 28 5 1 5;+25 18 19 12 14 1 h;+26 24 18 10 7 1 y;+27 20 18 8 1 1 k;+28 26 17 5 3 1 r;51 2 12 2 40 2 1;45 34 12 13 10 2 4;46 40 11 11 3 1 h;!48 36 11 1 0 h..h..h/hhhhhhh/hhhhhhh/k.....k;46 20 12 11 12 1 h;47 29 11 9 1 1 k;47 26 11 7 1 1 g;47 24 11 9 1 1 g;47 22 11 6 1 1 g;+12 11 14 5 5 4 r;+13 16 15 3 2 2 R",
        "Lights|Traffic light|Светофор|12 14 26262a e9c03f 8d9096|1 0 3 10 2 9 5;4 2 6 4 40 4 1;4 2 6 4 1 4 4;2 26 3 8 24 6 1;1 25 9 10 26 1 4;z4 43 2 4 4 1 r;z4 36 2 4 4 1 y;z4 29 2 4 4 1 e;3 47 0 6 1 3 1;3 40 0 6 1 3 1;3 33 0 6 1 3 1;3 16 4 6 7 2 1;!4 20 3 1 0 rr/rr;!4 17 3 1 0 ee/ee;3 11 5 1 3 2 4;4 10 5 3 4 1 4;5 11 4 1 1 1 r",
        "Meter|Parking meter|Парковочный счётчик|10 10 484a50 c3c6ca b5342e|2 0 2 6 1 6 g;4 1 4 2 18 2 4;2 18 2 6 2 6 4;1 20 1 8 9 8 1;x1 26 1 8 6 8 1;2 26 0 6 4 1 h;4 27 -1 1 2 1 r;2 23 0 6 1 1 4;3 21 0 1 1 1 k>2,0,0*2;+2 1 2 1 1 1 e;+3 0 -2 2 1 2 5",
        "Bollards|Bollards with a chain|Столбики с цепью|50 8 26262a cf9f35 8d9096|i0 0 0 8 1 8 5;i1 1 1 6 2 6 1;i2 3 2 4 11 4 1;i1 13 1 6 1 6 4;o1 14 1 6 5 6 1;i21 0 0 8 1 8 5;i22 1 1 6 2 6 1;i23 3 2 4 11 4 1;i22 13 1 6 1 6 4;o22 14 1 6 5 6 1;i42 0 0 8 1 8 5;i43 1 1 6 2 6 1;i44 3 2 4 11 4 1;i43 13 1 6 1 6 4;o43 14 1 6 5 6 1;l6 12 3 10 9 3 5;l10 9 3 18 9 3 5;l18 9 3 23 12 3 5;l27 12 3 31 9 3 5;l31 9 3 39 9 3 5;l39 9 3 44 12 3 5",
        "BikeRack|Bike rack with a bicycle|Велопарковка|44 34 c3c6ca b5342e 26262a|0 0 8 44 1 3 g;0 0 24 44 1 3 g;5 1 9 1 13 1 1>8,0,0*5;5 1 24 1 13 1 1>8,0,0*5;5 14 9 1 1 16 1>8,0,0*5;e16 1 1 1 13 13 5;e16 2 2 1 11 11 G;e16 1 20 1 13 13 5;e16 2 21 1 11 11 G;16 7 2 1 1 11 G;16 2 7 1 11 1 G;16 7 21 1 1 11 G;16 2 26 1 11 1 G;l16 7 26 16 6 15 4;l16 6 15 16 16 10 4;l16 6 15 16 17 20 4;l16 15 20 16 15 10 4;l16 15 10 16 7 7 4;l16 7 26 16 14 20 4;14 18 17 5 1 6 k;16 16 10 1 5 1 G;12 21 9 9 1 1 G;x15 5 14 3 3 3 G;+13 14 3 7 5 5 l;+15 19 5 3 2 2 y",
        "Column|Advertising column|Рекламная тумба|26 26 35602f e6d7b4 cf9f35|i0 0 0 26 2 26 g;i2 2 2 22 4 22 1;i3 6 3 20 34 20 4;f3 6 3 20 1 20 5;i1 40 1 24 2 24 1;f1 41 1 24 1 24 5;d2 42 2 22 9 22 1;i9 50 9 8 2 8 5;c10 52 10 6 6 6 1;12 57 12 2 3 2 5;8 9 2 10 14 2 r;9 19 2 8 3 1 y;10 11 2 6 6 1 h;8 25 2 10 13 2 b;!9 27 2 1 0 ..hhhh../.hyyyyh./hyhyyhyh/hyyyyyyh/.hyrryh./..hhhh..;2 9 8 2 13 10 y;2 11 10 1 4 6 k;2 24 8 2 13 10 h;2 27 10 1 6 6 r;22 9 8 2 14 10 p;23 24 8 1 13 10 k;8 9 22 10 28 2 t;9 26 23 8 3 1 h",
        "Cones|Traffic cones|Дорожные конусы|32 16 db7a2b f2efe8 26262a|0 0 2 10 1 10 5;n1 1 3 8 7 8 1;n2 8 4 6 5 6 1;4 13 6 2 2 2 1;f2 5 4 6 2 6 4;i2 9 4 6 1 6 0;n2 9 4 6 2 6 4;18 0 4 10 1 10 5;n19 1 5 8 7 8 1;n20 8 6 6 5 6 1;22 13 8 2 2 2 1;n20 9 6 6 2 6 4;f20 5 6 6 2 6 4;+9 1 0 7 3 3 1;+8 1 -1 1 6 6 5;+15 1 0 3 2 2 1;+11 1 0 2 3 3 4",
        "Barrier|Road works barrier|Дорожное ограждение|44 14 b5342e f2efe8 e9c03f|4 0 0 2 1 14 5m;4 1 6 2 18 2 gm;0 9 5 44 4 1 4;0 15 5 44 4 1 4;l2 9 5 5 12 5 1>1,0,0*4;l2 15 5 5 18 5 1>1,0,0*4;l10 9 5 13 12 5 1>1,0,0*4;l10 15 5 13 18 5 1>1,0,0*4;l18 9 5 21 12 5 1>1,0,0*4;l18 15 5 21 18 5 1>1,0,0*4;l26 9 5 29 12 5 1>1,0,0*4;l26 15 5 29 18 5 1>1,0,0*4;l34 9 5 37 12 5 1>1,0,0*4;l34 15 5 37 18 5 1>1,0,0*4;4 19 5 4 1 4 5m;d4 20 5 4 3 4 ym;!17 19 5 1 0 ....yy..../...yyyy.../...ykky.../..yykkyy../..yykkyy../.yyyyyyyy./.yyykkyyy./yyyyyyyyyy;+30 0 8 8 4 6 n;+l33 4 10 36 20 10 w;+31 2 8 4 5 1 G",
        "Planter|Flower planter|Вазон с цветами|30 16 8d9096 5c9440 cf9f35|1 0 1 28 2 14 1;0 2 0 30 8 16 1;0 9 -1 30 2 18 2;2 4 -1 6 4 1 3>10,0,0*3;1 10 1 28 1 14 N;o2 9 2 9 6 7 4;o11 10 5 9 7 8 8;o19 9 2 9 6 7 4;o3 9 8 8 6 7 8;o20 9 8 8 6 7 4;+4 14 3 2 2 2 r;+8 13 2 2 2 2 y;+13 16 6 2 2 2 p;+17 15 4 2 2 2 h;+21 14 3 2 2 2 v;+25 13 4 2 2 2 r;+5 14 10 2 2 2 h;+9 14 9 2 2 2 p;+22 14 11 2 2 2 y;+26 13 10 2 2 2 o;+2 12 5 2 2 2 v;+15 13 2 2 2 2 r;+3 10 -1 1 1 1 e>5,0,0*5;+4 8 -2 1 3 1 e>11,0,0*3",
        "Fountain|Drinking fountain|Питьевой фонтанчик|16 16 35602f c3c6ca cf9f35|i3 0 3 10 2 10 g;i5 2 5 6 12 6 1;i4 6 4 8 1 8 5;u2 13 2 12 3 12 1;b1 14 1 14 4 14 4;f1 17 1 14 1 14 5;i3 16 3 10 2 10 C;7 17 7 2 3 2 5;+l7 20 7 5 19 4 c;+7 21 6 1 1 1 c;7 11 2 2 2 3 5;0 0 1 5 7 5 1;b0 6 1 5 2 5 4",
        "Board|Information board|Информационный щит|40 10 9a6a3f f2efe8 35602f|3 0 3 3 34 3 1m;3 8 3 34 24 2 3;5 10 2 30 20 1 4;a-1 33 0 42 6 10 5;3 32 3 34 2 3 1;!7 12 1 1 0 .eeee........./eeeeeee..CC../eeeyyeee.CCC./eeyyyyeeeeCC./EeeyyeeeEEEC./.EEEEEEEEEE.C/...rrrr......;22 26 1 10 2 1 k;22 23 1 11 1 1 g;22 21 1 9 1 1 g;22 19 1 11 1 1 g;22 12 1 5 5 1 y;28 12 1 5 5 1 r;7 26 1 11 2 1 b;+1 0 1 5 2 4 E;+32 0 0 6 3 4 e;+33 3 1 1 1 1 y",
        "Flag|Flagpole|Флагшток|34 14 c3c6ca b5342e 2f62a8|i0 0 0 14 2 14 g;i2 2 2 10 2 10 G;6 4 6 2 60 2 1;o5 63 5 4 4 4 y;8 46 6 24 15 1 4;8 51 6 24 5 1 h;8 46 6 24 5 1 5;8 46 7 6 15 1 4>12,0,0*2;8 51 7 6 5 1 h>12,0,0*2;8 46 7 6 5 1 5>12,0,0*2;8 60 6 1 1 1 y;8 46 6 1 1 1 y;8 10 6 1 3 1 k;+0 2 5 3 2 4 e;+11 2 5 3 2 4 e;+1 4 6 1 1 1 r;+12 4 6 1 1 1 r",
        "Pump|Hand water pump|Водоразборная колонка|20 22 35602f 484a50 cf9f35|5 0 7 10 2 10 g;i6 2 8 8 2 8 4;i7 4 9 6 16 6 1;i6 19 8 8 2 8 4;d7 21 9 6 4 6 1;9 24 11 2 3 2 4;l9 26 12 9 30 21 1>1,0,0*2;l9 30 21 9 20 21 1>1,0,0*2;9 14 4 2 3 5 1;9 11 3 2 5 2 1;9 6 3 2 5 1 c;u6 0 0 8 6 8 w;f6 5 0 8 1 8 5;i7 5 1 6 1 6 C;8 9 8 4 4 1 5;+16 0 8 4 7 4 G;+17 7 9 2 1 2 G;+2 0 10 3 3 3 e",
        "Well|Well|Колодец|30 28 8d9096 9a6a3f b5342e|i3 0 2 24 10 24 1;i6 1 5 18 12 18 0;i6 1 5 18 3 18 C;f3 3 2 24 1 24 3;f3 6 2 24 1 24 3;f3 9 2 24 1 24 2;f4 9 3 22 1 22 2;3 10 12 3 18 4 4m;6 22 13 18 2 2 4;x11 21 12 8 4 4 l;27 21 12 1 5 1 5;27 21 12 3 1 1 5;a0 28 3 30 11 22 5;a1 28 4 28 9 20 0;l14 21 14 14 13 14 h;11 9 11 7 5 7 w;12 11 12 5 3 5 C;f11 13 11 7 1 7 k;0 28 13 30 1 2 4;+0 0 0 4 4 4 E;+25 0 2 4 3 4 e;+26 3 3 1 1 1 y",
        "Tickets|Ticket machine|Билетный автомат|18 16 2f62a8 f2efe8 e9c03f|0 0 1 18 2 14 k;0 2 1 18 30 14 1;1 32 1 16 2 14 1;2 15 0 14 15 1 k;3 19 -1 12 9 1 C;4 25 -2 6 1 1 h;4 23 -2 9 1 1 h;4 21 -2 4 1 1 y;3 16 -1 4 2 1 5;11 16 -1 4 2 1 e;3 11 -0 6 2 1 k;3 6 0 12 4 1 k;4 6 -1 10 1 2 g;!6 30 0 1 0 h.h.h./hhhhhh;1 3 0 16 1 1 5;+6 12 -2 3 0 3 h;+5 7 -1 2 1 1 5",
        "Telescope|Pay telescope|Смотровой бинокль|14 24 2f62a8 c3c6ca cf9f35|i3 0 8 8 2 8 g;i5 2 10 4 15 4 4;i4 16 9 6 2 6 1;4 18 10 6 3 4 1;z2 20 0 5 6 16 1;z7 20 0 5 6 16 1;z2 20 -1 5 6 1 5;z7 20 -1 5 6 1 5;z3 21 -2 3 4 1 C;z8 21 -2 3 4 1 C;z3 21 16 3 3 3 k;z8 21 16 3 3 3 k;5 21 5 4 4 7 1;2 18 11 1 3 4 4;11 18 11 1 3 4 4;6 13 9 2 2 1 5;+3 2 8 1 1 1 e;0 0 14 5 5 7 g;0 5 14 5 1 7 G",
        "Kiosk|Newspaper kiosk|Киоск|44 38 2f8f8c f2efe8 e9c03f|0 0 0 44 2 38 g;3 2 5 38 14 28 1;3 16 5 2 18 2 1q;3 34 5 38 6 28 1;5 16 6 34 18 26 C;3 16 31 38 18 2 1;1 40 3 42 3 32 4;4 43 6 36 2 26 1;8 45 5 28 7 2 4;!13 46 4 1 0 r.r.r.rrr.rrr.r.r/r.r.r.r.r.r...r.r/rr..r.r.r.rrr.rr./r.r.r.r.r...r.r.r/r.r.r.rrr.rrr.r.r;2 16 1 40 1 5 4;3 14 3 38 2 2 3;1 33 -3 42 1 9 1;1 32 -3 42 1 1 4;1 33 -3 5 1 9 4>10,0,0*4;l3 24 5 3 33 -2 5m;+4 17 2 5 7 1 *>6,0,0*6;+5 24 2 3 1 1 h>6,0,0*6;+5 17 6 4 5 1 *>5,0,0*7;+5 25 6 4 5 1 *>5,0,0*7;4 4 4 10 9 1 h;5 8 3 8 4 1 r;17 4 4 10 9 1 y;18 6 3 8 5 1 b;30 4 4 10 9 1 h;31 7 3 8 5 1 e;+36 2 2 5 8 3 h;+36 10 2 5 1 3 k",
        "Crossing|Level crossing barrier|Железнодорожный шлагбаум|64 16 f2efe8 b5342e 26262a|0 0 2 12 2 12 g;2 2 4 8 14 8 5;4 16 6 4 10 4 5;1 18 7 8 3 2 r;12 18 7 52 2 2 1;12 18 7 5 2 2 4>10,0,0*6;60 0 6 3 17 3 g;59 17 6 1 4 4 g;62 17 6 1 4 4 g;-2 16 5 4 7 6 K;5 26 7 2 26 2 1;5 30 7 2 4 2 4>0,8,0*3;l0 45 6 11 52 6 h>0,1,0*2;l0 52 6 11 45 6 h>0,1,0*2;l1 46 5 3 48 5 r;l9 46 5 11 48 5 r;z0 37 5 5 5 1 k;z1 38 4 3 3 1 r;z7 37 5 5 5 1 k;z8 38 4 3 3 1 r;4 38 6 4 2 1 5;30 15 6 6 3 1 h",
        "Signs|Road signs|Дорожные знаки|46 10 c3c6ca b5342e f2efe8|3 0 2 6 1 6 g;5 1 3 2 32 2 1;z0 29 2 13 13 1 4;z1 30 1 11 11 1 5;3 34 0 7 3 1 r;20 0 2 6 1 6 g;22 1 3 2 32 2 1;!16 28 2 1 0 ......rr....../.....rrrr...../.....rhhr...../....rhkkhr..../....rhkkhr..../...rhhkkhhr.../...rhhkkhhr.../..rhhhkkhhhr../..rhhhhhhhhr../.rhhhhkkhhhhr./.rhhhhhhhhhhr./rrrrrrrrrrrrrr;37 0 2 6 1 6 g;39 1 3 2 32 2 1;34 29 2 12 12 1 h;34 29 1 12 12 1 b;!37 31 0 1 0 hhhh./h...h/h...h/hhhh./h..../h..../h....;+36 24 2 8 4 1 h;+37 25 1 6 1 1 k",
        "Snowman|Snowman|Снеговик|20 16 f2efe8 26262a db7a2b|o3 -2 1 14 13 14 1;o4 9 2 12 10 12 1;o5 17 3 10 9 10 1;9 20 -1 2 2 5 5;7 23 3 1 2 1 k;12 23 3 1 2 1 k;7 19 3 1 1 1 k;8 18 3 1 1 1 k;11 18 3 1 1 1 k;12 19 3 1 1 1 k;f5 16 3 10 2 10 r;6 9 2 2 7 1 r;9 13 1 2 2 1 4;9 4 0 2 2 1 4;i4 25 2 12 1 12 4;i6 26 4 8 6 8 4;f6 26 4 8 1 8 r;l5 14 8 -2 19 7 W;l14 14 8 21 18 6 W;-3 19 7 1 3 1 W;+21 1 5 1 23 1 w;+19 21 4 5 4 2 l;3 -2 1 14 2 14 0;+0 0 0 5 1 5 h;+15 0 9 5 1 5 h",
        "Scarecrow|Scarecrow|Пугало|34 12 7a5232 b5342e e9c03f|16 0 5 2 34 2 1;0 24 5 34 2 2 1;12 0 1 10 1 10 n;11 14 3 12 12 6 4;4 23 3 26 5 6 4;12 8 4 4 7 4 b;18 8 4 4 7 4 b;13 14 2 1 11 1 b;20 14 2 1 11 1 b;1 24 4 3 3 4 5m;12 6 4 3 2 4 5;19 6 4 3 2 4 5;16 27 4 2 2 4 l;o12 28 1 10 10 10 l;14 33 1 2 2 1 k;18 33 1 2 2 1 k;14 30 1 6 1 1 k;16 31 0 2 2 1 o;f12 27 1 10 1 10 5;i8 36 -3 18 1 18 5;i12 37 1 10 5 10 5;f12 37 1 10 1 10 r;13 18 2 3 3 1 y;+5 28 4 4 4 5 K;+5 31 2 3 3 3 K;+6 32 1 1 1 1 y;+5 29 9 2 2 4 K;+11 1 0 1 4 1 e;+22 1 8 1 5 1 e",
        "Campfire|Campfire|Костёр|26 26 6a452b 8d9096 db7a2b|i3 -1 3 20 1 20 n;o1 0 10 5 4 5 4;o3 0 3 5 4 5 8;o10 0 0 5 4 5 4;o17 0 3 5 4 5 9;o20 0 10 5 4 5 4;o17 0 17 5 4 5 8;o10 0 20 5 4 5 4;o3 0 17 5 4 5 9;l6 0 6 12 9 12 1>1,0,0*2;l19 0 6 13 9 12 3>-1,0,0*2;l6 0 19 12 9 13 3>1,0,0*2;l19 0 19 13 9 13 1>-1,0,0*2;l12 0 4 12 9 12 1>1,0,0*2;n8 0 8 10 7 10 5;n9 5 9 8 7 8 Z;11 11 11 4 4 4 z;12 14 12 2 3 2 Z;9 8 10 1 4 1 5;16 7 14 1 4 1 5;+l4 1 25 12 16 14 w;+11 15 13 3 2 2 h",
        "BirdBath|Bird bath|Птичья купальня|18 18 c3c6ca 7fb2d0 5c9440|i3 0 3 12 2 12 3;i6 2 6 6 2 6 1;i7 4 7 4 7 4 1;u6 10 6 6 2 6 1;b0 10 0 18 5 18 1;i2 14 2 14 1 14 4;f0 14 0 18 1 18 2;+2 15 5 3 3 5 b;+2 17 3 3 3 3 b;+3 18 2 1 1 1 y;+2 19 3 1 1 1 k;+4 19 3 1 1 1 k;+3 16 10 1 2 2 B;+12 15 9 3 2 4 r;+12 16 7 3 3 3 r;+13 17 6 1 1 1 y;+12 18 7 1 1 1 k;+14 18 7 1 1 1 k;+13 15 13 1 3 2 R;+4 0 2 1 3 1 5;+13 0 13 2 4 1 5;+13 4 13 1 1 1 y",
        "Sundial|Sundial|Солнечные часы|16 16 c3c6ca cf9f35 5c9440|1 0 1 14 2 14 3;2 2 2 12 1 12 1;i4 3 4 8 9 8 1;i5 5 5 6 5 6 0;i5 4 5 6 7 6 1;i2 12 2 12 2 12 1;i3 14 3 10 1 10 4;7 14 3 1 1 1 k;3 14 7 1 1 1 km;7 14 12 1 1 1 k;4 14 4 1 1 1 kq;!7 15 5 2 2 1....../11...../111..../1111.../11111../111111.;+0 2 0 2 3 2 5;+14 2 12 2 2 2 5;+0 5 0 1 1 1 p",
        "Mailstand|Parcel lockers|Постамат|50 14 e9c03f 26262a b5342e|0 0 1 50 1 12 k;0 1 1 50 38 12 1;0 39 0 50 3 14 4;!16 40 -1 1 0 yyy.yyy.yyy.yyy.yy/y.y.y.y.y.y..y...y;1 2 0 14 7 1 2>0,9,0*4;17 2 0 6 11 1 2;24 2 0 6 11 1 2;17 28 0 13 9 1 2;33 2 0 7 5 1 2>0,6,0*6;41 2 0 8 5 1 2>0,6,0*6;17 15 0 13 11 1 k;19 19 -1 9 6 1 C;19 17 -1 4 1 1 h;25 17 -1 3 1 1 e;13 5 -1 1 1 1 k>0,9,0*4;22 7 -1 1 1 1 k;24 7 -1 1 1 1 k;38 4 -1 1 1 1 k>0,6,0*6;42 4 -1 1 1 1 k>0,6,0*6" };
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
