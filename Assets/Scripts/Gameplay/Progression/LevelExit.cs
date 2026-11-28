using UnityEngine;
namespace Tideshift.Gameplay {public sealed class LevelExit:MonoBehaviour {
 public bool Reached {get;private set;}
 void OnTriggerStay2D(Collider2D c){var p=c.GetComponentInParent<TalaGameplayAdapter>();if(p && !p.IsMermaid && p.Player.Grounded)Reached=true;}
 void OnEnable(){var p=FindAnyObjectByType<TalaPlayer>();if(p)p.Respawned+=Clear;}
 void OnDisable(){var p=FindAnyObjectByType<TalaPlayer>();if(p)p.Respawned-=Clear;}
 void Clear(){Reached=false;}
 void OnDrawGizmos(){Gizmos.color=Color.green;Gizmos.DrawWireCube(transform.position,new Vector3(1.5f,3,.1f));}
}}
