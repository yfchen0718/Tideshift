using UnityEngine;
namespace Tideshift.Gameplay {
 [RequireComponent(typeof(TalaPlayer),typeof(PlayerVitality))]
 [DefaultExecutionOrder(200)] public sealed class FallDamage : MonoBehaviour {
  [SerializeField,Min(0)] float safeFallDistance=5f;
  TalaPlayer player;PlayerVitality hp;VineClimber vine;float peak;bool airborne;
  void Awake(){player=GetComponent<TalaPlayer>();hp=GetComponent<PlayerVitality>();vine=GetComponent<VineClimber>();}
  void OnEnable(){player.Respawned+=ResetFall;ResetFall();} void OnDisable(){player.Respawned-=ResetFall;}
  void ResetFall(){airborne=false;peak=player.Body.position.y;}
  void FixedUpdate(){float y=player.Body.position.y;
   if(player.InWater || (vine&&vine.Climbing)){ResetFall();return;}
   if(player.Grounded){if(airborne && peak-y>=safeFallDistance)hp.Damage(1,player.Body.position,0);airborne=false;peak=y;return;}
   if(!airborne){airborne=true;peak=y;}else peak=Mathf.Max(peak,y);
  }
 }
}
