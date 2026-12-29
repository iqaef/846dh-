using System;
using UnityEngine;
namespace Entermon {
    internal static class Expedition {
        // Art is indexed from the top left. Unity reads RGBA rows bottom first.
        internal static Texture2D[] Sheet(string name,int columns,int rows,int side) {
            var result=new Texture2D[columns*rows];
            var asset=Resources.Load<TextAsset>("Expedition/"+name);
            if(!asset)return result;
            var bytes=asset.bytes;
            Resources.UnloadAsset(asset);
            if(bytes.Length!=columns*rows*side*side*4){
                Debug.LogWarning("Invalid atlas: "+name);
                return result;
            }
            var buffer=new byte[side*side*4];
            for(int i=0;i<result.Length;i++){
                int start=(rows-1-i/columns)*side*columns+i%columns;
                for(int y=0;y<side;y++)
                    Buffer.BlockCopy(bytes,(start+y*columns)*side*4,buffer,y*side*4,side*4);
                var t=new Texture2D(side,side,TextureFormat.RGBA32,false){
                    name=name+i,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                t.LoadRawTextureData(buffer);
                t.Apply(false,name!="Hero"&&name!="Strikes"&&!name.StartsWith("Face",StringComparison.Ordinal)&&!name.StartsWith("Dex",StringComparison.Ordinal)&&!name.StartsWith("Leap",StringComparison.Ordinal));
                result[i]=t;
            }
            return result;
        }
    }
    public sealed partial class Game {
        bool home=true,settings;
        int detail;
        Texture2D[] grove,items;
        static readonly string[] profiles={"Низкий","Средний","Высокий","Ультра"};
        void QualityLevel(int level){
            detail=Mathf.Clamp(level,0,3);
            Application.targetFrameRate=detail<2?30:60;
        }
        void LoadGallery(){
            LoadScenicArt();grove=Expedition.Sheet("Grove",4,4,128);
            items=Expedition.Sheet("Interior",4,4,128);
            arenas=Expedition.Sheet("Arenas",3,3,384);
            for(int i=0;i<9;i++)if(!arenas[i])arenas[i]=PaintedArt.Arena(i%5);
            monsters=new Texture2D[Rules.Dex.Length];
            for(int page=0;page<3;page++){
                var sprites=Expedition.Sheet("Dex"+page,5,4,128);
                for(int j=0;j<20;j++)monsters[page*20+j]=sprites[j]??PaintedArt.Creature(page*20+j);
            }
        }
        Texture2D Scenery(int k,int x,int y,Texture2D original){
            int z=data.zone;
            if(World.Outside(z)){
                if(k==2)return grove[(z==3?8:0)+(x*13+y*7+x*y*3)%(z==3?4:8)]??original;
                if(k==5||k==6||k==8||k==World.House)
                    return grove[k==5?15:k==6?14:k==8?13:12]??original;
                if(k==World.Lamp)return items[12]??original;
                if(k==World.Fence)return items[13]??original;
            }else{
                if(k==6)return items[z==2?2:6]??original;
                if(k==World.Bookshelf)return items[0]??original;
                if(k==World.Column)return items[z==2?3:z==4?5:4]??original;
                if(k==14)return items[z==2?1:z==4?5:4]??original;
                if(k==12)return items[7]??original;
            }
            return original;
        }
        int ArenaIndex(){
            if(arenaStage>=0)return League.Scenes[arenaStage];
            switch(data.zone){
                case 8:return 1;case 9:return 8;case 10:return 7;
                case 7:return 4;
                case 1:return bossBattle?5:4;
                case 2:return 8;
                case 3:return 6;
                case 4:return 7;
                default:return Night?3:data.x>=14?1:data.y>=10?2:0;
            }
        }
        void BattleBackdrop(){
            float time=Time.unscaledTime;
            GUI.BeginGroup(new Rect(0,0,960,365));
            float drift=detail>0?8*Mathf.Sin(time*.32f):0;
            if(passFight&&gorge)GUI.DrawTexture(new Rect(-14+drift,-92,988,556),gorge,ScaleMode.ScaleAndCrop);
            else SkyStage(new Rect(-14+drift,-92,988,556));
            if(detail>0){
                for(int i=0;i<detail*5;i++){
                    float x=Mathf.Repeat(i*193+time*15,960);
                    float y=Mathf.Repeat(i*71-time*8,365);
                    DrawGlow(new Rect(x,y,15,15),new Color(1,.86f,.55f,.5f));
                }

            }
            GUI.EndGroup();
        }
        void Atmosphere(){
            if(detail==0)return;
            GUI.BeginGroup(new Rect(20,50,722,456));
            float t=Time.unscaledTime;
            bool outside=World.Outside(data.zone);Wings(t);
            if(outside&&data.worldSteps%240<26)
                for(int i=0;i<3;i++)DrawGlow(new Rect(Mathf.Repeat(t*14+i*420,1300)-560,100+i*95,670,160),new Color(.84f,.94f,1,.19f));
            for(int i=0;i<detail*7;i++){
                float x=Mathf.Repeat(i*123+t*8+9*Mathf.Sin(t+i),722);
                float y=Mathf.Repeat(i*71+t*(Night?-5:12),456);
                if(outside&&weather==1)Fill(new Rect(x,y,5,1),new Color(.75f,.91f,1,.4f));
                else if(Night||!outside)DrawGlow(new Rect(x,y,17,17),new Color(.9f,1,.56f,.44f+.35f*Mathf.Sin(t*2+i)));
                else if(data.zone==0)Fill(new Rect(x,y,4,2),new Color(.96f,.79f,.28f,.7f));
            }
            GUI.EndGroup();
        }
    }
}
