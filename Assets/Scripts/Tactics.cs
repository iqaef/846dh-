using UnityEngine;
namespace Entermon {
 public static class Tactics {
    static readonly string[] arts={"Живица","Искры","Чистый ключ","Бастион","Утечка","Иней","Затмение","Рассвет"};
    static readonly string[] finishers={"Дикий сад","Сверхновая","Цунами","Обвал","Грозовой пик","Ледоход","Бездна","Звездопад"};
    static readonly string[] hints={"Кража HP","Поджог","Очищение","Щит","Сбой энергии","Озноб","Ослепление","Лечение"};
    public static string Hint(Element e)=>hints[(int)e];
    public static string Name(Creature a,int slot)=>Name(a.Data,slot);
    public static string Name(Species a,int slot)=>slot==0?"Удар":slot==1?a.Move:slot==2?arts[(int)a.Type]:finishers[(int)a.Type];
    public static int Spend(int slot,int energy)=>slot==3&&energy==10?10:Cost(slot);
    public static int Cost(int slot)=>slot==0?-2:slot==1?3:slot==2?2:7;
    public static int Choose(Creature a,Creature b,float roll){
        if(a.Energy>=7&&roll<.28f&&Rules.Multiplier(a.Data.Type,b.Data.Type)>=1)return 3;
        if(a.Energy>=2&&(roll>.76f||a.HP*3<a.MaxHP&&a.Data.Type==Element.Light))return 2;
        return a.Energy>=3&&roll<.67f?1:0;
    }
    public static int Hit(Creature a,Creature b,int slot,bool block,int weather,Condition state,int roll,bool crit){
        float power=slot==2?.59f:slot==3?1.67f:1f;
        float sky=slot==0?1:Effects.WeatherScale(a.Data.Type,weather);
        int hit=Rules.Damage(a,b,slot!=0,block,roll);
        return Mathf.Max(1,Mathf.RoundToInt(hit*power*sky*Effects.DamageScale(state)*(crit?1.5f:1)));
    }
 }
 public sealed partial class Game {
    bool enemyWard,ultimate;
    int effectSlot,hitValue;
    bool critical;
    float hitTime=-10;
    int hitSide;
    Color hitColor;
    void ResolveMove(bool player,int slot,Condition state){
        var a=player?Ally:enemy;var b=player?enemy:Ally;
        bool block=player?enemyWard:guard;
        if(player)enemyWard=false;else guard=false;
        var element=a.Data.Type;
        ultimate=slot==3&&a.Energy==10;a.Energy=Mathf.Clamp(a.Energy-Tactics.Spend(slot,a.Energy),0,10);
        float chance=Mathf.Clamp(.08f+(a.Data.Speed-b.Data.Speed)*.006f,.04f,.22f);
        critical=Random.value<(player?Pack.Crit(chance):chance);
        int dmg=Tactics.Hit(a,b,slot,block,weather,state,Random.Range(-2,3),critical);
        if(ultimate){dmg+=dmg/3;message+=" Ульта! ";}if(!player)dmg=J.Armor(Pack.Protect(dmg));
        if(player){
            if(firstStrike&&Charm(1)){dmg+=Mathf.Max(1,dmg*2/5);message+="Клык! ";}
            firstStrike=false;
            if(counter){riposte=true;dmg+=Mathf.Max(1,dmg/2);counter=false;message+="Контратака! ";}
            if(slot==0&&Charm(2))a.HP=Mathf.Min(a.MaxHP,a.HP+Mathf.Max(1,a.MaxHP*8/100));
        }else if(block&&slot==3&&arenaStage<0)counter=true;
        if(passFight){
            if(player)StanceHit(slot,ref dmg);
            else dmg=stance.Reply(dmg);
        }
        hitValue=Mathf.Min(b.HP,dmg);b.HP-=hitValue;
        if(passFight&&!player&&stance.kind==2&&!block&&hitValue>0){
            int drain=Mathf.Min(a.MaxHP-a.HP,Mathf.Max(1,hitValue/3));
            a.HP+=drain;if(drain>0)message+=" Вампир +"+drain+" HP. ";
        }
        message+=(player?"":"  Ответ • ")+Tactics.Name(a,slot)+(critical?" КРИТ":"")+" −"+hitValue+(block?" (щит)":"");
        if(slot==2){
            int heal=0;
            switch(element){
                case Element.Nature:heal=Mathf.Max(1,hitValue/2);break;
                case Element.Light:heal=Mathf.Max(1,a.MaxHP/6);break;
                case Element.Tide:
                    if(player){allyTurns=0;allyCondition=Condition.None;}else{enemyTurns=0;enemyCondition=Condition.None;}
                    message+=" • очищение";break;
                case Element.Stone:
                    if(player){guard=true;braceStart=Time.unscaledTime;braceUntil=braceStart+.85f;}else enemyWard=true;
                    message+=" • щит";break;
                case Element.Spark:b.Energy=Mathf.Max(0,b.Energy-3);message+=" • разряд";break;
                default:if(b.HP>0)ApplyEffect(player,element,true);break;
            }
            if(heal>0){heal=Mathf.Min(a.MaxHP-a.HP,heal);a.HP+=heal;message+=" +"+heal+" HP";}
        }else if(slot!=0&&b.HP>0)ApplyEffect(player,element);
        if(passFight&&player)StanceShift();
        audioSystem.Play(slot==0?1:2);
        effectSlot=slot;lastSkill=slot!=0;effectElement=element;
        animAt=Time.unscaledTime;animSide=player?1:-1;hitTime=animAt+.2f;hitSide=animSide;
        hitColor=critical?Art.C("ffce59"):lastSkill?Visuals.ElementColor(element):Color.white;
    }
    void EnemyTurn(){
        if(mode!=Mode.Battle)return;
        inputReady=Time.unscaledTime+.42f;
        var before=enemyCondition;
        bool stunned=Tick(enemy,ref enemyCondition,ref enemyTurns);
        if(enemy.HP==0){Finish(true);return;}
        if(passFight&&stance.Skip()){
            stunned=true;
            message+=" Враг пропускает ход.";
        }
        if(!stunned){
            int slot=arenaStage<0?IntentSlot():League.Choose(arenaStage,enemy,Ally,arenaTurn++,Random.value);
            ResolveMove(false,slot,before);
        }
        guard=false;PlanEnemy();
        // Hold the defeated creature on screen until the impact has finished.
        if(Ally.HP==0){
            pendingKnockout=true;
            replyAt=animAt+.69f;
            inputReady=replyAt;
            braceUntil=0;
        }
    }
    void Attack(int slot){
        if(pendingReply||pendingWin||Ally.Energy<Tactics.Cost(slot))return;
        message="";var before=allyCondition;
        if(!PlayerStatus())return;
        ResolveMove(true,slot,before);
        replyAt=animAt+.68f;
        if(enemy.HP==0){pendingWin=true;replyAt+=.25f;}else pendingReply=true;
    }
    GUIStyle impactStyle,smallStyle;
    void ConditionBadge(float x,Condition condition,int turns){
        if(condition==Condition.None)return;
        Fill(new Rect(x,137,330,26),Art.C("213544"));
        HudText(x+12,139,305,Effects.Name(condition)+" · "+turns);
    }
    void BattleReadout(){
        if(impactStyle==null){
            impactStyle=new GUIStyle(title){fontSize=24};
            smallStyle=new GUIStyle(label){fontSize=15,alignment=TextAnchor.MiddleCenter};
        }
        Panel(new Rect(368,133,224,49));
        float match=Rules.Multiplier(Ally.Data.Type,enemy.Data.Type);
        GUI.Label(new Rect(369,136,222,21),SkyName+"   •   "+Rules.ElementName(Ally.Data.Type)+" ×"+match.ToString("0.##"),smallStyle);
        GUI.Label(new Rect(370,156,220,22),enemyWard?"Щит противника":"Энергия врага  "+enemy.Energy+"/10",smallStyle);
        for(int i=0;i<10;i++)Fill(new Rect(45+29*i,130,26,3),i<Ally.Energy?Art.C("70e1ff"):Art.C("263b48"));
        float t=(Time.unscaledTime-hitTime)/.47f;
        if(t<0||t>=1)return;
        float x=hitSide==1?747:218,y=223-49*t;
        Color tint=hitColor;tint.a=1-t;
        if(detail>0){
            int count=effectSlot==3?24:12;
            for(int i=0;i<count;i++){
                float angle=i*2*Mathf.PI/count;
                float r=22+(effectSlot==3?115:70)*t;
                DrawGlow(new Rect(x+Mathf.Cos(angle)*r-8,231+Mathf.Sin(angle)*r*.7f-8,16,16),tint);
            }
        }
        string hit=(critical?"КРИТ  ":"")+"−"+hitValue;
        impactStyle.normal.textColor=Color.black;GUI.Label(new Rect(381,y+2,200,40),hit,impactStyle);
        impactStyle.normal.textColor=critical?Art.C("ffdc77"):Color.white;GUI.Label(new Rect(380,y,200,40),hit,impactStyle);
    }
    void CommandBar(){
        bool ready=!(pendingReply||pendingWin||pendingKnockout)&&Time.unscaledTime>=inputReady;
        for(int i=0;i<4;i++){
            int cost=Tactics.Cost(i);
            GUI.enabled=ready&&Ally.Energy>=cost;
            string suffix=i==0?"+2":i==2?Tactics.Hint(Ally.Data.Type)+" · 2":i==3?(Ally.Energy==10?"Ульта · 10":"Сильный · 7"):"Стихия · 3";
            string move=Tactics.Name(Ally,i);
            string caption=i==1&&move.Length>14?move+" · 3":move+"\n"+suffix;
            if(passFight&&stance.Matches(i)){
                Fill(new Rect(23+158*i,424,150,4),Art.C("ffcf68"));
                if(stance.marks==1&&GUI.enabled){
                    string charge=i==0?"+2":"−"+Tactics.Spend(i,Ally.Energy);
                    caption=move.Length>14?"Пробой • "+charge:move+"\nПробой • "+charge;
                }
            }
            if(BattleBtn(21+158*i,428,154,49,caption,i==0?8:(int)Ally.Data.Type)){Attack(i);return;}
        }
        GUI.enabled=ready;
        if(BattleBtn(21,481,154,45,Charm(3)?"Щит  +5":"Щит  +3",11)){
            message="";if(!PlayerStatus())return;
            guard=true;braceStart=Time.unscaledTime;braceUntil=braceStart+.55f;Ally.Energy=Mathf.Min(10,Ally.Energy+(Charm(3)?5:3));message="Защита.";EnemyTurn();return;
        }
        GUI.enabled=ready&&data.tonics>0&&Ally.HP<Ally.MaxHP;
        if(BattleBtn(179,481,154,45,"Лечение · "+data.tonics,10)){
            message="";if(!PlayerStatus())return;
            usedMedicine=true;data.tonics--;drinkUntil=Time.unscaledTime+.65f;int hp=Mathf.Min(25,Ally.MaxHP-Ally.HP);
            Ally.HP+=hp;message="Лечение +"+hp+" HP.";EnemyTurn();return;
        }
        GUI.enabled=ready&&data.team.Count>1;
        if(Btn(337,481,154,45,"Смена")){chooseSwitch=true;return;}
        if(passFight){
            GUI.enabled=ready;
            if(Btn(495,481,154,45,"Стойки"))tacticsOpen=true;
            StancePanel(ready);return;
        }
        GUI.enabled=ready&&!bossBattle;
        if(Btn(495,481,154,45,"Убежать")){mode=Mode.Explore;audioSystem.SetBattle(false);message="Вы покинули бой.";Persist();return;}
        GUI.enabled=ready&&!bossBattle&&data.capsules>0;
        if(BattleBtn(655,428,282,98,arenaStage>=0?"Бой лиги · поимка закрыта":bossBattle?"Страж не приручается":"Поймать  "+Mathf.RoundToInt(Pack.Catch(Rules.CaptureChance(enemy))*100)+"%\nКапсулы  "+data.capsules,9))Capture();
        GUI.enabled=true;
    }
 }
}
