using System.Collections;
using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(Collider2D))] public abstract class PersistentCollectible:MonoBehaviour {
 [SerializeField] string uniqueId;[SerializeField,Min(.05f)] float collectDuration=.25f;[SerializeField] float floatDistance=.6f;
 protected abstract bool IsShell {get;}public string ID=>uniqueId;public bool Collected {get;private set;}
 public void SetID(string id){uniqueId=id;}
 void Start(){if(GameplayProgress.Instance.Has(uniqueId,IsShell)){Collected=true;gameObject.SetActive(false);}}
 void OnTriggerEnter2D(Collider2D c){var p=c.GetComponentInParent<TalaGameplayAdapter>();if(p)TryCollect();}
 public bool TryCollect(){if(Collected || !GameplayProgress.Instance.Collect(uniqueId,IsShell))return false;Collected=true;GetComponent<Collider2D>().enabled=false;StartCoroutine(CollectEffect());return true;}
 IEnumerator CollectEffect(){var start=transform.position;var scale=transform.localScale;var rs=GetComponentsInChildren<SpriteRenderer>();var colors=new Color[rs.Length];for(int i=0;i<rs.Length;i++)colors[i]=rs[i].color;float elapsed=0;
  while(elapsed<collectDuration){elapsed+=Time.deltaTime;float t=Mathf.Clamp01(elapsed/collectDuration);transform.position=start+Vector3.up*(floatDistance*t);transform.localScale=scale*(1-t)*(IsShell?1+.45f*Mathf.Sin(t*Mathf.PI):1);if(IsShell)transform.Rotate(0,0,180*Time.deltaTime);for(int i=0;i<rs.Length;i++){var col=colors[i];col.a*=1-t;rs[i].color=col;}yield return null;}gameObject.SetActive(false);
 }
 void OnDrawGizmos(){Gizmos.color=IsShell?new Color(1,.6f,.9f):Color.cyan;Gizmos.DrawWireSphere(transform.position,IsShell?.5f:.28f);}
}
}
