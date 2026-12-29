using UnityEngine;
namespace Entermon {
 internal static partial class Visuals {
    // All blade roots and contact shadows are immutable across the wind cycle.
    internal static Texture2D MeadowClump(int variant,int frame,bool snow,bool front){
        var t=Tex(48,48);R(t,0,0,48,48,Color.clear);
        Color dark=C(snow?"35586a":"27572e"),baseLeaf=C(snow?"548699":"437d32"),
              leaf=C(snow?"92c6cc":"88b941"),tip=C(snow?"e2faff":"d6e768");
        float wind=Mathf.Sin(frame*Mathf.PI/4);
        int count=front?4:9;
        for(int i=0;i<count;i++){
            int seed=variant*19+i+(front?250:0);
            int x=4+(i*13+Hash(seed,7,10)%8)%40;
            int y=front?39+Hash(seed,1,2)%7:12+i*3+Hash(seed,2,7)%4;
            int height=Mathf.Min(y-1,front?7+Hash(seed,4,8)%8:10+Hash(seed,4,8)%10);
            E(t,x,y,7,2,new Color(.035f,.15f,.08f,.48f));
            E(t,x,y-1,5,1,dark);
            for(int j=-2;j<=2;j++){
                int h=height-2*Mathf.Abs(j)-Hash(seed,j,5)%3;
                int sway=frame==8?(x<24?-6:6):Mathf.RoundToInt(wind*(1+h*.17f));
                if(frame==8)h=Mathf.Max(3,h*2/3);
                int foot=x+j,tx=foot+j*3+sway,ty=y-h;
                int mid=foot+j+sway/3;
                Color lit=Color.Lerp(baseLeaf,leaf,.48f+.12f*(2-j));
                // Tapered, two-tone leaves share a dark rooted base.
                for(int v=1;v<h;v++){
                    float a=v/(float)h;
                    int u=Mathf.RoundToInt(foot+(mid-foot)*2*a*(1-a)+(tx-foot)*a*a);
                    int radius=v+2>=h?0:v<3?1:2;
                    R(t,u-radius,y-v,1+radius*2,1,a<.22f?dark:baseLeaf);
                    if(a>.26f)R(t,u-radius,y-v,radius+1,1,a>.75f&&j<1?tip:lit);
                }
                P(t,tx,ty,j<1?tip:leaf);
            }
            if(!snow&&seed%13==1){R(t,x-1,y-6,3,2,C("ffe385"));P(t,x,y-7,C("fffbd3"));}
        }
        t.Apply(false,true);return t;
    }
    internal static Texture2D WindRose(){
        var t=Tex(192,192);
        Color brass=C("dfb768"),ink=C("091a2b"),teal=C("1b6370");
        for(int y=0;y<192;y++)for(int x=0;x<192;x++){
            float u=x-96,v=y-96,d=Mathf.Sqrt(u*u+v*v);
            float a=Mathf.Atan2(v,u);
            Color c=Color.clear;
            if(d<=88){
                c=Color.Lerp(ink,teal,.3f+.22f*Mathf.Cos(a*4));c.a=.81f;
                if(d>85||d<38)c=ink;
                if(d>82&&d<=85||d>37&&d<39)c=brass;
                if(d>73&&d<80&&Mathf.Cos(a*32)>.90f)c=brass;
                if(d>40&&d<74&&Mathf.Cos(a*4)<-.995f)c=teal;
            }
            P(t,x,y,c);
        }
        return Done(t);
    }
    internal static Texture2D CompassKey(int direction,bool held){
        var t=Tex(56,56);R(t,0,0,56,56,Color.clear);
        Color sun=C(held?"ffffff":"fff4be"),edge=C(held?"7aefff":"cf8d3e");
        for(int i=-16;i<=16;i++)for(int j=0;j<=22;j++){
            int side=Mathf.Abs(i);
            if(j<side||j>13+side/2)continue;
            int px=28+(direction<2?i:direction==2?j-11:11-j);
            int py=28+(direction>=2?i:direction==0?j-11:11-j);
            P(t,px,py,j==side||i<0?sun:edge);
        }
        return Done(t);
    }
 }
 public sealed partial class Game {
    Texture2D[,,,] reeds=new Texture2D[2,4,9,2];
    Texture2D[,] compass=new Texture2D[4,2];
    Texture2D panorama,rose;
    int loadedStage=-1;
    void InitFieldArt(){
        rose=Visuals.WindRose();
        for(int i=0;i<4;i++)for(int h=0;h<2;h++)compass[i,h]=Visuals.CompassKey(i,h==1);
    }
    void GrassAt(int x,int y,float ox,float oy,Vector2 hero,int snow,bool front){
        int kind=(x*17+y*31+x*y*3)&3;
        float px=x-ox,py=y-oy;
        bool touched=Mathf.Abs(x-hero.x)<.57f&&Mathf.Abs(y-hero.y)<.64f;
        if(snow==0){Underbrush(x,y,px*38,py*38,touched,front);return;}
        int f=touched?8:detail==0?0:Mathf.FloorToInt(Time.unscaledTime*6+x*.83f+y*.37f)%8;
        int layer=front?1:0;
        var tile=reeds[snow,kind,f,layer];
        if(!tile)reeds[snow,kind,f,layer]=tile=Visuals.MeadowClump(kind,f,snow==1,front);
        GUI.DrawTexture(new Rect(px*38-1,py*38-1,40,40),tile);
    }
    Texture2D StageArt(int cell){
        if(loadedStage==cell)return panorama;
        if(panorama)Destroy(panorama);
        loadedStage=cell;
        var asset=Resources.Load<TextAsset>("Expedition/Stage"+cell);
        if(!asset)return panorama=null;
        panorama=new Texture2D(2,2,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        if(!panorama.LoadImage(asset.bytes,true)){Destroy(panorama);panorama=null;}
        Resources.UnloadAsset(asset);return panorama;
    }
 }
}
