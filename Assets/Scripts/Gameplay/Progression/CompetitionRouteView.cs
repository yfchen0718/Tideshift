using UnityEngine;
namespace Tideshift.Gameplay {
// Scene-only guidance. Progress, physics and input remain in the existing components.
public sealed class CompetitionRouteView : MonoBehaviour {
 public bool quietDrainageSample;
 public FirstMazeRoute route; public Transform downMarker, sealPedestal; public RainCrossing rain; public ReservoirRoom reservoir; public DirectionalWind directionalWind;
 TalaPlayer player; GUIStyle title,body,small; string lastHint; float hintUntil;
 void Start(){player=FindAnyObjectByType<TalaPlayer>();}
 void Update(){
  if(downMarker)downMarker.gameObject.SetActive(route.drain.Phase==3);
  if(sealPedestal){var s=sealPedestal.GetComponent<SpriteRenderer>();s.color=route.HasSeal?new Color(.25f,.65f,.5f):new Color(.25f,.75f,.8f);}

 }
 void Styles(){if(title==null){title=new GUIStyle(GUI.skin.label);body=new GUIStyle(GUI.skin.label);small=new GUIStyle(GUI.skin.label);}title.fontSize=23;title.fontStyle=FontStyle.Bold;body.fontSize=19;body.wordWrap=true;small.fontSize=15;small.wordWrap=true;title.normal.textColor=new Color(.94f,.9f,.7f);body.normal.textColor=new Color(.87f,.96f,.93f);small.normal.textColor=new Color(.65f,.81f,.8f);}
 void Panel(Rect r){GUI.color=new Color(.025f,.09f,.12f,.95f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
 void OnGUI(){if(!player||!route)return;Styles();var matrix=GUI.matrix;var color=GUI.color;GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1280f,Screen.height/720f,1));
  var pos=player.Body.position;var d=route.drain;string chapter,goal;
  if(pos.x< -5&&pos.y<6){chapter="05 / RETURN SHAFT";goal="E grip. W/S climb, then A/D + SPACE onto the next landing. The seal extends the shortcut vine.";}
  else if(pos.y< -12){chapter="04 / LOWER MUD PASSAGE";goal=route.HasSeal?"Seal acquired. Follow LEFT to the return vine, then climb to the high gate.":"Go LEFT. Jump over the urchin; press E beside the cyan Tide Seal.";}

  else if(pos.y>5.5f&&pos.x<4){chapter="06 / HIGH GATE";goal=route.ExitUnlocked?"Walk RIGHT through the open gate to finish.":!route.HasSeal?"Tide Seal missing: return LEFT down the vine, then go RIGHT along the mud passage.":!route.HasAllMemories?$"Find all three memory shells ({route.MemoryCount}/3). Return through the coast and ruins.":(Vector2.Distance(pos,route.exit.position)<route.exitRadius?"Press E to raise the gate.":"Walk RIGHT to the amber gate, then press E.");}
  else if(reservoir&&pos.x>54&&pos.y>-10&&(route.drain.Phase==0||(reservoir.drainFromHighBank&&pos.x>66))){chapter="03 / TIDAL RESERVOIR";goal=RoomInteractionGuide.Handles(d)&&!GameplayProgress.Instance.IsGateOpen(reservoir.abilityID)?"Follow the memory markers. Bring all three to the violet Tide Dash shrine.":reservoir.Instruction;}
  else if(pos.x>49){chapter="03 / DRAINAGE ROOM";goal=d.Phase==0?(d.PrerequisiteMet?"Return to the AMBER lever. E isolates the sea, then drains the room.":"Find the three memories: land platforms, east rain bank, sea floor. E at the echo tablet beside the lever."):d.Phase==1?"1 / ISOLATING THE SEA — upper water level held.":d.Phase==2?"2 / DRAINING — water follows the outlet into the lower receiving basin.":"3 / PASSAGE EXPOSED — drop DOWN into the receiving canal. Swim LEFT to the mud shore.";}
  else if(pos.x>17&&pos.x<44&&rain){chapter="02 / RAIN CROSSING";goal=rain.Retrying?"Safe retry. Wait on this bank, then jump onto the first cloud.":rain.Connected?(rain.SeparatingSoon?"The curtains will separate soon. Stay inside a curtain or on its cloud.":"The rain is CONNECTED. S drops from a cloud; WASD swims through the joined water."):"Wait for the two rain curtains to JOIN. Cloud tops are solid; S drops into the swimmable rain.";}
  else if(pos.x>=44){chapter="03 / DIVE TO DRAINAGE ROOM";goal="Dive below the coast: find the third memory and bubble lift. Then follow the upper water gallery.";}
  else {chapter="01 / COAST + WIND";goal=directionalWind?(directionalWind.Forward?"Wind EAST. Jump from the second platform across the gap toward the rain bank.":"Climb the short platforms. E at the brass lever reverses the headwind; then jump across the gap."):"Jump along the raised platforms. The wind helps lift you.";}
  if(route.Completed){chapter="COMPLETE";goal=route.DoorOpen?"The high gate is open. The route is complete.":"The Tide Seal is raising the gate...";}
  string hintKey = chapter + "/" + (chapter.Contains("RESERVOIR") ? reservoir.Phase.ToString() : chapter.Contains("DRAINAGE") ? d.Phase.ToString() : "");
  if(lastHint!=hintKey){lastHint=hintKey;hintUntil=Time.unscaledTime+4.5f;}
  bool inSample=quietDrainageSample&&pos.x>57&&pos.x<97&&pos.y>-13&&pos.y<11;
  bool showHint=Time.unscaledTime<hintUntil&&!inSample;
  string caption = "TIDESHIFT  /  " + chapter;
  float titleWidth=title.CalcSize(new GUIContent(caption)).x+32;
  if(CompetitionPresentation.DebugLabels){Panel(new Rect(20,18,showHint?1120:titleWidth,showHint?69:36));GUI.Label(new Rect(36,19,titleWidth,32),caption,title);if(showHint)GUI.Label(new Rect(36,51,1060,32),goal,body);Panel(new Rect(1135,18,125,36));GUI.Label(new Rect(1150,22,105,28),"SEAL "+(route.HasSeal?"1 / 1":"0 / 1"),small);if(!player.GetComponent<VineClimber>().Climbing){Panel(new Rect(20,672,1240,32));GUI.Label(new Rect(36,677,1200,26),"A / D MOVE     W / SPACE JUMP     WASD SWIM     E INTERACT / GRIP     R CHECKPOINT",small);}}
  if(d.CanUse&&!RoomInteractionGuide.Handles(d)){Panel(new Rect(430,560,420,42));GUI.Label(new Rect(450,568,400,30),"E  /  ISOLATE SEA + DRAIN ROOM",body);}
  if(!route.HasSeal&&Vector2.Distance(pos,route.tideSeal.position)<route.collectRadius+1){Panel(new Rect(470,555,340,44));GUI.Label(new Rect(490,565,300,30),"E  /  TAKE TIDE SEAL",title);}
  if(!route.ExitUnlocked&&Vector2.Distance(pos,route.exit.position)<route.exitRadius+1){string gateHint=!route.HasSeal?"LOCKED / FIND THE TIDE SEAL":!route.HasAllMemories?$"LOCKED / MEMORY SHELLS {route.MemoryCount}/3 — RETURN TO FIND THEM":"E  /  OPEN HIGH GATE";Panel(new Rect(340,555,610,44));GUI.Label(new Rect(360,562,580,34),gateHint,body);}
  if(route.Completed){Panel(new Rect(340,245,600,155));GUI.Label(new Rect(380,266,540,42),"TIDESHIFT — ROUTE COMPLETE",title);GUI.Label(new Rect(380,316,520,65),route.DoorOpen?"The tide flows again.\nThe merfolk's home is safe.":"The Tide Seal is raising the gate...",body);}
  GUI.matrix=matrix;GUI.color=color;
 }
}
}
