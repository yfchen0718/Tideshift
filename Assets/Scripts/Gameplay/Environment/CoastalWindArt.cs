using UnityEngine;

namespace Tideshift.Gameplay
{
    [DefaultExecutionOrder(1130)]
    public sealed class CoastalWindArt : MonoBehaviour
    {
        [SerializeField] DirectionalWind wind;
        [SerializeField] SpriteRenderer vent;
        [SerializeField] Sprite moteSprite;
        [SerializeField] Material strokeMaterial;
        [SerializeField] Material moteMaterial;

        readonly LineRenderer[] streaks = new LineRenderer[9];
        readonly SpriteRenderer[] motes = new SpriteRenderer[7];
        LineRenderer vane, vaneHead;
        float drift;
        float flipFlash;
        int priorSwitchCount;
        public int VisibleDirection { get; private set; }

        void Start()
        {
            for (int i = 0; i < streaks.Length; i++) streaks[i] = Line("Gap gust",6,5);
            for (int i = 0; i < motes.Length; i++)
            {
                var piece = new GameObject("Windblown fleck");
                piece.transform.SetParent(transform,false);
                motes[i] = piece.AddComponent<SpriteRenderer>();
                motes[i].sprite = moteSprite;
                motes[i].sharedMaterial = moteMaterial;
                motes[i].sortingOrder = 6;
            }
            vane = Line("Wind vent direction shaft",2,7);
            vaneHead = Line("Wind vent direction head",3,7);
            priorSwitchCount = wind.SwitchCount;
            Apply();
        }

        void LateUpdate()
        {
            if (wind.SwitchCount != priorSwitchCount) flipFlash = 1;
            priorSwitchCount = wind.SwitchCount;
            flipFlash = Mathf.MoveTowards(flipFlash,0,Time.deltaTime*2.4f);
            Apply();
        }

        LineRenderer Line(string label, int points, int order)
        {
            var line = new GameObject(label).AddComponent<LineRenderer>();
            line.transform.SetParent(transform,false);
            line.positionCount = points;
            line.sortingOrder = order;
            line.sharedMaterial = strokeMaterial;
            line.numCapVertices = 2;
            return line;
        }

        void Apply()
        {
            VisibleDirection = wind.Forward ? 1 : -1;
            float speed = wind.Forward ? wind.forwardSpeed : wind.reverseSpeed;
            var area = wind.volume.bounds;
            drift = Mathf.Repeat(drift + VisibleDirection*speed*Time.deltaTime/area.size.x,1);
            Color air = wind.Forward ? new Color(.72f, .95f, .89f) : new Color(.98f, .82f, .57f);

            for (int i = 0; i < streaks.Length; i++)
            {
                var streak = streaks[i];
                float t = Mathf.Repeat(drift+i*.383f,1);
                float length = .5f + i%4*.23f;
                float x = Mathf.Lerp(area.min.x+length,area.max.x-length,t);
                float y = area.min.y + 1.05f + i*.50f + Mathf.Sin(t*6.28f+i)*.17f;
                for (int j = 0; j < streak.positionCount; j++)
                {
                    float along = j/(streak.positionCount-1f);
                    streak.SetPosition(j,new Vector3(x + VisibleDirection*(along-.5f)*length,
                        y + .088f*Mathf.Sin(along*Mathf.PI)));
                }
                streak.startWidth = .012f;
                streak.endWidth = .055f;
                air.a = 0;
                streak.startColor = air;
                air.a = Mathf.Sin(t*Mathf.PI)*(.56f+flipFlash*.29f);
                streak.endColor = air;
            }
            for (int i = 0; i < motes.Length; i++)
            {
                var mote = motes[i];
                float t = Mathf.Repeat(drift+i*.273f+.13f,1);
                float y = area.min.y+1.38f+(i%5)*.74f+.26f*Mathf.Sin(t*6.28f+i);
                mote.transform.position = new Vector3(Mathf.Lerp(area.min.x+.12f,area.max.x-.12f,t),y);
                mote.transform.rotation = Quaternion.Euler(0,0,i*49f+Time.time*49f*VisibleDirection);
                var size = mote.sprite.bounds.size;
                mote.transform.localScale = new Vector3(.106f/size.x,.048f/size.y,1);
                mote.color = new Color(.91f,.77f,.49f,Mathf.Sin(t*Mathf.PI)*.6f);
            }
            Vector2 hub = new Vector2(vent.bounds.center.x,vent.bounds.max.y+.22f);
            Vector2 tip = hub+Vector2.right*(.61f*VisibleDirection);
            vane.SetPosition(0,hub-Vector2.right*(.24f*VisibleDirection));
            vane.SetPosition(1,tip);
            vaneHead.SetPosition(0,tip+new Vector2(-.19f*VisibleDirection,.15f));
            vaneHead.SetPosition(1,tip);
            vaneHead.SetPosition(2,tip+new Vector2(-.19f*VisibleDirection,-.15f));
            air.a = .85f;
            vane.startColor = vane.endColor = vaneHead.startColor = vaneHead.endColor = air;
            vane.startWidth = vane.endWidth = vaneHead.startWidth = vaneHead.endWidth = .052f;
            vent.color = Color.Lerp(Color.white,wind.Forward?new Color(.73f,1,1):new Color(1,.88f,.63f), .25f+flipFlash*.62f);
        }
    }
}
