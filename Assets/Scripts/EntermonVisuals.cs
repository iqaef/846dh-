using System;
using UnityEngine;
namespace Entermon {
    internal static partial class Visuals {
        static Color C(string hex)=>Art.C(hex);
        static Texture2D Tex(int w,int h)=>new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        static void P(Texture2D t,int x,int y,Color c){if(x>=0&&y>=0&&x<t.width&&y<t.height)t.SetPixel(x,t.height-1-y,c);}
        static void R(Texture2D t,int x,int y,int w,int h,Color c){for(int j=Mathf.Max(0,y);j<Mathf.Min(t.height,y+h);j++)for(int i=Mathf.Max(0,x);i<Mathf.Min(t.width,x+w);i++)P(t,i,j,c);}
        static void E(Texture2D t,int cx,int cy,int rx,int ry,Color c){if(rx<=0||ry<=0)return;for(int y=cy-ry;y<=cy+ry;y++)for(int x=cx-rx;x<=cx+rx;x++){float a=(x-cx)/(float)rx,b=(y-cy)/(float)ry;if(a*a+b*b<=1)P(t,x,y,c);}}
        static void L(Texture2D t,int x,int y,int ex,int ey,int w,Color c){int dx=Mathf.Abs(ex-x),dy=-Mathf.Abs(ey-y),sx=x<ex?1:-1,sy=y<ey?1:-1,err=dx+dy;for(int i=0;i<2048;i++){R(t,x-w/2,y-w/2,w,w,c);if(x==ex&&y==ey)break;int e=2*err;if(e>=dy){err+=dy;x+=sx;}if(e<=dx){err+=dx;y+=sy;}}}
        static void Poly(Texture2D t,Color c,params int[] pts){int n=pts.Length/2;if(n<3)return;int lo=t.height,hi=0;for(int i=0;i<n;i++){lo=Mathf.Min(lo,pts[i*2+1]);hi=Mathf.Max(hi,pts[i*2+1]);}var xs=new float[n];for(int y=Mathf.Max(0,lo);y<=Mathf.Min(hi,t.height-1);y++){int count=0;for(int i=0,j=n-1;i<n;j=i++){int ay=pts[i*2+1],by=pts[j*2+1];if((ay>y)==(by>y))continue;xs[count++]=pts[i*2]+(y-ay)*(pts[j*2]-pts[i*2])/(float)(by-ay);}Array.Sort(xs,0,count);for(int i=0;i+1<count;i+=2){int x=Mathf.CeilToInt(xs[i]);R(t,x,y,Mathf.FloorToInt(xs[i+1])-x+1,1,c);}}}
        static int Hash(int x,int y,int seed){unchecked{uint h=(uint)(x*374761393+y*668265263+seed*69069);h=(h^(h>>13))*1274126177u;return (int)((h^(h>>16))&0x7fffffffu);}}
        static Texture2D Done(Texture2D t){t.Apply();return t;}
        internal static Color ElementColor(Element e){switch(e){case Element.Nature:return C("80c66e");case Element.Flame:return C("f28a53");case Element.Tide:return C("63c7e9");case Element.Stone:return C("b8a797");case Element.Spark:return C("f2ce63");case Element.Frost:return C("b7e9fa");case Element.Shadow:return C("b69be3");default:return C("f7e3a1");}}
        internal static Texture2D Ground(int kind,int v,bool snow){
            var t=Tex(32,32);Color baseC=snow?C("a5c8ce"):C("527b4c"),a=snow?C("d0e6e3"):C("75964d"),b=snow?C("719da9"):C("365a40");
            if(kind==1){baseC=snow?C("b7b6a0"):C("ba9367");a=snow?C("d8d1b3"):C("e2be86");b=snow?C("909b96"):C("957450");}
            if(kind==10||kind==11||kind==13){baseC=C("626678");a=C("8d929c");b=C("414658");}
            if(kind==3){baseC=C("286c90");a=C("78cccf");b=C("194a73");}
            R(t,0,0,32,32,baseC);
            for(int i=0;i<115;i++){int x=Hash(i,4,v)%32,y=Hash(i,9,v)%32;Color cl=i%3==0?a:Color.Lerp(baseC,b,.5f);R(t,x,y,i%7==0?3:1,1,cl);}
            if(kind==0||kind==4){for(int i=0;i<(kind==4?16:6);i++){int x=2+Hash(i,3,v)%28,y=4+Hash(i,8,v)%26;int h=kind==4?5+Hash(i,6,v)%6:3;L(t,x,y,x-2,y-h,1,b);L(t,x,y,x+2,y-h+1,1,a);R(t,x,y-2,1,3,b);if(kind==4)R(t,x+1,y-h,1,2,a);}if(v%3==0){E(t,7,23,2,1,b);P(t,7,21,C("f3d9a1"));P(t,8,22,C("f2efdc"));}}
            if(kind==3){for(int i=0;i<13;i++){int x=Hash(i,7,0)%29,y=(Hash(i,8,0)%31+v*3)%32;R(t,x,y,4+i%4,1,i%3==0?a:b);if(i%3==0)R(t,x+1,y+1,2,1,C("c4e8d9"));}}
            if(kind==10||kind==11||kind==13){for(int y=0;y<32;y+=8){R(t,0,y,32,1,b);R(t,0,y+1,32,1,a);for(int x=(y%16==0?0:8);x<32;x+=16)R(t,x,y,1,8,b);}if(kind==13){for(int i=0;i<3;i++){int x=8+i*7,y=15-i%2*4;Poly(t,C("355d75"),x-3,y+8,x-3,y,x,y-6,x+4,y,x+4,y+8);Poly(t,C("78c4d2"),x,y-6,x+4,y,x+1,y+7,x,y+1);L(t,x,y-4,x,y+3,1,C("e0f6e8"));}}}
            return Done(t);
        }
        static void Tree(Texture2D t,int x,int y,int radius,bool snow,int seed){
            Color ink=C("203b39"),trunk=C("574236"),light=C("a58050"),leaf=snow?C("597f85"):C("366447"),mid=snow?C("8fb9bb"):C("52894c"),hi=snow?C("d7e9de"):C("a8c867");
            E(t,x,y+radius/2,radius,radius/3,new Color(.08f,.16f,.12f,.35f));
            Poly(t,trunk,x-5,y+radius/2,x-2,y-8,x+4,y-8,x+7,y+radius/2,x+10,y+radius/2+3,x-11,y+radius/2+3);L(t,x+1,y-4,x+2,y+radius/2,2,light);
            E(t,x,y-radius/4,radius,radius,ink);E(t,x,y-radius/4-1,radius-2,radius-2,leaf);
            for(int i=0;i<18;i++){int dx=Hash(i,1,seed)%(radius*2)-radius,dy=Hash(i,2,seed)%(radius*2)-radius;if(dx*dx+dy*dy>radius*radius*.65f)continue;int rr=3+Hash(i,3,seed)%Mathf.Max(1,radius/3);E(t,x+dx,y-radius/4+dy,rr,rr-1,mid);E(t,x+dx-1,y-radius/4+dy-2,Mathf.Max(1,rr-2),Mathf.Max(1,rr-3),hi);}
            for(int i=0;i<12;i++){int dx=Hash(i,5,seed)%(radius*2)-radius,dy=Hash(i,6,seed)%(radius*2)-radius;if(dx*dx+dy*dy<radius*radius*.6f)R(t,x+dx,y-radius/4+dy,2,1,i%3==0?hi:leaf);}
        }
        internal static Texture2D Object(int kind,int v,bool snow){
            var t=Tex(64,80);R(t,0,0,64,80,Color.clear);Color ink=C("273642"),wood=C("72513c"),gold=C("d5ac6d"),stone=C("9d9a8b");
            if(kind==2){Tree(t,32,39,26,snow,v+17);}
            else if(kind==5||kind==6||kind==8){
                E(t,32,69,29,8,new Color(.06f,.12f,.1f,.42f));
                if(kind==8){R(t,7,32,50,37,ink);R(t,10,35,44,32,wood);R(t,12,49,40,4,gold);for(int i=0;i<5;i++){R(t,13+i*8,42,5,7,C(i%2==0?"87b8b0":"f0cc86"));R(t,14+i*8,42,2,2,C("e9edd6"));}Poly(t,ink,3,34,11,17,53,17,61,34);for(int i=0;i<8;i++){int x=6+i*7;Poly(t,C(i%2==0?"c86d55":"eed6a1"),x,34,x+4,18,x+10,18,x+7,34);}R(t,4,34,56,4,gold);R(t,10,55,3,15,ink);R(t,50,55,3,15,ink);}
                else {R(t,8,31,48,38,ink);R(t,10,33,44,34,C("d0bea1"));R(t,10,59,44,8,C("a69583"));for(int y=36;y<65;y+=8)R(t,11,y,42,1,C("b2a08a"));R(t,25,48,14,20,ink);R(t,28,51,8,16,wood);P(t,34,59,gold);for(int x=13;x<48;x+=32){R(t,x,43,9,10,ink);R(t,x+1,44,7,8,C("7bb9c2"));R(t,x+4,44,1,8,C("e0d2b1"));}Poly(t,ink,3,34,12,13,51,13,61,34);Poly(t,C(kind==6?"a94f48":"655c87"),5,32,14,15,49,15,59,32);for(int y=17;y<33;y+=5){L(t,13-(y-17)/2,y,50+(y-17)/2,y,1,C("de8a70"));for(int x=16+(y%3)*3;x<51;x+=9)R(t,x,y+1,1,3,C("654a53"));}R(t,5,32,54,4,wood);R(t,42,7,8,13,ink);R(t,43,8,6,12,stone);if(snow)R(t,14,14,35,3,C("e2efea"));if(kind==6){R(t,22,32,20,15,ink);R(t,23,33,18,13,C("e4e6d3"));R(t,30,35,4,9,C("4b9d8b"));R(t,26,38,12,3,C("4b9d8b"));}}
            }else if(kind==7){E(t,32,66,21,6,new Color(.08f,.12f,.1f,.38f));R(t,28,35,7,31,ink);R(t,29,35,4,31,wood);R(t,10,25,45,24,ink);R(t,12,27,41,20,gold);R(t,15,30,35,14,wood);L(t,20,34,45,34,2,gold);L(t,20,40,39,40,2,gold);}
            else if(kind==9){E(t,32,68,14,5,new Color(.08f,.12f,.1f,.4f));R(t,23,56,7,13,ink);R(t,35,56,7,13,ink);Poly(t,ink,21,40,42,40,47,61,17,61);Poly(t,C("795a92"),23,42,40,42,44,59,20,59);E(t,32,34,14,14,ink);E(t,32,35,11,10,C("e5bd95"));R(t,20,22,24,7,C("4f405d"));R(t,23,32,4,10,C("4f405d"));R(t,37,32,4,10,C("4f405d"));R(t,27,34,2,3,ink);R(t,35,34,2,3,ink);R(t,29,45,6,4,gold);}
            else if(kind==11){R(t,4,28,56,44,ink);R(t,6,30,52,40,C("626879"));for(int y=31;y<70;y+=10){R(t,6,y,52,2,C("3d4658"));R(t,6,y+2,52,1,C("9297a1"));for(int x=8+(y%20==1?0:10);x<57;x+=20)R(t,x,y,2,10,C("454e60"));}R(t,4,26,56,5,stone);}
            else if(kind==12||kind==14){E(t,32,68,26,7,new Color(.07f,.13f,.2f,.45f));if(kind==12){E(t,32,38,25,31,ink);E(t,32,38,21,27,C("838a91"));E(t,32,39,16,22,C("29435f"));E(t,32,40,13,19,C("4d88a6"));E(t,32,40,9,15,C("a8dfdf"));R(t,7,38,8,29,stone);R(t,49,38,8,29,stone);for(int i=0;i<7;i++){int x=16+Hash(i,2,v)%32,y=18+Hash(i,3,v)%40;P(t,x,y,C("e5f6db"));}}else{Poly(t,ink,9,61,15,50,49,50,55,61,55,68,9,68);R(t,14,61,36,5,stone);Poly(t,C("396e88"),32,11,48,31,40,53,24,53,16,31);Poly(t,C("8ed4df"),32,11,32,39,24,53,16,31);Poly(t,C("d4f4e5"),32,11,40,31,32,39);}}
            // Small architectural details fit the existing collision footprint.
            if(kind==5||kind==6){
                R(t,9,36,3,28,C("8b6b51"));R(t,52,36,3,28,C("8b6b51"));R(t,13,57,9,3,wood);R(t,43,57,9,3,wood);
                for(int x=14;x<53;x+=32){R(t,x,58,7,3,C("426d4e"));for(int i=0;i<3;i++){P(t,x+i*2,57,C("eadbb3"));P(t,x+i*2+1,56,C("c87987"));}}
                for(int i=0;i<4;i++){int x=26+i*3;R(t,x,53,1,13,C("ac8055"));}
                R(t,22,68,20,3,C("b2a08a"));R(t,20,71,24,2,C("776e64"));
                for(int i=0;i<5;i++){int x=16+i*7,y=21+(i%2)*5;L(t,x,y,x+3,y+1,1,C(snow?"e0eddf":"e09a7e"));}
            }else if(kind==8){
                R(t,7,53,50,3,gold);R(t,9,57,46,2,C("403d39"));for(int x=15;x<52;x+=9){R(t,x,60,1,8,C("b2875d"));}
                for(int i=0;i<4;i++){int x=14+i*10;R(t,x,42,5,8,ink);R(t,x+1,43,3,6,C(i%2==0?"67b9bc":"d8b274"));R(t,x+1,41,3,2,gold);}
                R(t,6,36,6,6,ink);R(t,7,37,4,4,C("ffde89"));
            }else if(kind==12){
                for(int i=0;i<5;i++){int x=10+i*11,y=28+Mathf.Abs(i-2)*8;R(t,x,y,3,2,C("d0c4a4"));}
                L(t,22,38,32,28,1,C("e4f8e9"));L(t,32,28,42,38,1,C("e4f8e9"));L(t,42,38,32,50,1,C("e4f8e9"));L(t,32,50,22,38,1,C("e4f8e9"));
            }else if(kind==11){for(int i=0;i<6;i++){int x=10+Hash(i,4,v)%43,y=37+Hash(i,6,v)%28;R(t,x,y,3,1,C("b0b0a7"));}}
            return Done(t);
        }
        internal static Texture2D Hero(int frame,int dir){
            var t=Tex(32,44);R(t,0,0,32,44,Color.clear);Color ink=C("243345"),coat=C("376e91"),hi=C("78bbcb"),skin=C("edbd8e"),hair=C("60483b"),boot=C("293c50");int left=frame==1?2:0,right=frame==2?2:0;
            E(t,16,39,12,4,new Color(.06f,.13f,.16f,.45f));R(t,8,28,7,11-left,ink);R(t,18,28,7,11-right,ink);R(t,10,29,4,8-left,coat);R(t,19,29,4,8-right,coat);R(t,6,37-left,10,4,boot);R(t,17,37-right,10,4,boot);R(t,8,37-left,6,1,hi);R(t,19,37-right,6,1,hi);
            Poly(t,ink,9,17,23,17,28,28,25,34,7,34,4,28);Poly(t,coat,10,18,22,18,25,27,23,32,9,32,7,27);R(t,10,20,3,11,hi);R(t,6,24,4,6,skin);R(t,23,24,4,6,skin);R(t,14,19,4,13,C("e8d9ae"));R(t,12,30,9,2,ink);
            E(t,16,12,13,12,ink);E(t,16,13,11,10,skin);R(t,7,7,18,5,hair);R(t,6,12,4,6,hair);R(t,22,12,4,6,hair);R(t,10,12,3,4,ink);R(t,20,12,3,4,ink);P(t,10,12,Color.white);P(t,20,12,Color.white);R(t,14,18,4,1,C("b87969"));
            Poly(t,ink,3,9,7,2,23,2,29,9,26,13,6,13);Poly(t,coat,5,8,8,3,22,3,26,8,25,10,6,10);R(t,10,4,11,4,C("d9e7dc"));R(t,13,5,4,2,hi);R(t,19,10,11,2,ink);
            if(dir==1){R(t,7,12,18,9,hair);R(t,8,19,16,13,ink);R(t,10,20,12,11,C("bd9258"));R(t,11,22,10,3,C("e6c27a"));R(t,14,25,4,4,woodColor());}
            if(dir>=2){int x=dir==2?5:21;R(t,8,12,16,9,hair);R(t,x,12,7,8,skin);R(t,x+3,13,2,4,ink);R(t,dir==2?21:6,19,6,12,C("bd9258"));R(t,dir==2?21:6,20,5,3,C("e6c27a"));}
            return Done(t);
        }
        static Color woodColor()=>C("79583d");
        internal static Texture2D Starter(int id){
            var t=Tex(80,80);R(t,0,0,80,80,Color.clear);Color ink=C("243344"),main=id==0?C("6ca65b"):id==1?C("d87142"):C("529ec8"),hi=id==0?C("c7de87"):id==1?C("ffd08a"):C("a5e5ea"),dark=Color.Lerp(main,ink,.5f),cream=C("f5e1b5");
            E(t,40,72,32,5,new Color(.1f,.16f,.2f,.4f));
            if(id==0){Poly(t,ink,48,52,52,25,61,13,71,4,76,23,74,40,63,55);Poly(t,main,50,51,54,26,62,15,71,7,73,23,71,39,62,52);Poly(t,hi,54,43,61,17,71,9,66,30);L(t,53,50,70,15,2,dark);L(t,61,34,70,31,1,hi);}
            else if(id==1){Poly(t,ink,49,55,55,37,53,24,65,30,62,14,72,4,70,23,78,32,75,47,62,57);Poly(t,C("e35e36"),52,53,58,37,56,29,67,35,65,18,72,10,72,26,76,34,72,45,61,54);Poly(t,C("ffa64b"),58,51,61,34,67,39,69,20,74,34,69,45);Poly(t,C("ffe3a2"),61,49,67,39,70,31,71,41,67,47);}
            else{Poly(t,ink,47,54,57,38,67,33,73,15,77,29,75,44,64,55);Poly(t,main,50,53,59,40,69,35,73,20,74,31,72,43,63,53);Poly(t,hi,61,43,70,36,73,24,73,34,67,47);}
            E(t,43,51,22,17,ink);E(t,43,50,20,15,dark);E(t,42,47,19,13,main);E(t,38,42,12,6,hi);
            for(int i=0;i<4;i++){int x=24+i*12;E(t,x,63,7,9,ink);E(t,x,62,5,7,i%2==0?main:dark);E(t,x-1,67,4,3,cream);L(t,x,66,x,69,1,dark);}
            E(t,27,34,23,22,ink);E(t,27,33,21,20,main);E(t,23,28,17,13,hi);
            if(id!=2){Poly(t,ink,9,27,3,5,12,8,24,21);Poly(t,main,10,24,6,8,13,12,21,22);Poly(t,cream,11,21,9,13,18,22);Poly(t,ink,32,20,43,4,49,8,48,29);Poly(t,main,35,21,44,8,46,11,45,26);Poly(t,cream,39,20,44,13,44,23);}
            else{for(int j=0;j<3;j++){int y=18+j*8;Poly(t,ink,12,y+5,0,y-3,3,y-9,19,y);Poly(t,hi,12,y+3,3,y-4,5,y-6,16,y);Poly(t,ink,42,y+5,60,y-8,63,y-3,48,y+8);Poly(t,hi,44,y+4,60,y-5,59,y,48,y+5);}}
            E(t,20,43,14,8,cream);E(t,32,43,10,7,cream);E(t,16,34,6,8,ink);E(t,17,34,4,6,id==0?C("477b3d"):id==1?C("a65d37"):C("615fa5"));E(t,15,31,2,2,Color.white);E(t,34,32,6,8,ink);E(t,34,33,4,6,id==2?C("615fa5"):dark);E(t,33,29,2,2,Color.white);E(t,25,41,3,2,ink);L(t,25,43,28,46,1,ink);L(t,28,46,33,43,1,ink);
            if(id==0){Poly(t,ink,20,18,22,5,30,1,35,9,30,20);Poly(t,hi,23,17,24,7,30,3,32,10,28,17);for(int i=0;i<4;i++)Poly(t,dark,15+i*8,47,20+i*8,53,23+i*8,45);}
            if(id==1){Poly(t,C("a84039"),18,19,22,6,28,14,36,4,38,14,32,22);Poly(t,C("ffbc61"),23,18,25,11,30,18,36,9,35,18);}
            if(id==2){for(int i=0;i<7;i++)E(t,40+Hash(i,1,3)%17,42+Hash(i,2,3)%12,1,1,hi);}
            return Done(t);
        }
        internal static Texture2D Arena(int zone){
            var t=Tex(456,150);bool cave=zone==1||zone==4,snow=zone==3;Color top=C(cave?"182c46":snow?"779fba":"547ca2"),bottom=C(cave?"56738b":snow?"d9e4dc":"efcda3");
            for(int y=0;y<150;y++)R(t,0,y,456,1,Color.Lerp(top,bottom,y/150f));
            if(!cave){E(t,344,25,18,18,C("f8e6b6"));for(int i=0;i<9;i++){int x=Hash(i,1,8)%456,y=10+Hash(i,3,8)%30;E(t,x,y,24,5,C("d2c8bc"));E(t,x-5,y-2,15,6,C("ebd8c3"));}}
            for(int layer=0;layer<3;layer++){Color cl=C(layer==0?"718da1":layer==1?"4f7887":"365d69");if(cave)cl=C(layer==0?"3b506b":layer==1?"34475e":"29394e");int[] p=new int[2*18];p[0]=0;p[1]=150;for(int i=0;i<16;i++){p[2+i*2]=i*31;p[3+i*2]=51+layer*16+Hash(i,layer,4)%29;}p[34]=456;p[35]=150;Poly(t,cl,p);}
            if(!cave){for(int i=0;i<24;i++){int x=i*21,y=83+Hash(i,5,7)%17;Tree(t,x,y,11+Hash(i,6,7)%7,snow,i+100);}Poly(t,C("4d8c9d"),220,79,244,79,231,96,274,111,250,124,184,124,225,107,206,95);L(t,238,83,225,96,3,C("bce3d6"));}
            else{for(int i=0;i<11;i++){int x=i*46+8,y=50+Hash(i,1,5)%31;Poly(t,C("25364d"),x-10,0,x+6,0,x+11,y,x+1,y+15);Poly(t,C("5f8da7"),x+3,15,x+7,y-4,x+1,y+7);}}
            if(zone==2){
                R(t,0,0,456,112,C("4b4857"));for(int y=4;y<112;y+=15){R(t,0,y,456,1,C("726977"));for(int x=(y%30==4?0:15);x<456;x+=30)R(t,x,y,1,15,C("353c50"));}
                for(int i=0;i<5;i++){int x=26+i*96;R(t,x,16,45,91,C("272c3e"));R(t,x+3,19,39,85,C("80604b"));for(int shelf=0;shelf<4;shelf++){int y=24+shelf*20;for(int book=0;book<7;book++){int xx=x+5+book*5;R(t,xx,y+Hash(book,shelf,i)%5,4,13,C((book+shelf)%3==0?"b0ad71":(book+shelf)%3==1?"6c9395":"a36d62"));}R(t,x+3,y+14,39,3,C("b79168"));}}
            }else if(!cave&&!snow){
                // Ruined stone arches overlooking the river valley.
                int x=282;R(t,x,60,8,35,C("647783"));R(t,x+38,60,8,35,C("647783"));E(t,x+23,59,23,21,C("647783"));E(t,x+23,61,15,14,C("557786"));R(t,x+9,60,28,18,C("557786"));R(t,x,83,8,12,C("526671"));R(t,x+38,83,8,12,C("526671"));L(t,x+2,57,x+14,43,2,C("a1a7a5"));L(t,x+24,39,x+40,51,2,C("a1a7a5"));
            }else if(zone==4){for(int i=0;i<7;i++){int x=32+i*63,y=90+Hash(i,4,8)%17;Gem(t,x,y-19,17,C("70a8be"),C("e2f5ee"),C("2e4767"));}}
            Color ground=C(zone==2?"8e7965":cave?"52586c":snow?"a3b8b6":"68844e");R(t,0,112,456,38,ground);
            for(int i=0;i<850;i++){int x=Hash(i,8,2)%456,y=112+Hash(i,7,3)%38;R(t,x,y,1+i%3,1,Color.Lerp(ground,C(i%2==0?"e0d7b3":"304e4d"),.25f));}
            E(t,106,132,58,10,C("435b58"));E(t,106,130,54,8,C(cave?"8c899e":snow?"dce4d9":"a8b475"));E(t,367,110,51,9,C("435b58"));E(t,367,108,48,7,C(cave?"8c899e":snow?"dce4d9":"a8b475"));
            if(!cave&&zone!=2){for(int i=0;i<12;i++){int x=i<6?Hash(i,4,1)%34:422+Hash(i,4,1)%34;Tree(t,x,104+Hash(i,5,1)%25,13+Hash(i,6,1)%7,snow,300+i);}}
            return Done(t);
        }
        internal static Texture2D Panel(Color tint,bool pressed=false){
            var t=Tex(32,32);R(t,0,0,32,32,Color.clear);Color gold=C("c8a772"),edge=C("635844"),shade=C("101d2e");
            for(int y=0;y<32;y++)for(int x=0;x<32;x++){int cut=Mathf.Min(x,31-x)+Mathf.Min(y,31-y);if(cut<5)continue;int d=Mathf.Min(Mathf.Min(x,31-x),Mathf.Min(y,31-y));Color c=d==0?edge:d==1?gold:d==2?C("eee0b0"):d==3?shade:Color.Lerp(tint,shade,(pressed ? .45f : .12f)+y/90f);P(t,x,y,c);}
            R(t,6,4,20,1,Color.Lerp(tint,gold,.4f));R(t,6,27,20,1,shade);return Done(t);
        }
        // Native-resolution creature artwork. Generated once on load.
        static void Gem(Texture2D t,int x,int y,int size,Color main,Color hi,Color ink){
            Poly(t,ink,x,y-size,x+size/2+1,y,x,y+size,x-size/2-1,y);
            Poly(t,main,x,y-size+2,x+size/2-1,y,x,y+size-2,x-size/2+1,y);
            Poly(t,hi,x,y-size+2,x,y,x-size/2+1,y);
        }
        static void Eye(Texture2D t,int x,int y,Color iris,Color ink,int size=5){
            E(t,x,y,size,size+1,ink);E(t,x,y+1,size-2,size-1,iris);E(t,x-1,y-2,2,2,Color.white);P(t,x+1,y+3,Color.Lerp(iris,Color.white,.6f));
        }
        static void Fur(Texture2D t,int x,int y,int rx,int ry,Color ink,Color dark,Color mid,Color hi){
            E(t,x,y,rx,ry,ink);E(t,x,y,rx-2,ry-2,dark);E(t,x-1,y-2,rx-3,ry-3,mid);E(t,x-rx/4,y-ry/3,Mathf.Max(1,rx/2),Mathf.Max(1,ry/3),hi);
        }
        static int Archetype(int id){
            int root=id>=45?id-15:id>=24&&id<30?id-12:id>=6&&id<12?id-6:id;
            switch(root){case 0:case 1:case 12:case 16:case 21:case 30:case 34:case 40:return 0;
            case 4:case 20:case 33:case 38:case 44:return 1;
            case 3:case 15:case 19:case 23:case 41:case 43:return 2;
            case 2:case 13:case 17:case 22:case 31:case 42:return 3;
            case 5:case 14:case 36:case 39:return 4;
            default:return 5;}
        }
        internal static Texture2D RefineCreature(int id){
            if(id<3)return Starter(id);
            var t=Tex(96,96);R(t,0,0,96,96,Color.clear);
            var species=Rules.Dex[id];bool evolved=Rules.IsEvolved(id);int shape=Archetype(id);
            Color ink=C("203040"),main=Color.Lerp(ElementColor(species.Type),C("53627a"),.24f),dark=Color.Lerp(main,ink,.5f),hi=Color.Lerp(main,C("fff0c8"),.55f),cream=C("ebdab7");
            main=Color.Lerp(main,C(id%3==0?"8581b1":id%3==1?"ba9f75":"77a8a2"),.12f);
            E(t,48,87,evolved?38:32,5,new Color(.07f,.13f,.19f,.35f));
            switch(shape){
            case 0:
                // Quadruped, large tail, distinct ears and paws.
                Poly(t,ink,58,66,70,46,71,26,81,12,89,29,86,52,75,71);
                Poly(t,main,61,64,73,45,74,27,81,16,86,30,83,51,74,67);
                Poly(t,hi,74,43,78,27,81,19,83,32,80,40);
                Fur(t,56,61,27,19,ink,dark,main,hi);
                for(int i=0;i<4;i++){int x=25+i*14;Fur(t,x,76,8,11,ink,dark,main,hi);R(t,x-3,80,6,3,cream);P(t,x,81,dark);}
                Poly(t,ink,19,37,8,9,20,13,35,29);Poly(t,main,20,33,12,14,20,18,31,29);
                Poly(t,cream,19,28,15,19,26,28);
                Poly(t,ink,42,29,57,9,62,20,57,43);Poly(t,main,45,30,56,14,59,21,55,39);Poly(t,hi,50,27,55,19,55,32);
                Fur(t,35,43,27,24,ink,dark,main,hi);E(t,25,55,15,8,cream);E(t,43,55,11,8,cream);
                Eye(t,24,42,main,ink,7);Eye(t,43,41,main,ink,6);E(t,33,53,4,3,ink);L(t,33,56,39,58,1,ink);
                for(int i=0;i<3;i++){int x=51+i*8;L(t,x,52,x+3,59,2,hi);}
                break;
            case 1:
                // Winged creatures, feathers shaped separately from the body.
                for(int i=0;i<5;i++){int y=18+i*9;Poly(t,ink,43,48,6+i*3,y,9+i*3,y+17,28+i*2,61);Poly(t,i%2==0?main:dark,42,49,10+i*3,y+4,13+i*3,y+16,29+i*2,58);L(t,15+i*3,y+10,33,51,2,hi);
                Poly(t,ink,54,49,90-i*3,y,87-i*3,y+18,66-i*2,61);Poly(t,i%2==0?main:dark,56,49,86-i*3,y+4,83-i*3,y+16,65-i*2,58);}
                Poly(t,ink,38,64,27,84,47,78,60,85,57,64);Poly(t,main,40,65,33,80,47,73,56,80,54,66);
                Fur(t,48,57,18,26,ink,dark,main,hi);E(t,45,63,9,13,cream);Fur(t,48,32,20,19,ink,dark,main,hi);
                Eye(t,39,31,main,ink,6);Eye(t,56,31,main,ink,6);Poly(t,ink,43,40,56,40,50,50);Poly(t,C("dfad62"),45,41,54,41,50,47);
                L(t,41,77,36,82,3,ink);L(t,55,77,60,82,3,ink);break;
            case 2:
                // Armored construct with faceted plates and individual joints.
                for(int i=0;i<5;i++){int x=17+i*14,y=15+(i%2)*8;Gem(t,x,y+10,14,main,hi,ink);}
                Fur(t,48,49,30,25,ink,dark,main,hi);
                for(int i=0;i<3;i++){int x=28+i*20;Poly(t,ink,x-10,32,x,23,x+10,32,x+11,49,x,58,x-11,49);Poly(t,main,x-8,33,x,26,x+8,33,x+9,47,x,54,x-9,47);L(t,x-7,35,x,28,2,hi);}
                Fur(t,13,60,11,19,ink,dark,main,hi);Fur(t,83,60,11,19,ink,dark,main,hi);Fur(t,30,74,13,13,ink,dark,main,hi);Fur(t,66,74,13,13,ink,dark,main,hi);
                Poly(t,ink,28,52,38,44,58,44,68,52,65,70,31,70);Poly(t,dark,31,53,40,47,56,47,65,53,62,67,34,67);
                R(t,36,54,9,5,hi);R(t,52,54,9,5,hi);Gem(t,48,70,8,main,hi,ink);break;
            case 3:
                // Amphibious or floating body, translucent fins and curled tail.
                for(int i=0;i<5;i++){int x=17+i*15;L(t,x,57,x+(i%2==0?6:-6),78,8,ink);L(t,x,57,x+(i%2==0?6:-6),77,5,dark);E(t,x+(i%2==0?6:-6),79,4,5,hi);}
                for(int i=0;i<3;i++){int y=24+i*10;Poly(t,ink,27,y,4,y-10,5,y+7,27,y+13);Poly(t,hi,25,y+1,8,y-6,9,y+5,25,y+10);Poly(t,ink,69,y,92,y-10,91,y+7,69,y+13);Poly(t,main,71,y+1,88,y-6,87,y+5,71,y+10);}
                Fur(t,48,45,28,28,ink,dark,main,hi);E(t,47,61,20,9,cream);Eye(t,35,43,main,ink,7);Eye(t,61,43,main,ink,7);L(t,43,56,48,59,1,ink);L(t,48,59,54,56,1,ink);
                for(int i=0;i<9;i++){int x=26+Hash(i,4,id)%44,y=24+Hash(i,5,id)%12;E(t,x,y,2,1,hi);}break;
            case 4:
                // Fungal / botanical creature with petals, roots and spotted crown.
                for(int i=0;i<5;i++){int x=20+i*14;L(t,x,65,x-4+i,82,9,ink);L(t,x,65,x-4+i,80,6,dark);}
                Fur(t,48,58,23,23,ink,dark,main,hi);
                for(int i=0;i<6;i++){int x=12+i*14,y=32+(i%2)*3;E(t,x,y,13,18,ink);E(t,x,y,11,16,main);E(t,x-2,y-5,6,7,hi);}
                E(t,48,27,34,22,ink);E(t,48,25,32,19,main);E(t,43,19,22,10,hi);for(int i=0;i<9;i++){int x=22+Hash(i,3,id)%52,y=14+Hash(i,4,id)%20;E(t,x,y,3+i%2,2,cream);}
                E(t,48,52,18,12,cream);Eye(t,40,51,main,ink,5);Eye(t,56,51,main,ink,5);L(t,45,59,51,59,2,dark);break;
            default:
                // Insect / spectral creature with segmented wings and antennae.
                for(int i=0;i<3;i++){int y=32+i*13;E(t,24,y,20-i*3,13,ink);E(t,23,y,17-i*3,10,main);L(t,10+i*2,y,38,y+3,1,hi);E(t,72,y,20-i*3,13,ink);E(t,73,y,17-i*3,10,dark);L(t,58,y+3,85-i*2,y,1,hi);}
                for(int i=0;i<3;i++)Fur(t,48,68-i*14,15+i,15,ink,dark,main,hi);
                Fur(t,48,28,22,19,ink,dark,main,hi);Eye(t,38,27,main,ink,7);Eye(t,58,27,main,ink,7);L(t,38,15,30,5,3,ink);L(t,58,15,66,5,3,ink);E(t,30,5,4,4,hi);E(t,66,5,4,4,hi);break;
            }
            // Species-specific crests. Evolved forms gain larger crests and a chest jewel.
            int crest=id%4;
            if(crest==0||evolved){for(int i=0;i<(evolved?5:3);i++){int x=29+i*(evolved?9:13);Gem(t,x,15+(i%2)*5,evolved?10:7,main,hi,ink);}}
            else if(crest==1){Poly(t,ink,39,19,43,4,50,11,60,4,57,24);Poly(t,hi,42,18,44,8,50,15,56,9,54,22);}
            else if(crest==2){E(t,48,12,10,7,ink);E(t,48,11,8,5,hi);E(t,48,11,4,3,main);}
            else {L(t,39,14,28,3,3,ink);L(t,57,14,68,3,3,ink);E(t,28,4,4,3,hi);E(t,68,4,4,3,hi);}
            if(evolved){Gem(t,48,67,8,main,hi,ink);for(int i=0;i<4;i++){int x=14+i*23;P(t,x,15+(i%2)*12,hi);R(t,x-1,16+(i%2)*12,3,1,hi);}}
            return Done(t);
        }
        internal static Texture2D LightMask(){
            var t=Tex(128,80);for(int y=0;y<80;y++)for(int x=0;x<128;x++){float nx=(x-63.5f)/63.5f,ny=(y-39.5f)/39.5f;float d=nx*nx+ny*ny;P(t,x,y,new Color(.025f,.055f,.1f,Mathf.Clamp01((d-.30f)*.38f)));}return Done(t);
        }
        internal static Texture2D Glow(){
            var t=Tex(64,64);for(int y=0;y<64;y++)for(int x=0;x<64;x++){float dx=(x-31.5f)/31.5f,dy=(y-31.5f)/31.5f;float a=Mathf.Clamp01(1-dx*dx-dy*dy);P(t,x,y,new Color(1,1,1,a*a*.7f));}return Done(t);
        }
        internal static Texture2D Decor(int kind,int seed,bool snow){
            var t=Tex(32,32);R(t,0,0,32,32,Color.clear);Color dark=C("304c42"),mid=C(snow?"7b9da7":"557a45"),hi=C(snow?"e0eddf":"a6be69");
            if(kind==0){for(int i=0;i<5;i++){int x=5+Hash(i,1,seed)%23,y=13+Hash(i,2,seed)%13;L(t,x,y+4,x,y,1,dark);E(t,x,y,2,2,C(i%2==0?"e8d8c5":"dca7ce"));P(t,x,y,C("e5c16e"));}}
            else if(kind==1){E(t,16,23,12,5,new Color(.08f,.13f,.12f,.35f));Poly(t,dark,4,23,8,12,21,10,28,21,21,25,9,26);Poly(t,C("82928d"),7,22,11,14,21,12,25,20,20,24,10,24);Poly(t,hi,11,14,21,12,18,17,9,19);}
            else if(kind==2){E(t,16,22,13,5,new Color(.08f,.13f,.12f,.35f));for(int i=0;i<6;i++){int x=7+i*4,y=16+(i%2)*3;E(t,x,y,6,6,dark);E(t,x,y-1,5,5,mid);E(t,x-1,y-3,3,2,hi);if(i%2==0)P(t,x,y,C("c86258"));}}
            else{E(t,16,20,10,6,C("315d53"));E(t,15,19,9,5,C("648c5c"));L(t,16,19,22,15,1,C("b4c485"));E(t,12,16,4,3,C("e1a8bc"));E(t,12,15,2,2,C("f3d9d4"));}
            return Done(t);
        }
        internal static Texture2D Icon(int kind){
            var t=Tex(24,24);R(t,0,0,24,24,Color.clear);
            Color ink=C("293247"),gold=C("eac987"),white=C("f5e6c6"),cyan=C("83d3d5");
            switch(kind){
            case 0: E(t,12,12,10,10,ink);E(t,12,12,8,8,C("b88746"));E(t,11,11,6,6,gold);R(t,11,6,2,12,C("ae7d41"));R(t,8,9,8,2,C("fff0b6"));break;
            case 1: E(t,12,12,10,10,ink);E(t,12,12,8,8,C("6a779a"));E(t,11,8,6,4,C("ba9bdc"));R(t,4,11,16,2,ink);E(t,12,12,4,4,ink);E(t,12,12,2,2,white);break;
            case 2: R(t,3,7,18,14,ink);R(t,5,9,14,10,C("458e91"));R(t,9,11,6,6,white);R(t,11,9,2,10,white);R(t,7,3,10,5,cyan);break;
            case 3: E(t,12,12,5,5,gold);for(int i=0;i<8;i++){float a=i*Mathf.PI/4;L(t,12+Mathf.RoundToInt(Mathf.Cos(a)*7),12+Mathf.RoundToInt(Mathf.Sin(a)*7),12+Mathf.RoundToInt(Mathf.Cos(a)*10),12+Mathf.RoundToInt(Mathf.Sin(a)*10),2,gold);}break;
            case 4: E(t,12,12,9,9,cyan);E(t,16,8,8,8,C("172b40"));P(t,20,15,white);break;
            case 5: Gem(t,12,12,10,cyan,white,ink);break;
            default: Poly(t,ink,3,4,20,4,20,16,12,22,3,16);Poly(t,cyan,5,6,18,6,18,15,12,19,5,15);L(t,8,11,11,14,2,white);L(t,11,14,16,9,2,white);break;
            }
            return Done(t);
        }

        internal static Texture2D CastShadow(bool longShadow){
            var t=Tex(64,40);R(t,0,0,64,40,Color.clear);
            for(int y=0;y<40;y++)for(int x=0;x<64;x++){
                float xx=(x-31.5f-(longShadow?(y-20)*.50f:0))/27f,yy=(y-20)/(longShadow?17f:9f);
                float a=Mathf.Clamp01(1-xx*xx-yy*yy);
                P(t,x,y,new Color(.05f,.10f,.13f,a*.50f));
            }
            return Done(t);
        }
        internal static Texture2D GrassMotion(int frame,bool snow){
            var t=Tex(32,32);R(t,0,0,32,32,Color.clear);
            Color dark=C(snow?"617e8e":"385e46"),mid=C(snow?"a7c7c7":"76a05b"),hi=C(snow?"e0e6df":"c4d48a");
            float wave=Mathf.Sin(frame*Mathf.PI/4f);
            for(int i=0;i<11;i++){int x=3+Hash(i,4,19)%26,y=19+Hash(i,7,19)%11,h=5+Hash(i,2,19)%9;
                int bend=Mathf.RoundToInt(wave*(2+i%3));L(t,x,y,x+bend-2,y-h,1,dark);L(t,x,y,x+bend+2,y-h+2,1,mid);P(t,x+bend+2,y-h+2,hi);}
            return Done(t);
        }
        internal static Texture2D EffectParticle(Element element,int variant){
            var t=Tex(32,32);R(t,0,0,32,32,Color.clear);
            Color main=ElementColor(element),hi=Color.Lerp(main,Color.white,.65f),dark=Color.Lerp(main,C("203344"),.45f);
            switch(element){
            case Element.Flame: Poly(t,dark,7,27,3,18,11,8,14,15,23,2,25,15,30,22,22,29);Poly(t,main,9,25,7,19,12,12,16,19,23,7,23,17,27,23,21,27);Poly(t,hi,13,24,16,17,19,22,23,18,23,25);break;
            case Element.Nature: Poly(t,dark,4,27,8,9,27,3,25,20,16,27);Poly(t,main,7,24,10,10,25,5,23,18,15,25);L(t,7,26,24,7,2,hi);L(t,13,19,11,13,1,hi);L(t,17,15,22,16,1,hi);break;
            case Element.Tide: Poly(t,dark,16,2,27,19,26,25,21,30,10,30,5,23,6,17);Poly(t,main,16,5,25,19,24,24,20,28,11,28,7,22,8,18);E(t,13,18,4,6,hi);break;
            case Element.Frost: for(int i=0;i<6;i++){float a=i*Mathf.PI/3;int x=16+Mathf.RoundToInt(Mathf.Cos(a)*13),y=16+Mathf.RoundToInt(Mathf.Sin(a)*13);L(t,16,16,x,y,3,dark);L(t,16,16,x,y,1,hi);int bx=16+Mathf.RoundToInt(Mathf.Cos(a)*8),by=16+Mathf.RoundToInt(Mathf.Sin(a)*8);L(t,bx,by,bx+Mathf.RoundToInt(Mathf.Cos(a+.9f)*5),by+Mathf.RoundToInt(Mathf.Sin(a+.9f)*5),1,main);L(t,bx,by,bx+Mathf.RoundToInt(Mathf.Cos(a-.9f)*5),by+Mathf.RoundToInt(Mathf.Sin(a-.9f)*5),1,main);}break;
            case Element.Stone: Poly(t,dark,3,20,8,5,23,3,29,17,23,28,10,30);Poly(t,main,6,19,10,7,22,5,26,16,21,25,11,27);Poly(t,hi,10,7,22,5,19,14,7,18);L(t,19,14,21,25,1,dark);break;
            case Element.Spark: Poly(t,dark,19,1,5,17,13,18,9,31,28,11,18,10);Poly(t,main,18,4,9,15,16,16,13,26,24,13,16,12);L(t,17,7,12,14,1,hi);L(t,21,15,16,21,1,hi);break;
            case Element.Shadow: E(t,16,16,13,13,dark);E(t,16,16,10,10,main);E(t,19,13,8,8,C("2c244c"));E(t,9,20,3,3,hi);P(t,22,6,hi);break;
            default: Poly(t,dark,16,1,20,11,31,16,20,20,16,31,12,20,1,16,12,12);Poly(t,main,16,5,19,13,27,16,19,19,16,27,13,19,5,16,13,13);E(t,16,16,4,4,hi);break;
            }
            if(variant%2==1){P(t,3,6,hi);P(t,27,27,hi);}
            return Done(t);
        }

        // Region-specific art, independent of collision and quest data.
        internal static Texture2D RegionObject(int zone,int kind,int variant){
            bool snow=zone==3;var t=Object(kind,variant,snow);
            Color ink=C("273642"),gold=C("d5ac6d"),wood=C("72513c");
            if(kind==9){
                Color coat=C(zone==2?"a47c52":zone==3?"427a91":"795a92");
                Color trim=C(zone==3?"dbe7db":"cfb38a"),hair=C(zone==2?"b8b2a1":zone==3?"454b59":"4f405d");
                Poly(t,ink,18,42,45,42,49,61,15,61);Poly(t,coat,21,44,42,44,46,59,18,59);
                R(t,29,44,5,16,trim);R(t,22,58,20,2,trim);
                R(t,20,22,24,7,hair);R(t,23,29,4,12,hair);R(t,37,29,4,12,hair);
                if(zone==2){R(t,23,31,8,7,ink);R(t,34,31,8,7,ink);R(t,24,32,6,5,C("b4d2d3"));R(t,35,32,6,5,C("b4d2d3"));R(t,31,33,3,1,gold);R(t,43,42,11,16,wood);R(t,45,43,7,13,gold);}
                else if(zone==3){Poly(t,ink,15,29,19,17,43,17,49,29);Poly(t,coat,18,26,22,19,41,19,46,26);R(t,17,27,30,4,trim);R(t,43,39,7,17,trim);}
                else{R(t,20,22,5,5,C("c87987"));R(t,19,23,7,2,gold);R(t,42,49,9,10,wood);R(t,44,51,5,6,gold);}
            }else if(zone==2&&kind==6){
                R(t,0,0,64,80,Color.clear);E(t,32,68,27,7,new Color(.05f,.08f,.1f,.4f));R(t,5,27,54,42,ink);R(t,8,30,48,36,C("a18566"));R(t,8,30,48,5,wood);R(t,24,40,16,16,C("487f7a"));R(t,30,42,4,12,C("e5ecd9"));R(t,26,46,12,4,C("e5ecd9"));R(t,9,59,46,5,wood);
                for(int i=0;i<5;i++){int x=10+i*9;R(t,x,16,6,14,ink);R(t,x+1,19,4,10,C(i%2==0?"75b6b5":"d9a875"));R(t,x+1,16,4,3,gold);}
            }else if(zone==2&&kind==14){
                R(t,0,0,64,80,Color.clear);E(t,32,69,26,6,new Color(.05f,.08f,.1f,.4f));R(t,7,11,50,59,ink);R(t,10,14,44,53,wood);
                for(int row=0;row<3;row++){int y=18+row*16;for(int i=0;i<7;i++){int x=12+i*6;R(t,x,y+i%3,4,11-i%3,C(i%3==0?"b4ab77":i%3==1?"739f9d":"a36158"));P(t,x+1,y+4,gold);}R(t,10,y+12,44,3,gold);}
            }else if(snow&&(kind==5||kind==6||kind==8)){
                if(kind==8){for(int i=0;i<7;i++)R(t,10+i*7,17+i%2,7,3+i%2,C("dce9e5"));R(t,11,53,42,2,C("b3d3d9"));}
                else{Poly(t,C("96b6c2"),5,32,14,15,49,15,59,32);Poly(t,C("e8ede7"),7,29,16,14,48,14,57,29,43,27,29,30,15,27);for(int i=0;i<4;i++){int x=13+i*11;R(t,x,31,3,3+i%3,C("bddbe0"));}R(t,10,36,3,30,C("587e8d"));R(t,51,36,3,30,C("587e8d"));}
            }else if((zone==1||zone==4)&&kind==6){
                R(t,0,0,64,80,Color.clear);E(t,32,69,25,7,new Color(.04f,.08f,.15f,.4f));Poly(t,ink,7,59,15,49,49,49,57,59,57,68,7,68);R(t,12,58,40,8,C("778390"));Gem(t,32,33,24,C("65b9b9"),C("e6f4dc"),ink);R(t,29,29,6,16,C("e4f5dc"));R(t,24,34,16,6,C("e4f5dc"));
            }
            t.Apply();return t;
        }
        internal static Texture2D InteriorFloor(int zone,int variant){
            var t=Tex(32,32);bool archive=zone==2;
            Color main=C(archive?"98785b":zone==4?"819fb4":"64677b"),dark=C(archive?"6a5143":zone==4?"496d89":"44495b"),hi=C(archive?"b69a75":zone==4?"b1d5db":"9297a1");
            R(t,0,0,32,32,main);
            for(int y=0;y<32;y+=8){R(t,0,y,32,1,dark);R(t,0,y+1,32,1,hi);int shift=(variant+y/8)%2*16;for(int x=shift;x<32;x+=16)R(t,x,y,1,8,dark);}
            for(int i=0;i<32;i++){int x=Hash(i,4,variant+zone*7)%29,y=Hash(i,6,variant+zone*7)%32;R(t,x,y,archive?3:2,1,Color.Lerp(main,dark,.35f));}
            return Done(t);
        }
        internal static Texture2D WeatherParticle(bool snow){
            var t=Tex(16,24);R(t,0,0,16,24,Color.clear);
            if(snow){Color white=C("eef6ee");for(int i=0;i<6;i++){float a=i*Mathf.PI/3;L(t,8,12,8+Mathf.RoundToInt(Mathf.Cos(a)*6),12+Mathf.RoundToInt(Mathf.Sin(a)*6),1,white);}E(t,8,12,2,2,white);}
            else{L(t,11,1,4,21,2,new Color(.55f,.81f,.96f,.55f));L(t,10,3,5,17,1,new Color(.85f,.97f,1f,.8f));}
            return Done(t);
        }

    }
}
