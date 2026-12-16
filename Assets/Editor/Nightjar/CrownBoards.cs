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
    const string PlanDir=Dir+"/Crown",PlanRoot="Crown • The Chart Table",PlanOut=Out+"/Crown",PlanScene="Assets/Scenes/Keelhouse Crown.unity";
    static IEnumerable<Track> ChartLines()=>Lines().Concat(new[]{GaleLine()});
    static Color MetroColor(Track line)=>H(line.name=="Sound"?"137D6A":line.name=="Salt"?"C74829":"435FAD");
    static Material PressFinish(){
        string path=PlanDir+"/Press.png";
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);
        if(!imp)throw new Exception("Missing station plate");
        imp.sRGBTexture=true;imp.alphaSource=TextureImporterAlphaSource.None;
        imp.wrapMode=TextureWrapMode.Clamp;imp.mipmapEnabled=true;imp.filterMode=FilterMode.Trilinear;
        imp.anisoLevel=6;imp.maxTextureSize=2048;
        var pc=imp.GetPlatformTextureSettings("Standalone");pc.overridden=true;pc.maxTextureSize=2048;
        pc.format=TextureImporterFormat.BC7;pc.compressionQuality=85;imp.SetPlatformTextureSettings(pc);
        imp.SaveAndReimport();
        string file=PlanDir+"/Press.mat";
        var shader=Shader.Find("Nightjar/Station enamel");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Station enamel");
        var m=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,file);}
        m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        EditorUtility.SetDirty(m);return m;
    }
    void ChartStops(){
        int i=0;var mat=PressFinish();var report=new List<string>();
        var keys=File.ReadAllLines(PlanDir+"/Stops.tsv");
        foreach(var line in ChartLines())foreach(var stop in line.stops){
            string name=line.name+" "+stop.name;var c=MetroColor(line);
            var data=keys[i].Split('\t');if(data[0]+" "+data[1]!=name)throw new Exception(name);
            var p=stop.platform;var front=Z*stop.access;var right=-X*stop.access;
            var center=p-front*8.39f+Y*1.71f;
            const float scale=.00136f,w=2048*scale,h=928*scale;
            var note=p+front*5.83f+X*stop.access*2.21f+Y*1.44f;
            var uvs=new List<Vector2>();
            void Print(Vector3 at,Vector3 normal,float width,float height,int x,int y,int dx,int dy){
                var u=Vector3.Cross(normal,Y)*width*.5f;var v=Y*height*.5f;
                Face(at-u-v,at-u+v,at+u+v,at+u-v,cream);
                Vector2 UV(int a,int b)=>new Vector2(a/2048f,1-b/2048f);
                uvs.AddRange(new[]{UV(x+2,y+dy-2),UV(x+2,y+2),UV(x+dx-2,y+2),UV(x+dx-2,y+dy-2)});
            }
            Print(center+front*.077f,front,w,h,0,0,2048,928);
            foreach(int s in sides)Print(note+front*s*.064f,front*s,1.44f,.63f,i%4*512,928+i/4*224,512,224);
            var sheet=WorksMesh("Charts "+name);sheet.SetUVs(0,uvs);EditorUtility.SetDirty(sheet);
            var print=Mount(root,sheet,mat,Vector3.zero);
            print.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
            Block(center,w+.124f,h+.128f,.134f,deep);Block(note,1.54f,.732f,.11f,c);
            foreach(int s in sides){
                var post=center+X*s*(w*.5f+.084f)-Y*1.71f;
                Drum(post,post+Y*2.48f,.064f,.062f,c,12);
                Drum(post,post+Y*.17f,.102f,.081f,bronze,10);
                Drum(post+Y*2.38f,post+Y*2.55f,.089f,.032f,gilt,12);
                Block(center+Y*s*(h*.5f+.036f),w+.188f,.051f,.176f,bronze);
                Block(center+X*s*(w*.5f+.023f),.043f,h+.085f,.155f,gilt);
                Block(note+Y*s*.343f,1.54f,.044f,.148f,bronze);
                var baseP=note-Y*1.44f+X*s*.54f;
                Beam(baseP,baseP+Y*1.14f,.066f,.075f,gun);
                Block(baseP+Y*.041f,.18f,.08f,.24f,bronze);
                Block(note+X*s*.746f,.046f,.69f,.143f,gilt);
            }
            float dx=(int.Parse(data[2])-1024)*w/2044,dy=(464-int.Parse(data[3]))*h/924;
            var pin=center+right*dx+Y*dy+front*.078f;
            Drum(pin,pin+front*.012f,.048f,.047f,black,20);
            Drum(pin+front*.012f,pin+front*.024f,.044f,.04f,gilt,20);
            Drum(pin+front*.024f,pin+front*.041f,.032f,.025f,H("EA3921"),20);
            Drum(pin+front*.041f,pin+front*.042f,.025f,.021f,H("FF5328"),20);
            FinishPart("Frame "+name,2,0,false);
            void Body(Vector3 at,Vector3 dims){
                var co=new GameObject("Case "+name,typeof(BoxCollider));co.transform.SetParent(root,false);
                co.transform.position=at;co.GetComponent<BoxCollider>().size=dims;
            }
            Body(center-Y*.36f,P(w+.26f,2.21f,.18f));
            Body(note-Y*.51f,P(1.54f,1.79f,.146f));
            var foot=(line.name=="Gale"?stop.foot:RailBed(stop.foot+Y*.35f))+Y*.032f;
            routes.Add((name+" map",new[]{foot,p+front*9,p,p-front*6.94f}));
            routes.Add((name+" notice",new[]{p,p+front*4.28f,p+front*4.28f+X*stop.access*2.19f}));
            routes.Add((name+" cars",new[]{p-X*3.64f,p,p+X*3.64f}));
            foreach(int s in sides){
                var e=X*s*.375f;
                routes.Add((name+" lane "+s,new[]{foot+e,p+front*9+e,p+e,p-front*6.91f+e}));
            }
            report.Add($"{i:D2} {name} | map {center} pin {pin} | notice {note}");
            i++;
        }
        if(i!=keys.Length||i!=20)throw new Exception("Stop list mismatch");
        File.WriteAllLines(PlanOut+"/Directories.txt",report);
    }
 }
}
