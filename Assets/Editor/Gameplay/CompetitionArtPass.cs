using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.SceneManagement;using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class CompetitionArtPass {
 static Transform root;static Material mat;static int count;
 static readonly System.Collections.Generic.Dictionary<string,Material> materials=new System.Collections.Generic.Dictionary<string,Material>();
 static Material MaterialFor(string key){if(materials.TryGetValue(key,out var m))return m;const string dir="Assets/Materials/EnvironmentV1";Directory.CreateDirectory(dir);AssetDatabase.Refresh();string path=dir+"/"+key+".mat";m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(m,path);}m.mainTexture=S(key).texture;EditorUtility.SetDirty(m);materials[key]=m;return m;}
 static Sprite S(string n)=>AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/EnvironmentV1/"+n+".png");
 public static void Apply(){var scene=SceneManager.GetActiveScene();if(Application.isPlaying||scene.isDirty||scene.path!=CompetitionRouteBuilder.ScenePath||GameObject.Find("Competition Environment Art"))throw new Exception("Requires saved stopped competition scene without art pass.");
 foreach(string path in Directory.GetFiles("Assets/Art/EnvironmentV1","*.png")){var ti=(TextureImporter)AssetImporter.GetAtPath(path);ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.spritePixelsPerUnit=256;ti.alphaIsTransparency=true;ti.mipmapEnabled=false;ti.textureCompression=TextureImporterCompression.Uncompressed;var settings=new TextureImporterSettings();ti.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;ti.SetTextureSettings(settings);ti.SaveAndReimport();}
 foreach(string key in new[]{"Wall","Top","Platform","Arch","GateFrame","GateInsert","Wind","Bubble","Switch"})if(!S(key))throw new Exception("Missing existing sprite "+key);
 string before=Signature();root=new GameObject("Competition Environment Art").transform;mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");count=0;
 var route=UnityEngine.Object.FindAnyObjectByType<FirstMazeRoute>();var room=UnityEngine.Object.FindAnyObjectByType<ReservoirRoom>();var flow=UnityEngine.Object.FindAnyObjectByType<RestoredMazeFlow>();var wind=UnityEngine.Object.FindAnyObjectByType<DirectionalWind>();
 foreach(var c in UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include)){
 if(c.isTrigger||!c.enabled||c.GetComponentInParent<TalaPlayer>()||c.name=="Cloud top platform")continue;
 bool future=c.transform.IsChildOf(room.returnBridge.transform)||c.transform.IsChildOf(flow.sealShortcut.transform);
 if(!c.gameObject.activeInHierarchy&&!future)continue;
 var old=c.GetComponent<SpriteRenderer>();if(!old)continue;
 // Collider bounds are empty for inactive bridges: derive the box's world geometry directly.
 Vector3 center=c.transform.TransformPoint(c.offset);Vector3 size=Vector3.Scale(c.size,c.transform.lossyScale);size.x=Mathf.Abs(size.x);size.y=Mathf.Abs(size.y);
 bool gate=c==route.exitBlocker;old.enabled=false;
 var visual=Place(gate?"GateInsert":"Wall",center,size.x,size.y,gate?5:2,!gate,c.transform);
 if(!gate){visual.color=center.y< -10?new Color(.60f,.60f,.48f):new Color(.88f,.92f,.85f);if(size.x>1.8f){var rim=Place("Top",center+Vector3.up*(size.y/2-Mathf.Min(.35f,size.y)/2),size.x,Mathf.Min(.35f,size.y),3,true,c.transform);rim.color=visual.color;if(c==route.drain.shaftCover){var v=rim.gameObject.AddComponent<ColliderArtVisibility>();v.source=c;}}}
 if(c==route.drain.shaftCover){var visibility=visual.gameObject.AddComponent<ColliderArtVisibility>();visibility.source=c;}
 }
 foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>())if(t.name.StartsWith("Walking edge /")){var sr=t.GetComponent<SpriteRenderer>();if(sr)sr.enabled=false;}
 Place("GateFrame",route.exit.position+Vector3.up*.1f,2.6f,3.5f,6,false,root);
 foreach(var lift in UnityEngine.Object.FindObjectsByType<LiftVolume>()){
 var b=lift.GetComponent<BoxCollider2D>().bounds;float h=lift is WindLift?1.9f:1.45f;Place(lift is WindLift?"Wind":"Bubble",new Vector3(b.center.x,b.min.y+h*.5f),h*.72f,h,4,false,root);
 }
 Place("Wind",new Vector3(10.6f,3.6f),1.1f,1.8f,4,false,root);
 foreach(var lever in new[]{wind.lever,room.pump,room.bridgeSwitch}){lever.GetComponent<SpriteRenderer>().enabled=false;Place("Switch",lever.position,1.25f,1.25f,5,false,lever);}
 // Keep large architectural forms behind the taller Tala; no art carries collision.
 foreach(var q in new[]{new Vector3(1,2.5f),new Vector3(9,4),new Vector3(44,3),new Vector3(59,-1),new Vector3(75,1)}){var a=Place("Arch",q,5,7, -8,false,root);a.color=new Color(.45f,.62f,.65f);}
 var far=GameObject.Find("Background_Far");if(far)foreach(var sr in far.GetComponentsInChildren<SpriteRenderer>())sr.color=new Color(.18f,.34f,.40f);
 if(before!=Signature())throw new Exception("Physics changed during visual pass; not saved.");
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllText("../Reports/ReservoirWind/art-pass.txt","Existing EnvironmentV1 sprites placed: "+count+"\nCollider signature unchanged: true\nNo new textures, no collision changes.\n");}
 static SpriteRenderer Place(string key,Vector3 pos,float w,float h,int order,bool tiled,Transform parent){var o=new GameObject(key+" / competition art");o.transform.position=pos;var sr=o.AddComponent<SpriteRenderer>();sr.sprite=S(key);sr.sharedMaterial=MaterialFor(key);sr.sortingOrder=order;if(tiled){sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(w,h);}else o.transform.localScale=new Vector3(w/sr.sprite.bounds.size.x,h/sr.sprite.bounds.size.y,1);o.transform.SetParent(parent,true);count++;return sr;}
 static string Signature()=>string.Join("\n",UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsInactive.Include).OrderBy(c=>c.GetEntityId().ToString()).Select(c=>c.GetEntityId()+":"+c.transform.position+":"+c.transform.lossyScale+":"+c.enabled+":"+c.isTrigger));
}
}
