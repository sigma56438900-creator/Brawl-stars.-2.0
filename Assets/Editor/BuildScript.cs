using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using BrawlTwo;

public static class BuildScript
{
    public static void BuildAndroid()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Game Bootstrap");
        root.AddComponent<GameBootstrap>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes=new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity",true) };

        PlayerSettings.companyName="Sigma Studio";
        PlayerSettings.productName="Brawl Stars 2.0";
        PlayerSettings.applicationIdentifier="com.sigmastudio.brawlstars20";
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.sigmastudio.brawlstars20");
        PlayerSettings.Android.minSdkVersion=MinimumAndroidSdk();
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.stripEngineCode=true;

        var options=new BuildPlayerOptions
        {
            scenes=new[] { "Assets/Scenes/Main.unity" },
            locationPathName="Build/Android/BrawlStars20.apk",
            target=BuildTarget.Android,
            options=BuildOptions.None
        };
        var report=BuildPipeline.BuildPlayer(options);
        if (report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Android build failed: "+report.summary.result);
        Debug.Log("APK created at Build/Android/BrawlStars20.apk");
    }

    private static AndroidSdkVersions MinimumAndroidSdk()
    {
        return AndroidSdkVersions.AndroidApiLevel23;
    }
}
