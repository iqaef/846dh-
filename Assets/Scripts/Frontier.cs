using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    Vector2 driftPos,axis;
    bool pad,finishingStep;
    bool Steering=>pad&&!finishingStep;
    void BeginSteering(){
        if(pad)return;
        // A tap commits a tile immediately. Finish its visual step before applying analog input.
        finishingStep=StepProgress<1;
        pad=true;dx=dy=0;
    }
    float stride;
    void ReleasePad(){
        if(Steering)moveAt=-10;
        finishingStep=false;
        pad=false;axis=Vector2.zero;dx=dy=0;stride=0;
    }
    void SuspendTravel(){
        ReleasePad();CancelWalk();quietUntil=-1;
    }
    void AdvanceStick(){
        if(finishingStep){
            if(StepProgress<1)return;
            finishingStep=false;
        }
        Vector2 start=new Vector2(data.x,data.y)+driftPos;
        float delta=Mathf.Min(.04f,Time.unscaledDeltaTime)*TravelSpeed;
        Slide(0,axis.x*delta);Slide(1,axis.y*delta);
        if(!pad||mode!=Mode.Explore)return;
        Vector2 moved=new Vector2(data.x,data.y)+driftPos-start;
        if(moved.sqrMagnitude<.000001f){stride=0;return;}
        facing=Mathf.Abs(moved.x)>Mathf.Abs(moved.y)?(moved.x<0?2:3):(moved.y<0?1:0);
        stride=Mathf.Repeat(stride+Mathf.Min(.5f,moved.magnitude),2);
    }
    int shopTab,fractures;
    void Stick(){
        var e=Event.current;

        if(Time.unscaledTime-transitionAt<.6f)return;
        Vector2 v=e.mousePosition-new Vector2(108,413);
        // The arrows consume cardinal taps first. The remaining disk accepts diagonal starts.
        if(e.type==EventType.MouseDown&&v.sqrMagnitude<=88*88){
            CancelWalk();holdStart=Time.unscaledTime;BeginSteering();
            axis=v.magnitude<31?Vector2.zero:Vector2.ClampMagnitude(v/61,1);
            e.Use();
        }
        if(e.type==EventType.MouseDrag&&(pad||dx!=0||dy!=0)){
            BeginSteering();axis=v.magnitude<10?Vector2.zero:Vector2.ClampMagnitude(v/61,1);e.Use();
        }
        if(Sneaking){
            Ribbon(new Rect(23,274,172,40));
            ScriptLine(new Rect(29,276,160,36),"Тихий шаг",16,"afeace",true,true);
        }
        KeyGlyph(new Rect(82+axis.x*38,387+axis.y*38,52,52),0);
    }
    void Slide(int i,float d){
        if(d==0||mode!=Mode.Explore||!Steering)return;
        int s=d>0?1:-1,x=i==0?s:0,y=i==1?s:0;

        float a=driftPos[i]+d;
        int tx=data.x+x,ty=data.y+y;
        if(a*s>.31f&&!World.Walkable(map[tx,ty])&&!(World.Outside(data.zone)&&World.Passage(map,tx,ty,x,y))){
            if(!CrossGate(tx,ty))driftPos[i]=.31f*s;
            return;
        }
        if(a*s<.5f){driftPos[i]=a;return;}
        int z=data.zone,b=i==0?data.x:data.y;
        Move(x,y);
        if(z!=data.zone||!pad)return;
        int crossed=(i==0?data.x:data.y)-b;
        if(Mathf.Abs(crossed)>1){
            // Finish crossing the hidden tile even if the stick is released mid-step.
            driftPos=Vector2.zero;finishingStep=true;stride=0;
            nextMove=moveAt+StepSeconds;
            return;
        }
        driftPos[i]=crossed==0?.32f*s:a-s;
    }
    bool CrossGate(int x,int y){
        foreach(var p in World.Routes)if(p.zone==data.zone&&p.x==x&&p.y==y){
            if(Story.Open(p.to,data.bossDefeated,data.northBoss)){Travel(p.to,p.tx,p.ty);transitionAt=-10;}
            else message=Story.Objective(data.zone);
            return true;
        }
        return false;
    }
    bool Alpha(int x,int y)=>(x*17+y*11+data.zone)%13==0;
    bool Family(int x,int y)=>(x+y*5+data.zone)%4==0;
    bool HasNest(int x,int y)=>Family(x,y)&&WildAt(x,y)>=0&&J.nestDay!=1+data.worldSteps/240;
    bool CollectNest(bool shared){
        if(J.egg!=0)return false;
        for(int y=data.y-1;y<=data.y+1;y++)for(int x=data.x-1;x<=data.x+1;x++){
            if(!Near(x,y)||!HasNest(x,y))continue;
            if(Btn(725,shared?240:302,219,54,"Взять яйцо")){
                J.egg=WildAt(x,y)+1;J.due=data.worldSteps+60;J.rareEgg=Alpha(x,y);J.genes=J.rareEgg?6:2;
                J.nestDay=1+data.worldSteps/240;message="Яйцо в инкубаторе. Осталось 60 шагов.";Persist();
            }
            return true;
        }
        return false;
    }
    void Befriend(){
        if(!alreadyDrawn){observation="Сначала сделайте зарисовку.";return;}
        if(J.berries<1){observation="Вырастите ягоды на ферме в поселении.";return;}
        if(data.team.Count>=6&&data.reserve.Count>=120){observation="Хранилище заполнено.";return;}
        J.berries--; (data.team.Count<6?data.team:data.reserve).Add(subject);
        if(trackingEncounter)J.tracks=Tracking.Advance(J.tracks,data.zone);
        Record(subject,true);data.catches++;message=subject.DisplayName+" принимает ягоду и идёт с вами.";mode=Mode.Explore;Persist();
    }
    void Deal(string result){message=result;Persist();}
    void Market(){
        int day=1+data.worldSteps/240;
        bool npc=Near(Resident.x,Resident.y);
        string[] tabs={"Лавка","Кузница","Гильдия","Ферма"};
        for(int i=0;i<4;i++)if(Btn(40+221*i,64,214,56,tabs[i])){shopTab=i;message="";}
        Ribbon(new Rect(38,134,884,262));
        ScriptLine(new Rect(64,145,835,39),"День "+day+"    •    Монеты "+data.coins+"    •    Руда "+Pack.ore+"    •    Ягоды "+J.berries+"    •    Рыба "+J.fish,19,"ffda94",true,true);
        if(!hearth)hearth=Resources.Load<Texture2D>("Expedition/Hearth");
        Decor(new Rect(65,213,142,142),shopTab==3?6:7);
        if(shopTab==0){
            if(Btn(226,193,326,52,"Капсула · 5")&&Pay(5)){data.capsules++;Deal("Капсулы в сумке — "+data.capsules);}
            if(Btn(560,193,328,52,"Лекарство · 12")&&Pay(12)){data.tonics++;Deal("Лекарства в сумке — "+data.tonics);}
            int kind=day%3;
            GUI.enabled=J.offerDay!=day;
            if(Btn(226,255,662,52,GUI.enabled?"Сегодня за 8 монет · "+(kind==0?"3 капсулы":kind==1?"2 руды":"2 ягоды"):"Предложение распродано")&&Pay(8)){
                J.offerDay=day;if(kind==0)data.capsules+=3;else if(kind==1)Pack.ore+=2;else J.berries+=2;Deal("Покупка в сумке.");
            }
            GUI.enabled=npc;
            if(Btn(226,317,662,52,npc?ResidentName+" · продать рыбу за "+(9+day%5):"Для обмена подойдите к жителю")){
                if(J.fish>0){J.fish--;data.coins+=9+day%5;Deal("Рыба продана.");}else message="Сначала поймайте рыбу.";
            }
            GUI.enabled=true;
        }else if(shopTab==1){
            int cost=2+J.mail;
            Text(226,201,654,75,"Походная броня  "+J.mail+"/5   •   Урон за удар снижен на "+J.mail);
            GUI.enabled=J.mail<5;
            if(Btn(226,293,662,65,GUI.enabled?"Улучшить · "+cost+" руды и 15 монет":"Броня полностью улучшена")){
                if(Pack.ore<cost)message="Не хватает руды.";else if(Pay(15)){Pack.ore-=cost;J.mail++;Deal("Броня усилена для всего отряда.");}
            }
            GUI.enabled=true;
        }else if(shopTab==2){
            int left=J.huntGoal-data.wins;
            Text(226,191,650,88,"Контракт охотников · три победы за 45 монет и 2 руды");
            GUI.enabled=J.huntDay!=day;
            if(Btn(226,290,662,65,!GUI.enabled?"Новый заказ завтра":J.huntGoal==0?"Принять заказ":left>0?"Осталось побед · "+left:"Получить награду")){
                if(J.huntGoal==0){J.huntGoal=data.wins+3;Deal("Контракт принят.");}
                else if(J.ClaimHunt(day,data.wins)){data.coins+=45;Pack.ore+=2;Deal("Гильдия выплатила награду.");}
            }
            GUI.enabled=true;
        }else{
            int left=J.cropDue-data.worldSteps;
            ScriptLine(new Rect(226,194,658,81),"Ягодная грядка · 3 ягоды за 48 шагов. Угостите изученное существо, чтобы оно присоединилось без боя.",19,"fff1dc");
            GUI.enabled=left<=0;
            if(Btn(226,292,662,65,J.cropDue==0?"Посадить · 1 трава (есть "+Pack.herbs+")":left>0?"До урожая · "+left+" шагов":"Собрать урожай")){
                if(J.cropDue!=0){J.cropDue=0;J.berries+=3;Deal("Собрано три ягоды.");}
                else if(Pack.herbs>0){Pack.herbs--;J.cropDue=data.worldSteps+48;Deal("Грядка засеяна.");}else message="Соберите траву в пути.";
            }
            GUI.enabled=true;
        }
        ScriptLine(new Rect(48,411,610,82),message,18,"ffedc8");
        if(Btn(684,429,228,62,"На карту"))mode=Mode.Explore;
    }
    bool Pay(int price){if(data.coins<price){message="Недостаточно монет.";return false;}data.coins-=price;return true;}
 }
}
