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

    static readonly string[] byTitles={"Chartmakers","Long gauge","Tea in the lee","The retired casts"};
    [MenuItem("Tools/Nightjar/Build Soundings")]
    static void ByBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=ByScene||!File.Exists(ByOut+"/Climb.tsv"))throw new Exception("Survey Soundings first");
        var old=GameObject.Find("/"+ByName);
        if(old){
            File.Copy(ByScene,"Library/NightjarReview/Soundings "+DateTime.UtcNow.Ticks+".unity");
            Object.DestroyImmediate(old);
        }
        var k=new Keelhouse{byCoat=ByMaterial(),root=new GameObject(ByName).transform};
        k.BySpans();k.ByInstallCasts();
        for(int j=0;j<4;j++)k.ByPair(byTitles[j],far=>k.ByCabinet(j,far),true,74);
        var field=k.SunField(ByDir+"/Side light.asset",1024,4096,-125,1610,520,1900,20,680,new Vector2(1,0));
        k.byCoat.SetTexture("_Field",field);EditorUtility.SetDirty(k.byCoat);
        CheckReachModels(s);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Soundings");
        ByCheck();
    }
    [MenuItem("Tools/Nightjar/Check Soundings")]
    static void ByCheck(){
        HpClean();var s=SceneManager.GetActiveScene();var rt=GameObject.Find("/"+ByName);
        if(s.path!=ByScene||!rt)throw new Exception("Open Soundings");
        CheckReachModels(s);Physics.SyncTransforms();
        var rows=new List<string>{"section\talong\tlane\tx\ty\tz\tissues"};int total=0,issues=0;
        var summary=new List<string>();
        for(int i=0;i<9;i++){
            float start=i==0?-1551:0,end=i==0?-411:i<5?1:6.01f;
            int steps=i==0?2280:i<5?157:25;
            float length=0,maxGrade=0;
            foreach(float lane in new[]{-.71f,0,.71f}){
                Vector3 prev=Vector3.zero;
                for(int j=0;j<=steps;j++){
                    total++;float t=Lerp(start,end,j/(float)steps);var p=ByFloor(i,t,lane);
                    var hits=Physics.RaycastAll(p+Y*.364f,-Y,.668f,~0,QueryTriggerInteraction.Ignore)
                        .Where(h=>h.normal.y>.82f).OrderBy(h=>h.distance).ToArray();
                    var faults=new List<string>();
                    if(hits.Length==0)faults.Add("gap");else{
                        p=hits[0].point;
                        foreach(var h in Physics.OverlapCapsule(p+Y*.32f,p+Y*1.686f,.236f,~0,QueryTriggerInteraction.Ignore))faults.Add(h.name);
                        if(lane==0&&j>0){
                            length+=Vector3.Distance(prev,p);
                            float grade=Atan2(Abs(p.y-prev.y),Vector3.ProjectOnPlane(p-prev,Y).magnitude)*Rad2Deg;
                            maxGrade=Max(grade,maxGrade);
                            if(Abs(p.y-prev.y)>.271f)faults.Add("step");
                        }
                        if(lane==0)prev=p;
                    }
                    if(faults.Count>0)issues++;
                    rows.Add($"{i}\t{t:F4}\t{lane:F2}\t{p.x:F3}\t{p.y:F3}\t{p.z:F3}\t"+string.Join("|",faults));
                }
            }
            summary.Add($"Section {i}   {length:F2} m   steepest sample {maxGrade:F2} degrees");
        }
        File.WriteAllLines(ByOut+"/Treads.tsv",rows);
        summary.Add($"{total} standing tests   {issues} flagged");
        var rail=new List<string>();Clearance(SaltLine(),rail);
        File.WriteAllLines(ByOut+"/Track.txt",rail);
        var fs=rt.GetComponentsInChildren<MeshFilter>();
        var low=fs.Where(f=>f.name==FarTag).ToArray();var high=fs.Except(low).ToArray();
        summary.Add($"{high.Length} near or fixed meshes, {low.Length} distant meshes");
        summary.Add($"Near {high.Sum(f=>ReachCount(f.sharedMesh))} triangles, far including fixed {low.Concat(high.Where(f=>!f.GetComponent<LODGroup>())).Sum(f=>ReachCount(f.sharedMesh))}");
        File.WriteAllLines(ByOut+"/Walk.txt",summary);
        ByViews("After");ByDetail();
    }
    static void ByDetail(){
        HazePhotos("Walk",ByOut,s=>{
            void Eye(string name,float z,float side,float tz,float offset,float h,float fov=74)=>s(name,ByWalk(z,side,1.66f),ByWalk(tz,offset,h),fov);
            s("01 From Crown",ByRoad(-1564,-8,1.76f),ByWalk(-1520,0,3),67);
            s("02 The first bridge",ByLink(-1548,.83f)+Y*1.66f,ByWalk(-1529,0,2),71);
            Eye("03 The archive",-1542,-1,-1508,6,5);
            Eye("04 Tidal mouth",-1491,-1,-1464,11,6);
            Eye("05 Two bays",-1437,-1,-1397,9,10);
            Eye("06 The strait",-1358,-1,-1340,18,11,80);
            Eye("07 At the rim",-1264,-1,-1264,19,10,84);
            Eye("08 Looking back",-1128,-1,-1181,9,9);
            Eye("09 Down to the yokes",-991,-1,-1030,9,7);
            Eye("10 Opening",-884,-.9f,-842,12,7);
            Eye("11 Tea",-809,-1,-792,-7,1);
            Eye("12 Up to winter",-704,-1,-647,13,16);
            Eye("13 Three rivers",-641,-1,-629,21,13,87);
            Eye("14 High water",-565,-1,-565,15,9,84);
            Eye("15 Home port",-461,-1,-486,14,8);
            s("16 From Lantern",ByRoad(-406,-7,1.66f),ByWalk(-447,0,3),72);
            for(int j=0;j<4;j++){
                var q=ByWalk(byRooms[j],-8.29f,.05f);float near=j==2?2.93f:0;
                s((17+j)+" "+byTitles[j],q+P(5.73f,1.62f,1.63f),q+P(-.6f,1.28f,0),78);
                s((21+j)+" Miniature",q+P(.94f,1.67f,near-.19f),q+P(-.62f,1.026f,near),70);
            }
            s("27 At the tea bench",ByWalk(-801,-11.84f,1.35f)-Z*2.62f,ByWalk(-801,-12.68f,.65f)-Z*1.54f,64);
            s("28 The chartmaker’s view",ByWalk(-1497,-10.65f,1.67f),ByWalk(-1504,4.1f,1.1f),76);
            s("29 The winter traverse",ByWalk(-601,-36,6),ByWalk(-641,15,9),71);
            s("30 The long wall",ByWalk(-1291,-32,19),ByWalk(-1379,23,3),76);
            s("25 From the Sound",ByWalk(-1087,-290,-86),ByWalk(-1210,0,26),72);
            s("26 Along the spine",ByWalk(-600,-172,56),ByWalk(-760,0,1),74);
        },30);
    }

    Material byCoat;
    readonly List<Vector2> byUv=new List<Vector2>();
    static readonly Color byOx=H("AF4828"),byEdge=H("D9793B"),byInk=H("263C4A"),byTimber=H("AC8868"),byDark=H("815238");
    void ByTag(int layer,Vector3? origin=null,Vector3 axis=default,Vector3 rise=default){
        for(int i=byUv.Count;i<verts.Count;i++){
            var c=colors[i];c.a=(byte)layer;colors[i]=c;
            var dp=verts[i]-origin.GetValueOrDefault();
            byUv.Add(origin.HasValue?new Vector2(Vector3.Dot(dp,axis)*.284f,Vector3.Dot(dp,rise)*.812f+origin.Value.z*.671f):Vector2.zero);
        }
    }
    Mesh ByMesh(string label){
        ByTag(2);
        var mesh=WorksMesh("Soundings "+label);
        mesh.SetUVs(0,byUv);byUv.Clear();EditorUtility.SetDirty(mesh);
        return mesh;
    }
    GameObject ByPair(string name,Action<bool> draw,bool solid,float range=133){
        draw(false);var high=ByMesh(name);
        draw(true);var low=ByMesh(name+" distant");
        if(ReachCount(low)>=ReachCount(high)||ReachCount(low)<1)throw new Exception(name+" detail levels");
        var go=Mount(root,high,byCoat,Vector3.zero,solid);
        var g=AddDistant(go.GetComponent<MeshFilter>(),low);g.RecalculateBounds();
        var levels=g.GetLODs();
        levels[0].screenRelativeTransitionHeight=Min(.8f,g.size/(1.7f*(range+high.bounds.extents.magnitude)));
        g.SetLODs(levels);return go;
    }
    void ByOak(Vector3 a,Vector3 b,float w,float h,Color col){
        ByTag(2);Beam(a,b,w,h,col);
        var axis=(b-a).normalized;
        ByTag(1,a,axis,Vector3.Cross(Y,axis).normalized);
    }
    static Material ByMaterial(){
        var shader=Shader.Find("Nightjar/Soundings");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Soundings shader");
        var source=AssetDatabase.LoadAssetAtPath<Material>(DwDir+"/Copper and antler.mat");
        string file=ByDir+"/Chart brass.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,file);}
        mat.shader=shader;
        foreach(string key in new[]{"_MainTex","_Stone","_Bronze","_Salt"}){
            var tex=source.GetTexture(key);if(!tex)throw new Exception("Missing surface "+key);
            mat.SetTexture(key,tex);
        }
        EditorUtility.SetDirty(mat);return mat;
    }

    // A negative cast of a coast. In the bathymetry the brass isobaths are
    // cut into the enamel. Above the datum each stratum is a physical step.
    sealed class ByCast {
        internal Vector3 o,x,y,n;
        internal float w,h,bump;
        internal int seed;
        internal Vector3 Point(float a,float b,float z)=>o+x*(a*w)+y*(b*h)+n*(z*bump);
        internal float Rim(float a)=>1+.032f*Cos(3*a+seed)+.021f*Sin(5*a+.61f*seed)+.006f*Sin(a*11);
        internal float Height(float x,float y){
            float turn=seed*2.3f,dx=Cos(turn),dy=Sin(turn);
            float a=x*dx+y*dy,b=y*dx-x*dy;
            float s=a+.094f*Sin(4*b+seed)+.049f*Cos(10*b+4*a);
            float t=b+.12f*Cos(4*a+seed)+.052f*Sin(13*a-3*b+seed);
            float r=Sqrt(s*s+t*t);
            float d=0;
            switch(seed%7){
                case 0:d=Abs(s-.18f*Sin(4*t))-.35f+.28f*t;break; // drowned valley
                case 1:d=.19f-Abs(r-.71f)-.22f*s;break;           // barrier island
                case 2:d=.2f+Min(t,.07f+t-.25f*Cos(12*s+2*t))-.31f*Cos(3*s);break;
                case 3:d=.23f-Abs(Sin(3.4f*s+t*2))*.44f+.12f*t;break;
                case 4:d=Min(Abs(s)-.18f,Abs(t)-.145f)+.1f*Cos(s*7);break;
                case 5:d=Max(.25f-r,.18f-Abs(t+.3f*Cos(4*s)))-.06f*s;break;
                default:d=.46f-r+.16f*Cos(4*Atan2(s,t)+seed)+.19f*s;break;
            }
            d+=.041f*Sin(17*s+8*t+.8f*seed)*Cos(9*t+seed)+.023f*Sin(32*t-19*s)+.011f*Cos(42*s+41*t);
            return Clamp(4.5f+d*7.9f,.04f,9.92f);
        }
    }
    static readonly Color[] byPalette=new[]{"123957","154F6C","166689","2B8C9B","5EBCB5","D1DABB","E3D9B9","EDDEBE","FFF0CC","FFF5DB"}.Select(H).ToArray();
    static float ByH(int h)=>h<5?.022f*h:.162f+(h-5)*.087f;
    void ByTri(Vector3 a,Vector3 b,Vector3 c,Color col,Vector3 outward){
        var n=Vector3.Cross(b-a,c-a);
        if(n.sqrMagnitude<1e-14f)return;
        if(Vector3.Dot(n,outward)<0){var tmp=b;b=c;c=tmp;n=-n;}
        n.Normalize();int i=verts.Count;
        verts.Add(a);verts.Add(b);verts.Add(c);
        for(int j=0;j<3;j++){normals.Add(n);colors.Add(col);indices.Add(i+j);}
    }
    void ByRelief(ByCast chart,bool far,bool miniature){
        int rays=far?32:miniature?48:78,rings=far?6:miniature?9:17;
        Vector3 Sample(int i,int j){
            float a=i*PI*2/rays,r=chart.Rim(a)*j/rings;
            float x=Cos(a)*r,y=Sin(a)*r;
            return P(x,y,chart.Height(x,y));
        }
        var work=new Vector3[8];var result=new Vector3[8];
        int Clip(Vector3[] src,int count,float edge,bool upper,Vector3[] dst){
            int k=0;
            for(int i=0;i<count;i++){
                var p=src[i];var q=src[(i+1)%count];
                bool a=upper?p.z<=edge:p.z>=edge,b=upper?q.z<=edge:q.z>=edge;
                if(a)dst[k++]=p;
                if(a!=b){var v=Vector3.Lerp(p,q,(edge-p.z)/(q.z-p.z));v.z=edge;dst[k++]=v;}
            }
            return k;
        }
        Vector3 At(Vector3 v,int level)=>chart.Point(v.x,v.y,ByH(level));
        void Patch(Vector3 a,Vector3 b,Vector3 c){
            if(far){
                Vector3 L(Vector3 p)=>chart.Point(p.x,p.y,Lerp(ByH((int)p.z),ByH(Min(9,(int)p.z+1)),p.z%1));
                ByTri(L(a),L(b),L(c),byPalette[(int)((a.z+b.z+c.z)/3)],chart.n);return;
            }
            int first=(int)Min(a.z,Min(b.z,c.z)),last=(int)Max(a.z,Max(b.z,c.z));
            for(int h=first;h<=last;h++){
                work[0]=a;work[1]=b;work[2]=c;
                int count=Clip(work,3,h,false,result);count=Clip(result,count,h+1,true,work);
                var tone=byPalette[h];
                for(int j=2;j<count;j++)ByTri(At(work[0],h),At(work[j-1],h),At(work[j],h),tone,chart.n);
                if(h==last)break;
                for(int j=0;j<count;j++){
                    var u=work[j];var v=work[(j+1)%count];
                    if(u.z!=h+1||v.z!=h+1||(u-v).sqrMagnitude<1e-10f)continue;
                    var p=At(u,h);var q=At(v,h);var r=At(v,h+1);var t=At(u,h+1);
                    Face(p,q,r,t,Shade(byPalette[h+1],h<4?.56f:.67f));
                    if(h<=4){var e=chart.n*chart.bump*.0072f;var w=Vector3.Cross(q-p,chart.n).normalized*(miniature?.0024f:.037f);
                        Face(t+e-w,t+e+w,r+e+w,r+e-w,H("EDBC56"));}
                }
            }
        }
        for(int i=0;i<rays;i++){
            int k=(i+1)%rays;var a=Sample(i,0);var b=a;
            for(int j=1;j<=rings;j++){
                var c=Sample(i,j);var d=Sample(k,j);Patch(a,c,d);
                if(j>1)Patch(a,d,b);a=c;b=d;
            }
            var u=chart.Point(a.x,a.y,-.045f);var v=chart.Point(b.x,b.y,-.045f);
            Face(u,v,At(b,(int)b.z),At(a,(int)a.z),umber);
        }
    }

    static readonly (string name,int z,float rx,float ry,float lean)[] byCharts={
        ("Split mouth",-1518,12,10,19),("Ochre spit",-1462,16,13,24),("Long sands",-1410,26,21,31),
        ("Blue strait",-1340,33,27,21),("Braid",-1264,25,22,33),("Herring",-1191,19,17,24),
        ("The knuckle",-1096,28,22,20),("Two inlets",-1024,27,31,26),("Flood eye",-954,24,22,17),
        ("Narrows",-841,19,16,39),("Combs",-703,21,20,27),("Three rivers",-629,38,34,24),
        ("Winter bar",-565,15,21,21),("The bird tide",-485,21,17,26)};
    static ByCast ByPlate(int j){
        var c=byCharts[j];float angle=c.lean*Deg2Rad;
        var normal=-X*Cos(angle)+Y*Sin(angle);var up=X*Sin(angle)+Y*Cos(angle);
        float sx=999;
        for(int k=-12;k<=12;k++)sx=Min(sx,ByOffset(c.z+c.rx*k/11f));
        var pos=ByRoad(c.z,-sx+7.68f+Sin(angle)*c.ry+.123f*c.ry,.48f*c.ry);
        return new ByCast{o=pos,n=normal,y=up,x=Z,w=c.rx,h=c.ry,bump=c.ry*.178f,seed=j};
    }
    void ByDial(int id,ByCast c,bool far,bool mini){
        float r=Min(c.w,c.h);int sidesC=far?36:mini?48:108;
        Vector3 F(float a,float rad,float z)=>c.Point(Cos(a)*c.Rim(a)*rad,Sin(a)*c.Rim(a)*rad,z);
        for(int i=0;i<sidesC;i++){
            float a=i*2*PI/sidesC,b=(i+1)*2*PI/sidesC;
            var p=F(a,1.07f,-.47f);var q=F(b,1.07f,-.47f);
            ByTri(c.o-c.n*c.bump*.47f,p,q,byInk,-c.n);
            Face(p,q,F(b,1.07f,.196f),F(a,1.07f,.196f),byOx);
            Face(F(a,1.07f,.196f),F(b,1.07f,.196f),F(b,.991f,.196f),F(a,.991f,.196f),copper);
            Face(F(a,.991f,.196f),F(b,.991f,.196f),F(b,.991f,-.058f),F(a,.991f,-.058f),bronze);
            if(far||mini)continue;
            Face(F(a,1.018f,.198f),F(a,1.028f,.198f),F(b,1.028f,.198f),F(b,1.018f,.198f),gilt);
            if(i%3==0){
                var peg=F(a,1.047f,.188f);Drum(peg,peg+c.n*.082f,r*.006f,r*.004f,bronze,6);
            }
            if(i%9==0){
                var toe=c.o-c.n*(c.bump*.49f);
                Beam(toe,F(a,1.008f,-.49f),.31f,.29f,byOx);
                Beam(F(a,.86f,-.49f),F(a+PI/6,.86f,-.49f),.25f,.26f,byEdge);
            }
        }
        ByTag(2);
        ByRelief(c,far,mini);ByTag(3);
        if(!far){
            var rnd=new System.Random(id*197+432);
            int count=0;
            for(int j=0;j<190&&count<(mini?5:14);j++){
                float x=(float)rnd.NextDouble()*1.7f-.85f,y=(float)rnd.NextDouble()*1.7f-.85f;
                float height=c.Height(x,y);
                if(x*x+y*y>.77f||height<3.05f||height>6.27f)continue;
                var p=c.Point(x,y,ByH((int)height));float size=mini?.0126f:r*.0112f;
                var top=p+c.n*(size*(5.68f+1.74f*Sin(j*4)));
                Bar(p-c.n*size*3.46f,top,size*.243f,bronze,6);
                var red=H("DB4424");
                Drum(top-c.n*size,top,size*.41f,size,red,9);
                Drum(top,top+c.n*size*.72f,size,size*.72f,red,9);
                Drum(top+c.n*size*.72f,top+c.n*size*.96f,size*.72f,size*.32f,red,9);
                count++;
            }
        }
    }
    void ByFrame(int j,ByCast c,bool far){
        var w=c.w;float scale=c.h;
        foreach(int side in sides){
            float a=side<0?PI:0;
            var pivot=c.o+side*Z*(w*c.Rim(a)*1.06f);
            var axis=pivot+side*Z*2.5f;
            var baseP=ByRoad(axis.z);baseP.x=axis.x;
            baseP.y=Min(axis.y-4,baseP.y-2.7f);
            var support=ByRoad(axis.z,-8.85f,-2.14f);
            Beam(baseP-X*3.4f,baseP+X*3.4f,2.46f,2.18f,bone);ByTag(4);
            Beam(baseP,support,1.53f,1.81f,byOx);
            Beam(baseP,ByRoad(axis.z,-8.85f,-23),1.24f,1.37f,byOx);
            foreach(int k in sides){
                Beam(baseP+k*X*2.61f,axis,1.21f,1.08f,copper);
                if(!far)Beam(baseP+k*X*2.61f+Z*side*.58f,axis+Z*side*.58f,.19f,.38f,byEdge);
            }
            Bar(pivot-Z*side*1.8f,axis+Z*side*1.21f,1.075f,bronze,far?8:20);
            if(far)continue;
            Drum(axis+side*Z*.91f,axis+side*Z*1.46f,1.43f,1.33f,gilt,23);
            Bar(axis+side*Z*1.45f,axis+side*Z*1.58f,.91f,gun,16);
            Bar(axis+side*Z*1.57f,axis+side*Z*1.73f,.51f,bronze,10);
            for(int k=0;k<12;k++){
                var pin=axis+Z*side*1.46f+1.146f*(Cos(k*PI/6)*Y+Sin(k*PI/6)*X);
                Bar(pin,pin+Z*side*.148f,.081f,gun,6);
            }
            for(int k=1;k<=5;k++){
                float f=k/6f;
                var x=X*2.6f*(1-f);
                var p=Vector3.Lerp(baseP,axis,f);
                Beam(p-x,p+x,.49f,.28f,byInk);
            }
            foreach(int dir in sides){
                var foot=baseP+dir*X*2.6f+Y*1.11f;
                Bar(foot,foot+Y*.24f,.84f,slate,9);Bar(foot+Y*.23f,foot+Y*.38f,.674f,byEdge,9);
            }
        }
    }
    void ByInstallCasts(){
        var rows=new List<string>{"chart\tcentre\twidth\theight\ttilt\tnear\tfar"};
        for(int j=0;j<byCharts.Length;j++){
            var c=ByPlate(j);string tag=byCharts[j].name;
            var go=ByPair(tag,far=>{ByDial(j,c,far,false);ByFrame(j,c,far);},true,164);
            var models=go.GetComponent<LODGroup>().GetLODs().Select(l=>l.renderers.Single().GetComponent<MeshFilter>().sharedMesh).ToArray();
            rows.Add($"{tag}\t{c.o:F3}\t{c.w*2}\t{c.h*2}\t{byCharts[j].lean}\t{ReachCount(models[0])}\t{ReachCount(models[1])}");
        }
        File.WriteAllLines(ByOut+"/Coasts.tsv",rows);
    }
    static readonly int[] byJoins={-1548,-876,-750,-414};
    static readonly int[] byRooms={-1497,-1142,-801,-450};
    static readonly (int z,float outboard)[] byAxis={
        (-1552,38),(-1497,53),(-1338,81),(-1142,51),(-987,70),(-876,59),(-801,84),(-750,74),(-644,103),(-543,93),(-450,61),(-410,44)};
    static float ByDrop(float z){
        // Workshop decks extend 5.08 m either way. Keep both bracketing floor vertices level.
        foreach(int h in byJoins.Concat(byRooms)){
            float t=Abs(h-z);
            bool room=Array.IndexOf(byRooms,h)>=0;
            float blend=room?22:14;
            if(t<blend)return Lerp(ByRoad(h).y,ByRoad(h+Sign(z-h)*blend).y,Mathf.InverseLerp(room?7:4,blend,t));
        }
        return ByRoad(z).y;
    }
    static float ByOffset(float z){
        for(int i=1;i<byAxis.Length;i++){
            var a=byAxis[i-1];var b=byAxis[i];
            if(z<=b.z)return SmoothStep(a.outboard,b.outboard,InverseLerp(a.z,b.z,z));
        }
        return byAxis[byAxis.Length-1].outboard;
    }
    static Vector3 ByWalk(float z,float side=0,float height=0)=>P(ByRoad(z).x-ByOffset(z)+side,ByDrop(z)+height,z);
    static Vector3 ByLink(float z,float t,float side=0){
        // Continuous overlap with the actual crossfall at the two corners of the landing.
        var a=ByWalk(z+side);
        var b=ByRoad(z+side,-9.28f);
        var v=ByRoad(z+1)-ByRoad(z-1);
        b.y+=-9.28f*v.x*v.y/(v.x*v.x+v.z*v.z)+.037f;
        return Vector3.Lerp(a,b,t);
    }
    static Vector3 ByFloor(int section,float t,float offset=0){
        if(section==0)return ByWalk(t,offset);
        if(section<5)return ByLink(byJoins[section-1],t,offset);
        var o=ByWalk(byRooms[section-5]);return o-X*t+Z*offset;
    }
    static bool ByGap(int section,float t,int side){
        if(section==0)return (side>0?byJoins:byRooms).Any(z=>Abs(z-t)<(side>0?2.46f:5.2f));
        if(section<5)return t*ByOffset(byJoins[section-1])<2.78f||t>.965f;
        return t<2.35f;
    }
    void ByRoute(int section,int index,float start,float end){
        bool main=section==0,join=section>0&&section<5;
        float width=main?2.42f:join?2.14f:5.08f;
        Vector3 D(float t,float side=0,float y=0)=>ByFloor(section,t,side)+Y*y;
        float dist=Vector3.Distance(D(start),D(end));
        string id=main?"Rising walk "+index:join?"Road crossing "+section:"Cabinet "+section;
        int n=main?RoundToInt((end-start)/2):join?24:10;
        float T(float k)=>Lerp(start,end,k/n);
        // The floor and the edge members carry collision. The crossboards sit 21 mm above it.
        for(int j=0;j<n;j++){
            float a=T(j),b=T(j+1);
            Face(D(a,-width),D(b,-width),D(b,width),D(a,width),byDark);
            if(section>=5||section==0)ByTag(5);
        }
        var deck=ByMesh(id+" floor");
        var go=Mount(root,deck,byCoat,Vector3.zero,true);
        go.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        // Winding reverses on a transverse path.
        if(join){
            var tri=deck.triangles;for(int j=0;j<tri.Length;j+=3){int k=tri[j];tri[j]=tri[j+1];tri[j+1]=k;}
            deck.triangles=tri;deck.RecalculateNormals();EditorUtility.SetDirty(deck);
            go.GetComponent<MeshCollider>().sharedMesh=null;go.GetComponent<MeshCollider>().sharedMesh=deck;
        }
        ByPair(id+" oak and frame",far=>{
            int m=far?Max(2,n/3):Max(n,CeilToInt(dist/.424f));
            for(int j=0;j<m;j++){
                float a=Lerp(start,end,(j+(far?0:.009f))/m),b=Lerp(start,end,(j+(far?1:.991f))/m);
                float y=join?.054f:section>=5?.036f:.024f;
                var p=D(a,-width,y);var q=D(a,width,y);var r=D(b,-width,y);var s=D(b,width,y);
                float variation=.846f+.052f*Sin((j+19*index)*2.3f)+.038f*Cos(j*6.75f);
                ByTag(2);
                Face(p,r,s,q,Shade(byTimber,far?.856f:variation));ByTag(1,p,(q-p).normalized,(r-p).normalized);
                if(!far)Face(p-Y*.118f,p,q,q-Y*.118f,byDark);
            }
            int steps=far?Max(2,n/3):n;
            for(int j=0;j<steps;j++){
                float a=Lerp(start,end,j/(float)steps),b=Lerp(start,end,(j+1f)/steps);
                foreach(int side in sides){
                    var p=D(a,width*side,-.24f);var q=D(b,width*side,-.24f);
                    Beam(p,q,.23f,.486f,byOx);
                    if(!far)Beam(p-Y*.228f,q-Y*.228f,.287f,.068f,byEdge);
                }
                if(j%2==0||far)Beam(D(a,-width,-.247f),D(a,width,-.247f),.169f,.39f,byInk);
            }
            if(main){
                int brackets=Max(1,RoundToInt(dist/23));
                for(int j=0;j<brackets;j++){
                    float f=(j+.5f)/brackets;
                    float z=Lerp(start,end,f);
                    var p=D(z,-width,-.86f);var d=ByRoad(z,-8.45f,-.86f);
                    var toe=d-Y*23.3f;var mid=Vector3.Lerp(p,d,.57f);
                    Beam(p,d,1.14f,1.47f,byOx);Beam(p,toe,.95f,1.17f,byOx);Beam(toe,d,1.5f,1.54f,byInk);
                    if(!far){
                        var knee=Vector3.Lerp(p,toe,.57f);
                        Beam(knee,mid,.73f,.74f,byEdge);
                        Beam(knee,d,.69f,.66f,byOx);Beam(knee,Vector3.Lerp(p,d,.25f),.47f,.57f,byOx);
                        foreach(int sign in sides)Beam(knee,D(Clamp(z+sign*9,start,end),width,-.59f),.45f,.48f,byInk);
                        Beam(p+Y*.36f,d+Y*.36f,1.38f,.264f,byEdge);
                    }
                }
            }else if(section>=5){
                foreach(int sign in sides){
                    var foot=D(end,sign*4.56f,-.76f);
                    var knee=D(0,sign*4.56f,-6);
                    Beam(foot,D(0,sign*4.56f,-.76f),.62f,1,byOx);Beam(foot,knee,.45f,.62f,byInk);
                    Beam(knee,D(0,sign*4.56f,-.59f),.65f,.71f,byOx);
                    Beam(knee,ByRoad(foot.z,-8.45f,-23.7f),.46f,.59f,byOx);
                }
            }
        },false,105);
        foreach(int side in sides){
            for(int j=0;j<n;j++){
                float a=T(j),b=T(j+1);if(ByGap(section,(a+b)*.5f,side))continue;
                var p=D(a,side*(width-.084f));var q=D(b,side*(width-.084f));
                Bar(p-Y*.142f,p+Y*1.077f,.053f,byInk,6);
                Beam(p+Y*1.016f,q+Y*1.016f,.078f,.073f,bronze);
                Beam(p+Y*.48f,q+Y*.48f,.044f,.048f,byInk);
                if(j==n-1||ByGap(section,(T(j+1)+T(j+2))*.5f,side))Bar(q-Y*.142f,q+Y*1.08f,.053f,byInk,6);
            }
        }
        if(!main&&!join)Beam(D(end,-width,1.013f),D(end,width,1.013f),.082f,.079f,bronze);
        if(main)foreach(float endZ in new[]{-1552f,-410f})if(start==endZ||end==endZ)
            foreach(float h in new[]{.486f,1.01f})Beam(D(endZ,-width,h),D(endZ,width,h),.086f,.08f,bronze);
        var bars=ByMesh(id+" rails");
        Mount(root,bars,byCoat,Vector3.zero,true);
        var fMesh=GsReduce(bars,out _);
        if(fMesh){
            var path=ByDir+"/"+id+" rails.asset";
            var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!old)AssetDatabase.CreateAsset(fMesh,path);
            else{EditorUtility.CopySerialized(fMesh,old);EditorUtility.SetDirty(old);Object.DestroyImmediate(fMesh);fMesh=old;}
            AddDistant(root.Find(bars.name).GetComponent<MeshFilter>(),fMesh);
        }
        ByPair(id+" ferrules",far=>{
            foreach(int side in sides)for(int j=0;j<n;j++){
                float a=T(j),b=T(j+1);if(ByGap(section,(a+b)*.5f,side))continue;
                var p=D(a,side*(width-.084f));
                Drum(p+Y*1.047f,p+Y*1.141f,.096f,.041f,gilt,far?4:9);
                if(far)continue;
                Bar(p+Y*.923f,p+Y*.992f,.076f,bronze,8);
                Bar(p,p+Y*.206f,.078f,gun,7);
                Bar(p+Y*.175f,p+Y*.212f,.085f,ochre,8);
            }
        },false,51);
    }
    void BySpans(){
        int[] z={-1552,-1416,-1274,-1174,-1054,-924,-836,-714,-606,-504,-410};
        for(int i=1;i<z.Length;i++)ByRoute(0,i,z[i-1],z[i]);
        for(int j=0;j<4;j++){
            ByRoute(j+1,0,0,1);
            ByRoute(j+5,0,0,14.8f);
        }
    }

    void ByCabinet(int j,bool far){
        int z=byRooms[j];
        var o=ByWalk(z,-8.29f,.046f);
        Vector3 A(float x,float y,float t)=>o+P(x,y,t);
        Color finish=j==0?byOx:j==1?H("2C7883"):j==2?H("CFA452"):byInk;
        // Ribbed sheet canopies give shelter to the draftsman's desk and the archive.
        if(j==0||j==3){
            float r=j==0?3.43f:4.17f;
            int n=far?7:22;
            Vector3 Arc(float x,float a,float shift=0)=>A(x,2.78f+(1.76f+shift)*Sin(a),(r+shift)*Cos(a));
            for(int k=0;k<n;k++){
                float a=k*PI/n,b=(k+1)*PI/n;
                Face(Arc(-5,a),Arc(4.63f,a),Arc(4.63f,b),Arc(-5,b),k%5==0?bronze:finish);
                if(!far)for(int h=0;h<5;h++){
                    float x=-4.83f+h*2.32f;
                    Beam(Arc(x,a),Arc(x,b),.121f,.184f,byDark);
                    Beam(Arc(x,a,.112f),Arc(x,b,.112f),.13f,.12f,bronze);
                }
            }
            foreach(int sign in sides){
                var t=sign*(r-.19f);
                ByOak(A(-4.98f,2.71f,t),A(4.62f,2.71f,t),.26f,.29f,byDark);
                foreach(float x in new[]{-4.74f,-.21f,4.26f}){
                    Beam(A(x,-.04f,t),A(x,2.81f,t),.216f,.216f,byDark);
                    if(far)continue;
                    Bar(A(x,0,t),A(x,.341f,t),.198f,byInk,8);
                    Bar(A(x,.31f,t),A(x,.39f,t),.193f,bronze,8);
                    Beam(A(x,1.92f,t),A(x,2.694f,t-sign*.87f),.126f,.127f,byDark);
                }
                if(!far){
                    for(int k=0;k<7;k++){
                        float x=-4.87f+k*1.31f;
                        var p=A(x,2.574f,t+sign*.16f);var q=p+X*1.294f;
                        Face(p,q,q-Y*.41f+Z*sign*.16f,p-Y*.41f+Z*sign*.16f,Shade(cream,.96f+.03f*Sin(k)));
                        Bar(p-Y*.41f+Z*sign*.16f,q-Y*.41f+Z*sign*.16f,.034f,brass,6);
                    }
                }
            }
        }
        if(j==1||j==2){
            // An open instrument terrace and a windbreak with a long seat.
            float size=j==1?8.46f:4.26f;
            for(int k=0;k<3;k++){
                float z0=-3.64f+3.64f*k;
                Bar(A(-5.52f,0,z0),A(-5.52f,size,z0),.129f,byInk,far?5:12);
                if(j==1){
                    for(int t=0;t<(far?2:20);t++){
                        float step=6.7f/(far?2:20);
                        var m=A(-5.52f,1+t*step,z0);
                        Bar(m,m+Y*step,.172f,t%2==0?cream:byOx,far?5:9);
                    }
                    var end=A(-5.52f,size,z0);
                    Bar(end-X*1.1f,end+X*1.1f,.128f,bronze,8);
                    Bar(end,end-Y*.54f,.29f,gilt,8);
                }else if(k<2){
                    for(int row=0;row<(far?1:9);row++){
                        float drawerTop=4.16f-row*(far?3.8f:.42f);
                        Beam(A(-5.5f,drawerTop-(far?1.85f:.193f),z0),A(-5.5f,drawerTop-(far?1.85f:.193f),z0+3.64f),.096f,far?3.7f:.39f,row%3==0?finish:bone);
                    }
                }
            }
            if(j==2){
                foreach(int s in sides){
                    var p=A(-4.6f,.436f,2.1f*s);
                    ByOak(p-Z*1.42f,p+Z*1.42f,.68f,.138f,byTimber);
                    Beam(p-X*.32f+Y*.361f-Z*1.42f,p-X*.32f+Y*.361f+Z*1.42f,.078f,.49f,byDark);
                    foreach(int side in sides)Beam(p+Z*side*1.1f,p+Z*side*1.1f-Y*.45f,.46f,.21f,byInk);
                }
            }
        }
        var table=A(-.61f,.83f,j==2?2.93f:0);
        var top=table+Y*.054f;
        ByOak(table-Z*1.88f,table+Z*1.88f,1.64f,.121f,byTimber);
        foreach(int sign in sides)foreach(int s in sides){
            var leg=table+X*sign*.711f+Z*s*1.71f;
            Beam(leg-Y*.86f,leg,.117f,.121f,byDark);
        }
        int key=new[]{1,5,9,13}[j];
        var chart=new ByCast{o=top+Y*.151f,n=Y,x=Z,y=-X,w=1.254f,h=.68f,bump=.255f,seed=key};
        if(far)Drum(chart.o-Y*.14f,chart.o+Y*.061f,.77f,.83f,pearl,10);
        else ByDial(key,chart,false,true);
        if(j==3){
            // Storage for the retired and repaired slices. Stacks are sorted by depth.
            for(int row=0;row<3;row++){
                float t=-2.04f+row*2.042f;
                for(int k=0;k<=(far?1:6);k++){
                    float h=.11f+k*(far?2.41f:.402f);
                    ByOak(A(-4.24f,h,t-.983f),A(-4.24f,h,t+.983f),1.05f,.079f,byDark);
                    if(k<6&&!far)for(int e=0;e<4;e++){
                        var p=A(-4.2f,h+.14f,t+(e-1.5f)*.435f);
                        Beam(p-X*.438f,p+X*.438f,.392f,.192f,byPalette[(e+k+row)%9]);
                        Beam(p+X*.46f-Z*.086f,p+X*.46f+Z*.086f,.054f,.038f,gilt);
                    }
                }
                foreach(int s in sides)Beam(A(-3.78f,0,t+s*.98f),A(-3.78f,2.63f,t+s*.98f),.101f,.09f,bronze);
            }
        }
        if(far)return;
        if(j==0||j==3){
            var baseP=top+Z*1.61f;
            Bar(baseP,baseP+Y*.87f,.037f,byInk,10);
            var p=baseP+Y*.617f;var q=p-X*.42f-Z*.43f;
            var d=p+X*.44f-Z*.64f;
            var f=d+q-p;
            foreach(var pair in new[]{(p,q),(p,d),(d,f),(q,f),(d,f+1.43f*(f-d))})
                Beam(pair.Item1,pair.Item2,.049f,.028f,gilt);
            foreach(var joint in new[]{p,q,d,f})Bar(joint-Y*.052f,joint+Y*.064f,.05f,gun,10);
            Bar(f,f-Y*.275f,.018f,byInk,9);
            var lampP=A(.52f,2.52f,-1.2f);
            Bar(lampP,lampP+Y*1.84f,.018f,byInk,7);
            Drum(lampP,lampP-Y*.18f,.089f,.329f,bronze,16);
            Bar(lampP-Y*.176f,lampP-Y*.316f,.119f,salt,12);ByTag(6);
        }
        if(j==2){
            // A pot in its iron ring and three nested cups at the dry end of the bench.
            var p=A(-4.41f,.519f,-1.34f);
            Bar(p,p+Y*.052f,.198f,byInk,15);
            p+=Y*.044f;
            Drum(p,p+Y*.096f,.123f,.176f,finish,18);
            Drum(p+Y*.096f,p+Y*.226f,.176f,.112f,finish,18);
            Drum(p+Y*.226f,p+Y*.254f,.133f,.057f,byInk,16);
            Bar(p+Y*.253f,p+Y*.286f,.033f,byDark,10);
            Drum(p+Y*.071f+Z*.093f,p+Y*.274f+Z*.267f,.052f,.024f,finish,10);
            for(int k=0;k<12;k++){
                Vector3 Bow(int h)=>p+Y*(.16f+.285f*Sin(h*PI/12))+X*.181f*Cos(h*PI/12);
                Bar(Bow(k),Bow(k+1),.014f,byInk,8);
            }
            for(int k=0;k<3;k++){
                var b=A(-4.4f,.514f,-1.81f-k*.194f);
                Drum(b,b+Y*.104f,.049f,.069f,cream,12);
                Bar(b+Y*.104f,b+Y*.106f,.058f,k==0?byDark:byInk,12);
            }
        }
        if(j==3||j==0){
            // Chart rolls in a divided carrying rack.
            var b=A(1.81f,.051f,-2.15f);
            for(int k=0;k<6;k++){
                var c=b+Z*(k%3)*.208f+X*(k/3)*.22f;
                var u=c+Y*(.76f+.08f*(k%4));
                Bar(c,u,.089f,byTimber,12);
                Bar(u,u+Y*.006f,.064f,byDark,12);
                Bar(u-Y*.093f,u-Y*.057f,.093f,k%2==0?byOx:byInk,12);
            }
            foreach(int s in sides){
                var c=b+X*(.11f+s*.226f)-Z*.12f;
                Beam(c,c+Z*.66f,.049f,.078f,byDark);
                foreach(float z1 in new[]{0,.66f})Beam(c+Z*z1,c+Z*z1+Y*.551f,.043f,.051f,byInk);
                Beam(c+Y*.53f,c+Z*.66f+Y*.53f,.051f,.05f,bronze);
            }
            foreach(float z1 in new[]{-.12f,.54f})Beam(b-X*.12f+Y*.53f+Z*z1,b+X*.35f+Y*.53f+Z*z1,.048f,.054f,bronze);
        }
        if(j==0||j==1){
        // Sighting head on three legs, with a red and white ranging pole.
        var point=A(1.81f,1.39f,-2.1f);
        for(int k=0;k<3;k++){
            var v=P(Cos(k*PI*2/3),0,Sin(k*PI*2/3));
            var toe=point+v*.55f-Y*1.4f;
            Beam(point,toe,.074f,.057f,bronze);Bar(toe,toe+Y*.105f,.062f,byInk,7);
            var rod=A(2.93f+k*.168f,0,-2.29f);
            for(int m=0;m<12;m++)Bar(rod+Y*m*.176f,rod+Y*(m+1)*.176f,.031f,m%2==0?cream:byOx,7);
            Bar(rod-Y*.018f,rod+Y*.119f,.071f,gun,8);
        }
        Bar(point-Y*.068f,point+Y*.054f,.168f,bronze,15);
        Bar(point,point+Y*.24f,.057f,gun,9);point+=Y*.212f;
        Bar(point-X*.249f,point+X*.293f,.081f,gilt,12);
        Bar(point+X*.21f,point+X*.319f,.087f,byInk,12);
        Bar(point-X*.265f,point-X*.251f,.068f,glaze,12);
        }
        var chair=table+X*1.56f-Y*.317f-Z*.748f;
        Drum(chair,chair+Y*.086f,.29f,.305f,byDark,16);
        foreach(int sx in sides)foreach(int sz in sides){
            var offset=X*sx+Z*sz;Beam(chair+offset*.214f-Y*.53f,chair+offset*.13f,.07f,.07f,byDark);
        }
    }

 }
}
