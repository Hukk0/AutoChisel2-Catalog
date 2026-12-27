using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class WitchHouseGenerator:IShapeGenerator
{
 public string Name=>"WitchHouse";
 public string DisplayName=>Lang.L("Witches' and Gothic houses","Дома ведьм и готика");
 public string Description=>Lang.L("24 kinds. Houses of witches: a dark chapel with a tower, a coven hall, two towers with a rope bridge, a hut on chicken legs, a house under a witch's hat, a hollow tree, a hut in a swamp, a mushroom, a gingerbread house, a pumpkin, a crooked cottage, a potion shop, a house of Salem, a tower of a stargazer, a greenhouse of poisonous plants, a house on a tower. Gothic houses: a villa with gables of glass, a white house with battlements, a wooden cottage with lace, a mansion with a mansard roof, a house with a corner turret and a veranda, an academy, a crypt, a cemetery gate. Steep hollow roofs, hats that bend, pointed windows with tracery, buttresses and pinnacles; rooms with cauldrons, potions, four-poster beds and circles for spells.","24 вида. Дома ведьм: тёмная часовня с башней, зал шабаша, две башни с подвесным мостом, избушка на курьих ножках, дом под шляпой, дом в дупле, хижина на болоте, дом-гриб, пряничный домик, дом-тыква, кривой домик, лавка зелий, дом из Салема, башня звездочёта, оранжерея ядовитых растений, дом на башне. Готика: вилла со стеклянными щипцами, белый дом с зубцами, деревянный коттедж с кружевом, особняк с мансардой, дом с угловой башенкой и верандой, академия, склеп, ворота кладбища. Крутые вогнутые крыши, гнутые шляпы, стрельчатые окна с узором, контрфорсы и пинакли; комнаты с котлами, зельями, кроватями под балдахином и кругами для заклинаний.");

 static readonly string[]Kinds={
  "Chapel|Witches' chapel with a tower|Ведьмина часовня с башней","Coven|Hall of the coven|Зал шабаша с башней","Twins|Two towers with a rope bridge|Две башни с подвесным мостом","Legs|Hut on chicken legs|Избушка на курьих ножках","Hat|House under a witch's hat|Дом под шляпой ведьмы","Tree|House in a hollow tree|Дом в дупле","Swamp|Hut in a swamp|Хижина на болоте","Mushroom|Mushroom house|Дом-гриб","Ginger|Gingerbread house|Пряничный домик","Pumpkin|Pumpkin house|Дом-тыква",
  "Crooked|Crooked cottage|Кривой домик","Potion|Potion shop|Лавка зелий","Salem|House of Salem|Дом из Салема","Stars|Tower of a stargazer|Башня звездочёта","Poison|Greenhouse of poisonous plants|Оранжерея ядовитых растений","Raven|House on a tower|Дом на башне",
  "Villa|Villa with gables of glass|Вилла со стеклянными щипцами","Straw|White house with battlements|Белый дом с зубцами","Lace|Wooden cottage with lace|Коттедж с деревянным кружевом","Mansion|Mansion with a mansard roof|Особняк с мансардой","Queen|House with a turret and a veranda|Дом с башенкой и верандой","Academy|Academy|Академия","Crypt|Crypt|Склеп","Gate|Gate of a cemetery|Ворота кладбища"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Roofs={"Auto|As the kind has it|Как у вида","Gable|Two slopes|Двускатная","Jerkin|Two slopes with cut ends|Полувальмовая","Hip|Hipped|Вальмовая","Mansard|Mansard|Мансардная"};
 static readonly string[]Tiles0={"Auto|As the kind has it|Как у вида","Slates|Slates|Сланец рядами","Scales|Scales|Чешуя","Thatch|Thatch|Солома","Shingles|Old shingles|Старый гонт","Boards|Boards|Доски","Metal|Sheets of metal|Листы металла","Sweets|Icing with sweets|Глазурь с конфетами"};
 static readonly string[]Laces={"Auto|As the kind has it|Как у вида","None|None|Нет","Scallops|Scallops|Фестоны","Drops|Pointed drops|Острые капли","Trefoils|Trefoils|Трилистники","Icicles|Icicles|Сосульки","Waves|Waves|Волны"};
 static readonly string[]Crests={"Auto|As the kind has it|Как у вида","None|None|Нет","Iron|Iron points|Железные острия","Hooks|Stone hooks|Каменные крючья","Teeth|Teeth|Зубчики"};
 static readonly string[]Tips={"Auto|As the kind has it|Как у вида","None|None|Нет","Spike|Spike|Шпиль","Ball|Ball|Шар","Moon|Crescent|Полумесяц","Star|Star|Звезда","Ankh|Ankh|Анкх","Raven|Raven|Ворон"};
 static readonly string[]Panes={"Auto|As the kind has it|Как у вида","Tracery|Stone tracery|Каменный узор","Diamonds|Diamond panes|Ромбики","Bars|Crossbars|Переплёт","Cobweb|Cobweb|Паутина","Clear|Clear glass|Чистое стекло"};
 static readonly string[]Heads={"Auto|As the kind has it|Как у вида","Pointed|Pointed|Стрельчатые","Lancet|Narrow pointed|Острые ланцеты","Tudor|Low pointed|Пологие (тюдор)","Ogee|Ogee|Килевидные","Round|Round|Круглые","Straight|Straight|Прямые"};
 static readonly string[]YesNo={"Auto|As the kind has it|Как у вида","Yes|Yes|Да","No|No|Нет"};
 static readonly string[]Lights={"Auto|As the kind has it|Как у вида","Yellow|Yellow|Жёлтый","Green|Green|Зелёный","Violet|Violet|Фиолетовый","Red|Red|Красный","None|No lanterns|Без фонарей"};
 static readonly string[]Skins={"Auto|As the kind has it|Как у вида","Plain|Plain|Гладкие","Boards|Lying boards|Доски внахлёст","Battens|Boards with battens|Доски с рейками","Planks|Upright planks|Доски стоймя","Bricks|Bricks of two kinds|Кирпич двух цветов","Patches|Patches of stone|Камни разных оттенков","Rough|Rough blocks|Грубые блоки","Shingles|Shingles|Чешуя","Falling|Falling plaster|Осыпавшаяся штукатурка"};
 static readonly string[]Grounds={"None|Nothing|Ничего","Graves|Graves and a fence|Могилы и ограда","Garden|Garden with pumpkins|Огород с тыквами","Trees|Dead trees|Мёртвые деревья"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Insides={"All|Rooms with furniture|Комнаты с мебелью","Rooms|Rooms without furniture|Комнаты без мебели","Empty|Empty|Пусто"};
 const string Stones="Auto Shale ShaleBricks Slate Suevite Andesite AndesiteBricks AndesiteCobble Basalt BasaltBricks Phyllite PhylliteBricks Granite GraniteBricks GraniteCobble Limestone LimeBricks Chalk ChalkBricks Sandstone RedBrick BrownBrick BlackBrick Clinker CreamBrick Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubGreen DaubAsh DaubBrown Oak Birch Larch Walnut Ebony Purpleheart Cypress Aged PaintWhite";
 const string Covers="Auto TileBlack TileGray TileBrown TileRed TileOrange TileTan TileCream Shale Slate Basalt Phyllite Hay Aged Walnut Oak Purpleheart OldCopper Copper GreenMarble Lead Kimberlite Plaster PaintViolet";
 const string Woods="Auto Ebony Aged Walnut Oak Birch Larch Pine Acacia Redwood Purpleheart Cypress Plaster PaintBlack";
 const string Glasses="Auto GreenGlass VioletGlass RedGlass YellowGlass BlueGlass PinkGlass SmokyGlass BrownGlass Glass Quartz VintageGlass";
 const string Metals="Auto Lead Iron BlackBronze Bronze Gold Steel OldCopper PaintBlack";
 const string Cloths="Auto Purpleheart PaintViolet PaintRed TileRed PaintGreen DaubGreen PaintBlue PaintBlack DaubOrange PaintPink";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size of the plan, %","Размер плана, %",100,70,160),Slider("storeys","Storeys of the main part (0: as the kind)","Этажей в главной части (0 — как у вида)",0,0,5),Slider("high","Height of the storeys, % (doors stay above a man's height)","Высота этажей, % (двери не ниже роста игрока)",100,80,140),
  Menu("roof","Roof","Крыша",Roofs),Menu("tiles","Covering of the roof","Покрытие крыши",Tiles0),Slider("pitch","Steepness of the roof, %","Крутизна крыши, %",100,50,180),Slider("flare","How much roofs hollow, %","Вогнутость крыши, %",100,0,200),Slider("eaves","Eaves, %","Свес крыши, %",100,20,180),Slider("crook","Crooked roofs and hats, %","Кривизна крыш и колпаков, %",100,0,250),Menu("lace","Lace on the gables","Кружево на щипцах",Laces),Menu("crest","Crest on the ridge","Гребень на коньке",Crests),Menu("tip","On the points","Навершия",Tips),
  Menu("panes","Pattern of the windows","Рисунок окон",Panes),Menu("head","Heads of the windows","Верх окон",Heads),Menu("butt","Buttresses","Контрфорсы",YesNo),Slider("lit","Lit windows, %","Светящихся окон, %",0,0,100),Menu("doors","Doors (full and half size)","Двери (в полный рост и половину)",Doors0),Menu("lamps","Light of the lanterns","Свет фонарей",Lights),Menu("deco","Ravens, cats, brooms, signs","Вороны, коты, мётлы, вывески",YesNo),
  Menu("ground","Round the house","Вокруг дома",Grounds),new ShapeParameter{Id="text",Label=Lang.L("Words on a board","Надпись на доске"),Type=ParameterType.TextInput,Default=""},Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("skin","Surface of the walls","Поверхность стен",Skins),Menu("wall","Walls","Стены",Some(Stones)),Menu("wall2","Second stone","Второй камень",Some(Stones)),Menu("trim","Frames and edges","Наличники и кромки",Some(Stones)),Menu("wood","Wood","Дерево",Some(Woods)),Menu("cover","Roof material","Материал крыши",Some(Covers)),Menu("glass","Glass","Стекло",Some(Glasses)),Menu("metal","Metal","Металл",Some(Metals)),Menu("cloth","Cloth","Ткань",Some(Cloths)),Check("mirror","Mirrored","Зеркально",false)};

 public GeneratedShape Generate(Dictionary<string,object>p)
 {
  var a=new Args(p,Parameters);var pen=new Pen(a["scale"]);var h=new Haus(a,pen);h.Plan();h.Go(0);h.Crumbs(pen.V(500,90,30,10));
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
 sealed class Win
 {
  public double r,mull=2;public int h,head=2,back=4,glass=1,lights=1,kind,cols=1,rows,frame,sill,so=2,sw=2,wedge;
  public int[]step={};public bool all,key;public byte[]tone;
  public byte T,T2,G,B,M,S;public Func<double,int,int>inside;public Func<double,int,byte>stain;double ck=-1,rk;
  public Win Copy()=>(Win)MemberwiseClone();
  public int Top=>head==9?h+(int)Ceiling(r):h+Rise(head,r,(int)Round(r*2)%2==0?0.5:0);
  public void Whole(int own)
  {
   int n=(int)Round(2*r),m=2-(n&1),k=lights/2,odd=lights&1,sum=odd==1?k*((n-2*k)/lights):(n-m)/2-k+1,x=0,top=Rise(head,r,(n&1)==0?0.5:0),bars=Max(1,(int)Round(h/(sum/k*2.0+2))),tall=Max(3,h/bars);
   var wide=new int[n];var place=new int[n];for(int i=0;i<k+odd;i++){int one=i==k?n-2*x:sum/k+(i>=k-sum%k?1:0);for(int j=0;j<one;j++){wide[x+j]=one;place[x+j]=j;}x+=one+1;}
   double ro=m==2?top>7?2:1:top>5?1.5:0.5,a=head==3?1:head==4?1.9:0,big=r*(1+a);inside=(u,y)=>
   {
    double d=Abs(u);int i=Clamp((int)(r-d),0,n-1),one=wide[i],c=(int)d,yy=y-h;double v=Abs(place[i]-(one-1)/2.0);
    if(own==4)return(yy<0?c%4==0&&d<r-2:(c+yy)%4==0||(c-yy+400)%4==0)?3:1;
    if(own==3){int e=(yy+100*tall)%tall;return one==0||e==0&&y>1||e==tall-1&&one>2&&v>(one-2)/2.0?3:1;}
    if(own==2&&yy>=0){for(int j=0;j<n;j++)if(wide[j<n-j?j:n-1-j]==0){double p=Abs(j+0.5-r)<0.6?0:j+0.5-r;for(int s=-1;s<2;s+=2)if(Abs(Sqrt(Sq(u-p-s*big)+Sq(yy+0.5))-big)<0.52)return 3;}return 1;}
    if(own==1&&lights>2&&yy>=0)return Geo(u,y+0.5,r,h,4,0.55,a);
    return one>0&&(own!=1||yy<Rise(head,one/2.0,v))||own==1&&lights==2&&yy>0&&d*d+Sq(yy+1.5+ro-top)<ro*ro*0.85?1:3;
   };
  }
  public int Ring(double u,int y)
  {
   double d=Abs(u);int n=step.Length;if(head==9){double q=Sqrt(d*d+Sq(y+0.5-h))-r;int k=q<=0?0:(int)Ceiling(q);return k<=n?k:99;}
   int g=Max(0,(int)Ceiling(d-r));if(y<0){g=Max(g,-y);return all&&g<=n?g:99;}
   if(y<h)return g<=n?g:99;for(;g<=n;g++)if(y-h<Rise(head,r,d,g))return g;return 99;
  }
  bool Edge(double u,int y,int k)=>Ring(u+k,y)!=0||Ring(u-k,y)!=0||Ring(u,y+k)!=0||y<k&&head!=9||head==9&&Ring(u,y-k)!=0;
  static double Deep(double u,double y,double p,double s,double a)=>y<s?p-Abs(u):p*(1+a)-Sqrt(Sq(Abs(u)+a*p)+Sq(y-s));
  int Geo(double u,double y,double q,double s,int n,double t,double a)
  {
   if(n<2)return 1;double v=Abs(u),p=q/2,e=Deep(v-p,y,p,s,a);if(e>=t)return Geo(v-p,y,p-t*0.4,s,n/2,t*0.7,a);if(e>-t*0.5)return 3;
   if(ck<0){double lo=0,hi=3;for(int i=0;i<24;i++){double c=(lo+hi)/2;if(1+a-Sqrt(a*a+c*c)>Sqrt(Sq(0.5+a/2)+c*c)-0.5-a/2)lo=c;else hi=c;}ck=lo;rk=1+a-Sqrt(a*a+lo*lo);}
   double ro=rk*q,d=Sqrt(u*u+Sq(y-s-ck*q));if(d<ro-t*0.5){if(d>ro-t*1.5)return 3;return Foil(u,y-s-ck*q,ro-t*1.2,n>2?6:4);}return d<ro+t*0.6||q<15?3:1;
  }
  static int Foil(double u,double v,double ro,int n)
  {
   if(ro<3.2)return 1;double lr=ro*(n==3?0.52:n==4?0.48:n==5?0.42:0.36),far=ro-lr;if(u*u+v*v<Sq(far*0.9))return 1;
   for(int i=0;i<n;i++){double w=2*PI*i/n;if(Sq(u-far*Sin(w))+Sq(v-far*Cos(w))<lr*lr)return 1;}return 3;
  }
  public int In(double u,int y)
  {
   if(inside!=null)return inside(u,y);if(frame>0&&Edge(u,y,frame))return 2;double t=mull/2,a=head==3?1:head==4?1.9:0,lw=2*r/lights,yy=y+0.5;
   double m=(u+r)/lw,post=Abs(m-Round(m))*lw;if(Round(m)<0.5||Round(m)>lights-0.5)post=99;
   switch(kind)
   {
    case 1:{int g=Geo(u,yy,r,h,lights,t,a);if(g==3)return 3;break;}
    case 2:
     if(yy<h){if(post<t)return 3;break;}for(int i=1;i<lights;i++){double c=-r+lw*i,big=r*(1+a);if(Abs(Sqrt(Sq(u-c-big)+Sq(yy-h))-big)<t||Abs(Sqrt(Sq(u-c+big)+Sq(yy-h))-big)<t)return 3;}return 1;
    case 3:
     {
      if(post<t)return 3;int tall=Max(6,(int)(lw*2.4));double c=u+r-(Floor(m)+0.5)*lw,up=(h+r*0.5-yy)%tall;if(up<0){up+=tall;if(yy>h+r*0.5&&Abs(c)<t*0.7)return 3;}
      if(up<t*1.4||up<lw*0.9&&Deep(c,lw*0.9-up,lw/2,0,1)<t)return 3;break;
     }
    case 4:
     {
      double p=lw*0.95,v=(yy-h+lw*0.4)/p;if(v<0){if(post<t)return 3;break;}int j=(int)v;double f=v-j,w=(u+r)/lw+((j&1)==1?0.5:0),off=lw/2*(0.5-0.5*Cos(PI*f));return Abs(Abs(w-Round(w))*lw-off)<t*1.15?3:1;
     }
    case 5:if(yy>h){double d=Sqrt(u*u+Sq(yy-h)),w=Atan2(yy-h,u),one=PI/Max(4,cols+2),b=w-Round(w/one)*one;if(Abs(d-r*0.42)<0.6||d>r*0.42&&Abs(d*Sin(b))<0.55||yy<h+1)return 2;return 1;}break;
    case 6:{int k=Max(4,rows);double p=u+r+yy,q=u-r-yy;return Abs(p/k-Round(p/k))*k<0.5||Abs(q/k-Round(q/k))*k<0.5?2:1;}
    case 7:return y%4<2?2:0;
   }
   if(kind==0&&lights>1&&post<t)return 3;
   if(kind==1&&yy>h)return 1;if(cols>1){double cw=2*r/cols,k=(u+r)/cw;if(Round(k)>0.5&&Round(k)<cols-0.5&&Abs(k-Round(k))*cw<0.55)return 2;}
   return rows>0&&y%rows==rows-1?2:1;
  }
  public int Look(double u,int y)
  {
   if(sill>0&&y<0&&y>=-sill&&Abs(u)<r+sw)return 200;int g=Ring(u,y);if(g>98)return-1;if(g==0)return In(u,y);if(key&&y>=h&&Abs(u)<Max(1.2,r*0.18)+(g>1?0.6:0))return 300+g;return 100+g;
  }
  public int At(int look,double u,int y,int z,int thick)
  {
   if(look<0)return 0;if(look>=200&&look<300)return z>=-so&&z<back?S:0;
   if(look>=100)
   {
    int g=look%100,f=step[g-1];if(look>=300)f-=1;byte c=tone!=null?tone[g-1]:T;if(look>=300)c=T2>0?T2:T;else if(wedge>1&&y>=h&&T2>0){double w=Atan2(y+0.5-h+(head==1?r*1.2:0),u)/PI*wedge;if(((int)Floor(w)&1)==1)c=T2;}
    return z<f?z>=0?-1:0:z<Max(back+glass,1)?c:0;
   }
   if(z<0||z>=thick)return 0;if(look==3)return z>=Max(0,back-(mull>1.5?2:1))&&z<back+glass+(mull>1.5?1:0)?M:-1;if(look==2)return z>=Max(0,back-1)&&z<back+glass?B:-1;if(look==1)return z>=back&&z<back+glass?stain!=null?stain(u,y):G:-1;
   if(look>3)return z>=back-(look>>4)&&z<back+Max(2,glass)?doorPaint[look&15]:-1;return-1;
  }
  public byte[]doorPaint=new byte[16];
 }
 static void Put(Pen w,int cx2,int y0,Win o,int thick)
 {
  int n=o.step.Length,ext=(int)Ceiling(o.r)+Max(n,o.sill>0?o.sw:0)+1,top=o.Top+n+1,low=Max(o.sill,o.all||o.head==9?n:0),front=-o.so-1;foreach(int s in o.step)front=Min(front,s-1);
  for(int x=(cx2>>1)-ext-1;x<=(cx2>>1)+ext+1;x++)
  {
   double u=x+0.5-cx2/2.0;for(int y=-low;y<top;y++){int look=o.Look(u,y);if(look<0)continue;for(int z=front;z<thick;z++){int c=o.At(look,u,y,z,thick);if(c!=0)w.Set(x,y0+y,z,c<0?(byte)0:(byte)c);}}
  }
 }
 static void PutRound(Pen g,double cx,double cz,double R,int sides,double mid,int y0,Win o,int thick)
 {
  int n=o.step.Length,top=o.Top+n+1,low=Max(o.sill,o.all||o.head==9?n:0);double ext=o.r+Max(n,o.sill>0?o.sw:0)+1,far=R+o.so+3;
  for(int x=(int)Floor(cx-far);x<=cx+far;x++)for(int z=(int)Floor(cz-far);z<=cz+far;z++)
   {
    double dx=x+0.5-cx,dz=z+0.5-cz,rr=Sqrt(dx*dx+dz*dz),b=Atan2(dx,-dz)-mid;b-=Round(b/(2*PI))*2*PI;if(Abs(b)>1.3||rr<1)continue;
    double u=sides>0?rr*Sin(b):b*R,deep=sides>0?R-rr*Cos(b):R-rr;if(Abs(u)>ext||deep<-o.so-3||deep>=thick)continue;int k=(int)Floor(deep);
    for(int y=-low;y<top;y++){int look=o.Look(u,y);if(look<0)continue;int c=o.At(look,u,y,k,thick);if(c!=0)g.Set(x,y0+y,z,c<0?(byte)0:(byte)c);}
   }
 }
 static Func<double,int,int>Rose(double r,int n,double t,double cy)=>(u,y)=>
 {
  double v=y+0.5-cy,d=Sqrt(u*u+v*v),w=2*PI/n,an=Atan2(u,v),b=an-Round(an/w)*w,hub=r*0.17;if(d>r-t)return 3;if(d<hub+t)return d>hub-t?3:1;
  double m=r*0.56,side=w/2-Abs(b);if(d<m)return d*Sin(side)<t?3:1;double lb=m*Sin(w/2),q=Sqrt(Sq(d*Cos(b)-m)+Sq(d*Sin(b)));if(q<lb-t)return 1;if(q<lb+t*0.7)return 3;
  double ro=r*0.83,small=Min(r*0.155,ro*Sin(w/2)*0.8);q=Sqrt(Sq(d*Cos(side)-ro)+Sq(d*Sin(side)));return q<small-t*0.4?1:3;
 };
 static Func<double,int,int>Leaves(double r,int h,bool two,int style,int q)=>(u,y)=>
 {
  double v=Abs(u);double one=two?v:u+r,w=two?r:2*r,x=Min(one,w-one);if(two&&v<0.6&&q==0)return 5;
  if(q>1)return y==h-1&&style!=0?5:two&&q==2&&v<0.6?5:4;
  switch(style)
  {
   case 0:// planks with iron bands
    {bool band=Abs(y-h*0.2)<1.1||Abs(y-h*0.72)<1.1;if(band&&one<w-2)return 6+16;if(Abs(y-h*0.47)<1.6&&(two?v>1.4&&v<3.4:u>r-4.5&&u<r-2.5))return 6+32;return((int)Floor(one/(q==0?3:2))&1)==0?4:5;}
   case 1:// panels
    {double e=x;int k=q==0?2:1,p=Max(8>>q,h/3);int m=y%p;if(Abs(y-h*0.45)<1.1&&one<4.5&&one>2)return 6+16;if(e<k+0.5||m<k||y>=h-k)return 4+16;return m==k||m==p-1||e<k+1.5?5:4;}
   default:// panes above, a panel below
    {int k=q==0?2:1;if(Abs(y-h*0.45)<1.1&&one<3.5&&one>1)return 6+16;if(x<k+0.5||y<k+1||y>=h-k||Abs(y-h*0.38)<k)return 4+16;if(y<h*0.38)return x<k+1.5?5:4;return q==0&&(y%9==0||Abs(x-w/2)<0.6)?4:7;}
  }
 };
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
 static void Steps(Pen w,int cx2,int wide,int n,int rise,int run,int side,int landing,byte c){for(int i=0;i<n;i++){int k=n-1-i,a=(cx2-wide)/2-k*side,b=(cx2+wide)/2+k*side;w.Box(a,i*rise,-landing-k*run,b,(i+1)*rise,0,c);}}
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
  public Haus(Args a,Pen p){this.a=a;g=home=p;Q=p.Q;U=p.U;sh=4-Q;kind=a["kind"];seed=a["seed"];}
  /// <summary>How low the storeys of a kind may get, percent.</summary>
  static readonly int[]Low={80,80,80,80,85,85,100,90,85,90,95,80,85,85,80,80,85,85,90,80,90,80,80,85};
  // covering, lace, crest, points, panes, heads, frames of wood, buttresses, crooked, surface, light (0 yellow 1 green 2 violet), ravens and signs
  static readonly string[]Usual={"0 0 0 1 2 3 0 1 0 6 1 0","0 0 0 1 2 3 0 1 0 6 1 0","3 0 0 1 2 3 0 1 20 6 1 1","3 2 0 0 2 0 1 0 90 8 0 1","3 0 0 0 1 2 1 0 100 12 0 1","3 0 0 0 1 2 1 0 100 0 0 1","3 4 0 0 2 0 1 0 110 1 1 1","3 0 0 0 1 2 1 0 0 14 0 0","6 4 0 0 2 2 1 0 0 0 0 0","3 0 0 0 2 0 1 0 0 0 0 1",
   "3 5 0 1 1 0 1 0 150 12 0 1","0 2 0 4 1 3 1 0 60 12 1 1","3 0 0 0 1 0 1 0 0 1 0 0","1 0 0 3 0 3 0 0 0 6 2 1","7 0 1 2 2 3 0 0 0 6 1 0","3 1 0 6 1 3 1 0 120 6 1 1",
   "0 0 0 1 0 3 1 0 0 0 0 0","0 0 0 2 0 6 0 1 0 0 0 0","0 3 2 1 1 3 1 0 0 2 0 0","1 0 1 1 2 1 1 0 0 4 0 0","1 1 1 1 2 1 1 0 0 1 0 0","0 0 2 1 0 3 0 1 0 6 0 0","0 0 2 1 0 3 0 1 0 6 1 0","0 0 1 1 0 3 0 1 0 6 1 1"};
  static readonly string[]Blocks0={// walls | second stone | trim | wood | roof | glass | metal | cloth
   "Shale|Suevite|Suevite|Ebony|TileBlack|GreenGlass|Lead|Purpleheart","Shale|Suevite|Suevite|Ebony|TileBlack|GreenGlass|Lead|Purpleheart","BasaltCobble|Shale|Shale|Ebony|TileGray|GreenGlass|Lead|Purpleheart","Aged|GraniteCobble|Walnut|Walnut|TileBrown|YellowGlass|Iron|TileRed","DaubTan|GraniteCobble|Walnut|Walnut|Purpleheart|YellowGlass|Iron|PaintGreen","Walnut|Ebony|Oak|Ebony|TileBrown|YellowGlass|Iron|DaubGreen","Aged|GraniteCobble|Ebony|Ebony|TileGray|GreenGlass|Iron|DaubGreen","Plaster|DaubLight|Oak|Oak|TileRed|YellowGlass|Iron|TileRed","DaubOrange|DaubBrown|Plaster|DaubBrown|Plaster|YellowGlass|Gold|PaintRed","PaintOrange|DaubOrange|Walnut|Walnut|DaubGreen|YellowGlass|Iron|PaintGreen",
   "DaubLight|GraniteCobble|Walnut|Walnut|TileBrown|YellowGlass|Iron|TileRed","Plaster|AndesiteCobble|Ebony|Ebony|TileBlack|GreenGlass|Lead|Purpleheart","Aged|GraniteCobble|Ebony|Ebony|TileGray|Glass|Iron|TileRed","Andesite|Phyllite|Suevite|Walnut|OldCopper|BlueGlass|Bronze|PaintBlue","AndesiteCobble|Andesite|Suevite|Walnut|Glass|Glass|OldCopper|PaintGreen","GraniteCobble|DaubTan|Ebony|Ebony|TileBlack|YellowGlass|Lead|Purpleheart",
   "Plaster|Chalk|Slate|Aged|TileCream|Quartz|Lead|TileRed","Plaster|Chalk|Chalk|Walnut|Lead|Glass|Lead|TileRed","DaubPink|RedBrick|Plaster|Plaster|TileGray|Glass|Lead|TileRed","BrownBrick|Limestone|Limestone|Walnut|TileGray|YellowGlass|Lead|TileRed","DaubGreen|RedBrick|Cypress|Walnut|TileRed|Glass|Lead|TileRed","Limestone|LimeBricks|Chalk|Walnut|Slate|Glass|Lead|PaintBlue","Suevite|Phyllite|Granite|Ebony|Shale|VioletGlass|Lead|Purpleheart","GraniteCobble|Suevite|Suevite|Ebony|TileBlack|YellowGlass|Lead|Purpleheart"};
  int ground;string sign;bool terr;
  void Setup()
  {
   var u=Array.ConvertAll(Usual[kind].Split(' '),int.Parse);var b=Blocks0[kind].Split('|');string Id(string menu,int i)=>a.Text(menu)=="Auto"?b[i]:a.Text(menu);int Me(string menu,int i)=>a[menu]>0?a[menu]-1:u[i];artK=Me("tiles",0);laceK=Me("lace",1);kronK=Me("crest",2);dornK=Me("tip",3);gitter=Me("panes",4);spitzK=a["head"]>0?new[]{3,4,5,6,2,0}[a["head"]-1]:u[5];holzig=u[6]==1;strebeK=a["butt"]>0?2-a["butt"]:u[7]>0?1:0;sagK=u[8]*a["crook"]/100;skin=a["skin"]>0?new[]{0,1,2,3,4,6,7,10,12}[a["skin"]-1]:u[9];
   int li=a["lamps"]==0?u[10]:a["lamps"]-1;lampen0=li<4;lampe=Ma(new[]{"YellowGlass","GreenGlass","VioletGlass","RedGlass","YellowGlass"}[Min(li,4)]);deko=a["deco"]>0?a["deco"]==1:u[11]>0;Lt=Ma("YellowGlass");
   S=Ma(Id("wall",0));S2=Ma(Id("wall2",1));S3=Ma("Shale");T=Ma(Id("trim",2));string d=Id("wood",3),r=Id("cover",4);if(a.Text("cover")=="Auto"&&a["tiles"]>0){if(artK==2)r="Hay";else if(artK==6)r="Plaster";else if(artK==5)r="OldCopper";else if(r=="Glass"||r=="Hay")r="TileGray";}W=Ma(d);W2=Ma(Kin(d,0));if(d=="Plaster")W2=Ma("Cypress");string set=null;foreach(var q in Paare)if(q.StartsWith(r+" "))set=q;var t=(set??r+" "+Kin(r,0)+" "+Kin(r,1)).Split(' ');R=Ma(t[0]);R2=Ma(t[1]);R3=Ma(t[2]);
   G=Ma(Id("glass",5));M=Ma(Id("metal",6));C=Ma(Id("cloth",7));C2=Ma("DaubYellow");F=holzig?kind==18||kind==20?T:W:M;E=W;L=Ma(kind==8?"DaubLight":"Plaster");Fl=Ma(d=="Plaster"?"Oak":d);P=Ma("Granite");P2=Ma("Suevite");Wa=Ma("BlueGlass");Ma("Dirt");if(artK==7)R=G;
   kx=a["size"]/100.0;ky=Max(a["high"],Low[kind])/100.0;roofK=a["roof"];pitchK=a["pitch"];bendK=a["flare"];eaveK=a["eaves"];lit=a["lit"];doorsOpen=a["doors"]==0;inside=a["inside"]==0;roomsK=a["inside"]==2?3:a["inside"];ground=a["ground"];sign=a.Text("text");rim=1;pane=2;rail=1;doorKind=0;head=3;more=Wort;feuer=true;
  }
  /// <summary>A covering with the colours of its odd tiles and of its joints.</summary>
  static readonly string[]Paare={"TileBlack TileGray Basalt","TileGray TileBlack Basalt","TileBrown TileOrange Aged","TileRed TileOrange TileBrown","TileOrange TileBrown Aged","TileTan TileFire TileBrown","TileCream Hay TileTan","Shale Slate Basalt","Slate Shale Basalt","Basalt Shale Lead","Phyllite Suevite Shale","Hay TileTan TanBrick","Aged Ebony Basalt","Walnut Ebony Aged","Oak Walnut Ebony","Purpleheart Walnut Aged","OldCopper TileCopper Slate","Copper OldCopper TileRed","GreenMarble Peridotite DaubGreen","Lead Shale Basalt","Kimberlite KimberRaw Slate","Plaster Chalk DaubLight","PaintViolet Purpleheart Aged","DaubGreen Peridotite MudDark","Glass Glass Glass"};
  /// <summary>What stands on the plot.</summary>
  public void Plan()
  {
   Setup();switch(kind){case 0:Chapel();break;case 1:Coven();break;case 2:Twins();break;case 3:Legs();break;case 4:Hat();break;case 5:Tree();break;case 6:Swamp();break;case 7:Mushroom();break;case 8:Ginger();break;case 9:Pumpkin();break;case 10:Crooked();break;case 11:Potion();break;case 12:Salem();break;case 13:Stars();break;case 14:Poison();break;case 15:Raven();break;case 16:Villa();break;case 17:Straw();break;case 18:Lace();break;case 19:Mansion();break;case 20:Queen();break;case 21:Academy();break;case 22:Crypt();break;case 23:Gate();break;}
   if(sign!="")Tafel(all[0].x0/(double)U/kx+1.6,Min(-2,all[0].z0/(double)U/kx-2.4),sign);Do(6,Rooms);if(ground>0)Umgebung();
  }
  public void Go(int at){g=home.At(at,0,0);shift=at;foreach(var m in all)most=Max(most,m.Y1);most+=B(14);DoAll();}
  // ---- parts these houses share ----
  /// <summary>Windows round a tower at cnt places; phase: where the first is, in quarter turns from the front towards the left; only where the air before them is free.</summary>
  void Kranz0(Mass m,int lev,int cnt,double phase,char k,double wide,double lo,double hi)=>Do(4,()=>
  {
   if(lev>=m.N)return;int y=m.ys[lev]+B(lo),h=Min(m.ys[lev+1]-Slab-V(4,2,1,1),m.ys[lev]+B(hi))-y,n=Max(1,B(wide));if(h<V(6,3,2,1))return;for(int i=0;i<cnt;i++)
   {
    double an=(phase+4.0*i/cnt)*PI/2,sx=Sin(an),sz=-Cos(an);bool ok=true;foreach(double d in new[]{0.3,0.9}){int x=(int)Floor(m.mx+sx*(m.rr+d*U)),z=(int)Floor(m.mz+sz*(m.rr+d*U));ok&=g.Get(x,y+h/2,z)==0&&!all.Exists(o=>o!=m&&o.hollow&&o.Ist(x,z)&&y+h>o.low&&y<o.Y1);}foreach(double u in new[]{-0.5,0,0.5}){double b=an+u*(n+4)/m.rr;ok&=g.Get((int)Floor(m.mx+Sin(b)*(m.rr-Vd(2.5,1.5,0.9,0.5))),y+h/2,(int)Floor(m.mz-Cos(b)*(m.rr-Vd(2.5,1.5,0.9,0.5))))!=0;}if(!ok)continue;
    Win w=k=='z'?new Win{r=Min(n,h)/2.0,head=9,h=(int)Ceiling(Min(n,h)/2.0),back=V(3,2,1,0),glass=1,G=Pane(i+lev*5),B=F,M=F,T=holzig?F:T,S=T,cols=Q<2?2:1,frame=Q<2?1:0,step=Q==0?new[]{-1,-1}:Q==1?new[]{-1}:new int[0]}:Spitz(n,h,k=='l'?4:k=='R'?0:spitzK,i+lev*5,k=='l'?1:0,holzig);PutRound(g,m.mx,m.mz,m.rr,m.rund==8?8:0,an,y,w,Wall0+V(3,1,1,1));
   }
  });
  /// <summary>An open porch: posts, a beam and arches between them; its roof is set on it like on a house. sides: where it is open (f b l r); nx, nz: bays. form: 0 braces, 1 pointed arches of lattice, 2 turned posts with a row of spindles, 3 pillars with pointed arches of stone.</summary>
  Mass Laube(double x0,double z0,double x1,double z1,double high,int y0,string sides,int nx,int nz,int form,double post=0.35,byte c=0)
  {
   if(c==0)c=form==3?S:W;nx=Max(1,(int)Round(nx*(kx<0.85?0.75:1)));int yt=y0+(int)Round(B(high)*ky);var m=new Mass{x0=X(x0),z0=X(z0),x1=X(x1),z1=X(z1),th=Wall0,wall=c,hollow=false,use="-",low=yt-1,no=60+yane.Count,ys=new[]{yt-1,yt}};if(post>0)Do(5,()=>
   {
    int p=Max(1,B(post)),bh=V(form==3?9:5,form==3?5:3,1,1);foreach(char q in sides)
    {
     int s=q=='f'?0:q=='r'?1:q=='b'?2:3;var w=Face(g,m.x0,m.z0,m.x1,m.z1,s);int n=s%2==0?m.x1-m.x0:m.z1-m.z0,k=s%2==0?nx:nz,d0=form==3?0:p/2-V(1,1,0,0),d1=form==3?p:d0+V(2,1,1,1);w.Box(0,yt-bh,0,n,yt,p,c);for(int i=0;i<=k;i++)
     {
      int c0=Clamp(Edge(n,k,i)-p/2,0,n-p);if(form==2&&Q<2){int y1=yt-bh;for(int y=y0;y<y1;y++){double v=(y-y0)/(double)(y1-y0);int e=v<0.14||v>0.62&&v<0.7||v>0.93?0:v<0.18||v>0.58&&v<0.62||v>0.7&&v<0.74?1:V(1,1,0,0);if(Q==0&&v>0.2&&v<0.56)e=v<0.38?1:2;if(p-2*e<1)e=0;w.Box(c0+e,y,e,c0+p-e,y+1,p-e,c);}}else w.Box(c0,y0,0,c0+p,yt-bh,p,c);if(Q<2&&form!=2){int o=V(2,1,0,0);w.Box(c0-o,y0,-o,c0+p+o,y0+V(form==3?8:4,2,0,0),p+o,form==3?T:c);if(form==3)w.Box(c0-o,y0+(yt-y0)*52/100,-o,c0+p+o,y0+(yt-y0)*52/100+V(4,2,0,0),p+o,T);}if(i==k)break;
      int a0=c0+p,a1=Clamp(Edge(n,k,i+1)-p/2,0,n-p),l=a1-a0;if(l<2||Q>2)continue;int hh=form==3?Min(l*9/10,(yt-bh-y0)*48/100):form==1?Min(l*7/10,B(1.1)):Min(l/3,B(0.6));if(form==2&&Q<2){int y1=yt-bh,y2=y1-V(8,4,0,0);w.Box(a0,y2-V(2,1,0,0),d0,a1,y2,d1,c);for(int x=a0+1;x<a1;x+=V(4,3,2,2))w.Box(x,y2,d0,x+V(1,1,1,1),y1,d1,c);foreach(int e in new[]{0,1})for(int j=0;j<hh;j++){int r=(int)(hh*(1-Sqrt(Max(0,1-Sq(1-j/(double)hh)))));int xx=e==0?a0+j:a1-1-j;w.Box(xx,y2-V(2,1,0,0)-r-V(2,1,0,0),d0,xx+1,y2-V(2,1,0,0),d1,r<1?c:c);}continue;}
      for(int x=0;x<l;x++){double u=Abs(x+0.5-l/2.0)/(l/2.0);double ar=form==0?Max(0,u-1+hh/(l/2.0))*(l/2.0):hh*(1-Sqrt(Max(0,1-Pow(u,1.6)))*(1-0.0));if(form==1||form==3){double q2=1-(Sqrt(Max(0,4-Sq(1+u)))/1.7320508);ar=hh*q2;}int top=yt-bh,lo=top-(int)Round(ar);for(int y=lo;y<top;y++){bool on=form!=1||y-lo<V(3,2,1,1)||Q==0&&((x+y)%5==0||(x-y+500)%5==0)||Q==1&&(x+y)%3==0;if(on)w.Box(a0+x,y,d0,a0+x+1,y+1,d1,c);}if(Q<2&&form==1&&ar<V(3,2,1,1))w.Box(a0+x,top-V(3,2,1,1),d0,a0+x+1,top,d1,c);}
     }
    }
   });return m;
  }
  /// <summary>A crooked chimney. krumm: how far it leans about, in blocks.</summary>
  void Esse(double x,double z,double wide,int y0,double high,double krumm,byte c,bool rauch=false){int cx=X(x),cz=X(z),w=Max(1,B(wide));Do(5,()=>{int h=B(high);krumm*=a["crook"]/100.0;for(int i=0;i<h;i++){double u=i/(double)h;int o=(int)Round(krumm*U*Sin(u*PI*1.7)*0.6),x0=cx-w/2+o,z0=cz-w/2+(int)Round(krumm*U*0.4*Sin(u*PI*1.2+0.4)-krumm*U*0.16);byte b=Hash01(i/V(4,2,1,1),seed,9)<0.3?Like(c):c;bool cap=i>h-V(6,3,2,1);int e=cap&&i<h-V(2,1,0,0)?V(2,1,Q==2&&w<3?0:1,0):0;if(i>=h-V(5,2,0,0)&&Q<2)Shell(g,x0-e,z0-e,x0+w+e,z0+w+e,y0+i,y0+i+1,V(4,2,1,1),cap?S2:b);else g.Box(x0-e,y0+i,z0-e,x0+w+e,y0+i+1,z0+w+e,cap?S2:b);}most=Max(most,y0+h+2);});}
  /// <summary>A sign of stone on a wall: 0 an ankh with a lozenge over it, 1 a crescent and a star, 2 a crest; cx: the middle along the wall, y0: its foot, h: its height in voxels.</summary>
  void Relief(Mass m,int s,int y0,int h,int what)=>Do(5,()=>
  {
   var w=Of(m,s);int n=m.Long(s),o=V(3,2,1,1);double c=n/2.0,t=Max(V(5,3,1,1),h*0.09)/2,r=h*0.24;for(int x=0;x<n;x++)for(int y=0;y<h;y++){double u=x+0.5-c,v=y+0.5;bool on=false;if(what==0){double cy=h-r-0.5,d=Sqrt(Sq(u)+Sq((v-cy)*0.92));on=Abs(u)<t*(1+0.5*Max(0,1-v/(h*0.3)))&&v<cy-r+t||Abs(v-(cy-r-t))<t&&Abs(u)<h*0.27||Abs(d-r+t)<t||Abs(u)+Abs(v-cy)*0.75<r*0.4;}else if(what==1){double cy=h/2.0,q=h*0.46;on=Sq(u)+Sq(v-cy)<q*q&&Sq(u-q*0.42)+Sq(v-cy-q*0.1)>Sq(q*0.78);}else{double cy=h*0.55,q=h*0.42;on=Abs(u)<q*(v>cy-q*0.2?0.8:0.8*Sqrt(Max(0,v/(cy-q*0.2))))&&v<cy+q&&!(Abs(u)<q*0.8-2*t&&v<cy+q-2*t&&v>q*0.35&&Abs(u+v-cy)>t&&Abs(u-v+cy)>t);}if(on&&w.Get(x,y0+y,0)!=0&&w.Get(x,y0+y,-1)==0)w.Box(x,y0+y,-o,x+1,y0+y+1,0,T);}
  });
  /// <summary>Blocks that carry something that stands out: along a side of a box, their top at y.</summary>
  void Konsolen(Mass m,int s,int y,double deep,int k,byte c,double wide=0.3)=>Do(5,()=>{var w=Of(m,s);int n=m.Long(s),wd=Max(1,B(wide)),d=Max(1,B(deep)),h=Max(1,(int)(d*1.1));for(int i=0;i<=k;i++){int x0=Clamp(Edge(n,k,i)-wd/2,0,n-wd);if(w.Get(x0,y-h/2-1,0)==0)continue;for(int z=0;z<d;z++){int hh=Max(1,(int)Round(h*Sqrt(1-z/(double)d)));for(int x=x0;x<x0+wd;x++)if(w.Get(x,y-hh,-z-1)==0)w.Box(x,y-hh,-z-1,x+1,y,-z,c);}}});
  /// <summary>Steps in half rounds before a door; c: its middle along the wall of a box.</summary>
  void Rundstufen(Mass m,int s,double at,double r,byte c)=>Do(5,()=>{var w=Of(m,s);int cx=at<0?m.Long(s)/2:X(at),y1=m.ys[0],rise=V(8,4,2,1),k=Max(1,(int)Ceiling(y1/(double)rise)),run=V(8,4,2,1);for(int i=0;i<k;i++){int q=B(r)+(k-1-i)*run-(i==0?0:0),yb=y1*i/k,yt=y1*(i+1)/k-(k==1?0:0);if(i==k-1&&k>1)q=B(r);for(int x=-q;x<q;x++)for(int z=0;z<q;z++)if(Sq(x+0.5)+Sq(z+0.5)<q*q)for(int y=yb;y<yt;y++)if(w.Get(cx+x,y,-z-1)==0)w.Set(cx+x,y,-z-1,c);}});
  /// <summary>A round window on a tube that looks out of a hat or a cap; an4: to which side, y: its middle.</summary>
  void Guckloch(Mass o,int an4,int y,double rad,byte c)=>Do(5,()=>{if(Q>2)return;var w=g.At((int)Floor(o.mx),0,(int)Floor(o.mz),an4);double r=Max(1,rad*U),rim0=r+V(3,2,1,1);int f=(int)Ceiling(rim0),far=(int)o.rr+B(4),d1=(int)o.rr-Wall0;int last=0;for(int d=d1;d<far;d++)if(w.Get(0,y,-d)!=0)last=d;if(last==0)return;int end=last+V(5,3,1,1),d0=(int)o.rr-Wall0-1;for(int d=d0;d<end;d++)for(int x=-f;x<f;x++)for(int v=-f;v<f;v++){double q=Sqrt(Sq(x+0.5)+Sq(v+0.5));if(q>rim0)continue;bool ring=q>r;if(ring){if(d>o.rr-Wall0&&(w.Get(x,y+v,-d-1)!=0||d>last-V(9,5,2,1)))w.Set(x,y+v,-d-1,c);}else w.Set(x,y+v,-d-1,0);}for(int x=-f;x<f;x++)for(int v=-f;v<f;v++)if(Sq(x+0.5)+Sq(v+0.5)<=r*r+0.1)w.Set(x,y+v,-end+V(1,1,0,0),Q<2&&(Abs(x+0.5)<1||Abs(v+0.5)<1)?F:Pane(y));});
  /// <summary>A bridge of boards on ropes between two doors at the same height; along x.</summary>
  void Seilbruecke(int x0,int x1,int cz,int y,int hw)=>Do(5,()=>{int n=x1-x0,sag=Min(n/9,V(26,13,6,3)),rh=V(15,8,4,2),t=V(2,1,1,1);for(int i=0;i<n;i++){double u=(i+0.5)/n;int yy=y-(int)Round(sag*4*u*(1-u)),ry=y+rh-(int)Round((sag-V(3,2,1,0))*4*u*(1-u));g.Box(x0+i,yy-t,cz-hw,x0+i+1,yy,cz+hw,i/V(4,2,2,2)%2==0?W:W2);foreach(int z in new[]{cz-hw,cz+hw-1}){g.Box(x0+i,ry,z,x0+i+1,ry+V(2,1,1,1),z+1,Ma("Hay"));if(i%V(12,6,3,3)==V(6,3,1,1))g.Box(x0+i,yy,z,x0+i+1,ry,z+1,Ma("Hay"));}}});
  /// <summary>A branch or a root: a line of wood that gets thinner.</summary>
  void Ast(Pen p,double x0,double y0,double z0,double x1,double y1,double z1,double r0,double r1,byte c,byte c2){double l=Max(Abs(x1-x0),Max(Abs(y1-y0),Abs(z1-z0)));int n=Max(1,(int)(l*1.5));for(int i=0;i<=n;i++){double u=i/(double)n,x=x0+(x1-x0)*u,y=y0+(y1-y0)*u,z=z0+(z1-z0)*u,r=Max(0.75,r0+(r1-r0)*u);int f=(int)Ceiling(r)+1;for(int a=(int)Floor(x)-f;a<=x+f;a++)for(int b=(int)Floor(y)-f;b<=y+f;b++)for(int d=(int)Floor(z)-f;d<=z+f;d++)if(Sq(a+0.5-x)+Sq(b+0.5-y)+Sq(d+0.5-z)<=r*r&&b>=0&&p.Get(a,b,d)==0)p.Set(a,b,d,Hash01(a/2+d,b/V(7,4,2,1),6)<0.3?c2:c);}}
  /// <summary>A bare tree; its height in blocks.</summary>
  void Totbaum(double x,double z,double high,int no)=>Do(7,()=>{int cx=X(x),cz=X(z);if(g.Get(cx,0,cz)!=0)return;byte c=Ma("Aged"),c2=Ma("Ebony");double h=B(high),lx=(Hash01(no,1,seed)-0.5)*h*0.25,lz=(Hash01(no,2,seed)-0.5)*h*0.2;Ast(g,cx,0,cz,cx+lx,h*0.5,cz+lz,h*0.055,h*0.035,c,c2);for(int i=0;i<4;i++){double an=i*PI/2+Hash01(no,i,5);Ast(g,cx,2,cz,cx+Sin(an)*h*0.13,0,cz+Cos(an)*h*0.13,h*0.03,0.8,c,c2);}int m=V(7,6,5,4);for(int i=0;i<m;i++){double an=i*2.4+no,y0=h*(0.32+0.18*i/m),l=h*(0.34+0.16*Hash01(no,i,7)),t=y0/(h*0.5),sx=cx+lx*t,sz=cz+lz*t,ex=sx+Sin(an)*l*0.62,ey=y0+l*0.85,ez=sz+Cos(an)*l*0.62;Ast(g,sx,y0,sz,ex,ey,ez,h*0.024,0.75,c,c2);if(Q<3)for(int j=0;j<2;j++){double v=0.45+0.25*j,qx=sx+(ex-sx)*v,qy=y0+(ey-y0)*v,qz=sz+(ez-sz)*v,bn=an+(j==0?1.1:-1.0);Ast(g,qx,qy,qz,qx+Sin(bn)*l*0.3,qy+l*0.3,qz+Cos(bn)*l*0.3,h*0.012,0.75,c,c2);}}});
  /// <summary>A headstone. art: 0 round head, 1 pointed, 2 a cross, 3 an obelisk, 4 a leaning slab.</summary>
  void Grab(double x,double z,int art,int no)=>Do(7,()=>{int cx=X(x),cz=X(z),w=V(5,3,1,1),h=V(14,7,4,2),t=V(4,2,1,1);byte c=Ma(no%3==0?"Granite":no%3==1?"Suevite":"Andesite"),d=Ma("Dirt");if(g.Get(cx,0,cz)!=0||g.Get(cx+w,0,cz)!=0||g.Get(cx-w,0,cz)!=0)return;var p=g.At(cx,0,cz);if(Q<3)p.Box(-w,0,-B(1.4),w,V(2,1,1,1),0,d);if(Q>1){p.Box(art==2||Q==3?0:-w,0,0,w,h,1,c);if(art==2&&Q==2)p.Box(-1,h-2,0,2,h-1,1,c);return;}p.Box(-w-1,0,0,w+1,V(3,2,0,0),t+1,c);for(int a=-w;a<w;a++)for(int y=0;y<h;y++){double u=Abs(a+0.5),v=y+0.5-(h-w);bool on=art switch{0 or 4=>v<0||u*u+v*v<=w*w,1=>u<=Min(w,(h-y)*0.75),2=>u<V(2,1,0,0)||Abs(y-h*0.68)<V(2,1,0,0),_=>u<=w*(1-y/(double)h*0.6)};if(!on)continue;int o=art==4?y/V(7,5,1,1):0;bool mark=Q==0&&art!=2&&art!=3&&(Abs(a+0.5)<3&&(y==h*6/10||y==h*6/10-2));p.Box(a,y,o+(mark?1:0),a+1,y+1,o+t,c);}});
  /// <summary>An iron fence along x or z on a low wall.</summary>
  void Zaun(double x0,double z0,double x1,double z1,bool holz)=>Do(7,()=>{bool ax=Abs(x1-x0)>Abs(z1-z0);int a0=X(Min(x0,x1)),a1=X(Max(x0,x1)),b0=X(Min(z0,z1)),b1=X(Max(z0,z1)),n=ax?a1-a0:b1-b0,h=V(22,11,5,3),t=V(2,1,1,1);for(int i=0;i<n;i++){int x=ax?a0+i:a0,z=ax?b0:b0+i;void Bx1(int y0,int y1,byte c,int wd){if(ax)g.Box(x,y0,z,x+1,y1,z+wd,c);else g.Box(x,y0,z,x+wd,y1,z+1,c);}if(g.Get(x,V(3,2,1,1),z)!=0)continue;if(holz){int p=V(6,3,2,2);if(i%p<V(4,2,1,1))Bx1(0,h*7/10+(i/p%2==0?0:V(2,1,0,0)),W,1);foreach(int y in new[]{h/5,h/2})Bx1(y,y+V(2,1,1,1),W2,t);continue;}Bx1(0,V(4,2,1,1),S2,V(4,2,1,1));int q=V(5,3,2,2);if(i%q==0)Bx1(0,h+(i/q%2==0?V(2,1,0,0):0),M,1);foreach(int y in new[]{V(7,4,2,1),h-V(4,2,1,1)})Bx1(y,y+1,M,1);}foreach(int i in new[]{0,n-V(6,3,1,1)}){int x=ax?a0+i:a0,z=ax?b0:b0+i,w=V(6,3,1,1);if(holz||Q>2)continue;int xx=ax?x:x-1,zz=ax?z-1:z;g.Box(xx,0,zz,xx+w,h+V(4,2,1,1),zz+w,S2);if(Q<2)g.Box(xx-1,h+V(4,2,0,0),zz-1,xx+w+1,h+V(6,3,0,0),zz+w+1,T);}});
  /// <summary>What stands round a house when it is asked for.</summary>
  void Umgebung()
  {
   double x0=1e9,x1=-1e9,z0=1e9,z1=-1e9;foreach(var m in all){x0=Min(x0,m.x0/(kx*U));x1=Max(x1,m.x1/(kx*U));z0=Min(z0,m.z0/(kx*U));z1=Max(z1,m.z1/(kx*U));}x0-=3.4;x1+=3.4;z0-=6.4;z1+=1.6;double mid=(x0+x1)/2;if(ground<3){bool holz=ground==2;Zaun(x0,z0,mid-1.2,z0,holz);Zaun(mid+1.2,z0,x1,z0,holz);Zaun(x0,z0,x0,z1,holz);Zaun(x1,z0,x1,z1,holz);}
   int no=0;if(ground==1){for(double x=x0+1.6;x<x1-1;x+=2.3)for(double z=z0+2.4;z<z0+5;z+=2.4)if(Abs(x-mid)>1.5){no++;if(Hash01(no,3,seed)<0.82)Grab(x+(Hash01(no,4,seed)-0.5)*0.7,z,(int)(Hash01(no,5,seed)*5),no);}for(double z=z0+7.4;z<z1-0.6;z+=2.6)foreach(double x in new[]{x0+1.4,x1-1.4}){no++;Grab(x,z,(int)(Hash01(no,5,seed)*5),no);}Totbaum(x0+1.4,z0+1.3,5.4,3);}
   if(ground==2){for(double x=x0+1.5;x<x1-1;x+=1.7)for(double z=z0+1.4;z<z0+5;z+=1.5)if(Abs(x-mid)>1.6){int i=++no;double px=x+(Hash01(i,4,seed)-0.5)*0.6,pz=z;if(Hash01(i,6,seed)<0.62)Do(7,()=>{int cx=X(px),cz=X(pz);if(g.Get(cx,0,cz)==0)Kuerbis(cx,0,cz,Vd(8,4,2,1)*(0.6+0.5*Hash01(i,7,seed)),i%3==0,0);});}Totbaum(x1-1.5,z0+1.6,5,5);}
   if(ground==3){Totbaum(x0+1.2,z0+2.4,8,1);Totbaum(x1-1.2,z0+3.4,7,2);Totbaum(x0+1,z1-1,9,4);Totbaum(x1-0.8,z1-1.4,8,6);}
  }
  /// <summary>Things on a house if they are wanted: ravens on a ridge.</summary>
  void Raben(Yane r,params double[]at){if(!deko)return;Do(8,()=>{int n=r.lx?r.bx-r.ax:r.bz-r.az;var p=Quer(r,0);foreach(double u in at){int q=(int)(n*u);p.Where(q,0,out int x,out int z);int y=Hoch(x-shift,z);if(y<r.y)continue;Rabe(x-shift,y,z,r.lx?0:1);}});}
  void Katzen(Mass m,int s,double at,int y){if(!deko)return;Do(8,()=>{var w=Of(m,s);int x=X(at);w.Where(x,-V(6,3,1,1),out int wx,out int wz);int yy=y;while(yy>0&&g.Get(wx-shift,yy-1,wz)==0)yy--;if(g.Get(wx-shift,yy+2,wz)==0)Katze(wx-shift,yy,wz,s);});}
  // ---- houses of witches ----
  /// <summary>A pillar of two stems wound round each other.</summary>
  void Zopf(double x,double z,int y0,int y1,double r0,byte c){int cx=X(x),cz=X(z);Do(5,()=>{double r=r0*U;if(Q>1){g.Box(cx-Max(1,(int)r),y0,cz-Max(1,(int)r),cx+Max(1,(int)r),y1,cz+Max(1,(int)r),c);return;}int e=V(12,6,1,1);Drum(g,cx,cz,y0,y0+e/2,r*1.5,0,0,T);Drum(g,cx,cz,y1-e/2,y1,r*1.5,0,0,T);for(int y=y0;y<y1;y++){double an=y/(double)V(26,13,1,1)*PI;foreach(double a in new[]{an,an+PI})Drum(g,cx+Sin(a)*r*0.5,cz+Cos(a)*r*0.5,y,y+1,r*0.62,0,0,a==an?c:Like(c));}});}
  void Chapel()
  {
   string st=St("4.6 4.6");var m=Bx(0,0,9,11.4,0,st,0,-1,"CEJ");m.loft="o";var n=Bx(9,2.7,18,9.9,0,"4.6",0,-1,"R");n.loft="o";var t=Bx(9,-2.7,14.4,2.7,0,st+" 4",0,-1,"YQJQ");t.haupt=true;var l=Bx(18,3.4,20.9,9.2,0,"2.9",0,-1,"Q");l.loft="-";
   var r=Dach1(m,'k',1.7,0.9,0.8,0,2,0.44);Dach1(n,'k',1.25,0.7,0.6,-4,0,0.36);Dach1(t,'h',2.4,0.9,-1,0,0,0.56);Dach1(l,'l',0.8,0.6,0.4);
   Fr(m,0,"k1.5*2.7:0.1:3.6","P2.6:0.8:4.1");Fr(m,1,"l0.9*2.7:0.9:3.7",".5 P1.2:0.7:3.6 . J1.7 . P1.2:0.7:3.6 .5");Fr(m,2,"t2.7:0.9:3.8","P1.3:0.8:3.7 . P1.3:0.8:3.7");Fr(m,3,"","l0.9*2.8:1.6:3.8");Fr(n,0,"l0.8*1.5:0.9:3.7");Fr(n,2,"l0.8*1.8:0.9:3.7");Fr(t,0,"j1.4","l0.9:1:3.7","P1.5:0.8:3.2");Fr(t,1,"l0.7:1:3.2","l0.8:1:3.6","P1.5:0.8:3.2");Fr(t,3,"l0.7:1:3.2","l0.8:1:3.6","P1.5:0.8:3.2");Fr(t,2,"","","P1.5:0.8:3.2");Fr(l,0,"R0.8");Fr(l,2,"d1");Fr(l,3,"R0.8*2");Gf(m,0,'y',1.6,2.2,1.6);
   if(m.N>1)Fries(m,m.ys[1]+V(4,2,1,1),T);Fries(t,t.Y1,T);Streben(m,0,3,0.7,0.7,m.ys[1]-B(0.9));Streben(m,1,4,0.8,0.9,m.ys[1]-B(0.4));Streben(m,2,3,0.8,0.9,m.ys[1]-B(0.4));Streben(n,2,4,0.7,0.8,n.Y1-B(0.6));
   if(m.N>1){int y=m.ys[1];Platte(-3.6,3.7,0,7.7,y,V(6,3,1,1),S,T);Rail(-3.6,3.7,0,7.7,y,"frb",6);foreach(double z in new[]{4.1,7.3})Zopf(-3.1,z,0,y-V(6,3,1,1),0.34,S);Konsolen(m,1,y-V(6,3,1,1),0.6,4,T);}Lampen(t,0,-1,1.1,2.3);Stufen(11.7,-2.7,0,1.8,Slab,0,S2);Raben(r,0.3,0.62);
  }
  void Coven()
  {
   string st=St("4.4 4.4");var m=Bx(0,0,9.6,15,0,st,0,-1,"CE");m.loft="o";var t=Bx(1.9,-5.5,7.7,0,0,st+" 4.2 3.6",0,-1,"NQOJ");t.haupt=true;var r=Dach1(m,'k',1.55,0.35,0.5,-3,2,0.3);Dach1(t,'h',3.3,0.3,-1,0,0,0.5);
   string w=".5 l0.8:1:3.6 . l0.8:1:3.6 . l0.8:1:3.6 . l0.8:1:3.6 . l0.8:1:3.6 .5";Fr(m,1,w,w);Fr(m,3,".5 l0.8:1:3.6 . l0.8:1:3.6 . j1.3 . l0.8:1:3.6 . l0.8:1:3.6 .5",w);Fr(m,2,"t2.6:0.9:3.8","P2.4:0.7:3.9");Fr(m,0,"","");Fr(t,0,"",m.N>1?"k0.9:0.4:3.6 .5 k0.9:0.4:3.6":"P1.6:0.6:3.6","P1.6:0.6:3.6","l0.8 .6 l0.8");foreach(int s in new[]{1,3})Fr(t,s,"","l0.8:0.9:3.5","P1.4:0.6:3.6","l0.8 .6 l0.8");Fr(t,2,"","","","l0.8 .6 l0.8");Gf(m,2,'z',1.2,1.8,1.2);
   Relief(t,0,B(0.5),B(4.4*ky+0.3),0);foreach(int s in new[]{1,3})Streben(m,s,5,0.7,0.9,m.Y1+B(0.5),true);Streben(m,2,3,0.8,0.8,m.Y1-B(1.2));Do(5,()=>{if(Q>2)return;foreach(int x in new[]{t.x0,t.x1})foreach(int z in new[]{t.z0,t.z1})Fiale(2*x+(x==t.x0?1:-1)*B(0.35),2*z+(z==t.z0?1:-1)*B(0.35),t.Y1-B(0.4),Max(1,B(0.5)),B(2));});Fries(t,t.ys[Min(2,t.N)],T);Fries(t,t.Y1,T);Rundstufen(m,3,-1,1.7,S2);Lampen(m,3,-1,1.15,2.2);Raben(r,0.75);
  }
  void Twins()
  {
   string st=St("4.2 3.4 3.4 3.4");var ts=new Mass[2];for(int i=0;i<2;i++)
   {
    double x0=i==0?0:18.6;var t=Bx(x0,0,x0+7,7,0,st,0,-1,i==0?"QXBO":"YRKB");ts[i]=t;Do(1,()=>{foreach(int x in new[]{t.x0,t.x1})foreach(int z in new[]{t.z0,t.z1})Drum(g,x,z,0,t.Y1,B(0.85),0,0,S);});Fr(t,0,"j1.4","l0.8:1:2.9","P1.3:0.8:2.8","l0.8:1:2.9");Fr(t,2,"l0.45:1.4:2.6","l0.8:1:2.9","P1.3:0.8:2.8","l0.8:1:2.9");foreach(int s in new[]{1,3}){var rows=new[]{"l0.45:1.4:2.6","l0.8:1:2.9","l0.8:1:2.9","l0.8:1:2.9"};if(s==(i==0?3:1)&&t.N>1)rows[Min(2,t.N-1)]="j1.2";if(i==1&&s==3&&t.N>1)rows[Min(2,t.N-1)]="";Fr(t,s,rows);}
    byte was=S;S=W;var o=Bx(x0-1,-1,x0+8,8,t.Y1,"3.9",W,3,i==0?"J":"E");S=was;o.loft="o";for(int s=0;s<4;s++){Konsolen(t,s,t.Y1,1,3,T,0.45);Fr(o,s,"A1.2*1.9:0.95:2.55");}var r=Dach1(o,'h',1.35,1.5,-1,0,0,0.62);foreach(int s in new[]{0,1,2,3})Zwerch(r,s,s%2==0?x0+3.5:3.5,3.4,1.3,0.1,0.5);Stufen(x0+3.5,0,0,2,Slab,0,S2);Lampen(t,0,-1,1.1,2.3);Raben(r,0.5);
   }
   var a0=ts[0];var b0=ts[1];int lev=Min(2,a0.N-1);if(lev>0){Seilbruecke(a0.x1,b0.x0,(a0.z0+a0.z1)/2,a0.ys[lev],B(0.7));var e=Haenge(25.95,3.5,1.7,b0.ys[lev],"3",S,-1,8,1.8);Kranz0(e,0,8,0,'l',0.7,0.7,2.6);Hut1(e.mx,e.mz,e.Y1,e.rr+B(0.8),e.rr,8,B(4.2),0.62,0,0);}
  }
  /// <summary>A leg of a hen: thigh, knee bent back, shank, toes with claws.</summary>
  void Huehnerbein(double x,double z,int y1,double k){int cx=X(x),cz=X(z);Do(5,()=>{byte c=Ma("TileFire"),c2=Ma("TileTan"),kl=Ma("Basalt");double u=U*k;Ast(g,cx,y1,cz,cx,y1*0.56,cz+0.95*u,0.52*u,0.32*u,c,c2);Ast(g,cx,y1*0.56,cz+0.95*u,cx,0.32*u,cz-0.1*u,0.3*u,0.2*u,c,c2);foreach(double a in new[]{-0.75,0,0.75}){double ex=cx+Sin(a)*1.35*u,ez=cz-0.1*u-Cos(a)*1.35*u;Ast(g,cx,0.3*u,cz-0.1*u,ex,0.16*u,ez,0.2*u,0.15*u,c,c2);Ast(g,ex,0.18*u,ez,ex+Sin(a)*0.34*u,0.04*u,ez-Cos(a)*0.34*u,0.1*u,0.05*u,kl,kl);}Ast(g,cx,0.3*u,cz-0.1*u,cx,0.14*u,cz+0.75*u,0.18*u,0.12*u,c,c2);});}
  /// <summary>Crossed boards with the heads of horses on a gable.</summary>
  void Pferde(Yane r)=>Do(5,()=>{if(Q>2)return;foreach(int s in new[]{0,1}){if((r.zu&(r.lx?s==0?2:8:s==0?1:4))!=0)continue;var p=Quer(r,s);p.Where(0,0,out int x,out int z);int y=Max(Dh(r,x-shift,z),Dh(r,x-shift-(r.lx?0:1),z-(r.lx?1:0))),h=V(22,11,3,2),t=V(3,2,1,1);if(y<0)continue;foreach(int f in new[]{-1,1})for(int i=-V(8,4,1,1);i<h;i++){int d=(int)Round(i*0.62)*f;p.Box(f<0?0:t/2,y+i,d-t/2,f<0?t/2+1:t,y+i+1,d-t/2+t,T);if(i==h-1){p.Box(f<0?0:t/2,y+i,Min(d,d+f*V(7,4,1,1)),f<0?t/2+1:t,y+i+t,Max(d,d+f*V(7,4,1,1))+1,T);if(Q<2)p.Box(f<0?0:t/2,y+i+t,d-1,f<0?t/2+1:t,y+i+t+V(3,2,0,0),d+1,T);}}}});
  void Legs()
  {
   int y=(int)Round(B(3.4)*ky);shade=1;var m=Bx(0,0,6.4,5.8,y,"2.9",0,-1,"Z");m.loft="A";var r=Dach1(m,'k',1.3,0.9,1.1,0,2,0.2);Platte(0,0,6.4,5.8,y,Slab,W2,W2);Deck(0.5,-2,5.9,0,y,Slab);foreach(double x in new[]{1.4,5})Do(5,()=>g.Box(X(x)-B(0.2),y-Slab-B(0.4),X(-2),X(x)+B(0.2),y-Slab,X(5.8)+B(0.3),W));foreach(double z in new[]{1.4,4.2})Do(5,()=>g.Box(X(0),y-Slab-B(0.7),X(z)-B(0.18),X(6.4),y-Slab-B(0.4),X(z)+B(0.18),W2));
   Huehnerbein(1.4,2.5,y-Slab-B(0.4),1);Huehnerbein(5,2.9,y-Slab-B(0.4),1);Rail(0.5,-2,5.9,0,y,"frl",9);Stufen(4.8,-2,0,1.2,y,0,W,false,0);Fr(m,0,"R0.8 . d1.05 . z0.9");Fr(m,1,"R0.9 . R0.9");Fr(m,3,"R0.9 . R0.9");Fr(m,2,"R0.9");Gf(m,0,'z',0.9,0.7,0.9);Gf(m,2,'R',0.7,0.7,1);Pferde(r);Esse(5.2,4.4,0.85,m.ys[0],7.6*ky,0.5,S2);Lampen(m,0,-1,0.95,2,true);Raben(r,0.6);Besen(m,0,4.8);Katzen(m,0,1.4,y);
  }
  /// <summary>A band round a hat with a buckle at the front.</summary>
  void Hutband(double mx,double mz,int y0,int y1,double far,byte c)=>Do(3,()=>{int f=(int)far+2;for(int x=(int)mx-f;x<mx+f;x++)for(int z=(int)mz-f;z<mz+f;z++)for(int y=y0;y<y1;y++){byte b=g.Get(x,y,z);if(b==0||b!=R&&b!=R2&&b!=R3)continue;bool aus=g.Get(x+1,y,z)==0||g.Get(x-1,y,z)==0||g.Get(x,y,z+1)==0||g.Get(x,y,z-1)==0||g.Get(x,y+1,z)==0;double u=x+0.5-mx;int v=y-y0,h=y1-y0;bool sn=z<mz&&Abs(u)<h*0.62&&Q<3;bool loch=sn&&Abs(u)<h*0.62-V(3,2,1,1)&&v>=V(3,2,1,1)&&v<h-V(3,2,1,1);g.Set(x,y,z,aus&&sn&&!loch?Ma("Gold"):c);}});
  void Hat()
  {
   var m=Rd(4.7,4.7,4.2,0,"3.2",0,-1,"Z");var o=Rd(4.7,4.7,2.8,m.Y1,"2.5",0,0,"B");int y=m.Y1,h=(int)(B(11.5)*pitchK/100.0);Hut1(m.mx,m.mz,y,m.rr+B(1.5)*eaveK/100,m.rr,0,h,0.72,0.62*a["crook"]/100,0.72);Hutband(m.mx,m.mz,y+h*12/100,y+h*20/100,m.rr,C);Reif(m,B(0.9),B(0.9),V(2,1,0,0),S2);Fr(m,0,"j1.35");Kranz0(m,0,8,0.5,'P',1.1,0.95,2.45);Fr(m,2,"z1.1");foreach(int s in new[]{0,1,3})Guckloch(o,s,o.ys[0]+B(1.3),0.5,W);Esse(8.4,7.6,1,0,7.6*ky,0.75,S2);Lampen(m,0,-1,1.2,2.2,true);Besen(m,0,2.9);Rundstufen(m,0,-1,1.4,S2);Katzen(m,0,6.6,0);
  }
  /// <summary>Bark: streaks of kindred wood down a trunk.</summary>
  void Rinde(Mass m)=>Do(3,()=>{int f=(int)m.rr+B(1.7);byte c1=Like(m.wall),c2=W2;for(int x=(int)m.mx-f;x<m.mx+f;x++)for(int z=(int)m.mz-f;z<m.mz+f;z++)for(int y=m.low;y<m.Y1;y++){if(g.Get(x,y,z)!=m.wall)continue;if(g.Get(x+1,y,z)!=0&&g.Get(x-1,y,z)!=0&&g.Get(x,y,z+1)!=0&&g.Get(x,y,z-1)!=0)continue;double an=Atan2(x+0.5-m.mx,-(z+0.5-m.mz));double q=Hash01((int)Floor((an*m.rr+3*Sin(y/(double)V(13,7,3,2)))/V(3,2,1,1)),y/V(17,9,4,3),41);if(q<0.34)g.Set(x,y,z,c1);else if(q<0.5)g.Set(x,y,z,c2);}});
  void Tree()
  {
   var m=Rd(5.4,5.4,3.5,0,St("3.2 3"),0,0,"KBO");m.th+=V(3,2,0,0);m.prof=(y,an)=>{double v=y/(double)U,w=1-Exp(-Sq(Max(0,Abs(an)-0.36)/0.3)),k=Pow(Max(0,0.5+0.5*Sin(an*5+0.8)),2);double q=an-Round(an/(PI/2))*PI/2,s=1-Exp(-Sq(q/0.4));return m.rr*(0.95+s*(0.055*Sin(an*9+1)*(1+0.4*Sin(v*0.9))+0.03*Sin(an*13+v*1.3)))+w*k*B(1.5)*Exp(-v/0.75);};Rinde(m);int yt=m.Y1;double cr=a["crook"]/100.0;
   Hut1(m.mx,m.mz,yt,m.rr+B(0.9)*eaveK/100,m.rr,0,(int)(B(6.4)*pitchK/100.0),0.6,0.55*cr,2.6);Fr(m,0,"j1.35","z1.2:0.8:2.2");Fr(m,1,"z1.1:0.9:2.1","z1.1:0.8:2");Fr(m,2,"z1.1:0.9:2.1","z1.1:0.8:2");Fr(m,3,"z1.1:0.9:2.1","");
   int lev=m.N>1?1:0,yp=m.ys[lev];if(lev>0){var o=Haenge(9.1,5.4,1.6,yp,"2.7",W,0,0,1.6);Kranz0(o,0,6,0,'P',0.8,0.7,2.1);Hut1(o.mx,o.mz,o.Y1,o.rr+B(0.7),o.rr,0,B(3.6),0.6,0.5*cr,1);}
   Do(7,()=>{byte c=m.wall,c2=Like(m.wall);for(int i=0;i<6;i++){if(i==1&&m.N>1)continue;double an=(i+0.5)*PI/3+0.2,sx=Sin(an),sz=-Cos(an),y0=yt-B(1.5+0.5*(i%3)),r0=m.rr*0.92,l=B(3.2+0.7*Hash01(i,2,seed));double x0=m.mx+sx*r0,z0=m.mz+sz*r0,x1=x0+sx*l*0.55,z1=z0+sz*l*0.55,x2=x1+sx*l*0.35,z2=z1+sz*l*0.35;Ast(g,x0,y0,z0,x1,y0+l*0.22,z1,B(0.42),B(0.27),c,c2);Ast(g,x1,y0+l*0.22,z1,x2,y0+l*0.95,z2,B(0.27),Vd(1.4,0.8,0.75,0.75),c,c2);if(Q>2)continue;for(int j=0;j<3;j++){double u=0.25+0.3*j,bx=x1+(x2-x1)*u,by=y0+l*(0.22+0.73*u),bz=z1+(z2-z1)*u,bn=an+(j%2==0?1:-1)*0.95,q=l*(0.42-0.08*j);Ast(g,bx,by,bz,bx+Sin(bn)*q*0.8,by+q*0.75,bz-Cos(bn)*q*0.8,Vd(1.8,1,0.75,0.75),0.75,c,c2);}}});
   Lampen(m,0,-1,1.1,2.1,true);Katzen(m,0,5.2,0);
  }
  void Swamp()
  {
   int y=B(1.8);shade=1;var m=Bx(0,0,7.8,5.8,y,"3",0,-1,"Z");m.loft="A";var k=Bx(7.8,1,10.6,5.2,y,"2.6",0,-1,"Q");k.loft="-";var v=Laube(0,-2.3,7.8,0,2.25,y,"frl",3,1,0,0.28);var r=Dach1(m,'j',1.1,0.75,0.9,0,1,0.25);Dach1(k,'l',0.4,0.6,0.4);Dach1(v,'f',0.26,0.55,0.4);Platte(0,0,10.6,5.8,y,Slab,W2,W2);Deck(0,-2.3,7.8,0,y,Slab);
   foreach(double z in new[]{-2,0.4,2.9,5.4}){foreach(double x in new[]{0.3,2.7,5.1,7.5,10.2})if(x<8||z>0.5)Post(x,z,0,y-Slab,0.32,x%1>0.5?W:W2,true);Do(5,()=>g.Box(X(0),y-Slab-B(0.3),X(z)-B(0.12),X(z<0.5?7.8:10.6),y-Slab,X(z)+B(0.13),W2));}Rail(0,-2.3,7.8,0,y,"frl",9);Stufen(1.5,-2.3,0,1.3,y,0,W,false,0);Fr(m,0,"R1 . d1.05 . R1");Fr(m,1,"R0.9 . R0.9");Fr(m,2,"R0.9*2.4");Fr(m,3,"");Fr(k,0,"R0.8");Fr(k,3,"R0.8:0.8:1.8");Fr(k,2,"R0.8");Gf(m,1,'z',0.8,0.5,0.8);Esse(-0.6,3.4,1.15,0,7.8,0.4,S2);
   Lampen(m,0,-1,0.95,1.95,true);Raben(r,0.7);Besen(m,0,2.2);if(deko){Fass(6.9,-1.6,y);Do(8,()=>{if(Q<3)Katze(X(3.1),y,-B(1.8),1);});}Do(7,()=>{if(Q>1||!lampen0)return;int x=X(2.4),z=X(-2.3)-B(0.2);g.Box(x,0,z,x+V(3,2,1,1),y+B(1.9),z+V(3,2,1,1),W2);Lampe2(g.At(x,0,z),0,y+B(1.8));});
  }
  /// <summary>The cap of a mushroom: half a flattened ball with light spots, gills below its rim.</summary>
  void Pilz(double mx,double mz,int y0,double r,double rw,int h,byte c,byte fl,int no,double ri=0)=>Do(2,()=>
  {
   int t=V(6,4,2,1),f=(int)Ceiling(r)+1,lip=V(5,3,1,1),rib=Max(6,(int)Round(r*2*PI/V(7,5,3,3)));var sp=new List<(double x,double y,double z,double r)>();for(int i=0;i<17;i++){double an=i*2.39996+no,e=0.12+0.8*((i*7+3)%17)/17.0,q=Sqrt(1-e*e);sp.Add((Sin(an)*q,e,Cos(an)*q,0.1+0.075*Hash01(i,no,seed)));}
   for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double u=x+0.5,v=z+0.5,d=Sqrt(u*u+v*v);if(d>r)continue;int px=(int)Floor(mx)+x,pz=(int)Floor(mz)+z;int top=(int)Round(h*Sqrt(Max(0,1-Sq(d/r)))),inn=d<r-t?(int)Round((h-t)*Sqrt(Max(0,1-Sq(d/(r-t))))):0;for(int y=d>rw-1?-(d>r*0.8?(int)(lip*Sqrt(Max(0,1-Sq((d-r*0.9)/(r*0.1))))):0):0;y<Max(1,top);y++){if(d<r-t&&y>=V(2,1,1,1)&&y<inn)continue;if(d<=Max(rw-1,ri)&&y<inn)continue;bool aus=y>=top-V(2,2,1,1)||d>r-2;byte b=y<V(2,1,1,1)&&d<r-V(3,2,1,1)?L:c;if(aus&&b==c)foreach(var q in sp)if(Sq(u/r-q.x)+Sq((y+0.5)/h-q.y)+Sq(v/r-q.z)<q.r*q.r)b=fl;g.Set(px,y0+y,pz,b);}if(Q<2&&d>rw&&d<r*0.86){double an=(Atan2(u,-v)/(2*PI)+1)*rib;if(an-Floor(an)<0.4)g.Box(px,y0-V(5,3,0,0),pz,px+1,y0,pz+1,L);}}
  });
  void Mushroom()
  {
   var m=Rd(5.6,5.6,2.9,0,"3.4",0,0,"Z");var o=Rd(5.6,5.6,4.1,m.Y1,"2.6",0,0,"BO");Func<Mass,Func<int,double,double>>Stiel=q=>(y,an)=>{double v=(y-q.low)/(double)(q.Y1-q.low);return q.rr*(1+0.16*Exp(-v*5)+0.12*v*v);};m.prof=Stiel(m);Pilz(m.mx,m.mz,m.Y1,m.rr+B(3.1)*eaveK/100,m.rr,(int)(B(4.7)*pitchK/100.0),R,Ma("Plaster"),1,o.rr-1);var n=Rd(10.2,6.4,1.95,0,"2.7",0,0,"Q");n.prof=Stiel(n);Pilz(n.mx,n.mz,n.Y1,n.rr+B(1.5)*eaveK/100,n.rr,(int)(B(2.4)*pitchK/100.0),R,Ma("Plaster"),3);
   Fr(m,0,"j1.35");Fr(m,1,"z1.2");Fr(m,2,"z1.2");Fr(n,0,"z0.9:1:1.9");Fr(n,2,"z0.9:1:1.9");Fr(n,3,"z0.9:1:1.9");foreach(int s in new[]{0,1,2})Guckloch(o,s,o.ys[0]+B(1.3),0.5,W);Lampen(m,0,-1,1.05,2.1,true);Rundstufen(m,0,-1,1.5,S2);Do(7,()=>{if(Q>2)return;foreach(var(x,z,h,i)in new[]{(2.0,2.4,1.0,1),(1.5,3.4,0.6,2)}){int cx=X(x),cz=X(z),hh=B(h);double r=B(h*0.55);Drum(g,cx,cz,0,hh,Max(1,r*0.3),0,0,L);for(int a0=0;a0<Max(1,r*0.8);a0++)Drum(g,cx,cz,hh+a0,hh+a0+1,r*Sqrt(1-Sq(a0/(r*0.85))),0,0,(a0+i)%V(5,3,2,2)==1?Ma("Plaster"):R);}});Katzen(m,0,3.4,0);
  }
  /// <summary>A cane of sugar with stripes that wind up.</summary>
  void Zucker(double x,double z,int y0,int y1,double r0){int cx=X(x),cz=X(z);Do(5,()=>{double r=Max(1,r0*U);int f=(int)r+1;byte w=Ma("Plaster"),k=Ma("PaintRed");for(int a0=-f;a0<f;a0++)for(int b0=-f;b0<f;b0++){if(Sq(a0+0.5)+Sq(b0+0.5)>r*r+0.1)continue;double an=Atan2(a0+0.5,b0+0.5)/(2*PI);for(int y=y0;y<y1;y++){double q=an+y/(double)V(14,7,4,4);g.Set(cx+a0,y,cz+b0,q-Floor(q)<0.45?k:w);}}});}
  /// <summary>Icing that runs down from the eaves.</summary>
  void Tropfen(Yane r)=>Do(5,()=>{if(Q>2)return;int far=V(11,6,2,0);for(int s=0;s<4;s++){if(((r.lx?10:5)>>0&new[]{1,2,4,8}[s])!=0&&r.kd<2)continue;if((r.zu&new[]{1,2,4,8}[s])!=0)continue;var w=Face(g,r.ax,r.az,r.bx,r.bz,s);int n=s%2==0?r.bx-r.ax:r.bz-r.az,p=V(9,5,2,2);for(int x=0;x<n;x++){int y=r.y+B(2),k=0;while(y>r.y-B(2)&&w.Get(x,y,0)==0)y--;while(y>r.y-B(2)&&w.Get(x,y-1,0)!=0)y--;double u=Abs((x%p)+0.5-p/2.0)/(p/2.0);k=(int)Round(far*(0.35+0.65*Hash01(x/p,s,12))*(1-u*u));if(k>0&&y>r.y-B(2))w.Box(x,y-k,0,x+1,y+V(3,2,1,1),V(2,1,1,1),T);}}});
  void Ginger()
  {
   shade=1;var m=Bx(0,0,8.2,7,0,St("3.2"),0,-1,"Z");m.loft="B";var r=Dach1(m,'k',1.25,0.7,0.8,0,2,0.1);Zwerch(r,1,3.5,2.7,1.3,0,0.5);Zwerch(r,3,3.5,2.7,1.3,0,0.5);var v=Laube(2.7,-1.9,5.5,0,2.6,0,"f",1,1,0,0);var r2=Dach1(v,'k',1.05,0.4,0.4,3,2,0);Zucker(2.95,-1.65,0,v.Y1,0.2);Zucker(5.25,-1.65,0,v.Y1,0.2);foreach(double x in new[]{0,8.2})foreach(double z in new[]{0,7})Zucker(x,z,0,m.Y1,0.3);Fr(m,0,"R1.2 . j1.35 . R1.2","R1.2 . R1.2 . R1.2");Fr(m,1,"R1.1 . R1.1");Fr(m,3,"R1.1 . R1.1");Fr(m,2,"R1.1 . R1.1");Gf(m,0,'z',1.3,0.8,1.3);Gf(m,2,'z',1.3,0.8,1.3);Tropfen(r);Tropfen(r2);Sockel(m,0.45,T);Belt(m,m.Y1,V(4,2,1,1),V(1,1,0,0),T);
   Do(7,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),k=Max(3,(int)(n/(0.9*U))),q=V(4,2,1,1),y=m.Y1-V(12,6,2,2);for(int i=0;i<k;i++){int x=Edge(n,k,i)+n/k/2;if(w.Get(x-q,y,0)!=0&&w.Get(x+q,y,0)!=0&&w.Get(x,y,-1)==0)w.Box(x-q/2,y-q/2,-V(2,1,1,1),x-q/2+q,y-q/2+q,0,Bonbon(i+s));}}});Zucker(6.6,5.4,m.Y1,m.Y1+B(5.4),0.42);Lampen(m,0,-1,1.15,2.1,true);
  }
  /// <summary>An opening of any shape in a bulging wall, with a frame and glass. s: the side, u0: aside from the middle, y0: its foot, all in voxels; f tells whether a place (from its middle, from its foot) lies in it.</summary>
  void Form(Mass m,int s,double u0,int y0,int wide,int h,Func<double,double,bool>f,byte rand,int tief)=>Do(4,()=>{var w=g.At((int)Floor(m.mx),0,(int)Floor(m.mz),s);int far=(int)m.rr+B(1),fr=V(2,1,1,0);for(int x=-wide/2-fr;x<wide/2+fr;x++)for(int y=-fr;y<h+fr;y++){double u=x+0.5,v=y+0.5;bool inn=f(u,v),ring=false;if(!inn)for(int a0=-fr;a0<=fr&&!ring;a0++)for(int b0=-fr;b0<=fr&&!ring;b0++)ring=f(u+a0,v+b0);if(!inn&&!ring)continue;int px=(int)Floor(u+u0),d=far;while(d>1&&w.Get(px,y0+y,-d)==0)d--;if(d<=1)continue;if(ring){w.Set(px,y0+y,-d,rand);continue;}for(int i=0;i<tief;i++)w.Set(px,y0+y,-d+i,0);int k=Min(tief-1,V(3,2,1,0));w.Set(px,y0+y,-d+k,Q<2&&(Abs(u)%V(9,5,1,1)<1||y%V(9,5,1,1)==V(8,4,0,0))?F:Pane(y0+s));}});
  void Pumpkin()
  {
   var m=Rd(5,5,4.7,0,"3.2 3",0,0,"ZB");int hh=m.Y1;m.prof=(y,an)=>{double v=Abs(((y+0.5)/hh*1.8-0.8)*0.94);return m.rr*(0.9+0.1*Sqrt(Abs(Cos(an*4))))*Pow(Max(0.02,1-Pow(v,2.6)),0.55);};Do(3,()=>{int f=(int)m.rr+2;for(int x=(int)m.mx-f;x<m.mx+f;x++)for(int z=(int)m.mz-f;z<m.mz+f;z++)for(int y=0;y<hh;y++){if(g.Get(x,y,z)!=m.wall)continue;double an=Atan2(x+0.5-m.mx,-(z+0.5-m.mz)),c=Abs(Cos(an*4));if(c<0.3||Hash01((int)(an*60),y/V(20,10,5,3),4)<0.1)g.Set(x,y,z,S2);}});
   int t=Wall0+V(6,3,2,1);byte li=Lt;int ew=B(1.7),eh=B(1.5),ye=m.ys[1]+B(0.75);byte was=G;Form(m,0,-B(1.55),ye,ew,eh,(u,v)=>v>0&&v<eh&&Abs(u)<ew/2.0*(1-v/eh),W,t);Form(m,0,B(1.55),ye,ew,eh,(u,v)=>v>0&&v<eh&&Abs(u)<ew/2.0*(1-v/eh),W,t);Form(m,0,0,m.ys[1]-B(0.25),B(0.8),B(0.8),(u,v)=>v>0&&v<B(0.8)&&Abs(u)<B(0.4)*(1-v/B(0.8)),W,t);int mw=B(5),mh=B(1.35);Form(m,0,0,B(1),mw,mh,(u,v)=>{double q=Abs(u)/(mw/2.0),lo=mh*(0.0+0.42*q*q),hi=mh*(0.62+0.38*q*q);if(q>1||v<lo||v>hi)return false;double z=Abs(u)/(mw/7.0);int i=(int)z;double r0=z-i;return!(i%2==0&&r0>0.2&&r0<0.75&&v>hi-mh*0.24)&&!(i%2==1&&r0>0.2&&r0<0.75&&v<lo+mh*0.24);},W,t);
   Do(4,()=>{var w=g.At((int)Floor(m.mx),0,(int)Floor(m.mz),1);int Weit0(int y){int e=(int)m.rr+2;while(e>2&&w.Get(0,y,-e)==0)e--;return e;}int d=Weit0(B(2.6)),far=d+V(5,3,1,0)-Weit0(m.ys[0])+V(12,6,2,1),hw=B(0.62),f=V(4,2,1,1);var q=w.At(0,0,-d-V(5,3,1,0));for(int x=-hw-f;x<hw+f;x++)for(int y=0;y<B(2.75);y++)for(int z=0;z<far;z++)if(q.Get(x,y,z)==0)q.Set(x,y,z,y<Slab?P:W);q.Box(-hw,m.ys[0],Min(far-1,V(8,4,1,1)),hw,B(2.45),far+V(26,13,1,0),0);q.Box(-hw,0,0,hw,m.ys[0],far+V(26,13,1,0),P);Spitztuer(q,-hw,hw,m.ys[0],B(2.6),V(12,6,2,1),false,1);});foreach(int s in new[]{2,3}){Form(m,s,0,m.ys[1]+B(0.7),B(1.3),B(1.3),(u,v)=>Sq(u)+Sq(v-B(0.65))<Sq(B(0.62)),W,t);Form(m,s,0,m.ys[0]+B(1),B(1.2),B(1.2),(u,v)=>Sq(u)+Sq(v-B(0.6))<Sq(B(0.56)),W,t);}
   Do(5,()=>{byte c=R,c2=R2;double k=pitchK/100.0;int y0=hh-V(4,2,1,1);for(int i=0;i<8;i++){double an=i*PI/4+PI/8;Ast(g,m.mx+Sin(an)*B(0.3),y0+B(0.5),m.mz+Cos(an)*B(0.3),m.mx+Sin(an)*B(1.7),y0+1,m.mz+Cos(an)*B(1.7),B(0.34),B(0.14),c,c2);}Ast(g,m.mx,y0,m.mz,m.mx+B(0.35),y0+B(1.2*k),m.mz,B(0.72),B(0.5),c,c2);Ast(g,m.mx+B(0.35),y0+B(1.2*k),m.mz,m.mx+B(1.4),y0+B(2.3*k),m.mz-B(0.2),B(0.5),B(0.4),c,c2);most=Max(most,y0+B(4));});
  }
  void Crooked()
  {
   shade=1;var m=Bx(0,0,9.4,7,0,St("3.7"),0,-1,"LK");m.loft="BA";var n=Bx(5.4,-2.9,9.6,0,0,"3.7",0,-1,"O");n.loft="o";var r=Dach1(m,'j',1.5,0.6,0.9,0,1,0.5);if(m.N==1)Dach1(n,'k',2.1,0.7,0.7,1,2,0.5);else Dach1(n,'k',1.6,0.7,0.7,3,2,0.5);Zwerch(r,0,2.7,2.5,1.9,0,0.5);Zwerch(r,2,6.2,2.6,1.8,0,0.5);double cr=a["crook"]/100.0;
   var t=Haenge(0.3,6.9,1.9,0,Hoeher(St("3.7"),2.2),0,-1,0,0);for(int i=0;i<t.N;i++)Kranz0(t,i,8,0.5,'R',0.8,0.9,2.1);Kranz0(t,t.N-1,8,0.5,'R',0.7,3.9,5.1);Hut1(t.mx,t.mz,t.Y1,t.rr+B(0.8),t.rr,0,B(6),0.66,0.5*cr,3.4);Fr(m,0,".32 j1.25 .1 z0.8 .06",".3 R1 . R1 .2");Fr(m,1,"R1.1 .6 .");Fr(m,2,"R1.1*2.4");Fr(m,3,"R1.1 . R1.1");Fr(n,0,"R1.7");Fr(n,1,"R0.9");Fr(n,3,"R0.9");Gf(n,0,'R',1,0.8,1.3);Gf(m,3,'R',1,0.6,1.2);foreach(int s in new[]{0,1,3})Fach(n,s,0,2,W,1.6);foreach(var q in new[]{m,n})Sockel(q,0.8,S2);Reif(t,B(0.9),B(0.9),V(1,1,0,0),S2);
   Esse(9.9,4.4,1.3,0,9.4*ky,0.8,S2);Lampen(m,0,3.5,0.95,2.1,true);Raben(r,0.35);Besen(m,0,3.6);Katzen(m,0,4.6,0);Rundstufen(m,0,2.95,1.3,S2);
  }
  void Potion()
  {
   string st=St("3.4 3 2.8");var q=st.Split(' ');var m=Bx(0,0,6.8,9,0,q[0],S2,a["skin"]>0?-1:6,"SX");Mass o=m;string uses="LKBOQQ";for(int i=1;i<q.Length;i++){double e=0.45*i;var p=Bx(-e,-e,6.8+e*0.4,9,o.Y1,q[i],S,0,i==1?"LK":"BO");foreach(int s in new[]{0,1,3})Fach(p,s,0,4,W,1.5);Konsolen(o,0,o.Y1,0.42,4,W2,0.28);Konsolen(o,1,o.Y1,0.42,5,W2,0.28);Fr(p,0,i==1?"R1.5 . R1.5":"R1.2 . R1.2");Fr(p,1,"R1.1*2.6");Fr(p,2,"R1.1 . R1.1");Fr(p,3,"R1*3");o=p;}
   o.loft="A";var r=Dach1(o,'k',1.9,0.6,0.7,0,2,0.42);Zwerch(r,1,5,2.4,1.8,0,0.4);Gf(o,0,'P',1.3,0.8,1.9);Gf(o,2,'z',1,1,1);Fr(m,0,"T2.5:0.7:2.6 . j1.3");Fr(m,1,"R1:1:2.3 .9 .9");Fr(m,2,"d1 . R1");if(q.Length>1){double e=0.45;var b=Haenge(6.8+e*0.4,-e,1.35,o.no==0?0:all[1].ys[0],Hoeher(string.Join(" ",new List<string>(q).GetRange(1,q.Length-1)),1.7),S,0,8,1.6);for(int i=0;i<b.N;i++)Kranz0(b,i,8,0,'R',0.7,0.8,2);Kranz0(b,b.N-1,8,0,'R',0.6,3,4);Hut1(b.mx,b.mz,b.Y1,b.rr+B(0.6),b.rr,8,B(4.6),0.55,0.3*a["crook"]/60.0,1.4);}
   Esse(1.2,6.6,0.8,o.Y1,6.2,0.25,S2);Lampen(m,0,5.4,1.0,2.5,true);Aushang(m,0,3.8,m.Y1-B(0.35),0);Raben(r,0.6);Katzen(m,0,3.4,0);Stufen(1.9,0,0,1.7,Slab,0,S2);
  }
  void Salem()
  {
   string st=St("2.9 2.7");var q=st.Split(' ');var g0=Bx(0,0.5,11.4,6.9,0,q[0],0,-1,"LK");Mass m=g0;if(q.Length>1){m=Bx(0,0,11.4,6.9,g0.Y1,string.Join(" ",new List<string>(q).GetRange(1,q.Length-1)),0,-1,"BOB");Fr(m,0,"R1.1:0.9:2.1*2.2");Fr(m,1,"R1*2.6");Fr(m,3,"R1*2.6");Do(5,()=>{if(Q>2)return;foreach(double x in new[]{0.25,3.8,7.6,11.15}){int cx=X(x),y=g0.Y1,w=V(4,2,1,1);g.Box(cx-w/2-V(1,0,0,0),y-V(6,3,1,1),m.z0,cx+w-w/2+V(1,0,0,0),y,m.z0+w+V(2,0,0,0),T);if(Q<2)g.Box(cx-w/2,y-V(11,6,0,0),m.z0+1,cx+w-w/2,y-V(6,3,0,0),m.z0+w+1,T);}});}
   var h=Bx(0,6.9,11.4,9.9,0,"2.7",0,-1,"K");h.loft="-";var r=Dach1(m,'k',1.45,0.45,0.4,0,1,0.12);if(q.Length>1)Dach1(h,'b',0.75,0.4,0.4);else Dach1(h,'b',0.3,0.4,0.4);m.loft="AB";foreach(double x in new[]{1.95,5.7,9.45})Zwerch(r,0,x,3.3,1.55,0,0.35);
   Fr(g0,0,"R1.2:0.9:2.1 .6 R1.2:0.9:2.1 . d1.1 . R1.2:0.9:2.1 .6 R1.2:0.9:2.1");Fr(g0,1,"R1*2.6");Fr(g0,3,"R1*2.6");Fr(h,2,"R1 . d1 . R1");Fr(h,1,"R0.8");Fr(h,3,"R0.8");foreach(int s in new[]{1,3})Gf(m,s,'R',1,0.8,1.2);Schorn(5.7,3.6,2,1.2,2.4,Ma("RedBrick"));Grund(g0,"x4.5(L,x6.9(c,D))");Pforte(g0,h,2.4);Durch(g0,h,9);Grund(h,"x4.5(Q,x9.2(K,Q))");if(m!=g0)Grund(m,"x4.5(B,x6.9(c,B))");Lampen(g0,0,-1,0.95,2);Stufen(5.7,0.5,0,1.8,Slab,0,S2);
  }
  /// <summary>A dome with an open slit and a telescope that looks out of it.</summary>
  void Kuppel2(double mx,double mz,int y0,double r,byte c,byte rib,int dir)=>Do(2,()=>{int t=V(4,3,2,1),f=(int)Ceiling(r)+1;double hw=r*0.2;for(int x=-f;x<f;x++)for(int z=-f;z<f;z++)for(int y=0;y<=r+1;y++){double u=x+0.5,v=z+0.5,d=Sqrt(u*u+v*v+(y+0.5)*(y+0.5));if(d>r||d<=r-t)continue;double a0=dir%2==0?u:v,b0=dir==0?-v:dir==2?v:dir==3?u:-u;if(Abs(a0)<hw&&b0>-r*0.12&&y>r*0.16)continue;double an=Atan2(u,v)/(PI/8);bool rb=Q<3&&(Abs(an-Round(an))*Sqrt(u*u+v*v)*PI/8<V(1,1,0,0)*0.9||Abs(a0)<hw+V(3,2,1,1)&&b0>-r*0.12&&y>r*0.16||y<V(3,2,1,1));g.Set((int)Floor(mx)+x,y0+y,(int)Floor(mz)+z,rb?rib:c);}most=Max(most,y0+(int)r+B(3));});
  void Stars()
  {
   string st=St("3.8 3.4 3.4");var m=Rd(4,4,3.8,0,st,0,-1,"RXO");var o=Rd(4,4,3.25,m.Y1,"1.9",0,0,"J");o.ys[1]=o.ys[0]+B(1.9);Do(1,()=>{double q=o.rr-Wall0;for(int x=o.x0;x<o.x1;x++)for(int z=o.z0;z<o.z1;z++)if(o.Weit(x,z)<=q)g.Box(x,o.Y1-Slab,z,x+1,o.Y1,z+1,0);});Kuppel2(o.mx,o.mz,o.Y1,o.rr+V(2,1,0,0),R,T,0);
   int yb=m.Y1;double rb=m.rr+B(1);Do(5,()=>{Drum(g,m.mx,m.mz,yb-V(4,2,1,1),yb,rb,rb-m.rr+2,0,T);int cnt=V(16,12,8,6);for(int i=0;i<cnt;i++){double an=i*2*PI/cnt;for(int j=0;j<B(0.8);j++){int k=(int)(j*1.05);int px=(int)Floor(m.mx+Sin(an)*(m.rr+j)),pz=(int)Floor(m.mz-Cos(an)*(m.rr+j)),w=V(2,1,0,0);g.Box(px-w,yb-V(4,2,1,1)-B(0.8)+k,pz-w,px+w+1,yb-V(4,2,1,1),pz+w+1,T);}}double rg=rb-V(1,1,0,0);int f=(int)rb+1,h=V(16,8,4,2);for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>rg||d<=rg-V(1.0>0?2:0,1,1,1))continue;double an=(Atan2(x+0.5,-z-0.5)/(2*PI)+1)*V(56,40,24,12);int px=(int)Floor(m.mx)+x,pz=(int)Floor(m.mz)+z;g.Box(px,yb+h-V(2,1,1,1),pz,px+1,yb+h,pz+1,M);if(an-Floor(an)<V(1,1,1,1)*0.35)g.Box(px,yb,pz,px+1,yb+h,pz+1,M);}});
   var n=Bx(7.2,0.8,14.6,7.2,0,"3.8",0,-1,"LK");n.loft="B";var r=Dach1(n,'k',1.5,0.6,0.6,-4,1,0.36);Zwerch(r,0,11.6,2.8,1.6,0,0.4);Fr(n,0,".5 P1.2 . j1.35 . P1.2 .9");Fr(n,3,"P1.2 . P1.2");Fr(n,2,"P1.2*2.4");Gf(n,3,'P',1.2,0.7,1.8);for(int i=0;i<m.N;i++)Kranz0(m,i,8,i%2*0.25,'P',1.1,0.8,2.8);Fr(o,0,"j1.1:0:2.6");Reif(m,m.ys[1],V(4,2,1,1),V(2,1,1,1),T);if(m.N>2)Reif(m,m.ys[2],V(4,2,1,1),V(2,1,1,1),T);Esse(13.4,5.6,0.8,n.Y1,4.8,0.1,S2);Lampen(n,0,-1,1.1,2.3);Stufen(10.9,0.8,0,1.9,Slab,0,S2);
  }
  void Poison()
  {
   var c=Rd(8,4,4,0,"4.6",0,0,"G",8);var l=Bx(11.7,0.9,18.6,7.1,0,"3.2",0,0,"G");var q=Bx(-2.6,0.9,4.3,7.1,0,"3.2",0,0,"G");l.loft=q.loft="v";Dach1(l,'k',1,0.15,0.1,-4,1,-0.2);Dach1(q,'k',1,0.15,0.1,4,1,-0.2);Hut1(c.mx,c.mz,c.Y1,c.rr+V(3,2,1,1),c.rr,8,(int)(B(4.4)*pitchK/100.0),-0.62,0,0,7);Do(1,()=>{double r=c.rr-Wall0;for(int x=c.x0;x<c.x1;x++)for(int z=c.z0;z<c.z1;z++)if(c.Weit(x,z)<=r)g.Box(x,c.Y1-Slab,z,x+1,c.Y1,z+1,0);});string w="I1.7*1.95:0.75:2.95";foreach(var m in new[]{l,q}){Fr(m,0,w);Fr(m,2,w);Belt(m,B(0.75),V(3,2,1,1),V(2,1,0,0),T);Belt(m,m.Y1,V(4,2,1,1),V(2,1,1,0),T);}Fr(l,3,"I1.5 . I1.5");Fr(q,1,"I1.5 . d1.1 . I1.5");Gf(l,3,'y',1.4,0.4,1.4);Gf(q,1,'y',1.4,0.4,1.4);Fr(c,0,"J1.8:0:3.1");Fr(c,2,"I2.4:0.75:4.2");Kranz0(c,0,8,0,'P',2.2,0.75,4.2);Kranz0(c,0,8,0.5,'P',2.2,0.75,4.2);Reif(c,c.Y1,V(4,2,1,1),V(2,1,1,0),T);Rundstufen(c,0,-1,1.7,S2);Lampen(c,0,-1,1.4,2.4);
  }
  void Raven()
  {
   string st=St("3.6 3.2 3.2");var m=Rd(4.6,4.6,Max(2.9,2.75/kx),0,st,0,-1,"QKO");m.haupt=true;int y=m.Y1;var o=Bx(0.2,0.2,9,9,y,"3.1",S2,0,"LB");o.loft="BX";var r=Dach1(o,'k',2,0.7,0.7,0,1,0.46);foreach(int s in new[]{0,2})Zwerch(r,s,4.6,4.6,2,0,0.6);for(int s=0;s<4;s++){Fach(o,s,0,4,W,1.5);Fr(o,s,"R1.3 . R1.3");}foreach(int s in new[]{1,3})Gf(o,s,'P',1.5,0.8,2.2);
   Do(5,()=>{byte c=W,c2=W2;double r0=m.rr-2;foreach(double an in new[]{0.0,0.5,1,1.5,2,2.5,3,3.5}){double a0=an*PI/2,k=Abs(an-Round(an))>0.1?1.32:1;Ast(g,m.mx+Sin(a0)*r0,y-B(2.4),m.mz-Cos(a0)*r0,m.mx+Sin(a0)*(B(4.1)*k*kx),y-Slab-1,m.mz-Cos(a0)*(B(4.1)*k*kx),B(0.2),B(0.2),c,c2);}});Platte(0.2,0.2,9,9,y,Slab,W2,W);foreach(double x in new[]{0.6,3,6.2,8.6})Do(5,()=>{for(int z=X(0.2)-B(0.2);z<X(9)+B(0.2);z++)if(g.Get(X(x),y-Slab-1,z)==0)g.Box(X(x)-V(3,2,1,0),y-Slab-V(5,3,1,1),z,X(x)+V(3,2,0,1),y-Slab,z+1,W);});
   Fr(m,0,"j1.35","l0.8:0.9:2.6","l0.8:0.9:2.6");foreach(int s in new[]{1,2,3})Fr(m,s,"l0.6:1.2:2.4",s==2?"P1.2:0.8:2.7":"l0.7:0.9:2.6","l0.7:0.9:2.6");var e=Haenge(9,0.2,1.4,y,"5.1",S2,0,8,1.6);Kranz0(e,0,8,0,'R',0.75,0.8,2.1);Kranz0(e,0,8,0,'R',0.6,3.5,4.5);Hut1(e.mx,e.mz,e.Y1,e.rr+B(0.6),e.rr,8,B(4.4),0.55,0.35*a["crook"]/100,1.5);Esse(2,7.4,0.9,o.Y1,7.4,0.5,S);Lampen(m,0,-1,1.05,2.2,true);Raben(r,0.2,0.8);Rundstufen(m,0,-1,1.5,S2);Besen(m,0,1.4);
  }
  // ---- Gothic houses ----
  /// <summary>The foot of a house below its raised floor.</summary>
  void Keller(Mass m,byte c){if(m.low<1)return;Do(1,()=>{int o=V(2,1,1,0);if(m.rund>0){Drum(g,m.mx,m.mz,0,m.low,m.rr+o,Wall0+o,m.rund>1?m.rund:0,c);return;}Shell(g,m.x0-o,m.z0-o,m.x1+o,m.z1+o,0,m.low,Wall0+o,c);});Do(3,()=>{if(m.rund>0)return;int o=V(2,1,1,0);for(int s=0;s<4;s++)Spots(Face(g,m.x0-o,m.z0-o,m.x1+o,m.z1+o,s),m.Long(s)+2*o,0,m.low,c,V(8,4,2,1),V(4,2,1,1),0.3,Like(c),Like(c,1));});}
  /// <summary>Colours of a dark roof for one part of a house.</summary>
  void Dunkel(Action act){var was=(R,R2,R3);if(a.Text("cover")=="Auto"&&a["tiles"]==0){R=Ma("TileBlack");R2=Ma("Shale");R3=Ma("Basalt");}act();(R,R2,R3)=was;}
  void Villa()
  {
   string st=St("3.6 3.2");double all0=0;foreach(var q in st.Split(' '))all0+=Num(q);string one=all0.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);int y=B(0.75);var la=Bx(0,2.2,5.6,12.6,y,st,0,-1,"KB");var lb=Bx(5.6,0.7,10,13.6,y,st,0,-1,"YO");var c=Bx(10,0,18.2,15.4,y,one,0,-1,"H");var ld=Bx(18.2,0.7,22.6,13.6,y,st,0,-1,"DB");var le=Bx(22.6,2.2,28.4,12.6,y,st,0,-1,"MB");c.loft="v";foreach(var m in new[]{la,lb,ld,le}){m.loft="o";}foreach(var m in new[]{la,lb,c,ld,le}){Keller(m,S3);Ecken(m,V(6,3,1,1),V(2,1,1,0),T);}
   Dunkel(()=>{Dach1(la,'k',1.9,0.15,0.55,0,2,0.12);Dach1(le,'k',1.9,0.15,0.55,0,2,0.12);});Dach1(lb,'k',2.1,0.15,0.55,0,2,0.12);var r=Dach1(c,'k',2,0.15,0.7,0,2,0.12);Dach1(ld,'k',2.1,0.15,0.55,0,2,0.12);foreach(int s in new[]{0,2}){Fr(c,s,"I6.4:0.3:9");Gf(c,s,'I',5,0.5,6.4);foreach(var m in new[]{lb,ld}){if(s==2||m==ld)Fr(m,s,"I2.8:0.3:3.2","I2.8:0.3:9");Gf(m,s,'I',2.1,0.5,3.4);}}
   Fr(lb,0,"J2:0:3","P1.8:0:2.8");Fr(la,0,"k1.7:0.4:3","P1.6:0.7:2.8");Gf(la,0,'y',1.5,1.2,1.5);Fr(la,1,"P1.2:0.7:2.9*2.6");Fr(la,2,"d1.1 . P1.4","P1.4");Fr(le,3,"P1.2:0.7:2.9*2.6");Fr(le,2,"P1.4 . P1.4","P1.4");Gf(le,0,'P',1.6,0.8,2.8);Gf(le,2,'y',1.4,1,1.4);Gf(la,2,'y',1.4,1,1.4);
   // a bay of two storeys of arches, a slender tower with a stepped cap, a curved balcony
   var b=Bx(23.2,0.4,27.6,2.2,y,st,0,-1,"");Keller(b,S3);Dunkel(()=>Dach1(b,'f',0.7,0.3,0.2));Fr(b,0,"P1.5:0.5:2.9 .4 P1.5:0.5:2.9","P1.5:0.5:2.7 .4 P1.5:0.5:2.7");Do(5,()=>{for(int i=0;i<b.N;i++){int yb=b.ys[i],h=b.ys[i+1]-yb;foreach(double x in new[]{23.35,25.4,27.45}){double q=Vd(3.4,1.7,0.8,0.6);int cx=X(x),cz=b.z0-V(3,2,1,1);Drum(g,cx,cz,yb,yb+h-V(6,3,1,1),q,0,0,T==S?S:L);if(Q<2){g.Box(cx-V(5,3,0,0),yb,cz-V(4,2,0,0),cx+V(5,3,0,0),yb+V(5,3,0,0),b.z0,L);g.Box(cx-V(5,3,0,0),yb+h-V(11,6,0,0),cz-V(4,2,0,0),cx+V(5,3,0,0),yb+h-V(6,3,0,0),b.z0,L);}}g.Box(b.x0-V(3,2,0,0),yb+h-V(6,3,1,1),b.z0-V(8,4,2,1),b.x1+V(3,2,0,0),yb+h,b.z0,L);}});Do(6,()=>{if(Q>1||roomsK>2)return;for(int i=0;i<b.N;i++)g.Box(b.x0+b.th,b.ys[i],b.z1-b.th,b.x1-b.th,Min(b.ys[i]+B(2.7),b.ys[i+1]-Slab-1),le.z0+le.th,0);for(int i=0;i<b.N;i++)g.Box(b.x0+b.th,b.ys[i]-1,b.z1-b.th,b.x1-b.th,b.ys[i],le.z0+le.th,Fl);});
   var t=Bx(20.9,-1.5,23.2,0.7,0,"3.6 3.2 3.4",0,0,"");Ecken(t,V(4,2,1,1),V(1,1,0,0),T);Fr(t,0,"l0.8:1:3.2","l0.8:0.6:2.8","l0.8:0.8:2.7");Fr(t,3,"","","l0.8:0.8:2.7");Fr(t,1,"l0.8:1:3.2","l0.8:0.6:2.8","l0.8:0.8:2.7");Do(5,()=>{int k=V(5,4,3,2),e=V(4,2,1,1),h=B(1.5)/k;for(int i=0;i<k;i++){int o=e-i*(t.x1-t.x0+2*e)/(2*k);g.Box(t.x0-o,t.Y1+i*h,t.z0-o,t.x1+o,t.Y1+i*h+h,t.z1+o,T);}Dorn(t.x0+t.x1,t.z0+t.z1,t.Y1+k*h,1);});
   if(lb.N>1){int yb=lb.ys[1];Do(5,()=>{int cx=X(7.8),cz=lb.z0,q=B(1.5),th=V(4,2,1,1),rh=V(16,8,4,2);for(int x=-q;x<q;x++)for(int z=0;z<q;z++){double d=Sqrt(Sq(x+0.5)+Sq((z+0.5)*1.1));if(d>q)continue;g.Box(cx+x,yb-th,cz-z-1,cx+x+1,yb,cz-z,L);if(d>q-V(3,2,1,1)){double an=Atan2(x+0.5,z+0.5)*9;g.Box(cx+x,yb+rh-V(3,2,1,1),cz-z-1,cx+x+1,yb+rh,cz-z,L);if(Q>1||an-Floor(an)<0.5)g.Box(cx+x,yb,cz-z-1,cx+x+1,yb+rh,cz-z,L);}}for(int i=0;i<B(0.9);i++){double u=i/(double)B(0.9),rr=q*0.8*Sqrt(1-u*u);for(int x=(int)-rr;x<rr;x++)for(int z=0;z<rr;z++)if(Sq(x+0.5)+Sq(z+0.5)<rr*rr&&g.Get(cx+x,yb-th-i-1,cz-z-1)==0)g.Set(cx+x,yb-th-i-1,cz-z-1,L);}});}
   Stufen(7.8,0.7,0,2.6,y,0,L);Do(5,()=>{foreach(double x in new[]{6.2,9.4})g.Box(X(x)-B(0.15),0,X(0.7)-B(1),X(x)+B(0.15),y+V(6,3,1,1),X(0.7),L);});Lampen(lb,0,-1,1.35,2.3);Raben(r,0.5);Pforte(la,lb,7.4);Pforte(lb,c,7.4);Pforte(c,ld,7.4);Pforte(ld,le,7.4);
  }
  void Straw()
  {
   string st=St("3.5 3.3 2.7");var m=Bx(0,0,13.4,8.6,0,st,0,-1,"LDKBBW");int n0=Min(2,m.N);string two=string.Join(" ",new List<string>(st.Split(' ')).GetRange(0,n0));var w=Bx(-9.4,1.4,0,7.4,0,two,0,-1,"RM");var t=Rd(16,3.4,3.4,0,st+" 3",0,-1,"OBJQ");var e=Haenge(13.2,8.4,1.5,0,Hoeher(st,5.4),0,-1,0,0);
   foreach(var q in new[]{m,w})Flach(q,1,0.1,0,Ma("Lead"),T);Zinnen(m,0.55,0.55,true);Zinnen(w,0.55,0.55,false);Zinnen(t,0.6,0.6);Hut1(e.mx,e.mz,e.Y1,e.rr+B(0.45),e.rr,0,B(4.6),0.3,0,0);Dorn((int)(2*t.mx),(int)(2*t.mz),t.Y1,1.6);
   var v=Laube(4,-2.4,9.4,0,3.1,0,"frl",3,1,3,0.5);Flach(v,1,0.6,B(0.1),Ma("Lead"),T);Do(5,()=>Zinne2(v));Fr(m,0,"P1.3:0.7:2.9 . P1.3:0.7:2.9 . J1.5:0:2.9 . P1.3:0.7:2.9","P1.2:0.8:2.8*2.3","z1.1:0.8:2*2.3");Fr(m,2,"P1.2:0.7:2.9 . P1.2:0.7:2.9 . d1.1 . P1.2:0.7:2.9","P1.2:0.8:2.8*2.4","z1.1:0.8:2*2.4");Fr(m,3,"","P1.2:0.8:2.8","z1:0.8:2");Fr(m,1,"","","z1:0.8:2*2.3");
   string wo=".5 P1.3:0.7:2.9 . P1.3:0.7:2.9 . P1.3:0.7:2.9 . P1.3:0.7:2.9 .5";Fr(w,0,wo,wo);Fr(w,2,wo,wo);Fr(w,1,"I2.8:0.6:3.1","I2.8:0.6:3");foreach(int s in new[]{0,2})Streben(w,s,4,0.5,0.55,w.Y1-B(0.6),false);Streben(w,1,1,0.5,0.5,w.Y1-B(0.6));for(int i=0;i<t.N;i++)Kranz0(t,i,8,0,i==2?'z':'P',i==2?1:1.2,i==2?0.9:0.7,i==2?1.9:2.7);for(int i=0;i<e.N;i++)Kranz0(e,i,6,0.4,'l',0.45,1,2.2);Kranz0(e,e.N-1,6,0.4,'l',0.45,4.2,5.4);Kranz0(e,e.N-1,6,0.4,'l',0.45,6.6,7.6);
   foreach(var q in new[]{m,w,t})for(int i=1;i<q.N;i++)Reif(q,q.ys[i],V(4,2,1,1),V(2,1,1,0),T);Schorn(3.2,6.6,0.9,1.9,2.6,S2,0);Schorn(10.4,6.6,0.9,1.9,2.6,S2,0);Grund(m,"z4.9(x4.2(L,x9(Y,D)),x3.4(K,x9.8(c,O)))","z4.9(x4.2(B,x9(B,B)),x3.4(W,x9.8(c,B)))","z4.9(x4.2(B,x9(R,B)),x3.4(Q,x9.8(c,B)))");Lampen(m,0,5.2,1.25,2.3);Stufen(6.7,-2.4,0,3,Slab,0,T);Platte(4,-2.4,9.4,0,Slab,Slab,P2,T);
  }
  /// <summary>Little merlons on the parapet of a porch.</summary>
  void Zinne2(Mass v){if(Q>2)return;int y=v.Y1+B(0.6),p=V(12,6,3,3),h=V(5,3,1,1),t=V(6,3,1,1),o=B(0.1);for(int s=0;s<4;s++){var w=Face(g,v.x0-o,v.z0-o,v.x1+o,v.z1+o,s);int n=(s%2==0?v.x1-v.x0:v.z1-v.z0)+2*o;for(int x=0;x<n;x++)if(Min(x,n-1-x)%p<p*6/10&&w.Get(x,y-1,0)!=0&&w.Get(x,y,0)==0)w.Box(x,y,0,x+1,y+h,t,S);}}
  void Lace()
  {
   int y=B(0.6);var m=Bx(0,0,10.4,6.2,y,St("3"),0,-1,"LDB");m.loft="BB";var n=Bx(2.9,6.2,7.5,11.6,y,"3",0,-1,"K");n.loft="Q";var r=Dach1(m,'k',1.3,0.75,0.9,0,1,0.1);Dach1(n,'k',1.3,0.7,0.9,m.N==1?-1:-3,2,0.1);Zwerch(r,0,5.2,4.8,1.6,0,0.6);Keller(m,S2);Keller(n,S2);
   var v=Laube(-0.2,-2.3,10.6,0,2.75,y,"frl",5,1,1,0.3);Flach(v,2,0,B(0.3),R,T);Deck(-0.2,-2.3,10.6,0,y,Slab);Do(1,()=>{int o=V(3,2,1,1);g.Box(X(-0.2)+o,0,X(-2.3)+o,X(10.6)-o,y-Slab,X(-2.3)+o+V(4,2,1,1),S2);foreach(int x in new[]{X(-0.2)+o,X(10.6)-o-V(4,2,1,1)})g.Box(x,0,X(-2.3)+o,x+V(4,2,1,1),y-Slab,0,S2);});if(Q<3)Rail(-0.2,-2.3,10.6,0,y,"frl",6);Stufen(5.2,-2.3,0,2,y,0,S2);
   Fr(m,0,"P1.1:0.5:2.7 . P1.1:0.5:2.7 . J1.5:0:2.75 . P1.1:0.5:2.7 . P1.1:0.5:2.7","P1:0.6:2.6*2.2");foreach(int s in new[]{1,3}){Fr(m,s,"P1.1:0.7:2.6 . P1.1:0.7:2.6");Gf(m,s,'P',1.2,0.6,1.9);}Fr(m,2,"P1.1:0.7:2.6 .9 .9 P1.1:0.7:2.6","P1:0.6:2.6*2.4");Fr(n,1,"P1.1:0.7:2.6 . d1.1");Fr(n,3,"P1.1:0.7:2.6 . P1.1:0.7:2.6");Fr(n,2,"P1.1:0.7:2.6");Gf(n,2,'P',1.1,0.5,1.5);Belt(m,m.low+V(3,2,1,1),V(3,2,1,1),V(1,1,0,0),T);
   foreach(double x in new[]{2.2,8.2}){Schorn(x,3.1,0.6,0.6,2.4,S2,0);Schorn(x+0.75,3.1,0.6,0.6,2.4,S2,0);}Grund(m,"x4.1(L,x6.4(c,D))","x4.1(B,x6.4(c,B))");Pforte(m,n,5.2);Lampen(m,0,-1,1.1,2.15);
  }
  /// <summary>A row of dormers on the steep part of a mansard; art: 0 a pointed hood, 1 a round one.</summary>
  void Gauben(Yane r,int s,int k,double wide,double high,int art)=>Do(5,()=>
  {
   var m=r.m;if(r.kd!=6||Q>2||m==null)return;var w=Of(m,s);int n=m.Long(s),wd=Max(3,B(wide)),hh=Max(4,B(high)),y0=m.Y1+r.th+V(5,3,1,0),th=V(3,2,1,1);for(int i=0;i<k;i++)
   {
    int c=Edge(n,k,i)+(Edge(n,k,i+1)-Edge(n,k,i))/2,x0=c-wd/2,x1=x0+wd;w.Where(c,V(3,2,1,0),out int wx,out int wz);wx-=shift;if(Weg(r,wx,wz,y0)||all.Exists(o=>o!=m&&o.hollow&&o.Ist(wx,wz)&&o.Y1>y0))continue;int far=B(2.4),up=art==0?wd*7/10:wd/2;for(int z=V(1,1,0,0);z<far;z++)for(int x=x0-V(2,1,0,0);x<x1+V(2,1,0,0);x++){double u=Abs(x+0.5-(x0+x1)/2.0)/(wd/2.0+V(2,1,0,0));int top=y0+hh+(int)Round(up*(art==0?1-u:Sqrt(Max(0,1-u*u))));w.Where(x,z,out int px,out int pz);int dh=Dh(r,px-shift,pz);if(dh==None||dh>=top)continue;bool cheek=x>=x0&&x<x1;for(int y=Max(y0,dh-r.th);y<top+V(2,1,1,1);y++){bool dach=y>=top-V(1,1,0,0),wand=cheek&&(x<x0+th||x>=x1-th||z<V(1,1,0,0)+th);w.Set(x,y,z,dach?z<V(4,2,1,1)?T:r.c:wand?S:(byte)0);}}
    int fn=wd-2*V(4,2,1,1),fh=hh+up*4/10-V(4,2,1,0);if(fn>0){if(((fn^wd)&1)==1)fn--;var o=Spitz(Max(1,fn),Max(2,fh),art==0?3:2,i,1,true);o.T=o.S=T;w=w.At(0,0,V(1,1,0,0));Put(w,x0+x1,y0+V(4,2,1,0),o,th+1);w=Of(m,s);}
   }
  });
  void Mansion()
  {
   string st=St("3.7 3.4");var q=st.Split(' ');int y=B(0.9);var m=Bx(0,0,12.6,10.8,y,st,0,-1,"LDMKBBWB");m.loft="BBQB";var n=Bx(8.4,10.8,14.6,16,y,string.Join(" ",new List<string>(q).GetRange(0,Min(2,q.Length))),0,-1,"KQB");n.loft="-";double top=0;for(int i=1;i<q.Length;i++)top+=Num(q[i]);var t=Bx(4.6,-2.7,8,0,y,q[0]+" "+(top+3.6).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture),0,-1,"Y");t.loft="-";foreach(var o in new[]{m,n,t}){Keller(o,S2);Ecken(o,V(9,5,2,1),V(1,1,0,0),T,true);}
   var r=Dach1(m,'m',2.9,0.55);var rn=Dach1(n,'m',2.2,0.45);var rt=Dach1(t,'m',3.1,0.45);foreach(var o in new[]{m,n,t}){Belt(o,o.Y1,V(6,3,1,1),V(4,2,1,1),T);for(int s=0;s<4;s++){int k=(int)(o.Long(s)/(0.75*U));Konsolen(o,s,o.Y1-V(6,3,1,1),0.32,k,T,0.16);}for(int i=1;i<o.N;i++)if(o!=t)Belt(o,o.ys[i],V(4,2,1,1),V(2,1,1,1),T);}Belt(t,m.ys[1],V(4,2,1,1),V(2,1,1,1),T);foreach(int s in new[]{1,2,3})Gauben(r,s,3,1.3,1.35,s==2?1:1);Gauben(r,0,5,1.3,1.35,1);Gauben(rn,1,1,1.2,1.1,1);Gauben(rn,3,1,1.2,1.1,1);Gauben(rn,2,2,1.2,1.1,1);for(int s=0;s<4;s++)Gauben(rt,s,1,1.3,1.4,0);
   Fr(m,0,".4 J1.4:0:2.8 .9 .9 .9 J1.4:0:2.8 .4",".3 H1.1:0.7:2.6 .4 H1.1:0.7:2.6 .9 .9 H1.1:0.7:2.6 .4 H1.1:0.7:2.6 .3");Fr(m,1,"H1.1:0.6:2.7 . H1.1:0.6:2.7","H1.1:0.7:2.6*2.6");Fr(m,3,"H1.1:0.6:2.7 . H1.1:0.6:2.7","H1.1:0.7:2.6*2.6");Fr(m,2,".9 .9 .3 H1.1:0.6:2.7 .5 H1.1:0.6:2.7 .5",".9 .9 .3 H1.1:0.7:2.6 .5 H1.1:0.7:2.6 .5");Fr(n,1,"H1.1:0.6:2.7 . d1.1");Fr(n,3,"H1.1:0.6:2.7 . H1.1:0.6:2.7");Fr(n,2,"H1.1:0.6:2.7 . H1.1:0.6:2.7");int sp=spitzK;Fr(t,0,"J1.6:0:2.8","P1.3:0.7:2.7");foreach(int s in new[]{1,3})Fr(t,s,"l0.8:0.7:2.7","");Do(4,()=>{for(int s=0;s<4;s++){var w=Of(t,s);int c=t.Long(s),yy=t.Y1-B(2.6),wn=B(1.1);if(((c^wn)&1)==1)wn++;if(w.Get(c/2,yy+B(0.5),-V(3,2,1,1))==0&&s!=2)Put(w,c,yy,Spitz(wn,B(1.9),3,s,0,true),t.th);}});
   foreach(int s in new[]{1,3}){var e=Haenge(s==1?0:12.6,7.4,1.6,y,q[0],0,-1,8,0);Keller(e,S2);Kranz0(e,0,8,0,'l',0.75,0.6,2.7);Do(2,()=>{Drum(g,e.mx,e.mz,e.Y1,e.Y1+V(4,2,1,1),e.rr+V(5,3,1,1),0,8,T);if(Q<3)Drum(g,e.mx,e.mz,e.Y1+V(4,2,1,1),e.Y1+V(7,4,2,1),e.rr+V(2,1,0,0),0,8,R);});}
   foreach(int s in new[]{0,1}){double x0=s==0?-0.2:8,x1=s==0?4.6:12.8;var v=Laube(x0,-2.5,x1,0,3.15,y,s==0?"fr":"fl",2,1,2,0.32,T);Flach(v,2,0,B(0.25),R,T);Deck(x0,-2.5,x1,0,y,Slab);Do(1,()=>Shell(g,X(x0)+1,X(-2.5)+1,X(x1)-1,0,0,y-Slab,V(4,2,1,1),S2));Rail(x0,-2.5,x1,0,y,s==0?"fr":"fl",6);if(Q<3)Kronen(v);}
   Stufen(6.3,-2.7,0,2.2,y,0,S2,true,1);foreach(double x in new[]{2.2,10.4})Schorn(x,5.2,0.8,1.7,1.5,Ma("RedBrick"),0);Schorn(11.4,13.6,0.8,1.2,1.6,Ma("RedBrick"),0);Grund(m,"x4.5(z5.6(L,D),x8.1(c,z5.2(M,R)))","x4.5(z5.6(B,W),x8.1(c,z5.2(B,B)))");Pforte(m,n,10.5);Pforte(m,t,6.3);Lampen(t,0,-1,1.15,2.4);Raben(r,0.3);Raben(rt,0.5);
  }
  /// <summary>Iron points along the flat roof of a porch.</summary>
  void Kronen(Mass v){if(kronK==0)return;Do(7,()=>{int o=B(0.25),y=v.Y1+V(6,3,1,1);for(int s=0;s<4;s++){var w=Face(g,v.x0-o,v.z0-o,v.x1+o,v.z1+o,s);int n=(s%2==0?v.x1-v.x0:v.z1-v.z0)+2*o;for(int x=0;x<n;x++)if(w.Get(x,y-1,1)!=0&&w.Get(x,y,1)==0&&w.Get(x,y,-3)==0)Kamm(w.At(0,0,1),x,y,1);}});}
  void Queen()
  {
   string st=St("3.4 3.2");int y=B(0.75);var m=Bx(0,0,10.6,10.4,y,st,0,-1,"LDKYBBWB");m.loft="BQ";var n=Bx(0.6,-1.7,5.4,0,y,st,0,-1,"");var e=Bx(-2,5.2,0,9,y,st,0,-1,"");var r=Dach1(m,'y',1.45,0.65,-1,0,0,0.2);Dach1(n,'k',1.7,0.6,0.8,1,2,0.1);Dach1(e,'k',1.7,0.6,0.7,2,0,0.1);var t=Haenge(10.4,0.3,2.35,y,Hoeher(st,2.8),0,-1,0,0);double hut=6.4*pitchK/100.0;Hut1(t.mx,t.mz,t.Y1,t.rr+B(0.65)*eaveK/100,t.rr,0,B(hut),0.34,0,0,-1,0,0,0,1.4);foreach(var o in new[]{m,n,e,t})Keller(o,S2);byte sch=Like(S);if(a["skin"]==0)Do(3,()=>{foreach(var o in new[]{m,n,e})if(o.N>1)for(int s=0;s<4;s++){var w=Of(o,s);int nn=o.Long(s),p=V(6,4,2,2),l=V(6,4,2,2);for(int yy=o.ys[1];yy<o.Y1+B(6);yy++)for(int x=0;x<nn;x++){byte b=w.Get(x,yy,0);if(b!=S&&b!=0&&b!=sch||b==0&&(Q>1||w.Get(x,yy,1)!=S))continue;int j=(yy-o.ys[1])/p,k=(yy-o.ys[1])%p,i=(x+(j&1)*l/2)%l;if(b==0)w.Set(x,yy,0,S);bool tief=Q<2&&k==0&&Min(i,l-1-i)<V(2,1,0,0);if(tief)w.Set(x,yy,0,0);else if((j&1)==1||Q>1&&(i+j)%2==0)w.Set(x,yy,0,sch);}}});
   Do(6,()=>{if(Q>1||roomsK>2)return;for(int i=0;i<n.N;i++){int h=Min(B(2.7),n.ys[i+1]-Slab-1-n.ys[i]);g.Box(n.x0+n.th,n.ys[i],n.z1-n.th,n.x1-n.th,n.ys[i]+h,m.z0+m.th,0);g.Box(n.x0+n.th,n.ys[i]-1,n.z1-n.th,n.x1-n.th,n.ys[i],m.z0+m.th,Fl);g.Box(e.x1-e.th,e.ys[i],e.z0+e.th,m.x0+m.th,e.ys[i]+h,e.z1-e.th,0);g.Box(e.x1-e.th,e.ys[i]-1,e.z0+e.th,m.x0+m.th,e.ys[i],e.z1-e.th,Fl);}});
   Fr(n,0,"P1.1:0.6:2.7 .5 P1.1:0.6:2.7 .5 P1.1:0.6:2.7","R1.1:0.7:2.5 .5 R1.1:0.7:2.5 .5 R1.1:0.7:2.5");Gf(n,0,'y',1.3,0.8,1.3);Fr(e,1,"R1.1:0.7:2.5 . R1.1:0.7:2.5");Gf(e,1,'P',1,0.6,1.4);Fr(m,0,".3 J1.6:0:2.8 .6",".3 R1.1:0.7:2.5 .6");Fr(m,3,".3 R1.1:0.7:2.6 .5 R1.1:0.7:2.6 .9",".3 R1.1:0.7:2.5 .5 R1.1:0.7:2.5 .9");Fr(m,2,"d1.1 . R1.1:0.7:2.6 . R1.1:0.7:2.6","R1.1:0.7:2.5*2.6");Fr(m,1,". R1.1:0.7:2.6 .",". R1.1:0.7:2.6 .");Zwerch(r,3,6.6,3.2,1.7,0,0.6);Zwerch(r,2,4,3.2,1.7,0,0.6);for(int i=0;i<t.N;i++){Kranz0(t,i,10,0.2,'R',0.9,0.7,2.5);if(i>0)Reif(t,t.ys[i],V(4,2,1,1),V(2,1,1,0),T);}{double top=Num(st.Split(' ')[^1]);Kranz0(t,t.N-1,10,0.2,'R',0.9,top+0.5,top+1.9);Reif(t,t.ys[t.N-1]+(int)(B(top)*ky),V(4,2,1,1),V(2,1,1,0),T);}
   // the veranda goes round the turret
   double vx=14.4;var v1=Laube(5.4,-3.4,vx,0,3.1,y,"fr",4,2,2,0.32,T);var v2=Laube(10.6,0,vx,7.4,3.1,y,"lb",1,4,2,0.32,T);var v3=Laube(5.4,-3.4,vx,0,3.1,y,"l",1,1,2,0.32,T);foreach(var v in new[]{v1,v2})Flach(v,2,0,B(0.25),R,T);Deck(5.4,-3.4,vx,0,y,Slab);Deck(10.6,0,vx,7.4,y,Slab,false);Do(1,()=>{int o=V(2,1,1,1),th=V(4,2,1,1);g.Box(X(5.4),0,X(-3.4)+o,X(vx)-o,y-Slab,X(-3.4)+o+th,S2);g.Box(X(vx)-o-th,0,X(-3.4)+o,X(vx)-o,y-Slab,X(7.4)-o,S2);g.Box(X(10.6),0,X(7.4)-o-th,X(vx)-o,y-Slab,X(7.4)-o,S2);g.Box(X(5.4),0,X(-3.4)+o,X(5.4)+th,y-Slab,X(-1.7),S2);});Rail(5.4,-3.4,vx,0,y,"fr",6);Rail(5.4,-3.4,vx,7.4,y,"l",6);Rail(10.6,0,vx,7.4,y,"b",6);if(Q<3){Kronen(v1);}Stufen(6.42,-3.4,0,1.6,y,0,S2,true,1);
   Schorn(3,6,0.8,1.5,2.6,Ma("RedBrick"),0);Schorn(8.4,8,0.8,0.8,3,Ma("RedBrick"),0);Grund(m,"x5(z5.2(L,D),z6.3(c,K))","x5(z5.2(B,B),z6.3(c,x8(W,B)))");Lampen(m,0,2.7,1.15,2.2);Raben(r,0.5);
  }
  void Academy()
  {
   string st=St("4 3.7");var m=Bx(0,0,21,9,0,st,0,-1,"UURUUO");m.loft="A";var t=Bx(21,0.8,27.8,7.6,0,st+" 3.6 3.6",0,-1,"YOJQ");t.haupt=true;var n=Bx(-6.6,-2,0,11,0,st,0,-1,"CR");n.loft="o";var r=Dach1(m,'k',1.15,0.3,0.3,0,1,0.12);Dach1(n,'k',1.5,0.3,0.35,0,2,0.12);Flach(t,1,0.1,0,Ma("Lead"),T);Zinnen(t,0.7,0.6);
   foreach(double x in new[]{21,27.8})foreach(double z in new[]{0.8,7.6}){var e=Rd(x,z,0.95,0,st+" 3.6 3.6 2.6",0,-1,"",8);Hut1(e.mx,e.mz,e.Y1,e.rr+V(3,2,1,0),e.rr,8,B(2.8),0.3,0,0);for(int i=1;i<e.N;i++)Kranz0(e,i,8,0,'l',0.3,1.2,2.4);Reif(e,e.Y1-B(0.1),V(4,2,1,1),V(2,1,1,0),T);}
   var v=Laube(0,-2.8,21,0,3.3,0,"f",7,1,3,0.55);Dach1(v,'f',0.22,0.25,0.05);string lo=".5 T1.9:1:3.1 . T1.9:1:3.1 . T1.9:1:3.1 . j1.4 . T1.9:1:3.1 . T1.9:1:3.1 . T1.9:1:3.1 .5",hi=".5 P1.7:0.8:3.2 . P1.7:0.8:3.2 . P1.7:0.8:3.2 . P1.7:0.8:3.2 . P1.7:0.8:3.2 . P1.7:0.8:3.2 . P1.7:0.8:3.2 .5";Fr(m,0,lo,hi);Fr(m,2,hi,hi);Streben(m,2,7,0.6,0.8,m.Y1-B(0.9),true);Do(5,()=>{if(strebeK==0)return;for(int i=0;i<=7;i++){int c=Clamp(Edge(m.x1,7,i),B(0.3),m.x1-B(0.3));var w=Of(m,0);int y0=v.Y1+B(0.9),wd=Max(1,B(0.6)),d=Max(1,B(0.3));w.Box(c-wd/2,y0,-d,c-wd/2+wd,m.Y1-B(0.9),0,S);if(Q<3)Fiale(2*(m.x1-c),-d,m.Y1-B(0.9),Max(1,wd-V(2,1,0,0)),V(26,13,5,3));}});
   Fr(n,0,"t3.4:0.9:3.5","I3.4:0.5:3.6");Gf(n,0,'y',1.6,1,1.6);Fr(n,2,"I3:0.8:3.5","I3.4:0.5:3.6");Fr(n,1,".5 P1.4:0.8:3.4 . P1.4:0.8:3.4 . P1.4:0.8:3.4 . P1.4:0.8:3.4 .5",".5 P1.4:0.8:3.2 . P1.4:0.8:3.2 . P1.4:0.8:3.2 . P1.4:0.8:3.2 .5");Streben(n,1,4,0.7,0.9,n.Y1-B(0.9),true);Fr(t,0,"J2.2:0:3.4","T2.6:0.7:2.9","P2.4:0.6:3","l0.8:0.8:2.9 .5 l0.8:0.8:2.9");Fr(t,2,"J1.8:0:3.2","T2.6:0.7:2.9","P2.4:0.6:3","l0.8:0.8:2.9 .5 l0.8:0.8:2.9");Fr(t,3,"P1.6:0.8:3.3","T2.6:0.7:2.9","P2.4:0.6:3","l0.8:0.8:2.9 .5 l0.8:0.8:2.9");Fr(t,1,"","",m.N>1?"":"P1.4:0.8:2.8","l0.8:0.8:2.9 .5 l0.8:0.8:2.9");foreach(var q in new[]{m,n,t})for(int i=1;i<q.N;i++)Belt(q,q.ys[i],V(4,2,1,1),V(2,1,1,1),T);foreach(double x in new[]{4.5,10.5,16.5})Zwerch(r,0,x,2.4,1.5,0,0.25);
   Grund(m,"z6(x6(U,x13(U,U)),c)","z6(x6(U,x13(R,U)),c)");Pforte(m,t,7);Pforte(m,n,7.4);Lampen(t,0,-1,1.5,2.6);Stufen(24.4,0.8,0,3,Slab,0,S2);Platte(0,-2.8,21,0,Slab,Slab,P2,T);Uhr1(t,0,t.ys[Min(3,t.N-1)]-B(0.1));Raben(r,0.5);
  }
  /// <summary>A clock on a wall, its middle at the height y.</summary>
  void Uhr1(Mass m,int s,int y)=>Do(7,()=>{var w=Of(m,s);double q=Max(1,B(0.62));int c=m.Long(s)/2,f=(int)q+V(2,1,1,0);if(Q==3||w.Get(c,y,-1)!=0&&Q>1)return;byte we=Ma("Plaster"),bl=Ma("PaintBlack");for(int x=-f;x<f;x++)for(int v=-f;v<f;v++){double u=x+0.5,z=v+0.5,d=Sqrt(u*u+z*z);if(d>f)continue;bool rand=d>q;double an=(Atan2(u,z)/(PI/6)+12)%1;bool zahl=!rand&&d>q*0.74&&(an<0.16||an>0.84),hand=Q<2&&(Abs(u)<0.6*V(1,1,1,1)+0.5&&z>0&&d<q*0.66||Abs(z-u*0.5)<0.8&&u>0&&d<q*0.46);w.Box(c+x,y+v,-V(2,1,1,1),c+x+1,y+v+1,1,rand?T:zahl||hand||d<1.4?bl:we);}});
  void Crypt()
  {
   int y=B(0.7);var m=Bx(0,0,5.8,7.6,y,"3.7",0,-1,"N");m.loft="o";Keller(m,S2);Do(1,()=>{int o=V(8,4,2,1);g.Box(m.x0-o,0,m.z0-o,m.x1+o,y/2,m.z1+o,S2);});var r=Dach1(m,'k',1.45,0.4,0.45,0,2,0.12);foreach(int s in new[]{1,3}){Fr(m,s,".5 l0.7:0.9:3 . l0.7:0.9:3 . l0.7:0.9:3 .5");Streben(m,s,3,0.6,0.6,m.Y1-B(0.2),true);}Fr(m,2,"P1.7:0.8:3.2");var v=Bx(1.2,-1.5,4.6,0,y,"3.1",0,0,"-");Keller(v,S2);Dach1(v,'k',1.9,0.25,0.3,3,2,0.1);Fr(v,0,"A2.1:0:3.3");Fries(m,m.Y1-V(2,1,0,0),T);Gf(m,0,'y',1.4,1.5,1.4);Gf(m,2,'z',1,1,1);
   Do(6,()=>{if(Q>1){var w0=Of(m,0);return;}int hw=B(0.75),c=X(2.9);g.Box(c-hw,y,v.z1-v.th-1,c+hw,y+B(2.4),m.z0+m.th,0);g.Box(c-hw,y-1,v.z1-v.th-1,c+hw,y,m.z0+m.th,P2);foreach(int d in new[]{-B(1),0,B(1)})ways.Add((c,m.z0+d,y));var w=g.At(c,0,v.z0+V(6,3,1,1));if(!doorsOpen||!inside)for(int x=-hw-B(0.3);x<hw+B(0.3);x++){if(w.Get(x,y+B(0.4),0)!=0)continue;int h=0;while(h<B(3.2)&&w.Get(x,y+h,0)==0)h++;bool stab=(x+400)%V(4,3,1,1)==0;for(int i=0;i<h;i++)if(stab||i%V(16,8,1,1)<V(2,1,1,1))w.Set(x,y+i,0,M);}else foreach(int f in new[]{-1,1})for(int i=0;i<hw;i++){int x=f<0?-B(1.05):B(1.05)-V(1,1,1,1),h=B(2.4);bool stab=i%V(4,3,1,1)==0;for(int k=0;k<h;k++)if((stab||k%V(16,8,1,1)<V(2,1,1,1))&&w.Get(x,y+k,i)==0)w.Set(x,y+k,i,M);}});if(Q>1)Fr(m,0,"J1.5:0:2.6");
   Stufen(2.9,-1.5,0,2.6,y,0,S2);Lampen(v,0,-1,1.35,2.2);Raben(r,0.5);
  }
  void Gate()
  {
   string st=St("4.2 2.7");if(st.IndexOf(' ')<0)st+=" 2.7";string ts=st.Split(' ')[0];var a0=Bx(-0.6,-0.2,4.6,5.2,0,st,0,-1,"ZB");a0.haupt=true;var b0=Bx(10.6,-0.2,15.8,5.2,0,st,0,-1,"OQ");a0.loft=b0.loft="A";var m=Bx(4.6,-0.5,10.6,5.5,0,ts,0,-1,"-");var o=Bx(4.6,-0.5,10.6,5.5,m.Y1,"3.2",0,-1,"J");o.loft="o";Dach1(a0,'k',1.5,0.5,0.6,0,2,0.4);Dach1(b0,'k',1.5,0.5,0.6,0,2,0.4);var r=Dach1(o,'h',2.1,0.8,-1,0,0,0.5);
   Do(4,()=>{int c=m.x1+m.x0,n=B(3.6);if(((n^m.x1-m.x0)&1)==1)n++;foreach(int s in new[]{0,2}){var w=Of(m,s);var q=Spitz(n,Min(B(4.1),m.Y1-Slab-V(6,3,1,1)),spitzK==0?3:spitzK,1,1);q.sill=0;q.inside=(u,y)=>0;if(Q==0)q.step=new[]{4,2,0,-2};Put(w,m.Long(s),0,q,m.th);}g.Box(m.x0+m.th,0,m.z0+m.th,m.x1-m.th,Slab,m.z1-m.th,P2);g.Box((c-n)/2,0,m.z0,(c+n)/2,V(2,1,1,0),m.z1,P2);foreach(int f in new[]{-1,1})for(int i=0;i<n/2-1;i++){int x=f<0?(c-n)/2-V(3,2,0,0):(c+n)/2+V(2,1,0,-1),h=B(2.6)+(int)(i*0.5),z=m.z0+m.th+i;if(Q>2)break;for(int k=Slab;k<h;k++)if(i%V(5,3,2,2)==0||k%V(18,9,5,9)<V(2,1,1,1))if(g.Get(x,k,z)==0)g.Set(x,k,z,M);}});
   foreach(var q in new[]{a0,b0}){Fr(q,0,"P1.2:0.8:2.7","P1.2:0.8:2.7");Fr(q,2,q==a0?"j1.3":"j1.3","P1.2:0.8:2.7");Fr(q,q==a0?1:3,"l0.8:0.9:2.7 . l0.8:0.9:2.7");Gf(q,0,'z',0.9,0.7,0.9);foreach(int s in new[]{0,2})Streben(q,s,1,0.6,0.6,q.Y1-B(0.7));}Fr(o,0,"P1.1:0.7:2.6 . P1.1:0.7:2.6");Fr(o,2,"P1.1:0.7:2.6 . P1.1:0.7:2.6");Fr(o,1,"P1.1:0.7:2.6");Fr(o,3,"P1.1:0.7:2.6");Fries(o,o.Y1,T);Belt(m,m.Y1,V(4,2,1,1),V(2,1,1,1),T);Uhr1(o,0,o.ys[0]+B(1.6));foreach(int s in new[]{0,1,2,3})Zwerch(r,s,s%2==0?7.6:2.5,2,1.8,0,0.3);
   foreach(int s in new[]{0,1}){double x0=s==0?-5:15.8,x1=s==0?-0.6:20.2;Do(5,()=>{int xa=X(x0),xb=X(x1),z=X(1.6),d=V(8,4,2,1),h=B(1);g.Box(xa,0,z,xb,h,z+d,S);g.Box(xa,h,z-V(1,1,0,0),xb,h+V(3,2,1,1),z+d+V(1,1,0,0),T);int hg=B(1.5),mz=z+d/2;for(int x=xa;x<xb;x++){if(x%V(5,3,2,2)==0)g.Box(x,h,mz,x+1,h+hg+(x/V(5,3,2,2)%2==0?V(3,1,0,0):0),mz+1,M);g.Box(x,h+hg-V(5,3,1,1),mz,x+1,h+hg-V(4,2,0,0),mz+1,M);}foreach(int x in new[]{xa,xb-B(0.6)}){g.Box(x,0,z-V(1,1,0,0),x+B(0.6),h+hg,z+d+V(1,1,0,0),S);Fiale(2*x+B(0.6),2*z+d,h+hg,Max(1,B(0.5)),V(20,10,4,3));}});}Lampen(m,0,-1,2.15,2.6);Raben(r,0.5);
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
  void DoAll(){for(int p=0;p<10;p++){for(int i=0;i<todo.Count;i++)if(todo[i].phase==p){var q=todo[i].act;q();}}}
  // ---- boxes ----
  sealed class Mass{public int wand=-1,x0,z0,x1,z1,th,skin,low,no;public int[]ys;public byte wall,wall2;public string use="",loft;public(int x0,int z0,int x1,int z1)?hole;public(int x0,int z0,int[,]lo,int[,]hi)?feld;public Mass hint,vorn,aus;public bool eins,ridgeX;public bool Auf=>loft=="o"||loft=="v";public bool hollow=true,flat=true,bare,aufs,haupt;public int rund;public double rr,mx,mz;public Func<int,double,double>prof;public double Weit(int x,int z)=>Off(x+0.5-mx,z+0.5-mz,rund>1?rund:0);public bool Ist(int x,int z)=>rund>0?Weit(x,z)<=rr:x>=x0&&x<x1&&z>=z0&&z<z1;public Func<int,int,int>roof;public int N=>ys.Length-1;public int Y0=>ys[0];public int Y1=>ys[ys.Length-1];public int Long(int s)=>s%2==0?x1-x0:z1-z0;public bool In(int x,int z)=>rund>0?Weit(x,z)<rr-th:x>=x0+th&&z>=z0+th&&x<x1-th&&z<z1-th;}
  readonly List<Mass>all=new List<Mass>();
  bool bare0;int Slab=>V(4,2,1,1);int Wall0=>V(8,4,2,1);
  string St(string usual,string id="storeys"){int n=a[id];if(n==0)return usual;var q=usual.Split(' ');var l=new List<string>();for(int i=0;i<n;i++)l.Add(q[Min(i,q.Length-1)]);return string.Join(" ",l);}
  Mass Bx(double x0,double z0,double x1,double z1,int y,string st,byte wall=0,int sk=-1,string use="",int th=0)
  {
   var q=st.Split(' ');var m=new Mass{x0=X(x0),z0=X(z0),x1=X(x1),z1=X(z1),low=y,th=th>0?th:Wall0,wall=wall>0?wall:S,skin=sk<0?skin:sk,use=use,no=all.Count,bare=bare0,ys=new int[q.Length+1]};m.wall2=m.wall==S2?S:S2;if(m.x1-m.x0<2*m.th+1)m.x1=m.x0+2*m.th+1;if(m.z1-m.z0<2*m.th+1)m.z1=m.z0+2*m.th+1;m.ys[0]=y+(y==0?Slab:0);for(int i=0;i<q.Length;i++)m.ys[i+1]=(i==0?y:m.ys[i])+Max(B(2.2),(int)Round(Num(q[i])*ky*U));all.Add(m);
   Do(1,()=>{if(m.rund>0){Rundbau(m);return;}g.Box(m.x0,m.low,m.z0,m.x1,m.Y1,m.z1,0);Shell(g,m.x0,m.z0,m.x1,m.z1,m.low,m.Y1,m.th,m.wall);for(int i=0;i<=m.N;i++)if(i==0||i==m.N||!m.bare)g.Box(m.x0+(i==m.N?0:m.th),m.ys[i]-Slab,m.z0+(i==m.N?0:m.th),m.x1-(i==m.N?0:m.th),m.ys[i],m.z1-(i==m.N?0:m.th),i==m.N?m.wall:Fl);});Do(3,()=>{if(m.rund>0){Rundhaut(m);return;}for(int s=0;s<4;s++)Haut(Of(m,s),m.Long(s),m.low,m,s);});return m;
  }
  static double Num(string s)=>double.Parse(s,System.Globalization.CultureInfo.InvariantCulture);
  Pen Of(Mass m,int s){var w=Face(g,m.x0,m.z0,m.x1,m.z1,s);return m.prof==null?w:w.At(0,0,(int)Round(m.rr-m.prof(m.low+B(1.4),s==1?-PI/2:s*PI/(s==3?6:2))));}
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
    
    case 6:Spots(w,n,y0,y1,c,V(8,4,2,1),V(8,4,1,1),0.42,c2,c3);break;
    case 7:
     {int ch=V(8,4,2,1),l=V(16,8,4,2);if(Q>1){Spots(w,n,y0,y1,c,l/2,1,0.3,c2,c3);break;}for(int y=y0;y<y1;y++){int r=(y-y0)/ch;if((y-y0)%ch==0&&y>y0){Row(y,1,1,0);continue;}for(int x=(r&1)*l/2;x<n;x+=l)if(x>0&&Is(x,y))w.Set(x,y,0,0);}break;}
    case 8:
     {int p=V(8,4,2,1);for(int y=y0;y<y1;y++){int k=(y-y0)%p,r=(y-y0)/p;if(Q==3){if((r&1)==1)Row(y,1,1,c2);continue;}if(Q==2){if(k==0)Row(y,1,1,c2);}else if(k==0||k==p-1)Row(y,1,k==0?2:1,0);else if(Q==0&&k==p/2)Row(y,1,1,c2);if(Q<3&&(r+s)%2==0&&y<m.Y1&&k>0&&k<p-V(1,1,0,0))foreach(int e in new[]{0,n}){int o=V(6,3,1,1);w.Where(e==0?-1:n,1,out int gx,out int gz);if(Inside(m,gx-shift,gz,y)||w.Get(e==0?0:n-1,y,2<m.th?2:0)==0)continue;w.Box(e==0?-o:n,y,1,e==0?0:n+o,y+1,V(7,3,2,1),Q<2&&k==1?c2:c);}}break;}
    case 10:{int p=V(5,3,2,2),l=V(5,3,2,2);for(int y=y0;y<y1;y++){int r=(y-y0)/p,k=(y-y0)%p;if(Q<2&&k==0){Row(y,1,1,0);continue;}for(int x=0;x<n;x++)if(Is(x,y)){int i=(x+(r&1)*l/2)/l;if(Q==0&&(x+(r&1)*l/2)%l==0)w.Set(x,y,0,0);else if(Hash01(i,r,5+s)<0.24)w.Set(x,y,0,c2);else if(Q>1&&k==0&&(i&1)==0)w.Set(x,y,0,c2);}}break;}
    
    case 12:
     {int st=V(1,1,1,1);for(int x=0;x<n;x+=st)for(int y=y0;y<y1;y+=st)if(Is(x,y)){double u=(x+s*700+m.no*90)/(double)U,v=(y-y0)/(double)U,q=Wave(u/1.9,v/1.4,21)*0.62+Wave(u/0.55,v/0.5,22)*0.24+Hash01(x+s*999,y,23)*0.1+Max(0,0.34-v*0.3);if(q>0.74)w.Set(x,y,0,m.wall2);else if(q>0.655)w.Set(x,y,0,c2);}break;}
    
    
    
    
    
   }
  }
  void Spots(Pen w,int n,int y0,int y1,byte c,int sw,int h,double part,byte c2,byte c3){sw=Max(1,sw);h=Max(1,h);for(int j=0;y0+j*h<y1;j++)for(int i=-1;i*sw<n;i++){w.Where(0,0,out int wx,out int wz);double q=Hash01(i+wx,j,wz*3+11);if(q>part)continue;byte b=q<part/2?c2:c3;int x0=i*sw+(j&1)*sw/2;for(int x=Max(0,x0);x<Min(n,x0+sw);x++)for(int y=y0+j*h;y<Min(y1,y0+j*h+h);y++)if(w.Get(x,y,0)==c)w.Set(x,y,0,b);}}
  static int Edge(int n,int k,int i)=>2*i>k?n-Edge(n,k,k-i):2*i==k?n/2:(int)Round(i*n/(double)k);
  void Fach(Mass m,int s,int i,int style,byte beam,double one=1.5)
  {
   Do(3,()=>
   {
    var w=Of(m,s);int n=m.Long(s),y0=i==0?m.low:m.ys[i],y1=m.ys[i+1],po=V(6,3,1,1),o=V(2,1,0,0),k=Max(2,(int)Round(n/(one*U))),rl=y0+B(1.1);void Bm(int xa,int ya,int xb,int yb){for(int x=xa;x<xb;x++)for(int y=ya;y<yb;y++)if(w.Get(x,y,0)==m.wall)w.Box(x,y,-o,x+1,y+1,1,beam);}Bm(0,y0,n,y0+po);Bm(0,y1-po,n,y1);if(Q<3&&style!=3)Bm(0,rl,n,rl+V(4,2,1,1));for(int e=0;e<=k;e++){int x=Clamp(Edge(n,k,e)-po/2,0,n-po);Bm(x,y0,x+po,y1);}
    if(Q>2||style<2)return;for(int e=0;e<k;e++){int xa=Clamp(Edge(n,k,e)-po/2,0,n-po)+po,xb=Clamp(Edge(n,k,e+1)-po/2,0,n-po),c=Min(e,k-1-e),len=xb-xa,lo=y0+po,hi=style==3?y1-po:c==0?y1-po:rl;if(len<2)continue;bool up=e<k/2==((i&1)==0),both=style==4&&c%2==1;if(style==2&&c>0)continue;for(int x=xa;x<xb;x++){double u=(x+0.5-xa)/len;int pw=Max(1,po-V(2,1,0,0)),sl=Max(pw,(int)Ceiling((hi-lo)/(double)len)),a0=lo+(int)(u*(hi-lo)),b0=lo+(int)((1-u)*(hi-lo));if(up||both)Bm(x,Max(lo,a0-sl/2),x+1,Min(hi,a0+sl-sl/2));if(!up||both)Bm(x,Max(lo,b0-sl/2),x+1,Min(hi,b0+sl-sl/2));}}
   });
  }
  void Sockel(Mass m,double high,byte c,bool even=false)=>Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),st=V(4,2,1,1);for(int x=0;x<n;x++){int h=m.low+Max(1,B(high)+(even?0:(int)Round((Hash01(x/st,s,m.no+seed)-0.6)*B(0.5))));for(int y=m.low;y<h;y++)if(w.Get(x,y,0)==m.wall)w.Set(x,y,0,c);}}});
  void Belt(Mass m,int y,int h,int o,byte c)=>Do(5,()=>{if(o>0)for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=-o;x<n+o;x++)if(w.Get(Clamp(x,0,n-1),y-1,0)!=0)for(int z=-o;z<0;z++)if(w.Get(x,y-h,z)==0)w.Box(x,y-h,z,x+1,y,z+1,c);}else for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=y-h;yy<y;yy++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,c);}});
  void Ecken(Mass m,int wide,int o,byte c,bool quoins=false)=>Do(5,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),th=V(8,4,1,1);for(int y=m.low;y<m.Y1;y++){int k=quoins&&((y-m.low)/th&1)==1?Max(1,wide*6/10):wide;foreach(int e in new[]{0,1})for(int x=e==0?-o:n-k;x<(e==0?k:n+o);x++){byte b=w.Get(Clamp(x,0,n-1),y,0);if(b==G||b==0)continue;w.Box(x,y,-o,x+1,y+1,1,c);}}}});
  // ---- what is in the walls, told in words from left to right: a letter and a width in blocks ("w1.4"), "." free room, "w1.4*3" as many as fit with a step of three blocks, ":1:2.4" sill and head
  // w window, W tall window, g glass wall, r ribbon, h high window, n slit, o round, a arched, A open arch, d door, D two leaves, e door with side lights, G garage, B barn door, L loft door, q shop window, p panel of the second stone, v slats, c niche, u opening, x wall ----
  List<(char k,int a,int b,string o)>Words(string spec,int n)
  {
   double kw=kx<1?Max(0.75,kx):1+(kx-1)*0.35;var t=new List<string>(spec.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries));if(t.Count>0){if(t[0][0]!='.'&&t[0].IndexOf('*')<0)t.Insert(0,".");if(t[^1][0]!='.'&&t[^1].IndexOf('*')<0)t.Add(".");}double Wd(string s){int e=1;while(e<s.Length&&(char.IsDigit(s[e])||s[e]=='.'))e++;return e>1?Num(s.Substring(1,e-1)):1;}
   double Ww(string s)=>"dDejJ".IndexOf(s[0])>=0?Max(Wd(s)*kw,Min(Wd(s),1)):Wd(s)*kw;// a door never gets too narrow for a player
   for(int pass=0;pass<9;pass++)
   {
    double fix=0;int stars=0,dots=0;foreach(var s in t)if(s[0]=='.')dots++;else if(s.IndexOf('*')>0)stars++;else fix+=Ww(s);var l=new List<string>();double left=(n/(double)U-fix-dots*0.3)/Max(1,stars);foreach(var s in t){int st=s.IndexOf('*');if(st<0){l.Add(s);continue;}double w0=Ww(s),step=s.Length>st+1&&char.IsDigit(s[st+1])?Num(s.Substring(st+1).Split(':')[0])*Max(0.75,kw):w0+1.3;int c=Max(1,(int)Floor(left/step+0.2));int o1=s.IndexOf(':');string one=s.Substring(0,st)+(o1>0?s.Substring(o1):"");l.Add(".");for(int i=0;i<c;i++){l.Add(one);l.Add(".");}}
    var q=new List<string>();foreach(var s in l)if(s[0]!='.'||q.Count==0||q[^1][0]!='.'||s.Length>1){if(s[0]=='.'&&q.Count>0&&q[^1]==".")q[^1]=s;else q.Add(s);}
    double sum=0,free=0;foreach(var s in q)if(s[0]=='.')free+=s.Length>1?Num("0"+s):1;else sum+=Max(1,Ww(s)*U);double least=free*V(5,3,1,1),f=sum+least>n?(n-least)/Max(1,sum):1;int things=0;foreach(var s in q)if(s[0]!='.')things++;if(f<0.6&&things>1){int cut=-1;for(int i=0;i<t.Count;i++)if(t[i][0]!='.'&&"dDeGBAjJ".IndexOf(t[i][0])<0)cut=i;if(cut<0)for(int i=0;i<t.Count;i++)if(t[i][0]!='.')cut=i;t.RemoveAt(cut);continue;}
    double room=free>0?(n-sum*f)/free:0,at=0;var r=new List<(char,int,int,string)>();foreach(var s in q){if(s[0]=='.'){at+=room*(s.Length>1?Num("0"+s):1);continue;}double w1=Max(1,Ww(s)*U)*f;int wi=Min(n,Max(1,(int)Round(w1))),p=at+w1/2<=n/2.0+0.01?(int)Round(at):n-(int)Round(n-at-w1)-wi;if(Abs(at+w1/2-n/2.0)<0.6&&((n^wi)&1)==1){if(wi>1&&wi>w1)wi--;else if(wi<n)wi++;p=(n-wi)/2;}p=Clamp(p,0,n-wi);int o1=s.IndexOf(':');r.Add((s[0],n-p-wi,n-p,o1>0?s.Substring(o1+1):""));at+=w1;}return r;
   }
   return new List<(char,int,int,string)>();
  }
  void Fr(Mass m,int s,params string[]rows)
  {
   Do(4,()=>
   {
    var w=Of(m,s);int n=m.Long(s);for(int i=0;i<m.N;i++)
    {
     string row=rows[Min(i,rows.Length-1)];if(row==""||row=="-")continue;int y=m.ys[i],h=m.ys[i+1]-Slab-y;if(i==0&&m.low>0)y=m.ys[0];var l=Words(row,n);for(int j=0;j<l.Count;j++){var(k,a0,b0,o)=l[j];if(Q<2&&"dDeAjJ".IndexOf(k)>=0&&m.hollow&&n>b0-a0+2*m.th+6){int e0=m.th+2,by=a0<e0?e0-a0:b0>n-e0?n-e0-b0:0;a0+=by;b0+=by;}int gl=j+1<l.Count?a0-l[j+1].b:a0,gr=j>0?l[j-1].a-b0:n-b0;Teil(w,m,k,a0,b0,y,h,o,Min(gl,gr),i*31+j*7+s*101+m.no*53,i);}
    }
   });
  }
  bool Zu(Pen w,int x0,int x1,int y0,int y1,int th){int st=V(6,3,1,1);foreach(int z in new[]{-V(4,3,1,1),-V(9,5,2,1)})for(int x=x0;x<x1+st;x+=st)for(int y=y0;y<y1+st;y+=st)if(w.Get(Min(x,x1-1),Min(y,y1-1),z)!=0)return true;return w.Get(x0,(y0+y1)/2,th-1)==0||w.Get(x1-1,(y0+y1)/2,th-1)==0||w.Get((x0+x1)/2,y1-1,th-1)==0;}
  Func<Pen,Mass,char,int,int,int,int,int,int,int,int,bool>more;
  byte Pane(int no)=>lit>0&&Hash01(no,seed,77)*100<lit?Lt:G;
  void Teil(Pen w,Mass m,char k,int x0,int x1,int y,int h,string opt,int gap,int no,int lev)
  {
   int n=x1-x0,th=m.th;double lo=0,hi=9;switch(k){case 'w':lo=0.95;hi=2.35;break;case 'W':lo=0.35;hi=2.6;break;case 'r':lo=1.1;hi=2.3;break;case 'h':lo=1.75;hi=2.5;break;case 'n':lo=0.4;hi=9;break;case 'o':lo=1.2;hi=2.4;break;case 'a':lo=0.8;hi=2.6;break;case 'A':hi=2.7;break;case 'd':case 'D':case 'e':hi=2.25;break;case 'G':hi=2.4;break;case 'B':hi=3;break;case 'L':lo=0.1;hi=2;break;case 'q':lo=0.5;hi=2.6;break;case 'u':hi=2.4;break;case 'c':lo=0.6;hi=2.2;break;case 'P':lo=0.8;hi=2.75;break;case 'l':case 't':lo=0.7;hi=2.75;break;case 'R':case 'T':case 'H':lo=0.85;hi=2.35;break;case 'y':lo=1;hi=3;break;case 'z':lo=1.3;hi=2.3;break;case 'I':lo=0.3;hi=9;break;case 'k':lo=0.1;hi=2.7;break;case 'j':case 'J':hi=2.65;break;}
   if(opt!=""){var q=opt.Split(':');if(q[0]!="")lo=Num(q[0]);if(q.Length>1&&q[1]!="")hi=Num(q[1]);}bool door="dDeGBuA".IndexOf(k)>=0;int ya=y+B(lo),yb=Min(y+h-V(4,2,1,1),y+B(hi));if(k=='p'||k=='v'||k=='x'){ya=y;yb=y+h;}if(yb-ya<V(6,3,2,1))yb=Min(y+h,ya+V(6,3,2,1));if(k=='x'||yb<=ya)return;if(m.prof!=null?w.Get((x0+x1)/2,(ya+yb)/2,V(4,2,1,1))==0:Zu(w,x0,x1,ya,Max(ya+1,yb-(yb-ya)/5),m.rund>0?Min(th,V(3,2,1,1)):th))return;if(m.prof!=null)w.Box(x0,ya,-V(14,7,3,2),x1,yb,0,0);if(Q<2&&"pvxo".IndexOf(k)<0)w.Box(x0,ya,-V(2,1,0,0),x1,yb,0,0);if(more!=null&&more(w,m,k,x0,x1,y,h,ya,yb,no,lev))return;
   switch(k)
   {
    
    
    
    
    case 'A':case 'a':Bogen(w,x0,x1,ya,yb,th,k=='A',no);return;
    
    case 'd':case 'D':case 'e':Tuer(w,x0,x1,ya,yb,th,k,no);Way(w,(x0+x1)/2,ya);return;
    
    
    
   }
  }
  void Rahmen(Pen w,int x0,int x1,int y0,int y1,byte c,bool sill=false)
  {
   if(rim==0||Q>2)return;int f=V(3,2,1,1),o=V(1,1,0,0);void Bit(int a0,int b0,int a1,int b1,byte q){for(int x=a0;x<a1;x++)for(int y=b0;y<b1;y++)if(w.Get(x,y,V(2,1,0,0))!=0)w.Box(x,y,-o,x+1,y+1,1,q);}
   switch(rim){case 1:Bit(x0-f,y0-(sill?f:0),x0,y1+f,c);Bit(x1,y0-(sill?f:0),x1+f,y1+f,c);Bit(x0,y1,x1,y1+f,c);if(sill)Bit(x0,y0-f,x1,y0,c);break;case 2:Bit(x0-f,y1,x1+f,y1+f+V(1,0,0,0),c);if(sill)Bit(x0-f,y0-f,x1+f,y0,c);break;case 3:{int hh=V(8,4,1,1);for(int x=x0-V(2,1,0,0);x<x1+V(2,1,0,0);x++)Bit(x,y1,x+1,y1+hh,Q<2&&(x-x0+60)%V(3,2,1,1)==0?S:c);if(sill)Bit(x0-1,y0-V(2,1,1,1),x1+1,y0,c);break;}case 4:Bit(x0-f,y0-(sill?f:0),x0,y1+f,c);Bit(x1,y0-(sill?f:0),x1+f,y1+f,c);Bit(x0,y1,x1,y1+f+V(1,1,0,0),c);if(sill)Bit(x0-f-1,y0-f,x1+f+1,y0,c);if(Q<2)w.Box((x0+x1)/2-V(2,1,0,0),y1,-V(3,2,0,0),(x0+x1+1)/2+V(2,1,0,0),y1+V(7,4,0,0),0,c);break;case 5:Bit(x0-V(5,3,1,1),y1,x1+V(5,3,1,1),y1+V(5,3,1,1),W2);if(sill)Bit(x0-V(4,2,1,1),y0-V(3,2,1,1),x1+V(4,2,1,1),y0,W2);break;}
  }
  void Bogen(Pen w,int x0,int x1,int y0,int y1,int th,bool open,int no)
  {
   int n=x1-x0;double r=n/2.0;int up=Rise(head,r,(n&1)==0?0.5:0);if(up>(y1-y0)*3/4)up=Rise(n>3?1:0,r,0.5);int hd=up==Rise(head,r,(n&1)==0?0.5:0)?head:n>3?1:0;int c=Max(1,(int)Round(n/(U*0.75)));var o=new Win{r=r,head=hd,h=Max(1,y1-y0-up),back=V(3,2,1,0),glass=1,G=Pane(no),B=F,M=F,T=T,T2=T==S?S2:S,S=T,cols=Q<2?c:1,rows=Q<2?V(9,5,0,0):0,frame=Q<2?1:0,step=Q==0?new[]{-1,-1,-1}:Q==1?new[]{-1}:Q==2&&n>3?new[]{0}:new int[0],wedge=Q<2?9:0};if(open)o.inside=(u,y)=>0;else if(Q<3){o.sill=V(2,1,1,0);o.so=V(2,1,1,0);o.sw=V(2,1,0,0);}Put(w,x0+x1,y0,o,th);
  }
  int head=2;
  void Tuer(Pen w,int x0,int x1,int y0,int y1,int th,char k,int no)
  {
   int d=Min(th-1,V(3,2,1,0)),t=V(2,1,1,1),need=y0+V(31,16,0,0)+(rim==0?t:0);if(y1<need&&y1-y0>V(26,13,0,0)&&(w.Get((x0+x1)/2,need+t,0)!=0||w.Get((x0+x1)/2,need+t,th/2)!=0))y1=need;bool frame0=rim==0&&Q<2;w.Box(x0,y0,-V(1,1,0,0),x1,y1,th,0);if(Q<2&&y0>1)w.Box(x0,y0-V(2,1,0,0),-V(2,1,0,0),x1,y0,th,P);Rahmen(w,x0,x1,y0,y1,T);if(rim==0&&Q<2){w.Box(x0,y0,d-1,x0+t,y1,d+t,F);w.Box(x1-t,y0,d-1,x1,y1,d+t,F);w.Box(x0,y1-t,d-1,x1,y1,d+t,F);x0+=t;x1-=t;y1-=t;}
   bool two=k=='D'&&x1-x0>V(20,10,3,2);int hw=two?(x1-x0)/2:x1-x0;
   foreach(int side in two?new[]{0,1}:new[]{0})
   {
    int a0=side==0?x0:x1-hw;if(doorsOpen&&Q<2){bool left=side==0&&(two||(no&1)==0);int f=frame0&&k!='e'?t:0,xx=left?x0-f:x1-t+f,d1=d+Max(1,f);if(inside)for(int i=0;i<hw;i++)Blatt(i,hw,(u,y,b,o)=>{if(w.Get(xx,y,d1+u)==0)w.Box(xx,y,d1+u,xx+t,y+1,d1+1+u,b);});continue;}
    Blatt(-1,hw,(u,y,b,o)=>{int x=side==0?a0+u:a0+hw-1-u;w.Box(x,y,d-o,x+1,y+1,d+t,b);});
   }
   void Blatt(int only,int n,Action<int,int,byte,int>dot)
   {
    int h=y1-y0;for(int u=only<0?0:only;u<(only<0?n:only+1);u++)for(int y=0;y<h;y++){int e=Min(u,n-1-u),o=0;byte b=W2;if(Q<2)switch(doorKind){case 0:b=(u/V(3,2,1,1)&1)==0?W2:W;if(Abs(y-h/5)<1||Abs(y-h*4/5)<1)b=M;break;case 1:{int p=h/3;bool rail0=e<V(2,1,0,0)||y%p<V(2,1,0,0)||y>h-V(3,2,0,0);b=rail0?W2:W;break;}case 2:b=e<V(2,1,0,0)||y<V(3,2,0,0)||y>h-V(3,2,0,0)?F:Pane(no);break;case 3:b=u>n*2/3&&u<n*2/3+V(3,2,0,0)&&y>h/5&&y<h*4/5?Pane(no):W2;break;}else if(doorKind==2)b=Pane(no);if(Q<2&&u>=n-V(4,2,0,0)&&u<n-V(2,1,0,0)&&y>=h*45/100&&y<h*45/100+V(doorKind==2?8:2,1,0,0)){b=M;o=1;}dot(u,y0+y,b,o);}
   }
  }
  int doorKind=3;
  // ---- roofs as fields of heights: the walls grow up to them ----
  bool Inside(Mass but,int x,int z,int y){foreach(var o in all)if(o!=but&&o.hollow&&o.In(x,z)&&y>o.low&&y<o.Y1)return true;return false;}
  static int Feld(Mass m,int x,int z,bool top){if(m.feld==null)return int.MinValue;var(x0,z0,lo,hi)=m.feld.Value;x-=x0;z-=z0;return x<0||z<0||x>=lo.GetLength(0)||z>=lo.GetLength(1)?int.MinValue:(top?hi:lo)[x,z];}
  int Hoehe(Mass m,int x,int z){int h=m.roof(x,z);m=m.aus??m;foreach(var o in all)if(o.eins&&(o.hint==m||o.vorn==m))h=Max(h,Feld(o,x,z,false));return h;}
  static(int x0,int z0,int x1,int z1)Luft(Mass m)=>m.hole??(m.Auf?(m.x0+m.th,m.z0+m.th,m.x1-m.th,m.z1-m.th):(0,0,0,0));
  void Offen(Mass m)
  {
   var(x0,z0,x1,z1)=Luft(m);int y=m.Y1,b=V(4,2,1,1),y0=Max(y-V(5,3,1,1),m.ys[m.N-1]+V(34,17,0,0));g.Box(x0,y-Slab,z0,x1,y,z1,0);if(m.loft=="v")return;y=y0+V(5,3,1,1);bool ax=m.ridgeX?x1-x0>B(3):x1-x0>(z1-z0)*3/2&&m.roof((m.x0+m.x1)/2,m.z0+1)<m.roof((m.x0+m.x1)/2,(m.z0+m.z1)/2);int n=ax?x1-x0:z1-z0,d=ax?z1-z0:x1-x0,k=Max(1,(int)Round(n/(2.6*U)));k+=k%2;if(d<B(1.5))return;
   void Bk(int p,int yy,int q,int l,byte c){for(int i=0;i<b;i++)for(int j=0;j<l;j++){int xx=ax?x0+p+i:x0+q+j,zz=ax?z0+q+j:z0+p+i;if(g.Get(xx,yy,zz)==0&&yy<m.roof(xx,zz))g.Set(xx,yy,zz,c);}}
   for(int i=m.hole==null?1:0;i<k+(m.hole==null?0:1);i++){int p=Clamp(Edge(n,k,i)-b/2,0,n-b);for(int yy=y0;yy<y;yy++)Bk(p,yy,0,d,W2);int px=ax?x0+p:(x0+x1)/2,pz=ax?(z0+z1)/2:z0+p,top=m.roof(px,pz);if(top<y+B(1.2))continue;bool heu=m.hole!=null&&(m.loft==null||m.loft=="o"),rand=heu&&d<(ax?m.z1-m.z0:m.x1-m.x0)-2*m.th-B(1);if(heu&&!rand&&d<B(8))continue;for(int yy=y;yy<top;yy++)if(rand){Bk(p,yy,-b,b,W2);Bk(p,yy,d,b,W2);}else Bk(p,yy,d/2-b/2,b,W2);if(heu)continue;int s=Min(d/3,top-y-V(6,3,1,1));for(int j=0;j<s;j++)foreach(int e in new[]{d/2-b/2-1-j,d/2-b/2+b+j})for(int v=0;v<b;v++)Bk(p,y+j+v,e,1,W2);}
  }
  int roofK,pitchK=100,eaveK=100,askRail;
  void Flach(Mass m,int kd,double par,int ov,byte c,byte edge)
  {
   Do(2,()=>
   {
    int y=m.Y1,pt=V(6,3,1,1),o=V(2,1,0,0),lid=V(3,2,1,1),ph=Max(lid,B(par));byte gr=c;if(kd==2){int th=V(6,3,1,1);for(int x=m.x0-ov;x<m.x1+ov;x++)for(int z=m.z0-ov;z<m.z1+ov;z++)if(!Inside(m,x,z,y+1)){bool e=x<m.x0-ov+V(2,1,1,1)||z<m.z0-ov+V(2,1,1,1)||x>=m.x1+ov-V(2,1,1,1)||z>=m.z1+ov-V(2,1,1,1);g.Box(x,y,z,x+1,y+th-(e?0:V(1,1,0,0)),z+1,e?edge:Q>1?edge:gr);if(Q>1&&!e)g.Set(x,y+th-1,z,gr);}return;}
    for(int x=m.x0-ov;x<m.x1+ov;x++)for(int z=m.z0-ov;z<m.z1+ov;z++){if(Inside(m,x,z,y+1))continue;int e=Min(Min(x-m.x0+ov,m.x1+ov-1-x),Min(z-m.z0+ov,m.z1+ov-1-z));if(e<pt){g.Box(x,y-(e<ov?V(4,2,1,1):0),z,x+1,y+ph-lid,z+1,m.wall);g.Box(x,y+ph-lid,z,x+1,y+ph,z+1,edge);}else g.Set(x,y-1,z,gr);}
    if(o>0)for(int s=0;s<4;s++){var w=Face(g,m.x0-ov,m.z0-ov,m.x1+ov,m.z1+ov,s);int n=m.Long(s)+2*ov;for(int x=-o;x<n+o;x++)if(w.Get(Clamp(x,0,n-1),y+ph-1,0)==edge)w.Box(x,y+ph-lid,-o,x+1,y+ph,0,edge);}
   });
  }
  // ---- slabs, rails, posts, steps ----
  void Platte(double x0,double z0,double x1,double z1,int y,int th,byte c,byte edge=0,int phase=5)=>Platte1(X(x0),X(z0),X(x1),X(z1),y,th,c,edge,phase);
  void Platte1(int ax,int az,int bx,int bz,int y,int th,byte c,byte edge=0,int phase=5)=>Do(phase,()=>{int e=V(2,1,1,1);for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){bool r=edge>0&&(x<ax+e||z<az+e||x>=bx-e||z>=bz-e);for(int yy=Max(0,y-th);yy<y;yy++)if(g.Get(x,yy,z)==0)g.Set(x,yy,z,r?edge:c);}});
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
     
     
     
     case 6:{int p=V(6,4,2,2),k=x%p;w.Box(x,y,0,x+1,y+V(2,1,0,0),V(4,2,1,1),T);w.Box(x,y+h-V(3,2,1,1),0,x+1,y+h,V(4,2,1,1),T);if(post||k<p/2){int bh=h-V(5,3,1,1);for(int i=0;i<bh;i++){bool fat=Q==0&&!post&&(i<1||i>2&&i<7);if(Q==0&&!post&&k==0&&!fat)continue;w.Box(x,y+V(2,1,0,0)+i,0,x+1,y+V(3,2,1,1)+i,post?V(4,2,1,1):V(3,1,1,1),T);}}break;}
     
     
     case 9:if(post)w.Box(x,y,0,x+1,y+h,t,c);w.Box(x,y+h-t,0,x+1,y+h,t,c);w.Box(x,y+h/2,0,x+1,y+h/2+1,1,c);break;
     
     default:{w.Box(x,y+h-V(2,1,1,1),0,x+1,y+h,t,c);if(Q<2)w.Box(x,y+V(2,1,0,0),0,x+1,y+V(3,2,0,0),t,c);if(post)w.Box(x,y,0,x+1,y+h,t,c);else if(x%V(4,3,2,3)==0)w.Box(x,y,0,x+1,y+h,1,c);break;}
    }
   }
  }
  void Post(double x,double z,int y0,int y1,double wide,byte c,bool round=false,int phase=5){int cx=X(x),cz=X(z);Do(phase,()=>Post1(cx,cz,y0,y1,wide,c,round));}
  void Post1(int cx,int cz,int y0,int y1,double wide,byte c,bool round){int n=Max(1,B(wide));if(round&&n>2){Drum(g,cx,cz,y0,y1,n/2.0,0,0,c);return;}int a0=cx-n/2,b0=cz-n/2;g.Box(a0,y0,b0,a0+n,y1,b0+n,c);}
  readonly List<(int x0,int x1,int z0,int z1,int y)>gates=new List<(int,int,int,int,int)>();
  void Tor1(Pen w,int a0,int a1,int y){w.Where(a0,-1,out int xa,out int za);w.Where(a1-1,V(5,3,2,2),out int xb,out int zb);gates.Add((Min(xa,xb)-shift,Max(xa,xb)-shift,Min(za,zb),Max(za,zb),y+w.Level));}
  void Stufen(double x,double z,int dir,double wide,int y1,int y0,byte c,bool solid=true,int kd=0){int cx=X(x),cz=X(z);{int n=Max(1,B(wide));Tor1(g.At(cx,0,cz,dir),-n/2,-n/2+n,y1);}Do(5,()=>{var w=g.At(cx,0,cz,dir);int n=Max(1,B(wide)),rise=V(8,4,2,1),run=V(8,4,2,1),m=(int)Ceiling((y1-y0)/(double)rise),a0=-n/2;double one=(y1-y0)/(double)Max(1,m);int Hy(int i)=>y1-(int)Round(i*one);for(int i=1;i<m;i++){int y=Hy(i),z1=-i*run;w.Box(a0,solid?y0:Max(y0,y-2*rise),z1,a0+n,y,z1+run,c);}if(kd>0&&m>2)foreach(int e in new[]{a0,a0+n-V(2,1,1,1)})for(int d=0;d<(m-1)*run;d++){int y=Hy(d/run+1),h=V(16,8,4,2),t=V(2,1,1,1),yy=y1-(int)((d+1)*one/run)+h-(int)(one/2);w.Box(e,yy-t,-d-1,e+t,yy+1,-d,M);h=yy-y;if(d%V(12,6,4,3)<t)w.Box(e,y,-d-1,e+t,y+h,-d,M);}});}
  void Schorn(double x,double z,double wide,double deep,double high,byte c,byte pot=0,int from=-1){int cx=X(x),cz=X(z),w1=Max(1,B(wide)),d1=Max(1,B(deep));Do(5,()=>{int x0=cx-w1/2,z0=cz-d1/2,top=0;for(int i=0;i<w1;i+=Max(1,w1-1))for(int j=0;j<d1;j+=Max(1,d1-1))top=Max(top,Hoch(x0+i,z0+j));int y1=top+B(high);int y0=from>=0?from:Max(0,top-B(2.5));if(from<0)for(int i=0;i<w1;i++)for(int j=0;j<d1;j++){int yy=Hoch(x0+i,z0+j)-V(3,2,1,1);g.Box(x0+i,yy,z0+j,x0+i+1,y1,z0+j+1,c);}Stack(g,x0,z0,x0+w1,z0+d1,from>=0?y0:top-1,y1,c,T==c?S2:T,pot);});}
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
  byte Stoff(char c){switch(c){case 'c':return C;case 'd':return C2;case 'w':return W2;case 'W':return W;case 'h':return Ma("Plaster");case 'k':return M;case 's':return Ma("Steel");case 't':return P;case 'g':return G;case 'y':return Lt;case 'a':return Wa;case 'n':return Ma("PaintGreen");case 'o':return Ma("DaubOrange");case 'r':return Ma("TileRed");case 'j':return Ma("DaubTan");case '2':return S2;case 'u':return Ma("Gold");case 'q':return Ma("GreenGlass");case 'v':return Ma("Purpleheart");case 'm':return Ma("RedGlass");case 'e':return Ma("Chalk");case 'x':return Ma("Dirt");default:return 0;}}
  bool Runde(Pen w,int cx,int cz,int y,int len,bool alongX)
  {
   if(frei)return false;
   var q=alongX?w.At(cx,0,cz):w.At(cx,0,cz,1);int hl=Max(B(0.55),len/2),hw=B(0.45),e=B(0.55),t=V(2,1,1,1),hh=V(14,7,2,1);if(!Frei(q,-hl-B(0.1),hl+B(0.1),-hw-e,hw+e,y,B(1.2)))return false;int pass=B(0.75),lane=0;q.Where(0,0,out int ax,out int az);foreach(var s in steps)if(Abs(s.y-y-w.Level)<B(1.5)&&Max(Max(s.x0-ax,ax-s.x1),Max(s.z0-az,az-s.z1))<B(4))lane=9;if(lane==9){foreach(int s in new[]{1,-1})if(lane==9&&Platz(q,-hl-pass,hl+pass,s>0?hw+e:-hw-e-pass,s>0?hw+e+pass:-hw-e,y))lane=s;if(lane==9)return false;for(int x=-hl;x<=hl;x+=B(0.5)){q.Where(x,lane*(hw+e+pass/2),out ax,out az);ways.Add((ax,az,w.Level+y));}}q.Box(-hl,y+hh-t,-hw,hl,y+hh,hw,W2);foreach(int x in new[]{-hl+1,hl-1-t})foreach(int z in new[]{-hw+1,hw-1-t})q.Box(x,y,z,x+t,y+hh-t,z+t,W2);int n=Max(1,2*hl/B(0.85));for(int i=0;i<n;i++)foreach(int s in new[]{-1,1}){int x=-hl+(2*i+1)*hl/n,z=s*(hw+V(2,1,0,0)),cw=V(4,2,1,1),z0=s<0?z-V(7,4,1,1):z,z1=s<0?z:z+V(7,4,1,1);q.Box(x-cw,y+V(7,4,1,1),z0,x+cw,y+V(8,5,2,2),z1,C);q.Box(x-cw,y,s<0?z0:z1-1,x+cw,y+V(16,8,3,2),s<0?z0+1:z1,W2);foreach(int xx in new[]{x-cw,x+cw-1})q.Box(xx,y,s<0?z1-1:z0,xx+1,y+V(7,4,1,1),s<0?z1:z0+1,W2);}q.Box(-t,y+hh,-t,t,y+hh+V(4,2,1,1),t,Stoff('o'));return true;
  }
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
   bool Raus(int cx,int cz,double an,int y){foreach(int d in new[]{1,-1})for(int k=0;k<5;k++){double b=an+d*k*PI/8;if(!Kopf(cx,cz,b,y))break;if(Kopf(cx,cz,b,y,1.2))return true;}return false;}bool Kette(int cx,int cz,double a1,int f){int y0=yb;foreach(int y2 in hoeher){int m2=(int)Ceiling((y2-y0)/(double)rise);if(!Platz(g,cx-r,cx+r,cz-r,cz+r,y2)||!Kopf(cx,cz,a1+f*(m2+1)*PI/6,y2)||!Raus(cx,cz,a1+f*(m2+1)*PI/6,y2))return false;a1+=f*(m2+2)*PI/6;y0=y2;}return true;}
   foreach(var q in spindel)if(q.y==ya&&q.r==r&&q.x-r>=x0&&q.x+r<=x1&&q.z-r>=z0&&q.z+r<=z1&&Platz(g,q.x-r,q.x+r,q.z-r,q.z+r,yb))for(int s=0;s<3&&best>0;s++){double b0=q.an+q.f*s*PI/6;if(s>0){bool rund=true;for(double u=-0.5;u<s;u+=0.5)rund&=Kopf(q.x,q.z,q.an+q.f*u*PI/6,ya,0.62,0.32);if(!rund)break;}if(!Kopf(q.x,q.z,b0+q.f*(m+1)*PI/6,yb)||!Raus(q.x,q.z,b0+q.f*(m+1)*PI/6,yb)&&x1-x0>3*r)continue;pick=(q.x,q.z,0,q.f);an0=b0;weiter=true;best=-1;if(s>0)for(int x=-r-2;x<r+2;x++)for(int z=-r-2;z<r+2;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5)),v=((Atan2(x+0.5,-z-0.5)-b0)*q.f/(PI/6)%12+12)%12;if(d>=r&&d<r+1.5&&(v<1||v>10.5))g.Box(q.x+x,ya,q.z+z,q.x+x+1,ya+V(16,8,4,2),q.z+z+1,0);}}
   for(int cx=x0+r;cx<=x1-r;cx+=st)for(int cz=z0+r;cz<=z1-r;cz+=st)
    {
     double c0=Min(cx-r-X0,X1-r-cx)+Min(cz-r-Z0,Z1-r-cz);if(c0>=best||wer!=null&&Inside(wer,cx,cz,ya+1)||ways.Exists(q=>Abs(q.y-yb)<V(6,3,1,1)&&Abs(q.x-shift-cx)<r+B(0.3)&&Abs(q.z-cz)<r+B(0.3))||!Frei(g,cx-r,cx+r,cz-r,cz+r,ya,B(2))||!Platz(g,cx-r,cx+r,cz-r,cz+r,yb))continue;
     for(int t=0;t<16&&c0<best;t++){int f=t%8<4?1:-1;double a0=Ab(t);if(Kopf(cx,cz,a0-f*PI/4,ya)&&Kopf(cx,cz,a0+f*(m+1)*PI/6,yb)){double c1=c0+(Kette(cx,cz,a0+f*(m+2)*PI/6,f)?0:900)+(Raus(cx,cz,a0-f*PI/4,ya)?0:300)+(Raus(cx,cz,a0+f*(m+1)*PI/6,yb)?0:500);if(c1<best){best=c1;pick=(cx,cz,t,f);}}}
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
   var oben=new HashSet<(Mass,int)>();void Oben(Mass p,int i){if(oben.Add((p,i)))foreach(var(a,ia,b,ib)in tueren){if(a==p&&ia==i)Oben(b,ib);if(b==p&&ib==i)Oben(a,ia);}}double Gr0(Mass p)=>(p.haupt?1e6:1)*(p.x1-p.x0)*(double)(p.z1-p.z0)*(p.N>1?1:0.01)-p.no*0.001;var folge=new List<Mass>(all);folge.Sort((p,q)=>p.low!=q.low?p.low.CompareTo(q.low):Gr0(q).CompareTo(Gr0(p)));
   foreach(var m in folge){if(!m.hollow||m.use=="-"||m.use=="")continue;int t=m.th;wer=m;for(int i=0;i+1<m.N;i++){if(oben.Contains((m,i+1)))continue;hoeher.Clear();for(int j=i+2;j<m.N;j++)hoeher.Add(m.ys[j]);if(m.rund>0)foreach(var o in all)if(o!=m&&o.hollow&&o.low==m.Y1&&o.use!="-"&&o.use!="")hoeher.Add(o.ys[0]);var r=Auf(m,i,At(m,i+1))??Auf(m,i,At(m,i+1),2);if(r!=null){At(m,i).Add(r.Value);Oben(m,i+1);}}hoeher.Clear();wer=null;foreach(var o in all)if(o!=m&&o.hollow&&o.low==m.Y1&&o.use!="-"&&o.use!=""&&!oben.Contains((o,0))){int x0=Max(m.x0+t,o.x0+o.th),x1=Min(m.x1-t,o.x1-o.th),z0=Max(m.z0+t,o.z0+o.th),z1=Min(m.z1-t,o.z1-o.th);Enge(m,o,ref x0,ref z0,ref x1,ref z1);if(Max(x1-x0,z1-z0)<B(2)||Min(x1-x0,z1-z0)<B(1.5)||At(m,99).Count>0)continue;(int,int,int,int)?r=null;if(Max(x1-x0,z1-z0)<B(3.2)||Min(x1-x0,z1-z0)<B(2)){r=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);if(r!=null){At(m,m.N-1).Add(r.Value);At(m,99).Add(r.Value);Oben(o,0);}continue;}if(kx<0.95&&(x1-x0)*(double)(z1-z0)<20*U*U)r=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,1)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);r??=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2)??Not1(m,o,At(o,0));if(r!=null){At(m,m.N-1).Add(r.Value);At(m,99).Add(r.Value);Oben(o,0);}}}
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
   var dach=new List<Mass>();foreach(var m in all)if(m.hollow&&m.use!="-"&&m.use!=""&&m.roof!=null&&!m.Auf&&m.loft!="-"){var d=Boden(m,At);if(d!=null)dach.Add(d);}
   wer=null;if(roomsK>1)return;dach.InsertRange(0,all);foreach(var m in dach){if(!m.hollow||m.use=="-"||m.use=="")continue;int u=0;for(int i=0;i<m.N;i++){if(Geplant(m,i))continue;double area=(m.x1-m.x0)*(double)(m.z1-m.z0)/U/U;bool one="GSAHCEXUJNDRZM".IndexOf(m.use[Min(u,m.use.Length-1)])>=0;int n=one||m.rund>0?1:Clamp((int)Round(area/34),1,4);var l=new List<(int x0,int z0,int x1,int z1)>{(m.x0+m.th,m.z0+m.th,m.x1-m.th,m.z1-m.th)};Teile(m,i,l,n,At(m,i));char[]ks;int bad,tiny;for(int more=0;;more++){ks=new char[l.Count];bad=tiny=-1;for(int q=0;q<l.Count;q++){int v=u+q;ks[q]=m.use[v<m.use.Length?v:m.use.Length-1-(v-m.use.Length)%Max(1,Min(2,m.use.Length))];if(ks[q]=='W')bad=q;double Gr(int e)=>(l[e].x1-l[e].x0)*(double)(l[e].z1-l[e].z0);if("GSAH".IndexOf(ks[q])<0&&!At(m,i).Exists(e=>e.Item1<l[q].x1&&e.Item3>l[q].x0&&e.Item2<l[q].z1&&e.Item4>l[q].z0)&&(tiny<0||Gr(q)<Gr(tiny)))tiny=q;}if(more>0||bad<0||tiny>=0||l.Count==1)break;Teile(m,i,l,l.Count+1,At(m,i));}if(bad>=0&&l.Count==1)ks[0]='B';else if(bad>=0&&tiny>=0)(ks[bad],ks[tiny])=(ks[tiny],ks[bad]);else if(bad>=0)ks[bad]='O';int at0=u;foreach(var r in l){char k=ks[u-at0];int ri=m.rund>0?(int)(m.rr*0.15):0;offenK=ri>0;if(inside)Stellen(r.x0+ri,r.z0+ri,r.x1-ri,r.z1-ri,m.ys[i],m.ys[i+1]-Slab-m.ys[i],k,u*7+m.no);offenK=false;u++;}}}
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
   int hh=Min(h,B(2.9)),rim=V(5,3,1,1),st=V(2,1,1,1),half=V(5,2,1,1),low=V(9,5,1,1),top=V(30,15,1,1);if(into==null){bx=x0;bz=z0;}int mx=into?.GetLength(0)??x1-x0,mz=into?.GetLength(1)??z1-z0;if(x1<=x0||z1<=z0)return;bool In(int a,int b)=>a>=0&&b>=0&&a<mx&&b<mz&&(into==null||into[a,b]);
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
  void Pass(Mass p,Mass q){if(p.rund>0||q.rund>0)Rpass(p,q);else Pass0(p,q);}void Pass0(Mass p,Mass q)
  {
   if(!p.hollow||!q.hollow||p.use=="-"||q.use=="-"||p.use==""||q.use=="")return;for(int i=0;i<p.N;i++)for(int j=0;j<q.N;j++){if(Abs(p.ys[i]-q.ys[j])>V(8,4,2,1))continue;int y=Max(p.ys[i],q.ys[j]),wd=B(1.4),hh=Min(B(2.3),Min(p.ys[i+1],q.ys[j+1])-Slab-y-V(2,1,0,0));for(int ax=0;ax<2;ax++){int a0=Max(ax==0?p.z0:p.x0,ax==0?q.z0:q.x0)+Wall0,a1=Min(ax==0?p.z1:p.x1,ax==0?q.z1:q.x1)-Wall0;if(a1-a0<B(1))continue;foreach(var(l,r)in new[]{(p,q),(q,p)}){int e=ax==0?l.x1:l.z1,f=ax==0?r.x0:r.z0;if(Abs(e-f)>V(1,1,1,1))continue;wd=Min(wd,a1-a0);int c=Pf0(p,q,(a0+a1)/2,a0,a1,wd);for(int k=-wd/2;k<wd-wd/2;k++)for(int d=-l.th;d<r.th;d++)if(ax==0)g.Box(e+d,y,c+k,e+d+1,y+hh,c+k+1,0);else g.Box(c+k,y,e+d,c+k+1,y+hh,e+d+1,0);for(int d=-l.th;d<r.th;d++)for(int k=-wd/2;k<wd-wd/2;k++){int x=ax==0?e+d:c+k,z=ax==0?c+k:e+d;if(g.Get(x,y-1,z)==0)g.Set(x,y-1,z,Fl);}foreach(int d in new[]{-B(1.2),0,B(1.2)})ways.Add(((ax==0?e+d:c)+shift,ax==0?c:e+d,y));tueren.Add((p,i,q,j));}}
    bool da=false;foreach(var(o,m)in new[]{(p,q),(q,p)})for(int s=0;s<4&&!da;s++){var w=Of(o,s);int n=o.Long(s),a0=-1,a1=-1;for(int x=o.th;x<n-o.th;x++){bool ok=w.Get(x,y+B(1),1)!=0;foreach(double d in new[]{0.1,0.6,1.1}){w.Where(x,-B(d),out int wx,out int wz);wx-=shift;ok&=m.In(wx,wz)&&g.Get(wx,y+B(1),wz)==0&&w.Get(x,y+B(1),o.th-1+B(d))==0;}if(ok){if(a0<0)a0=x;a1=x+1;}}if(a0<0||a1-a0<B(1.3))continue;int c=(a0+a1)/2,hw=B(0.5);w.Box(c-hw,y,0,c+hw,y+Min(hh,B(2.15)),o.th,0);for(int x=c-hw;x<c+hw;x++)for(int z=0;z<o.th;z++)if(w.Get(x,y-1,z)==0)w.Set(x,y-1,z,Fl);Way(w,c,y);tueren.Add((p,i,q,j));da=true;}}
  }
  void Teile(Mass m,int lev,List<(int x0,int z0,int x1,int z1)>l,int n,List<(int x0,int z0,int x1,int z1)>stay)
  {
   int t=V(3,2,1,1),y0=m.ys[lev],y1=m.ys[lev+1]-Slab;var(hx0,hz0,hx1,hz1)=m.roof!=null&&lev==m.N-1?Luft(m):(0,0,0,0);for(int round=0;l.Count<n&&round<6;round++)
   {
    int big=0;double most0=0;for(int i=0;i<l.Count;i++){double q=(l[i].x1-l[i].x0)*(double)(l[i].z1-l[i].z0);if(q>most0){most0=q;big=i;}}var r=l[big];bool ax=r.x1-r.x0>=r.z1-r.z0;int a0=ax?r.x0:r.z0,a1=ax?r.x1:r.z1;if(a1-a0<B(5.6))return;int best=-1;double cost=1e9;for(int p=a0+B(2.6);p<=a1-B(2.6)-t;p+=V(4,2,1,1)){bool hit=false;foreach(var s in stay)if(p+t>(ax?s.x0:s.z0)&&p<(ax?s.x1:s.z1)&&(ax?s.z1>r.z0&&s.z0<r.z1:s.x1>r.x0&&s.x0<r.x1))hit=true;foreach(var s in augen)if(Abs(s.y-m.ys[lev+1])<3&&p+t>(ax?s.x0:s.z0)&&p<(ax?s.x1:s.z1)&&(ax?s.z1>r.z0&&s.z0<r.z1:s.x1>r.x0&&s.x0<r.x1))hit=true;if(hit)continue;double c=Abs(p-(a0+(a1-a0)*(0.42+0.16*Hash01(lev,l.Count,seed))))/U;foreach(int e in new[]{0,1})for(int d=-1;d<=t;d++)foreach(double h in new[]{0.6,1.5,2.2}){int z=ax?e==0?r.z0-1:r.z1:p+d,x=ax?p+d:e==0?r.x0-1:r.x1;byte b=g.Get(x,y0+B(h),z);if(b==0||b==G||b==Lt||b==F)c+=3;}foreach(var(wx,wz,wy)in ways)if(Abs(wy-y0)<B(1)&&Abs((ax?wx:wz)-shiftX(ax)-p-t/2)<B(0.8)&&(ax?wz>r.z0-B(1)&&wz<r.z1+B(1):wx-shift>r.x0-B(1)&&wx-shift<r.x1+B(1)))c+=400;if(c<cost){cost=c;best=p;}}
    if(best<0||cost>=400)return;int b0=ax?r.z0:r.x0,b1=ax?r.z1:r.x1,dw=B(1),door=-1;for(int k=0;k<9&&door<0;k++){int c=b0+(int)((b1-b0)*(0.5+(k%2==0?1:-1)*(k+1)/2*0.1))-dw/2;if(c<b0+V(3,2,1,1)||c+dw>b1-V(3,2,1,1))continue;bool ok=true;foreach(int d in new[]{-B(0.5),t+B(0.5)})for(int e=0;e<=dw;e+=dw/2)if(g.Get(ax?best+d:c+e,y0+B(0.6),ax?c+e:best+d)!=0||g.Get(ax?best+d:c+e,y0+B(1.9),ax?c+e:best+d)!=0||g.Get(ax?best+d:c+e,y0-1,ax?c+e:best+d)==0)ok=false;if(ok)door=c;}for(int c=b0+V(3,2,1,1);c+dw<=b1-V(3,2,1,1)&&door<0;c+=V(2,1,1,1)){bool ok=true;foreach(int d in new[]{-B(0.4),t+B(0.4)})for(int e=0;e<=dw;e+=V(4,2,1,1))if(g.Get(ax?best+d:c+e,y0+B(0.6),ax?c+e:best+d)!=0||g.Get(ax?best+d:c+e,y0-1,ax?c+e:best+d)==0)ok=false;if(ok)door=c;}if(door<0)return;for(int c=b0;c<b1;c++)for(int d=0;d<t;d++){int x=ax?best+d:c,z=ax?c:best+d;int lo=door>=0&&c>=door&&c<door+dw?y0+B(2.15):y0;int hi=x>=hx0&&x<hx1&&z>=hz0&&z<hz1?Hoehe(m,x,z)-1:y1;for(int y=lo;y<hi;y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,L);if(door>=0&&(c==door-1||c==door+dw)&&Q==0)g.Box(x,y0,z,x+1,y0+B(2.2),z+1,W2);}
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
  bool feuer=true;
  // ---- round the house and on it. The things stand on what is under them ----
  int Boden(int x,int z,int y){int k=0;while(k<B(1.5)&&g.Get(x,y+k,z)!=0)k++;return y+k;}
  bool Platz(int x0,int z0,int x1,int z1,int y,int h){int st=V(4,2,1,1);for(int x=x0;x<x1+st;x+=st)for(int z=z0;z<z1+st;z+=st)for(int i=0;i<h;i+=st)if(g.Get(Min(x,x1-1),y+i,Min(z,z1-1))!=0)return false;return true;}
  void Ding(double x,double z,int y,double hw,double hd,double high,Action<Pen>draw){int cx=X(x),cz=X(z),a0=Max(1,B(hw)),b0=Max(1,B(hd));Do(7,()=>{int yy=Boden(cx,cz,y);if(yy>0)foreach(int i in new[]{-a0+1,a0-1})foreach(int j in new[]{-b0+1,b0-1})if(g.Get(cx+i,yy-1,cz+j)==0)return;if(Platz(cx-a0,cz-b0,cx+a0,cz+b0,yy,B(high)))draw(g.At(cx,yy,cz));});}
  void Fass(double x,double z,int y=0)=>Ding(x,z,y,0.45,0.45,1,p=>{int h=V(16,8,4,2),r=V(6,3,1,1);Drum(p,0,0,0,h,r+0.3,0,0,W2);if(Q<2)foreach(int yy in new[]{h/5,h*3/4})Drum(p,0,0,yy,yy+V(2,1,0,0),r+1,0,0,M);});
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
   for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){byte m=karte[i,j];if(m<2)continue;int x=i+mx,z=j+mz;if(m==2)Col(x,z,py,Decke(x,z),L);else if(m==5){Col(x,z,py,yd,W2);Col(x,z,yd,Decke(x,z),L);}else{if(m==4){bool bar=((x+z)%B(1.5)+B(1.5))%B(1.5)<V(2,1,1,1);Col(x,z,py,py+V(3,2,1,1),M);Col(x,z,py+V(3,2,1,1),yd,bar?M:G);}Col(x,z,yd,Decke(x,z),m==4?M:L);if(Q==0&&b.Eben&&m==3&&yd<py+ph)g.Set(x,yd,z,W2);}}
   // floors: boards in flats, carpet in offices, stone in halls
   foreach(var r in raeume){byte f="Yc".IndexOf(r.k)>=0&&stein?P2:(byte)0;if(f==0)continue;double st=b.Eben?1:0.6;for(double v=r.z0+st/2;v<(b.r>0?Min(r.z1,r.z0+r.far+U):r.z1);v+=st)for(double u=r.x0+st/2;u<r.x1;u+=st*b.Weit(v)){var(x,z)=b.P(u,v);if(Kt(x,z)!=0&&g.Get(x,py-1,z)!=0)g.Set(x,py-1,z,f);}}
   if(roomsK>0)return;for(int i=0;i<n;i++){var r=raeume[i];if("khnV".IndexOf(r.k)>=0)continue;double mv=b.r>0||!b.Eben?r.z0+r.far/2:(r.z0+r.z1)/2;Einrichten(r,(r.x0+r.x1)/2,mv,no*31+i*7);}
  }
  void Einrichten(Raum r,double u,double v,int no)
  {
   if(r.k=='c'){if(Q>0||!blatt.Eben)return;bool ax=r.x1-r.x0>r.z1-r.z0;double len=ax?r.x1-r.x0:r.z1-r.z0;int m=Max(1,(int)(len/B(4)));for(int i=0;i<m;i++)Lampe((int)(ax?r.x0+(2*i+1)*len/(2*m):u),(int)(ax?v:r.z0+(2*i+1)*len/(2*m)),py+ph);return;}
   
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
  Func<Blatt,string>anders;
  void Innen(Mass m,int lev,string s,int ox=0,int oz=0){if(Q>1||roomsK>1)return;py=m.ys[lev];ph=m.ys[lev+1]-Slab-py;kerne=new List<Kern>();wege0=ways.Count;Flut((m.x0+m.x1)/2+ox,(m.z0+m.z1)/2+oz);Sperren();Etage(s,new Blatt{x0=m.x0+m.th,z0=m.z0+m.th,x1=m.x1-m.th,z1=m.z1-m.th},lev);}
  const string Ring="ze(c,zf(xa(c,xb(k,c)),c))";// a corridor round a core
  // ---- plans for the storeys of boxes: a line of text for each, stairs where the plan has room for them ----
  readonly Dictionary<(Mass,int),string>plaene=new Dictionary<(Mass,int),string>();readonly Dictionary<Mass,(double x0,double z0,double x1,double z1)>stiegen=new Dictionary<Mass,(double,double,double,double)>();
  void Grund(Mass m,params string[]s){for(int i=0;i<m.N;i++){string t=s[Min(i,s.Length-1)];if(t!="")plaene[(m,i)]=t;}}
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
  // ---- round and many-sided parts ----
  Mass Rd(double x,double z,double r,int y,string st,byte wall=0,int sk=-1,string use="",int sides=0,bool offen=false)
  {
   var m=Bx(x-r,z-r,x+r,z+r,y,st,wall,sk,use);int d=Max(3,X(2*r));m.x1=m.x0+d;m.z1=m.z0+d;m.rund=sides==0?1:sides;m.rr=d/2.0;m.mx=m.x0+m.rr;m.mz=m.z0+m.rr;m.aufs=offen;if(Q<2)m.th+=V(2,1,0,0);return m;
  }
  void Rundbau(Mass m)
  {
   int t=Wall0;if(m.prof!=null)
   {
    int f=(int)m.rr+B(1.6);for(int x=(int)m.mx-f;x<m.mx+f;x++)for(int z=(int)m.mz-f;z<m.mz+f;z++){double u=x+0.5-m.mx,v=z+0.5-m.mz,d=Sqrt(u*u+v*v),an=Atan2(u,-v);if(d>m.rr+B(1.6))continue;for(int y=m.low;y<m.Y1;y++){double r=m.prof(y,an);if(d>r)continue;double hole=Min(r,Min(m.prof(y-1,an),m.prof(Min(m.Y1-1,y+1),an)))-t;bool boden=false;for(int i=0;i<=m.N;i++)boden|=y>=m.ys[i]-Slab&&y<m.ys[i];g.Set(x,y,z,d>hole?m.wall:boden?Fl:(byte)0);}}return;
   }
   for(int x=m.x0;x<m.x1;x++)for(int z=m.z0;z<m.z1;z++)
    {
     double d=m.Weit(x,z);if(d>m.rr)continue;if(d<=m.rr-t){g.Box(x,m.low,z,x+1,m.Y1,z+1,0);for(int i=0;i<=m.N;i++)if(i==0||i==m.N||!m.bare)g.Box(x,m.ys[i]-Slab,z,x+1,m.ys[i],z+1,i==m.N?m.wall:Fl);continue;}
     int y=m.low;if(m.aufs)foreach(var o in all)if(o!=m&&o.hollow&&o.rund==0&&o.In(x,z)&&o.low<=y)y=Max(y,o.Y1);if(y<m.Y1)g.Box(x,y,z,x+1,m.Y1,z+1,m.wall);
    }
  }
  void Rundhaut(Mass m)
  {
   byte c=m.wall,c1=Like(c),c2=Like(c,1);if(m.skin==0)return;int bw=m.skin==4?V(8,4,2,1):m.skin==7?V(16,8,4,2):m.skin==10?V(5,3,2,2):m.skin==3?V(4,2,1,1):V(8,4,2,1),bh=m.skin==4?V(4,2,1,1):m.skin==10||m.skin==1?V(5,3,2,2):V(8,4,1,1);for(int x=m.x0;x<m.x1;x++)for(int z=m.z0;z<m.z1;z++)
    {
     double d=m.Weit(x,z);if(d>m.rr||d<m.rr-1.02)continue;double dx=x+0.5-m.mx,dz=z+0.5-m.mz,a=m.rund==1?(Atan2(dx,-dz)+PI)*m.rr:m.rund==4?(Abs(dx)>Abs(dz)?dz:dx)+2000:(Abs(dx)>Abs(dz)?dz:dx)*1.2+2000+(dx>0?300:0)+(dz>0?700:0);
     for(int y=m.low;y<m.Y1;y++){if(g.Get(x,y,z)!=c)continue;int j=(y-m.low)/bh,k=(y-m.low)%bh;double q=a+(j&1)*bw/2.0,h=Hash01((int)Floor(q/bw),m.skin==3?0:j,23+m.no);if(m.skin==1&&k==0&&y>m.low||m.skin==10&&(k==0||Q==0&&q-Floor(q/bw)*bw<1)&&y>m.low){g.Set(x,y,z,Q<2?(byte)0:c1);continue;}if(m.skin==7&&Q<2&&(k==0||q-Floor(q/bw)*bw<1)&&y>m.low){g.Set(x,y,z,0);continue;}if(m.skin==1)continue;double part=m.skin==6?0.42:m.skin==3?0.36:m.skin==12?0:0.22;if(m.skin==12){double v=(y-m.low)/(double)U,e=Wave(a/U/1.9,v/1.4,21)*0.62+Wave(a/U/0.55,v/0.5,22)*0.24+Hash01((int)a,y,23)*0.1+Max(0,0.34-v*0.3);if(e>0.74)g.Set(x,y,z,m.wall2);else if(e>0.655)g.Set(x,y,z,c1);continue;}if(h<part/2)g.Set(x,y,z,c1);else if(h<part)g.Set(x,y,z,c2);}
    }
  }
  void Reif(Mass m,int y,int h,int o,byte c){if(m.rund==0){Belt(m,y,h,o,c);return;}Do(5,()=>{double r=m.rr+o;for(int x=m.x0-o;x<m.x1+o;x++)for(int z=m.z0-o;z<m.z1+o;z++){double d=m.Weit(x,z);if(d>r||d<=m.rr-1)continue;int ix=(int)Floor(m.mx+(x+0.5-m.mx)*(m.rr-1.5)/d),iz=(int)Floor(m.mz+(z+0.5-m.mz)*(m.rr-1.5)/d);for(int yy=y-h;yy<y;yy++){byte b=g.Get(x,yy,z);if(b==0&&d>m.rr&&g.Get(ix,yy,iz)!=0||b==m.wall&&o==0)g.Set(x,yy,z,c);}}});}
  void Rpass(Mass p,Mass q)
  {
   if(!p.hollow||!q.hollow||p.use=="-"||q.use=="-"||p.use==""||q.use==""||p.aufs||q.aufs)return;bool dreh=p.rund==0;var(t,m)=dreh?(q,p):(p,q);for(int i=0;i<t.N;i++)for(int j=0;j<m.N;j++)
    {
     if(Abs(t.ys[i]-m.ys[j])>V(8,4,2,1))continue;int y=Max(t.ys[i],m.ys[j]),hw=B(0.55),hh=Min(B(2.25),Min(t.ys[i+1],m.ys[j+1])-Slab-y-2),rr=(int)t.rr;for(int s=0;s<4;s++)
     {
      var w=g.At((int)Floor(t.mx),0,(int)Floor(t.mz),s);bool Im(int x,int d){w.Where(x,-d,out int wx,out int wz);return m.In(wx-shift,wz);}int d1=rr-t.th;while(d1<rr+B(1.4)&&!(Im(0,d1)&&Im(-hw,d1)&&Im(hw-1,d1)))d1++;int e1=Max(d1,rr);if(d1>=rr+B(1.4)||!Im(0,e1+B(0.6))||w.Get(0,y+B(1),-e1-B(0.5))!=0||w.Get(0,y-1,-e1-B(0.5))==0)continue;int d0=rr-t.th-2;
      for(int d=d0;d<=e1;d++)for(int x=-hw-2;x<hw+2;x++){bool rand=x<-hw||x>=hw;for(int yy=y-1;yy<y+hh+2;yy++){bool zu=rand||yy<y||yy>=y+hh;if(!zu)w.Set(x,yy,-d,0);else if(w.Get(x,yy,-d)==0&&!Im(x,d)&&(d>rr-t.th||yy<y))w.Set(x,yy,-d,yy<y?Fl:t.wall);}}
      foreach(int d in new[]{d0-B(0.5),(d0+e1)/2,e1+B(0.7)}){w.Where(0,-d,out int wx,out int wz);ways.Add((wx,wz,y));}tueren.Add(dreh?(p,j,q,i):(p,i,q,j));break;
     }
    }
  }
  Mass Haenge(double x,double z,double r,int y,string st,byte wall=0,int sk=-1,int sides=0,double fuss=1.4)
  {
   var m=Rd(x,z,r,y,st,wall,sk,"-",sides,true);Do(6,()=>{foreach(var o in all)if(o!=m&&o.hollow&&o.rund==0){double dx=(o.x0+o.x1)/2.0-m.mx,dz=(o.z0+o.z1)/2.0-m.mz,l=Sqrt(dx*dx+dz*dz);foreach(double q in new[]{0.2,0.9}){int px=(int)(m.mx+dx/l*(m.rr+(q-0.5)*U)),pz=(int)(m.mz+dz/l*(m.rr+(q-0.5)*U));if(o.In(px,pz))foreach(int yy in o.ys)if(Array.Exists(m.ys,v=>Abs(v-yy)<4))ways.Add((px+shift,pz,yy));}}});if(y>B(2.2))Do(5,()=>{int h=B(fuss);for(int i=0;i<h;i++){double q=Max(0.8,m.rr*Pow((i+1.0)/h,0.62));bool ring=i%V(8,4,3,9)<V(2,1,1,1);if(ring)q+=V(1,1,0,0);int f=(int)q+2,yy=y-h+i;for(int a=-f;a<f;a++)for(int b=-f;b<f;b++){int px=(int)Floor(m.mx)+a,pz=(int)Floor(m.mz)+b;if(Off(px+0.5-m.mx,pz+0.5-m.mz,sides)>q||g.Get(px,yy,pz)!=0||all.Exists(o=>o!=m&&o.hollow&&o.Ist(px,pz)&&yy>=o.low&&yy<o.Y1))continue;g.Set(px,yy,pz,ring?T:m.wall);}}int kx2=(int)Floor(m.mx),kz2=(int)Floor(m.mz),kn=V(4,2,0,0);if(g.Get(kx2,y-h-1,kz2)==0)Drum(g,m.mx,m.mz,y-h-kn,y-h,Vd(3,1.6,0.8,0.8),0,0,T);});return m;
  }
  static string Hoeher(string st,double plus){int i=st.LastIndexOf(' ')+1;return st.Substring(0,i)+(Num(st.Substring(i))+plus).ToString("0.0#",System.Globalization.CultureInfo.InvariantCulture);}
  // ---- steep roofs: fields of heights that hollow towards the eaves; ridges may sag, hats may bend; round towers ----
  const int None=int.MinValue;
  sealed class Yane{public Mass m,an;public int ax,az,bx,bz,kd,zu,gi,vo,ov,oe,y,no,grp,th,art,vorn,run=1,lace;public bool lx;public double half,pitch,bend,sag;public byte c,c2,c3;}
  readonly List<Yane>yane=new List<Yane>();
  int artK,laceK,kronK,dornK,sagK,bendK=100;byte E,R3;
  static void Lage(Yane r,int x,int z,out int du,out int dv){const int far=99999;int dx=Min((r.zu&2)!=0?far:x-r.ax,(r.zu&8)!=0?far:r.bx-1-x),dz=Min((r.zu&1)!=0?far:z-r.az,(r.zu&4)!=0?far:r.bz-1-z);(du,dv)=r.lx?(dx,dz):(dz,dx);}
  static double Steig(Yane r,double e){if(r.kd==6){double q=Min(1,e/r.gi);return r.pitch*(r.bend*q*q+(1-r.bend)*q)+Max(0,Min(e,r.half)-r.gi)*0.07;}return r.pitch*e*(1-r.bend+r.bend*e/Max(1,r.half));}
  int Dh(Yane r,int x,int z)
  {
   if(x<r.ax||z<r.az||x>=r.bx||z>=r.bz)return None;var o=r.an;if(o!=null&&x>=o.x0&&x<o.x1&&z>=o.z0&&z<o.z1)return None;Lage(r,x,z,out int du,out int dv);double e=r.kd==0||r.kd==3?dv:r.kd==1?Min(dv,r.half*0.6+du*0.85):Min(du,dv);if(r.run>1)e=(int)(e/r.run)*r.run+(r.run-1)*0.5;e=Min(e,r.half);double s=Steig(r,e)-Steig(r,r.ov);
   if(r.sag>0&&e>r.ov){double t=((r.lx?x-r.ax:z-r.az)+0.5)/(r.lx?r.bx-r.ax:r.bz-r.az);s-=r.sag*U*(e-r.ov)/Max(1,r.half-r.ov)*(2.2*t*(1-t)+0.75*(Wave(x/(2.1*U),z/(2.1*U),61)-0.3));}return r.y+r.th+(int)Round(s);
  }
  static bool Unten(Yane r,int x,int z){if(x<r.ax||z<r.az||x>=r.bx||z>=r.bz)return false;Lage(r,x,z,out int du,out int dv);return dv>=r.ov&&du>=(r.m==null?r.vo:r.oe);}
  bool Weg(Yane r,int x,int z,int t)
  {
   foreach(var q in yane){if(q==r)continue;if(q.grp==r.grp){if(r.kd!=5&&!Unten(q,x,z))continue;int o=Dh(q,x,z);if(o!=None&&(o>t||o==t&&q.no<r.no))return true;}else if(q.m!=null&&q.m!=r.m&&q.kd!=5&&t>q.y&&Unten(q,x,z)&&t<Dh(q,x,z))return true;}
   foreach(var o in all)if(o!=r.m&&o.hollow&&t-1>o.low&&t-1<o.Y1&&o.Ist(x,z))return true;return false;
  }
  int Dicke(int art)=>art==7?V(2,1,1,1):art==2?V(13,7,3,2):art==5?V(4,3,1,1):V(6,3,2,1);
  Yane Dach1(Mass m,char kd,double pitch=1.5,double over=0.7,double ends=-1,int into=0,int axis=0,double hohl=0.36)
  {
   if(roofK>0&&"kjym".IndexOf(kd)>=0&&(into==0||roofK==1)){bool was=kd=='m';kd="kjym"[roofK-1];if(kd=='m'&&!was)pitch=2.7;else if(was&&kd!='m')pitch=1.2;}bool near=into==1||into==-1||into==2||into==-2,lx=axis>0?axis==1:into==2||into==-2||into==4||into==-4||into==0&&m.x1-m.x0>=m.z1-m.z0;int art=artK,ov=Max(1,(int)Round(B(over)*eaveK/100.0)),oe=kd=='y'||kd=='h'||kd=='m'?ov:ends<0?Max(1,ov*3/4):Max(Q<2?1:0,(int)Round(B(ends)*eaveK/100.0));if(Q>1)ov=Min(ov,V(0,0,5,3));
   var r=new Yane{m=m,kd=kd=='k'?0:kd=='j'?1:kd=='m'?6:"fbrl".IndexOf(kd)>=0?3:2,lx=lx,ov=ov,oe=oe,y=m.Y1,no=yane.Count,th=Dicke(art),art=art,pitch=kd=='m'?B(pitch)*pitchK/100.0:pitch*pitchK/100.0,bend=Clamp((art==2?hohl*0.3:hohl)*bendK/100,0,0.72),sag="kj".IndexOf(kd)>=0?sagK/100.0:0,run=art==2||art==5||art==4?1:V(3,2,1,1),lace=laceK,c=R,c2=R2,c3=R3};
   int ex=lx?oe:ov,ez=lx?ov:oe;r.ax=m.x0-ex;r.bx=m.x1+ex;r.az=m.z0-ez;r.bz=m.z1+ez;if(r.kd==3){r.lx=kd=='f'||kd=='b';ex=r.lx?oe:ov;ez=r.lx?ov:oe;r.ax=m.x0-ex;r.bx=m.x1+ex;r.az=m.z0-ez;r.bz=m.z1+ez;r.zu=kd=='f'?4:kd=='b'?1:kd=='r'?8:2;if(kd=='f')r.bz=m.z1;else if(kd=='b')r.az=m.z0;else if(kd=='r')r.bx=m.x1;else r.ax=m.x0;r.half=r.lx?r.bz-r.az:r.bx-r.ax;r.bend*=0.5;}
   else
   {
    int side=into switch{1=>4,3=>4,-1=>1,-3=>1,2=>8,4=>8,-2=>2,-4=>2,_=>0};r.zu=side;Mass p=null;if(near){int w=0;foreach(var o in all)if(o!=m&&o.hollow&&o.rund==0){bool touch=into==1?Abs(o.z0-m.z1)<3:into==-1?Abs(o.z1-m.z0)<3:into==2?Abs(o.x0-m.x1)<3:Abs(o.x1-m.x0)<3;int q=lx?Min(o.z1,m.z1)-Max(o.z0,m.z0):Min(o.x1,m.x1)-Max(o.x0,m.x0);if(touch&&q>w&&o.Y1>m.Y1-B(1.4)){w=q;p=o;}}if(p!=null&&Abs(p.Y1-m.Y1)>B(1.4))p=null;}
    if(side==4)r.bz=p!=null?(p.z0+p.z1)/2:m.z1;else if(side==1)r.az=p!=null?(p.z0+p.z1)/2:m.z0;else if(side==8)r.bx=p!=null?(p.x0+p.x1)/2:m.x1;else if(side==2)r.ax=p!=null?(p.x0+p.x1)/2:m.x0;r.half=(lx?r.bz-r.az:r.bx-r.ax)/2.0;if(r.kd==2||r.kd==6)r.half=Min(r.bx-r.ax,r.bz-r.az)/2.0;
   }
   if(r.kd==6){r.gi=Max(V(4,2,1,1),ov+(int)(B(0.75)*Min(1,r.half/B(3))));r.bend=Clamp(0.5*bendK/100.0,0,0.9);r.run=V(3,2,1,1);}m.roof=(x,z)=>Dh(r,x,z);m.flat=false;m.ridgeX=r.lx;most=Max(most,m.Y1+r.th+(int)Steig(r,r.half)+B(3));Reihe(r);return r;
  }
  void Reihe(Yane r){r.grp=-1;foreach(var q in yane)if(Abs(q.y-r.y)<=V(3,2,1,1)&&(q.kd==5)==(r.kd==5))r.grp=q.grp;if(r.grp<0)r.grp=yane.Count;if(yane.Count==0)Do(2,Decken);r.no=yane.Count;yane.Add(r);}
  Yane Zwerch(Yane p,int s,double at,double wide,double pitch=1.6,double out0=0,double vor=0.5,double up=0)
  {
   int c=X(at),hw=Max(2,B(wide/2)),vo=Max(1,B(vor)),o=B(out0)+vo;var m=p.m;bool z=s%2==0;int front=s==0?m.z0-o:s==2?m.z1+o:s==1?m.x0-o:m.x1+o,mid=z?(p.az+p.bz)/2:(p.ax+p.bx)/2;int wallAt=s==0?m.z0:s==2?m.z1-1:s==1?m.x0:m.x1-1,low=Dh(p,z?c:wallAt,z?wallAt:c);if(low==None)low=m.Y1+p.th;if(p.kd==6)low+=(int)(p.pitch*0.16);low+=B(up);
   var r=new Yane{m=null,kd=0,lx=!z,art=p.art,th=Max(1,p.th*3/4),pitch=pitch*pitchK/100.0,bend=Min(0.3,p.bend),half=hw,run=p.run,lace=p.lace,c=p.c,c2=p.c2,c3=p.c3,vorn=s+1,no=yane.Count,grp=p.grp};r.y=low-r.th-V(2,1,1,0);r.vo=vo;r.ov=V(4,2,1,1);r.oe=vo;r.ax=z?c-hw:Min(front,mid);r.bx=z?c+hw:Max(front,mid);r.az=z?Min(front,mid):c-hw;r.bz=z?Max(front,mid):c+hw;r.zu=s==0?4:s==2?1:s==1?8:2;most=Max(most,r.y+(int)Steig(r,r.half)+B(3));yane.Add(r);return r;
  }
  byte Schindel(int art,int u,int e,byte c,byte c2,byte c3)
  {
   u+=4096;switch(art)
   {
    case 0:{int h=V(6,4,2,2),w=V(6,3,2,2),row=e/h,k=e%h;if(Q>1)return(row&1)==0?c:c2;if(k==0)return c3;return Hash01((u+(row&1)*w/2)/w,row,5)<0.2?c2:c;}
    case 1:{int h=V(6,4,2,2),w=V(8,4,2,2),row=e/h,k=e%h,q=(u+(row&1)*w/2)%w;if(Q>1)return(row+q)%2==0?c:c2;int m=Min(q,w-1-q);if(k==0&&m<V(2,1,0,0)||Q==0&&k==1&&m<1)return c3;return row%7==3||row%7==4&&Q==0?c2:Hash01((u+(row&1)*w/2)/w,row,5)<0.1?c2:c;}
    case 2:{double h=Hash01(u/V(5,3,2,2),e/V(9,5,2,2)+u%2,5);return h<0.2?c2:h>0.86?c3:c;}
    case 3:{int h=V(6,4,2,2),row=e/h,k=e%h,w=V(5,3,2,2);double q=Hash01((u+row*7)/w,row,5);if(Q<2&&(k==0||(u+row*7)%w==0&&q>0.6))return c3;return q<0.24?c2:q>0.93?c3:c;}
    case 4:{int p=V(7,4,2,2);return u%p==0&&Q<2?c3:Hash01(u/p,3,5)<0.3?c2:c;}
    case 5:{int p=V(10,5,3,3);return u%p==0?c2:c;}
    case 7:return u%V(12,6,4,3)==0||Q<2&&e%V(24,12,9,9)==0?M:c;
    default:{int p=V(14,7,4,3),i=u/p,j=e/p;double du=u%p-p/2.0+0.5,dv=e%p-p/2.0+0.5;if((i+j)%2==0&&du*du+dv*dv<Sq(Vd(3.4,1.8,0.8,0.8)))return Bonbon(i*5+j*3);return c;}
   }
  }
  byte Bonbon(int i)=>Ma(new[]{"PaintRed","PaintGreen","PaintYellow","PaintPink","PaintBlue","PaintOrange"}[(i%6+6)%6]);
  void Decken()
  {
   int tl=V(3,2,1,1);foreach(var r in yane)
   {
    int nx=r.bx-r.ax,nz=r.bz-r.az;var h=new int[nx+2,nz+2];for(int i=0;i<nx+2;i++)for(int j=0;j<nz+2;j++)h[i,j]=Dh(r,r.ax+i-1,r.az+j-1);bool gab=r.kd==0||r.kd==1;
    for(int i=1;i<=nx;i++)for(int j=1;j<=nz;j++)
     {
      int t=h[i,j];if(t==None)continue;int x=r.ax+i-1,z=r.az+j-1,near=t;if(Weg(r,x,z,t))continue;void N(int v){if(v!=None)near=Min(near,v);}N(h[i-1,j]);N(h[i+1,j]);N(h[i,j-1]);N(h[i,j+1]);Lage(r,x,z,out int du,out int dv);int lo=Min(t-r.th,near-1),cut=Max(lo,Min(t-tl,near-1));bool over=dv<r.ov||du<r.oe,fall=!gab&&r.kd!=3&&du<dv;int e=fall?du:dv,a=Abs(r.lx!=fall?2*x+1-r.ax-r.bx:2*z+1-r.az-r.bz)/2;
      byte c=Schindel(r.art,a,r.kd==6?e<r.gi?(int)(e*2.4):e:(int)(e*Max(1,r.pitch*0.7)),r.c,r.c2,r.c3);if(r.kd==6&&e>=r.gi)c=e==r.gi?T:r.c2;if(r.kd>1&&r.kd<7&&r.kd!=3&&Q<2&&Abs(du-dv)<V(2,1,0,0))c=r.c2;if(r.art==2){for(int y=lo;y<t;y++)g.Set(x,y,z,(y-t+900)/V(3,2,1,1)%2==0&&(du==0||dv==0)?r.c3:r.c);g.Set(x,t-1,z,c);continue;}
      if(r.art==7){g.Box(x,lo,z,x+1,t,z+1,c);continue;}int up=r.art==5&&Q<2&&(a+4096)%V(10,5,3,3)==0?V(2,1,0,0):r.art==3&&Q==0&&Hash01((a+e/6*7)/5,e/6,8)<0.3?1:r.art==6&&c!=r.c?V(2,1,0,0):0;g.Box(x,lo,z,x+1,cut,z+1,over?E:W2);g.Box(x,cut,z,x+1,t+up,z+1,c);if(r.kd==6&&e==r.gi)g.Box(x,t,z,x+1,t+V(3,2,1,1),z+1,T);
      if(Q<2&&over&&r.kd!=6&&!gab){int ra=V(12,6,0,0);if(e>=V(3,2,0,0)&&e<r.ov&&a%ra<V(4,2,0,0))g.Box(x,lo-V(4,2,0,0),z,x+1,lo,z+1,E);}
     }
    if(gab)for(int s=0;s<2;s++)if((r.zu&(r.lx?s==0?2:8:s==0?1:4))==0&&r.oe>0)Ortgang(r,s);
   }
   foreach(var r in yane)if(r.m!=null&&r.kd!=5){var m=r.m;for(int x=m.x0;x<m.x1;x++)for(int z=m.z0;z<m.z1;z++){if(m.In(x,z))continue;int h=Dh(r,x,z);if(h==None)continue;for(int y=m.Y1;y<h-r.th;y++)if(g.Get(x,y,z)==0&&!Inside(m,x,z,y))g.Set(x,y,z,m.wall);}}
   if(Q<2)foreach(var r in yane)if(r.m!=null&&r.m.hollow&&r.kd!=5&&r.kd!=3&&(r.m.Auf||r.m.hole!=null))Offen(r.m);foreach(var r in yane){if(r.kd<3)Grat(r);if(r.kd==6)Krone6(r);if(r.m==null)Front(r);}
  }
  Pen Quer(Yane r,int s){int cx=(r.ax+r.bx)/2,cz=(r.az+r.bz)/2;return r.lx?s==0?g.At(r.ax,0,cz,0):g.At(r.bx,0,cz,2):s==0?g.At(cx,0,r.az,3):g.At(cx,0,r.bz,1);}
  static bool Spitzen(int art,double a,double k,double p,double d)
  {
   a+=4000*p;double u=a-Floor(a/p)*p-p/2,r=p/2;switch(art)
   {
    case 1:return u*u+k*k*Sq(r/d)<=r*r&&u*u+Sq(k-d*0.42)>Sq(p*0.17);
    case 2:return k<=d*(1-Abs(u)/r)||Abs(u)<1.1&&k<d*1.25;
    case 3:{double q1=Sqrt(u*u+Sq(k-d*0.55)),q2=Sqrt(Sq(Abs(u)-r*0.52)+Sq(k-d*0.2));return k<1||Abs(q1-r*0.42)<0.75||Abs(q2-r*0.42)<0.75&&q1>r*0.42;}
    case 4:return k<=d*(0.25+Hash01((int)Floor(a/2.2),7,3));
    default:return k<=d*(0.35+0.35*Sin(a*2*PI/p))||Abs(k-d*(0.75+0.2*Sin(a*2*PI/p+1.2)))<0.8;
   }
  }
  void Ortgang(Yane r,int s)
  {
   var p=Quer(r,s);int n=r.lx?r.bz-r.az:r.bx-r.ax,bt=Min(r.oe,V(3,2,1,1)),hf=(n+1)/2,end=r.kd==1?(int)(r.half*0.6):hf;bool odd=(n&1)==1;double bw=V(7,4,1,1),ld=V(8,5,0,0),sag0=0;double S0(double e)=>r.y+r.th+Steig(r,Min(e,r.half))-Steig(r,r.ov);int top=None;bool Da(int i,int y){p.Where(0,i-n/2,out int wx,out int wz);return!Weg(r,wx-shift,wz,y);}
   foreach(int f in new[]{0,1})
   {
    double arc=0;for(int k=0;k<end;k++)
    {
     int i=f==0?k:n-1-k;if(odd&&k==hf-1&&f==1)continue;double sl=r.pitch*(1-r.bend+2*r.bend*k/Max(1,r.half)),co=1/Sqrt(1+sl*sl),sn=sl*co;arc+=1/co;int ys=(int)Round(S0(k+0.5)),yt=Max(ys,0);p.Where(0,i-n/2,out int wx,out int wz);int real=Dh(r,wx-shift,wz);if(real==None||!Da(i,real))continue;sag0=Min(sag0,real-ys);ys=Min(ys,real);int y0=ys-Max(1,(int)Round(bw/co));if(y0<r.y-B(1.2))y0=Max(y0,r.y-B(1.2));p.Box(0,y0,i-n/2,bt,Max(y0+1,Min(real,ys)),i-n/2+1,T);top=Max(top,ys);
     if(r.lace==0||Q>2)continue;if(Q==2){if(k%2==1&&r.half>6)p.Set(0,y0-1,i-n/2,T);continue;}int far=(int)Ceiling(ld*1.3/co);for(int d=1;d<=far;d++){double kq=d*co,aq=arc-d*sn;if(kq>ld*1.3)break;if(Spitzen(r.lace,aq,kq,V(12,7,1,1),ld))p.Box(0,y0-d,i-n/2,V(2,1,1,1),y0-d+1,i-n/2+1,T);}
    }
   }
   if(top==None||r.kd==1||Q>2)return;int w2=V(3,2,1,1),w0=odd?w2|1:Max(2,w2&~1),h0=V(15,8,2,1),yb=top-(int)(bw*Sqrt(1+Sq(r.pitch*(1+r.bend))))-h0;if(r.half>B(1.4)){p.Box(0,yb,-(w0/2),bt,top,w0-w0/2,T);if(Q<2){int q=V(3,2,0,0);p.Box(0,yb+V(2,1,0,0),-(w0/2)-V(1,1,0,0),bt,yb+q+V(3,1,0,0),w0-w0/2+V(1,1,0,0),T);}}
   if(r.lace==0||r.half<B(2.2)||Q>1)return;{int yq=r.y+r.th+(int)(Steig(r,r.half*0.62)-Steig(r,r.ov)),hh=V(4,2,1,1),k0=(int)(r.half*0.62);for(int i=k0;i<n-k0;i++){int y1=yq-(int)(bw*0.8);p.Box(0,y1,i-n/2,bt,y1+hh,i-n/2+1,T);double u=Abs(i+0.5-n/2.0)/(n/2.0-k0);int ar=(int)Round((1-Sqrt(Max(0,1-u*u)))*B(0.9));if(ar<B(0.88)){p.Box(0,y1-ar-hh,i-n/2,bt-1,y1-ar,i-n/2+1,T);if(u>0.9)p.Box(0,y1-ar,i-n/2,bt-1,y1,i-n/2+1,T);}}p.Box(0,yq-(int)bw,-(w0/2),bt,top,w0-w0/2,T);}
  }
  void Front(Yane r)
  {
   int s=r.lx?(r.zu&2)!=0?1:0:(r.zu&1)!=0?1:0;var p=Quer(r,s);int n=r.lx?r.bz-r.az:r.bx-r.ax,vo=r.vo,th=V(4,3,1,1),y1=None;for(int i=0;i<n;i++)for(int d=0;d<th;d++)
    {
     int zz=i-n/2;p.Where(vo+d,zz,out int wx,out int wz);wx-=shift;int t=Dh(r,wx,wz);if(t==None||Weg(r,wx,wz,t))continue;int lo=None;foreach(var q in yane)if(q!=r&&q.grp==r.grp&&q.m!=null)lo=Max(lo,Dh(q,wx,wz));if(lo==None){lo=r.y;while(lo>1&&g.Get(wx,lo-1,wz)==0&&lo>r.y-B(3))lo--;}if(Dh(r,wx,wz)-r.th<=lo)continue;for(int y=lo-V(3,2,1,1);y<t-r.th;y++)p.Set(vo+d,y,zz,S);y1=Max(y1,t);
    }
   if(y1==None)return;int room=y1-r.th-r.y,wn=Min(B(1),n*45/100),hh=Min(B(2.1),room*62/100);if(hh<V(7,4,2,2)||wn<V(5,3,1,1))return;if(((n^wn)&1)==1)wn++;var w=p.At(vo,0,0,1);int cx2=(n&1)==1?-1:0,yw=r.y+Max(V(8,4,1,1),room*16/100);Do(4,()=>GabFen(w,cx2,wn,yw,hh,th));
  }
  void Grat(Yane r)
  {
   int n=r.lx?r.bx-r.ax:r.bz-r.az,wv=r.lx?r.bz-r.az:r.bx-r.ax;var p=Quer(r,0);bool shut0=(r.zu&(r.lx?2:1))!=0,shut1=(r.zu&(r.lx?8:4))!=0;int from=r.kd==2?(int)r.half:r.kd==1?(int)(r.half*0.4/0.85):0,a0=shut0?0:from,a1=shut1?n:n-from,wd=(wv&1)==1?V(5,3,1,1):V(4,2,2,2),zz=-(wd/2);
   int Yr(int u){int h=None;for(int d=-1;d<1;d++){p.Where(u,d,out int x,out int z);int q=Dh(r,x-shift,z);if(q!=None&&!Weg(r,x-shift,z,q))h=Max(h,q);}return h;}
   if(r.kd==2&&a1-a0<V(8,4,3,3)){int u=n/2,h=Yr(Clamp(u,0,n-1));if(h==None)return;p.Where(u,0,out int x,out int z);x-=shift;bool ox=(r.bx-r.ax&1)==1,oz=(r.bz-r.az&1)==1;int cx=(r.ax+r.bx)/2,cz=(r.az+r.bz)/2;Dorn(2*cx+(ox?1:0),2*cz+(oz?1:0),h,r.half>B(1.8)?1.25:0.9);return;}
   int b0=-1,b1=-1;for(int u=a0;u<a1;u++){int h=Yr(u);if(h==None)continue;if(b0<0)b0=u;b1=u+1;if(r.art==2){int hw=V(9,5,2,1),hh=V(5,3,1,1);for(int d=-hw;d<hw;d++){int q=(int)(hh*Sqrt(1-Sq((Abs(d)+(d<0?0:1))/(hw+1.0))*0.8)),yy=h-(int)Round(r.pitch*Abs(d+0.5));p.Box(u,yy-2,d,u+1,yy+q,d+1,u%V(16,8,4,3)<V(3,2,1,1)?r.c3:r.c2);}continue;}p.Box(u,h-V(3,2,1,1),zz,u+1,h+V(2,1,1,0),zz+wd,r.art==6?L:r.c2);if(r.art==6&&Q<3&&(u-a0)%V(14,7,4,3)==V(7,3,2,1))p.Box(u-V(3,1,0,0),h,zz,u+V(3,2,1,1),h+V(7,4,2,1),zz+wd,Bonbon(u/V(14,7,4,3)));int y1=h+V(2,1,1,0);if(r.m!=null||r.half>B(2))Kamm(p,u,y1,wv);}
   if(b0<0||r.art==6)return;double big=r.m==null?0.6:r.half>B(2.6)?1.1:0.8;foreach(int e in new[]{0,1}){if(e==0?shut0||b0!=a0:shut1||b1!=a1)continue;int u=e==0?b0+V(2,1,0,0):b1-V(2,1,0,0),h=Yr(Clamp(u,b0,b1-1));if(h==None)continue;p.Where(u,0,out int x,out int z);x-=shift;if(r.lx)Dorn(2*x+(e==0&&Q>1?1:0)-(e==1&&Q>1?0:0),2*z+((wv&1)==1?1:0),h,big);else Dorn(2*x+((wv&1)==1?1:0),2*z+(Q>1?1:0),h,big);}
  }
  void Kamm(Pen p,int u,int y,int wv)
  {
   if(kronK==0||Q>2)return;bool odd=(wv&1)==1;int z0=odd?0:Q==0?-1:0,z1=1;switch(kronK){case 1:{if(Q==2){if(u%2==0)p.Set(u,y,z0,M);return;}int per=V(12,6,2,2),k=(u+1200)%per,c=per/2,a=Abs(k-c);int h=V(12,6,1,1);p.Box(u,y,z0,u+1,y+1,z1,M);if(Q==1){if(a==0)p.Box(u,y,z0,u+1,y+h,z1,M);else if(a==2)p.Box(u,y,z0,u+1,y+3,z1,M);else p.Box(u,y+3,z0,u+1,y+4,z1,M);return;}if(a==0)p.Box(u,y,z0,u+1,y+h,z1,M);else if(a==1){p.Box(u,y+h-4,z0,u+1,y+h-2,z1,M);p.Box(u,y+6,z0,u+1,y+7,z1,M);}else if(a<5)p.Box(u,y+6-(a-1),z0,u+1,y+8-(a-1),z1,M);else p.Box(u,y,z0,u+1,y+4,z1,M);return;}
    case 2:{int per=V(14,7,4,3),k=(u+1400)%per;if(k<V(4,2,1,1))p.Box(u,y,z0,u+1,y+V(6,3,1,1)-(k==0?V(3,1,0,0):0),z1,T);return;}default:{int per=V(8,4,2,2),a=Abs((u+800)%per-per/2);p.Box(u,y,z0,u+1,y+Max(0,V(5,3,1,1)-a),z1,R2);return;}}
  }
  void Krone6(Yane r){int e=r.gi+V(2,1,1,0),ax=(r.zu&2)!=0?r.ax:r.ax+e,bx=(r.zu&8)!=0?r.bx:r.bx-e,az=(r.zu&1)!=0?r.az:r.az+e,bz=(r.zu&4)!=0?r.bz:r.bz-e;if(bx-ax<B(1)||bz-az<B(1)||Q>2||kronK==0)return;int y=r.y+r.th+(int)Round(Steig(r,r.gi)-Steig(r,r.ov));for(int s=0;s<4;s++){if((r.zu&new[]{1,2,4,8}[s])!=0)continue;var w=Face(g,ax,az,bx,bz,s);int n=s%2==0?bx-ax:bz-az;for(int x=0;x<n;x++){w.Where(x,0,out int wx,out int wz);wx-=shift;if(Weg(r,wx,wz,y+1))continue;int yy=y;while(yy<y+B(1)&&w.Get(x,yy,0)!=0)yy++;while(yy>y-B(1)&&w.Get(x,yy-1,0)==0)yy--;Kamm(w.At(0,0,0),x,yy,1);}if(Q<2&&r.half>B(1.6))foreach(int x in new[]{0,n-V(2,1,1,1)}){int yy=y;while(yy<y+B(1)&&w.Get(x,yy,0)!=0)yy++;w.Box(x,yy,0,x+V(2,1,1,1),yy+V(18,9,2,1),V(2,1,1,1),M);}}}
  void Dorn(int cx2,int cz2,int y,double big)
  {
   if(dornK==0)return;int h=Max(1,(int)Round(V(30,15,6,3)*big));void Bar(int w,int ya,int yb,byte c){int wx=((w^cx2)&1)==1?w+(Q>1&&w==1?0:1):w,wz=((w^cz2)&1)==1?w+(Q>1&&w==1?0:1):w;int x0=(cx2-wx)>>1,z0=(cz2-wz)>>1;g.Box(x0,ya,z0,x0+wx,Max(ya+1,yb),z0+wz,c);}void Ball(int yc,double q){int f=(int)q+1;for(int a=-f;a<=f;a++)for(int b=-f;b<=f;b++)for(int c=-f;c<=f;c++){int x=(cx2>>1)+a,z=(cz2>>1)+c;if(Sq(x+0.5-cx2/2.0)+Sq(b)+Sq(z+0.5-cz2/2.0)<=q*q+0.2)g.Set(x,yc+b,z,M);}}
   byte st=M;if(Q>1){Bar(2,y-1,y+Max(1,h/3),R2==0?M:M);Bar(1,y,y+h,st);if(dornK==6&&Q==2&&big>0.7)Rabe(cx2>>1,y+h,cz2>>1,0);return;}Bar(V(4,3,0,0),y-2,y+h/5,st);Bar(2,y,y+h*7/10,st);Bar(Q==0?(dornK==1?2:1):1,y,y+h,st);Ball(y+h/4+1,Vd(3.2,1.7,1,1)*Sqrt(big));int cx=cx2>>1,cz=cz2>>1,tt=V(2,1,1,1);
   switch(dornK)
   {
    case 1:Ball(y+h*6/10,Vd(2,1.1,1,1));break;case 2:Ball(y+h*8/10,Vd(4.2,2.2,1,1)*Sqrt(big));break;
    case 3:{double q=Vd(7,3.6,1,1)*Sqrt(big);int yc=y+h+(int)q-1;for(int a=-(int)q-1;a<=q;a++)for(int b=-(int)q-1;b<=q;b++){double u=a+0.5,v=b+0.5;if(u*u+v*v<=q*q&&Sq(u-q*0.42)+Sq(v-q*0.1)>Sq(q*0.78))g.Box(cx+a,yc+b,cz-tt/2,cx+a+1,yc+b+1,cz-tt/2+tt,M);}break;}
    case 4:{int q=Max(3,(int)(V(8,4,1,1)*Sqrt(big)));for(int a=-q;a<=q;a++)for(int b=-q;b<=q;b++){double rad=Sqrt(a*a+b*b),an=Atan2(a,b)/(2*PI/5),f=Abs(an-Round(an));if(rad<=q*(1-1.15*f)+0.3)g.Box(cx+a,y+h+q+b-1,cz-tt/2,cx+a+1,y+h+q+b,cz-tt/2+tt,M);}break;}
    case 5:{int q=V(5,3,1,1),yc=y+h;g.Box(cx-q-V(1,0,0,0),yc-V(4,2,0,0),cz-tt/2,cx+q+1,yc-V(1,1,0,0),cz-tt/2+tt,M);for(int a=-q;a<=q;a++)for(int b=0;b<=2*q+1;b++){double d=Sqrt(Sq(a)+Sq((b-q)*0.8));if(d<=q*0.85&&d>q*0.85-V(2,1,1,1)-0.2)g.Box(cx+a,yc+b,cz-tt/2,cx+a+1,yc+b+1,cz-tt/2+tt,M);}break;}
    case 6:if(big>0.7)Rabe(cx,y+h,cz,(cx2+cz2)/2);break;
   }
  }
  void Hut1(double mx,double mz,int y0,double r,double rw,int sides,int h,double hohl=0.5,double krumm=0,double dir=0.5,int art=-1,byte c=0,byte c2=0,byte c3=0,double spitze=1)
  {
   if(art<0)art=artK;if(c==0){c=R;c2=R2;c3=R3;}hohl=hohl<0?hohl:Clamp(hohl*bendK/100,0,0.85);most=Max(most,y0+h+B(3));Do(2,()=>
   {
    int run=art==2||art==5?1:V(3,2,1,1),sh=art==7?V(1,1,1,1):V(4,3,2,1);double tip=Vd(1.6,1,0.75,0.75),an=dir*PI/2,sx=Sin(an),sz=-Cos(an),px=mx,py=y0,pz=mz,lean=0;int n=h;double Rad(double u){u=Clamp(u,0,1);return Max(tip,r*((1-hohl)*(1-u)+hohl*Pow(1-u,2.8)));}double knick=krumm>0?0.5:2;var weg=new List<(double x,double y,double z,double r,int i)>();
    for(int i=0;i<n;i++)
    {
     double u=i/run*run/(double)n,q=Rad(u),q2=Rad(Min(1,(i/run+1)*run/(double)n));if(u>=knick){weg.Add((px,py,pz,q,i));lean=krumm*1.75*Pow((i/(double)n-knick)/(1-knick),1.25);px+=Sin(lean)*sx;pz+=Sin(lean)*sz;py+=Cos(lean);continue;}
     double hole=i<V(3,2,1,1)?Min(rw-sh,q2-sh):q2-sh-0.4;int f=(int)Ceiling(q)+1,yy=y0+i;for(int x=(int)Floor(mx)-f;x<=mx+f;x++)for(int z=(int)Floor(mz)-f;z<=mz+f;z++){double dx=x+0.5-mx,dz=z+0.5-mz,d=Off(dx,dz,sides);if(d>q||d<=hole)continue;int a=(int)Laengs1(dx,dz,q,sides);byte b=d>q-Max(1.5,q-q2+1)||i<1?Schindel(art,a,i,c,c2,c3):art==7?c:W2;if(i==0&&d<q-V(3,2,1,1))b=E;if(g.Get(x,yy,z)==0||i>0)g.Set(x,yy,z,b);}py=yy+1;
    }
    foreach(bool hohl1 in new[]{false,true})foreach(var q in weg){double rad=hohl1?q.r-sh:Max(q.r,0.9);if(rad<(hohl1?2:0))continue;int f=(int)Ceiling(rad)+1;for(int x=(int)Floor(q.x)-f;x<=q.x+f;x++)for(int y=(int)Floor(q.y)-f;y<=q.y+f;y++)for(int z=(int)Floor(q.z)-f;z<=q.z+f;z++){double dx=x+0.5-q.x,dy=y+0.5-q.y,dz=z+0.5-q.z,d=Sqrt(dx*dx+dy*dy+dz*dz);if(d>rad)continue;if(!hohl1&&y<y0+(int)(n*knick)-1)continue;if(hohl1){if(y>=y0+(int)(n*knick))g.Set(x,y,z,0);}else g.Set(x,y,z,Schindel(art,(int)((Atan2(dx,-dz)+PI)*q.r),q.i,c,c2,c3));}}
    if(spitze>0&&krumm<0.3)Dorn((int)Round(2*(krumm>0?px:mx)),(int)Round(2*(krumm>0?pz:mz)),(int)py,spitze);
   });
  }
  static double Laengs1(double dx,double dz,double r,int sides)=>sides==0?(Atan2(dx,-dz)+PI)*r:sides==4?Abs(dx)>Abs(dz)?dz:dx:Abs(dx)>Abs(dz)?dz*1.1+(dx>0?40:0):dx*1.1+80;
  // ---- pointed windows and doors, buttresses, pinnacles, battlements, lanterns, birds ----
  int gitter,spitzK=3;
  Win Spitz(int n,int hh,int hd,int no,int lights=0,bool holz=false)
  {
   double r=n/2.0,e=(n&1)==0?0.5:0;while(hd>1&&Rise(hd,r,e)>hh*0.66)hd=hd==4?3:hd==3||hd==6?5:1;int up=Rise(hd,r,e);byte fr=holz?F:T;var o=new Win{r=r,head=hd,h=Max(1,hh-up),back=V(holz?3:4,2,1,0),glass=1,G=Pane(no),B=F,M=fr,T=fr,T2=fr,S=fr,step=Q==0?holz?new[]{-1,-1}:new[]{2,0,-1}:Q==1?holz?new[]{-1}:new[]{1,-1}:Q==2&&n>3?new[]{0}:new int[0],sill=V(2,1,1,0),so=V(2,1,1,0),sw=V(2,1,0,0)};if(Q==3)return o;
   int li=lights>0?lights:n>=V(50,26,99,99)?4:n>=V(16,9,5,9)?2:1;if(Q==2){if(li>1&&n>4){o.lights=2;o.mull=1;o.Whole(gitter==2?3:hd==0?0:1);}return o;}bool two=li==1||li==2||li==4||li==8;
   switch(gitter){case 0:o.lights=li;o.mull=V(2,1,1,1);o.kind=li>1&&hd>1?two?1:2:0;o.rows=V(9,5,0,0);if(Q==1&&li>1)o.Whole(two&&hd>1?1:hd>1?2:0);break;case 1:o.kind=6;o.rows=V(7,5,0,0);o.frame=1;if(li>2){o.kind=0;o.lights=li;o.mull=V(2,1,1,1);var o2=o.Copy();o2.kind=6;o2.lights=1;o.inside=(u,y)=>{double lw=2*r/li,q=(u+r)/lw;return Round(q)>0.5&&Round(q)<li-0.5&&Abs(q-Round(q))*lw<o.mull/2+0.01?3:o2.In(u,y);};}break;case 2:o.cols=Max(2,li*2);o.rows=V(8,5,0,0);o.frame=1;break;case 3:{double cy=o.h*0.62;o.inside=(u,y)=>{double v=y+0.5-cy,d=Sqrt(u*u+v*v),a=Atan2(v,u)/(PI/4),f=Abs(a-Round(a))*d*PI/4,ring=V(7,4,1,1),sag=1+0.14*Cos((a-Round(a))*2*PI);return f<0.6||Abs(d*sag/ring-Round(d*sag/ring))*ring<0.52&&d>2?2:1;};break;}default:o.frame=1;break;}return o;
  }
  bool Wort(Pen w,Mass m,char k,int x0,int x1,int y,int h,int ya,int yb,int no,int lev)
  {
   int n=x1-x0,th=m.th,hh=yb-ya;switch(k)
   {
    case 'P':Put(w,x0+x1,ya,Spitz(n,hh,spitzK,no,0,holzig),th);return true;
    case 'l':{var o=Spitz(n,hh,spitzK==3?4:spitzK,no,1,holzig);Put(w,x0+x1,ya,o,th);return true;}
    case 't':{int one=Max(1,(n-2*V(5,3,1,1))/3),gap=(n-3*one)/2;for(int i=0;i<3;i++){int a0=i==0?x0:i==2?x1-one:x0+one+gap,wd=i==1?x1-one-gap-a0:one;Put(w,2*a0+wd,ya,Spitz(wd,i==1?hh:hh*82/100,4,no+i,1,holzig),th);}return true;}
    case 'R':{var o=Spitz(n,hh,0,no,0,true);Put(w,x0+x1,ya,o,th);if(shade==1)Laden(w,x0,x1,ya,yb);return true;}
    case 'T':{int c=Max(1,(int)Round(n/(0.75*U))),po=V(3,2,1,1);if(Q>1){Put(w,x0+x1,ya,Spitz(n,hh,0,no,2),th);return true;}for(int i=0;i<c;i++){int a0=x0+Edge(n+po,c,i),a1=x0+Edge(n+po,c,i+1)-po;var o=Spitz(a1-a0,hh,5,no+i,1);o.step=new int[0];o.sill=0;o.back=V(3,2,1,0);Put(w,a0+a1,ya,o,th);}int f=V(3,2,1,1);foreach(int x in new[]{x0-f,x1})w.Box(x,ya-f,-1,x+f,yb+f,1,T);w.Box(x0-f,ya-f,-V(2,1,0,0),x1+f,ya,1,T);w.Box(x0-f-2,yb+f,-V(3,2,0,0),x1+f+2,yb+2*f,1,T);foreach(int x in new[]{x0-f-2,x1+f})w.Box(x,yb-V(5,3,0,0),-V(3,2,0,0),x+2,yb+f,1,T);return true;}
    case 'y':{double r=Min(n,hh)/2.0;var o=new Win{r=r,head=9,h=(int)Ceiling(r),back=V(4,2,1,0),glass=1,G=Pane(no),B=F,M=T,T=T,S=T,step=Q==0?new[]{2,0,-1}:Q==1?new[]{0,-1}:Q==2?new[]{0}:new int[0]};if(Q<2)o.inside=Rose(r,r>B(1)?10:6,V(1,1,1,1)*0.9,o.h);else if(Q==2&&r>2.4){double cy=o.h;o.inside=(u,yy)=>{double v=yy+0.5-cy;return Abs(u)<0.6||Abs(v)<0.6?3:1;};}Put(w,x0+x1,(ya+yb)/2-o.h,o,th);return true;}
    case 'z':{double r=Min(n,hh)/2.0;int pat=gitter==3?3:(no+seed)%3;var o=new Win{r=r,head=9,h=(int)Ceiling(r),back=V(3,2,1,0),glass=1,G=Pane(no),B=F,M=holzig?F:T,T=holzig?F:T,S=T,step=Q==0?new[]{-1,-1}:Q==1?new[]{-1}:Q==2&&r>1.4?new[]{0}:new int[0]};if(Q<2){double cy=o.h;o.inside=(u,yy)=>{double v=yy+0.5-cy,d=Sqrt(u*u+v*v),a=Atan2(v,u);return pat==0?Abs(u)<V(1,1,1,1)*0.8||Abs(v)<0.8?2:1:pat==1?Abs(d-r*0.55)<0.6||d>r*0.55&&Abs(Sin(a*3))*d<1?2:1:pat==2?d<r*0.66&&Sq(u-r*0.3)+Sq(v-r*0.08)>Sq(r*0.52)?2:1:Abs(Sin(a*3))*d<1||Abs(d/4-Round(d/4))*4<0.55?2:1;};}Put(w,x0+x1,(ya+yb)/2-o.h,o,th);return true;}
    case 'I':{int gi=gitter;if(gitter!=1)gitter=0;int li=Max(2,(int)Round(n/(0.8*U)));var o=Spitz(n,hh,spitzK==4?3:spitzK,no,li,holzig);gitter=gi;o.sill=0;if(Q<2){o.kind=2;o.lights=li;o.mull=V(2,1,1,1)*(holzig?0.9:1);o.inside=null;o.rows=V(26,13,0,0);o.M=o.B=F;if(Q==1)o.Whole(li>8?3:2);}Put(w,x0+x1,ya,o,th);return true;}
    case 'H':{var o=Spitz(n,hh,1,no,1,true);if(Q<2){o.kind=0;o.cols=n>V(15,8,0,0)?2:1;o.rows=Max(4,(hh+1)/2);o.frame=1;o.inside=null;o.B=F;}o.T=o.S=T;Put(w,x0+x1,ya,o,th);if(Q<3&&w.Get(x0,yb+1,0)!=0){int f=V(3,2,1,1),z=V(4,2,1,1);if(Q<2){w.Box(x0-f-1,yb+f,-z,x1+f+1,yb+2*f,0,T);w.Box(x0-f-2,yb+2*f,-z-1,x1+f+2,yb+2*f+V(2,1,0,0),0,T);foreach(int x in new[]{x0-f,x1})w.Box(x,yb-V(6,3,0,0),-z+1,x+f,yb+f,0,T);int c=(x0+x1)/2,hw=n/3;for(int i=0;i<V(5,3,0,0);i++)w.Box(c-hw+i*hw/V(5,3,1,1),yb+2*f+V(2,1,0,0)+i,-z,x1+x0-c+hw-i*hw/V(5,3,1,1),yb+2*f+V(3,2,0,0)+i,0,T);}else w.Box(x0-1,yb,-1,x1+1,yb+1,0,T);}return true;}
    case 'k':{int dp=Max(1,th/3);var o=Spitz(n,hh,spitzK,no,1);o.inside=(u,yy)=>1;o.back=dp;o.glass=1;o.G=m.wall;o.sill=0;if(Q<2)o.step=Q==0?new[]{1,-1}:new[]{-1};else o.G=Like(m.wall);Put(w,x0+x1,ya,o,Min(th,dp+1));return true;}
    case 'j':case 'J':Spitztuer(w,x0,x1,ya,yb,th,k=='J',no);return true;
   }
   return false;
  }
  bool holzig;
  void Laden(Pen w,int x0,int x1,int y0,int y1){if(Q>2)return;int sw=Max(1,(x1-x0)*45/100),o=V(2,1,1,1),f=V(2,1,0,0);foreach(int s in new[]{0,1}){int a0=s==0?x0-f-sw:x1+f;if(w.Get(a0,y0,0)==0||w.Get(a0+sw-1,y0,0)==0||w.Get(a0,y0+1,-o)!=0||w.Get(a0+sw-1,y0+1,-o)!=0)continue;for(int x=0;x<sw;x++)for(int y=y0;y<y1;y++){double u=x+0.5-sw/2.0,v=y+0.5-y0-(y1-y0)*0.72,q=Vd(2.6,0,0,0);if(Q==0&&u*u+v*v<q*q&&Sq(u-1.2)+v*v>Sq(q*0.75))continue;bool bar=y-y0==(y1-y0)/5||y-y0==(y1-y0)*9/10;w.Box(a0+x,y,bar&&Q==0?-o-1:-o,a0+x+1,y+1,0,bar&&Q<2?W2:C);}}}
  void Spitztuer(Pen w,int x0,int x1,int y0,int y1,int th,bool zwei,int no)
  {
   int n=x1-x0;var o=Spitz(n,y1-y0,spitzK==4||spitzK==6?3:spitzK,no,1,holzig);o.sill=0;o.kind=0;if(!holzig)o.step=Q==0?new[]{3,1,-1}:Q==1?new[]{1,-1}:Q==2&&n>2?new[]{0}:new int[0];int top=o.Top,d=Min(th-1,V(3,2,1,0));double r=n/2.0;bool offen=doorsOpen&&Q<2;if(offen)o.inside=(u,y)=>0;else{o.inside=Leaves(r,top,zwei,0,Q);o.back=d;o.glass=V(2,1,1,1);o.doorPaint[4]=W2;o.doorPaint[5]=Q>1?W:W;o.doorPaint[6]=M;o.doorPaint[7]=Pane(no);}Put(w,x0+x1,y0,o,th);if(Q<2&&y0>1)w.Box(x0,y0-V(2,1,0,0),-V(2,1,0,0),x1,y0,th,P);Way(w,(x0+x1)/2,y0);if(!offen||!inside)return;
   int hw=zwei?n/2:n,t=V(2,1,1,1);foreach(int s in zwei?new[]{0,1}:new[]{no&1}){int xx=s==0?x0:x1-t;for(int i=0;i<hw;i++){double u=zwei?r-i-0.5:Abs(i+0.5-r);int hi=o.h+Rise(o.head,r,u);for(int y=0;y<hi-1;y++){byte b=Abs(y-hi/5)<1||Abs(y-o.h*9/10)<1?M:(i/V(3,2,1,1)&1)==0?W2:W;if(w.Get(xx,y0+y,d+1+i)==0)w.Box(xx,y0+y,d+1+i,xx+t,y0+y+1,d+2+i,b);}}}
  }
  void GabFen(Pen w,int cx2,int n,int y,int hh,int th){if(w.Get((cx2-n)/2,y+hh/2,0)==0)return;var o=Spitz(n,hh,holzig&&spitzK==0?0:spitzK==0?3:spitzK,y,0,holzig);o.back=Min(o.back,th-1);Put(w,cx2,y,o,th);if(Q<2)w.Box((cx2-n)/2,y,th,(cx2+n)/2,y+1,th+1,0);}
  void Gf(Mass m,int s,char k,double wide,double lo,double high,double aside=0)=>Do(4,()=>{if(m.roof==null)return;var w=Of(m,s);int n=m.Long(s),wn=Max(1,B(wide*Min(1.2,Max(0.8,kx)))),c=n/2+X(aside);if(((n^wn)&1)==1&&aside==0)wn++;int x0=aside==0?(n-wn)/2:c-wn/2,y0=m.Y1+B(lo),y1=y0+B(high);bool Da(int y)=>w.Get(x0-V(2,1,0,0),y,m.th-1)==m.wall&&w.Get(x0+wn+V(1,0,0,-1),y,m.th-1)==m.wall;int mid=w.Get(x0+wn/2,y1+V(5,3,1,0),m.th-1)==m.wall?y1:0;if(mid==0){while(y1>y0+V(6,3,2,1)&&w.Get(x0+wn/2,y1+V(5,3,1,0),m.th-1)!=m.wall)y1--;}int low=y0;while(low<y1&&Da(low))low++;if(low-y0<(y1-y0)*45/100){int cut=(y1-y0)*45/100;while(wn>V(5,3,1,1)&&!Da(y0+cut)){wn-=2;x0++;}if(!Da(y0+cut)||wn<1)return;}if(y1-y0<V(6,3,2,1))return;for(;wn>V(5,3,1,1)&&"yz".IndexOf(k)<0;wn-=2,x0++){var o=Spitz(wn,y1-y0,k=='R'?0:spitzK==4&&k=='I'?3:spitzK,5,1,holzig);bool ok=true;int e=V(2,1,0,0);for(int y=0;y<o.Top&&ok;y++){double u=o.r-0.5;while(u>1&&o.Ring(u,y)!=0)u--;ok=w.Get((int)Floor(x0+o.r-u)-e,y0+y,m.th-1)==m.wall&&w.Get((int)Floor(x0+o.r+u)+e,y0+y,m.th-1)==m.wall;}if(ok)break;}Wort(w,m,k,x0,x0+wn,y0,y1-y0,y0,y1,5,m.N);});
  // ---- stone ----
  void Strebe(Mass m,int s,int c,int wd,int dp,int y1,bool fiale,byte st)=>Do(5,()=>{var w=Of(m,s);int y0=m.low,h=y1-y0,x0=c-wd/2;if(h<2||w.Get(c,y0+h/3,-V(3,2,1,1))!=0||w.Get(c,y0+h/3,0)==0)return;if(Q>1){w.Box(x0,y0,-Max(1,dp),x0+wd,y0+h*6/10,0,st);w.Box(x0,y0+h*6/10,-Max(1,dp/2),x0+wd,y1,0,st);}else{double[]part={0.36,0.72,1},deep={1,0.68,0.4};int from=y0;for(int i=0;i<3;i++){int to=y0+(int)(h*part[i]),d=Max(2,(int)(dp*deep[i])),next=i<2?Max(2,(int)(dp*deep[i+1])):0;w.Box(x0,from,-d,x0+wd,to,0,st);for(int j=0;j<d-next;j++)w.Box(x0-(Q==0&&j==0?1:0),to,-d+j,x0+wd+(Q==0&&j==0?1:0),to+Max(1,(j+1)*V(3,2,1,1)/2),next==0&&j==d-next-1?0:-next,T);from=to;}}if(fiale){w.Where(c,-V(3,2,1,1),out int wx,out int wz);wx-=shift;Fiale(2*wx,2*wz,y1,Max(1,wd-V(1,0,0,0)),V(30,15,5,3));}});
  void Streben(Mass m,int s,int k,double wide,double deep,int y1,bool fiale=false,byte st=0,Func<int,bool>skip=null){if(strebeK==0)return;int n=m.Long(s),wd=Max(1,B(wide));for(int i=0;i<=k;i++){if(skip!=null&&skip(i))continue;int c=Clamp(Edge(n,k,i),wd/2,n-wd+wd/2);Strebe(m,s,c,wd,Max(1,B(deep)),y1,fiale,st==0?S:st);}}
  int strebeK=1;
  void Fiale(int cx2,int cz2,int y,int w,int h){void Bar(int q,int ya,int yb,byte c){int wx=((q^cx2)&1)==1?q+1:q,wz=((q^cz2)&1)==1?q+1:q;if(Q>1)wx=wz=q;int x0=(cx2-wx)>>1,z0=(cz2-wz)>>1;g.Box(x0,ya,z0,x0+wx,yb,z0+wz,c);}if(Q>1){Bar(w,y,y+h/2,T);Bar(1,y+h/2,y+h,T);return;}int s0=h*3/10;Bar(w,y,y+s0,T);Bar(w+2,y+s0,y+s0+V(2,1,0,0),T);for(int i=0;i<h-s0;i++){double u=i/(double)(h-s0);int q=Max(1,(int)Round(w*(1-u)));bool haken=i%V(6,4,1,1)==V(3,2,0,0)&&u<0.8;Bar(haken?q+2:q,y+s0+V(2,1,0,0)+i,y+s0+V(3,2,0,0)+i,T);}Bar(V(3,2,0,0),y+h+1,y+h+V(4,2,0,0),T);}
  void Zinnen(Mass m,double par=0.7,double mh=0.7,bool ecken=false,byte c=0)=>Do(5,()=>
  {
   if(c==0)c=m.wall;int y=m.Y1,o=V(3,2,1,0),t=V(6,4,2,1),ph=Max(1,B(par)),h=Max(1,B(mh)),lid=V(2,1,0,0),per=V(24,12,6,4);if(m.rund>0){double r=m.rr+o;int cnt=Max(4,(int)Round((m.rund==1?2*PI:6.6)*r/per));for(int x=m.x0-o;x<m.x1+o;x++)for(int z=m.z0-o;z<m.z1+o;z++){double d=m.Weit(x,z);if(d>r||d<=r-t)continue;double a=(Atan2(x+0.5-m.mx,-(z+0.5-m.mz))/(2*PI)+1)*cnt,u=a-Floor(a);if(d>m.rr-1){bool kon=Q>1||u%0.5<0.25;if(kon||Q>1)g.Box(x,y-V(9,5,1,1),z,x+1,y-V(4,2,0,0),z+1,T);g.Box(x,y-V(4,2,0,0),z,x+1,y,z+1,T);}int hh=u<0.56?ph+h:ph;g.Box(x,y,z,x+1,y+hh-lid,z+1,c);if(lid>0)g.Box(x,y+hh-lid,z,x+1,y+hh,z+1,T);}return;}
   for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),k=Max(1,(int)Round((n+2*o)/(double)per)),len=n+2*o;if(w.Get(n/2,y+V(3,2,0,0),t/2)!=0||w.Get(n/2,y+B(1),-V(3,2,1,1))!=0)continue;for(int x=-o;x<n+o;x++){double u=(x+o+0.5)/len*k,f=Abs(u-Floor(u)-0.5)*2;w.Where(x,0,out int wx,out int wz);bool ende=x<V(9,5,1,1)||x>=n-V(9,5,1,1);if(o>0)for(int i=0;i<o;i++){if(Q>1||(x+400)%V(8,4,1,1)<V(4,2,1,1))if(w.Get(x,y-V(9,5,1,1)+i,-i-1)==0)w.Box(x,y-V(9,5,1,1)+i*V(2,1,1,1),-i-1,x+1,y-V(3,2,0,0),-i,T);w.Box(x,y-V(3,2,0,0),-i-1,x+1,y,-i,T);}int hh=ende||f>0.44?ph+h:ph;w.Box(x,y,-o,x+1,y+hh-lid,t-o,c);if(lid>0)w.Box(x,y+hh-lid,-o-(Q==0?1:0),x+1,y+hh,t-o+(Q==0?1:0),T);}}
   if(ecken)foreach(int x in new[]{m.x0,m.x1})foreach(int z in new[]{m.z0,m.z1}){int q=V(4,2,1,0),wd=V(8,5,2,1);int cx=x==m.x0?x+q-o:x-q+o,cz=z==m.z0?z+q-o:z-q+o;if(Q>1){cx=x==m.x0?x-o:x+o-wd;cz=z==m.z0?z-o:z+o-wd;Fiale(2*cx+wd,2*cz+wd,y+ph,wd,V(0,0,7,4));}else Fiale(2*cx,2*cz,y+ph,wd,V(38,19,7,4));}
  });
  void Fries(Mass m,int y,byte c)=>Do(5,()=>{int p=V(12,7,3,3),o=V(3,2,1,1),hh=V(10,6,2,1),band=V(4,2,1,1);for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),k=Max(1,(int)Round(n/(double)p));for(int x=-o;x<n+o;x++){double u=(x+0.5)/n*k,f=Abs(u-Floor(u)-0.5)*n/k;for(int yy=0;yy<hh;yy++){bool on=yy>=hh-band;if(!on){double r=n/(double)k/2-V(2,1,0,0);int v=yy-(hh-band-(int)r);on=f>r||v>0&&f*f+v*v>r*r;if(Q>1)on=f>1;if(yy<V(2,1,0,0)&&f<=n/(double)k/2-V(3,2,0,0))on=false;}if(!on)continue;for(int z=-o;z<0;z++)if(w.Get(x,y-hh+yy,z)==0&&w.Get(Clamp(x,0,n-1),y-hh+yy,0)!=0)w.Set(x,y-hh+yy,z,c);}}}});
  // ---- small things ----
  void Lampe2(Pen w,int x,int y){if(Q>2||w.Get(x,y,0)==0||w.Get(x,y-V(6,3,1,1),-V(4,2,1,1))!=0)return;byte li=lampe==0?Lt:lampe;if(Q==2){w.Set(x,y,-1,M);w.Set(x,y-1,-1,li);return;}int l=V(8,4,1,1),h=V(7,4,1,1),r=V(2,1,0,0),t=V(1,1,1,1);w.Box(x,y,-l,x+t,y+t,0,M);w.Box(x,y-V(4,2,0,0),-V(1,1,0,0),x+t,y,0,M);if(Q==0)for(int i=1;i<4;i++)w.Box(x,y-4+i,-i-1,x+1,y-2+i,-i,M);w.Box(x,y-V(2,1,0,0),-l,x+t,y,-l+t,M);int yy=y-V(2,1,0,0);w.Box(x-r,yy-1,-l-r,x+t+r,yy,-l+t+r,M);w.Box(x-r,yy-h,-l-r,x+t+r,yy-1,-l+t+r,li);if(Q==0)foreach(int a in new[]{-r,r})foreach(int b in new[]{-r,r})w.Box(x+a,yy-h,-l+b,x+a+1,yy-1,-l+b+1,M);w.Box(x-r,yy-h-1,-l-r,x+t+r,yy-h,-l+t+r,M);}
  byte lampe;bool deko;
  void Lampen(Mass m,int s,double at,double apart,double high=2.1,bool one=false){if(!lampen0)return;Do(7,()=>{var w=Of(m,s);int c=at<0?m.Long(s)/2:X(at),d=B(apart),y=m.ys[0]+B(high);Lampe2(w,c-d-V(1,1,1,1),y);if(!one)Lampe2(w,c+d,y);});}
  bool lampen0=true;
  void Rabe(int cx,int y,int cz,int dir)
  {
   var p=g.At(cx,y,cz,(dir&3)+1);byte bl=Ma("PaintBlack"),be=Ma("Lead");if(Q>2)return;if(Q==2){p.Box(-1,0,0,2,1,1,bl);p.Set(-1,1,0,bl);return;}
   string[]rows=Q==0?new[]{"...###........","..#o###.......","###.####......","....#####.....","....######....","....########..",".....#########","......#######.",".......#...###",".......#......","......###....."}:new[]{".##....","####...","..###..","..#####","...##.#","...#..."};
   for(int j=0;j<rows.Length;j++)for(int i=0;i<rows[j].Length;i++){char c=rows[j][i];if(c=='.')continue;int x=i-rows[0].Length/2,yy=rows.Length-1-j;bool leg=j>rows.Length-V(3,2,0,0)-1&&i<rows[0].Length*7/10,head=j<V(3,2,0,0),beak=head&&i<V(3,1,0,0);int hw=leg||beak?0:head?V(1,0,0,0):V(2,1,0,0)-(j==rows.Length*6/10&&Q==0?0:0);if(Q==0&&!leg&&!beak&&!head&&(i>9||j>6))hw=1;p.Box(-hw,yy,x,hw+1,yy+1,x+1,beak?be:bl);if(c=='o'){p.Set(-hw,yy,x,Ma("Gold"));p.Set(hw,yy,x,Ma("Gold"));}}
  }
  void Katze(int cx,int y,int cz,int dir){var p=g.At(cx,y,cz,dir&3);byte bl=Ma("PaintBlack"),au=Ma("Gold");if(Q>2)return;if(Q==2){p.Box(0,0,0,1,2,2,bl);return;}int k=V(2,1,0,0);p.Box(-k,0,-k,k,V(5,3,0,0),k+V(2,1,0,0),bl);p.Box(-k,V(5,3,0,0),-k-V(1,0,0,0),k,V(9,5,0,0),k-V(1,0,0,0),bl);foreach(int e in new[]{-k,k-1})p.Box(e,V(9,5,0,0),-V(1,1,0,0),e+1,V(11,6,0,0),V(1,0,0,0)+1,bl);if(Q==0){p.Set(-2,7,-4,au);p.Set(1,7,-4,au);p.Box(-2,7,-4,-1,8,-3,au);p.Box(1,7,-4,2,8,-3,au);p.Box(2,0,3,4,1,5,bl);p.Box(3,0,0,5,1,4,bl);p.Box(-2,0,-4,0,2,-2,bl);p.Box(0,0,-4,2,2,-2,bl);}}
  void Kuerbis(int cx,int y,int cz,double r,bool face,int dir=0)
  {
   byte o=Ma("PaintOrange"),o2=Ma("DaubOrange"),gr=Ma("DaubGreen"),li=Ma("YellowGlass");var p=g.At(cx,y,cz,dir&3);int h=Max(1,(int)Round(r*1.6));if(r<1.6){p.Box(0,0,0,1,1,1,o);return;}int f=(int)Ceiling(r)+1;for(int a=-f;a<f;a++)for(int c=-f;c<f;c++)for(int b=0;b<h;b++){double u=a+0.5,w=c+0.5,v=(b+0.5-h/2.0)/(h/2.0),an=Atan2(u,-w),rib=0.92+0.08*Abs(Cos(an*4)),rr=r*rib*Sqrt(Max(0,1-v*v*0.72)),d=Sqrt(u*u+w*w);if(d>rr)continue;bool hole=face&&r>3.4&&d>rr-1.6&&w<0&&(Abs(v-0.3)<0.24&&Abs(Abs(u)-r*0.36)<r*0.18*(1.2-(v-0.06)*1.6)||v<-0.1&&v>-0.5&&Abs(u)<r*0.6&&((a+40)/2%2==0||v<-0.28));p.Set(a,b,c,hole?li:Abs(Cos(an*4))<0.3?o2:o);}int s=r>4?1:0;p.Box(-s,h-1,-s,s==0?1:s,h+Max(1,(int)(r*0.4)),s==0?1:s,gr);
  }
  void Aushang(Mass m,int s,double at,int y,int what)=>Do(7,()=>{if(Q>2)return;var w=Of(m,s);int x=X(at),l=V(22,11,4,2),n=V(16,8,3,2),t=V(2,1,1,1);if(w.Get(x,y,0)==0||w.Get(x,y-n,-2)!=0||w.Get(x,y,-l+1)!=0)return;w.Box(x,y,-l,x+t,y+t,0,M);if(Q==2){w.Box(x,y-n,-l,x+1,y,-1,W2);return;}for(int i=0;i<V(7,4,0,0);i++)w.Box(x,y-V(7,4,0,0)+i,-i-1,x+t,y-V(7,4,0,0)+i+1,-i,M);foreach(int z in new[]{-l+2,-l+n-3})w.Box(x,y-V(2,1,0,0),z,x+t,y,z+1,M);string[]pic=Q==1?new string[0]:what==0?new[]{"..#..#..",".######.","##.....#","#.####.#","#.######",".######.","..####..",".#....#."}:what==1?new[]{"...###..","..##....",".##...#.",".##.....",".##..#..",".###....","..#####.","...###.."}:what==2?new[]{"........","..####..",".#....#.","#..##..#","#..##..#",".#....#.","..####..","........"}:new[]{"...##...","...##...","...##...","..####..",".##..##.",".#....#.",".######.","..####.."};int yb=y-V(2,1,0,0)-n;for(int a=0;a<n;a++)for(int b=0;b<n;b++){double u=a+0.5-n/2.0,v=b+0.5-n/2.0;if(Max(Abs(u),Abs(v))+0.3*Min(Abs(u),Abs(v))>n/2.0+0.3)continue;bool on=pic.Length>0&&a>=4&&a<12&&b>=4&&b<12&&pic[11-b][a-4]=='#',edge=Max(Abs(u),Abs(v))+0.3*Min(Abs(u),Abs(v))>n/2.0-1.2;w.Box(x,yb+b,-l+a,x+t,yb+b+1,-l+a+1,on?Lt:edge?W:W2);}});
  void Besen(Mass m,int s,double at)=>Do(7,()=>{if(Q>1||!deko)return;var w=Of(m,s);int x=X(at),h=V(30,15,0,0),y=m.low>B(0.4)?m.ys[0]:0;if(w.Get(x,y+h/2,0)==0||w.Get(x,y+h/2,-2)!=0||w.Get(x,y+2,-3)!=0)return;for(int i=0;i<h;i++){int z=-1-(h-i)*V(6,3,0,0)/h;bool brush=i<h*3/10;int r=brush?V(3,1,0,0)-(i*V(2,1,0,0)/Max(1,h*3/10)):0;w.Box(x-r,y+i,z-r,x+r+1,y+i+1,z+r+1,brush?i==h*3/10-2?Ma("TileRed"):Ma("Hay"):W2);if(i>0&&!brush)w.Box(x,y+i,z,x+1,y+i+1,Min(0,z+2),W2);}});
  // ---- rooms of witches and of Gothic houses ----
  static readonly string[]Stock={
   "kamin|38 10 44|-17 0 0 -10 20 8 2;10 0 0 17 20 8 2;-17 20 0 17 25 9 2;-19 25 0 19 27 10 t;-10 0 0 10 1 9 2;-10 1 0 10 20 1 k;-7 1 2 7 3 7 w;-5 3 3 0 8 6 r;0 3 3 5 6 6 y;-12 27 0 12 44 5 2;-6 31 5 6 41 6 g;-15 27 3 -13 33 5 h;13 27 3 15 33 5 h","kueche|32 14 42|-16 0 0 -12 18 12 2;12 0 0 16 18 12 2;-16 18 0 16 23 13 2;-12 0 0 12 1 12 2;-12 1 0 12 18 1 k;-10 23 0 10 42 8 2;-5 1 3 5 3 9 w;-3 3 4 0 6 8 r;0 3 5 3 5 8 y;-5 6 3 5 12 10 k;-6 11 2 6 13 11 k;-5 12 3 5 13 10 q;0 13 6 1 18 7 k",
   "kessel|18 19 20|-6 5 4 6 12 16 k;-7 7 5 7 11 15 k;-5 7 3 5 11 17 k;-7 12 4 7 14 16 k;-6 12 3 6 14 17 k;-5 13 5 5 14 15 q;-4 0 6 4 3 14 w;-2 2 8 2 5 12 y;-7 0 3 -5 6 5 k;5 0 3 7 6 5 k;-7 0 15 -5 6 17 k;5 0 15 7 6 17 k;2 14 8 4 20 10 w","trank|24 7 33|-12 0 0 12 33 1 w;-12 0 1 -11 33 7 w;11 0 1 12 33 7 w;-12 0 1 12 2 7 w;-12 10 1 12 11 7 w;-12 18 1 12 19 7 w;-12 26 1 12 27 7 w;-12 32 1 12 33 7 w;-10 11 2 -7 15 5 q;-9 15 3 -8 17 4 h;-5 11 2 -2 14 5 v;-4 14 3 -3 16 4 h;0 11 2 4 16 5 m;6 11 2 9 14 5 y;-9 19 2 -5 23 5 a;-3 19 2 0 22 5 q;2 19 2 6 24 5 h;8 19 2 10 22 5 v;-10 27 2 -7 30 5 m;-5 27 2 -1 29 5 o;1 27 2 4 31 5 q;6 27 2 10 30 5 y;-10 2 2 -2 8 6 B;1 2 2 9 7 6 j",
   "buch|24 7 33|-12 0 0 12 33 1 w;-12 0 1 -11 33 7 w;11 0 1 12 33 7 w;-12 0 1 12 1 7 w;-12 8 1 12 9 7 w;-12 16 1 12 17 7 w;-12 24 1 12 25 7 w;-13 32 0 13 34 8 W;-11 1 1 11 6 5 B;-11 9 1 11 14 5 B;-11 17 1 11 22 5 B;-11 25 1 11 30 5 B","labor|38 14 32|-19 12 0 19 14 13 w;-18 0 1 -16 12 12 w;16 0 1 18 12 12 w;-18 4 1 18 5 12 w;-17 14 3 -12 15 8 k;-16 15 4 -13 20 7 q;-15 20 5 -14 23 6 q;-14 22 5 -8 23 6 q;-9 17 5 -8 23 6 q;-11 14 3 -7 17 7 v;-4 14 3 4 15 9 h;-3 15 4 0 16 8 e;6 14 4 9 18 7 e;7 18 5 8 20 6 y;11 14 3 13 19 5 m;14 14 3 16 17 5 y;-14 5 3 -8 10 9 j;0 5 3 7 9 9 r;-18 24 0 18 25 5 w;-16 25 1 -13 29 4 a;-10 25 1 -7 28 4 m;-4 25 1 0 30 4 B;4 25 1 8 28 4 q;11 25 1 15 31 4 h",
   "kugel|16 16 22|-7 0 1 7 1 15 v;-6 1 2 6 11 14 v;-7 11 1 7 12 15 v;-2 12 6 2 14 10 u;-3 14 5 3 20 11 a;-2 13 6 2 21 10 a;-4 15 6 4 19 10 a;-6 12 2 -5 16 3 h;5 12 13 6 15 14 h;-6 16 2 -5 17 3 y;5 15 13 6 16 14 y","sessel|16 15 23|-7 0 1 7 6 13 c;-7 6 1 7 22 4 c;-7 6 1 -5 12 13 c;5 6 1 7 12 13 c;-5 6 4 5 8 13 d;-8 20 1 -6 23 4 w;6 20 1 8 23 4 w","sofa|36 15 18|-18 0 1 18 6 14 c;-18 6 1 18 16 4 c;-18 6 1 -15 11 14 c;15 6 1 18 11 14 c;-15 6 4 -1 8 14 d;1 6 4 15 8 14 d;-17 16 1 17 18 4 w",
   "himmel|32 36 37|-15 0 0 15 20 2 w;-15 0 0 -13 36 2 w;13 0 0 15 36 2 w;-15 0 32 -13 36 34 w;13 0 32 15 36 34 w;-15 35 0 15 37 34 w;-16 32 0 16 35 1 c;-16 32 34 16 35 35 c;-16 32 1 -15 35 34 c;15 32 1 16 35 34 c;-13 2 1 13 6 32 w;-12 6 2 12 9 32 h;-13 6 12 13 10 33 c;-11 9 2 -1 12 8 h;1 9 2 11 12 8 h;-15 8 2 -14 32 8 c;14 8 2 15 32 8 c","cot|18 33 14|-9 0 0 9 14 1 w;-8 0 1 8 4 32 w;-7 4 1 7 7 32 h;-8 4 11 8 8 33 c;-5 7 2 5 9 7 h","sarg|14 34 12|-5 0 1 5 3 33 w;-6 3 3 6 9 26 W;-5 3 1 5 9 33 W;-6 9 3 6 10 26 w;-5 9 1 5 10 33 w;-1 10 8 1 11 22 u;-3 10 12 3 11 14 u",
   "orgel|36 15 42|-18 0 0 18 22 8 w;-18 22 0 18 24 9 W;-16 24 2 -13 38 5 u;-12 24 2 -9 41 5 u;-8 24 2 -5 36 5 u;-4 24 2 -1 40 5 u;1 24 2 4 40 5 u;5 24 2 8 36 5 u;9 24 2 12 41 5 u;13 24 2 16 38 5 u;-12 12 8 12 14 14 w;-11 14 9 11 15 14 h;-10 15 9 10 16 11 k;-14 0 8 -12 13 13 w;12 0 8 14 13 13 w;-6 17 8 6 22 9 h","uhr|12 9 38|-5 0 0 5 5 8 w;-4 5 1 4 26 7 W;-5 26 0 5 36 8 w;-4 36 1 4 38 7 w;-3 28 8 3 34 9 h;0 31 8 1 34 9 k;0 30 8 2 31 9 k;-2 9 7 2 23 8 g;0 12 7 1 20 8 u","garde|22 9 34|-11 0 0 11 2 8 w;-11 2 0 11 34 1 w;-9 24 1 -8 25 4 k;-3 24 1 -2 25 4 k;-10 10 1 -6 25 4 v;-4 12 1 0 25 4 k;2 24 1 8 25 7 k;3 25 1 7 28 6 k;4 28 2 6 31 5 k;-7 28 1 -1 29 7 k;-6 29 1 -2 32 6 k;8 2 1 9 24 2 W;7 2 1 10 8 4 j",
   "truhe|24 12 13|-11 0 1 11 9 11 w;-12 9 0 12 12 12 W;-8 0 11 -6 11 12 k;6 0 11 8 11 12 k;-2 6 11 2 10 12 k","schrank|28 11 36|-13 0 0 13 34 9 w;-14 33 0 14 36 10 W;-12 2 9 -1 32 10 W;1 2 9 12 32 10 W;-3 14 10 -2 19 11 u;2 14 10 3 19 11 u","wasch|18 10 29|-9 0 0 9 12 9 w;-9 12 0 9 13 10 t;-5 13 2 5 16 8 h;-4 15 3 4 16 7 a;-6 18 0 6 28 1 g;-7 17 0 -6 29 2 w;6 17 0 7 29 2 w","wanne|30 15 16|-13 3 1 13 12 14 h;-11 5 3 11 12 12 0;-11 5 3 11 10 12 a;-12 0 2 -10 3 4 k;10 0 2 12 3 4 k;-12 0 11 -10 3 13 k;10 0 11 12 3 13 k;-14 10 6 -12 16 9 s","wc|8 12 15|-3 0 3 3 6 11 h;-4 6 0 4 15 3 w;-4 6 3 4 7 12 w",
   "herd|18 12 40|-8 0 0 8 14 10 k;-9 14 0 9 15 11 s;-6 4 10 -1 10 11 y;2 4 10 7 10 11 s;-2 15 2 1 40 5 k;-7 15 3 -3 19 8 s;3 15 4 7 18 8 k","spuele|20 11 19|-10 0 0 10 12 10 w;-10 12 0 10 14 11 t;-6 11 2 6 14 9 0;-6 11 2 6 12 9 h;-1 14 1 1 19 2 s;-1 18 1 1 19 5 s","buffet|28 10 37|-14 0 0 14 14 9 w;-13 1 9 -1 13 10 W;1 1 9 13 13 10 W;-14 14 0 14 15 10 W;-14 15 0 14 36 1 w;-14 15 1 -13 36 6 w;13 15 1 14 36 6 w;-14 24 1 14 25 6 w;-14 35 0 14 37 7 W;-11 17 1 -6 22 2 h;-3 17 1 2 22 2 h;5 17 1 10 22 2 h;-11 25 2 -8 29 5 o;-5 25 2 -1 28 5 h;3 25 2 7 30 5 a","fass|30 13 16|-14 0 1 -3 14 12 w;-15 3 0 -2 5 13 k;-15 9 0 -2 11 13 k;2 0 1 13 14 12 w;1 3 0 14 5 13 k;1 9 0 14 11 13 k",
   "kiste|24 14 18|-12 0 1 0 9 12 j;1 0 2 12 8 12 w;-10 9 2 2 18 11 j","sack|28 12 13|-13 0 1 -2 9 11 j;-11 9 3 -4 11 9 j;0 0 1 13 7 11 j;2 7 2 10 13 10 j","kaefig|12 12 36|-4 0 2 4 1 10 k;0 1 5 1 14 6 k;-5 14 1 5 15 11 k;-5 15 1 -4 27 2 k;4 15 1 5 27 2 k;-5 15 10 -4 27 11 k;4 15 10 5 27 11 k;0 15 1 1 27 2 k;0 15 10 1 27 11 k;-5 27 1 5 28 11 k;-3 28 3 3 31 9 k;-1 15 4 1 21 9 k;-1 21 4 1 23 6 k;0 21 3 1 22 4 u","globus|14 12 20|-4 0 2 4 1 10 w;-1 1 5 1 8 7 w;-4 8 3 4 16 9 a;-5 9 3 5 15 9 a;-4 9 2 4 15 10 a;-3 11 2 1 15 3 n;0 9 9 3 13 10 n;-6 11 5 6 12 7 u;-1 16 5 1 18 7 u","leucht|10 10 28|-4 0 2 4 1 10 k;0 1 5 1 22 6 k;-4 20 5 5 21 6 k;-4 21 5 -3 25 6 h;0 22 5 1 27 6 h;4 21 5 5 25 6 h;-4 25 5 -3 26 6 y;0 27 5 1 28 6 y;4 25 5 5 26 6 y",
   "pult|30 21 23|-15 12 0 15 14 13 w;-15 0 1 -5 12 12 w;5 0 1 15 12 12 w;-14 2 12 -6 6 13 W;-14 7 12 -6 11 13 W;6 2 12 14 6 13 W;6 7 12 14 11 13 W;-5 14 3 4 15 10 h;8 14 3 12 17 7 B;9 17 3 11 20 5 e;-10 14 4 -8 16 6 k;-9 16 4 -8 22 5 h;-5 6 14 5 8 20 c;-5 8 19 5 18 20 c;-5 0 14 -4 6 15 w;4 0 14 5 6 15 w;-5 0 19 -4 8 20 w;4 0 19 5 8 20 w","theke|42 27 24|-20 0 18 20 15 25 w;-21 15 17 21 16 26 W;-18 2 25 -8 13 26 W;-6 2 25 6 13 26 W;8 2 25 18 13 26 W;10 16 19 15 22 23 u;-14 16 19 -11 20 22 q;-9 16 19 -6 19 22 m;-4 16 19 -1 21 22 v;2 16 19 6 18 23 B","bank|36 11 17|-18 6 2 18 8 11 w;-18 8 1 18 17 3 w;-18 0 2 -16 14 11 w;16 0 2 18 14 11 w;-15 8 3 15 9 11 c",
   "altar|34 14 32|-17 0 0 17 2 14 2;-14 2 2 14 13 11 2;-15 13 1 15 15 12 t;-15 10 11 15 15 13 v;-10 15 4 -8 21 6 u;8 15 4 10 21 6 u;-10 21 4 -8 23 6 y;8 21 4 10 23 6 y;-5 15 7 5 17 11 B;-2 15 2 2 24 5 k;-3 24 1 3 26 6 k;-2 26 2 2 32 5 q","beet|28 11 26|-14 0 1 14 7 11 w;-13 6 2 13 7 10 x;-10 7 5 -9 16 6 n;-12 14 3 -7 18 8 v;-2 7 5 -1 20 6 n;-5 18 3 2 23 8 n;-3 23 4 0 25 7 m;6 7 5 7 14 6 n;4 12 3 9 17 8 n;5 16 4 8 18 7 y;11 7 5 12 12 6 n;10 11 4 13 14 7 r","spinn|20 8 22|-10 7 2 9 9 6 w;-9 0 2 -7 7 4 w;7 0 2 9 7 4 w;-9 9 3 -1 10 5 w;-9 17 3 -1 18 5 w;-10 10 3 -9 17 5 w;-1 10 3 0 17 5 w;-6 10 3 -4 17 5 W;-9 13 3 -1 14 5 W;6 9 3 8 20 5 w;5 15 2 9 21 6 h",
   "spiegel|14 5 34|-7 0 1 7 2 5 w;-7 2 1 -6 32 3 w;6 2 1 7 32 3 w;-7 32 1 7 34 3 u;-6 2 1 6 32 2 g","bild|18 3 38|-9 19 0 9 37 1 u;-8 20 0 8 36 2 k;-5 20 1 5 27 3 v;-3 27 1 3 33 3 j;-4 32 1 4 35 3 w","ritter|18 10 34|-6 0 0 6 2 10 2;-4 2 3 -1 12 7 s;1 2 3 4 12 7 s;-5 12 2 5 23 8 s;-7 14 3 -5 22 7 s;5 14 3 7 22 7 s;-3 23 2 3 30 8 s;-2 26 7 2 27 9 k;-1 30 4 1 34 6 m;8 0 5 9 34 6 w;7 18 4 10 20 7 s;5 18 4 9 20 6 s;7 28 4 10 33 7 s","knochen|20 8 9|-8 0 1 -3 4 6 e;-2 0 2 3 4 7 e;4 0 1 9 4 6 e;-5 4 2 0 8 7 e;1 4 2 6 8 7 e;-4 5 7 -3 7 8 k;-2 5 7 -1 7 8 k;2 5 7 3 7 8 k;4 5 7 5 7 8 k","tafel|36 4 33|-18 12 0 18 33 1 w;-17 13 0 17 32 2 k;-14 27 1 -4 28 3 h;-14 24 1 2 25 3 h;-14 21 1 -2 22 3 h;6 17 1 14 18 3 h;6 28 1 14 29 3 h;6 18 1 7 28 3 h;13 18 1 14 28 3 h","schul|20 22 14|-10 10 3 10 12 12 w;-9 0 4 -7 10 11 w;7 0 4 9 10 11 w;-3 12 5 3 13 10 h;-10 5 15 10 7 21 W;-9 0 16 -7 5 20 w;7 0 16 9 5 20 w"};
  void Kreis(int cx,int cz,int y,double r,bool candles){byte li=lampe==0?Ma("GreenGlass"):lampe,wa=Ma("Chalk");int f=(int)r+1;double w=V(2,1,1,1)*0.55+0.1;for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double u=x+0.5,v=z+0.5,d=Sqrt(u*u+v*v);if(g.Get(cx+x,y-1,cz+z)==0)continue;bool on=d<=r&&d>r-V(2,1,1,1)||Abs(d-r*0.78)<0.55;if(d<r*0.78)for(int i=0;i<5;i++){double a=i*4*PI/5,b=(i+1)*4*PI/5,x0=Sin(a)*r*0.78,z0=-Cos(a)*r*0.78,x1=Sin(b)*r*0.78,z1=-Cos(b)*r*0.78,l=Sqrt(Sq(x1-x0)+Sq(z1-z0));if(Abs((u-x0)*(z1-z0)-(v-z0)*(x1-x0))/l<w)on=true;}if(on)g.Set(cx+x,y-1,cz+z,d>r-V(2,1,1,1)?wa:li);}if(!candles)return;for(int i=0;i<5;i++){int x=cx+(int)Round(Sin(i*2*PI/5)*r*0.89),z=cz-(int)Round(Cos(i*2*PI/5)*r*0.89),t=V(2,1,1,1);if(!Frei(g,x-t,x+t,z-t,z+t,y,B(0.8)))continue;g.Box(x,y,z,x+t,y+V(5,3,1,1),z+t,Ma("Plaster"));g.Set(x,y+V(5,3,1,1),z,Ma("YellowGlass"));}}
  void Krone1(int cx,int cz,int y,int yl){double r=Vd(11,5.5,2,1);int d=V(10,5,2,1),t=V(2,1,1,1),f=(int)r+1;if(yl-y<B(3.4)||g.Get(cx,yl,cz)==0||g.Get(cx,yl-d-V(4,2,1,1),cz)!=0)return;foreach(var q in fluege)if(Abs(q.y-y)<B(1.5)&&cx+shift>q.x0-f&&cx+shift<q.x1+f&&cz>q.z0-f&&cz<q.z1+f)return;g.Box(cx,yl-d,cz,cx+1,yl,cz+1,M);int yy=yl-d-t;for(int x=-f;x<=f;x++)for(int z=-f;z<=f;z++){double q=Sqrt(x*x+z*z);if(q<=r&&q>r-V(2,1,1,1)||(x==0||z==0)&&q<=r)g.Box(cx+x,yy,cz+z,cx+x+1,yy+t,cz+z+1,M);}for(int i=0;i<8;i++){int x=cx+(int)Round(Sin(i*PI/4)*(r-1)),z=cz+(int)Round(Cos(i*PI/4)*(r-1));g.Box(x,yy+t,z,x+1,yy+t+V(4,2,1,1),z+1,Ma("Plaster"));g.Set(x,yy+t+V(4,2,1,1),z,Ma("YellowGlass"));}}
  int Fern(int x0,int z0,int x1,int z1,int y){int side=2;double far=-1;for(int s=0;s<4;s++){var w0=Face(g,x0,z0,x1,z1,s);int n0=s%2==0?x1-x0:z1-z0;w0.Where(n0/2,0,out int px,out int pz);double near=1e9;foreach(var q in ways)if(Abs(q.y-y)<3&&q.x-shift>x0-B(1)&&q.x-shift<x1+B(1)&&q.z>z0-B(1)&&q.z<z1+B(1))near=Min(near,Sq(q.x-px)+Sq(q.z-pz));near*=n0<=(s%2==0?z1-z0:x1-x0)?1:0.4;if(near>far){far=near;side=s;}}return side;}
  bool Fernrohr(int cx,int cz,int y,int h,int dir){var p=g.At(cx,y,cz,dir);byte me=Ma("Bronze"),dk=M;int r=V(4,2,1,1),l=Min(B(2.6),(int)((h-B(0.9))*1.35)),hh=V(18,9,2,1);if(Q>1||!Frei(g,cx-B(0.8),cx+B(0.8),cz-B(0.8),cz+B(0.8),y,B(1.6)))return false;foreach(int a in new[]{-1,1})for(int i=0;i<hh;i++)p.Box(a*(hh-i)*7/hh-1,i,(hh-i)*6/hh-1,a*(hh-i)*7/hh+1,i+1,(hh-i)*6/hh+1,W2);for(int i=0;i<hh;i++)p.Box(-1,i,-(hh-i)*8/hh-1,1,i+1,-(hh-i)*8/hh+1,W2);p.Box(-r+1,hh-2,-r+1,r-1,hh+V(4,2,1,1),r-1,dk);for(int i=-l*4/10;i<l*6/10;i++){double rr=r*(i<-l*3/10?0.6:i>l*5/10?1.25:1);int yy=hh+V(5,3,1,1)+(int)(i*0.72),z=-(int)(i*0.72),q=(int)Ceiling(rr);for(int a=-q;a<q;a++)for(int b=-q;b<q;b++)if(Sq(a+0.5)+Sq(b+0.5)<=rr*rr&&yy+b<h-1&&yy+b>0)p.Set(a,yy+b,z,i>l*5/10||i<-l*3/10||Abs(i)<3?dk:me);}return true;}
  void Moebel(int x0,int z0,int x1,int z1,int y,int h,char use,int no)
  {
   if(Min(x1-x0,z1-z0)<B("KWTAQ".IndexOf(use)>=0?0.9:1.4))return;count=0;int w0=(int)(Hash01(no,3,seed)*4);Pen Wd(int i)=>Face(g,x0,z0,x1,z1,(i+w0)%4);int Ln(int i)=>(i+w0)%2==0?x1-x0:z1-z0;int cx=(x0+x1)/2,cz=(z0+z1)/2;bool wideX=x1-x0>=z1-z0;double area=(x1-x0)*(double)(z1-z0)/U/U;
   bool Any(string id,int from=0){if(count>=hoechst)return false;for(int i=from;i<from+4;i++){int n=Ln(i);for(int k=0;k<7;k++){int c=n/2+(k%2==0?1:-1)*(k+1)/2*n/8;if(Stell(Wd(i),c,y,id,h,true,no)){last=i%4;lastC=c;count++;return true;}}}return false;}bool Corner(string id){for(int i=0;i<4;i++){int n=Ln(i);foreach(int c in new[]{B(0.5),n-B(0.5)})if(Stell(Wd(i),c,y,id,h,true,no))return true;}return false;}
   void Alle(string[]ids,double step){for(int i=0;i<4;i++)for(int c=B(1);c<Ln(i)-B(0.8);c+=B(step))Stell(Wd(i),c,y,ids[(int)(Hash01(c,i+no,seed)*ids.Length)],h,true,no+c);}
   void Boden1(byte a0,byte b0,int p){for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){if(drin!=null&&!drin(x,z))continue;byte was=g.Get(x,y-1,z);if(was==Fl||was==Like(Fl))g.Set(x,y-1,z,((x/p+z/p)&1)==0?a0:b0);}}
   void Teppich(double l,double d){int a0=Min(B(l/2),(wideX?x1-x0:z1-z0)/2-V(6,3,1,1)),b0=Min(B(d/2),(wideX?z1-z0:x1-x0)/2-V(6,3,1,1));if(a0<3||b0<3)return;for(int u=-a0;u<a0;u++)for(int v=-b0;v<b0;v++){int x=wideX?cx+u:cx+v,z=wideX?cz+v:cz+u;if(g.Get(x,y-1,z)==0||g.Get(x,y,z)!=0)continue;byte was=g.Get(x,y-1,z);if(was!=Fl&&was!=Like(Fl))continue;int e=Min(Min(u+a0,a0-1-u),Min(v+b0,b0-1-v)),q=Abs(u)%V(12,6,4,4)+Abs(v)%V(12,6,4,4);g.Set(x,y-1,z,e==0||e==V(3,2,1,1)?C2:e<V(3,2,1,1)?C:q<V(3,2,1,1)?C2:C);}}
   if("KWTQ".IndexOf(use)>=0)Boden1(P,P2,V(8,4,1,1));else if(use=='C'||use=='N'||use=='H'&&stein)Boden1(S2,Like(S2),V(16,8,1,1));
   switch(use)
   {
    case 'L':Teppich(3,2);Any("kamin");if(!frei)Runde(g,cx,cz,y,B(1.2),wideX);Any("sofa",2);Any("sessel",1);Any("buch",3);Corner("leucht");Any("uhr",1);Any("bild",2);break;
    case 'Z':Teppich(2,1.4);Any("kueche");if(!Any("himmel",1))Any("cot",1);if(!frei)Runde(g,cx,cz,y,B(1.2),wideX);Any("trank",2);Any("buffet",3);Any("truhe",1);Any("garde",2);Corner("leucht");break;
    case 'K':Any("kueche");Any("spuele",1);Any("buffet",2);if(!frei)Runde(g,cx,cz,y,B(1.4),wideX);Any("fass",3);Any("sack",1);break;
    case 'B':Teppich(2,1.6);if(frei||!Any("himmel"))Any("cot");Any("schrank",1);Any("truhe",2);Any("spiegel",3);Any("wasch",1);Corner("leucht");break;
    case 'W':case 'T':Any("wanne");Any("wasch",1);Any("wc",2);Any("schrank",3);break;
    case 'O':Teppich(2,1.4);Any("pult");Any("buch",1);Any("buch",2);Any("globus",3);Corner("leucht");Any("kaefig",1);Any("sessel",2);break;
    case 'D':{double len=(wideX?x1-x0:z1-z0)/(double)U;Teppich(len-2,2.4);if(!frei)Runde(g,cx,cz,y,B(Min(6,Max(1.6,len-3))),wideX);Any("kamin");Any("buffet",1);Any("bild",2);Any("uhr",3);Corner("leucht");break;}
    case 'Y':Any("garde");Any("spiegel",1);Any("uhr",2);Any("bank",3);Corner("leucht");Any("bild",1);break;
    case 'H':{double len=(wideX?x1-x0:z1-z0)/(double)U;Any("kamin");if(!frei)Runde(g,cx,cz,y,B(Min(7,Max(1.6,len*0.5))),wideX);Any("ritter",1);Any("bild",2);Any("ritter",3);Any("bank",1);Any("truhe",2);Corner("leucht");break;}
    case 'X':if(area>9)Kreis(cx,cz,y,B(Min(1.1,Sqrt(area)*0.24)),false);Any("labor");Any("kessel",1);Any("trank",2);Any("buch",3);Any("kugel",1);Any("kaefig",2);Any("trank",1);Corner("leucht");break;
    case 'E':Kreis(cx,cz,y,Min(B(2.2),Min(x1-x0,z1-z0)*0.34),!frei);Any("trank");Any("buch",1);Any("altar",2);Any("spiegel",3);Corner("leucht");Any("truhe",1);break;
    case 'S':Any("theke",2);Alle(new[]{"trank","trank","buch","kiste"},1.7);Corner("leucht");break;
    case 'C':{int s=Fern(x0,z0,x1,z1,y);var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0,len=s%2==0?z1-z0:x1-x0;Stell(w,n/2,y,"altar",h,true,no);int rows=Max(0,(len-B(4))/B(1.4));for(int i=0;i<rows;i++)foreach(int e in n>B(6)?new[]{-1,1}:new[]{0}){var q=w.At(n/2+e*Min(n/4+B(0.2),B(2.2)),0,B(3.6)+i*B(1.4),2);if(Frei(q,-B(1.13),B(1.13),0,B(0.7),y,B(1.2)))Stell(q,0,y,"bank",h,false,no);}Any("orgel",1);break;}
    case 'R':Alle(new[]{"buch"},1.55);if(!frei)Runde(g,cx,cz,y,B(Min(4,Max(1.6,(wideX?x1-x0:z1-z0)/(double)U-4))),wideX);Any("globus");Any("sessel",1);Corner("leucht");break;
    case 'M':Teppich(3,2.2);Any("orgel");Any("sofa",2);Any("sessel",1);Any("sessel",3);Any("bild",1);Any("kamin",2);Corner("leucht");break;
    case 'N':for(int i=0;i<4;i++)for(int c=B(0.8);c<Ln(i)-B(0.6);c+=B(1.5))Stell(Wd(i),c,y,"sarg",h,true,no+c);Corner("leucht");Any("knochen",1);break;
    case 'G':Alle(new[]{"beet"},2.1);if(!frei)for(int k=-1;k<2;k++){int x=wideX?cx+k*B(3):cx,z=wideX?cz:cz+k*B(3);var q=g.At(x,0,z-(wideX?B(0.35):0),wideX?0:1);if(area>24&&Frei(q,-B(1.2),B(1.2),-B(0.8),B(1.5),y,B(1.6)))Stell(q,0,y,"beet",h,false,no);}Any("kessel",1);break;
    case 'U':{int s=Fern(x0,z0,x1,z1,y);var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0,len=s%2==0?z1-z0:x1-x0;Stell(w,n/2,y,"tafel",h,true,no);int cols=Max(1,(n-B(1))/B(2)),rows=Max(0,(len-B(3.4))/B(1.7));for(int i=0;i<rows;i++)for(int j=0;j<cols;j++){var q=w.At(Edge(n,cols,j)+(Edge(n,cols,j+1)-Edge(n,cols,j))/2,0,B(2)+i*B(1.7));if(Frei(q,-B(0.65),B(0.65),0,B(1.4),y,B(1.2)))Stell(q,0,y,"schul",h,false,no);}Any("buch",1);Any("globus",2);break;}
    case 'J':{int up=h;while(up<B(7)&&g.Get(cx,y+up,cz)==0)up++;bool da=false;foreach(double d in new[]{0,0.5,1,1.4})for(int i=0;i<8&&!da;i++)da=Fernrohr(cx+B(Sin(i*PI/4)*d),cz+B(Cos(i*PI/4)*d),y,up,kind==13?0:(seed+1)%4);}Any("pult");Any("buch",1);Any("globus",2);Any("trank",3);Corner("leucht");break;
    case 'A':foreach(string id in new[]{"truhe","spinn","kiste","spiegel","sack","kaefig","truhe"})Any(id,count);break;
    case 'Q':foreach(string id in new[]{"fass","sack","kiste","trank","truhe","fass"})Any(id,count);break;
   }
   foreach(string id in new[]{"truhe","buch","sessel"})if(count<3&&"WTANGCUQ".IndexOf(use)<0)Any(id,count);if(Q>0)return;int yl=y+h;if("HDCMR".IndexOf(use)>=0&&area>20&&h>B(3.3)){Krone1(cx,cz,y,yl);return;}
   if(h>B(2.6)&&"NA".IndexOf(use)<0&&Lampe1(ref cx,ref cz,x0,z0,x1,z1,y)){for(int d=0,c0=cx,c1=cz;d<B(1.4)&&g.Get(cx,yl,cz)==0;d+=2)foreach(int e in new[]{-d,d}){if(g.Get(c0+e,yl,c1)!=0)cx=c0+e;else if(g.Get(c0,yl,c1+e)!=0)cz=c1+e;}if(g.Get(cx,yl,cz)!=0&&g.Get(cx,yl-B(0.6),cz)==0){g.Box(cx,yl-4,cz,cx+1,yl,cz+1,M);g.Box(cx-2,yl-5,cz-2,cx+3,yl-4,cz+3,M);g.Box(cx-1,yl-9,cz-1,cx+2,yl-5,cz+2,lampe==0?Lt:lampe);g.Box(cx-1,yl-10,cz-1,cx+2,yl-9,cz+2,M);}}
  }
  bool stein;
 }
}
