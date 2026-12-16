using UnityEngine;

namespace DetectiveLastClue
{
    public class SceneReturnController : MonoBehaviour
    {
        public void MainMenu() => GameFlow.Instance?.OpenMainMenu();
        public void CaseSelect() => GameFlow.Instance?.OpenCaseSelect();
    }
}
