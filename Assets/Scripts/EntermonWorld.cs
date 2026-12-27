using UnityEngine;
namespace Entermon {
    public static class World {
        public const int Width=24,Height=16;
        public static bool Walkable(int k)=>k==0||k==1||k==4||k==10||k==13;
        public static int[,] Create(int zone) {
            var map=new int[Width,Height];
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++){
                bool border=x==0||x==Width-1||y==0||y==Height-1;
                if(zone==0){
                    if(border)map[x,y]=2;
                    else if(x>=17&&x<=20&&y>=3&&y<=9)map[x,y]=3;
                    else if(y==5||x==5||y==10)map[x,y]=1;
                    else if((x*13+y*7)%11<2)map[x,y]=2;
                    else if(x>9&&y>5&&(x+y)%3!=0)map[x,y]=4;
                }else if(zone==1){
                    map[x,y]=border?11:((x==8||x==15)&&y!=5&&y!=10&&y!=12?11:((x*7+y*13)%6==0?13:10));
                }else if(zone==3){
                    map[x,y]=border?2:((y==5||y==10||x==5||x==18)?1:((x*11+y*7)%13<2?2:4));
                }else if(zone==4){
                    map[x,y]=border?11:((x==9||x==16)&&y!=5&&y!=10?11:((x+y*3)%5==0?13:10));
                }else {
                    map[x,y]=border?11:10;
                }
            }
            if(zone==0){
                for(int y=2;y<=7;y++)for(int x=2;x<=8;x++)map[x,y]=1;
                map[3,3]=5;map[4,3]=6;map[7,5]=7;map[6,3]=8;map[8,5]=9;
                map[22,10]=12;map[5,14]=12;map[5,13]=1;map[21,10]=1;map[3,4]=1;
            }else if(zone==1){
                map[2,2]=12;map[21,12]=14;map[20,12]=10;
                map[5,5]=6;map[5,6]=10;
            }else if(zone==3){
                for(int y=2;y<=7;y++)for(int x=2;x<=8;x++)map[x,y]=1;
                map[2,2]=12;map[4,3]=6;map[6,3]=8;map[8,5]=9;map[22,10]=12;map[21,10]=1;
            }else if(zone==4){
                map[2,2]=12;map[5,5]=6;map[5,6]=10;map[21,10]=14;
            }else {
                map[2,2]=12;map[5,3]=6;map[8,3]=9;map[12,3]=14;
            }
            return map;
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
