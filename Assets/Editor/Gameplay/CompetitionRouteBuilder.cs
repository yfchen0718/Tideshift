using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class CompetitionRouteBuilder {
 public const string ScenePath="Assets/Scenes/Tideshift_Competition_Graybox.unity";
 static Transform root;static Sprite square;static Material material;
 static Color stone=new Color(.31f,.4f,.4f),rim=new Color(.74f,.79f,.65f),mud=new Color(.33f,.25f,.16f);
 public static void Build(){
  if(Application.isPlaying||SceneManager.GetActiveScene().isDirty||File.Exists(ScenePath))throw new System.Exception("Protect existing work: requires stopped clean scene and new destination.");
  var scene=EditorSceneManager.OpenScene(FirstMazeClearBuilder.ScenePath);EditorSceneManager.SaveScene(scene,ScenePath,true);scene=EditorSceneManager.OpenScene(ScenePath);
  square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");root=new GameObject("Competition Route Guidance").transform;
  var wind=Object.FindObjectsByType<WindLift>().First(w=>w.transform.position.x<20);wind.transform.SetParent(root,true);
  var coast=Object.FindObjectsByType<GameplayCheckpoint>().First(c=>c.ID=="coast");coast.transform.SetParent(root,true);
  // Keep archived side routes in the copy, inactive; the source scenes are never edited.
  GameObject.Find("Water").SetActive(false);GameObject.Find("Interactables").SetActive(false);GameObject.Find("Background_Mid").SetActive(false);
  string[] kept={"Start Coast","Start Safety Wall","Jump Platform 01","Jump Platform 02","Return Coast"};
  foreach(Transform t in GameObject.Find("Gameplay_Terrain").transform)if(!kept.Contains(t.name))t.gameObject.SetActive(false);
  foreach(var text in Object.FindObjectsByType<TextMesh>())text.gameObject.SetActive(false);
  var dryFloor=GameObject.Find("Lower dry mud floor");dryFloor.transform.position=new Vector3(63.85f,-12.5f);dryFloor.transform.localScale=new Vector3(15.7f,1,1);
  var drain=Object.FindAnyObjectByType<DrainageSlice>();var view=drain.GetComponent<DrainageRoomView>();view.showStatus=false;drain.showStatus=false;
  foreach(Transform t in drain.transform)if(t.name=="Climbable vine"||t.name=="Vine leaf")t.gameObject.SetActive(false);
  var route=Object.FindAnyObjectByType<FirstMazeRoute>();route.showStatus=false;
  Object.FindAnyObjectByType<VineClimber>().vines=new[]{(BoxCollider2D)route.returnVine};
  // Recovery floor keeps missed early jumps out of the archived underwater side branches.
  Block("Jump recovery coast",26.5f,-.6f,43,1.2f,stone);
  var high=GameObject.Find("Opening high exit platform");high.transform.position=new Vector3(-1,5.75f);high.transform.localScale=new Vector3(10,.5f,1);
  // A return shaft with real walls and an opening flush with the high platform.
  Block("Return shaft east lining",-5.5f,-3.95f,1,18.1f,stone);
  Block("Mud descent step",54.5f,-15.1f,2.4f,.8f,mud);
  var floor=GameObject.Find("Lower return mud corridor");floor.GetComponent<SpriteRenderer>().color=mud;
  var ceiling=GameObject.Find("Mud corridor ceiling");ceiling.transform.position=new Vector3(22,-11.8f);ceiling.transform.localScale=new Vector3(56,1,1);
  // Close unused east end, while showing the receiving basin above and to the right.
  Block("Mud corridor east end",59.5f,-16.5f,1,3,stone);
  Shape("High gate arch left",1.15f,7.6f,.2f,3.2f,rim);Shape("High gate arch right",2.65f,7.6f,.2f,3.2f,rim);Shape("High gate lintel",1.9f,9.2f,1.7f,.25f,rim);
  route.exit.position=new Vector3(1.9f,7.4f);route.exit.localScale=new Vector3(1.25f,2.8f,1);route.exitRadius=2.3f;
  // Keep interaction anchor static; only the leaf moves.
  var leaf=Shape("High gate moving leaf",1.9f,7.4f,1.25f,2.8f,new Color(.8f,.6f,.25f));route.exitVisual.enabled=false;route.exitVisual=leaf.GetComponent<SpriteRenderer>();route.exitDoorLeaf=leaf.transform;route.exitBlocker=leaf.AddComponent<BoxCollider2D>();
  // A shallow plinth, reachable on foot; the seal remains an explicit E interaction.
  var pedestal=Shape("Tide Seal plinth",30,-17.87f,1.6f,.25f,new Color(.25f,.75f,.8f));
  // Architectural support and bright, thin walking edges make solid terrain legible.
  foreach(var c in Object.FindObjectsByType<BoxCollider2D>().Where(c=>!c.isTrigger&&c.enabled&&c!=drain.shaftCover).ToArray()){
   var b=c.bounds;if(b.size.x<1.8f)continue;
   Shape("Walking edge / "+c.name,b.center.x,b.max.y+.015f,b.size.x,.045f,rim);
  }
  Shape("Jump pillar 01",7,-.3f,.6f,2.4f,stone);Shape("Jump pillar 02",11,.4f,.6f,3.6f,stone);
  for(int i=0;i<4;i++)Shape("Crossing support",17+i*8,.9f,.65f,3.1f,stone);
  Shape("Return vine anchor",-7,7.05f,1,.3f,rim);
  Shape("Drain outlet collar",68.45f,-3.8f,.65f,.65f,new Color(.62f,.54f,.32f));
  Shape("Fixed conduit bed",69,-4.04f,6,.12f,stone);Shape("Receiving chute lining",72.2f,-9.5f,.12f,11.5f,stone);
  Label("HIGH GATE  /  RETURN WITH TIDE SEAL",-1,10,.07f);Label("01  COAST    >",1,4,.08f);Label("WIND  ^",6.2f,6.5f,.07f);
  Label("02  RAIN CROSSING  >",27,6.2f,.085f);Label("OPEN WALKWAY / TIMING NOT REQUIRED",31,5.3f,.065f);
  Label("03  SEA",50,1.4f,.07f);Label("E / DRAIN",57,1.5f,.075f);Label("UPPER ROOM",63,2.8f,.07f);Label("RECEIVING BASIN",82,-10.9f,.08f);
  var down=Label("DOWN\nv",64,-5.8f,.085f);Label("04  MUD PASSAGE   <",58,-9.8f,.08f);Label("<  JUMP THE URCHIN",44,-15.3f,.07f);Label("E / TIDE SEAL",30,-15.3f,.075f);
  Label("<  RETURN SHAFT",7,-15.8f,.075f);Label("05  RETURN\nE GRIP / W UP",-7,-15,.075f);
  for(int i=0;i<6;i++)Arrow("Mud direction",47-i*8,-17.8f,false);
  var ui=root.gameObject.AddComponent<CompetitionRouteView>();ui.route=route;ui.downMarker=down.transform;ui.sealPedestal=pedestal.transform;
  var progress=Object.FindAnyObjectByType<GameplayProgress>();var so=new SerializedObject(progress);so.FindProperty("saveSlot").stringValue="competition-route-v1";so.ApplyModifiedPropertiesWithoutUndo();
  var cam=Object.FindAnyObjectByType<TalaCamera>();cam.GetComponent<Camera>().orthographicSize=8;cam.followOffset=new Vector2(0,2.3f);cam.minPosition=new Vector2(-3,-16.2f);cam.maxPosition=new Vector2(90,9);PrefabUtility.RecordPrefabInstancePropertyModifications(cam);
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
 }
 static GameObject Shape(string n,float x,float y,float w,float h,Color color){var o=new GameObject(n);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);o.transform.localScale=new Vector3(w,h,1);var sr=o.AddComponent<SpriteRenderer>();sr.sprite=square;sr.sharedMaterial=material;sr.color=color;sr.sortingOrder=2;return o;}
 static GameObject Block(string n,float x,float y,float w,float h,Color color){var o=Shape(n,x,y,w,h,color);o.AddComponent<BoxCollider2D>();return o;}
 static GameObject Label(string text,float x,float y,float size){var o=new GameObject(text);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);var t=o.AddComponent<TextMesh>();t.text=text;t.anchor=TextAnchor.MiddleCenter;t.fontSize=40;t.characterSize=size;t.color=rim;t.GetComponent<MeshRenderer>().sortingOrder=6;return o;}
 static void Arrow(string name,float x,float y,bool right){for(int i=-1;i<=1;i+=2){var o=Shape(name,x,y+i*.12f,.45f,.06f,rim);o.transform.rotation=Quaternion.Euler(0,0,i*(right?-45:45));}}
}
}
