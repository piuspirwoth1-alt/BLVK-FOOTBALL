#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class BLVKBrandingSetup
{
    private const string IconPath = "Assets/Art/Branding/BLVKFootballIcon.png";

    [MenuItem("BLVK/Generate App Icon")]
    public static void GenerateAppIcon()
    {
        string folder = Path.GetDirectoryName(IconPath);
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        const int size = 512;
        Texture2D icon = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color navy = new Color(0.025f, 0.055f, 0.12f, 1f);
        Color gold = new Color(0.96f, 0.68f, 0.12f, 1f);
        Color white = new Color(0.96f, 0.97f, 1f, 1f);
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float nx = (x - size * 0.5f) / (size * 0.5f);
            float ny = (y - size * 0.5f) / (size * 0.5f);
            bool shield = Mathf.Abs(nx) < 0.78f && ny > -0.82f && ny < 0.72f &&
                          (ny > 0.25f || Mathf.Abs(nx) < 0.78f * (ny + 1.0f) / 1.25f);
            pixels[y * size + x] = shield ? gold : navy;
        }

        Vector2 ball = new Vector2(size * 0.5f, size * 0.54f);
        float radius = size * 0.22f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            Vector2 p = new Vector2(x, y);
            float d = Vector2.Distance(p, ball);
            if (d < radius)
            {
                float angle = Mathf.Atan2(p.y - ball.y, p.x - ball.x);
                bool seam = Mathf.Abs(Mathf.Sin(angle * 3f)) < 0.055f ||
                            Mathf.Abs(Mathf.Cos(angle * 5f + d / radius)) < 0.045f;
                pixels[y * size + x] = seam ? navy : white;
            }
        }

        icon.SetPixels(pixels);
        icon.Apply();
        File.WriteAllBytes(IconPath, icon.EncodeToPNG());
        Object.DestroyImmediate(icon);
        AssetDatabase.Refresh();

        Texture2D imported = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        PlayerSettings.SetIcons(NamedBuildTarget.Android, new[] { imported }, IconKind.Any);
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { imported }, IconKind.Any);
        Debug.Log("BLVK Football app icon generated and assigned. Check Player Settings > Icons before release.");
    }
}
#endif