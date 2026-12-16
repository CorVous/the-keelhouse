using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string DialScene="Assets/Scenes/Keelhouse Dial.unity",DialOut=Out+"/Dial",AlmanacDir=Dir+"/Dial",DialRoot="The Tide Office";
    [MenuItem("Tools/Nightjar/Prepare Dial")]
    static void PrepareDial(){
        const string path=AlmanacDir+"/KeelAlmanac";
        if(!UdonSharpEditor.UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelAlmanac))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset")){
            var program=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            program.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!program.sourceCsScript)throw new Exception("Almanac missing");
            AssetDatabase.CreateAsset(program,path+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save Dial snapshot")]
    static void SaveDial(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=DialScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/"+DialRoot))return;
        Directory.CreateDirectory("Backups/Dial");File.Copy(DialScene,"Backups/Dial/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Dial save failed");
    }
 }
}
