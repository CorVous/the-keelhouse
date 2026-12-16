using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // A fixed sight gives the keeper a reference against the horizon.
    // The other two stations measure deposited salt and sound the upper wind.
    void WindStation(int n,int end){
        var p=Air(end+.61f,scoops[n],insideH);
        var paint=new[]{ox,glaze,indigo}[n];
        var center=p+Y*.764f;
        Block(center,.092f,.414f,2.88f,seaBlack);
        Lettering(new[]{"TRIM SIGHT","SALT WITNESS","WIND HARP"}[n],center-X*.053f,-Z,.211f,cream);
        for(int j=0;j<=n;j++)Block(center-X*.052f-Z*1.31f+Z*.078f*j,.017f,.31f,.049f,paint);
        for(int j=-1;j<=1;j+=2){
            var q=p+Z*j*1.47f;
            Bar(q,q+Y*1.19f,.062f,bronze);
            Bar(q+Y*.07f,q+Y*.32f,.085f,gun);
            Bar(q+Y*1.19f,q+Y*1.23f,.071f,brass);
        }
        if(n==0){
            var a=p+Y*1.584f;
            Bar(p+Y*1.01f,a-Y*.23f,.061f,bronze);
            Eyelet(a,.383f,.058f,.11f,brass,40);
            Eyelet(a,.428f,.033f,.08f,gun,40);
            for(int i=0;i<48;i++){
                var u=DialDir(i*PI/24);
                Beam(a+u*.347f,a+u*(i%6==0?.232f:.303f),.012f,.012f,i%6==0?cream:gun);
            }
            foreach(var d in new[]{Y,Z})Bar(a-d*.34f,a+d*.34f,.0038f,gun,5);
            foreach(var side in sides)Beam(a+Z*.38f*side,p+Z*.916f*side+Y*1.03f,.062f,.071f,bronze);
        }else if(n==1){
            var rack=p+Y*2.09f;
            foreach(int side in sides)Bar(rack+Z*1.47f*side,p+Z*1.47f*side+Y,.043f,gun);
            Bar(rack-Z*1.52f,rack+Z*1.52f,.049f,bronze);
            for(int i=0;i<7;i++){
                var q=rack+Z*(i-3)*.381f-Y*.527f;
                Block(q,.049f,.666f,.277f,i%2==0?wetTeal:seaBlack);
                for(int j=0;j<6;j++)Block(q-X*.029f+Y*(.28f-j*.101f)+Z*.067f,.016f,.012f,j%2==0?.136f:.068f,brass);
                foreach(int side in sides)Bar(q+Y*.294f+Z*side*.105f,q+Y*.539f+Z*side*.105f,.012f,brass,5);
                for(int j=0;j<11;j++){
                    float h=.093f+.186f*(.5f+.5f*Sin(12*i+3*j))*(1+.15f*i);
                    var seed=q-X*.031f-Y*.33f+Z*(j-5)*.024f;
                    Drum(seed,seed+Y*h,.028f,.006f,j%3==0?waveWhite:shell,5,false);
                }
            }
        }else{
            Loop("Strings at the high intake","High wind",p+Y*1.81f,3.6f,42,.31f);
            var upper=p+Y*3.47f+Z*1.39f;
            var lower=p+Y*1.16f-Z*1.39f;
            var toe=upper-Y*2.31f;
            Beam(lower,upper,.146f,.16f,wood);
            Beam(toe,upper,.152f,.217f,bronze);
            Beam(lower,toe,.234f,.165f,seaCopper);
            for(int i=0;i<24;i++){
                float t=(i+1)/25f;
                var a=Vector3.Lerp(lower,toe,t);var b=Vector3.Lerp(lower,upper,t);
                Bar(a,b,.008f,i%4==0?bellMetal:brass,5);
                Bar(b-X*.121f,b+X*.12f,.036f,gun,6);
                Bar(b-X*.165f,b-X*.117f,.042f,bone,6);
            }
            Drum(toe+Y*.181f,toe+Y*1.023f,.34f,.21f,wood,16);
            Bar(toe+Y*1.023f,toe+Y*1.081f,.23f,brass);
            Bar(toe+Y*1.079f,toe+Y*1.088f,.173f,soot);
        }
        DraftPart(new[]{"Trim sight","Salt witness","Wind harp"}[n],1,false);
        // Survey stripes count off the distance from the throat. Single-sided
        // inlays use the shared double-sided metal shader, no extra colliders.
        var start=Air(0,scoops[n],insideH)+Y*.007f;
        void Strip(float x,float z,float w,float h,Color color){
            var a=start+X*x+Z*z;
            Face(a,a+X*w,a+X*w+Z*h,a+Z*h,color);
        }
        foreach(int side in sides){
            Strip(-193,1.76f*side-.081f,end+193,.162f,paint);
            for(int i=-190;i<end;i+=5){
                Strip(i,side>0?(i%20==0?1.46f:1.632f):-1.76f,.085f,i%20==0?.3f:.128f,bronze);
                if(i%20==0)Strip(i,side>0?1.29f:-1.41f,.083f,.12f,cream);
            }
        }
        for(int i=-140;i<=140;i+=28){
            var a=start+X*i+Z*2.05f+Y*.769f;
            Block(a,.89f,.37f,.055f,seaBlack);
            Lettering(new[]{"TURN","LEE","HIGH"}[n],a-Z*.032f,X,.183f,cream);
            for(int j=0;j<=n;j++)Strip(i+.267f*j,-1.64f,.112f,3.28f,paint);
        }
        DraftPart(new[]{"Turn marks","Lee marks","High marks"}[n],1,false);
    }
 }
}
