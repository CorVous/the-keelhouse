using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string VoiceFile="Assets/Scenes/Keelhouse First Voice.unity",VoiceRoot="First Voice - tidal organ";
    static readonly string[] Finish={"Salt oak","Shell lime","Foundry bronze","Growing nacre"};
    static readonly Vector4[] Scale={P(1.6f,2.56f,.85f),P(3,1.51f,.85f),P(2,6.8f,.64f),P(2,1.36f,.91f)};
    static Texture2D SurfaceMap(int i)=>AssetDatabase.LoadAssetAtPath<Texture2D>(VoiceAssets+"/"+Finish[i]+".jpg");
    static void TextureSetup(){
        for(int j=0;j<4;j++){
            var imp=(TextureImporter)AssetImporter.GetAtPath(VoiceAssets+"/"+Finish[j]+".jpg");
            int dim=j==1?1024:2048;
            if(imp.wrapMode==TextureWrapMode.Mirror&&imp.maxTextureSize==dim)continue;
            imp.maxTextureSize=dim;imp.sRGBTexture=true;imp.mipmapEnabled=true;imp.wrapMode=TextureWrapMode.Mirror;
            imp.anisoLevel=4;imp.textureCompression=TextureImporterCompression.Compressed;imp.alphaSource=TextureImporterAlphaSource.None;
            imp.SaveAndReimport();
        }
        // Swap only the material references of the derived scene.
        var clones=new Dictionary<string,Material>();
        void Assign(MeshRenderer r,int i,bool town){
            var mats=r.sharedMaterials;var src=mats[0];
            string id=(town?"Quay ":"Pools ")+src.name+" "+i;
            if(!clones.TryGetValue(id,out var mat)){
                var path=VoiceAssets+"/"+id+".mat";mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!mat){mat=new Material(src);AssetDatabase.CreateAsset(mat,path);}
                mat.CopyPropertiesFromMaterial(src);
                if(town){
                    mat.mainTexture=SurfaceMap(i);
                    mat.color=Color.Lerp(src.color,Color.white,i==0?.45f:.28f);
                }else{
                    mat.SetTexture("_Layer",SurfaceMap(i));mat.SetVector("_LayerInfo",Scale[i]);
                }
                clones.Add(id,mat);EditorUtility.SetDirty(mat);
            }
            r.sharedMaterial=mat;
        }
        foreach(var r in GameObject.Find(Hub).GetComponentsInChildren<MeshRenderer>()){
            if(!r.sharedMaterial||r.sharedMaterial.shader.name!="Nightjar/Shell passage")continue;
            var id=r.name;
            int i=id.StartsWith("10 ")||id.StartsWith("11 ")||id.StartsWith("14 ")?3:
                id.EndsWith("planks")||id.StartsWith("02 ")||id.StartsWith("15 ")?0:
                id.EndsWith("wall")?1:id.StartsWith("13 ")||id.StartsWith("20 ")?2:-1;
            if(i>=0)Assign(r,i,false);
        }
        foreach(var r in GameObject.Find(District.RootName).GetComponentsInChildren<MeshRenderer>()){
            if(!r.sharedMaterial||r.sharedMaterials.Length!=1||r.sharedMaterial.mainTexture)continue;
            var pos=r.bounds.center;
            if(pos.z< -15||pos.z>24||Abs(pos.x)>19)continue;
            var m=r.sharedMaterial.name;int i=m=="Oiled oak"?0:m=="Quay stone"||m=="Limewash"?1:-1;
            if(i>=0)Assign(r,i,true);
        }
    }
    void Part(string name,int map,bool solid=true){
        var mat=VoiceMat(Finish[map],map==2?.83f:.18f);
        mat.SetTexture("_Grain",SurfaceMap(map));mat.SetVector("_TexScale",Scale[map]);
        Mount(root,VoiceMesh(name),mat,Vector3.zero,solid);
    }

    // Geometrically subtract the bore and the east-facing service port from the
    // existing structural meshes. Retain all exterior fragments in the scene.
    static Mesh Bore(Mesh source,string name,bool organ){
        var input=source.vertices;var m=source.normals;var colors=source.colors32;var tris=source.triangles;
        var pos=new List<Vector3>();var norm=new List<Vector3>();var col=new List<Color32>();var ids=new List<int>();
        var planes=new List<Vector4>();
        for(int i=0;i<32;i++){
            float a=(i+.5f)*PI/16;planes.Add(new Vector4(Cos(a),0,Sin(a),organ?56.8f:69));
        }
        var slot=new List<Vector4>{new Vector4(-1,0,0,-49),new Vector4(1,0,0,146),new Vector4(0,0,1,5.9f),new Vector4(0,0,-1,5.9f),new Vector4(0,1,0,15),new Vector4(0,-1,0,4)};
        var center=PipeCentre;
        Vector3 normal=Y;Color32 tint=Color.white;
        void Emit(List<Vector3> p){
            if(p.Count<3)return;
            int start=pos.Count;
            foreach(var a in p){pos.Add(a+center);norm.Add(normal);col.Add(tint);}
            for(int i=2;i<p.Count;i++){
                if(Vector3.Cross(p[i-1]-p[0],p[i]-p[0]).sqrMagnitude<1e-10f)continue;
                ids.Add(start);ids.Add(start+i-1);ids.Add(start+i);
            }
        }
        void Cut(List<Vector3> poly,List<Vector4> volume,Action<List<Vector3>> emit){
            foreach(var plane in volume){
                if(poly.Count<3)return;
                float D(Vector3 q)=>plane.x*q.x+plane.y*q.y+plane.z*q.z-plane.w;
                if(poly.All(q=>D(q)>=0)){emit(poly);return;}
                if(poly.All(q=>D(q)<=0))continue;
                var inside=new List<Vector3>();var outside=new List<Vector3>();
                var pre=poly.Last();float d=D(pre);
                foreach(var q in poly){
                    float h=D(q);
                    if((h>0)!=(d>0)){
                        var hit=Vector3.Lerp(pre,q,d/(d-h));inside.Add(hit);outside.Add(hit);
                    }
                    (h>0?outside:inside).Add(q);pre=q;d=h;
                }
                emit(outside);poly=inside;
            }
        }
        void Portal(List<Vector3> p)=>Cut(p,slot,Emit);
        for(int j=0;j<tris.Length;j+=3){
            int a=tris[j],b=tris[j+1],c=tris[j+2];normal=m[a];tint=colors[a];
            var p=new List<Vector3>{input[a]-center,input[b]-center,input[c]-center};
            if(p.Min(q=>q.x)>147||p.Max(q=>q.x)<-71||p.Max(q=>q.z)<-71||p.Min(q=>q.z)>71)Emit(p);
            else Cut(p,planes,Portal);
        }
        string path=VoiceAssets+"/"+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);bool fresh=!mesh;
        if(fresh)mesh=new Mesh{name=name};else mesh.Clear();
        mesh.indexFormat=pos.Count>65534?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(pos);mesh.SetNormals(norm);mesh.SetColors(col);mesh.SetTriangles(ids,0);
        if(fresh)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
        return mesh;
    }
    void OpenVoice(){
        foreach(var f in GameObject.Find(Root).GetComponentsInChildren<MeshFilter>()){
            if(!new[]{"01 ","03 ","05 ","06 ","08 "}.Any(prefix=>f.name.StartsWith(prefix)))continue;
            var src=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/"+f.name+".asset");
            var q=Bore(src,"Pierced "+f.name,f.name.StartsWith("06 "));
            f.sharedMesh=q;f.GetComponent<MeshCollider>().sharedMesh=q;
        }
    }
    void Rail(Vector3 a,Vector3 b,bool top=true){
        int n=Max(1,CeilToInt((b-a).magnitude/3.4f));
        for(int j=0;j<n;j++){
            var u=Vector3.Lerp(a,b,j/(float)n);
            Beam(u-.15f*Y,u+1.08f*Y,.067f,.067f,gun);
            if(top&&j%4==0)Bar(u+Y*.83f,u+Y*.96f,.059f,gilt,6);
        }
        Beam(a+Y*1.06f,b+Y*1.06f,.085f,.078f,top?bronze:gun);
        Beam(a+Y*.49f,b+Y*.49f,.045f,.042f,gun);
    }
    static Vector3 Rad(float a)=>P(Cos(a),0,Sin(a));
    static Vector3 Round(float a,float r,float y)=>V(0,y,0)+Rad(a)*r;
    void Aqueduct(){
        const float z=894;float s=(z-650)/540f;
        var node=Vector3.Lerp(P(91,27,650),P(106,56,1190),s);
        var run=Curve(node-X*6.7f,P(55,39,z),P(-38,32,884),P(-156,27,906),P(-238,23,952),V(189,13,0),V(144,6,0),V(123,6,0));
        var ps=run.Where((p,i)=>i%4==0||i==run.Length-1).ToArray();
        routes.Add(("Gauge road",new[]{node,ps[0],ps[1]}));routes.Add(("Sounding aqueduct",ps));
        var ends=new Vector3[ps.Length];
        for(int j=0;j<ps.Length;j++)ends[j]=Vector3.Cross(Y,ps[Min(j+1,ps.Length-1)]-ps[Max(j-1,0)]).normalized;
        Vector3 T(int i,float d)=>ps[i]+ends[i]*d;
        for(int j=1;j<ps.Length;j++){
            Vector3[] Cross(int i)=>new[]{T(i,-2.9f)-Y*1.1f,T(i,2.9f)-Y*1.1f,T(i,2.9f),T(i,-2.9f)};
            Join(Cross(j-1),Cross(j),stone,new[]{iron,bone,stone,bone});
            if(j%5==0||j==ps.Length-1){
                var p=ps[j];
                Drum(P(p.x,-11,p.z),p-3*Y,2.75f,1.69f,stone,10);
                Drum(p-3.5f*Y,p-Y*.96f,1.65f,3.09f,bone,10);
                Drum(p-Y*3.72f,p-Y*3.12f,1.8f,1.8f,ox,10);
            }
        }
        Part("Approach masonry",1);
        for(int j=1;j<ps.Length;j++){
            foreach(int dir in sides){
                var a=T(j-1,dir*2.74f);var b=T(j,dir*2.74f);
                Rail(a,b);
                Beam(a-Y*.71f,b-Y*.71f,.56f,1.33f,iron);
                Bar(a-Y*1.74f,b-Y*1.74f,.46f,dir==1?copper:glaze,10);
                if(j%5==0)Beam(b-Y*2.24f,ps[j]-Y*5.5f,.55f,.6f,ox);
                if(j%4==2&&j>2){
                    Beam(b,b+Y*2.51f,.1f,.1f,gun);Lantern(b+Y*2.62f,false);
                }
            }
        }
        // The expansion bellows have their own cradles. Inspection decks sit between the lines.
        for(int j=10;j<ps.Length-5;j+=17){
            var center=ps[j];var d=ends[j];var f=Vector3.Cross(d,Y);
            for(int k=-2;k<=2;k++){
                var a=center+f*k*1.77f;
                foreach(int side in sides){
                    var foot=a+d*3.36f*side-Y;
                    Beam(foot,foot+Y*4.9f,.21f,.21f,slate);
                    Beam(foot+Y*4.9f,a+Y*6.15f,.27f,.32f,bronze);
                    Beam(foot, a-Y*.66f,.3f,.3f,iron);
                }
                Bar(a+Y*5.1f-f*.31f,a+Y*5.1f+f*.31f,.88f,bronze,16);
                Bar(a+Y*5.1f-f*.38f,a+Y*5.1f-f*.31f,1,gilt,16);
                Beam(a+5.98f*Y,a+6.18f*Y,.28f,.28f,iron);
            }
            foreach(int side in sides){
                var p=center+Y*3.9f+d*3.35f*side;
                Beam(p-f*3.65f,p+f*3.65f,.36f,.25f,ox);
            }
        }
        Part("Expansion bays and twin air lines",2);
        // A masonry passage through the existing pipe wall with a saltwater culvert underneath.
        for(int j=0;j<=8;j++){
            float x=56+j*8.5f;
            for(int k=0;k<16;k++){
                Vector3 Pt(int i)=>V(x,8.98f+5.73f*Sin(i*PI/16),5.73f*Cos(i*PI/16));
                Beam(Pt(k),Pt(k+1),.54f,.48f,k==7||k==8?bronze:stone);
                if(j<8)Face(Pt(k),Pt(k+1),Pt(k+1)+X*8.5f,Pt(k)+X*8.5f,Shade(bone,.71f));
            }
            foreach(int side in sides){
                Block(V(x,5.7f,side*5.68f),.67f,7,.62f,stone);
                if(j<8)Block(V(x+4.25f,5.4f,side*5.81f),8.5f,7.4f,.27f,stone);
            }
        }
        Block(V(79.5f,5.62f,0),87.2f,.76f,5.8f,bone);
        Part("Salt passage",1);
        foreach(int side in sides){
            Rail(V(123,6,side*2.74f),V(36,6,side*2.74f));
            for(int j=0;j<=7;j++){
                var a=V(56+j*8.5f,6,side*2.74f);
                Bar(a,a+Y*1.62f,.07f,iron);Lantern(a+Y*1.79f,false);
                Bar(a-Y*.86f,a-Y*9,.39f,iron);
            }
            Bar(V(56,8,4.87f*side),V(124,8,4.87f*side),.33f,bronze);
        }
        Part("Salt passage fixtures",2);
        routes.Add(("Through the east port",new[]{ps.Last(),V(58,6,0),V(33,6,0)}));
    }
 }
}
