using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
 public static class Wayfinding {
    static readonly Vector2Int[] axes={Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
    // An occupied destination (such as a shop) is usable from an adjacent square.
    public static List<Vector2Int> Find(int[,] map,Vector2Int start,Vector2Int target){
        int w=map.GetLength(0),h=map.GetLength(1);
        if(target.x<0||target.x>=w||target.y<0||target.y>=h)return null;
        int range=World.Walkable(map[target.x,target.y])?0:1;
        var back=new Vector2Int[w,h];var seen=new bool[w,h];
        var queue=new Queue<Vector2Int>();queue.Enqueue(start);seen[start.x,start.y]=true;
        while(queue.Count>0){
            var p=queue.Dequeue();
            if(Mathf.Abs(p.x-target.x)+Mathf.Abs(p.y-target.y)<=range){
                var path=new List<Vector2Int>();
                while(p!=start){path.Add(p);p=back[p.x,p.y];}
                path.Reverse();return path;
            }
            foreach(var axis in axes){
                var n=p+axis;
                if(n.x<1||n.y<1||n.x>=w-1||n.y>=h-1||seen[n.x,n.y]||!World.Walkable(map[n.x,n.y]))continue;
                back[n.x,n.y]=p;seen[n.x,n.y]=true;queue.Enqueue(n);
            }
        }
        return null;
    }
 }
 public sealed partial class Game {
    List<Vector2Int> path;
    int waypoint;
    bool walking;
    string chartHint="Коснитесь карты, чтобы выбрать путь";
    void CancelWalk(){path=null;walking=false;waypoint=0;chartHint="Коснитесь карты, чтобы выбрать путь";}
    void PlanWalk(Vector2Int goal){
        CancelWalk();
        path=Wayfinding.Find(map,new Vector2Int(data.x,data.y),goal);
        chartHint=path==null?"Здесь нет прохода":path.Count==0?"Вы уже на месте":"Путь до "+goal.x+", "+goal.y+"   •   шагов "+path.Count;
    }
    void WalkStep(){
        if(!walking||Time.unscaledTime<nextMove)return;
        var p=path[waypoint++];
        int x=p.x-data.x,y=p.y-data.y;
        if(Mathf.Abs(x)+Mathf.Abs(y)!=1){CancelWalk();return;}
        long previousHarvest=Pack.harvested;int previousDay=Pack.day;
        Move(x,y);nextMove=Time.unscaledTime+(Mounted?.105f:.15f);
        if(mode!=Mode.Explore||data.x!=p.x||data.y!=p.y){CancelWalk();return;}
        if(waypoint==path.Count){
            CancelWalk();
            if(previousHarvest==Pack.harvested&&previousDay==Pack.day)message="На месте. Осмотритесь вокруг.";
            Persist();
        }
    }
    void PlanMaterial(int material){
        if(!Pack.Available(data.zone,material,data.worldSteps)){
            CancelWalk();chartHint=Workshop.Materials[material]+" уже собрано. Обновление через "+(240-data.worldSteps%240)+" шагов.";
            return;
        }
        var site=Workshop.Site(data.zone,material);
        PlanWalk(site);
        if(path==null)return;
        if(path.Count==0){
            Harvest();chartHint=message;return;
        }
        chartHint=Workshop.Materials[material]+"  +"+(3-material)+"   •   В запасе "+Pack.Stock(material)+"   •   Шагов "+path.Count;
    }
    void ChartTravel(Rect area){
        var e=Event.current;
        if(e.type==EventType.MouseDown&&area.Contains(e.mousePosition)){
            float x=(e.mousePosition.x-area.x)*MapW/area.width;
            float y=(e.mousePosition.y-area.y)*MapH/area.height;
            PlanWalk(new Vector2Int((int)x,(int)y));e.Use();
        }
        ScriptLine(new Rect(41,56,512,34),chartHint,18,"ffe6a9",true,true);
        if(Btn(590,454,149,52,path!=null&&path.Count>0?"Идти":"К тайнику")){
            if(path!=null&&path.Count>0){chartOpen=false;walking=true;dx=dy=0;}
            else PlanWalk(Journey.Cache(map,data.zone));
        }
    }
    void RoutePins(Rect r,bool big){
        if(NextSign(out var track))Pin(r,track.x,track.y,big?14:6,Art.C("83ffcb"));
        var goal=Journey.Cache(map,data.zone);
        if((J.caves&(1<<data.zone))==0)Pin(r,goal.x,goal.y,big?10:4,Art.C("b3bdc7"));
        if(World.Outside(data.zone))Pin(r,Guest.x,Guest.y,big?10:4,Art.C("ffdb70"));
        if(path==null)return;
        for(int i=waypoint;i<path.Count;i++){
            var p=path[i];Pin(r,p.x,p.y,i==path.Count-1?(big?13:6):(big?5:2),Art.C("fbe798"));
        }
    }
    void Footpath(float ox,float oy){
        if(!walking)return;
        for(int i=waypoint;i<path.Count&&i<waypoint+15;i++){
            var p=path[i];float x=(p.x-ox)*38+19,y=(p.y-oy)*38+25;
            if(x<0||x>722||y<0||y>456)continue;
            DrawGlow(new Rect(x-12,y-12,24,24),new Color(1,.74f,.25f,.76f));
            Fill(new Rect(x-2,y-2,5,5),Art.C("ffefb6"));
            if(i==path.Count-1)GUI.DrawTexture(new Rect(x-10,y-32+3*Mathf.Sin(Time.unscaledTime*4),20,20),icons[5]);
        }
    }
    void LocalActivity(){
        var cache=Journey.Cache(map,data.zone);int flag=1<<data.zone;
        bool egg=false,enter=false,dig=false;string action=null;
        if(!walking&&NextSign(out var sign)&&Near(sign.x,sign.y)){
            if(Btn(725,302,219,54,TrackStage==2?"Наблюдать":"Изучить след"))ReadSign();
            return;
        }
        var nearby=walking?null:NearbyAnimal(false,Vector2.zero);
        bool nest=!walking&&World.Outside(data.zone)&&CollectNest(nearby!=null);
        if(nearby!=null){
            string kind=Alpha(nearby.home.x,nearby.home.y)?"Альфа":"Наблюдать";
            if(Btn(725,302,219,54,kind+"\n"+Rules.Dex[nearby.id].Name))Meet(nearby);
            return;
        }
        if(nest)return;
        if(walking)action="Остановиться  •  "+(path.Count-waypoint);
        else if(Near(cache.x,cache.y)&&(J.caves&flag)==0){dig=(J.caches&flag)==0;enter=!dig;action=dig?"Раскопать тайник":"Войти в грот";}
        else if(Storm&&J.raidDay!=Almanac.NightId(data.worldSteps))action="Страж бури";
        else if(J.egg>0&&J.due<=data.worldSteps){egg=true;action="Яйцо готово";}
        else if(Journey.Shore(map,data.x,data.y))action="Рыбалка";
        if(!walking&&World.Outside(data.zone)&&(Near(Resident.x,Resident.y)||action==null&&data.zone!=6)){
            if(Btn(725,302,219,54,Near(Resident.x,Resident.y)?"Обмен · "+ResidentName:"Поселение")){shopTab=0;message="";mode=Mode.Shop;}
            return;
        }
        if(action==null||!Btn(725,302,219,54,action))return;
        if(walking){CancelWalk();return;}
        OpenJourney(egg?3:0);
        if(enter){cavePos=1;notice="Найдите сундук в конце подземного хода.";}
        if(dig)Uncover(flag);
    }
    void Uncover(int bit){
        if((J.caches&bit)!=0)return;
        J.caches|=bit;data.coins+=22;SaveNote("Внутри 22 монеты и лестница под камнем.");
    }
 }
}
