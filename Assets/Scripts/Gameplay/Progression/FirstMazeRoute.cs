using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift.Gameplay {
// Scene-specific progression adapter; movement and drainage remain owned by their existing components.
public sealed class FirstMazeRoute:MonoBehaviour {
 public bool showStatus=true;
 [Header("Optional physical exit door")]
 public Collider2D exitBlocker;public Transform exitDoorLeaf;public float doorOpenSeconds=.8f,doorLift=3.2f;
 Vector3 doorClosedPosition;float doorProgress;
 public bool requireExitCrossing; public float exitCrossingOffset=1.4f;
 public bool ExitUnlocked{get;private set;}
 public bool DoorOpen=>ExitUnlocked&&(!exitBlocker||!exitBlocker.enabled);
 public DrainageSlice drain;public Transform tideSeal,exit;public Collider2D returnVine;public SpriteRenderer exitVisual;
 public float collectRadius=1,exitRadius=1.5f;public string sealID="maze01-tide-seal",completeID="maze01-cleared";
 public bool HasSeal=>GameplayProgress.Instance&&GameplayProgress.Instance.IsGateOpen(sealID);
 public bool HasAllMemories=>!memoryFlow || (memoryFlow.shellIDs!=null && memoryFlow.shellIDs.Length==3 && memoryFlow.Memories==memoryFlow.shellIDs.Length);
 public int MemoryCount=>memoryFlow?memoryFlow.Memories:3;
 public bool Completed{get;private set;} public bool ExitDenied{get;private set;}
 TalaPlayer player; RestoredMazeFlow memoryFlow;
 void Start(){returnVine.enabled=true;player=FindAnyObjectByType<TalaPlayer>();memoryFlow=FindAnyObjectByType<RestoredMazeFlow>();bool requirementsMet=HasSeal&&HasAllMemories;Completed=requirementsMet&&GameplayProgress.Instance.IsGateOpen(completeID);if(exitDoorLeaf)doorClosedPosition=exitDoorLeaf.localPosition;ExitUnlocked=requirementsMet&&(Completed||GameplayProgress.Instance.IsGateOpen(completeID+"-door"));doorProgress=ExitUnlocked?1:0;UpdateDoor();}
 // The return vine is also an escape from an early fall; only the seal/exit depend on drainage.
 void Update(){
  if(ExitUnlocked)doorProgress=Mathf.MoveTowards(doorProgress,1,Time.deltaTime/Mathf.Max(.1f,doorOpenSeconds));UpdateDoor();
  tideSeal.gameObject.SetActive(!HasSeal);exitVisual.color=HasSeal?new Color(.3f,1,.7f):new Color(.8f,.6f,.25f);
  if(requireExitCrossing&&DoorOpen&&!Completed&&player.Body.position.x>exit.position.x+exitCrossingOffset&&Mathf.Abs(player.Body.position.y-exit.position.y)<1.7f){Completed=true;GameplayProgress.Instance.OpenGate(completeID);}
  if(Keyboard.current!=null&&Keyboard.current.eKey.wasPressedThisFrame){TryCollect();TryExit();}
 }
 public bool TryCollect(){if(HasSeal||drain.Phase!=3||Vector2.Distance(player.Body.position,tideSeal.position)>collectRadius)return false;return GameplayProgress.Instance.OpenGate(sealID);}
 public bool TryExit(){if(Vector2.Distance(player.Body.position,exit.position)>exitRadius)return false;if(!HasSeal||!HasAllMemories){ExitDenied=true;return false;}ExitDenied=false;ExitUnlocked=true;GameplayProgress.Instance.OpenGate(completeID+"-door");if(!requireExitCrossing){Completed=true;GameplayProgress.Instance.OpenGate(completeID);}return true;}
 void UpdateDoor(){if(exitDoorLeaf)exitDoorLeaf.localPosition=doorClosedPosition+Vector3.up*(doorLift*Mathf.SmoothStep(0,1,doorProgress));if(exitBlocker)exitBlocker.enabled=doorProgress<1;}
 void OnGUI(){if(!showStatus||!player)return;string text=Completed?"TIDESHIFT — FIRST MAZE COMPLETE":HasSeal?"TIDE SEAL ACQUIRED — climb the west return vine, E at the high exit":drain.Phase==3?"LOWER MUD PASSAGE: go LEFT, jump over the urchin, take the cyan Tide Seal":"A/D MOVE   W/SPACE JUMP   WASD SWIM   E INTERACT / GRAB VINE";
  GUI.Box(new Rect(12,12,Screen.width-24,42),text);
  if(!HasSeal&&Vector2.Distance(player.Body.position,tideSeal.position)<collectRadius+1)GUI.Box(new Rect(12,60,Screen.width-24,45),"E — TAKE TIDE SEAL");
  if(Vector2.Distance(player.Body.position,exit.position)<exitRadius+1)GUI.Box(new Rect(12,60,Screen.width-24,45),!HasSeal?"EXIT LOCKED — Find the Tide Seal in the lower mud passage.":!HasAllMemories?$"EXIT LOCKED — Find all three memory shells ({MemoryCount}/3). Return to the coast and ruins.":"E — OPEN EXIT");
 }
 void OnDrawGizmos(){if(tideSeal){Gizmos.color=Color.cyan;Gizmos.DrawWireSphere(tideSeal.position,collectRadius);}if(exit){Gizmos.color=Color.yellow;Gizmos.DrawWireSphere(exit.position,exitRadius);}}
}
}
