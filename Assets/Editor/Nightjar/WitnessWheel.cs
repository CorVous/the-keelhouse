using System;
using UdonSharpEditor;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    [MenuItem("Tools/Nightjar/Prepare flywheel")]
    static void PrepareFlywheel(){
        const string path=WitnessDir+"/KeelFlywheel";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelFlywheel))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Missing wheel source");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    void ThrowingWheel(Vector3 p){
        var baseFrame=ChildAt(root,"Kick wheel",p);
        var axle=ChildAt(baseFrame,"Spindle and clay",Vector3.zero);
        var zero=Vector3.zero;
        Bar(zero+Y*.096f,Y*.894f,.065f,bronze,14);
        Bar(Y*.11f,Y*.2f,.496f,wood,32);
        Bar(Y*.123f,Y*.177f,.505f,iron,32);
        Bar(Y*.871f,Y*.903f,.402f,gun,32);
        for(int i=0;i<12;i++){
            var a=Rad(i*PI/6);
            Beam(a*.099f+Y*.906f,a*.397f+Y*.906f,.023f,.006f,i%4==1?glaze:bronze);
            Bar(a*.37f+Y*.198f,a*.37f+Y*.211f,.023f,brass,6);
        }
        for(int i=0;i<19;i++){
            float h=.904f+i*.018f,r=.182f+.048f*Sin(PI*i/13f);
            RingAt(Y*h,r,.026f,i%5==0?copper:umber,32);
            var a=Y*h+Rad(i*.23f)*r;
            Bar(a,a+Rad(i*.23f)*.019f,.018f,pearl,8);
        }
        Bar(Y*.903f,Y*.921f,.177f,umber,24);
        FireWheelMesh(axle);
        var hit=baseFrame.gameObject.AddComponent<BoxCollider>();hit.isTrigger=true;
        hit.center=Y*.766f;hit.size=P(1.03f,1.05f,1.03f);
        var sound=baseFrame.gameObject.AddComponent<AudioSource>();
        sound.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/Cable strain.wav");
        if(!sound.clip)throw new Exception("Bearing sound");
        sound.loop=true;sound.playOnAwake=false;sound.spatialBlend=1;sound.volume=0;
        sound.minDistance=1.3f;sound.maxDistance=7;sound.rolloffMode=AudioRolloffMode.Linear;
        var drive=UdonSharpUndo.AddComponent<KeelFlywheel>(baseFrame.gameObject);
        drive.axle=axle;drive.hub=sound;UdonSharpEditorUtility.CopyProxyToUdon(drive);
        var udon=UdonSharpEditorUtility.GetBackingUdonBehaviour(drive);
        udon.proximity=2.3f;udon.interactText="Kick the flywheel";EditorUtility.SetDirty(udon);
    }
    GameObject FireWheelMesh(Transform pivot){
        return Mount(pivot,WorksMesh("Witness Flywheel"),fireClay[4],Vector3.zero);
    }
 }
}
