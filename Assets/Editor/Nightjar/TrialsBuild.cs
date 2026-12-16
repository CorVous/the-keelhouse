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
using UdonSharp;
using System.Reflection;
using Seat=VRC.SDK3.Components.VRCStation;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    static Scene QuSafe(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||
            (s.path!=NkScene&&s.path!=QuScene))throw new Exception("Open saved Needle or Trials first");
        return s;
    }
    const string QuOrigin="Nightjar.Trials.ReturnScene";
    [MenuItem("Tools/Nightjar/Leave trials")] static void QuLeave(){
        if(SceneManager.GetActiveScene().path==QuRecital || SceneManager.GetActiveScene().path==QuSweep){
            HpClean();
            var origin=SessionState.GetString(QuOrigin,QuYardWorld);
            if(!origin.StartsWith("Assets/Scenes/Keelhouse ",StringComparison.Ordinal)||origin.EndsWith(" Trials.unity",StringComparison.Ordinal)||!File.Exists(origin))origin=QuYardWorld;
            EditorSceneManager.OpenScene(origin);
            SessionState.EraseString(QuOrigin);
            return;
        }
        if(QuSafe().path!=QuScene)return;
        var current=File.Exists(ByScene)&&File.Exists(ByOut+"/Walk.txt")?ByScene:File.Exists(UtScene)&&File.Exists(UtOut+"/Lines.tsv")?UtScene:File.Exists(GsScene)&&File.Exists(GsOut+"/After/Views.tsv")?GsScene:File.Exists(WaScene)?WaScene:File.Exists(HpScene)?HpScene:NkScene;
        // After an editor restart use the scene that passed the latest saved Trials comparison.
        string report=QuOut+"/Saved/Current.tsv";
        if(File.Exists(report)){
            var cols=(File.ReadLines(report).FirstOrDefault()??"").Split('\t');
            if(cols.Length==5&&cols[0]=="Script"&&cols[4]=="Trials"&&cols[3].Length>0&&cols[3].All(c=>char.IsLetterOrDigit(c)||c==' ')){
                string reviewed="Assets/Scenes/Keelhouse "+cols[3]+".unity";
                if(reviewed!=QuScene&&File.Exists(reviewed))current=reviewed;
            }
        }
        var path=SessionState.GetString(QuOrigin,current);
        if(!File.Exists(path)||path==QuScene||!path.StartsWith("Assets/Scenes/Keelhouse ",StringComparison.Ordinal))path=NkScene;
        EditorSceneManager.OpenScene(path);
        SessionState.EraseString(QuOrigin);
    }
    const string QuSweep="Assets/Scenes/Keelhouse Sweep Trials.unity";
    const string QuRecital="Assets/Scenes/Keelhouse Recital Trials.unity";
    const string QuYardWorld="Assets/Scenes/Keelhouse Brocade.unity";
    [MenuItem("Tools/Nightjar/Open trials")] static void QuOpenRecital(){
        HpClean();
        string here=SceneManager.GetActiveScene().path;
        if(here==QuRecital)return;
        if(!here.StartsWith("Assets/Scenes/Keelhouse ",StringComparison.Ordinal)||!File.Exists(here))throw new Exception("Open a saved Keelhouse scene");
        if(!File.Exists(QuRecital))throw new FileNotFoundException(QuRecital);
        if(!here.EndsWith(" Trials.unity",StringComparison.Ordinal))SessionState.SetString(QuOrigin,here);
        EditorSceneManager.OpenScene(QuRecital);
    }
    // Earlier generation and playtest tools still target their original layout.
    static void QuOpen(){
        HpClean();var path=SceneManager.GetActiveScene().path;
        if(path==QuScene)return;
        if(!path.StartsWith("Assets/Scenes/Keelhouse ",StringComparison.Ordinal)||!File.Exists(path))throw new Exception("Open a saved Keelhouse scene");
        SessionState.SetString(QuOrigin,path);
        EditorSceneManager.OpenScene(QuScene);
    }
    [MenuItem("Tools/Nightjar/Build trials")]
    static void QuBuild(){
        var s=QuSafe();
        if(s.path!=NkScene)s=EditorSceneManager.OpenScene(NkScene);
        var source=AssetDatabase.LoadAssetAtPath<Material>(Dir+"/Lace/Water/Sound.mat");
        var baker=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Mochie.WaterMaps")).First(t=>t!=null);
        baker.GetMethod("BakeStale",BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Static).Invoke(null,null);
        AssetDatabase.SaveAssets();
        File.WriteAllText(QuOut+"/Sound.txt",source.GetTag("MochieWaterMap",false)+" "+source.GetVector("_WaterMapUV").ToString("F8"));
        if(source.GetVector("_WaterMapUV").x>.01f)throw new Exception("Sound still mapped to pool");
        if(File.Exists(QuScene)){
            Directory.CreateDirectory("Library/NightjarReview");
            File.Copy(QuScene,"Library/NightjarReview/Trials-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity");
        }
        if(!AssetDatabase.IsValidFolder(QuDir))AssetDatabase.CreateFolder(Dir,"Trials");
        // Merge into an untitled scene. Never edit a loaded production scene.
        var copy=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.MergeScenes(s,copy);SceneManager.SetActiveScene(copy);
        var yard=new QuYard();
        yard.Make(copy);
        if(File.Exists(WorksDir+"/Handspan Freight.asset"))HsYard(copy);
        if(!EditorSceneManager.SaveScene(copy,QuScene))throw new Exception("Trials not saved");
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(QuScene);
        QuCheck();
    }
    static Vector3 Q(float x,float y,float z)=>P(60+x,y,-60+z);
    sealed partial class QuYard{
        Transform shed;
        UdonSharpBehaviour[] all;
        T Get<T>() where T:UdonSharpBehaviour=>all.OfType<T>().First();
        Material iron,green,amber,ivory,pale,coal,red;
        Material Finish(string label,string code){
            string path=QuDir+"/"+label+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
            m=new Material(Shader.Find("Standard")){color=H(code)};
            m.SetFloat("_Glossiness",.27f);AssetDatabase.CreateAsset(m,path);return m;
        }
        Transform Node(string name,Vector3 at){
            var t=new GameObject(name).transform;t.SetParent(shed,false);t.position=at;return t;
        }
        Transform Cub(Vector3 at,Vector3 size,Material mat,bool solid=false){
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name=mat.name;g.transform.SetParent(shed,false);g.transform.position=at;g.transform.localScale=size;
            g.GetComponent<Renderer>().sharedMaterial=mat;
            if(!solid)Object.DestroyImmediate(g.GetComponent<BoxCollider>());
            return g.transform;
        }
        void Plank(Vector3 a,Vector3 b,float width,float depth,Material mat,bool solid=false){
            Cub((a+b)*.5f,P(width,depth,(b-a).magnitude),mat,solid).rotation=Quaternion.LookRotation(b-a);
        }
        void Floor(float x,float y,float z,float w,float d,Material mat=null)=>Cub(Q(x,y-.16f,z),P(w,.32f,d),mat?mat:pale,true);
        void Label(string words,Vector3 at,float yaw=0,float w=2.55f,float h=.44f,Material stripe=null){
            var rot=Quaternion.Euler(0,yaw,0);
            Cub(at,P(w,h,.08f),iron).rotation=rot;
            Cub(at+rot*P(-w*.5f+.055f,0,-.045f),P(.11f,h,.02f),stripe?stripe:amber).rotation=rot;
            var tag=Node(words,at+rot*P(.04f,.012f,-.053f));tag.rotation=rot;
            var tm=tag.gameObject.AddComponent<TextMesh>();tm.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tm.GetComponent<Renderer>().sharedMaterial=tm.font.material;
            tm.fontSize=58;tm.characterSize=.037f;tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;
            tm.text=words;tm.color=new Color(1,.955f,.812f);



            var size=tm.GetComponent<Renderer>().bounds.size;
            tag.localScale=Vector3.one*Min((w-.29f)/Max(.01f,Max(size.x,size.z)),h*.69f/Max(.01f,size.y));
        }
        void Placard(string words,Vector3 foot,float yaw=0,float w=2.55f){
            Cub(foot+Y*1.22f,P(.09f,2.44f,.09f),green);Label(words,foot+Y*2.45f,yaw,w);
        }
        // A separate frame preserves the authored local coordinates used by Udon.
        void Move(Transform part,Vector3 target,float scale=1,float yaw=0){
            var origin=part.position;
            var frame=Node(part.name+" bed",origin);
            var bearing=Node("Bearing",Vector3.zero);
            if(part.parent){
                bearing.position=part.parent.position;bearing.rotation=part.parent.rotation;bearing.localScale=part.parent.lossyScale;
            }
            bearing.SetParent(frame,true);part.SetParent(bearing,false);
            frame.localScale=Vector3.one*scale;frame.rotation=Quaternion.Euler(0,yaw,0);frame.position=target;
        }
        void Pack(UdonSharpBehaviour b,Vector3 dest,float yaw=0,params Transform[] omit){
            Vector3 orig=b.transform.position;
            var picked=QuDeps(b).Select(d=>d.obj.transform).Append(b.transform).Distinct().Where(t=>!omit.Contains(t)).ToList();
            foreach(var t in picked.Where(t=>!picked.Any(p=>p!=t&&t.IsChildOf(p))).ToArray())
                Move(t,dest+Quaternion.Euler(0,yaw,0)*(t.position-orig),1,yaw);
        }
        void MakeWorld(GameObject world){
            world.transform.SetPositionAndRotation(Q(0,.07f,0),Quaternion.identity);
            foreach(var comp in world.GetComponents<Component>()){
                if(!comp)continue;var so=new SerializedObject(comp);
                var blueprint=so.FindProperty("blueprintId");if(blueprint!=null)blueprint.stringValue="";
                var ids=so.FindProperty("NetworkIDs");if(ids!=null)ids.ClearArray();
                var sp=so.FindProperty("spawns");if(sp!=null&&sp.isArray){sp.arraySize=1;sp.GetArrayElementAtIndex(0).objectReferenceValue=world.transform;}
                var height=so.FindProperty("RespawnHeightY");if(height!=null)height.floatValue=-9f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        public void Make(Scene scene){
            var old=scene.GetRootGameObjects();all=QuPrograms(scene);
            shed=new GameObject("Keelhouse | Trials quay").transform;
            iron=Finish("Petrol","16323B");green=Finish("Copper","16686C");amber=Finish("Ochre","FFB440");
            pale=Finish("Deck","ABAA96");ivory=Finish("Linen","F4E6CB");coal=Finish("Iron","364C50");red=Finish("Vermilion","BE4725");
            var world=old.First(g=>g.name=="VRCWorld");MakeWorld(world);
            foreach(var es in old.Where(o=>o.name=="EventSystem"))es.SetActive(false);
            var cam=old.First(g=>g.name=="Main Camera");cam.transform.SetPositionAndRotation(Q(0,1.6f,0),Quaternion.identity);
            var sun=old.First(g=>g.name=="Directional Light").GetComponent<Light>();
            sun.transform.rotation=Quaternion.Euler(48,-36,0);sun.intensity=1.02f;sun.color=new Color(1,.94f,.83f);
            sun.shadows=LightShadows.Soft;
            RenderSettings.sun=sun;RenderSettings.fog=false;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.73f,.81f,.88f);RenderSettings.ambientEquatorColor=new Color(.57f,.61f,.61f);RenderSettings.ambientGroundColor=new Color(.49f,.44f,.38f);
            var sky=AssetDatabase.LoadAssetAtPath<Material>(QuDir+"/Day.mat");
            if(!sky){sky=new Material(Shader.Find("Skybox/Procedural"));AssetDatabase.CreateAsset(sky,QuDir+"/Day.mat");}
            RenderSettings.skybox=sky;
            Pool();Workshop();Music();Transit();BakeLetters();
            foreach(var obj in old)if(obj&&obj!=world&&obj!=cam&&obj!=sun.gameObject&&obj.name!="EventSystem"&&!obj.transform.IsChildOf(shed))Object.DestroyImmediate(obj);
            foreach(var b in QuPrograms(scene)){
                if(b is KeelTideSeat link)link.water=Get<KeelTide>();
                TideCopy(b);
            }
        }
    }
 }
}
