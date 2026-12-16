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
    sealed partial class HearthBay{
        void Street(int k,Color dye,float high,float ridge,float mid){
            // The dyer's first batch and the weaver's warp hang in the cross draught.
            if(k==2||k==7||k==5){
                var start=A(-4.01f,2.95f,3.155f);var end=A(4.01f,2.95f,3.155f);
                Sag(start,end,.29f,wetRope,.023f);
                foreach(int s in sides)Stock(A(s*4,3.021f,3.083f),A(s*4,2.81f,4.57f),.145f,.148f,wood);
                for(int i=0;i<10;i++){
                    if(i==4||i==5)continue;
                    float t=.077f+i*.094f;
                    var q=Vector3.Lerp(start,end,t)-Y*(1.16f*t*(1-t));
                    var col=Color.Lerp(dye,cream,.072f*i);
                    if(k==5){
                        Rod(q,q-Y*.14f,.032f,wetRope);
                        var a=q-Y*.318f;
                        Round(a,a+Y*.212f,.117f,.14f,i%2==0?cream:wetRust,Glaze);
                    }else{
                        Ruffle(q,X,.61f,1.09f+.286f*Sin(i*3+k),col,i%3==1?Print:Fabric);
                        Rod(q-Y*.072f,q+Y*.076f,.034f,wetPine,Plain);
                    }
                }
            }
            if(k==4||k==8){
                // Loft on the roof, mounted over the ridge.
                var b=A(0,ridge,mid);
                int count=k==4?3:5;
                for(int i=0;i<count;i++){
                    float x=(i-count/2)*1.12f;
                    BoxH(x,ridge+.498f,mid,1.117f,1.028f,1.191f,bone,Plaster);
                    Rod(b+X*x-F*.611f+Y*.466f,b+X*x-F*.637f+Y*.466f,.291f,wetIron,Plain,14);
                    BoxH(x,ridge+.164f,mid-.9f,1.085f,.078f,.663f,wood);
                    if(i%2==0)Jar(b+X*x-F*.93f+Y*.211f,.191f,wetRope);
                }
                foreach(int s in sides)Stock(b+Y*.994f+F*.811f*s,b+Y*1.481f,count*1.12f+.36f,.19f,dye,Brass);
            }
            if(k==6||k==3){
                // Exhaust cowl with a return bend and an apron over the roof penetration.
                var a=A(3.17f,1.87f,mid);
                var b=A(3.17f,ridge+2.493f,mid);
                Rod(a,b,.306f,iron,Brass,18);
                Round(A(3.17f,ridge-.36f,mid),A(3.17f,ridge+.33f,mid),.66f,.412f,copper,Brass,18);
                for(int j=0;j<4;j++)Rod(b-Y*(j*.53f+.21f),b-Y*(j*.53f+.073f),.35f,j==3?wetRope:wetRust,Brass);
                Round(b-Y*.051f,b+Y*.301f,.713f,.072f,bronze,Brass,18);
                Round(a,a-Y*.281f,.293f,.829f,copper,Brass,16);
            }
            if(k==0||k==1||k==6||k==9){
                for(int j=0;j<13;j++){
                    float x=-3.81f+j*.631f;
                    var c=(j+k)%4==1?cream:dye;
                    Stock(A(x,high-.151f,4.526f),A(x,2.667f,2.041f),.631f,.058f,c,Fabric);
                    BoxH(x,2.535f,2.041f,.631f,.286f,.061f,c);
                }
                foreach(int s in sides){
                    Stock(A(s*3.7f,2.611f,2.111f),A(s*3.7f,high-.216f,4.567f),.142f,.14f,wood);
                    Stock(A(s*3.7f,2.616f,2.146f),A(s*3.7f,1.691f,4.532f),.098f,.104f,wood);
                }
                BoxH(0,2.593f,2.134f,8.182f,.125f,.122f,wood);
                float x0=k%2==0?2.71f:-2.71f;
                Tray(A(x0,.739f,2.863f),1.92f,.115f,.961f,wetPine);
                if(k==1){
                    for(int j=-1;j<=1;j++)Fork(A(x0+j*.554f,.797f,2.835f),1.059f+j*.206f,bronze);
                }else if(k==9)for(int j=-1;j<=1;j++)for(int t=0;t<j+3;t++)BoxH(x0+j*.58f,.859f+.129f*t,2.92f,.548f,.107f,.768f,t==0?wetRope:bone,Fabric);
                else for(int j=-2;j<=2;j++)Jar(A(x0+j*.36f,.801f,2.79f),.26f+.036f*j,k==0?pearl:wetRust);
            }
        }
    }
    static void SouthHh(Scene s,Material district){
        var kinds=new Dictionary<string,int>{
            {"Blackened iron",1},{"Oiled oak",8},{"Painted timber",8},{"Reed green",0},{"Glazed teal",3},
            {"Limewash",0},{"Indigo cloth",2},{"Kiln brick",0},{"Quay stone",0},{"Signal ochre",1},{"Roof slate",1}};
        var use=new List<string>();
        var shade=new Dictionary<string,Material>();
        foreach(var r in s.GetRootGameObjects().SelectMany(a=>a.GetComponentsInChildren<MeshRenderer>())){
            var b=r.bounds.center;
            if(b.y>38||b.z<58||b.z>92||b.x< -46||b.x>67||r.sharedMaterials.Length!=1||!r.sharedMaterial)continue;
            var old=r.sharedMaterial;string id=old.name;
            if(id.StartsWith("Hearth return "))id=id.Substring(14);
            else if(old.shader.name!="Light Volume Samples/Light Volume PBR")continue;
            if(!kinds.TryGetValue(id,out int index))continue;
            var orig=AssetDatabase.LoadAssetAtPath<Material>("Assets/Nightjar/"+id+".mat");
            if(!orig||(old!=orig&&!old.name.StartsWith("Hearth return ")))continue;
            if(!shade.TryGetValue(id,out var m)){
                string path=HhDir+"/Hearth return "+id+".mat";
                m=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!m){m=new Material(district);AssetDatabase.CreateAsset(m,path);}
                m.CopyPropertiesFromMaterial(district);m.SetFloat("_Return",index+1);
                m.SetColor("_Base",orig.GetColor("_Color"));
                EditorUtility.SetDirty(m);shade.Add(id,m);
            }
            r.sharedMaterial=m;use.Add(id+" | "+r.transform.parent+" | "+r.name);
        }
        File.WriteAllLines(HhOut+"/South materials.txt",use);
    }
 }
}
