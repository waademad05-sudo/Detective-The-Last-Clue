using UnityEngine;

namespace DetectiveLastClue
{
    /// <summary>Uses the display's current resolution and opens the game full screen.</summary>
    public sealed class LaunchDisplayMode : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyFullScreen()
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
    }
}
