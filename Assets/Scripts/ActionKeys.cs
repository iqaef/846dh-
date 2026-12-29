using UnityEngine;
namespace Entermon {
 internal static partial class Visuals {
    internal static Texture2D ActionFrame(int theme,int state){
        var t=Tex(88,56);
        bool gold=theme==13,pressed=state==2;
        Color face=theme<8?Color.Lerp(C("102334"),ElementColor((Element)theme),.39f):
            C(theme==8?"594032":theme==9?"493068":theme==10?"205549":theme==11?"25416b":gold?"edaa45":theme==14?"253442":"134654");
        Color top=Color.Lerp(face,gold?C("ffedab"):C("8dd7d3"),gold?.95f:.19f);
        Color baseInk=C("071323"),rim=C(theme==14?"506270":gold?"fff1b7":"e7bb72");
        Color bronze=C(theme==14?"364450":gold?"a35020":"836342");
        for(int y=0;y<56;y++)for(int x=0;x<88;x++){
            int u=Mathf.Min(x,87-x),v=y-(pressed?3:0);
            int b=Mathf.Min(v,51-v);
            int d=Mathf.Min(Mathf.Min(u,b),u+b-10);
            Color c=Color.clear;
            if(d>=0){
                c=Color.Lerp(top,face,v/48f);
                if(d==0)c=baseInk;
                else if(d==1||d==2)c=Color.Lerp(rim,bronze,v/53f);
                else if(d==3)c=gold?C("b86b2e"):baseInk;
                else if(d==4)c=Color.Lerp(c,rim,.52f);
                else if(v==5)c=Color.Lerp(c,Color.white,.32f);
                else if(v==46)c=Color.Lerp(c,baseInk,.25f);
                if(u<13&&b<13&&Mathf.Abs(u-9)+Mathf.Abs(b-9)<=3){
                    int dist=Mathf.Abs(u-9)+Mathf.Abs(b-9);
                    c=dist==3?bronze:dist==2?rim:gold?C("137d7d"):C("ffe2a1");
                }
                if(pressed)c=Color.Lerp(c,baseInk,.19f);
                if(state==1)c=Color.Lerp(c,Color.white,.09f);
            }else if(v>40&&v<=55&&u>0&&u+55-v>=10)c=v==55?baseInk:bronze;
            P(t,x,y,c);
        }
        return Done(t);
    }
 }
 public sealed partial class Game {
    Texture2D controlAtlas;
    GUIStyle keyMeasure;
    readonly GUIStyle[] frames=new GUIStyle[15];
    GUIStyle FrameStyle(int theme){
        if(frames[theme]!=null)return frames[theme];
        var s=new GUIStyle(GUIStyle.none){border=new RectOffset(14,14,14,17)};
        s.normal.background=Visuals.ActionFrame(theme,0);
        s.hover.background=Visuals.ActionFrame(theme,1);
        s.active.background=Visuals.ActionFrame(theme,2);
        s.focused.background=s.hover.background;
        return frames[theme]=s;
    }
    void KeyGlyph(Rect r,int id){
        if(!controlAtlas)controlAtlas=Resources.Load<Texture2D>("Expedition/Controls");
        if(!controlAtlas)return;
        float y=id<4?0:id<8?.258f:id<12?.5f:.75f;
        float h=id<4?.258f:id<8?.239f:.25f;
        GUI.DrawTextureWithTexCoords(r,controlAtlas,new Rect(id%4*.25f+.003f,1-y-h+.002f,.244f,h-.004f));
    }
    static int Symbol(string s){
        switch(s){
            case "Продолжить":case "Начать путешествие":return 0;
            case "Настройки":return 1;
            case "Журнал":case "В журнал":return 2;
            case "Отряд":return 3;
            case "Смена":return 8;
            case "Убежать":return 9;
            case "Действие":return 11;
            case "Назад":case "В главное меню":case "На карту":return 12;
            case "Звук включён":case "Звук: вкл.":return 13;
            case "Звук выключен":case "Звук: выкл.":return 14;
        }
        if(s.StartsWith("Наблюдать")||s.StartsWith("Альфа\n"))return 10;
        return -1;
    }
    bool ActionKey(Rect r,string s,int theme,int icon,int size){
        bool enabled=GUI.enabled,gold=theme==13;
        bool click=GUI.Button(r,GUIContent.none,FrameStyle(enabled?theme:14));
        float gap=Mathf.Min(10,r.width*.08f);
        Rect text=new Rect(r.x+gap,r.y+3,r.width-2*gap,r.height-9);
        if(icon>=0&&r.width>=100&&r.height>=39){
            float w=Mathf.Min(r.height-13,r.width*.23f,theme==9?64:46);
            float start=r.x+(r.width>=300?21:9);
            KeyGlyph(new Rect(start,r.center.y-w*.5f-1,w,w),icon);
            text.xMin=start+w+3;
            if(r.width>=300)text.xMax-=15;
        }
        if(s.Length<=16&&s.IndexOf('\n')<0){
            if(keyMeasure==null)keyMeasure=new GUIStyle(label){fontStyle=FontStyle.Bold,wordWrap=false,padding=new RectOffset(0,0,0,0)};
            keyMeasure.fontSize=size;
            float width=keyMeasure.CalcSize(new GUIContent(s)).x;
            if(width>text.width)size=Mathf.Max(12,Mathf.FloorToInt(size*text.width/width));
        }
        ScriptLine(text,s,size,!enabled?"b5c5ce":gold?"392416":"fff4d8",true,true);
        return click;
    }
    bool Btn(float x,float y,float w,float h,string s)=>ActionKey(new Rect(x,y,w,h),s,12,Symbol(s),w<130?15:18);
    bool BattleBtn(float x,float y,float w,float h,string s,int style){
        int icon=style==11?5:style==9?7:style==10?6:style==8?4:Symbol(s);
        return ActionKey(new Rect(x,y,w,h),s,s=="Действие"?13:style,icon,h>60&&style==9?19:15);
    }
    bool MenuKey(Rect r,string caption,bool gold=false){
        int icon=Symbol(caption);
        return ActionKey(r,caption,gold?13:12,gold&&icon<0?15:icon,r.width>300?gold?22:19:17);
    }
 }
}
