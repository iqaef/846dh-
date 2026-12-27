using UnityEngine;
namespace Entermon
{
    internal static class Art
    {
        internal static Color C(string hex) { Color c; return ColorUtility.TryParseHtmlString("#"+hex,out c)?c:Color.magenta; }
        static Texture2D Tex(int w,int h) { return new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp}; }
        static void Set(Texture2D t,int x,int y,Color c) { if(x>=0&&y>=0&&x<t.width&&y<t.height)t.SetPixel(x,t.height-1-y,c); }
        static void Box(Texture2D t,int x,int y,int w,int h,Color c) { for(int j=y;j<y+h;j++)for(int i=x;i<x+w;i++)Set(t,i,j,c); }
        static void Ellipse(Texture2D t,int cx,int cy,int rx,int ry,Color c) { for(int y=cy-ry;y<=cy+ry;y++)for(int x=cx-rx;x<=cx+rx;x++)if((x-cx)*(x-cx)/(float)(rx*rx)+(y-cy)*(y-cy)/(float)(ry*ry)<=1)Set(t,x,y,c); }
        internal static Texture2D Tile(int kind,int variant)
        {
            var t=Tex(16,16);
            var grass=C("497c57"); var dark=C("315e48"); var light=C("75a568");
            Box(t,0,0,16,16,grass);
            for(int i=0;i<13;i++){int x=(i*7+variant*3)%16,y=(i*11+variant*5)%16; Set(t,x,y,i%3==0?light:dark);}
            if(kind==1){Box(t,0,0,16,16,C("ae9674"));for(int i=0;i<17;i++)Set(t,(i*7+variant)%16,(i*3+variant*2)%16,C(i%2==0?"cbb28c":"8b785e"));}
            if(kind==2){Ellipse(t,8,13,7,3,C("294939"));Box(t,7,9,3,6,C("71503e"));Ellipse(t,8,6,7,6,C("23483e"));Ellipse(t,7,5,6,5,C("39705a"));Ellipse(t,5,3,3,2,C("63966b"));Box(t,3,7,3,1,C("4b8863"));}
            if(kind==3){Box(t,0,0,16,16,C("346c86"));for(int i=0;i<4;i++){int x=(i*7+variant*4)%12,y=(i*5+variant*2)%16;Box(t,x,y,4,1,C(i%2==0?"6bb4b6":"28556e"));}}
            if(kind==4){for(int i=0;i<7;i++){int x=(i*5+variant)%14,y=4+(i*7+variant)%12;Box(t,x,y-3,1,4,dark);Set(t,x+1,y-2,light);Set(t,x-1,y-1,C("9cbd70"));}}
            if(kind==5){Box(t,1,5,14,10,C("d0c0a3"));Box(t,2,1,12,6,C("834e53"));Box(t,1,5,14,2,C("b66b59"));Box(t,6,9,4,6,C("493c49"));Box(t,2,8,3,3,C("72aeb6"));Box(t,11,8,3,3,C("72aeb6"));}
            if(kind==6){Box(t,2,3,12,11,C("34465a"));Box(t,3,2,10,9,C("a9c7bc"));Box(t,5,5,6,3,C("4a8f84"));Box(t,7,4,2,5,C("dcecb8"));Box(t,5,6,6,1,C("dcecb8"));}
            if(kind==7){Box(t,6,4,3,10,C("694b3e"));Box(t,2,2,12,6,C("d3b77b"));Box(t,3,3,10,4,C("846d50"));Box(t,5,4,6,1,C("e8d4a0"));}
            t.Apply();return t;
        }
        internal static Texture2D Hero()
        {
            var t=Tex(16,20);Box(t,0,0,16,20,Color.clear);
            Ellipse(t,8,18,6,2,C("254b49"));Box(t,4,12,3,7,C("28394d"));Box(t,9,12,3,7,C("28394d"));Box(t,3,17,5,2,C("172837"));Box(t,9,17,5,2,C("172837"));
            Box(t,4,7,8,8,C("203e50"));Box(t,5,8,6,6,C("d3a66c"));Box(t,2,9,3,5,C("4c7780"));Box(t,12,9,2,5,C("4c7780"));Box(t,6,10,3,5,C("477a81"));
            Box(t,4,1,8,7,C("44374a"));Box(t,5,3,6,5,C("f1c49b"));Box(t,3,1,10,3,C("535c70"));Box(t,4,0,8,2,C("83a6a4"));Box(t,10,3,4,1,C("83a6a4"));Set(t,6,5,C("273643"));Set(t,10,5,C("273643"));t.Apply();return t;
        }
        internal static Texture2D Monster(int id)
        {
            string[] mains={"6dba78","cf694b","61a5d0","8c879c","dfbe57","8eae63"};
            string[] lights={"b5df8d","ffc17a","a7e8e4","c3c4cf","fff0a0","d9d994"};
            string[] accents={"427b59","f3a14c","4176a6","5a546f","ad794c","59816d"};
            Color main=C(mains[id]),light=C(lights[id]),acc=C(accents[id]),edge=C("263243");
            var t=Tex(24,24);Box(t,0,0,24,24,Color.clear);
            Ellipse(t,12,21,10,2,C("394953"));
            if(id==0||id==5){Ellipse(t,19,10,4,7,edge);Ellipse(t,19,9,3,6,acc);Ellipse(t,19,7,2,4,light);Ellipse(t,5,6,3,5,edge);Ellipse(t,5,6,2,4,main);}
            if(id==1){Ellipse(t,19,9,4,6,edge);Ellipse(t,19,9,3,5,acc);Ellipse(t,20,6,2,3,light);Box(t,4,2,3,6,edge);Box(t,5,3,2,4,light);}
            if(id==2){Ellipse(t,20,13,3,5,edge);Ellipse(t,20,13,2,4,light);Ellipse(t,4,8,3,4,edge);Ellipse(t,4,8,2,3,acc);}
            if(id==3){Ellipse(t,12,13,9,8,edge);Ellipse(t,11,12,8,7,acc);Box(t,11,4,5,7,light);}
            if(id==4){Ellipse(t,4,12,4,7,edge);Ellipse(t,4,12,3,6,acc);Ellipse(t,19,12,4,7,edge);Ellipse(t,19,12,3,6,acc);Box(t,11,1,3,7,light);}
            Ellipse(t,12,14,8,7,edge);Ellipse(t,12,13,7,6,main);Ellipse(t,10,10,5,3,light);
            Box(t,6,18,4,3,edge);Box(t,14,18,4,3,edge);Box(t,7,18,2,2,acc);Box(t,15,18,2,2,acc);
            Ellipse(t,9,9,5,5,edge);Ellipse(t,9,8,4,4,main);Box(t,7,5,4,2,light);Box(t,6,8,2,3,edge);Box(t,11,8,2,3,edge);Set(t,6,8,Color.white);Set(t,11,8,Color.white);Box(t,8,12,3,1,acc);
            if(id==5){Ellipse(t,9,4,7,3,edge);Ellipse(t,9,3,6,2,light);Set(t,7,3,main);Set(t,12,3,main);}
            t.Apply();return t;
        }
    }
}
