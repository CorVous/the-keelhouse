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
    static readonly Vector3 postDesk=PostPt(4.66f,-5.99f);
    static Vector3 Paper(float x,float z,float h=0)=>postDesk+OutD(38)*x+OutD(128)*z+Y*(.911f+h);
    readonly List<(Vector3 p,float radius)> loftBirds=new List<(Vector3,float)>();
    readonly List<Vector4> flightUV=new List<Vector4>();
    void PostBirds(bool single=false,bool retrofit=false){
        void Bird(Vector3 foot,float a,float scale,int id,bool fine=false){
            int first=verts.Count;
            loftBirds.Add((foot,.32f*scale));
            var f=OutD(a);var w=OutD(a+90);
            Vector3 Q(float x,float z,float h)=>foot+scale*(w*x+f*z+Y*h);
            var dove=id%4==1?H("F0EADC"):id%4==2?H("767F8E"):H("A8B5C2");
            var cap=id%4==1?H("DDD7CA"):H("576675");
            int n=fine?18:9;
            void Body((float z,float h,float rx,float ry)[] outline,Color[] hue,bool neck=false){
                Vector3[] Cut((float z,float h,float rx,float ry) d){
                    var row=new Vector3[n];
                    for(int k=0;k<n;k++){
                        float u=k*2*PI/n;
                        row[k]=Q(d.rx*Cos(u),d.z+(neck?d.ry*Sin(u):0),d.h+(neck?0:d.ry*Sin(u)));
                    }
                    return row;
                }
                for(int j=1;j<outline.Length;j++)Join(Cut(outline[j-1]),Cut(outline[j]),hue[Min(j-1,hue.Length-1)]);
            }
            Body(new (float,float,float,float)[]{(-.157f,.152f,.001f,.001f),(-.123f,.142f,.042f,.029f),(-.064f,.126f,.069f,.057f),(.009f,.119f,.077f,.074f),(.063f,.126f,.069f,.077f),(.108f,.142f,.051f,.055f),(.127f,.156f,.001f,.001f)},new[]{cap,dove,dove,dove,dove,dove});
            Body(new (float,float,float,float)[]{(.067f,.125f,.06f,.054f),(.072f,.164f,.059f,.057f),(.079f,.187f,.051f,.049f),(.083f,.207f,.042f,.043f),(.091f,.228f,.038f,.044f),(.096f,.246f,.038f,.043f),(.095f,.263f,.031f,.035f),(.095f,.273f,.018f,.021f),(.095f,.276f,.001f,.001f)},
                 new[]{dove,H("615477"),H("317771"),H("3C6065"),cap,cap,cap,cap},true);
            Drum(Q(0,.127f,.236f),Q(0,.176f,.221f),.013f,.0038f,gun,8);
            Drum(Q(0,.126f,.243f),Q(0,.155f,.237f),.011f,.005f,paperD,7);
            for(int k=-3;k<=3;k++){
                var o=Q(.005f*k,-.092f,.136f);var tip=Q(.012f*k,-.226f+.003f*k*k,.183f);
                var v=w*.0084f*scale;
                Face(o-v,o+v,tip+v,tip-v,k%2==0?cap:inkD);
            }
            foreach(int s in sides){
                Vector3 Pt(float x,float z,float h)=>Q(s*x,z,h);
                var an=Pt(.026f,-.016f,.013f);
                Bar(an,Pt(.032f,-.034f,.083f),.005f*scale,H("B85549"),6);
                for(int k=-1;k<=1;k++)Bar(an,Pt(.029f+k*.016f,.027f-Abs(k)*.009f,.004f),.0034f*scale,rose,5);
                Bar(an,Pt(.031f,-.042f,.003f),.0031f*scale,rose,5);
                var eye=Pt(.0364f,.104f,.248f);
                Bar(eye-w*s*.003f*scale,eye+w*s*.0028f*scale,.0087f*scale,H("FCAA32"),10);
                Bar(eye+w*s*.0027f*scale,eye+w*s*.004f*scale,.0057f*scale,H("160F10"),10);
                if(fine)Bar(eye+w*s*.004f*scale+Y*.002f,eye+w*s*.0046f*scale+Y*.002f,.00152f,paperD);
                var edge=new[]{Pt(.036f,.035f,.182f),Pt(.068f,.061f,.156f),Pt(.079f,.035f,.109f),Pt(.074f,-.014f,.093f),Pt(.057f,-.084f,.111f),Pt(.022f,-.198f,.188f),Pt(.046f,-.074f,.181f)};
                var centre=Pt(.086f,-.025f,.147f);
                for(int k=0;k<edge.Length;k++)Face(centre,edge[k],edge[(k+1)%edge.Length],centre,k==4?cap:dove);
                for(int k=0;k<2;k++){
                    float z=-.047f-.026f*k;
                    var u=Pt(.082f-k*.008f,z-.018f,.116f+k*.01f);
                    var b=Pt(.081f-k*.008f,z+.013f,.178f);
                    Face(u,u+f*.013f*scale,b,b-f*.014f*scale,inkD);
                }
                if(fine){
                    for(int k=0;k<6;k++){
                        var v=Pt(.077f-k*.003f,-.081f,.121f+.011f*k);
                        var b=Pt(.028f-k*.003f,-.167f-.006f*k,.162f+.006f*k);
                        Face(v,b,b+Y*.006f*scale,v+Y*.014f*scale,k%2==0?cap:H("586781"));
                    }
                    Bar(Pt(.027f,-.022f,.034f),Pt(.028f,-.024f,.047f),.008f*scale,s<0?goldD:patinaD,9);
                }
            }
            for(int k=first;k<verts.Count;k++){
                var q=(verts[k]-foot)/scale;
                flightUV.Add(new Vector4(Vector3.Dot(q,f)+.025f,q.y-.138f,Vector3.Dot(q,w),a*Deg2Rad));
            }
        }
        if(single){Bird(Vector3.zero,0,1,0,true);return;}
        Bird(Paper(1.236f,-.123f),199,1.24f,0,true);
        Bird(Dv(172,13.807f,1.1f),15,1.14f,1,true);
        Bird(Dv(184,13.807f,1.1f),-14,1.09f,2,true);
        for(int i=0;i<9;i++)for(int j=0;j<72;j++){
            float a=5*j+2.5f;
            if(j%6==0||Abs(DeltaAngle(a,180))<30||i<3&&(Abs(DeltaAngle(a,90))<10||Abs(DeltaAngle(a,270))<10||Abs(DeltaAngle(a,30))<10))continue;
            if((i*17+j*53+i*j*11)%31<=10||(i*19+j*7+i*j)%13!=1)continue;
            Bird(Dv(a,13.439f,.972f+1.238f*i),a+180+Sin(i*71+j)*48,1.13f,i+j);
        }
        Bird(Dv(252,7.498f,postTop+1.1f),33,1.17f,1);
        Bird(Dv(258,7.498f,postTop+1.1f),219,1,2);
        var mesh=retrofit?root.Find("Ridge Homing flock").GetComponent<MeshFilter>().sharedMesh:
            PostPart("Homing flock",5).GetComponent<MeshFilter>().sharedMesh;
        if(mesh.vertexCount!=flightUV.Count||retrofit&&!mesh.vertices.SequenceEqual(verts))throw new Exception("Pigeon geometry drift");
        mesh.SetUVs(0,flightUV);EditorUtility.SetDirty(mesh);
    }
 }
}
