using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(CircleCollider2D))] public sealed class WaterGateSwitch:MonoBehaviour,IPlayerInteractable {
 [SerializeField] WaterGate gate;[SerializeField,Min(.2f)] float interactionRadius=1.3f;
 public bool CanInteract=>gate && !gate.IsOpen && !gate.IsOpening;public string Prompt=>"E  OPEN WATER GATE";public Vector3 Position=>transform.position;
 public void SetGate(WaterGate target){gate=target;}public bool Interact()=>CanInteract && gate.Activate();
 void OnValidate(){var c=GetComponent<CircleCollider2D>();c.isTrigger=true;c.radius=interactionRadius;}
 void OnTriggerEnter2D(Collider2D c){var p=c.GetComponentInParent<PlayerInteraction>();if(p)p.Register(this);}
 void OnTriggerStay2D(Collider2D c){var p=c.GetComponentInParent<PlayerInteraction>();if(p)p.Register(this);}
 void OnTriggerExit2D(Collider2D c){var p=c.GetComponentInParent<PlayerInteraction>();if(p)p.Unregister(this);}
 void Update(){var sr=GetComponentInChildren<SpriteRenderer>();if(sr)sr.color=CanInteract?new Color(1,.75f,.2f):new Color(.3f,1,.55f);}
 void OnDrawGizmos(){Gizmos.color=Color.yellow;Gizmos.DrawWireSphere(transform.position,interactionRadius);if(gate)Gizmos.DrawLine(transform.position,gate.transform.position);}
}
}
