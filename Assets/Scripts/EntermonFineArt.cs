using UnityEngine;
namespace Entermon {
 internal static partial class Visuals {
    static float Noise(int x,int y,int seed){return Hash(x,y,seed)/2147483647f;}
    static float SmoothNoise(float x,float y,int seed){
        int ix=Mathf.FloorToInt(x),iy=Mathf.FloorToInt(y);
        float u=x-ix,v=y-iy;u=u*u*(3-2*u);v=v*v*(3-2*v);
        return Mathf.Lerp(Mathf.Lerp(Noise(ix,iy,seed),Noise(ix+1,iy,seed),u),Mathf.Lerp(Noise(ix,iy+1,seed),Noise(ix+1,iy+1,seed),u),v);
    }
    static Color Ramp(Color dark,Color mid,Color light,float value){
        value=Mathf.Floor(Mathf.Clamp01(value)*7)/7;
        return value<.5f?Color.Lerp(dark,mid,value*2):Color.Lerp(mid,light,(value-.5f)*2);
    }
    static void Volume(Texture2D t,int cx,int cy,int rx,int ry,Color outline,Color dark,Color mid,Color light,int seed=0){
        if(rx<1||ry<1)return;
        for(int y=Mathf.Max(0,cy-ry);y<=Mathf.Min(t.height-1,cy+ry);y++)for(int x=Mathf.Max(0,cx-rx);x<=Mathf.Min(t.width-1,cx+rx);x++){
            float nx=(x-cx)/(float)rx,ny=(y-cy)/(float)ry,d=nx*nx+ny*ny;if(d>1)continue;
            if(d>.88f){P(t,x,y,outline);continue;}
            float z=Mathf.Sqrt(1-d);
            float lum=.37f+.54f*Mathf.Clamp01(-nx*.35f-ny*.48f+z*.65f);
            lum+=(SmoothNoise(x/4f,y/4f,seed)-.5f)*.1f;
            P(t,x,y,Ramp(dark,mid,light,lum));
        }
    }
    internal static Texture2D FineGround(int kind,int v,bool snow){
        const int n=48;var t=Tex(n,n);
        Color dark=C(snow?"789eab":"34563e"),mid=C(snow?"b1cbd0":"65814b"),hi=C(snow?"edf1e8":"95b06b");
        if(kind==1){dark=C(snow?"8b9598":"8b6c4a");mid=C(snow?"b5b4a3":"b89a6b");hi=C(snow?"d8d5bc":"d8bf8d");}
        if(kind==3){dark=C("174b70");mid=C("2e8297");hi=C("69b8b2");}
        if(kind==10||kind==11||kind==13){dark=C("414658");mid=C("646779");hi=C("9395a0");}
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float a=SmoothNoise(x/9f,y/9f,v*3+kind*11),b=SmoothNoise(x/3f,y/3f,v+70);
            float value=.38f+.48f*a+.10f*b;
            if(kind==3)value=.38f+.40f*SmoothNoise(x/11f,(y+v*3)/4f,72);
            P(t,x,y,Ramp(dark,mid,hi,value));
        }
        if(kind==0||kind==4){
            for(int i=0;i<(kind==4?25:10);i++){
                int x=4+Hash(i,4,v+17)%40,y=9+Hash(i,8,v+27)%37,h=kind==4?6+Hash(i,11,v)%8:2+Hash(i,11,v)%4;
                E(t,x,y,3,1,Color.Lerp(dark,mid,.35f));
                L(t,x,y,x-3,y-h,1,dark);L(t,x,y,x+1,y-h-1,1,hi);L(t,x+1,y,x+4,y-h+2,1,Color.Lerp(mid,hi,.25f));
                if(i%5==0&&kind==0){P(t,x+2,y-h,C("f0d7a3"));P(t,x+1,y-h-1,C("f6e5cb"));}
            }
        }else if(kind==1){
            for(int i=0;i<17;i++){int x=Hash(i,4,v+3)%48,y=Hash(i,7,v+5)%48;E(t,x,y,2+i%3,1,Color.Lerp(dark,mid,.65f));R(t,x-1,y-1,2,1,Color.Lerp(mid,hi,.7f));}
        }else if(kind==3){
            for(int i=0;i<9;i++){int x=Hash(i,7,1)%45,y=(Hash(i,9,1)%48+v*3)%48;int w=7+i%5;R(t,x,y,w,1,Color.Lerp(mid,hi,.5f));R(t,x+1,y+1,w-3,1,Color.Lerp(dark,mid,.3f));}
        }else{
            for(int y=0;y<n;y+=12){R(t,0,y,n,1,dark);R(t,0,y+1,n,1,hi);for(int x=(y%24==0?0:12);x<n;x+=24){R(t,x,y,1,12,dark);R(t,x+1,y+2,1,10,Color.Lerp(mid,hi,.5f));}}
            if(kind==13){for(int i=0;i<4;i++){int x=8+i*10,y=27-(i%2)*8;Gem(t,x,y,7+i%3,C("5694ad"),C("b8e4df"),C("30465c"));}}
        }
        return Done(t);
    }
    internal static Texture2D Paving(int v,bool snow){
        var t=FineGround(1,v,snow);Color mortar=C(snow?"8a9a9d":"8c775c"),edge=C(snow?"e1e2d1":"d9c39b");
        for(int y=1;y<48;y+=12){int offset=(y/12%2)*9;R(t,0,y,48,1,mortar);for(int x=offset;x<48;x+=18){int d=Hash(x,y,v)%3;L(t,x,y,x+d,y+11,1,mortar);R(t,x+2,y+2,12,1,edge);}}
        return Done(t);
    }
    // A tile-edge overlay uses a jagged contour rather than a straight square boundary.
    // 0 north, 1 east, 2 south, 3 west. 0 dirt into grass, 1 grass into dirt, 2 bank.
    internal static Texture2D TerrainEdge(int direction,int type,int variant,bool snow){
        var t=Tex(48,48);R(t,0,0,48,48,Color.clear);
        Color dirt=C(snow?"b0b4a3":"b69768"),grass=C(snow?"b5cdd1":"69864e"),dark=C(snow?"688e9d":"415c43"),foam=C("9fd8cb");
        for(int u=0;u<48;u++){
            int length=3+Mathf.RoundToInt(SmoothNoise(u/5f,variant,21+type)*6);
            for(int depth=0;depth<length;depth++){
                int x=direction==1?47-depth:direction==3?depth:u;
                int y=direction==0?depth:direction==2?47-depth:u;
                Color col=type==0?dirt:type==1?grass:depth<2?foam:Color.Lerp(C("245d82"),dark,depth/(float)length*.5f);
                if(type<2)col=Color.Lerp(col,dark,(depth==length-1 ? .20f:0)+Noise(u,depth,variant)*.13f);
                col.a=depth==length-1 ? .42f:depth==length-2 ? .80f:1;
                P(t,x,y,col);
            }
        }
        return Done(t);
    }
    static void LeafCluster(Texture2D t,int x,int y,int rx,int ry,bool snow,int seed,Color dark,Color mid,Color hi){
        Color edge=Color.Lerp(dark,C("243d3c"),.45f);
        Volume(t,x,y,rx,ry,edge,dark,mid,hi,seed);
        for(int i=0;i<rx+ry;i++){
            int dx=Hash(i,1,seed)%(rx*2)-rx,dy=Hash(i,2,seed)%(ry*2)-ry;
            if(dx*dx/(float)(rx*rx)+dy*dy/(float)(ry*ry)>.68f)continue;
            Color c=Color.Lerp(mid,hi,Noise(i,8,seed)*.72f);if(dy>0)c=Color.Lerp(c,dark,.32f);
            R(t,x+dx,y+dy,1+i%3,1,c);
            if(i%5==0)P(t,x+dx,y+dy-1,Color.Lerp(c,hi,.6f));
        }
    }
    internal static Texture2D FineTree(int variant,bool snow){
        var t=Tex(112,132);R(t,0,0,112,132,Color.clear);
        Color trunk=C("493e34"),bark=C("816246"),barkLight=C("ad8b59");
        E(t,57,116,43,9,new Color(.06f,.11f,.12f,.34f));
        Poly(t,trunk,46,74,60,74,66,106,82,116,64,114,57,122,48,114,32,118,43,104);
        Poly(t,bark,49,74,57,74,58,103,63,113,55,111,48,116,49,99);
        L(t,53,82,53,106,2,barkLight);L(t,49,103,41,113,2,barkLight);L(t,59,101,70,113,2,bark);
        if(snow||variant==3){
            Color dark=C(snow?"355866":"2f5044"),mid=C(snow?"71949e":"496f49"),hi=C(snow?"d8e6e3":"9bb66a");
            for(int tier=0;tier<4;tier++){
                int cy=91-tier*20,half=45-tier*10;
                Poly(t,C("263f43"),56,cy-30,56-half,cy+9,56-half+10,cy+6,56-half+4,cy+16,56,cy+11,56+half-4,cy+16,56+half-10,cy+6,56+half,cy+9);
                Poly(t,dark,56,cy-27,59-half,cy+7,56,cy+8,53+half,cy+7);
                Poly(t,mid,55,cy-25,62-half,cy+3,56,cy-3,56+half-5,cy+5);
                Poly(t,hi,55,cy-24,67-half,cy-2,54,cy-6,59,cy-14,56+half-11,cy-1,64,cy-5);
                for(int i=0;i<22;i++){int x=56-half+5+Hash(i,3,variant+tier)%Mathf.Max(1,half*2-10),y=cy+Hash(i,4,tier+variant)%6;R(t,x,y,3,1,Color.Lerp(dark,mid,Noise(i,tier,variant)));}
            }
        }else{
            Color dark=C(variant==1?"314d48":"36533b"),mid=C(variant==1?"588b66":"63874a"),hi=C(variant==1?"a5c68d":"a4bd67");
            // Rear canopy, lower limbs, then foreground crown.
            int[] cx={27,80,54,18,91,36,72,52,59},cy={45,45,24,71,70,79,79,54,37},rx={25,26,30,17,18,27,27,33,23},ry={24,26,23,21,21,22,22,30,20};
            for(int i=0;i<cx.Length;i++){
                int dx=(Hash(i,7,variant)%7)-3,dy=(Hash(i,9,variant)%7)-3;
                LeafCluster(t,cx[i]+dx,cy[i]+dy,rx[i],ry[i],false,variant*47+i,dark,mid,hi);
            }
            if(variant==2){for(int i=0;i<17;i++){int x=18+Hash(i,3,55)%78,y=27+Hash(i,4,55)%63;Color p=t.GetPixel(x,131-y);if(p.a>.8f){E(t,x,y,2,2,C("b66a55"));P(t,x-1,y-1,C("edb37e"));}}}
        }
        return Done(t);
    }
    static void FineWindow(Texture2D t,int x,int y,int w,int h,Color trim,bool snow){
        Color ink=C("293949");R(t,x-2,y-2,w+4,h+5,ink);R(t,x,y,w,h,trim);R(t,x+2,y+2,w-4,h-4,C("385569"));
        R(t,x+3,y+3,w-6,h/2,C("8ac0bf"));R(t,x+3,y+h/2,w-6,h/2-3,C("507f91"));R(t,x+w/2,y+2,2,h-4,trim);R(t,x+2,y+h/2,w-4,2,trim);
        R(t,x-3,y+h+1,w+6,3,C("6d5948"));R(t,x-1,y+h,w+2,1,C("c9b894"));
        if(snow)R(t,x-3,y+h+1,w+6,2,C("e3e9de"));
    }
    internal static Texture2D FineBuilding(int kind,int variant,bool snow){
        var t=Tex(128,144);R(t,0,0,128,144,Color.clear);
        Color ink=C("293540"),wood=C("674c3c"),woodHi=C("a58059"),wall=C(snow?"b8c5c6":"c9b99b"),wallDark=C(snow?"718e9a":"99836e"),roof=C(snow?"688897":kind==6?"a95e50":"65718a"),roofDark=Color.Lerp(roof,C("273344"),.45f),roofHi=Color.Lerp(roof,C("e8c99e"),.4f);
        E(t,64,128,56,10,new Color(.06f,.09f,.12f,.40f));
        if(kind==8){
            R(t,13,70,103,54,ink);R(t,17,73,95,47,wood);R(t,17,89,95,7,woodHi);
            for(int i=0;i<6;i++){int x=21+i*14;R(t,x,98,2,18,woodHi);int h=12+i%3*3;R(t,x+1,80-h,9,h,ink);R(t,x+2,82-h,7,h-3,C(i%2==0?"75a9a9":"d1ab6a"));R(t,x+3,79-h,5,3,C("e6c994"));}
            Poly(t,ink,6,69,21,36,105,36,122,69);
            for(int i=0;i<9;i++){int x=9+i*12;Poly(t,C(i%2==0?"b75c4d":"e4cda6"),x,66,24+i*9,39,33+i*9,39,x+11,66);L(t,x+2,65,26+i*9,41,1,C(i%2==0?"df9276":"f1e0bc"));}
            R(t,8,67,113,6,wood);R(t,9,67,110,2,woodHi);for(int x=18;x<114;x+=12){E(t,x,72,5,5,C("d0b181"));}
            R(t,14,73,5,49,ink);R(t,15,74,3,47,woodHi);R(t,109,73,5,49,ink);R(t,110,74,3,47,woodHi);
            R(t,15,107,98,5,C("b48c5e"));R(t,15,111,98,3,wood);R(t,16,121,96,3,ink);
            if(snow){for(int i=0;i<7;i++)E(t,25+i*12,39+i%2,9,3,C("e0e9e4"));}
        }else{
            Poly(t,ink,14,58,93,58,115,72,115,124,14,132);Poly(t,wall,17,61,92,61,92,126,17,129);Poly(t,wallDark,93,62,112,73,112,122,93,126);
            for(int y=68;y<127;y+=11){R(t,18,y,72,1,Color.Lerp(wallDark,wall,.4f));for(int x=20+(y%22==2?0:9);x<90;x+=19)R(t,x,y,1,10,Color.Lerp(wallDark,wall,.55f));}
            for(int i=0;i<6;i++){int y=66+i*10;L(t,94,y,111,y+8,1,Color.Lerp(wallDark,ink,.2f));}
            R(t,17,63,5,66,wood);R(t,87,63,5,63,wood);R(t,18,63,72,3,woodHi);R(t,18,124,72,4,wallDark);
            // A recessed, arched doorway and framed windows.
            E(t,56,91,15,13,ink);R(t,41,91,30,35,ink);E(t,56,92,12,10,wood);R(t,44,93,24,33,wood);
            for(int x=46;x<66;x+=5)R(t,x,91,1,34,woodHi);R(t,47,111,16,2,C("a38964"));E(t,63,108,2,2,C("e9c57c"));
            FineWindow(t,26,79,11,17,woodHi,snow);FineWindow(t,74,79,11,17,woodHi,snow);FineWindow(t,98,84,8,15,woodHi,snow);
            R(t,37,127,38,4,C("aa9b85"));R(t,34,131,44,3,C("827a70"));
            Poly(t,ink,5,62,41,13,78,13,101,31,124,72,94,69,82,58);
            Poly(t,roof,9,60,43,16,77,16,85,23,94,65);
            Poly(t,roofDark,78,16,100,33,121,69,95,65);
            for(int y=23;y<64;y+=7){int left=43-(y-16)*34/46,right=77+(y-16)*17/49;L(t,left,y,right,y,2,roofDark);L(t,left+1,y-1,right-1,y-1,1,roofHi);for(int x=left+5+(y%14);x<right-2;x+=12)L(t,x,y-5,x-2,y,1,roofDark);}
            for(int i=0;i<5;i++){int y=30+i*7;L(t,86,y,104+i*3,y+10,1,roofHi);}
            L(t,42,16,9,60,3,woodHi);L(t,77,16,94,65,2,roofDark);R(t,8,62,85,4,wood);R(t,10,62,80,1,woodHi);
            R(t,90,9,13,24,ink);R(t,92,11,9,21,C("857e78"));R(t,88,7,17,5,C("b1a69a"));R(t,94,17,6,1,ink);R(t,93,23,7,1,ink);
            if(kind==6){R(t,43,53,25,22,ink);R(t,45,55,21,18,C("dcded0"));R(t,53,57,5,14,C("498b82"));R(t,49,62,13,4,C("498b82"));}
            else{Poly(t,ink,44,40,55,28,69,40);Poly(t,roofHi,47,39,55,31,66,39);FineWindow(t,50,40,11,12,woodHi,snow);}
            if(snow){Poly(t,C("e6ede7"),11,58,43,16,77,16,88,43,74,40,64,45,51,38,37,47,26,49);R(t,90,7,13,2,C("e6ede7"));for(int i=0;i<5;i++){int x=14+i*18;R(t,x,65,3,3+i%3,C("b7d5da"));}}
            else{for(int i=0;i<2;i++){int x=24+i*48;R(t,x,101,17,5,wood);for(int j=0;j<5;j++){int xx=x+2+j*3;L(t,xx,101,xx,95+j%3,1,C("547345"));E(t,xx,95+j%3,2,2,C(j%2==0?"d38f95":"f0cc91"));}}}
        }
        return Done(t);
    }
    internal static Texture2D FineObject(int zone,int kind,int variant){
        if(kind==2)return FineTree(variant,zone==3);
        if((zone==0||zone==3)&&(kind==5||kind==6||kind==8))return FineBuilding(kind,variant,zone==3);
        return RegionObject(zone,kind,variant);
    }
    static void Mountain(Texture2D t,int x,int y,int w,int h,Color shadow,Color mid,Color light,int seed,bool snow){
        int peak=x+w/2+(Hash(seed,2,9)%21)-10;
        Poly(t,shadow,x,y,peak-w/5,y-h*2/3,peak,y-h,peak+w/5,y-h*2/3,x+w,y);
        Poly(t,mid,x,y,peak-w/5,y-h*2/3,peak,y-h,peak+5,y-h*2/3,peak-w/8,y-h/3,peak+w/7,y);
        Poly(t,light,peak-w/5,y-h*2/3,peak,y-h,peak+w/10,y-h*3/4,peak-2,y-h*5/7,peak-w/9,y-h*3/5);
        if(snow)Poly(t,C("dce8df"),peak-w/6,y-h*2/3,peak,y-h,peak+w/6,y-h*2/3,peak+w/12,y-h*3/4,peak,y-h*2/3,peak-w/13,y-h*3/4);
    }
    internal static Texture2D FineArena(int zone){
        const int w=640,h=220;var t=Tex(w,h);bool cave=zone==1||zone==4,snow=zone==3,archive=zone==2;
        Color top=C(cave?"14223e":archive?"3b3848":snow?"658cae":"4d7894"),bottom=C(cave?"475f7e":archive?"b39c7c":snow?"d9e7e4":"e6cda1");
        for(int y=0;y<h;y++)R(t,0,y,w,1,Color.Lerp(top,bottom,y/(float)h));
        if(!cave&&!archive){
            E(t,480,37,25,25,C("eddcb0"));E(t,480,37,20,20,C("f9e9bd"));
            for(int i=0;i<7;i++){int x=Hash(i,5,6)%640,y=18+Hash(i,6,6)%49;for(int j=0;j<4;j++)E(t,x+j*19,y+j%2*4,24-j*3,6,C(snow?"d5e0e2":"d6cabb"));}
            for(int i=0;i<6;i++)Mountain(t,i*125-30,137,170,75+Hash(i,2,10)%35,C("526f8a"),C("849bac"),C("b5b6b4"),i,snow);
            for(int i=0;i<8;i++)Mountain(t,i*92-20,155,118,45+Hash(i,2,13)%35,C("3f6572"),C("628a86"),C("91a795"),i+7,snow);
            Poly(t,C("397589"),320,130,342,132,319,148,384,164,335,181,284,181,349,162,291,149);
            L(t,331,135,308,148,2,C("a3d8d1"));
            for(int i=0;i<17;i++){int x=i*41-10,y=140+Hash(i,4,9)%17;Tree(t,x,y,13+Hash(i,5,9)%10,snow,200+i);}
        }else if(archive){
            for(int y=0;y<165;y+=15){R(t,0,y,w,1,C("5f5160"));for(int x=y%30==0?0:18;x<w;x+=36)R(t,x,y,1,15,C("625565"));}
            for(int i=0;i<6;i++){int x=i*112+12;R(t,x,16,80,140,C("252e41"));R(t,x+4,20,72,132,C("775940"));
              for(int row=0;row<5;row++){int yy=26+row*23;for(int j=0;j<10;j++){int xx=x+7+j*7;int hh=12+Hash(j,row,i)%6;R(t,xx,yy+18-hh,5,hh,C((j+row)%3==0?"9f8c5c":(j+row)%3==1?"547d81":"9b625a"));R(t,xx+1,yy+19-hh,1,hh-2,C("c6a37a"));}R(t,x+4,yy+18,72,4,C("a47d54"));}}
        }else{
            for(int i=0;i<9;i++){int x=i*82-15;Poly(t,C("26384f"),x,0,x+60,0,x+45,58,x+51,115,x+16,163,x+7,63);Poly(t,C("3b526e"),x+8,0,x+26,0,x+18,68,x+30,125,x+16,155,x+14,63);L(t,x+25,12,x+20,54,2,C("5e758b"));}
            for(int i=0;i<11;i++){int x=i*60+13,y=130+Hash(i,7,11)%15;int size=15+Hash(i,9,11)%22;Gem(t,x,y-size/2,size,C(zone==4?"649eb8":"527f9a"),C("bce8e2"),C("233c56"));if(i%2==0)Gem(t,x+15,y,12,C("43839b"),C("92c9cd"),C("273d55"));}
        }
        Color baseC=C(archive?"8b745c":cave?"555c70":snow?"9eb5b6":"708451"),shadow=C(archive?"655141":cave?"3a4358":snow?"6d929e":"465e45"),hi=C(archive?"c6a77a":cave?"9197aa":snow?"e2ebe0":"a9ba77");
        for(int y=157;y<h;y++)for(int x=0;x<w;x++){float v=.38f+.36f*SmoothNoise(x/12f,y/7f,zone+90)+.12f*SmoothNoise(x/3f,y/3f,zone+11);P(t,x,y,Ramp(shadow,baseC,hi,v));}
        // Irregular low-profile foreground ledges, not hovering circular platforms.
        for(int i=0;i<2;i++){int cx=i==0?145:512,cy=i==0?202:176,rx=i==0?108:84,ry=i==0?12:9;E(t,cx,cy+3,rx,ry,Color.Lerp(shadow,C("253644"),.3f));E(t,cx,cy,rx-2,ry-2,Color.Lerp(baseC,hi,.35f));for(int j=0;j<45;j++){int x=cx-rx+8+Hash(j,3,i+zone)%((rx-8)*2),y=cy-3+Hash(j,4,zone)%7;R(t,x,y,3+j%3,1,Color.Lerp(baseC,hi,.7f));}}
        if(!cave&&!archive){for(int i=0;i<8;i++){int x=i<4?Hash(i,2,8)%45:595+Hash(i,2,8)%45;int y=176+Hash(i,3,8)%25;Tree(t,x,y,14+Hash(i,4,8)%7,snow,i+47);}}
        return Done(t);
    }
    internal static Texture2D FineHero(int frame,int direction){
        var t=Tex(48,64);R(t,0,0,48,64,Color.clear);
        Color ink=C("233345"),blue=C("386981"),blueDark=C("29475b"),blueHi=C("75adbc"),skin=C("e8b993"),hair=C("60483d"),leather=C("956d46"),gold=C("e0c591");
        int left=frame==1?3:0,right=frame==2?3:0;
        E(t,24,58,18,5,new Color(.05f,.1f,.15f,.35f));
        for(int i=0;i<2;i++){int x=13+i*14,y=51-(i==0?left:right);R(t,x,42,10,17-(i==0?left:right),ink);R(t,x+2,43,6,12-(i==0?left:right),blueDark);R(t,x-1,y+4,12,6,ink);R(t,x,y+5,10,3,leather);R(t,x+1,y+5,7,1,gold);}
        Poly(t,ink,13,28,34,28,41,43,36,49,10,49,6,42);Poly(t,blue,14,30,33,30,37,42,34,47,12,47,9,42);
        L(t,13,32,12,43,2,blueHi);R(t,22,32,4,13,gold);R(t,14,45,20,3,blueDark);
        Volume(t,10,40,5,8,ink,blueDark,blue,blueHi,1);Volume(t,38,40,5,8,ink,blueDark,blue,blueHi,2);
        E(t,10,44,3,4,skin);E(t,38,44,3,4,skin);
        Volume(t,24,20,16,15,ink,hair,skin,C("f2d5b3"),3);
        if(direction==1){R(t,11,15,26,17,hair);L(t,14,18,16,27,2,C("947358"));L(t,20,17,22,29,2,C("947358"));R(t,12,31,24,15,ink);R(t,14,33,20,13,leather);R(t,16,34,16,4,gold);R(t,20,38,8,5,woodColor());}
        else if(direction>=2){int face=direction==2?9:30;R(t,12,15,24,16,hair);R(t,face,19,10,10,skin);R(t,face+3,21,2,4,ink);P(t,face+3,21,Color.white);R(t,direction==2?31:9,32,9,13,ink);R(t,direction==2?32:10,34,7,10,leather);}
        else{R(t,12,14,24,5,hair);R(t,11,17,4,9,hair);R(t,33,17,4,9,hair);R(t,17,21,3,5,ink);R(t,29,21,3,5,ink);P(t,17,21,Color.white);P(t,29,21,Color.white);R(t,22,28,4,1,C("bd8872"));}
        Poly(t,ink,5,13,10,5,34,4,42,13,38,17,8,17);Poly(t,blue,8,12,12,6,33,6,39,12,36,15,9,15);R(t,17,7,15,5,blueHi);R(t,20,8,9,3,C("e0e9db"));
        if(direction!=1){R(t,direction==2?3:28,14,direction==0?15:16,2,ink);R(t,17,31,15,3,C("b86b54"));L(t,30,32,33,39,3,C("b86b54"));}
        return Done(t);
    }
    internal static Texture2D FinePanel(Color tint,bool pressed=false){
        var t=Tex(64,64);R(t,0,0,64,64,Color.clear);
        Color rim=C("aa9366"),glint=C("eddbac"),edge=C("253140"),shadow=C("121e30");
        for(int y=0;y<64;y++)for(int x=0;x<64;x++){
            int dx=Mathf.Min(x,63-x),dy=Mathf.Min(y,63-y),d=Mathf.Min(dx,dy);if(dx+dy<6)continue;
            Color c=d==0?shadow:d==1?rim:d==2?glint:d==3?rim:d==4?edge:Color.Lerp(tint,shadow,(pressed ? .30f : .06f)+y/180f);
            if(d>5)c=Color.Lerp(c,glint,(SmoothNoise(x/9f,y/9f,41)-.5f)*.04f+.02f);
            P(t,x,y,c);
        }
        for(int i=0;i<4;i++){int x=i%2==0?7:56,y=i<2?7:56;P(t,x,y,glint);P(t,x+(i%2==0?1:-1),y,rim);P(t,x,y+(i<2?1:-1),rim);}
        R(t,13,5,38,1,Color.Lerp(tint,glint,.18f));R(t,13,58,38,1,shadow);return Done(t);
    }

 }
}
