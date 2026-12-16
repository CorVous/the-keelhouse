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
    const string WatersScene="Assets/Scenes/Keelhouse Waters.unity",WatersOut=Out+"/Waters",HydroDir=Dir+"/Waters";
    const string SurfaceShader="Mochie/Water";
    // The inspector also sets shader passes, render order, keywords and blend factors.
    static void WaterInspector(Material m){
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Mochie.WaterGUI")).First(t=>t!=null);
        type.GetMethod("Setup",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static).Invoke(null,new object[]{m});
    }
    readonly Dictionary<string,Material> liquids=new Dictionary<string,Material>();
    static Cubemap WaterSky(string id){
        // One sky reflection shared right across the open sea. Local maps are captured only once.
        bool pond=id.EndsWith("brine")||id=="Salt cream";
        string site=pond?"Salt":id=="Reef"||id=="Spill"||id=="Sound"||id=="Rinse"?"Sky":id;
        string file=HydroDir+"/"+site+" reflection.asset";
        var cached=AssetDatabase.LoadAssetAtPath<Cubemap>(file);if(cached)return cached;
        int size=site=="Sky"?64:128;
        var cube=new Cubemap(size,TextureFormat.RGBA32,true){name=site+" reflection",filterMode=FilterMode.Trilinear};
        var cam=new GameObject("Water reflection survey",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
        cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        cam.transform.position=site switch{
            "Salt"=>Salt(572,1491,.54f),
            "Head race"=>Wet(1108,1,16.24f),
            "Lido"=>Bath(36,1.24f,0),
            "Mother liquor"=>SB(3.1f,1.72f,.32f),
            "Pulp"=>Mill(-2.26f,1.35f,-17.84f),
            _=>Atoll(0,52,3)};
        if(site=="Sky")cam.cullingMask=0;
        cam.farClipPlane=18000;cam.nearClipPlane=.09f;
        try{if(!cam.RenderToCubemap(cube))throw new Exception(site+" reflection failed");}
        finally{Object.DestroyImmediate(cam.gameObject);}
        AssetDatabase.CreateAsset(cube,file);return cube;
    }
    // Each water renderer bakes its own sun and depth map into its materials.
    // Reuse reflection probes and normals, but never a material across separate footprints.
    Material Liquid(string id,Material source,string area){
        string assetName=id;
        bool primary=area switch {
            "13  Tidal datum" or "Forewater Surface across reef" or "North Backwash" or "Stepped evaporation pans"=>true,
            "Rain Wash court"=>id=="Rinse",
            _=>false
        };
        if(!primary&&(id=="Rinse"||id=="Spill"||id=="Reef"||id=="Sound"||area.EndsWith(" far")))
            assetName+=" - "+area;
        if(liquids.ContainsKey(assetName))throw new Exception("Duplicate water footprint "+assetName);
        var shader=Shader.Find(SurfaceShader);
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check "+SurfaceShader);
        var m=new Material(shader){name=assetName};
        // Distance for half visibility in metres, wave map tiling per metre, normal amplitude.
        (string tint,string depth,float visibility,float frequency,float wave)=id switch{
            "Sound"=>("F5FFFF","39A1B0",4.8f,.044f,.25f),
            "Reef"=>("F5FFFF","39A1B0",4.8f,.044f,.25f),
            "Nursery"=>("C2EBE5","307A79",1.8f,.073f,.196f),
            "Sling"=>("AEC8D6","143541",.93f,.066f,.178f),
            "Lido"=>("EBFFFF","327C80",2.5f,.085f,.118f),
            "Head race"=>("E9FFFF","4990A1",1.24f,.096f,.18f),
            "Rinse"=>("DEFFFF","49AFAE",.8f,.21f,.095f),
            "Spill"=>("ADE4F5","5E9DAD",.92f,.54f,.29f),
            "Pulp"=>("F8FFE5","B9C3AC",.31f,.24f,.104f),
            "Sea brine"=>("E2FFFF","75BCB6",.19f,.11f,.066f),
            "Rose brine"=>("FFF1EF","E18F88",.16f,.11f,.06f),
            "Peach brine"=>("FFFAF0","EDAB8E",.14f,.11f,.053f),
            "Salt cream"=>("FFECD6","E7C5A9",.1f,.11f,.046f),
            "Mother liquor"=>("FFF8EF","E5978B",.69f,.25f,.106f),
            _=>throw new Exception(id)
        };
        bool opaque=id=="Sound",fall=id=="Spill",open=opaque||id=="Reef";
        void F(string key,float value){if(!m.HasProperty(key))throw new Exception(key);m.SetFloat(key,value);}
        F("_WaterMapSize",area.EndsWith(" far")||area.StartsWith("Floodplain")||fall||id=="Pulp"||id=="Rinse"||id=="Mother liquor"?256:512);
        F("_TransparencyMode",opaque?0:2);F("_QueueOffset",opaque?0:fall?5:-100);
        F("_DepthEffectsToggle",fall?0:1);F("_FogGradient",open?.34f:id=="Sling"?.76f:.13f);F("_FogToggle",fall?0:1);F("_FogDistance",visibility);
        F("_AbsorptionToggle",0);F("_UnderwaterToggle",0);F("_CausticsToggle",0);F("_EdgeFadeToggle",0);
        F("_FoamToggle",0);F("_SSR",0);F("_VertOffsetToggle",0);F("_CullMode",0);
        F("_LightVolumesToggle",1);F("_AdditiveLightVolumeStrength",id=="Sling"?.064f:.24f);F("_LightVolumeStrength",id=="Sling"?.39f:1);
        F("_SnellsWindow",fall?0:1);F("_SnellsWindowBrightness",1.27f);
        F("_DistortionStrength",open?.51f:fall?.16f:.27f);F("_Opacity",fall?.93f:1);
        F("_Roughness",open?.186f:fall?.28f:.135f);F("_ReflStrength",fall?.86f:open?.83f:1.14f);F("_SpecStrength",.54f);
        m.SetColor("_Color",H(tint));m.SetColor("_DepthTint",H(depth));m.SetColor("_EmissionColor",Color.black);
        F("_TexCoordSpace",fall?0:1);F("_GlobalTexCoordScaleWorld",frequency);F("_GlobalTexCoordScaleUV",frequency);
        F("_NormalStr0",wave);F("_NormalStr1",wave*.57f);
        m.SetVector("_NormalMapScale0",new Vector4(1.44f,fall?.63f:2.08f,0,0));
        m.SetVector("_NormalMapScale1",new Vector4(4.12f,fall?1.33f:3.41f,0,0));
        float speed=open?1:id=="Head race"?2.25f:wave*3.7f;
        m.SetVector("_NormalMapScroll0",fall?new Vector4(.044f,5.7f,0,0):new Vector4(.017f,-.036f,0,0)*speed);
        m.SetVector("_NormalMapScroll1",fall?new Vector4(-.061f,7.3f,0,0):new Vector4(-.025f,.012f,0,0)*speed);
        for(int i=0;i<2;i++){
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Packages/com.mochie.shaders/Unity/Textures/Normal "+(i+2)+".png");
            if(!tex)throw new Exception("Missing wave texture");m.SetTexture("_NormalMap"+i,tex);
        }
        if(id=="Nursery"||id=="Sling"){
            var cube=source.GetTexture("_ReflCube");if(!cube)throw new Exception(id+" missing reflection");
            m.SetTexture("_ReflCube",cube);F("_Reflections",1);
        }
        else{m.SetTexture("_ReflCube",WaterSky(id));F("_Reflections",1);}
        if(fall){
            F("_FoamToggle",1);F("_CrestFoamToggle",0);F("_EdgeFoamToggle",0);F("_PlacedFoamToggle",1);
            F("_FoamMode",1);F("_FoamVertexColorChannel",1);F("_FoamStrength",1.52f);F("_FoamNormalToggle",0);
            m.SetTexture("_FoamTex",AssetDatabase.LoadAssetAtPath<Texture2D>("Packages/com.mochie.shaders/Unity/Textures/Foam 4.png"));
            m.SetVector("_FoamTexScale",new Vector4(2.3f,.68f,0,0));m.SetVector("_FoamTexScroll",new Vector4(.014f,6.5f,0,0));
            m.SetColor("_FoamColor",new Color(.86f,.96f,1,.94f));
        }
        WaterInspector(m);
        if(!opaque&&!fall)F("_ZWrite",1);
        var file=HydroDir+"/"+assetName+".mat";
        var old=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(old){EditorUtility.CopySerialized(m,old);Object.DestroyImmediate(m);m=old;EditorUtility.SetDirty(m);}
        else AssetDatabase.CreateAsset(m,file);
        liquids.Add(assetName,m);return m;
    }
    static readonly Dictionary<string,string> waterBatches=new Dictionary<string,string>{
        {"13  Tidal datum","Sound"},{"Floodplain - fall through to respawn","Sound"},{"Soak","Rinse"},
        {"Forewater Surface across reef","Reef"},{"North Intake surface","Reef"},{"North Backwash","Spill"},
        {"17 Nursery pool","Nursery"},{"18 Sling pool","Sling"},{"Lido Held tide","Lido"},
        {"Rain Sluice","Head race"},{"Rain Wash court","Rinse"},{"Rain Falling thread","Spill"},{"Rain Overflow","Spill"},
        {"Mill Suspension","Pulp"},{"Pans Mother liquor","Mother liquor"},{"Stepped evaporation pans","Sea brine"},
        {"Spindle Overflow","Rinse"},{"Draft Spray return","Rinse"}
    };
    static readonly Dictionary<Color32,string> saltLiquids=new Dictionary<Color32,string>{
        {H("74B7AE"),"Sea brine"},{H("CF9083"),"Rose brine"},{H("EFBA9D"),"Peach brine"},{H("F5D7BE"),"Salt cream"}
    };
    void CoatWater(MeshRenderer r,string key,string id,List<string> report){
        bool far=r.name==FarTag;
        var f=r.GetComponent<MeshFilter>();var src=f.sharedMesh;var old=r.sharedMaterial;
        if(src.subMeshCount!=1||r.sharedMaterials.Length!=1)throw new Exception("Check source "+key);
        // Read the pool surface without the obsolete underwater post-process marker.
        if(id=="Nursery"||id=="Sling")src=AssetDatabase.LoadAssetAtPath<Mesh>(Assets+"/"+key+".asset");
        var v=src.vertices;var c=src.colors32;var tri=src.triangles;var normals=src.normals;
        var groups=new Dictionary<string,List<int>>();
        var uv=src.uv;if(uv.Length!=v.Length)uv=new Vector2[v.Length];
        var tangents=src.tangents;if(tangents.Length!=v.Length)tangents=new Vector4[v.Length];
        bool mixed=key=="Rain Wash court"||key=="Stepped evaporation pans"||key=="Pans Mother liquor";
        for(int j=0;j<tri.Length;j+=3){
            int a=tri[j],b=tri[j+1],d=tri[j+2];
            var n=Vector3.Cross(v[b]-v[a],v[d]-v[a]).normalized;
            // Keep the drop, curve and landing of each jet. Animate the ripples down its surface.
            string part=id;
            switch(key){
                case "Pans Mother liquor":if(Abs(n.y)<.9f)part="";break;
                case "Stepped evaporation pans":if(!saltLiquids.TryGetValue(c[a],out part))part="";break;
                case "Rain Wash court":if(!c[a].Equals((Color32)tide))part="";break;
                case "Forewater Surface across reef":if(n.y<0)continue;break; // old pane was duplicated on its underside
                case "Draft Spray return":if(!c[a].Equals((Color32)tide))part="Spill";break;
                case "Spindle Overflow":if(c[a].r>120)part="Spill";break;
            }
            if(part!=""){
                // Remove closed bottom caps from shallow liquids to avoid a second layer of refraction.
                if(part!="Spill" && n.y<-.99f){
                    if(id=="Rinse"||id=="Pulp"||key.StartsWith("Floodplain")||key=="Stepped evaporation pans")continue;
                    (b,d)=(d,b);n=-n;
                }
                for(int k=j;k<j+3;k++){
                    int ix=tri[k];
                    var normal=normals[ix];if(part!="Spill"&&n.y>.99f)normals[ix]=normal=Y;
                    var axis=Abs(normal.x)>.92f?Z:X;
                    var u=Vector3.ProjectOnPlane(axis,normal).normalized;
                    var p=v[ix];
                    uv[ix]=new Vector2(Vector3.Dot(axis,p),Abs(normal.y)>.9f?p.z:p.y);
                    tangents[ix]=new Vector4(u.x,u.y,u.z,Abs(normal.y)>.9f?-1:1);
                }
            }
            if(!groups.TryGetValue(part,out var dest))groups.Add(part,dest=new List<int>());
            dest.Add(a);dest.Add(b);dest.Add(d);
        }
        if(!groups.ContainsKey(id)||mixed!=groups.ContainsKey(""))throw new Exception("Missing water faces "+key+" "+far+" "+string.Join(",",groups.Keys));
        string name=key+(far?" far":"");
        var mesh=Object.Instantiate(src);mesh.name=name;
        mesh.uv=uv;mesh.tangents=tangents;mesh.normals=normals;
        var order=groups.Keys.OrderBy(t=>t,StringComparer.Ordinal).ToList();
        mesh.subMeshCount=order.Count;
        for(int i=0;i<order.Count;i++)mesh.SetTriangles(groups[order[i]],i,false);
        string file=HydroDir+"/"+name+".asset";
        var saved=AssetDatabase.LoadAssetAtPath<Mesh>(file);
        if(saved){EditorUtility.CopySerialized(mesh,saved);Object.DestroyImmediate(mesh);mesh=saved;EditorUtility.SetDirty(mesh);}
        else AssetDatabase.CreateAsset(mesh,file);
        f.sharedMesh=mesh;
        string area=key=="Soak"?key+" "+RoundToInt(1+(r.bounds.center.x-3.77f)/2.6f):name;
        r.sharedMaterials=order.Select(t=>t==""?old:Liquid(t,old,area)).ToArray();
        if(!mixed)r.shadowCastingMode=ShadowCastingMode.Off;
        report.Add(area+" | "+old.shader.name+" | "+string.Join(", ",order.Select(t=>(t==""?"retained":t)+" "+groups[t].Count/3))+" | "+r.bounds.center);
    }
    [MenuItem("Tools/Nightjar/Build Waters")]
    static void BuildWaters(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=ShoreScene&&s.path!=WatersScene))
            throw new Exception("Open saved Shore or Waters");
        Directory.CreateDirectory(WatersOut+"/Before");
        if(!AssetDatabase.IsValidFolder(HydroDir))AssetDatabase.CreateFolder(Dir,"Waters");
        // A rebuild always starts from Shore. Preserve a scene backup and refuse to discard later work.
        var stamp=WatersOut+"/Snapshot.sha256";
        if(File.Exists(WatersScene)&&File.Exists(stamp)&&File.ReadAllText(stamp).Trim()!=SceneDigest())
            throw new Exception("Waters changed since generation. Preserve the edits before rebuilding.");
        if(s.path!=ShoreScene)s=EditorSceneManager.OpenScene(ShoreScene,OpenSceneMode.Single);
        if(!File.Exists(WatersOut+"/Before/28 Salt light.jpg"))CaptureDistrict(WatersOut+"/Before",WaterShots);
        if(File.Exists(WatersScene)){
            Directory.CreateDirectory("Backups/Waters");File.Copy(WatersScene,"Backups/Waters/"+DateTime.UtcNow.Ticks+".unity");
            if(!EditorSceneManager.SaveScene(s,WatersScene,true))throw new Exception("Could not make a fresh copy");
        }else if(!AssetDatabase.CopyAsset(ShoreScene,WatersScene))throw new Exception("Could not copy Shore");
        s=EditorSceneManager.OpenScene(WatersScene,OpenSceneMode.Single);
        var k=new Keelhouse();var log=new List<string>();var used=new HashSet<string>();
        var renderers=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshRenderer>(true)).ToList();
        try{
            foreach(var r in renderers){
                string key=r.name==FarTag?r.transform.parent.name:r.name;
                if(waterBatches.TryGetValue(key,out var id)){k.CoatWater(r,key,id,log);used.Add(key);}
            }
            if(used.Count!=waterBatches.Count)throw new Exception("Missing water "+string.Join(", ",waterBatches.Keys.Except(used)));
            if(renderers.Any(r=>r.sharedMaterials.Any(m=>m&&m.shader.name==SurfaceShader+" Mobile")))throw new Exception("Legacy water still bound");
            log.Add($"{log.Count} renderers, {used.Count} labels, {k.liquids.Count} materials across 14 water types. {SurfaceShader} only.");
        }finally{File.WriteAllLines(WatersOut+"/Materials.txt",log);}
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Waters save failed");
        File.WriteAllText(stamp,SceneDigest());
        // Let Mochie bake after the water geometry is in place and before any review.
        var baker=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Mochie.WaterMaps")).FirstOrDefault(t=>t!=null);
        baker?.GetMethod("BakeStale",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static)?.Invoke(null,null);
        AssetDatabase.SaveAssets();
        // Give VRCLV its editor update after opening the copy before photographing.
        EditorApplication.delayCall+=WaterPhotos;
    }
    static string SceneDigest(){
        using var digest=System.Security.Cryptography.SHA256.Create();
        using var stream=File.OpenRead(WatersScene);
        return BitConverter.ToString(digest.ComputeHash(stream)).Replace("-","");
    }
    [MenuItem("Tools/Nightjar/Save Waters snapshot")]
    static void SaveWaters(){
        var s=SceneManager.GetActiveScene();if(s.path!=WatersScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Directory.CreateDirectory("Backups/Waters");File.Copy(WatersScene,"Backups/Waters/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Waters save failed");
    }
    [MenuItem("Tools/Nightjar/Photograph Waters")]
    static void WaterPhotos(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==WatersScene)
            CaptureDistrict(WatersOut,WaterShots);
    }
    [MenuItem("Tools/Nightjar/Film Waters")]
    static void FilmWaters()=>FilmShore();
    static void WaterShots(Action<string,Vector3,Vector3,float> shot){
        shot("01 Nursery",S(-2.87f,78,2.27f),S(2,109,2),76);
        shot("02 Sling",S(6,184,1.6f),S(3,214,1),68);
        shot("03 Lido",Bath(23,1.59f,0),Bath(71,2.4f,0),70);
        shot("04 Mosaic",Bath(18,1.92f,1),Bath(21,.08f,-2),66);
        shot("05 Sound",Bath(114,3.09f,-6),Bath(-49,23,0),56);
        shot("06 Reef",Atoll(0,46,3.62f),Atoll(0,2,5),74);
        shot("07 Waterline",Atoll(-47,0,.14f),Atoll(-23,2,-4),72);
        shot("08 Under the arch",Atoll(0,9,-2.1f),Atoll(-1,17,-6.9f),78);
        shot("09 From the bench",Atoll(-3.56f,4.86f,-7.47f),Atoll(.26f,10.09f,-5.87f),67);
        shot("10 Seaward",Wr(126,36,49),Wr(93,0,-4),72);
        shot("11 Backwash",Wr(121,-32,3.1f),Wr(110,-44,6.3f),69);
        shot("12 Rinse",P(1165,18.25f,770.35f),P(1166,17.35f,768.7f),65);
        shot("13 Sluice",Wet(1081,2,18.18f),Wet(1102,3,15.7f),73);
        shot("14 Salt",Salt(572,1481,51),Salt(576,1493),77);
        shot("15 Rose",Salt(572,1497,1.68f),Salt(559,1504,-.85f),72);
        shot("16 Bath",SB(1.15f,1.24f,1.65f),SB(3.1f,1.75f,-.16f),69);
        shot("17 Through glass",SB(3.16f,-.28f,-.96f),SB(3.09f,1.78f,-.59f),50);
        shot("18 Cistern",Sp(27.6f,1.51f,.67f),Sp(30,.87f,0),73);
        shot("19 Pulp",Mill(-4.19f,1.73f,-17.68f),Mill(-2.26f,.89f,-17.84f),67);
        shot("20 Lockwater",P(4.89f,6.86f,62.71f),P(6.37f,5.75f,61.38f),72);
        shot("21 Low approach",Atoll(-145,0,25.36f),Atoll(-64,0,3.01f),75);
        shot("22 Cleaning station",Atoll(-.52f,4,-7.31f),Atoll(.26f,10.62f,-5.93f),50);
        shot("23 Open water",Atoll(0,46,3.62f),Atoll(41,185,-8),71);
        shot("25 Separator",Air(164.07f,57.4f,deckH+1.63f),Air(162.25f,57.4f,deckH+1.41f),73);
        shot("26 Station",Atoll(0,-32,99),Atoll(0,17,-1),74);
        shot("27 Ledger",Atoll(1.34f,3.12f,-7.08f),Atoll(.3f,10.2f,-5.84f),74);
        shot("28 Salt light",Salt(572,1484,3.1f),Salt(580,1495,-.85f),63);
        shot("24 Tide",Bath(2,3.1f,1),Bath(16,1.42f,0),73);
    }
 }
}
