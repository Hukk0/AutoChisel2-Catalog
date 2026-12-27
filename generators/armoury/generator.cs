using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ArmouryGenerator : IShapeGenerator
{
    public string Name => "Armoury";
    public string DisplayName => Lang.L("Armoury: weapons, shields, armour", "Оружейная: оружие, щиты, доспехи");
    public string Description => Lang.L(
        "Everything for an armoury and a knights' hall: racks and boards with weapons, a barrel, a crate and a pyramid of arms, crossed weapons behind a shield, stars and fans of blades, a trophy of arms, shields with coats of arms, helmets, whole suits of armour, bows and a target, a sword in the stone, a hunting trophy. 47 weapons; the time and people choose the weapons, the helmet, the shield and the colours, and each of them can be chosen apart.",
        "Всё для оружейной и рыцарского зала: стойки и щиты с оружием, бочка, ящик и пирамида, скрещённое оружие за щитом, звёзды и веера клинков, военный трофей, щиты с гербами, шлемы, целые доспехи, луки и мишень, меч в камне, охотничий трофей. 47 видов оружия; эпоха подбирает оружие, шлем, щит и цвета, но каждую часть можно выбрать отдельно.");

    static readonly string[] Kinds = {
        "Wall|Weapons on a wall board|Оружие на настенном щите", "Rows|Weapons in rows on the wall|Оружие рядами на стене", "Rack|Rack for swords and axes|Стойка для мечей и топоров", "Poles|Rack for spears and halberds|Стойка для копий и алебард", "Round|Round stand|Круглая стойка", "Barrel|Barrel with weapons|Бочка с оружием", "Crate|Crate with weapons|Ящик с оружием", "Stack|Pyramid of arms in a camp|Походная пирамида оружия",
        "Crossed|Shield and crossed weapons|Щит со скрещённым оружием", "Star|Star of weapons|Звезда из оружия", "Fan|Fan of weapons|Веер из оружия", "Panoply|Trophy of arms|Военный трофей", "Shields|Shields|Щиты", "Helmets|Helmets|Шлемы", "Armour|Suit of armour|Доспехи на стойке", "Low|Low stand, katana-kake|Низкая подставка для катан",
        "Bows|Bows and quivers|Луки и колчаны", "Target|Archery target|Мишень для лучников", "Stone|Sword in the stone|Меч в камне", "Altar|Relic on an altar|Реликвия на алтаре", "Fallen|Memorial of a warrior|Памяти воина", "Trophy|Hunting trophy|Охотничий трофей", "Weapon|One weapon or a row of them|Одно оружие или ряд" };
    static readonly string[] Eras = { "Auto|As usual|Как обычно", "Knights|Knights|Рыцари", "Vikings|Vikings|Викинги", "Rome|Rome|Рим", "Greece|Ancient Greece|Древняя Греция", "Japan|Japan|Япония", "East|East|Восток", "Renaissance|Renaissance|Возрождение", "Pirates|Pirates|Пираты", "Elves|Elves|Эльфы", "Dwarves|Dwarves|Гномы", "Darkness|Dark lord|Тёмный властелин" };
    static readonly string[] Weapons = {
        "Sword|Knight's sword|Рыцарский меч|b|30|8.1|T .5 Z 3 s P -1.5,8 -1.5,24 -.5,30 .5,30 1.5,24 1.5,8 Z 0 f L .4 .4 0,8 0,21 g T 1 P -4.6,6.9 4.6,6.9 4.6,8.1 -4.6,8.1 l T 0 L .8 .8 0,2.8 0,6.6 g O 0 1.4 1.6 1.6",
        "Longsword|Longsword|Длинный меч|b|39|11.1|T .5 Z 3 s P -1.6,11 -1.5,28 -1.2,34 -.5,39 .5,39 1.2,34 1.5,28 1.6,11 Z 0 f L .4 .4 0,11 0,27 g T 1 P -5.6,9.9 5.6,9.9 5.6,11.1 -5.6,11.1 M P 5.6,8.9 4.4,8.9 4.4,10 5.6,10 N l T 0 L .8 .8 0,2.8 0,9.6 g T 1 P -.9,5.9 .9,5.9 .9,7.1 -.9,7.1 T 0 O 0 1.5 1.6 1.7",
        "Greatsword|Two-handed sword|Двуручный меч|b|52|15|T .6 Z 3 s P -2.3,22 -2.2,44 -.5,52 .5,52 2.2,44 2.3,22 Z 0 M P 4.6,25.4 1.6,21 1.6,24.6 N f L .4 .4 0,22 0,43 l T .8 P -1.1,15 1.1,15 1.1,22 -1.1,22 g T 1 M L .8 .7 0,14.4 5,14.4 7.6,12.6 O 8.2 11.8 1.1 1.1 N T 2 P -2,13.6 2,13.6 2,15.1 -2,15.1 l T 0 L .9 .9 0,3 0,13.4 g T 1.1 P -1.1,7.9 1.1,7.9 1.1,9.1 -1.1,9.1 T 0 O 0 1.7 1.8 1.9",
        "Flamberge|Flamberge|Фламберг|b|52|15|T .6 Z 3 s S -1.6,22 -2.8,25.5 -1.3,29 -2.7,32.5 -1.1,36 -2.3,39.5 -.8,43 -1.4,47 0,53 .8,47 2.2,43 1.1,39.5 2.5,36 1.3,32.5 2.7,29 1.3,25.5 2.2,22 Z 0 M P 4.6,25.4 1.6,21 1.6,24.6 N l T .8 P -1.1,15 1.1,15 1.1,22 -1.1,22 g T 1 M L .8 .7 0,14.4 5,14.4 7.6,16.2 O 8.2 17 1.1 1.1 N T 2 P -2,13.6 2,13.6 2,15.1 -2,15.1 l T 0 L .9 .9 0,3 0,13.4 g T 0 O 0 1.7 1.8 1.9",
        "Claymore|Claymore|Клеймор|b|47|13|T .6 Z 3 s P -2.2,12 -2,38 -.5,47 .5,47 2,38 2.2,12 Z 0 f L .4 .4 0,14 0,32 g T 1 M L .9 .7 0,12 4,13.4 7,15.4 O 7.6 17.2 .9 .9 O 9 15.9 .9 .9 O 7.6 14.6 .9 .9 O 6.3 16 .9 .9 N T 1.4 P -1.7,10.9 1.7,10.9 1.4,13.6 0,15.4 -1.4,13.6 l T 0 L .9 .9 0,3 0,11 g T 0 O 0 1.6 1.9 1.7",
        "VikingSword|Viking sword|Меч викинга|b|30|8|T .5 Z 3 s P -2.3,8 -2.1,23 -1.3,28 -.4,30 .4,30 1.3,28 2.1,23 2.3,8 Z 0 p P -1.2,8 -1.1,23 1.1,23 1.2,8 g T 1.2 P -3.6,5.9 3.6,5.9 3.6,8.1 -3.6,8.1 h T 1.3 P -3.6,6.9 3.6,6.9 3.6,7.4 -3.6,7.4 l T 0 L .9 .9 0,3 0,5.6 g T 1.2 P -2.6,1.9 2.6,1.9 2.6,3.1 -2.6,3.1 O 0 1.1 1.4 1.4 O -1.9 1.4 1 1 O 1.9 1.4 1 1",
        "Gladius|Gladius|Гладиус|b|24|8.1|T .5 Z 3 s P -2.4,8 -1.7,13 -2.4,18 -.4,24 .4,24 2.4,18 1.7,13 2.4,8 Z 0 f L .4 .4 0,8 0,19 w T 1.5 P -2.8,6.4 2.8,6.4 2.8,8.1 -2.8,8.1 o T 0 L .9 .9 0,3.4 0,6.4 w O 0 1.8 2 1.9 g T .8 O 0 .2 .6 .6",
        "Rapier|Rapier|Рапира|b|44|9.6|T .5 s P -.6,9 -.6,42 0,44 .6,42 .6,9 g T 2.6 S -2.9,8 2.9,8 2.5,9.6 0,10.6 -2.5,9.6 T .6 L .5 .5 -5.6,7.5 5.6,7.5 O -6 7.5 .9 .9 O 6 7.5 .9 .9 L .5 .5 3,8 4.2,5.4 3.4,2.4 .8,1 l T 0 L .8 .8 0,2.8 0,6.6 g O 0 1.3 1.5 1.5",
        "Sabre|Sabre|Сабля|b|35|8.4|T .5 Z 1 s P -1.4,8 -.9,14 -1.2,20 -2.6,26 -4.8,31 -7,35 -4,33 -1.8,30 .2,26 1.4,20 1.8,14 1.5,8 Z 0 g T 1 L .7 .7 -3,6.6 0,7.4 3,7.6 O -3.4 6.4 .9 .9 T .6 L .5 .5 3,7.6 4.4,5 3.6,2 .8,.9 l T 0 L .8 .9 0,7 0,4.4 .4,1.8 g O .4 1.2 1.3 1.3",
        "Cutlass|Cutlass|Абордажная сабля|b|28|8|T .5 Z 1 s P -1.6,8 -1.4,16 -2.2,23 -3.4,28 -.4,26.4 1.8,22 2.4,16 2.2,8 Z 0 b T 2 S -2.6,7.4 2.6,7.6 5.2,5.2 5.4,2 4,1.2 3.6,4 1.8,6 -2.4,6 w T 0 L .9 .9 0,6.6 0,2 b O 0 1.2 1.3 1.3",
        "Scimitar|Scimitar|Скимитар|b|34|8|T .5 Z 1 s P -1.2,8 -.6,13 -.6,18 -1.8,22.6 -4.2,26.2 -3.8,27.2 -6,30.2 -9.6,34 -3.4,31.8 .2,28 2,23 2.4,18 2,13 1.3,8 Z 0 g T 1 P -3.6,6.9 3.6,6.9 3.6,8.1 -3.6,8.1 O -3.8 7.5 .9 .9 O 3.8 7.5 .9 .9 l T 0 L .9 1.1 0,6.6 -.2,4 .6,1.8 g O 1.4 1.3 1.3 1.2",
        "Falchion|Falchion|Фальшион|b|28|8|T .5 Z 1 s P -1.3,8 -1.5,20 -1.4,24.6 .4,28 2.8,25 3.4,22 2.2,15 1.3,8 Z 0 f L .4 .4 -.6,9 -.6,21 g T 1 L .7 .7 -3.8,6.6 -1.4,7.4 1.4,7.6 3.8,8.6 l T 0 L .8 .8 0,2.8 0,6.6 g O 0 1.4 1.5 1.5",
        "Khopesh|Khopesh|Хопеш|b|29|8|T .5 s P -1.2,8 -1.1,13.4 1.4,13.4 1.2,8 Z 1 P -1.1,13 .4,16 1.8,19 2,22 1.2,25.4 -.6,29 2.4,27.6 4.6,24.6 5.2,21 4.4,17 1.4,13 Z 0 f L .4 .4 0,8 0,13 g T 1 P -1.8,6.9 1.8,6.9 1.8,8.1 -1.8,8.1 v T 0 L .9 .9 0,2.2 0,6.6 g T 1.1 P -1.1,3.9 1.1,3.9 1.1,5.1 -1.1,5.1 T 0 O 0 1.2 1.3 1.3",
        "Katana|Katana|Катана|b|37|11|T .5 Z 1 s P -1.4,11 -1,20 -1.6,28 -3,34.4 -4.4,37 -1.8,35 .2,28 1.2,20 1.4,11 Z 0 g T 1.6 P -2.6,9.9 2.6,9.9 2.6,11.1 -2.6,11.1 d T 0 L .9 .9 0,1.6 0,9.4 g T 1.1 P -1.1,0 1.1,0 1.1,1.1 -1.1,1.1",
        "Dagger|Dagger|Кинжал|b|17|6.1|T .5 Z 3 s P -1.5,6 -1.2,12 -.4,17 .4,17 1.2,12 1.5,6 Z 0 g T 1 P -3.6,4.9 3.6,4.9 3.6,6.1 -3.6,6.1 l T 0 L .8 .8 0,2 0,4.6 g O 0 1.1 1.3 1.2",
        "RuneSword|Rune sword|Рунный меч|b|49|13|T .8 Z 3 s P -2.6,13 -2,17 -3,20 -2.6,40 -.5,49 .5,49 2.6,40 3,20 2,17 2.6,13 Z 0 n L .5 .5 0,15 0,40 g T 1.2 M S 0,10.6 3.6,11.6 7.6,15 9.4,19 5.6,16.4 2.4,14.4 0,14 N j T 1.8 O 0 12.4 1.4 1.4 l T 0 L .9 .9 0,3.4 0,10.6 g T 0 O 0 1.9 2.1 1.9 j T 2.2 O 0 1.9 .7 .7",
        "ElvenBlade|Elven blade|Эльфийский клинок|b|46|15|T .5 Z 1 s P -1.4,15 -1.6,24 -2.4,33 -4.4,41 -6.6,46 -3,43 -.4,38 1.1,31 1.6,23 1.4,15 Z 0 g L .4 .4 -.6,16 -.6,28 T 1 S -3.6,17.6 -1.6,14.4 1.4,13.8 4,11.8 2,14.6 -1,16 w T 0 L .9 .9 .8,1.8 -.2,7 0,13.4 g T 1.1 P -1.4,6.9 1,6.9 1,8.1 -1.4,8.1 T 0 O 1 1.2 1.2 1.2",
        "DarkSword|Dark lord's sword|Меч тёмного властелина|b|48|13|T .7 Z 3 s P -2.6,13 -2.2,19 -4.2,22 -2.2,23.6 -2,29 -3.6,31.6 -1.9,33 -1.6,40 -.4,48 .4,48 1.6,40 1.9,33 3.6,31.6 2,29 2.2,23.6 4.2,22 2.2,19 2.6,13 Z 0 j L .4 .4 0,14 0,38 b T 1.1 M P 0,10.6 5,10.6 9,16 5.6,13 0,13.4 N o T 1.8 O 0 12.4 1.7 1.8 l T 0 L .9 .9 0,3 0,10.4 b T 0 O 0 1.7 1.8 1.8 M T .6 P 1.4,1 3.4,.2 1.4,2.6",
        "BattleAxe|Battle axe|Боевой топор|h|32|22.6|w T 0 L .8 .8 0,.6 0,30 l L .9 .9 0,2.6 0,8 T .5 Z 1 s P .6,24.4 .6,28.6 2.8,29 4.6,31.4 6,33 7.4,30 7.8,26.6 7.4,23 6,20 4.6,21.8 2.8,24 Z 0 P -1.4,25 -1.4,28.2 -5.6,26.6 h T 1.3 P -1.4,24 1.4,24 1.4,29 -1.4,29 T 0 O 0 .8 1.1 1 O 0 30.6 1.1 1.3",
        "DoubleAxe|Double axe|Двойная секира|h|35|18|w T 0 L .9 .9 0,.6 0,32 l L 1 1 0,2.6 0,9 M T .6 Z 1 s P .6,23.6 .6,29.4 3.2,30 5,32.8 6.6,34.8 8.4,31 9,26.6 8.4,22 6.6,18.2 5,20.2 3.2,23 Z 0 f L .4 .4 5,22.4 5.8,26.6 5,30.6 N g T 1.5 P -1.7,23 1.7,23 1.7,30 -1.7,30 T 0 O 0 .9 1.3 1.1 T .7 P -.9,31.6 .9,31.6 0,36",
        "BeardedAxe|Bearded axe|Бородовидный топор|h|30|19|w T 0 L .8 .8 .4,.6 -.2,14 0,29 l L .9 .9 .3,2.6 0,7 T .5 Z 1 s P .6,24.6 .6,28.4 3.4,28 6.4,30 7.2,25 6.4,18.6 4.6,20 3.6,23.8 Z 0 f L .4 .4 4.6,23 5,27 h T 1.3 P -1.5,24 1.3,24 1.3,28.6 -1.5,28.6",
        "Mace|Flanged mace|Шестопёр|h|27|17.6|h T 0 L .8 .8 0,1 0,20 l L .9 .9 0,2 0,7 s T .5 M P .5,18 2.2,19 3.6,21 3.6,23 2.2,25 .5,26 N T 3.6 P -.5,18.6 .5,18.6 .5,25.4 -.5,25.4 T 1.6 P -1.5,19.9 1.5,19.9 1.5,24.1 -1.5,24.1 g T 1.4 P -1.4,17 1.4,17 1.4,18.2 -1.4,18.2 T 0 O 0 26.4 1 1.3 O 0 .9 1.2 1.1 T 1.4 P -1.4,7.9 1.4,7.9 1.4,9.1 -1.4,9.1",
        "Morningstar|Morning star|Моргенштерн|h|31|19.6|w T 0 L .8 .8 0,.6 0,22 l L .9 .9 0,2.4 0,8 s T .6 @ 0 24 100 0 R 8 P -.8,3 0,6.4 .8,3 @ 0 0 100 0 T 5.8 O 0 24 .6 .6 b T 0 O 0 24 3.7 3.7 s T 3.9 O -2.2 25.6 .6 .6 O 2.2 25.6 .6 .6 O -2.2 22.2 .6 .6 O 2.2 22.2 .6 .6 T 5.8 O 0 24 .6 .6 h T 1.2 P -1.3,18.6 1.3,18.6 1.3,20.4 -1.3,20.4",
        "WarHammer|War hammer|Клевец с молотом|h|34|22.6|w T 0 L .8 .8 0,.6 0,28 l L .9 .9 0,2.6 0,8.6 h T 1 P -1,16 1,16 1,26 -1,26 s T 1.5 P 1,24.6 4.4,24.6 4.4,28.4 1,28.4 T 2 P 4.4,23.9 6.2,23.9 6.2,29.1 4.4,29.1 T .6 S -1,24.4 -1,28.6 -4,28 -7.4,24.4 -4,25 T .6 P -1,28.6 0,34.6 1,28.6 h T 1.5 P -1.5,24 1.5,24 1.5,29 -1.5,29 O 0 .8 1.1 1",
        "Maul|Great hammer|Громовой молот|h|36|24|w T 0 L .9 .9 0,.8 0,26 l L 1 1 0,3 0,11 s T 3 P -6.6,24.9 6.6,24.9 6.6,33.1 -6.6,33.1 g T 3.5 M P 5.4,24 7.4,24 7.4,34 5.4,34 N h T 3.4 P -1.5,24 1.5,24 1.5,34 -1.5,34 j T 3.6 O 0 29 1.2 1.6 g T 1.5 P -1.5,22.6 1.5,22.6 1.5,24.2 -1.5,24.2 T 0 O 0 1.1 1.5 1.3",
        "Flail|Flail|Боевой цеп|h|24|14|w T 0 L .8 .8 0,.6 0,18 l L .9 .9 0,2.4 0,8 h T 1.2 P -1.2,16.6 1.2,16.6 1.2,19.2 -1.2,19.2 q T .6 L .5 .5 0,19 1.4,21.6 3.6,22 5.2,20 5.6,16.6 s T .6 @ 5.6 12.6 100 0 R 8 P -.7,2.4 0,5 .7,2.4 @ 0 0 100 0 b T 0 O 5.6 12.6 3 3 s T 4.4 O 5.6 12.6 .6 .6",
        "Club|Studded club, kanabo|Шипастая дубина канабо|h|32|9|v T 0 L 1.3 2.8 0,9 0,29.4 l L .9 .9 0,1.6 0,8 g T 0 O 0 1 1.3 1.1 T 1.5 P -1.5,7.9 1.5,7.9 1.5,9.1 -1.5,9.1 h T 2.4 O -1 14.5 .6 .6 O 1 17.5 .6 .6 O -1 20.5 .6 .6 T 3 O 1.6 20.5 .6 .6 O 0 23.5 .6 .6 O -2 26.5 .6 .6 O 2 26.5 .6 .6 T 3.4 O 0 29.5 .6 .6 T .6 O -3 23.5 .7 .6 O 3 23.5 .7 .6 O -3.4 29.5 .7 .6 O 3.4 29.5 .7 .6",
        "Spear|Spear|Копьё|p|56|42|w T 0 L .8 .8 0,.4 0,46 T .5 Z 3 s P -.6,45.6 -2.4,49 -1.8,52 -.4,57 .4,57 1.8,52 2.4,49 .6,45.6 Z 0 f L .4 .4 0,47 0,53 h T 1 P -1,42.9 1,42.9 .9,47 -.9,47 k T 1.1 P -1.1,39.9 1.1,39.9 1.1,42.1 -1.1,42.1 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Partisan|Partisan|Протазан|p|58|40|w T 0 L .8 .8 0,.4 0,44 T .5 Z 3 s P -2.6,45 -2,51 -.4,58 .4,58 2,51 2.6,45 M P 1.6,44.6 3.4,45.4 5.6,49.4 5.4,45.6 3.8,43.2 1.4,42.8 Z 0 N g O 0 47 1 1.6 h T 1.1 P -1.1,40.9 1.1,40.9 1.1,45 -1.1,45 k T 1.3 P -1.4,36.9 1.4,36.9 1.2,41 -1.2,41 g T 1.4 P -1.4,39.9 1.4,39.9 1.4,41.1 -1.4,41.1 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Halberd|Halberd|Алебарда|p|59|38|w T 0 L .8 .8 0,.4 0,42 T .5 Z 1 s P 1,42.4 1,47.6 3.4,47.8 6.4,51 7.4,45.4 6.6,39 3.4,42 Z 0 S -1,47.4 -1,43 -3.4,43.6 -7,39.6 -5.6,45 -3,47.6 Z 3 P -1.1,48 -1,51.6 -.4,59 .4,59 1,51.6 1.1,48 Z 0 f O 3.6 44.8 .6 .6 h T 1.1 P -1.1,38.9 1.1,38.9 1.1,49 -1.1,49 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Glaive|Glaive|Глефа|p|59|40|w T 0 L .8 .8 0,.4 0,44 T .5 Z 1 s P -1.1,43 -1.4,50 -1.8,54.6 .6,59 2.4,54 2.8,48 1.2,43 Z 0 P -1.2,46 -4,49.6 -1.3,48.6 f L .4 .4 -.4,45 -.4,54 h T 1.1 P -1.1,40.9 1.1,40.9 1.1,45 -1.1,45 k T 1.3 P -1.4,36.9 1.4,36.9 1.1,41 -1.1,41 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Naginata|Naginata|Нагината|p|58|41|v T 0 L .8 .8 0,.4 0,43 T .5 Z 1 s P -1.2,43 -1.4,48 -2.6,53 -4.6,58 -1.6,55 .8,50 1.6,46 1.4,43 Z 0 g T 1.6 P -2.2,41.9 2.2,41.9 2.2,43.1 -2.2,43.1 k T 1 P -1,34.9 1,34.9 1,42 -1,42 g T 1.1 P -1.1,33.9 1.1,33.9 1.1,35.1 -1.1,35.1 P -1.1,23.9 1.1,23.9 1.1,25.1 -1.1,25.1 P -1.1,12.9 1.1,12.9 1.1,14.1 -1.1,14.1 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Trident|Trident|Трезубец|p|57|40|w T 0 L .8 .8 0,.4 0,43 s T .7 L .7 .7 0,42 0,52 M L .7 .6 0,44.4 2.4,44.6 4,46.6 4,51 Z 3 P 2.8,50.4 4,56 5.2,50.4 Z 0 N Z 3 P -1.4,51 -.3,58 .3,58 1.4,51 Z 0 g T 1.2 P -1.3,41.9 1.3,41.9 1.3,44.1 -1.3,44.1 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Poleaxe|Poleaxe|Полэкс|p|50|33|w T 0 L .8 .8 0,.4 0,38 h T 1 P -1,28 1,28 1,38 -1,38 T .5 Z 1 s P .8,36.8 .8,41 3.4,41.4 5.6,43.8 6.4,39 5.6,34 3.4,36.6 Z 0 T 1.6 P -1,37 -4.6,36.6 -4.6,41.4 -1,41 T .6 Z 3 P -1.1,42 -.3,50 .3,50 1.1,42 Z 0 h T 1.4 P -1.4,36 1.4,36 1.4,42.2 -1.4,42.2 g T 2 P -2.2,25.9 2.2,25.9 2.2,27.1 -2.2,27.1 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Bardiche|Bardiche|Бердыш|p|50|27|w T 0 L .8 .8 0,.4 0,45 T .6 Z 1 s P 1.4,28 1,31.6 2.4,33 2.6,41.4 .8,42.4 .8,45 2.6,46 1.8,50 5,47 6.4,41 5.8,34 3.8,29.6 Z 0 f L .4 .4 4,33 4.4,38 4,43 h T 1.3 P -1.2,30.9 1.6,30.9 1.6,33.1 -1.2,33.1 P -1.2,41.9 1.6,41.9 1.6,45.1 -1.2,45.1 l T 1 P -1,14.9 1,14.9 1,20.1 -1,20.1 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Bill|Bill hook|Гизарма|p|58|40|w T 0 L .8 .8 0,.4 0,43 T .5 s P -1.1,42 -1.2,50 -.4,58 .4,58 1,51.4 3,51.4 5,53 6.6,50.4 4.8,47.4 4.4,49.4 2.4,48.6 1.2,42 P -1,45 -4.8,46.6 -1.1,47.6 f L .4 .4 0,44 0,51 h T 1.1 P -1.1,40.9 1.1,40.9 1.1,44 -1.1,44 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Ranseur|Corseque|Корсека|p|60|40|w T 0 L .8 .8 0,.4 0,43 T .5 Z 3 s P -1.4,44 -.4,60 .4,60 1.4,44 Z 0 M P .8,43 3.2,43.8 6,47 7,52 4.4,48.8 1.4,47 N f L .4 .4 0,46 0,54 h T 1.1 P -1.1,40.9 1.1,40.9 1.1,45 -1.1,45 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1",
        "Scythe|Reaper's scythe|Коса смерти|p|54|36|w T 0 L .9 .9 1,.4 -.6,16 .8,34 0,50 L .7 .7 0,20 -3.4,21.4 L .7 .7 .8,33 -2.8,34.4 T .6 s P -.6,53.6 6,53.2 12,50.2 17,44 19.4,37 14.4,43 9,46.6 4,48.2 -.6,48.4 e L .5 .5 1,48.4 5,48 9.4,46.2 14.4,42.4 18.4,38 h T 1.3 P -1.5,47.9 1.7,47.9 1.7,54 -1.5,54",
        "Lance|Tournament lance|Турнирное копьё|p|64|14|i T 0 L 1.9 .8 0,14 0,60 L 1.7 1.4 0,.8 0,5.6 w L 1 1 0,5 0,11 s T 3.6 P -4,10.9 4,10.9 1.8,14.6 -1.8,14.6 g T 4 P -4.4,9.9 4.4,9.9 4.4,11.1 -4.4,11.1 s T 1.1 P -1.1,59 1.1,59 .4,64 -.4,64",
        "Staff|Wizard's staff|Посох мага|p|54|36|w T 0 L 1 .9 .8,.4 -.6,14 .6,28 0,40 M L .9 .6 0,40 2.8,42.6 3.4,46.6 1.8,51 .2,52.4 N L .8 .5 3,44 5.2,46.6 4.8,49.6 g T 1.3 P -1.4,38.9 1.4,38.9 1.4,40.1 -1.4,40.1 P -1.4,34.9 1.4,34.9 1.4,36.1 -1.4,36.1 j T 1.7 P -1.5,45.8 -.3,42.4 .3,42.4 1.5,45.8 1.5,48 .3,51.4 -.3,51.4 -1.5,48",
        "Longbow|Longbow|Длинный лук|r|50|25|w T .8 L .5 .9 -2,1 1,8 3,17 3.4,25 L .9 .5 3.4,25 3,33 1,42 -2,49 r T .5 L .3 .3 -2,1.4 -2,48.6 l T 1 L 1 1 3.4,22.4 3.4,27.6 o T .8 O -2 1 .8 1 O -2 49 .8 1",
        "Recurve|Recurve bow|Составной лук|r|38|19|w T .8 L .5 .8 1.8,.6 -.6,1.4 -1.8,4 -.4,9 2.6,14 3.4,19 L .8 .5 3.4,19 2.6,24 -.4,29 -1.8,34 -.6,36.6 1.8,37.4 r T .5 L .3 .3 -2,4 -2,34 k T 1 L .9 .9 -.4,9 1.4,12 L .9 .9 -.4,29 1.4,26 l L 1.1 1.1 3.4,16.6 3.4,21.4 o T .8 O 2 .7 .9 .8 O 2 37.3 .9 .8",
        "Crossbow|Crossbow|Арбалет|r|32|19|w T 1.2 P -1.4,0 1.4,0 1.1,10 1.1,28 -1.1,28 -1.1,10 v T 1.4 P -2,0 2,0 1.6,4 -1.6,4 h T .9 M L 1 .6 0,26 5,25.2 9.4,23 12,20 N r T .5 M L .3 .3 12,20.4 0,16.4 N l T 1.4 P -1.6,24.6 1.6,24.6 1.6,27.4 -1.6,27.4 h T .7 L .5 .5 -1.7,28 -1.7,31.4 1.7,31.4 1.7,28 g T 1.5 O 0 15.6 1.1 1.1 o T 1.5 L .3 .3 0,17 0,27 s T 1.5 P -.7,27.4 0,30 .7,27.4",
        "Musket|Musket with a bayonet|Мушкет со штыком|g|58|24|w T 1 P -4.6,0 1.2,0 1.2,12 1,44 -1,44 -1,17 -1.8,11 -4.6,2.6 h T .8 L .7 .7 .4,13 .4,48 g T 1.2 P -1.2,21.9 1.4,21.9 1.4,23.1 -1.2,23.1 P -1.2,31.9 1.4,31.9 1.4,33.1 -1.2,33.1 P -1.2,41.9 1.4,41.9 1.4,43.1 -1.2,43.1 h T 1.6 P -.4,12.9 1.6,12.9 1.6,17.1 -.4,17.1 T .8 P 1.4,13.4 3.2,15.4 1.4,16.4 g T .5 L .4 .4 -1.6,11.4 -3.4,13 -3,15.4 -1,16.4 g T 1.2 P -4.8,0 1.4,0 1.4,1.1 -4.8,1.1 s T .5 P .2,47 1.4,47 1.2,55 .8,58 .2,55",
        "Blunderbuss|Blunderbuss|Мушкетон|g|29|14|w T 1.1 P -4.4,0 1.2,0 1.2,10 1,18 -1.2,18 -1.8,9.6 -4.4,2.6 g T 0 L 1.1 1.3 .2,11 .2,22 L 1.3 2.8 .2,22 .2,27.6 h T 2.2 P -1.4,27.4 1.8,27.4 1.8,29 -1.4,29 h T 1.7 P -.4,10.9 1.7,10.9 1.7,15.1 -.4,15.1 T .9 P 1.6,11.4 3.4,13.4 1.6,14.4 g T .5 L .4 .4 -1.6,9.4 -3.4,11 -3,13.4 -1,14.4 T 1.3 P -4.6,0 1.4,0 1.4,1.1 -4.6,1.1",
        "Pistol|Flintlock pistol|Кремнёвый пистолет|g|18|8|w T 1 P -.9,6 1.2,6 1,14 -.8,14 S -4,.6 -2.2,1.2 -.6,4 1.2,7.6 -.8,8 -2.4,5 h T .8 L .7 .7 .4,7 .4,17.6 g T 1 O -3.4 1 1.3 1.2 P -1.1,12.9 1.4,12.9 1.4,14.1 -1.1,14.1 h T 1.5 P -.2,6.9 1.6,6.9 1.6,10.1 -.2,10.1 T .8 P 1.4,7.4 3.2,9 1.4,10 g T .5 L .4 .4 -1,5.6 -2.8,7.4 -2.2,9.4 -.8,10",
        "Pennon|Lance with a pennon|Копьё с флажком|p|62|40|w T 0 L .8 .8 0,.4 0,54 k T .5 P .6,54 14,52.6 9,49 .6,49 c P .6,49 9,49 14,45.4 .6,44 g T .6 P .6,53.4 1.6,53.4 1.6,44.4 .6,44.4 T 1.1 P -1.1,54 1.1,54 1.1,55.1 -1.1,55.1 T .5 Z 3 s P -1.9,56.6 -.3,62 .3,62 1.9,56.6 .7,55 -.7,55 Z 0 h T .8 P -.8,0 .8,0 .8,2.1 -.8,2.1" };
    // side arms, long arms, helmets, shields, division, charge, colours, metal, wood of every era
    static readonly string[] EraSets = {
        "Sword BattleAxe Longsword Mace Falchion WarHammer Greatsword Flail|Halberd Spear Poleaxe Glaive Partisan Bill|GreatHelm Bascinet Sallet Armet Barbute KettleHat|Heater|Plain|Lion|RedGold|Gold|Oak",
        "VikingSword BeardedAxe Dagger DoubleAxe VikingSword BattleAxe|Spear DoubleAxe Partisan BeardedAxe|Spectacle Horned Nasal Winged|Round|Swirl|None|RedWhite|Iron|Pine",
        "Gladius Dagger Gladius Falchion|Spear Trident Pennon Partisan|Galea Gladiator Galea|Scutum|Wings|None|RedGold|Gold|Oak",
        "Gladius Falchion Khopesh Dagger|Spear Trident Spear Partisan|Corinthian Galea Corinthian|Aspis|Plain|Owl|BronzeRed|Bronze|Oak",
        "Katana Katana Club Katana Dagger|Naginata Spear Trident Glaive|Kabuto Jingasa Kabuto|Round|Plain|Tomoe|RedBlack|Gold|Black",
        "Scimitar Sabre Mace Khopesh BattleAxe Dagger|Spear Glaive Ranseur Trident|Turban Nasal Turban|Round|Rings|Moon|GreenGold|Gold|Mahogany",
        "Rapier Greatsword Dagger Flamberge Sabre Claymore|Partisan Halberd Ranseur Bill Bardiche|Morion Armet Frogmouth Morion|Oval|Quarterly|Eagle|BlackGold|Gold|Mahogany",
        "Cutlass Pistol Sabre Blunderbuss Rapier BattleAxe|Musket Trident Spear Bill|Tricorne KettleHat Tricorne|Buckler|Plain|Skull|BlackWhite|Gold|Oak",
        "ElvenBlade Dagger ElvenBlade RuneSword|Glaive Staff Spear Longbow|Elven Winged Elven|Leaf|Plain|Oakleaf|GreenGold|Silver|Pine",
        "DoubleAxe Maul WarHammer BattleAxe Mace|Poleaxe Halberd Bardiche Spear|Dwarven Horned Dwarven|Hexagon|Bordered|Hammers|BlueGold|Gold|Oak",
        "DarkSword Morningstar Flail Club DarkSword|Scythe Ranseur Bardiche Trident|Dark Horned Dark|Spiked|Plain|Dragon|BlackRed|Iron|Mahogany" };
    static readonly string[] Helmets = {
        "Auto|By the time|По эпохе", "None|None|Без шлема", "GreatHelm|Great helm|Топхельм", "Bascinet|Hounskull bascinet|Бацинет с «пёсьей мордой»", "Sallet|Sallet|Салад", "Barbute|Barbute|Барбют", "Armet|Armet with a plume|Армет с плюмажем", "Frogmouth|Frog-mouth jousting helm|Турнирный «жабья голова»", "KettleHat|Kettle hat|Шапель", "Crowned|Royal helmet with a crown|Королевский шлем с короной",
        "Nasal|Norman helmet|Норманнский шлем", "Spectacle|Viking spectacle helmet|Шлем викинга с очками", "Horned|Horned helmet|Рогатый шлем", "Winged|Winged helmet|Крылатый шлем", "Corinthian|Corinthian helmet|Коринфский шлем", "Galea|Centurion's galea|Галея центуриона", "Gladiator|Gladiator's helmet|Шлем гладиатора",
        "Kabuto|Kabuto|Кабуто", "Jingasa|Jingasa hat|Дзингаса", "Turban|Turban helmet|Восточный шишак", "Morion|Morion|Морион", "Tricorne|Pirate tricorne|Пиратская треуголка", "Elven|Elven helm|Эльфийский шлем", "Dwarven|Dwarven helm with a beard|Гномий шлем с бородой", "Dark|Dark lord's helm|Шлем тёмного властелина" };
    static readonly string[] Shields = { "Auto|By the time|По эпохе", "None|None|Без щита", "Heater|Heater|Треугольный рыцарский", "Kite|Kite|Каплевидный", "Bouche|Jousting, with a notch|Турнирный с вырезом", "Round|Round|Круглый", "Buckler|Buckler|Баклер", "Targe|Studded targe|Тарч с гвоздями", "Scutum|Roman scutum|Римский скутум", "Aspis|Greek aspis|Греческий аспис", "Oval|Oval|Овальный", "Pavise|Pavise|Павеза", "Leaf|Elven leaf|Эльфийский лист", "Hexagon|Dwarven, six corners|Гномий шестиугольный", "Spiked|With spikes|С шипами" };
    static readonly string[] Patterns = { "Auto|By the time|По эпохе", "Plain|Plain|Гладкий", "Halves|Two halves|Пополам", "Quarterly|Quarters|Четверти", "Bend|Bend|Перевязь", "Cross|Cross|Крест", "Saltire|Saltire|Косой крест", "Chevron|Chevron|Стропило", "Stripes|Stripes|Полосы", "Chequy|Chequers|Шахматы", "Swirl|Viking swirl|Вихрь викингов", "Rays|Rays|Лучи", "Wings|Wings and lightning|Крылья и молнии", "Rings|Rings|Кольца", "Bordered|Border|Кайма" };
    static readonly string[] Colours = { "Auto|By the time|По эпохе", "RedGold|Red and gold|Красный с золотом", "BlueGold|Blue and gold|Синий с золотом", "GreenGold|Green and gold|Зелёный с золотом", "BlackGold|Black and gold|Чёрный с золотом", "VioletGold|Violet and gold|Фиолетовый с золотом", "RedWhite|Red and white|Красный с белым", "BlueWhite|Blue and white|Синий с белым", "GreenWhite|Green and white|Зелёный с белым", "BlackWhite|Black and white|Чёрный с белым", "YellowBlack|Yellow and black|Жёлтый с чёрным", "RedBlack|Red and black|Красный с чёрным", "BlackRed|Black and red|Чёрный с красным", "BronzeRed|Bronze and red|Бронза с красным", "WhiteRed|White and red|Белый с красным" };
    static readonly int[] ColoursRgb = { 0xa62c2c, 0xe0b04a, 0x2f5597, 0xe0b04a, 0x37703f, 0xe0b04a, 0x33333a, 0xe0b04a, 0x67417f, 0xe0b04a, 0xa62c2c, 0xefe9dc, 0x2f5597, 0xefe9dc, 0x37703f, 0xefe9dc, 0x33333a, 0xefe9dc, 0xe0b13a, 0x2d2d33, 0xa62c2c, 0x2d2d33, 0x33333a, 0xb23030, 0xb98a48, 0xa3352c, 0xefe9dc, 0xa62c2c };
    static readonly string[] Trims = { "Auto|By the time|По эпохе", "Gold|Gold|Золото", "Bronze|Bronze|Бронза", "Silver|Silver|Серебро", "Iron|Dark iron|Тёмное железо", "Copper|Copper|Медь", "Steel|Steel|Сталь" };
    static readonly int[] TrimRgb = { 0xdba941, 0xa9783e, 0xc9ced6, 0x55565e, 0xb8704a, 0x9ba2ab };
    static readonly string[] Blades = { "Steel|Steel|Сталь", "Bronze|Bronze|Бронза", "Dark|Blackened|Воронёная сталь", "Gold|Gold|Золото", "Rusty|Old and rusty|Старое и ржавое", "Runes|Glowing runes|Светящиеся руны", "Fire|Fire|Огонь", "Ice|Ice|Лёд", "Poison|Poison|Яд", "Storm|Lightning|Молнии", "Shadow|Shadow|Тень", "Crystal|Crystal|Хрусталь" };
    static readonly int[] BladeRgb = { 0xa9b1ba, 0xb58a4e, 0x54575f, 0xdcae45, 0x8f8a84, 0xa9b1ba, 0xd8702c, 0xa8d4e6, 0x6f8f5a, 0x8fa0c4, 0x4b4358, 0xb9a6dc };
    static readonly int[] GlowRgb = { 0, 0, 0, 0, 0, 0x4fd2ff, 0xffc63a, 0xe9fbff, 0x9dff4a, 0xfff27a, 0xa65cff, 0xffffff };
    static readonly string[] Woods = { "Auto|By the time|По эпохе", "Oak|Oak|Дуб", "Pine|Pine|Сосна", "Mahogany|Mahogany|Красное дерево", "Black|Black|Чёрное дерево", "White|White|Белое" };
    static readonly int[] WoodRgb = { 0x7d5a3a, 0xb98d55, 0x75402c, 0x3a3132, 0xd9d2c4 };
    static readonly string[] Boards = { "Auto|As usual|Как обычно", "None|None|Без доски", "Planks|Planks in a frame|Доски в раме", "Rails|Two rails|Две рейки", "Cloth|Hanging cloth|Полотнище", "Stone|Stone slab|Каменная плита", "Plaque|Carved plaque|Резной щиток" };
    static readonly string[] Beasts = { "Stag|Stag|Олень", "Moose|Moose|Лось", "Ram|Ram|Баран", "Bull|Bull|Бык", "Boar|Boar|Кабан", "Bear|Bear|Медведь", "Wolf|Wolf|Волк", "Lion|Lion|Лев", "Dragon|Dragon|Дракон", "Unicorn|Unicorn|Единорог", "Skull|Skull with antlers|Череп с рогами", "Antlers|Antlers only|Только рога", "Fish|Pike|Щука" };
    static readonly int[] Usual = { 200, 200, 200, 150, 200, 200, 200, 150, 200, 150, 150, 150, 300, 250, 170, 200, 180, 200, 200, 200, 200, 250, 200 };
    static readonly int[] Many = { 5, 4, 6, 6, 8, 7, 5, 4, 2, 12, 7, 6, 3, 6, 1, 2, 3, 5, 1, 1, 1, 1, 1 };

    static string[] Choice(string first, string[] from, int part = 2) { var r = new string[from.Length + 1]; r[0] = first; for (int i = 0; i < from.Length; i++) { var q = from[i].Split('|'); r[i + 1] = q[0] + "|" + q[1] + "|" + q[2]; } return r; }
    static int Id(string[] list, string name) { for (int i = 0; i < list.Length; i++) if (list[i].Length > name.Length && list[i][name.Length] == '|' && list[i].StartsWith(name, StringComparison.Ordinal)) return i; return 0; }

    public ShapeParameter[] Parameters => new[] {
        Menu("kind", "What", "Что", Kinds), Slider("size", "Size, % (100: as in life, fine work from 160)", "Размер, % (100: как в жизни, тонкая работа от 160)", 100, 30, 500), Slider("count", "Number (0: as usual)", "Количество (0: как обычно)", 0, 0, 24), Menu("era", "Time and people", "Эпоха и народ", Eras),
        Menu("weapon", "Weapon", "Оружие", Choice("Auto|Different ones by the time|Разное, по эпохе", Weapons)), Menu("helmet", "Helmet", "Шлем", Helmets), Menu("shield", "Shield", "Щит", Shields), Menu("pattern", "Division of the shield", "Деление щита", Patterns), Menu("charge", "Coat of arms", "Герб", Choice("Auto|By the time|По эпохе", Figures)), Menu("colours", "Colours of cloth and shields", "Цвета ткани и щитов", Colours),
        Menu("blades", "Blades and armour", "Клинки и латы", Blades), Menu("trim", "Fittings", "Отделка", Trims), Menu("wood", "Wood", "Дерево", Woods), Menu("board", "Behind it", "Основа", Boards), Menu("beast", "Hunting trophy", "Охотничий трофей", Beasts), Check("things", "Small things around", "Мелочи вокруг", true), Slider("seed", "Random seed", "Случайное число", 1, 1, 9999) };

    public GeneratedShape Generate(Dictionary<string, object> p) => new Smith(new Args(p, Parameters)).Build();

    // One unit is 1/32 of a block in life size, so 200 % makes it one voxel. The front looks to -z, +x is on the left of the viewer; x = 0 is the middle of a voxel, so both halves are alike.
    sealed class Smith
    {
        readonly Args a; Pen g = new Pen(); readonly int kind, seed, era, count, blades, board; readonly double u; readonly bool things;
        readonly byte[] W, D; readonly byte st, st1, st2, st3, glow, glow1, gd, gd1, gd2, iron, iron1, lea, lea1, c0, c1, c2, s0, s1, s2, black, white, bone, bone1, rust, rust1, stone, stone1, stone2, straw, straw1, straw2, leaf, leaf1, soil, flame, wax, gem, cord, fig0, fig1, fig2;
        readonly byte lacquer; readonly string[] set; readonly int[] side, poles; static readonly Dictionary<int, Sketch> drawn = new Dictionary<int, Sketch>();

        public Smith(Args a, int other = -1, Pen pen = null)
        {
            if (pen != null) g = pen; this.a = a; kind = a["kind"]; seed = a["seed"]; u = (a["size"] > 0 ? Max(40, a["size"]) : Usual[kind]) / 200.0; things = a.On("things"); count = a["count"] > 0 ? a["count"] : Many[kind]; board = a["board"]; blades = a["blades"];
            era = other >= 0 ? other : a["era"] > 0 ? a["era"] - 1 : kind == 15 ? 4 : 0; set = EraSets[era].Split('|'); int[] Ids(string s) => Array.ConvertAll(s.Split(' '), n => Id(Weapons, n)); side = Ids(set[0]); poles = Ids(set[1]);
            int col = a["colours"] > 0 ? a["colours"] - 1 : Id(Colours, set[6]) - 1, tr = TrimRgb[a["trim"] > 0 ? a["trim"] - 1 : Id(Trims, set[7]) - 1], w = WoodRgb[a["wood"] > 0 ? a["wood"] - 1 : Id(Woods, set[8]) - 1], b = BladeRgb[blades]; if (blades == 0 && era == 3) b = BladeRgb[1]; if (blades == 0 && era == 10) b = BladeRgb[2];
            W = g.Wood(w); D = g.Wood(Tint(w, w == WoodRgb[4] ? 0.84 : 0.72)); lacquer = w == WoodRgb[3] ? D[0] : (byte)0; st = g.C(b); st1 = g.C(blades == 4 ? 0xb0aaa2 : Tint(b, b == BladeRgb[2] ? 1.65 : 1.24)); st2 = g.C(Tint(b, 0.74)); st3 = g.C(Tint(b, 0.52)); glow = g.C(GlowRgb[blades] != 0 ? GlowRgb[blades] : 0x57c7ea); glow1 = g.C(Tint(GlowRgb[blades] != 0 ? GlowRgb[blades] : 0x57c7ea, 0.72));
            gd = g.C(tr); gd1 = g.C(Tint(tr, 1.24)); gd2 = g.C(Tint(tr, 0.7)); iron = g.C(0x45474f); iron1 = g.C(0x676a74); lea = g.C(0x5d3b28); lea1 = g.C(0x7b5236); int m = ColoursRgb[col * 2], s = ColoursRgb[col * 2 + 1]; c0 = g.C(m); c1 = g.C(Tint(m, 1.24)); c2 = g.C(Tint(m, 0.72)); s0 = g.C(s); s1 = g.C(Tint(s, 1.14)); s2 = g.C(Tint(s, 0.78));
            black = g.C(0x222226); white = g.C(0xf1ede3); bone = g.C(0xe3d8bd); bone1 = g.C(0xbfb294); rust = g.C(0x8a4f2f); rust1 = g.C(0xa8683c); stone = g.C(0x8d8c88); stone1 = g.C(0xa5a39d); stone2 = g.C(0x6f6e6c); straw = g.C(0xd7b65c); straw1 = g.C(0xe8cd7c); straw2 = g.C(0xb18f3e); leaf = g.C(0x4f7f3f); leaf1 = g.C(0x6b9c50); soil = g.C(0x5b4331); flame = g.C(0xffc241); wax = g.C(0xf3e9cf); gem = g.C(era == 4 ? 0x3f9e6b : era == 9 ? 0x4fb5e6 : era == 10 ? 0xff3b2e : 0xc93545); cord = g.C(0xcdbb92);
            // the figure on a shield stands out against its field
            int f = Lum(m) > 0.62 && Lum(s) > 0.62 ? 0x2d2d33 : s; if (a["pattern"] > 1 || a["pattern"] == 0 && set[4] != "Plain" && set[4] != "Bordered") f = Lum(m) + Lum(s) > 1.1 ? 0x26262c : Lum(s) > 0.6 ? 0x26262c : 0xf1ede3; fig0 = g.C(f); fig1 = g.C(Lum(f) > 0.4 ? Tint(f, 0.55) : Tint(f, 2.2)); fig2 = g.C(f == s && tr != s ? tr : Tint(f, Lum(f) > 0.4 ? 0.8 : 1.8));
        }
        static double Lum(int c) => ((c >> 16) * 0.3 + (c >> 8 & 255) * 0.59 + (c & 255) * 0.11) / 255;
        static int I(double v) => (int)(v >= 0 ? Ceiling(v - 0.5) : Floor(v + 0.5));
        static int Mod(int v, int m) => (v % m + m) % m;
        static double Frac(double v) => v - Floor(v);
        static double Mix(double p, double q, double t) => p + (q - p) * t;
        double Px => 1 / u;                                                         // one voxel in units
        double Any(int i, int j) => Hash(i, j, seed);
        double Low(double v) => Floor(v * u + 0.5) / u;                             // the edge between two voxels; along x this is the middle of one
        double Mid(double v) => (Floor(v * u) + 0.5) / u;                           // the middle of a voxel; along x this is an edge
        int X(double v) => v >= 0 ? (int)Floor(v * u + 1e-7) + 1 : -(int)Floor(-v * u + 1e-7);
        void Bx(double x0, double y0, double z0, double x1, double y1, double z1, byte c)
        {
            int ax = X(x0), bx = X(x1), ay = I(y0 * u), by = I(y1 * u), az = I(z0 * u), bz = I(z1 * u); if (bx <= ax) { int m = I((x0 + x1) / 2 * u); ax = m; bx = m + 1; } if (by <= ay) { ay = (int)Floor((y0 + y1) / 2 * u); by = ay + 1; } if (bz <= az) { az = (int)Floor((z0 + z1) / 2 * u); bz = az + 1; }
            g.Box(ax, ay, az, bx, by, bz, c);
        }
        void F(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => g.Fill(x0 * u + 0.5, y0 * u, z0 * u, x1 * u + 0.5, y1 * u, z1 * u, (x, y, z) => f((x - 0.5) / u, y / u, z / u));
        void R(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool flat = false) => Rod(g, x0 * u + 0.5, y0 * u, z0 * u, x1 * u + 0.5, y1 * u, z1 * u, Max(0.6, r0 * u), Max(0.6, r1 * u), c, flat);
        void O(double x, double y, double z, double r, byte c, double ry = 0, double rz = 0) => Ball(g, x * u + 0.5, y * u, z * u, Max(0.8, r * u), Max(0.8, (ry > 0 ? ry : r) * u), Max(0.8, (rz > 0 ? rz : r) * u), c);
        void L(double x, double y, double z, double[] prof, byte c, double hollow = 0, Func<double, double, byte> paint = null) { var q = (double[])prof.Clone(); for (int i = 0; i < q.Length; i++) q[i] = i % 2 == 1 ? q[i] <= 0 ? 0 : Max(0.7, q[i] * u) : (q[i] + y) * u; Lathe(g, x * u + 0.5, z * u, q, c, hollow <= 0 ? 0 : Max(1, hollow * u), paint == null ? null : (yy, t) => paint(yy / u - y, t)); }
        void Turn(double x, double y, double z, int turn, Action draw, bool flip = false) { var was = g; g = was.At(I(x * u), I(y * u), I(z * u), turn, flip); draw(); g = was; }

        // ---- weapons ----
        static string Row(int k, int part) => Weapons[k].Split('|')[part];
        static double Num(int k, int part) => double.Parse(Row(k, part), System.Globalization.CultureInfo.InvariantCulture);
        static double Long(int k) => Num(k, 4);
        static double Hold(int k) => Num(k, 5);                                    // where a peg of a rack carries it
        static char Class(int k) => Row(k, 3)[0];                                  // b blade, h head on a haft, p long, r shoots, g gun
        static Sketch Draw(int k) { lock (drawn) { if (!drawn.TryGetValue(k, out var s)) drawn[k] = s = new Sketch(Row(k, 6)); return s; } }
        /// <summary>The i-th weapon: the chosen one or the next of its time.</summary>
        int Pick(int i, bool far = false) { if (a["weapon"] > 0) return a["weapon"] - 1; var q = far ? poles : side; return q[Mod(i + (seed - 1) * 3, q.Length)]; }
        /// <summary>A weapon whose place "at" on its length is at (x, y, z); it points along (ax, ay, az), its flat side looks to n.</summary>
        void Arm(int k, double x, double y, double z, double ax, double ay, double az, double at, double nx = 0, double ny = 0, double nz = -1, bool flip = false, double s = 1)
        {
            var w = Draw(k); double l = Sqrt(ax * ax + ay * ay + az * az); ax /= l; ay /= l; az /= l; double dot = nx * ax + ny * ay + nz * az; nx -= dot * ax; ny -= dot * ay; nz -= dot * az; l = Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-6) { nx = 1; l = 1; } nx /= l; ny /= l; nz /= l;
            double qx = ay * nz - az * ny, qy = az * nx - ax * nz, qz = ax * ny - ay * nx; if (flip) { qx = -qx; qy = -qy; qz = -qz; }
            bool One(double p, double q, double r) => Max(Abs(p), Max(Abs(q), Abs(r))) > 0.99999; bool level = One(ax, ay, az) && One(nx, ny, nz), flat = Abs(nz) > 0.99999;
            if (Abs(ax) < 0.5 || !level) x = Low(x); if (level && Abs(ay) < 0.5) y = Mid(y); else y = Low(y); if (level && Abs(az) < 0.5 || flat) z = Mid(z);
            double px = Px / s, thin = level ? 0.51 * px : 0.72 * px, rim = Max(0.75, px * 1.02), slim = flat || level ? 0.51 * px : 0.72 * px, lo = w.Lo - thin, hi = w.Hi + thin, b0 = w.Low - thin, b1 = w.Top + thin, deep = Max(w.Deep, slim);
            double x0 = 1e9, y0 = 1e9, z0 = 1e9, x1 = -1e9, y1 = -1e9, z1 = -1e9; foreach (double p in new[] { b0 - at, b1 - at }) foreach (double q in new[] { lo, hi }) foreach (double d in new[] { -deep, deep }) { double cx = x + (p * ax + q * qx + d * nx) * s, cy = y + (p * ay + q * qy + d * ny) * s, cz = z + (p * az + q * qz + d * nz) * s; x0 = Min(x0, cx); x1 = Max(x1, cx); y0 = Min(y0, cy); y1 = Max(y1, cy); z0 = Min(z0, cz); z1 = Max(z1, cz); }
            double wasX = double.NaN, wasY = 0, half = 0; char ink = 'x'; bool sharp = false; double seenQ = 0, seenP = 0;
            F(x0, y0, z0, x1, y1, z1, (px0, py0, pz0) =>
            {
                double rx = px0 - x, ry = py0 - y, rz = pz0 - z, d = (rx * nx + ry * ny + rz * nz) / s; if (Abs(d) > deep) return 0;
                if (!flat || px0 != wasX || py0 != wasY) { seenP = (rx * ax + ry * ay + rz * az) / s + at; seenQ = (rx * qx + ry * qy + rz * qz) / s; ink = seenP < b0 || seenP > b1 || seenQ < lo || seenQ > hi ? 'x' : w.At(seenQ, seenP, thin, rim, level, out half, out sharp); wasX = px0; wasY = py0; }
                return ink == 'x' || Abs(d) > Max(half, slim) ? 0 : Ink(ink, sharp, seenQ, seenP, k);
            });
        }
        byte Ink(char c, bool sharp, double q, double p, int k)
        {
            switch (c)
            {
                case 's': case 'f': case 'p': case 'e':
                    if (blades == 4) { double v = Noise(q * 0.42 + k * 7 + 30, p * 0.30, seed); return v > 0.62 ? rust : v > 0.50 ? rust1 : c == 'f' ? st3 : sharp ? st1 : st; }
                    if (sharp || c == 'e') return blades == 6 || blades == 8 || blades == 9 || blades == 10 ? glow : st1; if (c == 'p') return (Mod((int)Floor(p * 0.8 + Abs(q) * 0.8), 2) == 0) ? st2 : st;
                    if (c == 'f') return blades > 4 ? blades == 5 && Mod((int)Floor(p * 0.62), 4) == 3 ? st2 : glow : st2; return st;
                case 'n': return Mod((int)Floor(p * 0.62), 4) == 3 ? st2 : glow;
                case 'g': return gd; case 'h': return iron1; case 'b': return iron; case 'j': return blades > 4 ? glow : gem; case 'o': return bone; case 'r': return cord; case 'w': return W[0]; case 'v': return D[0] == lacquer ? g.C(0x74302c) : D[0];
                case 'l': return Mod((int)Floor(p * 0.66), 2) == 0 ? lea : lea1; case 'd': return Mod((int)Floor(p * 0.5), 2) == 0 ? c2 : bone;
                case 'k': return c0; case 'c': return s0; case 'i': return Mod((int)Floor((p + q * 0.6) * 0.22), 2) == 0 ? c0 : s0; case 'q': return Mod((int)Floor((p + q) * 0.6), 2) == 0 ? iron1 : iron;
            }
            return st;
        }
        /// <summary>How far the weapon reaches along x to both sides of its axis when it points up or down.</summary>
        static (double lo, double hi) Reach(int k, bool up) { var w = Draw(k); return up ? (-w.Hi, -w.Lo) : (w.Lo, w.Hi); }
        /// <summary>The same at one place of its length.</summary>
        static (double lo, double hi) Wide(int k, double p, bool up)
        {
            var w = Draw(k); double lo = 1e9, hi = -1e9; for (double q = w.Lo; q <= w.Hi + 1e-6; q += 0.2) if (w.At(q, p, 0.1, 0.1, true, out _, out _) != 'x') { lo = Min(lo, q); hi = Max(hi, q); }
            return lo > hi ? (0, 0) : up ? (-hi, -lo) : (lo, hi);
        }

        // ---- shields ----
        // width, height, how far the middle stands out, how it is bent: 0 flat, 1 about the upright, 2 like a bowl
        static readonly double[] ShieldSize = { 21, 25, 2.6, 1, 17, 33, 3, 1, 21, 23, 2.4, 1, 23, 23, 2.4, 2, 14, 14, 1.6, 2, 20, 20, 1.6, 2, 20, 31, 5, 1, 25, 25, 3.4, 2, 18, 25, 2.4, 2, 22, 35, 2.4, 1, 15, 31, 2.4, 1, 22, 25, 1.6, 0, 23, 27, 2.6, 1 };
        static bool Shaped(int k, double p, double q)
        {
            double ap = Abs(p); if (ap > 1 || Abs(q) > 1) return false;
            switch (k)
            {
                case 0: return q <= 0.93 + 0.07 * p * p && (q > 0.1 || ap <= Pow(1 - Pow((0.1 - q) / 1.1, 1.7), 0.75));
                case 1: return q > 0.5 ? ap <= Sqrt(1 - Sq((q - 0.5) / 0.5)) : ap <= Pow((q + 1) / 1.5, 0.72);
                case 2: return q <= 0.84 + 0.16 * p * p && ap <= 1 - 1.5 * Sq(Max(0, -q - 0.45)) && Sq((p - 1) / 0.42) + Sq((q - 0.42) / 0.26) > 1;
                case 6: return Max(0, ap - 0.8) * 5 + Max(0, Abs(q) - 0.87) * 7.6 <= 1.05;
                case 9: return q <= 1 - 0.2 * p * p * p * p && ap <= 0.9 + 0.05 * (q + 1);
                case 10: return q > 0.2 ? ap <= 1 - Pow((q - 0.2) / 0.8, 1.6) : ap <= 1 - Pow((0.2 - q) / 1.2, 1.5);
                case 11: return Abs(q) + 0.46 * ap <= 1;
                case 12: { double w = q > 0.3 ? 0.80 : 0.80 * Pow(1 - Pow((0.3 - q) / 1.3, 1.6), 0.8), f = Frac((q + 1) * 2.1); return q <= 0.72 + 0.28 * Max(ap * ap * 1.5 - 0.5, 1 - ap * 5) && (ap <= w || ap <= w + 0.2 * (f - 0.45) && q > -0.7); }
                default: return p * p + q * q <= 1;
            }
        }
        struct Coat { public byte F, F1, F2, S, S1, A, B, C; public int Pattern, Figure; }
        /// <summary>The arms of the i-th shield: the chosen ones, or for a row of shields a different one each time.</summary>
        Coat Arms(int i)
        {
            var o = new Coat(); bool row = kind == 12 && count > 1; int k = Mod(i + (seed - 1) * 5, 24); int pal = a["colours"] > 0 ? a["colours"] - 1 : Id(Colours, set[6]) - 1; if (row && a["colours"] == 0 && i > 0) pal = new[] { 1, 6, 2, 9, 4, 5, 7, 3, 0, 8, 13, 10 }[Mod(i - 1 + (seed - 1) * 5, 12)];
            int m = ColoursRgb[pal * 2], s = ColoursRgb[pal * 2 + 1], own = Id(Patterns, set[4]), fig = Id(Figures, set[5]);
            if (row && i > 0) { bool old = era == 1 || era == 3 || era == 5; own = old ? new[] { 10, 3, 5, 11, 13, 2, 6, 9 }[Mod(k, 8)] : new[] { 1, 2, 5, 1, 7, 1, 3, 9, 4, 1, 6, 14 }[Mod(k, 12)]; fig = era == 1 ? 0 : new[] { "Eagle", "Lis", "Castle", "Stag", "Star", "Griffin", "Rose", "None", "Bear", "Dragon", "Crown", "Oak", "Tower", "Horse", "Sun" } is var names ? Id(Figures, names[Mod(k * 7, names.Length)]) : 0; if (own == 9 || own == 5 || own == 6 || own == 7 || own == 4) fig = 0; }
            o.Pattern = a["pattern"] > 0 ? a["pattern"] : own; o.Figure = a["charge"] > 0 ? a["charge"] - 1 : fig; o.F = g.C(m); o.F1 = g.C(Tint(m, 1.2)); o.F2 = g.C(Tint(m, 0.74)); o.S = g.C(s); o.S1 = g.C(Tint(s, 0.8));
            int f = o.Pattern == 1 || o.Pattern == 14 ? s : Lum(m) + Lum(s) > 1.1 || Lum(s) > 0.6 ? 0x26262c : 0xf1ede3; o.A = g.C(f); o.B = g.C(Lum(f) > 0.4 ? Tint(f, 0.55) : Tint(f, 2.4)); o.C = g.C(Lum(f) > 0.4 ? Tint(f, 0.8) : 0xc9a24a); return o;
        }
        readonly Dictionary<(int, int), char[,]> prints = new Dictionary<(int, int), char[,]>();
        char[,] Print(int fig, int n) { if (!prints.TryGetValue((fig, n), out var r)) prints[(fig, n)] = r = new Figure(Figures[fig].Split('|')[3]).Raster(n); return r; }
        int ShieldKind(int i = 0) => a["shield"] > 0 ? a["shield"] - 2 : kind == 12 && count > 1 && i > 0 && a["era"] == 0 ? new[] { 0, 1, 3, 2, 8, 9, 0, 7, 11, 6, 5, 12, 10 }[Mod(i + (seed - 1) * 3, 13)] : Id(Shields, set[3]) - 2;
        /// <summary>A shield; (x, y) is its middle, z its back, tilt turns it in its plane, lean lets it stand against something.</summary>
        void Shield(int k, double x, double y, double z, double s = 1, double tilt = 0, double lean = 0, int i = 0)
        {
            if (k < 0) return; double hw = ShieldSize[k * 4] / 2 * s, hh = ShieldSize[k * 4 + 1] / 2 * s, bulge = ShieldSize[k * 4 + 2] * s, cs = Cos(tilt), sn = Sin(tilt); int bend = (int)ShieldSize[k * 4 + 3]; var coat = Arms(i);
            double t0 = Max(1, Px * 1.01), rim = Max(1.05 * s, Px * 1.01), mx = Abs(cs) * hw + Abs(sn) * hh, my = Abs(sn) * hw + Abs(cs) * hh; x = Low(x); double high = 0.10 * hh * (k == 0 || k == 1 || k == 12 ? 1 : k == 10 ? 0.4 : 0);
            bool round = k == 3 || k == 4 || k == 5 || k == 7 || k == 8, own = a["charge"] > 0, umbo = k == 4 || k == 6 || k == 3 && coat.Figure == 0 || k == 5 || k == 11 && coat.Figure == 0; int fig = (k == 4 || k == 5 || k == 6) && !own ? 0 : coat.Figure; if (fig > 0 && (k == 3 || k == 4 || k == 5)) umbo = false;
            double wide = (k == 1 ? 1.5 : k == 10 ? 1.25 : k == 9 ? 1.6 : round ? 1.36 : 1.5) * hw; int n = Max(5, I(wide * u)); if ((n & 1) == 0) n++; var pic = fig > 0 ? Print(fig, n) : null; double lastX = double.NaN, lastY = 0, deep = 0; int col = 0;
            F(x - mx, y - my, z - bulge - t0 * 2.4 - Abs(lean) * my, x + mx, y + my, z + Abs(lean) * my, (X, Y, Z) =>
            {
                if (X != lastX || Y != lastY)
                {
                    lastX = X; lastY = Y; double p = (X - x) * cs + (Y - y) * sn, q = -(X - x) * sn + (Y - y) * cs, a1 = p / hw, b1 = q / hh, rho = Sqrt(a1 * a1 + b1 * b1); col = 0;
                    if (Shaped(k, a1, b1))
                    {
                        bool edge = false; for (int j = 0; j < 8 && !edge; j++) edge = !Shaped(k, a1 + Cos(j * PI / 4) * rim / hw, b1 + Sin(j * PI / 4) * rim / hh); col = edge ? k == 3 && era == 1 ? iron1 : k == 10 ? gd : gd : Field(coat, a1, q / hw, rho);
                        if (!edge && coat.Pattern == 14) { bool near = false; for (int j = 0; j < 8 && !near; j++) near = !Shaped(k, a1 + Cos(j * PI / 4) * rim * 2.6 / hw, b1 + Sin(j * PI / 4) * rim * 2.6 / hh); if (near) col = coat.S; }
                        if (!edge && k == 5 && rho > 0.3) { double ring = Frac(rho * 3), an = Frac(Atan2(b1, a1) / (2 * PI) * Round(rho * 14)); if (Abs(ring - 0.5) < 0.24 && an < 0.42) col = gd; }
                        deep = t0 + (bend == 0 ? 0 : k == 7 ? bulge * Min(1, Max(0, 0.86 - rho) * 3.2) : bend == 1 ? bulge * (1 - a1 * a1) : bulge * Max(0, 1 - rho * rho));
                        if (k == 9 && Abs(p) < 1.7 * s) deep += Max(0.9, Px); if (k == 11 && !edge) deep = t0 * 1.6; if (edge && bend == 0) deep = t0 * 2;
                        if (pic != null && !edge) { int c = (int)Floor((0.5 - p / wide) * n), r = (int)Floor((0.5 - (q - high) / wide) * n); if (c >= 0 && r >= 0 && c < n && r < n) { char v = pic[r, c]; if (v == 'a') col = coat.A; else if (v == 'b') col = coat.B; else if (v == 'c') col = coat.C; } }
                        if (umbo) { double m = Sqrt(p * p + q * q) / s, ur = k == 6 ? 3.6 : 3.2; if (m < ur) { col = m > ur - 0.9 ? gd : era == 1 || k == 4 ? st : gd1; deep = (k == 7 ? bulge : deep) + Max(Px, 1.8 * s * Sqrt(Max(0, 1 - Sq(m / ur)))); } }
                        if (edge && k == 3 && Frac(Atan2(b1, a1) / (2 * PI) * 8 + 0.06) < 0.12) col = era == 1 ? st1 : gd2;
                    }
                }
                double back = z + (Y - y) * lean - Z; return col != 0 && back > 0 && back < deep && back > deep - Max(1.7, 2.1 * Px) - (lean == 0 ? 9 : 0) ? col : 0;
            });
        }
        /// <summary>The field of a shield: a and b from its middle in half widths.</summary>
        static byte Field(Coat c, double p, double q, double rho)
        {
            double ap = Abs(p), an = Atan2(q, p) / (2 * PI); bool two;
            switch (c.Pattern)
            {
                case 2: two = p < 0; break; case 3: two = p > 0 != q > 0.05; break; case 4: two = Abs(p - q) < 0.42; break; case 5: two = ap < 0.2 || Abs(q - 0.12) < 0.2; break; case 6: two = Abs(ap - Abs(q)) < 0.25; break;
                case 7: two = Abs(q + 0.02 + ap * 0.86 - 0.36) < 0.24; break; case 8: two = Mod((int)Floor((p + 1) * 3.5), 2) == 1; break; case 9: two = Mod((int)Floor(p * 2.5 + 0.5) + (int)Floor(q * 2.5 + 0.5), 2) == 1; break;
                case 10: two = Mod((int)Floor(an * 8 + rho * 1.5 + 8), 2) == 1; break; case 11: two = Mod((int)Floor(an * 16 + 0.5 + 16), 2) == 1; break;
                case 12: { double b = Abs(q), zig = 0.13 * (Abs(Frac(b * 2.4) - 0.5) * 4 - 1); two = b > 0.42 && b < 1.24 && (Abs(p - zig) < 0.11 || b > 0.96 && ap < (1.24 - b) * 1.1) || ap > 0.26 && ap < 0.88 && b < 0.10 + ap * 0.62 && Frac(b * 4.2 + ap * 0.9) < 0.52; break; }
                case 13: two = Mod((int)Floor(rho * 3.4), 2) == 1; break; default: two = false; break;
            }
            return two ? c.S : c.F;
        }

        // ---- helmets ----
        /// <summary>How far a point is from the axis of a dome as a share of its radius: upright walls up to y0, then a cap h high; p 2 round, 1.3 pointed, 3 flat.</summary>
        static double Dome(double x, double y, double z, double rx, double rz, double y0, double h, double p = 2) { double t = Max(0, (y - y0) / h); if (t >= 1) return 9; return Sqrt(Sq(x / rx) + Sq(z / rz)) / Max(1e-3, Pow(1 - Pow(t, p), 1 / p)); }
        int HelmetKind(int i = 0) => a["helmet"] > 0 ? a["helmet"] : kind == 13 && a["era"] == 0 ? 2 + Mod(i * 5 + (seed - 1) * 3, 23) : Id(Helmets, set[2].Split(' ')[Mod(i + seed - 1, set[2].Split(' ').Length)]);
        /// <summary>A helmet over (x, z), its chin at y; head: what is seen in its opening (0: nothing).</summary>
        void Helm(int k, double cx, double cy, double cz, double s, byte head, byte cloth = 0, byte cloth1 = 0)
        {
            if (k < 2) { if (head != 0 && head != black) O(cx, cy + 5 * s, cz, 3.9 * s, head, 5 * s, 4.6 * s); return; }
            cx = Low(cx); cy = Low(cy); cz = Mid(cz); double px = Px / s; byte pl = cloth == 0 ? c0 : cloth, pl1 = cloth1 == 0 ? c1 : cloth1;
            void H(double x0, double y0, double z0, double x1, double y1, double z1, Func<double, double, double, int> f) => F(cx + x0 * s, cy + y0 * s, cz + z0 * s, cx + x1 * s, cy + y1 * s, cz + z1 * s, (x, y, z) => f((x - cx) / s, (y - cy) / s, (z - cz) / s));
            void B(double x, double y, double z, double r, byte c, double ry = 0, double rz = 0) => O(cx + x * s, cy + y * s, cz + z * s, r * s, c, ry * s, rz * s);
            void Rd(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, byte c, bool cut = false) => R(cx + x0 * s, cy + y0 * s, cz + z0 * s, cx + x1 * s, cy + y1 * s, cz + z1 * s, r0 * s, r1 * s, c, cut);
            byte Mail(double x, double y, double z) => Mod((int)Floor(x / Max(1, px) + 90.5) + (int)Floor(y / Max(1, px)) + (int)Floor(z / Max(1, px)), 2) == 0 ? st2 : st3;
            double one = Max(0.55, 0.51 * px), wall = Max(0.19, 1.05 * px / 5), hole = 1 - wall;       // half of a thin line, the thickness of the shell, where a hole ends
            void Curtain(double y0, double y1, double r0, double r1, double face) => H(-r0 - 1, y0, -r0 - 1, r0 + 1, y1, r0 + 1, (x, y, z) => { double r = r0 + (r1 - r0) * (y - y0) / (y1 - y0), q = Sqrt(x * x + Sq(z / 1.1)); return q > r || q < r - 1.2 - px * 0.6 || z < -face && Abs(x) < 3.6 ? 0 : Mail(x, y, z); });
            void Plume(double x, double y, double z, double len, double back) { for (int i = 0; i < 12; i++) { double t = i / 11.0; B(x, y + Sin(t * PI * 0.8) * len * 0.62 - t * t * len * 0.8, z + t * back, 1.7 - t * 0.7 + 0.35 * Sin(i * 2.0), i % 2 == 0 ? pl : pl1); } }
            if (head != 0) { B(0, 4.6, 0.2, 3.9, head, 5, 4.7); if (head != black) Rd(0, -4, 0.4, 0, 2, 0.4, 2, 2, head, true); }
            switch (k)
            {
                case 2: H(-6, 0, -7, 6, 13.4, 7, (x, y, z) => { double q = Dome(x, y, z, 5.2, 6, 10.4, 2.8, 2.6); if (q > 1) return 0; if (z < -1.6 && q > hole - 0.12) { if (Abs(y - 7.5) < one && Abs(x) > 0.9 && Abs(x) < 4.4) return q > hole ? 0 : black; if (Abs(x) < 0.9 || Abs(y - 9) < 0.7) return gd; if (y > 1.8 && y < 5.6 && x < -1.4 && x > -4.4 && Mod((int)Floor(x / Max(1, px)), 2) == 0 && Mod((int)Floor(y / Max(1, px)), 2) == 0) return black; } return y < 1.1 ? st2 : y > 10.4 ? st1 : st; }); break;
                case 3:
                    Curtain(-3.4, 4, 7, 5.2, 9); H(-6, 1.5, -6, 6, 14, 8, (x, y, z) => { double q = Dome(x, y, z - 0.9 * Clamp((y - 5) / 8, 0, 1) - 0.4, 5.1, 5.9, 5, 8.8, 1.45); return q > 1 ? 0 : Abs(y - 5.4) < 0.7 && z > -2 ? gd : Abs(x) < one && y > 6 ? st1 : st; });
                    H(-6, 0.4, -12, 6, 10, -1, (x, y, z) => { double t = Clamp((z + 11.6) / 9, 0, 1), r = Sqrt(Sq(x / 4.9) + Sq((y - 4.9) / 4.4)), m = Pow(t, 0.72); if (r > m) return 0; if (Abs(y - 7.3) < one && Abs(x) > 0.7 && Abs(x) < 3.6 && z > -7) return r > m - 0.24 ? 0 : black; if (x < -1 && z > -8 && z < -3 && y < 5 && y > 2 && Mod((int)Floor(z / Max(1, px)) + (int)Floor(y / Max(1, px)), 2) == 0) return black; return Abs(x) < one ? st1 : y < 3 ? st2 : st1; }); foreach (int i in new[] { -1, 1 }) B(i * 5, 6, -0.6, 1.1, gd); break;
                case 4:
                    H(-5.4, -0.6, -6.6, 5.4, 4.4, 4, (x, y, z) => { double q = Dome(x, y, z, 4.7, 5.8, 9, 2); return q > 1 || z > 1 + y * 0.3 ? 0 : Abs(x) < one ? st1 : y < 0.6 ? gd : st2; });
                    H(-7, 2, -8, 7, 13.4, 12, (x, y, z) => { double low = z < 2 ? 4 : 4 - (z - 2) * 0.26, rx = 5.3 + 0.9 * Clamp((5.6 - y) / 2, 0, 1), rz = z > 0 ? 6 + Max(0, 5.6 - y) * 2.6 : 6.4; double q = Dome(x, y, z - 0.4, rx, rz, 5.6, 7.6); if (q > 1 || y < low) return 0; if (z < -2 && Abs(y - 6.2) < one && Abs(x) < 4.4) return q > hole ? 0 : black; return Abs(y - 8) < 0.6 && q > hole ? Frac(Atan2(z, x) * 2.4) < 0.4 ? gd : st2 : Abs(x) < one && y > 8 ? st1 : y < low + 1 ? st1 : st; }); break;
                case 5: H(-6, 0, -7, 6, 13.6, 7, (x, y, z) => { double q = Dome(x, y, z, 5.1, 5.9, 8, 5.6); if (q > 1) return 0; bool t = Abs(x) < 0.95 && y < 7.4 || Abs(y - 7.4) < 1.1 && Abs(x) < 3.9 && !(Abs(x) < 0.7 && y > 7), m = Abs(x) < 2 && y < 7.4 || Abs(y - 7.4) < 2.1 && Abs(x) < 4.8; if (z < -1.5 && t) return q > hole - 0.06 ? 0 : head != 0 ? head : black; return z < -1.5 && m ? gd : Abs(x) < one && y > 9 ? st1 : y < 1 ? st1 : st; }); break;
                case 6:
                    H(-6.4, -1.4, -7, 6.4, 2, 7, (x, y, z) => { double q = Sqrt(Sq(x / (6 - y * 0.4)) + Sq(z / (6.6 - y * 0.4))); return q > 1 ? 0 : y < -0.4 ? gd : st2; }); H(-6, 0.6, -7, 6, 14, 7, (x, y, z) => { double q = Dome(x, y, z, 5, 5.8, 7.4, 6); return q > 1 ? 0 : y < 4.4 && Abs(x) < one ? st1 : st; }); H(-1, 9, -5.6, 1, 14.4, 6.4, (x, y, z) => Abs(x) < Max(0.6, one) && Sqrt(Sq((y - 7.4) / 6.8) + Sq(z / 6.4)) < 1 ? gd : 0);
                    H(-6, 3.4, -10, 6, 10.6, -1, (x, y, z) => { double t = Clamp((z + 9.4) / 6, 0, 1), r = Sqrt(Sq(x / 5.2) + Sq((y - 6.8) / 3.7)), m = Pow(t, 0.62); if (r > m) return 0; if (Abs(y - 8.4) < one && Abs(x) > 0.6 && Abs(x) < 4) return r > m - 0.26 ? 0 : black; return y < 5.4 && x < -1 && Mod((int)Floor(z / Max(1, px)) + (int)Floor(y / Max(1, px)), 2) == 0 ? st3 : st1; }); foreach (int i in new[] { -1, 1 }) B(i * 5.1, 8, -0.4, 1.2, gd); Plume(0, 13, 3.6, 13, 9); break;
                case 7: H(-8, -2.4, -9.4, 8, 13, 8, (x, y, z) => { double low = Clamp((9 - y) / 11, 0, 1), rx = 5.4 + 2 * low * low, rz = 6 + 1.6 * low * low, lip = z < 0 ? 2.6 * Clamp((y - 3) / 6, 0, 1) : 0; double q = y < 9.2 ? Sqrt(Sq(x / rx) + Sq(z / (rz + lip))) : Dome(x, y, z, 5.2, 6, 9.2, 3.4, 2.4); if (q > 1) return 0; if (y > 9 && y < 10.2 + 0.4 * px && z < -2) return q > 0.7 ? 0 : black; return y < -1.4 ? gd : Abs(x) < one && z < 0 ? st1 : y > 10 ? st1 : st; }); foreach (int i in new[] { -1, 1 }) for (int j = 0; j < 2; j++) B(i * 5.9, 2 + j * 4, -3, 0.9, gd); break;
                case 8: H(-9.4, 4.6, -10, 9.4, 13, 10, (x, y, z) => { double q = Sqrt(x * x + z * z), top = 7 - (q - 5) * 0.34; if (y > 5.8 && Dome(x, y, z, 5, 5.7, 6, 6.8) <= 1) return y < 7.4 ? gd : Abs(x) < one || Abs(z) < one ? st1 : st; return q < 9 && q > 3.6 && Abs(y - top + 0.4) < Max(0.6, one) ? q > 8 ? gd : st2 : 0; }); break;
                case 9:
                    Curtain(-3, 6, 6.8, 5.2, 1.5); H(-6, 5.4, -7, 6, 14, 7, (x, y, z) => { double q = Dome(x, y, z, 5.1, 5.9, 6, 7.4, 1.8); return q > 1 ? 0 : Abs(x) < one ? st1 : st; }); H(-7, 5.4, -7.6, 7, 12.6, 7.6, (x, y, z) => { double q = Sqrt(Sq(x / 5.9) + Sq(z / 6.7)), t = Frac(Atan2(z, x) / (2 * PI) * 8 + 0.0), top = 7.6 + 4 * Max(0, 1 - Abs(t - 0.5) * 3.4) + (Abs(t - 0.5) < 0.1 ? 0.8 : 0); return q > 1 || q < 1 - Max(0.2, px / 5.4) || y > top ? 0 : y < 7.4 && Abs(Frac(t * 2) - 0.5) < 0.16 ? gem : y < 6.2 ? gd2 : gd1; }); break;
                case 10: Curtain(-2.6, 6, 6.6, 5.2, 1.2); H(-6, 5, -7, 6, 15, 7, (x, y, z) => { double q = Dome(x, y, z, 5.1, 5.9, 5.6, 9.4, 1.4); return q > 1 ? 0 : y < 6.4 ? gd : Abs(x) < one || Abs(z) < one ? gd2 : st; }); H(-1.2, 1.4, -7.4, 1.2, 7, -4.6, (x, y, z) => Abs(x) < Max(0.7, one) + (y < 2.4 ? 0.5 : 0) && z > -7 + 0.0 ? y > 5.6 ? gd : st1 : 0); break;
                case 11: case 12: case 13:
                    if (k != 13) Curtain(-2.6, 5, 6.6, 5.2, k == 11 ? 3 : 1.2); H(-6, 4.6, -7, 6, 13.4, 7, (x, y, z) => { double q = Dome(x, y, z, 5.2, 6, 6, 7); return q > 1 ? 0 : y < 6.2 ? Frac(Atan2(z, x) * 1.6) < 0.2 ? st1 : gd : Abs(x) < 0.8 || Abs(z) < 0.8 ? k == 12 ? iron1 : gd : st; }); B(0, 13, 0, 0.9, gd);
                    if (k == 11) H(-5, 1.2, -7.6, 5, 6, -4.4, (x, y, z) => { double m = Min(Sqrt(Sq(x - 2.3) + Sq(y - 4)), Sqrt(Sq(x + 2.3) + Sq(y - 4))); return z < -4.8 - Abs(x) * 0.0 && z > -6.6 + Abs(x) * 0.28 - Px * 0.0 && (m < 2.4 && m > 1.1 || Abs(x) < one && y > 1.2 && y < 6) ? gd1 : 0; });
                    if (k == 12) foreach (int i in new[] { -1, 1 }) { double hx = i * 4.6, hy = 7.4; for (int j = 0; j < 14; j++) { double t = j / 13.0, nx = i * (4.6 + 7.4 * Sin(t * 1.7)), ny = 7.4 + 10.4 * t * t + 1.2 * t; Rd(hx, hy, 0, nx, ny, -1.6 * t, 1.9 - 1.5 * t, 1.8 - 1.5 * t, t < 0.16 ? gd : t > 0.8 ? iron : t > 0.5 ? bone1 : bone); hx = nx; hy = ny; } }
                    if (k == 13) foreach (int i in new[] { -1, 1 }) { B(i * 5.4, 7.4, -0.6, 1.4, gd); for (int j = 0; j < 5; j++) { double q = j / 4.0; Rd(i * 5.6, 7.4 + j * 0.3, 0.2 + j * 0.4, i * (7 + q * 1.6), 17.4 - j * 2.5, 1.6 + j * 1.9, 0.9, 0.62, j % 2 == 0 ? white : bone); } }
                    break;
                case 14:
                    H(-6, -0.6, -8, 6, 13.8, 7.4, (x, y, z) => { double low = Clamp((6 - y) / 6, 0, 1), q = Dome(x, y, z + (z < 0 ? low * 0.8 : -low * 0.8), 5.1 - low * 0.2, 6 + low * 0.6, 8, 5.8); if (q > 1) return 0; double ax = Abs(x), eye = Sq((ax - 2.4) / 1.6) + Sq((y - 7.2 - (ax - 2.4) * 0.12) / 0.95); if (z < -1.5) { if (eye < 1 || ax < Max(0.62, one) && y < 5.2) return q > hole - 0.06 ? 0 : head != 0 ? head : black; if (ax > 2 && y < 1.2 + (ax - 2) * 0.5) return 0; if (eye < 2.1 || ax < 1.3 && y > 5 && y < 9) return gd1; } return y < 0.6 ? gd : y > 9.6 && Abs(y - 10) < 0.5 ? st1 : st; });
                    H(-1.6, 4, -8, 1.6, 20, 12, (x, y, z) => { double r = Sqrt(Sq(y - 7) + Sq(z - 0.4)), an = Atan2(y - 7, z - 0.4); return Abs(x) < Max(1.1, one) && r > 6 && r < 11.4 - 1.6 * Max(0, 0.4 - an) && an > -0.42 && an < 2.62 ? r < 7.2 ? gd : Mod((int)Floor(an * 7 + 30), 2) == 0 ? pl : pl1 : 0; }); break;
                case 15:
                    H(-6, 5.6, -7, 6, 13.2, 7, (x, y, z) => { double q = Dome(x, y, z, 5.1, 5.9, 6.4, 6.4); return q > 1 ? 0 : y < 7 && z < 0 ? gd : Abs(x) < 0.8 && z > 0 ? gd2 : st; }); H(-6.4, 6.4, -8, 6.4, 7.8, -1, (x, y, z) => { double q = Sqrt(Sq(x / 6) + Sq(z / 7)); return q < 1 && q > 0.74 ? gd1 : 0; }); H(-7, 2.4, 0, 7, 6.6, 11, (x, y, z) => { double q = Sqrt(Sq(x / 5.3) + Sq(z / 6)); return q < 1 && q > 0.72 || Abs(y - 3.4) < 0.7 && q >= 0.9 && Sqrt(Sq(x / 6.8) + Sq(z / 10)) < 1 && z > 2 ? y < 4.2 ? Sqrt(Sq(x / 6.8) + Sq(z / 10)) > 0.86 ? gd : st2 : st : 0; });
                    foreach (int i in new[] { -1, 1 }) H(i > 0 ? 2.4 : -5.8, -0.4, -6, i > 0 ? 5.8 : -2.4, 6.6, 1, (x, y, z) => { double q = Sqrt(Sq(x / 5.3) + Sq(z / 6)), m = z + 2.4; return q < 1 && q > 0.7 && Abs(m) < 2.6 - Max(0, 2.4 - y) * 0.6 ? Abs(m) > 1.8 - Max(0, 2.4 - y) * 0.6 || y < 0.6 ? gd : st1 : 0; }); H(-12, 6, -1.8, 12, 19, 2.6, (x, y, z) => { double r = Sqrt(Sq(y - 6.6) + x * x), an = Atan2(y - 6.6, x); return Abs(z - 0.4) < Max(1.1, one) && r > 5.8 && r < 11 && an > 0.28 && an < PI - 0.28 ? r < 7.2 ? gd : Mod((int)Floor(an * 8 + 0.45), 2) == 0 ? pl : pl1 : 0; }); break;
                case 16: H(-9.6, -0.4, -10, 9.6, 13.4, 10, (x, y, z) => { double q = Dome(x, y, z, 5.1, 5.9, 7, 6.2); if (y > 6 && q <= 1) return y < 7 ? gd : st; double r = Sqrt(x * x + Sq(z / 1.05)), v = Sqrt(Sq(x / 5.2) + Sq(z / 6)); if (r < 9.2 && r > 4.4 && Abs(y - 6.6 - (r > 7.6 ? (r - 7.6) * 0.7 : 0)) < Max(0.6, one)) return r > 8.2 ? gd1 : gd; if (y < 6.4 && v < 1 && v > 0.72) return z < -1 && Abs(x) < 4.6 && y > 1.4 ? Mod((int)Floor(x / Max(1.2, px) + 50.5), 2) == 0 || Mod((int)Floor(y / Max(1.4, px)), 2) == 0 ? gd : black : st; return 0; }); H(-1.2, 8, -6, 1.2, 19.4, 8, (x, y, z) => Abs(x) < Max(0.7, one) && Sqrt(Sq((y - 8) / 8) + Sq((z - 0.6) / 6.6)) < 1 ? gd : Abs(x) < Max(1, one) && Sqrt(Sq((y - 8) / 11) + Sq((z - 0.6) / 7.4)) < 1 && y > 12 ? Mod((int)Floor(z * 0.7 + 40), 2) == 0 ? pl : pl1 : 0); break;
                case 17:
                    byte Lamel(double y, double q) { double f = Frac(y / Max(2.4, 3 * px)); return f < 0.34 ? iron : f > 0.8 ? gd : Frac(q) < 0.5 ? pl : pl1; }
                    H(-5, -0.4, -7, 5, 6, -2, (x, y, z) => { double q = Sq(x / 4.6) + Sq((y - 3) / 3.8) + Sq((z + 1) / 5.8); if (q > 1) return 0; return Abs(y - 2) < one && Abs(x) < 2.4 ? black : Abs(y - 2.9) < one && Abs(x) < 3.2 && Abs(x) > 0.5 ? bone : Abs(x) > 3.4 && y > 3 ? 0 : y > 4.6 ? black : c2; }); foreach (int i in new[] { -1, 1 }) B(i * 1.9, 5.2, -5.4, 0.8, white);
                    H(-13, -3.6, -4, 13, 6.4, 13, (x, y, z) => { double v = (6 - y) / 9.4, r = 6 + v * 5, q = Sqrt(x * x + Sq(z * 0.95 - 0.2)); return z < -1 - v * 1.6 || Abs(q - r) > Max(0.75, 0.75 * px) ? 0 : Lamel(y + 30, Atan2(z, x) * 5); });
                    H(-6.4, 5.4, -7, 6.4, 13.4, 7, (x, y, z) => { double q = Dome(x, y, z, 5.7, 6.2, 6.6, 6.6); return q > 1 ? 0 : y < 6.6 ? gd : Frac(Atan2(z, x) / (2 * PI) * 16) < 0.24 ? iron1 : iron; }); B(0, 13.2, 0, 1.2, gd); H(-6, 5, -10.4, 6, 7, -4, (x, y, z) => { double q = Sqrt(Sq(x / 5.6) + Sq((z + 2) / 7.4)); return q < 1 && Abs(y - 6.2 - (z + 6) * 0.2) < Max(0.55, one) ? q > 0.84 ? gd : iron1 : 0; });
                    foreach (int i in new[] { -1, 1 }) { H(i > 0 ? 5 : -9.6, 4.6, -7, i > 0 ? 9.6 : -5, 8, -2.4, (x, y, z) => { double t = (Abs(x) - 5) / 4.4; return Abs(z + 3 + t * 3) < Max(0.75, one * 1.3) ? t > 0.76 || y > 7.2 || y < 5.4 ? gd : pl : 0; }); double hx = i * 1.2, hy = 7.4; for (int j = 1; j < 14; j++) { double t = j / 13.0, nx = i * (1.2 + 8 * Sin(t * 1.75)), ny = 7.4 + 13 * t; Rd(hx, hy, -7.2, nx, ny, -7.6, 1.5 - t, 1.4 - t, gd1); hx = nx; hy = ny; } } B(0, 7.8, -7.2, 1.5, gd1); break;
                case 18: H(-11, 5.4, -11, 11, 12, 11, (x, y, z) => { double q = Sqrt(x * x + z * z), top = 11.4 - q * 0.52; if (q > 10.2 || y > top || y < top - Max(1.4, 1.6 * px)) return 0; double m = Sqrt(x * x + Sq(y - 8.6)); return q > 9.2 ? gd : z < -3 && m < 2.2 ? m > 1.1 ? gd1 : iron : iron; }); B(0, 11.4, 0, 1, gd); Rd(-4, 6, -3.4, -3.4, 0.4, -4, 0.5, 0.5, pl); Rd(4, 6, -3.4, 3.4, 0.4, -4, 0.5, 0.5, pl); break;
                case 19:
                    Curtain(-3, 6, 7, 5.4, 2.4); H(-6, 6, -7, 6, 18, 7, (x, y, z) => { double q = Dome(x, y, z, 5.2, 6, 6.6, 10, 1.22); return q > 1 ? 0 : Abs(y - 9.4) < 0.6 ? gd : Frac(Atan2(z, x) / (2 * PI) * 12 + y * 0.12) < 0.4 ? st2 : st1; }); Rd(0, 16, 0, 0, 20, 0, 0.8, 0.5, gd); B(0, 17, 0, 1.1, gd1); H(-2.4, 19, -1, 2.4, 24, 1, (x, y, z) => Abs(z) < Max(0.55, one) && Sqrt(x * x + Sq(y - 21.2)) < 2.3 && Sqrt(x * x + Sq(y - 22.2)) > 1.7 ? gd1 : 0);
                    H(-8, 4.6, -8.6, 8, 8.4, 8.6, (x, y, z) => { double r = Sqrt(x * x + Sq(z / 1.1)), an = Atan2(z, x) / (2 * PI); return Sq((r - 5.9) / 1.5) + Sq((y - 6.4) / 1.8) < 1 ? Frac(an * 10 + y * 0.25) < 0.36 ? pl : white : 0; }); H(-1.6, 0.6, -8.6, 1.6, 8, -5, (x, y, z) => z > -8 && z < -6 && (Abs(x) < Max(0.6, one) || y < 2 && Abs(x) < 1.6) ? gd1 : 0); B(0, 7.2, -7.6, 1.2, gem); break;
                case 20: H(-8, 4, -11, 8, 15.4, 11, (x, y, z) => { double q = Dome(x, y, z, 5, 5.8, 6, 6.8), rise = 5.2 + Sq(z / 9.6) * 3.8, w = 7.4 * Sqrt(Max(0, 1 - Sq(z / 10.6))); if (Abs(x) < Max(0.7, one) && y > 7 && Sqrt(Sq((y - 6.6) / 8.6) + Sq(z / 8)) < 1) return Sqrt(Sq((y - 6.6) / 8.6) + Sq(z / 8)) > 0.86 ? gd : st1; if (y > 5.6 && q <= 1) return y < 7 ? Frac(Atan2(z, x) * 2) < 0.3 ? st1 : gd : st; return Abs(x) < w && Abs(y - rise) < Max(0.6, one * 1.25) && Sqrt(Sq(x / 4) + Sq(z / 5)) > 0.9 ? Abs(x) > w - 1.1 ? gd : st2 : 0; }); foreach (int i in new[] { -1, 1 }) Rd(i * 4.4, 5.4, -2.4, i * 3.2, 0, -3.4, 0.5, 0.5, lea1); { double f = 0; for (int j = 0; j < 9; j++) { f = j / 8.0; B(5.4 + f * 1.4, 8 + Sin(f * 2.6) * 6, 2 + f * 8, 1.4 - f * 0.6, j % 2 == 0 ? pl : pl1); } } break;
                case 21:
                    byte felt = g.C(0x3a322f), felt1 = g.C(0x4d4440); H(-5.4, 4.6, -6.4, 5.4, 8, 6.4, (x, y, z) => Dome(x, y, z, 4.5, 5.4, 9, 3) <= 1 ? pl : 0); H(-5.6, 7, -6.4, 5.6, 12.4, 6.4, (x, y, z) => Dome(x, y, z, 4.8, 5.4, 8.6, 3.4) <= 1 ? felt1 : 0);
                    H(-12, 6.2, -12, 12, 12.6, 12, (x, y, z) => { double an = Atan2(-z, x), t = Frac((an / (2 * PI) - 0.25) * 3 + 0.5) - 0.5, r = Sqrt(x * x + z * z), side = 6.4 / Cos(t * 2 * PI / 3) , e = Min(11.6, side); double up = 7 + Max(0, 4.4 * (1 - Abs(t) * 0.9)); if (r > e || r < e - Max(1.1, 1.3 * px) && !(Abs(y - 7) < Max(0.6, one) && r > 3.6) || y > up) return 0; return y > up - Max(0.9, px) ? gd : felt; }); H(-2.6, 7, -8, 2.6, 12, -5.4, (x, y, z) => { double m = Sq(x / 1.9) + Sq((y - 9.4) / 1.6); return z < -6.2 && z > -6.4 - Max(1, px) ? m < 1 ? Abs(Abs(x) - 0.9) < one * 0.8 && Abs(y - 9.4) < one ? black : white : Abs(x) < 1.1 && y < 8.4 && y > 7.4 ? white : 0 : 0; }); for (int j = 0; j < 9; j++) { double f = j / 8.0; B(-4.6 - f * 3.2, 10 + Sin(f * 2.4) * 6, 2 + f * 6, 1.5 - f * 0.7, j % 2 == 0 ? white : bone); } break;
                case 22:
                    H(-6, 0.4, -7, 6, 16, 9, (x, y, z) => { double back = Clamp((y - 7) / 9, 0, 1), q = Dome(x, y, z - back * back * 4.6, 4.9, 5.8, 6.6, 9, 1.35); if (q > 1) return 0; bool face = z < -0.6 && Abs(x) < 3 + (6 - y) * 0.06 && y < 7.4 - Abs(x) * 0.5; if (face) return 0; if (y < 5.4 && z < 0 && Abs(z + 2) > 3.4 - (5.4 - y) * 0.5) return 0; bool line = z < 0.4 && Abs(x) < 4 + (6 - y) * 0.06 && y < 8.6 - Abs(x) * 0.5; return line ? gd : Abs(x) < one ? gd1 : y > 8 && Abs(Frac(Atan2(z, x) / PI * 3 + y * 0.10) - 0.5) < 0.12 ? gd : st1; });
                    H(-1, 9, -6, 1, 22, 13, (x, y, z) => { double t = (y - 9) / 12.6, z0 = -5 + t * 12, z1 = z0 + 6 * (1 - t) * (0.4 + t) + 1; return Abs(x) < Max(0.55, one) && z > z0 && z < z1 ? gd : 0; }); foreach (int i in new[] { -1, 1 }) for (int j = 0; j < 3; j++) Rd(i * 4.9, 7 - j * 0.6, 0, i * (6.4 + j * 0.3), 12.4 - j * 1.8, 4.4 + j * 1.4, 0.95, 0.5, j == 1 ? gd1 : gd); B(0, 8.6, -5.6, 1, gem); break;
                case 23:
                    byte hair = g.C(0xb8672e), hair1 = g.C(0xd48543); H(-7, 3, -8, 7, 13.4, 8, (x, y, z) => { double q = Dome(x, y, z, 5.9, 6.4, 6.6, 6.4, 2.5); if (q > 1) return 0; if (z < -2) { double ax = Abs(x), eye = Sq((ax - 2.4) / 1.5) + Sq((y - 6) / 0.95); if (eye < 1) return q > hole ? 0 : black; if (eye < 2.6 || ax < 1.1 && y < 8 && y > 3) return gd1; if (y < 4.6 && ax > 1.2) return 0; } return y < 4.4 || Abs(y - 8.4) < 0.7 ? gd : Abs(x) < 1 || Abs(z) < 0.9 ? gd : st; });
                    H(-6, -7.4, -9, 6, 4.8, -2, (x, y, z) => { double v = (4.8 - y) / 12, w = 5.2 * (1 - v * v * 0.7), front = -6.6 - 1.4 * Sin(v * PI); return Abs(x) > w || z < front || z > -3.4 + v * -1 ? 0 : Abs(Frac(x * 0.42 + 0.5) - 0.5) < 0.12 ? hair : Mod((int)Floor(y * 0.8 + 40), 3) == 0 ? hair : hair1; }); foreach (int i in new[] { -1, 1 }) { Rd(i * 3, 0, -8, i * 3.4, -8, -8, 1.4, 1.1, hair1); B(i * 3.3, -5.4, -8, 1.5, gd); Rd(i * 1.2, 3.4, -7.4, i * 5, 1.6, -7.8, 1.1, 0.7, hair); Rd(i * 5.4, 9, 0, i * 8, 12, 0, 1.1, 0.6, bone); } B(0, -5, -8.2, 1.6, gd); break;
                case 24:
                    H(-6.4, -0.6, -8, 6.4, 13.6, 7.4, (x, y, z) => { double low = Clamp((5 - y) / 6, 0, 1), q = Dome(x, y, z + low * 0.8, 5.2 - low * 0.8, 6.1, 7.6, 5.8); if (q > 1) return 0; double ax = Abs(x); if (z < -1.4) { if (ax > 0.9 && ax < 4.2 && Abs(y - 6.4 - ax * 0.42) < Max(0.75, one)) return q > hole ? 0 : glow1 == st ? glow : Glare(); if (y < 4.4 && y > 0.6 && Mod((int)Floor(x / Max(1, px) + 50.5), 2) == 0 && ax < 3.4) return black; } return ax < one ? st1 : y > 9.4 && y < 10.4 ? gd : st; });
                    for (int j = 0; j < 7; j++) { double an = PI * (0.0 + j / 6.0), len = j == 3 ? 8 : j % 2 == 0 ? 3.6 : 6; Rd(Cos(an) * 4.6, 9.6, -Sin(an) * 5.2, Cos(an) * 6, 10.4 + len, -Sin(an) * 6.4, 1.2, 0.5, st1); } foreach (int i in new[] { -1, 1 }) { Rd(i * 4.4, 3, -3, i * 6.4, -1.6, -6.4, 1.2, 0.5, st1); Rd(i * 5, 8, 1, i * 10, 12.4, 3, 1.5, 1.0, st2); Rd(i * 10, 12.4, 3, i * 10.6, 18, 1.6, 1.0, 0.5, st1); } break;
            }
        }
        byte Glare() => GlowRgb[blades] != 0 ? glow : g.C(0xff3b2e);

        // ---- suits of armour ----
        /// <summary>An upright body { y, half width, half depth, ... } from below. The paint gets the place across and in depth (-1 .. 1, the front is -1), the height and how near the surface is (1).</summary>
        void Tube(double x, double z, double[] p, Func<double, double, double, double, int> paint)
        {
            x = Side(x); double mx = 0, mz = 0; int last = p.Length - 3; for (int i = 0; i < p.Length; i += 3) { mx = Max(mx, p[i + 1]); mz = Max(mz, p[i + 2]); }
            F(x - mx, p[0], z - mz, x + mx, p[last], z + mz, (X, Y, Z) =>
            {
                if (Y < p[0] || Y > p[last]) return 0; int i = 0; while (i + 6 < p.Length && Y > p[i + 3]) i += 3; double t = (Y - p[i]) / Max(1e-6, p[i + 3] - p[i]), a = (X - x) / Mix(p[i + 1], p[i + 4], t), c = (Z - z) / Mix(p[i + 2], p[i + 5], t), q = Sqrt(a * a + c * c);
                return q <= 1 ? paint(a, Y, c, q) : 0;
            });
        }
        /// <summary>A round limb between two points, its colour goes by the way along it.</summary>
        void Lim(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1, Func<double, byte> c)
        {
            x0 = Side(x0); x1 = Side(x1); double dx = x1 - x0, dy = y1 - y0, dz = z1 - z0, l = Max(1e-6, dx * dx + dy * dy + dz * dz), r = Max(Max(r0, r1), 0.72 * Px);
            F(Min(x0, x1) - r, Min(y0, y1) - r, Min(z0, z1) - r, Max(x0, x1) + r, Max(y0, y1) + r, Max(z0, z1) + r, (x, y, z) => { double t = Clamp(((x - x0) * dx + (y - y0) * dy + (z - z0) * dz) / l, 0, 1), m = Max(0.72 * Px, r0 + (r1 - r0) * t); return Sq(x - x0 - dx * t) + Sq(y - y0 - dy * t) + Sq(z - z0 - dz * t) <= m * m ? c(t) : 0; });
        }
        double Side(double v) => (v < 0 ? -Floor(-v * u + 0.5) : Floor(v * u + 0.5)) / u;      // the middle of a voxel across, the same on both sides
        byte Mail(double x, double y, double z) { double c = Px * Max(1, Round(0.9 * u)); return Mod((int)Floor(x / c + 0.5) + (int)Floor(y / c) + (int)Floor(z / c), 2) == 0 ? st2 : st3; }
        void Cape(double hw, double top, double low, double back, byte a, byte b, byte d, byte hem, bool torn = false)
        {
            F(-hw - 5, low, back - 1, hw + 5, top + 1, back + 9, (x, y, z) =>
            {
                double v = (top - y) / (top - low), e = hw * (0.86 + 0.34 * v), fold = back + 0.8 + v * 3.6 + 1.0 * Sin(x * 0.8) * Min(1, v * 2.4); if (v < 0 || Abs(x) > e || Abs(z - fold) > Max(0.8, 0.72 * Px)) return 0; if (torn && y < low + 9 * Noise(x * 0.36 + 40, 3, seed)) return 0;
                return hem != 0 && (Abs(x) > e - 1.3 || y < low + 1.4) ? hem : Sin(x * 0.8) > 0.5 ? b : Sin(x * 0.8) < -0.5 ? d : a;
            });
        }
        /// <summary>The weapon that belongs to a suit: the first one is the typical one, the others go by chance.</summary>
        int SuitWeapon(int i) { if (a["weapon"] > 0) return a["weapon"] - 1; if (seed == 1 && i == 0) return Id(Weapons, new[] { "Longsword", "BeardedAxe", "Spear", "Spear", "Naginata", "Scimitar", "Greatsword", "Cutlass", "Glaive", "Maul", "DarkSword" }[era]); return Pick(i * 2 + 1, (seed + i) % 2 == 0); }
        void Suit(int e, int i, bool bust = false)
        {
            // the cloth, the plates
            bool swap = era == 3 && a["colours"] == 0 || a["colours"] == 13; byte k0 = swap ? s0 : c0, k1 = swap ? s1 : c1, k2 = swap ? s2 : c2, o0 = swap ? c0 : s0; byte p0 = st, p1 = st1, p2 = st2, p3 = st3; if (e == 6 && blades == 0) { p0 = iron; p1 = iron1; p2 = g.C(0x36373e); p3 = black; }
            int w = SuitWeapon(i), sh = ShieldKind(); char wc = Class(w); bool dwarf = e == 9, front = !bust && things && (e == 0 || e == 6 || e == 10) && wc == 'b' && Long(w) >= 36 || !bust && things && dwarf && (wc == 'h' || wc == 'b') && Long(w) >= 30, armed = things && !bust, shield = armed && sh >= 0;
            double drop = dwarf ? 9 : 0, hy = front ? 30 - drop : 27 - drop, floor = 2.6; double[] hx = { front ? 1.5 : armed ? 15.4 : 13.2, front ? -1.5 : shield && !front ? -14.6 : -13.2 }, hz = { front ? -10.4 : armed ? -5 : -2, front ? -10.4 : shield ? -6 : -2 }, hh = { hy, front ? hy - 1.6 : shield ? Min(33 - drop, floor + ShieldSize[sh * 4 + 1] + 1) : 23 - drop };
            if (!bust)
            {
                double x1 = armed && !front ? 19 : 13, x0 = shield ? 17 + ShieldSize[sh * 4] / 2 + 0.6 : 13; x1 = Max(x0, x1); Bx(-x1, 0, -12, x1, 1.4, 11, D[1]); Bx(-x1 + 1.2, 1.4, -10.8, x1 - 1.2, floor, 9.8, W[1]);
                if (armed)
                {
                    double top = floor + Long(w); if (front) Arm(w, 0, floor, -10.6, 0, -1, 0, Draw(w).Top, 0, 0, -1, false, e == 0 ? 0.86 : dwarf ? 0.8 : 0.8);
                    else if (wc == 'p') Arm(w, 16.4, floor, -5, 0, 1, 0, 0); else Arm(w, 16.4, hh[0], -5, 0, 1, 0, wc == 'b' ? Hold(w) - 3 : wc == 'r' ? Long(w) / 2 : wc == 'h' ? Hold(w) * 0.5 : Hold(w));
                    if (shield) Shield(sh, -17, floor + ShieldSize[sh * 4 + 1] / 2 - 0.2, -6.4, 1, 0, 0, i);
                }
            }
            // an arm from the shoulder over the elbow to the hand
            void Arms(double sx, double sy, double r, Func<double, byte> up, Func<double, byte> down, byte hand, byte elbow = 0, double er = 0)
            {
                if (bust) return; for (int q = 0; q < 2; q++) { double s = q == 0 ? 1 : -1, ex = s * Max(sx + 2, Abs(hx[q]) * 0.55 + 5.4), ey = Mix(sy, hh[q], 0.62) - (front ? 1 : 0), ez = -1; Lim(s * sx, sy, 0, ex, ey, ez, r, r * 0.9, up); Lim(ex, ey, ez, hx[q], hh[q], hz[q], r * 0.92, r * 0.74, down); if (elbow != 0) O(Side(ex), ey, ez, er, elbow); O(Side(hx[q]), hh[q], hz[q], 1.9, hand, 1.9, 2.1); }
            }
            void Legs(double lx, double[] prof, Func<double, double, double, double, int> paint, byte foot, double toe = 8, double fw = 2.6)
            {
                if (bust) return; foreach (int s in new[] { -1, 1 }) { double cx = Side(s * lx); Tube(cx, 0, prof, paint); F(cx - fw, floor, -toe, cx + fw, floor + 4, 3, (x, y, z) => { double t = (z + toe) / (toe + 3), v = Abs(x - cx) / (fw * Min(1, 0.5 + t * 1.2)); return v < 1 && y < floor + 1.6 + 2.2 * Min(1, t * 1.6) - v * v * 0.8 ? foot : 0; }); }
            }
            void Belt(double y, double rx, double rz, byte c, byte buckle, double h = 1.6) { Tube(0, 0, new[] { y - h / 2, rx, rz, y + h / 2, rx, rz }, (x, yy, z, q) => z < 0 && Abs(x) * rx < 1.7 ? buckle : c); }
            double head = 46.6 - drop; byte skull = e == 7 ? bone : W[1]; int hk = HelmetKind(i); Func<double, byte> P(byte c) => t => c;
            void Plate(bool spikes)
            {
                Legs(4.6, new[] { 3, 2.4, 2.8, 8.4, 3.0, 3.4, 14, 2.5, 3.0, 17, 3.0, 3.4, 22, 3.8, 4.2, 28, 4.2, 4.6 }, (x, y, z, q) => Abs(y - 17.6) < 0.7 || Abs(y - 13.2) < 0.6 ? p2 : z < 0 && Abs(x) < 0.2 ? p1 : p0, p0, 9); if (!bust) foreach (int s in new[] { -1, 1 }) { O(Side(s * 4.6), 15.4, -0.8, 3, p1, 2.4, 3.4); O(Side(s * 7.2), 15.4, -0.4, 1.2, gd, 1.9, 1.9); }
                Tube(0, 0.2, new[] { 22, 8.4, 6.4, 28, 7.6, 5.8 }, (x, y, z, q) => Mail(x * 8, y, z * 6)); Tube(0, 0, new[] { 25.6, 9.4, 7.2, 29, 8.2, 6.2, 32.6, 6.8, 5.4 }, (x, y, z, q) => { double f = Frac((y - 25.6) / 2.3); return f < 0.3 ? p3 : f > 0.74 ? p1 : p0; });
                foreach (int s in new[] { -1, 1 }) Tube(s * 4.6, -1.8, new[] { 19.6, 3.0, 5.4, 22, 3.9, 5.6, 27, 4.2, 5.6 }, (x, y, z, q) => z > 0 ? 0 : Abs(x) > 0.72 || y < 20.8 ? gd : Abs(x) < 0.16 ? p1 : p0);
                Tube(0, 0, new[] { 32, 6.6, 5.4, 36, 7.8, 6.6, 41, 8.8, 7.2, 45, 8.0, 6, 47.6, 5.2, 4.6 }, (x, y, z, q) => y < 33.4 ? lea : z < 0 && Abs(y - 44.6 + x * x * 2.6) < 0.6 ? gd : z < 0 && Abs(x) < 0.09 ? p1 : z < 0 && y > 35.4 && y < 40 && Abs(Abs(x) - (y - 34) * 0.10) < 0.07 ? p2 : p0); R(0, 34.6, -6.2, 0, 43.4, -7, 0.75, 0.6, p1);
                Arms(11, 42, 2.5, t => t > 0.4 && Frac(t * 5) < 0.34 ? p2 : p0, t => t > 0.62 ? p1 : t > 0.52 ? gd : p0, p1, p1, 2.9);
                foreach (int s in new[] { -1, 1 }) { double cx = Side(s * 10.8); Tube(cx + s * 0.6, 0, new[] { 36.6, 3.2, 4.0, 40, 3.8, 4.8, 42, 4.2, 5.2 }, (x, y, z, q) => y < 37.8 ? gd : Frac((y - 36.6) / 2.2) < 0.3 ? p3 : p0); F(cx - 5, 41, -5.8, cx + 5, 47, 5.8, (x, y, z) => { double q = Sq((x - cx) / 4.7) + Sq((y - 41.6) / 5) + Sq(z / 5.5); return q > 1 ? 0 : y < 42.4 ? gd : Abs(z) < 0.8 ? p1 : p0; }); if (spikes) for (int j = 0; j < 3; j++) R(cx + s * j * 1.4, 45 - j * 1.4, (j - 1) * 0.4, cx + s * (2 + j * 4), 52.6 - j * 4.4, (j - 1) * 1.2, 1.3, 0.5, p1); }
                Tube(0, 0, new[] { 46, 6, 5.4, 48.6, 4.6, 4.6 }, (x, y, z, q) => y > 47.6 ? gd : p1);
            }
            switch (e)
            {
                case 0: if (things) Cape(9.4, 45, 7, 5.4, k0, k1, k2, gd); Plate(false); break;
                case 1:
                    byte fur = g.C(0x6e5138), fur1 = g.C(0x8b6a49), fur2 = g.C(0x553d2a), wool = g.C(0x6c665c); Legs(4.4, new[] { 3, 2.5, 2.9, 11, 2.9, 3.2, 12, 3.6, 3.8, 20, 4, 4.2 }, (x, y, z, q) => y < 10.8 ? Frac((y + x) / 2.6) < 0.36 ? lea1 : lea : y < 12.4 ? fur1 : wool, lea, 6.4);
                    Tube(0, 0, new[] { 13.4, 9, 7, 20, 8.2, 6.2 }, (x, y, z, q) => y < 14.8 ? o0 : k0); Tube(0, 0, new[] { 16.6, 8.8, 6.9, 28, 7.6, 5.9, 36, 8.2, 6.4, 44, 8.6, 6, 47.4, 5.2, 4.6 }, (x, y, z, q) => y < 17.8 ? gd2 : Mail(x * 8, y, z * 6)); Belt(28.6, 8.2, 6.5, lea, gd, 2.2);
                    Arms(9.6, 42.4, 3, t => t > 0.86 ? gd2 : Mail(t * 10, t * 22, 0), t => t > 0.42 ? Frac(t * 6) < 0.4 ? lea1 : lea : k0, lea); F(-13, 38, -9, 13, 49.4, 9.4, (x, y, z) => { double v = (y - 38) / 10.6, rx = Mix(12.4, 5.4, v * v), rz = Mix(8.4, 5, v * v), q = Sqrt(Sq(x / rx) + Sq((z - 0.4) / rz)); if (q > 1 || q < 0.62 && y < 46 || y < 38 + 3.4 * Noise(x * 0.7 + 50, z * 0.7 + 50, seed)) return 0; double n = Noise(x * 0.9 + 20, y * 0.7 + z * 0.8 + 20, seed + 4); return n > 0.62 ? fur1 : n < 0.36 ? fur2 : fur; }); O(0, 43, -8.2, 1.7, gd, 1.7, 1.2); O(0, 43, -9.2, 0.7, gem); break;
                case 2: case 3:
                    Cape(9.6, 45.4, 8, 5.6, k0, k1, k2, e == 2 ? (byte)0 : gd); Legs(4.4, new[] { 3, 2.3, 2.7, 9, 3, 3.4, 14.8, 2.5, 3, 16, 3, 3.2, 24, 3.8, 4.2 }, (x, y, z, q) => e == 3 ? y < 15 ? z < 0 && Abs(x) < 0.2 ? p1 : y > 14 || y < 4 ? gd : p0 : W[1] : y < 9 ? Frac(y / 2.2) < 0.42 ? lea : W[1] : W[1], lea, 6.4);
                    Tube(0, 0, new[] { 18, 9, 7.2, 30, 7.2, 5.8 }, (x, y, z, q) => y < 19.2 && e == 2 ? gd : k0); int strips = Max(8, (int)(20 * Min(1, u * 1.4))); Tube(0, 0, new[] { e == 2 ? 23.0 : 21.4, 9.6, 7.8, 31.4, 7.8, 6.3 }, (x, y, z, q) => { if (q < 0.8) return 0; double f = Frac(Atan2(z, x) / (2 * PI) * strips + 0.25); bool second = e == 3 && y < 25.6; if (second) f = Frac(f + 0.5); if (f < 0.26) return second || y > 26 ? e == 3 ? bone1 : k2 : 0; return e == 3 ? y < 22.8 || y > 25.6 && y < 27 ? gd : white : y < 24.4 ? gd : lea1; });
                    if (e == 2)
                    {
                        Tube(0, 0, new[] { 30.4, 7.5, 6, 36, 8.4, 6.8, 43, 8.8, 6.6, 46.6, 6, 5 }, (x, y, z, q) => { double f = Frac((y - 30.4) / 2.5); return f < 0.26 ? p3 : z < 0 && Abs(x) < 0.17 ? f > 0.42 && f < 0.84 ? gd : lea : f > 0.8 ? p1 : p0; }); Belt(30.6, 8, 6.4, lea, gd, 2); if (!bust || true) for (int j = -2; j <= 2; j++) { double bx = Side(j * 1.9); Bx(bx - 0.55, 20, -8.6, bx + 0.55, 30, -7.4, lea); for (double y = 21; y < 29; y += Max(2, 2 * Px)) Bx(bx - 0.55, y, -8.9, bx + 0.55, y + Max(0.9, Px), -8.4, gd); }
                        Arms(9.6, 42, 3.1, t => t < 0.62 ? k0 : W[1], t => W[1], W[1]); foreach (int s in new[] { -1, 1 }) Tube(s * 9, 0, new[] { 39.6, 4.6, 6, 43.6, 4.6, 6, 47, 2.6, 4.4 }, (x, y, z, q) => { double r = Sqrt(Sq(x * 4.6) + Sq(y - 40)) / 2.3, f = Frac(r); return y < 40.6 ? gd : f < 0.26 ? p3 : f > 0.8 ? p1 : p0; }); Tube(0, 0, new[] { 45.4, 5, 5, 48, 3.8, 4 }, (x, y, z, q) => Frac(y * 0.6 + x * 0.6) < 0.4 ? k2 : k0);
                    }
                    else
                    {
                        Tube(0, 0, new[] { 30, 7.6, 6, 34, 7.4, 6, 40, 8.8, 7, 45, 8.4, 6, 47, 5.6, 4.8 }, (x, y, z, q) => { double ax = Abs(x); if (z < 0) { double pec = 38.2 + Sq(ax - 0.42) * 9; if (Abs(y - pec) < 0.55 && ax < 0.82) return p3; if (ax < 0.07 && y < 44) return p3; if (ax < 0.46 && (Abs(y - 35.6) < 0.5 || Abs(y - 33) < 0.5)) return p2; if (ax > 0.42 && ax < 0.52 && y < 37.4) return p2; if (ax > 0.3 && ax < 0.5 && y > 38.8 && y < 40.4) return p1; } return y < 31 || y > 45.8 ? gd : p0; });
                        Arms(9.6, 42, 2.6, t => t < 0.5 ? Frac(t * 9) < 0.3 ? bone1 : white : W[1], t => t > 0.4 && t < 0.9 ? p0 : W[1], W[1]); foreach (int s in new[] { -1, 1 }) { Bx(Side(s * 5.4) - 1.5, 40.4, -7.4, Side(s * 5.4) + 1.5, 47, -5, gd); Bx(Side(s * 5.4) - 1.5, 45.6, -7, Side(s * 5.4) + 1.5, 47, 5, gd); }
                    }
                    break;
                case 4:
                    byte Row1(double y, double t) { double f = Frac(y / Max(2.4, 3 * Px)); return f < 0.34 ? p3 : f > 0.84 ? gd : Frac(t) < 0.5 ? k0 : k1; }
                    if (!bust) { Bx(-11, floor, -4.6, 11, 17, 9, D[0]); Bx(-12, 16, -5.6, 12, 18.4, 10, D[1]); foreach (int s in new[] { -1, 1 }) { Bx(Side(s * 11) - 0.8, floor, -5.2, Side(s * 11) + 0.8, 17, -3.8, gd); double cx = Side(s * 5.4); Tube(cx, -10, new[] { floor, 2.6, 2.8, 8, 3, 3.2, 13, 2.8, 3 }, (x, y, z, q) => z < 0 && Frac(x * 1.4 + 0.25) < 0.5 ? p1 : y > 12 ? gd : p3); F(cx - 3, floor, -17, cx + 3, 6.4, -8, (x, y, z) => Sqrt(Sq((x - cx) / 2.8) + Sq((z + 12) / 4.8)) < 1 && y < 4 + (z + 17) * 0.28 ? fur2z() : 0); Tube(cx, -8.4, new[] { 13, 3.4, 3.6, 20, 4.4, 4 }, (x, y, z, q) => z > 0.2 ? 0 : Row1(y, x * 3)); Lim(cx, 18, -3, cx, 15.4, -10, 3.4, 3, P(k2)); } }
                    Tube(0, 0, new[] { bust ? 25.0 : 17.6, bust ? 9.4 : 12.4, bust ? 7.6 : 10.4, 28, 8.6, 6.8 }, (x, y, z, q) => { double an = Atan2(z, x) / (2 * PI) * 7 + 0.25; return q < 0.76 ? 0 : Frac(an) < 0.09 ? 0 : Row1(y, an * 5); }); Tube(0, 0, new[] { 27, 8.4, 6.6, 34, 8.8, 7, 42, 9, 6.6, 45.6, 6.4, 5 }, (x, y, z, q) => y > 44.6 ? gd : y > 35.4 ? z < 0 && y > 38.6 && Abs(x) < 0.86 ? y < 39.4 ? gd : p3 : Row1(y, Atan2(z, x) * 5) : Frac((y - 27) / 2.8) < 0.22 ? p3 : p2); Belt(28, 9, 7.2, white, white, 1.4);
                    foreach (int s in new[] { -1, 1 }) O(Side(s * 4.6), 37, -7.2, 1.1, gd); Arms(9.4, 41, 2.7, t => Frac(t * 4) < 0.5 ? k2 : p3, t => t > 0.3 && t < 0.86 ? Frac(t * 7) < 0.4 ? p1 : p3 : k2, p3); foreach (int s in new[] { -1, 1 }) F(s > 0 ? 9.6 : -14.4, 27, -6, s > 0 ? 14.4 : -9.6, 44.4, 6, (x, y, z) => { double c = 10.6 + (44 - y) * 0.13; return Abs(Abs(x) - c) < Max(0.85, 0.72 * Px) && Abs(z) < 5.4 ? y > 42.8 ? gd : Abs(z) > 4.7 ? k2 : Row1(y, z * 0.5) : 0; }); head = 44.6; break;
                case 5:
                    Legs(4.6, new[] { 3, 2.6, 3, 10, 3, 3.4, 11, 4.4, 4.6, 24, 5, 5 }, (x, y, z, q) => y < 9.6 ? lea : y < 10.8 ? gd : Frac(Atan2(z, x) * 1.6) < 0.4 ? o0 : white, lea, 8.6); Tube(0, 0, new[] { 9, 10.4, 8.6, 29, 7.4, 5.9 }, (x, y, z, q) => z < 0 && Abs(x) < 0.30 - (y - 9) * 0.006 ? 0 : z < 0 && Abs(x) < 0.42 || y < 10.4 ? gd : Sin(Atan2(z, x) * 9) > 0.55 ? k1 : Sin(Atan2(z, x) * 9) < -0.6 ? k2 : k0);
                    Tube(0, 0, new[] { 23.6, 8.8, 7, 30, 7.6, 6, 36, 8.2, 6.4, 44, 8.6, 6.2, 47.4, 5, 4.6 }, (x, y, z, q) => y < 24.8 ? gd : Mail(x * 8, y, z * 6)); Tube(0, 0, new[] { 28.4, 8.3, 6.7, 31, 8.1, 6.5 }, (x, y, z, q) => Frac(y * 0.8 + x * 1.4) < 0.4 ? o0 : s2); Bx(3, 17, -8.6, 5, 29, -7, o0); Bx(3, 16, -8.6, 5, 17.2, -7, gd);
                    F(-5.6, 32.6, -8.8, 5.6, 43.8, -4, (x, y, z) => { double r = Sqrt(x * x + Sq(y - 38.2)); return r > 5.2 || z < -8.2 + r * 0.12 ? 0 : r > 4.1 ? gd : r < 1.3 ? gem : r < 2.1 ? gd1 : p1; }); foreach (int s in new[] { -1, 1 }) { O(Side(s * 10.4), 43, 0, 3.9, p0, 3.4, 4.6); O(Side(s * 12.2), 43.6, 0, 1.6, gd, 1.6, 1.6); } Arms(10, 42, 2.8, t => t > 0.86 ? gd : Mail(t * 9, t * 20, 0), t => t < 0.3 ? k0 : t > 0.86 || t < 0.36 ? gd1 : Frac(t * 5) < 0.4 ? gd : p1, lea1); break;
                case 6:
                    Legs(4.6, new[] { 3, 2.5, 2.9, 9, 3, 3.3, 15, 2.9, 3.2, 15.2, 3.9, 4.1, 17.4, 4, 4.2 }, (x, y, z, q) => y > 15.2 ? lea1 : lea, lea, 7.6); foreach (int s in new[] { -1, 1 }) Tube(s * 4.9, 0, new[] { 17.2, 3.4, 3.8, 20, 5.6, 5.8, 25, 5.8, 6, 28.4, 4.4, 5 }, (x, y, z, q) => Frac(Atan2(z, x) / (2 * PI) * 9) < 0.42 ? o0 : k0); foreach (int s in new[] { -1, 1 }) Tube(s * 4.9, -1, new[] { 19.4, 4.2, 6.4, 28.6, 4.7, 6.4 }, (x, y, z, q) => z > -0.2 || q < 0.7 ? 0 : Abs(x) > 0.76 || Frac((y - 19.4) / 2.4) < 0.24 ? gd : p0);
                    Tube(0, 0, new[] { 27.4, 8.4, 6.6, 29, 7.2, 5.8, 32, 7.4, 6.8, 38, 8.8, 7.2, 44, 8.4, 6.2, 47, 5.8, 4.8 }, (x, y, z, q) => y < 28.6 || Abs(x) < 0.09 || Abs(Abs(x) - 0.52) < 0.07 || z < 0 && Abs(y - 44.4 + x * x * 2) < 0.6 ? gd : p0); R(0, 29.4, -7, 0, 42, -7, 0.8, 0.6, gd); Arms(10.4, 42, 3.5, t => t < 0.8 ? Frac(t * 4) < 0.44 ? o0 : k0 : gd, t => t < 0.4 ? Frac(t * 7) < 0.5 ? o0 : k0 : t < 0.5 ? gd : p0, p1);
                    foreach (int s in new[] { -1, 1 }) { double cx = Side(s * 10); F(cx - 5, 40, -5.6, cx + 5, 46.8, 5.6, (x, y, z) => { double q = Sq((x - cx) / 4.7) + Sq((y - 41) / 5.4) + Sq(z / 5.3); return q > 1 || y < 40.4 ? 0 : y < 41.6 || Abs(z) < 0.7 ? gd : p0; }); } Tube(0, 0, new[] { 46.2, 6.4, 6.4, 47.4, 7.4, 7.4, 48.6, 6.4, 6.4 }, (x, y, z, q) => Frac(Atan2(z, x) / (2 * PI) * 15) < 0.42 ? bone : white); head = 47.8; break;
                case 7:
                    byte shirt = white, vest = g.C(0x6b4a34); Legs(4.6, new[] { 3, 2.6, 3, 12, 2.8, 3.1, 12.1, 3.9, 4.1, 16, 4.1, 4.3, 16.1, 3.4, 3.6, 27, 4.2, 4.6 }, (x, y, z, q) => y < 12 ? lea : y < 16.1 ? lea1 : g.C(0xb9a98a), lea, 7.6); Tube(0, 0, new[] { 26, 7.2, 5.6, 36, 7.8, 6, 45, 8, 5.8, 47.8, 4.2, 4 }, (x, y, z, q) => Abs(x) > 0.24 ? vest : z < 0 && Abs(x) < 0.09 && Frac(y / 2.4) < 0.4 ? gd : shirt); Tube(0, 0, new[] { 26, 7.9, 6.3, 30, 7.7, 6.1 }, (x, y, z, q) => Frac((y + x * 2) * 0.55) < 0.36 ? s2 : g.C(0xa33030)); Bx(3.4, 17, -7.6, 5.6, 28, -6.2, g.C(0xa33030));
                    Tube(0, 0.4, new[] { 9, 11, 8.8, 28, 8.8, 7, 36, 9, 7.2, 44, 9.2, 6.8, 47.4, 6, 5.4 }, (x, y, z, q) => { double open = 0.50 - Max(0, y - 40) * 0.02; if (z < 0 && Abs(x) < open || q < 0.8) return 0; return z < 0 && Abs(x) < open + 0.14 || y < 10.4 ? gd : z < 0 && Abs(Abs(x) - open - 0.26) < 0.06 && Frac(y / 3.4) < 0.35 ? gd1 : k0; }); Arms(10, 42, 3, P(k0), t => t > 0.5 && t < 0.86 ? t < 0.58 || t > 0.8 ? gd : k1 : t >= 0.86 ? white : k0, lea1);
                    if (!bust && things) { double cx = Side(-10); O(cx, 49.4, 0, 2.1, leaf, 3, 2.2); O(cx, 53, -0.8, 1.9, g.C(0xc23a30)); O(cx, 52.6, -2.8, 0.9, gd); Lim(cx, 48, 1, cx, 42, 3.4, 1.2, 0.7, P(g.C(0x2f64a5))); } break;
                case 8:
                    Cape(8.8, 45.4, 5, 5.2, k2, k0, k2, gd); Legs(3.8, new[] { 3, 2, 2.4, 14, 2.6, 3, 22, 3, 3.4 }, (x, y, z, q) => y > 13 && y < 14.4 ? gd : lea1, lea1, 7, 2.1); Tube(0, 0, new[] { 5.4, 9.6, 7.8, 29, 6.8, 5.4 }, (x, y, z, q) => z < 0 && Abs(x) < 0.32 ? 0 : z < 0 && Abs(x) < 0.44 || y < 7 ? gd : Sin(Atan2(z, x) * 8) > 0.5 ? k1 : k0);
                    byte Scale(double x, double y, double z) { double c = Max(1.7, 2 * Px), r = Floor(y / c), f = Frac(Atan2(z, x) / (2 * PI) * 22 + (Mod((int)r, 2) == 0 ? 0 : 0.5)), v = Frac(y / c); return v < 0.42 && Abs(f - 0.5) > 0.24 ? p2 : v > 0.7 ? p1 : p0; }
                    Tube(0, 0, new[] { 23.6, 8.2, 6.4, 31, 6.2, 5.1, 36, 7, 5.7, 41, 8, 6.2, 45, 7.4, 5.4, 47.8, 4, 4 }, (x, y, z, q) => y < 24.8 + (1 - Abs(x)) * -0.0 || y > 46.6 ? gd : Scale(x, y, z)); Belt(30.6, 6.9, 5.8, gd, gem, 1.5); R(0, 33, -5.9, 0, 40, -6.4, 0.6, 0.6, gd); foreach (int s in new[] { -1, 1 }) { R(0, 40, -6.4, s * 4, 44, -5.4, 0.6, 0.5, gd); for (int j = 0; j < 3; j++) { double cx = Side(s * (8.4 + j * 1.5)), cy = 44.6 - j * 2.2; F(cx - 4, cy - 2.6, -4.8 + j * 0.4, cx + 4, cy + 2.6, 4.8 - j * 0.4, (x, y, z) => { double t = (x - cx) * s; double q = Sq(t / 3.9) + Sq((y - cy + t * 0.42) / 1.7) + Sq(z / (4.6 - j * 0.4)); return q > 1 ? 0 : q > 0.66 && y < cy - t * 0.42 ? gd : j % 2 == 0 ? p1 : p0; }); } }
                    Arms(9.2, 42, 2.1, t => t < 0.7 ? k0 : p0, t => t > 0.3 && t < 0.86 ? t < 0.38 || t > 0.78 ? gd : p1 : k0, lea1); head = 46.8; break;
                case 9:
                    Legs(5.6, new[] { 3, 3.8, 4.4, 10, 3.8, 4.4, 10.1, 4.4, 5, 14, 4.4, 5, 20, 4.6, 5 }, (x, y, z, q) => y > 10 && y < 14 ? y < 11 || y > 13 ? gd : p1 : y < 10 ? p0 : lea, p0, 8.4, 3.8); Tube(0, 0, new[] { 13, 12, 9.4, 22, 10.6, 8.2 }, (x, y, z, q) => { double f = Frac(Atan2(z, x) / (2 * PI) * 12 + 0.25); return q < 0.7 ? k2 : f < 0.16 ? lea : y < 14.4 || f < 0.28 || f > 0.88 ? gd : p0; });
                    Tube(0, 0, new[] { 21, 10.4, 8, 28, 11.6, 9.2, 34, 11.6, 8.8, 38.4, 7, 6 }, (x, y, z, q) => { double ax = Abs(x); if (y > 37 || z < 0 && ax < 0.62 && ax > 0.52 || z < 0 && ax <= 0.6 && (Abs(y - 25.6) < 0.7 || Abs(y - 36) < 0.7)) return gd; if (z < 0 && ax < 0.5 && y > 26 && y < 35.6) { double v = Abs(y - 32.6); return v < 1.5 && ax < 0.30 || ax < 0.07 && y < 32 && y > 27.4 ? glowRune() : p2; } return p0; }); Belt(22.6, 11.4, 8.9, lea, gd, 3); if (!bust || true) Bx(-2.6, 20.8, -10.2, 2.6, 24.6, -8.4, gd);
                    Arms(12.6, 32, 3.4, t => Frac(t * 4) < 0.3 ? p2 : p0, t => t < 0.2 || t > 0.8 ? gd : p0, lea1); foreach (int s in new[] { -1, 1 }) { double cx = Side(s * 13); F(cx - 5.4, 29, -6.6, cx + 5.4, 38.6, 6.6, (x, y, z) => { double t = (x - cx) * s, top = 38 - Max(0, t) * 0.9, q = Sqrt(Sq(t / 5.2) + Sq(z / 6.3)); return q > 1 || y > top || y < 29.6 ? 0 : y < 31.2 || y > top - 1.2 ? gd : Abs(y - 34) < 0.6 && Frac(Atan2(z, t) * 1.6) < 0.4 ? gd1 : p0; }); } head = 37.6; break;
                case 10: Cape(10.4, 45, 4, 5.4, a["colours"] > 0 ? k0 : black, a["colours"] > 0 ? k1 : g.C(0x34333b), a["colours"] > 0 ? k2 : g.C(0x18181b), 0, true); Plate(true); F(-3, 36, -9, 3, 42, -5, (x, y, z) => Abs(x) + Abs(y - 39) < 2.6 && z > -8.2 ? Abs(x) + Abs(y - 39) > 1.7 ? gd : Glare() : 0); break;
            }
            byte fur2z() => g.C(0x3a3029); byte glowRune() => GlowRgb[blades] != 0 ? glow : gd1;
            if (hk > 1) Helm(hk, 0, head, 0, e == 9 ? 0.98 : 0.86, e == 10 ? black : skull, k0, k1); else { O(0, head + 5, 0, 3.4, skull, 4.4, 4); }
            if (skull == bone && hk > 1) foreach (int s in new[] { -1, 1 }) { O(Side(s * 1.7), head + 3.8, -3.8, 1.0, black, 1.0, 1.0); Bx(-1.6, head + 0.8, -4.4, 1.6, head + 1.4, -3, black); }
        }

        // ---- hunting trophies: heads on a board, (0, 0) is the middle of the neck, the head looks to -z ----
        void Antlers(double y, double z, double k, byte c, byte tip)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double[] p = { 1.8, 0, 0, 4.2, 5, 2, 8, 9.4, 3, 11, 14.6, 2, 11.6, 20.4, -1.4 }; void T(double x0, double y0, double z0, double x1, double y1, double z1, double r0, double r1) => Lim(s * x0 * k, y + y0 * k, z + z0 * k, s * x1 * k, y + y1 * k, z + z1 * k, r0 * k, r1 * k, t => t > 0.78 && r1 < 0.7 ? tip : c);
                for (int i = 0; i + 5 < p.Length; i += 3) T(p[i], p[i + 1], p[i + 2], p[i + 3], p[i + 4], p[i + 5], 1.5 - i * 0.07, i + 6 >= p.Length ? 0.5 : 1.4 - i * 0.07);
                T(2.8, 2.4, 1, 3.8, 5.6, -5.4, 1.1, 0.5); T(5.4, 6.6, 2.4, 5.2, 12, -3, 1.1, 0.5); T(9.4, 11.6, 2.8, 15, 16.6, 1, 1.1, 0.5); T(11, 15.6, 1.6, 7.4, 21, 1, 1.0, 0.5);
            }
        }
        void Beast(int k)
        {
            byte C(int rgb) => g.C(rgb); byte eye = black, horn = C(0xc9aa7a), horn1 = C(0xe6d3ab); Func<double, byte> P(byte c) => t => c; void Eyes(double x, double y, double z, double r, byte c) { foreach (int s in new[] { -1, 1 }) { O(Side(s * x), y, z, r, c); if (c != black && r > 0.9) O(Side(s * x), y, z - r * 0.7, r * 0.5, black); } }
            void Furry(double cx, double cy, double cz, double rx, double ry, double rz, byte a0, byte a1, byte a2, double grain = 0.7, double rough = 0.10) => F(cx - rx * 1.2, cy - ry * 1.2, cz - rz * 1.2, cx + rx * 1.2, cy + ry * 1.2, cz + rz * 1.2, (x, y, z) => { if (z > 0) return 0; double n = Noise((x + y * 0.4) * grain + 60, (y * 0.7 - z) * grain + 60, seed + 5), q = Sqrt(Sq((x - cx) / rx) + Sq((y - cy) / ry) + Sq((z - cz) / rz)); return q > 1 - rough + rough * 2 * n ? 0 : n > 0.62 ? a1 : n < 0.36 ? a2 : a0; });
            switch (k)
            {
                case 0: case 1:
                    { byte f = C(k == 0 ? 0x9a6a40 : 0x54402f), f1 = C(k == 0 ? 0xc39a69 : 0x7a6047), f2 = C(k == 0 ? 0x7a5030 : 0x3f2f23); Furry(0, -5, -2, 7, 9, 6.4, f, f1, f2, 0.5, 0.06); Lim(0, -3, -3, 0, 4.6, -9, 6, 4.2, P(f)); O(0, -6, -7.4, 3.6, f1, 5, 2.4); O(0, 5.6, -10.6, 4.3, f, 4.3, 5); if (k == 0) { Lim(0, 5, -12, 0, 2.4, -20, 3.3, 2.2, P(f)); O(0, 1.6, -19.4, 2, f1, 1.3, 2.4); O(0, 3.2, -21.6, 1.6, black, 1.3, 1.1); } else { Lim(0, 4.6, -12, 0, 0.6, -23, 4, 3.5, P(f)); O(0, 0, -24.4, 3.9, f1, 3.4, 3); foreach (int s in new[] { -1, 1 }) O(Side(s * 2), 1.2, -26.8, 0.9, black); Lim(0, -3, -12, 0, -11, -12.6, 1.8, 0.8, P(f2)); }
                      Eyes(3.6, 6.6, -13, 1, black); foreach (int s in new[] { -1, 1 }) { Lim(s * 3.2, 7.6, -9.4, s * 9, 9.6, -8, 1.9, 0.7, P(f)); Lim(s * 4.4, 7.8, -10.4, s * 7.6, 9, -9.4, 0.9, 0.5, P(f1)); }
                      if (k == 0) Antlers(8.6, -10, 1.06, horn, horn1); else foreach (int s in new[] { -1, 1 }) { Lim(s * 2.6, 9, -9.6, s * 8.6, 10.4, -9, 1.7, 1.6, P(horn)); F(s > 0 ? 6 : -25, 7, -14, s > 0 ? 25 : -6, 26, -2, (x, y, z) => { double ax = Abs(x), p = (ax - 15.4) * 0.86 + (y - 15) * 0.5, q = -(ax - 15.4) * 0.5 + (y - 15) * 0.86, plane = -8 + (ax - 8) * 0.12 - (y - 12) * 0.2; if (Abs(z - plane) > Max(0.9, 0.8 * Px)) return 0; return Sq(p / 8.6) + Sq(q / 4.4) < 1 ? q > 3 ? horn1 : horn : 0; }); for (int j = 0; j < 6; j++) { double t = j / 5.0, x0 = 9 + t * 11.4, y0 = 16 + t * 4 - (j == 5 ? 3.4 : 0); Lim(s * x0, y0, -8.6 - t * 0.4, s * (x0 + 0.6 + t * 4), y0 + 6 - t * 2.4, -10.4 - t * 0.6, 1.3, 0.5, h => h > 0.7 ? horn1 : horn); } } } break;
                case 2:
                    { byte f = C(0xe4d9c2), f1 = C(0xf3ecdc), f2 = C(0xc7b99c), face = C(0x8a6f58), face1 = C(0xa88c72); Furry(0, -4, -3, 8, 9, 7, f, f1, f2, 0.62, 0.16); Lim(0, -2, -4, 0, 4, -9, 6.4, 4.6, P(f)); O(0, 5, -11, 4.2, face, 4.2, 4.6); Lim(0, 4.4, -12.4, 0, 1, -19, 3.3, 2.3, t => t > 0.7 ? face1 : face); foreach (int s in new[] { -1, 1 }) O(Side(s * 1), 1.8, -21, 0.7, black); Eyes(3.6, 5.8, -13, 1, C(0xe2a93a)); Furry(0, 9.4, -9.4, 4, 2.4, 3, f, f1, f2, 0.8, 0.2);
                      foreach (int s in new[] { -1, 1 }) { double lx = 0, ly = 0, lz = 0; int n = 26; for (int i = 0; i <= n; i++) { double t = i / (double)n, an = 1.9 - t * 6.4, r = 6.4 * (1 - t * 0.42), x = s * (3 + 7.4 * Sqrt(t)), y = 4.4 + r * Sin(an), z = -7 + r * Cos(an); if (i > 0) Lim(lx, ly, lz, x, y, z, 2.9 * (1 - t * 0.78), 2.9 * (1 - t * 0.78), P(i % 3 == 0 ? C(0x8b6d45) : horn)); lx = x; ly = y; lz = z; } Lim(s * 4, 6, -8.6, s * 8, 3.4, -8.6, 1.2, 0.6, P(face)); } } break;
                case 3:
                    { byte f = C(0x463229), f1 = C(0x614638), f2 = C(0x33241e), mz = C(0xc79f8a); Furry(0, -4, -2, 9.4, 10, 7, f, f1, f2, 0.4, 0.05); O(0, 3.6, -9.6, 6, f, 5.6, 5.4); Lim(0, 3, -11, 0, -2, -19, 4.7, 3.8, P(f)); O(0, -2.4, -20.4, 3.9, mz, 3, 2.6); foreach (int s in new[] { -1, 1 }) { O(Side(s * 1.8), -1.6, -22.6, 0.9, black); Lim(s * 4.4, 7.6, -8.6, s * 11, 8.6, -9, 2.4, 2, P(horn1)); Lim(s * 11, 8.6, -9, s * 15, 12.4, -11.4, 2, 1.3, P(horn1)); Lim(s * 15, 12.4, -11.4, s * 15.4, 18, -13.4, 1.3, 0.5, t => t > 0.45 ? black : horn1); Lim(s * 5, 5, -8, s * 11.4, 3.4, -7.6, 1.9, 0.8, P(f1)); } Furry(0, 8.4, -11, 3.6, 3, 3, f2, f1, f, 1.1, 0.3); Eyes(4.6, 4.4, -13.4, 1.1, black); F(-3, -8, -24.4, 3, -2, -21, (x, y, z) => { double r = Sqrt(x * x + Sq(y + 4.6)); return Abs(z + 22.9) < Max(0.6, 0.55 * Px) && Abs(r - 2.2) < Max(0.6, 0.72 * Px) ? gd1 : 0; }); } break;
                case 4:
                    { byte f = C(0x564739), f1 = C(0x74614e), f2 = C(0x3f342b), sn = C(0xa3766a); Furry(0, -1, -3, 8.6, 9, 7, f, f1, f2, 0.8, 0.12); Lim(0, 2, -7, 0, 0.4, -19, 6.2, 3, t => f); O(0, 0.4, -20.4, 3.1, sn, 2.8, 1.2); foreach (int s in new[] { -1, 1 }) { O(Side(s * 1.2), 0.6, -21.6, 0.7, black); Lim(s * 2.8, -1.4, -16.6, s * 5, -0.6, -18, 1.1, 1, P(bone)); Lim(s * 5, -0.6, -18, s * 5.4, 4, -18.4, 1, 0.45, P(white)); Lim(s * 3.8, 7, -7.4, s * 6.6, 13, -7.6, 2.3, 0.6, P(f1)); } Eyes(3.9, 4, -13, 0.9, C(0xc77a2a)); for (int i = 0; i < 9; i++) Lim(0, 7.4 - i * 0.2, -2 - i * 1.3, 0, 11.6 - i * 0.42, -1 - i * 1.3, 1.1, 0.5, P(f2)); } break;
                case 5:
                    { byte f = C(0x5f412a), f1 = C(0x7d5a3c), f2 = C(0x48301f), sn = C(0xa98458); Furry(0, -3, -2.6, 10.4, 10, 6.6, f, f1, f2, 0.6, 0.08); Furry(0, 3, -9, 7.4, 7, 6.4, f, f1, f2, 0.6, 0.05); O(0, 1.6, -15.4, 3.9, sn, 3, 4); O(0, 3.2, -19.2, 1.7, black, 1.3, 1.1); O(0, -1.4, -15.6, 2.6, C(0x8c3230), 1.3, 3); O(0, -3.2, -14.6, 3, sn, 1.3, 3.4); foreach (int s in new[] { -1, 1 }) { Lim(s * 1.9, 0, -18, s * 1.9, -1.8, -18.2, 0.7, 0.4, P(white)); Lim(s * 1.7, -2.6, -17.2, s * 1.7, -1, -17.4, 0.6, 0.4, P(white)); O(Side(s * 6), 9, -7, 2.5, f, 2.5, 1.4); O(Side(s * 6), 9, -8, 1.4, sn, 1.4, 0.9); } Eyes(3, 5.4, -14.2, 1, black); } break;
                case 6:
                    { byte f = C(0x7f838c), f1 = C(0xa6a9ae), f2 = C(0x5a5d66), l = C(0xd9d8d2); Furry(0, -4, -2.6, 8.4, 9.4, 6.4, f, f1, f2, 0.7, 0.14); Furry(0, 3.4, -8.4, 6, 5.6, 5.4, f, f1, f2, 0.7, 0.06); foreach (int s in new[] { -1, 1 }) { Furry(s * 4.6, 0.6, -7.4, 3.6, 4, 3.4, l, l, f1, 0.9, 0.2); Lim(s * 3.6, 7.4, -7.4, s * 4.8, 14.4, -7, 2.4, 0.4, P(f2)); Lim(s * 3.7, 7.6, -8.8, s * 4.6, 12, -8, 1.2, 0.4, P(C(0xb08a80))); } Lim(0, 3, -12, 0, 1.8, -19, 2.9, 1.9, P(f)); Lim(0, 1.2, -12, 0, 0.4, -18.4, 2.6, 1.5, P(l)); O(0, 2.8, -20.4, 1.3, black, 1.1, 1); Lim(0, -1.6, -11.4, 0, -2.8, -17, 2, 1.1, P(l)); O(0, -0.9, -15, 1.5, C(0x8c3230), 0.8, 3); foreach (int s in new[] { -1, 1 }) Lim(s * 1.3, 0, -17.8, s * 1.3, -1.8, -18, 0.6, 0.4, P(white)); Eyes(2.8, 5.2, -12.6, 1, C(0xf0bf3a)); } break;
                case 7:
                    { byte f = C(0xd0a052), f1 = C(0xe9d0a0), m = C(0x8d5426), m1 = C(0xa96c34), m2 = C(0x6b3d1b); Furry(0, 0.6, -4, 12.6, 13, 7, m, m1, m2, 0.55, 0.16); O(0, 2.6, -10.4, 6.4, f, 6.6, 5); O(0, -0.4, -15, 3.7, f1, 2.8, 3); Lim(0, 5, -13.4, 0, 1.6, -17.4, 1.9, 1.6, P(f)); O(0, 1.4, -18.4, 1.5, C(0x7c4136), 1, 0.9); O(0, -3.4, -13, 2.6, f1, 1.8, 2.4); O(0, -2, -16, 1.6, C(0x6d2a26), 0.7, 1.6); foreach (int s in new[] { -1, 1 }) { O(Side(s * 6.4), 9.4, -8.6, 2.3, f, 2.3, 1.4); O(Side(s * 6.4), 9.2, -9.6, 1.2, m2, 1.2, 0.8); } Eyes(2.9, 4.6, -14.4, 1, C(0xf0bf3a)); } break;
                case 8:
                    { byte f = c0, f1 = c1, f2 = c2; Lim(0, -6, 0, 0, 3, -8, 7, 4.8, P(f)); for (int i = 0; i < 6; i++) O(0, -8 + i * 2, -6.4 - i * 0.7, 3.4, i % 2 == 0 ? s0 : s2, 1.2, 1.4); O(0, 5.4, -10.4, 5, f, 4.6, 5.4); Lim(0, 5, -12, 0, 4, -22, 3.9, 2.5, P(f)); O(0, 5.4, -21, 2.4, f1, 1.7, 2.2); Lim(0, 0.4, -10, 0, -2.6, -20, 3, 1.7, P(f2)); O(0, 1.3, -14.6, 2.4, C(0x7c2322), 1.1, 5); foreach (int s in new[] { -1, 1 }) { O(Side(s * 1.3), 6.4, -22.8, 0.7, black); for (int j = 0; j < 4; j++) { Lim(s * (3 - j * 0.4), 2.6, -13 - j * 2.6, s * (3 - j * 0.4), 0.4, -13.2 - j * 2.6, 0.7, 0.4, P(white)); Lim(s * (2.4 - j * 0.3), -0.4 - j * 0.5, -12.6 - j * 2.2, s * (2.4 - j * 0.3), 1.4 - j * 0.5, -12.8 - j * 2.2, 0.6, 0.4, P(white)); } Lim(s * 3, 8.4, -9, s * 6, 15, -3, 2.1, 1.4, P(bone)); Lim(s * 6, 15, -3, s * 6.4, 21, -4.4, 1.4, 0.5, P(bone1)); for (int j = 0; j < 4; j++) Lim(s * 4.4, 5 - j * 2.2, -7.4, s * (10.6 - j * 1.1), 8.4 - j * 4.4, -4.4, 1.2, 0.45, P(j % 2 == 0 ? s0 : f1)); Lim(s * 2.6, 8.2, -13.4, s * 4.6, 10.4, -11, 1.1, 0.5, P(f1)); } Eyes(3.9, 6.8, -13, 1.1, Glare()); for (int i = 0; i < 6; i++) Lim(0, 9.6 - i * 1.7, -9 + i * 1.7, 0, 13 - i * 1.5, -6.6 + i * 1.7, 1.3, 0.4, P(s0)); } break;
                case 9:
                    { byte f = C(0xf1ede5), f1 = C(0xd7d0c6), pink = C(0xdcb0a8); Lim(0, -6, 0, 0, 5, -8, 6.6, 4.4, P(f)); O(0, 6.4, -10, 4.2, f, 4.4, 4.8); Lim(0, 5.6, -11.4, 0, -1.4, -19.6, 3.9, 2.7, P(f)); O(0, -2, -20.4, 2.7, pink, 2.2, 1.9); foreach (int s in new[] { -1, 1 }) { O(Side(s * 1.2), -1, -22, 0.7, black); Lim(s * 2.6, 9.4, -8.6, s * 3.6, 14, -8, 1.5, 0.5, P(f)); } Eyes(3.7, 6.2, -12.6, 1.1, C(0x2f3f66)); for (int i = 0; i < 12; i++) { double t = i / 11.0; O(Side(0.6 + 1.6 * Sin(i * 1.7)), 11 - t * 20 + 1.2 * Sin(i * 2.0), -7.4 + t * 6, 2.4, i % 3 == 0 ? c2 : i % 3 == 1 ? c0 : c1, 2.6, 2.2); O(Side(5.2 + Sin(i) * 0.7), 6 - t * 17, -5 + t * 3, 1.9, i % 2 == 0 ? c0 : c1, 2.6, 1.8); } Furry(0.4, 9.6, -12.4, 2.2, 2.4, 2, c0, c1, c2, 1.4, 0.3); int n = 14; for (int i = 0; i < n; i++) { double t = i / (double)n, t1 = (i + 1.0) / n; Lim(0, 9.6 + t * 15, -12.6 - t * 5.4, 0, 9.6 + t1 * 15, -12.6 - t1 * 5.4, 1.8 * (1 - t * 0.8), 1.8 * (1 - t1 * 0.8), P(i % 2 == 0 ? gd : gd1)); } } break;
                case 10: case 11:
                    if (k == 10) { F(-6, -14, -9, 6, 9, 0, (x, y, z) => { double w = y > 4 ? 4.6 * Sqrt(Max(0, 1 - Sq((y - 4) / 5))) : 4.6 - (4 - y) * 0.165, d = y > 4 ? 6.6 * Sqrt(Max(0, 1 - Sq((y - 4) / 5))) : 6.6 - (4 - y) * 0.16, ax = Abs(x); if (ax > w || -z > d * Sqrt(Max(0, 1 - Sq(ax / (w + 0.01)) * 0.7))) return 0; double e = Sq((ax - 3.1) / 1.7) + Sq((y - 2.4) / 1.8); if (e < 1) return z < -2.4 ? black : bone1; if (ax < 1.3 - Abs(y + 6.4) * 0.24 && y < -3) return black; return y < -11.6 ? ax < 0.4 || Frac(x * 0.6) < 0.3 ? bone1 : white : e < 1.7 || ax < 0.5 && y > 1 ? bone1 : bone; }); Antlers(7.4, -3.4, 1.16, horn, horn1); }
                    else { O(0, 1, -2, 4, lea, 3.4, 3); O(0, 2.4, -4, 2.8, C(0x9a6a40), 2.4, 2); Antlers(2.4, -4, 1.3, horn, horn1); } break;
                case 12:
                    { byte b0 = C(0x5f6e3c), b1 = C(0x82914f), b2 = C(0x46532d), be = C(0xe6dcb8), fin = C(0xa2552f); F(-25, -9, -9, 24, 10, 0, (x, y, z) => { double t = (x + 20) / 40, ry = 4.9 * Pow(Max(0, Sin(Clamp(t, 0, 1) * PI * 0.92 + 0.08)), 0.55) * (t > 0.72 ? 1 - (t - 0.72) * 2.0 : 1), rz = ry * 0.72; bool tail = x < -17 && Abs(y) < (-17 - x) * 1.1 + 1.6 && Abs(y) > (-19.4 - x) * 0.9 && Abs(z + 3) < Max(0.7, 0.6 * Px); if (tail) return Frac(y * 0.4) < 0.3 ? b2 : fin; bool dorsal = x > -13 && x < -5 && y > 0 && y < 4 + (x + 13) * 0.5 && Abs(z + 3) < Max(0.7, 0.6 * Px), belly = x > -12 && x < -6 && y < 0 && -y < 4 + (x + 12) * 0.5 && Abs(z + 3) < Max(0.7, 0.6 * Px), pec = x > 3 && x < 8 && y < -1 && -y < 7.4 - (x - 3) * 0.8 && Abs(z + 4.6) < Max(0.7, 0.6 * Px); double q = t < 0 || t > 1 || ry <= 0 ? 9 : Sqrt(Sq(y / ry) + Sq((z + 3) / rz)); if (q > 1) return dorsal || belly || pec ? Frac(x * 0.4) < 0.3 ? b2 : fin : 0; if (x > 10 && Abs(y + 0.8) < 0.5 && z < -2) return black; if (y < -ry * 0.34) return be; return Noise(x * 0.42 + 60, y * 0.7 + 60, seed) > 0.62 ? b1 : y > ry * 0.6 ? b2 : b0; }); O(Side(12.6), 1.9, -5.4, 1.1, gd1); O(Side(12.6), 1.9, -6.2, 0.6, black); for (int i = 0; i < 4; i++) Lim(12 + i * 1.8, -0.6, -4.6 + i * 0.4, 12 + i * 1.8, -1.8, -4.8 + i * 0.4, 0.5, 0.4, P(white)); } break;
            }
        }

        // ---- what things hang on, lie in and stand beside ----
        bool apart;                                                                 // pieces hang on the wall, each by itself
        int Back(int usual) => board > 0 ? board - 1 : usual;                       // 0 nothing, 1 planks, 2 rails, 3 cloth, 4 stone, 5 plaque
        double Skin(double v) => (Floor(v * u + 1e-9) + 0.5) / u;                    // the middle of the first voxel of a box drawn by F from there
        double Front(int style) => style == 0 ? 0 : style == 3 ? -1 : -2;
        void Slab(int style, double hw, double y0, double y1, params double[] rails)
        {
            double one = Px * 1.001;
            if (style == 0) apart = true;
            else if (style == 1)
            {
                int m = Max(3, (int)Round(2 * hw / Max(5.4, 4 * Px))); if (m % 2 == 0) m++; double pw = 2 * hw / m;
                F(-hw, y0, -1.9, hw, y1, 0, (x, y, z) => { double t = (Abs(x) + pw / 2) / pw; int i = (int)Floor(t); return Frac(t) * pw < one ? D[2] : W[(i * 2 + 1) % 3]; });
                double e = 2.6; Bx(-hw - e, y0 - e, -3, hw + e, y0, 0, D[1]); Bx(-hw - e, y1, -3, hw + e, y1 + e, 0, D[1]); foreach (int s in new[] { -1, 1 }) { Bx(s > 0 ? hw : -hw - e, y0 - e, -3, s > 0 ? hw + e : -hw, y1 + e, 0, D[0]); foreach (double y in new[] { y0 - e, y1 }) { Bx(s > 0 ? hw - 1.4 : -hw - e, y - (y < y1 ? 0 : 1.4), -3.6, s > 0 ? hw + e : -hw + 1.4, y + e + (y < y1 ? 1.4 : 0), -2, gd2); O(Side(s * (hw + e / 2)), y + e / 2, -3.6, 0.9, gd1); } }
            }
            else if (style == 2) { apart = rails.Length > 1; foreach (double r in rails) { Bx(-hw, r - 2.6, -2, hw, r + 1.2, 0, W[1]); foreach (int s in new[] { -1, 1 }) O(Side(s * (hw - 2.4)), r - 0.7, -2.2, 1.2, gd); } }
            else if (style == 3)
            {
                R(-hw - 3, y1 + 2, -1.2, hw + 3, y1 + 2, -1.2, 1.1, 1.1, gd); foreach (int s in new[] { -1, 1 }) O(Side(s * (hw + 4)), y1 + 2, -1.2, 2, gd1);
                F(-hw, y0 - 3, -2, hw, y1 + 2, 0, (x, y, z) => { double f = Sin(x * 0.5), ax = Abs(x); if (z < -1.2 - 0.6 * f && -1.2 - 0.6 * f < -Px * 0.5) return 0; if (y < y0) return Mod((int)Floor(ax / Px + 0.5), 2) == 0 ? gd : 0; if (y < y0 + 1.2) return gd2; return ax > hw - 3.4 && ax < hw - 1.6 || y < y0 + 4.6 && y > y0 + 2.8 ? s0 : f > 0.5 ? c1 : f < -0.5 ? c2 : c0; });
            }
            else if (style == 4)
            {
                double ch = Max(6.4, 5 * Px), bw = ch * 2; F(-hw - 1, y0 - 1, -2, hw + 1, y1 + 1, 0, (x, y, z) => { int row = (int)Floor((y - y0 + 1) / ch); double t = (x + hw + 400 * bw) / bw + (row & 1) * 0.5; if (Frac((y - y0 + 1) / ch) * ch < one || Frac(t) * bw < one) return z < -2 + Px ? 0 : stone2; double h = Any((int)Floor(t), row); return h > 0.72 ? stone1 : h < 0.24 ? stone2 : stone; });
            }
            else
            {
                double e = 2.4, w = hw + e, a0 = y0 - e, a1 = y1 + e, r = Min(w, (a1 - a0) / 2) * 0.3; bool In(double x, double y) => Abs(x) <= w && y >= a0 && y <= a1 && Sqrt(Sq(w - Abs(x)) + Sq(Min(y - a0, a1 - y))) >= r;
                bool Near(double x, double y, double d) { for (int j = 0; j < 8; j++) if (!In(x + Cos(j * PI / 4) * d, y + Sin(j * PI / 4) * d)) return true; return false; }
                F(-w, a0, -2.8, w, a1, 0, (x, y, z) => !In(x, y) ? 0 : Near(x, y, Max(1.8, one)) ? D[1] : z < -1.9 ? 0 : Near(x, y, Max(3, 2.4 * Px)) ? gd : W[1]);
            }
        }
        void Peg(double x, double y, double from, double to) { Bx(x - 0.75, y - 1.5, to, x + 0.75, y, from, iron1); Bx(x - 0.75, y, to, x + 0.75, y + 0.9, to + 1, iron1); }
        static bool Up(int k) => Class(k) != 'b';
        /// <summary>n weapons of the time in rows, in each row the longest in the middle.</summary>
        int[][] Lines(int n, int most, bool far)
        {
            int m = (n + most - 1) / most, at = 0; var o = new int[m][];
            for (int r = 0; r < m; r++) { int c = (n - at + m - r - 1) / (m - r), mid = (c - 1) / 2; var ks = new int[c]; for (int i = 0; i < c; i++) ks[i] = Pick(at + i, far); Array.Sort(ks, (p, q) => Long(p) != Long(q) ? Long(q).CompareTo(Long(p)) : p.CompareTo(q)); o[r] = new int[c]; for (int i = 0; i < c; i++) o[r][mid + (i % 2 == 1 ? (i + 1) / 2 : -i / 2)] = ks[i]; at += c; }
            return o;
        }
        (double all, double above, double below) Measure(int[] ks, double gap)
        {
            double all = -gap, above = 0, below = 0; foreach (int k in ks) { var r = Reach(k, Up(k)); var w = Draw(k); double h = Hold(k); all += r.hi - r.lo + gap; above = Max(above, Up(k) ? w.Top - h : h - w.Low); below = Max(below, Up(k) ? h - w.Low : w.Top - h); }
            return (all, above, below);
        }
        /// <summary>Weapons side by side, all carried at the height y: blades with the point down, everything with a head upright.</summary>
        void Hang(int[] ks, double y, double z, double gap, Action<double, int> carry)
        {
            double x = -Measure(ks, gap).all / 2; foreach (int k in ks) { var r = Reach(k, Up(k)); double c = Low(x - r.lo); carry?.Invoke(c, k); Arm(k, c, y, z, 0, Up(k) ? 1 : -1, 0, Hold(k)); x += r.hi - r.lo + gap; }
        }
        void Hooks(double c, int k, double y, double from, double z) { var e = Wide(k, Up(k) ? Hold(k) - 1 : Hold(k) + 1, Up(k)); foreach (double q in new[] { e.lo - 0.95, e.hi + 0.95 }) Peg(c + q, y, from, z - 1.5); }
        void Arrow(double x, double y, double z, double dx, double dy, double dz, double len, byte feather) { double l = len / Sqrt(dx * dx + dy * dy + dz * dz); dx *= l; dy *= l; dz *= l; R(x, y, z, x + dx, y + dy, z + dz, 0.45, 0.45, W[1]); R(x + dx * 0.72, y + dy * 0.72, z + dz * 0.72, x + dx * 0.95, y + dy * 0.95, z + dz * 0.95, 1.2, 1.2, feather, true); }
        void Quiver(double x, double y, double z, double h, int arrows)
        {
            for (int j = 0; j < arrows; j++) { double an = j * 2.4 + 0.6, r = j == 0 ? 0 : 2.1; Arrow(x + Cos(an) * r, y + h - 5, z + Sin(an) * r, Cos(an) * 0.05 * (j > 0 ? 1 : 0), 1, Sin(an) * 0.05, 12 + 1.6 * Any(j, 5), j % 3 == 0 ? s0 : j % 3 == 1 ? white : c1); }
            L(x, y, z, new[] { 0, 2.5, 1, 3, h - 2, 3.7, h, 3.9 }, lea, 0, (yy, t) => yy < 1.6 || yy > h - 1.8 ? gd : yy > h - 5.4 && yy < h - 3.4 ? c0 : yy > h * 0.42 && yy < h * 0.42 + 1 ? lea1 : lea); O(x, y + h, z, 3.1, black, 0.6, 3.1);
        }
        void Candle(double x, double y, double z, double h) { L(x, y, z, new[] { 0, 2.4, 0.8, 2.4, 0.9, 0.9, 3.4, 0.8, 3.5, 1.9, 4.4, 1.9 }, gd); L(x, y + 4.4, z, new[] { 0, 1.0, h, 1.0 }, wax); O(x, y + 4.4 + h + 1.2, z, 0.9, flame, 1.6, 0.9); }
        void Drum(double x, double y, double z) { L(x, y, z, new[] { 0, 7.4, 1.4, 7.4, 1.5, 6.8, 9.5, 6.8, 9.6, 7.4, 11, 7.4 }, c0, 0, (yy, t) => { if (yy < 1.5 || yy > 9.5) return gd; double f = Frac(t / (2 * PI) * 6 + 0.5); return yy - 1.5 > 8 * (1 - Abs(f * 2 - 1)) ? s0 : c0; }); L(x, y, z, new[] { 11 - Px, 6.3, 11, 6.3 }, white); }
        void Balls(double x, double y, double z, double r) { double d = r * 1.98; for (int i = 0; i < 3; i++) for (int j = 0; j <= i; j++) O(x + (j - i / 2.0) * d, y + r, z + (i - 1.34) * d * 0.87, r, i == 0 || j == 1 ? iron1 : iron); O(x, y + r * 2.6, z, r, iron1); }
        void Knob(double x, double y, double z, double r) => L(x, y, z, new[] { 0, r * 0.8, r * 0.3, r * 0.8, r * 0.5, r * 0.4, r * 0.9, r * 0.8, r * 1.5, r, r * 2.1, r * 0.8, r * 2.6, r * 0.3, r * 3, 0.1 }, gd1);
        /// <summary>A helmet and a shield beside a rack: hw is where the rack ends.</summary>
        void Beside(double hw, double top, double z, double front)
        {
            if (!things) return; int sh = ShieldKind(), hk = HelmetKind(); if (sh >= 0) Shield(sh, -hw - ShieldSize[sh * 4] * 0.42, ShieldSize[sh * 4 + 1] / 2, front, 1, 0, 0.13);
            if (hk > 1) { L(hw, top - 1, z, new[] { 0, 2.6, 1.4, 2.6, 1.5, 1.7, 10, 1.7 }, D[0]); Helm(hk, hw, top + 8.4, z, 0.9, W[1], c0, c1); }
        }

        // ---- on the wall ----
        void OnWall()
        {
            var rows = Lines(count, 8, false); double y = 3.4, hw = 0, gap = 2.6; var line = new double[rows.Length]; int style = Back(1);
            for (int r = rows.Length - 1; r >= 0; r--) { var m = Measure(rows[r], gap); line[r] = y + m.below; y = line[r] + m.above + 4; hw = Max(hw, m.all / 2 + 3.4); }
            var rails = new List<double>(); foreach (double l in line) { rails.Add(l); rails.Add(l - Min(16, line[line.Length - 1] * 0.6)); }
            Slab(style, hw, 0, y - 0.6, rails.ToArray()); double z = Front(style) - 2.3; for (int r = 0; r < rows.Length; r++) { double l = line[r]; Hang(rows[r], l, z, gap, (c, k) => Hooks(c, k, l, Front(style), z)); }
        }
        void Laid()
        {
            int n = count, cols = 1 + (n - 1) / 8, per = (n + cols - 1) / cols, style = Back(1); double len = 0; var ks = new int[n]; for (int i = 0; i < n; i++) { ks[i] = Pick(i); len = Max(len, Draw(ks[i]).Top - Draw(ks[i]).Low); }
            double gap = 3.2, cw = len + 5, hw = cols * cw / 2 + 0.6, high = 0; bool Edge(int k) => Class(k) == 'b' || Class(k) == 'g'; double Tall(int c) { double h = 3; for (int i = c * per; i < Min(n, c * per + per); i++) h += Draw(ks[i]).Hi - Draw(ks[i]).Lo + gap; return h; }
            for (int c = 0; c < cols; c++) high = Max(high, Tall(c)); double z = Front(style) - 2.3; var rails = new List<double>();
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1) Slab(style, hw, 0, high, rails.ToArray());
                for (int c = 0; c < cols; c++)
                {
                    double x = ((cols - 1) / 2.0 - c) * cw, y = high - (high - Tall(c)) / 2 - 3;
                    for (int i = c * per; i < Min(n, c * per + per); i++)
                    {
                        int k = ks[i]; var w = Draw(k); bool left = (i - c * per + c) % 2 == 1, up = Edge(k); double dir = left ? 1 : -1, lo = up ? w.Lo : -w.Hi, hi = up ? w.Hi : -w.Lo, mid = (w.Top + w.Low) / 2, at = Low(y - hi); y = at + lo - gap;
                        double p0 = Class(k) == 'b' ? Hold(k) + 1.6 : (w.Top - w.Low) * 0.2, p1 = Class(k) == 'b' ? Hold(k) + (w.Top - Hold(k)) * 0.55 : Class(k) == 'h' || Class(k) == 'p' ? Hold(k) - 2.4 : (w.Top - w.Low) * 0.72;
                        if (pass == 0) { if (c == 0) rails.Add(at + lo - 0.4); continue; }
                        foreach (double p in new[] { p0, p1 }) Peg(x + dir * (p - mid), at + Min(Wide(k, p, !up).lo, -0.5 * Px), Front(style), z - 1.5);
                        Arm(k, x, at, z, dir, 0, 0, mid, 0, 0, -1, up ? !left : left);
                    }
                }
            }
        }

        // ---- racks ----
        void Post(double x, double z, double top, double w = 3) { Bx(x - w / 2, 0, z - w / 2, x + w / 2, top, z + w / 2, D[0]); Knob(x, top, z, w * 0.62); }
        void Shoe(double x, double z0, double z1, double w = 4) => F(x - w / 2, 0, z0, x + w / 2, 3.4, z1, (X, Y, Z) => Y > 1.6 && (Z < z0 + (Y - 1) * 1.4 || Z > z1 - (Y - 1) * 1.4) ? 0 : D[1]);
        void Rack()
        {
            var rows = Lines(count, 8, false); int m = rows.Length; double gap = 2.2, hw = 0, b = 0; foreach (var q in rows) { var s = Measure(q, gap); hw = Max(hw, s.all / 2 + 1.8); b = Max(b, s.below); }
            double zr = 8.6, y0 = 4.6 + b, px = hw + 1.4;
            for (int r = m - 1; r >= 0; r--)
            {
                double z = r * zr, y = y0 + r * 10, low = y0 * 0.36 + r * 10; Bx(-hw, y - 2.8, z - 1.8, hw, y, z + 3, W[1]); Bx(-hw, y - 0.9, z - 2.3, hw, y - 0.9 + 0.01, z - 1.7, gd); Bx(-hw, low - 2.4, z - 1.8, hw, low, z + 3, W[1]);
                Hang(rows[r], y, z, gap, (c, k) =>
                {
                    foreach (double at in new[] { y, low }) { double p = Up(k) ? Hold(k) - (y - at) - 1 : Hold(k) + (y - at) + 1; var w = Draw(k); if (p > w.Top + 1 || p < w.Low - 1) continue; double lo = 9, hi = -9; for (double q = p - 1; q <= p + 3; q += 1) { var e = Wide(k, Up(k) ? q : q - 1, Up(k)); lo = Min(lo, e.lo); hi = Max(hi, e.hi); } Bx(c + Max(lo, -4) - 0.5, at - 3, z - 2.6, c + Min(hi, 4) + 0.5, at + 0.01, z + 0.9, 0); }
                });
                foreach (int s in new[] { -1, 1 }) Post(s * px, z + 0.6, y + 3.4);
            }
            foreach (int s in new[] { -1, 1 }) { Shoe(s * px, -8, (m - 1) * zr + 9); if (m > 1) R(Side(s * px), y0, 0.6, Side(s * px), y0 + (m - 1) * 10, (m - 1) * zr + 0.6, 1.3, 1.3, D[2]); }
            Beside(px, y0 + 3.4, 0.6, -5.6);
        }
        void Poles()
        {
            var rows = Lines(count, 10, true); int m = rows.Length; double gap = 2.4, hw = 0, least = 99; foreach (var q in rows) { double all = -gap; foreach (int k in q) { var r = Reach(k, true); all += r.hi - r.lo + gap; least = Min(least, Long(k)); } hw = Max(hw, all / 2 + 1.2); }
            double yb = Clamp(least * 0.56, 12, 31), dz = 7.4, back = (m - 1) * dz + 6;
            for (int r = 0; r < m; r++) { double z = r * dz; Bx(-hw - 1.4, 0, r == 0 ? -4.8 : z - 3.7, hw + 1.4, 3 + r * 5, back, D[1]); Bx(-hw - 1.4, 3 + r * 5, r == 0 ? -4.8 : z - 3.7, hw + 1.4, 5 + r * 5, r == 0 ? -3.4 : z - 2.4, W[1]); }
            for (int r = m - 1; r >= 0; r--)
            {
                double z = r * dz, f = 3 + r * 5, y = yb + r * 5; Bx(-hw, y - 2, z + 1.4, hw, y + 1.6, z + 3.8, W[1]); if (r == m - 1) F(-hw, y + 1.6, z + 1.6, hw, y + 8, z + 3.6, (x, Y, Z) => { double h = 4.6 * (1 - Sq(x / hw)) + 0.7 * Cos(x / hw * PI * 4); return Y - y - 1.6 < h ? Y - y - 1.6 > h - Max(1, Px) ? gd : W[0] : 0; });
                double at = -(Sum(rows[r], gap)) / 2; foreach (int k in rows[r]) { var e = Reach(k, true); double c = Low(at - e.lo); at += e.hi - e.lo + gap; var w = Wide(k, y - f, true); foreach (double q in new[] { Max(w.lo, -4) - 0.9, Min(w.hi, 4) + 0.9 }) Bx(c + q - 0.55, y - 0.9, z - 1.6, c + q + 0.55, y + 0.5, z + 1.4, iron1); L(c, f, z, new[] { 0, 2.1, 1.4, 2.1 }, iron); Arm(k, c, f, z, 0, 1, 0, Draw(k).Low); }
            }
            foreach (int s in new[] { -1, 1 }) { double z = (m - 1) * dz + 2.6; Bx(s * (hw + 1) - 1.5, 0, z - 1.5, s * (hw + 1) + 1.5, yb + (m - 1) * 5 + 5, z + 1.5, D[0]); Knob(s * (hw + 1), yb + (m - 1) * 5 + 5, z, 1.9); }
            int sh = ShieldKind(); if (things && sh >= 0) Shield(sh, 0, 5.4 + ShieldSize[sh * 4 + 1] * 0.33, -2, 0.62, 0, 0);
        }
        double Sum(int[] ks, double gap) { double all = -gap; foreach (int k in ks) { var r = Reach(k, true); all += r.hi - r.lo + gap; } return all; }
        void Round_()
        {
            int n = count; var ks = new int[n]; double wide = 0; for (int i = 0; i < n; i++) { ks[i] = Pick(i); var e = Reach(ks[i], Up(ks[i])); wide = Max(wide, e.hi - e.lo); } var s = Measure(ks, 0); double r = Max(9.6, n * (wide * 0.86 + 1.2) / (2 * PI)), y = 6 + s.below, foot = Max(12, r + 2.6);
            L(0, 0, 0, new[] { 0, foot, 1.8, foot, 1.9, foot - 1.6, 3.4, foot - 1.6 }, D[1], 0, (yy, t) => yy < 1.8 ? D[1] : W[1]); L(0, 0, 0, new[] { 3.4, 5, 5, 3.4, 8, 2.4, y * 0.6, 2, y - 4, 2.4, y - 2, 3.4, y + 1, 3.4, y + 3, 2.2, y + 8, 1.8 }, W[0]);
            void Wheel(double at) => F(-r - 1.2, at - 2, -r - 1.2, r + 1.2, at, r + 1.2, (X, Y, Z) => { double q = Sqrt(X * X + Z * Z); if (q > r + 1.2) return 0; if (q > r + 1.2 - Max(0.8, Px)) return gd; if (q > r - 2.4 || q < 4.4) return W[1]; double an = Frac(Atan2(Z, X) / (2 * PI) * 8 + 0.5) - 0.5; return Abs(an) * q * 2 * PI / 8 < 1.1 ? W[2] : 0; });
            Wheel(y); Wheel(y * 0.36); for (int i = 0; i < n; i++) { double an = 2 * PI * i / n - PI / 2, c = Cos(an), q = Sin(an); bool up = Up(ks[i]); Arm(ks[i], c * r, y, q * r, 0, up ? 1 : -1, 0, Hold(ks[i]), c, 0, q); }
            int hk = HelmetKind(); if (things && hk > 1) Helm(hk, 0, y + 9, 0, 1, W[1], c0, c1); else Knob(0, y + 8, 0, 3);
        }
        void Barrel()
        {
            int n = count; double top = 25, rm = Max(9.4, 6 + n * 0.42); double[] p = { 0, rm, 6, rm + 1.4, 12.5, rm + 2, 19, rm + 1.4, top, rm }; int staves = Max(10, (int)(2 * PI * rm / Max(3.6, 3 * Px)));
            L(0, 0, 0, p, W[0], 0, (y, t) => y > 3 && y < 5 || y > 9 && y < 10.6 || y > 15 && y < 16.6 || y > 20.6 && y < 22.6 ? iron : W[Mod((int)Floor((t / (2 * PI) + 1) * staves), 3)]); L(0, 0, 0, new[] { 14, rm - 1.6, top + 0.5, rm - 1.6 }, 0); O(0, 14, 0, rm - 1.4, straw2, 2.4, rm - 1.4); F(-rm, 12, -rm, rm, 20, rm, (x, y, z) => { double q = Sqrt(x * x + z * z); return q < rm - 1.5 && y < 16 + 2.4 * Noise(x * 0.8 + 30, z * 0.8 + 30, seed) ? Noise(x * 1.1 + 9, z * 0.7 + 9, seed + 2) > 0.5 ? straw : straw2 : 0; });
            for (int i = 0; i < n; i++)
            {
                int k = Pick(i); var w = Draw(k); bool up = Up(k); double an = 2 * PI * (i + 0.15 + 0.4 * Any(i, 1)) / n - PI / 2, lean = n == 1 ? 0.10 : i % 2 == 0 ? 0.24 + 0.18 * Any(i, 2) : 0.06 + 0.12 * Any(i, 2), rr = n == 1 ? 1 : (rm - 3.2) * (i % 2 == 0 ? 1 : 0.5), c = Cos(an), q = Sin(an), len = w.Top - w.Low, at = up ? Min(len * 0.4, 14) : Max(w.Top - 14, w.Low + len * 0.62), sg = up ? 1 : -1;
                double nx = 0.5 * (Any(i, 3) - 0.5), ax = c * lean, az = q * lean; Arm(k, c * rr, top - 2, q * rr, sg * ax, sg, sg * az, at, nx, 0, -1);
            }
            if (!things) return; int sh = ShieldKind(); if (sh >= 0) Shield(sh, -rm - ShieldSize[sh * 4] * 0.26, ShieldSize[sh * 4 + 1] / 2, -rm + 0.4, 1, 0, 0.22); if (era == 6 || era == 7 || era == 0) Balls(rm + 6.4, 0, -4, 2.7);
        }
        void Crate()
        {
            int n = count; double hw = 27, hd = 11, h = 14; double plank = Max(4.6, 4 * Px);
            for (int i = 0; i < n; i++) hw = Max(hw, (Draw(Pick(i)).Top - Draw(Pick(i)).Low) / 2 + 2.4); hd = Max(hd, 4 + n * 1.5);
            void Plank(double x0, double y0, double z0, double x1, double y1, double z1, bool flat) => F(x0, y0, z0, x1, y1, z1, (x, y, z) => { double t = (flat ? z - z0 : y - y0) / plank; return Frac(t) * plank < Px * 1.001 && t > 0.2 ? D[2] : W[1 + Mod((int)Floor(t), 2)]; });
            Plank(-hw, 0, -hd, hw, h, -hd + 1.6, false); Plank(-hw, 0, hd - 1.6, hw, h, hd, false); Plank(-hw, 0, -hd, -hw + 1.6, h, hd, false); Plank(hw - 1.6, 0, -hd, hw, h, hd, false); Bx(-hw, 0, -hd, hw, 1.6, hd, D[1]);
            foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) { double x = s * (hw - 2.4), z = f * (hd + 0.4); Bx(x - 2, 0, z - 0.8, x + 2, h + 0.6, z + 0.8, D[0]); foreach (double y in new[] { 2.4, h - 2.4 }) O(Side(x), y, f * (hd + 1.2), 0.8, iron1); }
            foreach (int s in new[] { -1, 1 }) { R(Side(s * (hw + 0.6)), h - 4, -3.4, Side(s * (hw + 0.6)), h - 4, 3.4, 0.8, 0.8, cord); }
            F(-hw + 1.6, 1.6, -hd + 1.6, hw - 1.6, h + 3, hd - 1.6, (x, y, z) => { double t = h - 3.4 + 3.2 * Noise(x * 0.32 + 40, z * 0.32 + 40, seed) + 1.4 * (1 - Sq(z / hd)); return y > t ? 0 : Noise(x * 0.8 + 60, z * 1.4 + 60, seed + 1) > 0.52 ? straw : y > t - 1.4 ? straw1 : straw2; });
            for (int i = 0; i < n; i++) { int k = Pick(i); var w = Draw(k); double z = n == 1 ? 0 : (hd - 4.4) * (2.0 * i / (n - 1) - 1), an = (Any(i, 7) - 0.5) * 0.24, dir = i % 2 == 0 ? 1 : -1; Arm(k, 0, h + 0.6 + (i % 2) * 1.2, z, dir * Cos(an), 0.02, dir * Sin(an), (w.Top + w.Low) / 2, 0, 1, 0, false); }
            // the lid leans behind
            double lz = hd + 1.4, tall = 2 * hd + 2; F(-hw - 1, 0, lz, hw + 1, tall, lz + 9, (x, y, z) => { double back = lz + 6 - y * 6 / tall; if (z < back || z > back + Max(1.7, 1.6 * Px)) return 0; double t = y / plank; return Abs(Abs(x) - hw * 0.62) < 2.2 && z < back + Px ? D[0] : Frac(t) * plank < Px && t > 0.2 ? D[2] : W[1 + Mod((int)Floor(t), 2)]; });
            if (!things) return; var coat = Arms(0); int fig = coat.Figure; if (fig > 0) { int m = Max(7, I(11 * u)); if (m % 2 == 0) m++; var pic = Print(fig, m); double sz = m / u; double face = Skin(-hd); F(-sz / 2, (h - sz) / 2, -hd - 0.4, sz / 2, (h + sz) / 2, -hd + 1, (x, y, z) => { int c = (int)Floor((0.5 - x / sz) * m), r = (int)Floor((0.5 - (y - h / 2) / sz) * m); return Abs(z - face) < 0.4 * Px && c >= 0 && r >= 0 && c < m && r < m && pic[r, c] == 'a' ? iron : 0; }); }
        }
        void Pyramid()
        {
            int n = Max(3, count), k = a["weapon"] > 0 ? a["weapon"] - 1 : era == 6 || era == 7 ? Id(Weapons, "Musket") : seed == 1 ? Id(Weapons, "Spear") : Pick(0, true); var w = Draw(k); double len = w.Top - w.Low, meet = Class(k) == 'g' ? len * 0.70 : len * 0.66, r = Max(10, 9 + n * 0.9);
            for (int i = 0; i < n; i++) { double an = 2 * PI * (i + 0.5) / n - PI / 2, c = Cos(an), q = Sin(an), t = 1.5 + n * 0.12, dx = -c * r - q * t, dz = -q * r + c * t; Arm(k, c * r, 0.4, q * r, dx, meet, dz, w.Low, c, 0.2, q); }
            double rope = 2 + n * 0.24; L(0, 0, 0, new[] { meet - 2.4, rope, meet - 0.4, rope + 0.5, meet + 1.6, rope }, cord, 0, (y, t) => Frac(y * 0.6 + t) < 0.34 ? straw2 : cord);
            if (!things) return; int sh = ShieldKind(), hk = HelmetKind(); double lean = r / meet; if (sh >= 0) { double hh = ShieldSize[sh * 4 + 1] / 2; Shield(sh, 0, hh, -r - 0.6 + hh * lean * 0.7, 1, 0, lean); }
            if (hk > 1) Helm(hk, r + 9.4, 0, -5, 1, 0, c0, c1); if (era == 6 || era == 7 || era == 0) { Drum(-r - 10.4, 0, -3); if (era != 0) Balls(-r - 4, 0, -14, 2.6); }
        }

        // ---- trophies of arms ----
        static double Spread(int j, int pairs) => (pairs == 1 ? 42 : (34 - 4 * Min(pairs, 6)) + j * (22 + 7.0 * Min(pairs, 6)) / (pairs - 1)) * PI / 180;
        void Crossed()
        {
            int n = Max(1, count), pairs = n / 2, sh = ShieldKind(), hk = a["helmet"] > 1 ? HelmetKind() : 0, style = Back(0); double z = Front(style) - 1.2, far = 0, step = 1.35; var ks = new int[pairs + 1]; for (int j = 0; j <= pairs; j++) ks[j] = Pick(j);
            double Size(int k) => Clamp(46 / Long(k), 1, 1.7); for (int j = 0; j < pairs + n % 2; j++) far = Max(far, Long(ks[j]) * Size(ks[j]) * 0.56); if (style > 0) { double hw = far * (style == 5 ? 0.92 : 0.86) + 2; Slab(style, hw, -hw, hw, hw * 0.5, -hw * 0.4); } double shs = 0.92;
            if (n % 2 == 1) { int k = ks[pairs]; Arm(k, 0, 0, z, 0, 1, 0, Long(k) * 0.52, 0, 0, -1, false, Size(k)); z -= step; }
            for (int j = pairs - 1; j >= 0; j--) { int k = ks[j]; double an = Spread(j, pairs), c = Cos(an), s = Sin(an), m = Size(k); Arm(k, 0, 0, z, s, c, 0, Long(k) * 0.56, 0, 0, -1, false, m); z -= step; Arm(k, 0, 0, z, -s, c, 0, Long(k) * 0.56, 0, 0, -1, true, m); z -= step; }
            double hh = sh >= 0 ? ShieldSize[sh * 4 + 1] / 2 * shs : 4;
            if (things && sh >= 0)
            {
                // a ribbon under the shield
                double y0 = -hh - 8.4, rw = 9.6, th = 4; F(-rw - 7, y0 - 6, z - 3.4, rw + 7, y0 + 10, z + 2, (x, y, zz) => { double ax = Abs(x), c = y0 + 5 * Sq(ax / rw), d = z - 1.2 - 1.6 * Cos(ax / rw * PI / 2); if (ax <= rw && Abs(y - c) < th / 2 && Abs(zz - d) < Max(0.7, 0.6 * Px)) return Abs(y - c) > th / 2 - Max(0.8, Px) ? s0 : c0; double e = c - 2.6; return ax > rw - 4 && ax < rw + 4.4 - 2 * (1 - Abs(y - e) / (th / 2)) && Abs(y - e) < th / 2 && zz > z - 0.9 - Px * 0.5 && zz < z + 0.5 ? c2 : 0; }); Bx(-1.2, y0, z - 3, 1.2, -hh - 0.4, z + 1, D[0]); Bx(-1.2, -hh - 0.4, z + 0.4, 1.2, -hh * 0.5, z + 1.6, D[0]);
            }
            if (sh >= 0) { Bx(-2, -2, z, 2, 2, Front(style), D[0]); Shield(sh, 0, 0, z + 0.4, shs); } else { O(0, 0, z + 0.6, 4, gd, 4, 1.6); O(0, 0, z - 0.6, 2.2, gd1, 2.2, 1.4); O(0, 0, z - 1.8, 1, gem, 1, 1); }
            if (hk > 1) Helm(hk, 0, hh - 1, z - 3, 0.92, black, c0, c1);
        }
        void Star()
        {
            int n = Max(3, count), k0 = Pick(0), k1 = n % 2 == 0 ? Pick(1) : k0, sh = a["shield"] == 1 ? -1 : a["shield"] > 1 ? a["shield"] - 2 : -2, style = Back(0); double Len(int k) => Draw(k).Top - Draw(k).Low; double scale = Clamp(40 / Max(Len(k0), Len(k1)), 1, 1.5), w = 0; foreach (int k in new[] { k0, k1 }) w = Max(w, (Draw(k).Hi - Draw(k).Lo) * scale);
            double r0 = Max(9.5, n * w * 0.88 / (2 * PI) - 7), far = r0 + Max(Len(k0), Len(k1)) * scale, z = Front(style) - 1; if (style > 0) { double hw = far + 1; Slab(style, hw, -hw, hw, hw * 0.55, -hw * 0.5); if (style == 2) Bx(-2.4, -hw * 0.5 - 2, -2, 2.4, hw * 0.55, 0, W[0]); }
            F(-r0 - 2, -r0 - 2, z - 0.4, r0 + 2, r0 + 2, z + 1, (x, y, zz) => { double q = Sqrt(x * x + y * y); return q < r0 + 1.6 ? D[1] : 0; });
            for (int i = 0; i < n; i++) { double an = 2 * PI * i / n; int k = i % 2 == 0 ? k0 : k1; Arm(k, Sin(an) * r0, Cos(an) * r0, z - 1.2 - (i % 2) * 1.2, Sin(an), Cos(an), 0, Draw(k).Low + 0.6, 0, 0, -1, false, scale); }
            z -= 3; F(-r0 - 3, -r0 - 3, z - 0.8, r0 + 3, r0 + 3, z + 3, (x, y, zz) => { double q = Sqrt(x * x + y * y); return q < r0 + 2.4 && q > r0 - 1 ? q > r0 + 1.3 ? gd2 : gd : q <= r0 - 1 && zz > z + 0.6 ? D[1] : 0; });
            if (sh == -1) { O(0, 0, z, r0 * 0.5, gd, r0 * 0.5, 2.6); O(0, 0, z - 2.2, 2, gem, 2, 1.4); } else { int q = sh == -2 ? 3 : sh; Shield(q, 0, 0, z + 0.4, (r0 - 0.4) * 2 / (sh == -2 ? ShieldSize[q * 4] : ShieldSize[q * 4 + 1] * 0.94)); }
        }
        void Fan()
        {
            int n = Max(2, count), sh = ShieldKind(), hk = HelmetKind(), style = Back(0); double r0 = 11, far = 0, z = Front(style) - 1.2, span = Min(82, 22 + n * 9.0) * PI / 180, gem_ = 0; var ks = new int[(n + 1) / 2]; for (int j = 0; j < ks.Length; j++) { ks[j] = Pick(j, true); far = Max(far, Draw(ks[j]).Top - Draw(ks[j]).Low); }
            r0 = Max(r0, n * 1.5); double y0 = 0, cut = Max(0, 12 - r0); far += r0; if (style > 0) { double hw = far * Sin(span) + 8; Slab(style, hw, -26, far + 3, far * 0.6, 2); }
            for (int i = 0; i < n; i++) { int j = Min(i, n - 1 - i); j = (n - 1) / 2 - j; double an = span * (n == 1 ? 0 : 1 - 2.0 * i / (n - 1)); int k = ks[Min(j, ks.Length - 1)]; Arm(k, Sin(an) * r0, y0 + Cos(an) * r0, z - (j % 2) * 1.3, Sin(an), Cos(an), 0, Draw(k).Low, 0, 0, -1, an > 0); }
            F(-r0 - 4, y0 - 2, z - 1.4, r0 + 4, r0 + 5 + y0, z + 1.2, (x, y, zz) => { double q = Sqrt(x * x + Sq(y - y0)), an = Abs(Atan2(x, y - y0)); return q < r0 + 2.6 && an < span + 0.16 ? q > r0 + 0.6 ? gd : W[1] : 0; }); z -= 2; gem_ = z;
            double m = 1.4, hh = sh >= 0 ? ShieldSize[sh * 4 + 1] / 2 * m : 0; if (sh >= 0) { Bx(-2.4, y0 - 8, z - 1, 2.4, y0 + 1, Front(style), D[0]); Shield(sh, 0, y0 - hh + 1, z - 0.6, m); } if (hk > 1) Helm(hk, 0, y0 + (sh >= 0 ? -0.6 : -4), z - 7.4, m, black, c0, c1); else if (sh < 0) { O(0, y0 + 2, gem_, 6, gd, 6, 2); O(0, y0 + 2, gem_ - 1.6, 2.4, gem, 2.4, 1.4); }
        }
        void Panoply()
        {
            // a post on a step, the fan of long arms, a cuirass with its helmet, shields and swords at the sides
            int n = Max(2, count), sh = ShieldKind(); Bx(-22, 0, -11, 22, 2.4, 12, stone); Bx(-19.6, 2.4, -9, 19.6, 5, 10, stone1); Bx(-19.6, 4.4, -9.4, 19.6, 5, 10.4, stone2); L(0, 0, 0, new[] { 5, 4.4, 7, 2.6, 24, 2.2 }, D[0]);
            for (int i = 0; i < n; i++) { int j = Min(i, n - 1 - i), k = a["weapon"] > 0 ? a["weapon"] - 1 : j % 2 == 0 ? Id(Weapons, era == 5 || era == 10 ? "Trident" : "Pennon") : Pick(j, true); double q = n == 1 ? 0 : 1 - 2.0 * i / (n - 1), an = q * Min(64, 20 + n * 7) * PI / 180, len = Draw(k).Top - Draw(k).Low; Arm(k, 0, 24, 8.4 + (j % 2) * 1.6, Sin(an), Cos(an), 0, len * 0.30, 0, 0, -1, q > 0); }
            Turn(0, -1, 0, 0, () => Suit(era, 0, true));
            foreach (int s in new[] { -1, 1 })
            {
                int k = Pick(0); double m = Clamp(40 / Long(k), 0.9, 1.35); Arm(k, s * 14, Max(17, 5.6 + 0.85 * m * 0.52 * Long(k)), -3.4, s * 0.62, 1, 0, Long(k) * 0.52, 0, 0, -1, s < 0, m); if (sh >= 0) Shield(sh, s * 14.6, 5 + ShieldSize[sh * 4 + 1] * 0.46, -5.4, 0.92, s * -0.10, 0.08, 0);
            }
            if (things) { if (era == 0 || era == 6 || era == 7) { Drum(0, 5, -12 + 5); Balls(-10, 2.4, -14 + 4.6, 2.2); Balls(10, 2.4, -14 + 4.6, 2.2); } else { var ribbon = c0; F(-12, 5, -9.4, 12, 12, -6, (x, y, z) => { double t = Abs(x) / 12, c = 6.4 + 4 * t * t; return Abs(y - c) < 1.8 && z > -8.6 + t ? Abs(y - c) > 1.0 ? s0 : ribbon : 0; }); } }
        }
        void ShieldRow()
        {
            int n = count, per = n <= 4 ? n : n <= 10 ? (n + 1) / 2 : (int)Ceiling(n / 3.0), rows = (n + per - 1) / per, style = Back(n == 1 ? 0 : 1); double w = 0, h = 0; for (int i = 0; i < n; i++) { int k = ShieldKind(i); if (k < 0) k = 0; w = Max(w, ShieldSize[k * 4]); h = Max(h, ShieldSize[k * 4 + 1]); } w += 3.4; h += 3.4;
            var rails = new double[rows]; for (int r = 0; r < rows; r++) rails[r] = (rows - r - 0.36) * h; double hw = per * w / 2 + 0.6, z = Front(style); Slab(style, hw, -0.6, rows * h + 0.6, rails);
            for (int i = 0; i < n; i++) { int r = i / per, c = Min(per, n - r * per); double x = -((i % per) - (c - 1) / 2.0) * w, y = (rows - r - 0.5) * h; int k = Max(0, ShieldKind(i)); Bx(x - 1.6, y - 1.6, z - 1, x + 1.6, y + 1.6, z, iron); Shield(k, x, y, z - 0.6, 1, 0, 0, i); }
        }
        void HelmetRow()
        {
            int n = count; if (n == 1) { L(0, 0, 0, new[] { 0, 7.4, 1.6, 7.4, 1.7, 6, 3, 6, 3.1, 3, 5, 2, 8, 2.6, 11, 1.8, 14, 2.4 }, W[0], 0, (y, t) => y > 1.6 && y < 2.4 ? gd : y < 3 ? D[1] : W[0]); Helm(HelmetKind(0), 0, 15, 0, 1, W[1], c0, c1); return; }
            int per = n <= 4 ? n : n <= 8 ? (n + 1) / 2 : Min(6, (n + 2) / 3), rows = (n + per - 1) / per; double w = 25.4, h = 33, hw = per * w / 2, d = 10; bool caseless = board == 1; int back = Back(1);
            for (int r = 0; r < rows; r++) { double y = r * (h + 2); Bx(-hw, y, -d, hw, y + 2, d, W[1]); Bx(-hw, y + 0.4, -d - 0.6, hw, y + 1.6, -d, gd); }
            double top = rows * (h + 2); if (!caseless) { Bx(-hw - 2, 0, -d, -hw, top, d + 1.4, D[0]); Bx(hw, 0, -d, hw + 2, top, d + 1.4, D[0]); Bx(-hw - 3, top, -d - 1.4, hw + 3, top + 2.4, d + 1.4, D[1]); Bx(-hw - 3, top + 1, -d - 2, hw + 3, top + 1.8, -d, gd); Bx(-hw - 2.6, -2.6, -d - 0.6, hw + 2.6, 0, d + 1.4, D[1]); F(-hw, 0, d, hw, top, d + 1.4, (x, y, z) => { if (back == 3) { double f = Sin(x * 0.5); return f > 0.5 ? c1 : f < -0.5 ? c2 : c0; } if (back == 4) return stone; double t = (Abs(x) + 2.7) / 5.4; return Frac(t) * 5.4 < Px ? D[2] : D[1]; }); }
            else foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { -d + 1.4, d - 1.4 }) Bx(s * (hw - 1.2) - 1.2, 0, z - 1.2, s * (hw - 1.2) + 1.2, top - h, z + 1.2, D[0]);
            for (int i = 0; i < n; i++) { int r = i / per, c = Min(per, n - r * per); double x = -((i % per) - (c - 1) / 2.0) * w, y = (rows - 1 - r) * (h + 2) + 2; L(x, y, 0, new[] { 0, 4.6, 1.4, 4.6, 1.5, 2.4, 8, 2.2 }, D[1]); Helm(HelmetKind(i), x, y + 7, 0, 1, W[1], c0, c1); }
        }
        void Suits()
        {
            int n = Min(count, 12), sh = ShieldKind(); double w = 2 * (sh >= 0 && things ? 17.6 + ShieldSize[sh * 4] / 2 : things ? 19 : 13) + 1.4; for (int i = 0; i < n; i++) { int q = i; int e = a["era"] == 0 && n > 1 ? Mod(q * 1 + seed - 1, 11) : era; if (e == era) Turn(((n - 1) / 2.0 - i) * w, 0, 0, 0, () => Suit(e, q)); else { var b = new Smith(a, e, g); b.Turn(((n - 1) / 2.0 - i) * w, 0, 0, 0, () => b.Suit(e, q)); } }
        }
        void LowStand()
        {
            int n = Min(count, 8); int k = a["weapon"] > 0 ? a["weapon"] - 1 : side[Mod(seed - 1, side.Length)]; if (a["weapon"] == 0 && seed == 1) k = side[0]; if (a["weapon"] == 0 && era == 4) k = Id(Weapons, "Katana"); double S_(int i) => n == 1 ? 1 : Max(0.42, 1 - 0.28 * i); var w = Draw(k); double len = w.Top - w.Low, half = Clamp(len * 0.24, 6, 11), y = 9; bool curved = era == 4 || era == 5 || era == 8;
            var at = new double[n]; for (int i = n - 1; i >= 0; i--) { at[i] = y + 3; y += (w.Hi - w.Lo) * S_(i) * 0.55 + 6.4; }
            double top = at[0] + 4, dp = 6.4; Bx(-half - 5, 0, -dp - 1, half + 5, 1.6, dp + 1, black); Bx(-half - 5, 1.6, -dp, half + 5, 3, dp, D[1]); Bx(-half - 5, 1.0, -dp - 1.4, half + 5, 1.8, -dp - 1, gd); Bx(-half, 5, 0.6, half, 7.4, 2.6, D[1]); Bx(-half, top * 0.55, 1, half, top * 0.55 + 2, 2.6, D[1]);
            foreach (int s in new[] { -1, 1 }) F(s * half - 1.4, 3, -dp, s * half + 1.4, top + 3, dp, (x, Y, z) => { double t = (Y - 3) / (top - 1), a0 = curved ? -4.6 + 5.6 * Sin(t * PI * 0.62) : -2.4, a1 = curved ? 5.6 - 1.6 * t : 4; bool body = z > a0 + 1.4 && z < a1; for (int i = 0; i < n && !body; i++) { double d = Y - at[i]; body = z > -4.6 && z < a0 + 2 && d < 0 && d > -2 || z > -5.4 && z < -4 && d < 1.8 && d > -2; } for (int i = 0; i < n; i++) if (Y > at[i] && Y < at[i] + 3 && z < 0.4 && z > -4) return 0; return !body || Y > top + (curved ? 2 - Abs(z - 2) * 0.6 : 1) ? 0 : Abs(z - a1) < Max(0.8, Px) ? gd : D[0]; });
            for (int i = 0; i < n; i++) { double q = S_(i), mid = (w.Top + w.Low) / 2; double low = Max(0.6, -Wide(k, mid, false).lo) * q; Arm(k, 0, at[i] + low, -2, -1, 0, 0, mid, 0, 0, -1, true, q); }
            var coat = Arms(0); if (!things) return; F(-6.4, top * 0.55 - 5.4, -0.2, 6.4, top * 0.55 + 7.4, 1.4, (x, Y, z) => { double q = Sqrt(x * x + Sq(Y - top * 0.55 - 1)); return q < 6.4 ? q > 6.4 - Max(1, Px) ? gd : c0 : 0; }); if (coat.Figure > 0) { int m = Max(5, I(9 * u)); if (m % 2 == 0) m++; var pic = Print(coat.Figure, m); double sz = m / u, cy = top * 0.55 + 1, face = Skin(-0.2); F(-sz / 2, cy - sz / 2, -1.4 - Px, sz / 2, cy + sz / 2, 1, (x, Y, z) => { int c = (int)Floor((0.5 - x / sz) * m), r = (int)Floor((0.5 - (Y - cy) / sz) * m); return Abs(z - face) < 0.4 * Px && c >= 0 && r >= 0 && c < m && r < m && pic[r, c] == 'a' ? gd1 : 0; }); }
        }

        // ---- the bowmen ----
        static readonly string[] BowNames = { "Longbow", "Recurve", "Crossbow" };
        int Bow(int i) => a["weapon"] > 0 && Class(a["weapon"] - 1) == 'r' ? a["weapon"] - 1 : Id(Weapons, BowNames[Mod(i + seed - 1 + (era == 5 || era == 3 ? 1 : era == 6 ? 2 : 0), 3)]);
        void Bows()
        {
            int n = count, q = Max(1, n - 1); double gap = 3.4, all = -gap, yb = 30; var ks = new int[n]; for (int i = 0; i < n; i++) { ks[i] = Bow(i); var r = Reach(ks[i], true); all += r.hi - r.lo + gap; } all += q * (7.8 + gap); double hw = all / 2 + 2.6, up = yb + 12, low = yb - 13; int style = Back(0);
            if (style == 0) { foreach (int s in new[] { -1, 1 }) { Post(s * (hw + 1.4), 0.6, up + 7); Shoe(s * (hw + 1.4), -9, 9.6); } Bx(-hw, up - 1.6, -0.6, hw, up + 1.6, 1.8, W[1]); Bx(-hw, low - 1.6, -0.6, hw, low + 1.6, 1.8, W[1]); F(-hw, up + 1.6, -0.4, hw, up + 8, 1.6, (x, y, z) => { double h = 4.4 * Sqrt(Max(0, 1 - Sq(x / hw))) - 0.6; return y - up - 1.6 < h ? y - up - 1.6 > h - Max(1, Px) ? gd : W[0] : 0; }); } else { Slab(style, hw, 2, up + 12, up, low); }
            double f = style == 0 ? -0.6 : Front(style), z = f - 2.2, at = -all / 2;
            for (int i = 0; i < n || i < q; i++)
            {
                if (i < n) { int k = ks[i]; var r = Reach(k, true); double c = Low(at - r.lo); at += r.hi - r.lo + gap; foreach (double y in new[] { up, low }) { double p = Hold(k) + y - yb; var w = Draw(k); if (p < w.Low || p > w.Top) continue; var e = Wide(k, p, true); foreach (double s in new[] { e.lo - 0.9, e.hi + 0.9 }) Bx(c + s - 0.5, y - 0.6, z - 1.2, c + s + 0.5, y + 0.6, f, iron1); } { var e = Wide(k, Hold(k) - 1.6, true); Bx(c + e.lo, yb - 2.8, z - 1.4, c + e.hi, yb - 1.4, f, iron1); Bx(c + e.lo - 1.4, low, f - 0.01, c + e.hi + 1.4, low, f, 0); } if (style == 0) Bx(c - 1.4, low, f, c + 1.4, up, f + 1.8, W[0]); Arm(k, c, yb, z, 0, 1, 0, Hold(k)); }
                if (i < q) { double c = Low(at + 3.9); at += 7.8 + gap; double zq = f - 4; Bx(c - 0.7, up - 0.8, zq, c + 0.7, up + 0.4, f, iron1); foreach (int s in new[] { -1, 1 }) R(Side(c) + s * 0.4, up, zq, c + s * 3, up - 8, zq, 0.6, 0.6, lea1); Quiver(c, up - 27, zq, 20, 7); }
            }
        }
        void Target()
        {
            double cy = 31, r = 16, t = 5.4, lean = 0.14, cs = Cos(lean), sn = Sin(lean); bool own = a["colours"] > 0; byte[] ring = own ? new[] { gd1, s0, c0, s0, c0 } : new[] { g.C(0xe9c23c), g.C(0xb83a32), g.C(0x3f79b5), black, white };
            foreach (int s in new[] { -1, 1 }) R(Side(s * 13), 0, -5, Side(s * 3), cy + 22, 6.6, 1.5, 1.3, D[0]); R(0, 0, 21, 0, cy + 21, 7.4, 1.5, 1.3, D[2]); R(-10.6, 13, -2.2, 10.6, 13, -2.2, 1.4, 1.4, W[1]); R(-6, cy + 14, 5, 6, cy + 14, 5, 1.2, 1.2, W[1]); R(-9, 13, -5.2, 9, 13, -5.2, 0.9, 0.9, D[1]);
            F(-r, cy - r - 2, -9, r, cy + r + 2, 9, (x, y, z) => { double v = (y - cy) * cs + z * sn, w = z * cs - (y - cy) * sn, q = Sqrt(x * x + v * v); if (q > r || w > 1.6 || w < 1.6 - t - 1) return 0; if (w > 1.6 - t) { double an = Atan2(v, x); return q > r - 0.9 && Frac(an * 6 / PI) < 0.16 ? cord : Mod((int)Floor(q / Max(2.2, 2 * Px)), 2) == 0 ? straw : straw2; } return q < r - 1.8 ? ring[Min(4, (int)(q / (r - 1.8) * 5))] : 0; });
            int n = count; for (int i = 0; i < n; i++) { double an = i * 2.4 + 5 * Any(i, 1), q = (r - 4) * Sqrt((i + 0.4) / Max(3, n)) * (0.7 + 0.4 * Any(i, 2)), x = Cos(an) * q, v = Sin(an) * q, y = cy + v * cs - 4.4 * -sn * -1, z = v * sn - 4.4 * cs + 0.6; Arrow(x, y, z, (Any(i, 3) - 0.5) * 0.3, 0.12 + 0.2 * Any(i, 4), -1, 15, i % 3 == 0 ? s0 : i % 3 == 1 ? c0 : white); }
            if (!things) return; int k = Bow(0); var b = Draw(k); double bl = Long(k) * 0.98; Arm(k, 23, 0.4, -3, -0.30, 1, 0.12, b.Low, 0, 0, -1); Quiver(-20, 0, -5, 19, 6); Arrow(-11, 0.8, -12, 1, 0, 0.24, 15, c0);
        }

        // ---- places of legend ----
        void Grass(double r0, double r1, double h, Func<double, double, double> hill) { F(-r0, 0, -r1, r0, h, r1, (x, y, z) => { double t = hill(x, z); return y > t ? 0 : y > t - Max(1.3, 1.1 * Px) ? Noise(x * 0.3 + 70, z * 0.3 + 70, seed + 3) > 0.58 ? leaf1 : leaf : soil; }); }
        void Flower(double x, double y, double z, double h, byte c) { R(x, y, z, x, y + h, z, 0.4, 0.4, leaf1); O(x, y + h + 0.6, z, 1.25, c, 1, 1.25); if (u >= 0.9) O(x, y + h + 1.3, z, 0.55, gd1); }
        void InStone()
        {
            int k = Pick(0); var w = Draw(k); double top = 13.5; bool glows = GlowRgb[blades] != 0; double Rock(double x, double y, double z) => Sq(x / 15.5) + Sq(z / 12.5) + Pow(Max(0, y) / 16.5, 2.6) + 0.55 * (Rough(x * 0.16 + y * 0.10 + 30, z * 0.16 - y * 0.12 + 30, seed) - 0.5) + 0.20 * (Noise(x * 0.42 + 80, z * 0.42 + y * 0.42 + 80, seed + 9) - 0.5);
            double hr = 24; if (things) Grass(hr, 20, 4, (x, z) => { double q = Sqrt(Sq(x / hr) + Sq(z / 20)); return q > 1 ? -1 : 3.4 * Sqrt(1 - q) + 0.8 * Noise(x * 0.24 + 20, z * 0.24 + 20, seed); });
            F(-19, 0, -16, 19, top, 16, (x, y, z) => { double v = Rock(x, y, z); if (v > 1) return 0; double q = Sqrt(x * x + z * z); if (glows && y > 3 && Abs(Noise(x * 0.30 + 11, z * 0.30 + y * 0.22 + 11, seed + 6) - 0.5) < 0.035 && q < 11) return glow; bool cap = Rock(x, y + Max(1.6, Px * 1.2), z) > 1 || y > top - Max(1.2, Px); if (cap && things && Noise(x * 0.2 + 5, z * 0.2 + 5, seed + 8) > 0.60 && q > 4.4) return leaf; double m = Noise(x * 0.15 + y * 0.2 + 50, z * 0.15 + 50, seed + 2); return m > 0.62 ? stone1 : m < 0.38 ? stone2 : stone; });
            double len = w.Top - w.Low, deep = len * 0.27, at = Up(k) ? w.Low + deep : w.Top - deep, y0 = 0; for (double y = top; y > 2; y -= 0.5) if (Rock(0, y, 0) <= 1) { y0 = y; break; } O(0, y0 - 0.4, 0, 3, glows ? glow1 : stone2, 1, 2); Arm(k, 0, y0, 0, 0, Up(k) ? 1 : -1, 0, at);
            if (!things) return; F(-7, 2.4, -17, 7, 9.6, -6, (x, y, z) => { double f = -14.6 + (y - 2.4) * 0.34; return z > f && z < f + 3.4 ? z < f + Px * 1.01 ? Abs(x) > 6 || y < 3.4 || y > 8.6 ? gd2 : Abs(y - 7) < 0.6 && Frac(x * 0.34) > 0.3 || Abs(y - 5) < 0.6 && Frac(x * 0.34 + 0.4) > 0.3 ? black : gd : stone2 : 0; });
            for (int i = 0; i < 9; i++) { double an = i * 2.4 + Any(i, 8), q = 0.80 + 0.12 * Any(i, 9), x = Cos(an) * hr * q, z = Sin(an) * 20 * q; if (z > -14 || Abs(x) > 9) Flower(x, 1, z, 3 + 1.6 * Any(i, 10), i % 3 == 0 ? white : i % 3 == 1 ? c1 : gd); } for (int i = 0; i < 4; i++) { double an = 0.9 + i * 1.7 + Any(i, 12), x = Cos(an) * 19, z = Sin(an) * 15; O(x, 1.4, z, 2.4 + Any(i, 13), stone1, 1.8); }
        }
        void Altar()
        {
            int k = Pick(0); var w = Draw(k); double len = w.Top - w.Low, hw = Max(20, len / 2 + 2); byte S(double x, double y, double ch) { int row = (int)Floor(y / ch); double t = (x + 400) / (ch * 2) + (row & 1) * 0.5; return Frac(y / ch) * ch < Px || Frac(t) * ch * 2 < Px ? stone2 : Any((int)Floor(t), row) > 0.6 ? stone1 : stone; }
            for (int i = 0; i < 2; i++) { double e = (2 - i) * 4.4; F(-hw - e, i * 3, -9 - e, hw + e, i * 3 + 3, 9 + e * 0.4, (x, y, z) => y > i * 3 + 3 - Max(0.8, Px) ? stone1 : z < -9 - e + 1.4 ? S(x, y + 60, 6) : stone); }
            F(-hw + 2, 6, -7, hw - 2, 22, 7, (x, y, z) => S(x, y, 5.4)); Bx(-hw, 6, -9, hw, 8.6, 9, stone1); Bx(-hw, 20, -9, hw, 23, 9, stone1); foreach (int s in new[] { -1, 1 }) L(Side(s * (hw - 3)), 8.6, -7, new[] { 0, 2.2, 1.4, 2.2, 1.5, 1.7, 10, 1.7, 10.1, 2.3, 11.4, 2.3 }, stone1);
            // the cloth
            double cw = hw * 0.56, z1 = I(-9 * u) / u, zc = Min(z1 - Px, I(-10.4 * u) / u), yc = I(23 * u) / u, y2 = Max(yc + Px, I(24.2 * u) / u); F(-cw, 9, zc, cw, y2, 9.6, (x, y, z) => { bool on = y > yc, hang = z < z1; if (!on && !hang) return 0; double tip = 10.6 + 3 * Abs(x) / cw; if (hang && y < tip) return y > tip - 2 && Mod((int)Floor(Abs(x) / Px + 0.5), 2) == 0 ? gd : 0; return Abs(x) > cw - 2.6 && Abs(x) < cw - 1.2 || hang && y < tip + 2.6 && y > tip + 1.2 ? s0 : c0; });
            var coat = Arms(0); if (coat.Figure > 0) { int m = Max(7, I(9.4 * u)); if (m % 2 == 0) m++; var pic = Print(coat.Figure, m); double sz = m / u, cy = 18; F(-sz / 2, cy - sz / 2, zc, sz / 2, cy + sz / 2, z1, (x, y, z) => { int c = (int)Floor((0.5 - x / sz) * m), r = (int)Floor((0.5 - (y - cy) / sz) * m); return z < zc + Px && c >= 0 && r >= 0 && c < m && r < m && pic[r, c] == 'a' ? s0 : 0; }); }
            bool edge = Class(k) == 'b' || Class(k) == 'g'; double mid = (w.Top + w.Low) / 2, p0 = Class(k) == 'b' ? Hold(k) + 2 : w.Low + len * 0.22, p1 = Class(k) == 'b' ? Hold(k) + (w.Top - Hold(k)) * 0.62 : Class(k) == 'g' || Class(k) == 'r' ? w.Low + len * 0.74 : Hold(k) - 3, lowest = -(edge ? w.Lo : -w.Hi), y0 = 24.4 + Max(5, lowest + 1); foreach (double p in new[] { p0, p1 }) { double x = Low(-(p - mid)), e = Wide(k, p, !edge).lo; L(x, 24, 0, new[] { 0, 2.6, 0.9, 2.6, 1, 0.9, y0 - 24 + e - 1, 0.9 }, gd); Bx(x - 0.8, y0 + e - 1.4, -2, x + 0.8, y0 + e, 2, gd); foreach (int s in new[] { -1, 1 }) Bx(x - 0.8, y0 + e - 1.4, s * 1.9 - 0.6, x + 0.8, y0 + e + 2, s * 1.9 + 0.6, gd1); } Arm(k, 0, y0, 0, -1, 0, 0, mid, 0, 0, -1, edge);
            if (!things) return; foreach (int s in new[] { -1, 1 }) { Candle(s * (hw - 3.4), 23, -3, 6 + 1.6 * Any(s + 3, 1)); Candle(s * (hw - 6.8), 23, 3.4, 8.4 + 1.6 * Any(s + 3, 2)); } double qx = hw + 0.6; L(qx, 6, -13, new[] { 0, 2.6, 0.8, 2.6, 0.9, 0.9, 16, 0.9, 16.1, 4, 17.4, 4.4, 18.6, 4.4 }, iron); O(qx, 25.6, -13, 2.8, flame, 3.4); O(qx, 25, -13, 3.6, g.C(0xf08a2c), 2); L(-qx, 6, -13, new[] { 0, 2.6, 0.8, 2.6, 0.9, 0.9, 16, 0.9, 16.1, 4, 17.4, 4.4, 18.6, 4.4 }, iron); O(-qx, 25.6, -13, 2.8, flame, 3.4); O(-qx, 25, -13, 3.6, g.C(0xf08a2c), 2);
        }
        void Fallen()
        {
            int k = Pick(0), sh = ShieldKind(), hk = HelmetKind(); var w = Draw(k); double rx = 14, rz = 24; double Hill(double x, double z) { double q = Sq(x / rx) + Sq((z + 2) / rz); return q > 1 ? -1 : 7 * Sqrt(1 - q) + 0.7 * Noise(x * 0.3 + 20, z * 0.3 + 20, seed); } Turn(0, 0, 0, 0, () => F(-rx, 0, -rz - 2, rx, 8, rz - 2, (x, y, z) => { double t = Hill(x, z); return y > t ? 0 : y > t - Max(1.3, 1.1 * Px) ? Noise(x * 0.3 + 70, z * 0.3 + 70, seed + 3) > 0.58 ? leaf1 : leaf : soil; }));
            for (int i = 0; i < 22; i++) { double an = 2 * PI * i / 22, c = Cos(an), s = Sin(an); O(c * (rx + 0.4), 1.4, s * (rz + 0.4) - 2, 2.7 + 0.7 * Any(i, 1), Any(i, 2) > 0.6 ? stone1 : Any(i, 2) < 0.25 ? stone2 : stone, 2 + 0.7 * Any(i, 3), 2.9); }
            double z0 = 13, len = w.Top - w.Low, deep = Min(8, len * 0.24), y0 = 5; bool up = Up(k); for (int i = 0; i < 7; i++) O((Any(i, 4) - 0.5) * 9, 4.6 + Any(i, 5) * 2, z0 + (Any(i, 6) - 0.5) * 6, 2.8 + Any(i, 7), i % 3 == 0 ? stone1 : i % 3 == 1 ? stone2 : stone, 2.2); y0 = 7; Arm(k, 0, y0, z0, 0, up ? 1 : -1, 0, up ? w.Low + deep : w.Top - deep);
            if (hk > 1) { double top = y0 + len - deep; Helm(hk, 0, top - 5, z0, 1, 0, c0, c1); }
            if (sh >= 0) { double hh = ShieldSize[sh * 4 + 1] / 2; Shield(sh, 11.4, 1.4 + hh, z0 - 9, 1, -0.16, 0.30); }
            if (!things) return; for (int i = 0; i < 9; i++) { double z = -20 + i * 2.6 + Any(i, 8), x = (i % 3 - 1) * 5 + 2 * (Any(i, 9) - 0.5); double h = Hill(x, z); if (h > 0) Flower(x, h - 1, z, 3 + Any(i, 10) * 1.6, i % 3 == 0 ? c1 : i % 3 == 1 ? white : gd); }
            Candle(-6, Hill(-6, 6) - 0.6, 6, 3.4); Candle(6, Hill(6, 6) - 0.6, 6, 4.6); int far = Id(Weapons, "Spear"); var sp = Draw(far); Arm(far, -18.4, 1, -4, -0.10, 0, -1, 38, 0, 1, 0);
        }
        static readonly double[] BeastWide = { 17, 26, 13, 17, 11, 12, 10, 14, 13, 10, 19, 21, 27 };
        void Trophies()
        {
            int n = Min(count, 13); double at = 0, all = -4; for (int i = 0; i < n; i++) all += 2 * Max(14, BeastWide[Mod(a["beast"] + i, 13)]) + 4; at = all / 2; if (n > 1) apart = true;
            for (int i = 0; i < n; i++)
            {
                int k = Mod(a["beast"] + i, 13); double w = Max(14, BeastWide[k]); Turn(at - w, 0, 0, 0, () =>
                {
                    int style = Back(5); bool fish = k == 12; double hw = fish ? 27 : k == 1 || k == 5 || k == 7 || k == 3 ? 14 : 12, y1 = fish ? 12 : k == 11 ? 9 : 11, y0 = fish ? -12 : k == 11 ? -9 : -17; double front = 0;
                    if (a["weapon"] > 0 && style != 0) foreach (int s in new[] { -1, 1 }) Arm(a["weapon"] - 1, 0, (y0 + y1) / 2, -0.8 + s * 0.6, s * 0.8, 0.8, 0, Long(a["weapon"] - 1) * 0.54, 0, 0, -1, s < 0, Clamp(46 / Long(a["weapon"] - 1), 1, 1.5));
                    if (style == 5 && !fish && k != 11)
                    {
                        double cy = (y0 + y1) / 2, hh = (y1 - y0) / 2 + 2, ww = hw + 1; F(-ww, cy - hh, -3.4, ww, cy + hh, 0, (x, y, z) => { double p = x / ww, q = (y - cy) / hh; if (!Shaped(0, p, q)) return 0; bool Near(double d) { for (int j = 0; j < 8; j++) if (!Shaped(0, p + Cos(j * PI / 4) * d / ww, q + Sin(j * PI / 4) * d / hh)) return true; return false; } return Near(Max(1.8, Px)) ? z < -2.4 ? 0 : D[1] : Near(Max(3, 2.2 * Px)) ? z < -2.9 ? 0 : gd2 : W[1]; }); front = -3.2;
                    }
                    else if (style > 0) { Slab(style, hw, y0, y1, 3, -8); front = Front(style); }
                    Turn(0, 0, front + 0.2, 0, () => Beast(k)); if (things && style > 0) { double py = y0 + (style == 5 && !fish && k != 11 ? 4.4 : 1.2), pw = style == 5 && !fish ? 4 : 6; Bx(-pw, py - 1.5, front - 0.8, pw, py + 1.5, front + 0.4, gd); if (u >= 0.9) Bx(-pw + 1.4, py - 0.4, front - 0.8, pw - 1.4, py + 0.4, front - 0.8 + Px, gd2); }
                }); at -= 2 * w + 4;
            }
            apart = n > 1 || Back(5) == 0;
        }
        // ---- life size: weapons, shields, helmets and stands drawn by hand in whole voxels; the fine drawing is used from 160 % on ----
        // Rows from the point down, "*n" repeats a row. 1 blade, 2 its edge, 3 its dark side, M a thick piece of metal, 5 fittings, n leather, w wood, 8 what glows, 4 and 9 the two colours of the cloth.
        static readonly string[] SmallArms = {
            "..2.../..21..*9/555555/..nn..*2/..55..", "..2.../..21..*13/555555/..nn..*3/..55..", "...2..../...21...*16/..2211../55555555/...nn...*5/..5555..", "...2..../...21.../..21....*2/...21...*2/..21....*2/...21...*2/..21....*2/...21...*2/..2211../55555555/...nn...*5/...55...",
            "...2..../...21...*13/5..21..5/.55..55./...55.../...nn...*4/...55...", "...2.../..213..*9/.55555./...n...*2/..555../...5...", "...2../..21../.2211.*2/..21../.2211.*3/.5555./..ww..*2/..55..", "...2...*14/..555../5.5.5.5/.55555./...n...*2/...5...",
            "2....../21...../.21....*2/..21...*3/...21..*4/.55555./.5.nn..*2/..5nn../...55..", ".22..../.221...*2/..221..*4/...21../.55555./.5.nn5.*2/..5555.", "22....../.221..../.2221.../..2221..*2/...221..*2/...21...*3/.555555./...nn...*2/..nn..../..55....", "..2.../.221../.2221.*3/..221./..21..*3/5555../..nn..*2/..55..",
            ".22.../..22../...22.*3/..22../.22.../..2...*2/..21../..5.../..n...*2/..5...", ".2.../.21..*3/..21.*7/.555./..kh./..hk./..kh./..hk./..kk.", "..2.../..21..*4/555555/..nn..*2/..55..", "...2..../...21.../..2211..*2/..2811../..2211../..2811../..2211../..2811../..2211../..2811../..2211..*2/.552255./55.55.55/...nn...*4/..5555..",
            "...2..*2/..21..*2/.21...*4/..21..*3/...21.*2/..555./.5.5../..nn..*2/.nn...*2/.5....", "...3..../...38.../..338.../...38.../...383../..338.../...38.../...383../..338.../...38.../..3383../3.3383.3/.333333./..3883../...33...*3/..383...",
            "...5.../.11w.../211w1../211w11./211w1../.11w.../...w...*8/...n.../...5...", "....5..../.11.w.11./2111w1112*3/.11.w.11./....w....*9/....n..../....5....", "...w../.11w../211w..*2/21.w..*2/...w..*7/...n..", "..5../.MMM./MMMMM/M1M1M/MMMMM/.MMM./..w..*6/..5..", "...1.../.1MMM1./..MMM../1MMMMM1/..MMM../.1MMM1./...1.../...w...*7/...5...",
            "...1...*2/MMM111./MMM1111/MMM111./...w...*10/...5...", ".5MMMMM5.*4/....w....*12/....5....", "..w11.../..w..1..*2/..w.MMM./..w1MMM1/..w.MMM./..w..1../..w.....*7/..5.....", ".www./wwwww*2/w1w1w/wwwww/.www.*3/..w..*6/..n..",
            "..2..*2/.221.*2/..1../..5../..w..*21/..5..", "...2...*2/..221..*3/1.221.1/.11111./...1.../...5.../...w...*19/...5...", "....2....*3/....1..../.11.1..../2111w11../2111w1.../2111w11../.11.w..../....5..../....w....*18/....5....", "..2../..21.*4/.221.*2/..1../..5../..w..*18/..5..", ".2..../.21.../..21..*4/..55../..w...*19/..5...",
            "2..2..2/1..1..1*3/1.111.1/.11111./...5.../...w...*20/...5...", "...2.../...1.../211MMM.*3/...5.../...w...*18/...5...", "..2.../.21.../.21w..*5/.1.w../...w..*16/...5..", "...2.../.2.1.../.21111./..111../..111.2/..11111/...5.../...w...*20/...5...", "....2....*3/2...1...2/11..1..11/.1111111./....5..../....w....*20/....5....",
            "...222211111/.222......1w/22.........w/2..........w/...........w*6/.........www/...........w*14", "...2.../...4.../...9.../...4.../...9.../..444../..999../..444../..999../..444../..999../..444../..999../..444../..999../.11111./1111111/...w...*3/..www../...w...*3", "..w.w../.w.8.w./.w888w./.w.8.w./..w.w../..www../...w...*20/...5...",
            "...wwh/..w..h/.w...h*2/w....h*6/n....h*3/w....h*6/.w...h*2/..w..h/...wwh", ".w...h/..w..h*2/.w...h/w....h*3/n....h*3/w....h*3/.w...h/..w..h*2/.w...h", ".....5...../..111w111../11..hwh..11/1..h.w.h..1/..h..w..h../.....w.....*3/.....w1..../....ww.....*2/....www....*2", "..3..*8/..3w.*9/.33w./.53w./..ww.*2/.www.*3/.ww..", ".555./..5..*2/..3../..3w.*2/.33w./..ww.*2/.www.*2",
            "..3..*2/..3w.*2/.33w./..ww./...ww*2/...55", "..2.....*2/.221..../..1...../..w4444./..w44444/..w9999./..w44444/..w4444./..w.....*18/..5....." };
        static readonly string[] SmallHelms = { "", "", "0 0 0 6 6 6 1;1 6 1 4 1 4 2;0 4 0 6 1 1 k;2 0 0 2 4 1 2;1 2 0 1 1 1 km", "0 0 1 6 5 5 1;1 5 2 4 2 3 1;2 7 3 2 1 2 2;1 1 -1 4 3 2 2;2 1 -2 2 2 1 2;1 4 0 1 1 1 km", "0 2 1 6 3 5 1;1 5 2 4 1 3 1;0 1 4 6 1 4 3;0 3 1 6 1 1 k;0 0 2 6 2 3 3", "0 0 0 6 5 6 1;1 5 1 4 1 4 1;2 0 0 2 4 1 k;1 3 0 1 1 1 km",
            "0 0 0 6 5 6 1;1 5 1 4 1 4 1;0 3 0 6 1 1 k;2 1 -1 2 2 1 2;2 6 1 2 3 5 4;2 4 6 2 3 2 4", "0 0 0 6 4 6 1;1 4 2 4 2 3 1;1 4 0 4 1 1 k;2 1 -1 2 3 1 2", "-1 0 -1 8 1 8 1;0 1 0 6 2 6 1;1 3 1 4 1 4 2", "0 0 0 6 6 6 1;0 4 0 6 1 1 k;2 0 0 2 4 1 2;0 6 0 6 1 6 5;1 6 1 4 1 4 4;0 7 0 1 1 1 5q;2 7 0 2 1 1 5k",
            "0 0 2 6 2 4 3;0 2 0 6 2 6 1;1 4 1 4 2 4 1;2 6 2 2 1 2 2;2 0 -1 2 3 1 1", "0 0 2 6 2 4 3;0 2 0 6 3 6 1;1 5 1 4 1 4 1;0 1 -1 6 2 1 5;1 1 -1 1 1 1 km;2 0 -1 2 1 1 5", "0 0 2 6 2 4 3;0 2 0 6 3 6 1;1 5 1 4 1 4 1;0 2 -1 6 1 1 5;-1 4 2 1 1 2 Hm;-2 4 2 1 3 2 Hm;-3 7 2 1 1 1 Hm", "0 0 1 6 4 5 1;1 4 1 4 2 4 1;0 2 0 6 1 1 5;-1 2 2 1 4 2 hm;-1 4 4 1 3 2 hm",
            "0 0 0 6 5 6 1;1 5 1 4 1 4 1;2 0 0 2 3 1 k;1 3 0 4 1 1 k;2 6 0 2 3 7 4", "0 1 0 6 4 6 1;1 5 1 4 1 4 1;-1 1 -1 8 1 2 5;-1 6 2 8 3 1 4;0 0 1 1 2 3 1m", "0 1 0 6 4 6 5;-1 3 -1 8 1 8 5;1 5 1 4 1 4 5;1 1 -1 4 2 1 3;2 6 0 2 2 6 4", "0 2 0 6 3 6 1;1 5 1 4 1 4 1;-1 1 2 8 2 5 4;-2 0 4 10 2 3 4;0 4 -1 1 3 1 5m;-1 6 -1 1 3 1 5m;1 3 -1 4 1 1 5",
            "-2 0 -2 10 1 10 k;-1 1 -1 8 1 8 k;1 2 1 4 1 4 k;2 3 2 2 1 2 5", "0 0 2 6 1 4 3;0 1 0 6 3 6 1;1 4 1 4 2 4 1;2 6 2 2 2 2 2;2 8 2 2 1 2 5;0 1 0 6 1 6 5", "-1 0 0 8 1 6 1;0 0 -2 6 1 10 1;0 1 0 6 2 6 1;1 3 1 4 1 4 1;2 4 0 2 2 6 1;2 1 -2 2 1 1 1k", "-1 0 0 8 1 7 k;-1 1 1 1 2 6 km;1 1 1 4 2 4 k;0 1 0 6 1 1 k;-1 3 1 1 1 6 5m;0 2 0 6 1 1 5", "0 0 0 6 4 6 1;1 4 1 4 2 4 1;2 6 3 2 2 3 2;2 0 0 2 2 1 k;0 2 -1 6 1 1 5;-1 2 3 1 4 3 5m",
            "1 0 -1 4 2 2 O;0 2 0 6 3 6 1;1 5 1 4 1 4 5;0 2 -1 6 1 1 5;2 6 0 2 1 6 5", "0 0 0 6 5 6 3;1 5 1 4 1 4 3;1 3 -1 1 1 1 8m;2 0 -1 2 5 1 3;0 5 0 1 4 1 3q;2 5 0 2 4 1 3" };
        static readonly string[] SmallShields = { "", "", ".xxxxxxx./xxxxxxxxx*6/.xxxxxxx./..xxxxx../...xxx.../....x....", "..xxxx../.xxxxxx./xxxxxxxx*5/.xxxxxx.*3/..xxxx..*2/...xx...", "..xxxxxxx/.xxxxxxxx/.xxxxxxxx/xxxxxxxxx*5/.xxxxxxx./..xxxxx../....x....", "...xxxx.../.xxxxxxxx.*2/xxxxxxxxxx*4/.xxxxxxxx.*2/...xxxx...", ".xxxx./xxxxxx*4/.xxxx.", "..xxxxx../.xxxxxxx./xxxxxxxxx*5/.xxxxxxx./..xxxxx..",
            "xxxxxxxx*14", "...xxxxx.../.xxxxxxxxx.*2/xxxxxxxxxxx*5/.xxxxxxxxx.*2/...xxxxx...", "...xxx.../.xxxxxxx.*2/xxxxxxxxx*7/.xxxxxxx.*2/...xxx...", "xxxxxxxxx*14/.xxxxxxx.", "...xx.../..xxxx../.xxxxxx.*2/xxxxxxxx*5/.xxxxxx.*2/..xxxx..*2/...xx...", "..xxxxx../.xxxxxxx./xxxxxxxxx*7/.xxxxxxx./..xxxxx..", "x...xx...x/.xxxxxxxx./.xxxxxxxx./xxxxxxxxxx*3/.xxxxxxxx.*2/..xxxxxx../...xxxx.../....xx...." };
        static readonly string[] SmallBeasts = {
            "3 4 1 6 7 5 F;4 3 -4 4 5 6 F;4 3 -5 4 3 1 h;5 5 -6 2 1 1 k;3 8 0 1 2 2 Fm;2 9 1 1 1 1 Fm;4 7 -1 1 1 1 km;3 11 2 1 4 1 Hm;2 14 2 1 3 1 Hm;1 16 2 1 4 1 Hm;0 14 2 2 1 1 Hm;-1 15 2 1 3 1 Hm;3 17 2 1 2 1 Hm", "3 3 1 6 7 5 N;4 1 -4 4 6 6 N;4 0 -5 4 5 2 n;5 4 -6 2 1 1 k;3 9 1 1 2 2 Nm;4 7 -1 1 1 1 km;0 11 2 4 1 1 Hm;-3 12 2 4 1 3 Hm;-5 13 1 3 1 4 Hm;-5 14 1 1 3 1 Hm;-3 14 1 1 2 1 Hm;-1 13 1 1 2 1 Hm", "3 3 1 6 7 5 H;4 3 -3 4 5 5 H;5 4 -4 2 1 1 k;4 8 0 1 1 1 km;2 9 1 2 2 3 Fm;1 6 1 1 4 4 Fm;0 5 0 1 2 3 Fm;1 4 -2 1 2 3 Fm;1 6 -2 1 1 1 Fm", "3 3 1 6 7 5 N;4 2 -3 4 6 5 N;4 2 -4 4 3 1 F;5 3 -5 2 1 1 5;4 7 -1 1 1 1 km;1 9 2 2 2 2 Hm;-1 10 2 2 2 2 Hm;-2 11 2 1 4 1 Hm;-1 14 2 1 2 1 hm;2 7 2 1 2 2 Nm",
            "3 3 1 6 7 5 K;4 3 -4 4 5 6 K;4 3 -5 4 3 1 P;5 4 -6 2 1 1 k;3 4 -4 1 3 1 hm;4 8 -1 1 1 1 rm;3 10 1 1 2 2 Km;5 10 1 2 1 5 k", "2 3 1 8 8 5 n;4 3 -4 4 4 5 F;5 6 -5 2 1 1 k;4 7 -1 1 1 1 km;2 11 2 2 2 2 nm;5 3 -4 2 1 1 r", "3 3 1 6 7 5 g;4 4 -5 4 3 6 G;5 6 -6 2 1 1 k;4 7 0 1 1 1 ym;3 10 1 1 3 1 gm;4 4 -5 4 1 5 h;2 3 2 1 5 3 Km", "1 2 2 10 11 3 F;3 3 0 6 8 4 z;4 4 -3 4 4 4 z;5 7 -4 2 1 1 N;4 8 -1 1 1 1 km;2 11 1 2 2 2 zm;1 2 1 2 9 1 nm;4 4 -3 4 1 1 h", "3 3 1 6 7 5 e;4 4 -5 4 3 7 e;4 3 -4 4 1 5 E;5 7 -5 1 1 1 k;3 8 -1 1 1 1 rm;4 7 -1 1 1 1 ym;3 10 2 1 3 1 Hm;2 12 3 1 3 1 Hm;4 3 -5 1 1 1 hm;5 10 0 2 2 6 E", "3 3 1 6 7 5 h;4 3 -5 4 4 6 h;4 3 -6 4 2 1 p;4 7 -1 1 1 1 bm;3 10 2 1 2 1 hm;5 9 -1 2 1 1 5;5 10 -2 2 2 1 5;5 12 -3 2 2 1 5;5 14 -4 1 2 1 5;4 9 3 4 3 3 4",
            "3 5 1 6 5 5 h;4 3 -3 4 4 5 h;4 6 0 1 2 1 km;5 3 -4 2 1 1 k;3 10 2 1 4 1 Fm;2 13 2 1 3 1 Fm;1 15 2 1 4 1 Fm;0 14 2 1 1 1 Fm;-1 14 2 1 3 1 Fm", "5 5 3 2 4 3 F;4 8 2 1 5 1 Hm;3 12 2 1 3 1 Hm;2 14 2 1 4 1 Hm;1 12 2 2 1 1 Hm;0 13 2 1 3 1 Hm;4 16 2 1 2 1 Hm", "-3 5 2 16 4 2 e;-3 5 1 14 3 1 a;11 6 1 2 2 2 e;-6 4 2 3 2 2 e;-6 7 2 3 2 2 e;13 6 2 2 1 1 e;10 8 1 1 1 1 k;0 9 2 4 1 1 E;4 4 2 3 1 1 E" };
        static char[,] Rows(string s)
        {
            var o = new List<string>(); foreach (string q in s.Split('/')) { int at = q.IndexOf('*'); for (int i = at < 0 ? 1 : int.Parse(q.Substring(at + 1)); i > 0; i--) o.Add(at < 0 ? q : q.Substring(0, at)); }
            var m = new char[o[0].Length, o.Count]; for (int j = 0; j < o.Count; j++) for (int i = 0; i < o[0].Length; i++) m[i, o.Count - 1 - j] = o[j][i]; return m;
        }
        Hand hand; double z1;
        int Rgb(byte c) { var p = g.S.Palette[c]; return p[0] << 16 | p[1] << 8 | p[2]; }
        /// <summary>A flat drawing turned by an angle: at x, y lies the point of its axis that is "from" voxels above its lower end; angle 0 – upright, 180 – the point down.</summary>
        void Blit(Hand h, char[,] m, double x, double y, double z, double angle, double from, bool flip = false, double low = -999, bool flat = false)
        {
            int w = m.GetLength(0), n = m.GetLength(1); double u1 = h.u, s = Sin(angle * PI / 180), c = Cos(angle * PI / 180), r = n + w; if (Abs(s) < 1e-9) s = 0; if (Abs(c) < 1e-9) c = 0; int zz = (int)Floor(z * u1 + 0.5), thick = Max(1, (int)Floor(u1 + 0.5));
            for (int i = (int)Floor((x - r) * u1); i <= (x + r) * u1; i++) for (int j = (int)Floor((y - r) * u1); j <= (y + r) * u1; j++)
                {
                    double px = (i + 0.5) / u1 - x, py = (j + 0.5) / u1 - y; if ((j + 0.5) / u1 < low) continue; double al = -px * s + py * c + from, ac = -px * c - py * s; if (flip) ac = -ac; ac += w / 2.0;
                    if (al < 0 || ac < 0 || al >= n || ac >= w) continue; char k = m[(int)ac, (int)al]; if (k == '.') continue; bool deep = k == 'M'; if (flat) { h.g.Box(i, zz, j, i + 1, zz + thick + (deep ? thick : 0), j + 1, h.C(deep ? '1' : k)); continue; } h.g.Box(i, j, deep ? zz - thick : zz, i + 1, j + 1, zz + thick + (deep ? thick : 0), h.C(deep ? '1' : k));
                }
        }
        char[,] Arm(int k) => Rows(SmallArms[Mod(k, SmallArms.Length)]);
        static int High(char[,] m) => m.GetLength(1);
        static int Wide(char[,] m) => m.GetLength(0);
        // the row of the guard or the middle of the shaft: there a weapon is held
        int Grip(char[,] m, int k) { if (k >= 27 && k < 40 || k == 46) return High(m) / 2; for (int j = 0; j < High(m) / 2; j++) if (m[0, j] == '5' || m[Wide(m) - 1, j] == '5' || m[1, j] == '5') return j; return High(m) / 3; }
        int SmallPick(int i, bool pole) { if (a["weapon"] > 0) return a["weapon"] - 1; var s = pole ? poles : side; return s[Mod(i + seed - 1, s.Length)]; }
        void SmallShield(Hand h, double x, double y, double z, int i, double angle = 0)
        {
            int k = a["shield"] > 0 ? a["shield"] : Id(Shields, set[3]); if (k < 2) return; var m = Rows(SmallShields[k]); int w = Wide(m), n = High(m), p = a["pattern"] > 0 ? a["pattern"] - 1 : Mod(i + seed * 5, 4) == 0 ? 0 : Id(Patterns, set[4]) - 1; double cx = (w - 1) / 2.0, cy = (n - 1) / 2.0; if (k == 2 || k == 3 || k == 4) cy = n * 0.58;
            var o = new char[w, n]; bool In(int q, int r) => q >= 0 && r >= 0 && q < w && r < n && m[q, r] == 'x';
            for (int q = 0; q < w; q++) for (int r = 0; r < n; r++)
                {
                    if (!In(q, r)) { o[q, r] = '.'; continue; } bool edge = !In(q - 1, r) || !In(q + 1, r) || !In(q, r - 1) || !In(q, r + 1); double dx = q - cx, dy = r - cy, d = Sqrt(dx * dx + dy * dy); char c = '4';
                    switch (Mod(p, 14)) { case 1: c = q > cx ? '9' : '4'; break; case 2: c = q > cx == r > cy ? '9' : '4'; break; case 3: c = Abs(dx - dy) < 1.6 ? '9' : '4'; break; case 4: c = Abs(dx) < 1 || Abs(dy) < 1 ? '9' : '4'; break; case 5: c = Abs(Abs(dx) - Abs(dy)) < 0.8 ? '9' : '4'; break; case 6: c = Abs(dy + Abs(dx) * 0.8 - 1) < 1.1 ? '9' : '4'; break; case 7: c = r % 4 < 2 ? '9' : '4'; break; case 8: c = (q / 2 + r / 2) % 2 == 0 ? '9' : '4'; break; case 9: c = Mod((int)Floor((Atan2(dy, dx) / PI + 1) * 2 + d * 0.35), 2) == 0 ? '9' : '4'; break; case 10: c = Mod((int)Floor((Atan2(dy, dx) / PI + 1) * 6), 2) == 0 ? '9' : '4'; break; case 11: c = Abs(dy) < 1.2 && Abs(dx) > 1 || Abs(dx) < 0.6 && Abs(dy) > 1 ? '5' : '4'; break; case 12: c = (int)(d / 1.6) % 2 == 0 ? '9' : '4'; break; case 13: c = !In(q - 2, r) || !In(q + 2, r) || !In(q, r - 2) || !In(q, r + 2) ? '9' : '4'; break; }
                    o[q, r] = edge ? '5' : d < (w > 7 ? 1.3 : 0.8) ? '5' : c;
                }
            Blit(h, o, x, y, z, angle, n / 2.0); if (k != 8 && k != 11 && Abs(angle) < 1) h.At(x, y + cy - n / 2.0 + 0.5, z - 1).Draw(2, 1, w % 2 == 0 ? "0 -1 0 2 2 1 5" : "1 0 0 1 1 1 5", false); if (k == 14) h.At(x, y, z - 2).Draw(2, 1, "0 0 0 1 1 2 1");
        }
        void SmallHelm(Hand h, double x, double y, double z, int i, bool stand = false)
        {
            int k = a["helmet"] > 0 ? a["helmet"] : Id(Helmets, set[2].Split(' ')[Mod(i + seed - 1, set[2].Split(' ').Length)]); if (k < 2) return; if (stand) { h.At(x, y, z).Draw(6, 6, "2 0 2 2 2 2 W;1 0 1 4 1 4 W"); y += 1; } h.At(x, y, z).Draw(6, 6, SmallHelms[k]);
        }
        // a board on the wall, w by h, or two rails, cloth, stone
        void SmallBoard(Hand h, double w, double n)
        {
            int k = board == 0 ? 2 : board; var p = h.At(-w / 2, 0, 0); z1 = 0; if (k == 1) return; if (k == 3) { p.Draw(w, 1, $"0 {n * 0.3} 0 {w} 2 1 w;0 {n * 0.72} 0 {w} 2 1 w", true); return; } if (k == 4) { p.Draw(w, 1, $"0 0 0 {w} {n} 1 4;1 0 0 1 {n} 1 5m;0 {n - 1} -1 {w} 1 2 W", true); return; }
            if (k == 5) { p.Draw(w, 1, $"0 0 0 {w} {n} 1 g;0 {n - 1} 0 {w} 1 1 G;0 0 0 {w} 1 1 S;2 3 0 3 1 1 S;{w - 6} {n - 5} 0 4 1 1 S", true); return; }
            string s = $"0 0 0 {w} {n} 1 w;"; if (k == 2) for (int i = 4; i < w - 2; i += 4) s += $"{i} 1 0 1 {n - 2} 1 v;"; p.Draw(w, 1, s + $"0 0 -1 {w} 1 2 W;0 {n - 1} -1 {w} 1 2 W;0 1 -1 1 {n - 2} 2 Wm;0 0 -1 1 1 2 5m;0 {n - 1} -1 1 1 2 5m", true);
        }
        void SmallRow(Hand h, bool pole, double y, double z, bool down, out double wide, double gap = 1)
        {
            int n = count; double w = -gap; var ks = new int[n]; for (int i = 0; i < n; i++) { ks[i] = SmallPick(i, pole); w += Wide(Arm(ks[i])) + gap; } wide = w; double x = w / 2; for (int i = 0; i < n; i++) { var m = Arm(ks[i]); x -= Wide(m) / 2.0; Blit(h, m, x, y, z, down ? 180 : 0, down ? High(m) : 0); x -= Wide(m) / 2.0 + gap; }
        }
        double SmallWide(bool pole, double gap, out int most) { double w = -gap; most = 0; for (int i = 0; i < count; i++) { var m = Arm(SmallPick(i, pole)); w += Wide(m) + gap; most = Max(most, High(m)); } return w; }
        void Small()
        {
            double size = Max(30, a["size"] > 0 ? a["size"] : 100) / 100.0; var h = hand = new Hand(g, size); h.Set('1', Rgb(st)).Set('2', Rgb(st1)).Set('3', Rgb(st2)).Set('5', Rgb(gd)).Set('7', Rgb(gd1)).Set('6', Rgb(gd2)).Set('n', Rgb(lea)).Set('w', Rgb(W[0])).Set('v', Rgb(D[1])).Set('W', Rgb(D[0])).Set('4', Rgb(c0)).Set('9', Rgb(s0)).Set('8', Rgb(glow));
            switch (kind)
            {
                case 0: { double w = SmallWide(false, 1, out int most) + 4, x = w / 2 - 2; SmallBoard(h, w, most + 5); for (int i = 0; i < count; i++) { int k = SmallPick(i, false); var m = Arm(k); int at = Grip(m, k); x -= Wide(m) / 2.0; Blit(h, m, x, most + 2.0, z1 - 1, 180, 0); h.At(x, most + 2 - at - 2, z1 - 1).Draw(4, 1, "0 0 0 1 1 1 km;0 0 -1 1 1 1 km"); x -= Wide(m) / 2.0 + 1; } break; }
                case 1: { int most = 0, tall = 3; for (int i = 0; i < count; i++) { var m = Arm(SmallPick(i, false)); most = Max(most, High(m)); tall += Wide(m) + 1; } SmallBoard(h, most + 6, tall); double y = 2; for (int i = 0; i < count; i++) { var m = Arm(SmallPick(count - 1 - i, false)); y += Wide(m) / 2.0; double len = High(m); Blit(h, m, (i % 2 == 0 ? 1 : -1) * len / 2, y, z1 - 1, i % 2 == 0 ? 90 : -90, 0); foreach (int q in new[] { -1, 1 }) h.At(q * len * 0.25, y - 1, z1 - 2).Draw(1, 1, "0 0 0 1 1 2 k"); y += Wide(m) / 2.0 + 1; } break; }
                case 2: { double w = SmallWide(false, 1, out int most) + 6; h.Draw(w, 8, $"0 0 0 2 1 8 Wm;0 1 3 2 13 2 wm;0 14 2 2 1 4 5m;2 3 2 {w - 4} 1 4 w;0 11 2 {w} 1 1 w;0 11 5 {w} 1 1 w;2 1 3 {w - 4} 1 2 W"); double x = w / 2 - 3; for (int i = 0; i < count; i++) { int k = SmallPick(i, false); var m = Arm(k); x -= Wide(m) / 2.0; Blit(h, m, x, Max(High(m), 12 + Grip(m, k)), 0, 180, 0); x -= Wide(m) / 2.0 + 1; } if (things) SmallShield(h, -w / 2 + 6, 5, -5, 0); break; }
                case 3: { double w = SmallWide(true, 1, out int most) + 6; h.Draw(w, 8, $"0 0 0 2 1 8 Wm;0 1 2 2 17 2 wm;0 18 2 2 1 2 5m;2 1 1 {w - 4} 1 4 W;0 8 1 {w} 1 1 w;0 8 4 {w} 1 1 w;0 15 1 {w} 1 1 w;0 15 4 {w} 1 1 w"); SmallRow(h, true, 2, -1, false, out _); if (things) { SmallShield(h, w * 0.2, 6, -5, 0); SmallHelm(h, -w * 0.28, 0, -7, 0); } break; }
                case 4: { h.Draw(16, 16, "i1 0 1 14 1 14 W;i2 1 2 12 1 12 w;i6 2 6 4 18 4 w;f2 12 2 12 1 12 5;3 12 7 10 1 2 W;7 12 3 2 1 10 W;3 4 7 10 1 2 W;7 4 3 2 1 10 W;f2 4 2 12 1 12 W;i5 19 5 6 1 6 5;i6 20 6 4 2 4 5"); for (int i = 0; i < count; i++) { int t = i % 4; var p = h.At(0, 0, 0, t); int k = SmallPick(i, i % 3 == 1); var m = Arm(k); bool two = count > 4; double x = !two ? 0 : i / 4 % 2 == 0 ? -3.5 : 3.5; Blit(p, m, x, k < 27 && k != 24 ? Max(High(m) + 2, 15) : 2, -6, k < 27 ? 180 : 0, 0); } break; }
                case 5: { h.Draw(12, 12, "i1 0 1 10 2 10 w;i0 2 0 12 7 12 w;i1 9 1 10 2 10 w;i2 6 2 8 5 8 0;f0 3 0 12 1 12 k;f0 7 0 12 1 12 k;i2 5 2 8 1 8 N"); int n = count; for (int i = 0; i < n; i++) { bool pole = i % 2 == 0; int k = SmallPick(i, pole); var m = Arm(k); double q = n < 2 ? 0 : (i / (n - 1.0) - 0.5) * 2; double z = Mod(i * 3, 5) - 2.5; if (pole) Blit(h, m, q * 3, 6, z, -q * 16, 0, false, 6); else Blit(h, m, q * 3, 9, z, 180 - q * 14, High(m) * 0.62, false, 6); } if (things) SmallShield(h, 8, 5, -5, 0); break; }
                case 6: { int most = 14; for (int i = 0; i < count; i++) most = Max(most, Min(28, High(Arm(SmallPick(i, i % 2 == 1))))); int w = most + 4; h.Draw(w, 14, $"0 0 0 {w} 8 14 w;1 1 1 {w - 2} 7 12 0;0 3 0 {w} 1 14 W;0 0 0 1 8 1 Wq;1 1 1 {w - 2} 4 12 H;2 5 2 3 1 3 H;{w - 7} 5 7 4 1 3 H;0 0 14 {w} 14 1 w;0 5 14 {w} 1 1 W;0 10 14 {w} 1 1 W"); double z = -5; for (int i = 0; i < count && z < 5; i++) { var m = Arm(SmallPick(i, i % 2 == 1)); int len = Min(High(m), w - 2); Blit(h, m, (i % 2 == 0 ? 1 : -1) * len / 2.0, z + Wide(m) / 2.0, 5 + i % 3, i % 2 == 0 ? 90 : -90, 0, false, -999, true); z += Max(2, Wide(m) * 0.55); } if (things) SmallHelm(h, w / 2 + 6, 0, -2, 0); break; }
                case 7: { for (int i = 0; i < count; i++) { var p = h.At(0, 0, 0, i % 2); var m = Arm(SmallPick(i, true)); double s = i % 4 < 2 ? 1 : -1; Blit(p, m, s * 7, 0, i / 4 - 0.5, s * 18, 0); } h.Draw(4, 4, "0 19 0 4 1 4 n"); if (things) { SmallShield(h, 0, 5.5, -9, 0); SmallHelm(h, 9, 0, 5, 1); h.At(-9, 0, 4).Draw(6, 6, "0 0 0 6 3 5 n;1 3 1 4 1 3 n;0 1 -1 6 1 1 N"); } break; }
                case 8: { int k = SmallPick(0, false); if (a["weapon"] == 0) foreach (int q in side) if (High(Arm(q)) < 22 && High(Arm(q)) > High(Arm(k))) k = q; for (int i = 0; i < count; i++) { int q = i < 2 ? k : SmallPick(i / 2, i % 4 > 1); var m = Arm(q); double s = i % 2 == 0 ? 1 : -1; Blit(h, m, 0, 11, -i, s * (48 - i / 2 * 18), High(m) * 0.54, s < 0); } SmallShield(h, 0, 11, -count - 1, 0); break; }
                case 9: { h.Draw(12, 2, "z0 -6 0 12 12 1 w;z1 -5 0 10 10 1 W"); for (int i = 0; i < count; i++) { var m = Arm(SmallPick(i, false)); Blit(h, m, 0, 0, -1 - i % 2, i * 360.0 / count, i % 2 == 0 ? -4 : -5); } int sh = a["shield"]; SmallShield(h, 0, 0, -4, 0); break; }
                case 10: { for (int i = 0; i < count; i++) { double t = count < 2 ? 0 : (i / (count - 1.0) - 0.5) * 2; var m = Arm(SmallPick(i, false)); Blit(h, m, 0, 5, -Abs(i - count / 2) % 2, -t * 82, -3); } SmallShield(h, 0, 5, -2, 0); if (things) SmallHelm(h, 0, 11, -4, 0); break; }
                case 11: { for (int i = 0; i < count; i++) { double t = count < 2 ? 0 : (i / (count - 1.0) - 0.5) * 2; var m = Arm(i % 3 == 0 ? 46 : SmallPick(i, false)); Blit(h, m, 0, 10, i % 2, -t * 70, -2, t > 0); } h.Draw(16, 10, "0 0 0 16 2 10 g;1 2 1 14 1 8 G"); h.At(0, 3, 0).Draw(12, 6, "2 0 1 8 10 4 1;1 4 1 10 4 4 1;0 7 1 3 3 4 1m;5 1 0 2 8 1 5;2 0 0 8 1 5 5;4 10 2 4 1 2 3"); SmallHelm(h, 0, 14, 0, 0); foreach (int s in new[] { -1, 1 }) SmallShield(h, s * 8, 8, -4, s > 0 ? 1 : 0, s * 20); if (things) h.Draw(16, 10, "3 3 -1 3 3 3 k;10 3 -1 3 3 3 k;7 3 -2 3 3 3 k"); break; }
                case 12: { int k = a["shield"] > 0 ? a["shield"] : Id(Shields, set[3]); if (k < 2) k = 5; var m = Rows(SmallShields[k]); double step = Wide(m) + 2, w = count * step + 2; SmallBoard(h, w, High(m) + 4); for (int i = 0; i < count; i++) SmallShield(h, w / 2 - 1 - step * (i + 0.5), High(m) / 2.0 + 2, z1 - 1, i); break; }
                case 13: { int n = Max(1, (count + 1) / 2), rows = count > 1 ? 2 : 1, w = n * 12 + 2, tall = rows * 13 + 2; string s = $"0 0 0 {w} {tall} 12 w;"; for (int j = 0; j < rows; j++) s += $"1 {1 + j * 13} 0 {w - 2} 12 11 0;"; h.Draw(w, 12, s + $"1 1 11 {w - 2} {tall - 2} 1 W;0 {tall} -1 {w} 1 13 W;0 0 -1 {w} 1 1 W"); for (int i = 0; i < count; i++) SmallHelm(h, w / 2.0 - 7 - i % n * 12, 1 + (rows - 1 - i / n) * 13, 0, i, true); break; }
                case 14: for (int i = 0; i < count; i++) SmallSuit(h.At((i - (count - 1) / 2.0) * 22, 0, 0), i); break;
                case 15: { int most = 0; for (int i = 0; i < count; i++) most = Max(most, High(Arm(SmallPick(i, false)))); int w = Max(12, most - 4); h.Draw(w, 6, $"0 0 0 {w} 1 6 W;2 1 2 2 {3 + count * 5} 2 wm;0 1 0 {w} 1 1 5"); for (int i = 0; i < count; i++) { var m = Arm(SmallPick(i, false)); double y = 6 + i * 5; h.Draw(w, 6, $"2 {y - 2} -1 2 1 3 wm;2 {y - 1} -1 2 1 1 5m"); Blit(h, m, High(m) / 2.0, y, -2, 90, 0); } break; }
                case 16: { double w = count * 8 + 10; h.Draw(w, 8, $"0 0 0 2 1 8 Wm;0 1 3 2 24 2 wm;2 21 3 {w - 4} 1 2 w;2 4 3 {w - 4} 1 2 w;0 25 3 2 1 2 5m"); for (int i = 0; i < count; i++) { int k = i % 3 == 2 ? 42 : i % 2 == 0 ? 40 : 41; if (a["weapon"] > 39 && a["weapon"] < 44) k = a["weapon"] - 1; var m = Arm(k); Blit(h, m, w / 2 - 6 - i * 8, 23 - High(m) * 0.5, 0, 0, High(m) / 2.0); } h.At(-w / 2 + 6, 0, -2).Draw(6, 4, "1 6 0 4 11 3 n;1 15 -1 4 1 4 5;1 8 -1 4 1 4 5;1 17 0 1 3 1 h;3 17 1 1 4 1 4;4 17 0 1 2 1 h;2 17 2 1 4 1 h;2 15 3 2 7 1 n"); if (things) h.At(w / 2 - 6, 0, -5).Draw(6, 6, "i0 0 0 6 5 6 n;i1 5 1 4 1 4 0;1 5 1 1 4 1 w;3 5 3 1 5 1 w;4 5 2 1 4 1 w;1 9 1 1 2 1 h;3 10 3 1 2 1 4;4 9 2 1 2 1 h"); break; }
                case 17: { h.Draw(20, 10, "l3 0 1 8 18 5 w;l16 0 1 11 18 5 w;l9 0 9 9 18 6 w;l10 0 9 10 18 6 w;z0 4 3 20 20 3 y;z0 4 2 20 20 1 h;z2 6 2 16 16 1 k;z4 8 2 12 12 1 b;z6 10 2 8 8 1 r;z8 12 2 4 4 1 y"); for (int i = 0; i < count; i++) { double q = Any(i, 71) * 14 - 7, r = Any(i, 72) * 14 - 7; if (i == 0) { q = 0; r = 0; } h.At(0, 0, 0).Draw(20, 10, $"{Floor(10 + q * 0.8)} {Floor(14 + r * 0.8)} -4 1 1 6 w;{Floor(10 + q * 0.8)} {Floor(14 + r * 0.8)} -5 1 2 2 {(i % 2 == 0 ? 'h' : 'r')}"); } if (things) h.Draw(20, 10, "1 0 -4 1 1 7 w;1 0 -5 1 2 2 h;16 0 -2 4 1 4 y"); break; }
                case 18: { h.Draw(20, 18, "o1 -4 1 18 13 16 g;o3 1 4 12 11 11 G;o10 -3 -1 9 9 9 S;o0 -3 9 8 8 8 S;0 0 4 3 2 3 e;15 0 12 3 2 3 e;5 9 5 4 1 2 e"); int k = SmallPick(0, false); var m = Arm(k); Blit(h, m, 0, 11 + High(m) * 0.62, 0, 180, 0, false, 9); if (things) h.Draw(20, 18, "2 6 3 1 1 1 y;14 7 4 1 1 1 y;17 0 2 1 2 1 r;1 0 14 1 2 1 h"); break; }
                case 19: { h.Draw(28, 16, "0 0 0 28 2 16 g;1 2 1 26 2 14 G;3 4 3 22 8 10 g;2 12 2 24 2 12 G;9 3 1 10 11 1 4;9 13 1 10 2 13 4;9 4 0 1 9 1 5m;13 6 0 2 5 1 5;12 8 0 4 1 1 5"); int k = SmallPick(0, false); var m = Arm(k); Blit(h, m, 0, 14, -1, 0, 0); if (things) h.Draw(28, 16, "4 14 5 2 3 2 hm;4 17 5 1 1 1 zm;5 14 9 2 2 2 hm;5 16 9 1 1 1 zm;1 4 0 2 1 2 hm;1 5 0 1 1 1 zm"); break; }
                case 20: { h.Draw(26, 16, "o1 -3 1 24 6 14 n;o3 -2 2 20 6 12 e;0 0 3 26 1 10 e;3 0 0 20 1 16 e;4 1 12 3 2 2 g;17 1 1 3 2 2 g;14 1 13 2 2 2 G"); int k = SmallPick(0, false); var m = Arm(k); Blit(h, m, -3, 3 + High(m) * 0.9, 1, 180, 0, false, 2); SmallHelm(h, -3, 1.0 + High(m) * 0.9 - 2, 1, 0); SmallShield(h, 6, 7, -2, 0, -14); if (things) h.Draw(26, 16, "3 2 5 1 2 1 r;5 2 3 1 2 1 r;4 2 7 1 2 1 h;21 2 9 2 2 2 h;21 4 9 1 1 1 z"); break; }
                case 21: { h.Draw(14, 2, "z1 1 0 12 13 1 w;1 6 0 12 6 1 w;z2 2 -1 10 11 1 W"); h.At(0, 0, -7).Draw(12, 0, SmallBeasts[a["beast"]].Replace("4 9 3 4 3 3 4", "5 10 3 2 2 3 4")); break; }
                default: { if (count == 1) { var m = Arm(SmallPick(0, false)); double z = 0; if (board > 1) { SmallBoard(h, Wide(m) + 4, High(m) + 4); z = z1 - 1; Blit(h, m, 0, 2, z, 0, 0); } else Blit(h, m, 0, 0, 0, 0, 0); break; } double w; if (board > 1) { w = SmallWide(false, 2, out int most) + 4; SmallBoard(h, w, most + 4); SmallRow(h, false, 2, z1 - 1, false, out _, 2); } else SmallRow(h, false, 0, 0, false, out _, 2); break; }
            }
        }
        // armour on a stand with a cross and a foot
        void SmallSuit(Hand h, int i)
        {
            h.Draw(16, 10, "3 0 1 10 1 8 W;6 1 4 4 12 2 w"); int e = era; bool plate = e == 0 || e == 6 || e == 9 || e == 10, jp = e == 4;
            if (jp) h.Draw(16, 10, "3 1 2 4 8 3 4m;3 3 1 4 1 1 5m;3 6 1 4 1 1 5m;4 8 2 8 3 6 4;4 11 2 8 9 6 4;4 13 1 8 1 1 5;4 16 1 8 1 1 5;5 10 1 6 1 7 3;0 12 2 4 9 6 4m;0 14 1 4 1 1 5m;0 17 1 4 1 1 5m;1 7 3 2 5 3 3m;6 20 3 4 2 4 k;5 21 1 6 5 5 3;6 23 0 4 1 1 k;6 21 0 4 1 1 h");
            else if (plate) h.Draw(16, 10, "3 1 2 4 9 4 1m;4 5 1 2 2 1 2m;3 1 0 4 1 2 1m;4 9 2 8 3 6 1;3 8 2 4 2 5 1m;4 12 1 8 8 7 1;7 12 0 2 8 1 2;4 12 1 8 1 7 5;1 17 1 4 4 6 1m;0 11 2 3 7 4 1m;0 9 2 3 2 4 3m;0 14 2 3 1 4 5m;6 20 3 4 2 4 3");
            else h.Draw(16, 10, "4 4 2 8 5 6 9;4 4 2 1 5 6 nm;6 4 1 1 5 1 nm;4 9 1 8 10 7 1;5 11 0 6 1 1 5;5 14 0 2 3 1 2m;4 9 1 8 1 7 5;2 16 2 3 4 6 1m;1 13 2 2 4 5 9m;3 1 2 3 4 2 1m;6 19 3 4 3 4 w");
            SmallHelm(h, 0, plate ? 22 : jp ? 23 : 21, -0.5, i); if (e == 1) h.Draw(16, 10, "4 9 1 8 10 7 3;4 12 0 8 1 1 n;7 13 0 2 2 1 5;1 15 2 14 5 7 N"); if (things) { SmallShield(h, 8, 6, -5, i); int k = SmallPick(i, true); var m = Arm(k); Blit(h, m, -9, 0, 0, 0, 0); }
        }
        public GeneratedShape Build()
        {
            if (a["size"] < 160) { Small(); Join(g.S, 3); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S; }
            switch (kind)
            {
                case 0: OnWall(); break; case 1: Laid(); break; case 2: Rack(); break; case 3: Poles(); break; case 4: Round_(); break; case 5: Barrel(); break; case 6: Crate(); break; case 7: Pyramid(); break; case 8: Crossed(); break; case 9: Star(); break; case 10: Fan(); break; case 11: Panoply(); break;
                case 12: ShieldRow(); break; case 13: HelmetRow(); break; case 14: Suits(); break; case 15: LowStand(); break; case 16: Bows(); break; case 17: Target(); break; case 18: InStone(); break; case 19: Altar(); break; case 20: Fallen(); break; case 21: Trophies(); break; default: Single(); break;
            }
            if (kind > 1 && kind < 8 || kind > 13 && kind != 16 && kind < 21) Level(g.S); Crumbs(g.S, 3, 1600, !apart); Join(g.S, Max(1, (int)Ceiling(a["size"] / 200.0))); GeneratorTools.CheckVoxelBudget(g.S.CountSolid()); return g.S;
        }
        void Single()
        {
            int n = count; double gap = 3; var ks = new int[n]; for (int i = 0; i < n; i++) ks[i] = a["weapon"] > 0 || n <= 6 || a["era"] > 0 ? Pick(i) : Mod(i + (seed - 1) * n, Weapons.Length); double x = -Sum(ks, gap) / 2; int style = Back(0); double z = 0;
            if (style > 0) { double top = 0; foreach (int k in ks) top = Max(top, Draw(k).Top); Slab(style, -x + 3, -3, top + 3, top * 0.62, top * 0.16); z = Front(style) - 0.4; } else if (n > 1) apart = true;
            foreach (int k in ks) { var r = Reach(k, true); Arm(k, n == 1 ? 0 : x - r.lo, 0, z, 0, 1, 0, 0); x += r.hi - r.lo + gap; }
        }
    }

    // A weapon is a flat drawing: x across it, y along it from the butt at 0. Inks: s steel, e bright edge, f groove, p pattern steel, n runes, g fittings, h and b dark iron,
    // l leather, d braid, w and v wood, k and c cloth, i stripes, q chain, j gem, o bone, r string, x a hole. P corners, S soft outline, L line from one half width to another, O oval;
    // T half thickness (0: round), Z sharp sides (1 right, 2 left, 3 both), M/N mirror on and off, R n times around, @ dx dy size turn.
    sealed class Sketch
    {
        sealed class Part { public double[] P; public double Half = 99, W0 = -1, W1 = -1, T, X0 = 1e9, Y0 = 1e9, X1 = -1e9, Y1 = -1e9, Rx, Ry; public char Ink; public int Edge; }
        readonly List<Part> parts = new List<Part>();
        public double Lo = 1e9, Hi = -1e9, Low = 1e9, Top = -1e9, Deep;
        public Sketch(string s)
        {
            var t = s.Split(' '); int i = 0, times = 1, edge = 0; char ink = 's'; bool mirror = false; double mx = 0, my = 0, size = 1, turn = 0, thick = 0.5;
            double[] Numbers()
            {
                var r = new List<double>();
                for (; i < t.Length && t[i].Length > 0 && (t[i][0] == '-' || t[i][0] == '.' || t[i][0] >= '0' && t[i][0] <= '9'); i++) foreach (var v in t[i].Split(',')) r.Add(double.Parse(v, System.Globalization.CultureInfo.InvariantCulture));
                return r.ToArray();
            }
            void Put(double[] p, double w0, double w1, double rx, double ry, int side)
            {
                var q = new Part { P = p, W0 = w0, W1 = w1, T = thick, Ink = ink, Edge = side, Rx = rx, Ry = ry }; double w = Max(0, Max(w0, w1));
                for (int k = 0; k < p.Length; k += 2) { q.X0 = Min(q.X0, p[k] - Max(w, rx)); q.X1 = Max(q.X1, p[k] + Max(w, rx)); q.Y0 = Min(q.Y0, p[k + 1] - Max(w, ry)); q.Y1 = Max(q.Y1, p[k + 1] + Max(w, ry)); }
                if (w0 < 0 && rx <= 0) { double area = 0, round = 0; for (int k = 0, j = p.Length - 2; k < p.Length; j = k, k += 2) { area += p[j] * p[k + 1] - p[k] * p[j + 1]; round += Sqrt(Sq(p[k] - p[j]) + Sq(p[k + 1] - p[j + 1])); } q.Half = Abs(area) / 2 / Max(1e-9, round); }
                parts.Add(q); if (ink == 'x') return; Lo = Min(Lo, q.X0); Hi = Max(Hi, q.X1); Low = Min(Low, q.Y0); Top = Max(Top, q.Y1); Deep = Max(Deep, thick > 0 ? thick : rx > 0 ? Min(rx, ry) : w);
            }
            void Add(double[] p, double w0 = -1, double w1 = -1, double rx = 0, double ry = 0)
            {
                for (int q = 0; q < times; q++)
                {
                    double an = -q * 2 * PI / times - turn * PI / 180, cs = Cos(an) * size, sn = Sin(an) * size; var o = new double[p.Length];
                    for (int k = 0; k < p.Length; k += 2) { o[k] = p[k] * cs - p[k + 1] * sn + mx; o[k + 1] = p[k] * sn + p[k + 1] * cs + my; }
                    Put(o, w0 < 0 ? w0 : w0 * size, w1 < 0 ? w1 : w1 * size, rx * size, ry * size, edge); if (!mirror) continue;
                    var m = (double[])o.Clone(); for (int k = 0; k < m.Length; k += 2) m[k] = -m[k]; Put(m, w0 < 0 ? w0 : w0 * size, w1 < 0 ? w1 : w1 * size, rx * size, ry * size, edge == 1 ? 2 : edge == 2 ? 1 : edge);
                }
                times = 1;
            }
            while (i < t.Length)
            {
                string c = t[i++];
                if (c == "M" || c == "N") { mirror = c == "M"; continue; }
                if (c == "R") { times = int.Parse(t[i++]); continue; }
                if (c.Length == 1 && c[0] >= 'a' && c[0] <= 'z') { ink = c[0]; continue; }
                var v = Numbers();
                if (c == "@") { mx = v[0]; my = v[1]; size = v[2] / 100; turn = v[3]; }
                else if (c == "T") thick = v[0];
                else if (c == "Z") edge = (int)v[0];
                else if (c == "P") Add(v);
                else if (c == "S") Add(Curve(v, true));
                else if (c == "L") { var p = new double[v.Length - 2]; Array.Copy(v, 2, p, 0, p.Length); Add(p.Length > 4 ? Curve(p, false) : p, v[0], v[1]); }
                else if (c == "O") Add(new[] { v[0], v[1] }, -1, -1, v[2], v[3]);
            }
        }
        static double[] Curve(double[] p, bool closed)
        {
            int m = p.Length / 2, n = closed ? m : m - 1, steps = 6; var o = new List<double>();
            double V(int i, int j) => p[(closed ? (i + m) % m : Clamp(i, 0, m - 1)) * 2 + j];
            for (int i = 0; i < n; i++) for (int k = 0; k < steps; k++) { double t = k / (double)steps; for (int j = 0; j < 2; j++) o.Add(0.5 * (2 * V(i, j) + (V(i + 1, j) - V(i - 1, j)) * t + (2 * V(i - 1, j) - 5 * V(i, j) + 4 * V(i + 1, j) - V(i + 2, j)) * t * t + (3 * V(i, j) - V(i - 1, j) - 3 * V(i + 1, j) + V(i + 2, j)) * t * t * t)); }
            if (!closed) { o.Add(p[p.Length - 2]); o.Add(p[p.Length - 1]); }
            return o.ToArray();
        }
        /// <summary>The ink at a point or 'x'; half: how far the weapon reaches to both sides there; sharp: the ground edge of a blade.</summary>
        public char At(double x, double y, double thin, double rim, bool level, out double half, out bool sharp)
        {
            half = 0; sharp = false;
            for (int i = parts.Count - 1; i >= 0; i--)
            {
                var q = parts[i]; double far = thin * 1.42; if (x < q.X0 - far || x > q.X1 + far || y < q.Y0 - far || y > q.Y1 + far) continue;
                if (q.Rx > 0) { double rx = Max(q.Rx, thin), ry = Max(q.Ry, thin), r = Sq((x - q.P[0]) / rx) + Sq((y - q.P[1]) / ry); if (r > 1) continue; half = q.T > 0 ? q.T : Min(rx, ry) * Sqrt(1 - r); }
                else if (q.W0 >= 0) { double m = Near(q, x, y, thin, level); if (m < 0) continue; half = q.T > 0 ? q.T : m; }
                else { if (!In(q.P, x, y) && !(q.Half < thin && Close(q.P, x, y, thin - q.Half))) continue; half = q.T > 0 ? q.T : 0.5; if (q.Edge != 0) sharp = (q.Edge & 1) != 0 && !In(q.P, x + rim, y) || (q.Edge & 2) != 0 && !In(q.P, x - rim, y); if (sharp) half *= 0.5; }
                return q.Ink;
            }
            return 'x';
        }
        static bool In(double[] p, double x, double y)
        {
            bool o = false; for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2) if (p[i + 1] > y != p[j + 1] > y && x < (p[j] - p[i]) * (y - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) o = !o;
            return o;
        }
        static bool Close(double[] p, double x, double y, double far)
        {
            for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2) { double dx = p[i] - p[j], dy = p[i + 1] - p[j + 1], t = Clamp(((x - p[j]) * dx + (y - p[j + 1]) * dy) / Max(1e-9, dx * dx + dy * dy), 0, 1); if (Sq(x - p[j] - dx * t) + Sq(y - p[j + 1] - dy * t) <= far * far) return true; }
            return false;
        }
        static double Near(Part q, double x, double y, double thin, bool level)
        {
            var p = q.P; int n = p.Length / 2 - 1; double best = -1;
            for (int i = 0; i < n; i++)
            {
                double ax = p[i * 2], ay = p[i * 2 + 1], dx = p[i * 2 + 2] - ax, dy = p[i * 2 + 3] - ay, t = Clamp(((x - ax) * dx + (y - ay) * dy) / Max(1e-9, dx * dx + dy * dy), 0, 1);
                double w = Max(level ? thin * (Abs(dx) + Abs(dy)) / Max(1e-9, Sqrt(dx * dx + dy * dy)) : thin, q.W0 + (q.W1 - q.W0) * (i + t) / n), d = Sq(w) - Sq(x - ax - dx * t) - Sq(y - ay - dy * t); if (d >= 0) best = Max(best, Sqrt(d));
            }
            return best;
        }
    }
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
    /// <summary>Radius at the height y of a turned profile { y0, r0, y1, r1, ... }; below or above it 0.</summary>
    static double Radius(double[] p, double y)
    {
        if (y < p[0] || y > p[p.Length - 2]) return 0;
        for (int i = 0; i + 3 < p.Length; i += 2)
            if (y <= p[i + 2] && p[i + 2] > p[i]) return p[i + 1] + (p[i + 3] - p[i + 1]) * (y - p[i]) / (p[i + 2] - p[i]);
        return p[p.Length - 1];
    }
    /// <summary>Turned body about the vertical through (cx, cz); hollow leaves walls of that thickness, open above.</summary>
    static void Lathe(Pen g, double cx, double cz, double[] prof, byte c, double hollow = 0, Func<double, double, byte> paint = null)
    {
        double r = 0; for (int i = 1; i < prof.Length; i += 2) r = Max(r, prof[i]);
        g.Fill(cx - r, prof[0], cz - r, cx + r, prof[prof.Length - 2], cz + r, (x, y, z) =>
        {
            double q = Sqrt(Sq(x - cx) + Sq(z - cz)), m = Radius(prof, y);
            if (q > m && !(m > 0.4 && Abs(x - cx) <= 0.51 && Abs(z - cz) <= 0.51) || hollow > 0 && y > prof[0] + hollow && q < m - hollow) return 0;
            return paint == null ? c : paint(y, Atan2(z - cz, x - cx));
        });
    }
    static void Ball(Pen g, double cx, double cy, double cz, double rx, double ry, double rz, byte c) =>
        g.Fill(cx - rx, cy - ry, cz - rz, cx + rx, cy + ry, cz + rz, (x, y, z) => Sq((x - cx) / rx) + Sq((y - cy) / ry) + Sq((z - cz) / rz) <= 1 ? c : 0);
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
    // ---- heraldry ----
    // A figure is drawn in a square from -100 to 100 with y up. Inks: a the figure, b its lines, c its second colour, x the field again.
    // P corners, S soft outline, L line from one half width to another, O oval; M/N mirror on and off, R n times around, @ dx dy size turn.
    sealed class Figure
    {
        readonly List<(double[] p, double w0, double w1, char ink, double x0, double y0, double x1, double y1)> parts = new List<(double[], double, double, char, double, double, double, double)>();
        public Figure(string s)
        {
            var t = s.Split(' '); int i = 0, times = 1; char ink = 'a'; bool mirror = false; double mx = 0, my = 0, size = 1, turn = 0;
            double[] Numbers()
            {
                var r = new List<double>();
                for (; i < t.Length && t[i].Length > 0 && (t[i][0] == '-' || t[i][0] >= '0' && t[i][0] <= '9'); i++) foreach (var v in t[i].Split(',')) r.Add(double.Parse(v, System.Globalization.CultureInfo.InvariantCulture));
                return r.ToArray();
            }
            void Add(double[] p, double w0, double w1)
            {
                for (int q = 0; q < times; q++)
                {
                    double an = -q * 2 * PI / times - turn * PI / 180, cs = Cos(an) * size, sn = Sin(an) * size; var o = new double[p.Length];
                    for (int k = 0; k < p.Length; k += 2) { o[k] = p[k] * cs - p[k + 1] * sn + mx; o[k + 1] = p[k] * sn + p[k + 1] * cs + my; }
                    Put(o, w0 * size, w1 * size); if (!mirror) continue;
                    var m = (double[])o.Clone(); for (int k = 0; k < m.Length; k += 2) m[k] = -m[k]; Put(m, w0 * size, w1 * size);
                }
                times = 1;
            }
            void Put(double[] p, double w0, double w1)
            {
                double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9; for (int k = 0; k < p.Length; k += 2) { x0 = Min(x0, p[k]); x1 = Max(x1, p[k]); y0 = Min(y0, p[k + 1]); y1 = Max(y1, p[k + 1]); }
                parts.Add((p, w0, w1, ink, x0, y0, x1, y1));
            }
            while (i < t.Length)
            {
                string c = t[i++];
                if (c == "M" || c == "N") { mirror = c == "M"; continue; }
                if (c == "R") { times = int.Parse(t[i++]); continue; }
                if (c.Length == 1 && "abcx".IndexOf(c[0]) >= 0) { ink = c[0]; continue; }
                var v = Numbers();
                if (c == "@") { mx = v[0]; my = v[1]; size = v[2] / 100; turn = v[3]; }
                else if (c == "P") Add(v, -1, -1);
                else if (c == "S") Add(Curve(v, true), -1, -1);
                else if (c == "L") { var p = new double[v.Length - 2]; Array.Copy(v, 2, p, 0, p.Length); Add(p.Length > 4 ? Curve(p, false) : p, v[0], v[1]); }
                else if (c == "O") { var p = new double[56]; for (int k = 0; k < 28; k++) { p[k * 2] = v[0] + v[2] * Cos(k * PI / 14); p[k * 2 + 1] = v[1] + v[3] * Sin(k * PI / 14); } Add(p, -1, -1); }
            }
        }
        static double[] Curve(double[] p, bool closed)
        {
            int m = p.Length / 2, n = closed ? m : m - 1, steps = 6; var o = new List<double>();
            double V(int i, int j) => p[(closed ? (i + m) % m : Clamp(i, 0, m - 1)) * 2 + j];
            for (int i = 0; i < n; i++) for (int k = 0; k < steps; k++) { double t = k / (double)steps; for (int j = 0; j < 2; j++) o.Add(0.5 * (2 * V(i, j) + (V(i + 1, j) - V(i - 1, j)) * t + (2 * V(i - 1, j) - 5 * V(i, j) + 4 * V(i + 1, j) - V(i + 2, j)) * t * t + (3 * V(i, j) - V(i - 1, j) - 3 * V(i + 1, j) + V(i + 2, j)) * t * t * t)); }
            if (!closed) { o.Add(p[p.Length - 2]); o.Add(p[p.Length - 1]); }
            return o.ToArray();
        }
        /// <summary>The figure as n x n cells of ink (0 none), the first row is the top one.</summary>
        public char[,] Raster(int n, bool flip = false)
        {
            var g = new char[n, n]; double px = 200.0 / n, thin = 0.55 * px;
            System.Threading.Tasks.Parallel.For(0, n, r =>
            {
                double y = 100 - (r + 0.5) * px;
                foreach (var q in parts)
                {
                    double w = q.w0 < 0 ? 0 : Max(thin, Max(q.w0, q.w1)); if (y < q.y0 - w || y > q.y1 + w) continue;
                    int c0 = Max(0, (int)((q.x0 - w + 100) / px) - 1), c1 = Min(n - 1, (int)((q.x1 + w + 100) / px) + 1);
                    for (int c = c0; c <= c1; c++) { double x = -100 + (c + 0.5) * px; if (q.w0 < 0 ? In(q.p, x, y) : Near(q.p, x, y, q.w0, q.w1, thin)) g[r, flip ? n - 1 - c : c] = q.ink; }
                }
            });
            return g;
        }
        static bool In(double[] p, double x, double y)
        {
            bool o = false; for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2) if (p[i + 1] > y != p[j + 1] > y && x < (p[j] - p[i]) * (y - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) o = !o;
            return o;
        }
        static bool Near(double[] p, double x, double y, double w0, double w1, double thin)
        {
            int n = p.Length / 2 - 1;
            for (int i = 0; i < n; i++)
            {
                double ax = p[i * 2], ay = p[i * 2 + 1], dx = p[i * 2 + 2] - ax, dy = p[i * 2 + 3] - ay, t = Clamp(((x - ax) * dx + (y - ay) * dy) / Max(1e-9, dx * dx + dy * dy), 0, 1);
                if (Sq(x - ax - dx * t) + Sq(y - ay - dy * t) <= Sq(Max(thin, w0 + (w1 - w0) * (i + t) / n))) return true;
            }
            return false;
        }
    }
    static readonly string[] Figures = {
        "None|None|Нет|",
        "Lion|Lion|Лев|a L 6 5 32,-30 60,-36 74,-12 58,10 58,32 74,44 S 72,40 90,50 94,66 86,72 90,84 78,92 74,80 64,74 68,62 58,54 L 17 14 -6,34 12,6 24,-26 S -14,44 14,42 30,20 38,-6 46,-28 34,-48 10,-46 2,-26 -10,-6 -26,12 -34,32 P -6,92 2,82 14,82 10,72 24,68 14,58 26,48 14,42 22,28 8,28 8,12 -6,18 -14,4 -24,16 -36,10 -34,28 -42,40 -30,56 L 10 7 -14,30 -36,24 -48,38 -64,46 O -67 47 9 8 L 10 7 -8,8 -32,-6 -46,4 -62,2 O -66 2 9 8 L 17 10 22,-30 -6,-40 -22,-50 L 9 7 -20,-50 -14,-64 -18,-74 L 6 6 -18,-76 -38,-78 L 17 11 28,-34 38,-56 L 9 7 38,-58 26,-74 28,-88 L 6 6 26,-90 4,-92 S -10,88 2,78 2,62 -8,50 -22,48 -34,40 -44,44 -34,54 -52,56 -56,66 -46,74 -34,78 -26,88 P -16,84 -12,98 -2,82 c L 3 2 -36,50 -48,48 -56,52 L 3 1 -72,54 -82,60 L 3 1 -75,47 -88,47 L 3 1 -72,41 -82,35 L 3 1 -72,8 -82,14 L 3 1 -75,1 -88,1 L 3 1 -72,-5 -82,-11 L 3 1 -42,-75 -50,-80 L 3 1 -40,-81 -46,-88 L 3 1 0,-89 -8,-94 L 3 1 2,-95 -4,-100 b O -34 68 4 4 L 2 2 -6,70 4,60 2,46 L 2 2 -24,40 -18,28 -8,30 L 2 2 4,-22 20,-16 32,-26",
        "Griffin|Griffin|Грифон|a L 6 5 32,-30 60,-40 78,-20 64,-2 72,12 S 70,8 84,14 90,28 80,40 72,30 62,24 S 2,26 14,54 12,78 26,98 30,78 42,90 46,70 60,78 60,58 72,58 68,40 76,32 60,20 40,8 20,4 L 16 14 -8,34 10,6 24,-26 S -14,40 10,36 28,18 38,-6 46,-28 34,-48 10,-46 2,-26 -10,-6 -24,12 -30,30 L 9 6 -12,28 -36,20 -50,30 L 9 6 -6,6 -32,-10 -50,-2 L 17 10 22,-30 -6,-40 -22,-50 L 9 7 -20,-50 -14,-64 -18,-74 L 6 6 -18,-76 -38,-78 L 17 11 28,-34 38,-56 L 9 7 38,-58 26,-74 28,-88 L 6 6 26,-90 4,-92 L 13 11 -14,34 -20,58 O -26 70 17 15 P -20,80 -2,100 -4,76 c L 4 2 -50,30 -68,42 L 4 2 -50,30 -72,28 L 4 2 -50,30 -64,16 L 4 2 -50,-2 -68,8 L 4 2 -50,-2 -72,-4 L 4 2 -50,-2 -64,-16 L 3 1 -42,-75 -50,-80 L 3 1 -40,-81 -46,-88 L 3 1 0,-89 -8,-94 L 3 1 2,-95 -4,-100 S -36,82 -54,80 -66,62 -62,48 -52,60 -38,58 b O -30 73 4 4 L 2 2 14,30 26,58 28,82 L 2 2 22,22 40,50 44,74 L 2 2 32,18 52,38 60,62 L 2 2 -10,62 -6,50 -10,36 L 2 2 -38,64 -52,66",
        "Dragon|Dragon|Дракон|a S -4,24 0,56 14,80 38,98 40,80 60,86 58,66 80,64 72,46 92,34 74,24 52,20 44,2 24,4 L 16 14 -14,34 4,10 14,-16 L 14 9 14,-14 10,-40 26,-60 52,-60 L 9 5 52,-60 74,-48 70,-28 52,-30 L 5 3 52,-30 44,-40 50,-48 P 40,-52 56,-38 60,-56 L 12 9 -14,36 -24,54 -28,64 S -20,82 -8,74 -12,60 -28,52 -46,46 -60,48 -46,56 -66,60 -72,70 -56,74 -42,80 P -24,78 -6,98 -12,74 P -36,80 -26,98 -24,78 L 11 6 0,-12 -22,-26 -14,-44 -20,-58 L 8 5 -8,14 -34,6 -44,16 c L 4 2 -20,-58 -40,-62 L 4 2 -20,-58 -30,-74 L 4 2 -20,-58 -8,-74 L 4 2 -44,16 -62,24 L 4 2 -44,16 -62,8 L 4 2 -44,16 -48,-2 S -58,54 -76,52 -84,60 -96,54 -86,48 -98,42 -80,40 b O -42 70 4 4 L 2 2 4,26 20,60 36,86 L 2 2 14,22 40,54 56,72 L 2 2 26,16 56,40 74,50 L 2 2 -20,22 -6,30 L 2 2 -10,8 4,16 L 2 2 -2,-6 12,0 L 2 2 0,-22 16,-18",
        "Unicorn|Unicorn|Единорог|a L 7 4 36,-22 62,-20 70,-44 84,-60 L 5 3 38,-20 70,-10 80,-28 92,-34 L 15 13 -8,30 10,8 28,-18 S -16,34 6,34 28,14 40,-6 46,-26 34,-44 14,-40 2,-22 -14,0 -24,14 L 12 9 -10,28 -12,50 -18,64 S -10,80 -2,68 -12,56 -26,54 -44,40 -54,40 -58,48 -50,58 -40,70 -26,80 P -20,78 -12,96 -8,74 L 8 5 -16,22 -40,24 -44,6 L 6 6 -44,4 -52,-2 L 8 5 -10,4 -36,-2 -42,-22 L 6 6 -42,-24 -50,-30 L 14 7 26,-26 0,-40 -8,-50 L 7 5 -8,-50 0,-70 -6,-80 L 14 8 34,-32 40,-56 L 7 5 40,-56 28,-76 30,-88 S -10,80 6,82 10,66 20,62 12,50 24,42 12,34 18,24 2,24 -2,44 c P -38,72 -30,76 -66,104 S -44,8 -40,0 -50,-8 -60,-6 S -42,-20 -38,-28 -48,-36 -58,-34 S -2,-76 -2,-86 -16,-90 -22,-86 S 34,-84 34,-96 20,-98 14,-94 b O -30 68 3 3 O -52 48 2 2 L 2 2 4,-20 20,-12 34,-22",
        "Horse|Horse|Конь|a L 9 5 36,-20 64,-14 74,-38 90,-58 L 7 4 38,-18 72,-2 84,-24 97,-34 L 16 14 -8,30 10,8 28,-18 S -16,36 6,36 28,16 40,-6 48,-26 34,-46 14,-42 2,-22 -14,0 -26,14 L 13 10 -10,30 -12,52 -18,66 S -10,84 0,70 -10,56 -26,54 -44,38 -56,38 -60,48 -52,58 -42,72 -28,82 P -22,80 -14,98 -8,76 L 9 6 -16,22 -42,24 -46,6 L 9 6 -10,4 -38,-2 -44,-22 L 15 8 26,-26 0,-40 -10,-50 L 8 6 -8,-50 0,-70 -6,-80 L 15 9 34,-32 42,-56 L 8 6 42,-56 30,-76 32,-88 S -12,86 8,86 12,70 24,66 14,52 28,42 14,34 20,22 2,24 -2,46 c S -46,10 -42,0 -52,-10 -64,-6 S -44,-20 -40,-30 -50,-38 -62,-34 S -2,-76 -2,-86 -16,-92 -24,-86 S 36,-84 36,-96 22,-100 14,-94 b O -32 69 3 3 O -54 47 2 2 L 2 2 4,-20 20,-12 36,-22",
        "Bear|Bear|Медведь|a L 22 20 -4,34 10,0 20,-28 S -16,48 14,48 36,24 44,-8 46,-34 26,-52 4,-46 -8,-20 -22,6 -32,30 L 13 10 -14,32 -40,30 -54,44 O -58 48 12 10 L 13 10 -8,4 -36,-6 -52,4 O -56 6 12 10 L 19 13 18,-34 -8,-52 -14,-68 L 9 9 -14,-78 -34,-82 L 19 14 32,-38 36,-62 L 12 11 36,-64 32,-80 L 9 9 32,-88 10,-91 S -6,88 12,78 14,58 0,46 -20,48 -34,48 -50,50 -54,62 -44,70 -32,76 -20,88 O -2 86 9 9 c L 3 1 -64,56 -76,66 L 3 1 -68,50 -82,52 L 3 1 -67,43 -80,38 L 3 1 -64,14 -76,20 L 3 1 -68,6 -82,6 L 3 1 -65,-1 -78,-8 L 3 1 -40,-82 -50,-88 L 3 1 4,-91 -6,-97 L 2 2 -40,52 -52,48 b O -26 70 4 4 O -52 60 4 4 L 2 2 -30,52 -46,54 L 2 2 0,-28 18,-20 34,-32 L 2 2 -16,20 -2,10 6,20",
        "Wolf|Wolf's head|Голова волка|a S -8,72 16,56 36,34 48,6 52,-24 P 52,-24 48,-88 36,-62 26,-96 14,-66 2,-94 -8,-60 -22,-82 -24,-50 -10,-20 S -18,50 -40,44 -64,26 -92,16 -94,4 -78,-2 -56,0 -34,2 -58,-10 -80,-16 -76,-26 -54,-30 -30,-24 -14,-22 10,-40 40,-60 56,-30 46,10 30,44 6,62 P -14,48 -12,96 12,60 P 8,60 24,94 32,44 b P -44,32 -28,36 -34,26 P -94,14 -84,18 -82,6 -92,4 L 2 2 16,44 34,14 34,-16 L 2 2 4,20 14,-4 10,-26 L 2 2 20,-20 26,-44 L 2 2 -4,56 2,78 c S -34,0 -56,-8 -76,-12 -92,-6 -84,-14 -64,-18 -36,-12 x P -74,-1 -70,-10 -66,0 P -54,1 -50,-7 -46,2 P -62,-16 -58,-8 -54,-20",
        "Boar|Boar's head|Голова кабана|a S -98,4 -96,22 -76,28 -44,42 -16,58 12,60 42,54 62,34 72,6 66,-30 50,-50 20,-48 -10,-38 -36,-38 -62,-40 -74,-30 -58,-20 -34,-12 -62,-6 -88,-8 P 58,40 72,54 74,32 92,36 82,14 100,8 84,-8 96,-24 78,-28 82,-48 58,-46 P 2,52 14,90 32,52 P -38,42 -32,60 -20,50 -12,70 0,54 8,60 c P -70,-22 -80,10 -72,16 -60,-20 P -48,-20 -56,6 -48,12 -38,-18 b P -40,24 -22,30 -28,16 O -90 8 4 5 L 2 2 36,38 48,10 42,-24 L 2 2 20,28 28,4 22,-20 L 2 2 14,78 17,58 L 2 2 -62,-8 -36,-13",
        "Stag|Stag's head|Голова оленя|M a S 0,24 16,26 22,10 14,-14 12,-44 8,-60 0,-64 -8,-60 -12,-44 -14,-14 -22,10 -16,26 S 16,16 34,30 56,28 44,14 24,8 L 6 4 10,24 22,48 46,54 66,74 70,96 L 5 3 22,46 16,66 22,84 L 5 3 42,53 40,72 48,90 L 5 3 58,66 80,72 90,88 L 5 3 52,57 74,54 92,62 L 4 3 14,34 4,46 6,58 b O 12 2 4 5 O 5 -54 3 3 L 2 2 22,16 40,22 L 2 2 6,-20 6,-40 N c P -7,16 0,26 7,16 0,4",
        "Bull|Bull's head|Голова быка|M a S 0,42 20,42 32,24 26,2 20,-30 22,-52 12,-68 0,-70 -12,-68 -22,-52 -20,-30 -26,2 -32,24 -20,42 S 28,28 48,32 66,24 56,12 34,10 c L 11 3 18,40 46,44 70,60 76,82 66,98 b O 18 10 5 5 O 9 -56 4 5 L 2 2 14,-62 0,-66 L 2 2 32,22 52,22 L 2 2 8,40 6,28 N b L 2 2 0,42 0,24 c L 3 3 -10,-60 -12,-76 0,-86 12,-76 10,-60",
        "Fish|Two fishes|Две рыбы|a S -86,34 -66,52 -30,58 6,50 36,36 62,38 88,58 82,34 90,8 62,24 36,24 6,12 -30,10 -66,18 P -26,56 -6,74 10,50 P -20,12 -4,-2 8,14 S 86,-34 66,-16 30,-10 -6,-18 -36,-32 -62,-30 -88,-10 -82,-34 -90,-60 -62,-44 -36,-44 -6,-56 30,-58 66,-50 P 26,-12 6,6 -10,-18 P 20,-56 4,-70 -8,-54 b O -66 38 4 4 O 66 -30 4 4 L 2 2 -50,50 -44,34 -50,18 L 2 2 50,-18 44,-34 50,-50 L 2 2 -28,46 -22,34 -28,22 L 2 2 -8,42 -2,31 -8,20 L 2 2 28,-22 22,-34 28,-46 L 2 2 8,-26 2,-37 8,-48",
        "Snake|Staff and snake|Посох и змея|c L 5 5 0,-98 0,78 O 0 86 11 11 a L 4 9 -8,-92 26,-74 24,-52 -20,-38 -30,-14 14,2 32,24 -2,42 -28,54 S -20,46 -36,44 -52,52 -50,62 -34,66 -20,62 b O -38 58 3 3 c L 2 1 -52,56 -66,56",
        "Eagle|Eagle|Орёл|M a L 9 7 12,8 32,22 48,46 60,72 76,78 82,66 L 7 5 70,72 98,46 L 8 5 62,64 98,18 L 8 5 54,52 92,-10 L 8 5 44,38 80,-30 L 8 5 34,24 60,-42 L 8 5 22,14 38,-42 S 0,34 16,26 20,6 14,-20 0,-40 -14,-20 L 8 6 0,-36 0,-96 L 8 5 4,-36 20,-88 L 8 5 6,-38 38,-72 L 9 6 10,-22 30,-46 N a L 11 9 0,24 -4,46 -2,62 O -2 74 15 13 S -10,84 -28,82 -40,66 -26,70 -12,62 P 6,86 22,88 13,78 24,74 12,68 M c L 4 2 30,-46 50,-48 L 4 2 30,-46 46,-62 L 4 2 30,-46 28,-66 b O 0 -40 12 4 L 2 2 10,14 0,6 L 2 2 10,-2 0,-10 L 2 2 8,-16 0,-24 N b O -9 77 3 3 c L 3 2 -26,68 -34,58",
        "Eagle2|Double eagle|Двуглавый орёл|M a L 9 7 12,8 32,22 48,46 60,72 76,78 82,66 L 7 5 70,72 98,46 L 8 5 62,64 98,18 L 8 5 54,52 92,-10 L 8 5 44,38 80,-30 L 8 5 34,24 60,-42 L 8 5 22,14 38,-42 S 0,34 16,26 20,6 14,-20 0,-40 -14,-20 L 8 6 0,-36 0,-96 L 8 5 4,-36 20,-88 L 8 5 6,-38 38,-72 L 9 6 10,-22 30,-46 L 9 6 5,24 10,42 16,54 O 19 60 11 10 S 24,69 38,68 48,54 36,57 26,52 c L 4 2 30,-46 50,-48 L 4 2 30,-46 46,-62 L 4 2 30,-46 28,-66 P 10,73 30,73 34,86 25,80 20,90 15,80 6,86 b O 24 62 3 3 O 0 -40 12 4 L 2 2 10,14 0,6 L 2 2 10,-2 0,-10 L 2 2 8,-16 0,-24 N c P -14,84 14,84 20,99 9,92 0,103 -9,92 -20,99",
        "Phoenix|Phoenix|Феникс|M a S 8,10 30,20 50,44 56,72 50,98 72,84 84,60 96,66 98,36 84,20 92,4 70,-2 74,-18 50,-18 44,-32 24,-22 10,-12 S 0,40 12,28 14,0 0,-30 -14,0 -12,28 N a L 8 7 0,30 -8,50 -2,64 O -3 72 12 10 S -10,79 -26,78 -34,68 -20,69 -10,64 L 5 2 2,82 14,98 L 5 2 6,78 24,86 M c L 5 3 2,-26 10,-60 30,-80 38,-96 L 5 3 0,-26 0,-94 S 34,-74 44,-74 46,-90 36,-98 30,-88 b L 2 2 20,12 48,30 66,64 L 2 2 24,2 58,14 82,44 L 2 2 24,-8 56,-4 76,10 N b O -8 74 3 3",
        "Raven|Raven|Ворон|a S -44,58 -30,72 -10,68 2,50 18,34 40,14 60,-10 96,-46 80,-46 60,-40 40,-34 14,-38 -8,-30 -28,-10 -38,16 -36,38 S -42,64 -62,60 -84,46 -66,46 -46,44 -34,44 P 30,-20 88,-66 70,-34 L 4 3 4,-34 0,-62 L 4 3 20,-34 20,-62 c L 3 2 0,-62 -16,-68 L 3 2 0,-62 -6,-76 L 3 2 0,-62 10,-70 L 3 2 20,-62 6,-68 L 3 2 20,-62 18,-76 L 3 2 20,-62 34,-68 b O -30 58 4 4 L 2 2 -14,28 14,18 44,-6 70,-32 L 2 2 -20,14 6,2 34,-16 L 2 2 -16,0 6,-12 26,-22 L 2 2 -60,53 -44,52",
        "Rooster|Rooster|Петух|a L 9 5 34,-4 62,14 72,44 58,66 L 9 5 36,2 74,26 90,58 78,86 L 8 4 32,6 48,34 48,60 34,74 L 8 4 38,-8 78,6 98,30 98,52 L 12 14 -16,54 -18,24 0,-6 S -28,30 -10,40 10,24 36,14 46,-6 34,-28 8,-40 -14,-30 -28,-6 L 8 4 0,-28 -4,-54 -8,-70 L 8 4 16,-28 18,-54 14,-70 S -14,78 0,66 -4,48 -20,42 -32,54 -30,70 P -28,68 -52,58 -30,52 c S -30,70 -34,86 -24,80 -20,96 -12,82 -2,92 0,76 8,70 -10,68 S -28,54 -36,42 -30,30 -22,42 L 3 2 -8,-70 -24,-72 L 3 2 -8,-70 -14,-84 L 3 2 -8,-70 4,-80 L 3 2 14,-70 0,-74 L 3 2 14,-70 12,-84 L 3 2 14,-70 28,-78 b O -20 64 3 3 L 2 2 -4,14 18,4 34,-10 L 2 2 -10,2 10,-10 26,-22",
        "Owl|Owl|Сова|M a S 0,78 24,74 44,88 48,60 50,30 48,-10 34,-46 0,-62 -34,-46 -48,-10 -50,30 -48,60 -44,88 -24,74 P 12,-50 34,-90 0,-74 L 4 3 14,-56 16,-74 b O 20 46 17 17 S 34,14 48,18 46,-10 34,-38 26,-14 L 2 2 12,10 0,2 L 2 2 12,-8 0,-16 L 2 2 10,-26 0,-34 a O 20 46 11 11 b O 20 46 6 6 N c P -8,38 8,38 0,18 L 5 5 -60,-72 60,-72",
        "Bee|Bee|Пчела|M c S 8,34 26,60 60,72 86,60 80,40 50,26 20,20 S 8,18 40,18 66,4 60,-14 34,-8 10,4 a O 0 36 15 14 O 0 58 12 11 S 0,26 16,16 20,-8 16,-36 8,-62 0,-84 -8,-62 -16,-36 -20,-8 -16,16 L 3 2 6,66 14,84 24,90 b L 5 5 -17,0 17,0 L 5 5 -18,-22 18,-22 L 5 5 -12,-46 12,-46 O 6 60 3 4 L 2 2 14,30 44,48 70,56",
        "Lis|Fleur-de-lis|Лилия|M a S 0,98 16,72 24,46 16,14 8,-6 -8,-6 -16,14 -24,46 -16,72 S 12,-6 24,22 42,48 64,56 84,44 92,20 84,-2 66,-8 56,4 64,14 58,28 44,22 34,2 28,-8 S -8,-20 -13,-44 0,-84 13,-44 8,-20 S 12,-20 22,-40 40,-54 60,-48 64,-32 52,-28 40,-34 30,-20 N c P -36,-6 36,-6 36,-22 -36,-22",
        "Rose|Rose|Роза|a R 5 O 0 54 36 34 c R 5 @ 0 0 100 36 S -8,58 0,86 8,58 0,44 @ 0 0 100 0 b R 5 @ 0 0 100 36 L 2 2 0,30 0,62 @ 0 0 100 0 b O 0 0 40 40 a R 5 O 0 20 17 17 c O 0 0 13 13",
        "Thistle|Thistle|Чертополох|M a L 5 5 0,-96 0,-10 S 4,-60 30,-40 56,-44 78,-24 60,-22 50,-6 34,-20 20,-34 4,-44 O 0 14 30 28 c P 0,36 6,92 14,60 26,84 28,54 46,66 28,28 0,28 b L 2 2 0,40 24,14 L 2 2 0,24 18,4 L 2 2 0,8 12,-6 L 2 2 24,34 6,10",
        "Trefoil|Clover|Клевер|a O 0 44 36 36 O -42 -8 36 36 O 42 -8 36 36 O 0 8 22 22 L 6 9 0,0 2,-50 18,-92 b L 2 2 0,14 0,56 L 2 2 -10,2 -48,-10 L 2 2 10,2 48,-10",
        "Oak|Oak tree|Дуб|a S -8,-30 -10,-66 -36,-88 -14,-84 0,-92 14,-84 36,-88 10,-66 8,-30 L 7 5 0,-20 -30,10 L 7 5 0,-20 30,10 O 0 62 34 32 O -40 44 32 30 O 40 44 32 30 O -58 10 30 26 O 58 10 30 26 O -26 -6 28 20 O 26 -6 28 20 O 0 24 34 30 b L 2 2 -50,54 -38,38 -52,28 L 2 2 50,54 38,38 52,28 L 2 2 -10,76 0,60 14,72 L 2 2 -66,4 -52,-2 L 2 2 66,4 52,-2 L 2 2 -16,30 0,18 16,30 L 2 2 0,-40 0,-70 c O -26 20 7 9 O 26 20 7 9 O 0 46 7 9 O -64 22 6 8 O 64 22 6 8 O -20 -10 6 8 O 20 -10 6 8 O -28 66 6 8 O 28 66 6 8",
        "Oakleaf|Oak leaf|Дубовый лист|a L 5 4 0,-96 0,-50 S 0,96 14,84 14,66 34,68 42,50 30,38 52,34 56,14 38,4 52,-8 46,-28 24,-26 18,-44 0,-52 -18,-44 -24,-26 -46,-28 -52,-8 -38,4 -56,14 -52,34 -30,38 -42,50 -34,68 -14,66 -14,84 b L 3 2 0,-50 0,80 L 2 2 0,-20 -30,-12 L 2 2 0,-20 30,-12 L 2 2 0,10 -36,20 L 2 2 0,10 36,20 L 2 2 0,40 -26,54 L 2 2 0,40 26,54",
        "Garb|Sheaf|Сноп|M a L 4 5 0,-12 0,40 L 4 5 3,-12 16,40 L 4 5 6,-12 34,36 L 4 5 9,-12 52,26 O 0 66 9 28 S 14,38 14,66 26,94 34,70 28,42 S 32,34 38,62 56,84 60,58 48,34 S 50,24 62,48 82,64 82,40 66,22 L 5 5 0,-24 0,-90 L 5 5 3,-24 16,-88 L 5 5 6,-24 32,-84 L 5 5 9,-24 48,-76 N c P -20,-10 20,-10 20,-26 -20,-26 M b L 2 2 -6,72 0,64 L 2 2 -6,56 0,48 L 2 2 24,78 24,52 L 2 2 48,68 44,46 L 2 2 72,50 62,32",
        "Castle|Castle|Замок|a P -78,-70 78,-70 78,-6 -78,-6 P -84,-86 84,-86 84,-68 -84,-68 P -78,-8 -78,34 -66,34 -66,22 -56,22 -56,34 -44,34 -44,22 -34,22 -34,34 -24,34 -24,-8 P 78,-8 78,34 66,34 66,22 56,22 56,34 44,34 44,22 34,22 34,34 24,34 24,-8 P -26,-8 -26,58 -34,58 -34,86 -20,86 -20,72 -8,72 -8,86 8,86 8,72 20,72 20,86 34,86 34,58 26,58 26,-8 x P -16,-70 -16,-34 -10,-22 0,-16 10,-22 16,-34 16,-70 P -5,24 -5,42 0,48 5,42 5,24 P -56,-4 -56,8 -51,14 -46,8 -46,-4 P 56,-4 56,8 51,14 46,8 46,-4 b L 2 2 -78,-10 78,-10 L 2 2 -84,-68 84,-68 L 2 2 -70,-30 -50,-30 L 2 2 -46,-48 -28,-48 L 2 2 70,-30 50,-30 L 2 2 46,-48 28,-48 L 2 2 -34,58 34,58",
        "Tower|Tower|Башня|a P -40,-74 -34,34 34,34 40,-74 P -54,-92 54,-92 54,-72 -54,-72 P -46,34 -46,82 -28,82 -28,62 -10,62 -10,82 10,82 10,62 28,62 28,82 46,82 46,34 x P -14,-72 -14,-38 -8,-26 0,-20 8,-26 14,-38 14,-72 P -6,2 -6,18 0,26 6,18 6,2 b L 2 2 -46,36 46,36 L 2 2 -54,-73 54,-73 L 2 2 -32,-4 -14,-4 L 2 2 14,14 32,14 L 2 2 -36,-40 -20,-40 L 2 2 20,-52 36,-52 L 2 2 18,-22 34,-22 c L 3 3 0,82 0,98 P 0,100 30,92 0,84",
        "Sword|Sword|Меч|a P -9,-34 -9,76 0,98 9,76 9,-34 b L 2 2 0,-30 0,70 c P -38,-34 -38,-46 38,-46 38,-34 O -38 -40 8 8 O 38 -40 8 8 P -6,-46 -6,-80 6,-80 6,-46 O 0 -88 11 11",
        "Swords|Crossed swords|Скрещённые мечи|M @ 0 0 104 42 a P -7,-46 -7,82 0,98 7,82 7,-46 b L 2 2 0,-40 0,74 c P -28,-46 -28,-56 28,-56 28,-46 P -5,-56 -5,-84 5,-84 5,-56 O 0 -90 9 9",
        "Axes|Crossed axes|Скрещённые топоры|M @ 0 0 104 40 c L 5 5 0,-96 0,90 a S 4,82 26,92 52,90 60,60 52,28 26,36 4,46 P -4,72 -26,80 -26,48 -4,56 b L 2 2 46,86 52,60 46,34 L 3 3 -5,-80 5,-74 L 3 3 -5,-68 5,-62",
        "Hammers|Hammer and pick|Молот и кирка|@ 0 0 104 40 c L 5 5 0,-94 0,66 a P -30,82 -30,54 30,54 30,82 b L 2 2 -20,82 -20,54 L 2 2 20,82 20,54 @ 0 0 104 -40 c L 5 5 0,-94 0,72 a S -60,40 -40,64 0,80 40,64 60,40 36,54 0,62 -36,54 b L 2 2 -7,78 -7,60 L 2 2 7,78 7,60",
        "Arrows|Sheaf of arrows|Стрелы|@ 0 0 100 32 a L 4 4 0,-90 0,80 P 0,100 -14,68 14,68 c P -3,-56 -16,-70 -16,-98 0,-84 16,-98 16,-70 3,-56 @ 0 0 100 -32 a L 4 4 0,-90 0,80 P 0,100 -14,68 14,68 c P -3,-56 -16,-70 -16,-98 0,-84 16,-98 16,-70 3,-56 @ 0 0 100 0 a L 4 4 0,-90 0,80 P 0,100 -14,68 14,68 c P -3,-56 -16,-70 -16,-98 0,-84 16,-98 16,-70 3,-56 P -26,8 26,8 26,-10 -26,-10",
        "Keys|Crossed keys|Скрещённые ключи|M @ 0 0 104 40 a L 6 6 0,-58 0,88 P 4,88 34,88 34,74 24,74 24,64 34,64 34,48 4,48 O 0 -72 22 20 x O 0 -72 10 9 P 10,72 18,72 18,62 10,62 c O 0 -48 10 5",
        "Anchor|Anchor|Якорь|a O 0 78 18 18 L 8 9 0,60 0,-78 P -40,50 40,50 40,34 -40,34 O -42 42 9 9 O 42 42 9 9 M L 9 7 0,-84 34,-72 58,-46 66,-20 P 42,-24 70,14 86,-32 N x O 0 78 9 9 c L 4 4 -18,24 12,8 -12,-12 14,-34 -10,-54 b L 2 2 -36,42 36,42",
        "Ship|Ship|Корабль|a S -92,-28 -60,-34 0,-38 60,-34 92,-24 80,-56 58,-78 0,-82 -56,-78 -80,-56 P -96,-10 -66,-10 -62,-36 -88,-36 P 96,-4 62,-4 58,-36 88,-36 L 4 3 0,-36 0,96 c S -50,72 0,78 50,72 58,30 50,-14 0,-8 -50,-14 -42,30 P 0,98 34,90 0,82 b L 3 3 -52,72 52,72 L 2 2 -84,-50 84,-50 L 2 2 -70,-66 70,-66 L 2 2 -16,74 -10,30 -16,-10 L 2 2 16,74 22,30 16,-10 L 2 2 0,76 -84,-12 L 2 2 0,76 84,-6",
        "Crown|Crown|Корона|a P -78,-40 -90,42 -46,2 -28,62 0,8 28,62 46,2 90,42 78,-40 O -90 50 11 11 O 90 50 11 11 O -28 70 11 11 O 28 70 11 11 O 0 16 9 9 P -80,-66 80,-66 80,-38 -80,-38 b L 2 2 -80,-39 80,-39 c O 0 -52 9 8 O -34 -52 7 7 O 34 -52 7 7 O -62 -52 6 6 O 62 -52 6 6 O -44 -14 6 6 O 44 -14 6 6 O 0 -12 7 9",
        "Cup|Cup|Кубок|a S -52,86 52,86 50,40 34,8 10,-8 -10,-8 -34,8 -50,40 L 7 6 0,-6 0,-62 S -44,-90 44,-90 34,-74 10,-60 -10,-60 -34,-74 O 0 -32 13 9 b L 3 3 -50,66 50,66 L 2 2 -42,-82 42,-82 L 2 2 -32,20 32,20 c O 0 44 9 10 O -28 46 6 7 O 28 46 6 7 M L 5 4 48,70 74,66 72,36 44,24",
        "Harp|Harp|Арфа|a L 9 7 -46,-82 -56,-20 -54,40 -40,78 S -46,84 -28,92 -8,76 16,66 40,74 58,88 66,76 48,56 20,48 -6,56 -28,72 L 10 8 58,80 50,30 20,-40 -22,-84 L 9 9 -46,-84 -20,-88 c L 2 2 -36,64 -36,-70 L 2 2 -22,66 -22,-74 L 2 2 -8,58 -8,-62 L 2 2 6,54 6,-48 L 2 2 20,50 20,-26 L 2 2 34,56 34,2",
        "Gear|Gear|Шестерня|a R 12 P -11,66 -9,94 9,94 11,66 O 0 0 74 74 x O 0 0 44 44 a R 6 L 7 7 0,0 0,50 O 0 0 20 20 b R 12 @ 0 0 100 15 O 0 60 3 3 @ 0 0 100 0 x O 0 0 9 9",
        "Flame|Flame|Пламя|a S 0,-90 40,-78 58,-44 52,-6 34,20 40,44 26,36 18,56 22,74 6,98 6,74 -8,52 -20,40 -28,56 -40,34 -44,10 -58,-14 -58,-48 -38,-78 c S 0,-82 26,-72 34,-46 22,-14 14,4 10,28 -2,6 -16,-6 -24,-26 -34,-48 -24,-74 b S 0,-80 14,-70 16,-54 4,-36 0,-22 -10,-40 -18,-56 -12,-72",
        "Skull|Skull and bones|Череп и кости|M L 8 8 -62,-44 62,-92 O 68 -86 10 9 O 62 -98 10 9 O 70 -34 9 9 O 62 -44 9 9 a S 0,92 36,84 56,56 54,24 40,6 28,-6 26,-34 0,-40 -26,-34 -28,-6 -40,6 -54,24 -56,56 -36,84 b S 10,30 24,44 40,36 40,18 26,8 12,14 P 0,14 8,-4 -8,-4 L 2 2 0,-20 0,-38 L 2 2 12,-18 11,-36 L 2 2 22,-16 19,-34",
        "Heart|Heart|Сердце|a S 0,52 22,82 58,84 84,58 84,22 58,-20 24,-56 0,-88 0,-88 -24,-56 -58,-20 -84,22 -84,58 -58,84 -22,82 b L 4 2 -62,50 -46,66 -28,62",
        "Hand|Hand|Рука|a S -30,-90 28,-90 30,-40 46,-24 44,-8 34,0 -30,0 -40,-14 -34,-44 L 11 9 -26,-6 -32,40 -36,66 L 11 9 -6,0 -8,50 -10,88 L 11 9 14,0 16,50 18,80 L 10 8 34,-4 38,30 42,54 L 11 9 -28,-36 -54,-6 -66,20 c P -36,-98 34,-98 34,-78 -36,-78 b L 2 2 -20,-30 0,-20 24,-26 L 2 2 -16,-46 4,-40 26,-46",
        "Wings|Wings|Крылья|M a L 10 8 8,-40 20,10 40,44 66,60 80,54 L 8 5 70,60 98,20 L 8 5 58,54 90,-6 L 8 5 46,44 76,-26 L 8 5 36,28 60,-42 L 8 5 26,10 42,-54 L 8 5 16,-14 24,-64 b L 2 2 18,-6 30,26 52,46 72,50 N c L 7 7 0,-60 0,70 O 0 78 10 10",
        "Sun|Sun|Солнце|a R 8 P -13,48 0,99 13,48 @ 0 0 100 22.5 R 8 S -10,46 -14,62 -2,76 4,92 8,76 2,66 10,46 @ 0 0 100 0 O 0 0 52 52 b L 3 3 -46,0 -44,20 -26,42 0,48 26,42 44,20 46,0 44,-20 26,-42 0,-48 -26,-42 -44,-20 -46,0 O -17 12 5 6 O 17 12 5 6 L 3 3 -20,-18 0,-26 20,-18 L 3 3 0,10 -4,-6 4,-6 L 3 2 -26,24 -10,24 L 3 2 26,24 10,24",
        "Moon|Crescent and star|Полумесяц и звезда|a O -14 0 82 82 x O 14 8 68 68 a @ 34 10 40 -8 R 5 P -24,30 0,98 24,30 0,0",
        "Star|Star|Звезда|a R 5 P -23,30 0,98 23,30 0,-4 b R 5 L 2 2 0,4 0,78",
        "Star8|Eight-pointed star|Восьмиконечная звезда|a R 4 P -22,22 0,98 22,22 0,0 @ 0 0 74 45 R 4 P -24,24 0,98 24,24 0,0 @ 0 0 100 0 b R 8 L 2 2 0,8 0,50 c O 0 0 12 12",
        "Pattee|Cross pattée|Тевтонский крест|a R 4 S -12,10 -16,40 -40,92 -40,92 0,94 40,92 40,92 16,40 12,10 0,0 b R 4 L 2 2 -14,44 -30,84 30,84 14,44 c O 0 0 12 12",
        "Maltese|Maltese cross|Мальтийский крест|a R 4 P -5,4 -44,96 0,72 44,96 5,4 0,0 b R 4 L 2 2 0,14 0,60",
        "Triquetra|Celtic knot|Кельтский узел|c L 5 5 0,54 38,38 54,0 38,-38 0,-54 -38,-38 -54,0 -38,38 0,54 a R 3 L 9 9 0,96 -30,65 -42,24 -30,-18 0,-48 42,-59 83,-48",
        "Tomoe|Three commas (tomoe)|Три запятых (томоэ)|a R 3 O 0 48 30 30 R 3 L 24 2 6,54 -26,74 -62,64 -86,34 b R 3 O 0 48 9 9",
        "Kiku|Chrysanthemum|Хризантема|a R 16 S -6,24 -14,78 0,97 14,78 6,24 b @ 0 0 100 11.25 R 16 L 2 2 0,24 0,80 @ 0 0 100 0 O 0 0 24 24 c O 0 0 15 15",
    };
    // ---- chance ----
    static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177 + 12345); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffffff) / 16777216.0; }
    }
    /// <summary>Soft random hills between 0 and 1, about one hill per unit.</summary>
    static double Noise(double x, double y, int seed)
    {
        int i = (int)Floor(x), j = (int)Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
        double a = Hash(i, j, seed), b = Hash(i + 1, j, seed), c = Hash(i, j + 1, seed), d = Hash(i + 1, j + 1, seed);
        return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
    }
    static double Rough(double x, double y, int seed) => Noise(x, y, seed) * 0.57 + Noise(x * 2.1, y * 2.1, seed + 7) * 0.29 + Noise(x * 4.3, y * 4.3, seed + 13) * 0.14;
    /// <summary>
    /// Nothing hangs in the air: crumbs (up to max voxels that touch nothing by a face) go away; bigger loose pieces, up to
    /// tie voxels, are tied when they touch the rest by an edge or a corner or stand one voxel away, and else fall on what is below.
    /// </summary>
    static void Crumbs(GeneratedShape s, int max = 6, int tie = 1600, bool fall = true)
    {
        int[] dx = { 1, -1, 0, 0, 0, 0 }, dy = { 0, 0, 1, -1, 0, 0 }, dz = { 0, 0, 0, 0, 1, -1 };
        var thin = new List<(int x, int y, int z)>();       // a small piece always has a voxel with two neighbours or fewer
        int low = int.MaxValue;
        s.Visit((x, y, z, c) =>
        {
            if (y < low) low = y; int n = 0; for (int i = 0; i < 6 && n < 3; i++) if (s.Get(x + dx[i], y + dy[i], z + dz[i]) != 0) n++;
            if (n < 3) thin.Add((x, y, z));
        });
        if (thin.Count > 1000000) tie = max;
        static long Key(int x, int y, int z) => ((long)(x + 100000) << 40) + ((long)(y + 100000) << 20) + z + 100000;
        var body = new HashSet<long>(); var mine = new HashSet<long>(); var piece = new List<(int x, int y, int z)>(); var links = new List<(int x, int y, int z, byte c)>();
        for (int pass = 0; pass < 8; pass++)
        {
            body.Clear(); links.Clear(); bool fell = false; int seeds = thin.Count;
            for (int t = 0; t < seeds; t++)
            {
                var v = thin[t]; if (s.Get(v.x, v.y, v.z) == 0 || body.Contains(Key(v.x, v.y, v.z))) continue;
                piece.Clear(); mine.Clear(); piece.Add(v); mine.Add(Key(v.x, v.y, v.z)); bool loose = true;
                for (int q = 0; q < piece.Count && loose; q++)
                    for (int i = 0; i < 6 && loose; i++)
                    {
                        int x = piece[q].x + dx[i], y = piece[q].y + dy[i], z = piece[q].z + dz[i];
                        if (s.Get(x, y, z) == 0 || !mine.Add(Key(x, y, z))) continue;
                        loose = !body.Contains(Key(x, y, z)) && piece.Count < Math.Max(max, tie); piece.Add((x, y, z));
                    }
                if (loose && piece.Count <= max) { foreach (var (x, y, z) in piece) s.Set(x, y, z, 0); continue; }
                if (loose && !piece.Exists(w => w.y <= low + 1) && !Link() && fall && Fall()) { fell = true; thin.Add(piece[0]); }      // what stands on the ground may stay apart
                foreach (var (x, y, z) in piece) body.Add(Key(x, y, z));
            }
            foreach (var (x, y, z, c) in links) s.Set(x, y, z, c);
            if (links.Count == 0 && !fell) break;
        }
        bool Link()
        {
            for (int far = 2; far <= 3; far++)
                foreach (var (x, y, z) in piece)
                {
                    byte c = s.Get(x, y, z);
                    for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) for (int k = -1; k <= 1; k++)
                            {
                                if (i * i + j * j + k * k != far || s.Get(x + i, y + j, z + k) == 0 || mine.Contains(Key(x + i, y + j, z + k))) continue;
                                if (j != 0) links.Add((x, y + j, z, c)); else links.Add((x + i, y, z, c));
                                if (far == 3) links.Add((x + i, y + j, z, c));
                                return true;
                            }
                }
            foreach (var (x, y, z) in piece)
                for (int i = 0; i < 6; i++)
                    if (s.Get(x + 2 * dx[i], y + 2 * dy[i], z + 2 * dz[i]) != 0 && !mine.Contains(Key(x + 2 * dx[i], y + 2 * dy[i], z + 2 * dz[i]))) { links.Add((x + dx[i], y + dy[i], z + dz[i], s.Get(x, y, z))); return true; }
            return false;
        }
        bool Fall()
        {
            int far = 48, down = far, foot = int.MaxValue; foreach (var w in piece) foot = Math.Min(foot, w.y);
            foreach (var (x, y, z) in piece)
                for (int i = 1; i < down; i++) if (s.Get(x, y - i, z) != 0 && !mine.Contains(Key(x, y - i, z))) { down = i; break; }
            down = Math.Min(down, foot - low + 1); if (down >= far || down < 2) return false;
            var was = new List<byte>(); foreach (var (x, y, z) in piece) { was.Add(s.Get(x, y, z)); s.Set(x, y, z, 0); }
            for (int i = 0; i < piece.Count; i++) { var (x, y, z) = piece[i]; piece[i] = (x, y - down + 1, z); s.Set(x, y - down + 1, z, was[i]); }
            return true;
        }
    }
    /// <summary>What stands on the ground (y = 0) stands flat: when only a few ends stick out a little under it, they are cut off.</summary>
    static void Level(GeneratedShape s, int deep = 3)
    {
        var wide = new int[deep + 3]; int low = 0; var ends = new List<(int x, int y, int z)>();
        s.Visit((x, y, z, c) => { if (y < low) low = y; if (y >= -deep && y < 3) wide[y + deep]++; if (y < 0 && y >= -deep) ends.Add((x, y, z)); });
        int under = 0, on = 0; for (int i = 0; i < wide.Length; i++) if (i < deep) under = Math.Max(under, wide[i]); else on = Math.Max(on, wide[i]);
        if (low < 0 && low >= -deep && under * 2 < on) foreach (var (x, y, z) in ends) s.Set(x, y, z, 0);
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
