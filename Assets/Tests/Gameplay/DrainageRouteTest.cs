#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace Tideshift.Gameplay {
// Full route uses only movement intent, jump intent and the same interaction action as E.
// No teleport, velocity assignment, direct collection, gate activation or respawn.
public sealed class DrainageRouteTest:MonoBehaviour {
 [Serializable] public class Check {public string name,detail;public bool passed;public float seconds;}
 [Serializable] public class Report {public string status="running";public bool usedTeleport=false;public int shards,shells;public List<Check> checks=new List<Check>();}
 public string outputPath;public Report report=new Report();TalaPlayer p;TalaGameplayAdapter motor;bool ok,finished;float began;
 void Record(string name,bool pass){report.checks.Add(new Check{name=name,passed=pass,detail=$"p={p.Body.position:F2} v={p.Body.linearVelocity:F2} water={p.InWater} hp={p.GetComponent<PlayerVitality>().HP}",seconds=Time.time-began});Save();}
 void Save(){report.shards=GameplayProgress.Instance.Data.shards.Count;report.shells=GameplayProgress.Instance.Data.shells.Count;if(!string.IsNullOrEmpty(outputPath))File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));}
 bool Has(int n)=>GameplayProgress.Instance.Has($"level01-shard-{n:00}",false);
 bool Shell(int n)=>GameplayProgress.Instance.Has($"level01-shell-{n:00}",true);
 Vector2 Aim(float x,float y)=>Vector2.ClampMagnitude(new Vector2((x-p.Body.position.x)*.85f,(y-p.Body.position.y)*.85f),1);
 Vector2 LandAim(float x)=>new Vector2(Mathf.Clamp((x-p.Body.position.x)*.8f,-1,1),0);
 IEnumerator Travel(string n,Func<bool> done,Func<Vector2> input,float timeout=10){float end=Time.time+timeout*3;while(!done() && Time.time<end){p.SetTestInput(input());yield return new WaitForFixedUpdate();}ok=done();Record(n,ok);}
 IEnumerator Swim(string n,float x,float y,float timeout=10){yield return Travel(n,()=>Vector2.Distance(p.Body.position,new Vector2(x,y))<.4f,()=>Aim(x,y),timeout);}
 IEnumerator Jump(float x,float top){p.SetTestInput(LandAim(x),true);yield return new WaitForSeconds(.08f);yield return Travel("land_jump_"+x,()=>p.Grounded && Mathf.Abs(p.Body.position.x-x)<.5f && p.Body.position.y>top+.9f,()=>LandAim(x),6);}
 IEnumerator Start(){p=FindAnyObjectByType<TalaPlayer>();motor=p.GetComponent<TalaGameplayAdapter>();began=Time.time;p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.5f);Record("start_coast",p.Grounded && !p.InWater && p.Body.position.x<1);if(!report.checks.Last().passed){Finish();yield break;}
  yield return Jump(-2,1.75f);if(!ok){Finish();yield break;}yield return Travel("coast_hidden_shell_and_shard",()=>Shell(1)&&Has(1),()=>LandAim(-2),2);if(!ok){Finish();yield break;}
  yield return Travel("coast_shards",()=>Has(2)&&Has(3)&&p.Body.position.x>3.7f,()=>Vector2.right,5);if(!ok){Finish();yield break;}
  yield return Jump(7.9f,1.4f);if(!ok){Finish();yield break;}
  yield return Travel("jump_shard_5",()=>Has(5),()=>LandAim(8),3);if(!ok){Finish();yield break;}
  yield return Travel("jump_wind_shard_4",()=>Has(4),()=>LandAim(6.4f),5);if(!ok){Finish();yield break;}
  yield return Travel("return_platform_1",()=>p.Grounded&&p.Body.position.x>7.5f,()=>LandAim(7.9f),6);if(!ok){Finish();yield break;}
  yield return Jump(10.8f,2.7f);if(!ok){Finish();yield break;}
  yield return Travel("jump_shards_6_7",()=>Has(6)&&Has(7),()=>LandAim(11.8f),4);if(!ok){Finish();yield break;}
  p.SetTestInput(Vector2.right,true);yield return new WaitForSeconds(.08f);yield return Travel("dive_transforms",()=>p.InWater,()=>LandAim(18),5);if(!ok){Finish();yield break;}
  yield return Swim("dive_shards",18,-6.8f,8);if(!ok){Finish();yield break;}Record("three_dive_shards",Has(8)&&Has(9)&&Has(10));
  yield return Swim("passage_entry",23,-7);if(!ok){Finish();yield break;}
  yield return Swim("shell_nook_entry",28.1f,-7);if(!ok){Finish();yield break;}
  yield return Swim("descend_outside_bubble",28.1f,-10.6f,10);if(!ok){Finish();yield break;}yield return Swim("optional_hidden_waterway",27,-10.6f,10);if(!ok){Finish();yield break;}Record("hidden_water_shell",Shell(2));
  yield return Swim("align_nook_exit",28.1f,-10.6f);if(!ok){Finish();yield break;}yield return Swim("return_from_hidden_waterway",28.1f,-7);if(!ok){Finish();yield break;}
  yield return Travel("bubble_to_switch_bypass",()=>p.GetComponent<PlayerInteraction>().Nearest!=null,()=>new Vector2(Mathf.Clamp((26.7f-p.Body.position.x)*.8f,-1,1),1),10);if(!ok){Finish();yield break;}
  bool opened=p.GetComponent<PlayerInteraction>().TryInteractNearest();Record("E_action_opens_gate",opened);yield return new WaitForSeconds(1.3f);
  // Move away from the rising column before descending the bypass.
  yield return Swim("leave_bubble_column",28.5f,-3);if(!ok){Finish();yield break;}
  yield return Swim("descend_switch_bypass",28.5f,-7);if(!ok){Finish();yield break;}
  yield return Swim("pass_open_gate",32.5f,-7);if(!ok){Finish();yield break;}
  yield return Travel("ascent_entry",()=>Has(15)&&Mathf.Abs(p.Body.position.x-38.7f)<.25f,()=>Aim(38.7f,-6.5f));if(!ok){Finish();yield break;}
  yield return Travel("bubble_overcomes_downcurrent",()=>p.Body.position.y>-3.7f,()=>new Vector2(Mathf.Clamp((38.7f-p.Body.position.x)*.8f,-1,1),1),10);if(!ok){Finish();yield break;}
  // The side cave is reached across the current with upward input maintaining height.
  yield return Travel("ascent_optional_side_cave",()=>Shell(3),()=>new Vector2(1,Mathf.Clamp((-3.5f-p.Body.position.y)*1.4f+.15f,-1,1)),10);if(!ok){Finish();yield break;}
  yield return Travel("return_to_ascent_bubbles",()=>Mathf.Abs(p.Body.position.x-38.7f)<.25f,()=>new Vector2(Mathf.Clamp((38.7f-p.Body.position.x)*.8f,-1,1),1),8);if(!ok){Finish();yield break;}
  yield return Travel("ascent_shard_17",()=>Has(17),()=>new Vector2(Mathf.Clamp((38.8f-p.Body.position.x)*.8f,-1,1),1),8);if(!ok){Finish();yield break;}
  yield return Travel("exit_breach",()=>!p.InWater && p.Body.position.y>.2f,()=>new Vector2(Mathf.Clamp((39-p.Body.position.x)*.8f,-1,1),1),6);if(!ok){Finish();yield break;}
  yield return Travel("land_on_exit_bank",()=>p.Grounded&&!p.InWater&&p.Body.position.x>40.5f,()=>LandAim(41.8f),5);if(!ok){Finish();yield break;}
  yield return Travel("exit_wind_and_shard",()=>Has(18),()=>LandAim(43),5);if(!ok){Finish();yield break;}
  yield return Travel("walk_to_water_return",()=>p.InWater&&p.Body.position.x>50,()=>Vector2.right,10);if(!ok){Finish();yield break;}
  yield return Swim("upper_water_outward",65,-1,12);if(!ok){Finish();yield break;}
  yield return Swim("return_to_drain_switch",57,-1,10);if(!ok){Finish();yield break;}
  var drain=FindAnyObjectByType<DrainageSlice>();var sea=GameObject.Find("Outer sea - constant").transform;var seaScale=sea.localScale;
  UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current,new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.E));yield return null;yield return null;UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current,new UnityEngine.InputSystem.LowLevel.KeyboardState());Record("E_input_drain_activation",drain.Phase==1);p.SetTestInput(Vector2.zero);
  yield return new WaitForSeconds(1);Record("isolation_before_water_drop",drain.Phase==1&&drain.Progress==0);
  yield return new WaitForSeconds(3);Record("water_moves_into_lower_pool",drain.Phase==2&&drain.Progress>0&&drain.lowerWater.localScale.y>1);
  yield return new WaitForSeconds(6);Record("drain_done_and_shaft_open",drain.Phase==3&&!drain.shaftCover.enabled);Record("sea_unchanged",sea.localScale==seaScale);Record("waterline_trigger_alignment",Mathf.Abs(drain.upperWater.GetComponent<BoxCollider2D>().bounds.max.y-drain.surface.position.y)<.001f);
  yield return Travel("walk_into_open_shaft",()=>p.Body.position.y< -5.3f,()=>LandAim(64),8);if(!ok){Finish();yield break;}
  var vine=p.GetComponent<VineClimber>();Record("grab_vine",vine.Toggle());p.SetTestInput(Vector2.down);yield return new WaitForSeconds(1);Record("climb_down",vine.Climbing&&p.Body.position.y< -7);
  p.SetTestInput(Vector2.up);float oldY=p.Body.position.y;yield return new WaitForSeconds(.5f);Record("climb_up",p.Body.position.y>oldY+.8f);vine.Leap(1);Record("jump_off_vine",!vine.Climbing&&p.Body.linearVelocity.y>0);
  yield return Travel("lower_safe_landing",()=>p.Grounded&&p.Body.position.y< -9,()=>LandAim(67),7);if(!ok){Finish();yield break;}
  yield return Jump(69,-11);if(!ok){Finish();yield break;}
  yield return Jump(73,-9.55f);if(!ok){Finish();yield break;}
  p.SetTestInput(Vector2.right,true);yield return Travel("lower_exit",()=>FindAnyObjectByType<LevelExit>().Reached,()=>LandAim(80),10);
  Record("no_deaths",p.GetComponent<PlayerVitality>().Deaths==0);Finish();
 }
 void Finish(){finished=true;p.ClearTestInput();report.status=report.checks.All(c=>c.passed)?"passed":"failed";Save();Debug.Log("LEVEL01_ROUTE_"+report.status);}
 void OnDestroy(){if(p)p.ClearTestInput();if(!finished && report.checks.Count>0){report.status="interrupted";Save();}}
}
}
#endif
