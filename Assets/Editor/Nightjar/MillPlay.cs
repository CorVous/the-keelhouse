using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.SDKBase;
using VRC.Udon;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string BlindTestKey="Nightjar.BlindTest";
    static double testBegan,nextBlind;
    static int blindStage;
    static float closestPitch,lowestStone,strokeErr,matErr,wheelAngle,gearErr;
    static bool heardRope,endedSound;
    [MenuItem("Tools/Nightjar/Exercise blind")]
    static void StartBlindTest(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=MillScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1)
            throw new Exception("Open saved Moth House");
        SessionState.SetBool(BlindTestKey,true);EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void ArmBlindTest(){
        EditorApplication.playModeStateChanged-=WatchBlind;EditorApplication.playModeStateChanged+=WatchBlind;
    }
    static void WatchBlind(PlayModeStateChange change){
        if(!SessionState.GetBool(BlindTestKey,false))return;
        if(change==PlayModeStateChange.EnteredPlayMode){
            testBegan=EditorApplication.timeSinceStartup;nextBlind=blindStage=0;
            closestPitch=90;lowestStone=10;strokeErr=matErr=wheelAngle=gearErr=0;
            heardRope=endedSound=false;EditorApplication.update+=SampleBlind;
        }
        if(change==PlayModeStateChange.ExitingPlayMode||change==PlayModeStateChange.EnteredEditMode){
            EditorApplication.update-=SampleBlind;SessionState.EraseBool(BlindTestKey);
        }
    }
    static void SampleBlind(){
        double t=EditorApplication.timeSinceStartup-testBegan;
        if(!EditorApplication.isPlaying||t<nextBlind)return;
        nextBlind=t+.083;
        try{
            var mill=GameObject.Find(MillRoot).transform;
            var handle=mill.Find("Blind handle");
            var controller=handle.GetComponent<UdonBehaviour>();
            var pivot=mill.Find("Sun trunnion");
            var bob=mill.Find("Balance guides/Stone");
            var wheel=handle.Find("Capstan");
            bool player=Utilities.IsValid(Networking.LocalPlayer);
            float angle=pivot.localEulerAngles.z;float y=bob.localPosition.y;
            bool sound=handle.GetComponent<AudioSource>().isPlaying;
            if(t>4&&player&&blindStage==0){
                Networking.LocalPlayer.TeleportTo(Mill(-1,.13f,-11.22f),Quaternion.identity);
                blindStage=1;
            }
            if(blindStage==1&&t>5.5&&Vector3.Distance(Networking.LocalPlayer.GetPosition(),handle.position)<2.67f){
                controller.Interact();blindStage=2;
            }
            if(blindStage>=2){
                float phase=(62-angle)/45;
                float value=mill.Find("Mill Footworn boards").GetComponent<Renderer>().sharedMaterial.GetFloat("_Pitch");
                matErr=Max(matErr,Abs(value-angle));strokeErr=Max(strokeErr,Abs(y-(7.4f-phase*5.4f)));
                gearErr=Max(gearErr,Abs(DeltaAngle(mill.Find("Idler").localEulerAngles.z,phase*180)));
                closestPitch=Min(closestPitch,angle);lowestStone=Min(lowestStone,y);
                wheelAngle=Max(wheelAngle,Quaternion.Angle(wheel.localRotation,Quaternion.identity));heardRope|=sound;
                if(blindStage==2&&angle<17.005f&&!sound){controller.Interact();blindStage=3;}
                if(blindStage==3&&angle>61.996f&&!sound){blindStage=4;endedSound=true;}
            }
            bool pass=blindStage==4&&closestPitch<17.01f&&lowestStone<2.01f&&wheelAngle>120&&strokeErr<.01f&&matErr<.01f&&gearErr<.05f&&heardRope&&endedSound;
            File.WriteAllText(MillOut+"/Playtest.txt",$"ClientSim {t:F2} s. Local player {player}. Phase {blindStage}/4. Pass {pass}.\n"+
                $"Minimum pitch {closestPitch:F3} deg, returned {angle:F3} deg. Stone low {lowestStone:F3} m, final {y:F3} m. Wheel deflection {wheelAngle:F2} deg.\n"+
                $"Max weight error {strokeErr:F4} m, idler error {gearErr:F4} deg, shader error {matErr:F4} deg. Heard rope {heardRope}, stopped {endedSound}.");
            if(blindStage==4||t>55)EditorApplication.isPlaying=false;
        }catch(Exception ex){Debug.LogException(ex);EditorApplication.update-=SampleBlind;EditorApplication.isPlaying=false;}
    }
 }
}
