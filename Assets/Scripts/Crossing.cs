using UnityEngine;
namespace Entermon {
 [System.Serializable] public sealed class Crossing {
    public int stage,stash,attempt,level,clears,record,unlocked,charm,boons;
    public bool open;
    public int progress;
    public int Contract=>(attempt+2)%3;
    public int Target=>Contract==2?1:2;
    public string Task=>Contract==0?"Победите на опасной тропе":Contract==1?"Выиграйте бой без лекарств":"Ответьте контратакой";
    public void Credit(bool hard,bool medicine,bool riposte){
        if(!open||Camp||stage>=5)return;
        if(Contract==0?hard:Contract==1?!medicine:riposte)progress=System.Math.Min(Target,progress+1);
    }
    public static readonly string[] Names={"Без талисмана","Клык","Роса","Янтарь"};
    public static readonly string[] Effects={"","Первый удар наносит на 40% больше урона","Обычный удар возвращает 8% здоровья","Щит дополнительно восстанавливает 2 энергии"};
    public bool Camp=>stage==1||stage==3;
    public bool Final=>stage==4;
    public int Offer{
        get{
            int id=1+(attempt+stage/2-1)%3;
            for(int i=0;i<3&&Has(id);i++)id=id%3+1;
            return id;
        }
    }
    public bool Has(int id)=>charm==id||(open&&(boons&(1<<id))!=0);
    public bool Known(int id)=>id>0&&id<=3&&(unlocked&(1<<id))!=0;
    public void Start(int rank){
        if(open)return;
        attempt++;progress=0;level=Mathf.Clamp(rank,1,50);stage=stash=boons=0;open=true;
    }
    public int Opponent(bool risky){
        int seed=(attempt*13+stage*19+(risky?7:0))%30;
        return Final?90+seed:risky?60+seed:(seed+stage*11)%45;
    }
    public int Rank(bool risky)=>Mathf.Clamp(level+stage/2+(risky?1:-1),1,50);
    public int Reward(bool risky)=>(Final?55:15+stage*5)*(risky?2:1);
    public void Advance(bool risky){
        if(!open||stage>=5)return;
        if(!Camp)stash+=Reward(risky);
        else if(risky)boons|=1<<Offer;
        stage++;
    }
    public int Payout(bool lost){
        if(!open)return 0;
        int coins=lost?stash/3:stash;
        if(stage==5&&!lost){
            clears++;unlocked|=boons;
            int prize=1+(clears-1)%3;unlocked|=1<<prize;
            if(charm==0)charm=prize;
        }
        record=Mathf.Max(record,coins);open=false;stage=stash=boons=0;
        return coins;
    }
 }
 public sealed partial class Game {
    Crossing Pass=>data.crossing??(data.crossing=new Crossing());
    bool passFight,hardRoute,firstStrike,counter,usedMedicine,riposte;
    int intent;
    string passNews="";
    Texture2D gorge;
    static readonly int[] markerX={115,312,482,681,859},markerY={323,292,271,252,156};
    static readonly string[] stops={"У костра","Дом травницы","Старый мост","Сад огней","Хрустальные врата"};
    void PlanEnemy(){
        if(arenaStage>=0)return;
        intent=Tactics.Choose(enemy,Ally,UnityEngine.Random.value);
        if(passFight&&Pass.Final&&enemy.Energy>=7)intent=3;
        else if(passFight&&stance.kind==3&&enemy.Energy>=3)intent=1;
    }
    int IntentSlot()=>enemy.Energy>=Tactics.Cost(intent)?intent:0;
    bool Charm(int id)=>arenaStage<0&&Pass.Has(id);
    void EnemyHint(){
        if(VisibleHP(false)<=0||VisibleHP(true)<=0){
            ScriptLine(new Rect(352,14,256,43),enemy.HP<=0?"Противник повержен":"Спутник без сил",17,"ffda91",true,true);return;
        }
        if(arenaStage>=0){ScriptLine(new Rect(352,14,256,43),"Лига осколков",17,"ffda91",true,true);return;}
        int next=IntentSlot();
        string move=next==3?"Сильный удар • щит даст контратаку":Tactics.Name(enemy,next);
        ScriptLine(new Rect(352,14,256,43),passFight&&stance.interrupted?"Пробой • враг пропускает ответ":counter?"Контратака готова • урон +50%":"Далее: "+move,16,next==3?"ffd297":"c9f5e1",true,true);
    }
    void BeginPassFight(bool hard){
        stance=new PassStance{kind=PassStance.Style(Pass.attempt,Pass.stage,hard)};
        brokenUntil=shiftUntil=-1;tacticsOpen=false;
        passFight=true;hardRoute=hard;usedMedicine=riposte=false;Persist();
        BeginBattle(new Creature(Pass.Opponent(hard),Pass.Rank(hard)),true);
        message=stops[Pass.stage]+"   •   "+enemy.DisplayName+"   •   Награда "+Pass.Reward(hard)+" монет";
    }
    void TakeHome(bool lost){
        bool complete=Pass.stage==5&&!lost;
        int amount=Pass.Payout(lost);
        data.coins+=amount;
        if(complete){
            bool bonus=Pass.progress>=Pass.Target;
            Pack.dust+=bonus?8:3;data.capsules+=4;
            passNews="Врата открыты! +"+amount+" монет, 4 капсулы, "+(bonus?"8 искр с поручением":"3 искры")+". Талисман «"+Crossing.Names[1+(Pass.clears-1)%3]+"».";
        }else passNews=(lost?"Отряд спас треть добычи. ":"Возвращение в лагерь. ")+amount+" монет получено.";
        Persist();
    }
    void EndPassFight(bool win){
        passFight=bossBattle=pendingWin=pendingReply=pendingKnockout=chooseSwitch=false;
        bossChapter=0;audioSystem.SetBattle(false);mode=Mode.Crossing;
        if(!win){
            foreach(var c in data.team){c.HP=Mathf.Max(1,c.MaxHP/3);c.Energy=4;}
            TakeHome(true);return;
        }
        int extra=Mathf.Min(3,stance.breaks)*4;Pass.stash+=extra;int reward=Pass.Reward(hardRoute)+extra;
        data.wins++;Pass.Credit(hardRoute,usedMedicine,riposte);Pass.Advance(hardRoute);audioSystem.Play(4);
        passNews="Победа! В сумке ещё "+reward+" монет."+(extra>0?" За пробои включено "+extra+" монет.":" Отряд сохраняет здоровье и энергию между боями.");
        if(Pass.stage==5)TakeHome(false);else Persist();
    }
    void RestOrInvest(bool invest){
        int id=Pass.Offer;
        if(!invest){
            foreach(var c in data.team){
                c.HP=Mathf.Min(c.MaxHP,c.HP+(c.MaxHP+1)/2);c.Energy=Mathf.Min(10,c.Energy+4);
            }
            passNews="У костра все спутники восстановили до 50% здоровья и 4 энергии.";
        }else passNews="До конца похода действует «"+Crossing.Names[id]+"». "+Crossing.Effects[id]+".";
        Pass.Advance(invest);Persist();
    }
    void RouteCard(int x,bool hard){
        int id=Pass.Opponent(hard);
        Ribbon(new Rect(x,365,333,151));
        Portrait(id,new Rect(x+13,379,62,62));
        ScriptLine(new Rect(x+86,371,235,37),Rules.Dex[id].Name+"  ·  ур. "+Pass.Rank(hard),18,"ffe5ac",true);
        ScriptLine(new Rect(x+86,405,235,22),Rules.ElementName(Rules.Dex[id].Type)+"   ×"+Rules.Multiplier(Ally.Data.Type,Rules.Dex[id].Type).ToString("0.##"),16,"bceadc");
        int kind=PassStance.Style(Pass.attempt,Pass.stage,hard);
        ScriptLine(new Rect(x+84,426,243,24),PassStance.Names[kind]+" • "+PassStance.Weak[kind],14,"ffcd82",true);
        if(Btn(x+10,452,313,54,(hard?"Опасный путь":"Тихая тропа")+"  +"+Pass.Reward(hard)))BeginPassFight(hard);
    }
    void PassPage(){
        if(!gorge)gorge=Resources.Load<Texture2D>("Expedition/Pass");
        GUI.DrawTexture(new Rect(0,0,960,540),gorge?gorge:arenas[0],ScaleMode.ScaleAndCrop);
        Ribbon(new Rect(16,12,928,76));
        ScriptLine(new Rect(33,16,526,38),Pass.open?"Перевал   /   "+stops[Pass.stage]:"Перевал красных клёнов",24,"ffe1a0",true);
        ScriptLine(new Rect(34,54,718,27),Pass.open?"Этап "+(Pass.stage+1)+" из 5     •     В сумке "+Pass.stash+" монет     •     При поражении останется "+Pass.stash/3:"Пройдено "+Pass.clears+"   •   Лучшая добыча "+Pass.record+"   •   Монеты "+data.coins,17,"c2eadb");
        if(Pass.open){
            Portrait(Ally,new Rect(706,24,51,51));
            HudText(767,21,163,Ally.DisplayName);
            HudText(767,47,163,Ally.HP+"/"+Ally.MaxHP+" HP · "+Ally.Energy+"/10");
        }else if(Btn(743,23,185,54,"К журналу")){mode=Mode.Journal;return;}
        int here=Pass.open?Pass.stage:0;
        for(int i=0;i<5;i++){
            int x=markerX[i],y=markerY[i];
            if(i==here){
                DrawGlow(new Rect(x-44,y-44,88,88),new Color(1,.72f,.24f,.85f));
                GUI.DrawTexture(new Rect(x-36,y-77+2*Mathf.Sin(Time.unscaledTime*3),72,72),HeroPose(3,0));
            }
            Fill(new Rect(x-8,y-8,16,16),Art.C("132c31"));
            Fill(new Rect(x-5,y-5,10,10),Art.C(i<here?"6edebb":i==here?"ffd055":"fff0d6"));
        }
        if(Pass.open){
            Ribbon(new Rect(17,97,445,68));
            ScriptLine(new Rect(32,101,417,29),"Поручение   •   +5 искр за прохождение",16,"f7cc85",true);
            ScriptLine(new Rect(32,131,417,28),Pass.Task+"   "+Pass.progress+" / "+Pass.Target,16,"fff0da");
        }
        if(!Pass.open){
            Ribbon(new Rect(16,344,928,183));
            ScriptLine(new Rect(34,350,890,55),passNews==""?"Три боя и два привала. Заберите добычу досрочно или дойдите до врат, чтобы сохранить найденные талисманы.":passNews,18,"ffe4ac",true);
            for(int i=1;i<=3;i++){
                if(Btn(30+(i-1)*181,409,175,52,(Pass.charm==i?"• ":"")+Crossing.Names[i]+(Pass.Known(i)?"":"  ◇"))){
                    if(Pass.Known(i)){Pass.charm=Pass.charm==i?0:i;Persist();}
                    passNews=Crossing.Names[i]+" — "+Crossing.Effects[i]+(Pass.Known(i)?".":" после открытия.");
                }
            }
            ScriptLine(new Rect(32,467,547,52),Pass.charm==0?"Выберите талисман после первой победы.":Crossing.Effects[Pass.charm],16,"b6ece1");
            if(Btn(597,412,324,91,"Начать поход")){
                int rank=1;foreach(var c in data.team)rank=Mathf.Max(rank,c.Level);
                Pass.Start(rank);passNews="Два удара по слабости прервут ответ врага. За каждый пробой +4 монеты, до 12 за бой.";Persist();
            }
            return;
        }
        if(passNews!=""){Ribbon(new Rect(213,299,726,57));ScriptLine(new Rect(229,302,695,50),passNews,16,"fff0ce");}
        if(Pass.Camp){
            int id=Pass.Offer;
            Ribbon(new Rect(16,365,684,151));
            ScriptLine(new Rect(34,370,645,64),(Pass.stage==1?"Травница протягивает вам свёрток.":"Под клёном мерцает оберег.")+" «"+Crossing.Names[id]+"» — "+Crossing.Effects[id]+".",18,"ffedc8");
            if(Btn(29,447,316,56,"Отдых   +50% HP   +4 ЭН")){RestOrInvest(false);return;}
            if(Btn(357,447,328,56,"Взять • "+Crossing.Names[id])){RestOrInvest(true);return;}
        }else{
            RouteCard(16,false);if(passFight)return;RouteCard(362,true);if(passFight)return;
        }
        if(Btn(712,365,230,71,"Сменить лидера")){
            for(int i=1;i<=data.team.Count;i++){
                int next=(active+i)%data.team.Count;
                if(data.team[next].HP<=0)continue;
                passNews=next==active?"Других здоровых спутников нет.":"Впереди "+data.team[next].DisplayName;
                active=next;Persist();break;
            }
        }
        if(Btn(712,444,230,72,"Уйти с добычей\n"+Pass.stash+" монет"))TakeHome(false);
    }
 }
}
