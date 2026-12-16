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
    // Take the actual upper rings of the existing thirty columns, including their individual twists.
    void ForestCrowns(){
        var f=GameObject.Find("10 Pearl arcade").GetComponent<MeshFilter>();
        var pts=f.sharedMesh.vertices;
        var tops=new Dictionary<Vector3,List<Vector3>>();
        var keys=new List<Vector3>();
        for(int k=0;k<pts.Length;k+=4){
            if(!pts[k].Equals(pts[k+3])||pts[k].y<30)continue;
            var p=f.transform.TransformPoint(pts[k]);
            if(!tops.ContainsKey(p)){tops.Add(p,new List<Vector3>());keys.Add(p);}
            tops[p].Add(f.transform.TransformPoint(pts[k+1]));
        }
        var centres=keys.Where(a=>tops[a].Count==32).ToArray();
        if(centres.Length!=30)throw new Exception("Missing crowns "+centres.Length);
        var log=new List<string>();int count=0;
        foreach(var p in centres){
            var contour=tops[p].ToArray();
            float radius=contour.Average(v=>(p-v).magnitude);
            var last=contour;
            for(int j=0;j<6;j++){
                float ratio=new[]{1.048f,1.05f,1.065f,1.021f,.925f,.315f}[j];
                float h=new[]{-.72f,.23f,.64f,.91f,1.52f,1.74f}[j];
                var ring=new Vector3[32];
                for(int k=0;k<32;k++){
                    var r=contour[k]-p;
                    ring[k]=p+r*ratio+Y*(h+.72f*Sin(k*PI*.3125f+p.x)+.43f*Cos(k*PI*.4375f));
                }
                if(j>0)Join(last,ring,new[]{stone,rose,cream,salt,shell,stone}[j]);
                last=ring;
            }
            var bolt=p+Y*1.72f;
            Drum(p,bolt,3.27f,3.05f,bronze,18);
            Drum(bolt,bolt+Y*.24f,3.2f,3.24f,ochre,18);
            log.Add($"Crown {++count} at {p:F2} radius {radius:F2}");
        }
        HousePart("Scalloped collection lips");
        int bridges=0;
        void Arch(int i,int j,float rise,float radius){
            var a=centres[i]-Y*1.88f;var b=centres[j]-Y*1.88f;
            var spine=Vector3.ProjectOnPlane(b-a,Y);var side=Vector3.Cross(spine,Y).normalized;
            float crest=Max(a.y,b.y)+rise;
            Vector3 Node(float t){
                float x=.5f-.5f*Cos(PI*t);
                float peak=(1-x)*(crest-a.y)+x*(crest-b.y);
                return Vector3.Lerp(a,b,x)+Y*(peak*Sin(PI*t)+rise*.174f*Pow(1-Abs(2*t-1),6));
            }
            Vector3[] last=null;Vector3 prior=Vector3.zero;
            for(int h=0;h<=24;h++){
                float t=h/24f;
                var mid=Node(t);
                var n=Vector3.Cross(side,(Node(t+.001f)-Node(t-.001f)).normalized);
                var ring=new Vector3[16];
                float size=radius*(.46f+.86f*Pow(Abs(Cos(PI*t)),3));
                for(int q=0;q<16;q++){
                    float angle=q*PI/8;
                    float scallop=1+.106f*Cos(angle*5+3*t)+.084f*Sin(7*angle+t);
                    ring[q]=mid+size*scallop*(side*Sin(angle)*1.3f+n*Cos(angle));
                }
                if(last!=null){
                    Join(last,ring,bone,new[]{cream,bone,H("D5AF96"),salt,shell,H("FDE4C7"),cream,bone});
                    var keystone=mid+Y*size*1.03f;
                    Beam(prior,keystone,.82f,.47f,copper);
                }
                prior=mid+Y*size*1.03f;
                last=ring;
            }
            var boss=Node(.5f);
            Drum(boss-Y*radius*.858f,boss+Y*radius*.61f,radius*.43f,radius*.68f,bronze,14);
            Drum(boss-Y*radius*.966f,boss-Y*radius*.834f,radius*.54f,radius*.52f,ochre,14);
            log.Add($"Arch {i+1} to {j+1} crown {boss:F2}");bridges++;
        }
        // Paired funnels meet over the central grading run. Leave alternate bays open to the sky.
        for(int i=0;i<12;i+=2)Arch(i,i+1,14+i*.44f,3.45f);
        for(int i=12;i<30;i+=4)Arch(i,i+1,27+3*Sin(i),5.65f);
        for(int i=0;i<10;i++)Arch(i,i+2,7.75f,2.06f);
        HousePart("Grader arches");
        for(int i=12;i<28;i++){
            if((centres[i]-centres[i+2]).magnitude>60)continue;
            Arch(i,i+2,9.74f,2.83f);
        }
        for(int i=0;i<12;i++){
            var j=Enumerable.Range(12,18).Where(x=>x%2==i%2).OrderBy(x=>(centres[i]-centres[x]).sqrMagnitude).First();
            if(Vector3.ProjectOnPlane(centres[i]-centres[j],Y).magnitude>16)Arch(i,j,10.63f,2.56f);
        }
        HousePart("Flying arches");
        log.Add($"{count} crowns and {bridges} arches");
        File.WriteAllLines(CrustOut+"/Springing.txt",log);
    }
 }
}
