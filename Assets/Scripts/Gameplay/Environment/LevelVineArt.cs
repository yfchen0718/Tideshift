using UnityEngine;

namespace Tideshift.Gameplay
{
    // The vine's trigger stays authoritative, including the Tide Seal extension.
    public sealed class LevelVineArt : MonoBehaviour
    {
        [SerializeField] BoxCollider2D source;
        [SerializeField] SpriteRenderer leaves;
        [SerializeField] SpriteRenderer bracket;
        VineClimber climber;
        float swing;
        bool wasHeld;

        public void Configure(BoxCollider2D vine, SpriteRenderer foliage, SpriteRenderer mount)
        {
            source = vine;
            leaves = foliage;
            bracket = mount;
        }

        void Start()
        {
            climber = FindAnyObjectByType<VineClimber>();
            if (climber) climber.PushedOff += Push;
        }

        void OnDestroy()
        {
            if (climber) climber.PushedOff -= Push;
        }

        void Push(BoxCollider2D vine, float direction)
        {
            if (source == vine) swing = direction * 2.4f;
        }

        void LateUpdate()
        {
            bool visible = source && source.enabled && source.gameObject.activeInHierarchy;
            leaves.enabled = visible;
            bracket.enabled = visible;
            if (!visible) return;

            var bounds = source.bounds;
            leaves.transform.position = bounds.center;
            leaves.size = new Vector2(leaves.sprite.bounds.size.x, bounds.size.y);
            bracket.transform.position = new Vector3(bounds.center.x, bounds.max.y - .06f, 0);
            bool held = climber && climber.CurrentVine == source;
            if (held && !wasHeld) swing = 1.45f;
            swing = Mathf.MoveTowards(swing, 0, Time.deltaTime * 3.8f);
            float angle = Mathf.Sin(Time.time * 25) * swing;
            leaves.transform.rotation = Quaternion.Euler(0, 0, angle);
            leaves.transform.position += Vector3.right * (bounds.size.y * .5f * Mathf.Sin(angle * Mathf.Deg2Rad));
            wasHeld = held;
            leaves.color = held
                ? new Color(.85f, 1f, .76f)
                : new Color(.82f, .91f, .81f);
        }
    }
}
