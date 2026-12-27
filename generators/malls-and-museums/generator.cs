using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class MallsAndMuseumsGenerator:IShapeGenerator
{
 public string Name=>"MallsAndMuseums";
 public string DisplayName=>Lang.L("Malls, museums, high tech","ТЦ, музеи и хай-тек");
 public string Description=>Lang.L("Big buildings of our time after real plans, 26 kinds. Shops: a round shopping centre, a long mall with a street of glass, an arcade, a row of shops, a supermarket, a glass cube, a car showroom, a cinema. Museums and halls: a white one with saw teeth, a spiral, one with its pipes outside, a glass pyramid, stacked boxes, a box hung from red frames, a concert hall of shells, a sphere in a glass cube. High tech, travel and sport: a white and black complex with a landing place, an airport, a petrol station, a stadium, an ice rink, a pool, a folded library, a ring, a hospital, a car park. Inside there are shops, moving stairs, lifts, ticket desks, galleries, seats in rows.","Большие современные здания по настоящим планам, 26 видов. Магазины: круглый торговый центр, длинный молл со стеклянной улицей, пассаж, ряд лавок, супермаркет, стеклянный куб, автосалон, кинотеатр. Музеи и залы: белый с пилообразной крышей, спираль, с трубами наружу, стеклянная пирамида, сложенные коробки, коробка на красных рамах, концертный зал из ракушек, шар в стеклянном кубе. Хай-тек, транспорт и спорт: чёрно-белый комплекс с вертолётной площадкой, аэропорт, заправка, стадион, ледовая арена, бассейн, гранёная библиотека, кольцо, больница, парковка. Внутри магазины, эскалаторы, лифты, кассы, галереи, ряды кресел.");

 static readonly string[]Kinds={
  "Round|Round shopping centre|Круглый торговый центр","Mall|Mall with a street of glass|Молл со стеклянной улицей","Arcade|Shopping arcade|Пассаж","Strip|Row of shops|Ряд магазинов","Super|Supermarket|Супермаркет","Cube|Glass cube shop|Магазин в стеклянном кубе","Cars|Car showroom|Автосалон","Cinema|Cinema|Кинотеатр",
  "Sheds|White museum with saw teeth|Белый музей с пилообразной крышей","Spiral|Spiral museum|Музей-спираль","Pipes|Museum with its pipes outside|Музей с трубами наружу","Pyramid|Glass pyramid|Стеклянная пирамида","Stacked|Museum of stacked boxes|Музей из сложенных коробок","Hung|Box hung from red frames|Коробка на красных рамах","Shells|Concert hall of shells|Концертный зал из ракушек","Sphere|Sphere in a glass cube|Шар в стеклянном кубе",
  "Hub|High-tech complex with a landing place|Хай-тек комплекс с вертолётной площадкой","Airport|Airport|Аэропорт","Petrol|Petrol station|Заправка","Stadium|Stadium|Стадион","Rink|Ice rink|Ледовая арена","Pool|Swimming pool|Бассейн","Library|Folded library|Гранёная библиотека","Ring|Ring of offices|Здание-кольцо","Hospital|Hospital|Больница","Parking|Car park|Парковка"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Tops={"Auto|As the kind has it|Как у вида","None|Nothing|Ничего","Machines|Machines|Вентиляция","Sun|Sun panels|Солнечные панели","Grass|Grass|Трава","Pad|Landing place|Вертолётная площадка","Tank|Water tank|Бак с водой","Letters|Letters on a frame|Буквы на раме"};
 static readonly string[]Grounds={"None|Nothing|Ничего","Paved|Paving|Мощение","Cars|Car park|Стоянка с машинами","Trees|Lawns and trees|Газоны и деревья"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Insides={"All|Rooms with furniture|Комнаты с мебелью","Rooms|Rooms without furniture|Комнаты без мебели","Empty|Empty|Пусто"};
 const string Stones="Auto Plaster PaintWhite Chalk WhiteMarble Limestone Travertine Andesite Suevite Phyllite Basalt Shale Granite Steel DaubLight DaubTan DaubAsh DaubOrange CreamBrick RedBrick Clinker Larch Oak Walnut";
 const string Covers="Auto Andesite Shale Steel Lead Chalk OldCopper TileGray TileBlack Suevite DaubAsh";
 const string Glasses="Auto Glass Quartz BlueGlass GreenGlass SmokyGlass BrownGlass VintageGlass";
 const string Metals="Auto Steel Lead BlackBronze Iron Plaster PaintBlack PaintWhite Bronze Copper";
 const string Colours="Auto PaintRed PaintOrange PaintYellow PaintGreen PaintTeal PaintBlue PaintViolet PaintPink BlueGlass YellowGlass GreenGlass RedGlass Bronze Gold";
 const string Floors="Auto Chalk WhiteMarble Andesite Shale Granite Limestone Travertine Larch Oak Birch Suevite";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size of the plan, %","Размер плана, %",100,70,160),Slider("storeys","Storeys (0: as the kind)","Этажей (0 — как у вида)",0,0,8),Slider("high","Height of the storeys, %","Высота этажей, %",100,85,140),
  Menu("top","On the roof","На крыше",Tops),new ShapeParameter{Id="text",Label=Lang.L("Words of the sign (empty: as the kind, -: none)","Надпись на вывеске (пусто — как у вида, «-» — без неё)"),Type=ParameterType.TextInput,Default="",MaxLength=24},Slider("lit","Lit windows, %","Светящихся окон, %",0,0,100),Menu("doors","Doors (full and half size)","Двери (в полный рост и половину)",Doors0),Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Menu("ground","Round the house","Вокруг здания",Grounds),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("wall","Walls","Стены",Some(Stones)),Menu("wall2","Second colour of the walls","Второй цвет стен",Some(Stones)),Menu("trim","Edges and frames","Кромки и рамы",Some(Stones)),Menu("cover","Roof","Крыша",Some(Covers)),Menu("glass","Glass","Стекло",Some(Glasses)),Menu("metal","Metal","Металл",Some(Metals)),Menu("accent","Bright colour, strips of light","Яркий цвет, светящиеся полосы",Some(Colours)),Menu("floor","Floors","Полы",Some(Floors)),Check("mirror","Mirrored","Зеркально",false)};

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
 static void Cap(Pen g,double cx,double cz,int y0,int h,int sides,Func<int,double>size,double thick,byte c,byte rib=0,double ribWide=0.8,Func<double,int,byte>paint=null)
 {
  for(int y=0;y<h;y++)
  {
   double r=size(y),next=y+1<h?size(y+1):0,low=y>0?size(y-1):r,hole=Min(r-thick,Min(next,low)-1);if(r<0.4)r=0.5;int k=(int)Ceiling(r*1.09)+1;
   for(int x=(int)Floor(cx)-k;x<=cx+k;x++)for(int z=(int)Floor(cz)-k;z<=cz+k;z++)
    {
     double dx=x+0.5-cx,dz=z+0.5-cz,d=Off(dx,dz,sides);if(d>r||d<=hole)continue;byte q=c;double a=Abs(dx),b=Abs(dz);
     if(rib>0&&(sides==4?Abs(a-b)<ribWide:sides==8&&Abs(Max(a,b)-(a+b)*0.70710678)<ribWide))q=rib;else if(paint!=null)q=paint(Atan2(dx,-dz),y);g.Set(x,y0+y,z,q);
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
 // ---- round and slanted shapes ----
 static void Ball(Pen g,double cx,double cy,double cz,double rx,double ry,double rz,byte c)=>
  g.Fill(cx-rx,cy-ry,cz-rz,cx+rx,cy+ry,cz+rz,(x,y,z)=>Sq((x-cx)/rx)+Sq((y-cy)/ry)+Sq((z-cz)/rz)<=1?c:0);
 static void Rod(Pen g,double x0,double y0,double z0,double x1,double y1,double z1,double r0,double r1,byte c,bool flat=false)
 {
  if(Max(r0,r1)<0.88){Line(g,(int)Floor(x0),(int)Floor(y0),(int)Floor(z0),(int)Floor(x1),(int)Floor(y1),(int)Floor(z1),c);return;}
  double dx=x1-x0,dy=y1-y0,dz=z1-z0,l=Max(1e-9,dx*dx+dy*dy+dz*dz),r=Max(r0,r1);
  g.Fill(Min(x0,x1)-r,Min(y0,y1)-r,Min(z0,z1)-r,Max(x0,x1)+r,Max(y0,y1)+r,Max(z0,z1)+r,(x,y,z)=>
  {
   double t=((x-x0)*dx+(y-y0)*dy+(z-z0)*dz)/l;
   if(flat&&(t<0||t>1))return 0;
   t=Clamp(t,0,1);
   return Sq(x-x0-dx*t)+Sq(y-y0-dy*t)+Sq(z-z0-dz*t)<=Sq(r0+(r1-r0)*t)?c:0;
  });
 }
 static void Line(Pen g,int x0,int y0,int z0,int x1,int y1,int z1,byte c)
 {
  int dx=Abs(x1-x0),dy=Abs(y1-y0),dz=Abs(z1-z0),n=Max(dx,Max(dy,dz)),px=x0,py=y0,pz=z0;
  g.Set(x0,y0,z0,c);
  for(int i=1;i<=n;i++)
  {
   int x=x0+(int)Round((x1-x0)*i/(double)n),y=y0+(int)Round((y1-y0)*i/(double)n),z=z0+(int)Round((z1-z0)*i/(double)n);
   if(x!=px){px=x;g.Set(px,py,pz,c);}
   if(y!=py){py=y;g.Set(px,py,pz,c);}
   if(z!=pz){pz=z;g.Set(px,py,pz,c);}
  }
 }

 sealed class Haus
 {
  public Haus(Args a,Pen p){this.a=a;g=home=p;Q=p.Q;U=p.U;sh=4-Q;kind=a["kind"];seed=a["seed"];}
  /// <summary>How low the storeys of a kind may get, percent.</summary>
  static readonly int[]Low={80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80,80};
  static readonly string[]Blocks0={// walls | second colour | edges | roof | glass | metal | bright | floor
   "PaintWhite|Suevite|PaintWhite|Andesite|BlueGlass|Steel|PaintTeal|Chalk","Plaster|Basalt|Steel|Andesite|Glass|Steel|PaintRed|Chalk","Limestone|Granite|Chalk|Andesite|Glass|Bronze|Bronze|WhiteMarble","Plaster|DaubTan|PaintWhite|Andesite|Glass|Lead|PaintOrange|Andesite","PaintWhite|Andesite|Steel|Andesite|Glass|Steel|PaintGreen|Suevite","Steel|Steel|Steel|Steel|Glass|Steel|PaintWhite|Limestone","PaintWhite|Basalt|Steel|Shale|Glass|Lead|PaintBlue|Chalk","Basalt|Andesite|PaintWhite|Shale|SmokyGlass|Lead|PaintViolet|Shale",
   "PaintWhite|PaintWhite|PaintWhite|Chalk|Glass|Lead|PaintBlack|Chalk","PaintWhite|Plaster|PaintWhite|Chalk|Glass|Steel|PaintRed|Travertine","PaintWhite|Steel|PaintWhite|Andesite|Glass|PaintWhite|PaintRed|Suevite","Limestone|Limestone|Steel|Steel|Glass|Steel|YellowGlass|Limestone","PaintWhite|Steel|Steel|Chalk|Glass|Steel|PaintPink|Suevite","Andesite|Basalt|Suevite|Suevite|Glass|Lead|PaintRed|Shale","Granite|Chalk|Chalk|Chalk|BrownGlass|Bronze|PaintOrange|Birch","Steel|Andesite|Steel|Steel|Glass|Steel|BlueGlass|Shale",
   "PaintWhite|Basalt|PaintWhite|Andesite|Glass|Lead|PaintTeal|Shale","PaintWhite|Andesite|PaintWhite|Chalk|Glass|Steel|PaintBlue|Granite","PaintWhite|Andesite|PaintWhite|Andesite|Glass|Steel|PaintRed|Andesite","Suevite|Andesite|PaintWhite|Steel|Glass|PaintWhite|PaintBlue|Andesite","PaintWhite|Andesite|Steel|Steel|BlueGlass|Steel|PaintBlue|Andesite","PaintWhite|Larch|Larch|Chalk|Glass|PaintWhite|PaintTeal|Chalk","Steel|Andesite|Steel|Steel|Glass|Steel|PaintYellow|Birch","PaintWhite|Andesite|PaintWhite|Andesite|Glass|Steel|PaintGreen|Birch","PaintWhite|DaubAsh|PaintWhite|Andesite|Glass|Steel|PaintRed|Suevite","Suevite|Andesite|PaintYellow|Suevite|Glass|Steel|PaintYellow|Suevite"};
  void Setup()
  {
   var b=Blocks0[kind].Split('|');string Id(string menu,int i)=>a.Text(menu)=="Auto"?b[i]:a.Text(menu);S=Ma(Id("wall",0));S2=Ma(Id("wall2",1));S3=Ma("Suevite");T=Ma(Id("trim",2));R=Ma(Id("cover",3));R2=Like(R);G=Ma(Id("glass",4));M=Ma(Id("metal",5));glow=Ma(Id("accent",6));P=Ma(Id("floor",7));P2=Ma("Andesite");Fl=P;F=M;L=Ma("Plaster");W=Ma("Larch");W2=Ma("Plaster");C=glow;C2=Ma("Andesite");Wa=Ma("BlueGlass");Lt=Ma("YellowGlass");k4=Ma("Shale");Ma("Dirt");
   kx=a["size"]/100.0;ky=Max(a["high"],Low[kind])/100.0;ontop=a["top"]-1;lit=a["lit"];doorsOpen=a["doors"]==0;inside=a["inside"]==0;roomsK=a["inside"]==2?3:a["inside"];ground=a["ground"];sign=a.Text("text");rim=1;pane=2;rail=6;doorKind=1;head=2;more=Neu;feuer=false;glasig=true;pitchK=100;
  }
  /// <summary>What stands on the roof if the menu leaves it open.</summary>
  int Oben0(int usual)=>ontop<0?usual:ontop;byte k4;
  /// <summary>What stands on the plot.</summary>
  public void Plan()
  {
   Setup();switch(kind){case 0:Rund();break;case 1:Mall();break;case 2:Arkade();break;case 3:Zeile();break;case 4:Super();break;case 5:Kubus();break;case 6:Autohaus();break;case 7:Kino();break;case 8:Sheds();break;case 9:Spirale();break;case 10:Rohre();break;case 11:Pyramide();break;case 12:Stapel();break;case 13:Haengend();break;case 14:Muscheln();break;case 15:Kugel();break;case 16:Hub();break;case 17:Flughafen();break;case 18:Tankstelle();break;case 19:Stadion();break;case 20:Eishalle();break;case 21:Bad();break;case 22:Falten();break;case 23:Ring0();break;case 24:Klinik();break;case 25:Parkhaus();break;}
   Do(6,Rooms);
  }
  public void Go(int at){g=home.At(at,0,0);shift=at;foreach(var m in all)most=Max(most,m.Y1);most+=B(14);DoAll();}
  /// <summary>The storeys as text: the menu may ask for another number of them.</summary>
  string St1(string usual){int n=a["storeys"];if(n==0)return usual;var q=usual.Split(' ');var l=new List<string>();for(int i=0;i<n;i++)l.Add(q[Min(i,q.Length-1)]);return string.Join(" ",l);}
  int Zahl(int usual)=>a["storeys"]>0?a["storeys"]:usual;
  /// <summary>A door in a wall of glass or in a round front: w at its middle, z into the house.</summary>
  void Schiebetor(Pen w,int y,double wide,int tief){int hw=B(wide/2),hd=B(2.5),t=V(2,1,1,1);w.Box(-hw-t,y,-V(1,1,0,0),hw+t,y+hd+t,tief,F);w.Box(-hw,y,-V(2,1,1,0),hw,y+hd,tief+1,doorsOpen&&Q<2?(byte)0:Q>1?k4:G);Way(w,0,y);}
  // ---- shops ----
  void Rund()
  {
   // a drum of glass with shops cut like a cake round an oval court; moving stairs rise from its middle to its ends and back to a bridge
   int cx=X(16),cz=X(16),n=Zahl(3),y0=V(5,3,1,1),hh=Max(B(3.6),(int)Round(B(4.4)*ky)),th=V(4,2,1,1),yt=y0+n*hh;double r=X(16),rg=Min(r*0.64,r-th-Kd-V(3,2,1,1)),hb=Min(r*0.51,rg-B(1.35)),ha=Min(r*0.33,hb*0.72);int far=(int)r+3;most=yt+B(8);bool Hof(double x,double z)=>Sq(x/ha)+Sq(z/hb)<1;bool eng=hb<(hh+V(4,2,1,1)-1)/V(4,2,1,1)*V(6,3,1,1)+B(0.8);bool Steg(double x,double z,int lev)=>!eng&&lev>0&&lev%2==0&&lev<n&&Abs(z)<Max(B(1.2),r*0.075);double bay=2*PI*r/20;
   Do(1,()=>{Drum(g,cx,cz,0,y0,r,0,0,P);for(int i=0;i<n;i++){int y=y0+i*hh,ii=i;Huelle(cx,cz,far,y,y+hh,(x,z)=>Kreis(x,z,r),th,(s,q)=>Glaswand(s+bay/2,q,bay,V(9,5,2,1),i==0?0:V(4,2,1,0),ii,T,F),false);if(Q<3)Huelle(cx,cz,far,y+hh-V(8,4,1,1),y+hh,(x,z)=>Kreis(x,z,r),1,(s,q)=>T,false);for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>r-th)continue;bool loch=Hof(x+0.5,z+0.5)&&!Steg(x+0.5,z+0.5,i+1);if(!loch)g.Box(cx+x,y+hh-Slab,cz+z,cx+x+1,y+hh,cz+z+1,i+1<n?Fl:R);else if(i+1<n&&Q<2)foreach(var(u,v)in new[]{(1,0),(-1,0),(0,1),(0,-1)})if(!Hof(x+u+0.5,z+v+0.5)||Steg(x+u+0.5,z+v+0.5,i+1)){g.Box(cx+x,y+hh-V(8,4,1,1),cz+z,cx+x+1,y+hh,cz+z+1,T);g.Box(cx+x,y+hh,cz+z,cx+x+1,y+hh+V(15,8,4,2),cz+z+1,G);g.Box(cx+x,y+hh+V(15,8,4,2),cz+z,cx+x+1,y+hh+V(16,8,4,2),cz+z+1,M);break;}}}
    Drum(g,cx,cz,yt,yt+B(0.7),r,V(4,2,1,1),0,T);});
   // the court has a cap of glass
   Do(5,()=>{double q=B(2.6);int f=(int)hb+3;for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double e=Sqrt(Sq((x+0.5)/(ha+2))+Sq((z+0.5)/(hb+2)));if(e>=1)continue;int h1=(int)(q*Sqrt(1-e*e)),h2=e>0.97?0:(int)(q*Sqrt(Max(0,1-Sq(Min(1,e+0.03)))));bool rib=Q<3&&(Mod0(x,B(1.4))<V(1,1,1,1)||Mod0(z,B(1.4))<V(1,1,1,1))||e>0.95;g.Box(cx+x,yt+Min(h1,h2),cz+z,cx+x+1,yt+h1+1,cz+z+1,rib?F:G);}});
   // slim posts round the court
   for(int k=0;k<8;k++){double an=(k+0.5)*PI/4;int px=cx+(int)(Sin(an)*(ha+B(0.6))),pz=cz+(int)(Cos(an)*(hb+B(0.6)));Do(5,()=>{if(Q<2)Drum(g,px,pz,y0,yt-Slab,Vd(4,2,1,1),0,0,T);});}
   var ke=Ker(cx+(int)rg+Kd/2-V(2,1,1,1),cz,1,kx<0.85?"T":"sT");double um=2*PI*(r-th)/kx/U,half=um/2;string Z(double v)=>Z1(v);double zg=rg/kx/U,an0=-2.2/zg*0.64;string Ni(string rest)=>Nische(ke,PI/2,rg,an0,r-th,"r5.6(S)",rest);Do(6,()=>{Geschosse(new List<Kern>{ke},L,(i,m)=>i==0?$"z{Z(zg)}(c,x4.4(c,{Ni($"x{Z(half)}(r5.6(S),x{Z(half + 4.4)}(c,x{Z(half + 9)}(T,r5.6(E))))")}))":i==m-1&&m>2?$"z{Z(zg)}(c,{Ni($"x{Z(half * 0.8)}(r5.6(S),x{Z(half * 1.35)}(F,r5.6(S)))")})":$"z{Z(zg)}(c,{Ni($"x{Z(half)}(r5.6(S),x{Z(half + 5)}(T,r5.6(B)))")})",(i,m)=>new[]{new Blatt{ox=cx,oz=cz,r=r-th,an=an0,x0=0,x1=2*PI*(r-th),z0=0,z1=r-th}});});
   Do(4,()=>{foreach(int s in new[]{0,2}){var w=g.At(cx,0,cz+(s==0?-1:1)*(int)r,s);Eingang(w,3);Schiebetor(w,y0,3,V(14,7,3,2));}});int len=(hh+V(4,2,1,1)-1)/V(4,2,1,1)*V(6,3,1,1);for(int i=0;i+1<n;i++){int y=y0+i*hh,ii=i,st=Max(B(1.2),(int)(r*0.075));if(eng){int s=i%2==0?-1:1,fx=cx+s*B(0.9),he=(int)(hb*Sqrt(Max(0.1,1-Sq(B(1.45)/ha)))),h1=(int)hb+2,a0=cz+s*(he-len);Rolltreppe(fx,a0,y,y+hh,i%2==0?0:2,1);Do(5,()=>{int hw=B(0.7);g.Box(fx-hw,y+hh-Slab,s<0?cz-h1:cz+he,fx+hw,y+hh,s<0?cz-he:cz+h1,Fl);if(ii>0){int za=s<0?a0:cz-h1,zb=s<0?cz+h1:a0;g.Box(fx-hw,y-Slab,za,fx+hw,y,zb,Fl);if(Q<2)foreach(int x in new[]{fx-hw,fx+hw-1})for(int z=za;z<zb;z++)if(Hof(x+0.5-cx,z+0.5-cz)){g.Box(x,y,z,x+1,y+V(15,8,4,2),z+1,G);g.Set(x,y+V(15,8,4,2),z,M);}}});}else if(i%2==0){Rolltreppe(cx,cz-(int)hb+len,y,y+hh,0);Rolltreppe(cx,cz+(int)hb-len,y,y+hh,2);}else{Rolltreppe(cx,cz+st+len,y,y+hh,0);Rolltreppe(cx,cz-st-len,y,y+hh,2);if(hb>st+len)Do(5,()=>{int hw=B(1.5);foreach(int f in new[]{-1,1})g.Box(cx-hw,y-Slab,f<0?cz-(int)hb-2:cz+st+len,cx+hw,y,f<0?cz-st-len:cz+(int)hb+2,Fl);});}}
   Do(7,()=>{if(Q>1||roomsK>1)return;if(n<2){}double q=B(1.1);Drum(g,cx+B(2.6),cz,y0,y0+B(0.45),q,3,0,S2);Drum(g,cx+B(2.6),cz,y0,y0+B(0.3),q-3,0,0,Wa);Drum(g,cx+B(2.6),cz,y0,y0+B(0.7),B(0.2),0,0,S2);Ball(g,cx+B(2.6),y0+B(1),cz,B(0.55),B(0.55),B(0.55),Ma("Gold"));});int art=Oben0(1);if(art>0){int q=(int)(r*0.62);if(art==6)Dachgut1(6,cx-q,cz-(int)(r*0.86),cx+q,cz,yt);else Aufsatz(cx-q,cz-(int)(r*0.72),cx-(int)ha-B(1.6),cz+(int)(r*0.72),yt,art);}if(sign!="-"&&art!=6)Tafel1(cx,cz-(int)r,y0+B(3.05),"CITY",6);Vorplatz(0,32,0);
  }
  Func<int,int,bool>raumK;
  /// <summary>Whether a place belongs to a room of a round sheet.</summary>
  bool Drin1(Raum r,int x,int z){double du=x+0.5-blatt.ox,dv=z+0.5-blatt.oz,v=Sqrt(du*du+dv*dv),u=(Atan2(du,-dv)-blatt.an)*blatt.r,um=2*PI*blatt.r;while(u<r.x0)u+=um;while(u>=r.x0+um)u-=um;return u<r.x1&&v>=r.z0&&v<r.z1;}
  /// <summary>A piece of corridor round a stairwell in a ring, a: the rooms before it, b: after it; w: its angle, rk: where its front stands, an, rr: beginning and radius of the sheet.</summary>
  string Nische(Kern k,double w,double rk,double an,double rr,string a,string b){double al=Asin(Min(1,(Min(k.x1-k.x0,k.z1-k.z0)<1?1:(Sin(w)*Sin(w)>0.5?k.z1-k.z0:k.x1-k.x0))/2.0/rk))+0.02,f=rr/kx/U;return $"x{Z1((w - al - an) * f)}({a},x{Z1((w + al - an) * f)}(o,{b}))";}
  /// <summary>A sign with letters before a round front; c: middle, z: the face.</summary>
  void Tafel1(int c,int z,int y,string words,double wide)=>Do(7,()=>{if(sign=="-"||Q>2)return;string t=sign!=""?sign:words;var l=Letters(t);int n=l[0].Length;if(n==0)return;int k=Max(1,Min(B(wide)/n,V(5,3,1,1))),a1=c+n*k/2;g.Box(a1-n*k-2*k,y,z-V(4,2,1,1),a1+2*k,y+9*k,z+V(8,4,2,2),S2==S?k4:S2);for(int r=0;r<7;r++)for(int i=0;i<n;i++)if(l[r][i]=='#')g.Box(a1-(i+1)*k,y+k+(6-r)*k,z-V(4,2,1,1)-1,a1-i*k,y+k+(7-r)*k,z-V(4,2,1,1),glow);});
  void Mall()
  {
   // two big stores with a street of small shops between them, a gable of glass over it, moving stairs and bridges in the openings
   string st=St1("4.8 4.6");int y=Slab;var m=Bx(9,0,35,19,y,st,0,0,"S");var a0=Bx(-1,-1.6,9,20.6,y,st,S2,0,"E");var a1=Bx(35,-1.6,45,20.6,y,st,S2,0,"V");a0.use="ESE";a1.use="VSE";m.eins=true;double z0=6.4,z1=12.6;Flachdach(m,0.7,Oben0(1));Flachdach(a0,1.4,1);Flachdach(a1,1.4,1);Lichtdach(10.4,z0+0.2,33.6,z1-0.2,m.Y1,0,true,0.42);Do(5,()=>{if(Q<2&&roomsK<3)for(int x=X(10.4);x<X(33.6);x+=B(3.2))g.Box(x,m.Y1-B(0.5),X(z0),x+V(3,2,1,1),m.Y1-B(0.2),X(z1),T);});
   Vorhang(m,0,0,0,0.02,0.38);Vorhang(m,0,0,0,0.62,0.98);Vorhang(m,0,1,9,0.4,0.6);Reihe(m,0,13,"- - - - - - -","-");Reihe(m,2,9,"=- - - - - - - - q2.4:0:2.8","b1.8:1:2.2");foreach(var q in new[]{a0,a1}){Vorhang(q,0,0,0,0.15,0.85);Reihe(q,2,3,"q2.4:0:2.8 - q2.4:0:2.8","-");Reihe(q,q==a0?1:3,7,"- j2.6:0:3 - - - j2.6:0:3 -","-");Do(5,()=>{foreach(int s in new[]{0,2}){var w=Of(q,s);int n=q.Long(s);for(int i=0;i<3;i++)if(q.N>1)w.Box(0,q.ys[1]+B(0.5+i*0.7),-V(1,1,0,0),n,q.ys[1]+B(0.5+i*0.7)+V(2,1,1,0),0,M);}});}
   // the way in: a tall frame of the bright colour
   var e=Bx(18.6,-2.6,25.4,0,y,St1("4.8 4.6"),0,0,"-");Do(2,()=>{g.Box(e.x0+e.th,e.ys[0],e.z1-e.th,e.x1-e.th,e.Y1-Slab,m.z0+m.th,0);for(int i=1;i<e.N;i++)g.Box(e.x0+e.th,e.ys[i]-Slab,e.z0,e.x1-e.th,e.ys[i],m.z0+m.th,0);});Vorhang(e,0,0,9,0,1,1.5,false);foreach(int s in new[]{1,3})Vorhang(e,s,0,9,0.1,0.9);Do(4,()=>{Eingang(g.At(X(22),e.low-Slab,e.z0),5);Schiebetor(g.At(X(22),0,e.z0),e.ys[0],3.2,V(6,3,1,1));});Do(5,()=>{int t=V(9,5,2,1),o=V(8,4,1,1);foreach(int x in new[]{e.x0-t,e.x1})g.Box(x,0,e.z0-o,x+t,e.Y1+B(1.9),e.z1+2,glow);g.Box(e.x0-t,e.Y1,e.z0-o,e.x1+t,e.Y1+B(1.9),e.z1+2,glow);});Tafel0(22,e.z0-V(8,4,1,1),e.Y1+V(4,1,0,0),"MALL",6,V(3,2,1,1));
   Treppenhaus(a0,-1,9.5,3,"Ts");Treppenhaus(a1,45,9.5,1,"Ts");Grund(m,$"z{Z1(z0)}(x18.6(r5(S),x25.4(Y,r5(S))),z{Z1(z1)}(c,x26(r5(S),x31(T,Q))))",$"z{Z1(z0)}(r5(S),z{Z1(z1)}(c,x22(F,x27(K,r4(S)))))");Pforte(m,a0,9.5);Pforte(m,a1,9.5);if(m.N>1){bool eng=X(8.6)<(m.ys[1]-m.ys[0])*V(6,3,1,1)/V(4,2,1,1)+B(0.6);if(eng)Lichthof(m,14,z0+1.7,30,z1-1.7,1,9,false);else foreach(var(xa,xb)in new[]{(11.6,20.2),(23.8,32.4)})Lichthof(m,xa,z0+1.7,xb,z1-1.7,1,9,false);for(int i=0;i+1<m.N;i++){int ya=m.ys[i],yb=m.ys[i+1],zz=X((z0+z1)/2);int k=(yb-ya+V(4,2,1,1)-1)/V(4,2,1,1),len=k*V(6,3,1,1);if(eng){if(i%2==0)Rolltreppe(X(30)-len,zz,ya,yb,3,1);else Rolltreppe(X(14)+len,zz,ya,yb,1,1);}else if(i%2==0){Rolltreppe(X(20.2)-len,zz,ya,yb,3,1);Rolltreppe(X(23.8)+len,zz,ya,yb,1,1);}else{Rolltreppe(X(11.6)+len,zz-B(0.8),ya,yb,1,1);Rolltreppe(X(32.4)-len,zz+B(0.8),ya,yb,3,1);}}}if(a0.N>1){Tafel0(4,a0.z0,a0.Y1-B(1.6),"MODA",5);Tafel0(40,a1.z0,a1.Y1-B(1.6),"FOOD",5);}Vorplatz(-1,45,-2.6);
  }
  void Arkade()
  {
   // a covered street between two houses: shops below, galleries above, a barrel of glass over all; arched fronts at both ends
   string st=St1("4.6 4 3.8");int y=Slab;var l=Bx(0,0,7.6,34,y,st,0,0,"S");var r=Bx(13.4,0,21,34,y,st,0,0,"S");foreach(var m in new[]{l,r}){Do(3,()=>{foreach(int s in new[]{0,2,m==l?1:3}){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=m.low;yy<m.ys[1]-Slab;yy++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,S2);w.Box(-V(3,2,1,0),m.Y1-V(8,4,1,1),-V(3,2,1,0),n+V(3,2,1,0),m.Y1,1,T);for(int i=1;i<m.N;i++)w.Box(-V(2,1,0,0),m.ys[i]-V(4,2,1,1),-V(2,1,1,0),n+V(2,1,0,0),m.ys[i],1,T);}});Flachdach(m,0.8,Oben0(0));foreach(int s in new[]{0,2})Reihe(m,s,3,"a1.7:0:3.4","a1.4:0.6:2.9","s1.3:0.7:2.4");Reihe(m,m==l?1:3,9,"k2.8:0:3.4","a1.7:0.6:2.9","s1.5:0.7:2.4");}
   double w0=5.8;int xa=l.x1,xb=r.x0,yt=l.Y1,hw=(xb-xa)/2;Do(1,()=>{g.Box(xa,0,0,xb,y,l.z1,P);for(int z=0;z<l.z1;z++)for(int x=xa;x<xb;x++)if(Q<2){int u=Abs(2*x+1-xa-xb)/2,v=Mod0(z,B(2));if(u+Abs(v-B(1))<B(0.9)||u>hw-V(6,3,1,1))g.Set(x,y-1,z,P2);}});
   // walks along the upper shops, carried by brackets; bridges between them
   Do(5,()=>{for(int i=1;i<l.N;i++){int yy=l.ys[i],d=B(1.35);foreach(int f in new[]{-1,1}){int x0=f<0?xa:xb-d;g.Box(x0,yy-Slab,0,x0+d,yy,l.z1,Fl);int xr=f<0?xa+d-1:xb-d;g.Box(xr,yy-V(7,4,1,1),0,xr+1,yy,l.z1,T);if(Q<2){g.Box(xr,yy,0,xr+1,yy+V(15,8,4,2),l.z1,G);g.Box(xr,yy+V(15,8,4,2),0,xr+1,yy+V(16,8,4,2),l.z1,M);for(int z=B(1.8);z<l.z1;z+=B(3.77*kx))g.Box(f<0?xa:xb-d,yy-Slab-V(6,3,0,0),z,f<0?xa+d:xb,yy-Slab,z+V(3,2,1,1),M);}}foreach(double zb in new[]{0.32,0.68}){int za=(int)(l.z1*zb)-B(1),ze=za+B(2);g.Box(xa+d-1,yy-Slab,za,xb-d+1,yy,ze,Fl);if(Q<2){g.Box(xa+d-1,yy,za+1,xb-d+1,yy+B(1),ze-1,0);foreach(int z in new[]{za,ze-1}){g.Box(xa+d,yy,z,xb-d,yy+V(15,8,4,2),z+1,G);g.Box(xa+d,yy+V(15,8,4,2),z,xb-d,yy+V(16,8,4,2),z+1,M);}}}}});
   foreach(var m in new[]{l,r}){int s=m==l?3:1;Reihe(m,s,9,"k2.9:0:3.2","g2.2:0:2.7","g2.2:0:2.6");Do(5,()=>{if(Q>1)return;var w=Of(m,s);int n=m.Long(s),k=9;for(int i=0;i<m.N;i++)for(int j=0;j<k;j++){int c=(Edge(n,k,j)+Edge(n,k,j+1))/2,d0=B(0.55);w.Box(c-d0,m.ys[i],0,c+d0,m.ys[i]+B(2.2),m.th,0);Way(w,c,m.ys[i]);}});Treppenhaus(m,m==l?0:21,17,m==l?3:1,"T");string pl=m==l?"z{0}(q3.77(S),z{1}(x{2}(Q,c),q3.77(S)))":"z{0}(q3.77(S),z{1}(x{2}(c,Q),q3.77(S)))";string t0=string.Format(pl,"15.1","18.9",m==l?"0.1":"20.9");Grund(m,t0,t0.Replace("S","B"),t0.Replace("S","E"));}
   // the barrel of glass and the two fronts
   Do(2,()=>{int yy=yt-B(0.2),rib=B(1.9),t=V(3,2,1,1);double rr=hw;for(int x=xa;x<xb;x++){double u=x+0.5-(xa+xb)/2.0;int h1=(int)Sqrt(Max(0,rr*rr-u*u)),h0=(int)Sqrt(Max(0,Sq(rr-V(2,1,1,1))-u*u));if(Abs(u)>rr-V(2,1,1,1))h0=0;int e=(int)((Atan2(u,h1)+PI)*rr);for(int z=0;z<l.z1;z++){bool r0=z%rib<t||z>=l.z1-t,r1=Q<3&&e%B(1.2)<V(1,1,1,1);g.Box(x,yy+h0,z,x+1,yy+h1+1+(r0&&Q<2?1:0),z+1,r0||r1?F:G);}}});most=Max(most,yt+hw+B(3));
   Do(5,()=>{foreach(int s in new[]{0,2}){var w=s==0?g.At((xa+xb)/2,0,0):g.At((xa+xb)/2,0,l.z1,2);int t=V(8,4,1,1),yb=yt-B(0.2),top=yb+hw+B(1.3),ri=hw-B(0.7);for(int x=-hw;x<hw;x++){double u=x+0.5;int o=yb+(int)Sqrt(Max(0,Sq(hw+B(0.9))-u*u));int i0=Abs(u)<ri?yb+(int)Sqrt(Max(0,ri*ri-u*u)):y;w.Box(x,i0,0,x+1,o,t,S);if(Abs(u)<ri){w.Box(x,y+B(3.4),V(3,2,0,0),x+1,i0,V(4,3,1,1),Mod0(x,B(1.1))<V(2,1,1,1)||false?F:G);if(Q<3)for(int yy=y+B(3.4);yy<i0;yy+=B(1.6))w.Set(x,yy,V(3,2,0,0),F);if(Q<2)w.Box(x,i0,-V(2,1,0,0),x+1,i0+V(5,3,1,1),1,T);w.Box(x,y+B(3),0,x+1,y+B(3.4),t,T);}}foreach(int f in new[]{-1,1})w.Box(f<0?-hw-V(5,3,1,1):hw-B(0.7),0,-V(3,2,1,1),f<0?-hw+B(0.7):hw+V(5,3,1,1),yt+B(0.9),t,T);Way(w,0,y);}});if(sign!="-")Tafel1((xa+xb)/2,0,y+B(3.05),Lang.L("ARCADE","ПАССАЖ"),4.4);Vorplatz(0,21,0);
  }
  void Zeile()
  {
   string st=St1("4.4");int y=Slab;var m=Bx(0,0,32,10.4,y,st,0,0,"S");Do(3,()=>{for(int s=1;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=m.low;yy<m.low+B(1.1);yy++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,S2);}});Flachdach(m,0.9,Oben0(1));Reihe(m,0,5,"k5.4:0:3.3","s4.6:0.6:2.7");Reihe(m,2,10,"- d1.1:0:2.1 -","s1.4:0.9:2.4");Reihe(m,1,3,"s2:0.7:2.7 -");Reihe(m,3,3,"s2:0.7:2.7 -");string pl="z7(r6.4!(S),r6.4!(Q))";Grund(m,pl);
   // glass doors in every shop window, a canopy on posts, a sign band with a name for every shop
   string[]na={"ROSE","BOOK","CAFE","TECH","MODA","FOOD","TOYS","LOOK"};Do(5,()=>{var w=Of(m,0);int n=m.Long(0);for(int j=0;j<5;j++){int c=(Edge(n,5,j)+Edge(n,5,j+1))/2+B(1.4),hd=B(0.55);if(Q<2){w.Box(c-hd-2,m.ys[0],0,c+hd+2,m.ys[0]+B(2.4),3,F);w.Box(c-hd,m.ys[0],0,c+hd,m.ys[0]+B(2.3),m.th,doorsOpen?(byte)0:G);}Way(w,c,m.ys[0]);}});double tief=2.6;int yk=m.low+B(3.7);Platte(-0.6,-tief,32.6,0,yk+B(0.35),0.35,T,L);Do(5,()=>{for(int j=0;j<=5;j++){int x=Clamp(X(32)*j/5,V(4,2,1,1),X(32)-V(4,2,1,1)),t=V(3,2,1,1),z=-X(tief)+V(8,4,1,1);g.Box(x-t,0,z-t,x+t,yk,z+t,F);}});
   Do(7,()=>{if(Q>2||sign=="-")return;for(int j=0;j<5;j++){string t=sign!=""?sign:na[(j+seed-1)%na.Length];var rows=Letters(t);int len=rows[0].Length;if(len==0)continue;int k=Max(1,Min(X(5.4)/len,B(1.35)/7)),c=X(32)*(2*j+1)/10,yy=yk+B(0.35),zz=-X(tief)+V(6,3,1,1);byte cc=Ma(Schilder[(j*4+seed)%Schilder.Length]);g.Box(c-len*k/2-k,yy,zz,c+len*k/2+k,yy+V(1,1,1,1),zz+V(4,2,1,1),F);for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')g.Box(c+len*k/2-(i+1)*k,yy+(6-r)*k+1,zz,c+len*k/2-i*k,yy+(7-r)*k+1,zz+V(3,2,1,1),cc);}});Vorplatz(0,32,-tief-0.4);
  }
  void Super()
  {
   string st=St1("5.4");int y=Slab;var m=Bx(0,0,28,23,y,st,0,0,"V");var v=Bx(9,-3,19,0,y,"4.4",0,0,"-");Do(2,()=>g.Box(v.x0+v.th,v.ys[0],v.z1-v.th,v.x1-v.th,v.ys[0]+B(3.2),m.z0+m.th,0));Flachdach(m,1.2,Oben0(1));Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int yy=m.low+B(3.6);yy<m.Y1+B(1.2)-V(2,1,0,0);yy++)for(int x=0;x<n;x++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,glow);}});Vorhang(m,0,0,0,0.03,0.31,1.6,false);Vorhang(m,0,0,0,0.69,0.97,1.6,false);Vorhang(v,0,0,0,0,1,1.4,false);foreach(int s in new[]{1,3})Vorhang(v,s,0,0,0.1,0.9,1.4,false);Do(4,()=>{foreach(double x in new[]{11.4,16.6}){Eingang(g.At(X(x),v.ys[0]-Slab,v.z0),5);Schiebetor(g.At(X(x),0,v.z0),v.ys[0],2.2,V(5,3,1,1));}});
   Reihe(m,1,5,"h2.4:3:4 h2.4:3:4 - d1.2:0:2.2 -");Reihe(m,3,5,"h2.4:3:4");Reihe(m,2,6,"=q2.6:0:3 q2.6:0:3 - - d1.2:0:2.2 -");Grund(m,"z7.4(Y,z17.4(N,x11.6(Q,x16.4(K,x20.4(T,Q)))))","z3.4(c,z17.4(P,x14(Q,x20(T,D))))");Do(5,()=>{double tk=0.9;int z=X(23),hd=B(0.95);if(Q>2)return;g.Box(X(18.2),0,z,X(27.6),Min(m.ys[0],hd),z+B(tk),S2);g.Box(X(18.2),m.ys[0]+B(3.3),z,X(27.6),m.ys[0]+B(3.5),z+B(2.2),T);});Dachfirst(v,0.4);Do(5,()=>{int hw=X(3.2),yy=m.Y1+B(1.2),h=B(2.2);g.Box(X(14)-hw,yy-B(0.6),m.z0+V(2,1,0,0),X(14)+hw,yy+h,m.z0+V(10,5,1,1),glow);});
   // tills behind the entrance
   Do(6,()=>{if(Q>1||roomsK>0)return;for(double x=4;x<24.6;x+=2.7){if(Abs(x-14)<1.2)continue;int px=X(x),z=X(5)-B(0.4);if(!Frei(g,px-B(0.5),px+B(0.5),z,z+B(2.2),m.ys[0],B(1.4)))continue;g.Box(px-B(0.25),m.ys[0],z,px+B(0.25),m.ys[0]+B(0.8),z+B(2.1),W2);g.Box(px-B(0.2),m.ys[0]+B(0.8),z+2,px+B(0.2),m.ys[0]+B(0.83)+1,z+B(1.3),k4);g.Box(px-3,m.ys[0]+B(0.8),z+B(1.5),px+3,m.ys[0]+B(1.25),z+B(1.8),k4);g.Box(px+B(0.32),m.ys[0],z+B(1.9),px+B(0.38),m.ys[0]+B(2.1),z+B(2),M);g.Box(px+B(0.12),m.ys[0]+B(2.1),z+B(1.7),px+B(0.58),m.ys[0]+B(2.5),z+B(2),glow);}});Tafel0(14,m.z0+V(2,1,0,0),m.Y1+B(1.5),"MARKET",5.8);Vorplatz(0,28,-3);
  }
  /// <summary>A thin flat roof that stands out over a part.</summary>
  void Dachfirst(Mass m,double ueber)=>Do(2,()=>{int o=B(ueber),t=V(5,3,1,1);g.Box(m.x0-o,m.Y1,m.z0-o,m.x1+o,m.Y1+t,m.z1,T);});
  /// <summary>Letters of the wall's colour on a bright board over the front.</summary>
  void Tafel0(double at,int z,int y,string words,double wide,int gross=0)=>Do(7,()=>{if(sign=="-"||Q>2)return;string t=sign!=""?sign:words;var l=Letters(t);int n=l[0].Length;if(n==0)return;int k=Max(1,Min(X(wide)/n,gross>0?gross:V(4,2,1,1))),a1=X(at)+n*k/2;for(int r=0;r<7;r++)for(int i=0;i<n;i++)if(l[r][i]=='#')g.Box(a1-(i+1)*k,y+(6-r)*k,z-V(2,1,1,1),a1-i*k,y+(7-r)*k,z,L);});
  void Kubus()
  {
   // nothing but glass: a cube, inside a gallery round a well with a spiral stair about a round lift
   int w=X(11),h=Max(B(8.4),(int)(X(9.6)*ky)),y=V(6,3,1,1),yg=y+Max(B(3.6),h*45/100);Do(1,()=>{g.Box(0,0,0,w,y,w,P);for(int s=0;s<4;s++){var q=Face(g,0,0,w,w,s);int k=Max(2,w/B(1.85));for(int x=0;x<w;x++)for(int yy=y;yy<y+h;yy++){bool f=false;for(int i=0;i<=k;i++)f|=Abs(x-(w-V(2,1,1,1))*i/k)<V(2,1,1,1)&&Q<3||Q==3&&(x==0||x==w-1);int v=(yy-y)%(h/k+1);f|=v<V(1,1,1,1)&&Q<3||yy>=y+h-1;q.Set(x,yy,0,f?F:G);}}for(int x=0;x<w;x++)for(int z=0;z<w;z++)g.Set(x,y+h,z,Q<3&&(x%(w/6)<V(2,1,1,1)||z%(w/6)<V(2,1,1,1))||x==0||z==0||x==w-1||z==w-1?F:G);if(Q<3)for(int i=1;i<6;i++){int c=w*i/6;g.Box(c,y+h-V(8,4,1,1),1,c+V(2,1,1,1),y+h,w-1,F);}});most=Max(most,y+h+B(3));
   int cc=w/2;double r1=B(0.95),r2=r1+B(1.25);Do(5,()=>{if(Q>2)return;int t=V(4,2,1,1),rh=V(16,8,4,2);for(int x=1;x<w-1;x++)for(int z=1;z<w-1;z++){double d=Sqrt(Sq(x+0.5-cc)+Sq(z+0.5-cc));double q0=r2+B(1.1);bool loch=d<q0&&!(d>r1-1&&false);int e=Min(Min(x,w-1-x),Min(z,w-1-z));if(!loch)g.Box(x,yg-t,z,x+1,yg,z+1,Fl);else if(d>=q0-1.1&&Q<2){double an=Atan2(x+0.5-cc,-(z+0.5-cc));if(Abs(an)>0.42){g.Box(x,yg-t,z,x+1,yg+rh-1,z+1,G);g.Set(x,yg+rh-1,z,M);}}}foreach(int x in new[]{w/4,w-w/4})foreach(int z in new[]{w/4,w-w/4})if(Q<2)Drum(g,x,z,y,yg-t,Vd(3,1.6,1,1),0,0,F);});
   // the stair: glass treads round the lift; it ends where the rail is open
   Do(6,()=>{if(Q>1||roomsK>2)return;Drum(g,cc,cc,y,y+h,r1,1.2,0,G);for(int i=0;i<3;i++)Drum(g,cc,cc,y+(h-1)*i/2,y+(h-1)*i/2+2,r1+0.6,2,0,F);foreach(int lv in new[]{y,yg}){Drum(g,cc,cc,lv-2,lv,r1-1.2,0,0,F);for(int x=cc-(int)r1-2;x<cc+r1+2;x++)for(int z=cc-(int)r1-2;z<cc;z++){double d=Sqrt(Sq(x+0.5-cc)+Sq(z+0.5-cc));if(d>r1-2.5&&d<r1+1.4&&Abs(Atan2(x+0.5-cc,cc-z-0.5)+0.25)<0.45)g.Box(x,lv,z,x+1,lv+B(2.2),z+1,0);}}int k=(yg-y+V(4,2,1,1)-1)/V(4,2,1,1);double sweep=2*PI*1.0,a0=-sweep;for(int x=(int)(cc-r2)-1;x<cc+r2+1;x++)for(int z=(int)(cc-r2)-1;z<cc+r2+1;z++){double u=x+0.5-cc,v=z+0.5-cc,d=Sqrt(u*u+v*v);if(d<=r1+0.6||d>r2)continue;double an=Atan2(u,-v);if(an<0)an+=2*PI;double q=an/(2*PI);int i=Min(k-1,(int)(q*k));int top=Min(yg,y+(i+1)*V(4,2,1,1));g.Box(x,Max(y,top-V(5,3,1,1)),z,x+1,top,z+1,d>r2-1.1?M:Fl);if(d>r2-1.1){g.Box(x,top,z,x+1,top+V(14,7,3,2),z+1,G);g.Set(x,top+V(14,7,3,2),z,M);}}{double q0=r2+B(1.1);for(int x=(int)(cc-q0);x<cc+q0;x++)for(int z=(int)(cc-q0);z<cc;z++){double u=x+0.5-cc,v=z+0.5-cc,d=Sqrt(u*u+v*v);if(d>=r2-2&&d<q0&&Atan2(u,-v)<0.3&&Atan2(u,-v)>-0.42){g.Box(x,yg-V(4,2,1,1),z,x+1,yg,z+1,Fl);g.Box(x,yg,z,x+1,yg+B(2.4),z+1,0);}}}foreach(double d in new[]{1.4,2}){ways.Add((cc+B(0.4),(int)(cc-r2-B(d-0.9)),y));ways.Add((cc-B(0.4),(int)(cc-r2-B(d-0.6)),yg));}});
   Do(4,()=>{var q=g.At(cc,0,0);Schiebetor(q,y,2.4,1);Eingang(g.At(cc,y-Slab,0),2);});Do(7,()=>{if(Q>1||roomsK>0)return;foreach(int lv in new[]{y,yg})for(double px=1.9;px<10;px+=2.4)for(double pz=1.9;pz<10;pz+=2.4){int x=X(px),z=X(pz);if(Sqrt(Sq(x-cc)+Sq(z-cc))<r2+B(1.9)||Abs(x-cc)<B(1.4)&&z<cc)continue;if(Frei(g,x-B(1),x+B(1),z-B(0.6),z+B(0.6),lv,B(1.3))&&g.Get(x,lv-1,z)!=0){Stell(g.At(x,0,z,0),0,lv,"tisch",B(3),false,x+z);}}});if(sign!="-")Do(7,()=>{int c=cc,yy=y+h*74/100,rr=B(1.15);if(sign!="")return;for(int x=-rr;x<rr;x++)for(int v=-rr;v<rr;v++){double q=(Abs(x+0.5)+Abs(v+0.5))/rr;if(q<0.42||q>0.62&&q<=1)g.Set(c+x,yy+v,-1,L);}});if(sign!=""&&sign!="-")Tafel1(cc,0,y+B(2.8),sign,5);Vorplatz(0,11,0);
  }
  void Autohaus()
  {
   // a bow of glass over the cars, offices on a gallery behind, the workshop beside it
   string st=St1("6.4");int y=Slab;var m=Bx(0,4,24,14,y,st,0,0,"");var o=Bx(0,14,24,18.4,y,"3.4 3",0,0,"O");var ws=Bx(24,5.4,35,18.4,y,"5",S2,0,"Q");Flachdach(o,0.4,0);Flachdach(ws,0.8,Oben0(1));int h1=m.Y1,bog=X(4);Do(1,()=>{int x0=m.x0,x1=m.x1;for(int x=x0;x<x1;x++){double u=(x+0.5-(x0+x1)/2.0)/((x1-x0)/2.0);int z=m.z0-(int)(bog*Sqrt(Max(0,1-u*u*0.9)));double un=(x+1.5-(x0+x1)/2.0)/((x1-x0)/2.0);int zn=m.z0-(int)(bog*Sqrt(Max(0,1-un*un*0.9))),z2=Max(z,zn)+1;g.Box(x,0,z,x+1,m.ys[0],m.z0+1,P);bool post=Q<3&&x%B(1.9)<V(2,1,1,1);g.Box(x,m.ys[0],z,x+1,h1-Slab,z2,post?F:G);if(Q<3)foreach(int yy in new[]{m.ys[0]+B(2.6),m.ys[0]+B(5)})if(yy<h1-Slab)g.Box(x,yy,z,x+1,yy+V(2,1,1,1),z2,F);}});Do(3,()=>{g.Box(m.x0+m.th,m.ys[0],m.z0,m.x1-m.th,h1-Slab,m.z0+m.th,0);g.Box(m.x0+m.th,m.ys[0],m.z1-m.th,m.x1-m.th,h1-Slab,m.z1,0);g.Box(m.x0+m.th,m.ys[0],m.z1,m.x1-m.th,h1-Slab-B(0.2),m.z1+1,0);});
   Flaeche(-B(1),X(-2),X(24)+B(1),X(14.4),(x,z)=>{double u=(x+0.5-X(12))/(X(12)+B(1));int zf=m.z0-(int)((bog+B(1.2))*Sqrt(Max(0,1-u*u*0.9)));return z<zf?int.MinValue:h1+V(8,4,1,1)+(int)(B(0.9)*(1-Min(1.0,(z-zf)/(double)X(12))));},V(9,5,2,1),T);foreach(int s in new[]{1,3})Vorhang(m,s,0,0,0.05,0.95,1.9,false);Do(4,()=>{int z=m.z0-bog;Schiebetor(g.At(X(12),0,z),m.ys[0],2.6,V(5,3,1,1));Eingang(g.At(X(12),m.ys[0]-Slab,z),3);});
   // offices look into the hall through glass; a stair leads to the gallery
   Do(4,()=>{var w=Of(o,0);int n=o.Long(0);for(int i=0;i<o.N;i++)for(int j=0;j<6;j++){int xa=Edge(n,6,j)+B(0.4),xb=Edge(n,6,j+1)-B(0.4);if(i>0||j<5){w.Box(xa,o.ys[i],0,xb,o.ys[i]+B(2.5),o.th,0);w.Box(xa,o.ys[i],1,xb,o.ys[i]+B(2.5),2,G);if(Q<2)for(int x=xa;x<xb;x+=B(1.4))w.Box(x,o.ys[i],0,x+2,o.ys[i]+B(2.5),2,F);}if(i==0?j!=2:j%3!=1){int c=(xa+xb)/2,hd=B(0.5);w.Box(c-hd,o.ys[i],-1,c+hd,o.ys[i]+B(2.2),o.th,0);Way(w,c,o.ys[i]);}}});Do(5,()=>{if(Q>1||roomsK>2)return;int yy=o.ys[1],d=B(1.5),rh=V(16,8,4,2);g.Box(m.x0+m.th,yy-Slab,o.z0-d,m.x1-m.th,yy,o.z0,Fl);int rise=V(4,2,1,1),run=V(5,3,1,1),k=(yy-m.ys[0]+rise-1)/rise,wd=B(1.2),xs=m.x0+m.th+B(1.2);int len=k*run,z=o.z0-d-wd;for(int i=0;i<k;i++){int top=Min(yy,m.ys[0]+(i+1)*rise);g.Box(xs+i*run,Max(m.ys[0],top-3*rise),z,xs+(i+1)*run,top,z+wd,T);g.Box(xs+i*run,top,z,xs+(i+1)*run,top+V(14,7,3,2),z+1,G);g.Box(xs+i*run,top+V(14,7,3,2),z,xs+(i+1)*run,top+rh,z+1,M);}g.Box(xs+len,yy-Slab,z,xs+len+B(1.3),yy,o.z0-d,Fl);for(int x=m.x0+m.th;x<m.x1-m.th;x++)if(x<xs+len||x>=xs+len+B(1.3)){g.Box(x,yy,o.z0-d,x+1,yy+rh-1,o.z0-d+1,G);g.Set(x,yy+rh-1,o.z0-d,M);}for(int x=xs+len;x<xs+len+B(1.3);x++){g.Box(x,yy,z,x+1,yy+rh-1,z+1,G);g.Set(x,yy+rh-1,z,M);}g.Box(xs+len+B(1.3)-1,yy,z,xs+len+B(1.3),yy+rh,o.z0-d,G);ways.Add((xs+len+B(0.6),o.z0-d+B(0.6),yy));ways.Add((xs-B(0.6),z+wd/2,m.ys[0]));});prunk.Add((o,0,(0,0,0,0)));Grund(o,"x5(K,x10(D,x15(O,x20(O,T))))","x6(O,x12(O,x18(D,O)))");o.eins=false;
   Reihe(ws,0,3,"q3:0:3.6");Reihe(ws,3,4,"h2.4:2.6:3.8");Reihe(ws,2,3,"h2.4:2.6:3.8 d1.1:0:2.1 h2.4:2.6:3.8");Do(6,()=>{foreach(double dx in new[]{1.9,5.5,9.1})if(Q<2&&roomsK<1){int x=X(24+dx),z=X(11);foreach(int f in new[]{-1,1})g.Box(x+f*B(1.35)-3,ws.ys[0],z-3,x+f*B(1.35)+3,ws.ys[0]+B(2.6),z+3,Ma("PaintYellow"));}});if(roomsK<1||Q>1){Auto1(29.5,11,ws.ys[0],0,6,0);Auto1(4.4,6.6,m.ys[0],1,0+seed,0);Auto1(9.2,9.6,m.ys[0],2,1+seed,1);Auto1(18.6,6.6,m.ys[0],3,4+seed,2);Auto1(20,10.6,m.ys[0],3,3+seed,0);Do(6,()=>{if(Q<2)Drum(g,X(13.6),X(5),m.ys[0],m.ys[0]+V(5,3,1,1),B(2.5),0,0,L);});Auto1(13.6,5,m.ys[0]+V(5,3,0,0),0,2+seed,1);}
   Do(5,()=>{int x=X(-2),t=B(0.9),z=X(2);if(Q>2||sign=="-")return;g.Box(x-t,0,z,x+t,B(7),z+V(5,3,1,1),S2);g.Box(x-t,B(5.2),z-1,x+t,B(7),z+V(6,4,2,2),glow);});Tafel1(X(12),m.z0-bog-B(0.4),h1+V(8,4,1,1)+B(0.8),"AUTO",5);Vorplatz(0,35,0);
  }
  void Kino()
  {
   // a foyer of glass in front, behind it three halls whose seats rise to the screens
   string st="5 4.4";int y=Slab;var f=Bx(0,0,30,9.8,y,St1(st),0,0,"Y");var h=Bx(0,9.8,30,27.8,y,Z1(f.N*4.7),0,0,"-");Flachdach(f,0.8,0);Flachdach(h,0.9,Oben0(1));Vorhang(f,0,0,0,0.06,0.94,2);Do(4,()=>{foreach(double x in new[]{11,19}){Eingang(g.At(X(x),f.ys[0]-Slab,f.z0),4);Schiebetor(g.At(X(x),0,f.z0),f.ys[0],2.4,V(5,3,1,1));}});
   // posters of light over the doors, a marquee with rows of lamps
   Do(5,()=>{var w=Of(f,0);int n=f.Long(0),y1=f.ys[1];for(int j=0;j<5;j++){if(j==2&&sign!="-")continue;int c=(Edge(n,5,j)+Edge(n,5,j+1))/2,hw=X(2.2),yy=y1+B(0.6),hh=f.Y1-Slab-yy-B(0.3);if(hh<4)break;w.Box(c-hw,yy,-V(3,2,1,1),c+hw,yy+hh,1,k4);byte c1=Ma(Schilder[(j*2+seed)%9]),c2=Ma(Schilder[(j*5+3+seed)%9]);int b=V(3,2,0,0);for(int x=c-hw+b;x<c+hw-b;x++)for(int v=b;v<hh-b;v++){double u=(x+0.5-c)/hw,q=v/(double)hh;double r=Sqrt(u*u+Sq((q-0.55)*hh/hw));byte cc=q<0.18?(x+v/2)%5<3&&v%4!=0?L:k4:r<0.42?c2:r<0.5?L:Sin(u*5+j)*0.2+0.4>q?c2:c1;w.Set(x,yy+v,-V(4,3,2,2),cc);}}int d=B(2.2),ym=f.ys[0]+B(3.4),t=B(0.7);g.Box(X(7),ym,f.z0-d,X(23),ym+t,f.z0,glow);g.Box(X(7)+1,ym-1,f.z0-d+1,X(23)-1,ym,f.z0,L);if(Q<3)for(int x=X(7);x<X(23);x+=V(6,3,2,2))foreach(int yy in new[]{ym,ym+t-1})g.Set(x,yy,f.z0-d-1,Lt);});
   int nh=3;double wd=30.0/nh;int len=h.z1-h.z0-2*h.th,gz=h.z0+h.th;Do(5,()=>{if(roomsK>2&&Q<2)return;for(int i=1;i<nh;i++)g.Box(X(i*wd)-V(6,3,1,1),h.ys[0],h.z0+h.th,X(i*wd)+V(6,3,1,1),h.Y1-Slab,h.z1-h.th,S2);});for(int i=0;i<nh;i++){int xa=i==0?h.x0+h.th:X(i*wd)+V(6,3,1,1),xb=i==nh-1?h.x1-h.th:X((i+1)*wd)-V(6,3,1,1),ii=i,vor=B(3.4),rueck=B(1.6);int rows=(len-vor-rueck)/B(0.95),rise=V(6,3,1,1);Sitze(xa+B(1.1),gz+rueck,xb,h.z1-h.th-vor,h.ys[0],2,rise,Ma(new[]{"PaintRed","PaintBlue","PaintViolet"}[i]),true);
    // one goes in under the last row and up a stair along the wall to the seats, or on to the first row
    Do(6,()=>{if(Q>1||roomsK>2)return;byte sw=Ma("Plaster");int z1=h.z1-h.th;g.Box(xa+B(0.8),h.ys[0]+B(1.1),z1-2,xb-B(0.8),Min(h.Y1-Slab-B(0.4),h.ys[0]+B(5.6)),z1,sw);foreach(int s in new[]{-1,1})g.Box(s<0?xa:xb-B(0.75),h.ys[0],z1-3,s<0?xa+B(0.75):xb,h.Y1-Slab,z1,glow);int mz=X((ii+0.5)*wd),hw=B(0.75);int xt=xa+B(0.55);g.Box(xt-B(0.5),h.ys[0],f.z1-f.th,xt+B(0.5),h.ys[0]+B(2.3),h.z0+h.th,0);foreach(double d in new[]{-1.3,0,1.2})ways.Add((xt,h.z0+B(d),h.ys[0]));if(Q==0)g.Box(xt-8,h.ys[0]+B(2.35),f.z1-f.th-1,xt+8,h.ys[0]+B(2.6),f.z1-f.th,Lt);});}
   Reihe(h,1,4,"- - - d1.4:0:2.3");Reihe(h,3,4,"- - - d1.4:0:2.3");Reihe(h,2,3,"-");Do(5,()=>{for(int s=1;s<4;s++){var w=Of(h,s);int n=h.Long(s),k=Max(2,n/X(5));for(int i=1;i<k;i++)w.Box(Edge(n,k,i)-V(2,1,0,0),h.low,-V(2,1,1,0),Edge(n,k,i)+V(2,1,1,1),h.Y1,0,S2);}});if(f.N>1){var kt=Treppenhaus(f,30,9.4,0,"Ts");foreach(int q in f.ys)foreach(double d in new[]{-0.8,0,0.8})ways.Add((kt.x0+B(d),(f.z0+f.th+kt.z0)/2,q));}Grund(f,"x4.6(z5.6(T,F),xa-1.4(F,k))","x9(O,xa-1.4(L,k))");Tafel1(X(15),f.z0-B(2.2),f.ys[0]+B(3.4)+B(0.7),Lang.L("CINEMA","КИНО"),7);Vorplatz(0,30,-2.2);
  }
  // ---- museums and halls ----
  void Sheds()
  {
   // a white box: a hall along the front, three naves behind it, each under teeth that catch the light; the name stands on a frame over the roof
   string st=St1("5.4");int y=Slab;var m=Bx(0,0,25,28,y,st,0,0,"M");double zl=6.4;Reihe(m,0,3,"b6.6:0.9:3.2 j2.6:0:3");foreach(int s in new[]{1,3})Reihe(m,s,4,"b4:3:4 - ");Reihe(m,2,3,"- d1.2:0:2.2");Grund(m,$"z{Z1(zl)}(Y,x8.4(z13.6(a,z20.6(m,m)),x16.8(z12(m,z19.4(a,m)),z10.4(x20.6(T,Q),z18.8(m,m)))))","z6(D,x8.4(z15(m,m),x16.8(m,z15(a,m))))");
   int yt=m.Y1,e=V(5,3,1,1);Do(2,()=>{Shell(g,m.x0,m.z0,m.x1,m.z1,yt,yt+B(0.5),e,S);g.Box(m.x0+e,yt,m.z0+e,m.x1-e,yt+1,X(zl),R);});
   // three rows of teeth over each nave: a slope of roof, a face of glass
   Do(3,()=>{int nz=4,h=B(1.9);for(int k=0;k<3;k++){int xa=k==0?m.x0+e:X(k*8.4),xb=k==2?m.x1-e:X((k+1)*8.4);for(int j=0;j<nz;j++){int za=X(zl)+(m.z1-e-X(zl))*j/nz,zb=X(zl)+(m.z1-e-X(zl))*(j+1)/nz,t=V(4,2,1,1);g.Box(xa+V(6,3,1,1),yt-Slab-V(2,1,0,0),za+V(4,2,1,1),xb-V(6,3,1,1),yt+h,zb-V(4,2,1,1),0);for(int z=za;z<zb;z++){int top=yt+V(3,2,1,1)+(int)(h*(1-(z-za+0.5)/(zb-za)));g.Box(xa,top-t,z,xb,top,z+1,S);foreach(int x in new[]{xa,xb-V(5,3,1,1)})g.Box(x,yt-Slab,z,x+V(5,3,1,1),top,z+1,S);}g.Box(xa,yt-Slab,zb-V(5,3,1,1),xb,yt+V(3,2,1,1),zb,S);for(int x=xa;x<xb;x++)g.Box(x,yt+V(3,2,1,1),za,x+1,yt+h,za+1,Q<3&&x%B(1.2)<V(2,1,1,1)?F:G);g.Box(xa,yt+h,za,xb,yt+h+V(3,2,1,1),za+V(4,2,1,1),T);}}});most=Max(most,yt+B(6));
   int art=Oben0(6);if(art!=6&&art>0)Aufsatz(m.x0+e,m.z0+e,m.x1-e,X(zl),yt+1,art);else if(art==6)Do(7,()=>{if(Q>2||sign=="-")return;string t=sign!=""?sign:Lang.L("MUSEUM","МУЗЕЙ");var l=Letters(t);int n=l[0].Length;if(n==0)return;int k=Max(1,Min(X(17)/n,B(2)/7)),a1=X(12.5)+n*k/2,z=m.z0+V(12,6,2,1),y0=yt+B(1.5),b=V(3,2,1,1);for(int x=a1-n*k;x<=a1;x+=Max(4,n*k/4))g.Box(Min(x,a1-b),yt,z+V(3,2,1,1),Min(x,a1-b)+b,y0+9*k,z+V(3,2,1,1)+b,F);foreach(int yy in new[]{y0-k,y0+8*k})g.Box(a1-n*k,yy,z+V(3,2,1,1),a1,yy+b,z+V(3,2,1,1)+b,F);for(int r=0;r<7;r++)for(int i=0;i<n;i++)if(l[r][i]=='#')g.Box(a1-(i+1)*k,y0+(6-r)*k,z,a1-i*k,y0+(7-r)*k,z+V(4,2,1,1),glow);for(int x=a1-n*k;x<a1;x+=B(2))g.Box(x,y0-k,z+V(3,2,1,1),x+b,y0+9*k,z+V(4,2,1,1),F);});Platte(10.4,-2.2,14.6,0,y+B(3.4),0.3,S);Vorplatz(0,25,-1);
  }
  void Spirale()
  {
   // one ramp of five turns that widens to the top; pictures hang on its outer wall, a dome of glass lies over the well; beside it a block with rooms
   int n=Zahl(4),hh=Max(B(3.1),(int)Round(B(3.4)*ky)),y0=V(5,3,1,1),yb=y0+hh,cx=X(13),cz=X(12.4),sl=V(5,3,1,1),wt=V(6,3,1,1);double r0=X(8.6),ri=X(4.6);double Ra(double y)=>r0+(Q<2?Max(0,y-yb)/(double)hh:Max(0,Floor((y-yb)/(double)hh)))*X(0.75)+(y<yb?-X(0.8):0);int H=yb+n*hh;most=H+B(8);int far=(int)Ra(H)+4;
   // the height of the ramp at a place: it climbs one storey in a turn, from the door side round to the right
   double Turn0(double x,double z){double q=(Atan2(x,-z)-0.55)/(2*PI);return q-Floor(q);}Do(1,()=>{Drum(g,cx,cz,0,y0,r0-X(0.8),0,0,P);for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double u=x+0.5,v=z+0.5,d=Sqrt(u*u+v*v),q=Turn0(u,v);for(int k=-1;k<=n;k++){int y=yb+(int)((k+q)*hh);if(k<0){if(q<0.0)continue;y=y0+(int)(q*hh);if(y<=y0+1)continue;}if(y>H)continue;double ra=Ra(y);if(d>ra||d<ri)continue;bool rail=d<ri+V(4,2,1,1),wand=d>ra-wt;int up=k==n-1&&false?0:B(1);g.Box(cx+x,Max(k<0?y0:0,y-sl),cz+z,cx+x+1,y,cz+z+1,wand?S:Fl);if(rail)g.Box(cx+x,y-sl-V(3,2,0,0),cz+z,cx+x+1,y+up,cz+z+1,S);if(wand&&k>=0){int yo=Min(H+B(0.8),y+hh-sl);if(k==n-1)yo=H+B(1);int fen=V(9,5,2,1);g.Box(cx+x,k==0?yb-sl:y-sl-V(4,2,1,1),cz+z,cx+x+1,Max(y,yo-fen),cz+z+1,S);if(Q<3){if(d<ra-wt+V(2,1,1,1))g.Box(cx+x,yo-fen,cz+z,cx+x+1,yo,cz+z+1,Mod0((int)(Atan2(u,-v)*ra),B(1.3))<V(2,1,1,1)?F:G);}else g.Box(cx+x,yo-fen,cz+z,cx+x+1,yo,cz+z+1,Q==3?G:S);}}double rg=r0-X(0.8);if(d>rg-wt&&d<=r0)g.Box(cx+x,yb-sl,cz+z,cx+x+1,yb,cz+z+1,S);if(d<=rg&&d>rg-wt){int yo=(int)(yb+0*q)-sl;g.Box(cx+x,y0,cz+z,cx+x+1,Max(y0,yo),cz+z+1,Q<3&&Mod0((int)(Atan2(u,-v)*rg),B(1.6))<V(3,2,1,1)?F:G);g.Box(cx+x,yo-V(3,2,1,1),cz+z,cx+x+1,yo+sl,cz+z+1,S);}}});
   // a floor under the first turn, the roof with the dome over the well
   Do(2,()=>{double rt=Ra(H);int th=V(6,3,1,1);for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>rt)continue;int yy=H+hh-sl;double rw=Ra(H);if(d>rw-wt)g.Box(cx+x,H+B(0.5),cz+z,cx+x+1,yy+B(0.7),cz+z+1,S);if(d>ri+B(0.4))g.Box(cx+x,yy-th,cz+z,cx+x+1,yy,cz+z+1,R);else{double q=d/(ri+B(0.4));int h1=(int)(B(2.4)*Sqrt(1-q*q)),h2=q>0.96?0:(int)(B(2.4)*Sqrt(Max(0,1-Sq(q+0.04))));double an=Atan2(x+0.5,-z-0.5)*12/(2*PI);bool rib=Abs(an-Round(an))*2*PI*d/12<(Q==0?1.2:0.7)||q>0.93||Q<3&&Abs(q-0.55)<0.03;g.Box(cx+x,yy-th+Min(h1,h2),cz+z,cx+x+1,yy+h1+1,cz+z+1,rib?F:G);}}});
   Do(4,()=>{int zf=cz-(int)(r0-X(0.8));Schiebetor(g.At(cx,0,zf),y0,2.6,V(9,5,2,1));Eingang(g.At(cx,y0-Slab,zf),3);});
   // pictures along the ramp
   Do(7,()=>{if(Q>1||roomsK>0)return;for(int k=0;k<n;k++)for(int j=0;j<12;j++){double q=(j+0.5)/12,an=q*2*PI+0.55;int y=yb+(int)((k+q)*hh);double ra=Ra(y)-wt;int yc=y+B(1.5),hw=V(9,5,1,1);byte c1=Ma(Schilder[(k*5+j*2+seed)%9]),c2=Ma(Schilder[(k*3+j*4+1)%9]);for(int s=-hw;s<hw;s++)for(int v=-hw;v<hw;v++){double a0=an+(s+0.5)/ra;int px=(int)Floor(cx+Sin(a0)*(ra-0.6)),pz=(int)Floor(cz-Cos(a0)*(ra-0.6));bool rand=Abs(s+0.5)>hw-1.1||Abs(v+0.5)>hw-1.1;g.Set(px,yc+v,pz,rand?k4:Sq(s+2)+Sq(v-1)<hw*hw*0.3?c2:v<-hw/3?L:c1);}}Inselp(cx,y0,cz);});
   // the block of rooms beside it with stairs and lifts
   string bs=string.Join(" ",new string[]{"4","3.6","3.6"});var b0=Bx(22.4,4,33,21,0,bs,0,0,"O");Flachdach(b0,0.5,Oben0(1));Reihe(b0,0,3,"b2.8:0.9:2.4","b2.8:0.9:2.4");Reihe(b0,3,5,"b2.6:0.9:2.4");Reihe(b0,2,3,"b2.8:0.9:2.4 d1.2:0:2.2 b2.8:0.9:2.4","b2.8:0.9:2.4");Treppenhaus(b0,33,12.5,1,"Ts");Grund(b0,"xa-0.1(M,z9(F,z16(k,z18.6(T,K))))","xa-0.1(M,z9(O,z16(k,O)))","xa-0.1(M,z9(D,z16(k,Q)))");Do(6,()=>{if(Q>1||roomsK>2)return;int zz=cz,hw=B(0.9);double rg=r0-X(0.8);int x0=cx+(int)rg-V(9,5,1,1),x1=b0.x0+b0.th+1,yy=Max(y0,b0.ys[0])+(int)(0.08*hh);g.Box(x0+V(8,4,1,1),0,zz-hw-4,x1-b0.th,yy,zz+hw+4,P);g.Box(x0,yy,zz-hw-4,x1-1,yy+B(2.5),zz+hw+4,S);g.Box(x0-2,yy,zz-hw,x1+1,yy+B(2.3),zz+hw,0);g.Box(x0-2,yy-1,zz-hw,x1+1,yy,zz+hw,P);foreach(int px in new[]{x0-B(0.8),(x0+x1)/2,x1+B(0.8)})ways.Add((px,zz,yy));});Tafel2(cx,cz,an=>Ra(yb+Turn0(Sin(an),-Cos(an))*hh),yb+B(2.4),Lang.L("MUSEUM","МУЗЕЙ"));Vorplatz(4,22,3);
  }
  /// <summary>A desk in the middle of a round hall.</summary>
  void Inselp(int cx,int y,int cz){if(Q>1)return;Drum(g,cx,cz,y,y+B(1),B(1.3),V(7,4,1,1),0,W2);Drum(g,cx,cz,y+B(1),y+B(1.1),B(1.38),V(9,5,1,1),0,glow);g.Box(cx-B(0.4),y,cz+B(0.6),cx+B(0.4),y+B(1.2),cz+B(1.6),0);}
  /// <summary>Letters along a round wall over the door; ra: its face at an angle, y: their head.</summary>
  void Tafel2(int cx,int cz,Func<double,double>ra,int y,string words)=>Do(7,()=>{if(sign=="-"||Q>2)return;string t=sign!=""?sign:words;var l=Letters(t);int n=l[0].Length,k=V(4,2,1,1);if(n==0)return;for(int j=0;j<7*k;j++)for(int i=0;i<n*k;i++)if(l[6-j/k][n-1-i/k]=='#'){double r=ra(0),an=(i+0.5-n*k/2.0)/r;r=ra(an);g.Set((int)Floor(cx+Sin(an)*(r+0.4)),y+j-7*k,(int)Floor(cz-Cos(an)*(r+0.4)),k4);}});
  void Rohre()
  {
   // floors without posts; all that is usually hidden hangs outside: the frame, the moving stairs in a tube in front, bright pipes behind
   string st=St1("4.8 4.4 4.4 4.4");int y=Slab;var m=Bx(0,0,34,14,y,st,0,0,"M");for(int s=0;s<4;s++)Vorhang(m,s,0,9,0.01,0.99,2.1);Do(4,()=>{Eingang(g.At(X(17),m.ys[0]-Slab,m.z0),5);Schiebetor(g.At(X(17),0,m.z0),m.ys[0],3,V(5,3,1,1));});Flachdach(m,0.3,Oben0(1));var ke=Treppenhaus(m,17,14,0,"sTs");Grund(m,"ze(x10.5(F,Y),xa(x5(K,x9(Q,I)),xb(k,x29.4(B,T))))","ze(M,xa(M,xb(k,x30(M,T))))","ze(R,xa(M,xb(k,x30(D,T))))","ze(F,xa(M,xb(k,x30(K,T))))");
   // the frame of tubes: posts, beams at every floor, crosses of thin rods
   Do(5,()=>{int d=B(1.7),nb=8;byte c=T;double t=Vd(2.6,1.3,0.8,0.7);foreach(int s in new[]{0,2}){int z=s==0?m.z0-d:m.z1+d,zi=s==0?m.z0:m.z1;for(int i=0;i<=nb;i++){int x=m.x0+Edge(m.x1-m.x0,nb,i);x=Clamp(x,V(3,2,1,1),m.x1-V(3,2,1,1));Drum(g,x,z,0,m.Y1+B(0.6),t+(Q<2?0.6:0),0,0,c);for(int k=1;k<=m.N;k++){int yy=k==m.N?m.Y1:m.ys[k];g.Box(x-1,yy-V(5,3,1,1),Min(z,zi),x+V(1,1,0,0),yy-V(1,1,0,0),Max(z,zi),c);if(i<nb){int x2=m.x0+Edge(m.x1-m.x0,nb,i+1);g.Box(x,yy-V(4,2,1,1),z-V(1,1,0,0),x2,yy-V(1,1,0,0),z+V(1,1,1,1),c);if(Q<2&&(i+k)%2==0){int ya=k==1?0:m.ys[k-1];Rod(g,x,ya,z,x2,yy-3,z,0.55,0.55,c);Rod(g,x2,ya,z,x,yy-3,z,0.55,0.55,c);}}}}}});
   // the tube with the moving stairs climbs from the left to the right, a landing at every floor
   Do(6,()=>{int z1=m.z0-B(1.9),wd=B(1.9),z0=z1-wd;int xs=m.x0+B(2.2),rise=V(4,2,1,1),run=V(6,3,1,1);int x=xs;for(int i=0;i+1<m.N;i++){int ya=m.ys[i],yb=m.ys[i+1],k=(yb-ya+rise-1)/rise,land=i+2==m.N?B(2.4):Max(B(1.6),(m.x1-B(2)-xs-B(1.6))/Max(1,m.N-1)-k*run);if(x+k*run+B(1.4)>m.x1)break;if(Q<2&&roomsK<3)Doppel(x,z0,ya,yb,k,rise,run,wd);for(int u=0;u<k*run+land;u++){int yy=u<k*run?ya+(int)((u+1)*(double)(yb-ya)/(k*run)):yb;int h=B(2.6),t=V(4,2,1,1);bool ring=Q<3&&(x+u)%B(1.3)<V(2,1,1,1);g.Box(x+u,yy-t,z0,x+u+1,yy-(u<k*run&&Q<2?V(2,1,1,1):0),z1,glow);g.Box(x+u,yy-V(3,2,0,0),z0,x+u+1,yy+h+1,z0+1,ring?T:G);g.Box(x+u,yy-V(3,2,0,0),z1-1,x+u+1,yy+h+1,z1,ring?T:G);g.Box(x+u,yy+h,z0+1,x+u+1,yy+h+V(2,1,1,1),z1-1,ring?T:G);}x+=k*run;int c0=x+Min(land,B(2))/2,hw=B(0.75);g.Box(c0-hw-1,yb-V(4,2,1,1),z1-1,c0+hw+1,yb,m.z0+m.th,T);if(Q<2){g.Box(c0-hw,yb,z1-1,c0+hw,yb+B(2.4),z1,0);g.Box(c0-hw,yb,m.z0-1,c0+hw,yb+B(2.3),m.z0+m.th,0);foreach(int xx in new[]{c0-hw-1,c0+hw}){g.Box(xx,yb,z1-1,xx+1,yb+B(1),m.z0,G);}foreach(int zz in new[]{(z0+z1)/2,z1+B(0.6),m.z0+m.th+B(0.6)})ways.Add((c0,zz,yb));}x+=land;}if(Q<2){int hw=B(0.8);g.Box(xs-1,m.ys[0]-Slab,z0,xs+1,m.ys[0],z1,P);g.Box(xs-B(1.4),0,z0,xs,m.ys[0],z1,P);}});
   // pipes: blue for air, green for water, yellow for power, red for lifts
   Do(7,()=>{byte[]cs={Ma("PaintBlue"),Ma("PaintGreen"),Ma("PaintYellow"),Ma("PaintBlue"),Ma("PaintRed"),Ma("PaintBlue"),Ma("PaintTeal"),Ma("PaintYellow")};int z=m.z1+B(2.6);for(int i=0;i<8;i++){int x=X(2+i*4.3+0.5*(i%2));double r=new[]{0.62,0.36,0.3,0.7,0.8,0.5,0.4,0.3}[i]*U;r=Max(r,0.9);int top=m.Y1+B(1+i%3);Drum(g,x,z,0,top,r,0,0,cs[i]);if(Q<3)for(int yy=B(1.4);yy<top;yy+=B(2.2))Drum(g,x,z,yy,yy+V(2,1,1,1),r+V(1,1,0,0),0,0,cs[i]);for(int k=1;k<=m.N;k++){int yy=(k==m.N?m.Y1:m.ys[k])-B(0.7);if((i+k)%2==0)g.Box(x-Max(1,(int)(r*0.6)),yy-Max(1,(int)(r*0.6)),m.z1,x+Max(1,(int)(r*0.6)),yy+Max(1,(int)(r*0.6)),z,cs[i]);}if(i%3==0){Rod(g,x,top,z,x,top+B(0.9),z,r,r,cs[i]);Rod(g,x,top+B(0.9),z,x,top+B(1.2),z+B(1.1),r,r*1.3,cs[i]);}}});Vorplatz(0,34,-4.2);
  }
  /// <summary>The moving stairs in a tube along the front, one up and one down.</summary>
  void Doppel(int x,int z0,int ya,int yb,int k,int rise,int run,int wd){byte st=Ma("Steel"),sw=Ma("PaintBlack");int half=wd/2;for(int i=0;i<k;i++){int top=Min(yb,ya+(i+1)*rise);g.Box(x+i*run,top-V(5,3,1,1),z0+1,x+(i+1)*run,top,z0+wd-1,st);g.Box(x+i*run,top,z0+half-1,x+(i+1)*run,top+V(12,6,3,2),z0+half,G);g.Box(x+i*run,top+V(12,6,3,2),z0+half-1,x+(i+1)*run,top+V(14,7,4,3),z0+half+1,sw);}ways.Add((x-B(0.6),z0+wd/4+1,ya));ways.Add((x-B(0.6),z0+wd*3/4,ya));}
  void Pyramide()
  {
   // a pyramid of glass on a net of steel; inside a stair winds up round a lift to a deck under the point
   int w=X(20),H=(int)(w*0.62*Min(1.3,ky)),y=V(6,3,1,1),c=w/2;most=H+B(4);Do(1,()=>{g.Box(0,0,0,w,y,w,P);});
   Do(2,()=>{for(int yy=0;yy<H;yy++){double e=yy*(w/2.0)/H,e2=(yy+1)*(w/2.0)/H;int a0=(int)e,a1=w-(int)e,t=Max(1,(int)Ceiling(e2-(int)e));if(a1-a0<2)break;for(int s=0;s<4;s++){var q=Face(g,a0,a0,a1,a1,s);int n=a1-a0;for(int x=0;x<n;x++){double u=x+e-w/2.0+0.5,v=yy*(w/2.0)/H;double step=Q<2?1.35*U:6;bool rib=Q==3?x==0||x==n-1:Q==2?x==0||x==n-1||yy%6==0||Abs(Wrap(u/7))*7<0.5:x<V(2,1,1,1)||x>=n-V(2,1,1,1)||Abs(Wrap((u+v)/step))*step<Vd(0.7,0.5,0.5,0.5)||Abs(Wrap((u-v)/step))*step<Vd(0.7,0.5,0.5,0.5);q.Box(x,y+yy,0,x+1,y+yy+1,t,rib?F:G);}}}g.Box(c-1,y+H-2,c-1,c+1,y+H+V(3,2,1,1),c+1,F);});
   // the way in: a low box of glass that cuts the slope
   Do(4,()=>{int hw=B(1.7),hd=B(3),dp=(int)(hd*(w/2.0)/H)+V(4,2,1,1);if(Q<3){g.Box(c-hw,y,0,c+hw,y+hd,dp,0);g.Box(c-hw-V(3,2,1,1),y,-1,c-hw,y+hd+V(3,2,1,1),dp,F);g.Box(c+hw,y,-1,c+hw+V(3,2,1,1),y+hd+V(3,2,1,1),dp,F);g.Box(c-hw,y+hd,-1,c+hw,y+hd+V(3,2,1,1),dp,F);g.Box(c-hw,y,V(4,2,1,1),c+hw,y+hd,V(5,3,2,2),G);Schiebetor(g.At(c,0,V(4,2,1,1)),y,2,1);Eingang(g.At(c,y-Slab,0),4);}});
   int yd=y+(int)(H*0.42),lift=Max(4,B(0.95));double r2=lift+B(1.3),rd=Min(w/2.0*(1-0.42)-B(2.6),r2+B(2.6));if(rd>r2+B(0.9)){Do(5,()=>{if(Q>2)return;for(int x=(int)(c-rd)-1;x<c+rd+1;x++)for(int z=(int)(c-rd)-1;z<c+rd+1;z++){double u=x+0.5-c,v=z+0.5-c,d=Sqrt(u*u+v*v);if(d>rd||d<r2)continue;g.Box(x,yd-V(4,2,1,1),z,x+1,yd,z+1,Fl);if(d>rd-1.1||d<r2+1.1&&Abs(Atan2(u,-v))>0.5){g.Box(x,yd,z,x+1,yd+V(15,8,4,2),z+1,G);g.Set(x,yd+V(15,8,4,2),z,M);}}for(int i=0;i<4;i++){double an=PI/4+i*PI/2;Drum(g,c+Sin(an)*(rd-B(0.5)),c+Cos(an)*(rd-B(0.5)),y,yd-V(4,2,1,1),Vd(3,1.6,0.8,0.8),0,0,F);}});Do(6,()=>{if(Q>1||roomsK>2)return;Drum(g,c,c,y,yd+B(2.6),lift,1.2,0,G);Drum(g,c,c,yd+B(2.6),yd+B(2.75),lift+1,0,0,F);int k=(yd-y+V(4,2,1,1)-1)/V(4,2,1,1);double turns=Max(1,Round(k*B(0.42)/(2*PI*(lift+B(0.7)))));for(int x=(int)(c-r2)-1;x<c+r2+1;x++)for(int z=(int)(c-r2)-1;z<c+r2+1;z++){double u=x+0.5-c,v=z+0.5-c,d=Sqrt(u*u+v*v);if(d<=lift||d>r2)continue;double q=Atan2(u,-v)/(2*PI);if(q<0)q+=1;for(int t=0;t<turns;t++){int i=(int)((q+t)/turns*k),top=Min(yd,y+(i+1)*V(4,2,1,1));g.Box(x,Max(y,top-V(6,3,1,1)),z,x+1,top,z+1,d>r2-1.1?M:Fl);if(d>r2-1.1){g.Box(x,top,z,x+1,top+V(14,7,3,2),z+1,G);g.Set(x,top+V(14,7,3,2),z,M);}}}ways.Add((c+B(0.5),(int)(c-r2-B(0.5)),y));ways.Add((c,(int)(c-r2-B(0.6)),yd));for(int x=c-B(0.9);x<c+B(0.2);x++)for(int z=(int)(c-r2)-2;z<c-lift;z++){double d=Sqrt(Sq(x+0.5-c)+Sq(z+0.5-c));if(d>lift+0.5&&d<r2+2.2&&x<c){g.Box(x,yd,z,x+1,yd+B(2.2),z+1,0);if(g.Get(x,yd-1,z)==0&&d>r2-1)g.Set(x,yd-1,z,Fl);}}});}
   Do(7,()=>{if(Q>1||roomsK>0)return;Stell(g.At(c,0,w-B(3.4),2).At(0,0,0),0,y,"info",B(3),false,1);foreach(int f in new[]{-1,1}){Stell(g.At(c+f*w*28/100,0,w/2,f<0?3:1),0,y,"stuhl2",B(3),false,1);Stell(g.At(c+f*w*24/100,0,w*74/100,2),0,y,"plastik"+(f<0?1:3),B(3),false,1);Stell(g.At(c+f*w*22/100,0,w*26/100,0),0,y,"schau",B(3),false,1);}});Vorplatz(0,20,-0.7);
  }
  static double Wrap(double v)=>v-Round(v);
  void Stapel()
  {
   // white boxes, shifted against each other; light falls in where one stands back; a mesh of metal covers them
   var ma=new[]{(0.0,0.0,15.0,16.0,"5.2"),(1.4,0.8,14.0,15.0,"4.4"),(-1.2,-1.0,13.2,15.4,"5"),(0.6,0.6,15.8,16.6,"4.4 4.2"),(-0.6,1.4,12.6,16.0,"4.6"),(1.2,0.2,13.4,14.6,"4.2")};int n=Clamp(Zahl(6),1,6),y=Slab;Mass vor=null;var l=new List<Mass>();for(int i=0;i<n;i++){var(x0,z0,x1,z1,st)=ma[i];var m=Bx(x0,z0,x1,z1,vor==null?y:vor.Y1,st,0,0,"-");l.Add(m);int ii=i;if(i>0)Do(4,()=>{if(Q<3)Netzhaut(m);});vor=m;Do(2,()=>{var e=l[ii];g.Box(e.x0+V(3,2,1,1),e.Y1,e.z0+V(3,2,1,1),e.x1-V(3,2,1,1),e.Y1+1,e.z1-V(3,2,1,1),R);if(ii+1<l.Count){var u=l[ii+1];g.Box(u.x0+u.th,e.Y1,u.z0+u.th,u.x1-u.th,e.Y1+1,u.z1-u.th,0);}});}
   Vorhang(l[0],0,0,0,0.03,0.97,1.8,false);Vorhang(l[0],1,0,0,0.02,0.5,1.8,false);Do(4,()=>{Eingang(g.At(X(5),l[0].ys[0]-Slab,l[0].z0),4);Schiebetor(g.At(X(5),0,l[0].z0),l[0].ys[0],2.4,V(5,3,1,1));});Reihe(l[0],2,3,"- q2.6:0:3");for(int i=1;i<n;i++){var m=l[i];Reihe(m,i%2==0?0:3,1,i%3==0?"b9:0.8:2.8":"-","b9:0.8:2.6");Reihe(m,1,1,i%2==1?"s4.4:0.4:3":"-");}
   var ke=Ker(X(7.6),Min(X(11.5),X(14.6)-Wall0-Kd/2-2),0,kx<0.85?"Ts":"sTs");Do(6,()=>{foreach(var m in l)if(Q<2&&roomsK<3&&m!=l[0]){int ya=m.low;g.Box(ke.x0-1,ya-Slab-2,ke.z0-1,ke.x1+1,ya,ke.z1+1,Fl);}Geschosse(new List<Kern>{ke},L,(i,k)=>i==0?"ze(Y,xa(B,xb(k,F)))":i==k-1?"ze(L,xa(M,xb(k,T)))":i==2?"ze(A,xa(M,xb(k,A)))":"ze(M,xa(M,xb(k,M)))");});Aufsatz(l[n-1].x0+B(0.5),l[n-1].z0+B(0.5),l[n-1].x1-B(0.5),l[n-1].z1-B(0.5),l[n-1].Y1+1,Oben0(1));most=Max(most,l[n-1].Y1+B(6));Do(7,()=>{});Tafel1(X(7.5),l[0].z0,l[0].ys[0]+B(3.05),"NEW ART",9);Vorplatz(0,15,-1);
  }
  /// <summary>A mesh of metal over the walls of a box.</summary>
  void Netzhaut(Mass m){for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),p=V(6,4,4,3);for(int x=0;x<n;x++)for(int yy=m.low;yy<m.Y1;yy++){int u=Mod0(x+yy,p),v=Mod0(x-yy,p);if((u==0||v==0)&&w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,S2);}}}
  static int Mod0(int a,int b)=>(a%b+b)%b;
  void Haengend()
  {
   // two red frames carry a long box of glass high over the square; stairs and a lift of glass lead up to it
   int y0=V(4,2,1,1);double hub=5.6;var m=Bx(0,0,34,13,B(hub),St1("4.4 4.4"),0,0,"-");Do(1,()=>{if(ground>0)g.Box(-B(1),0,m.z0-B(1),m.x1+B(1),y0,m.z1+B(1),P);g.Box(m.x0,m.low-V(9,5,2,1),m.z0,m.x1,m.low,m.z1,S);});for(int s=0;s<4;s++)Vorhang(m,s,0,9,0.005,0.995,1.9,true);Do(5,()=>{int d=B(1),t=B(1.15),z0=m.z0-B(1),z1=m.z1+B(1),top=m.Y1+B(0.5);foreach(int z in new[]{m.z0-B(0.35),m.z1-B(0.65)}){foreach(int x in new[]{m.x0+B(1),m.x1-B(1)-t}){g.Box(x,0,z,x+t,top+t,z+d,glow);}g.Box(m.x0+B(1),top,z,m.x1-B(1),top+t,z+d,glow);}});Do(2,()=>{int e=V(4,2,1,1);g.Box(m.x0,m.Y1,m.z0,m.x1,m.Y1+B(0.35),m.z1,S);g.Box(m.x0+e,m.Y1+B(0.35)-1,m.z0+e,m.x1-e,m.Y1+B(0.35),m.z1-e,R);});most=Max(most,m.Y1+B(6));
   var ke=Ker(X(17),X(6.5),0,kx<0.85?"Ts":"sTs");Do(6,()=>{if(Q>1||roomsK>2)return;Geschosse(new List<Kern>{ke},S,(i,k)=>i==0?null:i==k-1?"ze-2(M,zf2(xa(M,xb(M,M)),x8(D,x12(T,x26(M,F)))))":"ze(M,zf(xa(M,xb(k,M)),M))");});Do(1,()=>g.Box(ke.x0,0,ke.z0,ke.x1,y0,ke.z1,P));Do(5,()=>{if(Q<2&&roomsK<3)return;g.Box(ke.x0,y0,ke.z0,ke.x1,m.low,ke.z1,Q>1?G:S);});int art=Oben0(0);if(art>0)Aufsatz(m.x0+B(1),m.z0+B(1),m.x1-B(1),m.z1-B(1),m.Y1+B(0.35),art);Tafel1(X(17),ke.z0,y0+B(2.75),Lang.L("ART","АРТ"),3);Vorplatz(0,34,-1.2);
  }
  void Muscheln()
  {
   // shells like the peels of an orange on a broad base: two halls side by side, their seats look to the stage at the back
   int hp=Max(V(30,15,7,4),X(2.6)),w=X(38),l=X(32);Do(1,()=>{Shell(g,0,0,w,l,0,hp,V(9,5,2,2),S);g.Box(0,hp-V(5,3,1,1),0,w,hp,l,P);int k=Max(2,hp/V(4,3,2,1)),run=V(6,4,2,1);for(int i=0;i<k;i++)g.Box(X(4),0,-(k-1-i)*run-run,X(34),(i+1)*hp/k,-(k-1-i)*run,S);if(Q<3)for(int s=1;s<4;s++){var q=Face(g,0,0,w,l,s);int n=s%2==0?w:l;for(int x=B(1);x<n-B(1);x++)if(x%B(1.6)>=V(4,2,1,1))q.Box(x,hp*45/100,0,x+1,hp*78/100,1,G);}});
   var felder=new List<Func<int,int,double>>();void Schale(double cx,double z0,double z1,double hw,double h){int ax=X(cx),a0=X(z0),a1=X(z1),th=V(5,3,1,1),H=X(h),W0=X(hw);double len=a1-a0;bool rueck=z1<z0;int za=Min(a0,a1),zb=Max(a0,a1);double Hoch0(int x,int z){double t=(z+0.5-a0)/len;if(t<0||t>=1)return-1;double hr=H*Pow(Max(0,1-Pow(t,1.7)),0.62),wr=W0*Pow(Max(0,1-Pow(t,2.1)),0.5)*(0.82+0.18*Sqrt(1-t));double u=Abs(x+0.5-ax)/Max(1,wr);if(u>=1)return-1;return hr*(1-Pow(u,1.55))*(0.9+0.1*(1-u));}felder.Add(Hoch0);
    most=Max(most,hp+H+B(3));Do(2,()=>{for(int x=ax-W0-1;x<=ax+W0+1;x++)for(int z=za;z<zb;z++){double h0=Hoch0(x,z);if(h0<0)continue;double low=h0;foreach(var(u,v)in new[]{(1,0),(-1,0),(0,1),(0,-1)}){double q=Hoch0(x+u,z+v);if(q<0){if(z+v<za||z+v>=zb){if((z+v<za)==(len>0))continue;}low=0;}else low=Min(low,q);}int y1=hp+(int)h0,y2=hp+Max(0,(int)Min(low,h0-th));bool naht=Q<2&&Mod0((int)(Atan2(h0+1,x+0.5-ax)*16),3)==0;g.Box(x,Min(y2,y1-1),z,x+1,y1,z+1,naht?Like(S2):S2);}
     // the open mouth is closed by glass a little way in
     int zg=len>0?a0+Max(1,(int)(len*0.09)):a0-Max(1,(int)(-len*0.09))-1;for(int x=ax-W0;x<ax+W0;x++){double h0=Hoch0(x,zg);if(h0<1)continue;bool post=Mod0(x-ax,B(1.2))<V(2,1,1,1)&&Q<3;g.Box(x,hp,zg,x+1,hp+(int)h0,zg+1,post?F:G);if(Q<2)for(int yy=hp+B(2.4);yy<hp+h0;yy+=B(2.4))g.Set(x,yy,zg,F);}});}
   foreach(var(cx,k,zz)in new[]{(12.4,1.0,1.0),(27.4,0.8,3.4)}){Schale(cx,zz,zz+9*k,7.6*k,8.6*k);Schale(cx,zz+5.6*k,zz+17*k,8.6*k,12.6*k);Schale(cx,zz+12.4*k,zz+25*k,8.4*k,14.4*k);Schale(cx,zz+28.6*k,zz+16*k,7.2*k,9.4*k);int ax=X(cx),hw=X(4.6*k),z0=X(zz+11*k),z1=X(zz+24*k),zq=X(zz+12.4*k)+(X(zz+25*k)-X(zz+12.4*k))*9/100,kk=(int)(k*10);Do(6,()=>{if(Q>1||roomsK>2)return;g.Box(ax-B(1.4),hp,X(zz)+X(9*k)*9/100+3,ax+B(1.4),hp+B(2.7),z0+1,0);byte hz=Ma("Birch");int ho=(int)(X(8*k)),wt=V(5,3,1,1);for(int z=z0;z<z1;z++)for(int x=ax-hw-wt;x<ax+hw+wt;x++){bool wand=x<ax-hw||x>=ax+hw||z<z0+wt||z>=z1-wt;double h1=0;foreach(var q in felder)h1=Max(h1,q(x,z));int top=hp+Min(ho,(int)h1-V(3,2,1,1));for(int yy=hp;yy<top;yy++)if(!wand&&yy<top-V(2,1,1,1))g.Set(x,yy,z,0);else if(g.Get(x,yy,z)==0)g.Set(x,yy,z,hz);}foreach(int f in new[]{-1,1})g.Box(ax+f*(hw+B(1.2))-B(0.6),hp,zq-2,ax+f*(hw+B(1.2))+B(0.6),hp+B(2.3),zq+4,0);g.Box(ax+hw-B(1.7),hp+B(0.55),z1-wt-1,ax+hw-B(0.6),hp+B(2.8),z1+1,0);g.Box(ax-B(0.8),hp,z0-1,ax+B(0.8),hp+B(2.4),z0+V(6,4,1,1),0);foreach(double d in new[]{-1,0.2,1.2})ways.Add((ax,z0+B(d),hp));int zb=z1-B(3.8);g.Box(ax-hw,hp,zb,ax+hw,hp+B(0.55),z1-V(5,3,1,1),hz);g.Box(ax-B(0.6),hp,zb-B(0.35),ax+B(0.6),hp+B(0.28),zb,hz);if(roomsK<1){byte pf=Ma("Steel");g.Box(ax-9*V(5,3,1,1)-3,hp+B(0.5),z1-V(13,7,1,1),ax+9*V(5,3,1,1)+4,hp+B(1),z1-V(5,3,1,1),hz);for(int i=-9;i<=9;i++){int hh=B(3.4-Abs(i)*0.16);int x=ax+i*V(5,3,1,1);g.Box(x-1,hp+B(1),z1-V(12,6,1,1),x+V(2,1,1,1),hp+B(1)+hh,z1-V(8,4,1,1),pf);}Stell(g.At(ax-B(1.2),0,zb+B(1.7),0),0,hp+B(0.55),"pult2",B(3),false,1);}});Sitze(ax-hw+B(1.15),z0+B(2),ax+hw,z1-B(4.7),hp,2,V(4,2,1,1),kk>9?glow:Ma("PaintRed"),true);}
   Schale(33.4,1.4,6.2,3.2,4.6);Do(4,()=>{foreach(double cx in new[]{12.4,27.4}){double k=cx<20?1:0.8,zz=cx<20?1:3.4;int zg=X(zz)+Max(1,(int)(X(9*k)*0.09));Schiebetor(g.At(X(cx),0,zg),hp,2.6,V(4,2,1,1));foreach(double d in new[]{5.6,12.4}){int z2=X(zz+d*k)+Max(1,(int)(X((d<6?11.4:12.6)*k)*0.09));g.Box(X(cx)-B(1.4),hp,z2-1,X(cx)+B(1.4),hp+B(2.5),z2+2,0);}}});Vorplatz(0,38,-3.4);
  }
  void Kugel()
  {
   // a white ball in a cube of glass; behind it the stairs and lifts with a gallery at the height of its waist; from there a bridge leads into the ball and a ramp winds down round it
   int w=X(22),y=V(5,3,1,1),H=(int)(X(19)*Min(1.2,ky)),c=w/2,zv=w-1-Kd-B(1.5),cy=y+(int)(H*0.52);most=y+H+B(5);bool rampe=Min(H*0.43,(zv-B(3.65))/2.0)>=B(4);double r=Min(H*0.43,(zv-B(rampe?3.65:1.05))/2.0);int cz=(int)(zv-B(0.35)-r);
   Do(1,()=>{g.Box(0,0,0,w,y,w,P);int nb=6;for(int s=0;s<4;s++){var q=Face(g,0,0,w,w,s);for(int x=0;x<w;x++)for(int yy=y;yy<y+H;yy++){bool f=Q==3?x==0||x==w-1:x%Max(2,w/nb)<V(3,2,1,1)||x>=w-V(3,2,1,1)||(yy-y)%Max(2,w/nb)<V(2,1,1,1);q.Set(x,yy,0,f?F:s==2?S2:G);}}g.Box(0,y+H,0,w,y+H+V(8,4,2,1),w,T);});int art=Oben0(1);if(art>0)Aufsatz(B(1),B(1),w-B(1),w-B(1),y+H+V(8,4,2,1),art);
   Do(5,()=>{byte ba=Ma("PaintWhite"),b2=Ma("Chalk");int f=(int)r+1,th=V(5,3,1,1);for(int x=-f;x<f;x++)for(int v=-f;v<f;v++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(v+0.5)+Sq(z+0.5));if(d>r)continue;if(d<=r-th&&Q<2){if(v<0&&v>-4)g.Set(c+x,cy+v,cz+z,Fl);continue;}double an=Atan2(x+0.5,-z-0.5)*8/PI;g.Set(c+x,cy+v,cz+z,Q<2&&d>r-1.2&&(Mod0(v,B(1.1))==0||Abs(an-Round(an))*PI*d/8<0.6)?b2:ba);}for(int i=0;i<4;i++){double an=PI/4+i*PI/2;Drum(g,c+(int)(Sin(an)*r*0.62),cz+(int)(Cos(an)*r*0.62),y,cy-(int)(r*0.72),Vd(5,2.6,1.2,0.8),0,0,F);}});
   // in the ball: rows of seats round the star machine under a dark sky
   Do(6,()=>{if(Q>1||roomsK>2)return;byte nacht=Ma("PaintBlack"),st=Ma("PaintWhite");int f=(int)r+1,th=V(5,3,1,1);for(int x=-f;x<f;x++)for(int v=B(1.7);v<f;v++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(v+0.5)+Sq(z+0.5));if(d>r-th-1.2&&d<=r-th)g.Set(c+x,cy+v,cz+z,Hash01(x*31+v,z*17+v,9)<0.02?st:nacht);}if(roomsK<1)for(int k=0;k<5;k++){double rr=Max(B(1.6),r*0.36)+k*B(0.98);if(rr>r-th-B(1))break;int m=(int)(2*PI*rr/B(0.85));for(int i=0;i<m;i++){double an=i*2*PI/m;if(Abs(Sin(an))*rr<B(0.8))continue;int px=c+(int)(Sin(an)*rr),pz=cz+(int)(Cos(an)*rr);g.Box(px-V(4,2,1,1),cy+V(5,3,1,1),pz-V(4,2,1,1),px+V(4,2,1,1),cy+V(7,4,1,1),pz+V(4,2,1,1),glow);g.Box(px-1,cy,pz-1,px+1,cy+V(5,3,1,1),pz+1,M);}}Drum(g,c,cz,cy,cy+B(0.95),B(0.5),0,0,k4);Ball(g,c,cy+B(1.2),cz,B(0.42),B(0.42),B(0.42),k4);});
   // the ramp starts at the end of the gallery and ends on the floor at the other side of the stairs
   var ke=Ker(w/2,w-1-Kd/2,0,kx<0.85?"Ts":"sTs");int ge=ke.x1+B(1);double ra=r+B(0.9),rb=ra+B(1.7),q0=Asin(Min(1,(ge-c)/(ra+B(0.85))))/(2*PI);if(rampe)Do(6,()=>{if(Q>2||Q<2&&roomsK>2)return;int th=V(5,3,1,1),f=(int)rb+1,rh=V(15,8,3,2);for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d<ra||d>rb)continue;double q=Atan2(x+0.5,z+0.5)/(2*PI);if(q<0)q+=1;double s=(q-q0)/(1-2*q0);if(s<0||s>1)continue;int yy=cy-(int)(s*(cy-y));if(yy<=y)continue;g.Box(c+x,Max(y,yy-th),cz+z,c+x+1,yy,cz+z+1,T);if(d<ra+1.1||d>rb-1.1){g.Box(c+x,yy,cz+z,c+x+1,yy+rh,cz+z+1,G);g.Set(c+x,yy+rh,cz+z,M);}}});
   Do(6,()=>{if(Q>1||roomsK>2)return;int rh=V(15,8,4,2);ke.fl.Clear();ke.fl.Add((y,cy-Slab-y));ke.fl.Add((cy,B(3)));Bauen(ke,S2);g.Box(ke.x0,cy+B(3),ke.z0,ke.x1,cy+B(3)+V(4,2,1,1),ke.z1,S2);int ga=ke.x0-B(1);g.Box(ga,cy-Slab,zv,ge,cy,ke.z0,Fl);for(int x=ga;x<ge;x++)if(Abs(x-c)>B(0.9)&&(!rampe||x<c+ra*Sin(q0*2*PI))){g.Box(x,cy,zv,x+1,cy+rh,zv+1,G);g.Set(x,cy+rh,zv,M);}g.Box(ga,cy,zv,ga+1,cy+rh,ke.z0,G);int za=cz+(int)(rb*Cos(q0*2*PI));g.Box(ge-1,cy,rampe?Clamp(za,zv,ke.z0):zv,ge,cy+rh,ke.z0,G);int zi=cz+(int)(Sqrt(Max(1,r*r-Sq(B(2.3))))-V(9,5,1,1));g.Box(c-B(0.9),cy-Slab,zi,c+B(0.9),cy,zv+1,Fl);g.Box(c-B(0.7),cy,zi,c+B(0.7),cy+B(2.3),zv+1,0);foreach(int x in new[]{c-B(0.9),c+B(0.9)-1})for(int z=cz+(int)r-2;z<zv;z++)g.Box(x,cy,z,x+1,cy+rh,z+1,G);foreach(int z in new[]{zi-B(0.8),(zi+zv)/2,zv+B(0.7)})ways.Add((c,z,cy));});
   Do(4,()=>{Schiebetor(g.At(c,0,0),y,2.8,1);Eingang(g.At(c,y-Slab,0),4);});Do(7,()=>{if(Q>2||roomsK>0&&Q<2)return;var pl=new[]{(0.1,0.1,0.9,"Bauxite"),(0.9,0.11,1.25,"DaubOrange"),(0.07,0.72,0.7,"PaintBlue"),(0.93,0.7,0.55,"PaintRed"),(0.11,0.89,1.0,"Sandstone")};foreach(var(u,v,rr,id)in pl){int px=(int)(w*u),pz=(int)(w*v),py0=y+(int)(H*(0.55+0.3*rr/1.3));Ball(g,px,py0,pz,rr*U,rr*U,rr*U,Ma(id));if(id=="Sandstone")Drum(g,px,pz,py0,py0+1,rr*U*1.9,rr*U*1.1,0,Ma("DaubTan"));g.Box(px,py0,pz,px+1,y+H,pz+1,M);}if(Q>1)return;Stell(g.At(c-B(4),0,B(1.6),0),0,y,"info",B(3),false,1);foreach(int f in new[]{-1,1})Stell(g.At(c+f*(c-B(1.2)),0,cz,f<0?3:1),0,y,"schau",B(3),false,1);});Tafel1(c,0,y+B(2.95),Lang.L("COSMOS","КОСМОС"),5);Vorplatz(0,22,0);
  }
  // ---- high tech, travel, sport ----
  /// <summary>A strip of light round a part under a height.</summary>
  void Leuchtband(Mass m,int y,double high,int mask=15)=>Do(5,()=>{int h=Max(1,B(high));for(int s=0;s<4;s++)if((mask>>s&1)!=0){var w=Of(m,s);int n=m.Long(s);w.Box(0,y,-V(1,1,0,0),n,y+h,1,glow);}});
  void Hub()
  {
   // white blocks with dark ones between them, strips of light under the edges; a hall whose roof climbs to one side between leaning fins; a landing place on the highest part
   int y=Slab;var w0=Bx(0,1,9,13,y,"4.4",0,0,"L");var a0=Bx(9,3,23,16,y,St1("4.6 4 4"),S2,0,"Y");var t0=Bx(13,6,25,16,a0.Y1,"3.8",0,0,"D");var h=Bx(25,0,39,16,y,"5.6",0,0,"E");var g0=Bx(18,-4,25,3,y,"3.8",0,0,"F");a0.haupt=true;
   foreach(var m in new[]{w0,g0}){Do(2,()=>{int o=V(6,3,1,1);g.Box(m.x0-o,m.Y1-V(9,5,2,1),m.z0-o,m.x1+(m==g0?0:0),m.Y1+B(0.4),m.z1+(m==w0?o:0),T);});Leuchtband(m,m.Y1-V(12,6,3,2),0.18,3);Aufsatz(m.x0+B(0.4),m.z0+B(0.4),m.x1-B(0.4),m.z1-B(0.4),m.Y1+B(0.4),3);}
   // fins of white before the dark glass of the low wing
   Vorhang(w0,0,0,0,0.03,0.97,1.5,false);Vorhang(w0,1,0,0,0.03,0.97,1.5,false);Do(5,()=>{if(Q>2)return;foreach(int s in new[]{0,1}){var w=Of(w0,s);int n=w0.Long(s);for(int x=B(0.3);x<n;x+=B(1))w.Box(x,w0.low,-V(7,4,1,1),x+V(3,2,1,1),w0.Y1-V(12,6,3,2),0,T);}});Vorhang(g0,0,0,0,0.05,0.95,1.8,false);Vorhang(g0,1,0,0,0.05,0.95,1.8,false);
   // the middle block: terraces before the upper floors
   Vorhang(a0,0,0,9,0.02,0.62,1.7,false);Reihe(a0,2,4,"b2.6:0.9:2.4","b2.6:0.9:2.4");Reihe(a0,1,4,"-","b2.4:0.9:2.4");Do(5,()=>{for(int i=1;i<=a0.N;i++){int yy=i==a0.N?a0.Y1:a0.ys[i],d=i==a0.N?B(0.8):B(1.7),xb=i==1?X(18):a0.x1;g.Box(a0.x0-V(4,2,1,1),yy-V(7,4,1,1),a0.z0-d,xb,yy+(i==a0.N?B(0.4):0),a0.z0,T);g.Box(a0.x0-V(4,2,1,1),yy-V(9,5,2,2),a0.z0-d+1,xb,yy-V(7,4,1,1),a0.z0-d+2,glow);if(i<a0.N&&Q<3){g.Box(a0.x0,yy,a0.z0-d,xb,yy+V(15,8,4,2),a0.z0-d+1,G);g.Box(a0.x0,yy+V(15,8,4,2),a0.z0-d,xb,yy+V(16,8,4,2),a0.z0-d+1,M);}}});Do(4,()=>{if(Q>1)return;for(int i=1;i<a0.N;i++){var w=Of(a0,0);int c=X(12.4)-a0.x0;w.Box(c-B(0.7),a0.ys[i],0,c+B(0.7),a0.ys[i]+B(2.3),a0.th,0);Way(w,c,a0.ys[i]);}});Do(2,()=>{g.Box(a0.x0+2,a0.Y1,a0.z0+2,a0.x1-2,a0.Y1+1,a0.z1-2,R);});Vorhang(t0,0,0,0,0.04,0.96,1.8,false);Vorhang(t0,1,0,0,0.1,0.9,1.8,false);Leuchtband(t0,t0.Y1-V(9,5,2,1),0.2);Do(2,()=>{int o=V(9,5,1,1);g.Box(t0.x0-o,t0.Y1-V(4,2,1,1),t0.z0-o,t0.x1+o,t0.Y1+B(0.35),t0.z1+(o>1?2:0),T);});Aufsatz(t0.x0,t0.z0,t0.x1,t0.z1,t0.Y1+B(0.35),Oben0(4));most=Max(most,t0.Y1+B(6));
   // the hall: its roof rises from the middle block to the far side, over it leans a row of fins with lines of light
   int yh=h.Y1,hx=B(4.2);Vorhang(h,0,0,0,0.06,0.94,2.1,false);Do(1,()=>{for(int x=h.x0;x<h.x1;x++){int top=yh+(x-h.x0)*hx/(h.x1-h.x0),t=V(5,3,1,1);foreach(int z in new[]{h.z0,h.z1-t})g.Box(x,yh-Slab,z,x+1,top,z+t,Q<3&&z==h.z0&&x%B(2.1)>=V(3,2,1,1)&&top>yh+V(4,2,1,1)?G:S);}g.Box(h.x1-V(5,3,1,1),yh-Slab,h.z0,h.x1,yh+hx,h.z1,S);g.Box(h.x0,yh,h.z0,h.x0+V(3,2,1,1),yh+V(2,1,1,1),h.z1,S);});Do(3,()=>g.Box(h.x0+h.th,yh-Slab,h.z0+h.th,h.x1-h.th,yh,h.z1-h.th,0));Flaeche(h.x0-1,h.z0-B(1),h.x1+B(1.2),h.z1+B(0.4),(x,z)=>yh+V(7,4,1,1)+(int)((x-h.x0)*(double)hx/(h.x1-h.x0)),V(6,3,1,1),T,T);Do(5,()=>{for(int k=0;k<3;k++){int z=h.z0+(h.z1-h.z0)*(k*2+1)/6,t=V(9,5,2,1),H=yh+hx-V(4,2,1,1);for(int yy=0;yy<H;yy++){int x=h.x1+B(2.4)-(int)(B(2.4)*(yy/(double)H)*0.85),d=B(0.8)+(int)(B(0.7)*(1-yy/(double)H));g.Box(x-d,yy,z-t/2,x,yy+1,z-t/2+t,S2);g.Box(x,yy,z-Max(1,t/6),x+1,yy+1,z-Max(1,t/6)+Max(1,t/3),glow);}}});Reihe(h,3,3,"b3:3:4.4");
   Do(4,()=>{Eingang(g.At(X(32),h.ys[0]-Slab,h.z0),5);Schiebetor(g.At(X(32),0,h.z0),h.ys[0],3,V(5,3,1,1));Eingang(g.At(X(13.4),a0.ys[0]-Slab,a0.z0),5);Schiebetor(g.At(X(13.4),0,a0.z0),a0.ys[0],2.6,V(5,3,1,1));});Do(5,()=>{foreach(int s in new[]{-1,1}){int x=X(32)+s*B(2.1);if(Q<3)for(int yy=0;yy<h.Y1;yy++){int z=h.z0-B(1.6)+yy*B(1.3)/h.Y1;g.Box(x-V(3,2,1,1),yy,z-V(4,2,1,1),x+V(3,2,1,1),yy+1,h.z0,T);g.Box(x-1,yy,z-V(4,2,1,1)-1,x+1,yy+1,z-V(4,2,1,1),glow);}}g.Box(X(32)-B(2.1),h.ys[0]+B(3.1),h.z0-B(1.2)+V(2,1,0,0),X(32)+B(2.1),h.ys[0]+B(3.4),h.z0-B(1),T);});
   var ke=Ker(X(18.6),X(16)-Wall0-Kd/2,0,kx<0.85?"T":"sT");Do(6,()=>{if(Q>1||roomsK>2)return;g.Box(ke.x0,t0.low-Slab-2,ke.z0,ke.x1,t0.low,ke.z1,Fl);});Do(6,()=>{Pass(w0,a0);Pass(a0,h);Pass(g0,a0);});foreach(var m in new[]{w0,a0,t0,h,g0})m.use="-";Do(6,()=>{if(Q>1||roomsK>2)return;void Tuer1(int x0,int z,int x1,int yy){g.Box(x0,yy,z-B(0.8),x1,yy+B(2.3),z+B(0.8),0);for(int x=x0;x<x1;x++)for(int q=z-B(0.8);q<z+B(0.8);q++)if(g.Get(x,yy-1,q)==0)g.Set(x,yy-1,q,Fl);foreach(int x in new[]{x0-B(0.7),(x0+x1)/2,x1+B(0.7)})ways.Add((x,z,yy));}Tuer1(w0.x1-w0.th,X(8.4),a0.x0+a0.th,a0.ys[0]);Tuer1(a0.x1-a0.th,X(5),h.x0+h.th,a0.ys[0]);{int c=X(20.4),hw=B(0.8);g.Box(c-hw,a0.ys[0],g0.z1-g0.th,c+hw,a0.ys[0]+B(2.3),a0.z0+a0.th,0);foreach(double d in new[]{-0.9,0,0.9})ways.Add((c,a0.z0+B(d),a0.ys[0]));}foreach(var(m,pl)in new[]{(w0,"z7(L,x4.6(K,L))"),(g0,"F"),(h,"z8.6(Y,x32(A,A))")})Innen(m,0,pl);Geschosse(new List<Kern>{ke},L,(i,k)=>i==0?"z8.4(Y,xa-0.1(x12.6(O,T),xb0.1(k,Q)))":i==k-1?"ze-1.4(L,ze(c,xa(D,xb(k,O))))":i==1?"ze-1.6(r4.6(O),ze(c,xa(r4(O),xb(k,O))))":"ze-1.6(P,ze(c,xa(D,xb(k,K))))",(i,k)=>i>0?null:new[]{new Blatt{x0=a0.x0+a0.th,z0=a0.z0+a0.th,x1=a0.x1-a0.th,z1=a0.z1-a0.th}});});
   if(ground>0)Do(0,()=>{int pz=X(-3.4);g.Box(X(1),0,pz-X(4),X(15),B(0.5),pz,T);g.Box(X(1)+3,B(0.2),pz-X(4)+3,X(15)-3,B(0.42),pz-3,Wa);});Tafel1(X(32),h.z0-B(1.2),h.ys[0]+B(3),"HUB",3.4);Vorplatz(0,39,-8);
  }
  void Flughafen()
  {
   // a roof like two waves over the hall; at the back the gates with bridges to the planes, at one side the tower
   string st=St1("5 5");int y=Slab;var m=Bx(0,0,44,20,y,st,0,0,"Y");int yr=m.Y1;for(int s=0;s<4;s++)Vorhang(m,s,0,9,0.01,0.99,2.2);Do(3,()=>g.Box(m.x0+m.th,m.Y1-Slab,m.z0+m.th,m.x1-m.th,m.Y1,m.z1-m.th,0));double Welle(int z){double t=(z-m.z0)/(double)(m.z1-m.z0);return B(2.2)*(0.62+0.5*Sin(t*2.1*PI-0.9))+B(0.5)*(1-t);}Do(1,()=>{for(int z=m.z0;z<m.z1;z++){int top=yr+Max(1,(int)Welle(z));foreach(int x in new[]{m.x0,m.x1-V(3,2,1,1)})g.Box(x,yr-Slab,z,x+V(3,2,1,1),top,z+1,Q<3&&z%B(2.2)<V(2,1,1,1)?F:G);}foreach(int z in new[]{m.z0,m.z1-V(3,2,1,1)})for(int x=m.x0;x<m.x1;x++)g.Box(x,yr-Slab,z,x+1,yr+Max(1,(int)Welle(z)),z+V(3,2,1,1),Q<3&&x%B(2.2)<V(2,1,1,1)?F:G);});Flaeche(m.x0-B(1.4),m.z0-B(3.2),m.x1+B(1.4),m.z1+B(1.6),(x,z)=>yr+V(7,4,1,1)+(int)Welle(z),V(7,4,1,1),T);most=Max(most,yr+B(5));Do(5,()=>{if(Q>2)return;for(int i=0;i<=7;i++){int x=Clamp(m.x0+Edge(m.x1-m.x0,7,i),V(4,2,1,1),m.x1-V(4,2,1,1)),z=m.z0-B(2.2);Rod(g,x,0,z,x,yr+(int)Welle(z)-V(2,1,0,0),z,Vd(3,1.6,0.8,0.8),Vd(2,1.1,0.7,0.7),F);}});
   Do(4,()=>{foreach(double x in new[]{10,22,34}){Eingang(g.At(X(x),m.ys[0]-Slab,m.z0),4);Schiebetor(g.At(X(x),0,m.z0),m.ys[0],2.8,V(5,3,1,1));}});var ke=Treppenhaus(m,22,20,0,"sTs");Grund(m,"z10(Y,ze(x9(F,x35(J,S)),xa(x6(T,x12(O,Q)),xb(k,x32(S,x38(K,Q))))))","z6(F,ze(x12(S,x32(I,S)),xa(x5(T,I),xb(k,x39(I,T)))))");Do(6,()=>{for(int i=0;i+1<m.N&&i<1;i++){int k=(m.ys[1]-m.ys[0]+V(4,2,1,1)-1)/V(4,2,1,1),len=k*V(6,3,1,1);}});{int k=m.N>1?(m.ys[1]-m.ys[0]+V(4,2,1,1)-1)/V(4,2,1,1):0,len=k*V(6,3,1,1);if(k>0&&kx>0.8)foreach(double x in new[]{16.4,27.6})Rolltreppe(X(x),Max(B(2.6),X(3.4)),m.ys[0],m.ys[1],x<20?1:3);}
   // bridges to the planes
   Do(5,()=>{if(m.N<2)return;foreach(double x in new[]{8,36}){int cx=X(x),hw=B(1.3),y1=m.ys[1],z0=m.z1,z1=m.z1+X(6);g.Box(cx-hw,y1-V(5,3,1,1),z0,cx+hw,y1,z1,T);g.Box(cx-hw,y1+B(2.5),z0,cx+hw,y1+B(2.8),z1,T);foreach(int xx in new[]{cx-hw,cx+hw-1})for(int z=z0;z<z1;z++)g.Box(xx,y1,z,xx+1,y1+B(2.5),z+1,z%B(1.4)<V(2,1,1,1)&&Q<3?F:G);int r=B(1.8);Drum(g,cx,z1,y1-V(5,3,1,1),y1+B(2.8),r,V(2,1,1,1),0,T);Drum(g,cx,z1,y1-V(5,3,1,1),y1,r,0,0,T);Drum(g,cx,z1,y1+B(2.5),y1+B(2.8),r,0,0,T);foreach(int zz in new[]{z1}){Drum(g,cx,zz,0,y1-V(5,3,1,1),Max(1,B(0.4)),0,0,M);}if(Q<2){g.Box(cx-hw+1,y1,z1-r-1,cx+hw-1,y1+B(2.4),z1+V(3,2,1,1),0);g.Box(cx-B(0.7),y1,m.z1-m.th-1,cx+B(0.7),y1+B(2.3),m.z1+1,0);foreach(double d in new[]{-0.9,0.8,3})ways.Add((cx,m.z1+B(d),y1));g.Box(cx-B(0.9),y1,z1+r-V(4,3,2,2),cx+B(0.9),y1+B(2.2),z1+r+1,0);g.Box(cx-B(0.9),y1,z1+r-V(3,2,1,1),cx+B(0.9),y1+B(1.1),z1+r-V(2,1,0,0),M);}}});
   // the tower: a slim shaft, a cab of leaning glass
   int tx=X(50),tz=X(9),th=B(17.5*Min(1.2,ky));double tr=Max(X(2.1),B(2.1)),kr=Max(X(3.2),B(3.1));most=Max(most,th+B(9));Do(1,()=>{Drum(g,tx,tz,0,th,tr,V(6,3,1,1),0,S);Drum(g,tx,tz,0,V(4,2,1,1),tr,0,0,P);for(int k=0;k<B(1.6);k++)Drum(g,tx,tz,th-B(1.6)+k,th-B(1.6)+k+1,tr+k*(kr+B(0.2)-tr)/B(1.6),0,0,S);int hc=B(2.9);for(int k=0;k<hc;k++){double r=kr+k*B(0.7)/(double)hc;for(int x=(int)-r-1;x<r+1;x++)for(int z=(int)-r-1;z<r+1;z++){double d=Off(x+0.5,z+0.5,8);if(d<=r&&d>r-V(2,1,1,1)){double an=Atan2(x+0.5,-z-0.5)*8/PI;g.Set(tx+x,th+k,tz+z,Abs(an-Round(an))<0.07||k<B(0.7)?T:G);}}}Drum(g,tx,tz,th,th+1,kr,0,8,Fl);Drum(g,tx,tz,th+hc,th+hc+B(0.5),kr+B(1),0,8,T);g.Box(tx-B(0.7),th+hc+B(0.5),tz-1,tx+B(0.7),th+hc+B(0.9),tz+1,glow);g.Box(tx,th+hc+B(0.5),tz,tx+V(2,1,1,1),th+hc+B(3.4),tz+V(2,1,1,1),F);});var kt=Ker(tx,tz,0,"T");Do(6,()=>{if(Q>1||roomsK>2||tr<B(2.05))return;int k=(int)(th/(double)B(3)),hh=th/Max(1,k);byte ss=Ma("Steel");double r1=B(0.45),r2=tr-V(6,3,1,1)-0.5;int nst=(th-V(4,2,1,1)+V(4,2,1,1)-1)/V(4,2,1,1);double per=Max(9,2*PI*(r1+r2)/2/B(0.36));for(int x=(int)-r2-1;x<r2+1;x++)for(int z=(int)-r2-1;z<r2+1;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>r2)continue;if(d<r1){g.Box(tx+x,0,tz+z,tx+x+1,th+B(1),tz+z+1,ss);continue;}double q=Atan2(x+0.5,-z-0.5)/(2*PI);if(q<0)q+=1;g.Box(tx+x,V(4,2,1,1),tz+z,tx+x+1,th+1,tz+z+1,0);for(int t=0;;t++){int i=(int)((q+t)*per);if(i>=nst)break;int top=Min(th+1,V(4,2,1,1)+(i+1)*V(4,2,1,1));g.Box(tx+x,Max(V(4,2,1,1),top-V(3,2,1,1)),tz+z,tx+x+1,top,tz+z+1,ss);}}var w=g.At(tx,0,tz-(int)tr);w.Box(-B(0.5),V(4,2,1,1),-1,B(0.5),V(4,2,1,1)+B(2.2),V(8,5,2,1),0);Way(w,0,V(4,2,1,1));if(roomsK>0)return;for(int i=0;i<6;i++){double an=(i+0.5)*PI/3;int px=tx+(int)(Sin(an)*(kr-B(0.5))),pz=tz-(int)(Cos(an)*(kr-B(0.5)));g.Box(px-V(5,3,1,1),th+1,pz-V(5,3,1,1),px+V(5,3,1,1),th+B(0.75),pz+V(5,3,1,1),k4);g.Set(px,th+B(0.75),pz,glow);}});
   Tafel1(X(22),m.z0-B(3.2),yr+(int)Welle(m.z0-B(3))-V(3,2,1,1),Lang.L("AIRPORT","АЭРОПОРТ"),11);if(ground>0)Flugzeug(X(36),X(20)+X(6)+B(4.2));Vorplatz(0,44,-3.2);
  }
  /// <summary>A plane that waits at its bridge, its side to the house.</summary>
  void Flugzeug(int cx,int z)=>Do(7,()=>{double r=B(1.75),L0=B(11);int cy=B(2.6)+(int)r;byte wh=Ma("PaintWhite"),gl=Ma("SmokyGlass");g.Fill(cx-L0,cy-r,z-r,cx+L0,cy+r,z+r,(a0,b0,c0)=>{double u=(a0-cx)/L0,rr=r*(u<-0.72?Sqrt(Max(0,1-Sq((u+0.72)/0.28))):u>0.45?Max(0.12,1-Sq((u-0.45)/0.55)*0.9):1),v=b0-cy-(u>0.45?(1-rr/r)*r*0.8:0),w=c0-z,d=Sqrt(v*v+w*w);if(d>rr)return 0;bool fe=Abs(v-r*0.22)<V(2,1,1,1)&&Abs(w)>rr*0.8;return u<-0.86&&v>r*0.2&&v<r*0.7||fe&&Mod0((int)a0,V(9,5,3,2))<V(4,2,1,1)&&u>-0.7&&u<0.6?gl:fe&&false?wh:v<-r*0.45?k4:wh;});foreach(int s in new[]{-1,1}){for(int i=0;i<B(9);i++){double q=i/(double)B(9);int x0=cx-B(2)+(int)(i*0.55),x1=x0+(int)(B(3.6)*(1-q*0.68));int zz=z+s*(int)(r*0.7+i);g.Box(x0,cy-(int)(r*0.5)+(int)(i*0.08),zz,x1,cy-(int)(r*0.5)+(int)(i*0.08)+V(4,2,1,1),zz+1,wh);}for(int i=0;i<B(3);i++){int x0=cx+(int)(L0*0.8)+(int)(i*0.5);g.Box(x0,cy+(int)(r*0.4),z+s*i,x0+(int)(B(1.8)*(1-i/(double)B(3)*0.5)),cy+(int)(r*0.4)+V(3,2,1,1),z+s*i+1,wh);}int ex=cx-B(0.6),ez=z+s*B(4.4);Rod(g,ex,cy-r*0.95,ez,ex+B(2.2),cy-r*0.95,ez,B(0.62),B(0.5),k4,true);g.Box(ex+B(0.6),cy-(int)(r*0.9),ez-1,ex+B(1.6),cy-(int)(r*0.3),ez+1,wh);}for(int i=0;i<B(4);i++){int x0=cx+(int)(L0*0.68)+(int)(i*0.62);g.Box(x0,cy+(int)(r*0.6)+i,z-1,x0+(int)(B(3)*(1-i/(double)B(4)*0.5)),cy+(int)(r*0.6)+i+1,z+V(2,1,1,1),glow);}foreach(var(dx,dz)in new[]{(-0.7,0.0),(0.12,-0.8),(0.12,0.8)}){int px=cx+(int)(L0*dx),pz=z+(int)(r*dz);g.Box(px-1,B(0.6),pz-1,px+1,cy-(int)(r*0.6),pz+1,M);Rod(g,px,B(0.5),pz-B(0.4),px,B(0.5),pz+B(0.4),B(0.5),B(0.5),Ma("PaintBlack"),true);}most=Max(most,cy+B(8));});
  void Tankstelle()
  {
   int y=Slab;var m=Bx(0,12,16,19,y,St1("4"),0,0,"V");Flachdach(m,0.7,Oben0(1));Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);w.Box(0,m.Y1-B(0.1),0,n,m.Y1+B(0.6),1,glow);}});Vorhang(m,0,0,0,0.04,0.96,1.6,false);Do(4,()=>{Eingang(g.At(X(5),m.ys[0]-Slab,m.z0),2);Schiebetor(g.At(X(5),0,m.z0),m.ys[0],2.2,V(5,3,1,1));});Reihe(m,3,2,"s1.8:0.8:2.5");Reihe(m,2,4,"- d1.1:0:2.1");Grund(m,"x10.6(N,z15.4(F,x13.4(K,T)))","x8(O,Q)");
   // a roof on four posts over the pumps; its edge glows
   int yr=B(4.8*Min(1.15,ky));int x0=X(-1),x1=X(17),z0=X(0),z1=X(9.4);Do(2,()=>{int t=B(0.75);g.Box(x0,yr,z0,x1,yr+t,z1,T);g.Box(x0-1,yr+V(3,2,1,0),z0-1,x1+1,yr+t-V(4,2,1,0),z1+1,glow);g.Box(x0,yr+V(3,2,1,0),z0,x1,yr+t-V(4,2,1,0),z1,T);if(Q<2)for(int i=0;i<4;i++)for(int j=0;j<2;j++){int cx=x0+(x1-x0)*(2*i+1)/8,cz=z0+(z1-z0)*(2*j+1)/4;g.Box(cx-B(0.4),yr-1,cz-B(0.25),cx+B(0.4),yr,cz+B(0.25),Lt);}g.Box(x0+2,yr+t,z0+2,x1-2,yr+t+1,z1-2,R);});most=Max(most,yr+B(5));
   Do(5,()=>{foreach(double px in new[]{4.2,11.8}){int cx=X(px);g.Box(cx-B(0.75),0,X(1.4),cx+B(0.75),V(4,2,1,1),X(8),S3);foreach(double pz in new[]{2.4,7}){int cz=X(pz),t=V(5,3,1,1);g.Box(cx-t,0,cz-t,cx+t,yr,cz+t,F);}if(Q>2){g.Box(cx-1,0,X(4.7)-1,cx+1,3,X(4.7)+1,glow);continue;}foreach(double pz in new[]{3.7,5.7}){int cz=X(pz),hx=B(0.42),hz=B(0.3),h=B(1.75);g.Box(cx-hx,V(4,2,1,1),cz-hz,cx+hx,h,cz+hz,T);g.Box(cx-hx,h-B(0.45),cz-hz,cx+hx,h,cz+hz,glow);if(Q>1)continue;foreach(int f in new[]{-1,1}){int xx=f<0?cx-hx-1:cx+hx;g.Box(xx,B(0.95),cz-V(3,2,1,1),xx+1,B(1.2),cz+V(3,2,1,1),k4);foreach(int q in new[]{-hz,hz-V(2,1,1,1)}){g.Box(xx,B(0.6),cz+q,xx+1,B(0.95),cz+q+V(2,1,1,1),Ma(q<0?"PaintGreen":"PaintBlack"));}}}}});
   Do(5,()=>{if(Q>2)return;int cx=X(-2.6),cz=X(0.6),hw=B(1),h=B(6.6),t=V(6,3,1,1);g.Box(cx-hw,0,cz,cx+hw,h,cz+t,T);g.Box(cx-hw,h-B(1.5),cz-1,cx+hw,h,cz+t+1,glow);for(int i=0;i<4;i++){int yy=h-B(2.3+i*0.85);g.Box(cx-hw+2,yy,cz-1,cx+hw-2,yy+B(0.6),cz,k4);if(Q==0)for(int k=0;k<4;k++)for(int r=0;r<5;r++)for(int q=0;q<3;q++)if(Hash01(k*7+q,r*3+i,4)<0.62)g.Set(cx+hw-6-k*5-q,yy+2+r,cz-2,i%2==0?Lt:L);}});if(ground>0){Auto1(1.6,4.6,0,0,1+seed);Auto1(14.6,5,0,2,3+seed,1);Do(0,()=>{for(int x=X(-1.6);x<X(17.6);x++)for(int z=X(-1);z<X(12);z++)g.Set(x,0,z,Ma("Basalt"));});}Tafel1(X(8),z0,yr+B(0.6),"GAS 24",5);
  }
  void Stadion()
  {
   // a bowl: steps for the seats all round the field, a walk below them, gates, a ring of roof on slanted ribs
   int cx=X(24),cz=X(18),rows=11,st=Max(V(7,4,2,1),(int)(B(0.44)*ky)),dp=B(0.86);double fx=X(12.6),fz=X(7.6);int yb=B(1.3),W1=rows*dp,yt=yb+rows*st;double Ab(double x,double z){double hx=fx-X(3),hz=fz-X(3),rc=X(4.6),qx=Abs(x)-hx,qz=Abs(z)-hz;return(qx>0&&qz>0?Sqrt(qx*qx+qz*qz):Max(qx,qz))-rc;}double Bogen(double x,double z,double w){double hx=fx-X(3),hz=fz-X(3),rr=X(4.6)+w,qx=Abs(x)-hx,qz=Abs(z)-hz;return qx<=0?hx+qx+X(1.2):qz<=0?X(1.2)+hx+rr*PI/2-qz:X(1.2)+hx+rr*Atan2(qx,qz);}int far=(int)fx+W1+X(6),farz=(int)fz+W1+X(6);int yw=yt+B(1.4),yd=yt+B(3.4);most=yd+B(6);int gang=B(1);int[]vom={0};bool Tor0(int x,int z)=>Abs(x)<B(1.4)&&(z<0||z>0)||Abs(z)<B(1.4);
   Do(1,()=>{byte g1=Ma("PaintGreen"),g2=Ma("DaubGreen"),we=Ma("PaintWhite");for(int x=-far;x<far;x++)for(int z=-farz;z<farz;z++){double d=Ab(x+0.5,z+0.5);if(d>W1+X(3.2))continue;if(d<0){bool li=Q<3&&(Abs(Abs(x+0.5)-X(10.6))<Vd(1,0.6,0.5,0.5)&&Abs(z)<X(6.4)||Abs(Abs(z+0.5)-X(6.4))<Vd(1,0.6,0.5,0.5)&&Abs(x)<X(10.6)||Abs(x+0.5)<Vd(1,0.6,0.5,0.5)&&Abs(z)<X(6.4)||Abs(Sqrt(Sq(x+0.5)+Sq(z+0.5))-X(1.9))<Vd(1,0.6,0.5,0.5)||Abs(Abs(x+0.5)-X(8))<Vd(1,0.6,0.5,0.5)&&Abs(z)<X(3.4)||Abs(Abs(z+0.5)-X(3.4))<Vd(1,0.6,0.5,0.5)&&Abs(x)>X(8)&&Abs(x)<X(10.6));bool gr=Abs(x)<X(11.3)&&Abs(z)<X(7);g.Box(cx+x,0,cz+z,cx+x+1,V(3,2,1,1),cz+z+1,li?we:!gr?Ma("BauxiteBricks"):(int)Floor((x+far)/(double)X(1.5))%2==0?g1:g2);continue;}bool tor=Abs(z)<B(1.5)&&Abs(x)>fx-X(2)||Abs(x)<B(1.5)&&Abs(z)>fz-X(1);if(d<W1){int r=(int)(d/dp),top=yb+(r+1)*st;int un=Q>1?0:Max(0,top-V(6,3,1,1)-st);bool vor0=tor&&top>B(2.7)&&Q<2;if(tor&&Q<2&&top<=B(2.9)){g.Box(cx+x,0,cz+z,cx+x+1,V(3,2,1,1),cz+z+1,P);continue;}g.Box(cx+x,r<3&&Q<2?0:un,cz+z,cx+x+1,top,cz+z+1,S);if(vor0)g.Box(cx+x,0,cz+z,cx+x+1,B(2.5),cz+z+1,0);double lang=Abs(x)*(fz+W1)>Abs(z)*(fx+W1)?z:x;bool auf=Mod0((int)lang+B(0.5),X(4.6))<gang;double e=d-r*dp;if(auf){if(e>dp/2.0)g.Box(cx+x,top,cz+z,cx+x+1,top+st/2,cz+z+1,S3);}else if(Q<2){if(e>dp*0.35&&e<dp*0.8&&Mod0((int)lang,V(9,5,1,1))>0){g.Box(cx+x,top+V(3,2,1,1),cz+z,cx+x+1,top+V(5,3,1,1),cz+z+1,Hash01((int)(lang/X(4.6)+40),r/4,seed)<0.25?L:glow);if(e>dp*0.66)g.Box(cx+x,top,cz+z,cx+x+1,top+V(10,5,1,1),cz+z+1,Hash01((int)(lang/X(4.6)+40),r/4,seed)<0.25?L:glow);}}else if(Q==2&&e>dp*0.5)g.Set(cx+x,top,cz+z,glow);else if(Q==3&&r%2==0)g.Set(cx+x,top-1,cz+z,glow);g.Box(cx+x,0,cz+z,cx+x+1,V(3,2,1,1),cz+z+1,P);}else{// the walk behind the last row and the outer wall of panels
      if(d<W1+X(2.2)){g.Box(cx+x,0,cz+z,cx+x+1,V(3,2,1,1),cz+z+1,P);g.Box(cx+x,yt-V(4,2,1,1),cz+z,cx+x+1,yt,cz+z+1,P);}double wa=W1+X(2.2);if(d>=wa&&d<wa+V(6,4,2,1)){double e=Bogen(x+0.5,z+0.5,wa)%X(2.4);bool rippe=e<V(6,3,1,1),vorn=d>=wa+V(3,2,1,0);if(!rippe&&vorn&&Q<3)continue;if(!tor){g.Box(cx+x,0,cz+z,cx+x+1,yw+B(1),cz+z+1,rippe?T:S2);if(!rippe){g.Box(cx+x,B(0.7),cz+z,cx+x+1,B(2.7),cz+z+1,G);g.Box(cx+x,B(3.2),cz+z,cx+x+1,B(3.6),cz+z+1,glow);}}else g.Box(cx+x,B(3),cz+z,cx+x+1,yw+B(1),cz+z+1,glow);}}}});
   // the roof: a ring that falls inwards a little, held by ribs
   Do(2,()=>{double inn=W1*0.34,aus=W1+X(3);int th=V(4,2,1,1);for(int x=-far;x<far;x++)for(int z=-farz;z<farz;z++){double d=Ab(x+0.5,z+0.5);if(d<inn||d>aus)continue;int hh=yd+(int)((aus-d)*-0.02)+(int)((d<W1?(W1-d):0)*0.12);bool rib=Bogen(x+0.5,z+0.5,W1+X(2.2))%X(2.4)<V(5,3,1,1),treppe=Abs(z)>fz&&Abs(x)>B(2)&&Abs(x)<B(12);g.Box(cx+x,hh,cz+z,cx+x+1,hh+th,cz+z+1,d<inn+X(1.2)&&Q<3?(rib?F:G):T);if(rib){g.Box(cx+x,hh-V(5,3,1,1),cz+z,cx+x+1,hh,cz+z+1,F);if(!treppe&&d>W1+X(0.6)&&d<W1+X(0.6)+V(5,3,1,1))g.Box(cx+x,yt,cz+z,cx+x+1,hh,cz+z+1,F);if(d>=W1+X(2.2)&&d<W1+X(2.2)+V(5,3,1,1))g.Box(cx+x,yw,cz+z,cx+x+1,hh,cz+z+1,F);}}if(Q>1)foreach(int f in new[]{-1,1})foreach(int k in new[]{-1,1}){}});
   // stairs from the walk up to the last row at the four corners; goals, boards with the score
   Do(6,()=>{if(Q>1||roomsK>2)return;int rise=V(4,2,1,1),run=V(5,3,1,1),y0=V(3,2,1,1),k=(yt-y0+rise-1)/rise,half=(k+1)/2,wd=B(0.95);foreach(int f in new[]{-1,1})foreach(int s in new[]{-1,1}){int zz=cz+f*((int)fz+X(1.6)-0)+f*(W1+B(0.1)),xs=cx+s*B(2.6);for(int i=0;i<k;i++){int top=Min(yt,y0+(i+1)*rise),xa=xs+s*i*run;g.Box(Min(xa,xa+s*run),Max(y0,top-V(8,4,1,1)),f>0?zz:zz-wd,Max(xa,xa+s*run),top,f>0?zz+wd:zz,S3);int frei=top+B(2.4);if(frei>yt-V(6,3,1,1))frei=Max(frei,yt+1);g.Box(Min(xa,xa+s*run),top,f>0?zz:zz-wd,Max(xa,xa+s*run),frei,f>0?zz+wd:zz,0);}g.Box(Min(xs+s*(k*run-B(2.4)),xs+s*k*run),yt,f>0?zz:zz-wd,Max(xs+s*(k*run-B(2.4)),xs+s*k*run),yt+1,f>0?zz+wd:zz,0);}});
   Do(7,()=>{if(Q>2)return;byte we=Ma("PaintWhite");int hh=B(1.6),hw=B(1.9),t=V(2,1,1,1),d=B(0.9),y0=V(3,2,1,1);foreach(int s in new[]{-1,1}){int x=cx+s*X(10.6);foreach(int z in new[]{cz-hw,cz+hw-t})g.Box(x,y0,z,x+t,y0+hh,z+t,we);g.Box(x,y0+hh-t,cz-hw,x+t,y0+hh,cz+hw,we);if(Q==0)for(int z=cz-hw;z<cz+hw;z+=3){Rod(g,x+s,y0+hh-1,z,x+s*d,y0,z,0.5,0.5,we);}}});int art=Oben0(0);if(art==6)Dachgut1(6,cx-(int)X(8),cz-(int)(fz+W1+X(2)),cx+(int)X(8),cz,yd+V(4,2,1,1));Tafel1(cx,cz-(int)(fz+X(1.6))-W1-X(2.2)-V(4,2,1,1),B(3.4),Lang.L("STADIUM","СТАДИОН"),12);Vorplatz(2,46,(cz-fz-X(1.6)-W1-X(3))/(double)U/kx);
  }
  /// <summary>A vault over a hall: its beams, its ends of glass; ridge along x.</summary>
  void Tonne(Mass m,double hoch,byte c,double ueber){int y=m.Y1;Do(3,()=>g.Box(m.x0+m.th,y-Slab,m.z0+m.th,m.x1-m.th,y,m.z1-m.th,0));double hz=(m.z1-m.z0)/2.0,cz=(m.z0+m.z1)/2.0;int H=B(hoch);double Bo(int z){double u=(z+0.5-cz)/hz;return H*Sqrt(Max(0,1-u*u*0.96));}int o=B(ueber),th=V(6,3,1,1);Flaeche(m.x0-o,m.z0,m.x1+o,m.z1,(x,z)=>y+V(3,2,1,1)+(int)Bo(z),th,c,T);Do(1,()=>{for(int z=m.z0;z<m.z1;z++)foreach(int x in new[]{m.x0,m.x1-V(4,2,1,1)})g.Box(x,y-Slab,z,x+V(4,2,1,1),y+(int)Bo(z),z+1,Q<3&&z%B(1.6)<V(2,1,1,1)?F:G);foreach(int z in new[]{m.z0,m.z1-V(4,2,1,1)})for(int x=m.x0;x<m.x1;x++)g.Box(x,y-Slab,z,x+1,y+(int)Bo(z)+1,z+V(4,2,1,1),Q<3&&x%B(1.6)<V(2,1,1,1)?F:G);});if(Q<2)Do(5,()=>{if(roomsK>2)return;for(int x=m.x0+B(2);x<m.x1-B(1);x+=B(3.4))for(int z=m.z0+m.th;z<m.z1-m.th;z++){int t=y+(int)Bo(z)-th;g.Box(x,t-V(7,4,1,1),z,x+V(3,2,1,1),t+1,z+1,F);}});most=Max(most,y+H+B(3));}
  void Eishalle()
  {
   int y=Slab;var m=Bx(0,6,36,30,y,"6.4",0,0,"-");var f=Bx(4,0,32,6,y,St1("4.2 3.6"),S2,0,"Y");Tonne(m,5.2,R,0.8);Flachdach(f,0.5,Oben0(1));Vorhang(f,0,0,9,0.03,0.97,1.8);foreach(int s in new[]{1,3})Reihe(f,s,2,"s1.8:0.8:2.5");foreach(int s in new[]{1,2,3})Reihe(m,s,6,s==2?"h3.6:4:5.4":"- h3:4:5.4 h3:4:5.4");Do(4,()=>{Eingang(g.At(X(18),f.ys[0]-Slab,f.z0),4);Schiebetor(g.At(X(18),0,f.z0),f.ys[0],3,V(5,3,1,1));});Treppenhaus(f,32,6,1,"T");Grund(f,"x22(z3.8(x10.5(C,x14.5(T,Y)),c),xa-0.1(F,ze(Q,k)))","x12(O,x20(D,xa-0.1(L,ze(Q,k))))");Do(5,()=>{for(int s=1;s<4;s++){var w=Of(m,s);int n=m.Long(s),k=Max(2,n/X(6));for(int i=0;i<=k;i++){int x=Clamp(Edge(n,k,i)-V(3,2,1,1),0,n-V(6,3,1,1));w.Box(x,0,-V(7,4,1,1),x+V(6,3,1,1),m.Y1+B(0.2),0,F);}}});
   // the ice behind its boards, seats on both long sides, benches for the teams
   int y0=m.ys[0],ix0=X(5),ix1=X(31),iz0=X(12),iz1=X(24);double rc=X(3);double Rand0(int x,int z){double qx=Abs(x+0.5-(ix0+ix1)/2.0)-(ix1-ix0)/2.0+rc,qz=Abs(z+0.5-(iz0+iz1)/2.0)-(iz1-iz0)/2.0+rc;return(qx>0&&qz>0?Sqrt(qx*qx+qz*qz):Max(qx,qz))-rc;}Do(6,()=>{if(Q>1||roomsK>2)return;byte eis=Ma("PaintWhite"),rt=Ma("PaintRed"),bl=Ma("PaintBlue");for(int x=ix0-3;x<ix1+3;x++)for(int z=iz0-3;z<iz1+3;z++){double d=Rand0(x,z);if(d>2)continue;int mx0=(ix0+ix1)/2;if(d<=0){double kr=Sqrt(Sq(x+0.5-mx0)+Sq(z+0.5-(iz0+iz1)/2.0));bool l0=Abs(x+0.5-mx0)<Vd(2,1.1,1,1),l1=Abs(Abs(x+0.5-mx0)-X(4))<Vd(2,1.1,1,1),l2=Abs(Abs(x+0.5-mx0)-X(11))<1;bool ring=Abs(kr-X(2))<1;foreach(int a1 in new[]{-1,1})foreach(int b1 in new[]{-1,1})ring|=Abs(Sqrt(Sq(x+0.5-mx0-a1*X(7.6))+Sq(z+0.5-(iz0+iz1)/2.0-b1*X(3)))-X(1.7))<1;g.Set(x,y0-1,z,l1||Abs(kr-X(2))<1?bl:l0||l2||ring?rt:eis);}else{bool tor=Abs(x-mx0+X(8))<B(0.7)&&z<iz0+3;if(tor)continue;g.Box(x,y0,z,x+1,y0+B(1.05),z+1,eis);g.Box(x,y0+V(2,1,0,0),z,x+1,y0+V(4,2,1,1),z+1,Ma("PaintYellow"));if(d>1)g.Box(x,y0+B(1.05),z,x+1,y0+B(1.9),z+1,G);}}foreach(int s in new[]{-1,1}){int x=(ix0+ix1)/2+s*X(11),z=(iz0+iz1)/2,hw=B(0.9),hh=B(1.2);foreach(int zz in new[]{z-hw,z+hw-1})g.Box(x,y0,zz,x+1,y0+hh,zz+1,rt);g.Box(x,y0+hh-1,z-hw,x+1,y0+hh,z+hw,rt);for(int zz=z-hw;zz<z+hw;zz+=2)g.Box(x+s*B(0.6),y0,zz,x+s*B(0.6)+1,y0+hh-1,zz+1,L);}foreach(double d in new[]{0,1.2})ways.Add(((ix0+ix1)/2-X(8),iz0-B(d),y0));});
   Sitze(X(4),X(25.4),X(32),m.z1-m.th,y0,0,V(7,4,1,1),glow);Sitze(X(12),m.z0+m.th+B(1.5),X(32),X(10.8),y0,2,V(6,3,1,1),glow);Do(6,()=>{if(Q>1||roomsK>2)return;int c=X(18),hw=B(1);g.Box(c-hw,y0,f.z1-f.th,c+hw,y0+B(2.5),m.z0+m.th,0);foreach(double d in new[]{-1.2,0,0.9})ways.Add((c,m.z0+B(d),y0));if(roomsK>0)return;int x1=m.x1-m.th;g.Box(x1-2,y0+B(3.6),X(15),x1,y0+B(5.6),X(21),k4);for(int z=X(15.4);z<X(20.6);z++)for(int yy=y0+B(3.9);yy<y0+B(5.3);yy++)if(Hash01(z/3,yy/3,8)<0.45)g.Set(x1-3,yy,z,(yy/3)%3==0?glow:Lt);});Tafel1(X(18),f.z0,f.Y1-B(0.2),Lang.L("ICE ARENA","ЛЁД"),8);Vorplatz(0,36,0);
  }
  void Bad()
  {
   // one great wave of timber over the water, walls of glass; low rooms for changing in front
   int y=Slab;var m=Bx(0,6,32,25,y,"5",0,0,"-");var f=Bx(2,0,30,6,y,"3.8",S,0,"Y");Flachdach(f,0.4,Oben0(2));foreach(int s in new[]{1,2,3})Vorhang(m,s,0,0,0.01,0.99,2,false);Do(3,()=>g.Box(m.x0+m.th,m.Y1-Slab,m.z0+m.th,m.x1-m.th,m.Y1,m.z1-m.th,0));double We(int x){double t=(x-m.x0)/(double)(m.x1-m.x0);return B(3.2)*(0.55+0.45*Sin(t*2.6*PI+0.6))+B(1.6)*t;}Do(1,()=>{for(int x=m.x0;x<m.x1;x++)foreach(int z in new[]{m.z0,m.z1-V(3,2,1,1)})g.Box(x,m.Y1-Slab,z,x+1,m.Y1+(int)We(x)+1,z+V(3,2,1,1),z==m.z0&&false?S:Q<3&&x%B(2)<V(2,1,1,1)?F:G);foreach(int x in new[]{m.x0,m.x1-V(3,2,1,1)})for(int z=m.z0;z<m.z1;z++)g.Box(x,m.Y1-Slab,z,x+V(3,2,1,1),m.Y1+(int)We(x)+1,z+1,Q<3&&z%B(2)<V(2,1,1,1)?F:G);});Flaeche(m.x0-B(1.2),m.z0-B(0.4),m.x1+B(1.2),m.z1+B(1.4),(x,z)=>m.Y1+V(7,4,1,1)+(int)We(x),V(5,3,1,1),R,T);Do(5,()=>{if(Q>1||roomsK>2)return;for(int z=m.z0+B(1.4);z<m.z1;z+=B(2.8))for(int x=m.x0;x<m.x1;x++){int t=m.Y1+V(7,4,1,1)+(int)We(x)-V(5,3,1,1);g.Box(x,t-V(9,5,1,1),z,x+1,t+1,z+V(4,2,1,1),S2);}});most=Max(most,m.Y1+B(7));
   Reihe(f,0,7,"- b3:1.8:2.6 - j2.8:0:3");foreach(int s in new[]{1,3})Reihe(f,s,2,"h1.8:1.9:2.6");Grund(f,"x9(z3(T,C),x13(C,x19(Y,x25(C,z3(T,C)))))");
   // the big basin with lanes, a small one, a slide in a tube, starting blocks
   int y0=m.ys[0];Do(6,()=>{if(Q>1||roomsK>2)return;byte ti=Ma("Chalk"),bl=Ma("PaintBlue"),wa=Wa;int up=V(7,4,1,1);void Becken(double xa,double za,double xb,double zb,int lanes){int a0=X(xa),b0=X(za),a1=X(xb),b1=X(zb),r=V(6,3,1,1);g.Box(a0-r,y0,b0-r,a1+r,y0+up,b1+r,ti);g.Box(a0,y0,b0,a1,y0+up,b1,0);g.Box(a0,y0-1,b0,a1,y0+up-V(2,1,0,0),b1,wa);for(int i=1;i<lanes;i++){int z=b0+(b1-b0)*i/lanes;for(int x=a0;x<a1;x++)g.Set(x,y0+up-V(2,1,1,1),z,x/V(6,3,1,1)%2==0?glow:L);}if(lanes>1)for(int i=0;i<lanes;i++){int z=b0+(b1-b0)*(2*i+1)/(2*lanes);g.Box(a0-r-B(0.5),y0+up,z-B(0.28),a0-r+V(4,2,1,1),y0+up+B(0.45),z+B(0.28),L);g.Box(a0-r-B(0.5),y0,z-B(0.28),a0-r,y0+up,z+B(0.28),ti);}}Becken(4.4,9.4,22.4,17.6,5);Becken(4.4,20,11,23,1);if(kx>0.8){int cx=X(27),cz=X(18.6);double r=B(2.1);int ht=B(4.4);byte rk=Ma("PaintYellow");Drum(g,cx,cz,y0,y0+ht,Vd(5,2.6,1,1),0,0,F);int ks=ht/V(4,2,1,1),f=B(1.5);for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5)),q=1.35-Atan2(x+0.5,z+0.5);if(d<B(0.3)||d>B(1.5))continue;if(q<0)q+=2*PI;for(;;q+=2*PI){int i=ks-1-(int)(q/0.42);if(i<0)break;int top=y0+(i+1)*V(4,2,1,1);g.Box(cx+x,Max(y0,top-V(3,2,1,1)),cz+z,cx+x+1,top,cz+z+1,ti);if(d>B(1.5)-1.2&&i<ks-1){g.Box(cx+x,top,cz+z,cx+x+1,top+V(14,7,1,1),cz+z+1,G);}}}foreach(double q in new[]{0.03,0.3,0.6,0.85}){double an=q*2*PI*1.6+1.2;int yy=(int)(y0+ht*(1-q)+B(0.5)*q-B(0.45));Rod(g,cx,yy,cz,cx+Sin(an)*r,yy,cz+Cos(an)*r,1,1,F);}int n=V(900,450,1,1),kk=V(30,15,1,1);for(int i=0;i<n;i++){double q=i/(double)n,an=q*2*PI*1.6+1.2,yy=y0+ht*(1-q)+B(0.5)*q;double px=cx+Sin(an)*r,pz=cz+Cos(an)*r;for(int k=0;k<=kk;k++){double b=k*PI/kk;g.Set((int)Floor(px+Sin(an)*Cos(b)*B(0.5)),(int)(yy-Sin(b)*B(0.45)),(int)Floor(pz+Cos(an)*Cos(b)*B(0.5)),rk);}}}Eingang(g.At(X(16),y0-Slab,m.z0-1),1);foreach(double x in new[]{11,21}){int c=X(x),hw=B(0.75);g.Box(c-hw,y0,f.z1-f.th,c+hw,y0+B(2.3),m.z0+m.th,0);foreach(double d in new[]{-1,0,0.9})ways.Add((c,m.z0+B(d),y0));}if(roomsK>0)return;for(double x=24.4;x<31;x+=1.5){var w=g.At(X(x),0,m.z0+m.th+1);if(Frei(w,-B(0.5),B(0.5),0,B(1.9),y0,B(0.9)))Stell(w,0,y0,"liege",B(3),false,1);}foreach(double x in new[]{1.6,30.2})Stell(g.At(X(x),0,X(12),x<5?3:1),0,y0,"palme",B(3),false,1);});Tafel1(X(16),f.z0,f.Y1-B(0.4),Lang.L("AQUA","АКВА"),4.4);Vorplatz(0,32,0);
  }
  void Falten()
  {
   // five floors pushed to and fro, wrapped in one skin of folded glass with a net of steel
   var pl=new[]{(3.0,3.0,21.0,18.0),(0.6,1.0,19.0,17.0),(4.0,0.0,23.4,16.0),(2.0,3.4,20.0,19.4),(5.0,2.0,21.6,17.4),(4.0,4.0,18.6,16.4)};int n=Clamp(Zahl(5),2,5),y0=V(5,3,1,1),hh=Max(B(3.6),(int)Round(B(4.6)*ky)),yt=y0+n*hh;most=yt+B(6);(double a,double b,double c,double d)Um(int yy){double q=Clamp((yy-y0)/(double)hh,0,n);int i=Min(n-1,(int)q);double t=q-i;t=t<0.32?0:(t-0.32)/0.68;var(a0,b0,c0,d0)=pl[i];var(a1,b1,c1,d1)=pl[i+1];return(X(1)*(a0+(a1-a0)*t),X(1)*(b0+(b1-b0)*t),X(1)*(c0+(c1-c0)*t),X(1)*(d0+(d1-d0)*t));}
   void Netz(int von,bool putzen){for(int yy=von;yy<yt;yy++){var(a0,b0,c0,d0)=Um(yy);var(a1,b1,c1,d1)=Um(yy+1);int x0=(int)Round(a0),z0=(int)Round(b0),x1=(int)Round(c0),z1=(int)Round(d0),k=(yy-y0)%hh;bool boden=k>=hh-Slab;if(putzen){g.Box(-B(2),yy,-B(2),x0,yy+1,B(30),0);g.Box(x1,yy,-B(2),X(30),yy+1,B(30),0);g.Box(x0,yy,-B(2),x1,yy+1,z0,0);g.Box(x0,yy,z1,x1,yy+1,B(30),0);}else if(boden)g.Box(x0,yy,z0,x1,yy+1,z1,yy>=yt-Slab?R:Fl);for(int s=0;s<4;s++){int t=1+(int)Ceiling(Abs(s==0?b1-b0:s==1?a1-a0:s==2?d1-d0:c1-c0));var w=Face(g,x0,z0,x1,z1,s);int len=s%2==0?x1-x0:z1-z0;for(int x=0;x<len;x++){double st=Q<2?1.5*U:6,u=x+0.5-len/2.0,v=yy;bool rib=Q==3?x==0||x==len-1:x<V(2,1,1,1)||x>=len-V(2,1,1,1)||Abs(Wrap((u+v)/st))*st<Vd(0.75,0.5,0.5,0.5)||Abs(Wrap((u-v)/st))*st<Vd(0.75,0.5,0.5,0.5);w.Box(x,yy,0,x+1,yy+1,boden?1:t,rib?F:G);}}}}Do(1,()=>{g.Box(X(3),0,X(3),X(21),y0,X(18),P);Netz(y0,false);});Do(2,()=>{var(a0,b0,c0,d0)=pl[n];Shell(g,X(a0),X(b0),X(c0),X(d0),yt,yt+B(0.6),V(4,2,1,1),F);});{var(a0,b0,c0,d0)=pl[n];int art=Oben0(1);if(art>0)Aufsatz(X(a0)+B(0.4),X(b0)+B(0.4),X(c0)-B(0.4),X(d0)-B(0.4),yt,art);}
   Do(4,()=>{int c=X(12),zp=X(3)-B(1.4),hw=B(1.5),hd=B(2.7),t=V(3,2,1,1),zi=X(3)+V(3,2,1,1);g.Box(c-hw-t,0,zp,c+hw+t,y0,zi,P);g.Box(c-hw-t,y0,zp,c+hw+t,y0+hd+t,zi,F);g.Box(c-hw,y0,zp-1,c+hw,y0+hd,zi,0);Eingang(g.At(c,y0-Slab,zp),5);Schiebetor(g.At(c,0,zp),y0,2.4,t);});var ke=Ker(X(12),X(12.4),0,kx<0.85?"Ts":"sTs");Do(6,()=>Geschosse(new List<Kern>{ke},L,(i,k)=>i==0?"ze(Y,xa(F,xb(k,T)))":i==k-1?"ze(R,xa(D,xb(k,T)))":i%2==1?"R":"ze(R,xa(R,xb(k,B)))"));Do(6,()=>{if(Q<2)Netz(y0+B(3),true);});Tafel1(X(12),X(3)-B(1.4),y0+B(2.95),Lang.L("LIBRARY","БИБЛИОТЕКА"),7);Vorplatz(3,21,2.4);
  }
  void Ring0()
  {
   // a ring of glass with white eaves at every floor, a garden in its middle, rooms on both sides of a corridor that never ends
   int cx=X(20.6),cz=X(20.6),n=Zahl(3),y0=V(5,3,1,1),hh=Max(B(3),(int)Round(B(3.6)*ky)),th=V(3,2,1,1),yt=y0+n*hh;double ra=X(19.4);int vk=(int)Sqrt(Sq(X(13.9))-Sq(B(2.35)))+V(2,1,1,1);double ri=Min(X(9),vk-Kd-B(0.1));int far=(int)ra+B(2);most=yt+B(6);double nk=48;Do(1,()=>{for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>ra+B(1.2))continue;if(d<ri-B(1.2))continue;double an=(Atan2(x+0.5,-z-0.5)/(2*PI)+1)*nk;bool post=Q<3&&Abs(an-Round(an))*2*PI*d/nk<Vd(1.4,0.8,0.6,0.5);bool drin0=d<=ra&&d>=ri;for(int i=0;i<=n;i++){int y=y0+i*hh;if(drin0){g.Box(cx+x,i==0?0:y-Slab,cz+z,cx+x+1,y,cz+z+1,i==0?P:i==n?R:Fl);if(i<n&&(d>ra-th||d<ri+th))g.Box(cx+x,y,cz+z,cx+x+1,y+hh-Slab,cz+z+1,post?F:(d>ra-1-0.01||d<ri+1||Q>1)&&(d>ra-1.01||d<ri+1.01||Q>1)?G:(byte)0);}if(i>0&&(d>ra-1||d<ri+1))g.Box(cx+x,y-V(6,3,1,1),cz+z,cx+x+1,y,cz+z+1,T);}}});
   int zg=cz-(int)ra;Do(4,()=>{foreach(int s in new[]{0,2}){var w=g.At(cx,0,cz+(s==0?-1:1)*(int)ra,s);Eingang(w,3);Schiebetor(w,y0,2.8,V(9,5,2,1));}foreach(int s in new[]{0,2}){var w=g.At(cx,0,cz+(s==0?-1:1)*(int)ri,s+2);Eingang(w,3);Schiebetor(w,y0,2.4,V(9,5,2,1));}});double um=2*PI*(ra-th)/kx/U;var ks=new List<Kern>{Ker(cx+vk-Kd/2,cz,3,"Ts"),Ker(cx-vk+Kd/2,cz,1,"Ts")};string Z(double v)=>Z1(v);double r1=13.9,r2=r1+Max(1.9,1.55/kx),an0=-2.3*kx*U/(ra-th);string Ni(int k,string a,string b)=>Nische(ks[k],PI/2+k*PI,X(r1)-B(0.2),an0,ra-th,a,b);Do(6,()=>Geschosse(ks,L,(i,m)=>{string r=$"z{Z(r1)}({Ni(0, "r4.6(O)", Ni(1, "r4.6(O)", "r4.6(O)"))},z{Z(r2)}(c,r4.6(O)))";double q=um/2;return i==0?$"x4.6(Y,x{Z(q)}(z{Z(r1)}({Ni(0, "r5(D)", "r5(D)")},z{Z(r2)}(c,r5(O))),x{Z(q + 4.6)}(Y,z{Z(r1)}({Ni(1, "r5(F)", "r5(F)")},z{Z(r2)}(c,r5(L))))))":i==1?$"z{Z(r1)}(r5.6(P),z{Z(r2)}(c,r4.6(O)))":r;},(i,m)=>new[]{new Blatt{ox=cx,oz=cz,r=ra-th,an=an0,x0=0,x1=2*PI*(ra-th),z0=ri+th,z1=ra-th}}));
   int art=Oben0(2);if(art>0)Do(7,()=>{if(art!=2){if(art==3){byte gr=Ma("DaubGreen"),g2=Ma("PaintGreen");int p=V(4,3,2,2);for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d<ra-B(0.6)&&d>ri+B(0.6))g.Box(cx+x,yt,cz+z,cx+x+1,yt+V(3,2,1,1),cz+z+1,Hash01((x+9999)/p,(z+9999)/p,3)<0.4?g2:gr);}}return;}byte b0=Ma("Shale"),b1=Ma("PaintBlue");for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));if(d>ra-B(1)||d<ri+B(1))continue;double an=(Atan2(x+0.5,-z-0.5)/(2*PI)+1)*60,e=Abs(an-Round(an))*2*PI*d/60,q=(d-ri)/B(1.5);if(e<Vd(2,1.2,0.6,0.5)||q-Floor(q)<0.14&&Q<3)continue;g.Box(cx+x,yt,cz+z,cx+x+1,yt+V(3,2,1,1),cz+z+1,Q<2&&(int)(d*2)%V(12,6,3,3)==0?M:((int)Floor(an)+(int)q)%2==0?b0:b1);}});if(art>3||art==1){if(art==4||art==5)Dachgut1(art,cx-X(4),cz+(int)ri,cx+X(4),cz+(int)ra,yt);else Aufsatz(cx-X(4),cz+(int)ri+B(0.6),cx+X(4),cz+(int)ra-B(1.4),yt,art);}
   if(ground==3)for(int i=0;i<5;i++){double an=i*2*PI/5;Baum1(20.6+Sin(an)*5,20.6+Cos(an)*5,5.4);}Tafel1(cx,zg-B(1.2)+V(4,2,1,1),y0+hh,"LOOP",6);Vorplatz(6,35,0);
  }
  void Klinik()
  {
   // a slab with wards along a corridor, a low block with the entrance and the ambulances before it; a red cross, a landing place on the roof
   int y=Slab,n=Zahl(5);var l=new List<string>{"4.2"};for(int i=1;i<n;i++)l.Add("3.5");var m=Bx(0,9,34,21,y,string.Join(" ",l),0,0,"O");var v=Bx(5,0,29,9,y,"4.2",S2,0,"Y");Flachdach(m,0.8,Oben0(4),(17,15));Flachdach(v,0.5,3);foreach(int s in new[]{0,2})Reihe(m,s,10,s==0?"b2.6:0.9:2.5 -":"b2.6:0.9:2.5","b2.6:0.8:2.5");foreach(int s in new[]{1,3})Reihe(m,s,3,"- s1.6:0.2:2.6 -");Do(5,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int k=m.Long(s);for(int i=1;i<m.N;i++)w.Box(0,m.ys[i]-V(3,2,1,1),-V(1,1,0,0),k,m.ys[i],0,S2);}});Vorhang(v,0,0,0,0.2,0.8,1.7,false);Reihe(v,1,2,"s2.4:0.8:2.6");Reihe(v,3,2,"j3.4:0:3.1 -");
   Do(4,()=>{Eingang(g.At(X(17),v.ys[0]-Slab,v.z0),5);Schiebetor(g.At(X(17),0,v.z0),v.ys[0],3,V(5,3,1,1));});Platte(12,-3.4,22,0,y+B(3.5),0.4,T,L);foreach(double x in new[]{12.8,21.2})Pfosten(x,-2.8,0,y+B(3.1),0.14,F);Platte(29,0.6,33.6,5.4,y+B(3.8),0.4,glow,L);Pfosten(33,1.2,0,y+B(3.4),0.14,F);Pfosten(33,4.8,0,y+B(3.4),0.14,F);
   Treppenhaus(m,17,21,0,"sTs");Grund(v,"z5.6(x11(F,x23(Y,I)),x9(T,x25(c,U)))");Pforte(m,v,17);Grund(m,"z13.6(r4.4(U),ze(c,xa(r4.4(O),xb(k,x26(T,x30(Q,K))))))","z13.6(r4.8(w),ze(c,xa(x4(T,r4.8(w)),xb(k,x25(D,r4.4(w))))))","z13.6(r4.8(w),ze(c,xa(r4.4(w),xb(k,x25(T,r4.4(w))))))");Do(5,()=>{if(Q>2){g.Box(X(3)-1,m.Y1-4,m.z0-1,X(3)+1,m.Y1,m.z0,glow);return;}int c=X(2.2)+B(1),yy=m.Y1-B(2.6),a0=B(0.32),a1=B(1);g.Box(c-a1-V(4,2,1,1),yy-V(4,2,1,1),m.z0-V(2,1,1,1),c+a1+V(4,2,1,1),yy+2*a1+V(4,2,1,1),m.z0,L);g.Box(c-a0,yy,m.z0-V(3,2,2,2),c+a0,yy+2*a1,m.z0,glow);g.Box(c-a1,yy+a1-a0,m.z0-V(3,2,2,2),c+a1,yy+a1+a0,m.z0,glow);});Tafel1(X(17),X(-3.4),y+B(3.5),Lang.L("CLINIC","КЛИНИКА"),5);if(ground>0)Auto1(31.4,3,0,0,2,2);Vorplatz(0,34,-3.4);
  }
  void Parkhaus()
  {
   // open decks joined by ramps along the back, walls to the breast, a tower with the stairs and a lift
   int n=Zahl(4),y0=V(4,2,1,1),hh=Max(B(2.9),(int)Round(B(3.1)*ky)),W0=X(32),L0=X(19),th=V(5,3,1,1),rb=X(4.4),zr=L0-rb,yt=y0+(n-1)*hh;most=yt+B(6);int ra0=X(5),ra1=X(27);byte we=Ma("PaintWhite");Do(1,()=>{g.Box(0,0,0,W0,y0,L0,P);for(int i=1;i<n;i++){int y=y0+i*hh;g.Box(0,y-th,0,W0,y,zr,S);g.Box(0,y-th,zr,ra0,y,L0,S);g.Box(ra1,y-th,zr,W0,y,L0,S);for(int x=ra0;x<ra1;x++){double t=(x-ra0+0.5)/(ra1-ra0);int yy=y-hh+(int)Round(t*hh);g.Box(x,yy-th,zr,x+1,yy,L0,S2);foreach(int z in new[]{zr,L0-V(3,2,1,1)})if(Q<3)g.Box(x,yy,z,x+1,yy+B(0.55),z+V(3,2,1,1),S);}}});
   // posts, rails of the bright colour, lines for the cars
   Do(5,()=>{int nx=6,t=V(4,2,1,1);for(int i=0;i<=nx;i++)for(int j=0;j<3;j++){int x=Clamp(Edge(W0,nx,i),t,W0-t),z=j==0?t:j==1?zr-B(0.3)-t:L0-t;g.Box(x-t,0,z-t,x+t,yt,z+t,S);}for(int i=1;i<n;i++){int y=y0+i*hh,h=V(15,8,4,2),b=V(3,2,1,1);for(int s=0;s<4;s++){var w=Face(g,0,0,W0,L0,s);int k=s%2==0?W0:L0;w.Box(0,y-th-V(2,1,0,0),0,k,y+h,b,s==2&&Q<3?S:S);if(Q<3)w.Box(0,y+h-V(3,2,1,1),-V(1,1,0,0),k,y+h,b,glow);}if(i==n-1){g.Box(ra0,y,zr-b,ra1-B(0.5),y+h,zr,S);g.Box(ra0-b,y,zr-b,ra0,y+h,L0,S);}}g.Box(X(4),0,0,X(11),y0,V(3,2,1,1),P);if(Q<3)for(int i=0;i<n;i++){int y=y0+i*hh-1;for(int x=B(0.4);x<W0;x+=B(2.6)){if(i==0&&x>X(3)&&x<X(12))continue;g.Box(x,y,B(0.4),x+V(2,1,1,1),y+1,B(4.8),we);g.Box(x,y,zr-B(5),x+V(2,1,1,1),y+1,zr-B(0.6),we);}}});
   // the way in with its bars and a box for tickets
   Do(5,()=>{if(Q>2)return;foreach(double x in new[]{5.4,9.6}){int c=X(x);g.Box(c-V(3,2,1,1),y0,B(0.8),c+V(3,2,1,1),y0+B(1.1),B(1.2),glow);int l=B(2.4),s=x<7?1:-1;for(int i=0;i<l;i++)g.Box(c+s*i,y0+B(0.95),B(0.95),c+s*i+1,y0+B(0.95)+V(2,1,1,1),B(0.95)+V(2,1,1,1),i/V(8,4,2,2)%2==0?Ma("PaintRed"):we);}g.Box(X(7.5)-B(0.6),y0,B(0.4),X(7.5)+B(0.6),y0+B(2.3),B(2),G);g.Box(X(7.5)-B(0.7),y0+B(2.3),B(0.3),X(7.5)+B(0.7),y0+B(2.45),B(2.1),T);});for(int i=0;i<n;i++)for(int j=0;j<12;j++)for(int k=0;k<2;k++)if(Hash01(i*13+j,k*7+seed,5)<(i==0?0.75:0.62-i*0.12)){double px=(0.4+1.3+j*2.6)/kx,pz=k==0?2.7/kx:(zr/(double)U-2.9)/kx;if(px>32-3.4/kx||k==1&&(px<5.2+0.8/kx||px>27-0.8/kx)||i==0&&k==0&&px>2.6&&px<12.6)continue;if(L0<B(17)&&k==1)continue;Auto1(px,pz,y0+i*hh,k==0?2:0,i*5+j*3+k+seed,(j+k)%5==0?2:0);}
   var t0=Bx(32,4,37.4,11.4,0,string.Join(" ",Array.ConvertAll(new int[n],q=>Z1(hh/(double)U/ky))),S2,0,"-");Flachdach(t0,0.5,0);Vorhang(t0,0,0,9,0.1,0.9,1.6,false);Do(6,()=>{if(Q>1||roomsK>2)return;var ke=Ker(t0.x0+t0.th+Kd/2+B(0.1),(t0.z0+t0.z1)/2+B(0.8),0,"T");});{int zz=X(5.4);var kt=Treppenhaus(t0,35,11.4,0,"T");Do(6,()=>{if(Q>1||roomsK>2)return;for(int i=0;i<n;i++){int y=Max(y0+i*hh,t0.ys[i]),za=t0.z0+t0.th,zb=Min(kt.z0,za+B(1.8));g.Box(W0-V(4,3,2,2),y,za,t0.x0+t0.th+1,y+B(2.3),zb,0);for(int x=W0-V(4,3,2,2);x<t0.x0+t0.th+1;x++)for(int z=za;z<zb;z++)if(g.Get(x,y-1,z)==0)g.Set(x,y-1,z,S);foreach(double d in new[]{-1.2,0,0.9})ways.Add((W0+B(d),(za+zb)/2,y));}});}Do(4,()=>{var w=Of(t0,0);int c=t0.Long(0)/2;w.Box(c-B(0.7),t0.ys[0],-1,c+B(0.7),t0.ys[0]+B(2.3),t0.th,0);Way(w,c,t0.ys[0]);});Do(5,()=>{int c=(t0.x0+t0.x1)/2,yy=t0.Y1-B(2.6),k=V(4,2,1,1);if(Q>2||sign=="-")return;var rows=Letters("P");int len=rows[0].Length;g.Box(c-len*k/2-2*k,yy-k,t0.z0-1,c+len*k/2+2*k,yy+8*k,t0.z0,Ma("PaintBlue"));for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')g.Box(c+len*k/2-(i+1)*k,yy+(6-r)*k,t0.z0-2,c+len*k/2-i*k,yy+(7-r)*k,t0.z0-1,L);});Vorplatz(0,32,0);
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
  sealed class Mass{public int wand=-1,x0,z0,x1,z1,th,skin,low,no;public int[]ys;public byte wall,wall2;public string use="",loft;public(int x0,int z0,int x1,int z1)?hole;public(int x0,int z0,int[,]lo,int[,]hi)?feld;public Mass hint,vorn,aus;public bool eins,ridgeX;public bool Auf=>loft=="o"||loft=="v";public bool hollow=true,flat=true,bare,aufs,haupt;public int rund;public double rr,mx,mz;public Func<int,double,double>prof;public double Weit(int x,int z)=>Off(x+0.5-mx,z+0.5-mz,rund>1?rund:0);public bool Ist(int x,int z)=>rund>0?Weit(x,z)<=rr:x>=x0&&x<x1&&z>=z0&&z<z1;public Func<int,int,int>roof;public int N=>ys.Length-1;public int Y0=>ys[0];public int Y1=>ys[ys.Length-1];public int Long(int s)=>s%2==0?x1-x0:z1-z0;public bool In(int x,int z)=>rund>0?Weit(x,z)<rr-th:x>=x0+th&&z>=z0+th&&x<x1-th&&z<z1-th;}
  readonly List<Mass>all=new List<Mass>();
  bool bare0;int Slab=>V(4,2,1,1);int Wall0=>V(8,4,2,1);
  Mass Bx(double x0,double z0,double x1,double z1,int y,string st,byte wall=0,int sk=-1,string use="",int th=0)
  {
   var q=st.Split(' ');var m=new Mass{x0=X(x0),z0=X(z0),x1=X(x1),z1=X(z1),low=y,th=th>0?th:Wall0,wall=wall>0?wall:S,skin=sk<0?skin:sk,use=use,no=all.Count,bare=bare0,ys=new int[q.Length+1]};m.wall2=m.wall==S2?S:S2;if(m.x1-m.x0<2*m.th+1)m.x1=m.x0+2*m.th+1;if(m.z1-m.z0<2*m.th+1)m.z1=m.z0+2*m.th+1;m.ys[0]=y+(y==0?Slab:0);for(int i=0;i<q.Length;i++)m.ys[i+1]=(i==0?y:m.ys[i])+Max(B(2.2),(int)Round(Num(q[i])*ky*U));all.Add(m);
   Do(1,()=>{g.Box(m.x0,m.low,m.z0,m.x1,m.Y1,m.z1,0);Shell(g,m.x0,m.z0,m.x1,m.z1,m.low,m.Y1,m.th,m.wall);for(int i=0;i<=m.N;i++)if(i==0||i==m.N||!m.bare)g.Box(m.x0+(i==m.N?0:m.th),m.ys[i]-Slab,m.z0+(i==m.N?0:m.th),m.x1-(i==m.N?0:m.th),m.ys[i],m.z1-(i==m.N?0:m.th),i==m.N?m.wall:Fl);});Do(3,()=>{for(int s=0;s<4;s++)Haut(Of(m,s),m.Long(s),m.low,m,s);});return m;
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
    
    case 4:Spots(w,n,y0,y1,c,V(8,4,2,1),V(4,2,1,1),0.22,c2,c3);break;
    
    case 6:Spots(w,n,y0,y1,c,V(8,4,2,1),V(8,4,1,1),0.42,c2,c3);break;
    case 7:
     {int ch=V(8,4,2,1),l=V(16,8,4,2);if(Q>1){Spots(w,n,y0,y1,c,l/2,1,0.3,c2,c3);break;}for(int y=y0;y<y1;y++){int r=(y-y0)/ch;if((y-y0)%ch==0&&y>y0){Row(y,1,1,0);continue;}for(int x=(r&1)*l/2;x<n;x+=l)if(x>0&&Is(x,y))w.Set(x,y,0,0);}break;}
    case 8:
     {int p=V(8,4,2,1);for(int y=y0;y<y1;y++){int k=(y-y0)%p,r=(y-y0)/p;if(Q==3){if((r&1)==1)Row(y,1,1,c2);continue;}if(Q==2){if(k==0)Row(y,1,1,c2);}else if(k==0||k==p-1)Row(y,1,k==0?2:1,0);else if(Q==0&&k==p/2)Row(y,1,1,c2);if(Q<3&&(r+s)%2==0&&y<m.Y1&&k>0&&k<p-V(1,1,0,0))foreach(int e in new[]{0,n}){int o=V(6,3,1,1);w.Where(e==0?-1:n,1,out int gx,out int gz);if(Inside(m,gx-shift,gz,y)||w.Get(e==0?0:n-1,y,2<m.th?2:0)==0)continue;w.Box(e==0?-o:n,y,1,e==0?0:n+o,y+1,V(7,3,2,1),Q<2&&k==1?c2:c);}}break;}
    case 10:{int p=V(5,3,2,2),l=V(5,3,2,2);for(int y=y0;y<y1;y++){int r=(y-y0)/p,k=(y-y0)%p;if(Q<2&&k==0){Row(y,1,1,0);continue;}for(int x=0;x<n;x++)if(Is(x,y)){int i=(x+(r&1)*l/2)/l;if(Q==0&&(x+(r&1)*l/2)%l==0)w.Set(x,y,0,0);else if(Hash01(i,r,5+s)<0.24)w.Set(x,y,0,c2);else if(Q>1&&k==0&&(i&1)==0)w.Set(x,y,0,c2);}}break;}
    
    case 12:
     {int st=V(1,1,1,1);for(int x=0;x<n;x+=st)for(int y=y0;y<y1;y+=st)if(Is(x,y)){double u=(x+s*700+m.no*90)/(double)U,v=(y-y0)/(double)U,q=Wave(u/1.9,v/1.4,21)*0.62+Wave(u/0.55,v/0.5,22)*0.24+Hash01(x+s*999,y,23)*0.1+Max(0,0.34-v*0.3);if(q>0.74)w.Set(x,y,0,m.wall2);else if(q>0.655)w.Set(x,y,0,c2);}break;}
    
    
    case 15:{int p=V(3,2,2,2);for(int y=y0;y<y1;y++){if(Q<2&&(y-y0)%(p*4)==0){Row(y,1,1,c2);continue;}if(Q==0&&(y-y0)%24==12)for(int x=12;x<n-4;x+=24)for(int i=0;i<2;i++)if(Is(x+i,y))w.Box(x+i,y,0,x+i+1,y+2,1,0);if(Q>0&&(y-y0)%V(24,12,6,4)==V(12,6,3,2))for(int x=V(12,6,3,2);x<n-1;x+=V(24,12,6,4))if(Is(x,y))w.Set(x,y,0,c3);}break;}
    
    
   }
  }
  void Spots(Pen w,int n,int y0,int y1,byte c,int sw,int h,double part,byte c2,byte c3){sw=Max(1,sw);h=Max(1,h);for(int j=0;y0+j*h<y1;j++)for(int i=-1;i*sw<n;i++){w.Where(0,0,out int wx,out int wz);double q=Hash01(i+wx,j,wz*3+11);if(q>part)continue;byte b=q<part/2?c2:c3;int x0=i*sw+(j&1)*sw/2;for(int x=Max(0,x0);x<Min(n,x0+sw);x++)for(int y=y0+j*h;y<Min(y1,y0+j*h+h);y++)if(w.Get(x,y,0)==c)w.Set(x,y,0,b);}}
  static int Edge(int n,int k,int i)=>2*i>k?n-Edge(n,k,k-i):2*i==k?n/2:(int)Round(i*n/(double)k);
  // ---- what is in the walls, told in words from left to right: a letter and a width in blocks ("w1.4"), "." free room, "w1.4*3" as many as fit with a step of three blocks, ":1:2.4" sill and head
  // w window, W tall window, g glass wall, r ribbon, h high window, n slit, o round, a arched, A open arch, d door, D two leaves, e door with side lights, G garage, B barn door, L loft door, q shop window, p panel of the second stone, v slats, c niche, u opening, x wall ----
  List<(char k,int a,int b,string o)>Words(string spec,int n)
  {
   double kw=kx<1?Max(0.75,kx):1+(kx-1)*0.35;var t=new List<string>(spec.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries));if(t.Count>0){if(t[0][0]!='.'&&t[0].IndexOf('*')<0)t.Insert(0,".");if(t[^1][0]!='.'&&t[^1].IndexOf('*')<0)t.Add(".");}double Wd(string s){int e=1;while(e<s.Length&&(char.IsDigit(s[e])||s[e]=='.'))e++;return e>1?Num(s.Substring(1,e-1)):1;}
   double Ww(string s)=>"dDjq".IndexOf(s[0])>=0?Max(Wd(s)*kw,Min(Wd(s),1)):Wd(s)*kw;// a door never gets too narrow for a player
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
   int n=x1-x0,th=m.th;double lo=0,hi=9;switch(k){case 'w':lo=0.95;hi=2.35;break;case 'W':lo=0.35;hi=2.6;break;case 'r':lo=1.1;hi=2.3;break;case 'h':lo=1.75;hi=2.5;break;case 'n':lo=0.4;hi=9;break;case 'o':lo=1.2;hi=2.4;break;case 'a':lo=0.8;hi=2.6;break;case 'A':hi=2.7;break;case 'd':case 'D':case 'e':hi=2.25;break;case 'G':hi=2.4;break;case 'B':hi=3;break;case 'L':lo=0.1;hi=2;break;case 'q':lo=0.5;hi=2.6;break;case 'u':hi=2.4;break;case 'c':lo=0.6;hi=2.2;break;case 'g':case 'j':case 'k':hi=2.9;break;case 'b':lo=0.9;hi=2.3;break;case 's':lo=0.7;hi=2.6;break;case 'l':lo=0.4;hi=2.6;break;}
   if(opt!=""){var q=opt.Split(':');if(q[0]!="")lo=Num(q[0]);if(q.Length>1&&q[1]!="")hi=Num(q[1]);}bool door="dDeGBuA".IndexOf(k)>=0;int ya=y+B(lo),yb=Min(y+h-V(4,2,1,1),y+B(hi));if(k=='p'||k=='v'||k=='x'){ya=y;yb=y+h;}if(yb-ya<V(6,3,2,1))yb=Min(y+h,ya+V(6,3,2,1));if(k=='x'||yb<=ya)return;if(Zu(w,x0,x1,ya,Max(ya+1,yb-(yb-ya)/5),m.rund>0?Min(th,V(3,2,1,1)):th))return;if(more!=null&&more(w,m,k,x0,x1,y,h,ya,yb,no,lev))return;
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
     
     
     case 6:{int p=V(6,4,2,2),k=x%p;w.Box(x,y,0,x+1,y+V(2,1,0,0),V(4,2,1,1),T);w.Box(x,y+h-V(3,2,1,1),0,x+1,y+h,V(4,2,1,1),T);if(post||k<p/2){int bh=h-V(5,3,1,1);for(int i=0;i<bh;i++){bool fat=Q==0&&!post&&(i<1||i>2&&i<7);if(Q==0&&!post&&k==0&&!fat)continue;w.Box(x,y+V(2,1,0,0)+i,0,x+1,y+V(3,2,1,1)+i,post?V(4,2,1,1):V(3,1,1,1),T);}}break;}
     
     
     case 9:if(post)w.Box(x,y,0,x+1,y+h,t,c);w.Box(x,y+h-t,0,x+1,y+h,t,c);w.Box(x,y+h/2,0,x+1,y+h/2+1,1,c);break;
     
     default:{w.Box(x,y+h-V(2,1,1,1),0,x+1,y+h,t,c);if(Q<2)w.Box(x,y+V(2,1,0,0),0,x+1,y+V(3,2,0,0),t,c);if(post)w.Box(x,y,0,x+1,y+h,t,c);else if(x%V(4,3,2,3)==0)w.Box(x,y,0,x+1,y+h,1,c);break;}
    }
   }
  }
  void Post(double x,double z,int y0,int y1,double wide,byte c,bool round=false,int phase=5){int cx=X(x),cz=X(z);Do(phase,()=>Post1(cx,cz,y0,y1,wide,c,round));}
  void Post1(int cx,int cz,int y0,int y1,double wide,byte c,bool round){int n=Max(1,B(wide));if(round&&n>2){Drum(g,cx,cz,y0,y1,n/2.0,0,0,c);return;}int a0=cx-n/2,b0=cz-n/2;g.Box(a0,y0,b0,a0+n,y1,b0+n,c);}
  readonly List<(int x0,int x1,int z0,int z1,int y)>gates=new List<(int,int,int,int,int)>();
  int Hoch(int x,int z){int y=most;while(y>0&&g.Get(x,y-1,z)==0)y--;return y;}
  int most=1;
  // ---- inside: stairs, partitions, furniture; only at the scales where one sees it ----
  readonly List<(int x,int z,int y)>ways=new List<(int,int,int)>();
  void Way(Pen w,int x,int y){foreach(int z in new[]{-B(0.6),B(0.4),B(1.2)}){w.Where(x,z,out int wx,out int wz);ways.Add((wx,wz,w.Level+y));}}
  bool Frei(Pen w,int x0,int x1,int z0,int z1,int y,int h,bool back=false)
  {
   int st=V(4,2,1,1),s2=V(2,1,1,1);for(int x=x0;x<x1+s2;x+=s2)for(int z=z0;z<z1+s2;z+=s2){int xx=Min(x,x1-1),zz=Min(z,z1-1);if(w.Get(xx,y-1,zz)==0)return false;for(int i=1;i<h;i+=st)if(w.Get(xx,y+i,zz)!=0)return false;}
   w.Where((x0+x1)/2,(z0+z1)/2,out int cx,out int cz);if(raumK!=null&&!raumK(cx,cz))return false;int far=Max(x1-x0,z1-z0)/2+B(1);foreach(var(x,z,yy)in ways)if(Abs(yy-y-w.Level)<B(1.5)&&Abs(x-cx)<far&&Abs(z-cz)<far){w.Where(x0,z0,out int ax,out int az);w.Where(x1-1,z1-1,out int bx,out int bz);int e=B(offenK?0.9:0.6);if(x>Min(ax,bx)-e&&x<Max(ax,bx)+e&&z>Min(az,bz)-e&&z<Max(az,bz)+e)return false;}
   foreach(var l in new[]{steps,leitern})foreach(var q in l)if(Abs(q.y-y-w.Level)<B(1.5)){w.Where(x0,z0,out int ax,out int az);w.Where(x1-1,z1-1,out int bx,out int bz);if(Max(ax,bx)>=q.x0&&Min(ax,bx)<=q.x1&&Max(az,bz)>=q.z0&&Min(az,bz)<=q.z1)return false;}
   if(back)for(int x=x0;x<x1+st;x+=st)for(int i=B(1.1);i<h;i+=st){byte b=w.Get(Min(x,x1-1),y+i,z0-1);if(b==0||b==G||b==Lt||b==F&&G!=0)return false;}return true;
  }
  bool Stell(Pen w,int c,int y,string id,int h,bool check=true,int turnSeed=0)
  {
   if(offenK&&"gemaelde2 gemaelde3 schirm karte spiegel".Contains(id))return false;string line=null;foreach(var s in Stock)if(s.StartsWith(id+"|"))line=s;var f=line.Split('|');var size=f[1].Split(' ');double k=U/16.0;int n=(int)Ceiling(int.Parse(size[0])*k),d=(int)Ceiling(int.Parse(size[1])*k),tall=Min(h,(int)Ceiling(int.Parse(size[2])*k));if(check&&!Frei(w,c-n/2,c-n/2+n,0,d,y,tall,!offenK))return false;
   foreach(var p in f[2].Split(';')){var q=p.Split(' ');int I(int i)=>int.Parse(q[i]);int x0=c+(int)Floor(I(0)*k),x1=Max(x0+1,c+(int)Round(I(3)*k)),y0=(int)Floor(I(1)*k),y1=Min(h,Max(y0+1,(int)Round(I(4)*k))),z0=(int)Floor(I(2)*k),z1=Max(z0+1,(int)Round(I(5)*k));if(y1<=y0)continue;char m=q[6][0];if(m=='N'){int st=V(3,2,1,1);for(int x=x0;x<x1;x++)for(int yy=y0;yy<y1;yy++)if((x-x0)%st==0||(y1-1-yy)%st==0)w.Set(x,y+yy,z0,Ma("PaintGreen"));continue;}if(m=='B'||m=='X'){int st=m=='B'?V(2,1,1,1):V(5,3,1,1);for(int x=x0;x<x1;x+=st){double r=Hash01(x+y0*7,y+turnSeed,seed);if(r<0.14)continue;w.Box(x,y+y0,z0,Min(x1,x+st-(m=='X'?1:0)),y+y1-(int)(r*V(4,2,1,1)),z1,Stoff("cdorhwt"[(int)(Hash01(x,y0+y,9+turnSeed)*7)]));}continue;}w.Box(x0,y+y0,z0,x1,y+y1,z1,Stoff(m));}return true;
  }
  byte Stoff(char c){switch(c){case 'c':return C;case 'd':return C2;case 'w':return W2;case 'W':return W;case 'h':return Ma("Plaster");case 'k':return M;case 's':return Ma("Steel");case 't':return P;case 'g':return G;case 'y':return Lt;case 'a':return Wa;case 'n':return Ma("PaintGreen");case 'o':return Ma("DaubOrange");case 'r':return Ma("TileRed");case 'j':return Ma("DaubTan");case '2':return S2;case 'u':return Ma("Bronze");case 'b':return glow;default:return 0;}}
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
   if(pick.s<0||best>50&&art<2){if(art>0||pick.s<0)return null;}
   // the hole above reaches as far back as a body on the way up needs it for its head
   var p=Face(g,x0,z0,x1,z1,pick.s);int fill=Zu(p,0,-1);if(fill>B(0.9))fill=0;for(int i=1-body;i<len;i++){int at=pick.dir==0?pick.a+i:pick.a+len-1-i;if(Hoch(i))p.Box(at,yb-Slab-V(6,3,0,0),0,at+1,yb,wd,0);}
   for(int i=0;i<len;i++){int k=pick.dir==0?i/run:(len-1-i)/run,y=ya+(k+1)*rise;if(art==2){int xx=pick.a+i;Sprosse(p,xx,ya,Min(y,yb),wd);int far=pick.dir==0?i:len-1-i;if(Hoch(far))for(int v=0;v<V(16,8,4,2);v++)if((v>=V(14,7,3,1)||far==len-1||!Hoch(far-1))&&p.Get(xx,yb+v,wd)==0)p.Set(xx,yb+v,wd,W);continue;}p.Box(pick.a+i,Max(ya,y-2*rise),0,pick.a+i+1,Min(y,yb),wd,W2);if(fill>0)p.Box(pick.a+i,Max(ya,y-2*rise),-fill,pick.a+i+1,Min(y,yb-Slab),0,W2);if(i%V(8,4,2,1)==0)p.Box(pick.a+i,Min(y,yb),wd-V(2,1,1,1),pick.a+i+V(2,1,1,1),Min(y,yb)+V(14,7,3,2),wd,W);p.Box(pick.a+i,Min(y,yb)+V(14,7,3,2),wd-V(2,1,1,1),pick.a+i+1,Min(y,yb)+V(16,8,4,2),wd,W);}
   int free=wd+B(0.9),foot0=pick.dir==0?pick.a-ft:pick.a+len,top0=pick.dir==0?pick.a+len:pick.a-ft;(int,int,int,int)Rec(int a0,int a1){p.Where(a0,0,out int ax,out int az);p.Where(a1-1,free-1,out int bx,out int bz);return(Min(ax,bx),Min(az,bz),Max(ax,bx),Max(az,bz));}void Leave(int a0,int a1,int y){var(ax,az,bx,bz)=Rec(a0,a1);steps.Add((ax,az,bx,bz,y));}
   p.Where(pick.a,0,out int lax,out int laz);p.Where(pick.a+len-1,wd-1,out int lbx,out int lbz);(art==2?leitern:fluege).Add((Min(lax,lbx),Min(laz,lbz),Max(lax,lbx),Max(laz,lbz),ya));if(art==2)fluege.Add(leitern[leitern.Count-1]);Leave(foot0,foot0+ft,ya);Leave(top0,top0+ft,yb);var(ux,uz,vx,vz)=Rec(Min(top0,pick.a),Max(top0+ft,pick.a+len));upper.Add(Eck(ux,uz,vx,vz));(ux,uz,vx,vz)=Rec(Min(foot0,pick.a),Max(foot0+ft,pick.a+len));return Eck(ux,uz,vx,vz);
  }
  void Sprosse(Pen p,int x,int ya,int y,int wd){int t=V(2,1,1,1);p.Box(x,y-t,0,x+1,y,wd,W2);foreach(int e in new[]{0,wd-t})p.Box(x,Max(ya,y-V(13,7,3,2)),e,x+1,y,e+t,W);}
  bool Platz(Pen w,int x0,int x1,int z0,int z1,int y,bool floor=true){int st=V(4,2,1,1),s2=V(2,1,1,1),h=B(1.9);for(int x=x0;x<x1+s2;x+=s2)for(int z=z0;z<z1+s2;z+=s2){int xx=Min(x,x1-1),zz=Min(z,z1-1);if(floor&&w.Get(xx,y-1,zz)==0)return false;for(int i=0;i<h+st;i+=st)if(w.Get(xx,y+Min(i,h-1),zz)!=0)return false;}return true;}
  readonly List<int>hoeher=new List<int>();
  Mass wer;
  readonly List<(int x,int z,int r,double an,int f,int y)>spindel=new List<(int,int,int,double,int,int)>();
  (int,int,int,int)Eck(int ax,int az,int bx,int bz){int o=shift;return(Min(ax,bx)-o,Min(az,bz),Max(ax,bx)+1-o,Max(az,bz)+1);}
  int shift;
  int shiftX(bool ax)=>ax?shift:0;
  readonly List<(int x0,int z0,int x1,int z1,int y)>steps=new List<(int,int,int,int,int)>(),leitern=new List<(int,int,int,int,int)>(),fluege=new List<(int,int,int,int,int)>();
  void Rooms()
  {
   if(Q>1||roomsK>2)return;var stay=new Dictionary<int,List<(int,int,int,int)>>();List<(int,int,int,int)>At(Mass m,int i){int k=m.no*100+i;if(!stay.TryGetValue(k,out var l))stay[k]=l=new List<(int,int,int,int)>();return l;}
   for(int i=0;i<all.Count;i++)for(int j=i+1;j<all.Count;j++)Pass(all[i],all[j]);
   // one staircase serves all the parts of a house that are joined by doors on that storey: the widest part has it
   var oben=new HashSet<(Mass,int)>();void Oben(Mass p,int i){if(oben.Add((p,i)))foreach(var(a,ia,b,ib)in tueren){if(a==p&&ia==i)Oben(b,ib);if(b==p&&ib==i)Oben(a,ia);}}double Gr0(Mass p)=>(p.haupt?1e6:1)*(p.x1-p.x0)*(double)(p.z1-p.z0)*(p.N>1?1:0.01)-p.no*0.001;var folge=new List<Mass>(all);folge.Sort((p,q)=>p.low!=q.low?p.low.CompareTo(q.low):Gr0(q).CompareTo(Gr0(p)));
   foreach(var q0 in prunk){At(q0.m,q0.i).Add(q0.r);At(q0.m,q0.i+1).Add(q0.r);Oben(q0.m,q0.i+1);}foreach(var m in folge){if(!m.hollow||m.use=="-"||m.use=="")continue;int t=m.th;wer=m;for(int i=0;i+1<m.N;i++){if(oben.Contains((m,i+1)))continue;hoeher.Clear();for(int j=i+2;j<m.N;j++)hoeher.Add(m.ys[j]);if(m.rund>0)foreach(var o in all)if(o!=m&&o.hollow&&o.low==m.Y1&&o.use!="-"&&o.use!="")hoeher.Add(o.ys[0]);var r=Auf(m,i,At(m,i+1))??Auf(m,i,At(m,i+1),2);if(r!=null){At(m,i).Add(r.Value);Oben(m,i+1);}}hoeher.Clear();wer=null;foreach(var o in all)if(o!=m&&o.hollow&&o.low==m.Y1&&o.use!="-"&&o.use!=""&&!oben.Contains((o,0))){int x0=Max(m.x0+t,o.x0+o.th),x1=Min(m.x1-t,o.x1-o.th),z0=Max(m.z0+t,o.z0+o.th),z1=Min(m.z1-t,o.z1-o.th);Enge(m,o,ref x0,ref z0,ref x1,ref z1);if(Max(x1-x0,z1-z0)<B(2)||Min(x1-x0,z1-z0)<B(1.5)||At(m,99).Count>0)continue;(int,int,int,int)?r=null;if(Max(x1-x0,z1-z0)<B(3.2)||Min(x1-x0,z1-z0)<B(2)){r=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);if(r!=null){At(m,m.N-1).Add(r.Value);At(m,99).Add(r.Value);Oben(o,0);}continue;}if(kx<0.95&&(x1-x0)*(double)(z1-z0)<20*U*U)r=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,1)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2);r??=Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand)??Aufgang(x0,z0,x1,z1,m.ys[m.N-1],o.ys[0],At(o,0),m,o.wand,2)??Not1(m,o,At(o,0));if(r!=null){At(m,m.N-1).Add(r.Value);At(m,99).Add(r.Value);Oben(o,0);}}}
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
   wer=null;if(roomsK>1)return;dach.InsertRange(0,all);foreach(var m in dach){if(!m.hollow||m.use=="-"||m.use=="")continue;int u=0;for(int i=0;i<m.N;i++){if(Geplant(m,i))continue;double area=(m.x1-m.x0)*(double)(m.z1-m.z0)/U/U;bool one="SEBVFYMAJIRQGWCN".IndexOf(m.use[Min(u,m.use.Length-1)])>=0;int n=one||m.rund>0?1:Clamp((int)Round(area/34),1,4);var l=new List<(int x0,int z0,int x1,int z1)>{(m.x0+m.th,m.z0+m.th,m.x1-m.th,m.z1-m.th)};Teile(m,i,l,n,At(m,i));char[]ks;int bad,tiny;for(int more=0;;more++){ks=new char[l.Count];bad=tiny=-1;for(int q=0;q<l.Count;q++){int v=u+q;ks[q]=m.use[v<m.use.Length?v:m.use.Length-1-(v-m.use.Length)%Max(1,Min(2,m.use.Length))];if(ks[q]=='W')bad=q;double Gr(int e)=>(l[e].x1-l[e].x0)*(double)(l[e].z1-l[e].z0);if("GSAH".IndexOf(ks[q])<0&&!At(m,i).Exists(e=>e.Item1<l[q].x1&&e.Item3>l[q].x0&&e.Item2<l[q].z1&&e.Item4>l[q].z0)&&(tiny<0||Gr(q)<Gr(tiny)))tiny=q;}if(more>0||bad<0||tiny>=0||l.Count==1)break;Teile(m,i,l,l.Count+1,At(m,i));}if(bad>=0&&l.Count==1)ks[0]='B';else if(bad>=0&&tiny>=0)(ks[bad],ks[tiny])=(ks[tiny],ks[bad]);else if(bad>=0)ks[bad]='O';int at0=u;foreach(var r in l){char k=ks[u-at0];int ri=m.rund>0?(int)(m.rr*0.15):0;offenK=ri>0;if(inside)Stellen(r.x0+ri,r.z0+ri,r.x1-ri,r.z1-ri,m.ys[i],m.ys[i+1]-Slab-m.ys[i],k,u*7+m.no);offenK=false;u++;}}}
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
  void Pass(Mass p,Mass q){if(p.rund==0&&q.rund==0)Pass0(p,q);}void Pass0(Mass p,Mass q)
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
  void Kugel(double x,double z,double r0)=>Ding(x,z,0,r0*0.6,r0*0.6,r0*2,p=>{double q=Max(1,B(r0));for(int a=(int)-q;a<q;a++)for(int b=0;b<2*q-V(2,1,0,0);b++)for(int c=(int)-q;c<q;c++)if(Sq(a+0.5)+Sq(b+V(2,1,0,0)+0.5-q)+Sq(c+0.5)<=q*q+0.4)p.Set(a,b,c,P);});
  readonly List<(int x0,int z0,int x1,int z1)>pools=new List<(int,int,int,int)>();
  void Becken(double x0,double z0,double x1,double z1,int y=-1){if(y<0)y=Slab;pools.Add((X(x0),X(z0),X(x1),X(z1)));Do(1,()=>{int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1),e=V(4,2,1,1),dp=Min(y,B(0.7));g.Box(ax-e,Max(0,y-dp),az-e,bx+e,y,bz+e,P2);g.Box(ax,y-dp+(y>dp||dp>1?1:0),az,bx,y,bz,0);g.Box(ax,y-dp+(dp>1?1:0),az,bx,Max(y-dp+1,y-V(2,1,0,0)),bz,Wa);if(dp>1)g.Box(ax,y-dp,az,bx,y-dp+1,bz,Ma("PaintTeal"));if(Q<2)for(int s=0;s<2;s++){int xx=ax+B(0.4)+s*B(0.7);g.Box(xx,y-V(3,1,0,0),bz-1,xx+V(2,1,0,0),y+V(9,5,0,0),bz+1,Ma("Steel"));}});}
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
  void Eingang(Pen w,double deep=4){for(double z=-0.6;z<deep;z+=0.8){w.Where(0,B(z),out int x,out int zz);ways.Add((x,zz,w.Level+Slab));}}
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
   home.S.TryGetBounds(out int ax,out _,out int az,out int bx,out _,out int bz);mx=ax-1-shift;mz=az-1;karte=new byte[bx-ax+3,bz-az+3];var q=new Stack<(int,int)>();int y1=py+V(5,3,1,1),y2=py+B(1.2),yc=py+ph;void Go(int x,int z){int i=x-mx,j=z-mz;if(i<0||j<0||i>=karte.GetLength(0)||j>=karte.GetLength(1)||karte[i,j]!=0)return;if(g.Get(x,py-1,z)==0||g.Get(x,y1,z)!=0||g.Get(x,y2,z)!=0)return;int up=y2+1;while(up<yc+B(22)&&g.Get(x,up,z)==0)up++;if(up>=yc+B(22))return;karte[i,j]=1;q.Push((x,z));}
   for(int r=0,voll=0;r<B(9)&&voll<B(3);r++){for(int i=-r;i<=r&&q.Count==0;i++)foreach(var(x,z)in new[]{(sx+i,sz-r),(sx+i,sz+r),(sx-r,sz+i),(sx+r,sz+i)})Go(x,z);while(q.Count>0){voll++;var(x,z)=q.Pop();Go(x+1,z);Go(x-1,z);Go(x,z+1);Go(x,z-1);}}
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
   var on=new bool[n];for(int i=0;i<n;i++)on[i]=raeume[i].k=='c'||raeume[i].k=='S'&&b.Eben&&ways.Exists(q=>Abs(q.y-py)<3&&q.x-shift>raeume[i].x0&&q.x-shift<raeume[i].x1&&q.z>raeume[i].z0&&q.z<raeume[i].z1&&Kt(q.x-shift,q.z)==1);if(!Array.Exists(on,q=>q))for(int i=0;i<n;i++)on[i]=raeume[i].k=='h';if(!Array.Exists(on,q=>q)&&n>0)Beginn(on);bool Open(char p,char q)=>"cPYMAIJFNo".IndexOf(p)>=0&&"cPYMAIJFNo".IndexOf(q)>=0||p=='V'&&q=='V';var doors=new List<(int e,bool wide)>();
   // corridors nobody gets to are nooks with a door of their own
   var lauf=Gaenge(b,edge.FindAll(q=>!Open(raeume[q.i].k,raeume[q.j].k)));if(lauf!=null)foreach(var r in raeume)if(r.k=='c'){int got=0,sum=0;double st=b.Eben?2:1.4;for(double v=r.z0;v<Min(r.z1,r.z0+60*U);v+=st)for(double u=r.x0;u<r.x1;u+=st*b.Weit(v)){var(x,z)=b.P(u,v);if(Kt(x,z)!=1)continue;sum++;if(lauf[x-mx,z-mz])got++;}if(got*4<sum){on[raeume.IndexOf(r)]=false;r.k='Q';}}if(!Array.Exists(on,q=>q))Beginn(on);
   // what stands in the way of a door at c in this wall, both sides
   double Weg(int e,double c,double dw){var q=edge[e];double sum=0,k=q.ax?1:b.Weit(q.at),t=w1+1;foreach(double s in new[]{-0.42,0,0.42})foreach(int d in new[]{-1,1})foreach(double o in new[]{0.3,0.75}){double u=q.ax?q.at+d*(t/2+o*U)*b.Weit(c):c+s*dw*k,v=q.ax?c+s*dw:q.at+d*(t/2+o*U);var(x,z)=b.P(u,v);var side=((q.ax?raeume[q.i].x0:raeume[q.i].z0)>q.at-2)==d>0?raeume[q.i]:raeume[q.j];if(Kt(x,z)!=1||lauf!=null&&"cPYM".IndexOf(side.k)>=0&&!lauf[x-mx,z-mz])sum+=o<0.5?9:3;}return sum;}
   var eng=new double[edge.Count];for(int e=0;e<edge.Count;e++){var q=edge[e];char p1=raeume[q.i].k,p2=raeume[q.j].k;if(Open(p1,p2)||p1=='h'&&p2=='h')continue;double k=q.ax?1:b.Weit(q.at),least=1e9;for(double c=q.lo+(B(0.5)+1)*k;c<=q.hi-(B(0.5)+1)*k&&least>0;c+=V(3,2,1,1)*k)least=Min(least,Weg(e,c,B(1)));eng[e]=least>1e8?Weg(e,(q.lo+q.hi)/2,B(1)):least;}
   for(int pass=0;pass<3;pass++)for(;;){double top=0;int pick=-1,who=0;for(int e=0;e<edge.Count;e++){var q=edge[e];if(on[q.i]==on[q.j]||pass<2&&eng[e]>8)continue;int i=on[q.i]?q.j:q.i,j=on[q.i]?q.i:q.j;double len=(q.hi-q.lo)/(q.ax?1:b.Weit(q.at));bool hc=raeume[i].k=='h'&&raeume[j].k=='c';if(len<B(Open(raeume[i].k,raeume[j].k)||raeume[i].k=='h'&&raeume[j].k=='h'?0.8:hc?1:pass>0?1.1:1.35))continue;double v=Lust(raeume[i].k,raeume[j].k)*10+Min(3,len/U);if(pass==2&&v<10&&raeume[i].k=='h'&&"LBKHZ".IndexOf(raeume[j].k)>=0)v+=10;if(v>top+1e-9&&v>=10){top=v;pick=e;who=i;}}if(pick<0)break;on[who]=true;if(pass==2&&eng[pick]>8&&raeume[who].k=='h')raeume[who].k='c';raeume[who].to=edge[pick].i==who?edge[pick].j:edge[pick].i;char a1=raeume[who].k,a2=raeume[raeume[who].to].k;if(!Open(a1,a2))doors.Add((pick,a1=='K'&&a2=='L'||"ma".IndexOf(a1)>=0||"ma".IndexOf(a2)>=0||a1=='h'&&a2=='h'&&!(raeume[who].gang&&raeume[raeume[who].to].gang)));}
   foreach(var r in raeume)if(r.k=='Y'&&b.Eben)for(double v=r.z0;v<r.z1;v+=B(0.8))ways.Add(((int)((r.x0+r.x1)/2)+shift,(int)v,py));// the way through a lobby
   // the border between a lobby and its corridor stays free
   foreach(var q in edge)if(Open(raeume[q.i].k,raeume[q.j].k)&&(raeume[q.i].k=='Y'?raeume[q.j].k=='c':raeume[q.j].k=='Y'&&raeume[q.i].k=='c')){double st=B(1.3)*(q.ax?1:b.Weit(q.at));for(double c=q.lo+st/2;c<q.hi;c+=st){var(x,z)=b.P(q.ax?q.at:c,q.ax?c:q.at);if(Kt(x,z)==1)ways.Add((x+shift,z,py));}}
   foreach(var(i,j,ax,at,lo,hi)in edge){char p=raeume[i].k,q=raeume[j].k;if(Open(p,q)||p=='h'&&q=='h'&&!(raeume[i].gang&&raeume[j].gang))continue;bool gang=p=='c'||q=='c'||p=='P'||q=='P'||p=='Y'||q=='Y';int t=gang||p=='h'&&q=='h'?w1:w2;Strich(ax,at,lo-t/2.0,hi+t/2.0,t,p=='V'||q=='V'||glasig&&gang&&"ODRSEBL".IndexOf(p=='c'||p=='P'||p=='Y'?q:p)>=0?(byte)4:(byte)2);}
   foreach(var(e,wide)in doors)
   {
    var(i,j,ax,at,lo,hi)=edge[e];double k=ax?1:b.Weit(at),len=(hi-lo)/k,dw=wide?Min(len-B(0.4),B(2.4)):B(b.Eben?1:1.3),m=(lo+hi)/2,t=w1+1;if(dw<B(0.8))continue;var from=raeume[i].to==j?raeume[j]:raeume[i];double fc=ax?(from.z0+Min(from.z1,from.z0+from.far))/2:(from.x0+from.x1)/2,want=len<B(2.4)||wide?m:fc<m?lo+(dw/2+B(0.45))*k:hi-(dw/2+B(0.45))*k,best=1e9,pos=m;
    for(double c=lo+(dw/2+1)*k;c<=hi-(dw/2+1)*k;c+=V(2,1,1,1)*k){var(hx,hz)=b.P(ax?at:c,ax?c:at);double cost=Abs(c-want)/U,near=5;foreach(var q in fuss)if(Abs(q.y-py)<3)near=Min(near,Sqrt(Sq(q.x-hx)+Sq(q.z-hz))/U);if(near<5)cost=cost*0.1+near;cost+=Weg(e,c,dw);if(cost<best){best=cost;pos=c;}}
    Strich(ax,at,pos-dw/2*k,pos+dw/2*k,t,3);if(Q==0&&b.Eben)foreach(double c in new[]{pos-dw/2-1,pos+dw/2})Strich(ax,at,c,c+1,t-1,5);foreach(double d0 in new[]{-0.6,0,0.6}){var side=((ax?raeume[i].x0:raeume[i].z0)>at-2)==d0>0?raeume[i]:raeume[j];double d=side.k=='W'?d0/2:side.k=='K'?d0*0.7:d0;var(x,z)=b.P(ax?at+d*U*b.Weit(pos):pos,ax?pos:at+d*U);ways.Add((x+shift,z,py));}
   }
   int nx=karte.GetLength(0),nz=karte.GetLength(1),yd=Min(py+B(2.15),py+ph);void Col(int x,int z,int ya,int yb,byte c){if(yb<=ya)return;if(g.Get(x,ya,z)==0&&g.Get(x,yb-1,z)==0&&g.Get(x,(ya+yb)/2,z)==0)g.Box(x,ya,z,x+1,yb,z+1,c);else for(int y=ya;y<yb;y++)if(g.Get(x,y,z)==0)g.Set(x,y,z,c);}
   for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){byte m=karte[i,j];if(m<2)continue;int x=i+mx,z=j+mz;if(m==2)Col(x,z,py,Decke(x,z),L);else if(m==5){Col(x,z,py,yd,W2);Col(x,z,yd,Decke(x,z),L);}else{if(m==4){bool bar=((x+z)%B(1.5)+B(1.5))%B(1.5)<V(2,1,1,1);Col(x,z,py,py+V(3,2,1,1),M);Col(x,z,py+V(3,2,1,1),yd,bar?M:G);}Col(x,z,yd,Decke(x,z),m==4?M:L);if(Q==0&&b.Eben&&m==3&&yd<py+ph)g.Set(x,yd,z,W2);}}
   // floors: boards in flats, carpet in offices, stone in halls
   foreach(var r in raeume){byte f=r.k=='c'?Ma("Andesite"):(byte)0;if(f==0)continue;double st=b.Eben?1:0.6;for(double v=r.z0+st/2;v<(b.r>0?Min(r.z1,r.z0+r.far+U):r.z1);v+=st)for(double u=r.x0+st/2;u<r.x1;u+=st*b.Weit(v)){var(x,z)=b.P(u,v);if(Kt(x,z)!=0&&g.Get(x,py-1,z)!=0)g.Set(x,py-1,z,f);}}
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
   if((blatt.Eben?"SEBVFMAYIJRNma":"FM").IndexOf(r.k)>=0)(X0,X1,Z0,Z1)=(fx0,fx1+1,fz0,fz1+1);offenK=!blatt.Eben;var ro=r;raumK=blatt.r>0?(x,z)=>Drin1(ro,x-shift,z):null;Stellen(X0,Z0,X1,Z1,py,ph,r.k,no,into,fx0,fz0);raumK=null;offenK=false;
  }
  void Lampe(int x,int z,int yl){if(g.Get(x,yl,z)!=0&&g.Get(x,yl-B(0.6),z)==0)Drum(g,x+0.5,z+0.5,yl-1,yl,4,0,0,Lt);}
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
  void Innen(Mass m,int lev,string s,int ox=0,int oz=0){if(Q>1||roomsK>1)return;py=m.ys[lev];ph=m.ys[lev+1]-Slab-py;kerne=Schacht(m);wege0=ways.Count;Flut((m.x0+m.x1)/2+ox,(m.z0+m.z1)/2+oz);Sperren();Etage(s,new Blatt{x0=m.x0+m.th,z0=m.z0+m.th,x1=m.x1-m.th,z1=m.z1-m.th},lev);}
  const string Ring="ze(c,zf(xa(c,xb(k,c)),c))";// a corridor round a core
  // ---- plans for the storeys of boxes: a line of text for each, stairs where the plan has room for them ----
  readonly Dictionary<(Mass,int),string>plaene=new Dictionary<(Mass,int),string>();readonly Dictionary<Mass,(double x0,double z0,double x1,double z1)>stiegen=new Dictionary<Mass,(double,double,double,double)>();
  void Grund(Mass m,params string[]s){for(int i=0;i<m.N;i++){string t=s[Min(i,s.Length-1)];if(t!="")plaene[(m,i)]=t;}}
  List<(int x0,int z0,int x1,int z1)>Flure(Mass m,int lev)
  {
   if(lev<0||lev>=m.N||!plaene.TryGetValue((m,lev),out var s)||roomsK>1)return null;py=m.ys[lev];ph=m.ys[lev+1]-Slab-py;kerne=Schacht(m);Flut((m.x0+m.x1)/2,(m.z0+m.z1)/2);blatt=new Blatt{x0=m.x0+m.th,z0=m.z0+m.th,x1=m.x1-m.th,z1=m.z1-m.th};raeume.Clear();int i0=0;Schnitt(s,ref i0,blatt.x0,blatt.z0,blatt.x1,blatt.z1);int e=V(2,1,1,1);var l=new List<(int x0,int z0,int x1,int z1)>();raeume.Sort((p,q)=>{int Rang(char k)=>k=='c'?0:"KIYXAGVSRPQD".IndexOf(k)>=0?1:2;int d=Rang(p.k).CompareTo(Rang(q.k));return d!=0?d:((q.x1-q.x0)*(q.z1-q.z0)).CompareTo((p.x1-p.x0)*(p.z1-p.z0));});foreach(var r in raeume)if("nkV".IndexOf(r.k)<0)l.Add(((int)r.x0+(r.x0>blatt.x0?e:0),(int)r.z0+(r.z0>blatt.z0?e:0),(int)r.x1-(r.x1<blatt.x1?e:0),(int)r.z1-(r.z1<blatt.z1?e:0)));return l;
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
  int Decke(int x,int z){int y=py+ph,far=y+B(2.4);while(y<far&&g.Get(x,y,z)==0)y++;return y<far?y:py+ph;}
  void Sperren(){void Zu(int x,int z){x-=mx;z-=mz;if(x>=0&&z>=0&&x<karte.GetLength(0)&&z<karte.GetLength(1))karte[x,z]=0;}foreach(var q in spindel)if(q.y>py+B(1)&&q.y<py+ph+B(4)&&!spindel.Exists(o=>o.x==q.x&&o.z==q.z&&o.y>py+B(1)&&o.y<q.y))for(int x=-q.r;x<q.r;x++)for(int z=-q.r;z<q.r;z++)if(Sq(x+0.5)+Sq(z+0.5)<q.r*q.r)Zu(q.x+x,q.z+z);foreach(var q in fluege)if(Abs(q.y-py)<3)for(int x=q.x0;x<=q.x1;x++)for(int z=q.z0;z<=q.z1;z++)Zu(x-shift,z);}
  // ---- stairwells with lifts, open halls with galleries, porches ----
  static string Z1(double v)=>v.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture);
  void Blick(double cx,double cz,double r,int y0,int y1,double kup=0)=>Do(6,()=>{if(Q>1||roomsK>2)return;int f=(int)r+3;for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));int px=(int)cx+x,pz=(int)cz+z;if(d<r)g.Box(px,y0,pz,px+1,y1+(int)(kup*Sqrt(1-Sq(d/r))),pz+1,0);else if(d<r+V(3,2,1,1)&&g.Get(px,y0,pz)!=0)g.Box(px,y0-V(2,1,0,0),pz,px+1,y0+1,pz+1,T);}});
  readonly Dictionary<Mass,List<Kern>>schaechte=new Dictionary<Mass,List<Kern>>();
  List<Kern>Schacht(Mass m)=>schaechte.TryGetValue(m,out var l)?l:new List<Kern>();
  Kern Treppenhaus(Mass m,double cx,double cz,int turn,string what)
  {
   int t=V(4,2,1,1),b=t,d=2*t+2*B(1.1)+B(2);foreach(char q in what)b+=t+(q=='T'?B(2.2):B(1.6));int dx=turn%2==0?b:d,dz=turn%2==0?d:b,x0=Clamp(X(cx)-dx/2,m.x0+m.th,Max(m.x0+m.th,m.x1-m.th-dx)),z0=Clamp(X(cz)-dz/2,m.z0+m.th,Max(m.z0+m.th,m.z1-m.th-dz));var k=new Kern{x0=x0,z0=z0,x1=x0+dx,z1=z0+dz,turn=turn,what=what};if(!schaechte.TryGetValue(m,out var l))schaechte[m]=l=new List<Kern>();l.Add(k);if(Q>1||roomsK>2)return k;for(int i=0;i+1<m.N;i++)prunk.Add((m,i,(k.x0,k.z0,k.x1,k.z1)));
   Do(6,()=>{var w=Face(g,k.x0,k.z0,k.x1,k.z1,turn);byte st=Ma("Steel"),ld=Ma("Lead");for(int i=0;i<m.N;i++){int y=m.ys[i],yc=m.ys[i+1]-Slab,yn=i+1<m.N?m.ys[i+1]:yc,at=t;w.Box(0,y,0,b,yn,d,L);foreach(char q in what){int e=at+(q=='T'?B(2.2):B(1.6)),mid=(at+e)/2,dw=B(0.55);if(q=='T'){w.Box(at,y,t,e,yc,d-t,0);w.Box(mid-dw,y,0,mid+dw,y+B(2.2),t,0);if(Q==0)Zarge(w,mid-dw,mid+dw,y,y+B(2.2));if(i+1<m.N)Podest(w.At(at,0,t),0,0,y,yn,false,P,i+2==m.N,true,yn-yc);}else{w.Box(at,i>0?y-Slab:y,t,e,yn,t+B(1.6),0);Lift(w,mid,y,i==0,false,at,e,st,ld);}foreach(double z in new[]{-0.7,-0.2}){w.Where(mid,B(z),out int px,out int pz);ways.Add((px,pz,y));}at=e+t;}}});return k;
  }
  void Lichthof(Mass m,double x0,double z0,double x1,double z1,int lev0,int lev1,bool rund)=>Do(6,()=>{if(Q>1||roomsK>2)return;int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1);foreach(var k in Schacht(m))bz=Min(bz,k.z0-B(1.7));if(bz-az<B(2))return;double cx=(ax+bx)/2.0,cz=(az+bz)/2.0,rx=(bx-ax)/2.0,rz=(bz-az)/2.0;bool In(double x,double z)=>rund?Sq((x-cx)/rx)+Sq((z-cz)/rz)<1:Abs(x-cx)<rx&&Abs(z-cz)<rz;for(int i=lev0;i<=Min(lev1,m.N-1);i++){int y=m.ys[i],rh=V(16,8,4,2);for(int x=ax-3;x<bx+3;x++)for(int z=az-3;z<bz+3;z++){if(In(x+0.5,z+0.5)){g.Box(x,y-Slab-V(2,1,0,0),z,x+1,y,z+1,0);continue;}bool rand=In(x+1.5,z+0.5)||In(x-0.5,z+0.5)||In(x+0.5,z+1.5)||In(x+0.5,z-0.5);if(!rand||g.Get(x,y-1,z)==0)continue;g.Box(x,y-Slab-V(4,2,0,0),z,x+1,y,z+1,T);g.Box(x,y+rh-V(2,1,1,1),z,x+1,y+rh,z+1,M);if((x+z)%V(4,3,1,1)==0)g.Box(x,y,z,x+1,y+rh,z+1,M);else g.Box(x,y,z,x+1,y+V(2,1,1,1),z+1,M);}}});
  readonly List<(Mass m,int i,(int,int,int,int)r)>prunk=new List<(Mass,int,(int,int,int,int))>();
  void Huelle(int cx,int cz,int far,int y0,int y1,Func<double,double,(double d,double s)>f,int th,Func<double,int,byte>look,bool floor,int ledge=0)
  {
   int h=y1-y0;for(int x=-far;x<far;x++)for(int z=-far;z<far;z++){var(d,s)=f(x+0.5,z+0.5);if(d<0)continue;if(d<th){byte was=look(s,0);int from=0;for(int y=1;y<=h;y++){byte c=y<h?look(s,y):(byte)255;if(c==was&&y<h)continue;if(was!=0)g.Box(cx+x,y0+from,cz+z,cx+x+1,y0+y,cz+z+1,was==254?d<1?(byte)0:S:d<1||was!=G&&was!=Lt?was:(byte)0);was=c;from=y;}}if(floor&&(d>=th||d>=1&&g.Get(cx+x,y1-1,cz+z)==0)||ledge>0&&d<ledge&&d>=th)g.Box(cx+x,y1-Slab,cz+z,cx+x+1,y1,cz+z+1,R);if(ledge<0&&d<-ledge&&d>=th)g.Box(cx+x,y0,cz+z,cx+x+1,Min(y1,y0+Slab),cz+z+1,R);}
  }
  static(double,double)Kreis(double x,double z,double r){double d=Sqrt(x*x+z*z);return(r-d,(Atan2(x,-z)+PI)*r);}
  static(double,double)Quadrat(double x,double z,double hx,double hz,double rc,double an){double c=Cos(an),s=Sin(an),u=x*c+z*s,v=-x*s+z*c,qx=Abs(u)-hx+rc,qz=Abs(v)-hz+rc,o=Sqrt(Sq(Max(qx,0))+Sq(Max(qz,0)))+Min(Max(qx,qz),0)-rc;double p=Abs(u)-hx>Abs(v)-hz?(u>0?1:3)*4096+v+hz:(v<0?0:2)*4096+u+hx;return(-o,p);}
  byte Glaswand(double s,int y,double step,double wide,int high,int no,byte post,byte band){double k=s/step,e=(k-Floor(k))*step;if(y<high)return band;if(e<wide)return post;return Pane(no*97+(int)Floor(k));}
  void Dachgut1(int art,int x0,int z0,int x1,int z1,int y1,params(double x,double z)[]core)
  {
   int top=y1;Do(7,()=>
   {
    int cx=(x0+x1)/2,cz=(z0+z1)/2;if(core.Length>0){cx=X(core[0].x);cz=X(core[0].z);}int Y(int x,int z)=>Hoch(x,z);bool Fr0(int a0,int b0,int a1,int b1){int y=Y((a0+a1)/2,(b0+b1)/2);if(y>y1+B(1))return false;for(int x=a0;x<a1;x+=V(6,3,1,1))for(int z=b0;z<b1;z+=V(6,3,1,1))if(x<x0||z<z0||x>=x1||z>=z1||Y(x,z)!=y)return false;return true;}
    void Haus1(double x,double z){int hx=B(2.1),hz=B(1.7),ax=X(x),az=X(z),h=B(2.4);if(!Fr0(ax-hx,az-hz,ax+hx,az+hz)){hx=B(1.2);hz=B(1.2);if(!Fr0(ax-hx,az-hz,ax+hx,az+hz))return;}int y=Y(ax,az);g.Box(ax-hx,y,az-hz,ax+hx,y+h,az+hz,S);g.Box(ax-hx-V(5,3,1,0),y+h,az-hz-V(5,3,1,0),ax+hx+V(5,3,1,0),y+h+V(4,2,1,1),az+hz+V(5,3,1,0),R);g.Box(ax-V(7,4,1,1),y,az-hz,ax+V(7,4,1,1),y+B(1.9),az-hz+1,W2);}
    void Mast(int x,int z,double high,int k){if(x<x0||z<z0||x>=x1||z>=z1)return;int y=Y(x,z),h=B(high);if(y>y1+B(3))return;g.Box(x,y,z,x+1,y+h,z+1,M);if(k==0)for(int i=0;i<V(5,4,2,1);i++){int hw=V(8,4,2,1)-i;if(hw>0)g.Box(x-hw,y+h-V(3,2,1,1)-i*V(4,2,1,1),z,x+hw+1,y+h-V(2,1,0,0)-i*V(4,2,1,1),z+1,M);}else if(k==1&&Q<3){for(int i=0;i<V(9,5,3,1);i++)for(int j=0;j<V(9,5,3,1);j++)if(Sq(i-V(4,2,1,0))+Sq(j-V(4,2,1,0))<V(20,7,3,2))g.Set(x-V(4,2,1,0)+i,y+V(6,3,1,1)+j,z-1,Ma("PaintWhite"));}}
    void Luke(int x,int z){int hw=V(7,4,1,1),h=V(9,5,1,1);if(!Fr0(x-hw-1,z-hw-1,x+hw+1,z+hw+1))return;int y=Y(x,z);g.Box(x-hw,y,z-hw,x+hw,y+h,z+hw,S);g.Box(x-hw-V(2,1,0,0),y+h,z-hw-V(2,1,0,0),x+hw+V(2,1,0,0),y+h+V(3,2,1,1),z+hw+V(2,1,0,0),R);}
    switch(art)
    {
     case 2:if(core.Length>0)foreach(var(x,z)in core)Haus1(x,z);else Haus1(cx/(double)U/kx,cz/(double)U/kx);{int nx=Max(1,(x1-x0)/B(5)),nz=Max(1,(z1-z0)/B(5));for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){int x=x0+(2*i+1)*(x1-x0)/(2*nx),z=z0+(2*j+1)*(z1-z0)/(2*nz);double q=Hash01(i,j,seed+40);if(q<0.62)Luke(x,z);else if(q<0.82)Mast(x,z,2.2,q<0.72?0:1);}}break;
     case 3:{double[]hs={6,3.6,4.6,2.6};for(int i=0;i<4;i++)Mast(cx+(int)((i-1.5)*(x1-x0)/5),cz+(i%2==0?1:-1)*(z1-z0)/6,hs[i],i==3?1:i==0?9:0);break;}
     case 4:{int r=Min(B(4.6),Min(x1-x0,z1-z0)/2-V(4,2,1,0));if(r<B(1.5))break;int y=0;for(int x=-r;x<r;x+=V(4,2,1,1))for(int z=-r;z<r;z+=V(4,2,1,1))y=Max(y,Y(cx+x,cz+z));int st=V(5,3,1,1);y+=B(0.5);foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})for(int yy=y;yy>0&&g.Get(cx+i*r/2,yy-1,cz+j*r/2)==0;yy--)g.Box(cx+i*r/2-1,yy-1,cz+j*r/2-1,cx+i*r/2+1,yy,cz+j*r/2+1,M);Drum(g,cx,cz,y,y+st,r,0,8,P);byte wh=Ma("PaintWhite"),rd=Ma("PaintYellow");for(int x=-r;x<r;x++)for(int z=-r;z<r;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));bool ring=Abs(d-r*0.78)<V(1,1,1,0)*0.9+0.1*(3-Q),hh=Abs(z)<r*0.4&&Abs(Abs(x+0.5)-r*0.26)<Max(0.8,r*0.06)||Abs(z+0.5)<Max(0.8,r*0.06)&&Abs(x+0.5)<r*0.26;if(ring||hh)g.Set(cx+x,y+st-1,cz+z,ring?rd:wh);}break;}
     case 5:{int r=B(1.7),h=B(2.6),lg=B(1.8);int tx=cx,tz=cz;if(!Fr0(tx-r,tz-r,tx+r,tz+r)){tx=x0+(x1-x0)/4;if(!Fr0(tx-r,tz-r,tx+r,tz+r))break;}int y=Y(tx,tz);foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})g.Box(tx+i*r*6/10-V(2,1,0,0),y,tz+j*r*6/10-V(2,1,0,0),tx+i*r*6/10+V(2,1,1,1),y+lg,tz+j*r*6/10+V(2,1,1,1),M);if(Q<3)for(int s=0;s<4;s++){var w=Face(g,tx-r*6/10,tz-r*6/10,tx+r*6/10,tz+r*6/10,s);int n=2*(r*6/10);for(int i=0;i<n;i++){w.Box(i,y+i*lg/n,0,i+1,y+i*lg/n+V(2,2,1,1),1,M);w.Box(n-1-i,y+i*lg/n,0,n-i,y+i*lg/n+V(2,2,1,1),1,M);}}Drum(g,tx,tz,y+lg,y+lg+V(3,2,1,1),r+V(2,1,0,0),0,0,W2);Drum(g,tx,tz,y+lg,y+lg+h,r,0,0,W);if(Q<3)for(int i=1;i<4;i++)Drum(g,tx,tz,y+lg+i*h/4,y+lg+i*h/4+1,r+0.7,1.6,0,M);int ch=B(1);Cap(g,tx,tz,y+lg+h,ch,0,yy=>Max(0.6,(r+V(3,2,1,1))*(1-yy/(double)ch)),3,W2);break;}
     case 6:{string words=sign==""?kind==4||kind==22?"HOTEL":"CITY":sign;var rows=Letters(words);int len=rows[0].Length;if(len==0||Q>2){if(Q>2){int y0=Y(cx,z0+(z1-z0)/5);g.Box(cx-(x1-x0)/3,y0,z0+(z1-z0)/5,cx+(x1-x0)/3,y0+4,z0+(z1-z0)/5+1,C);}break;}int k=Max(1,Min((x1-x0)*9/10/(len+2),B(3.4)/7)),z=z0+V(12,6,2,1),a1=cx+(len*k+1)/2,y=0;for(int x=cx-len*k/2;x<a1;x+=2)y=Max(y,Y(x,z));int leg=B(0.7);for(int x=a1-len*k;x<a1;x+=B(2)){for(int yy=y+leg;yy>0&&g.Get(x,yy-1,z+1)==0;yy--)g.Box(x,yy-1,z+1,x+V(2,1,1,1),yy,z+2,M);}g.Box(a1-len*k,y+leg,z+1,a1,y+leg+1,z+2,M);g.Box(a1-len*k,y+leg+7*k,z+1,a1,y+leg+7*k+1,z+2,M);for(int x=a1-len*k;x<a1;x+=Max(2,B(1)))g.Box(x,y+leg,z+1,x+1,y+leg+7*k,z+2,M);for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')g.Box(a1-(i+1)*k,y+leg+(6-r)*k,z,a1-i*k,y+leg+(7-r)*k,z+1,C);break;}
    }
   });
  }
  // ---- modern buildings: walls of glass, slabs, skylights, escalators, seats in rows, cars ----
  byte glow;int achse1;
  bool Neu(Pen w,Mass m,char k,int x0,int x1,int y,int h,int ya,int yb,int no,int lev)
  {
   int n=x1-x0,th=m.th,d=Min(th-1,V(2,1,0,0)),t=V(2,1,1,1);if(th<2)d=0;void Netz(double step,params int[]rows){if(Q>2)return;int c=Max(1,(int)Round(n/(step*U)));for(int i=0;i<=c;i++){int x=Clamp(x0+Edge(n,c,i)-t/2,x0,x1-t);w.Box(x,ya,d-(d>0?1:0),x+t,yb,d+1,F);}foreach(int yy in rows)if(yy>=ya&&yy+t<=yb)w.Box(x0,yy,d-(d>0?1:0),x1,yy+t,d+1,F);}
   void Loch(){w.Box(x0,ya,0,x1,yb,th,0);w.Box(x0,ya,d,x1,yb,d+1,Pane(no));}
   switch(k)
   {
    case 'g':Loch();Netz(1.5,ya,yb-t,ya+B(2.4));return true;
    case 'b':Loch();Netz(2,ya,yb-t);if(Q<2)w.Box(x0,ya-V(2,1,0,0),-1,x1,ya,1,F);return true;
    case 's':Loch();Netz(n/(double)U+9,ya,yb-t);return true;
    case 'h':Loch();return true;
    case 'l':w.Box(x0,ya,0,x1,yb,Min(th,V(3,2,1,1)),0);for(int yy=ya;yy<yb;yy++)if((yy-ya)%V(3,3,2,2)==0)w.Box(x0,yy,0,x1,yy+1,Min(th,V(3,2,1,1)),F);else if(th>V(3,2,1,1))w.Box(x0,yy,V(3,2,1,1)-1,x1,yy+1,V(3,2,1,1),W2);return true;
    case 'q':w.Box(x0,ya,0,x1,yb,Max(1,th/2),0);for(int yy=ya;yy<yb;yy++)w.Box(x0,yy,th/2,x1,yy+1,th/2+1,(yy-ya)%V(4,3,2,2)==0?k4:M);if(Q<2){w.Box(x0-2,ya,-1,x0,yb+2,1,F);w.Box(x1,ya,-1,x1+2,yb+2,1,F);w.Box(x0,yb,-1,x1,yb+2,1,F);}Way(w,(x0+x1)/2,ya);return true;
    case 'a':{double r=n/2.0;for(int x=x0;x<x1;x++){int top=yb-(int)Round(r-Sqrt(Max(0,r*r-Sq(x+0.5-(x0+x1)/2.0))));w.Box(x,ya,0,x+1,top,th,0);w.Box(x,ya,d,x+1,top,d+1,Pane(no));if(Q<3){w.Box(x,top-t,d,x+1,top,d+1,F);if((x-x0)%Max(2,n/Max(1,(int)Round(n/(1.4*U))))<t||x>=x1-t)w.Box(x,ya,d,x+1,top,d+1,F);if(Q<2)w.Box(x,top,-V(2,1,0,0),x+1,top+V(3,2,0,0),1,T);}}if(Q<3){w.Box(x0,ya,d,x1,ya+t,d+1,F);w.Box(x0,Min(yb-1,ya+B(2.6)),d,x1,Min(yb,ya+B(2.6)+t),d+1,F);}return true;}
    case 'k':{int so=V(6,3,1,0),bd=V(10,5,2,1);w.Box(x0,ya,0,x1,yb-bd,th,0);w.Box(x0,ya,0,x1,ya+so,V(3,2,1,1),F);w.Box(x0,ya+so,d,x1,yb-bd,d+1,Pane(no));byte cc=Ma(Schilder[(no*7+seed)%Schilder.Length]);w.Box(x0,yb-bd,-V(2,1,1,0),x1,yb,1,cc);if(Q<2)for(int x=x0+V(8,4,1,1);x<x1-V(8,4,1,1);x++)if(Hash01(x/3,no,9)<0.7&&x%3!=0)w.Box(x,yb-bd+2,-V(3,2,0,0),x+1,yb-2,-V(2,1,0,0),L);return true;}
    case 'j':{Loch();int c=(x0+x1)/2,hw=Min(n/2-t,B(1)),hd=Min(yb-ya-t,B(2.4));Netz(1.4,ya+hd,yb-t);w.Box(c-hw,ya,0,c+hw,ya+hd,th,0);if(Q<3){w.Box(c-hw-t,ya,0,c-hw,ya+hd+t,th,F);w.Box(c+hw,ya,0,c+hw+t,ya+hd+t,th,F);w.Box(c-hw,ya+hd,0,c+hw,ya+hd+t,th,F);}if(!doorsOpen||Q>1)w.Box(c-hw,ya,d,c+hw,ya+hd,d+1,Q>1?k4:G);else foreach(int f in new[]{-1,1})w.Box(f<0?c-hw:c+hw-V(5,3,1,1),ya,th/2,f<0?c-hw+V(5,3,1,1):c+hw,ya+hd,th/2+1,G);Way(w,c,ya);return true;}
   }
   return false;
  }
  static readonly string[]Schilder={"PaintRed","PaintBlue","PaintGreen","PaintOrange","PaintBlack","PaintYellow","PaintViolet","PaintTeal","PaintPink"};
  void Reihe(Mass m,int s,int k,params string[]rows)=>Do(4,()=>{var w=Of(m,s);int n=m.Long(s);for(int i=0;i<m.N;i++){string row=rows[Min(i,rows.Length-1)];if(row==""||row=="-")continue;bool each=row[0]=='=';var l=(each?row.Substring(1):row).Split(' ');int y=m.ys[i],h=m.ys[i+1]-Slab-y;for(int j=0;j<k;j++){string q=each?l[Min(l.Length-1,k-1-j)]:l[Min(l.Length-1,Min(j,k-1-j))];if(q=="-")continue;int a0=Edge(n,k,j),gap=Edge(n,k,j+1)-a0,o=q.IndexOf(':');double wide=Num(o<0?q.Substring(1):q.Substring(1,o-1))*kx;if(q[0]=='j')wide=Max(wide,1.9);int wd=wide>50?gap-V(6,3,1,0):Max(1,Min(gap-V(4,2,1,0),B(wide)));if(((wd^gap)&1)==1)wd+=wd>1?-1:1;int x0=a0+(gap-wd)/2;w.Where(x0+wd/2,m.th+3,out int px,out int pz);bool zu=false;foreach(var kn in Schacht(m))zu|=px-shift>=kn.x0&&px-shift<kn.x1&&pz>=kn.z0&&pz<kn.z1;if(zu&&"jq".IndexOf(q[0])>=0)continue;if(zu&&Q<2){w.Box(x0,y+B(0.8),0,x0+wd,y+Min(h,B(2.8)),1,Like(m.wall));continue;}Teil(w,m,q[0],x0,x0+wd,y,h,o<0?"":q.Substring(o+1),gap,i*31+j+s*102,i);}}});
  void Vorhang(Mass m,int s,int l0,int l1,double a=0,double b=1,double step=1.6,bool bands=true)=>Do(4,()=>
  {
   var w=Of(m,s);int n=m.Long(s),e=V(5,3,1,1),x0=Max(e,(int)(n*a)),x1=Min(n-e,(int)(n*b)),th=m.th,d=Min(th-1,V(2,1,0,0)),t=V(2,1,1,1);if(x1-x0<2)return;int c=Max(1,(int)Round((x1-x0)/(step*U)));l1=Min(l1,m.N-1);for(int i=l0;i<=l1;i++)
   {
    int y=m.ys[i],top=m.ys[i+1]-Slab,sp=V(4,2,1,1);for(int j=0;j<c;j++){int xa=x0+Edge(x1-x0,c,j),xb=x0+Edge(x1-x0,c,j+1);w.Where((xa+xb)/2,th+3,out int px,out int pz);bool zu=false;foreach(var kn in Schacht(m))zu|=px-shift>=kn.x0&&px-shift<kn.x1&&pz>=kn.z0&&pz<kn.z1;if(w.Get((xa+xb)/2,y+B(1),-V(4,3,1,1))!=0)continue;if(zu){w.Box(xa,y,0,xb,top,1,Like(G));if(Q<3)w.Box(xa,y,0,xa+t,top,1,F);continue;}w.Box(xa,y,0,xb,top,th,0);w.Box(xa,y,d,xb,top,d+1,Pane(i*40+j));if(Q<3){w.Box(xa,y,0,xa+t,top,d+1,F);if(j==c-1)w.Box(xb-t,y,0,xb,top,d+1,F);w.Box(xa,y,d,xb,y+t,d+1,F);w.Box(xa,top-t,d,xb,top,d+1,F);if(Q<2&&top-y>B(3))w.Box(xa,y+B(2.4),d,xb,y+B(2.4)+t,d+1,F);}}
    if(bands)w.Box(x0,top-sp/2,-V(1,1,0,0),x1,m.ys[i+1],Max(1,d),F);
   }
  });
  void Platte(double x0,double z0,double x1,double z1,int y,double th,byte c,byte unten=0)=>Do(2,()=>{int t=Max(1,B(th));g.Box(X(x0),y-t,X(z0),X(x1),y,X(z1),c);if(unten!=0&&t>1)g.Box(X(x0)+1,y-t,X(z0)+1,X(x1)-1,y-t+1,X(z1)-1,unten);});
  void Flachdach(Mass m,double rand=0.5,int art=-1,params(double x,double z)[]core)
  {
   int e=V(4,2,1,1),y=m.Y1,r=Max(1,B(rand));Do(2,()=>{g.Box(m.x0+e,y,m.z0+e,m.x1-e,y+1,m.z1-e,R);Shell(g,m.x0,m.z0,m.x1,m.z1,y,y+r,e,m.wall);if(Q<2)Shell(g,m.x0-1,m.z0-1,m.x1+1,m.z1+1,y+r-V(2,1,0,0),y+r,e+1,T);});most=Max(most,y+B(6));if(art<0)art=ontop;if(art==0)return;Aufsatz(m.x0+e,m.z0+e,m.x1-e,m.z1-e,y+1,art,core);
  }
  int ontop;
  void Aufsatz(int x0,int z0,int x1,int z1,int y,int art,params(double x,double z)[]core)
  {
   if(art==3){Do(7,()=>{byte gr=Ma("DaubGreen"),g2=Ma("PaintGreen");for(int x=x0+V(6,3,1,1);x<x1-V(6,3,1,1);x++)for(int z=z0+V(6,3,1,1);z<z1-V(6,3,1,1);z++)if(g.Get(x,y,z)==0&&g.Get(x,y-1,z)!=0)g.Box(x,y,z,x+1,y+V(3,2,1,1)+(Q<2&&Hash01(x,z,7)<0.25?1:0),z+1,Hash01(x/3,z/3,8)<0.3?g2:gr);});return;}
   if(art==2){Do(7,()=>{byte b0=Ma("Shale"),b1=Ma("PaintBlue");int wd=B(1.7),dp=B(1),st=B(1.7);for(int x=x0+B(0.8);x+wd<x1-B(0.6);x+=wd+V(3,2,1,1))for(int z=z0+B(0.9);z+dp<z1-B(0.6);z+=st){bool ok=true;for(int a=0;a<=wd&&ok;a+=V(4,2,1,1))for(int b=0;b<=dp&&ok;b+=V(4,2,1,1))ok=g.Get(x+a,y-1,z+b)!=0&&g.Get(x+a,y,z+b)==0&&g.Get(x+a,y+B(0.6),z+b)==0;if(!ok)continue;for(int b=0;b<dp;b++)for(int a=0;a<wd;a++)g.Set(x+a,y+V(2,1,0,0)+b/2,z+b,Q<2&&(a%V(8,4,2,2)==0||b%V(8,4,2,2)==0)?M:(a+b)%2==0?b0:b1);foreach(int a in new[]{V(3,2,0,0),wd-V(4,2,1,1)})g.Box(x+a,y,z+dp-V(3,2,1,1),x+a+V(2,1,1,1),y+V(2,1,0,0)+dp/2,z+dp-V(1,1,0,0),M);}});return;}
   if(art==1){Do(7,()=>{int k=Max(1,(int)((x1-x0)*(double)(z1-z0)/U/U/70));for(int i=0;i<k*3&&k>0;i++){int hx=B(0.9+0.7*Hash01(i,1,seed)),hz=B(0.8+0.5*Hash01(i,2,seed)),x=x0+hx+B(0.8)+(int)(Hash01(i,3,seed+2)*Max(1,x1-x0-2*hx-B(1.6))),z=z0+hz+B(0.8)+(int)(Hash01(i,4,seed+2)*Max(1,z1-z0-2*hz-B(1.6))),h=B(1.1+0.6*Hash01(i,5,seed));bool ok=true;for(int a=-hx-2;a<=hx+2&&ok;a+=V(4,2,1,1))for(int b=-hz-2;b<=hz+2&&ok;b+=V(4,2,1,1))ok=x+a>=x0&&x+a<x1&&z+b>=z0&&z+b<z1&&g.Get(x+a,y-1,z+b)!=0&&g.Get(x+a,y-1,z+b)!=G&&g.Get(x+a,y,z+b)==0&&g.Get(x+a,y+B(0.7),z+b)==0;if(!ok)continue;k--;g.Box(x-hx,y,z-hz,x+hx,y+h,z+hz,M);if(Q>2)continue;g.Box(x-hx-V(1,1,0,0),y+h-V(2,1,1,1),z-hz-V(1,1,0,0),x+hx+V(1,1,0,0),y+h,z+hz+V(1,1,0,0),k4);if(Q<2){for(int yy=y+V(3,2,1,1);yy<y+h-V(4,2,1,1);yy+=V(3,2,1,1))g.Box(x-hx+2,yy,z-hz-1,x+hx-2,yy+1,z-hz,k4);foreach(int f in hx>B(1.2)?new[]{-1,1}:new[]{0}){int cx=x+f*hx/2;double r=Min(hz*0.75,hx*(f==0?0.75:0.42));Drum(g,cx,z,y+h,y+h+V(2,1,0,0),r,1.2,0,k4);Drum(g,cx,z,y+h,y+h+1,r-1,0,0,F);}}}});return;}
   Dachgut1(art,x0,z0,x1,z1,y,core);
  }
  void Lichtdach(double x0,double z0,double x1,double z1,int y,int art,bool alongX,double hoch=0.5,int unter=0)
  {
   int a0=X(x0),b0=X(z0),a1=X(x1),b1=X(z1),w=alongX?b1-b0:a1-a0;Do(3,()=>{int cut=unter>0?unter:Slab+V(4,2,1,1);g.Box(a0+V(3,2,1,1),y-cut,b0+V(3,2,1,1),a1-V(3,2,1,1),y+V(12,6,3,2),b1-V(3,2,1,1),0);Shell(g,a0,b0,a1,b1,y-Slab,y+V(6,3,1,1),V(4,2,1,1),T);for(int x=a0;x<a1;x++)for(int z=b0;z<b1;z++){int u=alongX?z-b0:x-a0,v=alongX?x-a0:z-b0,len=alongX?a1-a0:b1-b0,e=Min(u,w-1-u);double r=w/2.0;int hh=art==0?(int)(e*2*hoch):art==1?(int)(r*hoch*2*Sqrt(Max(0,1-Sq((u+0.5-r)/r)))):0,un=art==0?(int)(Max(0,e-1)*2*hoch):art==1?(int)(r*hoch*2*Sqrt(Max(0,1-Sq((Min(e,r)+0.5-1-r)/r)))):0;if(art==1&&e==0)un=0;int yy=y+V(6,3,1,1),rib=Max(2,B(1.5)),t=V(2,1,1,1);bool fr=v%rib<t||v>=len-t||e<V(1,1,0,0)||Q<3&&(art==3?u%rib<t:(art==0?e:u)%rib<t);byte c=fr?F:G;if(v<1||v>=len-1){g.Box(x,yy,z,x+1,yy+hh+1,z+1,Q<2&&(u%rib<t||v%rib<t&&false)?F:fr&&u%rib>=t&&hh>0?G:c);g.Set(x,yy+hh,z,F);}else g.Box(x,yy+Min(un,hh),z,x+1,yy+hh+1,z+1,c);}});most=Max(most,y+w);
  }
  void Rolltreppe(int x,int z,int y0,int y1,int dir,int paar=2)=>Do(6,()=>
  {
   if(Q>1||roomsK>2)return;var w=g.At(x,0,z,(dir+2)%4);int rise=V(4,2,1,1),run=V(6,3,1,1),k=(y1-y0+rise-1)/rise,wd=B(1),gap=V(5,3,1,1),all0=paar*wd+(paar-1)*gap,len=k*run;byte st=Ma("Steel"),sch=Ma("PaintBlack");int from=Max(0,len-(int)(B(3.1)/(double)rise*run));w.Box(-all0/2-V(2,1,1,1),y1,len-2,all0/2+V(2,1,1,1),y1+B(1.4),len+V(4,2,1,1),0);for(int xx=-all0/2;xx<all0/2;xx++)for(int zz=-B(0.9);zz<1;zz++)for(int yy=y0;yy<y0+B(1.2);yy++){byte b=w.Get(xx,yy,zz);if(b==G||b==M)w.Set(xx,yy,zz,0);}w.Box(-all0/2-V(3,2,1,1),y1-Slab-V(6,3,0,0),from,all0/2+V(3,2,1,1),y1,len,0);for(int p=0;p<paar;p++){int a0=-all0/2+p*(wd+gap);for(int i=0;i<k;i++){int y=Min(y1,y0+(i+1)*rise);w.Box(a0,Max(y0,y-B(0.7)),i*run,a0+wd,y,(i+1)*run,st);w.Box(a0,y-1,i*run,a0+wd,y,i*run+1,k4);foreach(int xx in new[]{a0-V(2,1,1,1),a0+wd}){w.Box(xx,Max(y0,y-B(0.7)),i*run,xx+V(2,1,1,1),y,(i+1)*run,M);w.Box(xx,y,i*run,xx+V(1,1,1,1),y+V(12,6,1,1),(i+1)*run,G);w.Box(xx,y+V(12,6,1,1),i*run,xx+V(2,1,1,1),y+V(14,7,2,2),(i+1)*run,sch);}}}
   foreach(int u in new[]{-B(0.8),0}){w.Where(0,u,out int px,out int pz);ways.Add((px,pz,y0));}foreach(int u in new[]{len+2,len+B(0.8)}){w.Where(0,u,out int px,out int pz);ways.Add((px,pz,y1));}
   // a rail of glass round the opening
   foreach(int xx in new[]{-all0/2-V(4,3,2,2),all0/2+V(3,2,1,1)})for(int q=from-V(1,1,0,0);q<len;q++)if(w.Get(xx,y1-1,q)!=0&&w.Get(xx,y1,q)==0){w.Box(xx,y1,q,xx+1,y1+V(15,8,4,2),q+1,G);w.Box(xx,y1+V(15,8,4,2),q,xx+1,y1+V(16,8,4,2),q+1,M);}for(int xx=-all0/2-V(4,3,2,2);xx<=all0/2+V(3,2,1,1);xx++)if(w.Get(xx,y1-1,from-1)!=0&&w.Get(xx,y1,from-1)==0){w.Box(xx,y1,from-1,xx+1,y1+V(15,8,4,2),from,G);w.Set(xx,y1+V(15,8,4,2),from-1,M);}
  });
  void Sitze(int x0,int z0,int x1,int z1,int y,int dir,int rise,byte stoff,bool gang=true,double tief=0.95)=>Do(6,()=>
  {
   if(Q>1||roomsK>1)return;var w=Face(g,x0,z0,x1,z1,dir);int n=dir%2==0?x1-x0:z1-z0,len=dir%2==0?z1-z0:x1-x0,dp=B(tief),rows=len/dp,sw=B(0.62),au=B(0.55);for(int r=0;r<rows;r++){int yy=y+r*rise,z=r*dp;if(rise>0&&r>0)w.Box(0,y,z,n,yy,r==rows-1?len:z+dp,S3);if(!inside)continue;for(int x=V(2,1,1,1);x+sw<=n;x+=sw){if(gang&&Abs(2*x+sw-n)<2*au+sw)continue;int a0=x+1,a1=x+sw-V(2,1,1,1);w.Box(a0,yy+V(5,3,1,1),z+V(4,2,1,1),a1,yy+V(7,4,2,2),z+V(11,6,2,2),stoff);w.Box(a0,yy+V(5,3,1,1),z+V(10,5,2,2),a1,yy+V(15,8,3,3),z+V(12,6,3,3),stoff);w.Box(a0+1,yy,z+V(6,3,1,1),a1-1,yy+V(5,3,1,1),z+V(9,5,2,2),k4);}}
   if(gang&&rise>V(9,5,1,1))for(int r=1;r<rows;r++)w.Box(n/2-au,y,r*dp-dp/3,n/2+au,y+r*rise-rise/2,r*dp,S3);
  });
  void Auto1(double x,double z,int y,int dir,int farb,int art=0)=>Do(7,()=>{if(Q>2){var q=g.At(X(x),0,X(z),dir);q.Box(-1,y,-4,1,y+2,4,Ma(Schilder[farb%Schilder.Length]));return;}Auto2(g.At(X(x),0,X(z),dir),y,Ma(new[]{"PaintRed","PaintBlue","PaintWhite","PaintBlack","Steel","PaintYellow","PaintGreen","PaintGrey","PaintOrange"}[farb%9]),art);});
  void Auto2(Pen q,int y,byte c,int art)
  {
   byte gl=Ma("SmokyGlass"),re=Ma("PaintBlack"),li=Ma("YellowGlass"),rl=Ma("RedGlass"),ch=Ma("Steel");if(Q==2){q.Box(-3,y+1,-8,3,y+3,8,c);q.Box(-3,y+3,-3,3,y+5,5,gl);q.Box(-2,y+5,-2,2,y+6,5,c);foreach(int s in new[]{-5,4}){q.Box(-3,y,s,-2,y+2,s+2,re);q.Box(2,y,s,3,y+2,s+2,re);}return;}
   double k=U/16.0;double l=art==2?36:34,hw=art==2?15.4:14.4,hd=art==1?17:art==2?26:23;q.Fill(-hw*k,y+3*k,-l*k,hw*k,y+hd*k,l*k,(a0,b0,c0)=>{double u=Abs(a0)/k,v=(b0-y)/k,w=c0/k,front=-l+(v>10?(v-10)*0.3:(10-v)*0.2),back=l-(v>11?(v-11)*0.2:0),side=hw-(v>12?(v-12)*0.28:v<6?0.8:0);double hood=art==1?10.5:art==2?14:12.5;double dach=w<-10?hood+(w+10)*0.05:w<2?hood+(w+10)/12*(hd-hood):w<(art==0?18:art==2?33:12)?hd:art==0?hd-(w-18)/12*(hd-14):hd-(w-12)/18*(hd-12);if(u>side||w<front||w>back||v>dach)return 0;foreach(double r0 in new[]{-21.0,21.0})if(Sq(w-r0)+Sq(v-4.6)<36)return 0;bool fen=v>hood+1.2&&v<hd-1.6&&w>-11;if(fen&&(u>side-1.6&&Abs(w-5)>0.8&&w<(art==1?10:24)||w<-10+(v-hood)*12/(hd-hood)+1.6))return gl;if(fen&&u<side-1.6&&w>0&&w<16)return-1;if(v>7&&v<10&&u>hw-6&&w<front+1.4)return li;if(v>8&&v<11&&u>hw-6&&w>back-1.2)return rl;if(v<5&&(w<front+1||w>back-1))return re;return c;});
   foreach(double r0 in new[]{-21.0,21.0})foreach(int s in new[]{-1,1})q.Fill((s<0?-hw:hw-5)*k,y,(r0-6)*k,(s<0?-hw+5:hw)*k,y+10.4*k,(r0+6)*k,(a0,b0,c0)=>{double d=Sqrt(Sq(c0/k-r0)+Sq((b0-y)/k-5));return d>5.2?0:d<2.4?ch:re;});
  }
  void Baum1(double x,double z,double h)=>Do(7,()=>{int cx=X(x),cz=X(z),hh=B(h);byte st=Ma("Oak"),b1=Ma("DaubGreen"),b2=Ma("PaintGreen");if(g.Get(cx,0,cz)!=0&&g.Get(cx,V(6,3,1,1),cz)!=0)return;g.Box(cx-V(2,1,1,0),0,cz-V(2,1,1,0),cx+V(2,1,1,1),hh*6/10,cz+V(2,1,1,1),st);double r=hh*0.3;g.Fill(cx-r,hh-2*r,cz-r,cx+r,hh,cz+r,(a0,b0,c0)=>{double d=Sqrt(Sq((a0-cx)/r)+Sq((b0-hh+r)/r)+Sq((c0-cz)/r));return d<0.82+0.18*Wave(a0/3+b0,c0/3+b0*0.5,5)?Hash01((int)a0/2,(int)c0/2+(int)b0*3,6)<0.3?b2:b1:0;});});
  void Flaeche(int x0,int z0,int x1,int z1,Func<int,int,int>top,int th,byte c,byte rand=0,int phase=2)=>Do(phase,()=>{for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){int h=top(x,z);if(h==int.MinValue)continue;int low=h;bool e=false;foreach(var(u,v)in new[]{(1,0),(-1,0),(0,1),(0,-1)}){int q=top(x+u,z+v);if(q==int.MinValue||x+u<x0||x+u>=x1||z+v<z0||z+v>=z1)e=true;else if(q<low)low=q;}g.Box(x,Min(h-th,low-th+1),z,x+1,h,z+1,e&&rand!=0?rand:c);}});
  void Pfosten(double x,double z,int y0,int y1,double r,byte c)=>Do(1,()=>Drum(g,X(x),X(z),y0,y1,Max(Vd(2,1,0.8,0.8),r*U),0,0,c));
  string sign;
  void Vorplatz(double x0,double x1,double z)
  {
   if(ground==0)return;double d=7;Do(0,()=>{int a0=X(x0-1),a1=X(x1+1),b0=X(z)-B(d),b1=X(z);byte p1=ground==2?Ma("Basalt"):Ma("Andesite"),p2=ground==3?Ma("DaubGreen"):Like(p1);for(int x=a0;x<a1;x++)for(int q=b0;q<b1;q++)g.Set(x,0,q,ground==1?((x-a0)/B(1)+(q-b0)/B(1))%2==0?p1:p2:ground==3?(Abs(x-(a0+a1)/2)<B(1.6)?p1:p2):p1);if(ground==2)for(int x=a0+B(0.5);x<a1;x+=B(2.6))if(Abs(x-(a0+a1)/2)>B(2.4))g.Box(x,0,b0,x+V(2,1,1,1),1,b0+B(4.6),Ma("PaintWhite"));});
   if(ground==2){int i=0;for(double x=x0-0.4+0.5/kx;x<x1-0.5;x+=2.6/kx,i++)if(Hash01(i,5,seed)<0.6&&Abs(x+0.8/kx-(x0+x1)/2)>3.4/kx)Auto1(x+0.8/kx,z-4.4/kx,V(1,1,1,1),2,i+seed,i%3==2?2:0);}else for(double x=x0+1;x<x1;x+=5)if(Abs(x-(x0+x1)/2)>2.4){if(ground==3)Baum1(x,z-3.6,4.4+Hash01((int)x,3,seed));else Do(7,()=>{});}
   if(ground==1)Do(7,()=>{for(int x=X(x0);x<X(x1);x+=B(1.8))if(Abs(x-(X(x0)+X(x1))/2)>B(1.6)){Drum(g,x,X(z)-B(5.8),1,1+B(0.8),Vd(2,1.1,0.8,0.8),0,0,M);}});
  }
  int ground;
  // ---- rooms of shops, museums, offices and halls ----
  static readonly string[]Stock={
   "akten|26 11 33|-13 0 0 13 32 9 w;-13 32 0 13 33 10 W;-12 1 9 -5 8 10 W;-4 1 9 4 8 10 W;5 1 9 12 8 10 W;-12 9 9 -5 16 10 W;-4 9 9 4 16 10 W;5 9 9 12 16 10 W;-12 17 9 -5 24 10 W;-4 17 9 4 24 10 W;5 17 9 12 24 10 W;-12 25 9 -5 31 10 W;-4 25 9 4 31 10 W;5 25 9 12 31 10 W;-9 5 10 -8 6 11 u;0 5 10 1 6 11 u;8 5 10 9 6 11 u;-9 13 10 -8 14 11 u;0 13 10 1 14 11 u;8 13 10 9 14 11 u;-9 21 10 -8 22 11 u;0 21 10 1 22 11 u;8 21 10 9 22 11 u","buch|24 7 33|-12 0 0 12 33 1 w;-12 0 1 -11 33 7 w;11 0 1 12 33 7 w;-12 0 1 12 1 7 w;-12 8 1 12 9 7 w;-12 16 1 12 17 7 w;-12 24 1 12 25 7 w;-13 32 0 13 34 8 W;-11 1 1 11 6 5 B;-11 9 1 11 14 5 B;-11 17 1 11 22 5 B;-11 25 1 11 30 5 B","bank|36 11 17|-18 6 2 18 8 11 w;-18 8 1 18 17 3 w;-18 0 2 -16 14 11 w;16 0 2 18 14 11 w;-15 8 3 15 9 11 c","palme|16 16 34|-4 0 4 4 8 12 o;-5 7 3 5 9 13 o;-1 8 7 1 22 9 w;-7 20 6 7 22 10 n;-2 20 1 2 22 15 n;-5 22 4 5 25 12 n;-1 24 2 1 29 14 n;-6 25 7 6 28 9 n;-1 28 7 1 33 9 n",
   "uhr|12 9 38|-5 0 0 5 5 8 w;-4 5 1 4 26 7 W;-5 26 0 5 36 8 w;-4 36 1 4 38 7 w;-3 28 8 3 34 9 h;0 31 8 1 34 9 k;0 30 8 2 31 9 k;-2 9 7 2 23 8 g;0 12 7 1 20 8 u","vitrine|28 13 18|-13 0 1 13 9 12 W;-14 9 0 14 10 13 w;-13 10 1 13 17 12 g;-14 17 0 14 18 13 w;-10 10 3 -6 13 7 c;-4 10 4 0 12 8 u;2 10 3 5 14 6 d;7 10 4 11 12 9 r","kleider|30 13 28|-14 26 5 14 27 6 k;-14 0 3 -13 27 8 k;13 0 3 14 27 8 k;-12 10 2 -9 26 10 c;-8 9 2 -5 26 10 d;-4 11 2 -1 26 10 r;0 10 2 3 26 10 h;4 9 2 7 26 10 a;8 11 2 11 26 10 o","puppe|14 13 33|-4 0 3 4 1 10 k;0 1 6 1 12 7 k;-4 11 4 4 26 9 c;-5 19 4 5 25 9 c;-1 26 5 1 28 8 h;-2 28 5 2 32 9 h;-6 14 5 -5 25 8 h;5 14 5 6 25 8 h;-3 31 4 3 33 10 k",
   "regal|24 9 33|-12 0 0 12 33 1 w;-12 0 1 -11 33 8 w;11 0 1 12 33 8 w;-12 2 1 12 3 8 w;-12 12 1 12 13 8 w;-12 22 1 12 23 8 w;-12 32 1 12 33 8 w;-10 3 1 10 9 6 X;-10 13 1 10 19 6 X;-10 23 1 10 29 6 X","kasse|42 27 22|-20 0 18 20 15 25 w;-21 15 17 21 16 26 W;-18 2 25 -8 13 26 W;-6 2 25 6 13 26 W;8 2 25 18 13 26 W;8 16 19 15 19 24 k;9 19 19 14 22 22 u;-14 16 19 -8 18 23 h;-5 16 20 1 19 24 c","spiegel|18 5 35|-9 0 1 9 2 5 w;-9 2 1 -8 33 3 w;8 2 1 9 33 3 w;-9 33 1 9 35 3 u;-8 2 1 8 33 2 g","kabine|20 19 34|-9 0 0 -8 34 18 w;8 0 0 9 34 18 w;-9 32 0 9 34 18 w;-8 2 16 2 32 17 c;-6 6 0 6 7 6 w;4 8 0 7 28 1 g",
   "sofa|36 15 18|-18 0 1 18 6 14 c;-18 6 1 18 16 4 c;-18 6 1 -15 11 14 c;15 6 1 18 11 14 c;-15 6 4 -1 8 14 d;1 6 4 15 8 14 d;-17 16 1 17 18 4 w","sessel|16 15 20|-7 0 1 7 6 13 c;-7 6 1 7 18 4 c;-7 6 1 -5 12 13 c;5 6 1 7 12 13 c;-5 6 4 5 8 13 d","bild|20 3 38|-10 18 0 10 37 1 u;-9 19 0 9 36 2 k;-6 19 1 6 26 3 c;-3 26 1 3 32 3 j;-4 31 1 4 34 3 w","karte|34 3 38|-17 17 0 17 38 1 w;-16 18 0 16 37 2 a;-13 24 1 -5 34 3 n;-7 20 1 -3 25 3 j;-1 26 1 5 35 3 j;5 23 1 13 31 3 n;8 20 1 12 23 3 o",
   "wc|8 12 15|-3 0 3 3 6 11 h;-4 6 0 4 15 3 h;-4 6 3 4 7 12 h","becken|12 9 30|-6 10 0 6 13 8 h;-5 12 2 5 13 7 a;-1 0 1 1 10 3 h;-6 18 0 6 30 1 g;-1 13 1 1 16 2 s","spuele|20 11 19|-10 0 0 10 12 10 w;-10 12 0 10 14 11 t;-6 11 2 6 14 9 0;-6 11 2 6 12 9 s;-1 14 1 1 19 2 s;-1 18 1 1 19 5 s","herd|18 12 16|-9 0 0 9 14 10 k;-9 14 0 9 15 11 s;-6 4 10 6 11 11 s;-6 15 2 -1 18 7 r;2 15 3 7 17 8 s",
   "paket|30 16 22|-14 0 1 -3 9 12 j;-2 0 2 8 12 13 o;-12 9 2 -4 16 10 w;9 0 2 14 7 11 j;-1 12 3 6 19 10 j;-9 0 1 -8 9 13 r;2 0 1 3 12 14 r","auto|14 12 28|-6 0 0 6 28 9 c;-5 12 9 5 22 10 y;-4 14 10 -1 19 11 h;1 14 10 4 19 11 r;6 14 3 8 22 5 u;-6 6 9 6 9 12 u","bar|44 32 34|-22 0 18 22 16 24 w;-23 16 17 23 18 26 W;-16 0 28 -12 10 32 c;-4 0 28 0 10 32 c;8 0 28 12 10 32 c;-22 12 0 22 13 7 w;-22 22 0 22 23 7 w;-22 32 0 22 33 7 w;-22 0 0 -21 34 7 w;21 0 0 22 34 7 w;-20 13 2 20 19 6 X;-20 23 2 20 30 6 X","pult2|30 22 23|-15 11 0 15 13 13 W;-15 0 1 -14 11 12 s;14 0 1 15 11 12 s;6 1 2 14 10 12 W;-4 13 4 8 14 8 k;-5 14 3 9 22 4 k;-4 15 4 8 21 5 a;-3 13 8 5 14 11 s;-5 6 14 5 8 20 c;-5 8 19 5 18 20 c;-1 1 16 1 6 18 k;-4 0 13 4 1 21 k",
   "tisch|34 18 17|-17 11 2 17 13 18 W;-16 0 3 -15 11 17 s;15 0 3 16 11 17 s;-14 13 6 -8 14 11 s;-14 14 11 -8 18 12 k;-4 13 5 -1 14 10 k;1 13 5 4 14 10 k;8 13 6 14 14 11 s;8 14 11 14 18 12 a","schirm|32 3 36|-15 17 0 15 35 1 k;-14 18 1 14 34 2 a;-6 22 2 4 29 3 b","kuehl|30 14 36|-14 0 0 14 36 11 h;-14 0 11 14 3 12 s;-13 3 10 -1 34 11 g;1 3 10 13 34 11 g;-1 3 11 1 34 12 s;-13 4 4 13 8 9 X;-13 12 4 13 16 9 X;-13 20 4 13 24 9 X;-13 28 4 13 31 9 X;-14 34 11 14 36 12 b","gondel|32 12 28|-15 0 0 15 28 2 s;-15 0 0 15 3 11 s;-15 10 2 15 11 9 s;-15 18 2 15 19 9 s;-15 26 0 15 28 9 b;-14 3 2 14 9 9 X;-14 11 2 14 17 8 X;-14 19 2 14 25 8 X",
   "kiste|28 14 16|-13 0 0 13 6 12 w;-13 6 0 13 8 12 W;-12 8 1 -5 12 11 r;-4 8 1 3 12 11 n;4 8 1 12 12 11 o;-13 13 0 13 14 1 s;-13 8 0 -12 13 1 s;12 8 0 13 13 1 s","plastik1|16 16 36|-7 0 1 7 14 14 h;-4 14 5 4 18 11 k;-6 18 4 0 24 10 u;-1 22 5 6 30 11 u;-4 28 5 2 35 10 u","plastik2|16 16 34|-7 0 1 7 14 14 h;-1 14 6 1 22 9 s;-6 20 5 6 32 7 r;-4 22 5 4 30 7 0;-6 25 6 -2 27 10 y","plastik3|16 16 36|-7 0 1 7 14 14 h;-5 14 5 -2 34 9 k;2 14 5 5 34 9 k;-5 31 4 5 36 10 k;-2 20 5 2 23 9 a",
   "schau|24 14 30|-11 0 1 11 13 12 h;-11 13 1 11 27 12 g;-11 27 1 11 29 12 s;-10 14 2 10 15 11 c;-6 15 4 -2 21 8 u;2 15 5 6 19 9 o;-1 15 3 1 17 5 h","gemaelde|40 3 38|-19 15 0 19 37 1 s;-18 16 1 18 36 2 h;-15 19 2 -3 31 3 b;-6 23 2 9 34 3 r;5 18 2 15 28 3 y;-12 28 2 -8 35 3 k","gemaelde2|30 3 38|-14 13 0 14 37 1 k;-13 14 1 13 36 2 a;-13 14 2 13 22 3 n;-4 22 2 8 28 3 j;3 27 2 8 32 3 y","gemaelde3|24 3 38|-11 13 0 11 37 1 w;-10 14 1 10 36 2 c;-4 16 2 4 27 3 k;-3 27 2 3 34 3 j",
   "info|44 24 20|-21 0 14 21 14 22 h;-22 14 12 22 16 23 W;-20 4 22 20 6 23 b;-12 16 15 -5 17 18 k;-13 17 14 -4 23 15 k;8 16 16 13 20 18 n;-5 6 2 5 8 9 k;-5 8 1 5 17 2 k;-1 0 4 1 6 7 s","automat|18 13 34|-8 0 0 8 34 12 r;-7 8 12 4 32 13 k;-6 9 12 3 13 13 X;-6 15 12 3 19 13 X;-6 21 12 3 25 13 X;5 16 12 7 26 13 s;-6 2 12 4 6 13 k","bett|18 36 20|-8 6 1 8 9 34 h;-8 9 3 8 12 33 h;-7 12 3 7 14 9 h;-8 9 12 8 13 33 a;-8 0 2 -6 6 4 s;6 0 2 8 6 4 s;-8 0 31 -6 6 33 s;6 0 31 8 6 33 s;-8 6 0 8 18 1 s;-8 6 34 8 14 35 s;9 0 4 10 26 5 s;9 26 3 12 27 6 s","liege|16 32 14|-7 6 1 7 9 30 a;-7 9 1 7 11 8 a;-6 0 3 -5 6 5 s;5 0 3 6 6 5 s;-6 0 27 -5 6 29 s;5 0 27 6 6 29 s",
   "laufband|16 32 24|-7 0 2 7 3 30 k;-6 3 3 6 4 29 s;-7 3 3 -6 20 5 s;6 3 3 7 20 5 s;-7 20 3 7 23 5 k;-7 14 5 -6 15 14 s;6 14 5 7 15 14 s","spind|30 9 34|-14 0 0 14 34 8 b;-13 1 8 -8 33 9 a;-7 1 8 -2 33 9 a;-1 1 8 4 33 9 a;5 1 8 13 33 9 a;-9 18 9 -8 20 10 s;-3 18 9 -2 20 10 s;3 18 9 4 20 10 s;11 18 9 12 20 10 s","tresen|46 26 36|-22 0 18 22 15 24 h;-23 15 16 23 17 26 s;-22 0 0 22 13 7 s;-22 13 0 22 14 8 k;-20 14 1 -10 21 6 s;-6 14 1 0 18 6 k;4 14 1 14 20 6 h;-22 26 0 22 36 1 b;-20 28 1 -8 34 2 y;-5 28 1 5 34 2 r;8 28 1 20 34 2 n","gepaeck|16 13 18|-7 0 1 7 1 11 s;-6 1 2 6 12 7 r;-5 1 7 5 8 11 a;-1 12 3 1 17 4 s",
   "stuhl2|38 14 18|-18 6 3 18 8 12 k;-18 8 2 18 18 4 k;-16 0 6 -15 6 9 s;15 0 6 16 6 9 s;-6 6 3 -5 12 12 s;6 6 3 7 12 12 s"};
  void Belag(int x0,int z0,int x1,int z1,int y,byte a0,byte b0,int art){int p=V(16,8,1,1);for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){if(drin!=null&&!drin(x,z))continue;byte was=g.Get(x,y-1,z);if(was!=Fl&&was!=Like(Fl))continue;int u=x-x0,v=z-z0,e=Min(Min(u,x1-1-x),Min(v,z1-1-z));bool on=art==0?(u/p+v/p)%2==0:art==1?(u%p+v%p<p/4||u%p+p-v%p<p/4||p-u%p+v%p<p/4||2*p-u%p-v%p<p/4):e>=p/2&&e<p/2+V(3,2,1,1)||(u+v)%(2*p)<2&&e>p;g.Set(x,y-1,z,on?b0:a0);}}
  void Moebel(int x0,int z0,int x1,int z1,int y,int h,char use,int no)
  {
   if(Min(x1-x0,z1-z0)<B("KTQC".IndexOf(use)>=0?0.9:1.4))return;count=0;int w0=(int)(Hash01(no,3,seed)*4);Pen Wd(int i)=>Face(g,x0,z0,x1,z1,(i+w0)%4);int Ln(int i)=>(i+w0)%2==0?x1-x0:z1-z0;int cx=(x0+x1)/2,cz=(z0+z1)/2;bool wideX=x1-x0>=z1-z0;double area=(x1-x0)*(double)(z1-z0)/U/U;
   bool Any(string id,int from=0){if(count>=hoechst)return false;for(int i=from;i<from+4;i++){int n=Ln(i);for(int k=0;k<7;k++){int c=n/2+(k%2==0?1:-1)*(k+1)/2*n/8;if(Stell(Wd(i),c,y,id,h,true,no)){last=i%4;lastC=c;count++;return true;}}}return false;}bool Corner(string id){for(int i=0;i<4;i++){int n=Ln(i);foreach(int c in new[]{B(0.6),n-B(0.6)})if(Stell(Wd(i),c,y,id,h,true,no))return true;}return false;}
   void Alle(string[]ids,double step){for(int i=0;i<4;i++)for(int c=B(1.1);c<Ln(i)-B(0.9);c+=B(step))Stell(Wd(i),c,y,ids[(int)(Hash01(c,i+no,seed)*ids.Length)],h,true,no+c);}
   void Inseln(string[]ids,double dx,double dz,bool zwei=true){if(frei)return;for(int xx=x0+B(2.4);xx<x1-B(1.8);xx+=B(dx))for(int zz=z0+B(2.6);zz<z1-B(2);zz+=B(dz)){string id=ids[(int)(Hash01(xx,zz+no,seed)*ids.Length)];foreach(int s in id=="puppe"||id.StartsWith("plastik")||!zwei?new[]{0}:new[]{0,2}){var w=g.At(xx,0,zz,s);if(Frei(w,-B(0.95),B(0.95),0,B(0.85),y,B(1.6)))Stell(w,0,y,id,h,false,xx+zz+s);}}}
   byte ma=Ma("Chalk"),mb=Ma("Andesite");if("TKCU".IndexOf(use)>=0)Belag(x0,z0,x1,z1,y,ma,mb,0);else if(use=='G')Belag(x0,z0,x1,z1,y,Ma("Shale"),Ma("Andesite"),2);
   switch(use)
   {
    case 'S':Any("kasse",2);Inseln(new[]{"kleider","puppe","kleider","vitrine"},2.6,2.7);Alle(new[]{"regal","kleider","regal","puppe","spiegel"},2.05);Any("kabine",1);break;
    case 'E':Any("kasse",2);Inseln(new[]{"tisch","tisch","vitrine"},2.7,2.8);Alle(new[]{"schirm","schirm","regal"},2.3);break;
    case 'B':Any("kasse",2);Inseln(new[]{"regal","tisch"},2.3,3);Alle(new[]{"buch"},1.6);break;
    case 'V':case 'N':if(!frei){bool lz=z1-z0>x1-x0;int len=lz?z1-z0:x1-x0,wd=lz?x1-x0:z1-z0;for(int u=B(3);u<wd-B(2.4);u+=B(3.1))for(int v=B(2.4);v<len-B(3.6);v+=B(1.95))foreach(int s in new[]{0,2}){var w=lz?g.At(x0+u,0,z0+v,s+1):g.At(x0+v,0,z0+u,s);if(Frei(w,-B(0.94),B(0.94),0,B(0.7),y,B(1.6)))Stell(w,0,y,"gondel",h,false,u+v+s);}}Alle(new[]{"kuehl","kuehl","kiste","regal"},1.95);break;
    case 'F':string th0=offenK?"bar":"tresen";Any(th0);Any(th0,2);if(!frei)for(int xx=x0+B(1.7);xx<x1-B(1.3);xx+=B(2.7))for(int zz=z0+B(1.7);zz<z1-B(1.3);zz+=B(2.7))Runde(g,xx,zz,y,B(1.1),((xx-x0)/B(2.7)+(zz-z0)/B(2.7))%2==0);Corner("palme");Any("automat",1);break;
    case 'Y':Any("info");Any("stuhl2",1);Any("sofa",2);Any("karte",3);Any("palme",1);Any("schirm",2);Corner("palme");Corner("automat");break;
    case 'J':Any("info");Any("automat",1);Any("automat",1);Any("schirm",2);Any("stuhl2",3);Corner("palme");break;
    case 'I':if(!frei)for(int xx=x0+B(1.8);xx<x1-B(1.6);xx+=B(2.7))for(int zz=z0+B(1.6);zz<z1-B(1.4);zz+=B(3))foreach(int s in new[]{0,2}){var w=g.At(xx,0,zz,s);if(Frei(w,-B(1.2),B(1.2),0,B(0.8),y,B(1.2)))Stell(w,0,y,"stuhl2",h,false,xx+s);}Any("automat");Any("schirm",1);Any("karte",2);Corner("palme");break;
    case 'M':case 'm':for(int i=0;i<4;i++)for(int c=B(1.5);c<Ln(i)-B(1.3);c+=B(2.8))Stell(Wd(i),c,y,new[]{"gemaelde","gemaelde2","gemaelde3"}[(int)(Hash01(c,i+no,seed)*3)],h,true,c);Inseln(new[]{"plastik1","plastik2","plastik3","plastik1"},3.6,3.8);break;
    case 'A':case 'a':Alle(new[]{"schau","gemaelde3","schau","karte"},2.1);Inseln(new[]{"schau","plastik1","schau","plastik3"},3,3.2);break;
    case 'R':Alle(new[]{"buch"},1.55);if(!frei){int j=area>45?0:1;for(int zz=z0+B(2.4);zz<z1-B(1.8);zz+=B(3),j++)if(area<45||j%3==1)for(int xx=x0+B(2.2);xx<x1-B(1.8);xx+=B(3.4))Runde(g,xx,zz,y,B(1.5),wideX);else for(int xx=x0+B(2.4);xx<x1-B(2.2);xx+=B(1.56))if(Abs(xx-cx)>B(1.5))foreach(int s in new[]{0,2}){var w=g.At(xx,0,zz,s);if(Frei(w,-B(0.8),B(0.8),0,B(1.1),y,B(1.6)))Stell(w,0,y,"buch",h,false,xx+zz+s);}}Any("pult2",2);break;
    case 'O':Any("pult2");Any("akten",1);Any("pult2",2);Any("sessel",3);Any("gemaelde3",1);Corner("palme");break;
    case 'D':{double len=(wideX?x1-x0:z1-z0)/(double)U;if(!frei)Runde(g,cx,cz,y,B(Min(6,Max(1.6,len-3))),wideX);Any("schirm");Any("akten",1);Any("gemaelde2",2);Corner("palme");break;}
    case 'T':for(int i=0;i<4;i++)for(int c=B(0.7);c<Ln(i)-B(0.5);c+=B(1.1))Stell(Wd(i),c,y,i%2==0?"wc":"becken",h,true,c);break;
    case 'K':Any("spuele");Any("herd");Any("herd",1);if(!frei)Runde(g,cx,cz,y,B(1.4),wideX);Any("kuehl",2);Any("paket",3);break;
    case 'Q':Alle(new[]{"paket","regal","paket","gondel"},2);Inseln(new[]{"paket","gondel"},2.6,3);break;
    case 'L':Any("sofa");Any("sofa",2);if(!frei)Runde(g,cx,cz,y,B(1.1),wideX);Any("bar",1);Any("sessel",3);Any("schirm",1);Corner("palme");break;
    case 'G':for(int i=0;i<4;i++)for(int c=B(1);c<Ln(i)-B(0.8);c+=B(1.5))Stell(Wd(i),c,y,i%2==0?"laufband":"spiegel",h,true,c);break;
    case 'W':case 'w':for(int i=0;i<4;i+=2)for(int c=B(1.1);c<Ln(i)-B(0.9);c+=B(2.1))if(Stell(Wd(i),c,y,"bett",h,true,c))count++;Any("schirm",1);Any("becken",3);Any("sessel",1);break;
    case 'U':Any("liege");Any("pult2",1);Any("becken",2);Any("akten",3);Any("karte",1);break;
    case 'C':Alle(new[]{"spind"},1.85);Any("bank");break;
   }
   foreach(string id in new[]{"palme","gemaelde3"})if(count<2&&"TKQVGC".IndexOf(use)<0)Any(id,count);if(Q>0)return;int yl=y+h,k1a=Max(1,(int)((x1-x0)/(3.2*U))),k2a=Max(1,(int)((z1-z0)/(3.2*U)));for(int i=0;i<k1a;i++)for(int j=0;j<k2a;j++){int lx=x0+(2*i+1)*(x1-x0)/(2*k1a),lz=z0+(2*j+1)*(z1-z0)/(2*k2a);int rx=wideX?9:2,rz=wideX?2:9;bool gut=true;for(int x=lx-rx-2;x<lx+rx+2&&gut;x++)for(int z=lz-rz-2;z<lz+rz+2;z++)gut&=g.Get(x,yl,z)!=0&&g.Get(x,yl-1,z)==0;if(gut)g.Box(lx-rx,yl-1,lz-rz,lx+rx,yl,lz+rz,Lt);}
  }
 }
}
