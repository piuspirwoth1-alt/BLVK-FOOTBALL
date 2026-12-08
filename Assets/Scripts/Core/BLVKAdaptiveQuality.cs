using UnityEngine;
using UnityEngine.Rendering;

public class BLVKAdaptiveQuality : MonoBehaviour
{
    public enum QualityTier { Low, Balanced, High }

    public static QualityTier SelectedTier { get; private set; }

    private void Awake()
    {
        int memoryMb = SystemInfo.systemMemorySize;
        int graphicsMemoryMb = SystemInfo.graphicsMemorySize;
        bool supportsShadows = SystemInfo.supportsShadows;

        if (memoryMb >= 6000 && graphicsMemoryMb >= 3000 && supportsShadows)
            Apply(QualityTier.High);
        else if (memoryMb >= 3500 && graphicsMemoryMb >= 1500 && supportsShadows)
            Apply(QualityTier.Balanced);
        else
            Apply(QualityTier.Low);
    }

    private void Apply(QualityTier tier)
    {
        SelectedTier = tier;
        QualitySettings.vSyncCount = 0;
        QualitySettings.lodBias = tier == QualityTier.High ? 1.5f : tier == QualityTier.Balanced ? 1f : 0.7f;
        QualitySettings.shadowDistance = tier == QualityTier.High ? 45f : tier == QualityTier.Balanced ? 22f : 0f;
        QualitySettings.antiAliasing = tier == QualityTier.High ? 2 : 0;
        QualitySettings.softParticles = tier != QualityTier.Low;
        Application.targetFrameRate = tier == QualityTier.High ? 60 : tier == QualityTier.Balanced ? 45 : 30;
        Debug.Log("BLVK adaptive graphics selected: " + tier + " | RAM " +
            SystemInfo.systemMemorySize + " MB | GPU memory " + SystemInfo.graphicsMemorySize + " MB");
    }
}