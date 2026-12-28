using UnityEngine;
using Motion=Entermon.CreatureAnimation.Motion;
namespace Entermon {
 public sealed partial class Game {
    Texture2D fieldbook;
    GUIStyle ink;
    static readonly string[] attributes={"Здоровье","Атака","Защита","Скорость"};
    void ScriptLine(Rect box,string value,int size,string color,bool bold=false,bool center=false){
        if(ink==null)ink=new GUIStyle(label){clipping=TextClipping.Clip,padding=new RectOffset(0,0,0,0)};
        ink.normal.textColor=Art.C(color);
        ink.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        ink.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        ink.wordWrap=true;
        ink.fontSize=size;
        var content=new GUIContent(value);
        while(ink.fontSize>12&&ink.CalcHeight(content,box.width)>box.height)ink.fontSize--;
        GUI.Label(box,content,ink);
    }
    int Adjacent(int direction){
        int count=Rules.Dex.Length;
        for(int i=1;i<count;i++){
            int next=(selectedEntry+count+i*direction)%count;
            if(Seen(next))return next;
        }
        return selectedEntry;
    }
    void TurnLeaf(int next){
        selectedEntry=next;catalogPage=next/6;
        rarePreview=Sparkle(next);previewStart=Time.unscaledTime;
    }
    void Fieldbook(){
        if(!fieldbook)fieldbook=Resources.Load<Texture2D>("Expedition/Fieldbook");
        if(fieldbook)GUI.DrawTexture(new Rect(0,24,960,480),fieldbook,ScaleMode.StretchToFill);
        else Fill(new Rect(475,42,433,417),Art.C("faedce"));
        int id=selectedEntry;
        var species=Rules.Dex[id];
        var m=(Motion)preview;
        int f=CreatureAnimation.PreviewFrame(m,Time.unscaledTime-previewStart,id);
        var stage=new Rect(91,65,308,308);
        GUI.DrawTexture(new Rect(146,336,198,30),shortShadow);
        GUI.DrawTexture(stage,creatureAnimation.Frame(id,m,f,rarePreview),ScaleMode.ScaleToFit);
        Emote(m,stage,id);
        Panel(new Rect(73,379,354,66));
        if(Btn(80,385,54,53,"◀")){preview=(preview+CreatureAnimation.Count-1)%CreatureAnimation.Count;previewStart=Time.unscaledTime;}
        GUI.Label(new Rect(135,383,230,54),CreatureAnimation.Names[preview],title);
        if(Btn(366,385,54,53,"▶")){preview=(preview+1)%CreatureAnimation.Count;previewStart=Time.unscaledTime;}
        const string dark="273b39",brown="814325",green="236452";
        ScriptLine(new Rect(503,57,346,26),"ПОЛЕВОЙ ДНЕВНИК    /    № "+(id+1).ToString("000"),15,brown,true);
        ScriptLine(new Rect(503,85,375,43),species.Name,32,dark,true);
        ScriptLine(new Rect(503,129,377,25),Rules.ElementName(species.Type)+"   •   "+Lineage(id),17,green,true);
        Fill(new Rect(503,161,374,2),Art.C("bf995e"));
        ScriptLine(new Rect(503,168,374,47),species.Description,18,dark);
        ScriptLine(new Rect(503,218,374,60),FieldNotes.Entries[id],17,brown);
        for(int i=0;i<4;i++){
            int x=503+i*95;
            int stat=i==0?species.HP:i==1?species.Attack:i==2?species.Defense:species.Speed;
            ScriptLine(new Rect(x,283,88,21),attributes[i],15,green,true,true);
            ScriptLine(new Rect(x,304,88,27),stat.ToString(),22,dark,true,true);
            Fill(new Rect(x+3,334,82,4),Art.C("d6bd91"));
            Fill(new Rect(x+3,334,82*Mathf.Clamp01(stat/(i==0?55f:20f)),4),Art.C(green));
        }
        ScriptLine(new Rect(503,348,375,26),species.Move+"   •   "+Tactics.Hint(species.Type),17,dark,true);
        ScriptLine(new Rect(503,375,375,25),"Сильный приём — "+Tactics.Name(species,3)+"  (7)",16,dark);
        if(id>=60&&id<90)ScriptLine(new Rect(503,404,365,27),"Место встречи — "+Habitat(id),16,green);
        else ScriptLine(new Rect(503,404,365,27),Owned(id)?"Есть в коллекции":"Записан при встрече",16,green);
        if(Studied(id))ScriptLine(new Rect(503,433,363,20),"✓  Зарисовка с натуры",14,brown,true);
        int back=Adjacent(-1),next=Adjacent(1);
        if(Btn(32,479,198,52,"К бестиарию")){mode=Mode.Catalog;return;}
        if(Sparkle(id)&&Btn(239,479,210,52,rarePreview?"★ Редкая":"Обычная"))rarePreview=!rarePreview;
        if(next!=id){
            if(Btn(485,479,198,52,"◀  Предыдущий"))TurnLeaf(back);
            if(Btn(692,479,233,52,"Следующий  ▶"))TurnLeaf(next);
        }
    }
 }
}
