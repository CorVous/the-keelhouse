using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar
{
    internal sealed partial class Keelhouse
    {
        const string VoiceAssets=Dir+"/Voices",Proof=Out+"/First Voice";
        const string PaintFolder="../_incoming/Keelhouse surfaces";
        const string Tongue="01 Ebb tongue", Recorder="02 Interval chest";
        static Vector3 PipeCentre=>P(C-Width(990)+114,0,990);
        static Vector3 V(float x,float y,float z)=>PipeCentre+P(x,y,z);
        static Material VoiceMat(string name,float metal=.6f){
            var shader=Shader.Find("Nightjar/First Voice");
            if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("First Voice shader not ready.");
            if(!AssetDatabase.IsValidFolder(VoiceAssets))AssetDatabase.CreateFolder(Dir,"Voices");
            string path=VoiceAssets+"/"+name+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
            mat.SetVector("_Center",PipeCentre);mat.SetFloat("_Metal",metal);EditorUtility.SetDirty(mat);
            if(name==Tongue||name==Recorder){
                string imagePath=VoiceAssets+(name==Tongue?"/Ebb paint.jpg":"/Chest paint.jpg");
                var imp=AssetImporter.GetAtPath(imagePath) as TextureImporter;
                if(imp&&(imp.wrapMode!=TextureWrapMode.Clamp||imp.maxTextureSize!=2048)){
                    imp.wrapMode=TextureWrapMode.Clamp;imp.maxTextureSize=2048;imp.sRGBTexture=true;
                    imp.mipmapEnabled=true;imp.anisoLevel=4;imp.alphaSource=TextureImporterAlphaSource.None;
                    imp.textureCompression=TextureImporterCompression.CompressedHQ;imp.SaveAndReimport();
                }
                var paint=AssetDatabase.LoadAssetAtPath<Texture2D>(imagePath);
                mat.SetTexture("_Plate",paint);mat.SetFloat("_Painted",paint?1:0);
            }
            return mat;
        }
        Mesh VoiceMesh(string name,float span=0){
            var path=VoiceAssets+"/"+name+".asset";
            var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool fresh=!m;if(fresh)m=new Mesh{name=name};else m.Clear();
            m.indexFormat=verts.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16;
            m.SetVertices(verts);m.SetNormals(normals);m.SetColors(colors);m.SetTriangles(indices,0);
            if(span>0)m.uv=verts.Select(v=>new Vector2(.5f+v.z/span,.5f+v.y/span)).ToArray();
            if(fresh)AssetDatabase.CreateAsset(m,path);else EditorUtility.SetDirty(m);
            verts.Clear();normals.Clear();colors.Clear();indices.Clear();return m;
        }
        static GameObject Mount(Transform parent,Mesh mesh,Material mat,Vector3 position,bool solid=false){
            var g=new GameObject(mesh.name,typeof(MeshFilter),typeof(MeshRenderer));
            g.transform.SetParent(parent,false);g.transform.localPosition=position;
            g.GetComponent<MeshFilter>().sharedMesh=mesh;
            g.GetComponent<MeshRenderer>().sharedMaterial=mat;
            if(solid)g.AddComponent<MeshCollider>().sharedMesh=mesh;
            return g;
        }
        static readonly Color bronze=H("BF7948"),gun=H("354E52"),gilt=H("F1BB6A"),glaze=H("418F86");
        void Eyelet(Vector3 p,float r,float rim,float depth,Color c,int n=40){
            Vector3 Pt(int j,float radius,float side)=>p+X*(side*depth*.5f)+radius*(Z*Cos(j*2*PI/n)+Y*Sin(j*2*PI/n));
            for(int j=0;j<n;j++){
                foreach(int s in sides){
                    Face(Pt(j,r,s),Pt(j+1,r,s),Pt(j+1,r-rim,s),Pt(j,r-rim,s),c);
                    float rad=s==1?r:r-rim;
                    Face(Pt(j,rad,-1),Pt(j+1,rad,-1),Pt(j+1,rad,1),Pt(j,rad,1),Shade(c,.81f));
                }
            }
        }
        Mesh EbbTongue(){
            // Convex bronze sounding face, cast border, paired load eyes and a replaceable striker boss.
            Vector3 Edge(float u,float f,float side=1){
                float bottom=-7.9f+2.65f*u*u+.36f*Cos(2*PI*u);
                float top=5.4f-.74f*u*u+.65f*Cos(PI*u);
                float z=u*Lerp(7.65f,9.32f,f);
                return P(.98f*(1-u*u)+side*.193f,Lerp(bottom,top,f),z);
            }
            for(int j=0;j<48;j++){
                float a=j/24f-1,b=(j+1)/24f-1;
                foreach(int s in sides){
                    Face(Edge(a,0,s),Edge(a,1,s),Edge(b,1,s),Edge(b,0,s),s>0?bronze:umber);
                    float f=s>0?1:0;
                    Face(Edge(a,f,-1),Edge(b,f,-1),Edge(b,f),Edge(a,f),umber);
                    Beam(Edge(a,f),Edge(b,f),.21f,.24f,gilt);
                    float t=s>0?.912f:.08f;
                    Bar(Edge(a,t),Edge(b,t),.077f,gilt);
                }
                if(j%3==1)foreach(float f in new[]{.04f,.957f}){
                    var p=Edge(a,f);Drum(p,p+X*.159f,.124f,.095f,gun,8);
                }
            }
            foreach(int s in sides){
                Face(Edge(s,0),Edge(s,1),Edge(s,1,-1),Edge(s,0,-1),umber);
                Beam(Edge(s,0),Edge(s,1),.27f,.27f,gilt);
                var q=P(.62f,6.39f,5.68f*s);
                Eyelet(q,1.26f,.47f,.72f,bronze);
                Eyelet(q+.381f*X,.98f,.16f,.09f,gilt);
                foreach(int m in sides){
                    var o=q+Z*.77f*m-Y*.62f;
                    var e=Edge(.65f*s+.1f*m,.76f);
                    Beam(o,e,.6f,.56f,bronze);
                    Drum(e,e+X*.45f,.218f,.172f,gun,10);
                }
            }
            var c=P(1.12f,-.87f,0);
            Drum(c,c+.55f*X,2.65f,2.13f,bronze,56);
            Eyelet(c+.55f*X,2.19f,.21f,.13f,gilt,56);
            Drum(c+.54f*X,c+.72f*X,1.39f,1.22f,gun,48);
            Eyelet(c+.72f*X,1.22f,.08f,.06f,gilt);
            for(int i=-5;i<=5;i++){
                float a=i*.193f;
                Vector3 At(float t)=>c+P(.12f,t*Cos(a),t*Sin(a));
                var e=At(3.28f+(5-Abs(i))*.395f);e.x=Edge(e.z/8.98f,.85f).x+.05f;
                var a0=At(2.49f);a0.x=Edge(a0.z/8.7f,.6f).x+.046f;
                Beam(a0,e,.133f,.108f,gilt);
            }
            return VoiceMesh(Tongue,20);
        }
        Mesh IntervalChest(){
            Block(Vector3.zero,.185f,1.265f,1.51f,wood);
            Block(X*.097f,.027f,1.16f,1.382f,gun);
            foreach(int s in sides){
                Block(P(.079f,0,.731f*s),.235f,1.32f,.094f,plank);
                Block(P(.079f,.63f*s,0),.256f,.11f,1.615f,plank);
                Block(P(.197f,0,.736f*s),.015f,1.25f,.022f,brass);
                Eyelet(P(.003f,.695f,.535f*s),.103f,.031f,.057f,bronze,24);
                for(int k=-2;k<=2;k++){
                    var a=P(.198f,k*.264f,.731f*s);Drum(a,a+X*.016f,.018f,.012f,iron,8);
                }
            }
            var lengths=new[]{889,1025,1220,1150,1335,1428,1265,1185,1060,982,794};
            Block(P(.131f,-.249f,0),.157f,.067f,1.38f,bronze);
            Block(P(.148f,-.51f,0),.178f,.09f,1.41f,plank);
            for(int j=0;j<11;j++){
                float z=(j-5)*.121f;
                Vector3 At(float y)=>P(.164f,y,z);
                float h=lengths[j]*.000518f-.212f;
                Drum(At(-.234f),At(h),.039f,.035f,brass,16);
                Drum(At(h-.05f),At(h),.044f,.045f,glaze,16);
                Drum(At(-.144f),At(-.118f),.043f,.043f,gilt,16);
                Block(At(-.375f),.089f,.144f,.092f,j==2||j==7?rose:wax);
                float turn=(j-5)*.18f;
                var b=At(-.375f)+X*.048f;
                Beam(b-Y*.036f,b+P(0,.036f,.024f*Sin(turn)),.008f,.008f,indigo);
                Beam(b,b+P(0,.026f,-.023f),.008f,.008f,indigo);
                Drum(At(-.513f),At(-.513f)+X*.132f,.024f,.031f,iron,12);
                Drum(At(-.513f)+X*.132f,At(-.513f)+X*.146f,.031f,.025f,gilt,12);
            }
            return VoiceMesh(Recorder,1.74f);
        }
        [MenuItem("Tools/Nightjar/Export instrument clay")]
        static void ExportVoiceClay(){
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit mode only.");
            Directory.CreateDirectory(PaintFolder);
            var k=new Keelhouse();
            var stage=EditorSceneManager.NewPreviewScene();
            var rt=RenderTexture.GetTemporary(2048,2048,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var old=RenderTexture.active;
            var tex=new Texture2D(2048,2048,TextureFormat.RGB24,false);
            var clay=new Material(Shader.Find("Nightjar/First Voice"));
            clay.SetFloat("_Study",1);
            try{
                var cam=EditorUtility.CreateGameObjectWithHideFlags("Orthographic reference",HideFlags.HideAndDontSave,typeof(Camera)).GetComponent<Camera>();
                SceneManager.MoveGameObjectToScene(cam.gameObject,stage);
                cam.scene=stage;cam.enabled=false;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.16f,.16f,.16f);
                cam.orthographic=true;cam.aspect=1;cam.nearClipPlane=.01f;cam.farClipPlane=80;
                cam.transform.position=X*30;cam.transform.LookAt(Vector3.zero);
                cam.targetTexture=rt;
                void Shot(Mesh m,float span){
                    var o=Mount(null,m,clay,Vector3.zero);
                    SceneManager.MoveGameObjectToScene(o,stage);
                    cam.orthographicSize=span*.5f;cam.Render();RenderTexture.active=rt;
                    tex.ReadPixels(new Rect(0,0,2048,2048),0,0);tex.Apply();
                    File.WriteAllBytes(PaintFolder+"/"+m.name+" clay.png",tex.EncodeToPNG());
                    Object.DestroyImmediate(o);
                }
                VoiceMat(Tongue);VoiceMat(Recorder);
                Shot(k.EbbTongue(),20);Shot(k.IntervalChest(),1.74f);cam.targetTexture=null;
                AssetDatabase.SaveAssets();
            }finally{
                EditorSceneManager.ClosePreviewScene(stage);RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(tex);Object.DestroyImmediate(clay);
            }
        }
    }
}
