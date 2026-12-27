using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace Entermon {
    public static class AndroidPackage {
        [MenuItem("Entermon/Build Android APK")]
        public static void Build(){
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android))
                throw new BuildFailedException("Android Build Support is missing.");
            var platform=UnityEditor.Build.NamedBuildTarget.Android;
            string previous=PlayerSettings.GetApplicationIdentifier(platform);
            bool bundle=EditorUserBuildSettings.buildAppBundle;
            var orientation=PlayerSettings.defaultInterfaceOrientation;
            try{
                PlayerSettings.SetApplicationIdentifier(platform,"com.fraksmeh.ethermon");
                PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
                EditorUserBuildSettings.buildAppBundle=false;
                Directory.CreateDirectory("Builds");
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                    scenes=new[]{"Assets/Scenes/Start.unity"},
                    locationPathName="Builds/ENTERMON.apk",
                    target=BuildTarget.Android,options=BuildOptions.None
                });
                if(report.summary.result!=BuildResult.Succeeded)
                    throw new BuildFailedException("Android build failed: "+report.summary.result);
                Debug.Log("ENTERMON APK: "+report.summary.outputPath);
            }finally{
                EditorUserBuildSettings.buildAppBundle=bundle;
                PlayerSettings.defaultInterfaceOrientation=orientation;
                PlayerSettings.SetApplicationIdentifier(platform,previous);
            }
        }
    }
}
