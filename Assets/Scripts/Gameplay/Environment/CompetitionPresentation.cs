using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift.Gameplay {
// Presentation only: all water heights and interaction areas remain on the existing colliders.
[DefaultExecutionOrder(1200)] public sealed class CompetitionPresentation:MonoBehaviour {
 public ReservoirRoom reservoir;
 public static bool DebugLabels {get;private set;}
 readonly List<WaterLayer> layers=new List<WaterLayer>();TextMesh[] labels;LineRenderer seam;RainCrossing rain;bool lastDebug;
 sealed class WaterLayer {public BoxCollider2D volume;public SpriteRenderer original;public Mesh mesh;public Vector3[] vertices;public Color[] colors;public Bounds last;}
 void Start(){
  DebugLabels=false;labels=FindObjectsByType<TextMesh>(FindObjectsInactive.Include);SetLabels(false);
  rain=FindAnyObjectByType<RainCrossing>();if(rain){var go=new GameObject("Connected rain seam / visual");go.transform.SetParent(transform,false);seam=go.AddComponent<LineRenderer>();seam.sharedMaterial=new Material(Shader.Find("Sprites/Default"));seam.positionCount=2;seam.startWidth=seam.endWidth=.09f;seam.sortingOrder=4;}
  if(!reservoir)return;AddLayer(reservoir.water);AddLayer(reservoir.receiver);AddLayer(reservoir.originalDrain.upperWater);
 }
 void AddLayer(Transform water){if(!water||!water.TryGetComponent<BoxCollider2D>(out var box)||!water.TryGetComponent<SpriteRenderer>(out var source))return;
  var node=new GameObject(water.name+" / depth gradient");node.transform.SetParent(transform,false);var mesh=new Mesh{name=water.name+" depth gradient",hideFlags=HideFlags.DontSave};mesh.MarkDynamic();var f=node.AddComponent<MeshFilter>();f.sharedMesh=mesh;var renderer=node.AddComponent<MeshRenderer>();var mat=new Material(Shader.Find("Sprites/Default"));mat.mainTexture=Texture2D.whiteTexture;renderer.sharedMaterial=mat;renderer.sortingLayerID=source.sortingLayerID;renderer.sortingOrder=source.sortingOrder;var layer=new WaterLayer{volume=box,original=source,mesh=mesh,vertices=new Vector3[22],colors=new Color[22]};var uv=new Vector2[22];for(int i=0;i<uv.Length;i++)uv[i]=Vector2.one*.5f;mesh.vertices=layer.vertices;mesh.uv=uv;int[] tris=new int[60];for(int i=0;i<10;i++){int q=i*6,v=i*2;tris[q]=v;tris[q+1]=v+2;tris[q+2]=v+1;tris[q+3]=v+1;tris[q+4]=v+2;tris[q+5]=v+3;}mesh.triangles=tris;source.enabled=false;layers.Add(layer);
 }
 void Update(){if(Keyboard.current!=null&&Keyboard.current.f3Key.wasPressedThisFrame)DebugLabels=!DebugLabels;if(lastDebug!=DebugLabels){lastDebug=DebugLabels;SetLabels(DebugLabels);}}
 void SetLabels(bool show){foreach(var label in labels)if(label&&label.TryGetComponent<Renderer>(out var r))r.enabled=show;}
 void LateUpdate(){foreach(var l in layers)UpdateWater(l);if(seam&&rain){seam.enabled=rain.Connected;if(seam.enabled){var left=rain.leftRain.bounds;var right=rain.rightRain.bounds;float x=(left.max.x+right.min.x)*.5f;seam.SetPosition(0,new Vector3(x,Mathf.Max(left.min.y,right.min.y)+.1f));seam.SetPosition(1,new Vector3(x,Mathf.Min(left.max.y,right.max.y)-.1f));float a=.32f+.18f*Mathf.Sin(Time.time*4);seam.startColor=new Color(.65f,1,.95f,a);seam.endColor=new Color(.65f,1,.95f,a*.3f);}}}
 void UpdateWater(WaterLayer l){if(!l.volume||!l.mesh)return;var b=l.volume.bounds;if(b.size.y<=.001f){l.mesh.Clear();return;}float top=b.max.y,bottom=b.min.y;for(int i=0;i<=10;i++){float t=i/10f;float y=Mathf.Lerp(bottom,top,t);float depth=Mathf.Clamp01((top-y)/4f);Color color=Color.Lerp(new Color(.25f,.66f,.59f,.13f),new Color(.055f,.31f,.32f,.50f),Mathf.SmoothStep(0,1,depth));l.vertices[i*2]=transform.InverseTransformPoint(new Vector3(b.min.x,y,0));l.vertices[i*2+1]=transform.InverseTransformPoint(new Vector3(b.max.x,y,0));l.colors[i*2]=l.colors[i*2+1]=color;}l.mesh.vertices=l.vertices;l.mesh.colors=l.colors;l.mesh.RecalculateBounds();}
 void OnDestroy(){foreach(var l in layers)if(l.mesh)Destroy(l.mesh);if(seam&&seam.sharedMaterial)Destroy(seam.sharedMaterial);}
}}
