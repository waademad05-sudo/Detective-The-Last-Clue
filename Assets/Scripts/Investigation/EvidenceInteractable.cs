using UnityEngine;

namespace DetectiveLastClue
{
    public class EvidenceInteractable : MonoBehaviour
    {
        [SerializeField] private string evidenceId;
        [SerializeField] private string displayName = "Unknown clue";
        [TextArea, SerializeField] private string description;
        [SerializeField] private bool collectOnInteract = true;

        public string EvidenceId => evidenceId;
        public string DisplayName => displayName;
        public string Description => description;
        public bool IsCollected => SaveManager.Instance != null && SaveManager.Instance.HasEvidence(evidenceId);

        public void Configure(string id, string title, string details)
        {
            evidenceId = id;
            displayName = title;
            description = details;
        }

        public bool CollectByPlayer()
        {
            if (IsCollected || string.IsNullOrWhiteSpace(evidenceId)) return false;
            SaveManager.Instance?.AddEvidence(evidenceId);
            return true;
        }

        public void Interact(EvidenceCollector collector)
        {
            if (collectOnInteract && collector != null && collector.Collect(this))
                gameObject.SetActive(false);
        }
    }
}

