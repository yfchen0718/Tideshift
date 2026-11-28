using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class Level01GameplayBuilder {
 const string ScenePath="Assets/Scenes/SunkenEntrance_Gameplay.unity", PrefabPath="Assets/Prefabs/Gameplay/";
 static Sprite square,circle; static Material mat; static Transform terrain,water,items,mid;
 static Color stone=new Color(.26f,.34f,.37f),cyan=new Color(.2f,.95f,1),gold=new Color(1,.77f,.3f);
 [MenuItem("TIDESHIFT/Build Level 01 Gameplay (new scene only)")]
 public static void Build(){
  if(Application.isPlaying)throw new InvalidOperationException("Stop Play mode first");
  if(File.Exists(ScenePath))throw new InvalidOperationException("Gameplay scene already exists; will not overwrite");
  if(SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Current scene has unsaved changes");
  var scene=EditorSceneManager.OpenScene("Assets/Scenes/SunkenEntrance_Blockout.unity");
  EditorSceneManager.SaveScene(scene,ScenePath);
  square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");MakeCircle();
  terrain=GameObject.Find("Gameplay_Terrain").transform;water=GameObject.Find("Water").transform;items=GameObject.Find("Interactables").transform;mid=GameObject.Find("Background_Mid").transform;
  MakePrefabs();
  UnityEngine.Object.DestroyImmediate(GameObject.Find("Tala Debug HUD"));
  var original=GameObject.Find("Tala");var player=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath+"Tala_Gameplay_Player.prefab"));player.name="Tala";player.transform.position=new Vector3(0,1.1f,0);UnityEngine.Object.DestroyImmediate(original);
  player.GetComponent<TalaPlayer>().respawnBelowY=-15;player.GetComponent<TalaPlayer>().maxAbsX=60;
  var camera=UnityEngine.Object.FindAnyObjectByType<TalaCamera>();camera.target=player.transform;camera.minPosition=new Vector2(-1,-9.5f);
  new GameObject("Level 01 Progress").AddComponent<GameplayProgress>();new GameObject("Gameplay HUD").AddComponent<GameplayHUD>();
  var exit=GameObject.Find("End Gate");UnityEngine.Object.DestroyImmediate(exit.GetComponent<SunkenGoal>());exit.AddComponent<LevelExit>();
  // A reachable optional ledge under the future clocktower, using the original coast.
  Block("Clocktower Hidden Ledge",-2,1.5f,2,.5f);
  Shape("Clocktower Art Placeholder",mid,-2,5,2,3,new Color(.16f,.25f,.3f),-10);
  // Open a switch alcove above the corridor; every remaining solid is explicit.
  Remove("Tunnel Ceiling");Block("Tunnel Ceiling West",23.25f,1.5f,2.5f,13);Block("Tunnel Ceiling East",31.75f,1.5f,4.5f,13);Block("Switch Alcove Roof",27,3.25f,5,9.5f);
  Water("Switch Alcove Water",27,-3.25f,5,3.5f);
  // A small optional waterway below the passage, clear of all collision boxes.
  Remove("Underwater Floor");Block("Underwater Floor West",19.5f,-9.5f,11,1);Block("Underwater Floor East",34.5f,-9.5f,11,1);
  Block("Shell Nook Floor",27,-12.5f,6,1);Block("Shell Nook West",24.5f,-10.5f,1,3);Block("Shell Nook East",29.5f,-10.5f,1,3);Water("Shell Nook Water",27,-10.5f,4,3);
  // Optional high side cave reached from the ascent shaft.
  Remove("Shaft East Wall");Block("Shaft East Wall Lower",40.5f,-7,1,4);Block("Shaft East Wall Upper",40.5f,-1,1,2);
  Block("Ascent Side Cave Floor",42,-5.5f,4,1);Block("Ascent Side Cave End",44,-3.5f,1,3);Water("Ascent Side Cave Water",42,-3.5f,4,3);
  var shards=new[]{new Vector2(-2,2.8f),new Vector2(0,1.2f),new Vector2(3.5f,1.2f),new Vector2(6.4f,2.6f),new Vector2(8,2.6f),new Vector2(10.4f,3.8f),new Vector2(11.8f,3.8f),new Vector2(18,-1),new Vector2(18,-3.5f),new Vector2(18,-6.8f),new Vector2(23,-7),new Vector2(26.7f,-4),new Vector2(28.5f,-7),new Vector2(32.5f,-7),new Vector2(38.7f,-6.5f),new Vector2(38.7f,-3.5f),new Vector2(38.8f,-.7f),new Vector2(43,2)};
  for(int i=0;i<shards.Length;i++){var o=Spawn("TideShard",shards[i]);o.name=$"Tide Shard {i+1:00}";o.GetComponent<TideShard>().SetID($"level01-shard-{i+1:00}");}
  var shells=new[]{new Vector2(-2,3),new Vector2(27,-10.6f),new Vector2(42,-3.5f)};
  for(int i=0;i<shells.Length;i++){var o=Spawn("MemoryShell",shells[i]);o.name=$"Memory Shell {i+1:00}";o.GetComponent<MemoryShell>().SetID($"level01-shell-{i+1:00}");}
  Spawn("WindLift",new Vector2(6.2f,4));Spawn("WindLift",new Vector2(43,2.5f));
  Spawn("BubbleLift",new Vector2(26.7f,-4.5f));Spawn("BubbleLift",new Vector2(38.7f,-4));
  for(int i=0;i<4;i++){var guide=GameObject.Find("Ascent Guide "+i);var position=guide.transform.position;position.x=38.7f;guide.transform.position=position;}
  var current=new GameObject("Ascent Downcurrent — use Bubble Lift");current.transform.SetParent(water);current.transform.position=new Vector3(37,-3.1f);var cb=current.AddComponent<BoxCollider2D>();cb.isTrigger=true;cb.size=new Vector2(6,3.8f);current.AddComponent<WaterCurrent>();
  var g=Spawn("WaterGate",new Vector2(31,-7));var sw=Spawn("WaterGateSwitch",new Vector2(27,-2.7f));sw.GetComponent<WaterGateSwitch>().SetGate(g.GetComponent<WaterGate>());
  foreach(var pos in new[]{new Vector2(23,-8.35f),new Vector2(25.4f,-8.35f),new Vector2(32.8f,-8.35f),new Vector2(35,-5.7f)})Spawn("SeaUrchin",pos);
  Checkpoint("coast",0,1.1f);Checkpoint("dive",18,-6.8f);Checkpoint("ascend",38,-6.7f);Checkpoint("exit",42,1.1f);
  Region("COAST",.5f,1,9,10);Region("JUMP",9.5f,2.5f,9,12);Region("DIVE",18,-4,8,16);Region("Submerged Passage",28,-6.5f,12,13);Region("ASCEND",37,-3,6,12);Region("EXIT",44.5f,1,9,6);Region("ASCEND",42,-3.5f,4,3,"ASCEND Side Cave");
  Label("E  SWITCH ALCOVE",27,-1.9f);Label("OPTIONAL SHELL",27,-11.65f);Label("BUBBLES OVERCOME DOWNCURRENT",37,-4.7f);Label("OPTIONAL SHELL",42,-3.8f);
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("LEVEL01_GAMEPLAY_BUILT");
 }
 static void MakeCircle(){string path="Assets/GameplayGenerated/Circle.png";if(!File.Exists(path)){var tex=new Texture2D(64,64,TextureFormat.RGBA32,false);for(int y=0;y<64;y++)for(int x=0;x<64;x++){float d=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(32,32));tex.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(31.5f-d)));}tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(path);var ti=(TextureImporter)AssetImporter.GetAtPath(path);ti.textureType=TextureImporterType.Sprite;ti.spritePixelsPerUnit=64;ti.alphaIsTransparency=true;ti.SaveAndReimport();}circle=AssetDatabase.LoadAssetAtPath<Sprite>(path);}
 static void MakePrefabs(){
  var root=new GameObject("TideShard");Visual(root,"Diamond",.28f,.28f,cyan,false,45);Visual(root,"Glow",.5f,.5f,new Color(.1f,.9f,1,.16f),true);root.AddComponent<CircleCollider2D>().isTrigger=true;root.GetComponent<CircleCollider2D>().radius=.3f;root.AddComponent<TideShard>();Save(root);
  root=new GameObject("MemoryShell");Visual(root,"Shell",.6f,.42f,new Color(1,.7f,.9f),true);for(int i=0;i<3;i++)Visual(root,"Ridge",.04f,.38f,gold,false,-30+i*30);root.AddComponent<CircleCollider2D>().isTrigger=true;root.GetComponent<CircleCollider2D>().radius=.4f;root.AddComponent<MemoryShell>();Save(root);
  foreach(bool bubble in new[]{false,true}){root=new GameObject(bubble?"BubbleLift":"WindLift");float w=bubble?1.8f:2,h=bubble?6:5;root.AddComponent<BoxCollider2D>();LiftVolume l=bubble?(LiftVolume)root.AddComponent<BubbleLift>():root.AddComponent<WindLift>();l.Configure(w,h,bubble?10:14,bubble?5:7);Visual(root,"Volume",w,h,new Color(bubble?.1f:.8f,.8f,bubble?1:.4f,.10f),false);var ps=new GameObject("Rising Markers");ps.transform.SetParent(root.transform,false);ps.AddComponent<LiftParticles>().Configure(h);for(int i=0;i<9;i++){var v=Visual(ps,"Flow",bubble?.13f:.3f,bubble?.13f:.05f,bubble?new Color(.5f,.9f,1,.5f):new Color(1,.85f,.4f,.5f),bubble);v.transform.localPosition=new Vector3((i%3-1)*w*.3f,-h/2+(i+.5f)*h/9,0);}Save(root);}
  root=new GameObject("WaterGate");root.AddComponent<BoxCollider2D>().size=new Vector2(.45f,4);var vis=Visual(root,"Moving Gate",.45f,4,new Color(.65f,.48f,.25f),false);root.AddComponent<WaterGate>().Configure(vis.transform,root.GetComponent<Collider2D>());Save(root);
  root=new GameObject("WaterGateSwitch");root.AddComponent<CircleCollider2D>().isTrigger=true;root.GetComponent<CircleCollider2D>().radius=1.3f;Visual(root,"Switch",.5f,.5f,gold,false);root.AddComponent<WaterGateSwitch>();Save(root);
  root=new GameObject("SeaUrchin");Visual(root,"Core",.7f,.7f,new Color(.55f,.3f,.65f),true);for(int i=0;i<8;i++){var spike=Visual(root,"Spine",.08f,.5f,new Color(.8f,.45f,.6f),false,i*45);spike.transform.localPosition=Quaternion.Euler(0,0,i*45)*Vector3.up*.38f;}root.AddComponent<CircleCollider2D>().isTrigger=true;root.GetComponent<CircleCollider2D>().radius=.55f;root.AddComponent<SeaUrchinHazard>();Save(root);
  root=new GameObject("GameplayCheckpoint");root.AddComponent<BoxCollider2D>().isTrigger=true;root.GetComponent<BoxCollider2D>().size=new Vector2(1.5f,1.5f);root.AddComponent<GameplayCheckpoint>();Visual(root,"Checkpoint Marker",.12f,.65f,new Color(.4f,1,.6f,.6f),false);Save(root);
  var original=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Tala/Prefabs/Tala_Player.prefab");root=(GameObject)PrefabUtility.InstantiatePrefab(original);root.name="Tala_Gameplay_Player";root.AddComponent<TalaGameplayAdapter>();root.AddComponent<PlayerVitality>();root.AddComponent<PlayerInteraction>();Save(root);
 }
 static void Save(GameObject o){PrefabUtility.SaveAsPrefabAsset(o,PrefabPath+o.name+".prefab");UnityEngine.Object.DestroyImmediate(o);}
 static GameObject Spawn(string n,Vector2 p){var o=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath+n+".prefab"));o.transform.SetParent(items);o.transform.position=p;return o;}
 static GameObject Visual(GameObject root,string n,float w,float h,Color c,bool round,float angle=0){var o=Shape(n,root.transform,0,0,w,h,c,6);o.transform.localPosition=Vector3.zero;o.transform.localRotation=Quaternion.Euler(0,0,angle);if(round)o.GetComponent<SpriteRenderer>().sprite=circle;return o;}
 static GameObject Shape(string n,Transform parent,float x,float y,float w,float h,Color c,int order){var o=new GameObject(n);o.transform.SetParent(parent);o.transform.position=new Vector3(x,y,0);o.transform.localScale=new Vector3(w,h,1);var s=o.AddComponent<SpriteRenderer>();s.sprite=square;s.sharedMaterial=mat;s.color=c;s.sortingOrder=order;return o;}
 static void Block(string n,float x,float y,float w,float h){Shape(n,terrain,x,y,w,h,stone,0).AddComponent<BoxCollider2D>();}
 static void Water(string n,float x,float y,float w,float h){var o=Shape(n,water,x,y,w,h,new Color(.04f,.4f,.53f,.45f),-5);o.AddComponent<BoxCollider2D>().isTrigger=true;o.AddComponent<TalaWater>();}
 static void Remove(string n){UnityEngine.Object.DestroyImmediate(GameObject.Find(n));}
 static void Checkpoint(string id,float x,float y){var o=Spawn("GameplayCheckpoint",new Vector2(x,y));o.name="Checkpoint "+id;o.GetComponent<GameplayCheckpoint>().Configure(id,Vector2.zero);}
 static void Region(string n,float x,float y,float w,float h,string objectName=null){var o=new GameObject("Region "+(objectName??n));o.transform.SetParent(items);o.transform.position=new Vector3(x,y);var c=o.AddComponent<BoxCollider2D>();c.isTrigger=true;c.size=new Vector2(w,h);o.AddComponent<RegionVolume>().SetName(n);}
 static void Label(string text,float x,float y){var o=new GameObject(text);o.transform.SetParent(mid);o.transform.position=new Vector3(x,y);var t=o.AddComponent<TextMesh>();t.text=text;t.anchor=TextAnchor.MiddleCenter;t.characterSize=.07f;t.fontSize=32;t.color=new Color(.6f,.8f,.8f);o.GetComponent<MeshRenderer>().sortingOrder=5;}
}
}
