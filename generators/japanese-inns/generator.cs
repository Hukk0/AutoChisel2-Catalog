using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class RyokanGenerator:IShapeGenerator
{
 public string Name=>"Ryokan";
 public string DisplayName=>Lang.L("Inns and houses of Japan","Рёканы и дома Японии");
 public string Description=>Lang.L("Old houses of Japan, 29 kinds: an inn round a court with roof terraces, a town house of Kyoto with its inner garden, storehouses with white joints, thatched farmhouses (gassho, magariya, minka, Yamato), a house of a samurai and its long gate, a villa in steps, a golden pavilion, a tea house, the bath house of Dogo, a public bath, a four-storey inn, a tea house of Gion, a tavern, a boat house, a hall for exercises, a stage for no plays, a sake brewery, a school of the Meiji time, a house of Okinawa, a water mill and more. Curved roofs with round tiles, thatch, shingles or boards; paper doors, lattices, verandas; rooms with mats, alcoves and hearths. Storeys, roofs, walls, railings and materials can be changed.","Старые дома Японии, 29 видов: рёкан вокруг двора с террасами на крыше, городской дом Киото с внутренним садиком, кладовые кура с белыми швами, крестьянские дома под соломой (гассё, магария, минка, Ямато), дом самурая и его длинные ворота, вилла уступами, золотой павильон, чайный домик, купальня Дого, городская баня, гостиница в четыре этажа, чайный дом Гиона, идзакая, дом с лодкой, додзё, сцена театра но, сакэварня, школа эпохи Мэйдзи, окинавский дом, водяная мельница и другие. Изогнутые крыши с круглой черепицей, соломой, гонтом или досками; бумажные двери, решётки, веранды; комнаты с татами, нишами и очагами. Меняются этажи, крыши, стены, перила и материалы.");

 static readonly string[]Kinds={
  "Court|Inn round a court|Рёкан с двором","Green|Long house with balconies|Длинный дом с балконами","Corner|Inn with a wing and a porch|Гостиница углом с крыльцом","Machiya|Town house of Kyoto|Мати-я, городской дом Киото","Kura|Storehouse with white joints|Кладовая кура","Gassho|Steep thatched farmhouse (gassho)|Гассё-дзукури, крутая соломенная крыша","Magariya|Farmhouse with a stable (magariya)|Магария, дом с конюшней","Minka|Thatched farmhouse (minka)|Минка, крестьянский дом","Yamato|House of Yamato with white gables|Дом Ямато с белыми щипцами","Honmune|Broad gabled house (honmune)|Хоммунэ-дзукури, дом с широким щипцом",
  "Samurai|House of a samurai|Дом самурая","Nagaya|Long gate house|Ворота нагая-мон","Katsura|Villa in steps|Вилла уступами (Кацура)","Kinkaku|Golden pavilion|Золотой павильон","Tea|Tea house|Чайный домик","Dogo|Bath house with a drum tower|Купальня с башенкой (Дого)","Sento|Public bath|Городская баня сэнто","Ginzan|Inn of four storeys|Рёкан в четыре этажа (Гиндзан)","Ochaya|Tea house of Gion|Чайный дом Гиона (отяя)","Izakaya|Tavern|Идзакая",
  "Funaya|House with a boat|Фуная, дом с лодкой","Dojo|Hall for exercises|Додзё","Noh|Stage for no plays|Сцена театра но","Sake|Sake brewery|Сакэварня","Giyofu|School of the Meiji time|Школа эпохи Мэйдзи","Okinawa|House of Okinawa|Окинавский дом","Mill|Water mill|Водяная мельница","Chaya|Tea stall by the road|Придорожная чайная","Chise|House of the Ainu|Тисэ, дом айнов"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Roofs={"Auto|As the kind has it|Как у вида","Gable|Two slopes (kirizuma)|Двускатная (киридзума)","Irimoya|Hipped with gables (irimoya)|Вальма со щипцами (иримоя)","Hip|Hipped (yosemune)|Вальмовая (ёсэмунэ)"};
 static readonly string[]Tiles0={"Auto|As the kind has it|Как у вида","Round|Round tiles|Круглая черепица","Ribbed|Ribbed tiles|Волнистая черепица","Thatch|Thatch|Солома","Shingles|Shingles or bark|Гонт или кора","Boards|Boards with stones|Доски с камнями","Copper|Sheets of copper|Листы меди"};
 static readonly string[]Ends={"Auto|As the kind has it|Как у вида","Plain|Plain|Простые","Horns|Horns|Рога"};
 static readonly string[]Gables={"Auto|As the kind has it|Как у вида","Plaster|Plaster with a crest|Штукатурка с гербом","Lattice|Lattice|Решётка","Boards|Boards|Доски"};
 static readonly string[]Lattices={"Auto|As the kind has it|Как у вида","Paper|Paper only|Только бумага","Bars|Bars before the paper|Прутья перед бумагой","Glass|Glass|Стекло"};
 static readonly string[]Rails={"Auto|As the kind has it|Как у вида","Bars|Bars|Стойки","Three|Three rails with knobs|Три поперечины","Lattice|Lattice|Решётка"};
 static readonly string[]YesNo={"Auto|As the kind has it|Как у вида","Yes|Yes|Да","No|No|Нет"};
 static readonly string[]Feet={"Auto|As the kind has it|Как у вида","Posts|Short posts on stones|Столбики на камнях","Stone|A wall of stones|Каменная кладка"};
 static readonly string[]Grounds={"None|Nothing|Ничего","Path|Stones and lanterns|Дорожка и фонари","Pond|Pond with a bridge|Пруд с мостиком","Wall|Wall with a gate|Ограда с воротами"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Insides={"All|Rooms with furniture|Комнаты с мебелью","Rooms|Rooms without furniture|Комнаты без мебели","Empty|Empty|Пусто"};
 const string Stones="Auto Plaster Chalk DaubLight DaubTan DaubYellow DaubOrange DaubPink DaubGreen DaubAsh DaubBrown Limestone Sandstone Granite Andesite Basalt Shale Oak Birch Larch Pine Walnut Ebony Redwood Cypress Aged Gold RedBrick PaintWhite";
 const string Feet0="Auto Granite GraniteCobble Andesite AndesiteCobble Limestone LimeCobble Suevite SandCobble Basalt BasaltCobble Phyllite PhylliteCobble";
 const string Covers="Auto Andesite Kimberlite TileGray TileBlack TileBrown TileRed TileOrange Slate Shale Phyllite Hay TileTan Aged Walnut Oak Larch OldCopper Copper GreenMarble Lead PaintBlue PaintTeal PaintRed";
 const string Woods="Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Purpleheart Cypress Aged Plaster PaintRed PaintBlack";
 const string Cloths="Auto PaintBlue PaintRed Purpleheart TileRed DaubGreen DaubOrange Walnut Shale PaintGreen PaintTeal PaintPink PaintYellow";
 const string Papers="Auto Quartz Glass YellowGlass VintageGlass Chalk Plaster Cypress SmokyGlass";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size of the plan, %","Размер плана, %",100,70,160),Slider("storeys","Storeys of the main part (0: as the kind)","Этажей в главной части (0 — как у вида)",0,0,5),Slider("high","Height of the storeys, % (doors stay above a man's height)","Высота этажей, % (двери не ниже роста игрока)",100,80,140),Slider("row","Houses in a row","Домов в ряд",1,1,5),
  Menu("roof","Roof","Крыша",Roofs),Menu("tiles","Covering of the roof","Покрытие крыши",Tiles0),Slider("pitch","Steepness of the roof, %","Крутизна крыши, %",100,50,180),Slider("eaves","Eaves, %","Свес крыши, %",100,20,180),Slider("curl","Turned-up corners, %","Загиб углов крыши, %",100,0,300),Menu("ends","Ends of the ridge","Концы конька",Ends),Menu("gable","Gables","Щипцы",Gables),
  Menu("beams","Posts and beams on the walls","Столбы и балки на стенах",YesNo),Menu("window","Windows","Окна",Lattices),Menu("rail","Railings","Перила",Rails),Menu("feet","Raised floor stands on","На чём стоит пол",Feet),Slider("lit","Lit windows, %","Светящихся окон, %",0,0,100),Menu("doors","Sliding doors (full and half size)","Раздвижные двери (в полный рост и половину)",Doors0),Menu("lamps","Paper lanterns","Бумажные фонари",YesNo),
  Menu("ground","Round the house","Вокруг дома",Grounds),new ShapeParameter{Id="text",Label=Lang.L("Words on the sign","Надпись на вывеске"),Type=ParameterType.TextInput,Default=""},Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("wall","Walls","Стены",Some(Stones)),Menu("wood","Posts and floors","Столбы и полы",Some(Woods)),Menu("boards","Boards and frames","Доски и рамы",Some(Woods)),Menu("trim","Boards of the gables","Доски щипцов",Some(Woods)),Menu("cover","Roof material","Материал крыши",Some(Covers)),Menu("base","Stones","Камень",Some(Feet0)),Menu("cloth","Cloth","Ткань",Some(Cloths)),Menu("paper","Paper of the doors","Бумага дверей",Some(Papers)),Check("mirror","Mirrored","Зеркально",false)};

 public GeneratedShape Generate(Dictionary<string,object>p)
 {
  var a=new Args(p,Parameters);var pen=new Pen(a["scale"]);int n=a["row"],at=0;for(int i=0;i<n;i++){var h=new Haus(a,pen,i);h.Plan();if(i>0)at+=h.Left;h.Go(at);at+=h.Right+h.Gap;if(i==n-1)h.Crumbs(pen.V(500,90,30,10));}
  pen.S.BlockAligned=a["scale"]==0;GeneratorTools.CheckVoxelBudget(pen.S.CountSolid());return a.On("mirror")?Flip(pen):pen.S;
 }
 static GeneratedShape Flip(Pen p){var s=GeneratedShape.Sparse();s.Palette=p.S.Palette;s.Materials=p.S.Materials;s.BlockAligned=p.S.BlockAligned;p.S.Visit((x,y,z,c)=>s.Set(-x-1,y,z,c));return s;}
 // ---- drawing ----
 // A pen draws in its own coordinates; At() gives one that is moved, turned and mirrored. The front looks to -z.
 sealed class Pen
 {
  public readonly GeneratedShape S=GeneratedShape.Sparse();
  readonly Dictionary<int,byte>ids=new Dictionary<int,byte>(),same=new Dictionary<int,byte>();// same: colours drawn as another one
  public readonly int[]Near={0};
  public readonly int[]Least={int.MinValue};
  readonly int ox,oy,oz,xx=1,xz,zx,zz=1;
  public readonly int Q,U;
  public Pen(int scale=0){Q=scale;U=16>>scale;}
  public int V(int full,int half,int table,int mini)=>Q==0?full:Q==1?half:Q==2?table:mini;
  public int B(double blocks)=>(int)Round(blocks*U);
  Pen(Pen p,int x,int y,int z,int turn,bool flip)
  {
   Q=p.Q;U=p.U;S=p.S;ids=p.ids;same=p.same;Near=p.Near;Least=p.Least;
   ox=p.ox+p.xx*x+p.xz*z;oy=p.oy+y;oz=p.oz+p.zx*x+p.zz*z;
   turn&=3;int f=flip?-1:1;
   int a=turn==0?f:turn==2?-f:0,b=turn==1?1:turn==3?-1:0;
   int c=turn==1?-f:turn==3?f:0,d=turn==0?1:turn==2?-1:0;
   xx=p.xx*a+p.xz*c;xz=p.xx*b+p.xz*d;zx=p.zx*a+p.zz*c;zz=p.zx*b+p.zz*d;
  }
  public Pen At(int x,int y,int z,int turn=0,bool flip=false)=>new Pen(this,x,y,z,turn,flip);
  public Pen Mirror()=>new Pen(this,0,0,0,0,true);

  public byte C(int rgb)
  {
   if(ids.TryGetValue(rgb,out byte i)||same.TryGetValue(rgb,out i))return i;
   if(Near.Length>0&&Near[0]>0||ids.Count>=250)
   {
    // a colour that is close to one already used becomes that one: fewer materials
    int best=int.MaxValue;byte one=0;foreach(var p in ids){int dr=(p.Key>>16&255)-(rgb>>16&255),dg=(p.Key>>8&255)-(rgb>>8&255),db=(p.Key&255)-(rgb&255),d=Abs(dr)+Abs(dg)+Abs(db);if(d<best){best=d;one=p.Value;}}
    if(one!=0&&(best<=Near[0]||ids.Count>=250))return same[rgb]=one;
   }
   ids[rgb]=i=(byte)(ids.Count+1);
   S.Palette[i]=new byte[]{(byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255};
   return i;
  }
  public byte Named(string code,int rgb)
  {
   while(ids.TryGetValue(rgb,out byte old)&&(!(S.Materials??=new Dictionary<byte,string>()).TryGetValue(old,out string was)||was!="game:"+code))rgb=(rgb&255)<255?rgb+1:rgb-0x100;
   byte i=C(rgb);(S.Materials??=new Dictionary<byte,string>())[i]="game:"+code;return i;
  }
  int WX(int x,int z)=>ox+(xx>0?x:xx<0?-x-1:xz>0?z:-z-1);
  int WZ(int x,int z)=>oz+(zz>0?z:zz<0?-z-1:zx>0?x:-x-1);
  public void Where(int x,int z,out int wx,out int wz){wx=WX(x,z);wz=WZ(x,z);}
  public void Set(int x,int y,int z,byte c){if(oy+y>=Least[0])S.Set(WX(x,z),oy+y,WZ(x,z),c);}
  public int Level=>oy;
  public byte Get(int x,int y,int z)=>S.Get(WX(x,z),oy+y,WZ(x,z));
  public void Box(int x0,int y0,int z0,int x1,int y1,int z1,byte c)
  {
   if(oy+y0<Least[0])y0=Least[0]-oy;if(x1<=x0||y1<=y0||z1<=z0)return;
   int a=WX(x0,z0),b=WX(x1-1,z1-1),e=WZ(x0,z0),f=WZ(x1-1,z1-1);
   S.FillBox(Min(a,b),oy+y0,Min(e,f),Max(a,b)+1,oy+y1,Max(e,f)+1,c);
  }
  public void Beam(int x0,int y0,int z0,int x1,int y1,int z1,byte[]wood)
  {
   int dx=x1-x0,dy=y1-y0,dz=z1-z0;
   bool alongX=dx>=dz;if(xx==0)alongX=!alongX;
   Box(x0,y0,z0,x1,y1,z1,dy>=dx&&dy>=dz?wood[0]:alongX?wood[1]:wood[2]);
  }
  public byte[]Wood(int rgb)=>new[]{C(rgb),C(Tint(rgb,1.09)),C(Tint(rgb,0.92))};
  public void Fill(double x0,double y0,double z0,double x1,double y1,double z1,Func<double,double,double,int>f)
  {
   int ax=(int)Floor(x0),ay=(int)Floor(y0),az=(int)Floor(z0),bx=(int)Ceiling(x1),by=(int)Ceiling(y1),bz=(int)Ceiling(z1);
   for(int x=ax;x<bx;x++)for(int y=ay;y<by;y++)for(int z=az;z<bz;z++)
     {
      int c=f(x+0.5,y+0.5,z+0.5);
      if(c!=0)Set(x,y,z,c<0?(byte)0:(byte)c);
     }
  }
 }
 static int Tint(int rgb,double k)
 {
  int Ch(int s)=>Clamp((int)Round(((rgb>>s)&255)*k),0,255)<<s;
  return Ch(16)|Ch(8)|Ch(0);
 }
 static double Sq(double v)=>v*v;
 // ---- settings ----
 // Items of a menu are written "Value|English|Русский".
 static ShapeParameter Menu(string id,string en,string ru,string[]items,int def=0)
 {
  string[]Part(int k)=>Array.ConvertAll(items,s=>s.Split('|')[k]);
  return new ShapeParameter{Id=id,Label=Lang.L(en,ru),Type=ParameterType.Dropdown,Default=Part(0)[def],
   DropdownValues=Part(0),DropdownLabels=Lang.L(Part(1),Part(2))};
 }
 static ShapeParameter Slider(string id,string en,string ru,int def,int min,int max)=>
  new ShapeParameter{Id=id,Label=Lang.L(en,ru),Default=def,Min=min,Max=max};
 static ShapeParameter Check(string id,string en,string ru,bool def)=>
  new ShapeParameter{Id=id,Label=Lang.L(en,ru),Type=ParameterType.Checkbox,Default=def};

 // What the player chose: a number, the place in a menu or 0/1, kept within the limits of the setting.
 sealed class Args
 {
  readonly Dictionary<string,object>p;
  readonly Dictionary<string,ShapeParameter>all=new Dictionary<string,ShapeParameter>();
  public Args(Dictionary<string,object>p,ShapeParameter[]list){this.p=p;foreach(var d in list)all[d.Id]=d;}
  public int this[string id]
  {
   get
   {
    var d=all[id];
    if(d.Type==ParameterType.Checkbox)return p.GetBool(id,(bool)d.Default)?1:0;
    if(d.Type!=ParameterType.Dropdown)return Clamp(p.GetInt(id,(int)d.Default),d.Min,d.Max);
    int i=Array.IndexOf(d.DropdownValues,p.GetString(id,(string)d.Default));
    return i>=0?i:Array.IndexOf(d.DropdownValues,(string)d.Default);
   }
  }
  public int Life(string id,int least,int[]table,string kind="kind")=>this[id]>0?Max(least,this[id]):table[this[kind]];
  public bool On(string id)=>this[id]!=0;
  public string Text(string id)=>(p.GetString(id,(string)all[id].Default)??"").Trim();
 }
 // ---- blocks of the game: name|code|average colour|English|Русский. A model is saved with them as its materials. ----
 static readonly string[]Blocks={
  "Sandstone|rock-sandstone|c49d66|Sandstone|Песчаник","SandBricks|stonebricks-sandstone|ab8b5d|Sandstone bricks|Кирпич из песчаника","Limestone|rock-limestone|b7ab8e|Limestone|Известняк","LimeBricks|stonebricks-limestone|9f9781|Limestone bricks|Кирпич из известняка","Chalk|rock-chalk|bebcb5|Chalk|Мел","ChalkBricks|stonebricks-chalk|a6a5a0|Chalk bricks|Меловой кирпич","ChalkCobble|cobblestone-chalk|9f9e97|Chalk cobble|Меловой булыжник",
  "Claystone|rock-claystone|957855|Claystone|Аргиллит","ClayBricks|stonebricks-claystone|846c4d|Claystone bricks|Кирпич из аргиллита","Granite|rock-granite|908a7e|Granite|Гранит","GraniteBricks|stonebricks-granite|807b70|Granite bricks|Гранитный кирпич","GraniteAged|agedstonebricks-granite|6c6659|Old granite bricks|Старый гранитный кирпич","GraniteCobble|cobblestone-granite|726c60|Granite cobble|Гранитный булыжник",
  "Andesite|rock-andesite|727b82|Andesite|Андезит","AndesiteBricks|stonebricks-andesite|666e74|Andesite bricks|Андезитовый кирпич","AndesiteCobble|cobblestone-andesite|687177|Andesite cobble|Андезитовый булыжник","Basalt|rock-basalt|333333|Basalt|Базальт","BasaltBricks|stonebricks-basalt|2e2e2e|Basalt bricks|Базальтовый кирпич","Shale|rock-shale|4b4b4b|Shale|Сланец серый","ShaleBricks|stonebricks-shale|454544|Shale bricks|Кирпич из сланца","Slate|rock-slate|453933|Slate|Аспидный сланец",
  "Conglomerate|rock-conglomerate|85785d|Conglomerate|Конгломерат","Phyllite|rock-phyllite|7f7471|Phyllite|Филлит","PhylliteBricks|stonebricks-phyllite|716866|Phyllite bricks|Кирпич из филлита","Bauxite|rock-bauxite|b96634|Bauxite|Боксит","BauxiteBricks|stonebricks-bauxite|a25c30|Bauxite bricks|Кирпич из боксита","Travertine|stonebricks-travertine|bea98a|Travertine bricks|Травертин","WhiteMarble|rockpolished-whitemarble|b6bbbb|White marble|Белый мрамор","GreenMarble|rockpolished-greenmarble|a1a28d|Green marble|Зелёный мрамор","RedMarble|rockpolished-redmarble|b59677|Red marble|Красный мрамор",
  "RedBrick|brickcourse-four-running-red|714d3f|Red brick|Красный кирпич","OrangeBrick|brickcourse-four-running-orange|7d5c40|Orange brick|Рыжий кирпич","TanBrick|brickcourse-four-running-tan|786446|Tan brick|Жёлто-бурый кирпич","BrownBrick|brickcourse-four-running-brown|665640|Brown brick|Коричневый кирпич","CreamBrick|brickcourse-four-running-cream|b3a98d|Cream brick|Кремовый кирпич","BlackBrick|brickcourse-four-running-black|3e3c32|Black brick|Чёрный кирпич","Clinker|brickcourse-four-running-clinker|413229|Clinker|Клинкер",
  "Plaster|plaster-plain|c1c0b9|White plaster|Белая штукатурка","DaubLight|daub-brownlight-normal|b3a295|Light daub|Светлая обмазка","DaubTan|daub-tan-normal|a19185|Tan daub|Бежевая обмазка","DaubYellow|daub-yellow-normal|b1915d|Yellow daub|Жёлтая обмазка","DaubPink|daub-pink-normal|c78869|Pink daub|Розовая обмазка","DaubOrange|daub-orange-normal|a56b44|Orange daub|Оранжевая обмазка","DaubGreen|daub-green-normal|737250|Green daub|Зелёная обмазка","DaubAsh|daub-ash-normal|8b8a86|Grey daub|Серая обмазка","DaubBrown|daub-brown-normal|544236|Brown daub|Коричневая обмазка",
  "TileGray|clayshingleblock-gray|515046|Grey shingles|Серая черепица","TileRed|clayshingleblock-red|714436|Red shingles|Красная черепица","TileOrange|clayshingleblock-orange|5d402b|Rusty shingles|Рыжая черепица","TileBrown|clayshingleblock-brown|5c4b37|Brown shingles|Коричневая черепица","TileBlack|clayshingleblock-black|33342c|Black shingles|Чёрная черепица","TileCream|clayshingleblock-cream|958d71|Cream shingles|Кремовая черепица","TileTan|clayshingleblock-tan|765c39|Tan shingles|Жёлто-бурая черепица","TileCopper|shingleblock-copper|6a6146|Copper shingles|Медная чешуя",
  "Oak|planks-oak-ud|806246|Oak|Дуб","Birch|planks-birch-ud|a88e65|Birch|Берёза","Larch|planks-larch-ud|c2a385|Larch|Лиственница","Pine|planks-pine-ud|875a24|Pine|Сосна","Acacia|planks-acacia-ud|77432d|Acacia|Акация","Walnut|planks-walnut-ud|725f58|Walnut|Орех","Ebony|planks-ebony-ud|4f3b2f|Ebony|Эбен","Redwood|planks-redwood-ud|bf8162|Redwood|Секвойя","Purpleheart|planks-purpleheart-ud|6f3e4c|Purpleheart|Амарант","Cypress|planks-baldcypress-ud|b9ad91|Bald cypress|Кипарис","Aged|planks-veryaged-ud|38332a|Aged wood|Старое дерево",
  "Iron|metalblock-new-plain-iron|665852|Iron|Железо","Steel|metalblock-new-plain-steel|7d7c7a|Steel|Сталь","Lead|metalblock-new-plain-lead|333832|Lead, almost black|Свинец, почти чёрный","BlackBronze|metalblock-new-plain-blackbronze|352421|Black bronze|Чёрная бронза","Copper|metalblock-new-plain-copper|a85f3a|Copper|Медь","Bronze|metalblock-new-plain-tinbronze|ae9553|Bronze|Бронза","Gold|metalblock-new-plain-gold|e1a844|Gold|Золото","OldCopper|metalblock-corroded-sheet-copper|68584c|Old copper|Старая медь","Riveted|metalblock-new-riveted-iron|645b56|Riveted iron|Клёпаное железо",
  "Glass|glass-plain|8fb9c9|Clear glass|Прозрачное стекло","Quartz|glass-quartz|c4bab4|Quartz glass|Кварцевое стекло","GreenGlass|glass-green|7d9a3a|Green glass|Зелёное стекло","BlueGlass|glass-blue|2c7f99|Blue glass|Синее стекло","VioletGlass|glass-violet|8c5f8c|Violet glass|Фиолетовое стекло","RedGlass|glass-red|af3f3f|Red glass|Красное стекло","YellowGlass|glass-yellow|c4b04a|Yellow glass|Жёлтое стекло","BrownGlass|glass-brown|8a5222|Brown glass|Коричневое стекло","SmokyGlass|glass-smoky|534c49|Smoky glass|Дымчатое стекло","PinkGlass|glass-pink|c27096|Pink glass|Розовое стекло","VintageGlass|glass-vintage|c7b3a6|Old glass|Старинное стекло",
  "LimeCobble|cobblestone-limestone|8f8669|Limestone cobble|Известняковый булыжник","LimeAged|drystone-limestone|857b5a|Dry limestone wall|Сухая кладка из известняка","Mudbrick|mudbrick-light|8e8263|Light mudbrick|Светлый саман","MudDark|mudbrick-dark|62573e|Dark mudbrick|Тёмный саман","Rammed|rammed-light-plain|837967|Rammed earth|Землебит","SandCobble|cobblestone-sandstone|b5905b|Sandstone cobble|Песчаниковый булыжник","SandAged|agedstonebricks-sandstone|9e7941|Old sandstone bricks|Старый песчаниковый кирпич",
  "ClayCobble|cobblestone-claystone|7f6644|Claystone cobble|Аргиллитовый булыжник","BasaltCobble|cobblestone-basalt|363939|Basalt cobble|Базальтовый булыжник","PhylliteCobble|cobblestone-phyllite|706966|Phyllite cobble|Филлитовый булыжник","ShaleCobble|cobblestone-shale|4a4c4c|Shale cobble|Сланцевый булыжник","Suevite|rock-suevite|7f7d71|Suevite|Зювит","Peridotite|rock-peridotite|6d6b4a|Peridotite|Перидотит","Chert|cobblestone-chert|5f4633|Chert cobble|Кремнистый булыжник","Dirt|packeddirt|735b36|Packed dirt|Утрамбованная земля","Hay|hay-normal-ud|79693e|Hay|Сено",
  "TileFire|clayshingleblock-fire|957754|Yellow shingles|Жёлтая черепица","FireBrick|claybricks-good-fire|977f5d|Fire bricks|Шамотный кирпич","Kimberlite|rockpolished-kimberlite|4b5d55|Polished kimberlite|Полированный кимберлит","KimberRaw|rock-kimberlite|667670|Kimberlite|Кимберлит",
  "PaintRed|creativeblock-32|b62727|Red paint (creative block)|Красная краска (творческий блок)","PaintOrange|creativeblock-35|b67727|Orange paint (creative block)|Оранжевая краска (творческий блок)","PaintYellow|creativeblock-37|b6ad27|Yellow paint (creative block)|Жёлтая краска (творческий блок)","PaintGreen|creativeblock-10|428838|Green paint (creative block)|Зелёная краска (творческий блок)","PaintTeal|creativeblock-47|27b69b|Turquoise paint (creative block)|Бирюзовая краска (творческий блок)","PaintBlue|creativeblock-51|2766b6|Blue paint (creative block)|Синяя краска (творческий блок)","PaintViolet|creativeblock-56|6e27b6|Violet paint (creative block)|Фиолетовая краска (творческий блок)","PaintPink|creativeblock-60|b62791|Pink paint (creative block)|Розовая краска (творческий блок)","PaintWhite|creativeblock-79|dadada|White paint (creative block)|Белая краска (творческий блок)","PaintGrey|creativeblock-73|828282|Grey paint (creative block)|Серая краска (творческий блок)","PaintBlack|creativeblock-66|1d1d1d|Black paint (creative block)|Чёрная краска (творческий блок)"};
 static string[]BlockRow(string id){foreach(var b in Blocks)if(b.StartsWith(id+"|"))return b.Split('|');throw new Exception("no block "+id);}
 static string[]Some(string ids)=>Array.ConvertAll(ids.Split(' '),id=>{if(id=="Auto")return "Auto|As the kind has it|Как у вида";var b=BlockRow(id);return b[0]+"|"+b[3]+"|"+b[4];});
 static byte Mat(Pen g,string id){var b=BlockRow(id);return g.Named(b[1],Convert.ToInt32(b[2],16));}
 // ---- heads of openings ----
 static int Rise(int head,double r,double d,double g=0)
 {
  if(d>r+g)return 0;double v=0,h,R,q=r-0.25+g;
  switch(head)
  {
   case 0:return(int)g;
   case 1:h=Max(0.8,r*0.36);R=(r*r+h*h)/(2*h);v=Sqrt(Max(0,Sq(R+g)-d*d))-(R-h);break;
   case 2:if(r<1.7&&g==0)return d<0.6?1:0;v=Sqrt(Max(0,q*q-d*d));break;
   case 3:case 4:h=head==3?r:r*1.9;v=Sqrt(Max(0,Sq(h+q)-Sq(d+h)));break;
   case 5:h=r*0.62;d/=r+g;v=(h+g)*(1-0.45*d-0.55*Pow(d,5));break;
   case 6:h=r*1.35;d/=r+g;v=(h+g)*(0.6*Sqrt(Max(0,1-d*d))+0.4*Pow(1-d,2.6));break;
   case 7:h=r*0.62;v=(h+g)*Sqrt(Max(0,1-Sq(d/(r+g))));break;
   case 8:v=(r+g-d)*1.0;break;
  }
  return Max(0,(int)Floor(v+0.5));
 }
 static int Top(int head,int w)=>Rise(head,w/2.0,(w&1)==0?0.5:0);
 // ---- openings: a window or a door as a picture of itself which can be laid on a straight, a round or a many-sided wall ----
 // ---- pieces of buildings. The pen of a wall: x along it, y up, z into it; 0 is its face, z < 0 stands in front of it ----
 static Pen Face(Pen g,int x0,int z0,int x1,int z1,int s)=>s==0?g.At(x0,0,z0):s==1?g.At(x0,0,z1,1):s==2?g.At(x1,0,z1,2):g.At(x1,0,z0,3);
 static int Spread(int n,int len,int w,int i)=>n<2?(len-w)/2:i<=n-1-i?(int)Round(i*(len-w)/(double)(n-1)):len-w-(int)Round((n-1-i)*(len-w)/(double)(n-1));
 static double Hash01(int a,int b,int c=0){uint h=(uint)(a*374761393+b*668265263+c*2147483+1013904223);h=(h^h>>13)*1274126177;h^=h>>16;return(h&0xffffff)/16777216.0;}

 sealed class Plan
 {
  public readonly int X,Z,W,D;readonly bool[]on;short[]far;
  public Plan(int x0,int z0,int x1,int z1){X=x0;Z=z0;W=x1-x0;D=z1-z0;on=new bool[W*D];}
  public Plan Rect(int x0,int z0,int x1,int z1,bool cut=false){for(int z=Max(0,z0-Z);z<Min(D,z1-Z);z++)for(int x=Max(0,x0-X);x<Min(W,x1-X);x++)on[z*W+x]=!cut;far=null;return this;}
  public Plan Round(double cx,double cz,double r,int sides=0,bool cut=false)
  {
   for(int z=Max(0,(int)(cz-r*1.1)-2-Z);z<Min(D,cz+r*1.1+2-Z);z++)for(int x=Max(0,(int)(cx-r*1.1)-2-X);x<Min(W,cx+r*1.1+2-X);x++)if(Off(x+X+0.5-cx,z+Z+0.5-cz,sides)<=r)on[z*W+x]=!cut;far=null;return this;
  }
  public bool In(int x,int z){x-=X;z-=Z;return x>=0&&z>=0&&x<W&&z<D&&on[z*W+x];}
  public int Far(int x,int z){if(far==null)Measure();x-=X;z-=Z;return x>=0&&z>=0&&x<W&&z<D?far[z*W+x]:9999;}
  void Measure()
  {
   far=new short[W*D];var a=new int[W*D];for(int side=0;side<2;side++)
   {
    for(int i=0;i<a.Length;i++)a[i]=on[i]==(side==0)?0:9999;
    int At(int x,int z)=>x<0||z<0||x>=W||z>=D?side==0?9999:0:a[z*W+x];
    for(int z=0;z<D;z++)for(int x=0;x<W;x++){int i=z*W+x;if(a[i]>0)a[i]=Min(a[i],1+Min(Min(At(x-1,z),At(x,z-1)),Min(At(x-1,z-1),At(x+1,z-1))));}
    for(int z=D-1;z>=0;z--)for(int x=W-1;x>=0;x--){int i=z*W+x;if(a[i]>0)a[i]=Min(a[i],1+Min(Min(At(x+1,z),At(x,z+1)),Min(At(x+1,z+1),At(x-1,z+1))));}
    for(int i=0;i<a.Length;i++)if(!on[i]==(side==0))far[i]=(short)(side==0?Min(a[i],9999):1-a[i]);
   }
  }
  public Plan Hide(Func<int,int,bool>drop){Measure();for(int i=0;i<far.Length;i++)if(drop(i%W+X,i/W+Z))far[i]=9999;return this;}
  public void Fill(Pen g,int y0,int y1,int from,int to,byte c)
  {
   if(y1<=y0)return;if(far==null)Measure();for(int z=0;z<D;z++)for(int x=0;x<W;x++){int f=far[z*W+x];if(f<from||f>to)continue;int e=x+1;while(e<W&&far[z*W+e]>=from&&far[z*W+e]<=to)e++;g.Box(X+x,y0,Z+z,X+e,y1,Z+z+1,c);x=e;}
  }
  public void Band(Pen g,int y,byte c,params int[]outs){for(int i=0;i<outs.Length;i++){int e=i+1;while(e<outs.Length&&outs[e]==outs[i])e++;if(outs[i]>0)Fill(g,y+i,y+e,0,outs[i],c);i=e-1;}}
  public void Frieze(Pen g,int y,int from,int to,byte c,params string[]rows)
  {
   if(far==null)Measure();int n=rows[0].Length;for(int z=0;z<D;z++)for(int x=0;x<W;x++)
    {
     int f=far[z*W+x];if(f<from||f>to)continue;int wx=x+X,wz=z+Z;bool side=false,front=false;for(int k=1;k<=to;k++){side|=In(wx-k,wz)||In(wx+k,wz);front|=In(wx,wz-k)||In(wx,wz+k);}
     int s=((side&&!front?wz:wx)%n+n)%n;for(int r=0;r<rows.Length;r++)if(rows[r][s]!=' '&&rows[r][s]!='.'||!side&&!front)g.Set(wx,y+rows.Length-1-r,wz,c);
    }
  }
  public void Hip(Pen g,int y,int over,Func<int,int>lift,int thick,byte c)
  {
   if(far==null)Measure();for(int z=0;z<D;z++)for(int x=0;x<W;x++){int f=far[z*W+x],e=over-f;if(e<0)continue;int t=lift(e),b=e>0?Min(t-thick,lift(e-1)-1):t-thick;g.Box(X+x,y+b,Z+z,X+x+1,y+t,Z+z+1,c);}
  }
 }
 static double Off(double dx,double dz,int sides){double a=Abs(dx),b=Abs(dz);return sides==0?Sqrt(a*a+b*b):sides==4?Max(a,b):Max(Max(a,b),(a+b)*0.70710678);}

 static void Shell(Pen g,int x0,int z0,int x1,int z1,int y0,int y1,int t,byte c){g.Box(x0,y0,z0,x1,y1,z0+t,c);g.Box(x0,y0,z1-t,x1,y1,z1,c);g.Box(x0,y0,z0+t,x0+t,y1,z1-t,c);g.Box(x1-t,y0,z0+t,x1,y1,z1-t,c);}
 static void Band(Pen g,int x0,int z0,int x1,int z1,int y,byte c,params int[]outs)
 {
  for(int i=0;i<outs.Length;i++){int o=outs[i],e=i+1;while(e<outs.Length&&outs[e]==o)e++;if(o>0){g.Box(x0-o,y+i,z0-o,x1+o,y+e,z0,c);g.Box(x0-o,y+i,z1,x1+o,y+e,z1+o,c);g.Box(x0-o,y+i,z0,x0,y+e,z1,c);g.Box(x1,y+i,z0,x1+o,y+e,z1,c);}i=e-1;}
 }
 static void Rail(Pen w,int x0,int x1,int y,int z0,int z1,byte c,params string[]rows)
 {
  int n=rows[0].Length,len=x1-x0,rest=len-len/n*n,a=x0+rest/2,b=x1-(rest-rest/2);for(int r=0;r<rows.Length;r++){int yy=y+rows.Length-1-r;for(int x=x0;x<x1;x++){char h=x<a||x>=b?'#':rows[r][(x-a)%n];if(h!='.'&&h!=' ')w.Box(x,yy,z0,x+1,yy+1,z1,c);}}
 }
 static void Roof(Pen g,int x0,int z0,int x1,int z1,int y,bool alongX,Func<int,int>lift,int thick,byte c,int hip=0,double hipSteep=1,int hipFrom=0,Func<int,int,int,byte>paint=null)
 {
  int a0=alongX?x0:z0,a1=alongX?x1:z1,b0=alongX?z0:x0,b1=alongX?z1:x1;
  for(int b=b0;b<b1;b++)
  {
   int e0=Min(b-b0,b1-1-b),run=0;int Deep(int a){double h=1e9;if((hip&1)!=0)h=a-a0;if((hip&2)!=0)h=Min(h,a1-1-a);return h>1e8?e0:Min(e0,hipFrom+(int)(h*hipSteep));}
   for(int a=a0;a<a1;a=run)
   {
    int e=Deep(a);byte q=paint==null?c:paint(a,e,b-b0<b1-1-b?0:1);run=a+1;if(paint==null){if(hip==0)run=a1;else while(run<a1&&Deep(run)==e)run++;}else while(run<a1&&Deep(run)==e&&paint(run,e,b-b0<b1-1-b?0:1)==q)run++;
    int t=lift(e),low=e>0?Min(t-thick,lift(e-1)-1):t-thick;if(alongX)g.Box(a,y+low,b,run,y+t,b+1,q);else g.Box(b,y+low,a,b+1,y+t,run,q);
   }
  }
 }
 static void Drum(Pen g,double cx,double cz,int y0,int y1,double r,double thick,int sides,byte c)
 {
  int k=(int)Ceiling(r*1.09)+1;for(int x=(int)Floor(cx)-k;x<=cx+k;x++)for(int z=(int)Floor(cz)-k;z<=cz+k;z++){double d=Off(x+0.5-cx,z+0.5-cz,sides);if(d<=r&&(thick<=0||d>r-thick))g.Box(x,y0,z,x+1,y1,z+1,c);}
 }
 static void Stack(Pen g,int x0,int z0,int x1,int z1,int y0,int y1,byte c,byte cap,byte pot)
 {
  g.Box(x0,y0,z0,x1,y1,z1,c);int k=g.V(2,1,1,0);if(g.Q<2)g.Box(x0-1,y1-g.V(9,5,0,0),z0-1,x1+1,y1-g.V(7,4,0,0),z1+1,c);g.Box(x0-(k>0?1:0),y1-k,z0-(k>0?1:0),x1+(k>0?1:0),y1,z1+(k>0?1:0),cap);if(g.Q<2)g.Box(x0-2+g.Q,y1,z0-2+g.Q,x1+2-g.Q,y1+g.V(2,1,0,0),z1+2-g.Q,cap);
  if(pot==0)return;int y=y1+g.V(2,1,0,0),p=g.V(4,2,1,1),h=g.V(7,4,2,1);bool alongX=x1-x0>=z1-z0;int len=alongX?x1-x0:z1-z0,n=Max(1,(len+g.V(3,2,1,1))/(p+g.V(3,2,1,1)));
  for(int i=0;i<n;i++){int s=Spread(n,len-g.V(2,0,0,0),p,i)+g.V(1,0,0,0),a=alongX?x0+s:x0+(x1-x0-p)/2,b=alongX?z0+(z1-z0-p)/2:z0+s;g.Box(a,y,b,a+p,y+h,b+p,pot);if(g.Q==0){g.Box(a-1,y+h-2,b-1,a+p+1,y+h-1,b+p+1,pot);g.Box(a+1,y+h-3,b+1,a+p-1,y+h,b+p-1,0);}}
 }
 // Letters 5 x 7: the letter and its seven rows, five dots each as one digit 0..V.
 const string Font="AEHHVHHH BUHHUHHU CEHGGGHE DUHHHHHU EVGGUGGV FVGGUGGG GEHGNHHF HHHHVHHH IE44444E J72222IC KHIKOKIH LGGGGGGV MHRLLHHH NHHPLJHH OEHHHHHE PUHHUGGG QEHHHLID RUHHUKIH SFGGE11U TV444444 UHHHHHHE VHHHHHA4 WHHHLLLA XHHA4AHH YHHHA444 ZV1248GV "
  +"0EHJLPHE 14C4444E 2EH1248V 3V2421HE 426AIV22 5VGU11HE 668GUHHE 7V124888 8EHHEHHE 9EHHF12C .00000CC ,0000C48 !4444404 ?EH12404 -000V000 '4480000 :0CC0CC0 &CIK8LID +044V440 /01248G0 (2488842 )8422248 "
  +"АEHHVHHH БVGGUHHU ВUHHUHHU ГVGGGGGG Д6AAAAVH ЕVGGUGGV ЁAVGUGGV ЖLLE4ELL ЗEH161HE ИHHJLPHH ЙA4HJLPH КHIKOKIH Л799999H МHRLLHHH НHHHVHHH ОEHHHHHE ПVHHHHHH РUHHUGGG СEHGGGHE ТV444444 УHHHF11E Ф4ELLLE4 ХHHA4AHH ЦIIIIIV1 ЧHHHF111 ШLLLLLLV ЩLLLLLV1 ЪO88E99E ЫHHHPLLP ЬGGGUHHU ЭEH171HE ЮILLTLLI ЯFHHF59H %OP248J3 ";
 static string[]Letters(string text)
 {
  var rows=new string[7];
  foreach(char ch in(text??"").ToUpperInvariant())
  {
   int at=ch==' '?-1:0;
   for(;at>=0&&at<Font.Length&&Font[at]!=ch;at+=9){}
   if(at>=Font.Length)continue;
   for(int r=0;r<7;r++)
   {
    int bits=at<0?0:"0123456789ABCDEFGHIJKLMNOPQRSTUV".IndexOf(Font[at+1+r]);
    if(rows[r]?.Length>0)rows[r]+=".";
    for(int b=at<0?2:4;b>=0;b--)rows[r]+=(bits>>b&1)!=0?'#':'.';
   }
  }
  for(int r=0;r<7;r++)rows[r]=rows[r]??"";
  return rows;
 }

 sealed class Haus
 {
  public Haus(Args a,Pen p,int no){this.a=a;g=home=p;Q=p.Q;U=p.U;sh=4-Q;kind=a["kind"];seed=a["seed"]+no*13;this.no=no;}
  readonly int no;
  /// <summary>How low the storeys of a kind may get, percent.</summary>
  static readonly int[]Low={85,80,80,100,90,90,95,95,95,80,80,80,100,80,100,95,80,80,95,80,85,80,85,80,80,90,95,90,95};
  // covering, posts show, gables, horns, feet, railing, windows, lanterns
  static readonly string[]Usual={"0 1 0 1 0 1 0 1","0 1 0 1 1 1 0 0","0 1 0 1 0 1 0 1","1 1 0 0 1 1 1 0","1 0 0 0 1 1 0 0","2 1 2 0 0 1 0 0","2 1 1 0 1 1 1 0","2 1 1 0 0 1 0 0","2 1 0 0 1 1 1 0","4 1 0 0 0 1 1 0",
   "1 1 1 0 0 1 0 0","0 0 1 1 1 1 1 0","3 1 1 0 0 1 0 0","3 1 0 0 0 2 0 0","2 1 1 0 0 1 1 0","0 1 1 1 1 2 2 1","0 1 1 1 1 1 2 0","5 1 0 0 1 1 2 1","1 1 0 0 1 1 1 1","1 1 0 0 1 1 1 1",
   "1 1 2 0 1 1 0 0","0 1 1 1 0 1 1 0","3 1 1 0 0 2 0 0","1 0 0 0 1 1 1 0","1 0 0 1 1 1 2 0","1 1 0 0 0 1 0 0","2 1 2 0 1 1 1 0","4 1 2 0 0 1 1 1","2 0 2 0 0 1 1 0"};
  static readonly string[]Blocks0={// walls | posts and floors | boards | gables | roof | stones | cloth | paper
   "Plaster|Walnut|Walnut|Walnut|Andesite|Limestone|PaintBlue|Quartz","Plaster|Oak|Walnut|Oak|Kimberlite|Suevite|PaintBlue|Quartz","Plaster|Oak|Walnut|Oak|Kimberlite|Granite|PaintBlue|Quartz","DaubTan|Ebony|Ebony|Ebony|TileGray|Granite|PaintBlue|Quartz","Plaster|Ebony|Ebony|Plaster|TileBlack|GraniteCobble|PaintBlue|Quartz","DaubLight|Aged|Walnut|Aged|Hay|GraniteCobble|PaintBlue|Quartz","DaubYellow|Walnut|Ebony|Walnut|Hay|GraniteCobble|PaintBlue|Quartz","DaubTan|Walnut|Ebony|Walnut|Hay|GraniteCobble|PaintBlue|Quartz","Plaster|Walnut|Ebony|Plaster|Hay|LimeCobble|PaintBlue|Quartz","Plaster|Walnut|Ebony|Walnut|Aged|AndesiteCobble|PaintBlue|Quartz",
   "Plaster|Walnut|Ebony|Walnut|TileGray|Granite|PaintBlue|Quartz","Plaster|Ebony|Aged|Ebony|TileBlack|Andesite|PaintBlue|Quartz","Plaster|Walnut|Ebony|Walnut|TileBrown|Granite|PaintBlue|Quartz","Gold|Ebony|Walnut|Ebony|TileBrown|Granite|PaintBlue|Quartz","DaubTan|Walnut|Walnut|Walnut|Hay|Granite|DaubGreen|Quartz","Plaster|Ebony|Aged|Ebony|TileGray|Granite|PaintBlue|Quartz","Plaster|Ebony|Walnut|Ebony|TileGray|Granite|PaintBlue|Quartz","Plaster|Walnut|Ebony|Walnut|OldCopper|Granite|PaintBlue|Quartz","DaubTan|Acacia|Acacia|Acacia|TileGray|Granite|Purpleheart|Quartz","DaubYellow|Ebony|Ebony|Ebony|TileBlack|Granite|PaintBlue|Quartz",
   "DaubTan|Aged|Walnut|Aged|TileGray|Andesite|PaintBlue|Quartz","Plaster|Walnut|Ebony|Walnut|Andesite|Granite|PaintBlue|Quartz","Larch|Cypress|Larch|Cypress|TileBrown|Granite|PaintGreen|Quartz","Plaster|Ebony|Aged|Plaster|TileGray|Granite|PaintBlue|Quartz","Plaster|Walnut|Cypress|Plaster|TileGray|Granite|PaintBlue|Glass","Larch|Walnut|Walnut|Walnut|TileRed|Limestone|PaintRed|Quartz","DaubTan|Walnut|Ebony|Walnut|Hay|GraniteCobble|PaintBlue|Quartz","DaubTan|Walnut|Walnut|Walnut|Aged|Granite|PaintRed|Quartz","Hay|Walnut|Walnut|Walnut|Hay|Granite|PaintBlue|Quartz"};
  /// <summary>The covering, the colour of its ribs and that of its joints.</summary>
  static readonly string[]Paare={"Andesite AndesiteBricks Andesite Shale","Kimberlite Kimberlite KimberRaw Slate","TileGray TileGray Suevite TileBlack","TileBlack TileBlack Shale Basalt","TileBrown TileBrown Walnut Aged","TileRed TileRed Chalk Bauxite","TileOrange TileOrange BrownBrick TileBrown","Slate Slate Shale Basalt","Shale Shale Andesite Basalt","Phyllite PhylliteBricks Phyllite Shale","Hay Hay TileTan TanBrick","TileTan TileTan Hay BrownBrick","Aged Aged Ebony BrownBrick","Walnut Walnut Ebony Aged","Oak Oak Walnut TanBrick","Larch Larch Birch Oak","OldCopper OldCopper TileCopper Slate","Copper Copper OldCopper TileRed","GreenMarble GreenMarble Peridotite DaubGreen","Lead Lead Shale Basalt"};
  int ground;bool lamps;string sign;byte R3;
  void Setup()
  {
   var u=Array.ConvertAll(Usual[kind].Split(' '),int.Parse);var b=Blocks0[kind].Split('|');string Id(string menu,int i)=>a.Text(menu)=="Auto"?b[i]:a.Text(menu);int Me(string menu,int i)=>a[menu]>0?a[menu]-1:u[i];artK=Me("tiles",0);fach=a["beams"]>0?2-a["beams"]:u[1];giebelK=Me("gable",2);endK=Me("ends",3);unterb=Me("feet",4);rail=u[5];askRail=a["rail"];gitterK=Me("window",6);lamps=a["lamps"]>0?a["lamps"]==1:u[7]>0;
   string w=Id("wall",0);if(no>0&&a.Text("wall")=="Auto"&&(kind==3||kind==18||kind==19))w=new[]{"DaubTan","DaubYellow","Plaster","DaubOrange","DaubLight","DaubPink"}[(no*2+seed)%6];S=Ma(w);string r=Id("cover",4);if(a["tiles"]==3&&a.Text("cover")=="Auto"&&artK==2&&u[0]!=2)r="Hay";if(a["tiles"]>0&&artK!=2&&u[0]==2&&a.Text("cover")=="Auto")r=artK==5?"OldCopper":artK>2?"Aged":"TileGray";string set=null;foreach(var q in Paare)if(q.StartsWith(r+" "))set=q;var t=(set??r+" "+r+" "+Kin(r,0)+" "+Kin(r,1)).Split(' ');R=Ma(t[1]);R2=Ma(t[2]);R3=Ma(t[3]);
   string d=Id("wood",1),e=Id("boards",2);W=Ma(d);W2=Ma(e==d?Kin(d,0):e);if(e==d&&d=="Walnut")W2=Ma("Walnut");T=Ma(Id("trim",3));S2=Ma(Id("base",5));S3=Ma("Shale");C=Ma(Id("cloth",6));C2=Ma("Plaster");Pa=Ma(Id("paper",7));G=Ma(gitterK==2?"Glass":a.Text("paper")=="Auto"?"Glass":a.Text("paper"));if(gitterK==2)Pa=G;F=W2;E=W;Dk=Ma("Basalt");M=Ma("Lead");L=Ma("Chalk");Fl=W;P=S2;P2=Ma("Suevite");Wa=Ma("BlueGlass");Lt=Ma("YellowGlass");if(fach==2)fach=1;
   kx=a["size"]/100.0;ky=Max(a["high"],Low[kind])/100.0;roofK=a["roof"];if(roofK==1)roofK=1;pitchK=a["pitch"];eaveK=a["eaves"];upK0=a["curl"];lit=a["lit"];doorsOpen=a["doors"]==0;inside=a["inside"]==0;roomsK=a["inside"]==2?3:a["inside"];ground=a["ground"];sign=a.Text("text");rim=0;pane=2;Ma("Dirt");
  }
  public int Left,Right,Gap;
  /// <summary>What stands on a plot from the right edge x0 to the left edge x1.</summary>
  public void Plan()
  {
   Setup();switch(kind){case 0:Court();break;case 1:Green();break;case 2:Corner();break;case 3:Machiya();break;case 4:Kura();break;case 5:Gassho();break;case 6:Magariya();break;case 7:Minka();break;case 8:Yamato();break;case 9:Honmune();break;case 10:Samurai();break;case 11:Nagaya();break;case 12:Katsura();break;case 13:Kinkaku();break;case 14:Tea();break;case 15:Dogo();break;case 16:Sento();break;case 17:Ginzan();break;case 18:Ochaya();break;case 19:Izakaya();break;case 20:Funaya();break;case 21:Dojo();break;case 22:Noh();break;case 23:Sake();break;case 24:Giyofu();break;case 25:Okinawa();break;case 26:Mill();break;case 27:Chaya();break;case 28:Chise();break;}
   if(sign!=""&&kind!=19)Tafel(all[0].x0/(double)U/kx+2,Min(-2,all[0].z0/(double)U/kx-2),sign);Do(6,Rooms);int x0=int.MaxValue,x1=int.MinValue;foreach(var m in all){x0=Min(x0,m.x0);x1=Max(x1,m.x1);}foreach(var r in yane){x0=Min(x0,r.ax);x1=Max(x1,r.bx);}if(kind==3||kind==18){x0=all[0].x0;x1=all[0].x1;}Left=-Min(x0,plot0);Right=Max(x1,plot1);Gap=kind==3||kind==18?0:B(2);
   if(ground>0)Garten1();
  }
  int plot0=int.MaxValue,plot1=int.MinValue;
  void Lot(double x0,double x1){plot0=X(x0);plot1=X(x1);}
  public void Go(int at){g=home.At(at,0,0);shift=at;foreach(var m in all)most=Max(most,m.Y1);most+=B(14);DoAll();}
  /// <summary>Two levels or more under a high roof: the next floor, as long as a player can stand on it.</summary>
  void Weiter(Mass d,Func<Mass,int,List<(int,int,int,int)>>At,List<Mass>dach)
  {
   if(kind!=5)return;for(int k=0;k<4;k++)
   {
    int y=d.low,y2=y+B(2.4),n=0,st=V(2,1,1,1);if(d.roof==null)return;var ok=new List<(int,int)>();for(int x=d.x0;x<d.x1;x+=1)for(int z=d.z0;z<d.z1;z+=1){int h=d.roof(x,z);if(h==None||h-V(16,8,3,2)<=y2||g.Get(x,y2,z)!=0)continue;ok.Add((x,z));if(h-V(16,8,3,2)>y2+B(1.9))n++;}if(n<6*U*U)return;foreach(var(x,z)in ok)for(int yy=y2-Slab;yy<y2;yy++)if(g.Get(x,yy,z)==0)g.Set(x,yy,z,Fl);
    d.ys[1]=y2;var m2=new Mass{x0=d.x0,z0=d.z0,x1=d.x1,z1=d.z1,low=d.low,th=0,wall=d.wall,no=d.no+20+k,use="U",loft="U",roof=d.roof,ys=new[]{d.low,y2}};int cz=(m2.z0+m2.z1)/2,cx=(m2.x0+m2.x1)/2,hw=B(0.85);bool lx=m2.x1-m2.x0>m2.z1-m2.z0;var e=Boden(m2,At,lx?(m2.x0,cz-hw,m2.x1,cz+hw):(cx-hw,m2.z0,cx+hw,m2.z1));if(e==null){foreach(var(x,z)in ok)for(int yy=y2-Slab;yy<y2;yy++)if(g.Get(x,yy,z)==Fl)g.Set(x,yy,z,0);d.ys[1]=y+B(2.6);return;}dach.Add(e);d=e;
   }
  }
  // ---- parts that many houses share. x runs from the right hand of who looks at the front to the left hand, z from the front to the back ----
  /// <summary>A house on a raised floor.</summary>
  Mass Ho(double x0,double z0,double x1,double z1,string st,string use,double up=0.75){var m=Bx(x0,z0,x1,z1,up>0?Max(1,B(up)):0,st,0,-1,use);Unterbau(m);return m;}
  static string Erst(string st,int from,int n=9){var q=st.Split(' ');var l=new List<string>();for(int i=from;i<Min(q.Length,from+n);i++)l.Add(q[i]);return string.Join(" ",l);}
  /// <summary>Where a skirt round a storey lies on its wall: below the floor of the next one.</summary>
  int Sy(Mass m,int lev=1,double low=1.4)=>m.ys[Min(lev,m.N)]-B(low);
  /// <summary>A roof on posts, open below. high: up to its beams.</summary>
  Mass Laube(double x0,double z0,double x1,double z1,double high,double post=0.4,int y0=0,string sides="frl",int nx=1,int nz=1)
  {
   int yt=y0+(int)Round(B(high)*ky);var m=new Mass{x0=X(x0),z0=X(z0),x1=X(x1),z1=X(z1),th=Wall0,wall=S,hollow=false,use="-",low=yt-1,no=60+yane.Count,ys=new[]{yt-1,yt}};Do(5,()=>
   {
    int p=Max(1,B(post)),bh=V(7,4,1,1);g.Box(m.x0,yt-bh,m.z0,m.x1,yt,m.z0+p,W);if(sides.IndexOf('b')>=0)g.Box(m.x0,yt-bh,m.z1-p,m.x1,yt,m.z1,W);foreach(int x in new[]{m.x0,m.x1-p})g.Box(x,yt-bh,m.z0,x+p,yt,m.z1,W);
    for(int i=0;i<=nx;i++)for(int j=0;j<=nz;j++){if(i%nx!=0&&j%nz!=0||j==nz&&sides.IndexOf('b')<0)continue;int x=Clamp(m.x0+Edge(m.x1-m.x0,nx,i)-p/2,m.x0,m.x1-p),z=Clamp(m.z0+Edge(m.z1-m.z0,nz,j)-p/2,m.z0,m.z1-p);int yb=y0;g.Box(x,yb,z,x+p,yt-bh,z+p,W);if(Q<2){g.Box(x-2,yb,z-2,x+p+2,yb+V(4,2,0,0),z+p+2,y0==0?S2:W2);if(Q==0)foreach(int e in new[]{0,1})g.Box(e==0?x-5:x+p,yt-bh-5,z+1,e==0?x:x+p+5,yt-bh,z+p-1,W2);}}
   });return m;
  }
  /// <summary>A pent roof before a wall. y: the height at the wall, from and to: along the wall in blocks of the plan (0, 0 the whole side).</summary>
  Yane Hisashi(Mass m,int s,int y,double deep=1.2,double pitch=0.42,double from=0,double to=0)
  {
   int d=Max(1,(int)Round(B(deep)*eaveK/100.0));if(Q>1)d=Min(d,V(0,0,6,3));bool lx=s%2==0;int a0=from==to?lx?m.x0:m.z0:X(from),a1=from==to?lx?m.x1:m.z1:X(to),art=artK==2?3:artK,oe=from==to?0:V(5,3,1,1);a0-=oe;a1+=oe;
   var r=new Yane{m=m,kd=3,lx=lx,ov=d,oe=0,y=y,th=Max(1,Dicke(art)*3/4),art=art,pitch=pitch*pitchK/100.0,bend=0.1,half=d+1,zu=s==0?4:s==2?1:s==1?8:2,c=artK==2?W2:R,c2=artK==2?W:R2,c3=artK==2?W2:R3};
   if(s==0){r.az=m.z0-d;r.bz=m.z0;}else if(s==2){r.az=m.z1;r.bz=m.z1+d;}else if(s==1){r.ax=m.x0-d;r.bx=m.x0;}else{r.ax=m.x1;r.bx=m.x1+d;}if(lx){r.ax=a0;r.bx=a1;}else{r.az=a0;r.bz=a1;}r.m=null;Reihe(r);r.vorn=0;r.kd=3;return r;
  }
  /// <summary>A little balcony with a railing; at: its middle in blocks of the plan.</summary>
  void Altan(Mass m,int s,double at,double wide,int lev=1,double deep=0.95,int rk=0)
  {
   if(lev>=m.N)return;int y=m.ys[lev],hw=B(wide/2),d=Max(1,B(deep)),c=X(at);bool lx=s%2==0;int ax=lx?c-hw:s==1?m.x0-d:m.x1,bx=lx?c+hw:s==1?m.x0:m.x1+d,az=lx?s==0?m.z0-d:m.z1:c-hw,bz=lx?s==0?m.z0:m.z1+d:c+hw;Do(5,()=>{for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++)g.Box(x,y-V(4,2,1,1),z,x+1,y,z+1,(((lx?z:x)+4096)/V(4,3,2,2)&1)==0?W:Like(W));if(Q>1)return;for(int i=0;i<3;i++){int p=i==0?0:i==1?hw-V(2,1,0,0):2*hw-V(4,2,0,0),t=V(4,2,0,0);for(int k=0;k<d;k++){int hh=V(4,2,0,0)+(d-1-(lx?s==0?k:d-1-k:s==1?k:d-1-k))*0+k;int o=lx?s==0?m.z0-d+k:m.z1+d-1-k:s==1?m.x0-d+k:m.x1+d-1-k;if(lx)g.Box(ax+p,y-V(4,2,0,0)-Min(k+1,B(0.6)),o,ax+p+t,y-V(4,2,0,0),o+1,W2);else g.Box(o,y-V(4,2,0,0)-Min(k+1,B(0.6)),az+p,o+1,y-V(4,2,0,0),az+p+t,W2);}}});Brust(ax,az,bx,bz,y,s==0?"frl":s==2?"brl":s==1?"rfb":"lfb",rk>0?rk:rail);
  }
  /// <summary>The flat top of a box as a floor of boards with a railing.</summary>
  void Dielen(Mass m,string sides,int rk=0){byte w1=W,w2=Like(W);Do(3,()=>{for(int x=m.x0;x<m.x1;x++)for(int z=m.z0;z<m.z1;z++)if(g.Get(x,m.Y1-1,z)!=0)g.Set(x,m.Y1-1,z,((x+4096)/V(4,3,2,2)&1)==0?w1:w2);});Brust(m.x0,m.z0,m.x1,m.z1,m.Y1,sides,rk>0?rk:rail);}
  /// <summary>Posts, beams and plaster on the gable of a box; win: paper windows in it, one row for every so many blocks of height.</summary>
  void Fachgiebel(Mass m,int s,bool boards=false,double win=0,double from=0.7)=>Do(4,()=>
  {
   if(m.roof==null)return;var w=Of(m,s);int n=m.Long(s),y0=m.Y1,t=V(4,2,1,1),po=V(1,1,0,0);int Top(int x){int y=y0;while(y<y0+B(16)&&w.Get(x,y,m.th-1)==m.wall)y++;return y;}if(Top(n/2)-y0<B(0.8))return;int k=2*Max(1,(int)Round(n/(3.9*U)));var tops=new int[n];for(int x=0;x<n;x++)tops[x]=Top(x);if(boards)for(int x=0;x<n;x++)for(int y=y0;y<tops[x];y++)w.Set(x,y,0,x%V(5,3,2,2)==0?W:W2);
   for(int x=0;x<n;x++){bool post=false;for(int i=0;i<=k;i++){int p=Edge(n,k,i)-t/2;post|=x>=p&&x<p+t;}if(post)w.Box(x,y0,-po,x+1,tops[x],1,W);if(Q<3)for(int y=y0;y<tops[x];y+=B(1.2))w.Box(x,y,-po,x+1,Min(tops[x],y+V(3,2,1,1)),1,W);}
   if(win<=0||Q>2)return;for(int l=0;l<5;l++){int ya=y0+B(from+l*win),ye=ya+B(1.05),x0=0,x1=n;while(x0<n&&tops[x0]<ye+V(5,3,1,1))x0++;while(x1>x0&&tops[x1-1]<ye+V(5,3,1,1))x1--;int free=x1-x0,one=B(1.5);if(free<one+V(4,2,0,0))return;int c=Clamp((free-V(4,2,0,0))/(one+V(6,3,1,1)),1,4);for(int i=0;i<c;i++){int xa=x0+(2*i+1)*free/(2*c)-one/2;Papier(w,xa,xa+one,ya,ye,m.th,false,false,l*9+i+s,false);if(Q<2){w.Box(xa-2,ya-2,-2,xa+one+2,ya,0,W);w.Box(xa-2,ye,-2,xa+one+2,ye+2,0,W);}}}
  });
  /// <summary>A smoke outlet on a ridge: slats under a little roof.</summary>
  void Rauch(Yane r,double at,double len)=>Do(3,()=>{if(r.kd==4)return;int c=X(at),hl=B(len/2),cz=r.lx?(r.az+r.bz)/2:(r.ax+r.bx)/2,y=r.lx?Dh(r,c,cz):Dh(r,cz,c);if(y==None)return;int hw=V(9,5,2,1),hh=V(10,5,2,1),ro=V(5,3,1,1);void Bk(int a0,int b0,int y0,int a1,int b1,int y1,byte k){if(r.lx)g.Box(c+a0,y0,cz+b0,c+a1,y1,cz+b1,k);else g.Box(cz+b0,y0,c+a0,cz+b1,y1,c+a1,k);}Bk(-hl,-hw,y-V(8,4,1,1),hl,hw,y+hh,W2);if(Q<2)for(int i=-hl+2;i<hl-2;i++)if((i+400)%V(4,3,1,1)>V(1,0,0,0))foreach(int e in new[]{-hw,hw-1})Bk(i,e,y+V(3,2,0,0),i+1,e+1,y+hh-1,Dk);for(int b=-hw-ro;b<hw+ro;b++){int t=y+hh+(int)((hw+ro-Abs(b+0.5))*0.62);Bk(-hl-ro,b,t-V(3,2,1,1),hl+ro,b+1,t+1,r.c);}if(Q<3)Bk(-hl-ro-V(1,1,0,0),-V(3,2,1,1),y+hh+(int)((hw+ro)*0.62),hl+ro+V(1,1,0,0),V(3,2,1,1),y+hh+(int)((hw+ro)*0.62)+V(4,2,1,1),r.c2);});
  /// <summary>Other tiles for a part of a house.</summary>
  void Mit(string cover,int art,Action act){var was=(R,R2,R3,artK);if(a["tiles"]==0&&a.Text("cover")=="Auto"){foreach(var q in Paare)if(q.StartsWith(cover+" ")){var t=q.Split(' ');R=Ma(t[1]);R2=Ma(t[2]);R3=Ma(t[3]);}artK=art;}act();(R,R2,R3,artK)=was;}
  /// <summary>The upper storey stands inside the roof of the lower one: its floor lies higher, the room below reaches up to it.</summary>
  Mass Drauf(Mass m,double x0,double z0,double x1,double z1,string st,string use,double lift,byte wall=0){var o=Bx(x0,z0,x1,z1,m.Y1+B(lift),st,wall,-1,use);o.low=m.Y1;Do(1,()=>g.Box(Max(o.x0+o.th,m.x0+m.th),m.Y1-Slab,Max(o.z0+o.th,m.z0+m.th),Min(o.x1-o.th,m.x1-m.th),o.ys[0]-Slab,Min(o.z1-o.th,m.z1-m.th),0));return o;}
  // ---- the kinds ----
  void Court()
  {
   string st=St("4.4 3"),one=Erst(st,0,1);bool hoch=a["storeys"]!=1;var re=Ho(0,0,8,19.5,st,"HHHH");var li=Ho(25.5,0,33.5,19.5,st,"HHHH");var mi=Ho(9.5,19.5,24,31,st,"YRLO");var er=Ho(0,19.5,9.5,31,one,"KW");var el=Ho(24,19.5,33.5,31,one,"WL");var v=Ho(11.75,15.8,21.75,19.5,"3.5","Y");
   if(hoch){foreach(var m in new[]{re,li,mi,er,el})Saum(m,Sy(m),1.35,0.45);for(int i=2;i<re.N;i++)foreach(var m in new[]{re,li,mi})Saum(m,Sy(m,i),1.1,0.42);Dach1(re,'i',0.66,1.5);Dach1(li,'i',0.66,1.5);Dach1(mi,'i',0.68,1.6);Dielen(er,"rb",3);Dielen(el,"lb",3);}
   else{Dach1(mi,'i',0.66,1.4,-1,0,0.3,1);Dach1(er,'i',0.62,1.4,-1,2);Dach1(el,'i',0.62,1.4,-1,-2);Dach1(re,'i',0.62,1.4,-1,1);Dach1(li,'i',0.62,1.4,-1,1);}
   Dach1(v,'i',0.72,1.4,-1,3,0.1);foreach(var m in new[]{re,li}){Ken(m,0,"bssb","bSsb");Ken(m,2,"-",".S..");}Ken(re,1,"bbssbbssbb","bbSbb.bSbb");Ken(li,3,"bbssbbssbb","bbSbb.bSbb");Ken(re,3,"bssbssbssb","bSbbbSbbsb");Ken(li,1,"bssbssbssb","bSbbbSbbsb");Ken(mi,0,"bs....sb","bssssssb");Ken(mi,2,"bssbbssb","bssbbssb");Ken(mi,1,"-","b.S.b");Ken(mi,3,"-","b.S.b");Ken(er,1,"hvvh.h");Ken(er,2,"hvhhv");Ken(er,0,"-");Ken(el,3,"hsshvh");Ken(el,2,"hvhhs");Ken(v,0,"bgDgb");Ken(v,1,"bb");Ken(v,3,"bb");
   for(int i=1;i<re.N;i++){Engawa(re,"frl",1,0,i,false,false);Engawa(li,"frl",1,0,i,false,false);Brust(re.x0-B(1),re.z0-B(1),re.x1+B(1),re.z1,re.ys[i],"frl",rail);Brust(li.x0-B(1),li.z0-B(1),li.x1+B(1),li.z1,li.ys[i],"frl",rail);}
   Grund(re,"z14.6(x6(q4.6(H),c),c)");Pforte(re,er,7);Grund(li,"z14.6(x27.5(c,q4.6(H)),c)");Pforte(li,el,26.4);Grund(er,"z21.4(c,x5(W,K))");Grund(el,"z21.4(c,x28(T,L))");Pforte(er,mi,20.5);Pforte(el,mi,20.5);Grund(mi,"z25(Y,x14.4(c,R))","z21.4(c,x14.2(c,z25.5(r4.6(H),z26.9(c,r4.6(H)))))");if(lamps){Lampion(14.3,15,v.ys[0]);Lampion(19.2,15,v.ys[0]);}
  }
  void Green()
  {
   var m=Ho(0,0,23,11.5,St("4.4 3.1"),"HYLKWH");for(int i=1;i<m.N;i++){var s=Saum(m,Sy(m,i),1.35,0.45);if(i==1)Zwerch(s,0,11.5,5.4,false,1.3,0.72);}Dach1(m,'i',0.7,1.5);Ken(m,0,".s.shDDhs.s.","..S..SS..S..");Ken(m,1,".ss.s.",".s.s..");Ken(m,3,".s.ss.","..s.s.");Ken(m,2,".s.vh.hvs.s.",".S....s...S.");for(int i=1;i<m.N;i++){Altan(m,0,4.8,2.6,i);Altan(m,0,11.5,4.6,i);Altan(m,0,18.2,2.6,i);Altan(m,2,2.9,2.6,i);Altan(m,2,20.1,2.6,i);}
   Grund(m,"z4.7(x9.4(r4.6(H),x13.6(Y,r4.6(L))),z6.6(c,x4.6(K,x9.4(W,x13.6(c,r4.6(H))))))","z4.7(r4.6(H),z6.6(c,x9.4(r4.6(B),x13.6(c,r4.6(H)))))");if(lamps){Lampion(9,-0.9,m.ys[0]);Lampion(14,-0.9,m.ys[0]);}
  }
  void Corner()
  {
   var f=Ho(0,0,18,6.6,St("4.2 3"),"YRLO");var w=Ho(7.4,6.6,18,19,"3.3","HHKW");Dach1(f,'k',0.72,1.35,1.1);Dach1(w,'i',0.66,1.35,-1,-3);var v=Laube(-3.3,1,0,5.6,2.9,0.42,f.ys[0],"frl",1,1);Dach1(v,'r',0.38,1.1,0.7);
   Ken(f,0,".ss..kk.s",".qq..qq..");Ken(f,1,"wDw","sSs");Ken(f,2,"x..s.....","s.q......");Ken(f,3,"vv.","w.w");Ken(w,1,".SsS.s");Ken(w,3,"v.ss.v");Ken(w,2,".gSg.");Engawa(w,"r",1.4,0,0,true);Engawa(w,"b",1.2,0,0,true);Altan(f,1,3.3,4);int y=f.ys[0];for(int i=2;i<f.N;i++)Saum(f,Sy(f,i),1,0.42);
   Do(5,()=>{int x0=v.x0,z0=v.z0,z1=v.z1;g.Box(x0,0,z0,f.x0,y,z1,S2);for(int x=x0;x<f.x0;x++)for(int z=z0;z<z1;z++)if(((x/V(12,6,3,2))+z/V(12,6,3,2)&1)==0)g.Set(x,y-1,z,P2);});Stufen(-3.3,3.3,1,2,y,0,S2);Brust(v.x0,v.z0,f.x0,v.z1,y,"frb",1);
   Grund(f,"x5(Y,x9.4(c,x13.6(R,L)))","x5(H,x9.4(c,r4.3(H)))");Grund(w,"x9.4(c,z10.8(H,z15(H,x13.6(W,K))))");Pforte(f,w,8.4);
   Do(5,()=>{if(Q>2)return;int ya=w.ys[0]+B(2.55),x0=w.x0-B(3),t=V(2,1,1,1),p=V(7,4,2,2);byte c=Ma("Redwood");for(int z=X(8);z<X(17.6);z++){bool a1=(z-X(8))%p<t;for(int x=x0;x<w.x0;x++)if((a1||(x-x0)%p<t)&&g.Get(x,ya,z)==0)g.Box(x,ya+(a1?t:0),z,x+1,ya+(a1?2*t:t),z+1,c);}foreach(int z in new[]{X(8),X(12.7),X(17.6)-V(3,2,1,1)})g.Box(x0,0,z,x0+V(3,2,1,1),ya,z+V(3,2,1,1),W);});if(lamps){Lampion(-2.8,1.6,y);Lampion(-2.8,5,y);}
  }
  void Machiya()
  {
   double wd=6.4+(no>0?new[]{0,-0.9,0.9,1.8}[(no+seed)%4]:0);string st=St("3.1 2.5");bool alt=no%2==1;var v=Bx(0,0,wd,7.6,0,st,0,-1,"SL");var g0=Bx(0,7.6,2.2,12.2,0,"2.7",0,-1,"K");var h=Bx(0,12.2,wd,21,0,Erst(St("3.1 2.9"),0),0,-1,"LH");var k=Bx(0.6,24.6,wd-0.6,29.6,0,"2.9 2.4",Ma("Plaster"),-1,"AA");
   Dach1(v,'k',0.52,0.9,0.12,0,0,1);Dach1(h,'k',0.52,0.9,0.12,0,0,1);Dach1(g0,'l',0.36,0.5,0.02);Dach1(k,'k',0.62,0.6,0.4,0,0,1);Hisashi(v,0,v.ys[1]-B(0.45),1.05,0.4);if(h.N>1){Hisashi(h,0,h.ys[1]-B(0.4),0.9,0.4,2.4,wd);Hisashi(h,2,h.ys[1]-B(0.4),1.2,0.4);}
   Ken(v,0,alt?"qqD":"kkD",v.N>2?"kkk":alt?"www":"mmm","kkk");Ken(v,2,".s-","ww.");Ken(v,1,"....","....");Ken(v,3,"....","....");Ken(g0,3,"vS");Ken(g0,1,"..");Ken(h,0,"sS-",".w.");Ken(h,2,"sSD","sSs");Ken(h,1,"....","....");Ken(h,3,"....","....");int f0=fach;fach=0;Ken(k,0,"nDn",".i.");foreach(int s in new[]{1,3})Ken(k,s,"nnn",".i.");Ken(k,2,"nnn",".i.");fach=f0;Altan(h,2,wd/2,3.6);Engawa(h,"b",1,0,0,false,false);Giebel1(k,0);
   Grund(v,"x1.9(c,z4(S,L))","z4(H,c)","z4(H,c)");Grund(h,"x2.4(K,z16.6(L,H))","z16.6(x2.6(c,B),H)");Pforte(v,g0,1);Pforte(g0,h,1);Do(5,()=>{int x0=X(wd)-V(4,2,1,1),y1=B(2);g.Box(x0,0,v.z1,x0+V(4,2,1,1),y1,h.z0,W2);g.Box(x0-V(2,1,0,0),y1,v.z1,X(wd),y1+V(3,2,1,1),h.z0,R);});
   Do(5,()=>{if(Q>1||alt)return;var w=Of(v,0);int n=v.Long(0),hh=B(0.62);for(int x=X(2.3);x<n-3;x++){if(w.Get(x,B(0.2),-1)!=0&&w.Get(x,B(0.2),-2)!=0)continue;for(int i=0;i<hh;i++){int z=-V(3,2,0,0)-(int)(V(8,4,0,0)*Sqrt(1-Sq(i/(double)hh)));if(x%V(3,2,1,1)>0)w.Set(x,i,z,Ma("TileTan"));}}});if(lamps)Lampion(2.6,-0.6,v.ys[0],Ma("PaintRed"),0.3);if(no==0&&ground==1)Steinlampe(4.4,9.9);Lot(0,wd);
  }
  /// <summary>A little window with a hood in the gable of a storehouse.</summary>
  void Giebel1(Mass m,int s)=>Do(4,()=>{if(m.roof==null||Q>2)return;var w=Of(m,s);int n=m.Long(s),y=m.Y1+B(0.35),hw=B(0.3);if(w.Get(n/2,y+B(0.7),1)==0)return;w.Box(n/2-hw,y,0,n/2+hw,y+B(0.45),V(3,2,1,1),0);w.Box(n/2-hw,y,V(3,2,0,0),n/2+hw,y+B(0.45),V(4,3,1,1),Dk);if(Q<2)for(int i=0;i<V(6,3,0,0);i++)w.Box(n/2-hw-2,y+B(0.45)+V(6,3,0,0)/2-i/2,-1-i,n/2+hw+2,y+B(0.45)+V(6,3,0,0)/2-i/2+2,-i,R);});
  void Kura()
  {
   int th=V(11,6,2,1);var m=Bx(0,0,6.4,9,0,St("3.2 2.7"),0,-1,"XA",th);Dach1(m,'k',0.62,0.75,0.6,0,0,2);int f0=fach;Ken(m,0,"=nDn","=.i.");Ken(m,1,"nnnn",".i.i");Ken(m,3,"nnnn","i.i.");Ken(m,2,"nnn",".i.");Giebel1(m,0);Hisashi(m,0,B(2.75*ky)+Slab,1.05,0.42,1.9,4.5);
   Do(5,()=>{if(Q>2)return;var w=Of(m,0);int n=m.Long(0),hw=B(0.62),y0=m.ys[0],y1=y0+B(2.1),f=V(3,2,1,1);for(int i=0;i<V(3,2,1,1);i++){int o=hw+V(3,2,0,0)+i*f;foreach(int e in new[]{n/2-o-f,n/2+o})for(int y=y0;y<y1+(i+1)*f;y++)if(w.Get(e+1,y,0)!=0)w.Box(e,y,-V(3,2,1,1)+i,e+f,y+1,1,S);w.Box(n/2-o-f,y1+i*f,-V(3,2,1,1)+i,n/2+o+f,y1+(i+1)*f,0,S);}if(Q>1)return;foreach(int e in new[]{0,1}){int a0=e==0?n/2-hw-V(24,12,0,0)-f:n/2+hw+V(8,4,0,0)+f;w.Box(a0,y0,-V(6,3,0,0),a0+V(16,8,0,0),y1,-V(2,1,0,0),S);w.Box(a0+V(5,2,0,0),y0+B(1.4),-V(2,1,0,0),a0+V(11,6,0,0),y0+B(1.7),0,S);w.Box(a0+2,y0+2,-V(7,4,0,0),a0+V(14,6,0,0),y1-2,-V(6,3,0,0),S3);}});
  }
  void Gassho()
  {
   var m=Bx(0,0,17,9.6,0,St("3.1"),0,-1,"KIHB");m.loft="U";var r=Dach1(m,'k',1.62,1.1,0.9,0,0,1);Ken(m,0,"hvDDhsSsh","hvhhvhvh.");Ken(m,2,"hvh.vhsvh","hvh.vhvh.");Ken(m,1,"hDvsh","hvhvh");Ken(m,3,"hsssh","hvsvh");foreach(int s in new[]{1,3}){Fachgiebel(m,s,true,2.4,0.85);Hisashi(m,s,m.Y1-B(0.1),0.95,0.5);}Engawa(m,"l",1,0,0,false,false);Grund(m,"x5.6(K,z5(x11.4(I,H),x11.4(L,B)))","x5.6(c,r5(B))");Stiege(m,0,0,5.6,9.6);
  }
  void Magariya()
  {
   var m=Bx(0,5.4,15.5,14,0,St("3"),0,-1,"KILB");var w=Bx(9.3,0,15.5,5.4,0,"2.9",0,-1,"G");m.loft="A";w.loft="A";var r=Dach1(m,'y',0.98,1.05,-1,0,0,1);Dach1(w,'i',0.98,1.05,-1,1);Rauch(r,7.7,3);Ken(m,0,"...DDh.s");Ken(m,0,"-");Ken(m,1,"hvsSh");Ken(m,2,"hvh.vshvh");Ken(m,3,"hv.vh");Ken(w,0,"hDh");Ken(w,1,"hNh");Ken(w,3,"vhv");Kenm(m,0,0,9.3,"hSsDh");Engawa(m,"r",1,0,0,false,false);Grund(m,"x9(z9.6(x4.6(H,I),x4.6(B,L)),K)");Stiege(m,9,5.4,15.5,14);Pforte(m,w,12.4);
  }
  /// <summary>The bays of a part of a side only: from..to in blocks of the plan.</summary>
  void Kenm(Mass m,int s,double from,double to,params string[]rows){var o=new Mass{x0=s%2==0?Max(m.x0,X(from)):m.x0,x1=s%2==0?Min(m.x1,X(to)):m.x1,z0=s%2==1?Max(m.z0,X(from)):m.z0,z1=s%2==1?Min(m.z1,X(to)):m.z1,th=m.th,wall=m.wall,low=m.low,ys=m.ys,no=m.no+30,use=m.use};Ken(o,s,rows);}
  void Minka()
  {
   var m=Bx(0,0,16.4,9.4,0,St("3.1"),0,-1,"KILH");m.loft="A";var r=Dach1(m,'i',0.96,1.15,-1,0,1.6);Rauch(r,5,2.6);Ken(m,0,"hvDDh.sSs");Ken(m,1,"hvDvh");Ken(m,2,"h.vh.hsvh");Ken(m,3,".sSs.");Kragen1(m);Engawa(m,"l",1.1,0,0,false,false);Grund(m,"x5.8(K,z4.8(x11.2(I,H),x11.2(L,B)))");Stiege(m,0,0,5.8,9.4);Do(5,()=>{});if(lamps)Lampion(5,-0.7,m.ys[0]);
  }
  /// <summary>A low veranda before the rooms on the left half of the front.</summary>
  void Kragen1(Mass m){int y=m.ys[0],z0=m.z0-B(1),x0=(m.x0+m.x1)/2+B(0.4);byte w1=W,w2=Like(W);Do(5,()=>{for(int x=x0;x<m.x1;x++)for(int z=z0;z<m.z0;z++)g.Box(x,0,z,x+1,y,z+1,z<z0+V(2,1,0,0)?W2:((z+4096)/V(4,3,2,2)&1)==0?w1:w2);});}
  void Yamato()
  {
   var c=Bx(5,0,15.6,8.6,0,St("3.3"),0,-1,"LHBI");Mass k=null,l=null;c.loft="A";var r=Dach1(c,'k',1.05,1,0.02,0,0,1);Mit("TileGray",1,()=>{k=Bx(0,0.7,5,8.2,0,"2.9",0,-1,"K");l=Bx(15.6,1,19,7.8,0,"2.7",0,-1,"O");var q=Dach1(k,'k',0.5,0.8,0.7,4);Dach1(l,'k',0.45,0.7,0.6,-4);Rauch(q,2,1.8);Hisashi(c,0,c.ys[1]-B(0.35),1.3,0.38);Hisashi(c,2,c.ys[1]-B(0.35),1.2,0.38);});
   Ken(k,0,"vDh");Ken(k,1,"hvh");Ken(k,2,"hvh");Ken(c,0,"D.sSs");Ken(c,2,"h.sSs");Ken(c,1,"-");Ken(c,3,"-");Ken(l,0,"vh");Ken(l,3,".s.");Ken(l,2,"hv");Takahei(c,r);Grund(c,"z4.4(x9.6(I,H),x9.6(L,B))");Pforte(k,c,2.4);Pforte(l,c,6.2);Engawa(c,"b",1,0,0,false,false);
  }
  /// <summary>The white gable walls that rise over a thatched roof, with a coping of tiles.</summary>
  void Takahei(Mass m,Yane r){byte t=R;Mit("TileGray",1,()=>t=R);byte t2=Ma("TileBlack");Do(3,()=>{if(r.kd!=0)return;foreach(int s in new[]{1,3}){int th=V(7,4,2,1),xa=s==1?m.x0:m.x1-th;for(int z=m.z0-r.ov;z<m.z1+r.ov;z++){int h=Dh(r,(m.x0+m.x1)/2,z);if(h==None)continue;int lo=z<m.z0||z>=m.z1?h-r.th:m.Y1,up=h+V(7,4,1,1);for(int x=xa;x<xa+th;x++)g.Box(x,lo,z,x+1,up,z+1,S);g.Box(xa-V(3,2,0,0),up,z,xa+th+V(3,2,0,0),up+V(3,2,1,1),z+1,Q<2&&(z+4096)%V(6,3,1,1)<V(2,1,0,0)?t2:t);if(Q<2)g.Box(xa+th/2-V(2,1,0,0),up+V(3,2,0,0),z,xa+th/2+V(2,1,0,0),up+V(6,3,0,0),z+1,t2);}}});}
  void Honmune()
  {
   var m=Bx(0,0,16.5,15,0,St("3.4"),0,-1,"KIHL");m.loft="AB";var r=Dach1(m,'k',0.44,1.5,1.4,0,0,2);Ken(m,0,"vkDDhwwh","wwhhhhww");Ken(m,1,"hvh.hvsh","hvh.hvsh");Ken(m,3,"hsssh.vh","hssvh.vh");Ken(m,2,"hvhDhsSh","hvhhhssh");Fachgiebel(m,0,false,2.2,0.75);Fachgiebel(m,2,false,2.2,0.75);Grund(m,"x5.4(K,z5(x11(Y,H),z10(x11(I,H),x11(L,B))))");Stiege(m,0,0,5.4,15);
   Do(3,()=>{if(Q>2||r.kd!=0||r.lx)return;int cx=(r.ax+r.bx)/2,y=Dh(r,cx,r.az+1);int hh=V(26,13,6,0);for(int i=0;i<hh;i++){double u=i/(double)hh;foreach(int s in new[]{-1,1}){int at=(int)Round(s*(V(4,2,1,0)+V(18,9,4,0)*u*u)),t=Max(1,V(7,4,1,1)-(int)(u*V(4,2,0,0)));g.Box(cx+at-t/2,y+i,r.az+V(2,1,0,0),cx+at-t/2+t,y+i+1,r.az+V(5,3,1,1),W2);}if(i<hh*2/3)g.Box(cx-V(2,1,0,0),y+i,r.az+V(2,1,0,0),cx+V(2,1,1,1),y+i+1,r.az+V(5,3,1,1),W2);}});Hisashi(m,0,m.Y1-B(0.35),1,0.35,2,15);
  }
  void Samurai()
  {
   var m=Ho(0,3,19,12.4,St("3.3"),"HLKB");var v=Bx(5,0,9.4,3,0,"3.3",0,-1,"Y");var b=Ho(11.4,12.4,19,18.6,"3.2","HO");Dach1(m,'i',0.66,1.4);Dach1(v,'k',0.72,1.1,0.9,1);Dach1(b,'i',0.66,1.4,-1,-1);Ken(v,0,"gDg");Ken(v,1,"bb");Ken(v,3,"bb");Ken(m,0,".sSs.-v.h.");Ken(m,1,"hvDvh");Ken(m,3,"sSs.v");Ken(m,2,"h.....vhvh");Ken(b,1,"sSs");Ken(b,3,"vssv");Ken(b,2,".rs.");Engawa(m,"l",1.2,0,0,true);Engawa(b,"r",1.2,0,0,true);
   Do(5,()=>{int y=m.ys[0],z0=m.z0-B(1.2);byte w1=W,w2=Like(W);for(int x=X(9.4);x<m.x1;x++)for(int z=z0;z<m.z0;z++)g.Box(x,y-V(4,2,1,1),z,x+1,y,z+1,((z+4096)/V(4,3,2,2)&1)==0?w1:w2);for(int i=0;i<6;i++){int x=X(9.4)+Edge(m.x1-X(9.4),5,i)-(i==5?V(4,2,1,1):0);g.Box(x,0,z0,x+V(4,2,1,1),y-V(4,2,1,1),z0+V(4,2,1,1),W2);int up=y;while(up<y+B(5)&&g.Get(x+1,up,z0+1)==0)up++;if(up<y+B(5)&&Q<3)g.Box(x,y,z0,x+V(4,2,1,1),up,z0+V(4,2,1,1),W);}});
   Grund(m,"x4.6(z8(K,W),x9.6(z7.4(c,L),z5(c,z9(x14.2(H,H),x12.6(B,c)))))");Grund(b,"z15.4(O,H)");Pforte(m,v,7.2);Pforte(m,b,13.4);Stufen(7.2,0,0,3,Slab,0,S2);
  }
  void Nagaya()
  {
   var m=Bx(0,0,20.4,5,0,St("3.5"),0,-1,"GBLX");m.loft="A";Dach1(m,'i',0.66,1.2,-1,0,0.2);Ken(m,0,"nvn.OO.nvn","....ii....");Ken(m,2,"h.v.OO.vhD");Ken(m,1,"nvn");Ken(m,3,"nvn");byte bo=W2,bl=M;int x0=X(7.9),x1=X(12.5);Grund(m,"x7.9(x3.9(G,A),x12.5(c,x16.4(L,B)))");Stiege(m,12.5,0,20.4,5);
   Do(6,()=>{if(Q>1)return;int y=m.ys[0],h=B(2.35),t=V(3,2,1,1),wd=B(1.75);foreach(int s in new[]{0,1}){int xx=s==0?x0+V(6,3,0,0):x1-V(6,3,0,0)-t;for(int z=m.z0+m.th+1;z<m.z0+m.th+1+wd;z++)for(int yy=y;yy<y+h;yy++){int u=z-m.z0-m.th-1;bool band=(yy-y)%B(0.75)<V(3,2,1,1),nail=Q==0&&band&&u%6==3&&(yy-y)%12==1;if(g.Get(xx,yy,z)==0)g.Box(xx,yy,z,xx+t,yy+1,z+1,nail?Ma("Bronze"):band?bl:u%V(6,3,1,1)==0?W:bo);}}});
  }
  void Katsura()
  {
   var p=Ho(0,0,10,8.4,St("3.2"),"HL",1.1);var q=Ho(10,4.4,19,12.6,St("3.2"),"HO",1.1);var r=Ho(19,8.6,29,17.4,St("3.2"),"HB",1.1);foreach(var m in new[]{p,q,r})Dach1(m,'i',0.58,1.5,-1,0,0.5,1);Ken(p,0,"ssSss","w.w.w");Ken(p,1,"sSs.",".w..");Ken(p,2,".vvh.",".w.w.");Ken(p,3,"ss..","....");Ken(q,0,"sSss",".ww.");Ken(q,2,"v.hv",".w..");Ken(q,1,"..s.");Ken(q,3,"ss..");Ken(r,0,"ssSss","w.w.w");Ken(r,3,".rs.",".w..");Ken(r,2,"h.Dvh",".w.w.");Ken(r,1,"...v");foreach(var m in new[]{p,q,r})Engawa(m,m==p?"fr":m==r?"fl":"f",1.2,0,0,true);
   Deck(3,-4.6,7.4,-1.2,p.ys[0],V(4,2,1,1));foreach(double x in new[]{3.3,7.1})foreach(double z in new[]{-4.3,-1.6})Post(x,z,0,p.ys[0]-V(4,2,1,1),0.28,W2);Stufen(1.4,-1.2,0,1.6,p.ys[0],0,S2);Grund(p,"z5(x5(H,L),x5(O,c))");Grund(q,"z8.8(H,x14(c,L))");Grund(r,"z13(x24(H,H),x23(c,x26(W,B)))");if(ground==0)Do(5,()=>{});
  }
  void Kinkaku()
  {
   string st=St("3.4 3.2");byte gold=S,wh=Ma("Plaster");var m=Bx(0,0,12.4,9.4,B(0.75),Erst(st,0,1),wh,-1,"L");Unterbau(m);Mass o=m;if(a["storeys"]!=1){o=Bx(0,0,12.4,9.4,m.Y1,Erst(st,1)==""?"3.2":Erst(st,1),gold,-1,"H");}
   var t=Drauf(o,3,1.8,9.4,7.6,"3","E",1.5,gold);Saum(o,o.Y1,1.7,0.42,t);var r=Dach1(t,'h',0.62,1.7);Ken(m,0,"oooooo");Ken(m,1,".ssoo");Ken(m,3,"oss..");Ken(m,2,"..sSs.");byte w1=W,w2=W2;if(a.Text("wood")=="Auto")W=Ma("TileFire");if(a.Text("boards")=="Auto")W2=Ma("DaubYellow");if(o!=m){Ken(o,0,".sSSs.");Ken(o,1,"..sS.");Ken(o,3,".Ss..");Ken(o,2,"..ss..");{byte q1=W,q2=W2;(W,W2)=(w1,w2);Engawa(o,"fblr",1.3,0,0,false,false);Brust(o.x0-B(1.3),o.z0-B(1.3),o.x1+B(1.3),o.z1+B(1.3),o.ys[0],"fblr",rail);(W,W2)=(q1,q2);}}
   foreach(int s in new[]{0,2})Ken(t,s,"zDz");foreach(int s in new[]{1,3})Ken(t,s,"zSz");(W,W2)=(w1,w2);Engawa(t,"fblr",0.9,0,0,false,false);Brust(t.x0-B(0.9),t.z0-B(0.9),t.x1+B(0.9),t.z1+B(0.9),t.ys[0],"fblr",rail);Engawa(m,"fblr",1.2,0,0,false);Grund(m,"z3.8(c,x4.8(c,x8.6(H,L)))");Do(8,()=>Phoenix(r));
  }
  /// <summary>A golden bird on the top of a roof.</summary>
  void Phoenix(Yane r){int cx=(r.ax+r.bx)/2,cz=(r.az+r.bz)/2,y=Dh(r,cx,cz)+V(20,10,3,2);if(Q>2)return;byte au=Ma("Gold");string[]rows=Q==0?new[]{"....##.........","...####........","..#.##......#..","....##....###..","....###..###...","...########....","..########.....",".#.######......","#...####.......",".....#.#.......",".....#.#.......","....##.##......"}:Q==1?new[]{"..#.....",".##...#.","..##.##.",".#####..","..###...","..#.#..."}:new[]{"#..#",".##.",".#.."};for(int j=0;j<rows.Length;j++)for(int i=0;i<rows[j].Length;i++)if(rows[j][i]=='#'){bool wing=Q<2&&j>=rows.Length/4&&j<rows.Length*6/10;int w=wing?V(4,2,1,1):V(1,1,1,1);g.Box(cx-w+(Q==2?0:0),y+rows.Length-1-j,cz-rows[0].Length/2+i,cx+w,y+rows.Length-j,cz-rows[0].Length/2+i+1,au);}}
  void Tea()
  {
   var t=Ho(0,0,5.6,5.4,St("2.7"),"Z",0.5);var z=Ho(5.6,1.4,8.8,5.4,"2.4","K",0.5);var v=Ho(1,5.4,5,7.8,"2.4","Y",0.5);t.loft="o";z.loft=v.loft="-";Dach1(t,'i',0.9,0.95,-1,0,0.1,1);var was=(artK,R,R2,R3);if(artK==2){artK=3;R=Ma("Walnut");R2=Ma("Oak");R3=Ma("Ebony");}Dach1(z,'l',0.32,0.8,0.5);Dach1(v,'b',0.32,0.8,0.5);Hisashi(t,0,t.ys[1]-B(0.42),1,0.35);(artK,R,R2,R3)=was;Ken(t,0,"v.y");Ken(t,1,".r.");Ken(t,3,".-");Ken(t,2,"-");Ken(z,0,"v.");Ken(z,3,".vh");Ken(z,2,".v");Ken(v,2,"D.");Ken(v,1,".");Ken(v,3,"v");if(lamps)Lampion(3,8.6,v.ys[0]);Do(5,()=>{if(Q>1)return;int cx=X(0.95),z0=-B(0.5);g.Box(cx-B(0.4),0,z0-B(0.35),cx+B(0.4),V(6,3,1,1),z0+B(0.2),S2);});
  }
  void Dogo()
  {
   string st=St("4 3.2 3");var m=Bx(0,0,18,13,0,Erst(st,0,1),0,-1,"YFFJ");int n=st.Split(' ').Length;var o=Drauf(m,1.6,1.4,16.4,11.6,n>1?Erst(st,1,1):"3","R",1.45);Saum(m,m.Y1,1.4,0.48,o);Mass t=o;if(n>2){t=Drauf(o,3.6,3,14.4,10,Erst(st,2),"H",1.55);Saum(o,o.Y1,1.4,0.48,t);}var r=Dach1(t,'i',0.72,1.5);Zwerch(r,0,9,5,false,0.9);Zwerch(r,2,9,5,false,0.9);
   var s1=Bx(18,1.6,26,12,0,"4.2 3",0,-1,"YHTB");Saum(s1,Sy(s1),1.2,0.42);Dach1(s1,'i',0.66,1.4,-1,0,0.3,2);var v=Laube(5.2,-3.4,12.8,0,3.3,0.5,0,"frl",1,1);Dach1(v,'w',0.62,0.8,0.7,3);Mon1(v);
   Ken(m,0,"kq.gDDg.k","");Ken(m,1,"hvvhvh");Ken(m,2,"hvh.D.hvh");Ken(m,3,"-");Kenm(m,3,0,1.6,"h");Ken(o,0,"sSssSssSs");Ken(o,1,"sSsSs");Ken(o,2,"s.sSs.s");Ken(o,3,"sSsSs");Engawa(o,"fblr",1.1,0,0,false,false);Brust(o.x0-B(1.1),o.z0-B(1.1),o.x1+B(1.1),o.z1+B(1.1),o.ys[0],"fblr",rail);if(t!=o){Kenr(t,"sSssSs");Engawa(t,"fblr",1,0,0,false,false);Brust(t.x0-B(1),t.z0-B(1),t.x1+B(1),t.z1+B(1),t.ys[0],"fblr",rail);}Ken(s1,0,"gDDg","sSSs");Ken(s1,3,".q.q.","s.s.s");Ken(s1,2,"hvvh","s.s.");Ken(s1,1,"-","..s..");Altan(s1,0,22,5,1);
   Grund(m,"z4.6(x6(J,x12(Y,J)),x7(F,x11(c,F)))");Stiege(o,7,4.6,11,13);if(t!=o)Stiege(t,3.6,3,14.4,10);Grund(s1,"z5.6(Y,x21.8(c,L))","z5.6(H,x21.8(c,B))");if(lamps){Lampion(5.8,-2.8,0);Lampion(12.2,-2.8,0);Lampion(20,0.8,0);Lampion(24,0.8,0);}
   // the drum tower on the ridge
   byte rot=Ma("RedGlass");Do(8,()=>{int cx=(r.ax+r.bx)/2,cz=(r.az+r.bz)/2,y=Dh(r,cx,cz)-V(4,2,1,1),hw=B(1.05),h=B(2),p=V(4,2,1,1),ro=B(0.75);if(y<0)return;g.Box(cx-hw-V(5,3,1,1),y-B(0.5),cz-hw-V(5,3,1,1),cx+hw+V(5,3,1,1),y+V(5,3,1,1),cz+hw+V(5,3,1,1),W);for(int s=0;s<4;s++){var w=Face(g,cx-hw,cz-hw,cx+hw,cz+hw,s);w.Box(0,y,0,2*hw,y+h,V(2,1,1,1),rot);if(Q<3)for(int x=0;x<2*hw;x++)for(int yy=y;yy<y+h;yy++)if(x<p||x>=2*hw-p||yy-y<p||yy-y>=h-p||Q<2&&((x-p)%V(8,4,2,2)==0||(yy-y)%V(8,4,2,2)==0))w.Set(x,yy,0,W2);}int e0=hw+ro;for(int x=-e0;x<e0;x++)for(int z=-e0;z<e0;z++){int e=Min(Min(x+e0,e0-1-x),Min(z+e0,e0-1-z)),tt=y+h+(int)Round(0.5*e*(0.7+0.5*e/e0)-0.5*ro*(0.7+0.5*ro/e0));g.Box(cx+x,tt-V(1,1,0,0),cz+z,cx+x+1,tt+V(3,2,1,1),cz+z+1,Q<2&&e%4==3?r.c3:r.c);}int yt=y+h+(int)Round(0.5*e0*1.2-0.5*ro*(0.7+0.5*ro/e0));if(Q>2)return;byte ws=Ma("Plaster");string[]rows=Q==0?new[]{"..##........",".###........","#.##........","..##........","..##...##...","..#######...","...########.","....#######.",".....####...","......#.....","......#.....","......#.....",".....##....."}:new[]{".#....","##....",".#.##.",".####.","..##..","..#..."};if(Q<2)for(int j=0;j<rows.Length;j++)for(int i=0;i<rows[j].Length;i++)if(rows[j][i]=='#')g.Box(cx-1,yt+rows.Length-j,cz-rows[0].Length/2+i,cx+1,yt+rows.Length-j+1,cz-rows[0].Length/2+i+1,ws);});
  }
  /// <summary>Wood carving under a waved gable: a beam with a cloud over it.</summary>
  void Mon1(Mass v)=>Do(5,()=>{if(Q>2)return;int cx=(v.x0+v.x1)/2,y=v.Y1,z=v.z0;byte au=Ma("Gold");g.Box(cx-B(1.1),y,z+V(2,1,0,0),cx+B(1.1),y+V(5,3,1,1),z+V(5,3,1,1),W2);if(Q>1)return;int r=V(9,5,0,0);for(int x=-r;x<r;x++)for(int yy=0;yy<r;yy++)if(Sq(x+0.5)+Sq(yy*1.5)<r*r)g.Box(cx+x,y+V(5,3,0,0)+yy,z+V(2,1,0,0),cx+x+1,y+V(6,4,0,0)+yy,z+V(4,2,0,0),(x+40)%3==0?au:W);});
  void Sento()
  {
   var m=Bx(0,2.6,17,10,0,St("4.6"),0,-1,"JYJ");var h=Bx(0.6,10,16.4,19.4,0,"4.6",0,-1,"FF");var v=Laube(5,-1,12,2.6,3.4,0.5,0,"frl",1,1);m.loft="A";h.loft="v";Dach1(m,'i',0.76,1.6,-1,0,0.4,1);Dach1(v,'w',0.62,0.9,0.8,3);Mon1(v);Mit(artK==0?"TileGray":"OldCopper",1,()=>{var q=Dach1(h,'k',0.4,0.7,0.5,0,0,1);Rauch(q,4.6,5);Rauch(q,12.4,5);});
   Ken(m,0,"hv.DDDD.vh");Ken(m,1,"vhvh");Ken(m,3,"vhvh");Ken(m,2,"-");Ken(h,1,"h.v.h");Ken(h,3,"h.v.h");Ken(h,2,"h..hh..h");foreach(int s in new[]{1,3})Fachgiebel(h,s);Grund(m,"z5.4(x6(J,x11(Y,J)),x8.5(J,J))");Grund(h,"x8.5(F,F)");Pforte(m,h,4.4);Durch(m,h,12.6);allein=h;Wand2=true;
   Do(5,()=>{double cx=X(15)+0.5,cz=X(21);int top=B(13.5*ky);g.Box(X(13.6),0,h.z1,X(16.4),B(2.6),X(22.4),S2);g.Box(X(13.6)-V(3,2,1,0),B(2.6),h.z1,X(16.4)+V(3,2,1,0),B(2.6)+V(4,2,1,1),X(22.4)+V(3,2,1,0),R);byte bl=Ma("Suevite");for(int y=B(2.6);y<top;y+=V(8,4,2,1))Drum(g,cx,cz,y,Min(top,y+V(8,4,2,1)),Vd(9,4.6,2,1)*(1.1-0.25*y/top),0,0,bl);Drum(g,cx,cz,top,top+V(4,2,1,1),Vd(9,4.6,2,1),0,0,M);most=Max(most,top);});if(lamps){Lampion(5.6,-0.5,0);Lampion(11.4,-0.5,0);}
  }
  /// <summary>Set for the public bath: a painted mountain on the wall over the water.</summary>
  bool Wand2;
  void Ginzan()
  {
   var m=Bx(0,0,15.6,9.6,0,St("3.9 3 3 3"),0,-1,"YRHH");var r=Dach1(m,'i',0.62,1.2,-1,0,0.2,1);for(int i=1;i<m.N;i++){Hisashi(m,0,m.ys[i]-B(0.5),1.25,0.3);Engawa(m,"f",1,0,i,false,false);Brust(m.x0,m.z0-B(1),m.x1,m.z0,m.ys[i],"frl",rail);}Ken(m,0,".gGDDg.k","gGg.gGg.","gGggGggG");Ken(m,1,"h.w.h","..w..");Ken(m,3,"h.w.h","..w..");Ken(m,2,"hwh.D.wh",".w.w.w.w");Hisashi(m,0,B(3.1*ky),1.7,0.35,4.6,11);
   Grund(m,"z5.6(x5(R,x10.6(Y,L)),x7(c,x11.4(K,F)))","z5.6(r5.2(H),c)","z5.6(r5(H),x12(c,W))");int hoch0=m.Y1;Do(8,()=>{int cx=(r.ax+r.bx)/2,cz=(r.az+r.bz)/2,y=Dh(r,cx,cz)-V(6,3,1,1),hw=B(1.5),h=B(1.9),p=V(4,2,1,1),ro=B(0.8);if(y<0)return;g.Box(cx-hw,y-B(0.8),cz-hw,cx+hw,y,cz+hw,W2);for(int s=0;s<4;s++){var w=Face(g,cx-hw,cz-hw,cx+hw,cz+hw,s);for(int x=0;x<2*hw;x++)for(int yy=y;yy<y+h;yy++){bool po=x<p||x>=2*hw-p||yy>=y+h-p||Abs(x-hw)<V(2,1,1,0);w.Set(x,yy,0,po?W:yy<y+B(0.6)?W2:G);}}for(int x=-hw-ro;x<hw+ro;x++)for(int z=-hw-ro;z<hw+ro;z++){int e=Min(Min(x+hw+ro,hw+ro-1-x),Min(z+hw+ro,hw+ro-1-z)),tt=y+h+(int)Round(0.42*e*(0.7+0.5*e/(hw+ro))-0.42*ro*(0.7+0.5*ro/(hw+ro)));g.Box(cx+x,tt-V(1,1,0,0),cz+z,cx+x+1,tt+V(3,2,1,1),cz+z+1,Q<2&&(x+400)%V(9,5,3,3)==0?r.c2:r.c);}int yt=y+h+(int)Round(0.42*(hw+ro)*1.2-0.42*ro*(0.7+0.5*ro/(hw+ro)));if(Q<3){g.Box(cx-V(4,2,1,1),yt,cz-V(4,2,1,1),cx+V(4,2,1,1),yt+V(6,3,1,1),cz+V(4,2,1,1),r.c2);g.Box(cx-1,yt,cz-1,cx+1,yt+V(20,10,3,2),cz+1,M);}});if(lamps){Lampion(4.6,-0.7,0);Lampion(11,-0.7,0);}
  }
  void Ochaya()
  {
   double wd=7.8+(no>0?new[]{0,-1,1.2}[(no+seed)%3]:0);var m=Bx(0,0,wd,13.4,0,St("3.2 2.9"),0,-1,"YMHB");Dach1(m,'k',0.56,1,0.12,0,0,1);Hisashi(m,0,m.ys[1]-B(0.4),1.2,0.4);Hisashi(m,2,m.ys[1]-B(0.4),1.1,0.4);Ken(m,0,no%2==0?"kkDk":"qDqk","sSSs");Ken(m,1,"......");Ken(m,3,"......");Ken(m,2,"sSDh",".sS.");if(m.N>1)for(int i=1;i<m.N;i++){Altan(m,0,wd/2,wd-0.5,i,0.9,askRail>0?0:3);Sudare(m,i);}
   Grund(m,"x2.4(z4(Y,z9.4(c,K)),z4.6(R,z9(M,H)))","x2.4(c,z4.8(H,z9(M,H)))");if(lamps)for(int i=0;i<3;i++)Lampion(1.4+i*(wd-2.8)/2,-0.7,m.ys[0],i==1?Ma("PaintRed"):(byte)0,0.32);Lot(0,wd);
  }
  /// <summary>Blinds of reed that hang before the upper windows.</summary>
  void Sudare(Mass m,int lev)=>Do(5,()=>{if(Q>2)return;var w=Of(m,0);int n=m.Long(0),k=Max(2,(int)Round(n/(1.95*U))),y1=m.ys[lev]+B(2)+V(3,2,0,0);byte ree=Ma("TileTan"),r2=Ma("Hay");for(int i=0;i<k;i++){if(Hash01(i,lev,seed+60)<0.25)continue;int a0=Edge(n,k,i)+V(4,2,1,1),b0=Edge(n,k,i+1)-V(4,2,1,1),h=B(0.75+0.3*Hash01(i,lev,61));for(int y=y1-h;y<y1;y++)w.Box(a0,y,-V(3,2,1,1),b0,y+1,-V(1,1,0,0),(y&1)==0?ree:r2);if(Q==0)w.Box(a0,y1-h-1,-4,b0,y1-h,-1,C);w.Box(a0,y1-1,-V(3,2,1,1),b0,y1,0,W2);}});
  void Izakaya()
  {
   var m=Bx(0,0,8.6,8,0,St("4.3"),0,-1,"P");m.loft="BA";Dach1(m,'k',0.62,1.1,0.8,0,0,1);Hisashi(m,0,m.ys[0]+B(2.95*ky),1.35,0.4);Ken(m,0,"kNNk",".ww.");Ken(m,1,"h.v.","....");Ken(m,3,"hv.h",".w..");Ken(m,2,"h.Dv","....");Fachgiebel(m,1,false,2,0.6);Fachgiebel(m,3,false,2,0.6);Stiege(m,0,4,8.6,8);if(lamps)for(int i=0;i<5;i++)Lampion(0.8+i*1.75,-0.8,m.ys[0],Ma("PaintRed"),0.34);
   string words=sign==""?"SAKE":sign;Schild(m,0,4.3,m.ys[1]-B(0.55),words,5,B(0.75),true);Do(7,()=>{if(Q>1)return;var w=g.At(X(7.9),0,-V(2,1,0,0)-B(0.1),0);});
  }
  void Funaya()
  {
   var m=Bx(0,0,5.8,11.4,0,St("3.2 2.7"),0,-1,"ALB");Dach1(m,'k',0.58,0.8,0.8,0,0,2);Ken(m,0,"BooB","bwSw");Ken(m,1,"BBvBBB","bvbbvb");Ken(m,3,"BvBBBB","bbvbvb");Ken(m,2,"BDB","bvb");Fachgiebel(m,0,true);Fachgiebel(m,2,true);Altan(m,0,2.2,2.6,1);for(int i=1;i<m.N;i++)Hisashi(m,0,m.ys[i]-B(0.35),0.8,0.4);Grund(m,"z8.4(c,A)","z5(H,z8.4(L,c))");int y=m.ys[0];
   Do(5,()=>{byte wa=Wa;for(int x=m.x0+m.th;x<m.x1-m.th;x++)for(int z=m.z0;z<X(6);z++){double u=(z-m.z0)/(double)(X(6)-m.z0);if(g.Get(x,y-1,z)!=0||z<m.z0)g.Set(x,Max(0,y-1),z,u<0.72?wa:S2);}});
   Do(6,()=>{if(Q>2)return;int cx=(m.x0+m.x1)/2,z0=m.z0+B(0.7),len=B(4.4),hw=B(0.72),h=B(0.6),t=V(2,1,1,1);for(int i=0;i<len;i++){double u=i/(double)len,wd=hw*(u<0.35?Sqrt(1-Sq(1-u/0.35))*0.98+0.02:1-0.12*(u-0.35));int rise=(int)(u<0.3?B(0.5)*Sq(1-u/0.3):0),w0=Max(1,(int)Round(wd));for(int x=-w0;x<w0;x++){bool rand=x<-w0+t||x>=w0-t||i>len-1-t;g.Box(cx+x,y+rise,z0+i,cx+x+1,y+rise+(rand?h:t),z0+i+1,rand&&(Q>0||true)?W:W2);}if(Q<2&&(i==len*4/10||i==len*7/10))g.Box(cx-w0+1,y+h-V(4,2,0,0),z0+i,cx+w0-1,y+h-V(2,1,0,0),z0+i+V(4,2,0,0),W2);}});
  }
  void Dojo()
  {
   var m=Ho(0,0,14,10.4,St("4.2"),"D");var b=Ho(14,2,18,9,"3.2","YW");m.loft="o";b.loft="-";Dach1(m,'i',0.76,1.5,-1,0,0.3,1);Dach1(b,'k',0.5,0.9,0.7,-4);var v=Laube(4.4,-2.8,9.6,0,3.2,0.45,0,"frl",1,1);Dach1(v,'w',0.6,0.8,0.6,3);Mon1(v);Ken(m,0,"vv.DD.vv");Ken(m,2,"vhvhvhvh");Ken(m,1,"vSSSv");Ken(m,3,"-");Ken(b,0,"Dv");Ken(b,3,"hvvh");Ken(b,2,"vh");Engawa(m,"r",1.3,0,0,true);Grund(b,"z5.6(Y,W)");if(lamps){Lampion(4.9,-2.3,0);Lampion(9.1,-2.3,0);}
  }
  void Noh()
  {
   int y0=Max(1,B(0.95));var s=Laube(0,0,6.6,6.6,3.7,0.45,y0,"fblr",1,1);Dach1(s,'i',0.78,1.5,-1,0,0,2);var h=Bx(-1.6,6.6,6.6,9.4,y0,"3.4",0,-1,"-");Unterbau(h,0);var k=Bx(17,5.4,22,11,y0,St("3.3"),0,-1,"M");Unterbau(k,0);Dach1(k,'i',0.66,1.1);Dach1(h,'k',0.4,0.6,0.4,0,0,1);Ken(h,0,"oooo");Ken(h,1,".");Ken(h,3,"o");Ken(h,2,"BBBB");Ken(k,0,".w.");Ken(k,1,".N.");Ken(k,3,"wDw");Ken(k,2,"h.h");
   Deck(-1.8,0,6.6,6.6,y0,V(5,3,1,1),true);Deck(6.6,7,17,9,y0,V(5,3,1,1),true);var br=Laube(6.6,6.8,17,9.2,2.7,0.25,y0,"fblr",4,1);Dach1(br,'k',0.4,0.7,0.01,0,0,1);Rail1(X(-1.8),0,X(-1.8)+1,X(6.6),y0,"-");Brust(X(6.6),X(6.9),X(17),X(9.1),y0,"fb",rail);Brust(X(-1.8),0,0,X(6.6),y0,"rf",rail);Do(5,()=>{int t=V(5,3,1,1);for(double x=-1.7;x<17;x+=1.65)foreach(double z in x<6.6?new[]{0.1,3.2,6.3}:new[]{7.2,8.8})g.Box(X(x),0,X(z),X(x)+t,y0-V(5,3,1,1),X(z)+t,W2);});
   // the old pine painted on the back wall
   Do(8,()=>{if(Q>2)return;int z=h.z1-h.th-1,x0=h.x0+h.th+V(2,1,0,0),x1=h.x1-V(4,2,1,1),y1=y0+B(2.9);byte bg=Ma("Larch"),st0=Ma("Walnut"),gr=Ma("PaintGreen"),g2=Ma("DaubGreen");for(int x=x0;x<x1;x++)for(int y=y0+V(2,1,0,0);y<y1;y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,bg);int cx=(x0+x1)/2;for(int y=y0+V(2,1,0,0);y<y1-B(0.4);y++){double u=(y-y0)/(double)(y1-y0);int c=cx+(int)Round(Sin(u*5)*B(0.35)),t=Max(1,(int)Round(V(5,3,1,1)*(1.1-u)));g.Box(c-t/2,y,z,c-t/2+t,y+1,z+1,st0);}foreach(var(dx,dy,r)in new[]{(-1.3,1.35,0.7),(1.35,1.6,0.75),(-0.6,2.05,0.6),(0.7,2.4,0.65),(-1.8,1.9,0.45),(0.1,2.55,0.5)})for(int x=-B(r);x<B(r);x++)for(int y=0;y<B(r*0.42);y++)if(Sq((x+0.5)/(r*U))+Sq((y+0.5)/(r*U*0.42))<1&&cx+B(dx)+x>=x0&&cx+B(dx)+x<x1&&y0+B(dy)+y<y1)g.Set(cx+B(dx)+x,y0+B(dy)+y,z,Hash01(x,y,7)<0.3?g2:gr);});
   Do(7,()=>{if(Q>1)return;var w=Of(k,1);int c=(k.z1-k.z0)/2;byte[]cs={Ma("PaintGreen"),Ma("PaintYellow"),Ma("PaintRed"),Ma("Plaster"),Ma("Purpleheart")};});Stufen(3.3,0,0,1.2,y0,0,W2,false);
  }
  void Sake()
  {
   string st=St("4.2 3");Mass f=null;for(int i=0;i<3;i++){var m=Bx(i*7.4,i==1?0:1.2,i*7.4+7.4,18,0,st,0,-1,i==1?"YXX":i==0?"XA":"VXA");if(i==1)f=m;Dach1(m,'k',0.62,0.35,0.8,0,0,2);Ken(m,0,i==1?"bDDb":"bvvb",".ii.");Ken(m,2,i==1?"bDb":"b.vb",".ii.");if(i==0)Ken(m,1,"bvbbvbbvb",".i.i.i.i.");if(i==2)Ken(m,3,"bvbbvbbvb",".i.i.i.i.");Giebel1(m,0);Giebel1(m,2);}
   Hisashi(f,0,B(3.1*ky),1.3,0.4);Grund(f,"z4.6(Y,z11(X,x11(c,K)))");Do(5,()=>{int cx=X(18.5),cz=X(20.4),hw=B(0.85),top=B(14*ky);byte br=Ma("RedBrick");for(int y=0;y<top;y++){int w0=Max(1,hw-(int)(hw*0.32*y/top));g.Box(cx-w0,y,cz-w0,cx+w0,y+1,cz+w0,y%V(12,6,3,9)==0?Ma("BrownBrick"):br);}for(int i=0;i<2;i++)g.Box(cx-hw*3/4-(1-i),top-B(0.7)+i*B(0.5),cz-hw*3/4-(1-i),cx+hw*3/4+(1-i),top-B(0.5)+i*B(0.5),cz+hw*3/4+(1-i),br);g.Box(cx-hw/3,top-V(2,1,1,1),cz-hw/3,cx+hw/3,top,cz+hw/3,0);most=Max(most,top);});
   Do(7,()=>{if(Q>2)return;int cx=X(11.1),cz=-B(0.65),r=V(8,4,1,1),y=B(2.75);byte br=Ma("DaubBrown"),gr=Ma("DaubGreen");for(int x=-r;x<r;x++)for(int yy=-r;yy<r;yy++)for(int z=-r;z<r;z++)if(Sq(x+0.5)+Sq(yy+0.5)+Sq(z+0.5)<r*r)g.Set(cx+x,y+yy,cz+z,Hash01(x,yy,z)<0.4?gr:br);int up=y+r;while(up<y+B(3)&&g.Get(cx,up,cz)==0)g.Set(cx,up++,cz,W2);});
  }
  void Giyofu()
  {
   var m=Bx(0,0,17,9.8,0,St("3.9 3.6"),0,-1,"OOOO");var r=Dach1(m,'y',0.56,0.8);int f0=fach;fach=0;Ken(m,0,"fffDfff","fffSfff");Ken(m,1,"ffff");Ken(m,3,"ffff");Ken(m,2,"fffDfff","fffffff");fach=f0;Ecken(m,V(9,5,2,1),V(1,1,0,0),S2,true);foreach(int lv in new[]{1})if(m.N>lv)Belt(m,m.ys[lev0(m,lv)],V(5,3,1,1),V(3,2,1,0),S2);var v=Laube(6,-2.8,11,0,3.6,0.42,0,"frl",1,1);byte gr=Ma("PaintTeal");Do(3,()=>{for(int x=v.x0;x<v.x1;x++)for(int z=v.z0;z<0;z++)g.Box(x,v.Y1-V(4,2,1,1),z,x+1,v.Y1,z+1,W);});if(m.N>1){var v2=Laube(6,-2.8,11,0,3,0.36,m.ys[1],"frl",1,1);Dach1(v2,'w',0.62,0.6,0.5,3);Mon1(v2);Brust(v.x0,v.z0,v.x1,0,m.ys[1],"frl",rail);Do(4,()=>{for(int x=v.x0;x<v.x1;x++)for(int z=v.z0;z<0;z++)g.Box(x,m.ys[1]-V(4,2,1,1),z,x+1,m.ys[1],z+1,W);});}else Dach1(v,'w',0.62,0.6,0.5,3);
   Grund(m,"z4(x6.2(O,x10.8(Y,O)),z6(c,x6.2(O,x10.8(c,O))))","z4(x6.2(O,x10.8(M,O)),z6(c,x6.2(O,x10.8(c,O))))");
   Do(8,()=>{double cx=(r.ax+r.bx)/2.0,cz=(r.az+r.bz)/2.0;int y=Dh(r,(int)cx,(int)cz)-V(4,2,1,1),h=B(2.4);double rr=B(1.5);if(y<0)return;Drum(g,cx,cz,y-B(0.9),y+V(6,3,1,1),rr+V(4,2,1,1),0,8,S2);Drum(g,cx,cz,y+V(6,3,1,1),y+h,rr,V(4,2,1,1),8,S);for(int s=0;s<4;s++){var w=g.At((int)cx,0,(int)cz,s);int hw=B(0.36),z=-(int)Ceiling(rr)-1;for(int yy=y+B(0.6);yy<y+B(1.9);yy++){int q=yy-y-B(1.5),ww=q>0?(int)Round(hw*Sqrt(Max(0,1-Sq(q/(double)B(0.42))))):hw;for(int x=-ww;x<ww;x++)for(int d=0;d<V(8,4,2,2);d++)if(w.Get(x,yy,z+d)!=0){w.Set(x,yy,z+d,Q<2&&Abs(x)==0?W2:pick0(s));break;}}}Drum(g,cx,cz,y+h,y+h+V(4,2,1,1),rr+V(7,4,1,1),0,8,S2);int rh=B(1.5);for(int i=0;i<rh;i++)Drum(g,cx,cz,y+h+V(4,2,1,1)+i,y+h+V(5,3,2,2)+i,Max(0.7,(rr+V(5,3,1,0))*Pow(1-i/(double)rh,0.8)),0,8,i%V(5,3,9,9)==0?r.c3:r.c);g.Box((int)cx-1,y+h+rh,(int)cz-1,(int)cx+1,y+h+rh+V(16,8,3,2),(int)cz+1,Ma("Gold"));});
  }
  byte pick0(int s)=>new[]{Ma("RedGlass"),Ma("BlueGlass"),Ma("GreenGlass"),Ma("YellowGlass")}[s];
  static int lev0(Mass m,int l)=>Min(l,m.N);
  void Okinawa()
  {
   var m=Bx(0,0,14.4,9.6,0,St("3.1"),0,-1,"HLKB");m.loft="A";var r=Dach1(m,'y',0.6,2,-1);r.c2=a["tiles"]==0&&a.Text("cover")=="Auto"?Ma("Chalk"):r.c2;Ken(m,0,"sSsSsSB");Ken(m,1,"sSsBB");Ken(m,3,"BvBBB");Ken(m,2,"BvBDBvB");Engawa(m,"fr",1,0,0,false,false);Do(5,()=>{int o=B(1.6),t=V(5,3,1,1),y=0;void Pf(int x,int z){int up=y+B(1);while(up<y+B(5)&&g.Get(x,up,z)==0)up++;if(up>=y+B(5))return;int rr=V(3,2,0,0);for(int yy=0;yy<up;yy++){int wob=Q==0?(int)Round(Sin(yy*0.31+x)*0.8):0;g.Box(x-rr+wob,yy,z-rr,x+Max(1,rr)+wob,yy+1,z+Max(1,rr),yy<V(5,3,1,1)?S2:W2);}}int k=7;for(int i=0;i<=k;i++)Pf(m.x0-o+Edge(m.x1-m.x0+o,k,i),m.z0-o);for(int i=1;i<6;i++)Pf(m.x0-o,m.z0-o+Edge(m.z1-m.z0+o,5,i));});
   Grund(m,"x9.6(z5(x5(H,L),x5(B,B)),K)");Stiege(m,9.6,0,14.4,9.6);Do(8,()=>{if(Q>1)return;int cx=m.x0+(m.x1-m.x0)/2,z=r.az+B(2.6),y=Dh(r,cx,z);byte re=Ma("TileOrange"),d=Ma("Basalt");int u=V(2,1,0,0);void Bk(int x0,int y0,int z0,int x1,int y1,int z1,byte c)=>g.Box(cx+x0*u,y+y0*u,z+z0*u,cx+x1*u,y+y1*u,z+z1*u,c);Bk(-2,0,-1,2,3,3,re);Bk(-2,0,-2,-1,2,-1,re);Bk(1,0,-2,2,2,-1,re);Bk(-3,2,-3,3,7,0,re);Bk(-2,3,-4,2,6,-3,re);Bk(-1,3,-5,1,4,-4,d);Bk(-2,5,-5,-1,6,-4,d);Bk(1,5,-5,2,6,-4,d);Bk(-1,2,3,1,6,4,re);});
  }
  void Mill()
  {
   var m=Bx(0,0,6.8,6,0,St("3"),0,-1,"V");m.loft="A";Dach1(m,'i',0.95,0.95,-1,0,0.1,1);Ken(m,0,"hDh");Ken(m,1,"BhB");Ken(m,3,"hvh");Ken(m,2,"hvh");int cy=B(1.7),cz=(m.z0+m.z1)/2;double r=Vd(36,18,9,4.4);Do(1,()=>{g.Box(m.x0-V(3,2,1,0),0,m.z0,m.x0,B(1),m.z1,S2);});
   Do(5,()=>{var p=g.At(m.x0-B(0.35),0,cz,1);int th=V(11,6,3,2),n=16;for(int a0=(int)-r-1;a0<=r;a0++)for(int b0=(int)-r-1;b0<=r;b0++){double u=a0+0.5,v=b0+0.5,d=Sqrt(u*u+v*v);if(d>r)continue;double an=(Atan2(v,u)+PI)/(2*PI)*n,f=an-Floor(an),arc=f*2*PI*d/n,f2=(an*0.5)-Floor(an*0.5),arc2=f2*4*PI*d/n;bool ring=d>r-V(4,2,1,1)||d>r*0.66&&d<r*0.66+V(2,1,1,1),spoke=arc2<V(3,2,1,1),bucket=d>r*0.72&&arc<V(2,1,1,1);if(cy+b0<0)continue;if(ring||spoke){p.Box(a0,cy+b0,-th,a0+1,cy+b0+1,-th+V(2,1,1,1),W2);p.Box(a0,cy+b0,-V(2,1,1,1),a0+1,cy+b0+1,0,W2);}if(bucket)p.Box(a0,cy+b0,-th,a0+1,cy+b0+1,0,W);}g.Box(m.x0-B(0.35)-th-V(3,2,1,1),cy-V(3,2,1,1),cz-V(3,2,1,1),m.x0+m.th,cy+V(3,2,1,1),cz+V(3,2,1,1),W);int xf=m.x0-B(0.35)-th,yt=cy+(int)r+V(3,2,1,1),z1=m.z1+B(2.6);for(int z=cz-V(4,2,1,1);z<z1;z++){int y=yt+(z-cz)/V(24,24,24,24);g.Box(xf,y,z,xf+th,y+1,z+1,W);foreach(int e in new[]{xf,xf+th-1})g.Box(e,y,z,e+1,y+V(5,3,2,1),z+1,W2);if(Q<3)g.Box(xf+1,y+1,z,xf+th-1,y+V(3,2,1,1),z+1,Wa);}foreach(int z in new[]{cz+(int)r+V(6,3,1,1),z1-V(6,3,1,1)})foreach(int e in new[]{xf-V(3,2,1,0),xf+th})g.Box(e,0,z,e+V(3,2,1,1),yt+V(4,2,1,1),z+V(3,2,1,1),W2);for(int b0=0;b0<yt-V(4,2,1,1)&&Q<3;b0++)if(b0%V(9,5,3,2)<0)g.Set(xf,b0,cz,Wa);most=Max(most,yt+B(1));});Lot(-1.8,7.8);
  }
  void Chaya()
  {
   var m=Bx(0,2.4,8.4,7,0,St("2.9"),0,-1,"KL");m.loft="-";Dach1(m,'k',0.44,1,0.8,0,0,1);var v=Laube(0,0,8.4,2.4,2.6,0.26,0,"frl",3,1);Dach1(v,'f',0.24,0.8,0.6);Ken(m,0,"hooh");Ken(m,1,"hv");Ken(m,3,"vh");Ken(m,2,"hDvh");Grund(m,"x4.6(K,L)");byte rot=C;Do(6,()=>{foreach(double x in new[]{1.9,6.5}){int cx=X(x),hw=B(0.95),z0=X(0.55),d=B(0.75),h=V(7,4,2,1);g.Box(cx-hw,h-V(2,1,1,1),z0,cx+hw,h,z0+d,rot);if(Q<3)foreach(int e in new[]{cx-hw+1,cx+hw-1-V(2,1,1,1)})foreach(int f in new[]{z0+1,z0+d-1-V(2,1,1,1)})g.Box(e,0,f,e+V(2,1,1,1),h-V(2,1,1,1),f+V(2,1,1,1),W2);if(Q==0){g.Box(cx-3,h,z0+4,cx,h+2,z0+7,Ma("DaubGreen"));g.Box(cx+4,h,z0+4,cx+9,h+1,z0+9,W2);foreach(int i in new[]{4,6,8})g.Set(cx+i,h+1,z0+6,i==4?Ma("DaubPink"):i==6?Ma("Plaster"):Ma("PaintGreen"));}}});
   Do(7,()=>{if(Q>2)return;int x=X(8.4)+B(0.5),z=-B(0.4),h=B(2.7),n=V(8,4,2,1);g.Box(x,0,z,x+V(2,1,1,1),h,z+V(2,1,1,1),W2);g.Box(x,h-V(2,1,1,1),z,x+n+V(2,1,1,1),h,z+1,W2);for(int y=B(0.55);y<h-V(2,1,1,1);y++)for(int i=0;i<n;i++){bool s0=Q==0&&i>1&&i<6&&(y/3)%3!=0&&Hash01(i/2,y/3,12)<0.55;g.Set(x+V(2,1,1,1)+i,y,z,s0?C2:C);}});if(lamps)Lampion(4.2,0.2,0,Ma("PaintRed"),0.34);Lot(-0.8,9.8);
  }
  void Chise()
  {
   fach=a["beams"]==1?1:0;var m=Bx(0,0,9.4,7,0,St("2.9"),0,-1,"I");var v=Bx(-2.8,1.7,0,5.3,0,"2.75",0,-1,"A");m.loft="o";v.loft="o";Dach1(m,'y',1.02,0.7,-1,0,0,1);Dach1(v,'k',0.9,0.5,0.4,4);Ken(m,0,".ww.");Ken(m,3,".w.");Ken(m,2,"....");Ken(m,1,"-");Ken(v,0,"N");Ken(v,1,"..");Pforte(m,v,3.5);byte h1=Ma("Hay"),h2=Ma("TileTan"),h3=Ma("TanBrick");if(a["wall"]==0)Do(5,()=>{foreach(var q in new[]{m,v})for(int s=0;s<4;s++){var w=Of(q,s);int n=q.Long(s),st=B(0.62);for(int x=-V(3,1,0,0);x<n+V(3,1,0,0);x++)for(int y=0;y<q.Y1;y++){if(w.Get(Clamp(x,0,n-1),y,0)!=S)continue;int k=y%st,o=Q<2?V(3,1,0,0)-k*V(3,1,0,0)/st:0;byte c=k<V(2,1,1,1)?h3:Hash01(x/V(2,1,1,1),y/st,s)<0.35?h2:h1;for(int z=-o;z<1;z++)if(z==0?x>=0&&x<n:w.Get(x,y,z)==0)w.Set(x,y,z,c);}}});Lot(-3.4,10.2);
  }
  // ---- round the house, when it is asked for ----
  void Steinlampe(double x,double z)=>Ding(x,z,0,0.4,0.4,1.8,p=>{int r=V(6,3,1,1);byte s=Ma("Granite"),s2=Ma("Suevite");if(Q>1){p.Box(0,0,0,1,V(0,0,3,1),1,s);p.Box(-1,V(0,0,3,1),-1,2,V(0,0,4,2),2,s2);p.Set(0,V(0,0,4,2),0,s);return;}Drum(p,0,0,0,V(3,2,0,0),r,0,6,s2);Drum(p,0,0,V(3,2,0,0),V(13,7,0,0),Vd(2.6,1.4,0,0),0,0,s);Drum(p,0,0,V(13,7,0,0),V(15,8,0,0),r-0.6,0,6,s2);p.Box(-V(4,2,0,0),V(15,8,0,0),-V(4,2,0,0),V(4,2,0,0),V(21,11,0,0),V(4,2,0,0),s);foreach(int e in new[]{0,1}){p.Box(-V(2,1,0,0),V(16,8,0,0),e==0?-V(4,2,0,0):V(3,1,0,0),V(2,1,0,0),V(20,10,0,0),e==0?-V(3,1,0,0):V(4,2,0,0),Lt);p.Box(e==0?-V(4,2,0,0):V(3,1,0,0),V(16,8,0,0),-V(2,1,0,0),e==0?-V(3,1,0,0):V(4,2,0,0),V(20,10,0,0),V(2,1,0,0),Lt);}for(int i=0;i<V(5,3,0,0);i++)Drum(p,0,0,V(21,11,0,0)+i,V(22,12,0,0)+i,(r+2)*Pow(1-i/Vd(5.4,3.3,1,1),0.7),0,6,s2);Drum(p,0,0,V(26,14,0,0),V(29,16,0,0),Vd(1.6,1,0,0),0,0,s);});
  void Garten1()
  {
   var m=all[0];double x0=1e9,x1=-1e9,z0=1e9,z1=-1e9;foreach(var o in all){x0=Min(x0,o.x0);x1=Max(x1,o.x1);z0=Min(z0,o.z0);z1=Max(z1,o.z1);}foreach(var r in yane){z0=Min(z0,r.az);x0=Min(x0,r.ax);x1=Max(x1,r.bx);z1=Max(z1,r.bz);}double k=kx*U;x0/=k;x1/=k;z0/=k;z1/=k;double tx=kind switch{0=>16.75,1=>11.5,5=>11.6,6=>4.5,7=>11,10=>7.2,13=>6.2,15=>9,16=>8.5,17=>8,21=>7,24=>8.5,_=>(m.x0+m.x1)/2.0/k},f=z0-0.6;
   if(ground==1){for(int i=0;i<8;i++){double z=f-i*0.95,x=tx+0.35*Sin(i*1.4);int cx=X(x),cz=X(z),r=V(7,4,2,1),h=V(3,2,1,1);Do(7,()=>{if(g.Get(cx,1,cz)==0)Drum(g,cx,cz,0,h,r,0,0,S2);});}Steinlampe(tx+2,f-2);Steinlampe(tx-2,f-5);}
   if(ground==2){double a0=Max(x0+1,tx-7.5),a1=Min(x1-1,tx+7.5),b0=f-8,b1=f-0.4;int ax=X(a0),bx=X(a1),az=X(b0),bz=X(b1),cx=X(tx);Do(7,()=>{for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){double u=(x-(ax+bx)/2.0)/((bx-ax)/2.0),v=(z-(az+bz)/2.0)/((bz-az)/2.0),q=Pow(Abs(u),2.6)+Pow(Abs(v),2.6)+0.25*(Wave(x/(2.0*U),z/(2.0*U),40)-0.5);if(q>1)continue;bool rand=q>0.84;if(g.Get(x,0,z)!=0)continue;if(rand)g.Box(x,0,z,x+1,V(4,2,1,1)+(int)(Wave(x/(0.5*U),z/(0.5*U),41)*V(4,2,1,0)),z+1,Hash01(x/V(5,3,1,1),z/V(5,3,1,1),42)<0.5?S2:P2);else g.Set(x,0,z,Wa);}
     // an arched bridge
     int len=bz-az,hw=B(0.95),t=V(4,2,1,1);byte ro=Ma("PaintRed");double rise=B(1.35);int H(int z){double u=(z-az+0.5)/len*2-1;return V(5,3,1,1)+(int)Round(rise*(1-u*u));}for(int z=az-B(0.4);z<bz+B(0.4);z++){int h=z<az||z>=bz?V(5,3,1,1):H(z);for(int x=cx-hw;x<cx+hw;x++){bool edge=x<cx-hw+V(3,2,1,1)||x>=cx+hw-V(3,2,1,1);g.Box(x,Max(0,h-t-V(2,1,0,0)),z,x+1,h,z+1,edge?ro:((z+4096)/V(4,3,2,2)&1)==0?W:Like(W));}foreach(int x in new[]{cx-hw,cx+hw-V(2,1,1,1)}){g.Box(x,h+V(13,7,3,1),z,x+V(2,1,1,1),h+V(15,8,4,2),z+1,ro);if(Q<2)g.Box(x,h+V(6,3,0,0),z,x+V(2,1,1,1),h+V(8,4,0,0),z+1,ro);if((z-az+400)%B(1.3)<V(3,2,1,1)){g.Box(x,h,z,x+V(2,1,1,1),h+V(18,9,4,2),z+1,ro);if(Q<2)g.Box(x,h+V(18,9,0,0),z,x+V(2,1,1,1),h+V(20,10,0,0),z+1,Ma("Bronze"));}}}});Steinlampe(tx+3,f-9.2);Steinlampe(tx-3,f-9.2);}
   if(ground==3)
   {
    double g0=2.6,a0=x0-g0,a1=x1+g0,b0=f-4,b1=z1+1.6;int ax=X(a0),bx=X(a1),az=X(b0),bz=X(b1),cx=X(tx),hw=B(1.5),th=B(0.5),h=B(1.9),o=V(7,4,1,1);byte pl=Ma("Plaster"),li=Ma("DaubTan");Do(7,()=>{for(int s=0;s<4;s++){var w=Face(g,ax,az,bx,bz,s);int n=s%2==0?bx-ax:bz-az;for(int x=0;x<n;x++){w.Where(x,0,out int gx,out _);if(s==0&&Abs(gx-shift-cx)<hw+B(0.35))continue;w.Box(x,0,0,x+1,B(0.45),th,S2);w.Box(x,B(0.45),0,x+1,h,th,pl);if(Q<3)for(int i=0;i<3;i++)w.Box(x,B(0.85)+i*B(0.3),0,x+1,B(0.85)+i*B(0.3)+V(2,1,1,1),1,li);for(int z=-o;z<th+o;z++){int e=Min(z+o,th+o-1-z),y=h+(int)(e*0.55);w.Box(x,y-V(2,1,0,0),z,x+1,y+V(3,2,1,1),z+1,Q<2&&x%V(8,4,1,1)<V(4,2,0,0)?R2:R);}}}});
    var gt=Laube(tx-1.85/kx,b0-0.5/kx,tx+1.85/kx,b0+1/kx,2.75/ky,0.42,0,"fblr",1,1);int was=roofK;roofK=0;Dach1(gt,'k',0.62,0.9,0.7,0,0,1);roofK=was;Do(7,()=>{if(Q>1)return;foreach(int s in new[]{0,1}){int xx=s==0?cx-hw:cx+hw-V(3,2,0,0);for(int z=0;z<B(1.35);z++)for(int y=V(2,1,0,0);y<B(2.2);y++)g.Box(xx,y,az+th+z,xx+V(3,2,0,0),y+1,az+th+z+1,y%B(0.7)<V(3,2,0,0)?M:z%V(6,3,1,1)==0?W:W2);}});for(int i=0;i<5;i++){int cz=X(b0+1.6+i*0.95),r0=V(7,4,2,1);int px=cx;Do(7,()=>{if(g.Get(px,1,cz)==0)Drum(g,px,cz,0,V(3,2,1,1),r0,0,0,S2);});}
   }
  }
  // ---- houses put together from boxes. X: blocks of the plan (they follow the size), B: blocks that stay as they are ----
  readonly Args a;Pen g;readonly Pen home;readonly int Q,U,sh,seed,kind;readonly bool flip;
  byte S,S2,S3,T,F,G,R,R2,W,W2,M,P,P2,C,C2,L,Fl,Wa,Lt;double kx=1,ky=1;int skin,pane,rail=1,rim,shade,lit,tiles;bool inside,doorsOpen;
  int V(int f,int h,int q,int m)=>Q==0?f:Q==1?h:Q==2?q:m;
  double Vd(double f,double h,double q,double m)=>Q==0?f:Q==1?h:Q==2?q:m;
  int B(double b)=>(int)Round(b*U);
  int X(double b)=>(int)Round(b*kx*U);
  static readonly string[]Kin0={"Granite GraniteBricks GraniteAged GraniteCobble","Andesite AndesiteBricks AndesiteCobble","Chalk ChalkBricks ChalkCobble","Limestone LimeBricks LimeCobble LimeAged","Mudbrick LimeCobble Rammed","MudDark ClayCobble","Rammed LimeCobble LimeAged","Sandstone SandBricks SandCobble","Claystone ClayBricks ClayCobble Conglomerate","Basalt BasaltBricks BasaltCobble","Shale ShaleBricks Slate","Phyllite PhylliteBricks PhylliteCobble","Bauxite BauxiteBricks","RedBrick OrangeBrick BrownBrick","OrangeBrick RedBrick","TanBrick BrownBrick","BrownBrick TanBrick","CreamBrick Travertine","BlackBrick Clinker","Clinker BlackBrick","Larch Birch","Birch Larch","Oak Walnut","Pine Oak","Acacia Redwood","Walnut Ebony","Ebony Aged","Redwood Acacia","Purpleheart Acacia","Cypress Birch","Aged Ebony","Suevite GraniteCobble Granite","Plaster Chalk","DaubLight DaubTan","DaubTan DaubLight","DaubYellow DaubTan","DaubPink DaubOrange","DaubOrange DaubPink","DaubGreen Peridotite","DaubAsh Suevite","DaubBrown MudDark","WhiteMarble Chalk","Travertine CreamBrick","GreenMarble ChalkCobble","RedMarble Travertine","Steel Andesite","Iron OldCopper","Lead Shale","Copper OldCopper","TileCopper OldCopper","Slate Shale","Hay TileTan","Kimberlite KimberRaw"};
  static string Kin(string id,int k){foreach(var f in Kin0){var q=f.Split(' ');if(q[0]==id)return q[1+k%(q.Length-1)];}foreach(var f in Kin0){var q=f.Split(' ');int i=Array.IndexOf(q,id);if(i>=0)return q[(i+1+k%(q.Length-1))%q.Length];}return id;}
  readonly Dictionary<byte,string>names=new Dictionary<byte,string>();
  byte Ma(string id){byte b=Mat(home,id);names[b]=id;return b;}
  byte Like(byte b,int k=0)=>names.TryGetValue(b,out string n)?Ma(Kin(n,k)):b;
  double Wave(double x,double z,int s0){double gx=Floor(x),gz=Floor(z),fx=x-gx,fz=z-gz;fx=fx*fx*(3-2*fx);fz=fz*fz*(3-2*fz);double A(int i,int j)=>Hash01((int)gx+i,(int)gz+j,s0+seed*7);return(A(0,0)*(1-fx)+A(1,0)*fx)*(1-fz)+(A(0,1)*(1-fx)+A(1,1)*fx)*fz;}
  readonly List<(int phase,Action act)>todo=new List<(int,Action)>();
  void Do(int phase,Action act)
  {
   var c=(S,S2,S3,T,F,G,R,R2,W,W2,M);var d=(P,P2,C,C2,L,Fl);var e=(skin,pane,rail,rim,shade,lit,tiles,doorsOpen);
   todo.Add((phase,()=>{(S,S2,S3,T,F,G,R,R2,W,W2,M)=c;(P,P2,C,C2,L,Fl)=d;(skin,pane,rail,rim,shade,lit,tiles,doorsOpen)=e;act();}));
  }
  void DoAll(){for(int p=0;p<10;p++){if(p==3)Kehlen();for(int i=0;i<todo.Count;i++)if(todo[i].phase==p){var q=todo[i].act;q();}}}
  // ---- boxes ----
  sealed class Mass{public int wand=-1,x0,z0,x1,z1,th,skin,low,no;public int[]ys;public byte wall,wall2;public string use="",loft;public(int x0,int z0,int x1,int z1)?hole;public(int x0,int z0,int[,]lo,int[,]hi)?feld;public Mass hint,vorn,aus;public bool eins,ridgeX;public bool Auf=>loft=="o"||loft=="v";public bool hollow=true,flat=true,bare;public Func<int,int,int>roof;public int N=>ys.Length-1;public int Y0=>ys[0];public int Y1=>ys[ys.Length-1];public int Long(int s)=>s%2==0?x1-x0:z1-z0;public bool In(int x,int z)=>x>=x0+th&&z>=z0+th&&x<x1-th&&z<z1-th;}
  readonly List<Mass>all=new List<Mass>();
  bool bare0;int Slab=>V(4,2,1,1);int Wall0=>V(8,4,2,1);
  string St(string usual,string id="storeys"){int n=a[id];if(n==0)return usual;var q=usual.Split(' ');var l=new List<string>();for(int i=0;i<n;i++)l.Add(q[Min(i,q.Length-1)]);return string.Join(" ",l);}
  Mass Bx(double x0,double z0,double x1,double z1,int y,string st,byte wall=0,int sk=-1,string use="",int th=0)
  {
   var q=st.Split(' ');var m=new Mass{x0=X(x0),z0=X(z0),x1=X(x1),z1=X(z1),low=y,th=th>0?th:Wall0,wall=wall>0?wall:S,skin=sk<0?skin:sk,use=use,no=all.Count,bare=bare0,ys=new int[q.Length+1]};m.wall2=m.wall==S2?S:S2;if(m.x1-m.x0<2*m.th+1)m.x1=m.x0+2*m.th+1;if(m.z1-m.z0<2*m.th+1)m.z1=m.z0+2*m.th+1;m.ys[0]=y+(y==0?Slab:0);for(int i=0;i<q.Length;i++)m.ys[i+1]=(i==0?y:m.ys[i])+Max(B(2.2),(int)Round(Num(q[i])*ky*U));all.Add(m);
   Do(1,()=>{g.Box(m.x0,m.low,m.z0,m.x1,m.Y1,m.z1,0);Shell(g,m.x0,m.z0,m.x1,m.z1,m.low,m.Y1,m.th,m.wall);for(int i=0;i<=m.N;i++)if(i==0||i==m.N||!m.bare)g.Box(m.x0+(i==m.N?0:m.th),m.ys[i]-Slab,m.z0+(i==m.N?0:m.th),m.x1-(i==m.N?0:m.th),m.ys[i],m.z1-(i==m.N?0:m.th),i==m.N?m.wall:Fl);});Do(3,()=>{for(int s=0;s<4;s++)Haut(Of(m,s),m.Long(s),m.low,m,s);});return m;
  }
  static double Num(string s)=>double.Parse(s,System.Globalization.CultureInfo.InvariantCulture);
  Pen Of(Mass m,int s)=>Face(g,m.x0,m.z0,m.x1,m.z1,s);
  void Haut(Pen w,int n,int y0,Mass m,int s)
  {
   int y1=m.Y1;byte c=m.wall,c2=Like(c),c3=Like(c,1);if(m.roof!=null)y1+=B(12);bool Is(int x,int y)=>w.Get(x,y,0)==c;void Row(int y,int h,int z,byte b){for(int x=0;x<n;x++){int e=x;while(e<n&&Is(e,y))e++;if(e>x){w.Box(x,y,0,e,y+h,z,b);x=e;}}}
   int top=y0;while(top<y1){bool any=false;for(int x=0;x<n&&!any;x+=V(4,2,1,1))any=w.Get(x,top,0)!=0;if(!any&&w.Get(n/2,top,0)==0)break;top++;}y1=top;
   switch(m.skin)
   {
    case 1:{int p=V(5,3,2,2);for(int y=y0+p;y<y1;y+=p)Row(y,1,1,Q<2?(byte)0:c2);break;}
    case 2:{int p=V(9,5,3,2);if(Q==3)break;for(int y=y0;y<y1;y++)for(int i=0;i*p<n;i++){int x=Min(n-1,i*p);if(!Is(x,y))continue;if(Q<2)w.Box(x,y,-1,Min(n,x+V(2,1,1,1)),y+1,0,c);else w.Set(x,y,0,c2);}break;}
    case 3:{int p=V(4,2,1,1);for(int x=0;x<n;x++){double q=Hash01(x/p,s*7+m.no,3);for(int y=y0;y<y1;y++)if(Is(x,y)){if(Q==0&&x%p==0)w.Set(x,y,0,0);else if(q<0.36)w.Set(x,y,0,c2);}}break;}
    case 4:Spots(w,n,y0,y1,c,V(8,4,2,1),V(4,2,1,1),0.22,c2,c3);break;
    case 5:{int p=B(3),cnt=Max(1,(int)Round(n/(double)p));byte b=Q==0?(byte)0:c2;for(int i=1;i<cnt;i++){int x=Edge(n,cnt,i);for(int y=y0;y<y1;y++)if(Is(x,y))w.Set(x,y,0,b);}foreach(int y in m.ys)if(y>y0&&y<y1)Row(y-1,1,1,b);Spots(w,n,y0,y1,c,B(1.5),B(1),0.1,c2,c2);break;}
    case 6:Spots(w,n,y0,y1,c,V(8,4,2,1),V(8,4,1,1),0.42,c2,c3);break;
    case 7:
     {int ch=V(8,4,2,1),l=V(16,8,4,2);if(Q>1){Spots(w,n,y0,y1,c,l/2,1,0.3,c2,c3);break;}for(int y=y0;y<y1;y++){int r=(y-y0)/ch;if((y-y0)%ch==0&&y>y0){Row(y,1,1,0);continue;}for(int x=(r&1)*l/2;x<n;x+=l)if(x>0&&Is(x,y))w.Set(x,y,0,0);}break;}
    case 8:
     {int p=V(8,4,2,1);for(int y=y0;y<y1;y++){int k=(y-y0)%p,r=(y-y0)/p;if(Q==3){if((r&1)==1)Row(y,1,1,c2);continue;}if(Q==2){if(k==0)Row(y,1,1,c2);}else if(k==0||k==p-1)Row(y,1,k==0?2:1,0);else if(Q==0&&k==p/2)Row(y,1,1,c2);if(Q<3&&(r+s)%2==0&&y<m.Y1&&k>0&&k<p-V(1,1,0,0))foreach(int e in new[]{0,n}){int o=V(6,3,1,1);w.Where(e==0?-1:n,1,out int gx,out int gz);if(Inside(m,gx-shift,gz,y)||w.Get(e==0?0:n-1,y,2<m.th?2:0)==0)continue;w.Box(e==0?-o:n,y,1,e==0?0:n+o,y+1,V(7,3,2,1),Q<2&&k==1?c2:c);}}break;}
    case 10:{int p=V(5,3,2,2),l=V(5,3,2,2);for(int y=y0;y<y1;y++){int r=(y-y0)/p,k=(y-y0)%p;if(Q<2&&k==0){Row(y,1,1,0);continue;}for(int x=0;x<n;x++)if(Is(x,y)){int i=(x+(r&1)*l/2)/l;if(Q==0&&(x+(r&1)*l/2)%l==0)w.Set(x,y,0,0);else if(Hash01(i,r,5+s)<0.24)w.Set(x,y,0,c2);else if(Q>1&&k==0&&(i&1)==0)w.Set(x,y,0,c2);}}break;}
    case 11:{for(int x=0;x<n;x++){bool deep=Q==0?x%4<2:x%2==0;if(!deep||Q==3)continue;for(int y=y0;y<y1;y++)if(Is(x,y))w.Set(x,y,0,Q<2?(byte)0:c2);}break;}
    case 12:
     {int st=V(1,1,1,1);for(int x=0;x<n;x+=st)for(int y=y0;y<y1;y+=st)if(Is(x,y)){double u=(x+s*700+m.no*90)/(double)U,v=(y-y0)/(double)U,q=Wave(u/1.9,v/1.4,21)*0.62+Wave(u/0.55,v/0.5,22)*0.24+Hash01(x+s*999,y,23)*0.1+Max(0,0.34-v*0.3);if(q>0.74)w.Set(x,y,0,m.wall2);else if(q>0.655)w.Set(x,y,0,c2);}break;}
    case 13:foreach(int l0 in m.ys)if(l0>m.low+B(1))for(int i=0;i<3;i++){int y=l0-B(0.55)-i*V(5,3,1,1);if(Q<3||i==0)for(int x=0;x<n;x++)if(Is(x,y))w.Box(x,y,-V(1,1,0,0),x+1,y+V(2,1,1,1),1,T);}break;
    case 14:{int st=V(4,2,1,1);for(int x=0;x<n;x+=st)for(int y=y0;y<y1;y+=st){double u=(x+s*700)/(double)U,v=(y-y0)/(double)U,q=Wave(u/2.6,v/1.6,24)*0.7+Hash01(x/st,y/st,25+s)*0.3+Max(0,0.2-v*0.2);if(q>0.68)for(int i=0;i<st;i++)for(int j=0;j<st;j++)if(Is(x+i,y+j))w.Set(x+i,y+j,0,q>0.84?c3:c2);}break;}
    case 15:{int p=V(3,2,2,2);for(int y=y0;y<y1;y++){if(Q<2&&(y-y0)%(p*4)==0){Row(y,1,1,c2);continue;}if(Q==0&&(y-y0)%24==12)for(int x=12;x<n-4;x+=24)for(int i=0;i<2;i++)if(Is(x+i,y))w.Box(x+i,y,0,x+i+1,y+2,1,0);if(Q>0&&(y-y0)%V(24,12,6,4)==V(12,6,3,2))for(int x=V(12,6,3,2);x<n-1;x+=V(24,12,6,4))if(Is(x,y))w.Set(x,y,0,c3);}break;}
    case 16:{int h=Min(y1,m.low+B(1.2));for(int x=0;x<n;x++)for(int y=y0;y<h;y++)if(Is(x,y))w.Set(x,y,0,m.wall2);Spots(w,n,y0,h,m.wall2,V(8,4,2,1),V(8,4,1,1),0.4,Like(m.wall2),Like(m.wall2,1));if(Q<3)for(int x=0;x<n;x++)if(w.Get(x,h-1,0)!=0)w.Box(x,h,-V(2,1,0,0),x+1,h+V(2,1,1,1),1,T);break;}
    case 17:{int p=V(16,8,4,2);for(int y=y0;y<y1;y++)if(((y-y0)/p&1)==1)Row(y,1,1,m.wall2);break;}
   }
  }
  void Spots(Pen w,int n,int y0,int y1,byte c,int sw,int h,double part,byte c2,byte c3){sw=Max(1,sw);h=Max(1,h);for(int j=0;y0+j*h<y1;j++)for(int i=-1;i*sw<n;i++){w.Where(0,0,out int wx,out int wz);double q=Hash01(i+wx,j,wz*3+11);if(q>part)continue;byte b=q<part/2?c2:c3;int x0=i*sw+(j&1)*sw/2;for(int x=Max(0,x0);x<Min(n,x0+sw);x++)for(int y=y0+j*h;y<Min(y1,y0+j*h+h);y++)if(w.Get(x,y,0)==c)w.Set(x,y,0,b);}}
  static int Edge(int n,int k,int i)=>2*i>k?n-Edge(n,k,k-i):2*i==k?n/2:(int)Round(i*n/(double)k);
  void Belt(Mass m,int y,int h,int o,byte c)=>Do(5,()=>{if(o>0)for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=-o;x<n+o;x++)if(w.Get(Clamp(x,0,n-1),y-1,0)!=0)for(int z=-o;z<0;z++)if(w.Get(x,y-h,z)==0)w.Box(x,y-h,z,x+1,y,z+1,c);}else for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=y-h;yy<y;yy++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,c);}});
  void Ecken(Mass m,int wide,int o,byte c,bool quoins=false)=>Do(5,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),th=V(8,4,1,1);for(int y=m.low;y<m.Y1;y++){int k=quoins&&((y-m.low)/th&1)==1?Max(1,wide*6/10):wide;foreach(int e in new[]{0,1})for(int x=e==0?-o:n-k;x<(e==0?k:n+o);x++){byte b=w.Get(Clamp(x,0,n-1),y,0);if(b==G||b==0)continue;w.Box(x,y,-o,x+1,y+1,1,c);}}}});
  // ---- roofs as fields of heights: the walls grow up to them ----
  bool Inside(Mass but,int x,int z,int y){foreach(var o in all)if(o!=but&&o.hollow&&o.In(x,z)&&y>o.low&&y<o.Y1)return true;return false;}
  static int Feld(Mass m,int x,int z,bool top){if(m.feld==null)return int.MinValue;var(x0,z0,lo,hi)=m.feld.Value;x-=x0;z-=z0;return x<0||z<0||x>=lo.GetLength(0)||z>=lo.GetLength(1)?int.MinValue:(top?hi:lo)[x,z];}
  void Kehlen()
  {
   const int No=int.MinValue;if(Q>1)return;var neu=new List<Mass>();void Neu(Mass m){if(!neu.Contains(m))neu.Add(m);}
   foreach(var o in all)if(o.eins)foreach(var p in new[]{o.hint,o.vorn})
     {
      if(p==null||p.feld==null||o.feld==null)continue;bool back=p==o.hint;int t=o.th,f0=o.feld.Value.z0,z0=back?o.z1-t:f0,z1=back?f0+o.feld.Value.lo.GetLength(1):o.z0+t;if(Feld(o,(o.x0+o.x1)/2,back?p.z0:p.z1-1,false)<Max(o.Y1,p.Y1)+B(1.6)){o.eins=false;continue;}
      for(int x=o.x0;x<o.x1;x++)for(int z=z0;z<z1;z++){int a=Feld(o,x,z,false),y=z>=p.z0&&z<p.z1?p.Y1:o.Y1;if(a==No)continue;if(x>=o.x0+t&&x<o.x1-t){if(a>y)g.Box(x,y,z,x+1,a,z+1,0);}else if(z>=p.z0&&z<p.z1){int h=Feld(p,x,z,true);if(h!=No&&h<a)g.Box(x,h,z,x+1,a,z+1,o.wall);}}Neu(o);Neu(p);
     }
   foreach(var m in all)if(m.hollow&&m.feld!=null)foreach(var o in all)if(o!=m&&o.feld!=null){var(fx,fz,lo,_)=o.feld.Value;for(int x=Max(m.x0+m.th,fx);x<Min(m.x1-m.th,fx+lo.GetLength(0));x++)for(int z=Max(m.z0+m.th,fz);z<Min(m.z1-m.th,fz+lo.GetLength(1));z++){int a=lo[x-fx,z-fz],b=Feld(m,x,z,false);if(a==No||b==No||a>=b||b<=m.Y1)continue;g.Box(x,Max(a,m.Y1),z,x+1,b,z+1,0);Neu(m);}}
   foreach(var m in neu)if(m.Auf||m.hole!=null)Offen(m);
  }
  int Hoehe(Mass m,int x,int z){int h=m.roof(x,z);m=m.aus??m;foreach(var o in all)if(o.eins&&(o.hint==m||o.vorn==m))h=Max(h,Feld(o,x,z,false));return h;}
  static(int x0,int z0,int x1,int z1)Luft(Mass m)=>m.hole??(m.Auf?(m.x0+m.th,m.z0+m.th,m.x1-m.th,m.z1-m.th):(0,0,0,0));
  void Offen(Mass m)
  {
   var(x0,z0,x1,z1)=Luft(m);int y=m.Y1,b=V(4,2,1,1),y0=Max(y-V(5,3,1,1),m.ys[m.N-1]+V(34,17,0,0));g.Box(x0,y-Slab,z0,x1,y,z1,0);if(m.loft=="v")return;y=y0+V(5,3,1,1);bool ax=m.ridgeX?x1-x0>B(3):x1-x0>(z1-z0)*3/2&&m.roof((m.x0+m.x1)/2,m.z0+1)<m.roof((m.x0+m.x1)/2,(m.z0+m.z1)/2);int n=ax?x1-x0:z1-z0,d=ax?z1-z0:x1-x0,k=Max(1,(int)Round(n/(2.6*U)));k+=k%2;if(d<B(1.5))return;
   void Bk(int p,int yy,int q,int l,byte c){for(int i=0;i<b;i++)for(int j=0;j<l;j++){int xx=ax?x0+p+i:x0+q+j,zz=ax?z0+q+j:z0+p+i;if(g.Get(xx,yy,zz)==0&&yy<m.roof(xx,zz))g.Set(xx,yy,zz,c);}}
   for(int i=m.hole==null?1:0;i<k+(m.hole==null?0:1);i++){int p=Clamp(Edge(n,k,i)-b/2,0,n-b);for(int yy=y0;yy<y;yy++)Bk(p,yy,0,d,W2);int px=ax?x0+p:(x0+x1)/2,pz=ax?(z0+z1)/2:z0+p,top=m.roof(px,pz);if(top<y+B(1.2))continue;bool heu=m.hole!=null&&(m.loft==null||m.loft=="o"),rand=heu&&d<(ax?m.z1-m.z0:m.x1-m.x0)-2*m.th-B(1);if(heu&&!rand&&d<B(8))continue;for(int yy=y;yy<top;yy++)if(rand){Bk(p,yy,-b,b,W2);Bk(p,yy,d,b,W2);}else Bk(p,yy,d/2-b/2,b,W2);if(heu)continue;int s=Min(d/3,top-y-V(6,3,1,1));for(int j=0;j<s;j++)foreach(int e in new[]{d/2-b/2-1-j,d/2-b/2+b+j})for(int v=0;v<b;v++)Bk(p,y+j+v,e,1,W2);}
  }
  int roofK,pitchK=100,eaveK=100,askRail;
  void Deck(double x0,double z0,double x1,double z1,int y,int th,bool alongX=true,int phase=5){int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1),p=V(4,3,2,2);byte w1=W,w2=Like(W);Do(phase,()=>{for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){int k=alongX?z:x;for(int yy=Max(0,y-th);yy<y;yy++)if(g.Get(x,yy,z)==0)g.Set(x,yy,z,((k+4096)/p&1)==0?w1:w2);}});}
  void Rail(double x0,double z0,double x1,double z1,int y,string sides,int kd=0)=>Rail1(X(x0),X(z0),X(x1),X(z1),y,sides,kd);
  void Rail1(int ax,int az,int bx,int bz,int y,string sides,int kd=0){if(sides[0]=='?'){if(askRail==0)return;sides=sides.Substring(1);}if(askRail>0)kd=askRail;else if(kd==0)kd=rail;Do(5,()=>{foreach(char c in sides){if(c=='-')continue;int s=c=='f'?0:c=='r'?1:c=='b'?2:3;Gel(Face(g,ax,az,bx,bz,s),s%2==0?bx-ax:bz-az,y,kd);}});}
  void Gel(Pen w,int n,int y,int kd)
  {
   int t=V(2,1,1,1),h=V(16,8,4,2),m=Max(1,(int)Round(n/(1.6*U)));byte c=kd==5||kd>6?W2:M;bool Gate(int x){w.Where(x,0,out int gx,out int gz);gx-=shift;foreach(var q in gates)if(q.y==y+w.Level&&gx>=q.x0&&gx<=q.x1&&gz>=q.z0&&gz<=q.z1)return true;return false;}bool Free(int x)=>w.Get(x,y,0)==0&&w.Get(x,y+h-1,0)==0&&(w.Get(x,y-1,0)!=0||w.Get(x,y-1,V(3,2,1,1))!=0);bool Post(int x){for(int i=0;i<=m;i++){int p=Clamp(Edge(n,m,i)-t/2,0,n-t);if(x>=p&&x<p+t)return true;}return false;}
   for(int x=0;x<n;x++)
   {
    if(!Free(x)||Gate(x))continue;bool post=Post(x)||x>=t&&Gate(x-t)||x+t<n&&Gate(x+t);switch(kd)
    {
     case 2:w.Box(x,y+V(1,1,0,0),0,x+1,y+h-t,1,G);w.Box(x,y+h-t,0,x+1,y+h,t,M);if(post)w.Box(x,y,0,x+1,y+h,t,M);break;
     case 3:{int tt=V(4,2,1,1);w.Box(x,y,0,x+1,y+h-V(2,1,1,0),tt,S);w.Box(x,y+h-V(2,1,1,1),-V(1,1,0,0),x+1,y+h,tt+V(1,1,0,0),T);break;}
     case 4:if(post)w.Box(x,y,0,x+1,y+h,t,c);w.Box(x,y+h-V(2,1,1,1),0,x+1,y+h,t,c);if(Q<3)for(int yy=y+V(3,2,1,0);yy<y+h-2;yy+=V(4,2,2,2))w.Box(x,yy,0,x+1,yy+1,1,c);break;
     case 6:{int p=V(6,4,2,2),k=x%p;w.Box(x,y,0,x+1,y+V(2,1,0,0),V(4,2,1,1),T);w.Box(x,y+h-V(3,2,1,1),0,x+1,y+h,V(4,2,1,1),T);if(post||k<p/2){int bh=h-V(5,3,1,1);for(int i=0;i<bh;i++){bool fat=Q==0&&!post&&(i<1||i>2&&i<7);if(Q==0&&!post&&k==0&&!fat)continue;w.Box(x,y+V(2,1,0,0)+i,0,x+1,y+V(3,2,1,1)+i,post?V(4,2,1,1):V(3,1,1,1),T);}}break;}
     case 5:{if(post)w.Box(x,y,0,x+1,y+h,t,c);w.Box(x,y+h-V(2,1,1,1),0,x+1,y+h,t,c);if(Q>2)break;w.Box(x,y+V(2,1,0,0),0,x+1,y+V(4,2,1,1),t,c);double one=n/(double)m,u=(x+0.5)%one/one;int bh=h-V(6,3,2,1),y0=y+V(4,2,1,1);foreach(double v in new[]{u,1-u})w.Box(x,y0+(int)(v*(bh-1)),0,x+1,y0+(int)(v*(bh-1))+V(2,1,1,1),1,c);break;}
     case 7:{int p=V(4,2,2,2);if(x%p<p-1||Q>1&&x%p==0)w.Box(x,y+V(1,1,0,0),0,x+1,y+h-V(1,1,0,0),1,W);w.Box(x,y+h-V(2,1,1,1),0,x+1,y+h,t,c);if(post)w.Box(x,y,0,x+1,y+h,t,c);break;}
     case 9:if(post)w.Box(x,y,0,x+1,y+h,t,c);w.Box(x,y+h-t,0,x+1,y+h,t,c);w.Box(x,y+h/2,0,x+1,y+h/2+1,1,c);break;
     case 8:{double one=n/(double)m,u=(x+0.5)%one/one;int sag=(int)Round(V(4,2,1,0)*4*u*(1-u));if(post)w.Box(x,y,0,x+1,y+h,t,c);w.Box(x,y+h-V(3,2,1,1)-sag,0,x+1,y+h-V(1,1,0,0)-sag,1,W);break;}
     default:{w.Box(x,y+h-V(2,1,1,1),0,x+1,y+h,t,c);if(Q<2)w.Box(x,y+V(2,1,0,0),0,x+1,y+V(3,2,0,0),t,c);if(post)w.Box(x,y,0,x+1,y+h,t,c);else if(x%V(4,3,2,3)==0)w.Box(x,y,0,x+1,y+h,1,c);break;}
    }
   }
  }
  void Post(double x,double z,int y0,int y1,double wide,byte c,bool round=false,int phase=5){int cx=X(x),cz=X(z);Do(phase,()=>Post1(cx,cz,y0,y1,wide,c,round));}
  void Post1(int cx,int cz,int y0,int y1,double wide,byte c,bool round){int n=Max(1,B(wide));if(round&&n>2){Drum(g,cx,cz,y0,y1,n/2.0,0,0,c);return;}int a0=cx-n/2,b0=cz-n/2;g.Box(a0,y0,b0,a0+n,y1,b0+n,c);}
  readonly List<(int x0,int x1,int z0,int z1,int y)>gates=new List<(int,int,int,int,int)>();
  void Tor1(Pen w,int a0,int a1,int y){w.Where(a0,-1,out int xa,out int za);w.Where(a1-1,V(5,3,2,2),out int xb,out int zb);gates.Add((Min(xa,xb)-shift,Max(xa,xb)-shift,Min(za,zb),Max(za,zb),y+w.Level));}
  void Stufen(double x,double z,int dir,double wide,int y1,int y0,byte c,bool solid=true,int kd=0){int cx=X(x),cz=X(z);{int n=Max(1,B(wide));Tor1(g.At(cx,0,cz,dir),-n/2,-n/2+n,y1);}Do(5,()=>{var w=g.At(cx,0,cz,dir);int n=Max(1,B(wide)),rise=V(8,4,2,1),run=V(8,4,2,1),m=(int)Ceiling((y1-y0)/(double)rise),a0=-n/2;double one=(y1-y0)/(double)Max(1,m);int Hy(int i)=>y1-(int)Round(i*one);for(int i=1;i<m;i++){int y=Hy(i),z1=-i*run;w.Box(a0,solid?y0:Max(y0,y-2*rise),z1,a0+n,y,z1+run,c);}if(kd>0&&m>2)foreach(int e in new[]{a0,a0+n-V(2,1,1,1)})for(int d=0;d<(m-1)*run;d++){int y=Hy(d/run+1),h=V(16,8,4,2),t=V(2,1,1,1),yy=y1-(int)((d+1)*one/run)+h-(int)(one/2);w.Box(e,yy-t,-d-1,e+t,yy+1,-d,M);h=yy-y;if(d%V(12,6,4,3)<t)w.Box(e,y,-d-1,e+t,y+h,-d,M);}});}
  int Hoch(int x,int z){int y=most;while(y>0&&g.Get(x,y-1,z)==0)y--;return y;}
  int most=1;
  // ---- inside: stairs, partitions, furniture; only at the scales where one sees it ----
  readonly List<(int x,int z,int y)>ways=new List<(int,int,int)>();
  void Way(Pen w,int x,int y){foreach(int z in new[]{-B(0.6),B(0.4),B(1.2)}){w.Where(x,z,out int wx,out int wz);ways.Add((wx,wz,w.Level+y));}}
  bool Frei(Pen w,int x0,int x1,int z0,int z1,int y,int h,bool back=false)
  {
   int st=V(4,2,1,1),s2=V(2,1,1,1);for(int x=x0;x<x1+s2;x+=s2)for(int z=z0;z<z1+s2;z+=s2){int xx=Min(x,x1-1),zz=Min(z,z1-1);if(w.Get(xx,y-1,zz)==0)return false;for(int i=1;i<h;i+=st)if(w.Get(xx,y+i,zz)!=0)return false;}
   w.Where((x0+x1)/2,(z0+z1)/2,out int cx,out int cz);int far=Max(x1-x0,z1-z0)/2+B(0.7);foreach(var(x,z,yy)in ways)if(Abs(yy-y-w.Level)<B(1.5)&&Abs(x-cx)<far&&Abs(z-cz)<far){w.Where(x0,z0,out int ax,out int az);w.Where(x1-1,z1-1,out int bx,out int bz);int e=B(0.6);if(x>Min(ax,bx)-e&&x<Max(ax,bx)+e&&z>Min(az,bz)-e&&z<Max(az,bz)+e)return false;}
   foreach(var l in new[]{steps,leitern})foreach(var q in l)if(Abs(q.y-y-w.Level)<B(1.5)){w.Where(x0,z0,out int ax,out int az);w.Where(x1-1,z1-1,out int bx,out int bz);if(Max(ax,bx)>=q.x0&&Min(ax,bx)<=q.x1&&Max(az,bz)>=q.z0&&Min(az,bz)<=q.z1)return false;}
   if(back)for(int x=x0;x<x1+st;x+=st)for(int i=B(1.1);i<h;i+=st){byte b=w.Get(Min(x,x1-1),y+i,z0-1);if(b==0||b==G||b==Lt||b==F&&G!=0)return false;}return true;
  }
  bool Stell(Pen w,int c,int y,string id,int h,bool check=true,int turnSeed=0)
  {
   string line=null;foreach(var s in Stock)if(s.StartsWith(id+"|"))line=s;var f=line.Split('|');var size=f[1].Split(' ');double k=U/16.0;int n=(int)Ceiling(int.Parse(size[0])*k),d=(int)Ceiling(int.Parse(size[1])*k),tall=Min(h,(int)Ceiling(int.Parse(size[2])*k));if(check&&!Frei(w,c-n/2,c-n/2+n,0,d,y,tall,!offenK))return false;
   foreach(var p in f[2].Split(';')){var q=p.Split(' ');int I(int i)=>int.Parse(q[i]);int x0=c+(int)Floor(I(0)*k),x1=Max(x0+1,c+(int)Round(I(3)*k)),y0=(int)Floor(I(1)*k),y1=Min(h,Max(y0+1,(int)Round(I(4)*k))),z0=(int)Floor(I(2)*k),z1=Max(z0+1,(int)Round(I(5)*k));if(y1<=y0)continue;char m=q[6][0];if(m=='N'){int st=V(3,2,1,1);for(int x=x0;x<x1;x++)for(int yy=y0;yy<y1;yy++)if((x-x0)%st==0||(y1-1-yy)%st==0)w.Set(x,y+yy,z0,Ma("PaintGreen"));continue;}if(m=='B'||m=='X'){int st=m=='B'?V(2,1,1,1):V(5,3,1,1);for(int x=x0;x<x1;x+=st){double r=Hash01(x+y0*7,y+turnSeed,seed);if(r<0.14)continue;w.Box(x,y+y0,z0,Min(x1,x+st-(m=='X'?1:0)),y+y1-(int)(r*V(4,2,1,1)),z1,Stoff("cdorhwt"[(int)(Hash01(x,y0+y,9+turnSeed)*7)]));}continue;}w.Box(x0,y+y0,z0,x1,y+y1,z1,Stoff(m));}return true;
  }
  byte Stoff(char c){switch(c){case 'c':return C;case 'd':return C2;case 'w':return W2;case 'W':return W;case 'h':return Ma("Plaster");case 'k':return M;case 's':return Ma("Steel");case 't':return P;case 'g':return G;case 'y':return Lt;case 'a':return Wa;case 'n':return Ma("PaintGreen");case 'o':return Ma("DaubOrange");case 'r':return Ma("TileRed");case 'j':return Ma("DaubTan");case '2':return S2;case 'u':return Ma("Gold");default:return 0;}}
  (int x0,int z0,int x1,int z1)?Aufgang(int x0,int z0,int x1,int z1,int ya,int yb,List<(int,int,int,int)>upper,Mass under=null,int wall=-1,int art=0)
  {
   // art: 1 straight flights only, 2 only a steep one with open treads; wall: the side wanted; under: the wider part below a storey that stands back; the foot may lie outside the rectangle, a small gap to its wall is filled
   int Zu(Pen w,int u,int v){if(under==null)return 0;w.Where(0,0,out int ax,out int az);w.Where(u,v,out int bx,out int bz);return Max(0,bx<ax?x0-under.x0-under.th:bx>ax?under.x1-under.th-x1:bz<az?z0-under.z0-under.th:under.z1-under.th-z1);}
   int body=V(11,6,3,2),ft=art==2?B(0.75):B(1),kopf=Min(ft,B(0.9));
   int rise=V(8,4,2,1),run=art==2?V(4,2,1,1):V(8,4,2,1),m=(int)Ceiling((yb-ya)/(double)rise),len=m*run,wd=art==2?B(0.8):B(1),over=Min(len,B(2.6));bool Hoch(int i)=>yb-Slab-V(6,3,0,0)<Min(yb,ya+(Min(m-1,(i+body-1)/run)+1)*rise)+V(31,16,8,4);double best=1e9;(int s,int a,int dir)pick=(-1,0,0);for(int s=0;s<4;s++){int n=s%2==0?x1-x0:z1-z0,d=s%2==0?z1-z0:x1-x0;var w=Face(g,x0,z0,x1,z1,s);int e0=Zu(w,-1,0),e1=Zu(w,1,0),gap=Zu(w,0,-1),hole=1-body;while(hole<len&&!Hoch(hole))hole++;if(n+Max(e0,e1)<len+ft||d<B(art==2?1.5:2))continue;foreach(int dir in new[]{0,1})for(int a=dir==0?art==2?-e0:-(e0/B(1))*B(1):0;a+len<=n+(dir==0?0:e1);a+=art==2?V(2,1,1,1):B(1)){int foot=dir==0?a-ft:a+len,head0=dir==0?a+len:a-ft;if(foot<-e0||foot+ft>n+e1&&dir==1)continue;if(under!=null&&(dir==0?a+hole<0:a+len-hole>n))continue;if(head0<0||head0+kopf>n)continue;if(wer!=null){w.Where(a+len/2,wd/2,out int mx0,out int mz0);w.Where(head0+kopf/2,wd/2,out int nx0,out int nz0);if(Inside(wer,mx0-shift,mz0,ya+1)||Inside(wer,nx0-shift,nz0,yb+1))continue;}if(!Frei(w,a,a+len,0,wd,ya,B(2))||!Frei(w,foot,foot+ft,0,wd,ya,B(2))||!Platz(w,foot,foot+ft,wd,wd+B(0.7),ya)||!Platz(w,head0,head0+kopf,V(2,1,0,0),wd+B(0.7),yb)||!Platz(w,dir==0?a+len-over:a,dir==0?a+len:a+over,V(2,1,0,0),wd,yb,art<2))continue;w.Where(a,0,out int hax,out int haz);w.Where(a+len-1,wd-1,out int hbx,out int hbz);double extra=0;foreach(var(qx,qz,qy)in ways)if(Abs(qy-yb)<V(6,3,1,1)&&qx>Min(hax,hbx)-B(0.4)&&qx<Max(hax,hbx)+B(0.4)&&qz>Min(haz,hbz)-B(0.4)&&qz<Max(haz,hbz)+B(0.4))extra=60;double cost=extra+Hash01(s*9+dir,a,seed)+(gap>B(0.9)?9:0)+(wall>=0&&wall!=s?20:0);for(int i=0;i<len;i+=V(4,2,1,1))foreach(int yy in new[]{ya+B(1.4),yb-B(0.6),yb+B(1.4)}){byte b=w.Get(a+i,yy,yy<yb&&gap>0?-1-gap:-1);if(b==G||b==Lt||b==0)cost+=0.6;}if(cost<best){best=cost;pick=(s,a,dir);}}}
   if(pick.s<0||best>50&&art<2){if(art>0)return null;var we=Wendel(x0,z0,x1,z1,ya,yb,upper,under);if(we!=null||pick.s<0)return we;}
   // the hole above reaches as far back as a body on the way up needs it for its head
   var p=Face(g,x0,z0,x1,z1,pick.s);int fill=Zu(p,0,-1);if(fill>B(0.9))fill=0;for(int i=1-body;i<len;i++){int at=pick.dir==0?pick.a+i:pick.a+len-1-i;if(Hoch(i))p.Box(at,yb-Slab-V(6,3,0,0),0,at+1,yb,wd,0);}
   for(int i=0;i<len;i++){int k=pick.dir==0?i/run:(len-1-i)/run,y=ya+(k+1)*rise;if(art==2){int xx=pick.a+i;Sprosse(p,xx,ya,Min(y,yb),wd);int far=pick.dir==0?i:len-1-i;if(Hoch(far))for(int v=0;v<V(16,8,4,2);v++)if((v>=V(14,7,3,1)||far==len-1||!Hoch(far-1))&&p.Get(xx,yb+v,wd)==0)p.Set(xx,yb+v,wd,W);continue;}p.Box(pick.a+i,Max(ya,y-2*rise),0,pick.a+i+1,Min(y,yb),wd,W2);if(fill>0)p.Box(pick.a+i,Max(ya,y-2*rise),-fill,pick.a+i+1,Min(y,yb-Slab),0,W2);if(i%V(8,4,2,1)==0)p.Box(pick.a+i,Min(y,yb),wd-V(2,1,1,1),pick.a+i+V(2,1,1,1),Min(y,yb)+V(14,7,3,2),wd,W);p.Box(pick.a+i,Min(y,yb)+V(14,7,3,2),wd-V(2,1,1,1),pick.a+i+1,Min(y,yb)+V(16,8,4,2),wd,W);}
   int free=wd+B(0.9),foot0=pick.dir==0?pick.a-ft:pick.a+len,top0=pick.dir==0?pick.a+len:pick.a-ft;(int,int,int,int)Rec(int a0,int a1){p.Where(a0,0,out int ax,out int az);p.Where(a1-1,free-1,out int bx,out int bz);return(Min(ax,bx),Min(az,bz),Max(ax,bx),Max(az,bz));}void Leave(int a0,int a1,int y){var(ax,az,bx,bz)=Rec(a0,a1);steps.Add((ax,az,bx,bz,y));}
   p.Where(pick.a,0,out int lax,out int laz);p.Where(pick.a+len-1,wd-1,out int lbx,out int lbz);(art==2?leitern:fluege).Add((Min(lax,lbx),Min(laz,lbz),Max(lax,lbx),Max(laz,lbz),ya));if(art==2)fluege.Add(leitern[leitern.Count-1]);Leave(foot0,foot0+ft,ya);Leave(top0,top0+ft,yb);var(ux,uz,vx,vz)=Rec(Min(top0,pick.a),Max(top0+ft,pick.a+len));upper.Add(Eck(ux,uz,vx,vz));(ux,uz,vx,vz)=Rec(Min(foot0,pick.a),Max(foot0+ft,pick.a+len));return Eck(ux,uz,vx,vz);
  }
  void Sprosse(Pen p,int x,int ya,int y,int wd){int t=V(2,1,1,1);p.Box(x,y-t,0,x+1,y,wd,W2);foreach(int e in new[]{0,wd-t})p.Box(x,Max(ya,y-V(13,7,3,2)),e,x+1,y,e+t,W);}
  bool Platz(Pen w,int x0,int x1,int z0,int z1,int y,bool floor=true){int st=V(4,2,1,1),s2=V(2,1,1,1),h=B(1.9);for(int x=x0;x<x1+s2;x+=s2)for(int z=z0;z<z1+s2;z+=s2){int xx=Min(x,x1-1),zz=Min(z,z1-1);if(floor&&w.Get(xx,y-1,zz)==0)return false;for(int i=0;i<h+st;i+=st)if(w.Get(xx,y+Min(i,h-1),zz)!=0)return false;}return true;}
  (int x0,int z0,int x1,int z1)?Wendel(int x0,int z0,int x1,int z1,int ya,int yb,List<(int,int,int,int)>upper,Mass un=null)=>Wendel1(B(1.15),x0,z0,x1,z1,ya,yb,upper,un)??Wendel1(B(1),x0,z0,x1,z1,ya,yb,upper,un);
  readonly List<int>hoeher=new List<int>();
  Mass wer;
  readonly List<(int x,int z,int r,double an,int f,int y)>spindel=new List<(int,int,int,double,int,int)>();
  (int x0,int z0,int x1,int z1)?Wendel1(int r,int x0,int z0,int x1,int z1,int ya,int yb,List<(int,int,int,int)>upper,Mass un)
  {
   int X0=un==null?x0:un.x0+un.th,X1=un==null?x1:un.x1-un.th,Z0=un==null?z0:un.z0+un.th,Z1=un==null?z1:un.z1-un.th;
   double Ab(int t)=>t*PI/2+(t>7?PI/4:0);int rise=V(8,4,2,1),m=(int)Ceiling((yb-ya)/(double)rise),st=V(4,2,1,1);if(m>60||x1-x0<2*r+B(0.5)||z1-z0<2*r)return null;double best=1e9,an0=0;(int x,int z,int t,int f)pick=(0,0,-1,1);bool weiter=false;bool Kopf(int cx,int cz,double an,int y,double far=0.45,double half=0.38){int px=cx+(int)(Sin(an)*(r+B(far))),pz=cz-(int)(Cos(an)*(r+B(far))),e=B(half);return px-e>=x0&&px+e<=x1&&pz-e>=z0&&pz+e<=z1&&Platz(g,px-e,px+e,pz-e,pz+e,y);}
   bool Kette(int cx,int cz,double a1,int f){int y0=yb;foreach(int y2 in hoeher){int m2=(int)Ceiling((y2-y0)/(double)rise);if(!Platz(g,cx-r,cx+r,cz-r,cz+r,y2)||!Kopf(cx,cz,a1+f*(m2+1)*PI/6,y2))return false;a1+=f*(m2+2)*PI/6;y0=y2;}return true;}
   foreach(var q in spindel)if(q.y==ya&&q.r==r&&q.x-r>=x0&&q.x+r<=x1&&q.z-r>=z0&&q.z+r<=z1&&Platz(g,q.x-r,q.x+r,q.z-r,q.z+r,yb))for(int s=0;s<3&&best>0;s++){double b0=q.an+q.f*s*PI/6;if(s>0){bool rund=true;for(double u=-0.5;u<s;u+=0.5)rund&=Kopf(q.x,q.z,q.an+q.f*u*PI/6,ya,0.62,0.32);if(!rund)break;}if(!Kopf(q.x,q.z,b0+q.f*(m+1)*PI/6,yb))continue;pick=(q.x,q.z,0,q.f);an0=b0;weiter=true;best=-1;if(s>0)for(int x=-r-2;x<r+2;x++)for(int z=-r-2;z<r+2;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5)),v=((Atan2(x+0.5,-z-0.5)-b0)*q.f/(PI/6)%12+12)%12;if(d>=r&&d<r+1.5&&(v<1||v>10.5))g.Box(q.x+x,ya,q.z+z,q.x+x+1,ya+V(16,8,4,2),q.z+z+1,0);}}
   for(int cx=x0+r;cx<=x1-r;cx+=st)for(int cz=z0+r;cz<=z1-r;cz+=st)
    {
     double c0=Min(cx-r-X0,X1-r-cx)+Min(cz-r-Z0,Z1-r-cz);if(c0>=best||wer!=null&&Inside(wer,cx,cz,ya+1)||ways.Exists(q=>Abs(q.y-yb)<V(6,3,1,1)&&Abs(q.x-shift-cx)<r+B(0.3)&&Abs(q.z-cz)<r+B(0.3))||!Frei(g,cx-r,cx+r,cz-r,cz+r,ya,B(2))||!Platz(g,cx-r,cx+r,cz-r,cz+r,yb))continue;
     for(int t=0;t<16&&c0<best;t++){int f=t%8<4?1:-1;double a0=Ab(t);if(Kopf(cx,cz,a0-f*PI/4,ya)&&Kopf(cx,cz,a0+f*(m+1)*PI/6,yb)){double c1=c0+(Kette(cx,cz,a0+f*(m+2)*PI/6,f)?0:900);if(c1<best){best=c1;pick=(cx,cz,t,f);}}}
    }
   if(pick.t<0)return null;spindel.Add((pick.x,pick.z,r,Dreh(pick.x,pick.z,r,weiter?an0:Ab(pick.t),pick.f,ya,yb),pick.f,yb));
   int o=r+B(0.8);var e0=(Max(x0,pick.x-o),Max(z0,pick.z-o),Min(x1,pick.x+o),Min(z1,pick.z+o));steps.Add((e0.Item1+shift,e0.Item2,e0.Item3+shift,e0.Item4,ya));steps.Add((e0.Item1+shift,e0.Item2,e0.Item3+shift,e0.Item4,yb));var e1=Eck(e0.Item1+shift,e0.Item2,e0.Item3-1+shift,e0.Item4-1);upper.Add(e1);return e1;
  }
  double Dreh(int cx,int cz,int r,double b0,int f,int ya,int yb,bool rails=true)
  {
   bool wide=rails&&r>=B(1.1);int rise=V(8,4,2,1),m=(int)Ceiling((yb-ya)/(double)rise);for(int x=-r-1;x<=r;x++)for(int z=-r-1;z<=r;z++)
    {
     double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>=r+1)continue;double q=((Atan2(x+0.5,-z-0.5)-b0)*f/(PI/6)%12+12)%12;int xx=cx+x,zz=cz+z;bool land=((q-m)%12+12)%12<2,last=((q-m)%12+12)%12>=11,bar=q-(int)q<0.12;
     if(d<r){if(!land){int lo=yb-Slab;while(lo>ya+B(2)&&g.Get(xx,lo-1,zz)!=0)lo--;g.Box(xx,lo,zz,xx+1,yb,zz+1,0);}if(d<Vd(4.4,2.6,1.5,1))foreach(double e in new[]{0.45,11.55})for(int k=(int)((q+e)%12);k<m;k+=12){int y=Min(yb,ya+(k+1)*rise);g.Box(xx,y-V(4,2,1,1),zz,xx+1,y,zz+1,W2);}for(int k=(int)q;k<m;k+=12){int y=Min(yb,ya+(k+1)*rise);g.Box(xx,y-V(4,2,1,1),zz,xx+1,y,zz+1,W2);if(wide&&k>0&&k<m-1&&d>=r-V(1,1,1,1)){g.Box(xx,y+V(14,7,3,2),zz,xx+1,y+V(16,8,4,2),zz+1,W);if(bar)g.Box(xx,y,zz,xx+1,y+V(14,7,3,2),zz+1,W);}}}
     if(wide&&d>=r&&!land&&!last&&g.Get(xx,yb,zz)==0){g.Box(xx,yb+V(14,7,3,2),zz,xx+1,yb+V(16,8,4,2),zz+1,W);if(bar)g.Box(xx,yb,zz,xx+1,yb+V(14,7,3,2),zz+1,W);}
    }
   Drum(g,cx,cz,ya,yb+V(16,8,4,2),wide?Vd(2.4,1.2,0.6,0.5):Vd(1.4,0.8,0.6,0.5),0,0,W);return b0+f*(m+2)*PI/6;
  }
  (int,int,int,int)Eck(int ax,int az,int bx,int bz){int o=shift;return(Min(ax,bx)-o,Min(az,bz),Max(ax,bx)+1-o,Max(az,bz)+1);}
  int shift;
  int shiftX(bool ax)=>ax?shift:0;
  readonly List<(int x0,int z0,int x1,int z1,int y)>steps=new List<(int,int,int,int,int)>(),leitern=new List<(int,int,int,int,int)>(),fluege=new List<(int,int,int,int,int)>();
  bool Lampe1(ref int cx,ref int cz,int x0,int z0,int x1,int z1,int y){int e=B(0.6);bool Weg(int x,int z)=>fluege.Exists(q=>Abs(q.y-y)<B(1.5)&&x+shift>q.x0-e&&x+shift<q.x1+e&&z>q.z0-e&&z<q.z1+e);if(!Weg(cx,cz))return true;foreach(int d in new[]{B(1),B(1.7),B(2.4)})foreach(var(a,b)in new[]{(d,0),(-d,0),(0,d),(0,-d)})if(cx+a>x0+e&&cx+a<x1-e&&cz+b>z0+e&&cz+b<z1-e&&!Weg(cx+a,cz+b)){cx+=a;cz+=b;return true;}return false;}
  void Rooms()
  {
   if(Q>1||roomsK>2)return;var stay=new Dictionary<int,List<(int,int,int,int)>>();List<(int,int,int,int)>At(Mass m,int i){int k=m.no*100+i;if(!stay.TryGetValue(k,out var l))stay[k]=l=new List<(int,int,int,int)>();return l;}
   for(int i=0;i<all.Count;i++)for(int j=i+1;j<all.Count;j++)Pass(all[i],all[j]);
   // one staircase serves all the parts of a house that are joined by doors on that storey: the widest part has it
   var oben=new HashSet<(Mass,int)>();void Oben(Mass p,int i){if(oben.Add((p,i)))foreach(var(a,ia,b,ib)in tueren){if(a==p&&ia==i)Oben(b,ib);if(b==p&&ib==i)Oben(a,ia);}}double Gr0(Mass p)=>(p.x1-p.x0)*(double)(p.z1-p.z0)*(p.N>1?1:0.01)-p.no*0.001;var folge=new List<Mass>(all);folge.Sort((p,q)=>p.low!=q.low?p.low.CompareTo(q.low):Gr0(q).CompareTo(Gr0(p)));
   foreach(var m in folge){if(!m.hollow||m.use=="-"||m.use=="")continue;int t=m.th;wer=m;for(int i=0;i+1<m.N;i++){if(oben.Contains((m,i+1)))continue;hoeher.Clear();for(int j=i+2;j<m.N;j++)hoeher.Add(m.ys[j]);var r=Auf(m,i,At(m,i+1))??Auf(m,i,At(m,i+1),2);if(r!=null){At(m,i).Add(r.Value);Oben(m,i+1);}}hoeher.Clear();wer=null;foreach(var o in all)if(o!=m&&o.hollow&&o.low==m.Y1&&o.use!="-"&&o.use!=""&&!oben.Contains((o,0))){int x0=Max(m.x0+t,o.x0+o.th),x1=Min(m.x1-t,o.x1-o.th),z0=Max(m.z0+t,o.z0+o.th),z1=Min(m.z1-t,o.z1-o.th);Enge(m,o,ref x0,ref z0,ref x1,ref z1);if(Max(x1-x0,z1-z0)<B(2)||Min(x1-x0,z1-z0)<B(1.5)||At(m,99).Count>0)continue;(int,int,int,int)?r=null;if(Max(x1-x0,z1-z0)<B(3.2)||Min(x1-x0,z1-z0)<B(2)){r=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);if(r!=null){At(m,m.N-1).Add(r.Value);At(m,99).Add(r.Value);Oben(o,0);}continue;}if(kx<0.95&&(x1-x0)*(double)(z1-z0)<20*U*U)r=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,1)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);r??=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2)??Not1(m,o,At(o,0));if(r!=null){At(m,m.N-1).Add(r.Value);At(m,99).Add(r.Value);Oben(o,0);}}}
   if(terrasse)
   {
    // roofs of one height that touch are one terrace: gaps in the parapets instead of a second hatch
    var rest=all.FindAll(m=>m.hollow&&m.use!="-"&&m.use!=""&&m.roof==null&&(m.x1-m.x0)*(double)(m.z1-m.z0)>20*U*U&&!all.Exists(o=>o!=m&&o.hollow&&Abs(o.low-m.Y1)<3&&o.x0<m.x1&&o.x1>m.x0&&o.z0<m.z1&&o.z1>m.z0&&(o.use=="-"||o.use==""||oben.Contains((o,0)))));var oben2=new List<Mass>();bool An(Mass m,Mass n)
    {
     for(int ax=0;ax<2;ax++)foreach(var(l,q)in new[]{(m,n),(n,m)}){int e=ax==0?l.x1:l.z1,f=ax==0?q.x0:q.z0,c0=Max(ax==0?l.z0:l.x0,ax==0?q.z0:q.x0),c1=Min(ax==0?l.z1:l.x1,ax==0?q.z1:q.x1),c=(c0+c1)/2,hw=B(0.6),d=V(9,5,1,1),y=Max(m.Y1,n.Y1);if(Abs(e-f)>1||Abs(m.Y1-n.Y1)>2||c1-c0<B(2))continue;if(ax==0)g.Box(e-d,y,c-hw,e+d,y+B(1.4),c+hw,0);else g.Box(c-hw,y,e-d,c+hw,y+B(1.4),e+d,0);return true;}
     return false;
    }
    while(rest.Count>0){int k=rest.FindIndex(m=>oben2.Exists(n=>An(m,n)));if(k>=0){oben2.Add(rest[k]);rest.RemoveAt(k);continue;}var r0=rest[0];rest.RemoveAt(0);wer=r0;var r=Aufgang(r0.x0+r0.th,r0.z0+r0.th,r0.x1-r0.th,r0.z1-r0.th,r0.ys[r0.N-1],r0.Y1,new List<(int,int,int,int)>(),null,-1,2);if(r!=null){At(r0,r0.N-1).Add(r.Value);oben2.Add(r0);}}wer=null;
   }
   var dach=new List<Mass>();foreach(var m in all)if(m.hollow&&m.use!="-"&&m.use!=""&&m.roof!=null&&!m.Auf&&m.loft!="-"){var d=Boden(m,At);if(d!=null){dach.Add(d);Weiter(d,At,dach);}}
   wer=null;if(roomsK>1)return;dach.InsertRange(0,all);foreach(var m in dach){if(!m.hollow||m.use=="-"||m.use=="")continue;int u=0;for(int i=0;i<m.N;i++){if(Geplant(m,i))continue;double area=(m.x1-m.x0)*(double)(m.z1-m.z0)/U/U;bool one="GSAHU".IndexOf(m.use[Min(u,m.use.Length-1)])>=0;int n=one?1:Clamp((int)Round(area/34),1,4);var l=new List<(int x0,int z0,int x1,int z1)>{(m.x0+m.th,m.z0+m.th,m.x1-m.th,m.z1-m.th)};Teile(m,i,l,n,At(m,i));char[]ks;int bad,tiny;for(int more=0;;more++){ks=new char[l.Count];bad=tiny=-1;for(int q=0;q<l.Count;q++){int v=u+q;ks[q]=m.use[v<m.use.Length?v:m.use.Length-1-(v-m.use.Length)%Max(1,Min(2,m.use.Length))];if(ks[q]=='W')bad=q;double Gr(int e)=>(l[e].x1-l[e].x0)*(double)(l[e].z1-l[e].z0);if("GSAH".IndexOf(ks[q])<0&&!At(m,i).Exists(e=>e.Item1<l[q].x1&&e.Item3>l[q].x0&&e.Item2<l[q].z1&&e.Item4>l[q].z0)&&(tiny<0||Gr(q)<Gr(tiny)))tiny=q;}if(more>0||bad<0||tiny>=0||l.Count==1)break;Teile(m,i,l,l.Count+1,At(m,i));}if(bad>=0&&l.Count==1)ks[0]='B';else if(bad>=0&&tiny>=0)(ks[bad],ks[tiny])=(ks[tiny],ks[bad]);else if(bad>=0)ks[bad]='O';int at0=u;foreach(var r in l){char k=ks[u-at0];if(inside)Stellen(r.x0,r.z0,r.x1,r.z1,m.ys[i],m.ys[i+1]-Slab-m.ys[i],k,u*7+m.no);u++;}}}
  }
  Mass Boden(Mass m,Func<Mass,int,List<(int,int,int,int)>>At,(int x0,int z0,int x1,int z1)?wo=null)
  {
   wer=m;int t=m.th,y=m.Y1,st=V(3,2,1,1),n=0,a0=99999,a1=-99999,b0=99999,b1=-99999,c0=99999,c1=-99999,d0=99999,d1=-99999;var(hx0,hz0,hx1,hz1)=Luft(m);for(int x=m.x0+t;x<m.x1-t;x+=st)for(int z=m.z0+t;z<m.z1-t;z+=st){if(x>=hx0&&x<hx1&&z>=hz0&&z<hz1||g.Get(x,y-1,z)==0)continue;int h=y;while(h<y+V(31,16,8,4)&&g.Get(x,h,z)==0)h++;if(h-y<V(16,8,4,2))continue;a0=Min(a0,x);a1=Max(a1,x+st);b0=Min(b0,z);b1=Max(b1,z+st);if(h-y>=V(31,16,8,4)){n++;c0=Min(c0,x);c1=Max(c1,x+st);d0=Min(d0,z);d1=Max(d1,z+st);}}
   if(n*st*st<7*U*U)return null;string use=m.loft??"A";bool store="AHS".IndexOf(use[0])>=0;var d=new Mass{x0=Max(a0,m.x0+t),z0=Max(b0,m.z0+t),x1=Min(a1,m.x1-t),z1=Min(b1,m.z1-t),low=y,wall=m.wall,no=m.no+50,use=use,loft="o",roof=m.roof,aus=m,ys=new[]{y,y+B(2.6)+Slab}};
   (int,int,int,int)?r=null;foreach(int art in store?new[]{2,1}:new[]{1,2,0})r??=wo==null?Auf0(m,m.N-1,y,At(d,0),art):Aufgang(wo?.x0??m.x0+t,wo?.z0??m.z0+t,wo?.x1??m.x1-t,wo?.z1??m.z1-t,m.ys[m.N-1],y,At(d,0),null,-1,art);if(wo==null&&!plaene.ContainsKey((m,m.N-1)))r??=Aufgang(c0,d0,c1,d1,m.ys[m.N-1],y,At(d,0),null,-1,2);if(r==null){if(m.hole==null&&!plaene.ContainsKey((m,m.N-1))){m.loft="o";Offen(m);}return null;}At(m,m.N-1).Add(r.Value);if(m.hole!=null){int e=V(2,1,1,1);for(int s=0;s<4;s++)Gel(Face(g,hx0-e,hz0-e,hx1+e,hz1+e,s),(s%2==0?hx1-hx0:hz1-hz0)+2*e,y,rail);}for(int x=m.x0+t;x<m.x1-t;x++)for(int z=m.z0+t;z<m.z1-t;z++)if(g.Get(x,y-1,z)==m.wall)g.Set(x,y-1,z,Fl);foreach(var o in all)if(o.eins&&Abs(o.Y1-y)<3&&(o.hint==m||o.vorn==m))for(int x=o.x0+o.th;x<o.x1-o.th;x++)for(int z=o.hint==m?o.z0+o.th:m.z1-t;z<(o.hint==m?m.z0+t:o.z1-o.th);z++){byte b=g.Get(x,y-1,z);if((b==o.wall||b==m.wall)&&g.Get(x,y,z)==0)g.Set(x,y-1,z,Fl);if(x==(o.x0+o.x1)/2&&z%V(6,3,1,1)==0)ways.Add((x+shift,z,y));}return d;
  }
  void Stellen(int x0,int z0,int x1,int z1,int y,int h,char k,int no,bool[,]into=null,int bx=0,int bz=0)
  {
   int cw=ways.Count;if(Q>1){Moebel(x0,z0,x1,z1,y,h,k,no);return;}
   int hh=Min(h,B(2.4)),rim=V(5,3,1,1),st=V(2,1,1,1),half=V(5,2,1,1),low=V(9,5,1,1),top=V(30,15,1,1);if(into==null){bx=x0;bz=z0;}int mx=into?.GetLength(0)??x1-x0,mz=into?.GetLength(1)??z1-z0;if(x1<=x0||z1<=z0)return;bool In(int a,int b)=>a>=0&&b>=0&&a<mx&&b<mz&&(into==null||into[a,b]);
   var doors=new List<(int x,int z)>();foreach(var(x,z,yy)in ways){int a0=x-shift-bx,b0=z-bz;if(Abs(yy-y)<3&&In(a0,b0))doors.Add((a0,b0));}foreach(var q in steps)if(Abs(q.y-y)<3){int e=B(0.35),xm=(q.x0+q.x1)/2,zm=(q.z0+q.z1)/2;foreach(var(x,z)in new[]{(xm,zm),(q.x0+e,zm),(q.x1-e,zm),(xm,q.z0+e),(xm,q.z1-e)})if(In(x-shift-bx,z-bz))doors.Add((x-shift-bx,z-bz));}
   if(doors.Count==0){Moebel(x0,z0,x1,z1,y,h,k,no);return;}
   void Los(int t){if(t<0)return;frei=t>5;hoechst=t>11?1:t>8?3:99;drin=(x,z)=>In(x-bx,z-bz);Moebel(x0,z0,x1,z1,y,h,k,no+t%6*1013);frei=false;hoechst=99;drin=null;}
   // rooms of the same shape on other storeys: one of three arrangements that proved good there
   string key=$"{k} {bx} {bz} {mx} {mz} {x0} {z0} {x1} {z1} {h} "+string.Join(" ",doors);if(!erprobt.TryGetValue(key,out var gut))erprobt[key]=gut=new List<(int no,int t)>();if(gut.Count>2){var q=gut[Abs(no)%gut.Count];no=q.no;Los(q.t);return;}
   // what is there already: window frames and the like at the edge, stairs in the middle
   var was=new List<(int x,int y,int z,byte c)>();for(int a=0;a<mx;a++)for(int b=0;b<mz;b++){if(!In(a,b))continue;int x=bx+a,z=bz+b;bool some=!In(a-rim,b)||!In(a+rim,b)||!In(a,b-rim)||!In(a,b+rim);for(int e=1;e<hh&&!some;e+=V(6,3,1,1))some=g.Get(x,y+e,z)!=0;if(!some)continue;for(int e=0;e<hh;e++){byte c=g.Get(x,y+e,z);if(c!=0)was.Add((x,y+e,z,c));}}
   void Back(){for(int b=0;b<mz;b++)for(int a=0;a<mx;a++){if(!In(a,b))continue;int e=a;while(In(e,b))e++;g.Box(bx+a,y,bz+b,bx+e,y+hh,bz+b+1,0);a=e;}foreach(var q in was)g.Set(q.x,q.y,q.z,q.c);ways.RemoveRange(cw,ways.Count-cw);}
   double Cut()
   {
    int eck=V(4,2,1,1),w=(mx+st-1)/st,d=(mz+st-1)/st,r=(half+st-1)/st;var sum=new int[w+1,d+1];for(int i=0;i<w;i++)for(int j=0;j<d;j++){bool shut=false;for(int a=i*st;a<Min(mx,i*st+st)&&!shut;a++)for(int c=j*st;c<Min(mz,j*st+st)&&!shut;c++){int lx=bx+a,lz=bz+c;shut=into!=null&&!into[a,c]||g.Get(lx,y-1,lz)==0&&g.Get(lx-eck,y-1,lz)==0&&g.Get(lx+eck,y-1,lz)==0&&g.Get(lx,y-1,lz-eck)==0&&g.Get(lx,y-1,lz+eck)==0;for(int e=low;e<top&&!shut;e+=V(3,1,1,1))shut=g.Get(bx+a,y+e,bz+c)!=0;}sum[i+1,j+1]=(shut?1:0)+sum[i,j+1]+sum[i+1,j]-sum[i,j];}
    var on=new byte[w,d];int open=0,seen=0;for(int i=r;i+r<=w;i++)for(int j=r;j+r<=d;j++)if(sum[i+r,j+r]-sum[i-r,j+r]-sum[i+r,j-r]+sum[i-r,j-r]==0){on[i,j]=1;open++;}
    // every part of the floor a door or a flight of stairs leads to; the largest is the room, points in others are shut off
    var go=new Stack<(int,int)>();var part=new int[doors.Count];int no1=1,main=0;for(int n=0;n<doors.Count;n++){var(dx,dz)=doors[n];int bi=-1,bj=0,far=V(10,5,1,1)/st,best=far*far+1;for(int i=Max(0,dx/st-far);i<Min(w,dx/st+far+1);i++)for(int j=Max(0,dz/st-far);j<Min(d,dz/st+far+1);j++){int q=(i-dx/st)*(i-dx/st)+(j-dz/st)*(j-dz/st);if(on[i,j]>0&&q<best){best=q;bi=i;bj=j;}}if(bi<0)continue;if(on[bi,bj]>1){part[n]=on[bi,bj];continue;}if(no1>250)continue;no1++;part[n]=no1;on[bi,bj]=(byte)no1;go.Push((bi,bj));int cnt=0;while(go.Count>0){var(i,j)=go.Pop();cnt++;foreach(var(a,b)in new[]{(i+1,j),(i-1,j),(i,j+1),(i,j-1)})if(a>=0&&b>=0&&a<w&&b<d&&on[a,b]==1){on[a,b]=(byte)no1;go.Push((a,b));}}if(cnt>seen){seen=cnt;main=no1;}}
    double bad=0;foreach(int q in part)if(q!=main||q==0)bad+=50;return bad+(open-seen)*(double)(st*st)/(U*U);
   }
   double leer=Cut(),most=1e9;int pick=0;foreach(int t in new[]{0,1,2,3,6,7,9,10,12,13,14,15})
   {
    if(most<1e9)Back();Los(t);double plus=t>11?2.2:t>8?1.7:t>5?1.2:0,c=Cut()-leer+plus;
    if(c<plus+(t<3?0.7:1.2)){gut.Add((no,t));return;}if(c<most-0.05){most=c;pick=t;}
   }
   Back();if(most>4+0.1*mx*mz/U/U)pick=-1;Los(pick);for(int i=0;i<3;i++)gut.Add((no,pick));
  }
  readonly List<(Mass a,int ia,Mass b,int ib)>tueren=new List<(Mass,int,Mass,int)>();
  void Pass(Mass p,Mass q)
  {
   if(!p.hollow||!q.hollow||p.use=="-"||q.use=="-"||p.use==""||q.use=="")return;for(int i=0;i<p.N;i++)for(int j=0;j<q.N;j++){if(Abs(p.ys[i]-q.ys[j])>V(8,4,2,1))continue;int y=Max(p.ys[i],q.ys[j]),wd=B(1.4),hh=Min(B(2.3),Min(p.ys[i+1],q.ys[j+1])-Slab-y-V(2,1,0,0));for(int ax=0;ax<2;ax++){int a0=Max(ax==0?p.z0:p.x0,ax==0?q.z0:q.x0)+Wall0,a1=Min(ax==0?p.z1:p.x1,ax==0?q.z1:q.x1)-Wall0;if(a1-a0<B(1))continue;foreach(var(l,r)in new[]{(p,q),(q,p)}){int e=ax==0?l.x1:l.z1,f=ax==0?r.x0:r.z0;if(Abs(e-f)>V(1,1,1,1))continue;wd=Min(wd,a1-a0);int c=Pf0(p,q,(a0+a1)/2,a0,a1,wd);for(int k=-wd/2;k<wd-wd/2;k++)for(int d=-l.th;d<r.th;d++)if(ax==0)g.Box(e+d,y,c+k,e+d+1,y+hh,c+k+1,0);else g.Box(c+k,y,e+d,c+k+1,y+hh,e+d+1,0);for(int d=-l.th;d<r.th;d++)for(int k=-wd/2;k<wd-wd/2;k++){int x=ax==0?e+d:c+k,z=ax==0?c+k:e+d;if(g.Get(x,y-1,z)==0)g.Set(x,y-1,z,Fl);}foreach(int d in new[]{-B(1.2),0,B(1.2)})ways.Add(((ax==0?e+d:c)+shift,ax==0?c:e+d,y));tueren.Add((p,i,q,j));}}
    bool da=false;foreach(var(o,m)in new[]{(p,q),(q,p)})for(int s=0;s<4&&!da;s++){var w=Of(o,s);int n=o.Long(s),a0=-1,a1=-1;for(int x=o.th;x<n-o.th;x++){bool ok=w.Get(x,y+B(1),1)!=0;foreach(double d in new[]{0.1,0.6,1.1}){w.Where(x,-B(d),out int wx,out int wz);wx-=shift;ok&=m.In(wx,wz)&&g.Get(wx,y+B(1),wz)==0&&w.Get(x,y+B(1),o.th-1+B(d))==0;}if(ok){if(a0<0)a0=x;a1=x+1;}}if(a0<0||a1-a0<B(1.3))continue;int c=(a0+a1)/2,hw=B(0.5);w.Box(c-hw,y,0,c+hw,y+Min(hh,B(2.15)),o.th,0);for(int x=c-hw;x<c+hw;x++)for(int z=0;z<o.th;z++)if(w.Get(x,y-1,z)==0)w.Set(x,y-1,z,Fl);Way(w,c,y);tueren.Add((p,i,q,j));da=true;}}
  }
  void Teile(Mass m,int lev,List<(int x0,int z0,int x1,int z1)>l,int n,List<(int x0,int z0,int x1,int z1)>stay)
  {
   int t=V(3,2,1,1),y0=m.ys[lev],y1=m.ys[lev+1]-Slab;var(hx0,hz0,hx1,hz1)=m.roof!=null&&lev==m.N-1?Luft(m):(0,0,0,0);for(int round=0;l.Count<n&&round<6;round++)
   {
    int big=0;double most0=0;for(int i=0;i<l.Count;i++){double q=(l[i].x1-l[i].x0)*(double)(l[i].z1-l[i].z0);if(q>most0){most0=q;big=i;}}var r=l[big];bool ax=r.x1-r.x0>=r.z1-r.z0;int a0=ax?r.x0:r.z0,a1=ax?r.x1:r.z1;if(a1-a0<B(5.6))return;int best=-1;double cost=1e9;for(int p=a0+B(2.6);p<=a1-B(2.6)-t;p+=V(4,2,1,1)){bool hit=false;foreach(var s in stay)if(p+t>(ax?s.x0:s.z0)&&p<(ax?s.x1:s.z1)&&(ax?s.z1>r.z0&&s.z0<r.z1:s.x1>r.x0&&s.x0<r.x1))hit=true;foreach(var s in augen)if(Abs(s.y-m.ys[lev+1])<3&&p+t>(ax?s.x0:s.z0)&&p<(ax?s.x1:s.z1)&&(ax?s.z1>r.z0&&s.z0<r.z1:s.x1>r.x0&&s.x0<r.x1))hit=true;if(hit)continue;double c=Abs(p-(a0+(a1-a0)*(0.42+0.16*Hash01(lev,l.Count,seed))))/U;foreach(int e in new[]{0,1})for(int d=-1;d<=t;d++)foreach(double h in new[]{0.6,1.5,2.2}){int z=ax?e==0?r.z0-1:r.z1:p+d,x=ax?p+d:e==0?r.x0-1:r.x1;byte b=g.Get(x,y0+B(h),z);if(b==0||b==G||b==Lt||b==F)c+=3;}foreach(var(wx,wz,wy)in ways)if(Abs(wy-y0)<B(1)&&Abs((ax?wx:wz)-shiftX(ax)-p-t/2)<B(0.8)&&(ax?wz>r.z0-B(1)&&wz<r.z1+B(1):wx-shift>r.x0-B(1)&&wx-shift<r.x1+B(1)))c+=400;if(c<cost){cost=c;best=p;}}
    if(best<0||cost>=400)return;int b0=ax?r.z0:r.x0,b1=ax?r.z1:r.x1,dw=B(1),door=-1;for(int k=0;k<9&&door<0;k++){int c=b0+(int)((b1-b0)*(0.5+(k%2==0?1:-1)*(k+1)/2*0.1))-dw/2;if(c<b0+V(3,2,1,1)||c+dw>b1-V(3,2,1,1))continue;bool ok=true;foreach(int d in new[]{-B(0.5),t+B(0.5)})for(int e=0;e<=dw;e+=dw/2)if(g.Get(ax?best+d:c+e,y0+B(0.6),ax?c+e:best+d)!=0||g.Get(ax?best+d:c+e,y0+B(1.9),ax?c+e:best+d)!=0||g.Get(ax?best+d:c+e,y0-1,ax?c+e:best+d)==0)ok=false;if(ok)door=c;}for(int c=b0+V(3,2,1,1);c+dw<=b1-V(3,2,1,1)&&door<0;c+=V(2,1,1,1)){bool ok=true;foreach(int d in new[]{-B(0.4),t+B(0.4)})for(int e=0;e<=dw;e+=V(4,2,1,1))if(g.Get(ax?best+d:c+e,y0+B(0.6),ax?c+e:best+d)!=0||g.Get(ax?best+d:c+e,y0-1,ax?c+e:best+d)==0)ok=false;if(ok)door=c;}if(door<0)return;for(int c=b0;c<b1;c++)for(int d=0;d<t;d++){int x=ax?best+d:c,z=ax?c:best+d;int lo=door>=0&&c>=door&&c<door+dw?y0+B(2.15):y0;int hi=x>=hx0&&x<hx1&&z>=hz0&&z<hz1?Hoehe(m,x,z)-1:y1;for(int y=lo;y<hi;y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,Fusuma(c-b0,y-y0));if(door>=0&&(c==door-1||c==door+dw)&&Q==0)g.Box(x,y0,z,x+1,y0+B(2.2),z+1,W2);}
    if(door>=0)foreach(int d in new[]{-B(0.7),0,B(0.9)})ways.Add(((ax?best+d:door+dw/2)+shift,ax?door+dw/2:best+d,y0));l[big]=ax?(r.x0,r.z0,best,r.z1):(r.x0,r.z0,r.x1,best);l.Add(ax?(best+t,r.z0,r.x1,r.z1):(r.x0,best+t,r.x1,r.z1));
   }
  }
  int last,lastC,count,roomsK;
  readonly List<(int x0,int z0,int x1,int z1,int y)>augen=new List<(int,int,int,int,int)>();
  bool terrasse;
  bool offenK;
  readonly Dictionary<string,List<(int no,int t)>>erprobt=new Dictionary<string,List<(int no,int t)>>();
  Func<int,int,bool>drin;
  bool frei;
  int hoechst=99;
  // ---- round the house and on it. The things stand on what is under them ----
  int Boden(int x,int z,int y){int k=0;while(k<B(1.5)&&g.Get(x,y+k,z)!=0)k++;return y+k;}
  bool Platz(int x0,int z0,int x1,int z1,int y,int h){int st=V(4,2,1,1);for(int x=x0;x<x1+st;x+=st)for(int z=z0;z<z1+st;z+=st)for(int i=0;i<h;i+=st)if(g.Get(Min(x,x1-1),y+i,Min(z,z1-1))!=0)return false;return true;}
  void Ding(double x,double z,int y,double hw,double hd,double high,Action<Pen>draw){int cx=X(x),cz=X(z),a0=Max(1,B(hw)),b0=Max(1,B(hd));Do(7,()=>{int yy=Boden(cx,cz,y);if(yy>0)foreach(int i in new[]{-a0+1,a0-1})foreach(int j in new[]{-b0+1,b0-1})if(g.Get(cx+i,yy-1,cz+j)==0)return;if(Platz(cx-a0,cz-b0,cx+a0,cz+b0,yy,B(high)))draw(g.At(cx,yy,cz));});}
  void Brett(double x,double z)=>Ding(x,z,0,0.3,0.9,2.2,p=>{for(int k=0;k<2;k++){byte c=k==0?C:Ma("PaintOrange");int h=V(34,17,8,4),w=V(5,3,1,1),z0=(k==0?-1:1)*V(7,4,1,1);for(int i=0;i<h;i++){double u=(i+0.5)/h,q=w*Sqrt(Max(0.05,1-Pow(Abs(2*u-1),3)));for(int b=(int)-q;b<q;b++)p.Box(i*V(6,3,1,1)/h,i,z0+b,i*V(6,3,1,1)/h+V(2,1,1,1),i+1,z0+b+1,Q<2&&b==0?C2:c);}}});
  void Schild(Mass m,int s,double at,int y,string words,double wide,int high,bool boxed)=>Do(7,()=>{if(string.IsNullOrWhiteSpace(words)||Q>2)return;var w=Of(m,s);if(!boxed){int kk=Max(1,B(wide*0.8)/7),yy=y+4*kk,c0=X(at)-m.x0;foreach(char ch in words){var l=Letters(ch+"");if(l[0].Length==0||ch==' '){yy-=4*kk;continue;}if(yy-8*kk<y-high)break;for(int r=0;r<7;r++)for(int i=0;i<l[r].Length;i++)if(l[r][i]=='#')w.Box(c0+(l[r].Length*kk+1)/2-(i+1)*kk,yy-(r+1)*kk,-V(3,2,1,1),c0+(l[r].Length*kk+1)/2-i*kk,yy-r*kk,0,S);yy-=9*kk;}return;}var rows=Letters(words);int len=rows[0].Length;if(len==0)return;int k=Max(1,Min(B(wide*Min(1.3,kx))/Max(1,len),high/9)),c=X(at)-(s==0?m.x0:m.z0),x1=c+(len*k+1)/2,y1=y+4*k,z0=0;int far=0;while(far<B(4)&&w.Get(c,y,-far-1)!=0)far++;if(w.Get(c,y,-B(1.2))!=0)far=Max(far,B(1.2));z0=-far;for(int d=far;d<B(4);d++)if(w.Get(c,y,-d-1)!=0){z0=-d-1;}if(w.Get(c,y,z0)==0){}int o=V(2,1,1,1);if(boxed){int b=V(5,3,1,1);w.Box(x1-len*k-b,y-3*k-b,z0-o,x1+b,y+4*k+b,z0,W2);z0-=o;}for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')w.Box(x1-(i+1)*k,y1-(r+1)*k,z0-V(1,1,1,1),x1-i*k,y1-r*k,z0,C==Ma("Plaster")?M:C);});
  void Tafel(double x,double z,string words){if(string.IsNullOrWhiteSpace(words))return;int cx=X(x),cz=X(z);Do(7,()=>{var rows=Letters(words);int len=rows[0].Length;if(len==0)return;int k=Q==0?2:1,n=len*k+V(8,6,4,2),h=Q>2?3:7*k+V(6,4,2,0),y0=Boden(cx,cz,0),y1=y0+B(1),t=V(2,1,1,1),x0=cx-n/2;g.Box(x0,y1,cz,x0+n,y1+h,cz+t,W2);foreach(int e in new[]{x0+n/6,x0+n-n/6-t})for(int y=y1-1;y>=0&&g.Get(e,y,cz)==0;y--)g.Box(e,y,cz,e+t,y+1,cz+t,W2);if(Q>2)return;for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')g.Box(cx+(len*k+1)/2-(i+1)*k,y1+V(3,2,1,0)+(6-r)*k,cz-1,cx+(len*k+1)/2-i*k,y1+V(3,2,1,0)+(7-r)*k,cz,L);});}
  public void Crumbs(int least)
  {
   if(!home.S.TryGetBounds(out int x0,out int y0,out int z0,out int x1,out int y1,out int z1))return;int nx=x1-x0+3,ny=y1-y0+3,nz=z1-z0+3;if((long)nx*ny*nz>int.MaxValue)return;var s=home.S;var big=new System.Collections.BitArray(nx*ny*nz);var seen=new HashSet<int>();var line=new List<int>();var gone=new List<int>();s.Visit((x,y,z,c)=>
   {
    int i0=((x-x0+1)*ny+y-y0+1)*nz+z-z0+1;if(big[i0]||seen.Contains(i0))return;line.Clear();line.Add(i0);var here=new HashSet<int>{i0};bool ok=false;for(int k=0;k<line.Count&&!ok;k++){int i=line[k],zz=i%nz,yy=i/nz%ny,xx=i/nz/ny;if(yy==1){ok=true;break;}for(int a0=-1;a0<2&&!ok;a0++)for(int b0=-1;b0<2&&!ok;b0++)for(int c0=-1;c0<2;c0++){int j=((xx+a0)*ny+yy+b0)*nz+zz+c0;if(big[j]){ok=true;break;}if(here.Contains(j)||s.Get(xx+a0-1+x0,yy+b0-1+y0,zz+c0-1+z0)==0)continue;here.Add(j);line.Add(j);if(line.Count>least){ok=true;break;}}}
    if(ok)foreach(int i in line)big[i]=true;else foreach(int i in line){seen.Add(i);gone.Add(i);}
   });
   foreach(int i in gone)s.Set(i/nz/ny-1+x0,i/nz%ny-1+y0,i%nz-1+z0,0);
  }
  // ---- houses inside as on a floor plan: a core with lifts and half-turn stairs, corridors, rooms cut out by a line of text ----
  sealed class Raum{public double x0,z0,x1,z1,far;public char k;public int to=-1;public bool gang;}
  sealed class Kern{public int x0,z0,x1,z1,turn;public string what;public int blind=-1;public List<(int y,int h)>fl=new List<(int,int)>();}
  sealed class Blatt
  {
   public double ox,oz,an,r,x0,z0,x1,z1,ende;public int weit;public string plan;public bool Eben=>r==0&&an==0;public double Weit(double v)=>r>0?r/Max(1,v):1;
   public(int x,int z)P(double u,double v){double x,z;if(r>0){double q=an+u/r;x=ox+Sin(q)*v;z=oz-Cos(q)*v;}else if(an==0){x=u;z=v;}else{double c=Cos(an),s=Sin(an);x=ox+u*c-v*s;z=oz+u*s+v*c;}return((int)Floor(x),(int)Floor(z));}
  }
  // ---- a storey ----
  byte[,]karte;int mx,mz,py,ph;Blatt blatt;readonly List<Raum>raeume=new List<Raum>();List<Kern>kerne=new List<Kern>();bool glasig;
  byte Kt(int x,int z){x-=mx;z-=mz;return x<0||z<0||x>=karte.GetLength(0)||z>=karte.GetLength(1)?(byte)0:karte[x,z];}
  void Flut(int sx,int sz)
  {
   home.S.TryGetBounds(out int ax,out _,out int az,out int bx,out _,out int bz);mx=ax-1-shift;mz=az-1;karte=new byte[bx-ax+3,bz-az+3];var q=new Stack<(int,int)>();int y1=py+V(5,3,1,1),y2=py+B(1.2),yc=py+ph;void Go(int x,int z){int i=x-mx,j=z-mz;if(i<0||j<0||i>=karte.GetLength(0)||j>=karte.GetLength(1)||karte[i,j]!=0)return;if(g.Get(x,py-1,z)==0||g.Get(x,y1,z)!=0||g.Get(x,y2,z)!=0)return;int up=y2+1;while(up<yc+B(9)&&g.Get(x,up,z)==0)up++;if(up>=yc+B(9))return;karte[i,j]=1;q.Push((x,z));}
   for(int r=0;r<B(2)&&q.Count==0;r++)for(int i=-r;i<=r&&q.Count==0;i++)foreach(var(x,z)in new[]{(sx+i,sz-r),(sx+i,sz+r),(sx-r,sz+i),(sx+r,sz+i)})Go(x,z);while(q.Count>0){var(x,z)=q.Pop();Go(x+1,z);Go(x-1,z);Go(x,z+1);Go(x,z-1);}
  }
  void Schnitt(string s,ref int i,double x0,double z0,double x1,double z1)
  {
   char c=s[i++];if("xzrq".IndexOf(c)<0){if(x1-x0>=B(0.5)&&z1-z0>=B(0.5))raeume.Add(new Raum{x0=x0,z0=z0,x1=x1,z1=z1,k=c});return;}
   bool ax=c=='x'||c=='r';double lo=ax?x0:z0,hi=ax?x1:z1,q0=ax?z0:x0,q1=ax?z1:x1;int j,own="abef<>mo%".IndexOf(s[i]);if(own>=0)i++;j=i;while(char.IsDigit(s[i])||s[i]=='.'||s[i]=='-')i++;double v=i>j?Num(s.Substring(j,i-j)):0;
   if(c=='x'||c=='z')
   {
    Kern k=null;double near=1e18;foreach(var o in kerne){double d=Sq((o.x0+o.x1-x0-x1)/2)+Sq((o.z0+o.z1-z0-z1)/2);if(d<near){near=d;k=o;}}if(k==null||!blatt.Eben)k=new Kern{x0=-blatt.weit/2,x1=blatt.weit-blatt.weit/2};double p=own switch{-1=>v*kx*U,0=>k.x0+v*U,1=>k.x1+v*U,2=>k.z0+v*U,3=>k.z1+v*U,4=>lo+v*U,5=>hi-v*U,6=>(lo+hi)/2+v*U,8=>lo+(hi-lo)*v/100,_=>(ax?k.x0+k.x1:k.z0+k.z1)/2.0+v*U};if(s[i]=='+'){j=++i;while(char.IsDigit(s[i])||s[i]=='.')i++;p+=Num(s.Substring(j,i-j))*U;}bool shy=s[i]=='~';if(shy)i++;p=Clamp(p,lo,Max(lo,hi));if(shy&&p>lo&&p<hi)p=Luecke(p,ax,q0,q1);i++;
    if(ax)Schnitt(s,ref i,x0,z0,p,z1);else Schnitt(s,ref i,x0,z0,x1,p);i++;if(ax)Schnitt(s,ref i,p,z0,x1,z1);else Schnitt(s,ref i,x0,p,x1,z1);i++;return;
   }
   bool exact=s[i]=='!';if(exact)i++;i++;int n=Max(1,(int)Round((hi-lo)/(v*U))),at=i;double from=lo;for(int m=0;m<n;m++){double e=lo+(hi-lo)*(m+1)/n;if(m<n-1&&!exact)e=Luecke(e,ax,q0,q1);i=at;if(ax)Schnitt(s,ref i,from,z0,e,z1);else Schnitt(s,ref i,x0,from,x1,e);from=e;}i++;
  }
  double Luecke(double p,bool ax,double q0,double q1)
  {
   double best=1e9,to=p;for(int d=0;d<=B(1.1);d++)for(int s=d==0?1:-1;s<2;s+=2){double c=d/(double)U;foreach(int e in new[]{-1,1})c+=Blick(p+s*d,ax,(q0+q1)/2,e,(q1-q0)/2+2);if(c<best-1e-6){best=c;to=p+s*d;}}return to;
  }
  double Blick(double p,bool ax,double from,int dir,double far){bool inn=false;int left=V(7,4,2,1);for(double t=0;t<far+left;t++){var(x,z)=blatt.P(ax?p:from+dir*t,ax?from+dir*t:p);if(Kt(x,z)==1){inn=true;left=V(7,4,2,1);continue;}if(!inn)continue;byte b=g.Get(x,py+B(1.5),z);if(b==G||b==Lt)return 3;if(b==F)return 0.6;if(b!=0)return 0;if(--left<0)return 3;}return 0;}
  bool[,]Gaenge(Blatt b,List<(int i,int j,bool ax,double at,double lo,double hi)>walls)
  {
   int nx=karte.GetLength(0),nz=karte.GetLength(1),h=V(6,3,2,1),far=V(14,7,4,2);var sum=new int[nx+1,nz+1];var gang=new bool[nx,nz];foreach(var r in raeume)if("cPYM".IndexOf(r.k)>=0){double st=b.Eben?1:0.7;for(double v=r.z0;v<Min(r.z1,r.z0+60*U);v+=st)for(double u=r.x0;u<r.x1;u+=st*b.Weit(v)){var(x,z)=b.P(u,v);if(Kt(x,z)==1)gang[x-mx,z-mz]=true;}}
   foreach(var q in walls)for(double c=q.lo;c<q.hi;c+=0.7*(q.ax?1:b.Weit(q.at)))for(double d=-V(3,2,1,1)/2.0-0.2;d<=V(3,2,1,1)/2.0+0.2;d+=0.7){var(x,z)=b.P(q.ax?q.at+d*b.Weit(c):c,q.ax?c:q.at+d);if(x>=mx&&z>=mz&&x<mx+nx&&z<mz+nz)gang[x-mx,z-mz]=false;}
   void Add(Func<int,int,bool>q){for(int i=0;i<nx;i++)for(int j=0;j<nz;j++)sum[i+1,j+1]=(q(i,j)?1:0)+sum[i,j+1]+sum[i+1,j]-sum[i,j];}int Sum(int i0,int j0,int i1,int j1)=>sum[i1,j1]-sum[i0,j1]-sum[i1,j0]+sum[i0,j0];Add((i,j)=>!gang[i,j]);
   var on=new byte[nx,nz];for(int i=h;i+h<=nx;i++)for(int j=h;j+h<=nz;j++)if(Sum(i-h,j-h,i+h,j+h)==0)on[i,j]=1;var go=new Stack<(int,int)>();bool any=false;
   for(int w0=0;w0<Min(wege0,ways.Count);w0++){var q=ways[w0];if(Abs(q.y-py)>2)continue;int a=q.x-shift-mx,c=q.z-mz,bi=-1,bj=0,best=far*far;for(int i=Max(0,a-far);i<Min(nx,a+far);i++)for(int j=Max(0,c-far);j<Min(nz,c+far);j++){int e=(i-a)*(i-a)+(j-c)*(j-c);if(on[i,j]>0&&e<best){best=e;bi=i;bj=j;}}if(bi<0)continue;any=true;if(on[bi,bj]==1){on[bi,bj]=2;go.Push((bi,bj));}}
   if(!any)return null;int all0=0,got0=0;while(go.Count>0){var(i,j)=go.Pop();foreach(var(a,c)in new[]{(i+1,j),(i-1,j),(i,j+1),(i,j-1)})if(a>=0&&c>=0&&a<nx&&c<nz&&on[a,c]==1){on[a,c]=2;go.Push((a,c));}}
   if(fluegel){foreach(byte q in on){if(q>0)all0++;if(q>1)got0++;}if(got0*3<all0)return null;}// a wing is entered over the corridor of the others
   Add((i,j)=>on[i,j]==2);for(int i=0;i<nx;i++)for(int j=0;j<nz;j++)gang[i,j]=Sum(Max(0,i-h),Max(0,j-h),Min(nx,i+h+1),Min(nz,j+h+1))>0;return gang;
  }
  int wege0=int.MaxValue;
  bool fluegel;
  readonly List<(int x,int z,int y)>fuss=new List<(int,int,int)>();
  bool Rand(Raum a,Raum b,out bool ax,out double at,out double lo,out double hi)
  {
   double round=blatt.r>0?2*PI*blatt.r:0;ax=true;at=0;bool Eq(double p,double q)=>Abs(p-q)<1;if(Eq(a.x1,b.x0))at=a.x1;else if(Eq(a.x0,b.x1))at=a.x0;else if(round>0&&Eq(a.x0+round,b.x1))at=b.x1;else if(round>0&&Eq(b.x0+round,a.x1))at=a.x1;else ax=false;if(ax){lo=Max(a.z0,b.z0);hi=Min(a.z1,b.z1);if(hi-lo>1)return true;ax=false;}
   lo=Max(a.x0,b.x0);hi=Min(a.x1,b.x1);if(Eq(a.z1,b.z0))at=a.z1;else if(Eq(a.z0,b.z1))at=a.z0;else return false;return hi-lo>1;
  }
  static int Lust(char a,char b)
  {
   if(b=='k'||b=='n'||b=='V'&&a!='c')return 0;if(a=='S'&&b=='S')return 1;if(a=='h')return b=='c'?9:b=='h'?8:b=='Y'?5:0;if(a=='W')return b=='h'?9:"BZHL".IndexOf(b)>=0?4:b=='c'?2:1;if(a=='K')return b=='h'?9:b=='L'?6:b=='c'?3:1;if("LBZH".IndexOf(a)>=0)return b=='h'?9:b=='c'?7:b=='Y'?5:b=='L'?4:b=='W'?0:1;return b=='c'?9:b=='Y'||b=='P'?7:b=='h'?6:b=='W'||b=='T'?0:3;
  }
  void Strich(bool ax,double at,double lo,double hi,double t,byte m)
  {
   double st=blatt.Eben?1:0.5;for(double s=lo+st/2;s<hi;s+=ax?st:st*blatt.Weit(at))for(double q=(st-t)/2;q<t/2;q+=st){var(x,z)=blatt.P(ax?at+q*blatt.Weit(s):s,ax?s:at+q);int i=x-mx,j=z-mz;if(i<0||j<0||i>=karte.GetLength(0)||j>=karte.GetLength(1))continue;byte was=karte[i,j];if(was==1||was>1&&(m==3||m==5))karte[i,j]=m;}
  }
  void Etage(string text,Blatt b,int no)
  {
   blatt=b;raeume.Clear();int i0=0;Schnitt(text,ref i0,b.x0,b.z0,b.x1,b.z1);int n=raeume.Count,w1=V(3,2,1,1),w2=b.Eben?V(2,1,1,1):V(2,2,1,1);double sp=B(0.25);
   foreach(var r in raeume){int c=0,all0=0,deep=0;double st=sp*(b.r>0?b.Weit((r.z0+Min(r.z1,r.z0+B(3)))/2):1);for(double u=r.x0+st/2;u<r.x1;u+=st){int d=0;for(double v=r.z0+sp/2;v<r.z1;v+=sp){all0++;var(x,z)=b.P(u,v);if(Kt(x,z)==1){c++;d++;}}deep=Max(deep,d);}r.far=deep*sp;double wide=(r.x1-r.x0)/U/(b.r>0?b.Weit(r.z0+r.far/2):1),least=Min(wide,r.far/U);if(c*sp*sp<1.2*U*U&&r.k!='c'&&r.k!='k')r.k='n';else if("OPHSDRMZY".IndexOf(r.k)>=0&&least<("HZ".IndexOf(r.k)>=0?1.65:1.9))r.k='c';else if("LBK".IndexOf(r.k)>=0&&least<1.4)r.k='h';}
   // a bath or a hall whose room had no space becomes corridor as well
   var lebt=new HashSet<Raum>(raeume.FindAll(r=>"LBKHZPOT".IndexOf(r.k)>=0));for(bool more=true;more;){more=false;foreach(var r in raeume)if("Wh".IndexOf(r.k)>=0&&!lebt.Contains(r)&&raeume.Exists(q=>lebt.Contains(q)&&Rand(r,q,out _,out _,out double lo,out double hi)&&hi-lo>B(0.8)))more=lebt.Add(r);}foreach(var r in raeume)if("Wh".IndexOf(r.k)>=0&&!lebt.Contains(r))r.k='c';
   var edge=new List<(int i,int j,bool ax,double at,double lo,double hi)>();for(int i=0;i<n;i++)for(int j=i+1;j<n;j++)if(raeume[i].k!='n'&&raeume[j].k!='n'&&raeume[i].k!='k'&&raeume[j].k!='k'&&Rand(raeume[i],raeume[j],out bool ax,out double at,out double lo,out double hi)){edge.Add((i,j,ax,at,lo,hi));if(raeume[i].k=='c'&&hi-lo>B(0.9))raeume[j].gang=true;if(raeume[j].k=='c'&&hi-lo>B(0.9))raeume[i].gang=true;}
   // doors: from the corridor on, the best pair first
   var on=new bool[n];for(int i=0;i<n;i++)on[i]=raeume[i].k=='c'||raeume[i].k=='S'&&b.Eben&&ways.Exists(q=>Abs(q.y-py)<3&&q.x-shift>raeume[i].x0&&q.x-shift<raeume[i].x1&&q.z>raeume[i].z0&&q.z<raeume[i].z1&&Kt(q.x-shift,q.z)==1);if(!Array.Exists(on,q=>q))for(int i=0;i<n;i++)on[i]=raeume[i].k=='h';if(!Array.Exists(on,q=>q)&&n>0)Beginn(on);bool Open(char p,char q)=>"cPYM".IndexOf(p)>=0&&"cPYM".IndexOf(q)>=0||p=='V'&&q=='V';var doors=new List<(int e,bool wide)>();
   // corridors nobody gets to are nooks with a door of their own
   var lauf=Gaenge(b,edge.FindAll(q=>!Open(raeume[q.i].k,raeume[q.j].k)));if(lauf!=null)foreach(var r in raeume)if(r.k=='c'){int got=0,sum=0;double st=b.Eben?2:1.4;for(double v=r.z0;v<Min(r.z1,r.z0+60*U);v+=st)for(double u=r.x0;u<r.x1;u+=st*b.Weit(v)){var(x,z)=b.P(u,v);if(Kt(x,z)!=1)continue;sum++;if(lauf[x-mx,z-mz])got++;}if(got*4<sum){on[raeume.IndexOf(r)]=false;r.k='Q';}}if(!Array.Exists(on,q=>q))Beginn(on);
   // what stands in the way of a door at c in this wall, both sides
   double Weg(int e,double c,double dw){var q=edge[e];double sum=0,k=q.ax?1:b.Weit(q.at),t=w1+1;foreach(double s in new[]{-0.42,0,0.42})foreach(int d in new[]{-1,1})foreach(double o in new[]{0.3,0.75}){double u=q.ax?q.at+d*(t/2+o*U)*b.Weit(c):c+s*dw*k,v=q.ax?c+s*dw:q.at+d*(t/2+o*U);var(x,z)=b.P(u,v);var side=((q.ax?raeume[q.i].x0:raeume[q.i].z0)>q.at-2)==d>0?raeume[q.i]:raeume[q.j];if(Kt(x,z)!=1||lauf!=null&&"cPYM".IndexOf(side.k)>=0&&!lauf[x-mx,z-mz])sum+=o<0.5?9:3;}return sum;}
   var eng=new double[edge.Count];for(int e=0;e<edge.Count;e++){var q=edge[e];char p1=raeume[q.i].k,p2=raeume[q.j].k;if(Open(p1,p2)||p1=='h'&&p2=='h')continue;double k=q.ax?1:b.Weit(q.at),least=1e9;for(double c=q.lo+(B(0.5)+1)*k;c<=q.hi-(B(0.5)+1)*k&&least>0;c+=V(3,2,1,1)*k)least=Min(least,Weg(e,c,B(1)));eng[e]=least>1e8?Weg(e,(q.lo+q.hi)/2,B(1)):least;}
   for(int pass=0;pass<3;pass++)for(;;){double top=0;int pick=-1,who=0;for(int e=0;e<edge.Count;e++){var q=edge[e];if(on[q.i]==on[q.j]||pass<2&&eng[e]>8)continue;int i=on[q.i]?q.j:q.i,j=on[q.i]?q.i:q.j;double len=(q.hi-q.lo)/(q.ax?1:b.Weit(q.at));bool hc=raeume[i].k=='h'&&raeume[j].k=='c';if(len<B(Open(raeume[i].k,raeume[j].k)||raeume[i].k=='h'&&raeume[j].k=='h'?0.8:hc?1:pass>0?1.1:1.35))continue;double v=Lust(raeume[i].k,raeume[j].k)*10+Min(3,len/U);if(pass==2&&v<10&&raeume[i].k=='h'&&"LBKHZ".IndexOf(raeume[j].k)>=0)v+=10;if(v>top+1e-9&&v>=10){top=v;pick=e;who=i;}}if(pick<0)break;on[who]=true;if(pass==2&&eng[pick]>8&&raeume[who].k=='h')raeume[who].k='c';raeume[who].to=edge[pick].i==who?edge[pick].j:edge[pick].i;char a1=raeume[who].k,a2=raeume[raeume[who].to].k;if(!Open(a1,a2))doors.Add((pick,a1=='K'&&a2=='L'||a1=='R'&&a2=='c'||a1=='h'&&a2=='h'&&!(raeume[who].gang&&raeume[raeume[who].to].gang)));}
   foreach(var r in raeume)if(r.k=='Y'&&b.Eben)for(double v=r.z0;v<r.z1;v+=B(0.8))ways.Add(((int)((r.x0+r.x1)/2)+shift,(int)v,py));// the way through a lobby
   // the border between a lobby and its corridor stays free
   foreach(var q in edge)if(Open(raeume[q.i].k,raeume[q.j].k)&&(raeume[q.i].k=='Y'?raeume[q.j].k=='c':raeume[q.j].k=='Y'&&raeume[q.i].k=='c')){double st=B(1.3)*(q.ax?1:b.Weit(q.at));for(double c=q.lo+st/2;c<q.hi;c+=st){var(x,z)=b.P(q.ax?q.at:c,q.ax?c:q.at);if(Kt(x,z)==1)ways.Add((x+shift,z,py));}}
   foreach(var(i,j,ax,at,lo,hi)in edge){char p=raeume[i].k,q=raeume[j].k;if(Open(p,q)||p=='h'&&q=='h'&&!(raeume[i].gang&&raeume[j].gang))continue;bool gang=p=='c'||q=='c'||p=='P'||q=='P'||p=='Y'||q=='Y';int t=gang||p=='h'&&q=='h'?w1:w2;Strich(ax,at,lo-t/2.0,hi+t/2.0,t,p=='V'||q=='V'||glasig&&gang&&"ODR".IndexOf(p=='c'||p=='P'?q:p)>=0?(byte)4:(byte)2);}
   foreach(var(e,wide)in doors)
   {
    var(i,j,ax,at,lo,hi)=edge[e];double k=ax?1:b.Weit(at),len=(hi-lo)/k,dw=wide?Min(len-B(0.4),B(2.4)):B(1),m=(lo+hi)/2,t=w1+1;if(dw<B(0.8))continue;var from=raeume[i].to==j?raeume[j]:raeume[i];double fc=ax?(from.z0+Min(from.z1,from.z0+from.far))/2:(from.x0+from.x1)/2,want=len<B(2.4)||wide?m:fc<m?lo+(dw/2+B(0.45))*k:hi-(dw/2+B(0.45))*k,best=1e9,pos=m;
    for(double c=lo+(dw/2+1)*k;c<=hi-(dw/2+1)*k;c+=V(2,1,1,1)*k){var(hx,hz)=b.P(ax?at:c,ax?c:at);double cost=Abs(c-want)/U,near=5;foreach(var q in fuss)if(Abs(q.y-py)<3)near=Min(near,Sqrt(Sq(q.x-hx)+Sq(q.z-hz))/U);if(near<5)cost=cost*0.1+near;cost+=Weg(e,c,dw);if(cost<best){best=cost;pos=c;}}
    Strich(ax,at,pos-dw/2*k,pos+dw/2*k,t,3);if(Q==0&&b.Eben)foreach(double c in new[]{pos-dw/2-1,pos+dw/2})Strich(ax,at,c,c+1,t-1,5);foreach(double d0 in new[]{-0.6,0,0.6}){var side=((ax?raeume[i].x0:raeume[i].z0)>at-2)==d0>0?raeume[i]:raeume[j];double d=side.k=='W'?d0/2:side.k=='K'?d0*0.7:d0;var(x,z)=b.P(ax?at+d*U*b.Weit(pos):pos,ax?pos:at+d*U);ways.Add((x+shift,z,py));}
   }
   int nx=karte.GetLength(0),nz=karte.GetLength(1),yd=Min(py+B(2.15),py+ph);void Col(int x,int z,int ya,int yb,byte c){if(yb<=ya)return;if(g.Get(x,ya,z)==0&&g.Get(x,yb-1,z)==0&&g.Get(x,(ya+yb)/2,z)==0)g.Box(x,ya,z,x+1,yb,z+1,c);else for(int y=ya;y<yb;y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,c);}
   for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){byte m=karte[i,j];if(m<2)continue;int x=i+mx,z=j+mz;if(m==2)for(int y=py,yo=Decke(x,z);y<yo;y++){if(g.Get(x,y,z)==0)g.Set(x,y,z,Fusuma(x+z,y-py));}else if(m==5){Col(x,z,py,yd,W2);Col(x,z,yd,Decke(x,z),L);}else{if(m==4){bool bar=((x+z)%B(1.5)+B(1.5))%B(1.5)<V(2,1,1,1);Col(x,z,py,py+V(3,2,1,1),M);Col(x,z,py+V(3,2,1,1),yd,bar?M:G);}Col(x,z,yd,Decke(x,z),m==4?M:L);if(Q==0&&b.Eben&&m==3&&yd<py+ph)g.Set(x,yd,z,W2);}}
   // floors: boards in flats, carpet in offices, stone in halls
   foreach(var r in raeume){byte f="LBHZhKW".IndexOf(r.k)>=0?W:"OPD".IndexOf(r.k)>=0?Ma("Andesite"):"YRM".IndexOf(r.k)>=0?P2:"cSXTQP".IndexOf(r.k)>=0?W:"RYM".IndexOf(r.k)>=0?W:(byte)0;if(f==0)continue;double st=b.Eben?1:0.6;for(double v=r.z0+st/2;v<(b.r>0?Min(r.z1,r.z0+r.far+U):r.z1);v+=st)for(double u=r.x0+st/2;u<r.x1;u+=st*b.Weit(v)){var(x,z)=b.P(u,v);if(Kt(x,z)!=0&&g.Get(x,py-1,z)!=0)g.Set(x,py-1,z,f);}}
   if(roomsK>0)return;for(int i=0;i<n;i++){var r=raeume[i];if("khnV".IndexOf(r.k)>=0)continue;double mv=b.r>0||!b.Eben?r.z0+r.far/2:(r.z0+r.z1)/2;Einrichten(r,(r.x0+r.x1)/2,mv,no*31+i*7);}
  }
  void Einrichten(Raum r,double u,double v,int no)
  {
   if(r.k=='c'){if(Q>0||!blatt.Eben)return;bool ax=r.x1-r.x0>r.z1-r.z0;double len=ax?r.x1-r.x0:r.z1-r.z0;int m=Max(1,(int)(len/B(4)));for(int i=0;i<m;i++)Lampe((int)(ax?r.x0+(2*i+1)*len/(2*m):u),(int)(ax?v:r.z0+(2*i+1)*len/(2*m)),py+ph);return;}
   if(r.k=='P'){Grossraum(r,no);return;}
   // the floor of the room itself
   int fx0=1<<28,fz0=fx0,fx1=-fx0,fz1=-fx0;bool[,]into=null;for(int pass=0;pass<2;pass++){if(pass>0){if(fx1<fx0)return;into=new bool[fx1-fx0+1,fz1-fz0+1];}double st=blatt.Eben?1:0.7;for(double b0=r.z0;b0<Min(r.z1,r.z0+(blatt.r>0?r.far+U:60*U));b0+=st)for(double a0=r.x0;a0<r.x1;a0+=st*blatt.Weit(b0)){var(x,z)=blatt.P(a0,b0);if(Kt(x,z)!=1)continue;if(pass==0){fx0=Min(fx0,x);fx1=Max(fx1,x);fz0=Min(fz0,z);fz1=Max(fz1,z);}else into[x-fx0,z-fz0]=true;}}
   bool In(int x,int z)=>x>=fx0&&z>=fz0&&x<=fx1&&z<=fz1&&into[x-fx0,z-fz0];
   int X0=0,X1=0,Z0=0,Z1=0;double most0=0,deep=Min(r.z1-r.z0,r.far);
   for(int q=0;q<9;q++)
   {
    int e=new[]{4,3,5,1,7,0,2,6,8}[q];if(q>0&&most0>0.6*(r.x1-r.x0)/blatt.Weit(v)*deep)break;var(sx,sz)=blatt.P(q==0?u:r.x0+(r.x1-r.x0)*(0.2+0.3*(e%3)),q==0?v:r.z0+(r.z1-r.z0)*(0.2+0.3*(e/3)));if(!In(sx,sz))continue;int x0=sx,x1=sx+1,z0=sz,z1=sz+1;bool fx=true,fz=true,gx=true,gz=true;bool Line(int a0,int b0,int a1,int b1){for(int x=a0;x<a1;x++)for(int z=b0;z<b1;z++)if(!In(x,z))return false;return true;}
    while(fx||fz||gx||gz){if(fx){if(Line(x0-1,z0,x0,z1))x0--;else fx=false;}if(gx){if(Line(x1,z0,x1+1,z1))x1++;else gx=false;}if(fz){if(Line(x0,z0-1,x1,z0))z0--;else fz=false;}if(gz){if(Line(x0,z1,x1,z1+1))z1++;else gz=false;}}double m=(x1-x0)*(double)(z1-z0)*(Min(x1-x0,z1-z0)<B(1.6)?0.4:1);if(m>most0){most0=m;(X0,X1,Z0,Z1)=(x0,x1,z0,z1);}
   }
   if(most0==0)return;
   offenK=!blatt.Eben;Stellen(X0,Z0,X1,Z1,py,ph,r.k,no,into,fx0,fz0);offenK=false;
  }
  void Lampe(int x,int z,int yl){if(g.Get(x,yl,z)!=0&&g.Get(x,yl-B(0.6),z)==0)Drum(g,x+0.5,z+0.5,yl-1,yl,4,0,0,Lt);}
  void Grossraum(Raum r,int no)
  {
   int sx=B(2.4),sz=B(3.7);(int ax,int az)=blatt.P(r.x0,r.z0);(int bx,int bz)=blatt.P(r.x1,r.z1);if(!blatt.Eben){double e=blatt.r>0?blatt.z1:Max(blatt.x1-blatt.x0,blatt.z1-blatt.z0);ax=(int)(blatt.ox-e);bx=(int)(blatt.ox+e);az=(int)(blatt.oz-e);bz=(int)(blatt.oz+e);}if(ax>bx)(ax,bx)=(bx,ax);if(az>bz)(az,bz)=(bz,az);bool turn=bz-az<sz*1.05&&bx-ax>bz-az;if(turn)(sx,sz)=(sz,sx);int cx=Max(1,(bx-ax)/sx),cz=Max(1,(bz-az)/sz);
   for(int i=0;i<cx;i++)for(int j=0;j<cz;j++)
    {
     int x=ax+(2*i+1)*(bx-ax)/(2*cx),z=az+(2*j+1)*(bz-az)/(2*cz);if(!blatt.Eben){double du=x-blatt.ox,dv=z-blatt.oz,u,v;if(blatt.r>0){v=Sqrt(du*du+dv*dv);u=Atan2(du,-dv)-blatt.an;u*=blatt.r;while(u<r.x0)u+=2*PI*blatt.r;while(u>r.x1&&u-2*PI*blatt.r>=r.x0)u-=2*PI*blatt.r;}else{double c=Cos(blatt.an),s=Sin(blatt.an);u=du*c+dv*s;v=-du*s+dv*c;}if(u<r.x0||u>r.x1||v<r.z0||v>r.z1)continue;}
     bool two=true;foreach(int s in new[]{0,2}){var w=g.At(x,0,z,turn?s+1:s);if(!Frei(w,-B(0.95),B(0.95),0,B(1.6),py,B(1.6)))two=false;}if(!two){var w=g.At(x,0,z,turn?1:0);if(Hash01(i,j,no)<0.4&&Frei(w,-B(0.7),B(0.7),-B(0.7),B(0.7),py,B(1.5)))Stell(w,0,py,"plant",ph,false,no);continue;}
     foreach(int s in new[]{0,2})Stell(g.At(x,0,z,turn?s+1:s),0,py,"desk",ph,false,no+i*5+j+s);var m=g.At(x,0,z,turn?1:0);m.Box(-B(0.85),py+V(12,6,0,0),0,B(0.85),py+V(20,10,0,0),1,C2);Lampe(x,z,py+ph);
    }
  }
  Func<Blatt,string>anders;
  void Innen(Mass m,int lev,string s,int ox=0,int oz=0){if(Q>1||roomsK>1)return;py=m.ys[lev];ph=m.ys[lev+1]-Slab-py;kerne=new List<Kern>();wege0=ways.Count;Flut((m.x0+m.x1)/2+ox,(m.z0+m.z1)/2+oz);Sperren();Etage(s,new Blatt{x0=m.x0+m.th,z0=m.z0+m.th,x1=m.x1-m.th,z1=m.z1-m.th},lev);}
  const string Ring="ze(c,zf(xa(c,xb(k,c)),c))";// a corridor round a core
  // ---- plans for the storeys of boxes: a line of text for each, stairs where the plan has room for them ----
  readonly Dictionary<(Mass,int),string>plaene=new Dictionary<(Mass,int),string>();readonly Dictionary<Mass,(double x0,double z0,double x1,double z1)>stiegen=new Dictionary<Mass,(double,double,double,double)>();
  void Grund(Mass m,params string[]s){for(int i=0;i<m.N;i++){string t=s[Min(i,s.Length-1)];if(t!="")plaene[(m,i)]=t;}}
  void Stiege(Mass m,double x0,double z0,double x1,double z1)=>stiegen[m]=(x0,z0,x1,z1);
  List<(int x0,int z0,int x1,int z1)>Flure(Mass m,int lev)
  {
   if(lev<0||lev>=m.N||!plaene.TryGetValue((m,lev),out var s)||roomsK>1)return null;py=m.ys[lev];ph=m.ys[lev+1]-Slab-py;kerne=new List<Kern>();Flut((m.x0+m.x1)/2,(m.z0+m.z1)/2);blatt=new Blatt{x0=m.x0+m.th,z0=m.z0+m.th,x1=m.x1-m.th,z1=m.z1-m.th};raeume.Clear();int i0=0;Schnitt(s,ref i0,blatt.x0,blatt.z0,blatt.x1,blatt.z1);int e=V(2,1,1,1);var l=new List<(int x0,int z0,int x1,int z1)>();raeume.Sort((p,q)=>{int Rang(char k)=>k=='c'?0:"KIYXAGVSRPQD".IndexOf(k)>=0?1:2;int d=Rang(p.k).CompareTo(Rang(q.k));return d!=0?d:((q.x1-q.x0)*(q.z1-q.z0)).CompareTo((p.x1-p.x0)*(p.z1-p.z0));});foreach(var r in raeume)if("nkV".IndexOf(r.k)<0)l.Add(((int)r.x0+(r.x0>blatt.x0?e:0),(int)r.z0+(r.z0>blatt.z0?e:0),(int)r.x1-(r.x1<blatt.x1?e:0),(int)r.z1-(r.z1<blatt.z1?e:0)));return l;
  }
  List<(int x0,int z0,int x1,int z1)>Ueber(List<(int x0,int z0,int x1,int z1)>a0,List<(int x0,int z0,int x1,int z1)>b0){if(a0==null||b0==null)return a0??b0;var l=new List<(int x0,int z0,int x1,int z1)>();foreach(var p in a0)foreach(var q in b0){var r=(x0:Max(p.x0,q.x0),z0:Max(p.z0,q.z0),x1:Min(p.x1,q.x1),z1:Min(p.z1,q.z1));if(r.x1-r.x0>=B(1.4)&&r.z1-r.z0>=B(1.4))l.Add(r);}return l;}
  (int,int,int,int)?Auf(Mass m,int i,List<(int,int,int,int)>l,int art=0){int t=m.th;if(stiegen.TryGetValue(m,out var q)){var r=Aufgang(Max(m.x0+t,X(q.x0)),Max(m.z0+t,X(q.z0)),Min(m.x1-t,X(q.x1)),Min(m.z1-t,X(q.z1)),m.ys[i],m.ys[i+1],l,null,-1,art);if(r!=null)return r;}var s=Auf0(m,i,m.ys[i+1],l,art,Flure(m,i+1));if(s!=null||art<2||!plaene.Remove((m,i))&!plaene.Remove((m,i+1)))return s;return Aufgang(m.x0+t,m.z0+t,m.x1-t,m.z1-t,m.ys[i],m.ys[i+1],l)??Aufgang(m.x0+t,m.z0+t,m.x1-t,m.z1-t,m.ys[i],m.ys[i+1],l,null,-1,2);}
  (int,int,int,int)?Not1(Mass m,Mass o,List<(int,int,int,int)>l){if(!plaene.Remove((m,m.N-1))&!plaene.Remove((o,0))&!stiegen.Remove(o))return null;int x0=Max(m.x0+m.th,o.x0+o.th),x1=Min(m.x1-m.th,o.x1-o.th),z0=Max(m.z0+m.th,o.z0+o.th),z1=Min(m.z1-m.th,o.z1-o.th);return Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],l,m)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],l,m,-1,2);}
  (int,int,int,int)?Auf0(Mass m,int i,int yb,List<(int,int,int,int)>l,int art,List<(int x0,int z0,int x1,int z1)>oben=null){int t=m.th;var c=Ueber(Flure(m,i),oben);if(c!=null){for(int wild=art;wild<3;wild++)foreach(var q in c){var r=Aufgang(q.x0,q.z0,q.x1,q.z1,m.ys[i],yb,l,null,-1,wild);if(r!=null)return r;}return null;}return Aufgang(m.x0+t,m.z0+t,m.x1-t,m.z1-t,m.ys[i],yb,l,null,-1,art);}
  void Enge(Mass m,Mass o,ref int x0,ref int z0,ref int x1,ref int z1){if(stiegen.TryGetValue(o,out var q)){x0=Max(x0,X(q.x0));x1=Min(x1,X(q.x1));z0=Max(z0,X(q.z0));z1=Min(z1,X(q.z1));return;}var c=Ueber(Flure(m,m.N-1),Flure(o,0));if(c==null)return;foreach(var r in c){int a0=Max(x0,r.x0),a1=Min(x1,r.x1),b0=Max(z0,r.z0),b1=Min(z1,r.z1);if(a1-a0<B(1.5)||b1-b0<B(1.5)||Max(a1-a0,b1-b0)<B(3))continue;(x0,z0,x1,z1)=(a0,b0,a1,b1);return;}}
  bool Geplant(Mass m,int i){if(!plaene.TryGetValue((m,i),out var s)||roomsK>1)return false;jetzt=m;Innen(m,i,s);jetzt=null;return true;}
  void Pforte(Mass p,Mass q,double at)=>pforten.Add((p,q,X(at)));
  readonly List<(Mass,Mass,int)>pforten=new List<(Mass,Mass,int)>();
  int Pf0(Mass p,Mass q,int usual,int lo,int hi,int wd){foreach(var(a0,b0,x)in pforten)if(a0==p&&b0==q||a0==q&&b0==p)return Clamp(x,lo+wd/2,Max(lo+wd/2,hi-wd+wd/2));return usual;}
  void Beginn(bool[]on){int best=-1;double most0=-1;for(int i=0;i<raeume.Count;i++){var r=raeume[i];if("nkV".IndexOf(r.k)>=0)continue;double s=r.k=='Y'?2:r.k=='c'||r.k=='Q'?1:0;foreach(var q in ways)if(Abs(q.y-py)<3&&q.x-shift>r.x0&&q.x-shift<r.x1&&q.z>r.z0&&q.z<r.z1){s+=3;break;}if(jetzt!=null&&jetzt==allein&&s>=3)on[i]=true;if(s>most0){most0=s;best=i;}}if(best>=0)on[best]=true;}
  Mass allein,jetzt;
  void Durch(Mass p,Mass q,double at,int lev=0,double wide=1.2)=>Do(6,()=>{if(Q>1||roomsK>2)return;var(f,b)=p.z1<=q.z0+2?(p,q):(q,p);int c=X(at),hw=B(wide/2),y=Max(f.ys[Min(lev,f.N-1)],b.ys[0]),h=Min(B(2.2),Min(f.ys[Min(lev,f.N-1)+1],b.ys[1])-Slab-y-2);g.Box(c-hw,y,f.z1-f.th,c+hw,y+h,b.z0+b.th,0);for(int x=c-hw;x<c+hw;x++)for(int z=f.z1-f.th;z<b.z0+b.th;z++)if(g.Get(x,y-1,z)==0)g.Set(x,y-1,z,Fl);foreach(int d in new[]{-B(1.2),0,B(1.2)})ways.Add((c+shift,f.z1+d,y));});
  int Decke(int x,int z){int y=py+ph,far=y+B(2.4);while(y<far&&g.Get(x,y,z)==0)y++;return y<far?y:py+ph;}
  void Sperren(){void Zu(int x,int z){x-=mx;z-=mz;if(x>=0&&z>=0&&x<karte.GetLength(0)&&z<karte.GetLength(1))karte[x,z]=0;}foreach(var q in spindel)if(q.y>py+B(1)&&q.y<py+ph+B(4)&&!spindel.Exists(o=>o.x==q.x&&o.z==q.z&&o.y>py+B(1)&&o.y<q.y))for(int x=-q.r;x<q.r;x++)for(int z=-q.r;z<q.r;z++)if(Sq(x+0.5)+Sq(z+0.5)<q.r*q.r)Zu(q.x+x,q.z+z);foreach(var q in fluege)if(Abs(q.y-py)<3)for(int x=q.x0;x<=q.x1;x++)for(int z=q.z0;z<=q.z1;z++)Zu(x-shift,z);}
  // ---- roofs of Japan: every roof is a field of heights that hollows towards its eaves; where roofs of one level meet the higher one shows and the valleys come by themselves ----
  const int None=int.MinValue;
  sealed class Yane{public Mass m,an;public int ax,az,bx,bz,kd,zu,gi,vo,ov,oe,y,no,grp,th,art,cap=-1,first=-1,vorn;public bool lx;public double half,pitch,bend,up;public byte c,c2,c3;}
  readonly List<Yane>yane=new List<Yane>();
  byte E,Pa,Dk;int artK,upK0=100,endK=-1,wappen=1;
  static double Sag(double e,double half,double pitch,double bend)=>pitch*e*(1-bend+bend*e/Max(1,half));
  static void Lage(Yane r,int x,int z,out int du,out int dv){const int far=99999;int dx=Min((r.zu&2)!=0?far:x-r.ax,(r.zu&8)!=0?far:r.bx-1-x),dz=Min((r.zu&1)!=0?far:z-r.az,(r.zu&4)!=0?far:r.bz-1-z);(du,dv)=r.lx?(dx,dz):(dz,dx);}
  int Dh(Yane r,int x,int z)
  {
   if(x<r.ax||z<r.az||x>=r.bx||z>=r.bz)return None;var o=r.an;if(o!=null&&x>=o.x0&&x<o.x1&&z>=o.z0&&z<o.z1)return None;Lage(r,x,z,out int du,out int dv);int b=r.y+r.th;
   if(r.kd==4){double q=Min(1,(dv+0.5)/r.half),rise=r.pitch*r.half;return b+(int)Round(rise*(q<0.16?0.12*(1-q/0.16):0.5-0.5*Cos(PI*Pow((q-0.16)/0.84,0.68))));}
   int e=r.kd==0||r.kd==3?dv:r.kd==1?du<r.gi?Min(du,dv):dv:Min(du,dv);double lift=0;if(r.up>0&&r.kd!=3){int mx=Max(du,dv),mn=Min(du,dv),reach=(int)Min(U*5,Min(r.bx-r.ax,r.bz-r.az)/2.0);if(r.kd==0){if(du<reach&&dv<r.half)lift=r.up*0.5*Sq(1-du/(double)reach);}else if(mx<reach&&mn<r.half)lift=r.up*Sq(1-mx/(double)reach)*(1-mn/r.half);}
   double s=Sag(e,r.half,r.pitch,r.bend)-Sag(r.ov,r.half,r.pitch,r.bend);int t=b+(int)Round(s+lift);return r.cap>=0&&t>r.cap?r.cap:t;
  }
  static bool Unten(Yane r,int x,int z){if(x<r.ax||z<r.az||x>=r.bx||z>=r.bz)return false;Lage(r,x,z,out int du,out int dv);return dv>=r.ov&&du>=(r.m==null?r.vo:r.oe);}
  bool Weg(Yane r,int x,int z,int t)
  {
   foreach(var q in yane)if(q!=r&&q.grp==r.grp){if(r.kd!=5&&!Unten(q,x,z))continue;int o=Dh(q,x,z);if(o!=None&&(o>t||o==t&&q.no<r.no))return true;}
   foreach(var o in all)if(o!=r.m&&o.hollow&&t-1>o.low&&t-1<o.Y1&&x>=o.x0&&x<o.x1&&z>=o.z0&&z<o.z1)return true;return false;
  }
  int Dicke(int art)=>art==2?V(14,7,3,2):art>3?V(6,3,1,1):V(8,4,2,1);
  Yane Dach1(Mass m,char kd,double pitch=0.62,double over=1.3,double ends=-1,int into=0,double gi=0.3,int axis=0)
  {
   if(roofK>0&&"kiyh".IndexOf(kd)>=0)kd="kiyh"[roofK-1];bool near=into==1||into==-1||into==2||into==-2,lx=axis>0?axis==1:into==2||into==-2||into==4||into==-4||into==0&&m.x1-m.x0>=m.z1-m.z0;int art=artK,ov=Max(1,(int)Round(B(over)*eaveK/100.0)),oe=kd=='i'||kd=='y'||kd=='h'?ov:ends<0?Max(1,ov*3/4):Max(Q<2?1:0,(int)Round(B(ends)*eaveK/100.0));if(Q>1)ov=Min(ov,V(0,0,6,3));
   var r=new Yane{m=m,kd=kd=='k'?0:kd=='i'?1:kd=='w'?4:"fbrl".IndexOf(kd)>=0?3:2,lx=lx,ov=ov,oe=oe,y=m.Y1,no=yane.Count,th=Dicke(art),art=art,pitch=pitch*pitchK/100.0,bend=art==2?0.06:art==4?0:kd=='w'?0:0.3,up=art==2||art==4||kd=='w'?0:upK0*Vd(7,3.5,1.2,0.6)/100,c=R,c2=R2,c3=R3};
   int ex=lx?oe:ov,ez=lx?ov:oe;r.ax=m.x0-ex;r.bx=m.x1+ex;r.az=m.z0-ez;r.bz=m.z1+ez;if(r.kd==3){r.lx=kd=='f'||kd=='b';ex=r.lx?oe:ov;ez=r.lx?ov:oe;r.ax=m.x0-ex;r.bx=m.x1+ex;r.az=m.z0-ez;r.bz=m.z1+ez;r.zu=kd=='f'?4:kd=='b'?1:kd=='r'?8:2;r.half=r.lx?r.bz-r.az:r.bx-r.ax;r.bend=0.12;r.up=0;}
   else
   {
    int side=into switch{1=>4,3=>4,-1=>1,-3=>1,2=>8,4=>8,-2=>2,-4=>2,_=>0};r.zu=side;Mass p=null;if(near){int w=0;foreach(var o in all)if(o!=m&&o.hollow){bool touch=into==1?Abs(o.z0-m.z1)<3:into==-1?Abs(o.z1-m.z0)<3:into==2?Abs(o.x0-m.x1)<3:Abs(o.x1-m.x0)<3;int q=lx?Min(o.z1,m.z1)-Max(o.z0,m.z0):Min(o.x1,m.x1)-Max(o.x0,m.x0);if(touch&&q>w&&Abs(o.Y1-m.Y1)<B(1.4)){w=q;p=o;}}}
    if(side==4)r.bz=p!=null?(p.z0+p.z1)/2:m.z1;else if(side==1)r.az=p!=null?(p.z0+p.z1)/2:m.z0;else if(side==8)r.bx=p!=null?(p.x0+p.x1)/2:m.x1;else if(side==2)r.ax=p!=null?(p.x0+p.x1)/2:m.x0;r.half=(lx?r.bz-r.az:r.bx-r.ax)/2.0;
   }
   r.gi=Max(r.ov+Max(1,B(gi)),Q>1?2:0);if(r.gi>r.half*0.8)r.gi=Max(1,(int)(r.half*0.8));r.vo=Min(r.gi-1,V(13,7,2,1));m.roof=(x,z)=>Dh(r,x,z);m.flat=false;m.ridgeX=r.lx;Reihe(r);return r;
  }
  void Reihe(Yane r){r.grp=-1;foreach(var q in yane)if(Abs(q.y-r.y)<=V(3,2,1,1)&&(q.kd==5)==(r.kd==5))r.grp=q.grp;if(r.grp<0)r.grp=yane.Count;if(yane.Count==0)Do(2,Decken);r.no=yane.Count;yane.Add(r);}
  Yane Saum(Mass m,int y,double over=1.3,double pitch=0.5,Mass o=null,string zu="",int cap=-1)
  {
   int ov=Max(1,(int)Round(B(over)*eaveK/100.0)),z=0;if(Q>1)ov=Min(ov,V(0,0,6,3));foreach(char c in zu)z|=c=='f'?1:c=='r'?2:c=='b'?4:c=='l'?8:0;o??=m;int inn=Max(Max(o.x0-m.x0,m.x1-o.x1),Max(o.z0-m.z0,m.z1-o.z1));int art=artK==2?3:artK;
   var r=new Yane{m=m,an=o,kd=5,lx=true,ov=ov,oe=ov,y=y,th=Dicke(art),art=art,pitch=pitch*pitchK/100.0,bend=0.22,up=art==4?0:upK0*Vd(6,3,1,0.5)/100,half=ov+inn+1,zu=z,cap=cap,c=artK==2?W2:R,c2=artK==2?W:R2,c3=artK==2?W2:R3};
   r.ax=m.x0-((z&2)!=0?0:ov);r.bx=m.x1+((z&8)!=0?0:ov);r.az=m.z0-((z&1)!=0?0:ov);r.bz=m.z1+((z&4)!=0?0:ov);Reihe(r);return r;
  }
  Yane Zwerch(Yane p,int s,double at,double wide,bool waved=false,double out0=0.5,double pitch=0.95)
  {
   int c=X(at),hw=Max(2,B(wide/2)),o=B(out0);var m=p.m;bool z=s%2==0;int front=s==0?m.z0-o:s==2?m.z1+o:s==1?m.x0-o:m.x1+o,mid=z?(p.az+p.bz)/2:(p.ax+p.bx)/2;int low=Dh(p,z?c:front,z?front:c);if(low==None)low=m.Y1+p.th;
   var r=new Yane{m=null,kd=waved?4:0,lx=!z,art=p.art,th=Max(1,p.th*3/4),y=0,pitch=waved?0.62:pitch,bend=0.2,half=hw,c=p.c,c2=p.c2,c3=p.c3,vorn=s+1,no=yane.Count,grp=p.grp};r.y=low-r.th-V(2,1,1,0);r.vo=V(9,5,2,1);r.ov=V(3,2,1,1);r.oe=r.vo;r.ax=z?c-hw:Min(front,mid);r.bx=z?c+hw:Max(front,mid);r.az=z?Min(front,mid):c-hw;r.bz=z?Max(front,mid):c+hw;r.zu=s==0?4:s==2?1:s==1?8:2;yane.Add(r);return r;
  }
  (int up,byte c)Ziegel(Yane r,int x,int z,int du,int dv,int t)
  {
   bool hip=r.kd==2||r.kd==5||r.kd==1&&du<r.gi,fall=hip&&du<dv;int e=hip?Min(du,dv):dv,hw=V(4,2,1,1);if(r.cap>=0&&t>=r.cap)return(0,((z+4096)/V(4,2,1,1)&1)==0?W:Like(W));int a2=Abs(r.lx!=fall?2*x+1-r.ax-r.bx:2*z+1-r.az-r.bz),k=(a2+V(4,2,0,0))/2;
   if(r.art<2&&hip&&Abs(du-dv)<hw)return(V(6,3,1,1)+(Max(du,dv)<V(9,5,2,1)?V(3,2,1,0):0),Q>1?r.c2:du==dv?r.c:r.c2);
   switch(r.art)
   {
    case 0:{if(Q>1)return(0,a2/2%2==0?r.c3:r.c);int p=V(8,4,1,1),q=k%p;bool rib=q<p/2,joint=e%V(6,4,1,1)==V(5,3,0,0);if(e<V(2,1,0,0))return(rib?V(2,1,0,0)+(Q==0&&q>0&&q<3?1:0):0,r.c2);return rib?(V(2,1,0,0)+(Q==0&&q>0&&q<3?1:0),joint?r.c:r.c2):(0,joint?r.c3:r.c);}
    case 1:{if(Q>1)return(0,(a2/2+e/2)%2==0?r.c3:r.c);int p=V(6,3,1,1),q=k%p,row=V(7,4,1,1);return(q<V(2,1,0,0)?1:0,e%row==row-1?r.c3:q<V(2,1,0,0)?r.c2:r.c);}
    case 2:{double h=Hash01(a2/V(5,3,2,2)+(fall?700:0),e/V(9,5,2,2)+(x+z)%2,seed);return(0,h<0.2?r.c2:h>0.86?r.c3:r.c);}
    case 3:{int row=V(6,3,2,2),i=e/row;if(Q>1)return(0,i%2==0?r.c:r.c2);if(e%row==row-1)return(0,r.c3);return(0,Hash01((a2/2+i*7)/V(5,3,2,2),i,seed)<0.22?r.c2:r.c);}
    case 4:{int bt=V(20,10,5,3),p=V(7,4,2,2);if(e%bt<V(2,1,1,1)&&e>2)return(V(2,1,0,0),W2);return(0,k%p==0?r.c3:k/p%3==0?r.c2:r.c);}
    default:{int p=V(9,5,3,3);return k%p==0?(V(1,1,0,0),Q>1?r.c2:r.c):(0,r.c);}
   }
  }
  void Decken()
  {
   int tl=V(3,2,1,1),bb=V(8,4,1,1),bt=V(3,2,1,1),ra=V(12,6,0,0),rw=V(4,2,0,0),rd=V(4,2,0,0);foreach(var r in yane)
   {
    int nx=r.bx-r.ax,nz=r.bz-r.az;var h=new int[nx+2,nz+2];for(int i=0;i<nx+2;i++)for(int j=0;j<nz+2;j++)h[i,j]=Dh(r,r.ax+i-1,r.az+j-1);
    for(int i=1;i<=nx;i++)for(int j=1;j<=nz;j++)
     {
      int t=h[i,j];if(t==None)continue;int x=r.ax+i-1,z=r.az+j-1,near=t;if(Weg(r,x,z,t))continue;void N(int v){if(v!=None)near=Min(near,v);}N(h[i-1,j]);N(h[i+1,j]);N(h[i,j-1]);N(h[i,j+1]);Lage(r,x,z,out int du,out int dv);if(r.kd==1&&du==r.gi)near=Min(t,Min(near,Dh(r,r.lx?x:x+(x>(r.ax+r.bx)/2?1:-1),r.lx?z+(z>(r.az+r.bz)/2?1:-1):z)));
      if(r.kd==1&&du>=r.gi&&t-near>r.th)near=t;int lo=Min(t-r.th,near-1);bool gab=r.kd==0||r.kd==4,over=dv<r.ov||du<r.oe;var(up,c)=Ziegel(r,x,z,du,dv,t);int cut=Max(lo,Min(t-tl,near-1));byte b=r.art==2?((t-lo)%V(3,2,1,1)==0?r.c2:r.c):over?E:W2;
      if(r.art==2)for(int y=lo;y<t;y++)g.Set(x,y,z,(y-t+900)/V(3,2,1,1)%2==0&&(du==0||dv==0)?r.c3:r.c);else g.Box(x,lo,z,x+1,cut,z+1,b);g.Box(x,r.art==2?t-1:cut,z,x+1,t+up,z+1,c);
      if(gab&&du<bt&&(r.zu&(r.lx?10:5))!=(r.lx?10:5))g.Box(x,Min(t-tl-bb,near-bb),z,x+1,r.art==2?lo:cut,z+1,T);if(gab&&r.art<2&&du<V(5,3,1,0))g.Box(x,t,z,x+1,t+V(3,2,1,0),z+1,Q==0&&du==0&&dv%8==3?Dk:r.c2);
      if(r.art==0&&Q<2&&Min(du,dv)==0&&!gab){int a2=Abs(r.lx!=du<dv?2*x+1-r.ax-r.bx:2*z+1-r.az-r.bz),q=(a2+V(4,2,0,0))/2%V(8,4,1,1);if(Q==0?q==1||q==2:q==0)g.Box(x,t,z,x+1,t+V(2,1,0,0),z+1,Dk);}
      if(Q<2&&over&&r.art!=2&&r.kd!=4){bool fall=du<dv&&r.kd!=0;int e=fall?du:dv,a=Abs(r.lx!=fall?2*x+1-r.ax-r.bx:2*z+1-r.az-r.bz)/2;if(e>=V(4,2,0,0)&&e<r.ov&&a%ra<rw&&!(r.kd==0&&du<V(8,4,0,0)))g.Box(x,lo-rd,z,x+1,lo,z+1,E);}
     }
    if(r.kd==1)for(int s=0;s<2;s++)if((r.zu&(r.lx?s==0?2:8:s==0?1:4))==0)Obergiebel(r,s);
    if(r.art==4&&Q<3)Steine(r);
   }
   foreach(var r in yane)if(r.m!=null&&r.kd!=5){var m=r.m;for(int x=m.x0;x<m.x1;x++)for(int z=m.z0;z<m.z1;z++){if(m.In(x,z))continue;int h=Dh(r,x,z);if(h==None)continue;for(int y=m.Y1;y<h-r.th;y++)if(g.Get(x,y,z)==0&&!Inside(m,x,z,y))g.Set(x,y,z,m.wall);}}
   if(Q<2)foreach(var r in yane)if(r.m!=null&&r.m.hollow&&r.kd!=5&&r.kd!=3&&(r.m.Auf||r.m.hole!=null))Offen(r.m);
   foreach(var r in yane){if(r.kd<5&&r.kd!=3)First(r);if(r.m==null||r.kd==4)Front(r);if(Q<2&&r.art<2&&(r.kd==1||r.kd==2||r.kd==5))Ecken1(r);}
  }
  Pen Quer(Yane r,int s){int cx=(r.ax+r.bx)/2,cz=(r.az+r.bz)/2;return r.lx?s==0?g.At(r.ax,0,cz,0):g.At(r.bx,0,cz,2):s==0?g.At(cx,0,r.az,3):g.At(cx,0,r.bz,1);}
  void Obergiebel(Yane r,int s)
  {
   var p=Quer(r,s);int hf=(int)r.half,half2=r.lx?r.bz-r.az:r.bx-r.ax,th=r.th,gi=r.gi,vo=r.vo,bb=V(9,5,2,1),bt=V(3,2,1,1),tl=V(3,2,1,1),top=0;double b0=Sag(r.ov,r.half,r.pitch,r.bend);int F(int e)=>r.y+th+(int)Round(Sag(Min(e,r.half),r.half,r.pitch,r.bend)-b0);bool odd=(half2&1)==1;
   for(int i=0;i<half2;i++)
   {
    int zz=i-half2/2,dv=Min(i,half2-1-i);p.Where(gi,zz,out int wx,out int wz);wx-=shift;if(Weg(r,wx,wz,F(dv)))continue;if(dv>=gi){int t=F(dv),lo=F(gi)-V(4,2,1,1);for(int y=lo;y<t-th;y++){int a=Abs(2*i+1-half2)/2,k=V(6,3,1,1);bool bar=giebelK==1&&Q<2&&(a%k<V(3,1,1,1)||(y-lo)%k<V(2,1,1,1));p.Set(gi,y,zz,giebelK==2?(a/V(4,2,1,1)&1)==0?W2:W:S);if(bar&&t-th-y>V(6,3,0,0))p.Set(gi-1,y,zz,W2);else if(giebelK==0&&Q==0&&t-th-y<5&&(a+y)%4<2)p.Set(gi-1,y,zz,S2);}}
    if(dv<=gi-vo)continue;{int t=F(dv),near=F(dv-1);for(int x=gi-vo;x<gi;x++){int sk=F(Min(x,dv));if(sk>=t)continue;int o=x-(gi-vo),lo=Min(t-V(5,3,1,1),near-1);bool rib=r.art<2&&Q<2&&o<V(5,3,0,0);p.Box(x,Max(lo,sk),zz,x+1,t,zz+1,o<bt?T:r.c);p.Set(x,t-1,zz,r.c);if(o<bt)p.Box(x,Max(sk,Min(t-bb,near-bb+1)),zz,x+1,t-tl,zz+1,T);if(rib)p.Box(x,t,zz,x+1,t+V(3,2,0,0),zz+1,Q==0&&o==0&&dv%8==3?Dk:r.c2);}}
    top=Max(top,F(dv));
   }
   if(Q>2)return;int ce=odd?0:-1;{p.Where(gi-vo,0,out int wx,out int wz);if(Weg(r,wx-shift,wz,top))return;}Gehaenge(p,gi-vo-(Q==0?1:0),top-bb,odd);int room=top-th-F(gi);if(Q<2&&giebelK!=1&&wappen>0&&room>B(1.6))Mon(p,gi-1,F(gi)+room*2/5,Min(V(11,6,0,0),room/4));
  }
  int giebelK;
  void Gehaenge(Pen p,int x,int y,bool odd){int ow=V(9,5,2,0),oh=V(15,8,3,0);for(int i=0;i<oh;i++){double v=i/(double)oh,wd=v<0.35?1-v*0.7:v<0.6?0.55+(v-0.35)*1.4:0.9*(1-(v-0.6)/0.42);int k=Max(odd?0:1,(int)Round(ow*wd/2));p.Box(x,y-i,-k,x+1,y-i+1,odd?k+1:k,T);}}
  void Mon(Pen p,int x,int cy,int r){for(int a0=-r;a0<r;a0++)for(int b0=-r;b0<r;b0++){double u=a0+0.5,v=b0+0.5,d=Sqrt(u*u+v*v);if(d>r)continue;double an=Atan2(v,u)*2;bool leaf=d>r*0.24&&d<r*0.72&&Abs(Cos(an))>0.35+0.5*Abs(d/r-0.48);if(d>r-V(2,1,1,1)||leaf||d<r*0.16)p.Set(x,cy+b0,a0,W2);}}
  void Front(Yane r)
  {
   if(r.vorn==0&&r.m!=null)return;int s=r.lx?(r.zu&2)!=0?1:0:(r.zu&1)!=0?1:0;var p=Quer(r,s);int n=r.lx?r.bz-r.az:r.bx-r.ax,vo=r.vo,top=0;bool odd=(n&1)==1;for(int i=0;i<n;i++)
   {
    int zz=i-n/2;p.Where(vo,zz,out int wx,out int wz);wx-=shift;int t=Dh(r,wx,wz);if(t==None)continue;top=Max(top,t);int lo=0;foreach(var q in yane)if(q!=r&&q.grp==r.grp&&q.m!=null)lo=Max(lo,Dh(q,wx,wz));if(lo<=0)continue;for(int y=lo-V(3,2,1,1);y<t-r.th;y++){int a=Abs(2*i+1-n)/2,k=V(6,3,1,1);p.Set(vo,y,zz,S);if(Q<2&&giebelK==1&&(a%k<V(3,1,1,1)||(y-lo)%k<V(2,1,1,1))&&t-r.th-y>V(4,2,0,0))p.Set(vo-1,y,zz,W2);}
   }
   if(Q<3&&top>0)Gehaenge(p,Q==0?-1:0,top-V(11,6,2,1),odd);
  }
  void First(Yane r)
  {
   int n=r.lx?r.bx-r.ax:r.bz-r.az,wv=r.lx?r.bz-r.az:r.bx-r.ax;var p=Quer(r,0);int from=r.kd==1?r.gi-r.vo:r.kd==2?(int)r.half:0,a0=(r.zu&(r.lx?2:1))!=0?0:from,a1=(r.zu&(r.lx?8:4))!=0?n:n-from;int wd=V(8,4,2,2)+(wv&1),z0=-(wd/2),big=r.half>B(3.4)?1:0,h=r.m==null?V(6,3,1,1):big==1?V(13,7,2,1):V(9,5,1,1);if(Q>1&&(wv&1)==0&&wd==2)z0=-1;if((wv&1)==1&&Q>1){wd=1;z0=0;}
   if(r.kd==2&&a1-a0<V(6,3,1,1)){Spitze1(r);return;}int yr=None;for(int u=a0;u<a1;u+=Max(1,(a1-a0)/7))for(int d=-1;d<1;d++){p.Where(u,d,out int x,out int z);yr=Max(yr,Dh(r,x-shift,z));}if(yr==None)return;bool Da(int u){p.Where(u,0,out int x,out int z);return!Weg(r,x-shift,z,yr+V(4,2,1,1));}
   int b0=-1,b1=-1;for(int u=a0;u<a1;u++)if(Da(u)){if(b0<0)b0=u;b1=u+1;}if(b0<0)return;bool f0=b0==a0&&(r.zu&(r.lx?2:1))==0,f1=b1==a1&&(r.zu&(r.lx?8:4))==0;int o=r.art<2?V(3,2,1,0):V(2,1,0,0);int c0=f0?b0-o:b0,c1=f1?b1+o:b1;
   if(r.art==2){int hw=V(13,7,3,1),hh=V(7,4,1,1);for(int d=-hw;d<hw;d++){double q=Abs(d+0.5)/hw;int t=yr-(int)Round(r.pitch*(Abs(d+0.5)))+(int)Round(hh*Sqrt(1-q*q*0.6));p.Box(c0,yr-(int)Round(r.pitch*Abs(d+0.5))-2,d,c1,t,d+1,q>0.8?r.c3:r.c2);}if(Q>2)return;int k=Max(2,(c1-c0)/B(1.6)),t0=V(3,2,1,1),l=V(15,8,3,0);p.Box(c0,yr+hh-V(4,3,2,1),-1,c1,yr+hh+V(3,2,1,0),1,W);for(int i=0;i<k;i++){int u=c0+(2*i+1)*(c1-c0)/(2*k)-t0/2;for(int j=-l;j<l;j++)foreach(int f in new[]{1,-1}){int y=yr+hh+V(6,3,1,0)-(int)Round((j*f+V(5,3,1,0))*Max(0.8,r.pitch));if(y>yr-(int)(r.pitch*Abs(j))-3)p.Box(u+(f>0?0:t0),y,j,u+(f>0?t0:2*t0),y+t0,j+1,W2);}}return;}
   if(r.art>2){p.Box(c0,yr-2,z0,c1,yr+V(5,3,1,1),z0+wd,r.art==5?r.c:W2);if(Q<2)p.Box(c0,yr+V(5,3,0,0),z0-2,c1,yr+V(7,4,0,0),z0+wd+2,r.art==5?r.c2:W);return;}
   p.Box(c0,yr-2,z0,c1,yr+h,z0+wd,r.c2);if(Q<2){int st=V(4,3,0,0);for(int y=st-1;y<h-1;y+=st)p.Box(c0,yr+y,z0-1,c1,yr+y+1,z0+wd+1,r.c);p.Box(c0,yr+h,z0-1,c1,yr+h+1,z0+wd+1,r.c);p.Box(c0,yr+h+1,z0+V(2,1,0,0),c1,yr+h+V(3,2,0,0),z0+wd-V(2,1,0,0),r.c2);}else if(Q==2)p.Box(c0,yr+h-1,z0,c1,yr+h,z0+wd,r.c);
   foreach(int s in new[]{0,1}){if(!(s==0?f0:f1))continue;var q=s==0?p.At(c0,yr,0):p.At(c1,yr,0,2);int zz=s==0?z0:-(z0+wd);if(Q<2){int d=V(4,2,0,0);q.Box(-d/2,-V(5,3,0,0),zz-V(2,1,0,0),d/2,h+V(4,2,0,0),zz+wd+V(2,1,0,0),r.c);if(Q==0){q.Box(-d/2-1,2,zz+1,-d/2,h,zz+wd-1,r.c2);foreach(int e in new[]{zz+1,zz+wd-3})q.Box(-d/2-1,h-5,e,-d/2,h-2,e+2,Dk);q.Box(-d/2-1,2,zz+3,-d/2,4,zz+wd-3,Dk);}}if(r.m!=null&&(endK<0?big:endK)>0)Horn(q,zz,wd,h,r);}
  }
  void Horn(Pen q,int z0,int wd,int h,Yane r){int hh=V(26,13,4,2),t=V(5,3,1,1),w=Min(wd,V(4,2,2,2)),zz=z0+(wd-w)/2;for(int i=0;i<hh;i++){double u=i/(double)hh;int a=-(int)Round(Vd(7,3.5,1.4,0.6)*Sin(u*PI*0.62)),th=Max(1,(int)Round(t*(1.5-u)));q.Box(a,h+i,zz,a+th,h+i+1,zz+w,i%V(6,3,9,9)==V(5,2,8,8)?r.c:r.c2);}}
  void Spitze1(Yane r){int cx=(r.ax+r.bx)/2,cz=(r.az+r.bz)/2,y=Max(Dh(r,cx,cz),Dh(r,cx-1,cz-1));if(y<0)return;int a0=V(9,5,1,1);byte m=r.art==2?W2:endK==2?Ma("Gold"):r.c2;g.Box(cx-a0,y-V(5,3,1,1),cz-a0,cx+a0,y+V(5,3,1,1),cz+a0,m);if(Q>2)return;g.Box(cx-a0-V(1,1,0,0),y+V(5,3,1,1),cz-a0-V(1,1,0,0),cx+a0+V(1,1,0,0),y+V(7,4,1,1),cz+a0+V(1,1,0,0),m);Drum(g,cx,cz,y+V(7,4,1,1),y+V(12,6,2,2),Vd(6,3,1,1),0,0,m);Drum(g,cx,cz,y+V(12,6,2,2),y+V(18,9,3,2),Vd(3.4,1.8,1,1),0,0,m);Drum(g,cx,cz,y+V(18,9,3,2),y+V(24,12,4,2),Vd(1.4,1,0.6,1),0,0,m);}
  void Ecken1(Yane r){int d=V(8,4,0,0),h=V(12,6,0,0);foreach(int a in new[]{0,1})foreach(int b in new[]{0,1}){if((r.zu&(a==0?2:8))!=0||(r.zu&(b==0?1:4))!=0)continue;int e=V(5,3,0,0),x=a==0?r.ax+e:r.bx-1-e,z=b==0?r.az+e:r.bz-1-e,t=Dh(r,x,z);if(t==None||Weg(r,x,z,t)||yane.Exists(q=>q!=r&&q.grp==r.grp&&Dh(q,x,z)!=None))continue;int fx=a==0?1:-1,fz=b==0?1:-1;for(int i=0;i<d;i++)for(int j=0;j<d;j++)if(Abs(i-j)<V(6,3,0,0)){bool face=i==0||j==0;g.Box(x+fx*i,t-1,z+fz*j,x+fx*i+1,t+h-(i+j)/2,z+fz*j+1,face&&i+j==1&&Q==0?Dk:r.c2);}int l=V(9,5,0,0),k=V(3,2,0,0);for(int i=0;i<l;i++)for(int v=0;v<k;v++)for(int q=0;q<k;q++)for(int u=0;u<k;u++)g.Set(x-fx*(i-2+u)+0,t+V(2,1,0,0)+v,z-fz*(i-2+q),i==l-1&&v==1?Dk:r.c2);}}
  void Steine(Yane r){int bt=V(20,10,5,3),sp=V(16,8,4,2);for(int x=r.ax+sp/2;x<r.bx-2;x+=sp)for(int z=r.az+1;z<r.bz-2;z++){int t=Dh(r,x,z);if(t==None||Weg(r,x,z,t))continue;Lage(r,x,z,out int du,out int dv);if(dv%bt!=0||dv<3||dv>r.half-2||r.lx==false)continue;int hs=V(3,2,1,1)+(int)(Hash01(x,z,5)*V(2,1,0,0));g.Box(x,t,z,x+hs,t+V(4,2,1,1),z+hs,S2);}if(!r.lx)for(int z=r.az+sp/2;z<r.bz-2;z+=sp)for(int x=r.ax+1;x<r.bx-2;x++){int t=Dh(r,x,z);if(t==None||Weg(r,x,z,t))continue;Lage(r,x,z,out int du,out int dv);if(dv%bt!=0||dv<3||dv>r.half-2)continue;int hs=V(3,2,1,1)+(int)(Hash01(x,z,5)*V(2,1,0,0));g.Box(x,t,z,x+hs,t+V(4,2,1,1),z+hs,S2);}}
  // ---- walls of Japan: bays between posts, paper doors, lattices, verandas ----
  int fach=1,unterb,gitterK;
  string Felder(string p,int n)
  {
   if(p[0]=='=')return p.Substring(1);int k=Max(1,(int)Round(n/(1.95*U))),l=p.Length;bool gleich=l%2==1&&k%2==0;for(int i=0;i<l/2&&gleich;i++)gleich=p[i]==p[l-1-i];if(gleich)k+=n/(double)k>1.95*U?1:-1;if(k==l)return p;if(l==1)return new string(p[0],k);var q=new char[k];for(int i=0;i<k;i++)q[i]=p[Clamp((int)Round((i+0.5)*l/k-0.5),0,l-1)];const string door="DNSGO";
   for(int i=0;i<l;i++){if(door.IndexOf(p[i])<0)continue;int want=0,have=0;foreach(char c in p)if(c==p[i])want++;foreach(char c in q)if(c==p[i])have++;for(int j=0;j<k&&have>want;j++){int e=(int)Round((i+0.5)*k/(double)l-0.5)+(j%2==0?1:-1)*(j+1)/2;if(j>0&&e>=0&&e<k&&q[e]==p[i]){q[e]=Fuell0(p,i);have--;}}if(have<want){int e=Clamp((int)Round((i+0.5)*k/l-0.5),0,k-1);q[e]=p[i];}}return new string(q);
  }
  static char Fuell0(string p,int i){for(int d=1;d<p.Length;d++)foreach(int s in new[]{-1,1})if(i+s*d>=0&&i+s*d<p.Length&&"DNSGO".IndexOf(p[i+s*d])<0)return p[i+s*d];return p[i]=='S'?'s':p[i]=='G'?'g':'.';}
  void Ken(Mass m,int s,params string[]rows)=>Do(4,()=>
  {
   var w=Of(m,s);int n=m.Long(s),pw=V(5,3,1,1),pc=V(7,4,1,1),po=V(1,1,0,0);for(int i=0;i<m.N;i++)
   {
    string p=rows[Min(i,rows.Length-1)];if(p==""||p=="-")continue;p=Felder(p,n);int k=p.Length,yb=i==0?m.low:m.ys[i]-Slab,y0=m.ys[i],y1=m.ys[i+1]-Slab,yt=m.ys[i+1];for(int j=0;j<k;j++){int a=Edge(n,k,k-1-j)+(j==k-1?pc:pw-pw/2),b=Edge(n,k,k-j)-(j==0?pc:pw/2);if(b-a>0)Feld(w,m,p[j],a,b,y0,y1,yb,i*31+j*7+s*101+m.no*53,i);}
    if(fach==0)continue;void St(int x,int wd,bool deep){for(int y=yb;y<yt;y++)if(w.Get(x,y,1<m.th?1:0)!=0||deep)w.Box(x,y,-po,x+wd,y+1,m.th,W);}for(int e=0;e<=k;e++){int x=e==0?0:e==k?n-pc:Edge(n,k,e)-pw/2;if(e>0&&e<k&&p[k-e]=='O'&&p[k-1-e]=='O'){for(int xx=x-1;xx<x+pw+1;xx++)w.Box(xx,y0,0,xx+1,y1-V(4,2,0,0),m.th,0);continue;}St(x,e==0||e==k?pc:pw,true);}for(int x=0;x<n;x++){bool wand0=w.Get(x,yt-1,0)!=0;if(wand0)w.Box(x,yt-V(7,4,1,1),-po,x+1,yt,1,W);if(Q<3&&w.Get(x,y0+V(3,1,0,0),0)==m.wall)w.Box(x,yb,-po,x+1,y0+V(4,2,1,1),1,W);int yl=y0+B(2);if(Q<3&&yl+V(4,2,1,1)<yt-V(7,4,1,1)&&w.Get(x,yl+1,0)==m.wall)w.Box(x,yl,-po,x+1,yl+V(3,2,1,1),1,W);}
   }
  });
  void Kenr(Mass m,params string[]rows){for(int s=0;s<4;s++)Ken(m,s,rows);}
  void Feld(Pen w,Mass m,char c,int x0,int x1,int y0,int y1,int yb,int no,int lev)
  {
   int th=m.th,yl=Min(y1-V(3,2,1,0),y0+B(2)),n=x1-x0,d=V(2,1,0,0);bool raised=w.Get((x0+x1)/2,y0+B(1),-V(2,1,1,1))!=0;if(raised&&c!='x'){bool frei0=false;for(int x=x0;x<x1;x+=Max(1,n/5))frei0|=w.Get(x,y0+B(1),-V(2,1,1,1))==0;if(!frei0)return;}
   switch(c)
   {
    case 'h':Brett(w,x0,x1,y0,y0+B(0.9),1);break;
    case 'b':Brett(w,x0,x1,y0,yl,0);break;
    case 'B':Brett(w,x0,x1,y0,y1,1);break;
    case 'a':Brett(w,x0,x1,y0,yl,2);break;
    case 's':case 'g':Papier(w,x0,x1,y0,yl,th,true,c=='g',no,false);break;
    case 'S':case 'G':{bool gl=c=='G';if(Q>1||!doorsOpen){Papier(w,x0,x1,y0,yl,th,true,gl,no,false);break;}w.Box(x0,y0,0,x1,yl,th,0);Do(5,()=>{bool ok=true;foreach(int x in new[]{x0+n/4,x1-n/4}){bool boden=false;for(int y=y0-V(9,5,0,0)-1;y<y0+2;y++)boden|=w.Get(x,y,-B(0.5))!=0;boden|=y0+w.Level<=V(9,5,0,0);ok&=boden;}Papier(w,x0,x1,y0,yl,th,true,gl,no,ok);});break;}
    case 'w':Brett(w,x0,x1,y0,y0+B(0.8),1);Papier(w,x0,x1,y0+B(0.85),yl,th,false,gitterK==2,no,false);if(gitterK==1&&Q<2)Stab(w,x0,x1,y0+B(0.85),yl,-1,V(6,3,1,1));break;
    case 'v':{int ya=y0+B(0.9),ye=yl-V(2,1,0,0);w.Box(x0,ya,0,x1,ye,th,0);Papier(w,x0,x1,ya,ye,th,false,false,no,false,V(5,3,0,0));Stab(w,x0,x1,ya,ye,0,V(5,3,2,2));break;}
    case 'k':case 'q':{int o=c=='q'?V(5,3,1,0):V(1,1,0,0),ya=y0+(c=='q'?B(0.45):V(3,2,1,1));w.Box(x0,ya,0,x1,yl,th,0);Papier(w,x0,x1,ya,yl,th,false,false,no,false,V(5,3,0,0));if(Q>2){w.Box(x0,ya,0,x1,yl,1,W2);break;}if(Q==2){for(int x=x0;x<x1;x++)w.Box(x,ya,-o,x+1,yl,1,((x-x0)&1)==0?W2:Pa);break;}w.Box(x0-(o>1?1:0),ya,-o-1,x1+(o>1?1:0),ya+V(3,2,1,1),0,W2);w.Box(x0-(o>1?1:0),yl-V(3,2,1,1),-o-1,x1+(o>1?1:0),yl,0,W2);if(o>1)foreach(int e in new[]{x0-1,x1})w.Box(e,ya,-o-1,e+1,yl,0,W2);for(int x=x0;x<x1;x++){int q=(x-x0)%V(5,3,1,1);if(q<V(2,1,1,1))w.Box(x,ya,-o-1,x+1,yl,-o,W2);else if(Abs(ya+(yl-ya)*6/10-y0)>0)w.Box(x,ya+(yl-ya)*6/10,-o,x+1,ya+(yl-ya)*6/10+V(2,1,1,1),-o+1,W2);}break;}
    case 'm':{int ya=y0+B(0.35),ye=Min(y1-V(5,3,1,1),y0+B(1.15)),p=V(6,3,2,2),k=Max(1,(n-V(4,2,0,0))/p);if(Q>2){w.Box(x0,ya,0,x1,Max(ya+1,ye),1,Dk);break;}int a0=x0+(n-k*p+V(3,2,1,1))/2;for(int i=0;i<k;i++)for(int x=a0+i*p;x<a0+i*p+V(3,1,1,1);x++){bool mid=Q>0||x==a0+i*p+1;w.Box(x,ya+(mid?0:1),0,x+1,ye-(mid?0:1),Min(th-1,V(3,2,1,1)),0);w.Box(x,ya,Min(th-1,V(3,2,0,0)),x+1,ye,Min(th,V(4,3,1,1)),Dk);}break;}
    case 'D':{Do(5,()=>Tritt(w,x0,x1,y0));if(Q>1){Papier(w,x0,x1,y0,yl,th,true,true,no,false);break;}Papier(w,x0,x1,y0,yl,th,true,true,no,doorsOpen,0,true);break;}
    case 'N':{Do(5,()=>Tritt(w,x0,x1,y0));w.Box(x0,y0,0,x1,yl,th,0);if(Q>2){w.Box(x0,yl-1,0,x1,yl,1,C);w.Box(x0,y0,0,x1,yl-1,1,Dk);break;}Way(w,(x0+x1)/2,y0);int st=V(13,7,3,2),hh=V(13,7,2,1);Do(5,()=>{w.Box(x0-V(2,1,0,0),yl+hh,-V(4,2,1,1),x1+V(2,1,0,0),yl+hh+V(2,1,1,1),-V(3,1,0,0),W2);for(int x=x0;x<x1;x++)if((x-x0)%st<st-V(1,1,0,0)){int u=(x-x0)%st-st/2,i=(x-x0)/st;for(int y=yl;y<yl+hh;y++){int v=y-yl-hh/2;bool sign=Q==0&&u*u+v*v<13&&u*u+v*v>4||Q==1&&u*u+v*v<3;w.Set(x,y,-V(3,2,1,1),sign?C2:C);}}});break;}
    case 'o':case 'O':{w.Box(x0,y0,0,x1,y1-V(4,2,0,0),th,0);Way(w,(x0+x1)/2,y0);break;}
    case 'r':{int r=Min(n/2-V(2,1,0,0),B(0.62)),cx=x0+n/2,cy=y0+B(1.25);if(r<1)break;for(int x=-r-2;x<r+2;x++)for(int y=-r-2;y<r+2;y++){double q=Sqrt(Sq(x+0.5)+Sq(y+0.5));if(q<r){w.Box(cx+x,cy+y,0,cx+x+1,cy+y+1,th,0);bool bar=Q<2&&(Abs(x)%V(6,3,1,1)==V(3,1,0,0)||Abs(y)%V(6,3,1,1)==V(3,1,0,0));w.Set(cx+x,cy+y,d,bar?W2:Pa);}else if(q<r+V(2,1,0,0))w.Box(cx+x,cy+y,-1,cx+x+1,cy+y+1,1,W2);}break;}
    case 'f':{int hw=Min(n/2,B(0.52)),cx=x0+n/2,ya=y0+B(0.75),ye=y0+B(2.35),t=V(2,1,1,1);if(Q>2){w.Box(cx-hw,ya,0,cx+Max(1,hw),ye,1,Pa);break;}w.Box(cx-hw-V(3,2,1,1),ya-V(3,2,1,1),-V(1,1,0,0),cx+hw+V(3,2,1,1),ye+V(4,2,1,1),1,W2);w.Box(cx-hw,ya,-V(1,1,0,0),cx+hw,ye,th,0);w.Box(cx-hw,ya,V(2,1,0,0),cx+hw,ye,V(3,2,1,1),Pa);if(Q<2)for(int x=cx-hw;x<cx+hw;x++)for(int y=ya;y<ye;y++)if(x<cx-hw+t||x>=cx+hw-t||y<ya+t||y>=ye-t||x==cx||(y-ya)%V(9,5,1,1)==0)w.Set(x,y,V(1,0,0,0),S);break;}
    case 'z':{int hw=Min(n/2,B(0.62)),cx=x0+n/2,ya=y0+B(0.5),hh=B(1.45);for(int y=0;y<hh;y++){double u=y/(double)hh,q=u<0.55?0.86+0.14*Sq(1-u/0.55):0.86*Sqrt(Max(0,1-Sq((u-0.55)/0.45)))*(u>0.88?0.7:1);int ww=Max(u>0.9?0:1,(int)Round(hw*q)),f=V(2,1,0,0);w.Box(cx-ww-f,ya+y,-V(1,1,0,0),cx+ww+f,ya+y+1,1,W2);w.Box(cx-ww,ya+y,-V(1,1,0,0),cx+ww,ya+y+1,th,0);for(int x=cx-ww;x<cx+ww;x++)w.Set(x,ya+y,d,Q<2&&(x-cx+400)%V(5,3,1,1)==0?W2:Pa);}break;}
    case 'y':{int hw=B(0.36),cx=x0+n/2,hh=B(0.72);if(Q>2){w.Set(cx,y0,0,W2);break;}w.Box(cx-hw-1,y0,-V(1,1,0,0),cx+hw+1,y0+hh+1,1,W);w.Box(cx-hw,y0,-V(1,1,0,0),cx+hw,y0+hh,1,W2);if(Q==0)for(int x=cx-hw;x<cx+hw;x+=4)w.Box(x,y0,-1,x+1,y0+hh,0,W);break;}
    case 'n':Namako(w,x0-V(3,2,1,1),x1+V(3,2,1,1),yb,y0+B(1.4));break;
    case 'i':{int hw=B(0.42),cx=x0+n/2,ya=y0+B(lev==0?1.55:0.7),ye=ya+B(0.85),f=V(3,2,1,0);if(Q>2){w.Set(cx,ya,0,Dk);break;}w.Box(cx-hw-f,ya-f,-V(2,1,0,0),cx+hw+f,ye+f,0,S);w.Box(cx-hw,ya,-V(2,1,0,0),cx+hw,ye,V(4,2,1,1),0);w.Box(cx-hw,ya,V(3,2,0,0),cx+hw,ye,V(4,3,1,1),Dk);if(Q<2){Stab(w,cx-hw,cx+hw,ya,ye,V(1,1,0,0),V(4,2,1,1));foreach(int e in new[]{cx-hw-f-V(9,5,0,0),cx+hw+f}){w.Box(e,ya,-V(3,2,0,0),e+V(9,5,0,0),ye,0,S);w.Box(e+V(2,1,0,0),ya+V(2,1,0,0),-V(4,3,0,0),e+V(7,4,0,0),ye-V(2,1,0,0),-V(3,2,0,0),S2);}for(int i=0;i<V(8,4,0,0);i++)w.Box(cx-hw-V(5,3,0,0),ye+f+V(2,1,0,0)+(V(8,4,0,0)-1-i)/2,-1-i,cx+hw+V(5,3,0,0),ye+f+V(4,2,0,0)+(V(8,4,0,0)-1-i)/2,-i,R);}break;}
   }
  }
  void Tritt(Pen w,int x0,int x1,int y0){int high=y0+w.Level,rise=V(8,4,2,1),m=(high+rise-1)/rise,run=V(9,5,2,1),xm=(x0+x1)/2;if(high<=V(9,5,2,1)||high>B(2.2))return;for(int y=y0-1;y>y0-V(9,5,2,1);y--)if(w.Get(xm,y,-B(0.4)-1)!=0)return;for(int i=1;i<m;i++){int y=y0-(int)Round(i*high/(double)m);w.Box(x0-V(4,2,0,0),-w.Level,-i*run,x1+V(4,2,0,0),y,-(i-1)*run,S2);}}
  void Brett(Pen w,int x0,int x1,int y0,int y1,int k)
  {
   int n=x1-x0,h=y1-y0;if(h<1)return;if(Q>1){for(int x=x0;x<x1;x++)for(int y=y0;y<y1;y++)if(w.Get(x,y,0)!=0)w.Set(x,y,0,k==0&&Q==2&&((x-x0)%3==2||y==y0+h/2)?W:W2);return;}
   if(k==0){int t=V(2,1,1,1),c=Max(1,(int)Round(n/(0.85*U))),r=Max(1,(int)Round(h/(0.72*U)));for(int x=0;x<n;x++)for(int y=0;y<h;y++){if(w.Get(x0+x,y0+y,0)==0)continue;bool bar=x<t||x>=n-t||y<t||y>=h-t;for(int i=1;i<c;i++){int e=Edge(n,c,i)-t/2;bar|=x>=e&&x<e+t;}for(int i=1;i<r;i++){int e=Edge(h,r,i)-t/2;bar|=y>=e&&y<e+t;}w.Set(x0+x,y0+y,0,bar?W:W2);if(bar)w.Set(x0+x,y0+y,-1,W);}return;}
   int p=V(k==1?6:5,3,1,1);for(int x=x0;x<x1;x++)for(int y=y0;y<y1;y++){if(w.Get(x,y,0)==0)continue;int q=(x-x0)%p;w.Set(x,y,0,k==2?q==0?W:W2:(x-x0)/p%3==1?W:W2);if(k==1&&q==0)w.Set(x,y,-1,W2);}if(k==1)for(int x=x0;x<x1;x++)if(w.Get(x,y1-1,0)!=0)w.Box(x,y1-V(2,1,1,1),-1,x+1,y1,0,W);
  }
  void Stab(Pen w,int x0,int x1,int y0,int y1,int z,int p){int t=V(2,1,1,1);for(int x=x0;x<x1;x++)if((x-x0+p-(x1-x0+p-t)%p/2)%p<t)w.Box(x,y0,z,x+1,y1,z+t,W2);}
  void Papier(Pen w,int x0,int x1,int y0,int y1,int th,bool tuer,bool glas,int no,bool auf,int tief=0,bool haus=false)
  {
   int n=x1-x0,t=V(2,1,1,1);if(n<1||y1<=y0)return;w.Box(x0,y0,0,x1,y1,th,0);byte pa=lit>0&&Hash01(no,seed,77)*100<lit?Lt:glas?G:Pa;if(Q>1){w.Box(x0,y0,0,x1,y1,1,pa);if(Q==2&&n>2){for(int i=1;i<Max(2,n/3);i++)w.Box(x0+Edge(n,Max(2,n/3),i),y0,0,x0+Edge(n,Max(2,n/3),i)+1,y1,1,W2);w.Box(x0,y0+(tuer?0:(y1-y0)/2),0,x1,y0+(tuer?1:(y1-y0)/2+1),1,W2);}return;}
   int d=Max(tief,V(1,1,0,0)),k=n>=(auf?V(27,14,0,0):B(1.35))?2*Max(1,(int)Round(n/(1.95*U))):1,weg=auf?k==1?0:k/2-(no&1):-1;w.Box(x0,y1-V(1,1,0,0),d-1,x1,y1,Min(th,d+2*t+1),W2);if(!tuer)w.Box(x0,y0,d-1,x1,y0+V(1,1,0,0),Min(th,d+2*t+1),W2);
   for(int i=0;i<k;i++){int a=x0+Edge(n,k,i),b=x0+Edge(n,k,i+1),z=d+(i%2==0?0:t);if(i==weg){if(k==1)continue;int o=i%2==0?i+1:i-1,wd=b-a;a=x0+Edge(n,k,o);b=a+wd;if(b>x1){b=x1;a=b-wd;}}else if(weg<0&&k>1){if(i>0)a-=1;}Fluegel(w,a,b,y0,y1-V(1,1,0,0),z,t,pa,tuer,haus);}
   if(weg>=0){int a=x0+Edge(n,k,weg),b=x0+Edge(n,k,weg+1);Way(w,(a+b)/2,y0);}
  }
  void Fluegel(Pen w,int a,int b,int y0,int y1,int z,int t,byte pa,bool tuer,bool haus)
  {
   int n=b-a,h=y1-y0,low=tuer?haus?V(12,6,0,0):V(8,4,0,0):0,px=haus?V(3,2,1,1):V(5,3,1,1),py0=V(haus?12:7,haus?6:4,1,1);for(int x=0;x<n;x++)for(int y=0;y<h;y++){bool rand=x<t||x>=n-t||y<t||y>=h-t,unten=y<low;if(rand||unten&&y>=low-t){w.Box(a+x,y0+y,z,a+x+1,y0+y+1,z+t,W2);continue;}if(unten){w.Set(a+x,y0+y,z+t-1,W);continue;}bool bar=(x-t)%px==px-1&&x<n-t-1||(h-t-1-y)%py0==py0-1;if(Q==0){w.Set(a+x,y0+y,z+1,pa);if(bar)w.Set(a+x,y0+y,z,W2);}else w.Set(a+x,y0+y,z,bar?W2:pa);}
  }
  void Namako(Pen w,int x0,int x1,int y0,int y1){int p=V(12,6,3,2),t=V(3,2,1,1);for(int x=x0;x<x1;x++)for(int y=y0;y<y1;y++){if(w.Get(x,y,0)==0)continue;int u=(x+y+4096)%p,v=(x-y+4096)%p;bool j=Q<3?u<t||v<t&&Q<2:(x+y&1)==0;w.Set(x,y,0,j?S:S3);if(j&&Q==0)w.Set(x,y,-1,S);}}
  // ---- what stands round the walls ----
  bool Drinnen(int x,int z,int y){foreach(var o in all)if(o.hollow&&x>=o.x0&&x<o.x1&&z>=o.z0&&z<o.z1&&y>=o.low&&y<o.Y1)return true;return false;}
  void Engawa(Mass m,string sides,double wide=1.1,int rk=0,int lev=0,bool posts=false,bool fuss=true)
  {
   int wd=Max(1,B(wide)),y=m.ys[lev],th=V(4,2,1,1),ax=m.x0-(sides.IndexOf('r')>=0?wd:0),bx=m.x1+(sides.IndexOf('l')>=0?wd:0),az=m.z0-(sides.IndexOf('f')>=0?wd:0),bz=m.z1+(sides.IndexOf('b')>=0?wd:0),t=V(4,2,1,1);byte w1=W,w2=Like(W);
   Do(5,()=>
   {
    bool In(int x,int z)=>x>=m.x0&&x<m.x1&&z>=m.z0&&z<m.z1;for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){if(In(x,z)||Drinnen(x,z,y))continue;bool side=z>=m.z0&&z<m.z1;int k=side?x:z;bool rand=x<ax+V(3,2,0,0)&&ax<m.x0||x>=bx-V(3,2,0,0)&&bx>m.x1||z<az+V(3,2,0,0)&&az<m.z0||z>=bz-V(3,2,0,0)&&bz>m.z1;for(int yy=Max(0,y-th-(rand?V(3,1,0,0):0));yy<y;yy++)if(g.Get(x,yy,z)==0)g.Set(x,yy,z,rand?W2:((k+4096)/V(4,3,2,2)&1)==0?w1:w2);}
    void Pf(int x,int z){if(In(x+t/2,z+t/2)||Drinnen(x+t/2,z+t/2,y))return;if(fuss&&y>th){g.Box(x,0,z,x+t,y-th,z+t,W2);if(Q<2)g.Box(x-2,0,z-2,x+t+2,V(3,1,0,0),z+t+2,S2);}if(!posts)return;int up=y;while(up<y+B(6)&&g.Get(x+t/2,up,z+t/2)==0)up++;if(up<y+B(6))g.Box(x,y,z,x+t,up,z+t,W);}
    void Reihe0(int a0,int a1,int c,bool alongX){int k=Max(1,(int)Round((a1-a0)/(1.95*U)));if(Q==3)k=Max(1,k/2);for(int i=0;i<=k;i++){int p=Clamp(a0+Edge(a1-a0,k,i)-t/2,a0,a1-t);if(alongX)Pf(p,c);else Pf(c,p);}}if(az<m.z0)Reihe0(ax,bx,az,true);if(bz>m.z1)Reihe0(ax,bx,bz-t,true);if(ax<m.x0)Reihe0(az,bz,ax,false);if(bx>m.x1)Reihe0(az,bz,bx-t,false);
   });if(rk>0)Brust(ax,az,bx,bz,y,sides,rk);
  }
  void Brust(int ax,int az,int bx,int bz,int y,string sides,int rk){if(askRail>0)rk=askRail;Do(5,()=>{foreach(char c in sides){int s=c=='f'?0:c=='r'?1:c=='b'?2:3;Gelj(Face(g,ax,az,bx,bz,s),s%2==0?bx-ax:bz-az,y,rk);}});}
  void Gelj(Pen w,int n,int y,int k)
  {
   int t=V(3,2,1,1),h=V(16,8,4,2),m=Max(1,(int)Round(n/(1.95*U)));bool Tor0(int x){w.Where(x,0,out int gx,out int gz);gx-=shift;foreach(var q in gates)if(q.y==y+w.Level&&gx>=q.x0&&gx<=q.x1&&gz>=q.z0&&gz<=q.z1)return true;return false;}bool Free(int x)=>w.Get(x,y,0)==0&&w.Get(x,y+h-2,0)==0&&w.Get(x,y-1,V(1,1,0,0))!=0;bool Pos(int x){for(int i=0;i<=m;i++){int p=Clamp(Edge(n,m,i)-t/2,0,n-t);if(x>=p&&x<p+t)return true;}return false;}
   for(int x=0;x<n;x++)
   {
    if(!Free(x)||Tor0(x))continue;bool post=Pos(x)||x>=t&&Tor0(x-t)||x+t<n&&Tor0(x+t);int top=y+h;if(post){w.Box(x,y,0,x+1,top+(k==2?V(4,2,0,0):0),t,W);if(k==2&&Q==0)w.Box(x,top+1,0,x+1,top+2,t,M);continue;}
    if(Q>1){w.Box(x,top-1,0,x+1,top,1,W);if(k==1&&x%2==0||k==3&&Q==2&&x%3!=1)w.Box(x,y,0,x+1,top-1,1,W);else if(k==2&&Q==2)w.Set(x,y+1,0,W);continue;}
    w.Box(x,top-V(2,1,1,1),0,x+1,top,t,W);w.Box(x,y+V(2,1,0,0),0,x+1,y+V(4,2,0,0),t-1,W);if(k==1&&x%V(5,3,1,1)<V(2,1,1,1))w.Box(x,y+V(2,1,0,0),0,x+1,top,t-1,W);if(k==2)w.Box(x,y+V(8,4,0,0),0,x+1,y+V(10,5,0,0),t-1,W);if(k==3){int p=V(12,6,1,1),q=x%p,v=V(5,3,1,1);w.Box(x,y+V(9,5,0,0),0,x+1,y+V(10,6,0,0),1,W);if(q==0||q==p/2&&Q==0)w.Box(x,y+V(4,2,0,0),0,x+1,top,1,W);if(Q==0&&q>2&&q<9)w.Box(x,y+(q<6?6:12),0,x+1,y+(q<6?7:13),1,W);}
   }
  }
  void Unterbau(Mass m,int k=-1){if(m.low<1)return;if(k<0)k=unterb;Do(1,()=>{int y=m.low,t=V(6,3,1,1),st=V(3,2,0,0);if(k==1){Shell(g,m.x0-V(2,1,0,0),m.z0-V(2,1,0,0),m.x1+V(2,1,0,0),m.z1+V(2,1,0,0),0,y,V(9,5,2,1),S2);return;}int kx0=Max(1,(int)Round((m.x1-m.x0)/(1.95*U))),kz0=Max(1,(int)Round((m.z1-m.z0)/(1.95*U)));if(Q==3){kx0=Max(1,kx0/2);kz0=Max(1,kz0/2);}for(int i=0;i<=kx0;i++)for(int j=0;j<=kz0;j++){if(i%kx0!=0&&j%kz0!=0&&(i%2==1||j%2==1))continue;int x=Clamp(m.x0+Edge(m.x1-m.x0,kx0,i)-t/2,m.x0,m.x1-t),z=Clamp(m.z0+Edge(m.z1-m.z0,kz0,j)-t/2,m.z0,m.z1-t);g.Box(x,0,z,x+t,y,z+t,W2);if(Q<2)g.Box(x-2,0,z-2,x+t+2,st,z+t+2,S2);}});}
  void Lampion(double x,double z,int y0,byte c=0,double r0=0.36){int cx=X(x),cz=X(z);if(c==0)c=Lt;Do(7,()=>{int up=y0+B(2.3),top=up;while(top<y0+B(7)&&g.Get(cx,top,cz)==0)top++;if(top>=y0+B(7))return;int low=y0+B(2),h=Min(V(15,8,3,2),top-low-V(2,1,0,0));if(h<V(7,4,1,1))return;if(h<V(12,6,2,1))r0=Min(r0,0.3);int yl=Min(top-V(2,1,0,0)-h,y0+B(3.1));if(Q<3)g.Box(cx,yl+h,cz,cx+1,top,cz+1,W2);for(int i=0;i<h;i++){double u=(i+0.5)/h*2-1,r=Max(Q>1?1:0,B(r0)*Sqrt(Max(0.12,1-u*u*0.8)));bool cap0=i<V(2,1,0,0)||i>=h-V(2,1,0,0);Drum(g,cx,cz,yl+i,yl+i+1,cap0?B(r0)*0.55:r,0,0,cap0?W2:Q==0&&i%3==2?Like(c):c);}});}
  // ---- rooms of Japan ----
  static readonly string[]Stock={
   "toko|42 12 36|-21 0 0 21 3 12 w;-21 3 0 21 36 1 j;3 3 0 6 36 12 W;-21 30 11 3 33 12 W;-13 11 1 -4 28 2 h;-14 28 1 -3 30 3 w;-14 9 1 -3 11 3 w;-12 13 1 -5 17 2 k;-11 17 1 -7 21 2 s;-10 22 1 -6 25 2 k;-19 3 4 -15 8 8 o;-18 8 5 -17 15 6 w;-21 14 5 -17 18 7 r;-18 17 5 -14 20 7 n;6 3 1 21 12 10 W;7 4 10 13 11 11 u;14 4 10 20 11 11 u;6 19 1 15 20 9 w;12 25 1 21 26 9 w;8 20 3 12 24 7 k",
   "tansu|26 10 22|-13 0 0 13 22 9 w;-12 1 9 12 7 10 W;-12 8 9 12 14 10 W;-12 15 9 -1 21 10 W;1 15 9 12 21 10 W;-7 3 10 -4 5 10 k;-8 4 9 -5 5 10 k;5 4 9 8 5 10 k;-8 11 9 -5 12 10 k;5 11 9 8 12 10 k;-8 18 9 -5 19 10 k;5 18 9 8 19 10 k;-8 22 2 -3 26 6 h;3 22 2 8 27 7 o","byobu|40 8 24|-20 0 1 -10 24 2 u;-10 0 4 0 24 5 u;0 0 1 10 24 2 u;10 0 4 20 24 5 u;-10 0 1 -9 24 5 w;0 0 1 1 24 5 w;9 0 1 10 24 5 w;-18 8 2 -13 13 3 n;-8 10 5 -2 14 6 n;3 9 2 7 15 3 r;12 7 5 18 12 6 n;-20 23 1 -10 24 3 k;-10 23 4 0 24 6 k;0 23 1 10 24 3 k;10 23 4 20 24 6 k",
   "andon|8 9 17|-4 0 1 4 1 9 w;-3 1 2 3 15 8 y;-4 1 1 -3 15 2 w;3 1 1 4 15 2 w;-4 1 8 -3 15 9 w;3 1 8 4 15 9 w;-4 15 1 4 16 9 w","futon|20 35 7|-10 0 1 10 3 35 h;-9 3 12 9 6 35 c;-9 5 10 9 6 13 h;-5 3 2 5 6 8 d","futon2|42 35 7|-21 0 1 -1 3 35 h;-20 3 12 -2 6 35 c;-20 5 10 -2 6 13 h;-16 3 2 -6 6 8 d;1 0 1 21 3 35 h;2 3 12 20 6 35 c;2 5 10 20 6 13 h;6 3 2 16 6 8 d",
   "kamado|38 15 20|-19 0 0 19 12 13 2;-15 1 9 -8 7 13 0;-14 1 8 -9 4 10 r;-3 1 9 4 7 13 0;-2 1 8 3 3 10 y;9 1 9 16 7 13 0;-17 11 1 -6 17 12 k;-18 16 0 -5 18 13 w;-4 11 2 5 16 11 k;-5 15 1 6 17 12 w;8 11 2 17 14 11 k","nagashi|30 12 14|-15 9 0 15 14 12 w;-14 11 1 14 14 11 0;-14 11 1 14 12 11 s;-13 0 1 -11 9 11 w;11 0 1 13 9 11 w;-10 12 3 -4 15 8 h;3 12 2 9 17 8 o","kame|30 11 18|-14 0 1 -4 11 10 o;-13 11 2 -5 13 9 w;-1 0 2 6 9 9 k;-1 9 1 6 10 10 w;8 0 1 15 14 9 o;9 14 2 14 16 8 w",
   "taru|32 13 30|-16 0 0 -3 13 12 j;-16 4 0 -3 9 13 h;-13 5 13 -6 8 13 r;3 0 0 16 13 12 j;3 4 0 16 9 13 h;-7 14 0 6 27 12 j;-7 18 0 6 23 13 h;-3 19 12 2 22 13 r","tana|28 7 34|-14 0 0 14 34 1 w;-14 0 1 -13 34 7 w;13 0 1 14 34 7 w;-13 8 1 13 9 7 w;-13 17 1 13 18 7 w;-13 26 1 13 27 7 w;-13 33 1 13 34 7 w;-11 9 2 -6 13 6 h;-4 9 2 0 12 6 o;3 9 2 10 12 6 k;-10 18 2 -5 21 6 o;-2 18 2 3 23 6 h;6 18 2 11 20 6 r;-11 27 2 -4 30 6 k;0 27 2 5 31 6 h;7 27 2 12 30 6 o;-12 1 2 -2 7 6 j;1 1 2 11 6 6 W",
   "geta|28 8 17|-14 0 0 14 16 7 w;-13 1 6 13 15 7 0;-13 5 1 13 6 7 W;-13 10 1 13 11 7 W;-5 1 1 -4 15 7 W;4 1 1 5 15 7 W;-12 1 3 -7 3 6 k;-2 6 3 3 8 6 r;7 1 3 11 3 6 w;8 11 3 12 13 6 k;-11 11 3 -7 13 6 w;-8 16 1 -2 22 6 o;-6 22 2 -4 28 4 n","choba|36 22 16|-18 0 20 18 16 21 w;-17 2 20 17 14 21 0;-14 2 20 -13 14 21 w;-10 2 20 -9 14 21 w;-6 2 20 -5 14 21 w;-2 2 20 -1 14 21 w;2 2 20 3 14 21 w;6 2 20 7 14 21 w;10 2 20 11 14 21 w;14 2 20 15 14 21 w;-10 7 11 8 9 18 w;-9 0 12 -7 7 17 w;5 0 12 7 7 17 w;-6 9 13 0 10 17 h;2 9 13 5 11 16 k;-5 0 3 3 2 10 c",
   "butsu|18 10 36|-9 0 0 9 36 9 k;-7 12 4 7 32 9 u;-6 13 6 6 31 9 0;-4 13 5 4 20 7 w;-2 20 5 2 27 7 u;-8 1 9 8 10 10 w;-6 13 7 -4 18 8 y;4 13 7 6 18 8 y","iko|26 8 30|-13 0 2 -11 30 4 w;11 0 2 13 30 4 w;-14 28 2 14 30 4 w;-14 0 0 -10 2 7 w;10 0 0 14 2 7 w;-10 8 1 10 29 2 c;-10 8 4 10 29 5 c;-10 10 5 10 13 6 d;-6 16 5 -2 20 6 d;3 20 5 7 24 6 d","zukue|26 20 10|-12 6 1 12 8 9 w;-11 0 2 -9 6 8 w;9 0 2 11 6 8 w;-7 8 3 1 9 7 h;3 8 3 6 10 6 k;8 8 4 9 13 5 w;-4 0 11 4 2 19 c","furo|34 26 14|-13 0 0 13 13 22 w;-14 3 0 14 4 23 W;-14 10 0 14 11 23 W;-11 2 2 11 13 20 0;-11 2 2 11 10 20 a;15 0 8 17 5 14 W;14 5 7 17 6 15 W;-17 0 14 -14 5 18 W",
   "bain|28 13 22|-14 0 0 14 10 10 w;-13 10 1 -2 12 9 h;-12 11 2 -3 12 8 a;2 10 1 13 12 9 h;3 11 2 12 12 8 a;-12 14 0 -3 22 1 g;3 14 0 12 22 1 g","kawaya|10 15 8|-4 0 2 4 2 14 h;-3 1 3 3 2 11 k;-4 2 11 4 7 14 h","yari|38 6 28|-18 0 0 -16 28 3 w;16 0 0 18 28 3 w;-19 8 2 19 9 4 k;-19 14 2 19 15 4 s;-19 20 2 19 21 4 k;-19 25 2 19 26 4 w;-12 14 2 -9 15 4 r;-12 20 2 -9 21 4 r","kami|24 9 40|-12 27 0 12 28 9 W;-7 28 1 7 33 7 w;-9 33 0 9 34 8 w;-6 34 1 6 36 7 w;-3 28 6 3 32 7 0;-11 28 3 -9 33 5 n;9 28 3 11 33 5 n;-10 24 7 10 26 8 j","ware|32 14 20|-16 0 0 16 14 7 w;-16 0 7 16 7 14 w;-15 14 0 15 20 6 X;-15 7 7 15 12 13 X",
   "bar|44 34 34|-22 0 18 22 16 24 w;-23 16 17 23 18 26 W;-16 0 28 -12 9 32 w;-4 0 28 0 9 32 w;8 0 28 12 9 32 w;-22 12 0 22 13 7 w;-22 22 0 22 23 7 w;-22 32 0 22 33 7 w;-22 0 0 -21 34 7 w;21 0 0 22 34 7 w;-20 13 2 20 19 6 X;-20 23 2 20 30 6 X;-18 18 19 -14 21 23 h;-6 18 19 -3 20 22 o;6 18 19 10 21 23 h","koto|12 36 8|-5 4 1 5 7 35 w;-4 0 3 4 4 5 w;-4 0 30 4 4 32 w;-4 7 2 -3 8 34 h;-1 7 2 0 8 34 h;2 7 2 3 8 34 h","taiko|24 20 30|-9 0 1 -7 14 17 w;7 0 1 9 14 17 w;-9 0 3 9 2 5 w;-9 0 13 9 2 15 w;-9 10 2 9 26 16 r;-7 11 1 7 25 17 h;-3 16 16 3 20 18 k","hata|34 26 30|-15 0 1 -13 24 24 w;13 0 1 15 24 24 w;-15 22 1 15 24 3 w;-15 22 22 15 24 24 w;-15 12 8 15 14 20 h;-12 14 10 12 15 19 c;-15 0 1 15 2 3 w;-13 6 20 13 8 25 w",
   "kaiko|32 13 34|-16 0 0 -14 34 12 w;14 0 0 16 34 12 w;-14 5 1 14 6 12 j;-14 12 1 14 13 12 j;-14 19 1 14 20 12 j;-14 26 1 14 27 12 j;-14 32 1 14 33 12 j;-12 6 2 12 7 11 n;-12 13 2 12 14 11 h;-12 20 2 12 21 11 n;-12 27 2 12 28 11 h","tawara|34 14 20|-16 0 1 0 8 13 j;1 0 1 17 8 13 j;-8 8 1 8 16 13 j;-12 0 0 -10 8 14 w;-5 0 0 -3 8 14 w;5 0 0 7 8 14 w;12 0 0 14 8 14 w;-4 8 0 -2 16 14 w;3 8 0 5 16 14 w","hako|26 12 18|-13 0 1 0 10 11 W;1 0 1 13 13 11 w;-11 10 2 -1 18 10 w;-9 13 10 -3 15 11 k;4 5 11 10 7 12 k","umaya|40 14 17|-20 6 0 20 14 12 w;-19 8 1 19 15 11 0;-19 8 1 19 14 11 j;-18 0 1 -16 6 11 w;16 0 1 18 6 11 w;-20 15 0 20 17 1 W","wara|34 22 20|-16 0 0 16 12 20 j;-13 12 1 13 17 17 j;-9 17 2 9 20 13 j","korb|32 12 30|-16 0 0 16 30 1 w;-16 0 1 -15 30 11 w;15 0 1 16 30 11 w;-15 9 1 15 10 11 w;-15 19 1 15 20 11 w;-15 29 1 15 30 11 w;-13 1 2 -4 6 10 j;-1 1 2 8 6 10 j;-13 10 2 -4 15 10 j;-1 10 2 8 15 10 j;-13 20 2 -4 25 10 j;-1 20 2 8 25 10 j;-11 14 3 -6 16 9 c","wasch|18 15 26|-8 6 0 8 8 5 h;-8 12 0 8 24 1 g;-3 8 0 -1 11 3 s;2 8 0 4 11 3 s;-3 0 8 3 5 13 w;-7 0 8 -4 3 12 j;4 0 8 7 4 11 y","daiku|40 13 30|-20 10 0 20 13 12 w;-18 0 1 -15 10 11 w;15 0 1 18 10 11 w;-20 18 0 20 30 1 W;-15 19 1 -14 27 2 s;-9 20 1 -5 26 2 k;1 19 1 2 27 2 s;7 20 1 13 25 2 k;-10 13 3 -2 16 8 W;6 13 3 9 17 6 k"};
  byte Fusuma(int u,int v)
  {
   int lt=B(2),p=V(15,8,1,1),k=((u%p)+p)%p,t=V(2,1,1,1);if(v>=lt&&v<lt+V(3,2,1,1)||v<t)return W2;if(v>=lt)return v<lt+V(10,5,1,1)&&(u%V(4,2,1,1)==0||v==lt+V(6,3,1,1))?W2:L;if(k==0||v>=lt-t)return W2;if(v>=B(0.85)&&v<B(0.85)+V(3,2,1,1)&&k>=p-V(4,2,1,1)&&k<p-V(2,1,0,0))return M;int style=seed%4;if(style==0)return L;double h=V(9,5,1,1)+Wave(u/(double)V(13,7,2,1),style,31)*V(15,8,1,1),h2=V(5,3,1,1)+Wave(u/(double)V(8,4,2,1),style+3,32)*V(9,5,1,1);if(style==1)return v<h2?S2:v<h?C2==L?S3:C2:L;byte gold=Ma("Gold"),ast=Ma("Walnut");if(style==2)return v>lt-h||v<h2?L:gold;double a=Wave(u/(double)V(20,10,2,1),5,33)*V(26,13,1,1)+V(4,2,1,1);return Abs(v-a)<V(2,1,1,1)?ast:Abs(v-a)<V(6,3,1,1)&&Hash01(u/V(2,1,1,1),v/V(2,1,1,1),9)<0.42?Ma("DaubPink"):L;
  }
  void Matten(int x0,int z0,int x1,int z1,int y)
  {
   byte ta=Ma("GreenMarble"),rand=Ma("DaubGreen");bool ax=x1-x0>=z1-z0;int b=V(16,8,1,1),l=2*b;for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){if(drin!=null&&!drin(x,z))continue;byte was=g.Get(x,y-1,z);if(was!=Fl&&was!=Like(Fl)&&was!=P)continue;int u=ax?x-x0:z-z0,v=ax?z-z0:x-x0,r=v/b,q=v%b,s=(u+(r&1)*b)%l;g.Set(x,y-1,z,q==0||q==b-1&&Q==0?rand:s==0?C2==ta?rand:Like(rand):ta);}
  }
  bool Mitte(int cx,int cz,int y,int h,int k)
  {
   int e=k==3?B(0.45):B(1.15);if(!Frei(g,cx-e,cx+e,cz-e,cz+e,y,B(1.2)))return false;int r=V(9,5,1,1),t=V(2,1,1,1);byte ki=C;
   void Kissen(int x,int z){int s=V(5,3,1,1);g.Box(x-s,y,z-s,x+s,y+V(2,1,1,1),z+s,ki);}
   if(k==1||k==3){if(k==3)r=V(5,3,1,1);g.Box(cx-r,y-1,cz-r,cx+r,y,cz+r,Ma("DaubAsh"));for(int s=0;s<4;s++)Face(g,cx-r-t,cz-r-t,cx+r+t,cz+r+t,s).Box(0,y-1,0,2*r+2*t,y+V(1,1,0,0),t,W2);if(Q==0){g.Box(cx-2,y,cz-2,cx+2,y+1,cz+2,Ma("Shale"));g.Set(cx,y+1,cz,Lt);g.Set(cx-1,y+1,cz-1,Ma("TileRed"));}int up=y+B(1);while(up<y+B(8)&&g.Get(cx,up,cz)==0)up++;if(k==1&&up<y+B(8)){g.Box(cx,y+V(13,7,1,1),cz,cx+1,up,cz+1,W2);if(Q==0)g.Box(cx-1,y+20,cz-1,cx+2,y+22,cz+5,W2);}Drum(g,cx+0.5,cz+0.5,y+V(4,2,1,1),y+V(10,5,1,1),Vd(3.6,2,1,1),0,0,M);if(k==1){Kissen(cx-r-V(9,5,1,1),cz);Kissen(cx+r+V(9,5,1,1),cz);Kissen(cx,cz-r-V(9,5,1,1));Kissen(cx,cz+r+V(9,5,1,1));}return true;}
   int hh=V(6,3,1,1);if(k==2){g.Box(cx-r-1,y,cz-r-1,cx+r+1,y+hh,cz+r+1,C);g.Box(cx-r,y+hh,cz-r,cx+r,y+hh+t,cz+r,W);}else{g.Box(cx-r,y+hh-t,cz-r,cx+r,y+hh,cz+r,W);foreach(int a in new[]{-r+1,r-1-t})foreach(int b in new[]{-r+1,r-1-t})g.Box(cx+a,y,cz+b,cx+a+t,y+hh-t,cz+b+t,W2);}g.Box(cx-t,y+hh,cz-t,cx+t,y+hh+V(3,2,1,1),cz+t,Ma("TileRed"));int o=r+V(7,4,1,1);Kissen(cx-o,cz);Kissen(cx+o,cz);Kissen(cx,cz-o);Kissen(cx,cz+o);return true;
  }
  void Moebel(int x0,int z0,int x1,int z1,int y,int h,char use,int no)
  {
   if(Min(x1-x0,z1-z0)<B(1.2))return;count=0;int w0=(int)(Hash01(no,3,seed)*4);Pen Wd(int i)=>Face(g,x0,z0,x1,z1,(i+w0)%4);int Ln(int i)=>(i+w0)%2==0?x1-x0:z1-z0;int cx=(x0+x1)/2,cz=(z0+z1)/2;bool wideX=x1-x0>=z1-z0;double area=(x1-x0)*(double)(z1-z0)/U/U;
   bool Any(string id,int from=0){if(count>=hoechst)return false;for(int i=from;i<from+4;i++){int n=Ln(i);for(int k=0;k<7;k++){int c=n/2+(k%2==0?1:-1)*(k+1)/2*n/8;if(Stell(Wd(i),c,y,id,h,true,no)){last=i%4;lastC=c;count++;return true;}}}return false;}bool Corner(string id){for(int i=0;i<4;i++){int n=Ln(i);foreach(int c in new[]{B(0.5),n-B(0.5)})if(Stell(Wd(i),c,y,id,h,true,no))return true;}return false;}
   void Boden1(byte a0,byte b0,int p){for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){byte was=g.Get(x,y-1,z);if(was==Fl||was==Like(Fl))g.Set(x,y-1,z,b0==0?Hash01(x/V(3,2,1,1),z/V(3,2,1,1),4)<0.2?Like(a0):a0:((x/p+z/p)&1)==0?a0:b0);}}void Mitten(int k,double step){int px=Max(1,(int)((x1-x0)/(step*U))),pz=Max(1,(int)((z1-z0)/(step*U)));for(int i=0;i<px;i++)for(int j=0;j<pz;j++)Mitte(x0+(2*i+1)*(x1-x0)/(2*px),z0+(2*j+1)*(z1-z0)/(2*pz),y,h,k);}
   if("HLBZOMEU".IndexOf(use)>=0&&use!='U')Matten(x0,z0,x1,z1,y);else if(use=='K'||use=='G'||use=='X')Boden1(Ma("Dirt"),0,1);else if(use=='W')Boden1(Ma("Andesite"),Ma("Granite"),V(8,4,1,1));else if(use=='Y')Boden1(Ma("Granite"),Ma("Suevite"),V(16,8,1,1));
   switch(use)
   {
    case 'H':Any("toko");if(!frei)Mitte(cx,cz,y,h,Hash01(no,6,seed)<0.3?2:0);Any(Hash01(no,7,seed)<0.5?"byobu":"tansu",1);Corner("andon");Any("futon2",2);Any("iko",3);break;
    case 'L':{int k=area>14?1:Hash01(no,6,seed)<0.5?0:2;if(!frei){if(area>26)Mitten(k,4.6);else Mitte(cx,cz,y,h,k);}Any("tansu");Any("butsu",1);Any("tana",2);Any("toko",3);Corner("andon");Any("zukue",1);break;}
    case 'B':if(area>16?!Any("futon2"):true)Any("futon");Any("futon",1);Any("tansu",2);Any("iko",3);Corner("andon");if(area>16)Any("byobu",1);break;
    case 'K':Any("kamado");Any("nagashi",1);Any("kame",2);Any("tana",3);Any("taru",1);Any("tawara",2);break;
    case 'I':if(!frei||true)Mitte(cx,cz,y,h,1);Any("tana");Any("tansu",1);Any("butsu",2);Any("kami",3);Any("tawara",1);break;
    case 'Y':Any("geta");Any("choba",2);Any("byobu",1);Corner("andon");Any("geta",3);break;
    case 'W':Any("furo");Any("bain",1);Any("furo",2);Any("hako",3);break;
    case 'T':Any("kawaya");Any("bain",1);Any("kawaya",2);break;
    case 'S':Any("choba",2);for(int i=0;i<4;i++)for(int c=B(1.1);c<Ln(i)-B(1);c+=B(2.1))Stell(Wd(i),c,y,new[]{"ware","tana","ware","hako"}[(int)(Hash01(c,i+no,seed)*4)],h,true,no+c);break;
    case 'R':if(!frei)Mitten(0,3.4);Any("byobu");Any("tana",2);Corner("andon");break;
    case 'P':Any("bar");Any("taru",1);if(!frei&&area>20)Mitten(0,3.6);Any("taru",2);Corner("andon");break;
    case 'Z':Any("toko");Mitte(cx+B(0.4),cz,y,h,3);Corner("andon");break;
    case 'O':Any("zukue");Any("tana",1);Any("toko",2);Any("tansu",3);Corner("andon");break;
    case 'D':Any("kami");Any("yari",1);Any("yari",3);Any("taiko",2);break;
    case 'M':Any("byobu");Any("koto",1);Any("taiko",2);Any("iko",3);Corner("andon");break;
    case 'X':for(int i=0;i<4;i++)for(int c=B(1.2);c<Ln(i)-B(1.1);c+=B(2.3))Stell(Wd(i),c,y,new[]{"taru","taru","tawara","kame"}[(int)(Hash01(c,i+no,seed)*4)],h,true,no+c);break;
    case 'U':for(int i=0;i<4;i++)for(int c=B(1.2);c<Ln(i)-B(1.1);c+=B(2.6))Stell(Wd(i),c,y,"kaiko",h,true,no+c);break;
    case 'G':for(int i=0;i<4;i+=2)for(int c=B(1.4);c<Ln(i)-B(1.2);c+=B(2.8))Stell(Wd(i),c,y,"umaya",h,true,no+c);Any("wara",1);Any("tawara",3);break;
    case 'V':Any("daiku");Any("hata",1);Any("hako",2);Any("tana",3);break;
    case 'J':for(int i=0;i<4;i++)for(int c=B(1.1);c<Ln(i)-B(1);c+=B(2))Stell(Wd(i),c,y,i%2==0?"korb":"tansu",h,true,no+c);Corner("andon");if(!frei){int hw=Min(B(1.2),(wideX?x1-x0:z1-z0)/4),hd=B(0.3);if(Frei(g,cx-(wideX?hw:hd),cx+(wideX?hw:hd),cz-(wideX?hd:hw),cz+(wideX?hd:hw),y,B(1))){g.Box(cx-(wideX?hw:hd),y+V(5,3,1,1),cz-(wideX?hd:hw),cx+(wideX?hw:hd),y+V(7,4,2,2),cz+(wideX?hd:hw),W);foreach(int e in new[]{-hw+2,hw-2-V(3,2,1,1)})g.Box(cx+(wideX?e:-hd+1),y,cz+(wideX?-hd+1:e),cx+(wideX?e+V(3,2,1,1):hd-1),y+V(5,3,1,1),cz+(wideX?hd-1:e+V(3,2,1,1)),W2);}}break;
    case 'F':Bad(x0,z0,x1,z1,y,h);break;
    case 'E':Any("butsu");Any("toko",1);Any("byobu",2);Corner("andon");Any("tansu",3);break;
    case 'A':foreach(string id in new[]{"hako","tawara","kame","hako","hata","tansu","tawara"})Any(id,count);break;
   }
   if(Q==0&&h>B(2.75)&&"GXAU".IndexOf(use)<0&&Lampe1(ref cx,ref cz,x0,z0,x1,z1,y)&&g.Get(cx,y+h,cz)!=0&&g.Get(cx,y+h-B(0.7),cz)==0){int yl=y+h;g.Box(cx,yl-3,cz,cx+1,yl,cz+1,W2);g.Box(cx-5,yl-11,cz-5,cx+6,yl-3,cz+6,Lt);foreach(int a in new[]{-5,5})foreach(int b in new[]{-5,5})g.Box(cx+a,yl-12,cz+b,cx+a+1,yl-2,cz+b+1,W2);}
  }
  void Bad(int x0,int z0,int x1,int z1,int y,int h)
  {
   for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){byte was=g.Get(x,y-1,z);if(was==Fl||was==Like(Fl))g.Set(x,y-1,z,((x/V(8,4,1,1)+z/V(8,4,1,1))&1)==0?Ma("Andesite"):Ma("Granite"));}int side=2;double far=-1;for(int s=0;s<4;s++){var w0=Face(g,x0,z0,x1,z1,s);int n0=s%2==0?x1-x0:z1-z0;w0.Where(n0/2,0,out int px,out int pz);double near=1e9;foreach(var q in ways)if(Abs(q.y-y)<3&&q.x-shift>x0-B(1)&&q.x-shift<x1+B(1)&&q.z>z0-B(1)&&q.z<z1+B(1))near=Min(near,Sq(q.x-px)+Sq(q.z-pz));near*=n0>=(s%2==0?z1-z0:x1-x0)*0.8?1:0.6;if(near>far){far=near;side=s;}}
   var w=Face(g,x0,z0,x1,z1,side);int n=side%2==0?x1-x0:z1-z0,d=Min(B(2.6),(side%2==0?z1-z0:x1-x0)*45/100),t=V(5,3,1,1),hh=V(8,4,1,1);for(int x=0;x<n;x++)for(int z=0;z<d;z++){if(w.Get(x,y,z)!=0)continue;bool rand=z>=d-t||x<t||x>=n-t;w.Box(x,y,z,x+1,y+(rand?hh:hh-V(2,1,0,0)),z+1,rand?Ma("Granite"):Wa);}
   bool off=offenK;offenK=true;for(int i=0;i<4;i++){if(i==side||i==(side+2)%4)continue;var q=Face(g,x0,z0,x1,z1,i);int m=i%2==0?x1-x0:z1-z0;for(int c=B(1);c<m-B(0.8);c+=B(1.3))Stell(q,c,y,"wasch",h,true,c);}
   offenK=off;if(Wand2){int yb=y+B(1.15),hb=Min(B(2.2),h-B(1.3));byte sky=Ma("PaintBlue"),sn=Ma("Plaster"),mt=Ma("Andesite"),se=Ma("BlueGlass");if(hb>B(1))for(int x=0;x<n;x++)for(int v=0;v<hb;v++){if(w.Get(x,yb+v,-1)==0||w.Get(x,yb+v,0)!=0)continue;double u=Abs(x+0.5-n/2.0)/(n*0.46),top=hb*(0.92-1.05*Pow(u,0.62));w.Set(x,yb+v,-1,v<hb*0.16?se:v<Max(hb*0.2,top)?v>hb*0.62+2*Sin(x*0.7)?sn:mt:Wave(x/(1.1*U),v/(0.35*U),44)>0.68?sn:sky);}}
  }
 }
}
