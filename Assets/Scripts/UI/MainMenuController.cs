using UnityEngine;
using UnityEngine.UI;

namespace DetectiveLastClue
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject helpPanel;

        private void Start()
        {
            NoirAudioDirector.EnsureInstance();
            foreach (Text t in GetComponentsInChildren<Text>(true))
                if (t != null) t.font = NoirRuntimeTheme.UIFont;
            Bind("NEW CASE", NewGame);
            Bind("CONTINUE", ContinueGame);
            Bind("SETTINGS", ToggleSettings);
            Bind("HOW TO PLAY", ToggleHelp);
            Bind("QUIT", Quit);
            Bind("BACK", ToggleSettings);
            Bind("HELP BACK", ToggleHelp);
            UpdateContinueButton();
        }

        private void UpdateContinueButton()
        {
            if (SaveManager.Instance == null) return;
            foreach (Button button in GetComponentsInChildren<Button>(true))
            {
                if (button.name == "CONTINUE")
                {
                    int unlocked = SaveManager.Instance.HighestUnlockedCase + 1;
                    Text label = button.GetComponentInChildren<Text>(true);
                    if (label != null)
                    {
                        label.text = ArabicLocalization.Fix($"{ArabicLocalization.Get("continue")}  ({unlocked}/{CaseCatalog.All.Length})");
                    }
                }
            }
        }

        private void Bind(string label, UnityEngine.Events.UnityAction action)
        {
            foreach (Button button in GetComponentsInChildren<Button>(true))
            {
                if (button.name == label) button.onClick.AddListener(action);
            }
        }

        public void ContinueGame() => GameFlow.Instance?.OpenCaseSelect();
        public void NewGame() => GameFlow.Instance?.StartNewGame();
        public void OpenCaseSelect() => GameFlow.Instance?.OpenCaseSelect();
        public void Quit() => GameFlow.Instance?.QuitGame();

        public void ToggleHelp()
        {
            if (helpPanel == null) return;
            bool next = !helpPanel.activeSelf;
            helpPanel.SetActive(next);
            if (next && settingsPanel != null) settingsPanel.SetActive(false);
        }

        public void ToggleSettings()
        {
            if (settingsPanel == null) return;
            bool next = !settingsPanel.activeSelf;
            settingsPanel.SetActive(next);
            if (next && helpPanel != null) helpPanel.SetActive(false);
        }
    }
}
