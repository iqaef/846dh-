using System.IO;
using System.IO.Compression;
using UnityEngine;
namespace Entermon {
 public static class WildArt {
    public static void Validate(byte[] packed){Unpack(packed);}
    const int Side=128, Stride=Side*Side*4;
    static readonly byte[][] sheets=new byte[6][];
    // Two groups per page. Each group contains five juveniles then five adults.
    internal static int Cell(int id){
        int n=(id-60)%30;
        return (n%10)/5*10+(id>=90?5:0)+n%5;
    }
    internal static byte[] Unpack(byte[] compressed){
        var bytes=new byte[20*Stride];
        using(var input=new DeflateStream(new MemoryStream(compressed),CompressionMode.Decompress)){
            int at=0;
            while(at<bytes.Length){
                int n=input.Read(bytes,at,bytes.Length-at);
                if(n==0)throw new InvalidDataException("Short creature atlas");
                at+=n;
            }
            if(input.ReadByte()!=-1)throw new InvalidDataException("Oversized creature atlas");
        }
        return bytes;
    }
    internal static void Load(int page,byte[] compressed){sheets[page]=Unpack(compressed);}
    internal static Color32[] Render(int id,bool attack,bool portrait=false){
        int page=(id-60)%30/10+(attack?3:0);
        if(sheets[page]==null){
            string key=(attack?"Rush":"Kin")+(page%3);
            var asset=Resources.Load<TextAsset>("Expedition/"+key);
            if(!asset)throw new FileNotFoundException(key);
            Load(page,asset.bytes);Resources.UnloadAsset(asset);
        }
        var src=sheets[page];
        int offset=Cell(id)*Stride;
        int side=portrait?96:128;
        int startY=0;
        if(portrait){
            int top=127;
            for(;top>0;top--){
                int opaque=0;
                for(int x=0;x<128;x++)if(src[offset+(top*128+x)*4+3]>0)opaque++;
                if(opaque>8)break;
            }
            startY=Mathf.Clamp(top-89,0,32);
        }
        var pixels=new Color32[side*side];
        for(int y=0;y<side;y++)for(int x=0;x<side;x++){
            int p=offset+((y+startY)*128+x+(portrait?6:0))*4;
            pixels[y*side+x]=new Color32(src[p],src[p+1],src[p+2],src[p+3]);
        }
        return pixels;
    }
    internal static Texture2D Texture(Color32[] pixels,int side){
        var t=new Texture2D(side,side,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        t.SetPixels32(pixels);t.Apply(false,true);return t;
    }
 }
}
