using UnityEngine;
namespace Tideshift.Gameplay {
// Uses the existing controller's environment hooks. Only a player standing on a cloud is carried.
[DefaultExecutionOrder(100),RequireComponent(typeof(TalaPlayer))]
public sealed class RainCloudRider : MonoBehaviour {
 public RainCrossing crossing;
 TalaPlayer player;Collider2D body;BoxCollider2D ignored;float carry,restoreAfter;
 void Awake(){player=GetComponent<TalaPlayer>();body=GetComponent<CapsuleCollider2D>();}
 void OnEnable(){player.ControlVelocityFilter+=RemoveCarry;player.AfterControlVelocity+=ApplyCarry;player.Respawned+=Restore;}
 void OnDisable(){player.ControlVelocityFilter-=RemoveCarry;player.AfterControlVelocity-=ApplyCarry;player.Respawned-=Restore;Restore();}
 Vector2 RemoveCarry(Vector2 v){v.x-=carry;carry=0;return v;}
 bool Standing(BoxCollider2D top){var b=top.bounds;return player.Grounded&&!player.InWater&&Mathf.Abs(body.bounds.min.y-b.max.y)<.16f&&body.bounds.max.x>b.min.x&&body.bounds.min.x<b.max.x;}
 void ApplyCarry(){
  if(ignored&&Time.time>restoreAfter&&!body.bounds.Intersects(ignored.bounds))Restore();
  BoxCollider2D top=Standing(crossing.leftTop)?crossing.leftTop:Standing(crossing.rightTop)?crossing.rightTop:null;
  if(!top)return;
  if(player.MoveInput.y<-.5f){Restore();ignored=top;Physics2D.IgnoreCollision(body,top,true);restoreAfter=Time.time+.4f;player.Body.linearVelocity=new Vector2(player.Body.linearVelocity.x,-2);return;}
  carry=top==crossing.leftTop?crossing.LeftVelocity.x:crossing.RightVelocity.x;
  player.Body.linearVelocity+=Vector2.right*carry;
 }
 void Restore(){if(ignored&&body)Physics2D.IgnoreCollision(body,ignored,false);ignored=null;carry=0;}
}
}
