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
    [MenuItem("Tools/Nightjar/Ridge bird clay")]
    static void ClayBird(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=RidgeScene)throw new Exception("Open Ridge in Edit mode");
        var k=new Keelhouse();k.PostBirds(true);
        var mesh=new Mesh{name="Post pigeon reference"};
        mesh.SetVertices(k.verts);mesh.SetNormals(k.normals);mesh.SetColors(k.colors);mesh.SetTriangles(k.indices,0);
        var stage=EditorSceneManager.NewPreviewScene();
        var rt=RenderTexture.GetTemporary(1024,1024,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var old=RenderTexture.active;var tex=new Texture2D(2048,2048,TextureFormat.RGB24,false);
        var clay=new Material(Shader.Find("Nightjar/First Voice"));clay.SetFloat("_Study",1);
        try{
            var cam=EditorUtility.CreateGameObjectWithHideFlags("Bird reference",HideFlags.HideAndDontSave,typeof(Camera)).GetComponent<Camera>();
            SceneManager.MoveGameObjectToScene(cam.gameObject,stage);
            cam.scene=stage;cam.enabled=false;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.16f,.16f,.16f);
            cam.orthographic=true;cam.orthographicSize=.232f;cam.aspect=1;cam.nearClipPlane=.01f;cam.farClipPlane=8;
            var g=Mount(null,mesh,clay,Vector3.zero);SceneManager.MoveGameObjectToScene(g,stage);
            var centre=P(-.025f,.138f,0);
            cam.targetTexture=rt;
            for(int i=0;i<4;i++){
                cam.transform.position=centre+new[]{Z,-Z,Y,X}[i]*2;
                cam.transform.LookAt(centre,i==2?X:Y);
                cam.Render();RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,1024,1024),1024*(i%2),1024*(1-i/2));
            }
            tex.Apply();File.WriteAllBytes(RidgeOut+"/Pigeon clay.png",tex.EncodeToPNG());cam.targetTexture=null;
        }finally{
            EditorSceneManager.ClosePreviewScene(stage);RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(mesh);Object.DestroyImmediate(tex);Object.DestroyImmediate(clay);
        }
    }
 }
}
