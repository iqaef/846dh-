using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    EchoStory Story=>data.echo??(data.echo=new EchoStory());
    int promptAct=-1;
    bool showErrands;
    void SayEcho(string name,string line){
        message=name+": "+line;conversation=true;dx=dy=0;talkUntil=Time.unscaledTime+1;
    }
    void ChoicePanel(){
        int a=promptAct;
        Fill(new Rect(0,48,960,492),new Color(.02f,.04f,.09f,.48f));
        Panel(new Rect(55,229,850,280));
        GUI.Label(new Rect(80,242,800,45),EchoStory.Speakers[a]+"  /  "+EchoStory.Titles[a],title);
        Text(96,294,768,86,EchoStory.Questions[a]);
        for(int i=0;i<2;i++){
            int index=2*a+i;
            if(Btn(88+397*i,389,384,58,EchoStory.Options[index])){
                promptAct=-1;
                if(Story.Choose(a,i+1)){
                    Persist();
                    SayEcho(EchoStory.Speakers[a],EchoStory.Goals[index]+". Потом идите к стражу на востоке.");
                }
                return;
            }
        }
        if(Btn(349,453,262,44,"Решить позже")){promptAct=-1;conversation=false;}
    }
    bool EchoAction(){
        int a=data.zone-8;
        if(Near(3,6)){HealTeam();return true;}
        if(Near(6,4)){
            if(Story.chapter==a&&Story.Choice(a)==0){
                promptAct=a;conversation=true;dx=dy=0;return true;
            }
            SayEcho(EchoStory.Speakers[a],Story.chapter>a?
                (a==2?Story.Ending:a==0?(Story.Choice(0)==1?"Сестра дома. У причала теперь дежурим по очереди.":"Причал устоял. За лодками я пойду сама."):(Story.Choice(1)==1?"Теперь никто не вычеркнет их имена.":"По чертежу мы научимся чинить линзы.")):
                Story.Objective(data.zone));return true;
        }
        if(Near(5,10)){
            string answer;
            if(Trail.Has(Story.paid,a))answer="Спасибо. Без тебя я бы не справился.";
            else if(Story.Accept(a))answer=EchoStory.Requests[a];
            else if(Story.Claim(a)){
                if(a==0)data.capsules+=6;else if(a==1)data.tonics+=4;else Pack.dust+=5;
                answer=EchoStory.Thanks[a];
            }else answer=EchoStory.Errands[a]+" — "+Story.Pieces(a)+"/2. Проверь юго-запад и северо-восток.";
            Persist();SayEcho(EchoStory.Patrons[a],answer);return true;
        }
        if(Near(7,19)||Near(24,4)){
            int piece=Near(7,19)?0:1;
            if(!Trail.Has(Story.accepted,a))message="Об этой находке знает "+EchoStory.Patrons[a]+". Ищите на западе.";
            else if(Story.Find(a,piece)){
                message=EchoStory.Errands[a]+" • "+Story.Pieces(a)+"/2"+(Story.Pieces(a)==2?"  Вернитесь за наградой.":"");Persist();
            }else message="Здесь уже всё собрано.";
            return true;
        }
        if(Near(12,5)||Near(12,18)){
            int option=Near(12,5)?1:2;
            if(Story.Inspect(a,option)){
                Persist();SayEcho(EchoStory.Speakers[a],EchoStory.Findings[a*2+option-1]);
            }else message=Story.chapter>a?"Механизм затих.":Story.Objective(data.zone);
            return true;
        }
        if(Near(25,11)){
            if(Story.Ready(a)){
                int id=EchoStory.Bosses[a*2+Story.Choice(a)-1];
                BeginBattle(new Creature(id,21+a*3),true);
                message=EchoStory.Titles[a]+" • Страж: "+enemy.Data.Name;
            }else if(Story.chapter==3)SayEcho("Эпилог",Story.Ending);
            else message=Story.Objective(data.zone);
            return true;
        }
        if(!VisitResident())message=Story.Objective(data.zone);
        return true;
    }
    void EchoVictory(){
        int a=data.zone-8;
        if(!Story.Win(a))return;
        data.tonics+=2;
        if(a==2){Pack.dust+=10;SayEcho("Эпилог",Story.Ending);}
        else SayEcho(EchoStory.Speakers[a],(a==0?"Путь в архив свободен.":"Вея ждёт на маяке.")+" Идите к юго-восточному порталу. Держите два лекарства.");
    }
    bool EchoPin(int x,int y){
        int a=data.zone-8;
        if(x==6&&y==4)return Story.chapter==a&&Story.Choice(a)==0;
        if(x==25&&y==11)return Story.Ready(a);
        if(x==12)return Story.chapter==a&&!Story.Ready(a)&&Story.Choice(a)==(y==5?1:2);
        if(x==5&&y==10)return !Trail.Has(Story.paid,a)&&(!Trail.Has(Story.accepted,a)||Story.Pieces(a)==2);
        return Trail.Has(Story.accepted,a)&&!Trail.Has(Story.found,a*2+(x==7?0:1));
    }
    void EchoIcons(int x,int y,float ox,float oy){
        float u=(x-ox)*38,v=(y-oy)*38;
        if(x==12)GUI.DrawTexture(new Rect(u,v-9,38,47),items[data.zone==9?1:5]??icons[5]);
        else GUI.DrawTexture(new Rect(u+3,v,32,32),icons[data.zone==8?1:data.zone==9?5:3]);
        if(EchoPin(x,y))DrawGlow(new Rect(u-14,v-18,68,68),new Color(1,.82f,.24f,.6f+.22f*Mathf.Sin(Time.unscaledTime*4)));
    }
    void EchoJournal(){
        Panel(new Rect(28,60,904,458));
        GUI.Label(new Rect(40,70,880,45),"Хроника маяка",title);
        Text(58,119,840,78,Story.Objective(data.zone));
        for(int a=0;a<3;a++){
            int y=204+a*76;
            Fill(new Rect(55,y,846,69),new Color(.12f,.29f,.38f,.76f));
            string choice=Story.Choice(a)==0?"Решение не принято":EchoStory.Options[2*a+Story.Choice(a)-1];
            Text(71,y+6,384,59,EchoStory.Titles[a]+"\n"+choice);
            string state=Trail.Has(Story.paid,a)?"Награда получена":!Trail.Has(Story.accepted,a)?EchoStory.Patrons[a]+" · запад":Story.Pieces(a)==2?"Вернитесь к заказчику":"Юго-запад и северо-восток • "+Story.Pieces(a)+"/2";
            Text(468,y+6,427,60,World.Region(8+a,0)+" • "+EchoStory.Errands[a]+"\n"+state);
        }
        if(Btn(325,445,310,54,"Назад"))showErrands=false;
    }
 }
}
