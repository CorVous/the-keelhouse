using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.SDKBase;

namespace Nightjar
{
    internal sealed partial class Keelhouse
    {
        const string RideKey="Nightjar.Passage.Ride";
        static double started, nextSample, boardTime, nextReport;
        static float lowest, highest, mismatch, lineError, firstHeight, riderTravel, dockError;
        static int audioPlaying;
        static bool boarded, sawPassenger, arrived;
        static Transform freight;
        [MenuItem("Tools/Nightjar/Test passage lift")]
        static void TestRide(){
            if(SceneManager.GetActiveScene().path!=Study||SceneManager.sceneCount!=1||
                EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(Hub))
                throw new InvalidOperationException("Open only the passage in Edit mode.");
            SessionState.SetBool(RideKey,true);
            EditorApplication.isPlaying=true;
        }
        [InitializeOnLoadMethod]
        static void ObserveMode(){
            EditorApplication.playModeStateChanged-=OnRideMode;
            EditorApplication.playModeStateChanged+=OnRideMode;
        }
        static void OnRideMode(PlayModeStateChange mode){
            if(!SessionState.GetBool(RideKey,false))return;
            if(mode==PlayModeStateChange.EnteredPlayMode){
                started=EditorApplication.timeSinceStartup;
                nextSample=nextReport=0;
                lowest=100;highest=-100;
                mismatch=lineError=riderTravel=dockError=0;
                audioPlaying=0;boarded=sawPassenger=arrived=false;freight=null;
                EditorApplication.update+=SampleHoist;
            }
            if(mode==PlayModeStateChange.ExitingPlayMode||mode==PlayModeStateChange.EnteredEditMode){
                EditorApplication.update-=SampleHoist;
                SessionState.EraseBool(RideKey);
            }
        }
        static void SampleHoist(){
            double t=EditorApplication.timeSinceStartup-started;
            if(t<nextSample||!EditorApplication.isPlaying)return;
            nextSample=t+.1;
            try{
                if(!freight)freight=GameObject.Find(Hub).transform.Find("22 Freight car");
                var group=freight.parent;
                var h=freight.localPosition.y;
                var player=Networking.LocalPlayer;
                bool valid=Utilities.IsValid(player);
                if(t>3){
                    lowest=Mathf.Min(lowest,h); highest=Mathf.Max(highest,h);
                    mismatch=Mathf.Max(mismatch,Mathf.Abs(h+group.Find("23 Iron balance").localPosition.y-35.6f));
                    lineError=Mathf.Max(lineError,Mathf.Abs(group.Find("24 Car falls").localScale.y+group.Find("25 Balance falls").localScale.y-36.68f));
                    var program=freight.GetComponent<VRC.Udon.UdonBehaviour>();
                    if(valid&&program!=null&&!boarded&&!program.DisableInteractive&&(h<=3.601f||h>=28.754f)){
                        firstHeight=h;boardTime=t;boarded=true;
                        program.Interact();
                    }
                    if(valid&&boarded&&t-boardTime>1){
                        var pos=player.GetPosition();
                        dockError=Vector3.Distance(pos,freight.Find("Stand here").position);
                        if(dockError<.35f){
                            sawPassenger=true;
                            riderTravel=Mathf.Max(riderTravel,Mathf.Abs(pos.y-firstHeight));
                        }
                        if(Mathf.Abs(h-firstHeight)>25.154f&&riderTravel>25f&&
                           program.GetProgramVariable("inCar") is bool occupied&&!occupied)arrived=true;
                    }
                }
                bool end=t>=75||(arrived&&t-boardTime>=32);
                if(t>=nextReport||end){
                    nextReport=t+1;
                    audioPlaying=Math.Max(audioPlaying,group.GetComponentsInChildren<AudioSource>().Count(s=>s.isPlaying));
                    File.WriteAllText(Files+"/Playtest.txt",
                        $"Unity Play Mode {t:F1} seconds, complete={end}, LocalPlayer={valid}\n"+
                        $"Car y={h:F3}, observed range {lowest:F3} to {highest:F3} m\n"+
                        $"Max counterweight error {mismatch:F5} m, cable sum error {lineError:F5} m\n"+
                        $"Interaction called={boarded} at {firstHeight:F3} m, rider detected={sawPassenger}, rider travel={riderTravel:F3} m, current station distance={dockError:F3} m, exited at destination={arrived}\n"+
                        $"Concurrent passage loops={audioPlaying}\n");
                }
                if(end)EditorApplication.isPlaying=false;
            }catch(Exception e){
                Debug.LogException(e);
                EditorApplication.isPlaying=false;
                EditorApplication.update-=SampleHoist;
            }
        }
    }
}
