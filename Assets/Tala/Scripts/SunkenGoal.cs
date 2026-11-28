using UnityEngine;
namespace Tideshift {
public sealed class SunkenGoal:MonoBehaviour {
 public bool Reached {get;private set;}
 void OnTriggerStay2D(Collider2D c){var p=c.GetComponent<TalaPlayer>();if(p && !p.InWater && p.Grounded)Reached=true;}
 void OnGUI(){if(!Reached)return;GUI.matrix=Matrix4x4.Scale(Vector3.one*(Screen.width/1280f));GUI.Box(new Rect(440,225,400,70),"SUNKEN ENTRANCE — ROUTE COMPLETE\nR: return to start");}
}
}
