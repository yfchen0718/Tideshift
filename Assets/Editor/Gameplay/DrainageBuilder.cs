using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class DrainageBuilder {
 public const string Path="Assets/Scenes/SunkenEntrance_Drainage.unity";static Transform root;static Sprite sprite;static Material mat;
 public static void Build(){if(Application.isPlaying||SceneManager.GetActiveScene().isDirty||File.Exists(Path))throw new System.Exception("Protect existing work: stop/save, destination must not exist.");
 var scene=EditorSceneManager.OpenScene("Assets/Scenes/SunkenEntrance_Gameplay.unity");EditorSceneManager.SaveScene(scene,Path,true);scene=EditorSceneManager.OpenScene(Path);
 root=new GameObject("Drainage Slice").transform;sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");
 Object.DestroyImmediate(GameObject.Find("End Safety Wall"));var exit=GameObject.Find("End Gate");exit.transform.position=new Vector3(80,-10.4f,0);
 var progress=Object.FindAnyObjectByType<GameplayProgress>();var so=new SerializedObject(progress);so.FindProperty("saveSlot").stringValue="drainage-slice-v1";so.ApplyModifiedPropertiesWithoutUndo();
 var p=Object.FindAnyObjectByType<TalaPlayer>();p.maxAbsX=110;p.respawnBelowY=-22;PrefabUtility.RecordPrefabInstancePropertyModifications(p);p.GetComponent<Rigidbody2D>().collisionDetectionMode=CollisionDetectionMode2D.Continuous;
 var cam=Object.FindAnyObjectByType<TalaCamera>();cam.maxPosition=new Vector2(90,8);cam.minPosition=new Vector2(-1,-15);
 Block("Sea approach floor",51,-4.5f,6,1);Water("Outer sea - constant",51,-2,6,4);
 Block("Upper west floor",58,-4.5f,8,1);Block("Upper east floor",67,-4.5f,2,1);Block("Room east wall",68.5f,-1,1,6);
 Block("Lower dry mud floor",65,-12.5f,18,1);Block("Lower basin floor",82,-16.5f,20,1);Block("Basin east wall",92.5f,-12,1,9);
 Block("Lower west wall",55.5f,-8,1,9);Block("Mud step",69,-11.5f,2,1);Block("Vine ledge",73,-9.8f,3,.5f);Block("Exit ledge",80,-11.7f,6,.6f);
 var cover=Block("Shaft lid - opens after drainage",64,-4.5f,4,1).GetComponent<Collider2D>();
 var wall=Block("Sea isolation wall",54,-6.5f,.5f,5).transform;
 var upper=Water("Upper water - visual equals trigger",61,-2,14,4).transform;var lower=Water("Lower receiving pool",82,-15.5f,20,1).transform;
 var surface=Shape("Upper waterline",61,0,14,.06f,Color.cyan).transform;var lowSurface=Shape("Receiving pool waterline",82,-15,20,.06f,Color.cyan).transform;
 // Fixed spillway from the room's drain to the separate receiving pool.
 var stream=new GameObject("Visible drain stream").transform;stream.SetParent(root);
 var horizontal=Shape("Open drain channel",69,-3.8f,6,.18f,Color.cyan);horizontal.transform.SetParent(stream);
 var fall=Shape("Falling water into pool",72,-9.5f,.22f,11.5f,new Color(.3f,.85f,1,.8f));fall.transform.SetParent(stream);
 var sw=Shape("Amber drain switch",57,-1,.6f,.8f,new Color(1,.65f,.2f));
 var d=root.gameObject.AddComponent<DrainageSlice>();d.isolationWall=wall;d.upperWater=upper;d.lowerWater=lower;d.stream=stream;d.surface=surface;d.lowerSurface=lowSurface;d.shaftCover=cover;
 var vines=new System.Collections.Generic.List<BoxCollider2D>();foreach(var point in new[]{new Vector3(64,-7.4f,7.5f),new Vector3(71,-9.5f,4),new Vector3(76,-9.5f,4)}){
 var vine=Shape("Climbable vine",point.x,point.y,.22f,point.z,new Color(.25f,.65f,.2f));var c=vine.AddComponent<BoxCollider2D>();c.isTrigger=true;c.size=new Vector2(4,1);vines.Add(c);
 for(int i=0;i<point.z;i++)Shape("Vine leaf",point.x+(i%2==0?.25f:-.25f),point.y-point.z/2+i,.5f,.15f,new Color(.35f,.7f,.2f));}
 p.gameObject.AddComponent<VineClimber>().vines=vines.ToArray();
 foreach(var point in new[]{new Vector2(58,-2),new Vector2(64,-10.9f)}){var o=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gameplay/GameplayCheckpoint.prefab"));o.transform.position=point;o.GetComponent<GameplayCheckpoint>().Configure(point.y< -5?"lower-vines":"drain-room",Vector2.zero);PrefabUtility.RecordPrefabInstancePropertyModifications(o.GetComponent<GameplayCheckpoint>());}
 Label("RETURN THROUGH WATER  >  E DRAIN",56,3);Label("SEA",51,.5f);Label("ISOLATE  >  DRAIN  >  DESCEND",61,2);Label("E GRAB  /  W S CLIMB  /  SPACE LEAP",65,-6);Label("RECEIVING BASIN",82,-14);Label("LOWER VINES  >  EXIT",77,-7);
 EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("DRAINAGE_BUILT");}
 static GameObject Shape(string n,float x,float y,float w,float h,Color col){var o=new GameObject(n);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);o.transform.localScale=new Vector3(w,h,1);var s=o.AddComponent<SpriteRenderer>();s.sprite=sprite;s.sharedMaterial=mat;s.color=col;s.sortingOrder=n.Contains("water")?-4:1;return o;}
 static GameObject Block(string n,float x,float y,float w,float h){var o=Shape(n,x,y,w,h,new Color(.32f,.37f,.38f));o.AddComponent<BoxCollider2D>();return o;}
 static GameObject Water(string n,float x,float y,float w,float h){var o=Shape(n,x,y,w,h,new Color(.08f,.5f,.65f,.55f));o.AddComponent<BoxCollider2D>().isTrigger=true;o.AddComponent<TalaWater>();return o;}
 static void Label(string n,float x,float y){var o=new GameObject(n);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);var t=o.AddComponent<TextMesh>();t.text=n;t.anchor=TextAnchor.MiddleCenter;t.fontSize=40;t.characterSize=.07f;}
}
}
