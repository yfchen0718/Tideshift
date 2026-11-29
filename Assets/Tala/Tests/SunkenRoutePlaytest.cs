#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Tideshift {
// Attach to an otherwise fresh Play session. All travel uses player input;
// this test never sets a Transform, Rigidbody position, velocity, or respawn.
public sealed class SunkenRoutePlaytest : MonoBehaviour {
    [Serializable] public class Check { public string name; public bool passed; public string detail; public float time; }
    [Serializable] public class Report { public string status="running"; public int startFrame,endFrame; public float elapsedSeconds; public bool usedTeleport=false; public List<Check> checks=new List<Check>(); }
    public string outputPath;
    public Report report=new Report();
    TalaPlayer p; bool ok; float started; bool finished;
    void Record(string name,bool pass,string detail) {
        report.checks.Add(new Check{name=name,passed=pass,detail=detail,time=Time.time-started}); Save();
    }
    void Save(){
        if(string.IsNullOrEmpty(outputPath))return;
        var folder=Path.GetDirectoryName(outputPath);if(!string.IsNullOrEmpty(folder))Directory.CreateDirectory(folder);
        File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));
    }
    string Snapshot()=>p==null?"no player":$"position={p.Body.position:F3}; velocity={p.Body.linearVelocity:F3}; water={p.InWater}; grounded={p.Grounded}; animation={p.AnimationState}; formChanges={p.FormChangeCount}";
    Vector2 AimX(float x,float yInput=0){return new Vector2(Mathf.Clamp((x-p.Body.position.x)*4f/p.moveSpeed,-1,1),yInput);}
    IEnumerator Travel(string name,Func<bool> condition,Func<Vector2> input,float timeout=8f){
        float end=Time.time+timeout;
        while(!condition() && Time.time<end){p.SetTestInput(input());yield return new WaitForFixedUpdate();}
        ok=condition();Record(name,ok,Snapshot());
    }
    IEnumerator JumpTo(string name,float targetX,float platformTop){
        p.SetTestInput(Vector2.right,true);yield return new WaitForSeconds(.08f);
        yield return Travel(name,()=>p.Grounded && Mathf.Abs(p.Body.position.x-targetX)<.8f && p.Body.position.y>platformTop+.9f,()=>AimX(targetX),3f);
        if(ok){p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.15f);}
    }
    IEnumerator Start(){
        p=FindAnyObjectByType<TalaPlayer>();started=Time.time;report.startFrame=Time.frameCount;
        if(p==null){Record("player_exists",false,"No TalaPlayer");Finish();yield break;}
        p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.6f);
        bool atStart=Mathf.Abs(p.Body.position.x)<1 && p.Grounded && !p.InWater;
        Record("start_on_land",atStart,Snapshot());if(!atStart){Finish();yield break;}
        yield return Travel("run_to_first_jump",()=>p.Body.position.x>=3.8f,()=>Vector2.right);
        if(!ok){Finish();yield break;}
        yield return JumpTo("land_platform_1",7.1f,1.4f);if(!ok){Finish();yield break;}
        yield return Travel("second_jump_runup",()=>p.Body.position.x>=7.7f,()=>Vector2.right,2f);
        if(!ok){Finish();yield break;}
        yield return JumpTo("land_platform_2",11.1f,2.7f);if(!ok){Finish();yield break;}
        yield return Travel("run_to_dive",()=>p.Body.position.x>=11.8f,()=>Vector2.right,2f);
        if(!ok){Finish();yield break;}
        p.SetTestInput(Vector2.right,true);yield return new WaitForSeconds(.08f);
        yield return Travel("dive_and_transform",()=>p.InWater,()=>AimX(17f),5f);
        if(!ok){Finish();yield break;}int entryChanges=p.FormChangeCount;
        yield return Travel("deep_pool",()=>p.Body.position.y<=-7f,()=>new Vector2(Mathf.Clamp((17-p.Body.position.x)*.7f,-1,1),-1),5f);
        if(!ok){Finish();yield break;}
        yield return Travel("underwater_horizontal_passage",()=>p.Body.position.x>=37f,()=>new Vector2(1,Mathf.Clamp((-7-p.Body.position.y)*.6f,-1,1)),10f);
        if(!ok){Finish();yield break;}
        Record("water_seams_stable",p.InWater && p.FormChangeCount==entryChanges,Snapshot());
        yield return Travel("shaft_alignment",()=>Mathf.Abs(p.Body.position.x-38.9f)<.12f && Mathf.Abs(p.Body.linearVelocity.x)<.6f,()=>new Vector2(Mathf.Clamp((38.9f-p.Body.position.x)*.7f,-1,1),Mathf.Clamp((-7-p.Body.position.y)*.6f,-1,1)),4f);
        if(!ok){Finish();yield break;}
        yield return Travel("vertical_swim_and_breach",()=>!p.InWater && p.Body.position.y>.2f,()=>new Vector2(Mathf.Clamp((38.9f-p.Body.position.x)*.7f,-1,1),1),5f);
        if(!ok){Finish();yield break;}
        yield return Travel("return_to_land",()=>p.Grounded && !p.InWater && p.Body.position.x>40.4f,()=>AimX(42f),4f);
        if(!ok){Finish();yield break;}
        yield return Travel("reach_exit_door",()=>p.Body.position.x>=45.7f && p.Grounded && !p.InWater,()=>AimX(46f),4f);
        if(!ok){Finish();yield break;}
        p.SetTestInput(Vector2.zero);yield return new WaitForSeconds(.3f);
        Record("animator_recovered",!p.IsTransforming && p.AnimationState.StartsWith("Human.") && p.sprite.sprite!=null,Snapshot());
        Record("camera_followed_route",Camera.main!=null && Mathf.Abs(Camera.main.transform.position.x-p.Body.position.x)<3f,Camera.main?Camera.main.transform.position.ToString():"no camera");
        Finish();
    }
    void Finish(){finished=true;if(p!=null)p.ClearTestInput();report.endFrame=Time.frameCount;report.elapsedSeconds=Time.time-started;report.status=report.checks.TrueForAll(c=>c.passed)?"passed":"failed";Save();Debug.Log("SUNKEN_ROUTE_"+report.status.ToUpper()+": "+outputPath);}
    void OnDestroy(){if(p!=null)p.ClearTestInput();if(!finished && report.checks.Count>0){report.status="interrupted";Save();}}
}
}
#endif
