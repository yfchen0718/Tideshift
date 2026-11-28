using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class EnvironmentArtBuilder {
 const string Root="Assets/Art/EnvironmentV1/", Output="Assets/Scenes/SunkenEntrance_ArtV1.unity";
 static Material mat; static Transform art; static int count;
 static Sprite S(string n)=>AssetDatabase.LoadAssetAtPath<Sprite>(Root+n+".png");
 [MenuItem("TIDESHIFT/Art/Build Environment V1 (new scene)")]
 public static void Build(){
 if(Application.isPlaying||SceneManager.GetActiveScene().isDirty)throw new Exception("Stop Play and save current scene first.");
 if(File.Exists(Output))throw new Exception("Art scene already exists; preserving it.");
 foreach(string p in Directory.GetFiles(Root,"*.png")){
 var ti=(TextureImporter)AssetImporter.GetAtPath(p);ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.spritePixelsPerUnit=256;ti.alphaIsTransparency=true;ti.mipmapEnabled=false;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.maxTextureSize=2048;ti.wrapMode=TextureWrapMode.Clamp;ti.filterMode=FilterMode.Bilinear;
 var st=new TextureImporterSettings();ti.ReadTextureSettings(st);st.spriteMeshType=SpriteMeshType.FullRect;st.spriteAlignment=(int)SpriteAlignment.Center;ti.SetTextureSettings(st);ti.SaveAndReimport();}
 var scene=EditorSceneManager.OpenScene("Assets/Scenes/SunkenEntrance_Expanded.unity",OpenSceneMode.Single);
 EditorSceneManager.SaveScene(scene,Output,true);scene=EditorSceneManager.OpenScene(Output,OpenSceneMode.Single);
 string before=PhysicsSignature();
 mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");art=new GameObject("Environment Art V1 / visual only").transform;count=0;
 var terrain=GameObject.Find("Gameplay_Terrain");
 foreach(var old in terrain.GetComponentsInChildren<SpriteRenderer>()){
 var b=old.bounds;old.enabled=false;bool wet=b.center.y < -5;
 var sr=Place("Wall",b.center,b.size.x,b.size.y,0,true);sr.color=wet?new Color(.62f,.81f,.82f):Color.white;
 if(!old.name.Contains("Ruin wall")&&b.size.x>2&&b.size.y<5){var top=Place("Platform",new Vector3(b.center.x,b.max.y-.375f,0),b.size.x,.75f,1,true);top.color=sr.color;}
 }
 foreach(var lift in UnityEngine.Object.FindObjectsByType<LiftVolume>(FindObjectsSortMode.None)){
 var b=lift.GetComponent<BoxCollider2D>().bounds;string key=lift is BubbleLift?"Bubble":"Wind";float height=key=="Bubble"?1.6f:2;
 var body=Place(key,new Vector3(b.center.x,b.min.y+height/2,0),S(key).bounds.size.x/S(key).bounds.size.y*height,height,2,false);
 body.transform.SetParent(lift.transform,true);
 var vol=lift.transform.Find("Volume");if(vol){var sr=vol.GetComponent<SpriteRenderer>();if(sr){var col=sr.color;col.a=.08f;sr.color=col;}}
 }
 foreach(var gate in UnityEngine.Object.FindObjectsByType<WaterGate>(FindObjectsSortMode.None)){
 var moving=gate.transform.Find("Moving Gate");var old=moving.GetComponent<SpriteRenderer>();old.enabled=false;
 var b=gate.GetComponent<BoxCollider2D>();float h=b.size.y;
 var frame=Place("GateFrame",gate.transform.position,3,h+1,2,false);frame.transform.rotation=gate.transform.rotation;
 var insert=Place("GateInsert",gate.transform.position,1.8f,h,1,false);insert.transform.rotation=gate.transform.rotation;insert.transform.SetParent(moving,true);
 }
 foreach(var sw in UnityEngine.Object.FindObjectsByType<WaterGateSwitch>(FindObjectsSortMode.None)){
 var old=sw.GetComponentInChildren<SpriteRenderer>();if(old)old.enabled=false;
 var vis=Place("Switch",sw.transform.position,1.25f,1.4f,3,false);vis.transform.SetParent(sw.transform,true);
 }
 // Architectural rhythm remains behind all gameplay and never adds collision.
 for(int i=0;i<10;i++)Place("Arch",new Vector3(5+i*7,2.5f,0),4,5,-8,false).color=new Color(.62f,.77f,.78f);
 for(int lane=0;lane<5;lane++)for(int j=0;j<11;j++)Place("Arch",new Vector3(216+j*18,-30-lane*24,0),4,6,-8,false).color=new Color(.30f,.58f,.63f);
 var exit=UnityEngine.Object.FindAnyObjectByType<LevelExit>();if(exit){var old=exit.GetComponent<SpriteRenderer>();if(old)old.enabled=false;Place("GateFrame",exit.transform.position+Vector3.up*.5f,3,4,2,false);}
 var far=GameObject.Find("Background_Far");foreach(var sr in far.GetComponentsInChildren<SpriteRenderer>())sr.color=new Color(.13f,.31f,.38f);
 // Reusable visual prefabs; gameplay prefabs remain unchanged.
 Directory.CreateDirectory("Assets/Prefabs/EnvironmentV1");
 foreach(string p in Directory.GetFiles(Root,"*.png")){string n=Path.GetFileNameWithoutExtension(p);var go=new GameObject(n);var sr=go.AddComponent<SpriteRenderer>();sr.sprite=S(n);sr.sharedMaterial=mat;PrefabUtility.SaveAsPrefabAsset(go,"Assets/Prefabs/EnvironmentV1/"+n+".prefab");UnityEngine.Object.DestroyImmediate(go);}
 if(before!=PhysicsSignature())throw new Exception("Physics changed unexpectedly; art scene not saved.");
 EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
 Directory.CreateDirectory("../Reports/EnvironmentArt");File.WriteAllText("../Reports/EnvironmentArt/build.txt","Art scene: "+Output+"\nVisual instances: "+count+"\nPhysics signature unchanged: true\nPrefab count: 14\n");Debug.Log("ENVIRONMENT_ART_READY "+count);
 }
 static SpriteRenderer Place(string key,Vector3 p,float w,float h,int order,bool tiled){var go=new GameObject(key+" Art");go.transform.SetParent(art);go.transform.position=p;var sr=go.AddComponent<SpriteRenderer>();sr.sprite=S(key);sr.sharedMaterial=mat;sr.sortingOrder=order;if(tiled){sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(w,h);}else go.transform.localScale=new Vector3(w/sr.sprite.bounds.size.x,h/sr.sprite.bounds.size.y,1);count++;return sr;}
 static string PhysicsSignature()=>string.Join("\n",UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.InstanceID).Select(c=>c.GetEntityId().ToString()+":"+c.bounds+":"+c.isTrigger+":"+c.enabled));
}
}
