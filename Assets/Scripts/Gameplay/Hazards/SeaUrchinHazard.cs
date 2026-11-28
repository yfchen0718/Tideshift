using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(CircleCollider2D))] public sealed class SeaUrchinHazard:MonoBehaviour {
 [SerializeField,Min(1)] int damage=1;[SerializeField,Min(0)] float knockbackSpeed=3;
 void OnTriggerEnter2D(Collider2D c)=>Hit(c);
 void Hit(Collider2D c){var hp=c.GetComponentInParent<PlayerVitality>();if(hp)hp.Damage(damage,transform.position,knockbackSpeed);}
 void OnDrawGizmos(){Gizmos.color=Color.red;var c=GetComponent<CircleCollider2D>();Gizmos.DrawWireSphere(transform.position,c.radius*transform.lossyScale.x);}
}
}
