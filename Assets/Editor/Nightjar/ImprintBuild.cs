using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string IpScene="Assets/Scenes/Keelhouse Imprint.unity",IpDir=Dir+"/Imprint",IpOut=Out+"/Imprint",IpRoot="The short delivery";
    static readonly string[] ipName={"Balance","Tuning fork","Dye vat","Night lantern","Egg","Repair net","Soup pot","Shuttle","Carrier pigeon","Open book"};
    static readonly int[] ipAmount={14,6,7,11,9,16,4,13,0,0};
    // Index of each household's receiving counter. Two cloth agents and two seed agents share a stall.
    static readonly int[] ipHall={0,4,1,7,0,5,2,1,3,6};
    static readonly Color ipWax=GcMat("B43521"),ipBone=GcMat("F2D89A",7),ipPaper=GcMat("F5E4C6",7),ipCord=GcMat("A67842",7);
    readonly Dictionary<int,Vector4> ipUV=new Dictionary<int,Vector4>();
    static Vector3 IpAt(int k,float x,float y,float z)=>HhBase(k)+P(x,y,HhSign(k)*z);
    static int IpSide(int k)=>k==4||k==7?-1:1;
    static Vector3 IpStall(int k,float x,float y,float z)=>HhCounter(ipHall[k])+P(x,y,z*(ipHall[k]<4?1:-1));
    static float IpPost(int k)=>k%2==0?4.312f:-4.312f;
    static Vector3 IpBanner(int k)=>IpAt(k,IpPost(k),2.999f,2.194f);
    // The unprinted selvage in the two by five guide stays beyond the mesh edges.
    void IpPatch(int id,Func<float,float,Vector3> pos,int nx=1,int ny=1,float crop=1){
        bool page=id<0;
        Vector4 UV(float u,float v){
            if(page)return new Vector4(u,v,u,v);
            return new Vector4((id%5+.5f+(u-.5f)*.868f*crop)/5,(1-id/5+.5f+(v-.5f)*.878f*crop)/2,u,v);
        }
        for(int i=0;i<nx;i++)for(int j=0;j<ny;j++){
            float u=i/(float)nx,v=j/(float)ny,x=(i+1f)/nx,y=(j+1f)/ny;
            int a=verts.Count;
            Face(pos(u,v),pos(x,v),pos(x,y),pos(u,y),GcMat("FFFFFF",page?10:9));
            if(verts.Count!=a+4)throw new Exception("Empty print");
            ipUV.Add(a,UV(u,v));ipUV.Add(a+1,UV(x,v));ipUV.Add(a+2,UV(x,y));ipUV.Add(a+3,UV(u,y));
        }
    }
    void IpFlat(int id,Vector3 p,Vector3 right,Vector3 up,float crop=1)=>IpPatch(id,(u,v)=>p+right*(u-.5f)+up*(v-.5f),1,1,crop);
    void IpSeal(Vector3 p,Vector3 front,float r,Vector3 right){
        Drum(p,p+front*r*.238f,r,r*.944f,gcGold,16);
        GcRing(p+front*r*.23f,front,r*.97f,r*.15f,r*.13f,gcCast,16);
        var q=p+front*r*.246f;
        GcStrip(q,front,r*.766f,r*.043f,ipWax);
        var top=Vector3.Cross(right,front).normalized;
        foreach(int e in sides){
            var side=q+right*e*.219f*r+front*r*.053f;
            Beam(side+top*r*.445f,side-top*r*.13f,r*.079f,r*.081f,gcPale);
            Beam(side-top*r*.13f,q-top*r*.279f+front*r*.053f,r*.079f,r*.081f,gcPale);
        }
        GcRod(q-top*r*.26f+front*r*.063f,q-top*r*.609f+front*r*.063f,.049f*r,gcPale);
    }
    void IpHouse(int k){
        var f=Z*HhSign(k);var c=IpBanner(k);
        var mast=c+f*1.515f;
        var top=c+Y*.784f;
        var back=mast+Y*.784f;
        var foot=mast-Y*2.994f;
        // The outer face of the original porch post takes both straps and the diagonal stay.
        var h=X*Sign(IpPost(k));
        Beam(foot,back+Y*.18f,.127f,.149f,gcDark);
        foreach(float y in new[]{.426f,2.666f}){
            var a=foot+Y*y;
            Beam(a+h*.092f,a-h*.43f,.142f,.149f,gcCast);
            GcRod(a+h*.099f,a+h*.134f,.043f,gcGold);
        }
        Beam(back+f*.169f,top-f*.753f,.116f,.126f,gcOak);
        Beam(back-Y*.93f,back-f*.88f,.106f,.104f,gcOak);
        GcStrip(top-f*.76f,f,.102f,.083f,gcGold);
        GcStrip(back+Y*.189f,Y,.107f,.098f,gcGold);
        Vector3 Cloth(float u,float v){
            float w=u-.5f,d=1-v;
            float wind=.035f*Sin(12*u+k)+.022f*Sin(23*u+2*v+k);
            return c+f*(w*1.053f+.034f*d*d*Sin(k))+Y*((v-.5f)*1.325f-.053f*(1-4*w*w)*d)
                 +X*(d*.072f*Sin(k+.7f)+wind*(.38f+.62f*d));
        }
        IpPatch(k,Cloth,18,9);
        foreach(float u in new[]{.052f,.267f,.496f,.731f,.952f}){
            var a=Cloth(u,1);
            GcRod(a-Y*.039f,a+Y*.143f,.015f,ipCord);
            GcRing(top+f*((u-.5f)*1.053f),f,.096f,.026f,.015f,gcCast,10);
        }
        // Weighted lower rod, with a turned end cap and a waxed flax knot on each side.
        for(int j=0;j<9;j++)GcRod(Cloth(j/9f,0),Cloth((j+1f)/9f,0),.021f,gcDark);
        foreach(int t in sides){
            var a=Cloth(t>0?1:0,0);
            GcRod(a,a+f*t*.035f,.038f,gcGold);
        }
        // Pair the banner with a fired maker tile set into the opposite door jamb.
        var p=IpAt(k,1.36f,1.594f,4.312f);
        Block(p,.276f,.354f,.065f,gcCast);
        IpFlat(k,p-f*.035f,X*HhSign(k)*.238f,Y*.302f);
        foreach(int t in sides)GcRod(p-f*.033f+Y*t*.162f,p-f*.045f+Y*t*.162f,.008f,gcGold);
    }
    void IpParcel(int k){
        int side=IpSide(k);var f=Z*(ipHall[k]<4?1:-1);
        var right=X*(ipHall[k]<4?1:-1);
        var p=IpStall(k,side*2.45f,0,3.63f);
        // Two iron arms return into the ends of the existing counter. Open trays leave the contents visible.
        foreach(int e in sides){
            var a=p+X*e*.443f;
            Beam(a+f*.554f+Y*.631f,a-f*.297f+Y*.631f,.069f,.063f,gcIron);
            Beam(a+f*.551f+Y*.176f,a-f*.244f+Y*.619f,.056f,.06f,gcCast);
            GcRod(a-f*.298f+Y*.63f,a-f*.315f+Y*.63f,.036f,gcGold);
        }
        Block(p+Y*.702f,1.222f,.084f,.72f,gcDark);
        foreach(int e in sides){
            var a=p+f*.34f*e;
            Block(a+Y*.822f,1.213f,.167f,.035f,gcOak);
            Block(p+X*.591f*e+Y*.822f,.043f,.167f,.659f,gcCedar);
        }
        var tag=p+Y*.773f-f*.369f;
        Block(tag,.25f,.318f,.036f,gcCast);
        IpFlat(k,tag-f*.019f,right*.216f,Y*.276f);
        if(k>=8){
            for(int j=0;j<4;j++)Block(p+Y*(.758f+j*.015f)+X*j*.021f,.707f,.014f,.46f,ipPaper);
            return;
        }
        int count=k==2?5:ipAmount[k];
        for(int j=0;j<count;j++){
            var a=p+X*((j%5-2)*.204f)+f*((j/5%2-.5f)*.29f)+Y*(.751f+(j/10)*.207f);
            if(k==2)a+=f*.131f;
            var col=j%2==1?gcGlass:ipBone;
            Drum(a,a+Y*.132f,.038f,.095f,col,11);
            Drum(a+Y*.132f,a+Y*.211f,.096f,.054f,col,11);
            GcRing(a+Y*.211f,Y,.055f,.013f,.014f,gcPale,11);
            GcStrip(a+Y*.207f,Y,.04f,.003f,gcInk);
        }
        var knot=tag+right*.316f+Y*.072f;
        foreach(int t in sides){
            var end=knot+Y*.055f+f*.04f+right*.048f*t;
            GcRod(end,knot,.008f,ipCord);
            GcRod(end,end+f*.094f-Y*.061f,.008f,ipCord);
        }
        IpSeal(knot,-f,.064f,right);
        if(k==2){
            // The rejected lot still has the clerk's red cross through the original bundle ticket.
            var t=tag-right*.323f+Y*.025f;
            Block(t,.236f,.174f,.024f,ipPaper);
            foreach(int e in sides)Beam(t-f*.016f-X*.086f+Y*.064f*e,t-f*.016f+X*.086f-Y*.064f*e,.008f,.009f,ipWax);
        }
    }
    static Vector3 IpDesk=>IpAt(9,2.546f,1.113f,8.18f);
    static Vector3 IpSlope= new Vector3(.929f,.37f,0).normalized;
    void IpLedger(){
        var c=IpDesk;var up=IpSlope;var right=-Z;var n=Vector3.Cross(right,-up);
        // A pivoting reading slope sits over the old slip stack, with two triangular cheeks.
        foreach(int s in sides){
            var a=c+right*.421f*s;
            var b=a-up*.343f-n*.043f;var d=a+up*.355f-n*.043f;
            var e=d-Y*(d.y-(HhBase(9).y+.943f));
            Beam(b,d,.057f,.061f,gcOak);
            Beam(d,e,.039f,.048f,gcDark);
            Beam(b,e,.036f,.041f,gcDark);
        }
        Beam(c-up*.373f-n*.023f,c+up*.373f-n*.023f,.985f,.043f,gcDark);
        Beam(c-up*.345f,c+up*.345f,.929f,.012f,ipBone);
        Beam(c-up*.359f+right*.48f,c-up*.359f-right*.48f,.035f,.043f,gcCast);
        var sheet=c+n*.007f;
        IpFlat(-1,sheet,right*.903f,up*.67725f);
        Vector3 T(float x,float y,float z=.0014f)=>sheet+right*((x-800)*.000564375f)+up*((600-y)*.000564375f)+n*z;
        void LineAt(float x,float y,float xx,float yy,float w=5,bool red=false){
            float z=red?.0021f:.00145f;
            var a=T(x,y,z);var b=T(xx,yy,z);
            var t=Vector3.Cross(n,(b-a).normalized)*(.0002822f*w);
            Face(a+t,a-t,b-t*.81f,b+t*.81f,GcMat(red?"AD3820":"303247",11));
        }
        for(int k=0;k<8;k++){
            int count=ipAmount[k];
            float y=244+79*k;
            void Count(int j,float x){
                if(j%5==4){LineAt(x-82,y+16,x-9,y-17,6);return;}
                float t=Sin(j*4.6f+3.2f*k);
                LineAt(x+t*4,y-19+t*5,x-5,y+18+t*4,6.3f);
            }
            for(int j=0;j<count;j++)Count(j,351+21*j+(j/5)*7);
            if(k==2){
                for(int j=0;j<5;j++)Count(j,619+21*j);
                LineAt(594,y-23,717,y+27,7,true);LineAt(592,y+31,714,y-24,7,true);
                // Seven remain. The crossed-out five remain in the receiving cradle.
            }
            for(int j=0;j<1+k%3;j++)LineAt(1061+j*43,y+7,1082+j*43,y+4,6);
            for(int j=0;j<=k%4;j++)LineAt(1303+25*j,y-6,1309+25*j,y+6,10);
        }
        for(int j=0;j<27;j++){
            float a=2*PI*j/27,b=2*PI*(j+1)/27;
            LineAt(1375+55*Cos(a),1091+54*Sin(a),1375+55*Cos(b),1091+54*Sin(b),6,true);
        }
        LineAt(1352,1062,1354,1099,6,true);LineAt(1354,1099,1389,1095,6,true);LineAt(1389,1095,1381,1056,6,true);LineAt(1372,1098,1377,1129,7,true);
        // Pen, nib, ink saucer, stamp handle, two tied receipt bundles.
        var pen=IpAt(9,2.51f,.96f,7.534f);
        var dir=(X+Z*.276f).normalized;
        GcRod(pen-dir*.182f,pen+dir*.181f,.013f,ipWax);
        Drum(pen+dir*.18f,pen+dir*.239f,.013f,.002f,gcInk,8);
        var pad=IpAt(9,2.993f,.948f,7.422f);
        Block(pad+Y*.009f,.24f,.028f,.27f,gcCast);
        Block(pad+Y*.022f,.214f,.018f,.24f,ipWax);
        GcStrip(pad+Y*.054f,Y,.068f,.043f,gcGold);
        Drum(pad+Y*.075f,pad+Y*.17f,.043f,.025f,gcDark,12);
        Drum(pad+Y*.17f,pad+Y*.238f,.028f,.056f,gcDark,12);
        GcStrip(pad+Y*.242f,Y,.056f,.021f,gcCast);
        foreach(int k in new[]{8,9}){
            var p=IpAt(9,k==8?2.345f:2.922f,.941f,9.45f);
            for(int i=0;i<8;i++)Block(p+Y*(.011f+.021f*i)+X*.014f*Sin(i),.39f,.021f,.51f,i%3==1?ipPaper:ipBone);
            Block(p+Y*.086f,.026f,.18f,.524f,ipCord);
            Block(p+Y*.086f,.424f,.181f,.021f,ipCord);
            Block(p+Y*.187f,.19f,.021f,.147f,gcCast);
            IpFlat(k,p+Y*.199f,right*.126f,X*.158f);
        }
    }
    static Material IpMaterial(){
        var shader=Shader.Find("Nightjar/Lockwater letterpress");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Letterpress shader");
        var path=IpDir+"/Print shop.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        var cloth=AssetDatabase.LoadAssetAtPath<Material>(HhDir+"/Window light.mat");
        foreach(string key in new[]{"_Linen","_Bronze","_Salt"})mat.SetTexture(key=="_Bronze"?"_Brass":key,cloth.GetTexture(key));
        mat.SetTexture("_Timber",cloth.mainTexture);
        Texture2D Map(string name){
            string p=IpDir+"/"+name+".png";
            var importer=(TextureImporter)AssetImporter.GetAtPath(p);
            if(!importer)throw new Exception(p);
            if(importer.npotScale!=TextureImporterNPOTScale.None||importer.wrapMode!=TextureWrapMode.Clamp||importer.maxTextureSize!=2048){
                importer.npotScale=TextureImporterNPOTScale.None;importer.wrapMode=TextureWrapMode.Clamp;
                importer.maxTextureSize=2048;importer.mipmapEnabled=true;importer.anisoLevel=4;
                importer.textureCompression=TextureImporterCompression.CompressedHQ;importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        }
        if(!mat.GetTexture("_Print")||mat.GetTexture("_Print").width<10)mat.SetTexture("_Print",Map("01 House marks"));
        if(!mat.GetTexture("_Page")||mat.GetTexture("_Page").width<10)mat.SetTexture("_Page",Map("02 Tally"));
        if(mat.GetTexture("_Print").width<500||mat.GetTexture("_Page").width<500)throw new Exception("Print map missing");
        EditorUtility.SetDirty(mat);return mat;
    }
    void IpFinish(string name,Vector3 basePoint,Material mat){
        var uv=new Vector4[verts.Count];
        foreach(var item in ipUV)uv[item.Key]=item.Value;
        ipUV.Clear();
        for(int j=0;j<verts.Count;j++)verts[j]-=basePoint;
        var mesh=WorksMesh("Imprint "+name);
        mesh.SetUVs(0,uv);EditorUtility.SetDirty(mesh);
        Mount(root,mesh,mat,basePoint,true);
    }
    [MenuItem("Tools/Nightjar/Build Imprint")]
    static void IpBuild(){
        HpClean();
        var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=GcScene&&s.path!=IpScene)throw new Exception("Open Trials, Galleries or Imprint");
        Directory.CreateDirectory(IpOut);
        var mat=IpMaterial();
        if(s.path!=IpScene){
            if(File.Exists(IpScene)||!AssetDatabase.CopyAsset(GcScene,IpScene))throw new Exception("Open existing Imprint before rebuilding");
            s=EditorSceneManager.OpenScene(IpScene);
        }else File.Copy(IpScene,"Library/NightjarReview/Imprint "+DateTime.UtcNow.Ticks+".unity");
        if(s.path!=IpScene||!GameObject.Find("/"+GcName)||!GameObject.Find("/"+HhRoot))throw new Exception("Imprint source");
        var old=GameObject.Find("/"+IpRoot);
        if(old)Object.DestroyImmediate(old);
        else IpShots("Before");
        var w=new Keelhouse{root=new GameObject(IpRoot).transform};
        for(int k=0;k<10;k++){
            w.IpHouse(k);
            w.IpFinish(ipName[k]+" porch",HhBase(k),mat);
            w.IpParcel(k);
            w.IpFinish(ipName[k]+" delivery",HhCounter(ipHall[k]),mat);
        }
        w.IpLedger();w.IpFinish("Daily record",HhBase(9),mat);
        EditorSceneManager.MarkSceneDirty(s);AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Imprint");
        IpCheck();
    }
    static void IpShots(string label){
        HazePhotos(label,IpOut,shot=>{
            int n=0;
            void View(string caption,Vector3 eye,Vector3 target,float angle=64)=>shot((++n).ToString("00")+" "+caption,eye,target,angle);
            for(int k=0;k<10;k++){
                float x=IpPost(k);
                View(ipName[k]+" street",IpAt(k,x+HhSign(k)*4.923f,1.626f,.07f),IpBanner(k)-Y*.83f-X*Sign(x)*1.213f,68);
            }
            for(int k=0;k<10;k++){
                var x=IpSide(k)*2.45f;
                View(ipName[k]+" cargo",IpStall(k,x-IpSide(k)*.538f,1.525f,1.994f),IpStall(k,x,.883f,3.525f),53);
            }
            View("Book room",IpAt(9,.225f,1.613f,7.375f),IpDesk,63);
            View("Account",IpAt(9,1.836f,1.646f,8.18f),IpDesk,51);
            View("Fifth bundle",IpStall(2,2.189f,1.232f,2.588f),IpStall(2,2.392f,.862f,3.443f),55);
            View("Bundles",IpAt(9,1.64f,1.535f,9.571f),IpAt(9,2.56f,1.094f,9.38f),50);
            View("From the lift",P(28,6.641f,104.679f),P(-22,7.378f,104),61);
            View("Net street",P(-43,6.55f,134.72f),P(14,7.396f,135),57);
            View("Way to market",P(-5,6.613f,103.765f),P(35,7.54f,104),57);
            View("The dyer",IpAt(2,.22f,1.626f,3.31f),IpAt(2,1.36f,1.594f,4.27f),48);
            View("Stamp pad",IpAt(9,1.812f,1.477f,7.28f),IpAt(9,2.81f,1.073f,7.51f),49);
            View("Return",P(31.5f,6.53f,134.177f),P(-5,7.329f,135),65);
        },30);
    }
    [MenuItem("Tools/Nightjar/Check Imprint")]
    static void IpCheck(){
        HpClean();
        if(SceneManager.GetActiveScene().path!=IpScene)throw new Exception("Open Imprint");
        Physics.SyncTransforms();
        var g=GameObject.Find("/"+IpRoot).transform;
        var routes=new List<string>{"walk\tfrom\tto\tsamples\tfloor_misses\tnew_contacts\tother_contacts"};
        int all=0,gaps=0,touch=0;
        void Walk(string name,Vector3 a,Vector3 b){
            int n=CeilToInt(Vector3.Distance(a,b)/.105f),miss=0,hits=0;
            var other=new HashSet<string>();
            for(int j=0;j<=n;j++){
                var p=Vector3.Lerp(a,b,j/(float)n);
                if(!Physics.Raycast(p+Y*.34f,-Y,out var floor,.68f,~0,QueryTriggerInteraction.Ignore)||floor.normal.y<.78f)miss++;
                foreach(var h in Physics.OverlapCapsule(p+Y*.381f,p+Y*1.695f,.236f,~0,QueryTriggerInteraction.Ignore)){
                    if(h.transform.IsChildOf(g))hits++;else other.Add(h.name);
                }
            }
            all+=n+1;gaps+=miss;touch+=hits;
            routes.Add($"{name}\t{a:F3}\t{b:F3}\t{n+1}\t{miss}\t{hits}\t{string.Join("|",other)}");
        }
        foreach(float z in new[]{104f,135f})foreach(float t in new[]{-1f,0,1f})Walk("Street",P(-42,5,z+t),P(65,5,z+t));
        var marks=new List<string>{"mark\tstreet\torder\tstall\tcount\ttray\tlocation\tbook_row"};
        var sight=new List<string>{"target\theight\teye\tpoint\tfirst_hit\tclear"};
        void See(string name,Vector3 eye,Vector3 pt,string expected,float h){
            var dir=pt-eye;
            bool has=Physics.Raycast(eye,dir.normalized,out var r,dir.magnitude+.043f,~0,QueryTriggerInteraction.Ignore);
            var who=has?r.collider.name:"none";
            bool clear=!has||who==expected&&r.distance>dir.magnitude-.158f;
            sight.Add($"{name}\t{h:F2}\t{eye:F3}\t{pt:F3}\t{who}\t{clear}");
        }
        for(int k=0;k<10;k++){
            Walk(ipName[k],IpAt(k,0,0,.14f),IpAt(k,0,0,11.03f));
            Walk(ipName[k]+" goods",IpStall(k,0,0,.1f),IpStall(k,0,0,9.48f));
            float x=2.45f*IpSide(k);
            Walk(ipName[k]+" tag",IpStall(k,0,0,1.732f),IpStall(k,x,0,2.28f));
            marks.Add($"{ipName[k]}\t{(k<5?"New quay":"North terrace")}\t{k%5+1}\t{ipHall[k]+1}\t{ipAmount[k]}\t{(k==2?5:ipAmount[k])}\t{IpStall(k,x,.86f,3.44f):F3}\t{k+1}");
            foreach(float h in new[]{1.18f,1.61f,1.91f}){
                var porch="Imprint "+ipName[k]+" porch";
                foreach(int e in sides)See(ipName[k]+" hanging",IpAt(k,IpPost(k)+e*4.02f,h,.12f),IpBanner(k),porch,h);
                See(ipName[k]+" jamb",IpAt(k,.212f,h,3.12f),IpAt(k,1.36f,1.594f,4.277f),porch,h);
                See(ipName[k]+" tray",IpStall(k,x,h,2.175f),IpStall(k,x,.773f,3.242f),"Imprint "+ipName[k]+" delivery",h);
                See(ipName[k]+" row",IpAt(9,1.729f,h,8.18f),IpDesk+Z*.344f+IpSlope*((600-244-79*k)*.000564375f),"Imprint Daily record",h);
            }
        }
        Walk("Read",IpAt(9,0,0,8.18f),IpAt(9,1.71f,0,8.18f));
        File.WriteAllLines(IpOut+"/Walk.tsv",routes);
        File.WriteAllLines(IpOut+"/Visibility.tsv",sight);
        File.WriteAllLines(IpOut+"/Marks.tsv",marks);
        var models=g.GetComponentsInChildren<MeshFilter>();
        File.WriteAllLines(IpOut+"/Check.txt",new[]{
            $"{models.Length} models, {models.Sum(m=>ReachCount(m.sharedMesh))} triangles",
            $"{routes.Count-1} routes, {all} samples, {gaps} floor misses, {touch} contacts with new surfaces",
            $"{sight.Count-1} sightlines, {sight.Count(a=>a.EndsWith("False"))} early hits"
        });
        IpShots("After");
    }
 }
}
