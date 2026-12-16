using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly Vector3 srStart=P(1055,1.94f,-1462),srEnd=P(1055,1.94f,-1398),srMeet=P(1073,1.08f,-1292);
    static readonly Color srTeal=H("4A847B"),srBlack=H("363B39"),srCloth=H("FFF0C8"),srRed=H("C74720"),srGold=H("D49D56"),
        srSalt=H("A49880"),srPine=H("AD7751"),srRust=H("97442F"),srDark=H("5E4634");
    Material srCoat;
    bool srFar;
    void SrPart(string key,int kind=0,bool solid=false){
        if(verts.Count==0)throw new Exception("No geometry "+key);
        WetTag(kind);if(wetUv.Count!=verts.Count)throw new Exception("Wash material drift "+key);
        var mesh=WorksMesh("Wash "+(srFar?"far ":"")+key);
        mesh.SetUVs(3,wetUv);wetUv.Clear();EditorUtility.SetDirty(mesh);
        if(!srFar)Mount(root,mesh,srCoat,Vector3.zero,solid);
        else{
            var f=root.Find("Wash "+key).GetComponent<MeshFilter>();
            if(ReachCount(mesh)>=ReachCount(f.sharedMesh))throw new Exception("Check detail "+key);
            var group=AddDistant(f,mesh);var levels=group.GetLODs();
            levels[0].screenRelativeTransitionHeight=Clamp(group.size/(2.48f*(36+.54f*group.size)),.076f,.48f);group.SetLODs(levels);
        }
    }
    void SrPair(Action draw){draw();srFar=true;draw();srFar=false;}
    void SrEntrance(){
        var f=GameObject.Find("Feeder DRAFT frames").GetComponent<MeshFilter>();
        string link=SrOut+"/Frames.txt";
        if(!File.Exists(link))File.WriteAllText(link,AssetDatabase.GetAssetPath(f.sharedMesh));
        var original=AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(link));
        var p=P(1095,51.74f,-1338);
        BoreBatch(f,original,new List<VoidSpace>{new VoidSpace(p+Z*1.88f,p+Z*4.6f,1.98f,.25f,2.3f)},"Wash station opening");
        var far=f.transform.Find(FarTag);
        if(far){
            var m=f.sharedMesh;var copy=new OffshoreMesh(m,true).Finish(m);
            string path=SrDir+"/Station distant.asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!old){old=copy;AssetDatabase.CreateAsset(copy,path);}else{old.Clear();EditorUtility.CopySerialized(copy,old);EditorUtility.SetDirty(old);Object.DestroyImmediate(copy);}
            far.GetComponent<MeshFilter>().sharedMesh=old;
        }
        foreach(int s in sides){
            var at=p+X*(s*1.965f)+Y*(s*.13f)+Z*3.05f;
            Bar(at-Y*.13f,at+Y*1.13f,.08f,srTeal,9);
            Drum(at+Y*1.064f,at+Y*1.15f,.093f,.09f,srGold,9);
        }
        SrPart("Gate collars",1,true);
    }
    void SrWays(bool make){
        Vector3 south=SrGate(-1480),north=SrGate(-1190),upper=P(1095,51.74f,-1338);
        var lines=new List<Vector3[]>();
        void Track(string name,Vector3 from,Vector3 to,params Vector3[] keys){
            var p=EasedW(keys);
            var pts=new[]{from}.Concat(p).Append(to).ToArray();lines.Add(pts);
            routes.Add((name,pts));
            Vector3 Rgt(int i)=>Vector3.Cross(Y,p[Min(i+1,p.Length-1)]-p[Max(0,i-1)]).normalized;
            foreach(int side in sides)routes.Add((name+" flank "+side,new[]{from}.Concat(p.Select((q,i)=>q+Rgt(i)*side*.94f)).Append(to).ToArray()));
            if(!make)return;
            // Break the long approach into separate visible reaches. The grain
            // follows each sawn board across the width of the walk.
            int part=0;
            for(int j=1;j<p.Length;j++){
                var a=p[j-1];var b=p[j];var r=Rgt(j-1)*1.81f;var t=Rgt(j)*1.81f;
                var down=Y*.29f;
                Face(a-r,b-t,b+t,a+r,srDark);
                Face(a+r-down,b+t-down,b-t-down,a-r-down,srBlack);
                foreach(int s in sides){
                    var u=a+r*s;var v=b+t*s;
                    Beam(u-Y*.19f,v-Y*.19f,.129f,.37f,srTeal);
                    Beam(u+Y*.095f,v+Y*.095f,.079f,.12f,srPine);
                    Bar(u-Y*.22f,u+Y*1.057f,.059f,srTeal,7);
                    Bar(u+Y*.97f,u+Y*1.088f,.074f,srGold,7);
                    if(j==p.Length-1)Bar(v-Y*.14f,v+Y*1.075f,.061f,srTeal,7);
                    if(a.y>3.21f){
                        Beam(u+Y*1.02f,v+Y*1.02f,.084f,.081f,srPine);
                        Beam(u+Y*.52f,v+Y*.52f,.041f,.039f,srTeal);
                    }else{
                        var mid=(u+v)*.5f+Y*.837f;
                        Bar(u+Y*.962f,mid,.033f,bone,6);Bar(mid,v+Y*.962f,.033f,bone,6);
                    }
                }
                WetTag(1);
                Beam(a-r-down,a+r-down,.23f,.21f,srDark);
                int n=CeilToInt(Vector3.Distance(a,b)/.325f);
                for(int i=0;i<n;i++){
                    float k=i/(float)n,l=(i+.969f)/n;
                    var g=Vector3.Lerp(a,b,k)+Y*.015f;var q=Vector3.Lerp(a,b,l)+Y*.015f;
                    var w=Vector3.Lerp(r,t,k)*.965f;var x=Vector3.Lerp(r,t,l)*.965f;
                    WetBoard(g-w,g+w,q+x,q-x,Shade(srPine,.89f+.13f*Cos(i*16.7f+j*2)));
                }
                if(j%19==0||j==p.Length-1)SrPart(name+" "+(++part),0,true);
            }
            float reach=3;int count=0;
            for(int j=1;j<p.Length;j++){
                var u=p[j-1];var v=p[j];
                reach+=Vector3.Distance(u,v);var w=Rgt(j);
                if(reach>(v.y>10?17:9)&&j<p.Length-2){
                    reach=0;count++;
                    float rad=v.y>10?.47f:.193f;
                    foreach(int s in sides){
                        var q=v+s*w*1.43f;
                        var foot=P(q.x,-5.8f,q.z)+s*w*(v.y*.041f);
                        Drum(foot,q-Y*.39f,rad*1.34f,rad,srTeal,9);
                        Drum(foot+Y*4.2f,foot+Y*6.02f,rad*1.86f,rad*1.84f,srSalt,11);
                        Beam(q-Y*Min(4,v.y*.6f),v-Y*.47f,.213f,.218f,srRust);
                    }
                    Beam(v-w*2-Y*.442f,v+w*2-Y*.442f,.446f,.37f,srTeal);
                }
                foreach(int s in sides)Beam(u-Y*.411f+Rgt(j-1)*1.22f*s,v-Y*.411f+w*1.22f*s,.246f,.343f,srRust);
            }
            SrPart(name+" legs",1,true);
        }
        Track("South bend",south,srStart,south+X*6.63f+Y*.022f,south+X*12,
            P(945,39,-1482),P(970,31,-1507),P(996,24,-1516),P(1027,16,-1510),
            P(1040,10,-1493),P(1040,6,-1477),P(1055,2.17f,-1470),srStart-Z*3.94f);
        Track("The piles",srEnd,srMeet,srEnd+Z*3.94f,P(1055,1.1f,-1384),P(1065,.81f,-1363),P(1077,1.25f,-1348),
            P(1082,1.27f,-1323),P(1073,1.08f,-1307),srMeet-Z*3.94f);
        Track("North bend",srMeet,north,srMeet-X*3.94f,P(1052,1.04f,-1292),P(1038,1.14f,-1284),
            P(1031,2.02f,-1269),P(1031,3.19f,-1251),P(1008,6.77f,-1244),P(984,11.2f,-1252),
            P(953,18.8f,-1235),P(936,25,-1203),P(916,29,-1190),north+X*12,north+X*5.53f+Y*.078f);
        Track("Station descent",upper,srMeet,upper+Z*2.74f,upper+Z*7,P(1096,47,-1306),P(1117,41,-1289),
            P(1132,33,-1254),P(1130,25,-1224),P(1108,18,-1206),P(1081,12,-1218),
            P(1073,8,-1241),P(1073,2,-1277),srMeet+Z*3.94f);
        var low=EasedW(new[]{P(1046.51f,.012f,-1411),P(1046.51f,.052f,-1415.4f),P(1039,.14f,-1416),P(1039,.14f,-1422),P(1039,.14f,-1443),P(1039,.14f,-1450),P(1046.51f,.052f,-1450.6f),P(1046.51f,.012f,-1455)});
        var circuit=new[]{P(1055,1.94f,-1409),P(1052.21f,1.966f,-1409),P(1046.51f,.012f,-1409)}.Concat(low).Append(P(1046.51f,.012f,-1457)).Append(P(1052.21f,1.966f,-1457)).Append(P(1055,1.94f,-1457)).ToArray();
        routes.Add(("Wash pontoon",circuit));lines.Add(circuit);
        var work=new[]{P(1039,.14f,-1443),P(1038,.142f,-1443),P(1036,.329f,-1443),P(1003,.329f,-1443)};
        routes.Add(("Thinning boards",work));lines.Add(work);
        SrSlipTests();
        if(make)File.WriteAllLines(SrOut+"/Paths.tsv",lines.Select(p=>string.Join(" ",p.Select(v=>$"{v.x:F3},{v.y:F3},{v.z:F3}"))));
        routes.Add(("Second Wash arcade",new[]{srStart,P(1055,1.94f,-1433),srEnd}));
        routes.Add(("Work side",new[]{srStart,P(1061,1.94f,-1462),P(1061,1.94f,-1398),srEnd}));
        routes.Add(("Second Wash via station",lines[3].Concat(lines[1].Reverse().Skip(1)).Append(srStart).Concat(lines[0].Reverse().Skip(1)).ToArray()));
        routes.Add(("Second Wash via roots",lines[0].Append(srEnd).Concat(lines[1].Skip(1)).Concat(lines[2].Skip(1)).ToArray()));
    }
 }
}
