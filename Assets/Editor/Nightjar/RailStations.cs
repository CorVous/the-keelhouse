using System;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // A three-by-five brass strip alphabet. The signboards need no fonts or unique textures.
    static readonly string[] alphabet={
        "MDBFO GI","MABFHLNM GH","CBDJNO","MABFLNM","CAMO GI","CAM GI","CBDJNOIH",
        "AM CO GI","AC BN MO","AC CLNJ","AM CGO","AMO","MAHCO","MAOC","BDJNLFB",
        "MABFHG","BDJNLFB HO","MABFHG HO","CBDGILNM","AC BN","AJNLC","ANC","AMHOC",
        "AO CM","AHC HN","ACMO"
    };
    void Lettering(string word,Vector3 center,Vector3 right,float height,Color color){
        float dx=height*.165f;
        for(int i=0;i<word.Length;i++){
            char c=word[i];if(c<'A'||c>'Z')continue;
            var anchor=center+right*((i-(word.Length-1)*.5f)*4.35f*dx);
            Vector3 Node(char ch)=>anchor+right*((ch-'A')%3-1)*dx+Y*(2-(ch-'A')/3)*height*.25f;
            foreach(var stroke in alphabet[c-'A'].Split(' '))for(int j=1;j<stroke.Length;j++){
                var a=Node(stroke[j-1]);var b=Node(stroke[j]);float w=.084f*height;
                var u=(b-a).normalized;var v=(right*Vector3.Dot(u,Y)-Y*Vector3.Dot(u,right))*(w*.5f);
                Face(a-v-u*w*.42f,a+v-u*w*.42f,b+v+u*w*.42f,b-v+u*w*.42f,color);
            }
        }
    }
    void Platforms(Track t,KeelRailway service){
        var enamel=t.name=="Gale"?H("334584"):t.name=="Salt"?H("A44526"):H("17635D");
        Block(P(0,.21f,0),.047f,.49f,.041f,copper);
        Block(P(0,.401f,0),.084f,.112f,.042f,ochre);
        Drum(-Z*.055f,Z*.041f,.076f,.076f,bronze);
        var needle=WorksMesh(t.name+" minute arm");
        for(int index=0;index<t.Count;index++){
            var stop=t.stops[index];var p=stop.platform;
            string label=t.name+" "+stop.name;
            var z=stop.access*Z;
            var foot=(t.name=="Gale"?stop.foot:RailBed(stop.foot+Y*.35f))+Y*.032f;
            var lip=p+z*9;
            Span(label+" stair",new[]{lip,foot},2.58f,.31f,0);
            routes.Add((label+" boarding",new[]{foot,lip,p,p+X*3.62f}));
            routes.Add((label+" return boarding",new[]{p,p-X*3.62f}));
            Block(p-Y*.34f,8.29f,.68f,18.12f,bone);
            foreach(int s in sides){
                var u=p+X*s*3.94f;
                Block(u+Y*.008f,.23f,.024f,18,ochre);
                Block(u-Y*.32f,.54f,.39f,18.23f,enamel);
                foreach(int edge in sides){
                    var q=u+Z*edge*8.91f;
                    Rail(q,u+Z*edge*1.32f);
                    Rail(q,p+Z*edge*8.91f+X*s*(edge==stop.access?1.27f:0));
                }
                var b=p-z*6.48f+X*s*1.96f;
                for(int j=0;j<4;j++)Block(b+Y*.48f+z*(j-1.5f)*.137f,2.33f,.075f,.127f,wood);
                foreach(int sign in sides)Block(b+Y*.22f+X*sign*.92f,.14f,.44f,.55f,bronze);
                Block(b+Y*.864f-z*.28f,2.33f,.32f,.095f,wood);
            }
            FinishPart(label+" landing",1);
            foreach(int s in sides){
                var u=p+X*s*3.33f;
                Beam(u+Y*3.57f-Z*8.1f,u+Y*3.57f+Z*8.1f,.28f,.28f,bronze);
                for(int j=-4;j<4;j++){
                    var a=p+Y*4.08f+Z*(2*j+1);var b=u+Y*3.62f+Z*(2*j+1);
                    Beam(a,b,2.02f,.11f,j%2==0?bone:shell);
                    Beam(a-Y*.09f-Z,b-Y*.09f-Z,.095f,.17f,gun);
                }
                foreach(int j in sides){
                    var a=u+Z*j*4;
                    Beam(a,a+Y*3.65f,.15f,.15f,iron);
                    Beam(a+Y*2.6f,a+Y*3.67f-X*s*1.35f,.14f,.14f,bronze);
                }
                var sign=p+Z*s*5.95f+Y*2.99f;
                Block(sign,5.88f,1,.13f,enamel);
                foreach(int end in sides){
                    Lettering(stop.name,sign+Z*end*.073f+Y*.09f,-X*end,.485f,cream);
                    Lettering(t.name.ToUpper()+" LINE",sign+Z*end*.074f-Y*.316f,-X*end,.183f,gilt);
                    Beam(sign+X*end*2.61f,sign+X*end*2.61f+Y*.86f,.052f,.052f,brass);
                }
                // The dial is always read facing the departing car, with zero at twelve.
                int leg=s==1?index:t.Count*2-1-index;
                var face=p+X*s*3.29f-Z*s*2.14f+Y*1.71f;
                Beam(face,face-Y*1.71f,.15f,.15f,bronze);
                Drum(face-Z*s*.14f,face+Z*s*.09f,.59f,.59f,bronze,32);
                Drum(face-Z*s*.16f,face-Z*s*.14f,.53f,.53f,shell,32);
                for(int j=0;j<16;j++){
                    float a=j*PI/8;var r=Y*Cos(a)+X*Sin(a);
                    var c=face-Z*s*.17f;
                    Beam(c+r*.49f,c+r*(j%4==0?.378f:.435f),.039f,.035f,black);
                }
                var pivot=ChildAt(root,"Arrival at "+stop.name,face-Z*s*.211f,s==1?0:180);
                service.pointers[leg]=Mount(pivot,needle,FinishMat(2,0),Vector3.zero).transform;
                var heading=p+X*s*2.21f+Y*2.955f-Z*s*2.14f;
                string dest=index+s<0||index+s>=t.Count?"END":t.stops[index+s].name;
                Block(heading,2.54f,.83f,.106f,deep);
                foreach(int dir in sides){
                    var q=heading+Z*dir*.062f;
                    Lettering(dest,q-Y*.117f,-X*dir,.29f,cream);
                    Lettering(dest=="END"?"ALIGHT":"NEXT",q+Y*.206f,-X*dir,.159f,gilt);
                    Beam(heading+X*dir*.78f,heading+X*dir*.78f+Y*.89f,.031f,.031f,iron);
                }
            }
            // Enamel marker at street level.
            var marker=foot+X*1.21f;Beam(marker,marker+Y*3.5f,.132f,.128f,bronze);
            Block(marker+Y*2.97f,2.81f,.94f,.124f,enamel);
            foreach(int end in sides){
                var q=marker+Y*3-Z*end*.072f;
                Lettering(stop.name,q+Y*.11f,X*end,.315f,cream);
                Lettering(t.name.ToUpper()+" LINE",q-Y*.23f,X*end,.185f,gilt);
            }
            FinishPart(label+" canopy",2);
        }
    }
 }
}
