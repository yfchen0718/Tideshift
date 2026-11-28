using UnityEngine;
namespace Tideshift.Gameplay {
public sealed class TidewatchObjective : MonoBehaviour {
 GUIStyle label;
 void OnGUI(){var progress=GameplayProgress.Instance;if(!progress||!progress.IsGateOpen(TidewatchIntro.BriefedKey))return;var flow=FindAnyObjectByType<RestoredMazeFlow>();if(!flow)return;if(label==null){label=new GUIStyle(GUI.skin.label){fontSize=18,richText=true};label.normal.textColor=Color.white;}var previousColor=GUI.color;var previousContent=GUI.contentColor;GUI.contentColor=Color.white;var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));GUI.color=new Color(.035f,.12f,.14f,.9f);GUI.DrawTexture(new Rect(1000,58,250,34),Texture2D.whiteTexture);GUI.color=Color.white;GUI.Label(new Rect(1010,60,240,30),"<color=#FFFFFF>MEMORY SHELLS  "+flow.Memories+"/3</color>",label);GUI.matrix=old;GUI.color=previousColor;GUI.contentColor=previousContent;}
}
}
