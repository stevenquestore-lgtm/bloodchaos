#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Cheprasov.Editor
{
    public static class BuildAndroid
    {
        public static void PerformBuild()
        {
            ProjectBootstrap.EnsureScene();
            const string output = "Build/Android/LastDistrict.apk";
            Directory.CreateDirectory(Path.GetDirectoryName(output));

            PlayerSettings.productName = "Чепрасов: Последний район";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "ru.webster.lastdistrict");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;

            var scenes = new[] { "Assets/Scenes/City.unity" };
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Android build failed: " + report.summary.result);
            Debug.Log("APK created: " + output + " (" + report.summary.totalSize + " bytes)");
        }
    }
}
#endif
