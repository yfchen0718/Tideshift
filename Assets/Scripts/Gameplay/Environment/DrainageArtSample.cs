using UnityEngine;

namespace Tideshift.Gameplay
{
    // The sample reads the reservoir's state. Its children have no colliders.
    [DefaultExecutionOrder(1120)]
    public sealed class DrainageArtSample : MonoBehaviour
    {
        public ReservoirRoom reservoir;
        public Transform[] bridgeSections;
        public Vector2 hinge = new Vector2(80, 5.75f);
        public float deckLength = 14;
        public SpriteRenderer gatePlate, gateCrown, outletGlow, leverGlow;
        public Transform shaftLighting;
        public SpriteRenderer[] circuitStuds;
        public float Deployment { get; private set; }
        public bool DeckLevel => Deployment >= 1 &&
            bridgeSections[0].up.y > .9999f && bridgeSections[1].up.y > .9999f && bridgeSections[2].up.y > .9999f;

        void LateUpdate()
        {
            if (!reservoir) return;
            UpdateBridge();
            UpdateGate();

            bool ready = reservoir.CanUseBridge;
            bool running = reservoir.Phase == ReservoirRoom.Stage.Isolating || reservoir.Phase == ReservoirRoom.Stage.Draining;
            bool flowing = reservoir.Phase == ReservoirRoom.Stage.Draining;
            shaftLighting.gameObject.SetActive(reservoir.originalDrain.Phase == 3);
            leverGlow.color = new Color(1f, .88f, .65f, ready ? .90f : .32f);
            outletGlow.color = new Color(.65f, 1f, .9f, flowing ? .83f : .32f);
            for (int i = 0; i < circuitStuds.Length; i++)
            {
                var stud = circuitStuds[i];
                float wave = Mathf.Cos((Time.time * 2.2f - i * .14f) * Mathf.PI * 2);
                float strength = running ? .65f + .35f * wave : ready ? .86f : .48f;
                stud.color = Color.Lerp(new Color(.27f, .46f, .40f), new Color(.96f, .75f, .39f), strength);
            }
        }

        void UpdateBridge()
        {
            bool solid = reservoir.returnBridge.activeInHierarchy;
            // Start moving near the tail of the existing drain; the final level pose
            // is reached on the same update that exposes the existing one-way deck.
            Deployment = solid ? 1f : reservoir.Phase == ReservoirRoom.Stage.Draining
                ? Mathf.SmoothStep(0, .96f, Mathf.InverseLerp(reservoir.emptyTop + 1.48f, reservoir.emptyTop, reservoir.Top))
                : 0f;
            var pivot = hinge;
            float length = deckLength / bridgeSections.Length;
            for (int i = 0; i < bridgeSections.Length; i++)
            {
                float angle = (i % 2 == 0 ? 83f : -83f) * (1 - Deployment);
                float rad = angle * Mathf.Deg2Rad;
                Vector2 delta = new Vector2(-Mathf.Cos(rad), Mathf.Sin(rad)) * length;
                var leaf = bridgeSections[i];
                leaf.position = pivot + delta * .5f;
                leaf.rotation = Quaternion.Euler(0, 0, -angle);
                pivot += delta;
            }
        }

        void UpdateGate()
        {
            const float slot = -4f;
            float top = Mathf.Max(slot + .2f, reservoir.seaWall.position.y + 5.5f);
            float height = top - slot;
            gatePlate.transform.position = new Vector3(81.5f, slot + height * .5f, 0);
            gatePlate.size = new Vector2(.48f, height);
            gateCrown.transform.position = new Vector3(81.5f, top - .12f, 0);
        }
    }
}
