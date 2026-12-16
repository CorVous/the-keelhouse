using System;
using UdonSharpEditor;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    [MenuItem("Tools/Nightjar/Prepare cowl")]
    static void PrepareCowl(){
        const string path=DraftDir+"/KeelBreath";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelBreath))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Missing cowl source");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    static Vector3 Jackshaft=>Air(170,49,27.4375f);
    static readonly float meshPhase=Acos(-1.59f/3.6f);
    static Vector3 Crank=>Jackshaft+X*7.58f+DialDir(-meshPhase)*3.6f;
    void CowlDrive(){
        shaftDraft=ChildAt(root,"Jackshaft",Jackshaft);
        GearX(Vector3.zero,2.0625f,12,2.52f,PI/12,gun);
        GearX(X*6.35f,2.4f,24,.67f,-meshPhase,bronze);
        foreach(float x in new[]{0,6.35f}){
            Bar(X*(x-.38f),X*(x+.38f),.74f,bronze,20);
            for(int i=0;i<6;i++)Beam(X*x,X*x+DialDir(i*PI/3)*(x==0?1.48f:1.98f),.38f,.36f,iron);
        }
        Bar(-X*2.08f,X*7.06f,.48f,gun,16);
        Bar(X*7.02f,X*7.23f,.59f,brass,24);
        for(int j=0;j<6;j++){
            var a=X*7.21f+DialDir(j*PI/3)*.366f;
            Bar(a,a+X*.09f,.076f,gun,6);
        }
        DraftPart("Twelve and twenty four",1,false,shaftDraft);
        var controls=ChildAt(root,"Set the wind",Crank);
        driveDraft=ChildAt(controls,"Capstan",Vector3.zero);
        GearX(-X*1.23f,1.2f,12, .65f,PI-meshPhase+PI/12,gun);
        Bar(-X*2.51f,X*.16f,.178f,bronze,18);
        Bar(-X*1.61f,-X*.89f,.863f,bronze,24);
        Eyelet(Vector3.zero,.984f,.103f,.116f,ox,48);
        Eyelet(Vector3.zero,.912f,.048f,.148f,brass,48);
        for(int j=0;j<8;j++){
            var d=DialDir(j*PI/4);
            Beam(d*.121f,d*1.073f,.084f,.081f,bronze);
            Bar(d*.955f,d*1.182f,.051f,wood,10);
        }
        Bar(Y*.81f,Y*.81f+X*.29f,.054f,brass);
        Bar(Y*.81f+X*.07f,Y*.81f+X*.26f,.068f,plank,10);
        DraftPart("Steering spokes",1,false,driveDraft);
        foreach(float d in new[]{-1.88f,2.52f,5.19f}){
            var p=Jackshaft+X*d;
            Block(p-Y*1.57f,1.02f,2.76f,1.36f,seaBlack);
            Eyelet(p,.83f,.319f,1.04f,bronze,24);
            Block(p-Y*2.76f,1.35f,.37f,2.14f,gun);
        }
        Block(Crank-X*2.08f-Y*.68f,.73f,1.38f,.89f,seaBlack);
        Eyelet(Crank-X*2.08f,.382f,.16f,.78f,brass,24);
        // Fixed stand-off rails leave a walkable lower aisle and a reachable crank.
        Rail(Air(174,46.62f,deckH),Air(174,42.43f,deckH));
        Rail(Air(174,46.62f,deckH),Air(177.62f,46.62f,deckH));
        Rail(Air(174,42.43f,deckH),Air(176.62f,42.43f,deckH));
        Block(Air(175.78f,42.74f,25.99f),1.58f,.67f,.187f,deep);
        Lettering("TURN",Air(175.78f,42.63f,25.99f),X,.303f,cream);
        Beam(Air(175.78f,42.74f,deckH),Air(175.78f,42.74f,25.99f),.081f,.09f,gun);
        DraftPart("Pedestal bearings",1);
        var box=controls.gameObject.AddComponent<BoxCollider>();
        box.isTrigger=true;box.size=P(.64f,2.3f,2.31f);box.center=X*.18f;
        var audio=controls.gameObject.AddComponent<AudioSource>();
        audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/Cable strain.wav");
        if(!audio.clip)throw new Exception("Missing sound");
        audio.loop=true;audio.playOnAwake=false;audio.spatialBlend=1;
        audio.minDistance=4;audio.maxDistance=49;audio.rolloffMode=AudioRolloffMode.Linear;
        var drive=UdonSharpUndo.AddComponent<KeelBreath>(controls.gameObject);
        drive.cowl=bowl;drive.shaft=shaftDraft;drive.capstan=driveDraft;drive.gearing=audio;drive.vanes=flagsDraft;
        UdonSharpEditorUtility.CopyProxyToUdon(drive);
        var udon=UdonSharpEditorUtility.GetBackingUdonBehaviour(drive);
        udon.proximity=2.54f;udon.interactText="Turn the air intake";EditorUtility.SetDirty(udon);
    }
 }
}
