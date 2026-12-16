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
    // At the quiet end of the slope the collectors hang test strings in
    // still water. A lifted rack lets visitors read a season's growth.
    void LitRack(){
        var path=File.ReadAllLines(BlOut+"/Bearings.tsv").Single(s=>s.StartsWith("West from the counter\t")).Split('\t')[1].Split(' ').Select(t=>{
            var a=t.Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            return P(a[0],a[1],a[2]);
        }).ToArray();
        var a0=path[19];var a1=path[20];
        var along=Vector3.ProjectOnPlane(a1-a0,Y).normalized;var outward=Vector3.Cross(along,Y);
        Vector3 A(float u,float y,float w)=>Vector3.LerpUnclamped(a0,a1,.5f+u/Vector3.ProjectOnPlane(a1-a0,Y).magnitude)+Y*y+outward*w;
        var green=H("175052");var alloy=H("B37033");var shine=H("F9B960");
        void Run(float u,float h,float d,float w,float th,Color c)=>Beam(A(-u,h,d),A(u,h,d),w,th,c);
        foreach(int sign in sides){
            float u=.69f*sign;
            Beam(A(u,.56f,1.42f),A(u,1.04f,2.01f),.061f,.073f,green);
            Beam(A(u,1.012f,1.36f),A(u,1.012f,2.06f),.086f,.083f,green);
            Drum(A(u,.91f,1.408f),A(u,1.094f,1.408f),.063f,.063f,alloy,9);
        }
        Run(.81f,1.071f,1.74f,.63f,.046f,green);
        foreach(float d in new[]{1.43f,2.039f})Run(.81f,1.103f,d,.024f,.045f,alloy);
        for(int j=0;j<5;j++){
            float u=(j-2)*.308f;
            var centre=A(u,1.114f,1.758f);
            Drum(centre-Y*.036f,centre,.137f,.146f,bronze,18);
            Drum(centre,centre+Y*.006f,.132f,.132f,deep,18);
            for(int k=0;k<=j+1;k++){
                float ratio=(j+2-k)/(float)(j+2);
                float r=(.045f+.018f*j)*ratio;
                var p=centre+Y*(.007f+.014f*k)-outward*(.006f*k);
                var bot=new Vector3[28];var rim=new Vector3[28];var top=new Vector3[28];
                for(int n=0;n<28;n++){
                    float a=2*PI*n/28;
                    float flute=Sin(6*a+.2f*k)+.47f*Cos(3*a+j)+.33f*Cos(9*a+k*.17f);
                    var l=(along*Cos(a)+.89f*outward*Sin(a))*r*(1+.095f*flute);
                    bot[n]=p+l*.86f-Y*.003f;
                    rim[n]=p+l+Y*(.013f+.0043f*flute);
                    top[n]=p+l*.94f+Y*(.016f+.0043f*flute);
                }
                Join(bot,rim,k%2==0?pearl:rose);Join(rim,top,salt);Cap(top,k%2==0?shell:cream,true);
            }
            for(int i=0;i<=j;i++){
                var mark=A(u+.023f*(i-j*.5f),1.1f,1.534f);
                Beam(mark-outward*.026f,mark+outward*.026f,.011f,.009f,shine);
            }
            // The matching lines extend through the surface to ballast weights.
            var hook=A(u,1.12f,2.113f);var toe=P(hook.x,-.46f,hook.z);
            Beam(A(u,1.12f,2.016f),hook,.028f,.027f,alloy);
            Bar(hook,toe,.009f,bone,6);
            for(int i=0;i<=j+3;i++){
                var p=hook-Y*(.19f+i*.22f);
                Drum(p,p+Y*.037f,.066f,.089f,cream,10);
                Drum(p-Y*.033f,p,.021f,.067f,rose,10);
            }
            Drum(toe,toe+Y*.16f,.105f,.069f,gun,10);
        }
        Run(.82f,1.176f,1.978f,.044f,.044f,shine);
        foreach(int sign in sides)Bar(A(sign*.771f,1.09f,1.978f),A(sign*.771f,1.21f,1.978f),.026f,bronze,8);
        var mesh=new Mesh();mesh.SetVertices(verts);mesh.SetColors(colors);mesh.SetNormals(normals);mesh.SetTriangles(indices,0);
        verts.Clear();colors.Clear();normals.Clear();indices.Clear();
        var o=new GameObject("Five strings at the crossing");o.transform.SetParent(root,false);
        o.AddComponent<MeshFilter>().sharedMesh=LitAsset("Test strings",mesh);
        o.AddComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Dir+"/Bloom/Polished steps.mat");
        File.WriteAllText(LitOut+"/Rack.txt",A(0,1.65f,.89f).ToString("F3")+" to "+A(0,1.12f,1.74f).ToString("F3"));
    }
 }
}
