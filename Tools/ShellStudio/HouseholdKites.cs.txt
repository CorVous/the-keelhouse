using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string KiteRoot="Household kites";
    const string KiteFolder=LcDir+"/HouseholdKites";

    [MenuItem("Tools/Nightjar/Build Household Kites")]
    public static void BuildHouseholdKites(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=SceneFile||SceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Open the working Keelhouse scene in edit mode");
        var previous=scene.GetRootGameObjects().SingleOrDefault(o=>o.name==KiteRoot);
        var mat=AssetDatabase.LoadAssetAtPath<Material>(LcDir+"/The Exchange.mat");
        if(!mat||!mat.shader||ShaderUtil.ShaderHasError(mat.shader))throw new Exception("Check Lace surface");
        Physics.SyncTransforms();
        var tide=GameObject.Find("13  Tidal datum").GetComponent<Renderer>().bounds.max.y;
        if(tide>0)throw new InvalidOperationException("Recheck the high water mark");
        var work=GameObject.Find("Naku - quilts and mending room").GetComponent<MeshFilter>();
        var cloth=P(-11.584f,5.9035f,57.277f);
        if(!work.GetComponent<Renderer>().bounds.Contains(cloth) ||
           (work.transform.position-P(-9,6,56)).sqrMagnitude>.0001f)
            throw new Exception("Check Naku worktop");
        int[] ids={0,4,14,20,11,17,33,35};
        Vector3 Corner(int i)=>LcPos(LcHome(i),i,3.24f,0,i%4<2?2.62f:-2.62f);
        // Validate every sleeping floor against the live deck colliders before building.
        float clearance=100;
        for(int i=0;i<36;i++){
            var floor=GameObject.Find("Wash Lace doorstep "+(6*(i/6+1))).GetComponent<MeshCollider>();
            void Check(Vector3 p){
                if(!floor.Raycast(new Ray(p+Y*.25f,-Y),out var hit,.32f)||Abs(hit.point.y-p.y)>.016f)
                    throw new Exception("Check Lace floor "+i+" at "+p.ToString("F3"));
                clearance=Min(clearance,hit.point.y-tide);
            }
            Check(LcHome(i)+P(.118f,0,.415f));
            if(ids.Contains(i))foreach(int a in sides)foreach(int b in sides)Check(Corner(i)+P(.765f*a,0,.362f*b));
        }
        if(clearance<2)throw new Exception("Check Lace water clearance");
        Debug.Log($"Household kites, 36 floor samples and 32 supports. Minimum static water clearance {clearance:F3} m.");
        if(!AssetDatabase.IsValidFolder(KiteFolder))AssetDatabase.CreateFolder(LcDir,"HouseholdKites");
        var k=new Keelhouse{root=new GameObject(KiteRoot).transform};
        try{
            k.KiteSample(cloth);
            k.KiteMesh("First cut",mat);
            foreach(int i in ids){
                if(GameObject.Find("Drawleaf - night berths").GetComponentsInChildren<Transform>().Any(t=>t.name.StartsWith("Drawleaf "+i.ToString("00")+" "))) throw new Exception("Check occupied corner "+i);
                var p=Corner(i);
                var f=i%4<2?-Z:Z;
                k.KiteHouse(i,p,f);
                k.KiteMesh("Lace kite "+i.ToString("00"),mat);
                Debug.Log($"Lace kite {i} eye {(p+f*2.16f+Y*1.58f).ToString("F3")} aim {(p+Y*1.26f).ToString("F3")}");
            }
            AssetDatabase.SaveAssets();
        }catch{UnityEngine.Object.DestroyImmediate(k.root.gameObject);throw;}
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(scene);
    }

    void KiteMesh(string title,Material mat){
        WetTag(0);
        if(wetUv.Count!=verts.Count||verts.Count>65000||indices.Count==0)throw new Exception(title);
        var path=KiteFolder+"/"+title+".asset";
        var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool fresh=!m;
        if(fresh)m=new Mesh{name=title};else m.Clear();
        m.SetVertices(verts);m.SetColors(colors);m.SetNormals(normals);m.SetUVs(3,wetUv);m.SetTriangles(indices,0);
        if(fresh)AssetDatabase.CreateAsset(m,path);else EditorUtility.SetDirty(m);
        var go=Mount(root,m,mat,Vector3.zero);
        var r=go.GetComponent<MeshRenderer>();
        r.shadowCastingMode=ShadowCastingMode.Off;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
        var group=go.AddComponent<LODGroup>();
        group.SetLODs(new[]{new LOD(.025f,new Renderer[]{r})});
        group.localReferencePoint=m.bounds.center;group.size=m.bounds.size.magnitude;
        Debug.Log($"Household kites {title} {indices.Count/3} triangles");
        wetUv.Clear();verts.Clear();normals.Clear();colors.Clear();indices.Clear();
    }

    // The blank is a ray. Four bent reeds take the silk out from the spine.
    // Each wing is cut from a separate bolt. A bare half exposes the sewing order.
    void KiteRay(Vector3 p,Vector3 up,Vector3 outwards,float scale,Color dye,int stage){
        Vector3 u=Vector3.Cross(up,outwards).normalized;
        Vector3 A(float x,float y,float z)=>p+(u*x+up*y+outwards*z)*scale;
        Bar(A(0,-.42f,.018f),A(0,.449f,.018f),.013f*scale,srPine,6);
        foreach(int side in sides){
            Vector3 Edge(int i)=>A(side*new[]{0,.212f,.55f,.43f,.277f,0}[i],
                new[]{.42f,.252f,.21f,-.048f,-.126f,-.386f}[i],i==2&&outwards!=Y?-.071f:0);
            for(int i=0;i<5;i++){
                var a=Edge(i);var b=Edge(i+1);
                Bar(a,b,.008f*scale,srGold,5);
                if(i>0&&i<5)Bar(A(0,0,.013f),a,.006f*scale,srDark,5);
                if(stage==0||stage==1&&side>0)continue;
                var q=A(0,0,0);
                var c=Vector3.Lerp(q,a,.84f);var d=Vector3.Lerp(q,b,.84f);
                Face(a,b,d,c,i==1||i==2?srCloth:srGold);
                Face(q,c,d,q,i==3?srDark:i==1?wetOchre:dye);
            }
            if(stage>=2){
                var eye=A(.092f*side,.205f,.004f);
                Bar(eye,eye+outwards*.009f*scale,.042f*scale,srCloth,9);
                Bar(eye+outwards*.007f*scale,eye+outwards*.016f*scale,.024f*scale,wetIron,8);
            }
        }
        WetTag(4);
        if(stage<2)return;
        var bridle=A(0,.024f,.158f);
        foreach(int s in sides)Bar(bridle,A(0,s*.246f,.025f),.004f*scale,cream,4);
        Bar(bridle,bridle+outwards*.024f*scale,.017f*scale,srGold,6);
        WetTag(1);
    }

    void KiteSpool(Vector3 p,Color color,float h){
        Bar(p-Y*.003f,p+Y*h,.028f,srPine);
        Bar(p+Y*.01f,p+Y*(h-.011f),.053f,color,10);
        foreach(float a in new[]{0f,h-.016f})Bar(p+Y*a,p+Y*(a+.016f),.064f,srGold,10);
        WetTag(4);
    }

    void KiteSample(Vector3 p){
        // Between Naku's four thread reels and the folded lengths. Flat first pattern.
        Block(p+Y*.01f,.63f,.025f,.777f,srDark);
        Block(p+Y*.026f,.59f,.014f,.735f,srCloth);
        WetTag(0);
        KiteRay(p+Y*.034f,X,Y,.546f,srRed,1);
        for(int j=0;j<3;j++)Bar(p+P(-.293f,.04f,-.234f+j*.058f),p+P(-.259f,.054f,.249f+j*.045f),.006f,srPine,5);
        WetTag(0);
        KiteSpool(p+P(.216f,.032f,.25f),srTeal,.103f);
        KiteSpool(p+P(.184f,.032f,-.281f),srRed,.133f);
    }

    void KiteHouse(int id,Vector3 p,Vector3 front){
        var u=Vector3.Cross(Y,front);
        Vector3 At(float x,float y,float z)=>p+u*x+Y*y+front*z;
        void Solid(Vector3 q,float w,float h,float d){
            var col=root.gameObject.AddComponent<BoxCollider>();col.center=q;col.size=P(w,h,d);
        }
        var hue=LcFabric(id);
        bool mobile=id==14||id==33;
        bool trestle=id==0||id==4||id==17||id==35;
        if(mobile){
            // Small balanced family hung from a standing bentwood crook.
            var basePt=At(-.62f,0,-.14f);
            Drum(basePt,basePt+Y*.114f,.283f,.193f,srDark,12);
            Drum(basePt+Y*.106f,basePt+Y*.246f,.153f,.051f,srGold,10);
            Bar(basePt+Y*.23f,basePt+Y*2.398f,.043f,srPine,9);
            Beam(At(-.62f,2.372f,-.14f),At(.384f,2.372f,-.14f),.056f,.058f,srDark);
            Beam(At(-.62f,1.874f,-.14f),At(-.229f,2.36f,-.14f),.033f,.041f,srPine);
            Solid(basePt+Y*1.195f,.101f,2.39f,.101f);
            Solid(basePt+Y*.114f,.436f,.228f,.436f);
            var center=At(.145f,2.071f,-.14f);
            Bar(center,center+Y*.31f,.009f,srGold,5);
            var arm=u*.515f+front*.154f;
            Bar(center-arm,center+arm,.019f,bronze,7);
            WetTag(0);
            for(int j=-1;j<=1;j++){
                var a=center+arm*j;
                float scale=id==33?(j==0?.322f:.375f):.422f-.046f*j;
                var b=a-Y*(.454f+.266f*(1-j)+scale*.45f);
                Bar(a,b+Y*.431f*scale,.006f,wetRope,4);
                KiteRay(b,Y,front,scale,j==0?srGold:j<0?hue:srTeal,2);
                KiteTail(b,u,scale,j==0?srRed:srGold);
            }
            return;
        }
        if(trestle){
            foreach(int s in sides){
                foreach(int t in sides)Beam(At(s*.65f,.004f,t*.302f),At(s*.532f,.789f,t*.172f),.064f,.062f,srDark);
                Beam(At(s*.532f,.737f,-.32f),At(s*.532f,.737f,.32f),.081f,.09f,srPine);
                Beam(At(s*.677f,.779f,-.24f),At(s*.677f,2.092f,-.24f),.052f,.059f,srDark);
            }
            Beam(At(-.754f,2.066f,-.24f),At(.754f,2.066f,-.24f),.054f,.072f,srPine);
            Block(At(0,.809f,0),1.525f,.065f,.719f,srPine);
            Solid(At(0,.419f,0),1.51f,.838f,.72f);
            Solid(At(0,1.449f,-.23f),1.376f,1.222f,.089f);
            WetTag(0);
            var c=At(0,1.517f,-.146f);
            Bar(c+Y*.414f,c+Y*.55f-front*.096f,.009f,wetRope,5);
            KiteRay(c,Y,front,1,hue,id==0?0:id==17?2:1);
            if(id==0||id==35){
                // Graduated bamboo slips and the curved pattern they follow.
                for(int j=0;j<5;j++)Bar(At(-.653f,.852f,.041f+.051f*j),At(.352f-.087f*j,.852f,.047f+.051f*j),.013f,srGold,6);
                for(int i=0;i<2;i++)KiteSpool(At(.501f,.84f,.181f*i),i==0?hue:srCloth,.134f+.054f*i);
            }else{
                for(int j=0;j<4;j++){
                    var a=At(-.492f,.913f,-.196f+.160f*j);
                    Bar(a,a+u*(.58f+.048f*j),.073f,j==0?srCloth:j==1?hue:j==2?wetBlue:srGold,10);
                    Bar(a-u*.034f,a+u*(.62f+.048f*j),.034f,srDark,7);
                }
                KiteSpool(At(.466f,.84f,.173f),srRed,.174f);
                KiteSpool(At(.58f,.84f,.036f),srGold,.125f);
            }
            return;
        }
        // A finished storm marker or a ferry pennant with line wound for launch.
        var baseP=At(0,0,-.12f);
        Drum(baseP,baseP+Y*.146f,.31f,.248f,srDark,12);
        Bar(baseP+Y*.139f,baseP+Y*2.398f,.038f,srPine);
        Solid(baseP+Y*1.196f,.096f,2.392f,.096f);
        Solid(baseP+Y*.079f,.516f,.158f,.516f);
        var ray=At(0,1.783f,.027f);
        Beam(ray-front*.165f,ray,.043f,.048f,bronze);
        WetTag(0);
        KiteRay(ray,Y,front,1.288f,id==20?srRed:wetBlue,2);
        KiteTail(ray,u,1.288f,id==20?wetBlue:srRed);
        var axle=At(0,.578f,-.115f);
        Bar(axle-u*.262f,axle+u*.262f,.025f,srGold);
        foreach(int s in sides){
            var a=axle+u*(s*.063f);
            Bar(a,a+u*(s*.123f),.094f,wetRope,10);
            foreach(float t in new[]{.054f,.181f})Bar(axle+u*s*t,axle+u*s*(t+.015f),.139f,srDark,10);
        }
    }

    void KiteTail(Vector3 c,Vector3 u,float k,Color hue){
        Vector3 Tip(int j)=>c+k*(u*(.082f*Sin(.86f*j))-Y*(.409f+.058f*j));
        for(int j=0;j<10;j++){
            var p=Tip(j);
            Bar(p,Tip(j+1),.006f*k,srGold,4);
            if(j%3!=1)continue;
            foreach(int s in sides){
                var b=p+u*(s*k*.091f);
                Face(p,b+Y*(.038f*k),b-Y*(.049f*k),p,j==4?srCloth:hue);
            }
        }
        WetTag(4);
    }
 }
}
