using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    bool replyOnSwitch;
    int AvailablePartners(out int first){
        first=-1;int count=0;
        for(int i=0;i<data.team.Count;i++){
            if(i==active||data.team[i].HP<=0)continue;
            if(count==0)first=i;
            count++;
        }
        return count;
    }
    void CheckAlly(bool reply=false){
        if(Ally.HP>0)return;
        int count=AvailablePartners(out int next);
        if(count==0){Finish(false);return;}
        replyOnSwitch=reply;
        chooseSwitch=true;
        if(count==1)SendPartner(next);
    }
    void SendPartner(int index){
        if(!chooseSwitch||index<0||index>=data.team.Count||index==active||data.team[index].HP<=0)return;
        bool respond=replyOnSwitch;
        if(Ally.HP>0)message="";
        active=index;chooseSwitch=replyOnSwitch=false;
        PrepareActiveVisual();allyTurns=0;allyCondition=Condition.None;
        message+=" На поле "+Ally.DisplayName+". ";
        if(respond)EnemyTurn();
    }
    void MatchLabel(int x,int y,float factor,bool incoming){
        string tone=factor==1?"d4e4e6":(factor>1)!=incoming?"87edb8":"ffab87";
        ScriptLine(new Rect(x,y,124,44),"×"+factor.ToString("0.##"),19,tone,true,true);
    }
    void PartnerScreen(){
        SkyStage(new Rect(0,0,960,540));
        Fill(new Rect(0,0,960,540),new Color(.025f,.075f,.12f,.72f));
        bool forced=Ally.HP<=0;
        Ribbon(new Rect(22,12,916,70));
        ScriptLine(new Rect(40,15,530,34),forced?"Кто продолжит бой?":"Смена спутника",23,"ffdf99",true);
        ScriptLine(new Rect(40,48,625,27),replyOnSwitch?"После смены ход перейдёт противнику.":"Выберите замену и сразу сделайте ход.",16,"d0ecea");
        ScriptLine(new Rect(670,18,249,56),enemy.DisplayName+"  ·  "+Rules.ElementName(enemy.Data.Type),18,"ffe5bd",true,true);
        ScriptLine(new Rect(45,85,370,28),"Отряд",16,"f7dfb3",true);
        ScriptLine(new Rect(416,85,124,28),"Атака",16,"f7dfb3",true,true);
        ScriptLine(new Rect(548,85,124,28),"Входящий",16,"f7dfb3",true,true);
        for(int i=0;i<data.team.Count;i++){
            var c=data.team[i];int y=115+57*i;
            Ribbon(new Rect(22,y,916,51));
            Portrait(c,new Rect(34,y+4,43,43));
            ScriptLine(new Rect(90,y+1,314,24),c.DisplayName+"  ·  "+Rules.ElementName(c.Data.Type)+"  ·  Ур. "+c.Level,16,"fff0d1",true);
            Bar(91,y+31,114,c.HP/(float)c.MaxHP,Art.C("69d9a7"));
            ScriptLine(new Rect(215,y+24,197,24),c.HP+"/"+c.MaxHP+" HP   •   ЭН "+c.Energy,14,"c6e8ed");
            MatchLabel(416,y+3,Rules.Multiplier(c.Data.Type,enemy.Data.Type),false);
            MatchLabel(548,y+3,Rules.Multiplier(enemy.Data.Type,c.Data.Type),true);
            if(c.HP<=0||i==active)ScriptLine(new Rect(710,y+3,216,44),c.HP<=0?"Без сил":"На поле",17,"e9c69d",true,true);
            else if(Btn(710,y+2,216,47,"Выбрать")){SendPartner(i);return;}
        }
        Ribbon(new Rect(22,466,forced?916:663,60));
        ScriptLine(new Rect(39,469,630,54),"Множители стихий действуют на навыки. Зелёный цвет означает преимущество для вашего спутника.",16,"d9ede6");
        if(!forced&&Btn(710,467,216,58,"Назад"))chooseSwitch=replyOnSwitch=false;
    }
 }
}
