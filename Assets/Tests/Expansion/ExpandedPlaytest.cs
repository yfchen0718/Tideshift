#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;
namespace Tideshift.Gameplay {
public sealed class ExpandedPlaytest:MonoBehaviour {
 [Serializable] public class Check{public string name,detail;public bool passed;public float seconds;}
 [Serializable] public class Report{public string status="running";public float gameplaySeconds,distance;public bool usedTeleport=false;public int shards,shells,forms;public List<Check> checks=new List<Check>();}
 public string outputPath;public Report report=new Report();TalaPlayer p;float began;bool finished;Vector2 last;
 void Save(){report.gameplaySeconds=Time.time-began;report.shards=GameplayProgress.Instance.Data.shards.Count;report.shells=GameplayProgress.Instance.Data.shells.Count;report.forms=p.FormChangeCount;File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));}
 void Record(string n,bool ok){report.checks.Add(new Check{name=n,passed=ok,seconds=Time.time-began,detail=$"p={p.Body.position:F2} v={p.Body.linearVelocity:F2} water={p.InWater} hp={p.GetComponent<PlayerVitality>().HP}"});Save();}
 void FixedUpdate(){if(p&&!finished){report.distance+=Vector2.Distance(last,p.Body.position);last=p.Body.position;}}
 IEnumerator Start(){p=FindAnyObjectByType<TalaPlayer>();began=Time.time;last=p.Body.position;p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.5f);var steps=FindAnyObjectByType<ExpandedRoute>().steps;
 foreach(var s in steps){bool jump=s.action=="jump",land=s.action=="land"||jump;float deadline=Time.time+Vector2.Distance(p.Body.position,s.position)/1.5f+12;
 if(jump||s.action=="dive"){p.SetTestInput(new Vector2(Mathf.Sign(s.position.x-p.Body.position.x),0),true);yield return new WaitForSeconds(.08f);}
 bool done=false;while(Time.time<deadline){var delta=s.position-p.Body.position;
 if(s.action=="interact"){done=s.interaction!=null&&!s.interaction.CanInteract;if(!done && p.GetComponent<PlayerInteraction>().Nearest==s.interaction)p.GetComponent<PlayerInteraction>().TryInteractNearest();}
 else if(s.action=="rise")done=p.Body.position.y>=s.position.y-.4f;
 else if(s.action=="breach")done=!p.InWater&&p.Body.position.y>.25f;
 else if(land)done=p.Grounded&&!p.InWater&&Mathf.Abs(delta.x)<(s.label.StartsWith("bridge approach")?.22f:.45f)&&p.Body.position.y>s.position.y-.45f;
 else done=delta.magnitude<.5f;
 if(done)break;
 Vector2 input=land?new Vector2(Mathf.Clamp(delta.x*.9f,-1,1),0):Vector2.ClampMagnitude(delta*.9f,1);
 if(s.label.StartsWith("bridge approach"))input=new Vector2(Mathf.Sign(delta.x),0);
 if(s.action=="rise"||s.action=="breach")input=new Vector2(Mathf.Clamp(delta.x*.8f,-1,1),1);
 p.SetTestInput(input);yield return new WaitForFixedUpdate();}
 Record(s.label,done);if(!done){Finish();yield break;}
 if(s.action=="interact"){p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(1.3f);}
 }
 p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.5f);Record("exit_reached",FindAnyObjectByType<LevelExit>().Reached);Record("all_shards",GameplayProgress.Instance.Data.shards.Count==18);Record("all_shells",GameplayProgress.Instance.Data.shells.Count==3);Record("no_deaths",p.GetComponent<PlayerVitality>().Deaths==0);Record("animator_and_camera",p.sprite.sprite!=null&&!p.IsTransforming&&Mathf.Abs(Camera.main.transform.position.x-p.Body.position.x)<3);Finish();}
 void Finish(){finished=true;p.ClearTestInput();Time.timeScale=1;report.status=report.checks.All(c=>c.passed)?"passed":"failed";Save();Debug.Log("EXPANDED_ROUTE_"+report.status);}
}
}
#endif
