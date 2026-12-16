using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string HvScene="Assets/Scenes/Keelhouse Havens.unity",HvOut=Out+"/Havens",HvDir=Dir+"/Havens",HvName="The shore crews";
    // toe, outer edge and perpendicular slope. Y at the head is the original deck.
    static readonly (string label,string source,Vector3 toe,Vector3 rim,float grade,float radius)[] havens={
        ("Sounding", "Forewater Sounding line",P(575,-2.47f,3278),P(575,2,3262),0,1.46f),
        ("Turn", "North Helical walk",P(1504,-2.47f,2886),P(1520.587f,2.2511f,2886),3.02f/18,1.27f),
        ("Bow","Lido Azure margins",P(2057.792f,-2.47f,-796),P(2057.792f,1.48f,-810.69f),0,1.62f),
        ("Gauge","Cape Gauge landing",P(1165.5f,-2.47f,-3683),P(1165.5f,.685f,-3672),0,1.07f),
        ("Spat","Spat landing",P(71,-2.47f,677),P(71,1.34f,690.96f),0,1.26f),
        ("Lark","Tow office and capstan floor",P(293,-2.47f,-3405),P(293,2.1f,-3387.8f),0,1.31f)
    };
    [MenuItem("Tools/Nightjar/Build Havens")]
    static void HvBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=TideScene&&s.path!=HvScene))throw new Exception("Saved Tide or Havens required");
        Directory.CreateDirectory(HvOut);
        if(!AssetDatabase.IsValidFolder(HvDir))AssetDatabase.CreateFolder(Dir,"Havens");
        if(!File.Exists(HvScene)&&!AssetDatabase.CopyAsset(TideScene,HvScene))throw new Exception("Copy Tide");
        if(s.path!=HvScene)s=EditorSceneManager.OpenScene(HvScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+HvName);if(old)Object.DestroyImmediate(old);
        var k=new Keelhouse{root=new GameObject(HvName).transform,srCoat=AssetDatabase.LoadAssetAtPath<Material>(MatDir+"/Indigo.mat")};
        foreach(var shore in havens){
            var a=shore.toe;var b=shore.rim;float r=shore.radius;
            var f=Vector3.ProjectOnPlane(b-a,Y).normalized;
            var side=Vector3.Cross(Y,f);
            var mf=GameObject.Find(shore.source).GetComponent<MeshFilter>();
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+shore.source+".asset");
            if(!mesh||!mf.GetComponent<MeshCollider>()||mf.transform.localToWorldMatrix!=Matrix4x4.identity)throw new Exception("Check "+shore.source);
            // The edge on the helix rises across the opening. Cut parallel to the existing sloping rail.
            var line=side+Y*side.z*shore.grade;
            k.BoreBatch(mf,mesh,new List<VoidSpace>{new VoidSpace(b-line*r,b+line*r,.201f,-.026f,1.28f)},"Rescue opening "+shore.label);
            var top=b+f*.08f+Y*.013f;
            if(shore.grade!=0){
                top=b-2.42f*f+Y*.009f;
                var lip=b+f*.06f+.019f*Y;
                var e=side*r;
                // Split along the diagonal. Use the same triangles for walking and for the painted landing.
                k.Face(top-e,lip-line*r,lip+line*r,top+e,srTeal);
                foreach(int j in sides){
                    var p=top+j*e;var q=lip+j*line*r;
                    k.Beam(p-Y*.16f,q-Y*.16f,.17f,.36f,srDark);
                    k.Beam(p+Y*.85f,q+Y*.85f,.1f,.1f,srGold);
                }
                k.SrPart("Twisted apron",1,true);
            }
            k.TideRamp(shore.label,a,top,r);
            foreach(int j in sides){
                var post=b+line*r*j;
                k.Bar(post-Y*.19f,post+Y*1.16f,.092f,srTeal,10);
                k.Bar(post+Y*1.09f,post+Y*1.182f,.105f,srGold,10);
            }
            // The long flights are carried by two braced pairs of piles below the rails.
            foreach(float t in new[]{.37f,.75f}){
                var p=Vector3.Lerp(a,top,t);
                foreach(int j in sides){
                    var v=p+side*((r-.14f)*j);
                    k.Bar(P(v.x,-24,v.z),v-Y*.09f,.145f,srDark,9);
                    k.Beam(v-Y*.21f,p-side*((r-.14f)*j)-Y*2.12f,.107f,.144f,srTeal);
                }
                k.Beam(p+side*r-Y*.21f,p-side*r-Y*.21f,.24f,.2f,srDark);
            }
            k.SrPart("Piles "+shore.label,1);
        }
        k.HvRing();
        CheckReachModels(s);Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Havens");
        HvLook();
    }
    void HvRing(){
        var post=P(577.45f,2,3261.85f);
        foreach(int j in sides){
            var v=post+X*.31f*j;
            Bar(v-Y*.25f,v+Y*1.89f,.069f,srTeal,10);
            Bar(v+Y*1.85f,v+Y*1.94f,.081f,srGold,10);
        }
        Beam(post-X*.41f+Y*1.28f,post+X*.41f+Y*1.28f,.13f,.51f,srDark);
        SrPart("Cork backing",1);
        EggObject("Cork/Cork",post+Y*1.27f-Z*.075f,180,12,28,HvDir);
    }
    [MenuItem("Tools/Nightjar/Read last local timings")]
    static void HvTimes(){
        var report=UnityEditorInternal.InternalEditorUtility.LoadSerializedFileAndForget("Library/LastBuild.buildreport")
            .OfType<UnityEditor.Build.Reporting.BuildReport>().FirstOrDefault();
        if(!report)return;
        var bundle=File.ReadAllText(TideOut+"/Build.txt");
        if(!bundle.Contains("Unity build errors 0")||File.GetLastWriteTime("Library/LastBuild.buildreport")<File.GetLastWriteTime(TideScene).AddMinutes(-35))return;
        File.WriteAllLines(TideOut+"/Timings.tsv",new[]{"Depth\tSeconds\tStage"}.Concat(report.steps.Select(step=>step.depth+"\t"+step.duration.TotalSeconds.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+"\t"+step.name.Replace("\n"," "))));
    }
    [MenuItem("Tools/Nightjar/Save Havens")]
    static void HvSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HvScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Copy(HvScene,"Library/NightjarReview/Havens "+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Havens");
    }
    [MenuItem("Tools/Nightjar/Review Havens")]
    static void HvLook(){
        var s=SceneManager.GetActiveScene();if(s.path!=HvScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Physics.SyncTransforms();CheckReachModels(s);
        var w=GameObject.Find("/"+TideName).GetComponent<KeelTide>();
        var test=new List<string>();
        foreach(var shore in havens){
            var a=shore.toe;var b=shore.rim;
            var f=Vector3.ProjectOnPlane(b-a,Y).normalized;var u=Vector3.Cross(Y,f);
            var top=b+f*.08f+Y*.013f;
            if(shore.grade!=0)top=b-2.42f*f+Y*.009f;
            var landing=b+f*2.17f;
            var cut=GameObject.Find(shore.source).GetComponent<MeshFilter>();
            if(cut.GetComponent<MeshCollider>().sharedMesh!=cut.sharedMesh||!cut.sharedMesh.name.StartsWith("Rescue opening"))throw new Exception(shore.label);
            foreach(float h in new[]{1.13f,1.85f})foreach(float lane in new[]{-.56f,0,.56f}){
                var offset=u*lane;
                float depth=h<1.4f?.73f:1.48f;
                var foot=Vector3.Lerp(a,top,InverseLerp(a.y,top.y,-.608f-depth))+offset;
                var start=a-f*3+offset;start.y=-.608f-depth;
                var g=new GameObject("Haven witness"){hideFlags=HideFlags.HideAndDontSave};
                g.transform.position=start;
                try{
                    var cc=g.AddComponent<CharacterController>();cc.radius=h<1.4f?.221f:.33f;cc.height=h;cc.center=Y*h*.5f;
                    cc.skinWidth=.025f;cc.minMoveDistance=0;cc.stepOffset=.28f;cc.slopeLimit=40;
                    Physics.SyncTransforms();
                    var lip=b+offset+Y*(shore.grade*offset.z);
                    var path=new[]{start,foot,top+offset,lip,landing+offset+Y*(shore.grade*offset.z),lip,top+offset,foot,start};
                    bool ok=true;Vector3 goal=start;
                    for(int j=1;j<path.Length&&ok;++j){
                        bool wet=j==1||j==8;
                        int n=CeilToInt(Vector3.Distance(path[j-1],path[j])/.082f);
                        for(int k=1;k<=n;++k){
                            goal=Vector3.Lerp(path[j-1],path[j],k/(float)n);
                            if(wet){
                                if(w.Surface(goal.x,goal.z)<-1){ok=false;break;}
                                cc.Move(Vector3.ClampMagnitude(goal-g.transform.position,.134f));
                            }else{
                                cc.Move(Vector3.ClampMagnitude(Vector3.ProjectOnPlane(goal-g.transform.position,Y),.108f));
                                cc.Move(-Y*.072f);
                            }
                            if(Vector3.Distance(goal,g.transform.position)>.189f){ok=false;break;}
                        }
                    }
                    test.Add($"{shore.label} {h} {lane} reached {g.transform.position:F3} target {goal:F3} {(ok?"PASS":"FAIL")}");
                }finally{Object.DestroyImmediate(g);}
            }
        }
        File.WriteAllLines(HvOut+"/Treads.txt",test);
        CaptureDistrict(HvOut,shot=>{
            foreach(var shore in havens){
                var a=shore.toe;var b=shore.rim;
                var f=Vector3.ProjectOnPlane(b-a,Y).normalized;var u=Vector3.Cross(Y,f);
                shot(shore.label+" from water",a-f*1.3f+Y*2.11f,b+Y*.11f,69);
                shot(shore.label+" from above",(a+b)/2+u*12+Y*7-f*3,(a+b)/2+f*2,67);
                shot(shore.label+" from land",b+f*2.22f+Y*1.59f,b-f*4,78);
            }
            shot("The cork float",P(576.14f,3.55f,3259.96f),P(577.39f,3.24f,3261.77f),53);
        });
    }
 }
}
