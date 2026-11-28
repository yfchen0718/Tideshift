using System;using System.Linq;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.SceneManagement;using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class ReservoirWindBuilder {
 static Transform root;static Sprite square;static Material mat;static Color stone=new Color(.31f,.4f,.4f),gold=new Color(.86f,.67f,.3f),blue=new Color(.12f,.65f,.64f,.28f);
 public static void Apply(){var scene=SceneManager.GetActiveScene();if(Application.isPlaying||scene.isDirty||scene.path!=CompetitionRouteBuilder.ScenePath||GameObject.Find("Reservoir and Wind Expansion"))throw new Exception("Requires saved competition scene, stopped, expansion absent.");
 square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");root=new GameObject("Reservoir and Wind Expansion").transform;
 var wind=root.gameObject.AddComponent<DirectionalWind>();wind.lever=Shape("E wind direction lever",10.7f,3.8f,.45f,.9f,gold).transform;var vol=new GameObject("Directional wind volume");vol.transform.SetParent(root);vol.transform.position=new Vector3(15.3f,5.5f);wind.volume=vol.AddComponent<BoxCollider2D>();wind.volume.isTrigger=true;wind.volume.size=new Vector2(6.2f,7);wind.arrows=Label("< < < HEADWIND",15.5f,7.5f,.065f);Label("E / TURN WIND EAST",10.7f,5.8f,.055f);
 var windCp=new GameObject("Wind bank checkpoint");windCp.transform.SetParent(root);windCp.transform.position=new Vector3(10.5f,3.75f);var windBox=windCp.AddComponent<BoxCollider2D>();windBox.isTrigger=true;windBox.size=new Vector2(1.2f,2);windCp.AddComponent<GameplayCheckpoint>().Configure("wind-bank",Vector2.zero);
 // Preserve the old landing in the scene archive. The gap now gives the horizontal wind a purpose.
 Disable("Land teaching exit");Disable("Walking edge / Land teaching exit");
 var oldWall=GameObject.Find("Room east wall");oldWall.transform.position=new Vector3(68.5f,3);oldWall.transform.localScale=new Vector3(1,6,1);Disable("Walking edge / Room east wall");
 var room=root.gameObject.AddComponent<ReservoirRoom>();room.originalDrain=UnityEngine.Object.FindAnyObjectByType<DrainageSlice>();room.originalDrain.prerequisiteID=room.completeID;
 room.water=Water("Reservoir upper water",74.5f,-2,13,4);room.surface=Shape("Reservoir surface",74.5f,0,13,.025f,new Color(.7f,1,.91f,.85f)).transform;
 room.receiver=Water("Reservoir east receiving pool",104,-13.75f,20,.5f);room.receiverSurface=Shape("Reservoir receiver surface",104,-13.5f,20,.025f,new Color(.7f,1,.91f,.85f)).transform;
 Block("Reservoir floor",75,-4.5f,14,1);Block("Reservoir inlet footer",68.5f,-4.5f,1,1);
 room.inletDoor=Block("Reservoir low inlet gate",68.5f,-6,1,4).transform;
 Block("Reservoir supply sill",81.5f,.5f,.5f,9);room.seaWall=Block("Reservoir outer inlet isolation gate",81.5f,-9.5f,.45f,11).transform;
 Water("Reservoir supply - constant",85,-.5f,7,13);Shape("Reservoir supply surface",85,6,7,.025f,new Color(.7f,1,.91f,.85f));Block("Reservoir supply floor",85,-7.5f,7,1);Block("Reservoir outer retaining wall",89,0,1,14);
 Block("Reservoir receiver floor",104,-14.5f,20,1);Block("Reservoir receiver east wall",114.5f,-10,1,9);Block("Reservoir receiver west wall",93.5f,-10,1,9);
 room.pump=Shape("Reservoir pump lever",69.8f,-2,.55f,1,gold).transform;
 OneWay("Reservoir high bank",80,5.85f,3,.5f);room.bridgeSwitch=Shape("E reservoir return bridge",80,7.1f,.5f,1,gold).transform;
 room.returnBridge=new GameObject("Reservoir return bridge");room.returnBridge.transform.SetParent(root);var bridge=OneWay("Reservoir bridge deck",73,5.75f,14,.5f);bridge.transform.SetParent(room.returnBridge.transform,true);room.returnBridge.SetActive(false);
 // A dry landing lets the player return over the closed inlet, then drop to the original pump side.
 OneWay("Reservoir return landing",65.8f,5.75f,2,.5f);
 var bubble=new GameObject("Reservoir ascent bubbles");bubble.transform.SetParent(root);bubble.transform.position=new Vector3(77,1);var b=bubble.AddComponent<BubbleLift>();b.Configure(1.8f,10,10,5);var bp=bubble.AddComponent<LiftParticles>();bp.Configure(10);for(int i=0;i<14;i++){var dot=Shape("Reservoir bubble",77+(i%3-1)*.45f,-4+i*.65f,.13f,.13f,new Color(.65f,1,.95f,.7f));dot.transform.SetParent(bubble.transform,true);}
 var checkpoint=new GameObject("Reservoir interior checkpoint");checkpoint.transform.SetParent(root);checkpoint.transform.position=new Vector3(71,-2);var checkBox=checkpoint.AddComponent<BoxCollider2D>();checkBox.isTrigger=true;checkBox.size=new Vector2(3,2);checkpoint.AddComponent<GameplayCheckpoint>().Configure("reservoir-interior",Vector2.zero);
 room.fillStream=Shape("Reservoir fill conduit",80,6.2f,10,.07f,new Color(.6f,1,.95f,.5f)).transform;
 room.drainStream=Shape("Reservoir drain conduit",88,-3.85f,16,.07f,new Color(.6f,1,.95f,.5f)).transform;
 Shape("Reservoir outlet chute lining",96.3f,-8.9f,.1f,10,stone);
 Label("E FILL / RETURN HERE TO DRAIN",71,-.1f,.045f);Label("E LOWER RETURN BRIDGE",79,9.2f,.055f);Label("SECOND RESERVOIR",75,10.5f,.075f);Label("EAST RECEIVER / WATER ARRIVES HERE",104,-5.8f,.055f);
 var view=room.originalDrain.GetComponent<DrainageRoomView>();view.viewPosition=new Vector3(76,-1.8f,-10);view.viewSize=15.7f;
 var ui=UnityEngine.Object.FindAnyObjectByType<CompetitionRouteView>();ui.reservoir=room;ui.directionalWind=wind;
 var p=new SerializedObject(UnityEngine.Object.FindAnyObjectByType<GameplayProgress>());p.FindProperty("saveSlot").stringValue="competition-reservoir-v1";p.ApplyModifiedPropertiesWithoutUndo();
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
 static void Disable(string n){var o=GameObject.Find(n);if(o)o.SetActive(false);}
 static GameObject Shape(string n,float x,float y,float w,float h,Color c){var o=new GameObject(n);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);o.transform.localScale=new Vector3(w,h,1);var s=o.AddComponent<SpriteRenderer>();s.sprite=square;s.sharedMaterial=mat;s.color=c;s.sortingOrder=3;return o;}
 static GameObject Block(string n,float x,float y,float w,float h){var o=Shape(n,x,y,w,h,stone);o.AddComponent<BoxCollider2D>();return o;}
 static GameObject OneWay(string n,float x,float y,float w,float h){var o=Block(n,x,y,w,h);o.GetComponent<BoxCollider2D>().usedByEffector=true;var e=o.AddComponent<PlatformEffector2D>();e.useOneWay=true;e.surfaceArc=160;return o;}
 static Transform Water(string n,float x,float y,float w,float h){var o=Shape(n,x,y,w,h,blue);o.GetComponent<SpriteRenderer>().sortingOrder=-2;o.AddComponent<BoxCollider2D>().isTrigger=true;o.AddComponent<TalaWater>();return o.transform;}
 static TextMesh Label(string s,float x,float y,float size){var o=new GameObject(s);o.transform.SetParent(root);o.transform.position=new Vector3(x,y);var t=o.AddComponent<TextMesh>();t.text=s;t.anchor=TextAnchor.MiddleCenter;t.fontSize=40;t.characterSize=size;t.color=new Color(.85f,.94f,.88f);t.GetComponent<MeshRenderer>().sortingOrder=6;return t;}
}
}
