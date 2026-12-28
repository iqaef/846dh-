using UnityEngine;
namespace Entermon {
 public static class Trail {
    public static bool Has(int bits,int id)=>(bits&(1<<id))!=0;
    public static bool Take(ref int bits,int id){
        if(Has(bits,id))return false;
        bits|=1<<id;return true;
    }
    public static void Restore(int[,] map,ref int x,ref int y){
        int w=map.GetLength(0),h=map.GetLength(1);
        x=Mathf.Clamp(x,1,w-2);y=Mathf.Clamp(y,1,h-2);
        if(World.Walkable(map[x,y]))return;
        int best=int.MaxValue,ax=x,ay=y;
        for(int j=1;j<h-1;j++)for(int i=1;i<w-1;i++){
            int d=Mathf.Abs(i-ax)+Mathf.Abs(j-ay);
            if(d<best&&World.Walkable(map[i,j])){x=i;y=j;best=d;}
        }
    }
    // First six entries are chests. The others are the wheel, trail signs and geode.
    public static readonly Vector3Int[] Points={
        new Vector3Int(4,16,5),new Vector3Int(26,4,5),new Vector3Int(4,12,6),
        new Vector3Int(27,20,6),new Vector3Int(11,4,7),new Vector3Int(7,19,7),
        new Vector3Int(7,18,6),new Vector3Int(13,5,6),new Vector3Int(15,15,6),
        new Vector3Int(28,11,6),new Vector3Int(27,18,7)
    };
    public static readonly int[] Goals={1,14,16};
    public static bool Ready(int bits,int id)=>(bits&Goals[id])==Goals[id];
 }
 public sealed partial class Game {
    bool chartOpen;
    Texture2D chart;
    static readonly string[] patrons={"Мельник","Следопыт","Геолог"};
    static readonly string[] tasks={"Принеси колесо с юго-запада Леса водопадов.","Осмотри три метки в Лесу водопадов.","Изучи жеоду на юго-востоке Эхо-пещеры."};
    static readonly string[] gifts={"+3 капсулы","+2 лекарства","+100 монет"};
    bool TrailAction(){
        foreach(var p in World.Routes)if(p.zone==data.zone&&Near(p.x,p.y)){
            if(!Story.Open(p.to,data.bossDefeated,data.northBoss)){
                message=p.to==8?"Портал требует два сюжетных осколка.":Story.Objective(data.zone);
                return true;
            }
            Travel(p.to,p.tx,p.ty);return true;
        }
        if(data.zone>=8)return EchoAction();
        if(data.zone<5)return false;
        int id=data.zone-5;
        if(id==0?Near(10,7):id==1?Near(5,4):Near(6,5)){
            bool first=Trail.Take(ref data.missions,id);
            string line=tasks[id];
            if(Trail.Has(data.paid,id))line="Спасибо за помощь!";
            else if(!first&&Trail.Ready(data.finds,id)&&Trail.Take(ref data.paid,id)){
                if(id==0)data.capsules+=3;else if(id==1)data.tonics+=2;else data.coins+=100;
                line="Готово! "+gifts[id];
            }else if(Trail.Ready(data.finds,id))line="Всё на месте! Поговори со мной ещё раз.";
            message=patrons[id]+": "+line;Persist();return true;
        }
        for(int i=0;i<Trail.Points.Length;i++){
            var p=Trail.Points[i];if(data.zone!=p.z||!Near(p.x,p.y))continue;
            if(i<6){
                if(!Trail.Take(ref data.opened,i))message="Сундук уже открыт.";
                else if(i%2==0){data.coins+=30;message="В сундуке 30 монет.";}
                else{data.tonics++;message="В сундуке лекарство.";}
            }else{
                Trail.Take(ref data.finds,i-6);
                message=i==6?"Колесо найдено. Отнесите его мельнику.":i==10?"Жеода изучена. Вернитесь к геологу.":"Метки следопыта: "+Marks+"/3";
            }
            Persist();return true;
        }
        if(VisitResident())return true;
        message="Подойдите вплотную к отметке и нажмите «Действие».";return true;
    }
    int Marks=>((data.finds>>1)&1)+((data.finds>>2)&1)+((data.finds>>3)&1);
    void DrawFind(int x,int y,float ox,float oy){
        float u=(x-ox)*38,v=(y-oy)*38;
        for(int i=0;i<Trail.Points.Length;i++){
            var p=Trail.Points[i];if(p.x!=x||p.y!=y||p.z!=data.zone)continue;
            bool done=i<6?Trail.Has(data.opened,i):Trail.Has(data.finds,i-6);
            Color gold=done?Art.C("84958f"):Art.C("ffd173");
            if(!done)DrawGlow(new Rect(u-14,v-15,66,66),new Color(1,.75f,.25f,.54f));
            GUI.DrawTexture(new Rect(u+1,v+23,37,11),shortShadow);
            if(i<6){
                Fill(new Rect(u+4,v+12,30,20),Art.C("442a26"));
                Fill(new Rect(u+6,v+15,26,14),Art.C("ad5936"));
                Fill(new Rect(u+5,v+(done?6:11),28,7),gold);
                Fill(new Rect(u+8,v+13,3,17),gold);Fill(new Rect(u+27,v+13,3,17),gold);
                Fill(new Rect(u+16,v+18,6,6),gold);
            }else if(i==6){
                for(int n=0;n<16;n++){float t=n*Mathf.PI/8;Fill(new Rect(u+16+12*Mathf.Cos(t),v+16+12*Mathf.Sin(t),6,6),gold);}
                Fill(new Rect(u+17,v+7,4,25),gold);Fill(new Rect(u+7,v+17,25,4),gold);
            }else if(i==10)GUI.DrawTexture(new Rect(u,v-8,38,46),items[4]??icons[5]);
            else{
                Fill(new Rect(u+17,v+6,5,26),Art.C("59382b"));Fill(new Rect(u+6,v+5,26,14),gold);
                Fill(new Rect(u+10,v+10,18,4),Art.C("326760"));
            }
            if(!done)GUI.DrawTexture(new Rect(u+12,v-12+2*Mathf.Sin(Time.unscaledTime*3),14,14),icons[5]);
            return;
        }
    }
    void Mill(float x,float y){
        float angle=Time.unscaledTime*(Trail.Has(data.paid,0)?1.2f:.25f);
        for(int i=0;i<32;i++){
            float t=angle+i*Mathf.PI/16,dx=Mathf.Cos(t),dy=Mathf.Sin(t);
            Fill(new Rect(x+dx*24-3,y+dy*24-3,6,6),Art.C("51362b"));
            if(i%4!=0)continue;
            for(int d=2;d<=23;d+=3)Fill(new Rect(x+dx*d-2,y+dy*d-2,4,4),Art.C("d5a261"));
            Fill(new Rect(x+dx*25-4,y+dy*25-3,8,6),Art.C("ae7242"));
        }
        Fill(new Rect(x-5,y-5,10,10),Art.C("f4d188"));
    }
    void TrailDetails(int x,int y,int k,Rect r){
        if(detail==0)return;
        float t=Time.unscaledTime;
        if(data.zone==6&&x>=20&&x<=22&&y>=1&&y<=5&&k==3){
            Fill(r,new Color(.35f,.83f,.93f,.58f));
            for(int i=0;i<6;i++){
                float d=Mathf.Repeat(t*83+i*17+x*7,38);
                Fill(new Rect(r.x+i*6,r.y+d,3,Mathf.Min(12,38-d)),new Color(.83f,1,1,.74f));
                if(y==5)DrawGlow(new Rect(r.x+i*6-12,r.y+15+4*Mathf.Sin(i+t*4),30,26),new Color(.8f,1,1,.86f));
            }
        }
        if(data.zone==4&&k==3)Fill(r,new Color(.6f,.87f,1,.38f+.1f*Mathf.Sin(x+t)));
        if(data.zone==7&&(k==22||k==13))DrawGlow(new Rect(r.x-20,r.y-20,78,78),new Color(.26f,.8f,1,.36f+.15f*Mathf.Sin(t*2+x)));
        if(k==0&&(x*7+y*13)%43==1){
            Fill(new Rect(r.x+5,r.y+18,27,8),Art.C("523e31"));Fill(new Rect(r.x+6,r.y+18,24,3),Art.C("947451"));
            Fill(new Rect(r.x+29,r.y+19,4,6),Art.C("d2ac70"));Fill(new Rect(r.x+12,r.y+15,4,5),Art.C("718349"));
        }
    }
    void RefreshChart(){
        if(chart!=null)Destroy(chart);
        chart=new Texture2D(MapW,MapH,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
        for(int y=0;y<MapH;y++)for(int x=0;x<MapW;x++){
            int k=map[x,y];
            string hex=k==3?"27648a":k==2?"214840":k==11?"273345":k==1||k==16?"d8b576":
                k==4?"4c905f":k==13?"816fac":k==12?"55edfa":k==9?"ffdb70":
                !World.Walkable(k)?"493d40":data.zone==3?"afc8cb":World.Outside(data.zone)?"72996e":"677689";
            chart.SetPixel(x,MapH-1-y,Art.C(hex));
        }
        chart.Apply(false,true);
    }
    void Pin(Rect area,int x,int y,float size,Color color){
        float u=area.x+(x+.5f)*area.width/MapW,v=area.y+(y+.5f)*area.height/MapH;
        Fill(new Rect(u-size/2-1,v-size/2-1,size+2,size+2),Art.C("132133"));
        Fill(new Rect(u-size/2,v-size/2,size,size),color);
    }
    void PaintChart(Rect r,bool big){
        GUI.DrawTexture(r,chart);
        for(int x=0;x<MapW;x++)for(int y=0;y<MapH;y++){
            int k=map[x,y];
            if(data.zone>=8&&(k==7||k==9||k==14)&&EchoPin(x,y)){
                Pin(r,x,y,big?13:6,Art.C("ff80b8"));continue;
            }
            if(k==12||k==5||k==9||k==14||k==6||k==8)
                Pin(r,x,y,big?10:4,Art.C(k==12||k==5?"55edfa":k==9?"ffdb70":k==6?"9ef697":k==8?"f2a779":"fc8ac2"));
        }
        for(int i=0;i<Trail.Points.Length;i++){
            var p=Trail.Points[i];if(p.z!=data.zone)continue;
            if(i<6){if(!Trail.Has(data.opened,i))Pin(r,p.x,p.y,big?8:3,Art.C("b3bdc7"));}
            else if(Trail.Has(data.missions,i==6?0:i==10?2:1)&&!Trail.Has(data.finds,i-6))
                Pin(r,p.x,p.y,big?10:4,Art.C("fc8ac2"));
        }
        for(int m=0;m<3;m++)if(Pack.Available(data.zone,m,data.worldSteps)){
            var site=Workshop.Site(data.zone,m);
            Pin(r,site.x,site.y,big?8:4,Art.C(mineralColors[m]));
        }
        if(World.Outside(data.zone))Pin(r,Resident.x,Resident.y,big?12:5,Art.C("ffdb70"));
        RoutePins(r,big);Pin(r,data.x,data.y,big?15:7,Color.white);
        Pin(r,data.x,data.y,big?8:3,Art.C("ef514d"));
    }
    bool ChartUI(){
        if(!chartOpen){
            float corner=data.x-cameraOrigin.x>14&&data.y-cameraOrigin.y<3?510:815;
            Rect small=new Rect(corner,10,133,89);
            Fill(small,Art.C("152736"));PaintChart(new Rect(corner+4,14,125,81),false);
            foreach(var gate in World.Routes)if(gate.zone==data.zone&&Near(gate.x,gate.y)){
                Panel(new Rect(304,450,387,43));Text(320,457,360,31,"Действие  ›  "+World.Region(gate.to,0));break;
            }
            if(GUI.Button(small,GUIContent.none,GUIStyle.none)){CancelWalk();chartOpen=true;dx=dy=0;}
            return chartOpen;
        }
        Panel(new Rect(14,50,932,476));
        if(World.Outside(data.zone))Text(42,91,525,29,ResidentName+"  •  "+(Night?(Almanac.CanClaim(data.worldSteps,data.lastLantern)?"Ночной дозор · найдите огни":"Дозор завершён"):"Ночной дозор с 18 до 6 часов"));
        float unit=Mathf.Min(514f/MapW,326f/MapH);
        Rect area=new Rect(299-unit*MapW/2,287-unit*MapH/2,unit*MapW,unit*MapH);
        PaintChart(area,true);ChartTravel(area);TrackChart();
        if(data.zone>=8){
            int a=data.zone-8;
            Text(592,67,326,135,Story.Objective(data.zone));
            Text(592,205,326,115,EchoStory.Errands[a]+"\n"+(Trail.Has(Story.paid,a)?"Завершено":Trail.Has(Story.accepted,a)?"Собрано "+Story.Pieces(a)+"/2 • "+EchoStory.Patrons[a]:EchoStory.Patrons[a]+" ждёт на западе."));
        }else{
        Text(592,67,326,34,"ПОЛЕВОЙ ЖУРНАЛ");
        for(int i=0;i<3;i++){
            string note=Trail.Has(data.paid,i)?"Награда получена":!Trail.Has(data.missions,i)?"Найти • "+World.Region(i+5,0):
                Trail.Ready(data.finds,i)?"Вернуться за наградой":i==1?"Найдено меток: "+Marks+"/3":tasks[i];
            Text(592,105+73*i,325,72,patrons[i]+"  /  "+gifts[i]+"\n"+note);
        }
        }
        string[] labels={"Выход","Житель","Цель","Сундук","Лечение","Лавка"};
        string[] hues={"55edfa","ffdb70","fc8ac2","b3bdc7","9ef697","f2a779"};
        for(int i=0;i<6;i++){
            int u=594+153*(i%2),v=334+31*(i/2);
            Fill(new Rect(u,v+8,12,12),Art.C(hues[i]));Text(u+19,v,130,30,labels[i]);
        }
        for(int i=0;i<3;i++){
            int left=592+i*108;
            Fill(new Rect(left,433,10,10),Art.C(mineralColors[i]));
            Text(left+14,424,96,26,Workshop.Materials[i]);
        }
        if(Btn(746,454,166,52,"Закрыть")||(Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Escape)){CancelWalk();chartOpen=false;}
        return true;
    }
 }
}
