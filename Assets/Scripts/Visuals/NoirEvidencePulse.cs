using UnityEngine;

namespace DetectiveLastClue
{
    /// <summary>Gives discoverable evidence a quiet amber pulse in the crime scene.</summary>
    public sealed class NoirEvidencePulse : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private Vector3 originalScale;
        private Color originalColor;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            originalScale = transform.localScale;
            if (spriteRenderer != null) originalColor = spriteRenderer.color;
        }

        private void Update()
        {
            float pulse = (Mathf.Sin(Time.unscaledTime * 2.6f + transform.position.x) + 1f) * .5f;
            transform.localScale = originalScale * (1f + pulse * .055f);
            if (spriteRenderer != null)
                spriteRenderer.color = Color.Lerp(originalColor, new Color(1f, .78f, .42f, 1f), pulse * .4f);
        }
    }
}
