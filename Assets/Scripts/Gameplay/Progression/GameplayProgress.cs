using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Tideshift.Gameplay {
[Serializable] public sealed class LevelProgressData {
 public int version=1; public List<string> shards=new List<string>(),shells=new List<string>(),gates=new List<string>(); public string checkpoint="coast";
}
[DefaultExecutionOrder(-300)] public sealed class GameplayProgress:MonoBehaviour {
 public static GameplayProgress Instance {get;private set;}
 [SerializeField] string saveSlot="level01";
 public LevelProgressData Data {get;private set;}=new LevelProgressData();
 public string SavePath {get;private set;} public event Action Changed;
 void Awake(){Instance=this;
 #if UNITY_EDITOR
 var testSlot=UnityEditor.SessionState.GetString("Tideshift.GameplayTestSlot","");if(testSlot.StartsWith("test-",StringComparison.Ordinal))saveSlot=testSlot;
 #endif
 foreach(char c in Path.GetInvalidFileNameChars())saveSlot=saveSlot.Replace(c,'_');
 SavePath=Path.Combine(Application.persistentDataPath,"Tideshift",saveSlot+".json");Reload();}
 // Rebind after an Editor domain reload; never replace or clear the saved file.
 void OnEnable(){if(Instance!=this){Instance=this;if(string.IsNullOrEmpty(SavePath))Awake();else Reload();}}
 void OnDestroy(){if(Instance==this)Instance=null;}
 public bool Has(string id,bool shell)=> (shell?Data.shells:Data.shards).Contains(id);
 public bool Collect(string id,bool shell){if(string.IsNullOrWhiteSpace(id))throw new ArgumentException("Collectible ID required");var ids=shell?Data.shells:Data.shards;if(ids.Contains(id))return false;ids.Add(id);Save();return true;}
 public bool IsGateOpen(string id)=>Data.gates.Contains(id);
 public bool OpenGate(string id){if(Data.gates.Contains(id))return false;Data.gates.Add(id);Save();return true;}
 public void SetGateState(string id,bool open){if(open){OpenGate(id);return;}if(Data.gates.Remove(id))Save();}
 public void SetCheckpoint(string id){if(Data.checkpoint==id)return;Data.checkpoint=id;Save();}
 public void StartNewGame(){Data=new LevelProgressData();Save();}
 public void Save(){Directory.CreateDirectory(Path.GetDirectoryName(SavePath));var temp=SavePath+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(Data,true));if(File.Exists(SavePath))File.Replace(temp,SavePath,SavePath+".bak");else File.Move(temp,SavePath);Changed?.Invoke();}
 public void Reload(){
  if(File.Exists(SavePath)){try{Data=JsonUtility.FromJson<LevelProgressData>(File.ReadAllText(SavePath));}catch(Exception e){Debug.LogWarning("Progress file preserved; starting safe session: "+e.Message);Data=new LevelProgressData();}}
  else Data=new LevelProgressData();
  if(Data==null)Data=new LevelProgressData();Data.shards=Data.shards??new List<string>();Data.shells=Data.shells??new List<string>();Data.gates=Data.gates??new List<string>();Changed?.Invoke();
 }
}
}
