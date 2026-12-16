using System;
using UnityEngine;
using UnityEditor;
using UdonSharpEditor;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    [MenuItem("Tools/Nightjar/Prepare rail scripts")]
    static void CompileRail(){
        foreach(var type in new[]{typeof(KeelRailway),typeof(KeelPassenger)}){
            var asset=UdonSharpEditorUtility.GetUdonSharpProgramAsset(type);
            if(asset)continue;
            string p=RailDir+"/"+type.Name;
            if(AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(p+".asset"))continue;
            asset=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            asset.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(p+".cs");
            if(!asset.sourceCsScript)throw new Exception(type.Name+" is missing");
            AssetDatabase.CreateAsset(asset,p+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
 }
}
