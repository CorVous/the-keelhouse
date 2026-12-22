using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UdonSharpEditor;
using Station=VRC.SDK3.Components.VRCStation;
using static UnityEngine.Mathf;
namespace Nightjar {
 public static class GlassDive {
    public static void Apply()=>Keelhouse.BuildDive();
 }
 internal sealed partial class Keelhouse {
    const string DiveName="Sounding stool";
    const string DiveSea="Assets/Nightjar/Keelhouse/Ripple/Sounding well.asset";
    // The well fits inside one triangle of submesh zero. Keep the three
    // outside edges unsplit, including both mates on the neighbouring faces.
    static void DiveWater(){
        var holder=GameObject.Find("13  Tidal datum").GetComponent<MeshFilter>();
        var old=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/Ripple/Pool margins.asset");
        if(!old||old.subMeshCount!=6||holder.transform.localToWorldMatrix!=Matrix4x4.identity||
           (holder.sharedMesh!=old&&AssetDatabase.GetAssetPath(holder.sharedMesh)!=DiveSea))
            throw new Exception("Review tidal datum before cutting the well");
        var p=old.vertices.ToList();var n=old.normals.ToList();var t=old.tangents.ToList();
        var u=old.uv.ToList();var color=old.colors32.ToList();var ix=old.GetTriangles(0).ToList();
        int j=Enumerable.Range(0,ix.Count/3).Single(i=>
            Vector3.Distance(p[ix[3*i]],P(612,-.608f,-1420))<.01f&&
            Vector3.Distance(p[ix[3*i+1]],P(1473.4624f,-.608f,-1420))<.01f&&
            Vector3.Distance(p[ix[3*i+2]],P(1033.50269f,-.608f,-1520))<.01f)*3;
        int a=ix[j],b=ix[j+1],c=ix[j+2];
        int Add(float x,float z){
            var here=P(x,p[a].y,z);
            var l=p[b]-p[a];var r=p[c]-p[a];float den=Vector3.Cross(l,r).y;
            float v=Vector3.Cross(here-p[a],r).y/den,w=Vector3.Cross(l,here-p[a]).y/den,h=1-v-w;
            if(Min(h,Min(v,w))<=0)throw new Exception("Well outside triangle");
            p.Add(here);n.Add((n[a]*h+n[b]*v+n[c]*w).normalized);
            t.Add(t[a]*h+t[b]*v+t[c]*w);u.Add(u[a]*h+u[b]*v+u[c]*w);
            color.Add((Color)color[a]*h+(Color)color[b]*v+(Color)color[c]*w);
            return p.Count-1;
        }
        int nw=Add(996.70f,-1446),ne=Add(999.30f,-1446),sw=Add(996.70f,-1453),se=Add(999.30f,-1453);
        ix.RemoveRange(j,3);
        ix.AddRange(new[]{a,b,ne,a,ne,nw,b,c,se,b,se,ne,c,sw,se,c,a,sw,a,nw,sw});
        var m=AssetDatabase.LoadAssetAtPath<Mesh>(DiveSea);
        bool fresh=!m;
        if(fresh)m=new Mesh{name="Sounding well"};else m.Clear();
        m.SetVertices(p);m.SetNormals(n);m.SetTangents(t);m.SetUVs(0,u);m.SetColors(color);
        m.subMeshCount=6;m.SetTriangles(ix,0,false);
        for(int k=1;k<6;k++)m.SetTriangles(old.GetTriangles(k),k,false);
        m.RecalculateBounds();
        if(fresh)AssetDatabase.CreateAsset(m,DiveSea);else EditorUtility.SetDirty(m);
        holder.sharedMesh=m;EditorUtility.SetDirty(holder);
    }
    internal static void BuildDive(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit mode only");
        var sea=UnityEngine.Object.FindObjectOfType<KeelTide>();
        var wash=GameObject.Find("Wash Thinning boards");
        if(!sea||!wash)throw new Exception("The Second Wash and tide required");
        DiveWater();
        var old=GameObject.Find("/"+DiveName);
        if(old)UnityEngine.Object.DestroyImmediate(old);
        var paint=wash.GetComponent<MeshRenderer>().sharedMaterial;
        var path=Dir+"/Ripple/Dry lacquer.mat";
        var coat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!coat){coat=new Material(paint);AssetDatabase.CreateAsset(coat,path);}
        if(!coat.HasProperty("_SoundingRoom")||ShaderUtil.ShaderHasError(coat.shader))
            throw new Exception("Check the dry-room finish");
        coat.SetFloat("_SoundingRoom",1);coat.EnableKeyword("_SOUNDING_ROOM");EditorUtility.SetDirty(coat);
        var k=new Keelhouse{root=new GameObject(DiveName).transform,srCoat=coat};
        k.DiveRoom(sea);
        Physics.SyncTransforms();
        k.DiveCheck();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }
    // x east from centre, s south from the entrance. h above the walking surface.
    static Vector3 DV(float x,float s,float h=0)=>P(998+x,.329f-Clamp(s,0,13)*(6f/13)+h,-1444.2f-s);
    void DiveRoom(KeelTide water){
        // Dock ties into the free end of the thinning boards. A half-submerged
        // grating at the western end lets a swimmer stand up before climbing.
        Block(DV(1,-1.21f,-.15f),6, .30f,2.42f,srPine);
        for(int j=0;j<22;j++)Block(DV(-1.86f+j*.272f,-1.21f,.006f),.263f,.012f,2.39f,Color.Lerp(srDark,srPine,.61f+.29f*Sin(j*2)));
        Vector3 ShoreStep(float x,float s)=>DV(x,s,Min(0,(x+2)*.4f));
        var a=ShoreStep(-5.5f,-1.21f);var b=ShoreStep(-2,-1.21f);
        Beam(a-Y*.126f,b-Y*.126f,2.42f,.23f,srTeal);
        Block(a-X*.74f-Y*.11f,1.54f,.22f,2.42f,srTeal);
        foreach(float s in new[]{-2.36f,-.06f}){
            for(int i=0;i<=5;i++){
                var p=ShoreStep(-2-.7f*i,s);
                Bar(p-Y*.21f,p+Y*.84f,.046f,srTeal);
                if(i>0)Bar(p+Y*.84f,ShoreStep(-2-.7f*(i-1),s)+Y*.84f,.042f,srGold);
            }
        }
        foreach(float x in new[]{-1.72f,1.72f,3.73f}){
            var p=DV(x,-2.36f);
            Bar(p-Y*.81f,p+Y*1.04f,.061f,srTeal);
            Bar(p+Y*.97f,p+Y*1.09f,.071f,srGold);
        }
        foreach(float y in new[]{.5f,1.01f})Bar(DV(-1.72f,-2.36f,y),DV(3.73f,-2.36f,y),.048f,srPine);
        // A sheared box keeps floor, wall, and crown closures vertical at the joints.
        void Slope(float x,float h,float w,float height,Color color){
            Vector3[] Section(float s)=>Rect(DV(x,s,h),X*(w*.5f),Y*(height*.5f));
            var lower=Section(13);var upper=Section(0);
            Join(lower,upper,color);Cap(lower,color,false);Cap(upper,color,true);
        }
        WetTag(0);
        Slope(0,-.16f,2.84f,.32f,srDark);
        Slope(0,3.15f,2.84f,.3f,srTeal);
        foreach(int sign in sides){
            Slope(1.31f*sign,1.5f,.22f,3,srTeal);
            Bar(DV(sign*1.053f,0,.95f),DV(sign*1.053f,13,.95f),.046f,srGold,10);
            // Shoulders only, no panel across the doorway.
            Block(DV(2*sign,13,1.5f),1.44f,3,.21f,deep);
        }
        Block(DV(0,15.6f,3.15f),5.44f,.30f,5.2f,srTeal);
        Block(DV(-2.60f,15.6f,1.5f),.24f,3,5.2f,deep);
        // Four floor girders surround a load-bearing glass light.
        Block(DV(-1.46f,15.6f,-.16f),2.52f,.32f,5.2f,srDark);
        Block(DV(2.31f,15.6f,-.16f),.82f,.32f,5.2f,srDark);
        foreach(float s in new[]{13.45f,17.75f})Block(DV(.85f,s,-.16f),2.1f,.32f,.9f,srDark);
        foreach(float h in new[]{.13f,2.87f}){
            Block(DV(2.60f,15.6f,h),.24f,.26f,5.2f,srTeal);
            Block(DV(0,18.08f,h),5.44f,.26f,.24f,srTeal);
        }
        foreach(float s in new[]{13.09f,15.6f,18.08f})Block(DV(2.59f,s,1.5f),.26f,3,.16f,srTeal);
        foreach(float x in new[]{-2.59f,0f})Block(DV(x,18.08f,1.5f),.17f,3,.24f,srTeal);
        SrPart("Caisson",1,true);
        // Two-sided glass shader, one sheet per aperture. Box contact keeps
        // swimmers outside on both faces, including underneath the floor.
        void Pane(string title,Vector3 o,Vector3 u,Vector3 v){
            Face(o-u-v,o+u-v,o+u+v,o-u+v,cream);
            var box=ChildAt(root,title,o).gameObject.AddComponent<BoxCollider>();
            var size=(u+v)*2;
            box.size=P(Max(.12f,Abs(size.x)),Max(.12f,Abs(size.y)),Max(.12f,Abs(size.z)));
        }
        Pane("Tree window",DV(2.6f,15.6f,1.5f),Z*2.53f,Y*1.3f);
        Pane("Sound window",DV(0,18.08f,1.5f),X*2.61f,Y*1.3f);
        Pane("Foot light",DV(.85f,15.6f,-.06f),X*1.06f,Z*1.71f);
        var glass=AssetDatabase.LoadAssetAtPath<Material>(WorksDir+"/Port glass 0.mat");
        if(!glass||glass.shader.name!="Nightjar/Inspection glass")throw new Exception("Check inspection glass");
        Mount(root,WorksMesh("Wash Sounding glass"),glass,Vector3.zero);
        DiveTrim(water);
    }
    void DiveTrim(KeelTide water){
        // The same small lamp at the swim shelf, the air pipe and the bench.
        var bulbs=new List<Vector3>();
        void Lamp(Vector3 p){
            bulbs.Add(p);
            foreach(int side in sides)Bar(p+Y*(side*.137f),p+Y*(side*.178f),.137f,gun,12);
            for(int j=0;j<6;j++){
                var q=p+Rad(j*PI/3)*.113f;
                Bar(q-Y*.16f,q+Y*.16f,.011f,gun,5);
            }
            foreach(float h in new[]{-.052f,.052f})Bar(p+Y*h,p+Y*(h+.013f),.122f,gun,12);
        }
        // The driven piles and ladder rungs are also a scale reference
        // from behind the glass. Braces avoid the forward and floor lights.
        foreach(int side in sides){
            var foot=DV(1.72f*side,-1.86f,-.21f);
            Bar(foot,foot-Y*94,.19f,srTeal,12);
            Beam(foot-Y*4,DV(side*1.22f,3,-.19f),.24f,.23f,srTeal);
            var back=DV(-2.25f,15.65f+side*2.1f,-.22f);
            Bar(back,back-Y*89,.246f,srTeal,12);
            Beam(back-Y*3,back+X*4.4f,.25f,.22f,srTeal);
            Bar(back+X*3.75f,back+X*3.75f-Y*88,.071f,srRust);
            for(int i=0;i<18;i++){
                var at=back+X*3.75f-Y*(i*5+.45f);
                Bar(at,at-Y*.24f,.12f,i%2==0?srRed:cream);
            }
            foreach(float s in new[]{.14f,2.2f,4.4f,6.6f,8.8f,11,12.91f}){
                float x=side*1.164f;
                Block(DV(x,s,1.5f),.084f,3,.123f,gun);
                Bar(DV(x,s,.96f),DV(side*1.05f,s,.96f),.036f,gilt);
                if(side==1)Block(DV(0,s,2.973f),2.32f,.101f,.12f,gun);
                foreach(float h in new[]{.14f,1.08f,2.76f})Bar(DV(x,s,h),DV(x-side*.056f,s,h),.046f,bronze,6);
                if(side==-1)Lamp(DV(x+.16f,s,2.49f));
            }
            for(int i=0;i<26;i++){
                var p=DV(.94f*side,.25f+i*.5f,.019f);
                Block(p,.20f,.024f,.052f,cream);
            }
        }
        // Intake and rain hat above the water, flanged to the pressure case.
        var inlet=DV(1.08f,1.03f,3.24f);
        Bar(inlet,inlet+Y*1.11f,.206f,srTeal,16);
        for(int i=0;i<3;i++)Bar(inlet+Y*(.12f+i*.34f),inlet+Y*(.19f+i*.34f),.243f,srGold,16);
        Drum(inlet+Y*1.13f,inlet+Y*1.34f,.37f,.076f,bronze);
        Lamp(DV(-1.72f,-2.36f,1.24f));
        Lamp(DV(1.024f,.14f,2.49f));
        // Brass depth graduations on the return side of the tube.
        for(int j=0;j<=45;j++){
            float s=3+j*.19f;
            float h=.329f-(6f/13)*s;
            Block(P(999.19f,h+1.54f,-1444.2f-s),.036f,j%5==0?.236f:.088f,.023f,srGold);
        }
        foreach(float h in new[]{.28f,2.72f}){
            Bar(DV(2.472f,13.07f,h),DV(2.472f,18,h),.042f,srGold);
            Bar(DV(-2.5f,17.956f,h),DV(2.48f,17.956f,h),.042f,srGold);
        }
        foreach(float x in new[]{-.226f,1.926f}){
            Block(DV(x,15.6f,.009f),.088f,.02f,3.55f,bronze);
            for(int j=0;j<15;j++){
                var at=DV(x,13.91f+.24f*j,.017f);
                Bar(at,at+Y*.014f,.022f,gilt,6);
            }
        }
        foreach(float s in new[]{13.87f,17.33f})Block(DV(.85f,s,.009f),2.13f,.02f,.069f,bronze);
        // Rolled rims around the two main viewports.
        foreach(float s in new[]{13.12f,15.6f,18.04f}){
            Bar(DV(2.458f,s,.32f),DV(2.458f,s,2.68f),.033f,srGold);
            for(int j=0;j<9;j++)Bar(DV(2.446f,s,.42f+.27f*j),DV(2.415f,s,.42f+.27f*j),.038f,bronze,6);
        }
        foreach(float s in new[]{14.12f,17.13f}){
            var at=DV(-2.28f,s,1.87f);
            Bar(at-X*.23f,at,.035f,srGold);
            Lamp(at);
        }
        WetTag(1);
        // Bent wood bench. The armrests are outside the two use targets.
        for(int j=0;j<5;j++){
            Block(DV(-2.01f+.132f*j,15.6f,.418f),.123f,.089f,2.92f,srPine);
            Block(DV(-2.1f-.025f*j,15.6f,.55f+.114f*j),.083f,.101f,2.92f,srPine);
        }
        foreach(int side in sides){
            float s=15.6f+1.41f*side;
            foreach(float x in new[]{-2f,-1.51f})Bar(DV(x,s),DV(x,s,.711f),.051f,srTeal);
            Bar(DV(-2.08f,s,.706f),DV(-1.38f,s,.706f),.057f,srGold);
        }
        WetTag(0);
        foreach(float s in new[]{14.91f,16.29f}){
            Block(DV(-1.75f,s,.49f),.618f,.085f,1.256f,srRed);
            Block(DV(-1.75f,s,.541f),.626f,.023f,1.265f,srCloth);
            var chair=ChildAt(root,s<15?"Left cushion":"Right cushion",DV(-1.75f,s,.554f),90);
            var target=chair.gameObject.AddComponent<BoxCollider>();
            target.size=P(1.19f,.16f,.59f);target.isTrigger=true;
            var station=chair.gameObject.AddComponent<Station>();
            station.PlayerMobility=Station.Mobility.Immobilize;station.seated=true;
            station.disableStationExit=false;station.canUseStationFromStation=true;
            station.stationEnterPlayerLocation=ChildAt(chair,"Sit",Y*.024f);
            station.stationExitPlayerLocation=ChildAt(chair,"Stand",Z*1.06f-Y*.505f);
            var seat=UdonSharpUndo.AddComponent<KeelBench>(chair.gameObject);
            seat.seat=station;seat.water=water;EditorUtility.SetDirty(seat);
            UdonSharpEditorUtility.CopyProxyToUdon(seat);
            var backing=UdonSharpEditorUtility.GetBackingUdonBehaviour(seat);
            backing.proximity=1.78f;backing.interactText="use";EditorUtility.SetDirty(backing);
        }
        var baseBox=ChildAt(root,"Bench frame",DV(-1.83f,15.6f,.222f)).gameObject.AddComponent<BoxCollider>();
        baseBox.size=P(.78f,.444f,2.9f);
        WetTag(4);
        foreach(var p in bulbs)Bar(p-Y*.139f,p+Y*.14f,.094f,H("FFD483"),12);
        SrPart("Sounding lamps and knees",6);
        var manager=UnityEngine.Object.FindObjectOfType<VRCLightVolumes.LightVolumeManager>();
        var lights=manager.PointLightVolumeInstances.Where(l=>l&&!l.transform.IsChildOf(root)).ToList();
        foreach(var p in bulbs){
            var obj=ChildAt(root,"Brass lamp "+lights.Count,p).gameObject;
            var l=UdonSharpUndo.AddComponent<VRCLightVolumes.PointLightVolumeInstance>(obj);
            l.LightVolumeManager=manager;l.RegistryOrder=lights.Count;
            l.SetParametric();l.SetPointLight();l.SetLightSourceSize(.107f);
            l.SetColorAndIntensity(new Color(1f,.54f,.21f),1.65f);
            l.UpdateTransform();lights.Add(l);
            UdonSharpEditorUtility.CopyProxyToUdon(l);
            EditorUtility.SetDirty(l);
        }
        manager.PointLightVolumeInstances=lights.ToArray();
        UdonSharpEditorUtility.CopyProxyToUdon(manager);EditorUtility.SetDirty(manager);
        if(PrefabUtility.IsPartOfPrefabInstance(manager)){
            PrefabUtility.RecordPrefabInstancePropertyModifications(manager);
            PrefabUtility.RecordPrefabInstancePropertyModifications(UdonSharpEditorUtility.GetBackingUdonBehaviour(manager));
        }
    }
    void DiveCheck(){
        int samples=0;
        void Check(Vector3 p){
            if(!Physics.Raycast(p+Y*.21f,-Y,out var hit,.33f,-1,QueryTriggerInteraction.Ignore)||
               Abs(p.y-hit.point.y)>.065f||hit.normal.y<.86f)
                throw new Exception("Lost sounding route at "+p.ToString("F3")+" hit "+hit.transform);
            foreach(var obstacle in Physics.OverlapCapsule(p+Y*.48f,p+Y*1.91f,.32f,-1,QueryTriggerInteraction.Ignore))
                throw new Exception("Sounding route obstruction "+obstacle.name+" at "+p.ToString("F3"));
            samples++;
        }
        for(int i=0;i<=40;i++){
            float x=3.87f-i*.25f;
            Check(DV(x,-1.21f,Clamp((x+2)*.4f,-1.4f,0)));
        }
        for(int i=0;i<=69;i++)Check(DV(0,i*.25f+.025f));
        foreach(float s in new[]{14.91f,16.29f}){
            Check(DV(-.69f,s));Check(DV(.85f,s));Check(DV(1.97f,s));
        }
        Debug.Log("Second Wash sounding room: "+samples+" ground and capsule probes, 2 seat exits.");
    }
 }
}

