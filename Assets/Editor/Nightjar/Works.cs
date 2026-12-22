using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string WorksScene="Assets/Scenes/Keelhouse Works.unity",Branch="Working reaches";
    readonly Dictionary<string,Material> stock=new Dictionary<string,Material>();
    Material FinishMat(int map,int area){
        string id=(map==-2?"Port glass":map<0?"Keepers":Finish[map])+" "+area;
        if(stock.TryGetValue(id,out var mat))return mat;
        var shader=Shader.Find(map==-2?"Nightjar/Inspection glass":"Nightjar/Outer Works");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check works shader");
        string path=WorksDir+"/"+id+".mat";
        mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        if(map>=0){
            var scale=Scale[map];scale.w=map==2?.88f:.17f;
            mat.SetVector("_Map",scale);mat.SetTexture("_MainTex",SurfaceMap(map));
        }else if(map==-1){
            var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(WorksDir+"/Keepers.jpg");
            mat.SetVector("_Map",new Vector4(1,0,0,.21f));
            mat.SetFloat("_Ink",atlas?1:0);mat.SetTexture("_MainTex",atlas);
        }
        if(map!=-2)mat.SetFloat("_Zone",area);
        EditorUtility.SetDirty(mat);stock.Add(id,mat);return mat;
    }
    void FinishPart(string name,int map,int zone=0,bool solid=true){
        if(verts.Count==0)throw new Exception("Empty "+name);
        Mount(root,WorksMesh(name),FinishMat(map,zone),Vector3.zero,solid);
    }
    void PlaceTile(int id,Vector3 where,float scale,Quaternion rot,int zone=0){
        var mesh=TileMesh(id);if(!mesh)mesh=MakeTile(id);
        var g=Mount(root,mesh,FinishMat(-1,zone),where);
        g.transform.rotation=rot;g.transform.localScale=Vector3.one*scale;
    }
    void Loop(string name,string clip,Vector3 pos,float near,float far,float gain,float pitch=1){
        var g=new GameObject(name);g.transform.SetParent(root,false);g.transform.position=pos;
        var audio=g.AddComponent<AudioSource>();audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/"+clip+".wav");
        if(!audio.clip)throw new Exception(clip);
        audio.spatialBlend=1;audio.loop=audio.playOnAwake=true;audio.volume=gain;audio.pitch=pitch;
        audio.minDistance=near;audio.maxDistance=far;audio.rolloffMode=AudioRolloffMode.Linear;
    }
    // Continuous level-cross-section walkway. End rails stop at open junctions.
    void Span(string label,Vector3[] path,float w,float drop,int map,float spacing=0,float bed=-9,Func<int,int,bool> gap=null,float endBearing=0){
        routes.Add((label,path));var right=new Vector3[path.Length];
        for(int j=0;j<path.Length;j++)right[j]=Vector3.Cross(Y,path[Min(path.Length-1,j+1)]-path[Max(j-1,0)]).normalized;
        Vector3 Edge(int i,int s)=>path[i]+right[i]*s*(w*.5f);
        Vector3[] Profile(int i){
            // A bearing continues underneath the receiving sill. Keep the top
            // edge exactly at the join and avoid two coplanar vertical caps.
            var foot=-drop*Y;
            if(endBearing>0 && i==path.Length-1)
                foot+=Vector3.ProjectOnPlane(path[i]-path[i-1],Y).normalized*endBearing;
            return new[]{Edge(i,-1)+foot,Edge(i,1)+foot,Edge(i,1),Edge(i,-1)};
        }
        for(int j=1;j<path.Length;j++)Join(Profile(j-1),Profile(j),bone,new[]{iron,stone,map==0?plank:bone,stone});
        Cap(Profile(0),stone,false);Cap(Profile(path.Length-1),stone,true);
        FinishPart(label+" deck",map);
        float carry=0;
        for(int j=1;j<path.Length;j++){
            foreach(int s in sides){
                var a=Edge(j-1,s);var b=Edge(j,s);
                if(gap==null||!gap(j,s))Rail(a,b,j%3==0);Beam(a-Y*drop,b-Y*drop,.25f,.42f,iron);
            }
            if(spacing<=0)continue;
            var p=path[j-1];var d=path[j]-p;
            if(carry+d.magnitude>=spacing){
                var q=p+d.normalized*(spacing-carry);var f=q-Y*drop;
                if(f.y>bed){
                    Drum(P(q.x,bed,q.z),f,1.47f,.87f,slate,10);
                    Beam(f-right[j]*w*.54f,f+right[j]*w*.54f,.54f,.66f,ox);
                    foreach(int s in sides)Beam(f-4*Y,f+right[j]*s*w*.41f,.34f,.41f,bronze);
                }
                carry-=spacing;
            }
            carry+=d.magnitude;
        }
        FinishPart(label+" frames",2);
    }
    [MenuItem("Tools/Nightjar/Build outer works")]
    static void BuildWorks(){
        var current=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||current.isDirty||
            (current.path!=VoiceFile&&current.path!=WorksScene))throw new Exception("Open the saved First Voice or Works in Edit mode.");
        PrepareFiles();
        if(!File.Exists(WorksScene)&&!AssetDatabase.CopyAsset(VoiceFile,WorksScene))throw new Exception("Scene copy failed");
        if(current.path!=WorksScene)current=EditorSceneManager.OpenScene(WorksScene,OpenSceneMode.Single);
        var old=GameObject.Find(Branch);
        if(old)Object.DestroyImmediate(old);
        var k=new Keelhouse{root=new GameObject(Branch).transform};
        k.Underside();
        k.UpperYard();
        k.LaunchYard();
        var crown=k.SunField(WorksDir+"/Sail shadows.asset",1024,1024,-866,-1680,216,198,924,120);
        var dock=k.SunField(WorksDir+"/Dock shadows.asset",1024,1024,-186,3412,170,240,-4,51);
        foreach(var m in k.stock.Values.Where(m=>m.HasProperty("_Crown"))){
            m.SetTexture("_Crown",crown);m.SetTexture("_Dock",dock);EditorUtility.SetDirty(m);
        }
        var d=new SerializedObject(GameObject.Find("VRCWorld").GetComponent("VRCSceneDescriptor"));
        d.FindProperty("RespawnHeightY").floatValue=-26;
        d.ApplyModifiedPropertiesWithoutUndo();
        Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(current);
        if(!EditorSceneManager.SaveScene(current))throw new Exception("Could not save Works");
        k.Measure();SurveyWorks();
    }
    partial void UpperYard();
    partial void LaunchYard();
    partial void HighShots(Action<string,Vector3,Vector3,float> shot);
    partial void SeaShots(Action<string,Vector3,Vector3,float> shot);
    [MenuItem("Tools/Nightjar/Test main roads")]
    static void RecheckRoads(){
        if(SceneManager.GetActiveScene().path!=WorksScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var k=new Keelhouse();
        k.Paths(true);
        Physics.SyncTransforms();
        var log=new List<string>();
        foreach(var road in k.routes){
            var ps=road.Item2;
            log.Add($"{road.Item1}: forward {Walk(ps)}, return {Walk(ps.Reverse().ToArray())}");
        }
        // Check the clear envelope from the seaward face of the held reef to the sea.
        var hits=new HashSet<string>();
        for(int z=-3110;z>=-3600;z-=4)
            foreach(var hit in Physics.OverlapBox(P(530,92,z),P(187,92,2.05f)))hits.Add(hit.name);
        log.Add($"Seaward channel (374 by 184 m, z -3110 to -3600) hits {hits.Count} "+string.Join(", ",hits));
        var world=GameObject.Find("VRCWorld");float jump=0;
        foreach(var script in world.GetComponentsInChildren<VRC.Udon.UdonBehaviour>())
            if(script.publicVariables.TryGetVariableValue<float>("jumpImpulse",out var val))jump=Max(jump,val);
        log.Add($"Jump impulse {jump}, gravity {Physics.gravity}");
        var all=GameObject.FindObjectsOfType<MeshRenderer>();
        log.Add("Active renderers "+all.Length+", missing or error materials "+
           all.Count(r=>r.sharedMaterials.Any(m=>!m||!m.shader||m.shader.name=="Hidden/InternalErrorShader")));
        File.WriteAllLines(Journal+"/Roads.txt",log);
    }
    void Measure(){
        var log=new List<string>();
        foreach(var route in routes){
            var ps=route.Item2;float len=0;
            for(int i=1;i<ps.Length;i++)len+=Vector3.Distance(ps[i-1],ps[i]);
            log.Add($"{route.Item1} {len:F1} m forward {Walk(ps)}, return {Walk(ps.Reverse().ToArray())}");
        }
        var fs=root.GetComponentsInChildren<MeshFilter>();
        log.Add($"{fs.Length} renderers, {fs.Sum(f=>f.sharedMesh.triangles.Length/3)} triangles in "+Branch);
        var so=new SerializedObject(GameObject.Find("VRCWorld").GetComponent("VRCSceneDescriptor"));
        log.Add("Respawn at "+so.FindProperty("RespawnHeightY").floatValue+" m. Gravity "+so.FindProperty("gravity").vector3Value);
        var assets=AssetDatabase.GetDependencies(WorksScene,true).Where(s=>s.StartsWith(WorksDir)).Select(AssetDatabase.LoadMainAssetAtPath);
        foreach(var t in assets.OfType<Texture2D>())log.Add($"{t.name} {t.width} x {t.height} {t.format}");
        File.WriteAllLines(Journal+"/Tests.txt",log);
    }
    [MenuItem("Tools/Nightjar/Survey outer works")]
    static void SurveyWorks(){
        if(SceneManager.GetActiveScene().path!=WorksScene)return;
        var cam=new GameObject("Yard witness",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1536,h=864;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=67){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.06f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(Journal+"/"+name+".jpg",image.EncodeToJPG(95));
        }
        try{
            Shot("01 South head",P(222,12.7f,176),P(222,11,196));
            Shot("02 Descent",P(222,3.21f,222),P(222,-4.5f,251));
            Shot("03 Collector",P(221.17f,-10.42f,297),P(219.27f,-10.53f,297.8f),62);
            Shot("04 Berth",P(223.56f,-10.45f,299.9f),P(220,-10.88f,303.16f),75);
            Shot("05 Reef glass",P(222.92f,-10.41f,318.5f),P(231,-10.34f,320.8f),73);
            Shot("06 Pump hall",P(222,-10.39f,356),P(223,-9.85f,368),76);
            Shot("07 Way home",P(221.68f,-10.39f,418),P(222.32f,-10.67f,409),74);
            Shot("08 Air",P(222,28.19f,630),P(220,29,666),72);
            Shot("09 Anchorage",P(148,29.64f,669),P(220,11,563),72);
            var k=new Keelhouse();k.HighShots(Shot);k.SeaShots(Shot);
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
