using System;
using System.Collections.Generic;
using UnityEngine;
namespace Tideshift.Gameplay {
[Serializable] public class ExpandedStep {public string label;public Vector2 position;public string action;public WaterGateSwitch interaction;}
public sealed class ExpandedRoute:MonoBehaviour {
 public bool horizontalPacingApplied;
 public List<ExpandedStep> steps=new List<ExpandedStep>();
 public void Add(string label,Vector2 p,string action="swim",WaterGateSwitch interaction=null){steps.Add(new ExpandedStep{label=label,position=p,action=action,interaction=interaction});}
 void OnDrawGizmosSelected(){Gizmos.color=Color.cyan;for(int i=1;i<steps.Count;i++)Gizmos.DrawLine(steps[i-1].position,steps[i].position);}
}
}
