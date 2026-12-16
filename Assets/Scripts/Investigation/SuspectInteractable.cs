using UnityEngine;

namespace DetectiveLastClue
{
    public class SuspectInteractable : MonoBehaviour
    {
        [SerializeField] private int caseIndex;
        [SerializeField] private string suspectId;
        public string SuspectId => suspectId;

        public void Configure(int index, string id)
        {
            caseIndex = index;
            suspectId = id;
        }

        public void Interact(CaseGameplayController controller)
        {
            if (controller != null) controller.BeginInterview(caseIndex, suspectId);
        }
    }
}
