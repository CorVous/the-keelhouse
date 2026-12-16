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
    sealed class WaStop {
        public int bay,side,span;
        public string key;
        public bool added;
        public Vector3 road,top,toe,front,across;
        public string Name=>(bay<6?"Rain ":"Salt ")+(bay%6+1)+" "+key+(added?" "+span+" "+side:"");
        public Vector3 At(float along,float x,float y)=>Vector3.LerpUnclamped(top,toe,along)+across*x+Y*y;
    }
    readonly List<WaStop> waStops=new List<WaStop>();
    void WaRead(){
        var paths=File.ReadAllLines(FlOut+"/Paths.tsv").Select(s=>s.Split('\t')).ToDictionary(v=>v[0],v=>v.Skip(1).Select(WkRead).ToArray());
        foreach(var pair in paths){
            if(!pair.Key.StartsWith("Tide fork")&&!pair.Key.StartsWith("Wade "))continue;
            int k=pair.Key.StartsWith("Wade ")?int.Parse(pair.Key.Split(' ')[1]):8;
            var a=pair.Value.First();var b=pair.Value.Last();var d=Vector3.ProjectOnPlane(b-a,Y).normalized;
            waStops.Add(new WaStop{bay=k,key=pair.Key,road=a-d*2,front=d,top=a,toe=b,across=Vector3.Cross(Y,d)});
        }
        foreach(string line in File.ReadAllLines(WaOut+"/Slips.tsv")){
            var v=line.Split('\t');int id=int.Parse(v[0]),i=int.Parse(v[2]),side=int.Parse(v[3]);
            var path=paths[v[1]];var p=path[i];var q=path[i+1];
            var head=(p+q)*.5f;var n=Vector3.Cross(Y,q-p).normalized*side;
            var low=head+n*7.29f;
            low.y=flLevel[id%6]-.381f;
            if(Abs(head.y-low.y-1.171f)>.052f)throw new Exception("Landing grade "+line);
            waStops.Add(new WaStop{bay=id,key=v[1],added=true,span=i,side=side,top=head+n*1.49f+Y*.016f,
                toe=low,road=head,front=n,across=Vector3.Cross(Y,n)});
        }
    }
    void WaGap(){
        var production=GameObject.Find("/"+FlName).transform;
        foreach(var walk in waStops.Where(w=>w.added).Concat(new[]{WaSpur()}).GroupBy(w=>w.key)){
            var obj=production.Find("Wash "+walk.Key+" wood");
            var lod=obj.GetComponent<LODGroup>().GetLODs();
            foreach(bool far in new[]{false,true}){
                var filter=lod[far?1:0].renderers[0].GetComponent<MeshFilter>();
                var title="Wash "+(far?"far ":"")+walk.Key+" wood";
                var file=(walk.Key=="Dune crossing"?HpDir:WorksDir)+"/"+title+".asset";
                var src=AssetDatabase.LoadAssetAtPath<Mesh>(file);
                string path=WaDir+"/"+title+".asset";
                var dst=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(!dst){dst=Object.Instantiate(src);AssetDatabase.CreateAsset(dst,path);}
                var ids=src.triangles;var vs=src.vertices;var keep=new List<int>();
                var openings=walk.ToArray();
                for(int t=0;t<ids.Length;t+=3){
                    var a=vs[ids[t]];var b=vs[ids[t+1]];var c=vs[ids[t+2]];
                    bool cut=false;
                    foreach(var r in openings){
                        if(Max(a.y,Max(b.y,c.y))<r.road.y+.104f)continue;
                        var p=(a+b+c)/3-r.top;
                        if(Abs(Vector3.Dot(p,r.front))<.54f&&Abs(Vector3.Dot(p,r.across))<(r.bay<0?1.06f:1.31f)){cut=true;break;}
                    }
                    if(cut)continue;
                    keep.Add(ids[t]);keep.Add(ids[t+1]);keep.Add(ids[t+2]);
                }
                dst.triangles=keep.ToArray();EditorUtility.SetDirty(dst);filter.sharedMesh=dst;
            }
        }
    }
 }
}
