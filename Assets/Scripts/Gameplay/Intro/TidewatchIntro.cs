using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Tideshift;

namespace Tideshift.Gameplay {
public sealed class TidewatchIntro : MonoBehaviour {
 public TalaPlayer player; public Transform rui; public Transform entrance;
 public const string BriefedKey="tidewatch-briefed";
 bool dialogue, transitioning; float fade; GUIStyle body,small; Texture2D black;
 void Start(){black=Texture2D.whiteTexture;}
 void Update(){
  if(transitioning||!player||Keyboard.current==null||!Keyboard.current.eKey.wasPressedThisFrame)return;
  if(dialogue){dialogue=false;player.ClearTestInput();GameplayProgress.Instance.OpenGate(BriefedKey);return;}
  if(Vector2.Distance(player.Body.position,rui.position)<1.8f){dialogue=true;player.SetTestInput(Vector2.zero);player.Body.linearVelocity=Vector2.zero;return;}
  if(Vector2.Distance(player.Body.position,entrance.position)<1.8f&&GameplayProgress.Instance.IsGateOpen(BriefedKey))StartCoroutine(EnterMaze());
 }
 IEnumerator EnterMaze(){transitioning=true;player.SetTestInput(Vector2.zero);player.Body.linearVelocity=Vector2.zero;DontDestroyOnLoad(gameObject);for(float t=0;t<.45f;t+=Time.unscaledDeltaTime){fade=t/.45f;yield return null;}fade=1;SceneManager.LoadScene("Tideshift_Competition_Graybox");yield return null;yield return new WaitForFixedUpdate();var p=FindAnyObjectByType<TalaPlayer>();if(p){p.Body.position=new Vector2(0,1.03f);p.Body.linearVelocity=Vector2.zero;p.SetRespawnPosition(new Vector2(0,1.03f));}for(float t=0;t<.45f;t+=Time.unscaledDeltaTime){fade=1-t/.45f;yield return null;}Destroy(gameObject);}
 GUIStyle title;
 void InitStyle(){
  if(body!=null)return;
  body=new GUIStyle(GUIStyle.none){fontSize=23,richText=true,wordWrap=true,alignment=TextAnchor.UpperLeft};
  small=new GUIStyle(GUIStyle.none){fontSize=17,richText=true,alignment=TextAnchor.MiddleLeft};
  title=new GUIStyle(small){fontStyle=FontStyle.Bold};
  body.normal.textColor=new Color(.97f,.96f,.89f);small.normal.textColor=new Color(.91f,.94f,.88f);title.normal.textColor=new Color(.96f,.80f,.48f);
 }
 int MemoryCount(){int n=0;foreach(var id in new[]{"level01-shell-01","level01-shell-02","level01-shell-03"})if(GameplayProgress.Instance.Has(id,true))n++;return n;}
 void Panel(Rect rect,Color color){GUI.color=color;GUI.DrawTexture(rect,black);GUI.color=Color.white;}
 void OnGUI(){
  InitStyle();var previousContent=GUI.contentColor;var previousColor=GUI.color;var old=GUI.matrix;
  GUI.contentColor=Color.white;GUI.color=Color.white;GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
  var panelColor=new Color(.035f,.12f,.14f,.96f);
  if(!transitioning&&player&&GameplayProgress.Instance){
   if(dialogue){
    Panel(new Rect(130,530,1020,145),panelColor);
    Panel(new Rect(130,530,5,145),new Color(.78f,.65f,.38f,1));
    GUI.Label(new Rect(160,545,160,25),"<color=#F5D390>RUI</color>",title);
    GUI.Label(new Rect(160,578,930,60),"<color=#FFFFFF>Tala, find the three memory shells in the ruins. Only they can save the merfolk's home.</color>",body);
    GUI.Label(new Rect(1000,641,125,24),"<color=#FFFFFF>E  CONTINUE</color>",small);
   }else{
    if(GameplayProgress.Instance.IsGateOpen(BriefedKey)){Panel(new Rect(24,22,310,42),panelColor);GUI.Label(new Rect(38,27,285,32),"<color=#FFFFFF>FIND MEMORY SHELLS  "+MemoryCount()+" / 3</color>",small);}
    if(Vector2.Distance(player.Body.position,rui.position)<1.8f){Panel(new Rect(500,450,180,36),panelColor);GUI.Label(new Rect(512,454,165,28),"<color=#FFFFFF>E  TALK TO RUI</color>",small);}
    else if(Vector2.Distance(player.Body.position,entrance.position)<1.8f){Panel(new Rect(880,450,280,36),panelColor);GUI.Label(new Rect(892,454,255,28),GameplayProgress.Instance.IsGateOpen(BriefedKey)?"<color=#FFFFFF>E  ENTER THE RUINS</color>":"<color=#FFFFFF>TALK TO RUI FIRST</color>",small);}
   }
  }
  if(fade>0)Panel(new Rect(0,0,1280,720),new Color(0,0,0,fade));
  GUI.matrix=old;GUI.color=previousColor;GUI.contentColor=previousContent;
 }
}
}
