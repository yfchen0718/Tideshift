using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
namespace Tideshift.Editor {
public static class SunkenEntranceBuilder {
 static Sprite square; static Material mat; static Transform terrain,water,mid;
 [MenuItem("TIDESHIFT/Create Sunken Entrance Blockout")]
 public static void Build(){
 const string path="Assets/Scenes/SunkenEntrance_Blockout.unity";
 if(File.Exists(path))throw new System.InvalidOperationException("Scene already exists; refusing overwrite");
 if(SceneManager.GetActiveScene().isDirty)throw new System.InvalidOperationException("Save current scene first");
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");
 foreach(var n in new[]{"Background_Far","Background_Mid","Gameplay_Terrain","Water","Interactables","Foreground","Lighting"})new GameObject(n);
 terrain=GameObject.Find("Gameplay_Terrain").transform;water=GameObject.Find("Water").transform;mid=GameObject.Find("Background_Mid").transform;
 B("Start Coast",.5f,-1,9,2); B("Jump Platform 01",7,1.15f,3,.5f); B("Jump Platform 02",11,2.45f,3,.5f);
 B("Deep Pool West Wall",13.5f,-4.5f,1,9);B("Underwater Floor",27,-9.5f,26,1);
 B("Tunnel Ceiling",28,1.5f,12,13); B("Shaft East Wall",40.5f,-4.5f,1,9);
 B("Return Coast",44.5f,-1,9,2);B("Start Safety Wall",-4.5f,1.5f,1,5);B("End Safety Wall",49.5f,1.5f,1,5);
 W("Deep Dive Pool",18,-4.5f,8,9);W("Submerged Passage",28,-7,16,4);W("Ascent Shaft",37,-4.5f,6,9);
 Shape("Dive Surface",water,18,0,8,.05f,new Color(.4f,.9f,1),3);Shape("Exit Surface",water,37,0,6,.05f,new Color(.4f,.9f,1),3);
 for(int i=0;i<9;i++)Shape("Passage Guide "+i,mid,19+i*2,-7,.18f,.18f,new Color(.4f,.75f,.75f),1);
 for(int i=0;i<4;i++)Shape("Ascent Guide "+i,mid,37,-6+i*1.5f,.18f,.18f,new Color(.4f,.75f,.75f),1);
 var far=GameObject.Find("Background_Far").transform;Shape("Ocean Horizon Placeholder",far,23,5,90,3,new Color(.12f,.19f,.25f),-20);
 for(int i=0;i<7;i++)Shape("Distant Ruin Placeholder "+i,far,-1+i*8,3.5f,1,3+i%3,new Color(.14f,.23f,.28f),-19);
 Label("01  COAST",0,3.3f);Label("02  JUMP",8,5);Label("03  DIVE",18,2);Label("04  SUBMERGED PASSAGE",27,-5.7f);Label("05  ASCEND",37,-3);Label("06  RETURN / EXIT",44,3.5f);
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Tala/Prefabs/Tala_Player.prefab");var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);go.name="Tala";go.transform.position=new Vector3(0,1.1f,0);var p=go.GetComponent<TalaPlayer>();
 p.maxAbsX=60;p.respawnBelowY=-13;
 var cam=new GameObject("Main Camera");cam.tag="MainCamera";var c=cam.AddComponent<Camera>();c.orthographic=true;c.orthographicSize=6;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.065f,.105f,.16f);cam.transform.position=new Vector3(0,2,-10);cam.AddComponent<AudioListener>();var follow=cam.AddComponent<TalaCamera>();follow.target=go.transform;follow.minPosition=new Vector2(-1,-5);follow.maxPosition=new Vector2(46,6);
 new GameObject("Tala Debug HUD").AddComponent<TalaHUD>().player=p;
 var gate=Shape("End Gate",GameObject.Find("Interactables").transform,46,1.5f,1.5f,3,new Color(.8f,.67f,.34f),2);gate.AddComponent<BoxCollider2D>().isTrigger=true;gate.AddComponent<SunkenGoal>();
 EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();Debug.Log("SUNKEN_ENTRANCE_BUILT");
 }
 static GameObject Shape(string n,Transform parent,float x,float y,float w,float h,Color color,int order){var go=new GameObject(n);go.transform.SetParent(parent);go.transform.position=new Vector3(x,y,0);go.transform.localScale=new Vector3(w,h,1);var sr=go.AddComponent<SpriteRenderer>();sr.sprite=square;sr.sharedMaterial=mat;sr.color=color;sr.sortingOrder=order;return go;}
 static void B(string n,float x,float y,float w,float h){Shape(n,terrain,x,y,w,h,new Color(.3f,.36f,.38f),0).AddComponent<BoxCollider2D>();}
 static void W(string n,float x,float y,float w,float h){var go=Shape(n,water,x,y,w,h,new Color(.04f,.4f,.53f,.45f),-5);go.AddComponent<BoxCollider2D>().isTrigger=true;go.AddComponent<TalaWater>();}
 static void Label(string text,float x,float y){var go=new GameObject(text);go.transform.SetParent(mid);go.transform.position=new Vector3(x,y,0);var t=go.AddComponent<TextMesh>();t.text=text;t.anchor=TextAnchor.MiddleCenter;t.characterSize=.15f;t.fontSize=48;t.color=new Color(.75f,.87f,.85f);go.GetComponent<MeshRenderer>().sortingOrder=5;}
}
}
