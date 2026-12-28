using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
    internal sealed class CreatureAnimation {
        internal enum Motion { Idle, Breathe, Sleep, Joy, Hurt, Attack, Skill, Guard, Dodge, Stun, Victory, Defeat, Capture, Evolve }
        internal const int Frames=6, Count=14;
        internal static readonly string[] Names={"Ожидание","Дыхание","Сон","Радость","Урон","Удар","Стихия","Защита","Уклонение","Оглушение","Победа","Поражение","Поимка","Эволюция"};
        readonly Dictionary<int,Texture2D[]> cache=new Dictionary<int,Texture2D[]>();
        readonly Queue<int> order=new Queue<int>();
        readonly Texture2D[] sources;
        readonly Texture2D[][] leaps=new Texture2D[3][];
        Texture2D[] strikes;
        internal CreatureAnimation(Texture2D[] source){sources=source;}
        internal Texture2D Frame(int id,Motion motion,int frame,bool rare=false){
            frame=Mathf.Clamp(frame,0,Frames-1);
            if(!rare&&id<3&&motion==Motion.Attack){
                if(strikes==null)strikes=Expedition.Sheet("Strikes",6,3,128);
                var pose=strikes[id*Frames+frame];
                if(pose)return pose;
            }
            int key=(id+(rare?Rules.Dex.Length:0))*Count+(int)motion;
            if(!cache.TryGetValue(key,out var strip)){
                if(order.Count>=16)Release(order.Dequeue());
                order.Enqueue(key);
                strip=new Texture2D[Frames];
                Color32[] rest,action;
                if(id>=60){
                    rest=WildArt.Render(id,false);action=WildArt.Render(id,true);
                }else{
                    rest=sources[id].GetPixels32();
                    int page=id/20;
                    if(leaps[page]==null)leaps[page]=Expedition.Sheet("Leap"+page,5,4,128);
                    var leap=leaps[page][id%20];
                    action=leap?leap.GetPixels32():rest;
                }
                if(rare){
                    Discovery.Iridescent(rest,id);
                    if(action!=rest)Discovery.Iridescent(action,id);
                }
                for(int i=0;i<Frames;i++){
                    var t=new Texture2D(128,128,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                    t.SetPixels32(Pixels(rest,action,id,motion,i));
                    t.Apply(false,true);strip[i]=t;
                }
                cache.Add(key,strip);
            }
            return strip[frame];
        }
        internal void Prepare(int id){
            Frame(id,Motion.Idle,0);Frame(id,Motion.Attack,0);Frame(id,Motion.Hurt,0);
        }
        static readonly float[] Arc={0,.42f,.89f,1,.62f,.1f};
        static readonly float[] Wave={0,.75f,1,.1f,-1,-.65f};
        internal static Color32[] Pixels(Color32[] rest,Color32[] action,int id,Motion m,int f){
            float a=Arc[f],v=Wave[f],u=f/5f;
            float dx=0,dy=0,sx=1,sy=1,lean=0,flash=0;
            bool key=false;
            switch(m){
                case Motion.Idle:dy=2*v;lean=2*v;break;
                case Motion.Breathe:sy+=.035f*v;sx-=.022f*v;break;
                case Motion.Sleep:sy=.72f+.022f*v;sx=1.02f;lean=-5;break;
                case Motion.Joy:key=f==2||f==3;dy=11*a;sy=.93f+.07f*a;lean=4*v;break;
                case Motion.Hurt:dx=7*a;lean=6*a;sy-=.13f*a;flash=.55f*a;break;
                case Motion.Attack:key=f>=2&&f<=4;dx=f==1?4:-6*a;dy=5*a;sy=f==1?.84f:1;break;
                case Motion.Skill:key=f>=2&&f<=4;dy=9*a;flash=.45f*a;lean=-4*v;break;
                case Motion.Guard:sy-=.21f*a;sx-=.06f*a;dx=4*a;lean=-5*a;break;
                case Motion.Dodge:dx=11*a;sy-=.25f*a;lean=8*v;dy=6*a;break;
                case Motion.Stun:lean=8*v;sy=.91f+.03f*v;dx=-3*v;break;
                case Motion.Victory:key=f>=2&&f<5;dy=8*a;sy=.93f+.07f*a;flash=.16f*a;break;
                case Motion.Defeat:sy-=.72f*u;lean=7*u;dx=4*u;break;
                case Motion.Capture:sx=sy=1-.84f*u;dy=52*u;flash=u;break;
                case Motion.Evolve:key=f==2||f==4;flash=.85f*a;dy=7*a;sx=sy=.92f+.08f*a;break;
            }
            var src=key?action:rest;
            var dst=new Color32[128*128];
            int family=Family(id);
            for(int y=0;y<128;y++){
                float h=(y-dy)/sy;
                for(int x=0;x<128;x++){
                    float xx=(x-64-dx-lean*h/128)/sx+64;
                    float yy=h;
                    if(m==Motion.Idle||m==Motion.Breathe){
                        float side=Mathf.Abs(xx-64)/64;
                        if(family==1||family==5)yy-=v*side*6;
                        else if(family==0||family==3)xx-=v*side*h*.035f;
                        else yy-=v*h*.018f;
                    }
                    int ix=(int)(xx+.5f),iy=(int)(yy+.5f);
                    if(ix<0||ix>=128||iy<0||iy>=128)continue;
                    var p=src[iy*128+ix];
                    if(p.a==0)continue;
                    if(flash>0){
                        p.r=(byte)(p.r+(255-p.r)*flash);
                        p.g=(byte)(p.g+((m==Motion.Hurt?155:248)-p.g)*flash);
                        p.b=(byte)(p.b+((m==Motion.Hurt?130:255)-p.b)*flash);
                    }
                    if(m==Motion.Sleep||m==Motion.Defeat){
                        p.r=(byte)(p.r*.76f);p.g=(byte)(p.g*.83f);
                    }
                    dst[y*128+x]=p;
                }
            }
            return dst;
        }
        void Release(int key){
            foreach(var t in cache[key])Object.Destroy(t);
            cache.Remove(key);
        }
        internal void Retain(int ally,int enemy){
            int n=order.Count;
            while(n-->0){
                int k=order.Dequeue(),id=(k/Count)%Rules.Dex.Length;
                if(id==ally||id==enemy||id<3)order.Enqueue(k);else Release(k);
            }
        }
        static int Family(int id){
            if(id>=60){switch(id%10){case 0:case 9:return 0;case 1:case 4:return 1;case 3:case 5:case 7:return 2;case 2:case 8:return 3;default:return 5;}}
            int root=id>=45?id-15:id>=24&&id<30?id-12:id>=6&&id<12?id-6:id;
            switch(root){case 4:case 20:case 33:case 38:case 44:return 1;
            case 3:case 15:case 19:case 23:case 41:case 43:return 2;
            case 2:case 13:case 17:case 22:case 31:case 42:return 3;
            case 5:case 14:case 36:case 39:return 4;
            case 0:case 1:case 12:case 16:case 21:case 30:case 34:case 40:return 0;
            default:return 5;}
        }
    }
}
