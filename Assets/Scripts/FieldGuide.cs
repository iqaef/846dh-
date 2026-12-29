using UnityEngine;
using Motion=Entermon.CreatureAnimation.Motion;
namespace Entermon {
 public sealed partial class Game {
    readonly Texture2D[][] faces=new Texture2D[3][];
    Texture2D[] traveller;
    int preview;
    bool conversation;
    void Dialogue(){
        Fill(new Rect(0,48,960,492),new Color(.025f,.04f,.09f,.42f));
        Panel(new Rect(43,301,874,199));
        GUI.DrawTexture(new Rect(63,330+2*Mathf.Sin(Time.unscaledTime*5),116,128),HeroPose(3,(int)(Time.unscaledTime*3)%2==0?0:1),ScaleMode.ScaleToFit);
        int separator=message.IndexOf(':');
        string speaker=separator>0?message.Substring(0,separator):"Экспедиция";
        GUI.Label(new Rect(193,316,486,44),speaker,title);
        Text(200,361,672,67,separator>0?message.Substring(separator+1).Trim():message);
        if(Btn(647,431,243,52,"Продолжить")){
            conversation=false;talkUntil=0;dx=dy=0;
        }
    }
    float braceStart,previewStart,braceUntil,drinkUntil,talkUntil,holdStart,winUntil;
    float pageTime;
    Mode lastPage;
    bool lastHome;
    Texture2D Face(int id){
        if(id>=60){
            if(!newFaces[id-60])newFaces[id-60]=WildArt.Texture(WildArt.Render(id,false,true),96);
            return newFaces[id-60];
        }
        int page=id/20;
        if(faces[page]==null)faces[page]=Expedition.Sheet("Face"+page,5,4,96);
        return faces[page][id%20]??monsters[id];
    }
    void Portrait(int id,Rect r,bool rare=false){
        Fill(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),rare?Art.C("ffd664"):Visuals.ElementColor(Rules.Dex[id].Type));
        GUI.DrawTexture(r,VariantFace(id,rare));
    }
    void Page(){
        if(mode!=lastPage||home!=lastHome){
            pageTime=Time.unscaledTime;lastPage=mode;lastHome=home;
        }
        float p=Mathf.Clamp01((Time.unscaledTime-pageTime)*6);
        if(mode==Mode.Pair||mode==Mode.Crossing||mode==Mode.Album||mode==Mode.Observation||mode==Mode.Battle||mode==Mode.Explore||home||Celebrating)return;
        if(mode!=Mode.Starter&&mode!=Mode.Entry&&mode!=Mode.Catalog){
            SkyStage(new Rect(0,48,960,492),mode==Mode.Shop?0:2);
            Fill(new Rect(0,48,960,492),new Color(.025f,.055f,.1f,.68f));
            Panel(new Rect(18,55,924,470));
        }
        if(Event.current.type==EventType.Repaint&&p<1)
            GUI.matrix=GUI.matrix*Matrix4x4.Translate(new Vector3(0,8*(1-p)*(1-p),0));
    }
    void Emote(Motion m,Rect box,int id){
        float t=Time.unscaledTime;
        if(m==Motion.Sleep){
            for(int i=0;i<3;i++){
                float h=Mathf.Repeat(t*.6f+i/3f,1);
                Text(box.x+box.width*.18f+h*23,box.y+box.height*.32f-h*53,36,26,"Z");
            }
        }else if(m==Motion.Stun||m==Motion.Joy||m==Motion.Victory){
            for(int i=0;i<3;i++){
                float angle=t*4+i*2.0944f;
                GUI.DrawTexture(new Rect(box.center.x+Mathf.Cos(angle)*box.width*.23f-10,
                    box.y+9+12*Mathf.Sin(angle),21,21),icons[m==Motion.Stun?5:0]);
            }
        }else if(m==Motion.Guard){
            for(int i=0;i<10;i++){
                float angle=(i-4.5f)*.24f;
                DrawGlow(new Rect(box.center.x-box.width*.43f*Mathf.Cos(angle)-20,
                    box.center.y+box.height*.49f*Mathf.Sin(angle)-20,40,40),new Color(.25f,.91f,1,.75f));
            }
        }else if(m==Motion.Skill||m==Motion.Evolve){
            for(int i=0;i<8;i++){
                float angle=t*3+i*Mathf.PI/4;
                GUI.DrawTexture(new Rect(box.center.x+box.width*.45f*Mathf.Cos(angle)-11,
                    box.center.y+box.height*.43f*Mathf.Sin(angle)-11,22,22),particles[(int)Rules.Dex[id].Type,i%2]);
            }
        }
    }
    void OpenEntry(int id){
        selectedEntry=id;rarePreview=Sparkle(id);preview=0;previewStart=Time.unscaledTime;mode=Mode.Entry;
    }
    Texture2D HeroPose(int direction,int pose){
        if(traveller==null)Dress();
        return traveller[direction*6+pose]??heroes[direction,pose%3];
    }
    void Traveller(Vector2 pos,float ox,float oy,int step){
        float t=Time.unscaledTime;
        bool moving=step!=0;
        bool running=moving&&(dx!=0||dy!=0)&&t-holdStart>.44f;
        float p=(t-moveAt)/.13f;
        int pose=moving?(running&&p<.52f?3:p<.76f?step:0):0;
        float rise=moving?Mathf.Sin(p*Mathf.PI)*(running?4:2):Mathf.Round(Mathf.Sin(t*3));
        if(!moving&&talkUntil>t)pose=talkUntil-t>.28f?4:5;
        float x=(pos.x-ox)*38-7,y=(pos.y-oy)*38-14-rise;
        if(Mounted){GUI.DrawTexture(new Rect(x-7,y-1,66,66),Companion());y-=18;}
        GUI.DrawTexture(new Rect(x,y,52,52),HeroPose(facing,pose),ScaleMode.ScaleToFit);
        if(!moving&&talkUntil>t){
            Panel(new Rect(x+27,y-21,42,28));Text(x+39,y-21,27,25,"…");
        }
    }
    void Throw(float p){
        if(p>.45f)return;
        float q=Mathf.Clamp01(p/.34f);
        GUI.DrawTexture(new Rect(56,260,134,134),HeroPose(3,q<.27f?4:5));
        if(p<.24f){
            float s=p/.24f;
            GUI.DrawTexture(new Rect(147+303*s,282-57*s-125*Mathf.Sin(s*Mathf.PI),60,60),icons[1]);
        }
    }
    // Source art faces left. Mirror only the fighter, never its labels or effects.
    public static Rect BattleUV(bool onLeft)=>onLeft?new Rect(1,0,-1,1):new Rect(0,0,1,1);
    static void DrawFacing(Rect area,Texture2D sprite,bool onLeft){
        GUI.DrawTextureWithTexCoords(area,sprite,BattleUV(onLeft));
    }
    void BattlePortrait(Creature c,Rect area,bool onLeft){
        Fill(new Rect(area.x-2,area.y-2,area.width+4,area.height+4),c.Rare?Art.C("ffd664"):Visuals.ElementColor(c.Data.Type));
        DrawFacing(area,VariantFace(c.SpeciesId,c.Rare),onLeft);
    }
    void CombatPortraits(){
        BattlePortrait(Ally,new Rect(372,76,51,51),true);
        BattlePortrait(enemy,new Rect(537,76,51,51),false);
        if(drinkUntil>Time.unscaledTime){
            GUI.DrawTexture(new Rect(42,233,108,108),HeroPose(3,drinkUntil-Time.unscaledTime>.35f?4:5));
            DrawGlow(new Rect(121,155,190,190),new Color(.38f,1,.62f,.72f));
        }
    }
    Texture2D CombatFrame(Creature c,bool ally,bool attacking,bool hit,float phase){
        float t=Time.unscaledTime;
        Motion m=(ally?allyCondition:enemyCondition)==Condition.Stun?Motion.Stun:Motion.Idle;
        int f=CreatureAnimation.Loop(m,t,c.SpeciesId);
        if(attacking){m=lastSkill?Motion.Skill:Motion.Attack;f=CreatureAnimation.Sample(phase);}
        else if(ally&&braceUntil>t){m=Motion.Guard;f=CreatureAnimation.Sample((t-braceStart)/Mathf.Max(.01f,braceUntil-braceStart));}
        else if(hit){m=c.HP<=0?Motion.Defeat:Motion.Hurt;f=CreatureAnimation.Sample((phase-.45f)/.55f);}
        if(!ally&&passFight&&t<brokenUntil&&!hit&&c.HP>0){m=Motion.Stun;f=CreatureAnimation.Loop(m,t,c.SpeciesId);}
        if(ally&&pendingKnockout&&phase>=1){m=Motion.Defeat;f=CreatureAnimation.Frames-1;}
        if(!ally&&pendingWin&&phase>=1){m=Motion.Defeat;f=CreatureAnimation.Frames-1;}
        if(ally&&pendingWin&&phase>=1){m=Motion.Victory;f=CreatureAnimation.Sample((t-animAt-.36f)*2);}
        return creatureAnimation.Frame(c.SpeciesId,m,f,c.Rare);
    }
    Texture2D Companion(){
        float t=Time.unscaledTime;
        Motion m=t<winUntil?Motion.Victory:t<talkUntil?Motion.Joy:
            Night&&t-moveAt>8?Motion.Sleep:t-moveAt>1?Motion.Breathe:Motion.Idle;
        int frame=m==Motion.Victory?CreatureAnimation.Sample(1-(winUntil-t)):
            m==Motion.Joy?CreatureAnimation.Sample(1-(talkUntil-t)/.64f):
            CreatureAnimation.Loop(m,t,Ally.SpeciesId);
        return creatureAnimation.Frame(Ally.SpeciesId,m,frame,Ally.Rare);
    }
 }
}
