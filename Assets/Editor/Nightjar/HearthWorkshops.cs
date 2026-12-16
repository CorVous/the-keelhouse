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
    sealed partial class HearthBay{
        void Fork(Vector3 o,float h,Color tint){
            float gap=.133f*h;
            Round(o,o+Y*(.219f*h),h*.045f,h*.032f,tint);
            var root=o+Y*(h*.34f);
            for(int j=0;j<10;j++){
                Vector3 Pt(int k)=>root+F*(gap*Cos(k*PI/10))-Y*(gap*Sin(k*PI/10));
                Rod(Pt(j),Pt(j+1),h*.022f,tint);
            }
            foreach(int s in sides){
                var a=root+F*s*gap;
                Rod(a,o+F*s*gap+Y*h,h*.022f,tint);
                Rod(a+Y*h*.46f,a+Y*h*.497f,h*.032f,gun);
            }
        }
        void BayTools(float y,Color dye){
            for(int t=0;t<2;t++){
                BoxH(3.76f,y+t*.63f,8.392f,.49f,.091f,4.94f,wood);
                for(int i=0;i<11;i++){
                    float z=6.31f+.394f*i;
                    if((i+3*t)%5==1)continue;
                    if(t==0)Jar(A(3.731f,y+.051f,z),.19f+.107f*(1+Cos(i*7)),i%3==1?dye:bone,i%2==1);
                    else for(int j=0;j<3;j++)
                        BoxH(3.73f,y+.747f+j*.119f,z,.421f,.11f,.349f,(j+i)%3==0?dye:wetRope,Fabric);
                }
                foreach(int s in sides)Stock(A(3.98f,y-.411f+t*.63f,8.392f+2.21f*s),A(3.54f,y+t*.63f,8.392f+2.21f*s),.081f,.071f,wood);
            }
        }
        void Work(int k,Color dye){
            if(k!=2&&k!=5&&k!=8){
                float z=k==3?9.47f:k==6?7.43f:8.27f;
                Tray(A(2.867f,.871f,z),1.688f,.14f,k==3?3.93f:4.716f,wood);
                Stool(A(1.56f,0,z-(k==3?.21f:1.26f)));
            }
            if(k==0||k==3||k==7)BayTools(1.68f,dye);
            if(k==0){
                // A balance, weights and sample baskets of graded shell.
                var mid=A(2.78f,.944f,8.35f);
                Round(mid,mid+Y*.174f,.326f,.129f,bronze);
                Rod(mid,mid+Y*1.17f,.058f,bronze);
                var top=mid+Y*1.072f;
                Rod(top-F*1.093f+Y*.054f,top+F*1.093f-Y*.054f,.038f,gun);
                foreach(int s in sides){
                    var hook=top+F*(.924f*s)-Y*(.045f*s);var b=hook-Y*.681f;
                    for(int j=0;j<3;j++)Rod(hook,b+w.Horiz(2*PI*j/3)*.371f,.014f,bronze);
                    Round(b-Y*.092f,b,.246f,.404f,bronze,Brass,18);
                    for(int j=0;j<(s>0?7:2);j++){
                        var o=b+w.Horiz(2.4f*j)*.186f;
                        Round(o,o+.054f*Y,.081f,.063f,cream,Glaze,8);
                    }
                    for(int j=0;j<5;j++){
                        var q=A(2.34f+.208f*j,.946f,8.39f+s*1.717f);
                        Round(q,q+Y*(.102f+.022f*j),.064f+.01f*j,.063f,gun);
                        Rod(q+Y*(.101f+.022f*j),q+Y*(.155f+.022f*j),.041f,bronze);
                    }
                }
            }else if(k==1){
                // Forks mounted on open-ended resonators, graduated by pitch.
                foreach(int s in sides)Rod(A(3.831f,1.264f,8.31f+s*2.236f),A(3.831f,2.66f,8.31f+s*2.236f),.044f,bronze);
                BoxH(3.817f,2.679f,8.31f,.23f,.096f,4.73f,wetPine);
                for(int j=-5;j<=5;j++){
                    float z=8.31f+j*.403f;
                    Rod(A(3.746f,2.69f,z),A(3.746f,1.756f+.103f*j,z),.058f,j%2==0?bronze:stone);
                }
                for(int j=0;j<5;j++){
                    float z=6.72f+j*.737f,h=1.14f-.111f*j;
                    var tint=j%2==0?wetPine:wood;
                    BoxH(2.88f,.99f,z,1.315f,.092f,.515f,tint);
                    foreach(int s in sides)BoxH(2.88f,1.102f,z+s*.232f,1.315f,.178f,.047f,tint);
                    BoxH(2.877f,1.217f,z,1.347f,.07f,.537f,wood);
                    BoxH(3.501f,1.11f,z,.045f,.179f,.49f,gun,Plain);
                    Rod(A(2.8f,1.246f,z),A(2.8f,1.28f,z),.089f,gun);
                    Fork(A(2.8f,1.28f,z),h,j==2?bronze:stone);
                }
                Rod(A(2.097f,.968f,7.55f),A(2.169f,.968f,8.19f),.019f,wood,Plain);
                Rod(A(2.071f,1.017f,8.21f),A(2.246f,1.017f,8.21f),.074f,wetRust,Fabric);
            }else if(k==2){
                // Blue vats sit in the raised work floor, below skeins hung out to oxidise.
                BoxH(2.857f,.242f,8.28f,2.085f,.487f,5.64f,wood);
                BoxH(1.656f,.113f,8.28f,.33f,.229f,5.71f,wetPine);
                for(int j=0;j<3;j++){
                    var c=A(2.69f,.48f,6.607f+j*1.712f);
                    Round(c,c+Y*.473f,.615f,.73f,wetPine,Plain,28,false);
                    for(int u=0;u<3;u++)Rod(c+Y*(u*.19f+.02f),c+Y*(u*.19f+.086f),.647f+u*.045f,gun,Brass,28);
                    Rod(c+Y*.29f,c+Y*.462f,.68f,H(j==0?"162B48":j==1?"233754":"238084"),Glaze,28);
                    Rod(c+F*.17f+Y*.458f,c+X*.55f+Y*1.23f-F*.29f,.031f,wood,Plain);
                }
                var beam=A(2.541f,2.61f,8.29f);
                Stock(beam-F*2.93f,beam+F*2.93f,.086f,.097f,wood);
                foreach(int s in sides)Rod(beam+F*s*2.75f,beam+F*s*2.75f+Y*1.148f,.027f,bronze);
                for(int j=0;j<12;j++){
                    var col=Color.Lerp(cream,wetBlue,Clamp01(.18f*j));
                    if(j==6||j==7)continue;
                    var q=beam+Y*.061f+F*(j*.455f-2.51f);
                    Ruffle(q-X*.095f,F,.27f,.744f+.238f*Sin(3*j+1),col,j%3==0?Print:Fabric);
                    Ruffle(q+X*.064f,F,.27f,.58f,col);
                    Stock(q-X*.113f,q+X*.075f,.256f,.041f,col,Fabric);
                }
            }else if(k==3){
                // Shift house. A pot of tea, enamel mugs and a peg for each apron.
                var c=A(2.928f,.943f,8.64f);
                Round(c,c+.331f*Y,.571f,.471f,wetGreen,Glaze,22);
                Round(c+Y*.331f,c+Y*.413f,.48f,.093f,cream,Glaze,22);
                Rod(c+Y*.401f,c+Y*.487f,.076f,bronze);
                Round(c-X*.34f+Y*.17f,c-X*.674f+Y*.47f,.141f,.081f,wetGreen,Glaze);
                foreach(int s in sides)Rod(c+F*s*.395f+Y*.29f,c+F*s*.204f+Y*.66f,.03f,wetPine,Plain);
                Rod(c+F*.204f+Y*.66f,c-F*.204f+Y*.66f,.03f,wetPine,Plain);
                for(int j=0;j<6;j++){
                    Jar(A(2.34f+.36f*(j%3),.951f,9.61f+j/3*.461f),.275f,j%2==0?cream:wetGreen);
                    float x=1.73f+.395f*j;
                    Rod(A(x,2.11f,4.72f),A(x,2.164f,5.011f),.034f,bronze);
                    if(j==2||j==4)continue;
                    Ruffle(A(x,2.14f,4.94f),X,.297f,1.286f,j%3==0?dye:wetGreen,Fabric,.025f);
                }
            }else if(k==4||k==6){
                // The incubator and the soup kitchen share red clay, with different working surfaces.
                if(k==4){
                    for(int i=0;i<4;i++){
                        var d=A(2.781f,.94f,6.584f+i*1.133f);
                        Round(d,d+Y*.17f,.41f,.501f,wetRope,Fabric,16);
                        for(int j=0;j<7;j++){
                            var q=d+Y*.17f+w.Horiz(2*PI*j/7)*.301f;
                            Round(q,q+Y*.172f,.061f,.119f,i%2==0?pearl:cream,Glaze);
                            Round(q+Y*.172f,q+Y*.279f,.12f,.028f,cream,Glaze);
                        }
                        var lamp=A(2.66f,2.05f,6.59f+i*1.133f);
                        LampH(lamp,1.302f,.63f);
                    }
                }else{
                    for(int j=0;j<3;j++){
                        var c=A(2.91f,.94f,5.996f+j*1.402f);
                        Round(c,c+Y*.46f,.432f,.54f,wetRust,Glaze,18);
                        Rod(c+Y*.46f,c+Y*.501f,.567f,iron);
                        Rod(c+Y*.501f,c+Y*.506f,.474f,j%2==0?ochre:kelpM,Glaze);
                        Rod(c+Y*.51f,c+Y*.892f-X*.436f,.026f,wetRope,Plain);
                        for(int m=0;m<5;m++){
                            var q=c+Y*.511f+w.Horiz(m*2.41f)*.286f;
                            Rod(q,q+Y*.05f,.058f,m%2==0?wetRust:cream,Plain);
                        }
                    }
                    for(int j=0;j<3;j++)Stool(A(2.6f,0,10.54f)+X*(j-1)*.86f);
                }
            }else if(k==5){
                // The net loft's floats are held on the head rope. A clear bay faces the repair bench.
                foreach(int s in sides){
                    BoxH(2.85f,1.391f,8.19f+s*2.21f,.146f,2.79f,.167f,wetPine);
                    BoxH(2.85f,.07f,8.19f+s*2.21f,1.03f,.14f,.244f,wood);
                }
                var a=A(2.839f,2.65f,5.97f);var b=a+F*4.43f;
                Sag(a,b,.341f,wetRope,.041f);
                Vector3 Top(float t)=>Vector3.Lerp(a,b,t)-Y*(1.364f*t*(1-t));
                for(int j=0;j<16;j++){
                    var c=Top(j/16f);var d=Top((j+1f)/16);
                    Quad(c,d,d-Y*1.994f,c-Y*1.994f,wetRope,Net);
                    if(j%2==1)continue;
                    Round(c-Y*.163f,c+Y*.027f,.096f,.119f,j%4==0?wetRust:cream,Glaze);
                    Rod(c-Y*2.09f,c-Y*1.91f,.044f,gun);
                }
                Stool(A(1.8f,0,8.68f));Tray(A(2.09f,.77f,10.39f),1.29f,.092f,1.16f,wood);
                for(int j=0;j<7;j++)Rod(A(1.978f,.858f+j*.064f,10.29f),A(1.978f,.92f+j*.064f,10.29f),.281f,wetRope,Fabric,16);
            }else if(k==7){
                // A treadle loom, warp beam, heddles and shuttle.
                foreach(int s in sides){
                    BoxH(2.91f,1.304f,8.321f+s*1.168f,.167f,2.59f,.129f,wood);
                    Rod(A(2.21f,1.05f,8.3f+s*1.07f),A(2.91f,2.018f,8.3f+s*1.07f),.045f,bronze);
                }
                Rod(A(2.917f,2.512f,7.08f),A(2.917f,2.512f,9.57f),.088f,wetPine,Plain);
                for(int j=0;j<33;j++){
                    float z=7.291f+.061f*j;
                    Rod(A(2.911f,2.512f,z),A(2.51f,1.427f,z),.011f,j%3==0?dye:cream,Fabric,5);
                }
                var a=A(2.51f,1.411f,7.287f);var b=A(2.054f,1.103f,7.287f);
                Rod(a-F*.14f,a+F*2.14f,.058f,wood,Plain);
                Quad(a,a+F*2,b+F*2,b,dye,Print);
                Rod(b,b+F*2,.15f,dye,Fabric,14);
                Ruffle(b+F-X*.143f,F,1.932f,.6f,dye,Print,.01f);
            }else if(k==8){
                for(int i=0;i<4;i++){
                    float z=6.12f+i*1.228f;
                    for(int j=0;j<3;j++){
                        float y=.66f+j*.94f;
                        BoxH(3.226f,y,z,1.221f,.904f,1.213f,wood);
                        Rod(A(2.609f,y,z),A(2.571f,y,z),.352f,wetRope);
                        Rod(A(2.57f,y,z),A(2.566f,y,z),.288f,wetIron,Plain);
                        BoxH(2.424f,y-.329f,z,.54f,.07f,.851f,wetPine);
                        for(int n=0;n<5;n++)BoxH(2.419f,y+.389f,z+.226f*n-.43f,.461f,.058f,.18f,n==1?cream:dye);
                    }
                }
                Stool(A(1.79f,0,9.47f));Jar(A(1.748f,.514f,9.47f),.343f,cream);
            }else{
                // Water ledger. Folios and tied bundles of receipt slips, stored above the damp.
                for(int j=0;j<5;j++){
                    float y=.3f+.524f*j;
                    BoxH(3.684f,y,8.226f,.536f,.104f,5.726f,wetPine);
                    for(int i=0;i<23;i++){
                        if(i%7==j||j==2&&i<9)continue;
                        float h=.296f+.138f*Abs(Sin(i*4.157f+j));float z=5.567f+.236f*i;
                        var col=(i+j)%4==1?dye:(i+j)%4==2?wetGreen:(i+j)%4==3?wetBlue:bone;
                        BoxH(3.679f,y+.055f+h/2,z,.452f,h,.201f,col,Fabric);
                        BoxH(3.445f,y+.12f,z,.018f,.041f,.208f,wetRope,Fabric);
                    }
                }
                BoxH(2.543f,.953f,8.18f,.93f,.026f,.746f,cream,Fabric);
                for(int j=0;j<10;j++)BoxH(2.321f+j*.056f,.972f,8.18f,.013f,.006f,.42f+.073f*Cos(8*j),wetBlue,Plain);
                Jar(A(2.86f,.95f,8.86f),.232f,wetBlue,true);
            }
        }
    }
 }
}
