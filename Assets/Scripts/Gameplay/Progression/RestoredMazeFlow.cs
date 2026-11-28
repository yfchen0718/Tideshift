using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift.Gameplay {
// Progression/presentation for the restored slice, using the existing save, collectibles and player.
public sealed class RestoredMazeFlow:MonoBehaviour {
 public FirstMazeRoute route;public Transform echoTablet;public GameObject sealShortcut;
 public string[] shellIDs;public string[] shellRegions={"LAND PLATFORMS","EAST RAIN BANK","SEA FLOOR"};
 public float echoReach=1.8f;
 public BoxCollider2D shortcutVine;public Transform shortcutStem;public Vector2 shortVineSize=new Vector2(.9f,7.5f);public float shortcutExtraHeight=8;
 public int Memories {get{int n=0;if(!GameplayProgress.Instance)return 0;foreach(var id in shellIDs)if(GameplayProgress.Instance.Has(id,true))n++;return n;}}
 public bool NearEcho=>player&&Vector2.Distance(player.Body.position,echoTablet.position)<echoReach;
 TalaPlayer player;TideDashAbility dash;GUIStyle text;
 void Start(){player=FindAnyObjectByType<TalaPlayer>();dash=player.GetComponent<TideDashAbility>();Refresh();}
 void Update(){Refresh();if(!RoomInteractionGuide.Handles(this)&&NearEcho&&Keyboard.current!=null&&Keyboard.current.eKey.wasPressedThisFrame)TryAwaken();}
 void Refresh(){if(sealShortcut)sealShortcut.SetActive(route.HasSeal);if(shortcutVine){float extra=route.HasSeal?shortcutExtraHeight:0;shortcutVine.size=new Vector2(shortVineSize.x,shortVineSize.y+extra);shortcutVine.offset=new Vector2(0,extra/2);if(shortcutStem){shortcutStem.localPosition=new Vector3(0,extra/2);shortcutStem.localScale=new Vector3(.18f,shortVineSize.y+extra,1);}}}
 public bool TryAwaken(){return NearEcho&&Memories==shellIDs.Length&&GameplayProgress.Instance.OpenGate(dash.unlockID);}
 void OnGUI(){if(!player||RoomInteractionGuide.Handles(this))return;if(text==null)text=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};text.normal.textColor=new Color(.87f,.96f,.93f);var matrix=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
  string message="MEMORIES "+Memories+" / 3    "+(dash.Unlocked?"SHIFT / TIDE DASH":"TIDE DASH / DORMANT");
  if(NearEcho){message=Memories==3?(dash.Unlocked?"TIDE DASH AWAKENED — return to the amber drain lever":"E / AWAKEN TIDE DASH — 3 memories restored"):"MISSING: ";if(Memories<3)for(int i=0;i<shellIDs.Length;i++)if(!GameplayProgress.Instance.Has(shellIDs[i],true))message+=shellRegions[i]+"  ";}
  var box=new Rect(20,124,1000,42);var c=GUI.color;GUI.color=new Color(.02f,.08f,.12f,.95f);GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=Color.white;GUI.Label(new Rect(36,132,970,35),message,text);GUI.color=c;GUI.matrix=matrix;
 }
 void OnDrawGizmos(){if(echoTablet){Gizmos.color=Color.magenta;Gizmos.DrawWireSphere(echoTablet.position,echoReach);}}
}
}
