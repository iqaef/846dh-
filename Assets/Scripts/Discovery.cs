using UnityEngine;
namespace Entermon {
 public static class Discovery {
    // Preserve all 60 legacy bits. Each word stays positive in JsonUtility.
    public static bool Has(long low,long high,int id)=>id>=0&&id<120&&(((id<60?low:high)>>(id%60))&1L)!=0;
    public static void Add(ref long low,ref long high,int id){
        if(id<0||id>=120)throw new System.ArgumentOutOfRangeException(nameof(id));
        if(id<60)low|=1L<<id;else high|=1L<<(id-60);
    }
    public static void Iridescent(Color32[] pixels,int id){
        for(int i=0;i<pixels.Length;i++){
            var c=pixels[i];if(c.a==0)continue;
            int y=(c.r*3+c.g*6+c.b)/10;
            if(y<34||y>241)continue;
            int min=System.Math.Min(c.r,System.Math.Min(c.g,c.b));
            int max=System.Math.Max(c.r,System.Math.Max(c.g,c.b));
            if(max-min<19){
                c.r=(byte)(y*3/4);c.g=(byte)(y*9/10);c.b=(byte)System.Math.Min(255,y+36);
            }else if(id%2==0){byte r=c.r;c.r=c.g;c.g=c.b;c.b=r;}
            else{byte r=c.r;c.r=c.b;c.b=c.g;c.g=r;}
            pixels[i]=c;
        }
    }
 }
 public sealed partial class Game {
    bool rarePreview,rareCelebration;
    readonly Texture2D[] newFaces=new Texture2D[60],rareFaces=new Texture2D[120];
    bool Seen(int id)=>Discovery.Has(data.seenMask,data.seenHigh,id);
    bool Owned(int id)=>Discovery.Has(data.ownedMask,data.ownedHigh,id);
    bool Sparkle(int id)=>Discovery.Has(data.rareMask,data.rareHigh,id);
    void Record(Creature c,bool owned){
        Discovery.Add(ref data.seenMask,ref data.seenHigh,c.SpeciesId);
        if(!owned)return;
        Discovery.Add(ref data.ownedMask,ref data.ownedHigh,c.SpeciesId);
        if(c.Rare)Discovery.Add(ref data.rareMask,ref data.rareHigh,c.SpeciesId);
    }
    string ProgressText(){
        int caught=0,rare=0;
        for(int i=0;i<Rules.Dex.Length;i++){if(Owned(i))caught++;if(Sparkle(i))rare++;}
        return "Бестиарий   "+(catalogPage+1)+"/"+((Rules.Dex.Length+5)/6)+"     •     Собрано "+caught+"/120     •     ★ "+rare;
    }
    string Habitat(int id){
        if(id<60)return "Не изучен";
        if(id>=90)return "Эволюция № "+(id-29);
        return World.Region(World.Habitats[(id-60)/5],0);
    }
    string Lineage(int id){
        int level=Rules.EvolutionLevel(id);
        if(level>0)return "На ур. "+level+" → "+Rules.Dex[Rules.Evolution(id,level)].Name;
        if(id>=90)return "Из вида "+Rules.Dex[id-30].Name;
        return Rules.IsEvolved(id)?"Развитая форма":"Без эволюции";
    }
    void Portrait(Creature c,Rect r){Portrait(c.SpeciesId,r,c.Rare);}
    Texture2D VariantFace(int id,bool rare){
        if(!rare)return Face(id);
        if(!rareFaces[id]){
            var colors=id<60?Face(id).GetPixels32():WildArt.Render(id,false,true);
            Discovery.Iridescent(colors,id);
            rareFaces[id]=WildArt.Texture(colors,id<60?Face(id).width:96);
        }
        return rareFaces[id];
    }
 }
}
