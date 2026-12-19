using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string StudioRoot="Shell Studio - after shift";
    const string StudioFolder=SlingsDir+"/AfterShift";
    static readonly Color madderStudio=H("BC493B"), inkStudio=H("193444"), jadeStudio=H("3AA493");

    [MenuItem("Tools/Nightjar/Build Shell Studio")]
    public static void BuildShellStudio(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=SceneFile || SceneManager.sceneCount!=1 || EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Open the working Keelhouse scene in edit mode");
        Physics.SyncTransforms();
        var berth=P(452,141,-1663.6f);
        var tea=LookM(-4,5.34f,.83f);
        var dryer=NurseryM(-5,-14.86f);
        // Verify existing supporting surfaces independently of the selection and any previous build.
        void Support(string name,Vector3 center,float dx,float dz){
            var g=GameObject.Find("/The Menders Loft/Slings "+name);
            var col=g?g.GetComponent<MeshCollider>():null;
            foreach(int i in sides)foreach(int j in sides){
                var p=center+P(dx*i,0,dz*j);
                if(!col || !col.Raycast(new Ray(p+Y*.20f,-Y),out var hit,.26f) || Abs(hit.point.y-p.y)>.008f)
                    throw new InvalidOperationException("Check Slings "+name+" support at "+p);
            }
        }
        Support("Far awning",berth,.54f,1.12f);
        Support("Drafting tables",tea,1.02f,.31f);
        Support("Nursery frames",dryer,1.2f,.39f);
        var old=scene.GetRootGameObjects().SingleOrDefault(o=>o.name==StudioRoot);
        var mat=AssetDatabase.LoadAssetAtPath<Material>(SlingsDir+"/Flax.mat");
        if(!mat || !mat.shader || ShaderUtil.ShaderHasError(mat.shader))throw new Exception("Check Slings Flax");
        if(!AssetDatabase.IsValidFolder(StudioFolder))AssetDatabase.CreateFolder(SlingsDir,"AfterShift");
        var k=new Keelhouse{root=new GameObject(StudioRoot).transform};
        try{
            k.StudioBerth(berth);k.StudioPart("Hem watch",mat,.006f);
            k.StudioTea(tea);k.StudioPart("Two infusions",mat,.012f);
            k.StudioDryer(dryer);k.StudioPart("Preserving day",mat,.007f);
            AssetDatabase.SaveAssets();
        }catch{UnityEngine.Object.DestroyImmediate(k.root.gameObject);throw;}
        if(old)UnityEngine.Object.DestroyImmediate(old);
        EditorSceneManager.MarkSceneDirty(scene);
        Physics.SyncTransforms();
    }

    void StudioPart(string title,Material mat,float threshold){
        if(verts.Count>65000||indices.Count==0)throw new Exception("Shell studio mesh size "+title);
        string path=StudioFolder+"/"+title+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool fresh=!mesh;
        if(fresh)mesh=new Mesh{name=title};else mesh.Clear();
        mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(indices,0);
        if(fresh)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
        var go=new GameObject(title,typeof(MeshFilter),typeof(MeshRenderer),typeof(LODGroup));
        go.transform.SetParent(root,false);
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var r=go.GetComponent<MeshRenderer>();
        r.sharedMaterial=mat;r.shadowCastingMode=ShadowCastingMode.Off;
        r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
        var lod=go.GetComponent<LODGroup>();
        lod.SetLODs(new[]{new LOD(threshold,new Renderer[]{r})});
        lod.localReferencePoint=mesh.bounds.center;lod.size=mesh.bounds.size.magnitude;
        Debug.Log($"Shell Studio {title} {indices.Count/3} triangles, {mesh.bounds}");
        verts.Clear();normals.Clear();colors.Clear();indices.Clear();
    }

    void StudioSolid(Vector3 p,float w,float h,float d){
        var box=root.gameObject.AddComponent<BoxCollider>();
        box.center=p;box.size=P(w,h,d);
    }

    // A sprung bunk on two boat ribs. The spread gathers behind the pillow,
    // sweeps over the inboard rail and ends in a row of knotted cords.
    void StudioBerth(Vector3 p){
        foreach(int s in sides){
            var end=p+Z*(1.12f*s);
            foreach(int t in sides){
                var foot=end+X*(.54f*t);
                Drum(foot-Y*.015f,foot+Y*.46f,.072f,.051f,umberM,8);
                Bar(foot+Y*.032f,foot+Y*.10f,.077f,bronze);
                var corner=foot+Y*1.63f;
                Beam(foot+Y*.43f,corner,.078f,.086f,dryOak);
                Beam(corner-Y*.38f,corner-X*(t*.32f)+Y*.23f,.059f,.053f,umberM);
                Bar(corner-Y*.069f,corner+Y*.068f,.064f,goldM);
                if(s>0)Beam(foot+Y*.36f-Z*s*.02f,foot+Y*.36f-Z*s*2.20f,.086f,.149f,umberM);
                StudioSolid(foot+Y*1.04f,.08f,1.22f,.08f);
            }
            Vector3 Rib(int n)=>end+P(.59f*Cos(n*PI/10),1.61f+.40f*Sin(n*PI/10),0);
            for(int j=0;j<10;j++)Beam(Rib(j),Rib(j+1),.072f,.061f,dryOak);
            Beam(end-X*.54f+Y*.365f,end+X*.54f+Y*.365f,.096f,.17f,dryOak);
            Beam(end-X*.54f+Y*.237f,end+X*.54f+Y*.237f,.054f,.06f,bronze);
            StudioSolid(end+Y*1.80f,1.08f,.28f,.07f);
        }
        Beam(p+P(0,1.996f,-1.2f),p+P(0,1.996f,1.2f),.063f,.066f,umberM);
        // Bent blue awning with a scalloped selvage on one side only.
        Vector3 Cloth(int u,int v){
            float a=PI*(.22f+.78f*u/12),t=v/20f;
            return p+P(.59f*Cos(a)-.025f*Max(0,u-12),1.615f+.4f*Sin(a)
                -.116f*Sin(t*PI)-Max(0,u-12)*(.19f+.026f*Sin(t*7*PI)),(t-.5f)*2.24f);
        }
        for(int u=0;u<15;u++)for(int v=0;v<20;v++)
            Face(Cloth(u,v),Cloth(u+1,v),Cloth(u+1,v+1),Cloth(u,v+1),
                u==14||u==0?goldM:v==1||v==18?milkM:u%3==1?H("266273"):inkStudio);
        StudioSolid(p+Y*.30f,1.1f,.60f,2.28f);
        StudioSolid(p+P(-.60f,1.32f,0),.065f,.59f,2.21f);
        StudioSolid(p+P(-.09f,1.88f,0),.96f,.12f,2.17f);
        // Squared cushion profiles taper into their piped seams.
        void Pad(Vector3 o,float w,float h,float d,Color color){
            Vector3[] Ring(float y,float scale){
                var a=new Vector3[16];
                for(int i=0;i<16;i++){
                    float t=i*PI/8;
                    float Edge(float n)=>Sign(n)*Pow(Abs(n)<.0001f?0:Abs(n),.44f);
                    a[i]=o+P(w*scale*Edge(Cos(t)),y,-d*scale*Edge(Sin(t)));
                }
                return a;
            }
            var a=Ring(0,.89f);var b=Ring(h*.42f,1);var c=Ring(h*.56f,1);var e=Ring(h,.90f);
            Cap(a,color,false);Join(a,b,color);Join(b,c,umberM);Join(c,e,color);Cap(e,color,true);
        }
        Pad(p+Y*.414f,.538f,.156f,1.082f,cream);
        Pad(p+P(-.04f,.564f,.793f),.414f,.165f,.219f,H("FAD191"));
        Vector3 Quilt(int i,int j){
            float t=j/18f;
            float x=i<12?-.47f+i*.087f:.618f+.024f*Sin(t*16+i*.8f);
            float y=.615f+.012f*Sin(i*.78f+3*t)+.013f*Cos(18*t)-Max(0,i-11)*(.093f+.011f*Sin(17*t));
            return p+P(x,y,-.948f+t*1.402f+.035f*Sin(i*.73f));
        }
        for(int i=0;i<15;i++)for(int j=0;j<18;j++){
            int m=Abs(j-8)+Abs(i-7);
            Face(Quilt(i,j),Quilt(i+1,j),Quilt(i+1,j+1),Quilt(i,j+1),
                m==4||j==1||j==16?cream:m<3||j==0||j==17?goldM:m==5?inkStudio:madderStudio);
        }
        for(int j=1;j<18;j+=2){
            var a=Quilt(15,j);
            Drum(a,a-Y*.09f,.009f,.021f,cream,5);
        }
    }

    // One continuous lathe profile including the inside of open vessels.
    void StudioPot(Vector3 p,int n,Color body,params (float h,float r,Color? band)[] rings){
        Vector3[] last=null;
        foreach(var row in rings){
            var ring=new Vector3[n];
            for(int i=0;i<n;i++){
                float a=i*2*PI/n;
                ring[i]=p+P(row.r*Cos(a),row.h,-row.r*Sin(a));
            }
            if(last==null)Cap(ring,body,false);
            else Join(last,ring,row.band??body);
            last=ring;
        }
        Cap(last,body,true);
    }
    void StudioFruit(Vector3 p,float scale){
        StudioPot(p,7,H("FB743B"),(0,.014f*scale,null),(.057f*scale,.054f*scale,null),
            (.132f*scale,.016f*scale,goldM));
        var tip=p+Y*.132f*scale;
        Bar(tip-Y*.005f,tip+Y*.036f*scale,.0045f,kelpM,5);
        var mid=tip+P(.036f,.031f,.002f)*scale;
        var end=tip+P(.083f,.006f,.004f)*scale;
        foreach(int s in sides)Face(tip+Y*.012f,mid+Z*.021f*s*scale,end,mid+Y*.01f,s<0?kelpM:jadeStudio);
    }
    void StudioTea(Vector3 p){
        // Reproduce the berth's woven diamond in the runner.
        Vector3 Weft(int i,int j)=>p+P((i-12)*.075f,.008f+.0017f*Cos(i*1.62f+j),(j-4)*.078f);
        for(int i=0;i<24;i++)for(int j=0;j<8;j++){
            int d=Abs(i%8-4)+Abs(j-4);
            Face(Weft(i,j),Weft(i,j+1),Weft(i+1,j+1),Weft(i+1,j),d==2?milkM:d==1?goldM:j==0||j==7?madderStudio:inkStudio);
        }
        p+=Y*.006f;
        var kettle=p+Z*.048f;
        StudioPot(kettle,16,jadeStudio,(0,.088f,null),(.03f,.092f,umberM),(.058f,.15f,null),
            (.161f,.178f,null),(.209f,.153f,null),(.225f,.139f,cream),(.25f,.091f,null),
            (.264f,.10f,goldM),(.274f,.094f,inkStudio),(.291f,.037f,jadeStudio),(.32f,.022f,bronze),(.332f,.038f,goldM));
        Vector3 Handle(int i)=>kettle+P(.168f*Cos(i*PI/12),.139f+.336f*Sin(i*PI/12),0);
        for(int i=0;i<12;i++)Bar(Handle(i),Handle(i+1),i>=4&&i<8?.018f:.011f,i>=4&&i<8?umberM:bronze,7);
        var a=kettle+P(-.08f,.108f,-.099f);var b=kettle+P(-.153f,.135f,-.175f);var c=kettle+P(-.196f,.242f,-.209f);
        Drum(a,b,.059f,.033f,jadeStudio,10,false);Drum(b,c,.033f,.024f,jadeStudio,10,false);
        Bar(c-Y*.012f,c+Y*.008f,.03f,cream,10);
        Bar(c+Y*.006f,c+Y*.011f,.021f,inkStudio,10);
        foreach(int s in sides){
            var cup=p+P(.422f*s,0,-.118f+.071f*s);
            StudioPot(cup,12,s<0?milkM:madderStudio,(0,.042f,null),(.013f,.044f,umberM),
                (.055f,.071f,null),(.116f,.078f,null),(.12f,.071f,goldM),(s<0?.085f:.039f,.061f,cream));
            if(s<0)Bar(cup+Y*.081f,cup+Y*.087f,.061f,H("AF4B19"),12);
        }
        var bowl=p+P(.676f,0,.102f);
        StudioPot(bowl,13,cream,(0,.10f,null),(.057f,.174f,null),(.064f,.164f,madderStudio),(.017f,.114f,goldM));
        StudioFruit(bowl+P(-.036f,.013f,-.024f),.91f);StudioFruit(bowl+P(.047f,.013f,.045f),.74f);
        // A stopped stoneware jar and the little brass scoop left alongside.
        var jar=p+P(-.679f,0,.121f);
        StudioPot(jar,12,madderStudio,(0,.079f,null),(.03f,.096f,null),(.17f,.096f,null),
            (.201f,.07f,goldM),(.216f,.069f,null),(.238f,.075f,umberM));
        var spoon=p+P(-.825f,.002f,-.151f);
        StudioPot(spoon,9,bronze,(0,.019f,null),(.026f,.042f,null),(.028f,.034f,goldM),(.006f,.017f,null));
        Beam(spoon+P(.032f,.019f,0),spoon+P(.218f,.007f,.037f),.022f,.008f,goldM);
    }

    void StudioDryer(Vector3 p){
        // Open trestles and through tenons. Keep the rear tie below the rail sightline.
        foreach(int s in sides){
            var end=p+X*s*1.07f;
            foreach(int t in sides){
                var toe=end+Z*t*.374f;
                Beam(toe-Y*.014f,end+P(0,.84f,.212f*t),.087f,.081f,dryOak);
            }
            Beam(end+P(0,.772f,-.39f),end+P(0,.772f,.39f),.11f,.103f,umberM);
            Beam(end+P(0,.24f,-.35f),end+P(0,.24f,.35f),.061f,.08f,umberM);
            Beam(end+P(0,.76f,-.236f),end+P(0,2.08f,-.236f),.088f,.084f,dryOak);
            Beam(end+P(0,1.46f,-.236f),end+P(-s*.457f,1.921f,-.236f),.047f,.062f,bronze);
            Bar(end+P(0,1.94f,-.30f),end+P(0,1.94f,-.159f),.031f,goldM);
        }
        Beam(p+P(-1.14f,.25f,0),p+P(1.14f,.25f,0),.086f,.119f,bronze);
        Beam(p+P(-1.27f,1.936f,-.236f),p+P(1.27f,1.936f,-.236f),.061f,.094f,umberM);
        for(int i=0;i<4;i++)Block(p+P(0,.85f,(i-1.5f)*.2f),2.49f,.068f,.194f,i%2==0?dryOak:umber);
        StudioSolid(p+Y*.442f,2.45f,.884f,.784f);
        StudioSolid(p+P(0,1.422f,-.228f),2.23f,1.083f,.112f);
        for(int i=0;i<6;i++){
            var hook=p+P(-.568f+i*.221f,1.97f,-.192f);
            int count=new[]{3,4,3,2,1,0}[i];
            Bar(hook,hook-Y*(.154f+count*.178f),.006f,cream,5);
            Bar(hook-Y*.055f,hook+Y*.018f,.019f,i==5?madderStudio:goldM);
            for(int j=0;j<count;j++)StudioFruit(hook-Y*(.308f+.178f*j),.91f-.064f*Cos(i+j));
        }
        var top=p+Y*.881f;
        var crock=top+P(-.88f,0,.04f);
        StudioPot(crock,14,madderStudio,(0,.133f,null),(.09f,.198f,null),(.314f,.185f,null),
            (.345f,.174f,goldM),(.374f,.131f,null),(.396f,.149f,cream),(.414f,.128f,cream),(.274f,.112f,umberM));
        for(int i=0;i<3;i++)StudioFruit(crock+P(.061f*Cos(i*2.1f),.27f,.064f*Sin(i*2.1f)),.85f);
        var board=top+P(.443f,0,.068f);
        Block(board,.687f,.058f,.49f,dryOak);
        StudioFruit(board+P(.193f,.028f,-.04f),1.07f);
        // Five cross sections fanned out below the empty last cord.
        for(int i=0;i<5;i++){
            var q=board+P(-.263f+.081f*i,.027f,.025f+(i%2==0?.057f:-.057f));
            float r=.039f+.012f*Sin(i*.67f);
            StudioPot(q,9,madderStudio,(0,r,null),(.016f,r,null),(.018f,r-.006f,goldM),(.019f,.009f,cream));
        }
        var lid=top+P(.977f,0,.106f);
        StudioPot(lid,12,madderStudio,(0,.14f,null),(.027f,.15f,goldM),(.056f,.074f,null),(.09f,.037f,bronze));
    }
 }
}
