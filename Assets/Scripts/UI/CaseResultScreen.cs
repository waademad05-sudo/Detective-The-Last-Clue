using UnityEngine;

namespace DetectiveLastClue
{
    public class CaseResultScreen : MonoBehaviour
    {
        private bool showNextPreview;
        private Texture2D handcuffsTex;

        private void Start()
        {
            handcuffsTex = NoirEvidenceArt.LoadUITexture("HandcuffsPhoto");
            NoirAudioDirector.Instance?.PlayCaseSolvedSound();
        }

        private void OnGUI()
        {
            DrawBase();
            float ui = NoirRuntimeTheme.Scale;
            CaseDefinition c = CaseCatalog.Get(GameFlow.SelectedCaseIndex);
            bool hasNext = GameFlow.SelectedCaseIndex < CaseCatalog.All.Length - 1;

            float w = Mathf.Min(1160f * ui, Screen.width - 64f * ui);
            float h = Mathf.Min(680f * ui, Screen.height - 64f * ui);
            Rect box = new Rect((Screen.width - w) * .5f, (Screen.height - h) * .5f, w, h);
            GUI.Box(box, "", NoirRuntimeTheme.Panel);

            if (!showNextPreview)
            {
                // Stage 13: Case Solved Card + Handcuffs Photo + Grade + Time + Clues
                GUI.Label(new Rect(box.x + 30 * ui, box.y + 22 * ui, box.width - 60 * ui, 54 * ui),
                    ArabicLocalization.Fix("✓   " + ArabicLocalization.Get("case_closed") + "  —  " + ArabicLocalization.CaseTitle(c)),
                    NoirRuntimeTheme.Label(32, TextAnchor.MiddleCenter, new Color(.52f, .88f, .54f)));

                NoirRuntimeTheme.GoldRule(new Rect(box.x + 60 * ui, box.y + 84 * ui, box.width - 120 * ui, 2));

                // Left: Handcuffs Polaroid Photo
                float photoSize = Mathf.Min(270f * ui, box.height * .48f);
                Rect photoRect = new Rect(box.x + 48 * ui, box.y + 114 * ui, photoSize, photoSize);
                if (handcuffsTex != null)
                    GUI.DrawTexture(photoRect, handcuffsTex, ScaleMode.ScaleToFit);
                else
                    NoirRuntimeTheme.DrawBoxFilled(photoRect, new Color(.08f, .10f, .13f), new Color(.72f, .54f, .32f), 3);

                // Right: Resolution summary + Stats card
                float rightX = photoRect.xMax + 34 * ui;
                float rightW = box.xMax - rightX - 48 * ui;

                string grade = SaveManager.Instance != null ? SaveManager.Instance.GetCaseGrade(GameFlow.SelectedCaseIndex) : "A";
                string timeStr = SaveManager.Instance != null ? SaveManager.Instance.GetCaseTime(GameFlow.SelectedCaseIndex) : "02:30";
                int clueCount = c.evidence != null ? c.evidence.Length : 5;
                int suspectCount = c.suspects != null ? c.suspects.Length : 3;

                Rect statsRect = new Rect(rightX, box.y + 114 * ui, rightW, 130 * ui);
                GUI.Box(statsRect, "", NoirRuntimeTheme.Card);
                GUI.Label(new Rect(statsRect.x + 20 * ui, statsRect.y + 12 * ui, statsRect.width - 40 * ui, 34 * ui),
                    ArabicLocalization.Fix($"{ArabicLocalization.Get("grade_label")}:  {grade}    •    {ArabicLocalization.Get("time_label")}:  {timeStr}"),
                    NoirRuntimeTheme.Label(23, TextAnchor.MiddleCenter, new Color(.96f, .80f, .44f)));
                GUI.Label(new Rect(statsRect.x + 20 * ui, statsRect.y + 56 * ui, statsRect.width - 40 * ui, 34 * ui),
                    ArabicLocalization.Fix($"{ArabicLocalization.Get("found_clues_label")}:  {clueCount}/{clueCount}    •    {ArabicLocalization.Get("interviews")}:  {suspectCount}/{suspectCount}"),
                    NoirRuntimeTheme.Label(19, TextAnchor.MiddleCenter, new Color(.84f, .82f, .76f)));

                Rect resRect = new Rect(rightX, statsRect.yMax + 22 * ui, rightW, box.yMax - statsRect.yMax - 125 * ui);
                string resText = ArabicLocalization.FixWrappedForWidth(ArabicLocalization.Resolution(c), resRect.width, Mathf.RoundToInt(19 * ui));
                GUI.Label(resRect, resText, NoirRuntimeTheme.Label(19, TextAnchor.UpperRight, new Color(.86f, .83f, .76f), FontStyle.Normal));

                string nextBtnLabel = hasNext ? ArabicLocalization.Get("continue_btn") : ArabicLocalization.Get("ending");
                if (GUI.Button(new Rect(box.center.x - 165 * ui, box.yMax - 76 * ui, 330 * ui, 52 * ui),
                    ArabicLocalization.Fix(nextBtnLabel), NoirRuntimeTheme.CrimsonButton))
                {
                    if (hasNext) showNextPreview = true;
                    else GameFlow.Instance?.ContinueAfterCase();
                }

                if (GUI.Button(new Rect(24 * ui, Screen.height - 66 * ui, 220 * ui, 44 * ui),
                    ArabicLocalization.Fix(ArabicLocalization.Get("main_menu")), NoirRuntimeTheme.Button))
                    GameFlow.Instance?.OpenMainMenu();
            }
            else
            {
                // Stage 12: Next Case Preview Card
                int nextIdx = GameFlow.SelectedCaseIndex + 1;
                CaseDefinition nextCase = CaseCatalog.Get(nextIdx);
                Texture2D nextArt = NoirEvidenceArt.GetCaseSceneTexture(nextIdx);

                GUI.Label(new Rect(box.x + 30 * ui, box.y + 24 * ui, box.width - 60 * ui, 50 * ui),
                    ArabicLocalization.Fix(ArabicLocalization.Get("next_case_label")),
                    NoirRuntimeTheme.Label(30, TextAnchor.MiddleCenter, new Color(.94f, .82f, .54f)));
                NoirRuntimeTheme.GoldRule(new Rect(box.x + 60 * ui, box.y + 82 * ui, box.width - 120 * ui, 2));

                float cardW = Mathf.Min(520f * ui, box.width * .46f);
                float cardH = cardW * 0.5625f;
                Rect artRect = new Rect(box.x + 48 * ui, box.y + 118 * ui, cardW, cardH);
                if (nextArt != null) GUI.DrawTexture(artRect, nextArt, ScaleMode.ScaleAndCrop);
                NoirRuntimeTheme.DrawBoxFilled(artRect, Color.clear, new Color(.78f, .58f, .32f), 3);

                float rx = artRect.xMax + 34 * ui;
                float rw = box.xMax - rx - 48 * ui;
                GUI.Label(new Rect(rx, box.y + 122 * ui, rw, 44 * ui),
                    ArabicLocalization.Fix($"القضية {nextIdx + 1}:  {ArabicLocalization.CaseTitle(nextCase)}"),
                    NoirRuntimeTheme.Label(26, TextAnchor.MiddleRight, new Color(.96f, .88f, .72f)));
                GUI.Label(new Rect(rx, box.y + 170 * ui, rw, 34 * ui),
                    ArabicLocalization.Fix($"{ArabicLocalization.Location(nextCase)}  •  {ArabicLocalization.Get(nextCase.difficulty)}"),
                    NoirRuntimeTheme.Label(18, TextAnchor.MiddleRight, new Color(.82f, .64f, .38f)));

                Rect hookRect = new Rect(rx, box.y + 220 * ui, rw, 220 * ui);
                string hookText = ArabicLocalization.FixWrappedForWidth(
                    ArabicLocalization.Hook(c) + "\n\n" + ArabicLocalization.Briefing(nextCase),
                    hookRect.width, Mathf.RoundToInt(18 * ui));
                GUI.Label(hookRect, hookText, NoirRuntimeTheme.Label(18, TextAnchor.UpperRight, new Color(.84f, .82f, .76f), FontStyle.Normal));

                if (GUI.Button(new Rect(box.center.x - 165 * ui, box.yMax - 78 * ui, 330 * ui, 52 * ui),
                    ArabicLocalization.Fix(ArabicLocalization.Get("continue_btn")), NoirRuntimeTheme.CrimsonButton))
                {
                    GameFlow.Instance?.ContinueAfterCase();
                }
            }
        }

        internal static void DrawBase()
        {
            Texture2D backdrop = NoirEvidenceArt.LoadUITexture("MenuBlackwoodCity");
            if (backdrop != null)
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backdrop, ScaleMode.ScaleAndCrop);
            GUI.color = new Color(.012f, .020f, .030f, .76f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            NoirRuntimeTheme.DrawCinematicOverlay(true);
        }
    }
}
