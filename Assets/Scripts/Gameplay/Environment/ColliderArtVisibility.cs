using UnityEngine;
namespace Tideshift.Gameplay {
public sealed class ColliderArtVisibility:MonoBehaviour {
 public Collider2D source;SpriteRenderer visual;
 void Awake(){visual=GetComponent<SpriteRenderer>();}
 void LateUpdate(){if(visual&&source)visual.enabled=source.enabled;}
}
}
