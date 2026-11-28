using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Tideshift.Gameplay {
public sealed class RestartGame:MonoBehaviour {
 bool confirming,restarting;GUIStyle text,button;
 public void Restart(){if(!restarting&&GameplayProgress.Instance)StartCoroutine(RestartRoutine());}
 IEnumerator RestartRoutine(){restarting=true;GameplayProgress.Instance.StartNewGame();yield return null;SceneManager.LoadScene("Tideshift_Tidewatch_Intro");}
 void OnGUI(){if(restarting||!GameplayProgress.Instance)return;if(text==null){text=new GUIStyle(GUIStyle.none){fontSize=16,alignment=TextAnchor.MiddleCenter,richText=true};button=new GUIStyle(text);}
  var previous=GUI.matrix;var color=GUI.color;var content=GUI.contentColor;GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));GUI.contentColor=Color.white;
  Rect box=confirming?new Rect(850,14,410,42):new Rect(1110,14,150,38);GUI.color=new Color(.025f,.12f,.15f,.96f);GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=Color.white;
  if(!confirming){if(GUI.Button(box,"<color=#FFFFFF>RESTART</color>",button))confirming=true;}
  else{GUI.Label(new Rect(860,20,210,28),"<color=#FFFFFF>Restart from the beginning?</color>",text);if(GUI.Button(new Rect(1070,20,75,28),"<color=#FFD68F>YES</color>",button))Restart();if(GUI.Button(new Rect(1150,20,100,28),"<color=#FFFFFF>CANCEL</color>",button))confirming=false;}
  GUI.matrix=previous;GUI.color=color;GUI.contentColor=content;
 }
}
}
