using System;
using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
public sealed partial class Game : MonoBehaviour {
 enum Mode { Starter, Explore, Battle, Dex, Shop, Journal, Catalog, Reserve, Bag, Entry, LeaguePage, Adventure, Pair, Observation, Album, Crossing }
 Mode mode; int selectedEntry;
 [Serializable] sealed class Save { public Crossing crossing=new Crossing(); public Journey journey=new Journey(); public EchoStory echo=new EchoStory(); public League league=new League(); public Workshop pack=new Workshop(); public List<Creature> team=new List<Creature>(); public List<Creature> reserve=new List<Creature>(); public int x=5,y=5,capsules=8,coins,activeIndex,wins,catches,quest,zone,worldSteps; public long seenMask,ownedMask,seenHigh,ownedHigh,rareMask,rareHigh; public int lastLantern,opened,missions,finds,paid; public int tonics=3; public bool rewardClaimed,bossDefeated,northQuest,northBoss,muted; }
 Save data=new Save(); Creature enemy; int active,steps; bool guard; string message="Выберите первого спутника."; Texture2D[,,] ground,props; Texture2D[,] heroes; Texture2D[] arenas,cardTextures; GUIStyle panelStyle,cardStyle; GUIStyle[] battleButtons; Texture2D panelTexture,lightMask,glow,shortShadow,longShadow; Texture2D[,] particles,interiorFloors,paving; Texture2D[,,,] terrainEdges; Vector2Int[] edgeSteps={new Vector2Int(0,-1),new Vector2Int(1,0),new Vector2Int(0,1),new Vector2Int(-1,0)}; Texture2D[,,] regionProps; Texture2D[] weatherSprites,landscapes=new Texture2D[11]; Texture2D[,] sceneProps=new Texture2D[2,24]; Texture2D bridgeDeck; Texture2D[] carpets; float transitionAt=-10,celebrationAt=-10; int celebrationKind,celebrationBefore,celebrationAfter; string celebrationText=""; bool Celebrating=>Time.unscaledTime-celebrationAt<CelebrationDuration; float CelebrationDuration=>celebrationKind==2?2.8f:1.75f; Vector2 cameraOrigin,cameraVelocity; bool cameraInitialized; int cameraZone=-1; float dayShade,nightBlend; Texture2D[,,] decorations; bool lastSkill; Element effectElement; float displayAllyHP,displayEnemyHP; int displayAllyID=-1,displayEnemyID=-1; int facing,catalogPage,reservePage; bool bossBattle,chooseSwitch; int bossChapter,weather; Condition allyCondition,enemyCondition; int allyTurns,enemyTurns; GameAudio audioSystem; bool Night=>data.worldSteps%240>=120; float inputReady; float moveAt=-10,animAt=-10,replyAt; int animSide; bool pendingReply,pendingWin,pendingKnockout; Vector2 previous; string region="Долина истоков"; Texture2D[] monsters,icons; CreatureAnimation creatureAnimation; int[,] map=new int[24,16]; GUIStyle title,label,button; float nextMove; int dx,dy;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){new GameObject("Entermon runtime").AddComponent<Game>();}
 void Awake(){
 Screen.orientation=ScreenOrientation.LandscapeLeft; QualityLevel(PlayerPrefs.GetInt("entermon.graphics",2));
 var cam=new GameObject("Camera").AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Art.C("15262d");cam.orthographic=true;cam.gameObject.AddComponent<AudioListener>();audioSystem=gameObject.AddComponent<GameAudio>();
 ground=new Texture2D[2,15,4];props=new Texture2D[2,15,4];for(int s=0;s<2;s++)for(int i=0;i<15;i++)for(int j=0;j<4;j++){ground[s,i,j]=PaintedArt.Ground(i,j,s==1);if(i==2||i==5||i==6||i==7||i==8||i==9||i==11||i==12||i==14)props[s,i,j]=Visuals.Object(i,j,s==1);}
 heroes=new Texture2D[4,3];for(int d=0;d<4;d++)for(int f=0;f<3;f++)heroes[d,f]=Visuals.FineHero(f,d);LoadGallery();creatureAnimation=new CreatureAnimation(monsters);for(int i=0;i<3;i++)creatureAnimation.Frame(i,CreatureAnimation.Motion.Idle,0);icons=new Texture2D[7];for(int i=0;i<icons.Length;i++)icons[i]=Visuals.Icon(i);lightMask=Visuals.LightMask();glow=Visuals.Glow();shortShadow=Visuals.CastShadow(false);longShadow=Visuals.CastShadow(true);InitFieldArt();particles=new Texture2D[8,2];for(int e=0;e<8;e++)for(int f=0;f<2;f++)particles[e,f]=Visuals.EffectParticle((Element)e,f);decorations=new Texture2D[2,4,4];for(int sn=0;sn<2;sn++)for(int k=0;k<4;k++)for(int v=0;v<4;v++)decorations[sn,k,v]=Visuals.Decor(k,v,sn==1);panelTexture=Visuals.ScenePanel(Art.C("243a46"));cardTextures=new Texture2D[3];for(int i=0;i<3;i++)cardTextures[i]=Visuals.ScenePanel(Color.Lerp(Visuals.ElementColor(Rules.Dex[i].Type),Art.C("17293d"),.73f));
 regionProps=new Texture2D[5,15,4];interiorFloors=new Texture2D[5,4];weatherSprites=new[]{Visuals.WeatherParticle(false),Visuals.WeatherParticle(true)};for(int z=0;z<5;z++)for(int v=0;v<4;v++){if(z==1||z==2||z==4)interiorFloors[z,v]=Visuals.InteriorFloor(z,v);for(int k=0;k<15;k++){if((z==0||z==3)&&(k==2||k==5||k==6||k==8))regionProps[z,k,v]=k==2?PaintedArt.Tree(v,z==3):PaintedArt.Building(k,v,z==3);else if(k==9||(z==2&&(k==6||k==14))||((z==1||z==4)&&k==6))regionProps[z,k,v]=Visuals.RegionObject(z,k,v);}}
 paving=new Texture2D[2,4];terrainEdges=new Texture2D[2,4,3,4];for(int s=0;s<2;s++)for(int v=0;v<4;v++){paving[s,v]=Visuals.Paving(v,s==1);for(int d=0;d<4;d++)for(int k=1;k<3;k++)terrainEdges[s,d,k,v]=Visuals.TerrainEdge(d,k,v,s==1);}
 bridgeDeck=Visuals.BridgeDeck();carpets=new[]{Visuals.Carpet(false),Visuals.Carpet(true)};for(int s=0;s<2;s++)foreach(int k in new[]{World.Lamp,World.Fence,World.Garden,World.Bookshelf,World.Column})sceneProps[s,k]=Visuals.SceneProp(k,s==1);
 map=World.Create(0);
 LoadJourney();
 audioSystem.SetMuted(data.muted);EnsureLandscape();UpdateWeather();
 }
 int MapW=>map.GetLength(0);
 int MapH=>map.GetLength(1);
 int ArtZone=>data.zone==9?2:data.zone==10?4:data.zone==7?1:data.zone>=5?0:data.zone;
 void EnsureLandscape(){
    RefreshChart();
    for(int i=0;i<landscapes.Length;i++)if(i!=data.zone&&landscapes[i]!=null){Destroy(landscapes[i]);landscapes[i]=null;}
    if((World.Outside(data.zone))&&landscapes[data.zone]==null)landscapes[data.zone]=Visuals.Landscape(map,data.zone);}
 void UpdateWeather(){weather=Almanac.Weather(data.zone,data.worldSteps);}

 void OnApplicationPause(bool paused){if(paused&&data.team.Count>0&&mode!=Mode.Battle)Persist();}
 Creature Ally=>data.team[active];
 void Move(int x,int y){if(mode!=Mode.Explore)return;int nx=data.x+x,ny=data.y+y;if(nx<1||nx>=MapW-1||ny<1||ny>=MapH-1)return;if(!pad){driftPos=Vector2.zero;quietUntil=-1;}
 if(CrossGate(nx,ny))return;
 int k=map[nx,ny];
 if(k==2&&World.Outside(data.zone)&&World.Passage(map,nx,ny,x,y)){nx+=x;ny+=y;k=map[nx,ny];message="За ветками скрыта тропа.";}
 if(!World.Walkable(k))return;facing=y>0?0:y<0?1:x<0?2:3;previous=new Vector2(data.x,data.y);moveAt=Time.unscaledTime;data.x=nx;data.y=ny;region=World.Region(data.zone,nx);steps++;data.worldSteps++;UpdateWeather();Harvest();audioSystem.Play(0);if((k==4||k==13)&&!Sneaking&&steps>2&&UnityEngine.Random.value<.18f){BeginBattle(World.Encounter(data.zone,nx,Night),false);}else if(steps%5==0)Persist();}
 void StartWith(int i){winUntil=Time.unscaledTime+1;data.team.Add(new Creature(i,3));Record(Ally,true);mode=Mode.Explore;message="Исследуйте высокую траву. Медпункт восстанавливает отряд.";Persist();OpenJourney(2);}
 void Travel(int zone,int x,int y){CancelWalk();pad=false;axis=driftPos=Vector2.zero;transitionAt=Time.unscaledTime;data.zone=zone;cameraInitialized=false;UpdateWeather();data.x=x;data.y=y;map=World.Create(zone);EnsureLandscape();region=World.Region(zone,x);previous=new Vector2(x,y);moveAt=-10;dx=dy=steps=0;mode=Mode.Explore;message="Локация: "+region;Persist();}
 bool Near(int x,int y)=>Mathf.Abs(data.x-x)+Mathf.Abs(data.y-y)<=1;
 void BeginBattle(Creature target,bool boss){fractures=0;ultimate=false;hitTime=-10;enemyWard=false;braceUntil=drinkUntil=0;enemy=target;bossBattle=boss;creatureAnimation.Retain(Ally.SpeciesId,target.SpeciesId);creatureAnimation.Prepare(Ally.SpeciesId);creatureAnimation.Prepare(target.SpeciesId);displayAllyHP=Ally.HP;displayEnemyHP=target.HP;displayAllyID=Ally.SpeciesId;displayEnemyID=target.SpeciesId;bossChapter=boss?(data.zone==4?2:1):0;allyCondition=enemyCondition=Condition.None;allyTurns=enemyTurns=0;audioSystem.SetBattle(true);chooseSwitch=false;pendingReply=pendingWin=pendingKnockout=false;inputReady=0;animAt=-10;dx=dy=steps=0;guard=false;mode=Mode.Battle;counter=false;firstStrike=true;PlanEnemy();Record(enemy,false);message=boss?"Страж осколка преграждает путь!":(enemy.Rare?"Редкая окраска! ":"Дикое существо: ")+enemy.DisplayName;}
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
 if(Near(8,3)){message=data.northBoss?"Архивариус: два осколка открыли проход в гавань. Он в правом нижнем углу зала.":"Архивариус: к востоку от долины находится древний осколок.";return;}
 if(Near(12,3)){message="Дневник: хранители реагируют на стихии. Подготовьте разнообразный отряд.";return;}
 }else{
 if(Near(3,3)){Travel(2,3,2);return;}if(Near(7,3)){HealTeam();return;}if(Near(11,3)){mode=Mode.Shop;return;}
 if(Near(5,14)){if(!data.bossDefeated){message="Сначала восстановите первый осколок.";return;}Travel(3,3,2);return;}
 if(Near(22,10)){if(!data.rewardClaimed){message="Сначала выполните задание Миры.";return;}Travel(1,3,2);return;}
 if(Near(9,6)){if(data.quest==0){data.quest=1;message="Мира: поймайте двух существ. Награда — 30 монет и 5 капсул.";}else if(data.catches>=2&&!data.rewardClaimed){data.rewardClaimed=true;data.quest=2;data.coins+=30;data.capsules+=5;message="Мира: путь в руины открыт. Исследуйте восточную тропу!";}else message=data.bossDefeated?"Мира: вы восстановили первый осколок!":data.rewardClaimed?"Мира: вход в руины находится на востоке.":"Мира: поймано "+data.catches+"/2.";Persist();return;}
 if(Near(11,5)){message="На западе, за оградой, тропа в Мельничную деревню.";return;}
 }if(VisitGuest()||VisitResident()||Meet())return;message="Рядом нет объектов для взаимодействия.";
 }
 void Finish(bool win){if(passFight){EndPassFight(win);return;}if(raid){RaidResult(win);return;}if(arenaStage>=0){FinishDuel(win);return;}mode=Mode.Explore;audioSystem.SetBattle(false);if(win){winUntil=Time.unscaledTime+1;audioSystem.Play(4);}if(win){int xp=bossBattle&&data.zone>=8?175+25*(data.zone-8):bossBattle?(bossChapter==2?140:80):8+enemy.Level*3;int coins=bossBattle&&data.zone>=8?200+50*(data.zone-8):bossBattle?(bossChapter==2?180:100):5+enemy.Level;if(J.ending==1&&World.Outside(data.zone))Pack.herbs++;coins+=J.ending==3?3:J.ending==2?2:0;data.wins++;data.coins+=coins;message="Победа! +"+coins+" монет, +"+xp+" опыта.";if(Ally.Gain(xp))message+=" Новый уровень!";int formerSpecies=Ally.SpeciesId;if(Ally.TryEvolve()){Celebrate(2,formerSpecies,Ally.SpeciesId,"Эволюция! "+Ally.DisplayName);Record(Ally,true);message+=" Эволюция: "+Ally.DisplayName+"!";}if(bossBattle&&data.zone>=8){EchoVictory();}else if(bossBattle){if(bossChapter==2){data.northBoss=true;message="Второй осколок восстановлен! +180 монет, +3 лекарства.";}else{data.bossDefeated=true;message="Первый осколок восстановлен! Северный путь открыт.";}data.tonics+=3;}
 bool mineral=data.zone==1||data.zone==4||data.zone==7||data.zone==3;
 if(mineral)Pack.ore++;else Pack.herbs++;
 if(Night)Pack.dust++;
 if(!conversation)message+=(mineral?" +1 руда":" +1 трава")+(Night?" +1 искра":"");
 }else{foreach(var c in data.team)c.Heal();data.zone=0;cameraInitialized=false;UpdateWeather();map=World.Create(0);EnsureLandscape();data.x=5;data.y=5;moveAt=-10;region="Долина истоков";message="Отряд вернулся в лагерь.";}Persist();}
 void ApplyEffect(bool toEnemy,Element element,bool guaranteed=false){var condition=Effects.FromElement(element);if(condition==Condition.None||(!guaranteed&&UnityEngine.Random.value>=.28f))return;if(toEnemy){if(enemyTurns>0)return;enemyCondition=condition;enemyTurns=Effects.Duration(condition);}else{if(allyTurns>0)return;allyCondition=condition;allyTurns=Effects.Duration(condition);}message+=" "+Effects.Name(condition)+"!";}
 bool Tick(Creature target,ref Condition condition,ref int turns){if(turns<=0)return false;bool stun=condition==Condition.Stun;int damage=Effects.TickDamage(condition,target.MaxHP);target.HP=Mathf.Max(0,target.HP-damage);if(damage>0)message+=" "+Effects.Name(condition)+": -"+damage+" HP.";if(stun)message+=" Оглушён!";if(--turns==0)condition=Condition.None;return stun;}
 void CheckAlly(){if(Ally.HP==0){int next=data.team.FindIndex(c=>c.HP>0);if(next<0)Finish(false);else{active=next;PrepareActiveVisual();allyCondition=Condition.None;allyTurns=0;message+=" На поле "+Ally.DisplayName;}}}
 bool PlayerStatus(){bool stunned=Tick(Ally,ref allyCondition,ref allyTurns);if(Ally.HP<=0){CheckAlly();if(mode==Mode.Battle)EnemyTurn();return false;}if(stunned){EnemyTurn();return false;}return true;}
 void Capture(){if(pendingReply||pendingWin)return;if(bossBattle){message="Стража нельзя поймать.";return;}if(data.capsules<=0){message="Нет капсул.";return;}if(data.team.Count>=6&&data.reserve.Count>=120){message="Хранилище заполнено.";return;}message="";if(!PlayerStatus())return;data.capsules--;if(UnityEngine.Random.value<Pack.Catch(Rules.CaptureChance(enemy))){bool stored=data.team.Count>=6;if(stored)data.reserve.Add(enemy);else data.team.Add(enemy);Record(enemy,true);data.catches++;Celebrate(1,enemy.SpeciesId,enemy.SpeciesId,"Пойман "+enemy.DisplayName+"!");mode=Mode.Explore;audioSystem.SetBattle(false);audioSystem.Play(3);message="Пойман "+enemy.DisplayName+(stored?"! Отправлен в хранилище.":"!");Persist();}else{message="Существо вырвалось!";EnemyTurn();if(mode==Mode.Battle)Celebrate(3,enemy.SpeciesId,enemy.SpeciesId,"Существо вырвалось!");}}
 Vector2 HeroRenderPosition(){if(pad||driftPos.sqrMagnitude>0)return new Vector2(data.x,data.y)+driftPos;float p=Mathf.Clamp01((Time.unscaledTime-moveAt)/(Mounted?.095f:.13f));return Vector2.Lerp(previous,new Vector2(data.x,data.y),Mathf.SmoothStep(0,1,p));}
 void UpdateCamera(){Vector2 pos=HeroRenderPosition()+axis*1.35f;Vector2 goal=new Vector2(Mathf.Clamp(pos.x-9,0,MapW-19),Mathf.Clamp(pos.y-6,0,MapH-12));if(!cameraInitialized||cameraZone!=data.zone||(cameraOrigin-goal).sqrMagnitude>9){cameraOrigin=goal;cameraVelocity=Vector2.zero;cameraZone=data.zone;cameraInitialized=true;}else cameraOrigin=Vector2.SmoothDamp(cameraOrigin,goal,ref cameraVelocity,.13f,25f,Time.unscaledDeltaTime);cameraOrigin.x=Mathf.Clamp(cameraOrigin.x,0,MapW-19);cameraOrigin.y=Mathf.Clamp(cameraOrigin.y,0,MapH-12);float clock=data.worldSteps%240/240f;float targetShade=Mathf.Abs(Mathf.Cos(clock*2*Mathf.PI));dayShade=Mathf.MoveTowards(dayShade,targetShade,Time.unscaledDeltaTime*2);nightBlend=Mathf.MoveTowards(nightBlend,Night?1:0,Time.unscaledDeltaTime*1.6f);}
 void Update(){if(mode!=Mode.Explore||chartOpen||home||conversation){axis=Vector2.zero;pad=false;}if(chartOpen){dx=dy=0;return;}if(home||conversation)return;if(mode==Mode.Pair){PairTick();return;}if(mode==Mode.Explore)UpdateCamera();if(Celebrating){dx=dy=0;return;}if(mode==Mode.Explore&&Time.unscaledTime-transitionAt<.6f){dx=dy=0;return;}if(mode==Mode.Battle){if(displayAllyID!=Ally.SpeciesId){displayAllyHP=Ally.HP;displayAllyID=Ally.SpeciesId;}if(displayEnemyID!=enemy.SpeciesId){displayEnemyHP=enemy.HP;displayEnemyID=enemy.SpeciesId;}displayAllyHP=Mathf.MoveTowards(displayAllyHP,Ally.HP,Time.unscaledDeltaTime*90);displayEnemyHP=Mathf.MoveTowards(displayEnemyHP,enemy.HP,Time.unscaledDeltaTime*90);}if(mode==Mode.Battle&&Time.unscaledTime>=replyAt){if(pendingKnockout){pendingKnockout=false;CheckAlly();}
 else if(pendingWin){pendingWin=false;Finish(true);}else if(pendingReply){pendingReply=false;EnemyTurn();}}if(mode!=Mode.Explore){dx=dy=0;return;}WildlifeTick();if(pad){
 float delta=Mathf.Min(.04f,Time.unscaledDeltaTime)*(Mounted?9:6);
 Slide(0,axis.x*delta);Slide(1,axis.y*delta);return;}
 if(walking){WalkStep();return;}if(Time.unscaledTime>=nextMove&&(dx!=0||dy!=0)){Move(dx,dy);nextMove=Time.unscaledTime+(Mounted?.105f:.15f);} }
 void OnApplicationFocus(bool focus){if(!focus){CancelWalk();dx=dy=0;}}
 void Direction(Rect r,string s,int x,int y){GUI.DrawTexture(r,compass[y<0?0:y>0?1:x<0?2:3,dx==x&&dy==y?1:0],ScaleMode.ScaleToFit);if(Time.unscaledTime-transitionAt<.6f)return;var e=Event.current;if(e.type==EventType.MouseDown&&r.Contains(e.mousePosition)){CancelWalk();if(dx==0&&dy==0)holdStart=Time.unscaledTime;dx=x;dy=y;Move(x,y);nextMove=Time.unscaledTime+.15f;e.Use();}}
 void Styles(){if(title!=null)return;title=new GUIStyle(GUI.skin.label){fontSize=26,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,wordWrap=true};title.normal.textColor=Art.C("f4e8cc");label=new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true};label.normal.textColor=Art.C("e5eee2");
 panelStyle=new GUIStyle(GUI.skin.box){border=new RectOffset(12,12,12,12),padding=new RectOffset(0,0,0,0)};panelStyle.normal.background=panelTexture;
 cardStyle=new GUIStyle(panelStyle);
 button=new GUIStyle(GUI.skin.button){fontSize=18,fontStyle=FontStyle.Bold,wordWrap=true,border=new RectOffset(14,14,13,16),padding=new RectOffset(8,8,4,4)};
 button.normal.background=Visuals.Enamel(Art.C("16736c"));button.hover.background=Visuals.Enamel(Art.C("2b9382"));button.active.background=Visuals.Enamel(Art.C("176662"),true);button.focused.background=button.hover.background;button.normal.textColor=Art.C("f6e8cd");button.hover.textColor=Color.white;button.active.textColor=Color.white;button.focused.textColor=Color.white;battleButtons=new GUIStyle[12];for(int i=0;i<12;i++){Color tint=i<8?Color.Lerp(Visuals.ElementColor((Element)i),Art.C("162b40"),.49f):Art.C(i==8?"786040":i==9?"42395c":i==10?"32616a":"384c71");var s=new GUIStyle(button){fontSize=15,padding=new RectOffset(3,3,1,1)};s.normal.background=Visuals.Enamel(tint);s.hover.background=Visuals.Enamel(Color.Lerp(tint,Color.white,.18f));s.active.background=Visuals.Enamel(tint,true);s.focused.background=s.hover.background;battleButtons[i]=s;}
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
      if(!outdoor&&baseKind==10&&floors)InteriorTile(tileRect,wx,wy);else if(!outdoor){var floor=baseKind==10?interiorFloors[ArtZone,v]:ground[snow,baseKind,v];GUI.DrawTexture(tileRect,floor);}
      TrailDetails(wx,wy,k,tileRect);
      if(k==World.Bridge)GUI.DrawTexture(tileRect,bridgeDeck);
      if(k==World.Rug)GUI.DrawTexture(tileRect,carpets[data.zone==4?1:0]);
      int seed=(wx*47+wy*73+wx*wy*13)%31;
      if(k==4&&outdoor)GrassAt(wx,wy,ox,oy,pos,snow,false);
      if(k==World.Garden&&outdoor&&snow==0){GUI.DrawTexture(new Rect(x*38-4,y*38+21,46,16),shortShadow);GroveSprite((wx+wy)%3==0?15:(wx+wy)%3==1?13:12,new Rect(x*38-2,y*38-4,42,40));}
      else if(k==World.Garden)GUI.DrawTexture(new Rect(x*38-4,y*38-12,46,54),items[11]??sceneProps[snow,World.Garden]);
      if(outdoor&&snow==0&&k==0&&seed<8){
          float span=19+(wx*7+wy*3)%14;
          GroveSprite(seed<2?9:seed==2?15:seed==3?12:13,new Rect(x*38+18-span*.5f,y*38+32-span,span,span),wx%2==0);
      }else if(outdoor&&k==0&&seed<8){int decor=seed<4?0:seed<7?1:2;GUI.DrawTexture(new Rect(x*38+5,y*38+7,27,27),snow==0&&seed%3==0?(items[8+decor]??decorations[snow,decor,v]):decorations[snow,decor,v]);}
      if(k==3&&seed<3){float drift=Mathf.Sin(Time.unscaledTime*1.5f+wx+wy)*2;GUI.DrawTexture(new Rect(x*38+7+drift,y*38+8,26,26),decorations[0,3,(wx+wy)%4]);}
      if(k==3&&detail>0){
          if(outdoor&&weather==1&&seed%3==0)
              RainRing(tileRect.x+11+seed%17,tileRect.y+10+(wx*7+wy*3)%18,wx*31+wy*17,24);
          if(outdoor&&seed<4&&(weather==1||data.worldSteps%120<28||data.zone==6)){
              float drift=13*Mathf.Sin(Time.unscaledTime*.54f+wx);
              DrawGlow(new Rect(x*38-50+drift,y*38-13,134,40),new Color(.72f,.94f,1,.26f));
          }
          for(int ripple=0;ripple<2;ripple++){float q=Mathf.Repeat(Time.unscaledTime*.45f+wx*.19f+wy*.29f+ripple*.5f,1f);float width=5+q*18;Fill(new Rect(x*38+19-width/2,y*38+12+ripple*13,width,1),new Color(.7f,.93f,.89f,Mathf.Sin(q*Mathf.PI)*.45f));}}
   }
   Footpath(ox,oy);DrawTrack(ox,oy);bool heroDrawn=false;
   int minX=Mathf.Max(0,Mathf.FloorToInt(ox)-1),maxX=Mathf.Min(MapW-1,Mathf.CeilToInt(ox+19));int minY=Mathf.Max(0,Mathf.FloorToInt(oy)-1),maxY=Mathf.Min(MapH-1,Mathf.CeilToInt(oy+12));
   for(int wy=minY;wy<=maxY;wy++)for(int wx=minX;wx<=maxX;wx++){int k=map[wx,wy];if(k==2||k==5||k==6||k==8||k==11||k==12||k==14||k==World.House||k==World.Column){float px=(wx-ox)*38+19,py=(wy-oy)*38+31;bool sun=outdoor&&!Night&&weather==0;
        float shadowLength=sun?28+dayShade*48:22;
        float offset=sun?Mathf.Cos(data.worldSteps%240*Mathf.PI/120f)*15:0;
        GUI.DrawTexture(new Rect(px-31+offset,py-10,62,shadowLength),sun?longShadow:shortShadow);}}
   for(int wy=minY;wy<=maxY;wy++){
      DrawSupplies(ox,oy,wy);
      if(outdoor)HerdRow(wy,ox,oy);
      if(outdoor&&wy==Resident.y)DrawResident(ox,oy);if(outdoor&&wy==Guest.y)DrawGuest(ox,oy);
      if(!heroDrawn&&pos.y<wy){DrawHero(pos,ox,oy,frame);heroDrawn=true;}
      // Paint the previous row's fringe just after the traveller's boots.
      if(outdoor&&wy>0)for(int gx=minX;gx<=maxX;gx++)
          if(map[gx,wy-1]==4)GrassAt(gx,wy-1,ox,oy,pos,snow,true);
      for(int wx=minX;wx<=maxX;wx++){
        int k=map[wx,wy];if(k==7&&data.zone>=8){EchoIcons(wx,wy,ox,oy);continue;}if(k==7&&data.zone>=5){DrawFind(wx,wy,ox,oy);continue;}int variant=(wx*17+wy*31)%4;if(k==World.Footprint&&data.zone==2){GUI.DrawTexture(new Rect((wx-ox)*38,(wy-oy)*38-6,38,44),items[wx%3==0?15:14]??shortShadow);continue;}if(k==World.Footprint||k==World.Bridge||k==World.Garden||k==World.Rug)continue;Texture2D sprite=k==World.House?regionProps[ArtZone,5,variant]:k>=15?sceneProps[snow,k]:regionProps[ArtZone,k,variant]??props[snow,k,variant];sprite=Scenery(k,wx,wy,sprite);if(sprite==null)continue;
        bool building=outdoor&&(k==5||k==6||k==8||k==World.House);
        int cell=ScenicCell(k,wx,wy);float w=k==2?69+(wx*149+wy*317+wx*wy*41)%23:k==11?44:k==9?38:building?104:k==World.Fence?42:k==World.Lamp?32:k==World.Bookshelf?42:k==World.Column?42:50;float h=cell>=0?w*(cell<4?.94f:1f):w*sprite.height/sprite.width;
        float sway=k==2&&outdoor?Mathf.Sin(Time.unscaledTime*1.6f+wx*.7f+wy)*1.5f:0;
        var spriteRect=new Rect((wx-ox)*38+19-w/2+sway,(wy-oy)*38+39-h,w,h);
        // Include the head and shoulders when several canopies overlap the same tile.
        var heroBounds=new Rect((pos.x-ox)*38+2,(pos.y-oy)*38-11,34,47);
        Color oldTint=GUI.color;
        if(heroDrawn&&(building||k==2||k==World.Column)&&spriteRect.Overlaps(heroBounds))GUI.color=new Color(oldTint.r,oldTint.g,oldTint.b,oldTint.a*(k==2?.18f:.34f));
        if(outdoor&&k==9)VillageFriend((wx-ox)*38,(wy-oy)*38,3);
        else if(data.zone==0&&k==7)GroveSprite(10,new Rect((wx-ox)*38-3,(wy-oy)*38-13,44,50));
        else ScenicSprite(spriteRect,cell,sprite);GUI.color=oldTint;
        if(outdoor&&k==2&&Near(wx,wy)&&World.Passage(map,wx,wy,wx-data.x,wy-data.y))
            DrawGlow(new Rect((wx-ox)*38+6,(wy-oy)*38+14,26,26),Art.C("baff85"));
        if(data.zone==5&&wx==12&&wy==5)Mill(spriteRect.xMax-10,spriteRect.yMax-26);if(k==9&&Mathf.Abs(data.x-wx)+Mathf.Abs(data.y-wy)<=2){float markerY=(wy-oy)*38+39-h+Mathf.Sin(Time.unscaledTime*3)*2;GUI.DrawTexture(new Rect((wx-ox)*38+10,markerY,18,18),icons[5]);}
      }
   }
   if(!heroDrawn)DrawHero(pos,ox,oy,frame);GUI.DrawTexture(new Rect(0,0,722,456),lightMask);
   if(outdoor&&!Night){for(int i=0;i<12;i++){float px=(i*89+Time.unscaledTime*4)%722,py=(i*43+Mathf.Sin(Time.unscaledTime+i)*7+456)%456;Fill(new Rect(px,py,2,2),new Color(1f,.89f,.55f,.5f));}}
   if(outdoor&&Night){for(int i=0;i<18;i++){float px=(i*127+Mathf.Sin(Time.unscaledTime+i)*12+722)%722,py=(i*59+Mathf.Cos(Time.unscaledTime*.8f+i)*9+456)%456;DrawGlow(new Rect(px-10,py-10,20,20),new Color(.75f,1f,.4f,.55f+Mathf.Sin(Time.unscaledTime*2+i)*.3f));}}GUI.EndGroup();
 }
 int TerrainKind(int x,int y){int k=map[x,y];return k==2?0:k==5||k==6||k==7||k==8||k==9||k==12||k==14?1:k;}
 void DrawTerrainEdges(Rect r,int x,int y,int kind,int snow,int variant){for(int d=0;d<4;d++){int nx=x+edgeSteps[d].x,ny=y+edgeSteps[d].y;if(nx<0||nx>=MapW||ny<0||ny>=MapH)continue;int n=TerrainKind(nx,ny),type=-1;bool neighborGrass=n==0||n==4;if(kind==3&&n!=3)type=2;else if(kind==1&&neighborGrass)type=1;if(type>=0)GUI.DrawTexture(r,terrainEdges[snow,d,type,variant]);}}
 void DrawNightLights(float ox,float oy){GUI.BeginGroup(new Rect(20,50,722,456));for(int wy=Mathf.Max(0,Mathf.FloorToInt(oy));wy<Mathf.Min(MapH,Mathf.CeilToInt(oy+12));wy++)for(int wx=Mathf.Max(0,Mathf.FloorToInt(ox));wx<Mathf.Min(MapW,Mathf.CeilToInt(ox+19));wx++){float x=wx-ox,y=wy-oy;int k=map[wx,wy];if(k!=5&&k!=6&&k!=8&&k!=12&&k!=14&&k!=World.Lamp&&k!=World.House)continue;float px=x*38+19,py=y*38+(k==World.Lamp?13:5);Color light=k==12||k==14?new Color(.25f,.85f,1f,.5f):new Color(1f,.69f,.25f,.45f);light.a*=nightBlend*(.85f+.15f*Mathf.Sin(Time.unscaledTime*3+wx+wy));if(detail>0&&(k==5||k==6||k==8||k==World.House)){
     DrawGlow(new Rect(px-52,py+13,104,48),new Color(1,.63f,.21f,light.a*.88f));
     for(int side=-1;side<=1;side+=2)DrawGlow(new Rect(px+side*28-16,py-16,32,32),light);
 }DrawGlow(new Rect(px-42,py-42,84,84),light);DrawGlow(new Rect(px-12,py-12,24,24),light);}GUI.EndGroup();}
 void DrawGlow(Rect rect,Color color){Color before=GUI.color;GUI.color=color;GUI.DrawTexture(rect,glow);GUI.color=before;}
 void DrawHero(Vector2 pos,float ox,float oy,int frame){
 if(!Mounted&&detail>0&&data.team.Count>0){
    float px=(pos.x-ox)*38-18,py=(pos.y-oy)*38+13;
    GUI.DrawTexture(new Rect(px,py+17,28,10),shortShadow);
    GUI.DrawTexture(new Rect(px,py-3+Mathf.Sin(Time.unscaledTime*4)*2,28,28),Companion());
 }
 GUI.DrawTexture(new Rect((pos.x-ox)*38-2,(pos.y-oy)*38+22,42,18),shortShadow);Traveller(pos,ox,oy,frame);}
 void PrepareActiveVisual(){creatureAnimation.Retain(Ally.SpeciesId,enemy.SpeciesId);creatureAnimation.Prepare(Ally.SpeciesId);displayAllyID=Ally.SpeciesId;displayAllyHP=Ally.HP;}
 void DrawCombatCreature(Creature creature,Rect r,bool ally,float phase){
    if(creature.Rare){
        for(int i=0;i<5;i++){
            float angle=i*1.257f+Time.unscaledTime;
            DrawGlow(new Rect(r.center.x+Mathf.Cos(angle)*r.width*.45f-10,r.center.y+Mathf.Sin(angle)*r.height*.43f-10,20,20),new Color(1,.82f,.24f,.86f));
        }
    }
    if(!ally&&bossBattle)r=new Rect(r.x-15,166,196,196);
    GUI.DrawTexture(new Rect(r.x+r.width*.11f,r.yMax-26,r.width*.78f,28),shortShadow);
    bool target=ally?animSide==-1:animSide==1;
    float hit=target&&phase>.45f&&phase<1?Mathf.Sin((phase-.45f)/.55f*Mathf.PI):0;
    bool attacking=!target&&phase<1&&phase>0;var sprite=CombatFrame(creature,ally,attacking,hit>0,phase);float breathing=Mathf.Sin(Time.unscaledTime*2.7f+(ally?0:1.9f))*1;
    r.x+=hit*(Mathf.Sin(phase*65)*8+(ally?-1:1)*(ultimate?43:23));r.y-=breathing;r.height+=breathing;
    Color old=GUI.color;GUI.color=Color.Lerp(Color.white,new Color(1,.58f,.52f,1),hit*.7f);
    DrawFacing(r,sprite,ally);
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
    if(lastSkill)Burst(end.x,end.y,p,effectElement,ultimate);if(p>.5f){float q=(p-.5f)*2;DrawGlow(new Rect(end.x-35-q*35,end.y-35-q*35,70+q*70,70+q*70),color);}
 }
 void Celebrate(int kind,int before,int after,string caption){rareCelebration=kind==2?Ally.Rare:enemy.Rare;celebrationKind=kind;celebrationBefore=before;celebrationAfter=after;celebrationText=caption;celebrationAt=Time.unscaledTime;dx=dy=0;}
 void DrawCelebration(){
    float p=Mathf.Clamp01((Time.unscaledTime-celebrationAt)/CelebrationDuration);
    SkyStage(new Rect(0,48,960,492));
    Fill(new Rect(0,48,960,492),new Color(.03f,.07f,.13f,.72f));
    Color accent=Visuals.ElementColor(Rules.Dex[celebrationAfter].Type);
    float pulse=.55f+.4f*Mathf.Sin(p*Mathf.PI);
    DrawGlow(new Rect(270,60,420,420),new Color(accent.r,accent.g,accent.b,pulse));
    for(int i=0;i<24;i++){float angle=i*Mathf.PI/12+p*5;float radius=45+Mathf.Sin(p*Mathf.PI)*(80+i%3*12);float x=480+Mathf.Cos(angle)*radius,y=255+Mathf.Sin(angle)*radius;Color old=GUI.color;GUI.color=new Color(1,1,1,Mathf.Sin(p*Mathf.PI));GUI.DrawTexture(new Rect(x-7,y-7,14,14),particles[(int)Rules.Dex[celebrationAfter].Type,i%2]);GUI.color=old;}
    if(celebrationKind==2){
      int id=p<.48f?celebrationBefore:celebrationAfter;float size=180+Mathf.Sin(p*Mathf.PI)*28;
      GUI.DrawTexture(new Rect(480-size/2,250-size/2,size,size),creatureAnimation.Frame(id,CreatureAnimation.Motion.Evolve,CreatureAnimation.Sample(p<.48f?p/.48f:(p-.48f)/.52f),rareCelebration),ScaleMode.ScaleToFit);
      Burst(480,240,p,Rules.Dex[celebrationAfter].Type,true);float flash=Mathf.Max(0,1-Mathf.Abs(p-.48f)*12);DrawGlow(new Rect(300,70,360,360),new Color(1,1,1,flash));
    }else{
      Throw(p);bool escaped=celebrationKind==3;float size=p<.38f?160:escaped&&p>.7f?Mathf.Lerp(28,160,(p-.7f)/.3f):0;
      if(size>0)GUI.DrawTexture(new Rect(480-size/2,250-size/2,size,size),creatureAnimation.Frame(celebrationAfter,p<.38f?CreatureAnimation.Motion.Capture:CreatureAnimation.Motion.Dodge,CreatureAnimation.Sample(p<.38f?p/.38f:(p-.7f)/.3f),rareCelebration),ScaleMode.ScaleToFit);
      float bounce=Mathf.Sin(p*Mathf.PI*9)*Mathf.Sin(p*Mathf.PI)*12;
      if(p>.76f&&!escaped)GUI.DrawTexture(new Rect(402,170,156,156),creatureAnimation.Frame(celebrationAfter,CreatureAnimation.Motion.Joy,CreatureAnimation.Sample((p-.76f)/.24f),rareCelebration));
      if(p>.24f&&(escaped||p<=.76f))GUI.DrawTexture(new Rect(450,225+bounce,60,60),icons[1]);
    }
    Panel(new Rect(100,421,760,85));Portrait(celebrationAfter,new Rect(116,435,56,56),rareCelebration);GUI.Label(new Rect(179,430,661,48),celebrationKind==2&&p<.48f?"Существо меняется…":p<.5f&&celebrationKind!=2?"Капсула активирована…":celebrationText,title);
    Text(380,478,300,22,"Нажмите, чтобы продолжить");
    if(p>.55f&&Event.current.type==EventType.MouseDown){celebrationAt=-10;Event.current.Use();}
 }
 void DrawWeather(){GUI.BeginGroup(new Rect(20,50,722,456));bool snow=weather==2;float time=Time.unscaledTime;int count=(snow?14:20)*(detail+1);for(int i=0;i<count;i++){float speed=snow?25+i%7*6:190+i%5*35;float x=Mathf.Repeat(i*71+time*(snow?12:65)+Mathf.Sin(time+i)*(snow?12:0),722);float y=Mathf.Repeat(i*43+time*speed,456);float size=snow?5+i%4*2:8+i%3*3;Color old=GUI.color;GUI.color=new Color(1,1,1,.28f+i%4*.13f);GUI.DrawTexture(new Rect(x,y,size,snow?size:size*1.6f),weatherSprites[snow?1:0]);GUI.color=old;}GUI.EndGroup();}
 GUIStyle hudLine;
 void HudText(float x,float y,float width,string value){
    if(hudLine==null)hudLine=new GUIStyle(label){wordWrap=false,alignment=TextAnchor.MiddleLeft};
    var content=new GUIContent(value);
    hudLine.fontSize=17;
    while(hudLine.fontSize>11&&hudLine.CalcSize(content).x>width)hudLine.fontSize--;
    GUI.Label(new Rect(x,y,width,22),content,hudLine);
 }
 void HudRow(float x,float y,int icon,string s){
    GUI.DrawTexture(new Rect(x,y,20,20),icons[icon]);
    HudText(x+23,y,163,s);
 }
 void Text(float x,float y,float w,float h,string s){GUI.Label(new Rect(x,y,w,h),s,label);}
 bool Btn(float x,float y,float w,float h,string s)=>GUI.Button(new Rect(x,y,w,h),s,button);
 bool BattleBtn(float x,float y,float w,float h,string s,int style)=>GUI.Button(new Rect(x,y,w,h),s,battleButtons[style]);
 void Fill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void Bar(float x,float y,float w,float value,Color color){Fill(new Rect(x-1,y-1,w+2,11),Art.C("a48a61"));Fill(new Rect(x,y,w,9),Art.C("142436"));float filled=w*Mathf.Clamp01(value);if(filled>0){Fill(new Rect(x,y,filled,9),Color.Lerp(color,Art.C("243a45"),.25f));Fill(new Rect(x,y,filled,3),Color.Lerp(color,Color.white,.4f));}}
 void OnGUI(){if(Event.current.rawType==EventType.MouseUp){pad=false;axis=Vector2.zero;dx=dy=0;}GUI.enabled=true;Styles();var safe=Screen.safeArea;float scale=Mathf.Min(safe.width/960f,safe.height/540f);if(scale<=0)return;GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x+(safe.width-960*scale)/2,Screen.height-safe.yMax+(safe.height-540*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));Fill(new Rect(0,0,960,540),Art.C("101f30"));Page();if(home){Home();return;}if(mode==Mode.Crossing){PassPage();return;}if(mode==Mode.Album){Album();return;}if(mode==Mode.Observation){ObservationPage();return;}if(mode==Mode.Entry&&!Celebrating){Fieldbook();return;}if(mode==Mode.Starter)SkyStage(new Rect(0,0,960,540));Panel(new Rect(12,4,936,43));GUI.DrawTexture(new Rect(23,11,26,26),icons[5]);GUI.DrawTexture(new Rect(911,11,26,26),icons[5]);GUI.Label(new Rect(0,5,960,40),"ENTERMON  /  ОСКОЛКИ МИРА",title);if(Celebrating){DrawCelebration();return;}
 if(mode==Mode.Starter){Panel(new Rect(25,54,910,45));Text(42,65,880,30,"Долина пробуждается. Выберите своего первого спутника.");for(int i=0;i<3;i++){float x=30+i*305;var c=Rules.Dex[i];cardStyle.normal.background=cardTextures[i];GUI.Box(new Rect(x,108,290,389),GUIContent.none,cardStyle);GUI.DrawTexture(new Rect(x+10,118,270,160),arenas[0],ScaleMode.ScaleAndCrop);Portrait(i,new Rect(x+18,125,51,51));float bob=Mathf.Sin(Time.unscaledTime*2+i)*3;GUI.DrawTexture(new Rect(x+65,118+bob,160,160),creatureAnimation.Frame(i,CreatureAnimation.Motion.Idle,CreatureAnimation.Loop(CreatureAnimation.Motion.Idle,Time.unscaledTime,i)),ScaleMode.ScaleToFit);Fill(new Rect(x+16,282,258,3),Visuals.ElementColor(c.Type));Text(x+20,291,250,122,c.Name+" · "+Rules.ElementName(c.Type)+"\n"+c.Description+"\n"+c.Move);if(Btn(x+20,426,250,52,"Выбрать"))StartWith(i);}return;}
 if(mode==Mode.Explore){Vector2 pos=HeroRenderPosition();float ox=cameraOrigin.x,oy=cameraOrigin.y;float progress=Mathf.Clamp01((Time.unscaledTime-moveAt)/.13f);int frame=axis.sqrMagnitude>.01f?1+(int)(Time.unscaledTime*9)%2:progress<1?1+steps%2:0;var normalMatrix=GUI.matrix;
 const float zoom=960f/722;
 float pan=Mathf.Clamp((pos.y-oy-4)*12,0,456*zoom-540);
 GUI.matrix=normalMatrix*Matrix4x4.TRS(new Vector3(-20*zoom,-50*zoom-pan,0),Quaternion.identity,new Vector3(zoom,zoom,1));
 DrawMap(ox,oy,pos,frame);Atmosphere();if((World.Outside(data.zone))&&nightBlend>.01f){Fill(new Rect(20,50,722,456),new Color(.06f,.12f,.29f,.42f*nightBlend));DrawNightLights(ox,oy);}if(weather>0&&(World.Outside(data.zone)))DrawWeather();
 LivingLight();GUI.matrix=normalMatrix;if(conversation){if(promptAct>=0)ChoicePanel();else Dialogue();return;}if(ChartUI())return;RoamHud();
 bool transitioning=Time.unscaledTime-transitionAt<.6f;GUI.enabled=!transitioning;LocalActivity();Color controls=GUI.color;
 if(pos.x-ox>13&&pos.y-oy>7)GUI.color=new Color(1,1,1,.36f);
 if(BattleBtn(773,364,171,66,"Действие",1)){
 CancelWalk();bool speaking=((data.zone==0||data.zone==3)&&Near(9,6))||(data.zone==2&&Near(8,3));
 Interact();
 if(speaking&&mode==Mode.Explore){conversation=true;dx=dy=0;}
 }if(Btn(724,439,104,55,"Отряд")){CancelWalk();mode=Mode.Dex;}if(Btn(834,439,110,55,"Журнал")){CancelWalk();mode=Mode.Journal;}GUI.color=controls;if(!transitioning)TapAnimal(zoom,pan);Ribbon(new Rect(12,501,932,35));ScriptLine(new Rect(24,503,906,31),message,17,"fff1cb");GUI.enabled=true;float fade=1-Mathf.Clamp01((Time.unscaledTime-transitionAt)/.6f);if(fade>0){Fill(new Rect(0,0,960,540),new Color(.04f,.08f,.13f,fade));GUI.Label(new Rect(30,245,900,50),region,title);}return;}
 if(mode==Mode.Shop){Market();return;}
 if(mode==Mode.LeaguePage){LeaguePage();return;}
 if(mode==Mode.Adventure){JourneyPage();return;}
 if(mode==Mode.Pair){PairScene();return;}
 if(mode==Mode.Journal){
 if(!showErrands&&Btn(55,251,526,56,"Перевал красных клёнов   •   В поход")){passNews="";mode=Mode.Crossing;return;}
 if(!showErrands&&Btn(643,362,260,55,"Альбом   •   "+J.album.Count)){leaf=J.album.Count-1;mode=Mode.Album;return;}
 if(!showErrands&&Btn(643,299,260,55,"Приключения")){OpenJourney(0);return;}
 if(showErrands){EchoJournal();return;}
 if(data.northBoss&&Btn(643,230,260,58,"Хроника маяка")){showErrands=true;return;}
 if(Btn(643,154,260,64,Circuit.champion?"Лига • Чемпион":"Лига арен • "+Circuit.Count+"/8")){
     arenaReport="";arenaChoice=Circuit.Count==8?8:data.zone>=8?0:data.zone;mode=Mode.LeaguePage;return;
 }
 Portrait(Ally,new Rect(51,80,62,62));if(Btn(680,62,254,48,"Графика · "+profiles[detail])){home=settings=true;return;}GUI.Label(new Rect(30,75,620,50),"Журнал экспедиции",title);ScriptLine(new Rect(60,133,558,110),"Регион: "+region+"\nПобеды: "+data.wins+" · Поймано: "+data.catches+"\n"+(data.quest==0?"Поговорите с Мирой у восточной тропы.":data.rewardClaimed?"Задание Миры выполнено.":"Задание Миры: поймать двух существ ("+data.catches+"/2)."),17,"e5eee2");Text(60,314,567,106,data.northBoss?Story.Objective(data.zone):data.bossDefeated?"Глава II: северный путь через южные ворота долины.":data.rewardClaimed?"Глава I: победите стража Кристальных руин.":"Глава I: первые спутники.");if(Btn(590,430,300,60,data.muted?"Звук: выкл.":"Звук: вкл.")){data.muted=!data.muted;audioSystem.SetMuted(data.muted);Persist();}if(Btn(300,430,260,60,"Бестиарий")){mode=Mode.Catalog;catalogPage=0;}if(Btn(60,430,200,60,"Назад"))mode=Mode.Explore;return;}
 if(mode==Mode.Bag){WorkshopPage();return;}
 if(mode==Mode.Catalog){SkyStage(new Rect(0,49,960,491),2);Fill(new Rect(0,49,960,491),new Color(.02f,.06f,.12f,.62f));GUI.Label(new Rect(30,55,900,45),ProgressText(),title);for(int j=0;j<6;j++){int id=catalogPage*6+j;float x=30+(j%3)*305,y=110+(j/3)*165;Panel(new Rect(x,y,290,150));bool seen=Seen(id),owned=Owned(id);if(seen){
    var tint=Visuals.ElementColor(Rules.Dex[id].Type);
    Fill(new Rect(x+9,y+10,4,130),tint);
    DrawGlow(new Rect(x+5,y+5,128,128),Color.Lerp(tint,Color.clear,.6f));
    Portrait(id,new Rect(x+22,y+26,94,94),Sparkle(id));
    if(GUI.Button(new Rect(x,y,290,150),GUIContent.none,GUIStyle.none)){OpenEntry(id);}
 }
    ScriptLine(new Rect(x+130,y+13,144,20),"№ "+(id+1).ToString("000"),14,"dcbf84",true);
    if(seen){
        ScriptLine(new Rect(x+130,y+36,148,44),Rules.Dex[id].Name,19,"fff0ce",true);
        ScriptLine(new Rect(x+130,y+79,148,25),Rules.ElementName(Rules.Dex[id].Type),16,"d3e6dc");
        ScriptLine(new Rect(x+130,y+106,146,26),Sparkle(id)?"★ Редкий":owned?"Пойман":"Встречен",15,Sparkle(id)?"ffce77":"8ed4c2",true);
    }else{
        GUI.DrawTexture(new Rect(x+38,y+42,64,64),icons[5]);
        ScriptLine(new Rect(x+130,y+41,143,80),Habitat(id),16,"c8d6d3");
    }
 }if(Btn(30,460,180,45,"Назад"))mode=Mode.Journal;if(Btn(724,460,201,45,catalogPage<10?"К видам 61–120":"К видам 1–60"))catalogPage=catalogPage<10?10:0;if(Btn(280,460,180,45,"Предыдущая"))catalogPage=Mathf.Max(0,catalogPage-1);if(Btn(500,460,180,45,"Следующая"))catalogPage=Mathf.Min((Rules.Dex.Length-1)/6,catalogPage+1);return;}
 if(mode==Mode.Reserve){Text(35,60,890,35,"Хранилище · "+data.reserve.Count+"/120 · Замена активного спутника");int maxPage=Mathf.Max(0,(data.reserve.Count-1)/5);reservePage=Mathf.Clamp(reservePage,0,maxPage);for(int i=0;i<5;i++){int j=reservePage*5+i;if(j>=data.reserve.Count)break;var creature=data.reserve[j];float y=110+i*65;Portrait(creature,new Rect(37,y+2,53,53));Text(110,y,620,60,creature.DisplayName+" · Ур. "+creature.Level+" · HP "+creature.HP+"/"+creature.MaxHP);GUI.enabled=creature.HP>0;if(Btn(730,y,190,55,"В отряд")){if(data.team.Count<6){data.team.Add(creature);data.reserve.RemoveAt(j);}else{data.reserve[j]=data.team[active];data.team[active]=creature;}Persist();GUI.enabled=true;break;}GUI.enabled=true;}if(Btn(35,460,180,50,"Назад"))mode=Mode.Dex;if(Btn(240,460,180,50,"←"))reservePage=Mathf.Max(0,reservePage-1);if(Btn(450,460,180,50,"→"))reservePage=Mathf.Min(maxPage,reservePage+1);return;}
 if(mode==Mode.Dex){Text(35,60,870,35,"Ваш отряд · "+data.team.Count+"/6");for(int i=0;i<data.team.Count;i++){var c=data.team[i];float y=105+i*60;Fill(new Rect(31,y-1,898,57),new Color(.14f,.38f,.4f,i==active?.65f:.22f));Portrait(c,new Rect(37,y+2,49,49));Text(105,y,620,55,c.DisplayName+" / "+Rules.ElementName(c.Data.Type)+" / Ур. "+c.Level+" / HP "+c.HP+"/"+c.MaxHP);if(Btn(760,y,160,50,i==active?"Активный":"Выбрать")&&c.HP>0)active=i;}if(Btn(35,475,210,45,"Рюкзак"))mode=Mode.Bag;if(Btn(500,475,250,45,"Хранилище")){reservePage=0;mode=Mode.Reserve;}if(Btn(760,475,160,45,"Назад")){mode=Mode.Explore;Persist();}return;}
 if(mode==Mode.Battle){if(passFight&&tacticsOpen){StanceGuide();return;}if(chooseSwitch){GUI.Label(new Rect(25,65,910,45),"Выберите спутника",title);for(int i=0;i<data.team.Count;i++){int j=i;var creature=data.team[j];float y=115+j*55;Portrait(creature,new Rect(41,y+3,43,43));Text(101,y,580,50,creature.DisplayName+" · HP "+creature.HP+"/"+creature.MaxHP);GUI.enabled=j!=active&&creature.HP>0;if(Btn(710,y,210,48,"На поле")){active=j;PrepareActiveVisual();chooseSwitch=false;allyTurns=0;allyCondition=Condition.None;message="На поле "+Ally.DisplayName;GUI.enabled=true;EnemyTurn();return;}}GUI.enabled=true;if(Btn(40,460,200,50,"Назад"))chooseSwitch=false;return;}var fixedUi=GUI.matrix;
 float beat=Mathf.Clamp01((Time.unscaledTime-animAt)/.36f);
 if(detail>0&&beat<1){
    float kick=Mathf.Sin(beat*Mathf.PI)*(ultimate?.14f:lastSkill?.085f:.045f);
    float shake=beat>.62f?Mathf.Sin(beat*54)*(1-beat)*9:0;
    GUI.matrix=fixedUi*Matrix4x4.TRS(new Vector3(-(animSide==1?217:748)*kick+shake,-225*kick,0),Quaternion.identity,new Vector3(1+kick,1+kick,1));
 }
 BattleBackdrop();ArenaWeather();ArenaRocks(beat);GUI.DrawTexture(new Rect(0,0,960,365),lightMask);float phase=Mathf.Clamp01((Time.unscaledTime-animAt)/.36f);float lunge=Mathf.Sin(phase*Mathf.PI)*(lastSkill?25:58);float bob=Mathf.Sin(Time.unscaledTime*3)*3;DrawCombatCreature(Ally,new Rect(110+(animSide==1?lunge:0),168+bob,192,192),true,phase);DrawCombatCreature(enemy,new Rect(658-(animSide==-1?lunge:0),170-bob,180,180),false,phase);RimGarden();if(phase>0&&phase<1)DrawAttackEffect(phase);Impact(phase);if(passFight)StanceEffect();GUI.matrix=fixedUi;DuelPanel(Ally,true);DuelPanel(enemy,false);CombatPortraits();BattleReadout();EnemyHint();ConditionBadge(14,allyCondition,allyTurns);ConditionBadge(624,enemyCondition,enemyTurns);Ribbon(new Rect(12,365,936,58));ScriptLine(new Rect(35,370,890,48),message,19,"ffedc8");Panel(new Rect(12,420,936,114));
 CommandBar();GUI.enabled=true;}
 }
}
}
