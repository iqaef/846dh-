using UnityEngine;
using Motion=Entermon.CreatureAnimation.Motion;
namespace Entermon {
 public sealed partial class Game {
    Creature[] ring;
    int turn,aim,striker,victim,duoDamage,combo=-1,comboTarget;
    bool charged,skill;
    float strikeAt=-5;
    int Partner(){
        for(int i=1;i<data.team.Count;i++){
            int n=(active+i)%data.team.Count;
            if(data.team[n].HP>0)return n;
        }
        return -1;
    }
    void DuoPage(){
        Note("Парная арена   •   победы "+J.duos);
        int n=Partner();
        if(n<0){Text(120,215,700,110,"Нужны два здоровых спутника. Поймайте второго или посетите медпункт.");return;}
        Portrait(Ally,new Rect(102,186,101,101));Portrait(data.team[n],new Rect(221,186,101,101));
        Text(355,178,524,132,"Два удара разными стихиями по одной цели дают +50% ко второму. При полной энергии сильный приём расходует 10 единиц и становится ультимативным.");
        if(Btn(138,336,684,72,"На арену   •   "+Ally.DisplayName+" и "+data.team[n].DisplayName)){
            int level=(Ally.Level+data.team[n].Level)/2;
            ring=new[]{CloneFighter(Ally),CloneFighter(data.team[n]),new Creature((J.duos*7+16)%120,level),new Creature((J.duos*11+23)%120,level)};
            turn=0;aim=2;combo=-1;strikeAt=-5;mode=Mode.Pair;audioSystem.SetBattle(true);
            notice="Выберите противника и приём. В бою участвуют тренировочные копии.";
        }
    }
    static Creature CloneFighter(Creature c){
        var copy=new Creature(c.SpeciesId,c.Level){Rare=c.Rare,lineage=c.lineage};copy.Heal();return copy;
    }
    void StrikePair(int slot){
        striker=turn;victim=aim;
        var a=ring[turn];var b=ring[aim];
        charged=slot==3&&a.Energy==10;skill=slot!=0;
        int damage=Tactics.Hit(a,b,slot,false,weather,Condition.None,0,false);
        bool link=skill&&combo>=0&&comboTarget==aim&&Journey.Pair((Element)combo,a.Data.Type);
        if(link)damage+=damage/2;
        if(charged)damage+=damage/3;
        combo=skill?(int)a.Data.Type:-1;comboTarget=aim;
        a.Energy=charged?0:Mathf.Clamp(a.Energy-Tactics.Cost(slot),0,10);
        duoDamage=Mathf.Min(b.HP,damage);b.HP-=duoDamage;
        notice=a.DisplayName+" • "+Tactics.Name(a,slot)+(charged?" • Ульта":"")+(link?" • Связка":"")+"  −"+duoDamage;
        strikeAt=Time.unscaledTime;audioSystem.Play(skill?2:1);
        turn=Journey.Next(ring,striker);if(turn/2!=striker/2||turn<=striker)combo=-1;
        aim=turn<2?2:0;if(ring[aim].HP==0)aim++;
    }
    void ClosePair(bool won){
        if(won){J.duos++;data.coins+=15;SaveNote("Победа дуэта! Получено 15 монет.");}
        else notice="Тренировка окончена. Здоровье отряда сохранено.";
        mode=Mode.Adventure;audioSystem.SetBattle(false);ring=null;
    }
    void PairTick(){
        if(Time.unscaledTime-strikeAt<.85f)return;
        if(ring[2].HP+ring[3].HP==0){ClosePair(true);return;}
        if(ring[0].HP+ring[1].HP==0){ClosePair(false);return;}
        if(turn>=2){
            if(ring[1].HP>0&&ring[1].HP<ring[0].HP)aim=1;
            StrikePair(Tactics.Choose(ring[turn],ring[aim],Random.value));
        }
    }
    void PairScene(){
        SkyStage(new Rect(0,-46,960,540));
        float p=Mathf.Clamp01((Time.unscaledTime-strikeAt)/.78f);
        bool ready=p>=1&&turn<2&&ring[2].HP+ring[3].HP>0;
        for(int i=0;i<4;i++){
            var c=ring[i];float x=i<2?26+i*200:554+(i-2)*200,y=i%2==0?140:197;
            Ribbon(new Rect(x,37,181,63));
            HudText(x+8,40,164,c.DisplayName);
            Bar(x+10,65,161,c.HP/(float)c.MaxHP,Art.C("83db98"));
            ScriptLine(new Rect(x+9,76,164,22),c.HP+" HP   •   "+c.Energy+"/10",15,"fff0bd");
            if(c.HP==0&&p>=1)continue;
            if(ready&&(turn==i||aim==i))DrawGlow(new Rect(x-22,y-20,217,217),turn==i?new Color(.4f,1,.9f,.8f):new Color(1,.44f,.14f,.87f));
            Motion m=p<1&&i==striker?(skill?Motion.Skill:Motion.Attack):p<1&&i==victim&&p>.38f?Motion.Hurt:Motion.Idle;
            int frame=m==Motion.Idle?CreatureAnimation.Loop(m,Time.unscaledTime,c.SpeciesId):CreatureAnimation.Sample(p);
            float lunge=i==striker?(i<2?1:-1)*Mathf.Sin(p*Mathf.PI)*48:0;
            GUI.DrawTexture(new Rect(x+lunge,y,174,174),creatureAnimation.Frame(c.SpeciesId,m,frame,c.Rare));
            if(i==victim&&p<1){
                Burst(x+87,y+86,p,ring[striker].Data.Type,charged);
                if(p>.4f)ScriptLine(new Rect(x+43,y+55-45*p,90,42),"−"+duoDamage,26,"ffe2a6",true,true);
            }
            if(i>=2&&ready&&c.HP>0&&GUI.Button(new Rect(x,32,184,340),GUIContent.none,GUIStyle.none))aim=i;
        }
        Ribbon(new Rect(12,377,936,153));
        ScriptLine(new Rect(24,380,912,47),notice,18,"fff0cf",true,true);
        GUI.enabled=ready;
        for(int s=0;s<4;s++){
            var a=ring[turn];GUI.enabled=ready&&a.Energy>=Tactics.Cost(s);
            if(BattleBtn(23+s*193,439,187,74,Tactics.Name(a,s)+"\n"+(s==0?"+2":s==3&&a.Energy==10?"Ульта · 10":"−"+Tactics.Cost(s)),(int)a.Data.Type)){StrikePair(s);break;}
        }
        GUI.enabled=true;if(Btn(802,439,135,74,"Сдаться"))ClosePair(false);
    }
    void Burst(float x,float y,float p,Element e,bool ultimate){
        if(p<.32f||p>=1)return;
        float q=(p-.32f)/.68f;
        Color old=GUI.color;GUI.color=new Color(1,1,1,Mathf.Sin(q*Mathf.PI));
        for(int i=0;i<8+detail*2;i++){
            float a=i*2.4f+q*4,r=(ultimate?110:67)*q;
            float u=Mathf.Cos(a)*r,v=Mathf.Sin(a)*r;
            switch(e){
                case Element.Flame:v=-r-i%3*9;break;
                case Element.Nature:v=-Mathf.Abs(v);u*=.72f;break;
                case Element.Tide:v=18*Mathf.Sin(i+q*7);break;
                case Element.Stone:v-=62*Mathf.Sin(q*Mathf.PI);break;
                case Element.Spark:u=12*Mathf.Sin(i*12);v=i*11-105;break;
                case Element.Frost:v=q*130-95;break;
                case Element.Shadow:u*=1-q;v*=1-q;break;
                case Element.Light:v=-Mathf.Abs(v)*1.5f;u=i%3*39-39;break;
            }
            GUI.DrawTexture(new Rect(x+u-14,y+v-14,28,28),particles[(int)e,i%2]);
        }
        GUI.color=old;
    }
 }
}
