using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class ModernHouseGenerator:IShapeGenerator
{
 public string Name=>"ModernHouse";
 public string DisplayName=>Lang.L("Modern house","Современный дом");
 public string Description=>Lang.L("Houses of the 20th and 21st century, 36 kinds: a white villa by the sea, a diving shop, a house on posts, a glass pavilion, a house over a waterfall, houses of the Bauhaus and De Stijl, a streamlined house, mid-century houses, an A-frame, containers, a tiny house on wheels, a beach house, a bungalow, a suburban house with a garage, a villa with arches, a tropical villa, a dacha, a brick cottage with a mansard roof, a barn with a gable of glass, a villa under one slab, a house round a patio, a house under a hill of grass, a round villa of glass, a town house behind slats, a house of beams and glass and more. Storeys, roofs, windows, railings, walls, terrace, pool, light in the windows and furnished rooms, also under the roof, can be changed.","Дома XX и XXI века, 36 видов: белая вилла на океане, магазин дайвинга, дом на столбах, стеклянный павильон, дом над водопадом, дома баухауса и «Стиля», обтекаемый дом, дома середины века, А-образный домик, дом из контейнеров, домик на колёсах, дом на пляже, бунгало, загородный дом с гаражом, вилла с арками, тропическая вилла, дача, кирпичный коттедж с мансардой, амбар со стеклянным фронтоном, вилла под одной плитой, дом вокруг дворика, дом под травяным холмом, круглая вилла из стекла, городской дом за рейками, дом из балок и стекла и другие. Меняются этажи, крыши, окна, перила, стены, терраса, бассейн, свет в окнах и комнаты с мебелью, в том числе под крышей.");

 static readonly string[]Kinds={
  "Sea|White villa by the sea|Белая вилла на океане","Dive|Diving shop|Магазин дайвинга","Gables|Villa of many gables|Вилла со множеством щипцов","Savoye|White house on posts|Белый дом на столбах","Glass|Glass pavilion|Стеклянный павильон","Falls|House over a waterfall|Дом над водопадом","Stijl|House of coloured planes|Дом из цветных плоскостей","Bauhaus|House of white cubes|Дом из белых кубов","Liner|Streamlined house|Обтекаемый дом-пароход","Mid|Low house of the fifties|Низкий дом пятидесятых",
  "Butterfly|House with a butterfly roof|Дом с крышей-бабочкой","AFrame|A-frame cabin|А-образный домик","Barn|Black barn house|Чёрный барнхаус","Box|House of containers|Дом из контейнеров","Tiny|Tiny house on wheels|Домик на колёсах","Beach|Beach house on stilts|Пляжный дом на сваях","Prairie|Prairie house|Дом прерий","Bungalow|Bungalow with a porch|Бунгало с крыльцом","Suburb|Suburban house with a garage|Загородный дом с гаражом","Farm|White farmhouse|Белый фермерский дом",
  "Villa|Villa with arches|Вилла с арками","Mexico|House of bright walls|Дом с яркими стенами","Concrete|Concrete house with a court|Бетонный дом с двориком","Tropic|Tropical villa of three pavilions|Тропическая вилла из трёх павильонов","Dome|Dome house|Дом-купол","Luxury|Villa of floating boxes|Вилла из парящих кубов","Town|Town house|Таунхаус","Dacha|Dacha with a veranda|Дача с верандой",
  "Cottage|Brick cottage with a mansard attic|Кирпичный коттедж с мансардой","GlassGable|Barn with a gable of glass and a cube|Амбар со стеклянным фронтоном и куб","OneSlab|White villa under one slab|Белая вилла под одной плитой","Patio|House round a courtyard|Дом вокруг дворика","Hill|House under a grass hill|Дом под травяным холмом","Rondell|Round villa of glass|Круглая вилла из стекла","Slats|Town house behind slats|Городской дом за рейками","Huf|House of beams and glass|Дом из балок и стекла"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Roofs={"Auto|As the kind has it|Как у вида","Flat|Flat with a parapet|Плоская с парапетом","Slab|Flat slab with eaves|Плоская плита со свесом","Gable|Two slopes|Двускатная","Hip|Hipped|Вальмовая","Shed|One slope|Односкатная","Butterfly|Butterfly|«Бабочка»","Broken|Broken slopes|Ломаная","Vault|Vault|Полукруглая","Mansard|Mansard|Мансардная","Half|Half-hipped|Полувальмовая"};
 static readonly string[]Tiles0={"Auto|As the kind has it|Как у вида","Tiles|Tiles|Черепица","Seams|Metal with seams|Металл с фальцем","Thatch|Thatch|Солома","Waves|Corrugated sheet|Волнистый лист","Shingles|Wooden shingles|Дранка","Smooth|Smooth|Гладкая"};
 static readonly string[]Panes={"Auto|As the kind has it|Как у вида","Big|Big panes|Большие стёкла","Casement|Casements|Створки с фрамугой","Grid|Small panes|Мелкая расстекловка","Iron|Iron grid|Стальная сетка","None|No bars|Без переплётов","Cross|A cross|Крестовина"};
 static readonly string[]Rims={"Auto|As the kind has it|Как у вида","None|None|Нет","Flat|Flat frame|Плоская рамка","Sill|Head and sill|Перемычка и отлив","Bricks|Upright bricks|Кирпич на ребро","Stone|Stones with a key|Камень с замком","Beams|Beams|Брусья"};
 static readonly string[]Shades={"Auto|As the kind has it|Как у вида","None|None|Нет","Shutters|Shutters|Ставни","Awnings|Striped awnings|Полосатые маркизы","Slats|Slats over the windows|Ламели над окнами","Screens|Sliding screens|Раздвижные экраны","Boxes|Frames standing out|Выступающие рамы"};
 static readonly string[]Rails={"Auto|As the kind has it|Как у вида","Bars|Bars|Прутья","Glass|Glass|Стекло","Wall|A low wall|Стенка","Wires|Wires|Тросы","Cross|Wooden crosses|Деревянные кресты","Balusters|Balusters|Балясины","Boards|Boards|Доски"};
 static readonly string[]Skins={"Auto|As the kind has it|Как у вида","Plain|Smooth|Гладкие","Lying|Lying boards|Доски вдоль","Batten|Boards with battens|Доски с нащельниками","Planks|Upright planks|Вертикальные доски","Bricks|Mixed bricks|Пёстрый кирпич","Panels|Big panels|Крупные панели","Stones|Patches of stone|Пёстрый камень","Blocks|Rough blocks|Крупные блоки","Logs|Logs|Брёвна","Beams|Beams and plaster|Балки и штукатурка","Shingles|Shingles|Чешуя из дранки","Metal|Corrugated metal|Профлист","Worn|Plaster falling off|Осыпавшаяся штукатурка","Bands|Thin bands|Тонкие полосы","Clay|Clay|Глина","Concrete|Board-marked concrete|Бетон от досок","Plinth|Stone below|Каменный низ","Stripes|Wide stripes|Широкие полосы"};
 static readonly string[]Grounds={"Auto|As the kind has it|Как у вида","None|Nothing|Ничего","Terrace|Terrace|Терраса","Pool|Terrace with a pool|Терраса с бассейном"};
 static readonly string[]YesNo={"Auto|As the kind has it|Как у вида","Yes|Yes|Да","No|No|Нет"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Insides={"All|Rooms with furniture|Комнаты с мебелью","Rooms|Rooms without furniture|Комнаты без мебели","Empty|Empty|Пусто"};
 const string Stones="Auto Plaster Chalk ChalkBricks Limestone LimeBricks Sandstone SandBricks Granite GraniteBricks GraniteCobble Suevite Andesite AndesiteBricks Basalt Shale Slate Phyllite Travertine WhiteMarble GreenMarble RedMarble RedBrick OrangeBrick TanBrick BrownBrick CreamBrick BlackBrick Clinker DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubGreen DaubAsh Rammed Mudbrick Oak Birch Larch Pine Acacia Walnut Ebony Redwood Cypress Aged Steel Iron Lead OldCopper PaintRed PaintOrange PaintYellow PaintGreen PaintTeal PaintBlue PaintPink PaintWhite PaintGrey PaintBlack";
 const string Covers="Auto TileGray TileRed TileOrange TileBrown TileBlack TileCream TileTan TileFire TileCopper Slate Shale Lead Steel Copper OldCopper GreenMarble Hay Aged Oak Larch Walnut Chalk Granite PaintTeal PaintRed PaintBlue PaintGreen PaintGrey";
 const string Woods="Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Purpleheart Cypress Aged Plaster Lead";
 const string Cloths="Auto TileRed Purpleheart Plaster DaubYellow DaubOrange DaubGreen Andesite GreenMarble Shale PaintRed PaintOrange PaintYellow PaintGreen PaintTeal PaintBlue PaintPink";
 const string Metals="Auto Lead Steel Iron BlackBronze Bronze Copper Gold Plaster Walnut Oak Acacia PaintWhite";
 const string Glasses="Auto Glass Quartz VintageGlass SmokyGlass BlueGlass GreenGlass BrownGlass YellowGlass PinkGlass VioletGlass RedGlass";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size of the plan, %","Размер плана, %",100,70,160),Slider("storeys","Storeys of the main part (0: as the kind)","Этажей в главной части (0 — как у вида)",0,0,6),Slider("high","Height of the storeys, % (doors stay above a man's height)","Высота этажей, % (двери не ниже роста игрока)",100,80,150),Slider("row","Houses in a row","Домов в ряд",1,1,5),
  Menu("roof","Roof","Крыша",Roofs),Slider("pitch","Steepness of the roof, %","Крутизна крыши, %",100,40,200),Slider("eaves","Eaves, %","Свес крыши, %",100,0,250),Menu("tiles","Covering of the roof","Покрытие крыши",Tiles0),Menu("skin","Surface of the walls","Поверхность стен",Skins),
  Menu("pane","Windows","Окна",Panes),Menu("rim","Frames round the windows","Обрамление окон",Rims),Menu("shade","Shade of the windows","Защита окон от солнца",Shades),Slider("lit","Lit windows, %","Светящихся окон, %",0,0,100),Menu("doors","Doors (full and half size)","Двери (в полный рост и половину)",Doors0),Menu("rail","Railings","Перила",Rails),
  Menu("ground","Round the house","Вокруг дома",Grounds,1),Menu("things","Things round the house","Вещи вокруг дома",YesNo,2),Menu("ontop","Things on the roof","Вещи на крыше",YesNo),new ShapeParameter{Id="text",Label=Lang.L("Words on the sign","Надпись на вывеске"),Type=ParameterType.TextInput,Default=""},Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("wall","Walls","Стены",Some(Stones)),Menu("wall2","Second material of the walls","Второй материал стен",Some(Stones)),Menu("trim","Trim","Отделка",Some(Stones)),Menu("cover","Roof material","Материал крыши",Some(Covers)),Menu("frame","Window frames","Рамы окон",Some(Metals)),Menu("wood","Wood","Дерево",Some(Woods)),Menu("paving","Paving","Мощение",Some(Stones)),Menu("cloth","Cloth and shutters","Ткань и ставни",Some(Cloths)),Menu("glass","Glass","Стекло",Some(Glasses)),Check("mirror","Mirrored","Зеркально",false)};

 public GeneratedShape Generate(Dictionary<string,object>p)
 {
  var a=new Args(p,Parameters);var pen=new Pen(a["scale"]);int n=a["row"],at=0;for(int i=0;i<n;i++){var h=new Haus(a,pen,i);h.Plan();if(i>0)at+=h.Left;h.Go(at);at+=h.Right+h.Gap;if(i==n-1)h.Crumbs(pen.V(600,120,40,12));}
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
  // surface of the walls, windows, their frames, shade, railings, door, covering of the roof, terrace, colours of a row (0 none, 1 other plaster, 2 other bricks)
  /// <summary>How low the storeys of a kind may get, percent: its doors and eaves stay above the head of a player.</summary>
  static readonly int[]Low={80,80,80,90,85,85,85,80,80,80,85,80,90,95,80,85,95,90,80,80,80,80,80,85,80,85,80,85,80,80,80,90,80,90,85,85};
  static readonly string[]Usual={"0 0 0 0 5 3 5 1 1","0 4 1 0 4 2 0 1 0","12 2 0 0 6 1 0 1 1","0 0 0 0 3 3 5 0 0","0 4 0 0 4 2 5 0 0","6 0 0 0 3 2 5 0 0","0 0 0 0 4 3 5 1 0","0 3 0 0 4 3 5 1 1","13 0 0 0 4 2 5 1 1","3 0 0 0 4 3 1 1 1",
   "0 0 0 0 4 3 1 2 1","3 0 0 0 7 2 4 1 0","3 0 0 0 2 2 1 1 0","11 0 0 0 4 2 5 1 0","1 5 0 0 1 1 1 0 1","1 5 1 1 5 1 1 0 1","4 2 2 0 3 1 0 1 0","10 5 1 0 7 1 0 0 1","1 2 1 1 7 1 0 1 1","2 2 0 0 1 1 1 1 1",
   "0 1 0 1 1 0 0 1 1","0 0 0 0 3 0 5 2 1","15 4 0 0 4 3 5 1 0","0 0 0 0 7 0 2 2 0","0 5 0 0 7 1 4 1 0","0 0 0 3 2 2 5 2 0","4 1 4 0 1 1 0 0 2","1 2 5 0 7 1 3 0 1",
   "4 1 2 0 1 1 1 1 2","0 0 0 0 2 2 1 1 0","0 0 0 0 2 2 5 1 1","0 0 0 0 4 2 5 0 0","0 0 1 0 4 2 5 0 0","0 0 0 0 2 2 5 1 0","0 0 0 0 4 3 5 1 0","0 0 0 0 7 2 0 1 0"};
  static readonly string[]Blocks0={// walls | second | trim | roof | frames | wood | paving | cloth | glass
   "Plaster|Chalk|Plaster|Chalk|Oak|Pine|Limestone|Plaster|Glass","Plaster|DaubYellow|Plaster|PaintTeal|Lead|Oak|WhiteMarble|PaintTeal|BlueGlass","Limestone|LimeAged|LimeBricks|TileGray|Oak|Oak|LimeBricks|Purpleheart|Quartz","Plaster|DaubGreen|Plaster|Chalk|Lead|Oak|Granite|Andesite|SmokyGlass","Plaster|Travertine|Plaster|Chalk|Plaster|Oak|Travertine|Plaster|Glass","DaubLight|LimeCobble|DaubLight|DaubLight|TileRed|Walnut|Limestone|TileRed|Glass","Plaster|DaubAsh|Chalk|Granite|Lead|Oak|Granite|PaintRed|SmokyGlass","Plaster|DaubAsh|Plaster|Granite|Lead|Oak|Granite|Shale|SmokyGlass","Plaster|DaubPink|PaintTeal|Chalk|Plaster|Oak|WhiteMarble|PaintTeal|BlueGlass","Redwood|SandBricks|Plaster|Granite|Plaster|Walnut|Granite|PaintOrange|Glass",
   "Plaster|SandBricks|PaintOrange|Chalk|Plaster|Walnut|Travertine|PaintTeal|Glass","Larch|Walnut|Walnut|TileBrown|Walnut|Larch|GraniteCobble|TileRed|Glass","Lead|Larch|Lead|Lead|Lead|Larch|Granite|Andesite|SmokyGlass","PaintRed|PaintBlue|Lead|Granite|Lead|Larch|Granite|PaintYellow|Glass","Larch|Plaster|Plaster|Lead|Plaster|Larch|Granite|PaintGreen|Glass","Andesite|Plaster|Plaster|Steel|Plaster|Cypress|Limestone|Andesite|Glass","TanBrick|CreamBrick|Limestone|TileOrange|Walnut|Walnut|LimeBricks|DaubOrange|VintageGlass","DaubGreen|GraniteCobble|Plaster|TileBrown|Plaster|Walnut|GraniteCobble|TileRed|Quartz","DaubTan|RedBrick|Plaster|TileGray|Plaster|Oak|Granite|Shale|Quartz","Plaster|Limestone|Plaster|Lead|Lead|Oak|Limestone|Lead|SmokyGlass",
   "DaubYellow|Limestone|Limestone|TileRed|Walnut|Walnut|Limestone|DaubGreen|Quartz","PaintPink|PaintOrange|Plaster|Chalk|Walnut|Walnut|Claystone|PaintYellow|SmokyGlass","DaubAsh|Suevite|DaubAsh|Granite|Lead|Oak|Granite|Shale|SmokyGlass","Limestone|Walnut|Walnut|Hay|Walnut|Walnut|Travertine|Plaster|Glass","Plaster|DaubTan|Larch|TileGray|Oak|Oak|GraniteCobble|TileRed|Quartz","Plaster|Larch|Plaster|Granite|Lead|Larch|Travertine|Plaster|SmokyGlass","RedBrick|Plaster|Plaster|TileGray|Plaster|Walnut|Granite|Andesite|Quartz","DaubGreen|GraniteCobble|Plaster|TileRed|Plaster|Walnut|GraniteCobble|DaubYellow|Quartz",
   "OrangeBrick|Limestone|Plaster|TileBlack|Plaster|Oak|Granite|Andesite|Quartz","Plaster|Plaster|Plaster|Shale|Lead|Larch|Granite|Andesite|SmokyGlass","Plaster|Chalk|Plaster|Plaster|Lead|Pine|Limestone|PaintTeal|SmokyGlass","Plaster|Travertine|Plaster|Chalk|Lead|Oak|Travertine|Plaster|Glass","Plaster|GraniteCobble|Plaster|Chalk|Walnut|Oak|Granite|PaintOrange|Glass","Plaster|Chalk|Plaster|Chalk|Lead|Oak|Travertine|PaintTeal|Glass","DaubAsh|Plaster|Lead|Granite|Lead|Larch|Granite|Andesite|SmokyGlass","Plaster|Granite|Walnut|TileBlack|Walnut|Walnut|Granite|Andesite|Glass"};
  static readonly string[][]Rows0={new[]{"Plaster","DaubYellow","DaubPink","DaubLight","Andesite","DaubGreen","DaubOrange","Limestone"},new[]{"RedBrick","CreamBrick","BrownBrick","TanBrick","BlackBrick","OrangeBrick"}};
  int ground;bool things,ontop,pool;string sign;
  void Setup()
  {
   var u=Array.ConvertAll(Usual[kind].Split(' '),int.Parse);var b=Blocks0[kind].Split('|');string Id(string menu,int i)=>a.Text(menu)=="Auto"?b[i]:a.Text(menu);string w=Id("wall",0);if(no>0&&u[8]>0&&a.Text("wall")=="Auto"){var l=Rows0[u[8]-1];w=l[(Max(0,Array.IndexOf(l,w))+no*2+seed/13)%l.Length];}
   S=Ma(w);S2=Ma(Id("wall2",1));T=Ma(Id("trim",2));string r=Id("cover",3);R=Ma(r);R2=Ma(Kin(r,0));F=Ma(Id("frame",4));string d=Id("wood",5);W=Ma(d);W2=Ma(Kin(d,0));string pv=Id("paving",6);P=Ma(pv);P2=Ma(Kin(pv,0));string c=Id("cloth",7);C=Ma(c);C2=Ma(c=="Plaster"?"Andesite":"Plaster");G=Ma(Id("glass",8));S3=Like(S);M=Ma("Lead");L=Ma("Plaster");Fl=W;Wa=Ma("BlueGlass");Lt=Ma("YellowGlass");
   kx=a["size"]/100.0;ky=Max(a["high"],Low[kind])/100.0;skin=a["skin"]>0?a["skin"]-1:u[0];pane=a["pane"]>0?a["pane"]-1:u[1];rim=a["rim"]>0?a["rim"]-1:u[2];shade=a["shade"]>0?a["shade"]-1:u[3];rail=u[4];doorKind=u[5];tiles=a["tiles"]>0?a["tiles"]-1:u[6];ground=a["ground"]>0?a["ground"]-1:u[7];pool=ground==2;roofK=a["roof"];askRail=a["rail"];pitchK=a["pitch"];eaveK=a["eaves"];lit=a["lit"];doorsOpen=a["doors"]==0;inside=a["inside"]==0;roomsK=a["inside"]==2?3:a["inside"];things=a["things"]!=2;ontop=a["ontop"]!=2;sign=a.Text("text");
  }
  public int Left,Right,Gap;double w0=1,d0=1;
  /// <summary>What stands on a plot from the right edge x0 to the left edge x1.</summary>
  public void Plan()
  {
   Setup();switch(kind){case 0:Sea();break;case 1:Dive();break;case 2:Gables();break;case 3:Savoye();break;case 4:Pavilion();break;case 5:Falls();break;case 6:Stijl();break;case 7:Bauhaus();break;case 8:Liner();break;case 9:Mid();break;case 10:Butterfly();break;case 11:AFrame();break;case 12:Barn();break;case 13:Containers();break;case 14:Tiny();break;case 15:Beach();break;case 16:Prairie();break;case 17:Bungalow();break;case 18:Suburb();break;case 19:Farm();break;case 20:Villa();break;case 21:Mexico();break;case 22:Concrete();break;case 23:Tropic();break;case 24:Dome();break;case 25:Luxury();break;case 26:Town();break;case 27:Dacha();break;case 28:Cottage();break;case 29:GlassGable();break;case 30:OneSlab();break;case 31:Patio();break;case 32:Hill();break;case 33:Rondell();break;case 34:Slats();break;case 35:Huf();break;}
   if(kind!=1&&kind!=8)Tafel(all[0].x0/(double)U/kx+4,Min(-2.2,all[0].z0/(double)U/kx-3.2),sign);if(a["ontop"]==1)Dachzeug(all[^1].use=="-"?all[0]:all[^1]);Do(6,Rooms);int x0=int.MaxValue,x1=int.MinValue;foreach(var m in all){x0=Min(x0,m.x0);x1=Max(x1,m.x1);}Left=-Min(x0,plot0);Right=Max(x1,plot1);Gap=kind==26||kind==34?0:B(3);
  }
  int plot0=int.MaxValue,plot1=int.MinValue;
  void Lot(double x0,double x1){plot0=X(x0);plot1=X(x1);}
  public void Go(int at){g=home.At(at,0,0);for(int i=0;i<todo.Count;i++){}shift=at;foreach(var m in all)most=Max(most,m.Y1);most+=B(12);DoAll();}

  // ---- the kinds. x runs from the right hand of who looks at the front to the left hand, z from the front to the back ----
  void Sea()
  {
   var m=Bx(0,0,13,11,0,"3.9",0,-1,"LK");string st=St("3.7");Mass b,c;if(a["storeys"]==1){b=c=m;}else{var up=string.Join(" ",St("3.7 3.7").Split(' ')[1..]);b=Bx(0,3.2,7.4,11,m.Y1,up,0,-1,"BD");c=Bx(7.4,1,13,11,m.Y1,up,0,-1,"BW");}
   Fr(m,0,"x1 w2.6:0:2.9 . . e2.2:0:2.9 .5 w1.2");Fr(m,1,". g4 . g2 .");Fr(m,3,". n0.6 . w1.6 .");Fr(m,2,". w1.4 . W2.4 . w1.4 .");if(b!=m){Fr(b,0,". g4.4 .4");Fr(b,1,". g3 . w1.6 .");Fr(b,2,". w1.6*3 .");Fr(c,0,". g3 .");Fr(c,3,". w1.8:0.3:2.7*3.4 .");Fr(c,1,"-");Fr(c,2,". w1.4 .");Belt(m,m.Y1,B(0.7),V(8,4,1,1),T);Rail(0,0,7.4,3.2,m.Y1,"fr");Rail(7.4,0,13,1,m.Y1,"fl");}
   foreach(var q in b==m?new[]{m}:new[]{b,c})Kranz(q);if(b!=m&&Q<3)Post(0.4,0.4,0,m.Y1+B(2),0.8,S);if(b!=m)for(int i=0;i<2;i++){int y=b.ys[1]-B(0.75)-i*V(8,4,1,1);Deck(0.6-i*0.2,1.4+i*0.7,6.8-i*0.2,3.2,y,V(5,3,1,1));}
   Sockel(m,0.6,S2);if(things){Stuhl(9.4,-3.2);Stuhl(11,-3.2);Kuebel(6.4,-0.9);}Garten(-3,-5,14,0,13);
  }
  /// <summary>The cornice of the white villa: a slab standing out over the walls and a lower block on it.</summary>
  void Kranz(Mass m){if(roofK>0){Dach(m,1,0.5,0.6);return;}int o=Max(1,(int)(V(9,5,2,1)*eaveK/100.0)),h1=B(0.5),h2=B(0.9);if(eaveK==0)o=0;Do(2,()=>{int y=m.Y1;for(int x=m.x0-o;x<m.x1+o;x++)for(int z=m.z0-o;z<m.z1+o;z++)if(!Inside(m,x,z,y+1)){int e=Min(Min(x-m.x0+o,m.x1+o-1-x),Min(z-m.z0+o,m.z1+o-1-z));foreach(var q in all)if(q!=m&&q.low==m.low)e=Max(e,Min(Min(x-q.x0+o,q.x1+o-1-x),Min(z-q.z0+o,q.z1+o-1-z)));g.Box(x,y-V(3,2,0,0),z,x+1,y+h1,z+1,T);if(e>=o+V(9,5,2,1)){g.Box(x,y+h1,z,x+1,y+h2+h1-1,z+1,S);g.Set(x,y+h1+h2-1,z,R);}}});}
  void Dive()
  {
   var m=Bx(0,0,17,18,0,"4.6",0,-1,"SS");string up=a["storeys"]>1?string.Join(" ",St("3.6 3.6").Split(' ')[1..]):"3.6";Ecken(m,Max(1,B(1.1)),V(3,2,1,0),W);Fr(m,0,"x1.2 .4 q4:0.7:2.9 . D2.6:0:2.9 . q4:0.7:2.9 .4 x1.2");Fr(m,1,". h2*5 .");Fr(m,3,". h2*5 .");Fr(m,2,". d1.2 . w2*5 .");int yt=m.Y1+B(0.6),o=1;byte s3=S2;
   Do(5,()=>{int e=B(1.2),th=B(1.9);for(int s=0;s<4;s++){var w=Face(g,m.x0-e,m.z0-e,m.x1+e,m.z1+e,s);int n=m.Long(s)+2*e;w.Box(0,yt-th,0,n,yt,V(6,3,1,1),s3);if(Q<2){w.Box(0,yt-V(2,1,0,0),-1,n,yt,0,T);w.Box(0,yt-th,-1,n,yt-th+V(2,1,0,0),0,T);}}g.Box(m.x0-e,yt-th,m.z0-e,m.x1+e,yt-th+Slab,m.z0,S);g.Box(m.x0-e,yt-th,m.z1,m.x1+e,yt-th+Slab,m.z1+e,S);g.Box(m.x0-e,yt-th,m.z0,m.x0,yt-th+Slab,m.z1,S);g.Box(m.x1,yt-th,m.z0,m.x1+e,yt-th+Slab,m.z1,S);int ti=V(6,3,1,1);g.Box(m.x0-e+ti,yt-B(0.9),m.z0-e+ti,m.x1+e-ti,yt-B(0.6),m.z1+e-ti,P);});
   if(a["storeys"]!=1){var b=Bx(2.6,4,14.4,15.4,m.Y1,up,0,-1,"LB");var c=Bx(4.6,1.8,10.8,4,m.Y1,up,0,-1,"L");b.loft="o";c.loft="-";foreach(var q in new[]{b,c}){Ecken(q,Max(1,B(0.9)),V(3,2,1,0),W);Dach(q,5,0.55,0.8);}Fr(b,0,"x1.1 . w1.6 . x6.2 . w1.2 . x1.1");Rahm(b);Fr(b,1,"x1 . r3 . w1.4 . x1");Fr(b,3,"x1 . w1.4 . r3 . x1");Fr(b,2,"x1 . w1.6*3 . x1");Fr(c,0,kx<0.9?"x0.8 . g2.4 . x0.8":"x1 .4 w1:0.6:2.7 . g2.4 . w1:0.6:2.7 .4 x1");Fr(c,1,". w1.2 .");Fr(c,3,". w1.2 .");}else Dach(m,1,0.5,0);
   Rail1(m.x0-B(1.2),m.z0-B(1.2),m.x1+B(1.2),m.z1+B(1.2),yt,"fblr",4);double px=8.5;foreach(double s in new[]{px-2.5,px+2.5}){Post(s,-1.9,0,B(1.2),1.1,T,true);Post(s,-1.9,B(1.2),B(3.3),0.8,W,true);}var h=new Mass{x0=X(px)-B(3),x1=X(px)+B(3),z0=-B(2.4),z1=0,low=B(3.3),th=Wall0,wall=T,hollow=false,ys=new[]{B(3.3)-V(5,3,1,1),B(3.3)},no=90};Platte1(h.x0,h.z0,h.x1,0,B(3.3),V(5,3,1,1),T);int rk=roofK;roofK=0;Do(5,()=>{int x0=h.x0-V(4,2,1,0),x1=h.x1+V(4,2,1,0),z0=h.z0-V(4,2,1,0);Cover(null,x0,z0,x1,0,(x,z)=>B(3.3)+Min(B(0.55),(int)Round(0.5*V(4,2,1,1)*(Min(Min(x-x0,x1-1-x),z-z0)/V(4,2,1,1)+1))),V(3,2,1,1),R,T,1);});roofK=rk;
   Schild(m,0,px,yt-B(0.95),sign==""?"GRAND BLUE":sign,12,B(1.2),true);if(things){Flaschen(3.4,-3.4);Masken(13.2,-3.2);}Garten(-1,-5,18,0,19);
  }
  void Rahm(Mass m){}
  void Gables()
  {
   string st=St("3.5 3.3");var m=Bx(9,2.5,18,15,0,st,0,-1,"LBD");var f=Bx(3,0,9,9,0,st,0,-1,"KB");var l=Bx(9,0,13,2.5,0,st,0,-1,"L");var k=Bx(0,4,3,12,0,"3",0,-1,"W");var b=Bx(3,9,9,14,0,"3.2",0,-1,"K");m.loft="BA";l.loft="-";Dach(m,4,1.05,0.6,0.6);Dach(f,4,1.05,0.6,0.6,0,0,0.6,0);Dach(l,4,1.05,0.5,0.5,0,0,0.6,0);Dach(k,17,0.5,0.5,0.4);Dach(b,7,0.55,0.5,0.3);
   Fr(m,0,"-",". x4 . w1.4 .");Fr(m,3,". W1.4 . w2.2 . d1.2 .",". w1.2*3 .");Fr(m,2,". e2.2 . w2 .",". w2.4 .");Fr(f,0,". W2.6 .",". w2.6 .");Fr(f,1,". x3 . w1.2 .",". w1.6 .");Fr(l,0,". a1.8:0:2.8 .",". a1.6:0:2.5 .");Fr(l,3,"-",". w1.2 .");Fr(k,0,". d1.2 .");Fr(k,1,". w1.2*3 .");Fr(b,2,". w2 .");Fr(b,1,"-");Giebel(m,0,"a1.6");Giebel(m,2,"a2.2");Giebel(f,0,"a2.2");Giebel(l,0,"a1.1");
   Erker(m,0,15.6,1,2.6);if(m.N>1){int y=l.ys[1];Platte(8.8,-1.4,13.2,0,y,V(6,3,1,1),T);Rail(8.8,-1.4,13.2,0,y,"flr",6);foreach(double x in new[]{9.4,12.6})Post(x,-1,0,y,0.5,T,true);}Schorn(11.4,9.6,1.4,1,1.4,S2);Schorn(7.6,11.6,1,0.9,2.4,S2);if(things){Kuebel(8.4,-0.9);Kuebel(13.8,-0.9);Bank(5.2,-1.4);}Garten(0,-5,18,0,16);
  }
  /// <summary>The white house on posts after its real plan: a half circle of glass below, a box with the rooms round a garden open to the sky, a ramp in the middle that goes on to the roof, a curved screen up there.</summary>
  void Savoye()
  {
   int y=B(2.9*ky),rw=B(1.25),sp=V(3,2,1,1),la=B(1.25),pt=V(3,2,1,1),pa=V(14,7,3,2),wt=V(4,2,1,1);bool deck=roofK<3;double kw=kx<1?Max(0.75,kx):1+(kx-1)*0.35;string Band(double l)=>".1 r"+Max(2,(l*kx-1.4)/kw).ToString("0.##",System.Globalization.CultureInfo.InvariantCulture)+":1:2.2 .1";
   var m=Bx(0,0,18,20,y,St("3.5"),0,-1,"-");var u=Bx(3.1,10.5,14.9,18.9,0,"2.9",S2,Sk(0),"-");for(int s0=0;s0<4;s0++)Fr(m,s0,Band(s0%2==0?18:20));Fr(u,1,". G4.4:0:2.4 .");Fr(u,3,". d1.05 . r2.4 . r2.4 .");Fr(u,2,". d1.1 . r2.4*3 .");
   byte s=S;for(int i=0;i<5;i++)for(int j=0;j<5;j++)if(i%4==0||j%4==0)Post(0.6+i*4.2,1.2+j*4.4,0,y-Slab,0.45,s,true);if(Q<3)Belt(m,m.low+V(3,2,1,1),V(3,2,1,1),V(1,1,0,0),T);Dach(m,1,0.5,0,-1,0,0,0.5);
   int cx=X(9),cz=X(10.5),rr=X(5.9),rx0=X(7.25),rx1=rx0+2*rw+sp,xg=rx0+rw,zf=X(7.35),zb=X(16.9),zl=zb-la,sx=X(14.7),sz=X(8.1),tz=X(5.7),tw=X(14.6),top=m.N-1,yt=m.ys[top],yc=m.Y1-Slab,yr=m.Y1;bool well=sx-Kd+2*wt-wt>=rx1+pt&&Q<3;
   Do(1,()=>
   {
    g.Box(m.x0,y-Slab,m.z0,m.x1,y,m.z1,S);if(Q<2)g.Box(m.x0+m.th,y-1,m.z0+m.th,m.x1-m.th,y,m.z1-m.th,Fl);
    for(int x=cx-rr;x<cx+rr;x++)for(int z=cz-rr;z<cz+u.th;z++){double dx=x+0.5-cx,dz=Min(0,z+0.5-cz),d=Sqrt(dx*dx+dz*dz);if(d>=rr)continue;g.Box(x,0,z,x+1,Slab,z+1,P);if(d<rr-V(4,2,1,1)||z>=cz)continue;double k=Atan2(dx,-dz)*rr/B(0.75)+0.5,e=(k-Floor(k))*B(0.75);bool bar=e<V(2,1,1,1)&&Q<3,gate=Q<2&&doorsOpen&&Abs(dx)<B(0.85),pane0=d>=rr-V(3,2,1,1)&&d<rr-V(2,1,0,0);int y0=Slab,y1=y-Slab;if(gate){g.Box(x,y0+B(2.25),z,x+1,y0+B(2.25)+V(2,1,1,1),z+1,F);y0+=B(2.25)+V(2,1,1,1);}else g.Box(x,y0,z,x+1,y0+V(2,1,0,0),z+1,F);if(bar)g.Box(x,y0,z,x+1,y1,z+1,F);else if(pane0)g.Box(x,y0+(gate?0:V(2,1,0,0)),z,x+1,y1,z+1,G);g.Box(x,y1-V(2,1,0,0),z,x+1,y1,z+1,F);}
   });
   Do(4,()=>g.Box(u.x0+u.th,Slab,u.z0,u.x1-u.th,y-Slab,u.z0+u.th,0));
   // the garden in the upper storey and the little terrace of the kitchen: no roof, no glass, walls of their own round them
   if(deck)Do(5,()=>
   {
    int hi=yc-yt;void Mauer(Pen w,int n,string word){w.Box(0,yt,0,n,yc,wt,S);int d=V(2,1,0,0),h=Min(B(2.3),hi-V(4,2,1,1));if(word=="g"){w.Box(0,yt,0,n,yc,wt,0);Glas(w,0,n,yt,yc,d,G,0,1.35);if(Q<2&&doorsOpen)Schiebe(w,0,n,yt,yc,d,wt,1.35,G);}else if(word!=""&&Q<3){int a0=word=="d"?n/2-B(0.5):n/6,a1=word=="d"?n/2+B(0.5):n-n/6,lo=word=="d"?0:B(0.9);w.Box(a0,yt+lo,0,a1,yt+h,wt,0);if(word!="d"||Q>1||!doorsOpen)Glas(w,a0,a1,yt+lo,yt+h,d,G,0,1.2);else if(Q<2){w.Box(a0-1,yt,d,a0,yt+h+1,d+1,F);w.Box(a1,yt,d,a1+1,yt+h+1,d+1,F);w.Box(a0,yt+h,d,a1,yt+h+1,d+1,F);}}}
    int x0=m.x0+m.th,x1=m.x1-m.th,z1=m.z1-m.th,o=wt/2,x4=X(4.5),z8=X(8.2);foreach(var(a,b,c,d)in new[]{(x0,tz,rx0-pt,tw),(x0,tw,x4,z1),(xg-rw,tz,xg,zf),(sx,tz,x1,z8)})for(int x=a;x<c;x++)for(int z=b;z<d;z++)g.Set(x,yt-1,z,Q<2&&((x-x0)%B(1.2)==0||(z-tz)%B(1.2)==0)?P2:P);
    void Offen0(int a,int b,int c,int d){for(int x=a;x<c;x++)for(int z=b;z<d;z++)for(int q=yt+V(4,2,1,1);q<yc;q++){byte v=g.Get(x,q,z);if(v==G||v==F||v==Lt)g.Set(x,q,z,0);}}Offen0(m.x0-1,tz+o,x0,z1);Offen0(m.x0-1,z1,x4-o,m.z1+1);Offen0(x1,tz+o,m.x1+1,z8-o);
    g.Box(x0,yr-Slab,tz+o,rx0-pt,yr,tw-o,0);g.Box(sx+o,yr-Slab,tz+o,x1,yr,z8-o,0);Mauer(g.At(x4+o,0,tw-o),rx0-pt-x4-o,"w");Mauer(g.At(x4-o,0,z1,1),z1-tw+o,"d");Mauer(g.At(xg,0,tz+o,2),xg-x0,"g");Mauer(g.At(xg-wt+sp,0,zf,1),zf-tz-o,"d");Mauer(g.At(x1,0,tz+o,2),x1-sx+o,"d");Mauer(g.At(sx+o,0,tz+o,3),z8-tz-2*o,"");Mauer(g.At(sx-o,0,z8-o),x1-sx+o,"w");
    foreach(var(a,b,c,d)in new[]{(x0,tz+o-pt,rx0-pt,tz+o),(x0,tw-o,rx0-pt,tw-o+pt),(sx+o-pt,tz+o-pt,x1,tz+o),(sx+o-pt,z8-o,x1,z8-o+pt),(sx+o-pt,tz+o,sx+o,z8-o)})g.Box(a,yr-1,b,c,yr+B(0.5),d,S);
   });
   // the ramp: two runs side by side for every storey, the last pair in the open
   Do(5,()=>
   {
    if(Q>2&&!deck)return;var lv=new List<int>{Slab};foreach(int q in m.ys)lv.Add(q);if(!deck)lv.RemoveAt(lv.Count-1);for(int k=1;k<lv.Count;k++)g.Box(rx0,lv[k]-Slab,zf,rx1,lv[k]+(k==lv.Count-1&&deck?1:0),zb,0);
    for(int k=0;k+1<lv.Count;k++)
    {
     bool open=k==lv.Count-2&&deck;if(Q>1&&!open)continue;int a0=lv[k],b0=lv[k+1],mid=(a0+b0)/2,ceil=open?yr:b0-Slab;for(int z=zf;z<zl;z++)
     {
      double t=(z+0.5-zf)/(zl-zf);int r=a0+(int)(t*(mid-a0)),l=b0-(int)(t*(b0-mid));g.Box(rx0,Max(0,r-wt),z,xg,r,z+1,P);g.Box(xg+sp,l-wt,z,rx1,l,z+1,P);g.Box(xg,r-wt,z,xg+sp,r+pa,z+1,S);g.Box(xg,l-wt,z,xg+sp,l+pa,z+1,S);
      if(open){for(int q=r+pa;q<l-wt;q++)g.Set(xg+sp/2,q,z,Q<2&&(z-zf)%B(1.2)<V(2,1,1,1)?F:G);g.Box(rx0-pt,a0-1,z,rx0,r+pa,z+1,S);g.Box(rx1,a0,z,rx1+pt,yr+pa,z+1,S);}
      else if(k>0){g.Box(rx0-pt,a0,z,rx0,ceil,z+1,L);g.Box(rx1,a0,z,rx1+pt,ceil,z+1,L);}
      else{bool hall=z<cz;g.Box(rx0-pt,hall?r-1:a0,z,rx0,hall?r+pa:ceil,z+1,hall?S:L);if(hall)g.Box(rx1,l-wt,z,rx1+pt,Min(ceil,l+pa),z+1,S);else g.Box(rx1,a0,z,rx1+pt,ceil,z+1,L);}
     }
     g.Box(rx0,mid-wt,zl,rx1,mid,zb,P);int y1=open?yr+pa:ceil;g.Box(rx0-pt,a0,zl,rx0,open?mid+pa:y1,zb+pt,open?S:L);g.Box(rx1,a0,zl,rx1+pt,y1,zb+pt,open?S:L);g.Box(rx0-pt,a0,zb,rx1+pt,y1,zb+pt,open?S:L);
    }
   });
   if(well)Do(5,()=>// the stairs beside it, with a round house of their own on the roof
   {
    var w=g.At(sx,0,sz,3);int wd=B(2.2),len=Kd-2*wt;if(Q<2){var lv=new List<int>{Slab};foreach(int q in m.ys)lv.Add(q);if(!deck)lv.RemoveAt(lv.Count-1);for(int k=0;k+1<lv.Count;k++){Podest(w,0,0,lv[k],lv[k+1],false,P,k==lv.Count-2);int hi=k==lv.Count-2&&deck?yr:lv[k+1]-Slab;foreach(int x in new[]{-wt,wd})w.Box(x,lv[k],B(1.1),x+wt,hi,len,L);}}if(!deck)return;
    int h=yr+B(2.35),r1=wd/2+wt,mx=sx-len+r1-wt/2,mz=sz+wd/2;for(int x=mx-r1;x<sx+wt;x++)for(int z=mz-r1;z<mz+r1;z++){double e=x<mx?r1-Sqrt(Sq(x+0.5-mx)+Sq(z+0.5-mz)):Min(Min(z-mz+r1,mz+r1-1-z),sx+wt-1-x);if(e<0)continue;if(e<wt)g.Box(x,yr-1,z,x+1,h,z+1,S);g.Box(x,h,z,x+1,h+V(4,2,1,1),z+1,S);}g.Box(sx-B(1.05),yr,sz-wt,sx-B(0.05),yr+B(2.1),sz,0);if(Q>0)g.Box(sx-B(1.05),yr,sz-V(2,1,1,1),sx-B(0.05),yr+B(2.1),sz,Q>1?F:(byte)0);g.Box(sx,yr+B(1.2),mz-B(0.4),sx+wt,yr+B(1.8),mz+B(0.4),0);g.Box(sx+wt/2,yr+B(1.2),mz-B(0.4),sx+wt/2+1,yr+B(1.8),mz+B(0.4),G);
   });
   if(deck)Do(5,()=>// the screen on the roof: a wide bend round the sun deck, a window on the axis of the ramp, a hook
   {
    int h=yr+B(2.3),t=V(5,3,1,1),zw=X(1.7);void Arc(double ax,double az,double r,double a0,double a1){double r0=X(r);for(int x=(int)(X(ax)-r0)-1;x<=X(ax)+r0;x++)for(int z=(int)(X(az)-r0)-1;z<=X(az)+r0;z++){double dx=x+0.5-X(ax),dz=z+0.5-X(az),d=Sqrt(dx*dx+dz*dz),q=Atan2(dx,-dz)/PI*180;if(q<-179)q+=360;if(d<r0&&d>=r0-t&&q>=a0&&q<=a1)g.Box(x,yr-1,z,x+1,h,z+1,S);}}
    Arc(13.6,4.7,3,-2,146);Arc(5.3,3.5,1.8,-178,2);g.Box(X(5.3),yr-1,X(4.7)-X(3),X(13.6),h,X(4.7)-X(3)+t,S);zw=X(4.7)-X(3);int c=(xg+sp+rx1)/2,hw=B(0.95);g.Box(c-hw,yr+B(0.8),zw,c+hw,yr+B(1.9),zw+t,0);if(Q<3){g.Box(c-hw-V(2,1,1,0),yr+B(0.65),zw+t,c+hw+V(2,1,1,0),yr+B(0.65)+V(2,1,1,1),zw+t+B(0.6),S);foreach(int e in new[]{c-hw+1,c+hw-1-V(2,1,1,1)})g.Box(e,yr,zw+t+B(0.35),e+V(2,1,1,1),yr+B(0.65),zw+t+B(0.35)+V(2,1,1,1),M);}
   });
   if(ontop&&deck){Stuhl(12.4,4.6,yr);Stuhl(14.4,4.4,yr);}
   Do(6,()=>
   {
    if(Q>1||roomsK>1)return;Kern own=null;kerne=new List<Kern>();_=own;void Raeume(int lev,int h,string s0,double x0,double z0,double x1,double z1,int fx,int fz){py=lev;ph=h;Flut(fx,fz);Etage(s0,new Blatt{x0=X(x0)+wt*2,z0=X(z0)+wt*2,x1=X(x1)-wt*2,z1=X(z1)-wt*2},lev);}
    Raeume(Slab,y-2*Slab,$"z10.8(c,x{N0(rx0 - pt)}(G,x{N0(rx1 + pt)}(k,z14.4~(B,x12.2(W,B)))))",3.1,4.2,14.9,18.9,cx,X(6));for(int i=0;i<m.N;i++){bool up=i==top&&deck;string stair=well?"z8(c,z10.5(x13.5(k,c),x13.4(z13.4(W,O),c)))":"x13.4(z7.3(c,z10.4(W,z13.4(O,O))),c)";Raeume(m.ys[i],m.ys[i+1]-Slab-m.ys[i],$"z5.7(x13.3~(L,K),x{N0(rx0 - pt)}("+(up?"z14.6(n,x4.5(n,O))":"z10~(D,z14.6~(O,B))")+$",x14.7(z16.9(x{N0(rx1 + pt)}(z7.3(c,k),{stair}),B),{(up ? "z8.2(n,z13.4~(B,B))" : "z9.5~(B,z14~(B,B))")})))",0,0,18,20,X(11.6),X(6.6));}
   });
   if(things)Kuebel(6.4,2.6);Garten(-1,-4,19,0,21,false);
  }
  /// <summary>A place in voxels as a number for a line of rooms.</summary>
  string N0(int x)=>(x/kx/U).ToString("0.####",System.Globalization.CultureInfo.InvariantCulture);
  void Pavilion()
  {
   int y=B(1.2);var m=Bx(0,2,17,9,y,St("3.2"),0,0,"O");m.th=V(3,2,1,1);foreach(int s in new[]{0,1,2,3})Fr(m,s,s%2==0?".2 g16.4:0:9 .2":".2 g6.4:0:9 .2");byte wh=M=S;int yr=m.Y1;Platte(-3.4,1.4,17.6,9.6,y,V(8,4,1,1),P,T);Platte(-0.6,1.4,17.6,9.6,yr+V(8,4,1,1),V(8,4,1,1),R,T);Platte(-9,-4.6,4,1.4,y-B(0.6),V(6,3,1,1),P,T);foreach(double z in new[]{1.4,9.6})for(int i=0;i<4;i++)Post(0.4+i*5.4,z,0,yr,0.4,wh);foreach(double x in new[]{-8.6,-3,3.4})foreach(double z in new[]{-4.4,1})Post(x,z,0,y-B(0.6),0.35,wh);
   Stufen(-2,-4.6,0,3.4,y-B(0.6),0,P);Stufen(0.8,1.4,0,3,y,y-B(0.6),P);Rail(-9,-4.6,4,1.4,y-B(0.6),"?flr");if(roofK>0)Dach(m,1,0.3,0.8);Do(5,()=>{if(Inside(null,X(9),X(5.6),y+4)&&inside){g.Box(X(6),y,X(4.6),X(12),yr-Slab,X(4.6)+V(4,2,1,1),W);g.Box(X(6),y,X(6.6),X(12),yr-Slab,X(6.6)+V(4,2,1,1),W);}});if(things){Stuhl(-6.4,-2,y-B(0.6));Stuhl(-4.4,-2.4,y-B(0.6));}Lot(-9.2,17.8);if(ground>0)Garten(-9,-7,18,0,10,false);
  }
  void Falls()
  {
   int y1=B(2.4);byte st=S2,pl=S;Fels(-7,-7.5,17.5,16,2.2);string up="3.1";var t=Bx(5,6.5,8.6,10,0,"2.4 3.1 3.1 3.6 1.6",st,Sk(6),"-");var m=Bx(-0.5,2.5,13.5,12,y1,"3.1",pl,Sk(0),"LKO");var b=Bx(2,5,12.7,12,m.Y1,up,pl,Sk(0),"BWB");b.wand=3;var c=Bx(4,6.6,11,11.6,b.Y1,a["storeys"]>0?string.Join(" ",St("3.1").Split(' ')):"3.1",pl,Sk(0),"B");Fr(m,0,"g6 .2 g4 .2 x3.6");Fr(m,1,".3 g5 .3");Fr(m,3,".5 g1.3*3 . w1.2 .");Fr(m,2,". d1.2 . w1.4*3 .");Fr(b,0,"g4.4 . x3.6 . g2");Fr(b,1,". g3.6 .");Fr(b,3,". g3 . w1.4 .");Fr(b,2,". w1.4*3 .");Fr(c,0,"g2.4 . x3.4");Fr(c,1,". g3 .");Fr(c,3,". w1.4*2.6 .");Fr(c,2,". w1.4*3 .");
   int k=V(6,3,1,1);Platte(-5.5,-2.4,14.6,12.4,y1,k,P,pl,1);Rail(-5.5,-2.4,14.6,12.4,y1,"flr",3);Platte(-1.8,-6.4,6.6,5,m.Y1,k,P,pl,1);Rail(-1.8,-6.4,6.6,5,m.Y1,"flr",3);Platte(-0.8,5,13.8,12.6,m.Y1,k,P,pl,1);Platte(6.6,1.4,14.6,5,m.Y1,k,P,pl,1);Rail(6.6,1.4,14.6,5,m.Y1,"fl",3);Platte(2.6,2.2,13.4,13,b.Y1,k,P,pl,1);Rail(2.6,2.2,13.4,6.6,b.Y1,"flr",3);Platte(3,5.6,12,12.6,c.Y1+k,k,R,pl,5);Platte(4.8,6.3,8.8,10.2,t.Y1+V(5,3,1,1),V(5,3,1,1),pl);if(roofK>0)Dach(c,2,0.3,0.8);byte s0=S;Do(5,()=>{int yb=B(1),z=X(-6.4);for(int i=0;i<V(5,5,4,3);i++){int yy=yb+(y1-k-yb)*i/V(5,5,4,3);g.Box(X(8.6),yy,X(-2.4)+i*B(0.55),X(8.6)+B(1.6),yy+V(2,1,1,1),X(-2.4)+i*B(0.55)+B(0.5),pl);foreach(int e in new[]{0,B(1.6)-V(1,1,1,1)})g.Box(X(8.6)+e,yy,X(-2.4)+i*B(0.55),X(8.6)+e+V(1,1,1,1),y1-k,X(-2.4)+i*B(0.55)+V(1,1,1,1),M);}});
   if(things){Stuhl(-3.6,1,y1);Stuhl(1.6,-4.2,m.Y1);Stuhl(3.4,-4.6,m.Y1);}Lot(-7.4,17.8);
  }
  void Stijl()
  {
   string st=St("3.2 3.1");var m=Bx(0,1.2,8.4,9.6,0,st,0,-1,"LKB");int y1=m.ys[Min(1,m.N)],yt=m.Y1,th=V(6,3,1,1),k=V(6,3,1,1);byte red=Ma("PaintRed"),blue=Ma("PaintBlue"),yel=Ma("PaintYellow"),grey=S2;Fr(m,0,"g3 .3 w1.6 . d1.1","x2.6 . g4.2:0.4:9");Fr(m,1,". r2.6 . w1.2 .",".2 g3.4:0.6:9 . W1 .");Fr(m,3,". W1.4 . q2.4 .",". r3 . w1.2 .");Fr(m,2,". d1.1 . w2 .",". r3 .");
   Do(5,()=>{void Bl(double ax,double ay,double az,double bx,double by,double bz,byte c){int x0=X(ax),z0=X(az),y0=(int)Round(ay*U*ky);g.Box(x0,y0,z0,Max(x0+1,X(bx)),Max(y0+1,(int)Round(by*U*ky)),Max(z0+1,X(bz)),c);}double h=(yt/(double)U)/ky,t1=th/(double)U/ky,tp=th/(double)U/kx;for(int i=1;i<=m.N;i++){double y=m.ys[i]/(double)U/ky;Bl(-1.8,y-t1,-0.8,5.8,y,1.2,i%2==1?S:grey);Bl(5.8,y-t1,-0.2,9.9,y,1.2,i%2==1?grey:S);Bl(-1.6,y-t1,1.2,0,y,7.2,S);Bl(8.4,y-t1,3.4,9.8,y,8.8,grey);}Bl(5.8,0,-0.9,5.8+tp,h*0.82,1.2,S);Bl(8.4,0.4,3,8.4+tp,h+0.6,9.9,S);Bl(-0.3-tp,h*0.36,4.4,-0.3,h+0.5,9.9,grey);Bl(2.4,0,1.2-3*tp,2.4+3.2,1.0,1.2-2*tp,grey);double p=V(3,2,1,1)/(double)U/kx;Bl(-1.7,0,-0.7,-1.7+p,h,-0.7+p,red);Bl(9.6,0,0,9.6+p,h+0.4,p,yel);Bl(6.8,h*0.46,-0.1,6.8+p,h+0.5,-0.1+p,blue);Bl(-1.4,h*0.5,6.6,-1.4+p,h+0.3,6.6+p,blue);});
   if(m.N>1)Rail(-1.8,-0.8,5.8,1.2,y1,"fr",4);Dach(m,2,0.3,0.35);if(ontop&&roofK<3){int y=m.Y1;Do(5,()=>{g.Box(X(3),y,X(4.4),X(5.4),y+B(1.1),X(6.6),G);g.Box(X(3)-1,y+B(1.1),X(4.4)-1,X(5.4)+1,y+B(1.1)+V(3,2,1,1),X(6.6)+1,grey);});}if(things){byte c0=C;Bank(3.4,-2.4);}Garten(-2,-4,10,0,10);
  }
  void Bauhaus()
  {
   var m=Bx(0,3,8,12.4,0,St("3.2 3.6"),0,-1,"LB");var c=Bx(8,0,13.4,10,0,St("3.2 3.2"),0,-1,"KB");var l=Bx(2,12.4,10,15.4,0,"3",0,-1,"W");Fr(m,0,"r4.6 . e1.4 .",". g4.8:0.4:9 .4 n0.8 .4");Fr(m,1,". r3.4 . w1.2 .",". r3 . w1.2 .");Fr(m,2,"-",". r4 .");Fr(c,0,". r3.6 .",". r3.6 .");Fr(c,3,". r2.4 . r2.4 .",". n0.9 . r2.4 .");Fr(c,2,". d1.1 .",". w1.4 .");Fr(l,2,". r4 .");Fr(l,1,". w1.2 .");Fr(l,3,". g2 .");
   foreach(var q in new[]{m,c,l})Dach(q,1,0.5,0,-1,0,0,0.45);if(m.N>1){Platte(-1.4,1.4,2.8,3,m.ys[1],V(5,3,1,1),S);Platte(-1.4,3,0,6.4,m.ys[1],V(5,3,1,1),S);Rail(-1.4,1.4,2.8,3,m.ys[1],"fl",4);Rail(-1.4,1.4,0,6.4,m.ys[1],"rb",4);Do(5,()=>{var w=Of(m,1);for(int x=V(4,2,1,1);x<m.Long(1)-B(6.4);x++){}});}if(c.N>1){Platte(13.4,5.4,15,9,c.ys[1],V(5,3,1,1),S);Rail(13.4,5.4,15,9,c.ys[1],"flb",4);}
   Platte(3.6,1.2,7.6,3,B(2.7),V(5,3,1,1),T);Post(7.3,1.5,0,B(2.6),0.2,M,true);if(m.N>1)Rail(2,12.4,10,15.4,l.Y1,"brl",4);foreach(var q in new[]{m,c,l})Sockel(q,0.3,S2,true);if(things){Bank(10.6,-1.6);Kuebel(8.4,-0.8);}Garten(-2,-4,15,0,16);
  }
  void Liner()
  {
   string st=St("3.4 3.2");var m=Bx(4.4,1.4,16,10,0,st,0,-1,"LKB");double r=4.3;int cx=X(4.4),cz=X(1.4)+B(r),rv=B(r);var ys=m.ys;int yt=m.Y1;byte s=S;Fr(m,0,"w1.6 . o1.2 . e1.8 . o1.2 .",". r3.4 . o1.2 . r3 .");Fr(m,3,". r3 . w1.4 .",". r3 . w1.4 .");Fr(m,2,". w1.4*3 . d1.1 .",". w1.6*3 .");
   Do(1,()=>{Drum(g,cx,cz,0,yt,rv,Wall0,0,s);for(int x=cx-Wall0;x<cx+rv;x++)for(int z=cz-rv+Wall0;z<cz+rv-Wall0;z++)if(x>=cx&&!m.In(x,z)){}for(int i=0;i<=m.N;i++)Drum(g,cx,cz,ys[i]-Slab,ys[i],i==m.N?rv:rv-Wall0,0,0,i==m.N?s:Fl);g.Box(cx,0,cz-rv,cx+rv+1,yt,cz+rv+1,0);Shell(g,m.x0,m.z0,m.x1,m.z1,0,yt,m.th,s);for(int i=0;i<=m.N;i++){int e=i==m.N?0:m.th;g.Box(m.x0+e,ys[i]-Slab,m.z0+e,m.x1-e,ys[i],m.z1-e,i==m.N?s:Fl);}if(Q<2)for(int i=0;i<m.N;i++){g.Box(m.x0,ys[i],cz-B(1.2),m.x0+m.th,ys[i]+B(2.2),cz+B(1.2),0);foreach(double q in new[]{-0.6,0.6,1.4})foreach(double q2 in new[]{-0.6,0.6})ways.Add((m.x0+B(q)+shift,cz+B(q2),ys[i]));}});
   Do(4,()=>{for(int i=0;i<m.N;i++){int y0=ys[i]+B(1),y1=ys[i]+B(2.2),d=V(3,2,1,0);Rund0((dx,dz,q,an)=>{if(dx>0||Abs(an)<14&&false)return;if(an<-166||an>-14)return;int x=cx+(int)Floor(dx),z=cz+(int)Floor(dz);bool post=Abs((an+180)%22-11)>10.2&&Q<3;if(q>=rv-Wall0)for(int y=y0;y<y1;y++){bool f=Q<2&&(y==y0||y==y1-1)||post;if(q>=rv-d)g.Set(x,y,z,0);else if(q>=rv-d-1-(f?1:0))g.Set(x,y,z,f?F:Pane(i*40+(int)((an+180)/22)));else g.Set(x,y,z,0);}});}});
   Do(5,()=>{for(int i=1;i<=m.N;i++)for(int j=0;j<3;j++){int y=ys[i]-B(0.5)-j*V(5,3,1,1);if(Q>2&&j>0||skin!=13)continue;Rund0((dx,dz,q,an)=>{if(dx<=0&&q>=rv&&q<rv+V(1,1,1,1)&&Q<2||Q>1&&dx<=0&&q<rv&&q>=rv-1)g.Box(cx+(int)Floor(dx),y,cz+(int)Floor(dz),cx+(int)Floor(dx)+1,y+V(2,1,1,1),cz+(int)Floor(dz)+1,T);},2);}});Dach(m,1,0.4,0,-1,0,0,0.4);int ph=B(0.4),lid=V(3,2,1,1);Do(5,()=>{int pt=V(6,3,1,1);Rund0((dx,dz,q,an)=>{if(dx>0)return;int x=cx+(int)Floor(dx),z=cz+(int)Floor(dz);if(q<rv&&q>=rv-pt)g.Box(x,yt,z,x+1,yt+ph-lid,z+1,s);if(q>=rv-pt)g.Box(x,yt+ph-lid,z,x+1,yt+ph,z+1,T);},V(2,1,0,0));if(roofK<2)g.Box(m.x0-V(2,1,0,0),yt,m.z0+pt,m.x0+pt,yt+ph,Min(cz+rv,m.z1)-pt,0);});
   Do(5,()=>{if(roofK>2)return;int h=V(16,8,4,2);Rund0((dx,dz,q,an)=>{if(dx>V(8,4,2,1)||q>=rv-V(1,1,0,0)||q<rv-V(2,2,1,1))return;int x=cx+(int)Floor(dx),z=cz+(int)Floor(dz);for(int k=0;k<V(4,3,2,1);k++)g.Set(x,yt+ph+(k+1)*h/V(4,3,2,1)-1,z,M);if(Abs((an+180)%30-15)>13.4)g.Box(x,yt+ph,z,x+1,yt+ph+h,z+1,M);});});var f=Bx(7.4,0.2,8.6,5,0,a["storeys"]==1?"6":string.Join(" ",St("3.4 3.2 2.6 0.8")),T,0,"-");if(sign!="")Schild(f,0,8,f.Y1-B(1),sign,1.1,f.Y1-B(1.6),false);Do(5,()=>{if(Q>2||sign!="")return;var w=Of(f,0);int n=f.Long(0);for(int i=1;i<3;i++)w.Box(Edge(n,3,i)-V(1,1,0,0),0,-V(2,1,1,1),Edge(n,3,i)+V(1,0,1,1),f.Y1-B(0.4),0,S);});
   Platte(8.6,-0.6,12.8,1.4,B(2.9),V(5,3,1,1),T);if(ontop&&roofK<3){Kasten(13,6.4,2.6,2,1.2,S);if(Q<3)Post(10.4,7.4,yt-1,yt+B(3.4),0.14,M);}if(things){Bank(14,0.2);Kuebel(6.2,0.2);}Garten(-1,-4,17,0,11);
   void Rund0(Action<double,double,double,double>act,int more=0){for(int x=-rv-more;x<=rv+more;x++)for(int z=-rv-more;z<=rv+more;z++){double dx=x+0.5,dz=z+0.5,d=Sqrt(dx*dx+dz*dz);if(d<rv+more)act(dx,dz,d,Atan2(dx,-dz)/PI*180);}}
  }
  void Mid()
  {
   var m=Bx(4,0,19,9,0,St("3.1"),0,-1,"LKBB");var n=Bx(9,9,15,13,0,St("3.1"),0,-1,"B");m.wall2=n.wall2=S2;m.loft=n.loft="o";Fr(m,0,"x0.4 r3.6:1.3:2.4 . p2.6 e1.8 . g6 .3");Fr(m,1,". g3.4 . h1.6 .");Fr(m,3,". h1.6*3 .");Fr(m,2,". w1.6 . x5 . w1.6 .");Fr(n,2,". g3 .");Fr(n,1,". h1.6 .");Fr(n,3,". h1.6 .");Dach(m,3,0.26,1.2,1.4);Dach(n,4,0.26,0.9,1);Giebel(m,1,"g3");Giebel(m,3,"g3");
   int y=m.Y1;Platte(-3.4,1,3.9,8.4,y-B(0.3),V(5,3,1,1),R,T);foreach(double z in new[]{1.6,7.8})foreach(double x in new[]{-3,0.4})Post(x,z,0,y-B(0.55),0.3,W2);Gitter(3.4,8.2,-3,B(2.3));Schorn(13.6,1.6,2.6,1.1,1.1,S2,0,0);if(things){Kuebel(7.6,-0.9);Bank(15.8,-1.4);}Lot(-3.6,19.6);Garten(4,-5,19,0,13);
  }
  void Butterfly()
  {
   var m=Bx(0,0,14,9,0,St("3"),0,-1,"LKBO");Fr(m,0,"g4.4 .3 g3 .3 e1.8 . p3");Fr(m,1,". g3.4 . w1.4 .");Fr(m,3,". h2*3 .");Fr(m,2,". g3.4 . w1.4*3 .");Dach(m,8,0.32,1.6,1.2);var c=Bx(14,4,19.4,9,0,"2.7",S2,Sk(7),"G");Fr(c,0,". G4 .");Fr(c,3,". h1.4 .");Dach(c,2,0.3,0.6);foreach(double x in new[]{0.3,5,9.7})Stuetze(x,-1.3,0,0.28,M);Gitter(14.4,18.8,3,B(1.8));Schorn(5.2,6.4,1.6,1,1,S2);if(things){Stuhl(2.4,-5.6);Stuhl(5,-5.8);Schirm(3.8,-7);Kuebel(9.4,-0.8);}Garten(-2,-9,19,0,10);
  }
  void AFrame()
  {
   var m=new Mass();double w=9,d=12;int y0=B(0.9);byte s=S;var q=St("3 3").Split(' ');double high=w*1.18*pitchK/100.0*ky;m.x0=0;m.x1=X(w);m.z0=0;m.z1=X(d);m.low=y0;m.th=Wall0;m.wall=S;m.wall2=S2;m.skin=skin;m.use="LKB";var ys=new List<int>{y0};int top=B(high);for(int i=0;i<q.Length&&ys[^1]+B(4.4)<top+y0;i++)ys.Add(ys[^1]+B(Num(q[i])*ky));m.ys=ys.ToArray();if(ys.Count<2)m.ys=new[]{y0,y0+B(3)};m.no=all.Count;all.Add(m);m.hollow=false;int t=V(6,3,2,1),over=Max(0,(int)Round(B(1.3)*eaveK/100.0));int Up(int x)=>(int)((Min(x-m.x0,m.x1-1-x)+1)*(double)top/((m.x1-m.x0)/2.0));most=y0+top+B(4);
   Do(0,()=>{g.Box(m.x0-B(0.4),y0-V(6,3,1,1),-B(4),m.x1+B(0.4),y0,m.z1+B(0.4),W);for(int i=0;i<4;i++)for(int j=0;j<5;j++)Post1(m.x0+B(0.4)+i*(m.x1-B(0.8))/3,-B(3.6)+j*(m.z1+B(3.4))/4,0,y0-V(6,3,1,1),0.6,P,false);});
   Do(1,()=>{for(int x=m.x0;x<m.x1;x++){int h=Up(x),lo=Max(0,Up(x+(x<m.x1/2?-1:1))-V(4,2,1,1));for(int z=m.z0-over;z<m.z1+V(8,4,1,1);z++){bool rim0=z==m.z0-over||z==m.z1+V(8,4,1,1)-1;g.Box(x,y0+Max(0,Min(lo,h-t)),z,x+1,y0+h,z+1,rim0?T:R2!=0&&Hash01(z/V(6,3,2,2),h/V(5,3,2,1),seed+(x<m.x1/2?0:9))<0.2?R2:R);}foreach(int z in new[]{m.z0+B(1),m.z1-m.th})g.Box(x,y0,z,x+1,y0+Max(0,h-t),z+m.th,s);}for(int i=1;i<m.ys.Length-(m.ys[^1]+B(1.6)>y0+top?1:0);i++)for(int x=m.x0;x<m.x1;x++)if(y0+Up(x)-t>m.ys[i])g.Box(x,m.ys[i]-Slab,m.z0+B(i>0?3.5:1),x+1,m.ys[i],m.z1-m.th,Fl);});
   Do(4,()=>{foreach(int sd in new[]{0,2}){var p=sd==0?g.At(0,0,m.z0+B(1)):g.At(m.x1,0,m.z1,2);Way(p,m.x1/2-B(0.45),y0);int n=m.x1,e=V(9,5,2,1),bar=V(3,2,1,1),step=B(2.6),dd=V(3,2,1,0);for(int x=0;x<n;x++){int h=Up(x)-t-e;if(h<=0)continue;int k=Abs(2*x+1-n)/2;for(int y=B(0.15);y<h;y++){bool post=k%B(1.6)>=B(1.6)-bar||h-y<bar||y<B(0.15)+bar||(y%step)<bar;if(sd==2&&y<B(3)&&k>B(1.4))continue;bool door=k<B(0.9)&&y<B(2.3);if(door){post=Q<2&&(k>=B(0.9)-bar||y>=B(2.3)-bar);if(doorsOpen&&!post&&Q<2&&sd==0&&x<n/2){p.Box(x,y0+y,0,x+1,y0+y+1,m.th,0);continue;}}p.Box(x,y0+y,0,x+1,y0+y+1,m.th,0);p.Set(x,y0+y,dd,post?F:door?G:Pane(k/B(1.6)+y/step*7+sd*40));if(post&&Q<2)p.Set(x,y0+y,dd+1,F);}}}});Rail1(m.x0-B(0.4),-B(4),m.x1+B(0.4),0,y0,"flr");Stufen(4.5,-4/kx,0,2,y0,0,P);if(m.ys.Length>2)Do(5,()=>Gel(g.At(m.x0+B(2),0,m.z0+B(3.5)),m.x1-B(4),m.ys[1],5));int cz=m.z1*2/3;Do(6,()=>{if(Q>1||roomsK>2)return;for(int i=0;i+1<m.ys.Length;i++){if(i+1==m.ys.Length-1&&m.ys[^1]+B(1.6)>y0+top)break;int off=(int)((m.ys[i+1]-y0+B(2))*(m.x1-m.x0)/2.0/top)+t;(int,int,int,int)?way=null;if(m.x1-2*off>B(1.9))foreach(int art in new[]{0,2})way??=Aufgang(m.x0+off,m.z0+B(3.6),m.x1-off,m.z1-m.th,m.ys[i],m.ys[i+1],new List<(int,int,int,int)>(),null,-1,art);if(way==null)for(int x=m.x0;x<m.x1;x++)for(int z=m.z0+m.th;z<m.z1-m.th;z++)for(int y=m.ys[i+1]-Slab;y<m.ys[i+1];y++)if(g.Get(x,y,z)==Fl)g.Set(x,y,z,0);}if(roomsK>0||!inside)return;int e=B(1.1);Moebel(m.x0+e,m.z0+B(1)+m.th,m.x1-e,m.z1*55/100,y0,B(2.2),'L',3);Moebel(m.x0+e,m.z1*55/100,m.x1-e,m.z1-m.th,y0,B(2.2),'K',8);if(m.ys.Length>2){int e2=B(2.4);Moebel(m.x0+e2,m.z0+B(4.2),m.x1-e2,m.z1-m.th,m.ys[1],B(2),'B',5);}});Do(5,()=>{int xx=m.x1/2+B(1.6),y=y0+Up(xx);g.Box(xx-V(6,3,1,1),y-B(2),cz-V(6,3,1,1),xx+V(6,3,1,1),y0+top+B(0.8),cz+V(6,3,1,1),M);g.Box(xx-V(8,4,1,1),y0+top+B(0.8),cz-V(8,4,1,1),xx+V(8,4,1,1),y0+top+B(0.8)+V(3,2,1,1),cz+V(8,4,1,1),M);});if(things){Stuhl(2.2,-2.4/kx,y0);Holz(11,6);}Lot(-0.6,9.6);if(ground>0)Garten(-1,-8,10,0,12);
  }
  void Barn()
  {
   var m=Bx(0,0,8,18,0,St("3.4"),0,-1,"LKOBB");m.loft="BO";m.hole=(m.x0+m.th,m.z0+m.th,m.x1-m.th,X(8.4));Dach(m,4,1.15,0,0);Fr(m,0,"g7.2:0:9");Fr(m,1,"g5 . W1.4*3.6 .");Fr(m,3,"x7 . W1.4*2.6 . e1.6 .");Fr(m,2,". W1.4 . W1.4 .");Giebel(m,0,"g");Giebel(m,2,"w1.6");var c=Bx(8,11,13,17,0,"2.8",S2,Sk(3),"G");Fr(c,0,". G3.6 .");Dach(c,1,0.3,0,-1,0,0,0.3);Deck(-3,-4.6,8,0,B(0.5),B(0.5));Deck(-3,0,0,9,B(0.5),B(0.5));Rail(-3,-4.6,8,9,B(0.5),"?r");Rail(-3,-4.6,8,0,B(0.5),"?l");Stufen(2.5,-4.6,0,11*kx,B(0.5),0,W);Schorn(4,12,0.7,0.7,1.2,M);if(things){Stuhl(-1.4,3,B(0.5));Tisch(4.4,-2.6,B(0.5));Kuebel(8.6,9.4);}if(ontop)Sonne(m,3);Lot(-3.2,13.4);if(ground>0)Garten(-3,-8,14,0,18,false);
  }
  void Containers()
  {
   byte[]cs={S,S2,C,T==M?Ma("PaintGrey"):T,Like(S),Ma("PaintWhite")};byte lead=M;double h=2.7,w=2.7,l=12.4;Mass One(double x,double z,bool ax,int y,int c,string use){var m=ax?Bx(x,z,x+l,z+w,y,"2.75",cs[(c+seed-1)%cs.Length],-1,use,V(4,2,1,1)):Bx(x,z,x+w,z+l,y,"2.75",cs[(c+seed-1)%cs.Length],-1,use,V(4,2,1,1));m.ys[0]=y+(y==0?Slab:0);Do(5,()=>{int o=V(1,1,0,0),t=V(3,2,1,1);for(int s=0;s<4;s++){var p=Of(m,s);int n=m.Long(s);for(int i=0;i<n;i++)foreach(int yy in new[]{m.low,m.Y1-t})if(p.Get(i,yy,0)!=0&&p.Get(i,yy,-1)==0)p.Box(i,yy,-o,i+1,yy+t,1,m.wall);foreach(int e in new[]{0,n-t})for(int yy=m.low;yy<m.Y1;yy++)if(p.Get(e,yy,0)!=0&&p.Get(e,yy,-1)==0)p.Box(e,yy,-o,e+t,yy+1,1,m.wall);}});return m;}
   var a1=One(0,0,true,0,0,"LK");var a2=One(0,2.7,true,0,1,"BW");Fr(a1,0,"g3.4 .3 g2.4 .3 e1.4 . w1.2 .4");Fr(a1,1,"g2.2");Fr(a2,1,". w1.2 .");Fr(a2,2,". w1.4*3 . d1 .");Fr(a2,3,". w1.2 .");int n=a["storeys"]==0?2:a["storeys"],y=a1.Y1;for(int i=1;i<n;i++){bool auf=i%2==0;Mass b=One(0.4,auf?-3.2:-5,false,y,2+i,i==1?"LB":"BW"),c=One(9,auf?-3.4:-1.6,false,y,3+i,"B");Fr(b,0,"g2.2");Fr(b,1,". W1.2 . "+(i==1?"g3":"W3")+" .");Fr(b,3,". "+(i==1?"g3.4":"W3")+" . w1.2 .");Fr(c,0,"g2.2");Fr(c,3,i==1?". w1.2 . d1:0:2.1 . w1.2 .":". w1.2*3 .");if(i==1)Treppe(c,3,c.Long(3)/2,a1.x1-c.x1,1.1,0,-1);Fr(c,1,". "+(i==1?"g2.4":"W2.4")+" . w1.2 .");Fr(b,2,i==1?"-":"w1.4");if(i==n-1&&roofK>0){Dach(b,1,0.3,0.3);Dach(c,1,0.3,0.3);}if(i==1){Rail(3.1,0,9,5.4,y,"fb",2);foreach(double z in new[]{-4.6})foreach(double x in new[]{0.7,2.8})Post(x,z,0,y,0.3,lead);if(things){Stuhl(5,2.4,y);Schirm(7,3,y);}}y=b.Y1;}if(n==1&&roofK>0){Dach(a1,1,0.3,0.3);Dach(a2,1,0.3,0.3);}
   if(things){Kuebel(5.8,-0.9);Bank(8.6,-1.4);}Lot(-0.6,14.4);Garten(-1,-6,14,0,6);
  }
  void Tiny()
  {
   int y=B(1.1);var m=Bx(0,0,3.2,8.4,y,St("2.7"),0,-1,"LKB",V(5,3,1,1));m.loft="o";if(roofK==0)Dach(m,17,0.42,0.4,0.4);else Dach(m,3,0.8,0.4,0.4);Fr(m,3,".3 q2:0.6:2.3 . d1 . w1.2 .3");Fr(m,1,". w1.4 . h1.4 . w1.2 .");Fr(m,0,". w1.6 .");Fr(m,2,". w1 .");Do(5,()=>{int x0=m.x0,x1=m.x1,zc=m.z1/2+B(0.4);g.Box(x0+V(3,2,0,0),y-V(6,3,1,1),-B(1),x1-V(3,2,0,0),y,m.z1,M);double r=B(0.48);foreach(int s in new[]{0,1})foreach(double dz in new[]{-0.55,0.55}){int cz=zc+B(dz*1.05),xa=s==0?x0:x1-V(5,3,1,1);for(int z=(int)(cz-r);z<=cz+r;z++)for(int yy=0;yy<2*r;yy++)if(Sq(z+0.5-cz)+Sq(yy+0.5-r)<=r*r)g.Box(xa,yy,z,xa+V(5,3,1,1),yy+1,z+1,Sq(z+0.5-cz)+Sq(yy+0.5-r)<r*r*0.25?T:M);}int c=(x0+x1)/2;for(int i=0;i<B(2.2);i++){int hw=Max(V(1,1,1,1),((x1-x0)/2-V(3,2,1,1))*(B(2.2)-i)/B(2.2));int yy=y-V(6,3,1,1);foreach(int e in new[]{c-hw,c+hw-V(2,1,1,1)})g.Box(e,yy,-B(1)-i-1,e+V(2,1,1,1),yy+V(3,2,1,1),-B(1)-i,M);}g.Box(c-V(2,1,0,0),0,-B(2.6),c+V(2,1,1,1),y,-B(2.6)+V(3,2,1,1),M);foreach(int z in new[]{-B(0.6),m.z1-B(0.4)})foreach(int x in new[]{x0+V(4,2,0,0),x1-V(7,4,1,1)})g.Box(x,0,z,x+V(3,2,1,1),y-V(4,2,1,1),z+V(3,2,1,1),M);});
   Deck(3.2,0.6,6.4,6,y,V(5,3,1,1));foreach(double x in new[]{3.5,6.1})foreach(double z in new[]{0.9,5.7})Post(x,z,0,y-V(5,3,1,1),0.3,W2);Rail(3.2,0.6,6.4,6,y,"fb");Stufen(6.4,3.3,3,1.8,y,0,W);Schorn(1,7.4,0.4,0.4,0.9,M);if(things){Stuhl(5.2,1.9,y);Fass(-0.9,6.6);Kuebel(6.9,5.6);}Lot(-1.6,8);if(ground>0)Garten(-2,-4,9,0,9);
  }
  void Beach()
  {
   int y=B(2.7);var m=Bx(0,3,12,13,y,St("3.1"),0,-1,"LKBB");m.loft="o";Dach(m,5,0.62,1.2);Fr(m,0,"g3 . e1.8 . W1.4*2.6 .");Fr(m,1,". W1.4*3 .");Fr(m,3,". W1.4 . h1.4 . W1.4 .");Fr(m,2,". W1.4*3 .");Deck(-0.4,0,12.4,3,y,V(6,3,1,1));Rail(-0.4,0,12.4,3,y,"flr",5);byte pc=T;for(int i=0;i<5;i++)for(int j=0;j<5;j++)if(j==0||j==4||i==0||i==4||(i+j)%2==0)Post(0.3+i*2.85,0.3+j*3.1,0,y-V(6,3,1,1),0.45,W2);
   Do(5,()=>{if(Q>2)return;int t=V(3,2,1,1);for(int i=0;i<4;i++)foreach(double z in new[]{0.3,12.7}){int x0=X(0.3+i*2.85),x1=X(0.3+(i+1)*2.85),zz=X(z),h=y-V(6,3,1,1);for(int x=x0;x<x1;x++){double u=(x-x0)/(double)(x1-x0);if(i%2==0)foreach(double v in new[]{u,1-u}){int yy=(int)(v*(h-B(0.6)))+B(0.3);g.Box(x,yy,zz-t/2,x+1,yy+t+1,zz-t/2+t,W2);}}}});
   for(int i=0;i<4;i++)Stuetze(0.1+i*3.95,0.3,y,0.3,T);Do(2,()=>{int o=(int)Round(B(1.2)*eaveK/100.0),x0=m.x0-o,x1=m.x1+o,z0=X(-0.8),z1=m.N==1&&(roofK==0||roofK==4)?m.z0-o+V(2,1,1,1):m.z0;for(int z=z0;z<z1;z++){int h=m.ys[1]-B(0.45)+(z-z0)*B(0.6)/Max(1,z1-z0);for(int x=x0;x<x1;x++)g.Box(x,h-V(4,2,1,1),z,x+1,h,z+1,z==z0||x==x0||x==x1-1?T:R);}});Stufen(9.4,0,0,2,y,0,W,false,1);if(things){Stuhl(2.4,1.3,y);Brett(-0.9,6);Fass(10.4,5);Kuebel(6.4,0.9,y);}if(ontop)Schorn(3,9,0.8,0.8,1,S2);Lot(-1.4,13.4);if(ground>0)Garten(-2,-5,13,0,14);
  }
  void Prairie()
  {
   var m=Bx(0,2,22,9,0,St("3.1 2.9"),0,-1,"LKBO");var w=Bx(4,9,15,15,0,"3",0,-1,"BW");m.wall2=w.wall2=S2;int y1=m.ys[Min(1,m.N)];Fr(m,0,".3 W1*1.7 . D1.8:0.5:2.7 . W1*1.7 .3","x2.4 .3 w1*1.6 .3 x2.4");Fr(m,1,". W1.2*2.2 .",". w1.2*2.4 .");Fr(m,3,". W1.2*2.2 .",". w1.2*2.4 .");Fr(m,2,". w1.2*3 .",". w1.2*2.6 .");Fr(w,2,". w1.2*2.4 . d1.1 .");Fr(w,1,". w1.2*2.4 .");Fr(w,3,". w1.2*2.4 .");Belt(m,m.ys[0]+B(0.9),V(3,2,1,1),V(3,2,1,1),T);
   if(m.N>1){Do(2,()=>{int o=B(1.5),y=y1-V(2,1,0,0);for(int x=X(-2.6);x<X(24.6);x++)for(int z=X(0);z<X(10.4);z++)if(!(x>=m.x0&&x<m.x1&&z>=m.z0&&z<m.z1)&&!Inside(w,x,z,y)){int e=Min(Min(x-X(-2.6),X(24.6)-1-x),Min(z-X(0),X(10.4)-1-z));int h=y+(int)Round(0.3*e);bool r=e==0;g.Box(x,h-V(4,2,1,1),z,x+1,h,z+1,r?T:Hash01(x/V(6,3,2,2),z/V(4,2,2,2),3)<0.16?R2:R);}});}Dach(m,5,0.32,1.9);Dach(w,5,0.32,1.4);
   Platte(-3.4,0,25.4,2,B(0.7),B(0.7),P,T,0);Do(5,()=>{foreach(var(a0,b0,a1,b1)in new[]{(-3.4,-0.2,25.4,0.3),(-3.6,-0.2,-3.1,9.4),(25.1,-0.2,25.6,9.4)}){g.Box(X(a0),0,X(b0),X(a1),B(1.4),X(b1),S);g.Box(X(a0)-V(2,1,0,0),B(1.4),X(b0)-V(2,1,0,0),X(a1)+V(2,1,0,0),B(1.4)+V(3,2,1,1),X(b1)+V(2,1,0,0),T);}if(Q<3)foreach(double x in new[]{-3.3,25.3}){int cx=X(x),cz=X(0),yy=B(1.4)+V(3,2,1,1);Drum(g,cx,cz,yy,yy+V(5,3,1,1),B(0.35),0,0,T);Drum(g,cx,cz,yy+V(5,3,1,1),yy+V(10,5,2,2),B(0.6),0,0,T);}});Fr(m,0,"-");Schorn(11,6.4,2.6,1.2,1.5,S);if(things)Bank(20,1.1,B(0.7));Lot(-3.8,25.8);if(ground>0)Garten(-4,-5,26,0,0);
  }
  void Bungalow()
  {
   var m=Bx(0,4,12,16,0,St("3.1"),0,-1,"LKBB");m.low=0;m.loft="BO";Dach(m,roofK>0?3:4,0.62,1.1,1.4);Fr(m,0,"w2.4 . e1.6 . w2.4");Fr(m,1,". w1.4 . x2 . w1.2*2.6 .");Fr(m,3,". w1.4*3 .");Fr(m,2,". w1.4 . d1.1 . w1.4 .");Giebel(m,0,"w2.4");Giebel(m,2,"w1.4");int y=B(0.6),yt=B(3.1*ky);Platte(0,0,12,4,y,y,P,T,0);Do(2,()=>{int over=B(0.9),x0=X(1)-over,x1=X(11)+over,z0=-B(0.8),z1=X(4.2);Cover(null,x0,z0,x1,z1,(x,z)=>yt+(int)Round(0.5*V(4,2,1,1)*(Min(x-x0,x1-1-x)/V(4,2,1,1)+1)),V(4,2,1,1),R,T,2);int half=(x1-x0)/2;for(int x=X(1);x<X(11);x++){int h=yt+(int)Round(0.5*V(4,2,1,1)*(Min(x-x0,x1-1-x)/V(4,2,1,1)+1))-V(4,2,1,1);g.Box(x,yt-V(5,3,1,1),0,x+1,h,V(5,3,1,1),S);if(Q<2&&(x-X(1))%V(10,5,1,1)<V(2,1,0,0))g.Box(x,yt,-1,x+1,h,0,T);}g.Box(X(1),yt-V(5,3,1,1),-V(1,1,0,0),X(11),yt,V(6,3,1,1),T);if(Q<3)foreach(double q in new[]{0.16,0.5,0.84}){int x=x0+(int)((x1-x0)*q),h=yt+(int)Round(0.5*Min(x-x0,x1-1-x))-V(5,3,1,1);g.Box(x-V(2,1,0,0),h-V(4,2,1,1),z0,x+V(2,1,1,1),h,0,T);}});
   Do(5,()=>{foreach(double x in new[]{1.5,5.9-1.5,7.6,10.5}){if(Q>2&&x>2&&x<10)continue;int cx=X(x),cz=B(0.55),pb=y+B(1);int bw=B(0.55);g.Box(cx-bw,y,cz-bw,cx+bw,pb,cz+bw,S2);g.Box(cx-bw-V(1,1,0,0),pb,cz-bw-V(1,1,0,0),cx+bw+V(1,1,0,0),pb+V(3,2,1,1),cz+bw+V(1,1,0,0),T);int y0=pb+V(3,2,1,1),y1=yt-V(5,3,1,1);for(int yy=y0;yy<y1;yy++){int hw=Max(1,(int)Round(Vd(6.6,3.4,1,1)-(yy-y0)*Vd(2.6,1.4,0,0)/Max(1,y1-y0)));g.Box(cx-hw,yy,cz-hw,cx+hw,yy+1,cz+hw,T);}}});Rail(0.4,0.2,4.6,4,y,"f",7);Rail(7.4,0.2,11.6,4,y,"f",7);Rail(0.2,0.2,11.8,4,y,"lr",7);Stufen(6,0,0,2,y,0,P);
   Schorn(-0.4,9.4,1.4,1.2,1.2,S2,0,0);if(ontop&&Q<3)Gaube(m,1,5,2.2);if(things){Bank(2.6,3,y);Kuebel(9.4,1.4,y);}Lot(-1.6,13.6);Garten(-1,-4,13,0,17);
  }
  void Suburb()
  {
   var m=Bx(0,1.6,12,11,0,St("3.1 2.9"),0,-1,"LKBB");var f=Bx(1,0,6,1.6,0,St("3.1 2.9"),0,-1,"L");var c=Bx(12,0.6,18.4,9,0,"3.3",0,-1,"G");f.wall2=S2;f.loft="-";c.loft="o";Dach(m,3,0.75,0.8,0.6);Dach(f,4,0.9,0.6,0.6,0,0,0.6,1);Dach(c,4,0.75,0.6,0.6);Fr(f,0,". w2.4 .",". w2.2 .");Fr(m,0,". w1.4 . e1.7 . x5.4",". w1.2 . w1.2 . x5.4");Fr(m,1,". w1.4 . w1.4 .",". w1.2*3 .");Fr(m,3,"-",". w1.2 .");Fr(m,2,". w1.4 . e2 . w2 .",". w1.2*3 .");Fr(c,0,". G4.6 .");Fr(c,3,". w1.2 .");Fr(c,2,". d1.1 .");Giebel(f,0,"o0.8");Giebel(m,1,"w1");Giebel(c,0,"h1.2");Giebel(m,3,"w1");
   byte s2=S2;Do(3,()=>{foreach(var q in new[]{f}){var w=Of(q,0);int n=q.Long(0),h=q.ys[Min(1,q.N)]-Slab;for(int x=0;x<n;x++)for(int y=0;y<h;y++)if(w.Get(x,y,0)!=0)w.Set(x,y,0,s2);Spots(w,n,0,h,s2,V(8,4,2,1),V(4,2,1,1),0.2,Like(s2),Like(s2,1));}});int yp=B(2.7);Platte(6,-0.8,11.6,1.6,B(0.35),B(0.35),P,T,0);Rail(6,-0.8,11.6,1.6,B(0.35),"?lr");Platte(5.9,-1,11.8,1.6,yp+V(5,3,1,1),V(5,3,1,1),T);Do(5,()=>{for(int i=0;i<B(0.8);i++)g.Box(X(5.9)+i,yp+V(5,3,1,1)+i/2,-B(1)+i,X(11.8)-i,yp+V(6,4,2,2)+i/2,X(1.6),R);});foreach(double x in new[]{6.4,8.8,11.2})Post(x,-0.5,0,yp,0.4,T,true);Schorn(4.2,9.4,1.4,1,1.3,S2,Ma("DaubOrange"));if(things){Bank(9.9,0.6,B(0.35));Kuebel(6.4,-1.6);Kasten1(3.4,-4);}if(ontop)Sonne(m,2);Garten(0,-5,18,0,11);
  }
  void Farm()
  {
   var m=Bx(2,3,13,12,0,St("3.3 2.9"),0,-1,"LKBB");var g1=Bx(8,1.4,13,3,0,St("3.3 2.9"),0,-1,"L");var w=Bx(13,5,20,11,0,"3.2",0,-1,"KW");m.loft="BO";g1.loft="-";w.loft="o";Dach(m,3,1,0.5,0.4);Dach(g1,4,1.3,0.4,0.4,0,0,0.6,1);Dach(w,3,1,0.5,0.4);Fr(m,0,". W1.3 . e2 . x5.2",". w1.2*2.6 . x5.2");Fr(g1,0,". W2.6 .",". w2 .");Fr(m,1,". W1.3*3 .",". w1.2*3 .");Fr(m,2,". W1.3*3 .",". w1.2*3 .");Fr(w,0,". g4.4 .");Fr(w,3,". W1.3 . W1.3 .");Fr(w,2,". W1.3*3 . d1.1 .");Giebel(m,1,"w1.2");Giebel(m,3,"w1.2");Giebel(g1,0,"w0.9");Giebel(w,3,"w1.2");
   int y=B(0.5),yt=B(2.9);Platte(-0.6,0.2,8,3,y,y,W,T,0);Platte(-0.6,3,2,9,y,y,W,T,0);byte met=R;Do(2,()=>{void Pult(int x0,int z0,int x1,int z1,bool side){for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){if(Inside(null,x,z,yt+2)||g.Get(x,yt+V(8,4,1,1),z)!=0)continue;int e=Min(z-X(-0.2),x-X(-1)),h=Min(yt+e*V(5,5,5,5)/16,m.ys[1]-V(5,3,1,1));g.Box(x,h,z,x+1,h+V(4,2,1,1),z+1,e<V(2,1,1,1)?T:met);if(Q<2&&((side?z:x)&(Q==0?7:3))==0)g.Set(x,h+V(4,2,1,1),z,met);}}Pult(X(-1),X(-0.2),X(8),X(3),false);Pult(X(-1),X(3),X(2),X(9.4),true);});foreach(double x in new[]{-0.3,2.4,5.1,7.7})Stuetze(x,0.5,0,0.35,T);foreach(double z in new[]{3.4,6,8.7})Stuetze(-0.3,z,0,0.35,T);Rail(-0.6,0.2,8,9,y,"?r");Rail(-0.6,0.2,4.6,3,y,"?f");Stufen(6,0.2,0,2.4,y,0,W);Schorn(4.4,7.5,1.2,1,1.2,S2);if(things){Bank(1.6,2.2,y);Kuebel(3.6,1,y);Fass(0.4,7,y);}Lot(-1.2,20.6);if(ground>0)Garten(-1,-5,20,0,12,false);
  }
  void Villa()
  {
   string st=St("3.6 3.3");var m=Bx(3,2,16,12,0,st,0,-1,"LKBB");var t=Bx(0,0,5,5,0,a["storeys"]>0?st+" 3.2":"3.6 3.3 3.2",0,-1,"LBB");var w=Bx(16,4,21,12,0,"3.4",0,-1,"K");byte tr=T;head=2;Dach(m,5,0.42,0.8);Dach(t,5,0.42,0.8);Dach(w,5,0.42,0.7);Fr(m,0,"x1.8 .3 A1.8 .3 A1.8 .3 A1.8 .3 A1.8 .3","x2.2 . W1.3*2.7 .");Fr(m,1,"-",". w1.2*3 .");Fr(m,3,"-",". w1.2*3 .");Fr(m,2,". a1.8 . e2 . a1.8 .",". w1.2*3 .");Fr(t,0,". e1.4 .",". W1.3 .",". a1 . a1 . a1 .");Fr(t,1,". w1.2 .",". w1.2 .",". a1 . a1 . a1 .");Fr(t,3,"-","-",". a1 . a1 . a1 .");Fr(t,2,"-","-",". a1 . a1 .");Fr(w,0,". a1.8 .");Fr(w,3,". w1.4 . w1.4 .");Fr(w,2,". w1.4 .");if(m.N>1)Belt(m,m.ys[1],V(4,2,1,1),V(2,1,1,0),tr);for(int i=1;i<t.N;i++)Belt(t,t.ys[i],V(4,2,1,1),V(2,1,1,0),tr);Ecken(t,V(12,6,2,1),V(1,1,0,0),T,true);
   // the wall behind the arches
   var pr=a["skin"];Do(4,()=>{if(!inside&&Q>1)return;int z=m.z0+B(2.6);g.Box(X(5),m.ys[0],z,m.x1-m.th,m.ys[1]-Slab,z+V(4,2,1,1),S);int cx=(X(5)+m.x1)/2;g.Box(cx-B(0.7),m.ys[0],z,cx+B(0.7),m.ys[0]+B(2.4),z+V(4,2,1,1),Q>1?G:(byte)0);foreach(int s in new[]{-1,1}){int x0=cx+s*B(3)-B(0.7);g.Box(x0,m.ys[0]+B(0.5),z,x0+B(1.4),m.ys[0]+B(2.3),z+V(4,2,1,1),G);}});
   if(m.N>1){int y=m.ys[1];Platte(6,0.6,14,2,y,V(5,3,1,1),T);Rail(6,0.6,14,2,y,"flr");if(Q<3)foreach(double x in new[]{6.6,10,13.4})Post(x,1.7,y-B(0.7),y-V(5,3,1,1),0.3,T);}foreach(var q in new[]{m,t,w})Sockel(q,0.5,S2);Schorn(13.4,9,1.2,1,1.2,S,Ma("DaubOrange"));if(things){Brunnen(9.4,-4.4);Kuebel(5.9,1.2);Kuebel(17,3.2);Bank(18.6,2.8);}Garten(-1,-7,21,0,13);
  }
  void Mexico()
  {
   var m=Bx(0,4,9,14,0,St("4 3.4"),0,-1,"LKB");var b=Bx(9,6,15,14,0,St("3.4"),S2,Sk(0),"BW");Fr(m,0,"q3.4:0.4:3 . d1.4 .",". h2 .");Fr(m,1,". n0.6 . n0.6 . n0.6 .",". w1.4 .");Fr(m,2,". g3.4 . w1.2 .",". w2 .");Fr(m,3,"-",". n0.6 . n0.6 .");Fr(b,0,". q1.6:0.6:2.6 .");Fr(b,3,". n0.6*2 .");Fr(b,2,". g2.8 .");Dach(m,1,0.4,0,-1,0,m.wall,0.8);Dach(b,1,0.4,0,-1,0,b.wall,0.8);byte yel=C,pk=S,org=S2;int k=V(8,4,2,1);
   Do(5,()=>{void Wd(double x0,double z0,double x1,double z1,double h,byte c)=>g.Box(X(x0),0,X(z0),Max(X(x0)+k,X(x1)),(int)Round(B(h)*ky),Max(X(z0)+k,X(z1)),c);Wd(-3.6,-3,-3.6,9,5.4,yel);Wd(-3.6,9,0,9,5.4,yel);Wd(9,-2.4,9,6,3.2,pk);Wd(15.6,-3,15.6,14,4.4,org);if(Q<3){var w=g.At(X(-3.6),0,X(9),1);int n=X(9)-X(-3);for(int i=0;i<5;i++){int xx=Edge(n,5,i)+B(0.8),yy=B(1.2);w.Box(xx,yy,0,xx+B(0.6),yy+(int)(B(2.6)*ky),k,0);}}g.Box(X(9),B(2.2),X(-2.4),X(9)+k+B(0.8),B(2.2)+V(3,2,1,1),X(-2.4)+B(0.6),pk);});if(m.N>1)Rail(9,6,15,14,b.Y1,"?fl");if(ground==2){Becken(10,-2,15,5);}if(things){Kugel(4.4,-1.4,0.9);Kugel(6.2,0.4,0.6);Kuebel(1,2.8);}Lot(-4,16.2);Garten(-3,-4,16,0,14);
  }
  void Concrete()
  {
   var m=Bx(0,0,9,16,0,St("3.2 3.2"),0,-1,"LKB");var b=Bx(9,9,16,16,0,St("3.2"),0,-1,"BW");Fr(m,0,". d1.3 .","-");Fr(m,3,"x9 . g4 .",".4 g8.6:0:9 . x5");Fr(m,1,"-",". n0.5 . n0.5 .");Fr(m,2,"g3 .",". r3 .");Fr(b,0,".3 g6:0:9 .3");Fr(b,2,". r3 .");Fr(b,3,". n0.6*2.4 .");Dach(m,1,0.3,0,-1,0,S,0.35);Dach(b,1,0.3,0,-1,0,S,0.35);int hw=(int)Round(B(3.2)*ky);
   Do(3,()=>{if(m.N<1)return;var w=Of(m,0);int n=m.Long(0),t=V(6,3,1,1),cx=n/2,cy=m.ys[m.N-1]+(m.Y1-m.ys[m.N-1])*6/10;if(m.N>1){w.Box(cx-(t+1)/2,m.ys[m.N-1]+V(6,3,1,1),0,cx-(t+1)/2+t+(n%2==0&&Q>1?1:0),m.Y1-V(6,3,1,1),m.th,G);w.Box(V(10,5,1,1),cy,0,n-V(10,5,1,1),cy+t,m.th,G);if(Q<2){w.Box(cx-(t+1)/2,m.ys[m.N-1]+V(6,3,1,1),0,cx-(t+1)/2+t,m.Y1-V(6,3,1,1),3-Q,0);w.Box(V(10,5,1,1),cy,0,n-V(10,5,1,1),cy+t,3-Q,0);}}});
   Do(1,()=>{g.Box(X(9),0,0,X(16),hw,Wall0,S);g.Box(X(16)-Wall0,0,0,X(16),hw,X(9),S);});Do(3,()=>{var q=new Mass{x0=X(9),x1=X(16),z0=0,z1=X(9),low=0,ys=new[]{0,hw},th=Wall0,wall=S,skin=m.skin,no=77};Haut(Of(q,0),q.Long(0),0,q,0);Haut(Of(q,3),q.Long(3),0,q,3);});Do(4,()=>{var w=g.At(X(9),0,0);int n=X(16)-X(9);if(Q<3)w.Box(n/2,B(1.4),0,n/2+B(2.4),B(1.4)+V(6,3,1,1),Wall0,0);});Platte(9,0.5,15.5,9,V(4,2,1,1),V(4,2,1,1),P,P2,0);if(things){Kugel(12.6,4.4,1);Kugel(11,5.8,0.6);Bank(13.4,7.6,V(4,2,1,1));}if(m.N>1)Rail(9,9,16,16,b.Y1,"?fl");Garten(-1,-4,17,0,17);
  }
  void Tropic()
  {
   int y=B(ground>0?0.8:0.5);if(ground>0)Platte(-1,-9,22,13,y,y,P,T,0);else{Platte(5,2.9,16,11,y,y,P,T,0);Platte(-0.4,-7,5,2.9,y,y,P,T,0);Platte(16,-7,21.4,2.9,y,y,P,T,0);Platte(5,0.6,16,2.9,y,y,P,T,0);}var m=Bx(5,3,16,11,y,St("3.6"),0,-1,"LK");var l=Bx(-0.4,-7,5,0.6,y,"3.2",0,-1,"B");var r=Bx(16,-7,21.4,0.6,y,"3.2",0,-1,"B");foreach(var q in new[]{m,l,r}){q.loft="o";Dach(q,5,1.15,1.6);for(int s=0;s<4;s++)if(q==m)Fr(q,s,s==0?"g10:0:9":s==2?". w1.6*3 .":". g3 . v1.6 .");}Fr(l,3,".3 g3.6:0:9 . v1.6 .3");Fr(l,0,". v2 . w1.4 .");Fr(l,1,". v1.6 . w1.4 .");Fr(l,2,". w1.2 .");Fr(r,1,".3 v1.6 . g3.6:0:9 .3");Fr(r,0,". w1.4 . v2 .");Fr(r,3,". w1.4 . v1.6 .");Fr(r,2,". w1.2 .");foreach(double x in new[]{5.2,8.7,12.3,15.8})Post(x,1.6,y,m.Y1,0.45,W2,true);if(ground>0)foreach(double x in new[]{6.2,14.8})foreach(double z in new[]{-6.6,-3.2,0.2})Post(x,z,y,l.Y1,0.3,W2,true);
   if(ground>0)Becken(7.4,-8,13.6,-0.6,y);if(ontop&&Q<3)foreach(var q in new[]{m,l,r})Do(5,()=>{int cx=(q.x0+q.x1)/2,cz=(q.z0+q.z1)/2,h=Hoch(cx,cz);g.Box(cx-V(2,1,0,0),h,cz-V(2,1,0,0),cx+V(2,1,1,1),h+B(0.7),cz+V(2,1,1,1),W2);g.Box(cx-V(4,2,1,1),h+B(0.2),cz-V(4,2,1,1),cx+V(4,2,2,2),h+B(0.4),cz+V(4,2,2,2),W2);});if(things){Stuhl(5.9,-5,y);Stuhl(14.6,-4,y);Schirm(14.7,-6,y);Kuebel(4.6,2.2,y);Kuebel(16.4,2.2,y);Laterne(6.6,1.2,y);Laterne(14.4,1.2,y);}if(ground>0)Rail(-1,-9,22,13,y,"?lr");Stufen(10.5,ground>0?-9:0.6,0,4,y,0,P);Lot(-1.6,23);
  }
  // ---- houses after more real ones ----
  void Cottage()
  {
   // brick, white stones at the corners, a hall with the stairs in a cross gable between two big rooms, an attic under broken slopes
   string st=St("3.3");int y=B(0.9);var m=Bx(0,2,23,10,y,st,0,-1,"LKBB");var q=Bx(8,0,15,2,y,st,0,-1,"-");m.loft="BWB";q.loft="-";byte s2=S2;Do(1,()=>{foreach(var p in new[]{m,q})Shell(g,p.x0-V(2,1,0,0),p.z0-V(2,1,0,0),p.x1+V(2,1,0,0),p.z1+V(2,1,0,0),0,y-V(2,1,0,0),V(8,4,2,1),s2);});Do(2,()=>{for(int i=0;i<q.N;i++)g.Box(q.x0+q.th,q.ys[i],q.z1-q.th,q.x1-q.th,q.ys[i+1]-Slab,m.z0+m.th,0);});
   Dach(m,9,1,0.45,0.2);Dach(q,4,1.15,0.45,0.45,0,0,0.6,0);Fr(q,0,". w0.9:0.8:2.4 .4 e1.9:0:2.7 .4 w0.9:0.8:2.4 .",". w1.2 . w1.2 .");foreach(int s in new[]{1,3})Fr(q,s,". w0.8:0.8:2.4 .");Fr(m,0,". w1.3:0.6:2.5 . w1.3:0.6:2.5 . x7.2 . w1.3:0.6:2.5 . w1.3:0.6:2.5 .",". w1.3 . w1.3 . x7.2 . w1.3 . w1.3 .");Fr(m,2,". w1.3:0.6:2.5 . w1.3:0.6:2.5 . D2:0:2.6 . w1.3:0.6:2.5 . w1.3:0.6:2.5 .",". w1.3*5 .");foreach(int s in new[]{1,3}){Fr(m,s,". w1.3:0.6:2.5 . w1.3:0.6:2.5 .",". w1.3 . w1.3 .");Giebel(m,s,"w1.6");}Giebel(q,0,"a1.7");
   foreach(var p in new[]{m,q}){Ecken(p,V(8,4,1,1),V(1,1,0,0),T,true);Belt(p,p.Y1,V(6,3,1,1),V(2,1,1,0),T);}Belt(m,y+V(4,2,1,1),V(4,2,1,1),V(1,1,0,0),T);Schorn(18.4,7.4,1,0.8,1.5,S,Ma("DaubOrange"));if(kx>0.8)Schorn(4.6,7.4,1,0.8,1.5,S,Ma("DaubOrange"));
   Grund(m,"x8(L,x15(h,z7(K,x18.6(W,X))))","x7.8(z6(B,B),x15(h,z6.4(B,x18.6(W,B))))");Stiege(m,8.1,3.6,8.1+2.3/kx,9.8);int yk=y+B(3);Platte(9.4,-1.7,13.6,0,y,y,S2,T);foreach(double x in new[]{9.8,13.2})Post(x,-1.4,y,yk,0.35,T,true);Platte(9.2,-1.9,13.8,0,yk+B(0.35),B(0.35),T);Stufen(11.5,-1.7,0,3,y,0,S2);Stufen(11.5,10,2,2.2,y,0,S2);if(things){Kuebel(8.6,-0.9);Kuebel(14.4,-0.9);Bank(4,1.2);}Lot(-0.6,23.6);Garten(-2,-5,25,0,14);
  }
  void GlassGable()
  {
   // a barn under a steep black roof whose gable is all glass behind a frame of wood, beside it a white cube with the stairs, slats and a balcony
   string st=St("3.3 3.2");var b=Bx(0,0,10,19,0,"3",0,-1,"LK");var c=Bx(10,2.6,20,18,0,st,S2,-1,"OBW");b.loft="B";b.hole=(b.x0+b.th,b.z0+b.th,b.x1-b.th,X(9.6));Dach(b,4,1.3,0.8,0.9);Dach(c,1,0.3,0,-1,0,0,0.45);int nc=c.N;
   // the gable of glass with its crossing bars
   Do(4,()=>{foreach(int s in new[]{0,2}){var w=Of(b,s);int n=b.Long(s),rim0=V(4,2,1,1),d=V(2,1,0,0),y0=s==0?Slab:b.ys[1]+B(0.3),p=B(2.5),hw=B(1),hd=Slab+B(2.4);for(int x=V(6,3,1,1);x<n-V(6,3,1,1);x++){int top=b.Y1-Slab;while(top<b.Y1+B(14)&&w.Get(x,top,b.th-1)!=0)top++;top-=V(6,3,1,1);if(top<=y0)continue;w.Box(x,y0,0,x+1,top,b.th,0);for(int yy=y0;yy<top;yy++){int u=x-n/2;bool bar=Q<3&&(Mod1(u+yy-y0,p)<V(2,1,1,1)||Mod1(u-yy+y0,p)<V(2,1,1,1))||yy<y0+V(2,1,1,0)||yy>=top-V(2,1,1,0)||Q==2&&x==n/2;if(s==0&&Q<2&&Abs(u)<hw+2&&yy<hd+2)bar=Abs(u)>=hw||yy>=hd||u==0;w.Set(x,yy,d,bar?F:G);}}if(s==0&&Q<2){if(doorsOpen){w.Box(n/2+1,Slab,0,n/2+hw,hd,b.th,0);w.Box(n/2-hw,Slab,d+1,n/2-1,hd,d+2,G);}Way(w,n/2+hw/2,Slab);}}});
   Do(5,()=>{byte wo=W;int o=B(0.8),e=B(0.9),dk=V(8,4,1,1);for(int x=b.x0-o-2;x<b.x1+o+2;x++)for(int z=b.z0-e;z<b.z0;z++){int yy=b.Y1+B(14);while(yy>0&&g.Get(x,yy-1,z)==0)yy--;while(yy>0&&g.Get(x,yy-1,z)!=0)yy--;if(yy<B(0.5))continue;g.Box(x,yy-dk,z,x+1,yy,z+1,wo);}foreach(int x in new[]{b.x0-o,b.x1+o-B(0.6)}){int yy=B(1);while(yy<b.Y1+B(2)&&g.Get(x+1,yy,b.z0-1)==0)yy++;g.Box(x,0,b.z0-e,x+B(0.6),yy,b.z0,wo);}});
   Fr(b,1,". r3.4:0.5:1.9 . r3.4:0.5:1.9 . w1.4 .");Fr(c,0,". w2.4:0.4:2.5 . e1.6:0:2.5 .",".3 g4.6:0:2.6 .3 v3.6 .3");Fr(c,2,". g3.4:0:2.5 . w1.3 .",". W2 . w1.3 .");Fr(c,3,". W1.8 . w1 . W1.8 .",". w1 . W1.8 . w1 .");if(nc>1){int yb=c.ys[1];Platte(14.4,1.1,20,2.6,yb,V(6,3,1,1),T);Rail(14.4,1.1,20,2.6,yb,"flr",2);}
   Grund(b,"z9.6(L,K)");Grund(c,"x14(h,z8(O,z11.8(W,B)))","x14(c,z8.4(B,z12(W,B)))");Stiege(c,10.3,7.4,13.8,17.6);Pforte(b,c,6.4);if(things){Kuebel(17.6,1.8);Kugel(12,0.4,0.5);}if(ontop)Sonne(b,3);Lot(-1,20.4);Garten(-2,-5,22,0,20);
  }
  static int Mod1(int a,int b)=>(a%b+b)%b;
  void OneSlab()
  {
   // two white storeys, the upper one stands out over the entrance on two posts; one thin slab covers all, blue glass before the terraces
   string st=St("3.4 3.3");int n=st.Split(' ').Length;var a0=Bx(0,5,17,19,0,st.Split(' ')[0],0,-1,"LKW");Mass u=a0;if(n>1){u=Bx(3,0.6,14.4,19,a0.Y1,string.Join(" ",st.Split(' ')[1..]),0,-1,"BBW");foreach(double x in new[]{3.5,13.9})Post(x,1.1,0,a0.Y1-Slab,0.45,S);Do(2,()=>{int e=V(3,2,1,1);g.Box(a0.x0+e,a0.Y1-1,a0.z0+e,u.x0,a0.Y1,a0.z1-e,P);g.Box(u.x1,a0.Y1-1,a0.z0+e,a0.x1-e,a0.Y1,a0.z1-e,P);g.Box(u.x0,a0.Y1-V(8,4,1,1),u.z0,u.x1,a0.Y1-Slab,a0.z0,S);});Rail(0,5,3,19,a0.Y1,"fbr",2);Rail(14.4,5,17,19,a0.Y1,"fbl",2);}Dach(u,2,0,1.6);
   Fr(a0,0,".3 g3.6:0:2.8 .4 e2.4:0:2.7 .4 g7.4:0:2.8 .3");Fr(a0,1,". r3.4 . w1.5 . r3 .");Fr(a0,3,". r3 . n0.6 . w1.5 .");Fr(a0,2,". g4.4:0:2.8 . w1.4 . w1.4 .");if(n>1){Fr(u,0,".3 g10.4:0:9 .3");Fr(u,1,". r2.2 . g2.6:0:2.4 . r2.2 . r2.2 .");Fr(u,3,". r2.2 . w1.2 . g2.6:0:2.4 . r2.4 .");Fr(u,2,". r3.4 . w1.6 .");}
   Grund(a0,"x9.6(z12.2(L,K),z12(h,z15.2(W,O)))");if(n>1){Grund(u,"x9.6(z6.6(B,z13(B,B)),z4.6(D,z15(c,W)))");Stiege(u,9.7,5.2,9.7+1.8/kx,11.9);}Belt(a0,a0.Y1,V(9,5,1,1),V(3,2,1,1),T);if(things){Kuebel(2.2,3.8);Kuebel(14.8,3.8);if(n>1)Stuhl(1.4,9,a0.Y1);}Lot(-0.6,17.6);Garten(-2,-5,19,0,21);
  }
  void Patio()
  {
   // four low wings round a court open to the sky: closed to the street, all glass to the court with its pool
   string st=St("3.2");var f=Bx(0,0,19,5.6,0,"3.2",0,-1,"K");var k=Bx(0,13.4,19,19,0,st,0,-1,"LB");var r=Bx(0,5.6,5.6,13.4,0,"3.2",0,-1,"D");var l=Bx(13.4,5.6,19,13.4,0,"3.2",0,-1,"B");foreach(var q in new[]{f,r,l,k})Dach(q,2,0,0.45);Fr(f,0,". n0.6*3 .5 e2.4:0:2.6 .5 h1.6*3 .");Fr(f,2,".2 x5.2 .2 g7:0:2.6 .2 x5.2 .2");Fr(k,0,".2 x5.2 .2 g7:0:2.6 .2 x5.2 .2",". W2*3 .");Fr(r,3,".2 g6.8:0:2.6 .2");Fr(l,1,".2 g6.8:0:2.6 .2");Fr(k,2,". w1.6 . g5:0:2.6 . w1.6 .",". w1.5*4 .");Fr(r,1,". n0.6*3 .");Fr(l,3,". n0.6*3 .");foreach(int s in new[]{1,3}){Fr(f,s,". n0.6 . n0.6 .");Fr(k,s,". w1.6 .");}
   Do(1,()=>{int xa=X(5.6),xb=X(13.4);g.Box(xa,0,xa,xb,Slab,xb,P);if(Q<2)for(int x=xa;x<xb;x++)for(int z=xa;z<xb;z++)if((x-xa)%B(1)==0||(z-xa)%B(1)==0)g.Set(x,Slab-1,z,P2);});if(things){int px=X(7.4),pz=X(8),px1=X(11.6),pz1=X(10.4);Do(5,()=>{g.Box(px-V(4,2,1,1),Slab,pz-V(4,2,1,1),px1+V(4,2,1,1),Slab+V(4,2,1,1),pz1+V(4,2,1,1),T);g.Box(px,Slab,pz,px1,Slab+V(3,1,0,0),pz1,Wa);if(Q>1)g.Box(px,Slab,pz,px1,Slab+1,pz1,Wa);});Kuebel(6.6,12.4,Slab);Kuebel(12.4,6.6,Slab);}
   Grund(f,"x6(K,x13(h,O))");Grund(r,"D");Grund(l,"z9(W,B)");Grund(k,"x6(B,x13.2(L,B))","x6.2(B,x12.8(z16.5(c,W),B))");Lot(-0.6,19.6);Garten(-1,-4,20,0,20);
  }
  void Hill()
  {
   // rooms in a row under a hill of grass that comes down to the ground on three sides; only the front looks out, through arches of glass
   var m=Bx(2,1,23,8.6,0,"3.1",0,-1,"L");int o=B(0.7),th=V(8,4,2,1),Y=m.Y1;most=Max(most,Y+B(4));double Welle0(int x)=>B(0.55)*Sin((x-m.x0)/(double)(m.x1-m.x0)*5.2+0.6);int Hang(int x,int z){double dx=Max(0,Max(m.x0-x,x-m.x1))/(double)B(5.6),dz=Max(0,z-m.z1)/(double)B(5),d=Sqrt(dx*dx+dz*dz);return d>=1||z<m.z0-o?0:(int)((Y+B(0.9)+Welle0(x))*(0.5+0.5*Cos(PI*d)));}
   Do(2,()=>{byte g1=Ma("PaintGreen"),g2=Ma("DaubGreen"),er=Ma("Dirt"),fels=S2;int p=V(4,3,2,2),t=V(5,3,1,1);for(int x=m.x0-B(5.8);x<m.x1+B(5.8);x++)for(int z=m.z0-o;z<m.z1+B(5.2);z++){int top=Hang(x,z);if(top<1)continue;bool drin0=x>=m.x0&&x<m.x1&&z>=m.z0&&z<m.z1,vorn=z<m.z0;int low=drin0?Y:Max(0,top-th);if(!drin0)foreach(var(u,v)in new[]{(1,0),(-1,0),(0,1),(0,-1)}){int q=Hang(x+u,z+v);if(q>0)low=Min(low,Max(0,q-1));}if(!drin0&&(Q>1||top<th+2))low=0;if(vorn&&x>=m.x0-t&&x<m.x1+t)low=Max(Y-V(3,2,1,1),low);else if(z<m.z0+V(6,3,1,1)&&!drin0)low=0;bool stein=z<m.z0+V(6,3,1,1)&&!drin0;for(int yy=low;yy<top;yy++)g.Set(x,yy,z,vorn&&z<m.z0-o+t?T:yy>=top-V(3,2,1,1)?Hash01((x+9000)/p,(z+9000)/p,3)<0.4?g1:g2:stein?fels:er);if(vorn&&z<m.z0-o+t)g.Set(x,top,z,T);}});
   m.roof=null;Fr(m,0,".3 a4:0:2.6 .4 a4.4:0:2.6 .4 e1.8:0:2.5 .4 a3.4:0:2.6 .3");Grund(m,"z5.6(x8(B,x11.8(h,x17.4(L,K))),x6.4(W,x15.4(c,x19.6(W,X))))");Do(5,()=>{foreach(double x in new[]{4.2,13.4,19.4}){int cx=X(x),cz=X(4),r=B(0.55),h=Hang(cx,cz);if(Q>2)continue;g.Box(cx-r,Y-Slab,cz-r,cx+r,h+V(3,2,1,1),cz+r,0);Drum(g,cx,cz,Y-Slab,h+V(5,3,1,1),r+V(3,2,1,1),V(3,2,1,1),0,T);Drum(g,cx,cz,h+V(4,2,1,1),h+V(6,3,2,2),r+1,0,0,G);}});if(things){Kuebel(9.4,-0.8);Bank(16,-0.6);}Lot(-4,29);Garten(0,-5,25,0,9,false);
  }
  void Rondell()
  {
   // two round floors of glass between white slabs, the stairs at the back in a round of walls
   double R0=Max(X(8),Kd+B(2.4)),ri=Min(X(2.4),R0-V(5,3,1,1)-Kd);int cx=(int)R0+B(0.6),cz=cx,n=Clamp(a["storeys"]==0?2:a["storeys"],1,4),hh=Max(B(2.9),(int)Round(B(3.4)*ky)),th=V(4,2,1,1),yt=n*hh+Slab,f=(int)R0+B(1.4);most=yt+B(5);byte s1=S,gl=G,fr=F,t=T,fl=Fl,r=R;double fk=(R0-th)/kx/U;var ke=Ker(cx,cz+(int)ri+Kd/2,0,"T");all.Add(new Mass{x0=cx-(int)R0,x1=cx+(int)R0,z0=cz-(int)R0,z1=cz+(int)R0,low=0,th=th,wall=S,use="-",loft="-",no=all.Count,ys=new[]{Slab,yt}});
   Do(1,()=>{for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>R0+B(1.1))continue;double an=Atan2(x+0.5,-z-0.5);bool wand=Abs(an)>2.05,post=Q<3&&Abs(an*24/(2*PI)-Round(an*24/(2*PI)))*2*PI*d/24<Vd(1.4,0.8,0.6,0.5);for(int i=0;i<=n;i++){int y=Slab+i*hh;if(d<=R0)g.Box(cx+x,i==0?0:y-Slab,cz+z,cx+x+1,y,cz+z+1,i==0?fl:i==n?r:fl);else if(i>0)g.Box(cx+x,y-V(7,4,1,1),cz+z,cx+x+1,y+(i==n?V(3,2,1,1):0),cz+z+1,t);if(i==n||d>R0||d<=R0-th)continue;if(wand){bool fen=Abs(Abs(an)-2.45)<0.16;for(int yy=y;yy<y+hh-Slab;yy++){bool off=fen&&yy>=y+B(0.9)&&yy<y+B(2.3);g.Set(cx+x,yy,cz+z,off?(d>R0-V(2,1,1,1)-0.01?gl:(byte)0):s1);}}else if(d>R0-V(2,1,1,1)-0.01||Q>1)g.Box(cx+x,y,cz+z,cx+x+1,y+hh-Slab,cz+z+1,post?fr:gl);}}});for(int i=1;i<n;i++){int y=Slab+i*hh,rr=(int)R0+B(1),rh=V(15,8,4,2);Do(5,()=>{for(int x=-rr-1;x<rr+1;x++)for(int z=-rr-1;z<0;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>rr||d<=rr-1.1||Abs(Atan2(x+0.5,-z-0.5))>1.5)continue;g.Box(cx+x,y,cz+z,cx+x+1,y+rh,cz+z+1,G);g.Set(cx+x,y+rh,cz+z,M);}});}
   Do(4,()=>{for(int i=0;i<n;i++){var w=g.At(cx,0,cz-(int)R0);int y=Slab+i*hh,hw=B(0.9),h=B(2.4);w.Box(-hw-V(2,1,1,1),y,-1,hw+V(2,1,1,1),y+h+V(2,1,1,1),V(6,4,1,1),F);w.Box(-hw,y,-2,hw,y+h,V(7,5,1,1),doorsOpen&&Q<2?(byte)0:G);Way(w,0,y);}});double al=Asin(Min(1,B(1.75)/(ri+1)))+0.05,weit=Max(2.4,Asin(Min(1,B(0.65)/ri))*fk+0.2);string u0=Z2(al*fk),u1=Z2((2*PI-al)*fk),kern=Z2(ri/kx/U),m0=Z2(PI*fk-weit),m1=Z2(PI*fk+weit),v0=Z2(al*fk+5),v1=Z2((2*PI-al)*fk-8);
   Do(6,()=>Geschosse(new List<Kern>{ke},L,(i,k)=>i==0?$"z{kern}(c,x{u0}(k,x{v0}(W,x{m0}(K,x{m1}(c,x{v1}(L,x{u1}(O,k)))))))":$"z{kern}(c,x{u0}(k,x{v0}(W,x{m0}(B,x{m1}(D,x{v1}(B,x{u1}(B,k)))))))",(i,k)=>new[]{new Blatt{ox=cx,oz=cz,r=R0-th,an=-PI,x0=0,x1=2*PI*(R0-th),z0=0,z1=R0-th}}));if(ontop)Do(5,()=>{Drum(g,cx,cz,yt,yt+B(0.6),B(1.4),V(4,2,1,1),0,T);Drum(g,cx,cz,yt+B(0.6),yt+B(0.6)+V(2,1,1,1),B(1.4),0,0,G);});if(things){Kuebel(6.4,-0.8);Kuebel(10.8,-0.8);}Lot(-0.6,17.8);Garten(-1,-5,18,0,18);
  }
  static string Z2(double v){int q=(int)Round(v*100);return(q<0?"-":"")+Abs(q)/100+"."+(Abs(q)%100).ToString("00");}
  void Slats()
  {
   // a narrow house between others: the garage and the door below, over them panels of wooden slats, some pushed aside
   var m=Bx(0,0,7,14,0,St("3.1 3.1 3"),0,-1,"KLB");int n=m.N;Dach(m,1,0.3,0,-1,0,0,0.9);Fr(m,0,".2 G3.3:0:2.5 .3 d1.3:0:2.4 .3",".15 g6.3:0:2.7 .15");Fr(m,2,".15 g6.3:0:2.7 .15",".15 g6.3:0:2.7 .15");foreach(int s in new[]{1,3})Fr(m,s,"-",". h0.8 . h0.8 .");byte wo=W,w2=W2,me=F;Do(5,()=>{var w=Of(m,0);int l=m.Long(0),z0=-B(0.4),z1=z0+V(3,2,1,1),p=V(5,3,2,2),k=6;for(int i=1;i<n;i++){int ya=m.ys[i],yb=m.ys[i+1];w.Box(0,ya-V(4,2,1,1),z0,l,ya,0,me);w.Box(0,yb-V(6,3,1,1),z0,l,yb-V(3,2,0,0),0,me);for(int j=0;j<k;j++){int a0=Edge(l,k,j),a1=Edge(l,k,j+1);if(Hash01(j,i,seed+3)<0.34)continue;for(int x=a0+1;x<a1-(Q<2?1:0);x++)if(Q>1?(x+i)%2==0:(x-a0)%p<V(3,2,1,1))w.Box(x,ya,z0,x+1,yb-V(6,3,1,1),z1,(x/p)%3==0?w2:wo);}}});
   Do(5,()=>{var w=Of(m,0);int y=m.ys[1]-V(8,4,1,1);w.Box(0,y,-B(0.7),m.Long(0),y+V(4,2,1,1),0,T);});Grund(m,"z6.8(x3.3(h,G),K)","z7.6(x3.3(c,O),L)","z7.6(x3.3(c,W),B)");Stiege(m,0.3,1,3.2,7.5);if(things&&no==0)Kuebel(6.4,-1);if(ontop){}Lot(0,7);if(ground>0)Garten(0,-3,7,0,15);
  }
  void Huf()
  {
   // dark posts and beams, between them glass or white fields, a wide roof over all and the gables all glass
   var m=Bx(0,0,14,10.4,0,St("3"),0,-1,"LKB");m.loft="BWB";Dach(m,3,0.62,1.3,1.6);string p0="g2:0.12:2.6";Fr(m,0,$".12 {p0} .12 e2:0:2.5 .12 {p0} .12 {p0} .12 g2:0:2.6 .12 {p0} .12");Fr(m,2,$".12 {p0} .12 {p0} .12 g2:0:2.6 .12 x2 .12 w2:1.1:2.4 .12 {p0} .12");Fr(m,1,".12 g2.3:0.12:2.6 .12 x2.3 .12 x2.3 .12 g2.3:0.12:2.6 .12");Fr(m,3,".12 g2.3:0.12:2.6 .12 w2.3:1.1:2.4 .12 x2.3 .12 g2.3:0.12:2.6 .12",".12 g2.3:0.12:2.6 .12 x2.3 .12 g2.3:0:2.5 .12 x2.3 .12");foreach(int s in new[]{1,3})Giebel(m,s,"g");
   Do(5,()=>{byte bk=W;int t=V(4,2,1,1),o=V(2,1,0,0);for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),k=s%2==0?6:4;if(Q>2)k=2;for(int i=0;i<=k;i++){int x=Clamp(Edge(n,k,i)-t/2,0,n-t);w.Box(x,m.low,-o-1,x+t,m.Y1,0,bk);if(i%2==0&&s%2==0){w.Box(x,m.Y1-V(8,4,1,1),-B(1.2),x+t,m.Y1-V(4,2,0,0),0,bk);}}foreach(int yy in m.ys)if(yy>m.low+Slab)w.Box(0,yy-V(5,3,1,1),-o-1,n,yy,0,bk);}});
   Grund(m,"x7.8(z5.6(L,K),z6(h,x11(W,O)))","x7.8(z5.6(B,B),z6(h,x11(W,B)))");Stiege(m,8.2,2.4,13.7,5.9);if(m.N>1){int y=m.ys[1];Platte(14,2.4,15.4,8,y,V(5,3,1,1),W);Rail(14,2.4,15.4,8,y,"fbl",2);}if(things){Kuebel(7.8,-1);Kuebel(12.2,-1);Holz(-0.4,7);}if(ontop)Sonne(m,3);Lot(-1.8,15.8);Garten(-2,-5,16,0,12);
  }
  void Dome()
  {
   double r=6;int y=ground>0?B(0.4):0,rv=X(r),th=Wall0,cx=X(6.5),cz=X(6.5),k=Q>1?1:1;double hi=rv*0.92*ky;if(y>0)Platte(-0.6,-2.4,13.6,13.6,y,y,P,T,0);byte s=R,s2=R2,t=T;var m=new Mass{x0=cx-rv*7/10,x1=cx+rv*7/10,z0=cz-rv*7/10,z1=cz+rv*7/10,low=y,th=1,wall=S,use="LKBW",no=all.Count,hollow=true,ys=a["storeys"]==1?new[]{y,y+B(3)}:new[]{y,y+B(2.9),y+(int)(hi*0.8)}};if(m.ys[^1]-m.ys[0]<B(3)||m.N>1&&m.ys[2]-m.ys[1]<B(2.2))m.ys=new[]{y,y+B(3)};if(y==0){m.ys[0]=Slab;Do(1,()=>{for(int x=-rv;x<rv;x++)for(int z=-rv;z<rv;z++)if(Sqrt(Sq(x+0.5)+Sq(z+0.5))<rv-1&&g.Get(cx+x,0,cz+z)==0)g.Box(cx+x,0,cz+z,cx+x+1,Slab,cz+z+1,Fl);});}all.Add(m);most=y+(int)hi+B(4);int rows=V(6,6,3,3);
   Do(1,()=>{int no=0;for(int x=-rv-1;x<=rv;x++)for(int z=-rv-1;z<=rv;z++)for(int yy=0;yy<hi+1;yy++){double dx=(x+0.5)/rv,dz=(z+0.5)/rv,dy=(yy+0.5)/hi,d=Sqrt(dx*dx+dy*dy+dz*dz);if(d>1||(1-d)*rv>th+Vd(0,0,0.4,0.7))continue;double lat=Asin(Min(1,dy/d))/(PI/2)*rows,an=Atan2(dx,-dz)/(2*PI)+1;int row=(int)lat;double cnt=Max(5,Round(4.2*rows*Cos((row+0.5)/rows*PI/2))),u=an*cnt+(row&1)*0.5,fu=u-Floor(u),fv=lat-row;double tri=Abs(fu-0.5)*2;bool line=Q<3&&(fv<Vd(0.07,0.1,0.13,0)||Abs(tri-(1-fv))<Vd(0.09,0.13,0.15,0));bool outer=(1-d)*rv<V(2,1,1,1);byte b=line&&outer?t:skin==0&&tiles!=4?S:Hash01((int)Floor(u),row,tri>1-fv?4:5)<0.3?s2:s;if(no==0)g.Set(cx+x,y+yy,cz+z,b);}for(int i=1;i<m.N;i++)for(int x=-rv;x<rv;x++)for(int z=-rv;z<rv;z++){double lim=rv*Sqrt(Max(0,1-Sq((m.ys[i]-y)/hi)))-th;if(Sqrt(Sq(x+0.5)+Sq(z+0.5))<lim&&g.Get(cx+x,m.ys[i]-1,cz+z)==0)g.Box(cx+x,m.ys[i]-Slab,cz+z,cx+x+1,m.ys[i],cz+z+1,Fl);}});
   Do(4,()=>{for(int q=0;q<4;q++){var w=g.At(cx,0,cz,q);int n=B(q==0?3:2.6),h=B(2.7),z0=-rv-B(q==0?0.5:0.1),up=n/2;for(int x=-n/2;x<n-n/2;x++)for(int yy=0;yy<h+up;yy++){int e=Min(x+n/2,n-n/2-1-x),lid=h+Min(e,up)*7/10;if(yy>=lid)continue;bool wall=e<V(4,2,1,1)||yy>=lid-V(4,2,1,1);for(int z=z0;z<-rv/3;z++){double d=Sqrt(Sq((x+0.5)/rv)+Sq((yy+0.5)/hi)+Sq((z+0.5)/rv));bool front=z<z0+V(4,2,1,1);if(d<1-th/(double)rv)break;if(d>1||front){if(wall||front)w.Set(x,y+yy,z,yy>=lid-V(4,2,1,1)?s:S);}else if(!wall)w.Set(x,y+yy,z,0);}}if(q==0)Tuer(w.At(0,0,z0),-B(1),B(1),y,y+B(2.25),V(4,2,1,1),'e',q);else{w.Box(-B(0.8),y+B(0.6),z0,B(0.8),y+B(2.3),z0+V(4,2,1,1),0);Glas(w,-B(0.8),B(0.8),y+B(0.6),y+B(2.3),z0+V(2,1,0,0),Pane(q),pane,1);}}if(Q<3)for(int i=0;i<6;i++){double an=(i+0.5)*PI/3;int hx=cx+(int)(Sin(an)*rv*0.62),hz=cz-(int)(Cos(an)*rv*0.62),e=B(0.55);for(int x=-e;x<e;x++)for(int z=-e;z<e;z++)for(int yy=(int)(hi*0.5);yy<=hi;yy++){double d=Sqrt(Sq((hx-cx+x+0.5)/rv)+Sq((yy+0.5)/hi)+Sq((hz-cz+z+0.5)/rv));if(d<=1&&(1-d)*rv<=th){bool fr=Abs(x+0.5)>e-V(2,1,1,1)||Abs(z+0.5)>e-V(2,1,1,1);if((1-d)*rv<V(2,1,1,1))g.Set(hx+x,y+yy,hz+z,fr?F:Pane(i+30));else if(!fr)g.Set(hx+x,y+yy,hz+z,0);}}}});
   if(ontop)Do(5,()=>{int h=Hoch(cx,cz);while(h>y&&g.Get(cx-1,h-1,cz-1)==0)h--;Drum(g,cx,cz,h-V(2,1,1,1),h+V(4,2,1,1),B(0.7),0,6,F);Drum(g,cx,cz,h+V(4,2,1,1),h+V(6,3,2,2),B(0.5),0,6,G);});if(y>0){Rail(-0.6,-2.4,13.6,13.6,y,"?lr");Stufen(6.5,-2.4,0,2.6,y,0,P);}if(things){Kuebel(2.6,-1.6,y);Kuebel(10.4,-1.6,y);Bank(3.4,-1.6,y);Holz(13.1,6);}Lot(-0.8,13.8);if(ground>0)Garten(-1,-6,14,0,14,false);
  }
  void Luxury()
  {
   string rest=a["storeys"]>0?St("3.4"):"3.4 3.4";int n=rest.Split(' ').Length;var gr=Bx(2,2,18,12,0,"3.5",0,-1,"LKO");var ga=Bx(18,4,24,12,0,"3.5",S2,Sk(3),"G");Fr(gr,0,"g5 .3 e2.2:0:2.9 .3 g6 .3");Fr(gr,1,"g4 . w1.6 .");Fr(gr,2,". r3 . w1.6 . d1.1 .");Fr(ga,0,". G4.6:0:2.7 .");Fr(ga,3,". h2 . h2 .");Dach(ga,1,0.3,0,-1,0,0,0.35);Mass up=gr;int y=gr.Y1;for(int i=1;i<n;i++){var b=i%2==1?Bx(-1.6,-0.6,13,10,y,"3.4",0,-1,"BBW"):Bx(5,1.6,20,11,y,"3.4",0,-1,"BO");Fr(b,0,i%2==1?".3 g8.4:0:9 .3 v3.4 .3":".3 v3 .3 g8:0:9 .3");Fr(b,1,". r3 . w1.6 .");Fr(b,3,". g3.4 . n0.6 . n0.6 .");Fr(b,2,". r3 . w1.6 . r2 .");int o=V(8,4,1,1);byte t=T;Do(5,()=>{for(int s=0;s<4;s++){var w=Of(b,s);int l=b.Long(s);foreach(int yy in new[]{b.low,b.Y1-V(6,3,1,1)})for(int x=-o;x<l+o;x++)for(int z=-o;z<0;z++)if(w.Get(x,yy,z)==0)w.Box(x,yy,z,x+1,yy+V(6,3,1,1),z+1,t);}});if(i==1)Rail(13,2,18,12,y,"fbl",2);if(i==2)Rail(-1.6,-0.6,5,10,y,"fbr",2);up=b;y=b.Y1;}Dach(up,1,0.3,n>1?0.5:0,-1,0,0,0.35);if(n>1){Post(-1,0.2,0,gr.Y1,0.35,M);Post(-1,9.4,0,gr.Y1,0.35,M);}if(ontop){if(Q<3&&roofK<3)Do(7,()=>{int yy=up.Y1;for(int i=0;i<3;i++){int x0=up.x0+B(3+i*3),z0=up.z0+B(3),h=Hoch(x0,z0);for(int v=0;v<B(1.6);v++)g.Box(x0,h+v/3,z0+v,x0+B(2.2),h+v/3+V(2,1,1,1),z0+v+1,Ma("BlueGlass"));}});}
   if(ground>0)Deck(13.4,-6.4,21,-0.8,Slab+V(2,1,1,1),V(2,1,1,1),false,7);if(things){Kuebel(8.6,1.1);Kuebel(17.2,1.1);Kugel(20,2.4,0.6);}Garten(-3,-6,25,0,13);
  }
  void Town()
  {
   string st=St("3.4 3.2 3");var m=Bx(0,2,7,13,0,st,0,-1,"LKBB");m.loft="BB";int nn=m.N;Fr(m,0,". e1.4 . q2.6:0.6:2.7 .3",". w1.4 . w1.4 . w1.4 .",". w1.2 . w1.2 . w1.2 .");Fr(m,2,". d1.1 . w2 .",". w1.4 . w1.4 .");if(no==0)Fr(m,1,"-",". h0.9 .");if(no==a["row"]-1)Fr(m,3,"-",". h0.9 .");Ecken(m,V(6,3,1,1),V(1,1,0,0),T);for(int i=1;i<nn;i++)Belt(m,m.ys[i],V(4,2,1,1),V(2,1,1,0),T);Belt(m,m.Y1,V(8,4,2,1),V(4,2,1,1),T);Dach(m,13,0.8,0.25);
   int up=Hash01(no,7,seed)<0.5?1:0;if(m.N>1)Erker(m,0,1.9+up*3.2,1,2.6);Do(5,()=>{if(roofK>0&&roofK<3)return;for(int i=0;i<2;i++){var w=Of(m,0);int c=Edge(m.Long(0),4,1+2*i),n=B(1.3),h=B(1.7),y0=m.Y1+V(4,2,1,1),z0=V(4,2,0,0);for(int z=z0;z<z0+B(2);z++){for(int x=-n/2;x<n-n/2;x++){int e=Min(x+n/2,n-n/2-1-x),lid=h+(Q<2?(int)Round(n*0.3*Sqrt(Max(0,1-Sq(2.0*(x+0.5)/n)))):e>0?1:0);if(z<z0+V(3,2,1,1)||e<V(3,2,1,1))w.Box(c+x,y0,z,c+x+1,y0+lid,z+1,T);w.Box(c+x,y0+lid,z-(z==z0?V(2,1,0,0):0),c+x+1,y0+lid+V(3,2,1,1),z+1,R);}}w.Box(c-B(0.4),y0+V(5,3,1,1),z0,c+B(0.4),y0+h,z0+V(2,1,0,0),0);Glas(w,c-B(0.4),c+B(0.4),y0+V(5,3,1,1),y0+h,z0+V(2,1,0,0),Pane(i+50),pane,1);}});
   int dx=B(0.35);Schorn(0.6,8,0.9,1.6,1.3,S2==T?S:S2,Ma("DaubOrange"));int sx=X(5.7);Platte(4.6,0.6,7,2,V(4,2,1,1),V(4,2,1,1),P);if(things){Gitterzaun(0,0,4.4);Kuebel(3.8,1.2);}Lot(0,7);if(ground>0)Garten(0,-3,7,0,14);
  }
  /// <summary>A low iron fence along the street.</summary>
  void Gitterzaun(double x0,double z,double x1){int a0=X(x0),a1=X(x1),zz=X(z);Do(5,()=>{int h=V(16,8,4,2);for(int x=a0;x<a1;x++){bool post=(x-a0)%V(4,3,2,2)==0;if(post)g.Box(x,0,zz,x+1,h,zz+1,M);g.Box(x,h-V(3,2,1,1),zz,x+1,h-V(2,1,0,0),zz+1,M);if(Q<3)g.Box(x,V(3,2,1,0),zz,x+1,V(4,3,2,1),zz+1,M);}foreach(int e in new[]{a0,a1-V(4,2,1,1)})g.Box(e,0,zz,e+V(4,2,1,1),h+V(3,2,1,1),zz+V(4,2,1,1),S2);});}
  void Dacha()
  {
   int y=B(0.8);var m=Bx(0,3.4,9,12,y,St("3"),0,-1,"LKB");m.loft="BB";var v=Bx(1,0,8,3.4,y,"2.7",0,Sk(0),"D");byte s2=S2;Do(1,()=>{Shell(g,m.x0-V(2,1,0,0),m.z0-V(2,1,0,0),m.x1+V(2,1,0,0),m.z1+V(2,1,0,0),0,y-V(2,1,0,0),V(8,4,2,1),s2);Shell(g,v.x0,v.z0,v.x1,v.z1,0,y-V(2,1,0,0),V(6,3,1,1),s2);});foreach(var q in new[]{m})Dach(q,10,0.92,0.6,0.5);Dach(v,6,0.42,0.5,0.4);int was=pane;pane=a["pane"]>0?pane:2;Fr(v,0,".2 g6.3:0.8:2.2 .2");Fr(v,1,".2 g1.1:0.8:2.2 .3 d1.1 .3 x0.5");Fr(v,3,".2 g2.8:0.8:2.2 .2");pane=was;Fr(m,0,"-",". w1.2 . w1.2 .");Fr(m,1,". w1.1*3 .");Fr(m,3,". w1.1*3 .");Fr(m,2,". w1.1 . w1.1 .");Giebel(m,0,"w1.6:1.7");Giebel(m,2,"w1.2");Ecken(m,V(5,3,1,1),V(1,1,0,0),T);Ecken(v,V(5,3,1,1),V(1,1,0,0),T);
   Do(5,()=>{if(Q>1)return;var w=Of(m,0);int n=m.Long(0);foreach(int s in new[]{0,2}){var p=Of(m,s);for(int x=-B(0.6);x<n+B(0.6);x++){int yy=m.Y1+B(9);int z=-B(0.5);while(yy>m.Y1-B(1)&&p.Get(x,yy-1,z)==0)yy--;if(yy<=m.Y1-B(1))continue;int cut=V(5,3,0,0)+((x+640)%V(6,4,1,1)<V(3,2,1,1)?V(2,1,0,0):0);p.Box(x,yy-V(4,2,0,0)-cut,z-1,x+1,yy,z,T);}}});Stufen(1,2.35,1,1.4,y,0,W);Schorn(3,8.4,0.9,0.9,1.1,Ma("RedBrick"));if(things){Fass(9.9,4.6);Bank(4.4,-1.6);Holz(9.9,9);}Lot(-2.6,10.6);if(ground>0)Garten(-2,-4,10,0,13);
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
  int Sk(int usual)=>a["skin"]>0?skin:usual;
  void Sockel(Mass m,double high,byte c,bool even=false)=>Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),st=V(4,2,1,1);for(int x=0;x<n;x++){int h=m.low+Max(1,B(high)+(even?0:(int)Round((Hash01(x/st,s,m.no+seed)-0.6)*B(0.5))));for(int y=m.low;y<h;y++)if(w.Get(x,y,0)==m.wall)w.Set(x,y,0,c);}}});
  void Belt(Mass m,int y,int h,int o,byte c)=>Do(5,()=>{if(o>0)for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=-o;x<n+o;x++)if(w.Get(Clamp(x,0,n-1),y-1,0)!=0)for(int z=-o;z<0;z++)if(w.Get(x,y-h,z)==0)w.Box(x,y-h,z,x+1,y,z+1,c);}else for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=y-h;yy<y;yy++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,c);}});
  void Ecken(Mass m,int wide,int o,byte c,bool quoins=false)=>Do(5,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),th=V(8,4,1,1);for(int y=m.low;y<m.Y1;y++){int k=quoins&&((y-m.low)/th&1)==1?Max(1,wide*6/10):wide;foreach(int e in new[]{0,1})for(int x=e==0?-o:n-k;x<(e==0?k:n+o);x++){byte b=w.Get(Clamp(x,0,n-1),y,0);if(b==G||b==0)continue;w.Box(x,y,-o,x+1,y+1,1,c);}}}});
  // ---- what is in the walls, told in words from left to right: a letter and a width in blocks ("w1.4"), "." free room, "w1.4*3" as many as fit with a step of three blocks, ":1:2.4" sill and head
  // w window, W tall window, g glass wall, r ribbon, h high window, n slit, o round, a arched, A open arch, d door, D two leaves, e door with side lights, G garage, B barn door, L loft door, q shop window, p panel of the second stone, v slats, c niche, u opening, x wall ----
  List<(char k,int a,int b,string o)>Words(string spec,int n)
  {
   double kw=kx<1?Max(0.75,kx):1+(kx-1)*0.35;var t=new List<string>(spec.Split(' '));double Wd(string s){int e=1;while(e<s.Length&&(char.IsDigit(s[e])||s[e]=='.'))e++;return e>1?Num(s.Substring(1,e-1)):1;}
   double Ww(string s)=>"dDe".IndexOf(s[0])>=0?Max(Wd(s)*kw,Min(Wd(s),1)):Wd(s)*kw;// a door never gets too narrow for a player
   for(int pass=0;pass<9;pass++)
   {
    double fix=0;int stars=0,dots=0;foreach(var s in t)if(s[0]=='.')dots++;else if(s.IndexOf('*')>0)stars++;else fix+=Ww(s);var l=new List<string>();double left=(n/(double)U-fix-dots*0.3)/Max(1,stars);foreach(var s in t){int st=s.IndexOf('*');if(st<0){l.Add(s);continue;}double w0=Ww(s),step=s.Length>st+1&&char.IsDigit(s[st+1])?Num(s.Substring(st+1).Split(':')[0])*Max(0.75,kw):w0+1.3;int c=Max(1,(int)Floor(left/step+0.2));int o1=s.IndexOf(':');string one=s.Substring(0,st)+(o1>0?s.Substring(o1):"");l.Add(".");for(int i=0;i<c;i++){l.Add(one);l.Add(".");}}
    var q=new List<string>();foreach(var s in l)if(s[0]!='.'||q.Count==0||q[^1][0]!='.'||s.Length>1){if(s[0]=='.'&&q.Count>0&&q[^1]==".")q[^1]=s;else q.Add(s);}
    double sum=0,free=0;foreach(var s in q)if(s[0]=='.')free+=s.Length>1?Num("0"+s):1;else sum+=Max(1,Ww(s)*U);double least=free*V(5,3,1,1),f=sum+least>n?(n-least)/Max(1,sum):1;int things=0;foreach(var s in q)if(s[0]!='.')things++;if(f<0.6&&things>1){int cut=-1;for(int i=0;i<t.Count;i++)if(t[i][0]!='.'&&"dDeGBA".IndexOf(t[i][0])<0)cut=i;if(cut<0)for(int i=0;i<t.Count;i++)if(t[i][0]!='.')cut=i;t.RemoveAt(cut);continue;}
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
     string row=rows[Min(i,rows.Length-1)];if(row==""||row=="-")continue;int y=m.ys[i],h=m.ys[i+1]-Slab-y;if(i==0&&m.low>0)y=m.ys[0];var l=Words(row,n);for(int j=0;j<l.Count;j++){var(k,a0,b0,o)=l[j];if(Q<2&&"dDeA".IndexOf(k)>=0&&m.hollow&&n>b0-a0+2*m.th+6){int e0=m.th+2,by=a0<e0?e0-a0:b0>n-e0?n-e0-b0:0;a0+=by;b0+=by;}int gl=j+1<l.Count?a0-l[j+1].b:a0,gr=j>0?l[j-1].a-b0:n-b0;Teil(w,m,k,a0,b0,y,h,o,Min(gl,gr),i*31+j*7+s*101+m.no*53,i);}
    }
   });
  }
  bool Zu(Pen w,int x0,int x1,int y0,int y1,int th){int st=V(6,3,1,1);foreach(int z in new[]{-V(4,3,1,1),-V(9,5,2,1)})for(int x=x0;x<x1+st;x+=st)for(int y=y0;y<y1+st;y+=st)if(w.Get(Min(x,x1-1),Min(y,y1-1),z)!=0)return true;return w.Get(x0,(y0+y1)/2,th-1)==0||w.Get(x1-1,(y0+y1)/2,th-1)==0||w.Get((x0+x1)/2,y1-1,th-1)==0;}
  Func<Pen,Mass,char,int,int,int,int,int,int,int,int,bool>more;
  byte Pane(int no)=>lit>0&&Hash01(no,seed,77)*100<lit?Lt:G;
  void Teil(Pen w,Mass m,char k,int x0,int x1,int y,int h,string opt,int gap,int no,int lev)
  {
   int n=x1-x0,th=m.th;double lo=0,hi=9;switch(k){case 'w':lo=0.95;hi=2.35;break;case 'W':lo=0.35;hi=2.6;break;case 'r':lo=1.1;hi=2.3;break;case 'h':lo=1.75;hi=2.5;break;case 'n':lo=0.4;hi=9;break;case 'o':lo=1.2;hi=2.4;break;case 'a':lo=0.8;hi=2.6;break;case 'A':hi=2.7;break;case 'd':case 'D':case 'e':hi=2.25;break;case 'G':hi=2.4;break;case 'B':hi=3;break;case 'L':lo=0.1;hi=2;break;case 'q':lo=0.5;hi=2.6;break;case 'u':hi=2.4;break;case 'c':lo=0.6;hi=2.2;break;}
   if(opt!=""){var q=opt.Split(':');if(q[0]!="")lo=Num(q[0]);if(q.Length>1&&q[1]!="")hi=Num(q[1]);}bool door="dDeGBuA".IndexOf(k)>=0;int ya=y+B(lo),yb=Min(y+h-V(4,2,1,1),y+B(hi));if(k=='p'||k=='v'||k=='x'){ya=y;yb=y+h;}if(yb-ya<V(6,3,2,1))yb=Min(y+h,ya+V(6,3,2,1));if(k=='x'||yb<=ya)return;if(Zu(w,x0,x1,ya,yb,th))return;if(Q<2&&"pvxo".IndexOf(k)<0)w.Box(x0,ya,-V(2,1,0,0),x1,yb,0,0);if(more!=null&&more(w,m,k,x0,x1,y,h,ya,yb,no,lev))return;
   switch(k)
   {
    case 'p':for(int x=x0;x<x1;x++)for(int yy=ya-(lev>0?Slab:0);yy<yb+Slab;yy++)if(w.Get(x,yy,0)!=0)w.Set(x,yy,0,m.wall2);return;
    case 'v':{int p=V(4,2,2,2),t=V(2,1,1,1),o=V(3,2,1,1);for(int x=x0;x<x1;x++)if((x-x0)%p<t)w.Box(x,ya,-o,x+1,yb+Slab,0,W);else if(Q<3)w.Box(x,ya,0,x+1,yb,1,m.wall2);return;}
    case 'c':w.Box(x0,ya,0,x1,yb,Max(1,th/2),0);for(int x=x0;x<x1;x++)w.Box(x,ya,th/2,x+1,yb,th/2+1,m.wall2);return;
    case 'u':w.Box(x0,ya,0,x1,yb,th,0);Rahmen(w,x0,x1,ya,yb,T);Way(w,(x0+x1)/2,ya);return;
    case 'A':case 'a':Bogen(w,x0,x1,ya,yb,th,k=='A',no);return;
    case 'o':{var o=new Win{r=n/2.0,head=9,h=(ya+yb)/2-y,back=V(3,2,1,0),glass=1,G=Pane(no),B=F,M=F,T=T,S=T,cols=n>V(12,6,9,9)?2:1,rows=0,frame=Q<2?1:0,step=Q==0?new[]{-1,-1}:Q==1?new[]{-1}:new int[0]};Put(w,x0+x1,y,o,th);return;}
    case 'd':case 'D':case 'e':Tuer(w,x0,x1,ya,yb,th,k,no);Way(w,(x0+x1)/2,ya);return;
    case 'G':Tor(w,x0,x1,ya,yb,th,no);return;
    case 'B':case 'L':Scheune(w,x0,x1,ya,yb,th,k=='L',no);return;
    default:Fenster(w,m,k,x0,x1,ya,yb,th,gap,no);return;
   }
  }
  void Rahmen(Pen w,int x0,int x1,int y0,int y1,byte c,bool sill=false)
  {
   if(rim==0||Q>2)return;int f=V(3,2,1,1),o=V(1,1,0,0);void Bit(int a0,int b0,int a1,int b1,byte q){for(int x=a0;x<a1;x++)for(int y=b0;y<b1;y++)if(w.Get(x,y,V(2,1,0,0))!=0)w.Box(x,y,-o,x+1,y+1,1,q);}
   switch(rim){case 1:Bit(x0-f,y0-(sill?f:0),x0,y1+f,c);Bit(x1,y0-(sill?f:0),x1+f,y1+f,c);Bit(x0,y1,x1,y1+f,c);if(sill)Bit(x0,y0-f,x1,y0,c);break;case 2:Bit(x0-f,y1,x1+f,y1+f+V(1,0,0,0),c);if(sill)Bit(x0-f,y0-f,x1+f,y0,c);break;case 3:{int hh=V(8,4,1,1);for(int x=x0-V(2,1,0,0);x<x1+V(2,1,0,0);x++)Bit(x,y1,x+1,y1+hh,Q<2&&(x-x0+60)%V(3,2,1,1)==0?S:c);if(sill)Bit(x0-1,y0-V(2,1,1,1),x1+1,y0,c);break;}case 4:Bit(x0-f,y0-(sill?f:0),x0,y1+f,c);Bit(x1,y0-(sill?f:0),x1+f,y1+f,c);Bit(x0,y1,x1,y1+f+V(1,1,0,0),c);if(sill)Bit(x0-f-1,y0-f,x1+f+1,y0,c);if(Q<2)w.Box((x0+x1)/2-V(2,1,0,0),y1,-V(3,2,0,0),(x0+x1+1)/2+V(2,1,0,0),y1+V(7,4,0,0),0,c);break;case 5:Bit(x0-V(5,3,1,1),y1,x1+V(5,3,1,1),y1+V(5,3,1,1),W2);if(sill)Bit(x0-V(4,2,1,1),y0-V(3,2,1,1),x1+V(4,2,1,1),y0,W2);break;}
  }
  void Glas(Pen w,int x0,int x1,int y0,int y1,int d,byte gl,int style,double one)
  {
   int n=x1-x0,h=y1-y0;w.Box(x0,y0,d,x1,y1,d+1,gl);if(Q==3)return;int f=V(2,1,1,0),z0=Max(0,d-V(1,1,0,0)),z1=d+V(2,1,1,1);int c=style==4?1:Max(1,(int)Round(n/(U*(style==3?0.55:style==2?0.5:style==1||style==5?0.75:one)))),r=style==3?Max(2,(int)Round(h/(U*0.5))):style==2?Max(1,(int)Round(h/(U*0.5))):style==5?2:1;if(style==1&&h>U)r=0;
   if(Q==2){if(n<3&&h<4)return;for(int i=1;i<Min(c,n/2);i++){int x=x0+Edge(n,Min(c,n/2),i);if(n>2)w.Box(x,y0,d,x+1,y1,d+1,F);}if((style==3||style==2)&&h>4)w.Box(x0,y0+h/2,d,x1,y0+h/2+1,d+1,F);return;}
   w.Box(x0,y0,z0,x1,y0+f,z1,F);w.Box(x0,y1-f,z0,x1,y1,z1,F);w.Box(x0,y0,z0,x0+f,y1,z1,F);w.Box(x1-f,y0,z0,x1,y1,z1,F);int t=style==0||style==1?V(2,1,1,1):1;for(int i=1;i<c;i++){int x=x0+Edge(n,c,i)-t/2;w.Box(x,y0,z0,x+t,y1,z1,F);}if(r==0){int y=y0+h*7/10;w.Box(x0,y,z0,x1,y+t,z1,F);}for(int i=1;i<r;i++){int y=y0+Edge(h,r,i);w.Box(x0,y,z0,x1,y+1,z1,F);}
  }
  void Schiebe(Pen w,int x0,int x1,int y0,int y1,int d,int th,double one,byte gl)
  {
   int n=x1-x0,c=Max(1,(int)Round(n/(U*one))),need=V(14,7,3,2),join=1;while(join<c&&join*n/c<need+2)join++;if(join>c||n/Max(1,c)*join<need)return;int f=V(2,1,1,0),t=V(2,1,1,1),top=Min(y1-f,y0+B(3));
   for(int q=0;q<2*c;q++)
   {
    int i=c/2+(q%2==0?q/2:-(q+1)/2);if(i<0||i+join>c)continue;int a0=x0+Max(f,Edge(n,c,i)+t/2),b0=x0+Min(n-f,Edge(n,c,i+join)-t/2);if(b0-a0<V(11,6,2,1)||w.Get((a0+b0)/2,y0+B(1),d)==0)continue;bool ok=true;
    foreach(int x in new[]{a0,(a0+b0)/2,b0-1})foreach(int z in new[]{-B(0.3),-B(0.9)}){bool ground=y0+w.Level<=V(9,5,2,1);for(int y=y0-V(9,5,1,1);y<y0+V(9,5,1,1);y++)ground|=w.Get(x,y,z)!=0;ok&=ground;for(int y=y0+V(10,5,2,1);y<y0+B(1.9);y+=V(4,2,1,1))ok&=w.Get(x,y,z)==0;w.Where(x,z,out int wx,out int wz);foreach(var p in pools)ok&=!(wx>=p.x0&&wx<p.x1&&wz>=p.z0&&wz<p.z1);}if(!ok)continue;
    w.Box(a0,y0+f,0,b0,top,th,0);if(top<y1-f)w.Box(a0,top-t,d,b0,top,d+t,F);foreach(int x in new[]{a0-t,b0})w.Box(x,y0,d,x+t,y1,d+t,F);int s0=b0+(b0-a0)<=x1?b0:a0-(b0-a0);if(s0>=x0&&th>d+t){for(int x=s0;x<s0+b0-a0;x++)for(int y=y0+f;y<top;y++)if(w.Get(x,y,d+t)==0)w.Set(x,y,d+t,x<s0+t||x>=s0+b0-a0-t||y<y0+f+t||y>=top-t?F:gl);}Way(w,(a0+b0)/2,y0);return;
   }
  }
  void Fenster(Pen w,Mass m,char k,int x0,int x1,int y0,int y1,int th,int gap,int no)
  {
   bool wall=k=='g',big=wall||k=='q';int d=Min(th-1,V(k=='g'?4:3,2,1,0));if(k=='n'&&x1-x0>1&&Q==3)x1=x0+1;w.Box(x0,y0,-V(1,1,0,0),x1,y1,th,0);Glas(w,x0,x1,y0,y1,d,Pane(no),k=='n'||k=='h'&&pane!=3?k=='n'?4:0:big&&pane!=3&&pane!=2?0:pane,k=='r'?1.5:big?1.35:1.25);
   if(wall&&Q<2&&doorsOpen&&x1-x0>=B(1.6))Do(5,()=>Schiebe(w,x0,x1,y0,y1,d,th,pane==2||pane==3?0.55:pane==1||pane==5?0.75:1.35,Pane(no)));
   if(!big||k=='q')Rahmen(w,x0,x1,y0,y1,T,true);if(!wall&&k!='n'&&rim!=1&&rim!=2&&rim!=4&&Q<3){int o=V(2,1,1,0);if(w.Get(x0,y0-1,-1)==0)w.Box(x0-(Q<2?1:0),y0-V(2,1,1,1),-o,x1+(Q<2?1:0),y0,Q<2?d:0,T);}
   if(Q<2&&inside&&(k=='w'||k=='W'||wall&&x1-x0<B(4))&&th<V(12,6,3,2)){int c=Max(V(3,2,0,0),(x1-x0)/6),z=d+V(3,2,0,0);double q=Hash01(no,5,seed);if(q<0.7&&z<th)foreach(int x in new[]{x0,x1-c})for(int i=0;i<c;i++)if(w.Get(x+i,y0+2,z)==0)w.Box(x+i,y0,z,x+i+1,y1,z+1+((i&1)==0&&Q==0?1:0),C);}
   int sw=Min(V(12,6,2,1),Min((x1-x0)/2+V(1,1,0,0),gap/2-V(1,0,0,0)));switch(k=='r'||k=='n'||k=='h'?0:shade)
   {
    case 1:if(sw<V(4,2,1,1)||wall)break;foreach(int x in new[]{x0-sw-(rim==1&&Q<3?V(3,2,0,0):0),x1+(rim==1&&Q<3?V(3,2,0,0):0)}){int o=V(2,1,1,1);if(w.Get(x,y0,-1)!=0||w.Get(x+sw-1,y0,V(1,1,0,0))==0||w.Get(x,y0,V(1,1,0,0))==0)continue;w.Box(x,y0,-o,x+sw,y1,0,C);if(Q<2)for(int y=y0+2;y<y1-2;y+=V(3,2,1,1))w.Box(x+1,y,-o,x+sw-1,y+1,-o+1,Q==0?(byte)0:Like(C));}break;
    case 2:{int o=B(0.8),hh=V(8,4,2,1);for(int i=0;i<o;i++){int y=y1+V(3,2,1,1)-i*hh/o;for(int x=x0-V(2,1,0,0);x<x1+V(2,1,0,0);x++)if(w.Get(x,y,-1-i)==0)w.Box(x,y-(i==o-1?V(4,2,1,1):0),-1-i,x+1,y+V(1,1,1,1),-i,((x-x0+64)/V(4,2,1,1)&1)==0?C:C2);}break;}
    case 3:{int o=B(0.55),n=V(4,3,1,1),p=V(4,2,1,1);for(int i=0;i<n;i++)w.Box(x0-V(2,1,0,0),y1+V(2,1,0,0),-o+i*o/n,x1+V(2,1,0,0),y1+V(4,2,1,1),-o+i*o/n+Max(1,o/n-V(1,0,0,0)),W);if(Q<2)foreach(int x in new[]{x0,x1-2})w.Box(x,y1+V(2,1,0,0),-o,x+2,y1+V(4,2,0,0),0,M);break;}
    case 4:{int o=V(3,2,1,1),p=V(4,3,2,2);if(Q>2)break;int a0=x0+(x1-x0)/2;for(int x=a0;x<x1+V(2,1,0,0);x++)if((x-a0)%p<V(2,1,1,1))w.Box(x,y0-V(2,1,0,0),-o,x+1,y1+V(2,1,0,0),-o+V(2,1,1,1),W);foreach(int y in new[]{y0-V(2,1,0,0),y1})w.Box(a0,y,-o,x1+V(2,1,0,0),y+V(2,1,1,1),0,W);break;}
    case 5:{int o=B(0.6);w.Box(x0-V(3,2,0,0),y1+V(2,1,0,0),-o,x1+V(3,2,0,0),y1+V(5,3,1,1),0,T);foreach(int x in new[]{x0-V(3,2,1,1),x1+V(1,1,0,0)})if(Q<3&&w.Get(x,y0,0)!=0)w.Box(x,y0-V(3,2,1,1),-o,x+V(2,1,1,1),y1+V(5,3,1,1),0,T);break;}
   }
  }
  void Bogen(Pen w,int x0,int x1,int y0,int y1,int th,bool open,int no)
  {
   int n=x1-x0;double r=n/2.0;int up=Rise(head,r,(n&1)==0?0.5:0);if(up>(y1-y0)*3/4)up=Rise(n>3?1:0,r,0.5);int hd=up==Rise(head,r,(n&1)==0?0.5:0)?head:n>3?1:0;int c=Max(1,(int)Round(n/(U*0.75)));var o=new Win{r=r,head=hd,h=Max(1,y1-y0-up),back=V(3,2,1,0),glass=1,G=Pane(no),B=F,M=F,T=T,T2=T==S?S2:S,S=T,cols=Q<2?c:1,rows=Q<2?V(9,5,0,0):0,frame=Q<2?1:0,step=Q==0?new[]{-1,-1,-1}:Q==1?new[]{-1}:Q==2&&n>3?new[]{0}:new int[0],wedge=Q<2?9:0};if(open)o.inside=(u,y)=>0;else if(Q<3){o.sill=V(2,1,1,0);o.so=V(2,1,1,0);o.sw=V(2,1,0,0);}Put(w,x0+x1,y0,o,th);
  }
  int head=2;
  void Tuer(Pen w,int x0,int x1,int y0,int y1,int th,char k,int no)
  {
   int d=Min(th-1,V(3,2,1,0)),t=V(2,1,1,1),need=y0+V(31,16,0,0)+(rim==0?t:0);if(y1<need&&y1-y0>V(26,13,0,0)&&(w.Get((x0+x1)/2,need+t,0)!=0||w.Get((x0+x1)/2,need+t,th/2)!=0))y1=need;bool frame0=rim==0&&Q<2;w.Box(x0,y0,-V(1,1,0,0),x1,y1,th,0);if(Q<2&&y0>1)w.Box(x0,y0-V(2,1,0,0),-V(2,1,0,0),x1,y0,th,P);Rahmen(w,x0,x1,y0,y1,T);if(rim==0&&Q<2){w.Box(x0,y0,d-1,x0+t,y1,d+t,F);w.Box(x1-t,y0,d-1,x1,y1,d+t,F);w.Box(x0,y1-t,d-1,x1,y1,d+t,F);x0+=t;x1-=t;y1-=t;}
   if(k=='e'){int n=x1-x0,dw=Min(n,Max(1,B(1.05))),a0=x0+(n-dw)/2;if(a0>x0){Glas(w,x0,a0,y0,y1,d,Pane(no),4,1);Glas(w,a0+dw,x1,y0,y1,d,Pane(no),4,1);}x0=a0;x1=a0+dw;}bool two=k=='D'&&x1-x0>V(20,10,3,2);int hw=two?(x1-x0)/2:x1-x0;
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
  void Tor(Pen w,int x0,int x1,int y0,int y1,int th,int no){int d=Min(th-1,V(4,2,1,0)),p=V(9,5,2,2);w.Box(x0,y0,0,x1,y1,d,0);Rahmen(w,x0,x1,y0,y1,T);for(int y=y0;y<y1;y++){int k=(y-y0)%p;w.Box(x0,y,d+(k==0&&Q<2?1:0),x1,y+1,d+V(3,2,1,1),Q>1&&k==0?W:W2);}if(Q<2){int yy=y0+p*2+V(2,1,0,0),c=Max(2,(x1-x0)/B(0.8));if(yy+V(5,3,0,0)<y1)for(int i=0;i<c;i++)w.Box(x0+Edge(x1-x0,c,i)+2,yy,d,x0+Edge(x1-x0,c,i+1)-2,yy+V(5,3,0,0),d+1,Pane(no));w.Box((x0+x1)/2-2,y0+V(4,2,0,0),d-1,(x0+x1)/2+2,y0+V(5,3,0,0),d,M);}}
  void Scheune(Pen w,int x0,int x1,int y0,int y1,int th,bool loft,int no)
  {
   int n=x1-x0,h=y1-y0,d=V(1,1,0,0),t=V(2,1,1,1),f=V(4,2,1,1);if(doorsOpen&&!loft&&Q<3){w.Box(x0,y0,0,x1,y1,th,0);int hw=n/2;foreach(int s in new[]{0,1}){int xa=s==0?x0-hw:x1;bool ok=true;for(int x=xa;x<xa+hw&&ok;x+=V(4,2,1,1))ok=w.Get(x,y0+h/2,0)!=0&&w.Get(x,y0+h/2,-1)==0&&w.Get(x,y0+h/2,-t-1)==0;if(ok)Leaf(xa,xa+hw,-t-d,-d);}Bm(x0-f,y1,x1+f,y1+f);return;}
   w.Box(x0,y0,0,x1,y1,t,0);if(loft||n<V(24,12,5,3))Leaf(x0,x1,0,t);else{Leaf(x0,x0+n/2,0,t);Leaf(x0+n/2,x1,0,t);}Bm(x0-f,y1,x1+f,y1+f);void Bm(int a0,int b0,int a1,int b1){for(int x=a0;x<a1;x++)if(w.Get(x,b0,0)!=0||w.Get(x,b0,Min(2,th-1))!=0)w.Box(x,b0,-d,x+1,b1,1,W2);}
   void Leaf(int a0,int a1,int z0,int z1){int nn=a1-a0,e=V(4,2,1,1);for(int x=0;x<nn;x++)for(int y=0;y<h;y++){double u=(x+0.5)/nn,v=(y+0.5)/h;int o=Min(x,nn-1-x);bool edge=o<e||y<e||y>=h-e||Q<3&&h>U&&Abs(y-h/2)<Max(1,e/2);double vv=v<0.5?v*2:v*2-1;bool cross=Q<3&&nn>V(10,5,3,9)&&(Abs(u-vv)*nn<e*0.8||Abs(1-u-vv)*nn<e*0.8&&v<0.5);if(Q>1&&!(nn>3))edge=y>=h-1;w.Box(a0+x,y0+y,edge||cross?z0:z0+(Q==0?1:0),a0+x+1,y0+y+1,Max(z1,z0+1),edge||cross?W2:(x/V(4,2,1,1)&1)==0?W:Like(W));}}
  }
  // ---- roofs as fields of heights: the walls grow up to them ----
  bool Inside(Mass but,int x,int z,int y){foreach(var o in all)if(o!=but&&o.hollow&&o.In(x,z)&&y>o.low&&y<o.Y1)return true;return false;}
  void Cover(Mass m,int x0,int z0,int x1,int z1,Func<int,int,int>top,int thick,byte c,byte edge,int rib)
  {
   const int No=int.MinValue;byte R2=c==R?this.R2:this.R2==0?(byte)0:Like(c);int nx=x1-x0,nz=z1-z0,run=V(4,2,1,1),l=V(6,3,2,2);var t=new int[nx+2,nz+2];for(int i=0;i<nx+2;i++)for(int j=0;j<nz+2;j++)t[i,j]=i==0||j==0||i>nx||j>nz?No:top(x0+i-1,z0+j-1);
   var ls=new int[nx,nz];var hs=new int[nx,nz];for(int i=1;i<=nx;i++)for(int j=1;j<=nz;j++)
    {
     ls[i-1,j-1]=hs[i-1,j-1]=No;int h=t[i,j];if(h==No)continue;int lo=h-thick,x=x0+i-1,z=z0+j-1;bool rimmed=false;foreach(var(p,q)in new[]{(1,0),(-1,0),(0,1),(0,-1)}){int o=t[i+p,j+q];if(o==No)rimmed=true;else if(o-1<lo)lo=o-1;}if(Inside(m,x,z,h-1)||Unter(m,x,z,h))continue;ls[i-1,j-1]=lo;hs[i-1,j-1]=h;byte b=c;if(rimmed&&edge!=0)b=edge;else if(R2!=0&&R2!=c&&tiles!=1&&tiles!=5&&Hash01((rib==1?z:x)/l+900,h/Max(1,run)+((rib==1?x:z)<(rib==1?x0+x1:z0+z1)/2?0:500),seed)<(tiles==2?0.3:0.16))b=R2;
     if(tiles==3&&Q<2&&(rib==1?z:x)%V(4,2,1,1)<V(2,1,1,1))h++;g.Box(x,lo,z,x+1,h,z+1,b);if(tiles==1&&Q<2&&rib>0&&((rib==1?x:z)+4096)%V(10,5,1,1)==0)g.Set(x,h,z,b);else if(Q==2&&tiles==1&&rib>0&&b==c&&((rib==1?x:z)+4096)%3==0&&R2!=0)g.Set(x,h-1,z,R2);
    }
   if(m!=null){m.feld=(x0,z0,ls,hs);m.roof=top;m.flat=false;m.ridgeX=rib==1;int go=m.Y1;for(int x=m.x0;x<m.x1;x++)for(int z=m.z0;z<m.z1;z++){if(m.In(x,z))continue;int h=top(x,z);if(h==No)continue;for(int y=go;y<h;y++)if(g.Get(x,y,z)==0&&!Inside(m,x,z,y))g.Set(x,y,z,m.wall);}if(Q<2&&(m.Auf||m.hole!=null))Offen(m);}
  }
  static int Feld(Mass m,int x,int z,bool top){if(m.feld==null)return int.MinValue;var(x0,z0,lo,hi)=m.feld.Value;x-=x0;z-=z0;return x<0||z<0||x>=lo.GetLength(0)||z>=lo.GetLength(1)?int.MinValue:(top?hi:lo)[x,z];}
  static bool Unter(Mass m,int x,int z,int h){var p=m==null?null:z>=m.z1?m.hint:z<m.z0?m.vorn:null;if(p==null)return false;int q=Feld(p,x,z,true);return q==int.MinValue||q>=h;}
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
  void Dach(Mass m,int kd,double pitch,double over,double ends=-1,byte c=0,byte edge=0,double par=0.6,double far=-99)
  {
   if(c==0)c=R;if(edge==0)edge=T;bool an=far>0.5||far<-0.5&&far>-50,ax=!an&&m.x1-m.x0>=m.z1-m.z0;if(roofK>0&&m.N>0){kd=roofK switch{1=>1,2=>2,3=>ax?3:4,4=>5,5=>an?2:6,6=>an?2:8,7=>ax?9:10,8=>ax?11:12,9=>13,_=>ax?15:16};if(kd>2&&pitch<0.2)pitch=kd==8?0.25:kd==6?0.3:0.8;if(kd==2&&over<0.3)over=0.8;if(kd>2&&over<0.2)over=0.6;}
   pitch*=pitchK/100.0;int ov=over<0.05&&kd<3&&eaveK>100?B((eaveK-100)/160.0):Max(0,(int)Round(B(over)*eaveK/100.0)),oe=ends<0?ov:Max(0,(int)Round(B(ends)*eaveK/100.0));if(kd<3){Flach(m,kd,par,ov,c,edge);return;}
   bool alongX=kd==3||kd==9||kd==11||kd==15||kd==6||kd==7||kd==8||kd==14;if(kd==8&&!ax&&roofK>0)alongX=false;int ex=alongX?oe:ov,ez=alongX?ov:oe;if(kd==5||kd==13){ex=ez=ov;}if(kd>16){ex=ov;ez=oe;}int x0=m.x0-ex,x1=m.x1+ex,z0=m.z0-ez,z1=m.z1+ez;if(an){Mass Bei(bool back){Mass r=null;int w=0;foreach(var p in all)if(p!=m&&p.hollow&&Abs(back?p.z0-m.z1:p.z1-m.z0)<3&&m.Y1<=p.Y1+B(0.6)){int q=Min(p.x1,m.x1)-Max(p.x0,m.x0);if(q>w){w=q;r=p;}}return r;}if(far>0)m.hint=Bei(true);if(far<0||far>1.5)m.vorn=Bei(false);m.eins=far<1.5;if(m.hint!=null)z1=(m.hint.z0+m.hint.z1)/2;if(m.vorn!=null)z0=(m.vorn.z0+m.vorn.z1)/2;}else if(far>-98&&kd!=5&&kd!=13){if(alongX)x1=m.x1+B(far);else z1=m.z1+B(far);}int run=tiles==0||tiles==4?V(4,2,1,1):1,thick=tiles==2?V(10,5,2,1):V(4,2,1,1);
   Do(2,()=>
   {
    int y=m.Y1;double half=(alongX?z1-z0:x1-x0)/2.0;int Lift(int e)=>(int)Round(pitch*run*(e/run+1));int Two(int e){double k=half*0.42,q=(e/run+1)*run;return(int)Round(q<=k?q*pitch*2.1:k*pitch*2.1+(q-k)*pitch*0.62);}int Ac(int x,int z)=>alongX?Min(z-z0,z1-1-z):Min(x-x0,x1-1-x);int Al(int x,int z)=>alongX?Min(x-x0,x1-1-x):Min(z-z0,z1-1-z);Func<int,int,int>top;
    switch(kd)
    {
     case 5:top=(x,z)=>y+Lift(Min(Min(x-x0,x1-1-x),Min(z-z0,z1-1-z)));break;
     case 13:{half=Min(x1-x0,z1-z0)/2.0;double h1=B(2.2);top=(x,z)=>{int e=Min(Min(x-x0,x1-1-x),Min(z-z0,z1-1-z));double q=(e/run+1)*run,s=Max(1.6,pitch*2.4),k=h1/s;return y+(int)Round(q<=k?q*s:h1+(q-k)*0.35);};break;}
     case 6:top=(x,z)=>y+Lift(z-z0);break;case 7:top=(x,z)=>y+Lift(z1-1-z);break;case 17:top=(x,z)=>y+Lift(x-x0);break;case 18:top=(x,z)=>y+Lift(x1-1-x);break;
     case 8:{double mid=alongX?(z0+z1)/2.0:(x0+x1)/2.0;top=(x,z)=>y+Max(1,(int)Round(pitch*Abs((alongX?z:x)+0.5-mid))+V(3,2,1,1));break;}
     case 9:case 10:top=(x,z)=>y+Two(Ac(x,z));break;
     case 11:case 12:{double rise=half*Min(1,pitch);top=(x,z)=>{double u=1-(Ac(x,z)+0.5)/half;return y+Max(1,(int)Round(rise*Sqrt(Max(0,1-u*u))))+V(2,1,0,0);};break;}
     case 14:{int p=Max(V(12,6,4,4),(x1-x0)/Max(1,(int)Round((x1-x0)/(3.4*U))));top=(x,z)=>{int i=Min((x-x0)/p,(x1-x0)/p-1),q=x-x0-i*p;return y+V(6,3,1,1)+(int)(q*pitch);};break;}
     case 15:case 16:{int from=(int)(half*0.45);top=(x,z)=>y+Lift(Min(Ac(x,z),from+(int)(Al(x,z)*0.9)));break;}
     default:top=(x,z)=>y+Lift(Ac(x,z));break;
    }
    Cover(m,x0,z0,x1,z1,top,thick,c,tiles==2?(byte)0:edge,alongX?1:2);
    if(Q<2&&(kd==3||kd==4||kd==15||kd==16||kd==9||kd==10)&&tiles!=2){int pk=y+(kd==9||kd==10?Two((int)half-1):Lift((int)half-1)),hw=V(3,2,1,1),cc=alongX?(z0+z1)/2:(x0+x1)/2,i0=kd>14?(int)((half-half*0.45)/0.9):0;if(alongX)for(int x=x0+i0;x<x1-i0;x++){if(!Inside(m,x,cc,pk)&&!Unter(m,x,cc,pk))g.Box(x,pk-1,cc-hw,x+1,pk+V(2,1,1,1),cc+hw,tiles==1?edge:c);}else for(int z=z0+i0;z<z1-i0;z++)if(!Inside(m,cc,z,pk)&&!Unter(m,cc,z,pk))g.Box(cc-hw,pk-1,z,cc+hw,pk+V(2,1,1,1),z+1,tiles==1?edge:c);}
   });
  }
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
  void Stuetze(double x,double z,int y0,double wide,byte c,bool round=false){int cx=X(x),cz=X(z);Do(5,()=>{int y=y0+B(1);while(y<y0+B(12)&&g.Get(cx,y,cz)==0)y++;if(y<y0+B(12))Post1(cx,cz,y0,y,wide,c,round);});}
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
  byte Stoff(char c){switch(c){case 'c':return C;case 'd':return C2;case 'w':return W2;case 'W':return W;case 'h':return Ma("Plaster");case 'k':return M;case 's':return Ma("Steel");case 't':return P;case 'g':return G;case 'y':return Lt;case 'a':return Wa;case 'n':return Ma("PaintGreen");case 'o':return Ma("DaubOrange");case 'r':return Ma("TileRed");case 'j':return Ma("DaubTan");case '2':return S2;default:return 0;}}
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
   var dach=new List<Mass>();foreach(var m in all)if(m.hollow&&m.use!="-"&&m.use!=""&&m.roof!=null&&!m.Auf&&m.loft!="-"){var d=Boden(m,At);if(d!=null)dach.Add(d);}
   wer=null;if(roomsK>1)return;dach.InsertRange(0,all);foreach(var m in dach){if(!m.hollow||m.use=="-"||m.use=="")continue;int u=0;for(int i=0;i<m.N;i++){if(Geplant(m,i))continue;double area=(m.x1-m.x0)*(double)(m.z1-m.z0)/U/U;bool one="GSAH".IndexOf(m.use[Min(u,m.use.Length-1)])>=0;int n=one?1:Clamp((int)Round(area/34),1,4);var l=new List<(int x0,int z0,int x1,int z1)>{(m.x0+m.th,m.z0+m.th,m.x1-m.th,m.z1-m.th)};Teile(m,i,l,n,At(m,i));char[]ks;int bad,tiny;for(int more=0;;more++){ks=new char[l.Count];bad=tiny=-1;for(int q=0;q<l.Count;q++){int v=u+q;ks[q]=m.use[v<m.use.Length?v:m.use.Length-1-(v-m.use.Length)%Max(1,Min(2,m.use.Length))];if(ks[q]=='W')bad=q;double Gr(int e)=>(l[e].x1-l[e].x0)*(double)(l[e].z1-l[e].z0);if("GSAH".IndexOf(ks[q])<0&&!At(m,i).Exists(e=>e.Item1<l[q].x1&&e.Item3>l[q].x0&&e.Item2<l[q].z1&&e.Item4>l[q].z0)&&(tiny<0||Gr(q)<Gr(tiny)))tiny=q;}if(more>0||bad<0||tiny>=0||l.Count==1)break;Teile(m,i,l,l.Count+1,At(m,i));}if(bad>=0&&l.Count==1)ks[0]='B';else if(bad>=0&&tiny>=0)(ks[bad],ks[tiny])=(ks[tiny],ks[bad]);else if(bad>=0)ks[bad]='O';int at0=u;foreach(var r in l){char k=ks[u-at0];if(inside)Stellen(r.x0,r.z0,r.x1,r.z1,m.ys[i],m.ys[i+1]-Slab-m.ys[i],k,u*7+m.no);u++;}}}
  }
  Mass Boden(Mass m,Func<Mass,int,List<(int,int,int,int)>>At,(int x0,int z0,int x1,int z1)?wo=null)
  {
   wer=m;int t=m.th,y=m.Y1,st=V(3,2,1,1),n=0,a0=99999,a1=-99999,b0=99999,b1=-99999,c0=99999,c1=-99999,d0=99999,d1=-99999;var(hx0,hz0,hx1,hz1)=Luft(m);for(int x=m.x0+t;x<m.x1-t;x+=st)for(int z=m.z0+t;z<m.z1-t;z+=st){if(x>=hx0&&x<hx1&&z>=hz0&&z<hz1||g.Get(x,y-1,z)==0)continue;int h=y;while(h<y+V(31,16,8,4)&&g.Get(x,h,z)==0)h++;if(h-y<V(16,8,4,2))continue;a0=Min(a0,x);a1=Max(a1,x+st);b0=Min(b0,z);b1=Max(b1,z+st);if(h-y>=V(31,16,8,4)){n++;c0=Min(c0,x);c1=Max(c1,x+st);d0=Min(d0,z);d1=Max(d1,z+st);}}
   if(n*st*st<7*U*U)return null;string use=m.loft??"A";bool store="AHS".IndexOf(use[0])>=0;var d=new Mass{x0=Max(a0,m.x0+t),z0=Max(b0,m.z0+t),x1=Min(a1,m.x1-t),z1=Min(b1,m.z1-t),low=y,wall=m.wall,no=m.no+50,use=use,loft="o",roof=m.roof,aus=m,ys=new[]{y,y+B(2.6)+Slab}};
   (int,int,int,int)?r=null;foreach(int art in store?new[]{2,1}:new[]{1,2,0})r??=wo==null?(stiegen.TryGetValue(m,out var sq)?Aufgang(Max(X(sq.x0),m.x0+t),Max(X(sq.z0),m.z0+t),Min(X(sq.x1),m.x1-t),Min(X(sq.z1),m.z1-t),m.ys[m.N-1],y,At(d,0),null,-1,art):null)??Auf0(m,m.N-1,y,At(d,0),art):Aufgang(wo?.x0??m.x0+t,wo?.z0??m.z0+t,wo?.x1??m.x1-t,wo?.z1??m.z1-t,m.ys[m.N-1],y,At(d,0),null,-1,art);if(wo==null&&!plaene.ContainsKey((m,m.N-1)))r??=Aufgang(c0,d0,c1,d1,m.ys[m.N-1],y,At(d,0),null,-1,2);if(r==null){if(m.hole==null&&!plaene.ContainsKey((m,m.N-1))){m.loft="o";Offen(m);}return null;}At(m,m.N-1).Add(r.Value);if(m.hole!=null){int e=V(2,1,1,1);for(int s=0;s<4;s++)Gel(Face(g,hx0-e,hz0-e,hx1+e,hz1+e,s),(s%2==0?hx1-hx0:hz1-hz0)+2*e,y,rail);}for(int x=m.x0+t;x<m.x1-t;x++)for(int z=m.z0+t;z<m.z1-t;z++)if(g.Get(x,y-1,z)==m.wall)g.Set(x,y-1,z,Fl);foreach(var o in all)if(o.eins&&Abs(o.Y1-y)<3&&(o.hint==m||o.vorn==m))for(int x=o.x0+o.th;x<o.x1-o.th;x++)for(int z=o.hint==m?o.z0+o.th:m.z1-t;z<(o.hint==m?m.z0+t:o.z1-o.th);z++){byte b=g.Get(x,y-1,z);if((b==o.wall||b==m.wall)&&g.Get(x,y,z)==0)g.Set(x,y-1,z,Fl);if(x==(o.x0+o.x1)/2&&z%V(6,3,1,1)==0)ways.Add((x+shift,z,y));}return d;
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
  // ---- furniture of our days ----
  static readonly string[]Stock={
   "sofa|36 16 14|-18 0 1 18 6 16 c;-18 6 1 18 14 5 c;-18 6 1 -14 10 16 c;14 6 1 18 10 16 c;-13 6 5 0 8 16 d;0 6 5 13 8 15 d","seat|16 16 14|-8 0 1 8 6 15 c;-8 6 1 8 14 5 c;-8 6 1 -5 10 15 c;5 6 1 8 10 15 c;-5 6 5 5 8 15 d","tv|32 9 24|-16 0 1 16 6 9 w;-13 7 3 13 22 4 k;-2 6 2 2 7 5 k","books|24 7 32|-12 0 0 12 32 1 w;-12 0 1 -11 32 7 w;11 0 1 12 32 7 w;-12 0 1 12 1 7 w;-12 8 1 12 9 7 w;-12 16 1 12 17 7 w;-12 24 1 12 25 7 w;-12 31 1 12 32 7 w;-11 1 1 11 6 5 B;-11 9 1 11 14 5 B;-11 17 1 11 22 5 B;-11 25 1 11 30 5 B",
   "bed|40 34 16|-13 0 0 13 16 1 w;-12 0 1 12 5 33 w;-11 5 1 11 8 33 h;-12 5 12 12 9 34 c;-10 8 2 -1 10 8 h;1 8 2 10 10 8 h;-20 0 1 -14 8 8 w;14 0 1 20 8 8 w;-18 8 3 -16 11 5 k;16 8 3 18 11 5 k;-19 11 2 -15 14 6 y;15 11 2 19 14 6 y","cot|18 33 14|-9 0 0 9 14 1 w;-8 0 1 8 4 32 w;-7 4 1 7 7 32 h;-8 4 11 8 8 33 c;-5 7 2 5 9 7 h","wardrobe|28 10 34|-14 0 0 14 34 9 w;-13 2 9 -1 33 10 w;1 2 9 13 33 10 w;-3 14 10 -2 20 11 k;2 14 10 3 20 11 k","desk|28 20 23|-14 12 0 14 14 10 w;-14 0 0 -12 12 10 w;12 0 0 14 12 10 w;-6 15 2 6 23 3 k;-1 14 2 1 16 3 k;-5 7 12 5 8 19 c;-5 8 18 5 17 19 c;-1 0 15 1 7 16 k;-4 0 12 4 1 19 k",
   "chest|24 9 18|-12 0 0 12 16 9 w;-11 1 9 11 5 10 w;-11 6 9 11 10 10 w;-11 11 9 11 15 10 w;-3 16 3 3 22 6 n","fire|28 9 40|-13 0 0 13 18 7 2;-8 1 0 8 12 7 0;-8 0 7 8 1 10 2;-6 1 2 6 3 5 w;-4 3 2 0 7 4 r;0 3 2 4 6 4 y;-14 18 0 14 20 8 t;-8 20 0 8 40 4 2","cook|16 11 15|-8 0 0 8 14 10 W;-8 14 0 8 15 11 t;-6 3 10 6 11 11 k;-6 15 2 6 16 9 k","sink|16 11 15|-8 0 0 8 14 10 W;-8 14 0 8 15 11 t;-5 13 3 5 15 9 0;-5 13 3 5 14 9 s;-1 15 1 1 20 2 s;-1 19 1 1 20 5 s","base|16 11 15|-8 0 0 8 14 10 W;-8 14 0 8 15 11 t;-7 1 10 0 13 11 W;1 1 10 7 13 11 W;-4 15 3 -1 19 6 h;2 15 3 5 18 6 o","fridge|16 11 32|-7 0 0 7 31 10 s;-7 18 10 7 19 11 k;-5 8 10 -4 16 11 k;-5 21 10 -4 28 11 k",
   "bath|28 13 10|-14 0 0 14 9 12 h;-12 3 2 12 9 10 0;-12 3 2 12 7 10 a;-13 9 5 -11 12 7 s","wc|8 12 15|-3 0 3 3 6 11 h;-4 6 0 4 15 3 h;-4 6 3 4 7 12 h","basin|12 9 30|-6 10 0 6 13 8 h;-5 12 2 5 13 7 a;-1 0 1 1 10 3 h;-6 18 0 6 30 1 g;-1 13 1 1 16 2 s","mbas|10 8 30|-5 10 0 5 13 7 h;-4 12 2 4 13 6 a;-1 0 1 1 10 3 h;-1 13 0 1 18 1 s;-5 18 0 5 28 1 g","shower|14 15 30|-7 0 0 7 1 14 h;-7 1 13 7 30 14 g;-7 1 0 -6 30 14 g;-1 14 0 1 28 1 s;-2 27 1 2 28 5 s","washer|12 10 14|-5 0 0 5 14 9 h;-3 4 9 3 10 10 k;-4 12 9 4 13 10 s","plant|10 10 20|-3 0 2 3 6 8 o;-1 6 4 1 10 6 w;-5 9 1 5 16 9 n;-3 16 3 3 20 7 n","lamp|6 6 26|-1 0 2 1 20 4 k;-2 0 1 2 1 5 k;-3 20 0 3 26 6 y","side|32 10 20|-16 3 0 16 14 9 w;-14 0 2 -12 3 4 w;12 0 2 14 3 4 w;-15 4 9 -6 13 10 w;-5 4 9 5 13 10 w;6 4 9 15 13 10 w;-12 14 3 -8 20 6 h;4 14 3 7 18 6 o;9 14 3 12 17 6 h",
   "till|40 26 21|-20 0 18 20 15 24 W;-20 15 17 20 16 25 t;9 16 19 16 21 23 k;-12 16 19 -4 19 23 o","rack|24 9 30|-12 0 0 12 30 1 w;-12 0 1 -11 30 8 w;11 0 1 12 30 8 w;-12 2 1 12 3 8 w;-12 11 1 12 12 8 w;-12 20 1 12 21 8 w;-12 29 1 12 30 8 w;-10 3 1 10 9 6 X;-10 12 1 10 18 6 X;-10 21 1 10 27 6 X","bench|32 11 28|-16 12 0 16 14 11 w;-15 0 1 -13 12 10 w;13 0 1 15 12 10 w;-16 18 0 16 28 1 W;-12 19 1 -11 26 2 s;-7 20 1 -4 25 2 k;0 19 1 1 26 2 s;5 20 1 9 24 2 r;-8 14 3 -2 17 7 r","tyres|14 14 16|-6 0 1 6 5 13 k;-6 5 1 6 10 13 k;-2 5 5 2 11 9 0;-6 10 2 6 14 14 k","bin|10 10 16|-4 0 1 4 14 9 s;-5 14 0 5 16 10 k","pict|26 3 40|-13 19 0 13 38 1 w;-12 20 1 12 37 2 X","sock|12 12 34|-5 0 1 5 15 11 h;-4 15 2 4 16 10 t;-2 16 4 2 31 8 c;-5 22 5 5 25 7 c","rec|48 26 22|-24 0 16 24 17 24 W;-24 17 14 24 19 25 t;-14 8 2 -6 21 4 c;-14 8 2 -6 10 10 c;6 8 2 14 21 4 c;6 8 2 14 10 10 c;-12 19 16 -4 25 17 k;4 19 16 12 25 17 k;-11 0 5 -9 8 7 k;9 0 5 11 8 7 k","mail|26 5 30|-13 10 0 13 30 4 s;-13 14 4 13 15 5 k;-13 19 4 13 20 5 k;-13 24 4 13 25 5 k;-5 10 4 -4 30 5 k;4 10 4 5 30 5 k","vend|14 11 30|-7 0 0 7 30 10 c;-5 11 10 3 27 11 y;4 12 10 6 22 11 k;-4 3 10 4 7 11 k","box|24 14 18|-12 0 1 0 9 12 j;1 0 2 12 8 12 o;-10 9 2 2 18 11 j","trunk|24 12 13|-11 0 1 11 9 11 w;-12 9 0 12 12 12 W;-8 0 11 -6 11 12 k;6 0 11 8 11 12 k;-2 6 11 2 10 12 k","stove|16 14 24|-8 0 0 8 1 13 2;-5 3 2 5 14 11 k;-3 5 11 3 11 12 y;-4 0 3 -3 3 4 k;3 0 3 4 3 4 k;-1 14 4 1 40 6 k"};
  void Moebel(int x0,int z0,int x1,int z1,int y,int h,char use,int no)
  {
   if(Min(x1-x0,z1-z0)<B("KWT".IndexOf(use)>=0?0.9:1.6))return;count=0;if("KWST".IndexOf(use)>=0&&P!=Fl){int st=V(8,4,1,1);for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++)if(g.Get(x,y-1,z)==Fl)g.Set(x,y-1,z,((x/st+z/st)&1)==0?P:P2);}int w0=(int)(Hash01(no,3,seed)*4);Pen Wd(int i)=>Face(g,x0,z0,x1,z1,(i+w0)%4);int Ln(int i)=>(i+w0)%2==0?x1-x0:z1-z0;int cx=(x0+x1)/2,cz=(z0+z1)/2;bool wideX=x1-x0>=z1-z0;
   bool Any(string id,int from=0){if(count>=hoechst)return false;for(int i=from;i<from+4;i++){int n=Ln(i);for(int k=0;k<7;k++){int c=n/2+(k%2==0?1:-1)*(k+1)/2*n/8;if(Stell(Wd(i),c,y,id,h,true,no)){last=i%4;lastC=c;count++;return true;}}}return false;}bool Corner(string id){for(int i=0;i<4;i++){int n=Ln(i);foreach(int c in new[]{B(0.5),n-B(0.5)})if(Stell(Wd(i),c,y,id,h,true,no))return true;}return false;}
   void Bett(){for(int i=0;i<4;i++)for(int c=B(0.6);c<=Ln(i)-B(0.6);c+=V(3,2,1,1))if(Stell(Wd(i),c,y,"cot",h,true,no)){count++;return;}if(drin==null||!offenK)return;int st=V(6,3,2,1),m=B(1.2);for(int x=x0-m;x<x1+m;x+=st)for(int z=z0-m;z<z1+m;z+=st)for(int s=0;s<4;s++){var w=g.At(x,0,z,(s+w0)%4);w.Where(0,B(1.9),out int ex,out int ez);if(drin(x,z)&&drin(ex,ez)&&Stell(w,0,y,"cot",h,true,no)){count++;return;}}}
   switch(use)
   {
    case 'L':{if(feuer&&Hash01(no,8,seed)<0.45)Any(kind==11?"stove":"fire",1);if(Any("sofa")){int s=last,c=lastC;var w=Wd(s);if(!frei&&Frei(w,c-B(0.6),c+B(0.6),B(1.4),B(2.1),y,B(0.7))){w.Box(c-B(1.2),y,B(0.9),c+B(1.2),y+1,B(2.6),C2);w.Box(c-B(0.6),y+V(5,3,1,1),B(1.4),c+B(0.6),y+V(7,4,1,1),B(2),W2);foreach(int e in new[]{-B(0.5),B(0.4)})w.Box(c+e,y,B(1.5),c+e+V(2,1,1,1),y+V(5,3,1,1),B(1.9),W2);}int o=(s+2)%4;Stell(Wd(o),Ln(o)-c,y,"tv",h,true,no);}Any("seat",1);Any("books",2);Corner("lamp");Corner("plant");Any("side",1);if((x1-x0)*(z1-z0)>26*U*U)foreach(double q in new[]{0.28,0.72,0.5})if(Runde(g,wideX?x0+(int)((x1-x0)*q):cx,wideX?cz:z0+(int)((z1-z0)*q),y,B(1.8),wideX))break;break;}
    case 'K':{string[]line={"base","sink","base","cook","base","fridge"};double best=0;int bestN=0,bs=-1,ba=0;for(int i=0;i<4;i++)for(int o=0;o<4;o++){int n=Ln(i),run0=0;double sum=0;var w=Wd(i);for(int c=B(0.5)+o*B(0.25);c<=n-B(0.5)+1;c+=B(1)){bool ok=c+B(0.5)<=n&&Frei(w,c-B(0.5),c+B(0.5),0,B(0.7),y,B(0.9));if(ok){byte b=w.Get(c,y+B(0.6),-1);run0++;if(run0<7)sum+=Frei0(w,c,y)?1.5:b!=0&&b!=G&&b!=Lt?1:0.4;}else{run0=0;sum=0;}if(sum>best){best=sum;bestN=run0;bs=i;ba=c-(run0-1)*B(1);}}}if(bs>=0){var w=Wd(bs);int m=Min(6,bestN);for(int i=0;i<m;i++){int c=ba+i*B(1);string id=m<4?new[]{"sink","cook","fridge"}[Min(i,2)]:line[i];if(id=="fridge"&&!Frei(w,c-B(0.45),c+B(0.45),0,B(0.7),y,B(1.9),true))id="base";Stell(w,c,y,id,h,false,no);if(id!="fridge"&&h>B(2.3)&&Frei0(w,c,y))w.Box(c-B(0.5),y+B(1.6),0,c+B(0.5),y+B(2.2),V(6,3,1,1),W);}}foreach(double q in new[]{0.5,0.3,0.7})if(Runde(g,wideX?x0+(int)((x1-x0)*q):cx,wideX?cz:z0+(int)((z1-z0)*q),y,B(1.8),wideX))break;Any("side");Corner("plant");break;}
    case 'D':Runde(g,cx,cz,y,B(Min(3.4,Max(1.6,(wideX?x1-x0:z1-z0)/(double)U-3))),wideX);Any("side");Any("side",2);Corner("plant");Corner("lamp");break;
    case 'B':{if((frei||!Any("bed"))&&!Any("cot"))Bett();Any("wardrobe",1);Any(Hash01(no,4,seed)<0.5?"desk":"chest",2);Corner("plant");Any("chest",3);break;}
    case 'W':Any("bath");Any("basin",1);Any("wc",2);Any("shower",3);Any("washer",1);for(int i=0;i<4&&count==0;i++){int n=Ln(i);if(n>Ln(i+1)||n<V(18,9,9,9)||!Frei(Wd(i),0,n,0,V(12,6,3,2),y,B(1.1),!offenK))continue;Stell(Wd(i),V(5,2,1,1),y,"wc",h,false,no);Stell(Wd(i),n-V(5,3,1,1),y,"mbas",h,false,no);Any("shower",i+1);count++;}break;
    case 'O':Any("desk");Any("books",1);Any("books",2);Any("seat",3);Corner("plant");Corner("lamp");break;
    case 'S':{Any("till",2);for(int i=0;i<4;i++)for(int c=B(1);c<Ln(i)-B(0.8);c+=B(1.7))Stell(Wd(i),c,y,"rack",h,true,no+c);for(int xx=x0+B(4);xx<x1-B(3);xx+=B(4))for(int zz=z0+B(5);zz<z1-B(3);zz+=B(3))foreach(int s in new[]{0,2}){var w=g.At(xx,0,zz,s);if(Frei(w,-B(0.8),B(0.8),0,B(0.6),y,B(1.6)))Stell(w,0,y,"rack",h,false,xx+zz+s);}Corner("plant");break;}
    case 'H':if((frei||!Any("bed"))&&!Any("cot"))Bett();Any("tv",2);Any("desk",1);Any("wardrobe",3);Any("seat",1);Corner("lamp");break;
    case 'Z':if((frei||!Any("bed"))&&!Any("cot"))Bett();foreach(string id in new[]{"sink","cook","fridge","wardrobe","tv"})Any(id,1);Runde(g,cx,cz,y,B(1.2),wideX);Any("sofa",2);Corner("lamp");break;
    case 'T':foreach(string id in new[]{"wc","wc","basin","wc","basin"})Any(id,count);break;
    case 'X':for(int i=0;i<4;i++)for(int c=B(1);c<Ln(i)-B(0.8);c+=B(1.7))Stell(Wd(i),c,y,(i+c)%3==0?"bin":"rack",h,true,no+c);break;
    case 'Y':if(Any("rec",2))Any("plant",last);if(!offenK)Any("mail",1);Any("sofa",3);Any("sofa",1);Any("vend",2);Any("seat",3);Corner("plant");Corner("lamp");break;
    case 'R':case 'M':{if(use=='R')Any("till",2);else for(int i=0;i<4;i++)for(int c=B(1.4);c<Ln(i)-B(1.2);c+=B(2.6))if(!offenK||Frei0(Wd(i),c,y))Stell(Wd(i),c,y,"pict",h,true,no+c*7+i);int px=Max(1,(x1-x0)/B(use=='R'?3:4.4)),pz=Max(1,(z1-z0)/B(use=='R'?3:4.4));for(int i=0;i<px;i++)for(int j=0;j<pz;j++){int x=x0+(2*i+1)*(x1-x0)/(2*px),z=z0+(2*j+1)*(z1-z0)/(2*pz);if(use=='R')Runde(g,x,z,y,B(1.3),(i+j)%2==0);else if((i+j)%2==1){var w=g.At(x,0,z,i%2);int n=B(1.6),t=V(2,1,1,1);if(!Frei(w,-n-B(0.4),n+B(0.4),-B(1),B(1),y,B(2)))continue;w.Box(-n,y,-t,n,y+Min(h,B(2.7)),t,L);foreach(int s in new[]{0,2})foreach(int e in new[]{-1,1})Stell(w.At(0,0,s==0?t:-t,s),e*n/2,y,"pict",h,false,no+i*9+j*3+s+e);}else{var w=g.At(x,0,z-B(0.35));if(Frei(w,-B(0.8),B(0.8),-B(0.8),B(1.4),y,B(1.9)))Stell(w,0,y,"sock",h,false,i+j);}}if(use=='R')Corner("plant");break;}
    case 'A':foreach(string id in new[]{"box","trunk","box","rack","seat","trunk","box"})Any(id,count);break;
    case 'G':Any("bench");Any("tyres",1);Any("rack",2);Any("bin",3);break;
   }
   foreach(string id in new[]{"side","books","seat","chest","plant","books"})if(count<4&&"GSWTRMXYA".IndexOf(use)<0)Any(id,count);if(Q==0&&h>B(2.6)&&Lampe1(ref cx,ref cz,x0,z0,x1,z1,y)){int yl=y+h;for(int d=0,c0=cx,c1=cz;d<B(1.4)&&g.Get(cx,yl,cz)==0;d+=2)foreach(int e in new[]{-d,d}){if(g.Get(c0+e,yl,c1)!=0)cx=c0+e;else if(g.Get(c0,yl,c1+e)!=0)cz=c1+e;}if(g.Get(cx,yl,cz)!=0&&g.Get(cx,yl-B(0.6),cz)==0){g.Box(cx,yl-V(5,2,1,1),cz,cx+1,yl,cz+1,M);Drum(g,cx+0.5,cz+0.5,yl-V(8,4,1,1),yl-V(5,2,1,1),V(4,2,1,1),0,0,Lt);}}
  }
  bool Frei0(Pen w,int c,int y){for(int x=c-B(0.5);x<c+B(0.5);x+=V(3,2,1,1))foreach(double e in new[]{1.6,2.1}){byte b=w.Get(x,y+B(e),-1);if(b==0||b==G||b==Lt||b==F||w.Get(x,y+B(e),1)!=0)return false;}return true;}
  // ---- round the house and on it. The things stand on what is under them ----
  int Boden(int x,int z,int y){int k=0;while(k<B(1.5)&&g.Get(x,y+k,z)!=0)k++;return y+k;}
  bool Platz(int x0,int z0,int x1,int z1,int y,int h){int st=V(4,2,1,1);for(int x=x0;x<x1+st;x+=st)for(int z=z0;z<z1+st;z+=st)for(int i=0;i<h;i+=st)if(g.Get(Min(x,x1-1),y+i,Min(z,z1-1))!=0)return false;return true;}
  void Ding(double x,double z,int y,double hw,double hd,double high,Action<Pen>draw){int cx=X(x),cz=X(z),a0=Max(1,B(hw)),b0=Max(1,B(hd));Do(7,()=>{int yy=Boden(cx,cz,y);if(yy>0)foreach(int i in new[]{-a0+1,a0-1})foreach(int j in new[]{-b0+1,b0-1})if(g.Get(cx+i,yy-1,cz+j)==0)return;if(Platz(cx-a0,cz-b0,cx+a0,cz+b0,yy,B(high)))draw(g.At(cx,yy,cz));});}
  void Stuhl(double x,double z,int y=0)=>Ding(x,z,y,0.4,0.95,1,p=>{int w=V(5,3,1,1),l=V(14,7,3,2),t=V(2,1,1,1),h=V(5,3,1,1);p.Box(-w,h-t,-l,w,h,l/2,C);for(int i=0;i<V(9,4,2,1);i++)p.Box(-w,h+i,l/2+i/2,w,h+i+1,l/2+i/2+t,C);if(Q<3)foreach(int a in new[]{-w,w-1}){p.Box(a,0,-l,a+1,h,-l+1,W2);p.Box(a,0,l/2-1,a+1,h,l/2,W2);if(Q<2)p.Box(a,h-t,-l,a+1,h-1,l/2,W2);}});
  void Schirm(double x,double z,int y=0)=>Ding(x,z,y,0.2,0.2,2.6,p=>{int h=V(38,19,9,5),r=V(20,10,5,2);p.Box(0,0,0,V(2,1,1,1),h,V(2,1,1,1),W2);if(Q<2)Drum(p,1,1,0,2,V(5,3,0,0),0,0,P2);for(int i=0;i<V(9,5,2,1);i++){double q=r*(1-i/(double)V(9,5,2,1));for(int a=(int)-q;a<=q;a++)for(int b=(int)-q;b<=q;b++){double d=Sqrt(a*a+b*b);if(d<=q&&d>q-V(4,3,9,9))p.Set(a,h-V(8,4,2,1)+i,b,((int)Floor((Atan2(a+0.1,b+0.1)/PI+1)*4)&1)==0?C:C2);}}});
  void Kuebel(double x,double z,int y=0)=>Ding(x,z,y,0.4,0.4,1.2,p=>{int r=V(5,3,1,1),h=V(8,4,2,1);p.Box(-r,0,-r,r,h,r,P2==S?P:P2);if(Q<2)p.Box(-r+1,h-1,-r+1,r-1,h,r-1,Ma("Dirt"));byte n=Ma("PaintGreen"),n2=Ma("DaubGreen");double q=V(6,3,1,1);for(int a=(int)-q;a<q;a++)for(int b=0;b<2*q;b++)for(int c=(int)-q;c<q;c++)if(Sq(a+0.5)+Sq(b+0.5-q)+Sq(c+0.5)<=q*q+0.6)p.Set(a,h+b,c,Hash01(a,b*7+c,3)<0.3?n2:n);});
  void Bank(double x,double z,int y=0)=>Ding(x,z,y,0.95,0.35,1,p=>{int l=V(14,7,3,2),d=V(4,2,1,1),h=V(7,4,2,1),t=V(2,1,1,1);for(int i=0;i<2*d;i+=V(3,2,1,1))p.Box(-l,h-t,-d+i,l,h,Min(d,-d+i+V(2,1,1,1)),W);foreach(int e in new[]{-l+t,l-2*t}){p.Box(e,0,-d,e+t,h-t,d,M);if(Q<2)p.Box(e,h,d-1,e+t,h+V(9,5,0,0),d,M);}if(Q<3)for(int i=0;i<V(2,2,1,0);i++)p.Box(-l,h+V(3,1,0,0)+i*V(4,2,1,1),d-t,l,h+V(6,2,1,0)+i*V(4,2,1,1),d,W);});
  void Tisch(double x,double z,int y=0)=>Ding(x,z,y,1.1,1.1,1.1,p=>Runde(p,0,0,0,B(1.6),true));
  void Fass(double x,double z,int y=0)=>Ding(x,z,y,0.45,0.45,1,p=>{int h=V(16,8,4,2),r=V(6,3,1,1);Drum(p,0,0,0,h,r+0.3,0,0,W2);if(Q<2)foreach(int yy in new[]{h/5,h*3/4})Drum(p,0,0,yy,yy+V(2,1,0,0),r+1,0,0,M);});
  void Kugel(double x,double z,double r0)=>Ding(x,z,0,r0*0.6,r0*0.6,r0*2,p=>{double q=Max(1,B(r0));for(int a=(int)-q;a<q;a++)for(int b=0;b<2*q-V(2,1,0,0);b++)for(int c=(int)-q;c<q;c++)if(Sq(a+0.5)+Sq(b+V(2,1,0,0)+0.5-q)+Sq(c+0.5)<=q*q+0.4)p.Set(a,b,c,P);});
  void Laterne(double x,double z,int y=0)=>Ding(x,z,y,0.25,0.25,1.2,p=>{int r=V(3,2,1,1),h=V(12,6,2,1);p.Box(-r,0,-r,r,h,r,M);if(Q<2)for(int s=0;s<4;s++)Face(p,-r,-r,r,r,s).Box(1,V(3,1,0,0),0,2*r-1,h-V(3,1,0,0),1,Lt);else p.Box(-r,h-1,-r,r,h,r,Lt);if(Q==0)p.Box(-1,h,-1,1,h+3,1,M);});
  void Brett(double x,double z)=>Ding(x,z,0,0.3,0.9,2.2,p=>{for(int k=0;k<2;k++){byte c=k==0?C:Ma("PaintOrange");int h=V(34,17,8,4),w=V(5,3,1,1),z0=(k==0?-1:1)*V(7,4,1,1);for(int i=0;i<h;i++){double u=(i+0.5)/h,q=w*Sqrt(Max(0.05,1-Pow(Abs(2*u-1),3)));for(int b=(int)-q;b<q;b++)p.Box(i*V(6,3,1,1)/h,i,z0+b,i*V(6,3,1,1)/h+V(2,1,1,1),i+1,z0+b+1,Q<2&&b==0?C2:c);}}});
  void Holz(double x,double z)=>Ding(x,z,0,0.45,1.3,1.4,p=>{int l=B(1.2),w=B(0.35),h=B(1.1),t=V(2,1,1,1),r=V(4,2,1,1);foreach(int e in new[]{-l,l-t})p.Box(-w,0,e,w,h+t,e+t,W2);for(int b=-l+t;b<l-t;b++)for(int y=0;y<h;y++){double q=Hash01((b+900)/r,y/r,4);bool gap=Q<2&&((b+900)%r==0&&y%r==0);if(!gap)p.Box(-w,y,b,w,y+1,b+1,q<0.4?W2:q<0.75?W:Like(W));}});
  void Kasten1(double x,double z)=>Ding(x,z,0,0.3,0.3,1.2,p=>{int h=V(14,7,3,2),w=V(3,2,1,1);p.Box(-V(1,1,0,0),0,-V(1,1,0,0),V(1,0,1,1),h,V(1,0,1,1),W2);p.Box(-w,h,-V(5,3,1,1),w,h+V(5,3,1,1),V(5,3,1,1),C);if(Q==0)p.Box(w,h+2,0,w+1,h+7,2,Ma("PaintRed"));});
  void Brunnen(double x,double z)=>Ding(x,z,0,1.2,1.2,1.6,p=>{double r=V(24,12,5,3);int h=V(8,4,2,1);Drum(p,0,0,0,h,r,V(4,2,1,1),8,P);if(Q<3)Drum(p,0,0,h-V(2,1,0,0),h,r+V(1,1,0,0),V(6,3,1,1),8,T);Drum(p,0,0,0,h-V(2,1,1,0),r-V(4,2,1,1),0,8,Wa);Drum(p,0,0,0,V(18,9,4,2),V(4,2,1,1),0,0,T);Drum(p,0,0,V(16,8,3,2),V(19,10,4,3),V(9,5,2,1),0,0,T);if(Q<2)Drum(p,0,0,V(18,9,0,0),V(19,10,0,0),V(7,4,0,0),0,0,Wa);Drum(p,0,0,V(19,10,4,3),V(27,13,6,4),V(2,1,1,1),0,0,Wa);});
  void Flaschen(double x,double z)=>Ding(x,z,0,1,0.4,1.6,p=>{int w=V(16,8,3,2),d=V(6,3,1,1),b=V(2,1,0,0),r=V(3,2,1,1),h=V(14,7,3,2),n=V(5,4,3,2);if(Q<2){p.Box(-w,b,-d,w,2*b,d,W);foreach(int e in new[]{-w,-1,w-2})p.Box(e,0,-d,e+2,b,d,W2);}byte[]cs={Ma("PaintYellow"),Ma("PaintGreen"),Ma("Steel"),Ma("PaintYellow"),Ma("PaintOrange")};for(int i=0;i<n;i++){int xx=-w+(2*i+1)*w/n;Drum(p,xx,0,2*b,2*b+h,r+0.2,0,0,cs[i]);if(Q<2){Drum(p,xx,0,2*b+h,2*b+h+1,r-0.6,0,0,cs[i]);p.Box(xx-1,2*b+h,-1,xx+1,2*b+h+V(4,2,0,0),1,M);p.Box(xx-2,2*b+h+V(3,1,0,0),-1,xx+V(3,2,0,0),2*b+h+V(4,2,0,0),1,Ma("Steel"));}}});
  void Masken(double x,double z)=>Ding(x,z,0,1,0.3,1.2,p=>{if(Q>2)return;int w=V(15,8,4,2);p.Box(-w,0,0,w,V(14,7,3,2),V(2,1,1,1),W);p.Box(-w,0,-V(4,2,1,1),w,V(2,1,1,1),V(4,2,1,1),W);byte[]cs={Ma("PaintBlue"),Ma("PaintPink"),Ma("PaintTeal")};for(int i=0;i<3;i++){int c=-w+(2*i+1)*w/3,y=V(5,3,1,1),hw=V(4,2,1,1),hh=V(5,3,1,1);p.Box(c-hw,y,-V(4,2,1,1),c+hw,y+hh,0,cs[i]);if(Q<2){p.Box(c-hw+1,y+1,-V(4,2,0,0)-(Q==0?0:0),c+hw-1,y+hh-1,-V(3,1,0,0),G);p.Box(c-1,y-1,-V(5,3,0,0),c+1,y+V(2,1,0,0),-V(3,1,0,0),cs[i]);}}});
  void Sonne(Mass m,int n)=>Do(7,()=>{if(Q>2||m.roof==null)return;bool ax=m.x1-m.x0>=m.z1-m.z0;int len=ax?m.x1-m.x0:m.z1-m.z0,pw=B(1),ph=B(1.6),from=(ax?m.z0:m.x0)+B(0.7);byte dk=Ma("BlueGlass");for(int i=0;i<n*2;i++){int a0=len/2-n*pw+i*pw+V(1,1,0,0);for(int u=a0;u<a0+pw-V(1,1,1,1);u++)for(int v=0;v<ph;v++){int x=ax?m.x0+u:from+v,z=ax?from+v:m.z0+u;if(u<B(0.5)||u>len-B(0.5))continue;int y=Hoch(x,z);if(y<=m.Y1)continue;bool line=Q==0&&(v%8==0||(u-a0)%8==7);g.Set(x,y,z,line?Ma("Steel"):dk);}}});
  void Kasten(double x,double z,double w,double d,double h,byte c)=>Do(7,()=>{int x0=X(x)-B(w/2),z0=X(z)-B(d/2),y=Hoch(X(x),X(z));if(y<1)return;g.Box(x0,y,z0,x0+B(w),y+B(h),z0+B(d),c);g.Box(x0-V(2,1,0,0),y+B(h),z0-V(2,1,0,0),x0+B(w)+V(2,1,0,0),y+B(h)+V(3,2,1,1),z0+B(d)+V(2,1,0,0),T);});
  void Gitter(double x0,double x1,double z,int high)=>Do(5,()=>{int a0=X(Min(x0,x1)),a1=X(Max(x0,x1)),zz=X(z),t=V(4,2,1,1),c=V(8,4,2,2);for(int x=a0;x<a1;x++)for(int y=0;y<high;y++){int u=(x-a0)%c,v=y%c;bool rim0=u==0||v==0||u==c-1&&Q==0||v==c-1&&Q==0;bool cross=Q==0&&(Abs(u-v)<1||Abs(u+v-c+1)<1);if(rim0||cross||y>=high-V(2,1,1,1))g.Box(x,y,zz,x+1,y+1,zz+t,S==S2?T:S);}});
  void Treppe(Mass m,int s,int c,int gap,double wide,int y0,int down){int y1=m.low;Do(5,()=>{var w=Of(m,s);int d=Max(1,B(wide)),hw=Max(1,B(0.85)),z0=-gap-d,rise=V(8,4,2,1),k=(y1-y0+rise-1)/rise,t=V(2,1,1,1),th=V(3,2,1,1),rh=V(16,8,4,2);void Q0(int x0,int ya,int za,int x1,int yb,int zb){int a0=down<0?c+x0:c-x1,a1=down<0?c+x1:c-x0;for(int x=a0;x<a1;x++)for(int z=za;z<zb;z++)for(int y=Max(0,ya);y<yb;y++)if(w.Get(x,y,z)==0)w.Set(x,y,z,M);}
   Q0(-hw,y1-th,z0,hw,y1,0);foreach(int x in new[]{-hw,hw-t})Q0(x,0,z0,x+t,y1,z0+t);Q0(-hw,y1+rh-t,z0,hw,y1+rh,z0+t);Q0(hw-t,y1+rh-t,z0,hw,y1+rh,0);foreach(int x in new[]{-hw,hw-t})Q0(x,y1,z0,x+t,y1+rh,z0+t);if(Q<3)for(int x=-hw+V(4,3,2,2);x<hw;x+=V(4,3,2,2))Q0(x,y1,z0,x+1,y1+rh,z0+1);
   for(int i=0;i<k;i++){int x1=-hw-i*rise,y=y1-(i+1)*rise;if(y>0){Q0(x1-rise,y-t,z0,x1,y,-gap);foreach(int z in new[]{z0,-gap-t})Q0(x1-rise,y-rise-(Q<2?t:0),z,x1,y,z+t);}if(y<0)continue;Q0(x1-rise,y+rh-t,z0,x1,y+rh+(i>0?0:rise)-(i>0?0:0),z0+t);if(Q<3||i%2==0)Q0(x1-rise,y,z0,x1-rise+t,y+rh,z0+t);if(i>0)Q0(x1-t,y+rh-t,z0,x1,y+rh+rise,z0+t);}});}
  readonly List<(int x0,int z0,int x1,int z1)>pools=new List<(int,int,int,int)>();
  void Becken(double x0,double z0,double x1,double z1,int y=-1){if(y<0)y=Slab;pools.Add((X(x0),X(z0),X(x1),X(z1)));Do(1,()=>{int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1),e=V(4,2,1,1),dp=Min(y,B(0.7));g.Box(ax-e,Max(0,y-dp),az-e,bx+e,y,bz+e,P2);g.Box(ax,y-dp+(y>dp||dp>1?1:0),az,bx,y,bz,0);g.Box(ax,y-dp+(dp>1?1:0),az,bx,Max(y-dp+1,y-V(2,1,0,0)),bz,Wa);if(dp>1)g.Box(ax,y-dp,az,bx,y-dp+1,bz,Ma("PaintTeal"));if(Q<2)for(int s=0;s<2;s++){int xx=ax+B(0.4)+s*B(0.7);g.Box(xx,y-V(3,1,0,0),bz-1,xx+V(2,1,0,0),y+V(9,5,0,0),bz+1,Ma("Steel"));}});}
  void Garten(double x0,double z0,double x1,double skip,double z1,bool own=true)
  {
   if(ground==0)return;if(pool&&own){z0-=3.4;double w=Min(9,x1-x0-3),px=x0+1.5+(x1-x0-3-w)*0.3;Becken(px,z0+1,px+w,z0+4.8);if(things){Stuhl(px+w*0.3,z0+6.3);Stuhl(px+w*0.3+1.6,z0+6.3);Schirm(px+w*0.3+0.8,z0+7.5);}}Lot(Min(x0,0),x1);int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1);Do(1,()=>{int st=V(16,8,4,2),jt=V(1,1,0,0);for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){bool wet=false;foreach(var q in pools)wet|=x>=q.x0&&x<q.x1&&z>=q.z0&&z<q.z1;if(wet)continue;bool line=jt>0&&((x-ax)%st==0||(z-az)%st==0);byte c=line||Hash01((x-ax)/st,(z-az)/st,14+seed)<0.2?P2:P;for(int y=0;y<Slab-(line?jt:0);y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,c);}});
  }
  void Giebel(Mass m,int s,string word)=>Do(4,()=>{if(m.roof==null)return;var w=Of(m,s);int n=m.Long(s),y=m.Y1,top=y;while(top<y+B(14)&&w.Get(n/2,top,m.th-1)==m.wall)top++;int h=top-y;if(h<B(1.2))return;if(word=="g"){int t=V(4,2,1,1),bar=V(2,1,1,1),step=B(1.3),d=V(3,2,1,0);for(int x=V(8,4,1,1);x<n-V(8,4,1,1);x++){int hh=y;while(hh<top+1&&w.Get(x,hh,m.th-1)==m.wall)hh++;hh-=V(8,4,1,1);for(int yy=y-Slab+V(2,1,0,0);yy<hh;yy++){int k=Abs(2*x+1-n)/2;bool post=Q<3&&(k%step<bar||yy<y||hh-yy<=bar&&Q<2);w.Box(x,yy,0,x+1,yy+1,m.th,0);w.Set(x,yy,d,post?F:Pane(k/step+60));}}return;}double wd=word.Length>1?Num(word.Substring(1).Split(':')[0]):1;int wi=Max(1,Min(B(wd),n/3));if(((wi^n)&1)==1)wi++;double sill=word.IndexOf(':')>0?Num(word.Split(':')[1]):"aWw".IndexOf(word[0])>=0?0.5:0.4;int hi=Min(h-wi/2-V(6,3,1,1),B(sill+1.5));if(word[0]=='o')hi=Min(h-wi,B(0.4)+wi);if(hi-B(sill)<V(8,4,1,1))return;Teil(w,m,word[0],(n-wi)/2,(n-wi)/2+wi,y,h,(sill+"").Replace(',','.')+":"+(hi/(double)U).ToString(System.Globalization.CultureInfo.InvariantCulture),0,s*11+70,9);});
  void Erker(Mass m,int s,double at,int lev,double wide)=>Do(5,()=>{if(lev>=m.N)lev=m.N-1;var w=Of(m,s);int n=Max(3,B(wide)),x0=X(at)-(s==0?m.x0:s==1?m.z0:0)-n/2,d=B(0.8),y0=m.ys[lev]+B(0.4),y1=Min(m.ys[lev+1]-V(6,3,1,1),y0+B(2.2)),sl=B(0.4),cut=V(8,4,2,1);if(y1-y0<B(1))return;w.Box(x0+V(3,2,1,1),y0+sl,0,x0+n-V(3,2,1,1),y1,m.th,0);for(int x=0;x<n;x++){int e=Min(x,n-1-x),dd=Max(1,Min(d,d-cut+e+1));for(int z=-dd;z<0;z++){bool shell=z==-dd||e<V(2,1,1,1)||Q==0&&z==-dd+1;w.Box(x0+x,y0-V(3,2,0,0),z,x0+x+1,y0+(shell?sl:V(2,1,0,0)),z+1,shell?S:W);if(shell){int k=e<cut?cut-e:(x-cut);bool post=e==cut||e<V(2,1,1,1)||e>cut&&(x-n/2)%B(0.6)==0&&Q<2;w.Box(x0+x,y0+sl,z,x0+x+1,y1,z+1,post?F:G);if(Q<2){w.Box(x0+x,y0+sl,z,x0+x+1,y0+sl+V(2,1,0,0),z+1,F);w.Box(x0+x,y1-V(2,1,0,0),z,x0+x+1,y1,z+1,F);}}}}for(int i=0;i<V(12,6,3,1);i++)for(int x=0;x<n;x++){int e=Min(x,n-1-x),dd=Min(d,d-cut+e+1)+V(3,2,0,0)-i*d/V(12,6,3,1);if(dd>0&&e>=i/2-V(3,2,0,0))w.Box(x0+x,y1+i,-dd,x0+x+1,y1+i+1,0,R);}for(int i=1;i<=V(6,3,1,0);i++){int k=i*n/V(16,16,9,9);if(n-2*k>0)w.Box(x0+k,y0-V(3,2,0,0)-i,-Max(1,d-i*d/V(7,4,2,1)),x0+n-k,y0-V(3,2,0,0)-i+1,0,T);}});
  void Gaube(Mass m,int s,double at,double wide)=>Do(5,()=>{if(m.roof==null)return;var w=Of(m,s);int n=B(wide),x0=X(at)-n/2,y0=m.Y1+B(0.9),h=B(1.5),z0=0;w.Where(x0,0,out _,out _);int Roof0(int z){int y=y0+B(6);while(y>m.Y1&&w.Get(x0-V(6,3,2,1),y-1,z)==0)y--;return y;}while(z0<B(8)&&Roof0(z0)<y0)z0++;for(int z=z0;z<z0+B(8);z++){int rf=Roof0(z);if(rf>y0+h+n/3)break;for(int x=-V(3,2,1,1);x<n+V(3,2,1,1);x++){int e=Min(x,n-1-x),tp=y0+h+(e+V(3,2,1,1))*6/10;bool wall=e>=0&&(z<z0+V(4,2,1,1)||e<V(4,2,1,1));if(wall)w.Box(x0+x,(Q<2&&z>=z0+V(4,2,1,1)?rf:Min(rf,y0))-V(3,2,1,1),z,x0+x+1,tp,z+1,S);if(tp+V(4,2,1,1)>rf){w.Box(x0+x,Max(tp,rf),z,x0+x+1,tp+V(4,2,1,1),z+1,R);if(z==z0)w.Box(x0+x,tp,z-V(3,2,1,1),x0+x+1,tp+V(4,2,1,1),z,T);}if(Q<2&&!wall&&e>=0)for(int y=tp-1;y>m.Y1&&(y>=rf-1||w.Get(x0+x,y,z)!=0);y--)w.Set(x0+x,y,z,0);}}int a=V(8,4,1,1);w.Box(x0+a,y0+V(4,2,1,1),z0,x0+n-a,y0+h-V(2,1,0,0),z0+V(2,1,0,0),0);Glas(w,x0+a,x0+n-a,y0+V(4,2,1,1),y0+h-V(2,1,0,0),z0+V(2,1,0,0),G,pane,1);});
  void Schild(Mass m,int s,double at,int y,string words,double wide,int high,bool boxed)=>Do(7,()=>{if(string.IsNullOrWhiteSpace(words)||Q>2)return;var w=Of(m,s);if(!boxed){int kk=Max(1,B(wide*0.8)/7),yy=y+4*kk,c0=X(at)-m.x0;foreach(char ch in words){var l=Letters(ch+"");if(l[0].Length==0||ch==' '){yy-=4*kk;continue;}if(yy-8*kk<y-high)break;for(int r=0;r<7;r++)for(int i=0;i<l[r].Length;i++)if(l[r][i]=='#')w.Box(c0+(l[r].Length*kk+1)/2-(i+1)*kk,yy-(r+1)*kk,-V(3,2,1,1),c0+(l[r].Length*kk+1)/2-i*kk,yy-r*kk,0,S);yy-=9*kk;}return;}var rows=Letters(words);int len=rows[0].Length;if(len==0)return;int k=Max(1,Min(B(wide*Min(1.3,kx))/Max(1,len),high/9)),c=X(at)-(s==0?m.x0:m.z0),x1=c+(len*k+1)/2,y1=y+4*k,z0=0;int far=0;while(far<B(4)&&w.Get(c,y,-far-1)!=0)far++;if(w.Get(c,y,-B(1.2))!=0)far=Max(far,B(1.2));z0=-far;for(int d=far;d<B(4);d++)if(w.Get(c,y,-d-1)!=0){z0=-d-1;}if(w.Get(c,y,z0)==0){}int o=V(2,1,1,1);if(boxed){int b=V(5,3,1,1);w.Box(x1-len*k-b,y-3*k-b,z0-o,x1+b,y+4*k+b,z0,W2);z0-=o;}for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')w.Box(x1-(i+1)*k,y1-(r+1)*k,z0-V(1,1,1,1),x1-i*k,y1-r*k,z0,C==Ma("Plaster")?M:C);});
  void Tafel(double x,double z,string words){if(string.IsNullOrWhiteSpace(words))return;int cx=X(x),cz=X(z);Do(7,()=>{var rows=Letters(words);int len=rows[0].Length;if(len==0)return;int k=Q==0?2:1,n=len*k+V(8,6,4,2),h=Q>2?3:7*k+V(6,4,2,0),y0=Boden(cx,cz,0),y1=y0+B(1),t=V(2,1,1,1),x0=cx-n/2;g.Box(x0,y1,cz,x0+n,y1+h,cz+t,W2);foreach(int e in new[]{x0+n/6,x0+n-n/6-t})for(int y=y1-1;y>=0&&g.Get(e,y,cz)==0;y--)g.Box(e,y,cz,e+t,y+1,cz+t,W2);if(Q>2)return;for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')g.Box(cx+(len*k+1)/2-(i+1)*k,y1+V(3,2,1,0)+(6-r)*k,cz-1,cx+(len*k+1)/2-i*k,y1+V(3,2,1,0)+(7-r)*k,cz,L);});}
  void Dachzeug(Mass m){Sonne(m,2);Do(7,()=>{if(m.roof!=null)return;int cx=(m.x0*2+m.x1)/3,cz=(m.z0+2*m.z1)/3,y=Hoch(cx,cz),hw=B(0.9),t=V(2,1,1,1);if(y<m.Y1-1||y>m.Y1+B(2)||!Platz(cx-hw,cz-hw,cx+hw,cz+hw,y,B(1)))return;byte st=Ma("Steel");g.Box(cx-hw,y,cz-hw,cx+hw,y+B(0.9),cz+hw,st);if(Q<2)for(int i=2;i<B(0.9)-1;i+=2)g.Box(cx-hw,y+i,cz-hw,cx+hw,y+i+1,cz-hw+1,0);if(Q<3)Drum(g,cx,cz,y+B(0.9),y+B(0.9)+t,hw*0.7,0,0,M);int ax=cx+B(2.4);if(ax+1<m.x1&&g.Get(ax,y-1,cz)!=0){g.Box(ax,y,cz,ax+1,y+B(2.6),cz+1,M);for(int i=0;i<V(4,3,2,1);i++){int hh=V(7,4,2,1)-i*V(1,1,0,0);g.Box(ax-hh,y+B(2.5)-i*V(5,3,2,1),cz,ax+hh+1,y+B(2.5)-i*V(5,3,2,1)+1,cz+1,M);}}});}
  void Fels(double x0,double z0,double x1,double z1,double high)=>Do(0,()=>
  {
   int c=V(8,4,2,1),st=V(8,4,2,1);byte r1=Ma("Andesite"),r2=Ma("AndesiteCobble"),r3=Ma("Suevite");int ax=X(x0)/c,bx=X(x1)/c,az=X(z0)/c,bz=X(z1)/c;for(int i=ax;i<bx;i++)for(int j=az;j<bz;j++){double u=(i-ax)/(double)(bx-ax),v=(j-az)/(double)(bz-az),e=Min(Min(u,1-u),Min(v*1.2,1-v))*9,q=Wave(i*c/(double)B(3)+40,j*c/(double)B(3)+40,51);double hh=high*Min(1,v*1.7+0.12)*Min(1,e+0.25)*(0.62+0.55*q);bool stream=Abs(u-0.62-(Wave(j*c/(double)B(5),3,52)-0.5)*0.16)<0.12;if(e+q<0.6)continue;int y=Max(st,(int)(hh*U/st)*st);if(stream){double lv=v<0.2?0.3:v<0.42?high*0.42:high*0.72;y=Max(1,(int)(lv*U/st)*st);}int x=i*c,z=j*c;byte b=q<0.4?r2:q>0.66?r3:r1;g.Box(x,0,z,x+c,y,z+c,b);if(stream)g.Box(x,y-1<0?0:y-1,z,x+c,y+V(1,1,0,0),z+c,Wa);}
   for(int i=ax;i<bx;i++)for(int j=az+1;j<bz;j++){int x=i*c,z=j*c,h0=Hoch0(x,z-c),h1=Hoch0(x,z);if(g.Get(x,h1-1,z)==Wa&&h1>h0&&g.Get(x,Max(0,h0-1),z-c)==Wa)g.Box(x,h0-1<0?0:h0-1,z-V(2,1,1,0),x+c,h1,z,Wa);}
  });
  int Hoch0(int x,int z){int y=0;while(g.Get(x,y,z)!=0)y++;return y;}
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
  int Kd=>2*V(4,2,1,1)+2*B(1.1)+B(2);
  int Zb(char c)=>c=='T'||c=='t'?B(2.2):B(1.6);
  int Kl(string what)=>what=="i"?2*V(4,2,1,1)+B(1.6):Kd;
  int Kw(string what){int w=V(4,2,1,1);foreach(char c in what)w+=Zb(c)+V(4,2,1,1);return w;}
  Kern Ker(int cx,int cz,int turn,string what){int w=Kw(what),d=Kl(what);if(turn%2==1)(w,d)=(d,w);return new Kern{x0=cx-w/2,z0=cz-d/2,x1=cx-w/2+w,z1=cz-d/2+d,turn=turn,what=what};}
  void Stockwerke(Kern k,int from=0)
  {
   int cx=(k.x0+k.x1)/2,cz=(k.z0+k.z1)/2,e=V(6,3,1,1);var pts=new[]{(cx,cz),(k.x0+e,k.z0+e),(k.x1-e,k.z0+e),(k.x0+e,k.z1-e),(k.x1-e,k.z1-e)};k.fl.Clear();
   for(int y=Max(1,from);y<most;y++){if(g.Get(cx,y-1,cz)==0||g.Get(cx,y,cz)!=0)continue;bool ok=true;foreach(var(x,z)in pts)ok&=g.Get(x,y-1,z)!=0&&g.Get(x,y+B(1),z)==0;int up=y;while(up<most&&g.Get(cx,up,cz)==0)up++;if(up>=most)return;if(!ok){if(k.fl.Count>0)return;y=up;continue;}if(up-y>=B(1.9))k.fl.Add((y,up-y));y=up;}
  }
  void Podest(Pen w,int x0,int z0,int ya,int yb,bool flip,byte c,bool last,bool rails=true,int lid=0)
  {
   int la=B(1.1),wd=B(2.2),hw=B(1.05),t=V(4,2,1,1),n=V(5,5,4,3),z1=z0+la,z2=z1+B(2),z3=z2+la,turns=Max(1,(int)Ceiling((yb-ya)/(double)V(90,45,23,12))),gx=x0+hw,gw=Max(1,wd-2*hw);int Lane(bool first)=>first^flip?x0:x0+wd-hw;w.Box(x0,yb-Max(lid,Slab),z1,x0+wd,yb,z3,0);if(lid>Slab)w.Box(x0,yb-lid,z0,x0+wd,yb-Slab,z1,0);
   for(int k=0;k<turns;k++)
   {
    double a0=ya+(yb-ya)*(double)k/turns,a2=ya+(yb-ya)*(k+1.0)/turns,a1=(a0+a2)/2;int m=(int)Round(a1),e=(int)Round(a2);
    for(int half=0;half<2;half++){double p=half==0?a0:a1,q=half==0?a1:a2;int xa=Lane(half==0);double r=(q-p)/n,wide=B(2)/(double)(n-1);for(int i=1;i<n;i++){int top=(int)Round(p+(q-p)*i/n),s0=(i-1)*B(2)/(n-1),s1=i*B(2)/(n-1),za=half==0?z1+s0:z2-s1,zb=half==0?z1+s1:z2-s0;for(int z=za;z<zb;z++)w.Box(xa,Max(ya,Min(top-1,(int)Round(p+r*(half==0?z-z1:z2-1-z)/wide)-V(2,1,1,0))),z,xa+hw,top,z+1,c);if(rails&&Q<2)for(int z=za;z<zb;z++){w.Box(gx,top+V(14,7,0,0),z,gx+gw,top+V(16,8,0,0),z+1,M);if(z%V(4,3,1,1)==0)w.Box(gx,top-V(2,1,0,0),z,gx+gw,top+V(14,7,0,0),z+1,M);}}}
    w.Box(x0,m-t,z2,x0+wd,m,z3,c);if(k+1<turns)w.Box(x0,e-t,z0,x0+wd,e,z1,c);
   }
   if(last&&rails&&Q<2){int xa=Lane(true),z=z1-V(2,1,1,1);w.Box(xa,yb+V(14,7,3,2),z,xa+hw,yb+V(16,8,4,2),z1,M);for(int x=0;x<hw;x+=V(4,3,2,2))w.Box(xa+x,yb,z,xa+x+1,yb+V(14,7,3,2),z+1,M);}
  }
  void Bauen(Kern k,byte c,bool raw=false)
  {
   if(k.fl.Count==0)return;var w=Face(g,k.x0,k.z0,k.x1,k.z1,k.turn);int W0=k.turn%2==0?k.x1-k.x0:k.z1-k.z0,D=Kl(k.what),t=V(4,2,1,1),li=B(1.6),n=k.fl.Count;byte st=Ma("Steel"),ld=Ma("Lead");
   bool Near(int x,int z,int dx,int dz,int y){for(int i=1;i<=V(7,4,2,1);i++)if(w.Get(x+dx*i,y+B(1.2),z+dz*i)!=0)return true;return false;}
   for(int i=0;i<n;i++)
   {
    int y=k.fl[i].y,yc=y+k.fl[i].h,yn=i+1<n?k.fl[i+1].y:yc,lid=i>0?y-k.fl[i-1].y-k.fl[i-1].h:0;w.Box(t,y,t,W0-t,yc,D-t,0);for(int x=0;x<W0;x++){if(!Near(x,0,0,-1,y))w.Box(x,y,0,x+1,yn,t,c);if(!Near(x,D-1,0,1,y))w.Box(x,y,D-t,x+1,yn,D,c);}for(int z=t;z<D-t;z++){if(!Near(0,z,-1,0,y))w.Box(0,y,z,t,yn,z+1,c);if(!Near(W0-1,z,1,0,y))w.Box(W0-t,y,z,W0,yn,z+1,c);}
    bool shut=y==k.blind;int at=t;for(int j=0;j<k.what.Length;j++)
    {
     char q=k.what[j];int b=Zb(q),e=at+b,mid=at+b/2;if(j+1<k.what.Length)w.Box(e,y,t,e+t,yn,D-t,c);if(q=='T'||q=='t')
     {
      var p=q=='T'?w.At(at,0,t):w.At(e,0,D-t,2);int dw=B(0.55);if(!shut)w.Box(mid-dw,y,q=='T'?0:D-t,mid+dw,y+B(2.2),q=='T'?t:D,0);if(Q==0&&!raw&&!shut){var f=q=='T'?w:w.At(W0,0,D,2);int m2=q=='T'?mid:W0-mid;Zarge(f,m2-dw,m2+dw,y,y+B(2.2));Nummer(f,m2+dw+V(4,2,1,1),y+B(1.3),i+1);}
      if(i+1<n)Podest(p,0,0,y,yn,false,raw?c:P,i+2==n,!raw,yn-yc);Gehweg(q=='T'?w.At(mid,0,0):w.At(mid,0,D,2),y);
     }
     else
     {
      if(i>0){w.Box(at,y-lid,t,e,y,t+li,0);if(q=='s'||q=='L')w.Box(at,y-lid,t+li+t,e,y,D-t,0);}if(q!='i')w.Box(at,y,t+li,e,yn,t+li+t,c);if(!shut)Lift(w,mid,y,i==0,raw,at,e,st,ld);Gehweg(w.At(mid,0,0),y);if(q=='L'&&!shut){var b0=w.At(W0,0,D,2);Lift(b0,W0-mid,y,false,raw,W0-e,W0-at,st,ld);Gehweg(b0.At(W0-mid,0,0),y);}
      if(q=='l'&&!raw&&!shut){int dw=B(0.5);w.Box(mid-dw,y,D-t,mid+dw,y+B(2.15),D,0);if(Q==0)Zarge(w.At(W0,0,D,2),W0-mid-dw,W0-mid+dw,y,y+B(2.15));w.Box(at,y-1,t+li+t,e,y,D-t,P2);var v=w.At(at,0,t+li+t,0);if(roomsK<2&&yc-y>B(2)){Stell(w.At(at,0,t+li+t),b/4+V(1,1,0,0),y,"wc",yc-y,false);Stell(w.At(at,0,t+li+t),b*3/4,y,"basin",yc-y,false);}Gehweg(w.At(mid,0,D,2),y);}
      if(q=='s'&&!raw&&Q==0&&!shut){var b0=w.At(W0,0,D,2);int m2=W0-mid,dw=B(0.45);if(!Near(mid,D-1,0,1,y)){b0.Box(m2-dw,y,0,m2+dw,y+B(2),1,ld);b0.Box(m2+dw-4,y+B(1),-1,m2+dw-2,y+B(1)+3,0,st);}}
     }
     at=e+t;
    }
   }
  }
  void Gehweg(Pen w,int y){foreach(double z in new[]{-0.7,-0.2}){w.Where(0,B(z),out int x,out int zz);ways.Add((x,zz,w.Level+y));}}
  void Zarge(Pen w,int x0,int x1,int y0,int y1){w.Box(x0-1,y0,0,x0,y1+1,1,M);w.Box(x1,y0,0,x1+1,y1+1,1,M);w.Box(x0,y1,0,x1,y1+1,1,M);}
  void Nummer(Pen w,int x0,int y0,int no){var r=Letters(no.ToString());int len=r[0].Length;for(int j=0;j<7;j++)for(int i=0;i<len;i++)if(r[j][i]=='#'&&w.Get(x0+len-1-i,y0+6-j,0)!=0)w.Set(x0+len-1-i,y0+6-j,0,C==L?M:C);}
  void Lift(Pen w,int mid,int y,bool open,bool raw,int a0,int a1,byte st,byte ld)
  {
   int hw=B(0.5),hd=B(2.1),t=V(4,2,1,1),li=B(1.6);w.Box(mid-hw,y,0,mid+hw,y+hd,t,0);if(raw){w.Box(mid-hw,y+B(0.9),1,mid+hw,y+B(0.9)+V(3,2,1,1),V(3,2,1,1),W);return;}
   if(Q==0){Zarge(w,mid-hw,mid+hw,y,y+hd);w.Box(mid+hw+3,y+17,0,mid+hw+5,y+21,1,st);w.Set(mid+hw+3,y+19,0,Lt);w.Box(mid-3,y+hd+2,0,mid+3,y+hd+5,1,ld);w.Box(mid-1,y+hd+3,0,mid+1,y+hd+4,1,Lt);}
   if(open&&doorsOpen){int h=B(2.3);w.Box(a0,y,t+li-1,a1,y+h,t+li,W2);foreach(int x in new[]{a0,a1-1})w.Box(x,y,t,x+1,y+h,t+li,W2);w.Box(a0,y+h,t,a1,y+h+1,t+li,W2);if(Q==0){w.Box(mid-4,y+h,t+8,mid+4,y+h+1,t+16,Lt);w.Box(a0+1,y+15,t+li-2,a1-1,y+16,t+li-1,st);}return;}
   w.Box(mid-hw,y,V(1,1,0,0),mid,y+hd,V(2,2,1,1),st);w.Box(mid,y,V(1,1,0,0),mid+hw,y+hd,V(2,2,1,1),Q==0?st:ld);if(Q==0)w.Box(mid-1,y,1,mid+1,y+hd,2,ld);
  }
  // ---- a storey ----
  byte[,]karte;int mx,mz,py,ph;Blatt blatt;readonly List<Raum>raeume=new List<Raum>();List<Kern>kerne=new List<Kern>();bool glasig;
  byte Kt(int x,int z){x-=mx;z-=mz;return x<0||z<0||x>=karte.GetLength(0)||z>=karte.GetLength(1)?(byte)0:karte[x,z];}
  void Flut(int sx,int sz)
  {
   home.S.TryGetBounds(out int ax,out _,out int az,out int bx,out _,out int bz);mx=ax-1-shift;mz=az-1;karte=new byte[bx-ax+3,bz-az+3];var q=new Stack<(int,int)>();int y1=py+V(5,3,1,1),y2=py+B(1.2),yc=py+ph;void Go(int x,int z){int i=x-mx,j=z-mz;if(i<0||j<0||i>=karte.GetLength(0)||j>=karte.GetLength(1)||karte[i,j]!=0)return;if(g.Get(x,py-1,z)==0||g.Get(x,y1,z)!=0||g.Get(x,y2,z)!=0)return;int up=yc+Slab-1;while(up>y2&&g.Get(x,up,z)==0)up-=Slab;if(up<=y2)return;karte[i,j]=1;q.Push((x,z));}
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
   for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){byte m=karte[i,j];if(m<2)continue;int x=i+mx,z=j+mz;if(m==2)Col(x,z,py,py+ph,L);else if(m==5){Col(x,z,py,yd,W2);Col(x,z,yd,py+ph,L);}else{if(m==4){bool bar=((x+z)%B(1.5)+B(1.5))%B(1.5)<V(2,1,1,1);Col(x,z,py,py+V(3,2,1,1),M);Col(x,z,py+V(3,2,1,1),yd,bar?M:G);}Col(x,z,yd,py+ph,m==4?M:L);if(Q==0&&b.Eben&&m==3&&yd<py+ph)g.Set(x,yd,z,W2);}}
   // floors: boards in flats, carpet in offices, stone in halls
   foreach(var r in raeume){byte f="LBHZhKW".IndexOf(r.k)>=0?W:"OPD".IndexOf(r.k)>=0?Ma("Andesite"):"YRM".IndexOf(r.k)>=0?P2:"cSXTQ".IndexOf(r.k)>=0?P:(byte)0;if(f==0)continue;double st=b.Eben?1:0.6;for(double v=r.z0+st/2;v<(b.r>0?Min(r.z1,r.z0+r.far+U):r.z1);v+=st)for(double u=r.x0+st/2;u<r.x1;u+=st*b.Weit(v)){var(x,z)=b.P(u,v);if(Kt(x,z)!=0&&g.Get(x,py-1,z)!=0)g.Set(x,py-1,z,f);}}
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
  string Umgang(Blatt b,string f,string h,string r,string l,string mid)
  {
   var k=kerne[0];if(k.turn==0&&b.z1-k.z1<2.5*U)return $"ze-1.4({f},ze(c,xa({h},xb({(b.z1 - k.z1 > 0.9 * U ? "zf(k,X)" : "k")},{h}))))";if(k.turn==2&&k.z0-b.z0<2.5*U)return $"zf(xa({f},xb({(k.z0 - b.z0 > 0.9 * U ? "ze(X,k)" : "k")},{f})),zf1.4(c,{h}))";
   return k.x0-b.x0>6.4*U?$"ze-1.4({f},ze(c,zf(xa-1.4(x>2.4(r4.6({mid}),T),xa(c,xb(k,xb1.4(c,x<2.4(T,r4.6({mid})))))),zf1.4(c,{h}))))":$"ze-1.4({f},zf1.4(xa-1.4({r},xb1.4({Ring},{l})),{h}))";
  }
  Func<Blatt,string>anders;
  void Geschosse(List<Kern>ks,byte c,Func<int,int,string>plan,Func<int,int,Blatt[]>sheet=null,int from=0,bool raw=false,int basis=1)
  {
   if(Q>1||roomsK>2)return;kerne=ks;foreach(var k in ks){Stockwerke(k,from);Bauen(k,c,raw);}var k0=ks[0];if(roomsK>1||raw||k0.fl.Count==0)return;int n=k0.fl.Count,sx=(k0.x0+k0.x1)/2,sz=(k0.z0+k0.z1)/2,o=B(0.7);if(k0.turn==0)sz=k0.z0-o;else if(k0.turn==2)sz=k0.z1+o;else if(k0.turn==1)sx=k0.x0-o;else sx=k0.x1+o;
   for(int i=0;i<n;i++)
   {
    (py,ph)=k0.fl[i];string s=plan(i,n);if(s==null)continue;var alle=ways.ToArray();ways.RemoveAll(q=>Abs(q.y-py)>B(2));wege0=ways.Count;void Zu(){ways.Clear();ways.AddRange(alle);}Flut(sx,sz);var l=sheet?.Invoke(i,n);fluegel=l!=null&&l.Length>1;if(l!=null){foreach(var q in l)Etage(i>=basis&&anders!=null?anders(q):q.plan??s,q,i);Zu();continue;}int x0=int.MaxValue,z0=x0,x1=int.MinValue,z1=x1;for(int x=0;x<karte.GetLength(0);x++)for(int z=0;z<karte.GetLength(1);z++)if(karte[x,z]!=0){x0=Min(x0,x);x1=Max(x1,x);z0=Min(z0,z);z1=Max(z1,z);}if(x1<x0){Zu();continue;}
    var one=new Blatt{x0=x0+mx,z0=z0+mz,x1=x1+mx+1,z1=z1+mz+1};if(i>=basis&&anders!=null)s=anders(one);else if(s[0]=='*'){string len=s.Substring(1);s=Umgang(one,$"r{len}(O)",$"r{len}(O)",$"q{len}(O)",$"q{len}(O)","D");}Etage(s,one,i);Zu();
   }
  }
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
  void Sperren(){void Zu(int x,int z){x-=mx;z-=mz;if(x>=0&&z>=0&&x<karte.GetLength(0)&&z<karte.GetLength(1))karte[x,z]=0;}foreach(var q in spindel)if(q.y>py+B(1)&&q.y<py+ph+B(4)&&!spindel.Exists(o=>o.x==q.x&&o.z==q.z&&o.y>py+B(1)&&o.y<q.y))for(int x=-q.r;x<q.r;x++)for(int z=-q.r;z<q.r;z++)if(Sq(x+0.5)+Sq(z+0.5)<q.r*q.r)Zu(q.x+x,q.z+z);foreach(var q in fluege)if(Abs(q.y-py)<3)for(int x=q.x0;x<=q.x1;x++)for(int z=q.z0;z<=q.z1;z++)Zu(x-shift,z);}
 }
}
