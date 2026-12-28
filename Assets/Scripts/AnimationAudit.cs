#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Motion = Entermon.CreatureAnimation.Motion;

namespace Entermon {
    // Requires a graphics device. Run with -batchmode -executeMethod Entermon.AnimationAudit.Run -quit.
    public static class AnimationAudit {
        [MenuItem("ENTERMON/Check animation textures")]
        public static void Run(){
            if(Application.isPlaying)throw new InvalidOperationException("Run in Edit Mode");
            var sources=new Texture2D[60];
            var previous=RenderTexture.active;
            var target=RenderTexture.GetTemporary(128*CreatureAnimation.Frames,128,0,RenderTextureFormat.ARGB32);
            var read=new Texture2D(target.width,128,TextureFormat.RGBA32,false);
            var animator=new CreatureAnimation(sources);
            int total=0;
            try{
                for(int page=0;page<3;page++)
                    Expedition.Sheet("Dex"+page,5,4,128).CopyTo(sources,page*20);
                for(int id=0;id<Rules.Dex.Length;id++){
                    for(int rare=0;rare<2;rare++){
                        for(int m=0;m<CreatureAnimation.Count;m++){
                            RenderTexture.active=target;
                            GL.Clear(true,true,Color.clear);
                            GL.PushMatrix();
                            try{
                                GL.LoadPixelMatrix(0,target.width,0,128);
                                for(int f=0;f<CreatureAnimation.Frames;f++){
                                    var tex=animator.Frame(id,(Motion)m,f,rare==1);
                                    if(!tex||tex.width!=128||tex.height!=128)throw new Exception("Invalid animation texture");
                                    Graphics.DrawTexture(new Rect(f*128,0,128,128),tex);
                                    total++;
                                }
                            }finally{GL.PopMatrix();}
                            read.ReadPixels(new Rect(0,0,target.width,128),0,0,false);
                            var data=read.GetPixels32();
                            var hashes=new HashSet<long>();
                            for(int f=0;f<CreatureAnimation.Frames;f++){
                                long hash=1;
                                int visible=0;
                                for(int y=0;y<128;y++)for(int x=0;x<128;x++){
                                    var c=data[y*target.width+128*f+x];
                                    if(c.a>0)visible++;
                                    hash=unchecked(hash*31+c.r+256*c.g+65536*c.b+16777216*c.a);
                                }
                                if(visible<50)throw new Exception($"Empty frame {id}/{rare}/{m}/{f}");
                                hashes.Add(hash);
                            }
                            if(hashes.Count<8)throw new Exception($"Static clip {id}/{rare}/{m}");
                        }
                    }
                    if(id%10==9)Debug.Log($"Animation audit {id+1} species, {total} frames");
                }
                Debug.Log($"Animation audit passed on {SystemInfo.graphicsDeviceName}, {total} frames");
            }finally{
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.DestroyImmediate(read);
                animator.DisposeAudit();
            }
        }
    }
}
#endif
