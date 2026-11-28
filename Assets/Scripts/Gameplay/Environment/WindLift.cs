namespace Tideshift.Gameplay {public sealed class WindLift:LiftVolume {public override bool Supports(bool mermaid)=>!mermaid;void Reset(){Configure(2,5,14,7);}}}
