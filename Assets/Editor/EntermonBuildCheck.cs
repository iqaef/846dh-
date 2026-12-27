using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace Entermon {
    internal sealed class EntermonBuildCheck : IPreprocessBuildWithReport {
        public int callbackOrder => -100;
        public void OnPreprocessBuild(BuildReport report) { Validate(); }
        [MenuItem("Entermon/Validate core")]
        public static void Validate() {
            if(Rules.Dex.Length!=12) throw new BuildFailedException("Expected 12 species.");
            for(int i=0;i<Rules.Dex.Length;i++){
                var a=new Creature(i,3);
                if(a.HP!=a.MaxHP||a.Energy!=10)throw new BuildFailedException("Creature initialization failed.");
                if(Rules.Damage(a,a,false,false,0)<1)throw new BuildFailedException("Invalid damage.");
                if(Rules.Damage(a,a,true,true,0)>Rules.Damage(a,a,true,false,0))throw new BuildFailedException("Guard increases damage.");
                float full=Rules.CaptureChance(a);a.HP=1;
                if(Rules.CaptureChance(a)<=full)throw new BuildFailedException("Capture scaling failed.");
                if(i<6){var evolved=new Creature(i,8);if(!evolved.TryEvolve()||evolved.SpeciesId!=i+6||evolved.HP>evolved.MaxHP||evolved.TryEvolve())throw new BuildFailedException("Evolution failed.");}
                if(i>=6&&a.TryEvolve())throw new BuildFailedException("Unexpected evolution.");
            }
            if(Rules.Multiplier(Element.Flame,Element.Nature)<=1f||Rules.Multiplier(Element.Flame,Element.Tide)>=1f)throw new BuildFailedException("Element rules failed.");
            if(!Array.Exists(EditorBuildSettings.scenes,s=>s.enabled&&s.path=="Assets/Scenes/Start.unity"))throw new BuildFailedException("Missing start scene.");
            Debug.Log("Entermon: core rule and scene validation passed.");
        }
    }
}
