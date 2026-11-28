using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(BoxCollider2D))] public abstract class LiftVolume:MonoBehaviour {
 [SerializeField,Min(.1f)] protected float width=2,height=5;
 [SerializeField,Min(0)] protected float upwardAcceleration=14,maxRiseSpeed=7;
 public float Acceleration=>upwardAcceleration;public float MaxRiseSpeed=>maxRiseSpeed;
 public abstract bool Supports(bool mermaid);
 public void Configure(float w,float h,float a,float max){width=w;height=h;upwardAcceleration=a;maxRiseSpeed=max;OnValidate();}
 protected virtual void OnValidate(){var box=GetComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(width,height);}
 public bool Contains(Vector2 p)=>GetComponent<BoxCollider2D>().OverlapPoint(p);
 void OnTriggerEnter2D(Collider2D c){var p=c.GetComponentInParent<TalaGameplayAdapter>();if(p)p.Register(this);}
 void OnTriggerStay2D(Collider2D c){var p=c.GetComponentInParent<TalaGameplayAdapter>();if(p)p.Register(this);}
 void OnTriggerExit2D(Collider2D c){var p=c.GetComponentInParent<TalaGameplayAdapter>();if(p)p.Unregister(this);}
 protected virtual void OnDrawGizmos(){Gizmos.color=Supports(true)?Color.cyan:Color.yellow;Gizmos.DrawWireCube(transform.position,new Vector3(width,height,.1f));Gizmos.DrawLine(transform.position-Vector3.up*height*.3f,transform.position+Vector3.up*height*.3f);Gizmos.DrawLine(transform.position+Vector3.up*height*.3f,transform.position+Vector3.up*(height*.3f-.4f)+Vector3.left*.3f);}
}
}
