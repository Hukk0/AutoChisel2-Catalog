using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class FoodGenerator : IShapeGenerator
{
    public string Name => "Food";
    public string DisplayName => Lang.L("Food and treats", "Еда и сладости");
    public string Description => Lang.L(
        "Food and treats as people chisel them: burger, hot dog, pizza, cakes, cupcake, doughnuts, croissant, waffles, pancakes, ice cream, sushi, ramen, fries, tacos, cheese with a mouse, bread, fruit bowl, watermelon, pumpkin, roast chicken, fried eggs, coffee, cake stand, sweets, soup, skewers, dumplings, breakfast tray.",
        "Еда и сладости, как их делают из чизла: бургер, хот-дог, пицца, торты, капкейк, пончики, круассан, вафли, оладьи, мороженое, суши, рамен, картошка фри, тако, сыр с мышкой, хлеб, ваза с фруктами, арбуз, тыква, жареная курица, яичница, кофе, этажерка с пирожными, леденцы, борщ, шашлык, пельмени, завтрак на подносе.");

    public ShapeParameter[] Parameters => Common(FoodThings, "Food", "Блюдо", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, FoodThings);

    static readonly string[] FoodThings = {
        "Burger|Burger|Бургер|14 14 cc8a44 7a4a2a e9c03f|i1 0 1 12 3 12 1;i0 3 0 14 1 14 e;i1 4 1 12 2 12 4;1 6 1 12 1 12 5;i1 7 1 12 1 12 r;i0 8 0 14 1 14 a;d1 9 1 12 6 12 1;+4 13 4 1 1 1 H;+9 13 5 1 1 1 H;+6 14 6 1 1 1 H;+5 13 9 1 1 1 H;+9 13 9 1 1 1 H;+7 13 3 1 1 1 H",
        "HotDog|Hot dog|Хот-дог|10 20 d9a05b b5532e e9c03f|0 0 1 10 1 18 h;z1 1 1 8 5 18 1;4 3 1 2 3 18 0;z3 2 0 4 4 20 4;3 6 2 1 1 2 5>0,0,4*4;4 6 4 1 1 2 5>0,0,4*4;5 6 3 1 1 2 r>0,0,4*4;1 4 4 1 2 10 em",
        "Pizza|Pizza|Пицца|20 20 e9c03f d9a05b b5342e|i0 0 0 20 1 20 w;i2 1 2 16 1 16 4;i3 2 3 14 1 14 1;f2 2 2 16 1 16 4;i5 3 5 3 1 3 5;i11 3 6 3 1 3 5;i4 3 11 3 1 3 5;i9 3 13 3 1 3 5;i12 3 11 3 1 3 5;i8 3 9 3 1 3 5;+7 3 7 1 1 1 e;+13 3 9 1 1 1 e;+7 3 13 1 1 1 k;+10 3 5 1 1 1 k;+5 3 9 1 1 1 e;10 1 1 8 3 9 0;+!12 1 -2 1 1 .4444../.51111./..111../...51../....1..",
        "Birthday|Birthday cake|Торт со свечами|18 18 e59aa8 f2efe8 b5342e|i0 0 0 18 1 18 g;i2 1 2 14 6 14 1;f1 1 1 16 1 16 4;i2 6 2 14 1 14 4;2 4 8 1 3 2 4m;8 4 2 2 3 1 4k;5 5 3 1 2 1 4q;i4 7 4 10 4 10 4;f4 7 4 10 1 10 5;f4 10 4 10 1 10 1;+5 11 8 1 3 1 b;+8 11 5 1 3 1 y;+12 11 8 1 3 1 e;+9 11 12 1 3 1 r;+8 11 9 1 3 1 v;+5 14 8 1 1 1 Z;+8 14 5 1 1 1 Z;+12 14 8 1 1 1 Z;+9 14 12 1 1 1 Z;+8 14 9 1 1 1 Z",
        "Wedding|Wedding cake|Свадебный торт|18 18 f2efe8 e59aa8 cf9f35|i0 0 0 18 1 18 5;i1 1 1 16 5 16 1;f1 5 1 16 1 16 4;4 6 4 1 4 1 5q;8 6 8 2 4 2 4;i3 10 3 12 5 12 1;f3 14 3 12 1 12 4;i5 15 5 8 4 8 1;f5 18 5 8 1 8 5;6 19 8 2 3 2 k;6 22 8 2 2 2 f;6 24 8 2 1 2 k;10 19 8 2 3 2 h;9 19 7 4 1 4 h;10 22 8 2 2 2 f;10 24 8 2 1 3 h;+8 6 1 2 1 1 r;+4 6 2 1 1 1 rm;+7 15 3 1 1 1 rm;+3 15 7 1 1 1 rm",
        "Slice|Slice of cake|Кусок торта|14 16 c98a52 f2efe8 b5342e|i0 0 1 14 1 14 h;!2 1 1 3 1 1111111111/1111111111/.11111111./.11111111./..111111../..111111../...1111.../...1111.../....11..../....11....;!2 4 1 1 1 4444444444/4444444444/.44444444./.44444444./..444444../..444444../...4444.../...4444.../....44..../....44....;!2 5 1 3 1 1111111111/1111111111/.11111111./.11111111./..111111../..111111../...1111.../...1111.../....11..../....11....;!2 8 1 1 1 4444444444/4444444444/.44444444./.44444444./..444444../..444444../...4444.../...4444.../....44..../....44....;2 1 10 10 8 1 4;o5 9 6 4 4 4 5;7 13 8 1 2 1 E;+13 1 3 1 1 9 g;+12 1 12 3 1 3 g",
        "Cupcake|Cupcake|Капкейк|12 12 e59aa8 7fb2d0 b5342e|i2 0 2 8 6 8 4;4 1 1 1 4 1 hk>3,0,0*2;1 1 4 1 4 1 hm>0,0,3*2;i1 6 1 10 2 10 1;i2 8 2 8 2 8 1;i3 10 3 6 2 6 1;4 12 4 4 1 4 1;o4 13 4 4 4 4 5;6 16 6 1 2 1 E;+2 8 4 1 1 1 y;+8 8 2 1 1 1 e;+4 10 3 1 1 1 h;+7 10 3 1 1 1 y",
        "Donuts|Doughnuts|Пончики|18 18 e59aa8 c98a44 f2efe8|i1 0 1 16 4 16 4;i0 1 0 18 2 18 4;i1 3 1 16 2 16 N;i7 0 7 4 6 4 0;i2 5 2 14 4 14 4;i1 6 1 16 2 16 4;i2 8 2 14 2 14 1;i7 5 7 4 6 4 0;+4 10 5 1 1 2 y;+12 10 4 2 1 1 b;+13 10 11 1 1 2 e;+5 10 12 2 1 1 r;+9 10 3 1 1 1 h;+8 10 13 1 1 1 y;+3 10 9 1 1 1 h;+13 10 8 1 1 1 h;+5 4 1 2 1 1 h;+11 4 1 2 1 1 h",
        "Croissant|Croissant|Круассан|20 12 d9a05b b87a38 b87a38|i0 0 0 20 1 12 h;x8 1 1 4 6 7 1;x5 1 2 3 5 6 4m;x3 1 3 2 4 5 1m;x1 1 5 2 3 4 4m;0 1 7 1 2 2 1m;9 6 3 2 1 1 4;8 5 1 4 1 1 4",
        "Waffles|Waffles with ice cream|Вафли с мороженым|16 16 d9a05b f2efe8 b5342e|i0 0 0 16 1 16 h;2 1 2 12 1 12 1;2 2 2 12 1 1 1>0,0,2*6;2 2 2 1 1 12 1>2,0,0*6;13 2 2 1 1 12 1;2 2 13 12 1 1 1;o5 2 5 6 6 6 4;6 7 6 4 1 4 N;5 5 6 1 2 1 N;8 4 4 1 3 1 N;o7 8 7 2 2 2 5;+3 3 4 2 2 2 b;+11 3 11 2 2 2 r;+11 3 4 1 1 2 e",
        "Pancakes|Pancakes|Оладьи|16 16 d9a05b b87a38 e9c03f|i0 0 0 16 1 16 h;i2 1 2 12 1 12 4;i2 2 2 12 1 12 1;i1 3 2 12 1 12 4;i2 4 3 12 1 11 1;i2 5 1 12 1 12 4;i3 6 2 12 1 12 1;i2 7 2 12 1 12 4;i2 8 2 12 1 12 1;i4 9 4 8 1 8 N;6 5 2 2 4 1 N;4 6 3 1 3 1 N;11 4 3 1 5 1 N;7 10 7 3 2 3 5;+13 1 3 2 2 2 r;+2 1 12 2 2 2 b",
        "Cone|Ice cream cone|Мороженое в рожке|12 12 e59aa8 f2efe8 7a5232|1 0 1 10 1 10 w;5 1 5 2 1 2 w;b2 1 2 8 12 8 F;f2 9 2 8 1 8 O;f3 5 3 6 1 6 O;1 1 5 1 9 2 gm;o1 11 1 10 7 10 1;o2 16 2 8 7 8 4;o3 21 3 6 5 6 5;5 26 5 2 2 2 r;+8 21 7 1 8 1 F;+3 21 3 1 1 1 y;+8 18 2 1 1 1 b;+4 15 0 1 1 1 h",
        "Sundae|Ice cream sundae|Десерт в бокале|10 10 a9d3df e59aa8 7a5232|i2 0 2 6 1 6 1;4 1 4 2 3 2 1;u1 4 1 8 6 8 1;i1 9 1 8 1 8 h;o1 9 0 5 5 5 4;o4 9 3 5 5 5 h;o1 9 4 5 5 5 5;o3 12 3 4 3 4 h;4 15 4 2 2 2 r;f1 6 1 8 1 8 4;+7 12 7 1 6 1 r;+8 17 7 1 1 1 r;+2 13 6 2 4 1 F",
        "Sushi|Sushi on a board|Суши на доске|24 14 e08a4a f2efe8 26262a|0 2 0 24 1 14 w;3 0 2 2 2 10 W;19 0 2 2 2 10 W;1 3 2 4 2 7 4>5,0,0*3;1 5 1 4 1 9 1;2 5 1 1 1 9 H;6 5 1 4 1 9 r;11 5 1 4 1 9 H;11 5 2 4 1 1 o>0,0,2*4;i16 3 1 4 3 4 5;17 5 2 2 1 2 h;i16 3 6 4 3 4 5;17 5 7 2 1 2 h;i20 3 3 4 3 4 5;21 5 4 2 1 2 h;18 6 3 1 0 1 o;18 5 8 1 1 1 e;22 5 5 1 1 1 r;+1 3 11 2 1 2 a;+4 3 11 3 1 2 p;+i20 3 9 4 2 4 h;+21 4 10 2 1 2 N;+8 3 11 11 1 1 F;+8 3 13 11 1 1 F",
        "Ramen|Bowl of ramen|Миска рамена|18 18 b5342e f2efe8 26262a|i5 0 5 8 1 8 1;b0 1 0 18 8 18 1;f0 8 0 18 1 18 4;i1 8 1 16 1 16 O;4 9 4 6 1 5 z;5 9 10 7 1 3 z;4 10 5 4 1 1 y;o10 7 3 5 4 5 h;11 11 4 2 0 2 y;11 10 4 3 1 3 Z;3 8 11 5 6 1 5;8 8 13 5 5 1 5;+6 10 11 1 1 1 e;+9 9 9 1 1 1 e;+13 9 9 2 1 2 p;+4 9 8 2 1 1 e;+l2 10 14 19 14 3 w;+l4 10 15 20 14 5 w;!5 4 0 1 0 .4.4.4.4;!4 3 1 1 0 4.4.4.4.4.",
        "Fries|French fries|Картошка фри|12 8 b5342e e9c03f f2efe8|1 0 1 10 8 6 1;0 7 1 12 2 6 1;0 9 5 12 3 2 1;1 5 1 10 5 4 0;1 5 1 10 2 4 4;1 7 2 1 6 1 4>2,0,0*5;2 7 3 1 8 1 4>3,0,0*4;2 7 4 1 5 1 4>2,0,0*5;4 7 2 1 6 1 z>4,0,0*2;7 7 3 1 9 1 z;!4 2 0 1 0 5..5/5555/.55.",
        "Taco|Tacos|Тако|18 14 e9c03f b5342e 5c9440|0 0 2 18 1 11 w;!2 1 2 1 0 ....111111..../..1111111111../.111111111111./11111111111111/11111111111111/.111111111111.;!2 1 6 1 0 ....111111..../..1111111111../.111111111111./11111111111111/11111111111111/.111111111111.;3 2 3 12 3 3 N;4 5 3 10 2 3 5;5 7 3 2 1 3 4>3,0,0*3;7 7 3 1 1 3 h>3,0,0*2;!2 1 8 1 0 ....111111..../..1111111111../.111111111111./11111111111111/11111111111111/.111111111111.;!2 1 12 1 0 ....111111..../..1111111111../.111111111111./11111111111111/11111111111111/.111111111111.;3 2 9 12 3 3 N;4 5 9 10 2 3 5;5 7 9 2 1 3 h>3,0,0*3;7 7 9 1 1 3 4>3,0,0*2",
        "Sandwich|Club sandwich|Клаб-сэндвич|16 14 e6d7b4 b87a38 5c9440|i0 0 0 16 1 14 h;2 1 2 12 2 10 1;2 1 2 12 2 1 4;1 3 1 14 1 11 5;2 4 2 12 1 10 p;2 5 2 12 1 10 r;2 6 2 12 2 10 1;2 6 2 12 2 1 4;1 8 1 14 1 11 5;2 9 1 12 1 11 y;2 10 2 12 2 10 1;2 10 2 12 2 1 4;+7 12 7 1 3 1 w;+o6 13 6 3 3 3 A;+7 15 7 1 2 1 r",
        "Cheese|Cheese and a mouse|Сыр и мышка|20 16 e9c03f cf9f35 b5342e|0 0 0 20 1 16 w;!2 1 1 7 1 111111111111/111111111111/111111111111/.1111111111./.1111111111./..11111111../..11111111../...111111.../...111111.../....1111..../....1111..../.....11.....;2 1 12 12 7 1 4;5 4 4 2 2 2 0;9 2 3 2 2 2 0;3 3 9 1 2 2 0;11 4 7 2 2 2 0;5 7 8 2 1 2 4;8 7 5 1 1 1 4;8 7 10 2 1 1 4;+o14 1 2 4 4 6 g;+15 2 0 2 2 2 g;+14 4 3 1 2 1 pm;+17 4 3 1 2 1 p;+15 3 0 1 1 1 k;+16 2 -1 1 1 1 p;+15 1 8 1 1 4 p;+11 1 1 2 2 2 1",
        "Loaf|Bread on a board|Хлеб на доске|26 14 b87a38 e6d7b4 9a6a3f|0 0 0 26 1 14 5;-2 0 5 2 1 4 5m;x2 1 2 15 8 10 1;2 1 2 15 3 10 1;4 8 4 1 1 6 4>3,0,0*4;17 1 2 1 7 10 1;18 2 3 1 5 8 4;x20 1 2 1 1 9 1;19 1 2 2 1 10 1;19 2 3 2 0 8 4;22 1 2 2 1 10 1;22 2 3 2 0 8 4;+3 1 0 12 1 1 G;+15 1 0 5 1 1 k",
        "Pretzel|Pretzel|Крендель|18 14 b06a3a f2efe8 9a6a3f|0 0 0 18 1 14 5;!2 1 1 2 1 ..1111..1111../.111111111111./11...1111...11/11....11....11/11...1111...11/.11.11..11.11./..1111..1111../..111....111../.11111111111../.1...1111....;+4 3 9 1 1 1 4;+7 3 10 1 1 1 4;+11 3 9 1 1 1 4;+13 3 7 1 1 1 4;+4 3 5 1 1 1 4;+8 3 7 1 1 1 4;+6 3 2 1 1 1 4",
        "Fruit|Fruit bowl|Ваза с фруктами|18 18 c3c6ca 9a6a3f cf9f35|i5 0 5 8 1 8 1;7 1 7 4 2 4 1;b1 3 1 16 6 16 1;f1 8 1 16 1 16 5;i2 8 2 14 1 14 3;o1 8 5 6 6 6 r;o6 9 2 6 6 6 o;o11 8 4 6 6 6 e;o4 9 10 6 6 6 a;o10 9 10 6 5 6 y;o7 12 7 5 5 5 r;4 14 7 1 2 1 N;14 14 7 1 2 1 N;9 17 9 1 2 1 N;10 18 9 2 1 1 E;+14 7 2 2 2 2 v;+15 5 1 2 2 2 v;+16 7 3 2 2 2 v;+15 3 1 2 2 2 v;x2 13 3 6 2 2 y;1 12 4 2 2 2 y;7 14 3 2 2 1 y",
        "Watermelon|Watermelon|Арбуз|24 16 35602f 5c9440 b5342e|o9 0 2 14 13 14 1;f9 6 2 14 1 14 4;f9 4 2 14 1 14 4;f10 9 3 12 1 12 4;f11 11 5 8 1 8 4;15 12 8 2 1 2 4;15 13 9 1 2 1 N;!0 0 0 3 0 4h55555555h4/4h55k55k55h4/4h5555555h4./.4h5k55k5h4./..4h5555h4../...4hhhh4.../....4444....;+1 0 6 6 1 6 h;+2 1 7 4 2 4 5;+3 3 8 1 1 1 k",
        "Pineapple|Pineapple|Ананас|10 10 cf9f35 b0702a 5c9440|o0 0 0 10 15 10 1;f0 4 0 10 1 10 4;f0 7 0 10 1 10 4;f0 10 0 10 1 10 4;1 2 3 1 11 1 4m>0,0,3*2;3 2 0 1 11 1 4k>3,0,0*2;n3 14 3 4 7 4 5;l4 14 4 1 19 1 5;l5 14 5 8 19 8 5;l5 14 4 8 18 1 E;l4 14 5 1 18 8 E;l4 15 4 4 23 4 E;l5 14 4 9 16 4 5;l4 14 5 0 16 5 5",
        "Pumpkin|Pumpkin|Тыква|18 18 db7a2b b85e1c 35602f|o0 0 4 9 13 10 1;o9 0 4 9 13 10 1;o4 0 0 10 13 9 1;o4 0 9 10 13 9 4;o2 0 2 7 13 7 4;o9 0 2 7 13 7 4;o3 0 9 12 13 7 1;8 12 8 2 2 2 5;7 14 7 2 2 2 5;+l7 13 8 2 14 4 5;+1 13 3 3 1 3 e",
        "Lantern|Jack-o'-lantern|Тыква-фонарь|18 18 db7a2b b85e1c 35602f|3 1 2 12 11 14 1;1 2 4 16 9 10 1;0 3 6 18 7 6 1;3 2 1 12 9 16 1;4 12 4 10 1 10 4;4 0 4 10 1 10 4;5 1 1 1 11 16 4p;12 1 1 1 11 16 4p;0 1 6 18 11 1 4p;0 1 11 18 11 1 4p;!3 3 1 1 0 ..z......z../.zzz....zzz./.zzzz..zzzz./............/zz........zz/zzzz.zz.zzzz/.zzzzzzzzzz./..zz.zz.zz..;8 12 8 2 2 2 5;7 14 7 2 2 2 5;+10 13 6 4 1 3 5",
        "Vegetables|Crate of vegetables|Ящик с овощами|22 16 c99a62 9a6a3f 5c9440|0 0 0 22 1 16 4;0 1 0 22 2 1 1k;0 4 0 22 2 1 1k;0 1 0 1 2 16 1m;0 4 0 1 2 16 1m;1 1 1 1 6 1 4q;2 1 2 18 4 12 N;o1 3 1 7 7 7 5;o2 5 2 5 6 5 a;o8 4 1 5 5 5 r;o12 4 1 5 5 5 r;o10 6 4 5 4 5 r;18 4 1 2 2 8 o;17 5 2 2 2 8 o;18 6 1 2 2 7 o;+18 6 9 3 4 4 E;+17 8 10 3 4 3 e;z2 4 8 4 4 7 V;z6 5 8 4 4 7 V;+4 7 7 2 1 2 E;x9 5 10 7 4 4 y;x9 6 12 7 3 3 y;+15 6 11 3 4 4 a",
        "Chicken|Roast chicken|Жареная курица|20 16 c8782e f2efe8 5c9440|i0 0 0 20 1 16 4;i1 1 1 18 0 14 G;i1 1 1 18 1 14 5;o4 1 3 12 9 11 1;o2 2 1 6 5 7 1m;x0 4 1 4 2 2 4m;0 3 0 1 3 3 hm;o3 4 8 4 4 5 1m;8 9 5 4 1 5 y;+i2 1 11 3 2 3 y;+i15 1 11 3 2 3 y;+7 1 1 2 1 1 r;+11 1 1 2 1 1 r;+3 2 10 1 1 1 r",
        "Ham|Ham on the bone|Окорок на кости|22 10 a84a3a f2efe8 9a6a3f|0 0 0 22 1 10 5;o1 1 0 14 9 10 1;o2 4 0 10 6 9 3;x13 4 3 6 3 3 4;o18 3 2 3 3 3 4;o18 5 4 3 3 3 4;1 4 3 1 4 4 4;0 5 4 1 2 2 h;4 8 2 2 1 5 9;8 8 3 2 1 4 9;+18 1 1 3 1 2 e",
        "Pan|Fried eggs in a pan|Яичница на сковороде|18 28 26262a f2efe8 9a6a3f|i0 0 0 18 3 18 1;i1 1 1 16 2 16 0;i1 0 1 16 1 16 K;8 1 18 2 2 3 1;8 2 20 2 1 8 5;i3 1 3 7 1 7 4;5 2 5 3 1 3 y;i8 1 8 7 1 7 4;10 2 10 3 1 3 y;z11 1 2 3 2 6 O;z3 1 10 3 2 5 O;+12 1 8 2 1 1 e;+5 1 15 2 1 1 r;+8 1 4 1 1 2 e",
        "Coffee|Cup of coffee|Чашка кофе|18 16 f2efe8 b5342e 7a5232|i1 0 0 16 1 16 1;i2 1 1 14 0 14 4;i3 1 2 12 1 12 1;u4 1 3 10 7 10 1;i5 2 4 8 6 8 0;i5 1 4 8 6 8 5;!7 7 6 1 1 .H.H./HHHHH/.HHH./..H..;f4 6 3 10 1 10 4;0 3 7 4 1 2 1;0 6 7 5 1 2 1;0 3 7 1 4 2 1;+14 1 3 1 1 8 g;+13 1 1 3 1 3 g;+2 1 1 3 1 3 F;+3 2 2 1 1 1 N",
        "Milkshake|Milkshake|Молочный коктейль|10 10 e59aa8 f2efe8 b5342e|i2 0 2 6 1 6 c;4 1 4 2 2 2 c;u1 3 1 8 11 8 1;f1 12 1 8 1 8 c;o1 11 1 8 5 8 4;i3 15 3 4 2 4 4;o4 17 4 3 3 3 5;5 19 5 1 2 1 E;+7 13 6 1 8 1 5;+7 15 6 1 1 1 h;+7 17 6 1 1 1 h;+7 19 6 1 1 1 h;1 5 4 1 5 1 9m;4 5 1 1 5 1 9k;+3 15 2 1 1 1 y;+6 14 2 1 1 1 b",
        "Tiers|Cake stand for tea|Этажерка с пирожными|20 20 f2efe8 e59aa8 cf9f35|i6 0 6 8 1 8 5;9 1 9 2 24 2 5;i0 3 0 20 1 20 1;i3 11 3 14 1 14 1;i5 19 5 10 1 10 1;f0 3 0 20 1 20 5;f3 11 3 14 1 14 5;f5 19 5 10 1 10 5;f8 25 9 4 1 2 5;8 26 9 4 2 2 5;+4 4 3 4 2 4 N;+5 6 4 2 1 2 r;+o9 4 1 4 3 4 y;+13 4 3 4 2 4 4;+14 6 4 2 1 2 h;+2 4 9 3 3 4 F;+15 4 9 3 3 4 l;+4 4 14 4 2 3 a;+13 4 14 4 2 3 v;+9 4 16 3 3 3 p;+5 12 6 3 3 3 v;+12 12 6 3 3 3 y;+9 12 4 2 3 3 4;+5 12 11 3 2 3 r;+12 12 11 3 2 3 N;+7 20 7 2 2 2 4;+11 20 7 2 2 2 e;+7 20 11 2 2 2 o;+11 20 11 2 2 2 r",
        "Gingerbread|Gingerbread man|Пряничный человечек|14 8 b06a3a f2efe8 b5342e|i0 0 0 14 1 8 w;!1 1 3 2 0 ...111111.../..11111111../..14111141../..11111111../...144441.../.1111551111./111111111111/411111111114/.1111551111./...111111.../...115511.../..11111111../..111..111../..444..444../..111..111..",
        "Candy|Jar of sweets|Банка с леденцами|12 12 a9d3df b5342e e9c03f|i1 0 1 10 1 10 1;i1 1 1 10 10 10 H;0 0 0 1 1 1 0;+2 1 1 2 2 1 *>3,0,0*3;+2 4 1 2 2 1 *>3,0,0*3;+2 7 1 2 2 1 *>3,0,0*3;+3 2 1 2 2 1 *>3,3,0*2;+10 1 2 1 2 2 *>0,0,3*3;+10 4 2 1 2 2 *>0,0,3*3;+10 7 2 1 2 2 *>0,0,3*3;+1 1 2 1 2 2 *>0,0,3*3;+1 4 2 1 2 2 *>0,0,3*3;+1 7 2 1 2 2 *>0,0,3*3;i1 10 1 10 1 10 1;i0 11 0 12 2 12 4;i4 13 4 4 1 4 4;o4 14 4 4 3 4 5",
        "Lollipops|Lollipops|Леденцы на палочке|18 8 b5342e f2efe8 e9c03f|0 0 1 18 3 6 w;1 3 2 16 0 4 l;3 3 4 1 7 1 h;14 3 4 1 6 1 h;8 3 3 1 11 1 h;z0 9 3 7 7 2 1;r1 10 2 5 5 1 4;3 12 2 1 1 1 1;z11 8 3 7 7 2 y;r12 9 2 5 5 1 o;14 11 2 1 1 1 h;z5 13 2 8 8 2 e;r6 14 1 6 6 1 h;8 16 1 2 2 1 e;+1 3 5 1 6 1 h;+0 9 5 1 1 1 r;+6 3 6 1 5 1 p",
        "Soup|Pot of soup|Кастрюля борща|24 16 2f62a8 f2efe8 9a6a3f|i0 0 1 14 9 14 1;i1 6 2 12 4 12 0;i1 1 2 12 6 12 R;f0 9 1 14 1 14 4;-1 6 6 1 2 4 4;14 6 6 1 2 4 4;3 7 5 2 1 2 o;8 7 4 2 1 2 h;6 7 9 2 1 2 e;4 7 11 1 1 1 e;+l8 6 8 12 16 8 g;+i15 0 0 9 1 9 4;+b16 1 1 7 4 7 4;+i16 4 1 7 1 7 R;+18 5 3 2 1 2 h;+20 5 5 1 1 1 e;+18 0 10 5 2 5 N;+18 2 10 5 1 5 F",
        "Skewers|Skewers on the grill|Шашлык на мангале|26 14 26262a a84a2e aab1b9|1 0 2 1 7 1 1q;0 7 1 26 6 12 1;1 11 2 24 2 10 0;1 11 2 24 1 10 K;+2 11 3 3 1 2 Z>5,0,0*5;+4 11 6 2 1 2 o>5,0,0*4;+3 11 9 2 1 2 Z>6,0,0*4;0 9 0 26 1 1 3;3 13 -2 1 1 18 5>4,0,0*6;2 13 3 3 2 2 4>4,0,0*6;2 13 6 3 2 1 h>4,0,0*6;2 13 7 3 2 2 4>4,0,0*6;2 13 10 3 2 1 r>4,0,0*6;3 13 -3 1 1 2 w>4,0,0*6",
        "Dumplings|Bamboo steamer|Пароварка с пельменями|16 16 c99a62 9a6a3f f2efe8|i0 0 0 16 4 16 1;f0 0 0 16 1 16 4;f0 3 0 16 1 16 4;i0 4 0 16 4 16 1;i1 6 1 14 2 14 0;f0 7 0 16 1 16 4;i1 5 1 14 1 14 e;o2 6 5 5 4 5 5;o9 6 5 5 4 5 5;o6 6 1 5 4 5 5;o6 6 9 5 4 5 5;4 9 7 1 1 1 9;11 9 7 1 1 1 9;8 9 3 1 1 1 r;8 9 11 1 1 1 r;+l0 8 15 17 8 11 W;+l0 8 13 17 8 9 W",
        "Easter|Easter cake and eggs|Кулич и яйца|22 14 c8893f f2efe8 b5342e|i0 0 0 22 1 14 h;i2 1 3 9 9 9 1;i1 9 2 11 2 11 4;3 7 2 1 2 1 4;8 6 2 1 3 1 4;d2 11 3 9 2 9 4;5 13 6 2 3 1 y;+3 12 5 1 1 1 r;+8 12 5 1 1 1 e;+5 13 4 1 1 1 v;+7 12 9 1 1 1 b;o12 1 1 5 6 5 5;f12 3 1 5 1 5 y;o16 1 5 5 6 5 b;f16 3 5 5 1 5 h;o12 1 7 5 6 5 e;f12 4 7 5 1 5 v;+17 1 1 3 1 2 e;+16 1 11 3 1 2 E",
        "Honey|Honey pot|Горшочек мёда|14 12 b06a43 e9c03f 9a6a3f|o1 0 0 12 11 12 1;i3 9 2 8 2 8 1;f2 10 1 10 1 10 3;i4 10 3 6 1 6 4;!4 3 -1 1 0 HHHHHH/HNHHNH/HNNNNH/HNHHNH/HHHHHH;3 8 0 2 3 2 4;3 5 0 1 3 1 4;+l7 10 6 11 18 6 5;+o5 10 4 3 4 3 5;+-1 0 2 2 1 2 4;+-1 1 2 1 1 1 k;+10 16 5 1 1 1 y;+12 12 2 1 1 2 y;+12 13 3 2 1 1 h",
        "Breakfast|Breakfast tray|Завтрак на подносе|30 18 9a6a3f f2efe8 b5342e|0 0 0 30 1 18 1;0 1 0 30 1 1 3k;0 1 0 1 1 18 3m;0 2 6 1 2 6 3m;i8 1 3 13 1 13 4;x11 2 6 7 4 5 F;x10 2 7 2 3 4 O;x17 2 7 2 3 4 O;14 5 7 1 1 3 O;i22 1 3 6 1 6 4;i23 2 4 4 4 4 5;i23 4 4 4 1 4 N;21 3 5 2 2 1 5;+i2 1 3 4 7 4 o;+i2 7 3 4 1 4 c;+4 6 5 1 5 1 h;+3 1 11 3 2 3 4;+o3 2 11 3 4 3 H;+22 1 11 1 5 1 e;+o21 5 10 3 3 3 5;+8 1 15 12 1 1 g" };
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
