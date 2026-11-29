#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Tideshift {
public sealed class TalaKeyboardPlaytest:MonoBehaviour {
 [Serializable] public class Check {public string name;public bool passed;public string detail;}
 [Serializable] public class Report {public string status;public List<Check> checks=new List<Check>();}
 public string outputPath;Report report=new Report();Keyboard keyboard,previous;TalaPlayer p;
 void CheckResult(string n,bool ok,string detail){report.checks.Add(new Check{name=n,passed=ok,detail=detail});}
 IEnumerator Start(){
  p=FindAnyObjectByType<TalaPlayer>();p.ClearTestInput();previous=Keyboard.current;keyboard=InputSystem.AddDevice<Keyboard>();keyboard.MakeCurrent();
  float[] heights=new float[2];int k=0;
  foreach(var key in new[]{Key.W,Key.Space}){
   p.Respawn();yield return new WaitForSeconds(.5f);float y=p.Body.position.y,peak=y;
   InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
   for(float t=0;t<1.4f;t+=Time.fixedDeltaTime){yield return new WaitForFixedUpdate();peak=Mathf.Max(peak,p.Body.position.y);if(t>.12f)InputSystem.QueueStateEvent(keyboard,new KeyboardState());}
   heights[k++]=peak-y;CheckResult(key+"_jumps",peak-y>2.3f && p.Grounded,"height="+(peak-y)+" landed="+p.Grounded);
  }
  CheckResult("W_matches_Space",Mathf.Abs(heights[0]-heights[1])<.08f,"W="+heights[0]+" Space="+heights[1]);
  p.Respawn();yield return new WaitForSeconds(.4f);InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.D));yield return new WaitForSeconds(.35f);
  CheckResult("W_D_full_horizontal_speed",p.Body.linearVelocity.x>5.3f,"vx="+p.Body.linearVelocity.x);
  InputSystem.QueueStateEvent(keyboard,new KeyboardState());p.Body.position=new Vector2(9,-3);p.Body.linearVelocity=Vector2.zero;yield return new WaitForSeconds(.5f);
  InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));yield return new WaitForSeconds(.3f);
  CheckResult("water_W_still_swims",p.InWater && p.Body.linearVelocity.y>3 && p.Body.linearVelocity.y<5,"vy="+p.Body.linearVelocity.y+" water="+p.InWater);
  InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.RemoveDevice(keyboard);keyboard=null;if(previous!=null)previous.MakeCurrent();p.Respawn();
  report.status=report.checks.TrueForAll(c=>c.passed)?"passed":"failed";File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));Debug.Log("TALA_KEYBOARD_TEST_"+report.status);
 }
 void OnDestroy(){if(keyboard!=null)InputSystem.RemoveDevice(keyboard);if(previous!=null && previous.added)previous.MakeCurrent();}
}
}
#endif
