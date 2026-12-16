using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void HpHeap(Vector3 basePoint,float r,float h,int index){
        Vector3 Pt(int j,float t){
            float a=2*PI*(j%20)/20;
            float f=(.96f+.074f*Cos(7*a+index)+.055f*Sin(12*a+4*t))*(1-.95f*t);
            return basePoint+Horiz(a)*r*f+Y*(h*(t+.031f*Sin(4*a)*t))+Z*(t*.09f);
        }
        for(int j=0;j<20;j++){
            for(int i=0;i<4;i++){
                float t=i*.25f,u=t+.25f;
                Face(Pt(j,t),Pt(j+1,t),Pt(j+1,u),Pt(j,u),Shade(hpSalt,R(.86f,1.11f)));
            }
            Face(Pt(j,1),Pt(j+1,1),basePoint+Y*h+Z*.09f,basePoint+Y*h+Z*.09f,hpSalt);
        }
        for(int j=0;j<63;j++){
            var p=basePoint+Horiz(R(0,6.28f))*r*R(.83f,1.29f);
            float w=R(.018f,.078f)*r;Block(p+Y*w*.33f,w,w,w*.86f,hpSalt);
        }
        WetTag(5);
    }
    void HpPan(Vector3 p,bool full){
        for(int j=0;j<7;j++)RingAt(p+Y*(j*.029f+.019f),.323f+.018f*j,.033f,j%2==0?srPine:srGold,22);
        Bar(p,p+Y*.043f,.33f,srDark,20);
        for(int j=0;j<16;j++){
            var d=Horiz(j*PI*.125f);
            Bar(p+d*.341f,p+d*.439f+Y*.21f,.022f,srGold,5);
        }
        WetTag(0);
        if(full)HpHeap(p+Y*.131f,.378f,.245f,7);
    }
    void HpBypasses(){
        var old=srCoat;
        var pier=GameObject.Find("/"+FlName).transform;
        foreach(int side in sides){
            string file=HpDir+"/Spill "+side+".mat";
            srCoat=AssetDatabase.LoadAssetAtPath<Material>(file);
            if(!srCoat){srCoat=new Material(old);AssetDatabase.CreateAsset(srCoat,file);}
            var p=P(530+411*side,14.431f,3388);
            Vector3 Q(float x,float y,float z)=>p+P(side*x,y,z);
            foreach(int s in sides){
                for(int i=0;i<4;i++){
                    var a=Q(-4.21f+2.1f*i,0,4.19f*s);var b=a+X*side*2.1f;
                    Beam(a+Y*.96f,b+Y*.96f,.13f,.126f,srDark);
                    Beam(a+Y*.44f,b+Y*.44f,.07f,.08f,srPine);
                    Beam(a-Y*.13f,a+Y*1.11f,.18f,.18f,srDark);
                }
                var c=Q(4.19f,0,s*4.19f);
                Beam(c-Y*.28f,c+Y*1.26f,.21f,.21f,srDark);Lantern(c+Y*1.41f);
                Beam(c+Y*.97f,Q(4.19f,.97f,0),.126f,.13f,srPine);
            }
            Beam(Q(4.19f,-.21f,0),Q(4.19f,1.17f,0),.23f,.22f,srPine);
            if(side<0){
                foreach(int s in sides){
                    var a=Q(1.94f*s,0,2.82f);
                    Beam(a,a+Y*3.23f,.158f,.184f,srDark);
                    Beam(a+Y*3.15f,a+Z*.95f+Y*2.72f,.102f,.14f,srPine);
                }
                WorkTable(Q(0,0,2.89f),3.42f,1.14f,.93f,srPine);
                Beam(Q(-2.37f,3.22f,2.82f),Q(2.37f,3.22f,2.82f),.111f,.15f,srDark);
                WetTag(0);
                for(int j=0;j<12;j++){
                    float z=-2.16f+j*.36f;
                    foreach(int t in sides){
                        var a=Q(z,3.32f,2.82f);var b=Q(z,2.51f,2.82f+t*1.38f);
                        Face(a,b,b+X*side*.36f,a+X*side*.36f,j%2==0?srRed:srCloth);
                        Face(b,b-Y*.19f,b+X*side*.36f-Y*.19f,b+X*side*.36f,j%2==0?srRed:srCloth);
                    }
                }
                WetTag(4);
                HpHeap(Q(2.26f,0,-1.91f),1.48f,1.41f,0);HpHeap(Q(2.89f,0,.51f),1.07f,.94f,1);
                HpHeap(Q(1.87f,0,1),.71f,.53f,2);
                for(int j=-1;j<=1;j++)HpPan(Q(j*1.09f,.93f,2.83f),j!=0);
                HpPan(Q(.39f,0,-1.66f),true);HpPan(Q(-1.77f,0,-1.44f),false);
            }else{
                WorkTable(Q(2.71f,0,-1.38f),1.49f,3.48f,.91f,srDark);
                foreach(int s in sides){
                    var a=Q(2.63f,0,2.33f+s*1.36f);
                    Beam(a,a+Y*3.24f,.18f,.19f,srDark);
                    Beam(a+Y*1.43f,a-X*.89f,.129f,.153f,srPine);
                }
                for(int j=0;j<5;j++){
                    float y=.48f+j*.62f;
                    Beam(Q(2.63f,y,.88f),Q(2.63f,y,3.87f),.093f,.108f,srPine);
                }
                for(int j=0;j<19;j++){
                    var a=Q(2.51f,.36f,1.17f+j*.127f);
                    var b=a+Y*R(2.49f,2.85f)+Z*R(-.15f,.18f);
                    Bar(a,b,.052f,j%4==0?srTeal:hpReed,5);
                    for(int k=1;k<7;k++){
                        var c=Vector3.Lerp(a,b,.13f*k);
                        Drum(c,c+Y*.37f+Z*(k%2==0?.16f:-.12f)-X*.081f,.041f,.013f,srGold,5);
                    }
                }
                for(int j=0;j<23;j++){
                    var a=Q(2.6f+R(-.49f,.41f),.96f+j*.016f,-2.68f+R(-.15f,.25f));
                    Drum(a,a+Z*R(1.27f,2.42f)+X*R(-.25f,.23f),.047f,.021f,hpReed,6);
                }
                HpPan(Q(2.76f,.91f,-.24f),false);
                for(int i=0;i<2;i++)for(int j=0;j<7;j++)RingAt(Q(-1.86f+i*.81f,.04f+j*.067f,3.12f),.35f,.077f,srGold,16);
                WorkTable(Q(-1.93f,0,-2.54f),3.24f,.76f,.5f,srPine);
                Stoneware(Q(-2.97f,.5f,-2.57f),.144f,srTeal);
            }
            SrPart("Harp sheds "+side,0);
            var handle=Q(side<0?.84f:1.71f,.173f,-2.32f);
            Bar(handle,handle+Y*1.87f+X*.51f*side,.046f,srPine,10);
            Beam(handle-Z*.58f,handle+Z*.58f,.092f,.113f,srGold);
            for(int j=-6;j<=6;j++){
                var tine=handle+Z*.083f*j;
                Beam(tine,tine-X*side*.118f-Y*.17f,.031f,.03f,srDark);
            }
            Beam(handle+Y*1.88f+X*side*.51f-Z*.23f,handle+Y*1.88f+X*side*.51f+Z*.23f,.073f,.068f,srGold);
            SrPart("Harp skimmer "+side,0);
            float u=8-p.x-.42f*p.y,v=8-p.z-.295f*p.y;
            var map=SunField(HpDir+"/Deck "+side+".asset",384,384,u,v,16,16,-4,32,Vector2.right);
            srCoat.SetVector("_SunBounds",new Vector4(u,v,16,16));srCoat.SetFloat("_SunHeight",32);
            srCoat.SetVector("_SunAxis",new Vector4(1,0,32,0));srCoat.SetTexture("_Field",map);
            EditorUtility.SetDirty(srCoat);
            pier.Find("Wash Bypass "+side+" pier").GetComponent<MeshRenderer>().sharedMaterial=srCoat;
            srCoat=old;
            routes.Add(("Harp platform "+side,new[]{p-X*side*4,p,Q(.71f,0,0),Q(.81f,0,1.66f)}));
        }
    }
 }
}
