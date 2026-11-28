using System;
using UnityEngine;
using UnityEditor;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
[InitializeOnLoad] public static class ExpandedTestLauncher {
 static ExpandedTestLauncher(){EditorApplication.playModeStateChanged+=s=>{if(s!=PlayModeStateChange.EnteredPlayMode)return;var path=SessionState.GetString("Expanded.Pending","");if(path=="")return;SessionState.EraseString("Expanded.Pending");Time.timeScale=4;new GameObject("Expanded route QA").AddComponent<ExpandedPlaytest>().outputPath=path;};}
 public static void Run(string output){SessionState.SetString("Tideshift.GameplayTestSlot","test-expanded-"+DateTime.UtcNow.Ticks);SessionState.SetString("Expanded.Pending",output);EditorApplication.isPlaying=true;}
}
}
