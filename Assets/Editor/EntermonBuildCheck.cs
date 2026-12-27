using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace Entermon {
    internal sealed class EntermonBuildCheck : IPreprocessBuildWithReport {
        public int callbackOrder => -100;
        public void OnPreprocessBuild(BuildReport report) { Validate(); ValidateArt(); }
        static void ValidateArt(){
            CheckAtlas("Grove",16,128);
            CheckAtlas("Interior",16,128);
            CheckAtlas("Arenas",9,384);
            CheckAtlas("Strikes",18,128);
            CheckAtlas("Hero",24,96);
            for(int i=0;i<3;i++){
                CheckAtlas("Dex"+i,20,128);
                CheckAtlas("Face"+i,20,96);
                CheckAtlas("Leap"+i,20,128);
            }
        }
        static void CheckAtlas(string name,int frames,int size){
            string file="Assets/Resources/Expedition/"+name+".bytes";
            var info=new System.IO.FileInfo(file);
            if(!info.Exists||info.Length!=frames*size*size*4)
                throw new BuildFailedException("Invalid atlas "+file);
        }
        [MenuItem("Entermon/Validate core")]
        public static void Validate() {
            if(Rules.Dex.Length!=60) throw new BuildFailedException("Expected 60 species.");
            for(int i=0;i<Rules.Dex.Length;i++){
                var a=new Creature(i,3);
                if(a.HP!=a.MaxHP||a.Energy!=10)throw new BuildFailedException("Creature initialization failed.");
                if(Rules.Damage(a,a,false,false,0)<1)throw new BuildFailedException("Invalid damage.");
                if(Rules.Damage(a,a,true,true,0)>Rules.Damage(a,a,true,false,0))throw new BuildFailedException("Guard increases damage.");
                float full=Rules.CaptureChance(a);a.HP=1;
                if(Rules.CaptureChance(a)<=full)throw new BuildFailedException("Capture scaling failed.");
                if(i<6){var evolved=new Creature(i,8);if(!evolved.TryEvolve()||evolved.SpeciesId!=i+6||evolved.HP>evolved.MaxHP||evolved.TryEvolve())throw new BuildFailedException("Evolution failed.");}
                if(i>=12&&i<18){var evolved=new Creature(i,10);if(!evolved.TryEvolve()||evolved.SpeciesId!=i+12||evolved.TryEvolve())throw new BuildFailedException("New evolution failed.");}
                if(i>=30&&i<45){var evolved=new Creature(i,14);if(!evolved.TryEvolve()||evolved.SpeciesId!=i+15||evolved.TryEvolve())throw new BuildFailedException("Northern evolution failed.");}
                if(i>=6&&a.TryEvolve())throw new BuildFailedException("Unexpected evolution.");
            }
            if(Rules.Multiplier(Element.Flame,Element.Nature)<=1f||Rules.Multiplier(Element.Flame,Element.Tide)>=1f)throw new BuildFailedException("Element rules failed.");
            if(!Array.Exists(EditorBuildSettings.scenes,s=>s.enabled&&s.path=="Assets/Scenes/Start.unity"))throw new BuildFailedException("Missing start scene.");
            CheckMap(0,5,5);CheckMap(1,3,2);CheckMap(2,3,2);CheckMap(3,3,2);CheckMap(4,3,2);
            CheckTile(0,3,3,5);CheckTile(0,7,3,6);CheckTile(0,11,3,8);CheckTile(0,9,6,9);CheckTile(0,11,5,7);
            CheckTile(3,7,3,6);CheckTile(3,11,3,8);CheckTile(3,9,6,9);CheckTile(0,21,10,World.Bridge);CheckTile(3,21,10,1);
            if(!World.Walkable(World.Create(0)[5,13])||!World.Walkable(World.Create(0)[3,4]))throw new BuildFailedException("Invalid return point.");
            if(Effects.TickDamage(Condition.Burn,120)!=10||Effects.TickDamage(Condition.Poison,120)!=12||Effects.Duration(Condition.Stun)!=1||Effects.WeatherScale(Element.Frost,2)<=1)throw new BuildFailedException("Status or weather rules failed.");
            Debug.Log("Entermon: core rules, scene and map validation passed.");
        }
        static void CheckTile(int zone,int x,int y,int expected){
            if(World.Create(zone)[x,y]!=expected)throw new BuildFailedException("Interaction tile mismatch in zone "+zone+" at "+x+","+y);
        }
        static void CheckMap(int zone,int x,int y){
            var map=World.Create(zone);var seen=new bool[World.Width,World.Height];var queue=new Queue<Vector2Int>();
            if(!World.Walkable(map[x,y]))throw new BuildFailedException("Blocked spawn.");
            var directions=new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
            queue.Enqueue(new Vector2Int(x,y));seen[x,y]=true;
            while(queue.Count>0){var p=queue.Dequeue();foreach(var d in directions){var n=p+d;if(n.x<0||n.y<0||n.x>=World.Width||n.y>=World.Height||seen[n.x,n.y]||!World.Walkable(map[n.x,n.y]))continue;seen[n.x,n.y]=true;queue.Enqueue(n);}}
            for(int j=1;j<World.Height-1;j++)for(int i=1;i<World.Width-1;i++){
                int k=map[i,j];if(World.Walkable(k)&&!seen[i,j])throw new BuildFailedException("Isolated walkable tile in zone "+zone+" at "+i+","+j);
                if(k!=5&&k!=6&&k!=7&&k!=8&&k!=9&&k!=12&&k!=14)continue;
                bool reachable=false;foreach(var d in directions)reachable|=seen[i+d.x,j+d.y];
                if(!reachable)throw new BuildFailedException("Unreachable interaction in zone "+zone+" at "+i+","+j);
            }
        }

    }
}
