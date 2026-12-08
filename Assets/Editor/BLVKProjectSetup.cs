#if UNITY_EDITOR
using System.IO;
using UnityEditor;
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

        Debug.Log("BLVK Football prototype scene created. Add Android module in Unity Hub, then build APK/AAB.");
    }
}
#endif