using UnityEngine;
using UnityEngine.SceneManagement;

namespace DetectiveLastClue
{
    public class GameFlow : MonoBehaviour
    {
        public static GameFlow Instance { get; private set; }
        public static int SelectedCaseIndex { get; private set; }
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string caseSelectScene = "CaseSelect";
        [SerializeField] private string investigationScene = "Investigation";
        [SerializeField] private string caseResultScene = "CaseResult";
        [SerializeField] private string finaleScene = "Finale";

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetSelectedCase(int index)
        {
            SelectedCaseIndex = Mathf.Clamp(index, 0, CaseCatalog.All.Length - 1);
            SaveManager.Instance?.SetLastPlayedCase(SelectedCaseIndex);
        }

        public void StartNewGame()
        {
            SaveManager.Instance?.ResetProgress();
            SetSelectedCase(0);
            OpenCaseSelect();
        }

        public void OpenMainMenu() => Load(mainMenuScene);
        public void OpenCaseSelect() => Load(caseSelectScene);
        public void OpenInvestigation() => Load(investigationScene);
        public void OpenFinale() => Load(finaleScene);

        public void ContinueGame()
        {
            int next = SaveManager.Instance != null ? SaveManager.Instance.HighestUnlockedCase : 0;
            SetSelectedCase(next);
            OpenCaseSelect();
        }

        public void StartCase(int index)
        {
            if (index < 0 || index >= CaseCatalog.All.Length) return;
            if (SaveManager.Instance != null && index > SaveManager.Instance.HighestUnlockedCase) return;
            SetSelectedCase(index);
            OpenInvestigation();
        }

        public void CompleteCurrentCase()
        {
            SaveManager.Instance?.CompleteCase(SelectedCaseIndex);
            Load(caseResultScene);
        }

        public void ContinueAfterCase()
        {
            if (SelectedCaseIndex >= CaseCatalog.All.Length - 1) OpenFinale();
            else OpenCaseSelect();
        }

        public void QuitGame() => Application.Quit();

        private static void Load(string sceneName)
        {
            if (!string.IsNullOrWhiteSpace(sceneName)) SceneManager.LoadScene(sceneName);
        }
    }
}
