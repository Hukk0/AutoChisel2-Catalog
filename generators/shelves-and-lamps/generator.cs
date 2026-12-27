using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class InteriorGenerator : IShapeGenerator
{
    public string Name => "Interior";
    public string DisplayName => Lang.L("Shelves, lamps, partitions", "Полки, лампы, перегородки");
    public string Description => Lang.L(
        "Seventy parts of a room in real size: tables, wall shelves with bottles, books and shoes, cupboards, boards and maps, hanging lamps, screens and columns, plants, a sink and a hob for a counter.",
        "Семьдесят частей комнаты в натуральную величину: столы, полки с бутылками, книгами и обувью, шкафы, доски и карты, подвесные лампы, ширмы и колонны, растения, мойка и плита для столешницы.");

    public ShapeParameter[] Parameters => Common(RoomThings, "Kind", "Что", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, RoomThings);

    static readonly string[] RoomThings = {
        "T2|Round table|Круглый столик|18 18 9a6a3f 5f3d26 cf9f35|i0 14 0 18 2 18 1;i2 13 2 14 1 14 3;i8 2 8 2 11 2 4;i5 1 5 8 1 8 4;i4 0 4 10 1 10 4",
        "TSq|Square table|Квадратный стол|20 20 9a6a3f 5f3d26 cf9f35|0 14 0 20 2 20 1;1 12 1 18 2 18 3;1 0 1 2 12 2 4q",
        "TBistro|Marble bistro table|Мраморный столик|16 16 f2efe8 26262a cf9f35|i0 15 0 16 1 16 1;i1 14 1 14 1 14 5;i7 2 7 2 12 2 4;l7 5 7 2 0 2 4;l8 5 7 13 0 2 4;l7 5 8 2 0 13 4;l8 5 8 13 0 13 4",
        "TLong|Long table|Длинный стол|44 20 9a6a3f 5f3d26 cf9f35|0 14 0 44 2 20 1;0 15 3 44 1 1 3>0,0,4*4;2 12 2 40 2 16 3;2 0 2 3 12 3 4q;3 4 4 1 2 12 4m;4 4 9 36 2 2 4",
        "TDark|Table on two legs|Стол на двух ногах|34 20 4a3020 7a5232 cf9f35|0 14 0 34 2 20 1;1 13 1 32 1 18 2;6 3 8 4 10 4 1m;4 1 4 8 2 12 1m;3 0 3 10 1 14 3m;10 6 9 14 2 2 2",
        "TCarved|Table with carved legs|Стол с резными ногами|24 20 35602f 5c9440 cf9f35|0 14 0 24 2 20 1;1 13 1 22 1 18 2;2 11 3 20 2 14 3;3 0 4 3 11 3 1q;2 8 3 5 3 5 2q;2 0 3 5 1 5 3q;9 11 2 6 1 1 5k",
        "TLow|Low Japanese table|Низкий японский столик|28 20 4a2a20 b5342e cf9f35|0 6 0 28 2 20 1;1 5 1 26 1 18 3;2 0 2 3 5 3 1q;2 3 5 1 1 10 4m;5 3 2 18 1 1 4k",
        "TCloth|Table with a cloth|Стол со скатертью|26 26 f2efe8 b5342e cf9f35|i0 15 0 26 1 26 1;i0 4 0 26 11 26 1;g0 4 0 26 11 26 3;i0 4 0 26 1 26 4;i1 4 1 24 11 24 0;i11 1 11 4 14 4 N;i7 0 7 12 1 12 N",
        "THigh|High bar table|Высокий барный столик|16 16 26262a c99a62 8d9096|i0 21 0 16 2 16 4;i1 20 1 14 1 14 8;i7 1 7 2 19 2 5;i3 0 3 10 1 10 1;f4 8 4 8 1 8 5;4 8 7 8 1 2 5",
        "TDesk|Writing desk|Письменный стол|40 20 9a6a3f 5f3d26 cf9f35|0 14 0 40 2 20 1;1 0 2 11 14 17 3;1 1 1 11 4 1 2>0,4,0*3;6 2 0 1 1 1 5>0,4,0*3;36 0 2 3 14 17 3;12 7 17 24 7 1 3",
        "TSchool|School desk|Школьная парта|28 16 c99a62 5c9440 8d9096|0 14 0 28 2 16 1;1 10 2 26 4 1 4;1 0 2 1 14 1 5q;1 1 2 1 1 12 5m;+3 16 4 8 1 6 h;+4 17 5 6 1 4 b;+16 16 5 9 1 6 h;+20 17 8 1 1 4 y",
        "TWork|Workbench|Верстак|44 20 c99a62 5f3d26 8d9096|0 13 0 44 3 20 1;2 0 2 4 13 4 4q;2 3 3 40 2 14 4;+4 16 4 6 5 8 5;+5 21 5 4 2 6 K;+4 18 2 6 1 2 6;+34 16 6 2 1 9 w;+33 16 4 4 3 3 K;+16 16 12 9 4 5 r;+18 20 14 5 1 1 k;+8 5 5 10 7 9 l;+24 5 6 9 5 8 r;+20 16 4 8 1 4 H",
        "Bottles|Shelf with bottles|Полка с бутылками|32 7 5f3d26 35602f cf9f35|0 0 6 32 24 1 3;0 0 0 32 1 6 1>0,8,0*3;0 0 0 1 24 6 1m;3 1 2 2 4 2 E>7,0,0*4;3 5 2 1 2 1 E>7,0,0*4;6 1 2 2 4 2 R>7,0,0*4;6 5 2 1 1 1 Y>7,0,0*4;2 9 2 2 3 2 y>5,0,0*6;2 12 2 1 2 1 h>5,0,0*6;5 9 2 1 5 1 b>10,0,0*3;2 17 2 2 4 2 O>6,0,0*5;2 21 2 1 2 1 n>6,0,0*5;5 17 2 1 3 2 h>6,0,0*5",
        "Cups|Shelf with cups|Полка с чашками|28 8 9a6a3f 2f8f8c cf9f35|0 0 7 28 17 1 3;0 0 1 28 1 6 1>0,9,0*2;0 0 1 1 15 6 1m;2 1 2 4 3 4 h>6,0,0*4;6 2 3 1 1 2 h>6,0,0*4;2 10 2 4 3 4 4>6,0,0*4;6 11 3 1 1 2 4>6,0,0*4;3 13 3 2 1 2 h>12,0,0*2",
        "Books|Shelf with books|Полка с книгами|32 7 5f3d26 b5342e cf9f35|0 0 6 32 19 1 3;0 0 0 32 1 6 1>0,9,0*3;0 0 0 1 19 6 1m;1 1 1 2 7 5 *>2,0,0*11;23 1 1 8 2 5 b;24 3 1 6 2 5 r;1 10 1 2 6 5 *>2,0,0*6;14 10 2 1 5 1 Y;17 10 1 2 7 5 *>2,0,0*7;+3 19 2 4 3 4 h;+3 22 2 5 3 3 e;+20 19 2 3 5 3 b",
        "Jars|Shelf with jars|Полка с банками|28 8 c99a62 b5342e cf9f35|0 0 7 28 19 1 3;0 0 1 28 1 6 1;0 9 1 28 1 6 1;0 0 1 1 18 6 1m;i2 1 2 4 4 4 r>12,0,0*2;i8 1 2 4 4 4 y>12,0,0*2;i2 5 2 4 1 4 w>6,0,0*4;i2 10 2 4 4 4 e>12,0,0*2;i8 10 2 4 4 4 O>12,0,0*2;i2 14 2 4 1 4 h>6,0,0*4",
        "Dishes|Shelf with plates|Полка с тарелками|32 6 2f8f8c f2efe8 cf9f35|0 0 5 32 26 1 3;0 0 0 32 1 5 1;0 12 0 32 1 5 1;0 24 0 32 2 6 1;0 0 0 1 25 5 1m;1 3 2 30 1 1 5>0,12,0*2;z2 1 3 9 9 1 h>9,0,0*3;z4 3 2 5 5 1 b>9,0,0*3;z2 13 3 9 9 1 H>9,0,0*3;z4 15 2 5 5 1 r>9,0,0*3",
        "Goods|Shelf with boxes|Полка с коробками|36 9 f2efe8 b5342e 8d9096|0 0 8 36 27 1 3;0 0 1 36 1 7 1>0,9,0*3;0 0 1 1 26 7 1m;1 1 2 5 6 5 *>6,0,0*5;32 1 2 3 4 5 y;1 10 2 4 5 5 *>5,0,0*7;2 19 2 3 6 4 *>4,0,0*8",
        "ShoeWall|Shelves with shoes|Полки с обувью|40 9 c99a62 b5342e cf9f35|0 0 8 40 35 1 3;0 0 0 40 1 8 1>0,9,0*4;0 0 0 1 35 8 1m;2 1 1 5 1 6 r>7,0,0*5;2 2 4 5 2 3 r>7,0,0*5;4 1 1 1 3 6 0>7,0,0*5;3 10 1 5 1 6 k>7,0,0*5;3 11 4 5 2 3 k>7,0,0*5;5 10 1 1 3 6 0>7,0,0*5;2 19 1 5 1 6 b>7,0,0*5;2 20 4 5 2 3 b>7,0,0*5;4 19 1 1 3 6 0>7,0,0*5;3 28 1 5 1 6 O>7,0,0*5;3 29 4 5 4 3 O>7,0,0*5;5 28 1 1 5 6 0>7,0,0*5",
        "Records|Records on the wall|Пластинки на стене|40 2 26262a b5342e cf9f35|0 11 1 40 1 1 1;2 0 1 1 24 1 1m;19 0 1 2 24 1 1;1 0 1 11 11 1 r>14,0,0*3;1 12 1 11 11 1 b>14,0,0*3;z3 2 0 7 7 1 k>14,0,0*3;z3 14 0 7 7 1 k>14,0,0*3;5 4 0 3 3 1 y>14,0,0*3;5 16 0 3 3 1 h>14,0,0*3",
        "Tools|Board with tools|Доска с инструментом|36 3 c99a62 b5342e 8d9096|0 0 2 36 26 1 1;0 0 1 36 1 2 3;0 25 1 36 1 2 3;5 8 1 1 10 1 w;3 18 1 5 2 1 K;11 15 1 9 4 1 G;11 14 1 8 1 1 S;20 14 1 3 6 1 r;26 6 1 1 12 1 5;25 17 1 3 3 1 5;25 4 1 3 3 1 5;30 8 1 1 6 1 5;30 14 1 1 4 1 y;33 8 1 1 6 1 5;33 14 1 1 4 1 r;11 3 1 1 5 1 r;15 3 1 1 5 1 r;12 8 1 3 4 1 K;z17 3 1 6 6 1 y;19 5 1 2 2 1 k;4 2 1 3 4 1 b",
        "Hooks|Coats on hooks|Одежда на крючках|38 8 5f3d26 cf9f35 cf9f35|0 20 7 38 4 1 1;4 20 5 1 1 2 5>9,0,0*4;1 2 4 8 16 4 B;3 18 5 4 3 2 B;4 3 3 2 14 1 G;12 5 4 2 15 3 r;15 9 4 2 11 3 r;12 19 4 5 2 3 r;19 20 3 8 1 5 N;20 21 4 6 3 3 N;30 6 4 6 7 3 O;30 13 5 1 7 1 O;35 13 5 1 7 1 O;30 20 5 6 1 1 O",
        "Ferns|Shelf with plants|Полка с растениями|34 8 9a6a3f 5c9440 b0603f|0 6 1 34 1 7 1;3 0 6 1 6 2 3;30 0 6 1 6 2 3;u2 7 2 5 4 5 5;o1 10 1 8 6 7 e;u11 7 2 5 4 5 h;11 11 2 5 1 5 E;12 12 3 1 6 1 E;14 12 4 1 7 1 a;11 12 5 1 5 1 e;u20 7 2 5 4 5 t;o19 10 1 7 5 7 a;18 4 1 1 7 1 a;25 2 1 1 9 1 a;21 3 0 1 8 1 e;i28 7 2 4 4 4 y;i28 11 2 4 5 4 E;29 16 3 1 1 1 p",
        "Trophies|Shelf with cups and medals|Полка с кубками|34 8 5f3d26 cf9f35 e9c03f|0 6 1 34 1 7 1;0 0 7 34 20 1 3;i3 7 2 3 1 3 k;4 8 3 1 2 1 5;u2 10 1 5 4 5 5;i11 7 2 4 1 4 k;12 8 3 1 3 1 G;u10 11 1 6 5 6 G;i20 7 2 3 1 3 k;21 8 3 1 2 1 O;u19 10 1 5 4 5 O;29 7 2 2 6 2 5;28 11 2 4 1 2 5;4 1 6 1 5 1 r>5,0,0*6;z3 0 6 3 3 1 5>5,0,0*6",
        "GuitarWall|Guitars on the wall|Гитары на стене|46 4 5f3d26 b5342e cf9f35|0 26 3 46 3 1 1;o2 0 1 10 9 2 r;o3 6 1 8 7 2 r;6 10 1 2 16 1 N;5 26 1 4 4 2 k;6 4 0 2 2 1 k;o18 0 1 10 9 2 O;o19 6 1 8 7 2 O;22 10 1 2 16 1 N;21 26 1 4 4 2 k;22 4 0 2 2 1 k;34 0 1 10 5 2 b;33 5 1 3 5 2 b;42 5 1 3 5 2 b;35 5 1 8 3 2 b;38 8 1 2 18 1 n;37 26 1 4 4 2 b;36 3 0 6 1 1 G",
        "Upper|Wall cupboards|Навесные шкафы|32 10 f2efe8 c99a62 8d9096|0 0 1 32 18 9 3;1 1 0 15 16 1 1;17 1 0 14 16 1 1;13 3 0 1 4 1 5;18 3 0 1 4 1 5;0 17 0 32 1 10 4",
        "Unit|Tall shelves with goods|Стеллаж с товаром|36 12 f2efe8 b5342e 8d9096|0 0 11 36 44 1 3;0 0 1 36 2 10 3;0 2 0 36 1 11 1>0,10,0*5;0 0 0 1 43 11 1m;1 3 2 6 7 8 *>7,0,0*5;1 13 2 4 6 7 *>5,0,0*7;i2 23 2 5 6 5 *>7,0,0*5;1 33 2 3 7 6 *>4,0,0*8;0 2 0 36 1 1 4>0,10,0*4",
        "Apothecary|Chest with many drawers|Комод с ящичками|36 14 5f3d26 c99a62 cf9f35|0 0 1 36 40 13 1;0 40 0 36 2 14 2;1 2 0 6 5 1 4>0,6,0*6;8 2 0 6 5 1 4>0,6,0*6;15 2 0 6 5 1 4>0,6,0*6;22 2 0 6 5 1 4>0,6,0*6;29 2 0 6 5 1 4>0,6,0*6;3 4 0 2 1 1 5>0,6,0*6;10 4 0 2 1 1 5>0,6,0*6;17 4 0 2 1 1 5>0,6,0*6;24 4 0 2 1 1 5>0,6,0*6;31 4 0 2 1 1 5>0,6,0*6",
        "Display|Glass cabinet|Витрина|28 14 5f3d26 c3c6ca cf9f35|0 0 0 28 8 14 1;2 2 0 24 4 1 3;0 42 0 28 3 14 1;0 8 13 28 34 1 3;0 8 0 1 34 13 1m;1 19 1 26 1 12 c>0,11,0*2;i4 8 5 4 5 4 Y;i12 8 5 5 3 5 h;i20 8 5 4 7 4 b;4 20 5 4 5 4 r;12 20 5 4 7 3 h;19 20 5 5 4 5 e;i4 31 5 5 4 5 C;12 31 5 3 7 3 Y;i19 31 5 4 5 4 p",
        "ColdWall|Open shop fridge|Холодильная горка|44 18 f2efe8 2f62a8 8d9096|0 0 1 44 6 17 1;0 0 16 44 46 2 1;0 42 1 44 4 15 4;0 6 1 1 36 15 1m;1 6 3 42 1 13 G>0,9,0*4;1 41 3 42 1 1 z;0 6 1 44 1 2 r;2 7 4 3 6 8 h>4,0,0*10;1 16 5 4 4 8 *>5,0,0*8;1 25 6 3 5 7 o>4,0,0*10;1 34 7 4 4 6 *>5,0,0*8;1 15 2 42 1 1 y>0,9,0*3;2 2 0 40 1 1 4",
        "Filing|Filing cabinet|Картотека|14 16 8d9096 c3c6ca 26262a|0 0 1 14 30 15 3;1 1 0 12 9 1 1>0,10,0*3;5 4 0 4 1 1 5>0,10,0*3;4 7 0 6 2 1 h>0,10,0*3",
        "ToyShelf|Shelves with toys|Стеллаж с игрушками|40 12 7fb2d0 e9c03f f2efe8|0 0 11 40 40 1 3;0 0 0 40 2 11 1;0 13 0 40 1 11 1>0,13,0*3;0 0 0 1 40 11 1m;o3 2 2 8 7 7 O;o4 8 3 6 5 6 O;5 10 2 1 1 1 k;8 10 2 1 1 1 k;14 2 2 8 4 7 r;14 2 3 2 2 1 k;20 2 3 2 2 1 k;16 6 3 4 2 5 r;o24 2 2 6 6 6 b;31 2 2 6 6 6 y;32 8 3 4 4 4 e;3 14 3 4 4 4 y;7 14 3 4 4 4 b;5 18 3 4 4 4 r;14 14 3 5 7 4 G;15 21 3 3 3 3 G;15 22 2 1 1 1 r;17 22 2 1 1 1 r;o23 14 2 7 7 7 e;32 14 3 5 5 5 p;33 19 4 3 4 3 f;33 23 4 3 1 3 Y;3 27 2 12 4 4 r;4 31 3 3 3 3 k;9 31 2 5 4 4 r;19 27 2 9 2 7 w;23 29 5 1 7 1 w;20 30 4 7 5 1 h;32 27 3 6 8 5 v;32 31 2 6 1 1 y",
        "Folded|Table with folded clothes|Стол со стопками одежды|40 22 c99a62 5f3d26 cf9f35|0 14 0 40 2 22 1;1 0 1 2 14 2 4q;1 4 1 38 1 20 4;3 16 2 9 1 8 *>0,1,0*5;15 16 2 9 1 8 *>0,1,0*3;27 16 2 9 1 8 *>0,1,0*6;3 16 12 9 1 8 *>0,1,0*4;15 16 12 9 1 8 *>0,1,0*6;27 16 12 9 1 8 *>0,1,0*3;4 5 4 11 2 10 *>0,2,0*3;24 5 4 11 2 10 *>0,2,0*2",
        "BookTable|Table with books|Стол с книгами|36 22 5f3d26 9a6a3f cf9f35|0 14 0 36 2 22 1;1 0 1 3 14 3 4q;1 12 1 34 2 20 3;3 16 2 6 2 8 *>0,2,0*3;11 16 2 6 2 8 *>0,2,0*2;19 16 2 6 2 8 *>0,2,0*4;27 16 2 6 2 8 *>0,2,0*1;3 16 13 6 8 2 *>8,0,0*4;4 18 12 4 1 1 h>8,0,0*4;1 16 15 34 1 5 3",
        "Jewels|Jewellery counter|Витрина с украшениями|36 16 5f3d26 cf9f35 cf9f35|0 0 0 36 13 16 1;2 2 0 9 9 1 3>11,0,0*3;0 13 0 36 1 16 5;1 14 1 34 1 14 B;0 14 0 1 7 16 5m;0 20 0 36 1 1 5k;1 20 1 34 1 14 c;4 15 3 3 2 3 Y;10 15 4 2 2 2 h;14 15 3 5 1 4 Y;22 15 4 2 3 2 r;28 15 3 4 2 3 G;5 15 9 4 1 3 h;13 15 9 2 3 2 b;18 15 9 5 1 3 Y;27 15 9 3 3 3 p",
        "BarrelTable|Barrel with a table top|Столик-бочка|18 18 9a6a3f 26262a cf9f35|i0 21 0 18 2 18 2;i2 0 2 14 21 14 1;i1 3 1 16 15 16 1;i1 4 1 16 1 16 4p;i1 16 1 16 1 16 4p;i2 1 2 14 1 14 4p;i2 19 2 14 1 14 4p",
        "MenuB|Menu board|Доска с меню|34 2 26262a f2efe8 cf9f35|0 0 1 34 18 1 1;0 0 0 34 1 1 n;0 17 0 34 1 1 n;0 0 0 1 18 1 nm;12 14 0 10 2 1 y;3 11 0 9 1 1 h>0,-3,0*4;14 11 0 2 1 1 o>0,-3,0*4;19 11 0 8 1 1 h>0,-3,0*4;29 11 0 2 1 1 o>0,-3,0*4",
        "ChalkB|Chalk drawing|Рисунок мелом|18 2 26262a 9a6a3f cf9f35|0 0 1 18 24 1 1;0 0 0 18 1 1 4;0 23 0 18 1 1 4;0 0 0 1 24 1 4m;!4 9 0 1 0 ..h..h....../..h..h....../............/hhhhhhhh..../hOOOOOOhhh../hOOOOOOh.h../hOOOOOOh.h../hOOOOOOhhh../.hOOOOh...../..hhhh......;3 5 0 12 1 1 y;5 3 0 8 1 1 h",
        "WallClock|Wall clock|Настенные часы|12 2 26262a f2efe8 26262a|z0 0 1 12 12 1 1;z1 1 0 10 10 1 4;6 5 0 1 5 1 k;3 5 0 4 1 1 k;5 9 0 2 1 1 r",
        "Blackboard|School blackboard|Школьная доска|56 3 35602f 9a6a3f f2efe8|0 0 1 56 27 2 4;1 1 1 54 25 1 1;0 0 0 56 1 1 4;!3 14 1 1 0 .hh..h.h.hh..hhh.h.h/h..h.h.h...h.....h.h/..h...h..hh..hhh.hhh/.h...h.h.h.........h/hhhh.h.h.hhh.hhh...h;!30 5 1 1 0 ...y.../..yyy../.yyyyy./yyyyyyy/.h...h./.h.h.h./.hhhhh.;!42 9 1 1 0 ..c../.ccc./c.c.c/..c../..c../..c..;6 6 1 16 1 1 h;6 9 1 12 1 1 h;+10 1 0 5 1 1 h;+40 1 0 6 2 1 y",
        "WorldMap|World map|Карта мира|46 2 6fa9c4 5c9440 7a5232|0 0 1 46 26 1 1;0 0 0 46 1 1 5;0 25 0 46 1 1 5;0 0 0 1 26 1 5m;!2 3 0 1 0 ..........hhhhh.........................../...ee.ee..hhhhh......ee....eeeeeeeeee...../.eeeeeeeeeehhhh....eeeee.eeeeeeeeeeeeeeee./.eeeeeeeee..hh.....ee.eeeeeeeeeeeeeeeeee../...eeeeeee........eeeeeeeeeeeeeeeeeeee.e../....eeeeee.......e.eeeeeeeeeeeeeeeeeee..../....eeeeee.......eeeeeeeeeeeeeeeeeeee.e.../.....eeee.........ee.eee.yyeeeeeeeeee...../.....ee..........yyyyyyyyyy.eeeeeeee....../......ee........yyyyyyyyyyy..eee.ee.e...../.......eee......yyyyyyyeyy...ee...e......./.........eeee....eeeeeeeee....e...ee.e..../.........eeeeee......eeeee.......e.ee.ee../.........eeeeee......eeee............e..../..........eeeee......eeee.e.......yyyy..../..........eeee.......eee..e......yyyyyy.../..........eee.........ee.........yyyyyy.../..........ee..........e...........y..yy..e/..........e............................e../..hhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhh...",
        "MirrorR|Round mirror|Круглое зеркало|18 2 cf9f35 a9d3df cf9f35|z0 0 0 18 18 2 1;z2 2 0 14 14 1 4;5 8 0 1 4 1 h;6 11 0 2 2 1 h;9 5 0 1 2 1 h",
        "Sconce|Wall lamp|Бра|6 7 cf9f35 ffe9a0 cf9f35|1 0 6 4 5 1 1;2 2 3 2 1 3 1;2 3 2 2 1 2 1;i1 4 0 4 1 4 1;i0 5 0 6 4 6 4",
        "WallTv|TV on the wall|Телевизор на стене|44 3 26262a 2f62a8 26262a|0 0 1 44 26 2 1;1 1 1 42 24 1 4;1 1 1 42 7 1 E;1 8 1 42 3 1 e;8 11 1 9 3 1 e;10 14 1 5 2 1 e;z31 17 1 5 5 1 y;20 19 1 7 1 1 h",
        "Bunting|Garland of flags|Гирлянда флажков|60 1 f2efe8 b5342e cf9f35|0 6 0 60 1 1 1;1 4 0 4 2 1 r>30,0,0*2;2 2 0 2 2 1 r>30,0,0*2;7 4 0 4 2 1 y>30,0,0*2;8 2 0 2 2 1 y>30,0,0*2;13 4 0 4 2 1 b>30,0,0*2;14 2 0 2 2 1 b>30,0,0*2;19 4 0 4 2 1 e>30,0,0*2;20 2 0 2 2 1 e>30,0,0*2;25 4 0 4 2 1 o>30,0,0*2;26 2 0 2 2 1 o>30,0,0*2",
        "Bulbs|String of light bulbs|Гирлянда лампочек|60 2 26262a ffe9a0 26262a|0 4 1 60 1 1 1;3 3 1 1 1 1 1>9,0,0*7;2 1 0 3 2 2 4>9,0,0*7",
        "Whiteboard|Whiteboard|Белая доска|44 3 f2efe8 2f62a8 8d9096|0 1 1 44 24 2 5;1 2 1 42 22 1 1;0 0 0 44 1 3 5;5 18 1 14 1 1 b;5 15 1 18 1 1 b;5 12 1 10 1 1 b;28 6 1 3 5 1 r;32 6 1 3 9 1 e;36 6 1 3 13 1 b;26 5 1 15 1 1 k;+10 1 0 4 1 1 r;+16 1 0 4 1 1 b",
        "Notice|Notice board|Доска объявлений|32 2 c99a62 9a6a3f cf9f35|0 0 1 32 22 1 1;0 0 0 32 1 1 4;0 21 0 32 1 1 4;0 0 0 1 22 1 4m;3 11 0 7 8 1 h;12 13 0 6 6 1 y;20 9 0 8 10 1 c;4 3 0 9 6 1 p;16 3 0 6 5 1 h;25 3 0 4 4 1 e;6 18 0 1 1 1 r;14 18 0 1 1 1 r;23 18 0 1 1 1 r;8 8 0 1 1 1 b;18 7 0 1 1 1 b",
        "Curios|Masks and shields|Маски и щиты|36 3 9a6a3f b5342e cf9f35|z0 2 1 12 12 2 1;z3 5 0 6 6 1 4;5 7 0 2 2 1 5;14 0 1 8 16 2 4;15 1 0 6 14 1 9;15 10 0 2 2 1 k;19 10 0 2 2 1 k;16 4 0 4 2 1 k;17 6 0 2 4 1 5;13 13 1 10 3 1 Y;24 2 1 12 12 2 2;25 3 0 10 10 1 b;29 3 0 2 10 1 5;25 7 0 10 2 1 5;11 7 2 14 1 1 3",
        "LampDome|Dome lamp|Лампа-купол|12 12 2f8f8c ffe9a0 26262a|d0 1 0 12 6 12 1;i1 0 1 10 1 10 4;i4 6 4 4 2 4 5;5 8 5 2 10 2 5",
        "LampBall|Glass ball lamp|Лампа-шар|10 10 ffe9a0 f2efe8 cf9f35|o0 0 0 10 10 10 1;i3 9 3 4 2 4 5;4 11 4 2 9 2 5",
        "LampPaper|Paper lantern|Бумажный фонарь|14 14 f2efe8 ffe9a0 26262a|o0 0 0 14 12 14 1;i0 3 0 14 1 14 3p>0,3,0*3;i5 11 5 4 1 4 5;6 12 6 2 8 2 5",
        "LampJapan|Japanese lantern|Японский фонарь|12 12 b5342e f2efe8 26262a|i3 0 3 6 1 6 5;i1 1 1 10 14 10 1;i0 3 0 12 10 12 1;i0 4 0 12 1 12 3p>0,3,0*3;4 5 0 4 6 1 h;5 6 0 2 1 1 k;5 9 0 2 1 1 k;i3 15 3 6 1 6 5;5 16 5 2 6 2 5",
        "LampBox|Black box lantern|Чёрный фонарь-коробка|10 10 26262a ffe9a0 26262a|0 0 0 10 1 10 1;1 1 1 8 10 8 4;0 1 0 1 10 1 1q;0 6 0 10 1 10 1;5 1 0 1 10 1 1k;0 1 5 1 10 1 1m;0 11 0 10 1 10 1;2 12 2 6 1 6 1;4 13 4 2 8 2 1",
        "LampCage|Bulb in a cage|Лампочка в клетке|8 8 26262a ffb347 26262a|o2 2 2 4 5 4 4;0 0 3 1 8 2 1m;3 0 0 2 8 1 1k;0 0 3 8 1 2 1;3 0 0 2 1 8 1;i1 7 1 6 2 6 1;3 9 3 2 11 2 1",
        "LampStrip|Long tube lamp|Длинная лампа|40 6 c3c6ca f2efe8 8d9096|0 1 0 40 2 6 1;1 0 1 38 1 4 z;6 3 2 1 9 1 5m",
        "LampRattan|Rattan lamp|Плетёная лампа|18 18 c99a62 ffe9a0 5f3d26|d0 1 0 18 9 18 1;g0 1 0 18 9 18 3;i0 1 0 18 1 18 3;i5 0 5 8 1 8 4;i7 9 7 4 1 4 5;8 10 8 2 9 2 5",
        "LampStar|Moroccan lantern|Восточный фонарь|12 12 cf9f35 6fa9c4 cf9f35|5 0 5 2 1 2 1;u1 1 1 10 5 10 1;n1 6 1 10 5 10 1;g1 1 1 10 10 10 4;i0 6 0 12 1 12 3;i4 11 4 4 1 4 1;5 12 5 2 8 2 3",
        "LampCrystal|Crystal chandelier|Хрустальная люстра|26 26 cf9f35 c3e2ea cf9f35|12 1 12 2 22 2 1;o11 0 11 4 3 4 4;f1 6 1 24 1 24 1;1 6 12 24 1 2 1;12 6 1 2 1 24 1;f1 4 1 24 2 24 4;g1 4 1 24 2 24 0;1 7 12 2 3 2 hm;12 7 1 2 3 2 hk;4 7 4 2 3 2 hq;1 10 12 2 2 2 zm;12 10 1 2 2 2 zk;4 10 4 2 2 2 zq;f7 13 7 12 1 12 1;7 13 12 12 1 2 1;12 13 7 2 1 12 1;f7 11 7 12 2 12 4;g7 11 7 12 2 12 0;i10 20 10 6 1 6 1",
        "Fan|Ceiling fan|Потолочный вентилятор|44 44 7a5232 ffe9a0 cf9f35|0 5 19 44 1 6 1;19 5 0 6 1 44 1;i18 4 18 8 3 8 5;o19 0 19 6 4 6 4;21 7 21 2 7 2 5",
        "Disco|Disco ball|Диско-шар|12 12 c3c6ca f2efe8 26262a|o0 0 0 12 12 12 1;g0 0 0 12 12 12 4;i0 3 0 12 1 12 3p>0,3,0*3;5 12 5 2 6 2 5",
        "LampTiffany|Stained-glass lamp|Витражная лампа|16 16 5c9440 e9c03f cf9f35|d0 1 0 16 7 16 1;g0 1 0 16 7 16 4;i0 1 0 16 1 16 r;i5 0 5 6 1 6 z;i6 7 6 4 2 4 5;7 9 7 2 10 2 5",
        "HangPlant|Hanging plant|Подвесное растение|14 14 f2efe8 5c9440 cf9f35|u2 8 2 10 6 10 1;d0 13 0 14 4 14 e;1 4 3 1 10 1 E;12 2 6 1 12 1 e;4 6 0 1 8 1 e;9 3 13 1 11 1 E;0 7 8 1 7 1 a;l2 14 7 6 25 7 5;l11 14 7 7 25 7 5;6 25 6 2 3 2 5",
        "Shoji|Shoji screen|Сёдзи|28 2 f2efe8 5f3d26 5f3d26|0 0 0 28 44 2 4;2 10 0 24 32 2 1;7 10 0 1 32 2 4>6,0,0*3;2 17 0 24 1 2 4>0,8,0*3",
        "Slats|Slatted screen|Реечная перегородка|28 3 5f3d26 9a6a3f 26262a|0 0 0 28 2 3 1;0 42 0 28 2 3 1;1 2 1 2 40 1 4>4,0,0*7",
        "Lattice|Carved arch|Резная арка|36 4 2f8f8c c99a62 cf9f35|0 0 0 36 46 4 1;z5 13 0 26 26 4 5;z6 14 0 24 24 4 0;8 0 0 20 20 4 5;9 0 0 18 20 4 0;6 0 0 2 18 4 4m;5 18 0 4 2 4 5m;2 41 0 2 3 4 4>5,0,0*7;2 24 0 1 14 4 3m;0 45 0 36 1 4 5",
        "Pillar|Column|Колонна|10 10 f2efe8 cf9f35 cf9f35|0 0 0 10 2 10 3;1 2 1 8 1 8 1;i2 3 2 6 37 6 1;1 40 1 8 2 8 1;0 42 0 10 2 10 4",
        "Planter|Planter box|Ящик с растениями|30 10 5f3d26 5c9440 cf9f35|0 0 0 30 10 10 1;0 8 0 30 1 10 2;1 9 1 28 1 8 N;o1 10 1 8 8 8 e;o8 10 1 7 10 8 E;o14 10 1 8 7 8 e;o21 10 1 8 9 8 a;4 14 1 1 1 1 r;16 14 1 1 1 1 y;24 15 1 1 1 1 r",
        "Beads|Bead curtain|Занавеска из бусин|28 2 9a6a3f b5342e cf9f35|0 42 0 28 2 2 1;1 2 1 1 40 1 4>4,0,0*7;3 6 1 1 36 1 y>4,0,0*7;1 8 1 1 1 1 h>4,0,0*7;1 20 1 1 1 1 h>4,0,0*7;1 32 1 1 1 1 h>4,0,0*7;3 14 1 1 1 1 t>4,0,0*7;3 26 1 1 1 1 t>4,0,0*7",
        "GlassWall|Glass partition|Стеклянная перегородка|32 2 a9d3df 26262a 26262a|0 0 0 32 44 1 1;0 0 0 1 44 2 4m;0 0 0 32 2 2 4;0 42 0 32 2 2 4;15 2 0 2 40 2 4;l4 22 0 11 32 0 h;l19 10 0 27 22 0 h",
        "Rope|Rope barrier|Столбики с канатом|30 6 cf9f35 b5342e cf9f35|i0 0 0 6 1 6 1m;2 1 2 2 14 2 1m;o1 15 1 4 4 4 1m;l4 13 2 14 9 2 r;l14 9 2 25 13 2 r",
        "PlantS|Plant in a pot|Растение в горшке|12 12 b0603f 5c9440 cf9f35|u2 0 2 8 6 8 1;i1 5 1 10 2 10 2;i3 7 3 6 1 6 N;o1 8 1 10 8 10 e;0 10 5 2 2 2 E;10 11 4 2 2 3 a;4 12 0 3 2 2 E;5 15 5 2 3 2 a;3 9 10 3 3 2 e;8 9 1 2 2 2 a",
        "PlantT|Tall plant|Высокое растение|18 18 f2efe8 35602f cf9f35|u4 0 4 10 9 10 1;i5 8 5 8 1 8 N;8 9 8 2 12 2 n;o1 16 4 9 7 9 e;o8 18 6 9 8 8 E;o4 23 3 10 8 9 a;o3 20 9 8 7 8 E;7 30 7 3 3 3 e",
        "PalmR|Palm|Комнатная пальма|26 26 5f3d26 5c9440 cf9f35|8 0 8 10 10 10 1;9 10 9 8 1 8 N;i12 11 12 2 15 2 n;l12 26 12 5 31 12 e;l5 31 12 0 26 12 e;l13 26 12 20 31 12 e;l20 31 12 25 26 12 e;l12 26 12 12 31 5 E;l12 31 5 12 26 0 E;l12 26 13 12 31 20 E;l12 31 20 12 26 25 E;l12 27 12 7 33 7 a;l7 33 7 3 29 3 a;l13 27 12 18 33 7 a;l18 33 7 22 29 3 a;l12 27 13 7 33 18 a;l7 33 18 3 29 22 a;l13 27 13 18 33 18 a;l18 33 18 22 29 22 a",
        "GlobeR|Globe|Глобус|10 10 6fa9c4 5c9440 cf9f35|i2 0 2 6 1 6 5;4 1 4 2 2 2 5;o1 3 1 8 8 8 1;2 6 1 3 3 2 4p;5 5 1 2 2 2 4p;6 7 3 3 2 3 4p;2 4 6 3 3 3 4p;1 5 4 1 3 2 4p;4 11 4 2 1 2 5",
        "Flipchart|Flipchart|Флипчарт|20 16 f2efe8 2f62a8 8d9096|0 12 4 20 22 1 1;0 33 3 20 2 2 5;l2 33 5 0 0 1 5;l17 33 5 19 0 1 5;l9 33 5 9 0 15 5;3 15 4 2 4 1 b;7 15 4 2 8 1 b;11 15 4 2 6 1 r;15 15 4 2 11 1 e;3 29 4 10 1 1 k",
        "Cubicle|Office partition|Офисная перегородка|44 28 8d9096 c3c6ca 26262a|0 0 26 44 26 2 3;1 3 25 42 22 1 4;0 0 0 2 26 27 3;2 3 1 1 22 25 4;8 14 24 4 4 1 y;14 16 24 3 4 1 p;20 12 24 6 6 1 h",
        "HospBed|Hospital bed|Больничная койка|20 40 f2efe8 7fb2d0 c3c6ca|1 0 2 1 8 1 5q;1 8 1 18 2 38 5;1 10 1 18 3 38 1;1 11 1 18 3 24 4;1 13 23 18 1 3 h;4 13 29 12 3 8 h;0 8 39 20 14 1 5;1 12 39 18 8 1 1;0 8 0 20 9 1 5;1 10 0 18 5 1 1;0 14 12 1 1 14 5m;0 9 12 1 5 1 5m;0 9 25 1 5 1 5m",
        "Drip|Drip stand|Капельница|10 10 c3c6ca c3e2ea c3c6ca|4 1 4 1 34 1 1;0 0 4 10 1 1 1;4 0 0 1 1 10 1;2 34 4 6 1 1 1;1 27 3 3 7 2 4;2 25 4 1 2 1 h;7 29 4 1 5 1 1",
        "Zabuton|Floor cushion|Подушка на полу|14 14 b5342e cf9f35 cf9f35|1 0 1 12 3 12 1;0 1 0 14 1 14 3;2 3 2 10 1 10 2;6 4 6 2 1 2 4;0 0 0 1 1 1 4q",
        "Podium|Small podium|Подиум|16 16 f2efe8 c3c6ca cf9f35|0 0 0 16 2 16 3;1 2 1 14 13 14 1;0 15 0 16 1 16 5",
        "Sink|Sink for a counter|Мойка|18 14 c3c6ca 8d9096 8d9096|0 0 0 18 1 14 1;1 -4 1 16 4 11 5;2 -3 2 14 4 9 0;8 0 12 2 7 1 5;8 6 8 2 1 5 5;8 5 8 2 1 1 5;5 1 12 2 1 1 r;11 1 12 2 1 1 b",
        "Hob|Hob for a counter|Варочная панель|18 14 26262a b5342e 8d9096|0 0 0 18 1 14 1;i2 0 2 5 1 5 4>9,0,0*2;i2 0 8 5 1 5 6>9,0,0*2;i2 1 8 5 4 5 G;6 3 10 3 1 1 k;6 0 0 1 1 1 h>2,0,0*4" };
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
