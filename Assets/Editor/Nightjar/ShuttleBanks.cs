using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string TbbOut=StlOut+"/Banks";
    static readonly string[] TbbNames={"Fen Intertidal shelf","Soil Settling beds"};
    static Mesh TbbMesh(Mesh source,int id,string choice){
        string name=id==0?"Shelf":"Flats";
        int n=id==0?296:220,m=id==0?200:192;
        var xyz=source.vertices;var normal=source.normals;var c=source.colors32;
        var uv=new List<Vector4>();source.GetUVs(3,uv);
        if(source.vertexCount!=(n+1)*(m+1)||normal.Length!=xyz.Length||c.Length!=xyz.Length||uv.Count!=xyz.Length||
            source.subMeshCount!=1||source.GetIndexCount(0)!=n*m*6||source.vertexAttributeCount!=4)
            throw new Exception("Bank topology "+source.name);
        var old=source.triangles;
        for(int i=0;i<xyz.Length;i++){
            var p=xyz[i];int x=i/(m+1),z=i%(m+1);
            var q=id==0?P(-279+.81f*x,p.y,-82+.81f*z):P(647+.5f*z,p.y,-605+.5f*x);
            if((q-p).sqrMagnitude>.000001f)throw new Exception("Bank coordinates "+i);
        }
        var bytes=File.ReadAllBytes(StlOut+"/"+name+" "+choice+".bin");
        if(bytes.Length%6!=0||bytes.Length>=old.Length*2)throw new Exception("Index buffer");
        var used=new Dictionary<int,int>();
        var ix=new int[bytes.Length/2];
        for(int i=0;i<ix.Length;i++){
            int k=BitConverter.ToUInt16(bytes,2*i);
            if(k>=xyz.Length)throw new Exception("Missing bank vertex");
            if(!used.TryGetValue(k,out int t))used.Add(k,t=used.Count);
            ix[i]=t;
        }
        int[] map=used.OrderBy(a=>a.Value).Select(a=>a.Key).ToArray();
        var result=new Mesh{name="Shuttle "+name+" "+choice};
        result.vertices=map.Select(k=>xyz[k]).ToArray();
        result.normals=map.Select(k=>normal[k]).ToArray();
        result.colors32=map.Select(k=>c[k]).ToArray();
        result.SetUVs(3,map.Select(k=>uv[k]).ToList());
        result.triangles=ix;result.bounds=source.bounds;
        string path=StlDir+"/"+result.name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!mesh){AssetDatabase.CreateAsset(result,path);mesh=result;}
        else{
            if(!mesh.vertices.SequenceEqual(result.vertices)||!mesh.triangles.SequenceEqual(result.triangles)||!mesh.colors32.SequenceEqual(result.colors32))
                throw new Exception("Existing bank asset differs");
            Object.DestroyImmediate(result);
        }
        return mesh;
    }
    static void TbbTargets(Action<string,Vector3,Vector3,float> shot){
        shot("51 Spatfall",P(-6.94f,1.68f,-1),P(-33,3,0),70);
        shot("52 Low fork",P(-79,3.2f,-32),P(-157,1,11),76);
        shot("53 From above",P(-137,196,95),P(-156,-1,0),68);
        shot("54 Silt",P(684,14,-589),P(699,-1,-535),74);
        shot("55 First Soil",P(695,148,-553),P(694,0,-550),71);
        shot("56 Across the marsh",P(498,66,-387),P(-152,-1,0),72);
        shot("57 Both shores",P(264,184,-1323),P(268,0,-221),77);
        shot("58 From the open end",P(441,268,3032),P(402,12,-310),60);
    }
    [MenuItem("Tools/Nightjar/Compare banks")]
    static void TbbApply(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=SfScene&&s.path!=QuScene)throw new Exception("Open Trials or Spatfall");
        if(s.path==QuScene)s=EditorSceneManager.OpenScene(SfScene);
        if(s.path!=SfScene||!GameObject.Find("/"+CtRoot))throw new Exception("No orchard");
        var all=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshFilter>()).ToArray();
        var f=TbbNames.Select(t=>all.Single(r=>r.sharedMesh&&r.sharedMesh.name==t)).ToArray();
        if(f.All(r=>r.TryGetComponent(out LODGroup g)&&g.GetLODs().Last().renderers.Single().GetComponent<MeshFilter>().sharedMesh.name.StartsWith("Shuttle "))){
            CxLog("Banks already applied");return;
        }
        foreach(var r in f)if(r.GetComponent<LODGroup>()||!r.GetComponent<MeshCollider>()||r.GetComponent<MeshCollider>().sharedMesh!=r.sharedMesh)throw new Exception("Review original "+r.name);
        Directory.CreateDirectory(TbbOut);
        if(!AssetDatabase.IsValidFolder(StlDir))AssetDatabase.CreateFolder(Dir,"Shuttle");
        string backup="Library/NightjarReview/Spatfall before banks "+DateTime.UtcNow.Ticks+".unity";
        File.Copy(SfScene,backup);File.WriteAllText(TbbOut+"/Source.txt",backup);
        var options=File.ReadAllLines(StlOut+"/Level.txt");
        var pairs=f.Select((v,i)=>TbbMesh(v.sharedMesh,i,options[i])).ToArray();
        AssetDatabase.SaveAssets();
        GsCapture(s,true,false,TbbOut);
        CxLog("Banks baseline");
        var made=new List<LODGroup>();bool saved=false;
        try{
            var lines=new List<string>{"source\tnear\tfar\tvertices\tthreshold\tquality_bias\tdistant_mesh"};
            for(int i=0;i<f.Length;i++){
                var g=AddDistant(f[i],pairs[i]);made.Add(g);
                var l=g.GetLODs();l[0].screenRelativeTransitionHeight=g.size/(2*Tan(32*Deg2Rad)*780);
                g.SetLODs(l);
                lines.Add($"{f[i].sharedMesh.name}\t{ReachCount(f[i].sharedMesh)}\t{ReachCount(pairs[i])}\t{pairs[i].vertexCount}\t{l[0].screenRelativeTransitionHeight:F6}\t{QualitySettings.lodBias:F3}\t{pairs[i].name}");
            }
            File.WriteAllLines(TbbOut+"/Meshes.tsv",lines);
            GsCapture(s,false,false,TbbOut);
            var orig=File.ReadAllLines(TbbOut+"/Before/Views.tsv").Skip(1).Select(a=>a.Split('\t')).ToDictionary(a=>a[0]);
            int reduced=0;
            foreach(var a in File.ReadAllLines(TbbOut+"/After/Views.tsv").Skip(1).Select(t=>t.Split('\t'))){
                int diff=int.Parse(orig[a[0]][2])-int.Parse(a[2]);
                if(orig[a[0]][1]!=a[1]||diff<0)throw new Exception("Unexpected geometry "+a[0]);
                if(diff>0)reduced++;
            }
            var pixels=File.ReadAllLines(TbbOut+"/Pixels.tsv").Skip(1).Select(t=>t.Split('\t')).ToArray();
            if(reduced==0||pixels.Length!=25||pixels.Any(a=>int.Parse(a[3])>280))throw new Exception("Review distant bank pixels");
            foreach(var r in f)if(r.GetComponent<MeshCollider>().sharedMesh!=r.sharedMesh||r.GetComponent<LODGroup>().GetLODs()[1].screenRelativeTransitionHeight!=0)
                throw new Exception("Collision or end distance changed");
            EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save distant banks");
            saved=true;CxCheck();CxLog("Banks complete "+reduced);
        }finally{
            if(!saved)foreach(var g in made){
                var far=g.GetLODs()[1].renderers.Single().gameObject;
                Object.DestroyImmediate(g);Object.DestroyImmediate(far);
            }
        }
    }
 }
}
