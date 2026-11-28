using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(BoxCollider2D))] public sealed class GameplayCheckpoint:MonoBehaviour {
 [SerializeField] string uniqueId="coast";[SerializeField] Vector2 spawnOffset;
 public string ID=>uniqueId;public Vector2 Spawn=>(Vector2)transform.position+spawnOffset;
 public void Configure(string id,Vector2 offset){uniqueId=id;spawnOffset=offset;}
 void OnTriggerEnter2D(Collider2D c){var p=c.GetComponentInParent<TalaGameplayAdapter>();if(p)p.SetCheckpoint(this);}
 void OnDrawGizmos(){Gizmos.color=Color.green;Gizmos.DrawWireSphere(Spawn,.4f);var b=GetComponent<BoxCollider2D>();Gizmos.DrawWireCube(b.bounds.center,b.bounds.size);}
}
}
