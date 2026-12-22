using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UdonSharpEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string readerName="Ridge • Reading cabinet";
    static readonly string[] readWords={"kele ne ti","veda","seyo","biyo","wepi","nepi poku"};
    // Lettersea rib and floating vowel paths. Origin at lower left, nine units per cap.
    static readonly Dictionary<char,string> readLines=new Dictionary<char,string>{
        {'k',"04 46 83 40 43/04 01"},{'l',"06 23 63 86/43 40 70"},
        {'n',"06 43 86/43 20/43 60"},{'t',"06 02 40 62 24/62 86"},
        {'v',"06 20 43 60 86/43 46"},{'d',"06 23 63 86 80 51"},
        {'s',"03 46 83/46 40 11"},{'y',"03 46 83 80/46 40 11"},
        {'b',"04 40 84 46 04/40 44"},{'w',"06 03 42 83 86/42 20"},
        {'p',"06 43 86 83 40 03"},{'a',"28 68"},{'e',"18 48 69"},
        {'i',"39 58"},{'o',"18 39 68"},{'u',"29 48 69"}
    };
    static readonly string[] readPict={
        "15 25 36 55 65 74 82 12 15/38 58 56/31 40 51",
        "11 17 87 81/42 46/52 56/35 05 16/65 95 86",
        "21 71 62 65 76 57 37 16 26 35 32 21/35 65/32 62/37 38 58 57",
        "15 75 73 62 52 32 22 13 15/75 95 94 83 73/01 91",
        "27 77 65 62 71 21 32 35 27/35 65/34 64/33 63",
        "40 44 55 67 88 85 64 44/43 24 15 06 36 45 43"
    };
    static readonly string[] readFoil={"06 17/86 97","04 15 04 13/83 94 85","43 54","37 48/57 68","63 83 92 90","45 76"};
    static Transform ReadJoint(Transform target,string name,Vector3 at){
        var t=new GameObject(name).transform;t.SetParent(target,false);t.localPosition=at;return t;
    }
    Material readPaint;
    Transform ReadMesh(Transform t,string id,Vector3 offset){
        var mesh=WorksMesh("Ridge Lexicon "+id);
        var go=Mount(t,mesh,readPaint,offset);
        go.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        return go.transform;
    }
    void ReadPath(string mark,Vector3 p,float size,float radius,Color col,float cx,float cy){
        foreach(string line in mark.Split('/')){
            var previous=p;bool first=true;
            foreach(string tuple in line.Split(' ')){
                var a=p+P(tuple[0]-'0'-cx,tuple[1]-'0'-cy,0)*size;
                if(!first&&(a-previous).sqrMagnitude>1e-7f)Bar(previous,a,radius,col,6);
                first=false;previous=a;
            }
        }
    }
    void ReadWord(int n,Vector3 origin){
        string word=readWords[n];
        float scale=word.Length>5?.161f:.263f;
        float cursor=0;
        foreach(var c in word)cursor+=c==' '?.37f:.585f;
        cursor=.585f-cursor*.5f;
        for(int j=0;j<word.Length;j++){
            if(word[j]==' '){cursor+=.37f;continue;}
            var p=origin+X*cursor*scale;
            ReadPath(readLines[word[j]],p,scale/9,.047f*scale,paperD,4,4.5f);
            ReadPath(readLines[word[++j]],p,scale/9,.046f*scale,gilt,4,4.5f);
            cursor+=1.17f;
        }
    }
    [MenuItem("Tools/Nightjar/Fit reading cabinet")]
    public static void FitReader(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=SceneFile||Application.isPlaying)throw new Exception("Open Keelhouse in edit mode");
        var all=s.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Transform>(true)).ToArray();
        var shelf=all.Single(t=>t.name=="Ridge Stone drawers");
        var lampShelf=all.Single(t=>t.name=="Ridge Drawers under glass lamps");
        var anchor=Registry(1,-.433f,0,0);
        var solid=shelf.GetComponent<MeshCollider>();
        Physics.SyncTransforms();
        foreach(float x in new[]{-.98f,.98f}){
            var p=anchor+Z*x-X*.24f+Y*1.69f;
            if(!solid||!solid.Raycast(new Ray(p+Y*.6f,-Y),out var hit,.68f)||Abs(hit.point.y-p.y)>.015f)
                throw new Exception("Check support "+p);
        }
        var old=all.SingleOrDefault(t=>t.name==readerName);
        if(old)UnityEngine.Object.DestroyImmediate(old.gameObject);
        var k=new Keelhouse();
        k.readPaint=lampShelf.GetComponent<MeshRenderer>().sharedMaterial;
        var seat=ReadJoint(shelf.parent,readerName,Vector3.zero);
        seat.position=anchor;seat.rotation=Quaternion.Euler(0,-90,0);
        k.ReadCabinet(seat);
        var lod=seat.gameObject.AddComponent<LODGroup>();
        lod.SetLODs(new[]{new LOD(.024f,seat.GetComponentsInChildren<Renderer>())});lod.RecalculateBounds();
        EditorSceneManager.MarkSceneDirty(s);
    }
    void ReadCabinet(Transform seat){
        var centre=P(0,2.28f,.185f);
        var drive=ReadJoint(seat,"Arbor",centre);
        var reader=UdonSharpUndo.AddComponent<KeelReader>(seat.gameObject);
        reader.shaft=drive;reader.parts=new Transform[12];
        var snd=seat.gameObject.AddComponent<AudioSource>();
        snd.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(LanternDir+"/Hide.wav");
        snd.playOnAwake=false;snd.loop=false;snd.volume=.17f;snd.spatialBlend=1;
        snd.minDistance=1;snd.maxDistance=6;snd.rolloffMode=AudioRolloffMode.Linear;
        reader.pawl=snd;
        var tip=ReadJoint(seat,"Detent",P(0,1.541f,-.292f));
        Drum(Y*.049f,-Y*.022f,.038f,.004f,gilt,8);
        Bar(Y*.037f,Y*.057f,.046f,ox,10);
        reader.pointer=ReadMesh(tip,"Cursor",P(-.845f,.021f,0));
        // The machine clamps around the existing bronze cap. The stone tray below still opens.
        Block(P(0,1.735f,.31f),2.28f,.094f,.694f,darkD);
        Block(P(0,1.592f,-.154f),2.15f,.071f,.244f,bronze);
        Block(P(0,1.397f,-.159f),2.12f,.317f,.078f,darkD);
        Bar(P(-1.08f,1.586f,-.27f),P(1.08f,1.586f,-.27f),.017f,gilt);
        foreach(int s in sides){
            var pin=centre+X*s*1.072f;
            foreach(int d in sides)Beam(pin,P(1.072f*s,1.75f,.282f+d*.257f),.095f,.104f,patinaD);
            Bar(pin-X*.022f*s,pin+X*.08f*s,.109f,bronze,20);
            Bar(pin+X*.079f*s,pin+X*.097f*s,.063f,gilt,16);
            Beam(P(s*1.03f,1.264f,-.156f),P(s*1.03f,1.735f,-.156f),.056f,.06f,bronze);
            Beam(P(s*1.03f,1.732f,-.17f),P(s*1.03f,1.732f,.21f),.054f,.063f,gilt);
        }
        Bar(centre-X*1.18f,centre+X*1.18f,.038f,gun,16);
        
        for(int i=0;i<6;i++){
            float x=(i-2.5f)*.338f;
            var key=ReadJoint(seat,"Tab "+i,P(x,1.395f,-.237f));
            int first=verts.Count;Block(Vector3.zero,.312f,.267f,.088f,bronze);
            Block(-Z*.047f,.289f,.247f,.021f,i%2==0?inkD:patinaD);
            ReadPath(readPict[i],-Z*.063f,.022f,.0086f,cream,4.5f,4);
            ReadPath(readFoil[i],-Z*.066f,.022f,.0085f,gilt,4.5f,4);
            for(int j=first;j<verts.Count;j++)verts[j]+=key.localPosition;
            var box=key.gameObject.AddComponent<BoxCollider>();
            box.isTrigger=true;box.size=P(.319f,.274f,.155f);
            var control=UdonSharpUndo.AddComponent<KeelReaderKey>(key.gameObject);
            control.reader=reader;control.index=i;
            UdonSharpEditorUtility.CopyProxyToUdon(control);
            var u=UdonSharpEditorUtility.GetBackingUdonBehaviour(control);
            u.interactText="use";u.proximity=3.1f;EditorUtility.SetDirty(u);
        }
        ReadMesh(seat,"Frame",Vector3.zero);
        // Permanently keyed, with two outer cheeks and a central wheel.
        foreach(float x in new[]{-1.014f,0,1.014f}){
            Bar(X*(x-.016f),X*(x+.016f),.434f,bronze,36);
            for(int j=0;j<24;j++){
                var r=Y*Cos(j*PI/12)+Z*Sin(j*PI/12);
                Bar(X*(x-.018f)+r*.43f,X*(x+.018f)+r*.43f,.014f,gilt,6);
            }
        }
        for(int i=0;i<6;i++){
            int start=verts.Count;
            Quaternion q=Quaternion.AngleAxis(-60*i,X);
            foreach(int s in sides){
                var a=X*.505f*s-Z*.37f;
                Block(a+Z*.023f,.983f,.42f,.046f,s==1?darkD:inkD);
                foreach(int j in sides){
                    var b=a+Y*.186f*j-Z*.006f;
                    Bar(b-X*.456f,b+X*.456f,.006f,bronze,6);
                    foreach(int t in sides)Bar(b+X*.448f*t,b+X*.448f*t-Z*.01f,.014f,gilt,8);
                }
            }
            ReadWord(i,P(-.505f,0,-.383f));
            for(int j=start;j<verts.Count;j++){verts[j]=q*verts[j];normals[j]=q*normals[j];}
        }
        var body=ReadMesh(drive,"Twin cylinders",Vector3.zero);
        for(int i=0;i<6;i++){
            Quaternion q=Quaternion.AngleAxis(-60*i,X);
            var face=ReadJoint(drive,"Picture "+i,q*P(.505f,0,-.37f));
            face.localRotation=q;ReadRelief(reader,face,i);
        }
        ReadCombine(body);
        drive.localRotation=Quaternion.AngleAxis(-16,X);
        UdonSharpEditorUtility.CopyProxyToUdon(reader);
        EditorUtility.SetDirty(UdonSharpEditorUtility.GetBackingUdonBehaviour(reader));
    }
    void ReadCombine(Transform body){
        // All six nonmoving backdrops share the drum draw. No intermediate scene assets.
        var mesh=body.GetComponent<MeshFilter>().sharedMesh;
        var v=new List<Vector3>(mesh.vertices);
        var n=new List<Vector3>(mesh.normals);
        var c=new List<Color32>(mesh.colors32);
        var idx=new List<int>(mesh.triangles);
        foreach(var b in readBackground){
            int start=v.Count;
            foreach(var p in b.vertices)v.Add(p);
            n.AddRange(b.normals);c.AddRange(b.colors32);
            foreach(int j in b.triangles)idx.Add(start+j);
            UnityEngine.Object.DestroyImmediate(b);
        }
        mesh.Clear();mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetColors(c);mesh.SetTriangles(idx,0);EditorUtility.SetDirty(mesh);
    }
    readonly List<Mesh> readBackground=new List<Mesh>();
    void ReadRelief(KeelReader reader,Transform face,int i){
        void Moving(int j,Vector3 at){
            reader.parts[i*2+j]=ReadMesh(face,"Mechanism "+i+" "+j,at);
        }
        void Outline(Vector3 p,float radius,float w,Color c,int count=18){
            Vector3 Point(int n)=>p+radius*(X*Cos(2*PI*n/count)+Y*Sin(2*PI*n/count));
            for(int j=0;j<count;j++)Bar(Point(j),Point(j+1),w,c,6);
        }
        void Leaf(Vector3 stem,Vector3 end,Color c){
            var half=Vector3.Lerp(stem,end,.58f);
            Drum(stem,half,.004f,.029f,c,7);Drum(half,end,.029f,.002f,c,7);
        }
        if(i==0){
            // Bell yoke and clapper. The cage on the two guides answers the strike.
            Drum(-Y*.028f,-Y*.067f,.019f,.078f,gilt,16);
            Drum(-Y*.067f,-Y*.153f,.078f,.095f,bronze,16);
            Drum(-Y*.153f,-Y*.19f,.095f,.129f,gilt,16);
            Bar(-Y*.19f,-Y*.204f,.132f,bronze,16);
            Bar(-Y*.206f,-Y*.239f,.027f,gilt);
            Bar(Vector3.zero,-Y*.038f,.016f,gun);
            Moving(0,P(-.213f,.113f,-.129f));
            Block(Vector3.zero,.194f,.136f,.054f,ox);
            Block(-Z*.033f+Y*.012f,.156f,.073f,.018f,cream);
            for(int s=-1;s<=1;s++)Block(X*.043f*s-Z*.046f+Y*.01f,.01f,.081f,.01f,patinaD);
            foreach(int s in sides)Block(Y*.065f*s,.224f,.014f,.07f,gilt);
            Moving(1,P(.163f,-.088f,-.048f));
            foreach(int s in sides){
                var post=X*(.163f+s*.121f)-Z*.03f;
                Bar(post-Y*.167f,post+Y*.167f,.011f,bronze);
                Block(Y*.164f*s+X*.169f,.296f,.019f,.035f,gilt);
            }
            Bar(P(-.213f,.113f,0),P(-.213f,.113f,-.153f),.019f,gilt);
        }else if(i==1){
            foreach(int s in sides){
                Block(Vector3.zero,.19f,.277f,.042f,patinaD);
                Block(Y*.047f-Z*.022f,.143f,.117f,.018f,inkD);
                foreach(int d in sides){
                    var a=X*(.068f*d)-Z*.037f;
                    Bar(a-Y*.013f,a+Y*.103f,.007f,gilt);
                    Bar(a+Y*.043f,X*(.038f*d)+Y*.081f-Z*.037f,.005f,pearl);
                }
                var tip=X*s*.054f-Y*.067f-Z*.036f;
                foreach(int d in sides)Bar(tip,tip-X*s*.091f+Y*d*.035f,.009f,cream);
                Moving(s<0?0:1,X*.096f*s-Z*.041f);
            }
            Block(-Z*.006f,.763f,.295f,.017f,inkLay);
            foreach(int s in sides){
                Block(Y*.149f*s-Z*.021f,.787f,.022f,.062f,gilt);
                Block(X*.38f*s-Z*.017f,.033f,.301f,.044f,bronze);
            }
            for(int j=0;j<5;j++)Block(X*(j-2)*.045f-Y*.115f-Z*.019f,.031f,.041f,.01f,cream);
        }else if(i==2){
            foreach(int s in sides){
                Block(-X*.062f*s,.12f,.184f,.022f,patinaD);
                foreach(int d in sides)Block(-X*.062f*s+Y*.069f*d-Z*.016f,.104f,.013f,.013f,gilt);
                Bar(-Y*.109f,Y*.109f,.012f,bronze);
                Moving(s<0?0:1,X*.123f*s-Z*.084f);
            }
            var centre=-Z*.038f;
            Bar(centre-Y*.102f,centre+Y*.099f,.041f,H("FFF3A0"),16);
            foreach(int s in sides){
                var b=centre+Y*s*.102f;
                Block(b,.284f,.021f,.12f,gilt);
                Block(b+Y*s*.024f,.192f,.033f,.082f,bronze);
                for(int j=-1;j<=1;j++){
                    var r=P(.228f*s,j*.055f,-.011f);
                    Bar(r,r+P(.084f*s,j*.041f,0),.008f,gilt);
                }
            }
            Outline(centre+Y*.147f,.028f,.007f,bronze,12);
        }else if(i==3){
            var pot=P(-.155f,.016f,0);
            Drum(pot-Y*.066f,pot,.062f,.097f,glaze,14);
            Drum(pot,pot+Y*.052f,.097f,.068f,glaze,14);
            Bar(pot+Y*.052f,pot+Y*.066f,.079f,cream,14);
            Bar(pot+Y*.066f,pot+Y*.085f,.017f,gilt);
            Outline(pot-X*.094f,.046f,.011f,cream,12);
            Drum(pot+X*.065f-Y*.026f,Vector3.zero,.034f,.013f,gilt,12);
            Moving(0,P(.092f,.062f,-.101f));
            Drum(Vector3.zero,-Y*.149f,.009f,.006f,H("F5B44E"),8);
            Moving(1,P(.092f,.062f,-.101f));
            reader.parts[2*i+1].localScale=P(1,.001f,1);
            var cup=P(.092f,-.139f,-.094f);
            Drum(cup,cup+Y*.072f,.054f,.083f,cream,16);
            Bar(cup+Y*.069f,cup+Y*.077f,.087f,gilt,16);
            Outline(cup+X*.079f+Y*.038f,.03f,.008f,cream,14);
            Block(cup-Y*.011f,.258f,.019f,.127f,patinaD);
            Bar(P(.092f,.062f,0),P(.092f,.062f,-.101f),.013f,bronze);
        }else if(i==4){
            for(int j=0;j<2;j++){
                float radius=j==0?.135f:.0675f;
                Outline(Vector3.zero,radius,.012f,j==0?gilt:patinaD,24);
                for(int k=0;k<6;k++){
                    var spoke=Rad(k*PI/3);spoke.y=spoke.z;spoke.z=0;
                    Bar(Vector3.zero,spoke*radius,.007f,k==0?cream:bronze);
                }
                Bar(Z*.043f,-Z*.024f,.021f,ox);
                Moving(j,P(j==0?-.125f:.125f,0,-.042f));
            }
            foreach(int s in sides){
                var normal=P(.81f,.58643f*s,0);
                var a=P(-.125f,0,-.042f+.006f*s)+normal*.135f;
                var b=P(.125f,0,-.042f+.006f*s)-normal*.0675f;
                Bar(a,b,.005f,paperD,6);
                Bar(P(.3f,s*.105f,-.028f),P(.3f,s*.126f,-.028f),.054f,bronze,10);
            }
            for(int j=-6;j<=6;j++){
                var a=P(.3f,j*.016f,-.028f);
                Bar(a-Y*.007f,a+Y*.007f,.039f,(j+6)%3==0?ox:(j+6)%3==1?cream:glaze,9);
            }
            Bar(P(.3f,.04f,-.07f),P(.126f,.066f,-.046f),.005f,cream,6);
        }else{
            Block(X*.167f,.344f,.027f,.057f,gilt);
            Block(X*.168f+Y*.022f,.247f,.017f,.04f,bronze);
            Moving(0,P(-.17f,-.024f,-.094f));
            Bar(Vector3.zero,Y*.179f,.009f,glaze);
            Leaf(Y*.071f,P(-.119f,.136f,0),glaze);
            Leaf(Y*.095f,P(.088f,.194f,0),H("B9D655"));
            Moving(1,P(0,-.064f,-.031f));reader.parts[2*i+1].localScale=P(1,.08f,1);
            Block(P(0,-.094f,-.075f),.357f,.115f,.07f,ox);
            foreach(int s in sides)Block(P(.142f*s,-.094f,-.117f),.024f,.112f,.014f,gilt);
            Bar(P(0,-.094f,-.109f),P(0,-.094f,-.129f),.028f,cream,10);
            Block(P(0,-.154f,-.071f),.389f,.018f,.122f,bronze);
        }
        var background=new Mesh();
        for(int k=0;k<verts.Count;k++){
            verts[k]=face.localPosition+face.localRotation*verts[k];
            normals[k]=face.localRotation*normals[k];
        }
        background.SetVertices(verts);background.SetNormals(normals);background.SetColors(colors);background.SetTriangles(indices,0);
        readBackground.Add(background);
        verts.Clear();normals.Clear();colors.Clear();indices.Clear();
    }
 }
}


