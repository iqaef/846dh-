using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    Texture2D sunrise,menuShade;
    readonly Texture2D[] menuKeys=new Texture2D[2];
    bool journalSettings;
    float greetUntil;
    int greeting=-1;
    void MenuSound(){
        data.muted=!data.muted;
        audioSystem.SetMuted(data.muted);
        PlayerPrefs.SetInt("entermon.muted",data.muted?1:0);
        if(data.team.Count>0)Persist();else PlayerPrefs.Save();
    }
    void MenuVista(){
        if(!sunrise)sunrise=Resources.Load<Texture2D>("Expedition/Sunrise");
        if(!menuShade){
            menuShade=new Texture2D(128,1,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int i=0;i<128;i++)menuShade.SetPixel(i,0,new Color(.015f,.052f,.105f,.87f*(1-Mathf.SmoothStep(0,1,(i-60)/65f))));
            menuShade.Apply(false,true);
        }
        float t=Time.unscaledTime;
        float slide=detail==0?0:5*Mathf.Sin(t*.15f);
        if(sunrise)GUI.DrawTexture(new Rect(-6+slide,-4,972,548),sunrise,ScaleMode.ScaleAndCrop);
        else SkyStage(new Rect(0,0,960,540),0);
        GUI.DrawTexture(new Rect(0,0,settings?680:535,540),menuShade);
        for(int i=0;i<detail*9;i++){
            float x=365+i*109%586+13*Mathf.Sin(i+t*.45f);
            float y=484-Mathf.Repeat(i*79+t*(5+i%6),355);
            float light=.5f+.5f*Mathf.Sin(t*1.7f+i*8);
            DrawGlow(new Rect(x-7,y-7,16,16),new Color(1,.75f,.2f,.43f*light));
            Fill(new Rect(x,y,2,2),new Color(1,.96f,.6f,light));
        }
    }
    Texture2D KeyArt(bool gold){
        int n=gold?1:0;
        if(menuKeys[n])return menuKeys[n];
        var tex=new Texture2D(320,56,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        Color top=Art.C(gold?"ffecad":"204653"),bottom=Art.C(gold?"e6a14e":"0b2333");
        Color trim=Art.C(gold?"fff3c6":"668b8e");
        for(int y=0;y<56;y++)for(int x=0;x<320;x++){
            int a=Mathf.Min(x,319-x),b=Mathf.Min(y,55-y);
            int edge=Mathf.Min(Mathf.Min(a,b),a+b-8);
            Color c=Color.Lerp(bottom,top,y/55f);
            if(edge<0)c=Color.clear;
            else if(edge==0)c=trim;
            else if(edge==2&&gold)c=Art.C("bb7839");
            tex.SetPixel(x,y,c);
        }
        tex.Apply(false,true);return menuKeys[n]=tex;
    }
    bool MenuKey(Rect r,string caption,bool gold=false){
        GUI.DrawTexture(r,KeyArt(gold));
        ScriptLine(new Rect(r.x+9,r.y+1,r.width-18,r.height-2),caption,gold?21:17,gold?"35251f":"e2f2ef",true,true);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void WelcomePet(int id,float x,float feet,float size,bool rare,bool faceRight){
        float t=Time.unscaledTime;
        bool playing=t<greetUntil&&greeting==id;
        var motion=playing?CreatureAnimation.Motion.Joy:CreatureAnimation.Motion.Idle;
        int f=playing?CreatureAnimation.Sample(1-(greetUntil-t)/.8f):CreatureAnimation.Loop(motion,t,id);
        var r=new Rect(x-size/2,feet-size*.92f,size,size);
        GUI.DrawTexture(new Rect(x-size*.39f,feet-size*.064f,size*.78f,size*.12f),shortShadow);
        DrawFacing(r,creatureAnimation.Frame(id,motion,f,rare),faceRight);
        if(GUI.Button(r,GUIContent.none,GUIStyle.none)){greeting=id;greetUntil=t+.8f;}
    }
    void Home(){
        MenuVista();
        bool saved=data.team.Count>0;
        if(saved)WelcomePet(Ally.SpeciesId,721,427,205,Ally.Rare,false);
        else{
            WelcomePet(0,540,416,128,false,true);
            WelcomePet(2,824,409,132,false,false);
            WelcomePet(1,685,442,152,false,false);
        }
        if(settings){
            ScriptLine(new Rect(48,55,390,60),"Настройки",36,"ffe7ab",true);
            ScriptLine(new Rect(50,130,390,36),"Качество графики",20,"e2f2ef",true);
            for(int i=0;i<4;i++){
                if(MenuKey(new Rect(50+i%2*187,178+i/2*64,178,54),profiles[i],detail==i)){
                    QualityLevel(i);PlayerPrefs.SetInt("entermon.graphics",detail);PlayerPrefs.Save();
                }
            }
            ScriptLine(new Rect(50,300,370,32),detail<2?"До 30 кадров в секунду":"До 60 кадров в секунду",16,"aecec9");
            if(MenuKey(new Rect(50,350,365,54),data.muted?"Звук выключен":"Звук включён"))MenuSound();
            if(MenuKey(new Rect(50,422,365,58),journalSettings?"В журнал":"В главное меню")){
                settings=false;home=!journalSettings;journalSettings=false;
            }
            return;
        }
        ScriptLine(new Rect(36,74,398,80),"ENTERMON",59,"74401f",true,true);
        ScriptLine(new Rect(36,70,398,80),"ENTERMON",59,"ffebac",true,true);
        Fill(new Rect(55,164,45,1),Art.C("cba976"));Fill(new Rect(370,164,45,1),Art.C("cba976"));
        ScriptLine(new Rect(98,144,274,40),"О С К О Л К И   М И Р А",17,"ffda91",true,true);
        if(saved){
            Portrait(Ally,new Rect(58,220,58,58));
            ScriptLine(new Rect(130,213,284,34),region,21,"fff4d3",true);
            ScriptLine(new Rect(130,248,291,32),Ally.DisplayName+"  ·  Ур. "+Ally.Level,17,"c2e6df");
            ScriptLine(new Rect(55,283,360,32),"День "+(1+data.worldSteps/240)+"    •    Побед "+data.wins+"    •    Отряд "+data.team.Count+"/6",16,"e1ccb0");
        }else{
            ScriptLine(new Rect(55,214,357,44),"Долина истоков",24,"fff4d3",true);
            ScriptLine(new Rect(55,257,353,50),"Выбери первого спутника и отправляйся на поиски осколков.",17,"c2e6df");
        }
        if(MenuKey(new Rect(53,336,364,64),saved?"Продолжить":"Начать путешествие",true)){
            home=false;transitionAt=Time.unscaledTime;
        }
        if(MenuKey(new Rect(53,414,364,53),"Настройки"))settings=true;
    }
 }
}
