using UnityEngine;

namespace DetectiveLastClue
{
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float smoothTime = 0.16f;
        [SerializeField] private Vector2 minBounds = new Vector2(-2.25f, -0.5f);
        [SerializeField] private Vector2 maxBounds = new Vector2(2.25f, 0.5f);
        [SerializeField] private Vector2 cinematicLookOffset = new Vector2(1.4f, 0f);
        private Vector3 velocity;
        private bool hasStageBounds;
        private float stageHalfWidth;
        private float stageHalfHeight;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 destination = ComputeDestination();
            transform.position = Vector3.SmoothDamp(transform.position, destination, ref velocity, smoothTime);
        }

        public void SetTarget(Transform followTarget)
        {
            target = followTarget;
            Camera cam = GetComponent<Camera>();
            if (cam != null && cam.orthographic) cam.orthographicSize = 4.8f;
            SnapNow();
        }

        public void SetStageBounds(float backdropHalfWidth, float backdropHalfHeight)
        {
            hasStageBounds = true;
            stageHalfWidth = backdropHalfWidth;
            stageHalfHeight = backdropHalfHeight;
            SnapNow();
        }

        public void SetVerticalOffset(float yOffset)
        {
            cinematicLookOffset = new Vector2(cinematicLookOffset.x, yOffset);
            SnapNow();
        }

        private void SnapNow()
        {
            if (target == null) return;
            velocity = Vector3.zero;
            transform.position = ComputeDestination();
        }

        private Vector3 ComputeDestination()
        {
            float effMinX = minBounds.x;
            float effMaxX = maxBounds.x;
            float effMinY = minBounds.y;
            float effMaxY = maxBounds.y;

            Camera cam = GetComponent<Camera>();
            if (hasStageBounds && cam != null && cam.orthographic)
            {
                float camHalfH = cam.orthographicSize;
                float camHalfW = camHalfH * cam.aspect;
                float safeX = Mathf.Max(0f, stageHalfWidth - camHalfW);
                float safeY = Mathf.Max(0f, stageHalfHeight - camHalfH);
                effMinX = -safeX;
                effMaxX = safeX;
                effMinY = -safeY;
                effMaxY = safeY;
            }

            float targetX = Mathf.Clamp(target.position.x + cinematicLookOffset.x, effMinX, effMaxX);
            float targetY = Mathf.Clamp(cinematicLookOffset.y, effMinY, effMaxY);
            return new Vector3(targetX, targetY, transform.position.z);
        }
    }
}
