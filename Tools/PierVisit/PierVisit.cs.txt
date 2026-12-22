using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
namespace Nightjar {
 public static class PierVisit {
    public static void Apply()=>Keelhouse.FitPierVisit();
 }
 internal sealed partial class Keelhouse {
    // BEGIN bearings
    static readonly (string title,Vector3 origin,Vector3 outward)[] pierBearings={
        ("Bow",P(2055.7819f,1.3600f,-799.6844f),P(-1.000000f,0,0.000000f)),
        ("Gauge",P(1166.9599f,1.3600f,-3680.2300f),P(1.000000f,0,0.000000f)),
        ("Lace 0",P(-113.6203f,1.3600f,155.9821f),P(1.000000f,0,0.000000f)),
        ("Lace 1",P(-52.6108f,1.3600f,371.0179f),P(-1.000000f,0,0.000000f)),
        ("Lark",P(294.7000f,1.3600f,-3400.6830f),P(1.000000f,0,0.000000f)),
        ("Molt wade",P(143.0800f,1.3600f,345.2823f),P(-1.000000f,0,0.000000f)),
        ("North fan",P(528.1200f,1.3600f,3908.1248f),P(-1.000000f,0,0.000000f)),
        ("Raft return",P(1032.7800f,1.3600f,-1433.8800f),P(0.000000f,0,-1.000000f)),
        ("Rain fan",P(634.6200f,1.3600f,1459.8488f),P(-1.000000f,0,0.000000f)),
        ("Sounding",P(573.1500f,1.3600f,3273.9883f),P(-1.000000f,0,0.000000f)),
        ("South shore",P(87.5800f,1.3600f,-14.9875f),P(1.000000f,0,0.000000f)),
        ("Spat",P(72.6500f,1.3600f,680.5018f),P(1.000000f,0,0.000000f)),
        ("Turn",P(1507.5319f,1.3600f,2884.3400f),P(0.000000f,0,-1.000000f)),
        ("Sheaves",P(578.7720f,12.9420f,917.8950f),P(-1.000000f,0,0.000000f)),
        ("The comb",P(826.3740f,12.9420f,914.1490f),P(1.000000f,0,0.000000f)),
        ("Sun lines",P(565.2090f,8.2220f,1148.4690f),P(-1.000000f,0,0.000000f)),
        ("The reel",P(787.0060f,8.2220f,1141.8590f),P(1.000000f,0,0.000000f)),
        ("The dip",P(597.2990f,5.7920f,1239.6290f),P(-1.000000f,0,0.000000f)),
        ("The lamp room",P(807.4280f,5.7920f,1248.5050f),P(1.000000f,0,0.000000f)),
        ("Russet channel",P(-101.4929f,2.6100f,54.1082f),P(-0.690858f,0,0.722991f)),
        ("The low fork",P(-78.6211f,2.1400f,-26.7698f),P(0.822897f,0,0.568191f)),
        ("Outer carpet",P(-236.6902f,2.9200f,-16.7465f),P(0.390426f,0,-0.920634f)),
        ("Freshwater",P(-166.0195f,6.7700f,-177.2334f),P(-0.652940f,0,0.757410f)),
        ("Wet feet",P(-33.6522f,2.1300f,-168.8032f),P(0.630406f,0,-0.776265f)),
        ("The listening path",P(-138.2366f,2.8600f,-209.1402f),P(0.329045f,0,0.944314f)),
        ("Under the sill",P(-192.4236f,1.3700f,-248.6218f),P(0.998700f,0,-0.050978f)),
        ("High lip",P(508.3700f,3.0400f,1712.0000f),P(-1.000000f,0,0.000000f)),
        ("Cutwater",P(502.9700f,2.1300f,1844.0000f),P(-1.000000f,0,0.000000f)),
        ("Outfall",P(408.7700f,1.6500f,2240.0000f),P(-1.000000f,0,0.000000f)),
        ("Low water",P(334.1100f,1.4200f,1712.0000f),P(-1.000000f,0,0.000000f)),
        ("Return shoal",P(366.2700f,2.5000f,1976.0000f),P(-1.000000f,0,0.000000f)),
    };
    // END bearings
    internal static void FitPierVisit(){
        var scene=SceneManager.GetActiveScene();
        var wash=GameObject.Find("Wash Thinning boards");
        if(!wash||scene.path!=SceneFile||SceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode)
            throw new Exception("Saved Keelhouse in Edit mode required");
        const string label="Work over water";
        var old=GameObject.Find("/"+label);
        if(old)UnityEngine.Object.DestroyImmediate(old);
        var k=new Keelhouse{root=new GameObject(label).transform,srCoat=wash.GetComponent<MeshRenderer>().sharedMaterial};
        for(int i=0;i<pierBearings.Length;i++)k.PierFitting(i);
        Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(scene);
    }
    void PierFitting(int i){
        var row=pierBearings[i];
        var a=row.origin;
        var d=row.outward.normalized;
        var t=Vector3.Cross(d,Y);
        bool stair=i<13,wick=i>=13&&i<19,gill=i>=26;
        float run=gill?1.35f:wick?1.13f:.88f;
        var p=a+d*run;
        // Stair instruments clamp to the lamp side. Leave the opposite hook,
        // rescue ring, gauge face and full width between the rails unobstructed.
        if(gill){
            Drum(a-Y*1.36f,a+Y*.47f,.185f,.124f,srTeal);
            Bar(a+Y*.43f,a+Y*.55f,.158f,bronze,10);
            Drum(a-Y*.81f,a-Y*.63f,.338f,.274f,srDark,9);
        }
        float r=stair?.204f:gill?.173f:.094f;
        Bar(a-Y*.16f,a+Y*.116f,r,bronze,10);
        Bar(a+Y*.044f,a+Y*.086f,r+.009f,srGold,10);
        if(i%3==0){
            Beam(a,a+d*(run+.12f),.127f,.105f,srPine);
            Beam(a-Y*.12f,p-d*.13f-Y*.036f,.066f,.078f,srDark);
        }else if(i%3==1){
            foreach(int s in sides)Bar(a+t*s*.057f,p+t*s*.122f,.041f,srTeal,6);
            Bar(p-t*.162f,p+t*.162f,.055f,bronze);
        }else{
            var knee=a+d*.36f+Y*.18f;
            Bar(a,knee,.063f,slate);Bar(knee,p,.061f,slate);
            Bar(a-Y*.133f,p-Y*.019f,.033f,copper);
        }
        // Two sizes of rivet are also visible from underneath.
        Bar(p-Y*.095f,p+Y*.094f,.072f,bronze);
        Bar(p+Y*.072f,p+Y*.105f,.083f,gilt);
        Color fibre=H("E6C180"),red=H("D14C29"),blue=H("326786");
        void Rod(Vector3 u,Vector3 v,float radius,Color c)=>Bar(u,v,radius,c,7);
        void Hoop(Vector3 q,float radius,float section,Color c,bool horizontal=false){
            Vector3 At(int j)=>q+radius*(t*Cos(j*PI/9)+(horizontal?d:Y)*Sin(j*PI/9));
            for(int j=0;j<18;j++)Rod(At(j),At(j+1),section,j%6==0?srCloth:c);
        }
        void Bobbin(Vector3 q,Vector3 f,float half,float width,Color c){
            Rod(q-f*half,q+f*half,width,c);
            foreach(int s in sides){
                var h=q+f*s*half;
                Rod(h-f*.024f,h+f*.024f,width*1.28f,srPine);
                Rod(h-f*.037f,h+f*.037f,width*.38f,gilt);
            }
            for(int j=-2;j<=2;j++){
                var at=q+f*(half*.314f*j);
                Rod(at,at+f*.017f,width+.007f,srCloth);
            }
        }
        void Bell(Vector3 q,float w,float h,Color c){
            Drum(q,q-Y*h,.041f,w,c,12,false);
            Drum(q-Y*h,q-Y*.029f,w-.012f,.031f,srDark,12,false);
            Rod(q,q-Y*(h+.046f),.018f,bronze);
            BelowSeed(q-Y*(h+.031f),Y*.102f,.043f,srGold);
        }
        void Teeth(int n,float width,float height,Color c,bool up=false){
            Rod(p-t*width,p+t*width,.045f,srDark);
            for(int j=0;j<n;j++){
                var q=p+t*width*(2f*j/(n-1)-1);
                var h=Y*(up?1:-1)*height*(1-.27f*Sin(i+j*1.4f));
                Drum(q,q+h,.024f,.012f,c,6);
                Rod(q+h,q+h*.87f,.029f,j%2==0?srGold:srCloth);
            }
        }
        void Cradle(Vector3 q,float w,float height,Color c){
            Rod(q-Y*.09f,q,.72f*w,srDark);
            Hoop(q+Y*height,w,.021f,c,true);
            for(int j=0;j<12;j++){
                var u=BelowRad(PI*j/6)*w;
                Rod(q+u*.68f,q+u+Y*height,.016f,c);
                if(j%4==0)Rod(q+u+Y*height,p,.013f,fibre);
            }
        }
        void Fan(Vector3 o,int n,float len,Color col){
            for(int j=0;j<n;j++){
                float angle=1.48f*(j/(n-1f)-.5f);
                var h=Y*Cos(angle)+t*Sin(angle);
                BelowBlade(o,h*len,(t*Cos(angle)-Y*Sin(angle))*.057f,d*(.11f*Cos(j*3)),col,5);
            }
        }
        void Shells(Vector3 top,int count){
            Rod(top,top-Y*(count*.212f),.013f,fibre);
            for(int j=1;j<=count;j++){
                var z=top-Y*(j*.212f);
                foreach(int s in sides)BelowSeed(z+Y*.104f+d*(s*.044f),Y*.216f+d*(s*.079f),.067f,s==1?cream:pearl);
            }
        }
        var hook=p-Y*.44f;
        switch(i){
        case 0: Fan(p,7,.54f,blue);Rod(p,p-Y*.53f,.024f,srTeal);BelowSeed(hook,Y*.27f,.12f,blue);break;
        case 1: Bell(p,.286f,.51f,copper);Hoop(p-Y*.5f,.29f,.019f,bronze,true);break;
        case 2: Bobbin(p,t,.32f,.162f,srRed);Rod(p+d*.16f,hook+d*.16f,.017f,srCloth);Bell(hook+d*.16f,.068f,.1f,slate);break;
        case 3: Teeth(13,.47f,.42f,bronze);Rod(p-Y*.23f-t*.49f,p-Y*.23f+t*.49f,.027f,srTeal);Rod(p,p+Y*.14f,.042f,bronze);Bobbin(p+Y*.14f,Y,.12f,.117f,blue);break;
        case 4:
            Hoop(p-Y*.28f,.285f,.053f,srRust);
            for(int j=-1;j<=1;j++)Rod(p-Y*.56f,p-Y*.99f+t*(j*.156f),.032f,fibre);
            break;
        case 5: Cradle(p-Y*.64f,.324f,.26f,srPine);Fan(p-Y*.64f,5,.41f,cream);break;
        case 6: Teeth(9,.48f,.75f,pearl);Hoop(p,.25f,.023f,red);break;
        case 7: Teeth(7,.42f,.48f,srCloth,true);Shells(p,4);break;
        case 8:
            Rod(p-t*.53f-Y*.144f,p+t*.53f+Y*.144f,.032f,srGold);
            foreach(int s in sides){
                var u=p+s*(t*.5f+Y*.136f);
                Rod(u,u-Y*.54f,.016f,fibre);Rod(u-Y*.549f,u-Y*.538f,.105f,srDark);
                Drum(u-Y*.54f,u-Y*.41f,.096f,.19f,s>0?srRed:blue,10,false);
            }
            break;
        case 9: Teeth(11,.52f,.66f,srCloth);Rod(p-t*.56f-Y*.29f,p+t*.56f-Y*.29f,.034f,srRed);break;
        case 10:
            Vector3 Arc(float f)=>p+(.272f-.018f*f)*(t*Sin(f)+Y*Cos(f))-Y*.27f;
            for(int j=0;j<28;j++)Rod(Arc(j*.49f),Arc((j+1)*.49f),.028f,cream);
            break;
        case 11: Rod(p-t*.39f,p+t*.39f,.039f,srTeal);for(int j=-1;j<=1;j++)Shells(p+t*j*.32f,4-Abs(j));break;
        case 12:
            Rod(p,p-Y*.99f,.027f,srGold);
            for(int j=0;j<7;j++)BelowBlade(p-Y*(.13f*j),BelowRad(j*1.62f)*.42f,Y*.117f,-Y*.081f,j%2==0?red:pearl);
            break;
        case 13: // Bundles weighed for moisture
            Cradle(p-Y*1.14f,.39f,.38f,fibre);
            for(int j=-3;j<=3;j++){
                var at=p-Y*1.17f+t*.072f*j;
                Rod(at,at+Y*.99f+t*.042f*j,.029f,srPine);
                BelowSeed(at+Y*.84f+t*.042f*j,Y*.28f,.068f,ochre);
            }
            break;
        case 14: Teeth(19,.68f,.81f,srGold);Rod(hook-t*.67f,hook+t*.67f,.039f,red);Fan(p,5,.47f,fibre);break;
        case 15:
            Rod(p-t*.68f,p+t*.68f,.047f,srDark);
            for(int j=-2;j<=2;j++){
                var u=p+t*.298f*j;
                foreach(int s in sides)Rod(u+t*.064f*s,u+t*.064f*s-Y*.87f,.022f,fibre);
                Bobbin(u-Y*.87f,t,.12f,.079f,j%2==0?srRed:blue);
            }
            break;
        case 16:
            Hoop(p,.49f,.041f,srPine);
            for(int j=0;j<8;j++)Rod(p,p+(Y*Sin(j*PI/4)+t*Cos(j*PI/4))*.5f,.019f,srGold);
            Bobbin(p,d,.223f,.143f,srRed);
            Rod(p+t*.49f,p+t*.49f-Y*1.12f,.017f,fibre);
            BelowSeed(p+t*.49f-Y*1.13f,Y*.23f,.089f,srGold);
            break;
        case 17:
            Rod(p-t*.49f,p+t*.49f,.032f,srTeal);
            for(int j=-3;j<=3;j++){
                var u=p+t*.152f*j;
                Rod(u,u-Y*.49f,.014f,fibre);
                Drum(u-Y*.42f,u-Y*(.98f+.1f*Sin(j)),.04f,.057f,cream);
            }
            break;
        case 18:
            for(int j=-1;j<=1;j++){
                var u=p+t*j*.46f;
                if(j!=0)Rod(p,u,.039f,srTeal);
                Bell(u,.21f,.147f,blue);
                BelowLamp(u-Y*.43f,u-Y*.14f,.132f,true);
                Rod(u-Y*.44f,u-Y*.39f,.165f,bronze);
            }
            break;
        case 19: Bobbin(p,Y,.24f,.159f,srRed);Shells(p-Y*.26f,3);break;
        case 20: Fan(p,9,.57f,pearl);Rod(p,hook,.057f,srPine);break;
        case 21: Cradle(p-Y*.83f,.47f,.43f,srTeal);Fan(p-Y*.82f,9,.56f,srRust);break;
        case 22: foreach(int s in sides)Rod(p,hook+t*s*.27f,.022f,fibre);Drum(hook-Y*.43f,hook,.18f,.274f,bronze,12,false);Hoop(hook,.27f,.028f,srTeal,true);Rod(hook-Y*.44f,hook-Y*.41f,.184f,srDark);break;
        case 23: Rod(p-t*.33f,p+t*.33f,.04f,srPine);foreach(int s in sides){var u=p+t*s*.26f;Rod(u,u-Y*.52f,.019f,fibre);BelowSeed(u-Y*.43f,Y*.53f,.116f,srTeal);BelowSeed(u-Y*.71f+d*.072f,d*.38f,.113f,srDark);}break;
        case 24: Rod(p-t*.55f,p+t*.55f,.041f,srGold);for(int j=-2;j<=2;j++)Bell(p+t*.257f*j,.113f,.61f-.113f*j,bronze);break;
        case 25: Hoop(p-Y*.21f,.236f,.047f,srRed);Shells(p-Y*.45f,3);break;
        case 26: Fan(p,11,.86f,pearl);Teeth(4,.51f,.35f,srRed);break;
        case 27: Hoop(p,.433f,.031f,bronze);Hoop(p,.293f,.021f,srGold);Teeth(5,.46f,.21f,cream);break;
        case 28: Cradle(p-Y*.49f,.436f,.27f,bronze);BelowSeed(p-Y*.37f,t*.59f,.148f,pearl);break;
        case 29: Teeth(17,.7f,.42f,srTeal,true);Bell(p,.19f,.31f,srRed);break;
        case 30: Fan(p,5,.72f,srRust);Hoop(p,.48f,.027f,srTeal,true);Rod(p-t*.48f,p+t*.48f,.043f,srDark);break;
        }
        SrPart("Over water "+row.title,1,true);
    }
 }
}
