using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    bool raid;
    readonly System.Collections.Generic.Dictionary<int,int> wildRest=new System.Collections.Generic.Dictionary<int,int>();
    int Nest(int x,int y)=>data.zone*65536+y*256+x;
    int WildAt(int x,int y){
        if(!World.Outside(data.zone)||x<1||y<1||x>=MapW-2||y>=MapH-1)return -1;
        bool grass=map[x,y]==4&&(x*7+y*13)%5==1;
        bool meadow=map[x,y]==0&&(x*47+y*31)%43==1;
        if((!grass&&!meadow)||!World.Walkable(map[x+1,y]))return -1;
        if(wildRest.TryGetValue(Nest(x,y),out var until)&&data.worldSteps<until)return -1;
        return World.Roamer(data.zone,x,y);
    }
    int RangeX(int x,int y){
        int n=1;
        while(n<4&&x+n+1<MapW-1&&World.Walkable(map[x+n+1,y])&&map[x+n+1,y]!=World.Bridge)n++;
        return n;
    }
    float Pace(int x,int y){
        int n=RangeX(x,y);
        float t=Time.unscaledTime;
        float phase=t*(1.15f+(x*13+y*7)%7*.14f)/n+x*3+y*2;
        float patrol=Mathf.SmoothStep(0,n,Mathf.Clamp01(.5f+.64f*Mathf.Sin(phase)));
        float distance=Mathf.Abs(data.x-x-patrol)+Mathf.Abs(data.y-y);
        if(distance<5){
            int nature=(x+y)%3;
            float target=nature==1?Mathf.Clamp(data.x-x,0,n):data.x<x+n*.5f?n:0;
            if(nature!=0)patrol=Mathf.Lerp(patrol,target,Mathf.SmoothStep(0,1,(5-distance)/3));
        }
        return patrol;
    }
    Vector2Int Guest=>Almanac.Position(data.zone,data.worldSteps+120);
    bool VisitGuest(){
        if(!World.Outside(data.zone)||!Near(Guest.x,Guest.y))return false;
        OpenJourney(5);return true;
    }
    void DrawGuest(float ox,float oy){
        float x=(Guest.x-ox)*38,y=(Guest.y-oy)*38;
        if(x< -50||x>730||y< -40||y>500)return;
        GUI.DrawTexture(new Rect(x-3,y+22,43,14),shortShadow);
        GUI.DrawTexture(new Rect(x-3,y-20,44,56),regionProps[ArtZone,9,(data.zone+3)%4]??props[0,9,1],ScaleMode.ScaleToFit);
        GUI.DrawTexture(new Rect(x+10,y-39+2*Mathf.Sin(Time.unscaledTime*3),19,19),icons[5]);
    }
    void Roam(int x,int y,Rect r){
        int id=WildAt(x,y);if(id<0)return;
        float offset=Pace(x,y),px=r.x+38*offset;
        if(px< -42||px>730)return;
        float t=Time.unscaledTime;
        bool close=Near(x+Mathf.RoundToInt(offset),y);
        float hop=close?0:Mathf.Abs(Mathf.Sin(t*(3+id%3)+x))*(id%3==0?6:2);
        float py=r.y-5-hop;
        GUI.DrawTexture(new Rect(px,r.y+25,36,11),shortShadow);
        if(close)GUI.DrawTexture(new Rect(px+10,py-15,17,17),icons[5]);
        if(!monsters[id]&&id>=60)monsters[id]=WildArt.Texture(WildArt.Render(id,false),128);
        if(Family(x,y)){
            if(HasNest(x,y)){
                if(!hearth)hearth=Resources.Load<Texture2D>("Expedition/Hearth");
                Decor(new Rect(r.x,r.y+8,28,28),5);
            }
            for(int j=1;j<=2;j++){
                float child=r.x+38*Mathf.Clamp(offset+(offset<RangeX(x,y)*.5f?1:-1)*j*.44f,0,RangeX(x,y));
                GUI.DrawTexture(new Rect(child,py+13+4*j+3*Mathf.Sin(t*5+j),22,22),monsters[id]);
            }
        }
        if(Alpha(x,y)){px-=7;py-=14;DrawGlow(new Rect(px-10,py-10,72,72),Art.C("f4b65b"));}
        float size=Alpha(x,y)?52:38;
        if(close&&detail>0){
            var motion=Night?CreatureAnimation.Motion.Breathe:CreatureAnimation.Motion.Joy;
            GUI.DrawTexture(new Rect(px-2,py-4,size+4,size+4),creatureAnimation.Frame(id,motion,CreatureAnimation.Loop(motion,t,id)));
        }else GUI.DrawTexture(new Rect(px,py,size,size),monsters[id]);
    }
    bool Meet(bool previewOnly=false){
        for(int y=data.y-1;y<=data.y+1;y++)for(int x=data.x-5;x<=data.x+1;x++){
            int id=WildAt(x,y);if(id<0||!Near(x+Mathf.RoundToInt(Pace(x,y)),y))continue;
            if(previewOnly)return true;
            wildRest[Nest(x,y)]=data.worldSteps+24;
            var c=World.Encounter(data.zone,x,Night);c.SpeciesId=id;if(Alpha(x,y)){c.Level+=3;c.lineage=6;}c.Heal();Observe(c,false);if(Alpha(x,y))observation="Альфа стаи · усиленное здоровье. Сделайте зарисовку.";return true;
        }
        return false;
    }
    void RaidResult(bool win){
        raid=false;mode=Mode.Explore;audioSystem.SetBattle(false);
        if(win){
            J.raidDay=Almanac.NightId(data.worldSteps);data.wins++;data.coins+=120;Pack.dust+=4;
            message="Буря отступила. Награда — 120 монет и 4 искры.";
        }else{HealTeam();message="Дозорные вывели отряд из бури.";}
        Persist();
    }
    void WildPage(){
        int z=data.zone,step=data.worldSteps,bit=1<<z;
        var p=Journey.Cache(map,z);
        if(cavePos>0){Grotto(bit);return;}
        bool shore=Journey.Shore(map,data.x,data.y);
        Note(region+"   •   "+ClockLabel+"   •   "+SkyName+"   •   "+data.x+", "+data.y);
        bool found=(J.caches&bit)!=0;
        Text(64,177,422,56,found?"Тайник уже открыт":("След ведёт "+(p.x>=data.x?"на восток ":"на запад ")+Mathf.Abs(p.x-data.x)+", "+(p.y>=data.y?"на юг ":"на север ")+Mathf.Abs(p.y-data.y)));
        if(Btn(64,238,394,55,found?"Войти в потайный грот":"Раскопать тайник")){
            if(!Near(p.x,p.y))notice="Подойдите к отметке "+p.x+", "+p.y+".";
            else if(!found)Uncover(bit);
            else{cavePos=1;notice="Доберитесь до сундука. Чёрные камни непроходимы.";}
        }
        if(found)Text(64,302,395,42,"Вход: "+p.x+", "+p.y);else Text(64,302,395,42,"Координаты: "+p.x+", "+p.y);
        if(cast<0){
            Text(493,177,400,55,shore?"Клёв у берега. Рыбы поймано: "+J.fish:"Для рыбалки встаньте у воды.");
            if(Btn(492,238,402,55,"Забросить удочку")){
                if(!shore)notice="Нужна соседняя клетка воды.";
                else if(step<J.castAfter)notice="Пройдите ещё "+(J.castAfter-step)+" шагов.";
                else{cast=Time.unscaledTime;notice="Нажмите «Подсечь», когда поплавок окажется на зелёной полосе.";}
            }
        }else{
            float f=Mathf.PingPong((Time.unscaledTime-cast)*.85f,1);
            Fill(new Rect(493,192,400,21),Art.C("265169"));Fill(new Rect(733,192,80,21),Art.C("79cf75"));
            Fill(new Rect(490+400*f,186,6,33),Color.white);
            if(Btn(492,238,402,55,"Подсечь")){
                cast=-1;J.castAfter=step+4;
                if(f>=.6f&&f<=.8f){J.fish++;data.coins+=12;data.tonics++;SaveNote("Улов обменян на лекарство и 12 монет.");}
                else SaveNote("Леска ослабла. Попробуйте через четыре шага.");
            }
        }
        if(World.Outside(z))ScriptLine(new Rect(490,300,410,52),ResidentName+" сейчас у "+Resident.x+", "+Resident.y+". Следующая остановка через "+(60-step%60)+" шагов.",17,"f8ebcd");
        if(Btn(63,362,830,61,Storm?"Принять вызов • "+Rules.Dex[90+step/240%30].Name:"Звёздная буря на улице с 23:12 до 02:48")){
            if(!Storm)notice="Ищите звёздную бурю ночью на открытом воздухе.";
            else if(J.raidDay==Almanac.NightId(step))notice="Сегодня страж уже повержен.";
            else{raid=true;BeginBattle(new Creature(90+step/240%30,Mathf.Min(50,Ally.Level+2)),true);message="Страж звёздной бури вышел на охоту!";}
        }
    }
    static readonly string[] tunnels={"...#...","##.#.#.","...#.#.","..##.#.",".....#."};
    bool Wall(int x,int y){
        int n=data.zone%4;
        if(n==1)return y==1&&x!=5||y==3&&x!=1;
        if(n==2)return x==1&&y!=3||x==3&&y!=0||x==5&&y!=2;
        if(n==3)return y==1&&x!=0||y==3&&x!=6;
        return tunnels[y][x]=='#';
    }
    void Grotto(int bit){
        Note("Подземный ход   •   "+region);
        int x=(cavePos-1)%7,y=(cavePos-1)/7;
        for(int j=0;j<5;j++)for(int i=0;i<7;i++){
            int u=89+i*51,v=174+j*51;
            Fill(new Rect(u,v,49,49),Art.C(Wall(i,j)?"141427":"564e75"));
            if(i==6&&j==4&&(J.caves&bit)==0)Decor(new Rect(u,v,49,49),7);
            if(x==i&&y==j)GUI.DrawTexture(new Rect(u,v,49,49),HeroPose(0,0));
        }
        if(Btn(633,200,76,62,"▲"))y--;if(Btn(633,332,76,62,"▼"))y++;
        if(Btn(553,266,76,62,"◀"))x--;if(Btn(713,266,76,62,"▶"))x++;
        if(x<0||x>6||y<0||y>4||Wall(x,y))return;
        cavePos=1+y*7+x;
        if(x==6&&y==4&&(J.caves&bit)==0){J.caves|=bit;data.capsules+=4;Pack.ore+=3;SaveNote("В сундуке 4 капсулы и 3 куска руды.");}
    }
 }
}
