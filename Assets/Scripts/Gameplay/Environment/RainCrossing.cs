using UnityEngine;
namespace Tideshift.Gameplay {
// A local encounter: each visible curtain is the same moving BoxCollider used by TalaWater.
[DefaultExecutionOrder(-100)]
public sealed class RainCrossing : MonoBehaviour {
 public Rigidbody2D leftCloud,rightCloud;
 public BoxCollider2D leftRain,rightRain,leftTop,rightTop;
 public SpriteRenderer leftWaterVisual,rightWaterVisual;
 public TextMesh connectionLabel;
 public Transform[] rainStreaks;
 public float leftCenter=26,rightCenter=35.5f,travel=1.8f;
 public float separatedSeconds=3,approachSeconds=4,connectedSeconds=6,departSeconds=4;
 public bool waitForFirstSwimmer;
 public float firstApproachSeconds=2.5f,firstConnectedSeconds=9f;
 public float recoveryY=-4.8f;
 public Vector2 recoveryX=new Vector2(18,43);
 public GameplayCheckpoint retryCheckpoint;
 public bool Connected=>leftRain.bounds.max.x>=rightRain.bounds.min.x+.02f;
 public bool SeparatingSoon {get;private set;}
 public float Gap=>rightRain.bounds.min.x-leftRain.bounds.max.x;
 public Vector2 LeftVelocity {get;private set;}
 public Vector2 RightVelocity {get;private set;}
 public int SafeRetries {get;private set;}
 public bool Retrying=>Time.time<retryNoticeUntil;
 public bool Active {get;private set;}
 float elapsed,retryNoticeUntil;
 bool firstSwimmer, firstCycleFinished;
 TalaPlayer player;
 void Start(){player=FindAnyObjectByType<TalaPlayer>();}
 void FixedUpdate(){
  if(!player)return;
  if(player.Body.position.x>16&&player.Body.position.x<45&&player.Body.position.y> -8)Active=true;
  if(waitForFirstSwimmer && player.InWater && leftRain.OverlapPoint(player.Body.position))
   firstSwimmer=true;
  bool first=waitForFirstSwimmer&&!firstCycleFinished;
  if(Active && (!first || firstSwimmer))elapsed+=Time.fixedDeltaTime;
  float a=Mathf.Max(.1f,separatedSeconds),b=Mathf.Max(.1f,first?firstApproachSeconds:approachSeconds),c=Mathf.Max(2,first?firstConnectedSeconds:connectedSeconds),d=Mathf.Max(.1f,departSeconds);
  float t=Mathf.Repeat(elapsed,a+b+c+d),blend;
  if(first&&elapsed>=a+b+c+d){firstCycleFinished=true;elapsed=0;}

  if(t<a)blend=0;else if(t<a+b)blend=Mathf.SmoothStep(0,1,(t-a)/b);else if(t<a+b+c)blend=1;else blend=1-Mathf.SmoothStep(0,1,(t-a-b-c)/d);
  SeparatingSoon=t>a+b+c-1.5f;
  var l=new Vector2(leftCenter+Mathf.Lerp(-travel,travel,blend),0);
  var r=new Vector2(rightCenter-Mathf.Lerp(-travel,travel,blend),0);
  LeftVelocity=(l-leftCloud.position)/Time.fixedDeltaTime;RightVelocity=(r-rightCloud.position)/Time.fixedDeltaTime;
  leftCloud.MovePosition(l);rightCloud.MovePosition(r);
  if(player.Body.position.x>recoveryX.x&&player.Body.position.x<recoveryX.y&&player.Body.position.y<recoveryY&&player.Body.position.y> -8){
   player.GetComponent<TalaGameplayAdapter>().SetCheckpoint(retryCheckpoint);
   player.Respawn();SafeRetries++;retryNoticeUntil=Time.time+2;
  }
 }
 void Update(){
  bool joined=Connected;
  connectionLabel.text=joined?(SeparatingSoon?"SEPARATING SOON  /  REACH A CLOUD":"CONNECTED  >  SWIM ACROSS"):"WAIT  /  RAIN CURTAINS APART";
  connectionLabel.color=joined&&!SeparatingSoon?new Color(.55f,1,.8f):new Color(1,.78f,.38f);
  var color=joined?new Color(.12f,.65f,.66f,.42f):new Color(.17f,.51f,.62f,.32f);
  leftWaterVisual.color=color;rightWaterVisual.color=color;
  for(int i=0;i<rainStreaks.Length;i++){var p=rainStreaks[i].localPosition;p.y=6.15f-Mathf.Repeat(Time.time*2.2f+i*.71f,9.7f);rainStreaks[i].localPosition=p;}
 }
 void OnDrawGizmos(){if(!leftRain||!rightRain)return;Gizmos.color=Connected?Color.green:Color.yellow;Gizmos.DrawWireCube(leftRain.bounds.center,leftRain.bounds.size);Gizmos.DrawWireCube(rightRain.bounds.center,rightRain.bounds.size);}
}
}
