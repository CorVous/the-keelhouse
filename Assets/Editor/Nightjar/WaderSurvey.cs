using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string WaScene="Assets/Scenes/Keelhouse Waders.unity",WaOut=Out+"/Waders",
        WaName="The waders' road",WaDir=Dir+"/Waders";
    const float waCell=.625f;
    [MenuItem("Tools/Nightjar/Survey waders")]
    static void WaSite(){
        HpClean();
        var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=HpScene&&s.path!=WaScene)throw new Exception("Expected Trials, Harp or Waders");
        Directory.CreateDirectory(WaOut);
        if(!AssetDatabase.IsValidFolder(WaDir))AssetDatabase.CreateFolder(Dir,"Waders");
        if(!File.Exists(WaScene)&&!AssetDatabase.CopyAsset(HpScene,WaScene))throw new Exception("Harp copy");
        if(s.path!=WaScene)EditorSceneManager.OpenScene(WaScene);
        if(GameObject.Find("/"+WaName))throw new Exception("Baseline already measured");
        WaSurvey("Original");
    }
    static void WaSurvey(string suffix){
        Physics.SyncTransforms();
        var old=GameObject.Find("/"+FlName).transform;
        string folder=WaOut+"/"+suffix;
        Directory.CreateDirectory(folder);
        var rows=new List<string>{"Bay\tX0\tZ0\tHeight\tPitch\tWidth\tDepth\tSamples\tFree"};
        for(int i=0;i<12;i++){
            var tag=(i<6?"Basin ":"Sea fan ")+(i%6+1);
            var mesh=old.Find("Stairs "+tag+" shale").GetComponent<MeshCollider>();
            var b=mesh.bounds;var vertices=mesh.sharedMesh.vertices;var idx=mesh.sharedMesh.triangles;
            float y=flLevel[i%6]-.39f;
            if(Abs(b.max.y-y)>.005f||Abs(b.min.y-y)>.005f)throw new Exception(tag+" depth");
            int x0=FloorToInt(b.min.x)-1,z0=FloorToInt(b.min.z)-1;
            int w=CeilToInt((b.max.x-x0)/waCell)+2,h=CeilToInt((b.max.z-z0)/waCell)+2;
            var bits=new byte[w*h];
            Vector2 Pix(Vector3 v)=>new Vector2((v.x-x0)/waCell,(v.z-z0)/waCell);
            float Cross2(Vector2 v,Vector2 u)=>v.x*u.y-v.y*u.x;
            for(int j=0;j<idx.Length;j+=3){
                var a=Pix(vertices[idx[j]]);var c=Pix(vertices[idx[j+1]]);var d=Pix(vertices[idx[j+2]]);
                int minX=CeilToInt(Min(a.x,Min(c.x,d.x))),maxX=FloorToInt(Max(a.x,Max(c.x,d.x)));
                int minZ=CeilToInt(Min(a.y,Min(c.y,d.y))),maxZ=FloorToInt(Max(a.y,Max(c.y,d.y)));
                float det=Cross2(c-a,d-a);
                if(Abs(det)<.000001f)continue;
                for(int z=minZ;z<=maxZ;z++)for(int x=minX;x<=maxX;x++){
                    var p=new Vector2(x,z)-a;
                    float u=Cross2(p,d-a)/det,v=Cross2(c-a,p)/det;
                    if(u>=-1e-5f&&v>=-1e-5f&&u+v<=1.00001f)bits[z*w+x]=1;
                }
            }
            int wet=0,free=0;
            for(int j=0;j<bits.Length;j++){
                if(bits[j]==0)continue;
                wet++;
                var p=P(x0+(j%w)*waCell,y,z0+(j/w)*waCell);
                if(Physics.CheckCapsule(p+Y*.43f,p+Y*1.49f,.37f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                bits[j]=2;free++;
            }
            rows.Add($"{i}\t{x0}\t{z0}\t{y:F3}\t{waCell}\t{w}\t{h}\t{wet}\t{free}");
            File.WriteAllBytes(folder+"/"+i+".bin",bits);
        }
        File.WriteAllLines(folder+"/Pools.tsv",rows);
        Debug.Log("Waders wet floor survey "+suffix);
    }
 }
}
