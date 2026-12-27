using System;
using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
    // Pre-baked pixel artwork. RLE rows store RGBA32 pixels in Unity's bottom-up order.
    // Keeping them as TextAssets avoids an extra image-decoder/package dependency.
    internal static class PaintedArt {
        static readonly Dictionary<string,Texture2D> textures=new Dictionary<string,Texture2D>();
        static readonly HashSet<string> loaded=new HashSet<string>();
        static void Load(string name){
            string file=name.StartsWith("creature_")?"creatures":name.StartsWith("tree_")?"forest":name.StartsWith("arena_")?"arenas":name.StartsWith("building_")?"architecture":"terrain";
            if(!loaded.Add(file))return;
            var pack=Resources.Load<TextAsset>("PaintedArt/"+file);if(pack){
                foreach(string row in pack.text.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)){
                    string[] parts=row.Split('|');
                    if(parts.Length!=4||textures.ContainsKey(parts[0]))continue;
                    Texture2D texture=null;
                    try{
                        int w=int.Parse(parts[1]),h=int.Parse(parts[2]);
                        if(w<1||h<1||w>1024||h>1024)throw new FormatException("Invalid dimensions");
                        byte[] packed=Convert.FromBase64String(parts[3]);
                        byte[] raw=new byte[checked(w*h*4)];int dest=0;
                        if(packed.Length%5!=0)throw new FormatException("Incomplete run");
                        for(int i=0;i<packed.Length;i+=5){
                            int count=packed[i];
                            if(count==0||dest+count*4>raw.Length)throw new FormatException("Invalid run");
                            for(int j=0;j<count;j++){raw[dest++]=packed[i+1];raw[dest++]=packed[i+2];raw[dest++]=packed[i+3];raw[dest++]=packed[i+4];}
                        }
                        if(dest!=raw.Length)throw new FormatException("Incomplete artwork");
                        texture=new Texture2D(w,h,TextureFormat.RGBA32,false){name=parts[0],filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                        texture.LoadRawTextureData(raw);texture.Apply(false,false);
                        textures.Add(parts[0],texture);
                    }catch(Exception e){if(texture!=null)UnityEngine.Object.Destroy(texture);Debug.LogWarning("Painted art "+parts[0]+": "+e.Message);}
                }
            }
        }
        internal static Texture2D Get(string name,Func<Texture2D> fallback){
            Load(name);return textures.TryGetValue(name,out var image)?image:fallback();
        }
        internal static Texture2D Creature(int id)=>Get("creature_"+id,()=>Visuals.FineCreature(id));
        internal static Texture2D Tree(int variant,bool snow)=>Get("tree_"+(snow?1:0)+"_"+variant,()=>Visuals.FineTree(variant,snow));
        internal static Texture2D Arena(int zone)=>Get("arena_"+zone,()=>Visuals.FineArena(zone));
        internal static Texture2D Ground(int kind,int variant,bool snow)=>Get("ground_"+(snow?1:0)+"_"+kind+"_"+variant,()=>Visuals.FineGround(kind,variant,snow));
        internal static Texture2D Building(int kind,int variant,bool snow)=>Get("building_"+(snow?1:0)+"_"+kind,()=>Visuals.FineBuilding(kind,variant,snow));
    }
}
