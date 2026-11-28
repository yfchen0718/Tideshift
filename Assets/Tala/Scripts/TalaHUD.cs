using UnityEngine;
namespace Tideshift {
public sealed class TalaHUD:MonoBehaviour {
    public TalaPlayer player;
    void OnGUI(){if(!player)return;GUI.matrix=Matrix4x4.Scale(Vector3.one*Mathf.Max(.7f,Screen.width/1280f));GUI.color=Color.white;GUI.skin.label.fontSize=14;GUILayout.BeginArea(new Rect(18,18,510,180),GUI.skin.box);GUILayout.Label("TIDESHIFT / TALA  —  PLAYABLE ANIMATION LAB");GUILayout.Label("A / D  Move     W / SPACE  Jump     WASD  Swim     R  Reset");GUILayout.Label("Form: "+(player.InWater?"MERMAID":"HUMAN")+"    In water: "+player.InWater+"    Grounded: "+player.Grounded);GUILayout.Label("Animation: "+player.AnimationState);GUILayout.Label("Velocity: "+player.Body.linearVelocity.ToString("F2")+"    Form changes: "+player.FormChangeCount);GUILayout.Label("V1 ART • stray marks cleaned; edge repair pending");GUILayout.Label("SHIFT: reserved underwater dash event (no dash yet)");GUILayout.EndArea();}
}
}
