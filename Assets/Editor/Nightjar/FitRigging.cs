using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UdonSharpEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string rigMark="Rigging • ";
    static Transform RigRoot(Transform parent,string title,Vector3 local){
        var t=new GameObject(rigMark+title).transform;
        t.SetParent(parent,false);t.localPosition=local;return t;
    }
    Transform RigPart(Transform parent,string title,Material m,Vector3 local){
        Mesh mesh=WorksMesh(rigMark+title);
        var obj=Mount(parent,mesh,m,local,false);
        obj.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        return obj.transform;
    }
    [MenuItem("Tools/Nightjar/Fit rigging")]
    public static void FitRigging(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=SceneFile||Application.isPlaying)throw new Exception("Open "+SceneFile+" in edit mode");
        var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        Transform One(string n)=>all.Single(t=>t.name==n);
        var chart=One("Draft Chart bench").GetComponent<MeshFilter>();
        var pair=One("Slings First pair").parent;
        var weight=One("Splice Deadweight").parent;
        var pins=One("Slings Darning pins");
        if(pair.name!="Tension pair"||weight.name!="Deadweight"||weight.parent.name!="Lead"||
            Vector3.Distance(pair.position,P(417.5f,165.14f,-1491))>.01f||
            Vector3.Distance(weight.localPosition,-1.31f*Y)>.01f)throw new Exception("Moved machinery");
        var k=new Keelhouse();
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(AssetDatabase.GUIDToAssetPath("c44d41d81f08788b344c5be8fa24f7c0"));
        if(!source||!source.isReadable||source.subMeshCount!=1||
           (chart.sharedMesh!=source&&chart.sharedMesh.name!=rigMark+"Bench"))throw new Exception("Inspect revised chart bench");
        var trimmed=k.RigBench(source);
        foreach(var t in all.Where(t=>t.name.StartsWith(rigMark)&&(!t.parent||!t.parent.name.StartsWith(rigMark))).ToArray())
            UnityEngine.Object.DestroyImmediate(t.gameObject);
        chart.sharedMesh=trimmed;EditorUtility.SetDirty(chart);
        var hub=RigRoot(chart.transform,"Register",Loggia(0,2.37f,1.092f));
        var u=UdonSharpUndo.AddComponent<KeelRigging>(hub.gameObject);
        k.RigChart(hub,chart.GetComponent<Renderer>().sharedMaterial,u);
        k.RigLoom(pins,pair,u);
        k.RigCatch(weight,One("Splice Deadweight").GetComponent<Renderer>().sharedMaterial);
        UdonSharpEditorUtility.CopyProxyToUdon(u);
        EditorUtility.SetDirty(UdonSharpEditorUtility.GetBackingUdonBehaviour(u));
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Fitted three chart pens, pin shuttle and catch. Scene left open.");
    }
    Mesh RigBench(Mesh src){
        // Keep the edited Lettersea surface. Remove only the drum and lever islands above each plinth.
        var v=src.vertices;var tri=src.triangles;var kept=new List<int>();var removed=new int[3];
        Vector3 centre=Loggia(0,2.37f,1.092f);
        for(int j=0;j<tri.Length;j+=3){
            var p=(v[tri[j]]+v[tri[j+1]]+v[tri[j+2]])/3-centre;
            int n=RoundToInt(p.x/2.08f);p.x-=n*2.08f;
            if(Abs(n)<=1&&p.y>.008f&&p.y<.98f&&p.x>-.4f&&p.x<.65f&&Abs(p.z)<.46f&&(p.z>-.423f||p.x>.39f)){
                removed[n+1]++;continue;
            }
            kept.Add(tri[j]);kept.Add(tri[j+1]);kept.Add(tri[j+2]);
        }
        if(removed.Min()<350||removed.Max()-removed.Min()>30)throw new Exception("Check chart cuts "+string.Join(",",removed));
        var copy=UnityEngine.Object.Instantiate(src);copy.name=rigMark+"Bench";copy.SetTriangles(kept,0);
        var file=WorksDir+"/"+copy.name+".asset";
        var prior=AssetDatabase.LoadAssetAtPath<Mesh>(file);
        if(!prior){AssetDatabase.CreateAsset(copy,file);return copy;}
        EditorUtility.CopySerialized(copy,prior);UnityEngine.Object.DestroyImmediate(copy);EditorUtility.SetDirty(prior);return prior;
    }
    void RigChart(Transform hub,Material m,KeelRigging u){
        // One paper revolution per full KeelBreath trim cycle. Sample once at build time.
        const int steps=528;
        u.marks=new float[3*(steps+1)];u.rolls=new Transform[3];u.pens=new Transform[3];
        for(int i=0;i<3;i++){
            var pivot=RigRoot(hub,"Gauge "+i,X*((i-1)*2.08f));
            Color dye=i==0?glaze:i==1?ox:indigo;
            int start=i*(steps+1);
            for(int j=0;j<steps;j++){
                float t=j*.25f,turn=t*(2*PI/132);
                float age=Repeat(t-.42f*i,132);if(age>=76)age-=76;
                float f=Clamp01(age/13.5f);
                float power=4*f*(1-f);
                float shake=Sin(4*PI*f+i)*.112f+.039f*Sin(18*PI*f+i);
                u.marks[start+j]=.394f+.055f*Sin(turn*17+i)+.027f*Cos(turn*31+i)+
                    power*shake+.056f*Exp(-Max(0,age-13.5f)*1.36f)*Sin(8*Max(0,age-13.5f));
            }
            u.marks[start+steps]=u.marks[start];
            Bar(Y*.035f,Y*.797f,.339f,cream,64);
            Bar(Y*.793f,Y*.859f,.362f,bronze,40);
            Bar(Y*.858f,Y*.874f,.351f,gilt,40);
            for(int j=0;j<=10;j++){
                var c=Y*(.101f+j*.06f);
                Drum(c-Y*.0018f,c+Y*.0018f,.341f,.341f,stone,64,false);
            }
            for(int j=0;j<40;j++){
                var a=Rad(j*PI/20);
                Bar(a*.342f+Y*.051f,a*.342f+Y*.782f,.002f,tide,4);
                if(j%5==0)Bar(a*.351f+Y*.825f,a*.369f+Y*.825f,.013f,dye,6);
            }
            Vector3 Ink(int k)=>Rad(-PI*.5f+2*PI*k/steps)*.346f+Y*u.marks[start+k];
            var e=Y*.0055f;
            for(int j=0;j<steps;j++)Face(Ink(j)-e,Ink(j)+e,Ink(j+1)+e,Ink(j+1)-e,dye);
            u.rolls[i]=RigPart(pivot,"Paper "+i,m,Vector3.zero);
            var post=X*.56f;
            Bar(Vector3.zero,Y*.038f,.386f,brass,40);Bar(Y*.867f,Y*.942f,.077f,gun);
            Bar(post,post+Y*.88f,.034f,brass,16);
            foreach(float h in new[]{0,.79f})Drum(post+Y*h,post+Y*(h+.087f),.08f,.054f,bronze);
            RigPart(pivot,"Spindle "+i,m,Vector3.zero);
            var elbow=post-Z*.431f;var point=-Z*.346f;
            Bar(post-Y*.047f,post+Y*.047f,.058f,gun,16);
            foreach(int s in sides)Bar(post+Y*.036f*s,post+Y*.043f*s,.062f,gilt,16);
            Beam(post,elbow,.035f,.047f,bronze);
            Bar(elbow-Y*.032f,elbow+Y*.039f,.036f,dye,12);
            var ferrule=Vector3.Lerp(elbow,point,.88f);
            Drum(elbow,ferrule,.021f,.011f,gun,10);
            Drum(ferrule,point,.018f,.002f,gilt,10);
            Bar(elbow+X*.011f,elbow+X*.105f,.026f,dye,12);
            u.pens[i]=RigPart(pivot,"Quill "+i,m,Y*u.marks[start]);
        }
    }
    void RigLoom(Transform pins,Transform pair,KeelRigging u){
        // A connecting rod reaches from the first bob to a shuttle guided by the lowest pin.
        var m=pins.GetComponent<Renderer>().sharedMaterial;
        var eye=PinM(0,-1,.551f);
        var rootR=RigRoot(pins,"Throat",pins.InverseTransformPoint(eye));
        var wrist=P(.25f,-5.61f,3.8f);
        var a=pair.position+wrist;
        var basePoint=P(a.x,eye.y+.17f,a.z);
        var axis=(eye+Y*.17f-basePoint).normalized;
        var side=Vector3.Cross(Y,axis);
        float length=2.48f,h=basePoint.y-a.y;
        if(Abs(h-2.46f)>=length)throw new Exception("Dead centre on return stroke");
        var b=basePoint+axis*Sqrt(length*length-h*h);
        var feed=PinM(1,-1,.551f);
        u.wrist=wrist;u.track=axis;u.railHeight=basePoint.y;u.rodLength=length;u.pair=pair;u.lead=feed;
        foreach(int s in sides){
            Vector3 q=side*(s*.34f);
            var tail=basePoint-eye+axis*.67f+q-Y*.09f;
            var nose=q+Y*.08f;
            Bar(tail,nose,.061f,gun,10);
            Bar(nose,nose-axis*.19f,.112f,bronze,12);
            Bar(tail,tail+axis*.14f,.094f,gilt,10);
            Beam(nose-Y*.25f,tail,.087f,.102f,bronze);
        }
        var end=basePoint-eye+axis*.67f-Y*.09f;
        Bar(end-side*.4f,end+side*.4f,.083f,gun);
        RigPart(rootR,"Race",m,Vector3.zero);
        var pivot=RigRoot(pair,"Lug",wrist);
        Bar(P(-.25f,0,-.61f),Vector3.zero,.194f,bronze,12);
        Bar(-side*.32f,side*.32f,.114f,gun,12);
        foreach(int s in sides)Bar(side*.28f*s,side*.35f*s,.146f,gilt,12);
        RigPart(pivot,"Clevis",m,Vector3.zero);
        foreach(int s in sides){
            var edge=X*(.182f*s);
            Beam(edge,edge+Z*length,.066f,.14f,bronze);
            foreach(float z in new[]{0,length}){
                var pin=edge+Z*z;
                Bar(pin-X*.052f,pin+X*.052f,.172f,gun,16);
                Bar(pin+X*.052f*s,pin+X*.075f*s,.101f,gilt,12);
            }
        }
        for(int j=1;j<=4;j++){
            var p=Z*(length*j/5);
            Bar(p-X*.22f,p+X*.22f,.043f,gilt,8);
        }
        u.rod=RigPart(rootR,"Pull rod",m,a-eye);
        u.rod.rotation=Quaternion.LookRotation(b-a);
        Bar(-side*.382f,side*.382f,.084f,gun,12);
        foreach(int s in sides){
            var q=side*(s*.34f)-Y*.09f;
            Bar(q-axis*.226f,q+axis*.226f,.124f,bronze,14);
            foreach(int d in sides)Bar(q+axis*.171f*d,q+axis*.202f*d,.133f,gilt,12);
        }
        Drum(-axis*.21f,axis*.37f,.145f,.051f,ox,14);
        Bar(Vector3.zero,axis*.444f,.059f,gilt,12);
        u.shoe=RigPart(rootR,"Shuttle",m,b-eye);
        Bar(Vector3.zero,Z,.069f,goldM);
        u.thread=RigPart(rootR,"Live flax",m,b-eye);
        u.thread.rotation=Quaternion.LookRotation(feed-b);
        u.thread.localScale=P(1,1,(feed-b).magnitude);
    }
    void RigCatch(Transform weight,Material m){
        // The original iron counterweight rides the short fall. A brass arm carries
        // an enamel fish out of a slatted well when the three hanks take up.
        var centre=X*.359f;
        Bar(Y*.122f,Y*.122f+centre,.024f,gilt,10);
        Bar(centre+Y*.116f,centre+Y*.216f,.019f,bronze);
        Bar(centre+Y*.086f,centre+Y*.14f,.031f,inkLay);
        var fish=centre+Y*.154f;
        var heights=new[]{-.126f,-.071f,-.032f,.046f,.102f,.154f,.182f};
        var widths=new[]{.099f,.037f,.031f,.106f,.115f,.075f,.026f};
        Vector3 Skin(int i,int j,float add=0){
            float a=j*PI/8;
            return fish+Y*heights[i]+(X*Cos(a)+Z*.55f*Sin(a))*(widths[i]+add);
        }
        for(int i=0;i<6;i++)for(int j=0;j<16;j++){
            var c=i==0?madderL:i==1?gilt:i==4?clothLay:i==5?madderL:Cos((j+.5f)*PI/8)>.32f?blueL:glaze;
            Face(Skin(i,j),Skin(i+1,j),Skin(i+1,j+1),Skin(i,j+1),c);
            if(i==0||i==5){
                int k=i==0?0:6;
                var v=fish+Y*heights[k];
                if(i==0)Face(v,Skin(k,j),Skin(k,j+1),v,bronze);
                else Face(v,Skin(k,j+1),Skin(k,j),v,gilt);
            }
        }
        for(int j=0;j<16;j++)Bar(Skin(4,j,.003f),Skin(4,j+1,.003f),.005f,gilt,6);
        foreach(int s in sides){
            var eye=fish+Y*.132f+X*.025f;
            Bar(eye+Z*.041f*s,eye+Z*.058f*s,.022f,cream,12);
            Bar(eye+Z*.057f*s,eye+Z*.063f*s,.012f,inkLay,12);
            Drum(fish+Y*.073f+Z*.046f*s,fish-Y*.018f+Z*.131f*s,.032f,.008f,madderL,8);
        }
        RigPart(weight,"Flying fish",m,Vector3.zero);
        var well=weight.localPosition+centre;
        Bar(Vector3.zero,Y*.017f,.218f,spruceL,24);
        for(int j=0;j<16;j++){
            var d=Rad(2*PI*j/16);
            if(d.x<-.8f)continue;
            Beam(d*.19f,d*.213f+Y*.403f,.057f,.029f,j%2==0?spruceL:gun);
        }
        foreach(float h in new[]{.058f,.335f,.392f}){
            for(int j=-10;j<10;j++){
                Vector3 Rim(int k)=>Y*h+Rad(k*PI/12)*(.19f+h*.06f);
                Bar(Rim(j),Rim(j+1),.014f,h>.36f?gilt:bronze);
            }
        }
        RigPart(weight.parent,"Creel",m,well);
    }
 }
}


