using UnityEngine;

namespace Tideshift.Gameplay
{
    [DefaultExecutionOrder(200)]
    public sealed class SeaGateReturn : MonoBehaviour
    {
        [SerializeField] DrainageSlice drain;
        [SerializeField] float returnTop = .12f;
        Vector3 originalScale;
        BoxCollider2D gate;
        float originalHeight, closedBottom;

        void Awake()
        {
            gate = drain.isolationWall.GetComponent<BoxCollider2D>();
            originalScale = gate.transform.localScale;
            originalHeight = gate.bounds.size.y;
            closedBottom = gate.bounds.min.y + 5f;
        }

        void FixedUpdate()
        {
            if (drain.Phase != 3) return;

            // The gate continues to seal the sea up to its waterline.
            // Lower its top only after drainage has completed.
            float bottom = closedBottom;
            float height = returnTop - bottom;
            var scale = originalScale;
            scale.y *= height / originalHeight;
            gate.transform.localScale = scale;
            var position = gate.transform.position;
            position.y = bottom + height * .5f;
            gate.transform.position = position;
        }

        void OnDisable()
        {
            if (gate) gate.transform.localScale = originalScale;
        }
    }
}
