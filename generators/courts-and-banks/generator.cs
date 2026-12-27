using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class CourtsAndBanksGenerator:IShapeGenerator
{
 public string Name=>"CourtsAndBanks";
 public string DisplayName=>Lang.L("Courts, banks and stores","Суды, банки и универмаги");
 public string Description=>Lang.L("Big city buildings in the classical taste, 23 kinds. Courts: a supreme court with a dome, a county court with a clock tower, a palace of justice behind a row of columns, a court like a temple, a court of rough stone with round arches. Money: a bank with loggia and balconies, a temple bank, a brick bank with one great arch, a palazzo, a stock exchange, a mint. Stores: a store with a round lantern, an Art Nouveau store with a glass dome, a store with a rounded corner, a store of cast iron, a London store with turrets. A post office, a library, an embassy, a custom house, a ministry, a casino, a police station. Inside there are court rooms with bench and jury, counters with grilles, strong rooms, shops, reading rooms and offices with corridors and stairs.","Большие городские здания в классическом духе, 23 вида. Суды: верховный суд с куполом, окружной суд с часовой башней, дворец правосудия за рядом колонн, суд-храм, суд из грубого камня с круглыми арками. Деньги: банк с лоджией и балконами, банк-храм, кирпичный банк с одной огромной аркой, палаццо, биржа, монетный двор. Магазины: универмаг с круглой беседкой на углу, магазин в стиле модерн со стеклянным куполом, магазин со скруглённым углом, чугунный магазин, лондонский универмаг с башенками. Почта, библиотека, посольство, таможня, министерство, казино, полицейский участок. Внутри залы суда со скамьёй присяжных, кассы с решётками, хранилища, торговые залы, читальни и кабинеты с коридорами и лестницами.");

 static readonly string[]Kinds={
  "Supreme|Supreme court with a dome|Верховный суд с куполом","County|County court with a clock tower|Окружной суд с часовой башней","Palais|Palace of justice|Дворец правосудия","Forum|Court like a temple|Суд-храм","Rough|Court of rough stone|Суд из грубого камня",
  "Loggia|Bank with a loggia and balconies|Банк с лоджией и балконами","Temple|Temple bank|Банк-храм","Jewel|Brick bank with a great arch|Кирпичный банк с огромной аркой","Palazzo|Palazzo of a bank|Банк-палаццо","Exchange|Stock exchange|Фондовая биржа","Mint|Mint|Монетный двор",
  "Rotunda|Store with a round lantern|Универмаг с беседкой на углу","Nouveau|Store with a glass dome|Универмаг со стеклянным куполом","Chicago|Store with a rounded corner|Магазин со скруглённым углом","CastIron|Store of cast iron|Чугунный магазин","London|London store with turrets|Лондонский универмаг",
  "Post|Post office|Почтамт","Library|Library|Библиотека","Embassy|Embassy|Посольство","Customs|Custom house|Таможня","Ministry|Ministry|Министерство","Casino|Casino|Казино","Police|Police station|Полицейский участок"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Roofs={"Auto|As the kind has it|Как у вида","Flat|Flat|Плоская","Gable|Two slopes|Двускатная","Hip|Hipped|Вальмовая","Mansard|Mansard|Мансардная","Vault|Vault|Цилиндрическая"};
 static readonly string[]Orders={"Auto|As the kind has it|Как у вида","Tuscan|Tuscan|Тосканский","Doric|Doric|Дорический","Ionic|Ionic|Ионический","Corinthian|Corinthian|Коринфский","Composite|Composite|Композитный"};
 static readonly string[]Shafts={"Auto|As the kind has it|Как у вида","Smooth|Smooth|Гладкие","Fluted|Fluted|С желобками"};
 static readonly string[]Hoods={"Auto|As the kind has it|Как у вида","None|None|Нет","Cornice|Cornice|Карниз","Triangle|Triangle|Треугольник","Segment|Segment|Дуга","Turn|Triangles and segments in turn|Треугольники и дуги через одно"};
 static readonly string[]Frames={"Auto|As the kind has it|Как у вида","Flat|Flat|Плоские","Stepped|Stepped|Ступенчатые","Blocks|Long and short blocks|Длинные и короткие блоки","Wedges|Wedge stones|Клинчатые камни","None|None|Нет"};
 static readonly string[]Bases={"Auto|As the kind has it|Как у вида","Smooth|Smooth|Гладкий","Lines|Lines|Горизонтальный руст","Blocks|Blocks|Квадры"};
 static readonly string[]Friezes={"Auto|As the kind has it|Как у вида","Plain|Plain|Гладкий","Words|Words|Надпись","Triglyphs|Triglyphs|Триглифы","Garlands|Garlands|Гирлянды","Scrolls|Scrolls|Завитки"};
 static readonly string[]YesNo={"Auto|As the kind has it|Как у вида","Yes|Yes|Да","No|No|Нет"};
 static readonly string[]Grounds={"None|Nothing|Ничего","Lamps|Lamps|Фонари","Square|Lamps, benches and trees in tubs|Фонари, скамьи и деревья в кадках"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Insides={"All|Rooms with furniture|Комнаты с мебелью","Rooms|Rooms without furniture|Комнаты без мебели","Empty|Empty|Пусто"};
 const string Stones="Auto Limestone LimeBricks Chalk ChalkBricks WhiteMarble Travertine Sandstone SandBricks Granite GraniteBricks Andesite AndesiteBricks Suevite Phyllite Basalt RedMarble GreenMarble RedBrick OrangeBrick BrownBrick TanBrick CreamBrick Clinker Plaster DaubLight DaubTan DaubYellow DaubPink DaubOrange DaubGreen DaubAsh PaintWhite";
 const string Covers="Auto Lead OldCopper Copper GreenMarble Slate Shale TileGray TileBlack TileRed TileOrange TileBrown Steel Andesite";
 const string Woods="Auto Walnut Oak Ebony Acacia Redwood Larch Birch Pine Purpleheart Aged Plaster PaintBlack";
 const string Glasses="Auto Glass Quartz BlueGlass GreenGlass YellowGlass SmokyGlass BrownGlass VintageGlass VioletGlass";
 const string Metals="Auto Iron Lead BlackBronze Bronze Steel OldCopper Gold PaintBlack";
 const string Cloths="Auto TileRed PaintRed PaintGreen DaubGreen PaintBlue Purpleheart PaintViolet DaubOrange PaintYellow";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size of the plan, %","Размер плана, %",100,70,160),Slider("storeys","Storeys of the main part (0: as the kind)","Этажей в главной части (0 — как у вида)",0,0,6),Slider("high","Height of the storeys, %","Высота этажей, %",100,80,140),
  Menu("roof","Roof","Крыша",Roofs),Slider("pitch","Steepness of the roof, %","Крутизна крыши, %",100,50,180),Menu("dome","Domes","Купола",YesNo),Menu("balu","Balustrades on the roof","Балюстрады на крыше",YesNo),Menu("figures","Statues","Статуи",YesNo),
  Menu("order","Order of the columns","Ордер колонн",Orders),Menu("shaft","Columns","Стволы колонн",Shafts),Menu("frieze","Frieze","Фриз",Friezes),Menu("base","Ground storey","Нижний этаж",Bases),Menu("hood","Over the windows","Над окнами",Hoods),Menu("frame","Frames of the windows","Наличники окон",Frames),Menu("awning","Awnings","Маркизы",YesNo),
  Slider("lit","Lit windows, %","Светящихся окон, %",0,0,100),Menu("doors","Doors (full and half size)","Двери (в полный рост и половину)",Doors0),Menu("ground","Round the house","Вокруг дома",Grounds),new ShapeParameter{Id="text",Label=Lang.L("Words on the front (empty: as the kind)","Надпись на фасаде (пусто — как у вида)"),Type=ParameterType.TextInput,Default=""},Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("wall","Walls","Стены",Some(Stones)),Menu("wall2","Ground storey and base","Нижний этаж и цоколь",Some(Stones)),Menu("trim","Columns and frames","Колонны и наличники",Some(Stones)),Menu("cover","Roof material","Материал крыши",Some(Covers)),Menu("wood","Doors and furniture","Двери и мебель",Some(Woods)),Menu("glass","Glass","Стекло",Some(Glasses)),Menu("metal","Metal","Металл",Some(Metals)),Menu("cloth","Awnings, flags, cloth","Маркизы, флаги, ткань",Some(Cloths)),Check("gold","Gilded capitals and letters","Позолота капителей и букв",false),Check("mirror","Mirrored","Зеркально",false)};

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
 // Small letters 5 high: the letter, its width and its five rows, the dots of a row as one digit 0..V.
 const string TinyFont="A325755 B365656 C334443 D365556 E374647 F374644 G334553 H355755 I111111 J311152 K355655 L344447 M5HRLHH N49DB99 O325552 P365644 Q469967 R365655 S334216 T372222 U355557 V355552 W5HHLLA X355255 Y355222 Z371247 "
  +"0375557 1326227 2361247 3361216 4355711 5374616 6334652 7371222 8325252 9325316 .100001 ,200012 !111101 ?361202 -300700 '111000 :101010 +302720 &44A4A5 (212221 )221112 "
  +"А325755 Б374656 В365656 Г374444 Д566AVH Е374647 Ё374647 Ж5LELLL З361216 И499BD9 Й499BD9 К355655 Л437999 М5HRLHH Н355755 О325552 П375555 Р365644 С334443 Т372222 У355316 Ф5ELLE4 Х355255 Ц4999F1 Ч355711 Ш5LLLLV Щ5LLLLV Ъ466232 Ы5HHTLT Ь344656 Э361316 Ю5INLNI"
  +" Я335355 %351245 ";
 static string[]TinyLetters(string text)
 {
  var rows=new string[5];
  foreach(char ch in(text??"").ToUpperInvariant())
  {
   string bits=ch==' '?"200000":null;
   foreach(string s in TinyFont.Split(' '))if(bits==null&&s.Length>6&&s[0]==ch)bits=s.Substring(1);
   if(bits==null)continue;
   int w=bits[0]-'0';
   for(int r=0;r<5;r++)
   {
    int v="0123456789ABCDEFGHIJKLMNOPQRSTUV".IndexOf(bits[1+r]);
    if(rows[r]?.Length>0)rows[r]+=".";
    for(int b=w-1;b>=0;b--)rows[r]+=(v>>b&1)!=0?'#':'.';
   }
  }
  for(int r=0;r<5;r++)rows[r]=rows[r]??"";
  return rows;
 }
 // ---- round and slanted shapes ----
 static double Radius(double[]p,double y)
 {
  if(y<p[0]||y>p[p.Length-2])return 0;
  for(int i=0;i+3<p.Length;i+=2)
   if(y<=p[i+2]&&p[i+2]>p[i])return p[i+1]+(p[i+3]-p[i+1])*(y-p[i])/(p[i+2]-p[i]);
  return p[p.Length-1];
 }
 static double[]Smooth(double[]p,int steps=6)
 {
  int n=p.Length/2;var o=new List<double>();
  double Y(int i)=>p[Clamp(i,0,n-1)*2];double R(int i)=>p[Clamp(i,0,n-1)*2+1];
  for(int i=0;i+1<n;i++)
   for(int k=0;k<steps;k++)
   {
    double t=k/(double)steps,m0=(R(i+1)-R(i-1))/Max(1e-6,Y(i+1)-Y(i-1))*(Y(i+1)-Y(i)),m1=(R(i+2)-R(i))/Max(1e-6,Y(i+2)-Y(i))*(Y(i+1)-Y(i));
    double a=t*t*t,b=t*t;
    o.Add(Y(i)+(Y(i+1)-Y(i))*t);o.Add(Max(0,(2*a-3*b+1)*R(i)+(a-2*b+t)*m0+(3*b-2*a)*R(i+1)+(a-b)*m1));
   }
  o.Add(Y(n-1));o.Add(R(n-1));
  return o.ToArray();
 }
 static void Lathe(Pen g,double cx,double cz,double[]prof,byte c,double hollow=0,Func<double,double,byte>paint=null)
 {
  double r=0;for(int i=1;i<prof.Length;i+=2)r=Max(r,prof[i]);
  g.Fill(cx-r,prof[0],cz-r,cx+r,prof[prof.Length-2],cz+r,(x,y,z)=>
  {
   double q=Sqrt(Sq(x-cx)+Sq(z-cz)),m=Radius(prof,y);
   if(q>m&&!(m>0.4&&Abs(x-cx)<=0.51&&Abs(z-cz)<=0.51)||hollow>0&&y>prof[0]+hollow&&q<m-hollow)return 0;
   return paint==null?c:paint(y,Atan2(z-cz,x-cx));
  });
 }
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
  static readonly int[]Low={85,85,80,80,80,80,80,80,85,85,85,80,80,80,80,80,85,80,80,80,90,80,80};
  // order, fluted, frieze, ground storey (0 smooth 1 lines 2 blocks), over the windows, frames, awnings, statues
  static readonly string[]Usual={"4 2 1 1 1 2 0 1","3 1 1 0 1 1 0 0","4 2 2 1 2 2 0 1","4 2 2 0 1 2 0 1","1 1 1 0 0 4 0 0","4 1 4 0 1 1 0 0","2 2 3 0 1 1 0 0","1 1 5 0 0 1 0 0","1 1 1 2 6 2 0 0","4 2 2 1 1 2 0 1","3 2 1 2 1 1 0 0",
   "4 2 4 1 1 2 1 0","5 1 4 0 0 1 1 0","1 1 5 0 0 1 0 0","4 2 2 0 0 1 0 0","3 1 4 0 3 2 1 0","3 2 2 1 1 1 0 0","3 1 2 0 0 2 0 0","3 1 1 1 2 1 0 0","2 1 3 1 1 3 0 0","3 1 2 1 6 2 0 1","5 1 4 0 3 2 0 1","2 1 2 1 1 4 0 0"};
  static readonly string[]Blocks0={// walls | ground storey | columns and frames | roof | wood | glass | metal | cloth
   "ChalkBricks|Phyllite|Chalk|TileBrown|Walnut|SmokyGlass|Bronze|PaintRed","RedBrick|Limestone|Chalk|OldCopper|Walnut|Glass|Iron|PaintBlue","Limestone|LimeBricks|Limestone|Lead|Oak|Glass|Lead|PaintBlue","WhiteMarble|WhiteMarble|Chalk|Lead|Bronze|SmokyGlass|Bronze|PaintRed","Granite|GraniteBricks|BauxiteBricks|TileRed|Ebony|Glass|Iron|TileRed",
   "Travertine|RedBrick|Chalk|TileRed|Walnut|SmokyGlass|Iron|TileRed","Limestone|Limestone|Chalk|Lead|Walnut|Glass|Bronze|DaubGreen","RedBrick|RedBrick|KimberRaw|OldCopper|Walnut|YellowGlass|Bronze|DaubGreen","Sandstone|SandBricks|Limestone|TileOrange|Walnut|Glass|Iron|TileRed","Chalk|Granite|Chalk|Lead|Walnut|Glass|Bronze|PaintBlue","Suevite|GraniteBricks|Limestone|Lead|Ebony|SmokyGlass|Iron|PaintBlue",
   "Limestone|LimeBricks|Limestone|Andesite|Walnut|Glass|Iron|PaintRed","CreamBrick|Limestone|Chalk|OldCopper|Walnut|Glass|OldCopper|PaintGreen","Chalk|OldCopper|Chalk|Andesite|Walnut|Glass|OldCopper|PaintGreen","Plaster|DaubLight|Plaster|Lead|Ebony|Glass|Iron|PaintBlue","DaubOrange|TileRed|DaubLight|TileGray|Walnut|Glass|Iron|PaintGreen",
   "LimeBricks|Granite|Limestone|OldCopper|Oak|Glass|Bronze|PaintBlue","TanBrick|Limestone|Limestone|TileRed|Oak|Glass|Iron|DaubGreen","Plaster|Limestone|Chalk|Slate|Walnut|Glass|Lead|PaintBlue","Granite|GraniteBricks|Limestone|OldCopper|Oak|Glass|Iron|PaintBlue","DaubYellow|Suevite|Plaster|Lead|Walnut|Glass|Iron|PaintRed","DaubLight|Travertine|Plaster|OldCopper|Walnut|Glass|Bronze|TileRed","RedBrick|Limestone|Limestone|Lead|Ebony|Glass|PaintBlack|PaintBlue"};
  static readonly string[]Worte={"SUPREME COURT|ВЕРХОВНЫЙ СУД","COUNTY COURT|ОКРУЖНОЙ СУД","PALACE OF JUSTICE|ДВОРЕЦ ПРАВОСУДИЯ","EQUAL JUSTICE UNDER LAW|ПРАВОСУДИЕ ДЛЯ ВСЕХ","COURT|СУД","BANK|БАНК","SAVINGS BANK|СБЕРЕГАТЕЛЬНЫЙ БАНК","FARMERS BANK|КРЕСТЬЯНСКИЙ БАНК","BANK|БАНК","STOCK EXCHANGE|БИРЖА","MINT|МОНЕТНЫЙ ДВОР","GRAND STORE|УНИВЕРМАГ","MAGASIN|УНИВЕРМАГ","DEPARTMENT STORE|МАГАЗИН","STORE|МАГАЗИН","DEPARTMENT STORE|УНИВЕРМАГ","POST OFFICE|ПОЧТАМТ","PUBLIC LIBRARY|БИБЛИОТЕКА","EMBASSY|ПОСОЛЬСТВО","CUSTOM HOUSE|ТАМОЖНЯ","MINISTRY|МИНИСТЕРСТВО","CASINO|КАЗИНО","POLICE|ПОЛИЦИЯ"};
  int ground,basisK;string wort;bool kuppeln,baluK,figuren;
  /// <summary>Grand stairs that are built by hand: the part, the storey they begin on and their place.</summary>
  readonly List<(Mass m,int i,(int,int,int,int)r)>prunk=new List<(Mass,int,(int,int,int,int))>();
  void Setup()
  {
   var u=Array.ConvertAll(Usual[kind].Split(' '),int.Parse);var b=Blocks0[kind].Split('|');string Id(string menu,int i)=>a.Text(menu)=="Auto"?b[i]:a.Text(menu);ordK=a["order"]>0?a["order"]:u[0];schaftK=a["shaft"]>0?a["shaft"]:u[1];friesK=a["frieze"]>0?a["frieze"]:u[2];basisK=a["base"]>0?a["base"]-1:u[3];hoodK=a["hood"]>0?new[]{0,1,2,3,6}[a["hood"]-1]:u[4];frameK=a["frame"]>0?new[]{1,2,3,4,0}[a["frame"]-1]:u[5];markise=a["awning"]>0?a["awning"]==1:u[6]>0;figuren=a["figures"]>0?a["figures"]==1:u[7]>0;kuppeln=a["dome"]!=2;baluK=a["balu"]!=2;goldK=a.On("gold");
   S=Ma(Id("wall",0));S2=Ma(Id("wall2",1));S3=Ma("Shale");T=Ma(Id("trim",2));R=Ma(Id("cover",3));R2=Like(R);string d=Id("wood",4);W=Ma(d);W2=Ma(d=="Bronze"?"BlackBronze":Kin(d,0));G=Ma(Id("glass",5));M=Ma(Id("metal",6));C=Ma(Id("cloth",7));C2=Ma("Plaster");F=M;L=Ma("Plaster");Fl=Ma("Oak");P=Ma("Granite");P2=Ma("Andesite");Wa=Ma("BlueGlass");Lt=Ma("YellowGlass");k1=T;k2=T;k3=Like(T);k4=Like(T,1);schrift=goldK?Ma("Gold"):Ma("Shale");Back=Like(T);Ma("Dirt");
   kx=a["size"]/100.0;ky=Max(a["high"],Low[kind])/100.0;roofK=new[]{0,1,3,4,9,8}[a["roof"]];pitchK=a["pitch"];lit=a["lit"];doorsOpen=a["doors"]==0;inside=a["inside"]==0;roomsK=a["inside"]==2?3:a["inside"];ground=a["ground"];wort=a.Text("text")!=""?a.Text("text"):Lang.L(Worte[kind].Split('|')[0],Worte[kind].Split('|')[1]);rim=1;pane=2;rail=6;doorKind=1;head=2;more=Klas;feuer=true;
  }
  /// <summary>What stands on the plot.</summary>
  public void Plan()
  {
   Setup();switch(kind){case 0:Supreme();break;case 1:County();break;case 2:Palais();break;case 3:Forum();break;case 4:Rough();break;case 5:Loggia();break;case 6:Tempel();break;case 7:Jewel();break;case 8:Palazzo();break;case 9:Exchange();break;case 10:Mint();break;case 11:Rotunda();break;case 12:Nouveau();break;case 13:Chicago();break;case 14:CastIron();break;case 15:London();break;case 16:Post0();break;case 17:Library();break;case 18:Embassy();break;case 19:Customs();break;case 20:Ministry();break;case 21:Casino();break;case 22:Police();break;}
   Do(6,Rooms);if(ground>0)Platz0();
  }
  public void Go(int at){g=home.At(at,0,0);shift=at;foreach(var m in all)most=Max(most,m.Y1);most+=B(14);DoAll();}
  // ---- parts these buildings share ----
  /// <summary>The foot of a house below its raised floor, a little wider than the walls, with a moulding on top.</summary>
  static string Z1(double v)=>v.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture);
  /// <summary>A porch without a back wall of its own, so that the front behind it keeps its doors and windows.</summary>
  void Vorhalle(Mass p)=>Do(2,()=>g.Box(p.x0+p.th,p.ys[0],p.z1-p.th,p.x1-p.th,p.Y1-Slab,p.z1,0));
  void Keller(Mass m,byte c){if(m.low<1)return;Do(1,()=>{int o=V(3,2,1,0),h=m.low;if(m.rund>0){Drum(g,m.mx,m.mz,0,h,m.rr+o,Wall0+o,m.rund>1?m.rund:0,c);return;}Shell(g,m.x0-o,m.z0-o,m.x1+o,m.z1+o,0,h,Wall0+o,c);int e=V(2,1,0,0),t=V(4,2,1,1);Shell(g,m.x0-o-e,m.z0-o-e,m.x1+o+e,m.z1+o+e,h-t,h,V(4,3,1,1),T);});}
  /// <summary>The ground storey of another stone up to y1, with joints as the base wants them, and a band over it.</summary>
  void Unten(Mass m,int y1,double high=0.62,int art=-1,bool band=true)
  {
   byte c=S2;if(art<0)art=basisK;Do(3,()=>{byte l1=Like(m.wall),l2=Like(m.wall,1);bool Wand(byte b)=>b==m.wall||b!=0&&(b==l1||b==l2);int h=Max(3,B(high)),l=2*h;if(m.rund>0){for(int x=m.x0;x<m.x1;x++)for(int z=m.z0;z<m.z1;z++){double d=m.Weit(x,z);if(d>m.rr||d<m.rr-1.02)continue;for(int y=m.low;y<y1;y++)if(Wand(g.Get(x,y,z)))g.Set(x,y,z,art>0&&Q<2&&(y-m.low)%h==h-1?(byte)0:c);}return;}for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int y=m.low;y<y1;y++){int i=(y-m.low)/h;bool fuge=art>0&&Q<2&&(y-m.low)%h==h-1;for(int x=0;x<n;x++){if(!Wand(w.Get(x,y,0)))continue;bool st=art==2&&Q<2&&(Min(x,n-1-x)+(i%2==0?0:h))%l==l-1;w.Set(x,y,0,fuge||st?(byte)0:Q>1&&art>0&&(y-m.low)%2==1&&Hash01(x/2,y,3)<0.3?Like(c):c);}}}});if(band)Reif(m,y1+V(3,2,1,0),V(6,4,1,1),V(3,2,1,0),T);
  }
  /// <summary>The upper end of a front: an entablature within the last storey, a balustrade over it.</summary>
  void Oben1(Mass m,double e,int k,int mask=15,int frieze=0,string text=null,bool balu=true){int eh=Max(V(8,4,2,1),B(e));Gebaelk(m,m.Y1-eh,eh,Min(ordK,4),frieze==0?friesK:frieze,mask,text);if(balu&&baluK)Balu(m,m.Y1,k,mask);}
  int Eh(double e)=>Max(V(8,4,2,1),B(e));
  /// <summary>A flat roof of sheets with a low rim.</summary>
  void Platt(Mass m){if(roofK>1){Dach(m,5,0.5,0.1);return;}Flach(m,1,0.12,0,Ma("Andesite"),T);}
  /// <summary>A mansard or whatever roof was asked for, over the parapet.</summary>
  void Hoch1(Mass m,int kd,double pitch,double over=0.05,double ends=-1,double far=-99){Dach(m,kd,pitch,over,ends,0,T,0.12,far);}
  static string Summe(string st,int from){var q=st.Split(' ');double s=0;for(int i=from;i<q.Length;i++)s+=Num(q[i]);return s.ToString("0.0#",System.Globalization.CultureInfo.InvariantCulture);}
  static string Teil1(string st,int from,int n=99){var q=st.Split(' ');var l=new List<string>();for(int i=from;i<Min(q.Length,from+n);i++)l.Add(q[i]);return string.Join(" ",l);}
  /// <summary>Two rows of columns in a hall, as far in from its long walls as ein says; k spaces between them.</summary>
  void Saeulen(Mass m,int lev,double ein,int k,double thick,bool alongX,int order=0)=>Do(6,()=>{if(Q>1||roomsK>2||lev>=m.N)return;if(order==0)order=ordK;int y=m.ys[lev],h=m.ys[lev+1]-Slab-y,d=B(thick),n=alongX?m.x1-m.x0-2*m.th:m.z1-m.z0-2*m.th,e=B(ein);for(int i=1;i<k;i++)foreach(int f in new[]{0,1}){int u=Edge(n,k,i)-d/2+m.th,v=f==0?m.th+e:(alongX?m.z1-m.z0:m.x1-m.x0)-m.th-e-d;int x=m.x0+(alongX?u:v),z=m.z0+(alongX?v:u);if(!Platz(g,x-2,x+d+2,z-2,z+d+2,y))continue;Saeule(g,x,y,z,h,d,order,schaftK);}});
  /// <summary>An opening through the floors of the storeys from lev0 to lev1, round if rund, with a railing round it; the storeys are galleries then.</summary>
  /// <summary>Opens the ceiling under a dome, so that one looks up into it from the hall.</summary>
  void Blick(double cx,double cz,double r,int y0,int y1,double kup=0)=>Do(6,()=>{if(Q>1||roomsK>2)return;int f=(int)r+3;for(int x=-f;x<f;x++)for(int z=-f;z<f;z++){double d=Sqrt(Sq(x+0.5)+Sq(z+0.5));int px=(int)cx+x,pz=(int)cz+z;if(d<r)g.Box(px,y0,pz,px+1,y1+(int)(kup*Sqrt(1-Sq(d/r))),pz+1,0);else if(d<r+V(3,2,1,1)&&g.Get(px,y0,pz)!=0)g.Box(px,y0-V(2,1,0,0),pz,px+1,y0+1,pz+1,T);}});
  readonly Dictionary<Mass,List<Kern>>schaechte=new Dictionary<Mass,List<Kern>>();
  List<Kern>Schacht(Mass m)=>schaechte.TryGetValue(m,out var l)?l:new List<Kern>();
  /// <summary>A stairwell with half-turn stairs, T, and lifts, s, through all the storeys of a box; its doors look to the side turn. The place is that of its middle, inside the walls.</summary>
  Kern Treppenhaus(Mass m,double cx,double cz,int turn,string what)
  {
   int t=V(4,2,1,1),b=t,d=2*t+2*B(1.1)+B(2);foreach(char q in what)b+=t+(q=='T'?B(2.2):B(1.6));int dx=turn%2==0?b:d,dz=turn%2==0?d:b,x0=Clamp(X(cx)-dx/2,m.x0+m.th,m.x1-m.th-dx),z0=Clamp(X(cz)-dz/2,m.z0+m.th,m.z1-m.th-dz);var k=new Kern{x0=x0,z0=z0,x1=x0+dx,z1=z0+dz,turn=turn,what=what};if(!schaechte.TryGetValue(m,out var l))schaechte[m]=l=new List<Kern>();l.Add(k);if(Q>1||roomsK>2)return k;for(int i=0;i+1<m.N;i++)prunk.Add((m,i,(k.x0,k.z0,k.x1,k.z1)));
   Do(6,()=>{var w=Face(g,k.x0,k.z0,k.x1,k.z1,turn);byte st=Ma("Steel"),ld=Ma("Lead");for(int i=0;i<m.N;i++){int y=m.ys[i],yc=m.ys[i+1]-Slab,yn=i+1<m.N?m.ys[i+1]:yc,at=t;w.Box(0,y,0,b,yn,d,L);foreach(char q in what){int e=at+(q=='T'?B(2.2):B(1.6)),mid=(at+e)/2,dw=B(0.55);if(q=='T'){w.Box(at,y,t,e,yc,d-t,0);w.Box(mid-dw,y,0,mid+dw,y+B(2.2),t,0);if(Q==0)Zarge(w,mid-dw,mid+dw,y,y+B(2.2));if(i+1<m.N)Podest(w.At(at,0,t),0,0,y,yn,false,P,i+2==m.N,true,yn-yc);}else{w.Box(at,i>0?y-Slab:y,t,e,yn,t+B(1.6),0);Lift(w,mid,y,i==0,false,at,e,st,ld);}foreach(double z in new[]{-0.7,-0.2}){w.Where(mid,B(z),out int px,out int pz);ways.Add((px,pz,y));}at=e+t;}}});return k;
  }
  void Lichthof(Mass m,double x0,double z0,double x1,double z1,int lev0,int lev1,bool rund)=>Do(6,()=>{if(Q>1||roomsK>2)return;int ax=X(x0),az=X(z0),bx=X(x1),bz=X(z1);foreach(var k in Schacht(m))bz=Min(bz,k.z0-B(1.7));if(bz-az<B(2))return;double cx=(ax+bx)/2.0,cz=(az+bz)/2.0,rx=(bx-ax)/2.0,rz=(bz-az)/2.0;bool In(double x,double z)=>rund?Sq((x-cx)/rx)+Sq((z-cz)/rz)<1:Abs(x-cx)<rx&&Abs(z-cz)<rz;for(int i=lev0;i<=Min(lev1,m.N-1);i++){int y=m.ys[i],rh=V(16,8,4,2);for(int x=ax-3;x<bx+3;x++)for(int z=az-3;z<bz+3;z++){if(In(x+0.5,z+0.5)){g.Box(x,y-Slab-V(2,1,0,0),z,x+1,y,z+1,0);continue;}bool rand=In(x+1.5,z+0.5)||In(x-0.5,z+0.5)||In(x+0.5,z+1.5)||In(x+0.5,z-0.5);if(!rand||g.Get(x,y-1,z)==0)continue;g.Box(x,y-Slab-V(4,2,0,0),z,x+1,y,z+1,T);g.Box(x,y+rh-V(2,1,1,1),z,x+1,y+rh,z+1,M);if((x+z)%V(4,3,1,1)==0)g.Box(x,y,z,x+1,y+rh,z+1,M);else g.Box(x,y,z,x+1,y+V(2,1,1,1),z+1,M);}}});
  /// <summary>A little round temple: a ring of columns under a dome.</summary>
  void Tempelchen(double cx,double cz,int y,double r,double high,int n)=>Do(5,()=>{int h=B(high),d=Max(1,(int)(r*0.26));Drum(g,cx,cz,y,y+V(8,4,1,1),r+V(4,2,1,0),0,0,T);if(Q>1)n=Min(n,6);for(int i=0;i<n;i++){double an=(i+0.5)*2*PI/n;Saeule(g,(int)Round(cx+Sin(an)*(r-d*0.6)-d/2.0),y+V(8,4,1,1),(int)Round(cz-Cos(an)*(r-d*0.6)-d/2.0),h-V(8,4,1,1),d,ordK,schaftK);}for(int i=0;i<V(10,5,2,1);i++)Drum(g,cx,cz,y+h+i,y+h+i+1,r+V(1+i/2,1+i/2,1,0),0,0,T);int y1=y+h+V(10,5,2,1),hh=(int)(r*1.05);for(int i=0;i<=hh;i++)Drum(g,cx,cz,y1+i,y1+i+1,Max(0.8,r*Sqrt(Max(0,1-Sq(i/(double)(hh+0.5))))),0,0,Q<2&&i%V(6,3,1,1)==0?R2:R);Knopf(cx,cz,y1+hh,B(1.1));});
  /// <summary>Double stairs: one flight up to a landing, two back along its sides to the next storey. cx: the middle, z0: where they begin, in blocks of the plan; they go up away from the front.</summary>
  void Prunktreppe(Mass m,int lev,double cx,double z0,double wide=2.2,double seite=1.3){if(lev+1>=m.N)return;int c=X(cx),zz=X(z0),ya=m.ys[lev],yb=m.ys[lev+1],hw=B(wide/2),sw=B(seite),gap=V(3,2,1,1),rise=V(8,4,2,1),run=V(8,4,2,1),k=(int)Ceiling((yb-ya)/(double)rise),k1a=(k+1)/2,k2a=k-k1a,z1=zz+k1a*run,la=B(1.4),z2=z1+la,W0=hw+gap+sw,zEnd=z1-k2a*run;if(z2>m.z1-m.th||c-W0<m.x0+m.th||c+W0>m.x1-m.th||Q>1||roomsK>2)return;prunk.Add((m,lev,(c-W0,Min(zz,zEnd)-B(1.2),c+W0,z2)));Do(6,()=>{byte st=Ma("WhiteMarble"),tep=C;g.Box(c-W0,yb-Slab-V(6,3,0,0),Min(zz+B(0.5),zEnd),c+W0,yb,z2,0);for(int i=0;i<k1a;i++){int y=ya+(i+1)*rise;g.Box(c-hw,Max(ya,y-3*rise),zz+i*run,c+hw,y,zz+(i+1)*run,st);g.Box(c-hw*6/10,y-1,zz+i*run,c+hw*6/10,y,zz+(i+1)*run,tep);}int ym=ya+k1a*rise;g.Box(c-W0,ym-V(6,3,1,1),z1,c+W0,ym,z2,st);g.Box(c-W0+3,ym-1,z1+3,c+W0-3,ym,z2-3,tep);foreach(int f in new[]{-1,1}){int a0=f<0?c-W0:c+hw+gap,a1=a0+sw;for(int i=0;i<k2a;i++){int y=Min(yb,ym+(i+1)*rise),zb=z1-i*run;g.Box(a0,Max(ya,y-2*rise),zb-run,a1,y,zb,st);int inn=f<0?a1-V(2,1,1,1):a0;g.Box(inn,y+V(14,7,3,2),zb-run,inn+V(2,1,1,1),y+V(16,8,4,2),zb,W);for(int z=zb-run;z<zb;z+=V(4,2,1,1))g.Box(inn,y,z,inn+1,y+V(14,7,3,2),z+1,M);}int e=f<0?c-hw:c+hw-V(2,1,1,1);for(int i=0;i<k1a;i++){int y=ya+(i+1)*rise;g.Box(e,y+V(14,7,3,2),zz+i*run,e+V(2,1,1,1),y+V(16,8,4,2),zz+(i+1)*run,W);for(int z=zz+i*run;z<zz+(i+1)*run;z+=V(4,2,1,1))g.Box(e,y,z,e+1,y+V(14,7,3,2),z+1,M);}}int ze=Min(zz+B(0.5),zEnd);int rh=V(16,8,4,2);for(int x=c-hw-gap;x<c+hw+gap;x++)if(g.Get(x,yb-1,ze-1)!=0){g.Box(x,yb+rh-V(2,1,1,1),ze-1,x+1,yb+rh,ze,W);if(x%V(4,3,1,1)==0)g.Box(x,yb,ze-1,x+1,yb+rh,ze,M);}foreach(int f in new[]{-1,1}){int x=f<0?c-W0-1:c+W0;for(int z=ze;z<z2;z++)if(g.Get(x,yb-1,z)!=0&&g.Get(x,yb,z)==0){g.Box(x,yb+rh-V(2,1,1,1),z,x+1,yb+rh,z+1,W);if(z%V(4,3,1,1)==0)g.Box(x,yb,z,x+1,yb+rh,z+1,M);}}for(int x=c-W0;x<c+W0;x++)if(g.Get(x,yb-1,z2)!=0&&g.Get(x,yb,z2)==0){g.Box(x,yb+rh-V(2,1,1,1),z2,x+1,yb+rh,z2+1,W);if(x%V(4,3,1,1)==0)g.Box(x,yb,z2,x+1,yb+rh,z2+1,M);}foreach(int f in new[]{0,1}){int xx=f==0?c-W0+sw/2:c+W0-sw/2;ways.Add((xx+shift,ze-B(0.6),yb));}ways.Add((c+shift,zz-B(0.6),ya));steps.Add((c-W0+shift,ze-B(1),c+W0+shift,ze,yb));steps.Add((c-hw+shift,zz-B(1.1),c+hw+shift,zz,ya));fluege.Add((c-W0+shift,ze,c+W0+shift,z2,ya));});}
  /// <summary>A round corner or tower with rows of windows. r in blocks of the plan; it is open to the rooms behind it.</summary>
  Mass Ecke(double x,double z,double r,int y,string st,string rows,int cnt,double phase){var m=Haenge(x,z,r,y,st,0,0,0,1.4);var l=rows.Split(' ');for(int i=0;i<m.N;i++)Kranz1(m,i,cnt,phase,l[Min(i,l.Length-1)]);return m;}
  /// <summary>Windows round a tower at cnt places where the air before them is free; a word as for the straight walls.</summary>
  void Kranz1(Mass m,int lev,int cnt,double phase,string word)=>Do(4,()=>
  {
   if(word=="-")return;var q=word.Substring(1).Split(':');double lo=q.Length>1?Num(q[1]):0.9,hi=q.Length>2?Num(q[2]):2.7;int y=m.ys[lev]+B(lo),h=Min(m.ys[lev+1]-Slab-V(4,2,1,1),m.ys[lev]+B(hi))-y,n=Max(1,B(Num(q[0])*Min(1.2,kx)));if(h<V(6,3,2,1))return;for(int i=0;i<cnt;i++)
   {
    double an=(phase+4.0*i/cnt)*PI/2,sx=Sin(an),sz=-Cos(an);bool ok=true;foreach(double d in new[]{0.3,0.9}){int x=(int)Floor(m.mx+sx*(m.rr+d*U)),z=(int)Floor(m.mz+sz*(m.rr+d*U));ok&=g.Get(x,y+h/2,z)==0&&!all.Exists(o=>o!=m&&o.hollow&&o.Ist(x,z)&&y+h>o.low&&y<o.Y1);}foreach(double u in new[]{-0.5,0,0.5}){double b=an+u*(n+4)/m.rr;ok&=g.Get((int)Floor(m.mx+Sin(b)*(m.rr-Vd(2.5,1.5,0.9,0.5))),y+h/2,(int)Floor(m.mz-Cos(b)*(m.rr-Vd(2.5,1.5,0.9,0.5))))!=0;}if(!ok)continue;bool shop=word[0]=='Q'||word[0]=='C';int hd="rRAJY".IndexOf(word[0])>=0?2:0,up=Rise(hd,n/2.0,(n&1)==0?0.5:0);
    var o1=new Win{r=n/2.0,head=hd,h=Max(1,h-up),back=V(3,2,1,0),glass=1,G=Pane(i+lev*5),B=F,M=F,T=shop?F:T,S=T,cols=n>V(14,7,9,9)?shop?3:2:1,rows=shop?V(30,15,0,0):V(14,7,0,0),frame=Q<2?1:0,step=Q==0?new[]{-1,-1}:Q==1?new[]{-1}:new int[0],sill=V(2,1,0,0),so=V(2,1,0,0),key=hd==2&&Q<2};PutRound(g,m.mx,m.mz,m.rr,m.rund==8?8:0,an,y,o1,Wall0+V(3,1,1,1));
   }
  });
  /// <summary>A pointed cap on a tower: a cone, or a pyramid on a square one.</summary>
  void Spitzdach(double cx,double cz,int y,double r,int h,int sides,byte c)=>Do(2,()=>{int sh=V(4,3,2,1),run=V(3,2,1,1);byte c2=Like(c);for(int i=0;i<h;i++){double u=i/run*run/(double)h,q=Max(0.8,r*(0.85*(1-u)+0.15*Pow(1-u,3))),q2=Max(0.8,r*(0.85*(1-Min(1,u+run/(double)h))+0.15*Pow(1-Min(1,u+run/(double)h),3)));int f=(int)q+2;for(int x=(int)Floor(cx)-f;x<cx+f;x++)for(int z=(int)Floor(cz)-f;z<cz+f;z++){double d=Off(x+0.5-cx,z+0.5-cz,sides);if(d>q||d<=q2-sh&&i>V(2,1,1,0))continue;g.Set(x,y+i,z,Hash01((x+900)/V(5,3,2,2),i/run,z/V(5,3,2,2))<0.2?c2:c);}}Knopf(cx,cz,y+h,B(1.2));});
  /// <summary>A round shield of baked clay with leaves on a wall; at in blocks along the plan.</summary>
  void Medaillon(Mass m,int s,double at,int y,double r0,byte c)=>Do(5,()=>{var w=Of(m,s);int cx=X(at)-(s%2==0?m.x0:m.z0);if(s==1||s==2)cx=m.Long(s)-cx;double r=r0*U;int f=(int)r+2;for(int x=-f;x<f;x++)for(int v=-f;v<f;v++){double u=x+0.5,z=v+0.5,d=Sqrt(u*u+z*z),an=Atan2(z,u);bool on=d<r*0.3||d>r*0.78&&d<r||d<r*0.74&&d>r*0.36&&Cos(an*6)>(Q<2?-0.1:-1);if(d<r&&w.Get(cx+x,y+v,0)!=0&&w.Get(cx+x,y+v,-1)==0)w.Box(cx+x,y+v,on?-V(2,1,1,1):0,cx+x+1,y+v+1,1,on?c:Like(c));}});
  /// <summary>A roof of glass and iron over a door, held by chains.</summary>
  void Vordach(Mass m,int s,double at,double wide,double deep,int y)=>Do(7,()=>{if(Q>2)return;var w=Of(m,s);int o=s%2==0?m.x0:m.z0,c=X(at)-o,hw=B(wide/2),d=B(deep),t=V(2,1,1,1);if(s==1||s==2)c=m.Long(s)-c;for(int x=-hw;x<hw;x++)for(int z=0;z<d;z++){double u=Abs(x+0.5)/hw;if(z>d*(1-0.35*u*u))continue;bool rand=z+1>d*(1-0.35*u*u)-1||x==-hw||x==hw-1;int yy=y+z/V(5,3,2,2);if(w.Get(c+x,yy,-z-1)!=0)continue;w.Set(c+x,yy,-z-1,rand||(x+400)%V(10,5,3,3)==0?M:G);if(rand)w.Set(c+x,yy+t,-z-1,M);}foreach(int x in new[]{-hw*7/10,hw*7/10})for(int z=0;z<d*8/10;z++){int yy=y+z/V(5,3,2,2)+1+(d*8/10-z)*8/10;w.Box(c+x,yy,-z-1,c+x+1,yy+V(2,2,1,1),-z,M);}});
  /// <summary>Lamps, benches and tubs with trees before a front.</summary>
  void Platz0(){int x0=int.MaxValue,x1=int.MinValue,z0=int.MaxValue;foreach(var m in all){x0=Min(x0,m.x0);x1=Max(x1,m.x1);z0=Min(z0,m.z0);}double a0=x0/(kx*U),a1=x1/(kx*U),zz=(z0-B(5.4))/(kx*U);int k=Max(1,(int)((a1-a0)/5));for(int i=0;i<=k;i++){double x=a0+(a1-a0)*i/k;int cx=X(x),cz=X(zz);Kandelaber(cx,cz,0,3,Lt);if(ground>1&&i<k){double xm=a0+(a1-a0)*(i+0.5)/k;if(Abs(xm-(a0+a1)/2)<2.2)continue;Bank(xm,zz);Kuebel(xm-1.6,zz);Kuebel(xm+1.6,zz);}}}
  // ---- courts and money ----
  void Supreme()
  {
   string st=St("4.6 4 4"),ob=Teil1(st,1);if(ob==""){ob="4";st+=" 4";}string mitte=Teil1(st,0,1)+" "+Summe(st,1);double e=1.15;var a0=Bx(0,1,5.8,16,0,st,0,-1,"OODO");var b0=Bx(5.8,2,13.4,15,0,st,0,-1,"SOOXOD");var c=Bx(13.4,0,25.4,19,0,mitte,0,-1,"YC");var b1=Bx(25.4,2,33,15,0,st,0,-1,"ROOXDO");var a1=Bx(33,1,38.8,16,0,st,0,-1,"OODO");c.haupt=true;b0.use="RXOODO";var p=Bx(14.4,-2.2,24.4,0,0,Teil1(st,0,1),0,-1,"-");foreach(var m in new[]{a0,b0,c,b1,a1}){Unten(m,m.ys[1]);Oben1(m,e,m==c?5:m==b0||m==b1?4:3);}
   Unten(p,p.Y1);Balu(p,p.Y1,4,11);Axen(p,0,3,"=w1.3:1:3.2 J2:0:3.5 w1.3:1:3.2");Axen(p,1,1,"w1.1:1:3.2");Axen(p,3,1,"w1.1:1:3.2");Do(6,()=>{if(Q>1||roomsK>2)return;int cx=X(19.4),hw=B(1.2);g.Box(cx-hw,p.ys[0],p.z1-p.th-2,cx+hw,p.ys[0]+B(3),c.z0+c.th+2,0);for(int z=p.z1-p.th-2;z<c.z0+c.th+2;z++)g.Box(cx-hw,p.ys[0]-1,z,cx+hw,p.ys[0],z+1,P);foreach(int d in new[]{-B(1),0,B(1)})ways.Add((cx+shift,c.z0+d,p.ys[0]));});
   foreach(int s in new[]{0,2})foreach(var m in new[]{a0,b0,b1,a1}){bool br=m==b0||m==b1;int k=br?4:3;Axen(m,s,k,"w1.1:1:3.1",(br?"W":"B")+"1.1:0.7:2.5","w1.1:0.7:2.4");Ordnung(m,s,k,m.ys[1]+V(3,2,1,0),m.Y1-Eh(e),br?'p':'h',0.62,0,br?null:i=>i==1||i==2);if(!br)Ordnung(m,s,1,m.ys[1]+V(3,2,1,0),m.Y1-Eh(e),'p',0.85);}foreach(var(m,s)in new[]{(a0,1),(a1,3)}){Axen(m,s,6,"w1.1:1:3.1","K1.1:0.7:2.5 W1.1:0.7:2.5","K1.1:0.7:2.4 w1.1:0.7:2.4");Ordnung(m,s,6,m.ys[1]+V(3,2,1,0),m.Y1-Eh(e),'p',0.62);}
   int y1=c.ys[1],yt=c.Y1-Eh(e);Axen(c,0,3,"-","A2.2:0.6:6.4");Axen(c,2,3,"w1.3:1:3.1","A2.2:1.2:6.4");foreach(int s in new[]{1,3})Axen(c,s,6,"-","- - A1.6:1.6:6");Portikus(c,0,19.4,9.8,1.9,y1+V(4,2,1,1),yt,8,0.78,Eh(e),'g',0,true,2,wort,figuren?2:1,0.42);Ordnung(c,2,3,y1+V(3,2,1,0),yt,'P',0.6);
   foreach(var m in new[]{a0,b0,b1,a1})Hoch1(m,13,0.8);Platt(c);double cx0=(c.x0+c.x1)/2.0,cz0=X(13);int ya=c.Y1,pod=B(1.7);if(kuppeln){double r=Min(X(4.5),(c.x1-c.x0)/2.0-B(0.8));Do(2,()=>{int h0=(int)(r+V(12,6,2,1));Shell(g,(int)cx0-h0,(int)cz0-h0,(int)cx0+h0,(int)cz0+h0,ya,ya+pod,Wall0,S);g.Box((int)cx0-h0-V(2,1,0,0),ya+pod-V(4,2,1,1),(int)cz0-h0-V(2,1,0,0),(int)cx0+h0+V(2,1,0,0),ya+pod,(int)cz0+h0+V(2,1,0,0),T);});Kuppel(cx0,cz0,ya+pod,r,B(3.4),12,1,0.98,R,T,1.6);Blick(cx0,cz0,r-V(9,5,1,1),ya-Slab,ya+pod+2);if(figuren)foreach(int fx in new[]{-1,1})foreach(int fz in new[]{-1,1})Denkmal((int)(cx0+fx*(r+V(6,3,1,0))),ya+pod,(int)(cz0+fz*(r+V(6,3,1,0))),B(0.4),B(1.6),0,fz<0?0:2,T);}Freitreppe(p,0,19.4,4,0,p.ys[0],S2,false);Prunktreppe(c,0,19.4,9.2,2.6,1.5);Grund(c,"Y","z7.4(C,Y)");Pforte(c,b0,11.1);Pforte(c,b1,11.1);Saeulen(c,0,1.5,6,0.62,false,2);Lampen1(p,0,19.4,1.9);
  }
  /// <summary>Two lamps on the wall beside a door.</summary>
  void Lampen1(Mass m,int s,double at,double apart,byte li=0,double high=2.3)=>Do(7,()=>{if(Q>2)return;if(li==0)li=Lt;var w=Of(m,s);int o=s%2==0?m.x0:m.z0,c=X(at)-o;if(s==1||s==2)c=m.Long(s)-c;int y=m.ys[0]+B(high),d=B(apart),l=V(6,3,1,1),r=V(3,2,0,0);foreach(int x in new[]{c-d-1,c+d}){if(w.Get(x,y,0)==0||w.Get(x,y,-2)!=0)continue;if(Q==2){w.Set(x,y,-1,li);continue;}w.Box(x,y-V(5,3,0,0),-l,x+V(2,1,1,1),y-V(3,2,0,0),0,M);for(int a0=-r;a0<r;a0++)for(int b0=0;b0<2*r;b0++)for(int c0=-r;c0<r;c0++)if(Sq(a0+0.5)+Sq(b0+0.5-r)+Sq(c0+0.5)<=r*r+0.3)w.Set(x+a0+V(1,0,0,0),y-V(3,2,0,0)+b0,-l+c0,li);}});
  void County()
  {
   string st=St("4.2 4");int y=B(1.3);double e=1.1;var m=Bx(0,0,20,15,y,st,0,-1,"YOOXOD");Keller(m,S2);Oben1(m,e,7);Platt(m);if(roofK!=1)Hoch1(m,5,0.42,0.5);foreach(int s in new[]{0,1,2,3}){int k=s%2==0?7:5;Axen(m,s,k,s==0?"W1.25:0.8:2.8 W1.25:0.8:2.8 W1.25:0.8:2.8 J1.9:0:3.4":s==2?"W1.25:0.8:2.8 W1.25:0.8:2.8 W1.25:0.8:2.8 D1.5:0:2.9":"W1.25:0.8:2.8","R1.25:0.8:2.6");Ordnung(m,s,k,m.ys[0],m.Y1-Eh(e),'p',0.6,0,i=>s!=0||i<2||i>5);if(m.N>1)for(int i=1;i<m.N;i++)Belt(m,m.ys[i],V(4,2,1,1),V(2,1,1,0),T);}
   Portikus(m,0,10,8.8,2.9,m.ys[0],m.Y1-Eh(e),4,0.85,Eh(e),'g',0,false,2,wort,figuren?2:1,0.46);Do(1,()=>g.Box(X(5.6),0,m.z0-B(2.9),X(14.4),y,m.z0,S2));Freitreppe(m,0,10,7,B(2.9),y,S2);Freitreppe(m,2,10,2.4,0,y,S2,false);int yt=m.Y1;if(kuppeln){var t=Bx(6.8,4.4,13.2,10.8,yt+B(roofK==1?0:0.9),"3",0,-1,"");Do(1,()=>Shell(g,t.x0,t.z0,t.x1,t.z1,yt,t.low,Wall0,S));Gebaelk(t,t.Y1-B(0.6),B(0.6),2,1);for(int s=0;s<4;s++){Uhr2(t,s,t.low+B(1.25),0.85);Ordnung(t,s,1,t.low,t.Y1-B(0.6),'p',0.6,1);}if(baluK)Balu(t,t.Y1,2);Kuppel((t.x0+t.x1)/2.0,(t.z0+t.z1)/2.0,t.Y1,X(2.3),B(3),8,2,1.1,R,T,1.2);}
   Grund(m,"z5.6(x6.8(O,x13.2(Y,O)),z8.8(c,x6.8(O,x13.2(X,O))))","z5.6(x6.8(O,x13.2(D,O)),z8.8(c,x13.2(C,O)))");
  }
  void Palais()
  {
   string st=St("4.8 4.4");int y=B(1.7);double e=1.3;var m=Bx(5,0,27,14,y,st,0,-1,"YCCOOD");var a0=Bx(0,-1.4,5,15,y,st,0,-1,"OXOD");var a1=Bx(27,-1.4,32,15,y,st,0,-1,"OXOD");foreach(var q in new[]{m,a0,a1}){Keller(q,S2);Unten(q,q.ys[1],0.6,basisK==0?0:1);Oben1(q,e,q==m?9:2,15,q==m?2:0,q==m?wort:null);}
   Axen(m,0,9,"R1.35:0.8:3.4 R1.35:0.8:3.4 R1.35:0.8:3.4 J1.6:0:3.6","V1.3:0.6:2.8");Axen(m,2,9,"w1.3:0.9:3.2","w1.3:0.7:2.8");Ordnung(m,2,9,m.ys[1],m.Y1-Eh(e),'p',0.6);foreach(var(q,s)in new[]{(a0,1),(a1,3)}){Axen(q,s,6,"R1.3:0.8:3.4","W1.2:0.6:2.8");Ordnung(q,s,6,q.ys[1],q.Y1-Eh(e),'p',0.6);}foreach(var q in new[]{a0,a1}){Axen(q,0,1,"N1.7:0.7:3.6","L2.6:0.5:2.9");Axen(q,2,2,"w1.2:0.9:3.2","w1.2:0.7:2.8");Ordnung(q,0,1,q.ys[1],q.Y1-Eh(e),'P',0.6);}
   // the giant columns stand before the wall on the ground storey pushed forward
   var v=Bx(5,-1.4,27,0,y,Teil1(st,0,1),0,-1,"-");Keller(v,S2);Unten(v,v.Y1,0.6,1);Axen(v,0,9,"Y1.5:0:3.4");Vorhalle(v);Portikus(m,0,16,22,1.4,m.ys[1],m.Y1-Eh(e),10,0.82,Eh(e),'f',0,false,2,wort);if(baluK)Balu(m,m.Y1,9,1,0,B(1.4));Platt(m);foreach(var q in new[]{a0,a1})Hoch1(q,13,0.8);if(roofK!=1)Dach(m,5,0.45,-0.0+0.01,-1,0,T,0.1);if(figuren)for(int i=0;i<10;i+=3)Denkmal(X(5)+Edge(X(27)-X(5),9,i),m.Y1,m.z0-B(0.9),B(1.05),B(1.8),i%2==0?0:6,0,T);Freitreppe(v,0,16,16,0,y,S2);Prunktreppe(m,0,16,6.6,2.6,1.5);Grund(m,"x12(C,x20(Y,C))","x12(C,x20(z5(D,Y),C))");foreach(var q in new[]{a0,a1}){Pforte(m,q,8.4);Grund(q,"z6.4(O,O)");}
  }
  void Forum()
  {
   int y=B(2.1);double e=1.35;var t=Bx(10.6,0,25.4,21,y,Summe(St("5 4.6"),0),0,-1,"YC");string st=St("4.4 3.9");var a0=Bx(0,4.4,10.6,17,y,st,0,-1,"ORXODO");var a1=Bx(25.4,4.4,36,17,y,st,0,-1,"OSXODO");a1.use="ODXOOO";foreach(var q in new[]{t,a0,a1}){Keller(q,S2);Oben1(q,q==t?e:1,4,15,0,null,q!=t);}
   Portikus(t,0,18,14.8,4,t.ys[0],t.Y1-Eh(e),8,0.95,Eh(e),'g',0,false,2,wort,figuren?2:1,0.44);Dreieck(t,2,t.Y1,0.44,1,1);Dach(t,4,0.44,0.35,0,0,R);Do(1,()=>g.Box(t.x0-V(3,2,1,0),0,t.z0-B(4),t.x1+V(3,2,1,0),y,t.z0,S2));Axen(t,0,3,"=- D2.2:0:4.6 -");foreach(int s in new[]{1,3}){Axen(t,s,6,"- - - W1.4:5.6:7.6");Ordnung(t,s,6,t.ys[0],t.Y1-Eh(e),'p',0.8);}Axen(t,2,3,"W1.5:1:3.6");foreach(var q in new[]{a0,a1}){foreach(int s in new[]{0,2}){Axen(q,s,4,"W1.2:0.8:3","w1.2:0.7:2.6");Ordnung(q,s,4,q.ys[0],q.Y1-Eh(1),'p',0.55);}Axen(q,q==a0?1:3,4,"W1.2:0.8:3","w1.2:0.7:2.6");Ordnung(q,q==a0?1:3,4,q.ys[0],q.Y1-Eh(1),'p',0.55);Platt(q);if(roofK!=1)Hoch1(q,5,0.3);}
   Freitreppe(t,0,18,12.4,B(4),y,S2);if(figuren&&Q<3)foreach(int f in new[]{-1,1})Denkmal(X(18)+f*(X(6.2)+V(12,6,2,1)/2+V(1,1,0,0)),y+V(4,2,1,0),t.z0-B(4)-B(1.2),B(0.9),B(1.9),f<0?6:0,0,T);Grund(t,"z6.8(Y,z16.6(C,x15.6(O,x20.4(K,O))))");Pforte(t,a0,5.7);Pforte(t,a1,5.7);foreach(var q in new[]{a0,a1}){double o=q==a0?0:25.4;string f="z7.8(c,x"+Z1(o+5.3)+"(z12.4(O,O),z12.4(O,X)))";Grund(q,f,f.Replace("X","R"));}
  }
  void Rough()
  {
   string st=St("4.2 4 3.7");int y=B(0.8);int sk=a["base"]==1?6:7;var m=Bx(0,0,19,14,y,st,0,sk,"YOXCODOO");var g1=Bx(0.8,-1.6,7,0,y,st,0,sk,"");var t=Bx(8,-2.4,13,2.6,y,st+" 4 3.6",0,sk,"YOOXQ");Grund(t,"Y","L","X","Q");t.haupt=true;foreach(var q in new[]{m,g1,t}){Keller(q,S2);for(int i=1;i<q.N;i++)Belt(q,q.ys[i],V(5,3,1,1),V(2,1,1,0),T);}pitchK=pitchK*1;Dach(m,5,1.05,0.45);Dach(g1,4,1.35,0.35,0.3,0,T,0.6,1);Dach(t,5,2.1,0.45);var r=Ecke(18.6,0.6,2.3,y,st+" 1.6","w1.1:0.9:2.8 w1.1:0.9:2.8 r1:0.9:2.8 -",8,0);Keller(r,S2);Spitzdach(r.mx,r.mz,r.Y1,r.rr+B(0.45),B(4.6),0,R);Reif(r,r.Y1,V(5,3,1,1),V(3,2,1,0),T);
   Axen(m,0,3,"=U2:0.9:3 - -","=U2:0.8:2.9 - -","=r1.2:0.8:2.6 - -");Axen(g1,0,1,"U3:0.8:3.1","U3:0.7:3","L3:0.7:2.8");foreach(int s in new[]{1,3})Axen(m,s,4,"U2.1:0.9:3","U2.1:0.8:2.9","r1.2:0.8:2.6");Axen(m,2,6,"w1.2:0.9:2.8 w1.2:0.9:2.8 d1.5:0:2.7","r1.2:0.8:2.7");Axen(t,0,1,"J2.4:0:3.5","U2.4:0.8:3","r1.5:0.8:2.8","-","A2.8:0.5:3.1");foreach(int s in new[]{1,3})Axen(t,s,1,"-","r1.2:0.8:2.7","r1.2:0.8:2.7","-","A2.8:0.5:3.1");Axen(t,2,1,"-","-","-","-","A2.8:0.5:3.1");if(t.N>3)for(int s=0;s<4;s++)Uhr2(t,s,t.ys[t.N-2]+B(2),1.05);
   foreach(int x in new[]{t.x0,t.x1})foreach(int z in new[]{t.z0,t.z1}){double q=B(0.55);int yb=t.ys[t.N-1];Do(5,()=>{Drum(g,x,z,yb-B(0.7),yb,q*0.7,0,0,T);Drum(g,x,z,yb,t.Y1+B(0.9),q,0,0,S);});Spitzdach(x,z,t.Y1+B(0.9),q+V(3,2,1,0),B(1.7),0,R);}Stufen(10.5,-2.4,0,3.2,y,0,S2);Schorn(4,8.6,0.9,1.6,2,S2,0);Schorn(15.6,9.6,0.9,1.6,2,S2,0);Do(6,()=>{if(Q>1||roomsK>2)return;for(int i=0;i<g1.N;i++){int h=Min(B(2.9),g1.ys[i+1]-Slab-1-g1.ys[i]);g.Box(g1.x0+g1.th,g1.ys[i],g1.z1-g1.th,g1.x1-g1.th,g1.ys[i]+h,m.z0+m.th,0);g.Box(g1.x0+g1.th,g1.ys[i]-1,g1.z1-g1.th,g1.x1-g1.th,g1.ys[i],m.z0+m.th,Fl);}});Schild(t,0,10.5,t.ys[1]+B(0.12),wort,4,5,false);
   Treppenhaus(m,19,7.1,1,"T");Grund(m,"x8.8(z7(O,O),xa(c,ze(O,zf(k,X))))","x8.8(C,xa(c,ze(O,zf(k,R))))","x8.8(z7(D,O),xa(c,ze(O,zf(k,X))))");Do(6,()=>{if(Q>1||roomsK>2)return;for(int i=0;i<Min(t.N,m.N);i++){int c=X(10.5),hw=B(0.75),yy=t.ys[i];g.Box(c-hw,yy,t.z1-t.th-1,c+hw,yy+B(2.5),t.z1+1,0);foreach(int d in new[]{-B(1.2),0,B(1.2)})ways.Add((c+shift,t.z1+d,yy));tueren.Add((t,i,m,i));}});
  }
  void Loggia()
  {
   string st=St("4.8 5"),hs=Teil1(st,0,1)+" "+Summe(st,1)+" 3.2";if(st.IndexOf(' ')<0){st+=" 5";hs=Teil1(st,0,1)+" 5 3.2";}double e=0.95;int y=B(0.5);var l=Bx(0,2,6.2,20.4,y,st,0,-1,"OOODOX");var r=Bx(16,2,22.2,20.4,y,st,0,-1,"OEOLDO");var h=Bx(6.2,0,16,22.4,y,hs,0,-1,"GYR");h.haupt=true;foreach(var m in new[]{l,r,h}){Keller(m,S2);Unten(m,m.ys[1],0.8,basisK);Oben1(m,e,m==h?5:3);Hoch1(m,5,0.42,0.25);}
   for(int i=0;i<2;i++){var m=i==0?l:r;int s=i==0?1:3;Axen(m,s,7,"K1.4:0.7:3.6 w1.4:0.8:3.4 -","w1.4:0.6:3.4 w1.4:0.6:3.4 -");foreach(int q in new[]{0,2})Axen(m,q,3,"=w1.3:0.8:3.4 K1.3:0.7:3.6 w1.3:0.8:3.4","w1.2:0.6:3.4");Ordnung(m,s,7,m.ys[0],m.ys[1]-B(0.3),'p',0.6,1,null);foreach(double z in new[]{7.25,15.15}){var v=s==1?Bx(-0.9,z-1.7,0,z+1.7,y,Teil1(st,0,1),0,-1,""):Bx(22.2,z-1.7,23.1,z+1.7,y,Teil1(st,0,1),0,-1,"");Keller(v,S2);Unten(v,v.Y1,0.8,basisK);Axen(v,s,1,"w1.5:0.8:3.4");if(baluK)Balu(v,v.Y1,1,s==1?7:13);Portikus(m,s,z,3.4,0.9,m.ys[1],m.Y1-Eh(e),4,0.42,Eh(e),'b',0,true);Do(4,()=>{int yy=m.ys[1],c=X(z)-m.z0,hw=B(0.6);var w=Of(m,s);if(s==1)c=m.Long(s)-c;Pforte1(w,m,c-hw,c+hw,yy,yy+B(3),0,true,1,1);});Do(6,()=>{if(Q>1||roomsK>2)return;int xa=s==1?v.x1-v.th:m.x1-m.th,xb=s==1?m.x0+m.th:v.x0+v.th;g.Box(xa,v.ys[0],v.z0+v.th,xb,v.ys[0]+B(3),v.z1-v.th,0);g.Box(xa,v.ys[0]-1,v.z0+v.th,xb,v.ys[0],v.z1-v.th,Fl);});}}
   // the loggia at the front
   var p=Bx(5.6,-3.4,16.6,0,y,Teil1(st,0,1),0,-1,"-");Keller(p,S2);Unten(p,p.Y1,0.8,basisK);Vorhalle(p);Axen(p,0,3,"Y2:0:3.6");foreach(int s in new[]{1,3})Axen(p,s,1,"Y2:0:3.6");if(baluK)Balu(p,p.Y1,3,11);Portikus(h,0,11.1,10.6,3.2,h.ys[1],h.ys[1]+(int)Round(B(4.1)*ky),8,0.7,Eh(1.1),'f',0,true,2,wort);Axen(h,0,3,"J1.9:0:3.6","D1.7:0:3.4","w1.3:0.7:2.2");Axen(h,2,3,"R1.7:0.7:3.6","R1.7:0.7:3.6","w1.3:0.7:2.2");foreach(int s in new[]{1,3})Axen(h,s,9,"-","-","O1.1:0.8:2");Freitreppe(p,0,11.1,5,0,y,S2,false);Saeulen(h,0,1.6,7,0.6,false);Pforte(h,l,11.2);Pforte(h,r,11.2);Grund(l,"","z6.4(D,z14(O,O))");Lampen1(h,0,11.1,1.4);
  }
  void Tempel()
  {
   int y=B(1.4);double e=1.25;string h0=Summe(St("7.4"),0);if(Num(h0)>9)h0="9";var m=Bx(0,0,11,17,y,h0,0,-1,"GE");Keller(m,S2);Oben1(m,e,5,15,0,null,false);Portikus(m,0,5.5,11,3.6,m.ys[0],m.Y1-Eh(e),6,0.95,Eh(e),'g',0,false,2,wort,figuren?2:1,0.46);Do(1,()=>g.Box(m.x0-V(3,2,1,0),0,m.z0-B(3.6),m.x1+V(3,2,1,0),y,m.z0,S2));Dach(m,4,0.46,0.35,0,0,R);Dreieck(m,2,m.Y1,0.46,1,1);Axen(m,0,3,"=- D2:0:4.4 -");foreach(int s in new[]{1,3}){Axen(m,s,5,"W1.5:1.4:4.8");Ordnung(m,s,5,m.ys[0],m.Y1-Eh(e),'p',0.8);}Axen(m,2,3,"=- W1.6:1.4:4.8 -");Ordnung(m,2,3,m.ys[0],m.Y1-Eh(e),'p',0.8);Freitreppe(m,0,5.5,9,B(3.6),y,S2);Grund(m,"z11.6(G,x6(E,O))");Lampen1(m,0,5.5,1.6,0,2.6);
  }
  void Jewel()
  {
   string h0=Summe(St("8.8"),0);if(Num(h0)>12)h0="12";int y=B(0.5);var m=Bx(0,0,14,17,y,h0,0,4,"GE");var n=Bx(0,17,14,22.6,y,"4.4",0,4,"OOE");foreach(var q in new[]{m,n}){Keller(q,S2);Sockel(q,1,S2,true);Do(5,()=>{int yt=q.Y1;for(int s=0;s<4;s++){var w=Of(q,s);int len=q.Long(s),h=V(18,9,3,2);for(int i=0;i<h;i++){int o=V(1+i/3,1+i/2,i,i);bool zahn=i>h*3/10&&i<h*6/10;for(int x=-o;x<len+o;x++)if(w.Get(Clamp(x,0,len-1),yt-h+i,1)!=0&&(!zahn||(x+400)%V(8,4,2,2)<V(5,3,1,1)))w.Box(x,yt-h+i,-o,x+1,yt-h+i+1,0,T);}}});Platt(q);}
   foreach(int s in new[]{0,1}){int yl=m.low+(int)(B(3.4)*ky);Do(4,()=>{var w=Of(m,s);int len=m.Long(s),cnt=s==0?1:5;for(int i=0;i<cnt;i++){int a0=Edge(len,cnt,i),gap=Edge(len,cnt,i+1)-a0,wn=cnt==1?Min(B(8.4),len-B(3)):gap-B(0.8);if(((wn^gap)&1)==1)wn--;int x0=a0+(gap-wn)/2,up=Rise(2,wn/2.0,(wn&1)==0?0.5:0),hi=m.Y1-B(1.7)-yl;if(up>hi){wn=hi*2-2;x0=a0+(gap-wn)/2;up=Rise(2,wn/2.0,0.5);}var o=new Win{r=wn/2.0,head=2,h=Max(1,cnt==1?1:hi-up),back=V(5,3,1,0),glass=1,G=Pane(i),B=F,M=F,T=T,T2=S2,S=T,wedge=Q<2?25:0,step=Q==0?new[]{-1,-1,-1,-1,0,0,0,0,-1,-2}:Q==1?new[]{-1,-1,0,0,-1}:Q==2?new[]{0,0}:new int[0],tone=Q==0?new[]{T,T,S,S,T,T,S,S,T,T}:Q==1?new[]{T,T,S,S,T}:null,kind=5,cols=6,frame=Q<2?1:0,sill=V(3,2,1,0),so=V(2,1,1,0),sw=2};if(Q==2&&wn>4){o.lights=3;o.mull=1;o.Whole(0);}if(o.tone!=null)o.wedge=0;Put(w,2*x0+wn,yl,o,m.th);}});}Axen(m,0,5,"=- w1.3:0.9:2.8 D1.9:0:2.9 w1.3:0.9:2.8 -");Axen(m,3,5,"O2:4:6");foreach(double x in new[]{2,12})Medaillon(m,0,x,m.Y1-B(3.2),0.85,T);Axen(n,1,2,"w1.4:0.9:2.8");Axen(n,3,2,"w1.4:0.9:2.8");Axen(n,2,4,"w1.4:0.9:2.8 d1.2:0:2.4");Schild(m,0,7,m.low+(int)(B(3.05)*ky),wort,9,5,false);Freitreppe(m,0,7,3,0,y,S2,false);Lampen1(m,0,7,1.6);
  }
  void Palazzo()
  {
   string st=St("5 4.3 4");double e=1.5;int y=B(0.4);var m=Bx(0,0,18,15,y,st,0,-1,"YGOLDOOX");Keller(m,S2);Unten(m,m.ys[1],0.55,basisK);Ecken(m,V(9,5,2,1),V(1,1,0,0),T,true);Oben1(m,e,7,15,0,null,false);for(int i=2;i<m.N;i++)Belt(m,m.ys[i],V(5,3,1,1),V(2,1,1,1),T);Dach(m,5,0.36,0.95);for(int s=0;s<4;s++){int k=s%2==0?7:5;Axen(m,s,k,s==0?"R1.4:1:3.4 R1.4:1:3.4 R1.4:1:3.4 J2:0:3.9":s==2?"R1.3:1:3.4 R1.3:1:3.4 R1.3:1:3.4 d1.4:0:2.7":"R1.4:1:3.4",s==0?"X1.2:0.8:2.7 X1.2:0.8:2.7 X1.2:0.8:2.7 B1.3:0:2.8":"X1.2:0.8:2.7","W1.2:0.8:2.3");if(Q<2)Do(5,()=>{var w=Of(m,s);int len=m.Long(s);for(int i=0;i<k;i++){int c=Edge(len,k,i)+(Edge(len,k,i+1)-Edge(len,k,i))/2;bool glas=false;for(int z=0;z<m.th;z++){byte b0=w.Get(c,m.ys[0]+B(2.2),z);glas|=b0==G||b0==Lt||b0==F;}if(!glas||s%2==0&&i==k/2)continue;for(int x=c-B(0.62);x<c+B(0.62);x+=V(4,3,1,1))w.Box(x,m.ys[0]+B(1.05),-V(2,1,0,0),x+1,m.ys[0]+B(2.8),-V(1,0,0,-1),M);foreach(double v in new[]{1.05,1.9,2.75})w.Box(c-B(0.66),m.ys[0]+B(v),-V(2,1,0,0),c+B(0.66),m.ys[0]+B(v)+1,0,M);}});}
   Schild(m,0,9,m.ys[1]-B(0.75),wort,5,5,false);Treppenhaus(m,18,15,0,"T");Grund(m,"ze-2.6(x6.6(O,x11.4(Y,O)),ze(c,xa(x4.4(E,G),k)))","ze-2.6(x6.6(O,x11.4(D,O)),ze(c,xa(x7.6(O,O),k)))","ze-2.6(x6.6(L,x11.4(D,O)),ze(c,xa(x7.6(X,O),k)))");Stufen(9,0,0,2.6,y,0,S2);Lampen1(m,0,9,1.25);Fahne(X(9),X(3),m.Y1+B(1.4),4);
  }
  void Exchange()
  {
   string st=St("5.2 4.6");int y=B(2.1);double e=1.35;var f=Bx(0,0,23,7.6,y,st,0,-1,"YOODOR");var h=Bx(0,7.6,23,25,y,Summe(st,0),0,-1,"U");h.loft="v";foreach(var q in new[]{f,h}){Keller(q,S2);Oben1(q,e,q==f?7:7);}Platt(f);double hh=0.5;if(roofK==1)Platt(h);else{var was=(R,R2);R=R2=G;Dach(h,11,hh,0.02,0.02,G,T);(R,R2)=was;Sprossen(h);}
   Portikus(f,0,11.5,17.4,2.9,f.ys[0],f.Y1-Eh(e),6,1,Eh(e),'g',0,false,2,wort,figuren?2:1,0.42);Do(1,()=>g.Box(X(2.8),0,f.z0-B(2.9),X(20.2),y,f.z0,S2));Freitreppe(f,0,11.5,14.6,B(2.9),y,S2);Axen(f,0,7,"- J1.8:0:3.7","- A2:0.4:3.2");Ordnung(f,0,7,f.ys[0],f.Y1-Eh(e),'p',0.8,0,i=>i==0||i==7);foreach(int s in new[]{1,3}){Axen(f,s,2,"W1.5:0.9:3.4","w1.5:0.7:2.9");Ordnung(f,s,2,f.ys[0],f.Y1-Eh(e),'p',0.8);Axen(h,s,5,"A2.2:1:6.8");Ordnung(h,s,5,h.ys[0],h.Y1-Eh(e),'p',0.8);}Axen(h,2,6,"A2.2:1:6.8");Ordnung(h,2,6,h.ys[0],h.Y1-Eh(e),'p',0.8);Saeulen(h,0,2.6,6,0.75,true);Grund(f,"x5.6(O,x17.4(Y,O))","x5.6(O,x17.4(D,O))");Durch(f,h,11.5,0,2.2);if(figuren)foreach(double x in new[]{1.2,21.8})Denkmal(X(x),f.Y1,X(1),B(1.05),B(1.9),3,0,T);
  }
  void Mint()
  {
   string st=St("4.4 4 3.8");if(st.IndexOf(' ')<0)st+=" 4";double e=1.2;int y=B(0.5);var a0=Bx(0,0,6.4,14.4,y,st,0,-1,"OEXOLO");var c=Bx(6.4,2,24.6,14.4,y,st,0,-1,"YOODXO");var a1=Bx(24.6,0,31,14.4,y,st,0,-1,"EOOXOD");var p=Bx(6.4,0,24.6,2,y,Teil1(st,0,1),0,-1,"-");foreach(var m in new[]{a0,c,a1,p}){Keller(m,S2);Unten(m,m.ys[1],0.7,basisK);if(m!=p){Oben1(m,e,m==c?7:3,15);Platt(m);}}Portikus(c,0,15.5,18.2,2,c.ys[1],c.Y1-Eh(e),8,0.72,Eh(e),'f',0,false,2,wort);if(baluK){Balu(p,p.Y1,7,1);Balu(c,c.Y1,7,1,0,B(2));}
   Axen(p,0,7,"G1.3:0.9:3.1 G1.3:0.9:3.1 G1.3:0.9:3.1 J2:0:3.5");Axen(c,0,7,"Y1.8:0:3.3","W1.3:0.7:2.9","w1.3:0.6:2.2");Vorhalle(p);Axen(c,2,7,"G1.3:0.9:3.1","w1.3:0.7:2.9","w1.3:0.6:2.2");foreach(var m in new[]{a0,a1}){foreach(int s in new[]{0,2}){Axen(m,s,2,"G1.3:0.9:3.1","W1.3:0.7:2.9","w1.3:0.6:2.2");Ordnung(m,s,2,m.ys[1],m.Y1-Eh(e),'p',0.7,0,null);}int t=m==a0?1:3;Axen(m,t,5,"G1.3:0.9:3.1","W1.3:0.7:2.9","w1.3:0.6:2.2");Ordnung(m,t,5,m.ys[1],m.Y1-Eh(e),'p',0.7);}
   Freitreppe(p,0,15.5,4,0,y,S2,false);Lampen1(p,0,15.5,1.8);Grund(c,"z6.4(Y,z8.8(c,x12.4(O,x18.6(E,O))))","z6.4(x12.4(O,x18.6(D,O)),z8.8(c,x12.4(O,x18.6(X,O))))","z6.4(x12.4(O,x18.6(O,O)),z8.8(c,x12.4(X,x18.6(L,O))))");Pforte(c,a0,7.6);Pforte(c,a1,7.6);Fahne(X(15.5),X(5),c.Y1,4.4);
  }
  // ---- stores and houses of the city ----
  void Rotunda()
  {
   string st=St("5 5.2");double e=1.35;int y=B(0.4);var m=Bx(0,0,21,14,y,st,0,-1,"SS");var p=Bx(18.4,-2.2,24,3.4,y,st,0,-1,"S");p.use="YL";p.haupt=true;foreach(var q in new[]{m,p}){Keller(q,S2);Unten(q,q.ys[1],0.6,basisK);Oben1(q,e,q==m?5:2);Platt(q);}Axen(m,0,5,"=- Q2.7:0:3.6 D2:0:3.2 Q2.7:0:3.6 K1.4:0.6:3.6","=- A2.7:0.4:3.5 A2.7:0.4:3.5 A2.7:0.4:3.5 w1.3:0.7:2.6");Ordnung(m,0,5,m.ys[0],m.Y1-Eh(e),'P',0.55,0,i=>i<5);foreach(int s in new[]{1,2,3}){int k=s==2?6:4;Axen(m,s,k,s==2?"w1.4:0.9:3 w1.4:0.9:3 d1.4:0:2.6":"Q2.4:0:3.6","A2.2:0.6:3.4");Ordnung(m,s,k,m.ys[1],m.Y1-Eh(e),'p',0.6);}foreach(int s in new[]{0,1,3})Axen(p,s,1,"W1.5:0.9:3.2","W1.5:0.8:2.9");
   Tempelchen((p.x0+p.x1)/2.0,(p.z0+p.z1)/2.0,p.Y1,X(1.75),3.2,8);if(roofK!=1||true){var g0=Bx(5,2.6,16,8.4,m.Y1,"1",0,0,"");var was=(R,R2);R=R2=G;Dach(g0,3,0.5,0.02,0.02,G,M);(R,R2)=was;Sprossen(g0);Do(6,()=>{if(Q>1||roomsK>2)return;g.Box(g0.x0+g0.th,m.Y1-Slab,g0.z0+g0.th,g0.x1-g0.th,g0.Y1,g0.z1-g0.th,0);});}Dachschrift(m,0,10,m.Y1+B(baluK?1:0),wort,C);Lichthof(m,6,3.4,15,7.4,1,9,false);Prunktreppe(m,0,10.5,9.5,2.4,1.4);Stufen(9.4,0,0,3.4,y,0,S2);
  }
  void Nouveau()
  {
   string st=St("5 4.1 4.1 3.8");double e=1;int y=B(0.3);var m=Bx(0,0,25,20,y,st,0,-1,"SSSNSS");Keller(m,S2);Oben1(m,e,7);Platt(m);for(int s=0;s<4;s++){int k=s%2==0?7:6;string[]rows=new string[m.N];for(int i=0;i<m.N;i++)rows[i]=i==0?s==0?"- Q2.4:0:3.7 Q2.4:0:3.7 J2.7:0:4":s==2?"Q2.4:0:3.7 d1.6:0:2.7 Q2.4:0:3.7":"Q2.4:0:3.7":i==m.N-1?(s==0?"- ":"")+"A2.3:0.5:2.8":(s==0?"- ":"")+"C2.5:0.4:3.3";Axen(m,s,k,rows);Ordnung(m,s,k,m.ys[1],m.Y1-Eh(e),'p',0.55,0,i=>s!=0||i>0&&i<k);for(int i=1;i<m.N;i++)Belt(m,m.ys[i],V(5,3,1,1),V(2,1,1,0),T);int ss=s;if(Q<3)Do(5,()=>{var w=Of(m,ss);int n=m.Long(ss);for(int i=1;i<m.N-1;i++)for(int j=ss==0?1:0;j<(ss==0?k-1:k);j++){int a0=Edge(n,k,j)+B(0.5),a1=Edge(n,k,j+1)-B(0.5),yy=m.ys[i]+V(5,3,1,1);for(int x=a0;x<a1;x++){double u=Abs(x+0.5-(a0+a1)/2.0)/((a1-a0)/2.0);int o=V(3,2,1,1),hh=V(9,5,1,1);w.Box(x,yy+hh,-o,x+1,yy+hh+1,0,M);w.Box(x,yy,-o,x+1,yy+1,0,M);if(Q<2&&(Abs(Sin(u*9))<0.34||Abs(u*9%2-1)<0.2))w.Box(x,yy,-o,x+1,yy+hh,-o+1,M);}}});}
   foreach(double x in new[]{1,24}){var t=Ecke(x,1,2.6,y,st+" 1.8","Q1.7:0.3:3.7 C1.6:0.4:3.3 C1.6:0.4:3.3 A1.5:0.5:2.8 O0.8:0.5:1.4",8,0);Keller(t,S2);for(int i=1;i<=t.N;i++)Reif(t,i==t.N?t.Y1:t.ys[i],V(5,3,1,1),V(3,2,1,1),T);Kuppel(t.mx,t.mz,t.Y1,t.rr-V(3,2,0,0),B(0.7),8,0,1.15,R,T,0.9);}int yt=m.Y1;double cx=(m.x0+m.x1)/2.0;var kern=Treppenhaus(m,12.5,20,0,"sTs");double rl=Min(X(4.4),(kern.z0-m.z0-B(4.1))/2.0),cz=kern.z0-B(1.7)-rl;if(kuppeln){Kuppel(cx,cz,yt,rl+B(0.6),B(1.6),16,1,0.8,G,M,1.2);Blick(cx,cz,rl+B(0.6)-V(9,5,1,1),yt-Slab,yt+V(6,3,1,1));}double u1=kx*U;Lichthof(m,(cx-rl)/u1,(cz-rl)/u1,(cx+rl)/u1,(cz+rl)/u1,1,9,true);Grund(m,"ze(S,xa(Q,xb(k,O)))","ze(S,xa(Q,xb(k,T)))","ze(S,xa(O,xb(k,Q)))","ze(N,xa(K,xb(k,T)))");Vordach(m,0,12.5,4.4,1.7,m.low+B(3.9));Dachschrift(m,0,12.5,m.Y1+B(baluK?1:0),wort,Ma("Gold"));Stufen(12.5,0,0,4,y,0,S2);
  }
  void Chicago()
  {
   string st=St("5.2 3.9 3.9 3.9 3.9");int y=B(0.3);var m=Bx(0,0,22,18,y,st,0,-1,"SSSSNO");Keller(m,S2);int top=m.ys[Min(1,m.N)];Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=m.low;yy<top;yy++)if(w.Get(x,yy,0)==m.wall){w.Set(x,yy,0,S2);}}});Do(5,()=>{if(Q>1)return;for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),p=V(9,5,2,2);for(int x=0;x<n;x++)for(int yy=m.low;yy<top;yy++){int q=(Abs(2*x+1-n)/2)%p,v=(yy-m.low)%p;if(Abs(q-p/2)+Abs(v-p/2)==p/2&&w.Get(x,yy,0)==S2&&w.Get(x,yy,-1)==0)w.Set(x,yy,-1,S2);}}});for(int s=0;s<4;s++){int k=s==0?6:s==2?7:5;Axen(m,s,k,s==0?"=- Q2.9:0:3.9 Q2.9:0:3.9 D2.4:0:3.4 Q2.9:0:3.9 Q2.9:0:3.9":s==2?"w1.6:0.9:3 d1.6:0:2.7 w1.6:0.9:3":s==1?"Q2.8:0:3.9":"Q2.8:0:3.9",s==0?"=- C2.9:0.8:2.9 C2.9:0.8:2.9 C2.9:0.8:2.9 C2.9:0.8:2.9 C2.9:0.8:2.9":"C2.7:0.8:2.9");}for(int i=1;i<=m.N;i++)Reif(m,i==m.N?m.Y1-B(0.5):m.ys[i]+V(3,2,1,0),V(4,2,1,1),V(1,1,0,0),T);
   var t=Ecke(20.6,1.4,3.1,y,st,"J1.9:0:3.6 C1.9:0.8:2.9",8,0);Keller(t,S2);Do(3,()=>{for(int x=t.x0;x<t.x1;x++)for(int z=t.z0;z<t.z1;z++){double d=t.Weit(x,z);if(d<=t.rr&&d>t.rr-1.1)for(int yy=t.low;yy<top;yy++)if(g.Get(x,yy,z)==t.wall)g.Set(x,yy,z,S2);}});for(int i=1;i<=t.N;i++)Reif(t,i==t.N?t.Y1-B(0.5):t.ys[i]+V(3,2,1,0),V(4,2,1,1),V(1,1,0,0),T);Do(5,()=>{int yy=m.Y1,o=B(0.8),h=V(6,3,1,1);for(int x=m.x0-o;x<Max(m.x1,t.x1)+o;x++)for(int z=Min(m.z0,t.z0)-o;z<m.z1+o;z++){bool im=x>=m.x0-o&&x<m.x1+o&&z>=m.z0-o||t.Weit(x,z)<=t.rr+o;if(im)g.Box(x,yy,z,x+1,yy+h,z+1,x>=m.x0&&x<m.x1&&z>=m.z0?Ma("Andesite"):T);}});Schild(m,0,9,m.ys[1]-B(0.55),wort,9,5,false);Treppenhaus(m,11,18,0,"sTs");if(m.N>3){Lichthof(m,8,5,14,10.4,1,2,false);Kasten(8.4,13.4,5.2,3.8,2,S);}Vordach(m,0,9.17,3,1.4,m.low+B(3.7));Grund(m,"ze(S,xa(Q,xb(k,O)))","ze(S,xa(Q,xb(k,T)))","ze(S,xa(O,xb(k,Q)))");
  }
  void CastIron()
  {
   string st=St("5.2 4.4 4.2 4 3.8");int y=B(0.4);var m=Bx(0,0,13.4,22,y,st,0,-1,"SSSOOX");byte back=a.Text("wall")=="Auto"?Ma("RedBrick"):S2;Keller(m,Ma("Granite"));Do(3,()=>{foreach(int s in new[]{1,2,3}){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=m.low;yy<m.Y1;yy++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,Hash01((x+yy/V(4,2,1,1)%2*V(4,2,1,1))/V(8,4,2,1),yy/V(4,2,1,1),3)<0.16?Like(back):back);}});int k=5;for(int i=0;i<m.N;i++){int lev=i,e=i==m.N-1?Eh(1.3):Eh(0.75),y0=m.ys[i],y1=m.ys[i+1];Do(5,()=>{var w=Of(m,0);int n=m.Long(0);var h=Dritteln(e,1);var rows=Balken1(h[0],3);for(int q=0;q<h[1];q++)rows.Add(new Lz(0,k1));rows.AddRange(Sims1(h[2],lev==m.N-1?ordK:3));Krone(w,0,n,y1-e,rows,1,true,true);if(lev==m.N-1)Schmuck(n,y1-e+h[0],h[1],friesK,wort,0,(x,j,o,c)=>{if(o>0)w.Box(x,j,-o,x+1,j+1,0,c);else w.Set(x,j,0,c);});});Ordnung(m,0,k,y0+(i==0?0:V(2,1,0,0)),y1-e,'h',i==0?0.5:0.42,ordK);}
   string[]f=new string[m.N];for(int i=0;i<m.N;i++)f[i]=i==0?"Q1.9:0:4 Q1.9:0:4 D1.7:0:3.6":i==m.N-1?"r1.6:0.5:2.3":"r1.7:0.5:3";Axen(m,0,k,f);foreach(int s in new[]{1,3})Axen(m,s,6,"-","- w1.1:0.9:2.6 - w1.1:0.9:2.6");Axen(m,2,4,"d1.4:0:2.7 w1.2:0.9:2.6","w1.2:0.9:2.6");Treppenhaus(m,6.7,22,0,"Ts");Grund(m,"ze(S,xa(T,xb(k,Q)))","ze(S,xa(O,xb(k,Q)))","ze(S,xa(Q,xb(k,T)))");Platt(m);Do(5,()=>{var w=Of(m,0);int n=m.Long(0),hw=B(2.2),c=n/2,yy=m.Y1+V(2,1,0,0),hh=B(1);for(int x=c-hw;x<c+hw;x++){double u=Abs(x+0.5-c)/hw;int h=V(4,2,1,1)+(int)(hh*Sqrt(Max(0,1-u*u)));w.Box(x,yy,-V(3,2,1,0),x+1,yy+h,V(4,2,1,1),S);w.Box(x,yy+h,-V(5,3,1,0),x+1,yy+h+V(3,2,1,1),V(5,3,1,1),T);}foreach(int e in new[]{0,1}){int x=e==0?V(8,4,1,1):n-V(8,4,1,1);if(Q<2)Fiala(w,x,yy);}});Fluchttreppe(m);Stufen(6.7,0,0,2.6,y,0,S2);Kasten(4.6,17.4,4.2,3.6,2.2,back);
  }
  /// <summary>A little vase on a parapet.</summary>
  void Fiala(Pen w,int x,int y){w.Box(x-V(4,2,0,0),y,-V(2,1,0,0),x+V(4,2,0,0),y+V(10,5,0,0),V(6,3,0,0),T);Lathe(w,x,V(2,1,0,0),new double[]{y+V(10,5,0,0),Vd(2,1,0,0),y+V(13,6,0,0),Vd(1.6,1,0,0),y+V(18,9,0,0),Vd(4.4,2.3,0,0),y+V(21,11,0,0),Vd(3,1.6,0,0),y+V(26,13,0,0),Vd(0.8,0.8,0,0)},T);}
  /// <summary>Iron landings before the windows of the front with ladders between them.</summary>
  void Fluchttreppe(Mass m)=>Do(7,()=>{if(Q>2)return;var w=Of(m,1);int n=m.Long(1),a0=B(2),a1=B(5.4),d=B(0.9);for(int i=1;i<m.N;i++){int y=m.ys[i];for(int x=a0;x<a1;x++)for(int z=0;z<d;z++)if(Q>1||(x+z)%2==0||z%V(5,3,1,1)==0||x%V(8,4,1,1)==0)w.Set(x,y-1,-z-1,M);for(int x=a0;x<a1;x++){w.Set(x,y+V(15,8,3,2),-d,M);if(x%V(5,3,2,2)==0)w.Box(x,y-1,-d,x+1,y+V(15,8,3,2),-d+1,M);}foreach(int x in new[]{a0,a1-1})for(int z=0;z<d;z++){w.Set(x,y+V(15,8,3,2),-z-1,M);if(z%V(5,3,2,2)==0)w.Box(x,y-1,-z-1,x+1,y+V(15,8,3,2),-z,M);}if(i+1>=m.N)continue;int h=m.ys[i+1]-y,l=a1-a0-V(16,8,3,2);for(int j=0;j<h;j++){int x=i%2==0?a0+V(6,3,1,1)+j*l/h:a1-V(6,3,1,1)-j*l/h;foreach(int z in new[]{-d*6/10,-d*3/10})w.Box(x,y+j-1,z,x+V(2,1,1,1),y+j,z+1,M);if(j%V(4,2,1,1)==0)w.Box(x,y+j-1,-d*6/10,x+V(2,1,1,1),y+j,-d*3/10+1,M);}}});
  void London()
  {
   string st=St("5 4 3.7 3.4");double e=1;int y=B(0.3);var m=Bx(0,0,28,17,y,st,0,-1,"SSSSNO");var c=Bx(11,-1,17,0,y,st,0,-1,"");foreach(var q in new[]{m,c}){Keller(q,S2);Oben1(q,e,q==m?9:1);for(int i=1;i<q.N;i++)Belt(q,q.ys[i],V(6,4,1,1),V(3,2,1,0),T);}Hoch1(m,13,0.8);Platt(c);Do(6,()=>{if(Q>1||roomsK>2)return;for(int i=0;i<c.N;i++){int h=Min(B(3),c.ys[i+1]-Slab-1-c.ys[i]);g.Box(c.x0+c.th,c.ys[i],c.z1-c.th,c.x1-c.th,c.ys[i]+h,m.z0+m.th,0);g.Box(c.x0+c.th,c.ys[i]-1,c.z1-c.th,c.x1-c.th,c.ys[i],m.z0+m.th,Fl);}});
   for(int s=0;s<4;s++){int k=s%2==0?9:5;string x=s==0?"=":"";string R0(string q,string mid)=>s==0?"=- "+q+" "+q+" - - - "+q+" "+q+" -":q;Axen(m,s,k,s==2?"Q2.2:0:3.6 Q2.2:0:3.6 Q2.2:0:3.6 Q2.2:0:3.6 d1.6:0:2.7":R0("Q2.3:0:3.7",""),R0("L2:0.6:3",""),R0("S1.5:0.7:2.5",""),R0("r1.5:0.6:2.2",""));Ordnung(m,s,k,m.ys[1],m.Y1-Eh(e),'p',0.5,0,i=>s!=0||i>0&&i<4||i>5&&i<9);}Axen(c,0,1,"J3:0:4","L3.6:0.4:3.2","L3.6:0.4:2.9","A3:0.4:2.4");Dreieck(c,0,c.Y1,0.55,figuren?2:1,B(1));
   foreach(double px in new[]{0.8,27.2}){var t=Ecke(px,0.8,2.1,y,Hoeher(st,1.4),"Q1.4:0.2:3.7 r1.1:0.6:3 r1.1:0.6:2.7 r1:0.6:2.3",8,0);Keller(t,S2);for(int i=1;i<=t.N;i++)Reif(t,i==t.N?t.Y1:t.ys[i],V(6,4,1,1),V(3,2,1,1),T);Kuppel(t.mx,t.mz,t.Y1,t.rr-V(2,1,0,0),B(1.2),8,0,1.3,R,T,0.9);}if(kuppeln){int ya=m.Y1+B(roofK==1?0:2.2);Do(2,()=>{int h0=X(3.3);Shell(g,X(14)-h0,X(7.6)-h0,X(14)+h0,X(7.6)+h0,m.Y1,ya+B(0.6),Wall0,S);});Kuppel(X(14),X(7.6),ya+B(0.6),X(2.8),B(2.6),10,1,1.05,R,T,1.3);}Dachgauben(m);Schild(c,0,14,c.ys[1]+B(0.05),wort,5,5,false);Lichthof(m,10.4,3.6,17.6,10,1,2,false);Treppenhaus(m,14,17,0,"sTs");Grund(m,"ze(S,xa(Q,xb(k,O)))","ze(S,xa(Q,xb(k,T)))","ze(S,xa(O,xb(k,Q)))");Vordach(c,0,14,4,1.4,c.low+B(4.05));
  }
  /// <summary>Dormers on all the free sides of a mansard roof.</summary>
  void Dachgauben(Mass m,double wide=1.4,double step=3.1){if(roofK!=0&&roofK!=9)return;foreach(int s in new[]{0,2}){double a0=m.x0/(kx*U),a1=m.x1/(kx*U);int k=Max(1,(int)((a1-a0)/step));for(int i=0;i<k;i++)Gaube1(m,s,a0+(a1-a0)*(i+0.5)/k,wide);}}
  /// <summary>A dormer of stone with a round light on the steep part of a mansard.</summary>
  void Gaube1(Mass m,int s,double at,double wide)=>Do(5,()=>{if(m.roof==null||Q>2)return;var w=Of(m,s);int o=s%2==0?m.x0:m.z0,c=X(at)-o,wd=Max(3,B(wide))|1,y0=m.Y1+V(5,3,1,1),hh=B(1.45),up=wd/2,far=B(1.9);if(s==1||s==2)c=m.Long(s)-c;if(c-wd/2<B(0.6)||c+wd/2>m.Long(s)-B(0.6))return;w.Where(c,V(2,1,1,1),out int gx,out int gz);foreach(var q in all)if(q!=m&&q.hollow&&q.Ist(gx-shift,gz)&&q.Y1>y0)return;for(int z=V(2,1,0,0);z<far;z++)for(int x=-wd/2-V(2,1,0,0);x<=wd/2+V(2,1,0,0);x++){double u=Abs(x)/(wd/2.0+V(2,1,0,0)+0.5);int top=y0+hh+(int)Round(up*0.8*Sqrt(Max(0,1-u*u)));w.Where(c+x,z,out int px,out int pz);int dh=m.roof(px-shift,pz);if(dh==int.MinValue||dh>=top)continue;bool cheek=Abs(x)<=wd/2;for(int y=Max(y0-1,dh-V(4,2,1,1));y<top+V(2,1,1,1);y++){bool dach=y>=top,wand=cheek&&(Abs(x)>wd/2-V(3,2,1,1)||z<V(5,3,1,1));w.Set(c+x,y,z,dach?z<V(5,3,1,1)?T:R:wand?z<V(5,3,1,1)?T:S:(byte)0);}}var f=new Win{r=Max(0.5,wd/2.0-V(5,3,1,1)),head=2,h=Max(1,hh-V(8,4,1,1)),back=V(2,1,0,0),glass=1,G=Pane(c),B=F,M=F,T=T,S=T,cols=2,rows=V(9,5,0,0),frame=Q<2?1:0};Put(w.At(0,0,V(2,1,0,0)),2*c+1,y0+V(4,2,1,0),f,V(4,3,1,1));});
  void Post0()
  {
   string st=St("5.2 4.3");double e=1.25;int y=B(0.8);var m=Bx(0,0,22,15,y,st,0,-1,"UOOXDO");Keller(m,S2);Unten(m,m.ys[1],0.6,basisK);Oben1(m,e,7,15,2,wort);Platt(m);if(roofK!=1)Dach(m,5,0.36,0.02,-1,0,T,0.1);for(int s=0;s<4;s++){int k=s%2==0?7:5;Axen(m,s,k,s==0?"R1.8:0.7:3.8 R1.8:0.7:3.8 J1.9:0:4":s==2?"R1.8:0.7:3.8 R1.8:0.7:3.8 R1.8:0.7:3.8 d1.6:0:2.7":"R1.8:0.7:3.8","W1.3:0.7:2.8");Ordnung(m,s,k,m.ys[1],m.Y1-Eh(e),s==0?'h':'p',0.62);}Do(5,()=>{var w=Of(m,0);int n=m.Long(0),hw=B(2),c=n/2,yy=m.Y1,h=B(3.1);w.Box(c-hw,yy,-V(2,1,0,0),c+hw,yy+h,B(0.7),S);w.Box(c-hw-V(3,2,1,0),yy+h,-V(5,3,1,0),c+hw+V(3,2,1,0),yy+h+V(5,3,1,1),B(0.7)+V(2,1,0,0),T);});Do(7,()=>{var w=Of(m,0);int n=m.Long(0);var q=new Mass{x0=m.x0,z0=m.z0,x1=m.x1,z1=m.z1,th=m.th,wall=S,ys=m.ys};});Uhr2(m,0,m.Y1+B(1.95),0.95);if(figuren||kind==16)foreach(double x in new[]{-1.5,1.5})Adler(X(11)+B(x),m.Y1+B(3.1)+V(5,3,1,1),X(0)+B(0.35),V(20,10,4,2));Fahne(X(11),X(4),m.Y1,6);Freitreppe(m,0,11,10,0,y,S2);
   Prunktreppe(m,0,11,10.1,2,1.2);Grund(m,"z8.7(U,x7.2(Q,x14.8(c,O)))","x7.2(z7.5(O,O),x14.8(z5.8(D,c),z7.5(O,X)))");Lampen1(m,0,11,5.2);
  }
  /// <summary>An eagle with half-open wings; h: its height in voxels.</summary>
  void Adler(int x,int y,int z,int h)=>Do(8,()=>{byte c=goldK?Ma("Gold"):Ma("Bronze"),d=Like(c);if(d==c)d=Ma("BlackBronze");if(Q>1){g.Box(x-1,y,z,x+1,y+h,z+1,c);if(h>2)g.Box(x-2,y+h/2,z,x+2,y+h-1,z+1,d);return;}double k=h/18.0;Ball(g,x,y+7.5*k,z+0.5*k,3.1*k,5.4*k,2.9*k,c);Ball(g,x,y+14.8*k,z-1.2*k,1.9*k,2.2*k,2.3*k,c);Rod(g,x,y+11*k,z-0.2*k,x,y+14*k,z-0.8*k,2*k,1.6*k,c);Rod(g,x,y+14.6*k,z-3*k,x,y+13.6*k,z-4.4*k,0.9*k,0.6*k,d);foreach(int s in new[]{-1,1}){Rod(g,x+s*1.6*k,y,z,x+s*1.6*k,y+4*k,z,0.9*k,1.2*k,d);g.Fill(s<0?x-12*k:x+2*k,y+2*k,z-0.8*k,s<0?x-2*k:x+12*k,y+18*k,z+1.4*k,(a0,b0,c0)=>{double u=Abs(a0-x)/k-2,v=(b0-y)/k,hi=11.5+6.5*Sin(Min(1,u/7)*PI/2),lo=u<4?8.5-u*0.7:5.7+(u-4)*1.5;lo-=Mod((int)(u*1.2),2)*1.4;return u<9.4&&v<hi&&v>lo?v<lo+2.6&&Mod((int)(u*1.2),2)==0||Abs(v-(lo+hi)/2)<0.5?d:c:0;});}most=Max(most,y+h+3);});
  void Library()
  {
   string st=St("5.4");double e=1.05;int y=B(1.6);var m=Bx(0,0,19,11.4,y,st,0,4,"RRR");var p=Bx(6.4,-1.7,12.6,0,y,Teil1(st,0,1),S2,-1,"-");foreach(var q in new[]{m,p}){Keller(q,S2);Oben1(q,e,q==m?5:1,15,q==p?2:0,q==p?wort:null,false);}Ecken(m,V(9,5,2,1),V(1,1,0,0),T,true);Dach(m,5,0.42,0.75);Dreieck(p,0,p.Y1,0.5,1,B(3));Axen(m,0,5,"=L2.6:0.7:3.9 - - - L2.6:0.7:3.9","=W1.4:0.8:2.8 W1.4:0.8:2.8 W1.4:0.8:2.8 W1.4:0.8:2.8 W1.4:0.8:2.8");foreach(int s in new[]{1,3})Axen(m,s,3,"R1.7:0.8:3.8","W1.4:0.8:2.8");Axen(m,2,5,"R1.7:0.8:3.8","W1.4:0.8:2.8");
   Do(4,()=>{if(Q>2)return;var w=Of(p,0);int n=p.Long(0),hw=B(1.5),yy=p.ys[0],h=p.Y1-Eh(e)-yy;w.Box(n/2-hw-B(0.6),yy,0,n/2+hw+B(0.6),yy+h-V(1,1,0,0),p.th,0);});Do(5,()=>{var w=Of(p,0);int n=p.Long(0),d=Max(1,B(0.62)),h=p.Y1-Eh(e)-p.ys[0];foreach(int f in new[]{-1,1})Saeule(w,n/2+f*B(1.3)-d/2,p.ys[0],0,h,d,ordK,schaftK);});Do(4,()=>{var w=Of(m,0);int c=X(9.5)-m.x0,hw=B(0.95);g.Box(p.x0+p.th,p.ys[0],p.z1-p.th,p.x1-p.th,p.Y1-Eh(e),p.z1,0);if(Q<2&&(c*2!=m.Long(0))){}Pforte1(w,m,c-hw,c+hw,m.ys[0],m.ys[0]+B(3.4),0,true,1,1);});if(kuppeln){int yl=m.Y1+B(roofK==1?0:1.6);double cx=X(9.5),cz=X(5.7);Do(2,()=>Drum(g,cx,cz,m.Y1,yl,X(1.9),Wall0,0,S));Kuppel(cx,cz,yl,X(1.9),B(1.3),8,1,0.8,R,T,0.6);Blick(cx,cz,X(1.9)-V(9,5,1,1),m.Y1-Slab,yl+V(7,4,1,1));}
   Freitreppe(p,0,9.5,4.4,0,y,S2);Grund(m,"x6.4(R,x12.6(z7.8(Y,O),R))","x6.4(O,x12.6(c,O))");Schorn(15.6,7.4,0.8,1.3,1.8,S,0);
  }
  void Embassy()
  {
   string st=St("4.2 3.7");double e=0.95;int y=B(0.7);var m=Bx(0,9,21,19,y,st,0,-1,"YLDKMBOB");var l=Bx(0,0,5.4,9,y,Teil1(st,0,1),0,-1,"OK");var r=Bx(15.6,0,21,9,y,Teil1(st,0,1),0,-1,"OX");foreach(var q in new[]{m,l,r}){Keller(q,S2);Unten(q,q.ys[1],0.55,basisK,q==m);Oben1(q,e,q==m?7:2,q==m?15:q==l?11:11);Ecken(q,V(8,4,1,1),V(1,1,0,0),T,true);}Hoch1(m,13,0.8);Dachgauben(m,1.3,3);Platt(l);Platt(r);Axen(m,0,7,"- - W1.3:0:3 J1.8:0:3.4","V1.3:0.6:2.6 V1.3:0.6:2.6 V1.3:0.6:2.6 B1.5:0:2.7");Axen(m,2,7,"W1.4:0:3","V1.3:0.6:2.6 V1.3:0.6:2.6 V1.3:0.6:2.6 B1.5:0:2.7");foreach(int s in new[]{1,3})Axen(m,s,3,"W1.3:0.7:2.9","V1.3:0.6:2.6");foreach(var q in new[]{l,r}){Axen(q,0,2,"W1.2:0.7:2.9");foreach(int s in new[]{1,3})Axen(q,s,4,"R1.4:0:3 R1.4:0.7:3");}
   Do(5,()=>{int xa=l.x1,xb=r.x0,z=l.z0,d=V(8,4,2,1),h=B(2.6),c=(xa+xb)/2,hw=B(1.7);g.Box(xa,0,z,c-hw,h,z+d,S2);g.Box(c+hw,0,z,xb,h,z+d,S2);g.Box(xa,h,z-V(1,1,0,0),c-hw,h+V(3,2,1,1),z+d+V(1,1,0,0),T);g.Box(c+hw,h,z-V(1,1,0,0),xb,h+V(3,2,1,1),z+d+V(1,1,0,0),T);foreach(int x in new[]{c-hw-B(0.8),c+hw}){g.Box(x,0,z-V(2,1,0,0),x+B(0.8),h+B(0.7),z+d+V(2,1,0,0),T);if(Q<2)Lathe(g,x+B(0.4),z+d/2,new double[]{h+B(0.7),5.0*U/16,h+B(0.9),3.0*U/16,h+B(1.3),6.0*U/16,h+B(1.7),1.2*U/16},T);}if(Q<3)foreach(int f in new[]{-1,1})for(int i=0;i<hw;i++){int x=f<0?c-hw:c+hw-1,zz=z+d/2+i,hh=h-V(6,3,1,1)+i/4;for(int v=0;v<hh;v++)if(i%V(4,3,2,2)==0||v==hh-1||v==V(3,2,1,1)||v==hh/2)g.Set(x,v,zz,M);}});
   Freitreppe(m,0,10.5,4,0,y,S2,false);Grund(m,"x7(z14(D,K),x14(z14.2(Y,c),z14(L,M)))","z14.2(x7(B,x14(M,B)),z16.6(c,x7(B,x14(W,O))))");Vordach(m,0,10.5,3,1.5,m.low+B(3.6));Fahne(X(10.5),X(12),m.Y1+B(2.6),4);Lampen1(m,0,10.5,1.5);Schorn(4,14,0.8,1.6,1.8,S,0);Schorn(17,14,0.8,1.6,1.8,S,0);
  }
  void Customs()
  {
   string st=St("4.6 4.2");double e=1.15;int y=B(1.6);var m=Bx(0,0,20,20,y,st,0,-1,"UOXOOD");Keller(m,S2);Oben1(m,e,7);Platt(m);if(roofK!=1)Dach(m,5,0.3,0.02,-1,0,T,0.1);if(m.N>1)Belt(m,m.ys[1],V(4,2,1,1),V(2,1,1,0),T);for(int s=0;s<4;s++){Axen(m,s,7,s==0||s==2?"w1.3:0.8:2.9 w1.3:0.8:2.9 w1.3:0.8:2.9 J1.9:0:3.6":"w1.3:0.8:2.9","w1.3:0.7:2.6");Ordnung(m,s,7,m.ys[0],m.Y1-Eh(e),'p',0.62,0,i=>i<2||i>5);Portikus(m,s,10,7.4,s%2==0?2.8:1.6,m.ys[0],m.Y1-Eh(e),4,0.95,Eh(e),'g',0,false,s==0?2:1,wort,1,0.46);int dp=s%2==0?B(2.8):B(1.6),ss=s;Do(1,()=>{var w=Of(m,ss);int c=m.Long(ss)/2,hw=X(3.7)+V(3,2,1,0);w.Box(c-hw,0,-dp,c+hw,y,0,S2);});if(s%2==0)Freitreppe(m,s,10,5.6,dp,y,S2);}
   double cx=X(10),cz=X(10);int ya=m.Y1;if(kuppeln){Do(2,()=>Drum(g,cx,cz,ya,ya+B(roofK==1?0.8:2),X(5),Wall0,0,S));int yk=ya+B(roofK==1?0.8:2);Kuppel(cx,cz,yk,X(4.7),B(2.8),16,2,0.72,R,T,1);Blick(cx,cz,X(4.7)-V(9,5,1,1),ya-Slab,yk+B(2.5),X(4.7)*0.72-V(9,5,1,1));Lichthof(m,6.8,6.8,13.2,13.2,1,1,true);}
   Grund(m,"x5(z10(O,X),x15(z4.4(Y,z15.2(U,Y)),z10(O,Q)))","x5(z10(O,O),x15(z4.4(D,z15.2(Y,c)),z10(O,X)))");
  }
  void Ministry()
  {
   string st=St("4.8 4 4 3.6");if(st.IndexOf(' ')<0)st+=" 4";double e=1.2;int y=B(0.6);var c=Bx(13,-1.4,23,14.6,y,st,0,-1,"YDOODO");var a0=Bx(0,0,13,13.4,y,st,0,-1,"OOXOOD");var a1=Bx(23,0,36,13.4,y,st,0,-1,"OOXOOD");c.haupt=true;foreach(var m in new[]{c,a0,a1}){Keller(m,S2);Unten(m,m.ys[1],0.6,basisK);Oben1(m,e,m==c?5:6,15,m==c?2:0,m==c?wort:null);Platt(m);int kf=m==c?5:6;foreach(int s in new[]{0,2}){Axen(m,s,kf,m==c&&s==0?"w1.3:0.9:3.2 R1.7:0:3.8 J1.9:0:3.9":"w1.3:0.9:3.2",m==c&&s==0?"X1.3:0.6:2.8 X1.3:0.6:2.8 B1.4:0:2.8":"X1.3:0.6:2.8","w1.3:0.6:2.7","w1.3:0.6:2.1");Ordnung(m,s,kf,m.ys[1],m.Y1-Eh(e),m==c&&s==0?'h':'p',0.66);}}foreach(var(m,s)in new[]{(a0,1),(a1,3)}){Axen(m,s,5,"w1.3:0.9:3.2","X1.3:0.6:2.8","w1.3:0.6:2.7","w1.3:0.6:2.1");Ordnung(m,s,5,m.ys[1],m.Y1-Eh(e),'p',0.66);}
   foreach(var m in new[]{a0,a1}){double o=m==a0?0:23;string F0(double x)=>Z1(o+x);Treppenhaus(m,m==a0?13:23,13.4,0,"Ts");string Hof(char p,char q)=>m==a0?$"x{F0(4)}({p},xa({q},k))":$"xb(k,x{F0(9)}({q},{p}))";Grund(m,$"ze-2.6(x{F0(4.4)}(O,x{F0(8.7)}(O,O)),ze(c,{Hof('O', 'X')}))",$"ze-2.6(x{F0(6.5)}(O,O),ze(c,{Hof('D', 'O')}))");}double zk=Schacht(a0)[0].z0/(double)U;string Fz(double d)=>Z1((zk-d)/kx);Grund(c,"Y",$"z{Fz(2.6)}(D,Y)",$"z{Fz(2.6)}(D,z{Fz(0)}(c,x18(O,O)))");Prunktreppe(c,0,18,8.2,2.4,1.4);Pforte(c,a0,(zk-1.3)/kx);Pforte(c,a1,(zk-1.3)/kx);if(figuren)for(int i=0;i<6;i++)Denkmal(X(13)+Edge(X(23)-X(13),5,i)+(i==0?B(0.4):i==5?-B(0.4):0),c.Y1,c.z0+B(0.4),B(1.05),B(1.9),i%3==0?2:i%3==1?0:3,0,T);foreach(double x in new[]{6.5,18,29.5})Fahne(X(x),X(3),c.Y1,4.6);Freitreppe(c,0,18,5.6,0,y,S2,false);Lampen1(c,0,18,1.8);
  }
  void Casino()
  {
   string st=St("5.6 5");if(st.IndexOf(' ')<0)st+=" 5";double e=1.2;int y=B(0.7);var c=Bx(10,0,20,16,y,st,0,-1,"HIM");c.use="HM";var a0=Bx(0,2.4,10,14,y,Teil1(st,0,1),0,-1,"I");var a1=Bx(20,2.4,30,14,y,Teil1(st,0,1),0,-1,"N");string ts=Hoeher(st,2.8);var t0=Bx(8.4,-1,11.6,2.2,y,ts,0,-1,"");var t1=Bx(18.4,-1,21.6,2.2,y,ts,0,-1,"");foreach(var m in new[]{c,a0,a1,t0,t1}){Keller(m,S2);Oben1(m,m==t0||m==t1?0.9:e,m==c?3:m==a0||m==a1?4:1);}Hoch1(c,13,0.8);Platt(a0);Platt(a1);foreach(var t in new[]{t0,t1}){Platt(t);double cx=(t.x0+t.x1)/2.0,cz=(t.z0+t.z1)/2.0;Kuppel(cx,cz,t.Y1,X(1.35),B(1.9),8,1,1.45,R,T,0.8);for(int i=0;i<t.N;i++)Belt(t,t.ys[i]+(i==0?B(0.9):0),V(4,2,1,1),V(2,1,1,0),T);foreach(int s in new[]{0,1,3}){Axen(t,s,1,"N1.1:1.2:3.8","r1.1:0.8:3.4");Ordnung(t,s,1,t.ys[1],t.Y1-Eh(0.9),'p',0.45);int ss=s;Do(4,()=>{var w=Of(t,ss);int yy=t.ys[1]+(int)(B(5.2)*ky);if(w.Get(t.Long(ss)/2,yy,0)!=0){achse=t.Long(ss);int hw=B(0.5);Klas(w,t,'O',achse/2-hw,achse-achse/2+hw,yy,B(1),yy,yy+B(1),3,1);}});}}
   Axen(c,0,3,"=- J3:0:4.6 -","=r1.2:0.5:3.4 A3:0.4:3.5 r1.2:0.5:3.4");Axen(c,2,5,"R1.7:0.6:4","R1.6:0.5:3.4");foreach(int s in new[]{1,3})Axen(c,s,6,"- - R1.7:0.6:4","R1.6:0.5:3.4");foreach(var m in new[]{a0,a1}){foreach(int s in new[]{0,2}){Axen(m,s,4,"A2:0:4");Ordnung(m,s,4,m.ys[0],m.Y1-Eh(e),'P',0.4);}int q=m==a0?1:3;Axen(m,q,4,"A2:0.6:4");Ordnung(m,q,4,m.ys[0],m.Y1-Eh(e),'p',0.6);}Do(5,()=>{var w=Of(c,0);int n=c.Long(0),hw=B(2.1),m0=n/2,yy=c.Y1,h=B(2.7);w.Box(m0-hw,yy,-V(3,2,0,0),m0+hw,yy+h,B(0.8),S);for(int x=m0-hw-V(3,2,1,0);x<m0+hw+V(3,2,1,0);x++){double u=Abs(x+0.5-m0)/(hw+V(3,2,1,0));w.Box(x,yy+h,-V(6,3,1,0),x+1,yy+h+V(5,3,1,1)+(int)(B(0.8)*Sqrt(Max(0,1-u*u))),B(0.8),T);}});Uhr2(c,0,c.Y1+B(1.6),0.95,V(3,2,0,0));if(figuren)foreach(int f in new[]{-1,1})Denkmal((c.x0+c.x1)/2+f*B(2.7),c.Y1,c.z0+B(0.4),B(0.5),B(1.9),f<0?3:2,0,T);Vordach(c,0,15,5,2.4,c.low+B(4.3));Schild(c,0,15,c.ys[1]+B(0.08),wort,5,5,false);Freitreppe(c,0,15,5.4,B(1),y,S2,false);Do(1,()=>g.Box(t0.x1,0,c.z0-B(1),t1.x0,y,c.z0,S2));Prunktreppe(c,0,15,8.6,2.6,1.5);Pforte(c,a0,5);Pforte(c,a1,5);
  }
  void Police()
  {
   string st=St("4.2 3.7 3.6");double e=1.3;int y=B(0.8);var m=Bx(0,0,13,16,y,st,0,4,"YZOODOX");Keller(m,S2);Unten(m,m.ys[1],0.6,basisK);Oben1(m,e,4,15,2,wort,false);Platt(m);Ecken(m,V(8,4,1,1),V(1,1,0,0),T,true);for(int s=0;s<4;s++){int k=s%2==0?5:6;Axen(m,s,k,s==0?"R1.3:0.9:3 R1.3:0.9:3 J1.8:0:3.4":s==2?"G1.1:1.6:2.6 G1.1:1.6:2.6 d1.3:0:2.5":"R1.2:0.9:3 R1.2:0.9:3 G1.1:1.6:2.7","W1.15:0.8:2.6","w1.15:0.7:2.2");}if(m.N>2)Belt(m,m.ys[2],V(4,2,1,1),V(2,1,1,1),T);byte gr=Ma("GreenGlass");Lampen1(m,0,6.5,1.25,gr);Freitreppe(m,0,6.5,2.4,0,y,S2);Fahne(X(6.5),X(0.8),m.Y1,4.6);Kasten(9.6,11,2.2,2.6,2.2,S);Grund(m,"z6(x4.2(O,Y),z8.6(c,x6(O,Z)))","z5.8(x6.5(O,O),z8.4(c,x6.5(D,O)))","z5.8(x6.5(R,O),z8.4(c,x6.5(K,X)))");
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
  void Sockel(Mass m,double high,byte c,bool even=false)=>Do(3,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),st=V(4,2,1,1);for(int x=0;x<n;x++){int h=m.low+Max(1,B(high)+(even?0:(int)Round((Hash01(x/st,s,m.no+seed)-0.6)*B(0.5))));for(int y=m.low;y<h;y++)if(w.Get(x,y,0)==m.wall)w.Set(x,y,0,c);}}});
  void Belt(Mass m,int y,int h,int o,byte c)=>Do(5,()=>{if(o>0)for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=-o;x<n+o;x++)if(w.Get(Clamp(x,0,n-1),y-1,0)!=0)for(int z=-o;z<0;z++)if(w.Get(x,y-h,z)==0)w.Box(x,y-h,z,x+1,y,z+1,c);}else for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int x=0;x<n;x++)for(int yy=y-h;yy<y;yy++)if(w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,c);}});
  void Ecken(Mass m,int wide,int o,byte c,bool quoins=false)=>Do(5,()=>{for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s),th=V(8,4,1,1);for(int y=m.low;y<m.Y1;y++){int k=quoins&&((y-m.low)/th&1)==1?Max(1,wide*6/10):wide;foreach(int e in new[]{0,1})for(int x=e==0?-o:n-k;x<(e==0?k:n+o);x++){byte b=w.Get(Clamp(x,0,n-1),y,0);if(b==G||b==0)continue;w.Box(x,y,-o,x+1,y+1,1,c);}}}});
  bool Zu(Pen w,int x0,int x1,int y0,int y1,int th){int st=V(6,3,1,1);foreach(int z in new[]{-V(4,3,1,1),-V(9,5,2,1)})for(int x=x0;x<x1+st;x+=st)for(int y=y0;y<y1+st;y+=st)if(w.Get(Min(x,x1-1),Min(y,y1-1),z)!=0)return true;return w.Get(x0,(y0+y1)/2,th-1)==0||w.Get(x1-1,(y0+y1)/2,th-1)==0||w.Get((x0+x1)/2,y1-1,th-1)==0;}
  Func<Pen,Mass,char,int,int,int,int,int,int,int,int,bool>more;
  byte Pane(int no)=>lit>0&&Hash01(no,seed,77)*100<lit?Lt:G;
  void Teil(Pen w,Mass m,char k,int x0,int x1,int y,int h,string opt,int gap,int no,int lev)
  {
   int n=x1-x0,th=m.th;double lo=0,hi=9;switch(k){case 'w':lo=0.95;hi=2.35;break;case 'W':lo=0.35;hi=2.6;break;case 'r':lo=1.1;hi=2.3;break;case 'h':lo=1.75;hi=2.5;break;case 'n':lo=0.4;hi=9;break;case 'o':lo=1.2;hi=2.4;break;case 'a':lo=0.8;hi=2.6;break;case 'A':hi=2.7;break;case 'd':case 'D':case 'e':hi=2.25;break;case 'G':hi=2.4;break;case 'B':hi=3;break;case 'L':lo=0.1;hi=2;break;case 'q':lo=0.5;hi=2.6;break;case 'u':hi=2.4;break;case 'c':lo=0.6;hi=2.2;break;case 'V':case 'S':case 'X':case 'R':case 'C':case 'U':case 'K':case 'N':lo=0.95;hi=2.7;break;case 'O':lo=1;hi=2.4;break;case 'H':lo=1.4;hi=3;break;case 'Q':lo=0;hi=3;break;case 'J':case 'Y':case 'Z':hi=3;break;}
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
  void Glas(Pen w,int x0,int x1,int y0,int y1,int d,byte gl,int style,double one)
  {
   int n=x1-x0,h=y1-y0;w.Box(x0,y0,d,x1,y1,d+1,gl);if(Q==3)return;int f=V(2,1,1,0),z0=Max(0,d-V(1,1,0,0)),z1=d+V(2,1,1,1);int c=style==4?1:Max(1,(int)Round(n/(U*(style==3?0.55:style==2?0.5:style==1||style==5?0.75:one)))),r=style==3?Max(2,(int)Round(h/(U*0.5))):style==2?Max(1,(int)Round(h/(U*0.5))):style==5?2:1;if(style==1&&h>U)r=0;
   if(Q==2){if(n<3&&h<4)return;for(int i=1;i<Min(c,n/2);i++){int x=x0+Edge(n,Min(c,n/2),i);if(n>2)w.Box(x,y0,d,x+1,y1,d+1,F);}if((style==3||style==2)&&h>4)w.Box(x0,y0+h/2,d,x1,y0+h/2+1,d+1,F);return;}
   w.Box(x0,y0,z0,x1,y0+f,z1,F);w.Box(x0,y1-f,z0,x1,y1,z1,F);w.Box(x0,y0,z0,x0+f,y1,z1,F);w.Box(x1-f,y0,z0,x1,y1,z1,F);int t=style==0||style==1?V(2,1,1,1):1;for(int i=1;i<c;i++){int x=x0+Edge(n,c,i)-t/2;w.Box(x,y0,z0,x+t,y1,z1,F);}if(r==0){int y=y0+h*7/10;w.Box(x0,y,z0,x1,y+t,z1,F);}for(int i=1;i<r;i++){int y=y0+Edge(h,r,i);w.Box(x0,y,z0,x1,y+1,z1,F);}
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
  byte Stoff(char c){switch(c){case 'c':return C;case 'd':return C2;case 'w':return W2;case 'W':return W;case 'h':return Ma("Plaster");case 'k':return M;case 's':return Ma("Steel");case 't':return P;case 'g':return G;case 'y':return Lt;case 'a':return Wa;case 'n':return Ma("PaintGreen");case 'o':return Ma("DaubOrange");case 'r':return Ma("TileRed");case 'j':return Ma("DaubTan");case '2':return S2;case 'u':return Ma("Gold");case 'e':return Ma("Chalk");default:return 0;}}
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
  bool Lampe1(ref int cx,ref int cz,int x0,int z0,int x1,int z1,int y){int e=B(0.6);bool Weg(int x,int z)=>fluege.Exists(q=>Abs(q.y-y)<B(1.5)&&x+shift>q.x0-e&&x+shift<q.x1+e&&z>q.z0-e&&z<q.z1+e);if(!Weg(cx,cz))return true;foreach(int d in new[]{B(1),B(1.7),B(2.4)})foreach(var(a,b)in new[]{(d,0),(-d,0),(0,d),(0,-d)})if(cx+a>x0+e&&cx+a<x1-e&&cz+b>z0+e&&cz+b<z1-e&&!Weg(cx+a,cz+b)){cx+=a;cz+=b;return true;}return false;}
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
   wer=null;if(roomsK>1)return;dach.InsertRange(0,all);foreach(var m in dach){if(!m.hollow||m.use=="-"||m.use=="")continue;int u=0;for(int i=0;i<m.N;i++){if(Geplant(m,i))continue;double area=(m.x1-m.x0)*(double)(m.z1-m.z0)/U/U;bool one="GSAHCIUMREZN".IndexOf(m.use[Min(u,m.use.Length-1)])>=0;int n=one||m.rund>0?1:Clamp((int)Round(area/34),1,4);var l=new List<(int x0,int z0,int x1,int z1)>{(m.x0+m.th,m.z0+m.th,m.x1-m.th,m.z1-m.th)};Teile(m,i,l,n,At(m,i));char[]ks;int bad,tiny;for(int more=0;;more++){ks=new char[l.Count];bad=tiny=-1;for(int q=0;q<l.Count;q++){int v=u+q;ks[q]=m.use[v<m.use.Length?v:m.use.Length-1-(v-m.use.Length)%Max(1,Min(2,m.use.Length))];if(ks[q]=='W')bad=q;double Gr(int e)=>(l[e].x1-l[e].x0)*(double)(l[e].z1-l[e].z0);if("GSAH".IndexOf(ks[q])<0&&!At(m,i).Exists(e=>e.Item1<l[q].x1&&e.Item3>l[q].x0&&e.Item2<l[q].z1&&e.Item4>l[q].z0)&&(tiny<0||Gr(q)<Gr(tiny)))tiny=q;}if(more>0||bad<0||tiny>=0||l.Count==1)break;Teile(m,i,l,l.Count+1,At(m,i));}if(bad>=0&&l.Count==1)ks[0]='B';else if(bad>=0&&tiny>=0)(ks[bad],ks[tiny])=(ks[tiny],ks[bad]);else if(bad>=0)ks[bad]='O';int at0=u;foreach(var r in l){char k=ks[u-at0];int ri=m.rund>0?(int)(m.rr*0.15):0;offenK=ri>0;if(inside)Stellen(r.x0+ri,r.z0+ri,r.x1-ri,r.z1-ri,m.ys[i],m.ys[i+1]-Slab-m.ys[i],k,u*7+m.no);offenK=false;u++;}}}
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
  void Kuebel(double x,double z,int y=0)=>Ding(x,z,y,0.4,0.4,1.2,p=>{int r=V(5,3,1,1),h=V(8,4,2,1);p.Box(-r,0,-r,r,h,r,P2==S?P:P2);if(Q<2)p.Box(-r+1,h-1,-r+1,r-1,h,r-1,Ma("Dirt"));byte n=Ma("PaintGreen"),n2=Ma("DaubGreen");double q=V(6,3,1,1);for(int a=(int)-q;a<q;a++)for(int b=0;b<2*q;b++)for(int c=(int)-q;c<q;c++)if(Sq(a+0.5)+Sq(b+0.5-q)+Sq(c+0.5)<=q*q+0.6)p.Set(a,h+b,c,Hash01(a,b*7+c,3)<0.3?n2:n);});
  void Bank(double x,double z,int y=0)=>Ding(x,z,y,0.95,0.35,1,p=>{int l=V(14,7,3,2),d=V(4,2,1,1),h=V(7,4,2,1),t=V(2,1,1,1);for(int i=0;i<2*d;i+=V(3,2,1,1))p.Box(-l,h-t,-d+i,l,h,Min(d,-d+i+V(2,1,1,1)),W);foreach(int e in new[]{-l+t,l-2*t}){p.Box(e,0,-d,e+t,h-t,d,M);if(Q<2)p.Box(e,h,d-1,e+t,h+V(9,5,0,0),d,M);}if(Q<3)for(int i=0;i<V(2,2,1,0);i++)p.Box(-l,h+V(3,1,0,0)+i*V(4,2,1,1),d-t,l,h+V(6,2,1,0)+i*V(4,2,1,1),d,W);});
  void Kasten(double x,double z,double w,double d,double h,byte c)=>Do(7,()=>{int x0=X(x)-B(w/2),z0=X(z)-B(d/2),y=Hoch(X(x),X(z));if(y<1)return;g.Box(x0,y,z0,x0+B(w),y+B(h),z0+B(d),c);g.Box(x0-V(2,1,0,0),y+B(h),z0-V(2,1,0,0),x0+B(w)+V(2,1,0,0),y+B(h)+V(3,2,1,1),z0+B(d)+V(2,1,0,0),T);});
  void Schild(Mass m,int s,double at,int y,string words,double wide,int high,bool boxed)=>Do(7,()=>{if(string.IsNullOrWhiteSpace(words)||Q>2)return;var w=Of(m,s);if(!boxed){int kk=Max(1,B(wide*0.8)/7),yy=y+4*kk,c0=X(at)-m.x0;foreach(char ch in words){var l=Letters(ch+"");if(l[0].Length==0||ch==' '){yy-=4*kk;continue;}if(yy-8*kk<y-high)break;for(int r=0;r<7;r++)for(int i=0;i<l[r].Length;i++)if(l[r][i]=='#')w.Box(c0+(l[r].Length*kk+1)/2-(i+1)*kk,yy-(r+1)*kk,-V(3,2,1,1),c0+(l[r].Length*kk+1)/2-i*kk,yy-r*kk,0,S);yy-=9*kk;}return;}var rows=Letters(words);int len=rows[0].Length;if(len==0)return;int k=Max(1,Min(B(wide*Min(1.3,kx))/Max(1,len),high/9)),c=X(at)-(s==0?m.x0:m.z0),x1=c+(len*k+1)/2,y1=y+4*k,z0=0;int far=0;while(far<B(4)&&w.Get(c,y,-far-1)!=0)far++;if(w.Get(c,y,-B(1.2))!=0)far=Max(far,B(1.2));z0=-far;for(int d=far;d<B(4);d++)if(w.Get(c,y,-d-1)!=0){z0=-d-1;}if(w.Get(c,y,z0)==0){}int o=V(2,1,1,1);if(boxed){int b=V(5,3,1,1);w.Box(x1-len*k-b,y-3*k-b,z0-o,x1+b,y+4*k+b,z0,W2);z0-=o;}for(int r=0;r<7;r++)for(int i=0;i<len;i++)if(rows[r][i]=='#')w.Box(x1-(i+1)*k,y1-(r+1)*k,z0-V(1,1,1,1),x1-i*k,y1-r*k,z0,C==Ma("Plaster")?M:C);});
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
  void Zarge(Pen w,int x0,int x1,int y0,int y1){w.Box(x0-1,y0,0,x0,y1+1,1,M);w.Box(x1,y0,0,x1+1,y1+1,1,M);w.Box(x0,y1,0,x1,y1+1,1,M);}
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
   for(int r=0;r<B(9)&&q.Count==0;r++)for(int i=-r;i<=r&&q.Count==0;i++)foreach(var(x,z)in new[]{(sx+i,sz-r),(sx+i,sz+r),(sx-r,sz+i),(sx+r,sz+i)})Go(x,z);while(q.Count>0){var(x,z)=q.Pop();Go(x+1,z);Go(x-1,z);Go(x,z+1);Go(x,z-1);}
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
   if("SN".IndexOf(r.k)>=0)(X0,X1,Z0,Z1)=(fx0,fx1+1,fz0,fz1+1);offenK=!blatt.Eben;Stellen(X0,Z0,X1,Z1,py,ph,r.k,no,into,fx0,fz0);offenK=false;
  }
  void Lampe(int x,int z,int yl){if(g.Get(x,yl,z)!=0&&g.Get(x,yl-B(0.6),z)==0)Drum(g,x+0.5,z+0.5,yl-1,yl,4,0,0,Lt);}
  Func<Blatt,string>anders;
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
  Mass Haenge(double x,double z,double r,int y,string st,byte wall=0,int sk=-1,int sides=0,double fuss=1.4)
  {
   var m=Rd(x,z,r,y,st,wall,sk,"-",sides,true);Do(6,()=>{foreach(var o in all)if(o!=m&&o.hollow&&o.rund==0){double dx=(o.x0+o.x1)/2.0-m.mx,dz=(o.z0+o.z1)/2.0-m.mz,l=Sqrt(dx*dx+dz*dz);foreach(double q in new[]{0.2,0.9}){int px=(int)(m.mx+dx/l*(m.rr+(q-0.5)*U)),pz=(int)(m.mz+dz/l*(m.rr+(q-0.5)*U));if(o.In(px,pz))foreach(int yy in o.ys)if(Array.Exists(m.ys,v=>Abs(v-yy)<4))ways.Add((px+shift,pz,yy));}}});if(y>B(2.2))Do(5,()=>{int h=B(fuss);for(int i=0;i<h;i++){double q=Max(0.8,m.rr*Pow((i+1.0)/h,0.62));bool ring=i%V(8,4,3,9)<V(2,1,1,1);if(ring)q+=V(1,1,0,0);int f=(int)q+2,yy=y-h+i;for(int a=-f;a<f;a++)for(int b=-f;b<f;b++){int px=(int)Floor(m.mx)+a,pz=(int)Floor(m.mz)+b;if(Off(px+0.5-m.mx,pz+0.5-m.mz,sides)>q||g.Get(px,yy,pz)!=0||all.Exists(o=>o!=m&&o.hollow&&o.Ist(px,pz)&&yy>=o.low&&yy<o.Y1))continue;g.Set(px,yy,pz,ring?T:m.wall);}}int kx2=(int)Floor(m.mx),kz2=(int)Floor(m.mz),kn=V(4,2,0,0);if(g.Get(kx2,y-h-1,kz2)==0)Drum(g,m.mx,m.mz,y-h-kn,y-h,Vd(3,1.6,0.8,0.8),0,0,T);});return m;
  }
  static string Hoeher(string st,double plus){int i=st.LastIndexOf(' ')+1;return st.Substring(0,i)+(Num(st.Substring(i))+plus).ToString("0.0#",System.Globalization.CultureInfo.InvariantCulture);}
  // ---- classical orders: columns, pilasters and what they carry; windows with frames and hoods; balusters ----
  byte k1,k2,k3,k4,schrift;bool goldK;
  struct Kz{public int X0,Y0,Z0,X1,Y1,Z1;public byte C;}
  struct Lz{public int P,T,G,Q;public byte C,C2;public Lz(int p,byte c,int t=0,int g=0,int q=0,byte c2=0){P=p;C=c;T=t;G=g;Q=q;C2=c2;}}
  readonly Dictionary<string,List<Kz>>gemacht=new Dictionary<string,List<Kz>>();
  static int Mod(int a,int b)=>(a%b+b)%b;
  static bool Disc(int i,int j,int d){double r=d/2.0+(d>=12?0.4:d>=8?0.3:d==3?-0.2:0.1);return Sq(i+0.5-d/2.0)+Sq(j+0.5-d/2.0)<=r*r;}
  int Pad(int d)=>d>=14?3:d>=8?2:d>=3?1:d==2&&Q<3?1:0;
  int BaseHigh(int d)=>d>=14?7:d>=6?d/2:d>=4?2:d>=3?1:0;
  int CapHigh(int d,int order)=>order<3?(d>=8?d/2:d>=5?3:d>=3?2:1):order==3?(d>=8?Max(4,d/2):d>=4?3:d>=3?2:1):d>=8?d+2:d>=4?d+1:d==3?3:2;
  void Saeule(Pen q,int x,int y,int z,int h,int d,int order,int shaft,int clip=9999,bool based=true)
  {
   string key=h+" "+d+" "+order+" "+shaft+" "+based;if(!gemacht.TryGetValue(key,out var m)){m=new List<Kz>();Gestalt(m,h,d,order,shaft,based);gemacht[key]=m;}
   foreach(var b in m){int z1=Min(z+b.Z1,clip);if(z+b.Z0<z1)q.Box(x+b.X0,y+b.Y0,z+b.Z0,x+b.X1,y+b.Y1,z1,b.C);}
  }
  static readonly string[][]Scrolls={new[]{".####.",".....#","###..#","#.#..#","#....#",".####."},new[]{"..###..",".....#.",".###..#","#..#..#","#.....#",".#...#.","..###.."},new[]{"..####..","......#.",".####..#","#....#.#","#.##.#.#","#..##..#",".#....#.","..####.."}};
  // the right-hand scroll of an Ionic capital, j counts from the top
  static bool Scroll(int i,int j,int n)
  {
   if(n<6){int e=Min(Min(i,n-1-i),Min(j,n-1-j));return e==0||n==5&&e==2;}if(n<9)return Scrolls[n-6][j][i]=='#';
   double u=i+0.5-n/2.0,v=j+0.5-n/2.0,r=Sqrt(u*u+v*v),p=n/4.0,an=Atan2(u,-v)/(2*PI);if(an<0)an+=1;if(r<p*0.55)return true;double q=(n/2.0-r)/p-an;return q-Floor(q)<0.5;
  }
  void Gestalt(List<Kz>m,int h,int d,int order,int shaft,bool based)
  {
   void Put(int x0,int y0,int z0,int x1,int y1,int z1,byte c){if(x1>x0&&y1>y0&&z1>z0)m.Add(new Kz{X0=x0,Y0=y0,Z0=z0,X1=x1,Y1=y1,Z1=z1,C=c});}
   void Slab(int dd,int y0,int y1,byte c,bool round=true,int cut=0){int o=(dd-d)/2;for(int j=0;j<dd;j++){int i0=round?0:Max(0,cut-Min(j,dd-1-j));if(round)while(i0<dd&&!Disc(i0,j,dd))i0++;if(dd-2*i0>0)Put(i0-o,y0,j-o,dd-i0-o,y1,j-o+1,c);}}
   int hb=based?Min(BaseHigh(d),h/4):0,hc=Min(CapHigh(d,order),h/2),pad=Pad(d),w=d+2*pad,y0=hb,y1=h-hc;byte body=k1;
   // the shaft
   for(int j=0;j<d;j++)
    for(int i=0;i<d;i++)
    {
     if(!Disc(i,j,d))continue;bool I(int p,int r)=>p>=0&&r>=0&&p<d&&r<d&&Disc(p,r,d);bool edge=!I(i-1,j)||!I(i+1,j)||!I(i,j-1)||!I(i,j+1);double u=i+0.5-d/2.0,v=j+0.5-d/2.0;int k=(int)Floor(Min(Abs(u),Abs(v)));
     if(!edge){Put(i,y0,j,i+1,y1,j+1,body);continue;}
     int mid=shaft==3?y0+(y1-y0)*2/5:y0+(d>=8?1:0),end=y1-(d>=8?1:0);bool flute=(shaft==2||shaft==3)&&d>=5&&(k&1)==1;byte low=shaft==3?k3:k1;
     if(mid>y0)Put(i,y0,j,i+1,mid,j+1,low);if(!flute)Put(i,mid,j,i+1,y1,j+1,k1);else{if(d<8)Put(i,mid,j,i+1,y1,j+1,k4);else if(end<y1)Put(i,end,j,i+1,y1,j+1,k1);}
    }
   // the base
   if(order==1||order==2){if(hb>=4){Slab(w,0,hb/2,k1,false);Slab(w,hb/2,hb-1,k2);Slab(d+2,hb-1,hb,k1);}else if(hb==3){Slab(w,0,1,k1,false);Slab(w,1,2,k2);Slab(d,2,3,k1);}else if(hb==2){Slab(w,0,1,k1,false);Slab(w,1,2,k2);}else if(hb==1)Slab(w,0,1,k2,false);}
   else if(hb>=6){Slab(w,0,2,k1,false);Slab(w,2,4,k2);Slab(d,4,5,k3);if(hb>6)Slab(d+2,4,5,k3);Slab(d+2,5,hb,k2);}
   else if(hb==5){Slab(w,0,1,k1,false);Slab(w,1,3,k2);Slab(d,3,4,k3);Slab(d+2,4,5,k2);}
   else if(hb==4){Slab(w,0,1,k1,false);Slab(w,1,2,k2);Slab(d,2,3,k3);Slab(d+2,3,4,k2);}
   else if(hb==3){Slab(w,0,1,k1,false);Slab(w,1,2,k2);Slab(d,2,3,k3);}else if(hb==2){Slab(w,0,1,k1,false);Slab(w,1,2,k2);}else if(hb==1)Slab(w,0,1,k2,false);
   // the capital
   byte rich=goldK?Ma("Gold"):k2,deep=k3;int t0=y1;
   if(order<3)
   {
    if(hc>=4){int ab=hc>=6?2:1;w=d+(hc>=6?4:2);Slab(d+2,t0,t0+1,k2);Slab(d,t0+1,h-ab-1,k1);if(hc>=7)Slab(d+2,h-ab-2,h-ab-1,k1);Slab(d+2,h-ab-1,h-ab,order==2?rich:k1);Slab(w,h-ab,h,k2,false);}
    else if(hc==3){Slab(d,t0,t0+1,k3);Slab(d+2,t0+1,t0+2,k1);Slab(d+2,t0+2,h,k2,false);}else if(hc==2){Slab(d,t0,t0+1,k3);Slab(w,t0+1,h,k2,false);}else Slab(d==1?3:w,t0,h,k2,false,d==1?1:0);
   }
   else if(order==3)
   {
    if(hc>=4)
    {
     int dv=hc-1,o=pad;Slab(d+2,t0,h-1,k1);for(int i=0;i<d;i++){byte c=(i+d/2)%3==1?k4:rich;Put(i,h-3,-1,i+1,h-2,0,c);Put(i,h-3,d,i+1,h-2,d+1,c);}
     foreach(int s in new[]{-o,d+o-dv})for(int i=0;i<dv;i++)for(int j=0;j<dv;j++){if(!Disc(i,j,dv))continue;bool on=Scroll(s<0?dv-1-i:i,dv-1-j,dv);int yy=h-1-dv+j;Put(s+i,yy,0,s+i+1,yy+1,d,k1);Put(s+i,yy,on?-2:-1,s+i+1,yy+1,0,on?rich:k4);Put(s+i,yy,d,s+i+1,yy+1,on?d+2:d+1,on?rich:k4);}
     Slab(d+4,h-1,h,k2,false);
    }
    else if(hc==3){Slab(d,t0,h-1,k1);foreach(int s in new[]{-1,d-1}){Put(s,t0,-1,s+2,h-1,d+1,rich);Put(s==-1?0:s,t0+1,-1,s==-1?1:s+1,h-1,0,k4);}Slab(d+2,h-1,h,k2,false);}
    else if(hc==2){Slab(d,t0,t0+1,k3);Put(-1,t0,0,0,h,d,rich);Put(d,t0,0,d+1,h,d,rich);Slab(w,t0+1,h,k2,false);}else Slab(d==1?3:w,t0,h,k2,false,d==1?1:0);
   }
   else if(d>=4)
   {
    int ab=d>=12?2:1,s2=d>=8?(int)(d*0.75):d/2+(d>=6?2:1),n=2*s2+(d&1),o=(n-d)/2,bell=hc-ab;bool mix=order==5;if(d>=8)Slab(d+2,t0,t0+1,k2);
    for(int j=0;j<n;j++)for(int i=0;i<n;i++)
     {
      double u=i+0.5-n/2.0,v=j+0.5-n/2.0,r=Sqrt(u*u+v*v),an=Atan2(v,u)/(PI/4),r0=d/2.0+(d>=8?0.3:0.1),a1=Abs(an-0.5-Round(an-0.5)),a2=Abs(an-Round(an)),dg=Abs(Abs(u)-Abs(v));int run=0;byte c=0;
      for(int y=d>=8?1:0;y<=bell;y++)
      {
       double t=(y+0.5)/bell,big=d>=8?1:0.62,rb=r0+Max(0,t-0.55)*2.4*big;byte e=0;
       if(y<bell)
       {
        if(r<=rb)e=deep;double top1=mix?0.36:0.42,top2=mix?0.62:0.72;
        if(t>0.2&&t<top2&&a2<0.40-Max(0,t-top2+0.16)*1.3&&r<=r0+(t>top2-0.16?2.5:1.35)*big)e=d>=10&&a2<0.07?k1:rich;
        if(t<top1&&a1<0.42-Max(0,t-top1+0.15)*1.6&&r<=r0+(t>top1-0.14?2.3:1.4)*big)e=d>=10&&a1<0.07?k1:rich;
        if(t>top2-(mix?0.04:0)&&dg<(mix?2.1:1.6)*(d>=8?1:0.7)&&r<=s2*1.41-0.7&&r>rb-1)e=mix&&Q==0&&t<0.92&&t>0.7&&dg<0.8?k4:rich;if(mix&&t>0.64&&t<0.78&&r<=rb+0.6&&e==deep)e=((int)Floor(an*3+40)&1)==0?rich:k1;
       }
       if(e!=c){if(c!=0)Put(i-o,t0+run,j-o,i-o+1,t0+y,j-o+1,c);run=y;c=e;}
      }
      double q=Min(Abs(u),Abs(v))/s2,lim=s2-(d>=8?2:1)*(1-q*q)+0.01;if(Max(Abs(u),Abs(v))<=lim&&Abs(u)+Abs(v)<=2*s2-(d>=8?1.5:0.5))Put(i-o,h-ab,j-o,i-o+1,h,j-o+1,k2);
      if(d>=8&&Min(Abs(u),Abs(v))<1.1&&Max(Abs(u),Abs(v))<s2&&Max(Abs(u),Abs(v))>s2-2.6)Put(i-o,h-ab-(d>=12?0:0),j-o,i-o+1,h,j-o+1,rich);
     }
   }
   else if(d==3){Slab(d,t0,t0+1,k3);Slab(5,t0+1,t0+2,rich);Slab(5,t0+2,h,k2,false);}else if(d==2){Slab(2,t0,t0+1,rich);Slab(4,h-1,h,k2,false,1);}else{Slab(1,t0,t0+1,rich);Slab(3,h-1,h,k2,false,1);}
  }
  void Pilaster(Pen q,int x,int y,int w,int h,int p,int order,int shaft)
  {
   int hb=w>=8?w/2-1:w>=4?2:w>=3?1:0,hc=order>=4?(w>=8?w+1:w>=4?w:w>=3?2:1):w>=8?Max(3,w/2):w>=4?2:1,e=w>=8?2:w>=3?1:0;if(h<hb+hc+2){hb=0;hc=Min(hc,1);}byte rich=goldK?Ma("Gold"):k2,body=k1;int y1=y+h-hc;
   q.Box(x,y+hb,-p,x+w,y1,1,body);
   if((shaft==2||shaft==3)&&w>=5)for(int i=1;i<w-1;i++)if((Min(i,w-1-i)&1)==1&&!(w%4==0&&(i==w/2||i==w/2-1))){int from=shaft==3?y+hb+(y1-y-hb)/3:y+hb+1;if(p>1)q.Box(x+i,from,-p,x+i+1,y1-1,-p+1,0);else q.Box(x+i,from,-p,x+i+1,y1-1,-p+1,k3);}
   if(hb>0){q.Box(x-e,y,-p-e,x+w+e,y+(hb+1)/2,1,k1);if(hb>1)q.Box(x-e,y+(hb+1)/2,-p-e,x+w+e,y+hb-(hb>2?1:0),1,k2);if(hb>2)q.Box(x-1,y+hb-1,-p-1,x+w+1,y+hb,1,k2);}
   if(order<4||hc<3){q.Box(x,y1,-p,x+w,y+h,1,k1);if(hc>2)q.Box(x-1,y1,-p-1,x+w+1,y1+1,1,k2);q.Box(x-e,y+h-Max(1,hc/3),-p-e,x+w+e,y+h,1,k2);if(hc>3)q.Box(x-1,y+h-Max(1,hc/3)-1,-p-1,x+w+1,y+h-Max(1,hc/3),1,k1);return;}
   q.Box(x,y1,-p,x+w,y+h,1,k3);int ab=w>=10?2:1,n2=Max(2,(int)Round(w/4.0)),bell2=hc-ab;
   for(int i=-e;i<w+e;i++)for(int j=0;j<bell2;j++){double t=(j+0.5)/bell2,u=(i+0.5)/w*n2,a1=Abs(u-Floor(u)-0.5),a2=Abs(u-Round(u));int o=0;if(t<0.72&&t>0.25&&a2<0.36-Max(0,t-0.56)*1.2)o=t>0.56?2:1;if(t<0.42&&a1<0.4-Max(0,t-0.28)*1.4)o=t>0.28?2:1;double cx=Min(i+0.5+e,w+e-i-0.5);if(t>0.72&&cx<e+1.5)o=2;if(o>0&&(i>=0&&i<w||t>0.72))q.Box(x+i,y1+j,-p-Min(o,e),x+i+1,y1+j+1,1,rich);}
   q.Box(x-e,y+h-ab,-p-e,x+w+e,y+h,1,k2);
  }
  void Krone(Pen q,int x0,int x1,int y,List<Lz>rows,int t,bool left,bool right)
  {
   int len=x1-x0;for(int i=0;i<rows.Count;i++)
   {
    var r=rows[i];int pa=left?r.P:0,pb=right?r.P:0;if(r.T==0){q.Box(x0-pa,y+i,-r.P,x1+pb,y+i+1,t,r.C);continue;}
    q.Box(x0-(left?r.Q:0),y+i,-r.Q,x1+(right?r.Q:0),y+i+1,t,r.C2!=0?r.C2:r.C);int from=int.MinValue;for(int s=x0-pa;s<=x1+pb;s++){bool tooth=s<x1+pb&&Zahn(s-x0,len,r);if(tooth&&from==int.MinValue)from=s;if(!tooth&&from!=int.MinValue){q.Box(from,y+i,-r.P,s,y+i+1,Min(t,1),r.C);from=int.MinValue;}}
   }
  }
  static bool Zahn(int s,int len,Lz r)
  {
   if(s<0)return s<r.T-r.P;if(s>=len)return s>=len+r.P-r.T;int p=r.T+r.G;double u=s+0.5-len/2.0;if(((r.T^len)&1)!=0)u-=0.5;u-=p*Round(u/p);return Abs(u)<r.T/2.0;
  }
  List<Lz>Sims1(int h,int order)
  {
   var r=new List<Lz>();byte c=k1,hi=k2,lo=k3,back=k3,top=goldK?Ma("Gold"):k2;void A(int p,byte k,int n=1){for(int i=0;i<n;i++)r.Add(new Lz(p,k));}void Z(int p,int q,int t,int g,byte k,int n=1){for(int i=0;i<n;i++)r.Add(new Lz(p,k,t,g,q,back));}
   int tw=V(2,1,1,1),gp=V(2,1,1,1);bool teeth=order>1&&Q<3;if(h<=0)return r;
   if(h==1){A(1,hi);return r;}if(h==2){if(teeth&&Q>0)Z(1,0,tw,gp,c);else A(1,c);A(Q>1?1:2,hi);return r;}
   if(h==3){if(teeth)Z(1,0,tw,gp,c);else A(1,c);A(2,c);A(2,top);return r;}
   if(h==4){A(1,lo);if(teeth)Z(2,1,tw,gp,c);else A(2,c);A(3,c);A(3,top);return r;}
   if(h==5){A(1,lo);if(teeth)Z(2,1,tw,gp,c);else A(2,c);A(3,c);A(4,c);A(4,top);return r;}
   int left=h-5;A(1,hi);if(teeth)Z(3,1,tw,gp,c,2);else{A(2,c);A(2,lo);}if(order>3&&left>=3){A(4,hi);Z(6,4,3,5,hi,2);left-=3;A(7,c,1+left);A(8,top);}else if(order==2&&left>=2){Z(5,3,6,4,hi,1);left--;A(6,c,1+left);A(6,top);}else{if(left>=2){A(3,lo);left--;}A(5,c,1+left);A(6,top);}return r;
  }
  List<Lz>Balken1(int h,int order)
  {
   var r=new List<Lz>();for(int i=0;i<h;i++){bool crown=i==h-1&&h>1;int p=crown?(h>=6?2:Q<3?1:0):h>=7&&order>2&&i>=(h-1)/2?1:0;r.Add(new Lz(p,crown?k2:h>=7&&order>2&&i==(h-1)/2?k3:k1));}return r;
  }
  int[]Dritteln(int e,int frieze){int c=Max(1,(int)Round(e*0.4)),f=Max(1,(int)Round(e*(frieze==2||frieze==4?0.36:0.32)));if(frieze==2&&Q<2&&e>=14)f=Max(f,e>=22?9:7);if(frieze==6&&Q<2&&e>=12)f=Max(f,e>=21?8:5);if(e<3){f=0;c=Min(c,e);}return new[]{Max(e-c-f,e<2?0:1),f,c};}
  void Schmuck(int n,int y,int h,int f,string text,double bay,Action<int,int,int,byte>put)
  {
   byte up=goldK?Ma("Gold"):k2,dk=k3,letter=schrift,gold=up;if(h<2||f==1)return;
   if(f==2)
   {
    int room=bay<0?(int)(n*-bay):n-2;
    string[]rows=null;int size=1;string s=(text??"").Trim();while(s.Length>0){rows=h>=9?Letters(s):h>=5?TinyLetters(s):null;if(rows==null||rows[0].Length<=room)break;if(h>=9){rows=TinyLetters(s);if(rows[0].Length<=room)break;}int cut=s.LastIndexOf(' ');s=cut>0?s.Substring(0,cut):s.Substring(0,s.Length-1);}
    if(s.Length==0)return;if(rows==null){int len=Min(Min(n-4,room),s.Length*V(3,3,2,1)),x0=(n-len)/2;for(int i=0;i<len;i++){int k=i/V(3,3,2,1);if(Q<3&&i%V(3,3,2,1)==V(2,2,1,1)||k<s.Length&&s[k]==' '||Q==3&&Hash01(i,3,seed)<0.3)continue;for(int j=h>2?1:0;j<(h>2?h-1:h);j++)put(x0+i,y+j,0,letter);}return;}
    while((size+1)*rows.Length<=h-2&&(size+1)*rows[0].Length<=room-2)size++;int w=rows[0].Length*size,at=(n-w)/2,up0=(h-rows.Length*size)/2;for(int r=0;r<rows.Length*size;r++)for(int i=0;i<w;i++)if(rows[r/size][i/size]=='#')put(at+w-1-i,y+up0+rows.Length*size-1-r,0,letter);return;
   }
   if(f==3)
   {
    int w=Max(1,h*3/4)|1,p=Max(w+2,bay>0?0:h*2);int m=bay>0?Max(1,(int)Round(n/(bay/Max(1,Round(bay/(h*2.0)))))):Max(1,n/p);byte face=k2,field=k1;for(int i=0;i<n;i++)for(int j=0;j<h;j++)put(i,y+j,0,field);
    for(int k=0;k<=m;k++){int x=(int)Round(k*(n-w)/(double)m);if(2*k>m)x=n-w-(int)Round((m-k)*(n-w)/(double)m);for(int i=0;i<w;i++)for(int j=0;j<h;j++){bool cut=w>=5&&(i&1)==1&&j<h-1;if(!cut)put(x+i,y+j,Q<2?1:0,face);else put(x+i,y+j,0,k4);}if(k==m)break;int x2=(int)Round((k+1)*(n-w)/(double)m);if(2*(k+1)>m)x2=n-w-(int)Round((m-k-1)*(n-w)/(double)m);double c=(x+w+x2)/2.0,r=Min(h,x2-x-w)*0.36;if(h>=5)for(int i=(int)(c-r);i<=c+r;i++)for(int j=0;j<h;j++){double q=Sqrt(Sq(i+0.5-c)+Sq(j+0.5-h/2.0));if(q<=r)put(i,y+j,Q==0?1:0,q<r*0.4?gold:up);}}return;
   }
   if(f==4)
   {
    int m=Max(1,(int)Round(n/(h*2.2)));double p=n/(double)m;byte green=k2,tie=goldK?gold:k4;if(h<4){for(int i=0;i<n;i++)if(Mod(i,V(4,4,4,3))<2)put(i,y+(h-1)/2,0,dk);return;}
    for(int i=0;i<n;i++){double u=(i+0.5)/p,t=2*(u-Floor(u))-1,sag=(h-2)*(1-t*t)*0.72;int c=y+h-2-(int)Round(sag),th=Abs(t)<0.5?V(3,2,2,1):V(2,1,1,1);for(int j=0;j<th;j++)if(c-j>=y)put(i,c-j,Q<2?(j==th/2&&Q==0?2:1):0,Hash01(i/2,j,seed)<0.3?k3:green);if(Abs(t)>1-V(3,2,1,1)/p)for(int j=1;j<h;j++)put(i,y+j,Q<2?1:0,j>h-V(5,3,2,1)?tie:up);if(h>=8&&Abs(t)<3/p)for(int j=0;j<3;j++)put(i,y+h-2-j,1,tie);}
    return;
   }
   if(f==5)
   {
    double p=Max(4,h*1.9);int m=Max(1,(int)Round(n/p));p=n/(double)m;double mid=h/2.0,amp=h*0.3;if(h<4){for(int i=0;i<n;i++)if((i/2&1)==0)put(i,y+(i/2%4==0?h-1:0),0,dk);return;}
    for(int i=0;i<n;i++)for(int j=0;j<h;j++){double u=(i+0.5-n/2.0)/p*2,k=Floor(u),t=u-k;bool odd=Mod((int)k,2)==1;double cx=(t-0.5)*p/2,cy=j+0.5-(odd?h*0.44:h*0.56),r=Sqrt(cx*cx+cy*cy),wave=mid+amp*Sin(u*PI+PI)*1.3;if(r<h*0.13)put(i,y+j,Q<2?1:0,goldK?gold:k4);else if(Abs(r-h*0.3)<Vd(0.8,0.55,0.5,0.5)&&!(cx>0&&Abs(cy)<1))put(i,y+j,Q<2?1:0,up);else if(Abs(j+0.5-wave)<Vd(0.9,0.6,0.5,0.5))put(i,y+j,Q<2?1:0,up);}
    return;
   }
  }
  sealed class Fen
  {
   public int head=2,lights=1,pic,cols=2,rows=2,frame=1,hood,apron;public double wide=1.2,high=2.2,sill=0.9;public bool key,shut,cross,blind,open;
   public Fen With(Action<Fen>f){var r=(Fen)MemberwiseClone();f(r);return r;}
  }
  int[]Outs(string f,string h,string q,string m)=>Array.ConvertAll((Q==0?f:Q==1?h:Q==2?q:m).ToCharArray(),c=>c-'0');
  void Fenster2(Pen w,int cx2,int y,int gap,Fen k,int th,bool odd=false)
  {
   int lim=gap>0?Max(1,gap-V(10,5,2,1)):9999,n=Min(lim,Max(V(5,3,1,1),(int)Round(k.wide*U)));if(((n^cx2)&1)==1)n+=n>1&&(n>k.wide*U||n>=lim)?-1:1;double r=n/2.0,ev=(n&1)==0?0.5:0;int head=k.head;
   int high=Max(V(6,3,2,1),(int)Round(k.high*U)),lights=Q>2?1:Clamp((n+V(2,1,1,1))/V(9,5,3,9),1,k.lights);if(Q>2&&n<3)head=0;int up=Rise(head,r,ev);if(up>high*0.7){if(head==3||head==4||head==6)head=n>3?2:0;up=Rise(head,r,ev);}
   var o=new Win{r=r,head=head,h=Max(1,high-up),back=Max(0,Min(V(6,3,1,1),th-V(2,1,1,1))),glass=V(2,1,1,1),G=k.blind?Back:G,B=F,M=T,T=T,T2=S,S=T,lights=lights,kind=lights>1?k.pic:0,mull=Q==0?2:1.1,sill=V(3,2,1,0),so=V(3,2,1,0),sw=V(3,2,1,0),key=k.key&&Q<2};
   bool room=gap<=0||n+V(8,4,2,2)<=gap;if(Q<2&&!k.blind){o.frame=1;if(lights==1&&k.cols>1&&n>V(11,6,0,0))o.cols=n>V(30,15,0,0)?k.cols+1:k.cols;if(k.rows>0)o.rows=Max(V(5,4,0,0),(high+k.rows)/(k.rows+1));}
   o.step=!room||k.frame==0?new int[0]:k.frame==2?Q==0?new[]{4,4,2,-1,-1}:Q==1?new[]{2,-1}:Q==2?new[]{0}:new int[0]:k.frame==4?Q==0?new[]{-1,-1,-1,-1}:Q==1?new[]{-1,-1}:Q==2&&n>2?new[]{0}:new int[0]:Q==0?new[]{-1,-1,-2}:Q==1?new[]{-1,-1}:Q==2&&n>2?new[]{0}:new int[0];
   if(Q==2&&lights>1&&n<14)o.Whole(k.pic>0&&head>1?1:0);if(k.frame==4&&Q<2)o.wedge=head==1?9:11;if(k.blind)o.inside=(u,yy)=>1;else if(k.open)o.inside=(u,yy)=>0;else if(k.cross&&Q<3&&lights>1){var pic=o.Copy();int ty=(int)(o.h*0.6),tt=V(2,1,1,1);o.inside=(u,yy)=>yy>=ty&&yy<ty+tt?3:pic.In(u,yy);}
   if(k.open)o.sill=0;Put(w,cx2,y,o,k.blind?o.back+1:th);int ring=o.step.Length,w2=n+2*ring,a=(cx2-w2)/2,b=(cx2+w2)/2,top=y+o.Top+ring;
   if(k.frame==3&&Q<3&&room){int hh=V(8,4,2,1);for(int yy=0,i=0;yy<o.h;yy+=hh,i++){int far=(i&1)==0?V(5,3,1,0):V(1,0,0,0),e=Min(o.h,yy+hh);if(far==0)continue;w.Box(a-far,y+yy,-V(2,1,1,0),a,y+e,1,T);w.Box(b,y+yy,-V(2,1,1,0),b+far,y+e,1,T);}}
   if(k.hood>0&&(Q<3||gap>=6))Hood(w,cx2,y,w2,o,k.hood==6?odd?3:2:k.hood);
   if(k.apron>0&&Q<3&&!k.open){int hh=Min(B(k.sill)-V(8,4,2,1),V(14,7,2,1)),y1=y-V(5,3,1,1),y0=y1-hh;if(hh>=V(5,3,1,1)){if(k.apron==3){for(int s=0;s<2;s++)w.Box(s==0?a:b-V(4,2,1,1),y1-V(5,2,0,0),-V(2,1,1,1),s==0?a+V(4,2,1,1):b,y1+V(2,1,1,0),1,T);}else{if(Q<2)w.Box(a,y0,-1,b,y1,0,T);w.Box(a+V(2,1,0,0),y0+V(2,1,0,0),Q<2?-1:0,b-V(2,1,0,0),y1-V(2,1,0,0),Q<2?0:1,Q<2?(byte)0:T);if(k.apron==2&&Q<2)for(int i=0;i<hh/2-V(2,1,0,0);i++)w.Box(cx2/2-2*i-1,y0+V(2,1,0,0)+i,-1,(cx2+1)/2+2*i+1,y1-V(2,1,0,0)-i,0,0==i?T:T);}}}
   if(k.shut&&!k.open){int sw=Max(1,n/2+V(0,0,0,0)),room2=gap>0?(gap-w2)/2:99;sw=Min(sw,room2);if(sw>0)for(int s=0;s<2;s++){int x0=s==0?a-sw:b;w.Box(x0,y,-V(2,1,1,1),x0+sw,y+o.h+(head==0?0:up/2),0,C);if(Q<2)for(int yy=y+V(3,2,0,0);yy<y+o.h-V(3,2,0,0);yy+=V(3,2,0,0))w.Box(x0+V(2,1,0,0),yy,-V(2,1,0,0),x0+sw-V(2,1,0,0),yy+1,-V(1,0,0,0),0);}}
  }
  byte Back;
  void Hood(Pen w,int cx2,int y,int w2,Win o,int kind)
  {
   int ring=o.step.Length,top=y+o.Top+ring,a=(cx2-w2)/2,b=(cx2+w2)/2;
   if(kind==4)
   {
    int e=V(3,2,1,1),low=y+o.h-V(8,4,1,0),ext=(int)Ceiling(o.r)+ring+e+1;for(int x=(cx2>>1)-ext;x<=(cx2>>1)+ext;x++)for(int yy=low;yy<top+e+2;yy++){double u=x+0.5-cx2/2.0;int g1=GapOf(o,u,yy-y,ring+e);if(g1>ring&&g1<=ring+e)w.Box(x,yy,-V(3,2,1,1),x+1,yy+1,1,T);}
    if(Q<2)for(int s=0;s<2;s++){int x0=s==0?a-V(5,3,0,0):b;w.Box(x0,low-V(4,2,0,0),-V(4,2,0,0),x0+V(5,3,0,0),low,1,T);}return;
   }
   if(kind==5){int e=V(4,2,1,1),d=V(3,2,1,1),y0=top+V(2,1,0,0);w.Box(a-e,y0,-d,b+e,y0+V(3,2,1,1),1,T);for(int s=0;s<2;s++)w.Box(s==0?a-e:b+e-V(3,2,1,1),y0-V(10,5,2,1),-d,s==0?a-e+V(3,2,1,1):b+e,y0,1,T);return;}
   if(kind==8)
   {
    int hh=V(11,6,2,1),y0=y+o.h,cnt=Max(5,w2/V(7,4,2,2)|1);if(o.head!=0)return;for(int yy=0;yy<hh;yy++){double wide=w2/2.0-ring+yy*0.45;for(int x=(int)(cx2/2.0-wide);x<cx2/2.0+wide;x++){double u=(x+0.5-cx2/2.0)/wide;int i=(int)Floor((u+1)/2*cnt);bool mid=i==cnt/2;w.Box(x,y0+yy,-(mid?V(3,2,1,1):V(1,1,0,0)),x+1,y0+yy+1,1,(i&1)==0?T:S);}}
    if(Q<2)w.Box(cx2/2-V(4,2,0,0),y0+hh,-V(3,2,0,0),(cx2+1)/2+V(4,2,0,0),y0+hh+V(2,1,0,0),1,T);return;
   }
   // a cornice on two brackets, with a triangle or a segment on it
   int f=top+V(4,2,0,0);if(Q<2){w.Box(a,top,-1,b,f,1,T);for(int s=0;s<2;s++){int x0=s==0?a:b-V(5,3,0,0);w.Box(x0,f-V(9,4,0,0),-V(3,2,0,0),x0+V(5,3,0,0),f,1,T);}}var outs=Outs("2344","23","1","1");for(int i=0;i<outs.Length;i++){int e=Q<2?i+1:1;w.Box(a-e,f+i,-outs[i],b+e,f+i+1,1,T);}
   if(kind<2)return;f+=outs.Length;int ext2=Q<2?outs.Length:1;double half=w2/2.0+ext2;int rise=Max(1,(int)(half*(kind==2?0.5:0.42))),rim=V(4,2,1,1);for(int x=a-ext2;x<b+ext2;x++){double d=Abs(x+0.5-cx2/2.0)/half;int hh=kind==2?(int)Round(rise*(1-d)+0.5):(int)Round(rise*Sqrt(Max(0,1-d*d))+0.4),inner=Max(0,hh-rim);if(inner>0)w.Box(x,f,-V(1,1,0,0),x+1,f+inner,1,S);w.Box(x,f+inner,-outs[outs.Length-1],x+1,f+hh,1,T);}
   if(Q==0&&rise>9)w.Box(cx2/2-2,f,-3,(cx2+1)/2+2,f+5,1,T);
  }
  static int GapOf(Win o,double u,int y,int most){double d=Abs(u);int g=Max(0,(int)Ceiling(d-o.r));if(y<o.h)return g;for(;g<=most;g++)if(y-o.h<Rise(o.head,o.r,d,g))return g;return 99;}
  static readonly string[]Bal0={"######","######",".####.","..##..","..##..",".####.",".####.",".####.",".####.","..##..",".####.","######","######"},Bal1={"###",".#.","###","###",".#.","###"},Bal2={"##","#.","##"},Bal3={"##","#."};
  int RailHigh=>V(16,8,4,2);
  void Balusters(Pen w,int x0,int x1,int y,int z,byte c,int every=0,bool ends=true)
  {
   if(x1-x0<1)return;int th=V(5,3,1,1),h=RailHigh;var pat=Q==0?Bal0:Q==1?Bal1:Q==2?Bal2:Bal3;int per=pat[0].Length,mid=(x0+x1)/2;for(int x=x0;x<x1;x++)for(int r=0;r<pat.Length;r++)if(pat[pat.Length-1-r][((x-mid)%per+per)%per]=='#')w.Box(x,y+r,z,x+1,y+r+1,z+th,c);w.Box(x0,y+pat.Length,z-V(1,1,0,0),x1,y+h,z+th+V(1,1,0,0),c);
   int pw=V(8,4,1,1),o=V(1,1,0,0);void Post(int x){w.Box(x,y,z-o,x+pw,y+h+V(1,1,0,0),z+th+o,c);w.Box(x-o,y+h+V(1,1,0,0),z-2*o,x+pw+o,y+h+V(3,2,0,0),z+th+2*o,c);}if(ends){Post(x0);Post(x1-pw);}if(every>0){int m=Max(1,(int)Round((x1-x0)/(double)every));for(int i=1;i<m;i++)Post(Edge(x1-x0,m,i)+x0-pw/2);}
  }
  void Gebaelk(Mass m,int y,int e,int order,int frieze,int mask=15,string text=null,int phase=5)=>Do(phase,()=>
  {
   var h=Dritteln(e,frieze);var rows=Balken1(h[0],order);for(int i=0;i<h[1];i++)rows.Add(new Lz(0,k1));rows.AddRange(Sims1(h[2],order));for(int s=0;s<4;s++)if((mask>>s&1)!=0){var q=Of(m,s);int n=m.Long(s);Krone(q,0,n,y,rows,1,(mask>>((s+1)&3)&1)!=0,(mask>>((s+3)&3)&1)!=0);Schmuck(n,y+h[0],h[1],frieze==2&&s!=0?1:frieze,text??"",0,(x,j,o,c)=>{if(o>0)q.Box(x,j,-o,x+1,j+1,0,c);else q.Set(x,j,0,c);});}
  });
  // ---- fronts put together from bays: windows in rows, giant orders, porches, gables, domes, figures ----
  int hoodK,frameK=1,apronK,ordK=4,schaftK=2,friesK,achse;bool markise;
  void Axen(Mass m,int s,int k,params string[]rows)=>Do(4,()=>
  {
   var w=Of(m,s);int n=m.Long(s);for(int i=0;i<m.N;i++)
   {
    string row=rows[Min(i,rows.Length-1)];if(row==""||row=="-")continue;bool each=row[0]=='=';var l=(each?row.Substring(1):row).Split(' ');int y=m.ys[i],h=m.ys[i+1]-Slab-y;for(int j=0;j<k;j++)
    {
     string q=each?l[Min(l.Length-1,k-1-j)]:l[Min(l.Length-1,Min(j,k-1-j))];if(q=="-")continue;int a0=Edge(n,k,j),gap=Edge(n,k,j+1)-a0,o=q.IndexOf(':');double wide=Num(o<0?q.Substring(1):q.Substring(1,o-1))*(kx<1?Max(0.7,kx):1+(kx-1)*0.6);if("DJdYZ".IndexOf(q[0])>=0)wide=Max(wide,1.05);int wd=Max(1,Min(gap-V(4,2,1,0),B(wide)));if(((wd^gap)&1)==1)wd+=wd>1?-1:1;int x0=a0+(gap-wd)/2;achse=gap;w.Where(x0+wd/2,m.th+3,out int px,out int pz);foreach(var kn in Schacht(m))if(px-shift>=kn.x0&&px-shift<kn.x1&&pz>=kn.z0&&pz<kn.z1)q="K"+q.Substring(1);Teil(w,m,q[0],x0,x0+wd,y,h,o<0?"":q.Substring(o+1),gap,i*31+j+s*102,i);
    }
   }
  });
  bool Klas(Pen w,Mass m,char k,int x0,int x1,int y,int h,int ya,int yb,int no,int lev)
  {
   int n=x1-x0,th=m.th,hh=yb-ya,cx2=x0+x1,gap=achse;bool odd=(no&1)==1;Fen F0(int head,int hood)=>new Fen{head=head,hood=hood,frame=frameK,apron=apronK,wide=n/(double)U,high=hh/(double)U,sill=(ya-y)/(double)U,key=head>0};void Fl(Fen f){if(f.hood>0&&f.head==0){int top=yb+(Q<2?V(17,9,0,0):1);if(top>y+h+Slab)f.hood=0;}Fenster2(w,cx2,ya,gap,f,th,odd);}
   switch(k)
   {
    case 'w':Fl(F0(0,0));return true;case 'W':Fl(F0(0,1));return true;case 'V':Fl(F0(0,2));return true;case 'S':Fl(F0(0,3));return true;case 'X':Fl(F0(0,6));return true;case 'R':Fl(F0(2,Q<2?0:0));return true;case 'r':{var f=F0(2,0);f.frame=1;f.key=false;f.apron=0;Fl(f);return true;}
    case 'O':{double r=Min(n,hh)/2.0;var o=new Win{r=r,head=9,h=(int)Ceiling(r),back=V(4,2,1,0),glass=1,G=Pane(no),B=F,M=T,T=T,S=T,step=Q==0?new[]{-1,-2,-1}:Q==1?new[]{-1}:Q==2?new[]{0}:new int[0],cols=2,rows=V(8,5,0,0),frame=Q<2?1:0};Put(w,cx2,(ya+yb)/2-o.h,o,th);return true;}
    case 'A':case 'H':{var f=F0(2,0);f.lights=1;double r=n/2.0;int up=Rise(2,r,(n&1)==0?0.5:0);if(k=='H'){f.high=up/(double)U;ya=yb-up;}var o=new Win{r=r,head=2,h=Max(1,k=='H'?1:hh-up),back=Min(V(6,3,1,0),th-1),glass=V(2,1,1,1),G=Pane(no),B=F,M=F,T=T,T2=S,S=T,key=Q<2,kind=Q<2?5:0,cols=Max(2,n/V(12,7,3,3)),rows=V(20,10,0,0),frame=Q<2?1:0,step=Q==0?new[]{2,-1,-1,-2}:Q==1?new[]{0,-1}:Q==2?new[]{0}:new int[0],sill=k=='H'||ya>y+1?V(3,2,1,0):0,so=V(3,2,1,0),sw=V(3,2,1,0)};if(Q==2&&n>4){o.lights=n>8?3:2;o.mull=1;o.M=F;o.Whole(0);}Put(w,cx2,ya,o,th);if(Q<2&&k=='A'&&o.h>V(10,6,0,0))foreach(int x in new[]{x0-V(5,3,0,0),x1})w.Box(x,ya+o.h-V(5,3,0,0),-V(3,2,0,0),x+V(5,3,0,0),ya+o.h,1,T);return true;}
    case 'L':{int side=Max(1,n*26/100),po=Max(1,n*7/100),mid=n-2*side-2*po,sh=hh*68/100;w.Box(x0,ya,0,x1,ya+sh,th,0);foreach(int a0 in new[]{x0,x1-side})Glas(w,a0,a0+side,ya,ya+sh,Min(th-1,V(4,2,1,0)),Pane(no),5,1);{var o=new Win{r=mid/2.0,head=2,h=sh,back=Min(th-1,V(4,2,1,0)),glass=1,G=Pane(no),B=F,M=F,T=T,S=T,cols=2,rows=V(10,6,0,0),frame=Q<2?1:0,kind=Q<2?5:0,step=Q==0?new[]{-1,-2}:Q==1?new[]{-1}:new int[0],key=Q<2};Put(w,cx2,ya,o,th);}foreach(int a0 in new[]{x0+side,x1-side-po,x0-po,x1})w.Box(a0,ya,-V(2,1,0,0),a0+po,ya+sh,V(4,2,1,1),T);foreach(int a0 in new[]{x0-po,x1-side-po})w.Box(a0,ya+sh,-V(3,2,1,0),a0+side+2*po,ya+sh+V(5,3,1,1),1,T);w.Box(x0-po-V(2,1,0,0),ya-V(3,2,1,1),-V(3,2,1,1),x1+po+V(2,1,0,0),ya,1,T);return true;}
    case 'C':{int t=V(2,1,1,1),side=n*22/100,d=Min(th-1,V(3,2,1,0)),tr=hh*74/100;w.Box(x0,ya,0,x1,yb,th,0);w.Box(x0,ya,d,x1,yb,d+1,Pane(no));if(Q<3){foreach(int x in new[]{x0,x0+side,x1-side-t,x1-t})w.Box(x,ya,d-V(1,0,0,0),x+t,yb,d+t,F);foreach(int yy in new[]{ya,yb-t})w.Box(x0,yy,d-V(1,0,0,0),x1,yy+t,d+t,F);if(Q<2)foreach(int a0 in new[]{x0,x1-side})w.Box(a0,ya+hh/2,d,a0+side,ya+hh/2+t,d+t,F);}int f=V(3,2,1,0);if(frameK>0&&f>0){w.Box(x0-f,ya-f,-1,x0,yb+f,1,T);w.Box(x1,ya-f,-1,x1+f,yb+f,1,T);w.Box(x0,yb,-1,x1,yb+f,1,T);w.Box(x0-f,ya-f,-V(2,1,1,0),x1+f,ya,1,T);}return true;}
    case 'U':{int po=Max(1,V(4,2,1,1)),one=(n-po)/2;var big=new Win{r=n/2.0,head=2,h=Max(1,hh-Rise(2,n/2.0,(n&1)==0?0.5:0)),back=V(3,2,1,0),glass=1,G=S,B=F,M=T,T=T,T2=S2,S=T,wedge=Q<2?11:0,step=Q==0?new[]{-1,-1,-1}:Q==1?new[]{-1}:new int[0],sill=V(3,2,1,0),so=V(3,2,1,0),sw=V(3,2,1,0)};big.inside=(u,yy)=>1;Put(w,cx2,ya,big,th);foreach(int a0 in new[]{x0,x1-one})Put(w,2*a0+one,ya,new Win{r=one/2.0,head=2,h=Max(1,hh*72/100-one/2),back=V(5,3,1,0),glass=1,G=Pane(no),B=F,M=F,T=T,S=T,cols=1,rows=V(9,5,0,0),frame=Q<2?1:0},th);if(Q<2){w.Box(x0+one,ya,V(1,1,0,0),x0+one+po,ya+hh*72/100-one/2,V(5,3,0,0),T);int c=cx2/2,rr=n/9;if(rr>1)for(int x=-rr;x<rr;x++)for(int v=-rr;v<rr;v++)if(Sq(x+0.5)+Sq(v+0.5)<rr*rr)w.Box(c+x,yb-n/4+v,0,c+x+1,yb-n/4+v+1,V(5,3,0,0),v*v+x*x<rr*rr/3?G:(byte)0);}return true;}
    case 'B':{ya=y+V(2,1,0,0);hh=yb-ya;var f=F0(0,hoodK>0?hoodK:1);f.sill=0;Fl(f);int o=V(10,5,1,0),dp=B(0.6),t=V(4,2,1,1),a0=Max(x0-o,x0-(gap-n)/2),a1=x1+(x0-a0);w.Box(a0,y-t,-dp,a1,y,0,T);w.Box(a0-V(1,1,0,0),y-1,-dp-V(1,1,0,0),a1+V(1,1,0,0),y,0,T);if(Q<3){Balusters(w,a0,a1,y,-dp,T);if(Q<2)foreach(int e in new[]{0,1})for(int z=V(5,3,0,0);z<dp;z++){int x=e==0?a0:a1-V(4,2,0,0);if(z%V(5,3,1,1)<V(3,2,1,1))w.Box(x,y,-dp+z,x+V(4,2,0,0),y+V(13,6,0,0),-dp+z+1,T);w.Box(x,y+V(13,6,0,0),-dp+z,x+V(4,2,0,0),y+V(16,8,0,0),-dp+z+1,T);}foreach(int x in new[]{a0+V(2,1,0,0),a1-V(6,3,1,1)})for(int z=0;z<dp-1;z++)w.Box(x,y-t-(dp-z)*8/10,-z-1,x+V(4,2,1,1),y-t,-z,T);}return true;}
    case 'Q':{int t=V(2,1,1,1),d=Min(th-1,V(3,2,1,0)),low=ya+V(6,3,1,0),tr=yb-hh*20/100;w.Box(x0,low,0,x1,yb,th,0);w.Box(x0,low,d,x1,yb,d+1,Pane(no));if(low>ya)w.Box(x0,ya,-V(1,1,0,0),x1,low,V(4,2,1,1),F);if(Q<3){int c=Max(1,(int)Round(n/(1.6*U)));for(int i=0;i<=c;i++){int x=Clamp(x0+Edge(n,c,i)-t/2,x0,x1-t);w.Box(x,low,d-V(1,0,0,0),x+t,yb,d+t,F);}foreach(int yy in new[]{low,tr,yb-t})w.Box(x0,yy,d-V(1,0,0,0),x1,yy+t,d+t,F);}if(frameK>0&&Q<2){int f=V(3,2,0,0);w.Box(x0-f,ya,-V(2,1,0,0),x0,yb+f,1,T);w.Box(x1,ya,-V(2,1,0,0),x1+f,yb+f,1,T);w.Box(x0,yb,-V(2,1,0,0),x1,yb+f,1,T);}if(markise){int o=B(1),hm=V(12,6,2,1),y1=tr+V(6,3,1,1);for(int i=0;i<o;i++){int yy=y1-i*hm/o;for(int x=x0-V(3,2,0,0);x<x1+V(3,2,0,0);x++)w.Box(x,yy-(i==o-1?V(5,3,1,1):0),-1-i,x+1,yy+V(1,1,1,1),-i,((x-x0+64)/V(5,3,1,1)&1)==0?C:C2);}}return true;}
    case 'G':{var f=F0(0,hoodK==1?1:0);Fl(f);if(Q<3){for(int x=x0+V(1,1,0,0);x<x1;x+=V(4,3,2,2))w.Box(x,ya,-1,x+1,yb,0,M);foreach(int yy in new[]{ya+V(2,1,0,0),yb-V(3,2,1,1)})w.Box(x0,yy,-1,x1,yy+1,0,M);}return true;}
    case 'K':{var f=F0(0,0);f.blind=true;Back=k1==T?S:T;Fl(f);return true;}
    case 'N':{var f=F0(2,0);f.blind=true;f.key=true;Back=S;int was=th;double r=n/2.0;var o=new Win{r=r,head=2,h=Max(1,hh-Rise(2,r,(n&1)==0?0.5:0)),back=Min(th-2,V(6,3,1,1)),glass=1,G=S,B=F,M=T,T=T,T2=S,S=T,key=Q<2,step=Q==0?new[]{-1,-2}:Q==1?new[]{-1}:new int[0],sill=V(4,2,1,0),so=V(5,3,1,0),sw=0};o.inside=(u,yy)=>1;Put(w,cx2,ya,o,o.back+1);if(Q<3)Figur(w,cx2/2,ya,V(1,0,0,0),hh*78/100,no%2==0?0:2,T);return true;}
    case 'D':case 'J':case 'd':{Pforte1(w,m,x0,x1,ya,yb,k=='J'?2:0,n>B(1.3),no,k=='d'?0:1);if(k=='D'&&Q<3){var o=new Win{r=n/2.0,head=0,h=hh,step=Q==0?new[]{-1,-1,-2}:Q==1?new[]{-1,-1}:new int[0],T=T};int w2=n+2*o.step.Length;T=T;Hood(w,cx2,ya,w2,o,hoodK==6||hoodK==0?1:hoodK);}return true;}
    case 'Y':case 'Z':{var f=F0(k=='Y'?2:0,0);f.open=true;f.apron=0;f.frame=Max(1,frameK);Fl(f);Way(w,cx2/2,ya);return true;}
   }
   return false;
  }
  void Pforte1(Pen w,Mass m,int x0,int x1,int y0,int y1,int hd,bool two,int no,int frame)
  {
   int n=x1-x0,th=m.th,hh=y1-y0,up=Rise(hd,n/2.0,(n&1)==0?0.5:0),dh=Min(hh-V(6,3,0,0)-(hd==0?0:up/3),Max(V(34,17,0,0),hh*74/100)),d=Min(th-1,V(4,2,1,0)),t=V(2,1,1,1);double r=n/2.0;if(Q>1)dh=hd==0?hh:hh-up;bool light=hh-dh>V(4,2,0,0);if(!light)dh=hh;bool offen=doorsOpen&&Q<2;var leaf=Leaves(r,dh,two,1,Q);var o=new Win{r=r,head=hd,h=Max(1,hh-up),back=d,glass=V(2,1,1,1),G=Pane(no),B=F,M=F,T=T,T2=S,S=T,key=hd>0&&Q<2,step=frame==0&&Q>0?new int[0]:Q==0?frame==0?new[]{-1,-1}:new[]{2,-1,-1,-2}:Q==1?new[]{0,-1}:Q==2&&n>2?new[]{0}:new int[0]};
   o.doorPaint[4]=W2;o.doorPaint[5]=W;o.doorPaint[6]=M;o.doorPaint[7]=Pane(no);o.inside=(u,y)=>{if(y<dh)return offen?0:leaf(u,y);if(y<dh+t)return 2;double v=y-dh,a0=Atan2(v,u)/(PI/6);return Q<2&&(hd==2?Abs(a0-Round(a0))*Sqrt(u*u+v*v)<0.8:Abs(Abs(u)-n/4.0)<0.6||Abs(u)<0.6)||Abs(u)>r-1.1?2:1;};Put(w,x0+x1,y0,o,th);if(Q<2&&y0>1)w.Box(x0,y0-V(2,1,0,0),-V(2,1,0,0),x1,y0,th,P);Way(w,(x0+x1)/2,y0);if(!offen||!inside)return;
   int hw=two?n/2:n;foreach(int s in two?new[]{0,1}:new[]{no&1}){int xx=s==0?x0:x1-t;for(int i=0;i<hw;i++)for(int y=0;y<dh-1;y++){int e=Min(i,hw-1-i),p=dh/3;bool rahm=e<2||y%p<2||y>dh-4;if(w.Get(xx,y0+y,d+1+i)==0)w.Box(xx,y0+y,d+1+i,xx+t,y0+y+1,d+2+i,rahm?W2:W);}}
  }
  void Ordnung(Mass m,int s,int k,int y0,int y1,char art,double wide,int order=0,Func<int,bool>ok=null)=>Do(5,()=>
  {
   if(order==0)order=ordK;var w=Of(m,s);int n=m.Long(s),d=Max(1,B(wide)),h=y1-y0;bool zwei=char.IsUpper(art);for(int i=0;i<=k;i++){if(ok!=null&&!ok(i))continue;int c=Edge(n,k,i),half=zwei?d+V(3,2,1,0):d/2;c=Clamp(c,half,n-half);foreach(int x0 in zwei?new[]{c-d-V(2,1,0,0),c+V(2,1,0,0)}:new[]{c-d/2}){if(w.Get(x0+d/2,y0+h/2,0)==0||w.Get(x0+d/2,y0+h/2,-V(6,4,2,2))!=0)continue;if(char.ToLower(art)=='p')Pilaster(w,x0,y0,d,h,V(3,2,1,1),order,schaftK);else Saeule(w,x0,y0,-d*6/10,h,d,order,schaftK,1);}}
  });
  Mass Portikus(Mass m,int s,double at,double wide,double deep,int y0,int y1,int n,double thick,int e,char top,int order=0,bool paare=false,int frieze=1,string text=null,int figur=1,double steep=0.5)
  {
   if(order==0)order=ordK;int a0=X(at-wide/2),a1=X(at+wide/2),dp=Max(1,B(deep));var v=new Mass{th=Wall0,wall=S,hollow=false,use="-",low=y1,no=70+todo.Count,ys=new[]{y1,y1+e}};if(s==0)(v.x0,v.x1,v.z0,v.z1)=(a0,a1,m.z0-dp,m.z0);else if(s==2)(v.x0,v.x1,v.z0,v.z1)=(a0,a1,m.z1,m.z1+dp);else if(s==1)(v.x0,v.x1,v.z0,v.z1)=(m.x0-dp,m.x0,a0,a1);else(v.x0,v.x1,v.z0,v.z1)=(m.x1,m.x1+dp,a0,a1);
   most=Max(most,y1+e+(top=='g'?(int)((a1-a0)*0.5*steep):0)+B(3));int d=Max(1,B(thick));Do(5,()=>
   {
    g.Box(v.x0,y1,v.z0,v.x1,y1+e,v.z1,S);var w=Of(v,s);int len=a1-a0,pr=paare?n/2:n;for(int i=0;i<pr;i++){int c=pr==1?len/2:Edge(len-(paare?2*d+V(6,3,1,0):d),pr-1,i)+(paare?d+V(3,2,1,0):d/2);foreach(int x0 in paare?new[]{c-d-V(3,2,1,0),c+V(3,1,0,0)}:new[]{c-d/2})Saeule(w,Clamp(x0,0,len-d),y0,0,y1-y0,d,order,schaftK);}
    double step=len/(double)Max(1,pr-1);int back=(int)Round(dp/Max(step,1))-1;for(int j=1;j<=back;j++)foreach(int x0 in new[]{0,len-d})Saeule(w,x0,y0,j*dp/(back+1),y1-y0,d,order,schaftK);if(Q<3&&dp>d+V(6,3,1,1))foreach(int x0 in new[]{0,len-d})w.Box(x0,y0,dp-V(3,2,1,1),x0+d,y1,dp,T);if(Q<2)for(int x=v.x0+d;x<v.x1-d;x++)for(int z=v.z0+d;z<v.z1-2;z++)if((x-v.x0)%B(1)>V(3,2,0,0)&&(z-v.z0)%B(1)>V(3,2,0,0))g.Set(x,y1,z,0);
   });int mask=15&~(1<<(s+2)%4);Gebaelk(v,y1,e,order,frieze,mask,text);if(top=='g')Dreieck(v,s,y1+e,steep,figur,0);else if(top=='b')Balu(v,y1+e,n>4?n-1:2,mask);return v;
  }
  void Dreieck(Mass v,int s,int y,double steep,int figur,int deep)=>Do(5,()=>
  {
   var w=Of(v,s);int n=v.Long(s),dp=deep>0?deep:s%2==0?v.z1-v.z0:v.x1-v.x0,ov=V(6,3,1,1),t=V(6,3,1,1),rec=V(4,2,0,0),sl=V(3,2,1,1);int Ho(int x)=>(int)Round((Min(x,n-1-x)+0.5+ov)*steep);for(int x=-ov;x<n+ov;x++){int h=Ho(x)+t,low=Max(0,h-t-(int)Ceiling(steep));w.Box(x,y+low,-ov,x+1,y+h,V(3,2,1,1),T);if(Q==0)w.Box(x,y+low-2,-ov+2,x+1,y+low,2,T);if(Q<2&&Min(x,n-1-x)%V(6,4,1,1)<V(3,2,1,1)&&x>=0&&x<n)w.Box(x,y+low-V(4,2,0,0),-V(1,1,0,0),x+1,y+low,2,T);if(x>=0&&x<n)w.Box(x,y,rec,x+1,y+low,rec+V(4,2,1,1),S);w.Box(x,y+h-t,V(3,2,1,1),x+1,y+h-V(1,1,0,0),dp,R);}
   int top=Ho(n/2)-V(3,2,0,0);if(figur==0||Q>2||top<V(9,5,3,9))return;if(figur==2&&Q<2){int st=V(13,8,0,0);for(int i=0;i*st<n/2;i++)foreach(int f in i==0?new[]{1}:new[]{-1,1}){int x=n/2+f*i*st,hh=Ho(x+f*V(4,2,0,0))-V(4,2,0,0);if(hh<V(7,5,0,0))continue;Figur(w,x,y,rec-V(4,2,0,0),Min(hh,V(34,17,0,0)),i==0?6:i%3==0?3:i%2==0?0:2,T);}return;}
   double r=Min(top*0.36,B(1.6)),cy=y+top*0.4;int R0=(int)(r*2.7)+2;for(int x=n/2-R0;x<=n/2+R0;x++)for(int yy=y;yy<y+top;yy++){double u=x+0.5-n/2.0,v0=yy+0.5-cy,q=Sqrt(u*u+v0*v0);bool on=figur==3?q<r&&q>r*0.62&&Sin(Atan2(v0,u)*12)>-0.6||q<r*0.3:q<r*0.66||q<r&&q>r*0.8;if(!on&&Abs(u)>r){double k=(Abs(u)-r)/r,wv=cy-r*0.25+Sin(k*4)*r*0.22*(1.4-k);on=k<1.6&&Abs(yy+0.5-wv)<Max(0.7,r*0.15*(1.7-k));}if(on&&yy<y+Ho(x)-1)w.Box(x,yy,rec-V(3,2,1,1)+(Q==2?0:0),x+1,yy+1,rec,goldK?Ma("Gold"):T);}
  });
  void Balu(Mass m,int y,int k,int mask=15,byte c=0,int aus=-1){byte cc=c==0?T:c;Do(5,()=>{int o=aus<0?V(2,1,0,0):aus;for(int s=0;s<4;s++){if((mask>>s&1)==0)continue;var w=Of(m,s);int n=m.Long(s),kk=Max(1,(int)Round(k*(double)n/Max(1,m.Long(0))));if(s%2==0)kk=k;if(w.Get(n/2,y-1,V(2,1,0,0))==0)continue;Balusters(w,-o,n+o,y,-o,cc,n/kk);}});}
  void Figur(Pen q,int x,int y,int z,int h,int look,byte body,byte trim=0)
  {
   byte dark=Like(body);if(trim==0)trim=goldK?Ma("Gold"):body;if(h<4){q.Box(x,y,z-1,x+1,y+h,z,body);return;}if(h<15){int hd=h>6?2:1,sh0=y+h-hd,w0=h>8?2:1;q.Box(x-w0,y,z-2,x+w0,y+h*2/5,z,body);q.Box(x-1,y+h*2/5,z-2,x+1,sh0,z,body);q.Box(x-w0,sh0-Max(2,h/4),z-2,x+w0,sh0,z,body);q.Box(x-1,sh0,z-2,x+1,y+h,z-(h>6?0:1),body);if(h>6){for(int i=0;i<h*2/5;i++)q.Set(x-(i&1),y+i,z-2,dark);q.Box(x-w0,sh0-h/4-1,z-2,x-w0+1,sh0-1,z-1,dark);}if(look==3)foreach(int f in new[]{-1,1})for(int i=0;i<h/3;i++)q.Box(f<0?x-w0-1-i/2:x+w0-1,y+h/2+i,z-1,f<0?x-w0+1:x+w0+1+i/2,y+h/2+i+1,z,dark);if(look==6)q.Box(x-w0-2,sh0-1,z-2,x+w0,sh0,z-1,trim);if(look==2)q.Box(x+w0,y,z-2,x+w0+1,y+h,z-1,trim);return;}
   double k=h/32.0;double X0(double v)=>x+v*k;double Y0(double v)=>y+v*k;double cz=z-4.4*k;double Z0(double v)=>cz+v*k;bool lady=look!=0;double[]wide=lady?new[]{0,5.2,3,5.0,12,4.2,17,3.3,20,3.6,23,4.4,25,4.6,26.2,2.4}:new[]{0,4.6,3,4.6,12,4.4,17,4.0,21,4.8,24,5.4,25.4,5.0,26.4,2.2};
   q.Fill(X0(-6),y,Z0(-5),X0(6),Y0(26.4),Z0(4.4),(a0,b0,c0)=>{double yy=(b0-y)/k,r=Radius(wide,yy),u=(a0-x)/k,v=(c0-cz)/k,an=Atan2(v,u),fold=Sin(an*(lady?9:7)+yy*(lady?0.05:0.16)+look),rr=r*(1+(yy<18?0.06*fold:0));if(Sq(u/rr)+Sq(v/(rr*0.68))>1)return 0;if(yy<18&&fold<-0.35)return dark;if(!lady&&Abs(yy-11-(u+5)*1.25)<0.8&&v<0)return dark;return lady&&Abs(yy-18.4)<0.7?trim:body;});
   Rod(q,x,Y0(25.6),cz,x,Y0(27.4),cz,1.5*k,1.4*k,body);Ball(q,x,Y0(29.2),Z0(-0.25),2.05*k,2.55*k,2.35*k,body);q.Fill(X0(-2.6),Y0(28.4),Z0(-2.6),X0(2.6),Y0(32.2),Z0(2.8),(a0,b0,c0)=>{double u=(a0-x)/k,v=(c0-cz)/k,w=(b0-y)/k-29.3;if(Sq(u/2.4)+Sq(v/2.7)+Sq(w/2.8)>1)return 0;return v>-0.9||w>1.5||look==6&&w>0.1&&w<1.1?look==6||look==2?trim:dark:0;});
   double ax=lady?4.2:4.9,ar=lady?1.15:1.35;void Arm(double x0,double y0,double z0,double x1,double y1,double z1,double r)=>Rod(q,X0(x0),Y0(y0),Z0(z0),X0(x1),Y0(y1),Z0(z1),r*k,r*0.85*k,body);if(look==0){Arm(ax,24.2,0,6.6,20.5,-2.4,ar);Arm(6.6,20.5,-2.4,6.4,23.6,-6,ar*0.9);Arm(-ax,24.2,0,-5.4,18.4,-1,ar);Arm(-5.4,18.4,-1,-3.4,16.8,-4.2,ar*0.9);return;}
   if(look==2){Arm(ax,24.2,0,7,21,-1,ar);Arm(7,21,-1,7.4,25.4,-2.2,ar*0.9);Rod(q,X0(7.6),y,Z0(-2.6),X0(7.6),Y0(35),Z0(-2.6),0.5*k,0.5*k,trim);}else if(look==3){Arm(ax,24,0,6.2,25.6,-3,ar);Arm(6.2,25.6,-3,6.2,28.4,-5.8,ar*0.9);q.Fill(X0(3.4),Y0(27),Z0(-6.8),X0(9),Y0(33),Z0(-5.4),(a0,b0,c0)=>{double r=Sqrt(Sq((a0-x)/k-6.2)+Sq((b0-y)/k-30));return r<2.6&&r>1.4?trim:0;});foreach(int s in new[]{-1,1})q.Fill(X0(s<0?-13:1),Y0(11),Z0(1.6),X0(s<0?-1:13),Y0(34),Z0(3.4),(a0,b0,c0)=>{double u=Abs((a0-x)/k)-1.4,w=(b0-y)/k,hi=23+9.5*Sin(Min(1,u/8)*PI/2),lo=21-(u<5?1.2*u:6-(u-5)*3.4)-Mod((int)(u*1.1),2);return u<0||u>9.6||w>hi||w<lo?0:Mod((int)Floor(u*0.9),2)==0?body:dark;});}
   else{Arm(-ax,24.2,0,-7.4,25.6,-1.6,ar);Arm(-7.4,25.6,-1.6,-8.4,29.4,-2.4,ar*0.9);Rod(q,X0(-13),Y0(30),Z0(-2.4),X0(-4),Y0(30),Z0(-2.4),0.5*k,0.5*k,trim);foreach(double u in new[]{-12.6,-4.4}){Rod(q,X0(u),Y0(30),Z0(-2.4),X0(u),Y0(22),Z0(-2.4),0.35*k,0.35*k,trim);q.Box((int)Round(X0(u-2.2)),(int)Y0(21),(int)Round(Z0(-4.4)),(int)Round(X0(u+2.2)),(int)Y0(21)+Max(1,(int)k),(int)Round(Z0(-0.4)),trim);}Arm(ax,24.2,0,6,18.8,-1.4,ar);Rod(q,X0(6.4),Y0(17.6),Z0(-3),X0(7.4),Y0(3),Z0(-3.6),0.7*k,0.5*k,trim);q.Box((int)Round(X0(4.6)),(int)Y0(17),(int)Round(Z0(-3.6)),(int)Round(X0(8.4)),(int)Y0(17)+Max(1,(int)k),(int)Round(Z0(-2.4)),trim);return;}
   Arm(-ax,24.2,0,-5.8,18.6,0.2,ar);Arm(-5.8,18.6,0.2,-4.8,15.4,-1.6,ar*0.9);
  }
  void Denkmal(int cx,int y,int cz,int ph,int h,int look,int turn,byte body,byte trim=0)=>Do(7,()=>{if(Q>2&&h>5)h=3;var p=g.At(cx,0,cz,turn);int w=Max(1,h/6);p.Box(-w,y,-w,w,y+ph,w,T);if(Q<2&&ph>4){p.Box(-w-1,y,-w-1,w+1,y+2,w+1,T);p.Box(-w-1,y+ph-2,-w-1,w+1,y+ph,w+1,T);}Figur(p,0,y+ph,Q>1?1:(int)(4.4*h/32.0),h,look,body,trim);most=Max(most,y+ph+h+4);});
  void Kuppel(double cx,double cz,int y,double r,int hd,int n,int art,double form,byte c,byte rib,double lat)=>Do(2,()=>
  {
   if(Q>1)n=Max(4,Min(n,(int)(r*6.3/V(0,0,5,4))));int t=V(7,4,2,1),e=V(5,3,1,1);double rr=art==2?r+B(0.85):r;Drum(g,cx,cz,y,y+V(8,4,1,1),rr+V(4,2,1,0),rr-r+t+V(4,2,1,0),0,T);Drum(g,cx,cz,y,y+hd,r,t,0,S);double bay=2*PI*r/n;int wn=Max(1,(int)(bay*0.42)),wh=Max(2,hd*58/100),wy=y+hd*22/100;
   for(int i=0;i<n;i++){double an=i*2*PI/n,bn=an+PI/n;if(Q<3||i%2==0){var o=art==0?new Win{r=Min(wn,wh)/2.0,head=9,h=(int)Ceiling(Min(wn,wh)/2.0),back=V(4,2,1,0),glass=1,G=G,B=F,M=F,T=T,S=T,cols=2,frame=Q<2?1:0,step=Q==0?new[]{-1,-2}:Q==1?new[]{-1}:new int[0]}:new Win{r=wn/2.0,head=2,h=Max(1,wh-(int)(wn*0.5)),back=V(4,2,1,0),glass=1,G=G,B=F,M=F,T=T,S=T,cols=wn>V(12,7,9,9)?2:1,rows=V(9,5,0,0),frame=Q<2?1:0,step=Q==0?new[]{-1,-1}:Q==1?new[]{-1}:new int[0],sill=V(2,1,0,0),so=V(2,1,0,0)};PutRound(g,cx,cz,r,0,an,wy,o,t+1);}if(art==0)continue;double q=art==2?rr-V(6,3,1,1):r;int d=art==2?Max(1,(int)(bay*0.2)):Max(1,(int)(bay*0.17)),px=(int)Round(cx+Sin(bn)*q),pz=(int)Round(cz-Cos(bn)*q);if(art==2)Drum(g,px,pz,y+V(8,4,1,1),y+hd-V(6,3,1,1),Max(0.8,d/2.0),0,0,k1==0?T:k1);else Drum(g,px,pz,y+V(8,4,1,1),y+hd-V(6,3,1,1),Max(0.8,d*0.6),0,0,T);if(Q<2)foreach(int yy in new[]{y+V(8,4,0,0),y+hd-V(9,5,0,0)})Drum(g,px,pz,yy,yy+V(3,2,0,0),d/2.0+V(2,1,0,0),0,4,T);}
   for(int i=0;i<V(7,4,1,1);i++)Drum(g,cx,cz,y+hd-V(6,3,1,1)+i,y+hd-V(6,3,1,1)+i+1,rr+V(1+i,1+i,1,1),rr-r+t+V(1+i,1+i,1,1),0,T);int y1=y+hd+V(1,1,0,0);if(art==2&&Q<2){int nb=n*4;for(int x=(int)(cx-rr)-1;x<=cx+rr;x++)for(int z=(int)(cz-rr)-1;z<=cz+rr;z++){double u=x+0.5-cx,v=z+0.5-cz,d=Sqrt(u*u+v*v);if(d>rr||d<=rr-V(4,2,1,1))continue;double q=(Atan2(u,-v)/(2*PI)+1)*nb;g.Box(x,y1+V(12,6,0,0),z,x+1,y1+V(15,8,0,0),z+1,T);if(q-Floor(q)<0.5)g.Box(x,y1,z,x+1,y1+V(12,6,0,0),z+1,T);}}
   int H=Max(2,(int)(r*form)),sh=V(5,3,2,1),at=V(6,3,1,0);Drum(g,cx,cz,y1,y1+at,r-V(1,1,0,0),t,0,T);y1+=at;double R0=r-V(2,1,0,0);byte c2=Like(c);int f=(int)R0+2;double rl=Max(Vd(9,5,1.4,1),r*0.17);int Hc=H;if(Q>2)Drum(g,cx,cz,y1-1,y1+1,R0,0,0,c);for(int i=0;i<=H;i++){double q=R0*Sqrt(Max(0,1-Sq(i/(double)H))),q2=R0*Sqrt(Max(0,1-Sq((i+1)/(double)H)));if(q<rl&&lat>0){Hc=i;break;}double hole=Min(q,q2)-sh;if(i+sh>=H||Q>2)hole=-1;for(int x=(int)Floor(cx)-f;x<cx+f;x++)for(int z=(int)Floor(cz)-f;z<cz+f;z++){double u=x+0.5-cx,v=z+0.5-cz,d=Sqrt(u*u+v*v),an=(Atan2(u,-v)/(2*PI)+1)*n+0.5,off=Abs(an-Round(an))*2*PI*d/n;bool rb=rib!=0&&off<V(2,1,1,1)*(Q==2?0.6:0.9)&&r>V(20,10,5,9);double lim=q+(rb?V(2,1,0,0):0);if(d>lim||d<=hole)continue;bool eye=false,rand=false;if(Q<2&&r>B(2)){double ey=i-H*0.36,ex=(Abs(an-Floor(an)-0.5)<0.5?(an-Floor(an)-0.5):0)*2*PI*d/n,er=Min(bay*0.13,H*0.1),dd=Sqrt(Sq(ex)+Sq(ey*0.8));eye=dd<er;rand=dd<er+V(3,2,0,0);}g.Set(x,y1+i,z,d<q-1.6&&!rb?S:rb?rib:eye?G:rand?T:i%V(6,3,2,2)==0&&Q<3?c2:c);}}
   int yt=y1+Hc;if(lat<=0){Knopf(cx,cz,y1+H,B(1.4));return;}int lh=B(lat);if(Q>2){Drum(g,cx,cz,yt-2,yt+lh+1,1,0,0,T);Knopf(cx,cz,yt+lh+1,1);return;}Drum(g,cx,cz,yt-V(3,2,1,1),yt+V(3,2,1,0),rl+V(4,2,1,0),0,0,T);Drum(g,cx,cz,yt,yt+lh,rl*0.62,0,0,G);int nl=Q<2?8:4;for(int i=0;i<nl;i++){double an=i*2*PI/nl+PI/nl;Drum(g,Round(cx+Sin(an)*rl*0.86),Round(cz-Cos(an)*rl*0.86),yt,yt+lh,Vd(1.9,1.1,0.6,0.5),0,0,T);}Drum(g,cx,cz,yt+lh,yt+lh+V(4,2,1,1),rl+V(3,2,1,0),0,0,T);int hl=Max(1,(int)(rl*1.15));for(int i=0;i<hl;i++)Drum(g,cx,cz,yt+lh+V(4,2,1,1)+i,yt+lh+V(5,3,2,2)+i,Max(0.8,rl*Sqrt(1-Sq(i/(double)hl))),0,0,c);Knopf(cx,cz,yt+lh+V(4,2,1,1)+hl,B(1.3));
  });
  void Knopf(double cx,double cz,int y,int h){byte c=goldK||true?Ma("Gold"):M;most=Max(most,y+h+B(1));if(Q>1){g.Box((int)cx,y-1,(int)cz,(int)cx+1,y+Max(1,h),(int)cz+1,c);return;}Drum(g,cx,cz,y-2,y+h/5,Vd(2.2,1.2,0,0),0,0,c);double r=Vd(3.6,2,0,0);for(int i=0;i<2*r;i++)Drum(g,cx,cz,y+h/5+i,y+h/5+i+1,Sqrt(Max(0.6,r*r-Sq(i+0.5-r))),0,0,c);Drum(g,cx,cz,y+h/5,y+h,Vd(1,0.8,0,0),0,0,c);}
  void Freitreppe(Mass m,int s,double at,double wide,int gap,int y1,byte c,bool cheeks=true)=>Do(5,()=>{if(y1<2)return;var w=Of(m,s);int o=s==0||s==2?m.x0:m.z0,n=m.Long(s),a0=X(at-wide/2)-o,a1=X(at+wide/2)-o;if(s==1||s==2)(a0,a1)=(n-a1,n-a0);int rise=V(4,4,2,1),run=V(5,5,2,1),k=(int)Ceiling(y1/(double)rise);for(int i=1;i<k;i++){int y=y1-(int)Round(i*y1/(double)k);w.Box(a0,0,-gap-i*run,a1,y,-gap-(i-1)*run,c);}if(!cheeks||Q>2)return;int cw=V(12,6,2,1),len=(k-1)*run+V(4,2,1,0);foreach(int x in new[]{a0-cw,a1}){w.Box(x,0,-gap-len,x+cw,y1,-gap,S2);w.Box(x-V(1,1,0,0),y1,-gap-len-V(1,1,0,0),x+cw+V(1,1,0,0),y1+V(4,2,1,0),-gap,T);}});
  void Kandelaber(int cx,int cz,int y,int arms,byte li)=>Do(7,()=>{if(Q>2||g.Get(cx,y,cz)!=0)return;int h=V(40,20,9,5),r=V(3,2,1,1);if(Q==2){g.Box(cx,y,cz,cx+1,y+h,cz+1,M);g.Set(cx,y+h,cz,li);if(arms>1){g.Box(cx-1,y+h-1,cz,cx+2,y+h,cz+1,M);g.Set(cx-1,y+h,cz,li);g.Set(cx+1,y+h,cz,li);}return;}Drum(g,cx,cz,y,y+V(5,3,0,0),V(5,3,0,0),0,8,M);Drum(g,cx,cz,y,y+h,V(1,1,0,0),0,0,M);void Glob(int x,int yy){for(int a0=-r;a0<r;a0++)for(int b0=0;b0<2*r;b0++)for(int c0=-r;c0<r;c0++)if(Sq(a0+0.5)+Sq(b0+0.5-r)+Sq(c0+0.5)<=r*r+0.3)g.Set(x+a0,yy+b0,cz+c0,li);}Glob(cx,y+h);if(arms>1){int l=V(9,5,0,0);g.Box(cx-l,y+h-V(7,4,0,0),cz,cx+l,y+h-V(6,3,0,0),cz+1,M);foreach(int x in new[]{cx-l,cx+l}){g.Box(x,y+h-V(7,4,0,0),cz,x+1,y+h-V(4,2,0,0),cz+1,M);Glob(x,y+h-V(4,2,0,0));}}});
  void Dachschrift(Mass m,int s,double at,int y,string text,byte c)=>Do(8,()=>{if(string.IsNullOrWhiteSpace(text)||Q>2)return;var l=Letters(text);int n=l[0].Length;if(n==0)return;int room=m.Long(s),k=Max(1,Min(B(2.2)/7,(int)(room*0.8/n))),wd=n*k;if(wd>room*1.3)return;var w=Of(m,s);int o=s==0?m.x0:m.z0,x0=X(at)-o-wd/2,z=V(6,3,1,1),yb=y+V(8,4,1,1);if(s==1||s==2)x0=room-(X(at)-o)-wd/2;for(int x=0;x<wd;x++){bool post=x%Max(4,B(1.6))==0||x==wd-1;if(post){w.Box(x0+x,m.Y1-1,z+V(2,1,1,1),x0+x+1,yb+7*k,z+V(3,2,2,2),M);if(Q<2)for(int i=0;i<yb+7*k-y;i++)w.Box(x0+x,y+i,z+V(3,2,0,0)+(yb+7*k-y-i)/3,x0+x+1,y+i+1,z+V(5,3,0,0)+(yb+7*k-y-i)/3,M);}foreach(int yy in new[]{yb,yb+7*k-1})w.Box(x0+x,yy,z+V(2,1,1,1),x0+x+1,yy+1,z+V(3,2,2,2),M);for(int r=0;r<7*k;r++)if(l[6-r/k][n-1-x/k]=='#')w.Box(x0+x,yb+r,z,x0+x+1,yb+r+1,z+V(2,1,1,1),c);}most=Max(most,yb+7*k+2);});
  void Fahne(int cx,int cz,int y,double high)=>Do(8,()=>{int h=B(high),n=V(26,13,6,3),fh=V(15,8,4,2),t=V(2,1,1,1);if(Q>2)return;while(y>1&&g.Get(cx,y-1,cz)==0)y--;g.Box(cx,y,cz,cx+t,y+h,cz+t,M);for(int i=0;i<n;i++){int wv=Q<2?(int)Round(Sin(i*5.0/n)*V(2,1,0,0)):0;g.Box(cx+t+i,y+h-fh+wv,cz,cx+t+i+1,y+h+wv,cz+V(1,1,1,1),C);}if(Q<2)g.Set(cx,y+h,cz,Ma("Gold"));most=Max(most,y+h+4);});
  void Uhr2(Mass m,int s,int y,double rad,int vor=0)=>Do(7,()=>{var w=Of(m,s).At(0,0,-vor);double q=Max(1,B(rad));int c=m.Long(s)/2,f=(int)q+V(3,2,1,0);if(Q==3||w.Get(c,y,-V(4,3,1,1))!=0)return;byte we=Ma("Plaster"),bl=Ma("PaintBlack");for(int x=-f;x<f;x++)for(int v=-f;v<f;v++){double u=x+0.5,z=v+0.5,d=Sqrt(u*u+z*z);if(d>f)continue;bool rand=d>q;double an=(Atan2(u,z)/(PI/6)+12)%1;bool zahl=!rand&&d>q*0.74&&(an<0.16||an>0.84),hand=Q<2&&(Abs(u)<1.1&&z>0&&d<q*0.66||Abs(z-u*0.5)<0.8&&u>0&&d<q*0.46);w.Box(c+x,y+v,-V(rand?3:2,rand?2:1,1,1),c+x+1,y+v+1,1,rand?T:zahl||hand||d<1.4?bl:we);}});
  void Sprossen(Mass m)=>Do(3,()=>{if(m.feld==null||Q>2)return;var(x0,z0,lo,hi)=m.feld.Value;int p=V(14,7,3,3);for(int i=0;i<lo.GetLength(0);i++)for(int j=0;j<lo.GetLength(1);j++){if(lo[i,j]==int.MinValue||i%p!=0&&j%p!=0)continue;for(int y=lo[i,j];y<hi[i,j];y++)if(g.Get(x0+i,y,z0+j)==G)g.Set(x0+i,y,z0+j,M);}});
  // ---- rooms of courts, banks, stores and offices ----
  static readonly string[]Stock={
   "pult|30 21 23|-15 12 0 15 14 13 w;-15 0 1 -5 12 12 w;5 0 1 15 12 12 w;-14 2 12 -6 6 13 W;-14 7 12 -6 11 13 W;6 2 12 14 6 13 W;6 7 12 14 11 13 W;-5 14 3 4 15 10 h;8 14 3 13 16 8 B;-11 14 3 -9 15 6 k;-10 15 4 -9 20 5 u;-12 19 3 -7 22 7 n;-5 6 14 5 8 20 c;-5 8 19 5 18 20 c;-5 0 14 -4 6 15 w;4 0 14 5 6 15 w;-5 0 19 -4 8 20 w;4 0 19 5 8 20 w","akten|26 11 33|-13 0 0 13 32 9 w;-13 32 0 13 33 10 W;-12 1 9 -5 8 10 W;-4 1 9 4 8 10 W;5 1 9 12 8 10 W;-12 9 9 -5 16 10 W;-4 9 9 4 16 10 W;5 9 9 12 16 10 W;-12 17 9 -5 24 10 W;-4 17 9 4 24 10 W;5 17 9 12 24 10 W;-12 25 9 -5 31 10 W;-4 25 9 4 31 10 W;5 25 9 12 31 10 W;-9 5 10 -8 6 11 u;0 5 10 1 6 11 u;8 5 10 9 6 11 u;-9 13 10 -8 14 11 u;0 13 10 1 14 11 u;8 13 10 9 14 11 u;-9 21 10 -8 22 11 u;0 21 10 1 22 11 u;8 21 10 9 22 11 u",
   "buch|24 7 33|-12 0 0 12 33 1 w;-12 0 1 -11 33 7 w;11 0 1 12 33 7 w;-12 0 1 12 1 7 w;-12 8 1 12 9 7 w;-12 16 1 12 17 7 w;-12 24 1 12 25 7 w;-13 32 0 13 34 8 W;-11 1 1 11 6 5 B;-11 9 1 11 14 5 B;-11 17 1 11 22 5 B;-11 25 1 11 30 5 B","bank|36 11 17|-18 6 2 18 8 11 w;-18 8 1 18 17 3 w;-18 0 2 -16 14 11 w;16 0 2 18 14 11 w;-15 8 3 15 9 11 c","palme|16 16 34|-4 0 4 4 8 12 o;-5 7 3 5 9 13 o;-1 8 7 1 22 9 w;-7 20 6 7 22 10 n;-2 20 1 2 22 15 n;-5 22 4 5 25 12 n;-1 24 2 1 29 14 n;-6 25 7 6 28 9 n;-1 28 7 1 33 9 n","uhr|12 9 38|-5 0 0 5 5 8 w;-4 5 1 4 26 7 W;-5 26 0 5 36 8 w;-4 36 1 4 38 7 w;-3 28 8 3 34 9 h;0 31 8 1 34 9 k;0 30 8 2 31 9 k;-2 9 7 2 23 8 g;0 12 7 1 20 8 u",
   "buste|12 12 34|-5 0 1 5 3 11 h;-4 3 2 4 18 10 h;-5 18 1 5 20 11 h;-4 20 4 4 24 8 e;-1 24 5 1 26 8 e;-2 26 4 2 31 8 e;-2 30 5 2 32 9 e","tresor|36 13 37|-17 0 0 17 36 4 s;-15 2 4 15 34 5 k;-9 4 5 9 32 9 s;-13 9 5 13 27 9 s;-11 6 5 11 30 9 s;-1 10 9 1 26 11 k;-8 17 9 8 19 11 k;-3 15 9 3 21 12 u;13 14 5 16 22 8 k","faecher|28 8 34|-14 0 0 14 34 6 s;-13 1 6 -7 8 7 k;-6 1 6 0 8 7 k;1 1 6 7 8 7 k;8 1 6 13 8 7 k;-13 9 6 -7 16 7 k;-6 9 6 0 16 7 k;1 9 6 7 16 7 k;8 9 6 13 16 7 k;-13 17 6 -7 24 7 k;-6 17 6 0 24 7 k;1 17 6 7 24 7 k;8 17 6 13 24 7 k;-13 25 6 -7 32 7 k;-6 25 6 0 32 7 k;1 25 6 7 32 7 k;8 25 6 13 32 7 k;-10 4 7 -9 5 8 u;-3 4 7 -2 5 8 u;4 4 7 5 5 8 u;-10 12 7 -9 13 8 u;4 12 7 5 13 8 u;-3 20 7 -2 21 8 u;10 20 7 11 21 8 u",
   "vitrine|28 13 18|-13 0 1 13 9 12 W;-14 9 0 14 10 13 w;-13 10 1 13 17 12 g;-14 17 0 14 18 13 w;-10 10 3 -6 13 7 c;-4 10 4 0 12 8 u;2 10 3 5 14 6 d;7 10 4 11 12 9 r","kleider|30 13 28|-14 26 5 14 27 6 k;-14 0 3 -13 27 8 k;13 0 3 14 27 8 k;-12 10 2 -9 26 10 c;-8 9 2 -5 26 10 d;-4 11 2 -1 26 10 r;0 10 2 3 26 10 h;4 9 2 7 26 10 a;8 11 2 11 26 10 o","puppe|14 13 33|-4 0 3 4 1 10 k;0 1 6 1 12 7 k;-4 11 4 4 26 9 c;-5 19 4 5 25 9 c;-1 26 5 1 28 8 h;-2 28 5 2 32 9 h;-6 14 5 -5 25 8 h;5 14 5 6 25 8 h;-3 31 4 3 33 10 k","regal|24 9 33|-12 0 0 12 33 1 w;-12 0 1 -11 33 8 w;11 0 1 12 33 8 w;-12 2 1 12 3 8 w;-12 12 1 12 13 8 w;-12 22 1 12 23 8 w;-12 32 1 12 33 8 w;-10 3 1 10 9 6 X;-10 13 1 10 19 6 X;-10 23 1 10 29 6 X",
   "kasse|42 27 22|-20 0 18 20 15 25 w;-21 15 17 21 16 26 W;-18 2 25 -8 13 26 W;-6 2 25 6 13 26 W;8 2 25 18 13 26 W;8 16 19 15 19 24 k;9 19 19 14 22 22 u;-14 16 19 -8 18 23 h;-5 16 20 1 19 24 c","spiegel|18 5 35|-9 0 1 9 2 5 w;-9 2 1 -8 33 3 w;8 2 1 9 33 3 w;-9 33 1 9 35 3 u;-8 2 1 8 33 2 g","kabine|20 19 34|-9 0 0 -8 34 18 w;8 0 0 9 34 18 w;-9 32 0 9 34 18 w;-8 2 16 2 32 17 c;-6 6 0 6 7 6 w;4 8 0 7 28 1 g","sofa|36 15 18|-18 0 1 18 6 14 c;-18 6 1 18 16 4 c;-18 6 1 -15 11 14 c;15 6 1 18 11 14 c;-15 6 4 -1 8 14 d;1 6 4 15 8 14 d;-17 16 1 17 18 4 w","sessel|16 15 20|-7 0 1 7 6 13 c;-7 6 1 7 18 4 c;-7 6 1 -5 12 13 c;5 6 1 7 12 13 c;-5 6 4 5 8 13 d","kamin|38 10 44|-17 0 0 -10 20 8 h;10 0 0 17 20 8 h;-17 20 0 17 25 9 h;-19 25 0 19 27 10 h;-10 0 0 10 1 9 2;-10 1 0 10 20 1 k;-7 1 2 7 3 7 w;-5 3 3 0 8 6 r;0 3 3 5 6 6 y;-13 28 0 13 44 1 u;-12 29 1 12 43 2 g;-1 27 2 1 32 6 u",
   "bild|20 3 38|-10 18 0 10 37 1 u;-9 19 0 9 36 2 k;-6 19 1 6 26 3 c;-3 26 1 3 32 3 j;-4 31 1 4 34 3 w","karte|34 3 38|-17 17 0 17 38 1 w;-16 18 0 16 37 2 a;-13 24 1 -5 34 3 n;-7 20 1 -3 25 3 j;-1 26 1 5 35 3 j;5 23 1 13 31 3 n;8 20 1 12 23 3 o","wc|8 12 15|-3 0 3 3 6 11 h;-4 6 0 4 15 3 h;-4 6 3 4 7 12 h","becken|12 9 30|-6 10 0 6 13 8 h;-5 12 2 5 13 7 a;-1 0 1 1 10 3 h;-6 18 0 6 30 1 g;-1 13 1 1 16 2 s","spuele|20 11 19|-10 0 0 10 12 10 w;-10 12 0 10 14 11 t;-6 11 2 6 14 9 0;-6 11 2 6 12 9 s;-1 14 1 1 19 2 s;-1 18 1 1 19 5 s","herd|18 12 16|-9 0 0 9 14 10 k;-9 14 0 9 15 11 s;-6 4 10 6 11 11 s;-6 15 2 -1 18 7 r;2 15 3 7 17 8 s","buffet|28 10 37|-14 0 0 14 14 9 w;-13 1 9 -1 13 10 W;1 1 9 13 13 10 W;-14 14 0 14 15 10 W;-14 15 0 14 36 1 w;-14 15 1 -13 36 6 w;13 15 1 14 36 6 w;-14 24 1 14 25 6 w;-14 35 0 14 37 7 W;-11 17 1 -6 22 2 h;-3 17 1 2 22 2 h;5 17 1 10 22 2 h;-11 25 2 -8 29 5 o;-5 25 2 -1 28 5 h;3 25 2 7 30 5 a",
   "himmel|32 36 37|-15 0 0 15 20 2 w;-15 0 0 -13 36 2 w;13 0 0 15 36 2 w;-15 0 32 -13 36 34 w;13 0 32 15 36 34 w;-15 35 0 15 37 34 w;-13 2 1 13 6 32 w;-12 6 2 12 9 32 h;-13 6 12 13 10 33 c;-11 9 2 -1 12 8 h;1 9 2 11 12 8 h;-15 8 2 -14 32 8 c;14 8 2 15 32 8 c","cot|18 33 14|-9 0 0 9 14 1 w;-8 0 1 8 4 32 w;-7 4 1 7 7 32 h;-8 4 11 8 8 33 c;-5 7 2 5 9 7 h","schrank|28 11 36|-13 0 0 13 34 9 w;-14 33 0 14 36 10 W;-12 2 9 -1 32 10 W;1 2 9 12 32 10 W;-3 14 10 -2 19 11 u;2 14 10 3 19 11 u","klavier|32 26 30|-15 0 1 15 12 9 w;-15 12 0 15 20 8 w;-14 12 8 14 13 12 h;-13 13 8 13 14 10 k;-7 15 8 7 20 9 h;-5 0 15 5 7 21 w;-5 7 15 5 8 21 c;-8 20 1 -5 26 4 u;5 20 1 8 26 4 u","faecher2|30 6 34|-15 0 0 15 12 5 w;-15 12 0 15 34 5 u;-14 13 5 -9 18 6 W;-8 13 5 -3 18 6 W;-2 13 5 3 18 6 W;4 13 5 9 18 6 W;10 13 5 14 18 6 W;-14 20 5 -9 25 6 W;-8 20 5 -3 25 6 W;-2 20 5 3 25 6 W;4 20 5 9 25 6 W;10 20 5 14 25 6 W;-14 27 5 -9 32 6 W;-8 27 5 -3 32 6 W;-2 27 5 3 32 6 W;4 27 5 9 32 6 W;10 27 5 14 32 6 W",
   "paket|30 16 22|-14 0 1 -3 9 12 j;-2 0 2 8 12 13 o;-12 9 2 -4 16 10 w;9 0 2 14 7 11 j;-1 12 3 6 19 10 j;-9 0 1 -8 9 13 r;2 0 1 3 12 14 r","schreib|30 14 24|-15 13 0 15 15 12 W;-14 0 1 -12 13 11 w;12 0 1 14 13 11 w;-14 4 5 14 5 7 w;-9 15 3 -3 16 9 h;5 15 3 7 17 5 k;-1 15 4 1 21 6 u;-4 20 2 4 24 8 n","katalog|26 12 22|-13 0 0 13 4 10 w;-13 4 0 13 21 11 w;-13 21 0 13 22 12 W;-12 5 11 -7 9 12 W;-6 5 11 -1 9 12 W;0 5 11 5 9 12 W;6 5 11 12 9 12 W;-12 10 11 -7 14 12 W;-6 10 11 -1 14 12 W;0 10 11 5 14 12 W;6 10 11 12 14 12 W;-12 15 11 -7 19 12 W;-6 15 11 -1 19 12 W;0 15 11 5 19 12 W;6 15 11 12 19 12 W","globus|14 12 20|-4 0 2 4 1 10 w;-1 1 5 1 8 7 w;-4 8 3 4 16 9 a;-5 9 3 5 15 9 a;-3 11 2 1 15 3 n;0 9 9 3 13 10 n;-6 11 5 6 12 7 u;-1 16 5 1 18 7 u","fahne|10 9 36|-3 0 2 3 2 8 k;0 2 4 1 34 5 u;-4 14 4 0 33 5 c;-1 34 4 2 36 6 u","bar|44 32 34|-22 0 18 22 16 24 w;-23 16 17 23 18 26 W;-16 0 28 -12 10 32 c;-4 0 28 0 10 32 c;8 0 28 12 10 32 c;-22 12 0 22 13 7 w;-22 22 0 22 23 7 w;-22 32 0 22 33 7 w;-22 0 0 -21 34 7 w;21 0 0 22 34 7 w;-20 13 2 20 19 6 X;-20 23 2 20 30 6 X","auto|14 12 28|-6 0 0 6 28 9 c;-5 12 9 5 22 10 y;-4 14 10 -1 19 11 h;1 14 10 4 19 11 r;6 14 3 8 22 5 u;-6 6 9 6 9 12 u"};
  void Belag(int x0,int z0,int x1,int z1,int y,byte a0,byte b0,int art){int p=V(16,8,1,1);for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){if(drin!=null&&!drin(x,z))continue;byte was=g.Get(x,y-1,z);if(was!=Fl&&was!=Like(Fl))continue;int u=x-x0,v=z-z0,e=Min(Min(u,x1-1-x),Min(v,z1-1-z));bool on=art==0?(u/p+v/p)%2==0:art==1?(u%p+v%p<p/4||u%p+p-v%p<p/4||p-u%p+v%p<p/4||2*p-u%p-v%p<p/4):e>=p/2&&e<p/2+V(3,2,1,1)||(u+v)%(2*p)<2&&e>p;g.Set(x,y-1,z,on?b0:a0);}}
  int[]Paar(int x0,int z0,int x1,int z1,int y){var n=new int[4];foreach(var q in ways){int x=q.x-shift;if(Abs(q.y-y)>2||x<x0-B(0.9)||x>x1+B(0.9)||q.z<z0-B(0.9)||q.z>z1+B(0.9))continue;if(q.z<z0+2)n[0]++;else if(q.z>z1-2)n[2]++;else if(x<x0+2)n[1]++;else if(x>x1-2)n[3]++;}int a=n[0]+n[2]>n[1]+n[3]||n[0]+n[2]==n[1]+n[3]&&x1-x0<z1-z0?1:0;return new[]{a,a+2,n[a+1]<=n[(a+3)%4]?a+1:(a+3)%4};}
  int Fern(int x0,int z0,int x1,int z1,int y,bool kurz=false){int side=2;double far=-1;for(int s=0;s<4;s++){var w0=Face(g,x0,z0,x1,z1,s);int n0=s%2==0?x1-x0:z1-z0;if(kurz&&n0>(s%2==0?z1-z0:x1-x0)*1.15)continue;w0.Where(n0/2,0,out int px,out int pz);double near=1e9;foreach(var q in ways)if(Abs(q.y-y)<3&&q.x-shift>x0-B(1)&&q.x-shift<x1+B(1)&&q.z>z0-B(1)&&q.z<z1+B(1))near=Min(near,Sq(q.x-px)+Sq(q.z-pz));near*=n0<=(s%2==0?z1-z0:x1-x0)?1:0.4;if(near>far){far=near;side=s;}}return side;}
  void Krone1(int cx,int cz,int y,int yl,double r){int d=V(10,5,2,1),t=V(2,1,1,1),f=(int)r+1;if(yl-y<B(3.2)||g.Get(cx,yl,cz)==0||g.Get(cx,yl-d-V(4,2,1,1),cz)!=0)return;foreach(var q in fluege)if(Abs(q.y-y)<B(1.5)&&cx+shift>q.x0-f&&cx+shift<q.x1+f&&cz>q.z0-f&&cz<q.z1+f)return;byte au=Ma("Gold");g.Box(cx,yl-d,cz,cx+1,yl,cz+1,au);int yy=yl-d-t;for(int x=-f;x<=f;x++)for(int z=-f;z<=f;z++){double q=Sqrt(x*x+z*z);if(q<=r&&q>r-V(2,1,1,1)||(x==0||z==0||Abs(x)==Abs(z))&&q<=r)g.Box(cx+x,yy,cz+z,cx+x+1,yy+t,cz+z+1,au);}int k=r>V(16,8,9,9)?12:8;for(int i=0;i<k;i++){int x=cx+(int)Round(Sin(i*2*PI/k)*(r-1)),z=cz+(int)Round(Cos(i*2*PI/k)*(r-1));g.Box(x,yy+t,z,x+1,yy+t+V(4,2,1,1),z+1,Ma("Plaster"));g.Set(x,yy+t+V(4,2,1,1),z,Lt);}g.Box(cx-1,yy-V(3,1,0,0),cz-1,cx+2,yy,cz+2,Lt);}
  void Schalter(Pen w,int a0,int a1,int z,int y,bool gitter1){int d=V(9,5,1,1),hh=V(17,9,1,1),t=V(2,1,1,1),one=B(1.6),k=Max(1,(int)Round((a1-a0)/(double)one));for(int x=a0;x<a1;x++)for(int q=0;q<d;q++)if(w.Get(x,y,z+q)==0){bool rim0=(x-a0)%one<t;w.Box(x,y,z+q,x+1,y+hh-t,z+q+1,q==0&&!rim0?W:W2);w.Box(x,y+hh-t,z+q,x+1,y+hh,z+q+1,Ma("WhiteMarble"));}if(gitter1)for(int x=a0;x<a1;x++){int i=(x-a0)*k/(a1-a0),u=x-a0-i*(a1-a0)/k,l=(a1-a0)/k;bool post=u<t||x==a1-1;for(int v=0;v<V(15,8,1,1);v++){bool fen=v<V(8,4,0,0)&&u>l/3&&u<l*2/3;if(w.Get(x,y+hh+v,z+d/2)==0&&(post||v>V(12,6,0,0)||!fen&&x%V(3,2,1,1)==0))w.Set(x,y+hh+v,z+d/2,post||v>V(12,6,0,0)?Ma("Bronze"):Ma("Bronze"));}}}
  void Gericht(int x0,int z0,int x1,int z1,int y,int h)
  {
   int s=Fern(x0,z0,x1,z1,y,true);var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0,len=s%2==0?z1-z0:x1-x0,c=n/2,st=V(6,3,1,1),hw=Min(B(2),n/2-B(1.2));if(hw<B(1)||len<B(5)){foreach(int e in new[]{0,1})Stell(w,n/2,y,"pult",h,true,1);return;}
   for(int i=0;i<2;i++)for(int x=c-hw-B(0.7)+i*V(6,3,1,1);x<c+hw+B(0.7)-i*V(6,3,1,1);x++)for(int z=0;z<B(2.2)-i*V(6,3,1,1);z++)if(w.Get(x,y+i*st,z)==0&&w.Get(x,y-1,z)!=0)w.Box(x,y+i*st,z,x+1,y+(i+1)*st,z+1,W);int yb=y+2*st,zb=B(1.35);w.Box(c-hw,yb,zb,c+hw,yb+V(15,8,1,1),zb+V(3,2,1,1),W2);w.Box(c-hw-1,yb+V(15,8,1,1),zb-V(7,4,0,0),c+hw+1,yb+V(17,9,1,1),zb+V(5,3,1,1),W);foreach(int e in new[]{c-hw,c+hw-V(3,2,1,1)})w.Box(e,yb,zb-B(0.8),e+V(3,2,1,1),yb+V(15,8,1,1),zb,W2);if(Q==0)for(int x=c-hw+3;x<c+hw-8;x+=11)w.Box(x,yb+3,zb+3,x+8,yb+12,zb+4,W);
   foreach(int i in n>B(7)?new[]{-1,0,1}:new[]{0}){int x=c+i*B(1.2),bk=i==0?V(30,15,1,1):V(22,11,1,1);w.Box(x-V(5,3,1,1),yb,B(0.3),x+V(5,3,1,1),yb+V(7,4,1,1),B(0.85),C);w.Box(x-V(5,3,1,1),yb,B(0.2),x+V(5,3,1,1),yb+bk,B(0.3)+1,i==0?C:W2);}if(h>B(3.4)&&Q<2&&w.Get(c,yb+B(2.4),-1)!=0&&w.Get(c-V(9,5,0,0),yb+B(2.4),-1)!=0&&w.Get(c+V(9,5,0,0),yb+B(2.4),-1)!=0){int r=V(11,6,0,0);for(int x=-r;x<r;x++)for(int v=-r;v<r;v++)if(Sq(x+0.5)+Sq(v+0.5)<r*r)w.Set(c+x,yb+B(2.4)+v,0,Sq(x+0.5)+Sq(v+0.5)>Sq(r-2.2)||Abs(x)<1||Abs(v-3)<1&&Abs(x)<7||Abs(Abs(x)-6)<2&&v<-1&&v>-4?Ma("Gold"):W2);}
   foreach(int f in new[]{-1,1}){int fx=f<0?c-hw-B(0.8):c+hw+B(0.8);Stell(w,Clamp(fx,B(0.6),n-B(0.6)),y,"fahne",h,true,1);}int z1b=B(3.3);foreach(int f in new[]{-1,1}){var q=w.At(c+f*Min(B(1.7),n/4),0,z1b+B(1.4),0);if(Frei(q,-B(0.95),B(0.95),0,B(1.35),y,B(1.2)))Stell(q,0,y,"pult",h,false,2+f);}int bar=z1b+B(3.4);if(n>B(8))for(int r0=0;r0<2;r0++)for(int i=0;i<6;i++){int zz=B(2.4)+i*B(0.75),x=B(0.4)+r0*B(0.95);if(zz+B(0.6)>bar-B(0.3))break;var q=w.At(x,0,zz+B(0.3),1);if(Frei(q,-B(0.3),B(0.3),0,B(0.7),y,B(1.1))){q.Box(-V(5,3,1,1),y,2,V(5,3,1,1),y+V(7,4,1,1),V(10,5,1,1),C);q.Box(-V(5,3,1,1),y,1,V(5,3,1,1),y+V(16,8,1,1),V(3,2,1,1),W2);}}
   if(bar<len-B(1.6))for(int x=0;x<n;x++){if(Abs(x-c)<B(0.6)||w.Get(x,y,bar)!=0||w.Get(x,y-1,bar)==0)continue;bool nah=false;w.Where(x,bar,out int wx,out int wz);foreach(var q in ways)nah|=Abs(q.y-y)<3&&Abs(q.x-wx)<B(0.8)&&Abs(q.z-wz)<B(0.8);if(nah)continue;w.Box(x,y+V(13,7,1,1),bar,x+1,y+V(15,8,2,2),bar+V(2,1,1,1),W2);if(x%V(4,3,1,1)<V(2,1,1,1))w.Box(x,y,bar,x+1,y+V(13,7,1,1),bar+V(2,1,1,1),W2);}int rows=Max(0,(len-bar-B(1.4))/B(1.35));for(int i=0;i<rows;i++)foreach(int e in n>B(6)?new[]{-1,1}:new[]{0}){var q=w.At(c+e*Min(n/4+B(0.2),B(2)),0,bar+B(1.6)+i*B(1.35),2);if(Frei(q,-B(1.13),B(1.13),0,B(0.7),y,B(1.2)))Stell(q,0,y,"bank",h,false,i);}
  }
  void Moebel(int x0,int z0,int x1,int z1,int y,int h,char use,int no)
  {
   if(Min(x1-x0,z1-z0)<B("KWTAQ".IndexOf(use)>=0?0.9:1.4))return;count=0;int w0=(int)(Hash01(no,3,seed)*4);Pen Wd(int i)=>Face(g,x0,z0,x1,z1,(i+w0)%4);int Ln(int i)=>(i+w0)%2==0?x1-x0:z1-z0;int cx=(x0+x1)/2,cz=(z0+z1)/2;bool wideX=x1-x0>=z1-z0;double area=(x1-x0)*(double)(z1-z0)/U/U;byte ma=Ma("WhiteMarble"),mb=Ma("Andesite");
   bool Any(string id,int from=0){if(count>=hoechst)return false;for(int i=from;i<from+4;i++){int n=Ln(i);for(int k=0;k<7;k++){int c=n/2+(k%2==0?1:-1)*(k+1)/2*n/8;if(Stell(Wd(i),c,y,id,h,true,no)){last=i%4;lastC=c;count++;return true;}}}return false;}bool Corner(string id){for(int i=0;i<4;i++){int n=Ln(i);foreach(int c in new[]{B(0.6),n-B(0.6)})if(Stell(Wd(i),c,y,id,h,true,no))return true;}return false;}
   void Alle(string[]ids,double step){for(int i=0;i<4;i++)for(int c=B(1.1);c<Ln(i)-B(0.9);c+=B(step))Stell(Wd(i),c,y,ids[(int)(Hash01(c,i+no,seed)*ids.Length)],h,true,no+c);}
   void Inseln(string[]ids,double dx,double dz){if(frei)return;for(int xx=x0+B(2.6);xx<x1-B(2);xx+=B(dx))for(int zz=z0+B(2.8);zz<z1-B(2.2);zz+=B(dz)){string id=ids[(int)(Hash01(xx,zz+no,seed)*ids.Length)];foreach(int s in id=="puppe"?new[]{0}:new[]{0,2}){var w=g.At(xx,0,zz,s);if(Frei(w,-B(0.95),B(0.95),0,B(0.85),y,B(1.6)))Stell(w,0,y,id,h,false,xx+zz+s);}}}
   void Teppich(double l,double d){int a0=Min(B(l/2),(wideX?x1-x0:z1-z0)/2-V(6,3,1,1)),b0=Min(B(d/2),(wideX?z1-z0:x1-x0)/2-V(6,3,1,1));if(a0<3||b0<3)return;for(int u=-a0;u<a0;u++)for(int v=-b0;v<b0;v++){int x=wideX?cx+u:cx+v,z=wideX?cz+v:cz+u;if(g.Get(x,y-1,z)==0||g.Get(x,y,z)!=0)continue;int e=Min(Min(u+a0,a0-1-u),Min(v+b0,b0-1-v)),q=Abs(u)%V(12,6,4,4)+Abs(v)%V(12,6,4,4);g.Set(x,y-1,z,e==0||e==V(3,2,1,1)?C2:e<V(3,2,1,1)?C:q<V(3,2,1,1)?C2:C);}}
   if("TWK".IndexOf(use)>=0)Belag(x0,z0,x1,z1,y,ma,mb,0);else if("YHGUM".IndexOf(use)>=0)Belag(x0,z0,x1,z1,y,ma,mb,1);else if(use=='S'&&no%3==0)Belag(x0,z0,x1,z1,y,ma,Ma("Travertine"),0);
   switch(use)
   {
    case 'O':Teppich(2,1.4);Any("pult");Any("akten",1);Any("buch",2);Any("sessel",3);Any("bild",1);Corner("palme");break;
    case 'D':{double len=(wideX?x1-x0:z1-z0)/(double)U;Teppich(len-2,2.4);if(!frei)Runde(g,cx,cz,y,B(Min(6,Max(1.6,len-3))),wideX);Any("karte");Any("buch",1);Any("bild",2);Any("uhr",3);Corner("palme");break;}
    case 'R':Alle(new[]{"buch"},1.55);if(!frei){int k=Max(1,(int)((wideX?x1-x0:z1-z0)/(3.4*U)));for(int i=0;i<k;i++){int e=(2*i+1)*(wideX?x1-x0:z1-z0)/(2*k);Runde(g,wideX?x0+e:cx,wideX?cz:z0+e,y,B(Min(3.4,Max(1.6,(wideX?z1-z0:x1-x0)/(double)U-4))),!wideX);}}Any("katalog");Any("globus",1);Any("kasse",2);break;
    case 'Y':Any("bank");Any("buste",1);Any("bank",2);Any("uhr",3);Any("palme",1);Any("karte",2);Any("buste",3);Corner("palme");Corner("fahne");break;
    case 'H':for(int i=0;i<4;i++)for(int c=B(1.2);c<Ln(i)-B(1);c+=B(2.6))Stell(Wd(i),c,y,i%2==0?"buste":"bild",h,true,c);Any("bank");Any("bank",2);Corner("palme");break;
    case 'X':Alle(new[]{"akten","akten","buch"},1.75);Inseln(new[]{"akten"},1.75,3);break;
    case 'T':case 'W':foreach(string id in new[]{"wc","becken","wc","becken","wc"})Any(id,count);break;
    case 'K':Any("spuele");Any("herd",0);Any("buffet",1);if(!frei)Runde(g,cx,cz,y,B(1.6),wideX);Any("paket",3);break;
    case 'L':Teppich(3,2);Any("kamin");if(!frei)Runde(g,cx,cz,y,B(1.2),wideX);Any("sofa",2);Any("sessel",1);Any("sessel",3);Any("bild",1);Any("buch",3);Corner("palme");break;
    case 'B':Teppich(2,1.6);if(frei||!Any("himmel"))Any("cot");Any("schrank",1);Any("spiegel",2);Any("sessel",3);Any("pult",1);Corner("palme");break;
    case 'M':Any("klavier");for(int i=0;i<4;i++)for(int c=B(1.3);c<Ln(i)-B(1.2);c+=B(2.4))Stell(Wd(i),c,y,(c+i)%3==0?"spiegel":"bild",h,true,c);Any("sofa",1);Any("sofa",2);Corner("palme");break;
    case 'S':Any("kasse",2);Inseln(new[]{"vitrine","kleider","puppe","vitrine"},2.9,3);Alle(new[]{"regal","kleider","regal","puppe","spiegel","vitrine"},2.05);Any("kabine",1);break;
    case 'C':Gericht(x0,z0,x1,z1,y,h);Any("uhr",1);break;
    case 'G':case 'U':{int s=Fern(x0,z0,x1,z1,y);var pr=Paar(x0,z0,x1,z1,y);if(area>60&&(s-pr[0])%2==0)s=pr[2];foreach(int e in area>60?new[]{pr[0],pr[1]}:new[]{s}){var w=Face(g,x0,z0,x1,z1,e);int n=e%2==0?x1-x0:z1-z0,st=V(4,2,1,1),sum0=0,zz=0,lo=B(1.2),hi=n-B(1.2);foreach(var q in ways){if(Abs(q.y-y)>2)continue;w.Where(0,B(2.7),out int ex,out int ez);int u=e%2==0?Abs(q.x-ex):Abs(q.z-ez),v=e%2==0?Abs(q.z-ez):Abs(q.x-ex);if(v>B(7)||area<80)continue;if(u<B(1.3))lo=B(2.6);if(Abs(u-n)<B(1.3))hi=n-B(2.6);}List<(int a,int b)>best=null;foreach(double v in new[]{2.2,2.7,3.2}){int z=B(v),sum=0,a0=-1;var l=new List<(int a,int b)>();for(int x=lo;x<=hi;x+=st){bool ok=x+st<=hi&&w.Get(x,y,z)==0&&w.Get(x,y-1,z)!=0&&Frei(w,x,x+st,z-2,z+V(10,5,1,1),y,B(1.6));if(ok&&a0<0)a0=x;if(!ok&&a0>=0){if(x-a0>=B(2)){l.Add((a0,x));sum+=x-a0;}a0=-1;}}if(sum>sum0){sum0=sum;best=l;zz=z;}}if(best!=null)foreach(var(a0,a1)in best){Schalter(w,a0,a1,zz,y,true);for(int x=a0+B(1);x<a1-B(0.8);x+=B(2.4))Stell(w,x,y,"akten",h,true,x);}else for(int x=B(1.4);x<n-B(1);x+=B(2.4))Stell(w,x,y,use=='U'?"faecher2":"akten",h,true,x);}{var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0;if(use=='G')Stell(w,n/2,y,"tresor",h,true,1);else for(int x=B(1.2);x<n-B(1);x+=B(2))Stell(w,x,y,"faecher2",h,true,x);}if(!frei)for(int k=-1;k<2;k++){var q=g.At(wideX?cx+k*B(3):cx,0,wideX?cz:cz+k*B(3),wideX?0:1);if(Frei(q,-B(1),B(1),-B(0.9),B(0.9),y,B(1.5)))foreach(int e in new[]{0,2})Stell(q.At(0,0,0,e),0,y,"schreib",h,false,k);}Any("bank");Corner("palme");break;}
    case 'E':Alle(new[]{"faecher"},1.85);Any("tresor");if(!frei)Runde(g,cx,cz,y,B(1.4),wideX);break;
    case 'Z':{int s=Fern(x0,z0,x1,z1,y);var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0,len=s%2==0?z1-z0:x1-x0,d=Min(B(2.4),len-B(1.5)),k=Max(1,(int)(n/(2.1*U)));if(d<B(1.6))break;for(int x=0;x<n;x++){int i=Min(k-1,x*k/n),u=x-Edge(n,k,i),l=Edge(n,k,i+1)-Edge(n,k,i);bool tuer=u>l/2-B(0.45)&&u<l/2+B(0.45);for(int v=0;v<h;v++){if(w.Get(x,y+v,d)!=0||tuer&&v<B(2.05))continue;if(x%V(4,3,1,1)==0||v%B(1)<V(2,1,1,1))w.Set(x,y+v,d,M);}if(u==0&&x>0)w.Box(x,y,0,x+V(3,2,1,1),y+h,d,L);}for(int i=0;i<k;i++){int c=(Edge(n,k,i)+Edge(n,k,i+1))/2;var q=w.At(Edge(n,k,i)+V(3,2,1,1),0,0,0);int l=Edge(n,k,i+1)-Edge(n,k,i)-V(3,2,1,1);if(Frei(w,c-l/2+2,c+l/2-2,0,B(0.75),y,B(1.2))){w.Box(c-l/2+1,y+V(6,3,1,1),0,c+l/2-1,y+V(8,4,1,1),B(0.72),W);w.Box(c-l/2+1,y+V(8,4,1,1),0,c+l/2-1,y+V(10,5,1,1),B(0.68),C);}}Any("pult",1);break;}
    case 'I':Belag(x0,z0,x1,z1,y,Ma("TileRed"),C2,1);if(!frei)for(int xx=x0+B(2.8);xx<x1-B(2.4);xx+=B(4.2))for(int zz=z0+B(2.6);zz<z1-B(2.2);zz+=B(3.4)){if(!Frei(g,xx-B(1.9),xx+B(1.9),zz-B(1.2),zz+B(1.2),y,B(1.3)))continue;int hx=B(1.4),hz=B(0.55),t=V(12,6,1,1);g.Box(xx-hx,y+t-V(3,2,1,1),zz-hz,xx+hx,y+t,zz+hz,W2);g.Box(xx-hx+1,y+t,zz-hz+1,xx+hx-1,y+t+1,zz+hz-1,Ma("PaintGreen"));foreach(int e in new[]{-hx+2,hx-4})g.Box(xx+e,y,zz-2,xx+e+V(3,2,1,1),y+t-2,zz+2,W2);Drum(g,xx-hx+B(0.55),zz,y+t,y+t+V(4,2,1,1),Vd(6.5,3.2,1,1),0,0,W);if(Q==0)for(int i=0;i<12;i++)g.Set(xx-2+i*2,y+t,zz-4+i*5%9,i%2==0?Ma("PaintRed"):Ma("PaintBlack"));for(int i=0;i<3;i++)foreach(int f in new[]{-1,1})g.Box(xx-B(0.5)+i*B(0.75),y,zz+f*(hz+V(6,3,1,1))-V(2,1,0,0),xx-B(0.5)+i*B(0.75)+V(5,3,1,1),y+V(9,5,1,1),zz+f*(hz+V(6,3,1,1))+V(3,2,1,1),C);}for(int i=0;i<4;i++)for(int c=B(0.8);c<Ln(i)-B(0.6);c+=B(1))Stell(Wd(i),c,y,"auto",h,true,c);Any("bar",1);break;
    case 'N':Any("bar");if(!frei)for(int xx=x0+B(1.6);xx<x1-B(1.2);xx+=B(2.8))for(int zz=z0+B(1.6);zz<z1-B(1.2);zz+=B(2.8))Runde(g,xx,zz,y,B(1.1),(xx+zz)/B(2.8)%2==0);Corner("palme");Any("buffet",1);break;
    case 'Q':Alle(new[]{"paket","regal","akten","paket"},2);Inseln(new[]{"regal","paket"},2.4,3.2);break;
    case 'A':foreach(string id in new[]{"paket","akten","schrank","paket","bild","uhr"})Any(id,count);break;
   }
   foreach(string id in new[]{"bank","palme","buch"})if(count<3&&"WTACGUESZRXQNI".IndexOf(use)<0)Any(id,count);if(Q>0)return;int yl=y+h;if("HDCMRYGUISLN".IndexOf(use)>=0&&area>18&&h>B(3.1)){int kx0=Max(1,(int)((x1-x0)/(6.5*U))),kz0=Max(1,(int)((z1-z0)/(6.5*U)));for(int i=0;i<kx0;i++)for(int j=0;j<kz0;j++)Krone1(x0+(2*i+1)*(x1-x0)/(2*kx0),z0+(2*j+1)*(z1-z0)/(2*kz0),y,yl,area>50?17:12);return;}
   if(h>B(2.6)&&use!='A'&&Lampe1(ref cx,ref cz,x0,z0,x1,z1,y)){for(int d=0,c0=cx,c1=cz;d<B(1.4)&&g.Get(cx,yl,cz)==0;d+=2)foreach(int e in new[]{-d,d}){if(g.Get(c0+e,yl,c1)!=0)cx=c0+e;else if(g.Get(c0,yl,c1+e)!=0)cz=c1+e;}if(g.Get(cx,yl,cz)!=0&&g.Get(cx,yl-B(0.6),cz)==0){g.Box(cx,yl-5,cz,cx+1,yl,cz+1,Ma("Gold"));Drum(g,cx+0.5,cz+0.5,yl-9,yl-5,3.6,0,0,Lt);}}
  }
 }
}
