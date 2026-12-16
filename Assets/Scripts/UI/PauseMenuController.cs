using UnityEngine;
using UnityEngine.UI;

namespace DetectiveLastClue
{
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        private bool isPaused;
        public bool IsPaused => isPaused;

        private void Start()
        {
            Bind("RESUME", Resume);
            Bind("RESTART CASE", RestartCase);
            Bind("MAIN MENU", ReturnToMenu);
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        }

        private void Bind(string label, UnityEngine.Events.UnityAction action)
        {
            foreach (Button button in GetComponentsInChildren<Button>(true))
            {
                Text text = button.GetComponentInChildren<Text>(true);
                if (text != null && text.text == label) button.onClick.AddListener(action);
            }
        }

        public void TogglePause() => SetPaused(!isPaused);
        public void Resume() => SetPaused(false);

        public void RestartCase()
        {
            SetPaused(false);
            GameFlow.Instance?.OpenInvestigation();
        }

        public void ReturnToMenu()
        {
            SetPaused(false);
            GameFlow.Instance?.OpenMainMenu();
        }

        private void SetPaused(bool paused)
        {
            isPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (pausePanel != null) pausePanel.SetActive(paused);
        }

        private void OnDisable()
        {
            if (isPaused) Time.timeScale = 1f;
            isPaused = false;
        }
    }
}
