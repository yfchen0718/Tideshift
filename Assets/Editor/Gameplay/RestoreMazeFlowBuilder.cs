using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class RestoreMazeFlowBuilder {
 static Transform root;static Sprite square,circle;static Material material;
 static Color stone=new Color(.31f,.4f,.4f),cream=new Color(.84f,.88f,.73f),green=new Color(.25f,.65f,.4f);
 public static void Apply(){var scene=SceneManager.GetActiveScene();if(Application.isPlaying||scene.isDirty||scene.path!=CompetitionRouteBuilder.ScenePath||GameObject.Find("Restored Maze Flow"))throw new System.Exception("Requires stopped saved competition scene, no previous restore pass.");
 square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");circle=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/GameplayGenerated/Circle.png");material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");root=new GameObject("Restored Maze Flow").transform;
 var route=Object.FindAnyObjectByType<FirstMazeRoute>();var d=route.drain;var player=Object.FindAnyObjectByType<TalaPlayer>();
 route.requireExitCrossing=true;route.exitCrossingOffset=1.35f;
 var flow=root.gameObject.AddComponent<RestoredMazeFlow>();flow.route=route;var dash=player.gameObject.AddComponent<TideDashAbility>();d.prerequisiteID=dash.unlockID;
 // Reuse three existing unique memory collectibles; source scenes and original prefab assets stay intact.
 var shells=Object.FindObjectsByType<MemoryShell>(FindObjectsInactive.Include,FindObjectsSortMode.None).OrderBy(s=>s.ID).ToArray();if(shells.Length!=3)throw new System.Exception("Expected three existing shells.");
 var positions=new[]{new Vector2(10.8f,3.8f),new Vector2(40.5f,7.1f),new Vector2(50,-8)};
 for(int i=0;i<3;i++){shells[i].transform.SetParent(root,true);shells[i].transform.position=positions[i];shells[i].gameObject.SetActive(true);}flow.shellIDs=shells.Select(s=>s.ID).ToArray();
 var echo=Shape("Echo tablet / three memories",65,-1,.8f,1,new Color(.7f,.5f,.85f));flow.echoTablet=echo.transform;Label("E / THREE MEMORIES > TIDE DASH",64,1.7f,.065f);
 // Outside ocean stays independent of the drain room and now supports exploration under the coast.
 Resize("Outer sea - constant",49,-6,10,12);Resize("Sea approach floor",49,-12.5f,10,1);
 Block("Outer sea west retaining wall",43.5f,-6.5f,1,13);
 foreach(var t in Object.FindObjectsByType<Transform>())if(t.name.StartsWith("Walking edge / Sea approach floor"))t.gameObject.SetActive(false);
 // The old bubble component and visuals are reused at unit scale (its volume owns world dimensions).
 var bubble=Object.FindObjectsByType<BubbleLift>(FindObjectsInactive.Include,FindObjectsSortMode.None).OrderBy(b=>b.transform.position.x).First();bubble.transform.SetParent(root,true);bubble.transform.position=new Vector3(52,-5);bubble.transform.localScale=Vector3.one;bubble.Configure(1.8f,9,10,5);bubble.gameObject.SetActive(true);
 foreach(var particles in bubble.GetComponentsInChildren<LiftParticles>(true))particles.Configure(9);
 Label("BUBBLES ^",52,-2,.065f);Label("MEMORY / SEA FLOOR",49,-6.3f,.06f);
 var current=Object.FindObjectsByType<WaterCurrent>(FindObjectsInactive.Include,FindObjectsSortMode.None).First();current.transform.SetParent(root,true);current.transform.position=new Vector3(46,-9);current.transform.localScale=Vector3.one;current.GetComponent<BoxCollider2D>().size=new Vector2(2.5f,3);var so=new SerializedObject(current);so.FindProperty("flow").vector2Value=new Vector2(0,5.8f);so.ApplyModifiedPropertiesWithoutUndo();current.gameObject.SetActive(true);
 foreach(Transform t in current.transform)t.gameObject.SetActive(false);
 Block("Current pocket west wall",44.2f,-10,.5f,4);Block("Current pocket east wall",47.8f,-10,.5f,4);
 var cv=Shape("Optional countercurrent visible volume",46,-9,2.5f,3,new Color(.3f,.8f,.8f,.18f));
 for(int i=0;i<3;i++)Label("^",46,-10+i,.09f);
 var reward=Shape("Optional current cave reward",46,-11,.4f,.4f,Color.cyan);reward.transform.rotation=Quaternion.Euler(0,0,45);reward.AddComponent<BoxCollider2D>().isTrigger=true;reward.AddComponent<TideShard>().SetID("restored-optional-current-shard");Label("OPTIONAL / DASH DOWN",45.8f,-5.5f,.055f);
 // Receiving canal is now on the route: drop into water, swim left, then step onto mud.
 d.lowerCenterX=74;d.lowerWidth=36;d.lowerBottom=-17;d.lowerInitialDepth=2;
 d.lowerWater.position=new Vector3(74,-16);d.lowerWater.localScale=new Vector3(36,2,1);d.lowerSurface.position=new Vector3(74,-15);d.lowerSurface.localScale=new Vector3(36,.025f,1);
 Resize("Lower basin floor",74,-17.5f,36,1);Resize("Walking edge / Lower basin floor",74,-16.985f,36,.045f);
 foreach(string n in new[]{"Lower dry mud floor","Walking edge / Lower dry mud floor","Mud corridor east end","Walking edge / Mud corridor east end","04  MUD PASSAGE   <","RECEIVING BASIN","Receiving chute lining"})Disable(n);
 foreach(var cp in Object.FindObjectsByType<GameplayCheckpoint>())if(cp.ID=="lower-vines")cp.gameObject.SetActive(false);
 Resize("Mud descent step",54.5f,-15.7f,2.4f,.8f);
 Checkpoint("Receiving canal shore",54.5f,-14.275f,"restored-canal-shore");
 Label("RECEIVING CANAL / SWIM LEFT TO MUD",74,-11,.07f);Label("< MUD SHORE",55,-12.2f,.065f);
 var view=d.GetComponent<DrainageRoomView>();view.fixedViewStartX=54;view.lowerFollowY=-12.5f;
 // A short two-sided climb on the dry path cannot be skipped by simply walking under the vines.
 Resize("Mud corridor ceiling",17,-9.8f,46,1);Disable("Walking edge / Mud corridor ceiling");
 Block("Mud climb stone",22,-16,2,4);Label("E GRIP / W UP / SPACE LEAP",22,-11.5f,.055f);
 var vines=new System.Collections.Generic.List<BoxCollider2D>();
 vines.Add(Vine("Mud east face",23.6f,-15.5f,5,out _));vines.Add(Vine("Mud west face",20.4f,-15.5f,5,out _));
 // Break the uninterrupted return ladder into actual vines and intermediate resting ledges.
 route.returnVine.gameObject.SetActive(false);Disable("Return vine anchor");Disable("05  RETURN\nE GRIP / W UP");
 Resize("Return shaft west wall",-13.5f,-5,1,28);Resize("Lower return mud corridor",23,-18.5f,72,1);
 var first=Vine("Return vine 1",-7,-13.25f,7.5f,out _);vines.Add(first);route.returnVine=first;
 OneWay("Return rest ledge 1",-9.7f,-9.25f,4.2f,.5f);
 var second=Vine("Return vine 2 / seal extension",-11,-5.25f,7.5f,out var stem);vines.Add(second);flow.shortcutVine=second;flow.shortcutStem=stem;
 OneWay("Return rest ledge 2",-8.5f,-1.75f,3,.5f);
 vines.Add(Vine("Return vine 3 / fallback",-7,2.25f,7.5f,out _));
 var shortcut=OneWay("Tide Seal shortcut bridge",-8.9f,5.75f,5.8f,.5f);flow.sealShortcut=shortcut;shortcut.SetActive(false);
 Label("SEAL EXTENDS VINE + BRIDGE",-10,8.7f,.05f);
 player.GetComponent<VineClimber>().vines=vines.ToArray();
 var cam=Object.FindAnyObjectByType<TalaCamera>();cam.minPosition=new Vector2(-8,-16.2f);PrefabUtility.RecordPrefabInstancePropertyModifications(cam);
 Label("OPEN GATE THEN WALK THROUGH >",1,10.5f,.055f);
 // Separate save slot preserves all prior playthroughs, including the already completed prototype.
 var progress=new SerializedObject(Object.FindAnyObjectByType<GameplayProgress>());progress.FindProperty("saveSlot").stringValue="competition-restored-v3";progress.ApplyModifiedPropertiesWithoutUndo();
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
 }
 static void Disable(string n){var o=GameObject.Find(n);if(o)o.SetActive(false);}
 static void Resize(string n,float x,float y,float w,float h){var o=GameObject.Find(n);if(!o)throw new System.Exception("Missing "+n);o.transform.position=new Vector3(x,y);o.transform.localScale=new Vector3(w,h,1);}
 static GameObject Shape(string n,float x,float y,float w,float h,Color c){var o=new GameObject(n);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);o.transform.localScale=new Vector3(w,h,1);var s=o.AddComponent<SpriteRenderer>();s.sprite=square;s.sharedMaterial=material;s.color=c;s.sortingOrder=3;return o;}
 static GameObject Block(string n,float x,float y,float w,float h){var o=Shape(n,x,y,w,h,stone);o.AddComponent<BoxCollider2D>();return o;}
 static GameObject OneWay(string n,float x,float y,float w,float h){var o=Block(n,x,y,w,h);o.GetComponent<BoxCollider2D>().usedByEffector=true;var e=o.AddComponent<PlatformEffector2D>();e.useOneWay=true;e.surfaceArc=160;return o;}
 static BoxCollider2D Vine(string n,float x,float y,float h,out Transform stem){var o=new GameObject(n);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);var box=o.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(.9f,h);stem=Shape(n+" stem",x,y,.18f,h,green).transform;stem.SetParent(o.transform,true);for(int i=0;i<Mathf.CeilToInt(h);i++){var leaf=Shape(n+" leaf",x+(i%2==0?.2f:-.2f),y-h/2+i,.5f,.09f,green);leaf.transform.SetParent(o.transform,true);}return box;}
 static void Checkpoint(string n,float x,float y,string id){var o=new GameObject(n);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);var box=o.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(1.5f,1.5f);o.AddComponent<GameplayCheckpoint>().Configure(id,Vector2.zero);}
 static void Label(string text,float x,float y,float size){var o=new GameObject(text);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);var t=o.AddComponent<TextMesh>();t.text=text;t.anchor=TextAnchor.MiddleCenter;t.fontSize=40;t.characterSize=size;t.color=cream;t.GetComponent<MeshRenderer>().sortingOrder=6;}
}
}
