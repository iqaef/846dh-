using UnityEngine;
namespace Entermon {
 // Stance is local to one encounter. Only its bonus is banked after a win.
 public sealed class PassStance {
    public static readonly string[] Names={"Панцирь","Мираж","Вампир","Натиск"};
    public static readonly string[] Hint={"Броня −25% против других атак","Обычный удар вдвое слабее","Щит блокирует кражу здоровья","Урон за атаку +10%, до +40%"};
    public static readonly string[] Weak={"Обычный удар","Стихия","Особый приём","Чередуйте атаки"};
    public int kind,marks,attacks,breaks;
    public bool transformed,interrupted,boosted;
    int previous=-1;
    public static int Style(int attempt,int stage,bool hard)=>(attempt+stage/2+(hard?2:0))%4;
    public bool Matches(int slot)=>kind==3?previous<0||previous!=slot:slot==kind;
    public int Hit(int slot,int raw){
        bool match=Matches(slot);
        previous=slot;
        if(match)marks++;
        if(marks==2){
            marks=0;attacks=0;interrupted=true;breaks++;
            return raw+System.Math.Max(1,raw/3);
        }
        if(match)return raw;
        if(kind==0)return System.Math.Max(1,raw*3/4);
        if(kind==1&&slot==0)return System.Math.Max(1,raw/2);
        return raw;
    }
    public int Reply(int raw){
        attacks=System.Math.Min(4,attacks+1);
        return kind==3?raw+raw*attacks/10:raw;
    }
    public bool Transform(int hp,int max){
        if(transformed||hp<=0||hp*2>max)return false;
        transformed=true;kind=(kind+1)%4;attacks=0;previous=-1;
        return true;
    }
    public bool Skip(){
        bool result=interrupted;interrupted=false;return result;
    }
 }
 public sealed partial class Game {
    PassStance stance;
    float brokenUntil,shiftUntil;
    bool tacticsOpen;
    void StanceGuide(){
        Fill(new Rect(0,0,960,540),new Color(.01f,.04f,.07f,.82f));
        Ribbon(new Rect(65,40,830,462));
        ScriptLine(new Rect(94,59,774,43),"Как прервать атаку",26,"ffe6ab",true,true);
        ScriptLine(new Rect(96,106,768,68),"Дважды ударьте по слабости. Золотая полоска над кнопкой отмечает подходящий приём. Второе попадание нанесёт на треть больше урона и отменит ответ.",18,"edf6e9");
        for(int i=0;i<4;i++){
            int y=184+i*48;
            if(stance.kind==i)Fill(new Rect(87,y,783,44),Art.C("265751"));
            ScriptLine(new Rect(99,y,137,44),PassStance.Names[i],18,"ffda8b",true);
            ScriptLine(new Rect(242,y,352,44),PassStance.Hint[i],16,"f0ece0");
            ScriptLine(new Rect(606,y,248,44),PassStance.Weak[i],17,"8de9ce",true);
        }
        ScriptLine(new Rect(95,383,765,41),"Рывок даёт до 3 энергии один раз за бой. Ход остаётся у вас.",17,"ffebc5",false,true);
        if(Btn(293,433,374,54,"Вернуться в бой"))tacticsOpen=false;
    }
    void StanceHit(int slot,ref int damage){
        damage=stance.Hit(slot,damage);
        if(stance.interrupted){
            message+="Пробой! ";enemyWard=false;
            brokenUntil=Time.unscaledTime+1.23f;
        }
    }
    void StanceShift(){
        if(!Pass.Final||!stance.Transform(enemy.HP,enemy.MaxHP))return;
        shiftUntil=Time.unscaledTime+1.65f;
        enemy.Energy=Mathf.Min(10,enemy.Energy+3);
        message+=" Врата вспыхнули! Новая стойка — "+PassStance.Names[stance.kind]+".";
    }
    void StancePanel(bool ready){
        Ribbon(new Rect(655,428,282,98));
        ScriptLine(new Rect(663,430,266,25),PassStance.Names[stance.kind]+"   •   "+PassStance.Weak[stance.kind],15,"ffda8b",true,true);
        ScriptLine(new Rect(661,455,270,21),stance.interrupted?"Ответ прерван":PassStance.Hint[stance.kind],14,"d9eddf",false,true);
        for(int i=0;i<2;i++)Fill(new Rect(665+132*i,478,127,4),Art.C(stance.interrupted||i<stance.marks?"ffe29c":"507177"));
        GUI.enabled=ready&&!stance.boosted&&Ally.Energy<10;
        if(BattleBtn(663,486,266,36,stance.boosted?"Рывок использован":"Рывок  +"+Mathf.Min(3,10-Ally.Energy)+" ЭН  •  1 раз",10)){
            stance.boosted=true;Ally.Energy=Mathf.Min(10,Ally.Energy+3);
            message="Рывок! Выберите атаку. Ход остался у вас.";audioSystem.Play(2);
        }
        GUI.enabled=true;
    }
    void StanceEffect(){
        float t=Time.unscaledTime;
        bool broken=t<brokenUntil;
        if(!broken&&t>=shiftUntil)return;
        float life=Mathf.Clamp01((broken?brokenUntil:shiftUntil)-t);
        Color old=GUI.color;
        GUI.color=new Color(1,1,1,life);
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6+t*(broken?1:3),r=broken?45+75*(1-life):110*life;
            GUI.DrawTexture(new Rect(735+Mathf.Cos(a)*r,253+Mathf.Sin(a)*r*.77f,19,19),particles[(int)(broken?Element.Light:enemy.Data.Type),i%2]);
        }
        GUI.color=old;
    }
 }
}
