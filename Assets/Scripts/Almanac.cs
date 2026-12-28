using UnityEngine;
namespace Entermon {
 public static class Almanac {
    public static int Weather(int zone,int steps){
        int t=(steps+zone*17)%160;
        if(!World.Outside(zone))return 0;
        if(zone==3)return t<95?2:0;
        return t>=90&&t<137?1:0;
    }
    static readonly Vector2Int[][] stops={
        new[]{new Vector2Int(4,6),new Vector2Int(6,9),new Vector2Int(13,6),new Vector2Int(5,5)},
        new[]{new Vector2Int(4,6),new Vector2Int(7,10),new Vector2Int(13,9),new Vector2Int(6,5)},
        new[]{new Vector2Int(7,6),new Vector2Int(13,8),new Vector2Int(20,8),new Vector2Int(9,11)},
        new[]{new Vector2Int(8,3),new Vector2Int(10,9),new Vector2Int(9,11),new Vector2Int(7,7)},
        new[]{new Vector2Int(8,6),new Vector2Int(10,11),new Vector2Int(20,11),new Vector2Int(22,18)}
    };
    public static Vector2Int Position(int zone,int steps)=>stops[zone==0?0:zone==3?1:zone==5?2:zone==8?4:3][steps%240/60];
    public static int NightId(int steps)=>steps/240+1;
    public static bool CanClaim(int steps,int claimed)=>steps%240>=120&&claimed<NightId(steps);
 }
 public sealed partial class Game {
    string SkyName=>Storm?"Звёздная буря":!World.Outside(data.zone)?"Под крышей":weather==1?"Дождь":weather==2?"Снег":Night?"Луна":"Ясно";
    string ClockLabel=>(((data.worldSteps%240)/10+6)%24).ToString("00")+":"+((data.worldSteps%10)*6).ToString("00");
    Vector2Int Resident=>Almanac.Position(data.zone,data.worldSteps);
    string ResidentName=>data.zone==8?"Лоцман Юн":data.zone==0?"Лада":data.zone==3?"Северин":data.zone==5?"Ян":"Ива";
    bool VisitResident(){
        if(!World.Outside(data.zone)||!Near(Resident.x,Resident.y))return false;
        string line;
        if(Almanac.CanClaim(data.worldSteps,data.lastLantern)){
            data.lastLantern=Almanac.NightId(data.worldSteps);
            if(data.zone==3||data.zone==6){data.tonics++;line="Спасибо за помощь в дозоре! Держи лекарство.";}
            else{data.capsules+=2;line="Ночные огни зажжены! Держи две капсулы.";}
            Persist();
        }else if(Night)line="Дозор окончен. Следующая смена завтра после 18 часов.";
        else if(weather==1)line="Под дождём вода бьёт сильнее, а огонь слабеет.";
        else if(weather==2)line="Снег усиливает ледяные атаки. Береги отряд!";
        else line=data.zone==8?"Вода уходит, когда маяк гаснет. За порталом на юго-востоке спрятан архив.":data.zone==0?"За оградой на западе тропа к мельнице. После шести ищи мой фонарь.":
            data.zone==3?"Когда пойдёт снег, бери с собой ледяного спутника.":
            data.zone==5?"За мостом на юго-востоке начинается Лес водопадов.":"За водопадом на северо-востоке есть проход в пещеру.";
        message=ResidentName+": "+line;conversation=true;dx=dy=0;return true;
    }
    void DrawResident(float ox,float oy){
        Vector2Int p=Resident;
        float x=(p.x-ox)*38,y=(p.y-oy)*38;
        if(x< -45||x>750||y< -30||y>527)return;
        float t=Time.unscaledTime;
        Color old=GUI.color;
        if(data.x==p.x&&data.y==p.y)GUI.color=new Color(1,1,1,.38f);
        GUI.DrawTexture(new Rect(x-3,y+22,43,14),shortShadow);
        GUI.DrawTexture(new Rect(x-3,y-23+Mathf.Sin(t*2)*2,45,59),regionProps[ArtZone,9,(data.zone+1)%4]??props[0,9,0],ScaleMode.ScaleToFit);
        GUI.color=old;
        if(Night)DrawGlow(new Rect(x-26,y-47,94,94),new Color(1,.68f,.24f,.68f+.11f*Mathf.Sin(t*4)));
        GUI.DrawTexture(new Rect(x+9,y-42+Mathf.Sin(t*3)*2,20,20),icons[Almanac.CanClaim(data.worldSteps,data.lastLantern)?4:5]);
    }
    void LivingLight(){
        if(!World.Outside(data.zone))return;
        int clock=data.worldSteps%240;
        float twilight=Mathf.Clamp01(1-Mathf.Min(Mathf.Abs(clock-120),Mathf.Min(clock,240-clock))/24f);
        GUI.BeginGroup(new Rect(20,50,722,456));
        float t=Time.unscaledTime;
        if(weather!=0)Fill(new Rect(0,0,722,456),new Color(.12f,.25f,.42f,.14f));
        if(twilight>0)Fill(new Rect(0,0,722,456),new Color(1,.44f,.14f,twilight*.16f));
        if(detail>0){
            if(Storm)for(int i=0;i<detail*9;i++){
                float x=Mathf.Repeat(i*153-t*79,722),y=Mathf.Repeat(i*83+t*133,456);
                DrawGlow(new Rect(x-14,y-14,28,28),new Color(.44f,.67f,1,.69f));
                Fill(new Rect(x,y,3,3),Color.white);
            }
            if(!Night&&weather==0){
                for(int i=0;i<4;i++){
                    float x=Mathf.Repeat(i*295+t*9-cameraOrigin.x*14,1150)-330;
                    DrawGlow(new Rect(x,-225,470,610),new Color(1,.84f,.52f,.09f+twilight*.12f));
                }
            }
            if(weather==1){
                for(int i=0;i<detail*6;i++){
                    float p=Mathf.Repeat(t*1.6f+i*.39f,1);
                    float x=(i*127)%702,y=(i*179)%443;
                    Fill(new Rect(x-7*p,y,14*p,1),new Color(.7f,.89f,1,.6f*(1-p)));
                    Fill(new Rect(x-3*p,y-4*p,2,2),new Color(.9f,.95f,1,.5f*(1-p)));
                }
            }
            if(Night&&Almanac.CanClaim(data.worldSteps,data.lastLantern)){
                for(int i=0;i<10;i++){
                    float a=t*.8f+i*2.4f;
                    float x=(Resident.x-cameraOrigin.x)*38+12+Mathf.Sin(a)*(33+i*3);
                    float y=(Resident.y-cameraOrigin.y)*38-4+Mathf.Cos(a*2)*22;
                    DrawGlow(new Rect(x,y,16,16),new Color(1,.86f,.27f,.8f));
                }
            }
        }
        GUI.EndGroup();
    }
    void ArenaWeather(){
        if(detail==0||!World.Outside(data.zone))return;
        GUI.BeginGroup(new Rect(0,0,960,365));
        if(Night)Fill(new Rect(0,0,960,365),new Color(.03f,.06f,.23f,.22f));
        if(weather!=0){
            bool snow=weather==2;
            for(int i=0;i<detail*15;i++){
                float t=Time.unscaledTime;
                float x=Mathf.Repeat(i*113+t*(snow?12:65),960),y=Mathf.Repeat(i*73+t*(snow?37:267),365);
                GUI.DrawTexture(new Rect(x,y,snow?7:9,snow?7:16),weatherSprites[snow?1:0]);
            }
        }
        GUI.EndGroup();
    }
 }
}
