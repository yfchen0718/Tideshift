#if UNITY_EDITOR
using UnityEngine;
using System.IO;
namespace Tideshift.Gameplay {
public sealed class DrainageCapture:MonoBehaviour {
 public string folder;float next;int frame;bool started;float start;
 void LateUpdate(){var d=FindAnyObjectByType<DrainageSlice>();if(!d)return;if(!started&&d.Phase==1){started=true;start=Time.time;Directory.CreateDirectory(folder);}if(!started||Time.time-start>22||Time.time<next)return;next=Time.time+.1f;
 var cam=Camera.main;var rt=RenderTexture.GetTemporary(960,540,24);var old=cam.targetTexture;var prev=RenderTexture.active;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var tex=new Texture2D(960,540,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,960,540),0,0);tex.Apply();File.WriteAllBytes(System.IO.Path.Combine(folder,(frame++).ToString("D5")+".png"),tex.EncodeToPNG());Destroy(tex);cam.targetTexture=old;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);
 }
}
}
#endif
