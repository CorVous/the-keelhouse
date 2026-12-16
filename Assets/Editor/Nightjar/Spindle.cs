using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly string[] skins={"blue_painted_planks","roof_slates_02","rough_linen","seaworn_sandstone_brick","terracotta_floor_tiles","white_plaster_02"};
    static readonly Vector4[] skinsScale={new Vector4(2.41f,5.1f,.81f,.08f),new Vector4(5.4f,2.3f,.92f,.12f),
        new Vector4(1.32f,3.2f,.65f,.05f),new Vector4(2.62f,3.6f,.79f,.04f),new Vector4(3.34f,8.9f,.82f,.17f),new Vector4(3.6f,3.27f,.83f,.022f),
        new Vector4(1.52f,2.56f,.821f,.131f),new Vector4(2,6.8f,.72f,.67f)};
    static Vector3 Sp(float west,float up=0,float side=0)=>HalfWay(5)+P(-west,up,side);
    readonly Dictionary<int,Material> streetMats=new Dictionary<int,Material>();
    readonly List<Vector3> firelights=new List<Vector3>();
    Material Wash(int id){
        if(streetMats.TryGetValue(id,out var m))return m;
        string key=id<6?skins[id]:id==6?"Oak":id==7?"Bronze":"blue_metal_plate";
        string path=TownDir+"/Spindle "+key+".mat";
        var shader=Shader.Find("Nightjar/Spindle");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Town shader not ready");
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        if(id<6||id==8){
            var src=TownDir+"/"+key+"_diff_2k.jpg";var imp=AssetImporter.GetAtPath(src) as TextureImporter;
            if(!imp)throw new Exception("Missing "+src);
            int res=id==2?512:1024;
            if(imp.maxTextureSize!=res||imp.anisoLevel!=4||imp.wrapMode!=TextureWrapMode.Repeat){
                imp.maxTextureSize=res;imp.anisoLevel=4;imp.sRGBTexture=true;imp.wrapMode=TextureWrapMode.Repeat;
                imp.textureCompression=TextureImporterCompression.Compressed;imp.alphaSource=TextureImporterAlphaSource.None;imp.SaveAndReimport();
            }
            m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(src);
        }else m.mainTexture=SurfaceMap(id==6?0:2);
        m.SetVector("_Deck",HalfWay(5));m.SetVector("_Map",id==8?new Vector4(10.72f,14f,.91f,.56f):skinsScale[id]);
        m.SetFloat("_Sleeve",id==8?1:0);
        streetMats.Add(id,m);EditorUtility.SetDirty(m);return m;
    }
    void Batch(string key,int map,bool solid=true){
        if(verts.Count==0)throw new Exception("Empty town mesh "+key);
        Mount(root,WorksMesh("Spindle "+key),Wash(map),Vector3.zero,solid);
    }
    void Warm(Vector3 p,bool cool=false){Lantern(p,false,cool);if(!cool)firelights.Add(p);}
    void BakeCourt(){
        var c=HalfWay(5);
        var shade=SunField(TownDir+"/Shadows.asset",1536,1024,132-c.x-.42f*c.y,36-c.z-.295f*c.y,144,72,c.y-8,36);
        var contact=BakedFeet();
        PressureWalk();
        string path=TownDir+"/Collar lights.asset";
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);bool fresh=tex==null;
        const int w=800,h=480;
        if(fresh)tex=new Texture2D(w,h,TextureFormat.RGBA32,false,true){name="Spindle lanterns",wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color[w*h];
        foreach(var light in firelights){
            var q=light-c;
            float x=(q.x+136)*4-.5f,y=(q.z+60)*4-.5f;
            for(int j=Max(0,(int)y-25);j<Min((int)y+26,h);j++)
                for(int i=Max(0,(int)x-25);i<Min((int)x+26,w);i++){
                    float r=((x-i)*(x-i)+(y-j)*(y-j))*.0625f;
                    float gain=1.28f*Clamp01(1-r*.026f)/(.99f+r);
                    float L(float level)=>gain*Clamp01(1-Abs(q.y-level)*.24f);
                    pixels[j*w+i]+=new Color(L(1.91f),L(5.97f),L(10.3f),L(15.26f));
                }
        }
        tex.SetPixels(pixels);tex.Apply();if(fresh)AssetDatabase.CreateAsset(tex,path);else EditorUtility.SetDirty(tex);
        foreach(var m in streetMats.Values){m.SetTexture("_Field",shade);m.SetTexture("_Lamps",tex);m.SetTexture("_Feet",contact);EditorUtility.SetDirty(m);}
    }
    // Six hundredths of a metre of clearance at each sill, with landings where slopes change.
    void CheckStreet(string id,params Vector3[] points)=>routes.Add(("Spindle "+id,points));
    void Court(){
        var edges=new[]{Sp(10.32f,0,2.57f),Sp(19,0,7.3f),Sp(28,0,12.4f),Sp(36,0,19.71f),Sp(45.9f,0,19.71f),Sp(50,0,15.6f),Sp(54,0,5.3f),Sp(100,0,5.3f),Sp(106,0,8.3f),Sp(124,0,8.3f)};
        Vector3 End(int i,int s){var p=edges[i];p.z=Well(5).z+(p.z-Well(5).z)*s;return p;}
        Vector3[] Cut(int i)=>new[]{End(i,-1)-Y,End(i,1)-Y,End(i,1),End(i,-1)};
        for(int i=1;i<edges.Length;i++){
            Join(Cut(i-1),Cut(i),bone,new[]{slate,umber,i<7?bone:stone,umber});
            foreach(int s in sides){
                var a=End(i-1,s);var b=End(i,s);
                if(i==4&&s<0){Rail(a,Sp(40,0,-19.71f));Rail(Sp(42.8f,0,-19.71f),b);}
                else if(i==9&&s>0){Rail(a,Sp(119.9f,0,8.3f));Rail(Sp(122.5f,0,8.3f),b);}
                else Rail(a,b);
                Beam(a-Y,b-Y,.64f,.83f,ox);
            }
        }
        Cap(Cut(9),stone,true);Rail(End(9,-1),End(9,1));
        Batch("Court and kiln tiles",4);
        foreach(int s in sides){
            var anchor=Sp(51,-8.9f,12*s);
            for(int j=0;j<4;j++){
                var q=Sp(j==3?45.88f:18+j*9,-1.54f,new[]{6.55f,11.6f,19.37f,19.37f}[j]*s);
                Beam(q,anchor,1.43f,1.37f,iron);
                Beam(q,q-Z*2*s+Y*.57f,1.22f,1.24f,copper);
                var head=Sp(j==3?45.7f:29+j*3.34f,30+j*1.5f,(19.41f+j*1.2f)*s);
                Bar(q,head,.222f,bronze);
                Bar(head,head+Y*1.26f,.342f,brass);
                var end=Sp(44,33+j*1.5f,34*s);
                Beam(head,end,.87f,1.11f,gun);Beam(head,end+Y*6,.63f,.62f,bronze);
                for(int t=1;t<4;t++){
                    var joint=Vector3.Lerp(q,head,.09f+.026f*t);
                    Bar(joint,joint+(head-q).normalized*.17f,.293f,brass);
                }
            }
            var p=Sp(121,-.93f,6*s);
            var toe=Sp(121,-.93f,2.19f*s);
            Beam(toe,Sp(84,-17,2.19f*s),1.21f,1.43f,gun);
            Bar(p,Sp(87,29,6*s),.221f,bronze);
        }
        Batch("Shelf stays",7);
        // A bonded stone arch leads through the annular wall to an exterior rope yard.
        for(int j=0;j<=11;j++){
            float x=52+j*4;
            Vector3 Arch(int t)=>Sp(x,3.46f+5.61f*Sin(t*PI/18),6.14f*Cos(t*PI/18));
            for(int k=0;k<18;k++){
                var a=Arch(k);var b=Arch(k+1);
                Beam(a,b,.47f,.48f,k==8||k==9?ox:stone);
                if(j!=11)Face(a,b,b-X*4,a-X*4,bone);
            }
            foreach(int s in sides){
                Block(Sp(x,1.29f,6.07f*s),.67f,4.41f,.62f,stone);
                if(j<11)Block(Sp(x+2,1.29f,6.22f*s),4.04f,4.43f,.27f,shell);
            }
        }
        Batch("Masons arch",3);
        for(int j=0;j<=8;j++){
            var a=Sp(55+j*5,0,-3.45f);
            foreach(int s in sides)Beam(a+Z*.46f*s,a+Y*1.67f+Z*.46f*s,.114f,.163f,wood);
            Beam(a+Y*1.33f-Z*.62f,a+Y*1.33f+Z*.62f,.14f,.09f,brass);
            if(j%2==0){
                var wall=Sp(55+j*5,0,4.7f);Bar(wall,wall+Y*2.3f,.073f,gun);Warm(wall+Y*2.46f);
            }
        }
        for(int j=0;j<3;j++){
            var p=Sp(54,1.51f,-3.45f);
            for(int k=0;k<180;k++){
                Vector3 Strand(int t)=>p-X*(t*.24f)+.073f*(Z*Cos(t*1.04f+2.094f*j)+Y*Sin(t*1.04f+2.094f*j));
                Bar(Strand(k),Strand(k+1),.056f,j==0?rope:j==1?shell:umber,5);
            }
        }
        foreach(float x in new[]{54,97.18f}){
            var p=Sp(x,0,-3.45f);
            Block(p+Y*.73f,.81f,1.48f,1.87f,plank);
            Bar(p+Y*1.51f-X*.45f,p+Y*1.51f+X*.45f,.47f,bronze,18);
            Eyelet(p+Y*1.51f-X*.51f,.77f,.073f,.15f,copper,22);
            for(int j=0;j<8;j++)Bar(p+Y*1.51f-X*.51f,p+Y*1.51f-X*.51f+.74f*(Z*Cos(j*PI/4)+Y*Sin(j*PI/4)),.052f,brass);
        }
        Batch("Twisting frames",6);Loop("Laying rope","Cable strain",Sp(63,2,-3.4f),1,17,.16f,.68f);
        CheckStreet("wide arch",Sp(0),Sp(13),Sp(23),Sp(27,0,2.47f),Sp(36,0,2.47f),Sp(50),Sp(102),Sp(122));
        CheckStreet("shaft lookout",Sp(122,0,-6),Sp(122,0,6));
        CheckStreet("walk the line",Sp(54,0,-1.97f),Sp(97,0,-1.97f));
    }
    partial void Kitchens();
    partial void LoomHouse();
    partial void Square();
    partial void Spindle(){
        Court();Kitchens();LoomHouse();Square();CottageEaves();SailorRail();Wash(8);BakeCourt();
    }
    partial void StreetViews(Action<string,Vector3,Vector3,float> shot){
        shot("10 Gate",Sp(16,1.64f,0),Sp(38,3,0),74);
        shot("11 Square",Sp(25,1.62f,1.9f),Sp(37,2.19f,-3),78);
        shot("12 At supper",Sp(37,1.57f,-5.1f),Sp(36,1.59f,-11),82);
        shot("13 Hearth",Sp(39.4f,1.59f,-9.14f),Sp(41.28f,1.45f,-10.4f),74);
        shot("14 Menders",Sp(29.2f,1.57f,1.64f),Sp(36,3.52f,7.1f),75);
        shot("15 Cloth",Sp(37.14f,1.55f,7.04f),Sp(38.95f,1.57f,11.7f),74);
        shot("16 Common stair",Sp(25,2.84f,4.61f),Sp(34,5.51f,4.61f),78);
        shot("17 From the stoop",Sp(39,5.84f,4.19f),Sp(32,1.28f,-6),77);
        shot("18 Upper flat",Sp(35,5.84f,7.1f),Sp(36,5.35f,11.7f),81);
        shot("19 House",Sp(43,5.84f,7.34f),Sp(43,5.43f,11.7f),83);
        shot("20 Ropewalk",Sp(53,1.62f,-.4f),Sp(91,2.05f,-3.72f),70);
        shot("21 West air",Sp(121.42f,1.61f,2.3f),Sp(174,-12,32),83);
        shot("22 Shelf",Sp(15,15.21f,-16.7f),Sp(35,2.2f,.28f),76);
        shot("23 Looking home",Sp(49,1.63f,0),Sp(25,2.66f,0),75);
        shot("24 Underwing",Sp(110,-2.59f,5.48f),Sp(119,-2.33f,6.86f),77);
        shot("25 Birds",Sp(119,-2.44f,6.16f),Sp(118.52f,-1.83f,7.58f),71);
        shot("26 Market",Sp(26.43f,1.62f,-2.16f),Sp(24,.99f,-5),82);
        shot("27 Return",Sp(46.79f,1.59f,16.87f),Sp(35,5,15),77);
        shot("28 Inspection walk",GaugePt(2,50.75f,15.05f),Sp(30,3,1),86);
        shot("29 Ramp",Sp(38.17f,5.8f,-27.72f),Sp(21,11,-41.7f),76);
        shot("30 Lining",Sp(3,1.64f,2),Sp(37,20,3),82);
        shot("31 Cistern",Sp(27.6f,1.51f,.67f),Sp(30,.87f,0),73);
        shot("32 Down the pipe",GaugePt(133,51,15),Sp(0,-17),78);
        shot("33 High over the loft",GaugePt(43,50.62f,15.1f),Sp(37,3,8),75);
        shot("34 Baskets",Sp(28.99f,1.55f,-1.86f),Sp(30.1f,1.9f,-5.91f),72);
        shot("35 Drying rack",Sp(28.77f,1.57f,2.26f),Sp(32,2.22f,4.97f),79);
        shot("36 Window garden",Sp(37.54f,1.55f,-.21f),Sp(37.19f,4.87f,4),72);
        shot("37 Street",Sp(24.21f,1.68f,.31f),Sp(40.42f,3.96f,.15f),66);
    }
 }
}
