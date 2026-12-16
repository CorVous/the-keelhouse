using UnityEngine;
using UnityEditor;
using UdonSharpEditor;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    [MenuItem("Tools/Nightjar/Prepare wing program")]
    static void PrepareWing(){
        const string p="Assets/Nightjar/Keelhouse/Moth House/KeelShade";
        if(!UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelShade))&&!AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(p+".asset")){
            var asset=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            asset.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(p+".cs");
            if(!asset.sourceCsScript)throw new System.Exception("No wing source");
            AssetDatabase.CreateAsset(asset,p+".asset");
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
 }
}
