using UnityEngine;
namespace Entermon {
    public static class World {
        public static bool Outside(int z)=>z==0||z==3||z==5||z==6||z==8;
        public struct Route {
            public int zone,x,y,to,tx,ty;
            public Route(int z,int a,int b,int dest,int u,int v){zone=z;x=a;y=b;to=dest;tx=u;ty=v;}
        }
        public static readonly Route[] Routes={
            new Route(0,2,10,5,3,2),new Route(5,2,2,0,3,10),
            new Route(5,29,20,6,3,2),new Route(6,2,2,5,29,19),
            new Route(6,23,4,7,3,2),new Route(7,2,2,6,24,4),
            new Route(2,20,10,8,3,2),new Route(8,2,2,2,19,10),
            new Route(8,28,20,9,3,2),new Route(9,2,2,8,28,19),
            new Route(9,28,20,10,3,2),new Route(10,2,2,9,28,19)
        };
        public const int Footprint=15,Bridge=16,Fence=17,Lamp=18,Garden=19,Rug=20,Bookshelf=21,Column=22,House=23;
        public static bool Walkable(int k)=>k==0||k==1||k==4||k==10||k==13||k==Bridge||k==Lamp||k==Garden||k==Rug;
        // Fixed authored layouts: tile geometry, collision and interaction coordinates are separate from art.
        static readonly string[][] Layouts={
            new string[]{
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTT.TTTTTTTTTT.......~~TTTTTTTTTTT...T",
                "TTFFF.FFF.FFF......~~~~T........~~TTTTTTTTTT...T",
                "TTFHF.FMF.FSF.ggT.~~~~.T....TTT..~~TTTTTTTTT...T",
                "T.l=========l=gg.~~~~..T.========BB=====TTTT...T",
                "T.D========sD=ggT~~~~..T.=TTTTTTT~~..TT==TTT...T",
                "T.=======N====gg..~~~~.T.=.TJTTTT~~.....l=T....T",
                "TTDDDl=.D.DD==gg..~~~~.T.=.TDTTTT~~......==....T",
                "TTT.f==f.ggg==fT.~~~~..T.=......~~........=.gggT",
                "TTTTf==f.ggg=l===~~~B=====......~~.......==.gggT",
                "TTP====..ggg====lBBBBBPT......T~~TT.....==..gggT",
                "TTTT.==..ggg..ggg.~~~~TT..TT.T~~TTTT....=......T",
                "TTT..==..ggg..ggg..~~~~TTTTTT~~TTTT.....l......T",
                "TT...==..ggg=.ggg..~~~~TTTTT~~T.........=......T",
                "TTTT.P..TT..=TT.TT....TTTTlT~~..........=......T",
                "TTTTTTTTTTTT=TTTTTTTTTTT..==BB===========......T",
                "T...........=.............=.~~.TTT.g....=......T",
                "T...........=.....TTT.....=.~~.TTggggg..=......T",
                "T....============.TTTT....=..~~TT~~~gg..=......T",
                "T....=..........==Tl......=..~~~~~~~~~~.=J.....T",
                "T....=...........==.......=..~~~~~~~~~~.=D.....T",
                "TTTTT=.J......=============.~~~~~~~~~~~~~==...gT",
                "TTTTT=TD.l...==ggg==T.TTTTTTT~~~~~~~~~~~~.==gggT",
                "TTTTT=T.....==.gggg==TTTTTTT~~~~~~~~~~~~..==gggT",
                "TTTTT=T....==....TTT==TTTTTT.~~~~~~~~~~~.==.gggT",
                "TTTTT==.T.==...J.TTTT==.TTT...~~~~~~~~~.==.....T",
                "TTTTTT=====....D.gTggTl.TTT.....~~~~~..==......T",
                "TTTTTTTTTTT...gggggggg=..ggggg..T~~..l==TTTTT..T",
                "TTTTTTTTTTTT..gggggggg===========BB====TTTTTTT.T",
                "TTTTTTTTTTTT..gggggggggggggggg..~~.....TTTTTTT.T",
                "TTTTTTTTTTTT........ggggg.ggg..~~.........T....T",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"
            },
            new string[]{
                "################################",
                "#iiiiiii#iiiiii#iiiiiii####iiii#",
                "#iPiiiii#iqqqii#iiiiiii####ii#i#",
                "#iiiiiii#iqqqii#iqqqqii#iiii####",
                "#iiciici#iqqqii#iqqqqii#iiii####",
                "#iiiiMiiiiiiiiiiiqqqqiiiiiiiqqq#",
                "#iiiiiii#iiiiii#iqqqqii#iiiiqqq#",
                "#iiciici#iciici#iiiiiii##iiiqqq#",
                "#iiiiiii#iiiiii#iciiici####iiii#",
                "#iqqqqii#iiiiii#iiiiiii####iiii#",
                "#iqqqqiiiiiiiiiiiiiiiii#qqiiiii#",
                "#iqqqqii#iiiiii#iiiiiii#qqiii#i#",
                "#iqqqqiiiiiiiiiiiqqqiAi#qqii####",
                "#iiiiiii#iiiiii#icqqiii#iiii####",
                "#iiiiiiiiiiiiii#iiiiiii#iiii####",
                "########i#################iiiii#",
                "#iiiiiiqiqqqiiiqqqqqqqq###ii####",
                "#iiiiiiiiqiiiiiqqqqqqqqq#iii####",
                "#iiiiiiiiiiiiiiqqqqqqqqqqii#####",
                "#iiiiiiiiiiiiiiqqqqqqqqq#ii#####",
                "#iiiiiiii#iciicqqqqqqqcq#ciqqqq#",
                "#iiiiiii#####iiiiiiiiiiiiiiqqqq#",
                "#iiiiiii#############iiiiiiqqqq#",
                "################################"
            },
            new string[]{
                "########################",
                "#iiLLiLLiiLLLLiiLLiLLii#",
                "#iPiiiiiiiiiiiiiiiiiiii#",
                "#iiiiMiiNiiiAiiiiiiiiii#",
                "#iiciiiiiiiiiiiiiiiicii#",
                "#iirrrrrrrrrrrrrrrrrrii#",
                "#iLLiiiiiiiiiiiiiiiLLii#",
                "#iirirrrrrrrrrrrrrririi#",
                "#iirirrrrrrrrrrrrrririi#",
                "#iiriFFiiiiiiiFFFiiirii#",
                "#iirrrrrrrrrrrrrrrrrPii#",
                "#iiciiiiiiiiiiiiiiiicii#",
                "#iiLiiLiiLiiiiLiiLiiLii#",
                "#iiFiiFiiFiiiiFiiFiiFii#",
                "#iiiiiiiiiiiiiiiiiiiiii#",
                "########################"
            },
            new string[]{
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TT..T.TTTTTTT.T.T.T..TTT......~~....T......TTTTT",
                "T.P==.FFF.FFF..........TT....~~....TTT.....TTTTT",
                "T.===.FMF.FSF..gggggg..TTT..~~.....TTT......TT.T",
                "T.===l======l=.gggggT..TT===BB====B=====.......T",
                "T.DD==========.ggggggT.TT=..~~~~~~~~~~.==......T",
                "T.===l===N====Tgggggg..TT=..J~~~~~~~~~~~l=.....T",
                "TTT.....D.D.==.gggggT..T.=..D~~~~~~~~~~~T==....T",
                "T.FFF....ggg==.gTgggg..T.=..~~~~~~~~~~~~~T=....T",
                "T.FJF....ggg=l......======..~~~~~~~~~~~~~==T...T",
                "T.===....ggg=====l====PT.....~~~~~~~~~~~==TTTTTT",
                "T........ggg..D........T......~~~~~~~~~T=TgTgTTT",
                "T...T....ggg...ggggg...T........~~......lgggggTT",
                "T..T.....ggg=..ggggg..TTggTTTTT..~~.....=ggggg.T",
                "TTT....T.T..=T.T..T..TTTgglgTTTTT~~.....=ggggg.T",
                "TTTTTTTTTTTT=TTTTTTTTTTTgg=======BB======ggggg.T",
                "T...........=..........ggg=g.....~~....T=ggggg.T",
                "T..TT...g...=.............=......~~....T=TTg...T",
                "T.TTT============.........=......~~....T=T.....T",
                "T.TTT=Tggggg....==.lTTTT..=.....~~......=J.....T",
                "T.TTT=Tggggg.....==TTTTT..=....~~.......=D.....T",
                "T..TT=TJgT....=============...~~.........==....T",
                "T....=TTTl...==...==TTTT.....~~...........==...T",
                "T....=TTTT..==.....==TTT.....~~...........==...T",
                "T....=..TTT==.T.....==......~~...........==TTT.T",
                "T....==.TT==TTTJT..TT==.....~~.......TTT==TTTT.T",
                "T.....=====TTTTTT..TTTl.....~~.....TTTT==TTTTT.T",
                "T....TTTTTTTTTTTT.gTTg=.....~~.......l==.TTTTT.T",
                "TT....TTTTTTTTTTgggggg======BB=========ggggTTT.T",
                "TTT........TTT..ggggggggg....~~..TTTTTgggggTT..T",
                "TT..........T...gggggggg......~~TTTTTTgggggTTT.T",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"
            },
            new string[]{
                "################################",
                "#iiiiiiii#iiiiii#iiiiii#iiiiiii#",
                "#iPiiiiii#qqqqqi#iiiiii#iiiiiii#",
                "#iiiiiiii#qqqqqi#qqqqqi#iiiiiii#",
                "#iiciiici#qqqqqi#qqqqqi#iiiiiii#",
                "#iiiiMiiiiiiiiiiiqqqqqiiiiiiiii#",
                "#iiiiiiii#iiiiii#qqqqqi#q##i#ii#",
                "#iiciiici#iciici#iiiiii#q##i##i#",
                "#iiiiiiii#iiiiii#iciici####i#ii#",
                "#iqqqqqii#iiiiii#irrrri####iiii#",
                "#iqqqqqiiiiiiiiiiirrrAi#iqiiiii#",
                "#iqqqqqii#iiiiii#irrrri#qqqiiii#",
                "#iqqqqqiiiiiiiiiiiciici#qqqiiii#",
                "#iiiiiiii#iiiiii#iiiiii#qqqiiii#",
                "#iiiiiiii#iiiiii#iiiiii#iqiiiii#",
                "########i##################iiii#",
                "#iqqqqqqiiqq####~~~~~~~###iiiii#",
                "#iiqqqqqiqqqq#~~~~~~~~~~#ii##ii#",
                "#iiiiq##iiiiq#~~~~~~~~~~~i##i###",
                "#iiiiii#qqqii##~~~~~~~~~#i#ii###",
                "#iiiiiiiqqqciic~~~~~~~ciiciii###",
                "####iiiqqqqqqiiiiiiiiBiiiiiiii##",
                "#####iiiqqqqqqqqqq####iiiiiiiii#",
                "################################"
            },
            new string[]{
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "T.....TTTTTT....~~TTTTTTTTTTTTTT",
                "T.P=..TTTTTTT...T~~TTTTTTTTTTTTT",
                "T..==..TTTTTT..TT~~TTTTTTTTTTTTT",
                "T...=J..TTTTT...T~~TT.TTT.sTTTTT",
                "T...D=D..TTTJ...T~~...J...TTTTTT",
                "T.....====.D=D.T~~TT.D=D.TTTTTTT",
                "T.....l..=N.....~~T.......TTTTTT",
                "T.........===l==BB==l==...TT...T",
                "T.........=....~~.....==..J....T",
                "T.........=...T~~......==D=D...T",
                "T........==...T~~.......==.....T",
                "T.....J.==....T~~........=====.T",
                "T....D=D=......T~~......l=TTT=.T",
                "T....TT=......TT~~......=TTTT=TT",
                "T...TTT==.....TT~~......=TTTT=.T",
                "T...sTT.==l..~~~~~~.....=....=.T",
                "T.fffff..==..~~~~~~~~...J....=.T",
                "T.........=.~~~~~~~~...D=D...=.T",
                "T.........=..~~~~~~~TT..=....=.T",
                "T.........=..~~~~~~TTT..=....P.T",
                "T.........======BB=======......T",
                "T...............~~..T..........T",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"
            },
            new string[]{
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "Tggggg.........ggggg~~~........T",
                "TgP=gg.........ggggg~~~........T",
                "Tgg==g........=gggg~~~~........T",
                "T..g=N.....TT==..g~~~~~PBB==...T",
                "T....=.g..TTTsT..~~~~~~~~~.==..T",
                "T....==gggTTT=TT~~~~~~~~~~~.=TTT",
                "T....g==ggTT==T~~~~~~~~~~~~~=TTT",
                "T.TTTgg==gT==T.~~~~~~~~~~~~~=TTT",
                "TTTTTTTT====...~~~~~~~~~~~~g=..T",
                "TTTTTT...==.....~~~~~~~~~~~~=..T",
                "TTTT.....=......~~~~~~~~~~g=s..T",
                "TTTTsT...=......TT~~~~~~~g==...T",
                "T..T.....=......TTT~~~~...=g...T",
                "T........=......TTTg~~T..g=ggg.T",
                "T.......==....=s====BB=====ggg.T",
                "T......==.....=.....~~gggg==gg.T",
                "T......========gg...~~ggggg==..T",
                "T......s...ggg====..~~gggggg=..T",
                "T..........gggggg==~~ggggggg=..T",
                "T.........Tggggg..=B~..ggggs=..T",
                "T........TTTTgg...~B========...T",
                "T........TTTTT....~~...........T",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"
            },
            new string[]{
                "################################",
                "######ii###iiiiqqqiiiiiiiiiiiii#",
                "#iPi#iii##qiiiqqqqqiiiiiiiiiiii#",
                "#iiii#iiqqqqqiqqqqqiiiiiiiiiiii#",
                "####ii#iqqqsqiqqqqqiiiiiiiiiiii#",
                "#ii##iNcqqqqiiiiiiiii#iiiiiiiii#",
                "#iiiiiiiiiiiiiiiiii####iiiiiiii#",
                "#iiiiiiiiiici~~~iqi#####iiiiiii#",
                "#iiiiiiiiiii~~~~~~~~c###iiiiiii#",
                "#iiiiiiiii~~~~~~~~~~~###iiiiiii#",
                "#qiiiiiiii~~~~~~~~~~~q#iiiiiiii#",
                "#qqqqiiiiBBBBBBBBBBBBBiiiiiiiii#",
                "#qqqqiiiii~~~~~~~~~~~qiiiiiiiii#",
                "#qqqqiiiiii~~~~~~~~~iiiiciiiiii#",
                "######i#i###~~~~~~~~iiiiiiiiiii#",
                "########i#c###ii~iiiiiiiiiiiiii#",
                "########i######iqiiiqiiiiiiiiii#",
                "#i######i#####qqqqcqqqqqqqiqiii#",
                "#iiiiiiiii###iqqqiiiiiiiiiisiii#",
                "#iiiiiisiiiiiiiiiiqqqqqqqqqqiii#",
                "#iiiiiii###iiiiiiqqqqqiqqqqqiii#",
                "#iiiiiii###iiiii#qqqqq#qqqqqiii#",
                "#iiiiiii###iiiiii#q#####qqiiiii#",
                "################################"
            },
            new string[]{
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "T..............~~~.............T",
                "T.P.............~~~............T",
                "T..====..J..J...~~~TTT..TT.....T",
                "T.....N.........~~~.....s......T",
                "T...........s...BBB............T",
                "T..M............~~~............T",
                "T..............~~~.....gggggg..T",
                "T.ff..ff.......~~~....ggggggg..T",
                "T.............~~~......gggg....T",
                "T....N........~~~..............T",
                "T....=====l====BB..=l====A.....T",
                "T.............~~~..............T",
                "T.............~~~..............T",
                "T~~....ggggg...~~~.............T",
                "T~~~....gggg...~~~.............T",
                "T~~~~..........~~~..ff..fff....T",
                "T~~~~~..........~~~............T",
                "T~~~~.......s...BBB....J...J...T",
                "T~~~~..s........~~~..l.........T",
                "T~~~~...........BBB.........P..T",
                "T~~~~.TT..TT....~~~............T",
                "T~~~~..........~~~.............T",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT"
            },
            new string[]{
                "################################",
                "#iiiiiiiiiiiiiiiiiiiiiiiiiiiiii#",
                "#iPiiiiiiiiiiii~~~iiiiiiiiiiiii#",
                "#iiiiiiiLLLLLLi~~~iLLLLLLiiiiii#",
                "#iiiiiNiiiqqqqi~~~iiqqqisiiiiii#",
                "#iiiiiiiiiiisii~~~iiiiiiiiiiiii#",
                "#iiMiiiiiiiiiiiBBBiiiiiiii~~~ii#",
                "#iiiiiciiiiiiii~~~iiiiiiiiciiii#",
                "#iiiiiiiiiiiiii~~~iiiiiiiiiiiii#",
                "#iiiiiiiLLLLLLi~~~iLLLLLLiiiiii#",
                "#iiiiNiiiiqqqqi~~~iiqqqiiiiiiii#",
                "#iiiiiiiiiiiiiiBBBiiiiiiiAiiiii#",
                "#i~~~~iiiiiiiii~~~iiiiiiiiiiiii#",
                "#iiiiiciiiiiiii~~~iiiiiiiiciiii#",
                "#iiiiiiiiiiiiii~~~iiiiiiiiiiiii#",
                "#iiiiiiiLLLLLLi~~~iLLLLLLiiiiii#",
                "#iiiiiiiiiqqqqi~~~iiqqqiiiiiiii#",
                "#iiiiiiiiiiiiiiBBBiiiiiiiiiiiii#",
                "#iiiiiiiiiiisii~~~iiiiiiiiiiiii#",
                "#iiiiicsiiiiiii~~~iiiiiiiiciiii#",
                "#iiiiiiiiiiiiii~~iiiiiiiiiiiPii#",
                "#iiiiiiiLLLLLLi~~~iLLLLLLiiiiii#",
                "#iiiiiiiiiiiiiiiiiiiiiiiiiiiiii#",
                "################################"
            },
            new string[]{
                "################################",
                "#iiiiiiiiiiiiiiiiiiiiiiiiiiiiii#",
                "#iPiiiiiiiiiiiiiiiiiiiiiiiiiiii#",
                "#iiiiiciiiiiciiiiiiiciiiiiciiii#",
                "#iiiiiNiiiiiii~iii~iiiiisiiiiii#",
                "#iiiiiiiiiiis~~iii~~~iiiiiiiiii#",
                "#iiMiiiiiii~~~iiiii~~qqqqiiiiii#",
                "#iiiiiiiiiqqqqiiiiiiiqqqqiiiiii#",
                "#iiiiiciiiqqqqrrrrric~~iiiciiii#",
                "#iiiiiiii~~iirrrrrrrii~~iiiiiii#",
                "#iiiiNiiiiiiirrrrrrriiiiiiiiiii#",
                "#iiiiiiiiiiiirrrrrrriiiiiAiiiii#",
                "#iiiiiiiiiiiirrrrrrriiiiiiiiiii#",
                "#iiiiiiii~~iirrrrrrrii~~iiiiiii#",
                "#iiiiiciii~~cirrrrrici~iiiciiii#",
                "#iqqqqiiii~~iiiiiiiii~~iiiiiiii#",
                "#iqqqqiiiii~~~iiiii~~~iiiiiiiii#",
                "#iiiiiiiiiii~~~iii~~~iiiiiiiiii#",
                "#iiiiiiiiiiisi~iii~qqqqiiiiiiii#",
                "#iiiiiisiiiiiiiiiiiqqqqiiiiiiii#",
                "#iiiiiciiiiiciiiiiiiciiiiiciiii#",
                "#iiiiiiiiiiiiiiiiiiiiiiiiiiiiii#",
                "#iiiiiiiiiiiiiiiiiiiiiiiiiiiiii#",
                "################################"
            }
        };
        static int Decode(char c){switch(c){case '.':return 0;case '=':return 1;case 'T':return 2;case '~':return 3;case 'g':return 4;case 'H':return 5;case 'M':return 6;case 's':return 7;case 'S':return 8;case 'N':return 9;case 'i':return 10;case '#':return 11;case 'P':return 12;case 'q':return 13;case 'A':return 14;case 'F':return 15;case 'B':return 16;case 'f':return 17;case 'l':return 18;case 'D':return 19;case 'r':return 20;case 'L':return 21;case 'c':return 22;case 'J':return 23;default:throw new System.ArgumentException("Unknown map tile "+c);}}
        public static bool Passage(int[,] m,int x,int y,int dx,int dy){
            if(System.Math.Abs(dx)+System.Math.Abs(dy)!=1||x<2||y<2||x>=m.GetLength(0)-2||y>=m.GetLength(1)-2)return false;
            return m[x,y]==2&&Walkable(m[x-dx,y-dy])&&Walkable(m[x+dx,y+dy])&&m[x-dx,y-dy]!=Bridge&&m[x+dx,y+dy]!=Bridge;
        }
        public static int[,] Create(int zone){
            var rows=Layouts[Mathf.Clamp(zone,0,Layouts.Length-1)];int Width=rows[0].Length,Height=rows.Length;var map=new int[Width,Height];
            for(int y=0;y<Height;y++){if(rows[y].Length!=Width)throw new System.InvalidOperationException("Invalid map width");for(int x=0;x<Width;x++)map[x,y]=Decode(rows[y][x]);}
            return map;
        }
        public static int Surface(int k,bool outdoor){
            if(k==0||k==1||k==3||k==4||k==10||k==13)return k;
            if(k==Bridge)return 3;
            if(k==2||k==Fence||k==Garden)return 0;
            return outdoor?1:10;
        }
        public static string Region(int zone,int x)=>zone==8?"Соляная гавань":zone==9?"Затопленный архив":zone==10?"Маяк эха":zone==5?"Мельничная деревня":zone==6?"Лес водопадов":zone==7?"Эхо-пещера":zone==3?"Северный приют":zone==4?"Ледяное святилище":zone==1?"Кристальные руины":zone==2?"Дом исследователей":x>15?"Озёрная тропа":x>9?"Мшистая роща":"Долина истоков";
        static readonly int[] West={0,1,3,5,12,14,20};
        static readonly int[] East={2,4,13,16,17,21,22};
        static readonly int[] Ruins={3,15,17,18,19,21,23};
        static readonly int[] North={30,31,32,36,37,38,39,40,41,42,43,44};
        static readonly int[] Shrine={30,32,33,34,35,38,41,44,45,46,47,50};
        static readonly int[] Coast={57,92,98,102,111,112,25};
        static readonly int[] Vault={48,96,97,107,116,117,118};
        static readonly int[] Beacon={53,105,106,108,109,115,119};
        public static readonly int[] Habitats={0,1,3,4,6,7};
        public static int WildId(int zone,int fallback,int roll){
            int group=System.Array.IndexOf(Habitats,zone);
            return group>=0&&roll<5?60+group*5+roll:fallback;
        }
        public static int Roamer(int zone,int x,int y){
            var pool=zone==8?Coast:zone==6?East:zone==3?North:x>15?East:West;
            return pool[(x*17+y*11)%pool.Length];
        }
        public static Creature Encounter(int zone,int x,bool night=false){
            var pool=zone==8?Coast:zone==9?Vault:zone==10?Beacon:zone==7?Ruins:zone==6?East:zone==4?Shrine:zone==3?North:zone==1?Ruins:x>15?East:West;
            if(night&&(zone==0||zone==3)&&Random.value<.25f)pool=new[]{33,34,35};
            int level=zone>=8?Random.Range(16+(zone-8)*3,21+(zone-8)*3):zone==7?Random.Range(4,7):zone==6?Random.Range(2,5):zone==4?Random.Range(11,17):zone==3?Random.Range(8,13):zone==1?Random.Range(5,9):x>15?Random.Range(3,6):Random.Range(1,4);
            int species=WildId(zone,pool[Random.Range(0,pool.Length)],Random.Range(0,12));
            return new Creature(species,level){Rare=Random.Range(0,64)==0};
        }
    }
}
