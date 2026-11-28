using UnityEngine;

namespace Tideshift.Gameplay
{
    [DefaultExecutionOrder(1105)]
    public sealed class MazeFlowFeedback : MonoBehaviour
    {
        public ReservoirRoom reservoir;
        public RainCrossing rain;
        [SerializeField] bool alignRainPaintToSwimBounds;
        public SpriteRenderer seam, shaftRim;
        public SpriteRenderer[] highGateCircuit;
        public SpriteRenderer[] canalRipples, eastRipples;
        public SpriteRenderer[] trail;
        public Sprite[] gripFrames;
        TalaPlayer player;
        VineClimber climber;
        bool joined, wet, nearCloud, grounded, posed;
        float flash, splashAge = 2, splashDirection;
        Vector2 splashPosition, takeoffPoint;
        Quaternion restRotation;
        bool restFlip;
        Vector3 restOffset;

        void Start()
        {
            player = FindAnyObjectByType<TalaPlayer>();
            climber = player.GetComponent<VineClimber>();
            climber.PushedOff += Push;
        }

        void OnDestroy()
        {
            if (climber) climber.PushedOff -= Push;
            if (posed && player) RestorePose();
        }

        void Push(BoxCollider2D vine, float direction)
        {
            Burst(player.Body.position - Vector2.up * .45f, direction);
        }

        void Burst(Vector2 pos, float direction)
        {
            splashAge = 0;
            splashPosition = pos;
            splashDirection = direction;
        }

        void LateUpdate()
        {
            if (!player) return;
            UpdateRain();
            UpdateVinePose();

            bool operating = reservoir.Phase == ReservoirRoom.Stage.Isolating || reservoir.Phase == ReservoirRoom.Stage.Draining;
            bool nearby = Vector2.Distance(player.Body.position, reservoir.bridgeSwitch.position) < 4;
            var lit = operating || nearby;
            foreach (var part in highGateCircuit)
                part.color = lit ? new Color(1f, .74f, .37f, .95f) : new Color(.52f, .40f, .22f, .72f);

            var drain = reservoir.originalDrain;
            shaftRim.enabled = drain.Phase == 3;
            shaftRim.color = new Color(.5f, 1, .86f, .55f + .24f * Mathf.Sin(Time.time * 4));
            Ripples(canalRipples, drain.lowerSurface, 72, drain.Phase == 2);
            Ripples(eastRipples, reservoir.receiverSurface, 96, reservoir.Phase == ReservoirRoom.Stage.Draining);

            splashAge += Time.deltaTime;
            for (int i = 0; i < trail.Length; i++)
            {
                var drop = trail[i];
                drop.enabled = splashAge < .48f;
                if (!drop.enabled) continue;
                float spread = (i - (trail.Length - 1) * .5f) * .45f;
                drop.transform.position = splashPosition + new Vector2((spread + splashDirection * .8f) * splashAge,
                    (.65f + i * .22f) * splashAge - 2.9f * splashAge * splashAge);
                drop.color = new Color(.74f, 1, .94f, 1 - splashAge / .48f);
            }
        }

        void UpdateRain()
        {
            if (rain.Connected && !joined) flash = .58f;
            flash = Mathf.Max(0, flash - Time.deltaTime);
            joined = rain.Connected;
            var left = rain.leftRain.bounds;
            var right = rain.rightRain.bounds;
            if (alignRainPaintToSwimBounds)
            {
                // The cloud bodies interpolate, while swimming uses the physics
                // boxes. Only align the separate painted children to those boxes.
                rain.leftWaterVisual.transform.position = left.center;
                rain.rightWaterVisual.transform.position = right.center;
            }
            seam.enabled = joined && flash > 0;
            if (seam.enabled)
            {
                float lo = Mathf.Max(left.min.y, right.min.y);
                float hi = Mathf.Min(left.max.y, right.max.y);
                seam.transform.position = new Vector3((left.max.x + right.min.x) * .5f, (lo+hi)*.5f);
                seam.transform.localScale = new Vector3(Mathf.Min(left.max.x - right.min.x, .085f + flash*.33f), hi-lo, 1);
                seam.color = new Color(.67f, 1f, .92f, flash*.88f);
            }

            var pos = player.Body.position;
            bool onCloudRoute = pos.x > 19 && pos.x < 44 && pos.y > 4.5f;
            if (nearCloud && wet && !player.InWater && onCloudRoute)
            {
                takeoffPoint = pos;
                Burst(pos - Vector2.up * .75f, player.FacingRight ? 1 : -1);
            }
            if (nearCloud && !grounded && player.Grounded && onCloudRoute && Vector2.Distance(takeoffPoint, pos) < 2f)
                Burst(pos - Vector2.up * 1.02f, 0);
            nearCloud = onCloudRoute;
            wet = player.InWater;
            grounded = player.Grounded;
        }

        void UpdateVinePose()
        {
            var visual = player.sprite.transform;
            if (!climber.Climbing)
            {
                if (posed) RestorePose();
                return;
            }
            if (!posed)
            {
                restOffset = visual.localPosition;
                restRotation = visual.localRotation;
                restFlip = player.sprite.flipX;
                posed = true;
            }
            bool holding = climber.State == VineClimber.GripState.Holding;
            float cadence = holding ? 0 : Mathf.Sin(Time.time * 21);
            if (gripFrames != null && gripFrames.Length > 0)
            {
                int frame = holding ? 0 : (int)(Time.time * 6) % gripFrames.Length;
                if (climber.State == VineClimber.GripState.ClimbingDown)
                    frame = gripFrames.Length - 1 - frame;
                if (gripFrames[frame]) player.sprite.sprite = gripFrames[frame];
            }
            float side = player.FacingRight ? 1 : -1;
            // The climb sheet faces right; mirror it so the reaching hand faces the vine.
            player.sprite.flipX = !player.FacingRight;
            visual.localPosition = new Vector3(-side * .55f, restOffset.y + cadence * .035f + .1f, restOffset.z);
            visual.localRotation = restRotation * Quaternion.Euler(0, 0, side * (4f + cadence * 2f));
        }

        void RestorePose()
        {
            player.sprite.transform.localPosition = restOffset;
            player.sprite.transform.localRotation = restRotation;
            player.sprite.flipX = restFlip;
            posed = false;
        }

        static void Ripples(SpriteRenderer[] ripples, Transform line, float x, bool flowing)
        {
            for (int i = 0; i < ripples.Length; i++)
            {
                var sprite = ripples[i];
                sprite.enabled = flowing;
                if (!flowing) continue;
                float phase = Mathf.Repeat(Time.time * 1.15f + i / (float)ripples.Length, 1);
                sprite.transform.position = new Vector3(x, line.position.y + .035f, 0);
                sprite.transform.localScale = new Vector3(.35f + 2.55f * phase, .055f, 1);
                sprite.color = new Color(.66f, 1, .92f, .68f * (1 - phase));
            }
        }
    }
}
