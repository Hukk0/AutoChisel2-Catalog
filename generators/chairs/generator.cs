using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class SeatingGenerator : IShapeGenerator
{
    public string Name => "Seating";
    public string DisplayName => Lang.L("Chairs and armchairs", "Стулья и кресла");
    public string Description => Lang.L(
        "Thirty-odd seats in the size of the player: carved, Windsor and bentwood chairs, shell and wicker chairs, bar stools, club and wing armchairs, a rocking chair, office and gaming chairs, deck chair, throne, hanging egg, diner booth, cinema seats, barber's chair, school desk, hammock, chaise longue, garden swing.",
        "Больше тридцати сидений в рост игрока: резной, виндзорский и венский стулья, стул-ракушка и плетёные кресла, барные стулья, клубное кресло и кресло с ушами, качалка, офисное и игровое, шезлонг, трон, подвесное яйцо, диванчик из кафе, кресла кинотеатра, парикмахерское, парта, гамак, кушетка, садовые качели.");

    public ShapeParameter[] Parameters => Common(SeatThings, "Seat", "Сиденье", 0);
    public GeneratedShape Generate(Dictionary<string, object> p) => Show(p, Parameters, SeatThings);

    static readonly string[] SeatThings = {
        "Dining|Carved chair|Стул с резной спинкой|12 12 9a6a3f b5342e cf9f35|1 0 1 2 8 2 3q;0 8 0 12 2 12 1;1 7 1 10 1 10 3;1 10 10 10 13 2 1;2 23 10 8 1 2 2;3 12 10 6 1 2 0;3 20 10 6 1 2 0;3 14 10 1 5 2 0m;5 14 10 2 5 2 2;4 15 10 4 3 2 1;5 16 10 2 1 2 0;+1 10 1 10 1 8 4",
        "Windsor|Windsor chair|Виндзорский стул|14 14 6a452b b5342e cf9f35|i0 8 1 14 2 13 1;l3 7 3 1 0 0 3m;l3 7 11 1 0 13 3m;3 4 2 8 1 1 3;3 4 11 8 1 1 3;1 10 11 1 10 1 2m;3 10 12 1 13 1 2>2,0,0*4;10 10 12 1 13 1 2;2 23 12 10 2 1 1;0 16 3 1 1 9 1m;0 10 4 1 6 1 2m;0 16 11 14 1 1 1",
        "Bentwood|Bentwood café chair|Венский стул|14 14 4a3020 c99a62 cf9f35|i1 9 1 12 2 12 1;i2 11 2 10 1 10 4;1 0 2 1 9 1 1m;1 0 11 1 9 1 1m;f1 5 1 12 1 12 1;r1 10 12 12 15 1 1;r3 10 12 8 12 1 1;2 10 12 1 5 1 1m;+l4 13 12 9 19 12 3;+l9 13 12 4 19 12 3",
        "Shell|Shell chair|Стул-ракушка|14 14 f2efe8 9a6a3f 26262a|l4 7 4 1 0 1 4m;l4 7 10 1 0 13 4m;4 5 4 6 1 6 5;2 8 0 10 2 12 1;1 9 0 1 2 11 1m;0 10 2 1 3 10 1m;2 10 11 10 9 2 1;1 11 10 1 7 2 1m;3 19 12 8 2 1 1;0 12 7 1 2 5 1m;3 9 1 8 1 9 2",
        "Wicker|Wicker armchair|Плетёное кресло|16 15 c99a62 b5342e 6a452b|1 0 1 2 4 2 5q;0 4 0 16 5 15 1;0 6 0 16 1 1 3k;0 6 0 1 1 15 3m;2 9 1 12 1 11 4;0 9 0 2 3 12 1m;0 12 3 2 2 10 1m;0 14 7 2 3 7 1m;0 17 10 2 4 5 1m;1 9 12 14 14 2 1;2 23 12 12 2 2 1;3 11 11 1 1 1 3>3,0,0*4;4 14 11 1 1 1 3>3,0,0*3;3 17 11 1 1 1 3>3,0,0*4;4 20 11 1 1 1 3>3,0,0*3",
        "Peacock|Peacock chair|Кресло «павлин»|24 18 c99a62 e6d7b4 6a452b|n6 0 2 12 5 12 1;u6 5 2 12 5 12 1;f6 0 2 12 1 12 3;i5 10 1 14 2 14 1;i6 12 2 12 1 11 4;z1 12 15 22 22 1 1;r1 12 14 22 22 2 2;r4 15 14 16 16 1 3;r7 18 14 10 10 1 5;11 13 14 2 20 1 3;4 22 14 16 2 1 3;4 12 4 1 5 1 1m;4 17 3 2 1 12 2m;9 12 15 6 3 1 1",
        "BarStool|Round bar stool|Барный стул круглый|12 12 aab1b9 b5342e c3c6ca|i1 0 1 10 1 10 1;i4 1 4 4 1 4 1;5 2 5 2 16 2 1;f2 7 2 8 1 8 1;5 7 2 2 1 8 1;i1 18 1 10 1 10 5;i0 19 0 12 3 12 4;i2 22 2 8 0 8 9",
        "BarChair|Bar chair with a back|Барный стул со спинкой|14 14 6a452b c99a62 cf9f35|1 0 1 2 15 2 1q;2 5 1 10 1 1 5k;1 5 3 1 1 8 5m;1 15 0 12 3 13 4;0 16 2 1 3 11 4m;1 18 11 12 5 2 4;0 18 6 1 3 7 4m;3 23 12 8 1 1 4;2 17 1 10 1 9 9",
        "Milking|Three-legged stool|Табурет на трёх ножках|12 12 9a6a3f 6a452b cf9f35|i0 8 0 12 2 12 1;i1 10 1 10 0 10 2;l3 7 3 1 0 0 4;l8 7 3 10 0 0 4;l6 7 9 6 0 11 4;5 9 5 2 1 2 0",
        "Stool|Kitchen stool|Табуретка|12 12 f2efe8 9a6a3f cf9f35|1 0 1 2 9 2 1q;2 3 1 8 1 1 1k;1 5 2 1 1 8 1m;1 7 1 10 2 10 3;0 9 0 12 2 12 4;5 10 4 2 1 4 0",
        "Club|Leather club chair|Кожаное клубное кресло|24 22 6a2f22 4a3020 cf9f35|1 0 1 2 2 2 4q;1 2 1 22 5 20 3;0 3 1 5 9 20 1m;z0 9 0 6 6 21 1m;z1 10 -1 4 4 1 2m;5 7 0 14 4 16 2;4 7 16 16 11 5 1;x3 15 15 18 6 6 1;7 12 15 1 1 1 5>3,0,0*4;9 15 14 1 1 1 5>3,0,0*3;1 4 0 1 1 1 5m>0,2,0*3",
        "Wing|Wing chair|Кресло с ушами|22 20 35602f 6a452b cf9f35|1 0 1 2 4 2 4q;1 4 1 20 4 18 3;5 8 0 12 3 14 2;1 8 1 4 6 16 1m;z1 12 0 4 4 16 1m;3 8 14 16 18 4 1;1 14 10 3 13 7 1m;2 26 12 3 2 5 1m;4 26 14 14 3 4 1;6 13 13 1 1 1 5>3,0,0*4;8 17 13 1 1 1 5>3,0,0*3;6 21 13 1 1 1 5>3,0,0*4;+7 11 11 8 6 2 y",
        "Rocking|Rocking chair|Кресло-качалка|16 26 9a6a3f b5342e cf9f35|1 0 6 2 1 12 3m;1 1 2 2 1 4 3m;1 1 18 2 1 4 3m;1 2 0 2 1 2 3m;1 2 22 2 1 3 3m;1 1 6 2 9 2 1m;1 1 16 2 9 2 1m;1 10 4 14 2 14 1;1 12 6 1 5 1 1m;0 17 4 2 1 14 1m;1 12 17 2 14 2 1m;3 13 18 1 12 1 2>2,0,0*5;2 25 17 12 3 2 1;+3 12 5 10 1 11 4;+3 13 16 10 8 1 4;+3 15 15 10 1 1 9;+3 18 15 10 1 1 9",
        "BeanBag|Bean bag|Кресло-мешок|22 22 db7a2b 2f8f8c f2efe8|o0 -3 0 22 14 22 1;o2 2 8 18 16 13 1;o5 8 0 12 8 11 2;l11 14 20 11 2 21 3;l4 13 18 1 3 14 3m;11 17 15 1 2 1 3;0 -3 0 22 3 22 0",
        "Office|Office chair|Офисное кресло|18 18 26262a 484a50 c3c6ca|8 2 1 2 1 16 5;1 2 8 16 1 2 5;8 0 0 2 2 2 k;8 0 16 2 2 2 k;0 0 8 2 2 2 km;8 3 8 2 6 2 5;2 9 1 14 3 14 1;3 12 2 12 1 12 4;8 11 15 2 5 1 5;3 14 14 12 13 2 1;4 27 14 10 1 2 1;4 16 13 10 1 1 4>0,3,0*4;1 10 7 1 5 2 5m;0 15 4 2 1 8 1m",
        "Gaming|Gaming chair|Игровое кресло|20 20 26262a b5342e 8d9096|9 2 1 2 1 18 5;1 2 9 18 1 2 5;9 0 0 2 2 2 k;9 0 18 2 2 2 k;0 0 9 2 2 2 rm;9 3 9 2 5 2 5;3 8 2 14 3 14 1;2 9 1 2 3 14 4m;3 11 14 14 14 3 1;2 13 13 2 8 3 4m;1 15 13 1 5 2 4m;4 25 14 12 6 3 1;3 26 14 1 4 2 4m;7 27 13 6 3 1 4;6 12 13 8 4 1 4;9 14 13 2 9 1 4;1 9 8 1 6 2 5m;0 15 5 2 1 8 1m",
        "Director|Director's chair|Режиссёрское кресло|20 15 9a6a3f 26262a cf9f35|2 0 0 1 1 14 1m;l3 1 1 16 11 1 1;l16 1 1 3 11 1 2;l3 1 12 16 11 12 1;l16 1 12 3 11 12 2;1 11 0 2 1 14 1m;3 12 0 14 1 14 4;1 12 1 1 6 1 1m;1 12 12 1 15 1 1m;0 18 0 2 1 13 1m;1 22 11 18 5 1 4;!7 23 10 1 0 .hhhh./h.hh.h/.hhhh.",
        "DeckChair|Beach deck chair|Шезлонг|18 30 c99a62 2f62a8 f2efe8|0 0 2 1 1 24 1m;l1 1 25 1 11 3 1m;l1 1 3 1 24 27 1m;2 11 2 14 1 1 1;2 24 27 14 1 1 1;l1 12 14 1 0 22 2m;3 10 3 12 1 3 4;3 8 6 12 2 2 4;3 7 8 12 1 4 4;3 8 12 12 1 3 4;3 9 15 12 2 2 4;3 11 17 12 2 2 4;3 13 19 12 3 2 4;3 16 21 12 3 2 4;3 19 23 12 3 2 4;3 22 25 12 2 2 4;5 10 3 2 1 3 5m;5 8 6 2 2 2 5m;5 7 8 2 1 4 5m;5 8 12 2 1 3 5m;5 9 15 2 2 2 5m;5 11 17 2 2 2 5m;5 13 19 2 3 2 5m;5 16 21 2 3 2 5m;5 19 23 2 3 2 5m;5 22 25 2 2 2 5m;+4 20 22 10 3 2 y",
        "Garden|Garden slat chair|Садовое кресло из реек|22 24 7fb2d0 5c9440 cf9f35|1 0 2 2 13 2 1m;1 0 17 2 13 2 1m;0 13 0 4 1 19 2m;3 8 1 16 1 1 1;3 8 2 16 2 3 1;3 7 5 16 2 3 2;3 6 8 16 2 3 1;3 5 11 16 2 3 2;3 4 14 16 2 3 1;3 5 16 3 21 2 1m;6 5 16 2 22 2 2m;8 5 16 3 23 2 1m;4 16 18 14 1 1 3;4 24 18 14 1 1 3;+7 9 13 8 7 3 y;+1 14 4 2 3 2 o",
        "Throne|Throne|Трон|24 22 cf9f35 7d221f e9c03f|0 0 0 24 2 22 g;2 2 0 20 2 20 G;4 4 3 3 5 3 1q;4 4 4 16 5 14 3;5 9 4 14 2 13 4;3 9 3 3 8 3 1m;3 16 3 3 2 14 1m;o3 17 2 3 3 3 5m;4 9 17 16 26 3 1;6 11 16 12 19 1 4;3 9 17 2 28 3 2m;o2 37 16 4 4 4 5m;8 35 17 8 5 3 1;10 40 17 4 3 3 1;11 43 18 2 2 1 5;11 38 16 2 2 1 r;8 14 15 1 1 1 5>4,0,0*3;10 18 15 1 1 1 5>4,0,0*2;8 22 15 1 1 1 5>4,0,0*3;10 26 15 1 1 1 5>4,0,0*2;8 30 15 1 1 1 5>4,0,0*3",
        "Egg|Hanging egg chair|Подвесное кресло-яйцо|26 26 c99a62 e6d7b4 484a50|f2 0 2 22 2 22 5;12 1 2 2 1 22 5;12 1 22 2 38 2 5;12 39 13 2 2 11 5;12 41 16 2 1 6 5;12 32 12 2 8 2 5;o2 7 4 22 27 18 1;o4 9 2 18 22 16 0;5 10 7 1 1 1 0;o5 8 5 16 7 14 4;l3 14 5 3 26 9 3m;l6 7 6 5 30 10 3m;+9 13 13 8 7 3 y",
        "Booth|Diner booth|Диванчик в кафе|28 14 b5342e 26262a c3c6ca|1 0 1 26 2 12 4;0 2 0 28 7 14 1;0 8 -1 28 2 11 2;1 10 10 26 10 3 1;0 9 12 28 11 2 3;1 12 9 26 1 1 3;1 15 9 26 1 1 3;0 19 9 28 3 5 1;1 22 10 26 0 3 2;0 4 -1 28 1 1 5",
        "Pouf|Pouf|Пуф|16 16 7a4b9a cf9f35 cf9f35|i2 0 2 12 1 12 4;i0 1 0 16 9 16 1;i1 10 1 14 1 14 2;f0 5 0 16 1 16 4;7 11 7 2 1 2 5;4 11 7 1 0 2 3m;+!5 11 5 1 1 .3..3./3....3/....../3....3/.3..3.",
        "Stump|Tree stump seat|Пенёк|14 14 6a452b c99a62 5c9440|i1 0 1 12 9 12 1;i0 0 0 14 2 14 1;0 0 5 2 1 4 1m;5 0 0 4 1 2 1;i1 9 1 12 1 12 4;f3 9 3 8 1 8 3;i6 9 6 2 1 2 3;1 3 4 1 5 1 3;12 2 6 1 6 1 3;5 1 0 1 7 1 3>3,0,0*2;+0 2 8 1 2 3 5;+11 9 2 2 1 2 5;+-1 0 11 2 2 2 r;+-1 2 11 2 1 2 h",
        "Piano|Piano stool|Вращающийся табурет|12 12 7d3f2a b5342e cf9f35|l5 4 5 0 0 0 1m;l5 4 6 0 0 11 1m;i3 3 3 6 2 6 1;i4 5 4 4 3 4 3;5 8 5 2 3 2 5;i2 11 2 8 1 8 1;i1 12 1 10 2 10 4;f0 12 0 12 1 12 5",
        "HighChair|Child's high chair|Детский стульчик|16 18 f2efe8 e59aa8 9a6a3f|l3 14 4 1 0 1 5m;l3 14 12 1 0 16 5m;2 6 2 12 1 1 5;2 6 13 12 1 1 5;3 14 2 10 2 11 1;3 16 12 10 11 2 1;4 17 11 8 8 1 4;2 16 4 1 4 9 1m;0 20 -1 16 1 7 1;1 21 0 14 0 5 2;3 5 1 10 1 3 5;+i3 21 1 5 1 4 y;+10 21 1 2 3 2 r;+5 22 2 1 1 1 e;+6 28 12 1 1 1 0",
        "Wheelchair|Wheelchair|Инвалидное кресло|22 26 26262a 2f62a8 c3c6ca|e0 0 8 2 17 17 1m;x0 7 15 2 3 3 5m;2 8 15 1 4 2 5m;0 8 9 1 1 15 5m;0 1 16 1 15 1 5m;3 11 5 16 2 14 4;3 13 18 16 13 2 4;3 13 18 1 13 2 5m;3 12 4 1 6 1 5m;3 18 4 1 1 14 1m;2 24 19 1 1 5 1m;3 4 2 1 9 1 5m;e2 0 1 1 5 5 1m;4 3 -2 6 1 4 5m;3 10 5 1 1 14 5m",
        "Barber|Barber's chair|Парикмахерское кресло|22 28 b5342e f2efe8 c3c6ca|i5 0 8 12 1 12 5;i7 1 10 8 2 8 5;i9 3 12 4 6 4 5;4 9 6 14 4 14 1;3 10 6 1 4 14 4m;1 14 7 3 2 11 1m;1 11 8 1 3 2 5m;1 11 16 1 3 2 5m;5 13 18 12 13 3 1;5 13 17 1 13 1 4m;9 26 19 4 4 1 5;7 29 18 8 5 3 1;6 5 0 10 1 4 5;6 6 -1 10 1 2 5;7 6 4 1 5 2 5m;5 9 4 12 5 2 1;12 6 13 11 1 1 5",
        "Cinema|Cinema seats|Кресла кинотеатра|44 18 7d221f 26262a cf9f35|1 0 6 1 9 8 4>14,0,0*4;0 9 2 3 2 12 4>14,0,0*4;1 11 3 1 0 2 k>14,0,0*4;3 5 2 11 4 11 1>14,0,0*3;3 9 2 11 1 11 2>14,0,0*3;3 8 13 11 17 3 1>14,0,0*3;3 11 12 11 11 1 2>14,0,0*3;4 25 13 9 1 3 1>14,0,0*3;7 23 12 3 1 1 5>14,0,0*3;2 0 9 40 2 2 k;+20 10 6 6 6 6 r;+21 16 7 4 2 4 y;+29 11 3 2 4 2 h;+29 13 3 2 1 2 r",
        "School|School desk|Школьная парта|24 30 9a6a3f 35602f 8d9096|1 0 1 1 12 1 4m;1 0 12 1 12 1 4m;1 0 1 1 1 12 4m;2 11 2 20 1 1 4;0 13 0 24 1 14 1;1 10 1 22 3 12 3;1 10 13 22 3 1 0;2 11 2 20 1 11 0;0 14 0 24 1 2 2;5 0 18 1 8 1 4m;5 0 28 1 18 1 4m;5 0 18 1 1 10 4m;4 8 17 16 1 12 1;4 14 28 16 5 1 1;+3 14 5 6 1 5 h;+3 15 5 6 0 1 r;+12 14 6 5 2 4 b;+12 16 6 5 1 4 r;+20 14 3 1 1 5 y;+18 14 1 2 1 1 k;+-1 3 5 2 8 7 r",
        "Curule|Folding X-chair|Кресло Савонаролы|20 16 7d3f2a b5342e cf9f35|2 0 2 5 1 2 1m;2 0 12 5 1 2 1m;l4 1 2 15 11 2 1;l15 1 2 4 11 2 1;l4 1 5 15 11 5 2;l15 1 5 4 11 5 2;l4 1 9 15 11 9 1;l15 1 9 4 11 9 1;l4 1 13 15 11 13 2;l15 1 13 4 11 13 2;3 11 1 14 1 14 1;4 12 1 12 2 14 4;l4 11 2 1 17 2 1m;l4 11 13 1 17 13 1m;0 17 0 2 2 15 1m;0 17 -1 2 2 1 5m;1 19 13 1 5 1 1m;1 18 13 18 7 2 1;3 20 12 14 3 1 4;9 25 13 2 1 2 5;9 5 1 2 2 1 5",
        "Acapulco|String lounge chair|Кресло «Акапулько»|22 22 2f8f8c 26262a 26262a|l6 9 7 2 0 1 5m;l7 8 13 5 0 20 5m;2 0 1 18 1 1 5;f2 7 1 18 2 16 1;i3 7 2 16 2 14 3;f3 9 2 16 1 14 1;2 9 4 1 4 10 1m;1 13 7 1 4 9 1m;1 17 10 1 6 8 1m;3 9 14 1 14 3 1>3,0,0*6;4 9 15 14 12 1 3;1 20 14 1 4 2 5m;2 23 14 18 1 3 5;4 24 15 14 1 2 5;7 25 15 8 1 2 5",
        "Lounge|Steel and leather lounge|Кресло «Барселона»|24 24 26262a 484a50 c3c6ca|l2 0 20 2 12 2 5m;l2 0 3 2 22 21 5m;2 0 2 20 1 1 5;2 0 20 20 1 1 5;1 9 1 22 4 15 1;1 9 15 22 3 3 1;1 12 16 22 4 3 1;1 15 18 22 9 3 1;4 13 2 1 1 13 4>4,0,0*5;2 13 5 20 1 1 4>0,0,4*3;4 14 17 1 9 1 4>4,0,0*5;2 17 17 20 1 1 4>0,3,0*2",
        "Cushions|Floor cushions|Подушки для пола|18 18 b5342e cf9f35 24365f|1 0 1 16 3 16 1;2 3 2 14 1 14 1;0 0 0 2 2 2 4q;1 4 2 16 3 15 5;2 7 3 14 1 13 5;0 4 1 2 2 2 4q;2 8 2 15 3 14 e;3 11 3 13 1 12 e;9 12 8 1 1 1 4;9 6 1 2 1 1 7;+4 12 5 1 1 1 4;+13 12 5 1 1 1 4",
        "Camping|Camping chair|Туристическое кресло|22 18 5c9440 26262a 8d9096|l2 0 1 18 11 13 4;l19 0 1 3 11 13 4;l2 0 14 6 10 2 4;l19 0 14 15 10 2 4;4 9 1 14 2 12 1;3 9 12 16 14 2 1;4 23 11 14 3 1 2;2 11 12 1 13 1 4m;1 16 0 3 1 14 1m;2 9 1 1 7 1 4m;1 14 1 3 3 3 k;+1 15 1 2 4 2 r;5 12 11 12 1 1 3",
        "Hammock|Hammock on a stand|Гамак на стойке|60 20 9a6a3f 2f8f8c e6d7b4|6 0 2 3 2 16 1m;6 0 9 48 2 2 1;l8 1 10 1 24 10 1m;l9 1 10 2 24 10 1m;2 22 10 4 1 1 5m;5 21 10 1 1 1 5m;5 20 7 4 1 6 4m;8 18 5 4 2 10 4m;12 15 4 4 3 12 4m;16 13 3 6 2 14 4m;22 11 3 16 2 14 4;22 12 3 4 1 14 5m;8 18 5 1 1 10 5m;28 13 3 4 0 14 5;13 16 3 3 1 1 5m;22 13 2 16 1 1 5k;+11 17 6 5 3 8 h;+26 13 8 7 1 5 r",
        "Chaise|Chaise longue|Кушетка|48 20 7a4b9a cf9f35 cf9f35|2 0 2 2 5 2 5q;1 5 1 46 3 18 3;1 8 1 46 4 18 1;2 12 2 44 1 16 2;z1 12 1 7 7 18 1;1 9 1 5 6 18 1;z1 13 0 5 5 1 5;8 12 16 30 9 3 1;8 20 16 14 3 3 1;22 19 16 8 3 3 1;38 12 16 5 5 3 1;1 7 0 46 1 1 5;11 15 15 1 1 1 5>5,0,0*6;13 18 15 1 1 1 5>5,0,0*3;+x7 13 3 5 5 12 4",
        "Swing|Garden swing seat|Садовые качели|56 30 9a6a3f 5c9440 f2efe8|l3 0 1 3 42 14 1m;l3 0 28 3 42 15 1m;3 14 6 1 1 18 1m;2 42 14 52 2 2 1;0 44 3 56 2 24 4;3 46 6 50 1 18 4;0 42 2 6 2 1 5>12,0,0*5;6 42 2 6 2 1 4>12,0,0*4;0 42 27 6 2 1 5>12,0,0*5;8 14 9 1 30 1 5m;8 14 20 1 30 1 5m;9 11 6 2 1 16 1m;7 12 6 42 1 1 1;7 12 8 42 2 14 1;8 14 8 40 2 11 4;7 14 19 42 12 2 1;8 16 18 40 9 1 4;17 14 8 1 2 11 9>11,0,0*3;17 16 17 1 9 1 9>11,0,0*3;6 18 7 2 1 13 1m;+10 16 14 7 6 3 y" };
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
