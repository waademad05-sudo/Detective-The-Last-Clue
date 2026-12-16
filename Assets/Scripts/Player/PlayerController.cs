using UnityEngine;

namespace DetectiveLastClue
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float moveSpeed = 4.5f;
        [SerializeField, Min(1f)] private float sprintMultiplier = 1.65f;
        [SerializeField] private float minX = -9.0f;
        [SerializeField] private float maxX = 9.0f;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private LayerMask groundLayers = ~0;
        [SerializeField, Min(0.05f)] private float groundRadius = 0.16f;
        [SerializeField] private Transform visual;
        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private Sprite idleSprite;
        private Sprite walkSprite;
        private float horizontal;
        private bool sprinting;
        private float? autoTargetX;
        private Vector3 visualRest;
        private Vector3 visualBaseScale;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 3f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var capsule = GetComponent<CapsuleCollider2D>();
            if (capsule != null)
            {
                capsule.size = new Vector2(1.0f, 3.2f);
                capsule.offset = new Vector2(0f, 0.3f);
            }
            if (groundCheck != null) groundCheck.localPosition = new Vector3(0f, -1.55f, 0f);
            if (visual != null)
            {
                visual.localScale = new Vector3(1.12f, 1.12f, 1f);
                visualRest = visual.localPosition;
                spriteRenderer = visual.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    Sprite v2Idle = NoirEvidenceArt.LoadCharacterSprite("AlexMorganSideV2");
                    Sprite v2Walk = NoirEvidenceArt.LoadCharacterSprite("AlexMorganSideWalkV2");
                    if (v2Idle != null)
                    {
                        spriteRenderer.sprite = v2Idle;
                        idleSprite = v2Idle;
                    }
                    else
                    {
                        idleSprite = spriteRenderer.sprite;
                    }
                    walkSprite = v2Walk != null ? v2Walk : idleSprite;
                    float hUnits = Mathf.Max(0.1f, spriteRenderer.sprite.bounds.size.y);
                    float scaleFactor = 5.0f / hUnits;
                    visualBaseScale = new Vector3(scaleFactor, scaleFactor, 1f);
                    visual.localScale = visualBaseScale;
                    visualRest = new Vector3(0f, -1.35f - spriteRenderer.sprite.bounds.min.y * scaleFactor, 0f);
                    visual.localPosition = visualRest;
                }
                else
                {
                    visualBaseScale = visual.localScale;
                }
            }
        }

        public void SetMoveTarget(float worldX) => autoTargetX = Mathf.Clamp(worldX, minX, maxX);
        public void ClearMoveTarget() => autoTargetX = null;

        private void Update()
        {
            float manual = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(manual) > 0.05f)
            {
                autoTargetX = null;
                horizontal = manual;
            }
            else if (autoTargetX.HasValue)
            {
                float delta = autoTargetX.Value - transform.position.x;
                if (Mathf.Abs(delta) <= 0.25f)
                {
                    autoTargetX = null;
                    horizontal = 0f;
                }
                else
                {
                    horizontal = Mathf.Sign(delta);
                }
            }
            else
            {
                horizontal = 0f;
            }

            sprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            bool moving = Mathf.Abs(horizontal) > 0.05f && IsGrounded();

            if (visual != null)
            {
                float dirSign = Mathf.Abs(horizontal) > 0.01f
                    ? (horizontal < 0 ? -1f : 1f)
                    : Mathf.Sign(visual.localScale.x == 0f ? 1f : visual.localScale.x);

                float breath = moving ? 0f : Mathf.Sin(Time.time * 2.2f) * 0.014f;
                visual.localScale = new Vector3(Mathf.Abs(visualBaseScale.x) * dirSign, visualBaseScale.y * (1f + breath), 1f);

                float bobFreq = sprinting ? 17f : 12f;
                visual.localPosition = visualRest + Vector3.up * (moving ? Mathf.Abs(Mathf.Sin(Time.time * bobFreq)) * 0.055f : 0f);
            }

            if (spriteRenderer != null && walkSprite != null && idleSprite != null)
            {
                float stepFreq = sprinting ? 18f : 13f;
                bool showWalk = moving && Mathf.Sin(Time.time * stepFreq) > 0f;
                spriteRenderer.sprite = showWalk ? walkSprite : idleSprite;
            }
        }

        private void FixedUpdate()
        {
            Vector2 position = body.position;
            float boundedX = Mathf.Clamp(position.x, minX, maxX);
            if (!Mathf.Approximately(position.x, boundedX)) body.position = new Vector2(boundedX, position.y);
            float direction = horizontal;
            if ((boundedX <= minX && direction < 0f) || (boundedX >= maxX && direction > 0f)) direction = 0f;
            float speed = moveSpeed * (sprinting ? sprintMultiplier : 1f);
            body.velocity = new Vector2(direction * speed, body.velocity.y);
            if (Mathf.Abs(horizontal) > 0.05f && IsGrounded()) NoirAudioDirector.Instance?.PlayFootstep();
        }

        private bool IsGrounded()
        {
            Vector2 point = groundCheck != null ? groundCheck.position : (Vector2)transform.position + Vector2.down * 0.85f;
            return Physics2D.OverlapCircle(point, groundRadius, groundLayers) != null;
        }

        private void OnDrawGizmosSelected()
        {
            Vector2 point = groundCheck != null ? groundCheck.position : (Vector2)transform.position + Vector2.down * 0.85f;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(point, groundRadius);
        }
    }
}
