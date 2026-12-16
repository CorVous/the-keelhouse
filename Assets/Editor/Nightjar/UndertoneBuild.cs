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
namespace Nightjar {
 internal sealed partial class Keelhouse {


    static Vector3 UtToe(float u,float offset=0)=>wetVault+P(-1.27f-8.6f*u,.62f-2.17f*u,28.65f+offset);

    void UtKeeper(){
        var o=wetVault;
        var bench=o+P(0,.62f,21);
        Drum(bench-Y*3.7f,bench,4.93f,4.704f,slate,52);
        for(int i=0;i<36;i++){
            float a=i*PI/18,b=a+.173f;
            var p=bench+P(Cos(a),0,Sin(a))*4.69f;var q=bench+P(Cos(b),0,Sin(b))*4.69f;
            Beam(p-Y*.144f,q-Y*.144f,.49f,.352f,stone);
        }
        // Worn radial paving. Leave a narrow dark mortar joint between cut stones.
        for(int r=0;r<8;r++){
            float a0=r*.553f+.006f,a1=a0+.546f;
            int blocks=6+r*4;
            for(int j=0;j<blocks;j++){
                float a=2*PI*(j+.47f*(r%2))/blocks,b=a+2*PI/blocks-.012f/a1;
                Vector3 F(float t,float l)=>bench+P(Cos(t)*l,.027f+.003f*Sin(4*j+r),Sin(t)*l);
                var color=Shade((j+r)%5==0?bone:stone,.84f+.134f*Cos(7*j+r*12));
                Face(F(a,a0),F(b,a0),F(b,a1),F(a,a1),color);
            }
        }
        var pivot=bench+P(-.29f,0,-1.81f);
        Vector3 B(float t,float rad,float height)=>pivot+P(Sin(t)*rad,height,Cos(t)*rad);
        void Course(float a,float b,float r,float w,float h,float depth,Color tint){
            var p=B(a,r,h);var q=B(b,r,h);
            var v=(q-p).normalized;
            Beam(p-v*.011f,q+v*.011f,w,depth,tint);
        }
        for(int j=0;j<14;j++){
            float a=-.649f+j*.089f,b=a+.088f;
            Course(a,b,3.02f,.71f,.468f,.165f,Shade(cream,.92f+.062f*Sin(7*j)));
            Course(a,b,2.702f,.045f,.51f,.063f,bone);
            Course(a,b,3.31f,.201f,.748f,.577f,Shade(stone,.84f+.13f*Cos(3*j)));
            Course(a,b,3.31f,.222f,1.051f,.063f,cream);
            Course(a,b,3.202f,.019f,.924f,.024f,bronze);
        }
        foreach(float u in new[]{-.56f,-.035f,.498f}){
            Course(u-.054f,u+.054f,3.07f,.581f,.216f,.382f,slate);
            Course(u-.074f,u+.074f,3.07f,.664f,.092f,.128f,stone);
            Course(u-.068f,u+.068f,3.07f,.628f,.354f,.062f,stone);
        }
        var lampPoint=bench+P(2.88f,0,-.08f);
        Drum(lampPoint,lampPoint+Y*.7f,.28f,.207f,stone,12);
        Bar(lampPoint+Y*.701f,lampPoint+Y*.788f,.276f,bronze);
        Drum(lampPoint+Y*.78f,lampPoint+Y*1.04f,.095f,.059f,lamp,14);
        Bar(lampPoint+Y*1.035f,lampPoint+Y*1.09f,.079f,bronze);
        Drum(lampPoint+Y*.027f,lampPoint+Y*.095f,.42f,.382f,slate,16);
        Drum(lampPoint+Y*.585f,lampPoint+Y*.704f,.226f,.352f,stone,16);
        for(int j=0;j<4;j++){
            float a=j*PI*.5f;
            var v=P(Cos(a),0,Sin(a));
            Bar(lampPoint+v*.126f+Y*.769f,lampPoint+v*.078f+Y*1.074f,.011f,gun,6);
        }
        Drum(lampPoint+Y*1.068f,lampPoint+Y*1.17f,.157f,.026f,gun,15);

        var seat=WorksMesh("Undertone listening seat");
        UtReplace("Listening seat",seat);
        var hub=lampPoint;
        Vector3 N(float a)=>X*Cos(a)+Z*Sin(a);
        Vector3 R(float a,float h,float r)=>hub+Y*h+r*N(a);
        void Ring(float y,float radius,float edge,Color col){
            for(int j=0;j<24;j++){
                var p=R(j*PI/12,y,radius);var q=R((j+1)*PI/12,y,radius);
                Beam(p,q,edge,edge,col);
            }
        }
        Ring(.112f,.277f,.027f,bronze);Ring(.56f,.235f,.019f,gilt);
        Ring(.669f,.319f,.021f,gun);Ring(.71f,.337f,.017f,gilt);
        Ring(.803f,.156f,.026f,gun);Ring(1.054f,.126f,.018f,bronze);
        Ring(1.075f,.165f,.021f,gun);
        for(int j=0;j<12;j++){
            float a=j*PI/6;
            var side=N(a+PI/2);
            var outer=R(a,.347f,.259f);
            Beam(R(a,.111f,.276f),R(a,.556f,.232f),.029f,.025f,bronze);
            Drum(outer,outer+N(a)*.016f,.028f,.017f,gilt,8);
            for(int s=-1;s<=1;s+=2){
                Bar(R(a,.842f,.146f),R(a+s*.246f,.945f,.14f),.006f,bronze,5);
                Bar(R(a+s*.246f,.945f,.14f),R(a,1.04f,.123f),.006f,bronze,5);
                Bar(R(a,.567f,.236f),outer+side*s*.052f,.007f,bronze,5);
                Bar(outer+side*s*.052f,R(a,.131f,.269f),.007f,bronze,5);
            }
            Bar(R(a,.721f,.283f),R(a,.768f,.283f),.012f,gilt,6);
        }
        Bar(hub+Y*1.139f,hub+Y*1.216f,.044f,bronze,10);
        for(int j=0;j<16;j++){
            Vector3 Arc(float angle)=>hub+Y*1.288f+.092f*(N(.58f)*Cos(angle)+Y*Sin(angle));
            Bar(Arc(PI*j/8),Arc(PI*(j+1)/8),.012f,gilt,6);
        }
        // The keeper marks five pitches with a ring of small
        // medallions. Each has a brass lip and a stone from the pool beside it.
        for(int j=0;j<5;j++){
            float a=PI*2*j/5+.22f;
            var p=R(a,.033f,.626f);
            Drum(p,p+Y*.022f,.097f,.104f,bronze,16);
            Drum(p+Y*.022f,p+Y*.029f,.084f,.083f,glaze,16);
            Vector3 Stroke(float t)=>p+Y*.034f+N(a+t*PI*(1.16f+j*.49f))*(.009f+t*.059f);
            for(int k=0;k<21;k++)Bar(Stroke(k/21f),Stroke((k+1)/21f),.004f,gilt,5);
        }
        for(int j=0;j<35;j++){
            float a=j*2.39996f+.51f;
            float r=.448f+.032f*((j*17)%22);
            if(r>.501f&&r<.759f&&Cos((a-.22f)*5)>.764f)continue;
            float size=.049f+.047f*(.5f+.5f*Sin(j*7.34f));
            var c=R(a,.023f,r);
            var tone=j%3==0?stone:j%3==1?bone:slate;
            Vector3 Pebble(float t,float f)=>c+size*((.22f+f*.79f)*Y+(.97f-.63f*f*f)*(.047f*Sin(3*t+j)+1)*(N(a)*Cos(t)+N(a+PI/2)*Sin(t)*.65f)+N(a)*.28f*f);
            for(int k=0;k<9;k++){
                float t=k*PI*2/9,w=t+PI*2/9;
                Face(Pebble(t,-.5f),Pebble(t,.36f),Pebble(w,.36f),Pebble(w,-.5f),tone);
                Face(Pebble(t,.36f),Pebble(t,.9f),Pebble(w,.9f),Pebble(w,.36f),tone);
            }
            Drum(c+size*Y*.81f+N(a)*size*.252f,c+size*Y*.99f+N(a)*size*.252f,size*.49f,size*.27f,tone,9);
        }
        var rng=new System.Random(4897);
        float SprigSample()=> (float)rng.NextDouble();
        for(int i=0;i<4;i++){
            var pos=i<2?R(i==0?2.57f:4.81f,.021f,i==0?.99f:.715f):bench+P(i==2?-2.26f:1.8f,.02f,1.39f);
            for(int j=0;j<16;j++){
                var off=N(SprigSample()*2*PI);
                var p=pos+off*(.32f*SprigSample());
                var q=p+Y*(.072f+.196f*SprigSample())+off*.058f;
                Bar(p,q,.003f,H("79864D"),4);
                for(int k=0;k<3;k++){
                    var b=N(k*2.09f+j);
                    var v=Vector3.Lerp(p,q,.17f+k*.164f);
                    var w=v+.061f*b+Y*.037f;var edge=Vector3.Cross(b,Y)*.018f;
                    Face(v,w+edge,w+b*.038f+Y*.02f,w-edge,H(k==0?"537257":"899B54"));
                }
                if(j%3==0)continue;
                for(int k=0;k<5;k++){
                    var dir=N(k*1.2566f+j);
                    Drum(q,q+dir*.025f+Y*(.005f+.023f*SprigSample()),.006f,.014f,H(j%3==1?"F4DBF7":"C884BD"),5);
                }
                Bar(q,q+Y*.018f,.009f,gilt,6);
            }
        }
        var details=Mount(root,WorksMesh("Undertone keepers tokens"),UtFind("Listening seat").GetComponent<MeshRenderer>().sharedMaterial,Vector3.zero);
    }
    void UtSlip(){
        // A rescue slip runs off the last straight course, behind the seated view.
        for(int i=0;i<14;i++){
            float a=i/14f,b=(i+1)/14f;
            var p=UtToe(a);var q=UtToe(b);
            var v=(q-p).normalized;
            Beam(p-v*.006f-Y*.204f,q+v*.006f-Y*.204f,2.54f,.38f,Shade(stone,.81f+.14f*Cos(i*4.47f)));
            foreach(int side in sides){
                var w=Z*side*1.067f;
                Beam(p+w+v*.012f,q+w-v*.012f,.153f,.024f,i%2==0?cream:gun);
                Beam(p+w*.89f+v*.012f,q+w*.89f-v*.012f,.058f,.028f,bronze);
            }
        }
        foreach(float t in new[]{.09f,.49f,.89f}){
            var p=UtToe(t);
            Drum(p-Y*5,p-Y*.21f,.43f,.337f,gun,10);
            Drum(p-Y*.72f,p-Y*.25f,.34f,.713f,stone,10);
        }
        foreach(int side in sides){
            for(int i=0;i<4;i++){
                var p=UtToe((1+4*i)/14f,side*1.204f);
                Bar(p-Y*.23f,p+Y*.74f,.056f,bronze,8);
                Bar(p+Y*.69f,p+Y*.81f,.083f,cream,8);
                if(i<3)Bar(p+Y*.676f,UtToe((5+4*i)/14f,side*1.204f)+Y*.676f,.036f,gun,7);
            }
        }
        Mount(root,WorksMesh("Undertone return"),UtFind("Listening seat").GetComponent<MeshRenderer>().sharedMaterial,Vector3.zero,true);
    }

    Material utStone,utPearl;
    static Material UtCoat(bool stone){
        string path=UtDir+(stone?"/Folded rock.mat":"/Prism.mat");
        var shader=Shader.Find("Nightjar/Undertone");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Undertone shader");
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        var face=AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/Rain Comb/rock_face_03_diff_2k.jpg");
        var growth=AssetDatabase.LoadAssetAtPath<Texture2D>(SlingsDir+"/Growth layers.asset");
        if(!face||!growth)throw new Exception("Missing surface texture");
        mat.shader=shader;mat.SetTexture("_Rock",face);mat.SetTexture("_Growth",growth);
        mat.SetFloat("_Stone",stone?1:0);EditorUtility.SetDirty(mat);return mat;
    }
    void UtShellBatch(string suffix){
        string label="Listening shells "+suffix;
        var m=BlMesh("Undertone "+label);
        UtReplace(label,m,utPearl,shellDistanceBl[m]);
    }
    static void UtReplace(string title,Mesh mesh,Material mat=null,Mesh far=null){
        var t=UtFind(title);
        if(t.position!=Vector3.zero||t.rotation!=Quaternion.identity||t.lossyScale!=Vector3.one)throw new Exception(title+" placement");
        var f=t.GetComponent<MeshFilter>();f.sharedMesh=mesh;
        if(t.TryGetComponent(out MeshCollider col)){col.sharedMesh=null;col.sharedMesh=mesh;}
        if(mat)t.GetComponent<MeshRenderer>().sharedMaterial=mat;
        if(far){PairBl(f,far);t.GetComponent<LODGroup>().RecalculateBounds();}
    }
    static MeshRenderer UtSea()=>GameObject.Find(Root+"/13  Tidal datum").GetComponent<MeshRenderer>();
    static void UtWater(){
        var sea=UtSea();var mats=sea.sharedMaterials;
        if(mats.Length!=2||!mats[1].HasProperty("_ReflCube"))throw new Exception("Missing basin");
        var old=AssetDatabase.LoadAssetAtPath<Material>(UtDir+"/Listening pool.mat");
        if(!old){old=new Material(mats[1]);AssetDatabase.CreateAsset(old,UtDir+"/Listening pool.mat");}
        var cube=AssetDatabase.LoadAssetAtPath<Cubemap>(UtDir+"/Roof well.asset");
        if(!cube){
            cube=new Cubemap(256,TextureFormat.RGBA32,true){name="Roof well",filterMode=FilterMode.Trilinear};
            AssetDatabase.CreateAsset(cube,UtDir+"/Roof well.asset");
        }
        var cam=new GameObject("Inside the well",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
        cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        cam.enabled=false;cam.nearClipPlane=.075f;cam.farClipPlane=230;cam.transform.position=wetVault+P(-.7f,.08f,8);
        bool on=sea.enabled;
        try{sea.enabled=false;if(!cam.RenderToCubemap(cube))throw new Exception("Reflection capture");}
        finally{sea.enabled=on;Object.DestroyImmediate(cam.gameObject);}
        EditorUtility.SetDirty(cube);
        old.SetTexture("_ReflCube",cube);old.SetFloat("_Reflections",1);
        old.SetFloat("_ReflStrength",.97f);old.SetColor("_ReflTint",H("E1EAF4"));
        old.SetFloat("_NormalStr0",.092f);old.SetFloat("_NormalStr1",.075f);
        old.SetFloat("_SpecStrength",.22f);
        EditorUtility.SetDirty(old);mats[1]=old;sea.sharedMaterials=mats;
    }
    [MenuItem("Tools/Nightjar/Build Undertone")]
    static void UtBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=UtScene||!File.Exists(UtOut+"/Sources.tsv"))throw new Exception("Survey the original first");
        var old=GameObject.Find("/"+UtName);
        if(old){
            File.Copy(UtScene,"Library/NightjarReview/Undertone "+DateTime.UtcNow.Ticks+".unity");
            Object.DestroyImmediate(old);
        }
        var k=new Keelhouse{utStone=UtCoat(true),utPearl=UtCoat(false)};
        k.root=new GameObject(UtName).transform;
        k.UtBells();k.UtRockwork();k.UtSlip();k.UtKeeper();
        Physics.SyncTransforms();
        File.WriteAllLines(UtOut+"/Lines.tsv",new[]{"number\tfamily\tblock\twest\teast\ttip\tfall m\tseconds"}.Concat(k.utRig.Select((r,j)=>
            $"{j+1}\t{r.family}\t{r.block:F3}\t{r.a:F3}\t{r.b:F3}\t{r.tip:F3}\t{r.tip.y-WetSea-.036f:F3}\t{Sqrt((r.tip.y-WetSea-.036f)/4.905f):F3}")));
        UtWater();CheckReachModels(s);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Undertone");
        UtCheck();
    }
    [MenuItem("Tools/Nightjar/Check Undertone")]
    static void UtCheck(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=UtScene||!GameObject.Find("/"+UtName))throw new Exception("Open Undertone");
        CheckReachModels(s);Physics.SyncTransforms();
        var report=new List<string>();
        var water=UtSea().sharedMaterials[1];
        report.Add("Water "+water.shader.name+"  "+AssetDatabase.GetAssetPath(water.GetTexture("_ReflCube")));
        var rain=UtFind("Falling water").GetComponent<MeshFilter>().sharedMesh;
        var uv=new List<Vector4>();rain.GetUVs(0,uv);
        var shells=new List<Vector3>();
        foreach(var tag in new[]{"14","28","42","56","end"}){
            var t=UtFind("Listening shells "+tag);var m=t.GetComponent<MeshFilter>().sharedMesh;
            if(t.GetComponent<MeshCollider>().sharedMesh!=m||!m.vertices.All(p=>p.sqrMagnitude<1e9f))throw new Exception("Surface "+tag);
            shells.AddRange(m.vertices);report.Add(tag+"   "+ReachCount(m)+" triangles");
        }
        int count=0,bad=0;
        var seen=new HashSet<float>();
        var xyz=rain.vertices;
        for(int i=0;i<uv.Count;i++){
            var t=uv[i];if(!seen.Add(t.y))continue;
            Vector3 p=xyz[i];float lipY=t.x+WetSea+.036f;
            var nearest=shells.Where(pt=>Abs(pt.y-lipY)<.002f).OrderBy(pt=>(pt-p).sqrMagnitude).First();
            if((nearest-p).magnitude>.131f)throw new Exception("Dry lip "+i);
            if(Physics.RaycastAll(nearest-Y*.12f,-Y,t.x-.18f,~0,QueryTriggerInteraction.Ignore).Any(hit=>hit.collider.transform.root.name==UtName))bad++;
            count++;
        }
        report.Add(count+" drops at shell lips, "+bad+" obstructed by rock");
        int feet=0;
        for(int i=0;i<=41;i++){
            var p=wetVault+Z*(20+i)+Y*4;
            var hit=Physics.RaycastAll(p,-Y,4.61f,~0,QueryTriggerInteraction.Ignore).Where(h=>h.normal.y>.63f).OrderByDescending(h=>h.point.y).ToArray();
            if(hit.Length==0){report.Add("No floor under "+p);continue;}
            if(Physics.CheckCapsule(hit[0].point+Y*.26f,hit[0].point+Y*1.68f,.204f,~0,QueryTriggerInteraction.Ignore))report.Add("Blocked "+p);
            else feet++;
        }
        report.Add(feet+" clear walking samples of 42");
        int steps=0;
        for(int i=0;i<=40;i++)foreach(float lane in new[]{-.63f,0,.63f}){
            var p=UtToe(i/40f,lane);
            var h=Physics.RaycastAll(p+Y*.29f,-Y,.47f,~0,QueryTriggerInteraction.Ignore).Where(v=>v.normal.y>.85f).OrderByDescending(v=>v.point.y).ToArray();
            if(h.Length==0||Physics.CheckCapsule(h[0].point+Y*.27f,h[0].point+Y*1.67f,.21f,~0,QueryTriggerInteraction.Ignore))report.Add("Slip obstruction "+i+" "+lane);
            else steps++;
        }
        report.Add(steps+" clear slip samples of 123");
        File.WriteAllLines(UtOut+"/Survey.txt",report);
        UtPhotos("After");
        HazePhotos("Closer",UtOut,shot=>{
            shot("01 Home stroke",wetVault+P(-11,.02f,28),wetVault+P(0,.26f,28.2f),65);
            shot("02 At the turn",wetVault+P(.21f,2.28f,28.55f),wetVault+P(-4.1f,.016f,28.65f),65);
            shot("03 Five medallions",wetVault+P(1.86f,1.37f,20.71f),wetVault+P(2.88f,.84f,20.99f),59);
        },3);
        if(count!=61||bad>0)throw new Exception("Inspect rain");
    }
    // Swept hollow whorls. The inner skin returns around the mouth with its own rolled lip.
    void UtScroll(int id,int kind,Vector3 origin,float scale,Quaternion pose){
        const int sidesU=32;
        int first=verts.Count,prev=-1;
        int steps=kind==0?25:18;
        for(int h=0;h<=2*steps+2;h++){
            int start=verts.Count;
            float wall=h<=steps?0:h==steps+1?.5f:1;
            float t=Min(1,Min(h,2*steps+2-h)/(float)steps);
            for(int i=0;i<sidesU;i++){
                float a=i*2*PI/sidesU;
                float throat=Pow(t,3),lip=h==steps+1?1:0;
                float ridge=.038f*Cos(2*PI*t*(kind==0?8:6)+.47f*Cos(4*a+id));
                float swell=1+ridge+.069f*Sin(3*a+t*3+id)+.032f*Sin(7*a+t*4)+.052f*lip;
                float fold=throat*(.136f*Sin(3*a+id)+.052f*Sin(7*a+t));
                Vector3 p;
                if(kind==0){
                    float b=8.38f*(t-1)-.57f+fold*.65f;
                    float coil=.067f+.74f*Pow(t,1.94f);
                    float r=(.086f+.419f*t*t+.091f*throat*throat)*swell*(1-wall*.177f);
                    var v=P(Cos(b),Sin(b),0);
                    p=v*(coil+r*Cos(a))+Z*((t-.67f)*.74f+r*Sin(a)*1.2f)+P(-.24f,.054f,0);
                    p+=P(-Sin(b),Cos(b),0)*.055f*lip;
                }else if(kind==1){
                    // Wind-scoop, with a deeply notched lower lip and flared wings.
                    float span=(.19f+.72f*Pow(t,.77f)+.21f*throat*throat)*(1-.131f*wall)*swell;
                    p=P(Cos(a)*span+.42f*(t-.55f),Sin(a)*span*.78f+.41f*Sin(PI*t),
                        .63f-t*1.24f-fold-.073f*lip+throat*(.49f*Cos(2*a)+.21f*Sin(a)));
                    p.z=-p.z;
                    p.y-=.19f;
                }else{
                    // Five twisting folds around the through-bore of the spindle.
                    float r=(.118f+.669f*Pow(Max(0,Sin(t*PI)),1.35f)+.129f*t+.142f*throat*throat);
                    r*=swell*(1-.151f*wall)*(.9f+.154f*Cos(5*a+4*t+id));
                    float twist=.26f*Sin(t*4.2f+id);
                    p=P(Cos(a)*r+twist,1.43f-2.54f*t-.11f*lip+fold,Sin(a)*r*1.17f+.23f*Sin(t*4.7f));
                }
                BlPt(origin+scale*(pose*p),t*4.9f+.136f*Cos(3*a+t*3),scale*.51f,.87f+.12f*lip,.06f+.84f*wall,.5f+.47f*Cos(id*2.1f));
            }
            if(prev>=0)BlBand(prev,start,sidesU,1);prev=start;
        }
        BlBand(prev,first,sidesU,1);
    }
    readonly List<(Vector3 a,Vector3 b,Vector3 block,Vector3 tip,int family)> utRig=new List<(Vector3,Vector3,Vector3,Vector3,int)>();
    void UtVoice(int id,int kind,Vector3 o,float scale,Quaternion pose){
        int start=verts.Count;
        if(kind>=3)LanternV(id,o,scale,pose,kind,out _,out _);
        else UtScroll(id,kind,o,scale,pose);
        var pts=verts.GetRange(start,verts.Count-start);
        var top=pts.OrderByDescending(p=>p.y).First();
        var low=pts.OrderBy(p=>p.y).First();
        var west=pts.OrderByDescending(p=>p.y-.72f*p.x).First();
        var east=pts.OrderByDescending(p=>p.y+.72f*p.x).First();
        var block=(west+east)*.5f;block.y=Min(24.45f,top.y+.68f*scale+.36f);
        if((west-east).magnitude<.28f*scale){west=top;east=top;block=west+Y*.54f;}
        utRig.Add((west,east,block,low,kind));
    }
    void UtBells(){
        var o=wetVault;
        var rng=new System.Random(1031);
        float J(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        int no=0;
        for(int row=0;row<6;row++){
            float z=14-row*11;
            for(int col=-6;col<=6;col++){
                float x=col*6.9f+J(-1.45f,1.45f);
                if(x*x+z*z>2075||row==0&&Abs(col)<2||row==1&&col==0)continue;
                float scale=J(.91f,2.58f);
                var p=o+P(x,J(5.8f,19.5f),z+J(-2.22f,2.22f));
                if(row==0&&Abs(col)==2){scale=2.74f;p.y=col<0?8.5f:10;}
                if(row==1&&Abs(col)==1){scale=2.31f;p.y=7.8f;}
                int family=(row*3+col+10)%5;
                var rot=Quaternion.Euler(J(-32,32),J(-41,41),J(-88,88));
                if(row==0&&col==2)rot=Quaternion.Euler(-4,-31,27);
                if(row==1&&col==1&&family==4)rot=Quaternion.Euler(-21,29,17);
                UtVoice(no,family,p,scale,rot);

                if(++no%14==0)UtShellBatch(no.ToString());
            }
        }
        if(verts.Count>0)UtShellBatch("end");

        if(utRig.Count!=61)throw new Exception("Check array");
        void Truss(Vector3 a,Vector3 b){
            Beam(a,b,.283f,.246f,gun);Beam(a+Y*1.48f,b+Y*1.48f,.26f,.21f,gun);
            int count=CeilToInt(Vector3.Distance(a,b)/2.9f);
            for(int i=0;i<count;i++){
                var p=Vector3.Lerp(a,b,i/(float)count);var q=Vector3.Lerp(a,b,(i+1f)/count);
                Beam(p,q+Y*1.47f,.112f,.116f,iron);Beam(q,p+Y*1.47f,.107f,.11f,iron);
            }
        }
        for(int j=0;j<6;j++){
            var mid=o+P(0,25,14-11*j);
            float w=57*Sqrt(1-Pow((14-11*j)/64f,2));
            Truss(mid-X*w,mid+X*w);
            if(j%2==0)Bar(mid-X*w+Y*2.38f,mid+X*w+Y*2.38f,.44f,metalT,12);
        }
        foreach(int s in sides)foreach(float x in new[]{11,31}){
            var p=o+P(s*x,26.61f,0);
            Truss(p-Z*48,p+Z*36);
            foreach(float z in new[]{-35,-8,23})Bar(p+Z*z,p+Z*z+Y*(x>20?26:33),.177f,gun,9);
        }

        foreach(var rig in utRig){
            var p=rig.block;
            float z=o.z+14-11*Mathf.Round((o.z+14-p.z)/11);
            var high=P(p.x,25,z);var chain=P(p.x,25,p.z);
            if(Abs(chain.z-high.z)>.02f)Beam(high,chain,.128f,.235f,gun);
            Bar(chain,p,.033f,bronze,6);
            Drum(p-Y*.082f,p+Y*.168f,.098f,.131f,gilt,9);
            Bar(p+Y*.168f,p+Y*.284f,.061f,iron,7);
            void Sling(Vector3 q){
                var along=(p-q).normalized;
                Bar(p,q,.029f,iron,6);
                Drum(q-along*.04f,q+along*.093f,.161f,.097f,bronze,10);
                Bar(q+along*.092f,q+along*.141f,.075f,gilt,8);
            }
            Sling(rig.a);if(rig.a!=rig.b)Sling(rig.b);
        }
        var m=WorksMesh("Undertone hanging tackle");
        for(int j=0;j<6;j++){
            var mid=o+P(0,25.68f,14-11*j);
            float span=57*Sqrt(1-Pow((14-11*j)/64f,2));
            Beam(mid-X*span,mid+X*span,.33f,1.44f,gun);
        }
        foreach(int s in sides)foreach(float x in new[]{11,31}){
            var p=o+P(s*x,27.3f,0);Beam(p-Z*48,p+Z*36,.29f,1.55f,iron);
            foreach(float z in new[]{-35,-8,23})Bar(p+Z*z,p+Z*z+Y*(x>20?26:33),.18f,gun,5);
        }
        foreach(var r in utRig){
            var high=P(r.block.x,25,o.z+14-11*Mathf.Round((o.z+14-r.block.z)/11));
            Bar(high,r.block,.055f,bronze,4);Bar(r.block,r.a,.047f,iron,4);
            if(r.b!=r.a)Bar(r.block,r.b,.047f,iron,4);
        }
        var far=WorksMesh("Undertone distant tackle");
        var lines=UtFind("Lines and gantries");
        lines.GetComponent<LODGroup>().GetLODs()[1].renderers.Single().gameObject.name=FarTag;
        UtReplace("Lines and gantries",m,null,far);
        UtRain(utRig.Select(r=>r.tip).ToList());
    }
    void UtRain(List<Vector3> tips){
        // One shared mesh. The animation runs only along lines from a lip to the pool below it.
        var uv1=new List<Vector4>();
        for(int j=0;j<tips.Count;j++){
            var p=tips[j];var q=P(p.x,WetSea+.036f,p.z);
            int start=verts.Count;
            Drum(p-Y*.095f,p+Y*.088f,.039f,.007f,cream,6);
            while(uv1.Count<verts.Count)uv1.Add(new Vector4(p.y-q.y,j*.734f,0,0));
            for(int k=0;k<24;k++){
                var a=P(Cos(k*PI/12),0,Sin(k*PI/12));var b=P(Cos((k+1)*PI/12),0,Sin((k+1)*PI/12));
                int s=verts.Count;
                Face(q+a,q+b,q+b*.938f,q+a*.938f,cream);
                while(uv1.Count<verts.Count){
                    var d=verts[uv1.Count]-q;
                    uv1.Add(new Vector4(p.y-q.y,j*.734f,d.x,d.z));
                }
            }
        }
        var mesh=WorksMesh("Undertone rain");mesh.SetUVs(0,uv1);EditorUtility.SetDirty(mesh);

        UtReplace("Falling water",mesh);
    }

    // Inclined, fractured bedding. Upper bands key into the old ceiling.
    // At the waterline the same beds break into low, angular shelves and talus.
    void UtRockwork(){
        var rand=new System.Random(57322);
        float J(float a,float b)=>Lerp(a,b,(float)rand.NextDouble());
        void Crag(float a,float radius,float floor,float h,float width,float depth,int sidesR,float lean,float value){
            var x=P(-Sin(a),0,Cos(a));var z=P(Cos(a),0,Sin(a));
            var baseP=wetVault+P(55*radius*z.x,floor,61*radius*z.z);
            float phase=J(0,1),tilt=J(-.22f,.22f);
            int levels=h>10?6:4;
            var prev=new Vector3[sidesR];var row=new Vector3[sidesR];
            var shape=new float[sidesR];
            for(int j=0;j<sidesR;j++)shape[j]=J(.77f,1.15f);
            for(int i=0;i<levels;i++){
                float f=i/(levels-1f);
                var axis=baseP+Y*(f*h)+x*(h*lean*f)+z*depth*(.26f*Sin(2*f+phase)+.3f*f);
                float r=(i==0?1.08f:i==levels-1?.49f:i==levels-2?.8f:1)*J(.83f,1.1f);
                for(int j=0;j<sidesR;j++){
                    float ang=phase+j*2*PI/sidesR;
                    float dx=Cos(ang)*shape[j]*width*r;
                    float dz=Sin(ang)*shape[j]*depth*r;
                    row[j]=axis+x*dx+z*dz+Y*(dx*tilt+dz*.22f+J(-.058f,.058f)*h);
                }
                for(int j=0;j<sidesR;j++){
                    int k=(j+1)%sidesR;
                    var tint=new Color(value*J(.82f,1.05f),f,phase,1);
                    if(i>0)Face(prev[j],prev[k],row[k],row[j],tint);
                    if(i==levels-1||i==0){
                        var cap=i>0?axis+Y*.037f*h:axis-Y*.033f*h;
                        var a0=row[j];var b0=row[k];
                        var normal=Vector3.Cross(a0-cap,b0-cap).normalized;
                        if(i==0){var q=a0;a0=b0;b0=q;normal=-normal;}
                        int start=verts.Count;
                        foreach(var p in new[]{cap,a0,b0}){verts.Add(p);normals.Add(normal);colors.Add(tint);indices.Add(start++);}
                    }
                }
                var tmp=prev;prev=row;row=tmp;
            }
        }
        for(int j=0;j<72;j++){
            float a=PI*2*j/72f+J(-.021f,.021f);
            if(Abs(DeltaAngle(a*Rad2Deg,90))<19)continue;
            float lean=.099f*Cos(a*5)+.084f,light=J(.44f,1);
            float buried=.957f+J(-.022f,.045f);
            Crag(a,buried,-4,J(26,43),J(2.8f,5.19f),J(4.4f,7.7f),8,lean,light);
            Crag(a+.023f,buried-.036f,-4,J(7,23),J(1.89f,3.17f),J(3.6f,5.8f),7,lean,light);
            for(int k=0;k<5;k++){
                float b=a+J(-.063f,.063f);
                var pos=wetVault+P(55*.808f*Cos(b),0,61*.808f*Sin(b));
                if(utRig.Any(r=>Vector3.ProjectOnPlane(r.tip-pos,Y).sqrMagnitude<49))continue;
                float span=J(.68f,3.46f);
                Crag(b,J(.803f,.934f),-1.84f,1.98f+J(0,1.68f)*span,span*.93f,span*1.2f,7,lean,.96f*light);
            }
        }
        for(int j=0;j<47;j++){
            float a=j*2*PI/47;
            if(Abs(DeltaAngle(a*Rad2Deg,90))<22)continue;
            var pos=wetVault+P(55*.817f*Cos(a),0,61*.817f*Sin(a));
            if(utRig.Any(r=>Vector3.ProjectOnPlane(r.tip-pos,Y).sqrMagnitude<36))continue;
            Crag(a,.896f,-3,J(4.35f,8.94f),J(3,7.1f),J(4.5f,6.7f),7,.39f,J(.61f,.92f));
            for(int i=0;i<8;i++)Crag(a+J(-.071f,.071f),J(.763f,.854f),-1.82f,J(1.36f,3.93f),J(.42f,1.93f),J(.78f,2.63f),6,.32f,J(.29f,.7f));
        }
        var m=WorksMesh("Undertone schist");
        var go=Mount(root,m,utStone,Vector3.zero,true);
        var f=go.GetComponent<MeshFilter>();
        // Keep the same outline at a distance. Expansion into a single object
        // leaves the roof and central well untouched.
        var low=GsReduce(f.sharedMesh,out _);
        if(low){
            var path=UtDir+"/Shelves.asset";
            var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!old)AssetDatabase.CreateAsset(low,path);
            else{EditorUtility.CopySerialized(low,old);EditorUtility.SetDirty(old);Object.DestroyImmediate(low);low=old;}
            AddDistant(f,low);
        }
    }

 }
}
