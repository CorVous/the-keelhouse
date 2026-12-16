using System;
using UnityEditor;
using UnityEngine;
using UdonSharpEditor;
using static UnityEngine.Mathf;
using Station=VRC.SDK3.Components.VRCStation;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Material CoachPaint(){
        var path=RailDir+"/Car enamel.mat";
        var paint=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!paint){paint=new Material(Shader.Find("Nightjar/Outer Works"));AssetDatabase.CreateAsset(paint,path);}
        paint.SetFloat("_Vehicle",1);paint.SetVector("_Map",new Vector4(1,0,0,.33f));EditorUtility.SetDirty(paint);
        return paint;
    }
    Mesh CoachBody(Track line,Color paint){
        Block(-Y*.164f,3.55f,.305f,6.36f,gun);
        for(int j=-8;j<=8;j++)Block(X*j*.202f-Y*.042f,.195f,.084f,6.17f,j%3==0?plank:wood);
        foreach(int s in sides){
            var a=Z*s*3.13f;
            Block(a+Y*.36f,3.28f,.76f,.16f,paint);
            Block(a+Y*.77f,3.36f,.086f,.21f,gilt);
            Block(a+Y*2.54f,3.28f,.42f,.19f,paint);
            Block(a+Y*1.61f,.07f,1.72f,.1f,bronze);
            Lettering(line.name.ToUpper(),a+Y*2.54f+Z*s*.108f,-X*s,.237f,cream);
            foreach(int r in sides){
                Block(a+X*r*1.629f+Y*1.4f,.214f,2.84f,.194f,shell);
                Beam(a+X*r*1.6f+Y*1.97f,a+X*r*1.21f+Y*2.4f,.088f,.105f,cream);
                var lampAt=a+X*r*1.2f+Z*s*.074f+Y*.443f;
                Bar(lampAt,lampAt+Z*s*.115f,.159f,gun,12);
                Bar(lampAt+Z*s*.112f,lampAt+Z*s*.141f,.113f,s==1?cream:copper,12);
            }
            Block(X*s*1.652f+Y*2.57f,.19f,.43f,6.19f,paint);
            Block(X*s*1.741f+Y*2.43f,.064f,.073f,6.31f,gilt);
            var tie=Z*s*1.17f;
            Beam(tie+X*1.53f+Y*2.97f,Y*3.94f,.18f,.24f,gun);
            Beam(tie-X*1.53f+Y*2.97f,Y*3.94f,.18f,.24f,gun);
            Block(tie+Y*2.97f,3.34f,.12f,.23f,bronze);
            Block(tie+Y*2.6f,1.49f,.098f,.39f,brass);
            Block(tie+Y*2.536f,1.29f,.041f,.273f,gilt);
            for(int j=0;j<3;j++){
                var q=Z*s*(1.32f+.17f*j)+Y*.46f;
                Block(q+Z*s*1.02f,2.92f,.097f,.16f,plank);
            }
            Block(a-Z*s*.49f+Y*.217f,2.68f,.448f,.39f,deep);
            var post=Z*s*1.128f;
            foreach(int x in sides){
                Bar(post+X*x*1.58f,post+X*x*1.58f+Y*2.68f,.055f,bronze);
                var panel=X*x*1.655f+Z*s*2.112f;
                Block(panel+Y*.38f,.128f,.77f,1.91f,paint);
                Block(panel+Y*.81f,.174f,.122f,1.91f,shell);
                Bar(panel+Y*1.01f-Z*.93f,panel+Y*1.01f+Z*.93f,.027f,brass);
            }
            var grip=Z*s*1.596f-X*1.702f;
            Block(grip+Y*1.53f,.12f,1.73f,.56f,deep);
            foreach(int k in sides){
                Lettering("RING",grip+Y*1.75f+X*k*.069f,Z*k,.139f,gilt);
                Lettering("TO STOP",grip+Y*1.543f+X*k*.069f,Z*k,.1f,cream);
                var knob=grip+Y*1.22f+X*k*.076f;
                Bar(knob,knob+X*k*.085f,.164f,brass,16);
                Bar(knob+X*k*.086f,knob+X*k*.13f,.104f,gilt,16);
            }
        }
        Block(X*1.655f+Y*.38f,.127f,.77f,2.41f,paint);
        Block(X*1.655f+Y*.81f,.171f,.126f,2.41f,cream);
        Block(Y*2.802f,3.56f,.21f,6.52f,shell);
        Block(Y*3.018f,1.81f,.26f,4.2f,paint);
        Drum(Y*3.65f,Y*(RailHead-.52f),.218f,.162f,gun,12);
        foreach(float h in new[]{3.91f,RailHead-.81f})Bar(Y*h,Y*(h+.155f),.269f,bronze,12);
        Block(Y*(RailHead-.47f),.89f,.36f,1.32f,iron);
        foreach(int r in sides){
            Block(Y*(RailHead-.26f)+X*r*.427f,.144f,.72f,1.12f,bronze);
            foreach(int j in sides){
                var wheel=Y*(RailHead-.01f)+X*r*.34f+Z*j*.33f;
                Bar(wheel,wheel+X*r*.23f,.195f,gun,12);
            }
        }
        return WorksMesh(line.name+" observation car");
    }
    static AudioSource CarSound(Transform t,string clip,bool loop){
        var audio=t.gameObject.AddComponent<AudioSource>();
        audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(RailDir+"/"+clip+".wav");
        if(!audio.clip)throw new Exception("Missing "+clip);
        audio.loop=audio.playOnAwake=loop;audio.spatialBlend=1;audio.minDistance=2;audio.maxDistance=loop?32:9;
        audio.rolloffMode=AudioRolloffMode.Linear;audio.volume=loop?0:.53f;audio.dopplerLevel=.21f;
        return audio;
    }
    void Cabins(Track t,KeelRailway run){
        var paint=CoachPaint();var tint=t.name=="Gale"?H("414987"):t.name=="Salt"?H("AC462C"):H("14635F");
        var body=CoachBody(t,tint);
        Block(P(-1.519f,.391f,0),.113f,.793f,2.25f,tint);
        Block(P(-1.519f,.83f,0),.18f,.115f,2.25f,brass);
        foreach(int j in sides)Block(P(-1.519f,1.56f,j*1.087f),.077f,1.57f,.09f,gun);
        var door=WorksMesh(t.name+" sliding gate");
        Block(Vector3.zero,.168f,.23f,.46f,H("F44819"));
        var flag=WorksMesh(t.name+" bell flag");
        run.cars=new Transform[t.cars];run.passengers=new KeelPassenger[t.cars*2];run.gates=new Transform[t.cars];run.motor=new AudioSource[t.cars];
        for(int i=0;i<t.cars;i++){
            int leg=i<t.Count-1?i:i>=2*t.Count-2?(i==2*t.Count-2?t.Count-1:2*t.Count-1):i+1;
            var car=Mount(root,body,paint,t.nodes[t.starts[leg]]).transform;
            car.name="Cabin "+(i+1).ToString("00");run.cars[i]=car;
            if(leg>=t.Count)car.localRotation=Quaternion.Euler(0,180,0);
            var floor=car.gameObject.AddComponent<BoxCollider>();floor.center=-Y*.135f;floor.size=P(3.51f,.27f,6.22f);
            run.motor[i]=CarSound(car,"Electric bogie",true);
            run.gates[i]=Mount(car,door,paint,2.26f*Z).transform;
            for(int j=0;j<2;j++){
                float z=j==0?-1.596f:1.596f;
                var grip=ChildAt(car,"Bell "+j,P(-1.69f,1.316f,z));
                var box=grip.gameObject.AddComponent<BoxCollider>();box.size=P(.44f,1.06f,.65f);box.isTrigger=true;
                var chair=grip.gameObject.AddComponent<Station>();chair.seated=false;chair.disableStationExit=false;
                chair.PlayerMobility=Station.Mobility.Immobilize;
                chair.stationEnterPlayerLocation=ChildAt(car,"Stand "+j,P(.63f,.025f,z),-90);
                chair.stationExitPlayerLocation=ChildAt(car,"Leave "+j,P(-2.78f,.08f,0),-90);
                var rider=UdonSharpUndo.AddComponent<KeelPassenger>(grip.gameObject);
                rider.seat=chair;rider.exitPoint=chair.stationExitPlayerLocation;
                rider.flag=Mount(grip,flag,paint,Y*.786f);rider.flag.SetActive(false);
                rider.bell=CarSound(grip,"Conductor bell",false);
                UdonSharpEditorUtility.CopyProxyToUdon(rider);
                var udon=UdonSharpEditorUtility.GetBackingUdonBehaviour(rider);
                udon.interactText="Ride / ring to alight";udon.proximity=3.35f;EditorUtility.SetDirty(udon);
                run.passengers[i*2+j]=rider;
            }
        }
    }
 }
}
