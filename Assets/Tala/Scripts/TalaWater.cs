using UnityEngine;
namespace Tideshift {
[RequireComponent(typeof(BoxCollider2D))]
public sealed class TalaWater:MonoBehaviour {
    public bool Contains(Vector2 p,float margin){var b=GetComponent<BoxCollider2D>().bounds;return p.x>b.min.x-margin && p.x<b.max.x+margin && p.y>b.min.y-margin && p.y<b.max.y+margin;}
    void OnDrawGizmos(){var c=GetComponent<BoxCollider2D>();Gizmos.color=Color.cyan;Gizmos.DrawWireCube(c.bounds.center,c.bounds.size);}
}
}
