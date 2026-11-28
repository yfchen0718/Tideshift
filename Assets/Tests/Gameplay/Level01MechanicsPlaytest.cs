#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Tideshift.Gameplay {
// Isolated regression suite. Teleports are deliberate fixture setup, never route evidence.
public sealed class Level01MechanicsPlaytest:MonoBehaviour {
 [Serializable] public class Check{public string name,detail;public bool passed;}
 [Serializable] public class Report{public string status="running";public bool usesTeleportFixtures=true;public List<Check> checks=new List<Check>();}
 public string outputPath;public Report report=new Report();TalaPlayer p;TalaGameplayAdapter motor;PlayerVitality hp;
 void Record(string n,bool pass,string d=""){report.checks.Add(new Check{name=n,passed=pass,detail=d});Save();}
 void Save(){if(!string.IsNullOrEmpty(outputPath))File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));}
 void Bind(){p=FindAnyObjectByType<TalaPlayer>();motor=p.GetComponent<TalaGameplayAdapter>();hp=p.GetComponent<PlayerVitality>();p.SetTestInput(Vector2.zero);}
 void Place(float x,float y){motor.ResetEnvironmentalMotion();p.Body.position=new Vector2(x,y);p.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
 IEnumerator Start(){DontDestroyOnLoad(gameObject);Bind();yield return new WaitForSeconds(.4f);
  Record("scene_inventory",FindObjectsByType<TideShard>(FindObjectsInactive.Include).Length==18 && FindObjectsByType<MemoryShell>(FindObjectsInactive.Include).Length==3 && FindObjectsByType<SeaUrchinHazard>().Length==4);
  var all=FindObjectsByType<PersistentCollectible>(FindObjectsInactive.Include);Record("unique_collectible_ids",all.Select(c=>c.ID).Distinct().Count()==21);
  int blocked=0;foreach(var c in all)if(Physics2D.OverlapCircleAll(c.transform.position,.2f).Any(x=>!x.isTrigger && !x.GetComponentInParent<TalaPlayer>()))blocked++;Record("collectibles_clear_of_solids",blocked==0,blocked.ToString());
  float start=p.Body.position.y,peak=start;p.SetTestInput(Vector2.zero,true);for(float t=0;t<1.1f;t+=Time.fixedDeltaTime){yield return new WaitForFixedUpdate();peak=Mathf.Max(peak,p.Body.position.y);}Record("original_jump_height",peak-start>2.4f && peak-start<3,"height="+(peak-start));
  var wind=FindObjectsByType<WindLift>().OrderBy(x=>x.transform.position.x).Last();Place(wind.transform.position.x,.9f);p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.8f);Record("wind_lifts_human",motor.WindActive && p.Body.linearVelocity.y>4,"vy="+p.Body.linearVelocity.y);Record("wind_does_not_mutate_gravity",Mathf.Approximately(p.Body.gravityScale,p.landGravity));
  Place(46,4);yield return new WaitForSeconds(.3f);Record("wind_exit_restores_control",!motor.WindActive && Mathf.Approximately(p.Body.gravityScale,p.landGravity));
  Place(18,-4);yield return new WaitForSeconds(.4f);Record("enter_water_mermaid",p.InWater);
  Vector3 wp=wind.transform.position;wind.transform.position=new Vector3(18,-4);Physics2D.SyncTransforms();yield return new WaitForSeconds(.3f);Record("wind_ignores_mermaid",!motor.WindActive && !wind.Supports(true));wind.transform.position=wp;
  var bubble=FindObjectsByType<BubbleLift>().OrderBy(x=>x.transform.position.x).First();Place(26.7f,-4);p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.4f);motor.ResetEnvironmentalMotion();p.Body.linearVelocity=Vector2.zero;p.SetTestInput(new Vector2(.3f,0));yield return new WaitForSeconds(.5f);Record("bubble_lifts_mermaid_with_horizontal_control",motor.BubbleActive && p.Body.linearVelocity.y>1 && p.Body.linearVelocity.x>.1f,"velocity="+p.Body.linearVelocity);
  Place(18,-4);p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.5f);Record("bubble_exit_restores_swim",!motor.BubbleActive && Mathf.Approximately(p.Body.gravityScale,p.waterGravity));
  Vector3 bp=bubble.transform.position;bubble.transform.position=new Vector3(2,3);Place(2,1.1f);yield return new WaitForSeconds(.5f);Record("bubble_ignores_human",!motor.BubbleActive && !p.InWater && !bubble.Supports(false));bubble.transform.position=bp;
  var gate=FindAnyObjectByType<WaterGate>();Record("gate_initially_blocks",!gate.IsOpen && gate.Blocker.enabled);Place(27,-2.7f);yield return new WaitForSeconds(.4f);bool activated=p.GetComponent<PlayerInteraction>().TryInteractNearest();yield return new WaitForSeconds(.5f);Record("switch_interaction_and_open_animation",activated && gate.IsOpening && gate.Blocker.enabled);yield return new WaitForSeconds(.8f);Record("gate_opens_once",gate.IsOpen && !gate.Blocker.enabled && !gate.Activate() && gate.ActivationCount==1);
  Place(18,-6.8f);yield return new WaitForSeconds(.3f);Record("checkpoint_registered",motor.CheckpointID=="dive");yield return new WaitForSeconds(1.1f);
  var hazard=FindObjectsByType<SeaUrchinHazard>().OrderBy(x=>x.transform.position.x).First();var h=(Vector2)hazard.transform.position;Place(h.x+.4f,h.y);yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();Record("urchin_contact_one_hp",hp.HP==2,"hp="+hp.HP);Record("knockback_points_away",Vector2.Dot(p.Body.linearVelocity,p.Body.position-h)>0,"velocity="+p.Body.linearVelocity);
  bool again=hp.Damage(1,h,3);Record("invulnerability_blocks_repeat",!again && hp.HP==2);Place(18,-4);yield return new WaitForSeconds(.7f);Record("one_second_invulnerability",!hp.Damage(1,h,3) && hp.HP==2);yield return new WaitForSeconds(.4f);Record("damage_after_invulnerability",hp.Damage(1,h,3) && hp.HP==1);yield return new WaitForSeconds(1.1f);hp.Damage(1,h,3);yield return new WaitForSeconds(.2f);Record("death_respawns_checkpoint_full_hp",hp.Deaths==1 && hp.HP==3 && Vector2.Distance(p.Body.position,new Vector2(18,-6.8f))<.8f,"position="+p.Body.position);Record("respawn_recovers_mermaid",p.InWater);
  var first=all.First(c=>!c.Collected);var before=first.transform.position;int count=GameplayProgress.Instance.Data.shards.Count+GameplayProgress.Instance.Data.shells.Count;bool collected=first.TryCollect();yield return new WaitForSeconds(.1f);Record("collection_effect_and_once",collected && first.transform.position.y>before.y && first.transform.localScale.x<1 && !first.TryCollect());yield return new WaitForSeconds(.2f);Record("collection_hides_after_quarter_second",!first.gameObject.activeSelf);
  foreach(var c in all)if(!c.Collected)c.TryCollect();yield return new WaitForSeconds(.3f);Record("all_collectible_counts",GameplayProgress.Instance.Data.shards.Count==18 && GameplayProgress.Instance.Data.shells.Count==3);Record("save_written",File.Exists(GameplayProgress.Instance.SavePath));
  EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/SunkenEntrance_Gameplay.unity",new LoadSceneParameters(LoadSceneMode.Single));yield return new WaitForSeconds(.6f);Bind();gate=FindAnyObjectByType<WaterGate>();Record("scene_reload_restores_counts",GameplayProgress.Instance.Data.shards.Count==18 && GameplayProgress.Instance.Data.shells.Count==3);Record("scene_reload_hides_collected",FindObjectsByType<PersistentCollectible>().Length==0);Record("scene_reload_keeps_gate_open",gate.IsOpen && !gate.Blocker.enabled);Record("scene_reload_checkpoint",motor.CheckpointID=="dive" && Vector2.Distance(p.Body.position,new Vector2(18,-6.8f))<1);
  Record("animator_valid",p.sprite.sprite!=null && !p.IsTransforming && p.AnimationState.StartsWith("Mermaid."));p.ClearTestInput();report.status=report.checks.All(c=>c.passed)?"passed":"failed";Save();Debug.Log("LEVEL01_MECHANICS_"+report.status);
 }
}
}
#endif
