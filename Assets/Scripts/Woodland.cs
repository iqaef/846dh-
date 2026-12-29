using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    Texture2D woodland;
    static readonly int[] treeRows={0,334,630,939,1254};
    void GroveSprite(int index,Rect r,bool flip=false){
        if(!woodland)woodland=Resources.Load<Texture2D>("Expedition/Woodland");
        if(!woodland)return;
        int row=index/4;
        float start=treeRows[row]/1254f,end=treeRows[row+1]/1254f;
        GUI.DrawTextureWithTexCoords(r,woodland,new Rect((index%4+(flip?1:0))*.25f+(flip?-.002f:.002f),1-end+.002f,flip?-.246f:.246f,end-start-.004f));
    }
    void VillageFriend(float x,float y,int who){
        float lift=detail>0?1.2f*Mathf.Sin(Time.unscaledTime*2+who):0;
        bool left=data.x-cameraOrigin.x<x/38;
        GroveSprite(who,new Rect(x-3,y-14+lift,44,48-lift),left);
    }
    void Underbrush(int x,int y,float px,float py,bool touched,bool front){
        int hash=(x*41+y*137+x*y*7);
        px+=(hash%11)-5;
        py+=(hash/11%7)-3;
        float wind=detail==0?0:Mathf.Sin(Time.unscaledTime*2.7f+x*.6f+y)*1.8f;
        if(!front){
            GUI.DrawTexture(new Rect(px-4,py+18,47,19),shortShadow);
            float h=touched?19:34+hash%12;
            if(detail>0&&!touched)GroveSprite(hash%2==0?4:6,new Rect(px-10-wind,py-2,34,32),true);
            GroveSprite(4+hash%4,new Rect(px-6+wind,py+33-h,50,h),hash%3==0);
        }else{
            float h=touched?10:17+hash%6;
            GroveSprite(hash%7==0?5:hash%3==0?6:4,new Rect(px+hash%9+wind*.55f,py+39-h,32,h),hash%2==0);
        }
    }
    void RimGarden(){
        if(detail==0)return;
        float t=Time.unscaledTime;
        int stage=ArenaIndex();
        bool mineral=stage==6||stage==7||stage==4||stage==5||stage==8;
        GUI.BeginGroup(new Rect(0,0,960,365));
        for(int i=0;i<2;i++){
            bool right=i==1;
            float offset=2*Mathf.Sin(t*1.7f+i);
            GroveSprite(mineral?14:right?15:12,new Rect(right?875:-22,306+offset,107,94),right);
            GroveSprite(mineral?9:13,new Rect(right?813:43,335-offset,111,72),right);
            GroveSprite(mineral?8:6,new Rect(right?755:120,351+offset,87,46),right);
        }
        GUI.EndGroup();
    }
    void DuelPanel(Creature c,bool ally){
        int x=ally?14:624;
        Ribbon(new Rect(x,12,322,78));
        int left=ally?x+76:x+12;
        BattlePortrait(c,new Rect(ally?x+9:x+255,22,57,57),ally);
        string name=(!ally&&arenaStage>=0?League.Leaders[arenaStage]+" · ":!ally&&bossBattle?"Страж · ":"")+c.DisplayName;
        ScriptLine(new Rect(left,15,175,25),name,18,"fff0cd",true);
        ScriptLine(new Rect(left+176,15,58,25),"Ур. "+c.Level,14,"efd496",true,true);
        float shown=ally?displayAllyHP:displayEnemyHP;
        int hp=VisibleHP(ally);
        Bar(left,43,229,shown/c.MaxHP,Art.C(ally?"65ebac":"ff9866"));
        ScriptLine(new Rect(left,56,110,26),hp+" / "+c.MaxHP+" HP",14,"edfaff",true);
        for(int j=0;j<10;j++)Fill(new Rect(left+112+j*12,65,9,8),Art.C(j<c.Energy?"77ddff":"345063"));
    }
 }
}
