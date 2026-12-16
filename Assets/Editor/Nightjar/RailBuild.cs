using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UdonSharpEditor;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Transform ChildAt(Transform parent,string title,Vector3 pos,float yaw=0){
        var child=new GameObject(title).transform;
        child.SetParent(parent,false);child.localPosition=pos;child.localRotation=Quaternion.Euler(0,yaw,0);return child;
    }
    void DivertStays(Keelhouse roads){
        var rig=GameObject.Find(Root+"/12  Suspended railway stays");
        if(!rig)throw new Exception("No suspension mesh.");
        foreach(var r in roads.routes.Where(k=>k.Item1=="Crown incline"||k.Item1=="Upper works")){
            var ps=r.Item2;
            for(int i=1;i<ps.Length;i++){
                int n=CeilToInt((ps[i]-ps[i-1]).magnitude/204);
                for(int j=0;j<n;j++){
                    var p=Vector3.Lerp(ps[i],ps[i-1],j/(float)n);
                    if(p.y<280)continue;
                    float a=Acos((p.x-C)/Width(p.z));var gap=Opening(p.z);
                    foreach(int s in sides){
                        var q=a>gap.Item1&&a<gap.Item2?Roof(p.z,s>0?gap.Item1-.02f:gap.Item2+.02f):Roof(p.z,a-s*.043f);
                        var toe=p+X*s*9-Y*12;
                        if(q.y>p.y){
                            var elbow=toe+X*s*13;
                            Beam(toe,elbow,6,7,slate);Beam(elbow+Y*2,elbow-Y*2,7,8,copper);toe=elbow;
                        }
                        Beam(toe,q,6,7,slate);
                    }
                }
            }
        }
        var mesh=WorksMesh("Incline outriggers");
        rig.GetComponent<MeshFilter>().sharedMesh=mesh;rig.GetComponent<MeshCollider>().sharedMesh=mesh;
    }
    static Vector3 RailBed(Vector3 p){
        var deck=Physics.RaycastAll(p+Y*2,-Y,55).Where(h=>h.collider.name.StartsWith("11  Walking")).OrderByDescending(h=>h.point.y).ToArray();
        if(deck.Length==0)throw new Exception("No walking deck under "+p);
        return deck[0].point;
    }
    void RailSteel(Track t){
        int batch=0;
        Vector3[] Section(int j){
            int n=t.nodes.Count-1;
            var tangent=t.nodes[(j+1)%n]-t.nodes[(j+n-1)%n];
            var x=Vector3.Cross(Y,tangent).normalized;
            return Rect(t.nodes[j]+Y*RailHead,x*.34f,Y*.265f);
        }
        var last=Section(0);
        for(int j=1;j<t.nodes.Count;j++){
            var next=Section(j);
            Join(last,next,slate,new[]{bronze,gun,slate,iron});last=next;
            if(j%280==0||j==t.nodes.Count-1)FinishPart(t.name+" conductor "+(++batch),2);
        }
        int index=0;
        void Portal(Vector3 p,Vector3 across){
            var baseP=(t.name=="Gale"?P(p.x,walkH,p.z):RailBed(p))-Y*1.26f;
            float width=t.name=="Salt"?13:10.6f;
            var a=p+Y*(RailHead+1.26f);var e=across*width;
            Beam(a-e,a+e,.73f,.85f,slate);
            Beam(baseP-e,baseP+e,.82f,.92f,gun);
            foreach(int s in sides){
                var u=a+e*s;var v=baseP+e*s;
                Beam(u,v,.74f,.6f,slate);
                Beam(v+Y*4,v-across*s*3.5f,.53f,.55f,gun);
                Beam(u-Y*4,u-across*s*(width-8.35f),.38f,.44f,copper);
                Block(u,1,.51f,1,copper);
                Block(a+across*s*Lane-Y*.65f,.9f,1.25f,.69f,bronze);
            }
            if(++index%16==0)FinishPart(t.name+" bents "+index,2);
        }
        float run=46;
        for(int i=1;i<t.spine.Length;i++){
            var p=t.spine[i];var d=p-t.spine[i-1];run+=d.magnitude;
            if(run<43||t.stops.Any(s=>Abs(p.z-s.platform.z)<27))continue;
            run=0;Portal(p,Vector3.Cross(Y,d).normalized);
        }
        foreach(var stop in t.stops)foreach(int s in sides){
            var p=stop.platform+Z*s*7.8f;Portal(p,X);
            foreach(int j in sides){
                var corner=p+X*j*3.49f;
                Beam(corner-Y*.58f,corner+Y*(RailHead+1.17f),.24f,.27f,bronze);
                Beam(corner+Y*(RailHead-.75f),corner+Y*(RailHead+.97f)-X*j*1.91f,.17f,.18f,gun);
            }
        }
        if(verts.Count>0)FinishPart(t.name+" station bents",2);
    }
    [MenuItem("Tools/Nightjar/Build railway")]
    static void BuildTrains(){
        var current=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||current.isDirty||
           (current.path!=WorksScene&&current.path!=RailScene))throw new Exception("Open the saved Works or Transit scene.");
        Directory.CreateDirectory(RailOut);
        if(!File.Exists(RailScene)&&!AssetDatabase.CopyAsset(WorksScene,RailScene))throw new Exception("Cannot copy Works.");
        if(current.path!=RailScene)current=EditorSceneManager.OpenScene(RailScene,OpenSceneMode.Single);
        var prev=GameObject.Find(Tracks);if(prev)Object.DestroyImmediate(prev);
        var roads=new Keelhouse();roads.Paths(true);
        var group=new GameObject(Tracks).transform;
        var k=new Keelhouse{root=group};k.DivertStays(roads);
        Physics.SyncTransforms();
        foreach(var line in Lines()){
            k.root=ChildAt(group,line.name,Vector3.zero);
            k.RailSteel(line);
            var program=UdonSharpUndo.AddComponent<KeelRailway>(k.root.gameObject);
            program.route=line.nodes.ToArray();program.starts=line.starts.ToArray();program.clock=line.times.ToArray();
            program.stopCount=line.Count;program.period=line.period;
            program.pointers=new Transform[line.Count*2];
            k.Platforms(line,program);
            k.Cabins(line,program);
            UdonSharpEditorUtility.CopyProxyToUdon(program);EditorUtility.SetDirty(UdonSharpEditorUtility.GetBackingUdonBehaviour(program));
        }
        k.root=ChildAt(group,"Retired instruments",Vector3.zero);
        k.HiddenWalks();
        Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(current);
        if(!EditorSceneManager.SaveScene(current))throw new Exception("Could not save Transit");
        TestClearances();
        var log=new List<string>();
        foreach(var route in roads.routes.Concat(k.routes))
            log.Add($"{route.Item1} outward {Walk(route.Item2)} back {Walk(route.Item2.Reverse().ToArray())}");
        var parts=group.GetComponentsInChildren<MeshFilter>();
        foreach(var path in k.routes.Where(r=>r.Item1=="Wind reader"||r.Item1=="Former strainer"||r.Item1=="Weather ledge")){
            var blockers=new HashSet<string>();
            var points=path.Item2;
            for(int i=1;i<points.Length;i++){
                for(int j=0;j<=40;j++){
                    var p=Vector3.Lerp(points[i-1],points[i],j/40f);
                    foreach(var h in Physics.OverlapCapsule(p+Y*.49f,p+Y*1.51f,.33f)){
                        if(blockers.Add(h.name))log.Add(path.Item1+" clearance "+h.name+" near "+p);
                    }
                }
            }
        }
        log.Add($"{parts.Length} parts, {parts.Sum(f=>f.sharedMesh.triangles.Length/3)} triangles, {parts.Select(f=>f.sharedMesh).Distinct().Sum(m=>m.triangles.Length/3)} unique");
        File.WriteAllLines(RailOut+"/Checks.txt",log);
    }
 }
}
