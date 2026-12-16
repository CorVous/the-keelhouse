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
    // Put the yard's survey distances on a copy of the road vertices. The original collision never changes.
    static Mesh Chainage(Mesh src,List<string> log){
        var paths=new Keelhouse();paths.Paths(true);
        var v=src.vertices;var n=src.normals;var c=src.colors32;
        var coords=new Vector4[v.Length];int panels=0;
        Color32 deck=bone;
        var remaining=new HashSet<int>();
        for(int j=0;j<v.Length;j+=4)if(c[j].Equals(deck)&&n[j].y>.7f)remaining.Add(j);
        for(int r=0;r<paths.routes.Count;r++){
            var route=paths.routes[r];
            var p=route.Item2;float run=0;
            for(int i=1;i<p.Length;i++){
                var start=p[i-1];var finish=p[i];float length=(finish-start).magnitude;
                var f=Vector3.ProjectOnPlane(finish-start,Y).normalized;
                var a=start-f*.065f;var b=finish+f*.065f;
                int k=-1;
                foreach(int j in remaining){
                    if(((v[j]+v[j+1])*.5f-a).sqrMagnitude<.000025f&&((v[j+2]+v[j+3])*.5f-b).sqrMagnitude<.000025f){k=j;break;}
                }
                if(k<0)throw new Exception("Cannot locate pavement "+route.Item1+" "+i);
                remaining.Remove(k);panels++;
                float half=Mathf.Round((v[k]-v[k+1]).magnitude*5)*.1f;
                int finishCode=r>=12?3:r==3||r==5||r==9?2:1;
                coords[k]=new Vector4(half,run-.065f,half,finishCode);
                coords[k+1]=new Vector4(-half,run-.065f,half,finishCode);
                run+=length;
                coords[k+2]=new Vector4(-half,run+.065f,half,finishCode);
                coords[k+3]=new Vector4(half,run+.065f,half,finishCode);
            }
            log.Add($"{route.Item1} | {run:F1} m | {p.Length-1} spans");
        }
        if(remaining.Count>0)throw new Exception("Unmarked pavement "+remaining.Count);
        string path=FarDir+"/Deck courses.asset";
        var copy=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!copy){
            copy=Object.Instantiate(src);copy.name="Deck courses";AssetDatabase.CreateAsset(copy,path);
        }else{EditorUtility.CopySerialized(src,copy);copy.name="Deck courses";}
        copy.SetUVs(0,new List<Vector4>(coords));EditorUtility.SetDirty(copy);
        if(!copy.triangles.SequenceEqual(src.triangles)||!copy.vertices.SequenceEqual(v)||!copy.colors32.SequenceEqual(c)||!copy.normals.SequenceEqual(n))
            throw new Exception("Road changed shape");
        log.Add($"{panels} panels. All {v.Length} vertices, normals and colors and {copy.triangles.Length} indices unchanged.");
        return copy;
    }
    static Material RoadSurface(bool shore){
        var shader=Shader.Find("Nightjar/Causeways");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Causeway shader");
        string path=FarDir+"/"+(shore?"Sea road":"Yard road")+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        var chalk=AssetDatabase.LoadAssetAtPath<Material>(Dir+"/Chalk.mat");
        m.SetTexture("_SunHeights",chalk.GetTexture("_SunHeights"));m.SetVector("_Projection",chalk.GetVector("_Projection"));
        m.SetFloat("_Shore",shore?1:0);
        m.SetTexture("_MainTex",AssetDatabase.LoadAssetAtPath<Texture2D>(RainDir+"/concrete_moss_diff_2k.jpg"));
        m.SetTexture("_Cast",AssetDatabase.LoadAssetAtPath<Texture2D>(TownDir+"/blue_metal_plate_diff_2k.jpg"));
        if(!m.mainTexture||!m.GetTexture("_Cast")||!m.GetTexture("_SunHeights"))throw new Exception("Missing road textures");
        EditorUtility.SetDirty(m);return m;
    }
    static void LayCourses(){
        var report=new List<string>();
        const string route="11  Walking network";
        var old=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/"+route+".asset");
        var deck=GameObject.Find(Root+"/"+route);
        if(deck.GetComponent<MeshCollider>().sharedMesh!=old)throw new Exception("Walking network changed");
        deck.GetComponent<MeshFilter>().sharedMesh=Chainage(old,report);
        var yard=RoadSurface(false);var promenade=RoadSurface(true);
        deck.GetComponent<MeshRenderer>().sharedMaterial=yard;
        int sections=0,versions=0;
        foreach(Transform item in GameObject.Find(GaleRoot).transform){
            if(!item.name.StartsWith("Sea walk "))continue;
            if(!int.TryParse(item.name.Substring(9),out _))continue;
            sections++;
            foreach(var r in item.GetComponentsInChildren<MeshRenderer>(true)){
                r.sharedMaterial=promenade;versions++;
            }
        }
        if(sections!=13)throw new Exception("Unexpected sea walk section count "+sections);
        report.Add($"{sections} sea walk spans, {versions} near and distant bindings.");
        foreach(var m in new[]{yard,promenade})foreach(string tex in new[]{"_MainTex","_Cast","_SunHeights"})
            report.Add($"{m.name} | {tex} | {AssetDatabase.GetAssetPath(m.GetTexture(tex))}");
        File.WriteAllLines(HorizonOut+"/Paving.txt",report);
    }
    [MenuItem("Tools/Nightjar/Lay causeways")]
    static void LayPaving(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HorizonScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)
            throw new Exception("Open a saved Horizon scene");
        LayCourses();AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(s);SaveHorizon();
        Physics.SyncTransforms();new Keelhouse{seaLine=GaleLine()}.GaleChecks(HorizonOut);
    }
 }
}
