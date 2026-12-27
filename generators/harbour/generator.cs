using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class HarbourGenerator:IShapeGenerator
{
 public string Name=>"Harbour";
 public string DisplayName=>Lang.L("Harbour","Порт");
 public string Description=>Lang.L("Harbour buildings and what stands by the water, 25 kinds: a crane with a treadwheel, a crane gate between two towers, a fish hall with a terrace, the harbour master's house, a row of gabled warehouses, fishermen's cabins on stilts, a village on stilts, a boathouse, a hull on a slipway, a wreck, a wooden pier, a stone quay, a breakwater with a beacon, a pleasure pier, a landing stage with yachts, a container crane, a ferry landing, a sea fort on legs, a beach bar, beach huts, a lifeguard tower, a tavern in a ship's hull, racks for nets and fish, a lock and boats on the shore. Length, storeys, roofs, railings, goods, boats, lamps and words on the sign can be changed; in full size there are rooms, lofts and stairs inside.","Портовые постройки и всё, что стоит у воды, 25 видов: кран с ходовым колесом, портовые ворота-кран между двумя башнями, рыбный ряд с террасой, дом начальника порта, ряд складов со щипцами, рыбацкие домики на сваях, свайная деревня, лодочный сарай, корпус на стапеле, обломки корабля, деревянный причал, каменная набережная, мол с маячком, увеселительный пирс, понтоны с яхтами, контейнерный кран, паромная пристань, морской форт на опорах, пляжный бар, пляжные кабинки, вышка спасателей, таверна в корпусе корабля, вешала для сетей и рыбы, шлюз и лодки на берегу. Меняются длина, этажи, крыши, перила, грузы, лодки, фонари и надпись на вывеске; в полный рост внутри есть комнаты, чердаки и лестницы.");

 static readonly string[]Kinds={
  "Crane|Crane with a treadwheel|Кран с ходовым колесом","Tower|Crane gate between two towers|Портовые ворота-кран","Fish|Fish hall with a terrace|Рыбный ряд с террасой","Master|Harbour master's house|Дом начальника порта","Stores|Row of gabled warehouses|Ряд складов со щипцами","Cabins|Fishermen's cabins on stilts|Рыбацкие домики на сваях","Village|Village on stilts|Свайная деревня","Boathouse|Boathouse|Лодочный сарай","Slip|Hull on a slipway|Корпус корабля на стапеле","Wreck|Wreck|Обломки корабля",
  "Pier|Wooden pier|Деревянный причал","Quay|Stone quay|Каменная набережная","Mole|Breakwater with a beacon|Мол с маячком","Pleasure|Pleasure pier|Увеселительный пирс","Marina|Landing stage with yachts|Понтоны с яхтами","Gantry|Container crane|Контейнерный кран","Ferry|Ferry landing|Паромная пристань","Fort|Sea fort on legs|Морской форт на опорах","Bar|Beach bar|Пляжный бар","Huts|Beach huts|Пляжные кабинки",
  "Guard|Lifeguard tower|Вышка спасателей","Tavern|Tavern in a ship's hull|Таверна в корпусе корабля","Racks|Racks for nets and fish|Вешала для сетей и рыбы","Lock|Lock with gates|Шлюз с воротами","Boats|Boats on the shore|Лодки на берегу"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Roofs={"Auto|As the kind has it|Как у вида","Gable|Two slopes|Двускатная","Broken|Broken slopes|Ломаная","Hip|Hipped|Вальмовая","Half|Half-hipped|Полувальмовая","Vault|Vault|Полукруглая","Shed|One slope|Односкатная"};
 static readonly string[]Tiles0={"Auto|As the kind has it|Как у вида","Tiles|Tiles|Черепица","Seams|Metal with seams|Металл с фальцем","Thatch|Thatch|Солома","Waves|Corrugated sheet|Волнистый лист","Shingles|Wooden shingles|Дранка","Smooth|Smooth|Гладкая"};
 static readonly string[]Skins={"Auto|As the kind has it|Как у вида","Plain|Smooth|Гладкие","Lying|Lying boards|Доски вдоль","Batten|Boards with battens|Доски с нащельниками","Planks|Upright planks|Вертикальные доски","Bricks|Mixed bricks|Пёстрый кирпич","Stones|Patches of stone|Пёстрый камень","Blocks|Cut stone|Тёсаный камень","Logs|Logs|Брёвна","Worn|Plaster falling off|Осыпавшаяся штукатурка","Plinth|Stone below|Каменный низ","Metal|Corrugated metal|Профлист","Shingles|Shingles|Чешуя из дранки"};
 static readonly int[]SkinNo={0,0,1,2,3,4,6,7,8,12,16,11,10};
 static readonly string[]Frames={"Auto|As the kind has it|Как у вида","None|None|Нет","Posts|Posts and rails|Стойки и перекладины","Corner|Braces at the corners|Раскосы по углам","All|Braces everywhere|Раскосы везде","Crosses|Crosses|Кресты"};
 static readonly string[]Rails={"Auto|As the kind has it|Как у вида","Bars|Bars|Прутья","Glass|Glass|Стекло","Wall|A low wall|Стенка","Wires|Wires|Тросы","Cross|Wooden crosses|Деревянные кресты","Balusters|Balusters|Балясины","Boards|Boards|Доски","Rope|Rope|Канат"};
 static readonly string[]Loads={"Auto|As the kind has it|Как у вида","None|None|Нет","Some|Some|Немного","Much|Much|Много"};
 static readonly string[]YesNo={"Auto|As the kind has it|Как у вида","Yes|Yes|Да","No|No|Нет"};
 static readonly string[]Shades={"Auto|As the kind has it|Как у вида","None|None|Нет","Shutters|Shutters|Ставни","Awnings|Striped awnings|Полосатые маркизы"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Grounds={"None|Nothing|Ничего","Water|Water|Вода","Paved|Paved|Мощёная площадка"};
 static readonly string[]Insides={"All|Rooms with furniture|Комнаты с мебелью","Rooms|Rooms without furniture|Комнаты без мебели","Floors|Only floors and stairs|Только этажи и лестницы","Empty|Empty|Пусто"};
 const string Stones="Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Cypress Aged Plaster DaubLight DaubTan DaubYellow DaubOrange Granite GraniteCobble GraniteBricks Andesite AndesiteBricks AndesiteCobble Limestone LimeBricks LimeCobble Sandstone SandBricks Chalk ChalkBricks Phyllite PhylliteBricks Shale Basalt Suevite RedBrick OrangeBrick TanBrick BrownBrick CreamBrick Clinker Steel Iron Lead PaintRed PaintOrange PaintYellow PaintGreen PaintTeal PaintBlue PaintWhite PaintGrey PaintBlack";
 const string Covers="Auto TileGray TileRed TileOrange TileBrown TileBlack TileTan TileFire TileCopper Slate Shale Lead Steel OldCopper Kimberlite Hay Oak Larch Walnut Aged PaintTeal PaintRed PaintBlue PaintGreen PaintGrey PaintWhite";
 const string Woods="Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Cypress Aged Plaster PaintWhite";
 const string Paints="Auto PaintRed PaintOrange PaintYellow PaintGreen PaintTeal PaintBlue PaintWhite PaintBlack TileRed DaubOrange DaubGreen DaubYellow Plaster Andesite";
 const string Metals="Auto Iron Lead Steel BlackBronze OldCopper Copper PaintWhite PaintRed PaintYellow PaintBlue PaintGrey";
 const string Glasses="Auto Glass Quartz VintageGlass SmokyGlass BlueGlass GreenGlass BrownGlass YellowGlass";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size of the plan, %","Размер плана, %",100,70,160),Slider("parts","Houses, spans, boats in a row (0: as the kind)","Домов, пролётов, лодок в ряд (0 — как у вида)",0,0,9),Slider("storeys","Storeys (0: as the kind)","Этажей (0 — как у вида)",0,0,6),Slider("high","Height of the storeys, % (doors stay above a man's height)","Высота этажей, % (двери не ниже роста игрока)",100,80,160),
  Menu("roof","Roof","Крыша",Roofs),Slider("pitch","Steepness of the roof, %","Крутизна крыши, %",100,50,200),Slider("eaves","Eaves, %","Свес крыши, %",100,0,250),Menu("tiles","Covering of the roof","Покрытие крыши",Tiles0),Menu("skin","Surface of the walls","Поверхность стен",Skins),Menu("beams","Timber frame on the walls","Балки на стенах",Frames),Menu("shade","Shutters and awnings","Ставни и маркизы",Shades),Menu("rail","Railings","Перила",Rails),Menu("doors","Doors","Двери и ворота",Doors0),
  Menu("load","Crates, barrels, nets","Ящики, бочки, сети",Loads),Menu("boats","Boats","Лодки",YesNo),Menu("lamps","Lamps","Фонари",YesNo),Menu("flags","Flags","Флаги",YesNo),new ShapeParameter{Id="text",Label=Lang.L("Words on the sign","Надпись на вывеске"),Type=ParameterType.TextInput,Default=""},Menu("ground","Below","Внизу",Grounds),Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("wall","Walls","Стены",Some(Stones)),Menu("wall2","Stone","Камень",Some(Stones)),Menu("trim","Trim","Отделка",Some(Stones)),Menu("cover","Roof material","Материал крыши",Some(Covers)),Menu("wood","Boards","Доски",Some(Woods)),Menu("wood2","Posts and beams","Сваи и балки",Some(Woods)),Menu("paint","Bright paint","Яркая краска",Some(Paints)),Menu("paint2","Second paint","Вторая краска",Some(Paints)),Menu("metal","Metal parts","Металл",Some(Metals)),Menu("glass","Glass","Стекло",Some(Glasses)),Check("mirror","Mirrored","Зеркально",false)};

 public GeneratedShape Generate(Dictionary<string,object>p)
 {
  var a=new Args(p,Parameters);var pen=new Pen(a["scale"]);new Haus(a,pen).Go();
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

 static double Off(double dx,double dz,int sides){double a=Abs(dx),b=Abs(dz);return sides==0?Sqrt(a*a+b*b):sides==4?Max(a,b):Max(Max(a,b),(a+b)*0.70710678);}

 static void Shell(Pen g,int x0,int z0,int x1,int z1,int y0,int y1,int t,byte c){g.Box(x0,y0,z0,x1,y1,z0+t,c);g.Box(x0,y0,z1-t,x1,y1,z1,c);g.Box(x0,y0,z0+t,x0+t,y1,z1-t,c);g.Box(x1-t,y0,z0+t,x1,y1,z1-t,c);}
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
  public Haus(Args a,Pen p){this.a=a;g=home=p;Q=p.Q;U=p.U;sh=4-Q;kind=a["kind"];seed=a["seed"];}
  // surface, timber frame, shutters, covering of the roof, railings, goods, boats, lamps, flags
  /// <summary>How low the storeys of a kind may get, percent: its doors and eaves stay above the head of a player.</summary>
  static readonly int[]Low={80,80,80,85,85,85,90,80,80,80,80,80,80,80,80,80,80,80,90,80,80,80,80,80,80};
  static readonly string[]Usual={"6 0 0 4 5 0 0 0 0","4 0 0 0 5 0 0 0 1","0 2 0 0 1 0 0 0 0","7 0 1 0 6 0 0 0 1","1 0 0 0 1 0 0 0 0","1 0 0 4 5 0 0 1 0","3 0 0 2 8 0 0 0 0","3 0 0 4 5 0 1 0 0","0 0 0 4 5 0 0 0 0","0 0 0 4 5 0 0 0 0",
   "0 0 0 4 8 0 0 1 0","7 0 0 4 1 0 0 1 0","6 0 0 1 1 0 0 1 0","1 0 0 1 1 0 0 1 1","0 0 0 1 4 0 1 1 0","0 0 0 1 1 1 0 0 0","1 0 0 1 1 0 0 1 1","0 0 0 1 1 0 0 1 0","3 0 0 2 7 0 0 1 0","2 0 0 4 7 0 0 0 0",
   "1 0 0 1 4 0 0 0 1","1 0 0 4 5 0 0 1 1","0 0 0 4 5 1 0 0 0","7 0 0 0 1 0 0 1 0","0 0 0 4 5 0 1 0 0"};
  static readonly string[]Blocks0={// walls | stone | trim | roof | boards | posts | paint | second paint | metal | glass
   "Suevite|Granite|Limestone|TileBrown|Oak|Walnut|TileRed|Plaster|Iron|Quartz","RedBrick|Granite|Limestone|TileRed|Oak|Ebony|TileRed|Plaster|Iron|Quartz","DaubYellow|Suevite|Limestone|TileGray|Oak|Walnut|PaintBlue|Plaster|Iron|Quartz","Limestone|Granite|Chalk|Slate|Oak|Walnut|PaintBlue|PaintRed|Lead|Quartz","PaintRed|Granite|PaintWhite|TileOrange|Oak|Walnut|PaintYellow|PaintWhite|Iron|Quartz","PaintRed|Granite|PaintWhite|TileBlack|Oak|Walnut|PaintBlue|PaintWhite|Iron|Quartz","Larch|Granite|Walnut|Hay|Larch|Walnut|PaintTeal|PaintOrange|Iron|Quartz","Ebony|Granite|PaintWhite|TileBrown|Oak|Walnut|PaintGreen|PaintWhite|Iron|Quartz","Oak|Granite|Walnut|TileBrown|Oak|Walnut|PaintBlue|PaintWhite|Iron|Quartz","Aged|Granite|Walnut|TileBrown|Aged|Ebony|DaubGreen|Plaster|Iron|Quartz",
   "Oak|Granite|Walnut|TileBrown|Oak|Walnut|PaintGreen|PaintWhite|Iron|YellowGlass","Granite|GraniteBricks|Limestone|TileBrown|Oak|Walnut|PaintGreen|PaintWhite|Iron|YellowGlass","Granite|GraniteCobble|Limestone|PaintRed|Oak|Walnut|PaintRed|PaintWhite|Iron|YellowGlass","PaintWhite|Granite|PaintTeal|PaintTeal|Larch|PaintWhite|PaintRed|PaintYellow|PaintWhite|Glass","PaintWhite|Granite|Steel|Steel|Larch|Steel|PaintBlue|PaintWhite|Steel|BlueGlass","PaintBlue|Granite|PaintWhite|Steel|Oak|PaintBlue|PaintRed|PaintYellow|PaintBlue|Glass","PaintWhite|Granite|PaintBlue|PaintBlue|Larch|Walnut|PaintBlue|PaintYellow|Steel|Glass","Iron|Suevite|Lead|Lead|Oak|Suevite|PaintOrange|PaintWhite|OldCopper|SmokyGlass","Larch|Granite|Walnut|Hay|Larch|Walnut|PaintTeal|PaintOrange|Iron|Glass","PaintBlue|Granite|PaintWhite|TileGray|Larch|Oak|PaintYellow|PaintRed|Iron|Glass",
   "PaintWhite|Granite|PaintBlue|PaintRed|Larch|Oak|PaintRed|PaintYellow|Steel|Glass","Oak|Granite|Walnut|TileBrown|Oak|Walnut|TileRed|DaubYellow|Iron|YellowGlass","Oak|Granite|Walnut|TileBrown|Oak|Walnut|PaintBlue|PaintWhite|Iron|Quartz","Limestone|Granite|Chalk|TileOrange|Oak|Ebony|PaintWhite|PaintRed|Iron|Quartz","Oak|Granite|Walnut|TileBrown|Oak|Walnut|PaintBlue|PaintWhite|Iron|Quartz"};
  int parts,nst,ground,load,frame;string sign;bool boats,lamps,flags,things,pool;byte Rope,Fi;
  int A(string id,int usual)=>a[id]>0?a[id]-1:usual;
  bool Yes(string id,int usual)=>a[id]==0?usual==1:a[id]==1;
  void Lot(double x0,double x1){}
  void Setup()
  {
   netze=true;
   var u=Array.ConvertAll(Usual[kind].Split(' '),int.Parse);var b=Blocks0[kind].Split('|');byte Mine(string menu,int i)=>Ma(a.Text(menu)=="Auto"?b[i]:a.Text(menu));
   S=Mine("wall",0);S2=Mine("wall2",1);T=Mine("trim",2);R=Mine("cover",3);R2=Like(R);W=Mine("wood",4);W2=Mine("wood2",5);C=Mine("paint",6);C2=Mine("paint2",7);M=Mine("metal",8);G=Mine("glass",9);F=T;S3=Like(S);P=Ma("Granite");P2=Ma("GraniteBricks");L=Ma("Plaster");Fl=Ma("Larch");Wa=Ma("BlueGlass");Lt=Ma("YellowGlass");D2=Ma("DaubOrange");Rope=Ma("DaubTan");Fi=Ma("Steel");
   kx=a["size"]/100.0;ky=Max(a["high"],Low[kind])/100.0;nst=a["storeys"];parts=a["parts"];skin=a["skin"]>0?SkinNo[a["skin"]]:u[0];frame=A("beams",u[1]);shade=A("shade",u[2]);tiles=A("tiles",u[3]);askRail=a["rail"];rail=askRail>0?askRail:u[4];askRail=0;load=A("load",u[5]);boats=Yes("boats",u[6]);lamps=Yes("lamps",u[7]);flags=Yes("flags",u[8]);roofK=new[]{0,3,7,4,10,8,5}[a["roof"]];pitchK=a["pitch"];eaveK=a["eaves"];sign=a.Text("text");ground=a["ground"];things=load>0;doorsOpen=a["doors"]==0;roomsK=a["inside"];inside=roomsK==0;bare0=Q>1||roomsK>2;pane=2;rim=0;doorKind=1;more=Hafen;
  }
  byte D2;
  int Parts(int usual)=>parts>0?parts:usual;
  static string Word(double b)=>b.ToString(System.Globalization.CultureInfo.InvariantCulture);
  static string Many(int n,double h)=>string.Join(" ",Array.ConvertAll(new int[Max(1,n)],q=>Word(h)));
  public void Go()
  {
   Setup();switch(kind){case 0:Crane();break;case 1:Tower();break;case 2:Fish();break;case 3:Master();break;case 4:Stores();break;case 5:Cabins();break;case 6:Village();break;case 7:Boathouse();break;case 8:Slip(false);break;case 9:Slip(true);break;case 10:Pier();break;case 11:Quay();break;case 12:Mole();break;case 13:Pleasure();break;case 14:Marina();break;case 15:Gantry();break;case 16:Ferry();break;case 17:Fort();break;case 18:Bar();break;case 19:Huts();break;case 20:Guard();break;case 21:Tavern();break;case 22:Racks();break;case 23:Lock();break;case 24:Boats();break;}
   if(roomsK<3)Do(6,Rooms);foreach(var m in all)most=Max(most,m.Y1);most+=B(14);Do(9,Unten);DoAll();Crumbs(V(600,120,40,12));
  }
  /// <summary>Water or paving under everything.</summary>
  void Unten(){if(ground==0||!home.S.TryGetBounds(out int x0,out _,out int z0,out int x1,out _,out int z1))return;int e=B(1.4),st=V(16,8,4,2);for(int x=x0-e;x<=x1+e;x++)for(int z=z0-e;z<=z1+e;z++)for(int y=0;y<(ground==1?V(4,2,1,1):Slab);y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,ground==1?Hash01(x/V(6,4,3,3),z/V(3,2,2,2),81)<0.16?Ma("Glass"):Wa:Hash01(x/st,z/st,82)<0.3?P2:P);}
  // ---- things of a harbour ----
  bool Hafen(Pen w,Mass m,char k,int x0,int x1,int y,int h,int ya,int yb,int no,int lev)=>false;
  /// <summary>A pile: a round post with a darker foot and a band.</summary>
  void Pfahl(int cx,int cz,int y0,int y1,double r){byte c2=Like(W2);if(Q>1){int n=r<1?1:2;g.Box(cx-n/2,y0,cz-n/2,cx-n/2+n,y1,cz-n/2+n,W2);return;}Drum(g,cx,cz,y0,y1,r,0,0,W2);Drum(g,cx,cz,y0,y0+(y1-y0)/4,r,1.2,0,c2);}
  /// <summary>A deck of boards on piles. y: its top; up: the outer piles stand out over it by so much (blocks).</summary>
  void Steg(double x0,double z0,double x1,double z1,int y,double step,bool alongX,double up)
  {
   int th=V(3,2,1,1);Deck(x0,z0,x1,z1,y,th,!alongX,1);Do(1,()=>{int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1),bt=V(4,2,1,1),nx=Max(1,(int)Round((bx-ax)/(step*U))),nz=Max(1,(int)Round((bz-az)/(step*U)));double r=Vd(4.6,2.3,1,0.6);int rr=(int)Ceiling(r);if(alongX)for(int j=0;j<=nz;j++){int z=Clamp(az+Edge(bz-az,nz,j),az+rr,bz-rr);g.Box(ax,y-th-bt,z-bt/2,bx,y-th,z-bt/2+bt,W2);}else for(int i=0;i<=nx;i++){int x=Clamp(ax+Edge(bx-ax,nx,i),ax+rr,bx-rr);g.Box(x-bt/2,y-th-bt,az,x-bt/2+bt,y-th,bz,W2);}
    for(int i=0;i<=nx;i++)for(int j=0;j<=nz;j++){int x=Clamp(ax+Edge(bx-ax,nx,i),ax+rr,bx-rr),z=Clamp(az+Edge(bz-az,nz,j),az+rr,bz-rr);bool rim0=(i==0||i==nx||j==0||j==nz)&&(i+j)%2==0;Pfahl(x,z,0,rim0?y+B(up):y-th,r);if(Q<3&&y>B(1.4)){if(i<nx&&alongX)Strebe(x,z,true,(Clamp(ax+Edge(bx-ax,nx,i+1),ax+rr,bx-rr))-x);else if(j<nz&&!alongX)Strebe(x,z,false,(Clamp(az+Edge(bz-az,nz,j+1),az+rr,bz-rr))-z);}}
    void Strebe(int x,int z,bool ax0,int len){int h=y-th-bt-V(4,2,1,1);if(h<V(8,4,3,2))return;for(int q=0;q<len;q++)foreach(double v in new[]{q/(double)len,1-q/(double)len}){int yy=V(4,2,1,1)+(int)(v*(h-V(4,2,1,1)));if(ax0)g.Box(x+q,yy,z,x+q+1,yy+V(2,1,1,1),z+V(2,1,1,1),W2);else g.Box(x,yy,z+q,x+V(2,1,1,1),yy+V(2,1,1,1),z+q+1,W2);}}});
  }
  void Poller(double x,double z,int y){int cx=X(x),cz=X(z);Do(5,()=>{if(g.Get(cx,y-1,cz)==0&&y>0)return;Drum(g,cx,cz,y,y+V(7,4,1,1),Vd(3,1.6,0.8,0.5),0,0,M);Drum(g,cx,cz,y+V(7,4,1,1),y+V(10,5,2,1),Vd(4.4,2.3,0.8,0.5),0,0,M);});}
  /// <summary>A lamp on a post.</summary>
  void Lampe(double x,double z,int y,double high=2.7){if(!lamps)return;int cx=X(x),cz=X(z);Do(5,()=>{if(y>0&&g.Get(cx,y-1,cz)==0)return;int h=B(high),t=V(2,1,1,1),r=V(3,2,1,1);if(g.Get(cx,y+1,cz)!=0)return;g.Box(cx-t/2,y,cz-t/2,cx-t/2+t,y+h,cz-t/2+t,M);if(Q<2)Drum(g,cx,cz,y,y+V(6,3,0,0),V(3,2,0,0),0,0,M);int lh=V(8,4,2,1);g.Box(cx-r,y+h,cz-r,cx+r,y+h+lh,cz+r,Lt);if(Q<2)foreach(int i in new[]{cx-r,cx+r-1})foreach(int j in new[]{cz-r,cz+r-1})g.Box(i,y+h,j,i+1,y+h+lh,j+1,M);for(int i=0;i<V(4,2,1,1);i++)g.Box(cx-r-V(1,1,0,0)+i,y+h+lh+i,cz-r-V(1,1,0,0)+i,cx+r+V(1,1,0,0)-i,y+h+lh+i+1,cz+r+V(1,1,0,0)-i,M);});}
  /// <summary>A crate with slats.</summary>
  void Kiste(int x,int y,int z,int n,int h,byte c){g.Box(x,y,z,x+n,y+h,z+n,c);if(Q>2)return;int t=V(2,1,1,1);for(int s=0;s<4;s++){var w=Face(g,x,z,x+n,z+n,s);for(int i=0;i<n;i++)for(int j=0;j<h;j++){bool e=i<t||i>=n-t||j<t||j>=h-t;if(e)w.Set(i,y+j,0,W2);else if(Q<2&&j%V(4,3,9,9)==0)w.Set(i,y+j,0,Like(c));}}}
  /// <summary>Goods in a heap: crates, barrels, sacks, a coil of rope, baskets of fish.</summary>
  void Fracht(double x,double z,int y,int n){if(load==0)return;if(load>1)n+=3;for(int i=0;i<n;i++){double px=x+i%3*1.25+0.15*(i/3),pz=z+i/3*1.2;int k=(int)(Hash01(i,(int)(x*7),seed+83)*5),ii=i;int cx=X(px),cz=X(pz);Do(7,()=>{int yy=y;while(yy<y+B(1)&&g.Get(cx,yy,cz)!=0)yy++;if(yy>0&&g.Get(cx,yy-1,cz)==0)return;int e=Max(1,B(0.45));if(!Platz(cx-e,cz-e,cx+e,cz+e,yy,B(0.6)))return;switch(k){case 0:Kiste(cx-e,yy,cz-e,2*e,V(14,7,3,2),W);if(Q<3&&ii%2==0)Kiste(cx-e*3/4,yy+V(14,7,3,2),cz-e/2,e*3/2,V(9,5,2,1),Like(W));break;case 1:case 2:{int h=V(15,8,3,2);Drum(g,cx,cz,yy,yy+h,Vd(6.2,3.2,1.6,0.9),0,0,W);if(Q<2)foreach(int b in new[]{h/5,h*4/5})Drum(g,cx,cz,yy+b,yy+b+V(2,1,0,0),Vd(6.8,3.6,0,0),1.6,0,M);else if(Q==2)Drum(g,cx,cz,yy+1,yy+2,1.6,0,0,W2);break;}case 3:{int h=V(9,5,2,1);for(int j=0;j<h;j++)Drum(g,cx,cz,yy+j,yy+j+1,Vd(6.6,3.4,1.8,0.9)*(1-0.35*Sq((j-h*0.3)/h)),0,0,Ma("DaubTan"));break;}default:{int h=V(7,4,2,1);Drum(g,cx,cz,yy,yy+h,Vd(6,3.2,1.6,0.9),0,0,W);Drum(g,cx,cz,yy+h-1,yy+h,Vd(5,2.4,0.9,0),0,0,Fi);if(Q<2)for(int f=0;f<5;f++)g.Box(cx-3+f,yy+h,cz-2+f%3,cx-1+f,yy+h+1,cz-1+f%3,Ma(f%2==0?"Andesite":"Steel"));break;}}});}}
  /// <summary>A flag on a staff.</summary>
  void Flagge(double x,double z,int y,double high){if(!flags)return;int cx=X(x),cz=X(z);most=Max(most,y+B(high)+B(1));Do(7,()=>{int yy=y<0?Hoch(cx,cz):y,h=B(high),t=V(2,1,1,1),n=V(20,10,5,3),fh=V(12,6,3,2);g.Box(cx,yy,cz,cx+t,yy+h,cz+t,C2);for(int i=0;i<n;i++){int w=(int)Round(Sin(i*6.0/n)*V(2,1,0,0));for(int j=0;j<fh;j++)g.Set(cx-1-i,yy+h-fh+j+(Q<2?w:0),cz+(Q<2?(i/V(4,2,1,1))&1:0),j*3/fh==1?C2:C);}g.Box(cx,yy+h,cz,cx+t,yy+h+V(2,1,1,1),cz+t,Ma("Gold"));});}
  /// <summary>A life buoy on a wall or a railing; cx, cy: its middle on the pen of the wall.</summary>
  void Reif(Pen w,int cx,int cy,int z){double r=Vd(6.4,3.4,1.6,0);if(Q>2)return;for(int x=(int)-r-1;x<=r;x++)for(int y=(int)-r-1;y<=r;y++){double d=Sqrt(Sq(x+0.5)+Sq(y+0.5));if(d<=r&&d>r*0.5){double an=Atan2(x+0.5,y+0.5)/(PI/2);w.Set(cx+x,cy+y,z,Abs(an-Round(an))<0.2?Ma("PaintWhite"):Ma("PaintRed"));}}}
  /// <summary>A net that hangs between two heights.</summary>
  void Netz(int x0,int x1,int y1,int z,int drop,byte c){int p=V(4,3,2,2);for(int x=x0;x<x1;x++){double u=(x-x0+0.5)/(x1-x0);int d=drop-(int)(drop*0.25*Abs(Sin(u*PI*3)));for(int j=0;j<d;j++)if(((x+j)%p==0||(x-j+4096)%p==0||j==0)&&g.Get(x,y1-j,z)==0)g.Set(x,y1-j,z,j==0&&x%V(8,4,3,2)<V(3,2,1,1)?D2:c);}}
  // ---- hulls ----
  /// <summary>A hull; the bow looks to -x. l: half its length, beam: half its width, dep: how deep, blunt: a flat stern. show(x, y): 0 nothing, 1 planks, 2 only ribs.</summary>
  void Rumpf(Pen p,int l,double beam,int dep,int th,byte c,byte top,double sheer,bool blunt,bool turned=false,Func<int,int,int>show=null,byte below=0)
  {
   double Wd(int x,int y,bool cut=true){double u=(x+0.5)/l;if(u<=-1||u>=1)return-1;double b=u<0||!blunt?beam*Pow(1-Pow(Abs(u),2.4),0.72):beam*(1-0.32*u*u),ys=dep*(1+sheer*u*u),yk=u<0||!blunt?dep*0.55*Pow(Max(0,Abs(u)-0.55)/0.45,2):dep*0.2*Pow(Max(0,u-0.5)/0.5,2);if(y+0.5<yk||cut&&y+0.5>ys)return-1;return b*Pow(Min(1,(y+0.5-yk)/Max(1,ys-yk)),0.42);}
   int hi=(int)Ceiling(dep*(1+sheer))+1,wd=(int)Ceiling(beam)+1,st=V(5,3,1,1),rib=V(14,7,4,3),rt=V(4,2,1,1);for(int x=-l;x<l;x++)for(int y=0;y<hi;y++){double w=Wd(x,y);if(w<0.3)continue;double wi=Min(Min(Wd(x-th,y,false),Wd(x+th,y,false)),Wd(x,y-th,false))-(y>=th?th:99),up=Wd(x,y+V(3,2,1,1));int s=show==null?1:show(x,y);if(s==0)continue;bool isRib=((x+8*l)%rib)<rt;for(int z=(int)-w-1;z<=w;z++){double d=Abs(z+0.5);if(d>w)continue;bool plank=d>wi,frame0=isRib&&d>wi-rt;if(!(s==1?plank||frame0&&Q<2:frame0))continue;byte b=!plank||s==2?W2:up<0&&s==1?top:below!=0&&y<dep*0.42?below:(y/st&1)==0?c:Q<3?Like(c):c;p.Set(x,turned?hi-1-y:y,z,b);}}
   int kt=V(3,2,1,1);if(Q<3)for(int x=-l*9/10;x<l*9/10;x++){int y=0;while(y<hi&&Wd(x,y)<0.3)y++;if(y<hi&&(show==null||show(x,y)>0))p.Box(x,turned?hi-1-y:y,-kt/2,x+1,(turned?hi-1-y:y)+1,kt-kt/2,W2);}
  }
  /// <summary>A boat. kind 0 a rowing boat, 1 with a mast, 2 turned over, 3 a motor yacht, 4 a sailing yacht, 5 a dugout.</summary>
  void Boot(double x,double z,int y0,int dir,double len,int k,byte c)
  {
   int cx=X(x),cz=X(z);most=Max(most,y0+B(k==4?len*1.5+2:4));Do(7,()=>
   {
    var p=g.At(cx,y0,cz,dir);int l=Max(3,B(len/2));double bm=Max(1.2,B(len*(k==5?0.085:k>2?0.16:0.17)));int dep=Max(2,B(len*(k==5?0.1:k>2?0.17:0.15))),t=V(2,1,1,1);Rumpf(p,l,bm,dep,V(2,1,1,1),c,k>2&&k<5?C:k==5?c:C2,k==5?0.35:0.3,k!=5,k==2,null,k>2&&k<5?Ma("PaintBlue"):(byte)0);if(k==2)return;
    if(k<2||k==5){foreach(double u in k==5?new[]{0.1}:new[]{-0.35,0.1,0.55}){int xx=(int)(u*l);for(int b=-(int)bm;b<bm;b++)if(p.Get(xx,dep*2/3,b)==0&&Q<3)p.Box(xx,dep*2/3,b,xx+V(4,2,1,1),dep*2/3+V(1,1,1,1),b+1,W);}if(k==0&&Q<3)foreach(int s in new[]{-1,1}){int zz=s*(int)(bm*0.45);p.Box(-l/3,dep*2/3+V(2,1,1,1),zz,l*2/3,dep*2/3+V(3,2,2,2),zz+1,W);p.Box(-l/3-V(6,3,1,1),dep*2/3+V(2,1,1,1),zz-V(1,1,0,0),-l/3,dep*2/3+V(3,2,2,2),zz+V(2,1,1,1),W);}}
    if(k==1){int mh=B(len*0.95),mx=-l/5;p.Box(mx,V(2,1,1,1),-t/2,mx+t,mh,t-t/2,W2);int bl=l;for(int q=0;q<bl;q++){int yy=dep+B(0.5)+q/6;p.Box(mx+t+q,yy,-t/2,mx+t+q+1,yy+t,t-t/2,W2);p.Box(mx+t+q,yy+t,-t/2-V(1,1,0,0),mx+t+q+1,yy+t+V(4,2,1,1),t-t/2+V(1,1,0,0),C2);}}
    if(k>2&&k<5){int dk=dep*85/100;for(int xx=-l;xx<l;xx++)for(int b=(int)-bm-1;b<=bm;b++)if(p.Get(xx,dk,b)==0&&p.Get(xx,dk-V(3,2,1,1),b-V(3,2,1,1))==0){bool inn=false;for(int q=b;q<=bm+1&&!inn;q++)inn=p.Get(xx,dk,q)!=0;bool in2=false;for(int q=b;q>=-bm-2&&!in2;q--)in2=p.Get(xx,dk,q)!=0;if(inn&&in2)p.Set(xx,dk,b,W);}int cw=Max(1,(int)(bm*0.62)),ch=B(k==3?0.95:0.45),c0=-l*35/100,c1=l*(k==3?45:25)/100;p.Box(c0,dk+1,-cw,c1,dk+1+ch,cw,Ma("PaintWhite"));for(int s=0;s<4;s++){var w=Face(p,c0,-cw,c1,cw,s);int n=s%2==0?c1-c0:2*cw;if(Q<3)w.Box(t,dk+1+ch/3,0,n-t,dk+1+ch*4/5+(Q>1?1:0),1,G);}if(k==3){p.Box(c0+V(4,2,1,1),dk+1+ch,-cw-V(1,1,0,0),c1+V(3,2,1,1),dk+1+ch+t,cw+V(1,1,0,0),C);if(Q<3)p.Box(c1-V(6,3,1,1),dk+ch+t,0,c1-V(6,3,1,1)+1,dk+ch+B(0.8),1,M);}else{int mh=B(len*1.35),mx=-l*12/100;p.Box(mx,dk,0,mx+t,dk+mh,t,M);p.Box(mx,dk+ch+B(0.5),0,l*8/10,dk+ch+B(0.5)+t,t,M);p.Box(mx+t,dk+ch+B(0.5)+t,0,l*75/100,dk+ch+B(0.5)+t+V(3,2,1,1),t,C);if(Q<3){for(int q=0;q<mh*9/10;q++){p.Set(mx-1-(int)((l*0.86+mx)*q/(mh*0.9)),dk+mh*9/10-q,0,M);p.Set(mx+t+(int)((l*0.92-mx)*q/(mh*0.9)),dk+mh*9/10-q,0,M);}p.Box(mx,dk+mh*6/10,-V(6,3,1,1),mx+1,dk+mh*6/10+1,V(7,4,2,1),M);}}}
   });
  }
  /// <summary>Words on a board over a door or on a roof. at: the middle in blocks along the front.</summary>
  void Schild0(Mass m,int s,double at,int y,string usual,double wide)=>Do(7,()=>{string t0=sign==""?Q<2?usual:"":sign;if(t0==""||Q>2)return;var rows=Letters(t0);int len=rows[0].Length;if(len==0)return;var w=Of(m,s);int k=Max(1,Min(B(wide*Min(1.2,kx))/(len+2),V(3,2,1,1))),c=X(at)-(s%2==0?m.x0:m.z0),x1=c+(len*k+1)/2,z=0;while(z>-B(4)&&w.Get(c,y+3*k,z-1)!=0)z--;w.Box(x1-len*k-k,y-k,z-V(2,1,1,1),x1+k,y+8*k,z,C);for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')w.Box(x1-(i+1)*k,y+(6-r)*k,z-V(3,2,2,2),x1-i*k,y+(7-r)*k,z-V(2,1,1,1),C2==C?T:C2);});
  void Rahm(Mass m,double one=1.6){if(frame==0)return;for(int i=0;i<m.N;i++)for(int s=0;s<4;s++)Fach(m,s,i,frame,W2,one);}
  void Kant(Mass m,double wide=0.3)=>Ecken(m,Max(1,B(wide)),V(1,1,0,0),T);
  // ---- the kinds ----
  /// <summary>A crane of timber: a mast, a jib to the right, a wheel in which men walk.</summary>
  void Crane()
  {
   int y0=ground==2?B(0.7):0,cz=X(3.4),mx=X(5.4),my=y0+(int)Round(B(6.6)*ky),pw=V(8,4,2,1),bt=V(6,3,1,1);most=my+B(8);if(y0>0)Do(0,()=>{int n=X(12.4),m=X(6.8),ch=V(8,4,2,1),lg=V(16,8,4,2);for(int x=0;x<n;x++)for(int z=0;z<m;z++)for(int y=0;y<y0;y++){bool face=x==0||z==0||x==n-1||z==m-1;int u=(z==0||z==m-1?x:z)+(y/ch&1)*lg/2;if(face&&Q<2&&y<y0-V(3,2,0,0)&&(y%ch==0||u%lg==0))continue;g.Set(x,y,z,y>=y0-V(3,2,1,1)?T:Hash01(u/lg,y/ch,84)<0.35?S3:S);}});
   Do(5,()=>
   {
    void Bk(double xa,double ya,double za,double xb,double yb,double zb,int w0,byte c){double len=Max(Abs(xb-xa),Max(Abs(yb-ya),Abs(zb-za)));int n=Max(1,(int)Ceiling(len));for(int i=0;i<=n;i++){double u=i/(double)n;int x=(int)Floor(xa+(xb-xa)*u+1e-6)-w0/2,y=(int)Floor(ya+(yb-ya)*u+1e-6)-w0/2,z=(int)Floor(za+(zb-za)*u+1e-6)-w0/2;g.Box(x,Max(y0,y),z,x+w0,Max(y0,y)+w0,z+w0,c);}}
    g.Box(mx-pw,y0,cz-pw,mx+pw,y0+bt,cz+pw,W2);g.Box(mx-pw/2,y0,cz-pw/2,mx-pw/2+pw,my,cz-pw/2+pw,W2);double ty=y0+B(9.2)*ky,tx=X(-1.6),jx=X(6),jy=y0+B(5)*ky;Bk(jx,jy,cz,tx,ty,cz,Max(1,pw*3/4),W);foreach(int s in new[]{-1,1})Bk(mx,y0+B(2.6),cz+s*pw/2,X(1.6),jy+(ty-jy)*(6-1.6)/7.6,cz+s*V(3,2,0,0),bt,W2);foreach(int s in new[]{-1,1}){Bk(X(11.6),y0,cz+s*X(1.4),mx,my-B(0.3),cz+s*V(3,2,0,0),bt,W2);Bk(mx,y0,cz+s*X(2.6),mx,my*0.62,cz,bt,W2);}g.Box(X(1.4),y0,cz-bt,X(12),y0+bt,cz+bt,W2);g.Box(mx-bt,y0,cz-X(2.7),mx+bt,y0+bt,cz+X(2.7),W2);
    // the wheel
    double r=B(2)*Min(1.25,Max(0.8,kx));int wx=X(8.9),hw=Max(1,B(0.62)),wy=y0+Half0(r)+V(5,3,1,1);foreach(int s in new[]{-1,1})Rad(g,wx,wy,s<0?cz-hw:cz+hw-V(4,2,1,1),r,V(4,2,1,1),Q<2?12:6);for(int x=(int)-r-1;x<=r;x++)for(int y=(int)-r-1;y<=r;y++){double d=Sqrt(Sq(x+0.5)+Sq(y+0.5));if(d>r-V(2,1,1,0)||d<=r-V(4,2,2,1))continue;double an=Atan2(x,y)*r/V(5,3,2,2);bool gap=Q<2&&Abs(an-Round(an))<0.12;if(!gap)g.Box(wx+x,wy+y,cz-hw,wx+x+1,wy+y+1,cz+hw,((int)Floor(an)&1)==0?W:Like(W));}int ax=Max(1,V(4,2,1,1));g.Box(wx-ax/2,wy-ax/2,cz-hw-B(0.8),wx-ax/2+ax,wy-ax/2+ax,cz+hw+B(0.8),W2);foreach(int s in new[]{-1,1}){int zz=cz+s*(hw+B(0.55));Bk(wx-B(0.9),y0,zz,wx,wy,zz,bt,W2);Bk(wx+B(0.9),y0,zz,wx,wy,zz,bt,W2);}
    // the rope and its load
    int rx=(int)tx+V(3,2,1,0),hy=y0+B(2.4);g.Box(rx-V(4,2,1,1),(int)ty-V(4,2,1,1),cz-V(3,2,1,0),rx+V(4,2,1,1),(int)ty+V(4,2,1,1),cz+V(3,2,1,1),M);g.Box(rx,hy,cz,rx+1,(int)ty,cz+1,Rope);Bk(rx,ty+V(3,2,1,1),cz,mx+1,my,cz,1,Rope);Bk(mx+1,my,cz,wx,wy+V(3,2,1,1),cz,1,Rope);g.Box(rx-V(2,1,1,0),hy-V(5,3,1,1),cz-V(1,1,0,0),rx+V(3,2,1,1),hy,cz+V(2,1,1,1),M);if(a["load"]!=1){int e=Max(1,B(0.5));Kiste(rx-e,hy-V(5,3,1,1)-2*e,cz-e,2*e,2*e,W);if(Q<2){g.Box(rx-e-1,hy-V(5,3,1,1)-e,cz-1,rx+e+1,hy-V(5,3,1,1)-e+1,cz+1,Rope);}}
   });Fracht(1,0.9,y0,3);Fracht(1,5,y0,2);Lampe(11.8,0.6,y0);if(y0>0)Poller(0.8,5.9,y0);Flagge(5.4,3.4,-1,1.8);
  }
  void Tower()
  {
   int h=(int)Round(B(10.4)*ky);double r0=3.3;foreach(double px in new[]{r0,16.8-r0}){double pp=px;Do(1,()=>{int cx=X(pp),cz=X(5.6);double r=X(r0);Rundwand(cx,cz,0,h,r,V(12,6,3,1),S,false);Drum(g,cx,cz,0,B(1.2),r+V(3,2,1,0),V(12,6,3,1),0,S2);if(Q>1)Drum(g,cx,cz,h-1,h,r,0,0,S);if(Q<3)Drum(g,cx,cz,h-B(0.9),h-B(0.6),r+V(1,1,0,0),V(4,2,1,1),0,T);});Do(4,()=>{int cx=X(pp),cz=X(5.6);double r=X(r0);for(int j=0;j<3;j++)for(int k=0;k<5;k++){if(Q>2&&k%2==1)continue;double an=(k-2)*0.62+(pp<8?-0.35:0.35);int y=B(2+j*2.9),hw=V(5,3,1,1),hh=B(1.2);for(double a0=-hw;a0<hw;a0+=0.5)for(int yy=0;yy<hh;yy++)for(int d=0;d<V(12,6,3,1);d++){double q=r-0.5-d;int x=(int)Floor(cx+Sin(an)*q+Cos(an)*(a0+0.25)),z=(int)Floor(cz-Cos(an)*q+Sin(an)*(a0+0.25));if(yy>hh-1-(int)(Abs(a0+0.25)*0.7))continue;g.Set(x,y+yy,z,d==V(4,2,1,0)?G:(byte)0);}}});}
   foreach(double px in new[]{r0,16.8-r0})Kegel(X(px),X(5.6),h,X(r0)+B(0.5)*eaveK/100.0,1.2,false,X(r0));
   int yg=(int)Round(B(5)*ky);var gt=Bx(5.6,3,11.2,9,0,"5",0,-1,"-");Fr(gt,0,". A3.6:0:4.3 .");Fr(gt,2,". A3.6:0:4.3 .");Do(4,()=>g.Box(gt.x0+gt.th,0,gt.z0+gt.th,gt.x1-gt.th,Slab,gt.z1-gt.th,0));int n=nst>0?nst+1:4,y=gt.Y1;double fz=1.4;Mass last=null;for(int i=0;i<n;i++){bool deep=i>=n-2;double z0=i==0?1.4:i<n-1?0.2:-1.4;var m=Bx(5.2,z0,11.6,9.4,y,"3.7",W2,3,i==0?"S":"X");Fr(m,0,i%2==0?". w0.8:1.2:2.1 . w0.8:1.2:2.1 . w0.8:1.2:2.1 .":". w0.8:1.2:2.1 . w0.8:1.2:2.1 .");Fr(m,1,". w0.8:1.2:2.1 .");Fr(m,3,". w0.8:1.2:2.1 .");Fr(m,2,". w0.8:1.2:2.1 . w0.8:1.2:2.1 .");y=m.Y1;last=m;Do(3,()=>g.Box(m.x0+m.th,m.low,m.z0+m.th,m.x1-m.th,m.Y1-Slab,m.z1-m.th,0));if(z0<fz){double za=z0,zb=fz;int ym=m.low;Do(5,()=>{int a0=X(za),b0=X(zb),t=V(5,3,1,1),k=3;for(int j=0;j<=k;j++){int x=m.x0+Sym(m.x1-m.x0,k,j,t,0);for(int q=0;q<b0-a0;q++)if(g.Get(x,ym-1-q,a0+q)==0)g.Box(x,ym-1-q-t,a0+q,x+t,ym-q,a0+q+1,W2);}});}fz=z0;_=deep;}
   Do(6,()=>{if(Q>1||roomsK>2)return;foreach(double px in new[]{r0,16.8-r0}){int cx=X(px),cz=X(5.6),ri=(int)X(r0)-V(12,6,3,1),yb=gt.Y1,hw=B(0.55),sg=px<8?1:-1,xi=X(px<8?5.2:11.6)+sg*(Wall0+B(0.6)),xa=X(px<8?5.2:11.6)-sg*V(6,3,1,1),zp=cz-B(1);Drum(g,cx,cz,0,Slab,ri+1,0,0,Fl);Drum(g,cx,cz,yb-Slab,yb,ri+1,0,0,Fl);g.Box(cx-hw,Slab,cz-ri-V(18,9,4,2),cx+hw,Slab+B(2.1),cz-ri+V(5,3,1,1),0);g.Box(cx-hw,0,cz-ri-V(14,7,4,2),cx+hw,Slab,cz-ri+1,S2);if(ri>B(2.3))g.Box(cx-hw,Slab,cz-ri,cx-hw+V(2,1,1,1),Slab+B(2.1),cz-ri+2*hw-1,W2);g.Box(Min(xa,xi),yb,zp-hw,Max(xa,xi),yb+B(2.1),zp+hw,0);for(int x=Min(xa,xi);x<Max(xa,xi);x++)for(int z=zp-hw;z<zp+hw;z++)if(g.Get(x,yb-1,z)==0)g.Box(x,yb-Slab,z,x+1,yb,z+1,Fl);foreach(int q in new[]{0,1})ways.Add((xi+sg*q*B(0.7),zp,yb));int rs=Clamp(ri-V(12,6,3,2),B(1),B(1.15)),steps0=(int)Ceiling((yb-Slab)/(double)V(8,4,2,1)),dz=Min(ri-rs,Max(0,2*(rs+V(12,6,3,2)-ri)));if(rs<ri)Dreh(cx,cz+dz,rs,Atan2(sg*ri,B(1)+dz)+sg*(steps0+1)*PI/6,-sg,Slab,yb);}});Dach(last,4,1.35,0.4,0.4,R,W2);Giebel(last,0,"w0.9:0.8");int yt=y;Do(5,()=>{int cx=X(8.4),zf=X(-1.4),ov=B(2),t=V(5,3,1,1),ya=yt;while(ya<most&&g.Get(cx,ya,zf)!=0)ya++;int yb=Max(yt,ya-B(1.5));g.Box(cx-t/2,yb,zf-ov,cx-t/2+t,yb+t,zf+1,W2);g.Box(cx,B(3),zf-ov+t/2,cx+1,yb,zf-ov+t/2+1,Rope);int hw=B(1.2);for(int z=zf-ov-V(4,2,1,1);z<zf;z++)for(int x=-hw;x<hw;x++){int yy=yb+t+(int)((hw-Abs(x+0.5))*1.1);g.Box(cx+x,yy,z,cx+x+1,yy+V(4,2,1,1),z+1,R);}if(load>0){int e=Max(1,B(0.5));Kiste(cx-e,B(3)-2*e,zf-ov+t/2-e,2*e,2*e,W);}});Fracht(6.4,-2.4,0,3);Flagge(8.4,6,-1,2);if(boats)Boot(8.4,-4,0,0,5,1,W);Lampe(1,-0.6,0);
  }
  void Fish()
  {
   var m=Bx(0,0,10.4,9,0,nst>1||nst==0?"3.6 "+Many(Max(1,nst-1),3.1):"3.6",0,-1,"SLB");var b=Bx(10.4,0,17,9,0,"3.6",0,-1,"S");byte s0=S,st=S2;Do(3,()=>{foreach(var q in new[]{m,b})for(int s=0;s<4;s++){var w=Of(q,s);int n=q.Long(s);for(int x=0;x<n;x++)for(int y=0;y<q.ys[1];y++)if(w.Get(x,y,0)!=0){bool j=Q<2&&(y%V(8,4,1,1)==0||(x+(y/V(8,4,1,1)&1)*V(8,4,1,1))%V(16,8,2,2)==0);if(j)w.Set(x,y,1,st);w.Set(x,y,0,j?(byte)0:Hash01((x+(y/V(8,4,2,1)&1)*V(8,4,1,1))/V(16,8,3,2),y/V(8,4,2,1),s+85)<0.3?Like(st):st);}}});for(int i=1;i<m.N;i++)for(int s=0;s<4;s++)if(frame>0)Fach(m,s,i,frame,W2,1.5);Fr(m,0,". A2.4:0:2.9 . A2.4:0:2.9 . A2.4:0:2.9 .",". w1.1:0.7:2.2 . w1.1:0.7:2.2 . w1.1:0.7:2.2 .");Fr(m,1,". A2.2:0:2.9 . w1.1:1:2.3 .",". w1.1:0.7:2.2 . w1.1:0.7:2.2 .");Fr(m,2,". w1.1:1:2.3 . d1.1 .",". w1.1:0.7:2.2 . w1.1:0.7:2.2 .");Fr(m,3,"-",". d1.1:0:2.1 . w1.1:0.7:2.2 .");Fr(b,0,". A2.4:0:2.9 . A2.4:0:2.9 .");Fr(b,3,"x5.4 . A2.2:0:2.9 .");Fr(b,2,". w1.1:1:2.3 . w1.1:1:2.3 .");Dach(m,3,0.8,0.8,0.7);Giebel(m,1,"w1:0.6");Giebel(m,3,"w1:0.6");Dach(b,1,0.3,0,-1,P2,T,0.02);int lid=V(3,2,1,1),pt=V(6,3,1,1);Do(3,()=>g.Box(b.x0,b.Y1,b.z0+pt,b.x0+pt,b.Y1+lid,b.z1-pt,0));Rail(10.4,0,17,9,b.Y1+lid,"flb");Schorn(4,4.5,1,1,1.2,st);
   // an outside stair up to the terrace, a niche with an arch under its landing
   {var w0=Of(b,3);int l0=b.Long(3),ld=B(1.2);Tor1(w0,l0-ld,l0,b.Y1+lid);Do(5,()=>{var w=Of(b,3);w.Box(l0-ld,b.Y1,0,l0-pt,b.Y1+lid,pt,0);int rs=V(8,4,2,1),yb=b.Y1,d=B(1.3),t=V(2,1,1,1),rh=V(16,8,4,2);byte ct=Like(st,1);for(int i=0;;i++){int y=yb-i*rs,x1=i==0?l0:l0-ld-(i-1)*rs,x0=l0-ld-i*rs;if(y<=0)break;w.Box(x0,0,-d,x1,y,0,st);w.Box(x0,Max(0,y-V(2,1,1,1)),-d-V(1,1,0,0),x1,y,0,ct);if(Q>2)continue;w.Box(x0,y,-d,x0+t,y+rh,-d+t,M);w.Box(x0,y+rh-t,-d,x1,y+rh,-d+t,M);if(i>0)w.Box(x1-t,y+rh-t,-d,x1,y+rh+rs,-d+t,M);}if(Q<3){w.Box(l0-t,yb,-d,l0,yb+rh,0,M);int aw=B(1.4),ah=Min(B(2.1),yb-B(0.8)),xa=l0-B(0.35)-aw;for(int x=0;x<aw;x++){double u=(2*x+1.0-aw)/aw;int top=ah-(int)Round(aw/2.0*(1-Sqrt(1-u*u)));w.Box(xa+x,0,-d,xa+x+1,top,-V(3,2,1,1),0);}}});}
   // counters with fish on ice under the arches, awnings over them
   for(int i=0;i<5;i++){double x=i<3?1.8+i*3.4:12.2+(i-3)*3.2;int ii=i;Do(5,()=>{int c=X(x),hw=B(1),z0=V(10,5,2,1),h=V(13,7,3,2);if(g.Get(c,Slab+h,1)!=0)return;g.Box(c-hw,Slab,z0,c+hw,Slab+h,z0+B(0.8),W);if(Q<2)for(int q=c-hw;q<c+hw;q+=V(5,3,2,2))g.Box(q,Slab+1,z0-1,q+V(3,2,1,1),Slab+h-1,z0,W2);if(a["load"]!=1){g.Box(c-hw,Slab+h,z0,c+hw,Slab+h+V(2,1,1,1),z0+B(0.8),Ma("Quartz"));for(int q=0;q<V(6,5,3,1);q++)g.Box(c-hw+1+q*(2*hw-2)/V(6,5,3,1),Slab+h+V(2,1,0,0),z0+V(2,1,0,0)+(q&1),c-hw+1+q*(2*hw-2)/V(6,5,3,1)+V(2,1,1,1),Slab+h+V(4,2,1,1),z0+V(9,5,1,1),Ma(Hash01(q,ii,86)<0.3?"DaubPink":q%2==0?"Andesite":"Steel"));}if(shade==2){int o=B(1.2),yy=B(3.2);for(int q=0;q<o;q++)for(int xx=c-hw-B(0.2);xx<c+hw+B(0.2);xx++)g.Box(xx,yy-q/2-(q==o-1?V(4,2,1,1):0),-1-q,xx+1,yy-q/2+V(1,1,1,1),-q,((xx+800)/V(5,3,1,1)&1)==0?C:C2);}});}
   Schild0(m,0,5.2,m.ys[1]-B(0.1),"FISH",5);Fracht(0.8,-1.8,0,3);Fracht(12.6,-1.8,0,2);Lampe(-1,-1,0);Lampe(19.4,0.4,0);_=s0;
  }
  void Master()
  {
   var m=Bx(0,0,11,9,0,nst>0?Many(nst,3.4):"3.7 3.3",0,-1,"OLB");m.loft="o";Fr(m,0,". w1.1:0.8:2.5 . D1.6:0:2.5 . w1.1:0.8:2.5 .",". w1.1:0.7:2.4 . D1.5:0:2.4 . w1.1:0.7:2.4 .");for(int s=1;s<4;s++)Fr(m,s,". w1.1:0.8:2.5 . w1.1:0.8:2.5 . w1.1:0.8:2.5 .",". w1.1:0.7:2.4 . w1.1:0.7:2.4 . w1.1:0.7:2.4 .");Dach(m,5,0.6,0.6);Rahm(m);Ecken(m,V(9,5,2,1),V(1,1,0,0),T,true);for(int i=1;i<=m.N;i++)Belt(m,m.ys[i],V(4,2,1,1),V(2,1,1,0),T);Sockel(m,0.6,S2,true);
   if(m.N>1){int y=m.ys[1];Platte(3,-1.5,8,0,y,V(4,2,1,1),T,T);Rail(3,-1.5,8,0,y,"flr");Do(5,()=>{foreach(double x in new[]{3.3,7.7}){int cx=X(x),cz=X(-1.2);Drum(g,cx,cz,0,y-V(4,2,1,1),Vd(3.4,1.8,0.9,0.5),0,0,T);}});}Stufen(5.5,0,0,2.4,Slab,0,S2);
   // a lookout with a lamp on the roof
   Do(5,()=>{int cx=X(5.5),cz=X(4.5),top=Hoch(cx,cz)-V(8,4,2,1),h=B(2.2);double r=Max(2,B(1.35));int tw=r>V(12,6,99,99)?V(4,2,0,0):0;bool open=Q<2&&tw>0&&m.roof!=null;if(open)Drum(g,cx,cz,top-B(1.2),top+h,r-tw,0,8,0);Drum(g,cx,cz,top-(tw>0&&!open?1:B(0.8)),top+h,r,tw,8,T);for(int s=0;s<8;s++){double an=s*PI/4,l=r*0.414;for(double a0=-l+V(2,1,1,0);a0<l-V(2,1,1,0);a0+=0.5)for(int y=top+B(0.7);y<top+h-V(4,2,1,1);y++){double q=r-0.5;int x=(int)Floor(cx+Sin(an)*q+Cos(an)*a0),z=(int)Floor(cz-Cos(an)*q+Sin(an)*a0);if(g.Get(x,y,z)!=0)g.Set(x,y,z,Lt);}}Drum(g,cx,cz,top+h,top+h+V(3,2,1,1),r+V(4,2,1,1),0,8,T);int rh=Max(2,(int)(r*0.8));for(int i=0;i<rh;i++)Drum(g,cx,cz,top+h+V(3,2,1,1)+i,top+h+V(4,3,2,2)+i,Max(0.75,(r+V(2,1,0,0))*(1-i/(double)rh)),0,8,R);});
   if(a["flags"]==0)Flagge(5.5,4.5,-1,1.8);else if(flags)Do(7,()=>{int x=X(-2),z=X(1),h=B(9),t=V(3,2,1,1),yy=B(6),hw=B(1.4);most=Max(most,h+4);g.Box(x-t,0,z-t,x+t,B(0.4),z+t,S2);g.Box(x,0,z,x+t,h,z+t,C2);g.Box(x-hw,yy,z,x+hw+t,yy+V(2,1,1,1),z+t,C2);int n=V(16,8,4,2),fh=V(10,5,2,1);byte[]cs={C,Ma("PaintYellow"),Ma("PaintRed"),C2};for(int i=0;i<4;i++)for(int j=0;j<fh;j++)for(int q=0;q<n*6/10;q++){int fx=x+(i<2?-hw+i*hw*2/3:t+V(2,1,0,0)+(i-2)*hw*2/3)+q;if(fx<x+hw&&g.Get(fx,yy-1-j,z)==0&&(fx<x||fx>=x+t))g.Set(fx,yy-1-j,z,i%2==0?j<fh/2?cs[i]:C2:cs[i]);}for(int q=0;q<n;q++)for(int j=0;j<fh+1;j++)g.Set(x-1-q,h-1-j,z,j<(fh+1)/2?C:Ma("PaintRed"));});Schild0(m,0,5.5,m.ys[1]-B(0.85),"PORT",4);Lampe(9.4,-0.8,0);Lampe(1.6,-0.8,0);Fracht(12,1,0,2);
  }
  void Stores()
  {
   int n=Parts(5);double one=4.6;string[]cs={"PaintRed","DaubYellow","PaintWhite","TileRed","DaubOrange"};for(int i=0;i<n;i++){byte s0=S;if(a["wall"]==0)S=Ma(cs[i%cs.Length]);int k=nst>0?nst:3;var m=Bx(i*one,(i%2)*0.3,i*one+one,12,0,("3.2 "+(k>1?Many(k-1,2.8-0.05*(i%3)):"")).Trim(),0,-1,"SSX".Substring(i%2,2));m.loft="o";string f=". w0.8:0.8:2 . L1.3:0.1:2 . w0.8:0.8:2 .";Fr(m,0,i%2==0?". d1.1:0:2.2 . w0.8:0.9:2.1 w0.8:0.9:2.1 .":". w0.8:0.9:2.1 w0.8:0.9:2.1 . d1.1:0:2.2 .",f);Fr(m,2,". w0.8:0.9:2.1 . d1.1 .",f);if(i==0)Fr(m,1,". w0.8:0.9:2.1*3 .");if(i==n-1)Fr(m,3,". w0.8:0.9:2.1*3 .");int r=roofK;Dach(m,4,1.05+0.08*(i%3),0.05,0.35);roofK=r;Kant(m,0.22);Rahm(m,1.5);for(int j=1;j<=m.N;j++)Belt(m,m.ys[j],V(3,2,1,1),V(1,1,0,0),T);Giebel(m,0,"L1.1:0.4");Hebel(m);S=s0;}
   if(load>0||ground==2)Deck(0,-2,n*one,0,Slab,Slab,false);for(int i=0;i<n;i+=2)Fracht(i*one+0.8,-1.6,Slab,2);for(int i=1;i<n;i+=2)Lampe(i*one,-1.6,Slab);Schild0(all[n/2],0,(n/2+0.5)*one,all[n/2].ys[1]-B(0.3),"",4);
  }
  /// <summary>The beam of a hoist out of a gable, a rope and a hook on it.</summary>
  void Hebel(Mass m)=>Do(5,()=>{if(m.roof==null)return;int cx=(m.x0+m.x1)/2,t=V(4,2,1,1),o=B(1.1),y=m.Y1;while(g.Get(cx,y,m.z0)!=0&&y<m.Y1+B(8))y++;y-=B(0.8);if(y<m.Y1+1)return;g.Box(cx-t/2,y,m.z0-o,cx-t/2+t,y+t,m.z0+1,W2);if(Q>2)return;int yl=m.ys[Max(1,m.N-1)]+B(0.8);g.Box(cx,yl,m.z0-o+t/2,cx+1,y,m.z0-o+t/2+1,Rope);g.Box(cx-V(2,1,0,0),yl-V(3,2,1,1),m.z0-o+t/2,cx+V(2,1,1,1),yl,m.z0-o+t/2+1,M);});
  void Cabins()
  {
   int n=Parts(3),y=(int)Round(B(1.7)*ky);double one=6.6;string[]cs={"PaintRed","PaintRed","DaubYellow"};Steg(-0.4,-2.6,n*one-0.2,8.4,y,2.7,true,0.02);for(int i=0;i<n;i++){byte s0=S;if(a["wall"]==0)S=Ma(cs[i%3]);var m=Bx(i*one+0.4,0,i*one+5.6,7.6,y,nst>0?Many(nst,2.7):"2.7",0,-1,"L");m.loft="o";Dach(m,4,0.85,0.45,0.5);Kant(m,0.25);Rahm(m,1.4);Fr(m,0,". w1:0.8:2 . d1.05:0:2 . w1:0.8:2 .");Fr(m,1,". w1:0.8:2 . w1:0.8:2 .");Fr(m,3,". w1:0.8:2 . w1:0.8:2 .");Fr(m,2,". w1:0.8:2 .");Giebel(m,0,"w0.7:0.3");Schorn(i*one+4,5,0.7,0.7,1,S2);S=s0;if(i%2==1)Fracht(i*one+0.8,-1.9,y,2);if(boats&&i%2==0)Boot(i*one+2.8,-4.4,0,0,4.4,0,i==0?W:C2);}Rail(-0.4,-2.6,n*one-0.2,8.4,y,"lr");Stufen(-0.4,-1.3,1,1.6,y,0,W,false,1);Lampe(0.1,-2.2,y);Lampe(n*one-0.8,-2.2,y);Do(5,()=>{int x=X(one*0.5+0.4),w0=B(0.45),t=V(2,1,1,1),z=X(-2.6)-t;foreach(int s in new[]{-w0,w0-t})g.Box(x+s,0,z,x+s+t,y+B(0.6),z+t,W2);for(int yy=V(4,2,1,1);yy<y;yy+=V(6,3,2,2))g.Box(x-w0,yy,z,x+w0,yy+t,z+t,W2);});
  }
  void Village()
  {
   int n=Parts(3),y=(int)Round(B(2.2)*ky);double one=9;for(int i=0;i<n;i++){double x=i*one,z=i%2==0?2.4:5.6,e=0.8/Min(1,kx);Steg(x,z-1.8,x+6.6,z+6.2,y,3.2,true,0.02);var m=Bx(x+e,z,x+6.6-e,z+5.4,y,"2.7",0,-1,"L");m.loft="o";Dach(m,5,1.15,0.9,0.9);Rahm(m,1.3);Ecken(m,V(5,3,1,1),V(1,1,0,0),W2);Fr(m,0,". w0.9:0.8:2 . d1.05:0:2.1 . w0.9:0.8:2 .");Fr(m,1,". w0.9:0.8:2 . w0.9:0.8:2 .");Fr(m,3,". w0.9:0.8:2 . w0.9:0.8:2 .");Fr(m,2,". w0.9:0.8:2 .");Rail(x,z-1.8,x+6.6,z+6.2,y,i==0?"r":i==n-1?"l":"-");if(i<n-1){double zz=Min(z,i%2==0?5.6:2.4)+2.4;Steg(x+6.6,zz,x+one,zz+1.8,y,2.6,true,0.02);Rail(x+6.6,zz,x+one,zz+1.8,y,"fb");}if(i%2==1)Fracht(x+0.6,z-1.2,y,2);if(boats)Boot(x+3.2,z-3.4,0,0,i%2==0?5:4.2,i%2==0?5:0,W2);}
   Stufen(0,1.5,1,1.4,y,0,W,false,1);Lampe(6.1,0.9,y);
  }
  void Boathouse()
  {
   var m=Bx(0,0,8,Parts(4)*3,0,nst>0?Word(1.9+1.5*nst):"3.6",0,-1,"-");m.loft="o";double l=Parts(4)*3;Dach(m,4,0.9,0.6,0.6);Kant(m);Rahm(m);Fr(m,1,". w1:1.2:2.4*3 .");Fr(m,3,". w1:1.2:2.4*3 .");Fr(m,2,". d1.2 . w1 .");Giebel(m,0,"L1.4:0.4");Do(4,()=>{var w=Of(m,0);int n=m.Long(0),hw=X(2.7),h=Min(m.Y1-Slab,B(3.1));w.Box(n/2-hw,0,0,n/2+hw,h,m.th,0);int f=V(5,3,1,1);w.Box(n/2-hw-f,0,-V(1,1,0,0),n/2-hw,h+f,1,T);w.Box(n/2+hw,0,-V(1,1,0,0),n/2+hw+f,h+f,1,T);w.Box(n/2-hw,h,-V(1,1,0,0),n/2+hw,h+f,1,T);byte w0=W,w1=W2;W=C;W2=T;if(!doorsOpen)Scheune(w,n/2-hw,n/2+hw,0,h,m.th,false,0);else foreach(int s in new[]{0,1}){int xa=s==0?n/2-hw-V(3,2,1,1):n/2+hw,dl=hw;for(int d=0;d<dl;d++)for(int y=V(1,1,0,0);y<h-1;y++){bool fr=d<V(4,2,1,1)||d>=dl-V(4,2,1,1)||y<V(5,3,1,1)||y>=h-V(5,3,1,1)||Q<3&&Abs(y-h/2)<V(2,1,1,1);w.Box(xa,y,-1-d,xa+V(3,2,1,1),y+1,-d,fr?T:C);}}(W,W2)=(w0,w1);g.Box(m.x0+m.th,0,m.z0,m.x1-m.th,Slab,m.z1-m.th,0);});
   // rails into the water and a boat on its cradle
   Do(5,()=>{int t=V(5,3,1,1);foreach(double x in new[]{2.6,5.4})g.Box(X(x)-t/2,0,X(-5),X(x)-t/2+t,V(4,2,1,1),X(l-1.6),W2);for(int z=X(-5);z<X(l-1.6);z+=B(1))g.Box(X(2),0,z,X(6),V(2,1,1,1),z+V(4,2,1,1),Like(W2));if(!boats)return;foreach(double z in new[]{1.6,5}){g.Box(X(2.4),V(4,2,1,1),X(z),X(5.6),V(8,4,2,2),X(z)+V(5,3,1,1),W2);foreach(double x in new[]{2.8,5.2})g.Box(X(x)-V(2,1,1,1),V(8,4,2,2),X(z),X(x)+V(3,2,1,1),B(0.95),X(z)+V(5,3,1,1),W2);}});if(boats)Boot(4,3.4,V(8,4,2,2),1,6*kx,0,C2);Schild0(m,0,4,B(3.3),"",4);Fracht(9,1,0,3);Do(5,()=>{if(load==0||Q>2)return;int x1=m.x0-V(1,1,1,1);Netz2(x1);void Netz2(int x){int za=B(1),zb=Min(m.z1-B(1),za+B(3.6)),y1=B(2.6),p=V(4,3,2,2);for(int z=za;z<zb;z++)for(int j=0;j<B(1.6)-(int)(B(0.4)*Abs(Sin(z*0.2)));j++)if((z+j)%p==0||(z-j+4096)%p==0)if(g.Get(x,y1-j,z)==0)g.Set(x,y1-j,z,Rope);}});
  }
  /// <summary>A hull with its ribs, planked up to half its height between scaffolds; or what is left of one.</summary>
  void Slip(bool wreck)
  {
   int l=X(8.4),dep=B(3.4),cz=X(6),cx=X(9),yk=wreck?0:B(0.7);double bm=X(2.7);most=B(14);Do(5,()=>
   {
    if(!wreck){for(int x=cx-l+B(1.4);x<cx+l-B(0.8);x+=B(1.6))g.Box(x,0,cz-B(0.6),x+B(0.45),yk,cz+B(0.6),W2);foreach(int s in new[]{-1,1})for(int x=cx-l+B(2.6);x<cx+l-B(1.6);x+=B(2.6))for(int q=0;q<B(1.9);q++)g.Box(x,q,cz+s*((int)(bm*0.92)+B(1.2)-q*B(1)/B(1.9))-1,x+V(3,2,1,1),q+V(2,1,1,1),cz+s*((int)(bm*0.92)+B(1.2)-q*B(1)/B(1.9))+1,Like(W2));}
    double Up(int x){double u=(x+0.5)/l;return wreck?0.62-0.5*Max(0,u+0.1)+0.3*(Hash01((int)((x+4*l)/V(9,5,2,2)),3,seed+87)-0.5):0.72-0.42*Max(0,u)+0.08*Hash01((x+4*l)/V(16,8,4,2),4,seed+88);}var p=g.At(cx,yk,cz);double cut=wreck?0.3+0.25*Hash01(3,3,seed):9;Rumpf(p,l,bm,dep,V(3,2,1,1),W,W2,0.24,true,false,(x,y)=>{double u=(x+0.5)/l;int st=V(5,3,1,1);if(wreck&&u>cut+0.2*Max(0,1-y/(double)dep))return y<dep*0.16?1:0;double hr=dep*(1+0.24*u*u)*(wreck?0.6+0.5*Hash01((x+8*l)/V(14,7,4,3),5,seed+89):2);if(y<dep*Up(x))return wreck&&Hash01((x+4*l)/V(16,8,4,3),y/st,seed+90)<0.14?2:1;return y<hr?2:0;});
    int xb=cx-l;for(int y=yk+dep/3;y<yk+dep*5/4+B(0.6);y++)g.Box(xb-(int)((y-yk)*0.12)-V(2,1,0,0),y,cz-V(3,2,1,1),xb-(int)((y-yk)*0.12)+V(12,6,3,2),y+1,cz+V(3,2,1,1),W2);
    if(wreck){int mx=cx-l/4,mh=B(4);for(int q=0;q<mh;q++){int xx=mx+q*3/10;g.Box(xx-V(3,2,1,0),yk+V(4,2,1,1)+q,cz-V(3,2,1,0),xx+V(3,2,1,1),yk+V(5,3,2,2)+q,cz+V(3,2,1,1),W2);}for(int q=0;q<B(3);q++)g.Box(cx+l/2+q,q/7,cz+B(1)+q/3,cx+l/2+q+1,V(6,3,1,1)+q/7,cz+B(1)+q/3+V(5,3,1,1),W2);for(int i=0;i<6;i++){int px=cx+(int)((Hash01(i,1,seed)-0.3)*l*1.6),pz=cz+(int)((Hash01(i,2,seed)-0.5)*B(9)),n=B(0.8+Hash01(i,3,seed));if(g.Get(px,0,pz)==0)g.Box(px,0,pz,px+n,V(2,1,1,1),pz+V(5,3,1,1),Hash01(i,4,seed)<0.5?W:Like(W));}return;}
    // scaffolds on both sides with ladders
    int pw=V(3,2,1,1);foreach(int s in new[]{-1,1}){int z0=cz+s*((int)bm+B(0.6)),z1=z0+s*B(1);int za=Min(z0,z1),zb=Max(z0,z1),xs=s<0?cx+l/5:cx-l+B(1);for(int j=1;j<3;j++){int y=yk+dep*j/2-B(0.3);for(int x=xs;x<cx+l-B(0.4);x++)for(int z=za;z<zb;z++)if((z-za)%V(5,3,2,2)<V(4,2,1,1))g.Box(x,y,z,x+1,y+V(2,1,1,1),z+1,W);if(Q<3)for(int x=xs;x<cx+l-B(0.4);x++)g.Box(x,y+V(14,7,3,2),s<0?za:zb-pw,x+1,y+V(16,8,4,3),s<0?za+1:zb,W2);}for(int x=xs;x<cx+l;x+=B(2.4))for(int j=1;j<3;j++){int y=yk+dep*j/2-B(0.3);g.Box(x,y-V(3,2,1,1),za,x+pw,y,zb,W2);}for(int x=xs;x<cx+l;x+=B(2.4))foreach(int z in new[]{za,zb-pw})g.Box(x,0,z,x+pw,yk+dep+B(0.8),z+pw,W2);if(s<0&&Q<3)Leiter2(g.At(cx+l*6/10,0,za),0,yk+dep-B(0.3),B(0.8));}
   });if(!wreck){Fracht(0.6,0.4,0,3);Flagge(17.2,6,0,6);}Do(7,()=>{if(wreck||load==0)return;int x0=X(19),z0=X(2),n=B(4);for(int j=0;j<3;j++)for(int i=0;i<4-j;i++)g.Box(x0-n/2,j*V(5,3,1,1),z0+(i*2+j)*V(6,3,1,1)/1,x0-n/2+n,(j+1)*V(5,3,1,1),z0+(i*2+j)*V(6,3,1,1)+V(10,5,2,1),j%2==0?W:Like(W));});
  }
  void Pier()
  {
   int n=Parts(4),y=(int)Round(B(1.9)*ky);double l=n*3;Steg(4.4,3.4,7.6,3.4+l,y,2.8,false,0.7);Steg(0,0,12,3.4,y,2.9,true,0.7);Rail(4.4,3.4,7.6,3.4+l,y,"lr");Stufen(6,3.4+l,2,2,y,0,W,false,1);foreach(double x in new[]{1,4,8,11})Poller(x,0.6,y);Fracht(0.8,1.6,y,3);Fracht(8.6,1.7,y,2);Lampe(4.6,3,y);Lampe(7.4,3,y);if(boats){Boot(2.4,-1.9,0,0,4.6,0,C);Boot(9,-2,0,0,5.2,1,W);if(n>2)Boot(9.4,7.4,0,1,4.6,0,C2==C?W:C2);}
   Do(5,()=>{int x=X(6),w0=B(0.45),t=V(2,1,1,1),z=-t;foreach(int s in new[]{-w0,w0-t})g.Box(x+s,0,z,x+s+t,y+B(0.6),z+t,W2);for(int yy=V(4,2,1,1);yy<y;yy+=V(6,3,2,2))g.Box(x-w0,yy,z,x+w0,yy+t,z+t,W2);});if(sign!=""){Do(5,()=>{foreach(int x in new[]{X(4.4),X(7.6)-V(4,2,1,1)})g.Box(x,y,X(3.4+l)-V(4,2,1,1),x+V(4,2,1,1),y+B(3),X(3.4+l),W2);g.Box(X(4.4),y+B(2.4),X(3.4+l)-V(3,2,1,1),X(7.6),y+B(3.2),X(3.4+l),W);});Do(7,()=>{var rows=Letters(sign);int len=rows[0].Length;if(len==0||Q>2)return;int k=Max(1,Min((X(3.2)-2)/len,V(2,1,1,1))),x1=X(6)+(len*k+1)/2,z=X(3.4+l)-V(4,3,2,2);for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')g.Box(x1-(i+1)*k,y+B(2.5)+(6-r)*k,z,x1-i*k,y+B(2.5)+(7-r)*k,z+1,C);});}
  }
  void Quay()
  {
   int n=Parts(4),y=(int)Round(B(2.3)*ky);double l=n*4.4,d=5;Do(0,()=>{int nx=X(l),nz=X(d),ch=V(10,5,2,1),lg=V(20,10,5,3),sx=X((n/2)*4.4+0.6),sn=B(3.6),rs=V(8,4,2,1);for(int x=0;x<nx;x++)for(int z=0;z<nz;z++){int top=y;if(z<B(1.3)&&x>=sx&&x<sx+sn+B(1)){int q=(x-sx-B(1))/rs;top=x<sx+B(1)?B(0.5):Min(y,B(0.5)+(q+1)*rs);}int hollow=V(12,6,3,2);for(int yy=0;yy<top;yy++){bool face=x==0||z==0||x==nx-1||z==nz-1;if(x>=hollow&&x<nx-hollow&&z>=hollow+B(1.3)&&z<nz-hollow&&yy<top-hollow&&yy>1)continue;int u=(z==0||z==nz-1?x:z)+(yy/ch&1)*lg/2;if(face&&Q<2&&yy<y-V(6,3,0,0)&&(yy%ch==0||u%lg==0))continue;byte b=yy>=y-V(6,3,1,1)&&z<V(12,6,3,2)?T:yy==top-1?Hash01(x/V(16,8,4,2),z/V(12,6,3,2),91)<0.3?P2:P:Hash01(u/lg,yy/ch,92)<0.3?Like(S):S;g.Set(x,yy,z,b);}}});
   Do(5,()=>{if(Q<3)for(int i=0;i<n;i++){int x=X((i+0.28)*4.4),r=V(4,2,1,1),yy=y-B(0.9);if(i==n/2)continue;for(int a0=-r;a0<=r;a0++)for(int b0=-r;b0<=r;b0++){double q=Sqrt(a0*a0+b0*b0);if(q<=r+0.3&&q>r-1.2)g.Set(x+a0,yy+b0,-1,M);}g.Box(x,yy+r,-1,x+1,yy+r+V(2,1,1,1),0,M);}});for(int i=0;i<n;i++){if(i!=n/2)Poller((i+0.5)*4.4,0.7,y);Lampe(i*4.4+0.5,3.9,y,3);}Fracht(1.4,2.4,y,3);if(n>2)Fracht((n-1)*4.4+0.8,2.4,y,4);if(n>1&&load>0){double bx=(n/2)*4.4+2.2;Ding(bx,3.6,y,0.95,0.35,1,p=>{int ll=V(14,7,3,2),dd=V(4,2,1,1),h=V(7,4,2,1);p.Box(-ll,h-V(2,1,1,1),-dd,ll,h,dd,W);foreach(int e in new[]{-ll+1,ll-V(3,2,2,2)})p.Box(e,0,-dd,e+V(2,1,1,1),h,dd,S);});}Rail(0,0,l,d,y,"b");if(boats){Boot(2.4,-1.8,0,0,5,1,W);if(n>2)Boot((n-1)*4.4+1.6,-1.8,0,0,4.4,0,C);}
  }
  void Mole()
  {
   int n=Parts(4),y=(int)Round(B(1.9)*ky);double l=n*3.6,zc=4,rd=3.4;most=B(20);Do(0,()=>{int far=X(4.2),x0=X(3.2)-X(3.9),x1=X(l+3.2),st=V(16,8,4,2);for(int x=x0;x<x1;x++)for(int z=X(zc)-far;z<X(zc)+far;z++){double dx=Max(0,X(3.2)-x-0.5),dz=z+0.5-X(zc),dd=Sqrt(dx*dx+dz*dz),core=dx>0?X(rd)*0.72:X(1.7),e=dd-core;double u=Hash01((x+900)/st,(z+900)/st,seed+93);int top;if(e<=0)top=y;else{double k=e/(X(4)-core);if(k>1)continue;top=(int)(y*(0.92-0.8*k)+(u-0.5)*B(0.9));if(top<1)continue;}bool deck=e<=0;int low=deck?0:0;for(int yy=low;yy<top;yy++)g.Set(x,yy,z,deck?yy>=y-V(3,2,1,1)&&e>-V(4,2,1,1)?T:yy==y-1?P2:S:u<0.33?S2:u<0.6?Like(S2):S);}});
   Do(5,()=>{int cx=X(3.2),cz=X(zc),h=(int)Round(B(nst>0?1.8*nst:5.4)*ky);double r0=Max(2,B(1.25)),r1=r0*0.76;Drum(g,cx,cz,y,y+B(0.5),r0+V(4,2,1,1),0,0,S2);int y1=y+B(0.5),band=Max(2,h/5);for(int q=0;q<h;q++){double r=r0+(r1-r0)*q/h;Drum(g,cx,cz,y1+q,y1+q+1,r,r>V(9,5,9,9)?V(6,3,1,1):0,0,q/band%2==0?C:C2);}int yt=y1+h;Drum(g,cx,cz,yt,yt+V(4,2,1,1),r1+V(8,4,2,1),0,0,C2);int ry=yt+V(4,2,1,1);if(Q<3)for(int k=0;k<12;k++){double an=k*PI/6,rr=r1+V(6,3,1,1);g.Box((int)Floor(cx+Sin(an)*rr),ry,(int)Floor(cz+Cos(an)*rr),(int)Floor(cx+Sin(an)*rr)+1,ry+V(14,7,3,2),(int)Floor(cz+Cos(an)*rr)+1,M);}if(Q<3)Drum(g,cx,cz,ry+V(14,7,3,2),ry+V(16,8,4,3),r1+V(7,4,2,1),V(2,1,1,1),0,M);int lh=B(1.2);double lr=Max(1,r1*0.72);Drum(g,cx,cz,ry,ry+lh,lr,1.2,8,G);Drum(g,cx,cz,ry,ry+lh,lr*0.45,0,0,Lt);if(Q<2)for(int k=0;k<8;k++){double an=(k+0.5)*PI/4;g.Box((int)Floor(cx+Sin(an)*lr),ry,(int)Floor(cz+Cos(an)*lr),(int)Floor(cx+Sin(an)*lr)+1,ry+lh,(int)Floor(cz+Cos(an)*lr)+1,M);}int rh=Max(2,(int)(lr*1.1));for(int q=0;q<rh;q++)Drum(g,cx,cz,ry+lh+q,ry+lh+q+1,Max(0.75,(lr+V(3,2,1,0))*Sqrt(1-Sq(q/(double)rh))),0,0,R);g.Box(cx,ry+lh+rh,cz,cx+1,ry+lh+rh+V(7,4,2,1),cz+1,M);});Do(4,()=>{int cx=X(3.2),hw=Max(1,B(0.45));int z=X(zc)-B(2);while(g.Get(cx,y+B(1),z)==0&&z<X(zc))z++;var w=g.At(cx,0,z);w.Box(-hw,y+B(0.5),0,hw,y+B(2.3),V(5,3,1,1),0);w.Box(-hw,y+B(0.5),V(4,2,0,0),hw,y+B(2.3),V(5,3,1,1),C);});for(int i=1;i<n;i++)Lampe(3.2+i*3.6,zc+1,y);Rail(4.6,zc-1.6,3.2+l,zc+1.6,y,"fb");Fracht(l-0.6,zc-1,y,2);
  }
  void Pleasure()
  {
   int n=Parts(5),y=(int)Round(B(2.6)*ky);double l=11+n*3.4;byte w0=W2,th=T;W2=M;Steg(0,0,11,11,y,2.75,true,0.02);Steg(11,2.6,l,8.4,y,2.9,true,0.02);W2=w0;Rail(0,0,11,11,y,"fbr");Rail(11,2.6,l,8.4,y,"fb");Stufen(l,5.5,3,2.4,y,0,W,false,1);var m=Bx(1.8,1.8,9.2,9.2,y,"3.8",0,-1,"-");Dach(m,2,0.3,0.5,-1,T,T);for(int s=0;s<4;s++)Fr(m,s,s==3?". W1.1:0.4:3 . D1.9:0:2.6 . W1.1:0.4:3 .":". W1.1:0.4:3*1.8 .");Kant(m);Belt(m,y+B(0.4),V(4,2,1,1),V(1,1,0,0),T);Kup(5.5,5.5,m.Y1+V(6,3,1,1),2.9,1.6);foreach(double x in new[]{2.4,8.6})foreach(double z in new[]{2.4,8.6})Kup(x,z,m.Y1+V(6,3,1,1),0.95,0.9);
   foreach(double z in new[]{3.2,6.4}){var k=Bx(l-2.2,z,l-0.4,z+1.6,y,"2.5",0,-1,"-");k.loft="o";Fr(k,3,". h1:1:1.9 .");Fr(k,0,". w0.8:0.9:1.9 .");Dach(k,5,0.9,0.35);}Do(5,()=>{int x=X(l)-V(4,2,1,1),hh=B(3.4),t=V(4,2,1,1);foreach(int s in new[]{-1,1})g.Box(x,y,X(5.5)+s*B(0.62)-t/2,x+t,y+hh,X(5.5)+s*B(0.62)-t/2+t,T);});for(int i=0;i<n;i++){Lampe(12.4+i*3.4,3,y,3);Lampe(12.4+i*3.4,8,y,3);}if(flags)for(int i=0;i<n;i+=2){int ii=i;Do(7,()=>{int xa=X(12.4+ii*3.4),xb=X(12.4+Min(n-1,ii+1)*3.4),yy=y+B(3.1);if(Q>2||xb<=xa)return;for(int q=0;q<xb-xa;q++){int sg=(int)(V(6,3,1,1)*4*(q/(double)(xb-xa))*(1-q/(double)(xb-xa)));g.Set(xa+q,yy-sg,X(3),Rope);int p=V(8,5,3,3),u=q%p,d=V(6,3,1,1)-Abs(2*u-p+1)*V(6,3,1,1)/p;if(u<p-1&&d>0)g.Box(xa+q,yy-sg-d,X(3),xa+q+1,yy-sg,X(3)+1,new[]{C,C2,th,Ma("PaintYellow")}[q/p%4]);}});}Schild0(m,3,5.5,m.Y1-B(0.75),"PIER",5);Flagge(5.5,5.5,-1,1.6);
   Do(6,()=>{if(Q>1||roomsK>2)return;int cx=X(5.5),cz=X(5.5),y0=m.Y1+V(6,3,1,1),r=X(2.9),far=r;for(int a0=-far;a0<far;a0++)for(int b0=-far;b0<far;b0++)if(Off(a0+0.5,b0+0.5,8)<r-V(9,5,2,1))g.Box(cx+a0,m.Y1-Slab-V(2,1,0,0),cz+b0,cx+a0+1,y0+B(1.6),cz+b0+1,0);if(inside&&Q==0)for(int yy=m.Y1-B(0.6);yy<most&&g.Get(cx,yy,cz)==0;yy++)g.Set(cx,yy,cz,M);if(inside&&Q==0){Drum(g,cx,cz,m.Y1-B(0.75),m.Y1-B(0.55),B(0.7),2.4,8,M);g.Box(cx-B(0.7),m.Y1-B(0.6),cz,cx+B(0.7),m.Y1-B(0.6)+1,cz+1,M);g.Box(cx,m.Y1-B(0.6),cz-B(0.7),cx+1,m.Y1-B(0.6)+1,cz+B(0.7),M);for(int k=0;k<8;k++){double an=k*PI/4;int px=(int)Floor(cx+Sin(an)*(B(0.7)-1.5)),pz=(int)Floor(cz+Cos(an)*(B(0.7)-1.5));g.Box(px,m.Y1-B(0.95),pz,px+2,m.Y1-B(0.75),pz+2,Lt);}}});
   void Kup(double x,double z,int y0,double r0,double drum)=>Do(5,()=>{int cx=X(x),cz=X(z),hd=B(drum);double r=X(r0);Drum(g,cx,cz,y0-1,y0+hd,r,0,8,S);if(Q<3){Drum(g,cx,cz,y0+hd-V(3,2,1,1),y0+hd,r+V(2,1,1,0),0,8,T);for(int s=0;s<8;s++){double an=s*PI/4,l0=r*0.414*0.6;for(double a0=-l0;a0<l0;a0+=0.5)for(int yy=y0+V(4,2,1,1);yy<y0+hd-V(5,3,1,1);yy++){int px=(int)Floor(cx+Sin(an)*(r-0.5)+Cos(an)*a0),pz=(int)Floor(cz-Cos(an)*(r-0.5)+Sin(an)*a0);if(g.Get(px,yy,pz)!=0)g.Set(px,yy,pz,G);}}}int h=Max(2,(int)(r*1.25));for(int q=0;q<h;q++){double u=(q+0.5)/h,rr=r*(u<0.25?0.94+0.12*Sin(u/0.25*PI/2):1.06*Pow(1-(u-0.25)/0.75,0.55+0.5*u));Drum(g,cx,cz,y0+hd+q,y0+hd+q+1,Max(0.75,rr),rr>V(12,7,5,4)?V(8,5,3,3):0,8,R);}g.Box(cx,y0+hd+h,cz,cx+V(2,1,1,1),y0+hd+h+V(9,5,2,1),cz+V(2,1,1,1),M);});
  }
  void Marina()
  {
   int n=Parts(4),y=V(8,4,2,1);double one=5.6,l=n*one;Deck(0,7,l,9.2,y,V(4,2,1,1),false,1);Do(1,()=>{for(int x=0;x<X(l);x++)for(int z=X(7)+V(3,2,1,0);z<X(9.2)-V(3,2,1,0);z++)if(x%B(2.4)<B(1.7))g.Box(x,0,z,x+1,y-V(4,2,1,1),z+1,Ma("Lead"));for(int i=0;i<=n;i++){int x0=Clamp(X(i*one)-B(0.45),0,X(l)-B(0.9));for(int z=X(1);z<X(7);z++)for(int x=x0;x<x0+B(0.9);x++){for(int yy=y-V(4,2,1,1);yy<y;yy++)g.Set(x,yy,z,((z+400)/V(4,3,2,2)&1)==0?W:Like(W));if(z%B(2.4)<B(1.7)&&y>V(4,2,1,1))g.Box(x,0,z,x+1,y-V(4,2,1,1),z+1,Ma("Lead"));}}});Do(5,()=>{for(int i=0;i<=n;i++){int x0=Clamp(X(i*one)-B(0.45),0,X(l)-B(0.9));Drum(g,x0+B(0.45),X(1)-V(3,2,1,1),0,B(2.4),Vd(3.4,1.8,0.8,0.5),0,0,M);if(Q<3)Drum(g,x0+B(0.45),X(1)-V(3,2,1,1),B(2.4),B(2.4)+V(4,2,1,1),Vd(2.6,1.3,0.8,0.5),0,0,C2);}});for(int i=0;i<=n;i+=2)Lampe(Min(l-0.6,i*one+0.6),8.4,y,2.6);if(boats)for(int i=0;i<n;i++){int k=(i+seed-1)%3;Boot((i+0.5)*one,3.4,0,1,k==1?6.4:7.4,k==1?3:4,Ma("PaintWhite"));}Rail(0,7,l,9.2,y,"b");if(Q<3)Do(5,()=>{for(int i=0;i<n;i++){int x=X((i+0.5)*one),z=X(7.3);g.Box(x,y,z,x+V(5,3,1,1),y+B(0.9),z+V(5,3,1,1),Ma("PaintWhite"));g.Box(x,y+B(0.7),z-(Q<2?1:0),x+V(5,3,1,1),y+B(0.8),z+1,C);}});Fracht(1,7.6,y,0);
  }
  static readonly string[]Boxes={"PaintRed","PaintBlue","PaintOrange","PaintGreen","PaintGrey","PaintYellow","PaintWhite","PaintTeal"};
  /// <summary>A container with ribbed walls and doors at one end.</summary>
  void Behaelter(int x,int y,int z,int n,int h,int d,byte c){byte c2=Like(c)==c?Ma("PaintBlack"):Like(c);g.Box(x,y,z,x+n,y+h,z+d,c);if(Q>2)return;int t=V(2,1,1,1);for(int s=0;s<4;s++){var w=Face(g,x,z,x+n,z+d,s);int m=s%2==0?n:d;for(int i=0;i<m;i++)for(int j=0;j<h;j++){bool e=i<t||i>=m-t||j<t||j>=h-t;if(e)continue;if(s%2==0){if(Q<2&&i%V(4,2,1,1)<V(2,1,1,1))w.Set(i,y+j,0,0);else if(Q==2&&i%2==0)w.Set(i,y+j,0,Like(c));}else if(Q<2&&(i==m/2||Abs(i-m/2)==m/5))w.Set(i,y+j,0,i==m/2?(byte)0:Ma("Steel"));}}if(Q<2)g.Box(x+1,y+1,z+1,x+n-1,y+h-1,z+d-1,c);}
  void Gantry()
  {
   int n=Parts(3),h=(int)Round(B(13)*ky),cn=B(5),ch=B(1.9),cd=B(1.9);double x0=0;int bw=V(9,5,2,1);most=h+B(12);Do(5,()=>
   {
    int xa=X(3),xb=X(12),za=X(5),zb=X(13),t=V(12,6,3,1),y1=B(1.1);foreach(int x in new[]{xa,xb})foreach(int z in new[]{za,zb}){g.Box(x-t,V(8,4,2,1),z-t/2,x+t,y1,z+(t+1)/2,Ma("Lead"));if(Q<3)foreach(int q in new[]{x-t+V(4,2,1,1),x+t-V(4,2,1,1)})for(int zz=z-V(3,2,1,1);zz<z+V(3,2,1,1);zz++)for(int a0=-V(4,2,1,1);a0<V(4,2,1,1);a0++)for(int b0=0;b0<V(8,4,2,2);b0++)if(Sq(a0+0.5)+Sq(b0+0.5-V(4,2,1,1))<Sq(V(4,2,1,1))+0.3)g.Set(q+a0,b0,zz,M);g.Box(x-t/2,y1,z-t/2,x+(t+1)/2,h,z+(t+1)/2,S);}foreach(int z in new[]{za,zb}){g.Box(xa,h*4/10,z-t/2,xb,h*4/10+t,z+(t+1)/2,S);g.Box(xa,h-t,z-t/2,xb,h,z+(t+1)/2,S);}foreach(int x in new[]{xa,xb}){g.Box(x-t/2,h*4/10,za,x+(t+1)/2,h*4/10+t,zb,S);g.Box(x-t/2,h-t,za,x+(t+1)/2,h,zb,S);int d=zb-za,u0=h*4/10+t;for(int q=0;q<d;q++){int yy=u0+q*(h-t-u0)/d;g.Box(x-t/3,yy,za+q,x-t/3+Max(1,t*2/3),yy+V(6,3,1,1),za+q+1,S);}}
    // the boom to the water, the apex and its stays
    int z0=X(-9),z1=X(17.6),xl=X(6.3),xr=X(8.7);foreach(int x in new[]{xl,xr-bw}){g.Box(x,h,z0,x+bw,h+bw*3/2,z1,S);}for(int z=z0;z<z1;z+=B(1.6))g.Box(xl,h,z,xr,h+V(3,2,1,1),z+V(5,3,1,1),S);g.Box(xa,h,za-t/2,xb,h+bw,za+(t+1)/2,S);g.Box(xa,h,zb-t/2,xb,h+bw,zb+(t+1)/2,S);int ap=h+B(6),cx=X(7.5);foreach(int x in new[]{xl,xr-V(5,3,1,1)}){g.Box(x,h,za-V(3,2,1,1),x+V(5,3,1,1),ap,za+V(3,2,1,1),S);void Zug(int ya,int zA,int yb,int zB){int m=Max(Abs(zB-zA),Abs(yb-ya));for(int q=0;q<=m;q++){int yy=ya+(yb-ya)*q/m,zz=zA+(zB-zA)*q/m;g.Box(x+1-(Q>1?1:0),yy,zz,x+V(3,2,1,1),yy+V(2,1,1,1),zz+V(2,1,1,1),S);}}Zug(ap,za,h+bw,z0+B(1));Zug(ap,za,h+bw,X(-3));Zug(ap,za,h+bw,zb);}g.Box(xl,ap-V(5,3,1,1),za-V(3,2,1,1),xr,ap,za+V(3,2,1,1),S);
    // the machine house, the trolley, the spreader with a container
    g.Box(xl-B(0.4),h+bw*3/2,X(12),xr+B(0.4),h+bw*3/2+B(2.4),X(16.4),C2==S?T:C2);int tz=X(-4);g.Box(xl,h-V(8,4,2,1),tz-B(1),xr,h,tz+B(1),Ma("Lead"));g.Box(xl-B(1.4),h-B(2),tz+B(1.1),xl,h,tz+B(2.6),T);g.Box(xl-B(1.4),h-B(1.5),tz+B(1.1),xl,h-B(0.6),tz+B(1.1)+1,G);int hy=load==0&&a["load"]==1?h-B(3):h/2;foreach(int x in new[]{cx-cn/2+V(6,3,1,1),cx+cn/2-V(6,3,1,1)})foreach(int z in new[]{tz-cd/2+1,tz+cd/2-1}){int m=h-V(8,4,2,1)-hy,top=Clamp(x,xl+1,xr-2);for(int q=0;q<m;q++)g.Set(x+(top-x)*q/m,hy+q,z,M);}g.Box(cx-cn/2,hy-V(5,3,1,1),tz-cd/2,cx-cn/2+cn,hy,tz-cd/2+cd,Ma("PaintYellow"));if(a["load"]!=1)Behaelter(cx-cn/2,hy-V(5,3,1,1)-ch,tz-cd/2,cn,ch,cd,Ma("PaintOrange"));
   });Do(5,()=>{if(a["load"]==1)return;for(int i=0;i<n;i++)for(int k=0;k<(load>1?3:2);k++){int hh=1+(int)(Hash01(i,k,seed+95)*3.4);for(int j=0;j<hh;j++)Behaelter(X(17)+i*(cn+V(4,2,1,1)),j*ch,X(4)+k*(cd+V(4,2,1,1)),cn,ch,cd,Ma(Boxes[(int)(Hash01(i*7+j,k,seed+96)*Boxes.Length)]));}});_=x0;if(ground==2)return;
  }
  void Ferry()
  {
   int y=B(0.9);double l=12+(Parts(1)-1)*4;Steg(0,0,l,7,y,2.9,true,0.6);var m=Bx(l-4.6,1.6,l-0.6,7-1/Min(1,kx),y,"2.9",0,-1,"S");m.loft="o";Dach(m,5,0.6,0.6);Kant(m);Rahm(m);Fr(m,1,". d1.05 . h1.2:1:1.9 .");Fr(m,0,". w1.3:0.9:2.1 .");Fr(m,3,". w1.1:0.9:2.1 .");Fr(m,2,". w1.3:0.9:2.1 .");Do(5,()=>{int xa=X(0.8),xb=Min(X(l-5.6),X(l-4.6)-B(1.2)),za=X(3.6),zb=X(6.2),h=y+B(2.5),t=V(3,2,1,1);int Dh(int z)=>h+(int)(Sin((z-za+B(0.6))/(double)(zb-za+B(0.6))*PI*0.8)*B(0.5));foreach(int x in new[]{xa,(xa+xb)/2,xb-t}){g.Box(x,y,zb-t,x+t,Dh(zb-t)+1,zb,M);g.Box(x,y,za,x+t,Dh(za)+1,za+t,M);}for(int x=xa;x<xb;x++){for(int yy=y+B(0.4);yy<h-V(4,2,1,1);yy++)if(g.Get(x,yy,zb-1)==0)g.Set(x,yy,zb-1,G);for(int z=za-B(0.6);z<zb+V(3,2,1,1);z++){int yy=Dh(z);g.Box(x,yy,z,x+1,yy+V(3,2,1,1),z+1,R);}}int by=y+V(8,4,2,1);g.Box(xa+B(0.3),by-V(2,1,1,1),zb-B(0.8),xb-B(0.3),by,zb-t,W);foreach(int x in new[]{xa+B(0.5),xb-B(0.7)})g.Box(x,y,zb-B(0.7),x+t,by,zb-B(0.3),M);});Rail(0,0,l,7,y,"blr");Stufen(l-5.1,7,2,1.3,y,0,W);Do(6,()=>g.Box(X(l-5.1)-B(0.65),y,X(7)-B(0.9),X(l-5.1)+B(0.65),y+B(0.9),X(7)+B(0.5),0));
   // the gangway with its gate
   Do(5,()=>{int c=X(3.4),hw=B(1.1),t=V(5,3,1,1),hh=y+B(3.4),len=X(4.6);foreach(int x in new[]{c-hw-t,c+hw})g.Box(x,y,0,x+t,hh,t,C);g.Box(c-hw-t,hh,0,c+hw+t,hh+t,t,C);for(int q=0;q<len;q++){int yy=y-V(1,1,1,0)+q*B(0.4)/len;g.Box(c-hw,yy-V(3,2,1,1),-q-1,c+hw,yy,-q,q%V(6,4,2,2)==0?M:W);if(Q<3)foreach(int x in new[]{c-hw,c+hw-V(2,1,1,1)}){g.Box(x,yy+V(14,7,3,2),-q-1,x+V(2,1,1,1),yy+V(16,8,4,3),-q,C);if(q%B(1.2)<V(2,1,1,1))g.Box(x,yy,-q-1,x+V(2,1,1,1),yy+V(14,7,3,2),-q,C);}if(Q<2)foreach(int x in new[]{c-hw+1,c+hw-2})if(q%B(1)<1)g.Box(x,yy,-q-1,x+1,hh-(hh-yy)*q/len,-q,M);}if(Q<3)for(int q=0;q<len;q++)foreach(int x in new[]{c-hw,c+hw-1})g.Set(x,hh-q*(B(2))/len,-q-1,M);});Schild0(m,0,l-2.6,m.Y1-B(0.5),"FERRY",4);Do(7,()=>{var w=Of(m,0);Reif(w,B(0.62),y+B(1.4),-1);});Lampe(0.6,0.6,y);Lampe(l-5.2,0.8,y);for(int i=0;i<3;i++)Poller(6+i*2.2,0.5,y);Flagge(l-0.4,0.5,y,4.4);Fracht(l-4.4,0.4,y,2);
  }
  /// <summary>Iron houses on four raking legs, joined by catwalks.</summary>
  /// <summary>Inside a tower of the sea fort: a flight from the sea, floors, bunks, a hatch to the roof.</summary>
  void Innen0(int cx,int cz,int yf,int hb,int st,double r,bool lb,bool rb,bool foot,int yt,int no)
  {
   if(Q>1||roomsK>2)return;int ri=(int)r-V(8,4,2,1),hw=B(0.55),wd=B(1),e=ri*92/100,q0=V(4,2,1,1);for(int j=1;j<st;j++)Drum(g,cx,cz,yf+j*hb-Slab,yf+j*hb,ri+1,0,8,Fl);Drum(g,cx,cz,yf-1,yf,ri+1,0,8,Fl);
   foreach(int s in new[]{1,3})if(s==1?rb:lb){var w=g.At(cx,0,cz,s);w.Box(-hw,yf,-(int)r-2,hw,yf+B(2.1),-ri+1,0);foreach(int d in new[]{ri,ri-B(0.8),ri-B(1.4)})ways.Add((cx+(s==1?-d:d)+shift,cz,yf));}
   if(foot){int rise=V(8,4,2,1),run=V(ri<B(1.6)?3:4,2,1,1),len=(int)Ceiling(yf/(double)rise)*run,yl=yf-V(6,3,1,1),tb=V(4,2,1,1),q1=(int)Round(X(3.1)*0.88+X(1.7)*0.12),q2=(int)Round(X(3.1)*0.4+X(1.7)*0.6),x0=cx-wd/2,z0=cz-q1-tb-((int)Ceiling((yl*0.12+2*tb)/rise)-1)*run+(run==3?2:0),z1=z0+len,bar=V(2,1,1,1),up=V(16,8,4,2),late=Max(0,z1-(cz+ri-B(1.2)));z0-=late;z1-=late;g.Box(cx-q2+V(8,4,2,1),(int)(yl*0.6),cz-q2-tb,cx+q2-V(8,4,2,1),(int)(yl*0.6)+2*tb,cz-q2+tb,0);for(int i=0;i<len;i++){int y=Min(yf,(i/run+1)*rise),z=z0+i;bool hatch=yf-V(8,4,2,1)<Min(yf,((i+V(11,6,3,2))/run+1)*rise)+V(31,16,8,4);if(hatch)g.Box(x0,yf-V(8,4,2,1),z,x0+wd,yf+1,z+1,0);g.Box(x0,y-bar,z,x0+wd,y,z+1,W2);foreach(int x in new[]{x0,x0+wd-bar})g.Box(x,Max(0,y-V(13,7,3,2)),z,x+bar,y,z+1,W);if(hatch)foreach(int x in new[]{x0-bar,x0+wd}){g.Box(x,yf+up-bar,z,x+bar,yf+up,z+1,M);if((len-i)%V(12,6,3,2)==1)g.Box(x,yf,z,x+bar,yf+up,z+1,M);}}ways.Add((cx+shift,z1+B(0.6),yf));steps.Add((x0-bar+shift,z1-V(36,18,9,5),x0+wd+bar+shift,z1+B(0.9),yf));}
   for(int j=0;j<st;j++){int ya=yf+j*hb,yb=j==st-1?yt:ya+hb;foreach(int f in new[]{92,80,72,64}){int e1=ri*f/100;if(Aufgang(cx-e1,cz-e1,cx+e1,cz+e1,ya,yb,new List<(int,int,int,int)>(),null,-1,2)!=null)break;}if(inside)Stellen(cx-e+q0,cz-e+q0,cx+e-q0,cz+e-q0,ya,hb-Slab,st==1||j==0?(no%2==0?'L':'X'):'B',no*3+j);}
  }
  void Fort()
  {
   int n=Parts(3),yl=(int)Round(B(6.4)*ky),hb=(int)Round(B(2.5)*ky);double one=10.4;most=yl+hb*Max(1,nst>0?nst:2)+B(8);for(int i=0;i<n;i++){double x=3.4+i*one,z=i%2==0?3.4:6.6;int ii=i;Do(5,()=>{int cx=X(x),cz=X(z),st=nst>0?nst:2,hh=hb*st;double r=X(2.9);for(int y=0;y<yl;y++){double u=y/(double)yl,q=X(3.1)*(1-u)+X(1.7)*u;foreach(int a0 in new[]{-1,1})foreach(int b0 in new[]{-1,1})Drum(g,cx+(int)Round(a0*q),cz+(int)Round(b0*q),y,y+1,Vd(7.4,3.8,1.9,1),0,0,Hash01(y/V(10,5,2,1),a0+b0*3,97)<0.3?Like(S2):S2);}foreach(double u in new[]{0.12,0.6}){int y=(int)(yl*u),q=(int)Round(X(3.1)*(1-u)+X(1.7)*u),t=V(4,2,1,1);Shell(g,cx-q-t,cz-q-t,cx+q+t,cz+q+t,y,y+t*2,2*t,S2);}int y0=yl;Drum(g,cx,cz,y0,y0+V(6,3,1,1),r+V(10,5,2,1),0,8,T);Drum(g,cx,cz,y0+V(6,3,1,1),y0+hh,r,V(8,4,2,1),8,S);if(Q<3)for(int y=y0+V(6,3,1,1);y<y0+hh;y+=V(16,8,4,2)){}for(int s=0;s<8;s++)for(int j=0;j<st;j++){double an=s*PI/4,l0=r*0.414;int yy=y0+j*hb+hb*45/100,nw=Q>2?1:2;for(int k=0;k<nw;k++)for(double a0=-V(4,2,1,0);a0<V(4,2,1,1);a0+=0.5)for(int y=yy;y<yy+V(12,6,2,1);y++)for(int d=0;d<V(3,2,1,1);d++){double off=nw==1?0:(k-0.5)*l0;int px=(int)Floor(cx+Sin(an)*(r-0.5-d)+Cos(an)*(a0+off)),pz=(int)Floor(cz-Cos(an)*(r-0.5-d)+Sin(an)*(a0+off));if(g.Get(px,y,pz)!=0)g.Set(px,y,pz,d==V(3,2,1,1)-1?j==st-1&&lamps&&Hash01(s,k+ii*3,98)<0.3?Lt:G:(byte)0);}}for(int a0=(int)-r-1;a0<r+1;a0++)for(int b0=(int)-r-1;b0<r+1;b0++)for(int y=y0+V(6,3,1,1);y<y0+hh;y++)if(g.Get(cx+a0,y,cz+b0)==S&&Hash01((cx+a0)/V(6,3,2,1)+(cz+b0)/V(6,3,2,1)*31,y/V(9,5,2,1),99)<0.12)g.Set(cx+a0,y,cz+b0,M);int yt=y0+hh;Drum(g,cx,cz,yt-1,yt+V(4,2,1,1),r+V(5,3,1,1),0,8,R);yt+=V(4,2,1,1);if(Q<3){double rr=r+V(4,2,0,0);int far=(int)rr+2;for(int a0=-far;a0<far;a0++)for(int b0=-far;b0<far;b0++){double d=Off(a0+0.5,b0+0.5,8);if(d>rr||d<=rr-1)continue;int k=Abs(a0)>Abs(b0)?b0:a0;g.Set(cx+a0,yt+V(15,7,3,2),cz+b0,M);if((k+800)%V(12,6,3,3)==0)g.Box(cx+a0,yt,cz+b0,cx+a0+1,yt+V(15,7,3,2),cz+b0+1,M);}}if(ii%3==0){g.Box(cx-B(0.9),yt,cz-B(0.9),cx+B(0.9),yt+B(1.5),cz+B(0.9),S);g.Box(cx-1,yt+B(1.5),cz,cx+1,yt+B(4),cz+1,M);if(Q<3)for(int q=0;q<3;q++)g.Box(cx-B(0.7)+q*2,yt+B(2.4+q*0.5),cz,cx+B(0.7)-q*2,yt+B(2.4+q*0.5)+1,cz+1,M);}else if(ii%3==1){Drum(g,cx,cz,yt,yt+B(0.8),B(0.9),0,0,S2);for(int q=0;q<B(2.6);q++)g.Box(cx-V(2,1,1,0),yt+B(0.6)+q*4/10,cz-q-1,cx+V(2,1,1,1),yt+B(0.6)+q*4/10+V(4,2,1,1),cz-q,M);}else{Drum(g,cx,cz,yt,yt+B(0.6),B(0.5),0,0,M);for(int a0=-B(0.7);a0<B(0.7);a0++)for(int b0=0;b0<B(1.4);b0++)if(Sq(a0+0.5)+Sq(b0+0.5-B(0.7))<Sq(B(0.7))){g.Box(cx+a0,yt+B(0.6)+b0,cz-B(0.4),cx+a0+1,yt+B(0.6)+b0+1,cz+B(0.4),M);g.Set(cx+a0,yt+B(0.6)+b0,cz-B(0.4),Lt);}}});if(i<n-1)Do(5,()=>{int xa=X(x+2.9),xb=X(x+one-2.9),za=X(z),zb=X(ii%2==0?6.6:3.4),y0=yl+V(6,3,1,1),hw=V(13,7,3,2);for(int q=xa-V(8,4,2,2);q<xb+V(8,4,2,2);q++){int zz=za+(zb-za)*Clamp(q-xa,0,xb-xa)/(xb-xa);for(int b0=-hw;b0<hw;b0++)if(g.Get(q,y0,zz+b0)==0&&g.Get(q,y0-1,zz+b0)==0)g.Box(q,y0-V(3,2,1,1),zz+b0,q+1,y0,zz+b0+1,q%V(4,2,2,2)==0?M:S2);if(Q<3)foreach(int b0 in new[]{-hw,hw-1}){if(g.Get(q,y0+V(14,7,3,2),zz+b0)!=0)continue;g.Set(q,y0+V(14,7,3,2),zz+b0,M);if(q%V(12,6,3,3)==0)g.Box(q,y0,zz+b0,q+1,y0+V(14,7,3,2),zz+b0+1,M);}}});}
   Do(5,()=>{if(Q>2||Q<2&&roomsK<3)return;int x=X(3.4),z=X(3.4)-X(1.7)-V(8,4,2,1),w0=B(0.4),t=V(2,1,1,1);foreach(int s in new[]{-w0,w0-t})g.Box(x+s,0,z,x+s+t,yl+V(6,3,1,1),z+t,M);for(int y=V(4,2,1,1);y<yl;y+=V(6,3,2,2))g.Box(x-w0,y,z,x+w0,y+1,z+t,M);});Do(6,()=>{for(int i=0;i<n;i++){int cx=X(3.4+i*one),cz=X(i%2==0?3.4:6.6),st=nst>0?nst:2,yf=yl+V(6,3,1,1);Innen0(cx,cz,yf,hb,st,X(2.9),i<n-1,i>0,i==0,yl+hb*st+V(4,2,1,1),i);}});
  }
  void Bar()
  {
   int y=B(0.4);Deck(0,0,10,8,y,y,true,0);Do(2,()=>{int ov=B(0.8)*eaveK/100,y1=(int)Round(B(3)*ky),run=tiles==2?1:V(4,2,1,1);Cover(null,-ov,-ov,X(10)+ov,X(8)+ov,(x,z)=>{int e=Min(Min(x+ov,X(10)+ov-1-x),Min(z+ov,X(8)+ov-1-z));return y1+(int)Round(0.8*pitchK/100*run*(e/run+1));},tiles==2?V(9,5,2,1):V(4,2,1,1),R,tiles==2?(byte)0:T,0);});Do(5,()=>{int top=(int)Round(B(3)*ky)+B(1.2);foreach(double x in new[]{0.6,5,9.4})foreach(double z in new[]{0.6,7.4}){int px=X(x),pz=X(z),q=y+B(1.5);while(q<top+B(6)&&g.Get(px,q,pz)==0)q++;Post1(px,pz,y,q<top+B(6)?q:top,0.36,W2,true);}});
   // the bar in the middle, bottles behind it, stools before it
   Do(5,()=>{int xa=X(2.4),xb=X(7.6),za=X(2.2),zb=X(5.8),t=V(8,4,2,1),h=y+V(16,8,4,2);byte cc=S;Shell(g,xa,za,xb,zb,y,h,t,cc);if(Q<3)for(int s=0;s<4;s++){var w=Face(g,xa,za,xb,zb,s);int n=s%2==0?xb-xa:zb-za;for(int x=0;x<n;x++)if(x/V(4,2,1,1)%2==0)w.Box(x,y,0,x+1,h,1,Like(cc));}Shell(g,xa-V(3,2,0,0),za-V(3,2,0,0),xb+V(3,2,0,0),zb+V(3,2,0,0),h,h+V(3,2,1,1),t+V(6,4,0,0),W2);g.Box(xb-t-(Q<2?V(6,4,0,0):0),y,Q<2?zb-t-B(1):zb-B(1),xb+(Q<2?V(4,3,0,0):0),h+V(3,2,1,1),zb-t,0);int sx=(xa+xb)/2,sh=y+B(2);g.Box(sx-B(1.1),y,(za+zb)/2,sx+B(1.1),sh,(za+zb)/2+V(6,3,1,1),W);byte[]bt={Ma("GreenGlass"),Ma("BrownGlass"),Ma("RedGlass"),Ma("BlueGlass"),Ma("YellowGlass"),Ma("PaintWhite")};if(Q<3)for(int j=0;j<3;j++){int yy=y+B(0.55+j*0.5);g.Box(sx-B(1.1)+1,yy,(za+zb)/2-V(3,2,1,1),sx+B(1.1)-1,yy+1,(za+zb)/2,W);for(int x=sx-B(1.1)+2;x<sx+B(1.1)-2;x+=V(4,3,2,2)){byte b=bt[(int)(Hash01(x,j,seed+100)*bt.Length)];g.Box(x,yy+1,(za+zb)/2-V(3,2,1,1),x+V(2,1,1,1),yy+V(5,3,1,1),(za+zb)/2-V(1,1,0,0),b);if(Q==0)g.Set(x,yy+5,(za+zb)/2-2,b);}}void Hocker(int x,int z){if(g.Get(x,y,z)!=0)return;Drum(g,x,z,y,y+V(11,6,3,1),Vd(1.4,0.8,0.5,0.5),0,0,M);Drum(g,x,z,y+V(11,6,3,1),y+V(13,7,4,2),Vd(4.4,2.3,1.1,0.6),0,0,C);}for(int x=xa+B(0.5);x<xb;x+=B(1.1))Hocker(x,za-B(0.8));for(int z=za+B(0.5);z<zb-B(0.6);z+=B(1.1)){Hocker(xa-B(0.8),z);}});
   Do(7,()=>{if(!boats)return;for(int i=0;i<3;i++){int cx=X(10.6)+i*V(12,6,3,2),h=B(2.2),hw=V(5,3,1,1),z0=X(0.4);byte c=new[]{C,C2,Ma("PaintYellow")}[i];for(int q=0;q<h;q++){double u=(q+0.5)/h,wq=hw*Sqrt(Max(0.05,1-Pow(Abs(2*u-1),3)));for(int b=(int)-wq;b<wq;b++)g.Box(cx+b,q,z0+q*V(7,4,1,1)/h,cx+b+1,q+1,z0+q*V(7,4,1,1)/h+V(2,1,1,1),Q<2&&b==0?Ma("PaintWhite"):c);}}});if(lamps&&Q<3)Do(5,()=>{int yy=(int)Round(B(3)*ky)-V(2,1,0,0),zl=X(0.6);for(int x=X(0.6);x<X(9.4);x++){int sg=(int)Abs(V(4,2,1,1)*Sin((x-X(0.6))*PI/X(2.2)));if(g.Get(x,yy-sg,zl)==0)g.Set(x,yy-sg,zl,M);if(x%B(0.8)==B(0.4))g.Box(x,yy-sg-V(3,2,1,1),zl,x+V(2,1,1,1),yy-sg,zl+V(2,1,1,1),new[]{Lt,C,C2,Ma("PaintYellow")}[x/B(0.8)%4]);}});Do(7,()=>{string t0=sign==""?Q<2?"BAR":"":sign;var rows=Letters(t0);int len=rows[0].Length;if(len==0||Q>2)return;int k=Q==0?2:1,n=len*k+V(10,6,4,2),cx=X(5),y0=Max(1,(int)Round(B(3)*ky)-V(10,7,3,2)-9*k),z=-V(4,2,1,1);int e=B(0.8)*eaveK/100;z=V(4,2,1,1)-e;g.Box(cx-n/2,y0,z,cx-n/2+n,y0+9*k,z+V(2,1,1,1),W);foreach(int x in new[]{cx-n/2+1,cx+n/2-2})for(int yy=y0+9*k;yy<y0+9*k+B(1.8)&&g.Get(x,yy,z)==0;yy++)g.Set(x,yy,z,Rope);for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')g.Box(cx+(len*k+1)/2-(i+1)*k,y0+k+(6-r)*k,z-1,cx+(len*k+1)/2-i*k,y0+k+(7-r)*k,z,C);});Fracht(0.6,6.2,y,2);
  }
  void Huts()
  {
   int n=Parts(5),y=B(0.45);double one=3;string[]cs={"PaintBlue","PaintYellow","PaintRed","PaintGreen","PaintTeal","PaintOrange","PaintPink"};byte wh=T;for(int i=0;i<n;i++){byte s0=S,w0=W2;if(a["wall"]==0)S=Ma(cs[(i+seed-1)%cs.Length]);byte col=S;int no=i;var m=Bx(i*one+0.2,0,i*one+2.6,3,y,nst>1?"2.3 2":"2.3",0,-1,"-");m.loft="o";Dach(m,4,0.8,0.22,0.3);W2=no%2==0?wh:C;Fr(m,0,". d1:0:1.9 .");W2=w0;Giebel(m,0,"o0.5:0.2");Kant(m,0.2);Rahm(m,1.2);if(frame==0&&no%2==1)Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int len=m.Long(s),p=V(5,3,1,1);for(int x=0;x<len;x++)if((Min(x,len-1-x)/p&1)==1)for(int yy=m.low;yy<m.Y1+B(2);yy++)if(w.Get(x,yy,0)!=0&&w.Get(x,yy,0)!=R)w.Set(x,yy,0,wh);}});foreach(double x in new[]{0.4,2.4})foreach(double z in new[]{0.2,2.8})Post(i*one+x,z,0,y,0.25,W2);Platte(i*one+0.2,-1,i*one+2.6,0,y,V(2,1,1,1),W);Do(5,()=>{foreach(double x in new[]{0.4,2.3})g.Box(X(no*one+x),0,X(-0.9),X(no*one+x)+V(2,1,1,1),y-V(2,1,1,1),X(-0.9)+V(2,1,1,1),W2);});Stufen(i*one+1.4,-1,0,1.4,y,0,W);Rail(i*one+0.2,-1,i*one+2.6,0,y,"lr");if(sign!=""&&Q<3)Do(7,()=>{var rows=Letters((no+1)+"");var w=Of(m,0);int len=rows[0].Length,c=m.Long(0)/2,k=1;int yy=y+B(2.02);for(int r=0;r<7;r++)for(int q=0;q<len;q++)if(rows[r][q]=='#')w.Box(c+(len+1)/2-q-1,yy+(6-r)*k,-1,c+(len+1)/2-q,yy+(7-r)*k,0,wh);});S=s0;}
   if(boats)Boot(n*one+1.4,0.8,0,1,4,0,C);
  }
  void Guard()
  {
   int y=(int)Round(B(2.3)*ky);Do(5,()=>{int t=V(5,3,1,1),n=X(4),m=X(4);foreach(int i in new[]{0,1})foreach(int j in new[]{0,1})for(int yy=0;yy<y;yy++){int o=(y-yy)*B(0.6)/y;int x=i==0?-o:n-t+o,z=j==0?-o:m-t+o;g.Box(x,yy,z,x+t,yy+1,z+t,W2);}for(int s=0;s<4;s++){if(Q>2)break;var w=Face(g,0,0,n,m,s);for(int q=0;q<n;q++)foreach(double u in new[]{q/(double)n,1-q/(double)n})w.Box(q,B(0.3)+(int)(u*(y-B(0.8))),V(1,1,0,0)-(int)(B(0.45)*(1-u)),q+1,B(0.3)+(int)(u*(y-B(0.8)))+V(3,2,1,1),V(3,2,1,1)-(int)(B(0.45)*(1-u)),W2);}});Platte(-0.8,-1.2,4.8,4.6,y,V(4,2,1,1),W,T,1);var m0=Bx(0.2,0.8,3.8,4.2,y,"2.3",0,-1,"-");m0.loft="o";int r=roofK;if(roofK==0)Dach(m0,6,0.28,0.5,0.4);else Dach(m0,4,0.6,0.5,0.4);roofK=r;Kant(m0,0.2);Rahm(m0,1.2);Fr(m0,0,". r2.2:0.7:1.9 .");Fr(m0,1,". w1.4:0.7:1.9 .");Fr(m0,3,". d1:0:2 .");Fr(m0,2,". w1:0.9:1.8 .");Rail(-0.8,-1.2,4.8,4.6,y,"frb");Do(5,()=>{int len=B(4.6),w0=B(1.2),x0=X(4.8),z0=X(1.4),t=V(2,1,1,1);for(int q=0;q<len;q++){int yy=y-V(1,1,0,0)-q*y/len;if(yy<1)break;g.Box(x0+q,Max(0,yy-V(2,1,1,1)),z0,x0+q+1,yy,z0+w0,q%V(8,4,3,2)==0?W2:W);foreach(int z in new[]{z0,z0+w0-t}){if(Q<3)g.Box(x0+q,yy+V(13,6,3,2),z,x0+q+1,yy+V(15,7,4,3),z+t,T);if(q%B(1.1)<t)g.Box(x0+q,0,z,x0+q+1,yy+V(13,6,3,2),z+t,T);}}});Do(7,()=>{var w=Of(m0,0);Reif(w,m0.Long(0)/2,y+V(6,3,2,1)+V(1,0,0,0),-X(2)-1);});Do(7,()=>{var g2=Face(g,X(-0.8),X(-1.2),X(4.8),X(4.6),0);Reif(g2,X(2.8),y+V(8,4,2,1),-1);});Flagge(3.6,1,-1,2.2);Schild0(m0,0,2,y+B(1.93),"",3);if(boats)Boot(-2.6,2,0,1,4,0,C);
  }
  /// <summary>The stern of a big ship on the shore: a door in its side, a house on its deck.</summary>
  void Tavern()
  {
   int l=X(8),dep=B(4),cx=X(8),cz=X(5),y=B(0.4);double bm=X(3.4);most=B(20);Do(1,()=>{for(int x=cx-l+B(2);x<cx+l;x+=B(2))g.Box(x,0,cz-B(1.2),x+B(0.6),y+V(3,2,1,1),cz+B(1.2),S2);foreach(int s in new[]{-1,1})for(int x=cx-l+B(3);x<cx+l-B(1);x+=B(3.4))for(int q=s<0&&x>cx-B(1.8)&&x<cx+B(1.4)?9999:0;q<B(1.6);q++)g.Box(x,q,cz+s*((int)(bm*0.95)+B(0.7)-q*B(0.8)/B(1.6))-V(3,2,1,0),x+V(5,3,1,1),q+V(3,2,1,1),cz+s*((int)(bm*0.95)+B(0.7)-q*B(0.8)/B(1.6))+V(3,2,1,1),W2);Rumpf(g.At(cx,y,cz),l,bm,dep,V(5,3,1,1),S,C,0.2,true);int dk=y+dep*86/100;for(int x=cx-l;x<cx+l;x++)for(int z=cz-(int)bm;z<cz+bm;z++)if(g.Get(x,dk,z)==0){bool lo=false,hi=false;for(int q=z;q>cz-bm-2&&!lo;q--)lo=g.Get(x,dk,q)!=0;for(int q=z;q<cz+bm+2&&!hi;q++)hi=g.Get(x,dk,q)!=0;if(lo&&hi)g.Box(x,dk-V(3,2,1,1),z,x+1,dk,z+1,((z+400)/V(4,3,2,2)&1)==0?W:Like(W));}});
   int yd=y+dep*86/100;var h=Bx(9.4,5-2.7,15.4,5+2.7,yd,nst>1?"2.9 2.6":"2.9",0,-1,"D");h.loft="o";Dach(h,3,0.7,0.4,0.35);Rahm(h,1.4);Kant(h,0.25);Fr(h,3,". w0.9:0.8:2.1 w0.9:0.8:2.1 w0.9:0.8:2.1 .");Fr(h,0,". w1:0.8:2.1 . w1:0.8:2.1 .");Fr(h,2,". w1:0.8:2.1 . w1:0.8:2.1 .");Fr(h,1,". d1.05:0:2.1 .");Schorn(13.4,6,0.8,0.8,1.2,S2);int yf=y+Max(1,B(1));Do(4,()=>{int hw=B(0.8),hh=B(2.05),z=0;while(z<cz&&g.Get(cx,yf+B(1),z)==0)z++;int zi=Max(z+B(2),cz-(int)(bm*0.42));for(int q=yf+1;q<yf+hh+V(10,5,2,1);q+=V(2,1,1,1)){int z1=0;while(z1<z&&g.Get(cx,q,z1)==0)z1++;z=z1;}int zf=z-B(0.5),rs=V(8,4,2,1);g.Box(cx-hw-V(5,3,1,1),0,zf,cx+hw+V(5,3,1,1),yf+hh+V(8,4,2,1),z+B(0.9),W2);g.Box(cx-hw,yf,zf,cx+hw,yf+hh,zi,0);for(int x=cx-hw;x<cx+hw;x++)for(int q=zf;q<zi;q++)if(g.Get(x,yf-1,q)==0)g.Box(x,yf-V(4,2,1,1),q,x+1,yf,q+1,W);var w=g.At(cx,0,zf);if(!doorsOpen||Q>1)Tuer(w,-hw,hw,yf,yf+hh,V(6,3,2,1),'d',1);int o=B(0.6);for(int q=0;q<o;q++)g.Box(cx-hw-V(8,4,1,1),yf+hh+V(8,4,2,1)-q/2,zf-q-1,cx+hw+V(8,4,1,1),yf+hh+V(10,5,3,2)-q/2,zf-q,R);for(int q=1;yf-q*rs>0;q++)g.Box(cx-hw-V(5,3,1,1),0,zf-q*rs,cx+hw+V(5,3,1,1),yf-q*rs,zf-(q-1)*rs,S2);foreach(int s in new[]{-1,1})for(int k=1;k<3;k++){int px=cx+s*B(1.4+k*1.5),r0=V(6,3,1,1),py=y+dep*55/100;int zz=0;while(zz<cz&&g.Get(px,py,zz)==0)zz++;if(zz>=cz)continue;for(int a0=-r0-V(2,1,0,0);a0<r0+V(2,1,0,0);a0++)for(int b0=-r0-V(2,1,0,0);b0<r0+V(2,1,0,0);b0++){double d=Sqrt(Sq(a0+0.5)+Sq(b0+0.5));if(d>r0+V(2,1,0,0)*0.9)continue;int z2=zz-B(0.3);while(z2<cz&&g.Get(px+a0,py+b0,z2)==0)z2++;if(z2<cz){g.Box(px+a0,py+b0,z2,px+a0+1,py+b0+1,z2+1,d<=r0?lamps?Lt:G:M);}}}});
   // a floor in the hull, tables, a winding stair to the deck
   Do(6,()=>{if(Q>1||roomsK>2)return;int lo=cz,hi=cz;for(int x=cx-l*6/10;x<cx+l*6/10;x++){bool door=Abs(x-cx)<B(1);if(!door){lo=hi=cz;while(lo>cz-bm&&g.Get(x,yf+2,lo-1)==0)lo--;while(hi<cz+bm&&g.Get(x,yf+2,hi)==0)hi++;}else while(hi<cz+bm&&g.Get(x,yf+2,hi)==0)hi++;for(int z=lo;z<hi;z++)for(int q=yf-Slab;q<yf;q++)g.Set(x,q,z,Fl);}int rz=(int)(bm*0.6);ways.Add((cx+B(0.35),cz-rz,yf));ways.Add((cx+B(0.35),cz,yf));int rs=B(1.1),sx=cx-B(0.4)-rs;Dreh(sx,cz,rs,105*PI/180,1,yf,yd,false);foreach(int q in new[]{yf,yd})steps.Add((sx-rs-B(0.7),cz-rs,sx+rs+B(0.7),cz+rs,q));if(inside&&roomsK==0){Moebel(cx+B(0.9),cz-rz,cx+l*6/10,cz+rz,yf,B(2),'L',3);}});
   // the stern with its gallery of windows, the rudder, the stump of a mast
   Do(4,()=>{int x1=cx+l,ya=y+dep*5/10,yb=y+dep*95/100;while(x1>cx&&g.Get(x1,(ya+yb)/2,cz)==0)x1--;int hw=(int)(bm*0.55),t=V(3,2,1,1);g.Box(x1+1,ya-t,cz-hw-t,x1+1+B(0.5),yb+t,cz+hw+t,W2);int k=V(5,5,3,2);for(int i=0;i<k;i++){int a0=cz-hw+Edge(2*hw,k,i)+t/2,b0=cz-hw+Edge(2*hw,k,i+1)-t+t/2;if(b0>a0)g.Box(x1+B(0.5),ya,a0,x1+1+B(0.5),yb,b0,lamps?Lt:G);}g.Box(x1+1,V(2,1,0,0),cz-V(2,1,1,0),x1+B(0.6),ya-t,cz+V(2,1,1,1),W2);int mx=cx-l*35/100;Drum(g,mx,cz,yd,yd+B(3.4),Vd(5,2.6,1.3,0.8),0,0,W2);g.Box(mx-V(1,1,0,0),yd+B(2.8),cz-B(2),mx+V(2,1,1,1),yd+B(3),cz+B(2),W2);if(lamps)foreach(int s in new[]{-1,1}){int z=cz+s*B(1.7);g.Box(mx,yd+B(2.3),z,mx+1,yd+B(2.8),z+1,M);g.Box(mx-V(2,1,0,0),yd+B(1.9),z-V(2,1,0,0),mx+V(2,1,1,1),yd+B(2.3),z+V(2,1,1,1),Lt);}int xb=cx-l;for(int q=0;q<B(3);q++)g.Box(xb-q,y+dep*118/100+q*4/10,cz-V(2,1,1,0),xb-q+V(8,4,2,2),y+dep*118/100+q*4/10+V(4,2,1,1),cz+V(2,1,1,1),W2);});Do(7,()=>{string t0=sign==""?Q<2?"TAVERN":"":sign;if(t0==""||Q>2)return;var rows=Letters(t0);int len=rows[0].Length;if(len==0)return;int k=Max(1,Min(X(5.6)/(len+2),V(3,2,1,1))),cx1=X(12.4),x1=cx1+(len*k+1)/2,z=X(5),yy=Hoch(cx1-B(1),z),t=V(2,1,1,1);foreach(int x in new[]{cx1-len*k/3,cx1+len*k/3})g.Box(x,yy-1,z,x+t,yy+B(0.3)+7*k,z+t,W2);g.Box(x1-len*k-k,yy+B(0.2),z-t,x1+k,yy+B(0.2)+9*k,z,W2);for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')g.Box(x1-(i+1)*k,yy+B(0.2)+(7-r)*k,z-t-1,x1-i*k,yy+B(0.2)+(8-r)*k,z-t,C2);});Fracht(9.6,-0.2,0,3);Fracht(3,0.4,0,2);if(flags)Flagge(5.2,5,yd+B(3.4),1.6);
  }
  void Racks()
  {
   int n=Parts(2);for(int i=0;i<n;i++){double z=i*5;Do(5,()=>{int l=X(9),t=V(4,2,1,1),h=B(2.9),dz=B(1.3),cz=X(z+1.6);for(int k=0;k<4;k++){int x=Sym(l,3,k,t,0);for(int q=0;q<h;q++)foreach(int s in new[]{-1,1})g.Box(x,q,cz+s*(dz-q*dz/h)-t/2,x+t,q+1,cz+s*(dz-q*dz/h)+t-t/2,W2);}g.Box(0,h-t,cz-t/2,l,h,cz-t/2+t,W2);foreach(double u in new[]{0.38,0.7})foreach(int s in new[]{-1,1}){int yy=(int)(h*u),zz=cz+s*(dz-(int)(dz*u));g.Box(0,yy,zz-V(2,1,0,0),l,yy+V(3,2,1,1),zz+V(2,1,1,1),W);if(load>0)for(int x=V(5,3,1,1);x<l-V(4,2,1,1);x+=V(5,3,2,2)){if(Hash01(x,(int)(z*3)+s+(int)(u*9),seed+101)<0.12)continue;int fl=V(9,5,2,1);g.Box(x,yy-fl,zz+s*V(2,1,1,1),x+V(3,2,1,1),yy,zz+s*V(2,1,1,1)+1,Hash01(x,s,102)<0.35?Ma("DaubPink"):Ma("Suevite"));if(Q==0){g.Box(x-1,yy-fl-2,zz+s*2,x,yy-fl,zz+s*2+1,Ma("Suevite"));g.Box(x+3,yy-fl-2,zz+s*2,x+4,yy-fl,zz+s*2+1,Ma("Suevite"));}}}});}
   // nets on poles
   Do(5,()=>{int x0=X(11),x1=X(17),z=X(1.6),h=B(2.6),t=V(3,2,1,1);foreach(int x in new[]{x0,(x0+x1)/2,x1-t})g.Box(x,0,z,x+t,h,z+t,W2);g.Box(x0,h,z,x1,h+t,z+t,W);if(load>0){Netz(x0+t,x1-t,h-1,z,B(1.7),Ma("DaubGreen"));Netz(x0+t+B(0.4),x1-t-B(1),h-1,z+t,B(1.2),Rope);}});if(load>1)Fracht(11.4,3.2,0,4);if(boats)Boot(14,6.4,0,0,4.6,0,C);
  }
  void Lock()
  {
   double l=7+Parts(2)*3.4;int y=(int)Round(B(3)*ky);double w0=3.4,gap=5;foreach(int sd in new[]{0,1}){int s0=sd;Do(0,()=>{int xa=X(s0==0?0:w0+gap),xb=xa+X(w0),zz=X(l),ch=V(10,5,2,1),lg=V(20,10,5,3),hw=V(14,7,3,2);for(int x=xa;x<xb;x++)for(int z=0;z<zz;z++)for(int yy=0;yy<y;yy++){int e=Min(Min(x-xa,xb-1-x),Min(z,zz-1-z));if(e>=hw&&yy<y-hw&&yy>0)continue;bool ends=z==0||z==zz-1;int u=(ends?x:z)+(yy/ch&1)*lg/2;if(e==0&&Q<2&&yy<y-V(6,3,0,0)&&(yy%ch==0||u%lg==0))continue;g.Set(x,yy,z,yy>=y-V(6,3,1,1)&&e<V(12,6,3,2)?T:yy==y-1?Hash01(x/V(12,6,3,2),z/V(12,6,3,2),103)<0.3?P2:P:Hash01(u/lg,yy/ch,104)<0.3?Like(S):S);}});}
   foreach(double z in new[]{2.2,l-2.6}){double zz=z;Do(5,()=>{int xa=X(w0),xb=X(w0+gap),c=(xa+xb)/2,half=c-xa,z0=X(zz),t=V(5,3,1,1),h=y+B(0.35),lean=B(0.9);foreach(int s in new[]{0,1}){for(int q=0;q<half;q++){int x=s==0?xa+q:xb-1-q,dz=doorsOpen?0:0;int zq=z0-q*lean/half+dz;for(int yy=V(2,1,0,0);yy<h;yy++){bool fr=yy>h-V(5,3,1,1)||yy%B(1)<V(3,2,1,1)||q<V(5,3,1,1)||q>=half-V(4,2,1,1);g.Box(x,yy,zq,x+1,yy+1,zq+t,fr?C:W2);}if(Q<3)g.Box(x,h,zq-V(4,2,1,0),x+1,h+V(2,1,1,1),zq+t,W);if(Q<3){g.Set(x,h+V(15,8,4,2),zq-V(4,2,1,0),M);if(q%B(1.2)<1)g.Box(x,h,zq-V(4,2,1,0),x+1,h+V(15,8,4,2),zq-V(4,2,1,0)+1,M);}}int bl=X(3),bt=V(8,4,2,1);for(int q=-B(1);q<bl;q++){int x=s==0?xa-q-1:xb+q;int zq=z0+q*lean/half+(q<0?0:0);g.Box(x,h+V(4,2,1,1),zq-bt/2,x+1,h+V(4,2,1,1)+bt,zq-bt/2+bt,q>bl-B(0.7)?T:W2);}int px=s==0?xa-V(8,4,2,1):xb;g.Box(px,y,z0-V(4,2,1,0),px+V(8,4,2,1),h+V(4,2,1,1),z0+V(4,2,1,1),W2);}});}
   if(nst!=0||l>11){var k=Bx(-0.2+w0*2+gap-3.2,l/2-1.6,w0*2+gap-0.2,l/2+1.6,y,nst>1?"2.5 2.3":"2.5",0,0,"O");k.loft="o";k.x0=X(w0+gap+0.8);Dach(k,5,0.7,0.4);Fr(k,1,". d1:0:2 .");Fr(k,0,". w1:0.8:2 .");Fr(k,2,". w1:0.8:2 .");Fr(k,3,". w1:0.8:2 .");Rahm(k,1.2);Kant(k,0.2);Schorn(w0+gap+2.4,l/2,0.5,0.5,0.7,S2);}Lampe(0.8,0.8,y);Lampe(w0*2+gap-0.8,l-0.8,y);foreach(double z in new[]{0.7,l-0.9}){Poller(2.6,z,y);Poller(w0+gap+0.8,z,y);}Do(5,()=>{int x=X(w0),w1=B(0.4),t=V(2,1,1,1),z=X(l/2);foreach(int s in new[]{-w1,w1-t})g.Box(x,0,z+s,x+t,y+V(6,3,1,1),z+s+t,M);for(int yy=V(4,2,1,1);yy<y;yy+=V(6,3,2,2))g.Box(x,yy,z-w1,x+t,yy+1,z+w1,M);});if(boats)Boot(w0+gap/2,l/2,0,1,5.4,0,C);Fracht(0.5,l/2,y,2);
  }
  void Boats()
  {
   int n=Parts(4);for(int i=0;i<n;i++){int k=new[]{0,2,1,5}[(i+seed-1)%4],h=k==2?B(0.75):0;double x=i%2*6.4+2.8,z=i/2*3.6+1.4;byte c=new[]{C,W,C2,W2}[i%4];if(k==2)Do(8,()=>{foreach(double d in new[]{-1.2,1}){int xx=X(x)+B(d),t=V(3,2,1,1),zz=X(z),w0=B(0.7),up=h;while(up<h+B(0.6)+3&&g.Get(xx,up,zz+(int)(w0*0.8))==0&&g.Get(xx,up,zz-(int)(w0*0.8))==0&&g.Get(xx,up,zz)==0)up++;g.Box(xx,h-t,zz-w0,xx+t,up,zz+w0,W2);foreach(int s in new[]{-w0,w0-t})for(int q=0;q<h;q++)g.Box(xx+(q-h)*2/9,q,zz+s,xx+(q-h)*2/9+t,q+1,zz+s+t,W2);}});Boot(x,z,h,0,4.6+0.4*(i%3),k,c);}Fracht(n>1?12.8:6.4,0.6,0,3);Do(7,()=>{if(Q>2||load==0)return;int x=X(n>1?13.4:7),z=X(4.6),t=V(3,2,1,1),h=V(20,10,5,3),hw=V(9,5,2,1);g.Box(x-t/2,0,z,x-t/2+t,h,z+t,M);g.Box(x-hw*2/3,h-V(5,3,1,1),z,x+hw*2/3,h-V(3,2,0,0),z+t,W2);for(int a0=-hw;a0<=hw;a0++){int yy=V(2,1,0,0)+a0*a0*V(6,3,1,1)/Max(1,hw*hw);g.Box(x+a0,yy,z,x+a0+1,yy+t,z+t,M);}});Lampe(-0.6,1,0);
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
  readonly List<(int x0,int z0,int x1,int z1)>pools=new List<(int,int,int,int)>();
  void Giebel(Mass m,int s,string word)=>Do(4,()=>{if(m.roof==null)return;var w=Of(m,s);int n=m.Long(s),y=m.Y1,top=y;while(top<y+B(14)&&w.Get(n/2,top,m.th-1)==m.wall)top++;int h=top-y;if(h<B(1.2))return;if(word=="g"){int t=V(4,2,1,1),bar=V(2,1,1,1),step=B(1.3),d=V(3,2,1,0);for(int x=V(8,4,1,1);x<n-V(8,4,1,1);x++){int hh=y;while(hh<top+1&&w.Get(x,hh,m.th-1)==m.wall)hh++;hh-=V(8,4,1,1);for(int yy=y-Slab+V(2,1,0,0);yy<hh;yy++){int k=Abs(2*x+1-n)/2;bool post=Q<3&&(k%step<bar||yy<y||hh-yy<=bar&&Q<2);w.Box(x,yy,0,x+1,yy+1,m.th,0);w.Set(x,yy,d,post?F:Pane(k/step+60));}}return;}double wd=word.Length>1?Num(word.Substring(1).Split(':')[0]):1;int wi=Max(1,Min(B(wd),n/3));if(((wi^n)&1)==1)wi++;double sill=word.IndexOf(':')>0?Num(word.Split(':')[1]):"aWw".IndexOf(word[0])>=0?0.5:0.4;int hi=Min(h-wi/2-V(6,3,1,1),B(sill+1.5));if(word[0]=='o')hi=Min(h-wi,B(0.4)+wi);if(hi-B(sill)<V(8,4,1,1))return;Teil(w,m,word[0],(n-wi)/2,(n-wi)/2+wi,y,h,(sill+"").Replace(',','.')+":"+(hi/(double)U).ToString(System.Globalization.CultureInfo.InvariantCulture),0,s*11+70,9);});
  public void Crumbs(int least)
  {
   if(!home.S.TryGetBounds(out int x0,out int y0,out int z0,out int x1,out int y1,out int z1))return;int nx=x1-x0+3,ny=y1-y0+3,nz=z1-z0+3;if((long)nx*ny*nz>int.MaxValue)return;var s=home.S;var big=new System.Collections.BitArray(nx*ny*nz);var seen=new HashSet<int>();var line=new List<int>();var gone=new List<int>();s.Visit((x,y,z,c)=>
   {
    int i0=((x-x0+1)*ny+y-y0+1)*nz+z-z0+1;if(big[i0]||seen.Contains(i0))return;line.Clear();line.Add(i0);var here=new HashSet<int>{i0};bool ok=false;for(int k=0;k<line.Count&&!ok;k++){int i=line[k],zz=i%nz,yy=i/nz%ny,xx=i/nz/ny;if(yy==1){ok=true;break;}for(int a0=-1;a0<2&&!ok;a0++)for(int b0=-1;b0<2&&!ok;b0++)for(int c0=-1;c0<2;c0++){int j=((xx+a0)*ny+yy+b0)*nz+zz+c0;if(big[j]){ok=true;break;}if(here.Contains(j)||s.Get(xx+a0-1+x0,yy+b0-1+y0,zz+c0-1+z0)==0)continue;here.Add(j);line.Add(j);if(line.Count>least){ok=true;break;}}}
    if(ok)foreach(int i in line)big[i]=true;else foreach(int i in line){seen.Add(i);gone.Add(i);}
   });
   foreach(int i in gone)s.Set(i/nz/ny-1+x0,i/nz%ny-1+y0,i%nz-1+z0,0);
  }
  // ---- the country: hay, fences, wheels, cupolas, vanes, silos ----
  int zaun,heu=1;byte Hy;
  void Rad(Pen p,int cx,int cy,int z,double r,int th,int spokes=8){for(int a0=(int)-r-1;a0<=r;a0++)for(int b0=(int)-r-1;b0<=r;b0++){double u=a0+0.5,v=b0+0.5,d=Sqrt(u*u+v*v);if(d>r)continue;double an=Atan2(u,v)/PI*spokes/2,f=Abs(an-Round(an))*2*PI/spokes*d;byte c=d>r-Vd(1,0.8,0,0)&&Q<2?M:d>r-Vd(3,2,1.1,1)?W2:d<Vd(3,1.6,0.8,0.6)?W:f<Vd(1,0.7,0.55,0.4)?W:(byte)0;if(c!=0)p.Box(cx+a0,cy+b0,z,cx+a0+1,cy+b0+1,z+th,c);}}
  static int Half0(double r)=>(int)Floor(Sqrt(Max(0,r*r-0.25))+0.5);
  void Leiter2(Pen w,int x,int y1,int out0){int lw=V(4,2,1,1),t=V(2,1,1,1);for(int y=0;y<y1;y++){int z=-out0+out0*y/Max(1,y1)-1;foreach(int e in new[]{x-lw,x+lw-t})if(w.Get(e,y,z)==0)w.Box(e,y,z,e+t,y+1,z+t,W);if(y%V(5,3,2,2)==V(3,1,1,1))for(int xx=x-lw;xx<x+lw;xx++)if(w.Get(xx,y,z)==0)w.Set(xx,y,z,W);}}
  void Rundwand(int cx,int cz,int y0,int y1,double r,int th,byte c,bool boards){byte c1=Like(c),c2=Like(c,1);int far=(int)r+1,sw=boards?V(4,2,1,1):V(8,4,2,1),sh=V(5,3,1,1);for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>r||d<=r-th)continue;double an=Atan2(x+0.5,-z-0.5)*r+4000;for(int y=y0;y<y1;y++){int j=(y-y0)/sh;double q=boards?Hash01((int)(an/sw),3,51):Hash01((int)((an+(j&1)*sw/2)/sw),j,52);g.Set(cx+x,y,cz+z,q<(boards?0.3:0.22)?c1:q>0.84&&!boards?c2:c);}}}
  void Kegel(int cx,int cz,int y,double r,double pitch,bool broken,double rw){double p=pitch*pitchK/100;most=Max(most,y+(int)(r*p*1.3)+B(4));Do(2,()=>{int f=(int)r+1,run=tiles==0||tiles==4?V(4,2,1,1):1;Cover(null,cx-f,cz-f,cx+f,cz+f,(x,z)=>{double d=Sqrt(Sq(x+0.5-cx)+Sq(z+0.5-cz));if(d>r)return int.MinValue;double e=Floor((r-d)/run+1)*run,k=r*0.4;return y+(int)Round(broken?e<k?e*p*1.7:k*p*1.7+(e-k)*p*0.6:e*p);},tiles==2?V(9,5,2,1):V(4,2,1,1),R,0,0);for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>rw||d<=rw-V(8,4,2,1))continue;for(int yy=y;yy<y+r*2&&g.Get(cx+x,yy,cz+z)==0;yy++)g.Set(cx+x,yy,cz+z,S);}});}
 }
}
