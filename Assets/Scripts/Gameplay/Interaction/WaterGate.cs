using System.Collections;
using UnityEngine;
namespace Tideshift.Gameplay {
public sealed class WaterGate:MonoBehaviour {
 [SerializeField] string uniqueId="level01-watergate";[SerializeField,Min(.1f)] float openingDuration=1.2f;[SerializeField] float liftDistance=4.5f;
 [SerializeField] Transform movingVisual;[SerializeField] Collider2D blocker;
 Vector3 closedPosition;public string ID=>uniqueId;public bool IsOpen {get;private set;}public bool IsOpening {get;private set;}public int ActivationCount {get;private set;}
 public Collider2D Blocker=>blocker;public void Configure(Transform visual,Collider2D c){movingVisual=visual;blocker=c;}
 void Awake(){closedPosition=movingVisual.localPosition;}
 void Start(){if(GameplayProgress.Instance.IsGateOpen(uniqueId))Finish();}
 public bool Activate(){if(IsOpen || IsOpening)return false;IsOpening=true;ActivationCount++;GameplayProgress.Instance.OpenGate(uniqueId);StartCoroutine(Open());return true;}
 IEnumerator Open(){float time=0;while(time<openingDuration){time+=Time.deltaTime;float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(time/openingDuration));movingVisual.localPosition=closedPosition+Vector3.up*(liftDistance*t);yield return null;}Finish();}
 void Finish(){movingVisual.localPosition=closedPosition+Vector3.up*liftDistance;blocker.enabled=false;IsOpening=false;IsOpen=true;}
 void OnDrawGizmos(){Gizmos.color=IsOpen?Color.green:Color.red;if(blocker)Gizmos.DrawWireCube(blocker.bounds.center,blocker.bounds.size);}
}
}
