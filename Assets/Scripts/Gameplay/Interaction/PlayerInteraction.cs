using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Tideshift.Gameplay {
public interface IPlayerInteractable {bool CanInteract {get;}string Prompt {get;}Vector3 Position {get;}bool Interact();}
public sealed class PlayerInteraction:MonoBehaviour {
 readonly HashSet<WaterGateSwitch> targets=new HashSet<WaterGateSwitch>();public WaterGateSwitch Nearest {get;private set;}
 public void Register(WaterGateSwitch v)=>targets.Add(v);public void Unregister(WaterGateSwitch v)=>targets.Remove(v);
 void Update(){Choose();if(Keyboard.current!=null && Keyboard.current.eKey.wasPressedThisFrame)TryInteractNearest();}
 void Choose(){Nearest=null;float distance=float.MaxValue;foreach(var t in targets)if(t && t.CanInteract){float d=(t.Position-transform.position).sqrMagnitude;if(d<distance){distance=d;Nearest=t;}}}
 public bool TryInteractNearest(){Choose();return Nearest && Nearest.Interact();}
}
}
