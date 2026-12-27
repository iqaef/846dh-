using UnityEngine;
namespace Entermon {
    public static class World {
        public const int Width=24,Height=16;
        public const int Footprint=15,Bridge=16,Fence=17,Lamp=18,Garden=19,Rug=20,Bookshelf=21,Column=22,House=23;
        public static bool Walkable(int k)=>k==0||k==1||k==4||k==10||k==13||k==Bridge||k==Lamp||k==Garden||k==Rug;
        // Fixed authored layouts: tile geometry, collision and interaction coordinates are separate from art.
        static readonly string[][] Layouts={
            new string[]{
                "TTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTT.TTTTT.TTTTT..TTT",
                "TTFFF.FFF.FFF......~~~~T",
                "TTFHF.FMF.FSF.ggT.~~~~.T",
                "T.l=========l=gg.~~~~..T",
                "T.D========sD=ggT~~~~..T",
                "T.=======N====gg..~~~~.T",
                "TTDDDl=.D.DD==gg..~~~~.T",
                "T.T.f==f.ggg==fT.~~~~..T",
                "T..Tf==f.ggg=l===~~~~.lT",
                "T.T..==..ggg====lBBBBBPT",
                "T..T.==..ggg..ggg.~~~~.T",
                "T.T..==..ggg..ggg..~~~~T",
                "TT...==..ggg..ggg..~~~~T",
                "T.TT.P..TT...TT.TT....TT",
                "TTTTTTTTTTTTTTTTTTTTTTTT"
            },
            new string[]{
                "########################",
                "#iiiiiii#iiiiii#iiiiiii#",
                "#iPiiiii#iqqqii#iiiiiii#",
                "#iiiiiii#iqqqii#iqqqqii#",
                "#iiciici#iqqqii#iqqqqii#",
                "#iiiiMiiiiiiiiiiiqqqqii#",
                "#iiiiiii#iiiiii#iqqqqii#",
                "#iiciici#iciici#iiiiiii#",
                "#iiiiiii#iiiiii#iciiici#",
                "#iqqqqii#iiiiii#iiiiiii#",
                "#iqqqqiiiiiiiiiiiiiiiii#",
                "#iqqqqii#iiiiii#iiiiiii#",
                "#iqqqqiiiiiiiiiiiqqqiAi#",
                "#iiiiiii#iiiiii#icqqiii#",
                "#iiiiiii#iiiiii#iiiiiii#",
                "########################"
            },
            new string[]{
                "########################",
                "#iiLLiLLiiLLLLiiLLiLLii#",
                "#iPiiiiiiiiiiiiiiiiiiii#",
                "#iiiiMiiNiiiAiiiiiiiiii#",
                "#iiciiiiiiiiiiiiiiiicii#",
                "#iirrrrrrrrrrrrrrrrrrii#",
                "#iiriiiiiiiiiiiiiiiirii#",
                "#iirirrrrrrrrrrrrrririi#",
                "#iirirrrrrrrrrrrrrririi#",
                "#iiriiiiiiiiiiiiiiiirii#",
                "#iirrrrrrrrrrrrrrrrrrii#",
                "#iiciiiiiiiiiiiiiiiicii#",
                "#iiLiiLiiLiiiiLiiLiiLii#",
                "#iiFiiFiiFiiiiFiiFiiFii#",
                "#iiiiiiiiiiiiiiiiiiiiii#",
                "########################"
            },
            new string[]{
                "TTTTTTTTTTTTTTTTTTTTTTTT",
                "TT..T.TT.TT.T.T.T.T..TTT",
                "T.P==.FFF.FFF..........T",
                "T.===.FMF.FSF..gggggg..T",
                "T.===l======l=.gggggT..T",
                "T.DD==========.ggggggT.T",
                "T.===l===N====Tgggggg..T",
                "TTT.....D.D.==.gggggT..T",
                "T.FFF....ggg==.gTgggg..T",
                "T.FJF....ggg=l.......l.T",
                "T.===....ggg=====l====PT",
                "T........ggg..D........T",
                "T...T....ggg...ggggg...T",
                "T..T.....ggg...ggggg..TT",
                "TTT....T.T...T.T..T..T.T",
                "TTTTTTTTTTTTTTTTTTTTTTTT"
            },
            new string[]{
                "########################",
                "#iiiiiiii#iiiiii#iiiiii#",
                "#iPiiiiii#qqqqqi#iiiiii#",
                "#iiiiiiii#qqqqqi#qqqqqi#",
                "#iiciiici#qqqqqi#qqqqqi#",
                "#iiiiMiiiiiiiiiiiqqqqqi#",
                "#iiiiiiii#iiiiii#qqqqqi#",
                "#iiciiici#iciici#iiiiii#",
                "#iiiiiiii#iiiiii#iciici#",
                "#iqqqqqii#iiiiii#irrrri#",
                "#iqqqqqiiiiiiiiiiirrrAi#",
                "#iqqqqqii#iiiiii#irrrri#",
                "#iqqqqqiiiiiiiiiiiciici#",
                "#iiiiiiii#iiiiii#iiiiii#",
                "#iiiiiiii#iiiiii#iiiiii#",
                "########################"
            }
        };
        static int Decode(char c){switch(c){case '.':return 0;case '=':return 1;case 'T':return 2;case '~':return 3;case 'g':return 4;case 'H':return 5;case 'M':return 6;case 's':return 7;case 'S':return 8;case 'N':return 9;case 'i':return 10;case '#':return 11;case 'P':return 12;case 'q':return 13;case 'A':return 14;case 'F':return 15;case 'B':return 16;case 'f':return 17;case 'l':return 18;case 'D':return 19;case 'r':return 20;case 'L':return 21;case 'c':return 22;case 'J':return 23;default:throw new System.ArgumentException("Unknown map tile "+c);}}
        public static int[,] Create(int zone){
            var rows=Layouts[Mathf.Clamp(zone,0,4)];var map=new int[Width,Height];
            for(int y=0;y<Height;y++){if(rows[y].Length!=Width)throw new System.InvalidOperationException("Invalid map width");for(int x=0;x<Width;x++)map[x,y]=Decode(rows[y][x]);}
            return map;
        }
        public static int Surface(int k,bool outdoor){
            if(k==0||k==1||k==3||k==4||k==10||k==13)return k;
            if(k==Bridge)return 3;
            if(k==2||k==Fence||k==Garden)return 0;
            return outdoor?1:10;
        }
        public static string Region(int zone,int x)=>zone==3?"Северный приют":zone==4?"Ледяное святилище":zone==1?"Кристальные руины":zone==2?"Дом исследователей":x>15?"Озёрная тропа":x>9?"Мшистая роща":"Долина истоков";
        static readonly int[] West={0,1,3,5,12,14,20};
        static readonly int[] East={2,4,13,16,17,21,22};
        static readonly int[] Ruins={3,15,17,18,19,21,23};
        static readonly int[] North={30,31,32,36,37,38,39,40,41,42,43,44};
        static readonly int[] Shrine={30,32,33,34,35,38,41,44,45,46,47,50};
        public static Creature Encounter(int zone,int x,bool night=false){
            var pool=zone==4?Shrine:zone==3?North:zone==1?Ruins:x>15?East:West;
            if(night&&(zone==0||zone==3)&&Random.value<.25f)pool=new[]{33,34,35};
            int level=zone==4?Random.Range(11,17):zone==3?Random.Range(8,13):zone==1?Random.Range(5,9):x>15?Random.Range(3,6):Random.Range(1,4);
            return new Creature(pool[Random.Range(0,pool.Length)],level);
        }
    }
}
