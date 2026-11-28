using UnityEngine;
namespace Tideshift.Gameplay {
// Presentation only. Base water level and existing trigger stay owned by DrainageSlice.
[DefaultExecutionOrder(1000)] public sealed class DrainageRoomView:MonoBehaviour {
 public bool showStatus=true;
 public bool legacyLook;public float fixedViewStartX=49,viewSize=12,waterOpacity=.28f;public Vector3 viewPosition=new Vector3(71,-6,-10);
 [Header("Leave overview when descending to the lower corridor")]
 public float lowerFollowY=-12,overviewReenterY=-10.5f,framingSmoothTime=.35f;
 [Header("High-bank overview (linked drain only)")]
 [SerializeField, Min(0.5f)] float highBankEnterRadius=2.4f;
 [SerializeField, Min(0.5f)] float highBankExitRadius=3.5f;
 public Transform[] waterBodies;public Transform[] waterlines;public Color waterColor=new Color(.12f,.65f,.64f);
 public bool FirstLandingReached {get;private set;}
 TalaPlayer player;DrainageSlice drain;TalaCamera follow;bool fixedView;bool wasWet;float rippleAge=10,rippleX;Transform ripple;Transform rippleLine;bool lowerFollow;
 ReservoirRoom highBankRoom;
 void Start(){player=FindAnyObjectByType<TalaPlayer>();drain=GetComponent<DrainageSlice>();follow=Camera.main ? Camera.main.GetComponent<TalaCamera>() : null;
 if(drain.linkedFromHighBank)highBankRoom=FindAnyObjectByType<ReservoirRoom>();
 var o=new GameObject("Local entry ripple");o.transform.SetParent(transform);ripple=o.transform;var sr=o.AddComponent<SpriteRenderer>();var sample=drain.surface.GetComponent<SpriteRenderer>();sr.sprite=sample.sprite;sr.sharedMaterial=sample.sharedMaterial;sr.sortingOrder=5;wasWet=player.InWater;}
 void LateUpdate(){UpdateFraming();
 foreach(var w in waterBodies){var sr=w.GetComponent<SpriteRenderer>();sr.color=legacyLook?new Color(.08f,.5f,.65f,.55f):new Color(waterColor.r,waterColor.g,waterColor.b,waterOpacity);}
 foreach(var line in waterlines){var scale=line.localScale;scale.y=legacyLook?.06f:.025f;line.localScale=scale;line.GetComponent<SpriteRenderer>().color=new Color(.7f,1,.91f,.85f);}
 if(player.InWater&&!wasWet){foreach(var line in waterlines)if(Mathf.Abs(player.Body.position.y-line.position.y)<1.2f&&Mathf.Abs(player.Body.position.x-line.position.x)<line.localScale.x/2){rippleAge=0;rippleX=player.Body.position.x;rippleLine=line;break;}}wasWet=player.InWater;rippleAge+=Time.deltaTime;
 if(rippleLine&&rippleAge<1){ripple.gameObject.SetActive(true);ripple.position=new Vector3(rippleX,rippleLine.position.y+.02f);ripple.localScale=new Vector3(.4f+rippleAge*2,.035f,1);ripple.GetComponent<SpriteRenderer>().color=new Color(.8f,1,.95f,(1-rippleAge)*.7f);}else ripple.gameObject.SetActive(false);
 if(drain.Phase==3&&player.Grounded&&player.Body.position.y< -9&&player.Body.position.x<70)FirstLandingReached=true;
 }
 void UpdateFraming()
 {
     if(!player || !follow)return;
     Vector2 position=player.Body.position;
     bool overview;
     if(highBankRoom && highBankRoom.originalDrain==drain)
     {
         // The linked room uses its overview only at the dry control deck.
         // Swimming or stepping off the deck immediately returns camera ownership.
         Vector2 offset=position-(Vector2)highBankRoom.bridgeSwitch.position;
         float radius=fixedView ? Mathf.Max(highBankEnterRadius,highBankExitRadius) : highBankEnterRadius;
         bool operationActive=highBankRoom.Phase==ReservoirRoom.Stage.Isolating
             || highBankRoom.Phase==ReservoirRoom.Stage.Draining
             || (highBankRoom.Phase==ReservoirRoom.Stage.Empty && drain.Phase!=3);
         overview=!player.InWater && Mathf.Abs(offset.x)<=radius && Mathf.Abs(offset.y)<1.65f
             && (highBankRoom.CanUseBridge || operationActive);
     }
     else
     {
         if(position.y<lowerFollowY)lowerFollow=true;
         else if(position.y>overviewReenterY)lowerFollow=false;
         overview=position.x>fixedViewStartX && !lowerFollow;
     }

     fixedView=overview;
     if(overview)follow.FrameOverview(viewPosition,viewSize,framingSmoothTime);
 }

 void OnGUI(){if(!showStatus||!player||player.Body.position.x<fixedViewStartX)return;string text=drain.Phase==0?"E: close sea inlet, then drain the upper room":drain.Phase==1?"1  SEA WALL CLOSING — upper level held":drain.Phase==2?"2  UPPER ROOM DRAINS INTO LOWER BASIN":"3  DESCEND THE OPEN SHAFT — E grip/release, W/S climb, SPACE leap";if(FirstLandingReached)text="LOWER MUD CORRIDOR REACHED — shaft vine returns to the upper room";GUI.Box(new Rect(20,Screen.height-60,Screen.width-40,40),text);}
}
}
