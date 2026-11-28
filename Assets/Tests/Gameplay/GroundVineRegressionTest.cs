#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Tideshift.Gameplay {
// Targeted fixture: positions the player for edge cases; the full-route test covers traversal without teleporting.
public sealed class GroundVineRegressionTest:MonoBehaviour {
 [System.Serializable] public class Report {public string status="running";public bool usedTeleport=true;public List<string> passed=new List<string>(),failed=new List<string>();}
 public string outputPath;public Report report=new Report();TalaPlayer p;VineClimber vine;BoxCollider2D west;
 void Check(string name,bool ok){(ok?report.passed:report.failed).Add(name);File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));}
 IEnumerator Place(Vector2 position){vine.Release();p.SetTestInput(Vector2.zero);p.Body.position=position;p.Body.linearVelocity=Vector2.zero;yield return new WaitForSeconds(.4f);}
 IEnumerator Key(params Key[] keys){InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(keys));yield return null;yield return null;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());yield return null;}
 IEnumerator Start(){p=FindAnyObjectByType<TalaPlayer>();vine=p.GetComponent<VineClimber>();west=vine.vines.First(v=>v.name=="West return vine");
 yield return Place(new Vector2(53,-16.97f));yield return new WaitForSeconds(1);
 var cam=Camera.main;float floor=cam.WorldToViewportPoint(new Vector3(53,-18,0)).y;
 Check("lower_floor_visible_with_margin",floor>.1f&&floor<.5f);Check("lower_camera_follows",cam.GetComponent<TalaCamera>().enabled);
 yield return Place(new Vector2(-6,-16.97f));yield return Key(UnityEngine.InputSystem.Key.E);Check("E_grabs_one_unit_off_center",vine.Climbing);yield return new WaitForSeconds(.4f);Check("latched_to_vine_center",Mathf.Abs(p.Body.position.x+7)<.1f);
 vine.Release();yield return new WaitForSeconds(.4f);west.enabled=false;Check("disabled_vine_not_grabbable",!vine.RequestGrab());west.enabled=true;
 yield return Place(new Vector2(-5.65f,-16.97f));vine.RequestGrab();p.SetTestInput(Vector2.left);yield return new WaitForSeconds(.19f);p.SetTestInput(Vector2.zero);Check("early_grab_buffer_catches_approach",vine.Climbing);
 yield return Place(new Vector2(-6.05f,-16.97f));yield return Key(UnityEngine.InputSystem.Key.W);Check("W_alone_does_not_latch",!vine.Climbing);
 yield return Place(new Vector2(-7,7.4f));vine.RequestGrab();p.SetTestInput(Vector2.up);yield return new WaitForSeconds(1.3f);Check("upper_endpoint_holds",vine.Climbing&&p.Body.position.y<8.2f&&Mathf.Abs(p.Body.linearVelocity.y)<.2f);
 p.SetTestInput(Vector2.zero);yield return Key(UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space);yield return new WaitForFixedUpdate();Check("directional_leap_releases_right",!vine.Climbing&&p.Body.linearVelocity.x>3&&p.Body.linearVelocity.y>3);Check("reattach_cooldown",!vine.RequestGrab());
 yield return Place(new Vector2(-7,-16.97f));vine.RequestGrab();p.SetTestInput(Vector2.down);yield return new WaitForSeconds(1);Check("lower_endpoint_no_fall_or_jitter",vine.Climbing&&p.Body.position.y>-17.1f&&Mathf.Abs(p.Body.linearVelocity.y)<.2f);
 yield return Key(UnityEngine.InputSystem.Key.E);Check("E_releases",!vine.Climbing);yield return new WaitForSeconds(.1f);Check("gravity_restored",p.Body.gravityScale>0);
 yield return Place(new Vector2(51,-1));Check("water_rejects_vine_grab",p.InWater&&!vine.RequestGrab());
 yield return Place(new Vector2(53,-16.97f));yield return new WaitForSeconds(1);p.ClearTestInput();report.status=report.failed.Count==0?"passed":"failed";File.WriteAllText(outputPath,JsonUtility.ToJson(report,true));
 }
}
}
#endif
