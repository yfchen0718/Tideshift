using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift.Gameplay {
public sealed class DrainageSlice:MonoBehaviour {
 public bool showStatus=true;
 public bool linkedFromHighBank;
 public Transform isolationWall,upperWater,lowerWater,stream,surface,lowerSurface;
 public Collider2D shaftCover; public Vector2 switchPosition=new Vector2(57,-1);
 public float isolationSeconds=2,drainSeconds=7,upperBottom=-4,upperStart=0,upperEnd=-3.8f,upperWidth=14,lowerWidth=20,lowerBottom=-16;
 public float lowerCenterX=82,lowerInitialDepth=1;
 public string prerequisiteID="";
 public bool PrerequisiteMet=>string.IsNullOrEmpty(prerequisiteID)||(GameplayProgress.Instance&&GameplayProgress.Instance.IsGateOpen(prerequisiteID));
 public string savedID="drain-slice-complete-v1";public int Phase {get;private set;} public float Progress {get;private set;} float clock;
 TalaPlayer player;Vector3 wallStart; TalaCamera follow; float restoreAt; bool framing; Transform[] drops;public float switchReach=1.8f;public bool CanUse=>!linkedFromHighBank && Phase==0 && PrerequisiteMet && player && Vector2.Distance(player.Body.position,switchPosition)<=switchReach;
 void Start(){player=FindAnyObjectByType<TalaPlayer>();wallStart=isolationWall.position;follow=Camera.main ? Camera.main.GetComponent<TalaCamera>() : null;
 drops=new Transform[12];var sample=surface.GetComponent<SpriteRenderer>();for(int i=0;i<drops.Length;i++){var o=new GameObject("Drain flow bead");o.transform.SetParent(stream);o.transform.localScale=new Vector3(.12f,.25f,1);var sr=o.AddComponent<SpriteRenderer>();sr.sprite=sample.sprite;sr.sharedMaterial=sample.sharedMaterial;sr.color=Color.white;sr.sortingOrder=5;drops[i]=o.transform;}if(GameplayProgress.Instance.IsGateOpen(savedID)){Phase=3;Progress=1;Apply();}else Apply();}
 public void StartLinkedDrain()
 {
     if (!linkedFromHighBank || Phase != 0) return;
     Phase = 1;
     clock = 0;
 }
 public bool Activate(){if(!CanUse)return false;Phase=1;clock=0;framing=true;return true;}
 void Update(){if(framing&&Phase==3&&Time.time>restoreAt){framing=false;}if(drops!=null)for(int i=0;i<drops.Length;i++){float t=Mathf.Repeat(Time.time*.25f+i/(float)drops.Length,1);drops[i].position=t<.3f?Vector3.Lerp(new Vector3(66,-3.8f),new Vector3(72,-3.8f),t/.3f):Vector3.Lerp(new Vector3(72,-3.8f),new Vector3(72,-15), (t-.3f)/.7f);}if(!RoomInteractionGuide.Handles(this)&&Keyboard.current!=null&&Keyboard.current.eKey.wasPressedThisFrame)Activate();}
 void FixedUpdate(){if(Phase==1){clock+=Time.fixedDeltaTime;isolationWall.position=wallStart+Vector3.up*(5*Mathf.Clamp01(clock/isolationSeconds));if(clock>=isolationSeconds){Phase=2;clock=0;}}else if(Phase==2){clock+=Time.fixedDeltaTime;Progress=Mathf.Clamp01(clock/drainSeconds);if(Progress>=1){Phase=3;restoreAt=Time.time+1.5f;GameplayProgress.Instance.OpenGate(savedID);}}Apply();}
 void Apply(){if(Phase>=2)isolationWall.position=wallStart+Vector3.up*5;
 float top=Mathf.Lerp(upperStart,upperEnd,Progress),height=top-upperBottom;
 upperWater.position=new Vector3(61,upperBottom+height/2,0);upperWater.localScale=new Vector3(upperWidth,height,1);surface.position=new Vector3(61,top,0);
 float rise=(upperStart-top)*upperWidth/lowerWidth;lowerWater.position=new Vector3(lowerCenterX,lowerBottom+(lowerInitialDepth+rise)/2,0);lowerWater.localScale=new Vector3(lowerWidth,lowerInitialDepth+rise,1);lowerSurface.position=new Vector3(lowerCenterX,lowerBottom+lowerInitialDepth+rise,0);
 shaftCover.enabled=Phase!=3;shaftCover.GetComponent<SpriteRenderer>().enabled=Phase!=3;
 stream.gameObject.SetActive(Phase==2);}
 void LateUpdate()
 {
     if(framing && follow && player && !player.InWater && player.Body.position.y >= -10)
         follow.FrameOverview(new Vector2(71,-6),12,.22f);
 }
 void OnGUI(){if(!showStatus)return;GUI.Box(new Rect(12,180,520,80),Phase==0?"DRAINAGE: Return through water to the amber switch. E: isolate + drain":Phase==1?"1 / ISOLATING SEA — wall rising":Phase==2?"2 / DRAINING — follow the outlet to the lower basin":"3 / SHAFT OPEN — E grab/release vine, W/S climb, SPACE leap");if(CanUse)GUI.Label(new Rect(22,225,480,24),"E  CLOSE SEA INLET, THEN DRAIN");}
 void OnDrawGizmos(){Gizmos.color=Color.yellow;Gizmos.DrawWireSphere(switchPosition,switchReach);}
}
}
