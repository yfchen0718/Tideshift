using UnityEngine;

namespace Tideshift.Gameplay
{
    [DefaultExecutionOrder(1100)]
    public sealed class RainCrossingView : MonoBehaviour
    {
        public Vector3 overview = new Vector3(30, 3.8f, -10);
        public float viewSize = 9.5f, smoothTime = .35f;

        TalaPlayer player;
        TalaCamera follow;

        void Start()
        {
            player = FindAnyObjectByType<TalaPlayer>();
            follow = Camera.main ? Camera.main.GetComponent<TalaCamera>() : null;
        }

        void LateUpdate()
        {
            if (!player || !follow) return;
            Vector2 position = player.Body.position;
            if (position.x > 17 && position.x < 44 && position.y > -8)
                follow.FrameOverview(overview, viewSize, smoothTime);
        }
    }
}
