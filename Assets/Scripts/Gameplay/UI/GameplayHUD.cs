using UnityEngine;
namespace Tideshift.Gameplay {public sealed class GameplayHUD:MonoBehaviour {
 TalaGameplayAdapter p;PlayerVitality hp;PlayerInteraction interaction;WaterGate gate;RegionVolume[] regions;LevelExit exit;
 void Start(){p=FindAnyObjectByType<TalaGameplayAdapter>();hp=p.GetComponent<PlayerVitality>();interaction=p.GetComponent<PlayerInteraction>();gate=FindAnyObjectByType<WaterGate>();regions=FindObjectsByType<RegionVolume>(FindObjectsSortMode.None);exit=FindAnyObjectByType<LevelExit>();}
 void OnGUI(){if(!p || GameplayProgress.Instance==null)return;var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(Vector3.one*Mathf.Max(.7f,Screen.width/1280f));var data=GameplayProgress.Instance.Data;GUI.Box(new Rect(18,18,440,65),$"TIDE SHARDS  {data.shards.Count}/18    MEMORY SHELLS  {data.shells.Count}/3\nHP  {hp.HP}/{hp.MaximumHP}"+(hp.Invulnerable?"   INVULNERABLE":""));
  if(Debug.isDebugBuild || Application.isEditor){string region="TRANSITION";foreach(var r in regions)if(r.Contains(p.Body.position)){region=r.RegionName;break;}GUI.Box(new Rect(18,88,440,145),$"{region} | {(p.IsMermaid?"MERMAID":"HUMAN")}\nVelocity {p.Body.linearVelocity:F2}\nWind {p.WindActive}  Bubble {p.BubbleActive}\nGate {(gate.IsOpen?"OPEN":gate.IsOpening?"OPENING":"CLOSED")} | Checkpoint {p.CheckpointID}\nA/D Move  W/SPACE Jump  WASD Swim  E Interact\nR Return to checkpoint");}
  if(interaction.Nearest)GUI.Box(new Rect(430,600,420,40),interaction.Nearest.Prompt);
  if(exit && exit.Reached)GUI.Box(new Rect(430,250,420,60),"SUNKEN ENTRANCE — COMPLETE\nR: return to checkpoint");GUI.matrix=old;
 }
}}
