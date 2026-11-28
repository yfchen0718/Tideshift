using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift.Gameplay {
public sealed class VineClimber : MonoBehaviour {
 public enum GripState { Detached, Holding, ClimbingUp, ClimbingDown }
 public float climbSpeed=3, jumpAwaySpeed=4.5f, jumpUpSpeed=8, reattachDelay=.3f;
 [Header("Grab forgiveness (world units)")]
 public float grabReach=1.1f, verticalMargin=.2f, grabBuffer=.2f, leapSteerGrace=.16f;
 public BoxCollider2D[] vines;
 public GripState State {get;private set;}
 public bool Climbing=>State!=GripState.Detached;
 public BoxCollider2D CurrentVine=>current;
 public event System.Action<BoxCollider2D, float> PushedOff;
 public bool CanGrab=>p&&!p.InWater&&Time.time>=nextGrab&&FindNearest()!=null;
 TalaPlayer p;Collider2D bodyCollider;BoxCollider2D current;
 RigidbodyConstraints2D priorConstraints;bool ownsConstraint;
 SpriteRenderer heldVisual;Color priorColor;GUIStyle statusStyle;
 readonly RaycastHit2D[] grabHits=new RaycastHit2D[8];
 float nextGrab,grabUntil=-1,leapUntil,leapDirection;
 void Awake(){p=GetComponent<TalaPlayer>();bodyCollider=GetComponent<Collider2D>();}
 void OnEnable(){p.AfterControlVelocity+=Apply;p.Respawned+=Release;}
 void OnDisable(){p.AfterControlVelocity-=Apply;p.Respawned-=Release;Release();}
 void Update(){var k=Keyboard.current;if(k==null)return;
  // E explicitly enters/exits the latched state. W remains normal jumping until latched.
  if(k.eKey.wasPressedThisFrame)Toggle();
  if(Climbing&&k.spaceKey.wasPressedThisFrame)Leap((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0));
 }
 bool Usable(BoxCollider2D v)=>v&&v.enabled&&v.gameObject.activeInHierarchy;
 bool VerticalOverlap(BoxCollider2D v){var b=bodyCollider.bounds;return b.max.y>=v.bounds.min.y-verticalMargin&&b.min.y<=v.bounds.max.y+verticalMargin;}
 BoxCollider2D FindNearest(){BoxCollider2D nearest=null;float distance=grabReach;if(vines==null)return null;foreach(var v in vines){if(!Usable(v)||!VerticalOverlap(v))continue;float dx=Mathf.Abs(v.bounds.center.x-p.Body.position.x);if(dx<=distance){distance=dx;nearest=v;}}return nearest;}
 public bool RequestGrab(){if(Climbing)return true;if(Time.time<nextGrab||p.InWater)return false;grabUntil=Time.time+grabBuffer;return TryAttach();}
 bool TryAttach(){
  var candidate=FindNearest();if(!candidate||Time.time<nextGrab||p.InWater)return false;
  float dx=candidate.bounds.center.x-p.Body.position.x;
  // Only snap through clear space; preserve terrain collision instead of pulling through a wall.
  if(Mathf.Abs(dx)>.001f){var filter=new ContactFilter2D();filter.SetLayerMask(p.groundMask);filter.useTriggers=false;
   int count=bodyCollider.Cast(new Vector2(Mathf.Sign(dx),0),filter,grabHits,Mathf.Abs(dx));
   for(int i=0;i<count;i++)if(grabHits[i].distance<Mathf.Abs(dx)-.01f&&Mathf.Abs(grabHits[i].normal.x)>.5f)return false;
  }
  current=candidate;State=GripState.Holding;grabUntil=-1;leapUntil=0;
  priorConstraints=p.Body.constraints;ownsConstraint=true;
  p.Body.position=new Vector2(candidate.bounds.center.x,p.Body.position.y);
  p.Body.constraints=priorConstraints|RigidbodyConstraints2D.FreezePositionX;
  p.Body.linearVelocity=Vector2.zero;p.Body.gravityScale=0;
  heldVisual=current.GetComponent<SpriteRenderer>();if(heldVisual){priorColor=heldVisual.color;heldVisual.color=new Color(.45f,1,.8f);}
  return true;
 }
 public bool Toggle(){if(Climbing){Release();return true;}return RequestGrab();}
 public void Leap(float direction){if(!Climbing)return;leapDirection=Mathf.Abs(direction)>.1f?Mathf.Sign(direction):(p.FacingRight?1:-1);var previousVine=current;Release();PushedOff?.Invoke(previousVine,leapDirection);leapUntil=Time.time+leapSteerGrace;p.Body.linearVelocity=new Vector2(leapDirection*jumpAwaySpeed,jumpUpSpeed);}
 public void Release(){
  if(heldVisual)heldVisual.color=priorColor;heldVisual=null;
  if(ownsConstraint&&p&&p.Body){p.Body.constraints=priorConstraints;p.Body.gravityScale=p.InWater?p.waterGravity:p.landGravity;}ownsConstraint=false;
  State=GripState.Detached;current=null;grabUntil=-1;leapUntil=0;nextGrab=Time.time+reattachDelay;
 }
 void Apply(){
  if(!Climbing&&Time.time<=grabUntil)TryAttach();
  if(!Climbing){if(Time.time<leapUntil&&Mathf.Abs(p.MoveInput.x)<.1f){var v=p.Body.linearVelocity;v.x=leapDirection*jumpAwaySpeed;p.Body.linearVelocity=v;}return;}
  // Once latched, releasing the keys or brushing the edge cannot detach the player.
  if(p.InWater||!Usable(current)){Release();return;}
  float input=p.MoveInput.y;
  State=input>.1f?GripState.ClimbingUp:input<-.1f?GripState.ClimbingDown:GripState.Holding;
  float half=bodyCollider.bounds.extents.y;
  float min=current.bounds.min.y-half+.15f,max=current.bounds.max.y+half-.15f;
  float y=Mathf.Clamp(input*climbSpeed,(min-p.Body.position.y)/Time.fixedDeltaTime,(max-p.Body.position.y)/Time.fixedDeltaTime);
  p.Body.gravityScale=0;p.Body.linearDamping=0;p.Body.linearVelocity=new Vector2(0,y);
 }
 void OnGUI(){
  if(!p||(!Climbing&&!CanGrab))return;
  if(statusStyle==null)statusStyle=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true};
  statusStyle.fontSize=Mathf.Clamp(Mathf.RoundToInt(Screen.height/36f),16,32);
  var color=GUI.color;var matrix=GUI.matrix;GUI.matrix=Matrix4x4.identity;statusStyle.normal.textColor=Climbing?new Color(.55f,1,.8f):Color.white;
  string text=Climbing?"VINE LOCKED — release W/S to HOLD\nW/S CLIMB  |  A/D+SPACE LEAP  |  E RELEASE":"E: GRAB AND LOCK TO VINE";
  float width=Mathf.Min(Screen.width-32,850);float height=Mathf.Max(90,statusStyle.CalcHeight(new GUIContent(text),width)+16);var rect=new Rect((Screen.width-width)/2,Screen.height-height-60,width,height);GUI.color=new Color(.02f,.06f,.09f,.95f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=Color.white;GUI.Label(rect,text,statusStyle);GUI.color=color;GUI.matrix=matrix;
 }
 void OnDrawGizmosSelected(){if(vines==null)return;Gizmos.color=new Color(.3f,1,.4f,.7f);foreach(var v in vines)if(v)Gizmos.DrawWireCube(v.bounds.center,new Vector3(grabReach*2,v.bounds.size.y+verticalMargin*2,.1f));}
}
}
