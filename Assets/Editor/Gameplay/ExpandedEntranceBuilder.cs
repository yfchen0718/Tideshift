using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Tideshift.Gameplay;
namespace Tideshift.Editor {
public static class ExpandedEntranceBuilder {
 public const string Path="Assets/Scenes/SunkenEntrance_Expanded.unity";
 const string Prefabs="Assets/Prefabs/Gameplay/";static Sprite square;static Material mat;static Transform terrain,water,items,mid;static ExpandedRoute route;static List<Rect> passages;static int shard;
 [MenuItem("TIDESHIFT/Build Expanded Entrance (new scene only)")]
 public static void Build(){if(Application.isPlaying||SceneManager.GetActiveScene().isDirty||File.Exists(Path))throw new InvalidOperationException("Stop Play, save scene; expansion must not already exist.");
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);square=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Tala/Generated/White.png");mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Tala/Generated/TalaSprite.mat");
 foreach(string n in new[]{"Background_Far","Background_Mid","Gameplay_Terrain","Water","Interactables","Foreground","Lighting"})new GameObject(n);
 terrain=GameObject.Find("Gameplay_Terrain").transform;water=GameObject.Find("Water").transform;items=GameObject.Find("Interactables").transform;mid=GameObject.Find("Background_Mid").transform;
 route=new GameObject("Expanded Route / QA waypoints").AddComponent<ExpandedRoute>();shard=0;passages=new List<Rect>();
 var progress=new GameObject("Expanded Progress").AddComponent<GameplayProgress>();Set(progress,"saveSlot","level01-expanded-v1");new GameObject("Expanded HUD").AddComponent<ExpandedHUD>();
 var player=Spawn("Tala_Gameplay_Player",0,1.1f);player.name="Tala";var p=player.GetComponent<TalaPlayer>();p.maxAbsX=900;p.respawnBelowY=-160;
 var cam=new GameObject("Main Camera");cam.tag="MainCamera";var c=cam.AddComponent<Camera>();c.orthographic=true;c.orthographicSize=7;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.05f,.1f,.15f);cam.transform.position=new Vector3(0,2,-10);cam.AddComponent<AudioListener>();var follow=cam.AddComponent<TalaCamera>();follow.target=player.transform;follow.minPosition=new Vector2(-5,-140);follow.maxPosition=new Vector2(720,12);
 Block("Coast foundation",36,-2,80,4);Block("West limit",-5,3,2,10);Checkpoint("coast",0,1.1f);Region("COAST",36,2,80,20);Label("01 COAST / CLOCKTOWER TERRACES",20,6);
 route.Add("coast start",new Vector2(0,1.1f),"land");
 // Two optional terraces; mandatory movement remains safe on the coast floor.
 for(int i=0;i<3;i++)Block("Clocktower terrace "+i,8+i*4,1.2f+i*1.2f,3,.5f);
 route.Add("terrace runup",new Vector2(4,1.1f),"land");route.Add("terrace one",new Vector2(8,2.5f),"jump");Shard(8,2.5f);route.Add("terrace two",new Vector2(12,3.7f),"jump");route.Add("clocktower shell",new Vector2(16,4.9f),"jump");Shell(1,16,4.9f);
 route.Add("coast lower return",new Vector2(24,1.1f),"land");Shard(30,1.2f);Shard(62,1.2f);route.Add("coast overlook",new Vector2(70,1.1f),"land");
 // Alternating stair islands and recoverable lower ground for jump practice.
 Region("JUMP",126,3,104,22);Label("02 JUMP / BROKEN VIADUCT",112,9);Block("Jump recovery floor",126,-5,104,2);Checkpoint("bridge",74,1.1f);Block("Bridge staging",77,-1,6,2);
 float prevTop=0;for(int i=0;i<12;i++){float x=84+i*8;float top=(i%3)*1.25f;Block("Viaduct island "+i,x,top-.6f,5,1.2f);route.Add("bridge approach "+i,new Vector2(i==0?78:x-8+2.0f,prevTop+1.05f),"land");route.Add("bridge jump "+i,new Vector2(x,top+1.05f),"jump");if(i==1||i==4||i==7||i==10)Shard(x,top+1.2f);prevTop=top;}
 foreach(float recoveryX in new[]{88f,112f,136f,160f}){Spawn("WindLift",recoveryX,-1.5f);Label("RECOVERY UPDRAFT",recoveryX,-3.5f);}
 Spawn("WindLift",90.5f,4);Spawn("WindLift",138.5f,4); // Optional high arcs, outside landing centres.
 Block("Dive lip",178,.75f,6,1.5f);route.Add("dive lip",new Vector2(178,2.55f),"jump");Region("DIVE",190,-12,32,42);Label("03 DIVE / FLOODED STAIR",190,5);
 // Water corridor geometry is carved from a 2-unit grid. Closed cells merge into row boxes.
 Passage(180,-34,28,42);route.Add("enter water",new Vector2(190,-5),"dive");Shard(190,-5);route.Add("dive west ledge",new Vector2(201,-14));Shard(201,-14);route.Add("dive east ledge",new Vector2(185,-23));Shard(185,-23);route.Add("first gallery",new Vector2(204,-30));Checkpoint("dive",204,-30);
 // Five distinct galleries joined alternately at opposite ends. Each contains local decisions,
 // not a single straight swim: slalom pillars, hazard shelves, switch bypasses and shell routes.
 string[] names={"PILLAR GALLERY","BROKEN AQUEDUCT","SEALED ARCHIVE","CORAL CISTERN","LOWER PUMP HALL"};
 for(int lane=0;lane<5;lane++){
  float y=-30-lane*24;bool right=lane%2==0;Passage(200,y-4,320,8);float entry=right?204:516,end=right?516:204;
  if(lane>0){float xx=right?204:516;Passage(xx-4,y-4,8,32);route.Add("gallery descent "+lane,new Vector2(xx,y));Checkpoint("gallery-"+lane,xx,y);}
  Label("04 / "+names[lane],360,y+2.6f);
  // Five encounters per gallery, with alternating clearance over and under broken pillars.
  for(int j=0;j<5;j++){
   float x=right?238+j*53:482-j*53;float offset=(j%2==0?1.7f:-1.7f);float obstacleY=y-offset;
   Block("Broken pillar "+lane+"-"+j,x,obstacleY,2,4);
   route.Add("approach pillar "+lane+"-"+j,new Vector2(x+(right?-5:5),y+offset));route.Add("pass pillar "+lane+"-"+j,new Vector2(x+(right?5:-5),y+offset));
   if((lane+j)%3==0)Spawn("SeaUrchin",x+(right?9:-9),y-offset*1.45f);
   if(lane==0&&j==1||lane==1&&j==2||lane==3&&j==2||lane==4&&j==3)Shard(x+(right?8:-8),y+offset);
  if(lane==2&&j==2){Passage(360,y,8,18);Passage(360,y+10,42,8);route.Add("shell branch mouth",new Vector2(364,y));route.Add("shell branch descent",new Vector2(364,y+14));route.Add("archive memory shell",new Vector2(397,y+14));Shell(2,397,y+14);route.Add("shell branch return",new Vector2(364,y+14));route.Add("back to gallery",new Vector2(364,y));}
  }
  // Switch galleries: see the locked exit, explore an upper side hall, return through an opened hatch.
  if(lane==1||lane==3){float gx=right?506:214;var gate=Gate("archive-"+lane,gx,y,8);float sx=right?464:256;
   Passage(gx+4,y+4,sx-gx,10);Passage(sx-4,y-4,8,18);
   route.Add("switch shaft "+lane,new Vector2(sx,y));route.Add("switch balcony "+lane,new Vector2(sx,y+9));
   var sw=Switch(gate,sx+(right?-2:2),y+9);route.Add("activate archive gate "+lane,new Vector2(sx,y+9),"interact",sw);
   // Return shortcut descends beside the gate, without repeating the side hall shaft.
   Passage(gx+ (right?-12:4),y-4,8,18);var shortcut=Gate("shortcut-"+lane,gx+(right?-8:8),y+4,8);shortcut.transform.rotation=Quaternion.Euler(0,0,90);var ss=Switch(shortcut,sx+(right?2:-2),y+9);route.Add("unlock return hatch "+lane,new Vector2(sx,y+9),"interact",ss);
   route.Add("bypass return "+lane,new Vector2(gx+(right?-8:8),y+9));route.Add("return hatch "+lane,new Vector2(gx+(right?-8:8),y));
  }

  route.Add("gallery exit "+lane,new Vector2(end,y));
 }
 Region("Submerged Passage",360,-80,320,120);
 // Staggered ascending galleries, bubble columns and safe alcoves between each climb.
 float bottom=-126;Passage(516,bottom-4,84,8);route.Add("pump hall checkpoint",new Vector2(588,bottom));Checkpoint("ascend",588,bottom);Region("ASCEND",560,-65,80,142);
 for(int i=0;i<4;i++){float y=bottom+i*30;float x=i%2==0?592:528;float nextY=y+30;Passage(x-4,y-4,8,38);Passage(524,nextY-4,76,8);
  route.Add("ascent column base "+i,new Vector2(x,y));var b=Spawn("BubbleLift",x,y+15);b.GetComponent<BubbleLift>().Configure(1.8f,30,10,5);b.GetComponentInChildren<LiftParticles>().Configure(30);var volume=b.transform.Find("Volume");volume.localScale=new Vector3(1.8f,30,1);
  route.Add("ascent column top "+i,new Vector2(x,nextY),"rise");Label("05 ASCEND / REST ALCOVE "+(i+1),560,nextY+2);if(i<3)Shard(x,nextY-2);
  if(i==1){Passage(508,nextY-4,20,8);route.Add("high shell alcove",new Vector2(512,nextY));Shell(3,512,nextY);route.Add("return to ascent",new Vector2(532,nextY));}
  if(i<3)route.Add("cross ascent gallery "+i,new Vector2(i%2==0?528:592,nextY));
 }
 // Final column sits beside the bank, using the proven breach clearance.
 Passage(524,-10,76,10);Passage(592,-10,12,18);Passage(604,0,4,8);route.Add("surface approach",new Vector2(600,-6));route.Add("breach beside bank",new Vector2(602,-.4f),"breach");
 BuildRock();Water(392,-72,424,144); // one continuous water volume; top surface y=0
 // Extra blocks are placed after carving, never in waypoint clearance.
 Block("Dive baffle west",188,-10,16,2);Block("Dive baffle east",200,-20,16,2);
 Block("Exit coast",654,-2,100,4);Region("EXIT",654,4,100,20);Checkpoint("exit",610,1.1f);Label("06 EXIT / SANCTUARY APPROACH",654,7);
 route.Add("land on exit",new Vector2(609,1.1f),"land");Spawn("WindLift",630,2.5f);Shard(630,2);route.Add("exit wind",new Vector2(630,2),"rise");route.Add("sanctuary door",new Vector2(698,1.1f),"land");
 var goal=Shape("Sanctuary Door",items,698,1.5f,1.5f,3,new Color(.8f,.65f,.25f),3);goal.AddComponent<BoxCollider2D>().isTrigger=true;goal.AddComponent<LevelExit>();Block("East limit",706,3,2,10);
 // Visual navigation has no collision. Unique landmark names support future art replacement.
 var far=GameObject.Find("Background_Far").transform;Shape("Sea and ruins backdrop",far,350,-65,760,170,new Color(.045f,.12f,.17f),-20);
 for(int i=0;i<route.steps.Count;i++){var s=route.steps[i];if(s.action=="swim"||s.action=="rise")Shape("Route breadcrumb "+i,mid,s.position.x,s.position.y,.12f,.12f,new Color(.25f,.75f,.8f,.6f),1);}
 CompressCurrent();EditorSceneManager.SaveScene(scene,Path);AssetDatabase.SaveAssets();Debug.Log("EXPANDED_ENTRANCE_BUILT steps="+route.steps.Count+" shards="+shard);
 }
 static float MapX(float x)=>x<=208?x:208+(x-208)*.7f;
 public static void CompressCurrent(){var r=UnityEngine.Object.FindAnyObjectByType<ExpandedRoute>();if(r.horizontalPacingApplied)return;
 foreach(string name in new[]{"Gameplay_Terrain","Water","Interactables","Background_Far","Background_Mid"})foreach(Transform t in GameObject.Find(name).transform){float x=t.position.x;var sr=t.GetComponent<SpriteRenderer>();var region=t.GetComponent<RegionVolume>();if(sr){float w=sr.bounds.size.x;float left=MapX(x-w/2),right=MapX(x+w/2);var scale=t.localScale;scale.x*= (right-left)/w;t.localScale=scale;t.position=new Vector3((left+right)/2,t.position.y,0);}else if(region){var box=t.GetComponent<BoxCollider2D>();float left=MapX(x-box.size.x/2),right=MapX(x+box.size.x/2);box.size=new Vector2(right-left,box.size.y);t.position=new Vector3((left+right)/2,t.position.y,0);}else t.position=new Vector3(MapX(x),t.position.y,t.position.z);}
 foreach(var s in r.steps)s.position=new Vector2(MapX(s.position.x),s.position.y);var cam=UnityEngine.Object.FindAnyObjectByType<TalaCamera>();cam.maxPosition=new Vector2(MapX(720),12);r.horizontalPacingApplied=true;
 }
 static void Passage(float x,float y,float w,float h){passages.Add(new Rect(x,y,w,h));}
 static void BuildRock(){for(float y=-144;y<2;y+=2){float start=float.NaN;for(float x=178;x<=606;x+=2){bool carved=false;var p=new Vector2(x+1,y+1);foreach(var r in passages)if(r.Contains(p)){carved=true;break;}bool solid=!carved&&x<606;if(solid&&float.IsNaN(start))start=x;if(!solid&&!float.IsNaN(start)){Block("Ruin wall",(start+x)/2,y+1,x-start,2);start=float.NaN;}}}}
 static void Set(UnityEngine.Object o,string field,string value){var so=new SerializedObject(o);so.FindProperty(field).stringValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
 static GameObject Spawn(string n,float x,float y){var o=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+n+".prefab"));o.transform.SetParent(items);o.transform.position=new Vector3(x,y,0);return o;}
 static void Shard(float x,float y){var o=Spawn("TideShard",x,y);o.GetComponent<TideShard>().SetID("expanded-shard-"+(++shard).ToString("00"));}
 static void Shell(int id,float x,float y){Spawn("MemoryShell",x,y).GetComponent<MemoryShell>().SetID("expanded-shell-"+id);}
 static WaterGate Gate(string id,float x,float y,float height){var o=Spawn("WaterGate",x,y);var g=o.GetComponent<WaterGate>();Set(g,"uniqueId","expanded-"+id);o.GetComponent<BoxCollider2D>().size=new Vector2(.5f,height);o.transform.Find("Moving Gate").localScale=new Vector3(.5f,height,1);var so=new SerializedObject(g);so.FindProperty("liftDistance").floatValue=height+1;so.ApplyModifiedPropertiesWithoutUndo();return g;}
 static WaterGateSwitch Switch(WaterGate g,float x,float y){var s=Spawn("WaterGateSwitch",x,y).GetComponent<WaterGateSwitch>();s.SetGate(g);return s;}
 static void Checkpoint(string id,float x,float y){Spawn("GameplayCheckpoint",x,y).GetComponent<GameplayCheckpoint>().Configure(id,Vector2.zero);}
 static void Region(string n,float x,float y,float w,float h){var o=new GameObject("Region "+n);o.transform.SetParent(items);o.transform.position=new Vector3(x,y);var b=o.AddComponent<BoxCollider2D>();b.isTrigger=true;b.size=new Vector2(w,h);o.AddComponent<RegionVolume>().SetName(n);}
 static GameObject Shape(string n,Transform parent,float x,float y,float w,float h,Color color,int order){var o=new GameObject(n);o.transform.SetParent(parent);o.transform.position=new Vector3(x,y,0);o.transform.localScale=new Vector3(w,h,1);var s=o.AddComponent<SpriteRenderer>();s.sprite=square;s.sharedMaterial=mat;s.color=color;s.sortingOrder=order;return o;}
 static void Block(string n,float x,float y,float w,float h){Shape(n,terrain,x,y,w,h,new Color(.24f,.32f,.34f),0).AddComponent<BoxCollider2D>();}
 static void Water(float x,float y,float w,float h){var o=Shape("Connected tidal water",water,x,y,w,h,new Color(.04f,.4f,.53f,.4f),-5);o.AddComponent<BoxCollider2D>().isTrigger=true;o.AddComponent<TalaWater>();}
 static void Label(string n,float x,float y){var o=new GameObject(n);o.transform.SetParent(mid);o.transform.position=new Vector3(x,y);var t=o.AddComponent<TextMesh>();t.text=n;t.anchor=TextAnchor.MiddleCenter;t.characterSize=.11f;t.fontSize=40;t.color=new Color(.65f,.85f,.84f);o.GetComponent<MeshRenderer>().sortingOrder=2;}
}
}
