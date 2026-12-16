using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UdonSharpEditor;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string TideScene="Assets/Scenes/Keelhouse Tide.unity", TideDir=Dir+"/Tide", TideOut=Out+"/Swim", TideName="Two striped slips";
    [MenuItem("Tools/Nightjar/Register Tide")]
    static void TideRegister(){
        foreach(string src in new[]{"KeelTide","KeelTideSeat"}){
            string file=TideDir+"/"+src;
            if(AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(file+".asset"))continue;
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(file+".cs");
            if(!program.sourceCsScript)throw new Exception(src);
            AssetDatabase.CreateAsset(program,file+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    static void TideTree(KeelTide water){
        var data=File.ReadAllLines(TideOut+"/Index/Sea.txt").Select(l=>l.Split(' ').Select(t=>float.Parse(t,System.Globalization.CultureInfo.InvariantCulture)).ToArray()).ToArray();
        var n=data.Length;
        if(n!=552)throw new Exception("Resurvey the Sound");
        var a=water.cornerA=new Vector3[n];var b=water.cornerB=new Vector3[n];var c=water.cornerC=new Vector3[n];
        var lo=new Vector3[n];var hi=new Vector3[n];
        for(int i=0;i<n;++i){
            var row=data[i];
            Vector3 Pt(int j)=>P(row[j],row[j+1],row[j+2]);
            a[i]=Pt(0);b[i]=Pt(3);c[i]=Pt(6);
            lo[i]=Vector3.Min(a[i],Vector3.Min(b[i],c[i]));hi[i]=Vector3.Max(a[i],Vector3.Max(b[i],c[i]));
            if(hi[i].y!=lo[i].y||Vector3.Cross(b[i]-a[i],c[i]-a[i]).y<=0)throw new Exception("Wet triangle "+i);
        }
        var tree=water.boundsXZ=new Vector4[2*n-1];
        var end=water.nextNode=new int[tree.Length];var face=water.face=new int[tree.Length];
        int cursor=0;
        void Bake(int[] ids){
            var min=lo[ids[0]];var max=hi[ids[0]];
            foreach(int id in ids){min=Vector3.Min(min,lo[id]);max=Vector3.Max(max,hi[id]);}
            int ix=cursor++;tree[ix]=new Vector4(min.x,min.z,max.x,max.z);
            face[ix]=ids.Length==1?ids[0]:-1;
            if(ids.Length>1){
                int axis=max.x-min.x>max.z-min.z?0:2;
                ids=ids.OrderBy(i=>lo[i][axis]+hi[i][axis]).ToArray();
                Bake(ids.Take(ids.Length/2).ToArray());Bake(ids.Skip(ids.Length/2).ToArray());
            }
            end[ix]=cursor;
        }
        Bake(Enumerable.Range(0,n).ToArray());
        if(cursor!=tree.Length)throw new Exception("Short tide index");
    }
    static void TideCopy(UdonSharp.UdonSharpBehaviour u){
        UdonSharpEditorUtility.CopyProxyToUdon(u);EditorUtility.SetDirty(u);
        EditorUtility.SetDirty(UdonSharpEditorUtility.GetBackingUdonBehaviour(u));
    }
    [MenuItem("Tools/Nightjar/Build Tide")]
    static void TideBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=MatScene&&s.path!=TideScene))throw new Exception("Open saved Mat or Tide");
        if(!File.Exists(TideScene)&&!AssetDatabase.CopyAsset(MatScene,TideScene))throw new Exception("Copy Mat");
        if(s.path!=TideScene)s=EditorSceneManager.OpenScene(TideScene,OpenSceneMode.Single);
        var old=GameObject.Find("/"+TideName);
        if(old)Object.DestroyImmediate(old);
        var k=new Keelhouse{root=new GameObject(TideName).transform,srCoat=AssetDatabase.LoadAssetAtPath<Material>(MatDir+"/Indigo.mat")};
        k.TideRamp("South shore",P(86,-2.47f,-17),P(86,.018f,-8.95f),1.19f);
        k.TideRamp("Raft return",P(1031,-1.89f,-1432.5f),P(1038.12f,.16f,-1432.5f),.99f);
        var water=UdonSharpUndo.AddComponent<KeelTide>(k.root.gameObject);TideTree(water);TideCopy(water);
        foreach(var seat in s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<VRC.SDK3.Components.VRCStation>(true))){
            var contact=seat.GetComponent<KeelTideSeat>();
            if(!contact)contact=UdonSharpUndo.AddComponent<KeelTideSeat>(seat.gameObject);
            contact.water=water;TideCopy(contact);
        }
        CheckReachModels(s);AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Tide");
        TideInspect();
    }
    [MenuItem("Tools/Nightjar/Save Tide")]
    static void TideSave(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=TideScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Copy(TideScene,"Library/NightjarReview/Tide "+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Tide");
    }
    void TideRamp(string label,Vector3 a,Vector3 b,float r){
        var side=Vector3.Cross(Y,b-a).normalized;var edge=side*r;
        Face(a-edge,b-edge,b+edge,a+edge,srDark);Face(a+edge-Y*.18f,b+edge-Y*.18f,b-edge-Y*.18f,a-edge-Y*.18f,srDark);
        foreach(int sign in sides){
            Vector3 rail=edge*sign;
            Beam(a+rail-Y*.056f,b+rail-Y*.056f,.114f,.25f,srTeal);
            Beam(a+rail+Y*.85f,b+rail+Y*.85f,.088f,.095f,srGold);
            for(int i=0;i<=4;++i){
                var p=Vector3.Lerp(a,b,i*.25f)+rail;
                Bar(p-Y*1.36f,p+Y*.98f,.078f,srTeal,9);
                Bar(p+Y*.9f,p+Y*1.01f,.091f,srCloth,9);
                if(i!=2)continue;
                Bar(p+Y*.84f,p+Y*2.15f,.059f,srTeal,9);
                for(int stripe=0;stripe<5;++stripe)Bar(p+Y*(1.38f+.14f*stripe),p+Y*(1.52f+.14f*stripe),.085f,stripe%2==0?srCloth:srRed,9);
                Bar(p+Y*2.08f,p+Y*2.19f,.106f,srGold,9);
            }
        }
        SrPart(label+" returns",1,true);
        int count=CeilToInt(Vector3.Distance(a,b)/.285f);
        for(int i=0;i<count;++i){
            var u=Vector3.Lerp(a,b,i/(float)count)+Y*.016f;
            var v=Vector3.Lerp(a,b,(i+.957f)/count)+Y*.016f;
            WetBoard(u-edge,u+edge,v+edge,v-edge,i%4==0?srCloth:srPine);
        }
        SrPart(label+" treads",0);
    }
    static void StripedRampChecks(){
        var log=new List<string>();
        void Walk(string name,Vector3 a,Vector3 b,Vector3 end){
            var side=Vector3.Cross(Y,b-a).normalized;
            foreach(float h in new[]{1.13f,1.85f})foreach(float lane in new[]{-.47f,0,.47f}){
                var g=new GameObject("Recovery witness"){hideFlags=HideFlags.HideAndDontSave};
                var off=lane*side;
                float f=InverseLerp(a.y,b.y,h<1.4f?-1.3f:(name=="South"?-2.065f:-1.731f));
                var start=Vector3.Lerp(a,b,f);
                g.transform.position=start+off+Y*.34f;
                try{
                    var cc=g.AddComponent<CharacterController>();cc.radius=h<1.4f?.221f:.33f;cc.height=h;cc.center=Y*h*.5f;
                    cc.skinWidth=.025f;cc.minMoveDistance=0;cc.stepOffset=.28f;cc.slopeLimit=40;
                    Physics.SyncTransforms();
                    for(int i=0;i<16;i++)cc.Move(-Y*.067f);
                    var contact=g.transform.position;
                    bool success=cc.isGrounded&&Abs(contact.y-start.y)<.14f;
                    Vector3 goal=start+off;
                    var points=new[]{start,b,end,b,start};
                    for(int j=1;j<points.Length&&success;++j){
                        int n=CeilToInt(Vector3.Distance(points[j-1],points[j])/.085f);
                        for(int k=1;k<=n;++k){
                            goal=Vector3.Lerp(points[j-1],points[j],k/(float)n)+off;
                            cc.Move(Vector3.ClampMagnitude(Vector3.ProjectOnPlane(goal-g.transform.position,Y),.098f));
                            cc.Move(-Y*.08f);
                            if(Vector3.Distance(goal,g.transform.position)>.17f){success=false;break;}
                        }
                    }
                    log.Add($"{name} {h} {lane} contact {contact:F3} end {g.transform.position:F3} target {goal:F3} {(success?"PASS":"FAIL")}");
                }finally{Object.DestroyImmediate(g);}
            }
        }
        Walk("South",P(86,-2.47f,-17),P(86,.018f,-8.95f),P(86,0,-6.8f));
        Walk("Pontoon",P(1031,-1.89f,-1432.5f),P(1038.12f,.16f,-1432.5f),P(1039,.14f,-1432.5f));
        File.WriteAllLines(TideOut+"/Treads.txt",log);
    }
    [MenuItem("Tools/Nightjar/Inspect Tide")]
    static void TideInspect(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=TideScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Physics.SyncTransforms();
        var obj=GameObject.Find("/"+TideName);
        var u=obj.GetComponent<KeelTide>();
        var seats=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<VRC.SDK3.Components.VRCStation>(true)).ToArray();
        var lines=new List<string>{"Stations "+seats.Length+" bound "+seats.Count(o=>o.GetComponent<KeelTideSeat>()?.water==u),"Faces "+u.cornerA.Length};
        void Sample(float x,float z){lines.Add($"Surface {x} {z} {u.Surface(x,z):F4}");}
        Sample(532.03f,3215.51f);Sample(530,3219.59f);Sample(530,3219.61f);Sample(50,-60);Sample(50,-200);Sample(-212.25f,-44);Sample(1033,-1457);Sample(86,-18);
        File.WriteAllLines(TideOut+"/Water.txt",lines);
        StripedRampChecks();
        CaptureDistrict(TideOut,shot=>{
            shot("South",P(85.6f,.05f,-18),P(86,.5f,-8),73);
            shot("South high",P(80,5,-15),P(86,-.52f,-11),68);
            shot("Pontoon",P(1030,.03f,-1432.3f),P(1038,.5f,-1432.5f),72);
            shot("Pontoon high",P(1043,6,-1426),P(1037,-.35f,-1432.5f),68);
        });
    }
 }
}
