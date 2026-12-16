using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string GcScene="Assets/Scenes/Keelhouse Galleries.unity",GcOut=Out+"/Galleries",GcName="The eight galleries";
    static float GcA(int i)=>i==6||i==8?-68:-83;
    static float GcB(int i)=>i==8?181:171;
    static float GcX(int i,float cell)=>LerpUnclamped(GcA(i),GcB(i),cell*.1f);
    static Vector3 GcPos(int i,float bay,float lateral=0,float height=0)=>Mouth(i,GcX(i,bay),height,lateral);
    static void GcShots(string label){
        HazePhotos(label,GcOut,s=>{
            int n=0;
            for(int i=1;i<=8;i++){
                void V(string name,float a,float x,float b,float z,float y=1.56f,float f=77){
                    s((++n).ToString("00")+" "+seaCalls[i]+" "+name,GcPos(i,a,x,1.61f),GcPos(i,b,z,y),f);
                }
                V("From Gale",11.73f,-1.2f,8.29f,.6f,4.94f,67);
                V("First bay",9.65f,1.54f,8,1.6f,2.74f);
                V("Middle",5.96f,-1.59f,4.55f,-.7f,2.81f);
                V("Towards sea",.22f,-.86f,3,0,3.26f);
                V("Inside",-.38f,.4f,.82f,.3f,5.49f);
            }
        },40);
    }
    static void GcSurveyGround(){
        var row=new List<string>{"gate\tbay\tacross\tx\ty\tz\tsurface\tdelta\tinside\tceiling"};
        var near=new List<string>{"gate\tpath\tmesh\tmin\tmax\tphysics"};
        var rs=Object.FindObjectsOfType<MeshRenderer>();
        var bounds=new List<string>{"passage\twest\teast\tlength"};
        for(int i=1;i<=8;i++){
            var west=GcPos(i,0);var east=GcPos(i,10);
            bounds.Add($"{seaCalls[i]}\t{west:F3}\t{east:F3}\t{Vector3.Distance(west,east):F3}");
            var box=new Bounds(west,Y*20+Z*14);box.Encapsulate(east+Y*10);box.Encapsulate(east-Y);
            foreach(var r in rs)if(r.enabled&&r.name!=FarTag&&r.name!=GsTag&&box.Intersects(r.bounds)){
                var mf=r.GetComponent<MeshFilter>();
                near.Add($"{seaCalls[i]}\t{QuPath(r.transform)}\t{(mf&&mf.sharedMesh?mf.sharedMesh.name:"-")}\t{r.bounds.min:F2}\t{r.bounds.max:F2}\t{r.GetComponent<Collider>()!=null}");
            }
            for(int j=-8;j<=212;j++)foreach(var side in new[]{-5.6f,-4.5f,-3f,-1.5f,0,1.5f,3,4.5f,5.6f}){
                var q=GcPos(i,j*.05f,side);
                bool ok=Physics.Raycast(q+Y*.475f,-Y,out var floor,1,~0,QueryTriggerInteraction.Ignore);
                var hit=Physics.OverlapCapsule(q+Y*.33f,q+Y*1.82f,.257f,~0,QueryTriggerInteraction.Ignore);
                bool roof=Physics.Raycast(q+Y*2.1f,Y,out var ceil,12,~0,QueryTriggerInteraction.Ignore);
                row.Add($"{seaCalls[i]}\t{j*.05f:F2}\t{side:F1}\t{q.x:F3}\t{q.y:F3}\t{q.z:F3}\t{(ok?floor.collider.name:"gap")}\t{(ok?floor.point.y-q.y:-99):F3}\t{string.Join("|",hit.Select(t=>t.name))}\t{(roof?ceil.point.y-q.y:99):F2}");
            }
        }
        File.WriteAllLines(GcOut+"/Extents.tsv",bounds);
        File.WriteAllLines(GcOut+"/Existing.tsv",near);File.WriteAllLines(GcOut+"/Ground.tsv",row);
    }
    [MenuItem("Tools/Nightjar/Survey Galleries")]
    static void GcSurvey(){
        HpClean();
        var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=HsScene)throw new Exception("Open Handspan or Trials");
        if(s.path!=HsScene)s=EditorSceneManager.OpenScene(HsScene);
        Physics.SyncTransforms();
        Directory.CreateDirectory(GcOut);GcSurveyGround();GcShots("Before");
    }
 }
}
