using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Nightjar {
 public static class BelowWorks {
    public static void Apply()=>Keelhouse.BuildBelowWorks();
    // Bake the nearest cuff or siphon lip into the unused two components
    // of the bronze UV. Strength decays in metres, including down the line.
    // 21 is the ordinary bronze finish (1) plus the wet-trade flag (20).
    public static void ReflectLamps(Mesh m){
        var v=m.vertices;
        var t=new System.Collections.Generic.List<Vector4>();
        m.GetUVs(3,t);
        if(t.Count!=v.Length || t.Exists(u=>u.w!=6f&&u.w!=1f&&u.w!=21f))
            throw new Exception("Unexpected diver surface "+m.name);
        var lights=new System.Collections.Generic.List<Vector3>();
        for(int i=0;i<t.Count;i++){
            if(t[i].w!=6f)continue;
            var p=v[i];
            if(!lights.Exists(a=>(p-a).sqrMagnitude<.035f))lights.Add(p);
        }
        if(lights.Count==0)throw new Exception("No lamp geometry on "+m.name);
        var normals=m.normals;
        for(int i=0;i<t.Count;i++){
            if(t[i].w==6f)continue;
            float nearest=25f;
            var ray=Vector3.zero;
            foreach(var l in lights){
                var a=l-v[i];
                if(a.sqrMagnitude>=nearest)continue;
                nearest=a.sqrMagnitude;ray=a;
            }
            float facing=Mathf.Abs(Vector3.Dot(ray,normals[i]))/Mathf.Sqrt(.01f+nearest);
            float irradiance=(.33f+.67f*facing)*Mathf.Clamp01(1-nearest/25f)/(.7f+nearest);
            t[i]=new Vector4(0,irradiance,0,21);
        }
        m.SetUVs(3,t);
        EditorUtility.SetDirty(m);
    }


 }
 internal sealed partial class Keelhouse {
    // Surveyed bed elevation and working collar elevation. Leave the ramps,
    // the sounding stool and Salt Harp's existing descent entirely alone.
    static readonly (string name,int x,int z,float bed,float collar)[] belowSites={
        ("Tow splice",303,-3417,-91.67f,-16),
        ("Storm witness",1175,-3695,-92.30f,-34),
        ("Pearl catch",991,-1472,-92.08f,-8),
        ("Blue comb",2068,-784,-92.12f,-24),
        ("Silt mouths",710,-617,-92.05f,-46),
        ("Ear of the pool",98,-17,-28.84f,-12),
        ("Spat cradle",83,665,-80.46f,-14),
        ("Rain balance",638,1483,-91.90f,-28),
        ("Turning nursery",1492,2896,-92.06f,-38),
        ("Shoal mould",583,3294,-27.89f,-18),
        ("Salt organ",540,3925,-91.95f,-60)
    };
    internal static void BuildBelowWorks(){
        const string label="Eleven wet trades";
        var scene=SceneManager.GetActiveScene();
        var source=GameObject.Find("Wash Thinning boards");
        if(EditorApplication.isPlayingOrWillChangePlaymode||!source||SceneManager.sceneCount!=1||scene.path!=SceneFile)
            throw new Exception("Open Keelhouse alone in Edit mode");
        var mat=source.GetComponent<MeshRenderer>().sharedMaterial;
        if(!mat||mat.shader.name!="Nightjar/Second Wash"||ShaderUtil.ShaderHasError(mat.shader))
            throw new Exception("Check the wash lamp shader");
        var old=GameObject.Find("/"+label);
        if(old)UnityEngine.Object.DestroyImmediate(old);
        var k=new Keelhouse{root=new GameObject(label).transform,srCoat=mat};
        for(int i=0;i<belowSites.Length;i++)k.BelowStation(i);
        Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(scene);
    }

    // A bright rim belongs to an organism or to a glass bead on the rope.
    // Always close out the preceding material before applying emission.
    void BelowLamp(Vector3 a,Vector3 b,float r,bool warm=false){
        WetTag(1);
        Bar(a,b,r,warm?H("FFBB55"):H("CCFFF1"),7);
        WetTag(6);
    }
    static Vector3 BelowRad(float angle)=>X*Cos(angle)+Z*Sin(angle);
    void BelowSeed(Vector3 p,Vector3 axis,float r,Color c,int n=7){
        var d=axis*.5f;
        Drum(p-d,p-d*.23f,.19f*r,r,c,n);
        Drum(p-d*.231f,p+d*.24f,r,r*.98f,c,n,false);
        Drum(p+d*.235f,p+d,.98f*r,r*.09f,c,n);
    }
    // Folded, tapering blades. The edge curls back along the current.
    void BelowBlade(Vector3 foot,Vector3 reach,Vector3 span,Vector3 bow,Color c,int count=6){
        var ridge=Vector3.Cross(span,reach).normalized;
        Vector3 Left(float t,int s)=>foot+reach*t+bow*Sin(t*PI)+
            span*(s*(.028f+.972f*Sin(t*PI)))+ridge*(s*.16f*Sin(t*PI*2));
        Vector3 Keel(float t)=>Left(t,0)+ridge*(.015f+.31f*span.magnitude*Sin(PI*t));
        for(int i=0;i<count;i++){
            float a=i/(float)count,b=(i+1f)/count;
            foreach(int s in sides)
                Face(Keel(a),Left(a,s),Left(b,s),Keel(b),Color.Lerp(c,pearl,.47f*b+(s+1)*.105f));
        }
        BelowLamp(Keel(.84f),Keel(1),.023f);
    }
    void BelowStation(int id){
        var s=belowSites[id];
        var o=P(s.x,0,s.z);
        var down=o+s.bed*Y;
        var work=o+s.collar*Y;
        // Pile below the shelf, mushroom weight, taut lead and submerged cork.
        Drum(down-Y*2,down+Y*.64f,1.42f,.89f,slate,12);
        Bar(down+Y*.56f,down+Y*.83f,.97f,copper,12);
        Drum(down+Y*.8f,down+Y*1.44f,.78f,.25f,deep,10);
        Bar(down+Y*1.39f,o-Y*2,.068f,srCloth);
        BelowSeed(o-Y*2.34f,Y*1.77f,.87f,tide,12);
        Bar(o-Y*2.53f,o-Y*2.12f,.895f,srRed,12);
        BelowLamp(o-Y*2.46f,o-Y*2.35f,.907f,true);
        BelowLamp(o-Y*2.29f,o-Y*2.18f,.907f);
        Bar(o-Y*1.56f,o-Y*1.29f,.175f,srGold);
        // The pair of horn handles always points to the return stair.
        var towards=belowShore[id]-o;towards.y=0;towards.Normalize();
        var side=Vector3.Cross(Y,towards);
        var point=o-Y*2.3f+towards*1.74f;
        foreach(int j in sides){
            var a=o-Y*2.31f+towards*.32f+side*j*.76f;
            Bar(a,point,.057f,ochre);
            BelowLamp(Vector3.Lerp(a,point,.56f),point,.062f,true);
        }
        // Ten metres per cuff. A wide tally replaces five short ones.
        for(int k=1;k*10<-s.bed-2;k++){
            var p=o-Y*(k*10+.608f);
            Bar(p-Y*.46f,p+Y*.46f,.138f,srTeal);
            BelowLamp(p+Y*.26f,p+Y*.42f,.167f);
            for(int j=0;j<k%5;j++){
                var d=p-Y*(.108f*j);
                Bar(d,d+Y*.046f,.157f,srCloth);
            }
            if(k>=5)BelowLamp(p+Y*.083f,p+Y*.216f,.163f,true);
        }
        // A removable bronze collar supports each different local trade.
        Bar(work-Y*.98f,work+Y*.98f,.239f,slate,10);
        foreach(int j in sides){
            var rim=work+j*.84f*Y;
            Bar(rim-Y*.148f,rim+Y*.148f,.284f,bronze,10);
            BelowLamp(rim-Y*.044f,rim+Y*.044f,.295f,true);
        }
        BelowTrade(work,id);
        // Juveniles set only on the sheltered shoulder of the deadweight.
        // Large hollow filter tubes, each with a separate inner throat.
        for(int i=0;i<9;i++){
            float a=i*.48f+id;
            var d=BelowRad(a);
            var foot=down+Y*.73f+d*(.56f+.15f*Sin(i*13));
            var tip=foot+Y*(1.32f+.78f*Sin(1.7f*i+id))+d*(.52f+.36f*Cos(i*5));
            var axis=(tip-foot).normalized;
            float r=.11f+.088f*Abs(Sin(i*13+id));
            Drum(foot,tip,r*.35f,r,Color.Lerp(tide,srRed,i/9f),7,false);
            Drum(tip,tip-axis*.48f,r*.93f,r*.24f,deep,7,false);
            WetTag(1);
            Drum(tip-axis*.057f,tip,r*1.08f,r*1.13f,H("FFE697"),7,false);
            WetTag(6);
        }
        BelowLamp(down+Y*1.42f,down+Y*1.58f,.237f,true);
        foreach(var v in verts){
            var d=v-o;
            if(d.y>-.98f||Abs(d.x)>5.8f||Abs(d.z)>5.8f||float.IsNaN(d.sqrMagnitude))
                throw new Exception("Check surveyed limits at "+s.name+" "+d);
        }
        SrPart("Divers "+s.name,1,true);
        var filter=root.Find("Wash Divers "+s.name).GetComponent<MeshFilter>();
        BelowWorks.ReflectLamps(filter.sharedMesh);
        filter.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    static readonly Vector3[] belowShore={
        P(293,0,-3405),P(1165.5f,0,-3683),P(993,0,-1443),P(2057.8f,0,-796),
        P(700,0,-605),P(86,0,-17),P(71,0,677),P(636.5f,0,1465),
        P(1504,0,2886),P(575,0,3278),P(530,0,3913)
    };
    void BelowTrade(Vector3 p,int id){
        switch(id){
        case 0: // A retired tow eye and its three open strands. The weed settles on the splice.
            Eyelet(p+Y*2.11f,2.25f,.36f,.49f,srRust,36);
            for(int j=0;j<3;j++){
                Vector3 Lay(float t)=>p-Y*t*4.78f+BelowRad(t*(9-3*t)+j*2*PI/3)*(.31f+t*t*1.71f);
                for(int i=0;i<12;i++)Bar(Lay(i/12f),Lay((i+1)/12f),.145f,srPine,6);
                var end=Lay(1);
                BelowLamp(end,end-Y*.23f,.159f,true);
                BelowBlade(end,Y*.98f+Z*.45f,X*.19f,Z*.29f,pearl);
            }
            foreach(int j in sides)BelowLamp(p+Z*(2.11f*j)+Y*2.11f-X*.27f,p+Z*(2.11f*j)+Y*2.11f+X*.27f,.121f);
            break;
        case 1: // Cape gauge. Open-ended witness bells lined up over a common manifold.
            Bar(p-X*4.39f,p+X*4.39f,.19f,bronze,10);
            for(int i=-3;i<=3;i++){
                var a=p+X*(i*1.32f);
                float h=.85f+(i+3)*.58f;
                var b=a-Y*h;
                Bar(a,b+Y*.33f,.081f,srCloth);
                Drum(b+Y*.83f,b,.18f,.63f,copper,12,false);
                Drum(b,b+Y*.68f,.57f,.14f,deep,12,false);
                BelowLamp(b-Y*.24f,b+Y*.51f,.081f,true);
                BelowSeed(a+Y*.52f,Y*1.25f,.324f,pearl);
            }
            break;
        case 2: // Wash. Loose white branches caught on a bowed gathering rake.
            for(int j=-4;j<=4;j++){
                var a=p+X*j*.97f+Z*(j*j*.14f);
                if(j>-4)Bar(a,p+X*(j-1)*.97f+Z*((j-1)*(j-1)*.14f),.133f,srDark);
                var b=a+Y*(2.28f+.75f*Cos(j*3))+Z*1.16f;
                Drum(a,b,.114f,.058f,cream,7);
                BelowLamp(b,b+Y*.13f,.083f);
                for(int k=1;k<=3;k++){
                    var d=Vector3.Lerp(a,b,k*.24f);
                    var f=X*.42f*(k%2==0?-1:1)+Y*.47f;
                    BelowSeed(d+.38f*f,f,.146f,salt);
                }
            }
            break;
        case 3: // Lido blue. A ribbon garden cropped down the middle, long outer leaves intact.
            Bar(p-X*4,p+X*4,.17f,srTeal);
            for(int j=-7;j<=7;j++){
                var a=p+X*(j*.55f);
                var reach=Y*(1.54f+.51f*Abs(j))+Z*(1.48f+Sin(j));
                BelowBlade(a,reach,X*.29f,Z*(.74f+.2f*Sin(j)),H("3F94D0"),10);
                BelowBlade(a,Z*.88f-Y*(1.2f+.83f*Cos(j)),X*.24f,-Z*.54f,srTeal);
            }
            break;
        case 4: // First Soil. Sediment traps, broad upturned mouths and removable clay pots.
            for(int i=0;i<5;i++){
                var d=BelowRad(i*PI*.4f);
                var a=p+d*3+Y*(.6f*Sin(i*3.8f));
                Bar(p,a,.153f,bronze);
                var b=a+Y*1.6f;
                Drum(a,b,.31f,1.5f,srRust,14,false);
                Drum(b,a+Y*.13f,1.457f,.27f,srDark,14,false);
                BelowSeed(a-Y*.72f,Y*1.63f,.59f,srRed,10);
                Bar(a-Y*.25f,a+Y*.12f,.344f,bronze);
                BelowLamp(a-Y*.21f,a-Y*.13f,.356f,true);
                for(int j=0;j<3;j++)
                    BelowBlade(b+BelowRad(j+i)*1.44f,Y*.61f+d*.21f,Vector3.Cross(d,Y)*.12f,d*.21f,tide);
            }
            break;
        case 5: // A calcified ear. Its spiral chambers carry a brood of pinpoints.
            Vector3 Curl(float t)=>p+(X*Cos(t)+Y*Sin(t))*(.18f+t*.285f)+Z*t*.089f;
            for(int i=0;i<48;i++){
                float t=i*.34f;
                var a=Curl(t);var b=Curl(t+.34f);
                var axis=(b-a).normalized;
                float r=.145f+.038f*t;
                Drum(a-axis*.056f,b+axis*.056f,r,r+.027f,i%3==0?bone:cream,8);
                if(i%2==0)BelowLamp(a-Z*(r*.79f),a-Z*(r+.099f),.059f);
            }
            break;
        case 6: // Spat. Split shell halves attached to strings at graduated intervals.
            Bar(p-X*3.79f,p+X*3.79f,.124f,srTeal);
            for(int j=-3;j<=3;j++){
                var top=p+X*(j*1.14f);
                int n=5-Abs(j);
                Bar(top,top-Y*(n*.92f),.044f,srCloth,6);
                for(int k=1;k<=n;k++){
                    var a=top-Y*(k*.92f);
                    foreach(int m in sides)BelowBlade(a,Y*.85f+Z*(.36f*m),X*.4f,Z*(.13f*m),cream,4);
                    BelowLamp(a,a+Y*.23f,.107f,true);
                }
            }
            break;
        case 7: // Rain. Baskets balance two different masses of porous reef.
            foreach(int j in sides){
                var a=p+(X*3.18f+Y*.82f)*j;
                Bar(p,a,.157f,copper);
                var b=a-Y*3;
                Drum(b-Y*.37f,b,.87f,1.65f,bronze,12);
                for(int k=0;k<6;k++){
                    var d=BelowRad(k*PI/3);
                    Bar(a,b+d*1.61f,.043f,srCloth,6);
                    var q=b+d*.84f;
                    var t=Y*(1.12f+.34f*Sin(k*4)+.35f*j);
                    BelowSeed(q+t*.41f,t,.41f,j>0?tide:cream);
                    BelowLamp(q+t*.77f,q+t*.95f,.095f);
                }
            }
            break;
        case 8: // Helix. A climbing succession of small polyp fans.
            for(int i=0;i<18;i++){
                float angle=i*.84f;
                var d=BelowRad(angle);
                var a=p+Y*(i*.48f-4.1f);
                var b=a+d*(1.6f+.63f*Sin(i*.21f));
                Bar(a,b,.078f,srGold,6);
                foreach(int j in new[]{-1,0,1}){
                    var r=BelowRad(angle+.43f*j);
                    BelowBlade(b,r*2.5f+Y*.68f,Vector3.Cross(Y,r)*.52f,-Y*.3f,j==0?srRed:pearl,5);
                }
            }
            break;
        case 9: // Forewater. A negative impression of the shoal under the depth gauge.
            for(int i=-5;i<=5;i++){
                var a=p+X*(i*.86f);
                if(i>-5)Bar(a-X*.86f,a,.177f,srPine);
                var b=a+Y*(2.61f+1.28f*Sin(i*.94f)+.52f*Cos(i*2));
                Drum(a,b,.246f,.072f,cream,7);
                BelowLamp(b,b+Y*.14f,.091f);
                for(int j=1;j<=3;j++){
                    var c=Vector3.Lerp(a,b,j*.205f);
                    BelowBlade(c,Y*.42f-Z*(j*.31f),X*.254f,Y*.15f,srRust,4);
                }
            }
            break;
        case 10: // Salt Harp. The tuned pipe profile reappears in a colony of inverted siphons.
            for(int j=-4;j<=4;j++){
                var a=p+X*(j*1.08f)+Z*(j*j*.115f);
                if(j>-4)Bar(a,p+X*((j-1)*1.08f)+Z*((j-1)*(j-1)*.115f),.156f,srTeal);
                var b=a-Y*(1.3f+3.72f*Pow(.81f,Abs(j)));
                Drum(a,b,.18f,.48f,pearl,10,false);
                Drum(b,b+Y*.8f,.44f,.26f,deep,10,false);
                BelowSeed(a+Y*.65f,Y*1.61f,.29f,srRed);
                for(int i=0;i<6;i++){
                    var q=b+BelowRad(i*PI/3)*.451f;
                    BelowLamp(q+Y*.09f,q-Y*(.27f+.1f*Sin(i+j)),.04f);
                }
            }
            break;
        }
    }
 }
}
