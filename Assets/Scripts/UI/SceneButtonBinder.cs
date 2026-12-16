using UnityEngine;
using UnityEngine.UI;

namespace DetectiveLastClue
{
    public class SceneButtonBinder : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private string command;

        public void Configure(Button target, string actionCommand)
        {
            button = target;
            command = actionCommand;
        }

        private void Start()
        {
            if (button == null) button = GetComponent<Button>();
            if (button != null) button.onClick.AddListener(Execute);
        }

        private void Execute()
        {
            if (command == "Menu") GameFlow.Instance?.OpenMainMenu();
            else if (command == "Resume") FindFirstObjectByType<PauseMenuController>()?.Resume();
            else if (command == "Restart") FindFirstObjectByType<PauseMenuController>()?.RestartCase();
            else if (command == "CompleteCase") FindFirstObjectByType<ApartmentCaseUI>()?.CloseCase();
        }
    }
}
