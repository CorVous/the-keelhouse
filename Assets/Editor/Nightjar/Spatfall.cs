using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string SfScene="Assets/Scenes/Keelhouse Spatfall.unity",SfOut=Out+"/Spatfall",SfRoot="Spatfall";
    readonly List<string> sfChanges=new List<string>{"object\twas\tnow"};
    readonly Dictionary<string,Vector3[]> sfPath=new Dictionary<string,Vector3[]>();
    static readonly Vector3 sfHub=P(-42,1,0),sfDeck=P(-35,.31f,-22);
    void SfLayout(){
        LandingBl(sfHub,8.4f,8.6f);LandingBl(sfDeck,7.8f,5.41f);
        foreach(var l in File.ReadAllLines(SfOut+"/Paths.tsv").Skip(1)){
            var v=l.Split('\t');JettyBl(v[0],v[1].Split(' ').Select(CxRead).ToArray());
            sfPath[v[0]]=tideWalks.Last().Item2;
        }
        roadPrefixBl="Spatfall ";
        File.WriteAllLines(SfOut+"/Curves.tsv",new[]{"leg\tpoints"}.Concat(sfPath.Select(k=>k.Key+"\t"+string.Join(" ",k.Value.Select(CxStr)))));
    }
    void SfStation(){
        var watch=GameObject.Find("Listening station - watch room and tide gauge").transform;
        // Split the boards and the collision strip at the same two posts.
        var rails=watch.Cast<Transform>().Where(t=>Abs(t.position.x+5.85f)<.01f&&Abs(t.localScale.z-16.6f)<.001f).ToList();
        foreach(var a in rails){
            var b=Object.Instantiate(a,watch);b.name="Spatfall "+a.name;
            void Trim(Transform t,float u,float v){
                var q=t.position;q.z=(u+v)*.5f;t.position=q;
                var k=t.localScale;k.z=v-u;t.localScale=k;
            }
            Trim(a,-12.8f,-2.506f);Trim(b,.406f,3.8f);
        }
        var post=watch.Cast<Transform>().FirstOrDefault(t=>t.name=="Stanchion"&&Abs(t.position.x+5.85f)<.01f&&Abs(t.position.z+1.05f)<.18f);
        if(post)post.position=P(-5.85f,.52f,-2.506f);
        if(rails.Count!=0&&rails.Count!=3)throw new Exception("Station opening "+rails.Count);
        foreach(var z in new[]{-2.506f,.406f}){
            var p=P(-5.85f,0,z);
            Drum(p,p+Y*1.11f,.103f,.092f,wtTin,12);
            Drum(p+Y*1.109f,p+Y*1.2f,.113f,.087f,wtWire,12);
        }
        MarkBl("Watch gate",true);
    }
    void SfCut(string name,string key){
        var road=GameObject.Find(name).GetComponent<MeshFilter>();
        var path=SfOut+"/"+key+".source";
        if(!File.Exists(path))File.WriteAllText(path,AssetDatabase.GetAssetPath(road.sharedMesh));
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(path));
        if(!mesh||mesh.subMeshCount!=1||road.transform.position.sqrMagnitude>.001f)throw new Exception(name);
        var v=mesh.vertices;var ns=mesh.normals;var c=mesh.colors32;var tri=mesh.triangles;
        var end=sfPath[key].Last();var d=Vector3.ProjectOnPlane(sfPath[key][sfPath[key].Length-2]-end,Y).normalized;
        var cut=new VoidSpace(end+d*.44f,end+d*2.52f,1.589f,-.031f,1.91f);
        var poly=new List<List<Vector3>>();var map=new List<int>();
        for(int i=0;i<tri.Length;i+=3){
            int a=tri[i],b=tri[i+1],k=tri[i+2];
            var p=new List<Vector3>{v[a],v[b],v[k]};poly.Clear();
            if(Max(p[0].y,Max(p[1].y,p[2].y))<end.y+.075f)poly.Add(p);else cut.Subtract(p,poly);
            foreach(var f in poly){
                int start=verts.Count;
                foreach(var t in f){
                    int j=t.Equals(v[b])?b:t.Equals(v[k])?k:a;
                    map.Add(j);verts.Add(t);normals.Add(ns[j]);colors.Add(c[j]);
                }
                for(int j=2;j<f.Count;j++){
                    if(Vector3.Cross(f[j-1]-f[0],f[j]-f[0]).sqrMagnitude<1e-10f)continue;
                    indices.Add(start);indices.Add(start+j-1);indices.Add(start+j);
                }
            }
        }
        var m=WorksMesh("Spatfall access "+key);
        for(int ch=0;ch<4;ch++){
            var uv=new List<Vector4>();mesh.GetUVs(ch,uv);if(uv.Count>0)m.SetUVs(ch,map.Select(i=>uv[i]).ToList());
        }
        EditorUtility.SetDirty(m);road.sharedMesh=m;road.GetComponent<MeshCollider>().sharedMesh=m;
        sfChanges.Add($"{name}\t{tri.Length/3}\t{m.triangles.Length/3}");
    }
    void SfReed(){
        // Each root has a distinct phase in uv4. Remove complete plants on the new boards, including their distant versions.
        var points=sfPath["Forest"].Concat(sfPath["Cutters"]).ToArray();
        var fen=GameObject.Find("/"+FnRoot);
        foreach(var f in fen.GetComponentsInChildren<MeshFilter>(true)){
            var m=f.sharedMesh;if(!m)continue;
            string n=m.name.Replace("Spatfall trim ","");
            if(!n.StartsWith("Fen Marsh ")&&!n.StartsWith("Fen far Marsh "))continue;
            if(!m.bounds.Intersects(new Bounds(P(-63,1,0),P(55,12,126))))continue;
            var source=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+n+".asset");
            if(!source)continue;
            var v=source.vertices;var uv=new List<Vector4>();source.GetUVs(3,uv);
            if(uv.Count!=v.Length)throw new Exception("Fen phases");
            var miss=new HashSet<float>();
            for(int i=0;i<v.Length;i+=4){
                var q=v[i];
                if(q.x< -83||q.x> -37||q.z< -36||q.z>60)continue;
                foreach(var p in points)if((q.x-p.x)*(q.x-p.x)+(q.z-p.z)*(q.z-p.z)<6.3f){miss.Add(uv[i].y);break;}
            }
            if(miss.Count==0)continue;
            var tr=source.triangles;var use=new List<int>();
            for(int i=0;i<tr.Length;i+=3)if(!miss.Contains(uv[tr[i]].y)){
                use.Add(tr[i]);use.Add(tr[i+1]);use.Add(tr[i+2]);
            }
            var path=WorksDir+"/Spatfall trim "+n+".asset";var copy=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!copy){copy=Object.Instantiate(source);copy.name="Spatfall trim "+n;AssetDatabase.CreateAsset(copy,path);}
            copy.SetTriangles(use,0,false);f.sharedMesh=copy;EditorUtility.SetDirty(copy);EditorUtility.SetDirty(f);
            sfChanges.Add($"{n}\t{tr.Length/3}\t{use.Count/3}");
        }
    }
    void SfChecks(){
        var src=File.ReadAllLines(CxOut+"/Stops.tsv").ToList();
        var paths=File.ReadAllLines(CxOut+"/Test.tsv").ToList();
        void Point(string id,Vector3 p,string title){
            src.Add(id+"\t"+CxStr(p)+"\tjunction\t"+title+"\t\t\t\t");
        }
        Point("Sorting",sfHub,"Spatfall sorting deck");Point("Cradle",sfDeck,"Tide cradle");
        Point("SouthJoin",sfPath["Forest"].Last(),"Low Fork gate");Point("NorthJoin",sfPath["Cutters"].Last(),"Russet gate");
        var old=File.ReadAllLines(BlOut+"/Bearings.tsv").Select(l=>l.Split('\t')).ToDictionary(a=>a[0],a=>a[1].Split(' ').Select(CxRead).ToArray());
        void Way(string a,string b,IEnumerable<Vector3> path){
            var v=path.Select(CxStr).ToArray();paths.Add(a+"\t"+b+"\t"+string.Join(" ",v));paths.Add(b+"\t"+a+"\t"+string.Join(" ",v.Reverse()));
        }
        Way("Start","Sorting",new[]{P(0,0,-1.05f)}.Concat(sfPath["Watch"]));
        Way("Sorting","Cradle",sfPath["Lip"]);
        Way("Sorting","SouthJoin",sfPath["Forest"]);Way("Sorting","NorthJoin",sfPath["Cutters"]);
        Way("SouthJoin","Basin",old["The low fork"].Skip(46));Way("SouthJoin","WestPier",old["The low fork"].Take(47).Reverse());
        Way("NorthJoin","WestPier",old["Russet channel"].Skip(11));
        File.WriteAllLines(SfOut+"/Stops.tsv",src);File.WriteAllLines(SfOut+"/Test.tsv",paths);
        File.WriteAllLines(SfOut+"/Cuts.tsv",sfChanges);
        CxCheck();
    }
    // A Severn basket seen from inside. Two deep folds hold up an open woven ridge.
    void SfShelter(){
        var willow=GcMat("EAAC55",1);var cane=GcMat("DE853C",1);var lash=GcMat("207975",7);
        Vector3 Hoop(float v,float t,float lift=0){
            float bend=.23f*Sin(v*PI*2);
            float w=1.78f+1.54f*Pow(1-v,3)+.46f*Pow(v,5);
            float high=3.55f+3.401f*Pow(1-v,3)+1.13f*Pow(v,5);
            float a=(t-.5f)*PI*1.16f;
            float r=1+.043f*Sin(a*7+v*5);
            return P(-21.4f-v*16.44f+Cos(a)*(.65f+1.45f*Cos(v*PI)),1.12f+(high+lift)*r*(Cos(a)+.241f),Sin(a)*(w+lift)*r+bend);
        }
        for(int j=0;j<=15;j++){
            float v=j/15f;
            float radius=j%3==0?.125f:.061f;
            for(int t=0;t<30;t++){
                var p=Hoop(v,t/30f);var q=Hoop(v,(t+1)/30f);
                Drum(p,q,radius,radius,j%3==0?wtOak:willow,7,false);
                if(j%3==0&&t%4==1)Drum(p,Vector3.Lerp(p,q,.34f),radius*1.14f,radius*1.14f,lash,8);
            }
            if(j%3==0)foreach(int e in sides){
                var p=Hoop(v,e<0?0:1);
                var foot=P(p.x,-3.44f,p.z);
                Drum(foot,p+Y*.58f,.194f,.159f,wtOak,10);
                Drum(p+Y*.21f,p+Y*.5f,.182f,.18f,lash,10);
                Beam(p-Y*.853f,p-Y*.12f-Z*e*Min(1.32f,Abs(p.z)-1.25f),.161f,.153f,wtWire);
            }
        }
        for(int j=0;j<46;j++){
            float t=(j+.5f)/46;bool skin=t>.23f&&t<.77f;
            for(int i=0;i<30;i++){
                if(skin&&i>4&&i<27&&Abs(t-.5f)<.082f*(1-Pow((i-15f)/12f,2)))continue;
                if(!skin&&i%12>=5&&i%12<10&&Abs(t-.5f)>.354f)continue;
                Vector3 Rail(int k,float a)=>Hoop(k/30f,t+a,(k%4==0?.107f:k%4==2?-.078f:.013f)*(j%2==0?1:-1)+.096f);
                float w=skin?.0099f:.0047f;
                var col=j%11==3?lash:j%9==0?ipBone:(j+i/8)%3==0?willow:cane;
                Face(Rail(i,-w),Rail(i,w),Rail(i+1,w),Rail(i+1,-w),col);
            }
        }
        foreach(int sign in sides){
            for(int j=0;j<4;j++){
                var a=Hoop(j/4f,.5f+sign*.218f,-.16f);var b=Hoop((j+1)/4f,.5f+sign*.218f,-.16f);
                Beam(a,b,.152f,.161f,wtOak);
            }
        }
        IpFinish("Spatfall woven funnel",P(-30,1,0),sfPaint);
    }
    Material sfPaint;
    void SfBasket(Vector3 q,Vector3 dir,float r,float l,bool fine){
        var a=Vector3.Cross(Y,dir).normalized;var b=Vector3.Cross(dir,a);
        Vector3 At(float t,float f,float scale=1)=>q+dir*(l*t)+(a*Cos(f)+b*Sin(f))*r*Lerp(1,.206f,t)*scale;
        int n=fine?20:12;
        for(int i=0;i<n;i++){
            float p=2*PI*i/n;
            Face(At(0,p),At(0,p+.083f),At(1,p+.32f),At(1,p+.19f),i%4==0?wtBlue:ipCord);
        }
        int count=fine?9:4;
        for(int j=0;j<count;j++){
            float t=j/(count-1f)*.951f;
            for(int k=0;k<n;k++){
                float f=2*PI*k/n,u=f+PI*2/n;
                Face(At(t,f,1.023f),At(t,u,1.023f),At(t+.046f,u,1.023f),At(t+.046f,f,1.023f),j==0?wtWire:j==2?wtBlue:ipBone);
            }
        }
        if(fine)for(int j=0;j<n;j++){
            float t=j*PI*2/n;var tip=At(0,t);
            Drum(tip,At(0,t+2*PI/n),r*.048f,r*.048f,wtOak,6,false);
            if(j%3==0)Drum(At(.59f,t),At(.84f,t+.1f),r*.119f,r*.052f,j%2==1?wtMilk:wtTin,7);
        }
    }
    void SfRank(Vector3 start,Vector3 end,int bays,int rows){
        var d=(end-start).normalized;var n=Vector3.Cross(d,Y);
        for(int j=0;j<=bays;j++){
            var p=Vector3.Lerp(start,end,j/(float)bays);
            var y=p+Y*(.81f*rows);
            Drum(p-Y*3,y+Y*.32f,.104f,.086f,wtOak,8);
            Drum(y+Y*.03f,y+Y*.21f,.104f,.098f,j%3==0?ipWax:wtMilk,8);
            if(j==bays)break;
            var next=Vector3.Lerp(start,end,(j+1f)/bays);
            for(int k=0;k<=rows;k++){
                Beam(p+Y*(.81f*k),next+Y*(.81f*k),.105f,.096f,wtOak);
                Beam(p+Y*(.81f*k)+n*.8f,next+Y*(.81f*k)+n*.8f,.075f,.063f,wtWire);
                if(k==rows)break;
                SfBasket((p+next)*.5f+Y*(.41f+.81f*k)-n*.154f,n,.362f,1.365f,false);
            }
            if(j%3==0){
                Beam(p-Y*1.14f,p+n*1.04f+Y*.77f,.125f,.128f,wtTin);
                Beam(p+n*.804f-Y*1.55f,y+n*.804f,.092f,.086f,wtOak);
            }
        }
    }
    void SfWork(){
        SfRank(P(-22,-.967f,6.11f),P(-38,-.967f,4.726f),16,2);
        SfRank(P(-39,-.966f,-19),P(-51,-.966f,-11),14,2);
        SfRank(P(-20,-.966f,-14),P(-31,-.966f,-19),12,1);
        // A missing bay in front of the low deck is filled by the basket on the davit.
        foreach(int sign in sides){
            var a=P(-35+sign*2.855f,.315f,-24.201f);
            Drum(a-Y*3.54f,a+Y*3.626f,.137f,.117f,wtOak,12);
            Beam(a-Y*1.26f,a-Z*1.928f+Y*2.33f,.119f,.161f,wtTin);
            Beam(a+Z*1.144f+Y*3.202f,a-Z*2.084f+Y*3.202f,.149f,.254f,wtOak);
            Beam(a+Y*3.54f+Z,a-Z*2.041f+Y*3.24f,.04f,.04f,wtWire);
            var drum=a+Z*.17f+Y*1.08f;
            Drum(drum-X*.253f,drum+X*.253f,.197f,.197f,wtTin,16);
            for(int j=-4;j<5;j++)GcRing(drum+j*.043f*X,X,.211f,.036f,.028f,ipCord,16);
            Drum(drum+Y*.16f,drum+Y*2.083f,.018f,.018f,ipCord,7);
            Drum(a-Z*1.7f+Y*3.1f,a-Z*1.7f+Y*.967f,.018f,.018f,ipCord,7);
            Beam(a+Y*.969f-Z*1.7f,a+Y*.47f-Z*1.7f,.051f,.062f,wtWire);
            Beam(a+Y*.47f-Z*1.7f,a-X*sign*.599f+Y*.47f-Z*1.7f,.051f,.058f,wtWire);
            GcRing(drum-X*.304f*sign,X,.332f,.041f,.047f,wtWire,20);
            foreach(int j in sides)Beam(drum-X*.306f*sign+Y*(.315f*j),drum-X*.306f*sign,.036f,.034f,wtWire);
        }
        var cross=sfDeck-Z*3.901f;
        Beam(cross-X*2.914f+Y*3.167f,cross+X*2.914f+Y*3.167f,.183f,.141f,wtOak);
        Beam(cross-X*2.917f+Y*.469f,cross+X*2.917f+Y*.469f,.093f,.115f,wtWire);
        for(int j=-2;j<=2;j++){
            var a=cross+X*1.074f*j+Y*.461f+Z*.299f;
            SfBasket(a,-Z,.477f,1.614f,true);
            Drum(a+Y*.454f,cross+X*1.074f*j+Y*3.15f,.012f,.012f,ipCord,6);
        }
        IpFinish("Spatfall nursery ranks",sfDeck,sfPaint);
        // Return trays. Young shells fixed to strings are sorted by ring size.
        var work=sfHub+P(-2.49f,0,2.48f);
        Block(work+Y*.908f,2.86f,.113f,.996f,wtOak);
        foreach(int e in sides)foreach(int j in sides)Block(work+P(e*1.238f,.429f,j*.362f),.132f,.867f,.135f,wtTin);
        for(int j=0;j<3;j++){
            var tray=work+P((j-1)*.87f,.992f,0);
            Block(tray,.827f,.056f,.796f,wtTin);
            foreach(int e in sides){
                Block(tray+Z*.378f*e+Y*.085f,.828f,.166f,.025f,wtOak);
                Block(tray+X*.398f*e+Y*.085f,.027f,.166f,.741f,wtOak);
            }
            for(int k=0;k<7;k++){
                var p=tray+P(.25f*Sin(k*2.37f),.058f+k*.009f,.246f*Cos(k*2.37f));
                for(int g=0;g<9;g++){
                    float a=(g-4)*.27f;
                    Vector3 D(float b)=>X*Cos(b)+Z*Sin(b);
                    Face(p,p+D(a)*.113f+Y*.04f,p+D(a+.158f)*.139f+Y*.051f,p+D(a+.276f)*.11f+Y*.038f,g%2==0?wtMilk:j==1?wtBlue:ipBone);
                }
            }
        }
        var post=sfHub+P(2.37f,0,2.557f);
        Drum(post,post+Y*2.916f,.098f,.074f,wtOak);
        void Arm(string title,Vector3 c,Vector3 r,float w,Color col){
            Beam(c-r*w*.5f,c+r*w*.5f,.147f,.407f,col);
            foreach(int j in sides)Lettering(title,c+Vector3.Cross(Y,r)*j*.081f,r*j,.203f,wtMilk);
        }
        Arm("RUSSET",post+Y*2.68f+Z*.63f,Z,1.46f,wtBlue);
        Arm("WATCH",post+Y*2.226f+X*.61f,X,1.428f,ipWax);
        Arm("LOW FORK",post+Y*1.772f-X*.79f,X,1.84f,wtInk);
        IpFinish("Spatfall shell table",sfHub,sfPaint);
        var lintel=P(-5.712f,2.735f,-1.05f);
        Arm("WHITE FOREST",lintel,Z,2.762f,wtInk);
        foreach(int e in sides)Drum(lintel+Z*(e*1.299f)-Y*2.735f,lintel+Z*(e*1.299f)+Y*.293f,.067f,.049f,wtWire,10);
        IpFinish("Spatfall forest gate",lintel,sfPaint);
    }
    void SfPhotos(){
        HazePhotos("After",SfOut,shot=>{
            int i=0;void V(string name,Vector3 a,Vector3 b,float f=70)=>shot((++i).ToString("00")+" "+name,a,b,f);
            V("Fen from above",P(-134,111,-58),P(-49,0,5),66);
            V("The western door",P(.02f,1.61f,-2.95f),P(-7,1.55f,-1),80);
            V("Crossing",P(-7,1.62f,-1),P(-29,3.33f,0));
            V("Mouth",P(-17,2.436f,-.197f),P(-29,3.82f,0),78);
            V("Wicker",P(-26,2.61f,.24f),P(-40,3.11f,0),79);
            V("Inside",P(-34,2.61f,-.34f),P(-23,4.04f,.08f),81);
            V("Three ways",P(-38,2.61f,0),sfHub+Y*1.385f,84);
            V("Trays",sfHub+P(-2.2f,1.61f,1.37f),sfHub+P(-2.46f,1,2.46f),74);
            V("Where the tide turns",sfHub+P(0,1.61f,-1),sfDeck+Y*1.5f);
            V("Lifted baskets",sfDeck+P(0,1.61f,.94f),sfDeck+P(.11f,.941f,-3.71f),78);
            V("Weave",sfDeck+P(-1.852f,1.31f,-2.412f),sfDeck+P(-1.91f,.51f,-3.68f),72);
            V("In the shallows",P(-56,.504f,-17),P(-33,.79f,-19));
            V("Going up",P(-43,2.78f,12),P(-53,4,35));
            V("Russet gate",P(-61.59f,6.8f,54.66f),P(-49,2,17));
            V("In the reeds",P(-66,2.53f,-22),P(-77.56f,2.89f,-31),74);
            V("Low Fork",P(-77.56f,3.17f,-31),P(-65,2,-21),72);
            V("From the nest",P(-91,2.6f,-16),P(-61,2,-15));
            V("New turning",P(-53,2.66f,-3.4f),P(-40,2.386f,0));
            V("From the pool",P(-25,1.136f,-29),P(-35,2,-16),70);
            V("Going home",P(-17.94f,2.504f,-.214f),P(-3,1.31f,-1.182f));
        },20);
    }
    [MenuItem("Tools/Nightjar/Build Spatfall")]
    static void SfBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=WtScene&&s.path!=SfScene)throw new Exception("Open saved Trials, Watch or Spatfall");
        if(s.path!=SfScene){
            if(File.Exists(SfScene)||!AssetDatabase.CopyAsset(WtScene,SfScene))throw new Exception("Open existing Spatfall");
            s=EditorSceneManager.OpenScene(SfScene);
        }else File.Copy(SfScene,"Library/NightjarReview/Spatfall "+DateTime.UtcNow.Ticks+".unity");
        if(s.path!=SfScene||!GameObject.Find("/"+WtRoot))throw new Exception("Missing watch");
        var prior=GameObject.Find("/"+SfRoot);if(prior)Object.DestroyImmediate(prior);
        var m=AssetDatabase.LoadAssetAtPath<Material>(FnDir+"/Sedge and alder.mat");
        var ink=AssetDatabase.LoadAssetAtPath<Material>(WtDir+"/Watch.mat");
        if(!m||!ink)throw new Exception("Material");
        var k=new Keelhouse{root=new GameObject(SfRoot).transform,shellSteps=m,wetSurface=m,sfPaint=ink};
        k.SfLayout();k.SfStation();
        k.SfCut("Bloom 18 The low fork","Forest");k.SfCut("Bloom 17 Russet channel","Cutters");
        k.SfReed();k.BuildRoadsBl();k.SfShelter();k.SfWork();
        Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Spatfall");
        k.SfChecks();k.SfPhotos();CxLog("Spatfall complete");
    }
 }
}
