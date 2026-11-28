using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift {
[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public sealed class TalaPlayer : MonoBehaviour {
    [Header("Land")]
    public float moveSpeed=5.5f, acceleration=45, airAcceleration=24, jumpHeight=2.8f;
    public float landGravity=3, coyoteTime=.12f, jumpBuffer=.14f;
    [Header("Water")]
    public float swimSpeed=4.5f, swimAcceleration=20, waterGravity=0, waterDamping=2;
    [Tooltip("Braking rate when swim input is released; lower than acceleration for a short controllable glide.")]
    public float swimDeceleration=12;
    public float surfaceHysteresis=.22f, formCooldown=.3f, breachHeight=1.6f;
    [Tooltip("Raw full clips contain baked water lines. Enable only for review.")]
    public bool useFullTransformAnimations=false;
    public float fullTransformDuration=1.1f;
    [Header("Scene safety bounds")]
    public float respawnBelowY=-12, maxAbsX=48;
    [Header("References")]
    public Animator animator;
    public SpriteRenderer sprite;
    public LayerMask groundMask=1;
    public bool InWater {get;private set;}
    public bool Grounded {get;private set;}
    public bool FacingRight {get;private set;}=true;
    public string AnimationState {get;private set;}="";
    public int FormChangeCount {get;private set;}
    public Rigidbody2D Body {get;private set;}
    public Vector2 MoveInput {get;private set;}
    public bool IsTransforming => Time.time<transitionUntil;
    public event System.Action UnderwaterDashRequested;
    // Optional scene adapters add environmental motion without changing base locomotion.
    public event System.Func<Vector2,Vector2> ControlVelocityFilter;
    public event System.Action AfterControlVelocity;
    public event System.Action Respawned;
    CapsuleCollider2D capsule;
    readonly HashSet<TalaWater> waters=new HashSet<TalaWater>();
    readonly RaycastHit2D[] hits=new RaycastHit2D[8];
    float lastGrounded=-100, jumpQueued=-100, jumpStarted=-100, landUntil, transitionUntil, nextFormChange;
    string transitionState;
    Vector2 spawn;
    bool testInput, testJump;
    Vector2 testMove;
    void Awake(){Body=GetComponent<Rigidbody2D>(); capsule=GetComponent<CapsuleCollider2D>();spawn=Body.position;Body.freezeRotation=true;}
    void Update(){
        var k=Keyboard.current;
        MoveInput=testInput?testMove:(k==null?Vector2.zero:new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0)));
        MoveInput=InWater?Vector2.ClampMagnitude(MoveInput,1):new Vector2(Mathf.Clamp(MoveInput.x,-1,1),Mathf.Clamp(MoveInput.y,-1,1));
        if(testJump || (!testInput && k!=null && (k.spaceKey.wasPressedThisFrame || (!InWater && k.wKey.wasPressedThisFrame))))jumpQueued=Time.time;
        testJump=false;
        if(!testInput && k!=null && k.leftShiftKey.wasPressedThisFrame && InWater)UnderwaterDashRequested?.Invoke();
        if(!testInput && k!=null && k.rKey.wasPressedThisFrame)Respawn();
        if(Mathf.Abs(MoveInput.x)>.01f)FacingRight=MoveInput.x>0;
        UpdateAnimation();
    }
    void FixedUpdate(){
        UpdateWater();
        bool wasGrounded=Grounded;
        var filter=new ContactFilter2D();filter.SetLayerMask(groundMask);filter.useTriggers=false;
        Grounded=false;
        if(!InWater && Body.linearVelocity.y<=.5f){
            int count=capsule.Cast(Vector2.down,filter,hits,.075f);
            for(int i=0;i<count;i++)if(hits[i].normal.y>.6f){Grounded=true;break;}
        }
        if(Grounded){lastGrounded=Time.time;if(!wasGrounded && Time.time-jumpStarted>.15f)landUntil=Time.time+.16f;}
        var v=Body.linearVelocity;
        if(ControlVelocityFilter!=null)foreach(System.Func<Vector2,Vector2> filterVelocity in ControlVelocityFilter.GetInvocationList())v=filterVelocity(v);
        Body.gravityScale=InWater?waterGravity:landGravity;
        Body.linearDamping=InWater?waterDamping:0;
        if(InWater){
            float swimRate=MoveInput.sqrMagnitude>.001f?swimAcceleration:swimDeceleration;
            v=Vector2.MoveTowards(v,Vector2.ClampMagnitude(MoveInput,1)*swimSpeed,swimRate*Time.fixedDeltaTime);
            jumpQueued=-100;
        }else{
            v.x=Mathf.MoveTowards(v.x,MoveInput.x*moveSpeed,(Grounded?acceleration:airAcceleration)*Time.fixedDeltaTime);
            if(Time.time-jumpQueued<=jumpBuffer && Time.time-lastGrounded<=coyoteTime && Time.time-jumpStarted>.12f){
                v.y=Mathf.Sqrt(2*Mathf.Abs(Physics2D.gravity.y*landGravity)*jumpHeight);
                jumpQueued=lastGrounded=-100;jumpStarted=Time.time;Grounded=false;landUntil=0;
            }
        }
        Body.linearVelocity=v;
        AfterControlVelocity?.Invoke();
        if(Body.position.y<respawnBelowY || Mathf.Abs(Body.position.x)>maxAbsX)Respawn();
    }
    void UpdateWater(){
        if(Time.time<nextFormChange)return;
        bool wet=false;
        foreach(var w in waters)if(w!=null && w.Contains(Body.position,InWater?surfaceHysteresis:-surfaceHysteresis)){wet=true;break;}
        if(wet==InWater)return;
        bool full=useFullTransformAnimations && (wet?Body.linearVelocity.y< -3:Body.linearVelocity.y>2);
        if(!wet && MoveInput.y>.3f && Body.linearVelocity.y>1f){var exitVelocity=Body.linearVelocity;exitVelocity.y=Mathf.Max(exitVelocity.y,Mathf.Sqrt(2*Mathf.Abs(Physics2D.gravity.y*landGravity)*breachHeight));Body.linearVelocity=exitVelocity;}
        InWater=wet;FormChangeCount++;nextFormChange=Time.time+formCooldown;
        capsule.direction=wet?CapsuleDirection2D.Horizontal:CapsuleDirection2D.Vertical;
        capsule.size=wet?new Vector2(1.6f,.85f):new Vector2(.65f,2.05f);
        transitionState=wet?(full?"Human_To_Mermaid":"ToMermaidShort"):(full?"Mermaid_To_Human":"ToHumanShort");
        transitionUntil=Time.time+(full?fullTransformDuration:.18f);
        landUntil=0;Grounded=false;
    }
    void UpdateAnimation(){
        if(animator==null)return;
        string state;
        if(IsTransforming)state="Transformation."+transitionState;
        else if(InWater)state="Mermaid."+((MoveInput.sqrMagnitude>.01f || Body.linearVelocity.sqrMagnitude>.0625f)?"Mermaid_Swim":"Mermaid_Idle");
        else if(Time.time-jumpStarted<.09f)state="Human.JumpStart";
        else if(!Grounded)state="Human."+(Body.linearVelocity.y>.8f?"JumpRise":Body.linearVelocity.y<-.8f?"Fall":"JumpApex");
        else if(Time.time<landUntil)state="Human.Land";
        else state="Human."+(Mathf.Abs(Body.linearVelocity.x)>.15f?"Human_Run":"Human_Idle");
        animator.speed=(state=="Transformation.Human_To_Mermaid" || state=="Transformation.Mermaid_To_Human")?1.1f/Mathf.Max(.1f,fullTransformDuration):1f;
        if(state!=AnimationState){AnimationState=state;animator.Play("Base Layer."+state,0,0);}
        animator.SetFloat("Speed",Body.linearVelocity.magnitude);animator.SetFloat("VerticalSpeed",Body.linearVelocity.y);
        animator.SetBool("Grounded",Grounded);animator.SetBool("InWater",InWater);
    }
    void OnTriggerEnter2D(Collider2D other){var w=other.GetComponent<TalaWater>();if(w!=null)waters.Add(w);}
    void OnTriggerStay2D(Collider2D other){var w=other.GetComponent<TalaWater>();if(w!=null)waters.Add(w);}
    void OnTriggerExit2D(Collider2D other){var w=other.GetComponent<TalaWater>();if(w!=null)waters.Remove(w);}
    public void SetRespawnPosition(Vector2 position){spawn=position;}
    public void Respawn(){Grounded=false;jumpStarted=-100;landUntil=0;FacingRight=true;Body.position=spawn;Body.linearVelocity=Vector2.zero;waters.Clear();InWater=false;nextFormChange=0;transitionUntil=0;lastGrounded=jumpQueued=-100;capsule.direction=CapsuleDirection2D.Vertical;capsule.size=new Vector2(.65f,2.05f);Respawned?.Invoke();}
    // Automation supplies intent to exactly the same movement/physics path as the keyboard.
    public void SetTestInput(Vector2 move,bool jump=false){testInput=true;testMove=move;testJump|=jump;}
    public void ClearTestInput(){testInput=false;testMove=Vector2.zero;}
}
}
