using UnityEngine;
namespace Tideshift.Gameplay {public sealed class LiftParticles:MonoBehaviour {
 [SerializeField] float height=5,speed=1.8f;public void Configure(float h){height=h;}
 void Update(){for(int i=0;i<transform.childCount;i++){var t=transform.GetChild(i);var p=t.localPosition;p.y+=speed*Time.deltaTime;if(p.y>height*.5f)p.y=-height*.5f;t.localPosition=p;}}
}}
