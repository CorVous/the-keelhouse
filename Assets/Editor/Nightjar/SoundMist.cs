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
using UdonSharpEditor;
using UnityEngine.Rendering;
using System.Reflection;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    const string HazeScene="Assets/Scenes/Keelhouse Air.unity",HazeDir=Dir+"/Air",HazeOut=Out+"/Air",HazeName="The lee of the Sound";
    static VolumetricFogManager SoundAir()=>GameObject.Find("/Lockwater - Light Volumes and reservoir mist").GetComponentInChildren<VolumetricFogManager>();
    static void HazeLayers(VolumetricFogManager f){
        // Cover the sea past the ends. All clipping faces except the submerged floor are in clear air or beyond the works.
        f.transform.position=P(530,62,210);f.transform.localScale=P(9500,128,11200);
        f.Atmosphere=true;f.AtmosphereLayers=VolumetricFogManager.AtmosphereTwoLayers;
        f.AtmosphereFalloff=1;f.Opacity=.88f;
        f.BottomDensity=.00048f;f.TopDensity=.000082f;
        f.BottomColor=new Color(.56f,.723f,.757f);f.TopColor=new Color(.678f,.767f,.823f);
        f.BetweenHeight=.15f;f.BetweenFade=11;f.TopHeight=32;f.TopFade=72;
        f.ClipFogVolume=true;f.Noise=false;
        UdonSharpEditorUtility.CopyProxyToUdon(f);EditorUtility.SetDirty(f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(f.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(UdonSharpEditorUtility.GetBackingUdonBehaviour(f));
    }
    static Texture2D HazeTexture(){
        string path=HazeDir+"/Eddies.asset";
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(texture)return texture;
        const int n=128;
        texture=new Texture2D(n,n,TextureFormat.R8,true,true){name="Eddies",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear};
        var data=new byte[n*n];
        float Noise(float u,float v,float size){
            float x=76.173f+u*size,y=53.388f+v*size;
            float a=SmoothStep(0,1,u),b=SmoothStep(0,1,v);
            return Lerp(Lerp(PerlinNoise(x,y),PerlinNoise(x-size,y),a),Lerp(PerlinNoise(x,y-size),PerlinNoise(x-size,y-size),a),b);
        }
        for(int z=0;z<n;z++)for(int x=0;x<n;x++){
            float u=x/(float)n,v=z/(float)n;
            float f=.58f*Noise(u,v,5)+.25f*Noise(u,v,11)+.12f*Noise(u,v,24)+.05f*Noise(u,v,45);
            data[z*n+x]=(byte)RoundToInt(255*Clamp01(.5f+2.15f*(f-.5f)));
        }
        texture.SetPixelData(data,0);texture.Apply(true);AssetDatabase.CreateAsset(texture,path);return texture;
    }
    static void HazeSources(Transform bank){
        var sh=Shader.Find("Nightjar/Sheltered mist");if(!sh||ShaderUtil.ShaderHasError(sh))throw new Exception("Mist shader");
        var noise=HazeTexture();var cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        if(!cube)throw new Exception("Unit cube");
        Material Coat(string name,float density,float freq,Color tint){
            string path=HazeDir+"/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(sh){name=name};AssetDatabase.CreateAsset(m,path);}
            m.enableInstancing=true;m.SetTexture("_Drift",noise);m.SetFloat("_Rate",freq);m.SetColor("_Tint",tint);
            m.SetFloat("_Sigma",density);EditorUtility.SetDirty(m);return m;
        }
        var lee=Coat("Root air",.00235f,.0071f,new Color(.561f,.717f,.742f));
        var wake=Coat("Downwind",.0076f,.024f,new Color(.65f,.785f,.793f));
        var foam=Coat("Water dust",.117f,.121f,new Color(.846f,.907f,.893f));
        var layers=new List<(Material mat,string cell,Vector3 o,float x,float y,float z,Quaternion rotation)>();
        var list=new List<string>{"Origin\tLayer\tX\tWater Y\tZ\tRadius X\tRise\tRadius Z\tYaw"};
        void Layer(Material mat,string label,Vector3 origin,float x,float y,float z,Vector3 fwd){
            var rotation=Quaternion.LookRotation(fwd,Y);
            string cell=mat==lee?(origin.x>530?"East":"West")+" "+FloorToInt((origin.z+3450)/2300):(origin.z>3000?"North":"Stairs");
            layers.Add((mat,cell,origin,x,y,z,rotation));
            list.Add($"{label}\t{mat.name}\t{origin.x:F3}\t{origin.y:F3}\t{origin.z:F3}\t{x:F2}\t{y:F2}\t{z:F2}\t{rotation.eulerAngles.y:F1}");
        }
        // The quiet band follows the real planting, varying with tree height, spread and spacing.
        var pines=File.ReadAllLines(Out+"/Littoral/Plan.tsv").Skip(1).Select(row=>row.Split('\t')).Select(g=>(side:g[0],pos:P(float.Parse(g[1]),float.Parse(g[3]),float.Parse(g[2])))).ToArray();
        foreach(string side in new[]{"East","West"}){
            var belt=pines.Where(g=>g.side==side).Select(g=>g.pos).ToArray();
            for(int z=-3220;z<=3070;z+=220){
                var row=belt.Where(p=>Abs(p.z-z)<180).ToArray();if(row.Length<4)continue;
                float x=row.Average(p=>p.x),depth=Sqrt(row.Average(p=>Pow(p.x-x,2)));
                float Center(float at)=>belt.OrderBy(p=>Abs(p.z-at)).Take(14).Average(p=>p.x);
                float rise=Clamp(row.Average(p=>p.y)*.155f,7,26)*Clamp(row.Length/15f,.66f,1.19f);
                Layer(lee,side+" roots "+z,P(x,-.608f,z),Clamp(104+1.5f*depth,124,251),rise,367,P(Center(z+130)-Center(z-130),0,260));
            }
        }
        // The earlier, taller groves predate the planting table. Sample only submerged roots,
        // avoiding the high reach of buttress cables and the arches over the path.
        var stands=Object.FindObjectsOfType<MeshFilter>().Where(g=>g.name=="10 Pearl arcade"||g.name.StartsWith("Bloom White trunks")).ToArray();
        if(stands.Length!=10)throw new Exception("Original groves");
        foreach(bool arcade in new[]{false,true}){
            var roots=stands.Where(g=>g.name.StartsWith("10 ")==arcade).SelectMany(g=>g.sharedMesh.vertices.Select(v=>g.transform.TransformPoint(v))).Where(p=>p.y<.2f).ToArray();
            var b=new Bounds(roots.First(),Vector3.zero);
            foreach(var p in roots)b.Encapsulate(p);
            Layer(lee,arcade?"Pearl Arcade":"Listening grove",P(b.center.x,-.608f,b.center.z),b.extents.x+57,arcade?10:17,b.extents.z+87,Z);
        }
        // Derive each source from the foam quads of the actual saved falls, including the two salt intakes.
        var mf=GameObject.Find("Running Broken water").GetComponent<MeshFilter>();
        var mesh=mf.sharedMesh;var v=mesh.vertices;var c=mesh.colors;var crests=new List<Vector3>();
        for(int i=0;i<v.Length;i+=4)if(Abs(c[i].r-.75f)<.01f&&Abs(c[i].g-.92f)<.01f)
            crests.Add(mf.transform.TransformPoint((v[i]+v[i+1])*.5f)-Y*.0435f);
        var wind=P(-.108f,0,.362f).normalized;
        int count=0;
        while(crests.Count>0){
            var group=new List<Vector3>{crests[0]};crests.RemoveAt(0);
            for(int i=0;i<group.Count;i++)for(int j=crests.Count-1;j>=0;j--)
                if(Abs(group[i].y-crests[j].y)<.1f&&(group[i]-crests[j]).sqrMagnitude<2.3f){
                    group.Add(crests[j]);crests.RemoveAt(j);
                }
            var o=group.Aggregate(Vector3.zero,(a,b)=>a+b)/group.Count;
            var a0=group.OrderByDescending(p=>(p-o).sqrMagnitude).First();
            var edge=group.OrderByDescending(p=>(p-a0).sqrMagnitude).First()-a0;
            var end=Vector3.Cross(edge,Y);end.y=0;if(end.sqrMagnitude<.01f)end=Z;
            float spread=edge.magnitude*.5f;
            bool tall=o.x>1440||o.z>3360&&o.z<3399&&o.y>13;
            string label=(o.z>3000?"Salt":"Rain")+" "+(++count);
            Layer(foam,label,o,spread+1.49f,tall?3.86f:1.47f,tall?3.8f:2.45f,end);
            Layer(wake,label,o+wind*(tall?14:8),9+spread,tall?4.84f:2.21f,tall?35:21,wind);
        }
        if(count<20||count>90||list.Count<97)throw new Exception("Review source count "+count);
        // Group by shore and reach. Local volume coordinates ride on the vertices.
        // Sprays and their downwind tails remain separate so the sorter can order them.
        foreach(var part in layers.GroupBy(g=>(g.mat,g.cell))){
            var xyz=new List<Vector3>();var local=new List<Vector3>();var side=new List<Vector4>();
            var rise=new List<Vector2>();var triangles=new List<int>();
            foreach(var item in part){
                int start=xyz.Count;
                var right=item.rotation*X/item.x;var fwd=item.rotation*Z/item.z;
                foreach(var corner in cube.vertices){
                    var vtx=corner*2;
                    xyz.Add(item.o+item.rotation*Vector3.Scale(vtx,P(item.x,item.y,item.z)));
                    local.Add(vtx);side.Add(new Vector4(right.x,right.z,fwd.x,fwd.z));rise.Add(new Vector2(1/item.y,0));
                }
                foreach(int idx in cube.triangles)triangles.Add(idx+start);
            }
            var name=part.Key.mat.name+" "+part.Key.cell;var path=HazeDir+"/"+name+".asset";
            var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);bool fresh=!m;
            if(fresh)m=new Mesh{name=name};else m.Clear();
            m.SetVertices(xyz);m.SetUVs(0,local);m.SetUVs(2,side);m.SetUVs(3,rise);
            m.SetTriangles(triangles,0);m.RecalculateBounds();
            if(fresh)AssetDatabase.CreateAsset(m,path);else EditorUtility.SetDirty(m);
            var t=new GameObject(name);t.transform.SetParent(bank,false);
            t.AddComponent<MeshFilter>().sharedMesh=m;var r=t.AddComponent<MeshRenderer>();r.sharedMaterial=part.Key.mat;
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }
        File.WriteAllLines(HazeOut+"/Sources.tsv",list);
    }
    [MenuItem("Tools/Nightjar/Set air")]
    static void HazeBuild(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=LcScene&&s.path!=HazeScene))throw new Exception("Open saved Lace or Air");
        Directory.CreateDirectory(HazeOut);
        if(s.path==LcScene){
            if(File.Exists(HazeScene))throw new Exception("Air already exists");
            HazePhotos("Before");
            if(!AssetDatabase.CopyAsset(LcScene,HazeScene))throw new Exception("Copy Lace");
            s=EditorSceneManager.OpenScene(HazeScene,OpenSceneMode.Single);
        }else File.Copy(HazeScene,"Library/NightjarReview/Air "+DateTime.UtcNow.Ticks+".unity");
        if(!AssetDatabase.IsValidFolder(HazeDir))AssetDatabase.CreateFolder(Dir,"Air");
        var old=GameObject.Find("/"+HazeName);
        var bank=new GameObject(HazeName);
        try{HazeSources(bank.transform);}catch{Object.DestroyImmediate(bank);throw;}
        if(old)Object.DestroyImmediate(old);
        HazeLayers(SoundAir());CheckReachModels(s);EditorSceneManager.MarkSceneDirty(s);
        AssetDatabase.SaveAssets();if(!EditorSceneManager.SaveScene(s))throw new Exception("Air save");
        EditorApplication.delayCall+=HazeReview;
    }
    [MenuItem("Tools/Nightjar/Check air")]
    static void HazeReview(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HazeScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var f=SoundAir();
        if(Abs(f.BottomDensity-.00048f)>.00001f||!f.LightVolumes||!f.PointLights||!f.Atmosphere||f.transform.lossyScale.z<11000)throw new Exception("Air rig");
        var bank=GameObject.Find("/"+HazeName);
        if(bank.GetComponentInChildren<Collider>()||bank.GetComponentsInChildren<MeshRenderer>().Any(r=>ShaderUtil.ShaderHasError(r.sharedMaterial.shader)))throw new Exception("Air volume");
        int boxes=File.ReadAllLines(HazeOut+"/Sources.tsv").Length-1;
        if(bank.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.triangles.Length)!=boxes*36)throw new Exception("Air clusters");
        HazePhotos("After");
        File.WriteAllText(HazeOut+"/Check.txt",$"{s.path}\n{File.ReadAllLines(HazeOut+"/Sources.tsv").Length-1} local volumes in {bank.transform.childCount} renderers. No new colliders.\nRED_SIM {f.transform.lossyScale:F1} low density {f.BottomDensity:F6}, upper {f.TopDensity:F6}, exclusions {f.ExclusionBoxes.Length}.\nLight volumes {f.LightVolumes}, point lights {f.PointLights}, RED_SIM volume noise {f.Noise}.\n");
    }
    // These cameras normally skip RED_SIM in edit mode. Borrow the package's Scene View preview and transient render targets.
    static void HazePhotos(string suffix,string home=HazeOut,Action<Action<string,Vector3,Vector3,float>> shots=null,int count=18){
        var dir=home+"/"+suffix;Directory.CreateDirectory(dir);
        var fog=SoundAir();var kind=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("VolumetricFogSceneViewPreview")).First(t=>t!=null);
        const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Static;
        object Call(string fn,params object[] args)=>kind.GetMethod(fn,flags).Invoke(null,args);
        var bind=kind.GetNestedType("PreviewRendererState",BindingFlags.NonPublic);
        var state=Activator.CreateInstance(bind,true);
        object Pass(string fn,params object[] args)=>bind.GetMethod(fn,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(state,args);
        int previews=0;Exception fail=null;
        void SetDepth(Camera cam){if(cam.name=="Gale witness")cam.depthTextureMode|=DepthTextureMode.Depth;}
        void Before(Camera cam){
            if(cam.name!="Gale witness"||fail!=null)return;
            try{
                Call("RestorePreviewState");
                var texture=Call("EnsureFroxelTexture",fog,cam,true) as RenderTexture;
                if(!texture||!(bool)Pass("Bind",fog))throw new Exception("Cannot bind fog");
                Call("UpdateMaterialState",fog,cam,texture);
                Call("BlitVolume",fog,texture,cam,false,true);previews++;
            }catch(Exception ex){fail=ex;}
        }
        void After(Camera cam){if(cam.name=="Gale witness"){Pass("Restore");Call("RestorePreviewState");}}
        Camera.onPreCull+=SetDepth;Camera.onPreRender+=Before;Camera.onPostRender+=After;
        try{
            if(shots!=null)CaptureDistrict(dir,shots);else CaptureDistrict(dir,shot=>{
                shot("01 Crossing",P(28,5.24f,-198),P(-43,16,-215),73);
                shot("02 Canal",P(9,5.16f,198),P(9,10.7f,257),76);
                shot("03 The Molt",P(123.81f,2.87f,259),P(127,4.67f,273),72);
                shot("04 Bridge",P(-81,5,201),P(-56,5,220),65);
                shot("05 Above Lockwater",P(-105,294,170),P(-76,44,-123),73);
                shot("06 Along the Sound",P(530,95,603),P(530,34,-541),77);
                shot("07 West bank",P(-41,84,2009),P(-299,33,1782),76);
                shot("08 Low shore",P(-127,4.3f,-952),P(-170,8,-1190),78);
                shot("09 Last bridge",Wet(1452,0,18.14f),P(1467,18,RunZ(1464)),68);
                shot("10 Scour",P(1441,17.8f,RunZ(1464)-4),P(1460,17,RunZ(1464)),55);
                shot("11 Rain stairs",P(769,43.65f,919),P(639,9,1020),72);
                shot("12 Above the reed walk",P(696,172,1445),P(654,6,1096),69);
                var k=new Keelhouse();var a=k.FlNode(1,.42f,1);
                shot("13 White water",a+P(8,1.31f,14),a-Y*.8f,63);
                shot("14 Cutwater",P(131,21,3400),P(106,20,3369),70);
                shot("15 Salt garden",P(350,47,3699),P(530,11,3494),65);
                shot("16 High walk",P(165,17.47f,315),P(123,6,267),75);
                shot("17 Waterline",P(128.41f,.45f,263.7f),P(119,3.41f,278),75);
                shot("18 Through the wood",P(73.64f,1.64f,-17),P(68,12,-78),74);
            });
        }finally{
            Camera.onPreCull-=SetDepth;Camera.onPreRender-=Before;Camera.onPostRender-=After;
            Pass("Restore");Pass("Release");Call("RestorePreviewState");
        }
        if(fail!=null)throw fail;
        if(previews!=count)throw new Exception("Fog preview count "+previews);
    }
 }
}
