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
    const string LitScene="Assets/Scenes/Keelhouse Littoral.unity", LitOut=Out+"/Littoral", LitDir=Dir+"/Littoral";
    const int LitX=-1080,LitZ=-3500,LitW=1080,LitH=2200,LitStep=3;
    sealed class LitGrid {
        public float[] top=Enumerable.Repeat(500f,LitW*LitH).ToArray();
        public int[] ids=new int[LitW*LitH];
        public List<string> names=new List<string>{"Free"};
        public int id;
        public void Mark(Vector3 a,Vector3 b,Vector3 c){
            float y=Min(a.y,Min(b.y,c.y));
            if(y>400||Max(a.y,Max(b.y,c.y))< -3)return;
            float x0=Min(a.x,Min(b.x,c.x)),x1=Max(a.x,Max(b.x,c.x)),z0=Min(a.z,Min(b.z,c.z)),z1=Max(a.z,Max(b.z,c.z));
            if(x1<LitX||x0>=LitX+LitW*LitStep||z1<LitZ||z0>=LitZ+LitH*LitStep)return;
            if(Max(x1-x0,z1-z0)>4){
                Vector3 d=(a+b)*.5f,e=(b+c)*.5f,f=(c+a)*.5f;
                Mark(a,d,f);Mark(d,b,e);Mark(f,e,c);Mark(d,e,f);return;
            }
            int u=Max(0,FloorToInt((x0-LitX)/LitStep)),v=Min(LitW-1,FloorToInt((x1-LitX)/LitStep));
            int l=Max(0,FloorToInt((z0-LitZ)/LitStep)),h=Min(LitH-1,FloorToInt((z1-LitZ)/LitStep));
            for(int j=l;j<=h;j++)for(int i=u;i<=v;i++){int k=i+LitW*j;if(y<top[k]){top[k]=y;ids[k]=id;}}
        }
        public void Run(){
            var skipped=new List<string>();
            var vv=new List<Vector3>();var tt=new List<int>();
            foreach(var f in Object.FindObjectsOfType<MeshFilter>()){
                var mesh=f.sharedMesh;var r=f.GetComponent<MeshRenderer>();
                if(!mesh||!r||!r.enabled||!r.sharedMaterial||f.name.Contains(FarTag))continue;
                var b=r.bounds;
                if(b.min.y>400||b.max.y< -3)continue;
                var mat=r.sharedMaterial;
                if(mat.shader.name==SurfaceShader||f.name=="Volumetric Fog"||Max(b.size.x,b.size.z)>13000||!mesh.isReadable){skipped.Add(f.name+" | "+mat.shader.name+" | "+b);continue;}
                id=names.Count;names.Add(f.name);
                var m=f.transform.localToWorldMatrix;
                mesh.GetVertices(vv);for(int i=0;i<vv.Count;i++)vv[i]=m.MultiplyPoint3x4(vv[i]);
                for(int j=0;j<mesh.subMeshCount;j++){
                    if(mesh.GetTopology(j)!=MeshTopology.Triangles)continue;
                    mesh.GetTriangles(tt,j);
                    for(int i=0;i<tt.Count;i+=3)Mark(vv[tt[i]],vv[tt[i+1]],vv[tt[i+2]]);
                }
            }
            File.WriteAllLines(LitOut+"/Mesh names.txt",names);
            File.WriteAllLines(LitOut+"/Skipped.txt",skipped);
            using(var w=new BinaryWriter(File.Create(LitOut+"/Headroom.bin"))){
                for(int k=0;k<top.Length;k++){w.Write(top[k]);w.Write(ids[k]);}
            }
        }
    }
    [MenuItem("Tools/Nightjar/Survey Littoral")]
    static void LitSurvey(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=MudScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Saved Soil required");
        Directory.CreateDirectory(LitOut);
        var scan=Object.FindObjectsOfType<MeshFilter>().Where(f=>f.name.StartsWith("Bloom White trunks")||f.name.StartsWith("Bloom Joined branches")||f.name=="10 Pearl arcade"||f.name=="11 Growth bands"||f.name=="Keel Scalloped collection lips"||f.name=="Keel Grader arches"||f.name=="Keel Flying arches").ToArray();
        File.WriteAllLines(LitOut+"/Stands.tsv",scan.SelectMany(o=>o.GetComponentsInChildren<MeshFilter>()).Select(f=>f.transform.parent.name+" | "+f.name+" | "+f.sharedMesh.vertexCount+" | "+f.GetComponent<MeshRenderer>().bounds+" | "+AssetDatabase.GetAssetPath(f.sharedMesh)+" | "+string.Join(",",f.GetComponents<Collider>().Select(c=>c.name))));
        new LitGrid().Run();
        File.WriteAllLines(LitOut+"/Width.tsv",Enumerable.Range(0,LitH).Select(j=>(LitZ+j*LitStep+3)+"\t"+Width(LitZ+j*LitStep+3)));
        if(!File.Exists(LitOut+"/Before/01 Both groves.jpg"))LitShots(LitOut+"/Before");
        Debug.Log("Littoral survey complete");
    }
 }
}
