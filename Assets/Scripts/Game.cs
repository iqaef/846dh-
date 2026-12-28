using System;
using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
public sealed partial class Game : MonoBehaviour {
 enum Mode { Starter, Explore, Battle, Dex, Shop, Journal, Catalog, Reserve, Bag, Entry }
 Mode mode; int selectedEntry;
 [Serializable] sealed class Save { public List<Creature> team=new List<Creature>(); public List<Creature> reserve=new List<Creature>(); public int x=5,y=5,capsules=8,coins,activeIndex,wins,catches,quest,zone,worldSteps; public long seenMask,ownedMask; public int opened,missions,finds,paid; public int tonics=3; public bool rewardClaimed,bossDefeated,northQuest,northBoss,muted; }
 Save data=new Save(); Creature enemy; int active,steps; bool guard; string message="Выберите первого спутника."; Texture2D[,,] ground,props; Texture2D[,] heroes; Texture2D[] arenas,cardTextures; GUIStyle panelStyle,cardStyle; GUIStyle[] battleButtons; Texture2D panelTexture,lightMask,glow,shortShadow,longShadow; Texture2D[,] grassMotion,particles,interiorFloors,paving; Texture2D[,,,] terrainEdges; Vector2Int[] edgeSteps={new Vector2Int(0,-1),new Vector2Int(1,0),new Vector2Int(0,1),new Vector2Int(-1,0)}; Texture2D[,,] regionProps; Texture2D[] weatherSprites,landscapes=new Texture2D[8]; Texture2D[,] sceneProps=new Texture2D[2,24]; Texture2D bridgeDeck; Texture2D[] carpets; float transitionAt=-10,celebrationAt=-10; int celebrationKind,celebrationBefore,celebrationAfter; string celebrationText=""; bool Celebrating=>Time.unscaledTime-celebrationAt<CelebrationDuration; float CelebrationDuration=>celebrationKind==2?2.8f:1.75f; Vector2 cameraOrigin,cameraVelocity; bool cameraInitialized; int cameraZone=-1; float dayShade,nightBlend; Texture2D[,,] decorations; bool lastSkill; Element effectElement; float displayAllyHP,displayEnemyHP; int displayAllyID=-1,displayEnemyID=-1; int facing,catalogPage,reservePage; bool bossBattle,chooseSwitch; int bossChapter,weather; Condition allyCondition,enemyCondition; int allyTurns,enemyTurns; GameAudio audioSystem; bool Night=>data.worldSteps%240>=120; float inputReady; float moveAt=-10,animAt=-10,replyAt; int animSide; bool pendingReply,pendingWin; Vector2 previous; string region="Долина истоков"; Texture2D[] monsters,icons; CreatureAnimation creatureAnimation; int[,] map=new int[24,16]; GUIStyle title,label,button; float nextMove; int dx,dy;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){new GameObject("Entermon runtime").AddComponent<Game>();}
 void Awake(){
 Screen.orientation=ScreenOrientation.LandscapeLeft; QualityLevel(PlayerPrefs.GetInt("entermon.graphics",2));
 var cam=new GameObject("Camera").AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Art.C("15262d");cam.orthographic=true;cam.gameObject.AddComponent<AudioListener>();audioSystem=gameObject.AddComponent<GameAudio>();
 ground=new Texture2D[2,15,4];props=new Texture2D[2,15,4];for(int s=0;s<2;s++)for(int i=0;i<15;i++)for(int j=0;j<4;j++){ground[s,i,j]=PaintedArt.Ground(i,j,s==1);if(i==2||i==5||i==6||i==7||i==8||i==9||i==11||i==12||i==14)props[s,i,j]=Visuals.Object(i,j,s==1);}
 heroes=new Texture2D[4,3];for(int d=0;d<4;d++)for(int f=0;f<3;f++)heroes[d,f]=Visuals.FineHero(f,d);LoadGallery();creatureAnimation=new CreatureAnimation(monsters);for(int i=0;i<3;i++)creatureAnimation.Frame(i,CreatureAnimation.Motion.Idle,0);icons=new Texture2D[7];for(int i=0;i<icons.Length;i++)icons[i]=Visuals.Icon(i);lightMask=Visuals.LightMask();glow=Visuals.Glow();shortShadow=Visuals.CastShadow(false);longShadow=Visuals.CastShadow(true);grassMotion=new Texture2D[2,8];particles=new Texture2D[8,2];for(int s=0;s<2;s++)for(int f=0;f<8;f++)grassMotion[s,f]=Visuals.GrassMotion(f,s==1);for(int e=0;e<8;e++)for(int f=0;f<2;f++)particles[e,f]=Visuals.EffectParticle((Element)e,f);decorations=new Texture2D[2,4,4];for(int sn=0;sn<2;sn++)for(int k=0;k<4;k++)for(int v=0;v<4;v++)decorations[sn,k,v]=Visuals.Decor(k,v,sn==1);panelTexture=Visuals.ScenePanel(Art.C("243a46"));cardTextures=new Texture2D[3];for(int i=0;i<3;i++)cardTextures[i]=Visuals.ScenePanel(Color.Lerp(Visuals.ElementColor(Rules.Dex[i].Type),Art.C("17293d"),.73f));
 regionProps=new Texture2D[5,15,4];interiorFloors=new Texture2D[5,4];weatherSprites=new[]{Visuals.WeatherParticle(false),Visuals.WeatherParticle(true)};for(int z=0;z<5;z++)for(int v=0;v<4;v++){if(z==1||z==2||z==4)interiorFloors[z,v]=Visuals.InteriorFloor(z,v);for(int k=0;k<15;k++){if((z==0||z==3)&&(k==2||k==5||k==6||k==8))regionProps[z,k,v]=k==2?PaintedArt.Tree(v,z==3):PaintedArt.Building(k,v,z==3);else if(k==9||(z==2&&(k==6||k==14))||((z==1||z==4)&&k==6))regionProps[z,k,v]=Visuals.RegionObject(z,k,v);}}
 paving=new Texture2D[2,4];terrainEdges=new Texture2D[2,4,3,4];for(int s=0;s<2;s++)for(int v=0;v<4;v++){paving[s,v]=Visuals.Paving(v,s==1);for(int d=0;d<4;d++)for(int k=1;k<3;k++)terrainEdges[s,d,k,v]=Visuals.TerrainEdge(d,k,v,s==1);}
 bridgeDeck=Visuals.BridgeDeck();carpets=new[]{Visuals.Carpet(false),Visuals.Carpet(true)};for(int s=0;s<2;s++)foreach(int k in new[]{World.Lamp,World.Fence,World.Garden,World.Bookshelf,World.Column})sceneProps[s,k]=Visuals.SceneProp(k,s==1);
 map=World.Create(0);
 try{if(PlayerPrefs.HasKey("entermon.save.1")){var s=JsonUtility.FromJson<Save>(PlayerPrefs.GetString("entermon.save.1"));if(s!=null&&s.team!=null&&s.team.Count>0&&s.team.TrueForAll(c=>c!=null&&c.SpeciesId>=0&&c.SpeciesId<Rules.Dex.Length)){data=s;if(data.reserve==null)data.reserve=new List<Creature>();data.reserve.RemoveAll(a=>a==null||a.SpeciesId<0||a.SpeciesId>=Rules.Dex.Length);data.zone=Mathf.Clamp(data.zone,0,7);map=World.Create(data.zone);Trail.Restore(map,ref data.x,ref data.y);region=World.Region(data.zone,data.x);foreach(var a in data.reserve){data.ownedMask|=1L<<a.SpeciesId;data.seenMask|=1L<<a.SpeciesId;}foreach(var a in data.team){data.ownedMask|=1L<<a.SpeciesId;data.seenMask|=1L<<a.SpeciesId;}active=Mathf.Clamp(data.activeIndex,0,data.team.Count-1);if(data.team[active].HP<=0){active=data.team.FindIndex(a=>a.HP>0);if(active<0){foreach(var a in data.team)a.Heal();active=0;}}mode=Mode.Explore;message="С возвращением! "+region ;}}}catch(Exception){ }
 audioSystem.SetMuted(data.muted);EnsureLandscape();UpdateWeather();
 }
 int MapW=>map.GetLength(0);
 int MapH=>map.GetLength(1);
 int ArtZone=>data.zone==7?1:data.zone>=5?0:data.zone;
 void EnsureLandscape(){
    RefreshChart();
    for(int i=0;i<landscapes.Length;i++)if(i!=data.zone&&landscapes[i]!=null){Destroy(landscapes[i]);landscapes[i]=null;}
    if((World.Outside(data.zone))&&landscapes[data.zone]==null)landscapes[data.zone]=Visuals.Landscape(map,data.zone==3);}
 void UpdateWeather(){weather=data.zone==3?2:data.zone==0&&data.worldSteps%90>=65?1:0;}
 void Persist(){data.activeIndex=active;PlayerPrefs.SetString("entermon.save.1",JsonUtility.ToJson(data));PlayerPrefs.Save();}
 void OnApplicationPause(bool paused){if(paused&&data.team.Count>0&&mode!=Mode.Battle)Persist();}
 Creature Ally=>data.team[active];
 void Move(int x,int y){if(mode!=Mode.Explore)return;int nx=data.x+x,ny=data.y+y;if(nx<1||nx>=MapW-1||ny<1||ny>=MapH-1)return;int k=map[nx,ny];if(!World.Walkable(k))return;facing=y>0?0:y<0?1:x<0?2:3;previous=new Vector2(data.x,data.y);moveAt=Time.unscaledTime;data.x=nx;data.y=ny;region=World.Region(data.zone,nx);steps++;data.worldSteps++;UpdateWeather();audioSystem.Play(0);if((k==4||k==13)&&steps>2&&UnityEngine.Random.value<.18f){BeginBattle(World.Encounter(data.zone,nx,Night),false);}else if(steps%5==0)Persist();}
 void StartWith(int i){winUntil=Time.unscaledTime+1;data.team.Add(new Creature(i,3));data.ownedMask|=1L<<i;data.seenMask|=1L<<i;mode=Mode.Explore;message="Исследуйте высокую траву. Медпункт восстанавливает отряд.";Persist();}
 void Travel(int zone,int x,int y){transitionAt=Time.unscaledTime;data.zone=zone;cameraInitialized=false;UpdateWeather();data.x=x;data.y=y;map=World.Create(zone);EnsureLandscape();region=World.Region(zone,x);previous=new Vector2(x,y);moveAt=-10;dx=dy=steps=0;mode=Mode.Explore;message="Локация: "+region;Persist();}
 bool Near(int x,int y)=>Mathf.Abs(data.x-x)+Mathf.Abs(data.y-y)<=1;
 void BeginBattle(Creature target,bool boss){braceUntil=drinkUntil=0;enemy=target;bossBattle=boss;creatureAnimation.Retain(Ally.SpeciesId,target.SpeciesId);creatureAnimation.Prepare(Ally.SpeciesId);creatureAnimation.Prepare(target.SpeciesId);displayAllyHP=Ally.HP;displayEnemyHP=target.HP;displayAllyID=Ally.SpeciesId;displayEnemyID=target.SpeciesId;bossChapter=boss?(data.zone==4?2:1):0;allyCondition=enemyCondition=Condition.None;allyTurns=enemyTurns=0;audioSystem.SetBattle(true);chooseSwitch=false;pendingReply=pendingWin=false;inputReady=0;animAt=-10;dx=dy=steps=0;guard=false;mode=Mode.Battle;data.seenMask|=1L<<enemy.SpeciesId;message=boss?"Страж осколка преграждает путь!":"Дикое существо: "+enemy.Data.Name;}
 void HealTeam(){foreach(var creature in data.team)creature.Heal();foreach(var creature in data.reserve)creature.Heal();message="Отряд восстановлен.";Persist();}
 void Interact(){talkUntil=Time.unscaledTime+.64f;
 if(TrailAction())return;
 if(data.zone==3){if(Near(2,2)){Travel(0,5,13);return;}if(Near(7,3)){HealTeam();return;}if(Near(11,3)){mode=Mode.Shop;return;}if(Near(9,6)){data.northQuest=true;message=data.northBoss?"Смотритель: второй осколок спасён!":"Смотритель: ледяное святилище на востоке. Победите Поляриса.";Persist();return;}if(Near(22,10)){if(!data.northQuest){message="Поговорите со смотрителем.";return;}Travel(4,3,2);return;}}
 else if(data.zone==4){if(Near(2,2)){Travel(3,21,10);return;}if(Near(5,5)){HealTeam();return;}if(Near(21,10)){if(data.northBoss){message="Второй осколок восстановлен.";return;}BeginBattle(new Creature(59,18),true);return;}}
 else if(data.zone==1){
 if(Near(2,2)){Travel(0,21,10);return;}if(Near(5,5)){HealTeam();return;}
 if(Near(21,12)){if(data.bossDefeated){message="Осколок уже восстановлен.";return;}BeginBattle(new Creature(27,11),true);return;}
 }else if(data.zone==2){
 if(Near(2,2)){Travel(0,3,4);return;}if(Near(5,3)){HealTeam();return;}
 if(Near(8,3)){message="Архивариус: к востоку от долины находится древний осколок.";return;}
 if(Near(12,3)){message="Дневник: хранители реагируют на стихии. Подготовьте разнообразный отряд.";return;}
 }else{
 if(Near(3,3)){Travel(2,3,2);return;}if(Near(7,3)){HealTeam();return;}if(Near(11,3)){mode=Mode.Shop;return;}
 if(Near(5,14)){if(!data.bossDefeated){message="Сначала восстановите первый осколок.";return;}Travel(3,3,2);return;}
 if(Near(22,10)){if(!data.rewardClaimed){message="Сначала выполните задание Миры.";return;}Travel(1,3,2);return;}
 if(Near(9,6)){if(data.quest==0){data.quest=1;message="Мира: поймайте двух существ. Награда — 30 монет и 5 капсул.";}else if(data.catches>=2&&!data.rewardClaimed){data.rewardClaimed=true;data.quest=2;data.coins+=30;data.capsules+=5;message="Мира: путь в руины открыт. Исследуйте восточную тропу!";}else message=data.bossDefeated?"Мира: вы восстановили первый осколок!":data.rewardClaimed?"Мира: вход в руины находится на востоке.":"Мира: поймано "+data.catches+"/2.";Persist();return;}
 if(Near(11,5)){message="На западе, за оградой, тропа в Мельничную деревню.";return;}
 }message="Рядом нет объектов для взаимодействия.";
 }
 void Finish(bool win){mode=Mode.Explore;audioSystem.SetBattle(false);if(win){winUntil=Time.unscaledTime+1;audioSystem.Play(4);}if(win){int xp=bossBattle?(bossChapter==2?140:80):8+enemy.Level*3;int coins=bossBattle?(bossChapter==2?180:100):5+enemy.Level;data.wins++;data.coins+=coins;message="Победа! +"+coins+" монет, +"+xp+" опыта.";if(Ally.Gain(xp))message+=" Новый уровень!";int formerSpecies=Ally.SpeciesId;if(Ally.TryEvolve()){Celebrate(2,formerSpecies,Ally.SpeciesId,"Эволюция! "+Ally.Data.Name);data.ownedMask|=1L<<Ally.SpeciesId;data.seenMask|=1L<<Ally.SpeciesId;message+=" Эволюция: "+Ally.Data.Name+"!";}if(bossBattle){if(bossChapter==2){data.northBoss=true;message="Второй осколок восстановлен! +180 монет, +3 лекарства.";}else{data.bossDefeated=true;message="Первый осколок восстановлен! Северный путь открыт.";}data.tonics+=3;}}else{foreach(var c in data.team)c.Heal();data.zone=0;cameraInitialized=false;UpdateWeather();map=World.Create(0);EnsureLandscape();data.x=5;data.y=5;moveAt=-10;region="Долина истоков";message="Отряд вернулся в лагерь.";}Persist();}
 void ApplyEffect(bool toEnemy,Element element){var condition=Effects.FromElement(element);if(condition==Condition.None||UnityEngine.Random.value>=.28f)return;if(toEnemy){if(enemyTurns>0)return;enemyCondition=condition;enemyTurns=Effects.Duration(condition);}else{if(allyTurns>0)return;allyCondition=condition;allyTurns=Effects.Duration(condition);}message+=" "+Effects.Name(condition)+"!";}
 bool Tick(Creature target,ref Condition condition,ref int turns){if(turns<=0)return false;bool stun=condition==Condition.Stun;int damage=Effects.TickDamage(condition,target.MaxHP);target.HP=Mathf.Max(0,target.HP-damage);if(damage>0)message+=" "+Effects.Name(condition)+": -"+damage+" HP.";if(stun)message+=" Оглушён!";if(--turns==0)condition=Condition.None;return stun;}
 void CheckAlly(){if(Ally.HP==0){int next=data.team.FindIndex(c=>c.HP>0);if(next<0)Finish(false);else{active=next;PrepareActiveVisual();allyCondition=Condition.None;allyTurns=0;message+=" На поле "+Ally.Data.Name;}}}
 void EnemyTurn(){if(mode!=Mode.Battle)return;inputReady=Time.unscaledTime+.36f;bool stunned=Tick(enemy,ref enemyCondition,ref enemyTurns);if(enemy.HP==0){Finish(true);return;}if(!stunned){animAt=Time.unscaledTime;animSide=-1;bool skill=enemy.Energy>=3&&(Rules.Multiplier(enemy.Data.Type,Ally.Data.Type)>1f||Ally.HP<=Rules.Damage(enemy,Ally,true,guard,0)||UnityEngine.Random.value<.55f);lastSkill=skill;effectElement=enemy.Data.Type;enemy.Energy=Mathf.Clamp(enemy.Energy+(skill?-3:2),0,10);int dmg=Mathf.Max(1,Mathf.RoundToInt(Rules.Damage(enemy,Ally,skill,guard,UnityEngine.Random.Range(-2,3))*Effects.DamageScale(enemyCondition)*(skill?Effects.WeatherScale(enemy.Data.Type,weather):1f)));Ally.HP=Mathf.Max(0,Ally.HP-dmg);audioSystem.Play(skill?2:1);message+=" Ответ: -"+dmg+" HP.";if(skill&&Ally.HP>0)ApplyEffect(false,enemy.Data.Type);}guard=false;CheckAlly();}
 bool PlayerStatus(){bool stunned=Tick(Ally,ref allyCondition,ref allyTurns);if(Ally.HP<=0){CheckAlly();if(mode==Mode.Battle)EnemyTurn();return false;}if(stunned){EnemyTurn();return false;}return true;}
 void Attack(bool skill){if(pendingReply||pendingWin)return;if(skill&&Ally.Energy<3){message="Недостаточно энергии.";return;}message="";if(!PlayerStatus())return;lastSkill=skill;effectElement=Ally.Data.Type;Ally.Energy=Mathf.Clamp(Ally.Energy+(skill?-3:2),0,10);int dmg=Mathf.Max(1,Mathf.RoundToInt(Rules.Damage(Ally,enemy,skill,false,UnityEngine.Random.Range(-2,3))*Effects.DamageScale(allyCondition)*(skill?Effects.WeatherScale(Ally.Data.Type,weather):1f)));enemy.HP=Mathf.Max(0,enemy.HP-dmg);message+=(skill?Ally.Data.Move:"Удар")+": -"+dmg+" HP.";audioSystem.Play(skill?2:1);if(skill&&enemy.HP>0)ApplyEffect(true,Ally.Data.Type);animAt=Time.unscaledTime;animSide=1;replyAt=animAt+.38f;if(enemy.HP==0){pendingWin=true;replyAt+=.48f;}else pendingReply=true;}
 void Capture(){if(pendingReply||pendingWin)return;if(bossBattle){message="Стража нельзя поймать.";return;}if(data.capsules<=0){message="Нет капсул.";return;}if(data.team.Count>=6&&data.reserve.Count>=120){message="Хранилище заполнено.";return;}message="";if(!PlayerStatus())return;data.capsules--;if(UnityEngine.Random.value<Rules.CaptureChance(enemy)){bool stored=data.team.Count>=6;if(stored)data.reserve.Add(enemy);else data.team.Add(enemy);data.ownedMask|=1L<<enemy.SpeciesId;data.catches++;Celebrate(1,enemy.SpeciesId,enemy.SpeciesId,"Пойман "+enemy.Data.Name+"!");mode=Mode.Explore;audioSystem.SetBattle(false);audioSystem.Play(3);message="Пойман "+enemy.Data.Name+(stored?"! Отправлен в хранилище.":"!");Persist();}else{message="Существо вырвалось!";EnemyTurn();if(mode==Mode.Battle)Celebrate(3,enemy.SpeciesId,enemy.SpeciesId,"Существо вырвалось!");}}
 Vector2 HeroRenderPosition(){float p=Mathf.Clamp01((Time.unscaledTime-moveAt)/.13f);return Vector2.Lerp(previous,new Vector2(data.x,data.y),Mathf.SmoothStep(0,1,p));}
 void UpdateCamera(){Vector2 pos=HeroRenderPosition();Vector2 goal=new Vector2(Mathf.Clamp(pos.x-9,0,MapW-19),Mathf.Clamp(pos.y-6,0,MapH-12));if(!cameraInitialized||cameraZone!=data.zone||(cameraOrigin-goal).sqrMagnitude>9){cameraOrigin=goal;cameraVelocity=Vector2.zero;cameraZone=data.zone;cameraInitialized=true;}else cameraOrigin=Vector2.SmoothDamp(cameraOrigin,goal,ref cameraVelocity,.13f,25f,Time.unscaledDeltaTime);cameraOrigin.x=Mathf.Clamp(cameraOrigin.x,0,MapW-19);cameraOrigin.y=Mathf.Clamp(cameraOrigin.y,0,MapH-12);float clock=data.worldSteps%240/240f;float targetShade=1-Mathf.Abs(Mathf.Cos(clock*2*Mathf.PI));dayShade=Mathf.MoveTowards(dayShade,targetShade,Time.unscaledDeltaTime*2);nightBlend=Mathf.MoveTowards(nightBlend,Night?1:0,Time.unscaledDeltaTime*1.6f);}
 void Update(){if(chartOpen){dx=dy=0;return;}if(home||conversation)return;if(mode==Mode.Explore)UpdateCamera();if(Celebrating){dx=dy=0;return;}if(mode==Mode.Explore&&Time.unscaledTime-transitionAt<.6f){dx=dy=0;return;}if(mode==Mode.Battle){if(displayAllyID!=Ally.SpeciesId){displayAllyHP=Ally.HP;displayAllyID=Ally.SpeciesId;}if(displayEnemyID!=enemy.SpeciesId){displayEnemyHP=enemy.HP;displayEnemyID=enemy.SpeciesId;}displayAllyHP=Mathf.MoveTowards(displayAllyHP,Ally.HP,Time.unscaledDeltaTime*90);displayEnemyHP=Mathf.MoveTowards(displayEnemyHP,enemy.HP,Time.unscaledDeltaTime*90);}if(mode==Mode.Battle&&Time.unscaledTime>=replyAt){if(pendingWin){pendingWin=false;Finish(true);}else if(pendingReply){pendingReply=false;EnemyTurn();}}if(mode!=Mode.Explore){dx=dy=0;return;}if(Time.unscaledTime>=nextMove&&(dx!=0||dy!=0)){Move(dx,dy);nextMove=Time.unscaledTime+.15f;} }
 void OnApplicationFocus(bool focus){if(!focus){dx=dy=0;}}
 void Direction(Rect r,string s,int x,int y){GUI.Box(r,s,button);if(Time.unscaledTime-transitionAt<.6f)return;var e=Event.current;if((e.type==EventType.MouseDown||e.type==EventType.MouseDrag)&&r.Contains(e.mousePosition)){if(dx==0&&dy==0)holdStart=Time.unscaledTime;dx=x;dy=y;Move(x,y);nextMove=Time.unscaledTime+.15f;e.Use();}}
 void Styles(){if(title!=null)return;title=new GUIStyle(GUI.skin.label){fontSize=26,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,wordWrap=true};title.normal.textColor=Art.C("f4e8cc");label=new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true};label.normal.textColor=Art.C("e5eee2");
 panelStyle=new GUIStyle(GUI.skin.box){border=new RectOffset(12,12,12,12),padding=new RectOffset(0,0,0,0)};panelStyle.normal.background=panelTexture;
 cardStyle=new GUIStyle(panelStyle);
 button=new GUIStyle(GUI.skin.button){fontSize=18,fontStyle=FontStyle.Bold,wordWrap=true,border=new RectOffset(12,12,12,12),padding=new RectOffset(8,8,4,4)};
 button.normal.background=Visuals.ScenePanel(Art.C("33536a"));button.hover.background=Visuals.ScenePanel(Art.C("496d78"));button.active.background=Visuals.ScenePanel(Art.C("5b746c"),true);button.focused.background=button.hover.background;button.normal.textColor=Art.C("f6e8cd");button.hover.textColor=Color.white;button.active.textColor=Color.white;button.focused.textColor=Color.white;battleButtons=new GUIStyle[12];for(int i=0;i<12;i++){Color tint=i<8?Color.Lerp(Visuals.ElementColor((Element)i),Art.C("162b40"),.65f):Art.C(i==8?"786040":i==9?"42395c":i==10?"32616a":"384c71");var s=new GUIStyle(button);s.normal.background=Visuals.ScenePanel(tint);s.hover.background=Visuals.ScenePanel(Color.Lerp(tint,Color.white,.18f));s.active.background=Visuals.ScenePanel(tint,true);s.focused.background=s.hover.background;battleButtons[i]=s;}
 }
 void Panel(Rect r){GUI.Box(r,GUIContent.none,panelStyle);}
 void DrawMap(float ox,float oy,Vector2 pos,int frame){
   bool outdoor=World.Outside(data.zone);int snow=data.zone==3?1:0;
   GUI.BeginGroup(new Rect(20,50,722,456));
   if(outdoor&&landscapes[data.zone]!=null)GUI.DrawTextureWithTexCoords(new Rect(0,0,722,456),landscapes[data.zone],new Rect(ox/MapW,1-(oy+12)/MapH,19f/MapW,12f/MapH));
   for(int wy=Mathf.Max(0,Mathf.FloorToInt(oy));wy<Mathf.Min(MapH,Mathf.CeilToInt(oy+12));wy++)for(int wx=Mathf.Max(0,Mathf.FloorToInt(ox));wx<Mathf.Min(MapW,Mathf.CeilToInt(ox+19));wx++){
      float x=wx-ox,y=wy-oy;int k=map[wx,wy],v=(wx*17+wy*31)%4;
      int baseKind=World.Surface(k,outdoor);
      if(k==3)v=(v+Mathf.FloorToInt(Time.unscaledTime*3))%4;
      Rect tileRect=new Rect(x*38,y*38,38,38);
      if(!outdoor){var floor=baseKind==10?interiorFloors[ArtZone,v]:ground[snow,baseKind,v];GUI.DrawTexture(tileRect,floor);}
      TrailDetails(wx,wy,k,tileRect);
      if(k==World.Bridge)GUI.DrawTexture(tileRect,bridgeDeck);
      if(k==World.Rug)GUI.DrawTexture(tileRect,carpets[data.zone==4?1:0]);
      int seed=(wx*47+wy*73+wx*wy*13)%31;
      if(k==4&&outdoor)GUI.DrawTexture(tileRect,grassMotion[snow,(Mathf.FloorToInt(Time.unscaledTime*7)+wx+wy)%8]);
      if(k==World.Garden)GUI.DrawTexture(new Rect(x*38-4,y*38-12,46,54),items[11]??sceneProps[snow,World.Garden]);
      if(outdoor&&k==0&&seed<8){int decor=seed<4?0:seed<7?1:2;GUI.DrawTexture(new Rect(x*38+5,y*38+7,27,27),snow==0&&seed%3==0?(items[8+decor]??decorations[snow,decor,v]):decorations[snow,decor,v]);}
      if(k==3&&seed<3){float drift=Mathf.Sin(Time.unscaledTime*1.5f+wx+wy)*2;GUI.DrawTexture(new Rect(x*38+7+drift,y*38+8,26,26),decorations[0,3,(wx+wy)%4]);}
      if(k==3&&detail>0){for(int ripple=0;ripple<2;ripple++){float q=Mathf.Repeat(Time.unscaledTime*.45f+wx*.19f+wy*.29f+ripple*.5f,1f);float width=5+q*18;Fill(new Rect(x*38+19-width/2,y*38+12+ripple*13,width,1),new Color(.7f,.93f,.89f,Mathf.Sin(q*Mathf.PI)*.45f));}}
   }
   bool heroDrawn=false;
   int minX=Mathf.Max(0,Mathf.FloorToInt(ox)-1),maxX=Mathf.Min(MapW-1,Mathf.CeilToInt(ox+19));int minY=Mathf.Max(0,Mathf.FloorToInt(oy)-1),maxY=Mathf.Min(MapH-1,Mathf.CeilToInt(oy+12));
   for(int wy=minY;wy<=maxY;wy++)for(int wx=minX;wx<=maxX;wx++){int k=map[wx,wy];if(k==2||k==5||k==6||k==8||k==11||k==12||k==14||k==World.House||k==World.Column){float px=(wx-ox)*38+19,py=(wy-oy)*38+31;float shadowLength=outdoor?(Night?20:28+dayShade*65):22;GUI.DrawTexture(new Rect(px-31,py-10,62,shadowLength),outdoor&&!Night?longShadow:shortShadow);}}
   for(int wy=minY;wy<=maxY;wy++){
      if(!heroDrawn&&pos.y<wy){DrawHero(pos,ox,oy,frame);heroDrawn=true;}
      for(int wx=minX;wx<=maxX;wx++){
        int k=map[wx,wy];if(k==7&&data.zone>=5){DrawFind(wx,wy,ox,oy);continue;}int variant=(wx*17+wy*31)%4;if(k==World.Footprint&&data.zone==2){GUI.DrawTexture(new Rect((wx-ox)*38,(wy-oy)*38-6,38,44),items[wx%3==0?15:14]??shortShadow);continue;}if(k==World.Footprint||k==World.Bridge||k==World.Garden||k==World.Rug)continue;Texture2D sprite=k==World.House?regionProps[ArtZone,5,variant]:k>=15?sceneProps[snow,k]:regionProps[ArtZone,k,variant]??props[snow,k,variant];sprite=Scenery(k,wx,wy,sprite);if(sprite==null)continue;
        bool building=outdoor&&(k==5||k==6||k==8||k==World.House);
        float w=k==2?82:k==11?44:k==9?38:building?104:k==World.Fence?42:k==World.Lamp?32:k==World.Bookshelf?42:k==World.Column?42:50;float h=w*sprite.height/sprite.width;
        float sway=k==2&&outdoor?Mathf.Sin(Time.unscaledTime*1.6f+wx*.7f+wy)*1.5f:0;
        var spriteRect=new Rect((wx-ox)*38+19-w/2+sway,(wy-oy)*38+39-h,w,h);
        Vector2 heroPoint=new Vector2((pos.x-ox)*38+19,(pos.y-oy)*38+16);
        Color oldTint=GUI.color;
        if(heroDrawn&&(building||k==2||k==World.Column)&&spriteRect.Contains(heroPoint))GUI.color=new Color(oldTint.r,oldTint.g,oldTint.b,oldTint.a*.50f);
        GUI.DrawTexture(spriteRect,sprite);GUI.color=oldTint;if(data.zone==5&&wx==12&&wy==5)Mill(spriteRect.xMax-10,spriteRect.yMax-26);if(k==9&&Mathf.Abs(data.x-wx)+Mathf.Abs(data.y-wy)<=2){float markerY=(wy-oy)*38+39-h+Mathf.Sin(Time.unscaledTime*3)*2;GUI.DrawTexture(new Rect((wx-ox)*38+10,markerY,18,18),icons[5]);}
      }
   }
   if(!heroDrawn)DrawHero(pos,ox,oy,frame);GUI.DrawTexture(new Rect(0,0,722,456),lightMask);
   if(outdoor&&!Night){for(int i=0;i<12;i++){float px=(i*89+Time.unscaledTime*4)%722,py=(i*43+Mathf.Sin(Time.unscaledTime+i)*7+456)%456;Fill(new Rect(px,py,2,2),new Color(1f,.89f,.55f,.5f));}}
   if(outdoor&&Night){for(int i=0;i<18;i++){float px=(i*127+Mathf.Sin(Time.unscaledTime+i)*12+722)%722,py=(i*59+Mathf.Cos(Time.unscaledTime*.8f+i)*9+456)%456;DrawGlow(new Rect(px-10,py-10,20,20),new Color(.75f,1f,.4f,.55f+Mathf.Sin(Time.unscaledTime*2+i)*.3f));}}GUI.EndGroup();
 }
 int TerrainKind(int x,int y){int k=map[x,y];return k==2?0:k==5||k==6||k==7||k==8||k==9||k==12||k==14?1:k;}
 void DrawTerrainEdges(Rect r,int x,int y,int kind,int snow,int variant){for(int d=0;d<4;d++){int nx=x+edgeSteps[d].x,ny=y+edgeSteps[d].y;if(nx<0||nx>=MapW||ny<0||ny>=MapH)continue;int n=TerrainKind(nx,ny),type=-1;bool neighborGrass=n==0||n==4;if(kind==3&&n!=3)type=2;else if(kind==1&&neighborGrass)type=1;if(type>=0)GUI.DrawTexture(r,terrainEdges[snow,d,type,variant]);}}
 void DrawNightLights(float ox,float oy){GUI.BeginGroup(new Rect(20,50,722,456));for(int wy=Mathf.Max(0,Mathf.FloorToInt(oy));wy<Mathf.Min(MapH,Mathf.CeilToInt(oy+12));wy++)for(int wx=Mathf.Max(0,Mathf.FloorToInt(ox));wx<Mathf.Min(MapW,Mathf.CeilToInt(ox+19));wx++){float x=wx-ox,y=wy-oy;int k=map[wx,wy];if(k!=5&&k!=6&&k!=8&&k!=12&&k!=14&&k!=World.Lamp&&k!=World.House)continue;float px=x*38+19,py=y*38+(k==World.Lamp?13:5);Color light=k==12||k==14?new Color(.25f,.85f,1f,.5f):new Color(1f,.69f,.25f,.45f);light.a*=nightBlend*(.85f+.15f*Mathf.Sin(Time.unscaledTime*3+wx+wy));DrawGlow(new Rect(px-42,py-42,84,84),light);DrawGlow(new Rect(px-12,py-12,24,24),light);}GUI.EndGroup();}
 void DrawGlow(Rect rect,Color color){Color before=GUI.color;GUI.color=color;GUI.DrawTexture(rect,glow);GUI.color=before;}
 void DrawHero(Vector2 pos,float ox,float oy,int frame){
 if(detail>0&&data.team.Count>0){
    float px=(pos.x-ox)*38-18,py=(pos.y-oy)*38+13;
    GUI.DrawTexture(new Rect(px,py+17,28,10),shortShadow);
    GUI.DrawTexture(new Rect(px,py-3+Mathf.Sin(Time.unscaledTime*4)*2,28,28),Companion());
 }
 GUI.DrawTexture(new Rect((pos.x-ox)*38-2,(pos.y-oy)*38+22,42,18),shortShadow);Traveller(pos,ox,oy,frame);}
 void PrepareActiveVisual(){creatureAnimation.Retain(Ally.SpeciesId,enemy.SpeciesId);creatureAnimation.Prepare(Ally.SpeciesId);displayAllyID=Ally.SpeciesId;displayAllyHP=Ally.HP;}
 void DrawCombatCreature(Creature creature,Rect r,bool ally,float phase){
    if(!ally&&bossBattle)r=new Rect(r.x-30,r.y-12,240,240);
    GUI.DrawTexture(new Rect(r.x+r.width*.11f,r.yMax-26,r.width*.78f,28),shortShadow);
    bool target=ally?animSide==-1:animSide==1;
    float hit=target&&phase>.45f&&phase<1?Mathf.Sin((phase-.45f)/.55f*Mathf.PI):0;
    bool attacking=!target&&phase<1&&phase>0;var sprite=CombatFrame(creature,ally,attacking,hit>0,phase);float breathing=Mathf.Sin(Time.unscaledTime*2.7f+(ally?0:1.9f))*1;
    r.x+=hit*Mathf.Sin(phase*65)*8;r.y-=breathing;r.height+=breathing;
    Color old=GUI.color;GUI.color=Color.Lerp(Color.white,new Color(1,.58f,.52f,1),hit*.7f);
    if(ally)GUI.DrawTextureWithTexCoords(r,sprite,new Rect(1,0,-1,1));
    else GUI.DrawTexture(r,sprite,ScaleMode.ScaleToFit);
    if(ally&&braceUntil>Time.unscaledTime)Emote(CreatureAnimation.Motion.Guard,r,creature.SpeciesId);
    else if((ally?allyCondition:enemyCondition)==Condition.Stun)Emote(CreatureAnimation.Motion.Stun,r,creature.SpeciesId);
    GUI.color=old;
 }
 void DrawAttackEffect(float phase){
    float p=Mathf.Clamp01(phase);float pulse=Mathf.Sin(p*Mathf.PI);Vector2 start=animSide==1?new Vector2(217,243):new Vector2(748,224),end=animSide==1?new Vector2(748,224):new Vector2(217,243);
    Color color=lastSkill?Visuals.ElementColor(effectElement):Art.C("f4d4a0");color.a=pulse;
    Vector2 center=Vector2.Lerp(start,end,Mathf.SmoothStep(0,1,p));
    if(lastSkill){
      int index=(int)effectElement;int species=animSide==1?Ally.SpeciesId:enemy.SpeciesId;int pattern=species%3;DrawGlow(new Rect(center.x-47,center.y-47,94,94),color);
      float spin=effectElement==Element.Spark?11f:effectElement==Element.Shadow?-5f:4f;
      for(int i=0;i<7+detail*3;i++){
        float lag=i*.013f,q=Mathf.Clamp01(p-lag),angle=i*2*Mathf.PI/16+q*spin;
        Vector2 origin=Vector2.Lerp(start,end,Mathf.SmoothStep(0,1,q));
        float spread=20+q*48;
        if(pattern==1)spread*=.55f+Mathf.Sin(q*Mathf.PI)*.7f;else if(pattern==2){origin=Vector2.Lerp(origin,end,q*.45f);angle+=q*3;}
        float x=origin.x+Mathf.Cos(angle)*spread,y=origin.y+Mathf.Sin(angle)*spread*(pattern==2 ? .55f : 1f);
        if(effectElement==Element.Flame)y-=q*30;
        if(effectElement==Element.Stone)y+=Mathf.Sin(q*Mathf.PI)*-22;
        if(effectElement==Element.Tide)y+=Mathf.Sin(q*8+i)*12;
        if(effectElement==Element.Nature){x+=12*Mathf.Cos(q*12+i);y-=32*q*q;}
        if(effectElement==Element.Frost){x=Mathf.Round(x/9)*9;y-=48*(1-q);}
        if(effectElement==Element.Spark)y+=((i&1)==0?1:-1)*24*Mathf.Abs(Mathf.Sin(q*33));
        if(effectElement==Element.Shadow){x=Mathf.Lerp(x,end.x,q*q);y=Mathf.Lerp(y,end.y,q*q);}
        if(effectElement==Element.Light)y-=64*Mathf.Sin(q*Mathf.PI);
        float size=(12+i%4*4)*(1-q*.35f);
        Color old=GUI.color;GUI.color=new Color(1,1,1,pulse);
        GUI.DrawTexture(new Rect(x-size/2,y-size/2,size,size),particles[index,i%2]);GUI.color=old;
      }
    }else{
      Vector2 strike=Vector2.Lerp(start,end,.68f+.32f*p);for(int i=0;i<12;i++){float x=strike.x-30+i*5,y=strike.y+26-i*5;Fill(new Rect(x,y,15,3),color);}
    }
    if(p>.5f){float q=(p-.5f)*2;DrawGlow(new Rect(end.x-35-q*35,end.y-35-q*35,70+q*70,70+q*70),color);}
 }
 void Celebrate(int kind,int before,int after,string caption){celebrationKind=kind;celebrationBefore=before;celebrationAfter=after;celebrationText=caption;celebrationAt=Time.unscaledTime;dx=dy=0;}
 void DrawCelebration(){
    float p=Mathf.Clamp01((Time.unscaledTime-celebrationAt)/CelebrationDuration);
    GUI.DrawTexture(new Rect(0,48,960,492),arenas[ArenaIndex()],ScaleMode.ScaleAndCrop);
    Fill(new Rect(0,48,960,492),new Color(.03f,.07f,.13f,.72f));
    Color accent=Visuals.ElementColor(Rules.Dex[celebrationAfter].Type);
    float pulse=.55f+.4f*Mathf.Sin(p*Mathf.PI);
    DrawGlow(new Rect(270,60,420,420),new Color(accent.r,accent.g,accent.b,pulse));
    for(int i=0;i<24;i++){float angle=i*Mathf.PI/12+p*5;float radius=45+Mathf.Sin(p*Mathf.PI)*(80+i%3*12);float x=480+Mathf.Cos(angle)*radius,y=255+Mathf.Sin(angle)*radius;Color old=GUI.color;GUI.color=new Color(1,1,1,Mathf.Sin(p*Mathf.PI));GUI.DrawTexture(new Rect(x-7,y-7,14,14),particles[(int)Rules.Dex[celebrationAfter].Type,i%2]);GUI.color=old;}
    if(celebrationKind==2){
      int id=p<.48f?celebrationBefore:celebrationAfter;float size=180+Mathf.Sin(p*Mathf.PI)*28;
      GUI.DrawTexture(new Rect(480-size/2,250-size/2,size,size),creatureAnimation.Frame(id,CreatureAnimation.Motion.Evolve,(int)(p*12)%6),ScaleMode.ScaleToFit);
      float flash=Mathf.Max(0,1-Mathf.Abs(p-.48f)*12);DrawGlow(new Rect(300,70,360,360),new Color(1,1,1,flash));
    }else{
      Throw(p);bool escaped=celebrationKind==3;float size=p<.38f?160:escaped&&p>.7f?Mathf.Lerp(28,160,(p-.7f)/.3f):0;
      if(size>0)GUI.DrawTexture(new Rect(480-size/2,250-size/2,size,size),creatureAnimation.Frame(celebrationAfter,p<.38f?CreatureAnimation.Motion.Capture:CreatureAnimation.Motion.Dodge,(int)(p*15)%6),ScaleMode.ScaleToFit);
      float bounce=Mathf.Sin(p*Mathf.PI*9)*Mathf.Sin(p*Mathf.PI)*12;
      if(p>.76f&&!escaped)GUI.DrawTexture(new Rect(402,170,156,156),creatureAnimation.Frame(celebrationAfter,CreatureAnimation.Motion.Joy,(int)(p*26)%6));
      if(p>.24f&&(escaped||p<=.76f))GUI.DrawTexture(new Rect(450,225+bounce,60,60),icons[1]);
    }
    Panel(new Rect(100,421,760,85));Portrait(celebrationAfter,new Rect(116,435,56,56));GUI.Label(new Rect(179,430,661,48),celebrationKind==2&&p<.48f?"Существо меняется…":p<.5f&&celebrationKind!=2?"Капсула активирована…":celebrationText,title);
    Text(380,478,300,22,"Нажмите, чтобы продолжить");
    if(p>.55f&&Event.current.type==EventType.MouseDown){celebrationAt=-10;Event.current.Use();}
 }
 void DrawWeather(){GUI.BeginGroup(new Rect(20,50,722,456));bool snow=weather==2;float time=Time.unscaledTime;int count=(snow?14:20)*(detail+1);for(int i=0;i<count;i++){float speed=snow?25+i%7*6:190+i%5*35;float x=Mathf.Repeat(i*71+time*(snow?12:65)+Mathf.Sin(time+i)*(snow?12:0),722);float y=Mathf.Repeat(i*43+time*speed,456);float size=snow?5+i%4*2:8+i%3*3;Color old=GUI.color;GUI.color=new Color(1,1,1,.28f+i%4*.13f);GUI.DrawTexture(new Rect(x,y,size,snow?size:size*1.6f),weatherSprites[snow?1:0]);GUI.color=old;}GUI.EndGroup();}
 void HudRow(float x,float y,int icon,string s){GUI.DrawTexture(new Rect(x,y,20,20),icons[icon]);Text(x+25,y,155,22,s);}
 void Text(float x,float y,float w,float h,string s){GUI.Label(new Rect(x,y,w,h),s,label);}
 bool Btn(float x,float y,float w,float h,string s)=>GUI.Button(new Rect(x,y,w,h),s,button);
 bool BattleBtn(float x,float y,float w,float h,string s,int style)=>GUI.Button(new Rect(x,y,w,h),s,battleButtons[style]);
 void Fill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void Bar(float x,float y,float w,float value,Color color){Fill(new Rect(x-1,y-1,w+2,11),Art.C("a48a61"));Fill(new Rect(x,y,w,9),Art.C("142436"));float filled=w*Mathf.Clamp01(value);if(filled>0){Fill(new Rect(x,y,filled,9),Color.Lerp(color,Art.C("243a45"),.25f));Fill(new Rect(x,y,filled,3),Color.Lerp(color,Color.white,.4f));}}
 void OnGUI(){GUI.enabled=true;Styles();var safe=Screen.safeArea;float scale=Mathf.Min(safe.width/960f,safe.height/540f);if(scale<=0)return;GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x+(safe.width-960*scale)/2,Screen.height-safe.yMax+(safe.height-540*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));Fill(new Rect(0,0,960,540),Art.C("101f30"));Page();if(home){Home();return;}if(mode==Mode.Starter)GUI.DrawTexture(new Rect(0,0,960,540),arenas[0],ScaleMode.ScaleAndCrop);Panel(new Rect(12,4,936,43));GUI.DrawTexture(new Rect(23,11,26,26),icons[5]);GUI.DrawTexture(new Rect(911,11,26,26),icons[5]);GUI.Label(new Rect(0,5,960,40),"ENTERMON  /  ОСКОЛКИ МИРА",title);if(Celebrating){DrawCelebration();return;}
 if(mode==Mode.Starter){Panel(new Rect(25,54,910,45));Text(42,65,880,30,"Долина пробуждается. Выберите своего первого спутника.");for(int i=0;i<3;i++){float x=30+i*305;var c=Rules.Dex[i];cardStyle.normal.background=cardTextures[i];GUI.Box(new Rect(x,108,290,389),GUIContent.none,cardStyle);GUI.DrawTexture(new Rect(x+10,118,270,160),arenas[0],ScaleMode.ScaleAndCrop);Portrait(i,new Rect(x+18,125,51,51));float bob=Mathf.Sin(Time.unscaledTime*2+i)*3;GUI.DrawTexture(new Rect(x+65,118+bob,160,160),creatureAnimation.Frame(i,CreatureAnimation.Motion.Idle,Mathf.FloorToInt(Time.unscaledTime*7+i)%CreatureAnimation.Frames),ScaleMode.ScaleToFit);Fill(new Rect(x+16,282,258,3),Visuals.ElementColor(c.Type));Text(x+20,291,250,122,c.Name+" · "+Rules.ElementName(c.Type)+"\n"+c.Description+"\n"+c.Move);if(Btn(x+20,426,250,52,"Выбрать"))StartWith(i);}return;}
 if(mode==Mode.Explore){Vector2 pos=HeroRenderPosition();float ox=cameraOrigin.x,oy=cameraOrigin.y;float progress=Mathf.Clamp01((Time.unscaledTime-moveAt)/.13f);int frame=progress<1?1+steps%2:0;DrawMap(ox,oy,pos,frame);Atmosphere();if((World.Outside(data.zone))&&nightBlend>.01f){Fill(new Rect(20,50,722,456),new Color(.06f,.12f,.29f,.42f*nightBlend));DrawNightLights(ox,oy);}if(weather>0&&(World.Outside(data.zone)))DrawWeather();
 if(conversation){Dialogue();return;}if(ChartUI())return;Panel(new Rect(746,48,207,458));Portrait(Ally.SpeciesId,new Rect(758,62,43,43));Text(805,60,138,63,Ally.Data.Name+"\nУр. "+Ally.Level+"  HP "+Ally.HP+"/"+Ally.MaxHP);Bar(760,125,175,Ally.HP/(float)Ally.MaxHP,Art.C("78c687"));HudRow(760,143,1,"Капсулы: "+data.capsules);HudRow(760,165,0,"Монеты: "+data.coins);HudRow(760,187,5,region);HudRow(760,209,Night?4:3,Night?"Ночь":"День");
 if(Event.current.type==EventType.MouseUp||Event.current.rawType==EventType.MouseUp){dx=dy=0;}Direction(new Rect(815,235,60,46),"▲",0,-1);Direction(new Rect(755,283,60,46),"◀",-1,0);Direction(new Rect(875,283,60,46),"▶",1,0);Direction(new Rect(815,331,60,46),"▼",0,1);
 bool transitioning=Time.unscaledTime-transitionAt<.6f;GUI.enabled=!transitioning;if(Btn(760,392,180,44,"Действие")){
 bool speaking=((data.zone==0||data.zone==3)&&Near(9,6))||(data.zone==2&&Near(8,3));
 Interact();
 if(speaking&&mode==Mode.Explore){conversation=true;dx=dy=0;}
 }if(Btn(760,445,88,44,"Отряд"))mode=Mode.Dex;if(Btn(850,445,90,44,"Журнал"))mode=Mode.Journal;Panel(new Rect(12,507,936,31));Text(23,511,915,27,message);GUI.enabled=true;float fade=1-Mathf.Clamp01((Time.unscaledTime-transitionAt)/.6f);if(fade>0){Fill(new Rect(0,0,960,540),new Color(.04f,.08f,.13f,fade));GUI.Label(new Rect(30,245,900,50),region,title);}return;}
 if(mode==Mode.Shop){GUI.DrawTexture(new Rect(83,74,63,63),icons[0]);GUI.DrawTexture(new Rect(728,54,130,130),grove[13]??arenas[0]);GUI.Label(new Rect(30,75,900,50),"Лавка исследователя",title);Text(65,145,830,70,"Капсулы: "+data.capsules+" · Монеты: "+data.coins+"\nОдна капсула — 5 монет.");if(Btn(470,230,380,70,"Лекарство · 12 монет")){if(data.coins>=12){data.coins-=12;data.tonics++;message="Лекарство куплено.";Persist();}else message="Недостаточно монет.";}if(Btn(65,230,380,70,"Купить капсулу")){if(data.coins>=5){data.coins-=5;data.capsules++;message="Капсула куплена.";Persist();}else message="Недостаточно монет.";}Text(65,330,830,50,message);if(Btn(65,430,200,60,"Назад"))mode=Mode.Explore;return;}
 if(mode==Mode.Journal){Portrait(Ally.SpeciesId,new Rect(51,80,62,62));if(Btn(680,62,254,48,"Графика · "+profiles[detail])){home=settings=true;return;}GUI.Label(new Rect(30,75,620,50),"Журнал экспедиции",title);Text(60,140,840,180,"Регион: "+region+"\nПобеды: "+data.wins+" · Поймано: "+data.catches+"\n"+(data.quest==0?"Поговорите с Мирой у восточной тропы.":data.rewardClaimed?"Задание Миры выполнено.":"Задание Миры: поймать двух существ ("+data.catches+"/2)."));Text(60,330,840,70,data.northBoss?"Глава II: второй осколок восстановлен.":data.bossDefeated?"Глава II: северный путь через южные ворота долины.":data.rewardClaimed?"Глава I: победите стража Кристальных руин.":"Глава I: первые спутники.");if(Btn(590,430,300,60,data.muted?"Звук: выкл.":"Звук: вкл.")){data.muted=!data.muted;audioSystem.SetMuted(data.muted);Persist();}if(Btn(300,430,260,60,"Бестиарий")){mode=Mode.Catalog;catalogPage=0;}if(Btn(60,430,200,60,"Назад"))mode=Mode.Explore;return;}
 if(mode==Mode.Bag){
    Panel(new Rect(110,84,740,380));
    GUI.Label(new Rect(130,100,700,54),"Рюкзак исследователя",title);
    HudRow(165,183,0,"Монеты · "+data.coins);
    HudRow(165,237,1,"Капсулы · "+data.capsules+"     Поимка ослабленных существ");
    HudRow(165,291,5,"Лекарства · "+data.tonics+"     Используются в бою");
    if(Btn(355,377,250,59,"К отряду"))mode=Mode.Dex;
    return;
 }
 if(mode==Mode.Entry){
    var entry=Rules.Dex[selectedEntry];
    GUI.DrawTexture(new Rect(25,70,910,435),arenas[8],ScaleMode.ScaleAndCrop);
    Panel(new Rect(418,100,478,374));
    Preview();
    GUI.Label(new Rect(520,127,362,49),entry.Name,title);
    Text(453,201,403,161,Rules.ElementName(entry.Type)+" · "+entry.Move+"\n"+entry.Description+"\nАтака "+entry.Attack+"   Защита "+entry.Defense+"   Скорость "+entry.Speed);
    if(Btn(480,380,350,55,"В бестиарий"))mode=Mode.Catalog;
    return;
 }
 if(mode==Mode.Catalog){GUI.DrawTexture(new Rect(0,49,960,491),arenas[8],ScaleMode.ScaleAndCrop);Fill(new Rect(0,49,960,491),new Color(.02f,.06f,.12f,.62f));GUI.Label(new Rect(30,55,900,45),"Бестиарий · "+(catalogPage+1)+"/10",title);for(int j=0;j<6;j++){int id=catalogPage*6+j;float x=30+(j%3)*305,y=110+(j/3)*165;Panel(new Rect(x,y,290,150));bool seen=(data.seenMask&(1L<<id))!=0,owned=(data.ownedMask&(1L<<id))!=0;if(seen){
    Portrait(id,new Rect(x+14,y+23,97,97));
    if(GUI.Button(new Rect(x,y,290,150),GUIContent.none,GUIStyle.none)){OpenEntry(id);}
 }Text(x+115,y+12,165,120,seen?Rules.Dex[id].Name+"\n"+Rules.ElementName(Rules.Dex[id].Type)+"\n"+(owned?"Пойман":"Встречен"):"№ "+(id+1)+"\nНе изучен");}if(Btn(30,460,180,45,"Назад"))mode=Mode.Journal;if(Btn(280,460,180,45,"Предыдущая"))catalogPage=Mathf.Max(0,catalogPage-1);if(Btn(500,460,180,45,"Следующая"))catalogPage=Mathf.Min(9,catalogPage+1);return;}
 if(mode==Mode.Reserve){Text(35,60,890,35,"Хранилище · "+data.reserve.Count+"/120 · Замена активного спутника");int maxPage=Mathf.Max(0,(data.reserve.Count-1)/5);reservePage=Mathf.Clamp(reservePage,0,maxPage);for(int i=0;i<5;i++){int j=reservePage*5+i;if(j>=data.reserve.Count)break;var creature=data.reserve[j];float y=110+i*65;Portrait(creature.SpeciesId,new Rect(37,y+2,53,53));Text(110,y,620,60,creature.Data.Name+" · Ур. "+creature.Level+" · HP "+creature.HP+"/"+creature.MaxHP);GUI.enabled=creature.HP>0;if(Btn(730,y,190,55,"В отряд")){if(data.team.Count<6){data.team.Add(creature);data.reserve.RemoveAt(j);}else{data.reserve[j]=data.team[active];data.team[active]=creature;}Persist();GUI.enabled=true;break;}GUI.enabled=true;}if(Btn(35,460,180,50,"Назад"))mode=Mode.Dex;if(Btn(240,460,180,50,"←"))reservePage=Mathf.Max(0,reservePage-1);if(Btn(450,460,180,50,"→"))reservePage=Mathf.Min(maxPage,reservePage+1);return;}
 if(mode==Mode.Dex){Text(35,60,870,35,"Ваш отряд · "+data.team.Count+"/6");for(int i=0;i<data.team.Count;i++){var c=data.team[i];float y=105+i*60;Fill(new Rect(31,y-1,898,57),new Color(.14f,.38f,.4f,i==active?.65f:.22f));Portrait(c.SpeciesId,new Rect(37,y+2,49,49));Text(105,y,620,55,c.Data.Name+" / "+Rules.ElementName(c.Data.Type)+" / Ур. "+c.Level+" / HP "+c.HP+"/"+c.MaxHP);if(Btn(760,y,160,50,i==active?"Активный":"Выбрать")&&c.HP>0)active=i;}if(Btn(35,475,210,45,"Рюкзак"))mode=Mode.Bag;if(Btn(500,475,250,45,"Хранилище")){reservePage=0;mode=Mode.Reserve;}if(Btn(760,475,160,45,"Назад")){mode=Mode.Explore;Persist();}return;}
 if(mode==Mode.Battle){if(chooseSwitch){GUI.Label(new Rect(25,65,910,45),"Выберите спутника",title);for(int i=0;i<data.team.Count;i++){int j=i;var creature=data.team[j];float y=115+j*55;Portrait(creature.SpeciesId,new Rect(41,y+3,43,43));Text(101,y,580,50,creature.Data.Name+" · HP "+creature.HP+"/"+creature.MaxHP);GUI.enabled=j!=active&&creature.HP>0;if(Btn(710,y,210,48,"На поле")){active=j;PrepareActiveVisual();chooseSwitch=false;allyTurns=0;allyCondition=Condition.None;message="На поле "+Ally.Data.Name;GUI.enabled=true;EnemyTurn();return;}}GUI.enabled=true;if(Btn(40,460,200,50,"Назад"))chooseSwitch=false;return;}BattleBackdrop();GUI.DrawTexture(new Rect(25,65,910,300),lightMask);float phase=Mathf.Clamp01((Time.unscaledTime-animAt)/.36f);float lunge=Mathf.Sin(phase*Mathf.PI)*(lastSkill?25:58);float bob=Mathf.Sin(Time.unscaledTime*3)*3;DrawCombatCreature(Ally,new Rect(110+(animSide==1?lunge:0),135+bob,215,215),true,phase);DrawCombatCreature(enemy,new Rect(658-(animSide==-1?lunge:0),134-bob,180,180),false,phase);if(phase>0&&phase<1)DrawAttackEffect(phase);Panel(new Rect(32,69,330,66));Panel(new Rect(598,69,330,66));CombatPortraits();Text(45,74,305,26,Ally.Data.Name+" · Ур. "+Ally.Level);Text(45,95,305,25,"HP "+Ally.HP+"/"+Ally.MaxHP+"  Энергия "+Ally.Energy);Bar(45,119,296,displayAllyHP/Ally.MaxHP,Art.C("78c687"));Text(610,74,305,26,(bossBattle?"СТРАЖ · ":"")+enemy.Data.Name+" Ур. "+enemy.Level);Text(610,95,305,25,"HP "+enemy.HP+"/"+enemy.MaxHP);Bar(610,119,296,displayEnemyHP/enemy.MaxHP,Art.C("e6a56c"));if(allyCondition!=Condition.None)Text(40,137,300,25,Effects.Name(allyCondition));if(enemyCondition!=Condition.None)Text(610,137,300,25,Effects.Name(enemyCondition));Panel(new Rect(15,365,930,58));Text(35,370,890,48,message);Panel(new Rect(12,420,936,102));
 GUI.enabled=!(pendingReply||pendingWin)&&Time.unscaledTime>=inputReady;if(BattleBtn(25,425,175,85,"Удар",8)){Attack(false);GUI.enabled=true;return;}if(BattleBtn(207,425,175,85,Ally.Data.Move+"\n3 энергии",(int)Ally.Data.Type)){Attack(true);return;}if(BattleBtn(389,425,175,40,"Защита",11)){message="";if(!PlayerStatus())return;guard=true;braceUntil=Time.unscaledTime+.43f;Ally.Energy=Mathf.Min(10,Ally.Energy+3);message="Защита.";EnemyTurn();return;}if(BattleBtn(571,425,175,85,bossBattle?"Страж\nне приручается":"Поймать "+Mathf.RoundToInt(Rules.CaptureChance(enemy)*100)+"%\n"+data.capsules+" шт.",9)){Capture();return;}if(Btn(753,425,182,40,"Убежать")){if(bossBattle){message="Нельзя покинуть бой со стражем.";return;}mode=Mode.Explore;audioSystem.SetBattle(false);message="Вы покинули бой.";Persist();return;}if(Btn(753,470,182,40,"Смена")){chooseSwitch=true;return;}if(BattleBtn(389,470,175,40,"Лечение · "+data.tonics,10)){if(data.tonics>0&&Ally.HP<Ally.MaxHP){message="";if(!PlayerStatus())return;data.tonics--;drinkUntil=Time.unscaledTime+.65f;Ally.HP=Mathf.Min(Ally.MaxHP,Ally.HP+25);message="Лечение +25 HP.";EnemyTurn();}else message="Лечение недоступно.";}GUI.enabled=true;}
 }
}
}
