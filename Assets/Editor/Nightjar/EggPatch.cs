using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string EggOut=Out+"/LastPond", EggDir=Dir+"/LastPond", EggScene="Assets/Scenes/Keelhouse Sieve.unity", EggName="The Egg Sieve";
    static Mesh EggAsset(Mesh m,string key,string dir=EggDir){
        m.name=key;
        string path=dir+"/"+key+".asset";
        var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!old){AssetDatabase.CreateAsset(m,path);return m;}
        old.Clear();EditorUtility.CopySerialized(m,old);old.UploadMeshData(false);EditorUtility.SetDirty(old);Object.DestroyImmediate(m);return old;
    }
    static void EggRetrofit(bool build){
        if(build){
            EggSubfloor("Lantern Players door");
            EggSubfloor("Lantern Upper balcony");
            // Re-seat this one diagonal half a panel north, on the paired rain collectors.
            string key="Keel Oculus 3";
            var brace=GameObject.Find(key);
            var model=Object.Instantiate(AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+key+".asset"));
            var idx=model.triangles;var vs=model.vertices;
            if(idx.Length!=50688)throw new Exception("Check third oculus topology");
            var group=idx.Skip(15696*3).Take(16*3).Distinct().ToArray();
            if(group.Select(j=>vs[j]).Distinct().Count()!=10||group.Any(j=>vs[j].x<606||vs[j].x>640||vs[j].z<1503||vs[j].z>1525))throw new Exception("Check third oculus strut");
            foreach(int j in group)vs[j]+=vs[j].y<960?P(-5.38f,1.2f,12.6f):P(-4.65f,1.02f,11.5f);
            model.vertices=vs;model.RecalculateBounds();
            var moved=EggAsset(model,"Northern stay");brace.GetComponent<MeshFilter>().sharedMesh=moved;
            var mc=brace.GetComponent<MeshCollider>();mc.sharedMesh=null;mc.sharedMesh=moved;
        }
        foreach(string title in new[]{"Stepped evaporation pans","Mist sails and downpipes"}){
            bool pole=title.StartsWith("Mist");
            var f=GameObject.Find(Branch+"/"+title).GetComponent<MeshFilter>();
            var far=f.transform.Find(FarTag);
            string slip=EggOut+(pole?"/Canvas.txt":"/Shelf.txt");
            var w=far?far.GetComponent<MeshFilter>():null;
            var c=f.GetComponent<MeshCollider>();
            if(!build){
                File.WriteAllLines(slip,new[]{AssetDatabase.GetAssetPath(f.sharedMesh),w?AssetDatabase.GetAssetPath(w.sharedMesh):"",AssetDatabase.GetAssetPath(c.sharedMesh)});continue;
            }
            var refs=File.ReadAllLines(slip);
            Mesh Revise(int which){
                var old=AssetDatabase.LoadAssetAtPath<Mesh>(refs[which]);
                if(!old||!old.isReadable)throw new Exception(refs[which]);
                var mesh=Object.Instantiate(old);
                var v=mesh.vertices;
                if(pole){
                    // Lift the low hem and gutter together, leaving the foot of the drop pipe and the crown fixed.
                    for(int i=0;i<v.Length;i++){
                        var p=v[i];
                        if(p.x<606||p.z<1484)continue;
                        p.y+=.94f*InverseLerp(961,964,p.y)*InverseLerp(986,969,p.y);
                        v[i]=p;
                    }
                    mesh.vertices=v;mesh.RecalculateBounds();
                }else{
                    for(int part=0;part<mesh.subMeshCount;part++){
                        var idx=mesh.GetTriangles(part);
                        var keep=new List<int>();
                        for(int j=0;j<idx.Length;j+=3){
                            var a=v[idx[j]];var b=v[idx[j+1]];var d=v[idx[j+2]];
                            var p=(a+b+d)/3;
                            if(Abs(p.x-621.48f)<.17f&&p.z>1482.92f&&p.z<1515.12f&&p.y>963.001f&&p.y<964.31f)continue;
                            // Keep only the real slate bed in collision. Preserve shell walls and salt heaps.
                            bool FlatBox(Vector3 q)=>Abs(q.y-962.155f)<.003f||Abs(q.y-961.985f)<.003f;
                            if(which==2&&p.x>611&&p.x<621.4f&&p.z>1499&&p.z<1513.43f&&FlatBox(a)&&FlatBox(b)&&FlatBox(d))continue;
                            keep.Add(idx[j]);keep.Add(idx[j+1]);keep.Add(idx[j+2]);
                        }
                        mesh.SetTriangles(keep,part);
                    }
                }
                return EggAsset(mesh,(pole?"Fog sail ":"Sieve rail ")+which);
            }
            f.sharedMesh=Revise(0);if(w)w.sharedMesh=Revise(1);
            c.sharedMesh=null;c.sharedMesh=pole?f.sharedMesh:Revise(2);
        }
    }
    static void EggViews(string where){
        BoardTrial(where);
        CaptureDistrict(where,shot=>{
            void V(string name,float x,float y,float z,float a,float h,float b,float fov=68)=>shot(name,P(x,y,z),P(a,h,b),fov);
            V("01 From the compass",624,964.61f,1495,621,963.8f,1504);
            V("02 One return",623.1f,964.61f,1502.4f,616.3f,963,1504);
            V("03 The white sail",606,971,1492,619,965,1505);
            V("04 Two ramps",616,974,1507,618,962,1506);
            V("05 From under canvas",618.14f,964.3f,1502.18f,615.77f,963.25f,1507.18f,72);
            V("06 Small beach",617.46f,964.41f,1508.48f,613.4f,962.54f,1507.35f,41);
            V("07 The egg sieve",617.45f,964.01f,1505.92f,616.89f,963.62f,1506.34f,52);
            V("08 The nest",614.04f,962.85f,1506.88f,613.4f,962.6f,1507.35f,42);
            V("09 At the screen",617.82f,964.14f,1507.12f,613.4f,962.63f,1507.35f,66);
            V("10 Return",618.02f,964.33f,1509.65f,622.5f,964.2f,1510.65f,76);
            V("11 Clear above",623.5f,964.61f,1510,620,969,1505,82);
            V("12 High pans",636,977,1527,613,967,1499,76);
        });
    }
    [MenuItem("Tools/Nightjar/Survey Sieve")]
    static void EggSurvey(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||s.path!=SrScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Saved Wash only");
        EggRetrofit(false);EggViews(EggOut+"/Before");
    }
    // A banked run once used a single flat diagonal under six twisted planks.
    // Divide its backing into the same six spans so no corner emerges through oak.
    static void EggSubfloor(string title){
        var top=GameObject.Find(title+" boards").GetComponent<MeshFilter>().sharedMesh.vertices;
        var f=GameObject.Find(title).GetComponent<MeshFilter>();
        var m=Object.Instantiate(AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+title+".asset"));
        var v=m.vertices.ToList();var colors=m.colors32.ToList();var normals=m.normals.ToList();
        var idx=m.triangles;var faces=new List<int>();int changed=0;
        if(m.subMeshCount!=1||colors.Count!=v.Count||normals.Count!=v.Count)throw new Exception("Lining "+title);
        for(int t=0;t<idx.Length;t+=3){
            bool match=false;
            for(int j=0;j<top.Length&&t+5<idx.Length;j+=24){
                var a=v[idx[t]];var b=v[idx[t+1]];
                if((a+Y*.014f-top[j]).sqrMagnitude>.000001f||(b+Y*.014f-top[j+1]).sqrMagnitude>.000001f)continue;
                var c=v[idx[t+2]];var d=v[idx[t+5]];
                if(idx[t]!=idx[t+3]||idx[t+2]!=idx[t+4])throw new Exception(title+" top indices");
                int start=v.Count;
                for(int k=0;k<=6;k++){
                    float u=k/6f;
                    var left=Vector3.Lerp(a,d,u);var right=Vector3.Lerp(b,c,u);
                    v.Add(left);v.Add(right);
                    for(int l=0;l<2;l++){colors.Add(colors[idx[t+l]]);normals.Add(normals[idx[t+l]]);}
                    int i=start+2*k;
                    if(k<6)faces.AddRange(new[]{i,i+1,i+3,i,i+3,i+2});
                }
                changed++;match=true;t+=3;break;
            }
            if(!match){faces.Add(idx[t]);faces.Add(idx[t+1]);faces.Add(idx[t+2]);}
        }
        if(changed*24!=top.Length)throw new Exception(title+" supporting strips "+changed);
        m.SetVertices(v);m.SetColors(colors);m.SetNormals(normals);m.SetTriangles(faces,0);
        f.sharedMesh=EggAsset(m,title+" lining");
    }
 }
}
