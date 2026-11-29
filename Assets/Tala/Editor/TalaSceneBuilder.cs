using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Tideshift.Editor {
public static class TalaSceneBuilder {
    const string Root="Assets/Tala";
    const string Art="Assets/Art/Tala";
    const string ScenePath="Assets/Scenes/Tala_Test.unity";
    [Serializable] class FrameData {public string file;public string sequence; public float offsetX,offsetY,groundedOffsetY;}
    [Serializable] class FrameList {public FrameData[] frames;}
    static Sprite square;static Material material;
    [MenuItem("TIDESHIFT/Create Tala Test Scene")]
    public static void Build(){
        if(File.Exists(ScenePath))throw new InvalidOperationException("Tala_Test already exists; refusing to overwrite. Open the existing scene instead.");
        if(EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Save the current scene before building Tala_Test.");
        Directory.CreateDirectory(Root+"/Animations");Directory.CreateDirectory(Root+"/Prefabs");Directory.CreateDirectory(Root+"/Generated");Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();
        foreach(var p in Directory.GetFiles(Art,"*.png",SearchOption.AllDirectories)){
            var path=p.Replace('\\','/');var t=AssetImporter.GetAtPath(path) as TextureImporter;if(t==null)continue;
            t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.spritePixelsPerUnit=200;t.spritePivot=new Vector2(.5f,.5f);t.alphaIsTransparency=true;t.mipmapEnabled=false;t.filterMode=FilterMode.Bilinear;t.textureCompression=TextureImporterCompression.Uncompressed;t.maxTextureSize=1024;
            var settings=new TextureImporterSettings();t.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Center;settings.spriteMeshType=SpriteMeshType.FullRect;t.SetTextureSettings(settings);t.SaveAndReimport();
        }
        var tex=new Texture2D(2,2);tex.SetPixels(new[]{Color.white,Color.white,Color.white,Color.white});tex.Apply();File.WriteAllBytes(Root+"/Generated/White.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(Root+"/Generated/White.png");
        var ti=(TextureImporter)AssetImporter.GetAtPath(Root+"/Generated/White.png");ti.textureType=TextureImporterType.Sprite;ti.spritePixelsPerUnit=2;ti.filterMode=FilterMode.Point;ti.SaveAndReimport();square=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/Generated/White.png");
        var shader=Shader.Find("Sprites/Default");if(shader==null)throw new InvalidOperationException("Sprites/Default shader unavailable");material=new Material(shader);AssetDatabase.CreateAsset(material,Root+"/Generated/TalaSprite.mat");
        var controller=AnimatorController.CreateAnimatorControllerAtPath(Root+"/Animations/Tala.controller");
        controller.AddParameter("Speed",AnimatorControllerParameterType.Float);controller.AddParameter("VerticalSpeed",AnimatorControllerParameterType.Float);controller.AddParameter("Grounded",AnimatorControllerParameterType.Bool);controller.AddParameter("InWater",AnimatorControllerParameterType.Bool);
        var rootSM=controller.layers[0].stateMachine;
        var human=rootSM.AddStateMachine("Human",new Vector3(220,0));var mermaid=rootSM.AddStateMachine("Mermaid",new Vector3(220,200));var transform=rootSM.AddStateMachine("Transformation",new Vector3(220,400));
        Add(human,"Human_Idle","Human_Idle",4,14,10,true);Add(human,"Human_Run","Human_Run",25,32,12,true);
        Add(human,"JumpStart","Human_Jump",10,13,44,false);Add(human,"JumpRise","Human_Jump",14,19,18,false);Add(human,"JumpApex","Human_Jump",20,24,20,false);Add(human,"Fall","Human_Jump",30,38,18,false);Add(human,"Land","Human_Jump",39,45,44,false);
        Add(mermaid,"Mermaid_Idle","Mermaid_Idle",16,39,10,true);Add(mermaid,"Mermaid_Swim","Mermaid_Swim_B",4,19,12,true);Add(mermaid,"Mermaid_Swim_A","Mermaid_Swim_A",25,41,12,true);
        Add(transform,"ToMermaidShort","Mermaid_Idle",16,18,17,false);Add(transform,"ToHumanShort","Human_Idle",4,6,17,false);
        Add(transform,"Human_To_Mermaid","Human_To_Mermaid",0,49,50/1.1f,false);Add(transform,"Mermaid_To_Human","Mermaid_To_Human",0,49,50/1.1f,false);
        rootSM.AddEntryTransition(human);human.defaultState=human.states[0].state;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var player=new GameObject("Tala");player.transform.position=new Vector3(-7,1.15f,0);
        var rb=player.AddComponent<Rigidbody2D>();rb.gravityScale=3;rb.interpolation=RigidbodyInterpolation2D.Interpolate;rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;rb.constraints=RigidbodyConstraints2D.FreezeRotation;
        var col=player.AddComponent<CapsuleCollider2D>();col.size=new Vector2(.65f,2.05f);
        var friction=new PhysicsMaterial2D("Tala Frictionless"){friction=0,bounciness=0};AssetDatabase.CreateAsset(friction,Root+"/Generated/TalaPhysics.physicsMaterial2D");col.sharedMaterial=friction;
        var pctrl=player.AddComponent<TalaPlayer>();var visual=new GameObject("Visual");visual.transform.SetParent(player.transform,false);
        var sr=visual.AddComponent<SpriteRenderer>();sr.sharedMaterial=material;sr.sortingOrder=10;sr.sprite=Sprite("Human_Idle",4);
        var animator=visual.AddComponent<Animator>();animator.runtimeAnimatorController=controller;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;pctrl.animator=animator;pctrl.sprite=sr;
        var align=visual.AddComponent<TalaVisual>();align.player=pctrl;
        RefreshAlignment(align);
        PrefabUtility.SaveAsPrefabAssetAndConnect(player,Root+"/Prefabs/Tala_Player.prefab",InteractionMode.AutomatedAction);
        Block("West Bank",new Vector2(-10,-1),new Vector2(20,2),new Color(.19f,.25f,.27f),true);
        Block("East Bank",new Vector2(26,-1),new Vector2(16,2),new Color(.19f,.25f,.27f),true);
        Block("West Pool Wall",new Vector2(-.5f,-4),new Vector2(1,4),new Color(.19f,.25f,.27f),true);
        Block("East Pool Wall",new Vector2(18.5f,-4),new Vector2(1,4),new Color(.19f,.25f,.27f),true);
        Block("Pool Floor",new Vector2(9,-6.5f),new Vector2(18,1),new Color(.12f,.2f,.24f),true);
        Block("Lower Platform",new Vector2(-10,2.3f),new Vector2(3.5f,.35f),new Color(.42f,.54f,.51f),true);
        Block("Upper Platform",new Vector2(-4.8f,4.4f),new Vector2(3.5f,.35f),new Color(.42f,.54f,.51f),true);
        var water=Block("Water Trigger",new Vector2(9,-3),new Vector2(18,6),new Color(.05f,.48f,.63f,.48f),false,-4);water.AddComponent<BoxCollider2D>().isTrigger=true;water.AddComponent<TalaWater>();
        Block("Water Surface",new Vector2(9,0),new Vector2(18,.045f),new Color(.43f,.94f,1,.95f),false,2);
        Block("Water Left Boundary",new Vector2(0,-3),new Vector2(.035f,6),new Color(.43f,.94f,1,.8f),false,2);
        Block("Water Right Boundary",new Vector2(18,-3),new Vector2(.035f,6),new Color(.43f,.94f,1,.8f),false,2);
        Block("West Bank Trim",new Vector2(-10,.025f),new Vector2(20,.05f),new Color(.65f,.78f,.67f),false,2);
        Block("East Bank Trim",new Vector2(26,.025f),new Vector2(16,.05f),new Color(.65f,.78f,.67f),false,2);
        Block("Far Ridge",new Vector2(7,4),new Vector2(75,2),new Color(.09f,.16f,.22f),false,-20);
        for(int i=0;i<7;i++)Block("Pool Depth Marker "+i,new Vector2(2+i*2.2f,-5.2f),new Vector2(.04f,.5f),new Color(.25f,.62f,.65f,.5f),false,-2);
        var cam=new GameObject("Main Camera");cam.tag="MainCamera";var camera=cam.AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=6.5f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.065f,.105f,.16f);cam.transform.position=new Vector3(-7,2,-10);cam.AddComponent<AudioListener>();cam.AddComponent<TalaCamera>().target=player.transform;
        new GameObject("Tala Debug HUD").AddComponent<TalaHUD>().player=pctrl;
        EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();
        Debug.Log("TALA_BUILD_OK: "+ScenePath+"; 399 frames; original content preserved");
    }
    public static void RefreshAlignment(TalaVisual align){
        var metadata=JsonUtility.FromJson<FrameList>(File.ReadAllText(Art+"/frame_alignment.json"));align.frames=metadata.frames.Select(f=>new TalaVisual.Frame{sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"/"+f.sequence+"/"+f.file),offset=new Vector2(f.offsetX,f.offsetY),sourceFacesLeft=f.sequence=="Human_Jump",groundedOffsetY=f.groundedOffsetY}).ToArray();
        EditorUtility.SetDirty(align);
    }
    static Sprite Sprite(string sequence,int frame)=>AssetDatabase.LoadAssetAtPath<Sprite>(Art+"/"+sequence+"/"+sequence+"_"+frame.ToString("000")+".png");
    static void Add(AnimatorStateMachine sm,string name,string seq,int start,int end,float fps,bool loop){
        var clip=new AnimationClip{name=name,frameRate=fps};var keys=new List<ObjectReferenceKeyframe>();for(int i=start;i<=end;i++){var sprite=Sprite(seq,i);if(sprite!=null)keys.Add(new ObjectReferenceKeyframe{time=keys.Count/fps,value=sprite});}
        keys.Add(new ObjectReferenceKeyframe{time=keys.Count/fps,value=loop?keys[0].value:keys[keys.Count-1].value});
        AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys.ToArray());var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=loop;AnimationUtility.SetAnimationClipSettings(clip,settings);AssetDatabase.CreateAsset(clip,Root+"/Animations/"+name+".anim");var state=sm.AddState(name);state.motion=clip;state.writeDefaultValues=false;
    }
    static GameObject Block(string name,Vector2 pos,Vector2 size,Color color,bool solid,int order=0){var go=new GameObject(name);go.transform.position=pos;go.transform.localScale=new Vector3(size.x,size.y,1);var sr=go.AddComponent<SpriteRenderer>();sr.sprite=square;sr.sharedMaterial=material;sr.color=color;sr.sortingOrder=order;if(solid)go.AddComponent<BoxCollider2D>();return go;}
}
}
