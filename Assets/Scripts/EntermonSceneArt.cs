using UnityEngine;
namespace Entermon {
    internal static partial class Visuals {
        // Mirror samples at the boundaries so the meadow has no abrupt tile seams.
        static int Fold(int p,int length){
            int t=p%(length*2);return t<length?t:length*2-1-t;
        }
        // Continuous, world-space landscape. No four-tile checkerboard, and no new textures per frame.
        internal static Texture2D Landscape(int[,] map,int zone){
            bool snow=zone==3;
            const int scale=28;int w=map.GetLength(0)*scale,h=map.GetLength(1)*scale;
            Color32[] brush=null;int bw=0,bh=0;
            var source=Resources.Load<TextAsset>("Expedition/Meadow");
            if(source){
                var sheet=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
                if(sheet.LoadImage(source.bytes)){
                    bw=sheet.width;bh=sheet.height;brush=sheet.GetPixels32();
                }
                UnityEngine.Object.Destroy(sheet);Resources.UnloadAsset(source);
            }
            var surface=Tex(w,h);var pixels=new Color32[w*h];
            var kinds=new int[map.GetLength(0),map.GetLength(1)];
            for(int y=0;y<map.GetLength(1);y++)for(int x=0;x<map.GetLength(0);x++){
                int k=World.Surface(map[x,y],true);kinds[x,y]=k==3?2:k==1?1:0;
            }
            Color grassDark=C(snow?"789da5":"3b6348"),grassMid=C(snow?"b0c9cc":"6c925b"),grassLight=C(snow?"dbe7db":"99b775");
            Color dirtDark=C(snow?"9a9e97":"8f7759"),dirtMid=C(snow?"c5c5b4":"c5a77c"),dirtLight=C(snow?"e6e2d4":"e0c79c");
            Color waterDeep=C("255873"),waterMid=C("357f91"),waterShallow=C("76b6b0"),shore=C("b9d1ad");
            if(zone==8){
                grassDark=C("47665d");grassMid=C("9ca577");grassLight=C("d7cd89");
                dirtMid=C("e0bd85");waterDeep=C("144567");waterMid=C("277e9c");waterShallow=C("81e4d8");
            }else if(zone==6){
                grassDark=C("194a41");grassMid=C("447e57");grassLight=C("98bc6d");
                waterDeep=C("164963");waterMid=C("23848b");waterShallow=C("90ded0");
            }else if(zone==5){
                grassMid=C("8aa35c");grassLight=C("c8c878");dirtMid=C("cc9863");
            }else if(snow){
                waterMid=C("5589ae");waterShallow=C("bbdeeb");shore=C("e5f7fa");
            }
            Color foam=C("dbf9f0"),shade=C("172f39");
            for(int py=0;py<h;py++)for(int px=0;px<w;px++){
                float x=(px+.5f)/scale,y=(py+.5f)/scale;int tx=px/scale,ty=py/scale;
                x+=.12f*Mathf.Sin(y*2.7f+x*.6f)+.05f*Mathf.Sin(y*6.2f);
                y+=.11f*Mathf.Sin(x*2.1f-y*.7f)+.04f*Mathf.Cos(x*7);
                float dg=100,dd=100,dw=100,canopy=100,roots=0;
                for(int yy=Mathf.Max(0,ty-1);yy<=Mathf.Min(map.GetLength(1)-1,ty+1);yy++)for(int xx=Mathf.Max(0,tx-1);xx<=Mathf.Min(map.GetLength(0)-1,tx+1);xx++){
                    float a=x-xx-.5f,b=y-yy-.5f,d=a*a+b*b;
                    if(map[xx,yy]==2)canopy=Mathf.Min(canopy,d);
                    if(map[xx,yy]==4)roots=Mathf.Max(roots,1.15f-1.6f*d);
                    switch(kinds[xx,yy]){case 0:dg=Mathf.Min(dg,d);break;case 1:dd=Mathf.Min(dd,d);break;default:dw=Mathf.Min(dw,d);break;}
                }
                float broad=SmoothNoise(px/57f,py/57f,19),grain=SmoothNoise(px/6f,py/6f,37);
                float ripple=(SmoothNoise(px/11f,py/11f,71)-.5f)*.16f;
                float path=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((dd-dg+ripple+.07f)/.14f));
                float sea=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((dw-Mathf.Min(dd,dg)+ripple+.045f)/.09f));
                Color grass=Ramp(grassDark,grassMid,grassLight,.26f+broad*.47f+grain*.14f);
                Color dirt=Ramp(dirtDark,dirtMid,dirtLight,.28f+broad*.43f+grain*.13f);
                // Irregular cobble joints only in the central square, away from the grass transition.
                if(path>.85f&&x>=2&&x<13&&y>=4&&y<7){
                    int row=py/11;int u=(px+(row%2)*8)%17,v=py%11;
                    if(u==0||v==0)dirt=Color.Lerp(dirt,dirtDark,.55f);
                    else if(u==1||v==1)dirt=Color.Lerp(dirt,dirtLight,.55f);
                }else if(path>.9f&&Hash(px/2,py,91)%79==0)dirt=Color.Lerp(dirt,dirtDark,.45f);
                if(path<.1f&&Hash(px/2,py/2,44)%37==0)grass=Color.Lerp(grass,grassDark,.36f);
                if(brush!=null){
                    int u=Fold(px*3,bw*84/100),v=Fold(py*3,bh*28/100);
                    Color leaf=brush[(bh-1-v)*bw+u];
                    float l=leaf.grayscale;
                    Color meadow=Ramp(grassDark,grassMid,grassLight,Mathf.Clamp01((l-.23f)*1.6f));
                    grass=Color.Lerp(grass,snow?meadow:Color.Lerp(meadow,leaf,zone==0?.72f:.34f),.86f);
                    int sx=Fold(px*3,bw*54/100)+bw/9,sy=Fold(py*3,bh*22/100)+bh/3;
                    Color stone=brush[(bh-1-sy)*bw+sx];
                    float plaza=Mathf.Clamp01(Mathf.Min(Mathf.Min(x-1,14-x),Mathf.Min(y-3,8-y)));
                    dirt=Color.Lerp(dirt,stone,snow?.24f:.31f+.64f*plaza);
                }
                float depth=Mathf.Clamp01((Mathf.Min(dd,dg)-dw)*.75f);
                Color water=Color.Lerp(waterShallow,Color.Lerp(waterMid,waterDeep,depth),depth);
                if(brush!=null){
                    int waveX=bw-1-Fold(px*2,bw/60),waveY=Fold(py*2,bh-1);
                    water=Color.Lerp(water,brush[(bh-1-waveY)*bw+waveX],snow?.18f:.46f);
                }
                float wave=SmoothNoise(px/13f,py/3f,57);if(wave>.78f)water=Color.Lerp(water,waterShallow,.28f);
                if(sea>.1f&&sea<.85f)water=Color.Lerp(water,shore,.42f);
                // Narrow wet margins, broken foam and dappled light along the tree line.
                float edge=dw-Mathf.Min(dd,dg);
                if(edge>0&&edge<.27f)grass=Color.Lerp(grass,shore,.46f*(1-edge/.27f));
                if(edge<0&&edge>-.18f&&grain>.47f)water=Color.Lerp(water,foam,.48f);
                if(path>.78f&&grain>.72f)dirt=Color.Lerp(dirt,dirtLight,.28f);
                Color c=Color.Lerp(Color.Lerp(grass,dirt,path),water,sea);
                // Feather the ground shade across neighbouring tufts, independent of wind.
                if(roots>0&&kinds[tx,ty]==0)c=Color.Lerp(c,snow?grassDark:shade,Mathf.Clamp01(roots)*(.23f+.16f*grain));
                if(canopy<1.6f)c=Color.Lerp(c,shade,(1-canopy/1.6f)*(.18f+.22f*grain));
                pixels[(h-1-py)*w+px]=(Color32)c;
            }
            surface.SetPixels32(pixels);surface.Apply(false,true);return surface;
        }
        internal static Texture2D SceneProp(int kind,bool snow){
            var t=Tex(96,112);R(t,0,0,96,112,Color.clear);
            Color ink=C("263843"),wood=C("76583f"),light=C("c8a373"),stone=C("7d8a93"),pale=C("c8c9b3");
            if(kind==World.Lamp){
                E(t,48,100,18,5,new Color(.07f,.11f,.13f,.32f));
                Poly(t,ink,35,100,41,92,55,92,61,100,60,104,36,104);R(t,39,99,18,3,stone);
                R(t,44,32,8,66,ink);R(t,46,34,4,62,wood);R(t,47,37,1,55,light);
                Poly(t,ink,28,34,34,16,62,16,68,34,61,58,35,58);Poly(t,C("a96e46"),31,33,36,19,60,19,65,33,59,55,37,55);
                R(t,37,34,22,18,C("d4a454"));R(t,40,36,16,14,C("ffe0a2"));R(t,47,35,3,17,wood);R(t,33,31,30,3,ink);
                Poly(t,ink,28,21,48,8,68,21);Poly(t,stone,34,20,48,11,62,20);R(t,36,20,24,2,light);
                if(snow)R(t,36,19,24,2,C("e4eee6"));
            }else if(kind==World.Fence){
                E(t,48,100,42,5,new Color(.05f,.1f,.12f,.25f));
                for(int j=0;j<2;j++){int y=66+j*14;R(t,3,y,90,8,ink);R(t,5,y+1,86,5,wood);R(t,5,y+1,86,1,light);}
                for(int x=9;x<91;x+=38){Poly(t,ink,x,97,x,56,x+7,49,x+15,56,x+15,97);Poly(t,wood,x+2,95,x+2,57,x+7,52,x+12,57,x+12,95);R(t,x+3,57,3,36,light);if(snow)R(t,x+3,55,9,3,C("e3eae2"));}
            }else if(kind==World.Garden){
                E(t,48,87,42,15,C("39563e"));E(t,48,84,38,12,C(snow?"6e8784":"76634c"));
                for(int i=0;i<9;i++){int x=13+i*9,y=79+(i%3)*6;L(t,x,y,x+2,y-13,2,C("427355"));L(t,x,y-4,x-5,y-10,2,C("79a56a"));L(t,x+1,y-6,x+6,y-11,2,C("9ebd79"));
                    Color petal=C(i%3==0?"dca3b0":i%3==1?"e4ca83":"f1ddbd");E(t,x+2,y-13,5,4,C("654a54"));E(t,x+2,y-14,4,3,petal);P(t,x+2,y-14,C("f6e5ad"));}
                for(int i=0;i<8;i++){int x=13+i*10;E(t,x,98-(i%2),5,3,stone);R(t,x-2,96,4,1,pale);}
            }else if(kind==World.Bookshelf){
                E(t,48,101,41,5,new Color(.04f,.08f,.1f,.4f));R(t,7,9,82,94,ink);R(t,10,12,76,88,wood);R(t,12,13,72,5,light);
                for(int row=0;row<4;row++){int y=20+row*19;R(t,15,y,66,15,C("413e40"));for(int i=0;i<9;i++){int x=16+i*7,h=9+Hash(i,row,12)%6;R(t,x,y+14-h,5,h,C(i%3==0?"a58c64":i%3==1?"59848a":"9e6261"));R(t,x+1,y+15-h,1,h-2,light);P(t,x+2,y+12,pale);}R(t,12,y+15,72,3,light);}
                R(t,10,96,76,4,light);
            }else if(kind==World.Column){
                E(t,48,101,30,7,new Color(.03f,.06f,.1f,.44f));Poly(t,ink,20,97,28,88,68,88,76,97,76,104,20,104);R(t,24,98,48,3,stone);
                R(t,32,21,32,68,ink);R(t,35,22,26,66,stone);R(t,37,24,7,62,pale);R(t,54,24,4,62,C("536473"));R(t,44,24,2,62,C("aab6b6"));
                Poly(t,ink,24,12,72,12,66,24,30,24);R(t,27,15,42,4,pale);R(t,31,20,34,2,stone);
                for(int i=0;i<4;i++){int y=32+i*12;L(t,36,y,42,y+2,1,C("667681"));}
                Gem(t,48,9,8,C("6eb5bf"),C("e6f4de"),ink);
            }
            return Done(t);
        }
        internal static Texture2D BridgeDeck(){
            var t=Tex(48,48);R(t,0,0,48,48,Color.clear);
            R(t,0,4,48,40,C("4b4038"));R(t,0,7,48,34,C("aa8054"));
            for(int x=0;x<48;x+=8){R(t,x,8,7,32,C("b98e60"));R(t,x,8,1,32,C("ddba83"));R(t,x+7,8,1,32,C("684d3c"));for(int i=0;i<3;i++){int y=10+Hash(x,i,12)%28;R(t,x+2,y,3,1,C("987348"));}P(t,x+3,11,C("55483f"));P(t,x+3,37,C("55483f"));}
            for(int y=3;y<=41;y+=38){R(t,0,y,48,5,C("514238"));R(t,0,y+1,48,2,C("d0ae7c"));R(t,2,y-2,5,8,C("66513e"));R(t,3,y-2,2,7,C("b68c60"));}
            return Done(t);
        }
        internal static Texture2D Carpet(bool ice){
            var t=Tex(48,48);R(t,0,0,48,48,C(ice?"365b77":"76525c"));
            Color rim=C(ice?"a5d2d3":"d3ad79"),core=C(ice?"507e99":"98636a");
            R(t,2,2,44,44,rim);R(t,4,4,40,40,core);
            Poly(t,rim,24,8,40,24,24,40,8,24);Poly(t,core,24,11,37,24,24,37,11,24);
            Gem(t,24,24,8,core,rim,C(ice?"365b77":"76525c"));return Done(t);
        }
        // Quiet framing with a thin metal edge and an inset enamel surface.
        internal static Texture2D ScenePanel(Color tint,bool pressed=false){
            var t=Tex(64,64);R(t,0,0,64,64,Color.clear);
            Color ink=C("091f26"),rim=C("b18b52"),accent=C("ffdb91"),baseColor=C("102c33");
            for(int y=0;y<64;y++)for(int x=0;x<64;x++){
                int dx=Mathf.Min(x,63-x),dy=Mathf.Min(y,63-y),d=Mathf.Min(dx,dy);
                if(dx+dy<8)continue;
                Color c=d==0?ink:d==1?rim:d==2?Color.Lerp(ink,rim,.35f):Color.Lerp(tint,baseColor,(pressed ? .36f : .13f)+y/220f);
                if(dx+dy==9)c=accent;
                if(d>2&&d<6&&y<8)c=Color.Lerp(c,ink,pressed?.12f:.48f);
                if(d==3&&y>55)c=Color.Lerp(c,accent,pressed?.08f:.34f);
                if(d>5)c=Color.Lerp(c,ink,.07f*(1+Mathf.Sin(y*.32f)));
                P(t,x,y,c);
            }
            for(int j=0;j<4;j++){int x=j%2==0?6:57,y=j<2?6:57;R(t,x-2,y,5,1,rim);R(t,x,y-2,1,5,rim);P(t,x,y,accent);}
            R(t,13,4,38,1,Color.Lerp(tint,accent,.22f));return Done(t);
        }

    }
}
