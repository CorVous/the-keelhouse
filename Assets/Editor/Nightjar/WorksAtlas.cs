using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string WorksDir=Dir+"/Outer Works",Journal=Out+"/Outer Works",Sheet="02 Keepers sheet";
    static readonly string[] Tiles={"Collector tray","Berth quilt","Sun compass","Towhouse enamel"};
    static Vector3 TilePos(int i)=>P(0,i<2?.5f:-.5f,(i&1)==0?-.5f:.5f);
    static void PrepareFiles(){
        if(!AssetDatabase.IsValidFolder(WorksDir))AssetDatabase.CreateFolder(Dir,"Outer Works");
        Directory.CreateDirectory(Journal);
    }
    Mesh WorksMesh(string name,int tile=-1){
        string path=WorksDir+"/"+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);bool fresh=!mesh;
        if(fresh)mesh=new Mesh{name=name};else mesh.Clear();
        mesh.indexFormat=verts.Count>65534?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(indices,0);
        if(tile>=0)mesh.uv=verts.Select(v=>v+TilePos(tile)).Select(v=>new Vector2(.5f+.5f*v.z,.5f+.5f*v.y)).ToArray();
        if(fresh)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
        verts.Clear();colors.Clear();normals.Clear();indices.Clear();return mesh;
    }
    Mesh MakeTile(int i){
        Vector3 Fr(float z,float y,float x=.065f)=>P(x,y,z);
        void Stud(float z,float y,float r=.017f){
            Drum(Fr(z,y,.04f),Fr(z,y,.086f),r,r*.89f,gilt,10);
        }
        if(i==0){
            Block(X*.015f,.05f,.87f,.88f,indigo);
            foreach(int s in sides){
                Block(Fr(.419f*s,0),.084f,.88f,.046f,wood);
                Block(Fr(0,.419f*s),.084f,.046f,.801f,wood);
                foreach(int t in sides){
                    var center=Fr(s*.198f,t*.198f,.043f);
                    Eyelet(center,.174f,.018f,.046f,brass);
                    Drum(center,center+.012f*X,.156f,.156f,glaze,32);
                    int size=2+(s+1)/2+(t<0?2:0);
                    for(int k=0;k<size*9;k++){
                        float f=(k+.5f)/(size*9);float angle=f*PI*size*.81f;
                        Vector3 Point(float a,float rad)=>center+P(.036f,Sin(a)*rad,Cos(a)*rad);
                        float r=.017f+.102f*f;
                        Beam(Point(angle-.17f,r-.003f),Point(angle+.17f,r+.003f),.014f+.029f*f,.027f,cream);
                    }
                    Stud(.368f*s,.368f*t);
                }
            }
            Block(Fr(0,0,.051f),.036f,.79f,.021f,wood);
            Block(Fr(0,0,.051f),.036f,.021f,.79f,wood);
        }
        if(i==1){
            Vector3 Quilt(int a,int b){
                float z=(a/48f-.5f)*.892f,y=(b/48f-.5f)*.856f;
                float puff=.019f*Pow(Abs(Sin(a*PI/8)*Sin(b*PI/8)),.52f);
                return Fr(z+.003f*Sin(b*.71f),y+.004f*Cos(a*.6f),.016f+puff+.007f*Sin(a*.47f+b*.17f));
            }
            Block(Vector3.zero,.017f,.852f,.889f,ox);
            for(int y=0;y<48;y++)for(int z=0;z<48;z++){
                var c=y<3||y>44||z<3||z>44?brass:((y/8+z/8)%2==0?ox:rose);
                Face(Quilt(z,y),Quilt(z,y+1),Quilt(z+1,y+1),Quilt(z+1,y),c);
            }
            for(int k=0;k<48;k++)foreach(int a in new[]{0,48}){
                Bar(Quilt(k,a),Quilt(k+1,a),.006f,wax,5);
                Bar(Quilt(a,k),Quilt(a,k+1),.006f,wax,5);
            }
        }
        if(i==2){
            Drum(-.03f*X,.042f*X,.45f,.45f,gun,72);
            Drum(.041f*X,.046f*X,.389f,.389f,wax,72);
            Eyelet(.05f*X,.445f,.025f,.042f,brass,72);
            Eyelet(.052f*X,.276f,.008f,.01f,bronze,64);
            for(int j=0;j<48;j++){
                float a=PI*j/24;
                Vector3 D(float r)=>Fr(r*Sin(a),r*Cos(a),.052f);
                Beam(D(.378f),D(j%4==0?.29f:.345f),j%4==0?.015f:.007f,.008f,gun);
                if(j%4==0)Stud(.406f*Sin(a),.406f*Cos(a),.012f);
            }
            for(int j=0;j<8;j++){
                float a=j*PI/4;
                Vector3 Ray(float f,float u)=>Fr(f*Sin(a)+u*Cos(a),f*Cos(a)-u*Sin(a),.067f);
                foreach(int s in sides)Face(Ray(0,0),Ray(.087f,s*.049f),Ray(j%2==0?.262f:.194f,0),Ray(0,0),s>0?bronze:indigo);
            }
            Drum(.048f*X,.098f*X,.059f,.037f,gilt,20);
        }
        if(i==3){
            Block(X*.01f,.051f,.764f,.895f,glaze);
            foreach(int side in sides){
                Block(Fr(0,side*.35f,.042f),.027f,.024f,.85f,wax);
                Block(Fr(.418f*side,0,.042f),.027f,.70f,.023f,wax);
                foreach(int s in sides)Stud(side*.371f,s*.296f);
                var eye=Fr(.25f*side,.397f,.002f);
                Eyelet(eye,.064f,.019f,.028f,brass);
                Beam(Fr(side*.125f,-.097f),Fr(side*.302f,-.045f),.013f,.014f,gilt);
                Beam(Fr(side*.259f,-.034f),Fr(side*.367f,-.034f),.032f,.035f,cream);
                Block(Fr(side*.319f,.003f),.029f,.055f,.047f,cream);
            }
            Eyelet(Fr(0,.049f),.162f,.037f,.039f,wax,36);
            for(int k=0;k<3;k++)for(int j=0;j<18;j++){
                Vector3 At(int t)=>Fr((t-9)*.038f,-.14f-k*.045f+.016f*Sin(t*.977f));
                Beam(At(j),At(j+1),.012f,.014f,cream);
            }
        }
        return WorksMesh(Tiles[i],i);
    }
    static Mesh TileMesh(int id)=>AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+Tiles[id]+".asset");
    [MenuItem("Tools/Nightjar/Export works atlas")]
    static void ExportWorks(){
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
                var g=Mount(null,k.MakeTile(i),clay,TilePos(i));SceneManager.MoveGameObjectToScene(g,stage);
            }
            cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,2048,2048),0,0);tex.Apply();
            File.WriteAllBytes(Journal+"/"+Sheet+" clay.png",tex.EncodeToPNG());cam.targetTexture=null;
            AssetDatabase.SaveAssets();
        }finally{
            EditorSceneManager.ClosePreviewScene(stage);RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(tex);Object.DestroyImmediate(clay);
        }
    }
 }
}
