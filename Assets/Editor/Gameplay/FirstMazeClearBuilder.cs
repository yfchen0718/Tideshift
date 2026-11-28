using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using System.IO;using System.Linq;using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class FirstMazeClearBuilder {
 public const string ScenePath="Assets/Scenes/Tideshift_FirstMaze_Clear.unity";static Transform root;static Sprite square;static Material mat;
 public static void Build(){if(Application.isPlaying||SceneManager.GetActiveScene().isDirty||File.Exists(ScenePath))throw new System.Exception("Protect existing scene / new destination required");
 var scene=EditorSceneManager.OpenScene(DrainageRoomBuilder.Path);EditorSceneManager.SaveScene(scene,ScenePath,true);scene=EditorSceneManager.OpenScene(ScenePath);
 root=new GameObject("First Maze Main Route").transform;square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");
 // Keep original rooms in the source scene. This first playable copy uses a short above-water transition.
 foreach(string n in new[]{"Tunnel Ceiling West","Tunnel Ceiling East","Switch Alcove Roof","Lower west wall","Clocktower Art Placeholder"}){var o=GameObject.Find(n);if(o)o.SetActive(false);}
 foreach(var w in Object.FindObjectsByType<WindLift>())if(w.transform.position.x>20)w.gameObject.SetActive(false);
 foreach(var label in Object.FindObjectsByType<TextMesh>())label.gameObject.SetActive(false);
 Block("Rain curtain placeholder bridge",31,2.45f,35,.5f);
 Label("RAIN BRIDGE — FIRST BUILD: WALKABLE PLACEHOLDER",28,5.7f);
 Shape("Cloud placeholder A",19,5,4,.65f,new Color(.6f,.8f,.85f));Shape("Cloud placeholder B",24,5,4,.65f,new Color(.6f,.8f,.85f));
 Label("01  JUMP + WIND   >",7,7);Label("02  RETURN IN WATER TO AMBER SWITCH / E",56,3);
 // The high exit is visible above the opening coast but beyond the normal jump envelope.
 Block("Opening high exit platform",-2,5.75f,8,.5f);
 var goal=Shape("Tide Seal Exit",0,7.4f,1,2.8f,new Color(.8f,.6f,.25f));Label("EXIT — TIDE SEAL",0,9.3f);
 Block("Lower return mud corridor",25,-18.5f,68,1);Block("Return shaft west wall",-9.5f,-5,1,28);
 // A low ceiling makes the lower route a readable corridor, while leaving jump clearance.
 Block("Mud corridor ceiling",7,-13.5f,26,1);
 var vine=Shape("West return vine",-7,-5,.22f,24,new Color(.25f,.65f,.2f));var vc=vine.AddComponent<BoxCollider2D>();vc.isTrigger=true;vc.size=new Vector2(4,1);
 for(int i=0;i<24;i++)Shape("Return vine leaf",-7+(i%2==0?.25f:-.25f),-17+i,.5f,.12f,new Color(.35f,.7f,.2f));
 var climber=Object.FindAnyObjectByType<VineClimber>();climber.vines=climber.vines.Concat(new[]{vc}).ToArray();
 var hazard=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gameplay/SeaUrchin.prefab"));hazard.name="Main route single urchin";hazard.transform.SetParent(root);hazard.transform.position=new Vector3(40,-17.5f);
 var seal=Shape("Tide Seal",30,-16.8f,.65f,.65f,Color.cyan);seal.transform.rotation=Quaternion.Euler(0,0,45);
 Label("<  TIDE SEAL / WEST RETURN VINE",45,-14.8f);Label("E GRAB   W/S CLIMB   A/D + SPACE LEAP",-5,-15.5f);
 var route=root.gameObject.AddComponent<FirstMazeRoute>();route.drain=Object.FindAnyObjectByType<DrainageSlice>();route.tideSeal=seal.transform;route.exit=goal.transform;route.returnVine=vc;route.exitVisual=goal.GetComponent<SpriteRenderer>();
 // Reuse checkpoints and save system with a separate slot, never reset the user's progress.
 Checkpoint("main-mud",53,-16.9f);Checkpoint("main-return",-6.5f,-16.9f);
 var progress=Object.FindAnyObjectByType<GameplayProgress>();var so=new SerializedObject(progress);so.FindProperty("saveSlot").stringValue="first-maze-clear-v1";so.ApplyModifiedPropertiesWithoutUndo();
 var p=Object.FindAnyObjectByType<TalaPlayer>();p.respawnBelowY=-23;p.maxAbsX=110;PrefabUtility.RecordPrefabInstancePropertyModifications(p);
 var cam=Object.FindAnyObjectByType<TalaCamera>();cam.minPosition=new Vector2(-3,-16);cam.maxPosition=new Vector2(90,9);PrefabUtility.RecordPrefabInstancePropertyModifications(cam);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
 static GameObject Shape(string n,float x,float y,float w,float h,Color color){var o=new GameObject(n);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);o.transform.localScale=new Vector3(w,h,1);var s=o.AddComponent<SpriteRenderer>();s.sprite=square;s.sharedMaterial=mat;s.color=color;s.sortingOrder=2;return o;}
 static void Block(string n,float x,float y,float w,float h){Shape(n,x,y,w,h,new Color(.32f,.37f,.38f)).AddComponent<BoxCollider2D>();}
 static void Label(string text,float x,float y){var o=new GameObject(text);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);var t=o.AddComponent<TextMesh>();t.text=text;t.anchor=TextAnchor.MiddleCenter;t.fontSize=32;t.characterSize=.07f;}
 static void Checkpoint(string id,float x,float y){var o=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gameplay/GameplayCheckpoint.prefab"));o.transform.SetParent(root);o.transform.position=new Vector3(x,y);o.GetComponent<GameplayCheckpoint>().Configure(id,Vector2.zero);PrefabUtility.RecordPrefabInstancePropertyModifications(o.GetComponent<GameplayCheckpoint>());}
}
}
