using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Tideshift.Gameplay;
using System.IO;
using System.Linq;
namespace Tideshift.Editor {
public static class DrainageRoomBuilder {
 public const string Path="Assets/Scenes/SunkenEntrance_DrainageRoom.unity";
 public static void Build(){if(Application.isPlaying||SceneManager.GetActiveScene().isDirty||File.Exists(Path))throw new System.Exception("Protect scene: stop/save; target must be new.");
 var scene=EditorSceneManager.OpenScene("Assets/Scenes/SunkenEntrance_Drainage.unity");EditorSceneManager.SaveScene(scene,Path,true);scene=EditorSceneManager.OpenScene(Path);
 var d=Object.FindAnyObjectByType<DrainageSlice>();d.showStatus=false;
 // The offline handoff ends at the first mud landing; do not pretend this is the maze exit.
 Object.DestroyImmediate(GameObject.Find("End Gate"));
 foreach(var t in d.GetComponentsInChildren<Transform>().ToArray())if(t&&(t.name=="Climbable vine"||t.name=="Vine leaf")&&t.position.x>69)Object.DestroyImmediate(t.gameObject);
 foreach(string n in new[]{"Mud step","Vine ledge","Exit ledge","LOWER VINES  >  EXIT"}){var o=GameObject.Find(n);if(o)Object.DestroyImmediate(o);}
 var vine=Object.FindAnyObjectByType<VineClimber>();vine.vines=d.GetComponentsInChildren<BoxCollider2D>().Where(c=>c.name=="Climbable vine").ToArray();
 // Extend the shaft vine to the upper lip, making the return climb useful and reachable.
 var v=vine.vines[0].transform;v.position=new Vector3(64,-6.7f);v.localScale=new Vector3(.22f,8.8f,1);
 var hud=Object.FindAnyObjectByType<GameplayHUD>();if(hud)hud.enabled=false;
 foreach(var label in d.GetComponentsInChildren<TextMesh>())label.gameObject.SetActive(false);
 var progress=Object.FindAnyObjectByType<GameplayProgress>();var so=new SerializedObject(progress);so.FindProperty("saveSlot").stringValue="drainage-room-v2";so.ApplyModifiedPropertiesWithoutUndo();
 var view=d.gameObject.AddComponent<DrainageRoomView>();var sea=GameObject.Find("Outer sea - constant").transform;view.waterBodies=new[]{sea,d.upperWater,d.lowerWater};
 var seaLine=new GameObject("Sea base waterline");seaLine.transform.SetParent(d.transform);seaLine.transform.position=new Vector3(51,0);seaLine.transform.localScale=new Vector3(6,.025f,1);var sr=seaLine.AddComponent<SpriteRenderer>();var sample=d.surface.GetComponent<SpriteRenderer>();sr.sprite=sample.sprite;sr.sharedMaterial=sample.sharedMaterial;sr.sortingOrder=3;view.waterlines=new[]{seaLine.transform,d.surface,d.lowerSurface};
 // Two corridor end markers, not an exit/completion trigger.
 var marker=new GameObject("First lower mud landing");marker.transform.SetParent(d.transform);marker.transform.position=new Vector3(67,-11.8f);marker.transform.localScale=new Vector3(1,.06f,1);var ms=marker.AddComponent<SpriteRenderer>();ms.sprite=sample.sprite;ms.sharedMaterial=sample.sharedMaterial;ms.color=new Color(.8f,.65f,.35f);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
}
}
