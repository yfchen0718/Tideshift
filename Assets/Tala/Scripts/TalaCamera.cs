using UnityEngine;

namespace Tideshift
{
    [DefaultExecutionOrder(1200)]
    public sealed class TalaCamera : MonoBehaviour
    {
        public Transform target;
        public float smoothTime = .18f;
        public Vector2 minPosition = new Vector2(-9, -2);
        public Vector2 maxPosition = new Vector2(23, 5);
        public Vector2 followOffset = new Vector2(0, 1.3f);
        [SerializeField, Min(.05f)] float returnZoomTime = .22f;

        Camera sceneCamera;
        float followSize;
        Vector3 velocity;
        float zoomVelocity;
        int overviewFrame = -1;
        Vector2 overviewCenter;
        float overviewSize;
        float overviewSmoothTime;

        void Awake()
        {
            sceneCamera = GetComponent<Camera>();
            if (sceneCamera) followSize = sceneCamera.orthographicSize;
        }

        // Encounters request composition for this frame. When the request ends,
        // the camera resumes regular follow without another component re-enabling it.
        public void FrameOverview(Vector2 center, float size, float transitionTime)
        {
            overviewFrame = Time.frameCount;
            overviewCenter = center;
            overviewSize = size;
            overviewSmoothTime = transitionTime;
        }

        void LateUpdate()
        {
            if (!target) return;
            Vector2 focus = target.position;
            bool overview = overviewFrame == Time.frameCount;
            Vector2 center = overview ? overviewCenter : new Vector2(
                Mathf.Clamp(focus.x + followOffset.x, minPosition.x, maxPosition.x),
                Mathf.Clamp(focus.y + followOffset.y, minPosition.y, maxPosition.y));
            float movementTime = overview ? overviewSmoothTime : smoothTime;

            if (sceneCamera && sceneCamera.orthographic)
            {
                float size = overview ? overviewSize : followSize;
                sceneCamera.orthographicSize = Mathf.SmoothDamp(sceneCamera.orthographicSize, size,
                    ref zoomVelocity, overview ? overviewSmoothTime : returnZoomTime);
            }

            var desired = new Vector3(center.x, center.y, -10);
            Vector3 next = Vector3.SmoothDamp(transform.position, desired, ref velocity, movementTime);
            if (sceneCamera && sceneCamera.orthographic)
            {
                // The scene limits are framing preferences. Keep Tala clear of the
                // HUD and viewport edges even at narrow aspect ratios or on respawn.
                float halfHeight = sceneCamera.orthographicSize;
                float halfWidth = halfHeight * sceneCamera.aspect;
                float x = Mathf.Clamp(next.x, focus.x - halfWidth * .72f, focus.x + halfWidth * .72f);
                float y = Mathf.Clamp(next.y, focus.y - halfHeight * .72f, focus.y + halfHeight * .66f);
                if (x != next.x) velocity.x = 0;
                if (y != next.y) velocity.y = 0;
                next = new Vector3(x, y, next.z);
            }
            transform.position = next;
        }
    }
}
