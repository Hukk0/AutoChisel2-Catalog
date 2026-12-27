using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class AppliancesGenerator : IShapeGenerator
{
    public string Name => "Appliances";
    public string DisplayName => Lang.L("Household and office machines", "Бытовая и офисная техника");
    public string Description => Lang.L(
        "Machines for the house and the office in the size of the player: retro and wide fridges, cookers, microwave, toaster, kettle, mixer, washing machine, vacuum cleaners, iron with a board, sewing machines, fans, air conditioner, heaters, stove, radio, telephone, computers, printer, copier, typewriter, cameras, stereo, boom box, water cooler, generator, lawn mower, satellite dish, server rack, solar panel.",
        "Техника для дома и офиса в рост игрока: ретро- и двухдверный холодильники, плиты, микроволновка, тостер, чайник, комбайн, стиральная машина, пылесосы, утюг с доской, швейные машинки, вентиляторы, кондиционер, обогреватель, печка-буржуйка, приёмник, телефон, компьютеры, принтер, копир, печатная машинка, фотоаппарат, проектор, музыкальный центр, магнитофон, кулер, генератор, газонокосилка, тарелка, серверная стойка, солнечная панель.");

    public ShapeParameter[] Parameters => Common(ApplianceThings, "Machine", "Прибор", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, ApplianceThings);

    static readonly string[] ApplianceThings = {
        "FridgeRetro|Retro fridge|Ретро-холодильник|16 18 7fb2d0 f2efe8 c3c6ca|1 0 2 14 2 14 k;0 2 2 16 31 16 1;1 33 3 14 1 14 1;0 2 1 16 20 1 1;0 23 1 16 10 1 1;0 22 2 16 1 1 3;1 2 0 14 20 1 2;1 23 0 14 10 1 2;12 13 -1 1 7 1 5;12 24 -1 1 5 1 5;3 29 -1 4 1 1 5;+4 14 -1 3 4 1 h;+5 17 -2 1 1 1 r;+3 10 -1 2 2 1 y;+8 17 -1 2 2 1 r",
        "FridgeWide|Side-by-side fridge|Двухдверный холодильник|28 18 c3c6ca 484a50 8d9096|1 0 2 26 2 15 k;0 2 2 28 42 16 1;0 2 1 14 42 1 1;14 2 1 14 42 1 1;13 2 1 1 42 1 3m;11 12 0 1 20 1 5m;17 20 0 8 11 1 4;18 21 0 6 6 1 0;18 28 0 6 2 1 C;18 21 0 6 1 1 5;20 26 0 2 2 1 5;0 44 2 28 1 16 3;+4 24 0 3 4 1 h;+4 28 0 1 1 1 r;+7 20 0 2 2 1 y",
        "Cooker|Cooker|Плита с духовкой|16 17 f2efe8 26262a c3c6ca|1 0 2 14 1 14 k;0 1 1 16 14 16 1;0 15 0 16 1 17 5;2 3 0 12 7 1 4;3 4 -1 10 5 1 K;4 5 -2 8 3 1 o;2 11 -1 12 1 1 5;2 11 0 1 1 1 5>11,0,0*2;2 13 0 1 1 1 4>2,0,0*3;9 13 0 1 1 1 4>2,0,0*3;0 16 16 16 5 1 5;f2 16 3 5 1 5 4;f9 16 3 5 1 5 4;f2 16 9 5 1 5 4;f9 16 9 5 1 5 4;+i9 17 9 6 5 6 r;+i9 22 9 6 1 6 G;+11 23 11 2 1 2 k;+i2 17 3 6 2 6 K;+4 17 -2 1 1 5 k;+4 18 5 2 1 2 y",
        "Hood|Cooker with a hood|Плита с вытяжкой|24 17 484a50 c3c6ca cf9f35|0 0 1 24 15 16 1;0 15 0 24 1 17 5;0 0 1 24 2 1 k;2 4 0 12 7 1 k;3 5 -1 10 4 1 o;1 12 -1 14 1 1 5;16 4 0 7 8 1 3;16 11 -1 7 1 1 5;2 13 0 1 1 1 5>3,0,0*7;f2 16 3 5 1 5 k>7.5,0,0*3;f2 16 9 5 1 5 k>7.5,0,0*3;0 16 16 24 32 1 4;2 18 15 20 1 1 5;0 34 3 24 3 13 1;n4 37 5 16 6 11 1;8 43 8 8 5 8 1;0 34 2 24 1 1 5;+i2 17 9 6 6 6 r;+i2 22 9 6 1 6 7;+4 19 15 1 14 1 0;+5 19 15 1 5 1 w;+9 19 15 2 5 1 k;+14 19 15 1 6 1 w;+i17 17 3 5 2 5 5;+19 18 -2 1 1 5 k",
        "Microwave|Microwave oven|Микроволновка|18 11 c3c6ca 26262a 5c9440|1 0 2 2 1 2 kq;0 1 1 18 9 10 1;6 2 0 11 7 1 4;7 3 -1 9 5 1 K;5 2 -1 1 7 1 1;1 7 0 3 2 1 4;1 7 -1 3 1 1 5;1 5 0 1 1 1 h>2,0,0*2;1 3 0 1 1 1 h>2,0,0*2;1 2 0 3 1 1 3;+9 4 -2 4 2 1 o",
        "Toaster|Toaster|Тостер|12 8 b5342e c3c6ca 26262a|1 0 1 2 1 1 5q;0 1 0 12 7 8 1;1 8 1 10 1 6 4;2 8 2 8 1 1 5;2 8 5 8 1 1 5;+2 8 2 7 5 1 F;+3 9 2 5 3 1 l;+3 8 5 7 4 1 F;+4 9 5 5 2 1 l;-1 5 3 1 1 2 5;-1 2 3 1 1 1 y;12 4 3 0 1 2 5",
        "Kettle|Electric kettle|Электрочайник|12 10 f2efe8 26262a c3c6ca|i1 0 0 10 1 10 4;n1 1 0 10 9 10 1;i3 10 2 6 1 6 4;5 11 4 2 1 2 5;10 8 4 2 2 2 1;11 9 4 1 1 2 1;0 8 4 2 1 2 4;-2 3 4 1 6 2 4;-2 8 4 4 1 2 4;-1 3 4 2 1 2 4;5 3 0 1 5 1 C;4 1 -1 3 1 1 5",
        "Mixer|Stand mixer|Кухонный комбайн|10 18 b5342e c3c6ca f2efe8|1 0 0 8 2 17 1;2 2 12 6 8 4 1;z1 9 0 8 6 16 1;1 11 0 8 1 1 4;4 11 -1 2 2 1 4;1 10 6 1 1 1 5m;4 6 4 2 3 2 4;i1 3 0 8 5 8 4;i2 7 1 6 1 6 5;4 5 4 2 3 2 5;i2 2 1 6 1 6 4;0 11 10 1 1 1 k;+3 8 2 1 1 1 y",
        "Blender|Blender|Блендер|10 10 26262a a9d3df b5342e|0 0 0 10 1 10 5;n1 1 1 8 4 8 1;4 1 0 2 1 1 5;2 1 0 1 1 1 h;7 1 0 1 1 1 h;u1 5 1 8 10 8 4;u1 5 1 8 6 8 p;f1 9 1 8 1 8 r;0 7 4 1 6 2 4;0 13 4 2 1 2 4;0 7 4 2 1 2 4;i1 15 1 8 1 8 1;4 16 4 2 1 2 1",
        "Washer|Washing machine|Стиральная машина|16 17 f2efe8 484a50 7fb2d0|1 0 2 14 1 14 k;0 1 1 16 16 16 1;r2 3 0 11 11 1 g;z3 4 0 9 9 1 4;z4 5 -1 7 7 1 5;5 6 -1 3 2 1 h;8 8 -1 2 2 1 r;1 14 0 6 2 1 G;9 14 0 3 2 1 4;9 15 -1 2 1 1 e;13 14 0 2 2 1 4;13 15 -1 1 1 1 h;0 17 1 16 1 16 G;+2 18 5 4 5 3 b;+2 23 5 4 1 3 h;+9 18 4 6 2 7 h;+9 20 4 6 1 7 p",
        "Laundry|Washer and dryer tower|Стиральная и сушильная колонна|16 17 c3c6ca 484a50 7fb2d0|0 0 1 16 17 16 1;r2 2 0 11 11 1 S;z3 3 0 9 9 1 4;z4 4 -1 7 7 1 5;1 14 0 5 2 1 h;9 14 0 5 2 1 k;10 15 -1 3 1 1 e;0 17 1 16 1 16 3;0 18 1 16 17 16 1;r2 20 0 11 11 1 S;z3 21 0 9 9 1 k;5 23 -1 5 3 1 o;1 32 0 5 2 1 h;9 32 0 5 2 1 k;10 33 -1 3 1 1 r;+3 35 5 9 5 8 w;+4 38 6 7 3 6 h",
        "Vacuum|Vacuum cleaner|Пылесос|18 30 b5342e 26262a c3c6ca|z3 2 14 11 9 15 1;3 2 15 11 3 13 1;e2 0 20 2 8 8 4;e13 0 20 2 8 8 4;6 11 17 5 1 8 4;6 11 18 5 2 1 4;6 11 24 5 2 1 4;6 12 18 5 1 7 4;7 5 13 3 3 2 4;8 6 7 1 1 6 4;8 6 7 1 8 1 4;l8 14 7 8 20 4 4;l8 20 4 8 2 -3 5;l9 20 4 9 2 -3 5;3 0 -5 12 2 3 4;4 2 -4 10 0 2 5;3 1 -5 12 1 3 1",
        "RobotVacuum|Robot vacuum with a cat|Робот-пылесос с котом|14 14 f2efe8 26262a db7a2b|i0 0 0 14 3 14 1;i0 0 0 14 1 14 4;f1 3 1 12 0 12 3;i5 3 1 4 1 4 4;6 4 2 2 0 2 e;+o3 3 4 8 7 8 5;+o4 8 1 6 6 6 5;+4 13 3 1 2 1 5m;+9 13 3 1 2 1 5;+5 11 1 1 1 1 e;+8 11 1 1 1 1 e;+6 10 0 2 1 1 p;+4 3 2 2 3 2 h;+8 3 2 2 3 2 h;+11 4 9 1 1 3 5;+11 4 11 1 5 1 5;+6 8 11 2 1 1 O",
        "Iron|Iron and ironing board|Утюг и гладильная доска|40 12 7fb2d0 c3c6ca b5342e|l6 0 1 30 14 1 4;l30 0 1 6 14 1 4;l6 0 10 30 14 10 4;l30 0 10 6 14 10 4;6 0 1 1 1 10 4;30 0 1 1 1 10 4;0 15 0 34 2 12 1;34 15 1 4 2 10 1;38 15 3 2 2 6 1;2 17 1 3 0 10 9>8,0,0*4;+3 17 3 9 1 6 K;+4 18 3 7 2 6 5;+12 17 4 2 1 4 K;+5 22 5 5 1 2 5;+5 20 5 1 2 2 5;+9 20 5 1 2 2 5;+16 17 0 12 1 12 h;+20 17 -1 4 0 1 h;+16 13 -1 12 5 1 h;+21 18 3 2 0 6 b",
        "Sewing|Sewing machine|Швейная машинка|20 10 26262a cf9f35 9a6a3f|0 0 0 20 2 10 5;1 2 1 18 1 8 1;2 3 3 4 7 4 1;2 9 3 15 4 4 1;14 5 3 3 5 4 1;15 3 4 1 3 1 g;14 3 3 3 0 3 g;e1 6 1 1 8 8 4;1 9 1 1 2 8 4;1 6 4 1 8 2 4;0 9 4 1 2 2 g;5 10 2 7 1 1 4;3 6 2 2 2 1 4;+5 13 4 1 3 1 w;+4 14 4 3 2 2 r;+12 13 4 1 2 1 g;+8 3 1 9 1 7 b;+8 2 0 9 1 1 b",
        "SewingTable|Treadle sewing machine|Ножная швейная машинка|32 16 26262a cf9f35 9a6a3f|0 16 0 32 2 16 5;2 14 1 28 2 14 5;6 14 0 6 2 1 W;20 14 0 6 2 1 W;8 14 -1 2 1 1 4;22 14 -1 2 1 1 4;3 0 2 2 2 12 1m;4 2 3 1 12 1 1m;4 2 12 1 12 1 1m;l4 2 3 4 13 12 1m;l4 13 3 4 2 12 1m;4 6 8 24 1 1 1;8 2 3 16 1 9 1;9 2 5 14 1 1 0;9 2 8 14 1 1 0;e24 3 4 1 10 10 1;24 7 4 1 1 10 1;24 3 8 1 10 1 1;9 18 4 16 1 7 1;10 19 6 4 6 3 1;10 24 6 13 3 3 1;20 20 6 3 4 3 1;21 19 7 1 2 1 g;e9 21 4 1 7 7 4;12 25 5 7 1 1 4;+12 27 7 1 3 1 r;+15 19 4 8 1 6 e",
        "DeskFan|Desk fan|Настольный вентилятор|14 10 7fb2d0 c3c6ca 26262a|i3 0 1 8 2 8 1;5 1 1 1 1 1 5>3,0,0*2;6 2 5 2 7 2 1;5 9 4 4 4 4 1;r1 5 0 12 12 1 4;r3 7 0 8 8 1 4;z6 10 -1 2 2 2 5;z1 5 2 12 12 0 0;5 11 1 3 4 1 9;5 7 1 2 4 1 9;8 8 1 4 3 1 9;2 10 1 4 3 1 9;r1 5 3 12 12 1 4;6 5 0 1 12 1 4;1 10 0 12 1 1 4;6 9 -1 2 2 1 5;6 10 2 2 2 2 5;1 10 1 1 2 2 4m;6 5 1 2 1 2 4;6 16 1 2 1 2 4",
        "StandFan|Standing fan|Напольный вентилятор|16 16 f2efe8 7fb2d0 484a50|7 0 1 2 1 14 5;1 0 7 14 1 2 5;i5 1 5 6 1 6 1;7 2 7 2 16 2 5;5 16 5 6 5 6 1;4 13 5 1 1 1 k;r1 12 2 14 14 1 5;r4 15 2 8 8 1 5;1 18 2 14 1 1 5;8 12 2 1 14 1 5;4 21 3 4 3 1 4;9 20 3 3 4 1 4;8 14 3 4 3 1 4;4 14 3 3 4 1 4;7 18 1 2 2 5 1;r1 12 4 14 14 1 5",
        "AirCon|Air conditioner|Кондиционер|28 8 f2efe8 c3c6ca 5c9440|0 0 7 28 9 1 g;0 1 1 28 9 6 1;1 10 2 26 1 5 1;1 0 2 26 1 5 1;2 2 0 24 1 1 4;2 4 0 24 5 1 2;2 1 0 24 1 1 k;20 5 -1 3 2 1 k;20 6 -1 2 1 1 5;+3 -1 1 1 2 1 C>5,0,0*5;+4 -3 1 1 2 1 c>5,0,0*5",
        "Heater|Oil radiator|Масляный радиатор|24 10 f2efe8 26262a c3c6ca|2 0 1 2 2 8 4m;2 2 1 2 14 8 1>3,0,0*6;3 3 3 17 2 4 3;3 12 3 17 2 4 3;20 2 1 3 13 8 3;21 11 0 2 2 1 4;21 8 0 2 1 1 r;l22 4 9 26 0 9 4",
        "Stove|Pot-bellied stove|Печка-буржуйка|18 18 26262a db7a2b c3c6ca|2 0 2 2 3 2 1q;i1 3 1 16 2 16 1;i2 5 2 14 11 14 1;i1 9 1 16 1 16 3;i1 16 1 16 1 16 1;i3 17 3 12 1 12 3;5 6 1 8 7 2 1;6 7 0 6 5 1 4;6 7 -1 1 5 1 1>2,0,0*3;6 12 -1 6 1 1 1;12 9 -1 1 1 1 5;5 3 0 8 1 2 3;7 18 10 4 14 4 1;6 24 9 6 1 6 5;7 32 10 4 3 9 1;+3 18 3 6 4 6 b;+4 22 4 4 1 4 b;+5 23 5 2 1 2 k;+2 20 5 1 1 1 b;+13 0 4 9 3 3 w;+14 3 5 7 3 3 l",
        "Radio|Valve radio|Ламповый приёмник|18 10 7d3f2a e6d7b4 cf9f35|1 0 1 2 1 8 kq;0 1 1 18 10 9 1;1 11 1 16 1 9 1;3 12 1 12 1 9 1;8 3 0 9 7 1 4;8 3 -1 1 7 1 Y>2,0,0*5;1 8 0 6 2 1 h;3 8 -1 1 2 1 r;1 4 0 2 2 1 5;5 4 0 2 2 1 5;1 2 0 16 1 1 5;+3 13 3 12 1 5 h;+7 14 4 3 4 3 y;+l13 13 8 17 22 8 5",
        "Phone|Rotary telephone|Дисковый телефон|14 12 b5342e f2efe8 cf9f35|1 0 0 12 2 11 1;2 2 1 10 2 9 1;3 4 3 8 2 6 1;3 6 5 2 1 2 1m;0 7 4 14 1 4 3;0 5 4 3 3 4 3m;s4 2 0 6 5 4 1;!4 2 -1 1 0 .4444./4k44k4/445544/445544/4k44k4/.4444.;+0 0 8 2 1 1 k;+-1 0 6 1 1 3 k",
        "PC|Computer with a screen|Компьютер с монитором|34 16 26262a c3c6ca 2f62a8|13 0 7 8 1 6 4;16 1 9 2 5 2 4;7 5 7 20 13 2 1;8 6 6 18 11 1 5;!11 8 5 1 0 ...yy......./..yyyy....../...yy..eee../......eeeee./.eeeeeeeeeee/.eeeeeeeeeee;9 14 5 3 2 1 h;6 0 0 16 1 5 4;7 1 1 14 1 1 h>0,0,2*2;23 0 1 3 1 4 4;24 1 1 1 0 1 r;0 0 2 6 14 14 1;1 1 1 4 12 1 3;2 10 0 2 1 1 e;1 8 0 4 1 1 4;1 3 0 1 4 1 v>1.5,0,0*3;+29 0 3 3 4 3 h;+29 4 3 3 0 3 N;+28 1 4 1 2 1 h",
        "Laptop|Laptop|Ноутбук|18 16 c3c6ca 26262a 2f62a8|1 0 1 16 1 11 1;2 1 6 14 0 4 4;2 1 6 14 1 1 4>0,0,2*3;6 1 2 6 0 3 3;1 1 11 16 11 1 1;2 2 10 14 9 1 5;!4 3 9 1 0 .hhhhhhh../........../.yyyyy..../.eeeeeee../.rrr......;+-2 0 3 2 1 3 k;+-2 0 8 3 4 3 h",
        "RetroPC|Old home computer|Старый компьютер|20 20 e6d7b4 26262a 5c9440|1 0 6 18 5 13 1;2 2 5 7 2 1 3;3 3 4 5 0 1 4;12 2 5 5 1 1 3>0,1,0*2;13 3 4 1 1 1 5;3 5 9 14 1 9 3;2 6 7 16 13 6 1;4 7 13 12 10 5 1;3 7 6 14 11 1 1;4 8 5 12 9 1 4;!5 9 4 1 0 .555555.../........../.55.5555../........../.5555...../........../.5.5......;15 7 5 1 1 1 r;1 0 0 18 1 4 1;2 1 0 16 1 1 9>0,0,2*2;4 1 3 11 1 0 h",
        "Printer|Printer|Принтер|18 16 f2efe8 484a50 2f62a8|0 0 3 18 7 12 1;1 7 4 16 2 10 1;2 9 12 14 5 1 4;3 9 11 12 6 1 h;2 3 2 14 2 1 4;3 3 -2 12 1 6 h;3 2 -1 12 1 5 3;3 4 -2 9 0 1 g;12 7 3 4 1 1 5;2 7 3 1 1 1 e;4 7 3 1 1 1 r;+4 4 -1 6 1 1 r;+4 4 1 8 1 1 b",
        "Copier|Office copier|Офисный копир|22 20 f2efe8 484a50 7fb2d0|1 0 2 20 1 17 k;0 1 1 22 14 19 1;1 2 0 20 3 1 3>0,4,0*3;8 3 -1 6 1 1 4>0,4,0*3;0 15 1 22 3 19 4;0 18 1 22 3 19 1;1 21 3 20 2 16 4;-1 18 -1 8 1 3 1;0 19 -1 6 0 2 5;12 16 0 8 1 1 h;22 16 5 5 1 10 1;22 17 6 5 1 8 h;+3 23 4 8 2 6 h;+12 23 5 6 1 8 b",
        "Typewriter|Typewriter|Печатная машинка|18 16 26262a f2efe8 cf9f35|1 0 1 16 2 14 1;s2 2 1 14 5 7 1;2 2 8 14 7 6 1;3 3 0 1 1 1 4>2,0,0*6;4 4 1 1 1 1 4>2,0,0*6;3 5 3 1 1 1 4>2,0,0*6;5 2 -1 8 1 1 4;4 8 7 10 1 1 5;0 9 9 18 3 3 3;-1 10 10 1 1 1 5;18 10 10 1 1 1 5;17 11 8 1 2 1 5;4 11 9 10 9 1 h;5 18 8 7 1 1 g;5 16 8 5 1 1 g;5 14 8 8 1 1 g",
        "Camera|Old camera on a tripod|Старинный фотоаппарат|18 24 7d3f2a 26262a cf9f35|l3 0 2 8 18 10 w;l14 0 2 9 18 10 w;l8 0 21 8 18 12 w;l5 7 4 12 7 4 w;5 18 5 8 1 14 1;4 19 15 10 10 3 1;5 20 13 8 8 2 4;6 21 10 6 6 3 k;5 20 11 8 8 1 4;5 20 9 8 8 1 4;5 19 7 8 9 2 1;z7 22 4 4 4 3 5;z8 23 3 2 2 1 C;13 24 7 1 1 1 5;4 28 16 10 1 4 k;+3 18 18 12 12 1 k;+3 16 19 12 12 1 k;+13 18 8 1 2 1 r",
        "Projector|Film projector|Кинопроектор|12 26 484a50 c3c6ca cf9f35|1 0 6 10 2 14 1;3 2 7 6 10 11 1;2 4 8 1 6 8 3;z4 7 1 4 4 6 5;z4 7 0 4 4 1 c;e3 13 0 1 12 12 4;e8 13 0 1 12 12 4;e4 14 1 4 10 10 k;5 12 6 2 7 1 1;e3 13 14 1 12 12 4;e8 13 14 1 12 12 4;e4 15 15 4 8 8 k;5 10 14 2 9 1 1;3 12 7 6 1 11 5;2 5 17 1 1 1 r;2 5 15 1 1 1 e",
        "HiFi|Stereo system|Музыкальный центр|46 14 9a6a3f 26262a c3c6ca|0 0 1 11 26 12 1m;1 1 0 9 24 1 4m;r2 2 -1 7 7 1 5m;z3 3 -1 5 5 1 Km;r2 11 -1 7 7 1 5m;z3 12 -1 5 5 1 Km;4 21 -1 3 3 1 5m;14 0 1 18 2 12 1;14 2 2 18 4 11 4;15 3 1 9 2 1 C;27 3 1 3 2 1 5;14 7 2 18 4 11 5;14 6 2 18 1 10 1;15 8 1 1 2 1 k>2,0,0*5;27 8 1 3 2 1 k;14 11 2 18 2 11 1;13 13 1 20 2 13 1;i17 15 2 11 1 11 k;i21 16 6 3 1 3 r;29 15 11 2 2 2 5;l29 17 11 25 17 6 5",
        "BoomBox|Boom box|Магнитофон|22 7 484a50 c3c6ca b5342e|0 0 0 22 11 7 1;0 9 -1 22 1 1 4;r1 1 -1 7 7 1 4;z2 2 -1 5 5 1 k;4 4 -2 1 1 1 5;r14 1 -1 7 7 1 4;z15 2 -1 5 5 1 k;17 4 -2 1 1 1 5;9 2 -1 4 3 1 k;9 3 -2 4 1 1 h;9 6 -1 4 1 1 C;9 8 -1 1 1 1 5>2,0,0*2;5 11 1 1 1 1 5>2,0,0*6;0 11 3 1 3 1 4m;0 14 3 22 1 1 4;+l20 11 5 28 21 5 5",
        "Boiler|Water heater|Водонагреватель|14 12 f2efe8 2f62a8 b5342e|2 4 10 10 20 2 g;i1 3 0 12 22 11 1;d1 25 0 12 2 11 1;i2 1 1 10 2 9 3;5 8 -1 4 4 1 h;6 9 -2 2 1 1 r;5 14 -1 4 1 1 4;4 -4 4 1 5 1 4;9 -4 4 1 5 1 5;4 -4 4 1 1 6 4;9 -4 4 1 1 6 5",
        "Cooler|Water cooler|Кулер с водой|12 13 f2efe8 7fb2d0 b5342e|0 0 1 12 20 12 1;1 2 0 10 6 1 2;2 10 0 8 6 1 3;3 10 -1 6 1 1 g;3 13 -1 2 2 1 4;7 13 -1 2 2 1 5;1 17 0 10 2 1 G;i3 20 4 6 1 6 g;i1 21 2 10 12 10 4;f1 24 2 10 1 10 C;f1 28 2 10 1 10 C;i3 33 4 6 1 6 9;+3 11 -1 3 2 1 h;+12 3 3 2 9 3 h",
        "Console|Game console and pads|Приставка с геймпадами|22 16 26262a c3c6ca b5342e|4 0 6 14 3 9 4;5 3 7 12 1 7 1;8 4 9 6 5 2 5;8 4 10 6 5 1 3;8 7 8 6 1 1 h;5 1 5 3 1 1 k;14 1 5 1 1 1 r;l6 1 5 4 0 3 k;l15 1 5 16 0 3 k;1 0 0 8 2 3 1;1 0 -1 2 2 1 1;7 0 -1 2 2 1 1;2 2 1 1 1 1 r;3 2 0 1 0 1 y;6 2 0 1 1 1 g;12 0 0 8 2 3 1;12 0 -1 2 2 1 1;18 0 -1 2 2 1 1;13 2 1 1 1 1 e;14 2 0 1 0 1 b;17 2 0 1 1 1 g;+0 0 8 3 4 5 b;+0 4 8 3 1 5 r",
        "Generator|Petrol generator|Бензиновый генератор|24 16 b5342e 26262a c3c6ca|1 0 1 1 16 1 4q;1 0 1 1 1 14 4m;1 15 1 1 1 14 4m;1 15 1 22 1 1 4k;1 1 1 22 1 1 4k;4 0 3 3 2 10 k;17 0 3 3 2 10 k;3 2 3 8 8 10 5;4 3 2 1 6 1 K>2,0,0*3;11 2 3 10 7 10 K;12 3 2 8 5 1 4;13 4 1 2 2 1 h;17 4 1 2 2 1 h;15 6 1 1 1 1 r;3 10 3 18 5 10 1;i10 15 7 3 1 3 4;5 11 2 6 2 1 h;+21 3 6 2 3 3 g",
        "Mower|Lawn mower|Газонокосилка|18 34 5c9440 26262a c3c6ca|e0 0 1 2 6 6 4m;e0 0 13 2 7 7 4m;2 2 1 14 4 18 1;1 3 5 16 2 10 1;i5 6 5 8 4 8 4;i6 10 6 6 1 6 r;8 11 8 2 1 2 k;4 2 19 10 7 8 K;4 9 19 10 1 9 k;l3 5 18 3 22 32 5m;3 22 32 12 1 1 4;3 14 26 12 1 1 5;+2 0 -3 14 1 4 e;+4 1 -2 1 1 1 e>4,0,0*3",
        "Dish|Satellite dish|Спутниковая тарелка|20 16 f2efe8 484a50 c3c6ca|i6 0 6 8 1 8 g;9 1 9 2 9 2 4;8 9 7 4 3 4 4;z1 7 6 18 18 1 1;z2 8 5 16 16 1 1;z3 9 5 14 14 1 0;z2 8 6 16 16 1 3;r1 7 4 18 18 1 1;l10 8 4 10 13 -1 4;l4 21 4 9 15 -1 4;l15 21 4 10 15 -1 4;8 13 -2 4 3 2 5",
        "Server|Server rack|Серверная стойка|18 20 26262a 484a50 7fb2d0|0 0 0 18 38 20 1;1 1 -1 16 36 1 k;2 2 -1 14 3 1 4>0,4,0*9;3 3 -2 1 1 1 e>0,4,0*9;5 3 -2 1 1 1 e>0,4,0*8;7 3 -2 1 1 1 y>0,8,0*4;10 3 -2 5 1 1 g>0,4,0*9;5 35 -2 1 1 1 r;3 19 -2 1 7 1 5;4 15 -2 1 8 1 y;15 7 -2 1 12 1 b",
        "Solar|Solar panel|Солнечная панель|34 20 24365f 7fb2d0 c3c6ca|3 0 15 2 16 2 5m;3 0 4 2 5 2 5m;l4 0 5 4 0 15 5m;s1 4 2 32 14 15 5;s1 5 1 32 14 15 1;l1 5 1 1 18 14 5>8,0,0*4;l32 5 1 32 18 14 5;1 5 1 32 1 1 5;1 9 4 32 1 1 5;1 13 9 32 1 1 5;1 18 14 32 1 2 5" };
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
