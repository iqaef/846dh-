using System.Collections.Generic;
using UnityEngine;
using Motion=Entermon.CreatureAnimation.Motion;
namespace Entermon {
 public static class Tracking {
    public static bool Habitat(int zone)=>System.Array.IndexOf(World.Habitats,zone)>=0||zone==5||zone==8;
    public static int Species(int zone,int day){
        int n=(day+zone*3)%5;
        return zone==8?new[]{57,92,98,102,111}[n]:zone==5?new[]{0,3,5,12,20}[n]:World.WildId(zone,0,n);
    }
    public static int Stage(int flags,int zone)=>(flags>>(2*zone))&3;
    public static int Advance(int flags,int zone)=>Stage(flags,zone)==3?flags:flags+(1<<(zone*2));
    public static Vector2Int[] Signs(int[,] m,int zone,int day){
        var land=new List<Vector2Int>();
        for(int y=1;y<m.GetLength(1)-1;y++)for(int x=1;x<m.GetLength(0)-1;x++){
            int k=m[x,y];if(k==0||k==4||k==13||k==10)land.Add(new Vector2Int(x,y));
        }
        if(land.Count<3)return new Vector2Int[0];
        var result=new Vector2Int[3];
        int seed=(int)(((long)day*137+zone*61+23)%land.Count);
        for(int i=0;i<3;i++)result[i]=land[(seed+i*land.Count/3)%land.Count];
        return result;
    }
 }
 public sealed partial class Game {
    int signZone=-1,signDay=-1;
    Vector2Int[] signs;
    Creature subject;
    bool trackingEncounter,alreadyDrawn;
    float observeAt;
    string observation;
    int TrackDay=>data.worldSteps/240;
    int TrackStage=>Tracking.Stage(J.trackDay==TrackDay?J.tracks:0,data.zone);
    bool NextSign(out Vector2Int sign){
        sign=Vector2Int.zero;
        if(!Tracking.Habitat(data.zone)||TrackStage>=3)return false;
        if(signZone!=data.zone||signDay!=TrackDay){
            signs=Tracking.Signs(map,data.zone,TrackDay);signZone=data.zone;signDay=TrackDay;
        }
        if(signs.Length!=3)return false;
        sign=signs[TrackStage];return true;
    }
    void DrawTrack(float ox,float oy){
        if(!NextSign(out var sign))return;
        float x=(sign.x-ox)*38+19,y=(sign.y-oy)*38+21;
        if(x< -20||x>742||y< -20||y>476)return;
        float t=Time.unscaledTime;
        DrawGlow(new Rect(x-31,y-32,62,62),new Color(.47f,1,.85f,.72f+.21f*Mathf.Sin(3*t)));
        for(int i=0;i<2;i++){
            float u=x-8+13*i,v=y+6-i*11;
            Color c=Art.C("ffedac");
            Fill(new Rect(u-4,v,9,5),c);Fill(new Rect(u-2,v-2,5,2),c);
            for(int j=0;j<3;j++)Fill(new Rect(u-5+j*4,v-6+(j==1?-2:0),3,3),c);
        }
    }
    void TrackChart(){
        if(!Tracking.Habitat(data.zone))return;
        if(NextSign(out var spot)){
            if(Btn(43,457,513,48,"След "+(TrackStage+1)+" из 3   •   "+spot.x+", "+spot.y+"   ›   Проложить путь")){
                PlanWalk(spot);
                if(path!=null&&path.Count==0){chartOpen=false;CancelWalk();ReadSign();}
            }
        }else ScriptLine(new Rect(43,457,513,48),"Новые следы появятся в 06:00",17,"b7e6cb",true,true);
    }
    void ReadSign(){
        if(!NextSign(out var p)||!Near(p.x,p.y))return;
        if(J.trackDay!=TrackDay){J.tracks=0;J.trackDay=TrackDay;}
        int id=Tracking.Species(data.zone,TrackDay);
        if(TrackStage==2){
            var c=World.Encounter(data.zone,p.x,Night);c.SpeciesId=id;c.Rare=true;c.Heal();
            Observe(c,true);return;
        }
        J.tracks=Tracking.Advance(J.tracks,data.zone);
        message=TrackStage==1?"На следах искрится пыль. Стихия — "+Rules.ElementName(Rules.Dex[id].Type)+". Следующая отметка на карте.":"В траве блестит чешуйка. Похоже, это "+Rules.Dex[id].Name+"! Остался один след.";
        Persist();
    }
    void Observe(Creature c,bool tracked){
        CancelWalk();dx=dy=0;subject=c;trackingEncounter=tracked;
        alreadyDrawn=J.album.Exists(s=>s.id==c.SpeciesId&&s.rare==c.Rare);
        mode=Mode.Observation;observeAt=Time.unscaledTime;
        observation=alreadyDrawn?"Эта окраска уже есть в альбоме.":"Поймайте момент, когда бегунок окажется в золотой зоне.";
        Record(c,false);Persist();
    }
    bool Studied(int id)=>Discovery.Has(J.studied,J.studiedHigh,id);
    void ObservationPage(){
        int id=subject.SpeciesId;
        float t=Time.unscaledTime-observeAt;
        SkyStage(new Rect(0,0,960,540));
        Ribbon(new Rect(30,26,423,61));
        ScriptLine(new Rect(46,32,390,48),region+"   •   "+ClockLabel,19,"ffedc8",true,true);
        Motion m=t%7<2?Motion.Breathe:t%7<5?Motion.Idle:Motion.Joy;
        int f=CreatureAnimation.Loop(m,t,id);
        GUI.DrawTexture(new Rect(132,305,220,37),shortShadow);
        GUI.DrawTexture(new Rect(118,94,246,246),creatureAnimation.Frame(id,m,f,subject.Rare));
        for(int i=0;i<4;i++){
            int x=i%2==0?57:423,y=i<2?102:408;
            Color c=Art.C("ffe7a2");
            Fill(new Rect(i%2==0?x:x-23,y,26,3),c);
            Fill(new Rect(x,i<2?y:y-23,3,26),c);
        }
        if(Btn(78,348,330,52,"Подружиться · ягоды "+J.berries)){Befriend();return;}
        Ribbon(new Rect(479,26,451,389));
        ScriptLine(new Rect(505,43,393,53),subject.DisplayName,29,"ffe3a2",true);
        ScriptLine(new Rect(505,100,393,36),Rules.ElementName(subject.Data.Type)+"   •   Ур. "+subject.Level+(subject.Rare?"   •   редкий окрас":""),18,"a7e5cd",true);
        ScriptLine(new Rect(505,146,397,99),FieldNotes.Entries[id],19,"fff1dc");
        ScriptLine(new Rect(505,254,397,74),observation,17,"cceae6");
        float u=Mathf.PingPong(t*.72f,1);
        if(!alreadyDrawn){
            Fill(new Rect(507,349,390,15),Art.C("396664"));
            Fill(new Rect(507+390*.56f,349,390*.22f,15),Art.C("eac274"));
            Fill(new Rect(504+390*u,340,6,33),Color.white);
        }else ScriptLine(new Rect(505,337,396,47),"Наблюдение записано в дневник",18,"ffd583",true,true);
        GUI.enabled=!alreadyDrawn;
        if(Btn(30,447,292,64,alreadyDrawn?"Изучено":"Сделать зарисовку")){
            if(u>=.56f&&u<=.78f){
                alreadyDrawn=true;RecordStudy(m,f);
            }else observation="Спутник пошевелился. Попробуйте ещё раз.";
        }
        GUI.enabled=true;
        if(Btn(333,447,290,64,"Вступить в бой")){
            if(trackingEncounter){
                J.tracks=Tracking.Advance(J.tracks,data.zone);Persist();
            }
            BeginBattle(subject,false);return;
        }
        if(Btn(634,447,296,64,"Уйти тихо")){
            mode=Mode.Explore;message=trackingEncounter?"След сохранится до 06:00. Можно вернуться.":"Вы оставили существо в покое.";
        }
    }
 }
}
