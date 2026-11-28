using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift.Gameplay {
// Uses the controller's existing environmental hooks; never changes movement or gravity settings.
[DefaultExecutionOrder(-150)] public sealed class DirectionalWind:MonoBehaviour {
 public BoxCollider2D volume; public Transform lever; public TextMesh arrows;
 public float forwardSpeed=3.8f,reverseSpeed=4.5f,interactionRadius=1.7f;
 public string savedID="wind-east-v1"; public bool Forward {get;private set;} public bool Active {get;private set;}
 public int SafeRetries {get;private set;}
 public Vector2 recoveryX=new Vector2(12,20);public float recoveryY=0;
 TalaPlayer player; float prior; public int SwitchCount {get;private set;}
 void Start(){player=FindAnyObjectByType<TalaPlayer>();Forward=GameplayProgress.Instance.IsGateOpen(savedID);player.ControlVelocityFilter+=Remove;player.AfterControlVelocity+=Apply;player.Respawned+=ResetDrift;}
 void OnDestroy(){if(player){player.ControlVelocityFilter-=Remove;player.AfterControlVelocity-=Apply;player.Respawned-=ResetDrift;}}
 Vector2 Remove(Vector2 v){if(Mathf.Sign(v.x)==Mathf.Sign(prior))v.x-=Mathf.Sign(prior)*Mathf.Min(Mathf.Abs(prior),Mathf.Abs(v.x));prior=0;return v;}
 void Apply(){Active=player&&!player.InWater&&volume.OverlapPoint(player.Body.position);if(!Active)return;float drift=Forward?forwardSpeed:-reverseSpeed;player.Body.linearVelocity+=Vector2.right*drift;prior=drift/(1+player.Body.linearDamping*Time.fixedDeltaTime);}
 void ResetDrift(){prior=0;Active=false;}
 void FixedUpdate(){if(!player)return;var cp=player.GetComponent<TalaGameplayAdapter>().CheckpointID;if((cp=="coast"||cp=="wind-bank")&&player.Body.position.x>recoveryX.x&&player.Body.position.x<recoveryX.y&&player.Body.position.y<recoveryY){player.Respawn();SafeRetries++;}}
 void Update(){if(arrows){arrows.text=Forward?"> > >  WIND EAST": "< < <  HEADWIND";arrows.color=Forward?new Color(.65f,1,.8f):new Color(1,.7f,.4f);}if(!RoomInteractionGuide.Handles(this)&&Keyboard.current!=null&&Keyboard.current.eKey.wasPressedThisFrame)TryReverse();}
 public bool CanReverse => player && Vector2.Distance(player.Body.position, lever.position) <= interactionRadius;

 public bool TryReverse()
 {
     if (!CanReverse) return false;
     Forward = !Forward;
     SwitchCount++;
     GameplayProgress.Instance.SetGateState(savedID, Forward);
     return true;
 }
 void OnDrawGizmos(){if(volume){Gizmos.color=Color.yellow;Gizmos.DrawWireCube(volume.bounds.center,volume.bounds.size);}if(lever)Gizmos.DrawWireSphere(lever.position,interactionRadius);}
}
}
