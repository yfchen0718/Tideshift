using UnityEngine;
namespace Tideshift.Gameplay {
 public sealed class HealthDisplay : MonoBehaviour {
  PlayerVitality hp;Texture2D drop;
  void Start(){hp=FindAnyObjectByType<PlayerVitality>();drop=new Texture2D(32,40,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};for(int y=0;y<40;y++)for(int x=0;x<32;x++){float nx=(x-15.5f)/13f,ny=(y-14f)/13f;bool round=nx*nx+ny*ny<1f&&y<19;bool tip=y>=14&&y<37&&Mathf.Abs(nx)<(37-y)/23f;drop.SetPixel(x,y,round||tip?Color.white:Color.clear);}drop.Apply();}
  void OnDestroy(){if(drop)Destroy(drop);}
  void OnGUI(){if(!hp||!drop)return;var matrix=GUI.matrix;var c=GUI.color;GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));GUI.color=new Color(.035f,.12f,.14f,.9f);GUI.DrawTexture(new Rect(20,20,150,42),Texture2D.whiteTexture);for(int i=0;i<hp.MaximumHP;i++){GUI.color=i<hp.HP?new Color(.45f,.9f,.94f):new Color(.27f,.37f,.39f,.7f);GUI.DrawTexture(new Rect(31+i*43,25,24,31),drop);}GUI.color=c;GUI.matrix=matrix;}
 }
}
