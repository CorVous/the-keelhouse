using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    // The transverse coordinates follow a single structural bay. Loom alone descends across the wall.
    const int GcW=224,GcH=112,GcAtlas=GcW*10;
    int gcGate,gcBay;bool gcFar;
    float gcLen;
    byte[] gcShade;
    static Color GcMat(string rgb,int type=0){var col=H(rgb);col.a=type/255f;return col;}
    static readonly Color gcIron=GcMat("284047"),gcBlue=GcMat("1C5559"),gcRed=GcMat("AF4932"),gcPale=GcMat("F4DCAD"),
        gcGold=GcMat("DE9C44",2),gcCast=GcMat("9E602D",2),gcPatina=GcMat("469586",2),
        gcOak=GcMat("AD7344",1),gcCedar=GcMat("DB9D5D",1),gcDark=GcMat("583A29",1),
        gcGlow=GcMat("FFB552",3),gcMilk=GcMat("FFF2CC",3),gcGlass=GcMat("8DD7C4",4),
        gcBrick=GcMat("C1532E",5),gcLime=GcMat("E5CD9E",5),gcFloor=GcMat("828586",6),
        gcInk=GcMat("14292D"),gcWet=GcMat("26655E",4);
    static readonly string[] gcDyes={"","BF632F","B8482B","338C94","CD582D","277763","9D344C","AD752E","337D83"};
    static readonly string[] gcLand={"","HARBOUR ARM","EAST LOCK","EAST LOCK","EAST LOCK","RAIN COMB","MOTH HOUSE","SPRING ARCADE","HEAD REACH"};
    Color GcDye=>GcMat(gcDyes[gcGate]);
    int GcN=>gcFar?8:18;
    int GcS=>((gcBay+gcGate)%2==0?1:-1);
    void GcRod(Vector3 a,Vector3 b,float radius,Color c)=>Bar(a,b,radius,c,gcFar?4:7);
    void GcRing(Vector3 c,Vector3 axis,float r,float height,float wall,Color col,int n=0){
        if(n==0)n=GcN;
        var u=Abs(axis.y)>.9f?X:Y;var v=Vector3.Cross(axis,u);
        for(int i=0;i<n;i++){
            Vector3 D(int j)=>u*Cos(j*2*PI/n)+v*Sin(j*2*PI/n);
            var a=D(i);var b=D(i+1);
            var hi=c+axis*height*.5f;var lo=c-axis*height*.5f;
            Face(lo+a*r,lo+b*r,hi+b*r,hi+a*r,col);
            if(gcFar)continue;
            float t=r-wall;
            Face(lo+a*t,hi+a*t,hi+b*t,lo+b*t,col);
            Face(hi+a*r,hi+b*r,hi+b*t,hi+a*t,col);
            Face(lo+a*r,lo+a*t,lo+b*t,lo+b*r,col);
        }
    }
    void GcArc(Vector3 center,Vector3 axis,float start,float end,float radius,float w,float d,Color c,int n){
        var r0=Vector3.Cross(Y,axis);
        var h=axis*d*.5f;
        for(int i=0;i<n;i++){
            Vector3 R(float f)=>Cos(f)*r0+Sin(f)*Y;
            var a=R(Lerp(start,end,i/(float)n));var b=R(Lerp(start,end,(i+1f)/n));
            Vector3[] Loop(Vector3 t){
                var v=center+t*radius;var offset=t*w;
                return new[]{v-h,v+h,v+h+offset,v-h+offset};
            }
            Join(Loop(a),Loop(b),c);
        }
    }
    void GcStrip(Vector3 c,Vector3 axis,float r,float h,Color col){
        Drum(c-axis*h*.5f,c+axis*h*.5f,r,r,col,GcN);
    }
    void GcLamp(float x,float z,float h,float hang){
        var p=P(x,h,z);
        GcRod(p,p+Y*hang,.036f,gcInk);
        Drum(p+Y*.16f,p+Y*.32f,.36f,.106f,gcCast,gcFar?6:12);
        Drum(p-Y*.106f,p+Y*.14f,.149f,.183f,gcGlow,gcFar?6:12);
        if(!gcFar){
            Bar(p-Y*.129f,p-Y*.094f,.17f,gcCast,10);
            foreach(int t in sides)GcRod(p+X*t*.156f-Y*.1f,p+X*t*.198f+Y*.164f,.012f,gcIron);
        }
    }
    void GcBench(Vector3 p,float span,bool tall=false){
        float h=tall?.91f:.485f;
        float w=tall?1.16f:.664f;
        foreach(int i in sides){
            var leg=p+X*i*(span*.5f-.28f);
            foreach(int j in sides){
                var q=leg+Z*j*w*.33f;
                Beam(q-Y*.065f,q+Y*(h-.06f),.102f,.105f,gcIron); // Seat the leg inside the planks at both distances.
            }
            Beam(leg-Z*w*.46f+Y*(h-.102f),leg+Z*w*.46f+Y*(h-.102f),.14f,.115f,gcDark);
        }
        if(gcFar){Block(p+Y*(h-.05f),span,.1f,w,gcOak);return;}
        for(int j=0;j<4;j++)Block(p+Y*(h-.04f)+Z*w*(j-1.5f)*.25f,span,.08f,w*.25f-.013f,j==2?gcCedar:gcOak);
        Beam(p+X*(.22f-span*.5f)+Y*.246f,p-X*(.22f-span*.5f)+Y*.246f,.086f,.094f,gcDark);
    }
    // A painted road edge and a mast carrying the two destination plates.
    // The flat corbel at Moth House laps the pitched passage. A saddle plate carries
    // the walking surface beyond its angled edge before transferring onto the slope.
    static float GcSill(float d)=>d<=1.58f?.045f+d*78/332f:Lerp(.045f+1.58f*78/332f,.042f,(d-1.58f)/4.62f);
    void GcWay(){
        float l=gcLen;
        float first=-l*.5f;
        var paving=GcMat("A9997C",8);
        Block(P(0,.011f,0),l,.022f,5.837f,paving);
        if(gcGate==6&&gcBay==0){
            foreach(var part in new[]{(0f,1.58f),(1.58f,6.2f)}){
                Vector3 Top(float d,float z)=>P(first+d,GcSill(d),z);
                float a=part.Item1,b=part.Item2;
                Face(Top(a,-6.15f),Top(a,6.15f),Top(b,6.15f),Top(b,-6.15f),gcFloor);
                foreach(int t in sides){
                    var u=Top(a,t*6.15f);var v=Top(b,t*6.15f);
                    Face(u,v,v-Y*.462f,u-Y*.462f,gcIron);
                    Beam(Top(a,t*2.934f),Top(b,t*2.934f),.106f,.012f,GcDye);
                }
                var end=Top(b<2?0:b,0);
                Face(end-Z*6.15f,end+Z*6.15f,end+Z*6.15f-Y*.062f,end-Z*6.15f-Y*.062f,gcCast);
            }
        }
        foreach(int s in sides){
            Block(P(0,.009f,s*4.485f),l-.006f,.018f,3.15f,gcFloor);
            Block(P(0,.024f,s*2.934f),l-.01f,.018f,.106f,GcDye);
            if(!gcFar){
                Block(P(0,.022f,s*3.023f),l-.01f,.012f,.031f,gcPale);
                for(int j=-4;j<=4;j++)Block(P(j*l/9,.024f,s*4.54f),.018f,.014f,2.93f,gcInk);
            }
        }
        // Hang between the arch and the first overhead workpiece.
        if(gcBay==0||gcBay==9||gcBay==4){
            var a=Y*6.192f-X*(l*.5f-1.24f);
            Block(a,.212f,1.204f,6.56f,gcIron);
            foreach(int s in sides){
                GcRod(a+Z*s*2.67f,a+Z*s*2.67f+Y*5.22f,.056f,gcCast);
                Block(a+Y*s*.58f,.22f,.055f,6.56f,gcGold);
                Block(a+Z*s*3.15f,.22f,1.15f,.231f,GcDye);
                if(gcFar)continue;
                var q=a+X*.118f*s;
                string dest=s>0?gcLand[gcGate]:seaCalls[gcGate]+" QUAY";
                Lettering(dest,q+Y*.112f,Z*s,Min(.47f,7.8f/dest.Length),gcPale);
                Lettering(s>0?"INSIDE":"GALE LINE",q-Y*.346f,Z*s,.19f,gcGlow);
            }
        }
        foreach(int s in sides){
            float x=gcLen*.5f-.66f;
            float z=2.82f*s;
            GcLamp(x,z,4.486f,6.914f);
            if(!gcFar){
                var p=P(x,4.67f,z);
                Beam(p,p+Y*.6f+X*.6f,.055f,.063f,gcCast);
            }
        }
    }
    static Material GcPaint(){
        const string path=GaleDir+"/Passage enamel.mat";
        var shader=Shader.Find("Nightjar/Galleries");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Passage shader");
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        var src=AssetDatabase.LoadAssetAtPath<Material>(ByDir+"/Chart brass.mat");
        foreach(string name in new[]{"_MainTex","_Bronze","_Stone","_Salt"})m.SetTexture(name,src.GetTexture(name));
        EditorUtility.SetDirty(m);return m;
    }

    void GcShadow(){
        int offset=((gcGate-1)*GcH)*GcAtlas+gcBay*GcW;
        Vector3 Map(Vector3 p)=>P((p.x/gcLen+.5f)*GcW,(.5f+p.z/14)*GcH,p.y);
        float Det(Vector3 a,Vector3 b)=>a.x*b.y-b.x*a.y;
        for(int t=0;t<indices.Count;t+=3){
            var a=Map(verts[indices[t]]);var b=Map(verts[indices[t+1]]);var c=Map(verts[indices[t+2]]);
            var lo=Vector3.Min(a,Vector3.Min(b,c));var hi=Vector3.Max(a,Vector3.Max(b,c));
            if(hi.z<.05f||lo.z>7)continue;
            var d=b-a;var e=c-a;float area=Det(d,e);if(Abs(area)<.012f)continue;
            for(int y=Max(0,FloorToInt(lo.y));y<=Min(GcH-1,FloorToInt(hi.y));y++)
            for(int x=Max(0,FloorToInt(lo.x));x<=Min(GcW-1,FloorToInt(hi.x));x++){
                var p=P(x+.5f,y+.5f,0)-a;
                float u=Det(p,e)/area,v=Det(d,p)/area;
                if(u<0||v<0||u+v>1)continue;
                float h=a.z+d.z*u+e.z*v;
                int loc=offset+y*GcAtlas+x;
                int value=RoundToInt(250/(1+.36f*Max(h,0)));
                if(value>gcShade[loc])gcShade[loc]=(byte)value;
            }
        }
    }
    void GcLightMap(Material mat){
        const string path=GaleDir+"/Gallery contact.asset";
        var field=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!field){
            field=new Texture2D(GcAtlas,GcH*8,TextureFormat.R8,true,true){name="Bench shadows",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
            AssetDatabase.CreateAsset(field,path);
        }
        field.SetPixelData(gcShade,0);field.Apply(true,false);
        mat.SetTexture("_Contact",field);EditorUtility.SetDirty(field);EditorUtility.SetDirty(mat);
    }
    Mesh GcMake(int gate,int bay,bool far){
        gcGate=gate;gcBay=bay;gcFar=far;
        gcLen=(GcB(gate)-GcA(gate))*.1f;
        GcWay();
        switch(gate){
            case 1: GcBoatyard();break;
            case 2: GcDraft();break;
            case 3: GcBaths();break;
            case 4: GcPots();break;
            case 5: GcChains();break;
            case 6: GcLoom();break;
            case 7: GcBronze();break;
            case 8: GcLens();break;
        }
        if(!far)GcShadow();
        var uv=new List<Vector4>(verts.Count);
        float slope=gate==6?-78/332f:0;
        for(int j=0;j<verts.Count;j++){
            var p=verts[j];
            uv.Add(new Vector4((bay+.5f+p.x/gcLen)/10,(gate-.5f+p.z/14)/8,p.y,gcLen*.5f));
            verts[j]=p+Y*(p.x*slope);
            var n=normals[j];normals[j]=(n-X*(n.y*slope)).normalized;
        }
        var mesh=WorksMesh("Gallery "+seaCalls[gate]+" "+bay+(far?" distant":""));
        mesh.SetUVs(0,uv);EditorUtility.SetDirty(mesh);
        return mesh;
    }
    [MenuItem("Tools/Nightjar/Build Galleries")]
    static void GcBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=HsScene&&s.path!=GcScene)throw new Exception("Open Handspan or Galleries first");
        if(!File.Exists(GcOut+"/Ground.tsv"))throw new Exception("Survey first");
        var paint=GcPaint();
        if(s.path==HsScene){
            if(File.Exists(GcScene)||!EditorSceneManager.SaveScene(s,GcScene)||SceneManager.GetActiveScene().path!=GcScene)throw new Exception("Save Galleries");
            s=SceneManager.GetActiveScene();
        }else File.Copy(GcScene,"Library/NightjarReview/Galleries "+DateTime.UtcNow.Ticks+".unity");
        var prior=GameObject.Find("/"+GcName);
        if(prior)Object.DestroyImmediate(prior);
        var k=new Keelhouse{root=new GameObject(GcName).transform,gcShade=new byte[GcAtlas*GcH*8]};
        var summary=new List<string>{"gate\tbay\tnear\tdistant\twidth\tdepth\theight"};
        AssetDatabase.StartAssetEditing();
        try{
            for(int i=1;i<=8;i++)for(int j=0;j<10;j++){
                var high=k.GcMake(i,j,false);var low=k.GcMake(i,j,true);
                var obj=Mount(k.root,high,paint,GcPos(i,j+.5f),true);
                var lod=AddDistant(obj.GetComponent<MeshFilter>(),low);lod.RecalculateBounds();
                var levels=lod.GetLODs();levels[0].screenRelativeTransitionHeight=Min(.85f,lod.size/184f);lod.SetLODs(levels);
                var sz=high.bounds.size;
                summary.Add($"{seaCalls[i]}\t{j}\t{ReachCount(high)}\t{ReachCount(low)}\t{sz.x:F2}\t{sz.z:F2}\t{sz.y:F2}");
            }
        }finally{AssetDatabase.StopAssetEditing();}
        k.GcLightMap(paint);File.WriteAllLines(GcOut+"/Inventory.tsv",summary);
        EditorSceneManager.MarkSceneDirty(s);AssetDatabase.SaveAssets();
        if(s.path!=GcScene||!EditorSceneManager.SaveScene(s))throw new Exception("Galleries save");
        GcCheck();
    }

    void GcBoatyard(){
        float size=new[]{.61f,.77f,.83f,.94f,1f,.97f,.83f,.68f,.74f,.92f}[gcBay];
        float half=10.49f*size;
        float baseY=gcBay==4?5.61f:5.37f+.32f*Sin(gcBay);
        Vector3 Hull(float x,float t,int s){
            float k=Max(.01f,1-x*x);
            float beam=3.83f*Pow(k,.772f);
            return P(x*half,baseY+3.21f*t*t+.817f*x*x,s*size*(.086f+beam*Sin(1.46f*t)));
        }
        int n=gcFar?8:16;int m=gcFar?3:7;
        for(int i=0;i<=n;i++){
            float x=i*2f/n-1;
            foreach(int s in sides){
                for(int j=0;j<m;j++)Beam(Hull(x,j/(float)m,s),Hull(x,(j+1f)/m,s),.151f,.145f,gcCedar);
                if(i<n){
                    foreach(float t in new[]{.28f,.89f,1f})Beam(Hull(x,t,s),Hull(x+2f/n,t,s),.138f,.166f,t==1?gcCast:gcOak);
                    if(gcBay>=5)for(int j=0;j<3;j++){
                        float t=.89f-.127f*j;
                        Face(Hull(x,t,s),Hull(x+.001f,t-.121f,s),Hull(x+2f/n,t-.121f,s),Hull(x+2f/n,t,s),j==0?gcBlue:gcDark);
                    }
                }
            }
            if(i<n)Beam(Hull(x,0,1),Hull(x+2f/n,0,1),.344f,.312f,gcDark);
        }
        foreach(int e in sides){
            float x=half*.5f*e;
            var a=Hull(.5f*e,0,1)-Y*.237f;
            Beam(a-Z*2.68f,a+Z*2.54f,.264f,.27f,gcIron);
            foreach(int s in sides){
                var b=a+Z*(s*2.56f-.086f);
                GcRod(b,P(x,11.39f,s*2.56f),.067f,gcCast);
                GcStrip(P(x,10.96f,s*2.56f),X,.284f,.176f,gcIron);
            }
        }
        int side=GcS;
        var stock=P(0,0,side*4.7f);
        GcBench(stock,10.8f,true);
        for(int j=-3;j<=3;j++){
            var foot=stock+X*j*1.39f+Y*.918f-Z*side*.461f;
            float k=1-.054f*Abs(j);
            Vector3 At(float t)=>foot+Z*side*(1.58f*k*Sin(t*PI*.5f))+Y*(2.98f*k*t*t);
            int segs=gcFar?3:8;
            for(int m0=0;m0<segs;m0++)Beam(At(m0/(float)segs),At((m0+1f)/segs),.16f,.168f,j%2==0?gcCedar:gcOak);
            if(!gcFar){
                GcRod(foot-X*.146f,foot+X*.146f,.069f,gcGold);
                Beam(foot+Z*side*.917f,At(.68f),.071f,.077f,gcDark);
            }
        }
        GcBench(-stock+X*3.8f,4.7f,gcBay%3!=0);
        if(gcBay%3==0)return;
        var center=-stock+X*3.8f+Y*.92f;
        for(int i=0;i<5;i++){
            var p=center+X*(i*.655f-1.3f);
            float radius=.073f+i*.022f;
            GcStrip(p+Y*.064f,Y,radius,.128f,gcCast);
            if(!gcFar){GcStrip(p+Y*.192f,Y,radius*.52f,.16f,gcGold);GcRing(p+Y*.28f,Y,radius,.072f,.013f,gcIron);}
        }
    }
    void GcDraft(){
        int s=GcS;int n=gcFar?8:18;
        float direction=.31f*Sin(gcBay*1.73f);
        float at=-7+gcBay%3*1.4f;
        Vector3 Wind(float t,float u){
            float r=1.334f-.893f*t;
            return P(at+13.8f*t,8.2f-t*(.57f+.199f*gcBay)+.322f*Sin(5*t)+Cos(u)*r,s*.449f+Sin(u)*r+direction*6*t*t);
        }
        for(int j=0;j<7;j++)for(int i=0;i<n;i++){
            float t=j/7f;float a=i*PI*2/n;float b=(i+1)*PI*2/n;
            Face(Wind(t,a),Wind(t,b),Wind(t+1/7f,b),Wind(t+1/7f,a),j%2==0?GcMat("E26526",7):GcMat("FBE4BE",7));
        }
        var eye=P(at-1.83f,8.2f,s*.449f);
        GcRod(eye,eye+Y*3.3f,.072f,gcIron);
        GcRing(P(at,8.2f,s*.449f),X,1.39f,.142f,.091f,gcGold);
        for(int i=0;i<6;i++)GcRod(eye,Wind(0,i*PI/3),.024f,gcIron);
        for(int i=0;i<3;i++){
            float x=(i-1)*6.26f;
            var p=P(x,0,5.66f*s);
            foreach(int h in sides){
                var a=p+X*h*2.991f;
                Beam(a,a+Y*6.71f,.17f,.21f,gcIron);
                Beam(a-Z*1.41f*s,a+Y*2.367f,.15f,.14f,gcCast);
            }
            for(int j=0;j<4;j++){
                var axle=p+Y*(1.27f+j*1.477f);
                float angle=.596f+.297f*Cos((gcBay*3+i)*.56f+j*.24f);
                var wing=(Y*Cos(angle)+Z*s*Sin(angle))*.801f;
                var q=axle-X*2.92f;var r=axle+X*2.92f;
                Beam(axle-wing,axle+wing,5.76f,.124f,j%2==0?gcGold:gcCast);
                if(!gcFar){
                    GcRod(q-wing,r-wing,.053f,gcPale);
                    GcRod(q+wing,r+wing,.051f,gcIron);
                    for(int v=-1;v<=1;v++)GcRod(axle-wing+X*v*1.44f,axle+wing+X*v*1.44f,.038f,gcIron);
                    GcRod(q-X*.254f,r+X*.254f,.091f,gcRed);
                }
            }
        }
        var bench=P(.9f,0,-4.81f*s);
        GcBench(bench,6,true);GcBench(bench+X*6.4f,4.44f);
        for(int j=0;j<3;j++){
            var p=bench+X*(j-1)*2+Y*.91f;
            var top=p+Y*(.47f+j*.23f);
            GcStrip(p+Y*.054f,Y,.213f,.109f,gcIron);GcRod(p,top,.038f,gcGold);
            for(int k=0;k<4;k++){
                var u=FleRay(k*PI*.5f+j*.67f);var v=Vector3.Cross(Y,u);
                var bowl=top+u*(.32f+.07f*j);
                GcRod(top,bowl,.022f,gcCast);
                Drum(bowl,bowl+v*.157f,.159f,.042f,gcGold,gcFar?5:12,false);
                if(!gcFar)GcRing(bowl,v,.162f,.025f,.018f,gcRed,10);
            }
        }
    }

    void GcBaths(){
        int s=GcS;
        var tile=GcMat(gcBay<4?"2D9291":"287979",5);
        var red=GcMat("D9402B",7);
        for(int k=-2;k<=2;k++){
            var p=P(k*4.09f,0,s*5.36f);
            var z=Z*s;
            var c=p+Y*2.49f;
            Block(p+z*.739f+Y*2.15f,4.085f,4.3f,.114f,gcInk);
            foreach(int t in sides){
                Block(p+X*t*1.624f+Y*1.25f,.838f,2.5f,1.37f,tile);
                Block(p+X*t*1.624f+Y*.19f,.84f,.38f,1.45f,gcBlue);
            }
            GcArc(c,Z,0,PI,1.205f,.838f,1.37f,tile,GcN);
            GcArc(c-z*.698f,Z,0,PI,1.198f,.116f,.086f,gcGlass,GcN);
            var bar=p+Y*2.746f-z*.328f;
            GcRod(bar-X*1.31f,bar+X*1.31f,.042f,gcGold);
            bool open=(gcBay+k)%3==0;
            int folds=gcFar?5:18;
            float w=open?.67f:2.21f;
            Vector3 Fold(int j,float h)=>bar+X*(w*j/folds-1.1f)-Y*h+z*(.078f*Cos(PI*j));
            for(int j=0;j<folds;j++){
                var col=GcMat(j%4==1?(gcBay%2==0?"38779B":"AC5951"):j%2==1?"D2BF9E":"FFF2CB",7);
                Face(Fold(j,.076f),Fold(j+1,.076f),Fold(j+1,2.52f),Fold(j,2.52f),col);
                if(!gcFar&&j%2==0)GcRod(Fold(j,.08f),Fold(j,0)-z*.078f,.022f,gcCast);
            }
            if(open){
                for(int j=0;j<3;j++){
                    var a=p+Y*(.42f+.622f*j)+z*.46f+X*.356f;
                    Block(a,1.55f,.075f,.556f,gcOak);
                    if(!gcFar)for(int i=0;i<=j;i++)Block(a+Y*(.1f+.136f*i),.84f,.126f,.48f,i==1?gcBlue:gcPale);
                }
            }
        }
        for(int k=-1;k<=1;k++){
            var p=P(k*6.78f,0,-s*4.56f);
            GcBench(p,5.18f);
            var q=p-Z*s*.38f;
            foreach(int h in sides)Beam(q+X*h*2.31f,q+X*h*2.31f+Y*2.64f,.084f,.13f,gcIron);
            for(int i=0;i<4;i++)Block(q+Y*(.62f+.141f*i),5.06f,.128f,.095f,gcCedar);
            GcRod(q-X*2.436f+Y*2.56f,q+X*2.436f+Y*2.56f,.058f,gcGold);
            var ring=q+Y*2.024f+Z*s*.152f;
            if(k==0||gcBay%3==0){
                GcRing(ring,Z,.544f,.205f,.185f,red);
                if(!gcFar)for(int i=0;i<4;i++)GcArc(ring,Z,i*PI*.5f+.52f,i*PI*.5f+1.01f,.342f,.218f,.212f,gcPale,4);
            }
            foreach(int e in sides){
                var u=q+Y*2.56f+X*(1.562f+.148f*Sin(gcBay+e+k))*e;
                for(int f=0;f<(gcFar?1:6);f++){
                    int n=gcFar?1:6;
                    Vector3 Towel(int j,float t)=>u+Z*s*(.106f+.039f*Cos(j*PI)+t*t*.177f)+X*((j/(float)n-.5f)*(.744f+.084f*t)+.094f*e*t)-Y*(1.172f*t+.033f*Sin(f*1.3f)*t-.054f);
                    for(int j=0;j<6;j++)Face(Towel(f,j/6f),Towel(f+1,j/6f),Towel(f+1,(j+1)/6f),Towel(f,(j+1)/6f),j%2==0?gcPale:e==1?red:gcBlue);
                }
                Block(u+Y*.065f,.772f,.05f,.241f,gcPale);
            }
        }
    }
    void GcBowl(Vector3 p,float r,Color c){
        var q=p+Y*r*.836f;
        Drum(p,q,r*.51f,r,c,gcFar?6:12,false);
        if(!gcFar){
            GcRing(q,Y,r*1.024f,r*.123f,.022f,gcPale,12);
            Bar(p,p+Y*.019f,r*.53f,gcDark,12);
        }
    }
    void GcPots(){
        int s=GcS;
        int count=gcBay>=3&&gcBay<=6?3:2;
        for(int k=0;k<count;k++){
            var p=P((k-(count-1)*.5f)*7.09f,0,s*4.76f);
            float height=5.39f+.65f*Cos(gcBay+k);
            bool cut=(gcBay+k)%2==1;
            var profile=new[]{new Vector2(2.66f,0),new Vector2(2.67f,2.9f),new Vector2(2.42f,3.83f),new Vector2(1.07f,height),new Vector2(.72f,6.6f),new Vector2(.66f,8.43f)};
            Vector3 Pt(float a,int j,float v=0)=>p+(X*Sin(a)-Z*s*.58f*Cos(a))*(profile[j].x-v)+Y*profile[j].y;
            int n=gcFar?10:24;
            for(int j=0;j<5;j++){
                float gap=j==0||j<3&&cut?(cut?.997f:.428f):0;
                for(int i=0;i<n;i++){
                    float a=Lerp(gap,2*PI-gap,i/(float)n),b=Lerp(gap,2*PI-gap,(i+1f)/n);
                    Face(Pt(a,j),Pt(b,j),Pt(b,j+1),Pt(a,j+1),gcBrick);
                    if(gap>0&&(i==0||i==n-1)){
                        float t=i==0?a:b;
                        Face(Pt(t,j),Pt(t,j+1),Pt(t,j+1,.27f),Pt(t,j,.27f),gcLime);
                    }
                }
            }
            GcRing(p+Y*8.36f,Y,.737f,.247f,.145f,gcCast);
            if(!gcFar)for(int i=0;i<4;i++)GcRing(p+Y*(6.76f+i*.414f),Y,.745f,.075f,.11f,gcIron,12);
            Block(p+Y*.25f,2.96f,.49f,1.64f,gcInk);
            if(cut){
                for(int j=0;j<5;j++){
                    var t=p+Y*(.66f+j*.82f);
                    float w=j==4?2.69f:4.04f;
                    Block(t,w,.107f,1.48f,gcBrick);
                    int m=j==4?3:5;
                    for(int h=0;h<m;h++)GcBowl(t+Y*.054f+X*(h-(m-1)*.5f)*.766f-Z*s*.32f,.317f+.04f*Sin(j+h),h==j?gcGlass:gcPale);
                }
            }else{
                Block(p+Y*1.42f+Z*s*.695f,2.3f,2.83f,.115f,gcInk);
                for(int j=0;j<6;j++)Block(p+Y*(.57f+j*.33f)-Z*s*.64f,1.96f,.182f,.44f,j<2?gcGlow:gcDark);
            }
        }
        var bench=P(0,0,-s*4.56f);
        GcBench(bench,9.44f,true);
        for(int j=-4;j<=4;j++){
            var a=bench+Y*.918f+X*j*.968f;
            float r=.206f+.144f*(.5f+.5f*Cos(j*4+gcBay));
            GcBowl(a,r,j%3==0?gcGlass:gcLime);
            if(!gcFar)for(int h=1;h<=Abs(j);h++)GcBowl(a+Y*r*.194f*h,r,gcPale);
        }
        GcBench(bench+X*7.91f,4.62f);
    }
    void GcChains(){
        int s=GcS;
        for(int k=-2;k<=2;k++){
            float h=3.85f+1.56f*Sin(k*1.33f+gcBay*.53f);
            float r=1.19f+.327f*Sin(k+gcBay*.63f);
            var p=P(k*4.16f,0,4.762f*s);
            var c=p+Y*h;
            GcRod(p,c,.119f,gcCast);
            GcStrip(p+Y*.19f,Y,.39f,.38f,gcIron);
            int n=gcFar?10:40;
            Vector3 Flute(int j,float t){
                var u=FleRay(j*2*PI/n);
                float v=j%2==0?1:.941f;
                return c+u*r*(.152f+t*.848f)*v-Y*(r*1.42f*Pow(1-t,1.74f));
            }
            int m=gcFar?2:5;
            for(int i=0;i<n;i++){
                for(int j=0;j<m;j++){
                    float a=j/(float)m,b=(j+1f)/m;
                    Face(Flute(i,a),Flute(i+1,a),Flute(i+1,b),Flute(i,b),i%2==0?gcPatina:gcMatteGreen);
                }
                if(!gcFar)Face(Flute(i,1),Flute(i+1,1),Flute(i+1,1)-Y*.056f,Flute(i,1)-Y*.056f,gcGold);
            }
            GcStrip(c-Y*r*1.414f,Y,r*.198f,.152f,gcGold);
            GcRod(c,c+Y*(11.41f-h),.032f,gcIron);
            for(float d=h+.807f;d<10.23f;d+=1.12f){
                var a=p+Y*d;
                Drum(a,a+Y*.436f,.069f,.27f,gcGold,gcFar?5:9,false);
                if(!gcFar)GcRing(a+Y*.422f,Y,.274f,.043f,.026f,gcGlass,9);
            }
        }
        for(int k=-2;k<=2;k++){
            var p=P(k*4.041f,0,-s*4.732f);
            if((k+gcBay)%4==0&&k!=0){GcBench(p,3.4f);continue;}
            Drum(p,p+Y*.724f,.708f,.91f,gcOak,12);
            GcStrip(p+Y*.69f,Y,.933f,.095f,gcIron);
            GcStrip(p+Y*.741f,Y,.841f,.038f,gcDark);
            int n=gcFar?7:18;
            for(int i=0;i<n;i++){
                float a=i*2.397f+k;
                var u=FleRay(a);var v=Vector3.Cross(Y,u);
                var b=p+Y*.753f+u*.21f;
                var top=b+u*(.53f+.57f*Sin(a*5))+Y*(.902f+.581f*Cos(i*4+gcBay));
                var tip=top+u*.32f-Y*.47f;
                var color=GcMat(i%2==0?"89AA48":"3D8049");
                Face(b,top+v*.184f,top+Y*.117f,top-v*.184f,color);
                Face(tip,top-v*.184f,top+Y*.117f,top+v*.184f,color);
                if(i%4!=1||gcFar)continue;
                var t=top+Y*.191f;
                GcRod(b,t,.019f,gcBlue);
                for(int j=0;j<6;j++){
                    var x=FleRay(j*PI/3);
                    Face(t,t+x*.09f+Vector3.Cross(Y,x)*.072f,t+x*.155f+Y*.086f,t+x*.09f-Vector3.Cross(Y,x)*.072f,GcMat(i==5?"FFAB74":"F9BCD9"));
                }
                GcStrip(t,Y,.059f,.096f,gcGlow);
            }
        }
    }
    Color gcMatteGreen=>GcMat("24685A",2);
    void GcLoom(){
        var dyes=new[]{"69263F","9E2C4A","BB3646","CF3C2F","E45736","E47432","F89438","F8B549","FFCC69","F6DA97","FFE9B2"};
        int s=GcS;
        foreach(int t in sides){
            var a=P(t*8.889f,9.94f,0);
            GcRod(a-Z*4.06f,a+Z*4.06f,.139f,gcOak);
            foreach(int e in sides)GcRod(a+Z*e*3.94f,a+Z*e*3.94f+Y*1.471f,.071f,gcIron);
        }
        int n=gcFar?7:19;
        for(int i=-3;i<=3;i++){
            float sag=4.471f-.344f*Abs(i)+.375f*Cos(gcBay*.91f+i);
            var dye=GcMat(dyes[gcBay+(i%2==0?1:0)],7);
            Vector3 Cloth(float x,float z){
                float f=1-x*x;
                return P(x*8.89f,9.944f-f*(sag+.183f*Sin(7*z+i+x*2)+.051f*Sin(x*17+i)),i*1.052f+z*.929f+s*.478f*f*Sin(x*4+i*.3f));
            }
            int w=gcFar?1:6;
            for(int l=0;l<w;l++)for(int j=0;j<n;j++){
                float x=j*2f/n-1,y=x+2f/n;
                float z=l/(float)w-.5f,q=z+1f/w;
                Face(Cloth(x,z),Cloth(y,z),Cloth(y,q),Cloth(x,q),l==5?GcMat("FFB962",7):dye);
            }
        }
        foreach(int e in sides){
            var p=P(e*3.71f,0,4.819f*e*s);
            float h=e==1?3.27f:2.01f;
            foreach(int t in sides){
                var q=p+X*t*3.26f;
                foreach(int f in sides)Beam(q+Z*f*.992f,q+Y*(h+.44f),.159f,.149f,gcDark);
                GcRod(q-Z*1.076f+Y*.31f,q+Z*1.076f+Y*.31f,.058f,gcGold);
            }
            foreach(float v in new[]{h,.577f})GcRod(p+Y*v-X*3.429f,p+Y*v+X*3.429f,.094f,gcCedar);
            for(int j=-6;j<=6;j++){
                var q=p+X*j*.472f;
                int id=Clamp(gcBay+j/3,0,10);
                var c=GcMat(dyes[id],7);
                for(int f=-1;f<=1;f+=2){
                    var a=q+(Y*.576f+Z*f*.092f);var b=q+Y*h+Z*f*.113f;
                    Face(a-X*.186f,a+X*.186f,b+X*.186f,b-X*.186f,c);
                    if(!gcFar)Face(a-X*.011f+Z*f*.023f,a+X*.011f+Z*f*.023f,b+X*.011f+Z*f*.023f,b-X*.011f+Z*f*.023f,gcPale);
                }
                if(!gcFar)GcStrip(q+Y*h,X,.121f,.381f,c);
            }
            var b0=P(-e*5.45f,0,4.41f*s*e);
            GcBench(b0,5.22f,true);
            for(int j=-3;j<=3;j++){
                var q=b0+X*j*.64f+Y*.911f;
                float a=.31f+.218f*Cos(j*.491f+gcBay);
                GcStrip(q+Y*(a*.5f+.047f),Y,.167f,a,GcMat(dyes[Clamp(gcBay+j,0,10)],7));
                foreach(float v in new[]{.031f,a+.068f})GcStrip(q+Y*v,Y,.204f,.061f,gcCedar);
            }
        }
    }
    void GcChime(Vector3 p,float r,bool cut){
        var shape=new[]{new Vector2(1,0),new Vector2(.975f,.144f),new Vector2(.843f,.231f),new Vector2(.674f,.58f),new Vector2(.546f,1.446f),new Vector2(.471f,1.61f),new Vector2(.21f,1.682f),new Vector2(.088f,1.716f)};
        int n=gcFar?8:r<.6f?11:26;
        float gap=cut?.984f:0;
        Vector3 A(float a,int j,float d=0)=>p+r*((X*Sin(a)-Z*GcS*Cos(a))*(shape[j].x-d)+Y*shape[j].y);
        for(int i=0;i<n;i++){
            float a=Lerp(gap,PI*2-gap,i/(float)n),b=Lerp(gap,PI*2-gap,(i+1f)/n);
            for(int j=0;j<7;j++){
                Color color=j==0||j==4?gcGold:gcBay<5?gcCast:gcPatina;
                Face(A(a,j),A(b,j),A(b,j+1),A(a,j+1),color);
                if(gcFar||r<.6f)continue;
                Face(A(a,j,.074f),A(a,j+1,.074f),A(b,j+1,.074f),A(b,j,.074f),gcCast);
                if(j==0)Face(A(a,0),A(a,0,.074f),A(b,0,.074f),A(b,0),gcGold);
                if(cut&&(i==0||i==n-1)){
                    float t=i==0?a:b;
                    Face(A(t,j),A(t,j+1),A(t,j+1,.074f),A(t,j,.074f),gcPale);
                }
            }
        }
        GcRod(p-Y*r*.16f,p+Y*r*1.84f,r*.09f,gcIron);
        GcStrip(p+Y*r*.09f,Y,r*.179f,r*.241f,gcGold);
    }
    void GcBronze(){
        int s=GcS;
        for(int k=-1;k<=1;k++){
            float r=k==0?1.57f:1.06f+.266f*Cos(gcBay);
            var c=P(6.81f*k,5.67f+.715f*Sin(gcBay+k),s*4.69f);
            foreach(int e in sides){
                var u=c+X*2.376f*e;
                Beam(u,u-Y*u.y,.229f,.31f,gcDark);
                Beam(u-Y*1.355f,u-X*e*1.35f,.182f,.16f,gcOak);
                Beam(u-Y*(u.y-2.15f),u-Y*u.y-Z*s*1.338f,.169f,.192f,gcCast);
            }
            Beam(c-X*2.76f,c+X*2.76f,.466f,.41f,gcCedar);
            GcChime(c-Y*r*1.81f,r,k==0);
            var q=c-Y*(c.y-.026f);
            GcArc(q,Z,0,PI,r*.73f,.249f,.92f,gcBrick,GcN);
            if(!gcFar)for(int j=0;j<=12;j++){
                float a=j*PI/12;
                var t=q+(X*Cos(a)+Y*Sin(a))*(r*.73f+.124f);
                GcRod(t-Z*.49f,t+Z*.49f,.051f,gcGold);
            }
        }
        var b=P(0,0,-s*4.61f);
        GcBench(b,7.9f,true);
        foreach(int t in sides)Beam(b+X*t*3.68f,b+X*t*3.68f+Y*2.45f,.114f,.122f,gcIron);
        GcRod(b-X*3.83f+Y*2.409f,b+X*3.83f+Y*2.409f,.088f,gcGold);
        for(int k=-4;k<=4;k++){
            float r=.26f+.024f*k*s;
            GcChime(b+X*k*.744f+Y*(2.4f-1.81f*r),r,false);
        }
        GcBench(b-X*7.46f,4.84f);
    }
    void GcLens(){
        int s=GcS;
        for(int k=-1;k<=1;k++){
            int side=k==0?-s:s;
            float r=k==0?2.644f:1.587f+.458f*Cos(gcBay+k);
            var p=P(k*7.05f,0,4.73f*side);
            var c=p+Y*(1.191f+r);
            var u=-Z*side;
            Beam(c-Y*r-Y*.12f,c-Y*r*.65f,.66f,.76f,gcIron);
            Beam(c-Y*(r+.117f)-X*.76f*r,c-Y*(r+.117f)+X*.76f*r,.63f,.244f,gcCast);
            foreach(int t in sides){
                var leg=p+X*t*r*.735f;
                Beam(leg,leg+Y*(c.y-r*.61f),.181f,.249f,gcIron);
                Beam(leg+Z*1.234f*t,leg+Y*1.61f,.161f,.174f,gcGold);
                GcRod(c+X*t*r*.88f,c+X*t*r*1.146f,.135f,gcCast);
            }
            GcStrip(c,Z,r,.576f,gcIron);
            GcRing(c,Z,r+.061f,.68f,.115f,gcGold);
            int n=gcFar?4:9;
            for(int j=1;j<=n;j++){
                float a=(j-.5f)/n;
                float w=r*.79f/n;
                float b=.19f*r+j*w;
                var d=c+u*(.301f+.483f*(1-a*a));
                Drum(d-u*.064f,d+u*.067f,b,b-w,k==0?gcGlass:GcMat("FFC675",4),gcFar?10:32,false);
                GcRing(d-u*.075f,u,b,.15f,.026f,gcWet,gcFar?10:32);
            }
            GcStrip(c+u*.546f,Z,r*.194f,.612f,gcMilk);
            if(!gcFar){
                GcRing(c+u*.853f,Z,r*.182f,.064f,.046f,gcGold);
                for(int j=0;j<8;j++){
                    var t=c+(X*Cos(j*PI/4)+Y*Sin(j*PI/4))*r+u*.333f;
                    GcRod(t,t+u*.065f,.054f,gcPale);
                }
            }
        }
        var bench=P(0,0,s*4.44f);
        GcBench(bench,5.96f,true);
        for(int j=-2;j<=2;j++){
            var p=bench+X*j*1.079f+Y*.916f;
            float h=.446f+.163f*Cos(gcBay+j);
            GcStrip(p+Y*.059f,Y,.247f,.118f,gcIron);
            GcStrip(p+Y*(.116f+h*.5f),Y,.184f,h,j==0?gcMilk:gcGlass);
            Drum(p+Y*(.116f+h),p+Y*(.266f+h),.288f,.109f,gcCast,GcN);
            if(!gcFar){
                GcRing(p+Y*(.342f+h),Z,.112f,.044f,.024f,gcGold);
                for(int k=0;k<6;k++){
                    var a=p+FleRay(k*PI/3)*.201f;
                    GcRod(a,a+Y*(.131f+h),.019f,gcGold);
                }
            }
        }
        GcBench(P(6.7f,0,-s*4.45f),4.86f);
    }
    [MenuItem("Tools/Nightjar/Check Galleries")]
    static void GcCheck(){
        HpClean();
        if(SceneManager.GetActiveScene().path!=GcScene)throw new Exception("Open Galleries");
        Physics.SyncTransforms();
        var rows=new List<string>{"gate\tbay\tz\terror\tobstacle"};
        var counts=new List<string>();
        for(int i=1;i<=8;i++){
            float len=(GcB(i)-GcA(i))*.1f;
            int n=CeilToInt(10*len/.195f);
            int fail=0,checks=0;
            void Test(float b,float z){
                var q=GcPos(i,b,z);
                if(i==6&&b<0)q.y=146.5f;
                if(i==6&&b>=0&&b*len<=6.2f)q.y+=GcSill(b*len);
                bool ok=Physics.Raycast(q+Y*.295f,-Y,out var h,.615f,~0,QueryTriggerInteraction.Ignore);
                float delta=ok?h.point.y-q.y:-99;
                var hit=Physics.OverlapCapsule(q+Y*.343f,q+Y*1.938f,.256f,~0,QueryTriggerInteraction.Ignore);
                checks++;
                if(!ok||Abs(delta)>.071f||h.normal.y<.8f||hit.Length>0){
                    fail++;
                    rows.Add($"{seaCalls[i]}\t{b:F4}\t{z:F2}\t{delta:F3}\t{string.Join("|",hit.Select(t=>t.name))}");
                }
            }
            foreach(float z in new[]{-2.35f,-1.175f,0,1.175f,2.35f})
                for(int j=-2;j<=n+2;j++)Test(j*10f/n,z);
            for(int j=0;j<10;j++)foreach(int side in sides)for(int k=0;k<=16;k++)Test(j+.5f,side*2.68f*k/16);
            counts.Add($"{seaCalls[i]} {checks} samples, {fail} failed");
        }
        File.WriteAllLines(GcOut+"/Checks.txt",counts);
        File.WriteAllLines(GcOut+"/Steps.tsv",rows);
        GcShots("After");
        HazePhotos("Details",GcOut,shot=>{
            int num=0;
            for(int i=1;i<=8;i++){
                float len=(GcB(i)-GcA(i))*.1f;
                int s=(i+4)%2==0?1:-1;
                Vector3 P0(float x,float y,float z)=>GcPos(i,4.5f+x/len,z,y);
                void View(string name,Vector3 a,Vector3 b,float f)=>shot((++num).ToString("00")+" "+seaCalls[i]+" "+name,a,b,f);
                View("Work",P0(7.52f,1.58f,-1.89f*s),P0(.4f,2.334f,4.72f*s),67);
                float x=i==1?3.8f:i==6?-3.71f:0;
                View("Hand",P0(x+2.58f,1.61f,-1.98f*s),P0(x,i==8?3.37f:1.454f,-4.65f*s),i==8?76:59);
                View("Above",P0(10.47f,1.62f,1.272f*s),P0(0,i<3||i==6?6.7f:3.66f,i==8?-3.64f*s:2.193f*s),68);
            }
        },24);
    }
 }
}
