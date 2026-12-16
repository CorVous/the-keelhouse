using UnityEngine;
using System.IO;
using System;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEditor;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string RecordSheet="03 Tide records";
    static readonly string[] tableNames={"Repaired gong","Reef swimmer","Enamel tern","Tide calculator"};
    Mesh Record(int i){
        Vector3 F(float z,float y,float x=.069f)=>P(x,y,z);
        void Pin(Vector3 p,float r=.014f)=>Drum(p,p+X*.024f,r,r*.86f,gilt,12);
        if(i==0){
            Drum(-X*.044f,X*.04f,.428f,.428f,gun,64);
            Drum(.04f*X,.051f*X,.415f,.409f,ox,64);
            foreach(float r in new[]{.405f,.381f,.245f,.207f,.132f})Eyelet(X*.056f,r,.008f,.013f,brass,64);
            Drum(X*.056f,X*.098f,.129f,.093f,bronze,36);
            Eyelet(X*.099f,.078f,.012f,.007f,gilt,28);
            for(int k=0;k<12;k++){
                float a=k*PI/6;
                Vector3 Tip(float d,float t)=>F(d*Sin(a+t),d*Cos(a+t),.064f);
                Pin(Tip(.351f,0),.012f);
                foreach(int s in sides){
                    Face(Tip(.159f,0),Tip(.291f,s*.131f),Tip(.332f,0),Tip(.159f,0),s==1?rose:copper);
                    Bar(Tip(.262f,s*.16f),Tip(.365f,s*.16f),.004f,gilt,5);
                }
            }
            foreach(int s in sides){
                var q=F(s*.221f,.37f,0);
                Eyelet(q,.065f,.018f,.053f,bronze,18);
            }
        }
        if(i==1){
            Block(Vector3.zero,.053f,.746f,.892f,indigo);
            foreach(int s in sides){
                Block(F(0,s*.365f,.032f),.061f,.032f,.914f,wood);
                Block(F(.443f*s,0,.029f),.062f,.709f,.031f,plank);
                foreach(int k in sides)Pin(F(.402f*s,.323f*k,.032f));
            }
            Vector3 Bone(float t)=>F(.289f-.614f*t,-.121f*Cos(4.86f*t)+.025f,.052f);
            for(int k=0;k<22;k++){
                float t=k/22f;
                var q=Bone(t);
                Drum(q,Bone((k+.84f)/22),.021f-t*.014f,.019f-t*.013f,wax,7);
                if(k<15){
                    var r=q+P(-.007f,-.12f*Sin(.42f+4*t),-.019f);
                    Bar(q,r,.006f,shell,6);
                    Bar(r,r+P(0,-.035f,-.029f),.004f,bone,6);
                    Bar(q,q+P(-.01f,.071f-.051f*t,-.035f),.006f,cream,6);
                }
            }
            Drum(Bone(.024f),F(.36f,-.081f),.034f,.066f,bone,10);
            Drum(F(.36f,-.081f),F(.416f,-.045f),.066f,.012f,cream,10);
            Pin(F(.349f,-.063f,.126f),.012f);
            foreach(int s in sides)for(int k=0;k<5;k++)Bar(Bone(1),F(-.391f+k*.021f,.13f*s-.018f),.005f,cream,5);
        }
        if(i==2){
            Eyelet(X*.002f,.42f,.014f,.048f,brass,56);
            Eyelet(X*.002f,.371f,.008f,.034f,bronze,56);
            foreach(int s in sides){
                for(int j=0;j<9;j++){
                    float f=j/9f;var q=F(s*(.047f+.354f*f),.09f+.19f*Sin(f*PI*.75f));
                    var tip=q+P(.01f,-.32f+.16f*f,.037f*s);
                    Face(q-Z*.036f,q+Z*.036f,tip+Z*.009f,tip-Z*.009f,j%3==0?ox:glaze);
                    Bar(q,tip,.006f,gilt,6);Pin(q,.011f);
                    Bar(q,F(0,.08f),.012f,bronze,7);
                }
                Drum(F(0,-.082f),F(s*.111f,-.332f),.036f,.009f,indigo,8);
            }
            Drum(F(0,-.146f),F(0,.14f),.023f,.083f,gilt,14);
            Drum(F(0,.14f),F(0,.228f),.082f,.041f,jade,14);
            Drum(F(0,.221f),F(.127f,.266f),.036f,.004f,ox,10);
            Pin(F(.019f,.195f,.134f),.012f);
        }
        if(i==3){
            Block(Vector3.zero,.05f,.846f,.857f,wood);
            foreach(int s in sides){
                Block(F(.415f*s,0,.032f),.063f,.857f,.025f,brass);
                Block(F(0,.412f*s,.032f),.062f,.023f,.836f,brass);
                foreach(int k in sides)Pin(F(.377f*s,.376f*k,.036f),.022f);
            }
            Drum(X*.026f,X*.051f,.374f,.374f,glaze,64);
            foreach(float r in new[]{.364f,.282f,.217f,.152f,.112f})Eyelet(X*.057f,r,.011f,.014f,gilt,60);
            for(int k=0;k<60;k++){
                float a=k*PI/30;
                var v=Z*Sin(a)+Y*Cos(a);
                Bar(X*.057f+v*.351f,X*.057f+v*(k%5==0?.291f:.322f),.005f,cream,5);
                if(k%5==0)Pin(X*.057f+v*.249f,.017f);
                var q=X*.068f+v*(.184f+.057f*Sin(3*a));
                var b=a+PI/30;
                Bar(q,X*.068f+(Z*Sin(b)+Y*Cos(b))*(.184f+.057f*Sin(3*b)),.006f,rose,6);
            }
            Beam(F(-.106f,-.074f,.094f),F(.273f,.19f,.094f),.031f,.028f,bronze);
            Pin(X*.093f,.054f);
        }
        return WorksMesh(tableNames[i],i);
    }
    [MenuItem("Tools/Nightjar/Finish records")]
    static void ApplyRecordPaint(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=ChoirScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open Chorus in Edit mode.");
        string path=ChoirDir+"/Tide records.jpg";
        var imp=AssetImporter.GetAtPath(path) as TextureImporter;
        if(!imp)throw new Exception("No painted sheet");
        imp.maxTextureSize=2048;imp.wrapMode=TextureWrapMode.Clamp;imp.sRGBTexture=true;
        imp.textureCompression=TextureImporterCompression.CompressedHQ;imp.anisoLevel=4;
        imp.alphaSource=TextureImporterAlphaSource.None;imp.mipmapEnabled=true;imp.SaveAndReimport();
        var mat=RecordPaint();int count=0;
        foreach(var renderer in GameObject.Find(ChoirRoot).GetComponentsInChildren<MeshRenderer>())
            if(renderer.sharedMaterial==mat)count++;
        var tex=mat.mainTexture as Texture2D;
        if(!tex||count!=4||mat.GetFloat("_Ink")!=1)throw new Exception("Four studies expected. Found "+count);
        AssetDatabase.SaveAssets();
        File.WriteAllText(ChoirOut+"/Records.txt",$"{tex.width} x {tex.height} {tex.format}, {tex.mipmapCount} mips, {count} shared placements.");
    }
    static Material RecordPaint(){
        string path=ChoirDir+"/Tide records.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(Shader.Find("Nightjar/Outer Works"));AssetDatabase.CreateAsset(mat,path);}
        var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(ChoirDir+"/Tide records.jpg");
        mat.SetVector("_Map",new Vector4(1,0,0,.27f));mat.SetFloat("_Ink",atlas?1:0);mat.SetTexture("_MainTex",atlas);
        EditorUtility.SetDirty(mat);return mat;
    }
    partial void PlaceRecord(int tile,Vector3 p,Vector3 w){
        var piece=Mount(root,new Keelhouse().Record(tile),RecordPaint(),p);
        piece.transform.rotation=Quaternion.LookRotation(Vector3.Cross(Y,w),Y)*Quaternion.Euler(0,0,16);
        piece.transform.localScale=Vector3.one*1.48f;
    }
    [MenuItem("Tools/Nightjar/Export records")]
    static void ExportRecords(){
        PrepareFiles();
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Please use Edit mode.");
        var k=new Keelhouse();var stage=EditorSceneManager.NewPreviewScene();
        var rt=RenderTexture.GetTemporary(2048,2048,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var old=RenderTexture.active;var tex=new Texture2D(2048,2048,TextureFormat.RGB24,false);
        var clay=new Material(Shader.Find("Nightjar/First Voice"));clay.SetFloat("_Study",1);
        try{
            var cam=EditorUtility.CreateGameObjectWithHideFlags("Sheet reference",HideFlags.HideAndDontSave,typeof(Camera)).GetComponent<Camera>();
            SceneManager.MoveGameObjectToScene(cam.gameObject,stage);
            cam.scene=stage;cam.enabled=false;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.16f,.16f,.16f);
            cam.orthographic=true;cam.orthographicSize=1;cam.aspect=1;cam.nearClipPlane=.01f;cam.farClipPlane=80;
            cam.transform.position=X*30;cam.transform.LookAt(Vector3.zero);cam.targetTexture=rt;
            for(int i=0;i<4;i++){
                var g=Mount(null,k.Record(i),clay,TilePos(i));SceneManager.MoveGameObjectToScene(g,stage);
            }
            cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,2048,2048),0,0);tex.Apply();
            File.WriteAllBytes(ChoirOut+"/"+RecordSheet+" clay.png",tex.EncodeToPNG());cam.targetTexture=null;
            AssetDatabase.SaveAssets();
        }finally{
            EditorSceneManager.ClosePreviewScene(stage);RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(tex);Object.DestroyImmediate(clay);
        }
    }
 }
}
