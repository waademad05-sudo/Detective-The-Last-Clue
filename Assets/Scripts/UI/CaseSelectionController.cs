using UnityEngine;
using UnityEngine.UI;

namespace DetectiveLastClue
{
    public class CaseSelectionController : MonoBehaviour
    {
        [SerializeField] private Transform buttonContainer;
        [SerializeField] private Button caseButtonPrefab;
        [SerializeField] private Sprite[] caseArtwork;

        private void Start()
        {
            NoirAudioDirector.EnsureInstance();
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null)
                foreach (Text t in canvas.GetComponentsInChildren<Text>(true))
                    if (t != null) t.font = NoirRuntimeTheme.UIFont;
            BuildButtons();
        }

        public void BuildButtons()
        {
            if (buttonContainer == null || caseButtonPrefab == null) return;
            for (int i = buttonContainer.childCount - 1; i >= 0; i--)
                Destroy(buttonContainer.GetChild(i).gameObject);

            int unlocked = SaveManager.Instance != null ? SaveManager.Instance.HighestUnlockedCase : 0;
            for (int i = 0; i < CaseCatalog.All.Length; i++)
            {
                int index = i;
                CaseDefinition definition = CaseCatalog.All[i];
                bool available = i <= unlocked;
                bool completed = SaveManager.Instance != null && SaveManager.Instance.HasCompletedCase(i);
                Button button = Instantiate(caseButtonPrefab, buttonContainer);

                Image card = button.GetComponent<Image>();
                Sprite art = (caseArtwork != null && i < caseArtwork.Length && caseArtwork[i] != null)
                    ? caseArtwork[i]
                    : NoirEvidenceArt.GetCaseSceneSprite(i);
                if (card != null && art != null)
                {
                    card.sprite = art;
                    card.preserveAspect = false;
                    card.color = available
                        ? (completed ? new Color(0.84f, 0.84f, 0.84f, 1f) : new Color(0.92f, 0.90f, 0.88f, 1f))
                        : new Color(0.30f, 0.32f, 0.34f, 1f);
                }

                // Add smooth vertical gradient scrim behind text on the lower half of each card
                Transform oldScrim = button.transform.Find("Card Scrim");
                GameObject scrimObj = oldScrim != null ? oldScrim.gameObject : new GameObject("Card Scrim", typeof(RectTransform), typeof(Image));
                scrimObj.transform.SetParent(button.transform, false);
                RectTransform scrimRect = scrimObj.GetComponent<RectTransform>();
                scrimRect.anchorMin = new Vector2(0f, 0f);
                scrimRect.anchorMax = new Vector2(1f, 0.56f);
                scrimRect.offsetMin = Vector2.zero;
                scrimRect.offsetMax = Vector2.zero;
                Image scrimImg = scrimObj.GetComponent<Image>();
                scrimImg.sprite = GetGradientScrimSprite();
                scrimImg.color = Color.white;
                scrimImg.raycastTarget = false;
                scrimObj.transform.SetAsFirstSibling();

                Outline frame = button.GetComponent<Outline>();
                if (frame == null) frame = button.gameObject.AddComponent<Outline>();
                frame.effectColor = completed
                    ? new Color(.35f, .76f, .44f, .95f)
                    : available
                        ? new Color(.78f, .54f, .28f, .95f)
                        : new Color(.24f, .26f, .29f, .85f);
                frame.effectDistance = new Vector2(3f, -3f);
                frame.useGraphicAlpha = true;

                Text label = button.GetComponentInChildren<Text>(true);
                if (label != null)
                {
                    label.transform.SetAsLastSibling();
                    string diffKey = string.IsNullOrEmpty(definition.difficulty) ? "medium" : definition.difficulty;
                    string difficulty = ArabicLocalization.Get(diffKey);
                    string statusTag = completed
                        ? $"✓  {ArabicLocalization.Get("grade_label")}: {SaveManager.Instance.GetCaseGrade(i)}"
                        : available
                            ? $"{definition.evidence.Length} {ArabicLocalization.Get("clues")}"
                            : ArabicLocalization.Get("locked");

                    string rawText = $"القضية {i + 1}  •  {difficulty}\n{ArabicLocalization.CaseTitle(definition)}\n{statusTag}";
                    label.text = ArabicLocalization.Fix(rawText);
                    label.font = NoirRuntimeTheme.UIFont;
                    label.alignment = TextAnchor.LowerCenter;
                    label.fontSize = 20;
                    label.horizontalOverflow = HorizontalWrapMode.Wrap;
                    label.verticalOverflow = VerticalWrapMode.Overflow;
                    label.color = available ? new Color(.98f, .90f, .72f, 1f) : new Color(.78f, .79f, .82f, 1f);
                    RectTransform lRect = label.GetComponent<RectTransform>();
                    lRect.anchorMin = Vector2.zero;
                    lRect.anchorMax = Vector2.one;
                    lRect.offsetMin = new Vector2(12, 14);
                    lRect.offsetMax = new Vector2(-12, -10);

                    Shadow typeShadow = label.GetComponent<Shadow>();
                    if (typeShadow == null) typeShadow = label.gameObject.AddComponent<Shadow>();
                    typeShadow.effectColor = new Color(.01f, .012f, .018f, .98f);
                    typeShadow.effectDistance = new Vector2(2f, -2f);
                    typeShadow.useGraphicAlpha = true;
                }

                button.interactable = available;
                ColorBlock colors = button.colors;
                colors.normalColor = available ? Color.white : new Color(0.45f, 0.45f, 0.48f, 1f);
                colors.highlightedColor = new Color(1f, 0.85f, 0.70f, 1f);
                colors.selectedColor = new Color(0.75f, 0.28f, 0.24f, 1f);
                button.colors = colors;
                button.onClick.AddListener(() => GameFlow.Instance?.StartCase(index));
            }
        }

        public void BackToMenu() => GameFlow.Instance?.OpenMainMenu();

        private static Sprite gradientScrimSprite;
        private static Sprite GetGradientScrimSprite()
        {
            if (gradientScrimSprite != null) return gradientScrimSprite;
            var tex = new Texture2D(4, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[4 * 64];
            for (int y = 0; y < 64; y++)
            {
                float t = 1f - y / 63f; // t=1 at bottom, 0 at top
                float a = Mathf.SmoothStep(0f, 0.94f, Mathf.Pow(t, 0.72f));
                Color c = new Color(0.03f, 0.045f, 0.068f, a);
                for (int x = 0; x < 4; x++) px[y * 4 + x] = c;
            }
            tex.SetPixels(px);
            tex.Apply();
            gradientScrimSprite = Sprite.Create(tex, new Rect(0, 0, 4, 64), new Vector2(0.5f, 0.5f));
            return gradientScrimSprite;
        }
    }
}
