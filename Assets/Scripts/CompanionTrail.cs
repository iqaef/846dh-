using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    float TravelSpeed=>Mounted?5.2f:3.6f;
    float stepDistance=1;
    float StepSeconds=>stepDistance/TravelSpeed;
    float StepProgress=>Mathf.Clamp01((Time.unscaledTime-moveAt)/StepSeconds);

    // Keep a short, distance-sampled trail so a follower turns at the same corner.
    readonly Vector2[] pawTrail=new Vector2[32];
    int pawHead,pawCount;
    int[,] pawMap;
    Vector2 follower,lastLeader;
    float pawPhase,lastPawMove=-10,lastTravel=-10;
    bool petRight,mountRight;
    void FollowLeader(Vector2 leader){
        float dt=Mathf.Min(.08f,Time.unscaledDeltaTime);
        Vector2 change=leader-lastLeader;
        if(pawMap!=map||change.sqrMagnitude>4.1f){
            pawMap=map;pawCount=1;pawHead=0;pawTrail[0]=lastLeader=leader;
            mountRight=petRight=facing!=2;
            int side=petRight?-1:1;
            if(!World.Walkable(map[data.x+side,data.y]))side=-side;
            follower=leader+new Vector2(side*(World.Walkable(map[data.x+side,data.y])?.82f:.49f),.1f);
            petRight=side<0;lastTravel=Time.unscaledTime;lastPawMove=-10;
            return;
        }
        lastLeader=leader;
        if(change.sqrMagnitude>.000001f){
            lastTravel=Time.unscaledTime;
            if(Mathf.Abs(change.x)>.001f)mountRight=change.x>0;
        }
        if((leader-pawTrail[pawHead]).sqrMagnitude>=.0025f){
            pawHead=(pawHead+1)%pawTrail.Length;pawTrail[pawHead]=leader;
            pawCount=Mathf.Min(pawCount+1,pawTrail.Length);
        }
        float gap=.93f;
        Vector2 target=leader;
        for(int i=0;i<pawCount;i++){
            Vector2 point=pawTrail[(pawHead-i+pawTrail.Length)%pawTrail.Length];
            float length=(point-target).magnitude;
            if(length>=gap){target=Vector2.Lerp(target,point,gap/length);gap=0;break;}
            gap-=length;target=point;
        }
        if(gap>0)target+=Vector2.ClampMagnitude(follower-target,gap);
        Vector2 behind=target-leader;
        if(behind.sqrMagnitude<.49f){
            // Pass around the player's feet during a reversal.
            target.y+=.63f*(1-behind.magnitude/.7f);
        }
        Vector2 next=Vector2.MoveTowards(follower,target,dt*TravelSpeed*1.35f);
        Vector2 delta=next-follower;
        if(delta.sqrMagnitude>.000001f){
            lastPawMove=Time.unscaledTime;pawPhase=Mathf.Repeat(pawPhase+delta.magnitude,1);
        }
        if(Mathf.Abs(delta.x)>.002f)petRight=delta.x>0;
        else if(Mathf.Abs(leader.x-next.x)>.15f)petRight=leader.x>next.x;
        follower=next;
    }
    void DrawFollower(float ox,float oy){
        float px=(follower.x-ox)*38+19,py=(follower.y-oy)*38+33;
        float hop=Time.unscaledTime-lastPawMove<.09f?Mathf.Sin(pawPhase*Mathf.PI)*4:0;
        GUI.DrawTexture(new Rect(px-15,py-5,30,10),shortShadow);
        DrawFacing(new Rect(px-16,py-30-hop,32,32),Companion(),petRight);
    }
 }
}
