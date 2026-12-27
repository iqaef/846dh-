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
            if(kind==8){Box(t,1,7,14,9,C("88644f"));Box(t,1,4,14,4,C("e5c783"));for(int i=1;i<15;i+=4)Box(t,i,4,2,4,C("b66b59"));Box(t,4,10,8,2,C("edce92"));}
            if(kind==9){Ellipse(t,8,13,5,2,C("28483f"));Box(t,5,7,6,6,C("765b86"));Box(t,4,2,8,6,C("302e45"));Box(t,5,3,6,4,C("edc49f"));Set(t,6,5,C("382e43"));Set(t,9,5,C("382e43"));Box(t,5,13,2,2,C("263243"));Box(t,9,13,2,2,C("263243"));}
            if(kind==10){Box(t,0,0,16,16,C("726b79"));for(int y=0;y<16;y+=4){Box(t,0,y,16,1,C("4b485b"));for(int x=(y%8==0?0:4);x<16;x+=8)Box(t,x,y,1,4,C("4b485b"));}}
            if(kind==11){Box(t,0,0,16,16,C("565461"));Box(t,1,1,14,14,C("373d4f"));Box(t,2,2,12,4,C("646d78"));Box(t,4,8,2,4,C("83ccce"));Box(t,10,8,2,4,C("83ccce"));}
            if(kind==12){Box(t,1,2,14,14,C("333949"));Box(t,2,3,12,13,C("656c81"));Box(t,4,5,8,11,C("1c2839"));Box(t,6,6,4,10,C("577fa0"));Box(t,7,8,2,7,C("b4d5c7"));}
            if(kind==13){Box(t,0,0,16,16,C("464b60"));for(int i=0;i<4;i++){int x=2+i*4;Box(t,x,6-i%2*3,2,6,C("6eb6c4"));Set(t,x,5-i%2*3,C("c9e6d5"));}}
            if(kind==14){Box(t,0,0,16,16,C("776d62"));Box(t,2,3,12,11,C("313e4e"));Box(t,3,4,10,10,C("ae9264"));Box(t,5,6,6,6,C("e0c782"));Box(t,7,7,2,4,C("748fa0"));}
            if(kind==7){Box(t,6,4,3,10,C("694b3e"));Box(t,2,2,12,6,C("d3b77b"));Box(t,3,3,10,4,C("846d50"));Box(t,5,4,6,1,C("e8d4a0"));}
            t.Apply();return t;
        }
        internal static Texture2D Hero(int frame=0,int direction=0)
        {
            var t=Tex(16,20);Box(t,0,0,16,20,Color.clear);
            Ellipse(t,8,18,6,2,C("254b49"));Box(t,4,12,3,7,C("28394d"));Box(t,9,12,3,7,C("28394d"));Box(t,3,17-(frame==1?2:0),5,2,C("172837"));Box(t,9,17-(frame==2?2:0),5,2,C("172837"));
            Box(t,4,7,8,8,C("203e50"));Box(t,5,8,6,6,C("d3a66c"));Box(t,2,9,3,5,C("4c7780"));Box(t,12,9,2,5,C("4c7780"));Box(t,6,10,3,5,C("477a81"));
            Box(t,4,1,8,7,C("44374a"));Box(t,5,3,6,5,C("f1c49b"));Box(t,3,1,10,3,C("535c70"));Box(t,4,0,8,2,C("83a6a4"));Box(t,10,3,4,1,C("83a6a4"));Set(t,6,5,C("273643"));Set(t,10,5,C("273643"));if(direction==1){Box(t,5,3,6,5,C("44374a"));Box(t,4,8,8,6,C("715d4b"));Box(t,5,9,6,4,C("ad8966"));}else if(direction>=2){Box(t,5,3,6,5,C("44374a"));int x=direction==2?4:9;Box(t,x,3,3,5,C("f1c49b"));Set(t,x+1,5,C("273643"));Box(t,direction==2?9:4,9,4,5,C("ad8966"));}t.Apply();return t;
        }
        internal static Texture2D Monster(int id)
        {
            if(id>=30)return NorthernMonster(id);if(id>=12)return NewMonster(id);if(id>=6)return Evolved(id-6);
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
        static Texture2D Evolved(int id)
        {
            var t=Tex(40,40);Box(t,0,0,40,40,Color.clear);
            string[] main={"588d57","cc5744","3d91b5","6e647c","c69b42","889b51"};
            string[] high={"b8dc8f","ffbe67","b4e6df","c9c4d6","ffe5a0","e4d6a0"};
            string[] low={"365b47","713a49","345977","423a56","83643f","536b50"};
            Color a=C(main[id]),b=C(high[id]),d=C(low[id]),o=C("202d3b");
            Ellipse(t,20,36,17,3,C("394953"));
            if(id==0){for(int i=0;i<5;i++){int x=7+i*6;Box(t,x,4+i%2*3,3,20,o);Ellipse(t,x+1,7+i%2*3,4,5,d);Ellipse(t,x,5+i%2*3,3,4,b);}Ellipse(t,32,20,6,9,d);}
            if(id==1){for(int i=0;i<6;i++){int x=5+i*6;Ellipse(t,x,12+(i%2)*3,4,11,o);Ellipse(t,x,13+(i%2)*3,3,9,a);Ellipse(t,x,9+(i%2)*3,2,5,b);}Ellipse(t,33,23,5,10,b);}
            if(id==2){Ellipse(t,30,17,8,13,o);Ellipse(t,30,17,7,12,d);Ellipse(t,31,11,5,6,b);Ellipse(t,5,21,5,8,a);}
            if(id==3){for(int i=0;i<5;i++){int x=6+6*i;int y=4+(i%2)*5;Box(t,x,y,5,20,o);Box(t,x+1,y+1,3,17,b);Box(t,x+2,y+2,1,12,a);}}
            if(id==4){Ellipse(t,5,19,5,14,o);Ellipse(t,5,18,4,12,a);Ellipse(t,34,19,5,14,o);Ellipse(t,34,18,4,12,a);for(int i=0;i<4;i++){Box(t,2+i*2,8+i*3,2,12,b);Box(t,36-i*2,8+i*3,2,12,b);}Box(t,18,2,4,16,b);}
            if(id==5){Ellipse(t,20,11,18,10,o);Ellipse(t,20,10,17,9,a);Ellipse(t,17,7,12,5,b);for(int i=0;i<6;i++)Ellipse(t,7+i*5,9+(i%2)*4,2,2,d);Box(t,15,12,10,14,b);}
            Ellipse(t,21,25,12,10,o);Ellipse(t,21,24,11,9,a);Ellipse(t,18,22,8,5,b);Box(t,10,30,7,6,o);Box(t,25,30,7,6,o);Box(t,11,30,5,4,d);Box(t,26,30,5,4,d);
            Ellipse(t,15,17,9,8,o);Ellipse(t,15,16,8,7,a);Ellipse(t,13,13,5,3,b);Box(t,9,16,3,4,o);Box(t,18,16,3,4,o);Set(t,9,16,Color.white);Set(t,18,16,Color.white);Box(t,13,21,4,1,d);
            t.Apply();return t;
        }
        internal static Texture2D Arena()
        {
            var t=Tex(228,75);var sky=C("8dbeb1");var fog=C("b4d2b5");var far=C("648c80");var near=C("3b6559");
            for(int y=0;y<75;y++)Box(t,0,y,228,1,Color.Lerp(sky,C("d0cfa0"),y/75f));
            Ellipse(t,179,12,8,8,C("f1e2b2"));
            for(int i=0;i<10;i++){int x=i*27;Ellipse(t,x,38+(i%3)*3,28,18,far);Ellipse(t,x+6,44+(i%2)*3,24,11,fog);}
            Box(t,0,49,228,26,C("64845e"));
            for(int i=0;i<16;i++){int x=i*15;Ellipse(t,x,44+(i%3)*2,9,12,near);Ellipse(t,x-1,39+(i%3)*2,6,7,C("4c7864"));Box(t,x,46,2,6,C("344f46"));}
            Ellipse(t,53,66,34,7,C("476a54"));Ellipse(t,53,65,31,5,C("91a878"));
            Ellipse(t,181,57,29,6,C("476a54"));Ellipse(t,181,56,26,4,C("91a878"));
            for(int i=0;i<100;i++){int x=(i*37)%228,y=54+(i*19)%21;Set(t,x,y,C(i%2==0?"87a477":"486a54"));}
            t.Apply();return t;
        }

        static void Line(Texture2D t,int x,int y,int ex,int ey,int width,Color c)
        {
            int dx=Mathf.Abs(ex-x),dy=-Mathf.Abs(ey-y),sx=x<ex?1:-1,sy=y<ey?1:-1,err=dx+dy;
            for(int i=0;i<128;i++){Box(t,x-width/2,y-width/2,width,width,c);if(x==ex&&y==ey)break;int e=2*err;if(e>=dy){err+=dy;x+=sx;}if(e<=dx){err+=dx;y+=sy;}}
        }
        static Texture2D NewMonster(int id)
        {
            var t=Tex(48,48);Box(t,0,0,48,48,Color.clear);
            int kind=(id>=24?id-24:id-12);
            bool evolved=id>=24;
            string[] colors={"b86b4a","6395ba","779352","938172","dca94b","6dacc7","d8784b","8b8da9","9eb85f","be9949","528e9c","777b8e"};
            string[] highlights={"f6bf7d","c0e0df","d3d58c","dfc7a2","f6df8e","bde9dc","ffd09a","d6e5ec","e5db8a","f8dfa1","a7d6c6","cad1cf"};
            Color main=C(colors[kind]),hi=C(highlights[kind]),shade=Color.Lerp(main,C("263446"),.48f),ink=C("202d3b");
            Ellipse(t,24,43,20,3,C("394953"));
            if(kind==0||kind==4||kind==9){
                Line(t,30,30,40,16,7,ink);Line(t,30,30,40,16,4,shade);Line(t,40,16,44,12,5,hi);
                Ellipse(t,26,29,14,9,ink);Ellipse(t,26,28,13,8,main);Ellipse(t,21,24,8,4,hi);
                for(int i=0;i<4;i++){int x=13+i*7;Line(t,x,30,x-1,39,5,ink);Line(t,x,30,x-1,37,3,shade);}
                Line(t,10,20,6,9,7,ink);Line(t,10,20,6,10,4,main);Line(t,19,18,22,6,7,ink);Line(t,19,18,22,8,4,hi);
                Ellipse(t,14,23,10,8,ink);Ellipse(t,14,22,9,7,main);Ellipse(t,10,25,5,3,hi);Box(t,9,19,3,4,ink);Set(t,9,19,Color.white);Box(t,18,19,2,3,ink);
            }else if(kind==1||kind==5||kind==10){
                for(int i=0;i<5;i++){int x=10+i*7;Line(t,x,26,x+(i%2==0?3:-3),40-(i%2)*4,5,ink);Line(t,x,26,x+(i%2==0?3:-3),40-(i%2)*4,3,main);Set(t,x+(i%2==0?3:-3),40-(i%2)*4,hi);}
                Ellipse(t,24,20,18,13,ink);Ellipse(t,24,19,17,12,shade);Ellipse(t,23,16,15,9,main);Ellipse(t,20,13,9,4,hi);Ellipse(t,14,20,3,4,ink);Ellipse(t,31,20,3,4,ink);Set(t,13,19,Color.white);Set(t,30,19,Color.white);
                for(int i=0;i<4;i++)Ellipse(t,12+i*8,26,2,2,hi);
            }else if(kind==2||kind==3||kind==7||kind==11){
                for(int i=0;i<5;i++){int x=8+i*8,y=8+(i%2)*3;Line(t,x,24,x+2,y,7,ink);Line(t,x,24,x+2,y+2,4,hi);}
                for(int i=0;i<3;i++){int y=24+i*5;Line(t,12,y,5,y+7,5,ink);Line(t,36,y,43,y+7,5,ink);}
                Ellipse(t,24,26,17,13,ink);Ellipse(t,24,25,16,12,shade);
                for(int i=0;i<3;i++)Ellipse(t,14+i*10,22,6,8,main);
                Box(t,18,14,11,3,hi);Ellipse(t,24,30,10,7,ink);Ellipse(t,24,29,9,6,main);Box(t,18,27,3,3,hi);Box(t,27,27,3,3,hi);
            }else{
                for(int i=0;i<4;i++){Line(t,20,22,3+i*3,8+i*5,7,ink);Line(t,20,22,3+i*3,8+i*5,4,main);Line(t,28,22,45-i*3,8+i*5,7,ink);Line(t,28,22,45-i*3,8+i*5,4,hi);}
                Ellipse(t,24,27,9,14,ink);Ellipse(t,24,26,8,13,shade);Ellipse(t,24,23,6,9,main);Ellipse(t,24,13,7,7,ink);Ellipse(t,24,12,6,6,main);Box(t,20,10,3,4,hi);Box(t,26,10,3,4,hi);Line(t,22,6,16,1,2,hi);Line(t,26,6,32,1,2,hi);
            }
            if(evolved){for(int i=0;i<5;i++){int x=8+i*8;Line(t,x,10+(i%2)*3,x+2,3+(i%2)*2,4,ink);Line(t,x,10+(i%2)*3,x+2,3+(i%2)*2,2,hi);}Ellipse(t,24,34,4,4,hi);Ellipse(t,24,34,2,2,main);}
            t.Apply();return t;
        }

        static Texture2D NorthernMonster(int id)
        {
            var t=Tex(56,56);Box(t,0,0,56,56,Color.clear);
            int kind=(id-30)%15;bool evolved=id>=45;int shape=kind%5;
            Color main=C("7d9bb5"),hi=C("d7efef");
            switch(Rules.Dex[id].Type){
                case Element.Frost: main=C("82b9d1");hi=C("e3f5f4");break;
                case Element.Shadow: main=C("6a527f");hi=C("c19ac7");break;
                case Element.Light: main=C("d2b563");hi=C("fff1bc");break;
                case Element.Nature: main=C("739760");hi=C("c8de83");break;
                case Element.Flame: main=C("c75b4b");hi=C("ffcc83");break;
                case Element.Spark: main=C("d2a44c");hi=C("fff2a1");break;
                case Element.Tide: main=C("478cae");hi=C("b2e0e0");break;
                case Element.Stone: main=C("858b91");hi=C("d5d4cb");break;
            }
            Color ink=C("202c3c"),dark=Color.Lerp(main,ink,.5f);
            Ellipse(t,28,51,23,3,C("394953"));
            if(shape==0||shape==3){
                Line(t,36,35,48,17,9,ink);Line(t,36,35,48,17,6,dark);
                for(int i=0;i<4;i++){int x=13+i*9;Line(t,x,36,x-2,47,7,ink);Line(t,x,36,x-2,45,4,dark);}
                Ellipse(t,29,34,19,12,ink);Ellipse(t,29,33,18,11,main);Ellipse(t,25,29,11,5,hi);
                Line(t,12,19,7,7,8,ink);Line(t,12,19,7,8,5,main);Line(t,25,18,28,5,8,ink);Line(t,25,18,28,7,5,hi);
                Ellipse(t,18,24,12,11,ink);Ellipse(t,18,23,11,10,main);Ellipse(t,14,19,7,4,hi);Box(t,12,23,3,4,ink);Set(t,12,23,Color.white);Box(t,22,22,3,4,ink);
            }else if(shape==1||shape==4){
                for(int i=0;i<5;i++){int x=8+i*10;Line(t,28,26,x,7+i%2*4,8,ink);Line(t,28,26,x,7+i%2*4,5,main);Line(t,28,26,x,9+i%2*4,2,hi);}
                Ellipse(t,28,31,14,18,ink);Ellipse(t,28,30,13,17,dark);Ellipse(t,28,26,10,13,main);
                Ellipse(t,28,17,10,9,ink);Ellipse(t,28,16,9,8,main);Box(t,22,14,4,4,hi);Box(t,30,14,4,4,hi);Line(t,28,40,28,50,5,hi);
            }else{
                for(int i=0;i<6;i++){int x=7+i*8;Line(t,x,30,x+(i%2==0?3:-3),47,7,ink);Line(t,x,30,x+(i%2==0?3:-3),45,4,main);}
                Ellipse(t,28,25,22,16,ink);Ellipse(t,28,24,21,15,dark);Ellipse(t,27,19,18,10,main);Ellipse(t,23,15,12,5,hi);
                Ellipse(t,19,25,3,4,ink);Ellipse(t,35,25,3,4,ink);Set(t,18,24,Color.white);Set(t,34,24,Color.white);
            }
            for(int i=0;i<3+kind%3;i++){int x=13+i*7,y=31+(i%2)*4;Box(t,x,y,3,2,hi);}
            if(evolved){for(int i=0;i<6;i++){int x=8+i*8;Line(t,x,15,x+2,3+i%2*4,5,ink);Line(t,x,15,x+2,3+i%2*4,2,hi);}Ellipse(t,28,37,5,5,ink);Ellipse(t,28,37,3,3,hi);}
            t.Apply();return t;
        }
    }
}
