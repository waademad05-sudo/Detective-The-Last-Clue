using UnityEngine;
using UnityEngine.SceneManagement;

namespace DetectiveLastClue
{
    /// <summary>Presents the opening splash, rainy Blackwood loading bar, and noir Start Screen.</summary>
    public class SplashScreenController : MonoBehaviour
    {
        private float elapsed;
        private bool loadingMainMenu;
        private Texture2D loadingTex;
        private Texture2D titleTex;

        private void Start()
        {
            loadingTex = NoirEvidenceArt.LoadUITexture("LoadingScreenArt");
            titleTex = NoirEvidenceArt.LoadUITexture("TitleScreenArt");
        }

        private void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            if (loadingMainMenu) return;

            if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
            {
                if (elapsed < 1.9f)
                {
                    // Skip straight to the Start screen on first click/key
                    elapsed = 2.0f;
                }
                else
                {
                    Go();
                }
            }
            else if (elapsed >= 3.8f)
            {
                Go();
            }
        }

        private void OnGUI()
        {
            float ui = NoirRuntimeTheme.Scale;

            // Phase 1 (0..0.65s): Studio / Engine Splash
            if (elapsed < 0.65f)
            {
                float alpha = Mathf.Clamp01(elapsed * 2.4f);
                GUI.color = new Color(.02f, .03f, .045f, 1f);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = new Color(.92f, .86f, .74f, alpha);
                GUI.Label(new Rect(0, Screen.height * .36f, Screen.width, 90),
                    ArabicLocalization.Fix("المحقق: الدليل الأخير"), NoirRuntimeTheme.Label(52));
                GUI.color = new Color(.74f, .22f, .19f, alpha);
                GUI.Label(new Rect(0, Screen.height * .48f, Screen.width, 46),
                    "DETECTIVE : THE LAST CLUE", NoirRuntimeTheme.Label(24));
                GUI.color = Color.white;
                return;
            }

            // Phase 2 (0.65..1.95s): Loading Screen with Silhouette & Crimson Bar
            if (elapsed < 1.95f)
            {
                if (loadingTex != null)
                    GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), loadingTex, ScaleMode.ScaleAndCrop);
                else
                {
                    GUI.color = new Color(.03f, .05f, .07f, 1f);
                    GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                }
                NoirRuntimeTheme.DrawCinematicOverlay(true);

                float p = Mathf.Clamp01((elapsed - 0.65f) / 1.25f);
                int pct = Mathf.RoundToInt(p * 100f);

                GUI.color = new Color(.02f, .03f, .045f, .62f);
                GUI.DrawTexture(new Rect(0, Screen.height * .52f, Screen.width, Screen.height * .48f), Texture2D.whiteTexture);
                GUI.color = Color.white;

                GUI.Label(new Rect(0, Screen.height * .56f, Screen.width, 80 * ui),
                    ArabicLocalization.Fix("المحقق: الدليل الأخير"), NoirRuntimeTheme.Label(50, TextAnchor.MiddleCenter, new Color(.95f, .90f, .80f)));
                GUI.Label(new Rect(0, Screen.height * .64f, Screen.width, 40 * ui),
                    "Detective: The Last Clue", NoirRuntimeTheme.Label(22, TextAnchor.MiddleCenter, new Color(.82f, .32f, .28f)));

                float barW = Mathf.Min(640f * ui, Screen.width * .72f);
                float barH = 22f * ui;
                Rect barBg = new Rect((Screen.width - barW) * .5f, Screen.height * .76f, barW, barH);
                NoirRuntimeTheme.DrawBoxFilled(barBg, new Color(.05f, .07f, .09f, .95f), new Color(.55f, .44f, .28f, .9f), 2);
                GUI.color = new Color(.78f, .19f, .17f, 1f);
                GUI.DrawTexture(new Rect(barBg.x + 3, barBg.y + 3, Mathf.Max(4, (barBg.width - 6) * p), barBg.height - 6), Texture2D.whiteTexture);
                GUI.color = Color.white;

                GUI.Label(new Rect(0, barBg.yMax + 10 * ui, Screen.width, 36 * ui),
                    ArabicLocalization.Fix($"جاري التحميل...  {pct}%"),
                    NoirRuntimeTheme.Label(18, TextAnchor.MiddleCenter, new Color(.84f, .80f, .72f)));
                return;
            }

            // Phase 3 (1.95s+): Title / Start Screen with Vintage Sedan & Streetlamp
            if (titleTex != null)
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), titleTex, ScaleMode.ScaleAndCrop);
            NoirRuntimeTheme.DrawCinematicOverlay(true);

            GUI.color = new Color(.02f, .03f, .04f, .42f);
            GUI.DrawTexture(new Rect(0, Screen.height * .12f, Screen.width, 190 * ui), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUI.Label(new Rect(0, Screen.height * .14f, Screen.width, 84 * ui),
                ArabicLocalization.Fix("المحقق: الدليل الأخير"),
                NoirRuntimeTheme.Label(60, TextAnchor.MiddleCenter, new Color(.96f, .91f, .80f)));
            GUI.Label(new Rect(0, Screen.height * .23f, Screen.width, 44 * ui),
                "DETECTIVE : THE LAST CLUE",
                NoirRuntimeTheme.Label(25, TextAnchor.MiddleCenter, new Color(.85f, .34f, .28f)));

            float pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 3.5f);
            GUI.color = new Color(1f, 1f, 1f, pulse);
            GUI.Label(new Rect(0, Screen.height * .84f, Screen.width, 48 * ui),
                ArabicLocalization.Fix(ArabicLocalization.Get("press_to_start")),
                NoirRuntimeTheme.Label(22, TextAnchor.MiddleCenter, new Color(.96f, .86f, .64f)));
            GUI.color = Color.white;
        }

        private void Go()
        {
            loadingMainMenu = true;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
