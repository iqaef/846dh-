using UnityEngine;
using Motion=Entermon.CreatureAnimation.Motion;
namespace Entermon {
 [System.Serializable] public sealed class Study {
    public int id,zone,x,y,step,frame,pose,sky;
    public bool rare;
    public bool Valid()=>id>=0&&id<Rules.Dex.Length&&zone>=0&&zone<=10&&frame>=0&&frame<CreatureAnimation.Frames&&
        (pose==(int)Motion.Idle||pose==(int)Motion.Joy||pose==(int)Motion.Breathe)&&step>=0;
 }
 public sealed partial class Game {
    int leaf;
    void RecordStudy(Motion pose,int frame){
        var sketch=new Study{id=subject.SpeciesId,rare=subject.Rare,step=data.worldSteps,zone=data.zone,
            x=data.x,y=data.y,frame=frame,pose=(int)pose,sky=Storm?3:weather};
        J.album.Add(sketch);
        if(!Studied(sketch.id)){
            Discovery.Add(ref J.studied,ref J.studiedHigh,sketch.id);
            data.capsules+=2;Pack.dust++;
            observation="Зарисовка готова! Получено две капсулы и одна искра.";
        }else observation="Другая окраска добавлена в альбом.";
        audioSystem.Play(4);Persist();
    }
    void Album(){
        if(!fieldbook)fieldbook=Resources.Load<Texture2D>("Expedition/Fieldbook");
        if(fieldbook)GUI.DrawTexture(new Rect(0,24,960,480),fieldbook,ScaleMode.StretchToFill);
        else Fill(new Rect(52,51,852,405),Art.C("faedce"));
        const string ink="273b39",rust="814325",teal="236452";
        int n=J.album.Count;
        if(n==0){
            GUI.DrawTexture(new Rect(122,95,246,246),Companion());
            ScriptLine(new Rect(505,98,364,79),"Первая зарисовка",29,ink,true);
            ScriptLine(new Rect(505,193,359,176),"Подойдите к гуляющему существу и нажмите «Действие». Для поиска редкого окраса откройте карту и выберите след. Сделайте зарисовку, когда бегунок попадёт на золотую полоску.",19,rust);
        }else{
            leaf=Mathf.Clamp(leaf,0,n-1);var s=J.album[leaf];int id=s.id;
            GUI.DrawTexture(new Rect(99,73,292,292),creatureAnimation.Frame(id,(Motion)s.pose,s.frame,s.rare));
            Ribbon(new Rect(82,379,328,52));
            ScriptLine(new Rect(89,381,314,48),s.rare?"Редкая окраска":"Обычная окраска",18,"ffe5ad",true,true);
            ScriptLine(new Rect(505,64,362,31),"А Л Ь Б О М   /   "+(leaf+1)+" из "+n,15,rust,true);
            ScriptLine(new Rect(505,100,367,50),Rules.Dex[id].Name,29,ink,true);
            ScriptLine(new Rect(505,154,366,40),World.Region(s.zone,s.x)+"   •   "+s.x+", "+s.y,18,teal,true);
            string sky=s.sky==3?"Звёздная буря":s.sky==2?"Снег":s.sky==1?"Дождь":!World.Outside(s.zone)?"Под крышей":s.step%240>=120?"Луна":"Ясно";
            string clock=((s.step%240/10+6)%24).ToString("00")+":"+((s.step%10)*6).ToString("00");
            ScriptLine(new Rect(505,200,366,40),"День "+(s.step/240+1)+"   •   "+clock+"   •   "+sky,17,ink);
            Fill(new Rect(505,249,355,2),Art.C("b99760"));
            ScriptLine(new Rect(505,263,358,112),FieldNotes.Entries[id],19,rust);
            ScriptLine(new Rect(505,384,362,45),CreatureAnimation.Names[s.pose]+"   •   "+Rules.ElementName(Rules.Dex[id].Type),17,teal,true);
            if(n>1){
                if(Btn(481,479,205,51,"◀ Раньше"))leaf=(leaf+n-1)%n;
                if(Btn(696,479,225,51,"Позже ▶"))leaf=(leaf+1)%n;
            }
        }
        if(Btn(32,479,219,51,"К журналу"))mode=Mode.Journal;
    }
 }
}
