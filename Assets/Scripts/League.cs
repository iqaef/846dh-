using UnityEngine;
namespace Entermon {
 [System.Serializable]
 public sealed class League {
    public int medals;
    public bool champion;
    // The first eight entries use the existing region IDs. The last three form the cup.
    public static readonly int[] Roster={5,27,4,45,52,8,24,49,56,58,50};
    public static readonly int[] Levels={4,10,5,14,18,7,9,12,19,21,23};
    public static readonly int[] Scenes={0,5,8,6,7,1,2,4,2,5,3};
    public static readonly string[] Leaders={"Рада","Кремень","Феликс","Айсель","Сол","Мирон","Искра","Тайра","Гром","Торен","Веспер"};
    public int Count {
        get {int n=0;for(int z=0;z<8;z++)if(Won(z))n++;return n;}
    }
    public bool Won(int z)=>z>=0&&z<8&&(medals&(1<<z))!=0;
    public bool CanFight(int z,int region)=>z>=0&&z<8&&z==region&&!Won(z);
    public bool Eligible(bool first,bool second)=>Count==8&&first&&second&&!champion;
    public bool Award(int stage){
        if(stage==10&&Count==8&&!champion){champion=true;return true;}
        if(!CanFight(stage,stage))return false;
        medals|=1<<stage;
        return true;
    }
    public static int Choose(int stage,Creature a,Creature b,int turn,float roll){
        if(a.Energy<2)return 0;
        bool advantage=Rules.Multiplier(a.Data.Type,b.Data.Type)>=1f;
        if(a.Energy>=3&&Rules.Damage(a,b,true,false,-2)>=b.HP)return 1;
        switch(a.Data.Type){
            case Element.Light:
                if(a.HP*2<a.MaxHP&&turn%2==0)return 2;
                break;
            case Element.Spark:
                if(b.Energy>=7||b.Energy==3)return 2;
                break;
            case Element.Stone:
                if(b.Energy>=7&&turn%2==0)return 2;
                break;
            case Element.Flame:case Element.Frost:case Element.Shadow:
                if(turn%4==0)return 2;
                break;
            case Element.Nature:
                if(a.HP*3<a.MaxHP)return 2;
                break;
            case Element.Tide:
                if(turn%3==2)return 2;
                break;
        }
        if(a.Energy>=7&&advantage)return 3;
        if(stage>=8&&advantage&&a.Energy>=5)return 0;
        return Tactics.Choose(a,b,roll);
    }
    public static int Prize(int stage)=>stage==10?500:stage>=8?0:20+Levels[stage]*5;
 }
 public sealed partial class Game {
    League Circuit=>data.league??(data.league=new League());
    int arenaStage=-1,arenaChoice,arenaTurn;
    string arenaReport="";
    void StartDuel(int stage){
        arenaStage=stage;arenaTurn=0;
        BeginBattle(new Creature(League.Roster[stage],League.Levels[stage]),true);
        message=(stage<8?"Лидер арены":stage==10?"Финал":"Кубок • раунд "+(stage-7))+"  /  "+League.Leaders[stage]+" выставляет "+enemy.Data.Name+".";
        inputReady=Time.unscaledTime+.55f;
    }
    void FinishDuel(bool win){
        int stage=arenaStage;
        if(win&&stage>=8&&stage<10){
            // Carry HP and energy across rounds, with a fresh status timeline.
            StartDuel(stage+1);
            return;
        }
        arenaStage=-1;bossBattle=false;bossChapter=0;
        pendingWin=pendingReply=chooseSwitch=false;
        audioSystem.SetBattle(false);
        mode=Mode.LeaguePage;
        if(!win){
            foreach(var c in data.team)c.Heal();
            arenaReport="Поражение. Отряд восстановлен."+(stage>=8?" Кубок начнётся заново.":" Попробуйте другую стихию.");
        }else if(Circuit.Award(stage)){
            int xp=stage==10?300:League.Levels[stage]*6;
            data.coins+=League.Prize(stage);data.wins+=stage==10?3:1;
            Pack.dust+=stage==10?10:1;
            Ally.Gain(xp);
            int old=Ally.SpeciesId;
            if(Ally.TryEvolve()){
                data.ownedMask|=1L<<Ally.SpeciesId;data.seenMask|=1L<<Ally.SpeciesId;
                Celebrate(2,old,Ally.SpeciesId,"Эволюция! "+Ally.Data.Name);
            }
            arenaReport=(stage==10?"Вы чемпион!":"Медаль • "+Rules.ElementName(enemy.Data.Type))+"  +"+League.Prize(stage)+" монет, +"+xp+" опыта, +"+(stage==10?10:1)+(stage==10?" искр.":" искра.");
            audioSystem.Play(4);
        }
        message=arenaReport;Persist();
    }
    void LeaguePage(){
        GUI.Label(new Rect(30,65,555,44),"Лига осколков  •  "+Circuit.Count+" / 8",title);
        for(int z=0;z<8;z++){
            int x=38+268*(z%2),y=119+77*(z/2);
            int id=League.Roster[z];
            var r=new Rect(x,y,260,70);
            Fill(r,Art.C(arenaChoice==z?"3b626b":"192f41"));
            Portrait(id,new Rect(x+9,y+10,49,49));
            Text(x+68,y+6,186,29,League.Leaders[z]+" · Ур. "+League.Levels[z]);
            Text(x+68,y+34,186,30,Circuit.Won(z)?"Медаль получена":Rules.ElementName(Rules.Dex[id].Type)+(z==data.zone?" • здесь":""));
            if(Circuit.Won(z))GUI.DrawTexture(new Rect(x+224,y+7,25,25),icons[5]);
            if(GUI.Button(r,GUIContent.none,GUIStyle.none)){arenaChoice=z;arenaReport="";}
        }
        if(Btn(38,437,143,58,"Журнал")){mode=Mode.Journal;return;}
        if(Btn(190,437,376,58,Circuit.champion?"Титул чемпиона":"Кубок  •  три раунда")){arenaChoice=8;arenaReport="";}
        int choice=arenaChoice;
        bool cup=choice==8;
        GUI.DrawTexture(new Rect(590,75,330,132),arenas[League.Scenes[choice]],ScaleMode.ScaleAndCrop);
        if(cup){
            for(int i=0;i<3;i++)Portrait(League.Roster[8+i],new Rect(612+i*102,102,80,80));
        }else Portrait(League.Roster[choice],new Rect(705,91,100,100));
        string name=cup?"Кубок осколков":World.Region(choice,0);
        GUI.Label(new Rect(580,212,350,48),name,title);
        bool unlocked=cup?Circuit.Eligible(data.bossDefeated,data.northBoss):Circuit.CanFight(choice,data.zone);
        string info;
        if(cup){
            info=Circuit.champion?"Все восемь медалей и титул чемпиона ваши.":Circuit.Count<8?"Соберите все восемь медалей.":!unlocked?"Восстановите оба сюжетных осколка.":"Уровни 19, 21, 23. HP и энергия между боями не восстанавливаются. Победа принесёт 500 монет и 10 искр.";
        }else{
            info=Rules.Dex[League.Roster[choice]].Name+" · "+Rules.ElementName(Rules.Dex[League.Roster[choice]].Type)+"\n";
            info+=Circuit.Won(choice)?"Арена пройдена.":unlocked?"Приз: "+League.Prize(choice)+" монет и 1 искра. Поймать соперника нельзя.":"Посетите эту локацию и откройте лигу в журнале.";
        }
        Text(599,262,313,107,info);
        Text(599,366,315,70,arenaReport);
        GUI.enabled=unlocked;
        if(Btn(593,439,325,57,cup?"Начать турнир":"Вызвать лидера")&&unlocked){
            Persist();arenaReport="";StartDuel(choice);
        }
        GUI.enabled=true;
    }
 }
}
