using System;
using UnityEditor;
using UnityEngine;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
[InitializeOnLoad] public static class Level01TestRunner {
 static Level01TestRunner(){EditorApplication.playModeStateChanged+=OnPlay;}
 static void OnPlay(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredPlayMode)return;var mode=SessionState.GetString("Tideshift.PendingTest","");if(string.IsNullOrEmpty(mode))return;SessionState.EraseString("Tideshift.PendingTest");var path=SessionState.GetString("Tideshift.TestReport","");var o=new GameObject("Level01 "+mode+" Test");if(mode=="route")o.AddComponent<Level01RoutePlaytest>().outputPath=path;else o.AddComponent<Level01MechanicsPlaytest>().outputPath=path;}
 public static void Run(string mode,string reportPath){if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play first");SessionState.SetString("Tideshift.GameplayTestSlot","test-level01-"+mode+"-"+DateTime.UtcNow.Ticks);SessionState.SetString("Tideshift.PendingTest",mode);SessionState.SetString("Tideshift.TestReport",reportPath);EditorApplication.isPlaying=true;}
}
}
