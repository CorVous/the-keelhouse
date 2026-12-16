using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Gallery(){
        // The gallery carries the keeper and their tools clear of the moving tide.
        var walk=new List<Vector3>();
        float step=PI/36;
        for(int j=0;j<72;j++){
            float a=j*step,b=(j+1)*step;
            Vector3[] Section(float t)=>new[]{Round(t,30,5.43f),Round(t,36.22f,5.43f),Round(t,36.22f,6),Round(t,30,6)};
            Join(Section(a),Section(b),plank,new[]{gun,wood,Shade(plank,R(.84f,1.13f)),wood});
            walk.Add(Round(a,33,6));
        }
        walk.Add(walk[0]);routes.Add(("Circular listening gallery",walk.ToArray()));
        Part("Sawn gallery",0);
        for(int j=0;j<72;j++){
            float a=j*step,b=(j+1)*step;
            Rail(Round(a,30.16f,6),Round(b,30.16f,6));
            if(j>0&&j<71)Rail(Round(a,36,6),Round(b,36,6));
            if(j%4==0){
                var q=Round(a,30.16f,6);
                if(j!=0){Bar(q,q+Y*1.74f,.068f,iron);Lantern(q+Y*1.9f,false);}
                foreach(int sign in sides){
                    var foot=Round(a,33+sign*2,-5);
                    Drum(foot,foot+10.37f*Y,.71f,.41f,iron,10);
                    Drum(foot+9.9f*Y,foot+10.34f*Y,.56f,.56f,bronze);
                    Beam(foot+Y*5,Round(a+step*2,33+sign*2,5.34f),.43f,.61f,gun);
                    Beam(foot+Y*5,Round(a-step*2,33+sign*2,5.34f),.43f,.61f,gun);
                }
            }
            Beam(Round(a,30.35f,5.33f),Round(b,30.35f,5.33f),.67f,.47f,bronze);
            Beam(Round(a,35.71f,5.33f),Round(b,35.71f,5.33f),.67f,.47f,bronze);
        }
        Part("Gallery substructure",2);
        // Arched valve seats with a weighted louvre cassette. One opening is the east port.
        for(int j=0;j<16;j++){
            float a=j*PI/8;var u=Rad(a);var f=Rad(a+PI/2);
            Vector3 Q(float d,float y,float t)=>V(0,y,0)+u*d+f*t;
            if(j!=0){
                for(int t=-8;t<=8;t++){
                    float ht=8+Sqrt(81-t*t);
                    Beam(Q(56,-4,t),Q(56,ht,t),.9f,1.15f,j%5==2?glaze:gun);
                    if(t%4==0)Beam(Q(55.3f,-2,t),Q(55.3f,ht-.2f,t),.32f,.41f,bronze);
                }
                for(int k=0;k<3;k++)Beam(Q(55,2+4*k,-8.6f),Q(55,2+4*k,8.6f),.61f,.36f,iron);
            }
            for(int l=0;l<20;l++){
                Vector3 Edge(int t)=>Q(54.8f,8+9.25f*Sin(t*PI/20),9.25f*Cos(t*PI/20));
                Beam(Edge(l),Edge(l+1),2.12f,1.39f,l==9||l==10?bronze:bone);
            }
            foreach(int s in sides){
                Beam(Q(54.8f,-3,s*9.25f),Q(54.8f,8,s*9.25f),1.7f,2.2f,stone);
                Beam(Q(54,7.87f,s*9.25f),Q(54,8.46f,s*9.25f),2.73f,3,bronze);
            }
            var column=Round(a+PI/16,55,0);
            Drum(column-5*Y,column+Y*21,2.42f,1.7f,bone,10);
            Drum(column+Y*21,column+Y*179,1.7f,1.3f,slate,10);
            for(int t=0;t<3;t++)Drum(column+Y*(19+t*43),column+Y*(20+t*43),2.11f,2.17f,copper,10);
            Beam(Round(a,56,23),Round(a+PI/8,56,23),4.6f,1.21f,stone);
            Beam(Round(a,54.7f,24),Round(a+PI/8,54.7f,24),1.61f,.54f,bronze);
            if(j!=0)Beam(Q(57.9f,-9,-11.6f),Q(57.9f,-9,11.6f),1.2f,38,gun);
            for(int side=-1;side<=1;side+=2){
                var p=Q(53.49f,8.21f,side*9.25f);
                Drum(p,p+Y*.95f,.32f,.32f,lamp,8);
            }
        }
        Part("Air door colonnade",1);
        // Twin cables terminate in the suspension eyes on the curved plate.
        var origin=V(0,16.2f,0);
        Mount(root,EbbTongue(),VoiceMat(Tongue),origin,true);
        foreach(int s in sides){
            float x=s*3.6f;
            foreach(int end in sides){
                var bearing=V(x,50,end*55.9f);
                Block(bearing,4.5f,10.5f,4.9f,bronze);
                Block(bearing-Y*5.8f,5.4f,1.36f,6.11f,gilt);
                Beam(V(x,43,end*55),V(x,24,end*55),3.5f,4.25f,stone);
                Beam(V(x,34,end*54),V(x,48,end*39),1.8f,1.7f,bronze);
            }
            Beam(V(x,53,-58),V(x,53,58),2.1f,2.4f,iron);
            Beam(V(x,48,-57),V(x,48,57),1.11f,1.29f,bronze);
            for(int j=-6;j<6;j++)
                Beam(V(x,j%2==0?48:53,j*9),V(x,j%2==0?53:48,j*9+9),.67f,.74f,slate);
            var eye=origin+P(.62f,6.39f,5.68f*s);
            Bar(eye-X*1.58f,eye+X*1.58f,.57f,iron,20);
            foreach(int side in sides){
                var sheave=V(0,47,8*s);
                var q=eye+X*side*.96f;
                Bar(q,sheave+X*side*.96f,.13f,gun,10);
                Bar(q,q+Y*1.87f,.263f,copper,10);
                Drum(q+Y*1.65f,q+Y*1.98f,.32f,.31f,gilt,10);
            }
            Beam(V(-4.67f,48,8*s),V(4.67f,48,8*s),1.66f,1.73f,iron);
            Drum(V(-1.6f,47,8*s),V(1.6f,47,8*s),1.62f,1.62f,bronze,24);
        }
        // Water staff below the plate reads from the platform on the far side.
        var staff=V(-25,0,0);
        Block(staff+Y*4,.71f,18,1.42f,wax);
        for(int i=0;i<26;i++)Block(staff+P(-.388f,i*.48f,-.21f),.104f,.16f,i%5==0?1.06f:.57f,i%5==0?ox:gun);
        Bar(staff+Y*13,staff+Y*13.39f,.45f,brass);
        Part("Balance truss and tide staff",2);
        // Only the third and eighth ceramic keys are marked in coral.
        var chest=V(30.21f,7.47f,0);
        Mount(root,IntervalChest(),VoiceMat(Recorder),chest,true);
        foreach(int s in sides){
            var b=V(30.04f,6,s*1.07f);
            Block(b+Y*1.45f,.17f,3.02f,.161f,wood);
            Beam(b+Y*2.19f,b+P(1,2.9f,0),.104f,.108f,brass);
            Block(b+Y*1.18f+X*.34f,.77f,.085f,.46f,plank);
            Block(b+Y*.59f+X*.47f,.13f,1.19f,.14f,wood);
            Block(b+Y*2.76f+X*.64f,2.25f,.14f,.162f,wood);
            Bar(chest+P(-.16f,.71f,.535f*s),chest+P(.15f,.71f,.535f*s),.048f,brass);
            Bar(chest+P(-.11f,.71f,.535f*s),chest+P(-.11f,1.29f,.535f*s),.035f,brass);
        }
        Block(chest+P(-.14f,1.22f,0),.17f,.21f,2.56f,plank);
        for(int j=-7;j<=7;j++)Block(V(30.74f,9.09f-.0044f*j*j,j*.18f),2.19f,.064f,.188f,indigo);
        var desk=V(30.48f,7.23f,1.07f);
        Lantern(desk+Y*.188f,false);
        var mug=V(30.47f,7.23f,-1.06f);Drum(mug,mug+Y*.15f,.055f,.077f,glaze,16);
        Bar(mug+Y*.151f,mug+Y*.155f,.064f,wood,16);
        Eyelet(mug+P(0,.083f,-.079f),.048f,.012f,.021f,wax,14);
        Part("Keepers hood and tea",0);
        routes.Add(("Instrument shelf",new[]{V(33,6,0),V(31.39f,6,0)}));
        var sound=new GameObject("Tidal air at the lip");sound.transform.SetParent(root,false);sound.transform.position=V(0,10,0);
        var audio=sound.AddComponent<AudioSource>();audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/Lower air.wav");
        audio.spatialBlend=1;audio.loop=audio.playOnAwake=true;audio.volume=.56f;audio.minDistance=23;audio.maxDistance=146;audio.rolloffMode=AudioRolloffMode.Linear;
    }
    [MenuItem("Tools/Nightjar/Build First Voice")]
    public static void BuildFirstVoice(){
        var current=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||current.isDirty||
            (current.path!=Study&&current.path!=VoiceFile))throw new Exception("Open the saved Passage or First Voice in Edit mode.");
        if(!File.Exists(VoiceFile)&&!AssetDatabase.CopyAsset(Study,VoiceFile))throw new Exception("Could not copy passage.");
        if(current.path!=VoiceFile)current=EditorSceneManager.OpenScene(VoiceFile,OpenSceneMode.Single);
        var old=GameObject.Find(VoiceRoot);
        if(old)Object.DestroyImmediate(old);
        var k=new Keelhouse{root=new GameObject(VoiceRoot).transform};
        Directory.CreateDirectory(Proof);
        if(!GameObject.Find(Hub+"/10 Pearl arcade").GetComponent<MeshRenderer>().sharedMaterial.name.StartsWith("Pools "))TextureSetup();
        k.OpenVoice();k.Aqueduct();k.Gallery();
        Physics.SyncTransforms();
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(current);
        if(!EditorSceneManager.SaveScene(current))throw new Exception("Could not save First Voice");
        k.ReviewVoice();
    }
    void ReviewVoice(){
        var log=new List<string>();
        foreach(var route in routes){
            var path=route.Item2;float len=0;
            for(int i=1;i<path.Length;i++)len+=Vector3.Distance(path[i-1],path[i]);
            log.Add($"{route.Item1} {len:F1} m forward {Walk(path)}, return {Walk(path.Reverse().ToArray())}");
        }
        var parts=root.GetComponentsInChildren<MeshFilter>();
        log.Add($"{parts.Length} new renderers, {parts.Sum(f=>f.sharedMesh.triangles.Length/3)} triangles");
        int count=GameObject.Find(District.RootName).GetComponentsInChildren<MeshRenderer>().Count(r=>r.sharedMaterial&&r.sharedMaterial.name.StartsWith("Quay ")&&r.sharedMaterial.name!="Quay stone");
        log.Add($"{count} Lockwater renderer matches with shared materials");
        foreach(var tex in AssetDatabase.GetDependencies(VoiceFile,true).Where(a=>a.StartsWith(VoiceAssets+"/")&&a.EndsWith(".jpg")).Select(AssetDatabase.LoadAssetAtPath<Texture2D>)){
            log.Add($"{tex.name} {tex.width} x {tex.height} {tex.format} {tex.mipmapCount} levels, {UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(tex)} bytes in Unity Editor");
        }
        File.WriteAllLines(Proof+"/Tests.txt",log);
        ViewVoice();
    }
    [MenuItem("Tools/Nightjar/Photograph First Voice")]
    static void ViewVoice(){
        if(SceneManager.GetActiveScene().path!=VoiceFile)return;
        var cam=new GameObject("Instrument survey",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1600,h=900;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=67){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.06f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(Proof+"/"+name+".jpg",image.EncodeToJPG(95));
        }
        try{
            Shot("01 Approach",P(87,41.35f,894),P(-173,30,902));
            Shot("02 Entrance",V(160,10.3f,0),V(110,9,0));
            Shot("03 Vault",V(110,7.63f,0),V(42,8,0));
            Shot("04 First note",V(47,7.66f,0),V(0,14,0));
            Shot("05 Plate",V(29.75f,7.64f,-14),V(0,16.2f,0),63);
            Shot("06 Chest",V(31.91f,7.51f,0),V(30.34f,7.44f,0),62);
            Shot("07 Water",V(-32,7.62f,13),V(-11,7,-12));
            Shot("08 Bore",V(32,7.65f,4.7f),V(-5,103,1),87);
            Shot("09 Oak",S(-3.98f,53.88f,2.76f),S(-5.21f,54.99f,2.6f),66);
            Shot("10 Nacre",S(4.7f,29,2.68f),S(-1.1f,57,7),76);
            Shot("11 Town",P(0,1.55f,-7),P(0,1.5f,14));
            Shot("12 Scale",V(200,101,-310),V(0,66,0),76);
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
