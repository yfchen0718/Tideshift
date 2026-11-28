using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class RainCrossingBuilder {
 static Transform root;static Sprite square,circle;static Material material;
 static Color stone=new Color(.31f,.4f,.4f),cream=new Color(.92f,.92f,.79f),cyan=new Color(.4f,.9f,.91f);
 public static void Apply(){
  var scene=SceneManager.GetActiveScene();
  if(Application.isPlaying||scene.isDirty||scene.path!=CompetitionRouteBuilder.ScenePath||GameObject.Find("Rain Crossing Encounter"))throw new System.Exception("Requires saved competition scene without an existing rain encounter.");
  square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");circle=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/GameplayGenerated/Circle.png");material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");
  root=new GameObject("Rain Crossing Encounter").transform;
  // Archive the placeholder geometry in-place; the lower route and drainage room stay untouched.
  foreach(string n in new[]{"Rain curtain placeholder bridge","Walking edge / Rain curtain placeholder bridge","02  RAIN CROSSING  >","OPEN WALKWAY / TIMING NOT REQUIRED"}){var o=GameObject.Find(n);if(o)o.SetActive(false);}
  foreach(var t in Object.FindObjectsByType<Transform>())if(t.name=="Crossing support")t.gameObject.SetActive(false);
  var recovery=GameObject.Find("Jump recovery coast");recovery.transform.position=new Vector3(10.5f,-.6f);recovery.transform.localScale=new Vector3(11,1.2f,1);
  var edge=GameObject.Find("Walking edge / Jump recovery coast");if(edge){edge.transform.position=new Vector3(10.5f,.015f);edge.transform.localScale=new Vector3(11,.045f,1);}
  Block("Land teaching exit",15.5f,2.45f,4,.5f);
  Block("Rain bank lower step",18.7f,3.7f,3,.8f);
  Block("Rain waiting bank",21.5f,5.1f,3,.8f);
  Block("Rain far bank",40.5f,5.6f,6,.8f);
  Block("Rain far bank support",41.5f,2.6f,1.2f,6);
  var checkpoint=Shape("Rain bank checkpoint",new Vector2(21.5f,6.55f),Vector2.one,new Color(0,0,0,0));var checkBox=checkpoint.AddComponent<BoxCollider2D>();checkBox.isTrigger=true;checkBox.size=new Vector2(1.4f,1.5f);var cp=checkpoint.AddComponent<GameplayCheckpoint>();cp.Configure("rain-bank-v2",Vector2.zero);
  var crossing=root.gameObject.AddComponent<RainCrossing>();crossing.retryCheckpoint=cp;root.gameObject.AddComponent<RainCrossingView>();
  var streaks=new List<Transform>();
  crossing.leftCloud=Cloud("West standing cloud",24.2f,out crossing.leftRain,out crossing.leftTop,out crossing.leftWaterVisual,streaks);
  crossing.rightCloud=Cloud("East standing cloud",37.3f,out crossing.rightRain,out crossing.rightTop,out crossing.rightWaterVisual,streaks);
  crossing.rainStreaks=streaks.ToArray();
  var basin=Shape("Rain retry basin - real water",new Vector2(30.5f,-5),new Vector2(25,4),new Color(.1f,.5f,.58f,.35f));basin.AddComponent<BoxCollider2D>().isTrigger=true;basin.AddComponent<TalaWater>();
  Shape("Retry basin thin surface",new Vector2(30.5f,-3),new Vector2(25,.025f),cyan);
  crossing.connectionLabel=Label("WAIT / RAIN CURTAINS APART",30.5f,9,.09f);
  Label("02 / RAIN CROSSING",30.5f,10.2f,.10f);
  Label("CLOUD TOP: STAND\nS: DROP INTO RAIN",21,8.2f,.065f);
  Label("WASD / SWIM",25.5f,3.9f,.065f);
  Label("SAFE RETRY TO THIS BANK",21,-2.2f,.06f);
  Label("TO DRAINAGE ROOM  >",43,7.9f,.07f);
  Label("LAND ENDS HERE",15.7f,4.4f,.07f);
  var rider=Object.FindAnyObjectByType<TalaPlayer>().gameObject.AddComponent<RainCloudRider>();rider.crossing=crossing;
  var ui=Object.FindAnyObjectByType<CompetitionRouteView>();ui.rain=crossing;
  var progress=new SerializedObject(Object.FindAnyObjectByType<GameplayProgress>());progress.FindProperty("saveSlot").stringValue="competition-rain-v2";progress.ApplyModifiedPropertiesWithoutUndo();
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
 }
 static Rigidbody2D Cloud(string name,float x,out BoxCollider2D rain,out BoxCollider2D top,out SpriteRenderer water,List<Transform> streaks){
  var o=new GameObject(name);o.transform.SetParent(root);o.transform.position=new Vector3(x,0);var rb=o.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Kinematic;rb.interpolation=RigidbodyInterpolation2D.Interpolate;
  var curtain=Shape("Swimmable rain curtain",new Vector2(x,1.2f),new Vector2(7,10.4f),new Color(.17f,.51f,.62f,.32f));curtain.transform.SetParent(o.transform,true);water=curtain.GetComponent<SpriteRenderer>();water.sortingOrder=1;rain=curtain.AddComponent<BoxCollider2D>();rain.isTrigger=true;curtain.AddComponent<TalaWater>();
  var cap=Shape("Cloud top platform",new Vector2(x,6.82f),new Vector2(7,.35f),cream);cap.transform.SetParent(o.transform,true);top=cap.AddComponent<BoxCollider2D>();top.usedByEffector=true;var effector=cap.AddComponent<PlatformEffector2D>();effector.useOneWay=true;effector.surfaceArc=160;
  for(int i=0;i<5;i++){var lobe=Shape("Cloud silhouette",new Vector2(x-2.7f+i*1.35f,6.65f),new Vector2(1.6f,.7f),cream);lobe.GetComponent<SpriteRenderer>().sprite=circle;lobe.transform.SetParent(o.transform,true);}
  for(int i=0;i<18;i++){var line=Shape("Local rain streak",new Vector2(x-3.1f+(i%6)*1.24f,5-(i/6)*2.8f),new Vector2(.025f,.35f),new Color(.64f,.92f,.92f,.5f));line.transform.SetParent(o.transform,true);streaks.Add(line.transform);}
  foreach(float sign in new[]{-1f,1f}){var side=Shape("Visible swim boundary",new Vector2(x+sign*3.5f,1.2f),new Vector2(.025f,10.4f),new Color(.45f,.85f,.9f,.5f));side.transform.SetParent(o.transform,true);}
  return rb;
 }
 static GameObject Shape(string name,Vector2 p,Vector2 size,Color c){var o=new GameObject(name);o.transform.SetParent(root);o.transform.position=p;o.transform.localScale=new Vector3(size.x,size.y,1);var s=o.AddComponent<SpriteRenderer>();s.sprite=square;s.sharedMaterial=material;s.color=c;s.sortingOrder=3;return o;}
 static void Block(string name,float x,float y,float w,float h){Shape(name,new Vector2(x,y),new Vector2(w,h),stone).AddComponent<BoxCollider2D>();Shape(name+" walking rim",new Vector2(x,y+h/2),new Vector2(w,.045f),cream);}
 static TextMesh Label(string text,float x,float y,float size){var o=new GameObject(text);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);var t=o.AddComponent<TextMesh>();t.text=text;t.anchor=TextAnchor.MiddleCenter;t.fontSize=40;t.characterSize=size;t.color=cream;t.GetComponent<MeshRenderer>().sortingOrder=6;return t;}
}
}
