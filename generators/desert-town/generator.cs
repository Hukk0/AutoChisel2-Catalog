using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class DesertTownGenerator:IShapeGenerator
{
 public string Name=>"DesertTown";
 public string DisplayName=>Lang.L("Desert town","Город в пустыне");
 public string Description=>Lang.L("Houses and other buildings of the desert, 28 kinds: a clay house with beams, a governor's palace with a minaret, a tower on sloping buttresses, market stalls, a merchant's house with bays of lattice, the tower houses of Sanaa and Shibam, a house round a court, a house with wind towers, Nubian and beehive houses, a store of vaulted cells, mosques of clay, with a great dome, with tiles, with a square minaret, a spiral minaret, a caravanserai, a covered bazaar, a bath house, a pigeon tower, a tomb, a cistern, a well, a town gate, tents and a homestead on a desert planet. Arches, lattices, merlons, domes, minarets, ornament and furnished rooms can be changed; in full size there are halls for prayer under open domes, a bath with its pools, cells and stairs in the wide minarets inside.","Дома и другие постройки пустыни, 28 видов: глиняный дом с балками, дворец правителя с минаретом, башня на откосах, торговые ряды, дом купца с решётчатыми балконами, дома-башни Саны и Шибама, дом вокруг дворика, дом с ветроловами, нубийский дом и дома-ульи, хранилище из сводчатых ячеек, мечети — глиняная, с большим куполом, с изразцами, с квадратным минаретом, спиральный минарет, караван-сарай, крытый базар, баня, голубиная башня, мавзолей, водохранилище, колодец, городские ворота, шатры и ферма на пустынной планете. Меняются арки, решётки, зубцы, купола, минареты, узоры и комнаты с мебелью; в полный рост внутри есть молельные залы под открытыми куполами, баня с бассейнами, кельи и лестницы в широких минаретах.");

 static readonly string[]Kinds={
  "Adobe|Clay house with beams|Глиняный дом с балками","Palace|Governor's palace with a minaret|Дворец правителя с минаретом","Slant|House with a tower on buttresses|Дом с башней на откосах","Market|Market stalls under a wall|Торговые ряды у стены","Merchant|Merchant's house with lattice bays|Дом купца с решётчатыми балконами","Sanaa|Tower house of Sanaa|Дом-башня Саны","Shibam|Clay tower house of Shibam|Глиняная башня Шибама","Riad|House round a court (riad)|Дом вокруг дворика (риад)","Wind|House with wind towers|Дом с ветроловами","Nubian|Painted Nubian house|Расписной нубийский дом",
  "Beehive|Beehive houses|Дома-ульи","Cells|Store of vaulted cells|Хранилище из сводчатых ячеек","Clay|Clay mosque with beams|Глиняная мечеть с балками","Ottoman|Mosque with a great dome|Мечеть с большим куполом","Persian|Mosque with a tiled portal|Мечеть с изразцовым порталом","Maghreb|Mosque with a square minaret|Мечеть с квадратным минаретом","Spiral|Spiral minaret|Спиральный минарет","Minaret|Minaret of any form|Минарет любого вида","Caravan|Caravanserai|Караван-сарай","Bazaar|Covered bazaar|Крытый базар",
  "Bath|Bath house with domes|Баня с куполами","Pigeon|Pigeon tower|Голубиная башня","Tomb|Tomb with a ribbed dome|Мавзолей с ребристым куполом","Cistern|Cistern under a dome|Водохранилище под куполом","Well|Well under an awning|Колодец под навесом","Gate|Town gate|Городские ворота","Tents|Tents of nomads|Шатры кочевников","Homestead|Homestead on a desert planet|Ферма на пустынной планете"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Heads={"Auto|As the kind has it|Как у вида","Straight|Straight|Прямые","Flat|Flat arch|Плоская арка","Round|Round|Круглые","Pointed|Pointed|Стрельчатые","Steep|Steep|Острые высокие","Horseshoe|Horseshoe|Подковой","Ogee|Ogee|Килевидные","Cusped|With lobes|С лепестками","Stepped|Stepped|Ступенчатые","Triangle|Triangles|Треугольные"};
 static readonly string[]Fills={"Auto|As the kind has it|Как у вида","Lattice|Wooden lattice|Деревянная решётка","Glass|Glass|Стекло","Open|Open|Пустые","Shutters|Shutters|Ставни","Stone|Pierced stone|Резной камень","Colours|Coloured glass|Цветные стёкла"};
 static readonly string[]Rims={"Auto|As the kind has it|Как у вида","None|None|Нет","Band|A band|Полоса","Panel|A straight panel|Прямоугольная рамка","Two|Stones of two colours|Камни двух цветов","White|A broad white band|Широкая белая полоса","Hood|A band with a hood|Полоса с козырьком"};
 static readonly string[]Edges={"Auto|As the kind has it|Как у вида","Plain|A plain wall|Ровный парапет","Blocks|Blocks|Прямые зубцы","Steps|Steps|Ступенчатые зубцы","Leaves|Leaves|Зубцы-листья","Teeth|Round teeth|Круглые зубчики","Corners|Only at the corners|Только по углам","Cones|Cones of clay|Глиняные конусы"};
 static readonly string[]Domes={"Auto|As the kind has it|Как у вида","Half|Half ball|Полушар","Pointed|Pointed|Стрельчатый","Onion|Onion|Луковица","Low|Low|Пологий","Ribbed|Ribbed|Ребристый","Cone|Cone|Конус"};
 static readonly string[]Beams0={"Auto|As the kind has it|Как у вида","None|None|Нет","One|Under the roof|Под крышей","All|At every storey|На каждом этаже"};
 static readonly string[]Counts={"Auto|As the kind has it|Как у вида","None|None|Нет","One|One|Один","Two|Two|Два","Four|Four|Четыре"};
 static readonly string[]Minarets={"Auto|As the kind has it|Как у вида","Round|Round with galleries|Круглый с балконами","Pencil|Slender with a pointed cap|Тонкий с острым колпаком","Square|Square|Квадратный","Eight|Square, eight-sided, round|Квадрат, восьмигранник, круг","Clay|Clay with beams|Глиняный с балками","Tiled|Round, tiled|Круглый в изразцах","Stepped|Stepped|Ступенчатый"};
 static readonly string[]Bays={"Auto|As the kind has it|Как у вида","None|None|Нет","Few|Some|Несколько","Many|At every window upstairs|У каждого окна наверху"};
 static readonly string[]Orns={"Auto|As the kind has it|Как у вида","None|None|Нет","White|White zigzag|Белый зигзаг","Tiles|Glazed tiles|Изразцы","Paint|Painted triangles|Роспись треугольниками","Bricks|Brick relief|Узор из кирпича"};
 static readonly string[]Skins={"Auto|As the kind has it|Как у вида","Plain|Smooth|Гладкие","Clay|Clay|Глина","Bricks|Mixed bricks|Пёстрый кирпич","Stones|Patches of stone|Пёстрый камень","Blocks|Cut stone|Тёсаный камень","Worn|Plaster falling off|Осыпавшаяся штукатурка","Stripes|Wide stripes|Широкие полосы","Plinth|Stone below|Каменный низ"};
 static readonly int[]SkinNo={0,0,14,4,6,7,12,17,16};
 static readonly string[]YesNo={"Auto|As the kind has it|Как у вида","Yes|Yes|Да","No|No|Нет"};
 static readonly string[]Grounds={"None|Nothing|Ничего","Paved|Paved|Мощёный двор","Things|Paved, with jars, rugs and benches|Мощёный двор с кувшинами, коврами и лавками"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Insides={"All|Rooms with furniture|Комнаты с мебелью","Rooms|Rooms without furniture|Комнаты без мебели","Floors|Only floors and stairs|Только этажи и лестницы","Empty|Empty|Пусто"};
 const string Stones="Auto Sandstone SandBricks SandAged SandCobble Limestone LimeBricks LimeCobble LimeAged Mudbrick MudDark Rammed Claystone ClayBricks Conglomerate Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubGreen DaubAsh DaubBrown Chalk ChalkBricks Granite GraniteBricks Andesite AndesiteBricks Basalt Shale Slate Phyllite Travertine WhiteMarble GreenMarble RedMarble RedBrick OrangeBrick TanBrick BrownBrick CreamBrick FireBrick PaintWhite PaintBlue PaintTeal PaintYellow PaintOrange PaintRed PaintGreen";
 const string Covers="Auto DaubOrange DaubPink DaubYellow Plaster Sandstone Limestone Rammed Mudbrick PaintTeal PaintBlue PaintGreen BlueGlass GreenMarble Lead Steel Gold Copper OldCopper TileRed TileOrange TileCopper Andesite Slate Chalk";
 const string Woods="Auto Acacia Redwood Walnut Ebony Oak Birch Larch Pine Purpleheart Cypress Aged Plaster";
 const string Cloths="Auto TileRed PaintRed PaintOrange PaintYellow PaintGreen PaintTeal PaintBlue PaintViolet Purpleheart DaubYellow DaubOrange DaubBrown Plaster Shale Andesite";
 const string Metals="Auto Gold Bronze Copper BlackBronze Iron Lead Steel OldCopper";
 const string Glasses="Auto Glass Quartz VintageGlass SmokyGlass BlueGlass GreenGlass BrownGlass YellowGlass RedGlass VioletGlass";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size of the plan, %","Размер плана, %",100,70,160),Slider("storeys","Storeys (0: as the kind)","Этажей (0 — как у вида)",0,0,12),Slider("parts","Bays, stalls, cells, domes in a row (0: as the kind)","Пролётов, лавок, ячеек, куполов в ряд (0 — как у вида)",0,0,9),Slider("high","Height of the storeys, % (doors stay above a man's height)","Высота этажей, % (двери не ниже роста игрока)",100,80,150),Slider("row","Buildings in a row","Построек в ряд",1,1,5),
  Menu("head","Heads of windows and arches","Верх окон и арок",Heads),Menu("fill","In the windows","В окнах",Fills),Menu("rim","Frames of the openings","Обрамление проёмов",Rims),Menu("bays","Bays of lattice","Решётчатые балконы",Bays),Menu("edge","Edge of the roofs","Край крыш",Edges),Menu("dome","Form of the domes","Форма куполов",Domes),Menu("beams","Ends of beams","Концы балок",Beams0),
  Menu("minarets","Minarets","Минареты",Counts),Menu("minform","Form of the minarets","Вид минаретов",Minarets),Menu("orn","Ornament","Узоры",Orns),Menu("skin","Surface of the walls","Поверхность стен",Skins),Menu("awn","Awnings and lattice roofs","Навесы и решётчатые крыши",YesNo),Menu("doors","Doors (full and half size)","Двери (в полный рост и половину)",Doors0),Menu("ground","Round the building","Вокруг постройки",Grounds),Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("wall","Walls","Стены",Some(Stones)),Menu("wall2","Second material of the walls","Второй материал стен",Some(Stones)),Menu("trim","Trim","Отделка",Some(Stones)),Menu("cover","Domes","Купола",Some(Covers)),Menu("tile","Second colour of domes and tiles","Второй цвет куполов и изразцов",Some(Covers)),Menu("wood","Beams","Балки",Some(Woods)),Menu("wood2","Lattices and doors","Решётки и двери",Some(Woods)),Menu("cloth","Cloth","Ткань",Some(Cloths)),Menu("cloth2","Second cloth","Вторая ткань",Some(Cloths)),Menu("metal","Metal parts","Металл",Some(Metals)),Menu("glass","Glass","Стекло",Some(Glasses)),Check("mirror","Mirrored","Зеркально",false)};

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
 static Func<int,int>Rows(double pitch,int run)=>e=>(int)Round(pitch*run*(e/run+1));
 static void Under(Pen w,int n,int y,int over,Func<int,int>lift,int thick,int t,byte c){for(int x=0;x<n;x++){int e=Min(x,n-1-x)+over;w.Box(x,y,0,x+1,y+lift(e)-thick,t,c);}}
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
  public Haus(Args a,Pen p,int no){this.a=a;g=home=p;Q=p.Q;U=p.U;sh=4-Q;kind=a["kind"];seed=a["seed"]+no*13;}
  // surface, heads, filling, frames, edge of the roof, domes, beams, minarets, form of the minarets, bays, ornament, awnings
  /// <summary>How low the storeys of a kind may get, percent: its doors and eaves stay above the head of a player.</summary>
  static readonly int[]Low={80,80,80,80,80,80,80,80,80,90,95,95,80,80,80,80,80,80,80,80,90,80,80,80,80,80,95,80};
  static readonly string[]Usual={"14 8 0 0 0 0 1 0 0 0 0 0","14 3 0 0 1 0 2 1 0 1 0 1","14 3 0 0 1 0 1 0 0 1 0 0","14 3 0 0 1 0 1 0 0 0 0 1","7 3 0 1 3 0 0 0 0 2 0 0","4 2 5 4 2 0 0 0 0 0 1 0","14 0 0 0 5 0 0 0 0 0 0 0","0 5 0 2 1 0 0 0 2 0 2 0","14 3 4 0 0 0 1 0 0 0 0 0","0 2 0 0 5 0 0 0 0 0 3 0",
   "14 2 2 0 0 5 0 0 0 0 0 0","14 2 0 0 0 0 0 0 4 0 0 0","14 0 2 0 6 5 2 0 4 0 0 0","7 3 1 1 3 0 0 2 1 0 0 0","4 3 4 2 0 1 0 2 5 0 2 0","0 5 4 2 2 0 0 1 2 0 0 0","4 3 2 0 0 0 0 0 0 0 0 0","4 3 0 0 2 2 0 1 3 0 0 0","4 3 2 1 2 0 0 0 0 0 0 0","4 3 2 1 0 0 0 0 0 0 0 1",
   "14 3 4 1 0 0 0 0 0 0 0 0","14 2 0 0 3 0 0 0 0 0 1 0","4 3 4 2 0 4 0 0 5 0 2 0","14 3 2 0 0 3 0 0 0 0 0 0","14 3 2 0 0 0 1 0 0 0 0 1","0 5 0 2 2 0 0 0 0 0 4 0","0 3 0 0 0 0 0 0 0 0 0 1","0 2 2 0 0 0 0 0 0 0 0 0"};
  static readonly string[]Blocks0={// walls | second | trim | domes | tile | beams | lattices | cloth | cloth 2 | metal | glass
   "Limestone|LimeAged|Limestone|Limestone|DaubOrange|Acacia|Walnut|TileRed|DaubYellow|Bronze|Glass","Sandstone|Suevite|SandBricks|DaubOrange|TileRed|Acacia|Walnut|Plaster|TileRed|Gold|Glass","Sandstone|SandAged|SandBricks|DaubOrange|TileRed|Acacia|Walnut|TileRed|Plaster|Gold|Glass","Sandstone|SandBricks|SandBricks|DaubOrange|TileRed|Acacia|Walnut|PaintRed|Plaster|Bronze|Glass","Chalk|Travertine|Plaster|DaubOrange|GreenMarble|Redwood|Acacia|DaubGreen|Plaster|Bronze|Glass","TanBrick|Andesite|Plaster|Plaster|TileOrange|Oak|Walnut|TileRed|Plaster|Bronze|VintageGlass","Rammed|MudDark|Plaster|Plaster|Rammed|Oak|Walnut|TileRed|Plaster|Bronze|Glass","DaubPink|Travertine|Plaster|PaintGreen|PaintBlue|Cypress|Acacia|PaintOrange|Plaster|Bronze|Glass","DaubTan|DaubLight|Plaster|DaubTan|DaubOrange|Oak|Walnut|TileRed|Plaster|Bronze|Glass","PaintWhite|DaubYellow|PaintBlue|PaintWhite|PaintYellow|Oak|PaintTeal|PaintBlue|PaintOrange|Bronze|Glass",
   "Rammed|LimeAged|DaubLight|Rammed|Mudbrick|Oak|Walnut|TileRed|DaubYellow|Bronze|Glass","DaubTan|LimeAged|DaubLight|DaubTan|Mudbrick|Oak|Walnut|TileRed|DaubYellow|Bronze|Glass","Rammed|MudDark|Rammed|Rammed|Mudbrick|Acacia|Walnut|TileRed|DaubYellow|Bronze|Glass","Limestone|Chalk|Chalk|Steel|Lead|Walnut|Walnut|TileRed|Plaster|Gold|BlueGlass","FireBrick|SandBricks|Plaster|PaintTeal|PaintBlue|Walnut|Walnut|TileRed|Plaster|Gold|BlueGlass","Plaster|DaubTan|DaubTan|PaintGreen|PaintTeal|Cypress|Acacia|TileRed|Plaster|Gold|Glass","FireBrick|SandBricks|SandBricks|Sandstone|SandBricks|Oak|Walnut|TileRed|Plaster|Bronze|Glass","Sandstone|SandAged|Limestone|DaubOrange|PaintTeal|Acacia|Walnut|TileRed|Plaster|Gold|Glass","FireBrick|SandBricks|Travertine|Sandstone|PaintTeal|Acacia|Walnut|TileRed|DaubYellow|Bronze|Glass","FireBrick|TanBrick|Travertine|Sandstone|PaintTeal|Acacia|Walnut|PaintRed|Plaster|Bronze|Glass",
   "DaubLight|DaubTan|Plaster|DaubLight|DaubTan|Oak|Walnut|TileRed|Plaster|Copper|BlueGlass","Rammed|DaubTan|Plaster|Rammed|TileOrange|Oak|Walnut|TileRed|Plaster|Bronze|Glass","FireBrick|SandBricks|Plaster|PaintTeal|PaintBlue|Walnut|Walnut|TileRed|Plaster|Gold|BlueGlass","Rammed|Mudbrick|DaubLight|Rammed|Mudbrick|Oak|Walnut|TileRed|Plaster|Bronze|Glass","SandCobble|SandBricks|Sandstone|DaubOrange|TileRed|Acacia|Walnut|TileRed|DaubYellow|Iron|Glass","DaubPink|DaubOrange|Sandstone|DaubOrange|PaintGreen|Acacia|Walnut|TileRed|Plaster|Bronze|Glass","Sandstone|SandCobble|DaubYellow|TileRed|DaubYellow|Oak|Walnut|DaubBrown|Plaster|Bronze|Glass","DaubLight|DaubTan|Travertine|DaubLight|DaubTan|Steel|Iron|DaubOrange|DaubTan|Steel|SmokyGlass"};
  int nst,parts,boxes,minNo,minK,ground,wantN;bool awn,things,pool;
  int A(string id,int usual)=>a[id]>0?a[id]-1:usual;
  public int Left,Right,Gap;int plot0,plot1;
  /// <summary>How far to the sides a house stands that is not made of boxes.</summary>
  void Lot(double x0,double x1){plot0=Min(plot0,X(x0));plot1=Max(plot1,X(x1));}
  void Setup()
  {
   var u=Array.ConvertAll(Usual[kind].Split(' '),int.Parse);var b=Blocks0[kind].Split('|');string Id(string menu,int i)=>a.Text(menu)=="Auto"?b[i]:a.Text(menu);byte Mine(string menu,int i)=>Ma(Id(menu,i));
   S=Mine("wall",0);S2=Mine("wall2",1);T=Mine("trim",2);D=Mine("cover",3);D2=Mine("tile",4);W=Mine("wood",5);W2=Mine("wood2",6);C=Mine("cloth",7);C2=Mine("cloth2",8);M=Mine("metal",9);G=Mine("glass",10);F=W2;S3=Like(S);R=S;R2=W;P=Ma("Sandstone")==S?Ma("SandBricks"):Ma("Sandstone");P2=Ma("SandCobble");L=Ma("DaubLight");Fl=S==Ma("PaintWhite")?Ma("DaubTan"):S3;Wa=Ma("BlueGlass");Lt=Ma("YellowGlass");
   kx=a["size"]/100.0;ky=Max(a["high"],Low[kind])/100.0;wantN=a["storeys"];parts=a["parts"];skin=a["skin"]>0?SkinNo[a["skin"]]:u[0];form=A("head",u[1]);fill=A("fill",u[2]);rim=A("rim",u[3]);edge0=A("edge",u[4]);domeK=a["dome"]-1;domeU=u[5];beams=A("beams",u[6]);minNo=a["minarets"]>0?new[]{0,0,1,2,4}[a["minarets"]]:u[7];minK=A("minform",u[8]);boxes=A("bays",u[9]);orn=A("orn",u[10]);awn=a["awn"]==0?u[11]==1:a["awn"]==1;ground=a["ground"];things=ground==2;doorsOpen=a["doors"]==0;roomsK=a["inside"];inside=roomsK==0;bare0=Q>1||roomsK>2;pane=0;rail=3;tiles=5;east=true;pitchK=eaveK=100;more=Ost;
  }
  int domeU;
  int Nst(int usual)=>wantN>0?wantN:usual;
  int Parts(int usual)=>parts>0?parts:usual;
  static string Many(int n,double h){var s=h.ToString(System.Globalization.CultureInfo.InvariantCulture);return string.Join(" ",Array.ConvertAll(new int[Max(1,n)],q=>s));}
  static string Word(double b)=>b.ToString(System.Globalization.CultureInfo.InvariantCulture);
  public void Plan()
  {
   Setup();terrasse=true;switch(kind){case 0:Adobe();break;case 1:Palace();break;case 2:Slant();break;case 3:Market();break;case 4:Merchant();break;case 5:Sanaa();break;case 6:Shibam();break;case 7:Riad();break;case 8:Wind();break;case 9:Nubian();break;case 10:Beehive();break;case 11:Cells();break;case 12:Clay();break;case 13:Ottoman();break;case 14:Persian();break;case 15:Maghreb();break;case 16:Spiral();break;case 17:Single();break;case 18:Caravan();break;case 19:Bazaar();break;case 20:Bath();break;case 21:Pigeon();break;case 22:Tomb();break;case 23:Cistern();break;case 24:Well();break;case 25:Gate();break;case 26:Tents();break;case 27:Homestead();break;}
   if(a["beams"]>1&&"4 5 9 11 13 14 15 16 18 19 ".Contains(kind+" "))foreach(var m in all.ToArray())for(int i=beams>1?1:m.N;i<=m.N;i++)for(int s=0;s<4;s++)Balken(m,s,m.ys[i]-B(kind==9?1.4:0.9));if(roomsK<3)Do(6,Rooms);int x0=int.MaxValue,x1=int.MinValue;foreach(var m in all){x0=Min(x0,m.x0);x1=Max(x1,m.x1);}if(all.Count==0){x0=0;x1=1;}Left=-Min(x0,plot0);Right=Max(x1,plot1);Gap=kind==3||kind==11||kind==4||kind==5?0:B(kind==24?2:3);
  }
  public void Go(int at){g=home.At(at,0,0);shift=at;foreach(var m in all)most=Max(most,m.Y1);most+=B(14);DoAll();}
  void Hof(double x0,double z0,double x1,double z1){if(ground==0)return;Garten(x0,z0,x1,0,z1,false);if(!things)return;Kruege(x0+1.2,z0+1.2);Matte(x1-2.4,z0+1.4);Bank1((x0+x1)/2+2.6,z0+0.9);Korb(x0+2.6,z0+0.9,1);}
  // ---- openings of the town ----
  /// <summary>w W a windows, n slit, A open arch, d D doors, m a bay of lattice, f a window with a half-round light over it, k a blind niche.</summary>
  bool Ost(Pen w,Mass m,char k,int x0,int x1,int y,int h,int ya,int yb,int no,int lev)
  {
   switch(k)
   {
    case 'w':case 'W':case 'a':if(boxes==2&&(lev>0||m.low>0)&&kind!=4&&Q<3){Bucht(w,m,x0-V(6,3,1,1),x1+V(6,3,1,1),ya-V(6,3,1,1),Min(yb+V(4,2,1,0),y+h-V(6,3,1,1)),0.75);return true;}Oeff(w,x0,x1,ya,yb,m.th,form,fill,no);return true;
    case 'n':{int r=rim;rim=0;Oeff(w,x0,x1,ya,yb,m.th,x1-x0<3?0:form,fill==3||Q>1?2:fill,no);rim=r;return true;}
    case 'A':Oeff(w,x0,x1,ya,yb,m.th,form,2,no);Way(w,(x0+x1)/2,ya);return true;
    case 'd':case 'D':Tuer1(w,x0,x1,ya,yb,m.th,no);return true;
    case 'm':if(boxes==0){int n=Min(x1-x0,B(1)),a0=(x0+x1-n)/2;Oeff(w,a0,a0+n,ya+V(6,3,1,0),yb-V(4,2,1,0),m.th,form,fill,no);}else Bucht(w,m,x0,x1,ya,yb,0.95);return true;
    case 'f':{if(boxes==2&&Q<3){Bucht(w,m,x0-V(4,2,1,1),x1+V(4,2,1,1),ya-V(5,3,1,1),ya+(yb-ya)*56/100,0.75);ya+=(yb-ya)*56/100+V(8,4,1,1);if(yb-ya>V(6,3,1,1))Oeff(w,x0,x1,ya,yb,m.th,2,5,no);return true;}int hh=yb-ya,lo=hh*56/100,gap=V(5,3,1,1);Oeff(w,x0,x1,ya,ya+lo-gap,m.th,0,fill==5?0:fill,no);if(hh-lo>0)Oeff(w,x0,x1,ya+lo,yb,m.th,form==0?2:form,5,no);return true;}
    case 'k':Oeff(w,x0,x1,ya,yb,m.th,form,7,no);return true;
   }
   return false;
  }
  void Bucht(Pen w,Mass m,int x0,int x1,int ya,int yb,double deep)=>Do(5,()=>Roschan(w,x0,x1,ya,yb,Max(1,B(deep)),m.th));
  /// <summary>A door of boards with nails, its head as the windows have it.</summary>
  void Tuer1(Pen w,int x0,int x1,int ya,int yb,int th,int no){int f=form==8||form==9?0:form;if(doorsOpen&&Q<2&&inside){Oeff(w,x0,x1,ya,yb,th,f,2,no);int n=(x1-x0)/2,t=V(2,1,1,1);foreach(int s in new[]{0,1})for(int d=0;d<n;d++)for(int y=0;y<yb-ya;y++)if(Loch(f,x1-x0,yb-ya,d,y)){int x=s==0?x0:x1-t;if(w.Get(x,ya+y,th+d)==0)w.Box(x,ya+y,th+d,x+t,ya+y+1,th+d+1,Fuell(6,d,y,2*n,yb-ya,false,no));}}else Oeff(w,x0,x1,ya,yb,th,f,doorsOpen&&Q<2?2:6,no);if(Q<2&&ya==Slab)w.Box(x0,ya-V(2,1,0,0),-V(2,1,0,0),x1,ya,th,P2);Way(w,(x0+x1)/2,ya);}
  /// <summary>A row of openings at a height of its own; from, to: the part of the wall it takes.</summary>
  void Reihe(Mass m,int s,double lo,double hi,double wide,double step,int what,double from=0,double to=1,int f=-1)=>Do(4,()=>
  {
   var w=Of(m,s);int n=m.Long(s),a0=(int)Round(n*from),len=(int)Round(n*(to-from)),wn=Max(1,B(wide)),ya=m.low+(int)Round(B(lo)*ky),yb=Max(ya+1,m.low+(int)Round(B(hi)*ky)),k=Max(1,(int)Floor((len-B(0.4))/Max(wn+1.0,step*kx*U)));int At(int i)=>2*i+1==k?(len-wn)/2:2*i+1>k?len-wn-At(k-1-i):(int)Round((2*i+1)*len/(2.0*k)-wn/2.0);for(int i=0;i<k;i++){int x=a0+At(i);if(yb<m.Y1&&!Zu(w,x,x+wn,ya,yb,m.th))Oeff(w,x,x+wn,ya,yb,m.th,f<0?form:f,what,i*7+s*100+(int)(lo*9));}
  });
  // ---- parts of the town ----
  /// <summary>Solid steps along the side of a box up to its roof.</summary>
  void Aussen(Mass m,int s,double from,double wide,int dir)=>Do(5,()=>
  {
   var w=Of(m,s);int rise=V(8,4,2,1),y1=m.Y1,k=(y1+rise-1)/rise,d=B(wide),a0=B(from),e=V(4,2,1,1),low=V(16,8,4,2);if(a0+k*rise>m.Long(s))a0=Max(0,m.Long(s)-k*rise);for(int i=0;i<k;i++){int x=dir>0?a0+i*rise:m.Long(s)-a0-(i+1)*rise,y=Min(y1,(i+1)*rise);for(int xx=x;xx<x+rise;xx++)if(w.Get(xx,y1-1,0)!=0){w.Box(xx,0,-d,xx+1,y,0,S);if(Q<3)w.Box(xx,y,-d,xx+1,y+V(6,3,1,1),-d+e,T);if(i>k-3)w.Box(xx,y1,0,xx+1,y1+low,V(8,4,1,1),0);}}
  });
  /// <summary>A roof of crossed laths; posts stand under it where no wall is.</summary>
  void Laube(double x0,double z0,double x1,double z1,double high,int y0=0){if(!awn)return;int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1),y=y0+(int)Round(B(high)*ky);if(bx-ax<2||bz-az<2)return;Do(5,()=>{int t=V(5,3,1,1),p=V(8,4,2,2),r=V(2,1,1,1),pw=V(6,3,1,1);for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){if(g.Get(x,y,z)!=0)continue;bool edge=x<ax+t||z<az+t||x>=bx-t||z>=bz-t;int u=((x+z)%p+p)%p,v=((x-z)%p+p)%p;if(edge)g.Box(x,y-t+1,z,x+1,y+r,z+1,W);else if(u<r||v<r)g.Box(x,y,z,x+1,y+r,z+1,W);}int nx=Max(1,(int)Round((bx-ax)/(3.6*U))),nz=Max(1,(int)Round((bz-az)/(3.6*U)));for(int i=0;i<=nx;i++)for(int j=0;j<=nz;j++){if(i>0&&i<nx&&j>0&&j<nz)continue;int px=ax+Sym(bx-ax,nx,i,pw,0),pz=az+Sym(bz-az,nz,j,pw,0);bool free=true;for(int yy=y0+1+(y0==0?Slab:0);yy<y-t;yy+=Max(1,B(0.5)))free&=g.Get(px,yy,pz)==0;if(!free)continue;int b=y0;while(b>0&&g.Get(px,b-1,pz)==0)b--;g.Box(px,b,pz,px+pw,y-t+1,pz+pw,W);}});}
  /// <summary>A striped awning that falls to the front; z0: at the wall, y: its height there.</summary>
  void Marki(int x0,int x1,int y,int z0,int deep,int fall,byte c1,byte c2){int p=V(8,4,2,1),t=V(2,1,1,1),hem=V(5,3,1,1);for(int i=0;i<deep;i++){int yy=y-i*fall/deep;for(int x=x0;x<x1;x++){byte c=((x-x0)/p&1)==0?c1:c2;g.Box(x,i==deep-1?yy-hem+((x-x0)%p==0&&Q==0?1:0):Min(yy,y-(i+1)*fall/deep+(i==deep-1?0:1))-0,z0-i-1,x+1,yy+t,z0-i,c);}}}
  static readonly string[]Heaps={"PaintOrange","PaintGreen","PaintYellow","TileRed","DaubOrange","Purpleheart","PaintRed","DaubYellow"};
  /// <summary>Goods on a counter or on the ground: heaps of fruit and spice, jars, rolls of cloth.</summary>
  void Ware(Pen p,int x0,int x1,int y,int z0,int z1,int no){int one=V(11,6,3,2),n=Max(1,(x1-x0)/one);for(int i=0;i<n;i++){int a0=x0+Edge(x1-x0,n,i)+V(1,0,0,0),a1=x0+Edge(x1-x0,n,i+1)-V(1,1,0,0),k=(int)(Hash01(i,no,seed+7)*4);byte c=Ma(Heaps[(int)(Hash01(i,no,seed+8)*Heaps.Length)]);if(Q>2){p.Box(a0,y,z0,a1,y+1,z1,c);continue;}int d=z1-z0,cx=(a0+a1)/2,cz=(z0+z1)/2,r=Min(a1-a0,d)/2;if(k<2){int h=V(5,3,1,1);if(Q<2)p.Box(a0,y,z0,a1,y+1,z1,W);for(int j=0;j<h;j++)p.Box(a0+j,y+(Q<2?1:0)+j,z0+j,a1-j,y+(Q<2?2:1)+j,z1-j,c);}else if(k==2&&r>0)Krug(p,cx,cz,y,Max(1,V(9,5,2,1)),Hash01(i,no,3)<0.5?S2:D2);else for(int j=0;j<V(3,2,1,1);j++)p.Box(a0,y+j*V(2,1,1,1),z0,a1,y+(j+1)*V(2,1,1,1),z1,j%2==0?c:C2);}}
  /// <summary>A jar.</summary>
  void Krug(Pen p,int cx,int cz,int y,int h,byte c){double r=h*0.38;for(int i=0;i<h;i++){double u=(i+0.5)/h,q=u<0.5?0.55+0.9*u:u<0.82?1-(u-0.5)*1.75:0.44+(u-0.82)*1.2;Drum(p,cx,cz,y+i,y+i+1,Max(0.75,r*q),0,0,Q<2&&(i==h*2/5||i==h*3/5)?D2:c);}}
  void Kruege(double x,double z)=>Ding(x,z,0,0.8,0.5,1.2,p=>{Krug(p,V(-6,-3,-1,0),0,0,V(16,8,4,2),D2);if(Q<3)Krug(p,V(5,3,1,0),V(-2,-1,0,0),0,V(11,6,3,1),S2);if(Q<2)Krug(p,1,-6,0,V(7,4,0,0),D2);});
  void Matte(double x,double z)=>Ding(x,z,0,1.2,0.7,0.2,p=>{int l=B(1.15),w0=Max(1,B(0.65));for(int a0=-l;a0<l;a0++)for(int b0=-w0;b0<w0;b0++)p.Set(a0,0,b0,Muster(a0+l,b0+w0,2*l,2*w0));});
  /// <summary>A bench of clay with a rug on it.</summary>
  void Bank1(double x,double z)=>Ding(x,z,0,1.1,0.4,0.7,p=>{int l=B(1.05),w0=Max(1,B(0.35)),h=V(8,4,2,1);p.Box(-l,0,-w0,l,h,w0,S);if(Q<3)for(int a0=-l/2;a0<l/2;a0++)for(int b0=-w0;b0<w0;b0++)p.Set(a0,h-(Q>1?1:0),b0,Muster(a0+l/2,b0+w0,l,2*w0));});
  void Korb(double x,double z,int no)=>Ding(x,z,0,0.4,0.4,0.8,p=>{double r=Vd(6,3,1.5,1);int h=V(7,4,2,1);Drum(p,0,0,0,h,r,0,0,W);Haube1(p,h,r*0.85,Ma(Heaps[no%Heaps.Length]));});
  void Haube1(Pen p,int y,double r,byte c){int h=Max(1,(int)(r*0.6));for(int i=0;i<h;i++)Drum(p,0,0,y+i,y+i+1,Max(0.75,r*Sqrt(1-Sq(i/(double)h))),0,0,c);}
  /// <summary>A rug that hangs on a wall.</summary>
  void Haenger(Mass m,int s,double at,int y1,double wide,double high)=>Do(5,()=>{var w=Of(m,s);int n=Max(1,B(wide)),h=Max(1,B(high)),x0=X(at)-(s%2==0?m.x0:m.z0)-n/2;for(int x=0;x<n;x++)for(int y=0;y<h;y++)if(w.Get(x0+x,y1-y-1,0)!=0&&w.Get(x0+x,y1-y-1,-1)==0)w.Set(x0+x,y1-y-1,-1,Muster(x,y,n,h));});
  /// <summary>A row of arches on pillars. p: x along the row, n: arches, h: its height, cw: how wide the pillars are.</summary>
  void Arkade(Pen p,int len,int n,int y0,int h,int th,int cw,byte c,byte top){for(int i=0;i<=n;i++){int x=Sym(len,n,i,cw,0),o=cw>V(6,4,9,9)?V(2,1,0,0):0;p.Box(x,y0,0,x+cw,y0+h,th,c);if(o>0&&th>2*o+2){p.Box(x,y0+V(6,3,1,1),0,x+cw,y0+h*55/100,th,0);p.Box(x+o,y0+V(6,3,1,1),o,x+cw-o,y0+h*55/100,th-o,top);}if(i==n)break;int a0=x+cw,a1=Sym(len,n,i+1,cw,0),w0=a1-a0,hh=h-V(8,4,1,1);if(w0<1)continue;int spring=Max(0,hh-(int)(w0*(form==5?0.9:form==0?0:0.75)));for(int xx=0;xx<w0;xx++)for(int y=0;y<h;y++)if(y>=hh||y>=spring&&!Loch(form,w0,hh,xx,y))p.Box(a0+xx,y0+y,0,a0+xx+1,y0+y+1,th,c);}if(Q<3)p.Box(0,y0+h-V(3,2,1,1),-V(2,1,0,0),len,y0+h,1,T);}
  /// <summary>A great niche with a pointed head that closes towards its back, and a door in it.</summary>
  void Iwan(Mass m,int s,int x0,int x1,int y1,int deep,int f,bool tiles0)=>Do(4,()=>
  {
   var w=Of(m,s);int n=x1-x0,h=y1-Slab,t=V(5,3,1,1),spring=Max(Max(1,Min(B(2.4),h*2/3)),h-(int)(n*0.62));w.Box(x0-t,0,0,x1+t,y1+t,deep+t,m.wall);for(int z=0;z<deep;z++){int st=V(6,3,1,1),k=z/st*st;double u=k/(double)deep;int hh=Max(spring+1,h-(int)((h-spring)*0.75*u));for(int x=0;x<n;x++)for(int y=0;y<h;y++)if(y<spring||Loch(f,n,hh,x,y))w.Set(x0+x,Slab+y,z,0);}
   if(tiles0)for(int x=0;x<n;x++)for(int y=V(12,6,2,1);y<h;y++)for(int z=0;z<=deep;z++){byte b=w.Get(x0+x,Slab+y,z);if(b==0)continue;if(z>0||Loch(f,n,h,x,y))w.Set(x0+x,Slab+y,z,Mosaik(x+640,y));break;}
   if(rim>0&&Q<3){int q=V(4,2,1,1);for(int x=-q;x<n+q;x++)for(int y=0;y<h+q;y++)if(!Loch(f,n,h,x,y)&&Loch(f,n+2*q,h+q,x+q,y)&&w.Get(x0+x,Slab+y,0)!=0)w.Box(x0+x,Slab+y,-V(1,1,0,0),x0+x+1,Slab+y+1,1,T);}
   int dw=Max(1,Min(n/2,B(1.8))),a0=(x0+x1-dw)/2;Tuer1(w.At(0,0,deep),a0,a0+dw,Slab,Slab+Min(B(2.6),Max(spring,h-(int)((h-spring)*0.75)-V(4,2,1,1))),t,3);if(Q<3&&spring>B(5))Oeff(w.At(0,0,deep),a0,a0+dw,Slab+B(3.4),Slab+B(5),t,form,fill,8);
  });
  // ---- the kinds ----
  void Adobe()
  {
   int n=Nst(1),y=0;double x0=0,z0=0;Mass m=null,first=null;for(int i=0;i<n;i++){m=Bx(x0,z0,13,9,y,i==0?"4.3":"3.5",0,-1,i==0?"LKW":"BW");first??=m;Fr(m,0,i==0?". d1.3:0:2.4 . a0.8:1:3.1 . a0.8:1:3.1 . a0.8:1:3.1 .":". a0.8:0.9:2.7 . a0.8:0.9:2.7 .");Fr(m,1,i==0?n>1?"-":". a0.8:1:3.1 . a0.8:1:3.1 .":". d1.1:0:2.3 . a0.8:0.9:2.7 .");Fr(m,2,". a0.8:1:3 . a0.8:1:3 .");Fr(m,3,i==0?"-":". a0.8:0.9:2.7 .");Lehm(m,0.7);Band(m,m.Y1-B(0.5),orn);y=m.Y1;if(i%2==0)x0=Min(8,x0+4.4);else z0=Min(4,z0+2.6);}
   if(n>1)Aussen(first,1,1,1.1,1);var b=Bx(13,2.6,19,9,0,"3.6",0,-1,"M");Fr(b,0,". u4.4:0:2.8 .");Fr(b,3,". a0.7:1.1:2.6 .");Lehm(b,0.5,"03");Do(4,()=>{var w=Of(b,0);});Laube(0.4,-3,12.6,0,3.1);if(minNo>0)Minar(16,6.4,b.Y1,2.8,11,minK);if(things)Haenger(first,0,7,first.Y1+B(0.6),1.4,1.8);Hof(-2,-5,21,11);
  }
  void Palace()
  {
   int n=Nst(3);var m=Bx(0,0,16,14,0,("5.2 "+(n>1?Many(n-1,4.2):"")).Trim(),0,-1,"SLB");string low=". A2.9:0:3.2 . A2.9:0:3.2 . A2.9:0:3.2 .",mid=".6 m3:0.7:3.2 . a0.8:1:2.8 . m3:0.7:3.2 .6",top=". a0.9:0.9:2.9 . a0.9:0.9:2.9 . m4.6:0.5:3.1 . a0.9:0.9:2.9 . a0.9:0.9:2.9 .";var rows=new List<string>{low};for(int i=1;i<n;i++)rows.Add(i%2==1&&n>2?mid:top);Fr(m,0,rows.ToArray());Fr(m,1,". A2.4:0:3.2 . a0.9:1:2.9 . a0.9:1:2.9 .",". a0.9:1:2.9 . a0.9:1:2.9 . a0.9:1:2.9 .");Fr(m,2,". a0.9:1:2.9*3 .");Fr(m,3,"-",". a0.9:1:2.9 . a0.9:1:2.9 .");Lehm(m,0.7,"0123");Band(m,m.Y1-B(0.6),orn);
   var l=Bx(16,3,27,13,0,n>1?"5 3.8":"5",0,-1,"LK");Fr(l,0,". D1.9:0:3.2 . a0.9:1:2.8 a0.9:1:2.8 .",". a0.9:1:2.8 a0.9:1:2.8 . a0.9:1:2.8 a0.9:1:2.8 .");Fr(l,3,". a0.9:1:2.8 . a0.9:1:2.8 .");Fr(l,2,". a0.9:1:2.8 . a0.9:1:2.8 .");Lehm(l,0.7,"03");Kuppel(21.5,8,l.Y1,3.3,domeU,D,0.7);var r=Bx(-8,4,0,13,0,"4.6",0,-1,"K");Fr(r,0,". d1.3:0:2.5 . a0.9:1:2.8 .");Fr(r,1,". a0.9:1:2.8 . a0.9:1:2.8 .");Fr(r,2,". a0.9:1:2.8 .");Lehm(r,0.6,"01");Kuppel(-4,8.6,r.Y1,2.7,domeU,D,0.5);Laube(-7.8,-1.6,-0.1,4,3.8);
   if(minNo>0)Minar(3.6,4,m.Y1,5,17,minK,-1,PI/2);if(minNo>1)Minar(13,10.6,m.Y1,4,13,minK);if(minNo>2){Minar(3.6,10.6,m.Y1,4,13,minK);Minar(12.6,4,m.Y1,4,13,minK);}if(things){Haenger(m,0,5,m.Y1+B(0.6),1.6,2.2);}Hof(-9,-5,28,15);
  }
  void Slant()
  {
   int n=Nst(4);var b=Bx(0,0,15,12,0,"5",0,-1,"LKB");Fr(b,0,". a0.9:1.1:2.9 a0.9:1.1:2.9 . D1.7:0:3 . a0.9:1.1:2.9 a0.9:1.1:2.9 .");Fr(b,1,". a0.9:1.1:2.9 . a0.9:1.1:2.9 . a0.9:1.1:2.9 .");Fr(b,2,". a0.9:1.1:2.9 . a0.9:1.1:2.9 .");Fr(b,3,". a0.9:1.1:2.9 . a0.9:1.1:2.9 .");Lehm(b,0.7);Band(b,b.Y1-B(0.5),orn);double hi=3.5*n;var t=Bx(4,2.6,11,9.4,b.Y1,Many(n,3.5),0,-1,"SOLB");Dach(t,1,0.3,0,-1,R,t.wall,0.6);Zinnen(t,0.6);double lo=Min(4.4,hi*0.35),up=Max(lo+1.4,hi*0.78);
   for(int s=0;s<4;s++){int ss=s;Reihe(t,s,lo,up,0.55,1.7,2,0.12,0.88,0);Do(5,()=>{var w=Of(t,ss);int len=t.Long(ss),y0=t.low,h=(int)(B(lo)*ky)-V(3,2,1,1),wd=Max(1,len/5),d=B(1.9);for(int i=0;i<3;i++){int x=Sym(len,2,i,wd,0);for(int y=0;y<h;y++){int q=(int)Ceiling(d*Pow(1-y/(double)h,1.15));if(Q<2&&y%V(4,2,1,1)==0&&q>1)q--;w.Box(x,y0+y,-q,x+wd,y0+y+1,0,i==1?S3:S);}}});}
   if(boxes>0)Do(5,()=>{var w=Of(t,0);int len=t.Long(0),n0=B(2);Roschan(w,len/2-n0/2,len/2-n0/2+n0,t.low+(int)(B(up+0.4)*ky),t.Y1-V(6,3,1,1),B(0.9),t.th);});if(minNo>0)Minar(2.6,9.6,b.Y1,3,15,minK);if(minNo>1)Minar(12.6,9.6,b.Y1,3,15,minK);Laube(15,1,20,11,3.8);Hof(-2,-4,21,14);
  }
  /// <summary>Stalls in a row before a wall with merlons, with awnings and roofs of laths in turn.</summary>
  void Market()
  {
   int n=Parts(5);double one=4,l=n*one;var m=Bx(0,4.6,l,9.6,0,"4.8",0,-1,"-");Lehm(m,0.6,"13");var words=new List<string>();for(int i=0;i<n;i++)words.Add("A2.8:0:3");Fr(m,0,". "+string.Join(" . ",words)+" .");Fr(m,2,". a0.9:1.2:2.9*4 .");Fr(m,1,". a0.9:1.2:2.9 .");Fr(m,3,". a0.9:1.2:2.9 .");Band(m,m.Y1-B(0.6),orn);Lot(0,l);
   for(int i=0;i<n;i++)
   {
    int ii=i,x0=X(i*one),x1=X((i+1)*one),zw=X(4.6),cr=V(6,3,1,1);if(i>0||true)Do(1,()=>{g.Box(x0-(ii==0?0:cr/2),0,X(1.4),x0-(ii==0?0:cr/2)+cr,B(3.3),zw,S);if(ii==n-1)g.Box(x1-cr,0,X(1.4),x1,B(3.3),zw,S);});
    if(awn){if(i%3==1)Laube(i*one+0.3,0.4,(i+1)*one-0.3,4.6,3.3);else Do(5,()=>{byte c1=ii%2==0?C:Ma(Heaps[(ii*3+seed)%Heaps.Length]);Marki(x0+cr,x1-cr,B(3.7),zw,zw-X(0.2),B(1),c1,C2);foreach(int px in new[]{x0+cr,x1-cr-V(3,2,1,1)})g.Box(px,0,X(0.2)+V(1,1,0,0),px+V(3,2,1,1),B(2.6),X(0.2)+V(4,3,1,1),W);});}
    Do(5,()=>{int a0=x0+cr+(Q<2?B(0.85):1),a1=x1-cr-V(2,1,1,1),z0=X(1.4),z1=z0+Max(1,B(0.9)),h=V(13,7,3,2);g.Box(a0,0,z0,a1,h,z1,W);if(Q<2){for(int x=a0;x<a1;x+=V(5,3,2,2))g.Box(x,1,z0-1,x+V(3,2,1,1),h-1,z0,W2);g.Box(a0-1,h,z0-V(2,1,0,0),a1+1,h+V(2,1,0,0),z1,W2);h+=V(2,1,0,0);}Ware(g,a0,a1,h,z0,z1,ii);});
    if(Q<3)Do(7,()=>{int c=(x0+x1)/2;if(ii%2==0){Krug(g,x0+B(0.8),X(3.4),0,V(18,9,4,2),D2);Krug(g,x0+B(1.7),X(3.7),0,V(14,7,3,2),S2);}else for(int k=0;k<3;k++){int bx=x0+B(0.7+k*0.9);g.Box(bx,0,X(3.3),bx+B(0.7),V(9,5,2,1),X(3.3)+B(0.7),Ma("DaubTan"));}_=c;});
   }
   if(minNo>0)Minar(l-3,7.1,m.Y1,3.4,15,minK);if(minNo>1)Minar(3,7.1,m.Y1,3.4,15,minK);if(ground>0)Garten(-1,-2,l+1,0,11,false);
  }
  void Merchant()
  {
   int n=Nst(5);var m=Bx(0,0,13,11,0,("4.6 "+(n>1?Many(n-1,3.6):"")).Trim(),0,-1,"SLKBB");Fr(m,0,".6 w1.3:1:2.9 . D2:0:3.2 . w1.3:1:2.9 .6",boxes>0?".5 m2.7:0.3:3.3 . a0.8:0.9:2.5 . m2.9:0.3:3.3 . a0.8:0.9:2.5 . m2.7:0.3:3.3 .5":". W1.1:0.7:2.8*2.2 .");Fr(m,1,". w1:1.2:2.7 . w1:1.2:2.7 .",boxes>0?". m2.4:0.3:3.3 . a0.8:0.9:2.5 . m2.4:0.3:3.3 .":". W1.1:0.7:2.8*2.2 .");Fr(m,2,". w1:1.2:2.7 . d1.2 .",". W1:0.8:2.6*3 .");Fr(m,3,"-",". W1:0.8:2.6*3 .");
   for(int i=0;i<m.N;i++)for(int k=1;k<4;k++)if(Q<3&&(Q<2||k==2))Belt(m,m.ys[i]+(m.ys[i+1]-m.ys[i])*k/4,V(2,1,1,1),0,W);Dach(m,1,0.3,0,-1,R,T,1);Zinnen(m,1,-1,T);Do(4,()=>{var w=Of(m,0);int c=m.Long(0)/2,hw=B(1.7),y0=Slab+B(3.4),y1=m.ys[1]-V(3,2,1,1);if(y1-y0>V(6,3,1,1))Feld(w,c-hw,y0,c+hw,y1,4);Feld(w,c-hw,Slab+B(0.4),c-B(1.1),y0,4);Feld(w,c+B(1.1),Slab+B(0.4),c+hw,y0,4);});Belt(m,m.ys[1],V(5,3,1,1),V(3,2,1,0),T);if(orn>0)for(int i=1;i<=m.N;i++)Band(m,m.ys[i]+V(2,1,0,0)-(i==m.N?V(16,8,3,2):0),orn,V(8,5,2,2));
   if(n>2){var p=Bx(6,4,12.4,10.4,m.Y1,"3.2",W,0,"W");Rund(p,". m2:0.3:2.7 . m2:0.3:2.7 .");Dach(p,2,0.3,0.6,-1,W2,W);}var l=Bx(13,1.6,19,11,0,("4.6 "+(n>2?Many(Max(1,n-3),3.6):"")).Trim(),0,-1,"SB");Fr(l,0,". A2.4:0:3 .",boxes>0?". m2.6:0.3:3.3 .":". W1.1:0.7:2.8 .");Fr(l,3,"-",". W1:0.8:2.6*3 .");Fr(l,2,"-",". W1:0.8:2.6 .");Dach(l,1,0.3,0,-1,R,T,1);Zinnen(l,1,-1,T);Laube(13.4,2,18.6,10.6,2.8,l.Y1);if(awn)Do(5,()=>Marki(X(13.6),X(18.4),B(3.9),X(1.6),B(1.6),B(0.8),C,C2));if(minNo>0)Minar(2.6,8.6,m.Y1,3,14,minK);Hof(-2,-4,21,13);
  }
  void Sanaa()
  {
   int n=Nst(6),st=Max(1,n/3);var m=Bx(0,0,10,9.4,0,(Many(st,3.6)+" "+(n-st>1?Many(n-st-1,3.2)+" ":"")+(n>st?"3.6":"")).Trim(),0,-1,"SKLBB");var rows=new List<string>();for(int i=0;i<n;i++)rows.Add(i==0?". n0.5:1.4:2.4 . D1.6:0:2.7 . n0.5:1.4:2.4 .":i<st?". n0.5:0.9:2.3*2 .":i==n-1?". f1.5:0.5:3 . f1.5:0.5:3 . f1.5:0.5:3 .":i%2==0?". f1.2:0.6:2.7 . f1.2:0.6:2.7 . f1.2:0.6:2.7 .":". f1.1:0.6:2.7 . n0.5:1:2.2 . n0.5:1:2.2 . f1.1:0.6:2.7 .");Fr(m,0,rows.ToArray());rows[0]="-";for(int s=1;s<4;s++)Fr(m,s,rows.ToArray());
   byte low=S2,wh=T;int ys=m.ys[Min(st,m.N)];Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int len=m.Long(s),ch=V(8,4,2,1),lg=V(16,8,4,2);for(int x=0;x<len;x++)for(int y=0;y<ys;y++)if(w.Get(x,y,0)!=0){bool joint=Q<2&&(y%ch==0||(x+(y/ch&1)*lg/2)%lg==0);w.Set(x,y,0,joint?(byte)0:Hash01((x+(y/ch&1)*lg/2)/lg,y/ch,s+40)<0.3?Like(low):low);if(joint)w.Set(x,y,1,low);}}});
   for(int i=st;i<=m.N;i++)if(orn>0)Band(m,m.ys[i]-V(6,3,1,1),orn,V(12,6,3,2));if(Q<3&&orn==1)for(int i=st;i<m.N;i++)Belt(m,(m.ys[i]+m.ys[i+1])/2+V(4,2,0,0),V(2,1,1,1),0,wh);Dach(m,1,0.3,0,-1,R,wh,0.8);Zinnen(m,0.8,-1,wh);if(n>3){var t=Bx(5.6,4.8,9.2,8.6,m.Y1,"2.8",0,-1,"W");Fr(t,0,". d1:0:2.1 .");Fr(t,1,". n0.5:1:2 .");Dach(t,1,0.3,0,-1,R,wh,0.4);Zinnen(t,0.4,-1,wh);}var b=Bx(10,2,15.4,9,0,"3.4",S2,7,"K");Fr(b,0,". d1.2:0:2.3 .");Dach(b,1,0.3,0,-1,R,S2,0.6);if(minNo>0)Minar(12.6,5.6,b.Y1,3.4,18,minK);Hof(-2,-4,17,11);
  }
  void Shibam()
  {
   int n=Nst(7),y=0;double k=0;byte mud=S,wh=T;var ms=new List<Mass>();for(int i=0;i<n;i++){double q=Q>2?Floor(k*4+0.01)/8:k;bool top=i>=n-Max(1,n/4);var m=Bx(q,q,11-q,11-q,y,i==0?"4":"3.3",top?wh:mud,top?0:-1,i==0?"S":i==1?"K":i%2==0?"LB":"BL");ms.Add(m);string f=i==0?". n0.5:1.6:2.4 . D1.6:0:2.7 . n0.5:1.6:2.4 .":i==1?". n0.5:1:2.2*2 .":top?". w1:0.6:2.5*1.9 .":". w0.9:0.7:2.3 w0.9:0.7:2.3 . w0.9:0.7:2.3 w0.9:0.7:2.3 .";Fr(m,0,f);for(int s=1;s<4;s++)Fr(m,s,i==0?". n0.5:1.6:2.4 . n0.5:1.6:2.4 .":f);if(beams>1)for(int s=0;s<4;s++)Balken(m,s,m.Y1-B(0.8));y=m.Y1;k+=0.13;}
   var t=ms[^1];Lehm(t,0.8);foreach(var m in ms)if(m!=t)Do(5,()=>{int h=V(4,2,1,1);if(Q<3)for(int s=0;s<4;s++){var w=Of(m,s);if(m.wall!=wh)w.Box(-V(1,1,0,0),m.Y1-h,-V(1,1,0,0),m.Long(s)+V(1,1,0,0),m.Y1-V(2,1,0,0),0,S3);}});if(orn>0)foreach(var m in ms)if(m!=ms[0])Band(m,m.low,orn,V(8,4,2,1));if(n>3){var r=Bx(2,5.6,6.4,9.4,t.Y1,"2.7",wh,0,"W");Fr(r,0,". d1:0:2.1 .");Lehm(r,0.4,"");}Sockel(ms[0],1,wh);if(minNo>0)Minar(8.4,8.4,t.Y1,2.6,12,minK);Hof(-2,-4,13,13);
  }
  void Riad()
  {
   int n=Nst(2);string st=("4.2 "+(n>1?Many(n-1,3.8):"")).Trim();string Xw(double b){double kw=kx<1?Max(0.75,kx):1+(kx-1)*0.35;return "x"+Word(Round(b*kx/kw,2));}var f=Bx(0,0,22,5.5,0,st,0,-1,"LSLB");var h=Bx(0,16.5,22,22,0,st,0,-1,"LKLB");var r=Bx(0,5.5,5.5,16.5,0,st,0,-1,"KLBB");var l=Bx(16.5,5.5,22,16.5,0,st,0,-1,"LDBB");Fr(f,0,". n0.6:1.8:2.8 . n0.6:1.8:2.8 . D2.2:0:3.3 . n0.6:1.8:2.8 . n0.6:1.8:2.8 .",". n0.8:1:2.5 . n0.8:1:2.5 . a1.2:0.6:2.8 . n0.8:1:2.5 . n0.8:1:2.5 .");foreach(var q in new[]{r,l})Fr(q,q==r?1:3,"-",". n0.8:1:2.5*3.4 .");Fr(h,2,"-",". n0.8:1:2.5*3.4 .");Fr(f,2,$"{Xw(5.7)} . A2.2:0:3.2 . A2.6:0:3.4 . A2.2:0:3.2 . {Xw(5.7)}",$"{Xw(5.7)} . a1.1:0.4:2.6 . a1.1:0.4:2.6 . a1.1:0.4:2.6 . {Xw(5.7)}");Fr(h,0,$"{Xw(5.7)} . A2.2:0:3.2 . A2.6:0:3.4 . A2.2:0:3.2 . {Xw(5.7)}",$"{Xw(5.7)} . a1.1:0.4:2.6 . a1.1:0.4:2.6 . a1.1:0.4:2.6 . {Xw(5.7)}");foreach(var q in new[]{r,l})Fr(q,q==r?3:1,". A2.2:0:3.2 . A2.6:0:3.4 . A2.2:0:3.2 .",". a1.1:0.4:2.6 . a1.1:0.4:2.6 . a1.1:0.4:2.6 .");
   foreach(var q in new[]{f,h,r,l}){Dach(q,1,0.3,0,-1,R,S,0.8);if(q==f||q==h)Zinnen(q,0.8);if(beams>0)Balken(q,q==f?0:q==h?2:q==r?1:3,q.Y1-B(0.9));}byte gr=D;int y1=f.Y1;Do(5,()=>{int e=B(1.1),ax=X(5.5),bx=X(16.5);for(int i=0;i<e;i++){int yy=y1-V(3,2,1,1)-i/2;for(int j=ax+i;j<bx-i;j++){g.Box(j,yy,ax+i,j+1,yy+V(3,2,1,1),ax+i+1,gr);g.Box(j,yy,bx-i-1,j+1,yy+V(3,2,1,1),bx-i,gr);}for(int j=ax+i;j<bx-i;j++){g.Box(ax+i,yy,j,ax+i+1,yy+V(3,2,1,1),j+1,gr);g.Box(bx-i-1,yy,j,bx-i,yy+V(3,2,1,1),j+1,gr);}}});
   Do(1,()=>{int ax=X(5.5),bx=X(16.5),st0=V(8,4,2,2);for(int x=ax;x<bx;x++)for(int z=ax;z<bz();z++)for(int y=0;y<Slab;y++)g.Set(x,y,z,orn==2?Mosaik(x-ax,z-ax):((x-ax)/st0+(z-ax)/st0&1)==0?P:P2);int bz()=>X(16.5);});if(orn==2)foreach(var(q,s)in new[]{(f,2),(h,0),(r,3),(l,1)})Do(5,()=>{var w=Of(q,s);int a0=s%2==0?X(5.5):0,b0=s%2==0?X(16.5):q.Long(s);Feld(w,a0,Slab,b0,Slab+B(1.2),2);Feld(w,a0,q.ys[1]-V(12,6,3,2),b0,q.ys[1]-V(2,1,0,0),2);});Do(7,()=>{int cx=X(11),cz=X(11);double br=Vd(24,12,6,3);int hh=V(8,4,2,1),y=Slab;Drum(g,cx,cz,y,y+hh,br,V(4,2,1,1),8,T);Drum(g,cx,cz,y,y+hh-V(2,1,1,0),br-V(4,2,1,1),0,8,Wa);Drum(g,cx,cz,y,y+V(18,9,4,2),V(4,2,1,1),0,0,T);Drum(g,cx,cz,y+V(16,8,3,2),y+V(19,10,4,3),V(9,5,2,1),0,0,T);if(Q<2)Drum(g,cx,cz,y+V(18,9,0,0),y+V(19,10,0,0),V(7,4,0,0),0,0,Wa);});
   if(boxes==0&&awn==false&&Q<9){}Laube(0.8,17.2,7,21.2,2.8,h.Y1);if(minNo>0)Minar(19.4,19.4,h.Y1,3,12,minK);if(orn==2)Do(4,()=>{var w=Of(f,0);int c=f.Long(0)/2,hw=B(1.7),up=Slab+B(4);Feld(w,c-hw,Slab,c+hw,Min(up,f.ys[1]-1),2);});Hof(-2,-4,24,24);
  }
  void Wind()
  {
   int n=Nst(1);string st=("4.6 "+(n>1?Many(n-1,3.6):"")).Trim();var f=Bx(0,0,18,5.4,0,st,0,-1,"LSLB");var h=Bx(0,13,18,18.4,0,st,0,-1,"LKLB");var r=Bx(0,5.4,5,13,0,st,0,-1,"KB");var l=Bx(13,5.4,18,13,0,st,0,-1,"DB");foreach(var(q,s)in new[]{(f,0),(r,1),(l,3),(h,2)}){Reihe(q,s,0.5,3,1.3,2.6,7,q==f?0:0,q==f?0.36:1);if(q==f)Reihe(q,s,0.5,3,1.3,2.6,7,0.64,1);Reihe(q,s,3.3,4,0.8,2.6,4,0,q==f?0.36:1,0);if(q==f)Reihe(q,s,3.3,4,0.8,2.6,4,0.64,1,0);for(int i=1;i<n;i++)Reihe(q,s,4.6+(i-1)*3.6+1,4.6+(i-1)*3.6+2.8,1,2.6,fill);}
   foreach(var(q,s)in new[]{(f,2),(h,0),(r,3),(l,1)})Reihe(q,s,0.25,3,1.5,2.5,2,s%2==0?5.2/18:0,s%2==0?12.8/18:1);foreach(var q in new[]{f,h,r,l}){Lehm(q,0.7,q==f?"0":q==h?"2":q==r?"1":"3");if(orn>0)Band(q,q.Y1-B(0.4),orn);}var p=Bx(7,-0.6,11,2,0,"5.4",0,-1,"-");Fr(p,0,". D1.9:0:3 .");Dach(p,1,0.3,0,-1,R,S,0.4);Zinnen(p,0.4);Do(4,()=>{var w=Of(p,0);int len=p.Long(0);Feld(w,V(6,3,1,1),Slab+B(3.5),len-V(6,3,1,1),p.Y1-V(6,3,1,1),orn==2?2:4);var bk=Of(f,0);int c=f.Long(0)/2,dw=B(1);g.Box(X(9)-dw,Slab,X(-0.6)+1,X(9)+dw,Slab+B(2.6),X(2)+p.th,0);});
   int nf=minNo>0?2:2;Fang(14.6,3,3.2,6.5,domeU%2==1?2:0);Fang(3,15.2,3.2,7.5,0);if(parts>2||parts==0&&kx>1.2)Fang(14.8,15.4,2.6,5.5,0);_=nf;Kuppel(3,3,f.Y1,1.7,domeU,D,0.3,0,true);Kuppel(9,15.8,h.Y1,2.1,domeU,D,0.4);Do(1,()=>{for(int x=X(5);x<X(13);x++)for(int z=X(5.4);z<X(13);z++)g.Box(x,0,z,x+1,Slab,z+1,(x/V(8,4,2,2)+z/V(8,4,2,2)&1)==0?P:P2);});Becken(7.4,7.6,10.6,10.8,Slab);if(minNo>0)Minar(15.4,15.4,h.Y1,3,16,minK);Laube(5,5.4,13,7.2,3.6);Hof(-2,-4,20,20);
  }
  /// <summary>Little pictures for painted walls.</summary>
  static readonly string[][]Bilder={new[]{"...#...",".#.#.#.","..###..","#######","..###..",".#.#.#.","...#..."},new[]{"...#...","...##..","...###.","...#...","#######",".#####.","......."},new[]{".#.#.#.",".#.#.#.",".#####.","#.####.","######.",".####..","..##..."},new[]{"..#.#..",".#.#.#.","#..#..#","...#...","...#...","...#...","..###.."},new[]{"#......","##.....","#.###..","######.","..#.#..","..#.#..","......."},new[]{".......",".##...#","####.##","#######","####.##",".##...#","......."}};
  void Bild(Mass m,int s,double at,double y,int no,byte c)=>Do(5,()=>{if(Q>2)return;var w=Of(m,s);var p=Bilder[no%Bilder.Length];int k=V(2,1,1,1),x0=X(at)-(s%2==0?m.x0:m.z0)+7*k/2,y0=m.low+B(y);for(int r=0;r<7;r++)for(int i=0;i<7;i++)if(p[r][i]=='#')for(int u=0;u<k;u++)for(int v=0;v<k;v++){int x=x0-i*k-u,yy=y0+(6-r)*k+v;if(w.Get(x,yy,0)==m.wall&&w.Get(x,yy,-1)==0)w.Set(x,yy,0,c);}});
  void Nubian()
  {
   int n=Parts(3);double one=4.4,l=n*one;byte wh=S,blue=T,yel=S2;for(int i=0;i<n;i++){var v=Bx(i*one,5,(i+1)*one,12,0,"3",0,-1,i==0?"L":i==1?"B":"K");v.loft="v";if(domeK>=0){Dach(v,1,0.3,0,-1,wh,wh,0.3);Kuppel((i+0.5)*one,8.5,v.Y1,1.9,domeK,i%2==0?D:D2,0.3);}else Dach(v,12,0.9,0.05,0.05,i%2==0?D:D2,wh);Fr(v,0,i==n/2?". d1.2:0:2.3 .":". a0.9:0.9:2.2 .");Fr(v,2,". n0.6:1:2 .");if(i==0)Fr(v,1,". a0.9:1:2.3 . a0.9:1:2.3 .");if(i==n-1)Fr(v,3,". a0.9:1:2.3 . a0.9:1:2.3 .");Do(4,()=>{var w=Of(v,0);int c=v.Long(0)/2;for(int k=0;k<3;k++){int r=V(3,2,1,1),y=v.Y1+B(0.5)+(k==1?B(0.4):0),x=c+(k-1)*B(1);if(Q<3)for(int a0=-r;a0<r;a0++)for(int b0=-r;b0<r;b0++)if(Sq(a0+0.5)+Sq(b0+0.5)<=r*r&&w.Get(x+a0,y+b0,0)!=0)w.Box(x+a0,y+b0,0,x+a0+1,y+b0+1,v.th,k==1?D2:(byte)0);}});Paint(v,i);}
   // the wall of the yard with its gate
   double gx=l/2;var gate=Bx(gx-2.2,0,gx+2.2,1.6,0,"4.4",0,-1,"-");Fr(gate,0,". D1.7:0:2.7 .");Fr(gate,2,". u1.7:0:2.7 .");Do(5,()=>{int c=(gate.x0+gate.x1)/2,hw=(gate.x1-gate.x0)/2,st=V(6,3,1,1);for(int k=0;k<4;k++){int q=hw*(4-k)/5;g.Box(c-q,gate.Y1+k*st,gate.z0,c+q,gate.Y1+(k+1)*st,gate.z1,k%2==0?wh:D2);}});Paint(gate,3);Bild(gate,0,gx-1.5,1.5,seed,D2);Bild(gate,0,gx+1.5,1.5,seed+1,D2);Do(1,()=>{int t=Wall0,h=B(2.6*ky),z0=X(0.4);foreach(var(xa,xb)in new[]{(0,gate.x0),(gate.x1,X(l))}){g.Box(xa,0,z0,xb,h,z0+t,wh);g.Box(xa,h,z0-V(1,1,0,0),xb,h+V(3,2,1,1),z0+t+V(1,1,0,0),blue);}foreach(int x in new[]{0,X(l)-t}){g.Box(x,0,z0,x+t,h,X(5),wh);g.Box(x,h,z0,x+t,h+V(3,2,1,1),X(5),blue);}});
   Do(4,()=>{int h=B(2.6*ky),z0=X(0.4);foreach(var(xa,xb)in new[]{(0,gate.x0),(gate.x1,X(l))}){var w=g.At(xa,0,z0);if(xb-xa<2)continue;if(orn>0)Band1(w,xb-xa,h-V(14,7,3,2),V(12,6,3,2),orn);for(int x=0;x<xb-xa;x++)for(int y=0;y<B(0.7);y++)if(w.Get(x,y,0)==wh)w.Set(x,y,0,blue);g.Box(xa+V(6,3,1,1),0,z0-B(0.6),xb-V(4,2,1,1),V(8,4,2,1),z0,yel);}var sd=Face(g,0,z0,X(l),X(5),1);int sl=X(5)-z0;if(orn>0)Band1(sd,sl,h-V(14,7,3,2),V(12,6,3,2),orn);for(int x=0;x<sl;x++)for(int y=0;y<B(0.7);y++)if(sd.Get(x,y,0)==wh)sd.Set(x,y,0,blue);});if(minNo>0)Minar(-1.6,9,0,2.6,12,minK);Lot(minNo>0?-3:-0.4,l);Hof(-2,-4,l+2,14);
   void Paint(Mass m,int i){Do(4,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int len=m.Long(s);for(int x=0;x<len;x++)for(int y=m.low;y<B(0.8);y++)if(w.Get(x,y,0)==wh)w.Set(x,y,0,blue);if(orn>0)Band1(w,len,m.Y1-V(14,7,4,2),V(12,6,3,2),orn);}});}
  }
  void Beehive()
  {
   int n=Parts(5);double one=4.6;int row=(n+1)/2;for(int i=0;i<n;i++){bool back=i>=row;int k=back?i-row:i;double x0=k*one+(back?(row-(n-row))*one/2:0),z0=back?one:0;var m=Bx(x0,z0,x0+one,z0+one,0,"2.8",0,-1,i==0?"L":i==1?"K":"B");int no=i;if(!back)Fr(m,0,k==0?". d1.2:0:2.2 .":". a0.7:0.9:2 .");if(k==0)Fr(m,1,". a0.6:1:1.9 .");if(k==(back?n-row:row)-1)Fr(m,3,". a0.6:1:1.9 .");if(back)Fr(m,2,". a0.6:1:1.9 .");Do(5,()=>{int cx=(m.x0+m.x1)/2,cz=(m.z0+m.z1)/2;double r=(m.x1-m.x0)/2.0-V(3,2,0,0);int y0=m.Y1;Haube(cx,cz,y0,r,domeK>=0?domeK:domeU,D,0,false);Auge(cx,cz,y0,0,r,domeK>=0?domeK:domeU);int h=(int)Round(r*1.75);if(domeK<0&&Q<3){int pegs=V(26,18,10,0);for(int j=0;j<pegs;j++){double u=(j+1)/(double)(pegs+2),an=j*2.4+no,q=r*Pow(1-u,0.78);int px=(int)Floor(cx+Sin(an)*q),pz=(int)Floor(cz-Cos(an)*q),pw=V(3,2,1,1);g.Box(px-pw/2,y0+(int)(u*h),pz-pw/2,px-pw/2+pw,y0+(int)(u*h)+V(2,1,1,1),pz-pw/2+pw,S2);}g.Box(cx-V(3,2,1,1),y0+h-V(6,3,1,1),cz-V(3,2,1,1),cx+V(3,2,1,1),y0+h+V(1,1,0,0),cz+V(3,2,1,1),0);}});if(orn>0)Band(m,m.Y1-V(14,7,3,2),orn);}
   // a low wall round a yard before them
   double l=row*one;if(minNo>0)Minar(l+2,4,0,2.6,12,minK);if(minNo>0)Lot(0,l+3.6);Do(1,()=>{int t=V(8,4,2,1),h=B(1.3),z0=X(-3.4);g.Box(0,0,z0,X(l)*4/10,h,z0+t,S);g.Box(X(l)*6/10,0,z0,X(l),h,z0+t,S);foreach(int x in new[]{0,X(l)-t})g.Box(x,0,z0,x+t,h,0,S);for(int x=0;x<X(l);x++)for(int z=z0;z<0;z++)for(int y=0;y<h;y++)if(g.Get(x,y,z)==S&&Hash01(x/V(4,2,1,1),y/V(4,2,1,1),z/3)<0.25)g.Set(x,y,z,S3);});Lot(0,l);Do(7,()=>{if(Q>2)return;int cx=X(l)-B(1.4),cz=X(-2);Haube(cx,cz,0,B(0.8),0,S,0,false);g.Box(cx-V(5,3,1,1),V(2,1,0,0),cz-B(0.8),cx+V(5,3,1,1),V(9,5,2,1),cz,0);});Hof(-1,-6,l+1,2*one+1);
  }
  /// <summary>Rows of vaulted cells, each row standing back so that the roof of the lower one is the way to its doors; solid stairs before the blind ends of the house.</summary>
  void Cells()
  {
   int n=Parts(6),lv=Nst(3),h1=Max(B(2.2),(int)Round(2.9*ky*U));double one=2.8,back=1.5,deep=5.2+(lv-1)*back,end=(h1+B(1.1))/(double)U/kx;int Rows0(bool right){int q=0;for(int j=1;j<lv;j++)if(j%2==1==right)q=j;return q;}int rr=Rows0(true),rl=Rows0(false);double x0=rr>0?-end:0,x1=n*one+(rl>0?end:0);Lot(minNo>0?x0-3.4:x0,x1);
   for(int j=0;j<lv;j++)
   {
    double z0=j*back;int y=j*h1;for(int i=0;i<n;i++){bool gone=j==lv-1&&lv>1&&Hash01(i,5,seed)<0.28&&i>0&&i<n-1;if(gone){Bogen0(i*one,(i+1)*one,z0,deep,y);continue;}var m=Bx(i*one,z0,(i+1)*one,deep,y,"2.9",0,-1,"-",V(6,3,1,1));m.ys[0]=y+(y==0?Slab:0);Fr(m,0,j==0?". d1.15:0:2.15 .":". d1:0:2.1 .");m.loft="v";if(j==lv-1)Dach(m,12,0.72,0.02,0.05,S,S);if(i%3!=2){var mc=m;int ii=i+j*7;Do(6,()=>{if(inside&&Q<2&&roomsK==0)Stellen(mc.x0+mc.th,mc.z0+mc.th,mc.x1-mc.th,mc.z1-mc.th,mc.ys[0],B(2.2),'S',ii);});}if(orn>0)Band(m,m.Y1-V(12,6,3,2),orn,V(8,4,2,1));if(Q<3)Do(5,()=>{var w=Of(m,0);int c=m.Long(0)/2,b=V(4,2,1,1),yy=m.ys[0]+B(2.05);if(yy+b<m.Y1+B(0.4))foreach(int x in new[]{c-B(0.75),c+B(0.75)-b})if(w.Get(x,yy,0)!=0)w.Box(x,yy,-V(6,3,1,1),x+b,yy+b,1,W);});}
    foreach(var(on,xa,xb)in new[]{(rr>j,x0,0.0),(rl>j,n*one,x1)})if(on){var m=Bx(xa,z0,xb,deep,y,"2.9",0,-1,"-",V(6,3,1,1));int xw=xa<0?m.x1:m.x0,zc=(m.z0+m.z1)/2,yf=y+(y==0?Slab:0),tw=V(6,3,1,1);if(Q<3)Do(4,()=>{int hw=B(0.5);for(int z=0;z<2*hw;z++)for(int yy=0;yy<B(2.1);yy++)if(Loch(2,2*hw,B(2.1),z,yy))g.Box(xw-tw,yf+yy,zc-hw+z,xw+tw,yf+yy+1,zc-hw+z+1,0);foreach(double q in new[]{-1.3,-0.6,0.6,1.3})ways.Add((xw+B(q)+shift,zc,yf));});if(orn>0)Band(m,m.Y1-V(12,6,3,2),orn,V(8,4,2,1));}
    if(j>0){int yy=y,jj=j;Do(5,()=>{int lip=V(4,2,1,0),t=V(4,2,1,1),za=X((jj-1)*back);if(lip>0)for(int x=X(jj<=rr?x0:0);x<X(jj<=rl?x1:n*one);x++)if(g.Get(x,yy-1,za)!=0&&g.Get(x,yy,za)==0)g.Box(x,yy,za,x+1,yy+lip,za+t,S3);});}
   }
   for(int j=1;j<lv;j++){int jj=j;bool right=j%2==1;Do(7,()=>{int rise=V(8,4,2,1),k=(h1+rise-1)/rise,y0=(jj-1)*h1,zw=X((jj-1)*back),wd=Max(1,B(1)),low=V(5,3,1,1),t=V(3,2,1,1),inner=right?0:X(n*one);for(int i=0;i<k+B(1.1)/rise+1;i++){int q=i*rise,y1=y0+Min(h1,(i+1)*rise),far=X(end);if(q>=far)break;int e=Min(q+rise,far),xa=jj==1?X(x0)+q:right?-e:inner+q,xb=jj==1?X(x0)+e:right?-q:inner+e;g.Box(xa,y0,zw-wd,xb,y1,zw,S);g.Box(xa,y1-V(2,1,1,1),zw-wd,xb,y1,zw,S2);if(Q<3)g.Box(xa,y0,zw-wd,xb,y1+low,zw-wd+t,S);if(y1==y0+h1)g.Box(xa,y1,zw,xb,y1+B(0.4),zw+V(4,2,1,1),0);}
    if(Q<2){int aw=B(1.1),ah=Min(B(1.5),h1-B(0.6)),xm=jj==1?X(x0)+X(end)-B(0.35)-aw:right?-X(end)+B(0.35):inner+X(end)-B(0.35)-aw;for(int x=0;x<aw;x++)for(int y=0;y<ah;y++)if(Loch(2,aw,ah,x,y))g.Box(xm+x,y0+y,zw-wd,xm+x+1,y0+y+1,zw-V(2,1,0,0),0);}});}
   if(minNo>0)Minar(x0-2,2.6,0,2.6,12,minK);Hof(x0-1,-3,x1+1,deep+2);
  }
  /// <summary>The vault of a cell that has no other one over it.</summary>
  void Bogen0(double xa,double xb,double z0,double z1,int y)=>Do(5,()=>{int a0=X(xa),b0=X(xb);double r=(b0-a0)/2.0;for(int x=a0;x<b0;x++){double u=(x+0.5-a0-r)/r;int h=Max(1,(int)Round(r*0.6*Sqrt(Max(0,1-u*u))));g.Box(x,y-1,X(z0),x+1,y+h,X(z1),S);}});
  /// <summary>A clay tower that grows narrower, with rows of beams and cones on top; hw, hd: its half sizes below in blocks of the plan.</summary>
  void Lehmturm(double x,double z,double hw,double hd,int y0,double high,int cones,int rows){int cx=X(x),cz=X(z),h=(int)Round(B(high)*ky);most=Max(most,y0+h+B(4));Do(1,()=>{int st=V(8,4,2,1);for(int i=0;i<h;i+=st){double k=1-0.3*i/h;int a0=Max(1,(int)Round(hw*kx*U*k)),b0=Max(1,(int)Round(hd*kx*U*k));Shell(g,cx-a0,cz-b0,cx+a0,cz+b0,y0+i,Min(y0+h,y0+i+st),Max(V(6,3,2,1),1),S);}int at=Max(1,(int)Round(hw*kx*U*0.7)),bt=Max(1,(int)Round(hd*kx*U*0.7));g.Box(cx-at,y0+h-V(4,2,1,1),cz-bt,cx+at,y0+h,cz+bt,S);});Do(5,()=>{int at=Max(1,(int)Round(hw*kx*U*0.7)),b=V(4,2,1,1),l=V(9,5,2,1);if(beams>0)for(int j=1;j<=rows;j++){int y=y0+h*j/(rows+1);double k=1-0.3*(y-y0)/h;int a0=Max(1,(int)Round(hw*kx*U*k)),b0=Max(1,(int)Round(hd*kx*U*k));for(int s=0;s<4;s++){var w=Face(g,cx-a0,cz-b0,cx+a0,cz+b0,s);int n=s%2==0?2*a0:2*b0,c=Max(1,n/V(14,7,4,3));for(int i=0;i<=c;i++){int xx=Sym(n,c,i,b,V(5,3,1,0));if(w.Get(xx,y,-1)==0)w.Box(xx,y,-l,xx+b,y+b,V(5,3,1,1),W);}}}double cr=at/(double)cones;for(int i=0;i<cones;i++){double px=cx-at+(2*i+1)*cr;int ch=(int)(B(1.8)*(i==cones/2?1.35:1));if(edge0==6)for(int j=0;j<ch;j++)Drum(g,px,cz,y0+h+j,y0+h+j+1,Max(0.75,Min(cr,hd*kx*U*0.7)*Pow(1-j/(double)ch,0.6)),0,0,S);}if(edge0!=6)for(int s=0;s<4;s++){int bt=Max(1,(int)Round(hd*kx*U*0.7));var w=Face(g,cx-at,cz-bt,cx+at,cz+bt,s);Krone(w,s%2==0?2*at:2*bt,y0+h,edge0,S,true);}});}
  void Clay()
  {
   int y0=ground>0?B(1):0;if(y0>0){Platte(0,0,26,20,y0,y0,S,S3,0);Stufen(13,0,0,7,y0,0,S3);}var m=Bx(1.4,4.6,24.6,18.6,y0,"7.4",0,-1,"-");Dach(m,1,0.3,0,-1,R,S,0.5);for(int s=0;s<4;s++){int ss=s;Do(5,()=>{var w=Of(m,ss);int n=m.Long(ss),k=Max(2,(int)Round(n/(2.6*U*kx))),pw=Max(1,B(0.8)),h=m.Y1+B(0.5)-m.low;for(int i=0;i<=k;i++){int x=Sym(n,k,i,pw,0);if(w.Get(x+pw/2,m.low+B(2),-V(3,2,1,1))!=0)continue;for(int y=0;y<h;y++){int d=(int)Ceiling(B(0.75)*(1-0.6*y/h));w.Box(x,m.low+y,-d,x+pw,m.low+y+1,0,S);}if(edge0==6){int ch=B(1.5);for(int y=0;y<ch;y++)Drum(w,x+pw/2.0,0,m.low+h+y,m.low+h+y+1,Max(0.75,pw*0.62*Pow(1-y/(double)ch,0.6)),0,0,S);}}});if(s!=0){Reihe(m,s,1.4,3.4,0.7,2.6,2);Reihe(m,s,4.4,5.6,0.5,2.6,2);}if(beams>0)Balken(m,s,m.Y1-B(1),1.3);if(beams>1)Balken(m,s,m.low+B(3.9*ky),1.3);}if(edge0!=6)Zinnen(m,0.5);
   Lehmturm(13,4,2.6,1.7,y0,13,3,4);Lehmturm(5,4.2,2.1,1.4,y0,10.6,3,3);Lehmturm(21,4.2,2.1,1.4,y0,10.6,3,3);foreach(double x in new[]{9.0,13,17}){double xx=x;Do(5,()=>{int cx=X(xx),z=0,hw=B(0.7),hh=B(2.6);while(z<X(8)&&g.Get(cx,y0+B(1),z)==0)z++;var w=g.At(cx,0,z);for(int a0=-hw;a0<hw;a0++)for(int y=0;y<hh;y++)if(Loch(2,2*hw,hh,a0+hw,y)){int dn=B(xx==13?1.2:0.7),di=X(4.6)+m.th+B(1.4)-z;if(doorsOpen&&Q<2){w.Box(a0,y0+y,0,a0+1,y0+y+1,di,0);if(y<Slab)w.Box(a0,y0+y,0,a0+1,y0+y+1,di,P);if(a0<0)w.Box(-hw,y0+y,dn+a0+hw,-hw+V(2,1,1,1),y0+y+1,dn+a0+hw+1,y<Slab?P:W2);else w.Box(hw-V(2,1,1,1),y0+y,dn+hw-1-a0,hw,y0+y+1,dn+hw-a0,y<Slab?P:W2);}else{w.Box(a0,y0+y,0,a0+1,y0+y+1,dn,0);w.Set(a0,y0+y,dn,W2);}}});}Pfeiler(m,3,0.9);Betsaal(m,2);if(minNo>0)Minar(23,16.6,m.Y1,3,10,minK);Lot(0,26);Hof(-2,-4,28,22);
  }
  void Ottoman()
  {
   var m=Bx(0,5,18,23,0,"9.6",0,-1,"-");Dach(m,1,0.3,0,-1,R,T,0.5);Zinnen(m,0.5);Fr(m,0,". D2.4:0:3.8 .");for(int s=0;s<4;s++){if(s>0)Reihe(m,s,1,3.4,1.2,3,fill);else{Reihe(m,0,1,3.4,1.2,3,fill,0,0.38);Reihe(m,0,1,3.4,1.2,3,fill,0.62,1);}Reihe(m,s,5.4,7.6,1.1,3,5);}Belt(m,m.low+(int)(B(4.6)*ky),V(4,2,1,1),V(2,1,1,0),T);if(orn>0)Band(m,m.Y1-B(1),orn);
   himmel=true;Kuppel(9,14,m.Y1,7.2,domeU,D,1.9,D2,true,S);offen=false;foreach(double x in new[]{1.9,16.1})foreach(double z in new[]{6.9,21.1})Kuppel(x,z,m.Y1,1.5,domeU,D,1.4,0,true,S);offen=true;Betsaal(m,2);Leuchter(X(9),X(14),m.Y1-B(1.2),X(3.6));if(Q<3)for(int s=0;s<4;s++){int ss=s;Do(5,()=>{int cx=X(9),cz=X(14),r=X(7.2);var w=g.At(cx,0,cz,ss);foreach(int e in new[]{-1,1}){int x=e*(int)(r*0.5),wd=V(10,5,2,1);for(int i=0;i<B(1.6);i++)w.Box(x-wd/2,m.Y1+i,-(int)(r*0.87)-B(1)+i*B(0.8)/B(1.6),x-wd/2+wd,m.Y1+i+1,-(int)(r*0.8),S);}});}
   // the porch with its row of small domes
   double hp=5*ky;int n=Parts(5);Do(5,()=>{int h=B(hp),th=B(0.6);Arkade(Face(g,X(-0.6),X(1),X(18.6),X(5),0),X(18.6)-X(-0.6),n,Slab,h-Slab,th,Max(1,B(0.6)),S,S2);foreach(int s in new[]{1,3})Arkade(Face(g,X(-0.6),X(1),X(18.6),X(5),s),X(5)-X(1),1,Slab,h-Slab,th,Max(1,B(0.6)),S,S2);g.Box(X(-0.6),0,X(1),X(18.6),Slab,X(5),P);g.Box(X(-0.6),h,X(1),X(18.6),h+V(5,3,1,1),X(5),T);});for(int i=0;i<n;i++)Kuppel(-0.6+(i+0.5)*19.2/n,3,B(hp)+V(5,3,1,1),Min(1.7,19.2/n*0.44),domeU,D,0.25);Stufen(9,1,0,5,Slab,0,P);
   double hm=30;if(minNo>0)Minar(19.6,7,0,2.4,hm,minK);if(minNo>1)Minar(-1.6,7,0,2.4,hm,minK);if(minNo>2){Minar(19.6,21,0,2.4,hm,minK);Minar(-1.6,21,0,2.4,hm,minK);}Lot(minNo>1?-3.2:-0.6,minNo>0?21.2:18.6);Hof(-4,-2,22,25);
  }
  void Persian()
  {
   double hp=15;var p=Bx(8,0,20,6.4,0,Word(hp),0,-1,"-");Dach(p,1,0.3,0,-1,R,T,0.5);Zinnen(p,0.5);int y1=(int)Round(B(12.4)*ky);Do(4,()=>Durch(X(14),p.z1,true,1.8,2.8,Slab,p.th+1));Iwan(p,0,X(9.8)-X(8),X(18.2)-X(8),y1,X(3.4),form==0?3:form,orn==2);if(orn>0)Do(4,()=>{var w=Of(p,0);int n=p.Long(0),e=X(1.5);if(orn==2){Feld(w,V(4,2,1,0),Slab,e,p.Y1-V(4,2,1,0),2);Feld(w,n-e,Slab,n-V(4,2,1,0),p.Y1-V(4,2,1,0),2);Feld(w,e,y1+V(8,4,1,1),n-e,p.Y1-V(4,2,1,0),2);for(int x=e;x<n-e;x++)for(int y=Slab;y<y1+V(8,4,1,1);y++)if(w.Get(x,y,0)==S)w.Set(x,y,0,D2);}else Band1(w,n,p.Y1-B(1.4),B(1),orn);});
   foreach(int sd in new[]{0,1}){var q=sd==0?Bx(0,1.6,8,6.4,0,"4.6 4",0,-1,"LB"):Bx(20,1.6,28,6.4,0,"4.6 4",0,-1,"OS");Dach(q,1,0.3,0,-1,R,T,0.6);Zinnen(q,0.6);Do(4,()=>{for(int i=0;i<2;i++){var w=Of(q,0);int n=q.Long(0),k=Max(1,(int)Round(n/(2.6*U*kx))),wn=B(1.8),y0=q.ys[i]+V(2,1,0,0),hh=Min(B(3.4),q.ys[i+1]-Slab-y0-V(4,2,1,1));for(int j=0;j<k;j++){int c=(2*j+1)*n/(2*k);Oeff(w,c-wn/2,c-wn/2+wn,y0,y0+hh,q.th,form==0?3:form,7,0,V(5,3,1,0));int dw=Max(1,B(0.9));if(Q<3)Oeff(w.At(0,0,V(5,3,1,0)),c-dw/2,c-dw/2+dw,y0+(i==0?0:B(0.6)),y0+Min(hh-V(8,4,1,1),B(2.2)),Max(1,q.th-V(5,3,1,0)),0,i==0?doorsOpen&&j==k/2?2:6:fill,j);if(i==0&&j==k/2)Way(w,c,y0);}}if(orn==2)for(int i=1;i<3;i++)Feld(Of(q,0),0,q.ys[i]-V(12,6,2,1),q.Long(0),q.ys[i]-V(2,1,0,0),2);});}
   var h=Bx(6,6.4,22,22,0,"9",0,-1,"-");Dach(h,1,0.3,0,-1,R,T,0.4);for(int s=1;s<4;s++){Reihe(h,s,1,4.6,1.8,3.4,7,0,1,form==0?3:form);Reihe(h,s,5.6,7.4,1,3.4,fill);}if(orn>0)Band(h,h.Y1-B(1),orn);int hd=B(3*ky);Auge(X(14),X(14.6),h.Y1,hd,X(6),domeK>=0?domeK:domeU);Betsaal(h,2);Leuchter(X(14),X(14.6),h.Y1-B(1.2),X(3));byte d1=D,d2=D2,t=T;Do(5,()=>{int cx=X(14),cz=X(14.6),y=h.Y1;double r=X(6);Drum(g,cx,cz,y,y+hd,r,V(8,4,2,1),0,S);Drum(g,cx,cz,y+hd-1,y+hd,r,0,0,S);if(orn==2){int far=(int)r+2;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>r||d<r-1.3)continue;int along=(int)(Atan2(x+0.5,-z-0.5)*r);for(int yy=V(8,4,1,1);yy<hd-V(4,2,1,0);yy++)g.Set(cx+x,y+yy,cz+z,Mosaik(along+4000,yy));}}for(int k=0;k<8;k++)if(Q<3){double an=k*PI/4;for(double a0=-B(0.4)-0.5;a0<B(0.4);a0+=0.5)for(int yy=hd/4;yy<hd*3/4;yy++)for(int q=0;q<V(3,2,1,1);q++){double rr=r-0.5-q;int px=(int)Floor(cx+Sin(an)*rr+Cos(an)*(a0+0.5)),pz=(int)Floor(cz-Cos(an)*rr+Sin(an)*(a0+0.5));g.Set(px,y+yy,pz,q==V(3,2,1,1)-1?G:(byte)0);}}Haube(cx,cz,y+hd,r*1.04,domeK>=0?domeK:domeU,d1,0,true,orn!=2||Q>2?null:(an,u)=>{double w0=an*8/(r>V(60,30,14,9)?16:12);double f=Abs(w0-Round(w0));return u<0.1?d2:u<0.13?t:Abs(f-0.5*Abs(Sin(u*9)))<0.05?t:f<0.12&&u<0.7?d2:(byte)0;});});
   if(minNo>0)Minar(9.2,1.6,p.Y1,1.9,11,minK);if(minNo>1)Minar(18.8,1.6,p.Y1,1.9,11,minK);if(minNo>2){Minar(7.2,20.6,h.Y1,1.9,9,minK);Minar(20.8,20.6,h.Y1,1.9,9,minK);}Lot(0,28);Hof(-2,-5,30,24);
  }
  void Maghreb()
  {
   int n=Parts(4);double one=5.4,l=n*one;Mass m=null;for(int i=0;i<n;i++){m=Bx(i*one,0,(i+1)*one,16,0,"5.2",0,-1,"-");m.loft="o";Dach(m,4,0.55,0.05,0,D,D2);Fr(m,0,i==n/2?". D2.4:0:3.8 .":". a1.1:1.2:3.2 . a1.1:1.2:3.2 .");Fr(m,2,". a1.1:1.2:3.2 . a1.1:1.2:3.2 .");if(i==0)Reihe(m,1,1.2,3.2,1.1,3,fill);if(i==n-1)Reihe(m,3,1.2,3.2,1.1,3,fill);if(orn==2){int k=i;Do(4,()=>{var w=Of(all[k],0);int c=all[k].Long(0)/2,hw=B(1.9);if(k==n/2)Feld(w,c-hw,Slab,c+hw,Slab+B(4.4),2);Feld(w,0,Slab,all[k].Long(0),Slab+B(0.8),2);});}}
   for(int i=0;i<n;i++){int no=i;var v=all[i];if(i>0)Do(6,()=>{if(Q>1||roomsK>2)return;int k=5,len=v.z1-v.z0-2*v.th;for(int j=0;j<k;j++)Durch(v.x0,v.z0+v.th+(2*j+1)*len/(2*k),false,Min(2.4,len/(double)U/k-0.6),3.9,Slab,v.th+1);});Betsaal(v,2,no==n/2,no==n/2);if(no==n/2)foreach(double z in new[]{5.0,11})Leuchter(X((no+0.5)*one),X(z),v.Y1-B(1.6),B(1));}
   // a wall before the gables with merlons
   Do(1,()=>{int t=Wall0,y1=B(7.4*ky);for(int x=0;x<X(l);x++)for(int y=m.Y1-V(2,1,1,1);y<y1;y++)g.Box(x,y,0,x+1,y+1,t,S);});Do(5,()=>{var w=Face(g,0,0,X(l),X(16),0);int y1=B(7.4*ky);Krone(w,X(l),y1,edge0,S);if(Q<3)w.Box(0,y1-V(8,4,2,1),-V(2,1,1,0),X(l),y1-V(5,3,1,1),1,T);if(orn>0&&Q<3)Band1(w,X(l),y1-B(1.2),V(10,5,2,1),orn);});
   var p=Bx((n/2+0.5)*one-2.6,-1.4,(n/2+0.5)*one+2.6,0.3,0,"6",0,-1,"-");Fr(p,0,". A2.8:0:4.2 .");Dach(p,1,0.3,0,-1,R,S,0.4);Zinnen(p,0.4);Do(4,()=>{int cx=(p.x0+p.x1)/2,dw=B(1.2);g.Box(cx-dw,Slab,p.z1-p.th-1,cx+dw,Slab+B(3.4),p.z1,0);if(doorsOpen&&Q<2&&g.Get(cx,Slab+B(1),Wall0-2)!=0)g.Box(cx-dw,Slab,0,cx+dw,Slab+B(2.8),Wall0+1,0);if(orn==2){var w=Of(p,0);Feld(w,V(6,3,1,0),Slab+B(2),p.Long(0)-V(6,3,1,0),p.Y1-V(6,3,1,1),2);}});double mz=13;if(minNo>0)Minar(-2.6,mz,0,5.2,24,minK);if(minNo>1)Minar(l+2.6,mz,0,5.2,24,minK);if(minNo>2){Minar(-2.6,2.6,0,4,16,minK);Minar(l+2.6,2.6,0,4,16,minK);}Lot(minNo>0?-5.2:0,minNo>1?l+5.2:l);Hof(-6,-5,l+2,18);
  }
  /// <summary>A cone with a ramp winding round it.</summary>
  void Schnecke(double x,double z,int y0,double r0,double r1,double high,double turns,bool left){int cx=X(x),cz=X(z),h=(int)Round(B(high)*ky);double a0=r0*kx*U,b0=Max(1,r1*kx*U);most=Max(most,y0+h+B(6));Do(1,()=>{int far=(int)a0+2,para=V(5,3,1,1),deep=(int)Ceiling(h/turns*1.25)+V(8,4,2,1);for(int xx=-far;xx<far;xx++)for(int zz=-far;zz<far;zz++){double d=Sqrt(Sq(xx+0.5)+Sq(zz+0.5));if(d>a0)continue;double an=Atan2(xx+0.5,-zz-0.5)/(2*PI);if(an<0)an+=1;if(left)an=1-an;double best=0,edge=99;for(int i=0;i<=(int)turns;i++){double u=(i+an)/turns;if(u>1)break;double r=a0-(a0-b0)*u;if(d<=r){best=u*h;edge=r-d;}}if(best<=0&&d<a0)best=1;int top=y0+Max(1,(int)Round(best));if(d<=b0){top=y0+h;edge=99;}bool rail0=Q<2&&edge<para;g.Box(cx+xx,Max(y0,top-deep),cz+zz,cx+xx+1,top+(rail0?V(8,4,0,0):0),cz+zz+1,S);g.Set(cx+xx,top-1,cz+zz,rail0?S:S3);if(edge<1.5)for(int yy=Max(y0,top-deep);yy<top;yy++){double q=Hash01((int)(an*90),yy/V(4,2,1,1),7);if(q<0.22)g.Set(cx+xx,yy,cz+zz,S2);}}});}
  void Spiral()
  {
   var b=Bx(0,0,15,15,0,"2.6",0,-1,"-");Dach(b,1,0.3,0,-1,R,T,0.05);for(int s=0;s<4;s++)Reihe(b,s,0.5,2,0.9,1.9,7);if(orn>0)Band(b,b.Y1-V(14,7,3,2),orn);int n=Nst(5);double hi=3.4*n;Schnecke(7.5,7.5,b.Y1,6.9,1.9,hi,n,true);int y1=b.Y1+(int)Round(B(hi)*ky);Do(5,()=>{int cx=X(7.5),cz=X(7.5),h=B(2.4);double r=Max(1,X(1.7));Drum(g,cx,cz,y1,y1+h,r,0,0,S);if(Q<3)for(int k=0;k<8;k++){double an=k*PI/4;for(int a0=-V(4,2,1,1);a0<V(4,2,1,1);a0++)for(int yy=V(4,2,1,1);yy<h-V(5,3,1,1);yy++){double rr=r-0.5;int px=(int)Floor(cx+Sin(an)*rr+Cos(an)*(a0+0.5)),pz=(int)Floor(cz-Cos(an)*rr+Sin(an)*(a0+0.5));g.Set(px,y1+yy,pz,k==0?W2:S2);}}Drum(g,cx,cz,y1+h,y1+h+V(4,2,1,1),r+V(2,1,0,0),0,0,T);});Kuppel(7.5,7.5,y1+B(2.4)+V(4,2,1,1),1.6,domeU,D);Do(5,()=>{int w0=B(1.6),k=B(6),y=b.Y1;for(int i=0;i<k;i++){int hh=y*(k-i)/k;if(hh>0)g.Box(X(7.5)-w0,0,-i-1,X(7.5)+w0,hh,-i,i%V(8,4,2,1)==0?S3:S);}});Hof(-2,-8,17,17);
  }
  void Single(){var b=Bx(0,0,8,8,0,"3.6",0,-1,"-");Fr(b,0,". D1.7:0:2.8 .");Lehm(b,0.5);if(orn>0)Band(b,b.Y1-V(14,7,3,2),orn);int n=Nst(0);double hi=n>0?4.0*n:24;for(int s=1;s<4;s++)Fr(b,s,". a0.9:0.9:2.6 .");Minar(4,4,b.Y1,5.4,hi,minK,Slab,PI/2);if(minNo>1){Minar(1.2,1.2,b.Y1,1.6,hi*0.3,minK);Minar(6.8,1.2,b.Y1,1.6,hi*0.3,minK);}if(minNo>2){Minar(1.2,6.8,b.Y1,1.6,hi*0.3,minK);Minar(6.8,6.8,b.Y1,1.6,hi*0.3,minK);}Hof(-2,-4,10,10);}
  void Caravan()
  {
   int n=Nst(1);string st=("4.8 "+(n>1?Many(n-1,3.8):"")).Trim();double l=30,d=5.6;var f=Bx(0,0,l,d,0,st,0,-1,"-");var h=Bx(0,l-d,l,l,0,st,0,-1,"-");var r=Bx(0,d,d,l-d,0,st,0,-1,"-");var q=Bx(l-d,d,l,l-d,0,st,0,-1,"-");foreach(var m in new[]{f,h,r,q})Dach(m,1,0.3,0,-1,R,S,0.7);foreach(var(m,s)in new[]{(f,0),(h,2),(r,1),(q,3)}){int ss=s;var mm=m;int y1=m.Y1+B(0.7);Do(5,()=>Krone(Of(mm,ss),mm.Long(ss),y1,edge0,S));Reihe(m,s,3,3.8,0.5,3,2);}
   foreach(var(m,s)in new[]{(f,2),(h,0),(r,3),(q,1)})for(int i=0;i<n;i++){double y=i==0?0.25:4.8+(i-1)*3.8+0.9;Reihe(m,s,y,y+(i==0?3.6:2.1),2.4,3.3,2,s%2==0?d/l:0,s%2==0?1-d/l:1);}double hc=n>1?4.8+(n-1)*3.8:4.8;foreach(var(x,z)in new[]{(0.0,0.0),(l,0),(0,l),(l,l)})Rund0(x,z,2.6,hc+1.4);foreach(double u in new[]{0.5}){Rund0(0,l*u,1.9,hc+0.6);Rund0(l,l*u,1.9,hc+0.6);Rund0(l*u,l,1.9,hc+0.6);}
   // the rooms of the guards beside the gate and the ways round the corners stay free
   Do(5,()=>{if(Q>1||roomsK>2)return;int c=X(l/2),t=Wall0;foreach(int s in new[]{-1,1}){int xp=s<0?X(l/2-4.4):X(l/2+4.4)-t;g.Box(xp,Slab,f.z0+t,xp+t,Slab+B(2.8),f.z1-t,0);foreach(double e in new[]{0.8,1.6,2.3})ways.Add((c+s*B(e)+shift,X(2.6)+B(0.5),Slab));foreach(double z in new[]{d,l-d})foreach(double e in new[]{-1.1,0,1.1})ways.Add((X(s<0?d/2:l-d/2)+shift,X(z)+B(e),Slab));}});
   foreach(var(m,s)in new[]{(f,2),(h,0),(r,3),(q,1)})Zellen(m,s,2.4,3.3,s%2==0?d/l:0,s%2==0?1-d/l:1,"SBLSMB",s%2==0,m==f);
   // ways round the corners on every storey, winding stairs in the front wing
   Do(6,()=>{if(Q>1||roomsK>2)return;int hw=B(0.7),t=Wall0;foreach(int s in new[]{-1,1}){int c=X(l/2),q0=B(1.35),q1=q0;bool fest=false;for(;q1<B(5);q1++){bool f0=g.Get(c+s*q1,Slab+B(1),X(2.6)+B(0.5))!=0;if(fest&&!f0)break;fest|=f0;}if(fest&&q1<B(5))g.Box(Min(c+s*q0,c+s*q1),Slab,X(2.6),Max(c+s*q0,c+s*q1)+1,Slab+B(2.1),X(2.6)+B(1),0);}for(int i=0;i<f.N;i++){foreach(int s in new[]{-1,1})foreach(double z in new[]{d,l-d}){int x=i==0?X(s<0?d/2:l-d/2):s<0?X(d)-B(1.25):X(l-d)+B(1.25);g.Box(x-hw,f.ys[i],X(z)-t,x+hw,f.ys[i]+B(2.3),X(z)+t,0);g.Box(x-hw,f.ys[i]-Slab,X(z)-t,x+hw,f.ys[i],X(z)+t,Fl);if(i>0)foreach(double e in new[]{-1.1,0,1.1})ways.Add((x+shift,X(z)+B(e),f.ys[i]));}if(i>0){int y=f.ys[i];void Gang(double xa,double za,double xb,double zb,int ex,int ez){int a0=X(xa)-ex,b0=X(za)-ez,a1=X(xb)+ex,b1=X(zb)+ez;g.Box(a0,y,b0,a1,y+B(2.2),b1,0);for(int x=a0;x<a1;x++)for(int z=b0;z<b1;z++)if(g.Get(x,y-1,z)==0)g.Box(x,y-Slab,z,x+1,y,z+1,Fl);}int e=B(1);double c=l/2;Gang(1.2,c-3,2.9,c+3,0,e);Gang(l-2.9,c-3,l-1.2,c+3,0,e);Gang(c-3,l-2.9,c+3,l-1.2,e,0);Gang(c-4.4,3.2,c+4.4,4.9,e,0);}}for(int i=0;i+1<f.N;i++){bool re=i%2==0;int xa=re?X(0)+t:X(l-d)+B(0.7),xb=re?X(d)-B(0.7):X(l)-t;var up=new List<(int,int,int,int)>();if(Wendel(xa,X(0)+t,xb,X(d)-t,f.ys[i],f.ys[i+1],up)==null)Aufgang(re?xa:X(l-d)+t,X(0)+t,re?X(d)-t:xb,X(d)-t,f.ys[i],f.ys[i+1],up,null,-1,2);}for(int i=1;i<f.N;i++)foreach(var(m,s)in new[]{(f,2),(h,0),(r,3),(q,1)})Stuben(m,s,i,s%2==0?d/l:0,s%2==0?1-d/l:1,m==f?X(4.4)+B(0.3):X(3)+B(1.3),"BLBS");if(inside)foreach(int s in new[]{-1,1})foreach(int e in new[]{-1,1})Stellen(s<0?X(0)+t:X(l-d)+B(0.4),e<0?X(0)+t:X(l-d)+t,s<0?X(d)-B(0.4):X(l)-t,e<0?X(d)-t:X(l)-t,Slab,f.ys[1]-2*Slab,e<0?'S':'M',90+s*3+e);});
   var p=Bx(l/2-4.4,-1.8,l/2+4.4,d+0.4,0,Word(hc+4),0,-1,"-");Dach(p,1,0.3,0,-1,R,T,0.6);Zinnen(p,0.6);int yi=(int)Round(B(hc+2)*ky);Iwan(p,0,X(l/2-2.7)-p.x0,X(l/2+2.7)-p.x0,yi,X(2.2),form==0?3:form,orn==2);Do(4,()=>{int c=(p.x0+p.x1)/2,dw=B(1.4);g.Box(c-dw,Slab,p.z0+X(2.2)-1,c+dw,Slab+B(3),p.z1,0);var w=Of(p,2);Oeff(w,p.Long(2)/2-B(1.6),p.Long(2)/2+B(1.6),Slab,Slab+B(4),p.th,form,2,2);if(orn>0){var v=Of(p,0);int e=X(l/2-2.7)-p.x0-V(8,4,1,1),len=p.Long(0);Feld(v,V(5,3,0,0),Slab,e,p.Y1-V(5,3,1,1),orn==2?2:4);Feld(v,len-e,Slab,len-V(5,3,0,0),p.Y1-V(5,3,1,1),orn==2?2:4);Feld(v,e,yi+V(10,5,1,1),len-e,p.Y1-V(5,3,1,1),orn==2?2:4);}});
   foreach(var(m,s)in new[]{(h,0),(r,3),(q,1)}){var i0=s==0?Bx(l/2-3,l-d-0.6,l/2+3,l-0.6,0,Word(hc+2),0,-1,"-"):s==3?Bx(0.6,l/2-3,d+0.6,l/2+3,0,Word(hc+2),0,-1,"-"):Bx(l-d-0.6,l/2-3,l-0.6,l/2+3,0,Word(hc+2),0,-1,"-");Dach(i0,1,0.3,0,-1,R,T,0.4);int len=X(6),a0=X(1.1);Iwan(i0,s,a0,len-a0,(int)Round(B(hc+1)*ky),X(2.6),form==0?3:form,orn==2);}Kuppel(l/2,2.6,p.Y1,2.2,domeU,D,0.4);Do(1,()=>{int e=X(d);for(int x=e;x<X(l)-e;x++)for(int z=e;z<X(l)-e;z++)g.Box(x,0,z,x+1,Slab,z+1,(x/V(16,8,4,2)+z/V(16,8,4,2))%5==0?P2:P);});if(minNo>0)Minar(2.6,2.6,f.Y1,2.6,13,minK);Lot(-2.6,l+2.6);Hof(-4,-6,l+4,l+4);
  }
  /// <summary>A round corner tower.</summary>
  void Rund0(double x,double z,double r,double high){int cx=X(x),cz=X(z),h=(int)Round(B(high)*ky);Do(1,()=>{double rr=r*kx*U;Drum(g,cx,cz,0,h,rr,0,0,S);});Do(5,()=>{double rr=r*kx*U;if(Q<3)Drum(g,cx,cz,h-V(8,4,2,1),h-V(5,3,1,1),rr+V(1,1,0,0),V(4,2,1,1),0,T);int c=Max(6,(int)Round(2*PI*rr/V(15,8,4,3)));if(edge0==0){return;}for(int i=0;i<c;i++){double an=i*2*PI/c,q=rr-V(3,2,1,0.5>0?1:0);int px=(int)Round(cx+Sin(an)*q),pz=(int)Round(cz-Cos(an)*q),w0=V(3,2,1,1);if(g.Get(px,h-1,pz)!=0)g.Box(px-w0,h,pz-w0,px+Max(1,w0-(Q>1?1:0)),h+V(9,5,2,1),pz+Max(1,w0-(Q>1?1:0)),S);}});}
  void Bazaar()
  {
   int n=Parts(5);double one=5,l=n*one,d=11;int big=n/2;Mass c=null;for(int i=0;i<n;i++){bool mid=i==big;var m=Bx(i*one,mid?-0.8:0,(i+1)*one,mid?d+0.8:d,0,mid?"7":"5.4",0,-1,"-");if(mid)c=m;Dach(m,1,0.3,0,-1,R,T,0.4);if(edge0>0)Zinnen(m,0.4);Fr(m,0,mid?". A3.2:0:5.2 .":". A3.2:0:3.6 .");Fr(m,2,mid?". A3.2:0:5.2 .":". A3.2:0:3.6 .");if(i==0)Fr(m,1,". A3.4:0:4.2 .");if(i==n-1)Fr(m,3,". A3.4:0:4.2 .");if(orn>0)Band(m,m.Y1-V(14,7,3,2),orn);if(mid)Kuppel((i+0.5)*one,d/2,m.Y1,2.4,domeU,D,1.6,D2);else Kuppel((i+0.5)*one,d/2,m.Y1,2.1,domeU,D,0.3,0,Q>2);if(Q<3&&!mid){double xx=(i+0.5)*one;int yy=m.Y1+B(0.3);Do(5,()=>{int cx=X(xx),cz=X(d/2),y=Hoch(cx+V(4,2,1,1),cz);Drum(g,cx,cz,y-V(3,2,1,1),y+V(8,4,1,1),V(8,4,1,1),0,8,S);if(Q<2)for(int s=0;s<4;s++){var w=g.At(cx,0,cz,s);w.Box(-V(3,2,0,0),y+V(1,1,0,0),-V(8,4,1,1),V(3,2,0,0),y+V(6,3,0,0),-V(6,3,0,0),G);}});}
    if(mid)continue;int ii=i;Do(5,()=>{int cx=X((ii+0.5)*one),hw=B(1.5);byte c1=ii%2==0?C:Ma(Heaps[(ii*3+seed)%Heaps.Length]);if(awn){Marki(cx-B(1.9),cx+B(1.9),B(4.1*ky),0,B(1.9),B(0.9),c1,C2);if(Q<3)foreach(int e in new[]{cx-B(1.9),cx+B(1.9)-V(2,1,1,1)})g.Box(e,0,-B(1.9)+1,e+V(2,1,1,1),B(4.1*ky)-B(0.9),-B(1.9)+V(3,2,2,2),W);}int h=V(13,7,3,2),z0=V(8,4,2,1);g.Box(cx-hw,Slab,z0,cx+hw,Slab+h,z0+B(0.8),W);if(Q<2)for(int x=cx-hw;x<cx+hw;x+=V(6,4,2,2))g.Box(x,Slab,z0-1,x+V(4,2,1,1),Slab+h-1,z0,W2);Ware(g,cx-hw,cx+hw,Slab+h,z0,z0+B(0.8),ii);});}
   for(int i=0;i<n;i++){int ii=i;var m=all[i];Do(6,()=>
   {
    if(Q>1||roomsK>2)return;int y=m.ys[0],cx=(m.x0+m.x1)/2,cz=X(d/2);if(ii>0)Durch(X(ii*one),cz,false,3,4.2,y,m.th+1);foreach(int s in new[]{0,2})Way(Of(m,s),m.Long(s)/2,y);if(!inside)return;
    if(m==c){double r=Max(V(14,7,3,2),X(1));Drum(g,cx,cz,y,y+V(9,5,2,1),r,V(5,3,1,1),8,T);Drum(g,cx,cz,y,y+V(6,3,1,1),r-V(4,2,1,1),0,8,Wa);Drum(g,cx,cz,y,y+V(20,10,3,2),V(4,2,1,1),0,0,T);Drum(g,cx,cz,y+V(18,9,3,2),y+V(21,11,4,3),V(8,4,1,1),0,0,T);}
    else foreach(var(z0,z1)in new[]{(m.z0+m.th+B(1.2),cz-B(1.7)),(cz+B(1.7),m.z1-m.th)})foreach(int s in new[]{1,3}){var w=Face(g,m.x0+m.th,z0,m.x1-m.th,z1,s);int len=z1-z0,k=Max(1,len/B(1.9));for(int j=0;j<k;j++){int x=(2*j+1)*len/(2*k);string id=new[]{"shelf","jars","sacks","trunk"}[(int)(Hash01(ii*3+j,s+z0,seed)*4)];if(!Stell(w,x,y,id,B(2.4)))Stell(w,x,y,"jars",B(2.4));}}
   });}
   if(minNo>0)Minar(one/2,d-2,all[0].Y1,2.6,14,minK);Hof(-2,-4,l+2,d+2);_=c;
  }
  void Bath()
  {
   int n=Parts(3);double l=Max(16,n*4.6+2);var m=Bx(0,3,l,17,0,"4.6",0,-1,"-");Lehm(m,0.4);for(int s=1;s<4;s++)Reihe(m,s,0.6,2.8,1.2,3,7);if(orn>0)Band(m,m.Y1-V(14,7,3,2),orn);var p=Bx(l/2-3,0,l/2+3,3.4,0,"6.2",0,-1,"-");Dach(p,1,0.3,0,-1,R,T,0.4);Zinnen(p,0.4,edge0==0?3:edge0,T);Iwan(p,0,X(1.3),X(6)-X(1.3),(int)Round(B(4.8)*ky),X(1.6),form==0?3:form,orn==2);Do(4,()=>{int c=X(l/2),dw=B(0.9);g.Box(c-dw,Slab,p.z1-p.th-1,c+dw,Slab+B(2.4),p.z1,0);g.Box(c-dw,Slab,X(3),c+dw,Slab+B(2.4),X(3)+m.th,0);});
   Reihe(m,0,0.6,2.8,1.2,3,7,0,0.3);Reihe(m,0,0.6,2.8,1.2,3,7,0.7,1);void Stern0(double x,double z,double r,double dr){int cx=X(x),cz=X(z),y=m.Y1;Do(5,()=>{double rr=Max(1,r*kx*U);int hd=B(dr);if(hd>0){Drum(g,cx,cz,y,y+hd,rr,V(6,3,1,1),8,S);Drum(g,cx,cz,y+hd-1,y+hd,rr,0,8,S);if(Q<3)Drum(g,cx,cz,y+hd-V(3,2,1,1),y+hd,rr+V(2,1,0,0),V(8,4,1,1),8,T);}Haube(cx,cz,y+hd,rr*0.98,domeK>=0?domeK:domeU,D,0,false,(an,u)=>{if(u>0.92)return D;double ribs=rr>V(60,30,14,9)?16:rr>V(24,12,6,5)?12:8,rows=Max(2,Round(rr/V(12,6,4,3))),v=u*rows;int k=(int)v;double cnt=Max(3,Round(ribs*(1-0.75*u))),a0=an/ribs*cnt+(k&1)*0.5,f=Abs(a0-Round(a0))*2*PI*rr*Sqrt(Max(0.02,1-u*u))/cnt,w0=Abs(v-k-0.5)*rr/rows;return f*f+w0*w0<Sq(Vd(3,1.6,0.8,0.6))?G:(byte)0;});if(Q<3){int top=Hoch(cx,cz);Drum(g,cx,cz,top-V(2,1,1,1),top+V(5,3,1,1),V(5,3,1,1),0,8,T);}});Auge(cx,cz,y,B(dr),Max(1,r*kx*U),domeK>=0?domeK:domeU);}
   Baden(m,l,n);Stern0(l*0.32,9.4,4.2,0.8);Stern0(l*0.74,7.4,2.7,0.6);Stern0(l*0.74,13,2.4,0.5);for(int i=0;i<n;i++)Stern0(1.6+(i+0.5)*(l*0.6-1.6)/n,15,Min(1.4,l*0.6/n*0.42),0.2);foreach(var(x,z)in new[]{(l-1.4,15.4),(l-3,15.4)})Schorn(x,z,0.8,0.8,2.6,S);if(minNo>0)Minar(1.8,5,m.Y1,2.4,12,minK);Hof(-2,-4,l+2,19);
  }
  /// <summary>The rooms of a bath under their domes: a hot one with a warm stone and bowls at the walls, one with a pool, a cool one with benches, cells for one guest each.</summary>
  void Baden(Mass m,double l,int n)=>Do(6,()=>
  {
   if(Q>1||roomsK>2)return;int y=m.ys[0],y1=m.Y1-Slab,t=V(6,3,1,1),x0=m.x0+m.th,x1=m.x1-m.th,z0=m.z0+m.th,z1=m.z1-m.th,xw=X(l*0.58),za=X(13.55),zb=X(10.25),xc=X(l*0.6);Zwischen(xw,z0,xw+t,z1,y,y1,S);Zwischen(x0,za,xw,za+t,y,y1,S);Zwischen(xw+t,zb,x1,zb+t,y,y1,S);Durch(xw+t/2,X(4.7),false,1.3,2.5,y,t);Durch(X(l*0.74),zb+t/2,true,1.3,2.5,y,t);double one=(l*0.6-1.6)/n;for(int i=0;i<n;i++){int xm=X(1.6+(i+0.5)*one);if(i>0)Zwischen(X(1.6+i*one)-t/2,za+t,X(1.6+i*one)-t/2+t,z1,y,y1,S);if(xm<xw-B(0.7))Durch(xm,za+t/2,true,1,2.2,y,t);}
   for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++)if(g.Get(x,y,z)==0&&g.Get(x,y-1,z)==Fl)g.Set(x,y-1,z,((x+z)/V(8,4,1,1)+(x-z+4096)/V(8,4,1,1)&1)==0?P:T);if(!inside)return;
   void Becken0(int cx,int cz,double r,int h,int sides){double q=Max(V(12,6,3,2),r*kx*U);Drum(g,cx,cz,y,y+h,q,V(6,3,1,1),sides,T);Drum(g,cx,cz,y,y+h-V(3,2,1,1),q-V(5,3,1,1),0,sides,Wa);}
   int ax=X(l*0.32),az=X(9.4),sr=Max(B(0.8),X(1.8));Drum(g,ax,az,y,y+V(4,2,1,1),sr+V(5,3,1,1),0,8,T);Drum(g,ax,az,y+V(4,2,1,1),y+V(9,5,2,1),sr,0,8,D);Drum(g,ax,az,y+V(8,4,1,1),y+V(9,5,2,1),sr-V(5,3,1,1),0,8,T);Becken0(X(l*0.74),X(7.4),1.8,V(8,4,1,1),8);Becken0(X(l*0.74),X(13.1),1.4,V(12,6,2,1),0);
   foreach(var(rx0,rz0,rx1,rz1,bowls)in new[]{(x0,z0,xw,za,true),(xw+t,z0,x1,zb,false),(xw+t,zb+t,x1,z1,true)})for(int s=0;s<4;s++){var w=Face(g,rx0,rz0,rx1,rz1,s);int len=s%2==0?rx1-rx0:rz1-rz0,bh=V(7,4,1,1),bd=B(0.55),k=Max(1,(int)Round(len/(2.6*U)));for(int x=0;x<len;x++){bool free=true;foreach(int d in new[]{-B(0.9),0,B(0.9)})if(x+d>=0&&x+d<len&&w.Get(x+d,y+B(1.5),-1)==0)free=false;if(free&&w.Get(x,y,bd-1)==0&&w.Get(x,y,0)==0)w.Box(x,y,0,x+1,y+bh,bd,x%V(24,12,6,3)<V(2,1,0,0)?P:T);}for(int i=0;i<k;i++){int x=(2*i+1)*len/(2*k);if(w.Get(x,y+B(1.5),-1)==0||w.Get(x,y,0)!=T)continue;if(bowls){w.Box(x-V(7,4,1,1),y,0,x+V(7,4,1,1),y+bh,bd,0);Schale(w,x,y);}else{w.Box(x-B(0.6),y+bh,V(2,1,0,0),x+B(0.6),y+bh+V(2,1,1,1),bd,i%2==0?C:C2);w.Box(x-B(0.6),y+bh+V(2,1,1,1),0,x+B(0.6),y+bh+V(8,4,1,1),V(3,2,1,1),i%2==0?C2:C);}}}
   for(int i=0;i<n;i++){int xm=X(1.6+(i+0.5)*one);if(xm>xw-B(0.7))continue;var w=Face(g,X(1.6+i*one),za+t,X(1.6+(i+1)*one),z1,2);Schale(w,w.Get(0,0,0)==0?X(one)/2:X(one)/2,y);}
  });
  void Pigeon()
  {
   int cx=X(6),cz=X(6),h1=(int)Round(B(3.2*Nst(3))*ky),h2=h1+(int)Round(B(4.6)*ky);double r1=X(5.4),r2=X(3.1);most=h2+B(12);Lot(0,12);byte wh=T;Do(1,()=>{int far=(int)(r1*1.12)+1;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5)),an=Atan2(x+0.5,-z-0.5)/(2*PI)*8,f=Abs(an-Round(an))*2;double r=r1*(0.94+0.12*Sqrt(Max(0,1-f*f)));if(d>r||d<r-V(9,5,2,1))continue;g.Box(cx+x,0,cz+z,cx+x+1,h1,cz+z+1,S);}for(int i=0;i<V(4,2,1,1);i++)Drum(g,cx,cz,h1-1-i,h1-i,r1,0,0,S3);Drum(g,cx,cz,h1,h2,r2,V(8,4,2,1),0,S);Drum(g,cx,cz,h2-V(4,2,1,1),h2,r2,0,0,S);});
   Do(5,()=>{void Ring(double r,int y0,int y1,byte c,int o,bool zig){int far=(int)(r*1.2)+3;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){if(g.Get(cx+x,y0,cz+z)==0)continue;bool edge=false;foreach(var(a0,b0)in new[]{(1,0),(-1,0),(0,1),(0,-1)})edge|=g.Get(cx+x+a0,y0,cz+z+b0)==0&&Sq(x+0.5+a0)+Sq(z+0.5+b0)>Sq(x+0.5)+Sq(z+0.5);if(!edge)continue;double an=Atan2(x+0.5,-z-0.5)*r/V(8,4,2,2);double tri=Abs(an-Floor(an)-0.5)*2;for(int y=y0;y<y1;y++)if(!zig||y==y0||y==y1-1||(y-y0)/(double)(y1-y0)<tri)g.Set(cx+x,y,cz+z,c);}}int b=V(18,9,4,2);Ring(r1,h1-2*b,h1-b,wh,0,orn>0);Ring(r1,h1-V(5,3,1,1),h1,wh,0,false);Ring(r2,h2-b,h2-V(2,1,0,0),wh,0,orn>0);if(Q<3)Ring(r1,h1/3,h1/3+V(4,2,1,1),wh,0,false);
    // little holes for the birds
    if(Q<3)for(int k=0;k<24;k++)for(int j=0;j<3;j++){double an=(k+0.5)*2*PI/24;int y=h1-2*b-V(14,7,3,2)-j*V(14,7,3,2);for(double q=r1*1.1;q>r1*0.8;q-=0.5){int px=(int)Floor(cx+Sin(an)*q),pz=(int)Floor(cz-Cos(an)*q);if(g.Get(px,y,pz)==0)continue;g.Box(px-V(1,1,0,0),y,pz-V(1,1,0,0),px+V(2,1,1,1),y+V(4,2,1,1),pz+V(2,1,1,1),Q<2?(byte)0:W2);break;}}
    // turrets full of holes on both rims
    void Pfeffer(int px,int pz,int y,double r,int h){Drum(g,px,pz,y-1,y+h,r,0,0,S);if(Q<3){for(int yy=V(4,2,1,1);yy<h-V(3,2,1,1);yy++)for(int a0=0;a0<24;a0++){double an=a0*PI/12,q=r-0.5;if(yy%V(4,3,2,2)<V(2,1,1,1)&&a0%3==0)g.Set((int)Floor(px+Sin(an)*q),y+yy,(int)Floor(pz-Cos(an)*q),Q<2?(byte)0:W2);}Drum(g,px,pz,y+h-V(3,2,1,1),y+h-V(1,1,0,0),r+V(1,1,0,0),0,0,wh);}Haube(px,pz,y+h,r,domeK>=0?domeK:domeU,D,0,false);}
    for(int k=0;k<8;k++){double an=(k+0.5)*PI/4;Pfeffer(cx+(int)Round(Sin(an)*r1*0.84),cz-(int)Round(Cos(an)*r1*0.84),h1,Max(1,B(0.62)),B(1.7));}Pfeffer(cx,cz,h2,Max(1,B(1.1)),B(2.2));for(int k=0;k<4;k++){double an=(k+0.5)*PI/2;Pfeffer(cx+(int)Round(Sin(an)*r2*0.74),cz-(int)Round(Cos(an)*r2*0.74),h2,Max(1,B(0.5)),B(1.3));}
    var w=g.At(cx,0,cz);int dd=(int)(r1*1.1);while(dd>0&&w.Get(0,B(1),-dd)==0)dd--;int dw=Max(1,B(0.6));g.Box(cx-dw-V(4,2,1,1),0,cz-dd-V(3,2,1,1),cx+dw+V(4,2,1,1),B(2.4),cz-dd+V(2,1,1,1),wh);Tuer1(w.At(0,0,-dd-V(3,2,1,1)),-dw,dw,0,B(2.2),B(0.8),1);});Do(6,()=>
   {
    if(Q>1||roomsK>2)return;Drum(g,cx,cz,0,Slab,r1-V(8,4,2,1),0,0,Fl);int far=(int)(r1*1.1)+1,p=V(8,4,2,2),b=V(4,2,1,1);if(inside)for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5)),an=Atan2(x+0.5,-z-0.5)*r1;if(d<r1*0.75)continue;foreach(var(ya,yb)in new[]{(Slab+B(0.4),h1-B(0.5)),(h1+B(0.4),h2-B(0.5))})for(int y=ya;y<yb;y++){if(g.Get(cx+x,y,cz+z)==0)continue;double q=Max(0.1,d);int ix=cx+(int)Floor((x+0.5)*(d-V(4,2,1,1))/q),iz=cz+(int)Floor((z+0.5)*(d-V(4,2,1,1))/q);if(g.Get(ix,y,iz)!=0)continue;int row=(y-ya)/p,u=(int)Floor(an+4096+(row&1)*p/2)%p,v=(y-ya)%p;if(v==0)continue;if(u<b&&v>V(2,1,0,0)&&v<V(7,4,2,2))g.Set(cx+x,y,cz+z,0);}}
    if(inside)for(int y=Slab+B(1.6);y<h1-B(1);y+=B(2.1))for(int k=0;k<24;k++){double an=(k+0.5)*PI/12;for(double q=r1*1.05;q>r1*0.6;q-=0.5){int px=(int)Floor(cx+Sin(an)*q),pz=(int)Floor(cz-Cos(an)*q);if(g.Get(px,y,pz)!=0)continue;if(q>r1*0.74){double q1=q-V(5,3,1,1);for(double e=q;e>q1;e-=0.5)g.Box((int)Floor(cx+Sin(an)*e),y,(int)Floor(cz-Cos(an)*e),(int)Floor(cx+Sin(an)*e)+V(2,1,1,1),y+V(2,1,1,1),(int)Floor(cz-Cos(an)*e)+V(2,1,1,1),W);}break;}}
    Turmstieg(cx,cz,Slab,(h1,Min(r2-V(9,5,2,1),B(1.5)),r2,0));
   });Hof(-2,-4,14,14);
  }
  void Tomb()
  {
   int y0=ground>0?B(0.6):0;if(y0>0){Platte(-0.6,-0.6,17.6,17.6,y0,y0,P,P2,0);Stufen(8.5,-0.6,0,5,y0,0,P);}int cx=X(8.5),cz=X(8.5),h=(int)Round(B(8.4)*ky);double r=X(7.6);most=y0+h+B(24);Lot(-0.6,17.6);Do(1,()=>{Drum(g,cx,cz,y0,y0+h,r,V(12,6,3,1),8,S);Drum(g,cx,cz,y0+h-V(4,2,1,1),y0+h,r,0,8,S);});
   Do(4,()=>{for(int k=0;k<8;k++)if(k%2==0){var w=g.At(cx,0,cz,k/2).At(0,0,-(int)r);int n=(int)(r*0.8),e=V(5,3,1,1),hh=h-V(16,8,3,2),dp=V(20,10,4,2),fh=form==0?3:form;for(int x=-n/2-e;x<n/2+e;x++)for(int y=0;y<h;y++)w.Box(x,y0+y,0,x+1,y0+y+1,dp+V(4,2,1,1),S);for(int x=0;x<2*(n/2);x++)for(int y=0;y<hh;y++)if(Loch(fh,2*(n/2),hh,x,y)){w.Box(x-n/2,y0+y,0,x-n/2+1,y0+y+1,dp,0);if(orn==2&&y>V(16,8,3,2))w.Set(x-n/2,y0+y,dp,Mosaik(x+640,y));}if(orn>0)for(int x=-n/2-e;x<n/2+e;x++)for(int y=hh;y<h;y++)if(w.Get(x,y0+y,0)==S&&(y>=hh+V(3,2,1,1)))w.Set(x,y0+y,0,orn==2?Mosaik(x+640,y):T);if(k==0)Tuer1(w.At(0,0,dp),-B(1),B(1),y0,y0+B(2.7),V(4,2,1,1),2);else Oeff(w.At(0,0,dp),-B(0.8),B(0.8),y0+B(1),y0+B(3.4),V(4,2,1,1),fh,fill,k);}else{double an=k*PI/4;for(double a0=-(int)(r*0.26);a0<(int)(r*0.26);a0+=0.5)for(int y=V(12,6,2,1);y<h*0.8;y++)if(Loch(form==0?3:form,2*(int)(r*0.26),(int)(h*0.8)-V(12,6,2,1),(int)Floor(a0)+(int)(r*0.26),y-V(12,6,2,1)))for(int q=0;q<V(6,3,1,1);q++){double rr=r-0.5-q;int px=(int)Floor(cx+Sin(an)*rr+Cos(an)*(a0+0.5)),pz=(int)Floor(cz-Cos(an)*rr+Sin(an)*(a0+0.5));if(g.Get(px,y0+y,pz)!=0)g.Set(px,y0+y,pz,q==V(6,3,1,1)-1?orn==2?Mosaik((int)Floor(a0)+640,y):S2:(byte)0);}}});
   Do(5,()=>{int y1=y0+h;if(Q<3)Drum(g,cx,cz,y1-V(5,3,1,1),y1,r+V(2,1,1,0),V(8,4,2,1),8,T);for(int s=0;s<4;s++){var w=g.At(cx,0,cz,s).At(-(int)(r*0.41),0,-(int)r);Krone(w,2*(int)(r*0.41),y1,edge0,S,true);}double rd=r*0.66;int hd=(int)Round(B(3.4)*ky);Drum(g,cx,cz,y1,y1+hd,rd,V(8,4,2,1),0,S);Drum(g,cx,cz,y1+hd-1,y1+hd,rd,0,0,S);int far=(int)rd+2;if(orn==2)for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>rd||d<rd-1.3)continue;int along=(int)(Atan2(x+0.5,-z-0.5)*rd);for(int yy=V(10,5,1,1);yy<hd-V(6,3,1,0);yy++)g.Set(cx+x,y1+yy,cz+z,Mosaik(along+4000,yy));}if(Q<3)Drum(g,cx,cz,y1+hd-V(4,2,1,1),y1+hd,rd+V(3,2,1,1),V(10,5,2,1),0,T);Haube(cx,cz,y1+hd,rd*1.08,domeK>=0?domeK:domeU,D,D2,true);});Auge(cx,cz,y0+h,(int)Round(B(3.4)*ky),r*0.66,domeK>=0?domeK:domeU);Leuchter(cx,cz,y0+h-B(1.2),X(2));Do(6,()=>{if(Q>1||roomsK>2)return;int far=(int)r,y=y0+Slab;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++)for(int yy=y0;yy<y;yy++)if(g.Get(cx+x,yy,cz+z)==0&&Off(x+0.5,z+0.5,8)<r-V(11,6,2,1))g.Set(cx+x,yy,cz+z,(Max(Abs(x),Abs(z))/V(8,4,2,1)&1)==0?P:P2);if(!inside)return;int a0=B(0.75),b0=B(1.35),st=V(4,2,1,1);for(int x=-a0-B(0.8);x<a0+B(0.8);x++)for(int z=-b0-B(0.8);z<b0+B(0.8);z++)g.Set(cx+x,y,cz+z,Muster(x+a0+B(0.8),z+b0+B(0.8),2*a0+2*B(0.8),2*b0+2*B(0.8)));for(int i=0;i<3;i++)g.Box(cx-a0+i*st,y+1+i*V(5,3,1,1),cz-b0+i*st,cx+a0-i*st,y+1+(i+1)*V(5,3,1,1),cz+b0-i*st,i==1?D:T);g.Box(cx-V(3,2,1,1),y+1+3*V(5,3,1,1),cz-b0+3*st,cx+V(3,2,1,1),y+1+3*V(5,3,1,1)+V(5,3,1,1),cz+b0-3*st,T);foreach(int e in new[]{-1,1})foreach(int f in new[]{-1,1}){int px=cx+e*(a0+B(0.5)),pz=cz+f*(b0+B(0.5));g.Box(px,y+1,pz,px+V(2,1,1,1),y+B(1.3),pz+V(2,1,1,1),M);g.Box(px-V(1,0,0,0),y+B(1.3),pz-V(1,0,0,0),px+V(3,1,1,1),y+B(1.3)+V(4,2,1,1),pz+V(3,1,1,1),Lt);}});
   foreach(var(x,z)in new[]{(1.2,1.2),(15.8,1.2),(1.2,15.8),(15.8,15.8)})if(minNo>2||minNo==2&&z<2||minNo==1&&x<2&&z<2)Minar(x,z,y0,2.2,17,minK);Hof(-4,-5,21,20);
  }
  void Cistern()
  {
   int cx=X(8),cz=X(9),h=(int)Round(B(2)*ky);double r=X(6.4);most=B(20);Lot(0.4,15.6);Do(1,()=>{Drum(g,cx,cz,0,h,r,V(9,5,2,1),0,S);});Do(5,()=>{double high=domeK>=0?0:0.62;if(domeK>=0)Haube(cx,cz,h,r*0.99,domeK,D,0,false);else{int hh=(int)(r*high),st=V(10,5,2,1);for(int y=0;y<hh;y++){double q=r*0.98*Sqrt(1-Sq(y/st*st/(double)hh)),q1=r*0.98*Sqrt(Max(0,1-Sq((y/st*st+st)/(double)hh)));Drum(g,cx,cz,h+y,h+y+1,q,Max(V(5,3,2,1),q-q1+V(5,3,2,1)),0,y%st==st-1&&Q<3?S3:D);}}int top=h+(int)(r*0.62);Drum(g,cx,cz,Hoch(cx,cz)-1,Hoch(cx,cz)+B(0.7),Max(1,B(0.8)),0,8,S);_=top;});int nf=Parts(4);for(int i=0;i<nf;i++){double an=(i+0.5)*2*PI/nf+(nf%2==1?0.3:0);double x=8+Sin(an)*6.9,z=9-Cos(an)*6.9;if(z<4.4&&Abs(x-8)<3.6)continue;Fang(x,z,2.2,9,0,0);}
   // the way down to the water
   var p=Bx(5.4,-0.6,10.6,3.4,0,"5.6",0,-1,"-");Dach(p,1,0.3,0,-1,R,S,0.4);Zinnen(p,0.4);Iwan(p,0,X(1),X(5.2)-X(1),(int)Round(B(4.6)*ky),X(2.4),form==0?3:form,orn==2);if(orn>0&&orn!=2)Band(p,p.Y1-V(14,7,3,2),orn);Do(6,()=>{if(Q>1||roomsK>2)return;double ri=r-V(8,4,2,1);int far=(int)ri+1,rm=V(5,3,1,1);double rw=Min(ri-B(1.3),cz-p.z1-rm-B(0.85));for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>=ri+1)continue;bool rand=d>=rw&&d<rw+rm;for(int y=0;y<(rand?Slab+V(6,3,1,1):d<rw?Slab+V(3,2,0,0):Slab);y++)if(g.Get(cx+x,y,cz+z)==0)g.Set(cx+x,y,cz+z,rand?T:d<rw?Wa:P);}g.Box(cx-B(0.6),Slab,p.z0+X(2.4)-2,cx+B(0.6),Slab+B(2.2),cz-(int)rw-rm-2,0);for(int k=0;k<6;k++){double an=(k+0.5)*PI/3;int px=cx+(int)Round(Sin(an)*rw*0.5),pz=cz-(int)Round(Cos(an)*rw*0.5),y=Slab+V(3,2,0,0);while(y<most&&g.Get(px,y,pz)==0)y++;Drum(g,px,pz,0,y,Vd(6,3,1,1),0,8,S);Drum(g,px,pz,y-V(6,3,1,1),y,Vd(9,5,1,1),0,8,T);}});if(minNo>0)Minar(2,1.6,0,2.4,13,minK);Hof(-2,-4,18,18);
  }
  void Well()
  {
   int cx=X(3),cz=X(2.6),h=B(0.95);Lot(-0.6,6.6);most=B(6);Do(1,()=>{double r=X(1.35);Drum(g,cx,cz,0,h,r,V(7,4,2,1),0,S);Drum(g,cx,cz,h-V(4,2,1,1),h,r+V(2,1,0,0),V(10,5,2,1),0,T);Drum(g,cx,cz,0,Max(1,h/3),r-V(6,3,1,1),0,0,Wa);for(int k=0;k<40;k++){double an=k*PI/20;for(int y=0;y<h-V(4,2,1,1);y++)if(Hash01(k/2,y/V(4,2,1,1),seed)<0.35)for(double q=r+1;q>r-2;q-=0.5){int px=(int)Floor(cx+Sin(an)*q),pz=(int)Floor(cz-Cos(an)*q);if(g.Get(px,y,pz)!=S)continue;g.Set(px,y,pz,S2);break;}}});Do(5,()=>{int hx=X(1.75),hh=B(2.7),pw=V(5,3,1,1);foreach(int s in new[]{-1,1}){int x=cx+s*hx;g.Box(x-pw/2,0,cz-pw/2,x-pw/2+pw,hh,cz-pw/2+pw,W);if(Q<3)for(int k=0;k<B(0.8);k++)foreach(int f in new[]{-1,1})g.Box(x-pw/2,k,cz+f*(B(0.8)-k)-1,x-pw/2+pw,k+V(3,2,1,1),cz+f*(B(0.8)-k)+1,W);}g.Box(cx-hx-V(5,3,1,1),hh,cz-pw/2,cx+hx+V(5,3,1,1),hh+pw,cz-pw/2+pw,W);double wr=Vd(7,3.6,1.6,0.8);int wy=hh-(int)wr-V(2,1,0,0);for(int a0=(int)-wr-1;a0<=wr;a0++)for(int b0=(int)-wr-1;b0<=wr;b0++){double d=Sqrt(Sq(a0+0.5)+Sq(b0+0.5));if(d<=wr&&(d>wr-V(2,1,2,1)||Q<2&&(Abs(a0+0.5)<1||Abs(b0+0.5)<1)))g.Box(cx+a0,wy+b0,cz-V(1,1,0,0),cx+a0+1,wy+b0+1,cz+1,W2);}g.Box(cx,wy,cz,cx+1,hh+1,cz+1,W2);int rx=cx+(int)wr-(Q>1?1:1);int by=h-V(6,3,1,1);g.Box(rx,by+V(8,4,2,1),cz,rx+1,wy+1,cz+1,Ma("DaubTan"));Drum(g,rx+(Q<2?0:0.5),cz+(Q<2?0:0.5),by,by+V(8,4,2,1),Vd(3.6,2,0.6,0.5),0,0,W2);if(Q<2)Drum(g,rx,cz,by+V(5,3,0,0),by+V(6,4,0,0),Vd(4.4,2.8,0,0),1.4,0,M);});
   Do(5,()=>{int x0=X(-0.4),z0=X(-0.4),l=X(2.6),d=X(1),hh=V(9,5,2,1),t=V(3,2,1,1);g.Box(x0,0,z0,x0+l,hh,z0+d,S2);if(l>2*t&&d>2*t){g.Box(x0+t,V(3,2,1,0),z0+t,x0+l-t,hh,z0+d-t,0);g.Box(x0+t,V(3,2,1,0),z0+t,x0+l-t,Max(V(3,2,1,0)+1,hh-V(2,1,0,0)),z0+d-t,Wa);}});Laube(-0.6,0,6.6,5.4,4.2);if(parts>1||things)Kruege(5.6,0.2);if(awn&&Q<3)Do(5,()=>{int y=B(4.2*ky)+V(2,1,1,1);for(int x=X(0.6);x<X(4.2);x++)for(int z=X(-0.3);z<X(5.7);z++){int zz=Clamp(z,X(0),X(5.4)-1);bool drop=z!=zz;byte c=((x-X(0.6))/V(8,4,2,1)&1)==0?C:C2;if(!drop)g.Set(x,y,z,c);else if(z==X(-0.3)||z==X(5.7)-1)g.Box(x,y-V(7,4,1,1),z<0?-1:X(5.4),x+1,y+1,z<0?0:X(5.4)+1,c);}});Hof(-3,-3,9,8);
  }
  void Gate()
  {
   double hg=9,ht=11,ah=kx<0.8?5.6:6;int lv=kx<0.9?3:4;foreach(double x in new[]{0.0,13}){Mass last=null;int y=0;for(int i=0;i<lv;i++){double q=i*0.48/(lv-1);last=Bx(x+q,q,x+6-q,7-q,y,Word(i<2?ah/2+0.1875/ky:(ht-ah-0.375/ky)/(lv-2)),0,-1,"S");last.wand=i==1?x<1?3:1:i==2?x<1?1:3:-1;y=last.Y1;}Dach(last,1,0.3,0,-1,R,S,0.8);Zinnen(last,0.8);Reihe(last,0,0.4,1.9,0.6,1.6,2);Reihe(last,x<1?1:3,0.4,1.9,0.6,1.6,2);if(beams>0)for(int s=0;s<4;s++)Balken(last,s,last.Y1-B(0.4));}Do(5,()=>{if(Q>1||!doorsOpen)return;int z0=X(3.5)-B(0.55),z1=X(3.5)+B(0.55),hh=B(2.2),e=V(3,2,1,1);foreach(var(xa,xb)in new[]{(X(6)-Wall0-1,X(8)),(X(11),X(13)+Wall0+1)}){g.Box(xa,Slab,z0,xb,Slab+hh,z1,0);for(int x=xa;x<xb;x++)for(int z=z0;z<z1;z++)for(int y=0;y<Slab;y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,P);}foreach(double q in new[]{5.4,13.6})ways.Add((X(q)+shift,X(3.5),Slab));int yk=(int)Round(B(ah)*ky)+e*2,yo=X(0.96/(lv-1));g.Box(X(6)+Wall0,yk-Slab,X(0.8)+Wall0,X(13)-Wall0,yk,X(6.2)-Wall0,Fl);foreach(var(xa,xb,xt,xm)in new[]{(X(6)-yo,X(6),X(6)-yo-Wall0-1,X(6)+Wall0+1),(X(13),X(13)+yo,X(13)+yo+Wall0+1,X(13)-Wall0-1)}){g.Box(xa,yk-Slab,z0-e,xb,yk+hh+e,z1+e,S);g.Box(Min(xt,xm),yk,z0,Max(xt,xm),yk+hh,z1,0);foreach(int x in new[]{xt,xm})for(int d=0;d<2;d++)ways.Add((x+(x>(xa+xb)/2?1:-1)*B(0.4+d*0.7)+shift,X(3.5),yk));}if(inside&&roomsK==0)Do(6,()=>Stellen(X(6)+Wall0,X(0.8)+Wall0,X(13)-Wall0,X(6.2)-Wall0,yk,(int)Round(B(hg)*ky)-Slab-yk,'X',7));});var m=Bx(6,0.8,13,6.2,0,Word(hg),0,-1,"-");Dach(m,1,0.3,0,-1,R,S,0.8);Zinnen(m,0.8);int f=form==0?5:form;Do(4,()=>{foreach(int s in new[]{0,2}){var w=Of(m,s);int n=m.Long(s),wn=X(4.2),hh=(int)Round(B(ah)*ky),a0=(n-wn)/2;if(orn>0)Feld(w,V(6,3,1,1),0,n-V(6,3,1,1),m.Y1-V(10,5,2,1),orn==2?2:4);int r0=rim;if(rim==0)rim=1;Oeff(w,a0,a0+wn,0,hh,m.z1-m.z0,f,2,1);rim=r0;}int wn2=X(4.2),hh2=(int)Round(B(ah)*ky),c=(m.x0+m.x1)/2;for(int x=c-wn2/2-V(6,3,1,1);x<c-wn2/2+wn2+V(6,3,1,1);x++)for(int z=m.z0;z<m.z1;z++)for(int y=0;y<hh2+V(6,3,1,1);y++)if(g.Get(x,y,z)==0&&!Loch(f,wn2,hh2,x-c+wn2/2,y))g.Set(x,y,z,S);int zd=m.z0+V(24,12,5,3),t=V(3,2,1,1),hw=wn2/2;if(doorsOpen&&Q<3)foreach(int s in new[]{0,1})for(int d=0;d<hw-1;d++)for(int y=0;y<hh2;y++)if(Loch(f,wn2,hh2,d,y)){int x=s==0?c-wn2/2+(f==5?wn2/12:0):c-wn2/2+wn2-t-(f==5?wn2/12:0);if(g.Get(x,y,zd+d)==0&&zd+d<m.z1)g.Box(x,y,zd+d,x+t,y+1,zd+d+1,Fuell(6,d,y,wn2,hh2,false,0));}if(!doorsOpen||Q>2)for(int x=0;x<wn2;x++)for(int y=0;y<hh2;y++)if(Loch(f,wn2,hh2,x,y))g.Box(c-wn2/2+x,y,zd,c-wn2/2+x+1,y+1,zd+t,Fuell(6,x,y,wn2,hh2,false,0));});
   double lw=4.0*Parts(2);foreach(int sd in new[]{0,1}){double xa=sd==0?-lw:19,xb=sd==0?0:19+lw;var w0=Bx(xa,1.6,xb,5,0,"6.4",0,-1,"-");Dach(w0,1,0.3,0,-1,R,S,0.05);Do(5,()=>{foreach(int s in new[]{0,2}){var w=Of(w0,s);int n=w0.Long(s),y1=w0.Y1+B(0.9),t=V(6,3,1,1);w.Box(0,w0.Y1,0,n,y1,t,S);Krone(w,n,y1,edge0,S);}});Reihe(w0,0,3.4,4.8,0.4,2.6,2,0,1,0);if(beams>0)Balken(w0,0,w0.Y1-B(0.9));}if(minNo>0)Minar(3,3.5,(int)Round(B(ht)*ky),2.8,12,minK);if(minNo>1)Minar(16,3.5,(int)Round(B(ht)*ky),2.8,12,minK);Hof(-lw-1,-4,20+lw,9);
  }
  /// <summary>A long tent of dark cloth on rows of poles, open to the front.</summary>
  void Tents()
  {
   int n=Parts(3);double l=12;Lot(-1.4,l+1.4+(n-1)*6.6);most=B(8);Do(5,()=>
   {
    int x0=0,x1=X(l),z0=0,z1=X(6.6),k=3;double hi=B(3.2*ky),lo=B(2.1*ky),back=B(1.1*ky);int[]px=new int[k];for(int i=0;i<k;i++)px[i]=x0+Edge(x1-x0,k+1,i+1);int t=V(2,1,1,1);int Ht(int x,int z){double v=(z+0.5-z0)/(z1-z0),best=1e9;foreach(int p in px)best=Min(best,Abs(x-p));double sag=Min(1,best/(double)((x1-x0)/(2.0*(k+1)))),end=Min(1,Min(x-x0,x1-1-x)/(double)B(2));double ridge=hi-sag*B(0.5),e=v<0.45?lo+(ridge-lo)*Pow(v/0.45,0.8):ridge-(ridge-back)*Pow((v-0.45)/0.55,0.85);return Max(1,(int)Round(e*(0.55+0.45*Pow(end,0.6))));}
    for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){int h=Ht(x,z),low=h-t;foreach(var(a0,b0)in new[]{(1,0),(-1,0),(0,1),(0,-1)})if(x+a0>=x0&&x+a0<x1&&z+b0>=z0&&z+b0<z1)low=Min(low,Ht(x+a0,z+b0)-1);int st=(z-z0)*9/(z1-z0);g.Box(x,Max(0,low),z,x+1,h,z+1,st==2||st==6?C2:st==4&&Q<3?D:C);if(x<x0+t||x>=x1-t||z>=z1-t)for(int y=0;y<h;y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,y>B(0.7)&&y<B(1)?C2:Like(C));}
    int pw=V(3,2,1,1);foreach(int p in px){int zr=z0+(z1-z0)*45/100;g.Box(p-pw/2,0,zr,p-pw/2+pw,Ht(p,zr),zr+pw,W);g.Box(p-pw/2,0,z0,p-pw/2+pw,Ht(p,z0),z0+pw,W);for(int q=0;q<Ht(p,z0);q++){int zz=z0-1-q*8/10,y=Ht(p,z0)-1-q;if(y<0)break;g.Set(p,y,zz,Ma("DaubTan"));if(Q<2)g.Set(p,y,zz-1,Ma("DaubTan"));}}foreach(int s in new[]{0,1})for(int j=0;j<3;j++){int zz=z0+(z1-z0)*(j*2+1)/6,xx=s==0?x0:x1-1,h=Ht(xx,zz);for(int q=0;q<h;q++)g.Set(xx+(s==0?-1-q:1+q),h-1-q,zz,Ma("DaubTan"));}
    if(Q<3){for(int x=x0+B(0.8);x<x1-B(0.8);x++)for(int z=z0+B(1.4);z<z1-B(0.8);z++)if(g.Get(x,0,z)==0){int one=B(2.6),c0=(x-x0-B(0.8))/one,u=(x-x0-B(0.8))%one;if(u<one-V(3,2,1,1))g.Set(x,0,z,Muster(u,z-z0-B(1.4),one-V(3,2,1,1),z1-z0-B(2.2)));_=c0;}for(int i=0;i<4;i++){int xx=x0+B(1.4)+i*(x1-x0-B(2.8))/4,zz=z1-B(1.7);g.Box(xx,1,zz,xx+B(1.6),V(6,3,2,1),zz+B(0.7),i%2==0?D:C2);if(Q<2)g.Box(xx+2,V(6,3,2,1),zz+B(0.3),xx+B(0.7),V(11,6,3,2),zz+B(0.6),i%2==0?D2:D);}}
   });
   for(int i=1;i<n;i++){double cxx=l+3+(i-1)*6.6;int ii=i;Do(5,()=>Zelt(X(cxx),X(3),X(2.4),Max(B(2.4*ky),V(39,20,0,0)),B(2.4*ky),ii%2==1?D:C2,ii%2==1?D2:D));}if(things||true)Do(7,()=>{if(Q>2)return;int cx=X(l*0.5),cz=X(-3);Drum(g,cx,cz,0,V(4,2,1,1),Vd(9,5,2.4,1),Vd(3,2,1,1),0,S2);for(int a0=0;a0<3;a0++){double an=a0*2.1;int px=cx+(int)(Sin(an)*V(3,2,1,0)),pz=cz+(int)(Cos(an)*V(3,2,1,0));g.Box(px,0,pz,px+V(2,1,1,1),V(7,4,2,1),pz+V(2,1,1,1),W2);}g.Box(cx-V(2,1,0,0),V(3,2,1,1),cz-V(2,1,0,0),cx+V(2,1,1,1),V(8,4,2,2),cz+V(2,1,1,1),Ma("PaintOrange"));if(Q<2)g.Box(cx-1,V(8,4,0,0),cz-1,cx+1,V(11,6,0,0),cz+1,Ma("PaintYellow"));});if(ground>0)Garten(-3,-6,l+3+(n-1)*6.6,0,9,false);if(things){Kruege(l-1.6,-2.4);Korb(l*0.5+2.6,-3.6,1);Korb(l*0.5-2.4,-2.4,3);}
  }
  /// <summary>A round tent with a pointed roof and a scalloped hem.</summary>
  void Zelt(int cx,int cz,int r,int h,int up,byte c1,byte c2){byte At(double an)=>((int)Floor((an/(2*PI)+1)*12)&1)==0?c1:c2;int far=r+V(4,2,1,1)+1;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5)),an=Atan2(x+0.5,-z-0.5);if(d<=r&&d>r-V(2,1,1,1)){bool door=Abs(an)<0.42;for(int y=0;y<h;y++)if(!door||y>h*0.86)g.Set(cx+x,y,cz+z,At(an));}}for(int y=0;y<up;y++){double u=y/(double)up,q=(r+V(4,2,1,0))*Pow(1-u,1.25),q1=(r+V(4,2,1,0))*Pow(1-(y+1)/(double)up,1.25),hole=y==0?r-V(4,2,1,1):Min(q-V(2,1,1,1),q1-1);for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d<=Max(0.75,q)&&d>hole){double an=Atan2(x+0.5,-z-0.5);g.Set(cx+x,h+y,cz+z,At(an));if(y==0&&d>q-V(1,1,1,1)&&Q<3){double f=(an/(2*PI)+1)*24,e=Abs(f-Floor(f)-0.5)*2;g.Box(cx+x,h-(int)(V(7,4,2,1)*(1-e*e)),cz+z,cx+x+1,h,cz+z+1,C2==At(an)?c1:C2);}}}}g.Box(cx,h+up-1,cz,cx+1,h+up+V(12,6,3,1),cz+1,M);if(Q<3)for(int i=0;i<V(9,5,2,1);i++)g.Box(cx+1+i,h+up+V(7,3,1,0)+i/3,cz,cx+2+i,h+up+V(12,6,3,1)-i/3,cz+1,c1);}
  void Homestead()
  {
   int cx=X(6),cz=X(6.4),h=(int)Round(B(3.4)*ky);double r=X(5);most=B(14);void Kugel0(int x,int z,double q,int hh,byte c)=>Do(1,()=>{int far=(int)q+1;for(int a0=-far;a0<far;a0++)for(int b0=-far;b0<far;b0++)for(int y=0;y<hh;y++){double d=Sqrt(Sq((a0+0.5)/q)+Sq((b0+0.5)/q)+Sq((y+0.5)/hh*0.92));if(d>1)continue;double inn=Sqrt(Sq((a0+0.5)/(q-V(8,4,2,1)))+Sq((b0+0.5)/(q-V(8,4,2,1)))+Sq((y+1.5+V(6,3,1,0))/hh*0.92));if(inn<1)continue;g.Set(x+a0,y,z+b0,Hash01((x+a0)/V(4,2,1,1)*7+(z+b0)/V(4,2,1,1),y/V(4,2,1,1),5)<0.12?S3:c);}});Kugel0(cx,cz,r,h,D);Do(6,()=>{if(Q>1||roomsK>2)return;int far=(int)r,e=(int)(r*0.62),y=Slab;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++)if(Sq(x+0.5)+Sq(z+0.5)<Sq(r-V(7,4,1,1)))g.Box(cx+x,0,cz+z,cx+x+1,y,cz+z+1,Fl);int t=V(3,2,1,1);for(int z=-far;z<far;z++)if((z<-B(0.6)||z>=B(0.6))&&Abs(z)<r-V(16,8,4,2))Zwischen(cx+B(0.7),cz+z,cx+B(0.7)+t,cz+z+1,y,y+h,L);foreach(int d in new[]{-B(0.7),0,B(0.7)})ways.Add((cx+B(0.8)+d+shift,cz,y));foreach(double d in new[]{0.3,1,1.8})ways.Add((cx+shift,cz-e+B(d),y));if(!inside)return;Stellen(cx-e,cz-e,cx+B(0.7),cz+e,y,B(2.4),'L',3);Stellen(cx+B(0.7)+t,cz-e,cx+(int)(r*0.8),cz+e,y,B(2.2),'B',5);});Lot(0.6,19);
   Do(4,()=>{var w=g.At(cx,0,cz);int n=B(2.2),hh=B(2.5),z0=-(int)r-B(1.2);for(int x=-n/2;x<n-n/2;x++)for(int y=0;y<hh+V(6,3,1,1);y++)for(int z=z0;z<-(int)(r*0.4);z++){bool inn=Loch(form,n-2*V(5,3,1,1),hh,x+n/2-V(5,3,1,1),y);int e=Min(x+n/2,n-1-x-n/2);if(y>hh+V(6,3,1,1)-1-Max(0,V(5,3,0,0)-e))continue;bool solid=w.Get(x,y,z)!=0;double d=Sqrt(Sq((x+0.5)/r)+Sq((z+0.5)/r)+Sq((y+0.5)/h*0.92));if(d<0.9&&!inn)continue;if(inn)w.Set(x,y,z,0);else if(!solid&&d>1)w.Set(x,y,z,S);}int dz=z0+V(6,3,1,1);int n2=n-2*V(5,3,1,1);if(!doorsOpen||Q>1)for(int x=0;x<n2;x++)for(int y=0;y<hh;y++)if(Loch(form,n2,hh,x,y))w.Set(x-n2/2,y,dz,Q<2&&(y%V(6,4,2,2)==0)?M:W2);Way(w,0,0);if(Q<3)for(int k=0;k<6;k++){double an=0.9+k*(2*PI-1.8)/5;for(double q=r+1;q>r*0.7;q-=0.5){int px=(int)Floor(cx+Sin(an)*q),pz=(int)Floor(cz-Cos(an)*q),y=B(1.3);if(g.Get(px,y,pz)==0)continue;int e=V(5,3,1,1);for(double a0=-e;a0<e;a0+=0.5)for(int b0=0;b0<2*e;b0++)for(double q2=q+2;q2>q-V(4,2,1,1);q2-=0.5){int ax=(int)Floor(cx+Sin(an)*q2+Cos(an)*(a0+0.5)),az=(int)Floor(cz-Cos(an)*q2+Sin(an)*(a0+0.5));if(Sq(a0+0.5)+Sq(b0+0.5-e)<=e*e&&g.Get(ax,y+b0,az)!=0)g.Set(ax,y+b0,az,G);}break;}}});
   // a round yard sunk between low walls, a smaller dome, machines that catch water from the air
   Do(1,()=>{int c1=X(14),z1=X(6),hw=B(1.5);double q=X(4.4);Drum(g,c1,z1,0,hw,q,V(9,5,2,1),0,S);Drum(g,c1,z1,hw,hw+V(3,2,1,1),q+V(1,1,0,0),V(11,6,2,1),0,T);Drum(g,c1,z1,0,Slab,q-V(9,5,2,1),0,0,P);});Do(4,()=>{int c1=X(14),z1=X(6);double q=X(4.4);for(int k=0;k<8;k++){double an=k*PI/4;int e=k==0?B(0.9):B(0.6),hh=B(k==0?2:1.2);if(k!=0&&Q>2)continue;for(double a0=-e;a0<e;a0+=0.5)for(int y=Slab;y<hh;y++)if(k==0||Loch(2,2*e,hh-Slab,(int)Floor(a0)+e,y-Slab))for(double q2=q+2;q2>q-V(10,6,3,2);q2-=0.5){if(k!=0&&q2>q-V(4,2,1,1))continue;int ax=(int)Floor(c1+Sin(an)*q2+Cos(an)*(a0+0.5)),az=(int)Floor(z1-Cos(an)*q2+Sin(an)*(a0+0.5));g.Set(ax,y,az,0);}}});int n=Parts(3);foreach(var(x,z,q)in new[]{(2.6,13.4,2.2)})Kugel0(X(x),X(z),X(q),B(2*ky),D);
   for(int i=0;i<n;i++){double x=i==0?10.4:i==1?18.4:9+i*2.4,z=i==0?0.4:i==1?11.6:13.6;int no=i;Do(5,()=>{int px=X(x),pz=X(z),hh=B(3.6+no%2*0.8),rr=V(5,3,1,1);Drum(g,px,pz,0,B(0.5),rr+V(4,2,1,0),0,8,M);Drum(g,px,pz,B(0.5),hh,rr,0,0,S3);if(Q<3)for(int k=0;k<4;k++){int y=B(1)+k*(hh-B(1.4))/4;Drum(g,px,pz,y,y+V(5,3,1,1),rr+V(3,2,1,0),0,0,k%2==0?M:W);}foreach(int s in new[]{-1,1}){g.Box(px+s*(rr+V(3,2,1,1))-V(1,1,0,0),hh/2,pz,px+s*(rr+V(3,2,1,1))+V(1,0,1,1),hh-V(6,3,1,1),pz+1,W2);g.Box(Min(px,px+s*(rr+V(4,2,1,1))),hh/2,pz,Max(px,px+s*(rr+V(4,2,1,1)))+1,hh/2+1,pz+1,W2);}g.Box(px,hh,pz,px+1,hh+V(9,5,2,1),pz+1,M);});}Do(5,()=>{int x0=X(1.4),z0=X(-0.2);if(Q<3&&things)for(int i=0;i<3;i++){int e=B(0.8),xx=x0+(i%2)*(e+1),yy=i/2*e;g.Box(xx,yy,z0,xx+e,yy+e,z0+e,i%2==0?M:W);g.Box(xx+e/4,yy+e/4,z0-1,xx+e-e/4,yy+e-e/4,z0,W2);}});if(minNo>0)Minar(17.6,1.4,0,2.4,9,minK);Hof(-2,-4,21,17);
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
  static int Sym(int n,int k,int i,int b,int pad)=>k==0||2*i==k?(n-b)/2:2*i>k?n-b-Sym(n,k,k-i,b,pad):pad+(int)Round(i*(n-2*pad-b)/(double)k);
  void Sockel(Mass m,double high,byte c,bool even=false)=>Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),st=V(4,2,1,1);for(int x=0;x<n;x++){int h=m.low+Max(1,B(high)+(even?0:(int)Round((Hash01(x/st,s,m.no+seed)-0.6)*B(0.5))));for(int y=m.low;y<h;y++)if(w.Get(x,y,0)==m.wall)w.Set(x,y,0,c);}}});
  void Belt(Mass m,int y,int h,int o,byte c)=>Do(5,()=>{if(o>0)for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=-o;x<n+o;x++)if(w.Get(Clamp(x,0,n-1),y-1,0)!=0)for(int z=-o;z<0;z++)if(w.Get(x,y-h,z)==0)w.Box(x,y-h,z,x+1,y,z+1,c);}else for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=y-h;yy<y;yy++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,c);}});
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
  void Rund(Mass m,params string[]rows){for(int s=0;s<4;s++)Fr(m,s,rows);}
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
   foreach(var m in folge){if(!m.hollow||m.use=="-"||m.use=="")continue;int t=m.th;wer=m;for(int i=0;i+1<m.N;i++){if(oben.Contains((m,i+1)))continue;hoeher.Clear();for(int j=i+2;j<m.N;j++)hoeher.Add(m.ys[j]);var r=Aufgang(m.x0+t,m.z0+t,m.x1-t,m.z1-t,m.ys[i],m.ys[i+1],At(m,i+1))??Aufgang(m.x0+t,m.z0+t,m.x1-t,m.z1-t,m.ys[i],m.ys[i+1],At(m,i+1),null,-1,2);if(r!=null){At(m,i).Add(r.Value);Oben(m,i+1);}}hoeher.Clear();wer=null;foreach(var o in all)if(o!=m&&o.hollow&&o.low==m.Y1&&o.use!="-"&&o.use!=""&&!oben.Contains((o,0))){int x0=Max(m.x0+t,o.x0+o.th),x1=Min(m.x1-t,o.x1-o.th),z0=Max(m.z0+t,o.z0+o.th),z1=Min(m.z1-t,o.z1-o.th);if(Max(x1-x0,z1-z0)<B(2)||Min(x1-x0,z1-z0)<B(1.5)||At(m,99).Count>0)continue;(int,int,int,int)?r=null;if(Max(x1-x0,z1-z0)<B(3.2)||Min(x1-x0,z1-z0)<B(2)){r=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);if(r!=null){At(m,m.N-1).Add(r.Value);At(m,99).Add(r.Value);Oben(o,0);}continue;}if(kx<0.95&&(x1-x0)*(double)(z1-z0)<20*U*U)r=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,1)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);r??=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);if(r!=null){At(m,m.N-1).Add(r.Value);At(m,99).Add(r.Value);Oben(o,0);}}}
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
   wer=null;if(roomsK>1)return;dach.InsertRange(0,all);foreach(var m in dach){if(!m.hollow||m.use=="-"||m.use=="")continue;int u=0;for(int i=0;i<m.N;i++){double area=(m.x1-m.x0)*(double)(m.z1-m.z0)/U/U;bool one="GSAH".IndexOf(m.use[Min(u,m.use.Length-1)])>=0;int n=one?1:Clamp((int)Round(area/34),1,4);var l=new List<(int x0,int z0,int x1,int z1)>{(m.x0+m.th,m.z0+m.th,m.x1-m.th,m.z1-m.th)};Teile(m,i,l,n,At(m,i));char[]ks;int bad,tiny;for(int more=0;;more++){ks=new char[l.Count];bad=tiny=-1;for(int q=0;q<l.Count;q++){int v=u+q;ks[q]=m.use[v<m.use.Length?v:m.use.Length-1-(v-m.use.Length)%Max(1,Min(2,m.use.Length))];if(ks[q]=='W')bad=q;double Gr(int e)=>(l[e].x1-l[e].x0)*(double)(l[e].z1-l[e].z0);if("GSAH".IndexOf(ks[q])<0&&!At(m,i).Exists(e=>e.Item1<l[q].x1&&e.Item3>l[q].x0&&e.Item2<l[q].z1&&e.Item4>l[q].z0)&&(tiny<0||Gr(q)<Gr(tiny)))tiny=q;}if(more>0||bad<0||tiny>=0||l.Count==1)break;Teile(m,i,l,l.Count+1,At(m,i));}if(bad>=0&&l.Count==1)ks[0]='B';else if(bad>=0&&tiny>=0)(ks[bad],ks[tiny])=(ks[tiny],ks[bad]);else if(bad>=0)ks[bad]='O';int at0=u;foreach(var r in l){char k=ks[u-at0];if(inside)Stellen(r.x0,r.z0,r.x1,r.z1,m.ys[i],m.ys[i+1]-Slab-m.ys[i],k,u*7+m.no);u++;}}}
  }
  Mass Boden(Mass m,Func<Mass,int,List<(int,int,int,int)>>At,(int x0,int z0,int x1,int z1)?wo=null)
  {
   wer=m;int t=m.th,y=m.Y1,st=V(3,2,1,1),n=0,a0=99999,a1=-99999,b0=99999,b1=-99999,c0=99999,c1=-99999,d0=99999,d1=-99999;var(hx0,hz0,hx1,hz1)=Luft(m);for(int x=m.x0+t;x<m.x1-t;x+=st)for(int z=m.z0+t;z<m.z1-t;z+=st){if(x>=hx0&&x<hx1&&z>=hz0&&z<hz1||g.Get(x,y-1,z)==0)continue;int h=y;while(h<y+V(31,16,8,4)&&g.Get(x,h,z)==0)h++;if(h-y<V(16,8,4,2))continue;a0=Min(a0,x);a1=Max(a1,x+st);b0=Min(b0,z);b1=Max(b1,z+st);if(h-y>=V(31,16,8,4)){n++;c0=Min(c0,x);c1=Max(c1,x+st);d0=Min(d0,z);d1=Max(d1,z+st);}}
   if(n*st*st<7*U*U)return null;string use=m.loft??"A";bool store="AHS".IndexOf(use[0])>=0;var d=new Mass{x0=Max(a0,m.x0+t),z0=Max(b0,m.z0+t),x1=Min(a1,m.x1-t),z1=Min(b1,m.z1-t),low=y,wall=m.wall,no=m.no+50,use=use,loft="o",roof=m.roof,aus=m,ys=new[]{y,y+B(2.6)+Slab}};
   (int,int,int,int)?r=null;foreach(int art in store?new[]{2,1}:new[]{1,2,0})r??=Aufgang(wo?.x0??m.x0+t,wo?.z0??m.z0+t,wo?.x1??m.x1-t,wo?.z1??m.z1-t,m.ys[m.N-1],y,At(d,0),null,-1,art);if(wo==null)r??=Aufgang(c0,d0,c1,d1,m.ys[m.N-1],y,At(d,0),null,-1,2);if(r==null){if(m.hole==null){m.loft="o";Offen(m);}return null;}At(m,m.N-1).Add(r.Value);if(m.hole!=null){int e=V(2,1,1,1);for(int s=0;s<4;s++)Gel(Face(g,hx0-e,hz0-e,hx1+e,hz1+e,s),(s%2==0?hx1-hx0:hz1-hz0)+2*e,y,rail);}for(int x=m.x0+t;x<m.x1-t;x++)for(int z=m.z0+t;z<m.z1-t;z++)if(g.Get(x,y-1,z)==m.wall)g.Set(x,y-1,z,Fl);foreach(var o in all)if(o.eins&&Abs(o.Y1-y)<3&&(o.hint==m||o.vorn==m))for(int x=o.x0+o.th;x<o.x1-o.th;x++)for(int z=o.hint==m?o.z0+o.th:m.z1-t;z<(o.hint==m?m.z0+t:o.z1-o.th);z++){byte b=g.Get(x,y-1,z);if((b==o.wall||b==m.wall)&&g.Get(x,y,z)==0)g.Set(x,y-1,z,Fl);if(x==(o.x0+o.x1)/2&&z%V(6,3,1,1)==0)ways.Add((x+shift,z,y));}return d;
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
   if(!p.hollow||!q.hollow||p.use=="-"||q.use=="-"||p.use==""||q.use=="")return;for(int i=0;i<p.N;i++)for(int j=0;j<q.N;j++){if(Abs(p.ys[i]-q.ys[j])>V(8,4,2,1))continue;int y=Max(p.ys[i],q.ys[j]),wd=B(1.4),hh=Min(B(2.3),Min(p.ys[i+1],q.ys[j+1])-Slab-y-V(2,1,0,0));for(int ax=0;ax<2;ax++){int a0=Max(ax==0?p.z0:p.x0,ax==0?q.z0:q.x0)+Wall0,a1=Min(ax==0?p.z1:p.x1,ax==0?q.z1:q.x1)-Wall0;if(a1-a0<B(1))continue;foreach(var(l,r)in new[]{(p,q),(q,p)}){int e=ax==0?l.x1:l.z1,f=ax==0?r.x0:r.z0;if(Abs(e-f)>V(1,1,1,1))continue;wd=Min(wd,a1-a0);int c=(a0+a1)/2;for(int k=-wd/2;k<wd-wd/2;k++)for(int d=-l.th;d<r.th;d++)if(ax==0)g.Box(e+d,y,c+k,e+d+1,y+hh,c+k+1,0);else g.Box(c+k,y,e+d,c+k+1,y+hh,e+d+1,0);for(int d=-l.th;d<r.th;d++)for(int k=-wd/2;k<wd-wd/2;k++){int x=ax==0?e+d:c+k,z=ax==0?c+k:e+d;if(g.Get(x,y-1,z)==0)g.Set(x,y-1,z,Fl);}foreach(int d in new[]{-B(1.2),0,B(1.2)})ways.Add(((ax==0?e+d:c)+shift,ax==0?c:e+d,y));tueren.Add((p,i,q,j));}}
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
  // ---- furniture of old houses, of the east and of the country ----
  static readonly string[]Stock={
   "divan|44 14 14|-22 0 0 22 6 14 2;-22 6 1 22 8 14 c;-20 8 0 -9 14 4 d;-7 8 0 7 14 4 r;9 8 0 20 14 4 d","seat|16 14 10|-8 0 1 8 5 14 c;-8 5 1 8 10 4 d","trunk|24 12 13|-11 0 1 11 9 11 w;-12 9 0 12 12 12 W;-8 0 11 -6 11 12 k;6 0 11 8 11 12 k;-2 6 11 2 10 12 k","jars|28 10 17|-13 0 1 -5 10 9 o;-12 10 2 -6 12 8 o;-11 12 3 -7 14 7 o;-3 0 2 3 7 8 r;-2 7 3 2 9 7 r;5 0 1 13 12 9 o;6 12 2 12 14 8 o;7 14 3 11 17 7 o","shelf|28 7 34|-14 0 0 14 34 1 w;-14 0 1 -13 34 7 w;13 0 1 14 34 7 w;-13 8 1 13 9 7 w;-13 17 1 13 18 7 w;-13 26 1 13 27 7 w;-13 33 1 13 34 7 w;-11 9 2 -6 13 6 o;-4 9 2 0 12 6 h;3 9 2 10 12 6 o;-10 18 2 -5 21 6 h;-2 18 2 3 23 6 o;6 18 2 11 20 6 r;-11 27 2 -4 30 6 o;0 27 2 5 31 6 h;7 27 2 12 30 6 o;-12 1 2 -2 7 6 j;1 1 2 11 6 6 j",
   "bed|40 34 16|-14 0 0 14 15 1 w;-13 0 1 13 5 33 w;-12 5 1 12 8 32 h;-13 5 11 13 9 33 c;-11 8 2 -1 11 8 h;1 8 2 11 11 8 h;-20 0 1 -15 9 7 w;-19 9 3 -17 13 5 y","cot|18 33 12|-9 0 0 9 12 1 w;-8 0 1 8 4 32 w;-7 4 1 7 7 32 h;-8 4 11 8 8 33 c;-5 7 2 5 9 7 h","cupboard|26 10 34|-13 0 0 13 34 9 w;-12 2 9 -1 15 10 W;1 2 9 12 15 10 W;-12 17 9 -1 32 10 W;1 17 9 12 32 10 W;-3 8 10 -2 11 11 k;2 8 10 3 11 11 k;-3 23 10 -2 26 11 k;2 23 10 3 26 11 k","hearth|32 14 40|-15 0 0 15 12 12 2;-9 1 3 9 10 12 0;-7 1 5 7 3 10 w;-5 3 5 0 7 9 r;0 3 6 4 6 9 y;-16 12 0 16 14 13 t;-10 14 0 10 40 7 2;-3 14 2 3 18 5 0","barrels|30 13 16|-14 0 1 -3 14 12 w;-15 3 0 -2 5 13 k;-15 9 0 -2 11 13 k;2 0 1 13 14 12 w;1 3 0 14 5 13 k;1 9 0 14 11 13 k",
   "sacks|28 12 13|-13 0 1 -2 9 11 j;-11 9 3 -4 11 9 j;0 0 1 13 7 11 j;2 7 2 10 13 10 j","bench|34 9 8|-17 6 1 17 8 9 w;-15 0 2 -13 6 8 w;13 0 2 15 6 8 w","wash|18 10 26|-9 0 0 9 12 9 w;-7 12 1 7 13 9 h;-5 13 2 5 15 8 h;-4 14 3 4 15 7 a;-7 18 0 7 26 1 g","manger|40 14 17|-20 6 0 20 14 12 w;-19 8 1 19 15 11 0;-19 8 1 19 14 11 j;-18 0 1 -16 6 11 w;16 0 1 18 6 11 w;-20 15 0 20 17 1 W","hay|34 22 20|-16 0 0 16 12 20 j;-13 12 1 13 17 17 j;-9 17 2 9 20 13 j","work|40 12 30|-20 12 0 20 14 12 w;-18 0 1 -16 12 11 w;16 0 1 18 12 11 w;-20 18 0 20 30 1 W;-15 19 1 -14 26 2 s;-9 20 1 -6 25 2 k;-1 19 1 0 26 2 s;5 20 1 10 24 2 k;-10 14 3 -3 17 8 W;6 14 3 9 18 6 r","anvil|14 10 14|-5 0 1 5 8 9 w;-2 8 3 2 10 7 k;-6 10 2 6 13 8 k","nets|30 8 28|-14 0 1 -13 28 3 w;13 0 1 14 28 3 w;-14 26 1 14 28 3 w;-13 7 2 13 26 3 N;-9 0 1 8 3 5 n","desk|28 14 20|-14 12 0 14 14 14 w;-13 0 1 -11 12 13 w;11 0 1 13 12 13 w;-8 14 3 -2 15 10 h;2 14 3 9 15 10 h;4 15 4 5 20 5 r","lamp|6 6 26|-2 0 2 2 1 6 k;0 1 4 1 20 5 k;-3 20 1 3 26 7 y"};
  bool east,netze;
  byte Muster(int x,int y,int n,int h){int e=Min(Min(x,n-1-x),Min(y,h-1-y)),p=V(10,6,4,3);if(e<V(1,1,0,0))return C2;if(Q>1)return e==0?C:(x+y&1)==0?C2:C;if(e<V(3,2,0,0))return C;if(e==V(3,2,0,0))return D2;int k=Abs(x-n/2)%p+Abs(y-h/2)%p;return k<2?D2:k%4==3?C2:C;}
  void Moebel(int x0,int z0,int x1,int z1,int y,int h,char use,int no)
  {
   if(x1-x0<B(1.6)||z1-z0<B(1.6))return;count=0;int w0=(int)(Hash01(no,3,seed)*4);Pen Wd(int i)=>Face(g,x0,z0,x1,z1,(i+w0)%4);int Ln(int i)=>(i+w0)%2==0?x1-x0:z1-z0;int cx=(x0+x1)/2,cz=(z0+z1)/2;bool wideX=x1-x0>=z1-z0;bool Any(string id,int from=0){for(int i=from;i<from+4;i++){int n=Ln(i);for(int k=0;k<7;k++){int c=n/2+(k%2==0?1:-1)*(k+1)/2*n/8;if(Stell(Wd(i),c,y,id,h,true,no)){count++;return true;}}}return false;}bool Corner(string id){for(int i=0;i<4;i++){int n=Ln(i);foreach(int c in new[]{B(0.5),n-B(0.5)})if(Stell(Wd(i),c,y,id,h,true,no))return true;}return false;}
   void Rug(double l,double d){int a0=B(l/2),b0=B(d/2);if(!wideX)(a0,b0)=(b0,a0);a0=Min(a0,(x1-x0)/2-V(4,2,1,1));b0=Min(b0,(z1-z0)/2-V(4,2,1,1));for(int x=-a0;x<a0;x++)for(int z=-b0;z<b0;z++)if(g.Get(cx+x,y,cz+z)==0&&g.Get(cx+x,y-1,cz+z)!=0)g.Set(cx+x,y,cz+z,Muster(x+a0,z+b0,2*a0,2*b0));}void Low(){int r=V(9,5,2,1),hh=V(7,4,2,1);if(!Frei(g,cx-r,cx+r,cz-r,cz+r,y,B(1)))return;Drum(g,cx,cz,y,y+hh-1,r*0.4,0,0,W2);Drum(g,cx,cz,y+hh-1,y+hh,r,0,0,east?M:W);g.Box(cx-1,y+hh,cz-1,cx+1,y+hh+V(4,2,1,1),cz+1,Stoff('o'));}
   switch(use)
   {
    case 'L':if(east){Low();Rug(3,2.2);Any("divan");Any("divan",1);Any("shelf",2);Any("trunk",3);Any("divan",2);}else{Any("hearth",1);Runde(g,cx,cz,y,B(1.8),wideX);Any("bench");Any("cupboard",2);Any("trunk",3);Any("shelf",1);}break;
    case 'K':Any("hearth");Any("shelf",1);Any(east?"jars":"barrels",2);Any("sacks",3);if(!east)Runde(g,cx,cz,y,B(1.6),wideX);else Low();Any("jars",1);break;
    case 'B':if(!Any("bed"))Any("cot");Rug(2,1.4);Any("trunk",1);Any(Hash01(no,4,seed)<0.5?"cupboard":"wash",2);Any("trunk",3);break;
    case 'W':Any("wash");Any("jars",1);Any("wash",2);Any("bench",3);break;
    case 'D':Runde(g,cx,cz,y,B(Min(4,Max(1.6,(wideX?x1-x0:z1-z0)/(double)U-3))),wideX);Any("bench");Any("cupboard",1);Any("barrels",2);Any("shelf",3);break;
    case 'O':Any("desk");Any("shelf",1);Any("trunk",2);Any("shelf",3);Rug(2,1.4);break;
    case 'S':for(int i=0;i<4;i++)for(int c=B(1);c<Ln(i)-B(0.8);c+=B(2))Stell(Wd(i),c,y,new[]{"shelf","sacks",east?"jars":"barrels","trunk"}[(int)(Hash01(c,i+no,seed)*4)],h,true,no+c);break;
    case 'A':foreach(string id in new[]{"trunk","sacks","barrels","trunk",east?"jars":netze?"nets":"shelf","sacks","bench"})Any(id,count);break;
    case 'M':for(int i=0;i<4;i+=2)for(int c=B(1.4);c<Ln(i)-B(1.2);c+=B(2.8))Stell(Wd(i),c,y,"manger",h,true,no+c);Any("hay",1);Any("hay",3);break;
    case 'X':Any("work");Any("anvil",1);Any("barrels",2);Any("shelf",3);Any(netze?"nets":"trunk",1);break;
   }
   if(Q==0&&h>B(2.6)&&use!='M'&&Lampe1(ref cx,ref cz,x0,z0,x1,z1,y)){int yl=y+h;for(int d=0,c0=cx,c1=cz;d<B(1.4)&&g.Get(cx,yl,cz)==0;d+=2)foreach(int e in new[]{-d,d}){if(g.Get(c0+e,yl,c1)!=0)cx=c0+e;else if(g.Get(c0,yl,c1+e)!=0)cz=c1+e;}if(g.Get(cx,yl,cz)!=0&&g.Get(cx,yl-B(0.6),cz)==0){g.Box(cx,yl-V(8,4,1,1),cz,cx+1,yl,cz+1,M);Drum(g,cx+0.5,cz+0.5,yl-V(12,6,1,1),yl-V(8,4,1,1),V(3,2,1,1),0,0,Lt);}}
  }
  // ---- round the house and on it. The things stand on what is under them ----
  int Boden(int x,int z,int y){int k=0;while(k<B(1.5)&&g.Get(x,y+k,z)!=0)k++;return y+k;}
  bool Platz(int x0,int z0,int x1,int z1,int y,int h){int st=V(4,2,1,1);for(int x=x0;x<x1+st;x+=st)for(int z=z0;z<z1+st;z+=st)for(int i=0;i<h;i+=st)if(g.Get(Min(x,x1-1),y+i,Min(z,z1-1))!=0)return false;return true;}
  void Ding(double x,double z,int y,double hw,double hd,double high,Action<Pen>draw){int cx=X(x),cz=X(z),a0=Max(1,B(hw)),b0=Max(1,B(hd));Do(7,()=>{int yy=Boden(cx,cz,y);if(yy>0)foreach(int i in new[]{-a0+1,a0-1})foreach(int j in new[]{-b0+1,b0-1})if(g.Get(cx+i,yy-1,cz+j)==0)return;if(Platz(cx-a0,cz-b0,cx+a0,cz+b0,yy,B(high)))draw(g.At(cx,yy,cz));});}
  void Stuhl(double x,double z,int y=0)=>Ding(x,z,y,0.4,0.95,1,p=>{int w=V(5,3,1,1),l=V(14,7,3,2),t=V(2,1,1,1),h=V(5,3,1,1);p.Box(-w,h-t,-l,w,h,l/2,C);for(int i=0;i<V(9,4,2,1);i++)p.Box(-w,h+i,l/2+i/2,w,h+i+1,l/2+i/2+t,C);if(Q<3)foreach(int a in new[]{-w,w-1}){p.Box(a,0,-l,a+1,h,-l+1,W2);p.Box(a,0,l/2-1,a+1,h,l/2,W2);if(Q<2)p.Box(a,h-t,-l,a+1,h-1,l/2,W2);}});
  void Schirm(double x,double z,int y=0)=>Ding(x,z,y,0.2,0.2,2.6,p=>{int h=V(38,19,9,5),r=V(20,10,5,2);p.Box(0,0,0,V(2,1,1,1),h,V(2,1,1,1),W2);if(Q<2)Drum(p,1,1,0,2,V(5,3,0,0),0,0,P2);for(int i=0;i<V(9,5,2,1);i++){double q=r*(1-i/(double)V(9,5,2,1));for(int a=(int)-q;a<=q;a++)for(int b=(int)-q;b<=q;b++){double d=Sqrt(a*a+b*b);if(d<=q&&d>q-V(4,3,9,9))p.Set(a,h-V(8,4,2,1)+i,b,((int)Floor((Atan2(a+0.1,b+0.1)/PI+1)*4)&1)==0?C:C2);}}});
  readonly List<(int x0,int z0,int x1,int z1)>pools=new List<(int,int,int,int)>();
  void Becken(double x0,double z0,double x1,double z1,int y=-1){if(y<0)y=Slab;pools.Add((X(x0),X(z0),X(x1),X(z1)));Do(1,()=>{int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1),e=V(4,2,1,1),dp=Min(y,B(0.7));g.Box(ax-e,Max(0,y-dp),az-e,bx+e,y,bz+e,P2);g.Box(ax,y-dp+(y>dp||dp>1?1:0),az,bx,y,bz,0);g.Box(ax,y-dp+(dp>1?1:0),az,bx,Max(y-dp+1,y-V(2,1,0,0)),bz,Wa);if(dp>1)g.Box(ax,y-dp,az,bx,y-dp+1,bz,Ma("PaintTeal"));if(Q<2)for(int s=0;s<2;s++){int xx=ax+B(0.4)+s*B(0.7);g.Box(xx,y-V(3,1,0,0),bz-1,xx+V(2,1,0,0),y+V(9,5,0,0),bz+1,Ma("Steel"));}});}
  void Garten(double x0,double z0,double x1,double skip,double z1,bool own=true)
  {
   if(ground==0)return;if(pool&&own){z0-=3.4;double w=Min(9,x1-x0-3),px=x0+1.5+(x1-x0-3-w)*0.3;Becken(px,z0+1,px+w,z0+4.8);if(things){Stuhl(px+w*0.3,z0+6.3);Stuhl(px+w*0.3+1.6,z0+6.3);Schirm(px+w*0.3+0.8,z0+7.5);}}Lot(Min(x0,0),x1);int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1);Do(1,()=>{int st=V(16,8,4,2),jt=V(1,1,0,0);for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){bool wet=false;foreach(var q in pools)wet|=x>=q.x0&&x<q.x1&&z>=q.z0&&z<q.z1;if(wet)continue;bool line=jt>0&&((x-ax)%st==0||(z-az)%st==0);byte c=line||Hash01((x-ax)/st,(z-az)/st,14+seed)<0.2?P2:P;for(int y=0;y<Slab-(line?jt:0);y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,c);}});
  }
  public void Crumbs(int least)
  {
   if(!home.S.TryGetBounds(out int x0,out int y0,out int z0,out int x1,out int y1,out int z1))return;int nx=x1-x0+3,ny=y1-y0+3,nz=z1-z0+3;if((long)nx*ny*nz>int.MaxValue)return;var s=home.S;var big=new System.Collections.BitArray(nx*ny*nz);var seen=new HashSet<int>();var line=new List<int>();var gone=new List<int>();s.Visit((x,y,z,c)=>
   {
    int i0=((x-x0+1)*ny+y-y0+1)*nz+z-z0+1;if(big[i0]||seen.Contains(i0))return;line.Clear();line.Add(i0);var here=new HashSet<int>{i0};bool ok=false;for(int k=0;k<line.Count&&!ok;k++){int i=line[k],zz=i%nz,yy=i/nz%ny,xx=i/nz/ny;if(yy==1){ok=true;break;}for(int a0=-1;a0<2&&!ok;a0++)for(int b0=-1;b0<2&&!ok;b0++)for(int c0=-1;c0<2;c0++){int j=((xx+a0)*ny+yy+b0)*nz+zz+c0;if(big[j]){ok=true;break;}if(here.Contains(j)||s.Get(xx+a0-1+x0,yy+b0-1+y0,zz+c0-1+z0)==0)continue;here.Add(j);line.Add(j);if(line.Count>least){ok=true;break;}}}
    if(ok)foreach(int i in line)big[i]=true;else foreach(int i in line){seen.Add(i);gone.Add(i);}
   });
   foreach(int i in gone)s.Set(i/nz/ny-1+x0,i/nz%ny-1+y0,i%nz-1+z0,0);
  }
  // ---- the east: openings of many shapes, lattices, merlons, beam ends, domes, minarets, wind towers ----
  int form,fill,edge0,domeK=-1,orn;byte D,D2;
  static bool Loch(int f,int n,int h,int x,int y)
  {
   if(x<0||x>=n||y<0||y>=h)return false;double r=n/2.0,u=Abs(x+0.5-r);if(f==0)return true;if((f==5||f==7)&&(n<7||h<n))f=f==5?2:3;if(f==8&&n<4)f=9;switch(f)
   {
    case 5:{double c=h-r,v=y+0.5-c,q=r*r-v*v;return v>=0?u*u+v*v<=r*r+0.3:u<=Max(r*0.8,q>0?Sqrt(q):0)+0.01;}
    case 7:{double s=h-r*1.15,v=y+0.5-s,t=Max(1,r*0.3),a0=r-t,b0=r*1.15-t;if(v<0)return u<r*0.86;if(u<=a0&&v<=b0*Sqrt(Max(0,1-Sq(u/a0))))return true;for(int i=0;i<5;i++){double an=(i+0.3)*PI/2/4.4;if(Sq(u-Cos(an)*a0)+Sq(v-Sin(an)*b0)<=t*t)return true;}return false;}
    case 8:{int st=Max(1,n/8),k=(h-1-y)/Max(1,st*3/2);return u<(k+1)*st;}
    case 9:return u<=(h-y)*0.62;
    default:{double e=(n&1)==0?0.5:0;int up=Rise(f,r,e);if(up>h*3/4){f=1;up=Rise(1,r,e);}return y<h-up+Rise(f,r,u);}
   }
  }
  byte Fuell(int what,int x,int y,int n,int h,bool rand,int no)
  {
   switch(what)
   {
    case 0:if(Q==0)return rand||x%3==0||y%3==0?W2:(x/3+y/3)%2==0?W:(byte)0;if(Q==1)return rand||x%2==0||y%2==0?(x+y)%4==0?W:W2:(byte)0;return Q==2&&((x+y)&1)==0?W:W2;
    case 1:{int p=V(8,4,3,9);bool bar=Q<2&&(rand||x==n/2||n>B(1)&&(x%p==0||n-1-x==x/p*p)||y%p==0)||Q==2&&n>3&&x==n/2;return bar?F:Pane(no);}
    case 2:return 0;
    case 3:{if(Q>2)return W2;int m=Min(x,n-1-x);bool mid=Abs(x+0.5-n/2.0)<1&&Q<2;return Q<2&&(y==h/5||y==h*4/5)?M:mid?W:(m/V(3,2,1,1)&1)==0?W2:W;}
    case 4:{if(Q>1)return((x+y)&1)==0?T:S3;int p=V(6,4,2,2),a=Abs(x%p-p/2),b=Abs(y%p-p/2);return rand||a+b>=p/2||a+b==0&&Q==0?T:(byte)0;}
    case 5:{int p=V(5,3,1,1),i=Min(x,n-1-x)/p,j=y/p;if(Q<2&&(rand||Min(x,n-1-x)%p==0||y%p==0))return T;return Ma(Bunt[(int)(Hash01(i*3+j*7,no%5,31+seed)*Bunt.Length)]);}
    case 6:{if(Q>1)return Q==2&&n>3&&(x==n/2||y==h/2)?W:W2;int g0=V(6,4,2,2),m=Min(x,n-1-x);if(rand)return W;if(Abs(x+0.5-n/2.0)<(Q==0?1:0.6)&&n>B(1))return W;if(m%g0==g0/2&&y%g0==g0/2)return M;return(m/V(4,2,1,1)&1)==0?W2:Like(W2);}
    default:return S3;
   }
  }
  static readonly string[]Bunt={"BlueGlass","YellowGlass","RedGlass","GreenGlass","Glass","YellowGlass","BlueGlass"};
  void Oeff(Pen w,int x0,int x1,int y0,int y1,int th,int f,int what,int no,int deep=-1)
  {
   int n=x1-x0,h=y1-y0,d=Clamp(deep>=0?deep:V(5,3,1,0),0,Max(0,th-1));if(n<1||h<1)return;Kranz(w,x0,x1,y0,y1,f);if(f==8||f==9)f=n>V(14,7,3,1)&&what!=2?f:f;for(int x=0;x<n;x++)for(int y=0;y<h;y++)
    {
     if(!Loch(f,n,h,x,y))continue;bool rand=!Loch(f,n,h,x-1,y)||!Loch(f,n,h,x+1,y)||!Loch(f,n,h,x,y+1)||y==0;byte b=Fuell(what,x,y,n,h,rand,no);w.Box(x0+x,y0+y,-V(1,1,0,0),x0+x+1,y0+y+1,what==7?d+1:th,0);if(b!=0)w.Set(x0+x,y0+y,d,b);
    }
  }
  void Kranz(Pen w,int x0,int x1,int y0,int y1,int f)
  {
   if(rim==0||Q>2&&rim!=4)return;int n=x1-x0,h=y1-y0,t=rim==4?V(6,3,1,1):rim==3?V(6,3,1,1):V(3,2,1,1),p=rim==2?Max(V(3,2,0,0),n/9):0,o=V(1,1,0,0),foot=rim==4?t/2:0;double r=n/2.0;for(int x=-t-p;x<n+t+p;x++)for(int y=-foot;y<h+t+p;y++)
    {
     if(Loch(f,n,h,x,y))continue;byte b=T;bool on;if(rim==2){on=x<-p||x>=n+p||y>=h+p;if(!on){if(orn!=2||Q>1)continue;b=Mosaik(x+640,y);on=true;}}else on=Loch(f,n+2*t,h+t+foot,x+t,y+foot)||y<0;if(!on||w.Get(x0+x,y0+y,Min(1,V(1,1,0,0)))==0||w.Get(x0+x,y0+y,-V(2,2,1,1))!=0)continue;if(rim==3){double v=y-(h-r);int k=v>0?(int)Floor(Atan2(v,x+0.5-r)/(PI/11)):(h-y)/V(6,3,2,1);b=(k&1)==0?T:S2;}w.Box(x0+x,y0+y,b==T||rim==3?-o:0,x0+x+1,y0+y+1,1,b);
    }
   if(rim==5&&Q<3){int d=V(8,4,1,1);for(int i=0;i<d;i++)for(int x=x0-t;x<x1+t;x++)if(w.Get(x,y1+t+1,0)!=0)w.Box(x,y1+t+(d-i)/2,-i-1,x+1,y1+t+(d-i)/2+V(2,1,1,1),-i,W);}
  }
  byte Mosaik(int x,int y)
  {
   int p=V(16,8,4,3),u=Abs(((x%p)+p)%p-p/2),v=Abs(((y%p)+p)%p-p/2);if(Q>1)return(u+v)%2==0?D:u==v?T:D2;int r=p/2;bool star=Max(u,v)<r*0.52||u+v<r*0.74;if(star)return u+v<r*0.3?T:D;if(Abs(u-v)<1||Max(u,v)==r)return T;return D2;
  }
  void Feld(Pen w,int x0,int y0,int x1,int y1,int k){for(int x=x0;x<x1;x++)for(int y=y0;y<y1;y++){byte was=w.Get(x,y,0);if(was==0||was==G||was==W||was==W2||w.Get(x,y,-1)!=0)continue;if(k==2)w.Set(x,y,0,Mosaik(x-x0,y-y0));else{int p=V(12,6,4,3),a=Abs((x-x0)%p-p/2)+Abs((y-y0)%p-p/2);bool on=Q>1?a==p/2:a%V(6,3,2,2)<V(2,1,1,1);if(on)w.Set(x,y,0,Q<2?(byte)0:S3);}}}
  void Band(Mass m,int y,int k,int h=0){if(k==0)return;if(h==0)h=V(12,6,3,2);Do(4,()=>{for(int s=0;s<4;s++)Band1(Of(m,s),m.Long(s),y,h,k);});}
  void Band1(Pen w,int n,int y,int h,int k)
  {
   if(k==2||k==4){Feld(w,0,y,n,y+h,k);return;}int p=Max(2,(h-V(4,2,0,0))*2),c=Max(1,(int)Round(n/(double)p));for(int x=0;x<n;x++)for(int j=0;j<h;j++)
    {
     byte was=w.Get(x,y+j,0);if(was==0||was==G||was==W||was==W2||w.Get(x,y+j,-1)!=0)continue;int l=V(2,1,0,0);bool rail0=j<l||j>=h-l;double u=(x+0.5)*c/n;u-=Floor(u);double tri=u<0.5?u*2:2-u*2,v=(j-l+0.5)/(h-2*l);byte b=0;if(k==1){if(rail0||Q==3&&(x+j)%2==0||Q<3&&Abs(v-tri)*(h-2*l)<V(2,1,1,1)*1.1)b=T;}else b=rail0?C2:v<tri?C:(int)Floor((x+0.5)*c/n)%2==0?D:D2;if(b!=0)w.Box(x,y+j,k==1&&Q<2?-1:0,x+1,y+j+1,1,b);
    }
  }
  // ---- on the edge of a flat roof ----
  void Krone(Pen w,int n,int y,int k,byte c,bool free=false)
  {
   if(k==0)return;int step=k==1?V(15,8,4,2):k==2?V(24,12,6,4):k==6?V(40,20,10,5):V(16,8,4,2),wd=k==1?V(9,5,2,1):k==2?V(18,9,5,3):k==6?V(14,7,4,2):V(12,6,3,1),h=k==1?V(9,5,2,1):k==2?V(15,8,3,2):k==3?V(18,9,4,2):k==5?V(20,10,4,2):k==6?V(28,14,6,3):V(10,5,2,1),t=V(6,3,1,1);
   if(k==5){for(int i=0;i<h;i++){int l=Max(1,(int)Round(V(20,10,5,2)*(1-(i/V(5,3,1,1)*V(5,3,1,1))/(double)h)));foreach(int x in new[]{0,n-l})w.Box(x,y+i,0,x+l,y+i+1,t,c);}return;}
   int cnt=Max(1,(int)Round((n-wd)/(double)step));if(n<wd*2)cnt=0;for(int i=0;i<=cnt;i++)
   {
    int x0=Sym(n,cnt,i,wd,0);if(!free&&(w.Get(x0,y-1,0)==0||w.Get(x0+wd-1,y-1,0)==0||w.Get(x0+wd/2,y+1,0)!=0))continue;double half=wd/2.0;for(int j=0;j<h;j++){double u=(j+0.5)/h;if(k==6){double q6=Max(0.75,half*Pow(1-u,0.6));Drum(w,x0+half,half,y+j,y+j+1,q6,0,0,c);continue;}double q=k==1?j==h-1&&Q<2?half-1:half:k==2?half*(1-Floor(u*3)/3):k==3?half*(u<0.35?0.72+0.8*u:Pow(1-(u-0.35)/0.65,0.62)):half*Sqrt(Max(0.05,1-u*u));for(int x=0;x<wd;x++)if(Abs(x+0.5-half)<=Max(q,(wd&1)==0?0.6:0.1))w.Box(x0+x,y+j,0,x0+x+1,y+j+1,t,c);}
   }
  }
  void Zinnen(Mass m,double par,int k=-1,byte c=0){if(k<0)k=edge0;if(c==0)c=m.wall;int y=m.Y1+Max(V(3,2,1,1),B(par));if(k>0)Do(5,()=>{for(int s=0;s<4;s++)Krone(Of(m,s),m.Long(s),y,k,c);});}
  void Lehm(Mass m,double par=0.6,string sides="0123"){Dach(m,1,0.3,0,-1,R,m.wall,par);Zinnen(m,par);if(beams==0)return;for(int i=beams>1?1:m.N;i<=m.N;i++)foreach(char s in sides)Balken(m,s-'0',m.ys[i]-B(0.9));}
  int beams;
  void Balken(Mass m,int s,int y,double step=2)
  {
   byte c=W;Do(5,()=>{var w=Of(m,s);int n=m.Long(s),b=V(8,4,2,1),pad=Min(n/6,V(10,5,2,1)),k=Max(1,(int)Round((n-2*pad-b)/(step*U)));for(int i=0;i<=k;i++){int x=Sym(n,k,i,b,pad);bool ok=true;foreach(int p in new[]{0,b-1})foreach(int q in new[]{0,b-1}){byte f=w.Get(x+p,y+q,0);ok&=f!=0&&f!=G&&f!=W&&f!=W2&&w.Get(x+p,y+q,-1)==0&&w.Get(x+p,y+q,-b)==0;}if(ok)w.Box(x,y,-b,x+b,y+b,1,c);}});
  }
  // ---- bays of lattice ----
  void Roschan(Pen w,int x0,int x1,int y0,int y1,int d,int th)
  {
   int n=x1-x0,h=y1-y0,t=V(2,1,1,1),o=V(3,2,1,0),foot=V(5,3,1,1),lid=V(5,3,1,1);if(n<2||h<2)return;for(int x=x0;x<x1;x+=Max(1,n-1))if(w.Get(x,y0+h/2,Min(1,th-1))==0)return;if(w.Get((x0+x1)/2,y0+h/2,-d)!=0||w.Get((x0+x1)/2,y0,-d)!=0||w.Get((x0+x1)/2,y1,-d)!=0)return;
   if(n>2*t&&Q<3)w.Box(x0+t,y0+foot,0,x1-t,y1-t,th,0);w.Box(x0,y0,-d,x1,y0+Max(1,foot/2),0,W2);void Side(Pen p,int len){int k=Max(1,(int)Round(len/(U*0.85))),r1=h*36/100,r2=h*74/100;for(int x=0;x<len;x++)for(int y=0;y<h;y++){bool post=false;for(int i=0;i<=k;i++){int a0=Sym(len,k,i,t,0);post|=x>=a0&&x<a0+t;}bool bar=y<t||y>=h-t||Q<3&&h>V(20,10,5,9)&&(y>=r1&&y<r1+t||y>=r2&&y<r2+t);if(Q==2&&k>1)post=x==0||x==len-1||(len&1)==1&&x==len/2;byte b=post||bar?W2:y<r1?Q<2?(Min(x,len-1-x)/V(3,2,1,1)&1)==0?W:Like(W):W:Fuell(0,x+300,y,len,h,false,0);if(Q==2&&!post&&!bar&&y>=r1)b=(x+y&1)==0?W:M;if(Q==3)b=y==h-1||(x+y&1)==0?W2:W;if(b!=0)p.Box(x,y0+y,0,x+1,y0+y+1,post&&Q==0?2:1,b);}}
   Side(w.At(x0,0,-d),n);Side(w.At(x0,0,0,1),d);Side(w.At(x1,0,-d,3),d);for(int i=0;i<lid;i++)w.Box(x0-o,y1+i,-d-o+i/2,x1+o,y1+i+1,0,R2);if(Q>2)return;int kk=Max(1,n/B(0.9)),bw=V(3,2,1,1),hb=Min(V(9,5,2,1),y0);for(int i=0;i<=kk;i++){int x=x0+Sym(n,kk,i,bw,0);for(int q=0;q<d;q++){int low=y0-Max(1,hb*(d-q)/d);if(w.Get(x,low,0)!=0)w.Box(x,low,-q-1,x+bw,y0,-q,W2);}}
  }
  // ---- domes ----
  void Kuppel(double x,double z,int y,double r,int k,byte c,double drum=0,byte rib=0,bool tip=true,byte wall=0)
  {
   if(domeK>=0)k=domeK;if(wall==0)wall=S;int cx=X(x),cz=X(z);double rr=Max(1,r*kx*U);Do(5,()=>
   {
    int hd=B(drum);if(hd>0){Drum(g,cx,cz,y,y+hd,rr,Q>2?0:V(8,4,2,1),rr<V(20,10,5,3)?8:0,wall);Drum(g,cx,cz,y+hd-1,y+hd,rr,0,rr<V(20,10,5,3)?8:0,wall);int e=V(2,1,1,0);if(e>0)Drum(g,cx,cz,y+hd-V(4,2,1,1),y+hd,rr+e,V(10,5,3,1),rr<V(20,10,5,3)?8:0,T);if(Q<3&&drum>1){int m=rr>V(48,24,12,6)?3:1;for(int s=0;s<4;s++){var w=g.At(cx,0,cz,s);int nw=V(8,4,2,1),hh=Min(hd-V(8,4,2,1),B(1.4));if(hh<2)continue;int dd=(int)rr;w.Box(-nw/2,y+V(4,2,1,0),-dd-1,nw-nw/2,y+V(4,2,1,0)+hh,-dd+V(3,2,1,1),0);w.Box(-nw/2,y+V(4,2,1,0),-dd+V(3,2,1,1),nw-nw/2,y+V(4,2,1,0)+hh,-dd+V(4,3,2,2),G);}}}
    Haube(cx,cz,y+hd,rr,k,c,rib,tip);
   });if(offen)Auge(cx,cz,y,B(drum),rr,k);
  }
  bool offen=true,himmel;
  static double Bauch(int k,double u){switch(k){case 1:case 4:return Pow(1-u,0.4+0.32*u);case 2:return u<0.3?0.8+0.3*Sin(u/0.3*PI/2):1.1*Pow(1-(u-0.3)/0.7,0.55+0.95*(u-0.3)/0.7);case 5:return Pow(1-u,0.78);default:return Sqrt(Max(0,1-u*u));}}
  void Haube(double cx,double cz,int y0,double r,int k,byte c,byte rib,bool tip,Func<double,double,byte>paint=null)
  {
   double high=k==1?1.2:k==2?1.6:k==3?0.5:k==4?1.15:k==5?1.75:0.95;int h=Max(1,(int)Round(r*high)),thick=V(5,3,2,1),ribs=r>V(60,30,14,9)?16:r>V(24,12,6,5)?12:8;double Rad(int y)=>y<0||y>=h?0:r*Bauch(k,(y+(k==5||k==2?0.3:0.5))/h);int far=(int)Ceiling(r*1.2)+1;for(int y=0;y<h;y++)
   {
    double r1=Max(0.75,Rad(y)),nah=Min(Rad(y+1),y==0?r1:Rad(y-1)),hole=k==4&&Q<3?Min(r1*0.93-V(3,2,1,1),nah*0.93-1.2):Min(r1-thick,nah-1.2);for(int x=(int)Floor(cx)-far;x<=cx+far;x++)for(int z=(int)Floor(cz)-far;z<=cz+far;z++){double dx=x+0.5-cx,dz=z+0.5-cz,d=Sqrt(dx*dx+dz*dz),rad=r1,an=Atan2(dx,-dz)*ribs/(2*PI),f=Abs(an-Round(an));if(k==4&&Q<3)rad*=0.93+0.07*Sqrt(Max(0,Sin(Min(1,f*2)*PI/2+0.001)));if(d>rad||d<=hole)continue;byte b=c;if(paint!=null){byte q=paint(an,(y+0.5)/h);if(q!=0)b=q;}else if(rib!=0&&Q<3&&f*2*PI/ribs*d<V(1,1,1,1)*0.62&&d>1.5)b=rib;else if(rib!=0&&Q<3&&k!=5&&y>=V(6,3,1,1)&&y<V(9,5,2,1)&&r>V(24,12,6,9))b=rib;if(himmel&&Q<2&&d<hole+V(2,1,1,1)){double u=(y+0.5)/h,a1=Abs(f*2*PI/ribs*d);b=u>0.86?(a1<2?D2:C2):u>0.8||u<0.05?C:a1<V(2,1,1,1)?C:Abs(Sin(u*14))*2.2*PI/ribs*r*0.5>a1&&u<0.7?T:L;}g.Set(x,y0+y,z,b);}
   }
   if(tip)Spitze((int)Floor(cx),(int)Floor(cz),y0+h,r);
  }
  void Spitze(int cx,int cz,int y,double r){if(Q==3&&r<2)return;if(Q>1){g.Box(cx,y-1,cz,cx+1,y+(Q==2?r>8?4:2:1),cz+1,M);return;}int h=r>V(32,16,0,0)?V(22,11,0,0):V(12,6,0,0);g.Box(cx-V(1,0,0,0),y-2,cz-V(1,0,0,0),cx+1,y+h,cz+1,M);Drum(g,cx,cz,y+h/5,y+h/5+V(4,2,0,0),V(3,2,0,0),0,0,M);Drum(g,cx,cz,y+h/2,y+h/2+V(3,1,0,0),V(2,1,0,0),0,0,M);int q=V(5,3,0,0);for(int a0=-q;a0<q;a0++)for(int b0=-q;b0<q;b0++){double d=Sqrt(Sq(a0+0.5)+Sq(b0+0.5)),e=Sqrt(Sq(a0+0.5)+Sq(b0+0.5-q*0.4));if(d<=q&&e>q*0.78)g.Box(cx+a0,y+h+q+b0,cz-V(1,0,0,0),cx+a0+1,y+h+q+b0+1,cz+1,M);}}
  // ---- towers ----
  void Kragen(int cx,int cz,int y0,int h,double r,double o,int sides,byte c){int st=V(3,2,1,1);for(int i=0;i<h;i+=st){double u=Min(1,(i+st)/(double)h);Drum(g,cx,cz,y0+i,Min(y0+h,y0+i+st),r+o*Sqrt(u),o+V(6,3,1,1),sides,Q<2&&(i/st&1)==1?Like(c):c);}}
  int Galerie(int cx,int cz,int y,double r,double o,int sides,byte c,bool wood){int h=V(18,9,4,2),rl=V(15,8,3,1),t=V(2,1,1,1);Kragen(cx,cz,y,h,r,o,sides,c);int y1=y+h;Drum(g,cx,cz,y1,y1+V(3,2,1,1),r+o+V(1,1,0,0),0,sides,T);y1+=V(3,2,1,1);double rr=r+o;int far=(int)rr+2;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Off(x+0.5,z+0.5,sides);if(d>rr||d<=rr-t)continue;int s=Abs(x)>Abs(z)?z:x;for(int k=0;k<rl;k++){bool bar=k<t||k>=rl-t||((s+4000)%V(9,5,3,2))<V(2,1,1,1)||Q<2&&((s+k+4000)%3==0);if(bar)g.Set(cx+x,y1+k,cz+z,wood?k>=rl-t?T:W2:T);}}return y1;}
  void Minar(double x,double z,int y0,double wide,double high,int k,int from=-1,double tuer=0)
  {
   int cx=X(x),cz=X(z);double r=Max(1,wide*kx*U/2);int hh=Max(6,(int)Round(B(high)*ky));most=Max(most,y0+hh+B(12));Do(5,()=>
   {
    int t=Q>2?0:V(6,3,1,1);byte c=S;bool stieg=false;var st=new List<(int,double,double,double)>();double min0=V(17,9,99,99)+t;void Halt(int y,double q,double an){st.Add((y,q-t,q,an));stieg=true;}int At(double u)=>y0+(int)Round(hh*u);void Rohr(double a0,double a1,double q,int sides,byte b)=>Drum(g,cx,cz,At(a0),At(a1),Max(0.75,q),q>t*2+2?t:0,sides,b);void Lid(double a0,double q,int sides)=>Drum(g,cx,cz,At(a0)-V(4,2,1,1),At(a0),q,0,sides,c);void Luke(double a0,double q,int sides){if(Q>2)return;for(int s=0;s<4;s++){var w=g.At(cx,0,cz,s);int n=V(6,4,2,1),h=Min(V(20,10,4,2),At(0.12)-y0);int y=At(a0);for(int i=-n/2;i<n-n/2;i++)for(int j=0;j<h;j++)if(Loch(form==0?2:form,n,h,i+n/2,j)){int d=(int)q;while(d>0&&w.Get(i,y+j,-d)==0)d--;w.Box(i,y+j,-d,i+1,y+j+1,-d+V(4,2,1,1),0);if(Q==2)w.Set(i,y+j,-d+1,W2);}}}
    switch(k)
    {
     case 1:
      {Rohr(0,0.2,r*1.25,4,c);Lid(0.2,r*1.25,4);for(int i=0;i<At(0.26)-At(0.2);i++){double u=i/(double)(At(0.26)-At(0.2));Drum(g,cx,cz,At(0.2)+i,At(0.2)+i+1,r*(1.2-0.3*u),0,8,c);}Rohr(0.26,0.78,r*0.86,0,c);if(Q<2)for(int s=0;s<4;s++){var w=g.At(cx,0,cz,s);w.Box(-V(1,0,0,0),At(0.27),-(int)(r*0.86)-1,1,At(0.5),-(int)(r*0.86),T);}int g1=Galerie(cx,cz,At(0.52),r*0.86,Max(1,r*0.55),0,T,false);if(r*0.86>=min0)Halt(g1,r*0.86,PI);int g2=Galerie(cx,cz,At(0.7),r*0.86,Max(1,r*0.55),0,T,false);Drum(g,cx,cz,g2,At(0.8),Max(0.75,r*0.72),0,0,c);int h2=y0+hh-At(0.8);Kragen(cx,cz,At(0.8)-V(4,2,1,1),V(4,2,1,1),r*0.7,r*0.22,0,T);for(int i=0;i<h2;i++)Drum(g,cx,cz,At(0.8)+i,At(0.8)+i+1,Max(0.75,r*0.92*Pow(1-i/(double)h2,0.86)),0,0,D);Spitze(cx,cz,y0+hh,r);break;}
     case 2:
      {int q=Max(1,(int)Round(r)),y1=At(0.76),pt=V(8,4,2,1);Shell(g,cx-q,cz-q,cx+q,cz+q,y0,y1,Max(1,t),c);g.Box(cx-q,y1-V(4,2,1,1),cz-q,cx+q,y1,cz+q,c);for(int s=0;s<4;s++){var w=Face(g,cx-q,cz-q,cx+q,cz+q,s);int n=2*q,e=Max(V(8,4,1,1),n/6);if(Q<3){for(int i=0;i<2;i++){int ya=At(i==0?0.36:0.56),yb=At(i==0?0.53:0.7);for(int xx=e;xx<n-e;xx++)for(int yy=ya;yy<yb;yy++){int p=V(14,8,4,3),a0=Abs((xx-n/2+40*p)%p-p/2),b0=Abs((yy-ya)%(p*3/2)-p*3/4);bool rib=Abs(a0*1.5-b0)<V(2,1,1,1)||xx<e+V(2,1,0,0)||xx>=n-e-V(2,1,0,0)||yy<ya+V(2,1,0,0)||yy>=yb-V(2,1,0,0);if(!rib){w.Box(xx,yy,0,xx+1,yy+1,V(2,1,0,0),0);if(orn==2)w.Set(xx,yy,V(2,1,0,0),D);else if(Q==2)w.Set(xx,yy,0,S3);}}}int wn=Max(2,n/6),wh=wn*2;Oeff(w,n/2-wn/2,n/2-wn/2+wn,At(0.2),At(0.2)+wh,Max(2,t),form==0?5:form,0,3);}if(orn==2)Feld(w,0,y1-V(14,7,3,2),n,y1-V(2,1,0,0),2);Krone(w,n,y1+V(4,2,1,1),2,c,true);w.Box(0,y1,0,n,y1+V(4,2,1,1),V(6,3,1,1),c);}int q2=Max(1,(int)Round(r*0.5)),y2=At(0.92),t2=Max(1,V(4,2,1,1));if(Q<2&&q2-t2>B(1)){st.Add((y1,q2-t2,q2,PI));stieg=true;}Shell(g,cx-q2,cz-q2,cx+q2,cz+q2,y1,y2,stieg?t2:Max(1,t),c);g.Box(cx-q2,y2-V(4,2,1,1),cz-q2,cx+q2,y2,cz+q2,c);for(int s=0;s<4;s++){var w=Face(g,cx-q2,cz-q2,cx+q2,cz+q2,s);if(Q<3)Krone(w,2*q2,y2,2,c,true);int wn=Max(1,q2*2/3);if(Q<3)Oeff(w,q2-wn/2,q2-wn/2+wn,y1+V(14,7,3,2),Min(y2-V(6,3,1,1),y1+V(14,7,3,2)+wn*2),Max(2,t),form==0?5:form,0,4);}Haube(cx,cz,y2,q2*0.82,domeK>=0?domeK:0,c,0,false);int yb2=y2+(int)(q2*0.8);int rod=V(26,13,6,3);g.Box(cx-V(1,0,0,0),yb2-1,cz-V(1,0,0,0),cx+1,yb2+rod,cz+1,M);if(Q<3)for(int i=0;i<3;i++)Drum(g,cx+(Q>1?0.5:0),cz+(Q>1?0.5:0),yb2+V(2,1,1,0)+i*V(8,4,2,1),yb2+V(2,1,1,0)+i*V(8,4,2,1)+V(5,3,1,1),Vd(3.4-i*0.7,2-i*0.4,0.8,0.5),0,0,M);break;}
     case 3:
      {Rohr(0,0.36,r,4,c);Lid(0.36,r,4);Luke(0.2,r,4);int g1=Galerie(cx,cz,At(0.36)-V(18,9,4,2),r,r*0.32,4,S2,false);Drum(g,cx,cz,g1-1,At(0.64),r*0.8,r*0.8>2*t+2?t:0,8,c);if(r*0.8>=min0)Halt(g1,r*0.8,PI);Luke(0.5,r,8);int g2=Galerie(cx,cz,At(0.64)-V(18,9,4,2),r*0.8,r*0.36,8,S2,false);bool h2=stieg&&r*0.6>=min0;if(h2)Halt(g2,r*0.6,PI/2);Drum(g,cx,cz,g2-1,At(0.82),r*0.6,h2?t:0,0,orn==2?D:c);int g3=Galerie(cx,cz,At(0.82)-V(18,9,4,2),r*0.6,r*0.34,0,S2,false);int yc=At(0.92);if(Q<3){Drum(g,cx,cz,g3,yc,Max(1,r*0.18),0,0,c);for(int i=0;i<8;i++){double an=(i+0.5)*PI/4;int px=cx+(int)Round(Sin(an)*r*0.42),pz=cz+(int)Round(Cos(an)*r*0.42),pt=V(3,2,1,1);g.Box(px-pt/2,g3-1,pz-pt/2,px-pt/2+pt,yc,pz-pt/2+pt,c);}}else Drum(g,cx,cz,g3,yc,Max(1,r*0.5),0,0,c);Drum(g,cx,cz,yc,yc+V(4,2,1,1),r*0.62,0,0,S2);Haube(cx,cz,yc+V(4,2,1,1),Max(1,r*0.5),2,c,0,true);break;}
     case 4:
      {int m=V(6,5,4,2),rows=Max(2,hh/B(3));for(int i=0;i<hh;i++){double u=i/(double)hh,q=r*(1-0.42*u);int k2=Max(1,(int)Round(q));Shell(g,cx-k2,cz-k2,cx+k2,cz+k2,y0+i,y0+i+1,Min(k2,Max(2,t)),c);}int top=Max(1,(int)Round(r*0.58));g.Box(cx-top,y0+hh-1,cz-top,cx+top,y0+hh,cz+top,c);if(Q<3)for(int j=1;j<=rows;j++){int y=y0+(int)(hh*(j-0.3)/rows);double q=r*(1-0.42*(y-y0)/(double)hh);int k2=(int)Round(q),b=V(4,2,1,1),l=V(8,4,1,1),cnt=Max(1,2*k2/V(16,8,4,3));for(int s=0;s<4;s++){var w=Face(g,cx-k2,cz-k2,cx+k2,cz+k2,s);for(int i=0;i<=cnt;i++){int xx=Sym(2*k2,cnt,i,b,V(6,3,1,1));w.Box(xx,y,-l,xx+b,y+b,V(4,2,1,1),W);}}}Haube(cx,cz,y0+hh,top*0.9,5,c,0,false);break;}
     case 5:
      {Rohr(0,0.86,r,0,c);int far=(int)r+2;for(int xx=-far;xx<far;xx++)for(int zz=-far;zz<far;zz++){double d=Sqrt(Sq(xx+0.5)+Sq(zz+0.5));if(d>r||d<=r-1.2)continue;double an=Atan2(xx+0.5,-zz-0.5)/(2*PI)*Max(4,Round(2*PI*r/V(16,8,4,3)));int p=V(16,8,4,3);for(int y=At(0.06);y<At(0.84);y++){double v=(y-y0)/(double)p,a0=Abs(an+v-Round(an+v)),b0=Abs(an-v-Round(an-v));byte b=a0<0.13||b0<0.13?T:a0+b0>0.72?D:D2;if(Q==3)b=((int)Floor(an*2+v*2)&1)==0?D:T;if(g.Get(cx+xx,y,cz+zz)!=0)g.Set(cx+xx,y,cz+zz,b);}}int g1=Galerie(cx,cz,At(0.8),r,Max(1,r*0.5),0,T,true);if(r*0.7>=min0)Halt(g1,r*0.7,PI);Drum(g,cx,cz,g1-1,At(0.92),Max(0.75,r*0.7),stieg?t:0,0,D);Haube(cx,cz,At(0.92),Max(1,r*0.85),domeK>=0?domeK:1,D,0,true);break;}
     case 6:
      {int n=4;for(int i=0;i<n;i++){int q=Max(1,(int)Round(r*(1-i*0.2))),ya=At(i/(double)n*0.94),yb=At((i+1)/(double)n*0.94),o=V(5,3,1,1);Shell(g,cx-q,cz-q,cx+q,cz+q,ya,yb,Max(1,t),c);g.Box(cx-q,yb-V(4,2,1,1),cz-q,cx+q,yb,cz+q,c);if(Q<3)for(int j=1;j<=o;j++)Shell(g,cx-q-j,cz-q-j,cx+q+j,cz+q+j,yb-o+j-1,yb-o+j,j+1,S2);if(Q<3)for(int s=0;s<4;s++){var w=Face(g,cx-q,cz-q,cx+q,cz+q,s);int wn=Max(1,q/2),y=ya+(yb-ya)/3;Oeff(w,q-wn/2,q-wn/2+wn,y,Min(yb-o-V(3,2,1,1),y+Max(2,wn*5/2)),Max(2,t),form==0?8:form,0,i);}}Haube(cx,cz,At(0.94),Max(1,r*0.34),domeK>=0?domeK:0,D,0,true);break;}
     default:
      {Rohr(0,0.4,r,0,c);Lid(0.4,r,0);int g1=Galerie(cx,cz,At(0.4)-V(6,3,1,1),r,r*0.24+V(4,2,1,1),0,S2,true);Drum(g,cx,cz,g1-1,At(0.72),r*0.8,r*0.8>2*t+2?t:0,0,c);if(r*0.8>=min0)Halt(g1,r*0.8,PI);int hk=V(16,8,3,2);Kragen(cx,cz,At(0.72),hk,r*0.8,r*0.22+V(2,1,0,0),0,S2);Drum(g,cx,cz,At(0.72)+hk-V(3,2,1,1),At(0.72)+hk,r,0,0,S2);Drum(g,cx,cz,At(0.72)+hk,At(0.86),r*0.6,0,0,c);Luke(0.22,r,0);Luke(0.56,r,0);Haube(cx,cz,At(0.86),r*0.72,domeK>=0?domeK:2,D,0,true);break;}
    }
    if(stieg&&Q<2&&roomsK<3)Do(6,()=>{int ya=from>=0?from:y0;if(y0==0){Drum(g,cx,cz,0,Slab,r-t+1,0,k==2||k==3?4:0,Fl);ya=Slab;}if(from>=0)st.Insert(0,(y0,Min(r-t,B(1.6)),r,tuer));Turmstieg(cx,cz,ya,st.ToArray());if(from<0){double q0=k==1?r*1.25:r;int hw=B(0.6),hh=B(2.2);for(double q=q0+3;q>q0-t-3;q-=0.5)for(double a0=-hw;a0<hw;a0+=0.5){int px=(int)Floor(cx+Sin(tuer)*q+Cos(tuer)*(a0+0.25)),pz=(int)Floor(cz-Cos(tuer)*q+Sin(tuer)*(a0+0.25));for(int yy=0;yy<hh-(int)(Abs(a0+0.25)*0.7);yy++)g.Set(px,ya+yy,pz,0);}}});if(y0==0&&Q<3&&!(stieg&&Q<2&&roomsK<3)){var w=g.At(cx,0,cz);int n=Max(2,V(14,7,3,2)),h=B(2),d=(int)Ceiling(r)+2;while(d>0&&w.Get(0,B(1),-d)==0)d--;Oeff(w.At(0,0,-d),-n/2,n-n/2,Slab,Slab+h,Max(3,t),form,6,5);}
   });
  }
  void Fang(double x,double z,double wide,double high,int k,int from=-1)
  {
   int cx=X(x),cz=X(z),hw=Max(1,B(wide/2));Do(5,()=>
   {
    int y0=from>=0?from:Hoch(cx,cz)-1,y1=y0+Max(4,(int)Round(B(high)*ky)),ys=y1-(y1-y0)*45/100,t=V(6,3,1,1);byte dk=Ma("Slate");if(k==2){Drum(g,cx,cz,y0,y1,hw,0,8,S);for(int s=0;s<8;s++){if(Q>2&&s%2==1)continue;for(int a0=-hw;a0<hw;a0++)for(int y=ys;y<y1-V(4,2,1,1);y++){double an=s*PI/4,l=hw*0.414;if(Abs(a0+0.5)>l-V(2,1,0,0)||((a0+400)%V(6,3,2,2))<V(2,1,1,1))continue;for(int d=0;d<V(5,3,1,1);d++){double q=hw-0.5-d;int px=(int)Floor(cx+Sin(an)*q+Cos(an)*(a0+0.5)),pz=(int)Floor(cz-Cos(an)*q+Sin(an)*(a0+0.5));if(g.Get(px,y,pz)!=0)g.Set(px,y,pz,d==V(5,3,1,1)-1?dk:(byte)0);}}}}
    else{g.Box(cx-hw,y0,cz-hw,cx+hw,y1,cz+hw,S);for(int s=0;s<(k==1?1:4);s++){var w=Face(g,cx-hw,cz-hw,cx+hw,cz+hw,s);int n=2*hw,rb=V(4,2,1,1),c=Max(1,(n-rb)/V(12,6,3,2));for(int i=0;i<c;i++){int a=Sym(n,c,i,rb,0)+rb,b=Sym(n,c,i+1,rb,0);if(b>a){for(int xx=a;xx<b;xx++)for(int y=ys;y<y1-V(5,3,1,1);y++)if(Loch(form==5||form==7?2:form,b-a,y1-V(5,3,1,1)-ys,xx-a,y-ys)){w.Box(xx,y,0,xx+1,y+1,Max(1,t),0);w.Set(xx,y,Q>1?0:t,dk);}}}if(Q<3)w.Box(0,ys-V(5,3,1,1),-V(1,1,0,0),n,ys-V(3,2,0,0),0,T);}}
    int o=V(3,2,1,0);if(k==2)Drum(g,cx,cz,y1,y1+V(4,2,1,1),hw+o,0,8,T);else g.Box(cx-hw-o,y1,cz-hw-o,cx+hw+o,y1+V(4,2,1,1),cz+hw+o,T);if(Q<2&&k!=2)foreach(double u in new[]{0.3,0.62})for(int s=0;s<4;s++){var w=Face(g,cx-hw,cz-hw,cx+hw,cz+hw,s);int y=y0+(int)((y1-y0)*u);foreach(int xx in new[]{hw/2,2*hw-hw/2-2})w.Box(xx,y,-V(7,4,1,1),xx+2,y+2,1,W);}
   });
  }
  // ---- the east from inside: ceilings open under domes, halls for prayer, stairs in towers, cells ----
  void Auge(int cx,int cz,int y,int hd,double r,int k=0)=>Do(6,()=>
  {
   if(Q>1||roomsK>2)return;int lo=y-V(16,8,4,2);double ri=r-V(9,5,2,1);int far=(int)ri+1;if(ri<V(9,5,2,1))return;foreach(int e in new[]{0,far/2})if(g.Get(cx+e,lo,cz)!=0)return;while(lo<y&&g.Get(cx,lo,cz)==0)lo++;
   int top=y+Max(0,hd),lid=k==2?V(4,2,1,1):0;double rl=Min(ri,r*0.8-V(8,5,2,1));for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d2=Sq(x+0.5)+Sq(z+0.5);if(d2<ri*ri)g.Box(cx+x,lo,cz+z,cx+x+1,top-lid,cz+z+1,0);if(lid>0&&rl>0&&d2<rl*rl)g.Box(cx+x,lo,cz+z,cx+x+1,top,cz+z+1,0);}augen.Add((cx-far,cz-far,cx+far,cz+far,y));if(ri>V(14,7,4,2))Drum(g,cx,cz,lo-V(2,1,1,1),lo,ri+V(3,2,1,1),V(4,2,1,1),0,T);
  });
  void Leuchter(int cx,int cz,int y,double r)=>Do(7,()=>
  {
   if(Q>1||!inside)return;int t=V(2,1,1,1),k=Max(6,(int)Round(r*6.3/V(13,7,4,2))),l=(int)r-1;Drum(g,cx,cz,y,y+t,r,t+0.6,0,M);if(r>V(34,17,9,9))Drum(g,cx,cz,y,y+t,r*0.55,t+0.6,0,M);g.Box(cx-l,y,cz,cx+l,y+1,cz+1,M);g.Box(cx,y,cz-l,cx+1,y+1,cz+l,M);
   foreach(double q in new[]{r,r*0.55})if(q==r||r>V(34,17,9,9))for(int i=0;i<k;i++){double an=i*2*PI/k;int px=(int)Floor(cx+Sin(an)*(q-1)),pz=(int)Floor(cz+Cos(an)*(q-1));g.Box(px-V(1,0,0,0),y+t,pz-V(1,0,0,0),px+1,y+t+V(4,2,1,1),pz+1,Lt);}
   for(int yy=y+1;yy<most+B(6)&&g.Get(cx,yy,cz)==0;yy++)g.Set(cx,yy,cz,M);for(int q=0;q<l;q++)foreach(var(a0,b0)in new[]{(1,0),(-1,0),(0,1),(0,-1)})for(int v=1;v<3;v++)if(g.Get(cx+a0*(l-q),y+q+v,cz+b0*(l-q))==0)g.Set(cx+a0*(l-q),y+q+v,cz+b0*(l-q),M);
  });
  void Betsaal(Mass m,int s,bool kanzel=true,bool nische=true)=>Do(6,()=>
  {
   if(Q>1||roomsK>2)return;var w=Of(m,s);int n=m.Long(s),dp=m.Long(s+1),th=m.th,y=m.ys[0],c=n/2,ht=m.Y1-Slab-y,reihe=B(1.25),matte=B(0.8),l=V(2,1,1,1),hin=V(3,2,1,1);byte c1=C,c2=C2;
   if(inside)for(int x=th;x<n-th;x++)for(int z=th;z<dp-th;z++){if(w.Get(x,y,z)!=0||w.Get(x,y-1,z)!=Fl)continue;int r=(z-th)%reihe,u=((x-c)%matte+matte)%matte;w.Set(x,y-1,z,r<l?c2:u<1?D2:c1);}
   if(!nische)return;int nw=B(1.4),nh=Min(B(3),ht-B(0.6)),f=V(8,4,1,1),a0=c-nw/2;w.Box(a0-f,y,hin,a0+nw+f,y+nh+f,th,S);for(int x=-f;x<nw+f;x++)for(int yy=0;yy<nh+f;yy++){if(Loch(form==0?3:form,nw,nh,x,yy)){w.Box(a0+x,y+yy,hin+1,a0+x+1,y+yy+1,th,0);w.Set(a0+x,y+yy,hin,Mosaik(x+640,yy));}else w.Box(a0+x,y+yy,th,a0+x+1,y+yy+1,th+l,x<l-f||x>=nw+f-l||yy>=nh+f-l?T:orn==2?Mosaik(x+640,yy):D);}
   int k=6,rise=V(8,4,2,1),wd=B(0.95),x0=a0+nw+f+B(1.1),tp=B(0.9),yt=y+k*rise;if(!kanzel||n-th-x0<B(1.6)||dp<B(9))return;for(int i=0;i<=k;i++){int za=i==k?th:th+tp+(k-1-i)*rise,zb=i==k?th+tp:za+rise,yy=y+Min(k,i+1)*rise;w.Box(x0,y,za,x0+wd,yy,zb,W);foreach(int e in new[]{x0,x0+wd-l}){w.Box(e,yy,za,e+l,yy+V(8,4,1,1),zb,W2);w.Box(e,y,za,e+l,yy,zb,W2);}}
   foreach(int e in new[]{x0,x0+wd-l}){foreach(int z in new[]{th,th+tp-l})w.Box(e,yt,z,e+l,yt+B(1.9),z+l,W2);w.Box(e,y,th+tp+k*rise-l,e+l,y+B(2.2),th+tp+k*rise,W2);}w.Box(x0,y+B(2.05),th+tp+k*rise-l,x0+wd,y+B(2.35),th+tp+k*rise,W2);w.Box(x0-1,yt+B(1.9),th,x0+wd+1,yt+B(1.9)+V(4,2,1,1),th+tp+1,W2);w.Where(x0+wd/2,th+tp/2,out int hx,out int hz);Haube(hx-shift,hz,yt+B(1.9)+V(4,2,1,1),B(0.42),5,D,0,false);
  });
  void Pfeiler(Mass m,double step,double wide)=>Do(6,()=>
  {
   if(Q>1||roomsK>2)return;int y=m.ys[0],y1=m.Y1-Slab,pw=B(wide),ix=m.x1-m.x0-2*m.th,iz=m.z1-m.z0-2*m.th,nx=Max(2,(int)Round(ix/(step*U))),nz=Max(2,(int)Round(iz/(step*U)));for(int j=1;j<nz;j++){int z=m.z0+m.th+Edge(iz,nz,j)-pw/2;for(int i=0;i<=nx;i++){int c=m.x0+m.th+Edge(ix,nx,i);if(i>0&&i<nx)g.Box(c-pw/2,y,z,c-pw/2+pw,y1,z+pw,S);if(i==nx)break;int c1=m.x0+m.th+Edge(ix,nx,i+1),a0=i==0?c:c-pw/2+pw,b0=i==nx-1?c1:c1-pw/2;double half=(b0-a0)/2.0;for(int x=a0;x<b0;x++){double u=1-Abs(x+0.5-a0-half)/half;g.Box(x,y1-B(0.4)-(int)(half*1.5*(1-Pow(u,0.55))),z+V(2,1,0,0),x+1,y1,z+pw-V(2,1,0,0),S);}}}
  });
  void Turmstieg(int cx,int cz,int ya,params(int y,double unten,double oben,double an)[]to)
  {
   // one flight goes on where the other ends, so that nobody knocks the head; the last landing lies at the last door, the others are reached over a ring of floor or have the door where the landing is
   if(Q>1||roomsK>2||to.Length==0)return;int t=V(12,6,3,1),hw=B(0.55),hh=B(2.05),rise=V(8,4,2,1),all0=0,y0=ya;foreach(var q in to){all0+=(int)Ceiling((q.y-y0)/(double)rise)+2;y0=q.y;}double b=to[to.Length-1].an-(all0-1)*PI/6;foreach(var(y,ri,ro,an)in to)
   {
    int rs=(int)Min(ri-V(12,6,3,2),B(1.9)),m=(int)Ceiling((y-ya)/(double)rise);bool ring=rs>=B(1);if(!ring)rs=(int)Min(ri-1,B(1.9));if(rs<B(1))return;for(int x=-rs;x<rs;x++)for(int z=-rs;z<rs;z++)if(Sq(x+0.5)+Sq(z+0.5)<rs*rs)for(int yy=ya+B(2);yy<y-Slab-1;yy++)if(g.Get(cx+x,yy,cz+z)!=0)g.Set(cx+x,yy,cz+z,0);
    double c=b+(m+1)*PI/6,tuer=ring?an:c;Dreh(cx,cz,rs,b,1,ya,y,false);b+=(m+2)*PI/6;if(ro>0)for(double q=ro+3;q>ro-t;q-=0.5)for(double a0=-hw;a0<hw;a0+=0.5){int px=(int)Floor(cx+Sin(tuer)*q+Cos(tuer)*(a0+0.25)),pz=(int)Floor(cz-Cos(tuer)*q+Sin(tuer)*(a0+0.25));if(Sq(px+0.5-cx)+Sq(pz+0.5-cz)>Sq(rs))for(int yy=0;yy<hh-(int)(Abs(a0+0.25)*0.6);yy++)g.Set(px,y+yy,pz,0);if(g.Get(px,y-1,pz)==0&&q<ro+1)g.Set(px,y-1,pz,S);}ya=y;
   }
  }
  void Zellen(Mass m,int s,double wide,double step,double from,double to,string uses,bool ends=true,bool tor=false)=>Do(6,()=>
  {
   if(Q>1||roomsK>2)return;var w=Of(m,s);int n=m.Long(s),dp=m.Long(s+1),a0=(int)Round(n*from),len=(int)Round(n*(to-from)),wn=Max(1,B(wide)),k=Max(1,(int)Floor((len-B(0.4))/Max(wn+1.0,step*kx*U))),y=m.ys[0],y1=m.ys[1]-Slab,t=V(5,3,1,1),hw=B(0.55),e1=y+B(1);int At(int i)=>2*i+1==k?(len-wn)/2:2*i+1>k?len-wn-At(k-1-i):(int)Round((2*i+1)*len/(2.0*k)-wn/2.0);int Mitte(int i)=>i<=0?a0+At(0)-B(0.45):i>=k?a0+At(k-1)+wn+B(0.45):a0+(At(i-1)+wn+At(i))/2;
   for(int i=ends?0:1;i<=(ends?k:k-1);i++){int x=Mitte(i)-t/2;for(int xx=x;xx<x+t;xx++)for(int z=m.th;z<dp-m.th;z++){int e=y;while(e<y1&&w.Get(xx,e,z)==0)e++;if(e>y)w.Box(xx,y,z,xx+1,e,z+1,S);}}
   // what is left of every cell beside gates and portals; one without a way in gets a door to the front or, if there is no room for it, to the next cell
   var cells=new List<(int a,int b,int i)>();for(int i=0;i<k;i++){int x0=Mitte(i)+t-t/2,x1=Mitte(i+1)-t/2,r0=x0;for(int x=x0;x<=x1;x++)if(x==x1||w.Get(x,e1,dp/2)!=0){if(x-r0>=B(0.8)&&w.Get((r0+x)/2,y+B(4.2),1)!=0&&!(tor&&Abs((r0+x)/2-n/2)<B(1.6)))cells.Add((r0,x,i));r0=x+1;}}
   foreach(var(a,b,i)in cells)
   {
    bool Vorn(int x){foreach(double q in new[]{0.1,0.5,0.9})if(w.Get(x,e1,-B(q))!=0)return false;return true;}int run=0,tw=-1,at=-1;for(int x=a;x<b;x++){run=w.Get(x,e1,1)==0&&Vorn(x)?run+1:0;if(run>=B(0.8))at=x-run/2;}
    if(at<0)for(int x=a+hw+1;x<b-hw;x++)if(Vorn(x-hw-1)&&Vorn(x)&&Vorn(x+hw+1)&&w.Get(x,e1,m.th+1)==0&&(tw<0||Abs(2*x-a-b)<Abs(2*tw-a-b)))tw=x;
    if(tw>=0){w.Box(tw-hw,y,0,tw+hw,y+B(2.1),m.th,0);at=tw;}if(at>=0){Way(w,at,y);continue;}
    foreach(int g0 in new[]{Mitte(i)-t/2,Mitte(i+1)-t/2}){bool links=g0<a;if((links?a-g0-t:g0-b)>2||w.Get(links?g0-B(0.4):g0+t+B(0.4),e1,dp/2)!=0)continue;w.Box(g0,y,dp/2-hw,g0+t,y+B(2.1),dp/2+hw,0);foreach(double d in new[]{-0.8,0,0.8}){w.Where(g0+B(d),dp/2,out int wx,out int wz);ways.Add((wx,wz,y));}break;}
   }
   if(inside)foreach(var(a,b,i)in cells)if(b-a>B(1.2)){w.Where(a,m.th+V(3,2,1,1),out int ax,out int az);w.Where(b-1,dp-m.th-1,out int bx,out int bz);Stellen(Min(ax,bx)-shift,Min(az,bz),Max(ax,bx)+1-shift,Max(az,bz)+1,y,y1-y,uses[(i+s+seed)%uses.Length],i*5+s*31);}
  });
  void Stuben(Mass m,int s,int lev,double from,double to,int mid,string uses)
  {
   var w=Of(m,s);int n=m.Long(s),dp=m.Long(s+1),y=m.ys[lev],y1=m.ys[lev+1]-Slab,t=V(5,3,1,1),cd=m.th+B(1.5),hw=B(0.5);void Mauer(int x0,int x1,int z0,int z1){for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){int e=y;while(e<y1&&w.Get(x,e,z)==0)e++;if(e>y)w.Box(x,y,z,x+1,e,z+1,S);}}
   foreach(var(h0,h1)in new[]{(Max(m.th,(int)(n*from)),n/2-mid),(n/2+mid,Min(n-m.th,(int)(n*to)))})
   {
    int len=h1-h0,k=Max(1,(int)Round(len/(3.3*U)));if(len<B(2))continue;int Ecke(int i)=>Clamp(h0+Edge(len,k,i)-t/2,h0,h1-t);Mauer(h0,h1,cd,cd+t);for(int i=0;i<=k;i++)Mauer(Ecke(i),Ecke(i)+t,cd,dp-m.th);
    for(int i=0;i<k;i++){int c=(Ecke(i)+t+Ecke(i+1))/2;w.Box(c-hw,y,cd,c+hw,y+B(2.1),cd+t,0);foreach(double d in new[]{-0.6,0.2,1}){w.Where(c,cd+B(d),out int wx,out int wz);ways.Add((wx,wz,y));}if(!inside)continue;w.Where(Ecke(i)+t,cd+t,out int ax,out int az);w.Where(Ecke(i+1)-1,dp-m.th-1,out int bx,out int bz);Stellen(Min(ax,bx)-shift,Min(az,bz),Max(ax,bx)+1-shift,Max(az,bz)+1,y,y1-y,uses[(i+s+lev+seed)%uses.Length],i*7+s*19+lev*5);}
   }
  }
  void Schale(Pen w,int x,int y){int e=V(6,3,1,1),d=V(10,5,2,1),h=V(11,6,2,1);if(!Frei(w,x-e,x+e,0,d,y,B(1)))return;w.Box(x-e,y,0,x+e,y+h,d,T);w.Box(x-e+V(2,1,0,0),y+h-V(3,1,0,0),V(2,1,0,0),x+e-V(2,1,0,0),y+h,d-V(2,1,0,0),0);w.Box(x-e+V(2,1,0,0),y+h-V(3,1,0,0),V(2,1,0,0),x+e-V(2,1,0,0),y+h-V(1,0,0,0),d-V(2,1,0,0),Wa);w.Box(x-1,y+h+V(4,2,0,0),0,x+1,y+h+V(6,3,1,1),V(3,2,1,1),M);}
  void Zwischen(int x0,int z0,int x1,int z1,int y,int y1,byte c){for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++)for(int yy=y;yy<y1&&g.Get(x,yy,z)==0;yy++)g.Set(x,yy,z,c);}
  void Durch(int cx,int cz,bool ax,double wide,double high,int y,int th){int n=B(wide),h=B(high);for(int u=0;u<n;u++)for(int v=0;v<h;v++)if(Loch(form==0?3:form,n,h,u,v)){int p=u-n/2;if(ax)g.Box(cx+p,y+v,cz-th,cx+p+1,y+v+1,cz+th,0);else g.Box(cx-th,y+v,cz+p,cx+th,y+v+1,cz+p+1,0);}foreach(int d in new[]{-B(0.8),0,B(0.8)})ways.Add((cx+(ax?0:d)+shift,cz+(ax?d:0),y));}
 }
}
