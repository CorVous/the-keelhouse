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
    void Limonaia(){
        foreach(int row in new[]{0,1,2}){
            float z0=-30;float top=4.36f-row*.46f;
            float left=row==0?-1.74f:row==1?12.66f:22.61f;
            float right=row==0?6.85f:left+4.47f;
            var datum=LCit(0,0,-StepSun*row);
            var lines=new List<(Vector3,Vector3)>();
            foreach(float z in new[]{-30f,-26.76f,-21.96f,-16.33f,-11,-5.6f,.24f,7.4f,13,17.51f,22.06f,26.76f,30}){

                lines.Add((datum+X*left+Z*z,datum+X*right+Z*z));
            }
            var posts=new List<Vector3>();
            foreach(var pair in lines){
                posts.Add(pair.Item2);
                if(row==0&&(pair.Item1.z-(-1110)< -20||pair.Item1.z+1110> -7))posts.Add(pair.Item1);
                if(row>0&&Abs(pair.Item1.z+1110)>2.31f)posts.Add(pair.Item1+X*.46f);
            }
            foreach(var p in posts){
                Block(p+Y*.355f,.58f,.71f,.58f,H("BDA680"));
                Block(p+Y*top*.506f,.364f,top,.376f,limewash);
                Block(p+Y*(top-.204f),.511f,.142f,.52f,H("E4CB9A"));
                Block(p+Y*top,.59f,.235f,.58f,milkS);
            }
            SunPart("Lemon pillars "+row,0,true);
            foreach(var q in lines){
                var a=q.Item1+Y*(top+.22f);var b=q.Item2+Y*(top+.22f);
                Beam(a-X*.35f,b+X*.38f,.183f,.224f,caneS);
                Beam(b-Y*.81f,b-X*.99f,.119f,.148f,huskS);
            }
            for(int j=0;j<=5;j++){
                var x=Lerp(left,right,j/5f);
                var p=datum+X*x+Y*(top+.399f);
                void RailRun(Vector3 at,bool wire){
                    void Piece(float a,float b){
                        if(wire)Bar(at+Z*a,at+Z*b,.017f,jBrass,5);
                        else Beam(at+Z*a,at+Z*b,j%5==0?.184f:.07f,j%5==0?.168f:.095f,huskS);
                    }
                    if(row!=1)Piece(z0,-z0);
                    else{Piece(z0,.31f);Piece(7.38f,-z0);}
                }
                RailRun(p,false);
                if(j!=5)for(int k=0;k<2;k++){
                    var at=p+X*(k+.44f)*(right-left)/10;
                    RailRun(at,true);
                }
            }
            SunPart("Espalier "+row,1);
            var tube=datum+X*(right-.254f)+Y*(top-.36f);
            Bar(tube-Z*30,tube+Z*30,.072f,jGreen);
            foreach(var q in lines){
                var p=q.Item2-X*.254f;
                Bar(p+Y*.2f,p+Y*(top-.34f),.033f,jBrass);
                foreach(float y in new[]{.45f,1.06f,top-.445f})Drum(p+Y*y,p+Y*(y+.089f),.071f,.071f,inkS,8);
                if(row>0||q.Item2.z< -1133)continue;
                var centre=p+Y*1.146f-X*.185f;
                Bar(centre-X*.042f,centre+X*.211f,.041f,inkS);
                Vector3 Wheel(int i)=>centre+(Y*Cos(i*PI/8)+Z*Sin(i*PI/8))*.168f;
                for(int i=0;i<16;i++){
                    Bar(Wheel(i),Wheel(i+1),.021f,clayS,6);
                    if(i%4==0)Bar(centre,Wheel(i),.013f,inkS,6);
                }
            }
            SunPart("Drip cocks "+row,2);
        }
    }
 }
}
