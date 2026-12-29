using UnityEngine;
using System.Collections.Generic;
namespace Entermon {
 public sealed class Habitat {
    // A bounded breadth-first search shared by the herd. First hop is carried through the queue.
    readonly int[] queue=new int[81],first=new int[81],seen=new int[81];
    int stamp;
    static readonly int[] directions={1,-1,9,-9};
    public static bool Clear(int[,] m,int x,int y){
        if(x<1||y<1||x>=m.GetLength(0)-1||y>=m.GetLength(1)-1)return false;
        int tile=m[x,y];return tile==0||tile==1||tile==4;
    }
    public Vector2Int Next(int[,] m,Vector2Int home,Vector2Int cell,Vector2Int hero,int nature,int turn){
        int hx=home.x-4,hy=home.y-4;
        int start=cell.x-hx+9*(cell.y-hy);
        int dist=System.Math.Abs(hero.x-cell.x)+System.Math.Abs(hero.y-cell.y);
        bool alert=dist<=4&&nature!=0,run=alert&&nature==2;
        if(alert&&!run&&dist<=1)return cell;
        int tx=alert?hero.x:home.x+(turn*5%7)-3;
        int ty=alert?hero.y:home.y+(turn*3%7)-3;
        int head=0,tail=1,best=start,score=int.MaxValue;
        queue[0]=first[start]=start;seen[start]=++stamp;
        while(head<tail){
            int p=queue[head++],x=hx+p%9,y=hy+p/9;
            int d=System.Math.Abs(tx-x)+System.Math.Abs(ty-y);
            int cost=run?-d:d;
            if(cost<score){score=cost;best=p;}
            if(!run&&d<= (alert?1:0))break;
            foreach(int delta in directions){
                int q=p+delta;
                if(q<0||q>=81||seen[q]==stamp||System.Math.Abs(q%9-p%9)>1)continue;
                int nx=hx+q%9,ny=hy+q/9;
                if(!Clear(m,nx,ny)||(nx==hero.x&&ny==hero.y))continue;
                first[q]=p==start?q:first[p];seen[q]=stamp;queue[tail++]=q;
            }
        }
        int hop=first[best];return new Vector2Int(hx+hop%9,hy+hop/9);
    }
 }
 public sealed partial class Game {
    sealed class Animal {
        public Vector2Int home,goal;
        public Vector2 pos,tail,cub;
        public bool right;
        public float wait,pace,tailPace,cubPace;
        public int id,nature;
    }
    readonly List<Animal> herd=new List<Animal>();
    readonly Habitat habitat=new Habitat();
    int[,] habitatMap;
    float quietUntil=-1;
    bool Sneaking=>pad?axis.sqrMagnitude<.22f:Time.unscaledTime<quietUntil;
    void WildlifeTick(){
        if(!World.Outside(data.zone))return;
        if(pad)quietUntil=axis.sqrMagnitude<.22f?Time.unscaledTime+2.25f:-1;
        else if(dx!=0||dy!=0||walking)quietUntil=-1;
        if(habitatMap!=map){
            habitatMap=map;herd.Clear();
            for(int y=1;y<MapH-1;y++)for(int x=1;x<MapW-2;x++){
                int id=WildAt(x,y,true);if(id<0)continue;
                var h=new Vector2Int(x,y);
                herd.Add(new Animal{home=h,goal=h,pos=h,tail=h,cub=h,id=id,nature=(x+y)%3,wait=(x*7+y)%13*.08f});
            }
        }
        float dt=Mathf.Min(.06f,Time.unscaledDeltaTime);
        var hero=new Vector2Int(data.x,data.y);
        foreach(var a in herd){
            if(wildRest.TryGetValue(Nest(a.home.x,a.home.y),out int until)&&until>data.worldSteps)continue;
            // Young keep catching up even while the parent waits or watches the player.
            a.tailPace=Mathf.Clamp01((a.pos-a.tail).magnitude*3);
            a.cubPace=Mathf.Clamp01((a.tail-a.cub).magnitude*3);
            a.tail=Vector2.Lerp(a.tail,a.pos,dt*3);
            a.cub=Vector2.Lerp(a.cub,a.tail,dt*3);
            a.pace=Mathf.MoveTowards(a.pace,0,dt*7);
            var cell=Vector2Int.RoundToInt(a.pos);
            bool close=Near(cell.x,cell.y);
            if(close&&(a.nature!=2||Sneaking)&&(a.pos-(Vector2)a.goal).sqrMagnitude<.0001f){if(data.x!=cell.x)a.right=data.x>cell.x;continue;}
            if((a.pos-(Vector2)a.goal).sqrMagnitude<.0001f){
                a.wait-=dt;if(a.wait>0)continue;
                int mood=Sneaking?0:a.nature;
                int turn=(int)(Time.unscaledTime*.36f)+a.home.x+3*a.home.y;
                a.goal=habitat.Next(map,a.home,cell,hero,mood,turn);
                if(a.goal==cell){a.wait=.25f;continue;}
                if(a.goal.x!=cell.x)a.right=a.goal.x>cell.x;
            }
            float speed=!Sneaking&&a.nature!=0&&(a.pos-(Vector2)hero).sqrMagnitude<17?2.65f:1.12f;
            a.pos=Vector2.MoveTowards(a.pos,a.goal,dt*speed);
            a.pace=1;
        }
    }
    void HerdRow(int row,float ox,float oy){
        if(habitatMap!=map)return;
        foreach(var a in herd){
            int x=a.home.x,y=a.home.y;
            if(row==y&&HasNest(x,y)){
                if(!hearth)hearth=Resources.Load<Texture2D>("Expedition/Hearth");
                float u=(x-ox)*38,v=(y-oy)*38;
                GUI.DrawTexture(new Rect(u,v+22,38,13),shortShadow);
                Decor(new Rect(u+2,v,34,34),5);
                DrawGlow(new Rect(u+9,v-6+3*Mathf.Sin(Time.unscaledTime*3),18,18),Art.C("ffdd88"));
            }
            bool parentRow=Mathf.RoundToInt(a.pos.y)==row;
            bool family=Family(x,y);
            if(!parentRow&&(!family||(Mathf.RoundToInt(a.tail.y)!=row&&Mathf.RoundToInt(a.cub.y)!=row)))continue;
            if(WildAt(x,y)<0)continue;
            float px=(a.pos.x-ox)*38,py=(a.pos.y-oy)*38;
            if(!family&&(px< -60||px>760))continue;
            int id=a.id;
            if(!monsters[id]&&id>=60)monsters[id]=WildArt.Texture(WildArt.Render(id,false),128);
            float t=Time.unscaledTime;
            bool close=Near(Mathf.RoundToInt(a.pos.x),row),alpha=Alpha(x,y);
            if(family)for(int j=0;j<2;j++){
                Vector2 c=j==0?a.tail:a.cub;
                if(Mathf.RoundToInt(c.y)!=row)continue;
                float pace=j==0?a.tailPace:a.cubPace;
                float lead=(j==0?a.pos.x:a.tail.x)-c.x;
                bool right=Mathf.Abs(lead)>.04f?lead>0:a.right;
                float cx=(c.x-ox)*38+(j==0?-5:21),cy=(c.y-oy)*38+18;
                GUI.DrawTexture(new Rect(cx,cy+13,21,7),shortShadow);
                GUI.DrawTextureWithTexCoords(new Rect(cx,cy-3*pace*Mathf.Abs(Mathf.Sin(t*5+j)),21,21),monsters[id],BattleUV(right));
            }
            if(!parentRow)continue;
            float size=alpha?52:38;
            GUI.DrawTexture(new Rect(px+19-size*.5f,py+25,size,12),shortShadow);
            float foot=py+33-a.pace*Mathf.Abs(Mathf.Sin(t*5+x))*3;
            var box=new Rect(px+19-size*.5f,foot-size,size,size);
            if(alpha)DrawGlow(new Rect(px-16,foot-61,70,70),Art.C("f4b65b"));
            Texture2D sprite=monsters[id];
            if(close&&detail>0){
                var motion=Night?CreatureAnimation.Motion.Breathe:CreatureAnimation.Motion.Joy;
                sprite=creatureAnimation.Frame(id,motion,CreatureAnimation.Loop(motion,t,id));
            }
            GUI.DrawTextureWithTexCoords(box,sprite,BattleUV(a.right));
            if(close)GUI.DrawTexture(new Rect(px+10,box.y-16,17,17),icons[5]);
        }
    }
 }
}
