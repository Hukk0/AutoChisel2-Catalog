using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ShopFittingsGenerator : IShapeGenerator
{
    public string Name => "ShopFittings";
    public string DisplayName => Lang.L("Shop and café equipment", "Магазин и кафе: оборудование");
    public string Description => Lang.L(
        "Fittings for a shop, a café or a bar in the size of the player: counters and tills, pastry case, coffee machine and grinder, fridges, vending and claw machines, shelves with goods, clothes rails and tailor's dummies, shoes, hats, flowers, bread, menu boards, trolley, scales, jukebox, beer taps, sushi, pizza oven, fitting room, cash machine, photo booth.",
        "Обстановка для магазина, кафе или бара в рост игрока: прилавки и кассы, витрина с выпечкой, кофемашина и кофемолка, холодильники, торговый автомат и автомат с игрушками, стеллажи с товаром, вешалки и манекены, обувь, шляпы, цветы, хлеб, меню, тележка, весы, музыкальный автомат, пивные краны, суши, печь для пиццы, примерочная, банкомат, фотобудка.");

    public ShapeParameter[] Parameters => Common(ShopThings, "What", "Что", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, ShopThings);

    static readonly string[] ShopThings = {
        "Counter|Counter with a till|Прилавок с кассой|48 16 9a6a3f e6d7b4 cf9f35|1 0 2 46 1 13 k;0 1 1 48 13 15 1;2 3 0 14 9 1 2>15,0,0*3;8 7 -1 2 1 1 5>15,0,0*3;0 14 0 48 2 16 4;8 16 5 11 2 8 K;8 18 7 11 5 2 K;9 19 9 9 3 1 C;10 18 6 7 1 1 r;+i31 16 5 4 1 4 5;+32 17 6 2 1 2 5;+u22 16 4 6 3 6 l;+22 19 4 2 2 2 *>2,0,0*3;+22 19 6 2 2 2 *>2,0,0*3;+38 16 4 7 1 6 h;+39 17 5 1 1 4 b;+14 5 15 1 1 1 5",
        "Pastry|Pastry case|Витрина с выпечкой|36 20 7a5232 26262a c3c6ca|1 0 3 34 1 16 k;0 1 2 36 9 18 1;2 3 1 9 5 1 2>11.5,0,0*3;0 10 1 36 1 19 4;0 11 1 1 11 1 4m;0 22 2 1 2 2 4m;0 24 4 36 2 16 1;0 11 2 1 11 17 cm;0 22 4 1 2 15 cm;0 11 19 36 13 1 3;1 17 7 34 1 12 5;1 23 5 34 1 1 y;+i3 11 5 9 4 9 P;+i4 15 6 7 1 7 h;+6 16 8 3 1 3 r;+i14 11 5 9 3 9 N;+i14 14 5 9 1 9 H;+17 15 7 1 1 1 r>2,0,2*2;+i25 11 5 9 5 9 y;+i25 13 5 9 1 9 h;+28 16 8 3 1 3 b;+3 18 9 3 2 3 o>5.4,0,0*6;+3 20 9 3 1 3 *>5.4,0,0*6;+6 11 3 3 2 1 h>11,0,0*3",
        "Espresso|Espresso machine|Кофемашина|24 14 b5342e c3c6ca cf9f35|1 0 1 2 2 2 kq;0 2 0 24 2 14 4;1 4 0 22 0 8 k;0 4 8 24 9 6 1;0 10 2 24 5 12 1;0 15 3 24 1 10 4;0 16 3 24 1 1 5;0 16 3 1 1 10 5m;4 8 3 4 2 4 4;5 8 -1 2 1 4 k;16 8 3 4 2 4 4;17 8 -1 2 1 4 k;2 5 4 1 5 1 5m;10 11 1 4 3 1 h;11 12 0 1 1 1 r;4 12 1 1 1 1 y>2,0,0*3;16 12 1 1 1 1 y>2,0,0*3;+3 16 5 3 3 3 h>4,0,0*5;+4 16 9 3 2 3 h>4,0,0*4;+5 4 3 3 2 3 h;+16 4 3 3 2 3 h;+17 5 4 1 1 1 N;+6 5 4 1 1 1 N",
        "Grinder|Coffee grinder|Кофемолка|10 12 2f8f8c c3c6ca 26262a|1 0 1 8 2 10 5;2 2 5 6 9 6 1;3 7 2 4 3 3 4;4 6 1 2 1 5 5;4 5 2 2 1 2 h;u1 11 3 8 5 8 c;u2 11 3 6 4 6 N;1 16 3 8 1 8 5;3 17 5 4 1 4 5;7 9 4 2 1 1 r;+2 2 1 6 1 3 N",
        "OldTill|Brass cash register|Старинная касса|18 16 6a452b cf9f35 7d3f2a|0 0 1 16 4 15 1;1 1 0 14 2 1 2;7 2 -1 2 1 1 4;1 4 5 14 6 10 4;s1 4 1 14 6 5 4;2 6 2 1 1 1 h>2,0,0*6;3 8 3 1 1 1 k>2,0,0*5;2 10 7 12 5 7 4;3 11 6 10 3 1 k;5 12 5 1 2 1 h>3,0,0*3;1 15 6 14 1 9 9;4 16 9 8 2 3 4;5 17 8 6 2 1 h;15 7 9 2 2 2 9;17 5 9 1 4 2 4;17 4 8 1 2 4 w",
        "Drinks|Drinks fridge|Холодильник с напитками|22 14 b5342e f2efe8 c3c6ca|1 0 1 20 2 12 k;0 2 0 22 38 14 1;1 4 0 20 28 10 0;1 4 9 20 28 1 h;1 4 0 20 1 1 5;1 31 0 20 1 1 5;1 4 0 1 28 1 5m;1 11 2 20 1 7 5>0,7,0*3;3 34 -1 16 5 1 4;4 35 -2 14 1 1 1;4 37 -2 14 1 1 1;21 14 -1 1 9 1 5;+3 4 3 2 5 2 *>3,0,0*6;+3 9 3 2 1 2 h>3,0,0*6;+3 12 3 2 4 2 *>3,0,0*6;+3 16 3 2 1 2 y>3,0,0*6;+3 19 3 3 4 3 *>4,0,0*4;+3 26 3 2 3 2 *>3,0,0*6;+3 29 3 2 1 2 h>3,0,0*6",
        "Freezer|Ice cream freezer|Морозильник с мороженым|34 20 f2efe8 2f62a8 c3c6ca|1 0 1 32 1 18 k;0 1 0 34 13 20 1;0 3 -1 34 2 1 4;0 14 0 34 2 20 5;2 9 2 30 7 16 0;2 9 2 30 1 16 g;+3 10 3 6 4 6 p>7.4,0,0*4;+3 10 11 6 4 6 h>7.4,0,0*4;+3 13 3 6 1 6 P;+10 13 3 6 1 6 N;+18 13 3 6 1 6 y;+25 13 3 6 1 6 a;+3 13 11 6 1 6 z;+10 13 11 6 1 6 H;+18 13 11 6 1 6 v;+25 13 11 6 1 6 o;+5 14 5 2 3 1 5;+20 14 13 2 3 1 5;!13 5 -1 1 0 .ppp../ppppp./phppp./ooooo./.ooo../..o...;0 16 9 34 1 2 5",
        "Vending|Vending machine|Торговый автомат|22 18 2f62a8 b5342e c3c6ca|1 0 1 20 2 16 k;0 2 0 22 36 18 1;1 12 0 14 23 6 0;1 12 5 14 23 1 k;1 11 -1 14 1 1 5;1 35 -1 14 1 1 5;1 12 -1 1 23 1 5;14 12 -1 1 23 1 5;2 17 1 12 1 5 5>0,6,0*3;2 4 -1 12 5 1 k;3 5 -2 10 3 1 g;16 24 -1 5 9 1 k;17 29 -2 3 3 1 C;17 25 -2 1 1 1 h>1,0,0*3;17 27 -2 1 1 1 h>1,0,0*3;17 20 -1 3 2 1 5;17 15 -1 3 3 1 k;1 36 -1 20 2 1 4;+3 13 2 2 3 3 *>3,0,0*4;+3 18 2 2 4 3 *>3,0,0*4;+3 24 2 2 4 3 *>3,0,0*4;+3 30 2 2 4 3 *>3,0,0*4",
        "Claw|Claw machine|Автомат с игрушками|20 20 e59aa8 7a4b9a c3c6ca|1 0 1 18 1 18 k;0 1 0 20 11 20 1;0 12 0 20 1 20 4;0 13 0 1 19 1 5q;0 32 0 20 5 20 1;2 33 -1 16 3 1 h;3 34 -2 2 1 1 r>4,0,0*4;1 13 19 18 19 1 b;4 3 -1 7 5 1 k;13 3 -1 4 5 1 4;12 13 -3 6 1 4 5;12 11 -2 6 2 2 1;14 14 -2 1 3 1 r;16 14 -2 1 1 1 y;8 25 9 1 7 1 5;6 23 7 5 2 5 5;6 20 7 1 3 1 5>4,0,0*2;+o2 13 3 6 6 6 F;+3 18 4 1 2 1 F>3,0,0*2;+3 16 2 1 1 1 k>2,0,0*2;+o9 13 4 6 6 6 y;+o13 13 10 6 6 6 b;+o4 13 11 7 6 7 e;+11 16 3 1 1 1 k;+13 17 3 2 1 1 o;+o8 14 12 5 6 5 r",
        "Gumballs|Gumball machine|Автомат с жвачками|12 12 b5342e c3c6ca cf9f35|i1 0 1 10 2 10 1;i3 2 3 6 2 6 1;i4 4 4 4 6 4 5;i2 10 2 8 2 8 1;1 12 1 10 4 10 1;4 13 0 4 2 1 4;5 13 -1 2 2 1 5;o0 16 0 12 10 12 c;+3 17 0 1 1 1 *>2,0,0*3;+2 18 0 1 1 1 *>2,0,0*4;+3 19 0 1 1 1 *>2,0,0*3;+0 18 3 1 1 1 *>0,0,2*3;+0 19 4 1 1 1 *>0,0,2*3;+11 18 3 1 1 1 *>0,0,2*3;+11 19 4 1 1 1 *>0,0,2*3;i2 25 2 8 2 8 1;i4 27 4 4 1 4 5",
        "Shelves|Shop shelves|Магазинный стеллаж|40 14 f2efe8 5c9440 8d9096|0 0 0 40 2 14 2;0 2 11 40 30 1 1;0 2 11 1 32 2 5m;1 10 2 38 1 9 1;1 18 3 38 1 8 1;1 26 4 38 1 7 1;0 1 -1 40 1 1 4;1 10 1 38 1 1 4;1 18 2 38 1 1 4;1 26 3 38 1 1 4;6 32 11 28 4 2 4;8 33 10 24 1 1 h;+2 2 3 4 6 6 *>5.2,0,0*7;+3 5 2 2 1 1 h>5.2,0,0*7;+2 11 4 3 4 4 *>4.1,0,0*9;+2 13 3 3 1 1 h>4.1,0,0*9;+2 19 5 2 4 3 *>3,0,0*12;+2 23 6 2 1 1 h>3,0,0*12;+3 27 6 5 3 4 *>7,0,0*5;+4 30 6 3 1 3 h>7,0,0*5",
        "Rail|Clothes rail|Вешалка с одеждой|38 14 aab1b9 9a6a3f 26262a|1 0 0 2 1 14 1m;1 1 6 2 27 2 1m;0 28 6 38 1 2 1;1 5 6 36 1 2 1;+4 26 5 1 1 4 4>3,0,0*10;+4 27 6 1 1 1 5>3,0,0*10;+3 {13~11~15} 3 2 13 8 *>3,0,0*3;+12 {9~13} 3 2 17 8 *>3,0,0*4;+24 {12~14~10} 3 2 14 8 *>3,0,0*3;+5 6 5 3 2 5 k>8,0,0*4;+32 0 2 5 4 8 b;+32 4 2 5 1 8 h",
        "DressForm|Dressmaker's form|Портновский манекен|12 12 e6d7b4 9a6a3f cf9f35|0 0 5 12 1 2 4;5 0 0 2 1 12 4;5 1 5 2 8 2 4;i0 9 1 12 5 10 1;i1 14 2 10 2 8 1;i2 16 3 8 3 6 1;i1 19 2 10 2 8 1;i0 21 1 12 4 9 1;i1 25 2 10 2 7 1;i4 27 4 4 2 4 2;5 29 5 2 1 2 4;f2 17 3 8 1 6 3;+3 19 0 1 7 1 ym;+3 26 1 1 1 1 ym;+8 12 0 1 1 1 r",
        "Dress|Dress on a stand|Платье на манекене|18 16 b5342e f2efe8 cf9f35|i5 0 4 8 1 8 g;8 1 7 2 6 2 g;n1 5 0 16 7 16 1;n3 12 2 12 5 12 1;i6 16 5 6 4 6 4;u5 19 4 8 6 8 1;4 22 6 2 4 4 1m;i7 25 6 4 1 4 F;8 26 7 2 2 2 F;f1 5 0 16 1 16 4;f2 9 1 14 1 14 4;8 21 4 2 2 1 4",
        "Suit|Suit on a stand|Костюм на манекене|16 12 24365f f2efe8 b5342e|i4 0 2 8 1 8 g;5 1 5 3 11 3 3m;5 1 4 3 1 4 km;4 12 4 8 2 5 1;3 14 3 10 11 6 1;1 14 4 2 11 4 3m;1 13 4 2 1 4 hm;6 16 2 4 9 1 4;7 17 1 2 7 1 5;5 23 2 1 2 1 2m;6 15 2 1 9 1 2m;6 25 4 4 1 4 h;7 26 5 2 2 2 F;4 27 3 8 1 7 k;5 28 4 6 4 5 k;5 28 4 6 1 5 5;11 20 2 1 1 1 5",
        "Shoes|Shoe shelves|Полка с обувью|34 12 9a6a3f f2efe8 cf9f35|0 0 1 1 28 11 3m;0 27 0 34 1 12 1;1 0 2 32 1 10 1;1 9 3 32 1 9 1;1 18 4 32 1 8 1;0 1 11 34 26 1 2;+3 1 4 2 2 6 *>3,0,0*2;+11 1 4 2 5 3 N>3,0,0*2;+11 1 3 2 2 6 N>3,0,0*2;+19 1 4 2 2 6 *>3,0,0*2;+27 1 4 2 4 3 k>3,0,0*2;+27 1 3 2 2 6 k>3,0,0*2;+3 10 5 2 2 6 k>3,0,0*2;+11 10 5 2 2 6 *>3,0,0*2;+19 10 6 2 4 3 r>3,0,0*2;+19 10 4 2 2 6 r>3,0,0*2;+27 10 5 2 2 6 *>3,0,0*2;+3 19 6 2 2 5 *>3,0,0*2;+11 19 6 2 2 5 h>3,0,0*2;+20 19 5 7 3 5 F;+20 22 5 7 1 5 o",
        "Hats|Hats on a stand|Шляпы на стойке|30 14 6a452b b5342e cf9f35|0 0 2 30 2 10 1;1 2 6 28 1 2 2;5 2 6 2 8 2 1;14 2 6 2 16 2 1;23 2 6 2 6 2 1;i1 10 2 10 1 10 k;i3 11 4 6 4 6 k;i3 11 4 6 1 6 4;i8 18 0 14 1 14 l;i11 19 3 8 3 8 l;i11 19 3 8 1 8 b;i20 8 3 8 3 8 e;20 8 1 8 1 4 e;+i3 2 2 6 3 6 4;+i17 2 1 8 1 8 h;+i19 3 3 4 2 4 h",
        "Chalkboard|Pavement sign|Меловая доска|16 12 9a6a3f 26262a f2efe8|0 0 0 2 12 1 1m;0 12 1 2 10 1 1m;0 0 9 2 12 1 3m;0 12 8 2 10 1 3m;2 2 0 12 10 1 4;2 12 1 12 8 1 4;2 20 1 12 2 1 1;2 21 2 12 1 6 3;0 6 1 2 1 8 g;!3 13 0 1 0 .h.h....../..h.h...../hhhhhhh.../hhhhhhhhh./hhhhhhh.h./.hhhhhhh..;!3 4 -1 1 0 .hhhhhhhh./........../.yyyyyy.../........../.hhhhhhhh./........../..rrrrr...",
        "Menu|Menu board|Меню на стене|46 3 6a452b 26262a f2efe8|0 0 1 46 22 2 1;1 1 0 14 20 1 4>15,0,0*3;0 21 0 46 1 1 2;0 0 0 46 1 1 2;!3 13 -1 1 0 ..hhhh..../..hhhhhh../..hhhh.h../..hhhhh.../...hh...../.hhhhhh...;!17 13 -1 1 0 ....oo..../...oooo.../..oorooo../..oooorro./.yyyyyyyy./..........;!32 13 -1 1 0 ...pppp.../..pppppp../..pppphp../...yyyy.../....yy..../..........;3 10 -1 8 1 1 h>15,0,0*3;3 7 -1 6 1 1 g>15,0,0*3;3 4 -1 8 1 1 g>15,0,0*3;11 7 -1 2 1 1 y>15,0,0*3;12 4 -1 1 1 1 y>15,0,0*3",
        "Trolley|Shopping trolley|Тележка|16 24 c3c6ca b5342e 26262a|2 0 2 1 2 2 5m;3 0 19 1 2 2 5m;2 2 2 1 2 20 1m;3 3 2 10 1 1 1;1 7 1 14 1 20 1;1 8 1 14 9 1 0;1 8 1 1 8 1 1m;1 8 20 1 6 1 1m;1 10 1 1 1 20 1m;1 13 1 1 1 20 1m;1 15 1 1 1 20 1m;1 10 0 14 1 1 1;1 13 0 14 1 1 1;1 15 0 14 1 1 1;4 8 0 1 8 1 1>3,0,0*4;1 8 6 1 7 1 1m>0,0,5*3;1 14 21 14 1 1 1;2 4 20 1 12 1 1m;0 15 21 16 2 1 4;1 14 0 1 2 1 5m;+3 8 3 5 5 5 *;+9 8 4 4 7 4 *;+3 8 10 4 4 7 *;+8 8 11 6 3 5 e;+9 11 12 2 3 2 r",
        "Baskets|Shopping baskets|Корзинки|18 14 b5342e 26262a c3c6ca|0 0 0 2 1 14 5m;2 0 6 14 1 2 5;1 1 1 16 6 12 1;2 7 0 14 1 14 2;1 7 1 16 1 12 2;1 9 1 16 1 12 2;1 11 1 16 1 12 2;1 13 1 16 1 12 2;2 8 2 14 1 10 1;2 10 2 14 1 10 1;2 12 2 14 1 10 1;2 13 2 14 1 10 0;3 2 0 1 4 1 2>2,0,0*6;1 14 6 1 4 1 4m;1 18 6 16 1 1 4;6 18 5 6 1 3 5",
        "Scales|Shop scales|Весы с циферблатом|18 14 b5342e f2efe8 cf9f35|1 0 1 16 2 12 k;1 2 1 16 3 12 1;3 5 5 12 1 6 1;3 6 5 2 4 4 5;1 10 1 7 1 11 5;0 11 0 9 1 13 5;1 11 1 7 1 11 0;11 5 6 4 4 4 1;z9 8 5 10 10 4 1;z10 9 4 8 8 1 4;13 13 3 1 3 1 k;14 14 3 1 1 1 r;11 13 3 1 1 1 k;16 13 3 1 1 1 k;14 16 3 1 1 1 k;+o1 11 2 4 4 4 r;+o4 11 6 4 4 4 z;+o2 11 7 3 3 3 o",
        "Flowers|Flower stand|Цветочный прилавок|38 20 9a6a3f 8d9096 e59aa8|0 0 9 38 9 11 1;0 0 0 38 3 9 2;0 2 -1 38 1 1 3;0 8 8 38 1 12 3;u1 3 1 7 6 7 4>9.4,0,0*4;u1 9 11 7 6 7 4>9.4,0,0*4;+o0 8 0 9 6 9 e>9.4,0,0*4;+o0 14 10 9 7 9 E>9.4,0,0*4;+1 12 1 2 2 2 r>3,0,3*3;+6 12 1 2 2 2 r;+1 12 6 2 2 2 r;+10 12 1 2 2 2 y>3,0,3*3;+15 12 1 2 2 2 y;+10 12 6 2 2 2 y;+20 12 1 2 2 2 h>3,0,3*3;+25 12 1 2 2 2 h;+20 12 6 2 2 2 v;+29 12 1 2 2 2 o>3,0,3*3;+34 12 1 2 2 2 p;+29 12 6 2 2 2 o;+1 19 11 2 2 2 p>3,0,2*3;+6 19 11 2 2 2 P;+10 19 11 2 2 2 v>3,0,2*3;+15 19 11 2 2 2 h;+20 19 11 2 2 2 r>3,0,2*3;+25 19 11 2 2 2 h;+29 19 11 2 2 2 y>3,0,2*3;+34 19 11 2 2 2 y",
        "Bread|Bread rack|Хлебный стеллаж|36 14 9a6a3f 6a452b e6d7b4|0 0 2 2 38 12 3m;0 38 1 36 2 13 1;0 2 12 36 36 2 2;2 3 2 32 1 10 1;2 13 3 32 1 9 1;2 23 4 32 1 8 1;+o3 4 3 9 6 8 O;+4 8 4 1 1 6 H>3,0,0*3;+o13 4 3 9 6 8 l;+14 8 4 1 1 6 h>3,0,0*3;+o23 4 3 9 6 8 N;+24 8 4 1 1 6 l>3,0,0*3;+x3 14 4 14 4 4 F;+x3 14 8 14 4 4 o;+x19 14 4 13 4 4 l;+x19 14 8 13 4 4 F;+u4 24 5 9 4 7 l;+4 25 6 2 12 2 F>3,1,0*3;+5 25 9 2 11 2 O>3,0,0*3;+u20 24 5 11 3 7 l;+o20 26 5 5 4 4 y;+o24 26 5 5 4 4 F;+o27 26 8 4 4 4 y;+0 39 0 36 1 1 5",
        "BarberPole|Barber's pole|Шест парикмахерской|12 14 c3c6ca b5342e 2f62a8|3 6 11 6 20 3 6;4 9 8 4 2 4 1;4 23 8 4 2 4 1;i1 7 1 10 2 8 1;i1 25 1 10 2 8 1;i2 9 2 8 16 6 h;!2 9 1 1 0 .44hh55./44hh55hh/4hh55hh4/hh55hh44/h55hh44h/55hh44hh/5hh44hh5/hh44hh55/h44hh55h/44hh55hh/4hh55hh4/hh55hh44/h55hh44h/55hh44hh/5hh44hh5/.h44hh5.;2 10 3 1 2 4 4m>0,6,0*3;2 12 3 1 2 4 5m>0,6,0*2;d2 27 2 8 3 6 1;5 30 4 2 1 2 1",
        "Jukebox|Jukebox|Музыкальный автомат|20 14 7d3f2a e9c03f c3c6ca|1 0 1 18 1 12 k;0 1 1 20 19 13 1;z0 10 1 20 20 13 1;r0 10 0 20 20 1 4;0 2 0 1 18 1 4m;r1 11 0 18 18 1 r;1 2 0 1 18 1 rm;r2 12 0 16 16 1 o;2 2 0 1 18 1 om;4 19 0 12 6 1 C;5 20 -1 10 2 1 k;6 22 -1 2 1 1 5>3,0,0*3;3 15 -1 14 3 2 5;4 16 -2 2 1 1 r>2.5,0,0*5;4 3 0 12 11 1 5;5 4 -1 1 9 1 1>2,0,0*5;8 7 -2 4 3 1 4",
        "Popcorn|Popcorn cart|Тележка с попкорном|20 16 b5342e f2efe8 cf9f35|e-1 0 4 2 8 8 k;e19 0 4 2 8 8 k;-1 1 7 1 6 2 5m;-1 3 5 1 2 6 5m;1 5 1 18 9 14 1;2 7 0 16 5 1 4;4 8 -1 2 3 1 1>5,0,0*3;0 14 0 20 1 16 5;1 15 1 1 13 1 5q;1 28 0 18 2 16 1;0 30 1 20 1 14 4;3 31 3 14 2 10 1;1 15 14 18 13 1 C;8 24 7 4 3 4 5;9 27 8 1 1 1 5;+o2 14 3 16 8 11 y;+4 19 2 2 1 2 h>4,0,0*4;+3 18 4 2 1 2 h>5,1,1*3;+6 21 6 2 1 2 h>4,0,1*2;+3 15 2 3 4 2 4;+3 19 2 3 1 2 y;0 13 -3 2 1 4 wm",
        "SoftServe|Soft ice cream machine|Аппарат мягкого мороженого|14 18 f2efe8 2f62a8 c3c6ca|1 0 1 12 1 16 k;0 1 2 14 30 16 1;1 2 1 12 6 1 5;1 9 0 12 2 3 5;2 10 -1 10 0 3 k;1 20 0 12 5 2 5;4 17 0 2 3 2 5>4,0,0*2;4 23 -1 1 3 1 k>4,0,0*2;1 26 1 12 4 1 4;3 27 0 8 2 1 h;!4 27 -1 1 0 .pp./pppp/.oo.;+3 11 0 3 3 2 o;+3 14 0 3 2 2 H;+4 16 0 1 1 1 H;1 31 3 12 1 14 5;+u2 32 6 4 5 4 l>5,0,0*2",
        "News|Newspaper stand|Газетная стойка|30 14 35602f 484a50 e6d7b4|0 0 0 2 30 14 3m;2 0 3 26 2 11 1;2 2 12 26 28 2 1;0 30 1 30 2 13 1;4 31 0 22 3 1 5;!6 32 -1 1 0 hhh.hh.h.h.hhh;2 10 7 26 1 6 1;2 18 9 26 1 4 1;+3 2 4 6 6 2 h>6.4,0,0*4;+4 6 3 4 1 1 k>6.4,0,0*4;+4 3 3 4 2 1 g>6.4,0,0*4;+3 11 8 4 6 2 *>5,0,0*5;+4 14 7 2 2 1 h>5,0,0*5;+3 19 10 4 6 1 *>5,0,0*5;+4 23 9 2 1 1 h>5,0,0*5;2 25 9 26 1 3 1",
        "Postcards|Postcard spinner|Стойка с открытками|16 16 26262a b5342e c3c6ca|i2 0 2 12 1 12 1;7 1 7 2 34 2 5;3 6 3 10 1 10 1>0,7,0*4;3 5 2 10 1 1 5k>0,7,0*4;2 5 3 1 1 10 5m>0,7,0*4;4 7 4 8 25 8 0;7 1 7 2 34 2 5;+4 7 3 3 5 1 *k>5,0,0*2;+4 14 3 3 5 1 *k>5,0,0*2;+4 21 3 3 5 1 *k>5,0,0*2;+4 28 3 3 5 1 *k>5,0,0*2;+3 7 4 1 5 3 *m>0,0,5*2;+3 14 4 1 5 3 *m>0,0,5*2;+3 21 4 1 5 3 *m>0,0,5*2;+3 28 4 1 5 3 *m>0,0,5*2;3 34 3 10 1 10 1;4 35 7 8 4 2 4",
        "Bar|Bar with beer taps|Барная стойка|44 16 6a452b 3a2c28 cf9f35|1 0 3 42 1 12 k;0 1 2 44 16 14 1;2 3 1 9 11 1 2>10.3,0,0*4;0 17 0 44 2 16 4;0 4 -1 44 1 1 5;4 2 0 1 2 1 5>17.5,0,0*3;14 19 6 16 1 4 5;16 20 7 2 6 2 5>5,0,0*3;16 25 5 2 1 2 5>5,0,0*3;16 27 6 2 5 1 r;21 27 6 2 5 1 e;26 27 6 2 5 1 b;15 26 7 14 1 2 5;+5 19 4 3 4 3 y;+5 23 4 3 1 3 h;+8 20 5 1 2 1 c;+34 19 5 3 3 3 y;+34 22 5 3 2 3 h;+37 20 6 1 2 1 c;+38 19 10 2 6 2 e;+38 25 10 1 2 1 e",
        "Sushi|Sushi counter|Витрина с суши|40 16 3a2c28 e6d7b4 b5342e|0 0 2 40 13 14 1;1 1 1 1 11 1 2>3.8,0,0*11;0 13 0 40 2 16 4;1 15 5 38 6 9 0;1 15 4 1 6 10 2m;1 21 4 38 1 11 2;1 15 13 38 6 1 C;2 15 5 36 1 8 h;+3 16 6 3 1 2 h>4,0,0*9;+3 17 6 3 1 2 o>8,0,0*5;+7 17 6 3 1 2 r>8,0,0*4;+3 16 10 2 2 2 k>4,0,0*9;+3 18 10 2 0 2 h>4,0,0*9;+4 15 1 4 1 3 5;+5 16 2 1 1 1 k>1,0,0*2;+30 15 1 6 1 2 w;+u20 15 1 3 3 3 h;+i12 15 1 2 4 2 k",
        "Pizza|Pizza oven|Печь для пиццы|36 34 f2efe8 b06a43 484a50|0 0 0 36 12 34 1;0 11 -2 36 2 36 g;5 1 -1 26 8 3 0;5 1 2 26 8 1 k;+x6 1 0 24 3 3 w;+x7 4 0 22 3 3 N;+x6 1 -1 11 2 2 l;2 13 2 32 10 32 1;d2 13 2 32 22 32 1;10 13 0 16 10 6 4;z10 15 0 16 16 6 4;12 13 -1 12 8 16 0;z12 15 -1 12 12 16 0;12 13 14 12 12 1 k;12 13 -1 12 0 15 g;+15 13 11 6 2 3 N;+15 15 11 2 4 2 o>2,0,0*3;+16 17 12 1 3 1 y>2,0,0*2;14 30 12 8 14 8 1;13 43 11 10 2 10 4;+i14 13 2 8 1 7 y;+i15 14 3 6 0 5 r;+l30 1 -2 33 34 4 w;+30 30 3 6 8 1 5",
        "Queue|Rope barrier|Ограждение с канатом|42 8 cf9f35 b5342e cf9f35|i0 0 0 8 1 8 1;i1 1 1 6 1 6 1;3 2 3 2 12 2 1;i2 13 2 4 1 4 1;o2 14 2 4 4 4 1;i34 0 0 8 1 8 1;i35 1 1 6 1 6 1;37 2 3 2 12 2 1;i36 13 2 4 1 4 1;o36 14 2 4 4 4 1;5 12 3 3 2 2 4;8 11 3 3 2 2 4;11 10 3 3 2 2 4;14 9 3 4 2 2 4;18 8 3 6 2 2 4;24 9 3 4 2 2 4;28 10 3 3 2 2 4;31 11 3 3 2 2 4;34 12 3 3 2 2 4",
        "Fitting|Fitting room|Примерочная|28 22 e6d7b4 b5342e cf9f35|0 0 0 2 38 22 1m;0 0 20 28 38 2 1;0 38 0 28 2 22 2;2 0 2 24 1 18 l;2 34 1 24 1 1 5;2 3 1 2 31 2 4>4,0,0*4;4 3 2 2 31 1 8>4,0,0*4;3 34 0 1 2 1 5>4,0,0*4;19 8 19 6 24 1 5;20 9 18 4 22 1 C;19 6 13 7 2 6 w;19 1 14 1 5 4 w;25 1 14 1 5 4 w;+8 39 -1 12 4 1 4;+!10 40 -2 1 0 h.h.h.h.;+22 1 6 2 2 4 k>3,0,0*2",
        "Cans|Pyramid of tins|Пирамида банок|22 22 b5342e e9c03f c3c6ca|0 0 0 22 2 22 w;3 2 3 16 4 16 3;i1 2 1 4 4 4 1k>8,0,0*3;i5 2 1 4 4 4 4k>8,0,0*2;i1 2 5 4 4 4 4m>0,0,8*2;i1 2 9 4 4 4 1m;1 6 1 20 1 20 5;5 7 5 12 4 12 3;i3 7 3 4 4 4 4k>8,0,0*2;i7 7 3 4 4 4 1k>8,0,0*2;i3 7 7 4 4 4 1m;i3 7 11 4 4 4 4m;3 11 3 16 1 16 5;i5 12 5 4 4 4 1k>8,0,0*2;i9 12 5 4 4 4 4k;i5 12 9 4 4 4 4m;5 16 5 12 1 12 5;i7 17 7 4 4 4 4;i11 17 7 4 4 4 1;i7 17 11 4 4 4 1;i11 17 11 4 4 4 4;7 21 7 8 1 8 5;i9 22 9 4 4 4 1;9 26 9 4 1 4 5;+8 27 10 6 5 1 h;+9 29 9 4 1 1 r",
        "Candyfloss|Candy floss cart|Сахарная вата|20 18 e59aa8 f2efe8 c3c6ca|e0 0 5 2 8 8 k;e18 0 5 2 8 8 k;0 1 8 1 6 2 5m;0 3 6 1 2 6 5m;1 4 2 18 9 14 1;2 6 1 2 6 1 4>4,0,0*4;0 13 1 20 1 16 4;u2 14 2 16 5 14 5;i4 17 4 12 2 10 0;i4 16 4 12 1 10 g;i8 16 7 4 3 4 5;+o4 17 4 12 7 10 1;+9 20 0 1 9 1 w;+o6 26 -3 7 8 7 1;+o7 28 -2 5 5 5 2;2 13 15 1 20 1 5m;1 33 3 18 2 14 1;0 32 2 2 1 16 4m>4,0,0*2;8 32 2 4 1 16 4",
        "Atm|Cash machine|Банкомат|16 14 2f62a8 c3c6ca 5c9440|0 0 0 16 30 14 1;1 1 -1 14 8 1 3;1 10 -2 14 2 3 4;s1 10 -2 14 4 4 4;2 15 -1 12 8 2 k;3 16 -2 8 6 1 C;4 20 -3 5 1 1 h;4 18 -3 3 1 1 5;12 19 -2 1 2 1 e;12 16 -2 2 1 1 k;3 12 -3 1 1 1 k>2,0,0*3;3 11 -4 1 1 1 k>2,0,0*3;10 11 -3 4 1 2 k;1 25 -1 14 4 1 h;2 26 -2 5 2 1 5;8 26 -2 6 1 1 1;+10 11 -5 3 1 3 5",
        "PhotoBooth|Photo booth|Фотобудка|36 20 b5342e f2efe8 26262a|0 0 0 36 38 20 1;13 2 0 21 34 18 0;13 1 1 21 1 18 g;13 30 1 21 1 1 5;25 6 1 2 24 2 4>3,0,0*3;26 6 2 2 24 1 8>3,0,0*3;16 1 9 6 9 6 k;i15 10 8 8 2 8 r;2 8 -1 9 20 1 4;3 9 -2 3 4 1 F>4,0,0*2;3 14 -2 3 4 1 H>4,0,0*2;3 19 -2 3 4 1 F>4,0,0*2;3 11 -3 1 1 1 k>4,5,0*2;5 11 -3 1 1 1 k>4,5,0*2;3 20 -3 1 1 1 k;5 20 -3 1 1 1 k;3 3 -1 7 3 1 5;1 33 -1 34 4 1 4;!6 34 -2 1 0 111.1.1.111.111.111/111.111.1.1..1..1.1/1...1.1.111..1..111",
        "PhoneBox|Telephone box|Телефонная будка|20 20 b5342e 7d221f e6d7b4|0 0 0 20 2 20 2;1 2 1 18 6 18 1;1 8 1 3 30 3 1q;1 36 1 18 6 18 1;0 40 0 20 2 20 1;2 42 2 16 2 16 1;4 44 4 12 1 12 2;3 37 0 14 3 1 5;4 38 -1 1 1 1 k>2,0,0*6;4 8 1 1 28 1 1k>5.5,0,0*3;1 8 4 1 28 1 1m>0,0,5.5*3;4 13 1 12 1 1 1k>0,5,0*5;1 13 4 1 1 12 1m>0,5,0*5;4 8 2 12 28 1 ck;2 8 4 1 28 12 cm;4 8 2 12 28 1 0;4 8 17 12 28 1 k;7 18 14 6 9 3 k;8 23 13 4 3 1 5;6 20 13 1 6 2 k;3 40 -1 14 1 1 5" };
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
