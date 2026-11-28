using System.Collections.Generic;
using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(TalaPlayer)),DefaultExecutionOrder(-200)]
public sealed class TalaGameplayAdapter:MonoBehaviour {
 public TalaPlayer Player {get;private set;} public Rigidbody2D Body=>Player.Body;
 public bool IsMermaid=>Player.InWater; public bool WindActive {get;private set;} public bool BubbleActive {get;private set;}
 public string CheckpointID {get;private set;}="coast";
 readonly HashSet<LiftVolume> lifts=new HashSet<LiftVolume>(); readonly HashSet<WaterCurrent> currents=new HashSet<WaterCurrent>();
 Vector2 appliedDrift; float liftVelocity; bool lastMermaid;
 readonly ContactPoint2D[] contacts=new ContactPoint2D[8];
 void Awake(){Player=GetComponent<TalaPlayer>();}
 void OnEnable(){Player.ControlVelocityFilter+=RemovePriorFlow;Player.AfterControlVelocity+=ApplyFlow;Player.Respawned+=ResetEnvironmentalMotion;}
 void OnDisable(){Player.ControlVelocityFilter-=RemovePriorFlow;Player.AfterControlVelocity-=ApplyFlow;Player.Respawned-=ResetEnvironmentalMotion;}
 void Start(){var progress=GameplayProgress.Instance;var points=FindObjectsByType<GameplayCheckpoint>(FindObjectsSortMode.None);foreach(var c in points)if(c.ID==progress.Data.checkpoint){CheckpointID=c.ID;Player.SetRespawnPosition(c.Spawn);Player.Respawn();break;}}
 public void Register(LiftVolume v)=>lifts.Add(v);public void Unregister(LiftVolume v)=>lifts.Remove(v);
 public void Register(WaterCurrent v)=>currents.Add(v);public void Unregister(WaterCurrent v)=>currents.Remove(v);
 public void SetCheckpoint(GameplayCheckpoint c){CheckpointID=c.ID;Player.SetRespawnPosition(c.Spawn);GameplayProgress.Instance.SetCheckpoint(c.ID);}
 Vector2 RemovePriorFlow(Vector2 velocity){
  // UpdateWater may replace velocity with a breach impulse before this callback.
  // That new impulse no longer contains the prior underwater lift contribution.
  if(lastMermaid!=IsMermaid){appliedDrift=Vector2.zero;liftVelocity=0;return velocity;}
  // Remove only the still-present environmental contribution, not a collision response.
  float y=appliedDrift.y;
  var filter=new ContactFilter2D();filter.SetLayerMask(Player.groundMask);filter.useTriggers=false;
  if(Body.GetContacts(filter,contacts)==0)velocity.y-=y;
  else if(Mathf.Sign(velocity.y)==Mathf.Sign(y))velocity.y-=Mathf.Sign(y)*Mathf.Min(Mathf.Abs(y),Mathf.Abs(velocity.y));
  appliedDrift=Vector2.zero;return velocity;
 }
 void ApplyFlow(){
  if(lastMermaid!=IsMermaid){liftVelocity=0;lastMermaid=IsMermaid;}
  float dt=Time.fixedDeltaTime,accel=0,cap=0;WindActive=BubbleActive=false;
  foreach(var v in lifts)if(v && v.isActiveAndEnabled && v.Contains(Body.position) && v.Supports(IsMermaid)){
   accel=Mathf.Max(accel,v.Acceleration);cap=Mathf.Max(cap,v.MaxRiseSpeed);if(v is WindLift)WindActive=true;else BubbleActive=true;
  }
  liftVelocity=Mathf.MoveTowards(liftVelocity,accel>0?cap:0,(accel>0?accel:20)*dt);
  Vector2 current=Vector2.zero;foreach(var v in currents)if(v && v.isActiveAndEnabled && IsMermaid && v.Contains(Body.position))current+=v.Flow;
  float lift=Mathf.Min(liftVelocity,Mathf.Max(0,cap-Body.linearVelocity.y-current.y));if(accel==0)lift=liftVelocity;
  Vector2 drift=current+Vector2.up*lift;
  // Add impulse after the original controller; no gravity setting is changed.
  Vector2 gravityComp=WindActive?-Physics2D.gravity*Body.gravityScale*dt:Vector2.zero;
  Body.AddForce((drift+gravityComp)*Body.mass,ForceMode2D.Impulse);
  appliedDrift=drift/(1+Body.linearDamping*dt);
 }
 public void Knockback(Vector2 direction,float speed){ResetEnvironmentalMotion();direction=direction.sqrMagnitude>.01f?direction.normalized:Vector2.up;Body.AddForce((direction*speed-Body.linearVelocity)*Body.mass,ForceMode2D.Impulse);}
 public void ResetEnvironmentalMotion(){lifts.Clear();currents.Clear();liftVelocity=0;appliedDrift=Vector2.zero;WindActive=BubbleActive=false;}
}
}
