using UnityEngine;
using UnityEditor;
using UdonSharpEditor;
using System;
using static UnityEngine.Mathf;
using Station=VRC.SDK3.Components.VRCStation;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    [MenuItem("Tools/Nightjar/Prepare counterlift")]
    static void RegisterLift(){
        string path=RailDir+"/KeelCounterlift";
        if(!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var asset=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            asset.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!asset.sourceCsScript)throw new Exception("No lift script");
            AssetDatabase.CreateAsset(asset,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
        AssetDatabase.SaveAssets();
    }
    static readonly int[] axisAngle={114,180,246,60,132,44,354,328,110,282,224};
    static readonly int[] axisRadius={46,43,46,35,46,46,43,46,46,49,46};
    static Vector3 Ax(int i)=>Rad(axisAngle[i]*Deg2Rad);
    Mesh cabinA,cabinB,wire,capstan,railGate,frameGate,indicator,litFlag,flipBoard;
    void CageMeshes(){
        Mesh Cabin(bool up){
            var col=up?H("297375"):H("A9422B");
            Block(Y*-.16f,3.45f,.32f,3.48f,gun);
            for(int j=-6;j<=6;j++)Block(X*j*.26f-Y*.029f,.248f,.061f,3.39f,j%2==0?plank:umber);
            Block(Y*2.96f,3.5f,.24f,3.52f,col);
            Block(Y*3.19f,2.04f,.23f,2.51f,bronze);
            Bar(Y*3.22f,Y*3.75f,.33f,gun,10);
            Block(Y*3.665f,1.31f,.188f,.361f,bronze);
            Block(Y*2.792f,.72f,.146f,1.8f,lamp);
            foreach(int s in sides){
                var q=Z*s*1.64f;
                Beam(q-X*1.62f+Y*.405f,q+X*1.61f+Y*.405f,.12f,.834f,col);
                Beam(q-X*1.62f+Y*.894f,q+X*1.61f+Y*.894f,.18f,.124f,brass);
                Bar(q+Y*.85f,q+Y*2.95f,.044f,brass,8);
                foreach(int r in sides){
                    var f=q+X*r*1.623f;
                    Bar(f,f+Y*2.96f,.101f,cream,8);
                    Beam(f+Y*3.01f,Y*3.54f,.117f,.14f,bronze);
                    Beam(f+Y*2.19f,f-X*r*.66f+Y*2.92f,.082f,.096f,wood);
                }
                var button=q*.828f-X*1.615f;
                Block(button+Y*1.24f,.16f,2.48f,.488f,deep);
                Bar(button-X*.127f+Y*1.22f,button+X*.127f+Y*1.22f,.161f,gilt,14);
                foreach(int r in sides)Lettering("RING",button+Y*1.621f+X*.093f*r,Z*r,.132f,cream);
            }
            Block(X*1.623f+Y*.39f,.137f,.798f,3.28f,col);
            Block(X*1.623f+Y*.86f,.19f,.163f,3.32f,bronze);
            for(int j=-2;j<=2;j++)Bar(P(1.62f,.89f,j*.54f),P(1.62f,2.91f,j*.54f),.026f,brass,6);
            Block(P(-1.602f,2.673f,0),.158f,.354f,3.42f,deep);
            Lettering("RING FOR NEXT",P(-1.693f,2.661f,0),-Z,.182f,gilt);
            return WorksMesh(up?"Tern car":"Oyster car");
        }
        cabinA=Cabin(true);cabinB=Cabin(false);
        foreach(int s in sides)Bar(X*s*.46f,X*s*.46f-Y,.068f,gun,7);
        wire=WorksMesh("Double falls");
        foreach(int s in sides){
            var q=X*s*.46f;
            Eyelet(q,2.16f,.19f,.34f,bronze,32);
            Bar(q-X*.31f,q+X*.31f,.34f,gilt,12);
            for(int j=0;j<8;j++)Beam(q,q+2*P(0,Sin(j*PI/4),Cos(j*PI/4)),.11f,.14f,copper);
        }
        capstan=WorksMesh("Crown sheave");
        foreach(float h in new[]{.18f,.58f,1.02f})Block(Y*h,.072f,.074f,2.12f,bronze);
        foreach(int s in sides)Block(Z*s*1.03f+Y*.599f,.083f,.946f,.098f,gun);
        railGate=WorksMesh("Car grille");
        Block(Y*.34f,.079f,.693f,2.09f,glaze);
        Block(Y*.745f,.114f,.125f,2.12f,gilt);
        frameGate=WorksMesh("Landing screen");
        Block(Vector3.zero,.118f,.083f,.26f,lamp);
        indicator=WorksMesh("Position light");
        Block(Vector3.zero,.21f,.203f,.38f,H("F24929"));litFlag=WorksMesh("Next landing");
        // The second face is mounted upside down on the back of the same axle.
        Block(Vector3.zero,.129f,.536f,2.85f,deep);
        Bar(-Z*1.721f,Z*1.721f,.046f,bronze);
        for(int back=0;back<2;back++){
            int start=verts.Count;
            var sign=-X*.077f;
            var face=back==0?blueLamp:lamp;
            Lettering(back==0?"TO RIM":"TO BASE",sign-Z*.19f,-Z,.295f,face);
            var head=sign+Z*.996f;
            var tip=head+Y*.166f;
            float dir=back==0?1:-1;
            Beam(head-Y*.167f,tip,.032f,.055f,face);
            foreach(int s in sides)Beam(head+Y*(.164f*dir),head+Z*.154f*s,.042f,.052f,face);
            if(back==1){
                var flip=Quaternion.AngleAxis(180,Z);
                for(int j=start;j<verts.Count;j++){verts[j]=flip*verts[j];normals[j]=flip*normals[j];}
            }
        }
        flipBoard=WorksMesh("Next direction");
    }
    void LiftMachine(int i){
        var x=Ax(i);var z=Vector3.Cross(x,Y);
        var p=Well(i)+x*axisRadius[i];
        float height=Lip(i)-stages[i];
        InstallCounterlift("Lift "+(i+1).ToString("00"),p,z,height,i*14,CoachPaint());
        foreach(int s in sides){
            var guide=p+z*4.45f*s;
            Beam(guide-Y*3,guide+Y*(height+9.2f),.241f,.34f,iron);
            for(float y=10;y<height-8;y+=33){
                float reach=Max(2,57-axisRadius[i]);
                Beam(guide+Y*y,guide+Y*y+x*reach,.32f,.42f,slate);
                Beam(guide+Y*y,guide+Y*(y+3.61f)+x*reach,.16f,.22f,bronze);
            }
            Beam(guide+Y*(height+9.2f),p+Y*(height+9.2f),.43f,.52f,gun);
        }
        var head=p+Y*(height+8.88f);
        Bar(head-x*1.28f,head+x*1.28f,.182f,gun);
        foreach(int s in sides)foreach(int j in sides)Beam(head+x*s*1.06f,p+Y*(height+5.23f)+z*j*4,.28f,.31f,iron);
        FinishPart(calls[i]+" guides",2);
    }
    // The front grille and the landing screen share one plane of contact
    // across the sill. GuardSill handles passengers during closing.
    internal static void FitCounterliftRails(Transform car,Transform grille){
        void Guard(Transform host,Vector3 center,Vector3 size){
            var box=host.gameObject.AddComponent<BoxCollider>();
            box.center=center;
            box.size=size;
        }
        Guard(car,new Vector3(1.623f,.47075f,0),new Vector3(.19f,.9415f,3.10f));
        foreach(float d in new[]{-1f,1f}){
            Guard(car,new Vector3(-.005f,.478f,d*1.64f),new Vector3(3.23f,.956f,.18f));
            Guard(car,new Vector3(-1.615f,1.24f,d*1.358f),new Vector3(.16f,2.48f,.488f));
        }
        Guard(grille,new Vector3(-.16f,.53f,0),new Vector3(.154f,1.04f,2.158f));
    }
    internal static void FitCounterliftScreen(BoxCollider screen){
        screen.center=new Vector3(.157f,.53f,0);
        screen.size=new Vector3(.154f,1.04f,2.158f);
    }
    void InstallCounterlift(string label,Vector3 p,Vector3 z,float height,float phase,Material paint){
        var shaft=ChildAt(root,label,p);
        shaft.rotation=Quaternion.LookRotation(z);
        if(!paint)throw new Exception("Missing lift enamel");
        var drive=UdonSharpUndo.AddComponent<KeelCounterlift>(shaft.gameObject);
        drive.height=height;drive.travel=Ceil(height*.5f/19.5f+9);drive.phase=phase;
        drive.cars=new Transform[2];drive.falls=new Transform[2];drive.carDoors=new Transform[2];drive.riders=new KeelPassenger[4];
        drive.sheave=Mount(ChildAt(shaft,"Headstock",Y*(height+8.88f)),capstan,paint,Vector3.zero).transform;
        drive.motors=new AudioSource[2];drive.markers=new Transform[8];drive.shutters=new Transform[6];
        for(int j=0;j<2;j++){
            float h=j*height;float lane=j==0?-2.08f:2.08f;
            var car=Mount(shaft,j==0?cabinA:cabinB,paint,P(0,h,lane)).transform;
            drive.cars[j]=car;drive.motors[j]=CarSound(car,"Electric bogie",true);
            var floor=car.gameObject.AddComponent<BoxCollider>();floor.center=-Y*.135f;floor.size=P(3.38f,.27f,3.36f);
            var pulley=Mount(shaft,wire,paint,P(0,height+8.88f,lane)).transform;
            pulley.localScale=P(1,height+5.19f-h,1);drive.falls[j]=pulley;
            var door=ChildAt(car,"Shutter",X*-1.58f);
            drive.carDoors[j]=Mount(door,railGate,paint,Vector3.zero).transform;
            FitCounterliftRails(car,drive.carDoors[j]);
            for(int k=0;k<2;k++){
                float side=k==0?-1.36f:1.36f;
                var grip=ChildAt(car,"Cord "+k,P(-1.598f,1.32f,side));
                var box=grip.gameObject.AddComponent<BoxCollider>();box.size=P(.41f,1.08f,.51f);box.isTrigger=true;
                var station=grip.gameObject.AddComponent<Station>();
                station.PlayerMobility=Station.Mobility.Immobilize;station.seated=false;station.disableStationExit=false;
                station.stationEnterPlayerLocation=ChildAt(car,"Stand "+k,P(.39f,.022f,side*.54f),-90);
                station.stationExitPlayerLocation=ChildAt(car,"Platform "+k,P(-2.78f,.08f,0),-90);
                var handle=UdonSharpUndo.AddComponent<KeelPassenger>(grip.gameObject);
                handle.seat=station;handle.bell=CarSound(grip,"Conductor bell",false);
                handle.exitPoint=station.stationExitPlayerLocation;handle.flag=Mount(grip,litFlag,paint,Y*.69f);handle.flag.SetActive(false);
                UdonSharpEditorUtility.CopyProxyToUdon(handle);
                var runtime=UdonSharpEditorUtility.GetBackingUdonBehaviour(handle);
                runtime.proximity=3.3f;runtime.interactText="Ride / ring for next landing";EditorUtility.SetDirty(runtime);
                drive.riders[j*2+k]=handle;
            }
            for(int level=0;level<3;level++){
                var landing=ChildAt(shaft,"Landing "+level+" bay "+j,P(-1.897f,level*height*.5f,lane));
                var panel=Mount(landing,frameGate,paint,Vector3.zero);
                var col=panel.AddComponent<BoxCollider>();FitCounterliftScreen(col);
                drive.shutters[2*level+j]=panel.transform;
                var mount=ChildAt(landing,"Staff",P(-.42f,.56f,1.64f*(j==0?-1:1)));
                drive.markers[level*2+j]=Mount(mount,indicator,paint,Y*(j*1.54f)).transform;
                if(level==1){
                    var board=Mount(landing,flipBoard,paint,P(-.46f,2.592f,0)).transform;
                    board.localRotation=Quaternion.AngleAxis(180*j,Z);drive.markers[6+j]=board;
                }
            }
        }
        UdonSharpEditorUtility.CopyProxyToUdon(drive);EditorUtility.SetDirty(UdonSharpEditorUtility.GetBackingUdonBehaviour(drive));
    }
 }
}
