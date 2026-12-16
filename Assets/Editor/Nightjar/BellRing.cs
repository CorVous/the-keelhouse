using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static float Belt(int i)=>new[]{15.86f,12.53f,10.31f,7.84f}[i];
    static float StrikeZ(int i)=>pitchZ[i]-.866f*flare[i]-1.04f;
    void RingingWalks(){
        var path=new List<Vector3>{Found(51,-40,30)};
        foreach(int i in new[]{0,1,2,3}){
            if(i==1){path.Add(Found(51,4.57f,30));path.Add(Found(51,9.43f,30));}
            float z=pitchZ[i],r=Belt(i);
            path.Add(Found(51,z-2.1f,30));path.Add(Found(51,z+2.1f,30));
        }
        path.Add(Found(51,148,30));
        Span("Ringers gallery",path.ToArray(),3.8f,.66f,0,0,-16,(j,s)=>s<0?j==4:j==2||j==6||j==8||j==10);
        foreach(int j in new[]{0,path.Count-1}){
            var v=Z*(j==0?-1:1);var a=path[j];var b=a+v*2.24f;
            Block(a+v*1.11f-Y*.33f,3.8f,.66f,2.26f,plank);
            Rail(b-X*1.89f,b+X*1.89f);
            foreach(int s in sides)Rail(a+X*s*1.89f,b+X*s*1.89f);
        }
        routes.Add(("The top landing",new[]{Found(45,7,30),Found(49.14f,7,30),Found(51,7,30),Found(51,17,30)}));
        foreach(int z in new[]{-36,-8,19,38,67,94,118,142}){
            var a=Found(51,z,28.86f);
            Beam(a-X*2.29f,a+X*2.29f,.97f,1.22f,gun);
            if(z==-8||z==19||z==38){
                Beam(a+X*1.21f,Found(65,z,6),.65f,.67f,bronze);
                Beam(a+X*1.21f,Found(65,z,27),.67f,.78f,marine);
            }else Bar(P(a.x,-17,a.z),a,1.03f,gun,10);
        }
        foreach(int z in new[]{-8,67,119})Beam(Found(65,z,27),Found(65,z==119?164:z==67?119:67,27),1.46f,1.29f,marine);
        Beam(Found(65,-8,6),Found(65,67,6),1.05f,1.03f,gun);
        BellPart("Ringers truss",1);
        for(int i=0;i<4;i++){
            float z=pitchZ[i],r=Belt(i),gap=Asin(2.10f/(r+1.68f));
            Vector3 At(float angle,float dr=0,float h=0)=>Found(93,z,30+h)+Rad(angle)*(r+dr);
            Vector3[] Section(float a)=>new[]{At(a,-1.68f),At(a,1.68f),At(a,1.68f,-.57f),At(a,-1.68f,-.57f)};
            var walk=new List<Vector3>();
            const int n=46;
            float Angle(int k)=>PI+gap+(PI*2-2*gap)*k/n;
            for(int j=0;j<=n;j++){
                float a=Angle(j),b=j==n?PI+gap:Angle(j+1);
                walk.Add(At(a));Join(Section(b),Section(a),wood,new[]{plank,bronze,gun,bronze});
                foreach(int side in sides){
                    var cap=At(a,side*1.402f,.011f);
                    Beam(cap,At(b,side*1.402f,.011f),.09f,.032f,brass);
                    Bar(cap,cap+Y*.027f,.08f,gun,8);
                }
                Rail(At(a,-1.63f),At(b,-1.63f));
                if(j<n&&!(i==3&&j>=21&&j<=24))Rail(At(a,1.63f),At(b,1.63f));
                if(j%4==1){
                    var basePt=At(a,1.92f,-1.06f);
                    Beam(basePt,At(a,-1.77f,-1.06f),.37f,.68f,gun);
                    var hanger=At(a,1.9f,24);
                    Bar(basePt,hanger,.069f,brass,7);
                    Beam(hanger,Found(93,z,24+30),.42f,.54f,marine);
                    if(j%8==1)Lantern(At(a,1.91f,2.61f),false);
                }
            }
            walk.Add(At(PI));walk.Add(walk[0]);
            routes.Add((guild[i]+" circuit",walk.ToArray()));
            var east=At(PI+gap,1.68f);float finish=east.x-1989;
            var mid=Found((52.86f+finish)*.5f,z,29.69f);
            Block(mid,finish-52.86f+.045f,.62f,4.2f,plank);
            foreach(int s in sides){
                var a=Found(52.9f,z+s*2.06f,30);var b=Found(finish,z+s*2.06f,30);
                Rail(a,b);
                Beam(a-Y*.92f,b-Y*.92f,.38f,.92f,gun);
                Beam(a-Y*1.2f,Found(65,z+s*2.06f,25),.31f,.37f,bronze);
                Beam(b-Y*.96f,Found(65,z+s*2.06f,25),.31f,.37f,bronze);
                Bar(Found(65,z+s*2.22f,24),Found(65,z+s*2.22f,55),.131f,brass,8);
            }
            routes.Add((guild[i]+" bridge",new[]{Found(51,z,30),Found(57,z,30),At(PI),At(PI+.45f)}));
            BellPart(guild[i]+" collar",0);
            if(i==3)ListeningPost();
        }
    }
    void Gantry(){
        int[] spans={-69,-8,67,119,164};
        foreach(int x in new[]{65,121}){
            for(int j=0;j<spans.Length;j++){
                int z=spans[j];
                var p=Found(x,z);
                Drum(P(p.x,-21,p.z),p-Y*6,5.16f,2.81f,slate,12);
                Bar(p-Y*7,p-Y*2,3.44f,stone,16);
                foreach(int s in sides)foreach(int t in sides){
                    var a=p+X*s*1.14f+Z*t*1.19f;
                    Beam(a-Y*2.26f,a+Y*62,.717f,.739f,marine);
                }
                for(int m=0;m<8;m++){
                    var a=p+Y*m*7.5f;
                    foreach(int s in sides){
                        Beam(a+X*s*1.13f-Z*1.13f,a+X*s*1.13f+Z*1.13f+Y*7.5f,.274f,.321f,bronze);
                        Beam(a+X*1.13f+Z*s*1.13f,a-X*1.13f+Z*s*1.13f+Y*7.5f,.227f,.246f,marine);
                    }
                    Block(a,3.49f,.637f,3.51f,m%3==0?copper:gun);
                }
                if(j==spans.Length-1)continue;
                var b=Found(x,spans[j+1]);
                Beam(p+Y*54,b+Y*54,3.42f,1.88f,marine);
                Beam(p+Y*61,b+Y*61,2.89f,1.4f,gun);
                for(int k=0;k<14;k++){
                    var a=Vector3.Lerp(p,b,k/14f);var c=Vector3.Lerp(p,b,(k+1)/14f);
                    Beam(a+Y*(k%2==0?54:61),c+Y*(k%2==0?61:54),.71f,.58f,k%2==0?bronze:marine);
                }
                foreach(int s in sides){
                    var a=s>0?p:b;
                    Beam(a+Y*39,a+Y*54+Z*12*s,1.03f,1.29f,gun);
                }
            }
            BellPart(x==65?"Landward columns":"Outside columns",1);
        }
        foreach(float z in pitchZ){
            foreach(float y in new[]{54f,61f}){
                Beam(Found(65,z,y),Found(121,z,y),4.86f,1.89f,marine);
                Beam(Found(65,z-4.7f,y),Found(121,z-4.7f,y),.81f,.76f,bronze);
            }
            for(int j=0;j<12;j++){
                float x=65+j*56/12f;
                Beam(Found(x,z,j%2==0?54:61),Found(x+56/12f,z,j%2==0?61:54),.91f,.94f,gun);
            }
        }
        foreach(float z in spans)Beam(Found(65,z,59),Found(121,z,59),2.71f,1.33f,gun);
        BellPart("Headstocks",1);
    }
 }
}
