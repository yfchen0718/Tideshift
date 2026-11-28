using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift.Gameplay {
public sealed class ReservoirRoom:MonoBehaviour {
 public enum Stage {Low, ClosingInlet, Filling, High, Isolating, Draining, Empty}
 public Transform water,surface,receiver,receiverSurface,inletDoor,seaWall,pump,bridgeSwitch,fillStream,drainStream;
 public bool drainFromHighBank;
 public GameObject returnBridge; public DrainageSlice originalDrain;
 public float centerX=74.5f,width=13,bottom=-4,lowTop=0,highTop=6,emptyTop=-3.8f;
 public float receiverX=104,receiverWidth=20,receiverBottom=-14,receiverDepth=.5f;
 public float closeSeconds=1.2f,fillSeconds=6,drainSeconds=7,reach=2.8f;
 public string fillID="reservoir-filled-v1",bridgeID="reservoir-return-bridge-v1",completeID="reservoir-drained-v1",abilityID="tide-dash-unlocked";
 public Stage Phase {get;private set;} public float Top {get;private set;} public bool BridgeOpen {get;private set;}
 public bool Aligned=>Mathf.Abs(water.GetComponent<Collider2D>().bounds.max.y-Top)<.025f;
 TalaPlayer player;float clock;Vector3 inletStart,wallStart; Transform[] droplets;
 void Start(){player=FindAnyObjectByType<TalaPlayer>();inletStart=inletDoor.position;wallStart=seaWall.position;var progress=GameplayProgress.Instance;Phase=progress.IsGateOpen(completeID)?Stage.Empty:progress.IsGateOpen(fillID)?Stage.High:Stage.Low;BridgeOpen=drainFromHighBank?Phase==Stage.Empty:progress.IsGateOpen(bridgeID);Top=Phase==Stage.Empty?emptyTop:Phase==Stage.High?highTop:lowTop;
 droplets=new Transform[16];var sample=surface.GetComponent<SpriteRenderer>();for(int i=0;i<droplets.Length;i++){var o=new GameObject("Reservoir flow particle");o.transform.SetParent(transform);o.transform.localScale=new Vector3(.11f,.22f,1);var sr=o.AddComponent<SpriteRenderer>();sr.sprite=sample.sprite;sr.sharedMaterial=sample.sharedMaterial;sr.color=new Color(.65f,1,.95f);sr.sortingOrder=6;droplets[i]=o.transform;}Apply();}
 public bool NearPump => player && Vector2.Distance(player.Body.position, pump.position) <= reach;
 public bool CanUsePump => NearPump && GameplayProgress.Instance.IsGateOpen(abilityID)
     && ((Phase == Stage.Low && player.Body.position.x >= 69) || (Phase == Stage.High && BridgeOpen && !drainFromHighBank));
 public float bridgeReach = 2f;
 public bool CanUseBridge => Phase == Stage.High && !BridgeOpen && player
     && Vector2.Distance(player.Body.position, bridgeSwitch.position) <= bridgeReach
     && (!drainFromHighBank || (player.Grounded && !player.InWater));

 public bool UsePump()
 {
     if (!CanUsePump) return false;
     Phase = Phase == Stage.Low ? Stage.ClosingInlet : Stage.Isolating;
     clock = 0;
     return true;
 }

 public bool UseBridge()
 {
     if (!CanUseBridge) return false;
     if (drainFromHighBank)
     {
         Phase = Stage.Isolating;
         clock = 0;
         return true;
     }

     BridgeOpen = true;
     GameplayProgress.Instance.OpenGate(bridgeID);
     Apply();
     return true;
 }
 void Update(){var framing=originalDrain.GetComponent<DrainageRoomView>();bool here=player&&((player.Body.position.x>68&&player.Body.position.y>-10)||(player.Body.position.x>63&&player.Body.position.y>4));bool overviewDraining=(drainFromHighBank&&CanUseBridge)||Phase==Stage.Isolating||Phase==Stage.Draining||(drainFromHighBank&&Phase==Stage.Empty&&originalDrain.Phase!=3);framing.viewPosition=here?(overviewDraining?new Vector3(82,-2,-10):new Vector3(77,2,-10)):new Vector3(71,-6,-10);framing.viewSize=here?(overviewDraining?15.5f:10):12;if(!RoomInteractionGuide.Handles(this)&&Keyboard.current!=null&&Keyboard.current.eKey.wasPressedThisFrame){if(!UseBridge())UsePump();}
 if(droplets!=null)for(int i=0;i<droplets.Length;i++){bool filling=Phase==Stage.Filling;bool draining=Phase==Stage.Draining;droplets[i].gameObject.SetActive(filling||draining);float t=Mathf.Repeat(Time.time*.4f+i/16f,1);droplets[i].position=filling?Vector3.Lerp(new Vector3(85,6),new Vector3(75,Top+.1f),t):t<.3f?Vector3.Lerp(new Vector3(80,-3.8f),new Vector3(96,-3.8f),t/.3f):Vector3.Lerp(new Vector3(96,-3.8f),new Vector3(96,receiverSurface.position.y),(t-.3f)/.7f);}}
 void FixedUpdate(){clock+=Time.fixedDeltaTime;
 if(Phase==Stage.ClosingInlet){if(clock>=closeSeconds){Phase=Stage.Filling;clock=0;}}
 else if(Phase==Stage.Filling){Top=Mathf.Lerp(lowTop,highTop,Mathf.Clamp01(clock/fillSeconds));if(clock>=fillSeconds){Phase=Stage.High;GameplayProgress.Instance.OpenGate(fillID);}}
 else if(Phase==Stage.Isolating){if(clock>=closeSeconds){Phase=Stage.Draining;clock=0;}}
 else if(Phase==Stage.Draining){Top=Mathf.Lerp(highTop,emptyTop,Mathf.Clamp01(clock/drainSeconds));if(clock>=drainSeconds){Phase=Stage.Empty;GameplayProgress.Instance.OpenGate(completeID);}}
 if(drainFromHighBank && Phase>=Stage.Draining)
 {
     originalDrain.StartLinkedDrain();
     if(Phase==Stage.Empty) BridgeOpen=true;
 }
 Apply();}
 void Apply(){float h=Top-bottom;water.position=new Vector3(centerX,bottom+h/2);water.localScale=new Vector3(width,h,1);surface.position=new Vector3(centerX,Top);surface.localScale=new Vector3(width,.025f,1);
 float received=Phase>=Stage.Draining?(highTop-Top)*width/receiverWidth:0;receiver.position=new Vector3(receiverX,receiverBottom+(receiverDepth+received)/2);receiver.localScale=new Vector3(receiverWidth,receiverDepth+received,1);receiverSurface.position=new Vector3(receiverX,receiverBottom+receiverDepth+received);
 float closure=(Phase==Stage.Low||Phase==Stage.Empty)?0:Phase==Stage.ClosingInlet?Mathf.Clamp01(clock/closeSeconds):1;inletDoor.position=inletStart+Vector3.up*(4*closure);inletDoor.GetComponent<Collider2D>().enabled=closure>.01f;
 float isolated=Phase<Stage.Isolating?0:Phase==Stage.Isolating?Mathf.Clamp01(clock/closeSeconds):1;seaWall.position=wallStart+Vector3.up*(11*isolated);
 returnBridge.SetActive(BridgeOpen);fillStream.gameObject.SetActive(Phase==Stage.Filling);drainStream.gameObject.SetActive(Phase==Stage.Draining);}
 public string Instruction
 {
     get
     {
         if (Phase == Stage.Low && !GameplayProgress.Instance.IsGateOpen(abilityID))
             return "Bring three memories to the violet shrine to awaken Tide Dash.";

         switch (Phase)
         {
             case Stage.Low: return "Swim through the low inlet and use the pump.";
             case Stage.ClosingInlet: return "Closing the low inlet.";
             case Stage.Filling: return "Ride the rising water to the high bank.";
             case Stage.High:
                 if (drainFromHighBank) return "Get onto the high bank to operate the sea gate.";
                 return BridgeOpen ? "Cross the bridge and return to the pump." : "Swim up to the high bank to lower the bridge.";
             case Stage.Isolating: return "The sea gate is closing.";
             case Stage.Draining: return "Watch the water run down into the basins.";
             default:
                 if (!drainFromHighBank) return "Return left to the amber drain lever.";
                 return originalDrain.Phase == 3 ? "Cross left and drop through the lit opening." : "The lower opening is about to clear.";
         }
     }
 }
 void OnDrawGizmos(){Gizmos.color=Color.cyan;Gizmos.DrawWireCube(new Vector3(centerX,(bottom+highTop)/2),new Vector3(width,highTop-bottom));if(pump)Gizmos.DrawWireSphere(pump.position,reach);}
}
}
