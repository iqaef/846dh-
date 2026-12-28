// Compile with Assets/Scripts/*.cs and UnityEngine references. Run from the project root.
using System;
using System.IO;
using UnityEngine;
using Entermon;
class FramesTest {
 static Color32[] Read(string name,int id,int cols,int rows,int s){
  var raw=File.ReadAllBytes("Assets/Resources/Expedition/"+name+".bytes");
  if(raw.Length!=cols*rows*s*s*4)throw new Exception(name);
  var a=new Color32[s*s];
  for(int y=0;y<s;y++)for(int x=0;x<s;x++){
   int p=(((rows-1-id/cols)*s+y)*cols*s+(id%cols)*s+x)*4;
   a[y*s+x]=new Color32(raw[p],raw[p+1],raw[p+2],raw[p+3]);
  }
  return a;
 }
 static void Main(string[] args){
 int frames=CreatureAnimation.Frames;
 if(frames!=12)throw new Exception("Expected twelve animation samples");
 int count=0;for(int page=0;page<6;page++)WildArt.Load(page,File.ReadAllBytes("Assets/Resources/Expedition/"+(page<3?"Kin":"Rush")+(page%3)+".bytes"));
 var all=new System.Collections.Generic.HashSet<long>();
 using(var file=new BinaryWriter(args.Length==0?Stream.Null:(Stream)File.Create(args[0]))){
 for(int i=0;i<120;i++){
 var a=i<60?Read("Dex"+i/20,i%20,5,4,128):WildArt.Render(i,false);
 var b=i<60?Read("Leap"+i/20,i%20,5,4,128):WildArt.Render(i,true);
 var face=i<60?Read("Face"+i/20,i%20,5,4,96):WildArt.Render(i,false,true);
 for(int variant=0;variant<2;variant++){
 if(variant>0){Discovery.Iridescent(a,i);Discovery.Iridescent(b,i);Discovery.Iridescent(face,i);}
 long portrait=1;
 foreach(var c in face)portrait=unchecked(portrait*31+c.r+c.g*256+c.b*65536+c.a*16777216);
 if(!all.Add(portrait))throw new Exception("duplicate portrait "+i);

 for(int m=0;m<CreatureAnimation.Count;m++){
 for(int tick=0;tick<200;tick++){
 int frame=CreatureAnimation.PreviewFrame((CreatureAnimation.Motion)m,tick*.013f,i);
 if(frame<0||frame>=frames)throw new Exception("Invalid preview index");
 }
 var hashes=new System.Collections.Generic.HashSet<long>();
 for(int f=0;f<CreatureAnimation.Frames;f++){
 var ink=i<3&&m==5?Read("Strikes",i*6+f/2,6,3,128):null;
 if(ink!=null&&variant>0)Discovery.Iridescent(ink,i);
 var pixels=CreatureAnimation.Pixels(ink??a,ink??b,i,(CreatureAnimation.Motion)m,f);
 long hash=1;int visible=0;
 foreach(var p in pixels){
 if(p.a>0)visible++;
 hash=unchecked(hash*31+p.r+p.g*256+p.b*65536+p.a*16777216);

 }
 for(int j=0;j<128;j++)
 if(pixels[j].a>128||pixels[127*128+j].a>128||pixels[j*128].a>128||pixels[j*128+127].a>128)
 throw new Exception("edge "+i+" "+m+" "+f);
 if(visible<50)throw new Exception("invisible "+i+" "+m+" "+f);
 if(args.Length>0 && variant==0 && (m==0||m==5||m==6))foreach(var c in pixels){file.Write(c.r);file.Write(c.g);file.Write(c.b);file.Write(c.a);}
 hashes.Add(hash);count++;
 }
 if(hashes.Count<8)throw new Exception("static "+i+" "+m);
 }
 }
 }
 } Console.WriteLine(count+" frames, 3360 clips, "+all.Count+" portraits OK");
 }
}
