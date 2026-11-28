using UnityEngine;
namespace Tideshift.Gameplay {
// Opt-in scene adapter: subscribes to the existing player's dash input, never replaces its controller.
[DefaultExecutionOrder(150),RequireComponent(typeof(TalaPlayer))]
public sealed class TideDashAbility:MonoBehaviour {
 public string unlockID="tide-dash-unlocked";
 [Min(1)]public float speed=14;
 [Min(.05f)]public float duration=.55f;
 [Min(.1f)]public float cooldown=.8f;
 public float wallSkin=.04f;
 public bool Unlocked=>GameplayProgress.Instance&&GameplayProgress.Instance.IsGateOpen(unlockID);
 public bool Dashing=>remaining>0;
 public int DashCount{get;private set;}
 public int WallStops{get;private set;}
 TalaPlayer player;float remaining,readyAt;Vector2 direction;
 readonly RaycastHit2D[] hits=new RaycastHit2D[16];
 void Awake(){player=GetComponent<TalaPlayer>();}
 void OnEnable(){player.UnderwaterDashRequested+=RequestFromInput;player.Respawned+=Cancel;}
 void OnDisable(){player.UnderwaterDashRequested-=RequestFromInput;player.Respawned-=Cancel;Cancel();}
 void RequestFromInput(){RequestDash();}
 public bool RequestDash(){if(!Unlocked||!player.InWater||Dashing||Time.time<readyAt)return false;direction=player.MoveInput.sqrMagnitude>.01f?player.MoveInput.normalized:(player.FacingRight?Vector2.right:Vector2.left);remaining=duration;readyAt=Time.time+duration+cooldown;DashCount++;return true;}
 void Cancel(){if(Dashing&&player.Body)player.Body.linearVelocity=Vector2.ClampMagnitude(player.Body.linearVelocity,player.swimSpeed);remaining=0;}
 void FixedUpdate(){if(!Dashing)return;if(!player.InWater){Cancel();return;}
  var filter=new ContactFilter2D();filter.SetLayerMask(player.groundMask);filter.useTriggers=false;
  float permitted=speed;int count=player.Body.Cast(direction,filter,hits,speed*Time.fixedDeltaTime+wallSkin);
  for(int i=0;i<count;i++)if(Vector2.Dot(hits[i].normal,direction)<-.1f)permitted=Mathf.Min(permitted,Mathf.Max(0,hits[i].distance-wallSkin)/Time.fixedDeltaTime);
  player.Body.linearVelocity=direction*permitted;
  remaining-=Time.fixedDeltaTime;
  if(permitted<speed){remaining=0;WallStops++;}
  if(remaining<=0)player.Body.linearVelocity=Vector2.ClampMagnitude(player.Body.linearVelocity,player.swimSpeed);
 }
}
}
