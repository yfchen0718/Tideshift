using UnityEngine;

namespace Tideshift.Gameplay
{
    [DefaultExecutionOrder(1130)]
    public sealed class DrainageWaterFinish : MonoBehaviour
    {
        [SerializeField] ReservoirRoom reservoir;
        [SerializeField] ReceivingBasinArt shapedCanal;
        [SerializeField] Transform[] waterlines;
        [SerializeField] Sprite dropSprite, glintSprite;
        [SerializeField] Material dropMaterial, glintMaterial, strokeMaterial;
        [SerializeField] Vector2 westOutfall = new Vector2(72, -3.9f);
        [SerializeField] Vector2 eastOutfall = new Vector2(96, -4.7f);

        TalaPlayer player;
        Cascade west, east;
        SpriteRenderer[] glints, splash;
        Vector2 splashPoint;
        float splashAge = 1;
        float splashDirection;
        bool wasWet, canalSplash;
        LineRenderer canalEntryRipple;

        sealed class Cascade
        {
            public readonly LineRenderer[] ribbons = new LineRenderer[2];
            public readonly LineRenderer[] rings = new LineRenderer[3];
            public readonly SpriteRenderer[] drops = new SpriteRenderer[10];
            public float strength;
        }

        void Start()
        {
            player = FindAnyObjectByType<TalaPlayer>();
            wasWet = player && player.InWater;
            west = CreateCascade("Canal");
            east = CreateCascade("Cistern");
            if (shapedCanal) canalEntryRipple = Stroke("Canal near-shore ripple", 21, 6);
            glints = new SpriteRenderer[waterlines.Length * 2];
            for (int i = 0; i < glints.Length; i++)
                glints[i] = SpriteEffect("Surface glint", glintSprite, glintMaterial, 4);
            splash = new SpriteRenderer[9];
            for (int i = 0; i < splash.Length; i++)
                splash[i] = SpriteEffect("Water entry spray", dropSprite, dropMaterial, 9);
        }

        void LateUpdate()
        {
            var drain = reservoir.originalDrain;
            UpdateCascade(west, westOutfall, drain.lowerSurface.position.y, drain.Phase == 2);
            UpdateCascade(east, eastOutfall, reservoir.receiverSurface.position.y, reservoir.Phase == ReservoirRoom.Stage.Draining);
            UpdateSurface();
            UpdateSplash();
        }

        Cascade CreateCascade(string name)
        {
            var result = new Cascade();
            for (int i = 0; i < result.ribbons.Length; i++) result.ribbons[i] = Stroke(name + " water ribbon", 5, 5);
            for (int i = 0; i < result.rings.Length; i++) result.rings[i] = Stroke(name + " impact ripple", 20, 6);
            for (int i = 0; i < result.drops.Length; i++)
                result.drops[i] = SpriteEffect(name + " water beads", dropSprite, dropMaterial, 6);
            return result;
        }

        LineRenderer Stroke(string label, int points, int order)
        {
            var node = new GameObject(label);
            node.transform.SetParent(transform, false);
            var line = node.AddComponent<LineRenderer>();
            line.sharedMaterial = strokeMaterial;
            line.positionCount = points;
            line.sortingOrder = order;
            return line;
        }

        SpriteRenderer SpriteEffect(string label, Sprite sprite, Material material, int order)
        {
            var node = new GameObject(label);
            node.transform.SetParent(transform, false);
            var renderer = node.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.sortingOrder = order;
            return renderer;
        }

        void UpdateCascade(Cascade cascade, Vector2 source, float surface, bool flowing)
        {
            cascade.strength = Mathf.MoveTowards(cascade.strength, flowing ? 1 : 0, Time.deltaTime * 6);
            float strength = cascade.strength;
            bool visible = strength > 0;
            float depth = source.y - surface;
            for (int i = 0; i < cascade.ribbons.Length; i++)
            {
                var ribbon = cascade.ribbons[i];
                ribbon.enabled = visible;
                if (!visible) continue;
                for (int j = 0; j < ribbon.positionCount; j++)
                {
                    float along = j / (ribbon.positionCount - 1f);
                    float bend = Mathf.Sin(j * 1.4f + Time.time * 2.7f + i) * .06f * along;
                    ribbon.SetPosition(j, new Vector3(source.x + bend + i * .06f, source.y - depth * along));
                }
                ribbon.startWidth = i == 0 ? .30f : .085f;
                ribbon.endWidth = i == 0 ? .50f : .14f;
                ribbon.startColor = new Color(.48f, .82f, .82f, strength * (i == 0 ? .34f : .60f));
                ribbon.endColor = new Color(.68f, .93f, .91f, strength * (i == 0 ? .34f : .20f));
            }
            for (int i = 0; i < cascade.drops.Length; i++)
            {
                var drop = cascade.drops[i];
                drop.enabled = visible;
                if (!visible) continue;
                float t = Mathf.Repeat(Time.time * 1.3f + i * .137f, 1);
                float drift = Mathf.Sin(3.2f * i) * (.05f + t * .22f);
                Size(drop, new Vector2(source.x + drift, source.y - depth * t * t), .075f, .23f);
                drop.color = new Color(.77f, 1, .95f, strength * Mathf.Sin(t * Mathf.PI) * .70f);
            }
            for (int i = 0; i < cascade.rings.Length; i++)
            {
                var ring = cascade.rings[i];
                ring.enabled = visible;
                if (!visible) continue;
                float t = Mathf.Repeat(Time.time * 1.6f + i / 3f, 1);
                ring.startWidth = ring.endWidth = .038f;
                ring.startColor = ring.endColor = new Color(.68f, .98f, .92f, strength * (1-t) * .68f);
                for (int j = 0; j < ring.positionCount; j++)
                {
                    float angle = j * (2 * Mathf.PI) / (ring.positionCount-1);
                    ring.SetPosition(j, new Vector3(source.x + Mathf.Cos(angle)*(.22f + t*1.45f),
                        surface + .015f + Mathf.Sin(angle)*(.04f + t*.09f)));
                }
            }
        }

        void UpdateSurface()
        {
            for (int i = 0; i < waterlines.Length; i++)
            {
                var line = waterlines[i];
                var art = line.GetComponent<SpriteRenderer>();
                Bounds bounds = art.bounds;
                for (int j = 0; j < 2; j++)
                {
                    var gleam = glints[i*2+j];
                    gleam.enabled = art.isVisible && art.enabled;
                    float phase = Mathf.Repeat(Time.time * (i % 2 == 0 ? .10f : -.08f) + j*.47f+i*.31f,1);
                    float x = Mathf.Lerp(bounds.min.x+.6f, bounds.max.x-.6f,phase);
                    Size(gleam,new Vector2(x,bounds.center.y),.85f,.045f);
                    gleam.color = new Color(.75f,.99f,.96f,.48f*Mathf.Sin(phase*Mathf.PI));
                }
            }
        }

        void UpdateSplash()
        {
            if (player && player.InWater != wasWet)
            {
                wasWet = player.InWater;
                Vector2 feet = player.Body.position;
                foreach (var surface in waterlines)
                {
                    var bounds = surface.GetComponent<SpriteRenderer>().bounds;
                    bool canal = shapedCanal && surface == reservoir.originalDrain.lowerSurface;
                    float extra = canal ? .5f : 0;
                    if (feet.x < bounds.min.x-extra || feet.x > bounds.max.x+extra) continue;
                    float x = Mathf.Clamp(feet.x,bounds.min.x,bounds.max.x);
                    float y = canal ? shapedCanal.SurfaceAt(x) : bounds.center.y;
                    if (Mathf.Abs(feet.y-y) > 1.4f) continue;
                    canalSplash = canal;
                    splashPoint = new Vector2(x,y);
                    splashDirection = Mathf.Clamp(player.Body.linearVelocity.x,-5,5);
                    splashAge = 0;
                    break;
                }
            }

            splashAge += Time.deltaTime;
            UpdateCanalEntryRipple();
            for (int i = 0; i < splash.Length; i++)
            {
                var drop = splash[i];
                drop.enabled = splashAge < .42f;
                if (!drop.enabled) continue;
                float outward = i - (splash.Length - 1) * .5f;
                float lift = (1.4f + .22f*(i%4))*splashAge - 4.4f*splashAge*splashAge;
                Vector2 at = splashPoint + new Vector2((.65f*outward + .30f*splashDirection)*splashAge,lift);
                Size(drop,at,.085f,.16f);
                drop.color = new Color(.77f,1,.96f,1-splashAge/.42f);
            }
        }

        void UpdateCanalEntryRipple()
        {
            if (!canalEntryRipple) return;
            canalEntryRipple.enabled = canalSplash && splashAge < .52f;
            if (!canalEntryRipple.enabled) return;
            float t = splashAge/.52f;
            var bounds = reservoir.originalDrain.lowerSurface.GetComponent<SpriteRenderer>().bounds;
            canalEntryRipple.startWidth = canalEntryRipple.endWidth = .027f;
            canalEntryRipple.startColor = canalEntryRipple.endColor = new Color(.68f,.95f,.86f,.55f*(1-t));
            for (int i = 0; i < canalEntryRipple.positionCount; i++)
            {
                float phase = i * (2*Mathf.PI) / (canalEntryRipple.positionCount-1);
                float x = Mathf.Clamp(splashPoint.x + Mathf.Cos(phase)*(.12f+t*.88f),bounds.min.x,bounds.max.x);
                float y = shapedCanal.SurfaceAt(x) + Mathf.Sin(phase)*(.027f+t*.06f);
                canalEntryRipple.SetPosition(i,new Vector3(x,y));
            }
        }

        static void Size(SpriteRenderer art, Vector2 position, float width, float height)
        {
            art.transform.position = position;
            var original = art.sprite.bounds.size;
            art.transform.localScale = new Vector3(width/original.x,height/original.y,1);
        }
    }
}
