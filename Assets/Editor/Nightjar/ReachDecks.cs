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
    const string BoardDir=ReachDir+"/Bridges", BoardOut=ReachOut+"/Bridges";
    static string BridgeType(string label,Material mat){
        if(!mat||!mat.shader)return null;
        if(mat.shader.name=="Nightjar/Outer Works"&&mat.name.StartsWith("Salt oak")&&label.EndsWith(" deck"))return "span";
        if(label=="01 Nursery planks"||label=="03 Pools planks"||label=="Fire Landing planks"||label.EndsWith(" rope and boards"))return "plank";
        if(label.StartsWith("Splice Boardwalk ")||label=="Rain Alder bridges"||label=="Bell Listening bridge"||label=="Fire Long pool crossing")return "platform";
        if(label.StartsWith("Splice Pier path ")||label.EndsWith(" wind deck")&&mat.name.EndsWith("Salt oak"))return "strip";
        if(label.StartsWith("Slings ")&&mat.name=="Elm"&&label!="Slings Drafting tables"&&label!="Slings Standing weights"&&label!="Slings First pair")return "strip";
        if(label=="Ridge Archive walk"||label=="Ridge Basket run"||label=="Ridge Roof shortcut"||label=="Ridge Sky gallery"||label=="Ridge Inner balconies")return "strip";
        return null;
    }
    // UV3.x is the distance across the deck. UV3.y counts boards along
    // the road. Each endpoint of a skewed section gets the same station on
    // both sides so the seams land on the cross-members around each bend.
    static int BridgeMap(Mesh src,string label,string rule,out List<Vector4> coords,out int faces,out float drift){
        var p=src.vertices;var a=src.triangles;var n=src.normals;
        var uv=new Vector4[p.Length];
        int faceCount=0,boardCount=0;
        float worst=0;
        bool Quad(int j)=>j>=0&&j+5<a.Length&&a[j+3]==a[j]&&a[j+4]==a[j+2]&&a[j+1]==a[j]+1&&a[j+2]==a[j]+2&&a[j+5]==a[j]+3;
        bool Ribbon(int j){
            // Original rectangular section followed by three contiguous sides.
            if(!Quad(j-12)||!Quad(j-6)||!Quad(j+6))return false;
            for(int k=j-12;k<=j+6;k+=6){
                int next=k==j+6?j-12:k+6;
                if(!p[a[k+1]].Equals(p[a[next]])||!p[a[k+2]].Equals(p[a[next+5]]))return false;
            }
            return true;
        }
        void Map(int ix,int rot,float total,float phase,float mode){
            int A=ix+rot,B=ix+(rot+1)%4,C=ix+(rot+2)%4,D=ix+(rot+3)%4;
            float left=(p[B]-p[A]).magnitude,right=(p[C]-p[D]).magnitude;
            uv[A]=new Vector4(0,phase,left,mode);uv[B]=new Vector4(left,phase,left,mode);
            uv[C]=new Vector4(right,phase+total,right,mode);uv[D]=new Vector4(0,phase+total,right,mode);
            worst=Max(worst,Max(Abs(uv[A].y-uv[B].y),Abs(uv[C].y-uv[D].y)));
            if(mode<43){boardCount+=RoundToInt(total);faceCount++;}
        }
        for(int i=0;i+5<a.Length;i+=3){
            if(!Quad(i))continue;
            var first=a[i];
            if(Abs(n[first].y)<.64f)continue;
            float ab=Vector3.Distance(p[first],p[first+1]),bc=Vector3.Distance(p[first+1],p[first+2]);
            float cd=Vector3.Distance(p[first+2],p[first+3]),da=Vector3.Distance(p[first+3],p[first]);
            float w=(ab+cd)*.5f,h=(bc+da)*.5f;
            if(rule=="plank"){
                if((label=="01 Nursery planks"||label=="03 Pools planks")&&Max(w,h)<2.15f)continue;
                if(Max(w,h)<1.18f||Min(w,h)>.56f||Min(w,h)<.018f)continue;
                if(label=="Fire Landing planks"&&n[first].y<0)continue;
                Map(first,w>h?0:1,1,boardCount,41);
            }else if(rule=="platform"){
                if(n[first].y<.9f||Min(w,h)<1.9f||Max(w,h)<4)continue;
                bool alder=label=="Rain Alder bridges";
                int count=Max(1,RoundToInt(Max(w,h)/(alder ? .45f:.267f)));
                Map(first,w<h?0:1,alder?Max(w,h)/.45f:count,alder?1f/3f:boardCount,42);
            }else if(n[first].y>.64f&&w>1.45f&&h>.024f&&Ribbon(i)){
                int count=Max(1,RoundToInt(h/.264f));
                Map(first,0,count,boardCount,42);
                // The edges are longitudinal timbers. Their fibres run from
                // post to post, perpendicular to those on the walking face.
                Map(a[i-6],1,1,boardCount+7,43);
                Map(a[i+6],1,1,boardCount+11,43);
            }
        }
        coords=uv.ToList();faces=faceCount;drift=worst;
        return boardCount;
    }
    static void FitBridges(){
        var s=ReadyReach();
        if(s.path!=ReachScene||!File.Exists(ReachOut+"/Submitted.tsv"))throw new Exception("Open measured Reach");
        Directory.CreateDirectory(BoardOut);
        if(!AssetDatabase.IsValidFolder(BoardDir))AssetDatabase.CreateFolder(ReachDir,"Bridges");
        Directory.CreateDirectory("Backups/Reach");
        File.Copy(ReachScene,"Backups/Reach/Deck "+DateTime.UtcNow.Ticks+".unity");
        var report=new List<string>{"name\tmode\tfaces\tboards\tdrift\tshader\tsource\trender\tlevel"};
        var pending=new List<(MeshFilter f,Mesh m)>();
        var all=s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshFilter>()).ToArray();
        AssetDatabase.StartAssetEditing();
        try{
            foreach(var f in all){
                var r=f.GetComponent<MeshRenderer>();if(!r||!r.enabled||!f.sharedMesh)continue;
                var label=f.name==FarTag?f.transform.parent.name:f.name;
                var rule=BridgeType(label,r.sharedMaterial);
                if(rule==null){
                    var currentPath=AssetDatabase.GetAssetPath(f.sharedMesh);
                    if(currentPath.StartsWith(BoardDir+"/")){
                        string basePath=AssetDatabase.GUIDToAssetPath(Path.GetFileNameWithoutExtension(currentPath));
                        var original=AssetDatabase.LoadAssetAtPath<Mesh>(basePath);
                        if(!original)throw new Exception("Unknown bridge source");
                        pending.Add((f,original));
                    }
                    continue;
                }
                Mesh src=f.sharedMesh;string path=AssetDatabase.GetAssetPath(src);
                if(path.StartsWith(BoardDir+"/")){
                    var old=Path.GetFileNameWithoutExtension(path);
                    src=AssetDatabase.LoadAssetAtPath<Mesh>(AssetDatabase.GUIDToAssetPath(old));path=AssetDatabase.GetAssetPath(src);
                }
                if(!src||!src.isReadable||src.HasVertexAttribute(VertexAttribute.TexCoord3)||ShaderUtil.ShaderHasError(r.sharedMaterial.shader))
                    throw new Exception("Check timber input "+label);
                var total=BridgeMap(src,label,rule,out var uv,out var faces,out var delta);
                if(total==0){
                    Debug.LogWarning("Inspect deck UV coverage "+label);continue;
                    throw new Exception("No deck UVs "+label);
                }
                var id=AssetDatabase.AssetPathToGUID(path);
                var target=BoardDir+"/"+id+".asset";
                Mesh copy=AssetDatabase.LoadAssetAtPath<Mesh>(target);
                if(!copy){
                    copy=Object.Instantiate(src);copy.name=id;copy.SetUVs(3,uv);AssetDatabase.CreateAsset(copy,target);
                }else{
                    var prev=new List<Vector4>();copy.GetUVs(3,prev);
                    if(!prev.SequenceEqual(uv)){copy.SetUVs(3,uv);EditorUtility.SetDirty(copy);}
                }
                if(!copy.vertices.SequenceEqual(src.vertices)||!copy.triangles.SequenceEqual(src.triangles)||!copy.normals.SequenceEqual(src.normals)||
                    !copy.colors32.SequenceEqual(src.colors32)||!copy.uv3.SequenceEqual(src.uv3)||!copy.uv.SequenceEqual(src.uv))
                    throw new Exception("Geometry changed "+label);
                pending.Add((f,copy));
                report.Add($"{label}\t{rule}\t{faces}\t{total}\t{delta:R}\t{r.sharedMaterial.shader.name}\t{id}\t{target}\t{(f.name==FarTag?"far":"near")}");
            }
        }finally{AssetDatabase.StopAssetEditing();File.WriteAllLines(BoardOut+"/Decks.tsv",report);}
        if(pending.Count<70)throw new Exception("Unexpected coverage "+pending.Count);
        foreach(var pair in pending)pair.f.sharedMesh=pair.m;
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save mapped decks");
        CheckReachModels(s);
    }
    static void TimberViews(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            void Cross(string name,Vector3 deck,Vector3 along,float lens=64){
                shot(name,deck+Y*1.56f,deck+along.normalized*1.41f,lens);
            }
            Cross("01 Nursery",S(2,16,.5f),P(.27f,0,-1));
            Cross("02 Pools",S(0,89,.81f),P(.57f,0,-1));
            Cross("03 Under the arch",LCit(19,4),X);
            Cross("04 Mirror stair",LCit(108.5f,-32,29),P(.08f,0,1));
            Cross("05 To the sun",LCit(69,14),Z);
            Cross("06 Rope walk",LP(297),-X);
            Cross("07 Low bridge",LCit(-10,24),-X);
            Cross("08 Bell",Ear(-12,0),X);
            Cross("09 Alder",Wet(1160,3),Z);
            Cross("10 Reef",P(332,1.154f,-2944),Z);
            shot("11 Bolt heads",LCit(22,5.73f,.57f),LCit(22.42f,5.77f,0),56);
            shot("12 Nursery bend",S(3,34,2.74f),S(.18f,41,1.14f),73);
            shot("13 Sunward",LCit(14.26f,4,1.63f),LCit(69,38,23),66);
            shot("14 Port",LCit(-17,-24,1.54f),LCit(2,-24,1.84f),65);
            shot("15 Return",LCit(43,4,1.61f),LCit(3,4,1.08f),64);
            shot("16 Mouth",S(.64f,2,1.6f),S(.64f,7,.05f),64);
        });
    }
    [MenuItem("Tools/Nightjar/Fit bridge decking")]
    static void LayTimber(){
        var s=ReadyReach();if(s.path!=ReachScene)throw new Exception("Open Reach");
        RestoreReachSurfaces();
        if(!File.Exists(BoardOut+"/Before/16 Mouth.jpg"))TimberViews(BoardOut+"/Before");
        if(!Directory.Exists(ReachOut+"/Distance")){
            Directory.CreateDirectory(ReachOut+"/Distance");
            foreach(var original in new[]{"Pixels.tsv","Submitted.tsv","After/Regions.tsv"})
                File.Copy(ReachOut+"/"+original,ReachOut+"/Distance/"+Path.GetFileName(original));
        }
        FitBridges();
        Physics.SyncTransforms();TimberViews(BoardOut+"/After");
        var k=new Keelhouse{seaLine=GaleLine()};
        k.routes.Add(("Lemon bridge",new[]{LCit(8.1f,4),LCit(28,4),LCit(46,4),LCit(64.56f,4)}));
        k.routes.Add(("Foot of the mirror",new[]{LCit(69,8.5f),LCit(69,25.9f)}));
        k.routes.Add(("Alder",new[]{Wet(1160,-10,.03f+bankY),Wet(1160,10,.03f+bankY)}));
        k.routes.Add(("First span",new[]{LP(111),LP(389)}));
        foreach(int sign in sides){
            int z=24*sign;var p=GillWalk(-1110+z,0);
            k.routes.Add(("Orchard gate "+sign,new[]{p,p+X*6,LCit(0,z)}));
        }
        k.routes.Add(("Nursery",k.Curve(S(.64f,-.18f,.015f),S(.64f,6,.015f),S(2,16,.5f),S(5,26,1.02f),S(3,34,1.15f),S(0,44,1.15f),S(0,49,1.15f))));
        k.routes.Add(("Pools",k.Curve(S(0,61,1.15f),S(0,66,1.15f),S(-3,74,.7f),S(-3,83,.58f),S(3,96,1.02f),S(8,106,2.1f),S(9,115,3.1f),S(4,128,3.6f),S(-1,142,4),S(-1,148,4))));
        k.GaleChecks(BoardOut);
        ReachCapture(s,false);
    }
 }
}
