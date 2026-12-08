#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BLVKProjectSetup
{
    [MenuItem("BLVK/Setup Android Prototype Scene")]
    public static void SetupPrototypeScene()
    {
        const string folder = "Assets/Scenes";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "BLVKMatch";

        GameObject bootstrap = new GameObject("BLVK Match Prototype");
        bootstrap.AddComponent<BLVKMatchBootstrap>();

        const string scenePath = folder + "/BLVKMatch.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        Debug.Log("BLVK Football prototype scene created.");
    }

    // Called by the GitHub Actions cloud build.
    public static void BuildAndroid()
    {
        SetupPrototypeScene();

        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.blvkfootball.game");
        PlayerSettings.companyName = "BLVK";
        PlayerSettings.productName = "BLVK FOOTBALL";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.buildAppBundle = false;

        const string output = "Build/Android/BLVKFootball.apk";
        Directory.CreateDirectory("Build/Android");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/BLVKMatch.unity" },
            locationPathName = output,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("BLVK Football Android build failed: " + report.summary.result);

        Debug.Log("BLVK Football APK created at " + output);
    }
}
#endif
