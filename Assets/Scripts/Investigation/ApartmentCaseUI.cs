using UnityEngine;
using UnityEngine.UI;

namespace DetectiveLastClue
{
    public class ApartmentCaseUI : MonoBehaviour
    {
        [SerializeField] private Text objectiveText;
        [SerializeField] private GameObject completePanel;
        [SerializeField] private Text evidenceCountText;
        private const int RequiredEvidence = 3;

        private void OnEnable() => EvidenceCollector.EvidenceCollected += OnEvidenceCollected;
        private void OnDisable() => EvidenceCollector.EvidenceCollected -= OnEvidenceCollected;

        private void Start()
        {
            if (completePanel != null) completePanel.SetActive(false);
            int count = CountCollected();
            UpdateCount(count);
            if (count >= RequiredEvidence) ShowComplete();
        }

        private void OnEvidenceCollected(EvidenceInteractable evidence)
        {
            int count = CountCollected();
            UpdateCount(count);
            if (count >= RequiredEvidence) ShowComplete();
        }

        private int CountCollected()
        {
            int count = 0;
            if (SaveManager.Instance == null) return 0;
            foreach (string id in SaveManager.Instance.CollectedEvidence)
                if (id.StartsWith("case_01_")) count++;
            return count;
        }

        private void UpdateCount(int count)
        {
            if (evidenceCountText != null) evidenceCountText.text = ArabicLocalization.Fix("الأدلة المكتشفة") + "  " + Mathf.Min(count, RequiredEvidence) + " / " + RequiredEvidence;
            if (objectiveText != null && count < RequiredEvidence)
                objectiveText.text = ArabicLocalization.Fix("فتّش الشقة واعثر على الأدلة الثلاثة");
        }

        private void ShowComplete()
        {
            if (objectiveText != null) objectiveText.text = ArabicLocalization.Fix("اكتملت الصورة. حان وقت إغلاق القضية.");
            if (completePanel != null) completePanel.SetActive(true);
        }

        public void CloseCase()
        {
            GameFlow.Instance?.CompleteCurrentCase();
        }
    }
}
