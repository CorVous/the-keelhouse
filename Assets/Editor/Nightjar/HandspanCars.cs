using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using UdonSharpEditor;
using UdonSharp;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string HsScene="Assets/Scenes/Keelhouse Handspan.unity";
    static float HsHalf(Track t)=>t.Count>=8?2.565f:t.Count>5?2.434f:2.17f;
    static Material HsPaint(Track t){
        var path=RailDir+"/Running strip "+t.name+".mat";
        var shader=Shader.Find("Nightjar/Handspan");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Handspan material");
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        float D(int i)=>i<t.Count?t.stops[i].platform.z:6500+i*500;
        mat.SetVector("_StationsA",new Vector4(D(0),D(1),D(2),D(3)));
        mat.SetVector("_StationsB",new Vector4(D(4),D(5),D(6),D(7)));
        mat.SetFloat("_End",D(8));mat.SetFloat("_Count",t.Count);mat.SetFloat("_Half",HsHalf(t));
        mat.enableInstancing=true;EditorUtility.SetDirty(mat);
        return mat;
    }
    Mesh HsMaker(Track t){
        var code=new List<Vector2>();
        void Seal(int kind=0,int index=0){while(code.Count<verts.Count)code.Add(new Vector2(kind,index));}
        Color enamel=H("112E34"),metal=H("D99A4D"),red=H("F45527"),paper=H("FFF2D0");
        Color line=H(t.name=="Sound"?"237170":t.name=="Gale"?"485597":"AC452B");
        // On the platform face cover just the second line. Keep the existing knob and its trigger.
        foreach(int sign in sides){
            var a=P(-1.788f,1.543f,1.596f*sign);
            Block(a,.032f,.202f,.548f,enamel);
            Lettering("TO RIDE",a-X*.021f,-Z,.1f,paper);
            foreach(int q in sides)Bar(a+Z*.252f*q-X*.015f,a+Z*.252f*q-X*.024f,.015f,metal,6);
        }
        var basePoint=P(-1.515f,2.513f,0);
        Block(basePoint,.092f,.346f,5.943f,enamel);
        foreach(int s in sides){
            Block(basePoint+Y*s*.165f+X*.034f,.039f,.018f,5.954f,metal);
            Block(basePoint+Z*s*2.93f+X*.048f,.022f,.323f,.074f,line);
            foreach(int y in sides){
                var b=basePoint+Z*s*2.93f+Y*y*.128f;
                Bar(b+X*.05f,b+X*.067f,.013f,metal,7);
            }
        }
        var rail=P(-1.442f,2.437f,0);
        Bar(rail-Z*2.86f,rail+Z*2.86f,.012f,metal,8);
        for(int i=0;i<t.Count;i++){
            var z=HsHalf(t)*(2f*i/(t.Count-1)-1);
            var center=rail+Z*z;
            float pitch=2*HsHalf(t)/(t.Count-1);
            float h=Min(.129f,(pitch-.07f)/(.718f*t.stops[i].name.Length));
            Lettering(t.stops[i].name,P(-1.462f,2.584f,z),Z,h,paper);
            Bar(center-X*.033f,center-X*.017f,.049f,line,10);
            Seal();
            Bar(center-X*.019f,center-X*.014f,.033f,paper,10);
            Seal(3,i);
        }
        // A captured brass shoe, pin and swinging red vane. Only this assembly moves in the shader.
        Bar(rail-Z*.102f,rail+Z*.102f,.026f,bronze,9);
        Bar(rail-X*.016f,rail+X*.042f,.084f,metal,16);
        Bar(rail+X*.04f,rail+X*.052f,.073f,enamel,16);
        Bar(rail+X*.051f,rail+X*.056f,.059f,paper,16);
        Seal(1);
        var hub=rail+X*.062f;
        Face(hub+Y*.048f-Z*.037f,hub+Z*.082f,hub-Y*.048f-Z*.037f,hub-Z*.026f,red);
        Bar(hub-X*.004f,hub+X*.005f,.011f,bronze,7);
        Seal(2);
        var mesh=WorksMesh("Handspan "+t.name);mesh.SetUVs(0,code);EditorUtility.SetDirty(mesh);
        return mesh;
    }
    static void HsViews(Scene scene,string folder){
        var programs=QuPrograms(scene);
        var rails=programs.OfType<KeelRailway>().OrderBy(b=>b.name).ToArray();
        var metrics=new List<string>{"line\tleg\tfrom\tto\tdir\tsamples\twrongway\tmeters\tlo\thi"};
        var saved=rails.SelectMany(rr=>rr.cars.Concat(rr.gates)).Select(t=>(node:t,p:t.localPosition,q:t.localRotation)).ToArray();
        try{
            HazePhotos(folder,HsOut,shot=>{
                int n=0;
                foreach(var rr in rails){
                    var track=ChartLines().Single(t=>t.name==rr.name);
                    int count=track.Count;
                    if(count>9||count<2||rr.stopCount!=count)throw new Exception("Line "+rr.name);
                    for(int k=0;k<count*2;k++){
                        int a=rr.starts[k],b=rr.starts[k+1],sign=k<count?1:-1;
                        int src=k<count?k:2*count-1-k;
                        bool turn=k==count-1||k==2*count-1;
                        int dst=turn?src:src+sign;
                        float z0=track.stops[src].platform.z,z1=track.stops[dst].platform.z;
                        int wrong=0;float length=0;
                        if(Abs(rr.route[a].z-z0)>.1f||Abs(rr.route[b].z-z1)>.1f)throw new Exception("Index "+rr.name+" "+k);
                        for(int j=a;j<b;j++){
                            var delta=rr.route[j+1]-rr.route[j];length+=delta.magnitude;
                            if(!turn&&sign*delta.z<-.0001f)wrong++;
                        }
                        metrics.Add($"{rr.name}\t{k}\t{track.stops[src].name}\t{track.stops[dst].name}\t{sign}\t{b-a}\t{wrong}\t{length:F1}\t{z0:F2}\t{z1:F2}");
                    }
                    // Move one carriage while the other cars wait off the track for this editor-only photograph.
                    for(int i=1;i<rr.cars.Length;i++)rr.cars[i].position+=Y*1700;
                    var car=rr.cars[0];var gate=rr.gates[0];
                    void Pose(int leg,float u){
                        int a=rr.starts[leg],b=rr.starts[leg+1];
                        int j=Min(b-1,a+FloorToInt((b-a)*u));
                        var dir=rr.route[j+1]-rr.route[j];dir.y=0;
                        car.SetPositionAndRotation(rr.route[j],Quaternion.LookRotation(dir));
                        gate.localPosition=Z*(u>0?0:2.26f);
                    }
                    void See(string label,Vector3 at,Vector3 aim,float fov){
                        shot((++n).ToString("00")+" "+rr.name+" "+label,car.TransformPoint(at),car.TransformPoint(aim),fov);
                    }
                    int first=rr.name=="Sound"?3:rr.name=="Salt"?1:4;
                    Pose(first,0);
                    var eye=car.InverseTransformPoint(rr.passengers[0].seat.stationEnterPlayerLocation.position)+1.61f*Y;
                    var other=car.InverseTransformPoint(rr.passengers[1].seat.stationEnterPlayerLocation.position)+1.61f*Y;
                    See("Outside",P(-4.43f,1.61f,0),P(-1.63f,1.52f,0),73);
                    See("Button",P(-2.98f,1.53f,-1.79f),P(-1.7f,1.46f,-1.597f),51);
                    See("Left",eye,P(-1.51f,2.24f,-.44f),83);
                    See("Strip",P(.97f,1.75f,0),P(-1.49f,2.53f,0),69);
                    Pose(first,.49f);
                    See("Midway",eye,P(-1.5f,2.47f,-.49f),66);
                    Pose(2*count-1-first,0);
                    See("Return",other,P(-1.5f,2.31f,.56f),81);
                    See("Close",P(.39f,1.96f,.1f),P(-1.482f,2.531f,0),78);
                    Pose(2*count-1-first,.69f);
                    See("Homeward",P(.97f,1.75f,0),P(-1.49f,2.53f,0),69);
                }
            },24);
        }finally{
            foreach(var p in saved){p.node.localPosition=p.p;p.node.localRotation=p.q;}
            Physics.SyncTransforms();
        }
        File.WriteAllLines(HsOut+"/Tracking.tsv",metrics);
    }
    Mesh HsFreight(){
        Color ink=H("12292F"),gold=H("FFBD53"),pale=H("FFF2D2"),oxide=H("BC472A");
        foreach(int level in new[]{0,1}){
            // The car is entered from -Z down on the quay, -X on the high gallery.
            var into=level==0?Z:X;
            var right=Vector3.Cross(Y,into);
            Vector3 Place(float x,float z,float h)=>right*x+into*z+Y*h;
            void Pad(float z,float w,float d,float y,Color color){
                Face(Place(-w*.5f,z-d*.5f,y),Place(-w*.5f,z+d*.5f,y),Place(w*.5f,z+d*.5f,y),Place(w*.5f,z-d*.5f,y),color);
            }
            Pad(-1.426f,2.021f,.723f,.006f,bronze);
            Pad(-1.426f,1.985f,.688f,.009f,ink);
            Pad(-1.741f,1.98f,.018f,.011f,gold);
            Pad(-1.109f,1.98f,.018f,.011f,gold);
            void Stamp(string word,float z,float height,Color color){
                int a=verts.Count;
                Lettering(word,Vector3.zero,X,height,color);
                for(int i=a;i<verts.Count;i++){
                    Vector3 u=verts[i];
                    verts[i]=Place(u.x,z+u.y,.014f);normals[i]=Y;
                }
            }
            Stamp("FREIGHT", -1.261f,.123f,gold);Stamp("RIDE", -1.538f,.258f,pale);
            foreach(int side in sides){
                foreach(int s in sides)Bar(Place(.929f*side,-1.426f+.223f*s,.009f),Place(.929f*side,-1.426f+.223f*s,.018f),.027f,gilt,7);
                for(int k=0;k<2;k++){
                    float z=-1.55f+.164f*k;
                    foreach(int s in sides){
                        float x=.678f*side;
                        Face(Place(x,z+.07f,.013f),Place(x+.126f*s,z-.014f,.013f),Place(x+.126f*s,z-.084f,.013f),Place(x,z,.013f),gold);
                    }
                }
            }
            for(int i=-7;i<=7;i++){
                float x=i*.19f;
                Face(Place(x-.079f,-1.942f,.007f),Place(x+.026f,-1.819f,.007f),Place(x+.119f,-1.819f,.007f),Place(x+.018f,-1.942f,.007f),i%2==0?gold:oxide);
            }
        }
        // Solid angle irons close the 35 mm threshold at both landings.
        Block(P(-1.9815f,-.067f,0),.033f,.134f,3.927f,bronze);
        Block(P(-.017f,-.067f,-1.9815f),3.961f,.134f,.033f,bronze);
        for(int j=-7;j<=7;j++){
            float z=.241f*j;
            foreach(var head in new[]{P(-1.9815f,0,z),P(z,0,-1.9815f)})
                Bar(head,head+Y*.004f,.011f,gold,6);
        }
        // Wear marks around the cast boot soles indicate where to stand under the fall.
        var axis=X*.34f;
        foreach(int s in sides){
            var l=axis+X*.161f*s;
            for(int i=0;i<24;i++){
                var a=FleRay(i*PI/12);var b=FleRay((i+1)*PI/12);
                Face(l+Y*.011f+Vector3.Scale(P(.164f,0,.286f),a),l+Y*.011f+Vector3.Scale(P(.164f,0,.286f),b),
                    l+Y*.011f+Vector3.Scale(P(.18f,0,.302f),b),l+Y*.011f+Vector3.Scale(P(.18f,0,.302f),a),gold);
            }
            var boot=l+Y*.009f;
            for(int j=0;j<14;j++){
                if(j==8||j==9)continue;
                float w=.073f*(j<2?.69f:j<8?1f:.82f);
                float z=-.174f+.025f*j;
                Face(boot+X*w+Z*z,boot-X*w+Z*z,boot-X*w+Z*(z+.021f),boot+X*w+Z*(z+.021f),gold);
            }
        }
        var mesh=WorksMesh("Handspan Freight");mesh.SetUVs(0,Enumerable.Repeat(Vector2.zero,mesh.vertexCount).ToList());
        EditorUtility.SetDirty(mesh);return mesh;
    }
    static void HsFreightTest(Scene scene,string folder){
        var hoist=QuPrograms(scene).OfType<KeelhouseHoist>().Single();
        var car=hoist.transform;var origin=car.localPosition;
        var cable=hoist.cable.localScale;var ret=hoist.returnLine.localScale;var weight=hoist.weight.localPosition;
        var floor=hoist.GetComponent<BoxCollider>();
        var report=new List<string>{"end\theight\tfrom landing\tcabin\taim\tissues"};
        var limit=UdonSharpEditorUtility.GetBackingUdonBehaviour(hoist).proximity;
        try{
            HazePhotos(folder,HsOut,snap=>{
                int n=0;
                foreach(int level in new[]{0,1}){
                    float rise=level*hoist.stroke;
                    car.localPosition=hoist.lower+Y*rise;
                    hoist.weight.localPosition=hoist.balance-Y*rise;
                    hoist.cable.localScale=P(1,31.58f-rise,1);
                    hoist.returnLine.localScale=P(1,5.1f+rise,1);
                    Physics.SyncTransforms();
                    var outward=level==0?-car.forward:-car.right;
                    var originWorld=car.position;
                    foreach(var h in hsEyes){
                        var faults=new List<string>();
                        var ledge=originWorld+outward*2.607f;
                        var mark=originWorld+outward*1.429f;
                        var holder=hoist.chair.stationEnterPlayerLocation.position;
                        for(int i=0;i<=19;i++){
                            var pt=Vector3.Lerp(ledge,holder,i/19f);
                            if(!HsFloor(pt,out var hit,.2f,.2f))faults.Add("gap "+i);
                            else{
                                if(i==0&&hit.collider==floor)faults.Add("bad landing");
                                string block=HsHead(hit.point,h);
                                if(block!="")faults.Add("blocked "+block);
                            }
                        }
                        // Recheck the narrow sill independently of the 20 full-step samples.
                        foreach(float lane in new[]{-.8f,-.4f,0,.4f,.8f}){
                            var side=Vector3.Cross(Y,outward);
                            for(int j=-25;j<=25;j++){
                                var pt=originWorld+outward*(2+j*.004f)+side*lane;
                                if(!HsFloor(pt,out var f,.06f,.06f)||Abs(f.point.y-originWorld.y)>.022f){
                                    faults.Add("sill "+lane+" "+j);break;
                                }
                            }
                        }
                        float Ray(Vector3 foot){
                            var dir=mark-(foot+Y*h);
                            if(!Physics.Raycast(foot+Y*h,dir,out var hit,limit,~0,QueryTriggerInteraction.Collide)||hit.collider!=floor){
                                faults.Add(hit.collider?hit.collider.name:"no ray");return -1;
                            }
                            return hit.distance;
                        }
                        float on=Ray(ledge);float inCar=Ray(holder);
                        report.Add($"{level}\t{h:F2}\t{on:F2}\t{inCar:F2}\t{mark:F3}\t"+string.Join("|",faults.Distinct()));
                    }
                    snap((++n).ToString("00")+" Landing",originWorld+outward*3.62f+Y*1.61f,originWorld+Y*.68f,73);
                    snap((++n).ToString("00")+" Sill",originWorld+outward*2.607f+Y*1.61f,originWorld+outward*1.1f,67);
                }
            },4);
        }finally{
            car.localPosition=origin;hoist.cable.localScale=cable;hoist.returnLine.localScale=ret;
            hoist.weight.localPosition=weight;Physics.SyncTransforms();
        }
        File.WriteAllLines(HsOut+"/"+folder+"/Ramp.tsv",report);
    }
    [MenuItem("Tools/Nightjar/Build Handspan")]
    static void HsAdd(){
        HpClean();
        var s=SceneManager.GetActiveScene();
        if(s.path!=FleScene&&s.path!=HsScene)throw new Exception("Open the saved Fleece scene");
        if(s.path==FleScene){
            if(File.Exists(HsScene))throw new Exception("Handspan already exists");
            if(!EditorSceneManager.SaveScene(s,HsScene)||SceneManager.GetActiveScene().path!=HsScene)throw new Exception("Save new scene first");
            s=SceneManager.GetActiveScene();
        }else File.Copy(HsScene,"Library/NightjarReview/Handspan "+DateTime.UtcNow.Ticks+".unity");
        var programs=QuPrograms(s);
        var rails=programs.OfType<KeelRailway>().OrderBy(b=>b.name).ToArray();
        var hoist=programs.OfType<KeelhouseHoist>().Single();
        var k=new Keelhouse();
        if(!hoist.transform.Find("Handspan Freight")){
            HsViews(s,"Before");
            HsFreightTest(s,"Low");
        }
        var mat=HsPaint(SoundLine());
        void Attach(Transform car,Mesh m,Material paint){
            var existing=car.Find(m.name);
            if(!existing)Mount(car,m,paint,Vector3.zero);
            else{
                existing.GetComponent<MeshFilter>().sharedMesh=m;
                existing.GetComponent<MeshRenderer>().sharedMaterial=paint;
            }
        }
        Attach(hoist.transform,k.HsFreight(),mat);
        // Only the two open sides acquire a lip. Leave 2 mm running clearance in the metal.
        var bed=hoist.GetComponent<BoxCollider>();
        bed.center=P(-.0175f,-.16f,-.0175f);
        bed.size=P(3.965f,.32f,3.965f);
        EditorUtility.SetDirty(bed);
        foreach(var rr in rails){
            var track=ChartLines().Single(t=>t.name==rr.name);
            var board=k.HsMaker(track);var paint=HsPaint(track);
            foreach(var car in rr.cars)Attach(car,board,paint);
        }
        foreach(var bell in programs.OfType<KeelChime>().Where(x=>!x.sample)){
            var trigger=bell.GetComponent<BoxCollider>();
            if(!trigger.isTrigger)throw new Exception("Unexpected bell");
            trigger.center=Y*.269f;
            trigger.size=P(.828f,.695f,.831f);
            EditorUtility.SetDirty(trigger);
        }
        EditorSceneManager.MarkSceneDirty(s);
        AssetDatabase.SaveAssets();
        if(s.path!=HsScene||!EditorSceneManager.SaveScene(s))throw new Exception("Save Handspan");
        HsReview();
    }
    [MenuItem("Tools/Nightjar/Check Handspan")]
    static void HsReview(){
        HpClean();
        var s=SceneManager.GetActiveScene();if(s.path!=HsScene)throw new Exception("Open Handspan");
        var log=HsRead(s,HsOut+"/Result");
        HsViews(s,"After");
        HsFreightTest(s,"High");
        var bells=QuPrograms(s).OfType<KeelChime>().Where(b=>!b.sample).OrderBy(b=>b.name).ToArray();
        HazePhotos("Pulls",HsOut,shot=>{
            int n=0;
            foreach(var bell in bells){
                var target=bell.GetComponent<BoxCollider>().bounds.center;
                foreach(float height in hsEyes){
                    var start=bell.transform.position+P(1.58f,height-1.18f,-.44f);
                    shot((++n).ToString("00")+" "+bell.name,start,target,68);
                }
            }
        },12);
        Debug.Log(string.Join("  ",log.notes));
    }
 }
}
