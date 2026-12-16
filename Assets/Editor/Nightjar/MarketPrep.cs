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
    [MenuItem("Tools/Nightjar/Register Market")]
    static void PrepGill(){
        const string file=GillDir+"/KeelPrint";
        if(!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(file+".asset")){
            var p=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            p.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(file+".cs");
            if(!p.sourceCsScript)throw new Exception(file);
            AssetDatabase.CreateAsset(p,file+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
    [MenuItem("Tools/Nightjar/Save Market")]
    static void SaveGill(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=GillScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find("/"+GillRoot))return;
        Directory.CreateDirectory("Backups/Market");File.Copy(GillScene,"Backups/Market/"+DateTime.UtcNow.Ticks+".unity");
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
    }
 }
}
