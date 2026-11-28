#if UNITY_EDITOR
using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;using System;using System.Collections;using System.Collections.Generic;using System.IO;using System.Linq;
namespace Tideshift.Gameplay {
public sealed class ReservoirWindRouteTest:MonoBehaviour {
 [Serializable]public class Check{public string name,position;public bool passed;public float time;}
 [Serializable]public class Report{public string status="running";public bool usedTestTeleport=false;public int safeRetries;public List<Check> checks=new List<Check>();}
 public bool testHeadwind;public bool resumeHigh;public bool lowerOnly;public bool deliberatelyMissSeal;public bool testSafeRetry;public string outputPath;public Report report=new Report();TalaPlayer p;FirstMazeRoute route;bool ok;float start;bool windSeen,waterAligned=true,orderedDrain=true,descentWithoutClimbing=true;bool reachedMud;bool trackingRainCross,rainStayedWet=true;
 void FixedUpdate(){if(!p||!route)return;if(trackingRainCross)rainStayedWet&=p.InWater;windSeen|=p.GetComponent<TalaGameplayAdapter>().WindActive;var d=route.drain;
  waterAligned&=Mathf.Abs(d.upperWater.GetComponent<Collider2D>().bounds.max.y-d.surface.position.y)<.02f&&Mathf.Abs(d.lowerWater.GetComponent<Collider2D>().bounds.max.y-d.lowerSurface.position.y)<.02f;
  orderedDrain&=d.Phase!=1||Mathf.Abs(d.upperWater.localScale.y-4)<.02f;
  if(d.Phase==2)orderedDrain&=d.isolationWall.position.y> -1.51f;
  if(!reachedMud&&p.Body.position.x>50)descentWithoutClimbing&=!p.GetComponent<VineClimber>().Climbing;
 }
 void Save(){var rain=FindAnyObjectByType<RainCrossing>();if(rain)report.safeRetries=rain.SafeRetries;File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));}
 void CheckIt(string n,bool pass){report.checks.Add(new Check{name=n,passed=pass,position=p.Body.position.ToString(),time=Time.time-start});Save();}
 Vector2 Aim(float x,float y)=>Vector2.ClampMagnitude((new Vector2(x,y)-p.Body.position)*.85f,1);
 Vector2 Walk(float x)=>new Vector2(Mathf.Clamp((x-p.Body.position.x)*.8f,-1,1),0);
 IEnumerator Go(string n,Func<bool> done,Func<Vector2> input,float seconds=15){float end=Time.time+seconds;while(!done()&&Time.time<end){p.SetTestInput(input());yield return new WaitForFixedUpdate();}ok=done();CheckIt(n,ok);}
 IEnumerator Jump(float x,float top){p.SetTestInput(Walk(x),true);yield return new WaitForSeconds(.08f);yield return Go("jump_land_"+x,()=>p.Grounded&&Mathf.Abs(p.Body.position.x-x)<.5f&&p.Body.position.y>top+.9f,()=>Walk(x));}
 IEnumerator PressE(){p.SetTestInput(Vector2.zero);InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.E));yield return null;yield return null;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());yield return null;}
 IEnumerator LeapTo(float x,float top){InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(x<p.Body.position.x?Key.A:Key.D,Key.Space));yield return null;yield return null;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());yield return Go("vine_leap_land_"+x,()=>p.Grounded&&Mathf.Abs(p.Body.position.x-x)<.6f&&p.Body.position.y>top+.9f,()=>Walk(x));}
 IEnumerator GripClimb(float x,float y){yield return Go("approach_vine_"+x,()=>Mathf.Abs(p.Body.position.x-x)<.2f,()=>Walk(x));if(!ok)yield break;yield return PressE();CheckIt("E_latched_"+x,p.GetComponent<VineClimber>().Climbing);yield return Go("climb_to_"+y,()=>p.Body.position.y>y,()=>Vector2.up,12);}
 IEnumerator MudObstacle(bool westbound){yield return GripClimb(westbound?23.6f:20.4f,-12.4f);if(!ok)yield break;yield return LeapTo(22,-14);if(!ok)yield break;yield return Go("leave_mud_climb",()=>p.Grounded&&p.Body.position.y< -16,()=>Walk(westbound?18:26));}
 IEnumerator ClimbExit(){
 if(GameObject.Find("Mud climb stone")){yield return MudObstacle(true);if(!ok)yield break;}
 yield return GripClimb(-7,-8.7f);if(!ok)yield break;yield return LeapTo(-9.7f,-9);if(!ok)yield break;
 yield return GripClimb(-11,route.HasSeal?6.7f:-.7f);if(!ok)yield break;
 if(route.HasSeal){yield return LeapTo(-8.9f,6);if(!ok)yield break;}else{yield return LeapTo(-8.5f,-1.5f);if(!ok)yield break;yield return GripClimb(-7,6.2f);if(!ok)yield break;yield return LeapTo(-4.5f,6);if(!ok)yield break;}
 yield return Go("land_visible_high_platform",()=>p.Grounded&&p.Body.position.y>6.9f&&p.Body.position.x>.25f,()=>Walk(.5f));}

 IEnumerator OntoCloud(RainCrossing r){p.SetTestInput(Walk(r.leftCloud.position.x),true);yield return new WaitForSeconds(.08f);yield return Go("stand_on_first_cloud",()=>p.Grounded&&p.Body.position.y>7.8f,()=>Walk(r.leftCloud.position.x),12);}
 IEnumerator IntoRain(RainCrossing r){yield return Go("S_drops_into_swimmable_rain",()=>p.InWater&&p.Body.position.y<5,()=>Vector2.down,5);}
 IEnumerator RainPassage(){var r=FindAnyObjectByType<RainCrossing>();
  yield return Jump(21.5f,5.5f);if(!ok)yield break;
  CheckIt("rain_checkpoint_reached",p.GetComponent<TalaGameplayAdapter>().CheckpointID=="rain-bank-v2");
  yield return OntoCloud(r);if(!ok)yield break;
  p.SetTestInput(Vector2.zero);float relativeX=p.Body.position.x-r.leftCloud.position.x;yield return new WaitForSeconds(2);
  CheckIt("stationary_player_rides_cloud",p.Grounded&&Mathf.Abs(p.Body.position.x-r.leftCloud.position.x-relativeX)<.25f);
  yield return IntoRain(r);if(!ok)yield break;
  yield return Go("observe_separated_curtains",()=>r.Gap>5.5f,()=>Aim(r.leftCloud.position.x,4.7f),20);if(!ok)yield break;
  CheckIt("visible_water_matches_trigger",Mathf.Abs(r.leftRain.bounds.size.x-r.leftWaterVisual.bounds.size.x)<.01f&&Mathf.Abs(r.rightRain.bounds.size.y-r.rightWaterVisual.bounds.size.y)<.01f);
  if(testSafeRetry){int retries=r.SafeRetries;yield return Go("air_gap_is_not_swimmable",()=>!p.InWater&&p.Body.position.x>r.leftRain.bounds.max.x+.25f,()=>Vector2.right,4);if(!ok)yield break;
   yield return Go("fall_returns_to_rain_bank",()=>r.SafeRetries>retries,()=>Vector2.zero,8);if(!ok)yield break;
   CheckIt("retry_no_damage",p.GetComponent<PlayerVitality>().HP==3&&p.Body.position.x<23);yield return new WaitForSeconds(.4f);
   yield return OntoCloud(r);if(!ok)yield break;yield return IntoRain(r);if(!ok)yield break;
  }
  yield return Go("wait_until_actual_rain_overlap",()=>r.Connected&&!r.SeparatingSoon,()=>Aim(r.leftCloud.position.x,4.7f),20);if(!ok)yield break;
  int forms=p.FormChangeCount;trackingRainCross=true;
  yield return Go("swim_across_connected_curtains",()=>p.Body.position.x>r.rightRain.bounds.min.x+2,()=>Aim(r.rightCloud.position.x,4.7f),8);trackingRainCross=false;if(!ok)yield break;
  CheckIt("seam_keeps_mermaid_no_flicker",rainStayedWet&&p.InWater&&p.FormChangeCount==forms);
  yield return Go("leave_rain_stand_on_east_cloud",()=>p.Grounded&&!p.InWater&&p.Body.position.y>7.8f,()=>p.InWater?Aim(r.rightCloud.position.x,8.5f):Walk(r.rightCloud.position.x),12);if(!ok)yield break;
  yield return Jump(40.5f,6);if(!ok)yield break;
  yield return Go("rain_far_bank_to_drainage_coast",()=>p.Body.position.x>47.5f,()=>Vector2.right,8);
 }


 IEnumerator ReservoirLoop(){var r=FindAnyObjectByType<ReservoirRoom>();var sea=GameObject.Find("Outer sea - constant").transform;var seaScale=sea.localScale;
 if(resumeHigh)goto HIGH;
 CheckIt("original_drain_waits_for_second_room",!route.drain.Activate());
 yield return Go("enter_second_reservoir_low_inlet",()=>Vector2.Distance(p.Body.position,new Vector2(70,-2))<.3f,()=>Aim(70,-2),15);if(!ok)yield break;
 yield return PressE();CheckIt("pump_closes_inlet_first",r.Phase==ReservoirRoom.Stage.ClosingInlet);
 yield return new WaitForSeconds(.6f);CheckIt("water_held_while_low_inlet_closes",Mathf.Abs(r.Top-r.lowTop)<.02f);
 p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(7);CheckIt("filled_upper_reservoir",r.Phase==ReservoirRoom.Stage.High&&r.Aligned&&r.Top==r.highTop);
 CheckIt("cannot_drain_before_high_bank_bridge",!r.UsePump()&&r.Phase==ReservoirRoom.Stage.High);
 HIGH:
 yield return Go("reservoir_bubble_ascent",()=>p.GetComponent<TalaGameplayAdapter>().BubbleActive,()=>Aim(77,2),15);if(!ok)yield break;
 yield return Go("reach_high_bank_above_old_waterline",()=>p.Grounded&&!p.InWater&&p.Body.position.y>7.0f,()=>p.InWater?Aim(80,8):Walk(80),15);if(!ok)yield break;
 if(r.drainFromHighBank)
 {
  yield return PressE();
  CheckIt("one_high_bank_press_starts_sea_isolation",r.Phase==ReservoirRoom.Stage.Isolating&&!r.BridgeOpen);
  yield return new WaitForSeconds(.5f);
  CheckIt("upper_level_held_while_gate_moves",Mathf.Abs(r.Top-r.highTop)<.02f);
  yield return Go("high_bank_water_flows_to_basin",()=>r.Phase==ReservoirRoom.Stage.Draining&&r.receiver.localScale.y>r.receiverDepth,()=>Vector2.zero,4);
  if(!ok)yield break;
  yield return Go("one_press_exposes_the_descent",()=>r.Phase==ReservoirRoom.Stage.Empty && route.drain.Phase==3,()=>Vector2.zero,10);
  if(!ok)yield break;
  CheckIt("drain_saved_and_bridge_opens_automatically",r.BridgeOpen&&r.Aligned&&GameplayProgress.Instance.IsGateOpen(r.completeID));
  CheckIt("outside_ocean_not_drained",sea.localScale==seaScale);
  yield break;
 }
 yield return PressE();CheckIt("high_switch_deploys_return_bridge",r.BridgeOpen&&r.returnBridge.activeInHierarchy);
 yield return Go("walk_bridge_back_above_closed_inlet",()=>p.Grounded&&p.Body.position.x<66.1f&&p.Body.position.y>6.8f,()=>Walk(65.8f),15);if(!ok)yield break;
 yield return Go("drop_left_of_inlet_to_original_pump",()=>p.InWater&&p.Body.position.y<0,()=>Walk(63.7f),10);if(!ok)yield break;
 yield return Go("return_to_same_pump",()=>Vector2.Distance(p.Body.position,new Vector2(67.3f,-2))<.2f,()=>Aim(67.3f,-2));if(!ok)yield break;
 yield return PressE();CheckIt("second_E_isolates_outer_inlet",r.Phase==ReservoirRoom.Stage.Isolating);
 yield return new WaitForSeconds(.5f);CheckIt("hold_water_before_second_isolation_complete",Mathf.Abs(r.Top-r.highTop)<.02f);
 yield return new WaitForSeconds(2);CheckIt("second_water_enters_visible_receiver",r.Phase==ReservoirRoom.Stage.Draining&&r.receiver.localScale.y>r.receiverDepth&&r.drainStream.gameObject.activeSelf);
 yield return new WaitForSeconds(6.5f);CheckIt("second_room_empty_and_saved",r.Phase==ReservoirRoom.Stage.Empty&&r.Aligned&&GameplayProgress.Instance.IsGateOpen(r.completeID));CheckIt("outside_ocean_not_drained",sea.localScale==seaScale);CheckIt("return_bridge_stays_open",r.returnBridge.activeInHierarchy);CheckIt("original_drain_now_available",route.drain.PrerequisiteMet);
 yield return Go("return_original_drain_room",()=>p.Body.position.x<60&&p.Body.position.y> -2,()=>Aim(59,-1),12);
 }

 IEnumerator Start(){p=FindAnyObjectByType<TalaPlayer>();route=FindAnyObjectByType<FirstMazeRoute>();start=Time.time;p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.5f);
 var flow=FindAnyObjectByType<RestoredMazeFlow>();var dash=p.GetComponent<TideDashAbility>();if(resumeHigh){yield return ReservoirLoop();Finish();yield break;}if(lowerOnly)goto LOWER;
 CheckIt("start_coast",p.Grounded&&!p.InWater);yield return Go("approach_first_jump",()=>p.Body.position.x>3.7f,()=>Vector2.right);yield return Jump(7.9f,1.4f);if(!ok){Finish();yield break;}yield return Jump(10.8f,2.7f);if(!ok){Finish();yield break;}var wind=FindAnyObjectByType<DirectionalWind>();CheckIt("wind_initially_against_travel",!wind.Forward);
 if(testHeadwind){yield return Go("try_jump_into_headwind",()=>p.Body.position.x>11.8f,()=>Vector2.right);p.SetTestInput(Vector2.right,true);yield return new WaitForSeconds(1.8f);CheckIt("headwind_does_not_cross_gap",p.Body.position.x<17&&p.GetComponent<TalaGameplayAdapter>().CheckpointID=="wind-bank");p.ClearTestInput();InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.R));yield return null;yield return null;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.3f);CheckIt("headwind_retry_at_lever",p.Grounded&&Mathf.Abs(p.Body.position.x-10.5f)<.5f);}
 yield return PressE();CheckIt("E_reverses_wind_east",wind.Forward&&wind.SwitchCount==1);
 yield return PressE();CheckIt("E_reverses_wind_west",!wind.Forward&&wind.SwitchCount==2);
 yield return PressE();CheckIt("E_sets_following_wind",wind.Forward&&wind.SwitchCount==3);
 yield return Go("wind_takeoff_edge",()=>p.Body.position.x>11.8f,()=>Vector2.right);if(!ok){Finish();yield break;}
 yield return Jump(18.7f,4.1f);if(!ok){Finish();yield break;}
 CheckIt("wind_effect_observed",windSeen);yield return RainPassage();if(!ok){Finish();yield break;}
 yield return Go("enter_water",()=>p.InWater,()=>Vector2.right);if(!ok){Finish();yield break;}
 CheckIt("first_two_memories_collected",flow.Memories==2);CheckIt("dash_locked_before_memories",!dash.RequestDash());
 yield return Go("third_memory_sea_floor",()=>flow.Memories==3,()=>Aim(50,-8),12);if(!ok){Finish();yield break;}
 yield return Go("bubble_lift_used",()=>p.GetComponent<TalaGameplayAdapter>().BubbleActive,()=>Aim(52,-6));if(!ok){Finish();yield break;}
 yield return Go("swim_outward",()=>Vector2.Distance(p.Body.position,new Vector2(65,-1))<.4f,()=>Aim(65,-1));if(!ok){Finish();yield break;}
 yield return PressE();CheckIt("echo_unlocks_dash",dash.Unlocked);CheckIt("memories_unique",GameplayProgress.Instance.Data.shells.Distinct().Count()==3);
 // Real movement and Shift input test the optional current pocket before returning to the lever.
 yield return Go("return_for_optional_current",()=>Vector2.Distance(p.Body.position,new Vector2(46,-6.4f))<.3f,()=>Aim(46,-6.4f),15);if(!ok){Finish();yield break;}
 p.SetTestInput(Vector2.down);yield return new WaitForSeconds(2.5f);CheckIt("current_blocks_normal_swimming",p.Body.position.y> -8.2f&&!GameplayProgress.Instance.Has("restored-optional-current-shard",false));
 p.ClearTestInput();InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.S,Key.LeftShift));yield return null;yield return null;CheckIt("Shift_starts_unlocked_dash",dash.Dashing);CheckIt("cannot_retrigger_active_dash",!dash.RequestDash());InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());p.SetTestInput(Vector2.down);
 yield return Go("dash_crosses_optional_current",()=>GameplayProgress.Instance.Has("restored-optional-current-shard",false),()=>Vector2.down,4);if(!ok){Finish();yield break;}
 yield return new WaitForSeconds(1.3f);p.SetTestInput(Vector2.down);yield return new WaitForFixedUpdate();dash.RequestDash();yield return new WaitForSeconds(.6f);CheckIt("dash_stops_at_pool_floor",dash.WallStops>0&&p.Body.position.y> -11.7f);CheckIt("dash_does_not_accelerate_forever",p.Body.linearVelocity.magnitude<6);
 yield return Go("leave_optional_pocket",()=>p.Body.position.y> -6.2f,()=>Vector2.up,10);if(!ok){Finish();yield break;}
 yield return Go("return_to_upper_room",()=>p.Body.position.x>55&&p.Body.position.y> -2,()=>Aim(56,-1),15);if(!ok){Finish();yield break;}
 yield return ReservoirLoop();if(!ok){Finish();yield break;}
 var reservoir=FindAnyObjectByType<ReservoirRoom>();
 var d=route.drain;
 if(!reservoir.drainFromHighBank){
 yield return Go("swim_back_to_E",()=>Vector2.Distance(p.Body.position,new Vector2(57,-1))<.35f,()=>Aim(57,-1));if(!ok){Finish();yield break;}
 var sea=GameObject.Find("Outer sea - constant").transform;var seaScale=sea.localScale;yield return PressE();CheckIt("E_started_isolation",d.Phase==1);
 yield return new WaitForSeconds(1);CheckIt("wall_before_drain",d.Phase==1&&d.Progress==0);yield return new WaitForSeconds(3);CheckIt("water_to_lower_pool",d.Phase==2&&d.lowerWater.localScale.y>1);yield return new WaitForSeconds(6);CheckIt("drained_shaft_open",d.Phase==3&&!d.shaftCover.enabled);CheckIt("ocean_unchanged",sea.localScale==seaScale);}
 yield return Go("drop_into_receiving_canal",()=>p.InWater&&p.Body.position.y< -12,()=>Walk(64),15);if(!ok){Finish();yield break;}
 CheckIt("receiving_water_is_main_route",d.lowerWater.GetComponent<Collider2D>().OverlapPoint(p.Body.position));
 yield return Go("swim_canal_west",()=>p.Body.position.x<57.4f,()=>Aim(57,-14.4f));if(!ok){Finish();yield break;}
 yield return Go("exit_canal_to_mud_shore",()=>p.Grounded&&!p.InWater&&p.Body.position.x<55.8f,()=>p.InWater?new Vector2(-.5f,1):Walk(54.5f),12);if(!ok){Finish();yield break;}
 LOWER:
 yield return Go("lower_corridor",()=>p.Grounded&&p.Body.position.y< -16&&p.Body.position.x<53,()=>Walk(52));if(!ok){Finish();yield break;}
 reachedMud=true;CheckIt("first_descent_needs_no_vine",descentWithoutClimbing);CheckIt("waterline_matches_triggers",waterAligned);CheckIt("isolate_before_drain_continuous",orderedDrain);
 yield return Go("approach_urchin",()=>Mathf.Abs(p.Body.position.x-43)<.3f,()=>Walk(43));yield return Jump(37,-18);if(!ok){Finish();yield break;}CheckIt("urchin_avoided",p.GetComponent<PlayerVitality>().HP==3);
 yield return Go("before_seal",()=>Mathf.Abs(p.Body.position.x-33)<.25f,()=>Walk(33));if(deliberatelyMissSeal){
 yield return Jump(27,-18);if(!ok){Finish();yield break;}CheckIt("deliberately_missed_seal",!route.HasSeal);
 yield return ClimbExit();if(!ok){Finish();yield break;}yield return PressE();CheckIt("missing_seal_exit_denied",route.ExitDenied&&!route.Completed&&route.exitBlocker.enabled);
 p.SetTestInput(Vector2.right);yield return new WaitForSeconds(1);p.SetTestInput(Vector2.zero);CheckIt("cannot_walk_through_closed_door",p.Body.position.x<1.2f);ok=true;
 // Actual return through the same open shaft. No reset, teleport or progress manipulation.
 yield return Go("back_off_high_platform",()=>p.Body.position.x< -6.8f&&p.Body.position.y<4,()=>Walk(-7));if(!ok){Finish();yield break;}
 yield return Go("back_to_lower_floor",()=>p.Grounded&&p.Body.position.y< -16,()=>Walk(-12.4f),20);if(!ok){Finish();yield break;}
 if(GameObject.Find("Mud climb stone")){yield return MudObstacle(false);if(!ok){Finish();yield break;}}
 yield return Go("return_to_missed_seal",()=>Mathf.Abs(p.Body.position.x-30)<.4f,()=>Walk(30),15);if(!ok){Finish();yield break;}yield return PressE();CheckIt("retrieve_missed_seal",route.HasSeal);
 }else{
  yield return Go("collect_seal_position",()=>Mathf.Abs(p.Body.position.x-30)<.4f,()=>Walk(30));yield return PressE();CheckIt("normal_route_take_seal",route.HasSeal);
 }

 yield return ClimbExit();if(!ok){Finish();yield break;}yield return PressE();CheckIt("E_opens_without_premature_completion",route.ExitUnlocked&&!route.Completed);yield return new WaitForSeconds(1.1f);CheckIt("physical_gate_open",route.DoorOpen&&!route.exitBlocker.enabled);yield return Go("walk_through_exit",()=>p.Body.position.x>3.35f,()=>Vector2.right,3);CheckIt("crossing_completes_route",route.Completed);GameplayProgress.Instance.Reload();CheckIt("save_retains_shells_dash_seal_and_completion",flow.Memories==3&&dash.Unlocked&&route.HasSeal&&GameplayProgress.Instance.IsGateOpen(route.completeID));CheckIt("zero_deaths",p.GetComponent<PlayerVitality>().Deaths==0);Finish();
 }
 void Finish(){p.ClearTestInput();report.status=report.checks.All(x=>x.passed)?"passed":"failed";Save();Debug.Log("COMPETITION_ROUTE_"+report.status);}
}
}
#endif
