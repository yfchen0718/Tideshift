#if UNITY_EDITOR
using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;using System;using System.Collections;using System.Collections.Generic;using System.IO;using System.Linq;
namespace Tideshift.Gameplay {
public sealed class CompetitionRouteTest:MonoBehaviour {
 [Serializable]public class Check{public string name,position;public bool passed;public float time;}
 [Serializable]public class Report{public string status="running";public bool usedTeleport=false;public List<Check> checks=new List<Check>();}
 public bool deliberatelyMissSeal;public string outputPath;public Report report=new Report();TalaPlayer p;FirstMazeRoute route;bool ok;float start;bool windSeen,waterAligned=true,orderedDrain=true,descentWithoutClimbing=true;bool reachedMud;
 void FixedUpdate(){if(!p||!route)return;windSeen|=p.GetComponent<TalaGameplayAdapter>().WindActive;var d=route.drain;
  waterAligned&=Mathf.Abs(d.upperWater.GetComponent<Collider2D>().bounds.max.y-d.surface.position.y)<.02f&&Mathf.Abs(d.lowerWater.GetComponent<Collider2D>().bounds.max.y-d.lowerSurface.position.y)<.02f;
  orderedDrain&=d.Phase!=1||Mathf.Abs(d.upperWater.localScale.y-4)<.02f;
  if(d.Phase==2)orderedDrain&=d.isolationWall.position.y> -1.51f;
  if(!reachedMud&&p.Body.position.x>50)descentWithoutClimbing&=!p.GetComponent<VineClimber>().Climbing;
 }
 void Save(){File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));}
 void CheckIt(string n,bool pass){report.checks.Add(new Check{name=n,passed=pass,position=p.Body.position.ToString(),time=Time.time-start});Save();}
 Vector2 Aim(float x,float y)=>Vector2.ClampMagnitude((new Vector2(x,y)-p.Body.position)*.85f,1);
 Vector2 Walk(float x)=>new Vector2(Mathf.Clamp((x-p.Body.position.x)*.8f,-1,1),0);
 IEnumerator Go(string n,Func<bool> done,Func<Vector2> input,float seconds=15){float end=Time.time+seconds;while(!done()&&Time.time<end){p.SetTestInput(input());yield return new WaitForFixedUpdate();}ok=done();CheckIt(n,ok);}
 IEnumerator Jump(float x,float top){p.SetTestInput(Walk(x),true);yield return new WaitForSeconds(.08f);yield return Go("jump_land_"+x,()=>p.Grounded&&Mathf.Abs(p.Body.position.x-x)<.5f&&p.Body.position.y>top+.9f,()=>Walk(x));}
 IEnumerator PressE(){p.SetTestInput(Vector2.zero);InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.E));yield return null;yield return null;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());yield return null;}
 IEnumerator ClimbExit(){yield return Go("reach_west_vine",()=>Mathf.Abs(p.Body.position.x+7)<.2f,()=>Walk(-7));if(!ok)yield break;yield return PressE();CheckIt("E_grabs_return_vine",p.GetComponent<VineClimber>().Climbing);
 yield return Go("climb_return_vine",()=>p.Body.position.y>6.2f,()=>Vector2.up,15);if(!ok)yield break;
 InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.D,Key.Space));yield return null;yield return null;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());yield return Go("land_visible_high_platform",()=>p.Grounded&&p.Body.position.y>6.9f&&p.Body.position.x> .25f,()=>Walk(.5f));}
 IEnumerator Start(){p=FindAnyObjectByType<TalaPlayer>();route=FindAnyObjectByType<FirstMazeRoute>();start=Time.time;p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.5f);
 CheckIt("start_coast",p.Grounded&&!p.InWater);yield return Go("approach_first_jump",()=>p.Body.position.x>3.7f,()=>Vector2.right);yield return Jump(7.9f,1.4f);if(!ok){Finish();yield break;}yield return Jump(10.8f,2.7f);if(!ok){Finish();yield break;}yield return Jump(15,2.7f);if(!ok){Finish();yield break;}
 CheckIt("wind_effect_observed",windSeen);yield return Go("pass_rain_placeholder",()=>p.Body.position.x>47.5f,()=>Vector2.right);if(!ok){Finish();yield break;}
 yield return Go("enter_water",()=>p.InWater,()=>Vector2.right);if(!ok){Finish();yield break;}
 yield return Go("swim_outward",()=>Vector2.Distance(p.Body.position,new Vector2(65,-1))<.4f,()=>Aim(65,-1));if(!ok){Finish();yield break;}
 yield return Go("swim_back_to_E",()=>Vector2.Distance(p.Body.position,new Vector2(57,-1))<.35f,()=>Aim(57,-1));if(!ok){Finish();yield break;}
 var d=route.drain;var sea=GameObject.Find("Outer sea - constant").transform;var seaScale=sea.localScale;yield return PressE();CheckIt("E_started_isolation",d.Phase==1);
 yield return new WaitForSeconds(1);CheckIt("wall_before_drain",d.Phase==1&&d.Progress==0);yield return new WaitForSeconds(3);CheckIt("water_to_lower_pool",d.Phase==2&&d.lowerWater.localScale.y>1);yield return new WaitForSeconds(6);CheckIt("drained_shaft_open",d.Phase==3&&!d.shaftCover.enabled);CheckIt("ocean_unchanged",sea.localScale==seaScale);
 yield return Go("descend_mud",()=>p.Grounded&&p.Body.position.y< -10,()=>Walk(64));if(!ok){Finish();yield break;}
 yield return Go("lower_corridor",()=>p.Grounded&&p.Body.position.y< -16&&p.Body.position.x<53,()=>Walk(52));if(!ok){Finish();yield break;}
 reachedMud=true;CheckIt("first_descent_needs_no_vine",descentWithoutClimbing);CheckIt("waterline_matches_triggers",waterAligned);CheckIt("isolate_before_drain_continuous",orderedDrain);
 yield return Go("approach_urchin",()=>Mathf.Abs(p.Body.position.x-43)<.3f,()=>Walk(43));yield return Jump(37,-18);if(!ok){Finish();yield break;}CheckIt("urchin_avoided",p.GetComponent<PlayerVitality>().HP==3);
 yield return Go("before_seal",()=>Mathf.Abs(p.Body.position.x-33)<.25f,()=>Walk(33));if(deliberatelyMissSeal){
 yield return Jump(27,-18);if(!ok){Finish();yield break;}CheckIt("deliberately_missed_seal",!route.HasSeal);
 yield return ClimbExit();if(!ok){Finish();yield break;}yield return PressE();CheckIt("missing_seal_exit_denied",route.ExitDenied&&!route.Completed&&route.exitBlocker.enabled);
 p.SetTestInput(Vector2.right);yield return new WaitForSeconds(1);p.SetTestInput(Vector2.zero);CheckIt("cannot_walk_through_closed_door",p.Body.position.x<1.2f);ok=true;
 // Actual return through the same open shaft. No reset, teleport or progress manipulation.
 yield return Go("back_off_high_platform",()=>p.Body.position.x< -6.8f&&p.Body.position.y<4,()=>Walk(-7));if(!ok){Finish();yield break;}
 yield return Go("back_to_lower_floor",()=>p.Grounded&&p.Body.position.y< -16,()=>Walk(-7),15);if(!ok){Finish();yield break;}
 yield return Go("return_to_missed_seal",()=>Mathf.Abs(p.Body.position.x-30)<.4f,()=>Walk(30),15);if(!ok){Finish();yield break;}yield return PressE();CheckIt("retrieve_missed_seal",route.HasSeal);
 }else{
  yield return Go("collect_seal_position",()=>Mathf.Abs(p.Body.position.x-30)<.4f,()=>Walk(30));yield return PressE();CheckIt("normal_route_take_seal",route.HasSeal);
 }

 yield return ClimbExit();if(!ok){Finish();yield break;}yield return PressE();CheckIt("E_exit_completed",route.Completed);yield return new WaitForSeconds(1.1f);CheckIt("physical_gate_open",route.DoorOpen&&!route.exitBlocker.enabled);yield return Go("walk_through_exit",()=>p.Body.position.x>2.8f,()=>Vector2.right,3);CheckIt("zero_deaths",p.GetComponent<PlayerVitality>().Deaths==0);Finish();
 }
 void Finish(){p.ClearTestInput();report.status=report.checks.All(x=>x.passed)?"passed":"failed";Save();Debug.Log("COMPETITION_ROUTE_"+report.status);}
}
}
#endif
