using System;
using UnityEditor;
using UnityEngine;
using UdonSharpEditor;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string ChoirDir=Dir+"/Chorus", ChoirOut=Out+"/Chorus", ChoirScene="Assets/Scenes/Keelhouse Chorus.unity", ChoirRoot="The eleven voices";
    [MenuItem("Tools/Nightjar/Prepare stops")]
    static void CompileStops(){
        foreach(var type in new[]{typeof(KeelChorus),typeof(KeelKey)}){
            string path=ChoirDir+"/"+type.Name;
            if(AssetDatabase.LoadAssetAtPath<UdonSharp.UdonSharpProgramAsset>(path+".asset"))continue;
            var asset=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
            asset.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(path+".cs");
            if(!asset.sourceCsScript)throw new Exception(path);
            AssetDatabase.CreateAsset(asset,path+".asset");
        }
        for(int i=1;i<=11;i++){
            var imp=AssetImporter.GetAtPath(ChoirDir+"/Voice "+i.ToString("00")+".wav") as AudioImporter;
            if(!imp)throw new Exception("Missing recording "+i);
            var settings=imp.defaultSampleSettings;
            settings.compressionFormat=AudioCompressionFormat.Vorbis;
            settings.quality=.65f;settings.loadType=AudioClipLoadType.CompressedInMemory;
            if(imp.defaultSampleSettings.loadType!=settings.loadType){imp.defaultSampleSettings=settings;imp.SaveAndReimport();}
        }
        UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
    }
 }
}
