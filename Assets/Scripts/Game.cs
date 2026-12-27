using System;
using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
public sealed class Game : MonoBehaviour {
 enum Mode { Starter, Explore, Battle, Dex }
 Mode mode;
 [Serializable] sealed class Save { public List<Creature> team=new List<Creature>(); public int x=5,y=5,capsules=8,coins; }
 Save data=new Save(); Creature enemy; int active,steps; bool guard; string message="Выберите первого спутника."; Texture2D[,] tiles; Texture2D hero; Texture2D[] monsters; int[,] map=new int[24,16]; GUIStyle title,label,button; float nextMove; int dx,dy;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){new GameObject("Entermon runtime").AddComponent<Game>();}
 void Awake(){
 Screen.orientation=ScreenOrientation.LandscapeLeft; Application.targetFrameRate=60;
 var cam=new GameObject("Camera").AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Art.C("15262d");cam.orthographic=true;
 tiles=new Texture2D[8,4];for(int i=0;i<8;i++)for(int j=0;j<4;j++)tiles[i,j]=Art.Tile(i,j);
 hero=Art.Hero();monsters=new Texture2D[Rules.Dex.Length];for(int i=0;i<monsters.Length;i++)monsters[i]=Art.Monster(i);
 for(int y=0;y<16;y++)for(int x=0;x<24;x++){int k=0;if(x==0||x==23||y==0||y==15)k=2;else if(x>=17&&x<=20&&y>=3&&y<=9)k=3;else if(y==5||x==5||y==10)k=1;else if((x*13+y*7)%11<2)k=2;else if(x>9&&y>5&&(x+y)%3!=0)k=4;map[x,y]=k;}
 map[3,3]=5;map[4,3]=6;map[7,5]=7;
 try{if(PlayerPrefs.HasKey("entermon.save.1")){var s=JsonUtility.FromJson<Save>(PlayerPrefs.GetString("entermon.save.1"));if(s!=null&&s.team!=null&&s.team.Count>0&&s.x>0&&s.x<23&&s.y>0&&s.y<15&&s.team.TrueForAll(c=>c!=null&&c.SpeciesId>=0&&c.SpeciesId<Rules.Dex.Length)){data=s;mode=Mode.Explore;message="С возвращением в долину." ;}}}catch(Exception){ }
 }
 void Persist(){PlayerPrefs.SetString("entermon.save.1",JsonUtility.ToJson(data));PlayerPrefs.Save();}
 void OnApplicationPause(bool paused){if(paused&&data.team.Count>0&&mode!=Mode.Battle)Persist();}
 Creature Ally=>data.team[active];
 void Move(int x,int y){if(mode!=Mode.Explore)return;int nx=data.x+x,ny=data.y+y;if(nx<1||nx>22||ny<1||ny>14)return;int k=map[nx,ny];if(k==2||k==3||k==5||k==6||k==7)return;data.x=nx;data.y=ny;steps++;if(k==4&&steps>2&&UnityEngine.Random.value<.18f){enemy=new Creature(UnityEngine.Random.Range(0,Rules.Dex.Length),UnityEngine.Random.Range(1,4));mode=Mode.Battle;message="Дикое существо: "+enemy.Data.Name;steps=0;guard=false;}else if(steps%5==0)Persist();}
 void StartWith(int i){data.team.Add(new Creature(i,3));mode=Mode.Explore;message="Исследуйте высокую траву. Медпункт восстанавливает отряд.";Persist();}
 void Interact(){if(Mathf.Abs(data.x-4)+Mathf.Abs(data.y-3)<=1){foreach(var c in data.team)c.Heal();message="Отряд восстановлен.";Persist();}else if(Mathf.Abs(data.x-7)+Mathf.Abs(data.y-5)<=1){message="Тропа ведёт к высокой траве на востоке.";}else message="Рядом нет объектов для взаимодействия.";}
 void Finish(bool win){mode=Mode.Explore;if(win){data.coins+=5;message="Победа! +5 монет, +12 опыта.";if(Ally.Gain(12))message+=" Новый уровень!";}else{foreach(var c in data.team)c.Heal();data.x=5;data.y=5;message="Отряд вернулся в лагерь.";}Persist();}
 void EnemyTurn(){if(mode!=Mode.Battle)return;bool skill=enemy.Energy>=3&&Rules.Multiplier(enemy.Data.Type,Ally.Data.Type)>=1;enemy.Energy=Mathf.Clamp(enemy.Energy+(skill?-3:2),0,10);int dmg=Rules.Damage(enemy,Ally,skill,guard,UnityEngine.Random.Range(-2,3));Ally.HP=Mathf.Max(0,Ally.HP-dmg);guard=false;message+=" Ответ: -"+dmg+" HP.";if(Ally.HP==0){int next=data.team.FindIndex(c=>c.HP>0);if(next<0)Finish(false);else{active=next;message+=" На поле "+Ally.Data.Name;}}}
 void Attack(bool skill){if(skill&&Ally.Energy<3){message="Недостаточно энергии.";return;}Ally.Energy=Mathf.Clamp(Ally.Energy+(skill?-3:2),0,10);int dmg=Rules.Damage(Ally,enemy,skill,false,UnityEngine.Random.Range(-2,3));enemy.HP=Mathf.Max(0,enemy.HP-dmg);message=(skill?Ally.Data.Move:"Удар")+": -"+dmg+" HP.";if(enemy.HP==0)Finish(true);else EnemyTurn();}
 void Capture(){if(data.capsules<=0){message="Нет капсул.";return;}if(data.team.Count>=6){message="Отряд заполнен.";return;}data.capsules--;if(UnityEngine.Random.value<Rules.CaptureChance(enemy)){data.team.Add(enemy);mode=Mode.Explore;message="Пойман "+enemy.Data.Name+"!";Persist();}else{message="Существо вырвалось!";EnemyTurn();}}
 void Update(){if(mode!=Mode.Explore){dx=dy=0;return;}if(Time.unscaledTime>=nextMove&&(dx!=0||dy!=0)){Move(dx,dy);nextMove=Time.unscaledTime+.15f;} }
 void Styles(){if(title!=null)return;title=new GUIStyle(GUI.skin.label){fontSize=28,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,wordWrap=true};title.normal.textColor=Art.C("f4e8cc");label=new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true};label.normal.textColor=Art.C("e5eee2");button=new GUIStyle(GUI.skin.button){fontSize=18,wordWrap=true};}
 void Text(float x,float y,float w,float h,string s){GUI.Label(new Rect(x,y,w,h),s,label);}
 bool Btn(float x,float y,float w,float h,string s)=>GUI.Button(new Rect(x,y,w,h),s,button);
 void Fill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void Bar(float x,float y,float w,float value,Color color){Fill(new Rect(x,y,w,9),Art.C("263847"));Fill(new Rect(x,y,w*Mathf.Clamp01(value),9),color);}
 void OnGUI(){Styles();var safe=Screen.safeArea;float scale=Mathf.Min(safe.width/960f,safe.height/540f);if(scale<=0)return;GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x+(safe.width-960*scale)/2,Screen.height-safe.yMax+(safe.height-540*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));Fill(new Rect(0,0,960,540),Art.C("15262d"));GUI.Label(new Rect(0,6,960,42),"ENTERMON  /  ОСКОЛКИ МИРА",title);
 if(mode==Mode.Starter){Text(35,62,890,35,"Долина пробуждается. Выберите своего первого спутника.");for(int i=0;i<3;i++){float x=30+i*305;var c=Rules.Dex[i];Fill(new Rect(x,115,290,365),Art.C("263e44"));GUI.DrawTexture(new Rect(x+75,130,140,140),monsters[i],ScaleMode.ScaleToFit);Text(x+20,280,250,120,c.Name+" · "+Rules.ElementName(c.Type)+"\n"+c.Description+"\n"+c.Move);if(Btn(x+20,420,250,44,"Выбрать"))StartWith(i);}return;}
 if(mode==Mode.Explore){int ox=Mathf.Clamp(data.x-9,0,5),oy=Mathf.Clamp(data.y-6,0,4);for(int y=0;y<12;y++)for(int x=0;x<19;x++)GUI.DrawTexture(new Rect(20+x*38,50+y*38,38,38),tiles[map[x+ox,y+oy],(x+y)%4]);GUI.DrawTexture(new Rect(20+(data.x-ox)*38,42+(data.y-oy)*38,38,46),hero,ScaleMode.ScaleToFit);
 Fill(new Rect(748,50,202,456),Art.C("263e44"));Text(760,60,180,70,Ally.Data.Name+"  Ур. "+Ally.Level+"\nHP "+Ally.HP+"/"+Ally.MaxHP);Bar(760,125,175,Ally.HP/(float)Ally.MaxHP,Art.C("78c687"));Text(760,145,180,55,"Капсулы: "+data.capsules+"\nМонеты: "+data.coins);
 bool up=GUI.RepeatButton(new Rect(815,220,60,50),"▲",button),left=GUI.RepeatButton(new Rect(755,275,60,50),"◀",button),right=GUI.RepeatButton(new Rect(875,275,60,50),"▶",button),down=GUI.RepeatButton(new Rect(815,330,60,50),"▼",button);if(Event.current.type==EventType.Repaint||Event.current.type==EventType.MouseUp){dx=left?-1:right?1:0;dy=up?-1:down?1:0;}
 if(Btn(760,392,180,44,"Действие"))Interact();if(Btn(760,445,180,44,"Отряд"))mode=Mode.Dex;Text(20,508,920,32,message);return;}
 if(mode==Mode.Dex){Text(35,60,870,35,"Ваш отряд · "+data.team.Count+"/6");for(int i=0;i<data.team.Count;i++){var c=data.team[i];float y=105+i*60;GUI.DrawTexture(new Rect(35,y,54,54),monsters[c.SpeciesId]);Text(105,y,620,55,c.Data.Name+" / "+Rules.ElementName(c.Data.Type)+" / Ур. "+c.Level+" / HP "+c.HP+"/"+c.MaxHP);if(Btn(760,y,160,50,i==active?"Активный":"Выбрать")&&c.HP>0)active=i;}if(Btn(760,475,160,45,"Назад")){mode=Mode.Explore;Persist();}return;}
 if(mode==Mode.Battle){Fill(new Rect(25,65,910,300),Art.C("34564f"));Fill(new Rect(25,265,910,100),Art.C("466a58"));GUI.DrawTexture(new Rect(100,135,190,190),monsters[Ally.SpeciesId],ScaleMode.ScaleToFit);GUI.DrawTexture(new Rect(670,88,170,170),monsters[enemy.SpeciesId],ScaleMode.ScaleToFit);Text(35,75,340,65,Ally.Data.Name+" Ур. "+Ally.Level+"\nHP "+Ally.HP+"/"+Ally.MaxHP+"  Энергия "+Ally.Energy);Bar(35,135,240,Ally.HP/(float)Ally.MaxHP,Art.C("78c687"));Text(590,75,330,65,enemy.Data.Name+" Ур. "+enemy.Level+"\nHP "+enemy.HP+"/"+enemy.MaxHP);Bar(590,135,240,enemy.HP/(float)enemy.MaxHP,Art.C("e6a56c"));Text(35,372,890,48,message);
 if(Btn(25,425,175,85,"Удар")){Attack(false);return;}if(Btn(207,425,175,85,Ally.Data.Move+"\n3 энергии")){Attack(true);return;}if(Btn(389,425,175,85,"Защита")){guard=true;Ally.Energy=Mathf.Min(10,Ally.Energy+3);message="Защита.";EnemyTurn();return;}if(Btn(571,425,175,85,"Поймать\n"+data.capsules+" шт.")){Capture();return;}if(Btn(753,425,182,85,"Убежать")){mode=Mode.Explore;message="Вы покинули бой.";Persist();return;}}
 }
}
}
