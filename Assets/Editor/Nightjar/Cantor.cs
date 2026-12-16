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
    const string CtOut=SfOut+"/Cantor",CtRoot="Cantor - orchard instruments and fitting walk";
    readonly List<string> ctParts=new List<string>{"part\tlevel\tvertices\ttriangles"};
    readonly List<string> ctLines=new List<string>{"path\ta\tb\twidth\tplanks"};
    static readonly Color ctOx=GcMat("AD4025",2),ctLit=GcMat("D96231",2),ctDark=GcMat("693624",2),ctBlack=GcMat("243B42",2),
        ctJade=GcMat("318987",4),ctGold=GcMat("D9A451",2),ctOld=GcMat("886637",2),ctIvory=GcMat("FBD99C",2),ctShade=GcMat("495B61",2);
    Material ctPaint;
    bool ctLow;
    void CtPair(string part,Vector3 pivot,Action build,bool timber=false){
        MeshFilter first=null;
        foreach(bool low in new[]{false,true}){
            ctLow=low;
            build();
            if(indices.Count==0||verts.Count!=colors.Count||verts.Count!=normals.Count)throw new Exception(part);
            if(timber)WetTag(0);
            if(wetUv.Count!=(timber?verts.Count:0))throw new Exception("Cantor UV "+part);
            for(int j=0;j<verts.Count;j++)verts[j]-=pivot;
            ctParts.Add($"{part}\t{(low?"far":"near")}\t{verts.Count}\t{indices.Count/3}");
            var mesh=WorksMesh("Cantor "+(low?"far ":"")+part);
            if(timber){mesh.SetUVs(3,wetUv);wetUv.Clear();EditorUtility.SetDirty(mesh);}
            if(!low)first=Mount(root,mesh,timber?fenSurface:ctPaint,pivot,false).GetComponent<MeshFilter>();
            else{
                if(ReachCount(mesh)>=ReachCount(first.sharedMesh))throw new Exception("Check far geometry "+part);
                var group=AddDistant(first,mesh);
                var levels=group.GetLODs();
                levels[0].screenRelativeTransitionHeight=Clamp(group.size/(2.3f*(timber?54:part.StartsWith("Voice")?127:62)),.045f,.57f);
                group.SetLODs(levels);
            }
        }
    }
    // Each yoke has a continuous sweep into both legs. Rotate the section and its highlights through the bend.
    void CtInstrument(Vector3 q,int id,float trolley){
        float level=new[]{.38f,2.86f,1.03f,4.74f,.64f}[id];
        float curve=1.054f, shoulder=level+11.8f+1.41f*Sin(id*1.7f);
        float turn=.16f*Sin(2.18f*id);
        var side=X*Cos(turn)+Z*Sin(turn);var normal=Vector3.Cross(side,Y);
        Vector3 C(float a,float h)=>q+side*a+Y*h;
        // The dark inset is a dished sounding plate inside the rim, still flush with the old solid footing.
        Drum(q-Y*3.6f,q-Y*.281f,1.226f,1.276f,ctBlack,ctLow?10:24);
        Drum(q-Y*.38f,q-Y*.062f,1.476f,1.422f,ctJade,ctLow?12:32);
        Drum(q-Y*.062f,q+Y*.034f,1.428f,1.42f,ctBlack,ctLow?12:32);
        if(!ctLow){
            GcRing(q+Y*.051f,Y,1.443f,.078f,.08f,ctGold,32);
            for(int i=0;i<16;i++){
                var p=q+Horiz(i*PI/8)*1.429f;
                Drum(p-Y*.341f,p-Y*.042f,.069f,.055f,ctOld,6);
            }
        }
        int spans=ctLow?8:24,n=ctLow?7:14;
        Vector3 Pt(float a,float h,float t,float r,int k){
            float b=2*PI*k/n;
            return C(a,h)+(side*Cos(t)+Y*Sin(t))*(r*Cos(b))+normal*(r*.89f*Sin(b));
        }
        var body=ctLow?ctGold:GcMat("CD9652",2);
        Vector3[] last=null;
        void Slice(float a,float h,float theta,float r,Color tint){
            var next=new Vector3[n];
            for(int i=0;i<n;i++)next[i]=Pt(a,h,theta,r,i);
            if(last!=null){
                for(int k=0;k<n;k++){
                    int j=(k+1)%n;
                    var col=tint;
                    if(!ctLow&&tint==body)col=k==3||k==10?ctIvory:k==6||k==7?ctOld:body;
                    Face(last[k],last[j],next[j],next[k],col);
                }
            }else Cap(next,tint,false);
            last=next;
        }
        Slice(curve,level,0,.171f,ctOld);
        Slice(curve,level+.17f,0,.244f,ctGold);
        Slice(curve,shoulder,0,.279f,body);
        for(int j=1;j<=spans;j++){
            float a=PI*j/spans;
            Slice(curve*Cos(a),shoulder+curve*Sin(a),a,.279f+.135f*Pow(Sin(a),4),body);
        }
        Slice(-curve,level+.17f,PI,.244f,body);
        Slice(-curve,level,PI,.171f,ctGold);Cap(last,ctOld,true);
        foreach(int e in sides){
            var p=C(curve*e,level);
            Drum(p+Y*.176f,p+Y*.291f,.248f,.248f,ctOld,n);
            if(ctLow)continue;
            GcRing(p-Y*level+Y*.054f,Y,.286f,.061f,.066f,ctGold,16);
            for(int i=0;i<=id;i++)GcRing(p+Y*(.455f+.157f*i),Y,.251f,.056f,.053f,ctJade,14);
            var t=C(curve*e,shoulder);
            Drum(t-Y*.63f,t-Y*.415f,.297f,.293f,ctOld,n);
            Drum(t-Y*.56f,t-Y*.5f,.298f,.298f,ctIvory,n);
        }
        var pin=C(0,shoulder+curve+.94f);
        Drum(pin-Y*.81f,pin+Y*.56f,.234f,.138f,ctGold,12);
        Drum(pin-Y*.51f,pin-Y*.35f,.367f,.296f,ctOld,12);
        pin+=Y*.785f;
        Block(pin,.87f,.966f,.769f,ctOx);
        foreach(int e in sides){
            Drum(pin+Z*(.3f*e),pin+Z*(.489f*e),.384f,.371f,ctBlack,12);
            Drum(pin+Z*(.482f*e),pin+Z*(.52f*e),.161f,.128f,ctGold,10);
            var v=pin+X*.413f*e;
            Drum(v,q+X*.413f*e+Y*trolley,.044f,.044f,ctBlack,ctLow?5:8);
        }
    }
    void CtTower(Vector3 p,int id){
        float h=28.47f;
        Vector3 Q(float x,float y,float z=0)=>p+P(x,y,z);
        Color red=id%2==0?ctOx:ctLit;
        // Four shoes bolt into the old socket. The middle casing encloses the countershaft.
        Block(Q(0,-.907f),1.317f,2.31f,1.317f,ctBlack);
        Block(Q(0,.132f),2.59f,.436f,2.59f,ctShade);
        Drum(p+Y*.186f,p+Y*2.046f,.855f,.734f,ctDark,10);
        float R(float v)=>1.076f-.331f*v;
        Vector3 Joint(int a,int b,float v)=>Q(a*R(v),Lerp(.257f,h-.79f,v),b*R(v));
        foreach(int a in sides)foreach(int b in sides){
            var shoe=Joint(a,b,0);
            Block(shoe+Y*.198f,.457f,.53f,.457f,ctDark);
            Beam(shoe,Joint(a,b,1),.191f,.191f,red);
        }
        int bays=ctLow?7:11;
        foreach(int s in sides)for(int j=0;j<bays;j++){
            float a=(float)j/bays,b=(j+1f)/bays;
            int d=j%2==0?1:-1;
            float w=ctLow?.165f:.106f;
            Beam(Joint(s,d,a),Joint(s,-d,b),w,w,red);
            Beam(Joint(-d,s,a),Joint(d,s,b),w,w,red);
            if(ctLow)continue;
            Beam(Joint(s,-1,b),Joint(s,1,b),.122f,.137f,ctDark);
            Beam(Joint(-1,s,b),Joint(1,s,b),.122f,.137f,ctDark);
            for(int sign=-1;sign<2;sign+=2)Block(Joint(s,sign,b),.247f,.314f,.247f,j%4==2?wtMilk:ctLit);
        }
        if(!ctLow){
            for(int s=0;s<2;s++)Beam(Q(-.246f+.492f*s,.41f),Q(-.246f+.492f*s,h-.86f),.047f,.057f,ctShade);
            for(int j=0;j<82;j++)Beam(Q(-.26f,.61f+j*.326f),Q(.26f,.61f+j*.326f),.042f,.038f,ctOld);
            foreach(int j in new[]{3,6,9})Block(Q(0,Joint(1,1,j/11f).y-p.y,.431f),1.57f,.11f,.686f,ctShade);
        }
        Drum(Q(0,h-1.09f),Q(0,h-.499f),1.271f,1.321f,ctBlack,14);
        Drum(Q(0,h-.5f),Q(0,h-.332f),1.34f,1.34f,ctGold,14);
        Block(Q(0,h-.21f),4.26f,.39f,3.334f,ctDark);
        // Tied triangular boom, a short return arm and the counterweight stack.
        Beam(Q(-18.7f,h+1.51f),Q(6.4f,h+1.51f),.182f,.194f,red);
        foreach(int s in sides){
            var a=Q(0,h+6.35f,.293f*s);
            Beam(Q(-1.29f,h,.821f*s),a,.205f,.199f,red);
            Beam(Q(1.29f,h,.821f*s),a,.214f,.211f,red);
            Beam(Q(-18.7f,h,.782f*s),Q(6.4f,h,.782f*s),.194f,.207f,red);
            Drum(a,Q(-17.46f,h+1.51f),.046f,.046f,ctBlack,6);
            Drum(a,Q(5.384f,h,.782f*s),.065f,.065f,ctBlack,6);
            if(!ctLow)Drum(a,Q(-8.027f,h+1.51f),.049f,.049f,ctBlack,6);
            int steps=ctLow?11:18;
            for(int j=0;j<steps;j++){
                float x=Lerp(-18.7f,6.4f,(float)j/steps),y=Lerp(-18.7f,6.4f,(j+1f)/steps);
                var mid=Q((x+y)*.5f,h+1.51f);
                var col=j==0||j==steps-1?wtMilk:red;
                Beam(Q(x,h,s*.782f),mid,.099f,.11f,col);
                Beam(mid,Q(y,h,s*.782f),.099f,.11f,col);
                if(s==1&&!ctLow)Beam(Q(x,h,-.782f),Q(x,h,.782f),.09f,.082f,ctDark);
            }
        }
        Block(Q(0,h+6.35f),.701f,.46f,1.172f,red);
        for(int j=0;j<5;j++)Block(Q(3.65f+j*.537f,h-.84f),.49f,1.89f,2.312f,j==0?ctLit:ctShade);
        Block(Q(4.64f,h-1.78f),3.099f,.116f,2.58f,ctDark);
        var cab=Q(-1.084f,h+1.29f,-1.759f);
        Block(cab-Y*.778f,2.412f,1.19f,1.764f,red);
        Block(cab+Y*.394f,2.36f,1.23f,1.676f,ctBlack);
        Block(cab+Y*1.07f,2.68f,.198f,2.12f,wtMilk);
        Block(cab-Y*1.32f,3.23f,.206f,2.424f,ctShade);
        if(!ctLow){
            for(int i=-2;i<=2;i++)Block(cab+P(.584f*i,.399f,-.861f),.07f,1.247f,.126f,red);
            foreach(int s in sides){
                Block(cab+P(-1.184f,.399f,s*.75f),.095f,1.271f,.128f,red);
                Block(Q(4.71f,h-.824f,s*1.188f),2.93f,.128f,.095f,wtMilk);
                for(int i=0;i<6;i++)Block(Q(-15+(i-2.5f)*.294f,h-.385f,s*.696f),.159f,.542f,.292f,i%2==0?ctGold:ctBlack);
            }
            var drum=Q(2.38f,h+.57f);
            Drum(drum-Z*.673f,drum+Z*.673f,.51f,.51f,ctBlack,12);
            for(int j=-4;j<=4;j++)GcRing(drum+Z*(j*.143f),Z,.545f,.073f,.09f,ctOld,12);
            Drum(drum-Y*.358f,Q(-15,h+.212f),.041f,.041f,ctBlack,6);
        }
        Block(Q(-15,h-.291f),1.974f,.461f,1.566f,ctLit);
        CtInstrument(p-X*15,id,h-.244f);
    }
    void CtTimber(Transform[] paths){
        int id=0;
        foreach(var path in paths){
            var t=path.forward;var a=path.right;var up=path.up;
            float length=path.lossyScale.z,radius=path.lossyScale.x*.5f;
            var start=path.position+up*.164f-t*length*.5f;
            var end=start+t*length;
            int pieces=CeilToInt(length/.287f);
            if(!ctLow)ctLines.Add($"{++id}\t{CxStr(start)}\t{CxStr(end)}\t{radius*2:F3}\t{pieces}");
            Beam(start-up*.205f,end-up*.205f,radius*2-.008f,.233f,H("604332"));WetTag(0);
            if(ctLow){
                int n=verts.Count;
                var w=a*radius;
                Face(start-w,start+w,end+w,end-w,H("A57552"));
                if(n+4!=verts.Count)throw new Exception("Empty run");
                wetUv.Add(new Vector4(0,0,2*radius,42));wetUv.Add(new Vector4(2*radius,0,2*radius,42));
                wetUv.Add(new Vector4(2*radius,pieces,2*radius,42));wetUv.Add(new Vector4(0,pieces,2*radius,42));
            }else{
                for(int j=0;j<pieces;j++){
                    var x=Vector3.Lerp(start,end,j/(float)pieces);
                    var y=Vector3.Lerp(start,end,(j+.985f)/pieces);
                    var w=a*radius;
                    var hue=Color.Lerp(H("885A40"),H("BB9163"),.52f+.29f*Sin(j*3.152f+id*9)+.17f*Sin(12.39f*j));
                    WetBoard(x-w,x+w,y+w,y-w,hue,.097f);
                }
            }
        }
    }
    void CtFurniture(Transform[] parts){
        foreach(var part in parts){
            var t=part.forward;var a=part.right;var up=part.up;
            var centre=part.position;float dist=part.lossyScale.z;
            var p=centre-t*dist*.5f;var q=centre+t*dist*.5f;
            switch(part.name){
            case "Stanchion":{
                var baseP=centre-up*.52f;
                var head=centre+up*.52f;
                Drum(baseP,head,.069f,.045f,ctBlack,ctLow?5:8,false);
                if(ctLow)break;
                Block(baseP+up*.042f,.23f,.118f,.226f,ctOld);
                Drum(baseP+up*.092f,baseP+up*.218f,.103f,.066f,ctShade,8,false);
                foreach(int j in sides){
                    var u=baseP+P(.073f*j,.098f,.072f*j);
                    Drum(u,u+up*.024f,.022f,.019f,ctGold,6,false);
                }
                Drum(centre-up*.155f,centre-up*.051f,.073f,.073f,ctJade,8);
                Drum(head-up*.153f,head-up*.03f,.057f,.105f,ctOld,8);
                Drum(head-up*.087f,head-up*.041f,.094f,.094f,ctGold,8,false);
                break;
            }
            case "Rail infill":Drum(p,q,.033f,.033f,ctBlack,ctLow?4:7,false);break;
            case "Edge stripe":Beam(p+up*.016f,q+up*.016f,.136f,.026f,ctOld);break;
            case "Handrail":{
                Drum(p,q,.066f,.066f,ctDark,ctLow?5:10);
                if(ctLow)break;
                // Porcelain sleeves and chased ferrules mark the bay ends, with a plain uninterrupted handhold.
                int count=CeilToInt(dist/4.35f);
                for(int j=0;j<=count;j++){
                    var here=Vector3.Lerp(p,q,(float)j/count);
                    var first=here-(j==0?0:.107f)*t;var last=here+(j==count?0:.107f)*t;
                    Drum(first,last,.072f,.072f,ctGold,10);
                    Drum(first+t*.022f,last-t*.022f,.074f,.074f,j%4==0?wtMilk:ctJade,10);
                }
                break;
            }
            }
        }
    }
    void CtRecord(string folder){
        HazePhotos(folder,CtOut,shot=>{
            int i=0;
            void V(string title,Vector3 p,Vector3 look,float f=72)=>shot((++i).ToString("00")+" "+title,p,look,f);
            V("Orchard from the causeway",P(46,1.61f,25),P(90,12,17),72);
            V("Oldest voice",P(69,1.61f,25),P(79,10.2f,19),78);
            V("Beside the cup",P(84.96f,1.61f,18.63f),P(79,1.1f,19),75);
            V("From the crane wharf",P(85,1.61f,44),P(98,10,25),81);
            V("The whole rank",P(79,22,79),P(99,11,12),78);
            V("Counterweights",P(94,28.76f,5),P(92,28,19),81);
            V("Lift block",P(70,14.25f,10),P(64,14,3),65);
            V("Growth rings",P(84.77f,1.48f,4.11f),P(79,.78f,3),70);
            V("The fork",P(63,2.31f,19),P(64,8,3),67);
            V("Upper approach",P(70.41f,5.86f,45.6f),P(92,5,36),75);
            V("Fittings",P(49.16f,1.41f,24.24f),P(50.17f,.88f,23.39f),64);
            V("Underfoot",P(42,1.61f,25),P(43.63f,.17f,24.57f),77);
            V("Into town",P(80,1.61f,25),P(28,1.26f,25),81);
            V("A drying bed",P(87.68f,1.61f,8.18f),P(90,1.56f,6.77f),69);
            V("Both ranks",P(136,37,-44),P(113,11,24),87);
            V("Shell tenants",P(106,1.61f,7),P(117,6.01f,5),78);
            V("From the Sound",P(28,17,-43),P(100,9,15),62);
            V("Through the last eye",P(125,1.61f,-1),P(124,9,19),73);
        },18);
    }
    void CtFit(){
        var original=GameObject.Find("/Nightjar - Lockwater").transform;
        var orchard=original.Find("Orchard - growing beds");
        var quay=original.Find("Orchard - cultivation walk");
        if(!orchard||!quay)throw new Exception("Orchard trees changed");
        var mast=orchard.Cast<Transform>().Where(t=>t.name=="Cultivation crane").OrderBy(t=>t.position.x).ToArray();
        var oldNames=new[]{"Cultivation crane","Jib","Stay","Cable","Suspension crossbar","Tuning pedestal","Tuning stem","Tuning yoke","Tine"};
        var removed=orchard.Cast<Transform>().Where(t=>oldNames.Contains(t.name)).ToArray();
        var timber=quay.Cast<Transform>().Where(t=>t.name=="Promenade").OrderBy(t=>t.position.x).ToArray();
        var furniture=quay.Cast<Transform>().Where(t=>t.gameObject.activeInHierarchy).Where(t=>t.name=="Handrail"||t.name=="Stanchion"||t.name=="Rail infill"||t.name=="Edge stripe").ToArray();
        if(mast.Length!=5||removed.Length!=50||timber.Length!=12||furniture.Length!=218)
            throw new Exception($"Check Lockwater {mast.Length} {removed.Length} {timber.Length} {furniture.Length}");
        var hide=removed.Concat(timber).Concat(furniture).Select(t=>t.GetComponent<MeshRenderer>()).ToArray();
        if(hide.Any(r=>!r)||timber.Any(t=>!t.GetComponent<Collider>()))throw new Exception("Check original decks");
        for(int i=0;i<mast.Length;i++){
            var p=mast[i].position;p.y=0;
            if((p-P(79+i*15,0,3+16*(i%3))).sqrMagnitude>.001f)throw new Exception("Orchard shifted");
            CtPair("Voice "+(i+1),p+P(-6,14,0),()=>CtTower(p,i));
        }
        // Sort the working quays into independent distance groups without breaking the long bridge.
        int patch=0;
        foreach(var set in timber.GroupBy(a=>a.position.x<80?0:a.position.x<101?1:2)){
            var deck=set.ToArray();
            var o=deck[0].position;
            CtPair("Deck "+(++patch),o,()=>CtTimber(deck),true);
        }
        patch=0;
        foreach(var set in furniture.GroupBy(a=>a.position.x<83?0:a.position.x<101?1:2)){
            var rail=set.ToArray();
            var o=rail[0].position;
            CtPair("Guard "+(++patch),o,()=>CtFurniture(rail));
        }
        File.WriteAllLines(CtOut+"/Parts.tsv",ctParts);
        File.WriteAllLines(CtOut+"/Boards.tsv",ctLines);
        foreach(var r in hide)r.enabled=false;
    }
    [MenuItem("Tools/Nightjar/Fit Cantor")]
    static void CtBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=SfScene&&s.path!=QuScene)throw new Exception("Open saved Trials or Spatfall");
        if(s.path!=SfScene)s=EditorSceneManager.OpenScene(SfScene);
        if(s.path!=SfScene||!GameObject.Find("/"+FlagRoot))throw new Exception("Missing flag beds");
        File.Copy(SfScene,"Library/NightjarReview/Spatfall before Cantor "+DateTime.UtcNow.Ticks+".unity");
        var prior=GameObject.Find("/"+CtRoot);
        var k=new Keelhouse{ctPaint=AssetDatabase.LoadAssetAtPath<Material>(WtDir+"/Watch.mat"),fenSurface=AssetDatabase.LoadAssetAtPath<Material>(FnDir+"/Sedge and alder.mat")};
        if(!k.ctPaint||!k.fenSurface)throw new Exception("Missing materials");
        if(!prior)k.CtRecord("Before");
        k.root=new GameObject(CtRoot).transform;
        try{k.CtFit();}catch{Object.DestroyImmediate(k.root.gameObject);throw;}
        if(prior)Object.DestroyImmediate(prior);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Cantor");
        CxCheck();k.CtRecord("After");CxLog("Cantor complete");
    }
 }
}
