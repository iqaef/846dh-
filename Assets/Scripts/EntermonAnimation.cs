using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
    internal sealed class CreatureAnimation {
        internal enum Motion { Idle, Breathe, Sleep, Joy, Hurt, Attack, Skill, Guard, Dodge, Stun, Victory, Defeat, Capture, Evolve }
        internal const int Frames=12, Count=14;
        internal static readonly string[] Names={"Ожидание","Дыхание","Сон","Радость","Урон","Удар","Стихия","Защита","Уклонение","Оглушение","Победа","Поражение","Поимка","Эволюция"};
        sealed class Clip {
            internal readonly Texture2D[] frames=new Texture2D[Frames];
            internal Color32[] rest,action;
        }
        readonly Dictionary<int,Clip> cache=new Dictionary<int,Clip>();
        readonly Queue<int> order=new Queue<int>();
        readonly Texture2D[] sources;
        readonly Texture2D[][] leaps=new Texture2D[3][];
        Texture2D[] strikes;
        internal CreatureAnimation(Texture2D[] source){sources=source;}
        internal Texture2D Frame(int id,Motion motion,int frame,bool rare=false){
            frame=Mathf.Clamp(frame,0,Frames-1);
            int key=(id+(rare?Rules.Dex.Length:0))*Count+(int)motion;
            if(!cache.TryGetValue(key,out var strip)){
                if(order.Count>=9)Release(order.Dequeue());
                order.Enqueue(key);
                strip=new Clip();
                cache.Add(key,strip);
            }
            if(strip.frames[frame])return strip.frames[frame];
            Color32[] pixels=null;
            if(id<3&&motion==Motion.Attack){
                if(strikes==null)strikes=Expedition.Sheet("Strikes",6,3,128);
                var pose=strikes[id*6+frame/2];
                if(pose){
                    var ink=pose.GetPixels32();
                    if(rare)Discovery.Iridescent(ink,id);
                    pixels=Pixels(ink,ink,id,motion,frame);
                }
            }
            if(pixels==null){
                if(strip.rest==null){
                    if(id>=60){
                        strip.rest=WildArt.Render(id,false);
                        strip.action=WildArt.Render(id,true);
                    }else{
                        strip.rest=sources[id].GetPixels32();
                        int page=id/20;
                        if(leaps[page]==null)leaps[page]=Expedition.Sheet("Leap"+page,5,4,128);
                        var leap=leaps[page][id%20];
                        strip.action=leap?leap.GetPixels32():strip.rest;
                    }
                    if(rare){
                        Discovery.Iridescent(strip.rest,id);
                        if(strip.action!=strip.rest)Discovery.Iridescent(strip.action,id);
                    }
                }
                pixels=Pixels(strip.rest,strip.action,id,motion,frame);
            }
            var t=new Texture2D(128,128,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            t.SetPixels32(pixels);
            t.Apply(false,true);
            return strip.frames[frame]=t;
        }
        internal void Prepare(int id){
            Frame(id,Motion.Idle,0);Frame(id,Motion.Attack,0);Frame(id,Motion.Hurt,0);
        }
        void Release(int key){
            foreach(var t in cache[key].frames)if(t){
                if(Application.isPlaying)Object.Destroy(t);
                else Object.DestroyImmediate(t);
            }
            cache.Remove(key);
        }
#if UNITY_EDITOR
        internal void DisposeAudit(){
            while(order.Count>0)Release(order.Dequeue());
            foreach(var sheet in new[]{sources,strikes,leaps[0],leaps[1],leaps[2]})
                if(sheet!=null)foreach(var t in sheet)if(t)Object.DestroyImmediate(t);
        }
#endif
        internal void Retain(int ally,int enemy){
            int n=order.Count;
            while(n-->0){
                int k=order.Dequeue(),id=(k/Count)%Rules.Dex.Length;
                if(id==ally||id==enemy||id<3)order.Enqueue(k);else Release(k);
            }
        }
        // Profiles follow the dex in rows of ten. Evolved forms can change anatomy.
        // P paws, W wings, S swimmer, H heavy, F floating, C claws, R coils, B bouncing.
        const string Rig =
            "PPBHWPPPSH"+"WFPFPCPFHP"+"WPSHPFPCPF"+
            "PWPWPRWBWB"+"HCSPWPFPWP"+"WWBWBHCSPW"+
            "PWSHWHFCRP"+"PWSHWPFCRP"+"PWSCWHFCRR"+
            "PWSHWHFCRP"+"PWSHWPFCRP"+"PWSCWHFCRR";
        internal static int Sample(float progress){
            return Mathf.Clamp((int)(progress*Frames),0,Frames-1);
        }
        internal static int Loop(Motion m,float seconds,int id){
            float rate=m==Motion.Sleep?.44f:m==Motion.Breathe?.68f:m==Motion.Stun?1.8f:
                Rig[id]=='W'?1.48f:Rig[id]=='H'?.72f:Rig[id]=='F'?.82f:1.04f;
            // Offset breathing between neighbours and let the pace rise and fall gently.
            float beat=seconds*rate*(1+(id%5-2)*.035f);
            float offset=(id*7%13)/13f;
            float drift=.055f*Sin(beat*2.1f+offset*6.28f);
            return (int)((beat+offset+drift+1)*Frames)%Frames;
        }
        internal static int PreviewFrame(Motion m,float seconds,int id){
            if(m==Motion.Idle||m==Motion.Breathe||m==Motion.Sleep||m==Motion.Stun)
                return Loop(m,seconds,id);
            float duration=m==Motion.Attack||m==Motion.Hurt?.65f:m==Motion.Skill?.88f:1.12f;
            return Sample(seconds%(duration+.22f)/duration);
        }
        static readonly float[] Pulse={0,.09f,.32f,.61f,.88f,1,.97f,.81f,.56f,.29f,.08f,0};
        static readonly float[] Lunge={0,2,4,3,-2,-7,-8,-6,-3,-1,0,0};
        static readonly float[] Lift={0,-.04f,-.1f,-.14f,-.06f,.025f,.045f,.02f,-.045f,-.025f,-.01f,0};
        static float Sin(float v){return (float)System.Math.Sin(v);}
        internal static Color32[] Pixels(Color32[] rest,Color32[] action,int id,Motion m,int f){
            char rig=Rig[id];
            bool wing=rig=='W',heavy=rig=='H',floaty=rig=='F',coil=rig=='R',swim=rig=='S';
            float angle=f*(6.2831853f/Frames),v=Sin(angle),lag=Sin(angle-.92f);
            float a=Pulse[f],u=f/(Frames-1f),dx=0,dy=0,sx=1,sy=1,lean=0,flash=0;
            float power=heavy?.64f:wing?1.12f:1;
            float follow=Sin(angle*2+id*.71f);
            float flick=0;
            bool key=false;
            switch(m){
                case Motion.Idle:
                    dy=wing||floaty?4*v:0;
                    sy+=v*(heavy?.032f:.024f);
                    lean=lag*1.6f;
                    flick=follow*(heavy?1.1f:2.5f);
                    break;
                case Motion.Breathe:sy+=v*.046f;sx-=.022f*v;power*=.55f;break;
                case Motion.Sleep:sy=.72f+.022f*v;sx=1.02f;lean=-5;power*=.23f;break;
                case Motion.Joy:key=f>=4&&f<=7;dy=10*a;sy+=Lift[f];lean=4*v;break;
                case Motion.Hurt:dx=6*a;lean=4*a;sy-=.13f*a;flash=.55f*a;power*=-.65f;break;
                case Motion.Attack:key=f>=4&&f<=8;dx=Lunge[f];dy=power*4*a;sy+=Lift[f];lean=-3*a;power*=1.24f;break;
                case Motion.Skill:key=f>=5&&f<=8;dy=8*a;flash=.35f*a;lean=-4*v;sy+=Lift[f]*.65f;break;
                case Motion.Guard:sy-=.21f*a;sx-=.06f*a;dx=4*a;lean=-5*a;power*=.4f;break;
                case Motion.Dodge:dx=9*a;sy-=.25f*a;lean=6*v;dy=6*a;break;
                case Motion.Stun:lean=7*v;sy=.91f+.03f*v;dx=-3*v;break;
                case Motion.Victory:key=f>=4&&f<=8;dy=7*a;sy+=Lift[f];flash=.16f*a;lean=-3*a;break;
                case Motion.Defeat:sy-=.72f*u;lean=7*u;dx=4*u;power*=1-u;break;
                case Motion.Capture:sx=sy=1-.84f*u;dy=52*u;flash=u;break;
                case Motion.Evolve:key=f>=4&&f<=8;flash=.85f*a;dy=6*a;sx=sy=.92f+.08f*a;break;
            }
            if(m!=Motion.Idle&&m!=Motion.Breathe&&m!=Motion.Sleep&&m!=Motion.Stun)
                power*=a;
            var src=key?action:rest;
            var dst=new Color32[128*128];
            // Leave room for wing tips and recoil. Keep the feet on the same baseline.
            float scale=wing?.86f:.91f;
            if(m==Motion.Attack||m==Motion.Dodge)scale-=.05f*a;
            sx*=scale;sy*=scale;
            float wave=power*v,trail=power*lag;
            for(int y=0;y<128;y++){
                // Ease large displacements near the frame border without shrinking the silhouette.
                float vertical=Mathf.Clamp01(Mathf.Min(y,127-y)/16f);
                float h=(y-dy*vertical-3)/sy;
                if(h< -14||h>142)continue;
                float high=Mathf.Clamp01((h-48)/68),low=Mathf.Clamp01((47-h)/38);
                float ripple=power*Sin(angle-h*.048f+id*.37f);
                float shift=lean*h/128;
                if(coil)shift+=ripple*6*(1-low);
                if(floaty)shift+=ripple*5*low;
                if(heavy)shift+=trail*high*4;
                shift+=high*high*flick;
                for(int x=0;x<128;x++){
                    float horizontal=Mathf.Clamp01(Mathf.Min(x,127-x)/16f);
                    float xx=(x-64-(dx+shift)*horizontal)/sx+64,yy=h;
                    float origin=xx;
                    float side=(xx-64)/64,edge=side*side;
                    if(wing){
                        yy-=edge*(wave*10+trail*4+high*flick);
                        xx-=side*high*trail*5;
                    }else if(swim||coil){
                        yy-=edge*(side>0?trail*8+flick:wave*4);
                        xx-=ripple*edge*3;
                    }else if(rig=='C'){
                        yy-=edge*(wave*7+side*(trail*4+flick));
                        xx-=side*low*trail*5;
                    }else if(floaty){
                        yy-=edge*(trail*5+low*flick);xx-=side*low*wave*6;
                    }else{
                        // Offset the ears, muzzle and trailing plume independently of planted feet.
                        xx-=high*trail*(heavy?2:4);
                        yy-=(1-low)*edge*(side>0?trail*7+flick:wave*4);
                        if(rig=='B')yy-=high*wave*4;
                    }
                    xx=origin+(xx-origin)*horizontal;
                    yy=h+(yy-h)*vertical;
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
    }
}
