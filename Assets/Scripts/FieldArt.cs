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
    internal static Texture2D Enamel(Color tint,bool down=false){
        var t=Tex(72,48);
        var ink=C("081820");var brass=C("b27939");var gold=C("ffe3a2");
        for(int y=0;y<48;y++)for(int x=0;x<72;x++){
            int v=y-(down?3:0),dx=Mathf.Min(x,71-x),dy=Mathf.Min(v,46-v);
            int d=Mathf.Min(Mathf.Min(dx,dy),dx+dy-9);
            Color c=Color.clear;
            if(d>=0){
                c=ink;int top=down?43:42;
                int b=Mathf.Min(dx,Mathf.Min(v,top-v));
                b=Mathf.Min(b,dx+Mathf.Min(v,top-v)-9);
                if(b<0&&dx>3)c=C("4d3224");
                if(b==1||b==2)c=Color.Lerp(gold,brass,v/37f);
                if(b==3)c=C("433126");
                if(b>=4){
                    float shine=Mathf.Clamp01(1-v/43f);
                    c=Color.Lerp(ink,tint,down?.51f:.6f+.37f*shine);
                    if(!down&&v<20)c=Color.Lerp(c,C("a9fff1"),.07f);
                    if(b==4)c=Color.Lerp(c,v<18?gold:ink,down?.4f:.34f);
                    if(b==5&&v==5)c=Color.Lerp(c,Color.white,.22f);
                }
                if(b==0)c=ink;
            }
            P(t,x,y,c);
        }
        foreach(int x in new[]{8,63})foreach(int y in new[]{8,34}){
            int v=y+(down?3:0);
            E(t,x,v,3,3,ink);E(t,x,v,2,2,brass);P(t,x-1,v-1,gold);P(t,x,v,gold);
        }
        return Done(t);
    }
    internal static Texture2D CompassKey(int direction,bool held){
        var t=Tex(64,64);R(t,0,0,64,64,Color.clear);
        int y=held?33:29;
        E(t,32,34,29,29,C("081a23"));E(t,32,33,27,28,C("6d4326"));
        E(t,32,y,29,29,C("0c2229"));E(t,32,y,27,27,C("d59449"));
        E(t,32,y-1,26,26,C("ffe2a0"));E(t,32,y,24,24,C("102931"));
        E(t,32,y,22,22,C(held?"187d70":"265063"));E(t,32,y-4,19,16,C(held?"1f9a7e":"306577"));
        for(int j=-12;j<=12;j++){
            int a=Mathf.Abs(j)-8;
            int px=32+(direction<2?j:direction==2?a:-a);
            int py=y+(direction>=2?j:direction==0?a:-a);
            R(t,px-2,py-2,5,8,C("102532"));
        }
        for(int j=-12;j<=12;j++){
            int a=Mathf.Abs(j)-8;
            int px=32+(direction<2?j:direction==2?a:-a);
            int py=y+(direction>=2?j:direction==0?a:-a);
            R(t,px-2,py-3,5,6,C(held?"ffffff":"ffedbd"));
        }
        return Done(t);
    }
 }
 public sealed partial class Game {
    Texture2D[,,,] reeds=new Texture2D[2,4,9,2];
    Texture2D[,] compass=new Texture2D[4,2];
    Texture2D panorama;
    int loadedStage=-1;
    void InitFieldArt(){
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
