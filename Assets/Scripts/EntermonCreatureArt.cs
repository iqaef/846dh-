using UnityEngine;
namespace Entermon {
 internal static partial class Visuals {
    static int RootSpecies(int id)=>id>=45?id-15:id>=24&&id<30?id-12:id>=6&&id<12?id-6:id;
    static int BodyDesign(int id){
        switch(RootSpecies(id)){
            case 0:case 16:case 34:return 0; // fox / cat
            case 1:case 30:case 21:return 1; // wolf / hound
            case 12:return 2; // mouse
            case 4:case 38:case 44:return 3; // bird
            case 33:return 4; // bat
            case 18:case 32:case 35:case 40:return 5; // dragon
            case 15:case 41:return 6; // beetle
            case 3:case 23:return 7; // golem
            case 19:case 43:return 8; // turtle / armored beast
            case 17:return 9; // jellyfish
            case 2:case 31:return 10; // amphibian
            case 13:case 22:case 42:return 11; // serpent / fish
            case 5:return 12; // mushroom
            case 14:case 39:return 13; // plant
            case 20:return 14; // butterfly
            default:return 15; // wisp
        }
    }
    static void Claw(Texture2D t,int x,int y,int size,Color ink,Color pale){
        Poly(t,ink,x-size,y-size/2,x+size,y-size/2,x+size+2,y+size,x,y+size-2,x-size-2,y+size);
        Poly(t,pale,x-size+2,y-size/2+2,x+size-1,y-size/2+2,x+size,y+size-1,x,y+size-3,x-size,y+size-1);
        L(t,x,y,x,y+size-3,1,ink);
    }
    static void Plate(Texture2D t,int x,int y,int rx,int ry,Color ink,Color dark,Color mid,Color hi){
        Poly(t,ink,x-rx,y-ry/2,x-rx/2,y-ry,x+rx/2,y-ry,x+rx,y-ry/2,x+rx-2,y+ry/2,x,y+ry,x-rx+2,y+ry/2);
        Poly(t,dark,x-rx+2,y-ry/2,x-rx/2+1,y-ry+2,x+rx/2-1,y-ry+2,x+rx-2,y-ry/2,x+rx-4,y+ry/2,x,y+ry-2,x-rx+4,y+ry/2);
        Poly(t,mid,x-rx+3,y-ry/2,x-rx/2+2,y-ry+2,x+rx/2-1,y-ry+2,x+rx-4,y-ry/2,x+rx/3,y+ry/3,x-rx/2,y+ry/3);
        L(t,x-rx+3,y-ry/2,x-rx/2+2,y-ry+2,2,hi);L(t,x-rx/2+2,y-ry+2,x+rx/2-2,y-ry+2,1,hi);
    }
    static void FurTufts(Texture2D t,int x,int y,int count,Color shade,Color hi){
        for(int i=0;i<count;i++){int xx=x+i*5,yy=y+(i%2)*2;Poly(t,shade,xx-3,yy-2,xx+5,yy,xx+2,yy+7);L(t,xx-2,yy-1,xx+3,yy+1,1,hi);}
    }
    static void Fin(Texture2D t,int x,int y,int dx,int dy,Color ink,Color mid,Color hi){
        Poly(t,ink,x,y,x+dx/3,y+dy,x+dx,y+dy*2/3,x+dx*3/4,y+dy/3,x+dx/2,y+4);
        Poly(t,mid,x+2,y+1,x+dx/3,y+dy*4/5,x+dx*4/5,y+dy*2/3,x+dx*2/3,y+dy/3,x+dx/2,y+2);
        L(t,x+dx/3,y+dy*4/5,x+dx/2,y+2,1,hi);L(t,x+dx*4/5,y+dy*2/3,x+dx/2,y+2,1,hi);
    }
    internal static Texture2D FineCreature(int id){
        if(id<3)return Starter(id); // established starter artwork, also used by the opening menu
        var t=Tex(128,128);R(t,0,0,128,128,Color.clear);
        var species=Rules.Dex[id];bool evo=Rules.IsEvolved(id);int root=RootSpecies(id),shape=BodyDesign(id);
        Color ink=C("203040"),main=Color.Lerp(ElementColor(species.Type),C("52677c"),.21f),dark=Color.Lerp(main,ink,.53f),hi=Color.Lerp(main,C("fff0cb"),.55f),pale=C("e7d8b8");
        if(root==12){main=C("a57565");dark=C("614e58");hi=C("d7b797");}
        if(root==33||root==34||root==35){main=C("7d6a9c");dark=C("403851");hi=C("c8a9db");}
        if(root==3||root==23||root==43){main=C("a09a91");dark=C("4e5965");hi=C("d6cdb6");}
        if(root==5){main=C("9d7459");dark=C("584955");hi=C("e6c6a0");}
        E(t,64,117,evo?46:37,5,new Color(.05f,.10f,.15f,.34f));
        switch(shape){
        case 0:case 1:case 2:{
            bool mouse=shape==2,hound=shape==1;
            int headX=mouse?45:37,headY=hound?49:47,hr=mouse?25:hound?27:30;
            int tailX=mouse?111:107;
            if(mouse){L(t,81,91,tailX,77,5,ink);L(t,tailX,77,119,60,5,ink);L(t,119,60,113,47,5,ink);L(t,82,89,tailX,76,3,hi);L(t,tailX,76,118,60,3,hi);L(t,118,60,113,47,3,hi);}
            else{Poly(t,ink,79,91,94,64,97,35,111,12,120,31,116,62,102,88,91,96);Poly(t,dark,82,89,96,64,100,35,111,16,117,32,113,61,100,85,91,93);Poly(t,main,90,81,101,58,102,36,111,18,114,33,111,58,99,79);Poly(t,hi,103,43,105,27,111,18,114,33,112,40);if(evo)Fin(t,94,56,28,-34,ink,hi,pale);}
            Volume(t,73,81,33,25,ink,dark,main,hi,root);
            for(int i=0;i<4;i++){int x=36+i*19,y=101+(i%2)*2;Volume(t,x,y,9+(evo?1:0),12,ink,dark,main,hi,i+root);Claw(t,x,y+6,5,ink,pale);}
            if(mouse){Volume(t,22,25,16,18,ink,dark,main,hi,root);E(t,22,25,9,12,C("d4a19b"));Volume(t,66,23,16,18,ink,dark,main,hi,root);E(t,66,23,9,12,C("d4a19b"));}
            else if(hound){Poly(t,ink,12,42,12,11,30,30,46,15,51,43);Poly(t,main,15,37,15,17,29,33,45,21,48,38);Poly(t,hi,18,31,18,23,28,34);}
            else{Fin(t,25,36,-19,-29,ink,main,hi);Fin(t,49,36,22,-29,ink,main,hi);}
            Volume(t,headX,headY,hr,26,ink,dark,main,hi,root);
            if(hound)FurTufts(t,30,67,6,dark,hi);
            Volume(t,headX-5,headY+15,19,10,ink,dark,pale,C("f5e7d2"),root);
            Eye(t,headX-11,headY-4,main,ink,7);Eye(t,headX+10,headY-5,main,ink,6);E(t,headX-4,headY+12,4,3,ink);
            L(t,headX-4,headY+15,headX+3,headY+19,1,ink);
            for(int i=0;i<4;i++){int x=66+i*8;L(t,x,69,x+4,76,2,Color.Lerp(dark,main,.2f));}
            if(evo){for(int i=0;i<4;i++)Fin(t,51+i*13,65-i*2,9,-14,ink,dark,hi);FurTufts(t,22,70,7,main,hi);}
            break;}
        case 3:case 4:case 14:{
            bool bat=shape==4,moth=shape==14;
            for(int side=-1;side<=1;side+=2){
                int edge=64+side*57;
                if(bat){Poly(t,ink,64,62,64+side*22,18,edge,31,edge-side*6,59,edge-side*18,53,64+side*23,80);Poly(t,dark,64+side*3,59,64+side*23,22,edge-side*3,34,edge-side*8,54,edge-side*18,48,64+side*24,75);L(t,64+side*7,61,64+side*23,25,3,hi);L(t,64+side*23,25,edge-side*4,35,2,hi);L(t,64+side*23,25,edge-side*18,49,2,main);}
                else if(moth){Volume(t,64+side*31,43,26,33,ink,dark,main,hi,root+side);Volume(t,64+side*25,81,20,23,ink,dark,main,hi,root);E(t,64+side*36,40,12,12,dark);E(t,64+side*36,40,8,8,hi);E(t,64+side*36,40,4,4,ink);L(t,64+side*5,65,64+side*44,25,2,dark);}
                else for(int i=0;i<6;i++){int xx=64+side*(52-i*6),yy=25+i*9;Poly(t,ink,64,63,xx,yy,xx+side*3,yy+22,64+side*(25-i*2),85);Poly(t,i%2==0?main:dark,64+side*2,63,xx-side*2,yy+5,xx,yy+18,64+side*(24-i*2),80);L(t,xx-side*2,yy+5,64+side*15,65,2,hi);}
            }
            if(!bat&&!moth){for(int i=0;i<3;i++)Fin(t,55+i*9,85,(i-1)*12,28,ink,main,hi);}
            Volume(t,64,78,19,29,ink,dark,main,hi,root);
            Volume(t,61,49,24,22,ink,dark,main,hi,root+1);
            Eye(t,49,47,main,ink,6);Eye(t,70,46,main,ink,6);
            if(bat){Fin(t,47,31,-10,-22,ink,main,hi);Fin(t,74,31,10,-22,ink,main,hi);Claw(t,60,61,4,ink,pale);}
            else if(moth){L(t,49,31,35,13,3,ink);L(t,74,31,88,13,3,ink);E(t,35,13,4,4,hi);E(t,88,13,4,4,hi);}
            else{Poly(t,ink,52,55,72,55,63,69);Poly(t,C("dfad62"),55,57,69,57,63,65);Claw(t,54,105,5,ink,pale);Claw(t,73,105,5,ink,pale);}
            if(evo){for(int i=0;i<3;i++)Fin(t,49+i*11,35,(i-1)*14,-25,ink,main,hi);}
            break;}
        case 5:{
            // Dragon: serpentine body, asymmetric wings, horns and articulated tail.
            L(t,70,89,103,80,15,ink);L(t,103,80,115,53,12,ink);L(t,115,53,103,31,9,ink);
            L(t,70,88,103,79,11,dark);L(t,103,79,114,53,8,main);L(t,114,53,103,31,5,hi);
            Fin(t,79,62,42,-42,ink,dark,hi);Fin(t,66,65,-40,-30,ink,main,hi);
            Volume(t,67,80,27,31,ink,dark,main,hi,root);Volume(t,52,78,14,24,ink,dark,pale,C("f0e2c6"),root);
            for(int i=0;i<3;i++)L(t,41,68+i*10,62,68+i*10,1,dark);
            Volume(t,49,43,29,23,ink,dark,main,hi,root);Volume(t,29,51,17,11,ink,dark,main,hi,root+3);
            Eye(t,44,39,main,ink,7);E(t,23,50,3,2,ink);L(t,24,58,47,57,2,ink);
            Fin(t,49,25,-12,-20,ink,pale,hi);Fin(t,65,28,17,-23,ink,pale,hi);
            Volume(t,40,100,11,15,ink,dark,main,hi,root);Volume(t,79,102,15,13,ink,dark,main,hi,root);Claw(t,39,110,7,ink,pale);Claw(t,77,110,8,ink,pale);
            if(evo){for(int i=0;i<4;i++)Fin(t,68+i*9,63+i*3,10,-18,ink,dark,hi);}
            break;}
        case 6:case 8:{
            bool beetle=shape==6;
            for(int i=0;i<3;i++){int y=66+i*15;L(t,37,y,10,y+13,11,ink);L(t,37,y,10,y+13,7,dark);L(t,90,y,117,y+10,11,ink);L(t,90,y,117,y+10,7,main);Claw(t,12,y+15,4,ink,pale);Claw(t,115,y+12,4,ink,pale);}
            Volume(t,66,67,42,37,ink,dark,main,hi,root);
            if(beetle){L(t,65,32,65,98,3,ink);for(int i=0;i<4;i++){int y=45+i*11;L(t,40,y,60,y+5,1,hi);L(t,72,y+5,92,y,1,hi);}}
            else{for(int j=0;j<2;j++)for(int i=0;i<3;i++)Plate(t,42+i*24,49+j*24,14,14,ink,dark,main,hi);}
            Volume(t,64,92,23,18,ink,dark,main,hi,root);Eye(t,54,90,hi,ink,5);Eye(t,73,90,hi,ink,5);
            if(beetle){Fin(t,55,82,-23,-43,ink,main,hi);Fin(t,73,82,23,-43,ink,main,hi);}
            else{Claw(t,46,110,7,ink,pale);Claw(t,81,110,7,ink,pale);}
            if(evo){for(int i=0;i<5;i++)Gem(t,28+i*18,35+i%2*4,12,main,hi,ink);}
            break;}
        case 7:{
            // A heavy bipedal golem, with broad shoulders and discrete stone plates.
            Plate(t,64,68,31,35,ink,dark,main,hi);
            Plate(t,31,55,19,23,ink,dark,main,hi);Plate(t,97,55,19,23,ink,dark,main,hi);
            Plate(t,17,82,14,24,ink,dark,main,hi);Plate(t,110,82,14,24,ink,dark,main,hi);
            Plate(t,44,103,17,15,ink,dark,main,hi);Plate(t,84,103,17,15,ink,dark,main,hi);
            Plate(t,64,37,24,19,ink,dark,main,hi);
            R(t,47,34,11,5,C("81c9c3"));R(t,70,34,11,5,C("81c9c3"));R(t,49,34,6,2,pale);R(t,72,34,6,2,pale);
            Gem(t,64,67,14,C("569c9a"),C("dbefce"),ink);
            for(int i=0;i<4;i++){int x=44+i*13;L(t,x,78,x+5,86,1,dark);L(t,x+5,86,x+2,93,1,dark);}
            if(evo){Gem(t,24,39,18,main,hi,ink);Gem(t,104,39,18,main,hi,ink);Gem(t,64,14,11,main,hi,ink);}
            break;}
        case 9:{
            // Jellyfish: individually curved tentacles and translucent-looking bell.
            for(int i=0;i<7;i++){int x=30+i*11;L(t,x,65,x-6+i%3*6,82,8,ink);L(t,x-6+i%3*6,82,x+5,99,7,ink);L(t,x+5,99,x-3,111,5,ink);L(t,x,65,x-6+i%3*6,82,5,main);L(t,x-6+i%3*6,82,x+5,99,4,hi);L(t,x+5,99,x-3,111,3,main);}
            Volume(t,64,47,45,34,ink,dark,main,hi,root);
            E(t,64,65,39,10,dark);for(int i=0;i<6;i++)E(t,28+i*14,65,7,7,hi);
            Eye(t,47,45,main,ink,7);Eye(t,80,45,main,ink,7);E(t,64,56,4,2,ink);
            for(int i=0;i<9;i++){int x=33+Hash(i,4,root)%62,y=23+Hash(i,5,root)%14;E(t,x,y,2,2,pale);}
            if(evo){for(int i=0;i<3;i++)Gem(t,42+i*22,22,11,main,hi,ink);}
            break;}
        case 10:case 11:{
            bool serpent=shape==11;
            if(serpent){L(t,75,82,108,87,28,ink);L(t,108,87,110,56,23,ink);L(t,110,56,91,32,17,ink);L(t,75,82,108,86,24,dark);L(t,108,86,110,56,19,main);L(t,110,56,91,32,13,hi);Fin(t,99,38,23,-25,ink,main,hi);Fin(t,99,38,-11,-27,ink,dark,hi);}
            else {Fin(t,72,81,47,-25,ink,main,hi);for(int i=0;i<3;i++){Fin(t,28,40+i*10,-22,-9,ink,main,hi);Fin(t,77,41+i*10,19,-10,ink,main,hi);}}
            Volume(t,66,79,35,24,ink,dark,main,hi,root);Volume(t,41,53,32,27,ink,dark,main,hi,root);
            Volume(t,35,68,22,12,ink,dark,pale,C("f2e7cb"),root);Eye(t,28,50,main,ink,7);Eye(t,51,47,main,ink,7);
            L(t,30,69,41,73,1,ink);L(t,41,73,48,69,1,ink);
            if(!serpent){for(int i=0;i<3;i++){Volume(t,34+i*22,100,9,11,ink,dark,main,hi,root);Claw(t,34+i*22,106,5,ink,pale);}}
            for(int i=0;i<5;i++){int x=54+i*9,y=79+i%2*5;L(t,x,y,x+4,y+4,1,hi);}
            if(evo){for(int i=0;i<5;i++)Fin(t,53+i*10,58+i%2*5,7,-22,ink,main,hi);}
            break;}
        case 12:case 13:{
            bool plant=shape==13;
            for(int i=0;i<5;i++){int x=30+i*17;L(t,x,86,x-8+i*3,113,12,ink);L(t,x,86,x-8+i*3,110,8,main);}
            Volume(t,64,80,29,31,ink,dark,main,hi,root);
            if(plant){for(int i=0;i<7;i++){float a=i*Mathf.PI/3.5f;int x=64+Mathf.RoundToInt(Mathf.Cos(a)*28),y=41+Mathf.RoundToInt(Mathf.Sin(a)*22);Volume(t,x,y,18,19,ink,dark,main,hi,root+i);L(t,64,48,x,y,2,hi);}Volume(t,64,43,20,19,ink,dark,hi,pale,root);}
            else {Volume(t,64,39,49,30,ink,dark,main,hi,root);E(t,64,57,42,9,dark);for(int i=0;i<11;i++){int x=29+Hash(i,3,root)%70,y=24+Hash(i,4,root)%24;E(t,x,y,4+i%3,3,pale);}}
            Volume(t,64,78,21,16,ink,dark,pale,C("f2e4ce"),root);Eye(t,54,75,main,ink,6);Eye(t,74,75,main,ink,6);L(t,59,86,69,86,1,ink);
            if(evo){for(int i=0;i<3;i++){Volume(t,25+i*39,24,12,14,ink,dark,main,hi,root);E(t,25+i*39,20,4,3,pale);}}
            break;}
        default:{
            // Wisp: floating core, spiraling arms and luminous halo.
            for(int i=0;i<6;i++){float a=i*Mathf.PI/3;int x=64+Mathf.RoundToInt(Mathf.Cos(a)*43),y=60+Mathf.RoundToInt(Mathf.Sin(a)*43);Gem(t,x,y,9+i%3,main,hi,ink);}
            Volume(t,64,60,33,36,ink,dark,main,hi,root);Volume(t,64,58,23,25,ink,dark,hi,pale,root);
            Eye(t,53,56,main,ink,6);Eye(t,75,56,main,ink,6);Gem(t,64,79,9,main,hi,ink);
            if(evo){for(int i=0;i<8;i++){float a=i*Mathf.PI/4;int x=64+Mathf.RoundToInt(Mathf.Cos(a)*49),y=60+Mathf.RoundToInt(Mathf.Sin(a)*49);Gem(t,x,y,6,main,hi,ink);}}
            break;}
        }
        // Species-specific element markings, kept small enough to preserve silhouette.
        if(species.Type==Element.Flame){for(int i=0;i<3;i++)Fin(t,84+i*9,35-i*4,8,-17,ink,C("e38a4a"),C("ffe2a1"));}
        if(species.Type==Element.Spark){Poly(t,ink,80,19,100,7,95,22,108,22,87,43,92,27,80,27);Poly(t,hi,83,20,96,12,92,24,103,24,90,36,94,25,83,25);}
        if(species.Type==Element.Frost){for(int i=0;i<3;i++)Gem(t,83+i*12,32+i%2*6,8,main,hi,ink);}
        if(id==27){ // Ferrarune is taller and has a heavy armored head and shoulders.
            Plate(t,64,31,29,22,ink,dark,main,hi);R(t,43,29,15,5,C("78d0d1"));R(t,70,29,15,5,C("78d0d1"));Gem(t,64,15,9,C("64a7a5"),C("d7f0dc"),ink);
        }
        if(id==59){for(int i=0;i<5;i++)Fin(t,27+i*18,50,8,-28,ink,main,hi);}
        return Done(t);
    }
 }
}
