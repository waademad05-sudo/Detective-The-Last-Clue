using UnityEngine;

namespace DetectiveLastClue
{
    public class FinaleCreditsScreen : MonoBehaviour
    {
        private Texture2D sunsetTex;

        private void Start()
        {
            sunsetTex = NoirEvidenceArt.LoadUITexture("EndingSunsetArt");
            NoirAudioDirector.Instance?.PlayCaseSolvedSound();
        }

        private void OnGUI()
        {
            float ui = NoirRuntimeTheme.Scale;
            if (sunsetTex != null)
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), sunsetTex, ScaleMode.ScaleAndCrop);
            else
                CaseResultScreen.DrawBase();

            NoirRuntimeTheme.DrawCinematicOverlay(false);

            // Sleek dark right-side narrative panel so the detective silhouette on the left stays completely visible!
            float pw = Mathf.Min(760f * ui, Screen.width * .56f);
            float ph = Mathf.Min(640f * ui, Screen.height * .80f);
            Rect box = new Rect(Screen.width - pw - 56f * ui, (Screen.height - ph) * .5f, pw, ph);
            GUI.Box(box, "", NoirRuntimeTheme.Panel);

            GUI.Label(new Rect(box.x + 28 * ui, box.y + 28 * ui, box.width - 56 * ui, 54 * ui),
                ArabicLocalization.Fix(ArabicLocalization.Get("story_end_title") + "  —  " + ArabicLocalization.Get("case_08")),
                NoirRuntimeTheme.Label(32, TextAnchor.MiddleCenter, new Color(.96f, .86f, .62f)));
            NoirRuntimeTheme.GoldRule(new Rect(box.x + 56 * ui, box.y + 90 * ui, box.width - 112 * ui, 2));

            Rect bodyRect = new Rect(box.x + 42 * ui, box.y + 114 * ui, box.width - 84 * ui, 250 * ui);
            string bodyText = ArabicLocalization.FixWrappedForWidth(ArabicLocalization.Get("story_end_body"), bodyRect.width, Mathf.RoundToInt(20 * ui));
            GUI.Label(bodyRect, bodyText, NoirRuntimeTheme.Label(20, TextAnchor.MiddleCenter, new Color(.90f, .87f, .80f), FontStyle.Normal));

            // Campaign Stats summary
            int totalClues = 0, foundClues = 0, solvedCount = 0;
            for (int i = 0; i < CaseCatalog.All.Length; i++)
            {
                if (SaveManager.Instance != null && SaveManager.Instance.HasCompletedCase(i)) solvedCount++;
                foreach (EvidenceDefinition e in CaseCatalog.All[i].evidence)
                {
                    totalClues++;
                    if (SaveManager.Instance != null && SaveManager.Instance.HasEvidence(e.id)) foundClues++;
                }
            }

            Rect statsBox = new Rect(box.x + 48 * ui, box.y + 382 * ui, box.width - 96 * ui, 86 * ui);
            GUI.Box(statsBox, "", NoirRuntimeTheme.Card);
            GUI.Label(statsBox,
                ArabicLocalization.Fix($"القضايا المحلولة:  {solvedCount}/{CaseCatalog.All.Length}    •    الأدلة:  {foundClues}/{totalClues}"),
                NoirRuntimeTheme.Label(20, TextAnchor.MiddleCenter, new Color(.94f, .76f, .44f)));

            GUI.Label(new Rect(box.x + 30 * ui, box.y + 482 * ui, box.width - 60 * ui, 52 * ui),
                ArabicLocalization.Fix(ArabicLocalization.Get("credits") + "\n" + ArabicLocalization.Get("thanks")),
                NoirRuntimeTheme.Label(16, TextAnchor.MiddleCenter, new Color(.72f, .68f, .60f), FontStyle.Normal));

            if (GUI.Button(new Rect(box.center.x - 165 * ui, box.yMax - 78 * ui, 330 * ui, 52 * ui),
                ArabicLocalization.Fix(ArabicLocalization.Get("ending") + "  —  " + ArabicLocalization.Get("return_menu")),
                NoirRuntimeTheme.CrimsonButton))
                GameFlow.Instance?.OpenMainMenu();

            if (GUI.Button(new Rect(24 * ui, Screen.height - 66 * ui, 180 * ui, 44 * ui),
                ArabicLocalization.Fix(ArabicLocalization.Get("quit")), NoirRuntimeTheme.Button))
                GameFlow.Instance?.QuitGame();
        }
    }
}
