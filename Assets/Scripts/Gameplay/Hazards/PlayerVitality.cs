using UnityEngine;
namespace Tideshift.Gameplay {
[RequireComponent(typeof(TalaGameplayAdapter))] public sealed class PlayerVitality:MonoBehaviour {
 [SerializeField,Min(1)] int maximumHP=3;[SerializeField,Min(0)] float invulnerabilitySeconds=1;
 public int HP {get;private set;}public int MaximumHP=>maximumHP;public bool Invulnerable=>Time.time<invulnerableUntil;public int Deaths {get;private set;}
 float invulnerableUntil;TalaGameplayAdapter motor;
 void Awake(){motor=GetComponent<TalaGameplayAdapter>();HP=maximumHP;}
 void OnEnable(){motor.Player.Respawned+=Restore;}
 void OnDisable(){motor.Player.Respawned-=Restore;}
 public bool Damage(int amount,Vector2 source,float knockSpeed){if(Invulnerable || amount<=0)return false;HP=Mathf.Max(0,HP-amount);invulnerableUntil=Time.time+invulnerabilitySeconds;if(HP==0){Deaths++;motor.Player.Respawn();}else motor.Knockback(motor.Body.position-source,knockSpeed);return true;}
 void Restore(){HP=maximumHP;invulnerableUntil=Time.time+invulnerabilitySeconds;}
}
}
