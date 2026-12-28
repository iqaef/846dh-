using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    Texture2D hamlet, vistas, floors;
    void LoadScenicArt(){
        floors=Resources.Load<Texture2D>("Expedition/Floors");
        hamlet=Resources.Load<Texture2D>("Expedition/Hamlet");
        vistas=Resources.Load<Texture2D>("Expedition/Vistas");
    }
    int ScenicCell(int k,int x,int y){
        if(!hamlet||!World.Outside(data.zone)||data.zone==3)return -1;
        if(k==2){
            int seed=(x*739+y*421+x*y*113)%101;
            if(seed<15)return -1;
            if((x>0&&map[x-1,y]==3)||(x+1<MapW&&map[x+1,y]==3))return 3;
            return seed<60?0:seed<78?1:seed<92?2:3;
        }
        return k==5?4:k==6?5:k==8?6:k==World.House?7:-1;
    }
    void ScenicSprite(Rect r,int cell,Texture2D fallback){
        if(cell<0){GUI.DrawTexture(r,fallback);return;}
        GUI.DrawTextureWithTexCoords(r,hamlet,new Rect(cell%4*.25f+.001f,cell<4?.533f:.015f,.248f,cell<4?.466f:.49f));
    }
    void SkyStage(Rect r){
        int arena=ArenaIndex();
        if(!vistas){GUI.DrawTexture(r,arenas[arena]);return;}
        int cell=arena==6||arena==7?3:arena==4||arena==5||arena==8?2:arena==1||data.zone==6?1:0;
        GUI.DrawTextureWithTexCoords(r,vistas,new Rect(cell%2*.5f+.004f,cell<2?.504f:.004f,.492f,.492f));
        if(Night&&cell<2)Fill(r,new Color(.05f,.09f,.27f,.43f));
    }
    void InteriorTile(Rect tile,int x,int y){
        int z=data.zone;
        int cell=z==2||z==10?0:z==4?3:z==7?2:1;
        const float span=.492f/6;
        float u=x%6,v=y%6;
        bool flipX=(x/6)%2!=0,flipY=(y/6)%2!=0;
        GUI.DrawTextureWithTexCoords(tile,floors,new Rect(
            cell%2*.5f+.004f+(flipX?6-u:u)*span,
            (cell<2?.504f:.004f)+(flipY?1+v:5-v)*span,
            flipX?-span:span,flipY?-span:span));
    }
    void Wings(float t){
        if(!World.Outside(data.zone)||Night||weather!=0||data.zone==3||detail==0)return;
        for(int i=0;i<detail*2;i++){
            float x=Mathf.Repeat(i*253+t*19+18*Mathf.Sin(t+i),748)-13;
            float y=93+(i*137)%291+13*Mathf.Sin(t*1.7f+i)+4*Mathf.Sin(t*4);
            float w=1+4*Mathf.Abs(Mathf.Cos(t*10+i));
            Color hue=i%2==0?Art.C("ffbf55"):Art.C("86f9ef");
            Fill(new Rect(x-w,y,w,4),hue);Fill(new Rect(x+1,y,w,4),hue);
            Fill(new Rect(x,y+1,1,5),Art.C("293241"));
        }
    }
    void Ribbon(Rect r){
        Fill(new Rect(r.x+2,r.y+4,r.width,r.height),new Color(.02f,.06f,.09f,.36f));
        Fill(r,new Color(.035f,.115f,.15f,.91f));
        Fill(new Rect(r.x,r.y,3,r.height),Art.C("efc07b"));
        Fill(new Rect(r.x+3,r.y,r.width-3,1),new Color(1,.87f,.62f,.54f));
    }
    void RoamHud(){
        float x=data.x-cameraOrigin.x<5&&data.y-cameraOrigin.y<3?255:12;
        Ribbon(new Rect(x,10,224,64));
        Portrait(Ally,new Rect(x+8,17,48,48));
        HudText(x+62,14,156,Ally.DisplayName+" · "+Ally.Level);
        Bar(x+63,39,150,Ally.HP/(float)Ally.MaxHP,Art.C("73d6a0"));
        ScriptLine(new Rect(x+63,51,150,20),Ally.HP+" / "+Ally.MaxHP+" HP",14,"fff1cb");
        float rx=x==12?246:489;
        Ribbon(new Rect(rx,10,243,64));
        HudText(rx+10,13,226,region+"  "+data.x+", "+data.y);
        ScriptLine(new Rect(rx+10,35,221,17),ClockLabel+" · "+SkyName,14,"afdcd7");
        ScriptLine(new Rect(rx+10,52,224,18),"Монеты "+data.coins+"    Капсулы "+data.capsules,14,"ffdc99");
        if(Event.current.rawType==EventType.MouseUp)dx=dy=0;
        Color old=GUI.color;GUI.color=new Color(1,1,1,data.x-cameraOrigin.x<4.5f&&data.y-cameraOrigin.y>7?.30f:.78f);
        Direction(new Rect(77,330,62,55),"▲",0,-1);
        Direction(new Rect(13,386,62,55),"◀",-1,0);
        Direction(new Rect(141,386,62,55),"▶",1,0);
        Direction(new Rect(77,442,62,55),"▼",0,1);
        GUI.color=old;
    }
    void Impact(float p){
        if(detail==0||p<.62f||p>=1)return;
        float q=(p-.62f)/.38f;
        Color hue=lastSkill?Visuals.ElementColor(effectElement):Art.C("ffe7af");
        hue.a=1-q;
        float x=animSide==1?748:217,y=animSide==1?224:243;
        float r=22+q*80;
        DrawGlow(new Rect(x-r,y-r,2*r,2*r),hue);
        Color old=GUI.color;GUI.color=hue;
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6+q*.4f;
            float s=17-10*q;
            GUI.DrawTexture(new Rect(x+r*Mathf.Cos(a)-s/2,y+r*.73f*Mathf.Sin(a)-s/2,s,s),particles[(int)effectElement,i%2]);
        }
        GUI.color=old;
    }
 }
}
