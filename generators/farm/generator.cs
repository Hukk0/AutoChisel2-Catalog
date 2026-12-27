using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class FarmGenerator:IShapeGenerator
{
 public string Name=>"Farm";
 public string DisplayName=>Lang.L("Farm","Ферма");
 public string Description=>Lang.L("Farm buildings and what stands on a farm, 38 kinds: barns with a broken roof, of red boards, of stone, of timber frame, of logs, a round one, one to drive through with pumpkins, one with a raised middle, one with a pointed roof, one on a slope with a ramp, a Dutch one, a half-round hangar with a tractor, farmhouses, a farm round a yard, a stable, a cowshed, a pigsty, a chicken coop, a sheepfold, dovecotes, granaries on stone mushrooms and on pillars, a corn crib, a hop kiln, a drying shed, hay barns and stacks, silos, an apiary, a cellar, wells, a wind pump, a kitchen garden with a scarecrow, a cart shed and a paddock. Roofs, walls, doors, lean-tos, silos, cupolas and vanes, hay and fences can be changed; in full size there are stalls, hay lofts with ladders and rooms inside.","Постройки фермы и всё, что на ней стоит, 38 видов: амбары с ломаной крышей, красный дощатый, каменный, фахверковый, рубленый, круглый, сквозной с тыквами, с приподнятой серединой, со стрельчатой крышей, на склоне с пандусом, голландский, полукруглый ангар с трактором, фермерские дома, крестьянский двор, конюшня, коровник, свинарник, курятник, овчарня, голубятни, зернохранилища на каменных грибках и на столбах, сушилка для кукурузы, хмелесушилка, сарай для табака, сенники и стога, силосные башни, пасека, погреб, колодцы, ветряной насос, огород с пугалом, навес для телег и загон. Меняются крыши, стены, ворота, навесы, силосные башни, башенки и флюгеры, сено и ограды; в полный рост внутри есть стойла, сеновалы с лесенками и комнаты.");

 static readonly string[]Kinds={
  "Gambrel|Barn with a broken roof and lean-tos|Амбар с ломаной крышей и навесами","Manor|Long farmhouse|Длинный фермерский дом","Chalet|Alpine farmhouse|Альпийский дом с зелёной крышей","Timber|Half-timbered barn|Фахверковый амбар","Court|Farm round a yard|Крестьянский двор","Red|Red barn with a silo|Красный амбар с силосной башней","Tithe|Great stone barn|Большой каменный амбар","Log|Log cattle shed|Рубленый хлев","Round|Round barn|Круглый амбар","Stable|Stable|Конюшня","Cow|Cowshed|Коровник",
  "Sty|Pigsty|Свинарник","Coop|Chicken coop|Курятник","Fold|Sheepfold|Овчарня","Dove|Dovecote tower|Голубятня-башня","Pole|Dovecote on a pole|Голубятня на столбе","Staddle|Granary on stone mushrooms|Зернохранилище на каменных грибках","Horreo|Storehouse on pillars|Кладовая на столбах","Crib|Corn crib|Сушилка для кукурузы","Hop|Hop kiln|Хмелесушилка","Tobacco|Drying shed for tobacco|Сушильный сарай для табака","Hay|Hay barns on posts|Сенники на столбах",
  "Stacks|Haystacks and bales|Стога и тюки","Silo|Silos|Силосные башни","Hives|Apiary|Пасека","Cellar|Cellar and smokehouse|Погреб и коптильня","Well|Well with a roof|Колодец под крышей","Sweep|Well with a sweep|Колодец-журавль","Pump|Wind pump with a tank|Ветряной насос с баком","Garden|Kitchen garden with a scarecrow|Огород с пугалом","Carts|Cart shed|Навес для телег","Paddock|Paddock|Загон с поилкой",
  "Pumpkin|Drive-through barn with pumpkins|Сквозной амбар с тыквами","Monitor|Barn with a raised middle|Амбар с приподнятой серединой","Gothic|Barn with a pointed vault|Амбар со стрельчатой крышей","Bank|Bank barn with a ramp|Амбар на склоне с пандусом","Dutch|Dutch barn with a huge roof|Голландский амбар с огромной крышей","Hangar|Round shed of ribbed steel|Полукруглый железный ангар"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Roofs={"Auto|As the kind has it|Как у вида","Gable|Two slopes|Двускатная","Broken|Broken slopes|Ломаная","Hip|Hipped|Вальмовая","Half|Half-hipped|Полувальмовая","Vault|Vault|Полукруглая","Shed|One slope|Односкатная"};
 static readonly string[]Tiles0={"Auto|As the kind has it|Как у вида","Tiles|Tiles|Черепица","Seams|Metal with seams|Металл с фальцем","Thatch|Thatch|Солома","Waves|Corrugated sheet|Волнистый лист","Shingles|Wooden shingles|Дранка","Smooth|Smooth|Гладкая"};
 static readonly string[]Skins={"Auto|As the kind has it|Как у вида","Plain|Smooth|Гладкие","Lying|Lying boards|Доски вдоль","Batten|Boards with battens|Доски с нащельниками","Planks|Upright planks|Вертикальные доски","Bricks|Mixed bricks|Пёстрый кирпич","Stones|Patches of stone|Пёстрый камень","Blocks|Cut stone|Тёсаный камень","Logs|Logs|Брёвна","Worn|Plaster falling off|Осыпавшаяся штукатурка","Clay|Clay|Глина","Plinth|Stone below|Каменный низ","Metal|Corrugated metal|Профлист","Shingles|Shingles|Чешуя из дранки"};
 static readonly int[]SkinNo={0,0,1,2,3,4,6,7,8,12,14,16,11,10};
 static readonly string[]Frames={"Auto|As the kind has it|Как у вида","None|None|Нет","Posts|Posts and rails|Стойки и перекладины","Corner|Braces at the corners|Раскосы по углам","All|Braces everywhere|Раскосы везде","Crosses|Crosses|Кресты"};
 static readonly string[]Leans={"Auto|As the kind has it|Как у вида","None|None|Нет","One|At one side|С одной стороны","Both|At both sides|С обеих сторон"};
 static readonly string[]Silos={"Auto|As the kind has it|Как у вида","None|None|Нет","One|One|Одна","Two|Two|Две"};
 static readonly string[]SiloForms={"Auto|As the kind has it|Как у вида","Wood|Staves with hoops|Клёпка с обручами","Concrete|Concrete with a metal dome|Бетон с железным куполом","Brick|Bricks|Кирпич","Metal|Sheet metal|Листовой металл"};
 static readonly string[]Ridges={"Auto|As the kind has it|Как у вида","None|Nothing|Ничего","Cupola|Cupola|Башенка","Vane|Vane|Флюгер","Both|Cupola with a vane|Башенка с флюгером"};
 static readonly string[]Hays={"Auto|As the kind has it|Как у вида","None|None|Нет","Some|Some|Немного","Much|Much|Много"};
 static readonly string[]Fences={"Auto|As the kind has it|Как у вида","Rails|Rails|Жерди","Pales|Pointed pales|Штакетник","Wattle|Wattle|Плетень","Stones|Dry stones|Каменная ограда","Boards|Boards|Доски","Stakes|Rough stakes|Частокол"};
 static readonly string[]Shades={"Auto|As the kind has it|Как у вида","None|None|Нет","Shutters|Shutters|Ставни"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Grounds={"None|Nothing|Ничего","Paved|Paved|Мощёный двор","Things|Paved, with a cart, barrels and bales|Мощёный двор с телегой, бочками и тюками","Fence|A fence round it|Ограда вокруг"};
 static readonly string[]Insides={"All|Stalls, hay, furniture|Стойла, сено, мебель","Rooms|Rooms without furniture|Комнаты без мебели","Floors|Only floors and stairs|Только этажи и лестницы","Empty|Empty|Пусто"};
 const string Stones="Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Purpleheart Cypress Aged Plaster DaubLight DaubTan DaubYellow DaubOrange DaubGreen DaubBrown Granite GraniteCobble GraniteBricks Andesite AndesiteCobble Limestone LimeCobble LimeAged LimeBricks Sandstone SandCobble Chalk ChalkCobble Claystone ClayCobble Suevite Conglomerate RedBrick OrangeBrick TanBrick BrownBrick Clinker Mudbrick Rammed Steel PaintRed PaintWhite PaintBlue PaintGreen PaintYellow PaintGrey PaintBlack";
 const string Covers="Auto Hay TileTan TileRed TileOrange TileBrown TileGray TileBlack TileFire TileCopper Slate Shale Lead Steel OldCopper Kimberlite Oak Larch Walnut Aged PaintGreen PaintTeal PaintRed PaintGrey";
 const string Woods="Auto Oak Birch Larch Pine Acacia Walnut Ebony Redwood Cypress Aged Plaster PaintWhite";
 const string Paints="Auto PaintWhite PaintGreen PaintTeal PaintBlue PaintRed PaintYellow DaubGreen DaubOrange TileRed OldCopper GreenMarble Walnut Plaster";
 const string Glasses="Auto Glass Quartz VintageGlass SmokyGlass BlueGlass GreenGlass BrownGlass YellowGlass";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size of the plan, %","Размер плана, %",100,70,160),Slider("parts","Bays, stalls, beds, hives in length (0: as the kind)","Пролётов, стойл, грядок, ульев в длину (0 — как у вида)",0,0,9),Slider("storeys","Storeys; height of the walls for barns (0: as the kind)","Этажей, у амбаров — высота стен (0 — как у вида)",0,0,6),Slider("high","Height of the storeys, % (doors stay above a man's height)","Высота этажей, % (двери не ниже роста игрока)",100,80,160),Slider("row","Buildings in a row","Построек в ряд",1,1,5),
  Menu("roof","Roof","Крыша",Roofs),Slider("pitch","Steepness of the roof, %","Крутизна крыши, %",100,50,200),Slider("eaves","Eaves, %","Свес крыши, %",100,0,250),Menu("tiles","Covering of the roof","Покрытие крыши",Tiles0),Menu("ridge","On the ridge","На коньке",Ridges),Menu("skin","Surface of the walls","Поверхность стен",Skins),Menu("beams","Timber frame on the walls","Балки на стенах",Frames),Menu("shade","Shutters","Ставни",Shades),Menu("doors","Doors","Двери и ворота",Doors0),
  Menu("lean","Lean-tos","Навесы по бокам",Leans),Menu("silo","Silos beside it","Силосные башни рядом",Silos),Menu("siloform","Form of the silos","Вид силосных башен",SiloForms),Menu("hay","Hay","Сено",Hays),Menu("fence","Fences (where there are any)","Ограды (где они есть)",Fences),new ShapeParameter{Id="text",Label=Lang.L("Words on the barn","Надпись на амбаре"),Type=ParameterType.TextInput,Default=""},Menu("ground","Round the building","Вокруг постройки",Grounds),Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("wall","Walls","Стены",Some(Stones)),Menu("wall2","Foot of the walls and stone","Низ стен и камень",Some(Stones)),Menu("trim","Trim","Отделка",Some(Stones)),Menu("cover","Roof material","Материал крыши",Some(Covers)),Menu("wood","Wood","Дерево",Some(Woods)),Menu("wood2","Beams and doors","Балки и двери",Some(Woods)),Menu("paint","Paint of doors and shutters","Краска дверей и ставней",Some(Paints)),Menu("glass","Glass","Стекло",Some(Glasses)),Check("mirror","Mirrored","Зеркально",false)};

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
 static void Dial(Pen w,int cx2,int cy2,double r,byte face,byte rim,byte hand,int o=1)
 {
  double cx=cx2/2.0,cy=cy2/2.0;if(r<6)
  {
   // small: a light face, a rim if there is room, two strokes for the hands
   int k=Max(1,(int)Round(r)),a=(int)Floor(cx-k+0.01),n=2*k+(cx2&1),b=(int)Floor(cy-k+0.01);for(int x=0;x<n;x++)for(int y=0;y<n;y++){double u=x+0.5-n/2.0,v=y+0.5-n/2.0,d=Sqrt(u*u+v*v);if(d>n/2.0+0.1)continue;w.Box(a+x,b+y,-o,a+x+1,b+y+1,1,k>2&&d>n/2.0-0.95?rim:face);}
   int mx=a+n/2,my=b+n/2;if(k>1){w.Box(mx,my,-o,mx+1,my+Max(1,k-1),1,hand);w.Box(mx,my,-o,mx+Max(1,k-1),my+1,1,hand);}return;
  }
  for(int x=(int)Floor(cx-r)-1;x<=cx+r+1;x++)for(int y=(int)Floor(cy-r)-1;y<=cy+r+1;y++)
   {
    double u=x+0.5-cx,v=y+0.5-cy,d=Sqrt(u*u+v*v);if(d>r)continue;double an=Atan2(u,v),one=PI/6,b=an-Round(an/one)*one;double edge=r>10?2:r>4?1.2:0.8;byte c=face;int f=o;
    if(d>r-edge){c=rim;f=o+1;}else if(r>4&&d>r*0.72&&Abs(d*Sin(b))<(r>10?1:0.6)&&d<r-edge-(r>10?0.7:0))c=hand;
    double Hand(double w2,double far){double along=u*Sin(w2)+v*Cos(w2),off=Abs(u*Cos(w2)-v*Sin(w2));return along>-r*0.12&&along<far?off:99;}if(Hand(-PI/3,r*0.5)<(r>10?1.3:0.7)||Hand(PI/3.0,r*0.74)<(r>10?0.9:0.6)){c=hand;f=o+(r>6?1:0);}
    w.Box(x,y,-f,x+1,y+1,1,c);
   }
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
  public Haus(Args a,Pen p,int no){this.a=a;g=home=p;Q=p.Q;U=p.U;sh=4-Q;kind=a["kind"];seed=a["seed"]+no*13;}
  // surface, timber frame, shutters, covering of the roof, lean-tos, silos, form of the silos, ridge, hay, fence
  /// <summary>How low the storeys of a kind may get, percent: its doors and eaves stay above the head of a player.</summary>
  static readonly int[]Low={80,80,80,80,85,80,80,85,80,85,85,80,80,95,80,80,80,80,80,90,100,80,80,80,80,90,80,80,80,80,90,80,80,80,85,90,95,80};
  static readonly string[]Usual={"6 0 0 2 2 0 0 0 1 0","0 0 0 4 0 0 0 0 1 0","12 1 1 1 1 0 0 1 1 5","0 2 0 0 0 0 0 0 1 0","0 2 0 0 0 0 0 0 1 0","3 0 0 4 0 1 1 3 1 4","7 0 0 0 0 0 1 0 1 3","8 0 0 2 0 0 0 0 1 0","3 0 0 4 0 0 0 3 1 4","4 0 0 0 0 0 0 1 1 0","4 0 0 3 0 0 3 1 1 0",
   "6 0 0 0 0 0 0 0 1 3","1 0 0 4 0 0 0 0 1 0","6 0 0 2 0 0 0 0 1 3","6 0 0 0 0 0 0 1 0 0","1 0 0 4 0 0 0 2 0 0","0 1 0 0 0 0 0 0 0 0","3 0 0 0 0 0 0 0 0 0","0 0 0 4 0 0 0 1 1 0","4 0 0 0 0 0 0 0 0 0","3 0 0 4 0 0 0 0 0 0","3 0 0 2 0 0 0 0 2 0",
   "0 0 0 2 0 0 0 0 2 0","0 0 0 4 0 2 1 0 0 0","1 0 0 4 0 0 0 0 0 1","6 0 0 4 0 0 0 0 0 0","6 0 0 4 0 0 0 0 0 0","6 0 0 4 0 0 0 0 0 2","0 0 0 4 0 0 0 0 0 0","0 0 0 4 0 0 0 0 0 1","3 0 0 0 0 0 0 0 1 0","1 0 0 4 0 0 0 0 1 0",
   "3 0 0 4 1 0 0 2 1 0","3 0 0 3 0 0 0 1 1 0","1 0 0 4 0 0 0 1 1 0","3 0 0 1 0 0 0 1 1 0","1 0 0 4 0 0 0 0 1 0","0 0 0 3 0 0 0 1 1 0"};
  static readonly string[]Blocks0={// walls | stone | trim | roof | wood | beams and doors | paint | glass
   "Suevite|GraniteCobble|Walnut|TileTan|Oak|Walnut|DaubGreen|Quartz","Plaster|GraniteCobble|Plaster|TileTan|Oak|Walnut|DaubGreen|Quartz","Plaster|Phyllite|Walnut|Kimberlite|Oak|Walnut|Kimberlite|Quartz","DaubLight|LimeCobble|Walnut|TileRed|Oak|Walnut|TileRed|Quartz","Plaster|LimeCobble|Ebony|TileOrange|Oak|Ebony|DaubGreen|Quartz","PaintRed|GraniteCobble|PaintWhite|TileGray|Oak|PaintWhite|PaintWhite|SmokyGlass","Limestone|LimeAged|LimeBricks|TileOrange|Oak|Walnut|DaubGreen|Quartz","Oak|GraniteCobble|Walnut|Hay|Oak|Walnut|DaubGreen|Quartz","PaintRed|LimeCobble|PaintWhite|TileGray|Oak|PaintWhite|PaintWhite|SmokyGlass","OrangeBrick|GraniteBricks|Plaster|TileRed|Oak|Walnut|DaubGreen|Quartz","RedBrick|GraniteBricks|Plaster|Steel|Oak|Walnut|DaubGreen|Glass",
   "LimeCobble|LimeAged|LimeBricks|TileRed|Oak|Walnut|DaubGreen|Quartz","Larch|GraniteCobble|Plaster|TileBrown|Larch|Walnut|PaintGreen|Glass","GraniteCobble|GraniteCobble|Granite|Hay|Oak|Walnut|DaubGreen|Quartz","Limestone|LimeAged|LimeBricks|TileRed|Oak|Walnut|DaubGreen|Quartz","PaintWhite|GraniteCobble|PaintWhite|TileRed|Oak|Walnut|PaintGreen|Quartz","RedBrick|Limestone|Walnut|TileOrange|Oak|Walnut|DaubGreen|Quartz","Oak|Granite|Walnut|TileOrange|Oak|Walnut|DaubGreen|Quartz","Aged|GraniteCobble|Aged|TileGray|Oak|Aged|PaintWhite|Quartz","RedBrick|OrangeBrick|PaintWhite|TileOrange|Larch|PaintWhite|PaintWhite|Quartz","Ebony|GraniteCobble|Walnut|TileGray|Walnut|Ebony|PaintWhite|SmokyGlass","Oak|GraniteCobble|Walnut|Hay|Oak|Walnut|DaubGreen|Quartz",
   "Oak|GraniteCobble|Walnut|Hay|Oak|Walnut|DaubGreen|Quartz","Larch|GraniteCobble|Plaster|TileGray|Oak|Walnut|PaintWhite|Quartz","Larch|GraniteCobble|Plaster|TileBrown|Oak|Walnut|PaintBlue|Quartz","GraniteCobble|AndesiteCobble|Granite|TileBrown|Oak|Walnut|DaubGreen|Quartz","GraniteCobble|AndesiteCobble|Granite|TileBrown|Oak|Walnut|DaubGreen|Quartz","LimeCobble|LimeAged|Limestone|TileBrown|Oak|Walnut|DaubGreen|Quartz","Oak|GraniteCobble|Walnut|TileBrown|Oak|Walnut|PaintRed|Quartz","Oak|GraniteCobble|Walnut|TileBrown|Oak|Walnut|TileRed|Quartz","Oak|GraniteCobble|Walnut|TileTan|Oak|Walnut|DaubGreen|Quartz","Larch|GraniteCobble|Walnut|TileBrown|Larch|Oak|PaintWhite|Quartz",
   "PaintRed|GraniteCobble|PaintWhite|TileBlack|Oak|Oak|PaintWhite|Quartz","Larch|GraniteCobble|PaintWhite|Steel|Oak|Walnut|PaintWhite|Quartz","PaintWhite|GraniteCobble|PaintWhite|TileGray|Oak|Walnut|PaintGreen|Quartz","PaintRed|LimeCobble|PaintWhite|TileGray|Oak|PaintWhite|PaintWhite|Quartz","Aged|GraniteCobble|Aged|TileBrown|Oak|Walnut|DaubGreen|Quartz","Steel|Suevite|PaintWhite|Steel|Oak|Lead|PaintGreen|Glass"};
  int parts,nst,ground,lean,silos,siloK,frame,fence;string sign;bool things,pool;
  int A(string id,int usual)=>a[id]>0?a[id]-1:usual;
  public int Left,Right,Gap;int plot0,plot1;
  void Lot(double x0,double x1){plot0=Min(plot0,X(x0));plot1=Max(plot1,X(x1));}
  void Setup()
  {
   var u=Array.ConvertAll(Usual[kind].Split(' '),int.Parse);var b=Blocks0[kind].Split('|');byte Mine(string menu,int i)=>Ma(a.Text(menu)=="Auto"?b[i]:a.Text(menu));
   S=Mine("wall",0);S2=Mine("wall2",1);T=Mine("trim",2);R=Mine("cover",3);R2=Like(R);W=Mine("wood",4);W2=Mine("wood2",5);C=Mine("paint",6);C2=Like(C)==C?Ma("DaubYellow"):Like(C);G=Mine("glass",7);F=Ma("Plaster")==S||Ma("PaintWhite")==S||S==Ma("PaintRed")?S==Ma("PaintRed")?T:W2:T;S3=Like(S);M=Ma("Iron");P=Ma("GraniteCobble");P2=Ma("Granite");L=Ma("Plaster");Fl=Ma("Larch");Wa=Ma("BlueGlass");Lt=Ma("YellowGlass");D2=Ma("DaubOrange");D=Ma("TileOrange");Hy=Ma("Hay");
   kx=a["size"]/100.0;ky=Max(a["high"],Low[kind])/100.0;nst=a["storeys"];parts=a["parts"];skin=a["skin"]>0?SkinNo[a["skin"]]:u[0];frame=A("beams",u[1]);shade=A("shade",u[2]);tiles=A("tiles",u[3]);lean=A("lean",u[4]);silos=A("silo",u[5]);siloK=A("siloform",u[6]);ridge=a["ridge"];ridgeU=u[7];heu=A("hay",u[8]);fence=u[9];zaun=a["fence"];roofK=new[]{0,3,7,4,10,8,5}[a["roof"]];pitchK=a["pitch"];eaveK=a["eaves"];sign=a.Text("text");ground=a["ground"]==3?0:a["ground"];things=ground==2;doorsOpen=a["doors"]==0;roomsK=a["inside"];inside=roomsK==0;bare0=Q>1||roomsK>2;pane=2;rail=5;rim=0;doorKind=0;more=Land;
  }
  byte D,D2;int ridgeU;
  int Parts(int usual)=>parts>0?parts:usual;
  /// <summary>The height of the walls of a barn.</summary>
  string Wand(double usual)=>Word(nst>0?1.7+1.3*nst:usual);
  static string Word(double b)=>b.ToString(System.Globalization.CultureInfo.InvariantCulture);
  static string Many(int n,double h)=>string.Join(" ",Array.ConvertAll(new int[Max(1,n)],q=>Word(h)));
  public void Plan()
  {
   Setup();switch(kind){case 0:Gambrel();break;case 1:Manor();break;case 2:Chalet();break;case 3:Timber();break;case 4:Court();break;case 5:Red();break;case 6:Tithe();break;case 7:Log();break;case 8:Round0();break;case 9:Stable();break;case 10:Cow();break;case 11:Sty();break;case 12:Coop();break;case 13:Fold();break;case 14:Dove();break;case 15:Pole();break;case 16:Staddle();break;case 17:Horreo();break;case 18:Crib();break;case 19:Hop();break;case 20:Tobacco();break;case 21:Hay();break;case 22:Stacks();break;case 23:Silo1();break;case 24:Hives();break;case 25:Cellar();break;case 26:Well();break;case 27:Sweep();break;case 28:Pump();break;case 29:Garden();break;case 30:Carts();break;case 31:Paddock();break;case 32:Pumpkin();break;case 33:Monitor();break;case 34:Gothic();break;case 35:Bank();break;case 36:Dutch();break;case 37:Hangar();break;}
   if(roomsK<3)Do(6,Rooms);int x0=int.MaxValue,x1=int.MinValue;foreach(var m in all){x0=Min(x0,m.x0);x1=Max(x1,m.x1);}if(all.Count==0){x0=0;x1=1;}Left=-Min(x0,plot0);Right=Max(x1,plot1);Gap=B(2.4);
  }
  public void Go(int at){g=home.At(at,0,0);shift=at;foreach(var m in all)most=Max(most,m.Y1);most+=B(14);DoAll();}
  /// <summary>What lies round a building when it is asked for.</summary>
  void Hof(double x0,double z0,double x1,double z1){Lot(x0+1,x1-1);if(a["ground"]==3){Zaeune(x0,z0,x1,z1,"fblr",fence,3);return;}if(ground==0)return;Garten(x0,z0,x1,0,z1,false);if(!things)return;Karren(x1-2.6,z0+1.6,0);Fass(x0+1.4,z0+1.2);Fass(x0+2.4,z0+1);Ding(x0+4.4,z0+1.2,0,0.6,0.6,1.2,p=>{Ballen(p,-V(8,4,2,1),0,-V(4,2,1,1),V(16,8,4,2),V(8,4,2,1),V(8,4,2,1));Ballen(p,-V(5,3,1,1),V(8,4,2,1),-V(4,2,1,1),V(16,8,4,2),V(8,4,2,1),V(8,4,2,1));});}
  /// <summary>Frames on all sides of a box, as the kind has them.</summary>
  void Rahm(Mass m,double one=1.6){if(frame==0)return;for(int i=0;i<m.N;i++)for(int s=0;s<4;s++)Fach(m,s,i,frame,W2,one);}
  /// <summary>Boards or stones at the corners in the colour of the trim.</summary>
  void Kant(Mass m,double wide=0.3)=>Ecken(m,Max(1,B(wide)),V(1,1,0,0),T);
  /// <summary>Words painted on the front of a barn.</summary>
  void Name0(Mass m,int s,int y,double wide){if(sign=="")return;Do(7,()=>{var rows=Letters(sign);int len=rows[0].Length;if(len==0||Q>2)return;var w=Of(m,s);int k=Max(1,B(wide*kx)/Max(1,len)),x1=m.Long(s)/2+(len*k+1)/2;k=Min(k,V(4,2,1,1));x1=m.Long(s)/2+(len*k+1)/2;byte c=S==Ma("PaintWhite")||S==Ma("Plaster")?W2:Ma("PaintWhite");for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')for(int u=0;u<k;u++)for(int v=0;v<k;v++){int x=x1-(i+1)*k+u,yy=y+(6-r)*k+v;for(int z=-V(1,1,1,1);z<1;z++)if(w.Get(x,yy,z)!=0&&(z<0||w.Get(x,yy,-1)==0)){w.Set(x,yy,z,c);break;}}});}
  /// <summary>Open sheds along the long sides of a barn that runs along z; y: their eaves.</summary>
  void Leans(Mass m,double wide,double high,bool closed,double z0,double z1){double x0=m.x0/(double)U/kx,x1=m.x1/(double)U/kx;for(int i=0;i<lean;i++){bool right=i==0;double a0=right?x0-wide:x1,b0=right?x0:x1+wide;if(closed){var q=Bx(a0,z0,b0,z1,0,Word(high),0,-1,"S");Schraeg(q,right);Fr(q,0,". d1.1:0:2 .");Fr(q,right?1:3,". n0.6:1.1:1.7*3 .");Rahm(q);}else{double zz0=z0,zz1=z1;Do(5,()=>{int k=Max(1,(int)Round((zz1-zz0)/3.2)),pw=V(5,3,1,1),xp=right?X(a0)+V(3,2,0,0):X(b0)-pw-V(3,2,0,0);for(int j=0;j<=k;j++){int zp=X(zz0)+Sym(X(zz1)-X(zz0),k,j,pw,V(3,2,0,0));g.Box(xp,0,zp,xp+pw,B(high*ky),zp+pw,W2);if(Q<3)for(int q=0;q<B(0.6);q++){int xx=right?xp+pw+q:xp-1-q;g.Box(xx,B(high*ky)-B(0.6)+q,zp,xx+1,B(high*ky)-B(0.6)+q+V(3,2,1,1),zp+pw,W2);}}g.Box(xp,B(high*ky)-V(3,2,1,1),X(zz0),xp+pw,B(high*ky),X(zz1),W2);});Pult(a0-(right?0.4:0),z0-0.3,b0+(right?0:0.4),z1+0.3,B(high*ky),right);}}}
  /// <summary>The roof of a closed lean-to.</summary>
  void Schraeg(Mass q,bool right){int r=roofK;roofK=0;Dach(q,right?17:18,0.36,0.35,0.3);roofK=r;}
  /// <summary>A sloping roof on posts that falls to the right or to the left.</summary>
  void Pult(double x0,double z0,double x1,double z1,int y,bool right,double pitch=0.36){int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1);Do(2,()=>{int run=tiles==0||tiles==4?V(4,2,1,1):1;Cover(null,ax,az,bx,bz,(x,z)=>{int e=right?x-ax:bx-1-x;return y+V(2,1,1,1)+(int)Round(pitch*run*(e/run+1));},tiles==2?V(8,4,2,1):V(4,2,1,1),R,tiles==2?(byte)0:W2,2);});}
  void SilosBy(double x,double z,double r,double high){for(int i=0;i<silos;i++){Silo0(x+i*(r*2+0.8),z,r,high*(i==0?1:0.86),siloK);Lot(0,x+i*(r*2+0.8)+r);}}
  // ---- parts of farm buildings ----
  /// <summary>H: a box door in two halves, the upper one open; F: a small hatch for hens or doves.</summary>
  bool Land(Pen w,Mass m,char k,int x0,int x1,int y,int h,int ya,int yb,int no,int lev)
  {
   if(a["paint"]>0&&"BLdDG".IndexOf(k)>=0){var c=(W,W2);W=C;W2=T==C?Like(C):T;if(k=='B'||k=='L')Scheune(w,x0,x1,ya,yb,m.th,k=='L',no);else{Tuer(w,x0,x1,ya,yb,m.th,k,no);Way(w,(x0+x1)/2,ya);}(W,W2)=c;return true;}if(k!='H')return false;byte W1=a["paint"]>0?C:W;int n=x1-x0,mid=ya+(yb-ya)*55/100,t=V(2,1,1,1);w.Box(x0,ya,-V(1,1,0,0),x1,yb,m.th,0);if(Q<3)for(int x=x0-t;x<x1+t;x++)for(int yy=ya;yy<yb+t;yy++)if((x<x0||x>=x1||yy>=yb)&&w.Get(x,yy,V(1,1,0,0))!=0)w.Box(x,yy,-V(1,1,0,0),x+1,yy+1,1,T);void Leaf(int a0,int ylo,int yhi,int z0){for(int x=0;x<n;x++)for(int yy=ylo;yy<yhi;yy++){int e=Min(Min(x,n-1-x),Min(yy-ylo,yhi-1-yy));double u=(x+0.5)/n,v=(yy+0.5-ylo)/(yhi-ylo);bool cr=Q<2&&Abs(u-v)*n<t*0.9;w.Box(a0+x,yy,z0,a0+x+1,yy+1,z0+t,e<t&&Q<3||cr?W2:(x/V(4,2,1,1)&1)==0?W1:Like(W1));}}bool weit=doorsOpen&&Q<2&&(x0<X(3)||Hash01(no,4,seed)<0.25);if(!weit)Leaf(x0,ya,mid,0);if(!doorsOpen)Leaf(x0,mid,yb,0);else if(Q<3){int a0=x1+t;bool free=w.Get(a0,mid,0)!=0&&w.Get(a0+n-1,mid,0)!=0&&w.Get(a0+n/2,mid+1,-1)==0&&w.Get(a0+n-1,mid+1,-1)==0;if(free){Leaf(a0,mid,yb,-t);if(weit)Leaf(a0,ya,mid,-t);}}Way(w,(x0+x1)/2,ya);return true;
  }
  /// <summary>Broad posts on a wall, a rail between them.</summary>
  void Pfosten(Mass m,int s,double step,double wide,byte c,bool rail0)=>Do(3,()=>{var w=Of(m,s);int n=m.Long(s),pw=Max(1,B(wide)),k=Max(1,(int)Round((n-pw)/(step*kx*U))),o=V(2,1,0,0);void Bm(int x0,int y0,int x1,int y1){for(int x=x0;x<x1;x++)for(int y=y0;y<y1;y++)if(w.Get(x,y,0)!=0)w.Box(x,y,-o,x+1,y+1,1,c);}for(int i=0;i<=k;i++){int x=Sym(n,k,i,pw,0);Bm(x,m.low,x+pw,m.Y1);}if(rail0)Bm(0,m.Y1-V(6,3,1,1),n,m.Y1);});
  /// <summary>Hay on the floor of a barn.</summary>
  void Innen(double x0,double z0,double x1,double z1,int y,double high){if(heu>0&&inside&&Q<2)Do(6,()=>{int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1);if(g.Get((ax+bx)/2,y+1,(az+bz)/2)==0)Heu(ax,az,bx,bz,y,B(high*(heu>1?1.5:1)));});}
  // ---- the kinds ----
  void Gambrel()
  {
   double l=Parts(4)*3.4;var m=Bx(0,0,9.4,l,0,Wand(3.6),0,-1,"-");Fr(m,0,". B3.4:0:3 .");Fr(m,2,". w1.2 . w1.2 .");for(int s=0;s<4;s++)if(frame==0)Pfosten(m,s,3.1,0.5,W2,true);if(lean<1)Fr(m,1,". w1.1*3.4 .");if(lean<2)Fr(m,3,". w1.1*3.4 .");Rahm(m);Sockel(m,0.4,S2);Dach(m,10,0.72,0.9,0.8);Giebel(m,0,"L1.5:0.5");Giebel(m,2,"w1.1:0.6");Leans(m,3.4,2.3,true,0.5,l-0.5);Reiter(4.7,l/2,1.7,ridgeU);Heuboden(m,true,2.7,0,2.9);Boxen(m,true);Innen(3.4,l-3,6,l-0.6,Slab,1.4);Name0(m,0,(int)Round(B(3.1)*ky),5);SilosBy(15,l-3,2,10);Hof(lean>0?-5:-2,-4,(lean>1?14.5:11.4)+silos*5,l+2);
  }
  void Manor()
  {
   string st=nst>0?Many(nst,3.1):"3.3 3";var m=Bx(0,0,12,8.6,0,st,0,-1,"LKBB");var l=Bx(12,0.9,22,7.8,0,nst>1||nst==0?"3.6":"3",0,-1,"DS");var q=Bx(3.2,8.6,8.8,13.4,0,st,0,-1,"OB");Dach(m,3,0.95,0.7,0.6);Dach(l,3,0.95,0.6,0.6);Dach(q,4,0.95,0.6,0.6,0,0,0.6,-1);l.loft="o";q.loft="-";foreach(var x in new[]{m,l,q}){Sockel(x,0.7,S2);Rahm(x);}Fr(m,0,". w1.2:0.8:2.4 . d1.3 . w1.2:0.8:2.4 . w1.2:0.8:2.4 .",". w1.3:0.6:2.3 w1.3:0.6:2.3 . w1.2:0.6:2.3 .");Fr(m,1,". w1.2:0.6:2.4 . x2.2 . w1.2:0.6:2.4 .");Fr(m,2,". x7 . w1.2 .",". x7 . w1.2 .");Fr(l,0,". w1.2 . d1.2 . w1.2 . w1.2 .");Fr(l,3,". w1.2 . w1.2 .");Fr(l,2,". w1.2 . w1.2 .");Fr(q,2,". w1.4:0.6:2.3 .");Fr(q,1,". w1.2 .");Fr(q,3,". w1.2 .");Giebel(m,1,"w1");Giebel(l,3,"w0.9");Giebel(q,2,"w1");
   Schorn(-0.55,4.3,1.3,1.6,1.5,S2,0,0);Schorn(17,4.35,1,1,1.2,S2);int y=B(0.5);Platte(1.4,-2.8,10.6,0,y,y,W,S2);Stufen(6.3,-2.8,0,2.6,y,0,S2);Vordach(1.4,10.6,0,3,3.1,0.22,3);Reiter(17,4.35,1.3,ridgeU);Name0(m,0,m.ys[1]-B(0.2),4);Hof(-3,-5,24,15.4);
  }
  void Chalet()
  {
   int y=B(0.7);string st=nst>0?Many(nst,3):"3.1 2.9";var m=Bx(0,0,11,13,y,st,0,-1,"LKBB");byte f0=S2,dk=W2;Do(0,()=>{g.Box(m.x0+V(5,3,1,0),0,m.z0+V(5,3,1,0),m.x1-V(5,3,1,0),y,m.z1-V(5,3,1,0),f0);foreach(int x in new[]{m.x0,m.x1-B(1)})foreach(int z in new[]{m.z0,m.z1-B(1)})g.Box(x,0,z,x+B(1),y,z+B(1),f0);});Dach(m,4,0.52,1.4,1.5);for(int i=0;i<=m.N;i++)Belt(m,i==0?y+V(6,3,1,1):m.ys[i],V(6,3,1,1),V(2,1,0,0),dk);Rahm(m,2.4);Fr(m,0,". w0.9:0.9:2.1 . w0.9:0.9:2.1 . d1.15 . w0.9:0.9:2.1 . w0.9:0.9:2.1 .",". r3.4:0.7:2 .");Stufen(5.5,0,0,1.8,y,0,S2);Fr(m,1,". w1.1:0.6:2.2 . w1.1:0.6:2.2 . w1.1:0.6:2.2 .",". w0.8:0.7:2 . w0.8:0.7:2 .");Fr(m,2,". w1 . w1 .");Fr(m,3,lean>0?"-":". w1.1 . d1.2 . w1.1 .",". w0.8 . w0.8 .");if(shade>0)Do(5,()=>{var w=Of(m,0);int c=m.Long(0)/2,y0=m.ys[Min(1,m.N-1)]+B(0.7),y1=y0+B(1.3),hw=B(1.7),sw=B(0.9);if(Q<3)foreach(int x in new[]{c-hw-sw-V(2,1,0,0),c+hw+V(2,1,0,0)}){w.Box(x,y0,-V(2,1,1,1),x+sw,y1,0,C);if(Q<2)for(int j=y0+2;j<y1-2;j+=V(4,2,1,1))w.Box(x+1,j,-V(2,1,1,1),x+sw-1,j+1,-V(1,0,0,0),0);}});
   for(int s=0;s<4;s++)Zungen(m,s,m.ys[0]+B(0.62),dk);var t=Bx(4.2,-0.3,6.8,3.4,m.Y1,"2.2",0,0,"-");Dach(t,4,0.7,0.4,0.5);Fr(t,0,". o1.7:0.4:2 .");Do(4,()=>{if(Q>1||roomsK>2)return;var w=Of(t,2);int c=t.Long(2)/2,hw=B(0.55);w.Box(c-hw,t.ys[0],0,c+hw,t.ys[0]+B(2.05),t.th,0);Way(w,c,t.ys[0]);});Ecken(t,V(4,2,1,1),V(1,1,0,0),dk);if(lean>0){var w=Bx(11,2.6,16.4,12.4,0,"3.2",0,-1,"SK");int r=roofK;roofK=0;byte r0=R;R=Ma("TileTan");Dach(w,18,0.34,0.9,0.9);R=r0;roofK=r;Fr(w,0,". d1.2 . w1.4:0.9:2.3 .");Fr(w,3,". w1.2 . w1.2 . w1.2 .");Fr(w,2,". w1.2 .");Belt(w,B(0.8),V(6,3,1,1),V(2,1,0,0),dk);Rahm(w,2.4);Sockel(w,0.5,S2,true);}Schorn(8.8,8.4,1.2,1.2,1.5,S2);if(lean==0)Stufen(11,7,3,1.6,y,0,S2);Reiter(5.5,8,1,ridgeU==1?1:ridgeU,0.6);
   if(things&&Q<3)Do(7,()=>{int x0=X(18.4),z0=X(3),h=B(2.6);for(int i=0;i<2;i++)g.Box(x0+i*B(4),0,z0,x0+i*B(4)+V(3,2,1,1),h,z0+V(3,2,1,1),W2);byte[]cs={Ma("DaubGreen"),Ma("TileRed"),Ma("Plaster"),Ma("PaintBlue")};for(int x=0;x<B(4);x++){double u=x/(double)B(4);int yy=h-V(4,2,1,1)-(int)Round(V(6,3,1,1)*4*u*(1-u));g.Set(x0+x,yy,z0+1,Ma("DaubTan"));int i=x*4/B(4);if(x-i*B(1)>V(2,1,1,1)&&x-i*B(1)<V(13,6,3,2))g.Box(x0+x,yy-B(0.9+0.3*(i&1)),z0+1,x0+x+1,yy,z0+2,cs[i&3]);}});Hof(-3,-4,lean>0?19:14,15);
  }
  void Timber()
  {
   double l=Parts(5)*2.9;var m=Bx(0,0,9.4,l,0,Wand(4.4),0,-1,"-");Rahm(m,1.5);Sockel(m,0.8,S2,true);Dach(m,4,1.15,0.8,0.6);Fr(m,0,". B3.4:0:3.4 .");string side=".";for(int i=0;i<Parts(5);i++)side+=i%3==1?" w1:1.7:2.7 .":" H1.4:0:2.4 .";Fr(m,1,lean>0?"-":side);Fr(m,3,lean>1?"-":side);Fr(m,2,". B2.6:0:2.8 .");Giebel(m,0,"L1.5:0.6");Giebel(m,2,"w1.1:0.7");Do(3,()=>{foreach(int s in new[]{0,2}){var w=Of(m,s);int n=m.Long(s),t=V(6,3,1,1);for(int j=1;j<3;j++){int y=m.Y1+B(j*1.7);for(int x=0;x<n;x++)if(w.Get(x,y,0)==m.wall&&w.Get(x,y+t,0)!=0)w.Box(x,y,-V(2,1,0,0),x+1,y+t,1,W2);}for(int y=m.Y1;y<m.Y1+B(7);y++)for(int x=n/2-t/2;x<n/2-t/2+t;x++)if(w.Get(x,y,0)==m.wall)w.Box(x,y,-V(2,1,0,0),x+1,y+1,1,W2);}});Leans(m,3,2.4,false,0.6,l-0.6);Reiter(4.7,l/2,1.4,ridgeU);Heuboden(m,true,2.7,0,3);Boxen(m,true);Name0(m,0,(int)Round(B(3.7)*ky),4);SilosBy(14.5,l-3,2,10);Hof(lean>0?-5:-2,-4,(lean>1?14:11.4)+silos*5,l+2);
  }
  void Court()
  {
   var h=Bx(0,0,11,8,0,nst>0?Many(nst,3):"3.2 2.8",0,-1,"LKBB");var gt=Bx(11,0.8,16.4,6.8,0,"4.6",0,-1,"-");var s0=Bx(16.4,0,27,8,0,"3.4",0,-1,"S");var b=Bx(0,18,27,26,0,"4.4",0,-1,"-");var r=Bx(0,8,6.6,18,0,"3.2",0,-1,"-");var l=Bx(20.4,8,27,18,0,"3.2",0,-1,"-");gt.loft=s0.loft=r.loft=l.loft="o";Heuboden(b,false,0,7*kx,7*kx,0.3);foreach(var m in new[]{h,gt,s0,b,r,l}){Rahm(m,1.6);Sockel(m,0.7,S2,true);}Dach(h,3,1.1,0.6,0.6);Dach(gt,3,1.1,0.6,0.02);Dach(s0,3,1.1,0.6,0.6);Dach(b,3,1.15,0.6,0.6);Dach(r,4,1,0.5,0.02,0,0,0.6,2);Dach(l,4,1,0.5,0.02,0,0,0.6,2);
   Fr(h,0,". w1.1 . w1.1 . d1.3 . w1.1 . w1.1 .",". w1*2.2 .");Fr(h,1,". w1.1 . w1.1 .",". w1 . w1 .");Fr(h,2,". x6.4 . w1.1 .",". x6.4 . w1.1 .");Fr(gt,0,". u3.4:0:3.6 .");Fr(gt,2,". u3.4:0:3.6 .");Fr(s0,0,". w0.9:1.4:2.4*2.4 .");Fr(s0,2,". d1.2 . x6.4 .");Fr(s0,3,". w0.9:1.4:2.4 . w0.9:1.4:2.4 .");Fr(b,0,". x6 . B3.2:0:3.4 . w1:1.6:2.6 . B3.2:0:3.4 . x6 .");Fr(b,1,". w1:1.6:2.6 . w1:1.6:2.6 .");Fr(b,3,". w1:1.6:2.6 . w1:1.6:2.6 .");Fr(b,2,". w1:1.6:2.6*4 .");Fr(r,3,". H1.4:0:2.4*2.6 .");Fr(l,1,". H1.4:0:2.4*2.6 .");Fr(r,1,". n0.7:1.6:2.2*2.6 .");Fr(l,3,". n0.7:1.6:2.2*2.6 .");Giebel(h,1,"w1:0.6");Giebel(b,1,"L1.3:0.6");Giebel(b,3,"L1.3:0.6");Giebel(s0,3,"w1:0.6");Schorn(4,4,1,1,1.2,S2);Boxen(r,true);Boxen(l,true);Innen(1.2,19.4,4.6,24.8,Slab,1.6);Innen(22.4,19.4,25.8,24.8,Slab,1.4);Reiter(13.7,3.8,1.3,ridgeU);Reiter(13.5,22,1.3,ridgeU);
   if(ground>0)Do(1,()=>{for(int x=X(6.6);x<X(20.4);x++)for(int z=X(8);z<X(18);z++)g.Box(x,0,z,x+1,Slab,z+1,Hash01(x/V(8,4,2,1),z/V(8,4,2,1),53)<0.3?P2:P);});if(things){Do(5,()=>Heu(X(8),X(14.4),X(10.6),X(16.8),Slab,B(1)));Trog(17.6,10,2,true,Wa);}Name0(gt,0,(int)Round(B(3.8)*ky),3.6);SilosBy(30,22,2,10);Hof(-2,-4,29+silos*5,28);
  }
  void Red()
  {
   double l=Parts(4)*3.6;var m=Bx(0,0,10,l,0,Wand(4.6),0,-1,"-");byte w0=W,tr=T;W=S;Fr(m,0,". B4:0:3.7 .");Fr(m,2,". B3:0:3.2 .");Giebel(m,0,"L1.8:0.5");W=w0;string sd=". w0.9:1.5:2.6*2.6 .";Fr(m,1,lean>0?"-":sd);Fr(m,3,lean>1?"-":sd);Rahm(m);Dach(m,10,0.72,0.8,0.8);Kant(m);Belt(m,m.Y1,V(4,2,1,1),V(1,1,0,0),tr);Sockel(m,0.6,S2,true);Giebel(m,2,"w1.2:0.8");Leans(m,3.4,2.6,false,0.6,l-0.6);Nase(m,0.8,1.3);if(l>18){Reiter(5,l*0.28,1.7,ridgeU);Reiter(5,l*0.72,1.7,ridgeU);}else Reiter(5,l/2,1.8,ridgeU);Heuboden(m,true,2.7,0,3);Boxen(m,true);Name0(m,0,m.Y1+V(2,1,0,0),6);SilosBy(lean>1?17:13.4,l-3.4,2.4,12);Hof(lean>0?-5:-2,-4,(lean>1?14:12)+silos*6,l+2);
  }
  void Tithe()
  {
   int n=Parts(6);double l=n*4.2;int mid=n/2;double px=mid*4.2;var m=Bx(0,2.4,l,12,0,Wand(4.4),0,-1,"-");Dach(m,3,1.15,0.5,0.4);var p=Bx(px-0.2,-0.6,px+4.4,2.4,0,nst>0?Word(1.9+1.3*nst):"4.6",0,-1,"-");Dach(p,4,1.15,0.5,0.4,0,0,0.6,1);Fr(p,0,". B3.2:0:3.8 .");Do(4,()=>{g.Box(p.x0+p.th,Slab,p.z1-p.th,p.x1-p.th,Q<2?Min(p.Y1,m.Y1):Slab+B(3.4),m.z0+m.th,0);});foreach(int s in new[]{0,2}){int ss=s;for(int i=0;i<n;i++)if(s==2||i!=mid)Fenster0(m,s,(i+0.5)*4.2);Do(5,()=>{var w=Of(m,ss);int len=m.Long(ss),bw=Max(1,B(0.8)),h=B(3.6*ky);for(int i=0;i<=n;i++){int x=Sym(len,n,i,bw,0);if(w.Get(x+bw/2,B(1),-V(4,2,1,1))!=0)continue;for(int y=0;y<h;y++){int d=B(y<h*45/100?1:0.55);if(y>=h-V(8,4,1,1))d-=(y-h+V(8,4,1,1))*d/V(9,5,2,2);if(d>0)w.Box(x,y,-d,x+bw,y+1,0,y==h*45/100-1||y==h-V(8,4,1,1)-1?S3:S);}}});}
   foreach(int s in new[]{1,3}){Giebel(m,s,"n0.6:0.8");Fenster0(m,s,5.2);Fenster0(m,s,9.2);}Rahm(m);m.loft=p.loft="o";Heuboden(m,false,0,(mid-1>0?mid-1:0.8)*4.2*kx,(n-mid-2>0?n-mid-2:0.8)*4.2*kx);Boxen(m,false);Reiter(l/2,7.2,1.4,ridgeU);Name0(p,0,p.Y1-B(0.4),3.4);SilosBy(l+3,8,2,10);Hof(-3,-5,l+3+silos*5,15);void Fenster0(Mass q,int s,double at)=>Do(4,()=>{var w=Of(q,s);int x=X(at)-(s%2==0?q.x0:q.z0),hw=Max(1,V(3,2,1,1)),y0=B(1.4),y1=B(3);if(Zu(w,x-hw,x+hw,y0,y1,q.th))return;int o=V(4,2,0,0);for(int i=0;i<o;i++)w.Box(x-hw-o+i,y0-o+i,i,x+hw+o-i,y1+o-i,i+1,0);w.Box(x-hw,y0,0,x+hw,y1,q.th,0);if(Q==2)w.Box(x-hw,y0,1,x+hw,y1,2,W2);});
  }
  void Log()
  {
   double l=Parts(3)*3;var m=Bx(0,0,8,l,0,Wand(3),0,-1,"-");Dach(m,4,0.8,0.9,0.9);Rahm(m);m.loft="o";Heuboden(m,true,0,0,l*kx*0.45,2.4);Fr(m,0,". d1.6:0:2.2 . n0.7:1.5:2 .");Fr(m,1,". n0.7:1.5:2*3 .");Fr(m,3,lean>0?"-":". n0.7:1.5:2*3 .");Fr(m,2,". n0.7:1.5:2 .");Giebel(m,0,"L1.3:0.3");Do(1,()=>{int t=V(3,2,1,1),h=V(7,4,1,1);for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),st=V(12,6,3,2);for(int x=0;x<n;x+=st)w.Box(x,0,-t,Min(n,x+st-V(2,1,0,0)),h-(int)(Hash01(x,s,54)*V(3,2,1,0)),1,Hash01(x,s,55)<0.4?Like(S2):S2);}});if(lean>0){var q=Bx(8,0.8,11.4,l-0.6,0,"2.2",W,5>0?3:0,"-");int r=roofK;roofK=0;Dach(q,18,0.4,0.5,0.6);roofK=r;Fr(q,0,". u1.8:0:1.9 .");}Reiter(4,l/2,1.2,ridgeU);Boxen(m,true);if(Q<3)Do(5,()=>{int x0=m.x1+V(2,1,0,0);if(lean==0){byte w1=Like(W);int r=V(4,2,1,1),h=B(1.3),z0=B(1.2),z1=Min(m.z1-B(1),z0+B(4));for(int z=z0;z<z1;z++)for(int y=0;y<h;y++){bool gap=Q<2&&(z%r==0&&y%r==0);if(!gap)g.Box(x0,y,z,x0+B(0.7),y+1,z+1,Hash01(z/r,y/r,56)<0.4?W2:Hash01(z/r,y/r,57)<0.5?W:w1);}}});Name0(m,0,B(2.4),3);SilosBy(13,l-3,1.8,9);Hof(-2.4,-4,(lean>0?13:10.4)+silos*5,l+2);
  }
  void Round0()
  {
   double r0=7.4;int cx=X(r0),cz=X(r0),h=(int)Round(B(Num(Wand(4.4)))*ky);double r=X(r0);Lot(0,2*r0);most=h+B(14);byte tr=T;Do(1,()=>{Rundwand(cx,cz,0,h,r,V(8,4,2,1),S,true);Drum(g,cx,cz,0,B(0.6),r+V(1,1,0,0),V(9,5,2,1),0,S2);if(Q<3)Drum(g,cx,cz,0,Slab,r-1,0,0,Fl);Drum(g,cx,cz,h-V(4,2,1,1),h,r,Q<2?r*0.48:0,0,W);});Do(4,()=>{int m0=12;for(int k=0;k<m0;k++){double an=k*2*PI/m0;int hw=k==0?B(1.8):V(7,4,1,1),y0=k==0?0:B(1.6),y1=k==0?B(3.3):B(2.8);if(Q>2&&k%2==1)continue;for(double a0=-hw-V(3,2,1,0);a0<hw+V(3,2,1,0);a0+=0.5)for(int y=y0-(k==0?0:V(3,2,1,0));y<y1+V(3,2,1,0);y++){bool inn=a0>=-hw&&a0<hw&&y>=y0&&y<y1;for(int d=-1;d<V(8,4,2,1);d++){double q=r-0.5-d;int px=(int)Floor(cx+Sin(an)*q+Cos(an)*(a0+0.25)),pz=(int)Floor(cz-Cos(an)*q+Sin(an)*(a0+0.25));if(g.Get(px,y,pz)==0&&d>=0)continue;if(!inn){if(d==0)g.Set(px,y,pz,tr);}else g.Set(px,y,pz,k==0||d!=V(3,2,1,0)?(byte)0:Q<2&&(Abs(a0)<0.6||y==(y0+y1)/2)?tr:G);}}}var w=g.At(cx,0,cz-(int)r);byte w0=W;W=S;if(!doorsOpen||Q>1)Scheune(w,-B(1.8),B(1.8),0,B(3.3),V(4,3,2,1),false,0);W=w0;if(Q>1||!doorsOpen)for(int x=-B(1.8);x<B(1.8);x++)for(int y=0;y<B(3.3);y++)if(w.Get(x,y,1)==0)w.Set(x,y,Min(1,V(3,2,1,0)),S3);});Kegel(cx,cz,h,r+B(0.7)*eaveK/100.0,0.72,roofK==0||roofK==7,r);Reiter(r0,r0,2,ridgeU,1.2);Do(6,()=>
   {
    if(Q>1||roomsK>2)return;double ri=r*0.52,rm=X(2.2);if(heu>0&&inside)Schober(cx,cz,Slab,rm,Min(B(heu>1?5:4),h),false);int far=(int)r+1,bar=V(2,1,1,1),hr=V(16,8,4,2);for(int k=0;k<12;k++){double an=(k+0.5)*PI/6;int px=cx+(int)Round(Sin(an)*(ri+V(4,2,1,1))),pz=cz-(int)Round(Cos(an)*(ri+V(4,2,1,1)));g.Box(px-bar,Slab,pz-bar,px+bar,h-Slab,pz+bar,W2);}
    var up=new List<(int,int,int,int)>();Aufgang(cx+(int)ri+B(0.3),cz-B(3),cx+(int)(r*0.88),cz+B(3),Slab,h,up,null,-1,2);if(up.Count==0)Aufgang(cx+(int)ri-B(0.6),cz-B(3),cx+(int)(r*0.92),cz+B(3),Slab,h,up,null,-1,2);int hh=B(1.2),rim0=V(8,4,2,1);
    for(int x=-far;x<far;x++)for(int z=-far;z<far;z++)
     {
      double d=Sqrt(Sq(x+0.5)+Sq(z+0.5)),an=Atan2(x+0.5,-z-0.5)/PI*6,f=Abs(an-Round(an-0.5)-0.5)*PI/6*d;int xx=cx+x,zz=cz+z;if(d>=r-rim0)continue;if(d>=ri&&d<ri+bar){g.Box(xx,h+hr-bar,zz,xx+1,h+hr,zz+1,W2);g.Box(xx,h+hr/2,zz,xx+1,h+hr/2+1,zz+1,W2);if(f<bar)g.Box(xx,h,zz,xx+1,h+hr,zz+1,W2);}
      if(!inside)continue;int sec=(int)Floor(an+12.5)%12;if(heu>0&&d>ri+B(1.1)&&!(up.Count>0&&xx>up[0].Item1-bar&&zz>up[0].Item2-B(0.6)&&zz<up[0].Item4+B(0.6))&&Hash01(sec,7,seed)<0.55+0.25*heu){double e=Min(1,Min(d-ri-B(1.1),r-rim0-d+B(0.5))/B(0.8));int t=(int)(B(heu>1?1.7:1.1)*(0.5+0.5*e)+Hash01(xx/3,zz/3,seed)*bar);for(int i=0;i<t&&g.Get(xx,h+i,zz)==0;i++)g.Set(xx,h+i,zz,Hash01(xx*3+i,zz,34)<0.25?Ma("TileTan"):Hy);}
      if(Abs(an)<0.8||sec==3)continue;double m0=rm+B(0.5),m1=m0+B(0.45);if(d>=m0&&d<m1&&g.Get(xx,Slab+1,zz)==0){bool ed=d<m0+bar||d>=m1-bar;g.Box(xx,Slab,zz,xx+1,Slab+(ed?V(10,5,1,1):V(8,4,1,1)),zz+1,ed?W:Hy);}else if(d>=m1&&d<m1+B(2)&&f<bar*0.6&&Abs(Abs(an-3)-0.5)>0.2){for(int i=0;i<B(1.2);i++)if(i%V(5,3,1,1)!=V(4,2,9,9)&&g.Get(xx,Slab+i,zz)==0)g.Set(xx,Slab+i,zz,W);}else if(heu>0&&d>=m1&&d<m1+B(2)&&Hash01(xx,zz,45)<0.6&&g.Get(xx,Slab,zz)==0)g.Set(xx,Slab,zz,Hy);
     }
   });SilosBy(2*r0+3,r0,2.2,12);Hof(-2,-4,2*r0+2+silos*6,2*r0+2);
  }
  void Stable()
  {
   int n=Parts(5);double l=n*3.1;var m=Bx(0,0,l,6.8,0,Wand(3.2),0,-1,"-");string s0=".";for(int i=0;i<n;i++)s0+=" H1.5:0:2.5 .";Fr(m,0,s0);Fr(m,2,". w0.9:1.4:2.3*3.1 .");Fr(m,1,". w1:1.2:2.3 .");Fr(m,3,". w1:1.2:2.3 .");Dach(m,3,0.8,0.4,0.5);Rahm(m);Kant(m,0.4);Giebel(m,1,"L1.2:0.4");Giebel(m,3,"L1.2:0.4");Vordach(-0.4,l+0.4,0,2,3.1,0.24,3.1);Reiter(l/2,3.4,1.8,ridgeU,1.6);if(ridge==0&&Q<3)Do(5,()=>{int c=X(l/2),z=X(3.4)-B(0.9),y=Hoch(c,X(3.4));while(y>0&&g.Get(c,y,z)==0)y--;int yy=m.Y1;while(yy<most&&g.Get(c,yy,z-1)!=0)yy++;var w=g.At(c,0,z);int r=V(8,4,2,1);if(y>yy+r)Dial(w,0,2*(y-V(8,4,2,1)),r,Ma("Plaster"),M,M,1);});if(inside)Do(6,()=>{if(Q>1)return;for(int i=1;i<n;i++){int x=X(i*3.1),t=V(3,2,1,1);g.Box(x,Slab,m.th,x+t,Slab+B(1.5),m.z1-m.th-B(1.6),W);}for(int i=0;i<n-(n>2?1:0);i++)for(int x=X(i*3.1)+m.th;x<X((i+1)*3.1)-V(4,2,1,1);x++)for(int z=m.th;z<X(4);z++)if(heu>0&&g.Get(x,Slab,z)==0&&Hash01(x,z,58)<0.7)g.Set(x,Slab,z,Hy);});Speicher(m,true,(n-1)*3.1+0.3,l-0.5/kx);Name0(m,1,B(2.6),3);if(things)Trog(l*0.5,-3.4,2.4,true,Wa);SilosBy(l+3,4,1.8,9);Hof(-2,-5,l+2+silos*5,9);
  }
  void Cow()
  {
   int n=Parts(7);double l=n*3.2;var m=Bx(0,0,l,9.6,0,Wand(3.4),0,-1,"-");Fr(m,0,". w1.9:1.3:2.3*3.2 .");Fr(m,2,". w1.9:1.3:2.3*3.2 .");Fr(m,1,". B3:0:2.9 .");Fr(m,3,"-");m.loft="o";Dach(m,3,0.45,0.6,0.5);Rahm(m);Belt(m,B(1.1),V(3,2,1,1),V(1,1,0,0),T);Giebel(m,1,"w1.4:0.3");int kr=Max(1,n/2);for(int i=0;i<kr;i++)Reiter((i+0.5)*l/kr,4.8,1.2,ridgeU,0.7);var q=Bx(l,1.6,l+5,7.6,0,"2.9",0,-1,"X");q.loft="o";Dach(q,3,0.45,0.4,0.4);Fr(q,0,". d1.2 . w1.2 .");Fr(q,3,". w1.4 . w1.4 .");Boxen(m,false,2.2);Name0(m,1,B(3),4);if(lean>0){Pult0();}SilosBy(l+8,4.8,2.4,13);Hof(-2,-4,l+7+silos*6,12);void Pult0(){Vordach(0,l,0,2.6,3,0.25,3.2);}
  }
  void Sty()
  {
   int n=Parts(4);double one=2.8,l=n*one;var m=Bx(0,3.4,l,6.6,0,"2.2",0,-1,"-");m.loft="o";if(roofK==0)Dach(m,6,0.42,0.4,0.3);else Dach(m,3,0.8,0.4,0.3);Rahm(m);string f=".";for(int i=0;i<n;i++)f+=" u1:0:1.3 .";Fr(m,0,f);Fr(m,2,". n0.6:1:1.5*2.8 .");Lot(0,l);Do(1,()=>{int t=V(7,4,2,1),h=B(1.1),z1=X(3.4),gw=B(1);for(int i=0;i<=n;i++){int x=i==n?X(l)-t:X(i*one)-(i==0?0:t/2);g.Box(x,0,0,x+t,h,z1,S);g.Box(x,h,0,x+t,h+V(2,1,1,0),z1,T);if(i==n)break;int x1=i==n-1?X(l)-t:X((i+1)*one)-t/2,c=(x+t+x1)/2;foreach(var(a0,b0)in new[]{(x+t,c-gw/2),(c-gw/2+gw,x1)}){g.Box(a0,0,0,b0,h,t,S);g.Box(a0,h,0,b0,h+V(2,1,1,0),t,T);}for(int xx=c-gw/2;xx<c-gw/2+gw;xx++)for(int y=V(1,1,0,0);y<h;y++)if(y%V(5,3,1,1)!=V(4,2,9,9))g.Set(xx,y,V(2,1,0,0),y>h-V(3,2,1,1)||xx==c-gw/2||xx==c-gw/2+gw-1?W2:W);}for(int x=0;x<X(l);x++)for(int y=0;y<h;y++)for(int z=0;z<z1;z++)if(g.Get(x,y,z)==S&&Hash01(x/V(6,3,1,1),y/V(4,2,1,1),z/V(6,3,1,1)+59)<0.3)g.Set(x,y,z,S3);});for(int i=0;i<n;i++)Trog((i+0.5)*one+0.6,1.9,1.3,false,Ma("DaubTan"),0.45);if(heu>0)Do(7,()=>{for(int i=0;i<n;i++)for(int x=X(i*one)+B(0.6);x<X((i+1)*one)-B(0.6);x++)for(int z=B(2);z<X(3.4);z++)if(g.Get(x,0,z)==0&&Hash01(x,z,60)<0.5*heu)g.Set(x,0,z,Hy);});Reiter(l/2,5,1,ridgeU);Hof(-2,-3,l+2,9);
  }
  void Coop()
  {
   int y=B(0.8);var m=Bx(0,0,3.6,3,y,"2",0,-1,"-");m.loft="o";Dach(m,3,0.75,0.35,0.35);Kant(m,0.2);foreach(double x in new[]{0.15,3.45})foreach(double z in new[]{0.15,2.85})Post(x,z,0,y,0.25,W2);Rahm(m,1.2);Fr(m,0,". u0.6:0:0.8 . w0.9:0.6:1.4 .");Fr(m,1,". d0.8:0:1.5 .");Do(5,()=>{var w=Of(m,0);int n=m.Long(0),t=V(2,1,1,1),c=n/4,len=B(1.6);int cc=-1;for(int x=0;x<n&&cc<0;x++)if(w.Get(x,y+Slab+1,0)==0){int e=x;while(e<n&&w.Get(e,y+Slab+1,0)==0)e++;cc=(x+e)/2;}if(cc<0)cc=c;for(int i=0;i<len;i++){int yy=y+Slab-1-i*(y+Slab)/len;if(yy<0)break;w.Box(cc-V(4,2,1,1),Max(0,yy-1),-i-1,cc+V(4,2,1,1),yy+1,-i,i%V(5,3,2,2)==0?W2:W);}var b=Of(m,3);int bn=m.Long(3),bh=B(0.8),bd=B(0.7);b.Box(V(5,3,1,1),y+V(4,2,1,0),-bd,bn-V(5,3,1,1),y+bh,0,W);for(int i=0;i<bd+V(2,1,0,0);i++)b.Box(V(3,2,1,1),y+bh+(bd-i)/3,-i-1,bn-V(3,2,1,1),y+bh+(bd-i)/3+V(2,1,1,1),-i,R);});Schraube();if(fence>=0)Do(5,()=>{int x0=X(-0.2)-X(Parts(3)*1.9),z0=0,x1=X(0),z1=X(3),h=B(1.5),pw=V(3,2,1,1);for(int s=0;s<3;s++){var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0,k=Max(1,(int)Round(n/(1.6*U)));for(int x=0;x<n;x++){bool post=false;for(int i=0;i<=k;i++){int a0=Sym(n,k,i,pw,0);post|=x>=a0&&x<a0+pw;}for(int yy=0;yy<h;yy++){bool rim0=yy<pw||yy>=h-pw;if(post||rim0)w.Box(x,yy,0,x+1,yy+1,pw,W2);else if(Q==0?(x+yy)%4==0||(x-yy+400)%4==0:Q==1?(x+yy)%3==0||(x-yy+300)%3==0:(x+yy)%2==0)w.Set(x,yy,Min(1,pw-1),Ma("Steel"));}}}for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++)if(Q==0?(x-x0)%4==0||z%4==0:Q==1?(x-x0)%3==0||z%3==0:(x+z&1)==0)if(g.Get(x,h-1,z)==0)g.Set(x,h-1,z,Ma("Steel"));});Lot(-0.2-Parts(3)*1.9,4.6);if(things)Trog(6,-1,1,true,Ma("DaubTan"),0.3);Reiter(1.8,1.5,0.7,ridgeU,0.5);Hof(-1-Parts(3)*1.9,-3,6,4.6);void Schraube(){}
  }
  void Fold()
  {
   double l=Parts(4)*3.2;int k0=zaun>0?zaun-1:3;int z=zaun;Zaeune(0,0,l,10,"frl",k0,2.2);zaun=z;Lot(0,l);var m=Bx(0,6,l,10,0,"2.8",0,-1,"-");m.loft="o";int r=roofK;if(roofK==0)Dach(m,6,0.42,0.5,0.4);else Dach(m,3,0.7,0.5,0.4);roofK=r;Do(4,()=>{int c=Parts(4);var w=Of(m,0);int n=m.Long(0),pw=B(0.4);w.Box(0,0,0,n,m.Y1-Slab,m.th,0);for(int i=0;i<=c;i++){int x=Sym(n,c,i,pw,0);w.Box(x,0,0,x+pw,m.Y1,pw,W2);if(Q<3)for(int q=0;q<B(0.6);q++)foreach(int s in new[]{-1,1}){int xx=s<0?x-1-q:x+pw+q;if(xx>=0&&xx<n)w.Box(xx,m.Y1-B(0.6)+q-V(4,2,1,1),0,xx+1,m.Y1-B(0.6)+q,V(3,2,1,1),W2);}}w.Box(0,m.Y1-V(4,2,1,1),0,n,m.Y1,V(5,3,1,1),W2);});Do(7,()=>{for(int i=0;i<2;i++){int cx=X(l*(i==0?0.28:0.7)),cz=X(3.2),n=B(1),h=B(1),t=V(2,1,1,1);if(i==1&&l<9)break;foreach(int s in new[]{-1,1})for(int q=0;q<h;q++){int d=q*B(0.5)/h+V(1,1,0,0);for(int x=-n;x<n;x++)if(Q>2||x%V(4,3,2,2)==0||q>=h-t||q<t)g.Set(cx+x,B(0.4)+q,cz+s*d-(s<0?1:0),W);}foreach(int x in new[]{cx-n,cx+n-t})foreach(int s in new[]{-1,1})for(int q=0;q<B(0.5);q++)g.Box(x,q,cz+s*(B(0.5)-q)-1,x+t,q+1,cz+s*(B(0.5)-q)+1,W2);if(heu>0)for(int x=-n+t;x<n-t;x++)for(int q=t;q<h+V(3,2,1,1);q++)for(int d=-q*B(0.5)/h;d<q*B(0.5)/h;d++)if(g.Get(cx+x,B(0.4)+q,cz+d)==0)g.Set(cx+x,B(0.4)+q,cz+d,Hy);}});Trog(l*0.5,4.8,2,true,Wa);if(heu>0&&Q<3)Do(7,()=>{for(int x=m.x0+m.th;x<m.x1-m.th;x++)for(int zz=m.z0;zz<m.z1-m.th;zz++)if(g.Get(x,Slab,zz)==0&&g.Get(x,Slab-1,zz)!=0&&Hash01(x,zz,61)<0.6)g.Set(x,Slab,zz,Hy);});Hof(-2,-3,l+2,12);
  }
  void Dove()
  {
   int cx=X(3.4),cz=X(3.4),h=(int)Round(B(2.7*(nst>0?nst:3))*ky);double r=X(3);Lot(0.2,6.6);most=h+B(12);Do(1,()=>{Rundwand(cx,cz,0,h,r,V(9,5,2,1),S,false);Drum(g,cx,cz,h-V(3,2,1,1),h,r,0,0,S);});Do(5,()=>{int yb=h*62/100;Drum(g,cx,cz,yb,yb+V(4,2,1,1),r+V(4,2,1,1),V(6,3,1,1),0,T);Drum(g,cx,cz,h-V(5,3,1,1),h,r+V(3,2,1,1),V(8,4,2,1),0,T);for(int j=0;j<3;j++)for(int k=0;k<10;k++){if(Q>1&&(j==1||Q>2&&k%2==1))continue;double an=(k+(j&1)*0.5)*PI/5;int y=yb+V(12,6,3,2)+j*V(13,7,2,2);if(y>h-V(12,6,2,1))continue;for(double q=r+0.5;q>r-V(6,4,1,1);q-=0.5){int px=(int)Floor(cx+Sin(an)*q),pz=(int)Floor(cz-Cos(an)*q);if(g.Get(px,y,pz)!=0)g.Box(px-V(2,1,0,0),y,pz-V(2,1,0,0),px+V(2,1,1,1),y+V(5,3,1,1),pz+V(2,1,1,1),Q<2?(byte)0:W2);}}});Do(4,()=>{var w=g.At(cx,0,cz-(int)r+1);int hw=Max(1,B(0.55));w.Box(-hw-V(4,2,1,1),0,-V(3,2,1,1),hw+V(4,2,1,1),B(2.3),V(5,3,1,1),T);w.Box(-hw,0,-V(3,2,1,1),hw,B(2),V(10,6,2,1),0);if(!doorsOpen||Q>1)Tuer(w,-hw,hw,0,B(2),V(10,6,2,1),'d',1);});Kegel(cx,cz,h,r+B(0.6)*eaveK/100.0,0.95,false,r);Do(6,()=>
   {
    // nests all round, a post that turns with arms and ladders to reach them
    if(Q>1||roomsK>2)return;double ri=r-V(9,5,2,1);int far=(int)r+1,p=V(8,5,2,2),b=V(4,2,1,1),ya=B(0.9),yb=h-V(8,4,1,1),t=V(2,1,1,1);for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d<ri-0.5){g.Box(cx+x,h-V(4,2,1,1),cz+z,cx+x+1,h,cz+z+1,0);continue;}if(d>ri+V(5,3,1,1))continue;double an=Atan2(x+0.5,-z-0.5)*ri;for(int y=ya;y<yb;y++){int row=(y-ya)/p,u=(int)Floor(an+4096+(row&1)*p/2)%p,v=(y-ya)%p;if(u<b&&v>V(2,1,0,0)&&v<V(7,4,2,2))g.Set(cx+x,y,cz+z,0);}}
    if(!inside)return;int arm=(int)ri-V(8,4,2,1),top=h;while(top<most&&g.Get(cx,top,cz)==0)top++;g.Box(cx-t,0,cz-t,cx+t,top,cz+t,W2);foreach(int y in new[]{B(1),h*45/100,h-B(0.9)})g.Box(cx-arm,y,cz-1,cx+arm,y+b,cz+1,W2);foreach(int s in new[]{-1,1})foreach(int e in new[]{-V(5,3,1,1),V(5,3,1,1)-t})g.Box(cx+s*arm-(s>0?t:0),s>0?V(4,2,1,1):B(0.8),cz+e,cx+s*arm+(s>0?0:t),h-B(0.6),cz+e+t,W);foreach(int s in new[]{-1,1})for(int y=B(1);y<h-B(0.6);y+=V(6,3,2,2))g.Box(cx+s*arm-(s>0?t:0),y,cz-V(5,3,1,1),cx+s*arm+(s>0?0:t),y+1,cz+V(5,3,1,1),W);
   });Do(5,()=>{int top=Hoch(cx,cz)-V(8,4,2,1),lh=B(1.3);double lr=Max(1.2,B(0.75));Drum(g,cx,cz,top,top+lh,lr,0,0,S);if(Q<3)for(int s=0;s<8;s++){double an=s*PI/4;for(int y=top+V(9,5,2,1);y<top+lh-V(3,2,1,1);y++)for(double q=lr+0.5;q>lr-V(5,3,1,1);q-=0.5){int px=(int)Floor(cx+Sin(an)*q),pz=(int)Floor(cz-Cos(an)*q);g.Box(px-V(1,1,0,0),y,pz-V(1,1,0,0),px+1,y+1,pz+1,Q<2?(byte)0:W2);}}int rh=Max(1,(int)(lr*1.3));for(int i=0;i<rh;i++)Drum(g,cx,cz,top+lh+i,top+lh+i+1,Max(0.75,(lr+V(4,2,1,1))*(1-i/(double)rh)),0,0,R);if(ridgeU>0&&ridge!=1||ridge>1)Fahne(cx,cz,top+lh+rh);});Hof(-2,-4,9,9);
  }
  void Pole()
  {
   int cx=X(1.4),cz=X(1.4),y=(int)Round(B(2.4)*ky),n=Max(1,nst>0?nst:2);double r=Max(1.5,X(0.85));Lot(0,2.8);int hh=B(0.75);most=y+n*hh+B(4);Do(5,()=>{int pw=V(4,2,1,1),t=V(2,1,1,1),e=(int)r+V(3,2,1,1);g.Box(cx-pw/2,0,cz-pw/2,cx-pw/2+pw,y,cz-pw/2+pw,W2);if(Q<3)for(int s=0;s<4;s++){var w=g.At(cx,0,cz,s);for(int q=0;q<B(0.7);q++)w.Box(-t/2,y-B(0.7)+q,-q-pw/2-1,-t/2+t,y-B(0.7)+q+V(3,2,1,1),-q-pw/2,W2);}for(int i=0;i<n;i++){int y0=y+i*hh;Drum(g,cx,cz,y0,y0+t,e,0,8,W2);Drum(g,cx,cz,y0+t,y0+hh,r,0,8,S);for(int k=0;k<8;k++){if(Q>2&&k%2==1)continue;double an=k*PI/4;for(double q=r+1;q>r-V(3,2,1,1);q-=0.5){int px=(int)Floor(cx+Sin(an)*q),pz=(int)Floor(cz-Cos(an)*q);if(g.Get(px,y0+t+V(3,1,0,0),pz)!=0)g.Box(px-V(1,1,0,0),y0+t+V(2,1,0,0),pz-V(1,1,0,0),px+1,y0+t+V(6,3,1,1),pz+1,Q<2?(byte)0:W2);}}}int yt=y+n*hh,rh=Max(2,(int)(e*1.2*pitchK/100));for(int i=0;i<rh;i++)Drum(g,cx,cz,yt+i,yt+i+1,Max(0.75,(e+V(2,1,0,0))*(1-i/(double)rh)),0,8,R);if((ridgeU&2)>0&&ridge!=1&&ridge!=2||ridge>2)Fahne(cx,cz,yt+rh);});Hof(-1.6,-1.6,4.4,4.4);
  }
  /// <summary>A stone like a mushroom.</summary>
  void Pilz(int cx,int cz,int h,double r){int ch=Max(1,h/4);for(int y=0;y<h-ch;y++)Drum(g,cx,cz,y,y+1,Max(0.75,r*(0.62-0.2*y/(double)h)),0,0,S2);for(int i=0;i<ch;i++)Drum(g,cx,cz,h-ch+i,h-ch+i+1,Max(1,r*Sqrt(1-Sq(i/(double)(ch+1)))),0,0,T==S2?S3:Like(S2));}
  void Staddle()
  {
   int y=B(1.05);double l=Parts(2)*3.4;int nx=Parts(2)+1;Do(1,()=>{for(int i=0;i<nx;i++)for(int j=0;j<3;j++)Pilz(X(0.7+i*(l-1.4)/(nx-1)),X(0.7+j*2.3),y-V(4,2,1,1),Vd(9,4.6,2.3,1.2));g.Box(0,y-V(4,2,1,1),0,X(l),y,X(6),W2);});var m=Bx(0,0,l,6,y,nst>1?"2.8 2.4":"2.8",0,-1,"S");m.loft="o";Rahm(m,1.3);Belt(m,y+V(5,3,1,1),V(5,3,1,1),V(1,1,0,0),W2);Fr(m,0,". n0.6:1.4:2 . d1.3:0:2 . n0.6:1.4:2 .");Dach(m,5,0.95,0.6,0.6);Stufen(l/2,0,0,1.7,y,0,S2);Reiter(l/2,3,1,ridgeU);Hof(-2,-5,l+2,8);
  }
  void Horreo()
  {
   int n=Parts(3);double l=n*2.8;int y=(int)Round(B(1.9)*ky);Do(1,()=>{for(int i=0;i<=n;i++)for(int j=0;j<2;j++){int cx=X(0.6+i*(l-1.2)/n),cz=X(j==0?0.6:3.8),pw=Max(1,B(0.28));for(int k=0;k<y-V(8,4,2,1);k++){int q=Max(1,pw-k*pw/(3*y));g.Box(cx-q,k,cz-q,cx+q,k+1,cz+q,S2);}Drum(g,cx,cz,y-V(8,4,2,1),y-V(4,2,1,1),Vd(10,5,2.4,1.4),0,0,Like(S2));}g.Box(-V(2,1,0,0),y-V(4,2,1,1),-V(2,1,0,0),X(l)+V(2,1,0,0),y,X(4.4)+V(2,1,0,0),W2);});var m=Bx(0,0,l,4.4,y,nst>1?"2.5 2":"2.5",0,-1,"S");m.loft="o";Fr(m,0,". n0.25:0.4:2*0.8 .");Fr(m,2,". n0.25:0.4:2*0.8 .");Fr(m,1,". d1.1:0:1.9 .");Fr(m,3,"-");Kant(m,0.35);Belt(m,m.Y1,V(5,3,1,1),V(1,1,0,0),T);Rahm(m,1.4);Dach(m,3,0.62,0.45,0.4);Do(5,()=>{foreach(int s in new[]{0,1}){int x=s==0?m.x0-B(0.2):m.x1+B(0.2)-V(3,2,1,1),z=X(2.2),yy=Hoch(x,z),t=V(3,2,1,1);g.Box(x,yy,z-t/2,x+t,yy+B(s==0?0.9:0.6),z-t/2+t,S2);if(s==0&&Q<3)g.Box(x,yy+B(0.5),z-B(0.3),x+t,yy+B(0.5)+t,z+B(0.3),S2);}});Stufen(0,2.2,1,1.5,y,0,S2);Lot(-2.2,l);Reiter(l/2,2.2,0.8,ridgeU);Hof(-4.4,-3,l+2,6.4);
  }
  // ---- barns of other countries and times ----
  /// <summary>A pumpkin with its ribs and stalk.</summary>
  void Kuerbis(double x,double z,int y,double r)=>Ding(x,z,y,r,r,r*1.7,p=>{double q=Max(1,B(r)),h=q*0.78;byte c1=Ma("PaintOrange"),c2=Ma("DaubOrange");for(int a0=(int)-q;a0<q;a0++)for(int b0=0;b0<2*h;b0++)for(int c0=(int)-q;c0<q;c0++){double an=Atan2(a0+0.5,c0+0.5)*5/PI,rib=Abs(an-Floor(an)-0.5)*2,u=Sq((a0+0.5)/q)+Sq((c0+0.5)/q)+Sq((b0+0.5-h)/h);if(u<1-(Q<2?0.12*rib*rib:0))p.Set(a0,b0,c0,rib>0.72&&Q<2?c2:c1);}p.Box(0,(int)(2*h)-1,0,V(2,1,1,1),(int)(2*h)+V(3,2,1,1),V(2,1,1,1),Ma("PaintGreen"));});
  /// <summary>Rafters or bent ribs on the inside of a roof whose ridge runs from the front to the back; one: how far apart, in blocks; fuss: they stand on the floor before the walls.</summary>
  void Sparren(Mass m,double one,byte c,bool fuss=false)=>Do(6,()=>
  {
   if(Q>1||m.roof==null||roomsK>2)return;int zi=m.z0+m.th,zj=m.z1-m.th,n=Max(2,(zj-zi)/B(one)),w=V(4,2,1,1),d=(tiles==2?V(10,5,2,1):V(4,2,1,1))+V(5,3,1,1),xi=m.x0+m.th,xj=m.x1-m.th;
   for(int i=0;i<=n;i++){int z=zi+Sym(zj-zi,n,i,w,0);for(int x=xi;x<xj;x++)for(int zz=z;zz<z+w;zz++){int top=m.roof(x,zz),aus=2*x<xi+xj?x-d:x+d,low=aus<xi||aus>=xj?fuss?m.ys[0]:m.Y1:Max(m.Y1,Min(top-d,m.roof(aus,zz)));for(int y=low;y<top;y++)if(g.Get(x,y,zz)==0)g.Set(x,y,zz,c);}}
  });
  /// <summary>An old tractor, three blocks long; x, z: its middle, its nose looks to the front.</summary>
  void Traktor(double x,double z,byte c)=>Ding(x,z,0,0.95,1.6,1.9,p=>
  {
   byte rf=Ma("PaintBlack"),nb=Ma("PaintYellow"),st=Ma("Steel");int a=V(2,1,1,1);void Rund(int zc,double r,int x0,int x1,byte k){int e=(int)Ceiling(r);for(int v=-e;v<e;v++)for(int y=0;y<2*e;y++)if(Sq(v+0.5)+Sq(y+0.5-r)<r*r)p.Box(x0,y,zc+v,x1,y+1,zc+v+1,k);}
   void Achse(int zc,double r,double nabe,int xa,int xb){foreach(int f in new[]{-1,1}){int x0=f<0?-xb:xa,x1=f<0?-xa:xb;Rund(zc,r,x0,x1,rf);int e=(int)Ceiling(nabe);for(int v=-e;v<e;v++)for(int y=-e;y<e;y++)if(Sq(v+0.5)+Sq(y+0.5)<nabe*nabe)p.Box(x0,(int)r+y,zc+v,x1,(int)r+y+1,zc+v+1,nb);}p.Box(-xa,(int)r-a,zc-a,xa,(int)r+a,zc+a,st);}
   int h0=B(0.55),h1=B(1.15),hw=B(0.32),nose=-B(1.35),tail=B(1);Achse(B(0.75),Vd(11.5,5.8,2.9,1.5),Vd(5.5,2.8,1.2,0.6),B(0.45),B(0.45)+V(6,3,1,1));Achse(nose+B(0.35),Vd(6.5,3.4,1.7,1),Vd(3,1.6,0.8,0.5),B(0.4),B(0.4)+V(4,2,1,1));
   p.Box(-hw,h0,nose,hw,h1,-B(0.05),c);for(int y=h0+a;y<h1-a;y+=V(3,2,1,1))p.Box(-hw+a,y,nose,hw-a,y+1,nose+1,rf);p.Box(-hw+a,h0-V(3,2,1,1),nose+a,hw-a,h0,tail,st);p.Box(-hw-a,h0,-B(0.05),hw+a,h0+a,tail,c);p.Box(-V(1,1,0,0),h1,-B(0.85),V(1,1,1,1),B(1.75),-B(0.85)+a,st);
   foreach(int f in new[]{-1,1}){int x0=f<0?-B(0.45)-V(6,3,1,1):B(0.45)-a,r=B(0.85);for(int v=-r;v<r;v++){int y=B(0.72)+(int)Sqrt(Max(0,r*r-Sq(v+0.5)));p.Box(x0,y,B(0.75)+v,x0+V(8,4,2,2),y+a,B(0.75)+v+1,c);}int xx=f<0?-B(0.45):B(0.45)-a;for(int v=-r;v<r;v++)p.Box(xx,h0,B(0.75)+v,xx+a,B(0.72)+(int)Sqrt(Max(0,r*r-Sq(v+0.5))),B(0.75)+v+1,c);}
   p.Box(-B(0.22),h0+a,B(0.45),B(0.22),B(0.85),B(0.85),rf);p.Box(-B(0.22),B(0.85),B(0.8),B(0.22),B(1.2),B(0.8)+a,rf);for(int i=0;i<B(0.35);i++)p.Box(-V(1,1,0,0),h1-a+i/2,i-B(0.05),V(1,1,1,1),h1+i/2,i-B(0.05)+1,st);int zl=B(0.3),yl=h1-a+B(0.35)/2;for(int v=-B(0.2);v<B(0.2);v++)for(int q=-B(0.2);q<B(0.2);q++){double e=Sqrt(Sq(v+0.5)+Sq(q+0.5));if(e<B(0.2)&&e>B(0.2)-a-0.5||Q<2&&(v==0||v==-1)&&e<B(0.2))p.Box(v,yl,zl+q,v+1,yl+V(1,1,1,1),zl+q+1,rf);}
  });
  void Pumpkin()
  {
   // one drives in at one gable and out at the other; lofts for the hay on posts at both sides, a shed along one side
   double l=Parts(4)*3.8;var m=Bx(0,0,11,l,0,Wand(4.2),0,-1,"-");byte w0=W;W=S;Fr(m,0,". B4.2:0:3.7 .");Fr(m,2,". B4.2:0:3.7 .");W=w0;string sd=". w1.1:1.3:2.6*3 .";Fr(m,1,lean>0?"-":sd);Fr(m,3,lean>1?"-":sd);Rahm(m);Dach(m,10,0.78,0.7,0.8);Kant(m);Belt(m,m.Y1,V(4,2,1,1),V(1,1,0,0),T);Sockel(m,0.5,S2,true);foreach(int s in new[]{0,2})Giebel(m,s,"w1.7:0.7");Leans(m,3.4,2.4,true,0.5,l*0.64);Nase(m,0.8,1.3);Reiter(5.5,l/2,1.8,ridgeU);Heuboden(m,true,2.9,0,3);Boxen(m,true);Name0(m,0,m.Y1+V(2,1,0,0),6);
   if(inside&&Q<2)foreach(var(x,z,r)in new[]{(3.1,1.1,0.42),(7.9,1.3,0.5),(3.2,l-1.2,0.36),(7.7,l-1.4,0.44),(7.95,2.5,0.3)})Kuerbis(x,z,Slab,r);if(things)foreach(var(x,z,r)in new[]{(1.6,-0.9,0.5),(2.7,-0.7,0.36),(9.4,-0.8,0.46),(0.7,-1.6,0.3)})Kuerbis(x,z,0,r);SilosBy(lean>1?17.6:14,l-3.2,2.2,11);Hof(lean>0?-5:-2,-4,(lean>1?15.6:12.6)+silos*6,l+2);
  }
  void Monitor()
  {
   // a high middle aisle with windows over the low roofs of two side aisles
   int n=Parts(5);double l=n*3.2;var m=Bx(3.8,0,9.2,l,0,Wand(6),0,-1,"-");var r=Bx(0,0,3.8,l,0,"3",0,-1,"-");var q=Bx(9.2,0,13,l,0,"3",0,-1,"-");r.loft=q.loft="o";m.loft="o";Dach(m,4,0.62,0.6,0.6);int rk=roofK;roofK=0;Dach(r,17,0.42,0.45,0.45);Dach(q,18,0.42,0.45,0.45);roofK=rk;double hw=(m.Y1-Slab)/(double)U/ky;string oben=$". h1.4:{Word(Round((hw - 1.05) * 100) / 100)}:{Word(Round((hw - 0.35) * 100) / 100)}*2.6 .";Fr(m,1,oben);Fr(m,3,oben);foreach(int s in new[]{0,2}){Fr(m,s,". B3.3:0:3.3 .");Fr(r,s,". d1.2:0:2.2 .");Fr(q,s,". d1.2:0:2.2 .");}Fr(r,1,". w1:1.3:2.3*2.6 .");Fr(q,3,". w1:1.3:2.3*2.6 .");Giebel(m,0,"L1.3:0.4");Giebel(m,2,"w1:0.4");foreach(var p in new[]{m,r,q}){Kant(p);Rahm(p);Sockel(p,0.4,S2,true);}
   Do(4,()=>{for(int i=0;i<n;i++){int c=X((i+0.5)*3.2),hz=B(1.15*Min(1,kx)),h=Slab+B(2.45);if(Q>2)continue;g.Box(r.x1-r.th,Slab,c-hz,m.x0+m.th,h,c+hz,0);g.Box(m.x1-m.th,Slab,c-hz,q.x0+q.th,h,c+hz,0);}});Do(6,()=>{if(Q>1||!inside)return;for(int i=1;i<n;i++){int z=X(i*3.2),t=V(3,2,1,1);g.Box(r.x0+r.th,Slab,z-t,r.x1-r.th,Slab+B(1.35),z+t,W);g.Box(q.x0+q.th,Slab,z-t,q.x1-q.th,Slab+B(1.35),z+t,W);}if(heu>0)for(int i=0;i<n;i++){int z=X((i+0.5)*3.2);Heu(r.x0+r.th,z-B(0.9),r.x0+r.th+B(0.9),z+B(0.9),Slab,B(0.4));Heu(q.x1-q.th-B(0.9),z-B(0.9),q.x1-q.th,z+B(0.9),Slab,B(0.4));}});
   Reiter(6.5,l*0.3,1.4,ridgeU);Reiter(6.5,l*0.7,1.4,ridgeU);Name0(m,0,B(3.6),4);SilosBy(16,l-3,2.2,12);Hof(-2,-4,14.6+silos*6,l+2);
  }
  void Gothic()
  {
   // a roof of bent beams like the keel of a ship turned over, all loft below it
   double l=Parts(4)*3.7;var m=Bx(0,0,11,l,0,Wand(3.3),0,-1,"-");m.spitz=true;Dach(m,12,1,0.4,0.7);byte w0=W;W=C;Fr(m,0,". d1.1:0:2.2 . B3.2:0:3 . d1.1:0:2.2 .");Fr(m,2,". w1.1:1.2:2.3 . B3.2:0:3 . w1.1:1.2:2.3 .");Giebel(m,0,"L1.8:0.7");W=w0;Giebel(m,2,"w1.4:0.9");string sd=". w1:1.2:2.3*2.4 .";Fr(m,1,lean>0?"-":sd);Fr(m,3,lean>1?"-":sd);Kant(m);Belt(m,m.Y1,V(4,2,1,1),V(1,1,0,0),T);Sockel(m,0.7,S2);Rahm(m);Leans(m,3.2,2.3,false,0.6,l-0.6);Heuboden(m,true,2.8,0,3);Boxen(m,true);if(l*kx>12){Reiter(5.5,l*0.28,1.6,ridgeU);Reiter(5.5,l*0.72,1.6,ridgeU);}else Reiter(5.5,l/2,1.6,ridgeU);Name0(m,0,m.Y1+V(2,1,0,0),5.4);SilosBy(lean>1?17:14,l-3.2,2.2,12);Hof(lean>0?-5:-2,-4,(lean>1?15:12.6)+silos*6,l+2);
  }
  void Bank()
  {
   // stalls of stone below, boards above that stand out over their doors; at the back a ramp leads the carts to the upper floor
   int n=Parts(5);double l=n*3.3;var b=Bx(0,1.7,l,11,0,"2.9",S2,6,"-");var u=Bx(0,0,l,11,b.Y1,Wand(3.7),0,-1,"-");b.loft="o";string f0=".";for(int i=0;i<n;i++)f0+=i%2==0?" H1.5:0:2.3 .":" w1.1:1:2 .";Fr(b,0,f0);foreach(int s in new[]{1,3}){Fr(b,s,". w1:1:2 . w1:1:2 .");Fr(u,s,". n0.6:1.2:2.6 . n0.6:1.2:2.6 . n0.6:1.2:2.6 .");}Fr(b,2,"-");Fr(u,0,". w1:1.2:2.3*3.3 .");Fr(u,2,". n0.6:1.2:2.6 . B3.6:0:3.3 . n0.6:1.2:2.6 .");Dach(u,3,0.82,0.5,0.5);Kant(u);Rahm(u);Belt(u,u.low+V(6,3,1,1),V(6,3,1,1),V(1,1,0,0),T);Giebel(u,1,"w1.2:0.8");Giebel(u,3,"w1.2:0.8");Reiter(l*0.28,5.5,1.7,ridgeU);Reiter(l*0.72,5.5,1.7,ridgeU);byte st=S2,bo=P;
   Do(5,()=>{int c=X(l/2),hw=B(2.6),h0=b.Y1,len=B(6.6*ky),z0=u.z1,tw=V(6,3,1,1);for(int z=0;z<len;z++){int h=Max(1,h0-(int)(h0*(double)z/len));for(int x=c-hw;x<c+hw;x++){bool wand=x<c-hw+tw||x>=c+hw-tw;int low=wand||Q>1?0:Max(0,h-V(12,6,2,1));g.Box(x,low,z0+z,x+1,h,z0+z+1,wand||h-low<2?st:bo);}}});Boxen(b,false,3.3);Heuboden(u,false,0,l*0.26*kx,l*0.26*kx);Name0(u,0,u.Y1-B(0.2),6);SilosBy(l+3,3,2.2,13);Lot(0,l);Hof(-2,-4,l+2+silos*6,19);
  }
  void Dutch()
  {
   // low walls under a huge roof, inside two rows of posts with great beams between them
   double l=Parts(4)*3.9;var m=Bx(0,0,13.4,l,0,Wand(3.1),0,-1,"-");m.loft="v";Dach(m,4,1.05,0.5,0.45);foreach(int s in new[]{0,2})Fr(m,s,". d1.2:0:2.1 . B3.8:0:2.9 . d1.2:0:2.1 .");foreach(int s in new[]{1,3})Fr(m,s,"-");Kant(m);Rahm(m);Sockel(m,0.4,S2);
   Do(5,()=>{if(Q>2)return;foreach(int s in new[]{0,2}){var w=Of(m,s);int c=m.Long(s)/2,r=V(3,2,1,1);for(int i=0;i<3;i++)for(int j=-i;j<=i;j++){int x=c+j*B(0.75),y=m.Y1+B(5.2*kx)-i*B(0.7);if(w.Get(x,y,0)==0||w.Get(x,y+r+1,0)==0)continue;for(int v=0;v<2*r;v++){int hw=Max(1,r-v/2);w.Box(x-hw,y+v,0,x+hw,y+v+1,m.th,0);}}}});
   Do(6,()=>
   {
    if(Q>1||roomsK>2)return;int nb=Max(2,(int)(l*kx/3.5)),t=V(5,3,1,1),xa=X(3.5),xb=X(9.9),y1=Slab+B(4.4),yb=Slab+B(3),yl=yb+V(15,8,2,2),over=V(6,3,1,1),r=V(2,1,1,1),zi=m.z0+m.th,zj=m.z1-m.th;var zs=new int[nb+1];
    for(int i=0;i<=nb;i++){int z=zs[i]=Clamp(m.z0+(m.z1-m.z0)*i/nb,zi+t,zj-t);foreach(int x in new[]{xa,xb}){g.Box(x-t,Slab,z-t,x+t,y1,z+t,W2);foreach(int f in new[]{-1,1})for(int e=0;e<B(1);e++){int zz=z+f*(t+e);if(zz<zi||zz>=zj)continue;g.Box(x-t+1,y1-B(1)+e,zz,x+t-1,y1-B(1)+e+V(4,2,1,1),zz+1,W2);}}g.Box(xa-B(0.7),yb,z-t,xb+B(0.7),yb+V(12,6,1,1),z+t,W2);}
    foreach(int x in new[]{xa,xb})g.Box(x-t,y1,zi,x+t,y1+V(9,5,1,1),zj,W2);
    if(!inside)return;
    // boards over the beams of every second bay, a ladder from the open bay beside it, a rail, hay
    for(int i=0;i<nb;i+=2)
    {
     int z0=i==0?zi:zs[i]-t-over,z1=i+1<nb?zs[i+1]+t+over:zj,ft=B(0.75),len=(yl-m.ys[0]+V(8,4,2,1)-1)/V(8,4,2,1)*V(4,2,1,1)+2*ft+over,st=B(1.2),braucht=len-ft-over;bool hinten=i+1<nb&&zj-z1+over>=braucht;if(!hinten&&(i==0||z0+over-zi<braucht))continue;int r0=hinten?z1-over-ft:z0+over+ft-len;g.Box(xa,yl-V(3,2,1,1),z0,xb,yl,z1,W);
     var up=new List<(int,int,int,int)>();if(Aufgang(xa+t+1,Max(zi,r0),xb-t-1,Min(zj,r0+len),m.ys[0],yl,up,null,1,2)!=null){var u=up[0];gates.Add((u.Item1,u.Item3,u.Item2,u.Item4,yl));}
     if(i+1<nb)Gel(Face(g,xa,z1-r,xb,z1+B(1),0),xb-xa,yl,9);if(i>0)Gel(Face(g,xa,z0-B(1),xb,z0+r,2),xb-xa,yl,9);
     if(heu>0)Heu(xa+2,hinten?i==0?zi:z0+2*r:z0+st,xb-2,hinten?z1-st:i+1<nb?z1-2*r:zj,yl,B(heu>1?1.9:1.5));
    }
    // stalls between the posts and the low walls
    foreach(int f in new[]{0,1})
    {
     int wa=f==0?m.x0+m.th:m.x1-m.th,po=f==0?xa-t:xb+t,xl=Min(wa,po),xr=Max(wa,po),k=2*nb,md=V(8,4,2,1),mh=V(10,5,2,1);int Zw(int i)=>i%2==0?zs[i/2]:(zs[i/2]+zs[i/2+1])/2;
     for(int i=0;i<k;i++)
     {
      int a0=i==0?zi:Zw(i)+1,a1=i==k-1?zj:Zw(i+1)-1;if(i>0)for(int j=0;j<B(1.2);j++)if(j%V(5,3,1,1)!=V(4,2,9,9))g.Box(xl,Slab+j,Zw(i)-1,xr,Slab+j+1,Zw(i)+1,W);
      int ma=f==0?wa:wa-md;g.Box(ma,Slab+V(5,3,1,1),a0,ma+md,Slab+mh,a1,W);g.Box(ma+(f==0?0:r),Slab+V(7,4,1,1),a0+r,ma+md-(f==0?r:0),Slab+mh,a1-r,Hy);if(heu>0)for(int x=xl;x<xr;x++)for(int z=a0;z<a1;z++)if(g.Get(x,Slab,z)==0&&Hash01(x,z,45)<0.7)g.Set(x,Slab,z,Hy);
     }
    }
   });Sparren(m,1.3,W2);Name0(m,0,m.Y1+B(0.3),5);Reiter(6.7,l/2,1.4,ridgeU);SilosBy(16.4,l-3,2,11);Hof(-2,-4,15+silos*5,l+2);
  }
  void Hangar()
  {
   // half a drum of ribbed steel on a low wall, a great sliding door in its end
   double l=Parts(5)*3;var m=Bx(0,0,11,l,0,Word(nst>0?0.5+0.6*nst:1.1),S2,0,"-");m.loft="v";byte me=S,ra=T;Dach(m,12,1,0,0.15);Do(3,()=>{foreach(int s in new[]{0,2}){var w=Of(m,s);int n=m.Long(s),p=V(6,4,3,2);for(int x=0;x<n;x++)for(int y=m.Y1;y<m.Y1+B(7);y++)if(w.Get(x,y,0)==m.wall){w.Set(x,y,0,me);if(Q<2&&x%p==0)w.Set(x,y,0,0);}}});
   Do(4,()=>{foreach(int s in new[]{0,2}){var w=Of(m,s);int c=m.Long(s)/2,hw=s==0?B(1.9):B(0.6),h=Slab+B(s==0?3.4:2.2),t=V(3,2,1,1);w.Box(c-hw-t,0,-t,c+hw+t,h+t,m.th,ra);w.Box(c-hw,Slab,-t,c+hw,h,m.th,0);if(s==0){byte tu=C;int d=V(3,2,1,1),auf=doorsOpen&&Q<2?hw:0;foreach(int f in new[]{-1,1}){int xa=f<0?c-hw-auf:c+auf,xb=xa+hw;w.Box(xa,Slab,-t-d,xb,h,-t,tu);if(Q<2){w.Box(xa,Slab,-t-d-1,xb,Slab+V(4,2,1,1),-t-d,ra);w.Box(xa,h-V(4,2,1,1),-t-d-1,xb,h,-t-d,ra);for(int e=0;e<h-Slab;e++){int x=xa+(int)((long)(xb-xa-2)*e/(h-Slab));w.Box(x,Slab+e,-t-d-1,x+2,Slab+e+1,-t-d,ra);}}}w.Box(c-2*hw-t,h,-t-d-V(2,1,1,1),c+2*hw+t,h+V(4,2,1,1),0,M);}else if(!doorsOpen||Q>1)w.Box(c-hw,Slab,0,c+hw,h,V(3,2,1,1),C);Way(w,c,Slab);int yf=h+V(12,6,2,1),wn=B(0.7);if(Q<3)for(int i=-1;i<2;i++){int x=c+i*B(1.7);if(w.Get(x-wn-1,yf+B(0.9),0)==0||w.Get(x+wn,yf+B(0.9),0)==0||w.Get(x,yf-2,0)==0)continue;w.Box(x-wn-1,yf-1,-1,x+wn+1,yf+B(0.8)+1,m.th,ra);w.Box(x-wn,yf,-1,x+wn,yf+B(0.8),m.th,0);w.Box(x-wn,yf,V(2,1,0,0),x+wn,yf+B(0.8),V(3,2,1,1),G);}}});
   Sparren(m,1.5,M,true);if(inside&&Q<2)Traktor(5.5,Min(4.4,l*0.3),C);Innen(1.4,l*0.55,9.6,l-1.2,Slab,1.8);Reiter(5.5,l*0.3,1.2,ridgeU,0.7);Reiter(5.5,l*0.7,1.2,ridgeU,0.7);Name0(m,0,Slab+B(4.6),4);SilosBy(14,l-3,2.2,11);Hof(-2,-4,12.6+silos*6,l+2);
  }
  /// <summary>Two narrow cribs that lean outwards beside a drive, maize behind the slats.</summary>
  void Crib()
  {
   int n=Parts(3);double l=n*3.2,wd=8.6;int y0=B(0.5),h=(int)Round(B(Num(Wand(3.4)))*ky),cx=X(wd/2);byte mz=Ma("DaubYellow"),mz2=Ma("PaintYellow");Lot(0,wd);Do(1,()=>
   {
    int zl=X(l),t=V(2,1,1,1),p=V(5,3,2,2),sl=V(3,2,1,1);foreach(int s in new[]{-1,1})
    {
     int inn=X(1.8);for(int z=0;z<zl;z++){bool post=false;int k=Max(1,(int)Round(zl/(1.6*U))),pw=V(4,2,1,1);for(int i=0;i<=k;i++){int a0=Sym(zl,k,i,pw,0);post|=z>=a0&&z<a0+pw;}bool end=z<t||z>=zl-t;for(int y=y0;y<y0+h;y++){int o=X(3.1)+(int)Round((y-y0)*X(0.9)/(double)h);bool slat=(y-y0)%p<sl||Q>1&&(y-y0)%2==0;void Dot(int d,byte c)=>g.Set(s>0?cx+d:cx-d-1,y,z,c);if(end){for(int d=inn;d<o;d++)if(slat||post&&(d-inn)%B(0.9)<t||d>=o-t||d<inn+t)Dot(d,slat?W:W2);else if(heu>0&&y<y0+h*85/100)Dot(d,Hash01(d,y,62)<0.4?mz2:mz);}else foreach(int d0 in new[]{inn,o-t})for(int d=d0;d<d0+t;d++){if(post)Dot(d+(d0==inn?0:0),W2);else if(slat)Dot(d,W);}if(!end&&heu>0&&y<y0+h*85/100){foreach(int d in new[]{inn+t,o-t-1})Dot(d,Hash01(d+z,y,62)<0.4?mz2:mz);if(y==y0+h*85/100-1)for(int d=inn+t;d<o-t;d++)Dot(d,Hash01(d+z,y,62)<0.4?mz2:mz);}}for(int d=inn;d<X(3.1);d++)g.Box(s>0?cx+d:cx-d-1,y0-V(4,2,1,1),z,(s>0?cx+d:cx-d-1)+1,y0,z+1,W2);}
     for(int i=0;i<=n;i++)foreach(double d in new[]{2,2.9}){int zz=Clamp(X(i*l/n),B(0.3),zl-B(0.3)),xx=cx+s*X(d);g.Box(xx-V(4,2,1,1),0,zz-V(4,2,1,1),xx+V(4,2,0,0),y0-V(4,2,1,1),zz+V(4,2,0,0),S2);}
    }
   });Do(2,()=>{int run=V(4,2,1,1),ov=B(0.5)*eaveK/100,x0=cx-X(4)-ov,x1=cx+X(4)+ov;double pt=0.72*pitchK/100;int y1=y0+h;int top(int x,int z)=>y1+(int)Round(pt*run*(Min(x-x0,x1-1-x)/run+1));Cover(null,x0,-ov,x1,X(l)+ov,top,V(4,2,1,1),R,W2,2);for(int x=cx-X(4);x<cx+X(4);x++)foreach(int z in new[]{0,X(l)-1})for(int y=y1;y<top(x,z)-V(4,2,1,1);y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,Q<3&&((x+400)/V(4,2,1,1)&1)==0?W:Like(W));});most=y0+h+B(8);Reiter(wd/2,l/2,1.6,ridgeU,1.2);if(things)Karren(wd/2,1.4,1,1);Hof(-1.6,-4,wd+1.6,l+2);
  }
  void Hop()
  {
   int n=Parts(2);double l=11;var m=Bx(0,0,l,6.8,0,nst>0?Many(nst,3):"3.1 2.9",0,-1,"SS");Dach(m,3,1,0.45,0.4);Fr(m,0,". w1.1:0.9:2.3 . D1.8 . w1.1:0.9:2.3 .",". w1.1:0.7:2.1 . L1.4:0.1:2.1 . w1.1:0.7:2.1 .");Fr(m,1,". w1.1 . w1.1 .",". w1.1 . w1.1 .");Fr(m,2,". w1.1 . w1.1 .",". w1.1 . w1.1 .");Rahm(m);Giebel(m,1,"w0.9");if(frame==0&&a["skin"]==0)Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int len=m.Long(s),yb=m.ys[Min(1,m.N-1)],p=V(5,3,2,2);for(int x=0;x<len;x++)for(int y=yb;y<m.Y1+B(8);y++)if(w.Get(x,y,0)!=0&&w.Get(x,y,0)!=R){bool j=(y-yb)%p==0;w.Set(x,y,0,j&&Q<2?(byte)0:j?Like(T):T);if(j&&Q<2)w.Set(x,y,1,T);}}});
   for(int i=0;i<n;i++){int ii=i;double r0=2.7,px=l+r0-0.4+(i/2)*(2*r0+0.2),pz=i%2==0?0.6:6.4;int cx=X(px),cz=X(pz),h=(int)Round(B(5.6)*ky);double r=X(r0);Lot(0,px+r0);most=Max(most,h+B(12));Do(1,()=>{Rundwand(cx,cz,0,h,r,V(8,4,2,1),S,false);if(Q>1)Drum(g,cx,cz,h-1,h,r,0,0,S);});Do(5,()=>{Drum(g,cx,cz,h-V(6,3,1,1),h,r+V(2,1,1,0),V(6,3,1,1),0,S3);int ch=(int)(B(5.2)*pitchK/100.0*ky);double r1=Vd(9,4.6,2,1);int run=V(4,2,1,1);for(int y=0;y<ch;y++){double u=y/run*run/(double)ch,q=(r+V(4,2,1,0))*(1-u)+r1*u;Drum(g,cx,cz,h+y,h+y+1,q,V(6,4,2,1)+(r+V(4,2,1,0)-r1)*run/ch,0,Q<3&&Hash01(y/run,3,63)<0.3?R2:R);}int yt=h+ch;Drum(g,cx,cz,yt-1,yt,r1,0,0,T);int hh=B(1.6);for(int y=0;y<hh;y++){double u=y/(double)hh,q=(r1+V(1,1,0,0))*(1-0.72*u),sh=u*V(5,3,1,0);int f=(int)q+2;for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5-sh));if(d>Max(0.75,q))continue;if(Q<2&&z+0.5-sh>q*0.35&&u>0.12&&u<0.8)continue;g.Set(cx+x,yt+y,cz+z,T);}}if(Q<3)g.Box(cx,yt+hh/2,cz+V(8,4,1,1),cx+1,yt+hh/2+1,cz+V(18,9,4,1),T);});Do(4,()=>{var w=g.At(cx,0,cz,ii%2==0?0:2);int d=(int)r;int hw=B(0.5);for(int x=-hw;x<hw;x++)for(int y=Slab;y<B(1.9);y++)for(int z=-d-1;z<-d+V(8,4,2,1);z++)w.Set(x,y,z,z==-d+V(3,2,0,0)?W:(byte)0);});
    Do(4,()=>{if(Q>1||roomsK>2||m.N<2)return;int y=m.ys[1],ri=(int)r-V(8,4,2,1),hw=B(0.5),zc=Clamp(cz,m.z0+m.th+hw,m.z1-m.th-hw),xe=cx-(int)Sqrt(Max(0,Sq(ri)-Sq(Abs(zc-cz)+hw)))+2;for(int x=-ri;x<ri;x++)for(int z=-ri;z<ri;z++)if(Sq(x+0.5)+Sq(z+0.5)<Sq(ri+0.6)){g.Box(cx+x,y-Slab,cz+z,cx+x+1,y,cz+z+1,(z+400)%V(4,2,1,1)==0?W2:W);if(inside&&x>-ri/3&&Hash01((cx+x)/2,(cz+z)/2,47)<0.8)g.Set(cx+x,y,cz+z,Hash01(x,z,48)<0.5?Ma("DaubGreen"):Ma("PaintGreen"));}if(ii>1){int xv=X(px-5.6)+ri-2,xn=cx-ri+2,rd=V(2,1,1,1);for(int x=xv;x<xn;x++)for(int z=cz-hw-rd;z<cz+hw+rd;z++)for(int yy=y-Slab;yy<y+B(2.05)+rd;yy++)if(g.Get(x,yy,z)==0&&Sq(x+0.5-cx)+Sq(z+0.5-cz)>Sq(ri+1)&&Sq(x+0.5-X(px-5.6))+Sq(z+0.5-cz)>Sq(ri+1))g.Set(x,yy,z,S);g.Box(xv,y,cz-hw,xn,y+B(2.05),cz+hw,0);for(int x=xv;x<xn;x++)for(int z=cz-hw;z<cz+hw;z++)g.Set(x,y-1,z,W);return;}if(xe<=m.x1-m.th)return;int xa=Min(m.x1-m.th-1,cx-(int)r-2);g.Box(xa,y,zc-hw,xe,y+B(2.05),zc+hw,0);for(int x=xa;x<xe;x++)for(int z=zc-hw;z<zc+hw;z++)if(g.Get(x,y-1,z)==0)g.Box(x,y-Slab,z,x+1,y,z+1,W);foreach(double q in new[]{0.4,1.1,1.8})ways.Add((m.x1-m.th-B(q)+shift,zc,y));ways.Add((xe+shift,zc,y));});}Hof(-2,-4,l+7+(n-1)/2*5.6,11);
  }
  void Tobacco()
  {
   double l=Parts(5)*3;var m=Bx(0,0,9,l,0,nst>0?Word(2.8*nst):"5.4",0,-1,"-");m.loft="o";Rahm(m);Dach(m,4,0.75,0.5,0.5);byte dark=Ma("PaintBlack");Do(4,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),one=B(1.1),bw=V(4,2,1,1),k=Max(1,n/one),y0=B(0.7),y1=m.Y1-B(0.5);for(int i=0;i<k;i++){int x=Sym(n,k-1,i,bw,one/3);if(s%2==0&&Abs(x+bw/2-n/2)<B(2.1)){if(y1-B(3.8)<V(4,2,1,1))continue;Slot(x,B(3.8),y1);}else Slot(x,y0,y1);}void Slot(int x,int a0,int b0){if(Q>1){w.Box(x,a0,0,x+bw,b0,1,dark);return;}w.Box(x,a0,0,x+bw,b0,m.th,doorsOpen?(byte)0:W2);if(doorsOpen)for(int z=0;z<bw;z++)w.Box(x-1,a0,-z-1,x,b0,-z,W);}}});Fr(m,0,". B3.4:0:3.3 .");Fr(m,2,". B3.4:0:3.3 .");Giebel(m,0,"L1.3:0.5");Giebel(m,2,"L1.3:0.5");Leans(m,3,2.6,false,0.6,l-0.6);Reiter(4.5,l/2,1.2,ridgeU);if(inside&&Q<2)Do(6,()=>{for(int j=0;j<2;j++){int y=m.Y1-Slab-B(0.4)-j*B(1.7),t=V(3,2,1,1);if(y>=B(2.6))foreach(int x in new[]{m.x0+m.th,m.x1-m.th-t})g.Box(x,y-t,m.z0+m.th,x+t,y,m.z1-m.th,W2);}for(int z=B(1);z<X(l)-B(0.8);z+=B(1))for(int j=0;j<2;j++){int y=m.Y1-Slab-B(0.4)-j*B(1.7);if(y<B(2.6))continue;g.Box(m.x0+m.th,y,z,m.x1-m.th,y+V(2,1,0,0),z+V(2,1,0,0),W);for(int x=m.x0+m.th+2;x<m.x1-m.th-2;x+=V(6,4,2,2))if(Hash01(x,z+j,64)<0.8)g.Box(x,y-B(0.8),z,x+V(3,2,1,1),y,z+V(2,1,1,1),Ma(Hash01(x,z,65)<0.5?"TileFire":"DaubBrown"));}});Name0(m,0,B(3.6),5);SilosBy(13,l-3,2,10);Hof(-2,-4,11+silos*5,l+2);
  }
  /// <summary>A roof between four tall posts that is let down on the hay, and a long shed with a vault.</summary>
  void Hay()
  {
   int hp=(int)Round(B(6.4)*ky);double one=5.6;Lot(0,one);most=hp+B(6);Do(5,()=>{int pw=V(5,3,1,1),n=X(one);foreach(int x in new[]{0,n-pw})foreach(int z in new[]{0,n-pw}){g.Box(x,0,z,x+pw,hp,z+pw,W2);if(Q==0)for(int y=B(1);y<hp-4;y+=8)g.Box(x+2,y,z+2,x+pw-2,y+2,z+pw-2,0);}int fl=V(8,4,2,1);g.Box(0,fl-V(3,2,1,1),0,n,fl,n,W);foreach(int z in new[]{0,n-pw})g.Box(0,0,z,n,fl-V(3,2,1,1),z+pw,W2);int hh=heu==0?0:B(heu>1?3:1.6);if(hh>0)Heu(pw,pw,n-pw,n-pw,fl,hh,0.3);int yr=Max(fl+hh+B(0.7),hp*55/100),ov=B(0.6)*eaveK/100;Cover(null,-ov,-ov,n+ov,n+ov,(x,z)=>{int e=Min(Min(x+ov,n+ov-1-x),Min(z+ov,n+ov-1-z)),run=tiles==2?1:V(4,2,1,1);return yr+(int)Round(0.85*pitchK/100*run*(e/run+1))-(int)Round(0.85*pitchK/100*run)+V(4,2,1,1);},tiles==2?V(8,4,2,1):V(4,2,1,1),R,0,0);g.Box(-ov,yr-V(2,1,1,1),-ov,n+ov,yr,-ov+pw,W2);g.Box(-ov,yr-V(2,1,1,1),n+ov-pw,n+ov,yr,n+ov,W2);foreach(int x in new[]{-ov,n+ov-pw})g.Box(x,yr-V(2,1,1,1),-ov,x+pw,yr,n+ov,W2);});
   int k=Parts(3);double x0=one+2.4,w0=7.4,l=k*3.2;var m=Bx(x0,0,x0+w0,l,0,"4",0,-1,"-");m.loft="o";Dach(m,12,0.5,0.4,0.4,Ma("Steel"));Rahm(m);Do(4,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),c=s%2==0?1:k,pw=V(6,3,1,1);if(s==2)continue;for(int i=0;i<c;i++){int a0=Sym(n,c,i,pw,0)+pw,b0=Sym(n,c,i+1,pw,0);w.Box(a0,0,0,b0,m.Y1-V(6,3,1,1),m.th,0);}}g.Box(m.x0+m.th,0,m.z0,m.x1-m.th,Slab,m.z1-m.th,0);});Do(6,()=>{if(heu==0)return;int a0=m.x0+V(10,5,2,1),rows=heu>1?6:4;Stapel(a0,m.z0+B(1.6),Max(1,(m.x1-m.x0-V(20,10,4,2))/V(16,8,4,2)),rows,Max(1,(m.z1-m.z0-B(2.2))/V(8,4,2,1)),0);});Hof(-2,-4,x0+w0+2,Max(l,6)+2);
  }
  void Stacks()
  {
   int n=Parts(3);Lot(-1.6,n*4.2+8);most=B(8);for(int i=0;i<n;i++){double x=0.6+i*4.2,z=i%2==0?1.4:3.6,r=1.7-0.25*(i%3),h=(3.6-0.6*(i%3))*(heu>1?1.25:1);int ii=i;Do(5,()=>{int cx=X(x),cz=X(z);Schober(cx,cz,0,X(r),B(h));if(ii==0&&Q<3){var w=g.At(cx,0,cz-X(r));Leiter2(w,B(0.4),B(h*0.8),B(0.5));}if(ii==1&&Q<3){int px=cx-X(r)-B(0.4),pz=cz-B(0.6);for(int y=0;y<B(1.8);y++)g.Set(px+y*B(0.5)/B(1.8),y,pz,W2);int tx=px+B(0.5),ty=B(1.8);foreach(int e in new[]{-V(3,2,1,1),0,V(3,2,1,1)})g.Box(tx,ty,pz+e,tx+1,ty+V(6,3,1,1),pz+e+1,M);g.Box(tx,ty,pz-V(3,2,1,1),tx+1,ty+1,pz+V(3,2,1,1)+1,M);}});}
   double xr=n*4.2+1.2;Do(5,()=>{int a0=X(xr),l=X(5.4),d=X(2.8),h=B(2.2*(heu>1?1.3:1));Heu(a0,X(3.4),a0+l,X(3.4)+d,0,h,0.12);int ov=V(4,2,1,1),z0=X(3.4);byte t0=R;Cover(null,a0-ov,z0-ov,a0+l+ov,z0+d+ov,(x,z)=>{int e=Min(z-z0+ov,z0+d+ov-1-z),f=Min(x-a0+ov,a0+l+ov-1-x);return h+(int)Round(Min(e,f*1.6+1)*0.9*pitchK/100)+1-V(7,4,1,0);},V(6,4,2,1),t0,0,0);});Do(5,()=>{int a0=X(xr+0.2),z0=X(-0.6),l=V(16,8,4,2),h=V(8,4,2,1);Stapel(a0,z0,3,3,3,0);double r=Vd(9,4.6,2.3,1.4);int w0=B(1.1);foreach(var(px,py)in new[]{(0,0),(1,0),(0.5,0.85)}){int cx=a0+B(3.8)+(int)(px*2*r),cy=(int)(r+py*2*r);for(int x=(int)-r-1;x<=r;x++)for(int y=(int)-r-1;y<=r;y++){double dd=Sqrt(Sq(x+0.5)+Sq(y+0.5));if(dd>r)continue;bool ring=Q<2&&(int)(dd+Atan2(x,y)/PI)%3==0;g.Box(cx+x,Max(0,cy+y),z0,cx+x+1,Max(0,cy+y)+1,z0+w0,ring?Ma("TileTan"):Hy);}}_=l+h;});Hof(-3,-3,n*4.2+10,8);
  }
  void Silo1(){int n=Parts(3);for(int i=0;i<n;i++){double r=2.5-0.3*(i%3),x=i*6.2+2.6;Silo0(x,3,r,Max(2.6,(nst>0?nst*3.0:13)-2.4*(i%3)),a["siloform"]>0?siloK:(new[]{1,0,3,2})[i%4]);Lot(0.1,x+r);}double l=n*6.2-1;var m=Bx(l*0.5-2,-0.6+6.4,l*0.5+2.4,9.6,0,"2.6",0,3,"X");Dach(m,3,0.6,0.4,0.4);Fr(m,0,"-");Fr(m,1,". d1.1 .");Fr(m,3,". w1 .");Sockel(m,0.4,S2,true);if(n>1)Do(5,()=>{int y0=(int)Round(B(Max(1,(nst>0?nst*3.0:13)-5.6))*ky),t=V(4,2,1,1);for(int x=X(2.6);x<X(2.6+(n-1)*6.2);x++)if(g.Get(x,y0,X(3))==0){g.Box(x,y0,X(3)-t,x+1,y0+V(3,2,1,1),X(3)+t,Ma("Iron"));if(Q<3&&x%V(12,6,3,2)==0)foreach(int z in new[]{X(3)-t,X(3)+t-1})g.Box(x,y0,z,x+1,y0+V(14,7,3,2),z+1,Ma("Iron"));if(Q<3)foreach(int z in new[]{X(3)-t,X(3)+t-1})g.Set(x,y0+V(14,7,3,2),z,Ma("Iron"));}});Hof(-2,-3,l+4,11);}
  void Hives()
  {
   int n=Parts(5);byte[]cs={S,Ma("PaintWhite"),C,Ma("PaintYellow"),Ma("DaubGreen")};Lot(0,n*1.9);most=B(5);for(int i=0;i<n;i++)
   {
    int ii=i;double x=0.95+i*1.9,z=0.9+(i%2)*0.6;int k=i%3;Do(5,()=>{int cx=X(x),cz=X(z),hw=Max(1,B(0.42)),t=V(2,1,1,1),leg=B(0.35);byte c=cs[ii%cs.Length],dk=Ma("PaintBlack");if(k==0){foreach(int px in new[]{cx-hw,cx+hw-t})foreach(int pz in new[]{cz-hw,cz+hw-t})g.Box(px,0,pz,px+t,leg,pz+t,W2);int h=B(0.95);g.Box(cx-hw,leg,cz-hw,cx+hw,leg+h,cz+hw,S);if(Q<2)for(int s=0;s<4;s++){var w=Face(g,cx-hw,cz-hw,cx+hw,cz+hw,s);foreach(int e in new[]{0,2*hw-t})w.Box(e,leg,-1,e+t,leg+h,0,W2);}g.Box(cx-V(2,1,0,0),leg+V(4,2,1,1),cz-hw,cx+V(2,1,1,1),leg+V(6,3,2,2),cz-hw+1,dk);g.Box(cx-V(4,2,1,1),leg+V(3,1,0,0),cz-hw-V(3,2,1,1),cx+V(4,2,1,1),leg+V(4,2,1,1),cz-hw,W2);int o=V(3,2,1,0),rr=hw+o;for(int j=0;j<rr;j++)g.Box(cx-rr+j,leg+h+j*8/10,cz-rr,cx+rr-j,leg+h+j*8/10+1,cz+rr,R);}else if(k==1){int by=V(4,2,1,1);g.Box(cx-hw,0,cz-hw,cx+hw,by,cz+hw,S2);int boxes=heu>1?4:3,bh=V(8,4,2,1);for(int j=0;j<boxes;j++){g.Box(cx-hw,by+j*bh,cz-hw,cx+hw,by+(j+1)*bh,cz+hw,j%2==0?c:ii%2==0?Like(c):c);if(Q<2){Shell(g,cx-hw,cz-hw,cx+hw,cz+hw,by+(j+1)*bh-1,by+(j+1)*bh,1,W2);foreach(int px in new[]{cx-hw-1,cx+hw})g.Box(px,by+j*bh+bh/2,cz-V(2,1,0,0),px+1,by+j*bh+bh/2+1,cz+V(2,1,0,0),W2);}}int yt=by+boxes*bh;g.Box(cx-hw-V(1,1,0,0),yt,cz-hw-V(1,1,0,0),cx+hw+V(1,1,0,0),yt+V(2,1,1,1),cz+hw+V(1,1,0,0),Ma("Steel"));g.Box(cx-V(4,2,1,1),by+V(1,0,0,0),cz-hw,cx+V(4,2,1,1),by+V(2,1,1,1),cz-hw+1,dk);}else{int st=B(0.4);g.Box(cx-hw,st-t,cz-hw,cx+hw,st,cz+hw,W);foreach(int px in new[]{cx-hw,cx+hw-t})foreach(int pz in new[]{cz-hw,cz+hw-t})g.Box(px,0,pz,px+t,st-t,pz+t,W2);double r=hw*0.95;int h=B(0.75);for(int j=0;j<h;j++){double u=j/(double)h,q=r*Sqrt(Max(0.02,1-Pow(u,2.4)));Drum(g,cx,cz,st+j,st+j+1,Max(0.75,q-(Q<2&&j%V(3,2,1,1)==0?0.6:0)),0,0,j%V(3,2,2,2)==0?Ma("TileTan"):Ma("TileFire"));}g.Box(cx-V(2,1,0,0),st,cz-(int)r-1,cx+V(2,1,1,1),st+V(3,2,1,1),cz-(int)r+V(2,1,1,1),dk);}});
   }
   if(lean>0){Vordach(-0.2,n*1.9+0.2,2.8,2.6,2.6,0.3,3);Do(5,()=>g.Box(0,0,X(2.8),X(n*1.9),(int)Round(B(2.6)*ky)-V(2,1,0,0),X(2.8)+V(3,2,1,1),W));}if(a["fence"]>0)Zaeune(-1,-1.4,n*1.9+1,3.8,"fblr",1,1.4);Hof(-1,-2,n*1.9+1,4);
  }
  void Cellar()
  {
   var m=Bx(0,0,6,8,0,"1.9",0,-1,"S");m.loft="o";Dach(m,12,0.8,0.1,0.05,S,S3);Giebel(m,0,"-");Do(5,()=>{var w=Of(m,0);int n=m.Long(0),t=V(6,3,1,1),hw=B(0.75),hh=Q<2?V(39,20,0,0):B(2.1);int top(int x){double u=Abs(2.0*(x+0.5)/n-1);return m.Y1+(int)((n/2.0)*0.8*Sqrt(Max(0,1-u*u))*pitchK/100)+V(8,4,1,1);}for(int x=-B(0.4);x<n+B(0.4);x++){int tp=Max(m.Y1+V(4,2,1,0),top(Clamp(x,0,n-1)));for(int y=0;y<tp;y++)w.Box(x,y,-t,x+1,y+1,0,Hash01(x/V(6,3,1,1),y/V(4,2,1,1),66)<0.35?S3:S);}for(int x=-hw-V(5,3,1,1);x<hw+V(5,3,1,1);x++)for(int y=0;y<hh+V(5,3,1,1);y++){bool inn=x>=-hw&&x<hw&&y<hh-hw+(int)Sqrt(Max(0,Sq(hw)-Sq(x+0.5)));bool ring=!inn&&y<hh-hw+(int)Sqrt(Max(0,Sq(hw+V(5,3,1,1))-Sq(x+0.5)));int xx=n/2+x;if(inn){w.Box(xx,y,-t,xx+1,y+1,m.th,0);byte lb=Q<2&&(y==hh/5||y==hh*7/10)?M:(x&(Q==0?2:1))==0?W2:Like(W2);if(doorsOpen&&Q<2)w.Box(n/2-hw,y,m.th+hw+x,n/2-hw+V(2,1,1,1),y+1,m.th+hw+x+1,lb);else w.Set(xx,y,-t+V(4,2,1,0),lb);}else if(ring)w.Box(xx,y,-t-V(1,1,0,0),xx+1,y+1,0,T);}Way(w,n/2,0);int p=V(4,2,1,1);w.Box(n/2-p,m.Y1+B(1),-t-1,n/2+p,m.Y1+B(1)+2*p,V(3,2,1,1),0);});Schorn(3,6,0.6,0.6,0.7,S);
   var h=Bx(9,1.6,13,6,0,"2.7",0,-1,"-");h.loft="o";Dach(h,4,0.95,0.5,0.5);Fr(h,0,". d1.05:0:2.15 .");Sockel(h,0.4,S2);for(int s=1;s<4;s++)Reihe0(h,s);Giebel(h,0,"n0.6:0.3");Schorn(11,3.8,0.8,0.8,1.1,S2);Rahm(h,1.4);if(heu>0||things){Holz(14.2,4);Lot(0,14.8);}Hof(-2,-3,16,10);void Reihe0(Mass q,int s)=>Do(4,()=>{var w=Of(q,s);int n=q.Long(s),k=3,b=V(3,2,1,1);for(int i=0;i<k;i++){int x=Sym(n,k-1,i,b,n/5);w.Box(x,q.Y1-B(0.7),0,x+b,q.Y1-B(0.4),q.th,Q>1?W2:(byte)0);}});
  }
  /// <summary>The shaft of a well.</summary>
  void Schacht(int cx,int cz,double r,int h){Rundwand(cx,cz,0,h,r,V(6,3,1,1),S,false);Drum(g,cx,cz,h-V(3,2,1,1),h,r+V(2,1,0,0),V(8,4,1,1),0,T);Drum(g,cx,cz,0,Max(1,h/3),r-V(6,3,1,1),0,0,Wa);}
  void Eimer(int x,int y,int z){double r=Vd(3.6,2,0.8,0.5);Drum(g,x,z,y,y+V(7,4,2,1),r,0,0,W);if(Q<2)Drum(g,x,z,y+V(4,2,0,0),y+V(5,3,0,0),r+0.8,1.4,0,M);}
  void Well()
  {
   int cx=X(1.8),cz=X(1.8),h=B(0.95);Lot(0,3.6);most=B(6);Do(1,()=>Schacht(cx,cz,X(1.2),h));Do(5,()=>{int hx=X(1.45),hh=(int)Round(B(2.5)*ky),pw=V(4,2,1,1),t=V(3,2,1,1);foreach(int s in new[]{-1,1}){int x=cx+s*hx-(s>0?0:pw);g.Box(x,0,cz-pw/2,x+pw,hh,cz-pw/2+pw,W2);if(Q<3)foreach(int f in new[]{-1,1})for(int q=0;q<B(0.7);q++)g.Box(x,hh-B(0.7)+q,cz+f*q-1,x+pw,hh-B(0.7)+q+V(2,1,1,1),cz+f*q+1,W2);}int wy=B(1.5);int hx1=hx+V(9,5,1,1);for(int x=cx-hx;x<cx+hx1;x++)Rolle(x,wy,cz,x>cx+hx+pw?V(1,1,0,0):Q>1?0:V(2,1,0,0));g.Box(cx+hx1-1,wy,cz,cx+hx1,wy+V(8,4,2,1),cz+V(2,1,1,1),M);g.Box(cx+hx1-1,wy+V(7,3,1,1),cz,cx+hx1+V(5,3,1,1),wy+V(8,4,2,1),cz+V(2,1,1,1),W);g.Box(cx,h,cz,cx+1,wy,cz+1,Ma("DaubTan"));Eimer(cx,h-V(3,2,1,1),cz);int ov=B(0.5),y0=hh-V(3,2,1,1),dz=X(1.7);Cover(null,cx-hx-ov,cz-dz,cx+hx+ov,cz+dz,(x,z)=>{int e=Min(z-cz+dz,cz+dz-1-z),run=tiles==2?1:V(4,2,1,1);return y0+(int)Round(0.85*pitchK/100*run*(e/run+1));},tiles==2?V(6,4,2,1):V(3,2,1,1),R,tiles==2?(byte)0:W2,1);foreach(int s in new[]{-1,1}){int x=cx+s*hx-(s>0?0:pw);for(int y=hh;y<hh+B(3)&&g.Get(x,y,cz)==0;y++)g.Box(x,y,cz-pw/2,x+pw,y+1,cz-pw/2+pw,W2);}void Rolle(int x,int y,int z,int r)=>g.Box(x,y-r,z-r,x+1,y+r+1,z+r+1,W);});if(things)Trog(5,1.6,2,false,Wa);Hof(-2,-3,6,6);
  }
  void Sweep()
  {
   int cx=X(1.8),cz=X(1.8),h=B(0.95);double px0=5.4;Lot(0,9.4);most=B(9);Do(1,()=>Schacht(cx,cz,X(1.2),h));Do(5,()=>{int px=X(px0),pw=V(6,3,1,1),hh=(int)Round(B(3.3)*ky),t=V(4,2,1,1);g.Box(px-pw/2,0,cz-pw/2,px-pw/2+pw,hh,cz-pw/2+pw,W2);foreach(int f in new[]{cz-pw/2-V(2,1,1,0),cz-pw/2+pw})g.Box(px-pw/2,hh-B(0.5),f,px-pw/2+pw,hh+B(0.4),f+V(2,1,1,0),W2);int xa=cx,xb=X(9.2),ya=hh+(int)((px-cx)*0.42);for(int x=xa;x<xb;x++){int y=ya-(int)((x-xa)*(ya-hh)/(double)(px-xa));if(y<0)break;g.Box(x,y,cz-t/2,x+1,y+t,cz-t/2+t,W);}int wx=xb-B(0.8),wy=ya-(int)((wx-xa)*(ya-hh)/(double)(px-xa));if(wy>0)g.Box(wx,Max(0,wy-V(5,3,1,1)),cz-V(6,3,1,1),wx+V(12,6,2,1),wy+t,cz+V(6,3,1,1),S2);g.Box(xa,h,cz,xa+1,ya,cz+1,W2);Eimer(xa,h-V(3,2,1,1),cz);});if(things)Trog(1.8,-1.2,2.4,true,Wa);if(a["fence"]>0)Zaeune(-0.8,-0.8,4.4,4.4,"fblr",2,1.2);Hof(-2,-3,11,6);
  }
  void Pump()
  {
   int cx=X(2.4),cz=X(2.4),h=(int)Round(B(nst>0?2.6*nst:8)*ky);Lot(0,10);most=h+B(8);byte me=Ma("Steel");Do(5,()=>{int hw=X(1.5),t=V(3,2,1,1),hub=h+B(0.4);double Hw(int y)=>hw+(V(5,3,1,1)-hw)*(y/(double)h);for(int y=0;y<h;y++){int q=Max(V(3,2,1,1),(int)Round(Hw(y)));foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})g.Box(cx+(i<0?-q:q-t),y,cz+(j<0?-q:q-t),cx+(i<0?-q+t:q),y+1,cz+(j<0?-q+t:q),me);}int nb=Max(2,h/B(1.8));for(int s=0;s<4;s++){var w=g.At(cx,0,cz,s);for(int b=0;b<nb;b++){int y0=h*b/nb,y1=h*(b+1)/nb;int q0=(int)Round(Hw(y0)),th=V(1,1,1,1);if(b>0)w.Box(-q0,y0,-q0,q0,y0+th,-q0+th,me);if(Q>2)continue;for(int y=y0;y<y1;y++){double u=(y-y0)/(double)(y1-y0);int q=Max(1,(int)Round(Hw(y)));int x=(int)Round(-q+2*q*u);w.Set(Clamp(x,-q,q-1),y,-q,me);w.Set(Clamp(-x-1,-q,q-1),y,-q,me);}}}if(Q<3){int pq=(int)Hw(h)+V(8,4,2,1);g.Box(cx-pq,h-V(10,5,2,1),cz-pq,cx+pq,h-V(8,4,1,0),cz+pq,W);}g.Box(cx,0,cz,cx+1,hub,cz+1,me);g.Box(cx-V(3,2,1,1),h-1,cz-V(8,4,2,1),cx+V(3,2,1,1),hub+V(4,2,1,1),cz+V(6,3,1,1),me);double r=B(1.75);int zf=cz-V(10,6,3,2),bl=V(18,14,10,8);for(int x=(int)-r-1;x<=r;x++)for(int y=(int)-r-1;y<=r;y++){double d=Sqrt(Sq(x+0.5)+Sq(y+0.5)),an=(Atan2(x+0.5,y+0.5)/(2*PI)+1)*bl,f=an-Floor(an);if(d>r)continue;bool blade=d>r*0.34&&(Q>1?((int)Floor(an)&1)==0:f<0.72),ring=Abs(d-r*0.66)<0.7&&Q<2,hubb=d<V(3,2,1,1),spoke=d<=r*0.34&&f<0.3&&Q<2;if(blade||hubb||ring||spoke)g.Box(cx+x,hub+y,zf,cx+x+1,hub+y+1,zf+1,hubb||ring||spoke?Ma("Iron"):d>r*0.86&&Q<2?C:Ma("PaintWhite"));}g.Box(cx,hub,zf,cx+1,hub+1,cz,me);int tl=B(2.2);g.Box(cx,hub,cz,cx+1,hub+1,cz+tl,me);for(int z=0;z<B(1.2);z++){int hv=V(9,5,2,1)-(z<B(0.3)?V(4,2,1,0):0);g.Box(cx,hub-hv,cz+tl-B(0.5)+z,cx+1,hub+hv+1,cz+tl-B(0.5)+z+1,C);}});
   Do(5,()=>{int tx=X(7.4),tz=X(2.4),st=B(1.2),th=B(1.8);double r=X(1.5);int e=(int)(r*0.7),pw=V(5,3,1,1);foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})g.Box(tx+i*e-pw/2,0,tz+j*e-pw/2,tx+i*e-pw/2+pw,st,tz+j*e-pw/2+pw,W2);g.Box(tx-(int)r,st-V(3,2,1,1),tz-(int)r,tx+(int)r,st,tz+(int)r,W2);Rundwand(tx,tz,st,st+th,r,V(4,2,1,1),S,true);Drum(g,tx,tz,st,st+th-V(4,2,1,1),r-V(4,2,1,1),0,0,Wa);if(Q<3)foreach(int y in new[]{st+th/6,st+th/2,st+th*5/6})Drum(g,tx,tz,y,y+V(2,1,1,1),r+V(1,1,0,0),V(2,2,1,1),0,M);if(Q<3){for(int x=cx;x<tx;x++)g.Set(x,st+th+V(3,2,1,1),tz,me);g.Box(tx,st+th-V(3,2,1,1),tz,tx+1,st+th+V(4,3,2,2),tz+1,me);}int px=tx-(int)r-V(5,3,1,1);g.Box(px,st+V(3,2,1,1),tz,tx-(int)r+1,st+V(5,3,2,2),tz+V(2,1,1,1),me);g.Box(px,st-V(3,1,0,0),tz,px+V(2,1,1,1),st+V(5,3,2,2),tz+V(2,1,1,1),me);});Trog(5.2,2.6,2.2,false,Wa);Hof(-2,-3,12,7);
  }
  void Garden()
  {
   int n=Parts(4);double one=2.3,l=n*one+0.6;Lot(0,l);most=B(5);if(fence>0||a["fence"]>0)Zaeune(0,0,l,8.4,"fblr",1,1.6);byte soil=Ma("Dirt"),gr=Ma("PaintGreen"),g2=Ma("DaubGreen");for(int i=0;i<n;i++)for(int j=0;j<2;j++)
    {
     int ii=i,jj=j,kd=(int)(Hash01(i,j,seed+67)*6);if(i==0&&j==1)kd=0;double x0=0.5+i*one,z0=1.2+j*3.5;Do(5,()=>{int ax=X(x0),az=X(z0),bx=X(x0+one-0.6),bz=X(z0+3),t=V(2,1,1,1),h=V(5,3,1,1);g.Box(ax,0,az,bx,h,bz,soil);Shell(g,ax,az,bx,bz,0,h+V(1,1,0,0),t,W);int cx=(ax+bx)/2,w0=bx-ax;int step=kd==0?B(0.95):kd==3?B(0.75):B(0.5);step=Max(step,V(8,4,2,2));for(int z=az+t+step/2;z<bz-t;z+=step)for(int c=0;c<(kd==0?1:2);c++){int x=kd==0?cx+(int)((Hash01(z,ii,68)-0.5)*w0*0.3):ax+w0*(1+2*c)/4;if(Hash01(x,z,seed+69)<0.1)continue;switch(kd){case 0:Kuerbis(g,x,h,z,Vd(6,3.2,1.6,1)*(0.8+0.4*Hash01(x,z,70)));break;case 1:{double r=Vd(3.6,2,1,0.8);int f=(int)Ceiling(r);for(int a0=-f;a0<f;a0++)for(int b0=-f;b0<f;b0++)for(int y=0;y<f*2-1;y++)if(Sq(a0+0.5)+Sq(b0+0.5)+Sq(y+0.5-r*0.8)<=r*r)g.Set(x+a0,h+y,z+b0,Hash01(a0,b0*7+y,71)<0.35?g2:gr);break;}case 2:{int hh=B(1);g.Box(x,h,z,x+1,h+hh,z+1,W2);for(int y=V(3,2,1,1);y<hh;y++)for(int a0=-V(3,2,1,0);a0<=V(3,2,1,0);a0++)for(int b0=-V(3,2,1,0);b0<=V(3,2,1,0);b0++){double q=Hash01(x+a0*3,y*5+z+b0,72);if(a0==0&&b0==0||Abs(a0)+Abs(b0)>V(3,2,1,1)||q>0.62)continue;g.Set(x+a0,h+y,z+b0,q<0.1?Ma("PaintRed"):q<0.35?g2:gr);}break;}case 3:{int hh=B(1.4);g.Box(x,h,z,x+V(1,1,1,1),h+hh,z+1,g2);for(int y=V(4,2,1,1);y<hh;y+=V(5,3,2,2)){int d=(y/V(5,3,2,2))&1;g.Box(x-(d==0?V(4,2,1,1):0),h+y,z,x+1+(d==1?V(4,2,1,1):0),h+y+1,z+1,gr);}g.Box(x,h+hh*6/10,z-V(1,1,0,0),x+V(2,1,1,1),h+hh*6/10+V(5,3,1,1),z+1,Ma("PaintYellow"));break;}case 4:for(int a0=-V(2,1,0,0);a0<=V(2,1,0,0);a0++)g.Box(x+a0,h,z,x+a0+1,h+V(6,3,1,1)-Abs(a0),z+1,a0==0?g2:gr);if(Q<2)g.Box(x,h,z,x+1,h+1,z+1,Ma("PaintOrange"));break;default:{int hh=V(5,3,1,1);for(int a0=-V(3,2,1,0);a0<=V(3,2,1,0);a0++)for(int b0=-V(3,2,0,0);b0<=V(3,2,0,0);b0++)if(Abs(a0)+Abs(b0)<=V(3,2,1,0))g.Box(x+a0,h,z+b0,x+a0+1,h+hh-(Abs(a0)+Abs(b0))/2,z+b0+1,Hash01(a0+x,b0+z,73)<0.2?Ma("PaintRed"):gr);break;}}}});}
   // the scarecrow
   Do(5,()=>{int cx=X(l/2),cz=X(4.5),t=V(2,1,1,1),h=B(2.1);g.Box(cx-t/2,0,cz,cx-t/2+t,h,cz+t,W2);int ay=B(1.35),al=B(0.85);g.Box(cx-al,ay,cz,cx+al,ay+t,cz+t,W2);int hw=V(5,3,1,1);for(int x=-al+V(3,2,1,0);x<al-V(3,2,1,0);x++){bool body=x>=-hw&&x<hw;int lo=body?B(0.6):ay-V(3,2,0,0);for(int y=lo;y<ay+V(3,2,1,1);y++)if(body||y>=ay-V(3,2,0,0))g.Box(cx+x,y-(body&&y==lo?(int)(Hash01(x,3,74)*V(3,2,0,0)):0),cz-V(2,1,0,0),cx+x+1,y+1,cz+V(3,2,1,1),Q<2&&((x+400)/V(3,2,1,1)+y/V(3,2,1,1))%3==0?C2:C);}foreach(int s in new[]{-1,1})g.Box(cx+(s<0?-al-V(2,1,0,0):al-1),ay-V(1,0,0,0),cz,cx+(s<0?-al+1:al+V(2,1,0,0)),ay+t,cz+t,Hy);Kuerbis(g,cx,ay+V(4,2,1,1),cz+1,Vd(5,2.8,1.4,1));int hy=ay+V(4,2,1,1)+(int)Round(Vd(5,2.8,1.4,1)*1.5)-V(1,1,0,0),hr=V(8,4,2,1);Drum(g,cx,cz+1,hy,hy+1,hr,0,0,Ma("TileTan"));for(int i=0;i<V(6,3,1,1);i++)Drum(g,cx,cz+1,hy+1+i,hy+2+i,Vd(4.6,2.6,1,0.75)*(1-i*0.12),0,0,i==0?C:Ma("TileTan"));if(Q<2){int fz=cz+1-(int)Vd(5,2.8,1.4,1);foreach(int s in new[]{-V(3,2,0,0),V(1,1,0,0)})g.Box(cx+s,ay+V(7,4,0,0),fz,cx+s+V(2,1,0,0),ay+V(9,5,0,0),fz+2,Ma("PaintBlack"));}});if(things){Fass(l-1,-0.8);Trog(1.6,-1,1.4,true,Wa);}Hof(-1.6,-2.4,l+1.6,10);
  }
  void Carts()
  {
   int n=Parts(4);double one=3.4,l=n*one;var m=Bx(0,0,l,6,0,nst>1?"3.1 2.4":"3.1",0,-1,"-");m.loft="o";Dach(m,3,0.85,0.5,0.5);Rahm(m);Do(4,()=>{var w=Of(m,0);int len=m.Long(0),pw=B(0.42),t=V(5,3,1,1),top=m.ys[1]-Slab;w.Box(0,0,0,len,top,m.th,0);for(int i=0;i<=n;i++){int x=Sym(len,n,i,pw,0);w.Box(x,Q<3?B(0.35):0,0,x+pw,top,pw,W2);if(Q<3)w.Box(x-V(2,1,0,0),0,-V(2,1,0,0),x+pw+V(2,1,0,0),B(0.35),pw+V(2,1,0,0),S2);if(Q<3)for(int q=0;q<B(0.7);q++)foreach(int s in new[]{-1,1}){int xx=s<0?x-1-q:x+pw+q;if(xx>=0&&xx<len)w.Box(xx,top-B(0.7)+q-V(3,2,1,1),V(1,1,0,0),xx+1,top-B(0.7)+q,t,W2);}}w.Box(0,top-V(6,3,1,1),0,len,m.ys[1],t,W2);});if(m.N>1)Do(6,()=>{if(Q>1||roomsK>2)return;int e=m.th;if(Aufgang(m.x0+e,(m.z0+m.z1)/2,m.x1-e,m.z1-e,m.ys[0],m.ys[1],new List<(int,int,int,int)>(),null,-1,2)!=null&&inside)Stellen(m.x0+e,m.z0+e,m.x1-e,m.z1-e,m.ys[1],B(2.2),'S',4);});Fr(m,2,nst>1?"-":". n0.6:1.4:2*3.4 .",". w1*3.4 .");if(nst>1)Fr(m,0,"-",". w1*3.4 .");Sockel(m,0.5,S2);Giebel(m,1,"w0.9:0.5");Giebel(m,3,"w0.9:0.5");Reiter(l/2,3,1.1,ridgeU);for(int i=0;i<n;i++){double x=(i+0.5)*one;if(i%3==0)Karren(x,2.9,1,1);else if(i%3==1)Karren(x,3,0,3);else{double xx=x;Do(6,()=>{if(heu>0)Heu(X(xx-1.1),X(2.6),X(xx+1.1),X(5.4),Slab,B(1.1*heu));});}}Do(7,()=>{int x=X(l)-B(0.05);var w=Face(g,0,0,X(l),X(6),3);double r=Vd(9,4.6,2.3,1.3);if(Q<3)Rad(w,B(3.4),Half0(r),-V(3,2,1,1),r,V(3,2,1,1));_=x;});Name0(m,0,m.ys[1]-V(5,3,1,1),3);Hof(-2,-4,l+2,8);
  }
  void Paddock()
  {
   double l=Parts(4)*3.4;Zaeune(0,0,l,10,"fblr",fence,2.4);Lot(0,l);var m=Bx(l-5.6,6,l-0.6,9.4,0,"2.6",0,-1,"-");int r=roofK;if(roofK==0)Dach(m,6,0.32,0.6,0.4);else Dach(m,3,0.7,0.5,0.4);roofK=r;Rahm(m);Do(4,()=>{var w=Of(m,0);int n=m.Long(0),pw=B(0.35);w.Box(pw,0,0,n-pw,m.Y1-V(6,3,1,1),m.th,0);g.Box(m.x0+m.th,0,m.z0,m.x1-m.th,Slab,m.z1-m.th,0);foreach(int x in new[]{0,n-pw})w.Box(x,0,0,x+pw,m.Y1,pw,W2);});if(heu>0)Do(6,()=>Heu(m.x0+m.th+1,m.z1-m.th-B(1),m.x1-m.th-1,m.z1-m.th,0,B(0.7*heu)));Trog(2.4,5,2.4,false,Wa);Do(7,()=>{int cx=X(l*0.45),cz=X(5.4),n=B(1.1),h=B(1),t=V(2,1,1,1);foreach(int s in new[]{-1,1})for(int q=0;q<h;q++){int d=q*B(0.5)/h+V(1,1,0,0);for(int x=-n;x<n;x++)if(Q>2||(x+400)%V(4,3,2,2)==0||q>=h-t||q<t)g.Set(cx+x,B(0.45)+q,cz+s*d-(s<0?1:0),W);}foreach(int x in new[]{cx-n,cx+n-t})foreach(int s in new[]{-1,1})for(int q=0;q<B(0.6);q++)g.Box(x,q,cz+s*(B(0.5)-q*B(0.45)/B(0.6))-1,x+t,q+1,cz+s*(B(0.5)-q*B(0.45)/B(0.6))+1,W2);if(heu>0)for(int x=-n+t;x<n-t;x++)for(int q=1;q<h+V(3,2,1,1);q++)for(int d=-q*B(0.5)/h;d<Max(1,q*B(0.5)/h);d++)if(g.Get(cx+x,B(0.45)+q,cz+d)==0)g.Set(cx+x,B(0.45)+q,cz+d,Hy);});Hof(-2,-3,l+2,12);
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
  sealed class Mass{public int wand=-1,x0,z0,x1,z1,th,skin,low,no;public int[]ys;public byte wall,wall2;public string use="",loft;public(int x0,int z0,int x1,int z1)?hole;public(int x0,int z0,int[,]lo,int[,]hi)?feld;public Mass hint,vorn,aus;public bool eins,ridgeX;public bool Auf=>loft=="o"||loft=="v";public bool hollow=true,flat=true,bare,spitz;public Func<int,int,int>roof;public int N=>ys.Length-1;public int Y0=>ys[0];public int Y1=>ys[ys.Length-1];public int Long(int s)=>s%2==0?x1-x0:z1-z0;public bool In(int x,int z)=>x>=x0+th&&z>=z0+th&&x<x1-th&&z<z1-th;}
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
     case 11:case 12:{double rise=half*Min(1,pitch);top=(x,z)=>{double u=1-(Ac(x,z)+0.5)/half;if(m.spitz)return y+Max(1,(int)Round(rise*1.3*Sqrt(Max(0,1-Sq((u+0.45)/1.45)))))+V(2,1,0,0);return y+Max(1,(int)Round(rise*Sqrt(Max(0,1-u*u))))+V(2,1,0,0);};break;}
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
   int t=V(2,1,1,1),h=V(16,8,4,2),m=Max(1,(int)Round(n/(1.6*U)));byte c=kd==5||kd>6?W2:M;bool Gate(int x){w.Where(x,0,out int gx,out int gz);gx-=shift;foreach(var q in gates)if(q.y==y+w.Level&&gx>=q.x0&&gx<=q.x1&&gz>=q.z0&&gz<=q.z1)return true;return false;}bool Free(int x)=>w.Get(x,y,0)==0&&w.Get(x,y+h/4,0)==0&&w.Get(x,y+h/2,0)==0&&w.Get(x,y+h*3/4,0)==0&&w.Get(x,y+h-1,0)==0&&(w.Get(x,y-1,0)!=0||w.Get(x,y-1,V(3,2,1,1))!=0);bool Post(int x){for(int i=0;i<=m;i++){int p=Clamp(Edge(n,m,i)-t/2,0,n-t);if(x>=p&&x<p+t)return true;}return false;}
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
  void Bank(double x,double z,int y=0)=>Ding(x,z,y,0.95,0.35,1,p=>{int l=V(14,7,3,2),d=V(4,2,1,1),h=V(7,4,2,1),t=V(2,1,1,1);for(int i=0;i<2*d;i+=V(3,2,1,1))p.Box(-l,h-t,-d+i,l,h,Min(d,-d+i+V(2,1,1,1)),W);foreach(int e in new[]{-l+t,l-2*t}){p.Box(e,0,-d,e+t,h-t,d,M);if(Q<2)p.Box(e,h,d-1,e+t,h+V(9,5,0,0),d,M);}if(Q<3)for(int i=0;i<V(2,2,1,0);i++)p.Box(-l,h+V(3,1,0,0)+i*V(4,2,1,1),d-t,l,h+V(6,2,1,0)+i*V(4,2,1,1),d,W);});
  void Fass(double x,double z,int y=0)=>Ding(x,z,y,0.45,0.45,1,p=>{int h=V(16,8,4,2),r=V(6,3,1,1);Drum(p,0,0,0,h,r+0.3,0,0,W2);if(Q<2)foreach(int yy in new[]{h/5,h*3/4})Drum(p,0,0,yy,yy+V(2,1,0,0),r+1,0,0,M);});
  void Holz(double x,double z)=>Ding(x,z,0,0.45,1.3,1.4,p=>{int l=B(1.2),w=B(0.35),h=B(1.1),t=V(2,1,1,1),r=V(4,2,1,1);foreach(int e in new[]{-l,l-t})p.Box(-w,0,e,w,h+t,e+t,W2);for(int b=-l+t;b<l-t;b++)for(int y=0;y<h;y++){double q=Hash01((b+900)/r,y/r,4);bool gap=Q<2&&((b+900)%r==0&&y%r==0);if(!gap)p.Box(-w,y,b,w,y+1,b+1,q<0.4?W2:q<0.75?W:Like(W));}});
  readonly List<(int x0,int z0,int x1,int z1)>pools=new List<(int,int,int,int)>();
  void Becken(double x0,double z0,double x1,double z1,int y=-1){if(y<0)y=Slab;pools.Add((X(x0),X(z0),X(x1),X(z1)));Do(1,()=>{int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1),e=V(4,2,1,1),dp=Min(y,B(0.7));g.Box(ax-e,Max(0,y-dp),az-e,bx+e,y,bz+e,P2);g.Box(ax,y-dp+(y>dp||dp>1?1:0),az,bx,y,bz,0);g.Box(ax,y-dp+(dp>1?1:0),az,bx,Max(y-dp+1,y-V(2,1,0,0)),bz,Wa);if(dp>1)g.Box(ax,y-dp,az,bx,y-dp+1,bz,Ma("PaintTeal"));if(Q<2)for(int s=0;s<2;s++){int xx=ax+B(0.4)+s*B(0.7);g.Box(xx,y-V(3,1,0,0),bz-1,xx+V(2,1,0,0),y+V(9,5,0,0),bz+1,Ma("Steel"));}});}
  void Garten(double x0,double z0,double x1,double skip,double z1,bool own=true)
  {
   if(ground==0)return;if(pool&&own){z0-=3.4;double w=Min(9,x1-x0-3),px=x0+1.5+(x1-x0-3-w)*0.3;Becken(px,z0+1,px+w,z0+4.8);if(things){Stuhl(px+w*0.3,z0+6.3);Stuhl(px+w*0.3+1.6,z0+6.3);Schirm(px+w*0.3+0.8,z0+7.5);}}Lot(Min(x0,0),x1);int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1);Do(1,()=>{int st=V(16,8,4,2),jt=V(1,1,0,0);for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){bool wet=false;foreach(var q in pools)wet|=x>=q.x0&&x<q.x1&&z>=q.z0&&z<q.z1;if(wet)continue;bool line=jt>0&&((x-ax)%st==0||(z-az)%st==0);byte c=line||Hash01((x-ax)/st,(z-az)/st,14+seed)<0.2?P2:P;for(int y=0;y<Slab-(line?jt:0);y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,c);}});
  }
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
  void Heu(int x0,int z0,int x1,int z1,int y,int h,double round=0.6){byte h2=Ma("TileTan");for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){double e=Min(Min(x-x0,x1-1-x),Min(z-z0,z1-1-z))+0.7,q=Min(1,e/(Min(x1-x0,z1-z0)*0.5)),n=Hash01(x/V(3,2,1,1),z/V(3,2,1,1),33+seed);int t=Max(1,(int)Round(h*(1-round+round*Sqrt(q))+(n-0.5)*V(3,2,1,0)));for(int i=0;i<t;i++)if(g.Get(x,y+i,z)==0)g.Set(x,y+i,z,Hash01(x*3+i,z,34)<0.25?h2:Hy);else if(y>B(2))break;}}
  void Heuboden(Mass m,bool alongZ,double side,double end0,double end1,double stall=2.6)
  {
   int t=m.th,sd=side>0?B(side):0,e0=B(end0),e1=B(end1);int wd=alongZ?m.x1-m.x0:m.z1-m.z0,len=alongZ?m.z1-m.z0:m.x1-m.x0;if(wd-2*t-2*sd<B(2.3))sd=Max(0,(wd-2*t-B(2.3))/2);if(len-2*t-e0-e1<B(4)){e0=0;e1=Min(e1,Max(B(1.6),len-2*t-B(4)));}var h=alongZ?(x0:m.x0+t+sd,z0:m.z0+t+e0,x1:m.x1-t-sd,z1:m.z1-t-e1):(x0:m.x0+t+e0,z0:m.z0+t+sd,x1:m.x1-t-e1,z1:m.z1-t-sd);m.hole=h;int ea=e0,eb=e1;
   Do(6,()=>
   {
    if(Q>1||roomsK>2||m.roof==null)return;int y=m.Y1,r=V(2,1,1,1),st=Max(sd,Min(B(stall),(wd-2*t-B(2.1))/2));for(int x=m.x0+t;x<m.x1-t;x++)for(int z=m.z0+t;z<m.z1-t;z++)if(g.Get(x,y-1,z)==m.wall)g.Set(x,y-1,z,Fl);
    foreach(int e in new[]{0,1}){if((e==0?ea:eb)==0)continue;int a0=t+st+V(2,1,0,0),mid=(len+ea-eb)/2,b0=e==0?t+ea-B(1.1):ea>0?mid:t+V(4,2,1,1),b1=e==1?len-t-eb+B(1.1):eb>0?mid:len-t-V(4,2,1,1);while(a0<wd/2-B(1.1)&&m.roof(alongZ?m.x0+a0:m.x0+mid,alongZ?m.z0+mid:m.z0+a0)-(tiles==2?V(10,5,2,1):V(4,2,1,1))<y+V(32,16,8,4))a0++;int a1=wd-a0;var up=new List<(int,int,int,int)>();bool Leiter(int u0,int u1)=>Aufgang(m.x0+(alongZ?a0:u0),m.z0+(alongZ?u0:a0),m.x0+(alongZ?a1:u1),m.z0+(alongZ?u1:a1),m.ys[0],y,up,null,-1,2)!=null;if(Leiter(b0,b1)||Leiter(e==0?b0:t+V(4,2,1,1),e==1?b1:len-t-V(4,2,1,1))){var u=up[0];gates.Add((u.Item1,u.Item3,u.Item2,u.Item4,y));}}
    for(int s=0;s<4;s++)Gel(Face(g,h.x0-r,h.z0-r,h.x1+r,h.z1+r,s),(s%2==0?h.x1-h.x0:h.z1-h.z0)+2*r,y,9);if(heu==0||!inside)return;int path=B(0.9),hh=B(heu>1?1.7:1.1);
    void Berg(int x0,int z0,int x1,int z1){bool ax=x1-x0>z1-z0;int n=ax?x1-x0:z1-z0,k=Max(1,n/B(3));if(Min(x1-x0,z1-z0)<B(0.7))return;for(int i=0;i<k;i++){double q=Hash01(i,x0+z0,seed+91);if(heu<2&&q<0.25&&k>1)continue;int a0=Edge(n,k,i)+V(2,1,0,0),a1=Edge(n,k,i+1)-V(2,1,0,0);int fr=B(0.6);if(steps.Exists(p=>p.y==y&&p.x0-shift-fr<(ax?x0+a1:x1)&&p.x1-shift+fr>(ax?x0+a0:x0)&&p.z0-fr<(ax?z1:z0+a1)&&p.z1+fr>(ax?z0:z0+a0)))continue;Heu(ax?x0+a0:x0,ax?z0:z0+a0,ax?x0+a1:x1,ax?z1:z0+a1,y,(int)(hh*(0.75+q*0.4)));}}
    if(alongZ){Berg(m.x0+t,m.z0+t,h.x0-path,m.z1-t);Berg(h.x1+path,m.z0+t,m.x1-t,m.z1-t);if(ea>0)Berg(h.x0,m.z0+t,h.x1,h.z0-path-B(0.4));if(eb>0)Berg(h.x0,h.z1+path+B(0.4),h.x1,m.z1-t);}
    else{Berg(m.x0+t,m.z0+t,m.x1-t,h.z0-path);Berg(m.x0+t,h.z1+path,m.x1-t,m.z1-t);if(ea>0)Berg(m.x0+t,h.z0,h.x0-path-B(0.4),h.z1);if(eb>0)Berg(h.x1+path+B(0.4),h.z0,m.x1-t,h.z1);}
   });
  }
  void Speicher(Mass m,bool hay,double x0=0,double x1=0){m.loft=hay?"H":"A";Do(6,()=>{if(Q>1||roomsK>2||m.roof==null)return;var l=new List<(int,int,int,int)>();var d=Boden(m,(q,i)=>l,x1>x0?(X(x0),m.z0+m.th,X(x1),m.z1-m.th):null);if(d==null||!inside)return;if(!hay){Stellen(d.x0,d.z0,d.x1,d.z1,d.Y0,B(2.6),'A',m.no);return;}if(heu==0)return;bool ax=d.x1-d.x0>d.z1-d.z0;int n=ax?d.x1-d.x0:d.z1-d.z0,w=(ax?d.z1-d.z0:d.x1-d.x0)*45/100,k=Max(1,n/B(3));for(int i=0;i<k;i++)foreach(int s in new[]{0,1}){double q=Hash01(i,s,seed+m.no);if(heu<2&&q<0.4)continue;int a0=Edge(n,k,i)+2,a1=Edge(n,k,i+1)-2,x0=ax?d.x0+a0:s==0?d.x0:d.x1-w+B(0.5),x1=ax?d.x0+a1:s==0?d.x0+w-B(0.5):d.x1,z0=!ax?d.z0+a0:s==0?d.z0:d.z1-w+B(0.5),z1=!ax?d.z0+a1:s==0?d.z0+w-B(0.5):d.z1;if(l.Exists(p=>p.Item1<x1&&p.Item3>x0&&p.Item2<z1&&p.Item4>z0))continue;Heu(x0,z0,x1,z1,d.Y0,(int)(B(heu>1?1.4:0.9)*(0.7+q*0.4)));}});}
  void Schober(int cx,int cz,int y,double r,int h,bool pole=true){byte h2=Ma("TileTan");for(int i=0;i<h;i++){double u=(i+0.5)/h,q=r*(u<0.35?0.84+0.16*Sin(u/0.35*PI/2):Pow(1-(u-0.35)/0.65,0.62));int far=(int)q+2;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d<=q+(Hash01(x*5+i,z,35)-0.5)*V(2,1,0,0)&&d>q-r*0.5-2)g.Set(cx+x,y+i,cz+z,Hash01(x+i*3,z,36)<0.25?h2:Hy);}}if(pole)g.Box(cx,y+h-2,cz,cx+V(2,1,1,1),y+h+V(12,6,2,1),cz+V(2,1,1,1),W);}
  void Ballen(Pen p,int x,int y,int z,int n,int h,int b){byte h2=Ma("TileTan");for(int i=0;i<n;i++)for(int j=0;j<h;j++)for(int k=0;k<b;k++){bool rope=Q<2&&(i==n/4||i==n-1-n/4);p.Set(x+i,y+j,z+k,rope?W2:Hash01(x+i*3+z,y+j*5+k,37)<0.25?h2:Hy);}}
  void Stapel(int x0,int z0,int nx,int ny,int nz,int y){int l=V(16,8,4,2),h=V(8,4,2,1),b=V(8,4,2,1);for(int j=0;j<ny;j++)for(int i=0;i<nx-j/2;i++)for(int k=0;k<nz;k++)if(Hash01(i*7+k,j,seed+38)<1.15-0.25*j/Max(1,ny-1))Ballen(g,x0+i*l+(j&1)*l/2*(j>0?1:0),y+j*h,z0+k*b,l,h,b);}
  void Zaun(Pen w,int n,int y,int k)
  {
   int h=V(18,9,4,2),t=V(2,1,1,1),pw=V(4,2,1,1),c=Max(1,(int)Round(n/(2.0*U)));bool Free(int x)=>w.Get(x,y+1,0)==0;if(k==3){byte s1=Like(S2),s2=Like(S2,1);int st=V(5,3,2,1),ch=V(4,2,1,1);for(int x=0;x<n;x++)for(int j=0;j<h-V(2,1,1,0)+(int)(Hash01(x/st,3,seed)*V(4,2,1,0));j++)for(int z=0;z<V(7,4,2,1);z++){if(w.Get(x,y+j,z)!=0)continue;double q=Hash01((x+(j/ch&1)*st/2)/st,j/ch,z/Max(1,st/2)+40);bool joint=Q==0&&z==0&&((x+(j/ch&1)*st/2)%st==0||j%ch==0)&&q<0.8;if(!joint)w.Set(x,y+j,z,q<0.3?s1:q>0.75?s2:S2);}return;}
   for(int i=0;i<=c;i++){int x=Sym(n,c,i,pw,0);if(Free(x))w.Box(x,y,0,x+pw,y+h+(k==1?V(2,1,0,0):0),pw,W2);}for(int x=0;x<n;x++)
   {
    if(!Free(x))continue;switch(k)
    {
     case 0:foreach(int j in Q>1?new[]{h/2,h-1}:new[]{h/4,h*55/100,h-V(4,2,0,0)})w.Box(x,y+j,0,x+1,y+j+V(3,2,1,1),t,W);break;
     case 1:{foreach(int j in new[]{h/4,h*7/10})if(Q<3)w.Box(x,y+j,t,x+1,y+j+V(2,1,1,1),t+V(1,1,0,0),W2);int p=V(6,3,2,2),u=x%p,pn=V(4,2,1,1);if(u<pn)w.Box(x,y+V(1,1,0,0),0,x+1,y+h-(Q==0?Abs(2*u-pn+1)/2:0),t,W);break;}
     case 2:{int p=V(8,4,3,2);bool stake=x%p<V(2,1,1,1);for(int j=0;j<h;j++)if(stake&&Q<3||j<h-V(2,1,1,0))w.Set(x,y+j,((x/p+j/V(2,1,1,1))&1)==0?0:V(1,1,0,0),stake?W2:(j/V(2,1,1,1)&1)==0?W:Like(W));break;}
     case 4:for(int j=V(2,1,0,0);j<h;j+=V(6,3,2,2))w.Box(x,y+j,0,x+1,y+Min(h,j+V(4,2,1,1)),t,W);break;
     default:{int p=V(4,2,1,1);double q=Hash01(x/p,5,seed);if(Q==0&&x%p==p-1)break;w.Box(x,y,0,x+1,y+h-(int)(q*V(7,4,2,1)),t,q<0.4?W2:W);break;}
    }
   }
  }
  void Zaeune(double x0,double z0,double x1,double z1,string sides,int k,double gate=0){int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1);if(zaun>0)k=zaun-1;Do(5,()=>{foreach(char c in sides){int s=c=='f'?0:c=='r'?1:c=='b'?2:3,n=s%2==0?bx-ax:bz-az;var w=Face(g,ax,az,bx,bz,s);if(s>0||gate==0){Zaun(w,n,0,k);continue;}int gw=B(gate),a0=(n-gw)/2,h=V(18,9,4,2),t=V(2,1,1,1),pw=V(5,3,1,1);Zaun(w,a0,0,k);Zaun(w.At(a0+gw,0,0),n-a0-gw,0,k);foreach(int x in new[]{a0-pw,a0+gw})w.Box(x,0,0,x+pw,h+V(5,3,1,1),pw,W2);for(int x=a0;x<a0+gw;x++){bool end=x<a0+t||x>=a0+gw-t;int u=(x-a0)*(h-V(7,4,2,1))/gw;for(int j=V(3,2,1,0);j<h;j++)if(end||(j-V(3,2,1,0))%V(6,3,2,1)<t||Abs(j-V(4,2,1,0)-u)<V(2,1,1,0)){if(doorsOpen&&Q<2)w.Set(a0,j,pw+x-a0,W);else w.Set(x,j,1<pw?1:0,W);}}}});}
  void Rad(Pen p,int cx,int cy,int z,double r,int th,int spokes=8){for(int a0=(int)-r-1;a0<=r;a0++)for(int b0=(int)-r-1;b0<=r;b0++){double u=a0+0.5,v=b0+0.5,d=Sqrt(u*u+v*v);if(d>r)continue;double an=Atan2(u,v)/PI*spokes/2,f=Abs(an-Round(an))*2*PI/spokes*d;byte c=d>r-Vd(1,0.8,0,0)&&Q<2?M:d>r-Vd(3,2,1.1,1)?W2:d<Vd(3,1.6,0.8,0.6)?W:f<Vd(1,0.7,0.55,0.4)?W:(byte)0;if(c!=0)p.Box(cx+a0,cy+b0,z,cx+a0+1,cy+b0+1,z+th,c);}}
  static int Half0(double r)=>(int)Floor(Sqrt(Max(0,r*r-0.25))+0.5);
  void Karren(double x,double z,int k,int dir=0)=>Ding(x,z,0,k==0?1.4:1.9,k==0?0.9:1.1,1.5,p0=>{var p=p0.At(0,0,0,dir);int l=B(k==0?1.1:1.7),w0=B(0.65),y=V(11,6,3,1),t=V(2,1,1,1);double r=Vd(9,4.6,2.3,1.2);p.Box(-l,y,-w0,l,y+t,w0,W);foreach(int s in new[]{-w0,w0-t})for(int j=0;j<V(7,4,1,1);j++)if(Q>0||j%4!=3)p.Box(-l,y+t+j,s,l,y+t+j+1,s+t,W);p.Box(l-t,y+t,-w0,l,y+t+V(7,4,1,1),w0,W);foreach(int e in k==0?new[]{0}:new[]{-l*6/10,l*6/10}){foreach(int s in new[]{-w0-V(3,2,1,1),w0})Rad(p,e,Half0(r),s,r,V(3,2,1,1));p.Box(e-V(1,1,0,0),Half0(r)-1,-w0,e+1,Max(y,Half0(r)+1),w0,W2);}if(k==0)foreach(int s in new[]{-w0,w0-t})p.Box(-l-B(0.9),y,s,-l,y+t,s+t,W);if(k==0)p.Box(-l-B(0.5),0,-t/2,-l-B(0.5)+t,y,t-t/2,W2);if(k>0||heu>1){int hh=V(16,8,4,2);for(int a0=-l;a0<l;a0++)for(int b0=-w0;b0<w0;b0++){double e=Min(Min(a0+l,l-1-a0)/(double)B(0.8),Min(b0+w0,w0-1-b0)/(double)B(0.4));int tt=(int)(hh*(0.5+0.5*Min(1,e)));for(int j=0;j<tt;j++)if(p.Get(a0,y+t+j,b0)==0)p.Set(a0,y+t+j,b0,Hash01(a0*3+j,b0,41)<0.25?Ma("TileTan"):Hy);}}});
  static readonly string[]Hahn={".......##.","##.....###","###...###.","#########.",".########.","..######..","...####...","....##...."};
  void Fahne(int cx,int cz,int y){int h=V(14,7,3,2);g.Box(cx,y-1,cz,cx+1,y+h,cz+1,M);if(Q>2)return;if(Q==2){g.Box(cx-1,y+2,cz,cx+2,y+3,cz+1,M);return;}g.Box(cx-V(5,3,0,0),y+h/2,cz,cx+V(6,4,0,0),y+h/2+1,cz+1,M);g.Box(cx,y+h/2,cz-V(5,3,0,0),cx+1,y+h/2+1,cz+V(6,4,0,0),M);int n=Q==0?8:4;for(int r=0;r<n;r++)for(int i=0;i<(Q==0?10:5);i++)if(Hahn[Q==0?r:r*2][Q==0?i:i*2]=='#')g.Set(cx+V(5,2,0,0)-i,y+h+n-1-r,cz,M);}
  int ridge=0;
  void Reiter(double x,double z,double wide,int k,double high=1.1){if(ridge>0)k=ridge-1;if(k==0)return;int cx=X(x),cz=X(z);Do(5,()=>{int hw=Max(1,B(wide/2)),top=Hoch(cx,cz);if(k==2){Fahne(cx,cz,top);return;}int y0=Min(Hoch(cx-hw,cz-hw),Hoch(cx+hw-1,cz+hw-1))-1,y1=top+B(high),t=V(2,1,1,1);g.Box(cx-hw,y0,cz-hw,cx+hw,y1,cz+hw,S);if(Q<3)for(int s=0;s<4;s++){var w=Face(g,cx-hw,cz-hw,cx+hw,cz+hw,s);int n=2*hw,ya=top+V(5,3,1,1);for(int xx=t;xx<n-t;xx++)for(int y=ya;y<y1-t;y++)w.Set(xx,y,0,(y-ya)%V(3,2,2,2)==0?T:Q<2?(byte)0:W2);if(Q<2){foreach(int e in new[]{0,n-t})w.Box(e,top,-1,e+t,y1,1,T);w.Box(0,y1-t,-1,n,y1,1,T);}}int o=V(5,3,1,1),hh=hw+o;for(int i=0;i<hh;i++){int q=hh-i;int yy=y1+i*8/10;g.Box(cx-q,yy,cz-q,cx+q,yy+1,cz+q,R);}int yt=y1+hh*8/10;if(k==3)Fahne(cx,cz,yt);else if(Q<3)g.Box(cx-V(1,1,0,0),yt-1,cz-V(1,1,0,0),cx+1,yt+V(5,3,1,1),cz+1,T);});}
  void Silo0(double x,double z,double r0,double high,int k){int cx=X(x),cz=X(z),h=(int)Round(B(high)*ky);double r=Max(1.5,r0*kx*U);most=Max(most,h+B(8));Do(1,()=>{byte c=Ma(k==0?"Oak":k==1?"Suevite":k==2?"RedBrick":"Steel"),c2=Ma(k==0?"Walnut":k==1?"Granite":k==2?"OrangeBrick":"Andesite"),hoop=Ma(k==3?"Lead":"Iron"),dm=k==0?R:Ma("Steel");int far=(int)r+2;for(int a0=-far;a0<far;a0++)for(int b0=-far;b0<far;b0++){double d=Sqrt(Sq(a0+0.5)+Sq(b0+0.5));if(d>r||d<=r-V(5,3,2,1))continue;double an=Atan2(a0+0.5,-b0-0.5)*r;for(int y=0;y<h;y++){bool second=k==0?((int)Floor(an/V(4,2,1,1))&1)==0&&Q<3:k==1?Hash01((int)Floor(an/V(8,4,2,1)),y/V(8,4,2,1),43)<0.2:k==2?Hash01((int)Floor(an/V(8,4,2,1)),y/V(4,2,1,1),44)<0.25:y%V(8,4,2,2)<V(2,1,1,1);g.Set(cx+a0,y,cz+b0,second?c2:c);}}if(Q<3&&k!=2)for(int y=B(0.8);y<h-V(4,2,1,1);y+=B(k==0?1.1:1.6))Drum(g,cx,cz,y,y+V(2,1,1,1),r+V(1,1,0,0),V(3,2,1,1),0,hoop);Drum(g,cx,cz,h-1,h,r,0,0,c);int dh=k==0||k==2?(int)(r*1.1):(int)(r*0.7);for(int i=0;i<dh;i++){double u=(i+0.5)/dh,q=k==0||k==2?(r+V(4,2,1,0))*(1-u):r*Sqrt(1-u*u),q1=k==0||k==2?q-2:r*Sqrt(Max(0,1-Sq((i+1.5)/dh)));Drum(g,cx,cz,h+i,h+i+1,Max(0.75,q),Max(2,q-q1+V(3,2,1,1)),0,i%V(5,3,2,2)==0&&k!=1&&Q<3?c2:k==0||k==2?R:dm);}if(Q<3){int lw=V(4,2,1,1);var w=g.At(cx,0,cz-(int)r-1);for(int y=B(0.6);y<h;y++){bool rung=y%V(5,3,2,2)<V(2,1,1,1);w.Box(-lw,y,-V(1,0,0,0),-lw+V(1,1,1,1),y+1,V(2,2,2,1),hoop);w.Box(lw-1,y,-V(1,0,0,0),lw,y+1,V(2,2,2,1),hoop);if(rung)w.Box(-lw,y,0,lw,y+1,1,hoop);}}});}
  void Kuerbis(Pen p,int x,int y,int z,double r){byte o=Ma("PaintOrange"),o2=Ma("DaubOrange");int f=(int)Ceiling(r),h=Max(1,(int)Round(r*1.5));for(int a0=-f;a0<f;a0++)for(int b0=-f;b0<f;b0++)for(int j=0;j<h;j++){double d=Sq((a0+0.5)/r)+Sq((b0+0.5)/r)+Sq((j+0.5-h/2.0)/(h*0.56));if(d>1)continue;double an=Atan2(a0+0.5,b0+0.5)*4/PI;p.Set(x+a0,y+j,z+b0,Q<2&&Abs(an-Round(an))<0.16?o2:o);}p.Box(x,y+h-1,z,x+V(2,1,1,1),y+h+V(3,1,0,0),z+V(2,1,1,1),Ma("DaubGreen"));}
  void Leiter2(Pen w,int x,int y1,int out0){int lw=V(4,2,1,1),t=V(2,1,1,1);for(int y=0;y<y1;y++){int z=-out0+out0*y/Max(1,y1)-1;foreach(int e in new[]{x-lw,x+lw-t})if(w.Get(e,y,z)==0)w.Box(e,y,z,e+t,y+1,z+t,W);if(y%V(5,3,2,2)==V(3,1,1,1))for(int xx=x-lw;xx<x+lw;xx++)if(w.Get(xx,y,z)==0)w.Set(xx,y,z,W);}}
  void Trog(double x,double z,double l,bool alongX,byte what,double high=0.55)=>Ding(x,z,0,alongX?l/2:0.35,alongX?0.35:l/2,0.8,p0=>{var p=p0.At(0,0,0,alongX?0:1);int n=B(l/2),d=Max(1,B(0.32)),h=Max(1,B(high)),t=V(2,1,1,1);p.Box(-n,0,-d,n,h,d,S2);if(d>t&&n>t){p.Box(-n+t,Max(1,h/2),-d+t,n-t,h,d-t,0);p.Box(-n+t,Max(1,h/2)-1,-d+t,n-t,h-V(1,1,0,0),d-t,what);}});
  void Boxen(Mass m,bool alongZ,double one=2.6)=>Do(6,()=>{if(Q>1||!inside)return;int y=m.ys[0],t=V(2,1,1,1),h=B(1.2),dp=B(2.2);foreach(int s in alongZ?new[]{1,3}:new[]{0,2}){var w=Of(m,s);int n=m.Long(s),k=Max(1,(int)Round((n-2*m.th)/(one*U)));int tief=alongZ?m.x1-m.x0:m.z1-m.z0;if(tief<B(6.4))dp=B(1.7);dp=Min(dp,(tief-2*m.th-B(1.1))/2);for(int i=0;i<=k;i++){int x=m.th+Edge(n-2*m.th,k,i)-t/2;if(i>0&&i<k)for(int z=m.th;z<m.th+dp;z++)for(int j=0;j<h;j++){if(w.Get(x,y+j,z)!=0)continue;if(j%V(5,3,1,1)!=V(4,2,9,9))w.Box(x,y+j,z,x+t,y+j+1,z+1,W);}int px=Clamp(x-t/2,m.th,n-m.th-2*t);if(w.Get(px,y+h,m.th+dp)==0){int top=y;while(top<m.ys[1]-Slab&&w.Get(px,top,m.th+dp)==0)top++;w.Box(px,y,m.th+dp,px+2*t,top,m.th+dp+2*t,W2);}if(i==k)break;int a0=m.th+Edge(n-2*m.th,k,i)+t,a1=m.th+Edge(n-2*m.th,k,i+1)-t;int mh=V(10,5,2,1),md=V(8,4,2,1);bool door=false;for(int xx=a0;xx<a1&&!door;xx+=V(4,2,1,1))door=w.Get(xx,y+B(0.5),1)==0||w.Get(xx,y+B(0.5),m.th)!=0;if(door)continue;w.Box(a0,y+V(5,3,1,1),m.th,a1,y+mh,m.th+md,W);w.Box(a0+t,y+V(7,4,1,1),m.th,a1-t,y+mh,m.th+md-t,Hy);if(heu>0)for(int xx=a0;xx<a1;xx++)for(int z=m.th+md;z<m.th+dp;z++)if(w.Get(xx,y,z)==0&&Hash01(xx,z,45)<0.7)w.Set(xx,y,z,Hy);}}});
  void Zungen(Mass m,int s,int y,byte c)=>Do(5,()=>{if(Q>2)return;var w=Of(m,s);int n=m.Long(s),p=V(16,8,4,2),b=V(7,4,2,1),h=V(11,6,2,1),k=Max(1,n/p);for(int i=0;i<k;i++){int x0=Sym(n,k-1,i,b,p/3);for(int j=0;j<h;j++){int cut=j>h/2?(j-h/2)*b/h:0;for(int x=x0+cut;x<x0+b-cut;x++)if(w.Get(x,y-j,0)==m.wall&&w.Get(x,y-j,-1)==0)w.Box(x,y-j,-V(1,1,0,0),x+1,y-j+1,1,c);}}});
  void Vordach(double x0,double x1,double zw,double deep,double high,double pitch,double posts=0){int ax=X(x0),bx=X(x1),z1=X(zw),d=B(deep),y1=(int)Round(B(high)*ky);Do(2,()=>{int run=tiles==0||tiles==4?V(4,2,1,1):1;Cover(null,ax,z1-d,bx,z1,(x,z)=>y1-(int)Round(pitch*run*((z1-1-z)/run)),tiles==2?V(8,4,2,1):V(4,2,1,1),R,tiles==2?(byte)0:W2,1);});if(posts>0)Do(5,()=>{int k=Max(1,(int)Round((x1-x0)/posts)),pw=V(5,3,1,1),zp=z1-d+V(6,3,1,1),y=y1-(int)(pitch*(d-V(6,3,1,1)))-V(3,2,1,1);for(int i=0;i<=k;i++){int x=ax+Sym(bx-ax,k,i,pw,V(5,3,1,1));int top=Max(1,y);while(top<y1+B(1)&&g.Get(x,top,zp)==0)top++;if(g.Get(x,1,zp)==0)g.Box(x,0,zp,x+pw,top,zp+pw,W2);}});}
  void Nase(Mass m,double over,double wide)=>Do(5,()=>{if(Q>2||m.roof==null||m.x1-m.x0>m.z1-m.z0+B(3))return;int cx=(m.x0+m.x1)/2,z0=m.z0-(int)Round(B(over)*eaveK/100.0),n=B(wide),y=0;for(int yy=most;yy>0&&y==0;yy--)if(g.Get(cx,yy,z0+1)!=0)y=yy+1;if(y==0)return;for(int i=0;i<n;i++){int hw=n-i;for(int x=-hw;x<hw;x++){int yy=y-(int)Round((x<0?-x-1:x)*0.7)-1;if(g.Get(cx+x,yy,z0-i-1)==0)g.Box(cx+x,yy-V(3,2,1,1)+1,z0-i-1,cx+x+1,yy+1,z0-i,R);}}int zb=z0-B(0.7);g.Box(cx-V(1,1,0,0),y-B(0.9),zb,cx+1,y-V(3,2,1,1),zb+1,M);});
  void Rundwand(int cx,int cz,int y0,int y1,double r,int th,byte c,bool boards){byte c1=Like(c),c2=Like(c,1);int far=(int)r+1,sw=boards?V(4,2,1,1):V(8,4,2,1),sh=V(5,3,1,1);for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>r||d<=r-th)continue;double an=Atan2(x+0.5,-z-0.5)*r+4000;for(int y=y0;y<y1;y++){int j=(y-y0)/sh;double q=boards?Hash01((int)(an/sw),3,51):Hash01((int)((an+(j&1)*sw/2)/sw),j,52);g.Set(cx+x,y,cz+z,q<(boards?0.3:0.22)?c1:q>0.84&&!boards?c2:c);}}}
  void Kegel(int cx,int cz,int y,double r,double pitch,bool broken,double rw){double p=pitch*pitchK/100;most=Max(most,y+(int)(r*p*1.3)+B(4));Do(2,()=>{int f=(int)r+1,run=tiles==0||tiles==4?V(4,2,1,1):1;Cover(null,cx-f,cz-f,cx+f,cz+f,(x,z)=>{double d=Sqrt(Sq(x+0.5-cx)+Sq(z+0.5-cz));if(d>r)return int.MinValue;double e=Floor((r-d)/run+1)*run,k=r*0.4;return y+(int)Round(broken?e<k?e*p*1.7:k*p*1.7+(e-k)*p*0.6:e*p);},tiles==2?V(9,5,2,1):V(4,2,1,1),R,0,0);for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>rw||d<=rw-V(8,4,2,1))continue;for(int yy=y;yy<y+r*2&&g.Get(cx+x,yy,cz+z)==0;yy++)g.Set(cx+x,yy,cz+z,S);}});}
 }
}
