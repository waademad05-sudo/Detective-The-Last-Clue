using UnityEngine;

namespace DetectiveLastClue
{
    public static class NoirDisplayBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ConfigureDisplay()
        {
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 32f;
            Screen.SetResolution(3840, 2160, FullScreenMode.FullScreenWindow);
        }
    }
}
