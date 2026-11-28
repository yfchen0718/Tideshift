using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(BoxCollider2D))] public sealed class RegionVolume:MonoBehaviour {
 [SerializeField] string regionName;public string RegionName=>regionName;public void SetName(string value){regionName=value;}
 public bool Contains(Vector2 p)=>GetComponent<BoxCollider2D>().OverlapPoint(p);
 void OnDrawGizmosSelected(){Gizmos.color=new Color(.6f,.8f,1);var b=GetComponent<BoxCollider2D>();Gizmos.DrawWireCube(b.bounds.center,b.bounds.size);}
}
}
