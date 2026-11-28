using System.Linq;
using UnityEngine;
namespace Tideshift.Gameplay {
public sealed class ExpandedHUD:MonoBehaviour {
 TalaGameplayAdapter player;PlayerVitality hp;PlayerInteraction interaction;RegionVolume[] regions;WaterGate[] gates;LevelExit exit;float began,completedAt=-1;bool map;
 void Start(){player=FindAnyObjectByType<TalaGameplayAdapter>();hp=player.GetComponent<PlayerVitality>();interaction=player.GetComponent<PlayerInteraction>();regions=FindObjectsByType<RegionVolume>();gates=FindObjectsByType<WaterGate>();exit=FindAnyObjectByType<LevelExit>();began=Time.time;}
 void Update(){if(exit&&exit.Reached&&completedAt<0)completedAt=Time.time;if(exit&&!exit.Reached)completedAt=-1;var k=UnityEngine.InputSystem.Keyboard.current;if(k!=null&&k.tabKey.wasPressedThisFrame)map=!map;}
 void OnGUI(){if(!player||GameplayProgress.Instance==null)return;var old=GUI.matrix;float scale=Screen.width/1280f;GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));var d=GameplayProgress.Instance.Data;string region="CONNECTING PASSAGE";foreach(var r in regions)if(r.Contains(player.Body.position)){region=r.RegionName;break;}
 GUI.Box(new Rect(16,16,470,70),$"TIDESHIFT / SUNKEN ENTRANCE — EXPANDED\nSHARDS {d.shards.Count}/18   SHELLS {d.shells.Count}/3   HP {hp.HP}/{hp.MaximumHP}\n{region}   |   CHECKPOINT {player.CheckpointID}");
 GUI.Box(new Rect(16,92,470,55),"A/D MOVE   W/SPACE JUMP   WASD SWIM   E INTERACT\nTAB ROUTE GUIDE   R RETURN TO CHECKPOINT");
 if(Debug.isDebugBuild||Application.isEditor)GUI.Label(new Rect(18,151,650,25),$"{(player.IsMermaid?"MERMAID":"HUMAN")}  v {player.Body.linearVelocity:F1}   Wind {player.WindActive} Bubble {player.BubbleActive}  Gates {gates.Count(g=>g.IsOpen)}/{gates.Length}");
 if(interaction.Nearest)GUI.Box(new Rect(430,610,420,40),interaction.Nearest.Prompt);
 if(map){GUI.Box(new Rect(250,200,780,310),"ROUTE GUIDE — SIX REGIONS");GUI.Label(new Rect(280,240,720,240),"01 COAST: clocktower terraces / optional shell\n02 JUMP: broken bridge / wind-assisted high route\n03 DIVE: descending ruin / first underwater checkpoint\n04 SUBMERGED: five galleries / two switch detours / return hatches\n05 ASCEND: alternating shafts / bubble lifts / optional side cave\n06 EXIT: breach / final wind platform / sanctuary door\n\nCYAN = main route   PINK = optional shell   GREEN = checkpoint\nAMBER = closed gate / switch   TAB = close guide");}
 if(exit&&exit.Reached&&!map)GUI.Box(new Rect(430,240,430,75),$"SUNKEN ENTRANCE — COMPLETE\nSession {((completedAt>=0?completedAt:Time.time)-began)/60:F1} min  |  Shards {d.shards.Count}/18  Shells {d.shells.Count}/3");GUI.matrix=old;
 }
}
}
