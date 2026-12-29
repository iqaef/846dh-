using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace Entermon {
    internal sealed class EntermonBuildCheck : IPreprocessBuildWithReport {
        public int callbackOrder => -100;
        public void OnPreprocessBuild(BuildReport report) { Validate(); ValidateArt(); PlayerSettings.productName="ENTERMON"; }
        static void ValidateArt(){
            if(!System.IO.File.Exists("Assets/Resources/Expedition/Controls.png"))
                throw new BuildFailedException("Missing action icons");
            if(!System.IO.File.Exists("Assets/Resources/Expedition/Woodland.png"))
                throw new BuildFailedException("Missing woodland sprite atlas");
            if(!System.IO.File.Exists("Assets/Resources/Expedition/Fieldbook.png")||
                FieldNotes.Entries.Length!=Rules.Dex.Length||new HashSet<string>(FieldNotes.Entries).Count!=Rules.Dex.Length)
                throw new BuildFailedException("Missing fieldbook picture or species notes");
            foreach(string prefix in new[]{"Kin","Rush"})
                for(int i=0;i<3;i++)WildArt.Validate(System.IO.File.ReadAllBytes("Assets/Resources/Expedition/"+prefix+i+".bytes"));
            for(int i=0;i<4;i++){
                using(var f=System.IO.File.OpenRead("Assets/Resources/Expedition/Stage"+i+".bytes")){
                    var header=new byte[24];
                    if(f.Read(header,0,24)!=24||header[0]!=137||header[1]!=80||header[2]!=78||header[3]!=71||
                       header[18]*256+header[19]<1280||header[22]*256+header[23]<720)
                        throw new BuildFailedException("Invalid HD battle scene "+i);
                }
            }
            if(!System.IO.File.Exists("Assets/Resources/Expedition/Pass.png"))throw new BuildFailedException("Missing mountain pass");
            if(!System.IO.File.Exists("Assets/Resources/Expedition/Hearth.png"))throw new BuildFailedException("Missing house furniture");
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
            #if UNITY_EDITOR
            if(!Game.CheckJourneySave())throw new BuildFailedException("Journey save round trip");
#endif
            var leftUV=Game.BattleUV(true);var rightUV=Game.BattleUV(false);
            if(leftUV.x!=1||leftUV.width!=-1||rightUV.x!=0||rightUV.width!=1||leftUV.height!=1||rightUV.height!=1)
                throw new BuildFailedException("Battle facing");
            if(Tactics.Spend(3,10)!=10||Tactics.Spend(3,9)!=7||Tactics.Spend(0,0)!=-2)throw new BuildFailedException("Attack cost");
            for(int kind=0;kind<4;kind++){
                var stance=new PassStance{kind=kind};
                int hit=kind==3?0:kind;
                stance.Hit(hit,12);
                if(stance.marks!=1||stance.Skip())throw new BuildFailedException("Early stance break");
                if(stance.Hit(kind==3?1:hit,12)!=16||!stance.Skip()||stance.Skip()||stance.marks!=0)throw new BuildFailedException("Stance interruption");
                if(stance.Transform(51,100)||!stance.Transform(50,100)||stance.Transform(12,100)||stance.kind==kind)throw new BuildFailedException("Second phase");
            }
            for(int choices=0;choices<32;choices++){
                var trek=new Crossing();trek.Start(50);int total=0;
                for(int stop=0;stop<5;stop++){
                    bool risk=(choices&(1<<stop))!=0;
                    if(!trek.Camp){
                        if(trek.Opponent(risk)>=Rules.Dex.Length||trek.Rank(risk)>50)throw new BuildFailedException("Pass opponent");
                        total+=(risk?2:1)*(stop==0?15:stop==2?25:55);
                        trek.Credit(risk,false,false);
                    }
                    trek.Advance(risk);
                }
                if(trek.Payout(false)!=total||trek.Payout(false)!=0||trek.open||trek.clears!=1||!trek.Known(trek.charm))
                    throw new BuildFailedException("Pass payout");
                trek.Start(3);trek.Advance(true);
                if(trek.Payout(true)!=10||trek.clears!=1)throw new BuildFailedException("Pass defeat");
            }
            var farm=new Journey{mail=5,huntGoal=7};
            if(farm.Armor(3)!=1||farm.Armor(13)!=8||farm.ClaimHunt(1,6)||!farm.ClaimHunt(1,7)||farm.ClaimHunt(1,8))
                throw new BuildFailedException("Guild or armor regression");
            var habitat=new Habitat();
            var grove=new int[11,11];
            var den=new Vector2Int(4,5);
            var visitor=new Vector2Int(7,5);
            grove[5,5]=3;
            var hunter=den;
            for(int step=0;step<6;step++){
                var next=habitat.Next(grove,den,hunter,visitor,1,0);
                if(!Habitat.Clear(grove,next.x,next.y)||System.Math.Abs(next.x-hunter.x)+System.Math.Abs(next.y-hunter.y)>1)
                    throw new BuildFailedException("Wildlife crossed water");
                hunter=next;
            }
            if(System.Math.Abs(hunter.x-7)+System.Math.Abs(hunter.y-5)!=1)throw new BuildFailedException("Hunter detour");
            var shy=habitat.Next(grove,den,den,visitor,2,0);
            if(System.Math.Abs(shy.x-7)+System.Math.Abs(shy.y-5)<=3)throw new BuildFailedException("Shy animal did not flee");
            int pathsFound=0;
            foreach(int z in new[]{0,3,5,6,8}){
                var forest=World.Create(z);
                for(int tx=1;tx<forest.GetLength(0)-1;tx++)for(int ty=1;ty<forest.GetLength(1)-1;ty++)
                    if(World.Passage(forest,tx,ty,1,0)||World.Passage(forest,tx,ty,0,1))pathsFound++;
            }
            if(pathsFound==0)throw new BuildFailedException("No forest passages");
            if(Journey.Storm(171)||!Journey.Storm(172)||!Journey.Storm(207)||Journey.Storm(208)||!Journey.Storm(412))
                throw new BuildFailedException("Storm window");
            for(int side=1;side<=2;side++)for(int bond=0;bond<=2;bond++){
                if(Journey.Ending(side,bond,false)!=side||Journey.Ending(side,bond,true)!=(bond==2?3:side))throw new BuildFailedException("Story branch");
            }
            var fighters=new[]{new Creature(1,1),new Creature(2,1),new Creature(3,1),new Creature(4,1)};
            for(int mask=0;mask<16;mask++){
                for(int i=0;i<4;i++)fighters[i].HP=(mask>>i)&1;
                for(int i=0;i<4;i++){
                    int next=Journey.Next(fighters,i);
                    if(mask==0?next!=-1:next<0||fighters[next].HP==0)throw new BuildFailedException("Invalid pair turn");
                    for(int j=1;j<=4&&((i+j)%4)!=next;j++)if(fighters[(i+j)%4].HP>0)throw new BuildFailedException("Skipped healthy fighter");
                }
            }
            var mother=new Creature(1,50){lineage=12};var father=new Creature(2,50){lineage=9};
            if(Journey.Inherit(mother,father)!=12||mother.MaxHP!=mother.Data.HP+212||Journey.Pair(Element.Flame,Element.Flame)||!Journey.Pair(Element.Flame,Element.Tide))throw new BuildFailedException("Journey rules");
            if(Rules.Dex.Length!=120) throw new BuildFailedException("Expected 120 species.");
            var additions=new HashSet<int>();
            foreach(int zone in World.Habitats){
                var map=World.Create(zone);
                bool spawn=false;
                foreach(int tile in map)if(tile==4||tile==13)spawn=true;
                if(!spawn)throw new BuildFailedException("No wild encounters in "+zone);
                for(int roll=0;roll<5;roll++){
                    int id=World.WildId(zone,0,roll);
                    if(id<60||id>=90||!additions.Add(id))throw new BuildFailedException("Bad encounter pool");
                }
            }
            if(additions.Count!=30)throw new BuildFailedException("Missing new species");
            var speciesNames=new HashSet<string>();
            for(int id=0;id<120;id++){
                if(!speciesNames.Add(Rules.Dex[id].Name))throw new BuildFailedException("Duplicate species");
                long lo=0,hi=0;Discovery.Add(ref lo,ref hi,id);
                for(int other=0;other<120;other++)if(Discovery.Has(lo,hi,other)!=(id==other))throw new BuildFailedException("Discovery overlap");
            }
            for(int i=0;i<Rules.Dex.Length;i++){
                if(i>=60&&i<90){
                    int level=Rules.EvolutionLevel(i);
                    var rare=new Creature(i,level-1){Rare=true};
                    if(rare.TryEvolve())throw new BuildFailedException("Early evolution");
                    rare.Level++;rare.Heal();rare.HP-=3;
                    if(!rare.TryEvolve()||rare.SpeciesId!=i+30||!rare.Rare||rare.MaxHP-rare.HP!=3||rare.TryEvolve())throw new BuildFailedException("Invalid evolution "+i);
                }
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
            for(int i=0;i<Rules.Dex.Length;i++){
                var a=new Creature(i,6);var b=new Creature((i+1)%60,6);
                var names=new HashSet<string>();
                for(int m=0;m<4;m++){
                    if(!names.Add(Tactics.Name(a,m)))throw new BuildFailedException("Duplicate move");
                    int hit=Tactics.Hit(a,b,m,false,0,Condition.None,0,false);
                    if(hit<1||Tactics.Hit(a,b,m,false,0,Condition.None,0,true)<hit||Tactics.Hit(a,b,m,true,0,Condition.None,0,false)>hit)throw new BuildFailedException("Damage range");
                }
                for(int e=0;e<=10;e++){
                    a.Energy=e;
                    for(int roll=0;roll<=10;roll++)if(Tactics.Cost(Tactics.Choose(a,b,roll/10f))>e)throw new BuildFailedException("AI overspent");
                }
            }
            if(Almanac.CanClaim(119,0)||!Almanac.CanClaim(120,0)||Almanac.CanClaim(239,1)||Almanac.CanClaim(240,1)||!Almanac.CanClaim(360,1))
                throw new BuildFailedException("Incorrect night reward reset");
            if(Effects.WeatherScale(Element.Tide,1)<=1||Effects.WeatherScale(Element.Flame,1)>=1)throw new BuildFailedException("Rain modifiers");
            foreach(int z in new[]{0,3,5,6,8}){
                var grid=World.Create(z);
                for(int step=0;step<480;step++){
                    var pos=Almanac.Position(z,step);
                    if(!World.Walkable(grid[pos.x,pos.y]))throw new BuildFailedException("Blocked resident "+z+" "+pos.x+" "+pos.y);
                    if(Almanac.Weather(z,step)!=Almanac.Weather(z,step+480))throw new BuildFailedException("Weather cycle");
                }
            }
            var bag=new Workshop();
            int meds=0,balls=0;
            bag.herbs=2;
            if(bag.Make(0,ref meds,ref balls)||bag.herbs!=2||meds!=0)throw new BuildFailedException("Incomplete recipe charged");
            bag.herbs=bag.ore=bag.dust=40;
            for(int i=0;i<5;i++){
                if(!bag.Make(i,ref meds,ref balls))throw new BuildFailedException("Recipe failed");
                int sum=bag.herbs+bag.ore+bag.dust;
                if(i>=2&&(bag.Make(i,ref meds,ref balls)||sum!=bag.herbs+bag.ore+bag.dust))throw new BuildFailedException("Duplicate relic charged");
            }
            if(meds!=1||balls!=3||bag.Make(-1,ref meds,ref balls)||bag.Make(5,ref meds,ref balls))throw new BuildFailedException("Recipe output");
            if(bag.Catch(.88f)<.97f||bag.Protect(100)!=100)throw new BuildFailedException("Relic stacking");
            bag.equipped=3;
            if(bag.Protect(100)!=85||bag.Catch(.5f)!=.5f||bag.Protect(1)!=1)throw new BuildFailedException("Guard relic");
            bag.equipped=2;
            if(bag.Crit(.1f)<.179f||bag.Protect(100)!=100)throw new BuildFailedException("Attack relic");
            for(int z=0;z<11;z++)for(int m=0;m<3;m++){
                var site=Workshop.Site(z,m);
                if(!World.Walkable(World.Create(z)[site.x,site.y])||!bag.Pick(z,m,0)||bag.Pick(z,m,239))throw new BuildFailedException("Harvest site");
            }
            if(bag.Available(0,0,239)||!bag.Pick(0,0,240)||bag.Pick(0,0,241)||!bag.Available(10,2,240))throw new BuildFailedException("Harvest refresh");
            for(int stage=0;stage<11;stage++){
                var leader=new Creature(League.Roster[stage],League.Levels[stage]);
                var opponent=new Creature(0,15);
                for(int energy=0;energy<=10;energy++)for(int target=0;target<=10;target++)for(int turn=0;turn<8;turn++){
                    leader.Energy=energy;opponent.Energy=target;
                    leader.HP=turn<4?leader.MaxHP:leader.MaxHP/4;
                    int slot=League.Choose(stage,leader,opponent,turn,turn/7f);
                    if(slot<0||slot>3||Tactics.Cost(slot)>energy)throw new BuildFailedException("Illegal arena move");
                }
            }
            var league=new League();
            var elements=new HashSet<Element>();
            for(int z=0;z<8;z++){
                if(league.Eligible(true,true)||!league.CanFight(z,z)||league.CanFight(z,(z+1)%8))
                    throw new BuildFailedException("Arena unlock mismatch");
                elements.Add(Rules.Dex[League.Roster[z]].Type);
                if(!league.Award(z)||league.Award(z)||league.CanFight(z,z)||league.Count!=z+1)
                    throw new BuildFailedException("Duplicate medal");
            }
            if(elements.Count!=8||league.Eligible(false,true)||league.Eligible(true,false)||!league.Eligible(true,true))
                throw new BuildFailedException("Tournament gate");
            if(league.Award(8)||league.Award(9)||!league.Award(10)||league.Award(10)||league.Eligible(true,true))
                throw new BuildFailedException("Champion reward");
            for(int route=0;route<8;route++){
                var story=new EchoStory();
                if(story.Open(8,false,true)||story.Open(8,true,false)||!story.Open(8,true,true))throw new BuildFailedException("Story entry");
                for(int act=0;act<3;act++){
                    int option=1+((route>>act)&1);
                    if(story.Ready(act)||story.Choose(act,option)==false||story.Choose(act,3-option)||story.Win(act))throw new BuildFailedException("Choice gate");
                    if(story.Inspect(act,3-option)||!story.Inspect(act,option)||!story.Ready(act)||!story.Win(act)||story.Win(act))throw new BuildFailedException("Story progression");
                    if(act<2&&!story.Open(9+act,true,true))throw new BuildFailedException("Next chapter");
                    if(story.Claim(act)||!story.Accept(act)||story.Claim(act))throw new BuildFailedException("Side quest gate");
                    story.Find(act,0);story.Find(act,1);
                    if(!story.Claim(act)||story.Claim(act))throw new BuildFailedException("Side reward repeated");
                }
                if(story.chapter!=3||story.Ending.Length<10)throw new BuildFailedException("Epilogue");
            }
            CheckMap(0,5,5);CheckMap(1,3,2);CheckMap(2,3,2);CheckMap(3,3,2);CheckMap(4,3,2); for(int z=5;z<=10;z++) CheckMap(z,3,2);
            foreach(var p in World.Routes){
                CheckTile(p.zone,p.x,p.y,12);
                if(!World.Walkable(World.Create(p.to)[p.tx,p.ty])||!Array.Exists(World.Routes,r=>r.zone==p.to&&r.to==p.zone))throw new BuildFailedException("Invalid return route");
            }
            foreach(var p in Trail.Points) CheckTile(p.z,p.x,p.y,7);
            CheckTile(5,10,7,9);CheckTile(6,5,4,9);CheckTile(7,6,5,9);
            for(int z=0;z<11;z++){
                var grid=World.Create(z);
                int x=-1,y=500;Trail.Restore(grid,ref x,ref y);
                if(!World.Walkable(grid[x,y]))throw new BuildFailedException("Invalid recovered position");
                for(int j=1;j<grid.GetLength(1)-1;j++)for(int i=1;i<grid.GetLength(0)-1;i++){
                    if(!World.Walkable(grid[i,j]))continue;
                    x=i;y=j;Trail.Restore(grid,ref x,ref y);
                    if(x!=i||y!=j)throw new BuildFailedException("Valid save moved");
                }
            }
            if(Trail.Ready(6,1)||!Trail.Ready(14,1)||!Trail.Ready(1,0)||!Trail.Ready(16,2))throw new BuildFailedException("Invalid quest state");
            int flags=0;for(int i=0;i<6;i++)if(!Trail.Take(ref flags,i)||Trail.Take(ref flags,i))throw new BuildFailedException("Duplicate reward");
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
            var map=World.Create(zone);var seen=new bool[map.GetLength(0),map.GetLength(1)];var queue=new Queue<Vector2Int>();
            if(Tracking.Habitat(zone)){
                int flags=0;
                for(int day=0;day<5;day++){
                    var spots=Tracking.Signs(map,zone,day);
                    int species=Tracking.Species(zone,day);
                    if(species<0||species>=Rules.Dex.Length||new HashSet<Vector2Int>(spots).Count!=3)
                        throw new BuildFailedException("Bad tracking route");
                    var origin=new Vector2Int(x,y);
                    foreach(var spot in spots){
                        if(Wayfinding.Find(map,origin,spot)==null)throw new BuildFailedException("Unreachable sign");
                        origin=spot;
                    }
                    flags=Tracking.Advance(flags,zone);
                    if(Tracking.Stage(flags,zone)!=Math.Min(3,day+1))throw new BuildFailedException("Tracking progress");
                }
            }
            var cache=Journey.Cache(map,zone);
            if(!World.Walkable(map[cache.x,cache.y]))throw new BuildFailedException("Blocked cache "+zone);
            if(!World.Walkable(map[x,y]))throw new BuildFailedException("Blocked spawn.");
            var directions=new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
            queue.Enqueue(new Vector2Int(x,y));seen[x,y]=true;
            while(queue.Count>0){var p=queue.Dequeue();foreach(var d in directions){var n=p+d;if(n.x<0||n.y<0||n.x>=map.GetLength(0)||n.y>=map.GetLength(1)||seen[n.x,n.y]||!World.Walkable(map[n.x,n.y]))continue;seen[n.x,n.y]=true;queue.Enqueue(n);}}
            var route=Wayfinding.Find(map,new Vector2Int(x,y),cache);
            var cursor=new Vector2Int(x,y);
            if(route==null)throw new BuildFailedException("Missing route to cache");
            foreach(var step in route){
                if(!World.Walkable(map[step.x,step.y])||Mathf.Abs(cursor.x-step.x)+Mathf.Abs(cursor.y-step.y)!=1)
                    throw new BuildFailedException("Invalid route step");
                cursor=step;
            }
            if(cursor!=cache)throw new BuildFailedException("Route missed cache");
            if(!seen[cache.x,cache.y])throw new BuildFailedException("Unreachable cache");
            for(int j=1;j<map.GetLength(1)-1;j++)for(int i=1;i<map.GetLength(0)-1;i++){
                int k=map[i,j];if(World.Walkable(k)&&!seen[i,j])throw new BuildFailedException("Isolated walkable tile in zone "+zone+" at "+i+","+j);
                if(k!=5&&k!=6&&k!=7&&k!=8&&k!=9&&k!=12&&k!=14)continue;
                bool reachable=false;foreach(var d in directions)reachable|=seen[i+d.x,j+d.y];
                if(!reachable)throw new BuildFailedException("Unreachable interaction in zone "+zone+" at "+i+","+j);
            }
        }

    }
}
