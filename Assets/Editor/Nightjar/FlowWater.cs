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
    void FlPart(string name,string surface="concrete_moss",bool solid=true){
        var m=AssetDatabase.LoadAssetAtPath<Material>(RainDir+"/"+surface+".mat");
        if(!m||verts.Count==0)throw new Exception("Missing "+name);
        Mount(root,WorksMesh("Stairs "+name),m,Vector3.zero,solid);
    }
    void FlSurface(string label,float dx=0,float dz=0,bool spill=false){
        var m=WorksMesh("Running "+label);
        var p=m.vertices;var ns=m.normals;
        var uv=new Vector2[p.Length];var tan=new Vector4[p.Length];
        for(int j=0;j<p.Length;j++){
            var axis=spill&&Abs(ns[j].x)>.72f?Z:X;
            var u=Vector3.ProjectOnPlane(axis,ns[j]).normalized;
            uv[j]=new Vector2(Vector3.Dot(p[j],axis),spill?p[j].y:p[j].z);
            tan[j]=new Vector4(u.x,u.y,u.z,spill?Sign(Vector3.Dot(Vector3.Cross(ns[j],u),Y)):-1);
        }
        m.uv=uv;m.tangents=tan;EditorUtility.SetDirty(m);
        string folder=FlDir+"/Water/";
        var src=AssetDatabase.LoadAssetAtPath<Material>(folder+(spill?"Spill - Rain Overflow":"Head race")+".mat");
        if(!src||src.shader.name!=SurfaceShader)throw new Exception("Check source "+label);
        var file=folder+label+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!mat){
            mat=new Material(src){name=label};
            foreach(string t in new[]{"_WaterMap","_WaterMapMoments","_WaterMapHeights","_WaterMapShoreFix"})if(mat.HasProperty(t))mat.SetTexture(t,null);
            mat.SetOverrideTag("MochieWaterMap","");AssetDatabase.CreateAsset(mat,file);
        }
        if(!spill){
            mat.SetColor("_DepthTint",H("50978A"));
            mat.SetVector("_NormalMapScroll0",new Vector4(dx+.003f,dz+.012f,0,0));
            mat.SetVector("_NormalMapScroll1",new Vector4(dx*.7f-.006f,dz*.63f-.011f,0,0));
        }
        EditorUtility.SetDirty(mat);Mount(root,m,mat,Vector3.zero);
    }
    readonly List<(Vector3 a,Vector3 b,Vector3 dir,float low)> flFalls=new List<(Vector3,Vector3,Vector3,float)>();
    void FlDrops(){
        // A receding sheet with a torn lower edge, broad at the spill and broken at the foot.
        foreach(var v in flFalls){
            int n=CeilToInt((v.b-v.a).magnitude/.29f);
            for(int j=0;j<n;j++){
                var a=Vector3.Lerp(v.a,v.b,j/(float)n);var b=Vector3.Lerp(v.a,v.b,(j+1f)/n);
                float height=a.y-v.low+.08f;
                float throwDist=.72f*Sqrt(height)+R(-.13f,.15f);
                var drift=v.dir*throwDist;
                Vector3 Pt(Vector3 p,float t)=>p+drift*t-Y*height*t*t;
                float foam=R(.28f,.79f);
                for(int i=0;i<6;i++){
                    float t=i/6f,u=(i+1f)/6;
                    var c=new Color(.4f,Clamp01(foam*(i==0||i==5?1.55f:.85f)),.81f,.7f);
                    Face(Pt(a,t),Pt(b,t),Pt(b,u),Pt(a,u),c);
                }
                // White crests at the foot, where the upper sheet hits the receiving pool.
                var impact=Pt(a,1)+Y*.123f;
                var wash=Pt(b,1)+Y*.124f;
                // Keep the foam above the uppermost ripple.
                var feather=v.dir*R(.25f,1.14f);
                Face(impact, wash, wash+feather+Y*.044f, impact+feather*.71f,new Color(.75f,.92f,.84f,.7f));
                if(j%3!=0)continue;
                var q=Pt(a,1)+Y*.136f-v.dir*.13f;
                for(int k=0;k<3;k++){
                    var z=q+Horiz(R(0,6.28f))*R(.02f,.59f);
                    var tip=z+Y*R(.07f,.29f)+v.dir*.17f;var w=(b-a)*.36f;
                    Face(z-w,z+w,tip,tip,new Color(.58f,.91f,.73f,.66f));
                }
            }
        }
        FlSurface("Broken water",0,0,true);
    }
    void FlFeed(){
        var race=GameObject.Find("Rain Sluice").GetComponent<MeshRenderer>().sharedMaterial;
        if(!AssetDatabase.GetAssetPath(race).StartsWith(FlDir+"/"))throw new Exception("Protect original head race");
        race.SetVector("_NormalMapScroll0",new Vector4(-.19f,.015f,0,0));
        race.SetVector("_NormalMapScroll1",new Vector4(-.11f,-.009f,0,0));EditorUtility.SetDirty(race);
        float e=RunZ(1464),w=RunZ(1000);
        var caisson=GameObject.Find("Rain Planting caisson").GetComponent<MeshFilter>();
        var cut=new List<VoidSpace>{new VoidSpace(P(997,15.52f,w),P(1002,15.52f,w),3.22f,.47f,3)};
        var near=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Rain Planting caisson.asset");
        BoreBatch(caisson,near,cut,"Opening to the rain stairs");
        var far=caisson.transform.Find(FarTag).GetComponent<MeshFilter>();
        var record=FlOut+"/Far.txt";
        if(!File.Exists(record))File.WriteAllText(record,AssetDatabase.GetAssetPath(far.sharedMesh));
        BoreBatch(far,AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(record)),cut,"Distant rain sill");
        Block(P(999.65f,14.81f,w),1.76f,.56f,6.56f,stone);
        foreach(int i in sides){
            Block(P(999.7f,15,w+3.61f*i),2.41f,5.01f,.91f,slate);
            Block(P(999.7f,17.51f,w+3.61f*i),2.52f,.29f,1.18f,bone);
        }
        FlPart("Low sill");
        Vector3 G(float x)=>Vector3.Lerp(P(1243,29.57f,792),P(1461.8f,21.45f,e),InverseLerp(1243,1461.8f,x));
        var inlet=P(1240,30,789);var a=G(1243);var b=G(1461.8f);
        Bar(inlet,a,.47f,glaze,12);Bar(inlet,inlet+Y*.38f,.65f,bronze,14);
        Bar(a-X*.18f,a+X*.29f,.58f,bronze,12);
        Beam(a-Y*.54f,b-Y*.54f,2.51f,.38f,gun);
        Block(a-X*.13f,.27f,1.34f,2.7f,gun);
        foreach(int i in sides){
            var d=Z*1.17f*i;
            Beam(a+d,b+d,.24f,1.12f,glaze);
            Beam(a+d+Y*.52f,b+d+Y*.52f,.3f,.13f,bronze);
            for(int j=0;j<64;j++){
                var q=Vector3.Lerp(a,b,j/64f)+d;
                Block(q,.15f,1.33f,.33f,gun);
            }
        }
        foreach(float x in new[]{1247,1269,1291,1313,1335,1357,1381,1403,1425,1446,1462}){
            var q=G(x)-Y*.83f;
            var foot=P(x,14.42f,q.z);
            Drum(foot-Y,q-Y*1.2f,.57f,.38f,gun,9);
            Beam(q-Z*1.71f,q+Z*1.71f,.5f,.4f,bronze);
            foreach(int i in sides){
                Beam(q-Y*2.81f,q+Z*1.45f*i,.32f,.31f,glaze);
                if(x!=1462)Beam(q-Y*3.34f,q+X*3*i+Y*.11f,.18f,.24f,gun);
            }
            Bar(q-Y*2.93f,q-Y*2.63f,.55f,bronze,10);
        }
        var branch=G(1381);var end=P(1381,22.45f,812.39f);
        Bar(branch,end,.33f,glaze,12);
        for(int j=0;j<=5;j++){
            var q=Vector3.Lerp(branch,end,j/5f);Bar(q-Z*.1f,q+Z*.1f,.43f,bronze,12);
        }
        Bar(end-X*3.55f,end+X*2.89f,.418f,gun,12);
        foreach(int i in sides){
            var q=end+X*2.55f*i;
            Beam(q,q+Z*1.04f-Y*.84f,.34f,.4f,bronze);
        }
        // Grating below the curtain, with a shallow rill cut across the path into the race.
        Block(P(1380.6f,16.54f,810.7f),6.7f,.1f,1.43f,glaze);
        for(int j=0;j<27;j++)Block(P(1377.48f+.242f*j,16.6f,810.64f),.083f,.08f,1.49f,bronze);
        float outZ=RunZ(1381)+7.1f;
        foreach(int t in sides)Beam(P(1381+t*.54f,16.56f,810.32f),P(1381+t*.54f,16.56f,outZ),.12f,.16f,gun);
        Block(P(1381,16.49f,(outZ+810)/2),1.14f,.13f,810-outZ,glaze);
        var gate=P(999.7f,18.92f,w);
        Bar(gate-Z*4,gate+Z*4,.165f,bronze,12);
        foreach(int i in sides){
            var k=gate+Z*3.58f*i;
            Bar(k-Y*1.41f,k+Y*.25f,.24f,gun);
            Bar(k-Z*.41f,k+Z*.41f,.46f,bronze,12);
            Bar(k-Y*.25f,k-Y*2.18f,.063f,iron);
        }
        Block(gate-Y*.85f,.16f,1.31f,6.48f,glaze);
        foreach(int i in sides)Block(gate-Y*(.85f+.61f*i),.29f,.14f,6.61f,bronze);
        for(int j=-3;j<=3;j++)Block(gate-Y*.85f+Z*j,.21f,1.22f,.093f,gilt);
        FlPart("High line","copper");
        var ford=P(1381,16.58f,outZ);
        Face(ford-X*.51f,ford-X*.51f+Z*(810.22f-outZ),ford+X*.51f+Z*(810.22f-outZ),ford+X*.51f,tide);
        FlSurface("Bywash rill",0,-.27f);flFalls.Add((ford-X*.5f,ford+X*.5f,-Z,15.52f));
        // Turn the elevated east-running flume back over the sill into the west-running river.
        foreach(int s in sides){
            var pad=P(1461.15f,16.51f,e+s*4.03f);
            for(int j=0;j<9;j++){
                var p=pad+Z*s*.58f*j-X*R(.19f,1.25f);
                RockBud(p-Y*.94f,R(.62f,1.31f),R(.47f,1.91f),H("768676"));
            }
        }
        FlPart("Scour stones","mossy_rock");
        foreach(int s in sides)for(int j=0;j<12;j++){
            var p=P(1460.72f-R(.21f,.99f),15.58f,e+s*(4.17f+.49f*j));
            RainFern(p,R(1.3f,2.28f),j%4==0);
        }
        FlPart("Spray ferns","fern",false);
        Block(P(1462.35f,17.53f,e),3.31f,6.66f,8.8f,slate);
        foreach(int i in sides){
            Block(P(1462.32f,21.39f,e+4.11f*i),3.42f,1.47f,.64f,stone);
            Block(P(1460.88f,17.71f,e+3.86f*i),1.42f,7.77f,1.1f,stone);
            Block(P(1460.88f,21.62f,e+3.86f*i),1.61f,.34f,1.32f,bone);
        }
        Block(P(1463.86f,21.22f,e),.57f,1.62f,8.6f,stone);
        FlPart("Header and cheek stones");
        Face(a-Z*1.08f,a+Z*1.08f,b+Z*1.08f,b-Z*1.08f,tide);
        FlSurface("Raised flume",.34f,0);
        var h=P(1460.57f,21.28f,e);
        Face(h-Z*3.85f,h+Z*3.85f,h+Z*3.85f+X*3.08f,h-Z*3.85f+X*3.08f,tide);
        FlSurface("Head lip",-.21f);
        flFalls.Add((h+Z*3.47f,h-Z*3.47f,-X,15.52f));
        Loop("High spill","Runoff",h-Y*5,5,45,.7f,.79f);
        var lip=P(998.77f,15.52f,w);
        Face(lip-Z*3.21f,lip+Z*3.21f,lip+Z*3.21f+X*1.23f,lip-Z*3.21f+X*1.23f,tide);
        FlSurface("Tail lip",-.31f);
        flFalls.Add((lip+Z*3.16f,lip-Z*3.16f,-X,13.6f));
        Loop("Tail spill","Runoff",lip-Y,4,37,.65f,.97f);
    }
 }
}
