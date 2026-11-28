using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(BoxCollider2D))] public sealed class WaterCurrent:MonoBehaviour {
 [SerializeField] Vector2 flow=new Vector2(0,-5.3f);public Vector2 Flow=>flow;
 public bool Contains(Vector2 p)=>GetComponent<BoxCollider2D>().OverlapPoint(p);
 void OnTriggerStay2D(Collider2D c){var p=c.GetComponentInParent<TalaGameplayAdapter>();if(p)p.Register(this);}
 void OnTriggerExit2D(Collider2D c){var p=c.GetComponentInParent<TalaGameplayAdapter>();if(p)p.Unregister(this);}
 void OnDrawGizmos(){Gizmos.color=new Color(.4f,.5f,1);var b=GetComponent<BoxCollider2D>();Gizmos.DrawWireCube(b.bounds.center,b.bounds.size);Gizmos.DrawRay(transform.position,Vector3.down);}
}
}
