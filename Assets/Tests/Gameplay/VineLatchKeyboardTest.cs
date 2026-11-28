#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace Tideshift.Gameplay {
// Reproduces the observed lower checkpoint with drainage unfinished, using Input System keyboard events.
public sealed class VineLatchKeyboardTest:MonoBehaviour {
 [System.Serializable] public class Report {public string status="running";public bool usedTeleport=false;public string fixture="main-return checkpoint, drainage unfinished";public bool usedTestInput=false;public List<string> passed=new List<string>(),failed=new List<string>();}
 public string outputPath;public Report report=new Report();TalaPlayer p;VineClimber vine;FirstMazeRoute route;
 void Check(string name,bool ok){(ok?report.passed:report.failed).Add(name);Save();}
 void Save(){File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));}
 Keyboard simulatedKeyboard, originalKeyboard; Key[] heldKeys=new Key[0];
 void PumpKeyboard(){if(simulatedKeyboard==null)return;simulatedKeyboard.MakeCurrent();InputSystem.QueueStateEvent(simulatedKeyboard,new KeyboardState(heldKeys));}
 void Keys(params Key[] keys){heldKeys=keys;PumpKeyboard();}
 void OnDestroy(){InputSystem.onBeforeUpdate-=PumpKeyboard;if(simulatedKeyboard!=null){InputSystem.RemoveDevice(simulatedKeyboard);simulatedKeyboard=null;}if(originalKeyboard!=null&&originalKeyboard.added)originalKeyboard.MakeCurrent();}
 IEnumerator Tap(Key key){Keys(key);yield return null;yield return null;Keys();yield return null;}
 IEnumerator Start(){
  originalKeyboard=Keyboard.current;simulatedKeyboard=InputSystem.AddDevice<Keyboard>();InputSystem.onBeforeUpdate+=PumpKeyboard;p=FindAnyObjectByType<TalaPlayer>();p.ClearTestInput();vine=p.GetComponent<VineClimber>();route=FindAnyObjectByType<FirstMazeRoute>();yield return new WaitForSeconds(.6f);
  Check("checkpoint_before_drain",route.drain.Phase==0&&!route.HasSeal&&p.Body.position.y< -16);
  float end;
  Check("return_vine_available_before_drain",route.returnVine.enabled&&vine.CanGrab);
  yield return Tap(Key.E);yield return new WaitForSeconds(.2f);Check("E_enters_holding_state",vine.State==VineClimber.GripState.Holding);
  if(!vine.Climbing){Finish();yield break;}
  float x=p.Body.position.x,y=p.Body.position.y;yield return new WaitForSeconds(.8f);Check("no_input_holds_position",vine.Climbing&&Vector2.Distance(p.Body.position,new Vector2(x,y))<.04f);
  Keys(Key.D);yield return new WaitForSeconds(.4f);Keys();yield return new WaitForSeconds(.1f);Check("horizontal_input_does_not_detach",vine.Climbing&&Mathf.Abs(p.Body.position.x-x)<.04f);
  Keys(Key.W);yield return new WaitForSeconds(1.2f);Check("real_W_climbs_up",p.Body.position.y>y+3&&vine.State==VineClimber.GripState.ClimbingUp);Keys();yield return new WaitForSeconds(.1f);y=p.Body.position.y;
  yield return new WaitForSeconds(.8f);Check("release_W_holds_in_air",vine.State==VineClimber.GripState.Holding&&Mathf.Abs(p.Body.position.y-y)<.04f);
  Keys(Key.S);yield return new WaitForSeconds(.6f);Check("real_S_climbs_down",p.Body.position.y<y-1.4f&&vine.State==VineClimber.GripState.ClimbingDown);Keys();yield return new WaitForSeconds(.1f);
  Keys(Key.W);end=Time.time+12;while(p.Body.position.y<7.8f&&Time.time<end)yield return new WaitForFixedUpdate();Keys();yield return new WaitForSeconds(.3f);Check("reaches_and_holds_top",vine.State==VineClimber.GripState.Holding&&p.Body.position.y>7.7f);
  Keys(Key.D,Key.Space);yield return new WaitForSeconds(.1f);Check("Space_releases_lock",!vine.Climbing&&(p.Body.constraints&RigidbodyConstraints2D.FreezePositionX)==0);
  Keys(Key.D);end=Time.time+3;while(p.Body.position.x<-.5f&&Time.time<end)yield return new WaitForFixedUpdate();Keys();yield return new WaitForSeconds(1);
  Check("land_on_high_platform",p.Grounded&&p.Body.position.y>6.9f);yield return Tap(Key.E);Check("exit_still_requires_seal",route.ExitDenied&&!route.Completed&&!route.HasSeal);Check("no_death",p.GetComponent<PlayerVitality>().Deaths==0);Finish();
 }
 void Finish(){Keys();report.status=report.failed.Count==0?"passed":"failed";Save();}
}
}
#endif
