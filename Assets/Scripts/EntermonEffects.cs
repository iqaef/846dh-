using UnityEngine;
namespace Entermon {
 public enum Condition { None, Burn, Poison, Stun, Chill, Blind }
 public static class Effects {
  public static Condition FromElement(Element e){switch(e){case Element.Flame:return Condition.Burn;case Element.Nature:return Condition.Poison;case Element.Spark:return Condition.Stun;case Element.Frost:return Condition.Chill;case Element.Shadow:return Condition.Blind;default:return Condition.None;}}
  public static string Name(Condition c){switch(c){case Condition.Burn:return "Горение";case Condition.Poison:return "Яд";case Condition.Stun:return "Оглушение";case Condition.Chill:return "Озноб";case Condition.Blind:return "Ослепление";default:return "";}}
  public static int Duration(Condition c)=>c==Condition.None?0:c==Condition.Stun?1:3;
  public static int TickDamage(Condition c,int maxHP)=>c==Condition.Burn?Mathf.Max(1,maxHP/12):c==Condition.Poison?Mathf.Max(1,maxHP/10):0;
  public static float DamageScale(Condition c)=>c==Condition.Chill ? .75f:c==Condition.Blind ? .8f:1f;
  public static float WeatherScale(Element e,int weather)=>weather==1?(e==Element.Tide?1.2f:e==Element.Flame ? .8f:1f):weather==2?(e==Element.Frost?1.2f:1f):1f;
 }
 internal sealed class GameAudio : MonoBehaviour {
  AudioSource music,fx; AudioClip[] clips; AudioClip fieldTheme,battleTheme;
  void Awake(){
   music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=.17f;fx.volume=.32f;
   clips=new[]{Tone("step",180,.07f),Tone("hit",120,.15f),Tone("skill",620,.24f),Tone("capture",880,.3f),Tone("victory",1040,.45f)};
   fieldTheme=Theme(false);battleTheme=Theme(true);music.clip=fieldTheme;music.Play();
  }
  bool battle;
  internal void SetBattle(bool value){if(battle==value)return;battle=value;music.clip=value?battleTheme:fieldTheme;music.Play();}
  internal void Play(int i){if(i>=0&&i<clips.Length)fx.PlayOneShot(clips[i]);}
  internal void SetMuted(bool value){music.mute=fx.mute=value;}
  static AudioClip Tone(string name,float freq,float duration){
   const int rate=22050;int n=Mathf.RoundToInt(rate*duration);var samples=new float[n];
   for(int i=0;i<n;i++){float t=i/(float)rate;float env=Mathf.Min(1,t/.01f)*(1-i/(float)n);samples[i]=Mathf.Sin(2*Mathf.PI*freq*t*(1+.35f*t))*env*.7f;}
   var clip=AudioClip.Create(name,n,1,rate,false);clip.SetData(samples,0);return clip;
  }
  static AudioClip Theme(bool combat){
   const int rate=22050;float beat=combat ? .25f:.5f;int n=Mathf.RoundToInt(rate*beat*32);var s=new float[n];int[] notes=combat?new[]{57,57,60,64,55,55,59,62}:new[]{60,64,67,72,57,60,64,69};
   for(int i=0;i<n;i++){float t=i/(float)rate;int step=(int)(t/beat);float local=t%beat;float f=440*Mathf.Pow(2,(notes[step%8]-69)/12f);float env=Mathf.Min(1,local/.015f)*Mathf.Max(0,1-local/beat);s[i]=(.35f*Mathf.Sin(2*Mathf.PI*f*t)+.18f*Mathf.Sin(2*Mathf.PI*f*.5f*t))*env;}
   var clip=AudioClip.Create(combat?"Combat loop":"Field loop",n,1,rate,false);clip.SetData(s,0);return clip;
  }
 }
}
