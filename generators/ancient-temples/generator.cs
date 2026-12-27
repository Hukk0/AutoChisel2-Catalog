using System;
using System.Collections.Generic;
using static System.Math;
using AutomaticChiselling;

public class AncientTemplesGenerator:IShapeGenerator
{
 public string Name=>"AncientTemples";
 public string DisplayName=>Lang.L("Ancient temples","Античные храмы");
 public string Description=>Lang.L("Temples of the Greeks and their heirs after real plans, 28 kinds: Doric ones from Athens, Aegina, Paestum and Olympia, a giant one with half columns and stone giants, an unfinished one, a ruin; Ionic ones from Athens, Priene, Ephesus and Didyma, the maidens' porch; round ones with a cone of tiles; a treasury, a gateway, a great altar, temples on a podium, an Etruscan one, one on a stepped pyramid, a memorial. Number and order of the columns, frieze, gables, colours, the god inside and how much has fallen down can be chosen.","Храмы греков и их наследников по настоящим планам, 28 видов: дорические из Афин, Эгины, Пестума и Олимпии, исполинский с полуколоннами и атлантами, недостроенный, руины; ионические из Афин, Приены, Эфеса и Дидим, портик кариатид; круглые под черепичным конусом; сокровищница, парадные ворота, большой алтарь, храмы на подиуме, этрусский, храм на ступенчатой пирамиде, мемориал. Можно выбрать число и ордер колонн, фриз, фронтоны, раскраску, бога внутри и сколько уже обрушилось.");

 static readonly string[]Kinds={
  "Hephaestus|Temple of Hephaestus, Athens|Храм Гефеста, Афины","Parthenon|Parthenon, Athens|Парфенон, Афины","Aphaia|Painted temple of Aphaia, Aegina|Расписной храм Афайи, Эгина","Paestum|Archaic temple of Hera, Paestum|Архаический храм Геры, Пестум","Segesta|Unfinished temple, Segesta|Недостроенный храм, Сегеста","Olympia|Temple of Zeus, Olympia|Храм Зевса, Олимпия","Akragas|Giants' temple of Zeus, Akragas|Храм Зевса с атлантами, Акрагант","Bassae|Temple of Apollo, Bassae|Храм Аполлона, Бассы","Sounion|Ruins on the cape, Sounion|Руины на мысе, Сунион","Treasury|Treasury, Delphi|Сокровищница, Дельфы",
  "Nike|Temple of Nike, Athens|Храм Ники, Афины","Erechtheion|Erechtheion with the maidens' porch|Эрехтейон с портиком кариатид","Priene|Temple of Athena, Priene|Храм Афины, Приена","Ephesus|Temple of Artemis, Ephesus|Храм Артемиды, Эфес","Didyma|Oracle of Apollo, Didyma|Оракул Аполлона, Дидимы","Olympieion|Corinthian temple of Zeus, Athens|Коринфский храм Зевса, Афины",
  "Delphi|Round temple, Delphi|Толос в Дельфах","Epidaurus|Round temple, Epidaurus|Толос в Эпидавре","Philippeion|Round Ionic temple, Olympia|Филиппейон, Олимпия","Monopteros|Open round temple|Открытая ротонда (моноптер)",
  "Propylaea|Gateway of the Acropolis|Пропилеи Акрополя","Pergamon|Great altar, Pergamon|Большой алтарь, Пергам","Lysicrates|Monument of Lysicrates|Памятник Лисикрата","Garni|Basalt temple, Garni|Базальтовый храм, Гарни","Baalbek|Temple of Bacchus, Baalbek|Храм Вакха, Баальбек","Etruscan|Etruscan temple|Этрусский храм","Pyramid|Temple on a stepped pyramid|Храм на ступенчатой пирамиде","Memorial|Memorial with a seated statue|Мемориал с сидящей статуей"};
 static readonly string[]Scales={"Full|Full size (walk inside)|В полный рост (можно войти)","Half|Half size 1:2|Половина 1:2","Table|Table model 1:4|Макет на стол 1:4","Mini|Miniature 1:8|Миниатюра 1:8"};
 static readonly string[]Orders={"Auto|As the kind has it|Как у вида","Tuscan|Tuscan|Тосканский","Doric|Doric|Дорический","Ionic|Ionic|Ионический","Corinthian|Corinthian|Коринфский","Composite|Composite|Композитный"};
 static readonly string[]Shafts={"Auto|As the kind has it|Как у вида","Smooth|Smooth|Гладкие","Fluted|Fluted|С каннелюрами","Painted|Painted foot (Doric)|Низ окрашен (дорические)","Veined|Veined marble (Doric)|Мрамор с прожилками (дорические)"};
 static readonly string[]Feet={"Auto|As the kind has it|Как у вида","One|One step|Одна ступень","Three|Three steps|Три ступени","Seven|Seven steps|Семь ступеней","Podium|Podium with stairs|Подиум с лестницей","Pyramid|Stepped pyramid|Ступенчатая пирамида"};
 static readonly string[]Roofs={"Auto|As the kind has it|Как у вида","Gable|Two slopes|Двускатная","None|None, open to the sky|Нет, открыт небу","Hip|Four slopes|Четырёхскатная"};
 static readonly string[]Friezes={"Auto|As the kind has it|Как у вида","Plain|Plain|Гладкий","Words|Inscription (not Doric)|Надпись (не дорический)","Garlands|Garlands (not Doric)|Гирлянды (не дорический)","Figures|Figures|Фигуры","Scrolls|Scrolls (not Doric)|Завитки (не дорический)"};
 static readonly string[]Gables={"Auto|As the kind has it|Как у вида","Empty|Empty|Пустой","Shield|Shield with scrolls|Щит с завитками","Gods|Statues of gods|Статуи богов","Wreath|Wreath|Венок"};
 static readonly string[]Tops={"Auto|As the kind has it|Как у вида","None|Nothing|Ничего","Palmettes|Palmettes|Пальметты","Statues|Statues|Статуи","Tripods|Tripods|Треножники","Eagles|Eagles|Орлы"};
 static readonly string[]Paints={"Auto|As the kind has it|Как у вида","Bare|Bare stone|Голый камень","Painted|Red and blue, as in their time|Красный с синим, как в древности","Gilded|Gilded|Позолота"};
 static readonly string[]Gods={"Auto|As the kind has it|Как у вида","None|None|Нет","Zeus|Zeus on his throne|Зевс на троне","Athena|Athena|Афина","Apollo|Apollo with a lyre|Аполлон с лирой","Artemis|Artemis of Ephesus|Артемида Эфесская","Hera|Hera on her throne|Гера на троне"};
 static readonly string[]Grounds={"None|Nothing|Ничего","Altar|Altar|Алтарь","Statues|Altar, statues, tripods|Алтарь, статуи, треножники","Grove|The same and trees|То же и деревья"};
 static readonly string[]Doors0={"Open|Open|Открыты","Closed|Closed|Закрыты"};
 static readonly string[]Insides={"All|Statue, columns, offerings|Статуя, колонны, дары","Hall|Statue and columns|Статуя и колонны","Empty|Empty|Пусто"};
 const string Stones="Auto Limestone LimeBricks Chalk ChalkBricks WhiteMarble Travertine Sandstone SandBricks Granite GraniteBricks Andesite AndesiteBricks Suevite Phyllite Basalt BasaltBricks RedMarble GreenMarble Claystone Conglomerate CreamBrick RedBrick Plaster DaubLight DaubTan DaubYellow DaubPink PaintWhite";
 const string Covers="Auto BauxiteBricks TileRed TileOrange TileBrown TileCream TileGray TileBlack Chalk Limestone WhiteMarble Bronze OldCopper Lead Gold Slate";
 const string Woods="Auto Walnut Oak Ebony Acacia Redwood Larch Pine Cypress Bronze OldCopper";
 const string Metals="Auto Bronze OldCopper BlackBronze Iron Lead Gold";

 public ShapeParameter[]Parameters=>new[]{
  Menu("kind","Kind","Вид",Kinds),Menu("scale","Scale","Масштаб",Scales,2),Slider("size","Size, %","Размер, %",100,40,220),Slider("high","Height of the columns, %","Высота колонн, %",100,70,150),Slider("front","Columns on the front (0: as the kind)","Колонн по фасаду (0 — как у вида)",0,0,14),Slider("side","Columns on the long side (0: as the kind)","Колонн по длинной стороне (0 — как у вида)",0,0,26),
  Menu("order","Order of the columns","Ордер колонн",Orders),Menu("shaft","Shafts of the columns","Стволы колонн",Shafts),Menu("foot","Under the temple","Под храмом",Feet),Menu("roof","Roof","Крыша",Roofs),Slider("pitch","Steepness of the roof, %","Крутизна крыши, %",100,60,220),Menu("frieze","Frieze","Фриз",Friezes),new ShapeParameter{Id="text",Label=Lang.L("Words of the inscription","Слова надписи"),Type=ParameterType.TextInput,Default="",MaxLength=60},Menu("gable","In the gables","Во фронтонах",Gables),Menu("top","On the roof","На крыше",Tops),Menu("paint","Colours","Раскраска",Paints),Menu("god","Statue inside (full and half size)","Статуя внутри (в полный рост и половину)",Gods),
  Slider("ruin","Fallen down, %","Обрушилось, %",0,0,100),Menu("doors","Doors (full and half size)","Двери (в полный рост и половину)",Doors0),Menu("inside","Inside (full and half size)","Внутри (в полный рост и половину)",Insides),Menu("ground","In front of the temple","Перед храмом",Grounds),Slider("seed","Another random pick","Другой случайный вариант",1,1,99),
  Menu("wall","Walls","Стены",Some(Stones)),Menu("trim","Columns, beams, gables","Колонны, балки, фронтоны",Some(Stones)),Menu("base","Steps and podium","Ступени и подиум",Some(Stones)),Menu("cover","Roof tiles","Черепица",Some(Covers)),Menu("wood","Doors and ceilings","Двери и потолки",Some(Woods)),Menu("metal","Bronze things","Бронзовые вещи",Some(Metals)),Check("mirror","Mirrored","Зеркально",false)};

 public GeneratedShape Generate(Dictionary<string,object>p)
 {
  var a=new Args(p,Parameters);var pen=new Pen(a["scale"]);var h=new Haus(a,pen);h.Plan();h.Go(0);h.Crumbs(a["ruin"]>0||a["kind"]==8?pen.V(90000,12000,1600,300):pen.V(300,60,20,8));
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
 static void Under(Pen w,int n,int y,int over,Func<int,int>lift,int thick,int t,byte c){for(int x=0;x<n;x++){int e=Min(x,n-1-x)+over;w.Box(x,y,0,x+1,y+lift(e)-thick,t,c);}}
 static void Drum(Pen g,double cx,double cz,int y0,int y1,double r,double thick,int sides,byte c)
 {
  int k=(int)Ceiling(r*1.09)+1;for(int x=(int)Floor(cx)-k;x<=cx+k;x++)for(int z=(int)Floor(cz)-k;z<=cz+k;z++){double d=Off(x+0.5-cx,z+0.5-cz,sides);if(d<=r&&(thick<=0||d>r-thick))g.Box(x,y0,z,x+1,y1,z+1,c);}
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
  // colours 0 bare 1 painted 2 gilded, frieze 1 plain 4 garlands 5 figures 6 scrolls
  static readonly string[]Usual={"0 5","0 5","1 5","0 1","0 1","0 1","0 1","0 5","0 1","1 5","0 5","0 1","0 1","2 1","0 6","0 1","0 1","2 1","0 1","0 4","0 1","0 1","0 5","0 6","0 6","1 1","2 6","0 1"};
  static readonly string[]Blocks0={// walls | columns | steps | tiles | doors | metal | floor | second floor
   "Limestone|Chalk|Limestone|BauxiteBricks|Walnut|Bronze|Limestone|LimeBricks","Chalk|Chalk|Limestone|Chalk|Bronze|Bronze|Chalk|ChalkBricks","DaubLight|Plaster|Limestone|TileRed|Walnut|Bronze|DaubPink|DaubOrange","Travertine|Travertine|LimeBricks|BauxiteBricks|Oak|Bronze|Travertine|LimeBricks","Sandstone|Sandstone|SandBricks|TileRed|Oak|Bronze|Sandstone|SandBricks","Plaster|Limestone|LimeBricks|Chalk|Bronze|Bronze|Limestone|Shale","SandBricks|Sandstone|SandBricks|TileRed|Oak|Bronze|Sandstone|SandBricks","ChalkBricks|Limestone|LimeBricks|Limestone|Walnut|Bronze|LimeBricks|Shale","Chalk|Chalk|Limestone|TileRed|Oak|Bronze|Chalk|ChalkBricks","Chalk|Chalk|Limestone|Chalk|Walnut|Bronze|Limestone|LimeBricks",
   "Chalk|Chalk|Limestone|Limestone|Walnut|Bronze|Limestone|LimeBricks","Chalk|Chalk|Limestone|Limestone|Walnut|Bronze|Chalk|ChalkBricks","ChalkBricks|Chalk|ChalkBricks|TileRed|Walnut|Bronze|Chalk|Andesite","Chalk|Chalk|Limestone|Limestone|Cypress|Bronze|Chalk|GreenMarble","ChalkBricks|Chalk|ChalkBricks|TileRed|Bronze|Bronze|Chalk|ChalkBricks","Limestone|Limestone|LimeBricks|Limestone|Bronze|Bronze|Chalk|RedMarble",
   "Chalk|Chalk|Limestone|BauxiteBricks|Walnut|Bronze|Chalk|Shale","Limestone|Limestone|LimeBricks|TileRed|Walnut|Bronze|Chalk|Shale","Plaster|Limestone|Limestone|OldCopper|Walnut|Bronze|Limestone|RedMarble","Chalk|Chalk|Limestone|Limestone|Walnut|Bronze|Chalk|Andesite",
   "Chalk|Chalk|Limestone|Limestone|Walnut|Bronze|Chalk|Shale","ChalkBricks|Chalk|Limestone|Limestone|Walnut|Bronze|Chalk|Andesite","Chalk|Chalk|Limestone|Chalk|Walnut|Bronze|Limestone|LimeBricks","AndesiteBricks|Andesite|AndesiteBricks|Andesite|Walnut|Bronze|Andesite|BasaltBricks","SandBricks|Sandstone|SandBricks|TileRed|Bronze|Bronze|Sandstone|RedMarble","DaubYellow|DaubOrange|GraniteAged|BauxiteBricks|Oak|Bronze|Granite|GraniteBricks","SandBricks|Sandstone|SandBricks|TileRed|Bronze|Bronze|Chalk|RedMarble","Limestone|Chalk|Granite|Lead|Bronze|Bronze|Limestone|RedMarble"};
  static readonly string[]Reihen={"Chalk|Chalk|Limestone|BauxiteBricks","Limestone|Limestone|LimeBricks|TileRed","Travertine|Travertine|LimeBricks|TileRed","Sandstone|Sandstone|SandBricks|BauxiteBricks","Plaster|Chalk|Limestone|TileCream","RedMarble|Limestone|LimeBricks|TileRed","GreenMarble|Chalk|AndesiteBricks|OldCopper","Andesite|Andesite|AndesiteBricks|Lead","DaubYellow|DaubLight|SandBricks|BauxiteBricks","CreamBrick|Travertine|Granite|TileOrange","Granite|Limestone|GraniteBricks|TileBrown","WhiteMarble|WhiteMarble|Chalk|Bronze"};
  int ground,most,shift;string wort;bool stein;byte k0;
  void Setup()
  {
   var u=Array.ConvertAll(Usual[kind].Split(' '),int.Parse);var b=Blocks0[kind].Split('|');int Los(int n,int of)=>(int)(Hash01(n,kind*7+1,seed+90)*of);if(seed>1){var q=Reihen[Los(1,Reihen.Length)].Split('|');for(int i=0;i<4;i++)b[i]=q[i];u[0]=new[]{0,0,1,2,u[0]}[Los(2,5)];if(u[1]!=5)u[1]=new[]{1,4,5,6}[Los(3,4)];}string Id(string menu,int i)=>a.Text(menu)=="Auto"?b[i]:a.Text(menu);S=Ma(Id("wall",0));T=Ma(Id("trim",1));S2=Ma(Id("base",2));R=Ma(Id("cover",3));R2=Like(R);string d=Id("wood",4);W=Ma(d);W2=Ma(d=="Bronze"?"OldCopper":Kin(d,0));M=Ma(Id("metal",5));P=Ma(b[6]);P2=Ma(b[7]);Lt=Ma("YellowGlass");C=Ma("PaintRed");C2=Ma("PaintBlue");rot=Ma("BauxiteBricks");blau=Ma("PaintBlue");gld=Ma("Gold");G=F=M;S3=S2;L=S;Fl=P;k1=T;k2=T;k3=Like(T);k4=Like(T,1);schrift=M;Ma("Dirt");
   kx=a["size"]/100.0;ky=a["high"]/100.0;farbe=a["paint"]>0?a["paint"]-1:u[0];friesArt=a["frieze"]>0?new[]{0,1,2,4,5,6}[a["frieze"]]:u[1];giebelArt=a["gable"];dachArt=a["roof"];dachrand=a["top"];if(seed>1){if(giebelArt==0)giebelArt=1+Los(4,4);if(dachrand==0)dachrand=1+Los(5,5);}gott=a["god"];ordW=a["order"];schW=a["shaft"];doorsOpen=a["doors"]==0;inside=a["inside"]==0;if(a["inside"]==2)gott=1;ground=a["ground"];wort=a.Text("text")!=""?a.Text("text"):Lang.L("TO THE IMMORTAL GODS","БЕССМЕРТНЫМ БОГАМ");rui=a["ruin"]/100.0;if(kind==8&&rui==0)rui=0.5;if(rui>0.04)rui=0.04+rui*0.92;schrift=farbe>0?gld:Ma("Shale");
  }
  /// <summary>What stands on the plot.</summary>
  public void Plan()
  {
   Setup();switch(kind){case 0:Hephaistos();break;case 1:Parthenon();break;case 2:Aphaia();break;case 3:Paestum();break;case 4:Segesta();break;case 5:Olympia();break;case 6:Akragas();break;case 7:Bassae();break;case 8:Sunion();break;case 9:Schatzhaus();break;case 10:Nike();break;case 11:Erechtheion();break;case 12:Priene();break;case 13:Ephesos();break;case 14:Didyma();break;case 15:Olympieion();break;case 16:Tholos(0);break;case 17:Tholos(1);break;case 18:Tholos(2);break;case 19:Tholos(3);break;case 20:Propylaeen();break;case 21:Pergamon();break;case 22:Lysikrates();break;case 23:Garni();break;case 24:Baalbek();break;case 25:Etrusker();break;case 26:Pyramide();break;case 27:Mahnmal();break;}
  }
  public void Go(int at){g=home.At(at,0,0,0,kind==11);shift=at;most+=B(14);for(int p=0;p<10;p++)for(int i=0;i<todo.Count;i++)if(todo[i].phase==p){var q=todo[i].act;q();}}
  /// <summary>What has fallen: bays of the beam over broken columns, the upper courses of the walls.</summary>
  void Verfall(Tpl p,Zelle c,int over)
  {
   if(rui<=0)return;Do(8,()=>
   {
    int ha=Drei(p.e,p.o==2)[0],oo=over+3,ho=p.Y2+B(1)+V(8,4,2,1),di=p.r+p.d+V(4,3,1,1);bool Ganz(int i,int j)=>Rest(i,j)>=1;void Weg(double a0,double b0,double a1,double b1,int y)=>g.Box((int)Round(a0),y,(int)Round(b0),(int)Round(a1),ho,(int)Round(b1),0);
    foreach(int j in new[]{0,p.ns-1})for(int i=0;i+1<p.nf;i++){bool on=Ganz(i,j)&&Ganz(i+1,j)&&Hash01(i,j,seed+61)>rui*0.85;double z0=j==0?p.z0-oo:p.z1-di,z1=j==0?p.z0+di:p.z1+oo,x0=i==0?p.x0-oo:p.Ax(i),x1=i+2==p.nf?p.x1+oo:p.Ax(i+1);if(!on)Weg(x0,z0,x1,z1,p.Y1);else if(Hash01(i,j,seed+62)<rui*1.4)Weg(x0,z0,x1,z1,p.Y1+ha);}
    foreach(int i in new[]{0,p.nf-1})for(int j=0;j+1<p.ns;j++){bool on=Ganz(i,j)&&Ganz(i,j+1)&&Hash01(i+30,j,seed+61)>rui*0.85;double x0=i==0?p.x0-oo:p.x1-di,x1=i==0?p.x0+di:p.x1+oo,z0=p.Az(j),z1=p.Az(j+1);if(j==0)z0=p.z0+di;if(j+2==p.ns)z1=p.z1-di;if(!on)Weg(x0,z0,x1,z1,p.Y1);else if(Hash01(i+30,j,seed+62)<rui*1.4)Weg(x0,z0,x1,z1,p.Y1+ha);}
    if(c==null)return;int rh=V(9,5,2,1),ex=c.x0<=p.xs[0]+p.d?oo+2:3,dz=c.z0<=p.zs[0]+p.d?c.z0-oo-2:Max(c.z0-B(2.4),p.zs[0]+p.d+V(4,2,1,1)),de=c.z1>=p.zs[p.ns-1]?c.z1+oo+2:c.z1+3;for(int x=c.x0-ex;x<c.x1+ex;x++)for(int z=dz;z<de;z++){double v=1.14-rui*1.3+(Wave((x+900)/(2.8*U),(z+900)/(2.8*U),63)-0.5)*1.15;int y=c.y+(int)(Max(0.05,v)*(c.top-c.y)/rh)*rh;if(y<c.top+rh)g.Box(x,Max(c.y+1,y),z,x+1,p.Y2,z+1,0);}
   });
  }
  /// <summary>The usual temple with columns all round: steps, columns, beam, hall, ceilings, roof, god.</summary>
  void Ganz(Tpl p,Zelle c,int saal,double ein,int gott0,double pitch,int f0,int f1,int rand,double frac=0.78)
  {
   int over=Last(p);Halle(p,c,saal,ein);Decke1(p,c);Dach1(p,over,pitch,f0,f1,rand);Kultbild(c,gott0,frac,saal==3?B(1.3)+Even((int)(p.d*0.62))+V(2,1,0,0):0);Verfall(p,c,over);Hain(p.x0,p.x1,-p.y-B(0.4));
  }
  /// <summary>A band of figures round the top of the outer walls of a hall.</summary>
  void Umzug(Zelle c,int hoch)=>Do(5,()=>{if(Q>1||rui>0.12)return;for(int s=0;s<4;s++){var w=Face(g,c.x0,c.z0,c.x1,c.z1,s);int n=s%2==0?c.x1-c.x0:c.z1-c.z0,y=c.top-hoch,bw=hoch>=14?16:9;w.Box(0,y-V(2,1,0,0),-1,n,y,0,k2);for(int x=(n%bw)/2;x+bw<=n;x+=bw)if(w.Get(x+2,y,0)!=0&&w.Get(x+2,y,-1)==0)Relief(w,x,y,0,bw,hoch-1,(int)(Hash01(x,s,seed)*40)%3==0?0:1,k2);}});
  void Hephaistos(){var p=Anlage(13.7,31.8,5.7,1.02,2,6,13,2,2);Krepis(p,3);Kranz(p);var c=Naos(p,1,2,1.6,3.6,2.8,2,2);Ganz(p,c,3,0.5,3,0.25,2,1,1);}
  void Parthenon()
  {
   var p=Anlage(18.5,41.7,6.26,1.14,2.1,8,17,2,2);Krepis(p,3);Kranz(p);var c=Naos(p,1,2,2,0.9,0.9,-6,-6);bool zwei=c.h1-c.h0>X(13.5);int zp=zwei?c.h1-Max(X(7.6),B(3)):c.h1;if(zwei)Do(1,()=>g.Box(c.x0,c.y,zp-c.t,c.x1,c.top,zp,S));var west=new Zelle{x0=c.x0,x1=c.x1,z0=c.z0,z1=c.z1,t=c.t,y=c.y,top=c.top,h0=zp-c.t,h1=c.h1};if(zwei)Tor1(west,2,p.h);var ost=new Zelle{x0=c.x0,x1=c.x1,z0=c.z0,z1=c.z1,t=c.t,y=c.y,top=c.top,h0=c.h0,h1=zp};int over=Last(p);Umzug(c,Drei(p.e,true)[0]);
   Halle(p,ost,3,0.6);Do(6,()=>{if(Q>1||rui>0.1||!zwei)return;int d=Max(4,Even((int)(p.d*0.6)));foreach(int f in new[]{-1,1})foreach(int k in new[]{1,2})Kol(g,f*(c.x1-c.t)/3-d/2,c.y,zp+(c.h1-c.t-zp)*k/3-d/2,c.top-c.y,d,3,2);});Decke1(p,c);Dach1(p,over,0.24,2,2,2);Kultbild(ost,3,0.82,B(1.3)+Even((int)(p.d*0.62))+V(2,1,0,0));Verfall(p,c,over);Hain(p.x0,p.x1,-p.y-B(0.4));
  }
  void Aphaia(){archa=0.35;var p=Anlage(13.8,28.8,5.27,1,1.9,6,12,2,2);Krepis(p,3);Kranz(p);var c=Naos(p,1,2,2,3,2.4,2,2);Ganz(p,c,1,0.6,3,0.27,2,2,1);}
  void Paestum()
  {
   archa=1;var p=Anlage(17.6,39.1,4.65,1.1,1.9,9,18,2,2);Krepis(p,3);Kranz(p);var c=Naos(p,2,2,2,3,0,3,0,0,0.7,false);foreach(int f in new[]{-1,1})Tor1(c,0,p.h,0.72,f*(c.x1-c.t)/2,0.34);int zp=c.h1-Max(X(4.4),B(2.4));Do(1,()=>{g.Box(c.x0,c.y,zp-c.t,c.x1,c.top,zp,S);});Do(4,()=>{foreach(int f in new[]{-1,1})g.Box(f*(c.x1-c.t)/2-V(9,5,1,1),c.y,zp-c.t,f*(c.x1-c.t)/2+V(9,5,1,1),c.y+B(2.4),zp,0);});Ganz(p,new Zelle{x0=c.x0,x1=c.x1,z0=c.z0,z1=c.z1,t=c.t,y=c.y,top=c.top,h0=c.h0,h1=zp},2,0,1,0.26,0,0,1);Kultbild(new Zelle{x0=c.x0,x1=c.x1,t=c.t,y=c.y,top=c.top,h0=zp-c.t,h1=c.h1},6,0.72);
  }
  void Segesta()
  {
   var p=Anlage(14.3,36,5.8,1.24,2.2,6,14,2,1);Krepis(p,4);Kranz(p);int over=Last(p);if(dachArt==0)dachArt=2;double pitch=0.25*a["pitch"]/100;int x0=p.x0+p.r,z0=p.z0+p.r,x1=p.x1-p.r,z1=p.z1-p.r;if(dachArt==2){foreach(int s in new[]{0,2})Giebelfeld(x0,z0,x1,z1,p.Y2,over,pitch,s,Max(0,giebelArt-1));}else Dach1(p,over,0.25,0,0,0);
   // the bosses the stones were lifted by were never cut off
   Do(5,()=>{if(Q>1)return;for(int s=0;s<4;s++){var w=Face(g,p.x0,p.z0,p.x1,p.z1,s);int n=s%2==0?p.Lx:p.Lz;for(int x=B(0.6);x<n-B(0.5);x+=B(1.3))w.Box(x,p.y-V(4,2,0,0),-V(2,1,0,0),x+V(3,2,0,0),p.y-V(1,1,0,0),0,T);}});Verfall(p,null,over);Hain(p.x0,p.x1,-p.y-B(0.4));
  }
  void Olympia(){var p=Anlage(15.2,35.3,5.9,1.24,2.3,6,13,2,2);Krepis(p,3);Kranz(p);var c=Naos(p,1,2,2,2.6,2.2,2,2);Ganz(p,c,1,0.35,2,0.26,2,2,3,0.9);if(Q<2)Do(6,()=>{int zz=c.h1-c.t-B(4.6);if(zz<c.h0+c.t+B(1))return;int x=(c.x1-c.t)/2;g.Box(-x,c.y-1,zz-B(1.8),x,c.y,zz,Ma("Shale"));Shell(g,-x-2,zz-B(1.8)-2,x+2,zz+2,c.y-1,c.y+1,2,T);});}
  void Akragas()
  {
   var p=Anlage(20.6,41,6.4,1.5,2.8,7,14,2,2);Krepis(p,5,0.34);Kranz(p);int t=Max(V(6,3,1,1),p.d/2),o=p.r+(p.d-t)/2;Do(1,()=>{Shell(g,p.x0+o,p.z0+o,p.x1-o,p.z1-o,p.y,p.Y2,t,S);if(Q<2)Quader(p.x0+o,p.z0+o,p.x1-o,p.z1-o,p.y,p.Y1,V(9,5,0,0));});
   // giants stand on a ledge between the half columns
   Do(5,()=>{if(rui>0.3)return;for(int s=0;s<4;s++){var w=Face(g,p.x0+o,p.z0+o,p.x1-o,p.z1-o,s);var at=s%2==0?p.xs:p.zs;int off=(s%2==0?p.x0:p.z0)+o,hr=p.h*46/100;for(int i=0;i+1<at.Length;i++){int a0=at[i]+p.d-off,a1=at[i+1]-off,cx=(a0+a1)/2;if(s==0&&(i==1||i==at.Length-3))continue;w.Box(a0,p.Y1-hr-V(5,3,1,1),-V(5,3,1,1),a1,p.Y1-hr,0,T);Riese(w,cx,p.Y1-hr,0,hr);}}});
   var c=new Zelle{x0=p.x0+o,x1=p.x1-o,z0=p.z0+o,z1=p.z1-o,t=t,y=p.y,top=p.Y1+Drei(p.e,true)[0],h0=p.z0+o,h1=p.z1-o};foreach(int f in new[]{-1,1})Tor1(c,0,p.h,0.62,(int)(f*(p.xs[p.nf-2]+p.xs[Max(0,p.nf-3)]+p.d)/2.0),0.4);
   // two rows of piers with walls between them make three naves
   Do(6,()=>{if(Q>1)return;int xi=p.Lx/5,k=6;foreach(int f in new[]{-1,1})for(int i=1;i<k;i++){int z=c.z0+Edge(c.z1-c.z0,k,i),w=B(0.5);g.Box(f*xi-w,c.y,z-w,f*xi+w,c.top,z+w,S);g.Box(f*xi-w-2,c.top-B(0.3),z-w-2,f*xi+w+2,c.top,z+w+2,T);}});int over=Last(p);Decke1(p,c);Dach1(p,over,0.22,2,2,0);Kultbild(c,2,0.8);Verfall(p,c,over);Hain(p.x0,p.x1,-p.y-B(0.4));
  }
  void Bassae(){var p=Anlage(13.8,36.4,5.66,1.08,1.9,6,15,2,2);Krepis(p,3);Kranz(p);var c=Naos(p,1,2,2,4.4,3.4,2,2);Do(4,()=>{if(Q>1)return;int z=c.h1-c.t-B(2),hw=B(0.6);g.Box(c.x1-c.t-1,c.y,z-hw,c.x1+2,c.y+B(3),z+hw,0);});Ganz(p,c,4,0,4,0.25,1,1,1,0.7);}
  void Sunion(){var p=Anlage(13.4,31.1,6,1,1.9,6,13,2,2);Krepis(p,3);Kranz(p);var c=Naos(p,1,2,2,3,2.6,2,2);Ganz(p,c,0,0,1,0.25,0,0,1);}
  void Schatzhaus()
  {
   var p=Anlage(6.6,9.7,4.2,0.74,1.5,4,5,2,2);Krepis(p,2,0.32,0.26);var c=Naos(p,0,0,0,2.3,0,2,0,0,0.56);int over=Last(p);Decke1(p,c);Dach1(p,over,0.27,2,1,2);Verfall(p,c,over);Do(6,()=>{if(Q>1||!inside||rui>0.1)return;int z1=c.h1-c.t,xi=c.x1-c.t;foreach(int f in new[]{-1,1}){Dreifuss(g,f*(xi-B(0.6)),c.y,z1-B(0.7),B(1.4));for(int i=0;i<3;i++){int z=c.h0+c.t+B(1+i*1.2);if(z>z1-B(1.2))break;g.Fill(f>0?xi-V(2,1,0,0):-xi,c.y+B(1.5),z-B(0.4),f>0?xi:-xi+V(2,1,0,0),c.y+B(2.3),z+B(0.4),(a0,b0,c0)=>Sq(b0-c.y-B(1.9))+Sq(c0-z)<Sq(B(0.4))?Sq(b0-c.y-B(1.9))+Sq(c0-z)<Sq(B(0.15))?rot:gld:0);}}g.Box(-B(0.9),c.y,z1-B(0.7),B(0.9),c.y+B(0.8),z1,W);g.Box(-B(0.95),c.y+B(0.8),z1-B(0.75),B(0.95),c.y+B(0.9),z1,gld);for(int i=-1;i<2;i++)Lathe(g,i*B(0.5),z1-B(0.4),new[]{c.y+B(0.9),B(0.1)*1.0,c.y+B(1.05),B(0.16)*1.0,c.y+B(1.2),B(0.09)*1.0,c.y+B(1.32),B(0.12)*1.0},i==0?gld:rot);});Hain(p.x0,p.x1,-p.y-B(0.4));
  }
  void Nike()
  {
   var p=Anlage(5.8,9,4.2,0.56,1.1,4,7,3,2);Krepis(p,3,0.28,0.3);int f1=Max(1,(int)Round((p.ns-1)/6.0));Kranz(p,0);var c=Naos(p,0,f1*1.3,f1*1.3,0,0,0,0,0,0.42);Ganz(p,c,0,0,3,0.26,1,1,2,0.66);
  }
  void Erechtheion()
  {
   var p=Anlage(11.2,21.4,6.1,0.7,1.5,6,12,3,2);Krepis(p,3);Kranz(p,0,1,0);var c=Naos(p,0,1,0,0,0,0,0,0,0.6);int over=Last(p);Decke1(p,c);Dach1(p,over,0.24,1,1,1);Kultbild(c,3,0.62);int y=p.y,t=c.t;
   // the west front: half columns and windows on a high wall
   Do(5,()=>{var w=g.At(0,0,c.z1,2);int lo=y+(int)(p.h*0.36),d=Max(1,Even(p.d*8/10));w.Box(-p.x1+p.r,lo-V(5,3,1,1),-V(5,3,1,1),p.x1-p.r,lo,0,T);if(Q<3)for(int i=1;i<5;i++)Kol(w,-p.x1+p.r+Edge(p.Lx-2*p.r,5,i)-d/2,lo,-d/2,p.Y1-lo,d,3,2,1);if(Q<2)for(int i=1;i<4;i++){int cx=-p.x1+p.r+Edge(p.Lx-2*p.r,10,2*i+1),hw=B(0.42);w.Box(cx-hw,lo+B(0.9),0,cx+hw,lo+B(2.6),t,0);for(int k=-hw;k<hw;k++)for(int v=0;v<B(1.7);v++)if(k%V(5,3,1,1)==0||v%V(7,4,1,1)==0)w.Set(cx+k,lo+B(0.9)+v,2,M);w.Box(cx-hw-2,lo+B(0.9)-2,-1,cx+hw+2,lo+B(0.9),0,T);}});
   // the maidens carry a flat roof over a low wall
   int zb=c.z1-X(1),za=zb-X(5.2),xa=p.x1-p.r,xb=xa+X(3),hb=y+Max(V(20,10,5,2),X(1.6)),hk=Max(V(30,15,8,4),X(2.35)),he=Max(V(10,5,2,1),X(0.6));Do(1,()=>{g.Box(xa,0,za,xb,y,zb,S2);Shell(g,xa-1,za,xb,zb,y,hb,V(8,4,1,1),S);g.Box(xa,hb-V(4,2,1,1),za-V(1,1,0,0),xb+V(1,1,0,0),hb,zb+V(1,1,0,0),T);if(Q<2){g.Box(xa+1,y,za+V(8,4,0,0),xb-V(8,4,0,0),hb,zb-V(8,4,0,0),0);g.Box(xa-t-2,y,zb-B(1.5),xa+1,y+B(2.4),zb-B(0.6),0);}});
   if(rui<0.3)Do(7,()=>{int e=V(6,3,1,1),kn=Q==3?2:4;for(int i=0;i<kn;i++)Kore(g.At(xb-e,0,za+e+Edge(zb-za-2*e,kn-1,i),3),0,hb,0,hk,i<2?0:1);if(Q<3)foreach(int z in new[]{za+e,zb-e})Kore(g.At((xa+xb)/2+V(4,2,0,0),0,z,3),0,hb,0,hk,z==za+e?0:1);});if(rui<0.3)Do(5,()=>{g.Box(xa,hb+hk,za,xb,hb+hk+he,zb,T);for(int i=0;i<V(5,3,1,1);i++){int o=new[]{1,i%2,3,4,4}[i];if(Q>1)o=1;g.Box(xa,hb+hk+he-V(5,3,1,1)+i,za-o,xb+o,hb+hk+he-V(5,3,1,1)+i+1,zb+o,i==1?k3:T);}});
   // the north porch: four tall columns wide, a roof across
   int xn=p.x0+p.r,xm=xn-X(5.6),zc=c.z1+X(0.6),zd=zc-X(9),dn=Q<2?Even(Max(4,X(0.78))):Max(1,X(0.78)),hn=p.h,en=p.e;Do(1,()=>{for(int i=0;i<3;i++){int s=p.y/3,o=(2-i)*Max(1,B(0.3));g.Box(xm-o,i*s,zd-o,xn,i==2?p.y:(i+1)*s,zc+o,i==2?T:S2);}});Do(5,()=>{for(int i=0;i<4;i++)Kol(g,xm+p.r,y,zd+p.r+(int)Round(i*(zc-zd-2*p.r-dn)/3.0),hn,dn,3,2);foreach(int z in new[]{zd+p.r,zc-p.r-dn})Kol(g,xm+(xn-xm)/2-dn/2,y,z,hn,dn,3,2);});var ay=new double[]{0,1};Last(xm+p.r,zd+p.r,xn+2,zc-p.r,y+hn,en,3,dn,ay,ay,7);double pi=0.24*a["pitch"]/100;if(dachArt!=2){Ziegeldach(xm+p.r-over,zd+p.r-over,xn+V(4,2,1,1),zc-p.r+over,y+hn+en,pi,true);Giebelfeld(xm+p.r,zd+p.r,xn,zc-p.r,y+hn+en,over,pi,1,1);}Do(4,()=>{if(Q>2)return;int zm=Min(c.z1-B(1.6),(zc+zd)/2),hw=V(12,6,1,1),hh=B(3.4);g.Box(xn-2,y,zm-hw,xn+t+2,y+hh,zm+hw,Q<2?(byte)0:W);if(Q<2){Shell(g.At(xn-1,0,0),0,zm-hw-3,1,zm+hw+3,y,y,1,T);g.Box(xn-2,y,zm-hw-4,xn,y+hh+4,zm-hw,T);g.Box(xn-2,y,zm+hw,xn,y+hh+4,zm+hw+4,T);g.Box(xn-3,y+hh,zm-hw-5,xn,y+hh+5,zm+hw+5,T);}});Verfall(p,c,over);Hain(p.x0,p.x1,-p.y-B(0.4));
  }
  void Priene(){var p=Anlage(14.1,26.8,8.2,0.94,1.7,6,11,3,2);Krepis(p,3);Kranz(p);var c=Naos(p,1,2,1.4,3.4,1.6,2,2);Ganz(p,c,0,0,3,0.25,1,1,1,0.74);}
  /// <summary>A block with figures on its four sides under a column.</summary>
  void Bildsockel(Tpl p,int i,int j,double high)=>Do(5,()=>{int h=X(high),e=V(3,2,1,0),x=p.xs[i]-e,z=p.zs[j]-e,w=p.d+2*e;if(Rest(i,j)<0.2)return;g.Box(x,p.y,z,x+w,p.y+h,z+w,T);Band(g,x,z,x+w,z+w,p.y+h-V(3,2,1,1),k2,Q>1?new[]{0}:new[]{1,2});if(Q<2)for(int s=0;s<4;s++)Relief(Face(g,x,z,x+w,z+w,s),0,p.y+1,0,w,h-V(4,2,0,0),i*5+j+s,farbe>0?gld:k2);});
  void Ephesos()
  {
   var p=Anlage(18.5,40,6.6,0.68,1.7,8,21,3,2);Krepis(p,9,0.24,0.26);Kranz(p,2,3,2);if(kx>0.5)for(int i=0;i<p.nf;i++)for(int j=0;j<2;j++)Bildsockel(p,i,j,1.05);var c=Naos(p,2,3,2,4.2,0,2,0);Do(5,()=>{if(Q>1)return;int k=2;foreach(int f in new[]{-1,1})for(int i=1;i<=k;i++)Kol(g,f*(c.x1-c.t)/3-p.d/2,c.y,c.z0+(c.h0-c.z0)*i/(k+1),p.h,p.d,3,2);});Ganz(p,c,1,0.4,5,0.26,2,1,2,0.8);
  }
  void Didyma()
  {
   if(dachArt==0)dachArt=2;var p=Anlage(18.4,39.4,7,0.74,1.8,10,21,3,2);Krepis(p,7,0.36,0.34);Kranz(p,2,2,2);var c=Naos(p,2,2,2,5.4,0,4,0,0,0.7);Do(5,()=>{if(Q>1)return;for(int j=1;j<3;j++)for(int i=1;i<5;i++)Kol(g,c.x0+c.t+(c.x1-c.x0-2*c.t)*i/5-p.d/2,c.y,c.z0+(c.h0-c.z0)*j/3,p.h,p.d,3,2);});
   // the court lies deep and open to the sky: great stairs lead down to the little temple of the oracle
   int over=Last(p),yh=Max(1,p.y-B(1.8*Min(1,kx))),z0=c.h0+c.t,z1=c.h1-c.t,xi=c.x1-c.t;Do(3,()=>{if(Q>2)return;g.Box(-xi,yh,z0,xi,p.y,z1,0);g.Box(-xi,Max(0,yh-V(3,2,1,1)),z0,xi,yh,z1,S2);Shell(g,-xi-V(5,3,1,1),z0-V(5,3,1,1),xi+V(5,3,1,1),z1+V(5,3,1,1),0,p.y,V(5,3,1,1),S);});Do(5,()=>{if(Q>1)return;int rise=V(4,4,1,1),run=V(5,5,1,1),k=(p.y-yh+rise-1)/rise;for(int i=0;i<k;i++)g.Box(-xi,yh,z0,xi,p.y-i*rise,z0+B(0.8)+(k-i)*0+(i+1)*run,T);for(int s=0;s<4;s++){var w=Face(g,-xi,z0,xi,z1,(s+2)%4);}for(int s=1;s<4;s++){int k2a=s==2?4:9;for(int i=1;i<k2a;i++){int e=V(2,1,0,0),pw=Max(3,p.d*8/10);if(s==2){int x=-xi+2*xi*i/k2a-pw/2;g.Box(x,p.y,z1-e,x+pw,p.Y1,z1,T);g.Box(x-1,p.Y1-B(0.4),z1-e-1,x+pw+1,p.Y1,z1,T);}else{int z=z0+(z1-z0)*i/k2a-pw/2,x=s==1?-xi:xi-e;g.Box(x,p.y,z,x+e,p.Y1,z+pw,T);g.Box(s==1?x:x-1,p.Y1-B(0.4),z-1,s==1?x+e+1:x+e,p.Y1,z+pw+1,T);}}}});
   if(Q<3&&rui<0.3){int hw=Max(V(28,14,6,0),Min(X(2.1),xi-B(1.6))),nz=z1-B(1)-Max(V(56,28,12,0),X(4.6)),he=Max(V(40,20,9,0),X(3.2)),d=Q<2?Even(Max(4,X(0.4))):2,ee=Max(V(8,4,2,0),X(0.6));Do(6,()=>{if(rui>0.4)return;g.Box(-hw,yh,nz,hw,yh+V(5,3,1,1),z1-B(1),T);int y=yh+V(5,3,1,1);Shell(g,-hw+V(3,2,0,0),nz+B(1.3),hw-V(3,2,0,0),z1-B(1.1),y,y+he,V(6,3,1,1),S);g.Box(-V(9,5,1,1),y,nz+B(1.3),V(9,5,1,1),y+he*7/10,nz+B(1.3)+V(6,3,1,1),Q<2?(byte)0:W);for(int i=0;i<4;i++)Kol(g,-hw+V(3,2,0,0)+(int)Round(i*(2*hw-2*V(3,2,0,0)-d)/3.0),y,nz+V(3,2,0,0),he,d,3,2);});int yy=yh+V(5,3,1,1)+he,was=dachArt;int ov=Last(-hw+V(3,2,0,0),nz+V(3,2,0,0),hw-V(3,2,0,0),z1-B(1.1),yy,ee,3,d,null,null,15,1);dachArt=1;Ziegeldach(-hw+V(3,2,0,0)-ov,nz+V(3,2,0,0)-ov,hw-V(3,2,0,0)+ov,z1-B(1.1)+ov,yy+ee,0.28);Giebelfeld(-hw+V(3,2,0,0),nz+V(3,2,0,0),hw-V(3,2,0,0),z1-B(1.1),yy+ee,ov,0.28,0,1);Giebelfeld(-hw+V(3,2,0,0),nz+V(3,2,0,0),hw-V(3,2,0,0),z1-B(1.1),yy+ee,ov,0.28,2,0);dachArt=was;if(Q<2&&gott!=1&&rui<0.1)Do(7,()=>Figur(g,0,yh+V(5,3,0,0),z1-B(1.7),B(2),0,M,gld));}
   // the walks round the court have a roof that falls outwards from its walls
   Do(2,()=>{if(rui>0.12||dachArt!=2)return;int ax=p.x0+p.r-over,az=p.z0+p.r-over,bx=-ax,bz=p.z1-p.r+over,qq=V(10,5,4,3),hm=0;double pi=0.2*a["pitch"]/100;for(int x=ax;x<bx;x++)for(int z=az;z<bz;z++){if(x>=-xi&&x<xi&&z>=z0&&z<z1)continue;int u=Min(x-ax,bx-1-x),v=Min(z-az,bz-1-z),e=Min(u,v),hh=p.Y2+(int)(e*pi),m=Mod(u<v?z-(az+bz)/2:x,qq);bool rib=m==qq/2||Q==0&&m==qq/2-1;hm=Max(hm,hh);g.Box(x,hh-V(4,2,1,1),z,x+1,hh+(rib&&Q<3?2:1),z+1,rib&&Q<2?R:e%V(12,6,4,3)==0?R2:R);if(rib&&e==0&&dachrand!=1&&Q<3)g.Box(x,hh,z,x+1,hh+V(6,3,2,0),z+1,farbe>0?gld:k2);}int t=V(9,5,1,1);Shell(g,-xi-t,z0-t,xi+t,z1+t,p.Y1,hm+V(8,4,2,1),t,S);Shell(g,-xi-t-V(2,1,0,0),z0-t-V(2,1,0,0),xi+t+V(2,1,0,0),z1+t+V(2,1,0,0),hm+V(4,2,1,0),hm+V(8,4,2,1),t+V(4,2,0,0),T);most=Max(most,hm+B(2));});if(dachArt!=2)Dach1(p,over,0.24,1,1,1);Verfall(p,c,over);Hain(p.x0,p.x1,-p.y-B(0.4));
  }
  void Olympieion(){var p=Anlage(15.6,41,6.8,0.74,1.8,8,20,4,2);Krepis(p,3);Kranz(p,2,3,3);var c=Naos(p,2,3,3,1.2,0,0,0);Ganz(p,c,1,0.3,2,0.24,1,1,2,0.86);}
  /// <summary>Round temples: 0 Delphi, 1 Epidaurus, 2 the Philippeion, 3 an open ring of columns.</summary>
  void Tholos(int art)
  {
   double R0=new[]{6.75,8.7,6.9,3.5}[art],h0=new[]{5.9,5.6,5.4,4.2}[art],d0=new[]{0.87,0.8,0.62,0.46}[art],e0=new[]{1.6,1.7,1.4,0.9}[art];int n=a["front"]>3?a["front"]*2:new[]{20,26,18,8}[art],o=ordW>0?ordW:new[]{2,2,3,4}[art],sh0=schW>0?schW:2;double R=X(R0),cz=R;int h=Max(V(30,15,8,5),(int)Round(h0*kx*ky*U)),d=Max(1,(int)Round(d0*kx*U));if(Q<2)d=Even(Max(4,d));e0=Max(V(8,5,3,2),e0*kx*U);int e=(int)Round(e0);n=Min(n,(int)(2*PI*(R-d)/(d*1.7+0.3)));Rundstufen(0,cz,R,3,0.34,0.36,out int y);
   double r=R-d/2.0-V(4,2,1,0);int over=Rundkranz(0,cz,r,y,h,d,e,n,o,sh0),y2=y+h+e,ha=Drei(e,o==2)[0],t=Max(V(8,4,1,1),X(0.5));double rz=R*(art==2?0.56:0.64),ro=r+d/2.0+over;if(art<3)
   {
    Rundzelle(0,cz,rz,y,h+ha,t,true);Do(5,()=>{Drum(g,0,cz,y,y+V(6,3,1,0),rz+V(2,1,0,0),t,0,T);Drum(g,0,cz,y+h+ha-V(8,4,1,1),y+h+ha,rz+V(2,1,1,0),t,0,T);if(art==2&&Q<3)foreach(int f in new[]{-1,1}){double an=f*0.62;int px=(int)Round(Sin(an)*rz),pz=(int)Round(cz-Cos(an)*rz),hw=V(8,4,1,1);for(int x=px-hw*2;x<px+hw*2;x++)for(int z=pz-hw*2;z<pz+hw*2;z++)if(Sq(x+0.5-px)+Sq(z+0.5-pz)<hw*hw*1.6&&Abs(Sqrt(Sq(x+0.5)+Sq(z+0.5-cz))-rz+t/2.0)<t)g.Box(x,y+h/3,z,x+1,y+h*3/4,z+1,0);}});
    Do(6,()=>{if(Q>1)return;int ni=art==1?14:art==0?10:9,di=Max(4,Even((int)(d*0.62)));double ri=art==1?rz-t-B(0.9):rz-t;for(int i=0;i<ni;i++){double an=(i+0.5)*2*PI/ni;int hh=h+ha-(art==1?V(8,4,0,0):0);if(Abs(Sin(an))*ri<B(1)&&Cos(an)>0)continue;Kol(g,(int)Round(Sin(an)*ri-di/2.0),y,(int)Round(cz-Cos(an)*ri-di/2.0),hh,di,art==1||art==0||art==2?4:3,2);}if(art==1)Drum(g,0,cz,y+h+ha-V(8,4,0,0),y+h+ha,ri+di/2.0,di,0,T);
     // black and white tiles in curved squares round the middle
     for(int x=(int)-rz;x<rz;x++)for(int z=(int)(cz-rz);z<cz+rz;z++){double u=x+0.5,v=z+0.5-cz,q=Sqrt(u*u+v*v);if(q>rz-t)continue;double an=Atan2(u,-v)/(2*PI)*32,lg=Log(Max(1,q))*5.1;bool dk=(((int)Floor(an+lg)+(int)Floor(an-lg))&1)==0;g.Set(x,y-1,z,q<B(0.7)?T:dk?P2:P);}if(rui>0.1||gott==1)return;if(art==2&&gott==0){for(int i=0;i<5;i++){double an=PI+(i-2)*0.5;int px=(int)(Sin(an)*(rz-t-B(1.1))),pz=(int)(cz-Cos(an)*(rz-t-B(1.1)));int hs=B(i==2?2.3:2);g.Box(px-B(0.45),y,pz-B(0.45),px+B(0.45),y+B(0.7),pz+B(0.45),T);Figur(g,px,y+B(0.7),pz+(int)(hs*0.12),hs,i%2==0?0:2,gld,gld);}return;}int hg=Min(h*6/10,B(3.4));g.Box(-B(0.8),y,(int)cz+B(0.2),B(0.8),y+B(0.8),(int)cz+B(1.8),Ma("Shale"));if(gott==2||gott==6)Thron(g,0,y+B(0.8),(int)cz+B(1.1),hg,gott==6);else if(gott==3)Athena(g,0,y+B(0.8),(int)cz+B(1.3),hg);else if(gott==5)Artemis(g,0,y+B(0.8),(int)cz+B(1),hg);else Figur(g,0,y+B(0.8),(int)cz+B(1.3),hg,0,T,gld);});
   }
   else if(gott!=1&&rui<0.3)Denkmal(0,y,(int)cz,h/4,h/2,2,0,T,farbe>0?gld:T);
   // a ceiling of coffers over the walk, a cone of tiles or a dome
   Do(6,()=>{if(Q>1||rui>0.1||dachArt==2)return;int yc=y+h+ha,f=(int)ro;for(int x=-f;x<f;x++)for(int z=(int)cz-f;z<cz+f;z++){double u=x+0.5,v=z+0.5-cz,q=Sqrt(u*u+v*v);if(q>r-d/2.0||g.Get(x,yc,z)!=0)continue;double an=(Atan2(u,-v)/(2*PI)+1)*n*2,c=Abs(an-Round(an))*2*PI*q/(n*2);int k=(int)(q/B(0.8));double w=q/B(0.8)-k;bool rippe=c<V(2,1,0,0)||w<0.16||w>0.86;bool inn=q<rz-t&&art<3;g.Box(x,yc+(rippe?0:V(3,2,0,0)),z,x+1,yc+V(5,3,0,0),z+1,rippe?inn?W:T:inn?W2:blau);}});
   double pi=(art==3?0.5:0.46)*a["pitch"]/100;int top=Kegel(0,cz,ro,y2,pi,art==3&&dachArt!=1);if(rui<=0.12&&dachArt!=2){int hb=Max(V(18,9,5,2),h/5);if(dachrand==0||dachrand==2)Bluete(0,cz,top,hb);else if(dachrand==3)Do(8,()=>Figur(g,0,top-2,(int)cz+3,hb*3/2,3,gld,gld));else if(dachrand==4)Do(8,()=>Dreifuss(g,0,top-1,(int)cz,hb));else if(dachrand==5)Do(8,()=>Adler(g,0,top-1,(int)cz,hb));most=Max(most,top+2*hb+4);}
   if(rui>0)Do(8,()=>{int f=(int)ro+4;for(int x=-f;x<f;x++)for(int z=(int)cz-f;z<cz+f;z++){double u=x+0.5,v=z+0.5-cz,q=Sqrt(u*u+v*v);if(q>rz+3){if(rui<=0.3&&rui>0.12&&Wave((x+900)/(2.6*U),(z+900)/(2.6*U),63)<rui*1.8)g.Box(x,y+h,z,x+1,y2+B(2),z+1,0);continue;}double w=1.14-rui*1.3+(Wave((x+900)/(2.4*U),(z+900)/(2.4*U),64)-0.5)*1.1;if(rui>0.06&&w<1)g.Box(x,y+Max(1,(int)(Max(0.04,w)*(h+ha))),z,x+1,y2+B(1),z+1,0);}});Hain((int)-R,(int)R,-y-B(0.4));
  }
  void Propylaeen()
  {
   var p=Anlage(13.6,19,6.4,1.14,2.2,6,8,2,2);int mitte=Min(X(0.5),p.d/2);for(int i=0;i<p.nf;i++)if(p.nf>3){double q=(i+0.5-p.nf/2.0)/(p.nf/2.0);if(Abs(q)<0.9)p.xs[i]+=(int)Round(Sign(q)*mitte*(1-Abs(q)));}Krepis(p,4,0.34,0.4);Kranz(p,0,1,1);int t=Max(V(8,4,2,1),X(0.7)),xw=p.x1-p.r-(p.d-t)/2,z0=p.zs[1],z1=p.zs[p.ns-1]-X(2.2),zq=p.z0+p.Lz*66/100,y=p.y,ha=Drei(p.e,p.o==2)[0],hh=p.h+ha;
   Do(1,()=>{foreach(int f in new[]{-1,1}){int x0=f<0?-xw:xw-t;g.Box(x0,y,z0,x0+t,y+hh,z1,S);}g.Box(-xw,y,zq,xw,y+hh,zq+t,S);if(Q<2){Quader(-xw,z0,xw,z1,y+B(1.2),y+hh,V(9,5,0,0));}});Do(3,()=>{foreach(int f in new[]{-1,1})foreach(int z in new[]{z0,z1-t}){int x0=f<0?-xw:xw-t;g.Box(x0-V(2,1,0,0),y+p.h-V(5,3,1,1),z-V(2,1,0,0),x0+t+V(2,1,0,0),y+p.h,z+t+V(2,1,0,0),T);}});
   // five doors in the cross wall, the middle one the highest
   Do(4,()=>{var bay=new[]{0.0,0.42,0.76};for(int i=0;i<3;i++)foreach(int f in i==0?new[]{1}:new[]{-1,1}){int hd=(int)(p.h*new[]{0.86,0.68,0.5}[i]),wd=Max(1,X(new[]{2.6,1.7,1.2}[i])/2),cx=(int)(f*bay[i]*(xw-t)),fr=V(4,2,1,0);if(cx+wd+fr>xw-t||cx-wd-fr<-xw+t)continue;if(Q>1){g.Box(cx-wd,y,zq,cx+wd,y+hd,zq+t,0);continue;}g.Box(cx-wd-fr,y,zq-2,cx+wd+fr,y+hd+fr,zq,T);g.Box(cx-wd-fr-3,y+hd+fr,zq-4,cx+wd+fr+3,y+hd+fr+3,zq,T);g.Box(cx-wd,y,zq-3,cx+wd,y+hd,zq+t+1,0);}});
   // slender Ionic columns along the way through
   Do(5,()=>{if(Q>2)return;int d=Q<2?Even(Max(4,(int)(p.d*0.8))):Max(1,p.d-1),x=p.xs[p.nf/2]+(p.d-d)/2;for(int i=1;i<4;i++)foreach(int f in new[]{-1,1})Kol(g,f>0?x:-x-d,y,z0+(zq-z0)*i/4-d/2,hh,d,3,2);});int over=Last(p);var c=new Zelle{x0=-xw,x1=xw,z0=z0,z1=z1,t=t,y=y,top=y+hh,h0=z0,h1=zq+t};Decke1(p,c);Dach1(p,over,0.24,0,0,0);
   // wings with a porch of three columns on both sides of the front
   foreach(int f in new[]{-1,1})
   {
    int w1=X(f<0?7.6:5.6),l1=X(f<0?8.4:5.6),xa=p.x1-p.r,zb=z0+X(1.2),za=zb-X(1.2)-l1,hf=p.h*7/10,ef=Max(V(8,5,2,1),p.e*7/10),df=Q<2?Even(Max(4,(int)(p.d*0.7))):Max(1,p.d*7/10);var q=f<0?g.At(0,0,0,0,true):g;Do(1,()=>{var b=f<0?g.At(0,0,0,0,true):g;for(int i=0;i<4;i++){int s=y/4,o=(3-i)*Max(1,B(0.36));b.Box(xa,i*s,za-o,xa+w1+V(3,2,1,0),i==3?y:i*s+s,zb+V(3,2,1,0),i==3?T:S2);if(i<3)b.Box(p.x1-B(0.2),i*s,za,xa+1,i*s+s,zb,S2);}int xi=xa+X(2.6);b.Box(xa,y,zb-t,xa+w1,y+hf,zb,S);b.Box(xa+w1-t,y,za,xa+w1,y+hf,zb,S);b.Box(xa,y,za,xa+w1,y+hf,za+t,S);b.Box(xi,y,za,xi+t,y+hf,zb,S);int hw=B(0.75),zm=(za+zb)/2;b.Box(xi-1,y,zm-hw,xi+t+1,y+hf*6/10,zm+hw,Q<2?(byte)0:W);foreach(int k in new[]{-1,1})if(l1>X(6))b.Box(xi-1,y+hf*3/10,zm+k*l1*3/10-B(0.4),xi+t+1,y+hf*6/10,zm+k*l1*3/10+B(0.4),Q<2?(byte)0:W);});
    Do(5,()=>{var b=f<0?g.At(0,0,0,0,true):g;for(int i=1;i<4;i++)Kol(b,xa,y,za+t+(zb-za-2*t)*i/4-df/2,hf,df,2,2);b.Box(xa,y+hf,za,xa+w1,y+hf+V(3,2,1,1),zb,T);});if(f>0)Last(xa,za,xa+w1,zb,y+hf,ef,2,df,new double[0],new double[0]);else Last(-xa-w1,za,-xa,zb,y+hf,ef,2,df,new double[0],new double[0]);if(dachArt==2||rui>0.12)continue;int ov=V(5,3,2,1);Do(2,()=>{int x0=f>0?xa:-xa-w1,yy=y+hf+ef;for(int i=0;i<Min(w1,l1)/2+ov;i++){int hy=yy+(int)(i*0.3),a0=Max(0,i-ov);if(x0-ov+i>=x0+w1+ov-i||za-ov+i>=zb+ov-i)break;Shell(g,x0-ov+i,za-ov+i,x0+w1+ov-i,zb+ov-i,hy-V(2,1,0,0),hy+1,1,i%V(12,6,4,3)==0?R2:R);}});
   }
   Verfall(p,c,over);Hain(p.x0-X(4),p.x1+X(4),-p.y-B(0.4)-X(5));
  }
  void Pergamon()
  {
   // a high base with a band of giants, wings on both sides of the great stairs, a walk of columns on top
   int w=Even(X(23)),l=X(20),hs=Max(V(20,10,5,3),X(1.1)),hf=Max(V(28,14,6,3),X(1.75)),hc=Max(V(8,4,2,1),X(0.5)),y=hs+hf+hc,sw=Even(X(12)),fl=X(5.4),x1=w/2,xs0=sw/2;Do(1,()=>{void Stock(int x0,int z0,int xb,int zb){g.Box(x0,0,z0,xb,y,zb,0);for(int i=0;i<3;i++)Shell(g,x0-(2-i)*V(5,3,1,1),z0-(2-i)*V(5,3,1,1),xb+(2-i)*V(5,3,1,1),zb+(2-i)*V(5,3,1,1),i*hs/3,(i+1)*hs/3,V(9,5,2,2),S2);Shell(g,x0,z0,xb,zb,hs,y,V(8,4,2,1),farbe==1?blau:S);}Stock(-x1,fl,x1,l);Stock(-x1,0,-xs0,fl+V(9,5,2,2));Stock(xs0,0,x1,fl+V(9,5,2,2));g.Box(-x1,y-V(4,2,1,1),fl,x1,y,l,P);foreach(int f in new[]{-1,1})g.Box(f<0?-x1:xs0,y-V(4,2,1,1),0,f<0?-xs0:x1,y,fl+1,P);int k=Max(2,(int)Ceiling(y/(double)V(5,4,2,1))),run=Max(1,(fl+X(2.5))/k);g.Box(-xs0,0,fl-V(12,6,3,3),xs0,y,k*run,0);for(int i=0;i<k;i++)g.Box(-xs0,0,i*run,xs0,(i+1)*y/k,(i+1)*run,i==k-1?T:S2);});
   var teile=new[]{(x0:-x1,z0:0,xb:-xs0,zb:l),(x0:xs0,z0:0,xb:x1,zb:l),(x0:-x1,z0:fl,xb:x1,zb:l)};Do(5,()=>{for(int n=0;n<3;n++){var b=teile[n];for(int s=0;s<4;s++){if(n<2&&(s==2||s==(n==0?3:1)&&false)||n==2&&s!=2)continue;var q=Face(g,b.x0,b.z0,b.xb,b.zb,s);int len=s%2==0?b.xb-b.x0:b.zb-b.z0;if(n<2&&s==(n==0?3:1))len=fl;int from=n==1&&s==1?l-fl:0;q.Box(from,hs-V(4,2,1,0),-V(2,1,1,0),from+len,hs,1,T);for(int i=0;i<hc;i++)q.Box(from-(i+1),hs+hf+i,-Min(i+1,V(6,4,2,1)),from+len+i+1,hs+hf+i+1,1,T);int bw=hf>=27?27:hf>=13?15:hf>=8?9:3;if(Q<2)for(int x=from+(len%bw)/2;x+bw<=from+len;x+=bw)Relief(q,x,hs,0,bw,hf,(int)(Hash01(x,s*3+n,seed)*60),k2);else for(int x=from;x<from+len;x++)if(Hash01(x/2,s+n*5,seed)<0.6)q.Box(x,hs+1,0,x+1,hs+1+(int)(Hash01(x/2,s+n,7)*(hf-1)),1,k3);}}});
   int h=Max(V(36,18,9,5),X(2.7*ky)),e=Max(V(8,5,2,1),X(0.7)),d=Q<2?Even(Max(4,X(0.4))):Max(1,X(0.42)),t=V(8,4,1,1),iw=X(2.1);int o=ordW>0?ordW:3;void Reihe(int xa,int za,int xb,int zb){int len=Max(Abs(xb-xa),Abs(zb-za)),k=Max(1,(int)Round(len/Max(d*3.4,B(1.5))));for(int i=0;i<=k;i++){double q=Hash01(xa+i*7,za+i*3,seed+41);int px=xa+(int)Round((xb-xa)*i/(double)k),pz=za+(int)Round((zb-za)*i/(double)k);if(q<rui)Stumpf(px,y,pz,h,d,o,2,0.1+q);else Kol(g,px,y,pz,h,d,o,2);}}
   int m=V(3,2,1,0),x9=x1-m-d,xi=xs0+m;Do(5,()=>{Reihe(-x9-d,m,-x9-d,l-m-d);Reihe(x9,m,x9,l-m-d);Reihe(-x9-d,l-m-d,x9,l-m-d);Reihe(-x9-d,m,-xi-d,m);Reihe(xi,m,x9,m);Reihe(-xi-d,m,-xi-d,fl+X(3));Reihe(xi,m,xi,fl+X(3));Reihe(-xi-d,fl+X(3),xi,fl+X(3));});Do(1,()=>{int xw=x9-iw;if(rui<0.5){foreach(int f in new[]{-1,1})g.Box(f<0?-xw:xw-t,y,fl+X(3),f<0?-xw+t:xw,y+h,l-m-d-iw,S);g.Box(-xw,y,l-m-d-iw-t,xw,y+h,l-m-d-iw,S);}});
   // the beam and the flat roof over the walk; the court with the altar of fire is open
   if(rui<0.12){int zi=fl+X(3),dk=V(4,2,1,1);bool Hof(int x,int z)=>Abs(x+0.5)<x9-iw-t&&z>zi+iw&&z<l-m-d-iw-t;bool Luft(int x,int z)=>Abs(x+0.5)<xs0+m&&z<zi;Do(2,()=>{for(int x=-x9-d;x<x9+d;x++)for(int z=m;z<l-m;z++)if(!Hof(x,z)&&!Luft(x,z)){g.Box(x,y+h,z,x+1,y+h+e,z+1,T);if(Q<2)g.Set(x,y+h+e,z,Mod(x,B(1))==0?R2:R);}for(int i=0;i<V(5,3,1,1);i++)for(int x=-x9-d-6;x<x9+d+6;x++)for(int z=m-6;z<l-m+6;z++){int q=V(2+i,1+i,1,1);if(g.Get(x,y+h+e-1-V(4,2,0,0)+i,z)!=0&&false)continue;bool nah=false;if(x>=-x9-d&&x<x9+d&&z>=m&&z<l-m&&!Luft(x,z))continue;foreach(var(u,v)in new[]{(q,0),(-q,0),(0,q),(0,-q),(q,q),(-q,q),(q,-q),(-q,-q)}){int a0=x+u,b0=z+v;if(a0>=-x9-d&&a0<x9+d&&b0>=m&&b0<l-m&&!Luft(a0,b0)&&!Hof(a0,b0)){nah=true;break;}}if(nah&&!Hof(x,z))g.Set(x,y+h+e-V(5,3,1,1)+i,z,T);}});if(dachrand!=1)Do(8,()=>{int hz=Max(V(18,9,4,2),h/3);foreach(int x in new[]{-x1+X(0.8),-xs0-X(0.6),xs0+X(0.6),x1-X(0.8)}){if(dachrand==5)Adler(g,x,y+h+e,m+V(5,3,1,1),hz);else if(dachrand==4)Dreifuss(g,x,y+h+e,m+V(5,3,1,1),hz);else Figur(g,x,y+h+e,m+V(7,4,1,1),hz,x%2==0?0:2,farbe>0?gld:T,gld);}most=Max(most,y+h+e+2*hz);});}
   Do(7,()=>{int zc=(fl+X(3)+iw+l)/2,a0=X(3),b0=X(1),hh=Max(2,X(1.3));g.Box(-a0,y,zc-b0,a0,y+hh,zc+b0,S2);g.Box(-a0-1,y+hh-V(4,2,1,1),zc-b0-1,a0+1,y+hh,zc+b0+1,T);if(rui<0.12)g.Box(-a0/2,y+hh,zc-b0/2,a0/2,y+hh+V(3,2,1,1),zc+b0/2,Ma("PaintOrange"));});most=Max(most,y+h+e+B(3));Hain(-x1,x1,-B(1.5));
  }
  void Lysikrates()
  {
   // a square base, a drum with half columns between curved slabs, a roof of leaves, a tripod on a flower
   int w=Even(Max(6,X(2.95))),hb=X(3.6),st=Max(1,X(0.26));double cz=w/2.0;int yb=3*st,y=yb+hb;Do(1,()=>{for(int i=0;i<3;i++)Stufe(-w/2,0,w/2,w,(2-i)*Max(1,X(0.24)),i*st,st,V(12,6,3,2),S2);g.Box(-w/2,0,0,w/2,yb,w,S2);g.Box(-w/2,yb,0,w/2,y,w,S);if(Q<2)Quader(-w/2,0,w/2,w,yb,y,V(12,6,0,0));Band(g,-w/2,0,w/2,w,y-V(5,3,1,1),T,Q==0?new[]{1,2,3,4,4}:Q==1?new[]{1,2,2}:new[]{1});});int hc=Max(V(34,17,9,5),(int)(X(3.4)*ky)),d=Q<2?Even(Max(4,X(0.36))):Max(1,X(0.36)),e=Max(V(12,6,3,2),X(0.95)),n=6;double r=X(1.12);
   Do(1,()=>{Drum(g,0,cz,y,y+Max(1,X(0.3)),r+d*0.8,0,0,T);});int yc=y+Max(1,X(0.3));Do(1,()=>{Drum(g,0,cz,yc,yc+hc,r-d*0.12,V(6,3,1,1),0,S);});int over=Rundkranz(0,cz,r,yc,hc,d,e,n,ordW>0?ordW:4,2);if(Q<2)Do(6,()=>{double ra=r+d/2.0;int hf=Drei(e,false)[1],y0=yc+hc+Drei(e,false)[0],f=(int)ra+2;for(int x=-f;x<f;x++)for(int z=(int)cz-f;z<cz+f;z++){double u=x+0.5,v=z+0.5-cz,q=Sqrt(u*u+v*v);if(q<=ra||q>ra+1.05)continue;double bo=(Atan2(u,-v)+PI)*ra;var b=(hf>=8?Bildlein[Mod((int)(bo/9),3)]:"").Split('|');if(b.Length<2){if((int)bo%4<2)g.Box(x,y0+1,z,x+1,y0+hf-1,z+1,k2);continue;}int i=Mod((int)bo,9);if(i>6)continue;for(int j=0;j<8;j++)if(b[7-j][i]=='#')g.Set(x,y0+j,z,farbe>0?gld:k2);}});
   int top=Kegel(0,cz,r+d/2.0+over,yc+hc+e,0.42,true),hb2=Max(V(20,10,5,2),X(1.25));if(rui<=0.12&&dachArt!=2){Bluete(0,cz,top,hb2);if(dachrand!=1&&dachrand!=2)Do(8,()=>{int pl=Max(B(0.5),(int)(X(1.9)*0.3)+1);g.Box(-pl,top+hb2-V(4,2,1,1),(int)cz-pl,pl,top+hb2,(int)cz+pl,T);if(dachrand==5)Adler(g,0,top+hb2,(int)cz,X(1.6));else if(dachrand==3)Figur(g,0,top+hb2,(int)cz+V(6,3,1,1),X(1.9),3,gld,gld);else Dreifuss(g,0,top+hb2,(int)cz,Max(3,X(1.9)));});most=Max(most,top+hb2+X(2.2));}Hain(-w,w,-B(1.5));
  }
  void Garni(){var p=Anlage(10.4,14.8,5.7,0.68,1.6,6,8,3,2);Podium0(p,1.9,7);Kranz(p);var c=Naos(p,1,1.6,1,1.6,0,0,0);Ganz(p,c,0,0,4,0.36,1,1,1,0.6);}
  void Podium0(Tpl p,double high,double wide){int m=a["foot"];if(m>0&&m!=4)Krepis(p,3);else Podium(p,high,wide);}
  void Baalbek()
  {
   var p=Anlage(17,32,8.2,0.92,2.1,8,15,4,1);Podium0(p,2.5,0);Kranz(p,1,2,1);var c=Naos(p,1,2,1,2.4,0,0,0,4,0.8);int zp=c.h1-Max(X(6),B(3.4)),hp=Max(B(1.2),X(1.5));Do(5,()=>{if(Q>1)return;int d=Max(4,Even(X(0.62))),k=7,xi=(c.x1-c.x0)/2-c.t,hh=c.top-c.y-V(10,5,0,0);foreach(int f in new[]{1,3}){var w=f==1?g.At(-xi,0,0,3):g.At(xi,0,0,1);for(int i=0;i<k;i++){int z=c.h0+c.t+B(0.4)+(zp-c.h0-c.t-B(0.8)-d)*i/(k-1);if(f==1)Kol(g,-xi,c.y,z,hh,d,4,2);else Kol(g,xi-d,c.y,z,hh,d,4,2);int zn=z+d+V(4,2,0,0);if(i+1<k&&f>0)for(int lv=0;lv<2;lv++){int nw=(zp-c.h0-c.t-B(0.8)-d)/(k-1)-d-V(8,4,0,0),yn=c.y+(lv==0?hh/9:hh*5/9),hn=hh/3;g.Box(f==1?-xi-V(5,3,0,0):xi,yn,zn,f==1?-xi:xi+V(5,3,0,0),yn+hn,zn+nw,0);int px=f==1?-xi:xi;g.Box(px-V(4,2,0,0),yn+hn,zn-2,px+V(4,2,0,0),yn+hn+V(4,2,0,0),zn+nw+2,T);g.Box(px-V(4,2,0,0),yn-V(3,2,0,0),zn-2,px+V(4,2,0,0),yn,zn+nw+2,T);if(inside)Figur(g.At(f==1?-xi-V(4,2,0,0):xi+V(4,2,0,0),0,zn+nw/2,f==1?3:1),0,yn,V(2,1,0,0),hn*8/10,lv==0?0:2,T);}}}foreach(int f in new[]{-1,1})g.Box(f<0?-xi:xi-d,c.y+hh,c.h0+c.t,f<0?-xi+d:xi,c.top,zp,T);});
   // the holiest place stands on a stage behind a flight of steps
   Do(3,()=>{if(Q>1)return;int xi=c.x1-c.t,k=Max(1,hp/4);g.Box(-xi,c.y,zp,xi,c.y+hp,c.h1-c.t,S2);for(int i=1;i<k;i++)g.Box(-xi+B(0.6),c.y,zp-i*5,xi-B(0.6),c.y+hp-i*hp/k,zp-(i-1)*5,S2);foreach(int f in new[]{-1,1}){int d=Max(4,Even(X(0.6)));Kol(g,f*xi*55/100-d/2,c.y+hp,zp+B(0.3),c.top-c.y-hp-B(1.6),d,4,5>4?2:1);}int yb=c.top-B(1.6);if(rui<0.1){g.Box(-xi*55/100-B(0.5),yb,zp+B(0.2),xi*55/100+B(0.5),yb+B(0.5),zp+B(1),T);for(int i=0;i<B(0.9);i++){int hw=(int)((xi*55/100+B(0.5))*(1-i/(double)B(0.95)));g.Box(-hw,yb+B(0.5)+i,zp+B(0.2),hw,yb+B(0.5)+i+1,zp+B(1),T);}}});int over=Last(p);Decke1(p,c);Dach1(p,over,0.4,2,1,2);Kultbild(new Zelle{x0=c.x0,x1=c.x1,t=c.t,y=c.y+hp,top=c.top,h0=zp-c.t,h1=c.h1},4,0.6);Verfall(p,c,over);Hain(p.x0,p.x1,-p.y*2-B(2));
  }
  void Etrusker()
  {
   var p=Anlage(14,16.4,5.2,0.8,1,4,5,1,1);Podium0(p,1.5,5.6);Kranz(p,0,2,0);var c=Naos(p,0,1.9,0,0,0,0,0,0,0.6,false);int xm=c.x1/3;Do(1,()=>{foreach(int f in new[]{-1,1})g.Box(f*xm-c.t/2,c.y,c.z0,f*xm+(c.t+1)/2,c.top,c.z1,S);if(farbe==1){Shell(g,c.x0,c.z0,c.x1,c.z1,c.y,c.y+B(0.8),1,rot);}});foreach(int f in new[]{-1,0,1})Tor1(c,0,p.h,0.6,f*(xm+c.x1-c.t/2)/2,0.42);int over=Last(p,15,1)+X(0.8);Decke1(p,c);double pi=0.42*a["pitch"]/100;int x0=p.x0+p.r,z0=p.z0+p.r,x1=p.x1-p.r,z1=p.z1-p.r,y=p.Y2;if(dachArt!=2)
   {
    // wide eaves on beam ends, painted plates of clay, gods walking on the ridge
    int top=Ziegeldach(x0-over,z0-over,x1+over,z1+over,y,pi,false,dachArt==3);if(dachArt!=3){Giebelfeld(x0,z0,x1,z1,y,over,pi,0,giebelArt>0?giebelArt-1:2);Giebelfeld(x0,z0,x1,z1,y,over,pi,2,0);}Do(5,()=>{if(rui>0.12)return;int st=V(12,6,3,2);foreach(int f in new[]{-1,1})for(int z=z0;z<z1;z+=st)g.Box(f<0?x0-over+2:x1,y-V(3,2,1,1),z,f<0?x0:x1+over-2,y+(int)(over*pi)-V(1,1,0,0),z+st/2,W);});if(dachrand!=1)Do(8,()=>{if(rui>0.12)return;int h=Max(V(26,13,6,3),X(1.7)),k=Max(2,(z1-z0)/Max(1,h*3/2));for(int i=0;i<k;i++){int z=z0-over+V(8,4,2,1)+(z1-z0+2*over-V(16,8,4,2))*i/(k-1),yy=top+V(6,3,2,1);while(yy>y&&g.Get(0,yy-1,z)==0)yy--;if(dachrand==2)Palmette(g,0,yy,z,h);else if(dachrand==4)Dreifuss(g,0,yy,z,h);else if(dachrand==5)Adler(g,0,yy,z,h*3/4);else Figur(g.At(0,0,z,1),0,yy,V(4,2,1,1),h,i%2==0?0:2,i%2==0?rot:T,gld);}most=Max(most,top+h+B(1));});
   }
   Kultbild(new Zelle{x0=-xm,x1=xm,t=c.t/2,y=c.y,top=c.top,h0=c.h0,h1=c.h1},2,0.62);Verfall(p,c,over);Hain(p.x0,p.x1,-p.y*2-B(2));
  }
  void Pyramide()
  {
   // eight columns wide and ten deep, high up on steps that run all round, a flight in the middle, winged figures on tall columns
   var p=Anlage(15.4,18,6.8,0.82,1.8,8,10,4,2);int m=a["foot"],n=13;if(m>0&&m!=5)Krepis(p,3);else{double q=Min(1.2,Max(0.6,kx));int s=Max(1,(int)Round(0.5*q*U)),t=Max(1,(int)Round(0.42*q*U));p.y=n*s;Do(1,()=>{for(int i=0;i<n;i++)Stufe(p.x0,p.z0,p.x1,p.z1,(n-1-i)*t,i*s,s,t+V(6,3,2,1),i==n-1?T:S2);Boden1(p.x0,p.z0,p.x1,p.z1,p.y);});Do(5,()=>{int hw=X(2.6),cw=V(12,6,3,1);if(Q<2)for(int i=0;i<n;i++)g.Box(-hw,i*s,p.z0-(n-1-i)*t-t/2,hw,i*s+s/2,p.z0-(n-1-i)*t,T);foreach(int f in new[]{-1,1})for(int i=0;i<n;i++){int x=f<0?-hw-cw:hw;g.Box(x,i*s,p.z0-(n-1-i)*t-V(5,3,1,1),x+cw,i*s+s+V(4,2,1,0),p.z0-(n-1-i)*t+t,T);}});}
   Kranz(p);var c=Naos(p,1,2,1,1.4,0,0,0);Ganz(p,c,1,0.3,6,0.36,2,2,4,0.78);if(ground>0)foreach(int f in new[]{-1,1})Do(7,()=>{int x=f*X(5.4),z=-p.y-X(1.2),h=X(7),d=Q<2?Even(Max(4,X(0.8))):Max(1,X(0.8)),b=Max(2,X(0.75));g.Box(x-b,0,z-b,x+b,b*2,z+b,S2);Kol(g,x-d/2,b*2,z-d/2,h,d,4,2);Figur(g,x,b*2+h,z+V(5,3,1,1),Max(V(30,15,7,4),X(2)),3,gld,gld);most=Max(most,b*2+h+X(3));});
  }
  void Mahnmal()
  {
   // the long side is the front: a flat attic over a ring of Doric columns, a hall open to the front
   var p=Anlage(24,15.4,5.8,0.96,1.3,12,8,2,2);Krepis(p,5,0.4,0.5);Kranz(p);int over=Last(p,15,1),t=Max(V(8,4,2,1),X(0.8)),x1=(int)Round(p.Ax(p.nf-2)+t/2.0),z0=(int)Round(p.Az(1)-t/2.0),z1=(int)Round(p.Az(p.ns-2)+t/2.0),y=p.y,ca=p.Y1+Drei(p.e,true)[0],top=rui>0.12?ca:p.Y2+Max(V(12,6,3,2),X(1.9)),hw=X(3.7);var c=new Zelle{x0=-x1,x1=x1,z0=z0,z1=z1,t=t,y=y,top=p.Y1+Drei(p.e,true)[0],h0=z0,h1=z1};
   Do(1,()=>{Shell(g,-x1,z0,x1,z1,y,top,t,S);if(Q<2)Quader(-x1,z0,x1,z1,y,top,V(12,6,0,0));int xi=x1*45/100;if(Q<2)foreach(int f in new[]{-1,1})for(int i=0;i<4;i++){int d=Max(4,Even((int)(p.d*0.8)));Kol(g,f*xi-d/2,y,z0+t+(z1-z0-2*t)*(i+1)/5-d/2,c.top-y,d,3,2);}});Do(4,()=>{g.Box(-hw,y,z0-1,hw,y+p.h,Q<2?z0+t+1:z0+1,Q<2?(byte)0:k4);});Do(5,()=>{int d=p.d;if(Q<3)foreach(int f in new[]{-1,1})Kol(g,f*hw/3-d/2,y,z0+(t-d)/2,p.h,d,2,2);if(rui>0.12)return;Band(g,-x1,z0,x1,z1,top-V(6,3,1,1),T,Q==0?new[]{1,2,3,4,5,3}:Q==1?new[]{1,2,2}:new[]{1});int n=12;if(Q<2)for(int s=0;s<4;s++){var w=Face(g,-x1,z0,x1,z1,s);int len=s%2==0?2*x1:z1-z0,k=s%2==0?n:8,yy=(p.Y2+top)/2,r=V(9,5,0,0);for(int i=0;i<k;i++){int cx=Edge(len,k,i)+len/k/2;for(int u=-r;u<r;u++)for(int v=-r;v<r;v++){double q=Sqrt(Sq(u+0.5)+Sq(v+0.5));if(q<r&&q>r*0.62&&Sin(Atan2(v,u)*11)>-0.5)w.Set(cx+u,yy+v,-1,k2);}}}});
   Do(2,()=>{if(rui>0.12||dachArt==2)return;g.Box(-x1+t,top-V(8,4,1,1),z0+t,x1-t,top-V(3,2,0,0),z1-t,R);for(int x=p.x0+p.r;x<p.x1-p.r;x++)for(int z=p.z0+p.r;z<p.z1-p.r;z++)if(x<-x1||x>=x1||z<z0||z>=z1)g.Box(x,p.Y2-V(4,2,1,1),z,x+1,p.Y2,z+1,T);});Decke1(p,c);most=Max(most,top+B(2));stein=gott==0;Kultbild(c,2,0.82);Verfall(p,c,over);Hain(p.x0,p.x1,-p.y-B(0.4));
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
  // ---- boxes ----
  sealed class Mass{public int wand=-1,x0,z0,x1,z1,th,skin,low,no;public int[]ys;public byte wall,wall2;public string use="",loft;public(int x0,int z0,int x1,int z1)?hole;public(int x0,int z0,int[,]lo,int[,]hi)?feld;public Mass hint,vorn,aus;public bool eins,ridgeX;public bool Auf=>loft=="o"||loft=="v";public bool hollow=true,flat=true,bare;public Func<int,int,int>roof;public int N=>ys.Length-1;public int Y0=>ys[0];public int Y1=>ys[ys.Length-1];public int Long(int s)=>s%2==0?x1-x0:z1-z0;public bool In(int x,int z)=>x>=x0+th&&z>=z0+th&&x<x1-th&&z<z1-th;}
  readonly List<Mass>all=new List<Mass>();
  bool bare0;int Slab=>V(4,2,1,1);int Wall0=>V(8,4,2,1);
  Pen Of(Mass m,int s)=>Face(g,m.x0,m.z0,m.x1,m.z1,s);
  void Spots(Pen w,int n,int y0,int y1,byte c,int sw,int h,double part,byte c2,byte c3){sw=Max(1,sw);h=Max(1,h);for(int j=0;y0+j*h<y1;j++)for(int i=-1;i*sw<n;i++){w.Where(0,0,out int wx,out int wz);double q=Hash01(i+wx,j,wz*3+11);if(q>part)continue;byte b=q<part/2?c2:c3;int x0=i*sw+(j&1)*sw/2;for(int x=Max(0,x0);x<Min(n,x0+sw);x++)for(int y=y0+j*h;y<Min(y1,y0+j*h+h);y++)if(w.Get(x,y,0)==c)w.Set(x,y,0,b);}}
  static int Edge(int n,int k,int i)=>2*i>k?n-Edge(n,k,k-i):2*i==k?n/2:(int)Round(i*n/(double)k);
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
  void Quader(Mass m,int y0,int y1,double high,bool voll)=>Do(3,()=>{if(Q>1)return;int h=Max(3,B(high)),l=2*h;for(int s=0;s<4;s++){var w=Of(m,s);int n=m.Long(s);for(int y=y0+h,i=0;y<y1;y+=h,i++)for(int x=0;x<n;x++)if(w.Get(x,y,0)==m.wall)w.Set(x,y,0,0);if(voll)for(int y=y0,i=0;y<y1;y+=h,i++)for(int x=n/2%l+(i%2==0?0:h)-l;x<n;x+=l)for(int yy=y;yy<Min(y1,y+h);yy++)if(x>0&&w.Get(x,yy,0)==m.wall)w.Set(x,yy,0,0);}});
  // ---- ancient temples: steps, columns, what they carry, gables, roofs of tiles ----
  sealed class Tpl{public int x0,z0,x1,z1,y,h,d,e,nf,ns,o,sh,r;public int[]xs,zs;public int Lx=>x1-x0;public int Lz=>z1-z0;public int Y1=>y+h;public int Y2=>y+h+e;public double Ax(double i)=>Mid(xs,i,d);public double Az(double i)=>Mid(zs,i,d);static double Mid(int[]p,double i,int d){int k=Min(p.Length-2,Max(0,(int)i));return p[k]+(p[k+1]-p[k])*(i-k)+d/2.0;}}
  sealed class Zelle{public int x0,z0,x1,z1,t,h0,h1,y,top;}
  double archa,rui;int farbe,friesArt,giebelArt,dachArt,dachrand,gott,ordW,schW;byte rot,blau,gld;
  static int Even(int v)=>v+(v&1);
  static int[]Spots(int len,int n,int d){if(n<=1)return new[]{(len-d)/2};var r=new int[n];for(int i=0;i<(n+1)/2;i++){r[i]=(int)Round(i*(len-d)/(double)(n-1));r[n-1-i]=len-d-r[i];}if((n&1)==1)r[n/2]=(len-d)/2;return r;}
  Tpl Anlage(double w,double l,double h,double d,double e,int nf,int ns,int o,int sh,double z=0)
  {
   var p=new Tpl();int f=a["front"],s=a["side"];if(f>1){w*=(f-0.6)/(nf-0.6);nf=f;}if(s>1){l*=(s-0.6)/(ns-0.6);ns=s;}p.o=ordW>0?ordW:o;p.sh=schW>0?schW:sh;if(p.o!=o)d*=new[]{0,1.05,1.15,0.86,0.82,0.82}[p.o]/new[]{0,1.05,1.15,0.86,0.82,0.82}[o];
   int W0=Even(Max(V(40,20,10,6),X(w))),L0=Even(Max(V(40,20,10,6),X(l)));p.x0=-W0/2;p.x1=W0/2;p.z0=X(z);p.z1=p.z0+L0;p.h=Max(V(24,12,6,4),(int)Round(h*kx*ky*U));double dd=d*kx*U;p.d=Q<2?2*Max(1,(int)Round(dd/2)):Max(Q==2?2:1,(int)Round(dd));p.e=Max(V(8,5,3,2),(int)Round(e*kx*U));p.r=p.d>=8?V(3,2,1,0):V(2,1,1,0);
   nf=Min(nf,1+Max(1,(int)((W0-2*p.r-p.d)/(p.d*1.6+0.4))));ns=Min(ns,1+Max(1,(int)((L0-2*p.r-p.d)/(p.d*1.6+0.4))));p.nf=nf;p.ns=ns;p.xs=Array.ConvertAll(Spots(W0-2*p.r,nf,p.d),v=>p.x0+p.r+v);p.zs=Array.ConvertAll(Spots(L0-2*p.r,ns,p.d),v=>p.z0+p.r+v);return p;
  }
  // ---- what it stands on ----
  void Krepis(Tpl p,int n,double high=0.36,double deep=0.38)
  {
   int m=a["foot"];if(m==1)n=1;else if(m==2)n=3;else if(m==3)n=7;else if(m==4){Podium(p,2.2);return;}else if(m==5){n=16;high=0.42;deep=0.34;}
   int s=Max(1,(int)Round(high*Min(1.2,Max(0.6,kx))*U)),t=Max(1,(int)Round(deep*Min(1.2,Max(0.6,kx))*U));p.y=n*s;Do(1,()=>{for(int i=0;i<n;i++)Stufe(p.x0,p.z0,p.x1,p.z1,(n-1-i)*t,i*s,s,t+V(6,3,2,1),i==n-1?T:S2);{int bi=Q>2?0:p.r+p.d;Boden1(p.x0+bi,p.z0+bi,p.x1-bi,p.z1-bi,p.y);if(bi>0)Shell(g,p.x0,p.z0,p.x1,p.z1,p.y-V(4,2,1,1),p.y,bi,T);}});
   // half steps in the middle where the steps are too high for a foot
   if(Q==0&&s>9)Do(5,()=>{int hw=Min(p.Lx/4,B(1.6));for(int i=0;i<n;i++)g.Box(-hw,i*s,p.z0-(n-1-i)*t-Min(t,s)/2-2,hw,i*s+s/2,p.z0-(n-1-i)*t,S2);});
  }
  void Stufe(int x0,int z0,int x1,int z1,int o,int y,int h,int t,byte c){x0-=o;z0-=o;x1+=o;z1+=o;if(x1-x0<=2*t||z1-z0<=2*t)g.Box(x0,y,z0,x1,y+h,z1,c);else Shell(g,x0,z0,x1,z1,y,y+h,t,c);if(Q>0)return;byte f=Like(c);for(int s=0;s<4;s++){var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0,k=Max(1,n/B(1.3));for(int i=1;i<k;i++)w.Box(Edge(n,k,i)+(y/Max(1,h)%2)*6,y,0,Edge(n,k,i)+(y/Max(1,h)%2)*6+1,y+h,1,f);}}
  void Boden1(int x0,int z0,int x1,int z1,int y){int th=V(4,2,1,1);g.Box(x0,y-th,z0,x1,y,z1,P);if(Q>1)return;int k=B(1);byte f=Like(P);for(int x=x0;x<x1;x++)for(int z=z0;z<z1;z++){int u=Mod(x-(x0+x1)/2,k),v=Mod(z-z0,k);if(u==0||v==0)g.Set(x,y-1,z,f);}}
  void Podium(Tpl p,double high,double wide=0)
  {
   int h=Max(V(6,3,2,1),(int)Round(high*Min(1.2,Max(0.6,kx))*U)),o=V(5,3,1,1);p.y=h;Do(1,()=>{Shell(g,p.x0-o,p.z0-o,p.x1+o,p.z1+o,0,h,V(10,5,2,1),S2);int hs=V(5,3,1,1);for(int i=0;i<hs;i++){Shell(g,p.x0-o-hs+i,p.z0-o-hs+i,p.x1+o+hs-i,p.z1+o+hs-i,i,i+1,hs+1,T);Shell(g,p.x0-o-i,p.z0-o-i,p.x1+o+i,p.z1+o+i,h-hs+i,h-hs+i+1,i+V(3,2,1,1),T);}if(Q<2)Quader(p.x0-o,p.z0-o,p.x1+o,p.z1+o,hs,h-hs,V(9,5,0,0));Boden1(p.x0-o,p.z0-o,p.x1+o,p.z1+o,h);});
   int rise=V(4,4,2,1),run=V(5,5,2,1),k=Max(1,(int)Ceiling(h/(double)rise)),cw=V(14,7,3,1),hw=wide>0?X(wide)/2:p.x1-cw+o;Do(5,()=>{int z=p.z0-o;for(int i=1;i<k;i++)g.Box(-hw,0,z-i*run,hw,h-(int)Round(i*h/(double)k),z-(i-1)*run,S2);int len=(k-1)*run+V(6,3,1,0);foreach(int x in new[]{-hw-cw,hw}){g.Box(x,0,z-len,x+cw,h,z,S2);g.Box(x-V(1,1,0,0),h-V(4,2,1,1),z-len-V(1,1,0,0),x+cw+V(1,1,0,0),h,z,T);if(dachrand>1&&Q<3&&h>B(1))Dreifuss(g,x+cw/2,h,z-len+cw/2,B(1.1));}});
  }
  void Quader(int x0,int z0,int x1,int z1,int y0,int y1,int rh)
  {
   if(Q>1||rh<2)return;for(int s=0;s<4;s++){var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0,bw=rh*5/2;for(int x=0;x<n;x++)for(int y=y0;y<y1;y++){byte b=w.Get(x,y,0);if(b!=S&&b!=S2)continue;int r=(y-y0)/rh,q=x+(r&1)*bw/2;if(y>y0&&(y-y0)%rh==0||q%bw==0)w.Set(x,y,0,Like(b));else if(Hash01(q/bw,r,seed+5)<0.12)w.Set(x,y,0,Like(b,1));}}
  }
  // ---- columns ----
  int CapD(int d)=>d>=14?d/2:d>=8?Max(4,d/2):d>=5?3:d>=3?2:1;
  void Dorier(List<Kz>m,int h,int d,int shaft)
  {
   double top=0.82-0.16*archa,bulge=0.03+0.05*archa,R0=d/2.0+(d>=12?0.4:d>=8?0.3:0.1);int hc=Min(CapD(d),h/3),hs=h-hc,ab=hc>=6?hc/2:hc>=3?Max(1,hc/3):1,ech=hc-ab,aw=d+2*Max(1,(int)Round(d*(0.1+0.1*archa))),o=(aw-d)/2;bool flute=shaft==2&&d>=8;
   for(int i=0;i<aw;i++)for(int j=0;j<aw;j++)
    {
     double u=i+0.5-aw/2.0,v=j+0.5-aw/2.0,r=Sqrt(u*u+v*v);int k=(int)Floor(Min(Abs(u),Abs(v))),run=0;byte c=0;for(int y=0;y<=h;y++)
     {
      byte e=0;if(y<hs){double t=y/(double)Max(1,hs),rr=R0-(d>=8?Round(2*Max(0,R0*(1-top)*t-bulge*d*Sin(PI*t)))/2:Max(0,R0*(1-top)*t));if(r<=rr){bool edge=r>rr-1;e=edge&&(k&1)==1&&shaft==2&&y<hs-1?flute?(byte)0:d>=5?k4:k1:k1;if(shaft==3&&edge&&y<hs/3)e=rot;if(shaft==4&&edge)e=Wave((u+30)*0.3,y*0.16+v*0.2,31)>0.55?k3:k1;if(d>=8&&y>hs-4&&y<hs-1&&edge&&farbe>0)e=rot;}}
      else if(y<hs+ech){double t=(y-hs+0.6)/ech,rr=R0*top+(aw/2.0-0.2-R0*top)*(archa>0.5?Sqrt(t):t);if(r<=rr)e=y==hs&&ech>2?k3:k1;}
      else if(y<h)e=k2;if(e!=c){if(c!=0)m.Add(new Kz{X0=i-o,Y0=run,Z0=j-o,X1=i-o+1,Y1=y,Z1=j-o+1,C=c});run=y;c=e;}
     }
    }
  }
  void Kol(Pen q,int x,int y,int z,int h,int d,int o,int shaft,int clip=9999,bool based=true)
  {
   if(o!=2||d<4){Saeule(q,x,y,z,h,d,o,shaft>2?2:shaft,clip,based&&o!=2);return;}
   string key="D"+h+" "+d+" "+shaft;if(!gemacht.TryGetValue(key,out var m)){gemacht[key]=m=new List<Kz>();Dorier(m,h,d,shaft);}foreach(var b in m){int z1=Min(z+b.Z1,clip);if(z+b.Z0<z1)q.Box(x+b.X0,y+b.Y0,z+b.Z0,x+b.X1,y+b.Y1,z1,b.C);}
  }
  double Rest(int i,int j){if(rui<=0)return 1;double v=Hash01(i*7+3,j*13+5,seed+41),w=1-rui;if(v<w)return 1;double t=Hash01(i+60,j,seed+43);return t<0.4?0.02+t*0.3:0.12+0.75*t;}
  void Stumpf(int x,int y,int z,int h,int d,int o,int shaft,double rest){Kol(g,x,y,z,h,d,o,shaft);int cut=Max(1,(int)(h*rest)),e=d/2+2;for(int u=x-e;u<x+d+e;u++)for(int v=z-e;v<z+d+e;v++)g.Box(u,y+cut+(int)(Wave(u/3.0,v/3.0,47)*V(7,4,2,1)),v,u+1,y+h,v+1,0);}
  void Eine(Tpl p,int i,int j,int o=0)
  {
   double q=Rest(i,j);if(q>=1){Kol(g,p.xs[i],p.y,p.zs[j],p.h,p.d,o>0?o:p.o,p.sh);return;}Stumpf(p.xs[i],p.y,p.zs[j],p.h,p.d,o>0?o:p.o,p.sh,q);
   int cnt=1+(int)(Hash01(i,j,seed+51)*3);for(int k=0;k<cnt;k++){double an=Hash01(i*3+k,j,seed+53)*2*PI,far=p.d*(1.6+1.8*Hash01(i,j*3+k,seed+54)),cx=p.xs[i]+p.d/2.0+Sin(an)*far,cz=p.zs[j]+p.d/2.0+Cos(an)*far,r=p.d*0.46,l=p.d*(0.35+0.3*Hash01(k,i,seed+55)),ad=Hash01(k,j,seed+56)*PI;bool on=cx>p.x0+l+r&&cx<p.x1-l-r&&cz>p.z0+l+r&&cz<p.z1-l-r;if(!on&&cx>p.x0-r-l-p.y&&cx<p.x1+r+l+p.y&&cz>p.z0-r-l-p.y&&cz<p.z1+r+l+p.y){if(cx<p.x0+l+r||cx>p.x1-l-r)cx+=Sign(cx)*(p.y+r+l);else cz+=(cz<(p.z0+p.z1)/2?-1:1)*(p.y+r+l);on=false;}int y=on?p.y:0;if(Q<3)Rod(g,cx-Cos(ad)*l,y+r,cz-Sin(ad)*l,cx+Cos(ad)*l,y+r,cz+Sin(ad)*l,r,r,T,true);}
  }
  void Kranz(Tpl p,int rows=1,int front=1,int back=1,Func<int,int,bool>weg=null)=>Do(5,()=>{for(int i=0;i<p.nf;i++)for(int j=0;j<p.ns;j++){bool on=Min(i,p.nf-1-i)<rows||j<front||p.ns-1-j<back;if(on&&(weg==null||!weg(i,j)))Eine(p,i,j);}});
  // ---- what the columns carry ----
  static int[]Drei(int e,bool dor){int c=Max(1,(int)Round(e*(dor?0.24:0.36))),f=Max(1,(int)Round(e*(dor?0.38:0.3)));if(e<3){f=0;c=1;}return new[]{Max(1,e-c-f),f,c};}
  static readonly string[]Bild={
   ".....##......|.....##...#..|....####..#..|..#######.#..|.###.####.#..|.###.###.##..|.###.###..#..|..#..###..#..|....#####.#..|....##.##.#..|...##...#.#..|...#....##...|..##.....##..","......##.....|......##..##.|.....####.###|..#..###.####|.##..########|#.#########..|#.#########..|..#########..|..##.....##..|..#.#....#.#.|.#...#..#...#|.#...#..#...#|##..##.##..##",
   "..##.........|..##...#.....|.####.##.....|#.######.....|..###........|..##########.|...##########|...#########.#|...###...###.|...#.#...#.#.|..#..#..#..#.|..#..#..#..#.|.##.##.##.##.","..##.....##..|..##.....##..|...##...##...|..#########..|.####.#.####.|.###..#..###.|.###.....###.|..###...###..|..####.####..|..#..#.#..#..|.##..#.#..##.|.#...#.#...#.|##..##.##..##",
   "......#......|.....###.....|#.....#.....#|##..#####..##|###.#####.###|####.###.####|.###.###.###.|..##.###.##..|.....###.....|....#####....|....#####....|...#######...|...#######...","....##.......|....##.......|...####......|..######.....|..##.####....|..##..####...|.....######..|.....#######.|......##..##.|......##...#.|......##...#.|.....###...#.|.....####..##"};
  static readonly string[]Bildlein={"..##...|..##..#|.####.#|#####.#|#.##..#|..##..#|.#..#.#|.#..#..",".....##|..#..##|.######|#######|#.####.|.#.#.#.|.#.#.#.|#..#..#","..#.#..|.##.##.|.#####.|##.#.##|.##.##.|.#...#.|.#...#.|##...##"};
  void Relief(Pen q,int x,int y,int z,int w,int h,int no,byte c){var b=(w>=13&&h>=12?Bild[no%Bild.Length]:w>=6&&h>=7?Bildlein[no%Bildlein.Length]:"").Split('|');if(b.Length<2){if(w>2&&h>2&&Q<2)q.Box(x+w/2-1,y+1,z-1,x+w/2+1,y+h-1,z,c);return;}int bw=b[0].Length,bh=b.Length,m=Max(1,Min(w/bw,h/bh)),a0=x+(w-bw*m)/2;bool flip=(no/7&1)==1;for(int r=0;r<bh;r++)for(int i=0;i<Min(bw,b[r].Length);i++)if(b[r][i]=='#'){int u=flip?bw-1-i:i,yy=y+(bh-1-r)*m;q.Box(a0+u*m,yy,z-m,a0+u*m+m,Min(yy+m,y+h),z,c);}}
  int Last(int x0,int z0,int x1,int z1,int y,int e,int o,int th,double[]ax,double[]az,int mask=15,int fries=-1)
  {
   bool dor=o==2;if(fries<0)fries=friesArt;var h=Drei(e,dor);int ha=h[0],hf=h[1],hg=h[2],over=dor?V(Min(7,hg+1),Min(4,hg+1),Min(2,hg),1):0;if(!dor){var s1=Sims1(hg,Max(3,o));over=s1.Count==0?1:s1[s1.Count-1].P;}
   Do(5,()=>
   {
    byte tg=farbe==1?blau:farbe==2?gld:k2,bg=farbe==1?rot:k1;Shell(g,x0,z0,x1,z1,y,y+ha+hf,th,T);Shell(g,x0,z0,x1,z1,y+ha+hf,y+e,th+V(2,1,0,0),T);
    for(int s=0;s<4;s++)
    {
     if((mask>>s&1)==0)continue;var q=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0;bool l1=(mask>>((s+1)&3)&1)!=0,r1=(mask>>((s+3)&3)&1)!=0;
     if(!dor)
     {
      var rows=new List<Lz>();int k=ha>=7?3:ha>=4?2:1;for(int i=0;i<ha;i++){int step=i==ha-1?k:i*k/ha;rows.Add(new Lz(ha<3?0:step,i==ha-1?k2:k1));}for(int i=0;i<hf;i++)rows.Add(new Lz(0,farbe==1?blau:k1));rows.AddRange(Sims1(hg,Max(3,o)));Krone(q,0,n,y,rows,1,l1,r1);
      if(fries==5&&hf>=7){int bw=hf>=13?16:9;for(int x=(n%bw)/2;x+bw<=n;x+=bw)Relief(q,x,y+ha,0,bw,hf,(int)(Hash01(x,s,seed)*40),k2);}else Schmuck(n,y+ha,hf,fries==2&&s!=0?1:fries>4?5:fries,wort,0,(x,j,a0,c)=>{if(a0>0)q.Box(x,j,-a0,x+1,j+1,0,c);else q.Set(x,j,0,c);});continue;
     }
     // the Doric beam: a band on top, a triglyph over every column and between two of them
     var at=(s%2==0?ax:az)??new double[0];double bay=at.Length>1?(at[at.Length-1]-at[0])/(at.Length-1):n;int tw=Max(1,(int)Round(bay*0.2));if(Q<2&&tw<5)tw=Min(5,Max(3,tw));if(tw%3==1&&tw>4)tw++;var c0=new List<double>{tw/2.0};int per=bay>hf*5.2?3:2;for(int i=0;i+1<at.Length;i++){double p=i==0?tw/2.0:at[i],p2=i+2==at.Length?n-tw/2.0:at[i+1];for(int k=1;k<=per;k++)c0.Add(p+(p2-p)*k/per);}if(at.Length<2){int k=Max(1,(int)Round(n/Max(3,hf*2.6)));for(int i=1;i<=k;i++)c0.Add(tw/2.0+(n-tw)*i/(double)k);}
     int band=Q<2&&ha>3?1:0;q.Box(l1?-band:0,y+ha-1,-band,n+(r1?band:0),y+ha,1,farbe==1?rot:k2);if(hf>0)q.Box(0,y+ha,0,n,y+ha+hf,1,bg);int last=-1,no=0;foreach(double c in c0)
     {
      int a0=(int)Round(c-tw/2.0),y1=y+ha,y2=y1+hf;if(hf>0)
      {
       if(Q>1)q.Box(a0,y1,0,a0+tw,y2,1,farbe>0?tg:k3);
       else{int b=Max(1,(tw-2)/3),gr=(tw-3*b)/2;q.Box(a0,y1,0,a0+tw,y2,1,farbe==1?blau:k4);for(int i=0;i<3;i++)q.Box(a0+i*(b+gr)+(i==2?tw-3*b-2*gr:0),y1,-1,a0+i*(b+gr)+b+(i==2?tw-3*b-2*gr:0),y2,0,tg);q.Box(a0,y2-1,-1,a0+tw,y2,0,tg);if(ha>4){q.Box(a0,y1-2,-1,a0+tw,y1-1,0,farbe==1?blau:k2);if(Q==0)for(int i=0;i<tw;i+=2)q.Set(a0+i,y1-3,-1,k2);}}
       if(last>=0&&a0-last>2&&fries!=1)Relief(q,last,y1,0,a0-last,hf-(Q<2?1:0),(int)(Hash01(no,s,seed+3)*60),k2);
      }
      // flat blocks hang under the cornice over every triglyph and between two of them
      if(Q<2&&hg>2){int bl=over-1;q.Box(a0,y2+1,-bl,a0+tw,y2+2,0,farbe==1?blau:k3);if(last>=0){int m0=(last+a0)/2-tw/2;q.Box(m0,y2+1,-bl,m0+tw,y2+2,0,farbe==1?blau:k3);}}last=a0+tw;no++;
     }
     for(int i=0;i<hg;i++){int p=Q>1?Min(over,i+1):i==0?1:i==1&&hg>2?0:i==hg-1?over:over-1;if(p>0)q.Box(l1?-p:0,y+ha+hf+i,-p,n+(r1?p:0),y+ha+hf+i+1,1,i==hg-1?k2:k1);}
    }
   });return over;
  }
  double[]Achsen(int[]p,int from,int d)=>Array.ConvertAll(p,v=>v-from+d/2.0);
  int Last(Tpl p,int mask=15,int fries=-1)=>Last(p.x0+p.r,p.z0+p.r,p.x1-p.r,p.z1-p.r,p.Y1,p.e,p.o,p.d,Achsen(p.xs,p.x0+p.r,p.d),Achsen(p.zs,p.z0+p.r,p.d),mask,fries);
  // ---- the roof ----
  int Ziegeldach(int x0,int z0,int x1,int z1,int y,double pitch,bool quer=false,bool walm=false)
  {
   int w=quer?z1-z0:x1-x0,l=quer?x1-x0:z1-z0;int Ho(int e)=>(int)((e+0.5)*pitch);int peak=y+Ho((w-1)/2)+2;if(rui>0.12||dachArt==2)return y;Do(2,()=>
   {
    var q=quer?g.At(x0,0,z1,1):g.At(x0,0,z0);int th=V(4,2,1,1),p=V(10,5,4,3),row=V(12,6,4,3),si=V(4,2,1,1);for(int u=0;u<w;u++)for(int v=0;v<l;v++)
     {
      int e=Min(u,w-1-u),f=Min(v,l-1-v);if(walm)e=Min(e,f);if(rui>0&&Wave(u/(2.6*U),v/(2.6*U),71)<rui*3.6)continue;int m=Mod((walm&&f<Min(u,w-1-u)?u-w/2:v-l/2)+p/2,p);bool rib=m==p/2||Q==0&&m==p/2-1,first=!walm&&f<si,top=e>=(w-1)/2-V(1,0,0,0)&&!walm;int hh=y+Ho(e),up=first?V(2,1,0,0):top?V(2,1,1,0):rib&&Q<3?1:0;double t=Hash01(v/p,e/row+(u<w/2?0:50),seed+8);byte c=first?T:top||rib&&Q<2?R:e%row==0&&Q<2?R2:t<0.14?R2:R;q.Box(u,hh-th,v,u+1,hh+1+up,v+1,c);if(first&&Q<2)q.Set(u,hh-th,v,k3);
      if(e==0&&rib&&f>=si&&dachrand!=1&&Q<3)q.Box(u,hh,v,u+1,hh+V(6,3,2,0),v+1,farbe>0?(m&1)==0&&Q==0?rot:gld:k2);
     }
   });most=Max(most,peak+B(3));return peak;
  }
  void Giebelfeld(int x0,int z0,int x1,int z1,int y,int over,double pitch,int s,int art)
  {
   if(rui>0.12)return;Do(5,()=>
   {
    var w=Face(g,x0,z0,x1,z1,s);int n=s%2==0?x1-x0:z1-z0,th=V(4,2,1,1),gh=V(3,2,1,0),rec=V(3,2,0,0),tt=V(5,3,1,1);int Ho(int x)=>(int)((Min(x,n-1-x)+over+0.5)*pitch);for(int x=-over;x<n+over;x++){int h=Ho(x);if(x>=0&&x<n&&h>th)w.Box(x,y,rec,x+1,y+h-th+1,rec+tt,farbe==1?(art==2?rot:blau):S);if(gh>0&&h-th>0)w.Box(x,Max(y,y+h-th-gh+1),-over+V(2,1,0,0),x+1,y+h-th+1,rec+1,T);}
    int top=Ho(n/2)-th-gh;if(art==0||top<V(8,5,3,99))return;if(art==2){int st=V(12,7,4,0);for(int i=0;i*st<n/2;i++)foreach(int f in i==0?new[]{1}:new[]{-1,1}){int x=n/2+f*i*st,hh=Ho(x+f*st/3)-th-gh;if(hh<V(7,4,2,0)){if(hh>V(4,2,9,9)&&Q==0)Liegend(w,x,y,rec,hh,f);continue;}Figur(w,x,y,rec,Min(hh,V(36,18,9,0)),i==0?2:new[]{0,3,0,2}[(i+(f>0?1:0))%4],T,farbe>0&&Q<2?gld:T);}return;}
    double r=Min(top*0.4,B(1.5)),cy=y+top*0.44;for(int x=(int)(n/2-r*2.6);x<=n/2+r*2.6;x++)for(int yy=y;yy<y+top;yy++){double u=x+0.5-n/2.0,v=yy+0.5-cy,q=Sqrt(u*u+v*v);bool on=art==3?q<r&&q>r*0.62&&Sin(Atan2(v,u)*12)>-0.6||q<r*0.3:q<r*0.62||q<r&&q>r*0.8;if(art==1&&Abs(u)>r)on=Abs(v+r*0.2-Sin((Abs(u)-r)/r*4)*r*0.2)<Max(0.6,r*0.13);if(on&&yy<y+Ho(x)-th-gh)w.Box(x,yy,rec-V(2,1,1,1),x+1,yy+1,rec,farbe>0?gld:k2);}
   });
  }
  int Dach1(Tpl p,int over,double pitch,int figFront,int figBack,int rand)
  {
   pitch*=a["pitch"]/100.0;int x0=p.x0+p.r,z0=p.z0+p.r,x1=p.x1-p.r,z1=p.z1-p.r;if(giebelArt>0){figFront=giebelArt-1;figBack=Min(figBack,figFront);}if(dachArt==2)return p.Y2;int top=Ziegeldach(x0-over,z0-over,x1+over,z1+over,p.Y2,pitch,false,dachArt==3);if(dachArt==3)return top;Giebelfeld(x0,z0,x1,z1,p.Y2,over,pitch,0,figFront);Giebelfeld(x0,z0,x1,z1,p.Y2,over,pitch,2,figBack);if(dachrand>0)rand=dachrand-1;if(rand>0&&rui<=0.12)for(int s=0;s<4;s+=2)Firstzier(x0,z0,x1,z1,over,top,p.Y2,s,rand,Max(V(12,6,3,2),Min(p.h/5,p.Lx/11)));return top;
  }
  void Firstzier(int x0,int z0,int x1,int z1,int over,int top,int y,int s,int art,int h)=>Do(8,()=>{var w=Face(g,x0-over,z0-over,x1+over,z1+over,s);int n=(s%2==0?x1-x0:z1-z0)+2*over;foreach(int k in new[]{0,-1,1}){int x=n/2+k*(n/2-Max(1,h/4)),z=V(4,2,1,1),yy=top+V(6,3,2,1);while(yy>y&&w.Get(x,yy-1,z)==0)yy--;int hh=k==0?h*5/4:h,pl=art==3?hh*3/10+1:Max(1,h/6);w.Box(x-pl,yy-1,0,x+pl,yy+V(2,1,0,0),art==3?Max(2,h/5+hh*3/10+1):Max(2,h/3),T);yy+=V(2,1,0,0);if(art==1)Palmette(w,x,yy,0,hh);else if(art==2)Figur(w,x,yy,Max(1,(int)(hh/32.0*9)),hh,k==0?3:2,farbe>0?gld:T,Q<2||farbe>0?gld:T);else if(art==3)Dreifuss(w,x,yy,Max(1,h/5),hh);else Adler(w,x,yy,Max(1,h/5),hh*3/4);}});
  // ---- the hall of the god ----
  Zelle Naos(Tpl p,double ix,double vz,double hz,double pro,double opi,int nv,int nh,int inOrder=0,double tk=0.62,bool tuer=true)
  {
   double lim=(p.ns-1)*0.27;vz=Min(vz,lim);hz=Min(hz,lim);ix=Min(ix,(p.nf-1)*0.3);double kurz=Min(1,(p.Az(p.ns-1-hz)-p.Az(vz))/(2.2*U*kx+X(pro+opi)*1.5));pro*=kurz;opi*=kurz;int t=Max(V(6,3,2,1),X(tk)),x0=(int)Round(p.Ax(ix)-t/2.0),x1=-x0,z0=(int)Round(p.Az(vz)),z1=(int)Round(p.Az(p.ns-1-hz)),ha=Drei(p.e,p.o==2)[0],hh=p.h+ha,y=p.y;var c=new Zelle{x0=x0,z0=z0,x1=x1,z1=z1,t=t,y=y,top=y+hh};int dv=pro>0?X(pro):0,dh=opi>0?X(opi):0;c.h0=z0+dv;c.h1=z1-dh;int o=inOrder>0?inOrder:p.o,d=Max(1,(int)Round(p.d*0.86));if(Q<2)d=Even(d);int hc=p.h;
   Do(1,()=>{g.Box(x0,y,z0,x0+t,y+hh,z1,S);g.Box(x1-t,y,z0,x1,y+hh,z1,S);g.Box(x0,y,c.h0,x1,y+hh,c.h0+t,S);g.Box(x0,y,c.h1-t,x1,y+hh,c.h1,S);if(Q<2){int or=V(20,10,0,0);Quader(x0,z0,x1,z1,y+or,y+hh,V(9,5,0,0));foreach(int s in new[]{1,3}){var w=Face(g,x0,z0,x1,z1,s);w.Box(0,y,-V(1,1,0,0),z1-z0,y+V(3,2,0,0),0,T);}}});
   Do(5,()=>{foreach(int s in new[]{0,2}){int dp=s==0?dv:dh,cnt=s==0?nv:nh;if(dp<=0)continue;var w=Face(g,x0,z0,x1,z1,s);int n=x1-x0,e=V(2,1,0,0),cap=V(5,3,1,1);foreach(int x in new[]{0,n-t}){w.Box(x-e,y,-e,x+t+e,y+V(4,2,0,0),t+e,T);w.Box(x-e,y+hc-cap,-e,x+t+e,y+hc,t+e,T);w.Box(x,y,0,x+t,y+hh,Max(1,t/3),T);}int fr=n-2*t;if(cnt>0){for(int i=0;i<cnt;i++){int cx=t+(int)Round(fr*(i+1.0)/(cnt+1))-d/2;Kol(w,cx,y,0,hc,d,o,p.sh);}w.Box(0,y+hc,0,n,y+hh,d,T);}else if(cnt<0){int k=-cnt,dz=Max(d+V(8,4,1,1),X(1.7)),a0=(t-d)/2;for(int i=0;i<k;i++)Kol(w,a0+(int)Round(i*(n-2*a0-d)/(double)(k-1)),y,-dz,hc,d,o,p.sh);w.Box(a0,y+hc,-dz,n-a0,y+hh,-dz+d,T);foreach(int x in new[]{a0,n-a0-d})w.Box(x,y+hc,-dz,x+d,y+hh,0,T);}}});
   if(tuer)Tor1(c,0,p.h);return c;
  }
  void Tor1(Zelle c,int s,int h,double frac=0.72,int dx=0,double breit=0.46)
  {
   Do(4,()=>
   {
    int hh=Max(V(34,17,8,4),(int)(h*frac)),wd=Even(Max(V(16,8,3,1),(int)(hh*breit))),room=c.x1-c.x0-2*c.t;if(Q>1)wd=Max(1,wd-(wd&1));wd=Min(wd,room-V(8,4,2,1));if(wd<1)return;var w=s==0?g.At(dx,0,c.h0):g.At(dx,0,c.h1,2);int a0=-wd/2,a1=a0+wd,y=c.y,f=V(4,2,1,0);if(Q>1){if(f>0){w.Box(a0-f,y,-0,a1+f,y+hh+f,1,T);}w.Box(a0,y,0,a1,y+hh,rui>0.1?c.t:1,rui>0.1?(byte)0:W);return;}
    for(int i=0;i<f;i++){int o=1+(f-i)/2;w.Box(a0-f+i,y,-(i<1?2:1),a1+f-i,y+hh+f-i,0,i==1?k3:T);}w.Box(a0-f-3,y+hh+f,-2,a1+f+3,y+hh+f+V(3,2,0,0),1,T);w.Box(a0-f-5,y+hh+f+V(3,2,0,0),-4,a1+f+5,y+hh+f+V(5,3,0,0),1,T);w.Box(a0,y,-2,a1,y+hh,c.t,0);if(rui>0.1)return;
    bool auf=doorsOpen;int lf=wd/2,tk=V(2,1,1,1);void Blatt(Pen b){b.Box(0,y,0,lf,y+hh,tk,W);if(Q==0){for(int k=0;k<4;k++){int ya=y+3+k*(hh-4)/4,yb=ya+(hh-4)/4-3;b.Box(3,ya,-1,lf-2,yb,0,W2);b.Box(4,ya+1,-1,lf-3,yb-1,0,W);foreach(int xx in new[]{1,lf-1})b.Set(xx,ya,-1,gld);}}}if(auf){Blatt(w.At(a0,0,c.t,3));Blatt(w.At(a1,0,c.t,1).Mirror());}else{Blatt(w.At(a0,0,c.t/2));Blatt(w.At(a1,0,c.t/2,0,true));}
   });
  }
  void Decke1(Tpl p,Zelle c,bool offen=false)
  {
   if(Q>1||rui>0.1||dachArt==2)return;var h=Drei(p.e,p.o==2);int y=p.Y1+h[0],th=V(5,3,0,0);Do(6,()=>
   {
    int k=Max(V(12,6,0,0),X(0.85)),i0=p.x0+p.r+p.d,j0=p.z0+p.r+p.d;for(int x=i0;x<p.x1-p.r-p.d;x++)for(int z=j0;z<p.z1-p.r-p.d;z++)
     {
      if(g.Get(x,y,z)!=0)continue;bool inn=c!=null&&x>=c.x0+c.t&&x<c.x1-c.t&&z>=c.h0+c.t&&z<c.h1-c.t;if(inn&&offen)continue;int u=Mod(x+k/2,k),v=Mod(z-(p.z0+p.z1)/2+k/2,k),e=Min(Min(u,k-1-u),Min(v,k-1-v));byte ba=inn?W:T;if(e<V(2,1,0,0))g.Box(x,y,z,x+1,y+th,z+1,ba);else g.Box(x,y+th-V(2,1,0,0)-(e<V(4,2,0,0)?1:0),z,x+1,y+th,z+1,e>=k/2-1?gld:inn&&farbe==0?W2:blau);
     }
   });
  }
  // ---- what stands in and on ancient temples: gods, maidens, giants, tripods, altars; halls inside; round temples ----
  void Palmette(Pen q,int x,int y,int z,int h){byte c=farbe==2?gld:k2,d=farbe==1?rot:k3;if(h<8){q.Box(x-1,y,z,x+1,y+h,z+1,c);if(h>2)q.Box(x-2,y+1,z,x+2,y+h-1,z+1,c);if(h>5){q.Box(x-3,y+2,z,x+3,y+h-2,z+1,c);q.Box(x-1,y+1,z,x+1,y+3,z+1,d);}return;}double k=h/16.0;int t=Max(1,(int)Round(3*k));q.Fill(x-8*k,y,z,x+8*k,y+h,z+t,(a0,b0,c0)=>{double u=(a0-x)/k,v=(b0-y)/k-4,r=Sqrt(u*u+v*v),an=Atan2(u,v);if(v<-1.2)return Abs(u)<(v<-2.4?5:2.6)?c:0;if(r<2.2)return d;double n=an/0.52,f=Abs(n-Round(n)),lim=12-Abs(Round(n))*1.7;if(Abs(an)>1.95||r>lim)return 0;return f<0.34?c:r<lim*0.74?d:0;});}
  void Dreifuss(Pen q,int x,int y,int z,int h){byte c=farbe==0?M:gld;if(h<6){q.Box(x-1,y,z-1,x+1,y+Max(1,h-1),z+1,c);if(h>2)q.Box(x-2,y+h-2,z-1,x+2,y+h-1,z+1,c);return;}double k=h/20.0;for(int i=0;i<3;i++){double an=i*2*PI/3+PI;Rod(q,x+Sin(an)*5*k,y,z-Cos(an)*5*k,x+Sin(an)*4*k,y+13*k,z-Cos(an)*4*k,Max(0.5,0.7*k),Max(0.5,0.6*k),c);}Lathe(q,x,z,new[]{y+10*k,1.5*k,y+11*k,4*k,y+13*k,5.4*k,y+14.6*k,5.8*k},c);foreach(int s in new[]{-1,1})q.Fill(x+s*4.4*k-2.4*k,y+14*k,z-0.6*k,x+s*4.4*k+2.4*k,y+20*k,z+0.6*k,(a0,b0,c0)=>{double r=Sqrt(Sq(a0-x-s*4.4*k)+Sq(b0-y-17*k));return r<2.6*k&&r>1.3*k?c:0;});}
  void Adler(Pen q,int x,int y,int z,int h){byte c=farbe==0?M:gld,d=Like(c);if(h<7){q.Box(x-1,y,z-1,x+1,y+h,z,c);if(h>2)q.Box(x-1-h/3,y+h/2,z-1,x+1+h/3,y+h-1,z,d);return;}double k=h/18.0;Ball(q,x,y+7.5*k,z+0.5*k,3.1*k,5.4*k,2.9*k,c);Ball(q,x,y+14.8*k,z-1.2*k,1.9*k,2.2*k,2.3*k,c);Rod(q,x,y+11*k,z-0.2*k,x,y+14*k,z-0.8*k,2*k,1.6*k,c);Rod(q,x,y+14.6*k,z-3*k,x,y+13.6*k,z-4.4*k,0.9*k,0.6*k,d);foreach(int s in new[]{-1,1}){Rod(q,x+s*1.6*k,y,z,x+s*1.6*k,y+4*k,z,0.9*k,1.2*k,d);q.Fill(s<0?x-12*k:x+2*k,y+2*k,z-0.8*k,s<0?x-2*k:x+12*k,y+18*k,z+1.4*k,(a0,b0,c0)=>{double u=Abs(a0-x)/k-2,v=(b0-y)/k,hi=11.5+6.5*Sin(Min(1,u/7)*PI/2),lo=u<4?8.5-u*0.7:5.7+(u-4)*1.5;return u<9.4&&v<hi&&v>lo?v<lo+2.4||Abs(v-(lo+hi)/2)<0.5?d:c:0;});}}
  void Liegend(Pen w,int x,int y,int z,int h,int f){double k=Max(1,h/9.0);Rod(w,x-f*4*k,y+4.4*k,z-2*k,x,y+2*k,z-2*k,1.9*k,1.8*k,T);Rod(w,x,y+2*k,z-2*k,x+f*7*k,y+1.2*k,z-2*k,1.8*k,1*k,T);Ball(w,x-f*4.6*k,y+7.2*k,z-2*k,1.4*k,1.6*k,1.4*k,T);}
  void Thron(Pen q,int x,int y,int z,int h,bool frau)
  {
   double k=h/34.0;byte haut=stein?T:Ma("Larch"),au=stein?T:gld,dk=stein?k3:W,au2=stein?k3:Ma("Bronze");int I(double v)=>(int)Round(v*k);void Bx0(double x0,double y0,double z0,double x1,double y1,double z1,byte c)=>q.Box(x+I(x0),y+I(y0),z+I(z0),x+Max(I(x0)+1,I(x1)),y+Max(I(y0)+1,I(y1)),z+Max(I(z0)+1,I(z1)),c);void Ro(double x0,double y0,double z0,double x1,double y1,double z1,double r0,double r1,byte c)=>Rod(q,x+x0*k,y+y0*k,z+z0*k,x+x1*k,y+y1*k,z+z1*k,r0*k,r1*k,c);
   Bx0(-9,0,-7,9,1.4,8,au);Bx0(-6,0,-14,6,2.6,-7,dk);Bx0(-6,2.2,-14,6,2.8,-7,au);foreach(int s in new[]{-8,6}){foreach(int zz in new[]{-6,5})Bx0(s,1.4,zz,s+2,13,zz+2,au);Bx0(s,17.6,-6,s+2,19,6,au);Bx0(s,13,-6,s+2,17.6,-4.4,dk);Bx0(s,13,5,s+2,35,7,dk);Ball(q,x+(s+1)*k,y+35.6*k,z+6*k,1.6*k,1.6*k,1.6*k,au);}Bx0(-8,5,-5,8,11,6,dk);if(Q==0)for(int i=-2;i<3;i++)Bx0(i*3-0.9,6,-5.6,i*3+0.9,10,-5,au);Bx0(-8,11.4,-6,8,13,6,au);Bx0(-6,13,5,6,32,6.2,dk);Bx0(-6,31,4.6,6,33,6.6,au);
   q.Fill(x-6.4*k,y+13*k,z-5*k,x+6.4*k,y+27*k,z+5*k,(a0,b0,c0)=>{double v=(b0-y)/k,u=(a0-x)/k,w=(c0-z)/k-0.8,r=v<17?5.2-(v-13)*0.2:v<21?4.2+(v-17)*0.1:v<25?4.8+(v-21)*0.25:5.6-(v-25)*1.8;if(r<=0||Sq(u/r)+Sq(w/(r*0.62))>1)return 0;return v<18||u-(v-18)*0.7>-1.2&&!frau||frau?(Sin(u*1.9+v*0.25)<-0.5?au2:au):haut;});
   foreach(int s in new[]{-1,1}){Ro(s*2.6,15.4,0.6,s*3.2,15.2,-8,2.9,2.6,au);Ro(s*3.2,15,-8,s*3,3.6,-9.4,2.4,1.8,au);Ro(s*3,3.6,-9.4,s*3.1,3.4,-12.4,1.2,0.9,haut);if(Q==0)for(int i=0;i<3;i++)Ro(s*(1.6+i*1.2),14,-10.4,s*(1.6+i*1.1),5,-11.2,0.45,0.45,au2);}
   Ro(0,26,0.6,0,28,0.4,1.7,1.6,haut);Ball(q,x,y+30.4*k,z,2.3*k,2.9*k,2.6*k,haut);q.Fill(x-3.2*k,y+26.6*k,z-3.2*k,x+3.2*k,y+34.4*k,z+3.4*k,(a0,b0,c0)=>{double u=(a0-x)/k,v=(b0-y)/k-30.4,w=(c0-z)/k;if(Sq(u/2.9)+Sq(v/3.6)+Sq(w/3.1)>1)return frau&&v>2&&v<4&&Sq(u)+Sq(w)<7?au:0;if(v>0.9&&v<1.9)return au;return w>-0.8||v>1.4||!frau&&v<-0.9?dk:0;});
   Ro(-5.2,24.6,0.4,-7.2,19.6,-1.8,1.7,1.5,haut);Ro(-7.2,19.6,-1.8,-6.8,20.6,-8.6,1.4,1.1,haut);Ro(5.2,24.6,0.4,8,21,-1.6,1.7,1.5,frau?au:haut);Ro(8,21,-1.6,8.8,26,-3.6,1.4,1.1,haut);Ro(8.9,1.4,-4,8.9,34,-4,0.55,0.55,au);if(stein)return;if(frau){Ball(q,x-6.8*k,y+22.8*k,z-9*k,1.7*k,1.7*k,1.7*k,Ma("RedMarble"));Ball(q,x+8.9*k,y+34.8*k,z-4*k,1.2*k,1.2*k,1.2*k,au);return;}Adler(q,x+I(8.9),y+I(34),z-I(4),I(5));Figur(q,x-I(6.8),y+I(21.4),z-I(7),Max(4,I(8)),3,au,au);
  }
  void Athena(Pen q,int x,int y,int z,int h){double k=h/32.0;byte au=gld,ha=Ma("Larch");Figur(q,x,y,z,h,2,au,au);Ball(q,x,y+28.8*k,z-6.2*k,1.7*k,2.2*k,1.2*k,ha);q.Fill(x-0.9*k,y+30*k,z-8*k,x+0.9*k,y+36*k,z+1*k,(a0,b0,c0)=>{double v=(c0-z)/k+3.9,w=(b0-y)/k-31,r=Sqrt(v*v+w*w);return r<4&&r>2.2&&w>-0.4?rot:0;});q.Fill(x-13*k,y,z-7.6*k,x-3*k,y+13*k,z-6*k,(a0,b0,c0)=>{double r=Sqrt(Sq((a0-x)/k+8)+Sq((b0-y)/k-6.2));return r>6?0:r>5||r<1.6?au:(int)(r*2)%3==0?Ma("Bronze"):W;});Rod(q,x-5*k,y+15*k,z-5*k,x-6*k,y+16*k,z-10*k,1.1*k,0.9*k,ha);Figur(q,x-(int)(6*k),y+(int)(17*k),z-(int)(8*k),Max(4,(int)(8*k)),3,au,au);for(int i=0;i<12;i++)Ball(q,x-(11+Sin(i*0.9)*1.2)*k,y+i*0.8*k,z-3*k,1*k,0.9*k,1*k,Ma("OldCopper"));}
  void Artemis(Pen q,int x,int y,int z,int h){double k=h/34.0;byte au=gld,ha=W,c2=Ma("Bronze");Lathe(q,x,z,new[]{y,4.6*k,y+2*k,4*k,y+14*k,3*k,y+20*k,4.2*k,y+25*k,4.6*k,y+26.4*k,1.8*k,y+28*k,1.6*k},au,0,(b0,an)=>(int)((b0-y)/(2.6*k))%2==0?au:c2);for(int r=0;r<4;r++)for(int i=-2;i<=2;i++)if(Abs(i)<3-r%2)Ball(q,x+(i+r%2*0.5)*1.7*k,y+(18+r*1.8)*k,z-(3.6-Abs(i)*0.5)*k,1.1*k,1.2*k,1.2*k,ha);Ball(q,x,y+29.4*k,z-0.3*k,2*k,2.4*k,2.2*k,ha);Drum(q,x,z,y+(int)(31*k),y+(int)(34*k),2.2*k,0,0,au);foreach(int s in new[]{-1,1}){Rod(q,x+s*4*k,y+24*k,z,x+s*4.6*k,y+18.6*k,z-1*k,1.2*k,1.1*k,au);Rod(q,x+s*4.6*k,y+18.6*k,z-1*k,x+s*6*k,y+19*k,z-6*k,1*k,0.8*k,ha);Rod(q,x+s*6*k,y,z-6*k,x+s*6*k,y+19*k,z-6*k,0.5*k,0.5*k,c2);}}
  void Kore(Pen q,int x,int y,int z,int h,int no){byte c=k1,d=k4;if(h<12){int w=Max(1,h/5);q.Box(x-w,y,z-w,x+w,y+h*3/4,z+w,c);q.Box(x-Max(1,w/2),y+h*3/4,z-Max(1,w/2),x+Max(1,w/2),y+h-1,z+Max(1,w/2),k3);q.Box(x-w,y+h-1,z-w,x+w,y+h,z+w,k2);return;}double k=h/34.0;int f=(no&1)==0?1:-1;double[]p={0,5.4,3,5,12,4.2,17,3.7,20,4.4,23,4.8,25,4.8,26.4,2.4};q.Fill(x-6*k,y,z-5*k,x+6*k,y+26.4*k,z+5*k,(a0,b0,c0)=>{double v=(b0-y)/k,u=(a0-x)/k,w=(c0-z)/k,r=Radius(p,v),an=Atan2(w,u),fold=Sin(an*9),knee=v<16&&u*f>0.6&&w<0?1.12:1;if(Sq(u/(r*knee*(1+(v<15?0.05*fold:0))))+Sq(w/(r*0.78*knee))>1)return 0;return v<15&&fold<-0.3&&knee==1||Abs(v-16)<0.5||Abs(v-19.5)<0.4?d:c;});foreach(int s in new[]{-1,1}){Rod(q,x+s*4.4*k,y+24.4*k,z,x+s*5.8*k,y+14*k,z,1.4*k,1.1*k,c);Rod(q,x+s*1.8*k,y+28*k,z+1.4*k,x+s*2.6*k,y+21*k,z+2.4*k,1.1*k,0.8*k,d);}Rod(q,x,y+25.6*k,z,x,y+28*k,z,1.9*k,1.8*k,c);Ball(q,x,y+29.2*k,z-0.3*k,2.2*k,2.6*k,2.4*k,c);Ball(q,x,y+29.8*k,z+0.6*k,2.6*k,2.6*k,2.4*k,d);Drum(q,x,z,y+(int)(31.4*k),y+(int)(32.8*k),3.6*k,0,0,k2);int a=Max(2,(int)Round(4.6*k));q.Box(x-a,y+(int)(32.8*k),z-a,x+a,y+h,z+a,k1);}
  void Riese(Pen q,int x,int y,int z,int h){byte c=k1,d=k4;if(h<12){int w=Max(1,h/6);q.Box(x-w,y,z-w,x+w,y+h-1,z,c);q.Box(x-w-1,y+h*2/3,z-w,x+w+1,y+h,z,c);q.Box(x-w,y+h/2,z-w-1,x+w,y+h/2+1,z-w,d);return;}double k=h/32.0;double cz=z-2.6*k;foreach(int s in new[]{-1,1}){Rod(q,x+s*2*k,y+1*k,cz,x+s*2.1*k,y+14*k,cz,1.8*k,2.4*k,c);q.Box(x+(int)Round((s*2-1.8)*k),y,(int)Round(cz-3*k),x+(int)Round((s*2+1.8)*k),y+Max(1,(int)(1.6*k)),z,c);Rod(q,x+s*5.4*k,y+24*k,cz,x+s*8.4*k,y+28*k,cz,1.9*k,1.7*k,c);Rod(q,x+s*8.4*k,y+28*k,cz,x+s*3.6*k,y+31.4*k,cz,1.6*k,1.4*k,c);}q.Fill(x-6.4*k,y+13*k,z-6*k,x+6.4*k,y+26*k,z,(a0,b0,c0)=>{double v=(b0-y)/k,u=(a0-x)/k,w=(c0-cz)/k,r=v<17?3.9:v<23?3.9+(v-17)*0.36:6-(v-23)*0.6;if(Sq(u/r)+Sq(w/(r*0.6))>1)return 0;return Abs(u)<0.4&&w<0||Abs(v-21.4)<0.4&&w<0?d:c;});Ball(q,x,y+28*k,cz-0.4*k,2.1*k,2.6*k,2.3*k,c);Ball(q,x,y+26.6*k,cz-1.4*k,1.7*k,1.7*k,1.5*k,d);q.Box(x-(int)(4*k),y+(int)(30.6*k),(int)Round(cz-3*k),x+(int)(4*k),y+h,z,k2);}
  void Altar(int x,int z,double w,double l,double h)=>Do(7,()=>{int a0=B(w/2),b0=B(l/2),hh=Max(2,B(h)),m=V(3,2,1,0);g.Box(x-a0-m,0,z-b0-m,x+a0+m,V(4,2,1,0),z+b0+m,T);g.Box(x-a0,0,z-b0,x+a0,hh,z+b0,S2);g.Box(x-a0-m,hh-V(4,2,1,0),z-b0-m,x+a0+m,hh,z+b0+m,T);if(Q<3)g.Box(x-a0/2,hh,z-b0/2,x+a0/2,hh+V(3,2,1,0),z+b0/2,Ma("PaintOrange"));});
  void Kultbild(Zelle c,int what,double frac=0.78,int back=0)
  {
   if(gott>0)what=gott;if(Q>1||what<2||rui>0.1||c.h1-c.h0-2*c.t<B(2.4)||c.x1-c.x0-2*c.t<B(1.6))return;Do(7,()=>{int room=c.x1-c.x0-2*c.t,bh=Max(V(8,4,0,0),(c.top-c.y)/12),h=Min((int)((c.top-c.y-bh)*frac),(int)(room*(what==2||what==6?1.5:2.2))),dp=(int)(h*(what==2||what==6?0.7:0.5)),z1=c.h1-c.t-V(6,3,0,0)-back,zc=z1-dp/2,hw=Min(room/2-2,(int)(h*0.36));g.Box(-hw,c.y,zc-dp/2,hw,c.y+bh,z1,Ma("Shale"));g.Box(-hw-1,c.y+bh-2,zc-dp/2-1,hw+1,c.y+bh,z1+1,T);int y=c.y+bh;if(what==2||what==6)Thron(g,0,y,zc+dp/8,h,what==6);else if(what==3)Athena(g,0,y,zc+dp/4,h);else if(what==5)Artemis(g,0,y,zc,h);else{Figur(g,0,y,zc+dp/5,h,0,T,gld);double k=h/32.0;g.Fill(6*k,y+14*k,zc-5*k,13*k,y+24*k,zc-3.4*k,(a0,b0,c0)=>{double u=Abs(a0/k-9.4),v=b0/k-y/k-14;return v<2&&u<2.6||Abs(u-2.2-v*0.08)<0.6||v>8&&v<9&&u<3||Q==0&&v<8.4&&(int)(u*2)%2==0&&u<1.8?gld:0;});}if(inside){if(hw+V(16,9,0,0)<room/2&&zc-dp/2-V(17,9,0,0)>c.h0+c.t)foreach(int s in new[]{-1,1})Dreifuss(g,s*(hw+V(9,5,0,0)),c.y,zc-dp/2-V(10,5,0,0),B(1.1));int zt=zc-dp/2-B(1);if(zt>c.h0+c.t+B(1.6)){g.Box(-B(0.6),c.y,zt-B(0.35),B(0.6),c.y+B(0.7),zt+B(0.35),T);g.Box(-B(0.7),c.y+B(0.7),zt-B(0.45),B(0.7),c.y+B(0.8),zt+B(0.45),T);g.Box(-B(0.2),c.y+B(0.8),zt-B(0.2),B(0.2),c.y+B(1),zt+B(0.2),gld);}}});
  }
  void Halle(Tpl p,Zelle c,int art,double ein=1.1,int o=0)
  {
   if(Q>1||art==0)return;if(o==0)o=p.o;Do(6,()=>
   {
    int h=c.top-c.y,z0=c.h0+c.t,z1=c.h1-c.t,room=c.x1-c.x0-2*c.t,len=z1-z0;if(art==2||art==5){int d=Max(4,Even((int)(p.d*(art==5?0.62:0.86)))),k=Max(2,(int)Round(len/(d*3.6)));foreach(int cx in art==5?new[]{-room/4,room/4}:new[]{0})for(int i=1;i<k;i++)Kol(g,cx-d/2,c.y,z0+Edge(len,k,i)-d/2,h,d,o,1);return;}
    if(art==4){int d=Max(4,Even((int)(p.d*0.7))),k=Max(2,(int)Round(len/(double)B(2.3)));foreach(int f in new[]{-1,1})for(int i=1;i<k;i++){int z=z0+Edge(len,k,i),xw=f*(room/2),xc=f*(room/2-B(1.2));g.Box(Min(xw,xc),c.y,z-V(3,2,0,0),Max(xw,xc),c.y+h,z+V(3,2,0,0),S);Kol(g,xc-d/2,c.y,z-d/2,h,d,3,2);}int dm=d;Kol(g,-dm/2,c.y,z1-B(1.6),h,dm,4,2);return;}
    int d1=Max(4,Even((int)(p.d*0.62))),d2=Max(4,Even((int)(d1*0.8))),h1=(int)(h*0.52),be=V(8,4,0,0),h2=h-h1-be,k2a=Max(2,(int)Round(len/(d1*4.2))),xi=room/2-B(ein)-d1;if(xi<B(0.7))return;int zl=art==3?z1-B(1.3)-d1:z1;foreach(int f in new[]{-1,1}){int x=f<0?-xi-d1:xi;for(int i=art==3?0:1;i<k2a;i++){int z=art==3?zl-(int)Round((k2a-1-i)*(len-B(1.3)-d1-B(1))/(double)(k2a-1)):z0+Edge(len,k2a,i)-d1/2;Kol(g,x,c.y,z,h1,d1,o,p.sh);Kol(g,x+(d1-d2)/2,c.y+h1+be,z+(d1-d2)/2,h2,d2,o,p.sh);}g.Box(x,c.y+h1,z0,x+d1,c.y+h1+be,zl+(art==3?d1:0),T);}
    if(art==3){int m=Max(2,(int)Round(2*xi/(d1*3.4)));for(int i=1;i<m;i++){int x=-xi-d1+(int)Round(i*(2*xi+d1)/(double)m);Kol(g,x,c.y,zl,h1,d1,o,p.sh);Kol(g,x+(d1-d2)/2,c.y+h1+be,zl+(d1-d2)/2,h2,d2,o,p.sh);}g.Box(-xi,c.y+h1,zl,xi,c.y+h1+be,zl+d1,T);}
   });
  }
  // ---- round temples ----
  void Reifen(double cx,double cz,double r,int y,List<Lz>rows,int t){int f=(int)r+14;for(int x=(int)cx-f;x<cx+f;x++)for(int z=(int)cz-f;z<cz+f;z++){double u=x+0.5-cx,v=z+0.5-cz,d=Sqrt(u*u+v*v);if(d<=r-t||d>r+13)continue;double bo=(Atan2(u,-v)+PI)*r;for(int i=0;i<rows.Count;i++){var q=rows[i];bool zahn=q.T>0&&Mod((int)Floor(bo),q.T+q.G)>=q.T;int o=zahn?q.Q:q.P;if(d<=r+o)g.Set(x,y+i,z,zahn&&d>r-1?q.C2:q.C);}}}
  int Rundkranz(double cx,double cz,double r,int y,int h,int d,int e,int n,int o,int sh,double an0=0.5)
  {
   var hh=Drei(e,o==2);int ha=hh[0],hf=hh[1],hg=hh[2];var last0=Sims1(hg,Max(o,2));int over=last0.Count==0?1:last0[last0.Count-1].P;Do(5,()=>
   {
    for(int i=0;i<n;i++){double an=(i+an0)*2*PI/n;if(Rest(i,0)<1){Stumpf((int)Round(cx+Sin(an)*r-d/2.0),y,(int)Round(cz-Cos(an)*r-d/2.0),h,d,o,sh,Rest(i,0));continue;}Kol(g,(int)Round(cx+Sin(an)*r-d/2.0),y,(int)Round(cz-Cos(an)*r-d/2.0),h,d,o,sh);}
    if(rui>0.3)return;double ra=r+d/2.0;var rows=new List<Lz>();for(int i=0;i<ha;i++)rows.Add(new Lz(o>2&&ha>3&&i>=ha/2?1:i==ha-1&&Q<2?1:0,i==ha-1?(farbe==1?rot:k2):k1));for(int i=0;i<hf;i++)rows.Add(new Lz(0,farbe==1?(o==2?rot:blau):k1));rows.AddRange(last0);Reifen(cx,cz,ra,y+h,rows,d);if(o!=2||hf<1)return;int m=2*n;int f=(int)ra+3;double tw=2*PI*ra/m*0.4;byte tg=farbe==1?blau:k2;
    for(int x=(int)cx-f;x<cx+f;x++)for(int z=(int)cz-f;z<cz+f;z++){double u=x+0.5-cx,v=z+0.5-cz,q=Sqrt(u*u+v*v);if(q<=ra-1||q>ra+(Q<2?1:0))continue;double p=(Atan2(u,-v)/(2*PI)+1)*m,c=Abs(p-Round(p))*2*PI*ra/m;if(c<tw/2)g.Box(x,y+h+ha,z,x+1,y+h+ha+hf,z+1,Q<2&&Abs(c-tw/4)<tw/11?k4:Q>1?(farbe>0?tg:k3):tg);}
   });return over;
  }
  int Kegel(double cx,double cz,double r,int y,double pitch,bool kuppel=false)
  {
   if(rui>0.12||dachArt==2)return y;int hh=kuppel?(int)(r*0.62):(int)(r*pitch);Do(2,()=>
   {
    int th=V(4,2,1,1),n=Max(8,(int)Round(2*PI*r/V(10,6,4,4))),f=(int)r+1;for(int x=(int)cx-f;x<cx+f;x++)for(int z=(int)cz-f;z<cz+f;z++){double u=x+0.5-cx,v=z+0.5-cz,d=Sqrt(u*u+v*v);if(d>r)continue;int ho=kuppel?(int)(hh*Sqrt(Max(0,1-Sq(d/r)))):(int)((r-d)*pitch);double p=(Atan2(u,-v)/(2*PI)+1)*n*(d<r*0.36?0.5:1),c=Abs(p-Round(p))*2*PI*d/(n*(d<r*0.36?0.5:1));bool rib=Q<2&&c<(Q==0?1:0.6),eave=d>r-1.1;int row=(int)((r-d)/V(12,6,4,3));g.Box(x,y+Max(0,ho-th-(kuppel?(int)(d/r*V(6,3,2,1)):0)),z,x+1,y+ho+1+(rib&&Q<3?1:0),z+1,rib?R:Hash01((int)p,row,seed+8)<0.16?R2:R);if(eave&&rib&&Q<2)g.Box(x,y+ho,z,x+1,y+ho+V(6,3,0,0),z+1,k2);}
   });most=Max(most,y+hh+B(3));return y+hh;
  }
  void Rundzelle(double cx,double cz,double r,int y,int h,int t,bool door){Do(1,()=>{Drum(g,cx,cz,y,y+h,r,t,0,S);});if(door){var c=new Zelle{x0=(int)(cx-r*0.6),x1=(int)(cx+r*0.6),t=t+V(4,2,1,1),y=y,h0=(int)Round(cz-Sqrt(Max(1,r*r-Sq(r*0.24))))};Tor1(c,0,h,0.7);}}
  void Ringboden(double cx,double cz,double r,int y)=>Do(1,()=>{int f=(int)r+1,th=V(4,2,1,1);double b=V(9,5,3,2);for(int x=(int)cx-f;x<cx+f;x++)for(int z=(int)cz-f;z<cz+f;z++){double u=x+0.5-cx,v=z+0.5-cz,d=Sqrt(u*u+v*v);if(d>r)continue;int ring=(int)(d/b);double p=(Atan2(u,-v)/(2*PI)+1)*24+ring*0.5;g.Box(x,y-th,z,x+1,y,z+1,d<b?k3:Q<2&&((int)Floor(p)&1)==0?P2:P);}});
  void Rundstufen(double cx,double cz,double r,int n,double high,double deep,out int y){double q=Min(1.2,Max(0.6,kx));int s=Max(1,(int)Round(high*q*U)),t=Max(1,(int)Round(deep*q*U));if(a["foot"]==1)n=1;else if(a["foot"]==3)n=7;else if(a["foot"]>3)n=10;y=n*s;Do(1,()=>{for(int i=0;i<n;i++)Drum(g,cx,cz,i*s,i*s+s,r+(n-1-i)*t,t+V(6,3,2,2),0,i==n-1?T:S2);});Ringboden(cx,cz,r,y);}
  void Bluete(double cx,double cz,int y,int h)=>Do(8,()=>{byte c=farbe>0?gld:k2;if(h<6){g.Box((int)cx-1,y-2,(int)cz-1,(int)cx+1,y+h,(int)cz+1,c);return;}double k=h/18.0;Lathe(g,cx,cz,new[]{y-2.0,3*k,y+3*k,2.4*k,y+5*k,5*k,y+6*k,5.4*k,y+7*k,2.4*k,y+10*k,1.6*k,y+13*k,4.4*k,y+14.4*k,4.8*k,y+15.4*k,2.4*k,y+18*k,0.8*k},c);most=Max(most,y+h+3);});
  void Hain(int x0,int x1,int z){if(ground==0)return;Altar(0,z-B(3.2),2.6,1.5,1.1);if(ground<2)return;foreach(int s in new[]{-1,1}){int x=s<0?x0+B(0.8):x1-B(0.8);Denkmal(x,0,z-B(1.4),B(0.9),B(1.9),s<0?0:2,0,T,gld);Do(7,()=>Dreifuss(g,x-s*B(2.4),0,z-B(1.4),B(1.6)));}if(ground<3)return;Do(7,()=>{for(int i=0;i<4;i++){int s=i%2==0?-1:1,x=(s<0?x0:x1)+s*B(2.6),zz=z+(i/2)*B(7)-B(2);byte st=Ma("Oak"),bl=Ma(i<2?"PaintGreen":"DaubGreen");if(i<2){double h=B(6.5);g.Box(x-V(2,1,1,0),0,zz-V(2,1,1,0),x+V(2,1,1,1),B(1),zz+V(2,1,1,1),st);Lathe(g,x,zz,new[]{(double)B(0.5),B(0.6),B(1.6),B(0.95),B(3.4),B(0.8),h,0.5},bl);}else{if(Q>1)g.Box(x-1,0,zz-1,x+1,B(2.2),zz+1,st);else Rod(g,x,0,zz,x+s*B(0.3),B(1.7),zz,B(0.28),B(0.2),st);foreach(var(u,v,w,r)in new[]{(0.0,2.6,0.0,1.3),(0.9,2.3,0.4,0.9),(-0.9,2.4,-0.3,1.0),(0.2,3.2,0.5,0.8)})Ball(g,x+u*U,v*U,zz+w*U,r*U,r*0.72*U,r*U,bl);}}});}
  public void Crumbs(int least)
  {
   if(!home.S.TryGetBounds(out int x0,out int y0,out int z0,out int x1,out int y1,out int z1))return;int nx=x1-x0+3,ny=y1-y0+3,nz=z1-z0+3;if((long)nx*ny*nz>int.MaxValue)return;var s=home.S;var big=new System.Collections.BitArray(nx*ny*nz);var seen=new HashSet<int>();var line=new List<int>();var gone=new List<int>();s.Visit((x,y,z,c)=>
   {
    int i0=((x-x0+1)*ny+y-y0+1)*nz+z-z0+1;if(big[i0]||seen.Contains(i0))return;line.Clear();line.Add(i0);var here=new HashSet<int>{i0};bool ok=false;for(int k=0;k<line.Count&&!ok;k++){int i=line[k],zz=i%nz,yy=i/nz%ny,xx=i/nz/ny;if(yy==1){ok=true;break;}for(int a0=-1;a0<2&&!ok;a0++)for(int b0=-1;b0<2&&!ok;b0++)for(int c0=-1;c0<2;c0++){int j=((xx+a0)*ny+yy+b0)*nz+zz+c0;if(big[j]){ok=true;break;}if(here.Contains(j)||s.Get(xx+a0-1+x0,yy+b0-1+y0,zz+c0-1+z0)==0)continue;here.Add(j);line.Add(j);if(line.Count>least){ok=true;break;}}}
    if(ok)foreach(int i in line)big[i]=true;else foreach(int i in line){seen.Add(i);gone.Add(i);}
   });
   foreach(int i in gone)s.Set(i/nz/ny-1+x0,i/nz%ny-1+y0,i%nz-1+z0,0);
  }
 }
}
