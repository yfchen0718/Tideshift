using UnityEngine;

namespace Tideshift.Gameplay
{
    // Existing flow scripts continue to move and toggle their own visual objects.
    [DefaultExecutionOrder(100)]
    public sealed class LevelWaterArt : MonoBehaviour
    {
        [SerializeField] DrainageSlice original;
        [SerializeField] ReservoirRoom reservoir;
        [SerializeField] Sprite bead;
        [SerializeField] Material beadMaterial;

        public void Configure(DrainageSlice first, ReservoirRoom second, Sprite sprite, Material material)
        {
            original = first;
            reservoir = second;
            bead = sprite;
            beadMaterial = material;
        }

        void Start()
        {
            ReplaceBeads(original.stream, "Drain flow bead");
            ReplaceBeads(reservoir.transform, "Reservoir flow particle");
        }

        void ReplaceBeads(Transform container, string objectName)
        {
            foreach (Transform child in container)
            {
                if (child.name != objectName || !child.TryGetComponent<SpriteRenderer>(out var renderer)) continue;
                var oldSize = renderer.sprite.bounds.size;
                var scale = child.localScale;
                renderer.sprite = bead;
                renderer.sharedMaterial = beadMaterial;
                var size = bead.bounds.size;
                child.localScale = new Vector3(scale.x * oldSize.x / size.x, scale.y * oldSize.y / size.y, scale.z);
            }
        }
    }
}
