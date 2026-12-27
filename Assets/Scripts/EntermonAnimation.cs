using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
    // All poses are rasterized from the native sprites once, never during a repaint.
    internal sealed class CreatureAnimation {
        internal enum Motion { Idle, Attack, Hurt }
        internal const int Frames=6;
        readonly Dictionary<int,Texture2D[]> cache=new Dictionary<int,Texture2D[]>();
        readonly Texture2D[] sources;
        internal CreatureAnimation(Texture2D[] source){sources=source;}
        internal Texture2D Frame(int id,Motion motion,int frame){
            int key=id*3+(int)motion;
            if(!cache.TryGetValue(key,out var strip)){
                strip=new Texture2D[Frames];
                for(int i=0;i<Frames;i++)strip[i]=Bake(sources[id],id,motion,i);
                cache.Add(key,strip);
            }
            return strip[Mathf.Clamp(frame,0,Frames-1)];
        }
        internal void Prepare(int id){
            Frame(id,Motion.Idle,0);Frame(id,Motion.Attack,0);Frame(id,Motion.Hurt,0);
        }
        static int Family(int id){
            int root=id>=45?id-15:id>=24&&id<30?id-12:id>=6&&id<12?id-6:id;
            switch(root){case 4:case 20:case 33:case 38:case 44:return 1;
            case 3:case 15:case 19:case 23:case 41:case 43:return 2;
            case 2:case 13:case 17:case 22:case 31:case 42:return 3;
            case 5:case 14:case 36:case 39:return 4;
            case 0:case 1:case 12:case 16:case 21:case 30:case 34:case 40:return 0;
            default:return 5;}
        }
        static Texture2D Bake(Texture2D source,int id,Motion motion,int frame){
            int w=source.width,h=source.height;var original=source.GetPixels32();var output=new Color32[w*h];
            float phase=frame/(float)(Frames-1),pulse=Mathf.Sin(phase*Mathf.PI),wave=Mathf.Sin(frame*Mathf.PI*2/Frames);
            int family=Family(id);
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                float nx=(x-w*.5f)/(w*.5f),ny=y/(float)(h-1);
                // Keep the ground shadow and feet anchored. Warp the upper body, tails and wings.
                float weight=Mathf.SmoothStep(0,1,Mathf.Clamp01((ny-.13f)/.72f));
                float sx=x,sy=y;
                if(motion==Motion.Idle){
                    sy-=wave*1.6f*weight;
                    if(family==1||family==5)sy-=wave*5f*Mathf.Abs(nx)*weight;
                    else if(family==0||family==3)sx-=wave*3f*Mathf.Abs(nx)*weight;
                    else if(family==4)sx-=wave*2.7f*weight;
                }else if(motion==Motion.Attack){
                    float strike=phase<.4f?-Mathf.Sin(phase/.4f*Mathf.PI)*.45f:Mathf.Sin((phase-.4f)/.6f*Mathf.PI);
                    sx+=strike*8f*weight;
                    sy+=pulse*(family==1||family==5?5f:2.5f)*weight;
                    if(family==1||family==5)sy-=pulse*7f*Mathf.Abs(nx)*weight;
                    else if(family==2)sx+=pulse*nx*3f*weight;
                }else{
                    sx-=pulse*5f*weight;
                    sy+=pulse*4f*weight;
                    sx+=pulse*nx*2f;
                }
                int ix=Mathf.RoundToInt(sx),iy=Mathf.RoundToInt(sy);
                if(ix<0||ix>=w||iy<0||iy>=h)continue;
                Color32 p=original[iy*w+ix];
                if(motion==Motion.Hurt&&p.a>120&&ny>.13f){
                    float flash=pulse*.32f;
                    p.r=(byte)Mathf.RoundToInt(Mathf.Lerp(p.r,255,flash));
                    p.g=(byte)Mathf.RoundToInt(Mathf.Lerp(p.g,210,flash));
                    p.b=(byte)Mathf.RoundToInt(Mathf.Lerp(p.b,195,flash));
                }
                output[y*w+x]=p;
            }
            var t=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            t.SetPixels32(output);t.Apply(false,true);return t;
        }
        internal void Retain(int ally,int enemy){
            var expired=new List<int>();
            foreach(var pair in cache){int id=pair.Key/3;if(id>2&&id!=ally&&id!=enemy)expired.Add(pair.Key);}
            foreach(int key in expired){foreach(var frame in cache[key])Object.Destroy(frame);cache.Remove(key);}
        }
    }
}
