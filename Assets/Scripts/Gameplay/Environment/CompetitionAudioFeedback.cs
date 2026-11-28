using System;
using UnityEngine;
namespace Tideshift.Gameplay {
// Local sound feedback only; gameplay state remains authoritative.
public sealed class CompetitionAudioFeedback:MonoBehaviour {
 public ReservoirRoom reservoir; public AudioClip shellClip,gateClip;
 AudioSource effects,flow;AudioClip splash,waterLoop;TalaPlayer player;RestoredMazeFlow memories;
 bool wasWet;int previousShells;ReservoirRoom.Stage previousStage;int previousDrain;
 void Start(){player=FindAnyObjectByType<TalaPlayer>();memories=FindAnyObjectByType<RestoredMazeFlow>();if(!player||!memories||!reservoir){enabled=false;return;}
  effects=gameObject.AddComponent<AudioSource>();effects.playOnAwake=false;effects.spatialBlend=0;effects.volume=.35f;
  flow=gameObject.AddComponent<AudioSource>();flow.playOnAwake=false;flow.loop=true;flow.spatialBlend=0;flow.volume=.11f;
  splash=MakeWater("Water entry",.45f,false);waterLoop=MakeWater("Water flow",1f,true);flow.clip=waterLoop;
  wasWet=player.InWater;previousShells=memories.Memories;previousStage=reservoir.Phase;previousDrain=reservoir.originalDrain.Phase;
 }
 void Update(){if(player.InWater!=wasWet){wasWet=player.InWater;effects.PlayOneShot(splash);}
  int count=memories.Memories;if(count>previousShells&&shellClip)effects.PlayOneShot(shellClip);previousShells=count;
  var stage=reservoir.Phase;int drain=reservoir.originalDrain.Phase;
  if(((stage==ReservoirRoom.Stage.Isolating&&previousStage!=stage)||(drain==1&&previousDrain!=drain&&stage!=ReservoirRoom.Stage.Draining))&&gateClip)effects.PlayOneShot(gateClip,.65f);
  previousStage=stage;previousDrain=drain;
  bool flowing=stage==ReservoirRoom.Stage.Draining||drain==2;if(flowing&&!flow.isPlaying)flow.Play();else if(!flowing&&flow.isPlaying)flow.Stop();
 }
 AudioClip MakeWater(string label,float duration,bool loop){const int rate=22050;int n=Mathf.RoundToInt(rate*duration);var data=new float[n];var random=new System.Random(loop?31:17);float smooth=0;for(int i=0;i<n;i++){float t=i/(float)rate;float noise=(float)(random.NextDouble()*2-1);smooth=Mathf.Lerp(smooth,noise,loop?.055f:.20f);float envelope=loop?Mathf.Min(1,Mathf.Min(i,n-1-i)/220f):Mathf.Exp(-t*8f)*Mathf.Min(1,t*35f);data[i]=smooth*envelope*(loop?.36f:.75f);}var c=AudioClip.Create(label,n,1,rate,false);c.SetData(data,0);return c;}
 void OnDestroy(){if(splash)Destroy(splash);if(waterLoop)Destroy(waterLoop);}
}}
