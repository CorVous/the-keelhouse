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
    Vector3 ListenBl(float x,float y,float z)=>wetVault+P(x,y,z);
    static Vector3 DripV(int family,int j,int side,float a,float t){
        float pulse=Sin(a*(3+family%3)+.19f*j+2*t),flute=.056f*Sin(13*a+3*t+j);
        float twist=.247f*Sin(a*2+j)+.17f*Cos(a*3-t);
        float wide=.619f+.083f*pulse+.05f*Sin(4*a+j);
        float r=wide+(.372f+.05f*Cos(a))*Cos(t)+flute*.41f;
        float z=Sin(t)*(.59f+.11f*pulse)+twist;
        if(family==1){
            r*=.89f+.12f*Sin(4*a+j)+.088f*Cos(7*t+2*a);
            z*=1.32f;
        }
        if(family==2){
            z+=.39f*Sin(2*a+.66f)+.24f*Cos(3*a+j);r*=.75f+.31f*Sin(a);
        }
        float k=family==0?.76f:family==1?.92f:1.18f;
        return P(Cos(a)*r,Sin(a)*r*k,z);
    }
    // A perforated mantle is built as six rounded windows joined at their shared outer seams.
    void LanternV(int j,Vector3 o,float size,Quaternion rot,int family,out Vector3 head,out Vector3 low){
        int first=verts.Count;
        if(family==3||family==4){
            var axes=new[]{X,Y,Z};
            for(int k=0;k<3;k++)foreach(int sign in sides){
                int prev=-1;
                for(int h=0;h<=12;h++){
                    float t=Min(h,12-h)/6f;
                    int start=verts.Count;
                    for(int i=0;i<24;i++){
                        float a=2*PI*i/24;
                        var d=axes[(k+1)%3]*Cos(a)+axes[(k+2)%3]*Sin(a);
                        float r=Lerp(1/Max(Abs(Sin(a)),Abs(Cos(a))),.372f+.089f*Cos(j+sign+k*1.19f)+.045f*Cos(a*3+j),t);
                        var u=(sign*axes[k]+r*d).normalized;
                        float wave=Sin(6*u.y+4*u.x+j)+.54f*Cos(9*u.z-4*u.x);
                        var p=u*(1+.089f*wave+.11f*t*t+.047f*Sin(t*PI*4)-(h<6?0:.148f));
                        p.y*=family==4?1.46f:.837f;p.x+=.17f*p.y*p.y;
                        BlPt(o+size*(rot*p),t*3.07f,size*.44f,h==6?.89f:h>6?.51f:.93f,h>6?.91f:.06f,.52f+.34f*Sin(j));
                    }
                    if(prev>=0)BlBand(prev,start,24,sign);prev=start;
                }
            }
        }else{
            int prev=-1;const int n=38;
            for(int i=0;i<24;i++){
                int start=verts.Count;float t=i*PI/12;
                for(int q=0;q<n;q++){
                    float a=q*PI*2/n;
                    var p=DripV(family,j,1,a,t);
                    BlPt(o+rot*p*size,(1-Cos(t))*1.68f+.38f*Sin(a*3+j),size*.512f,.77f+.19f*Cos(t),.5f-.47f*Cos(t),.5f+.37f*Sin(j));
                }
                if(prev>=0)BlBand(prev,start,n,1);prev=start;
            }
            BlBand(prev,first,n,1);
        }
        head=low=verts[first];
        for(int i=first+1;i<verts.Count;i++){
            if(verts[i].y>head.y)head=verts[i];
            if(verts[i].y<low.y)low=verts[i];
        }
    }
    void VaultBl(){
        var o=wetVault;
        const int n=100;
        int prev=-1;
        // The open throat faces the last bend of the path. A roof well admits daylight over the hoists.
        for(int j=0;j<=42;j++){
            int start=verts.Count;
            float f=j/42f,turn=1.57f*Clamp01((f-.39f)/.61f);
            for(int i=0;i<n;i++){
                float a=i*PI*2/n;
                float w=1+.051f*Cos(7*a+f*3)+.032f*Sin(a*19-2*f)+.034f*Sin(34*a+3*f)+.019f*Sin(50*f+7*a);
                float r=.121f+.879f*Cos(turn);
                float door=Pow(Clamp01(1-Pow(Abs(DeltaAngle(a*Rad2Deg,90))/11,2)),.4f);
                float h=Lerp(-7+22*door,33,Min(1,f/.39f))+28*Sin(turn)+Sin(19*f+a*5)*.76f;
                var p=P(55*r*w*Cos(a),h,61*r*w*Sin(a));
                BlPt(o+p,(h+5)*.244f,6,.69f+.19f*Cos(a*17+f*7),.13f,.8f);
            }
            if(prev>=0)BlBand(prev,start,n,1);prev=start;
        }
        for(int k=0;k<5;k++){
            int start=verts.Count;
            for(int i=0;i<n;i++){
                float a=i*PI*2/n;
                float r=new[]{.115f,.176f,.62f,.96f,1.16f}[k];
                float h=new[]{62,66,59,44,-7}[k];
                float door=Pow(Clamp01(1-Pow(Abs(DeltaAngle(a*Rad2Deg,90))/11,2)),.4f);
                var p=P(55*r*Cos(a),h+(k==4?22*door:0)+1.7f*Sin(a*11+k),61*r*Sin(a));
                BlPt(o+p,h*.246f,6,.78f,.04f,.38f);
            }
            BlBand(prev,start,n,1);prev=start;
        }
        BlBand(prev,0,n,1);
        BlMesh("Sounding chamber",true);
        var anchors=new List<Vector3>();var tips=new List<Vector3>();
        var rng=new System.Random(1031);
        float J(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        int no=0;
        for(int row=0;row<6;row++){
            float z=14-row*11;
            for(int col=-6;col<=6;col++){
                float x=col*6.9f+J(-1.45f,1.45f);
                if(x*x+z*z>2075||row==0&&Abs(col)<2||row==1&&col==0)continue;
                float scale=J(.91f,2.58f);
                var p=o+P(x,J(5.8f,19.5f),z+J(-2.22f,2.22f));
                if(row==0&&Abs(col)==2){scale=2.74f;p.y=col<0?8.5f:10;}
                if(row==1&&Abs(col)==1){scale=2.31f;p.y=7.8f;}
                int family=(row*3+col+10)%5;
                LanternV(no,p,scale,Quaternion.Euler(J(-32,32),J(-41,41),J(-88,88)),family,out var head,out var tip);
                anchors.Add(head);tips.Add(tip);
                if(++no%14==0)BlMesh("Listening shells "+no,true);
            }
        }
        if(verts.Count>0)BlMesh("Listening shells end",true);
        void Truss(Vector3 a,Vector3 b){
            Beam(a,b,.283f,.246f,gun);Beam(a+Y*1.48f,b+Y*1.48f,.26f,.21f,gun);
            int count=CeilToInt(Vector3.Distance(a,b)/2.9f);
            for(int i=0;i<count;i++){
                var p=Vector3.Lerp(a,b,i/(float)count);var q=Vector3.Lerp(a,b,(i+1f)/count);
                Beam(p,q+Y*1.47f,.112f,.116f,iron);Beam(q,p+Y*1.47f,.107f,.11f,iron);
            }
        }
        for(int j=0;j<6;j++){
            var mid=o+P(0,25,14-11*j);
            float w=57*Sqrt(1-Pow((14-11*j)/64f,2));
            Truss(mid-X*w,mid+X*w);
            if(j%2==0)Bar(mid-X*w+Y*2.38f,mid+X*w+Y*2.38f,.44f,metalT,12);
        }
        foreach(int s in sides)foreach(float x in new[]{11,31}){
            var p=o+P(s*x,26.61f,0);
            Truss(p-Z*48,p+Z*36);
            foreach(float z in new[]{-35,-8,23})Bar(p+Z*z,p+Z*z+Y*(x>20?26:33),.177f,gun,9);
        }
        for(int j=0;j<anchors.Count;j++){
            var p=anchors[j];
            float z=o.z+14-11*Mathf.Round((o.z+14-p.z)/11);
            var high=P(p.x,25,z);
            Beam(high,P(p.x,25,p.z),.128f,.235f,gun);
            var chain=P(p.x,25,p.z);
            Bar(chain,p-Y*.065f,.036f,bronze,6);
            Drum(p-Y*.061f,p+Y*.22f,.171f,.144f,gilt,9);
            if(j%4==0)Bar(p+Y*.22f,p+Y*.49f,.093f,iron);
        }
        MarkBl("Lines and gantries",true);
        var bench=o+P(0,.62f,21);
        Drum(bench-Y*3.7f,bench,4.93f,4.704f,slate,52);
        for(int i=0;i<36;i++){
            float a=i*PI/18,b=a+.173f;
            var p=bench+P(Cos(a),0,Sin(a))*4.69f;var q=bench+P(Cos(b),0,Sin(b))*4.69f;
            Beam(p-Y*.144f,q-Y*.144f,.49f,.352f,stone);
        }
        // Worn radial paving. Leave a narrow dark mortar joint between cut stones.
        for(int r=0;r<8;r++){
            float a0=r*.553f+.006f,a1=a0+.546f;
            int blocks=6+r*4;
            for(int j=0;j<blocks;j++){
                float a=2*PI*(j+.47f*(r%2))/blocks,b=a+2*PI/blocks-.012f/a1;
                Vector3 F(float t,float l)=>bench+P(Cos(t)*l,.027f+.003f*Sin(4*j+r),Sin(t)*l);
                var color=Shade((j+r)%5==0?bone:stone,.84f+.134f*Cos(7*j+r*12));
                Face(F(a,a0),F(b,a0),F(b,a1),F(a,a1),color);
            }
        }
        var pivot=bench+P(-.29f,0,-1.81f);
        Vector3 B(float t,float rad,float height)=>pivot+P(Sin(t)*rad,height,Cos(t)*rad);
        void Course(float a,float b,float r,float w,float h,float depth,Color tint){
            var p=B(a,r,h);var q=B(b,r,h);
            var v=(q-p).normalized;
            Beam(p-v*.011f,q+v*.011f,w,depth,tint);
        }
        for(int j=0;j<14;j++){
            float a=-.649f+j*.089f,b=a+.088f;
            Course(a,b,3.02f,.71f,.468f,.165f,Shade(cream,.92f+.062f*Sin(7*j)));
            Course(a,b,2.702f,.045f,.51f,.063f,bone);
            Course(a,b,3.31f,.201f,.748f,.577f,Shade(stone,.84f+.13f*Cos(3*j)));
            Course(a,b,3.31f,.222f,1.051f,.063f,cream);
            Course(a,b,3.202f,.019f,.924f,.024f,bronze);
        }
        foreach(float u in new[]{-.56f,-.035f,.498f}){
            Course(u-.054f,u+.054f,3.07f,.581f,.216f,.382f,slate);
            Course(u-.074f,u+.074f,3.07f,.664f,.092f,.128f,stone);
            Course(u-.068f,u+.068f,3.07f,.628f,.354f,.062f,stone);
        }
        var lampPoint=bench+P(2.88f,0,-.08f);
        Drum(lampPoint,lampPoint+Y*.7f,.28f,.207f,stone,12);
        Bar(lampPoint+Y*.701f,lampPoint+Y*.788f,.276f,bronze);
        Drum(lampPoint+Y*.78f,lampPoint+Y*1.04f,.095f,.059f,lamp,14);
        Bar(lampPoint+Y*1.035f,lampPoint+Y*1.09f,.079f,bronze);
        Drum(lampPoint+Y*.027f,lampPoint+Y*.095f,.42f,.382f,slate,16);
        Drum(lampPoint+Y*.585f,lampPoint+Y*.704f,.226f,.352f,stone,16);
        for(int j=0;j<4;j++){
            float a=j*PI*.5f;
            var v=P(Cos(a),0,Sin(a));
            Bar(lampPoint+v*.126f+Y*.769f,lampPoint+v*.078f+Y*1.074f,.011f,gun,6);
        }
        Drum(lampPoint+Y*1.068f,lampPoint+Y*1.17f,.157f,.026f,gun,15);
        for(int j=0;j<23;j++){
            float t=Sin(j*32.12f),a=j*2.399f;
            float radius=.44f+.029f*j;
            var p=lampPoint+P(radius*Cos(a),.026f,radius*Sin(a));
            float r=.096f+.052f*t;
            var c=j%7==0?rose:j%3==0?cream:gun;
            Drum(p,p+Y*.6f*r,r,.968f*r,c,8);
            Drum(p+Y*.6f*r,p+Y*1.03f*r,r,.31f*r,Shade(c,.83f),8);
        }
        MarkBl("Listening seat",true);
        File.WriteAllText(BlOut+"/Bells.txt",no+" individually shaped, suspended shells.");
        DropsBl(tips);
    }
    void DropsBl(List<Vector3> tips){
        // One shared mesh. The animation runs only along lines from a lip to the pool below it.
        var uv1=new List<Vector4>();
        for(int j=0;j<tips.Count;j++){
            var p=tips[j];var q=P(p.x,WetSea+.063f,p.z);
            int start=verts.Count;
            Drum(p-Y*.095f,p+Y*.088f,.039f,.007f,cream,6);
            while(uv1.Count<verts.Count)uv1.Add(new Vector4(p.y-q.y,j*.734f,0,0));
            for(int k=0;k<24;k++){
                var a=P(Cos(k*PI/12),0,Sin(k*PI/12));var b=P(Cos((k+1)*PI/12),0,Sin((k+1)*PI/12));
                int s=verts.Count;
                Face(q+a,q+b,q+b*.938f,q+a*.938f,cream);
                while(uv1.Count<verts.Count){
                    var d=verts[uv1.Count]-q;
                    uv1.Add(new Vector4(p.y-q.y,j*.734f,d.x,d.z));
                }
            }
        }
        var mesh=WorksMesh("Bloom Falling water");mesh.SetUVs(0,uv1);EditorUtility.SetDirty(mesh);
        var shader=Shader.Find("Nightjar/Condensation");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Condensation");
        string path=BlDir+"/Pearl rain.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        var obj=Mount(root,mesh,mat,Vector3.zero);obj.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        GameObjectUtility.SetStaticEditorFlags(obj,0);
    }
 }
}
