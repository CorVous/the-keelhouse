using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    [MenuItem("Tools/Nightjar/Save transit snapshot")]
    static void TransitSave(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=RailScene||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(Tracks))return;
        if(scene.isDirty){
            Directory.CreateDirectory("Backups/Transit");
            File.Copy(RailScene,"Backups/Transit/Transit-"+System.DateTime.UtcNow.Ticks+".unity");
            EditorSceneManager.SaveScene(scene);
        }
    }
    [MenuItem("Tools/Nightjar/Photograph railway")]
    static void RailPhotographs(){
        if(SceneManager.GetActiveScene().path!=RailScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var cam=new GameObject("Yard witness",typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.hideFlags=HideFlags.HideAndDontSave;cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
        var prev=RenderTexture.active;int w=1536,h=864;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        void Shot(string name,Vector3 eye,Vector3 at,float fov=67){
            cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
            cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.06f;
            cam.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
            File.WriteAllBytes(RailOut+"/"+name+".jpg",image.EncodeToJPG(95));
        }
        try{
            Shot("01 Lockwater",P(207,21.2f,91.9f),P(207,21.5f,100),77);
            Shot("02 Departures",P(207,21.17f,100.7f),P(210,21.21f,98.2f),69);
            Shot("03 Boarding",P(209,21.28f,100),P(213,21,100),78);
            Shot("04 Bell",P(213.63f,21.18f,98.41f),P(211.21f,21.14f,98.41f),72);
            Shot("05 Exterior",P(228,26,83),P(207,21,100),57);
            Shot("06 Summit",P(438,1011,1445),P(461,1002,1480),54);
            Shot("07 Lantern",P(285,641.6f,98.1f),P(286,641.6f,90),76);
            Shot("08 Bellows",P(192,100,1554),P(246,74,1510),78);
            Shot("09 Across",P(300,639,145),P(383,513,58),83);
            Shot("10 Refuge survey",P(128,42,1070),P(30,19,960),70);
            Shot("11 Silk",P(315.38f,601.62f,42.34f),P(310.9f,601.9f,38.76f),71);
            Shot("12 From the seat",P(317.5f,601.65f,38),P(693,432,-183),72);
            Shot("13 Approach",P(308,608.74f,61),P(314,601,39),71);
            Shot("14 Hood",P(70,4.54f,707.12f),P(71,3,697),68);
            Shot("15 Spat",P(70,2.94f,699.6f),P(66.8f,3.04f,696.4f),69);
            Shot("16 Tidal reach",P(71,3,696),P(73,3,600),81);
            Shot("17 Chart",P(312.87f,601.52f,40.215f),P(311,601.25f,40.39f),60);
        }finally{RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cam.gameObject);}
    }
 }
}
