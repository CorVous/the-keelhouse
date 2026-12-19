using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // The gallery is carried below the swept perimeter of the pivoting charts.
    // The truss returns to the railway on the inboard side of each cast.
    void ByCradle(float z,float start,float end,bool far){
        var p=ByWalk(z,0,-.78f);var d=ByRoad(z,-8.45f,-.86f);
        var a=p-Y*32;var b=d-Y*32;
        Beam(ByWalk(z,-2.42f,-.83f),ByWalk(z,2.42f,-.83f),1.17f,1.03f,byOx);
        Beam(p,a,1.18f,1.24f,byOx);Beam(a,b,1.32f,1.55f,byOx);
        Beam(b,d,1.56f,1.72f,byInk);
        var toe=b-Y*17;
        Beam(b,toe,1.4f,1.54f,byInk);Beam(a,toe,1.12f,1.39f,byOx);
        if(far)return;
        foreach(int side in sides)
            Beam(p-Y*11,ByWalk(Clamp(z+side*8,start,end),0,-.7f),.54f,.62f,byInk);
        Beam(a+Y*.85f,b+Y*.85f,1.56f,.25f,byEdge);
        int n=Max(2,RoundToInt(Vector3.Distance(a,b)/11));
        for(int k=1;k<n;k++){
            float u=k/(float)n;
            var foot=Vector3.Lerp(a,toe,u);
            Beam(foot,Vector3.Lerp(a,b,u),.47f,.53f,byEdge);
            Beam(foot,Vector3.Lerp(a,b,(k+1f)/n),.39f,.41f,byOx);
        }
        foreach(var q in new[]{p,a,b})Block(q,1.94f,1.32f,1.96f,byInk);
    }
    static string FitCradles(bool apply) {
        var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(sc.path!="Assets/Scenes/Keelhouse.unity"||sc.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open clean Keelhouse");
        int[] limits={-1552,-1416,-1274,-1174,-1054,-924,-836,-714,-606,-504,-410};
        var owners=new Dictionary<Vector3,int>();
        var loc=new List<(float z,float start,float end)>();
        for(int l=1;l<limits.Length;l++){
            int start=limits[l-1],end=limits[l];
            Vector3 D(float z,float side,float y)=>ByWalk(z,side,y);
            const float width=2.42f;
            int n=Max(1,RoundToInt(Vector3.Distance(ByWalk(start),ByWalk(end))/23));
            for(int j=0;j<n;j++){
                float z=Lerp(start,end,(j+.5f)/n);
                var k=new Keelhouse();
                void Beam(Vector3 u,Vector3 v,float w,float h,Color color)=>k.Beam(u,v,w,h,color);
                var p=D(z,-width,-.86f);var d=ByRoad(z,-8.45f,-.86f);
                    var toe=d-Y*23.3f;var mid=Vector3.Lerp(p,d,.57f);
                    Beam(p,d,1.14f,1.47f,byOx);Beam(p,toe,.95f,1.17f,byOx);Beam(toe,d,1.5f,1.54f,byInk);
                    {
                        var knee=Vector3.Lerp(p,toe,.57f);
                        Beam(knee,mid,.73f,.74f,byEdge);
                        Beam(knee,d,.69f,.66f,byOx);Beam(knee,Vector3.Lerp(p,d,.25f),.47f,.57f,byOx);
                        foreach(int sign in sides)Beam(knee,D(Clamp(z+sign*9,start,end),width,-.59f),.45f,.48f,byInk);
                        Beam(p+Y*.36f,d+Y*.36f,1.38f,.264f,byEdge);
                    }

                foreach(var x in k.verts)owners[x]=loc.Count;
                loc.Add((z,start,end));
            }
        }
        var report=new List<string>();var updates=new List<Action>();var touched=new HashSet<Mesh>();
        foreach(var f in sc.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshFilter>(true))){
            var renderer=f.GetComponent<MeshRenderer>();
            if(!renderer||!renderer.sharedMaterial||renderer.sharedMaterial.name!="Chart brass"||!f.sharedMesh||!touched.Add(f.sharedMesh))continue;
            var m=f.sharedMesh;
            if(m.subMeshCount!=1||!m.isReadable)throw new Exception(m.name);
            var xyz=m.vertices;var old=m.triangles;
            var local=new Dictionary<Vector3,int>();
            foreach(var pt in xyz)if(owners.TryGetValue(pt,out int tagId))local[pt]=tagId;
            if(local.Count==0)continue;
            // Earlier cuts subdivided individual beam faces. Recover those new
            // corners only within the same connected, face-adjacent solid.
            bool growth=true;
            while(growth){
                growth=false;
                for(int j=0;j<old.Length;j+=3){
                    var a=xyz[old[j]];var b=xyz[old[j+1]];var c=xyz[old[j+2]];
                    if(!(local.TryGetValue(a,out int k)||local.TryGetValue(b,out k)||local.TryGetValue(c,out k)))continue;
                    foreach(var pt in new[]{a,b,c})if(!local.ContainsKey(pt)){if(Abs(pt.z-loc[k].z)>10f)throw new Exception("Support outside bay");local.Add(pt,k);growth=true;}
                }
            }
            int[] tag=xyz.Select(pt=>local.TryGetValue(pt,out int i)?i:-1).ToArray();
            if(tag.All(q=>q<0))continue;
            var owned=new Dictionary<int,int>();int mixed=0;
            var keep=new List<int>();
            for(int j=0;j<old.Length;j+=3){
                int a=tag[old[j]],b=tag[old[j+1]],c=tag[old[j+2]];
                if(a==b&&b==c&&c>=0){owned[a]=(owned.TryGetValue(a,out int k)?k:0)+1;continue;}
                if(a>=0||b>=0||c>=0)mixed++;
                keep.Add(old[j]);keep.Add(old[j+1]);keep.Add(old[j+2]);
            }
            var added=new Keelhouse();
            foreach(var pair in owned){
                var cell=loc[pair.Key];
                added.ByCradle(cell.z,cell.start,cell.end,pair.Value<100);
            }
            report.Add(string.Join("\t",m.name,owned.Count,mixed,string.Join(",",owned.Values),m.vertexCount,added.verts.Count,AssetDatabase.GetAssetPath(m)));
            if(mixed>0||owned.Values.Any(n=>n<36||n>190&&!(n==222&&m.name=="Camber 23")||n>52&&n<118)||owned.Count==0||m.vertexCount+added.verts.Count>=65535||f.transform.localToWorldMatrix!=Matrix4x4.identity||m.uv.Length!=xyz.Length||m.colors32.Length!=xyz.Length||m.normals.Length!=xyz.Length||m.GetVertexAttributes().Length!=4){
               report.Add("Check "+m.name);continue;
            }
            updates.Add(()=>{
                added.ByTag(2);
                var ns=m.normals.Concat(added.normals).ToArray();
                var cs=m.colors32.Concat(added.colors).ToArray();
                var uv=m.uv.Concat(added.byUv).ToArray();
                var tri=keep.Concat(added.indices.Select(k=>k+xyz.Length)).ToArray();
                var remap=Enumerable.Repeat(-1,xyz.Length+added.verts.Count).ToArray();
                var order=tri.Distinct().ToArray();
                for(int j=0;j<order.Length;j++)remap[order[j]]=j;
                var all=xyz.Concat(added.verts).ToArray();
                if(m.GetVertexAttributes().Length!=4)throw new Exception("Channels "+m.name);
                m.Clear();
                m.vertices=order.Select(k=>all[k]).ToArray();
                m.normals=order.Select(k=>ns[k]).ToArray();m.colors32=order.Select(k=>cs[k]).ToArray();m.uv=order.Select(k=>uv[k]).ToArray();
                m.triangles=tri.Select(k=>remap[k]).ToArray();
                m.RecalculateBounds();EditorUtility.SetDirty(m);AssetDatabase.SaveAssetIfDirty(m);
            });
        }
        File.WriteAllLines("Tools/SurfaceReview/Output/Cradles.tsv",report);
        if(apply&&updates.Count==report.Count&&updates.Count>=19)foreach(var job in updates)job();
        return $"Supports {loc.Count}, meshes {updates.Count}, output {report.Count}, dirty {sc.isDirty}";
    }
 }
}
