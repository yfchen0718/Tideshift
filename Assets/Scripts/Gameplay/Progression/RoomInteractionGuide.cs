using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tideshift.Gameplay
{
    public sealed class RoomInteractionGuide : MonoBehaviour
    {
        public RestoredMazeFlow flow;
        public ReservoirRoom room;
        public DirectionalWind wind;
        public Transform drainMarker;

        static RoomInteractionGuide active;
        TalaPlayer player;
        TideDashAbility dash;
        Camera viewCamera;
        MemoryShell[] shells;
        GUIStyle markerStyle;
        Transform target;
        string actionText;
        Func<bool> action;
        float nearest;
        float bufferedUntil = -1;

        public static bool Handles(Component component) =>
            active && component.gameObject.scene == active.gameObject.scene;

        void OnEnable() => active = this;

        void OnDisable()
        {
            if (active == this) active = null;
        }

        void Start()
        {
            player = FindAnyObjectByType<TalaPlayer>();
            dash = player.GetComponent<TideDashAbility>();
            viewCamera = Camera.main;
            shells = FindObjectsByType<MemoryShell>(FindObjectsInactive.Include);
        }

        void Update()
        {
            if (!player || !GameplayProgress.Instance) return;
            target = null;
            nearest = float.PositiveInfinity;
            if (wind.CanReverse)
                Offer(wind.lever, wind.Forward ? "Reverse wind west" : "Turn wind east", wind.TryReverse);

            if (flow.NearEcho && !dash.Unlocked && flow.Memories == flow.shellIDs.Length)
                Offer(flow.echoTablet, "Awaken Tide Dash", flow.TryAwaken);

            if (room.CanUsePump)
                Offer(room.pump, room.Phase == ReservoirRoom.Stage.Low ? "Fill reservoir" : "Isolate and drain", room.UsePump);
            if (room.CanUseBridge)
                Offer(room.bridgeSwitch, room.drainFromHighBank ? "Close sea gate and drain" : "Lower return bridge", room.UseBridge);
            if (room.originalDrain.CanUse)
                Offer(drainMarker, "Drain original chamber", room.originalDrain.Activate);

            if (Keyboard.current?.eKey.wasPressedThisFrame == true)
                bufferedUntil = Time.unscaledTime + .18f;
            if (target && Time.unscaledTime <= bufferedUntil)
            {
                bufferedUntil = -1;
                if (action()) target = null;
            }
        }

        void Offer(Transform marker, string label, Func<bool> use)
        {
            float distance = ((Vector2)marker.position - player.Body.position).sqrMagnitude;
            if (distance >= nearest) return;
            nearest = distance;
            target = marker;
            actionText = label;
            action = use;
        }

        void OnGUI()
        {
            if (!player || !viewCamera || !GameplayProgress.Instance || !dash) return;
            markerStyle ??= new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter, fontSize = 16, fontStyle = FontStyle.Bold
            };
            var oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));

            if (CompetitionPresentation.DebugLabels)
            {
            string progress = dash.Unlocked
                ? "TIDE DASH UNLOCKED   /   SHIFT to dash underwater"
                : $"MEMORIES {flow.Memories} / {flow.shellIDs.Length}";
            if (!dash.Unlocked)
            {
                if (flow.Memories == flow.shellIDs.Length) progress += "   /   Go to the violet shrine in the upper water room";
                else
                    for (int i = 0; i < flow.shellIDs.Length; i++)
                        if (!GameplayProgress.Instance.Has(flow.shellIDs[i], true))
                            progress += "   /   " + flow.shellRegions[i];
            }
            if (!dash.Unlocked) Badge(new Rect(20, 93, 780, 28), progress, new Color(.88f, .91f, 1));

            if (!dash.Unlocked)
            {
                foreach (var shell in shells)
                {
                    if (!shell.isActiveAndEnabled || shell.Collected) continue;
                    int i = Array.IndexOf(flow.shellIDs, shell.ID);
                    if (i >= 0) Mark(shell.transform.position, $"MEMORY {i + 1}", false);
                }
                if (target != flow.echoTablet)
                {
                    string shrine = $"TIDE DASH SHRINE  {flow.Memories}/{flow.shellIDs.Length}";
                    Mark(flow.echoTablet.position, shrine, false, flow.Memories == flow.shellIDs.Length);
                }
            }
            }
            if (flow.NearEcho && target != flow.echoTablet)
            {
                string hint = dash.Unlocked ? "TIDE DASH READY / SHIFT underwater" : $"TIDE DASH / Find 3 memory shells ({flow.Memories}/3)";
                Mark(flow.echoTablet.position, hint, true);
            }
            if (target)
            {
                Mark(target.position, "E    " + actionText + (target == flow.echoTablet ? " / SHIFT underwater" : ""), true);
            }
            GUI.matrix = oldMatrix;
        }

        void Mark(Vector3 position, string label, bool ready, bool pointToShrine = false)
        {
            var viewport = viewCamera.WorldToViewportPoint(position + Vector3.up * .85f);
            if (viewport.z <= 0) return;
            if (!ready && !pointToShrine && (viewport.x < .02f || viewport.x > .98f || viewport.y < .1f || viewport.y > .78f)) return;
            if (pointToShrine && viewport.x > .9f) label += "  >";
            if (pointToShrine && viewport.x < .1f) label = "<  " + label;
            float width = Mathf.Max(112, label.Length * 9 + 24);
            float x = Mathf.Clamp(viewport.x * 1280 - width / 2, 10, 1270 - width);
            float y = Mathf.Clamp((1 - viewport.y) * 720 - 30, 128, 628);
            Color color = ready ? new Color(1, .86f, .49f) : new Color(.92f, .74f, 1);
            var badge = new Rect(x, y, width, 28);
            if (ready && player.sprite)
            {
                Bounds actor = player.sprite.bounds;
                Vector3 bottomLeft = viewCamera.WorldToViewportPoint(actor.min);
                Vector3 topRight = viewCamera.WorldToViewportPoint(actor.max);
                var actorRect = Rect.MinMaxRect(bottomLeft.x * 1280 - 8, (1 - topRight.y) * 720 - 8,
                    topRight.x * 1280 + 8, (1 - bottomLeft.y) * 720 + 8);
                if (badge.Overlaps(actorRect))
                {
                    float left = actorRect.xMin - width;
                    float right = actorRect.xMax;
                    bool preferRight = viewport.x * 1280 >= actorRect.center.x;
                    badge.x = right <= 1270 - width && (preferRight || left < 10) ? right : left;
                }
            }
            Badge(badge, label, color);
        }

        void Badge(Rect rect, string label, Color color)
        {
            var previous = GUI.color;
            GUI.color = new Color(.045f, .09f, .135f, .96f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            markerStyle.normal.textColor = color;
            GUI.Label(rect, label, markerStyle);
            GUI.color = previous;
        }
    }
}
