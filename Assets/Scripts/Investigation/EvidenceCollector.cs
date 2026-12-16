using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DetectiveLastClue
{
    public class EvidenceCollector : MonoBehaviour
    {
        public static event Action<EvidenceInteractable> EvidenceCollected;
        [SerializeField] private Transform player;
        [SerializeField, Min(0.1f)] private float interactionRadius = 1.45f;
        [SerializeField] private LayerMask interactableLayers = ~0;
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private Text promptText;
        private readonly HashSet<string> collected = new HashSet<string>();
        private EvidenceInteractable nearby;

        private void Update()
        {
            nearby = FindNearest();
            if (promptText != null)
                promptText.text = nearby != null ? $"[E]  EXAMINE  {nearby.DisplayName}" : string.Empty;

            if (nearby != null && Input.GetKeyDown(interactKey))
                nearby.Interact(this);
        }

        public bool Collect(EvidenceInteractable evidence)
        {
            if (evidence == null || string.IsNullOrWhiteSpace(evidence.EvidenceId)) return false;
            if (!collected.Add(evidence.EvidenceId)) return false;
            SaveManager.Instance?.AddEvidence(evidence.EvidenceId);
            EvidenceCollected?.Invoke(evidence);
            nearby = null;
            return true;
        }

        public IReadOnlyCollection<string> CollectedIds => collected;

        private EvidenceInteractable FindNearest()
        {
            if (player == null) return null;
            Collider2D[] hits = Physics2D.OverlapCircleAll(player.position, interactionRadius, interactableLayers);
            EvidenceInteractable best = null;
            float bestDistance = float.MaxValue;
            foreach (Collider2D hit in hits)
            {
                EvidenceInteractable candidate = hit.GetComponentInParent<EvidenceInteractable>();
                if (candidate == null || candidate.IsCollected) continue;
                float distance = (candidate.transform.position - player.position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; best = candidate; }
            }
            return best;
        }

        private void OnDrawGizmosSelected()
        {
            if (player == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(player.position, interactionRadius);
        }
    }
}
