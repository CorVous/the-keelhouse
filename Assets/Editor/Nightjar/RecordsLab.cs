using System.IO;
using System.Linq;
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string SurfaceFile=ChoirDir+"/Tide surface.png";
    static Color32[] DataPlane(string source){
        var image=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
        try{
            if(!image.LoadImage(File.ReadAllBytes(source))||image.width!=2048||image.height!=2048)
                throw new Exception("Map must match the 2048 square orthographic sheet.");
            return image.GetPixels32();
        }finally{Object.DestroyImmediate(image);}
    }
    static Texture2D PackInlay(){
        const int w=2048;
        var dir=ChoirOut+"/Source maps/";
        var mask=DataPlane(dir+"Material.jpeg");
        var height=DataPlane(dir+"Relief.jpeg");
        var normal=DataPlane(dir+"Camera.jpeg");
        var pixels=new Color32[w*w];
        byte Encode(float a)=>(byte)Clamp(RoundToInt(a*255),0,255);
        int[] counts=new int[5];
        int limited=0;
        for(int k=0;k<pixels.Length;k++){
            var m=mask[k];var n=normal[k];
            // Nearest of black, red, green, blue or white. Do not filter class IDs.
            int hi=Max(m.r,Max(m.g,m.b));
            int id=hi<128?0:m.r+m.g+m.b-hi>255?4:hi==m.r?1:hi==m.g?2:3;
            counts[id]++;
            float metal=id==1?.88f:id==2?.073f:.014f;
            float polish=id==1?.62f:id==2?.82f:id==3?.47f:id==4?.21f:.27f;
            float x=0,y=0;
            if(id>0&&k>w*2&&k<pixels.Length-w*2){
                // Residual slope only. A hard silhouette must not wrap light from a
                // neighbouring pixel across an edge that is already real geometry.
                float gx=(height[k-1].r-height[k+1].r)*.0041f+(height[k-2].r-height[k+2].r)*.00165f;
                float gy=(height[k-w].r-height[k+w].r)*.0041f+(height[k-w*2].r-height[k+w*2].r)*.00165f;
                float strength=.00178f*Clamp01((n.b-119)*.013f);
                x=gx+(128-n.r)*strength;
                y=gy+(n.g-128)*strength;
                float d=Sqrt(x*x+y*y);
                if(d>.315f){x*=.315f/d;y*=.315f/d;limited++;}
            }
            pixels[k]=new Color32(Encode(.5f+.5f*x),Encode(.5f+.5f*y),Encode(metal),Encode(polish));
        }
        var packed=new Texture2D(w,w,TextureFormat.RGBA32,false,true);
        packed.SetPixels32(pixels);packed.Apply();
        File.WriteAllBytes(SurfaceFile,packed.EncodeToPNG());Object.DestroyImmediate(packed);
        AssetDatabase.ImportAsset(SurfaceFile,ImportAssetOptions.ForceSynchronousImport);
        var imp=(TextureImporter)AssetImporter.GetAtPath(SurfaceFile);
        imp.sRGBTexture=false;imp.alphaSource=TextureImporterAlphaSource.FromInput;imp.alphaIsTransparency=false;
        imp.wrapMode=TextureWrapMode.Clamp;imp.mipmapEnabled=true;imp.anisoLevel=4;imp.maxTextureSize=2048;
        var desktop=imp.GetPlatformTextureSettings("Standalone");
        desktop.name="Standalone";desktop.overridden=true;desktop.format=TextureImporterFormat.BC7;desktop.maxTextureSize=2048;
        imp.SetPlatformTextureSettings(desktop);imp.SaveAndReimport();
        var map=AssetDatabase.LoadAssetAtPath<Texture2D>(SurfaceFile);
        File.WriteAllText(ChoirOut+"/Surface test.txt","Pixel counts for void, metal, enamel, bone and matte surfaces "+string.Join(", ",counts)+
            $"\nSlope limited at {limited} pixels. {map.width} x {map.height}, {map.format}, {map.mipmapCount} mip levels. Linear {!imp.sRGBTexture}.");
        return map;
    }
    [MenuItem("Tools/Nightjar/Inspect surface response")]
    static void FinishSurface(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().path!=ChoirScene)return;
        var shader=Shader.Find("Nightjar/Tidal inlay");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check inlay shader");
        var map=PackInlay();
        var mat=RecordPaint();var trial=new Material(shader);
        trial.mainTexture=mat.mainTexture;trial.SetTexture("_Surface",map);
        var stage=EditorSceneManager.NewPreviewScene();var old=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(1536,1536,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var tex=new Texture2D(1536,1536,TextureFormat.RGB24,false);
        try{
            var cam=EditorUtility.CreateGameObjectWithHideFlags("Surface test",HideFlags.HideAndDontSave,typeof(Camera)).GetComponent<Camera>();
            SceneManager.MoveGameObjectToScene(cam.gameObject,stage);cam.scene=stage;
            cam.enabled=false;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.055f,.066f,.072f);
            cam.orthographic=true;cam.orthographicSize=1;cam.aspect=1;cam.nearClipPlane=.01f;cam.farClipPlane=45;
            cam.transform.position=X*4;cam.transform.LookAt(Vector3.zero);cam.targetTexture=rt;
            for(int i=0;i<4;i++){
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+tableNames[i]+".asset");
                var g=Mount(null,mesh,trial,TilePos(i));SceneManager.MoveGameObjectToScene(g,stage);
            }
            void View(int index,float amount,Vector3 light){
                trial.SetFloat("_Amount",amount);trial.SetVector("_Rake",light);cam.Render();RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,1536,1536),0,0);tex.Apply();
                File.WriteAllBytes(ChoirOut+"/"+index+" Relief.jpg",tex.EncodeToJPG(97));
            }
            View(70,0,P(.25f,.27f,-1));View(71,1,P(.25f,.27f,-1));View(72,1,P(.25f,-.27f,1));
        }finally{
            EditorSceneManager.ClosePreviewScene(stage);RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(tex);Object.DestroyImmediate(trial);
        }
    }
    [MenuItem("Tools/Nightjar/Fit surface response")]
    static void UseRecords(){
        var mat=RecordPaint();var pigment=mat.mainTexture;
        var map=AssetDatabase.LoadAssetAtPath<Texture2D>(SurfaceFile);
        if(!map||!pigment)throw new Exception("Missing tide atlas");
        mat.shader=Shader.Find("Nightjar/Tidal inlay");mat.mainTexture=pigment;
        mat.SetTexture("_Surface",map);mat.SetFloat("_Amount",1);mat.SetVector("_Rake",P(.47f,.76f,-.29f));
        EditorUtility.SetDirty(mat);AssetDatabase.SaveAssets();ApplyRecordPaint();
        ShowPipes();
    }
 }
}
