using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string FlagRoot="Lockwater - flag beds",FlagOld="Marsh - reed beds";
    readonly List<(Vector3 p,Vector3 along,float radius,int seed)> flagRafts=new List<(Vector3,Vector3,float,int)>();
    readonly List<(Vector3 a,Vector3 b)> flagWalks=new List<(Vector3,Vector3)>();
    static float FlagDistance(Vector3 p,Vector3 a,Vector3 b){
        var d=b-a;d.y=0;p-=a;p.y=0;
        return (p-Clamp01(Vector3.Dot(p,d)/Max(.0001f,d.sqrMagnitude))*d).magnitude;
    }
    float FlagGap(Vector3 p){
        float v=100;
        foreach(var e in flagWalks)v=Min(v,FlagDistance(p,e.a,e.b));
        return v;
    }
    void FlagSites(Transform old){
        foreach(var row in File.ReadAllLines(SfOut+"/Curves.tsv").Skip(1)){
            var line=row.Split('\t')[1].Split(' ').Select(CxRead).ToArray();
            for(int j=1;j<line.Length;j++)if(Max(line[j-1].x,line[j].x)>-48)flagWalks.Add((line[j-1],line[j]));
        }
        if(flagWalks.Count<10)throw new Exception("Check crossing survey");
        var starts=old.Cast<Transform>().Where(t=>t.name=="Reed island").ToList();
        if(starts.Count!=39||old.childCount!=234)throw new Exception("Check marsh layer");
        // Follow the long axis of the outflow and reserve a water lane between neighbours.
        foreach(var b in starts.OrderByDescending(t=>t.localScale.x)){
            int id=starts.IndexOf(b)+1;
            var dice=new System.Random(id*5683);
            float R()=>(float)dice.NextDouble();
            var origin=b.position;origin.y=WetSea;
            for(int trial=0;trial<56;trial++){
                var p=origin+Horiz(trial*2.4f+id)*(.112f*trial);
                var d=Horiz(.43f*Sin(id*3.81f)+.64f*R()+.19f);
                float r=Min(2.05f,.96f+b.localScale.x*.155f)*Lerp(1,.56f,trial/55f);
                if(FlagGap(p)<2.23f+r||Abs(p.x)<6.87f+r)continue;
                if(flagRafts.Any(o=>(p-o.p).sqrMagnitude<Pow(o.radius+r+.58f,2)))continue;
                // Keep the outer leaves off the landings and clear the submerged trestles.
                if(Physics.CheckBox(p+Y*.54f,P(r+.29f,1.206f,.72f*r+.28f),Quaternion.LookRotation(Vector3.Cross(d,Y),Y),~0,QueryTriggerInteraction.Ignore))continue;
                flagRafts.Add((p,d,r,id));break;
            }
        }
        var f=new List<string>{"island\tcentre\tlong axis\tradius"};
        f.AddRange(flagRafts.Select(t=>t.seed+"\t"+CxStr(t.p)+"\t"+CxStr(t.along)+"\t"+t.radius.ToString("F3")));
        File.WriteAllLines(SfOut+"/Rafts.tsv",f);
        if(flagRafts.Count<8||!flagRafts.Any(t=>t.p.x<0&&FlagGap(t.p)<8))throw new Exception("Too few clear moorings "+flagRafts.Count);
    }

    // The tapering blade, bud and petal all bend with the stalk at the join.
    void FlagRibbon(Vector3 a,Vector3 b,Vector3 w,Vector3 v,Color col,float lo,float hi,float phase,bool seed=false){
        int start=verts.Count;
        Face(a-w,a+w,b+v,b-v,col);
        for(int t=0;t<verts.Count-start;t++)
            wetUv.Add(new Vector4(t<2?lo:hi,phase,(t==0||t==3?-1:1)+(seed?4:0),2));
    }
    void FlagBloom(Vector3 p,float angle,float size,float phase,Color petal,bool far){
        var white=H("FFE8C3");var gold=H("FFC14F");var crook=H("7475B8");
        for(int k=0;k<3;k++){
            var t=Horiz(angle+k*2*PI/3);var w=Vector3.Cross(Y,t);
            Vector3 B(float dist,float h)=>p+(t*dist+Y*h)*size;
            void Petal(Vector3 a,Vector3 b,float left,float right,Color shade){
                FlagRibbon(a,b,w*(left*size),w*(right*size),shade,.54f,.54f,phase);
            }
            if(far){
                Petal(p,B(1.02f,-.3f),.33f,.5f,petal);
                Petal(p,B(-.43f,.96f),.32f,.13f,white);
                continue;
            }
            // Three falls with a warm signal stripe, three lighter upright standards.
            Petal(p,B(.49f,.24f),.096f,.27f,white);
            Petal(B(.49f,.24f),B(.94f,-.06f),.27f,.395f,petal);
            Petal(B(.94f,-.06f),B(1.08f,-.47f),.395f,.206f,Shade(petal,.85f));
            Petal(B(1.08f,-.47f),B(1.03f,-.61f),.206f,.017f,crook);
            Petal(B(.075f,.072f),B(.49f,.287f),.024f,.099f,gold);
            Petal(B(.49f,.287f),B(.899f,.01f),.099f,.012f,gold);
            Petal(p,B(-.36f,.58f),.117f,.28f,Color.Lerp(white,petal,.71f));
            Petal(B(-.36f,.58f),B(-.17f,1.08f),.28f,.049f,Color.Lerp(white,petal,.33f));
        }
    }
    void FlagPlant(Vector3 p,int id,bool bloom,float scale,bool far){
        var dice=new System.Random(id);
        float R()=>(float)dice.NextDouble();
        float angle=6.28f*R(),phase=6.28f*R();
        float h=(.62f+.62f*R())*scale;
        var axis=Horiz(angle);var w=Vector3.Cross(Y,axis);
        var stem=H("88AF6C");
        var blade=Color.Lerp(H("327265"),H("B1C558"),R()*.85f);
        var baseCol=Shade(blade,.49f);
        if(bloom){
            var bud=p+Y*h+axis*(scale*.17f);
            FlagRibbon(p,bud,w*.017f,w*.011f,stem,0,.54f,phase);
            if(!far)FlagRibbon(p,bud,axis*.014f,axis*.011f,stem,0,.54f,phase);
            FlagBloom(bud,angle+.5f,.109f+.064f*R(),phase,Color.Lerp(H("7964C8"),H("A3B8FF"),R()),far);
        }
        int n=far?3:7;
        for(int j=0;j<n;j++){
            float k=j==0?0:((j+1)/2)*(j%2==0?1:-1)/3f;
            var d=Horiz(angle+.31f*Sin(4.4f*j));
            var a=p+axis*k*.07f;
            var mid=a+Y*h*(.44f+.13f*R()-.06f*Abs(k))+d*k*.175f;
            var end=a+Y*h*(.91f+.27f*R()-.64f*k*k)+d*(.471f*k+.087f*R());
            var width=Vector3.Cross(Y,d)*(.034f+.017f*R());
            var tint=Shade(blade,.8f+.39f*R());
            if(far)FlagRibbon(a,end,width*2.45f,width*.13f,tint,0,.47f,phase);
            else{
                FlagRibbon(a,mid,width*.59f,width,Color.Lerp(baseCol,tint,.43f),0,.17f,phase);
                FlagRibbon(mid,end,width,width*.021f,tint,.17f,.47f,phase);
            }
        }
    }
    void FlagBed(Vector3 p,Vector3 d,float r,int id,bool far){
        var n=Vector3.Cross(d,Y);
        var dice=new System.Random(id*7131);
        float R()=>(float)dice.NextDouble();
        var honey=H("C28846");var shadow=H("63462D");
        Vector3 Edge(float t,float w,float h){
            float f=2*PI*t;
            return p+Y*(h+.031f*Sin(4*f+id))+(d*Cos(f)+n*(.605f*Sin(f)+.105f*Cos(f*2)))*r*w*(1+.038f*Cos(5*f+id));
        }
        int count=far?14:32;
        for(int j=0;j<count;j++){
            float a=j/(float)count,b=(j+1f)/count;
            var v=Edge(a,1,.128f);var u=Edge(b,1,.128f);
            Face(p+Y*.133f,p+Y*.133f,u,v,Color.Lerp(H("545828"),H("818639"),.5f+.47f*Sin(a*11+id)));
            Face(v,u,Edge(b,.95f,-.22f),Edge(a,.95f,-.22f),shadow);
            Face(p-Y*.17f,p-Y*.17f,Edge(a,.95f,-.22f),Edge(b,.95f,-.22f),H("41362D"));
            if(far)continue;
            // Twinned osiers pass either side of each stave. Small woven knots bind them together.
            for(int k=0;k<2;k++){
                float y=.059f+k*.061f;
                float s=(j%2==0?1:-1)*(k==0?1:-1)*.025f;
                var q=Edge(a,1.022f+s,y);var w=Edge(b,1.022f-s,y);
                Face(q,w,w+Y*.045f,q+Y*.045f,k==1?honey:H("90613A"));
            }
            var peg=Edge(a,1.021f,.026f);
            if(j%2==0)Drum(peg-Y*.16f,peg+Y*.184f,.025f,.017f,j%8==0?H("D9BD85"):shadow,5,false);
            if(j%8==0)Drum(peg+Y*.149f,peg+Y*.214f,.024f,.023f,H("39A69D"),6);
        }
        var tie=Edge(.5f,1,.12f);
        Drum(tie-Y*3.44f,tie+Y*.42f,.069f,.051f,shadow,7);
        Drum(tie+Y*.318f,tie+Y*.408f,.059f,.058f,H("E89742"),7);
        for(int j=0;j<(far?12:46);j++){
            float t=j*.61803399f;
            var a=Edge(t,.49f+.431f*R(),-.147f);
            var b=a+X*(.074f+.06f*R())-Y*(.26f+.126f*R());
            var c=b+X*.124f+Z*.065f-Y*(.12f+.37f*R());
            var w=Horiz(t*2*PI)*(far?.126f:.044f);
            Face(a-w,a+w,b+w*.53f,b-w*.53f,H("72613D"));
            if(!far)Face(b-w*.53f,b+w*.53f,c+w*.04f,c-w*.04f,H("AD9966"));
        }
        WetTag(1);
        int stems=RoundToInt(8+5*r*r);
        for(int j=0;j<stems;j++){
            bool bloom=(j+id*3)%5==0||(id%3==0&&j%4==0);
            if(far&&!bloom&&j%2!=0)continue;
            float t=(id*.0214f+j*.381966f)%1;
            float f=.846f*Sqrt((.5f+j)/stems);
            var basePoint=Edge(t,f,.087f);
            FlagPlant(basePoint,id*723+j*13,bloom,(1.26f-f*.44f)*(.82f+.18f*Cos(id*1.15f)),far);
        }
    }
    void FlagGarden(){
        Physics.SyncTransforms();
        var old=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Single(t=>t.name==FlagOld);
        FlagSites(old);
        var markers=new List<string>{"patch\tmodel\tvertices\ttriangles\tmin axis distance after wind"};
        for(int i=0;i<4;i++){
            var region=flagRafts.Where(b=>(b.p.x<0?0:2)+(b.p.z<12?0:1)==i).ToList();
            if(region.Count==0)continue;
            foreach(bool far in new[]{false,true}){
                sparseFn=far;
                foreach(var e in region)FlagBed(e.p,e.along,e.radius,e.seed,far);
                if(wetUv.Count!=verts.Count)throw new Exception("Flag vertex channels");
                // All vertices clear the outer edge with the maximum wind displacement included.
                float minimum=100;
                for(int j=0;j<verts.Count;j++){
                    var v=verts[j];var k=wetUv[j];
                    if(v.y<WetSea-.34f)continue;
                    minimum=Min(minimum,FlagGap(v)-(k.w==2?.311f*k.x:0));
                }
                markers.Add(i+"\t"+(far?"far":"near")+"\t"+verts.Count+"\t"+indices.Count/3+"\t"+minimum.ToString("F3"));
                if(minimum<1.52f)throw new Exception("Check flags "+minimum);
                MarkFn("Flag bed "+i,false,true);
            }
        }
        sparseFn=false;
        File.WriteAllLines(SfOut+"/Flag clearances.tsv",markers);
        old.gameObject.SetActive(false);
    }
    static void FlagPhotos(string folder){
        HazePhotos(folder,SfOut,shot=>{
            shot("01 First boards",P(-7,1.62f,-1),P(-29,3.33f,0),70);
            shot("02 Looking back",P(-17.94f,2.504f,-.214f),P(-3,1.31f,-1.182f),70);
            shot("03 Under the lamp",P(-8.54f,1.36f,-.29f),P(-11,.15f,3.18f),75);
            shot("04 Filter",P(-11.53f,1.32f,-1.94f),P(-11.82f,-.135f,-4.5f),64);
            shot("05 From the baskets",P(-25,.667f,3.12f),P(-12,.22f,5.08f),67);
            shot("06 Across the reeds",P(-14,19,33),P(-16,.5f,7.5f),76);
            shot("07 From the station",P(-5,1.61f,-7.71f),P(-14,.3f,-4),72);
            shot("08 Orchard",P(26,1.58f,25.91f),P(25.42f,-.1f,31),77);
            shot("09 East bank",P(18,1.61f,24.1f),P(23,0,16),70);
            shot("10 Watch",P(-31,42,-34),P(1,.1f,9),74);
        },10);
    }
    [MenuItem("Tools/Nightjar/Plant flag beds")]
    static void PlantFlags(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=SfScene&&s.path!=QuScene)throw new Exception("Open Trials or Spatfall");
        if(s.path!=SfScene)s=EditorSceneManager.OpenScene(SfScene);
        if(s.path!=SfScene||!GameObject.Find("/"+SfRoot))throw new Exception("Missing Spatfall");
        File.Copy(SfScene,"Library/NightjarReview/Spatfall before flags "+DateTime.UtcNow.Ticks+".unity");
        var prior=GameObject.Find("/"+FlagRoot);
        if(!prior)FlagPhotos("First marsh");
        var k=new Keelhouse{root=new GameObject(FlagRoot).transform,fenSurface=AssetDatabase.LoadAssetAtPath<Material>(FnDir+"/Sedge and alder.mat")};
        try{
            if(!k.fenSurface)throw new Exception("Missing reed material");
            k.FlagGarden();
        }catch{Object.DestroyImmediate(k.root.gameObject);throw;}
        if(prior)Object.DestroyImmediate(prior);
        Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save marsh");
        CxCheck();FlagPhotos("Flags");k.SfPhotos();CxLog("Flag beds complete");
    }
 }
}
