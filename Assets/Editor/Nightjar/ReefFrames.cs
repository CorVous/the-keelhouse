using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void ReefFrames(){
        // Preserve the angular station of the twin lines, correcting only the shared radial profile.
        Vector3 Rib(float t,float a,float k)=>Limestone(t,a-.21f,k);
        foreach(float t in new[]{-.921f,-.634f,-.19f,.22f,.593f,.902f}){
            for(int j=0;j<162;j++){
                float a=j*PI/81,b=(j+1)*PI/81;
                Vector3[] Profile(float u)=>new[]{Rib(t-.033f,u,.637f),Rib(t-.019f,u,.551f),Rib(t+.019f,u,.551f),Rib(t+.033f,u,.637f)};
                Join(Profile(a),Profile(b),bone,new[]{pearl,j%5==0?bronze:stone,bone,slate});
                if(j<87){
                    Beam(Rib(t,a,.544f),Rib(t,b,.544f),1.48f,1.7f,glaze);
                    if(j%12==6)Beam(Rib(t,a,.537f),Rib(t,b,.537f),.48f,.51f,blueLamp);
                }
            }
        }
        for(int s=0;s<2;s++){
            float a=s==0?.61f:2.95f;
            for(int j=0;j<32;j++){
                float t=j/16f-1;
                Bar(Rib(t,a,.522f),Rib(t+.0625f,a,.522f),.94f,bronze);
                Bar(Rib(t,a+.049f,.524f),Rib(t+.0625f,a+.049f,.524f),.57f,glaze);
            }
            foreach(float t in new[]{-.92f,-.63f,-.19f,.22f,.59f,.90f}){
                var p=Rib(t,a,.522f);var basePt=P(p.x,-6,p.z);
                Drum(basePt,p,4.9f,2.07f,s==1?ox:glaze,14);
                foreach(float y in new[]{2f,5.5f,7f,9f,14f}){
                    var q=basePt+Y*(6+y);
                    Drum(q,q+Y*.71f,4.92f,4.92f,y==9?lamp:bronze,14);
                }
                Beam(p,Rib(t,a,.621f),3,4,iron);
            }
        }
        var f=GameObject.Find(Branch+"/Ballast ring frames").GetComponent<MeshFilter>();
        ReplaceReefMesh(f,WorksMesh("Seated ballast frames"));
        f.GetComponent<Renderer>().sharedMaterial=FireMat(7);
    }
 }
}
