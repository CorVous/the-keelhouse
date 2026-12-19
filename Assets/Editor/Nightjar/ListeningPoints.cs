using System;
using System.Collections.Generic;
using System.Linq;
using UdonSharpEditor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string SoundRoot="Three small performances";
    const string SoundFolder=SlingsDir+"/Listening";
    [MenuItem("Tools/Nightjar/Build Listening Points")]
    public static void BuildListeningPoints(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=SceneFile || SceneManager.sceneCount!=1 || EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Open only the working Keelhouse scene in edit mode");
        var roots=scene.GetRootGameObjects();
        var old=roots.SingleOrDefault(o=>o.name==SoundRoot);
        var ear=roots.SelectMany(o=>o.GetComponentsInChildren<KeelEarshot>()).Single();
        if(ear.sources.Length!=ear.enterSquared.Length||ear.sources.Length!=ear.leaveSquared.Length||ear.sources.Any(a=>!a))
            throw new Exception("Check Earshot references");
        var all=roots.Where(o=>o!=old).SelectMany(o=>o.GetComponentsInChildren<AudioSource>(true)).Where(a=>a.clip).ToArray();
        var music=all.Where(a=>a.name.StartsWith("Refrain - ") || a.clip.name=="The bronze tide" || a.name=="Tow song").ToList();
        var mat=AssetDatabase.LoadAssetAtPath<Material>(SlingsDir+"/Flax.mat");
        if(!mat||!mat.shader||ShaderUtil.ShaderHasError(mat.shader))throw new Exception("Check Flax");
        // Check the built house, both existing uprights and the Yera tidal gauge district.
        foreach(string label in new[]{"Wash Lace 07 Lessons after work household","Slings Far awning","Slings Nursery frames","Yera - rails and tide piles"})
            if(!GameObject.Find(label))throw new Exception("Missing support "+label);
        var loft=GameObject.Find("/The Menders Loft").transform;
        var trim=new List<(AudioSource sound,float gain,float range)>();
        void Layer(string label,string clip,float gain,float range){
            var a=loft.Find(label).GetComponent<AudioSource>();
            if(!a.clip||a.clip.name!=clip||!ear.sources.Contains(a)||a.rolloffMode!=AudioRolloffMode.Linear)
                throw new Exception("Check loft layer "+label);
            trim.Add((a,gain,range));
        }
        // Keep the manually operated pawl and winding cues intact. Narrow the two
        // overlapping drones so that descending to the sampling ledge changes the mix.
        Layer("Root water","Lower air",.118f,19);
        Layer("Beneath the beds","Lower air",.155f,11);
        Layer("High lip","High wind",.125f,28);
        Layer("Quiet work","Lower air",.135f,18);
        Layer("Hollow note","Lower air",.166f,35);
        Layer("Storm light","High wind",.152f,32);
        Layer("Harp","Cable strain",.105f,23);
        Layer("Tension stay","Cable strain",.118f,31);
        if(!AssetDatabase.IsValidFolder(SoundFolder))AssetDatabase.CreateFolder(SlingsDir,"Listening");
        var k=new Keelhouse{root=new GameObject(SoundRoot).transform};
        var extra=new List<AudioSource>();
        void Play(string title,string place,Vector3 point,float inner,float outer,float level){
            var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Dir+"/Refrain/"+title+".wav");
            if(!clip||clip.channels!=1||clip.length<50||!music.Any(a=>a.clip==clip))throw new Exception("Check FL master "+title);
            foreach(var a in music){
                float gap=Vector3.Distance(point,a.transform.position)-outer-a.maxDistance;
                if(gap<8)throw new Exception("Recheck music overlap with "+a.name);
            }
            // No renderer on the source. KeelEarshot should seek the recording
            // without assigning a moving-score material to these static instruments.
            var go=new GameObject("Refrain - "+place);
            go.transform.SetParent(k.root,false);go.transform.position=point;
            var s=go.AddComponent<AudioSource>();
            s.clip=clip;s.playOnAwake=false;s.loop=true;s.spatialBlend=1;s.dopplerLevel=0;s.spread=0;
            s.rolloffMode=AudioRolloffMode.Linear;s.maxDistance=outer;s.minDistance=inner;
            s.volume=level;s.pitch=1;s.priority=112;
            music.Add(s);extra.Add(s);
            Debug.Log($"Listening {title} at {point.ToString("F3")} radius {outer} m");
        }
        try{
            // Lace 07 uses location 2 (front -Z) and local right -X.
            Play("Apron Strings","Evening lesson",LcHome(7)+P(.213f,1.19f,3.45f),1.8f,12,.153f);
            var post=P(461.33f,141,-1665.9f);
            k.SoundPipes(post);k.SoundObject("Wind chest",mat);
            Play("The Leeward Branch","At the hem",post+P(0,3.15f,1.14f),2.3f,17,.138f);
            var sap=NurseryM(-7.42f,-9.43f);
            k.SoundCups(sap);k.SoundObject("Fired seeds",mat);
            Play("Plum Stones","Fruit bells",sap+P(1.12f,2.45f,0),2.6f,15,.147f);
        }catch{UnityEngine.Object.DestroyImmediate(k.root.gameObject);throw;}
        var keep=Enumerable.Range(0,ear.sources.Length).Where(i=>!old||ear.sources[i].transform.root!=old.transform).ToArray();
        var sounds=keep.Select(i=>ear.sources[i]).Concat(extra).ToArray();
        var enter=keep.Select(i=>ear.enterSquared[i]).Concat(extra.Select(a=>Pow(a.maxDistance+48,2))).ToArray();
        var leave=keep.Select(i=>ear.leaveSquared[i]).Concat(extra.Select(a=>Pow(a.maxDistance+80,2))).ToArray();
        foreach(var pair in trim){
            var a=pair.sound;a.volume=pair.gain;a.maxDistance=pair.range;
            int i=Array.IndexOf(sounds,a);
            enter[i]=Pow(pair.range+48,2);leave[i]=Pow(pair.range+80,2);
            EditorUtility.SetDirty(a);
        }
        ear.sources=sounds;ear.enterSquared=enter;ear.leaveSquared=leave;
        UdonSharpEditorUtility.CopyProxyToUdon(ear);
        EditorUtility.SetDirty(ear);
        EditorUtility.SetDirty(UdonSharpEditorUtility.GetBackingUdonBehaviour(ear));
        if(old)UnityEngine.Object.DestroyImmediate(old);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log($"Earshot {sounds.Length} local voices, {extra.Count} added here");
    }

    void SoundObject(string label,Material mat){
        var file=SoundFolder+"/"+label+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(file);
        bool fresh=!mesh;
        if(fresh)mesh=new Mesh{name=label};else mesh.Clear();
        mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(indices,0);
        if(fresh)AssetDatabase.CreateAsset(mesh,file);else EditorUtility.SetDirty(mesh);
        var go=Mount(root,mesh,mat,Vector3.zero);
        var r=go.GetComponent<MeshRenderer>();r.shadowCastingMode=ShadowCastingMode.Off;
        r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
        var group=go.AddComponent<LODGroup>();
        group.SetLODs(new[]{new LOD(.016f,new Renderer[]{r})});
        group.localReferencePoint=mesh.bounds.center;group.size=mesh.bounds.size.magnitude;
        Debug.Log($"{label} {indices.Count/3} triangles");
        verts.Clear();normals.Clear();colors.Clear();indices.Clear();
    }

    void SoundPipes(Vector3 post){
        // Gathered under the old awning outrigger. Two straps take the load.
        Vector3 Hanger(float t)=>post+Y*(4.97f-.56f*t)+Z*(3.77f*t);
        foreach(float t in new[]{.086f,.53f}){
            var a=Hanger(t);
            var b=post+Z*(3.77f*t)+Y*3.706f;
            Bar(a,b,.024f,bronze);
            Bar(b+Y*.014f,b+Y*.139f,.048f,goldM);
        }
        Beam(post+Y*3.69f,post+Y*3.69f+Z*2.14f,.205f,.148f,umberM);
        Bar(post+Y*3.566f,post+Y*3.806f,.159f,bronze,12);
        int[] steps={0,2,5,7,10,7,4,5};
        for(int i=0;i<8;i++){
            var a=post+P(0,3.63f,.288f+i*.237f);
            var b=a-Y*(1.24f*Pow(2,-steps[i]/12f));
            Drum(b,a,.074f,.081f,i<4?kelpM:navyM,12,false);
            Bar(a-Y*.098f,a-Y*.019f,.092f,bronze,12);
            Bar(b+Y*.078f,b+Y*.113f,.083f,cream,12);
            Drum(b+Y*.053f,b,.078f,.098f,goldM,12,false);
            Drum(b,b+Y*.005f,.098f,.074f,bronze,12,false);
            Bar(b+Y*.041f,b+Y*.053f,.075f,deep,12);
            var lip=a-X*.078f-Y*.179f;
            Block(lip,.021f,.043f,.067f,deep);
            Beam(lip-X*.014f-Y*.045f,lip-X*.022f-Y*.019f,.072f,.022f,srGold);
        }
    }

    void SoundCups(Vector3 p){
        // Five hammered clay seed bells hanging over the void beside the southern rail.
        Bar(p+Y*3.04f,p+Y*3.29f,.216f,bronze,14);
        Bar(p+Y*2.344f,p+Y*2.476f,.21f,bronze,14);
        Beam(p+Y*3.167f,p+Y*3.167f+X*2.166f,.138f,.132f,umberM);
        Beam(p+Y*2.407f,p+Y*3.139f+X*.63f,.082f,.083f,bronze);
        for(int i=0;i<5;i++){
            var top=p+Y*3.149f+X*(.623f+.348f*i);
            var q=top-Y*(.283f+.119f*(i%3));
            float r=.127f+.012f*Cos(i*1.2f);
            Bar(top,q,.011f,cream,6);
            Bar(q+Y*.03f,q-Y*.041f,.041f,goldM,8);
            Drum(q,q-Y*.105f,.038f,r,i%2==0?copper:jadeSound,10,false);
            Drum(q-Y*.105f,q-Y*.261f,r,r*.744f,i%2==0?copper:jadeSound,10,false);
            Drum(q-Y*.261f,q-Y*.296f,r*.744f,r*.883f,cream,10,false);
            Drum(q-Y*.296f,q-Y*.29f,r*.883f,r*.729f,bronze,10,false);
            Bar(q-Y*.11f,q-Y*.126f,r*.99f,umberM,10);
            Bar(q-Y*.123f,q-Y*.362f,.009f,bronze,6);
            Drum(q-Y*.333f,q-Y*.375f,.015f,.039f,goldM,8);
            Drum(q-Y*.375f,q-Y*.409f,.039f,.011f,bronze,8);
        }
    }
    static readonly Color jadeSound=H("359288");
 }
}
