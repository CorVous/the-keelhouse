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
    static Vector3 SB(float x,float z,float h=0)=>P(572+x,974+h,1414+z);
    static Vector3 CrankPost=>SB(1.23f,1.75f,1.19f);
    static Vector3 BathCentre=>SB(3.1f,1.75f);
    static Vector3 BelowGlass=>SB(3.1f,-1.14f,-2.83f);
    static readonly Color tarSalt=H("492F25"),dryOak=H("AC764B"),slipBlue=H("28606A"),whiteSalt=H("FFF3D6"),shellRose=H("EF897B");
    void SaltConnection(){
        const string label="Stepped evaporation pans";
        var mf=GameObject.Find(Branch+"/"+label).GetComponent<MeshFilter>();
        var far=mf.transform.Find(FarTag).GetComponent<MeshFilter>();
        string path=WorksDir+"/"+label+".asset";
        var cuts=new List<VoidSpace>();
        foreach(var p in new[]{SB(0,12),SB(53,42,-11)})
            cuts.Add(new VoidSpace(p+Y*.002f-Z*.25f,p+Y*.002f+Z*.25f,1.77f,0,1.43f));
        // Cut the same end rails in both LODs. Only the original filter has a physics mesh.
        BoreBatch(mf,AssetDatabase.LoadAssetAtPath<Mesh>(FarDir+"/"+AssetDatabase.AssetPathToGUID(path)+".asset"),cuts,"Pans distant openings");
        far.sharedMesh=mf.sharedMesh;
        BoreBatch(mf,AssetDatabase.LoadAssetAtPath<Mesh>(path),cuts,"Pans walk openings");
        foreach(string title in new[]{label,"Mist sails and downpipes","Head sluice"}){
            var t=GameObject.Find(Branch+"/"+title).transform;
            foreach(var r in t.GetComponentsInChildren<MeshRenderer>(true))r.sharedMaterial=PanMat(title==label?6:title=="Head sluice"?1:7);
        }
        routes.Add(("From Upper Works",new[]{Salt(461,1480),Salt(486,1480),Salt(517,1480),Salt(527,1480),Salt(566,1480),Salt(579,1480),Salt(618,1480),Salt(630.6f,1480)}));
        routes.Add(("Pink ponds",new[]{Salt(572,1508),Salt(572,1480),SB(0,12),SB(0,5)}));
        routes.Add(("First ponds",new[]{Salt(522,1451),Salt(522,1531)}));
        routes.Add(("Last ponds",new[]{Salt(625,1454),Salt(625,1478),Salt(625,1480),Salt(627.61f,1485),Salt(627.61f,1498),Salt(625,1513)}));
        routes.Add(("Sun compass",new[]{Salt(625,1480),Salt(625,1490.98f),Salt(623.46f,1491.64f)}));
        SaltBridge("Sluice return",3.28f,SB(8.94f,-4),SB(14,-4),SB(26,-4,-1.16f),SB(39,-2,-4.4f),
            SB(49,5,-6.94f),SB(53,17,-9.11f),SB(53,32,-11),SB(53,42.06f,-11));
        routes.Add(("Under the white sail",new[]{SB(53,38,-11),SB(53,46,-11),SB(53,66,-11)}));
        SaltBridge("From the pink shelf",3.28f,SB(0,12.04f),SB(0,7.96f));
        // The front lip and rear lip carry the vat. Leave open air between the planks and its side walls.
        void Deck(float x1,float x2,float z1,float z2){
            Block(SB((x1+x2)*.5f,(z1+z2)*.5f,-.169f),x2-x1,.338f,z2-z1,tarSalt);
        }
        Deck(-9,9,-8,.5f);Deck(-9,9,3,8);Deck(-9,1.88f,.5f,3);Deck(4.32f,9,.5f,3);
        Rail(SB(-8.91f,-8),SB(-8.91f,8));
        Rail(SB(8.91f,-8),SB(8.91f,-5.66f));Rail(SB(8.91f,-2.34f),SB(8.91f,8));
        foreach(int s in sides){
            Rail(SB(8.91f*s,7.91f),SB(1.69f*s,7.91f));
            Rail(SB(8.91f*s,-7.91f),SB(-1+1.51f*s,-7.91f));
        }
        foreach(float x in new[]{-8,-4,0,5.78f,8})Beam(SB(x,-8,-.555f),SB(x,8,-.555f),.39f,.48f,wood);
        foreach(float z in new[]{-7.5f,6.83f})Beam(SB(-9,z,-.81f),SB(9,z,-.81f),.37f,.81f,marine);
        PanPart("Staging",0,true);
        for(int j=0;j<64;j++){
            float z=-8+.25f*(j+.5f);
            void Boards(float a,float b){
                int count=CeilToInt((b-a)/6.68f);
                for(int k=0;k<count;k++){
                    float x=Lerp(a,b,(k+.5f)/count),width=(b-a)/count;
                    var col=Color.Lerp(wood,dryOak,Flake(.16f,.91f));
                    Block(SB(x,z),width-.012f,Flake(.017f,.032f),.239f,col);
                    foreach(int s in sides){
                        var p=SB(x+s*(width*.5f-.089f),z);
                        Bar(p,p+Y*.017f,.016f,gun,5);
                    }
                }
            }
            if(z>.5f&&z<3){Boards(-9,1.88f);Boards(4.32f,9);}else Boards(-9,9);
        }
        PanPart("Floor strips",0);
        SaltUnderside();
    }
    void SaltBridge(string title,float width,params Vector3[] points){
        Vector3[] walk=Curve(points);
        Vector3 Edge(int j,int s)=>walk[j]+Vector3.Cross(Y,walk[Min(j+1,walk.Length-1)]-walk[Max(j-1,0)]).normalized*s*width*.5f;
        Vector3[] Profile(int i)=>new[]{Edge(i,-1)-Y*.38f,Edge(i,1)-Y*.38f,Edge(i,1),Edge(i,-1)};
        for(int j=1;j<walk.Length;j++){
            Join(Profile(j-1),Profile(j),wood,new[]{iron,wood,dryOak,wood});
            foreach(int s in sides){
                var a=Edge(j-1,s);var b=Edge(j,s);
                Beam(a-Y*.48f,b-Y*.48f,.23f,.43f,slipBlue);
                Rail(a,b);
                if(s==1)Bar(a-Y*.31f+Vector3.Cross(Y,(b-a).normalized)*.24f,b-Y*.31f+Vector3.Cross(Y,(b-a).normalized)*.24f,.172f,copper,10);
            }
        }
        Cap(Profile(0),wood,false);Cap(Profile(walk.Length-1),wood,true);
        PanPart(title,0,true);routes.Add((title,walk));
        for(int i=1;i<walk.Length;i++)for(int j=0;j<6;j++){
            Vector3 Pt(int s,float a)=>Vector3.Lerp(Edge(i-1,s),Edge(i,s),a)+Y*.014f;
            Face(Pt(1,j/6f),Pt(-1,j/6f),Pt(-1,(j+.955f)/6),Pt(1,(j+.955f)/6),Color.Lerp(wood,strawWr,Flake(.18f,.74f)));
        }
        PanPart(title+" boards",0);
    }
    void SaltUnderside(){
        // A screened flight to the sight glass. The landings leave the corners open.
        const float low=-2.83f;
        Vector3 B(float x,float z)=>SB(x,z,low);
        Block(SB(-1,-11.1f,-.18f),3,.36f,6.26f,wood);
        Rail(SB(-2.47f,-8),SB(-2.47f,-14.16f));Rail(SB(.47f,-8),SB(.47f,-11.3f));
        Rail(SB(-2.47f,-14.16f),SB(.5f,-14.16f));
        Block(B(12.5f,-11.1f)-Y*.21f,3,.42f,6.27f,wood);
        Rail(B(13.94f,-14.16f),B(13.94f,-8));Rail(B(11,-14.16f),B(13.94f,-14.16f));
        Rail(B(11.04f,-8),B(11.04f,-11.29f));
        Block(B(12.5f,-5.9f)-Y*.21f,3,.42f,4.27f,wood);
        Rail(B(13.94f,-8),B(13.94f,-3.79f));Rail(B(11.04f,-8),B(11.04f,-4.5f));
        Block(B(7.5f,-2.04f)-Y*.21f,13,.42f,4.98f,wood);
        Rail(B(1.06f,-4.49f),B(11.07f,-4.49f));Rail(B(13.94f,-4.5f),B(13.94f,.41f));
        Rail(B(1.06f,.41f),B(1.06f,-4.5f));Rail(B(1.06f,.41f),B(1.85f,.41f));Rail(B(4.35f,.41f),B(13.94f,.41f));
        foreach(float x in new[]{1.85f,4.35f})Bar(B(x,.41f),SB(x,.41f,-.126f),.074f,bronze,9);
        // A low guard below the glass and a stop across its bottom seal.
        Block(B(3.1f,.41f)+Y*.65f,2.48f,1.3f,.14f,slipBlue);
        PanPart("Drip gallery",0,true);
        SaltBridge("Drain stair",2.85f,SB(.46f,-12.72f),B(11.04f,-12.72f));
        routes.Add(("After hours",new[]{SB(-1,-5),SB(-1,-12.72f),SB(.46f,-12.72f),B(11.04f,-12.72f),B(12.5f,-12.72f),B(12.5f,-2),B(3.1f,-2),BelowGlass,B(3.1f,-.24f)}));
        routes.Add(("Under the rail",new[]{B(3.1f,-2),B(8.5f,-2),B(11,.0f),B(12.51f,-1.25f)}));
        foreach(float x in new[]{-2.37f,13.88f})foreach(float z in new[]{-8,-14.08f}){
            Beam(B(x,z)-Y*.46f,SB(x,z,.56f),.198f,.195f,gun);
            var top=SB(x,z,.44f);
            Beam(top,SB(Clamp(x,-8.9f,8.9f),-7.7f,-.49f),.236f,.216f,ox);
        }
        foreach(float y in new[]{-.69f,-3.41f})Beam(SB(-2.45f,-14.11f,y),SB(14,-14.11f,y),.18f,.23f,slipBlue);
        foreach(float x in new[]{1.1f,7.88f,13.93f}){
            Beam(B(x,-4.51f)-Y*.44f,B(x,.5f)-Y*.44f,.24f,.31f,gun);
            foreach(float z in new[]{-4.5f,.42f})
                Bar(B(x,z)-Y*.61f,SB(Min(8.8f,x),z,-.18f),.059f,bronze);
        }
        PanPart("Suspension irons",1);
    }
 }
}
