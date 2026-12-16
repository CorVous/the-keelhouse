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
    void SrTrough(int end){
        var p=P(1066.32f,1.96f,end==0?-1451:-1407);
        foreach(int s in sides)foreach(int t in sides){
            var a=p+P(1.03f*s,0,t*4.91f);
            Drum(a,a+Y*.44f,.35f,.286f,srSalt,9);
            Bar(a+Y*.25f,a+Y*3.17f,.086f,srTeal,8);
        }
        Block(p+Y*.467f,2.29f,.337f,10,srSalt);
        foreach(int i in sides){
            Block(p+Y*.721f+X*i*1.066f,.161f,.321f,10,srTeal);
            Beam(p+P(1.03f*i,3.11f,-5.1f),p+P(1.03f*i,3.11f,5.1f),.12f,.15f,bronze);
        }
        WetTag(2);
        for(int i=-2;i<=2;i++){
            var q=p+Z*i*2.44f;
            Beam(q+P(-1.13f,.727f,0),q+P(1.13f,.727f,0),.141f,.34f,srTeal);
            Beam(q+P(-1.13f,3.071f,0),q+P(1.13f,3.071f,0),.111f,.086f,srGold);
        }
        SrPart("Rinsing vats "+end,1,true);
        SrPair(()=>{
            for(int k=0;k<4;k++){
                var q=p+Z*(k-1.5f)*2.44f;
                Block(q+Y*.731f,2,.014f,2.318f,Shade(srTeal,.86f+.13f*k));
            }
            WetTag(7);
            for(int r=-1;r<=1;r++){
                var a=p+X*(r*.831f)+Y*3.16f;
                for(int i=0;i<4;i++){
                    var u=a+Z*(i-2)*2.44f;
                    WetCord(u,u+Z*2.44f,.118f,.019f,bone,6);
                    WetTag(0);
                    for(int j=0;j<4;j++){
                        if((i+r+j+end+3)%5==1)continue;
                        float along=.365f+j*.529f;
                        float drop=1.26f+.57f*Sin(i*2+j*5+r+end);
                        var pole=u+Z*along-Y*(.118f*4*along/2.44f*(1-along/2.44f));
                        Vector3 Fold(float v,float s)=>pole+P(.073f*Sin(v*6+i+r+j)+.039f*Cos(s*5+v*4),-v*drop,.179f*s+.086f*v*Sin(j*.59f));
                        int n=srFar?3:9,m=srFar?2:5;
                        for(int h=0;h<n;h++)for(int g=0;g<m;g++){
                            float f=h/(float)n,t=(h+1f)/n,b=-1+2f*g/m,c=-1+2f*(g+1)/m;
                            var col=(h==n-2&&j==1)?srRed:Shade(srCloth,.81f+.149f*Cos(7*(i+j)+r));
                            SrClothQuad(Fold(f,b),Fold(f,c),Fold(t,c),Fold(t,b),col,b*.19f,f*drop,c*.19f,t*drop);
                        }
                        if(!srFar){
                            var pin=pole+X*.039f;
                            Bar(pin+Y*.043f,pin-Y*.086f,.016f,srGold,6);
                        }
                    }
                }
            }
            SrPart("Offcuts "+end,1);
        });
    }
    void SrContents(){
        SrBench(0,P(1057.79f,1.951f,-1459.4f));
        SrBench(1,P(1057.98f,1.951f,-1448.55f));
        SrBench(2,P(1064.14f,1.951f,-1437.1f));
        SrBench(3,P(1058.17f,1.951f,-1409.77f));
        SrTrough(0);SrTrough(1);
        foreach(int j in sides){
            var a=P(1067,1.953f,-1430+j*5.51f);
            for(int i=-2;i<=2;i++){
                var q=a+X*i*.681f;
                Drum(q,q+Y*.43f,.19f,.166f,srDark,10);Drum(q+Y*.43f,q+Y*.49f,.262f,.262f,srPine,14);
            }
            var p=a+Z*j*.79f;
            foreach(int i in sides)Block(p+X*i*1.26f+Y*.392f,.146f,.781f,.73f,srTeal);
            WetBoard(p-X*1.944f-Z*.42f+Y*.852f,p+X*1.944f-Z*.42f+Y*.852f,p+X*1.944f+Z*.42f+Y*.852f,p-X*1.944f+Z*.42f+Y*.852f,srPine,.106f);
            Block(p+Y*.806f,3.88f,.09f,.847f,srPine);
        }
        SrPart("Counting tables",0,true);
        foreach(int j in sides){
            var q=P(1067,2.807f,-1430+j*6.3f);
            for(int i=-2;i<=2;i++){
                var v=q+X*i*.684f;
                SrBowl(v,.187f,srTeal);WetTag(7);
                for(int n=0;n<5+i;n++){
                    var dir=Rad(n*2.4f);
                    SrValve(v+Y*.117f+dir*.044f,Vector3.Cross(Y,dir),dir+Y*.45f,.083f,i+n);
                }
                WetTag(10);
            }
        }
        SrPart("Sorting",7);
    }
 }
}
