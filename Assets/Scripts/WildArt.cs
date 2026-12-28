using UnityEngine;
namespace Entermon {
 // Pixel-space creature rig. Draw each pose separately, including the portrait close-up.
 internal sealed class WildArt {
    readonly Color32[] pixels;
    readonly int size;
    readonly bool portrait,adult;
    readonly int family,kind,variant;
    static readonly int[] bodies={0x78b845,0xf5bd46,0x39acbb,0xd86032,0xc0ad32,
        0xb18160,0xf5cc75,0x468dbb,0xe29d4e,0xd94e46,0x9bd5ed,0x674592,0x518ccd,0x7d9853,0x69c7e9,
        0xead6a1,0x7c9bcf,0x835482,0xe5a92a,0xff9f58,0x309875,0x3577bd,0x328c98,0x917349,0x8e539f,
        0xb84329,0x514b86,0x92778d,0x516784,0xff8335};
    readonly int main,light,shade,trim,gem;
    const int ink=0x192139,cream=0xffedc4,white=0xfffcf4;
    static int Mix(int a,int b,int percent){
        int result=0;
        for(int i=0;i<24;i+=8)result|=((((a>>i)&255)*(100-percent)+((b>>i)&255)*percent)/100)<<i;
        return result;
    }
    WildArt(int id,bool face){
        family=(id-60)%30;kind=family%10;variant=family/10;adult=id>=90;
        portrait=face;size=face?96:128;pixels=new Color32[size*size];
        main=bodies[family];light=Mix(main,white,41);shade=Mix(main,ink,52);
        gem=new[]{0xffbb4a,0x74f4ef,0xf794c7,0x9cffac,0xffdd66,0x76e2fc}[family/5];
        trim=adult?gem:cream;
    }
    void Dot(int x,int y,int c){
        if(portrait){x-=1;y-=5;}
        if(x<0||y<0||x>=size||y>=size)return;
        pixels[(size-1-y)*size+x]=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
    }
    void Oval(int cx,int cy,int w,int h,int c){
        for(int y=-h;y<=h;y++){
            int dx=(int)(w*System.Math.Sqrt(1.0-y*y/(double)(h*h)));
            for(int x=-dx;x<=dx;x++)Dot(cx+x,cy+y,c);
        }
    }
    void Ball(int x,int y,int w,int h,int c){
        Oval(x,y,w+2,h+2,ink);Oval(x,y,w,h,Mix(c,ink,46));
        Oval(x-1,y-h/5,w-1,h*4/5,c);Oval(x-w/3,y-h/2,w/3,Mathf.Max(1,h/6),Mix(c,white,40));
    }
    void Line(int x,int y,int u,int v,int r,int c){
        int n=Mathf.Max(1,Mathf.Max(Mathf.Abs(u-x),Mathf.Abs(v-y)));
        for(int i=0;i<=n;i++)Oval(x+(u-x)*i/n,y+(v-y)*i/n,r,r,c);
    }
    void Spike(int x,int y,int u,int v,int r,int c){
        for(int pass=0;pass<2;pass++)for(int i=0;i<=18;i++){
            int a=x+(u-x)*i/18,b=y+(v-y)*i/18;
            int width=1+r*(18-i)/18;
            Oval(a,b,width+(pass==0?2:0),width+(pass==0?2:0),pass==0?ink:c);
        }
        Line(x-2,y-2,(x+u)/2-2,(y+v)/2-2,1,Mix(c,white,55));
    }
    void Eye(int x,int y,int r,bool strike){
        Oval(x,y,r+2,r+4,ink);Oval(x,y,r,r+2,white);
        Oval(x-1,y+1,r-1,r+1,gem);Oval(x-2,y,r-2,r,ink);
        Oval(x-3,y-3,2,2,white);Dot(x+1,y+3,white);
        if(strike||adult)Line(x-r-1,y-r+1,x+r,y-r-4,2,ink);
    }
    void Draw(bool attack){
        int x=portrait?44:attack?33:41,y=portrait?51:attack?63:53;
        int k=adult?5:0,b=attack?66:76,d=attack?13:0;
        if(!portrait){
            // Tail and distal limbs, followed by the torso and near limbs.
            if(kind==8){
                for(int j=0;j<18;j++){
                    int cx=109-j*j/5,cy=56+j*3-d;
                    Oval(cx,cy,8+j/2,9+j/2,ink);
                }
                for(int j=0;j<18;j++){
                    int cx=109-j*j/5,cy=56+j*3-d;
                    Oval(cx,cy,6+j/2,7+j/2,j%5==1?trim:main);
                    Oval(cx+3,cy,2,2,light);
                }
                Spike(108,59-d,112,29-d,7,trim);
            }else if(kind==1||kind==4||kind==6){
                for(int i=0;i<4;i++)Spike(72,73,109-i*4,88+i*6-d,7,i%2==0?main:trim);
            }else{
                Spike(86,b,112,52-d-variant*6,11+k,main);
                Ball(108,49-d-variant*6,8+k,10+k,kind==9?0xffba39:trim);
            }
            if(kind!=6&&kind!=8)for(int j=0;j<2;j++)Ball(48+j*36,101-d,12,9,shade);
            if(kind==3||kind==7||adult)for(int j=0;j<5;j++)Spike(47+j*11,b-16,52+j*12,b-32-j%2*9-k,7,j%2==0?trim:shade);
            Ball(67,b,31+k,24+k,main);Oval(61,b+8,20,12,trim);
            if(kind==5||kind==0){
                for(int i=0;i<3;i++)Line(70+i*7,b-13,74+i*7,b-4,2,shade);
            }
            if(kind==2){
                for(int j=0;j<3;j++)Spike(80,b+j*6,110,b-10+j*10,5,j==1?trim:light);
            }
            if(kind==6){
                for(int j=0;j<3;j++)Ball(88+j*11,b-16-j*10,3+j,3+j,gem);
            }
            if(kind==9||family==25){
                Spike(91,b-6,106,b-45,10,0xff653a);
                Spike(95,b-6,113,b-32,6,0xffce42);
            }
            if(kind==3||kind==7)for(int j=0;j<3;j++)Ball(61+j*13,b-6+j%2*6,10,14,j%2==0?shade:light);
            if(kind==1||kind==4){
                for(int j=0;j<4;j++)Spike(73,b-4,111-j*10,49-j*8-d,9,j%2==0?trim:main);
                if(kind==4){Ball(87,b-9,15,19,shade);Ball(88,b-10,9,10,gem);Oval(88,b-10,5,6,ink);}
            }else if(kind==6){
                for(int j=-1;j<2;j++)Spike(62+j*15,b+7,64+j*25,109-d,7,trim);
            }else if(kind!=8){
                Ball(84+d,b+22,13,11,main);Ball(48-d,b+23-d,12,11,light);
                for(int j=0;j<3;j++)Oval(40-d+j*5,b+29-d,2,3,cream);
            }
            if(kind==7){Ball(26-d,b+9,13,13,main);Spike(22-d,b+6,21-d,b-9,5,trim);}
        }
        int radius=portrait?35:23+k;
        int top=y-radius+5;
        int reach=portrait?9:Mathf.Max(6,top-23-variant*2);
        if(kind==0||kind==9){
            for(int i=-1;i<=1;i+=2){
                int ex=x+i*(18+variant*3),ey=reach+(attack?10:0);
                Spike(x+i*12,top+7,ex,ey,9,main);
                Line(x+i*13,top+5,ex,ey+5,3,trim);
            }
        }else if(kind==5||kind==3){
            for(int i=-1;i<=1;i+=2){
                Spike(x+i*14,top+8,x+i*24,reach,7,trim);
                if(adult||variant==1)Spike(x+i*18,top-2,x+i*30,reach+5,4,trim);
            }
        }else if(kind==2||kind==8){
            for(int j=0;j<3;j++)Spike(x+16,y-7+j*7,x+radius+13,y-25+j*15,6,j==1?gem:main);
        }else if(kind==4||kind==7){
            for(int i=-1;i<=1;i+=2){
                Line(x+i*9,top+4,x+i*21,reach+2,2,ink);
                Ball(x+i*21,reach+2,4,4,gem);
            }
        }else{
            for(int i=-1;i<=1;i++)Spike(x+i*10,top+8,x+i*15+7,reach+5*i*i,7,i==0?trim:main);
        }
        Ball(x,y,radius,radius-3,main);
        Oval(x-3,y+7,radius-5,radius/2+1,trim);
        if(family==0||family==20||family==13){
            for(int j=-1;j<2;j++)Spike(x,top+6,x+12*j,top-6-4*(1-j*j),4,j==0?light:shade);
        }
        if(family==16||family==15||family==1){
            Oval(x+2,top-6,17,5,ink);Oval(x+2,top-6,15,3,gem);Oval(x+2,top-6,11,1,shade);
        }
        if(variant==1)Oval(x-3,y-1,radius-3,10,shade);
        if(variant==2)for(int i=-1;i<=1;i++)Line(x+11+i*5,y-14,x+7+i*5,y-8,2,shade);
        if(adult){
            Spike(x,top+6,x+2,reach,6,gem);
            Ball(x,top+7,5,6,gem);
            for(int i=-1;i<=1;i+=2)Spike(x+i*(radius-4),y+9,x+i*(radius+5),y+21,5,trim);
        }
        int eye=portrait?8:5;
        Eye(x-radius/2-3,y,eye,attack);Eye(x+radius/3,y,eye+1,attack);
        if(kind==1)Spike(x-6,y+10,x-14,y+16,4,0xffae38);
        else{
            Oval(x-6,y+8,4,2,ink);
            if(attack){Oval(x-6,y+15,6,5,ink);Oval(x-6,y+17,4,2,0xf28291);}
            else{Line(x-6,y+10,x-3,y+13,1,ink);Line(x-3,y+13,x+1,y+11,1,ink);}
        }
        if(kind==2||kind==9)for(int i=0;i<2;i++)Line(x+14,y+8+i*4,x+radius+5,y+5+i*9,1,ink);
    }
    internal static Color32[] Render(int id,bool attack,bool portrait=false){
        var rig=new WildArt(id,portrait);rig.Draw(attack);return rig.pixels;
    }
    internal static Texture2D Texture(Color32[] pixels,int side){
        var t=new Texture2D(side,side,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        t.SetPixels32(pixels);t.Apply(false,true);return t;
    }
 }
}
