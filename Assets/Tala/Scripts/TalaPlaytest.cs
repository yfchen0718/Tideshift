using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Tideshift {
// Added only to the live test session, never to the delivered scene/prefab.
public sealed class TalaPlaytest:MonoBehaviour {
    [Serializable] public class Check {public string name;public bool passed;public string detail;}
    [Serializable] public class Report {public string status;public List<Check> checks=new List<Check>();public int startFrame,endFrame;}
    public Report report=new Report();public string outputPath;
    TalaPlayer p;
    void CheckResult(string name,bool passed,string detail){report.checks.Add(new Check{name=name,passed=passed,detail=detail});}
    IEnumerator Start(){
        p=FindAnyObjectByType<TalaPlayer>();report.status="running";report.startFrame=Time.frameCount;
        if(!p){CheckResult("player",false,"No TalaPlayer");Finish();yield break;}
        p.Respawn();p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(1);
        CheckResult("grounded",p.Grounded,"position="+p.Body.position);
        var start=p.Body.position;p.SetTestInput(Vector2.right);yield return new WaitForSeconds(.6f);
        CheckResult("move_right",p.Body.position.x>start.x+1.8f && p.FacingRight,"dx="+(p.Body.position.x-start.x));
        start=p.Body.position;p.SetTestInput(Vector2.left);yield return new WaitForSeconds(.7f);
        CheckResult("move_left",p.Body.position.x<start.x-1.8f && !p.FacingRight,"dx="+(p.Body.position.x-start.x));
        p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.3f);float baseline=p.Body.position.y,peak=baseline;var states=new HashSet<string>();
        p.SetTestInput(Vector2.zero,true);
        for(float t=0;t<1.6f;t+=Time.fixedDeltaTime){yield return new WaitForFixedUpdate();peak=Mathf.Max(peak,p.Body.position.y);states.Add(p.AnimationState);}
        CheckResult("jump_height",peak-baseline>2.35f && peak-baseline<3.1f,"height="+(peak-baseline));
        CheckResult("jump_phases",states.Contains("Human.JumpRise") && states.Contains("Human.JumpApex") && states.Contains("Human.Fall") && states.Contains("Human.Land"),string.Join(",",states));
        CheckResult("land",p.Grounded,"grounded="+p.Grounded);
        // Walk off the bank; request a jump after ground contact is lost.
        p.Body.position=new Vector2(-.65f,1.08f);p.Body.linearVelocity=Vector2.zero;p.SetTestInput(Vector2.right);yield return new WaitForSeconds(.1f);
        float deadline=Time.time+1;while(p.Grounded && Time.time<deadline)yield return new WaitForFixedUpdate();
        yield return new WaitForSeconds(.04f);p.SetTestInput(Vector2.right,true);yield return new WaitForSeconds(.04f);
        CheckResult("coyote_jump",p.Body.linearVelocity.y>6,"vy="+p.Body.linearVelocity.y);
        // Buffer a jump just before contacting ground.
        p.Respawn();p.SetTestInput(Vector2.zero);p.Body.position=new Vector2(-7,1.22f);p.Body.linearVelocity=new Vector2(0,-2);yield return new WaitForFixedUpdate();p.SetTestInput(Vector2.zero,true);yield return new WaitForSeconds(.12f);
        CheckResult("jump_buffer",p.Body.linearVelocity.y>5,"vy="+p.Body.linearVelocity.y);
        p.Body.position=new Vector2(7,3);p.Body.linearVelocity=new Vector2(0,-5);p.SetTestInput(Vector2.zero);
        deadline=Time.time+2;while(!p.InWater && Time.time<deadline)yield return new WaitForFixedUpdate();
        CheckResult("enter_water",p.InWater,"y="+p.Body.position.y);yield return new WaitForSeconds(.3f);
        var dirs=new[]{Vector2.right,Vector2.left,Vector2.up,Vector2.down,new Vector2(1,1),new Vector2(-1,1),new Vector2(1,-1),new Vector2(-1,-1)};
        foreach(var d in dirs){p.Body.position=new Vector2(9,-3);p.Body.linearVelocity=Vector2.zero;p.SetTestInput(d);yield return new WaitForSeconds(.35f);CheckResult("swim_"+d,Vector2.Dot(p.Body.linearVelocity,d.normalized)>2.5f && p.Body.linearVelocity.magnitude<=p.swimSpeed+.1f,"velocity="+p.Body.linearVelocity);}
        p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.7f);
        CheckResult("water_idle",p.AnimationState=="Mermaid.Mermaid_Idle" && p.Body.linearVelocity.magnitude<.2f,p.AnimationState+" v="+p.Body.linearVelocity);
        int changes=p.FormChangeCount;
        for(int i=0;i<15;i++){p.Body.position=new Vector2(9,(i%2==0?.1f:-.1f));p.Body.linearVelocity=Vector2.zero;yield return new WaitForFixedUpdate();}
        CheckResult("surface_hysteresis",p.FormChangeCount==changes,"changes="+(p.FormChangeCount-changes));
        p.Body.position=new Vector2(9,-.5f);p.SetTestInput(Vector2.up);deadline=Time.time+1.5f;while(p.InWater && Time.time<deadline)yield return new WaitForFixedUpdate();
        CheckResult("exit_water",!p.InWater,"y="+p.Body.position.y);yield return new WaitForSeconds(.22f);
        CheckResult("breach_clearance",p.Body.position.y>1.1f,"y="+p.Body.position.y);
        CheckResult("transition_recovers",!p.IsTransforming && !p.AnimationState.StartsWith("Transformation"),p.AnimationState);
        p.Body.position=new Vector2(12,-3);p.Body.linearVelocity=Vector2.zero;p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(1.1f);
        CheckResult("camera_follow",Mathf.Abs(Camera.main.transform.position.x-12)<.5f,"camera="+Camera.main.transform.position);
        CheckResult("animator_sprite",p.sprite.sprite!=null && p.animator.GetCurrentAnimatorStateInfo(0).length>0,"sprite="+(p.sprite.sprite?p.sprite.sprite.name:"NULL"));
        p.ClearTestInput();p.Respawn();Finish();
    }
    void Finish(){report.endFrame=Time.frameCount;report.status=report.checks.TrueForAll(c=>c.passed)?"passed":"failed";File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));Debug.Log("TALA_PLAYTEST_"+report.status.ToUpper()+": "+outputPath);}
}
}
