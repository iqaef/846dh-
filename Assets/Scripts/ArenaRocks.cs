using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    void ArenaRocks(float beat){
        if(beat>=.58f&&animAt>=0&&lastSkill)fractures|=animSide==1?2:1;
        if(detail==0)return;
        for(int side=0;side<2;side++){
            float x=side==0?92:866;
            bool broken=(fractures&(1<<side))!=0;
            Color baseTint=Art.C(weather==2?"b1deeb":weather==1?"406275":"846451");
            for(int j=0;j<6;j++){
                float h=broken?4+j%3:14+(j*17)%30;
                float px=x+12*j-32,py=342-h+Mathf.Sin(j*7)*4;
                Fill(new Rect(px,py,11,h),baseTint);
                Fill(new Rect(px,py,11,3),Color.Lerp(baseTint,Color.white,.45f));
            }
        }
        if(beat<=0||beat>=1||!lastSkill)return;
        float dest=animSide==1?748:217;
        Color tint=Visuals.ElementColor(effectElement);
        if(ultimate){
            int id=animSide==1?Ally.SpeciesId:enemy.SpeciesId;
            float q=Mathf.SmoothStep(0,1,beat);
            for(int i=0;i<16;i++){
                float a=i*Mathf.PI/8+q*(3+id%5);
                float radius=(24+96*Mathf.Abs(beat-.55f)*2)*(1+.3f*Mathf.Cos((3+id%6)*a));
                float x=Mathf.Lerp(965-dest,dest,Mathf.Clamp01(q*1.6f))+radius*Mathf.Cos(a);
                float y=225+radius*.65f*Mathf.Sin(a);
                tint.a=Mathf.Sin(beat*Mathf.PI);
                DrawGlow(new Rect(x-22,y-22,44,44),tint);
            }
        }
        if(beat<.58f)return;
        float p=(beat-.58f)/.42f;
        for(int i=0;i<18;i++){
            float x=(animSide==1?866:92)+p*(i*53%210-105);
            float y=329-4*p*(1-p)*(32+i*13%76);
            Fill(new Rect(x,y,7,5),i%2==0?tint:Art.C("baa489"));
        }
    }
 }
}
