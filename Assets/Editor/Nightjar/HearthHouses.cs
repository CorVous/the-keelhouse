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
        static Color Hue(int k)=>H(new[]{"B64525","416F6B","315777","E6A14D","83A580","497C89","AA4927","5D7876","A58243","985652"}[k]);
        public void Home(int k){
            var dye=Hue(k);
            float wall=3.15f+.28f*(k%3),ridge=wall+new[]{1.43f,2.05f,1.82f,1.48f,1.18f,1.89f,1.19f,1.95f,2.15f,1.55f}[k];
            float mid=k%3==1?6.47f:k%3==2?9.7f:8.15f;
            float head=2.62f;
            var clay=Color.Lerp(cream,dye,k%2==1?.26f:.13f);
            // Timber sills, chalk infill and high vent windows on the water side.
            foreach(int s in sides){
                float x=s*4.04f;
                BoxH(x,wall/2,8.27f,.168f,wall,7.39f,clay,Plaster);
                BoxH(2.679f*s,wall/2,4.65f,2.695f,wall,.174f,clay,Plaster);
                BoxH(3.45f*s,wall/2,11.86f,1.17f,wall,.17f,clay,Plaster);
                for(int j=0;j<6;j++){
                    float y=.094f+.17f*j;
                    BoxH(2.69f*s,y,4.63f,2.73f,.154f,.233f,dye);
                    BoxH(x,y,8.29f,.234f,.154f,7.22f,wetPine);
                }
                foreach(float z in new[]{3.72f,4.62f,8.19f,11.91f}){
                    BoxH(x,wall*.5f,z,.24f,wall+.16f,.23f,wood);
                    BoxH(x,.319f,z,.305f,.62f,.31f,dye);
                    BoxH(x,.61f,z,.32f,.085f,.32f,bronze,Brass);
                }
                BoxH(s*1.33f,wall/2,4.61f,.231f,wall,.289f,wood);
                BoxH(s*1.36f,1.3f,4.41f,.115f,2.58f,.105f,wetPine);
                BoxH(s*2.7f,1.07f,4.51f,2.67f,.111f,.22f,wetPine);
                BoxH(s*2.71f,wall-.32f,4.525f,2.65f,.122f,.22f,wood);
                BoxH(s*3.907f,wall-.08f,8.23f,.28f,.27f,8.32f,wood);
                foreach(float z in new[]{5.3f,11.33f})
                    Stock(A(s*3.857f,wall-.95f,z),A(s*2.974f,wall-.08f,z),.143f,.153f,wood);
            }
            BoxH(0,(head+wall)*.5f,4.64f,2.65f,wall-head,.23f,dye);
            BoxH(0,head,4.56f,3.34f,.13f,.283f,wood);
            BoxH(0,.43f,11.857f,5.89f,.86f,.22f,dye);
            BoxH(0,.902f,11.8f,6,.116f,.62f,wood);
            BoxH(0,wall-.13f,11.82f,6.04f,.252f,.29f,wetPine);
            BoxH(0,2.56f,11.82f,6.04f,.072f,.13f,wood);
            int bars=k%2==1?5:8;
            for(int j=0;j<=bars;j++)BoxH(5.71f*(j/(float)bars-.5f),wall*.5f+.42f,11.878f,.087f,wall-.91f,.128f,wood);
            for(int j=0;j<3;j++)BoxH(0,wall-.134f,4.62f+j*3.58f,8.4f,.24f,.225f,wetPine);
            for(int j=0;j<2;j++){
                float z0=j==0?3.02f:mid,z1=j==0?mid:12.8f;
                var a=A(0,j==0?wall+.075f:ridge,z0);var b=A(0,j==0?ridge:wall+.075f,z1);
                for(int t=-7;t<=7;t++){
                    var d=X*t*.631f;
                    Stock(a+d,b+d,.626f,.149f,k%3==0?wetRust:wetGreen,Brass);
                    Stock(a+d+Y*.087f,b+d+Y*.087f,.043f,.08f,copper,Brass);
                    if((t%3)==0)Stock(a+d-Y*.116f,b+d-Y*.116f,.155f,.245f,wood);
                }
                foreach(int s in sides){
                    var d=X*s*4.03f;
                    var lo=A(0,wall,z0);var hi=A(0,wall,z1);
                    Quad(a+d,b+d,hi+d,lo+d,dye,Plaster);
                    Stock(a+d,b+d,.28f,.242f,wood);
                }
            }
            BoxH(0,ridge-.19f,mid,9.66f,.347f,.295f,wood);
            BoxH(0,ridge+.101f,mid,9.73f,.096f,.23f,bronze,Brass);
            // Louvered shopfront and hinged leaves.
            float door=k%2==1?1:-1;
            for(int l=0;l<4;l++)BoxH(door*2.67f,1.32f+l*.303f,4.48f,1.862f,.23f,.14f,wetPine);
            for(int l=0;l<3;l++)BoxH(door*(1.83f+.837f*l),1.82f,4.36f,.062f,1.527f,.125f,wood);

            var lampBase=A(-1.726f,2.12f,4.215f);
            Stock(lampBase+Y*.51f-F*.173f,lampBase+Y*.51f+F*.373f,.082f,.121f,wetPine);
            LampH(lampBase,.51f,.69f);
            // Pattern bands mark households selling at the two halls.
            Rod(A(-1.56f,2.773f,4.19f),A(1.56f,2.773f,4.19f),.035f,bronze);
            int curtains=k%3+2;
            for(int b=0;b<curtains;b++)
                Ruffle(A(-1.38f+2.76f*(b+.5f)/curtains,2.765f,4.19f),X,2.68f/curtains,.321f+(k%2)*.082f,dye,k%2==0?Print:Fabric,.024f);
            LampH(source,wall-source.y+p.y+.23f);
            // The floor is the continuous, load-bearing timber deck below the house.
            Street(k,dye,wall,ridge,mid);
            Finish("Roof and frame "+k);
            Rest(k,dye,wall);
            Finish("Living room "+k);
            Work(k,dye);
            Finish("Workshop "+k);
        }
        void Rest(int k,Color dye,float wall){
            bool fold=k==3||k==5||k==9;
            float bedZ=k%4==2?7.15f:9.46f;
            float bedX=-3.035f;
            float depth=fold?2.32f:2.75f;
            // Raised berth, ventilated drawer fronts, turned brass pulls and valance.
            BoxH(bedX,.317f,bedZ,1.72f,.568f,depth,wetPine);
            BoxH(bedX,.629f,bedZ,1.771f,.155f,depth,cream,Fabric);
            for(int j=-1;j<=1;j++){
                float q=bedZ+depth*j/3;
                BoxH(-2.171f,.316f,q,.064f,.403f,depth*.31f,wood);
                Rod(A(-2.157f,.333f,q),A(-2.08f,.333f,q),.051f,bronze);
            }
            BoxH(bedX,.791f,bedZ+depth*.363f,1.27f,.202f,.496f,cream,Fabric);
            BoxH(bedX,.744f,bedZ-depth*.14f,1.796f,.102f,depth*.662f,dye,Print);
            Ruffle(A(-2.121f,.787f,bedZ-depth*.14f),F,depth*.658f,k%2==0?.312f:.176f,dye,Print,.024f);
            if(fold){
                foreach(int s in sides)BoxH(-2.24f,1.172f,bedZ+s*1.098f,.112f,2.34f,.133f,wood);
                BoxH(bedX,2.128f,bedZ,1.76f,.158f,2.36f,wood);
                BoxH(bedX,2.293f,bedZ,1.73f,.171f,2.35f,wetRope,Fabric);
                BoxH(-2.18f,2.512f,bedZ,.063f,.085f,2.34f,wetPine);
                for(int i=0;i<6;i++)BoxH(-2.24f,.27f+i*.341f,bedZ-1.171f,.49f,.073f,.069f,wetPine);
            }else{
                Rod(A(-2,2.412f,bedZ-1.46f),A(-2,2.412f,bedZ+1.46f),.035f,bronze);
                foreach(int s in sides)Rod(A(-2,2.412f,bedZ+s*1.43f),A(-3.979f,2.412f,bedZ+s*1.43f),.034f,bronze);
                Ruffle(A(-2,2.418f,bedZ+.94f),F,.986f,1.83f,dye,Fabric,.096f);
            }
            // Food and washing up by the rear window.
            float qz=bedZ<8?10.31f:6.15f;
            Tray(A(-2.98f,.813f,qz),1.893f,.143f,1.015f,wood);
            for(int i=0;i<2+k%3;i++){
                var c=A(-3.61f+.377f*i,.89f,qz-.14f);
                Jar(c,.197f+.081f*(i%2),i%2==0?dye:cream);
                Rod(c+.015f*Y+F*.256f,c+.022f*Y+F*.256f,.128f,cream,Glaze,12);
            }
            Stool(A(-1.69f,0,qz+.27f));
            BoxH(-3.95f,1.493f,qz,.32f,.078f,1.64f,wood);
            for(int j=-2;j<=2;j++)Jar(A(-3.86f,1.534f,qz+.307f*j),.173f+.044f*(j+2)% .091f,(j+k)%2==0?pearl:ochre,true);
            PotPlant(A(-1.144f,.976f,11.71f),1.04f,k);
            if(k%2==0)PotPlant(A(1.73f,.978f,11.73f),1.27f,k+1);
            if(k==2||k==6||k==0){
                for(int j=0;j<8;j++)for(int m=0;m<5;m++)
                    BoxH((m-2)*.434f,.042f,6.297f+j*.434f,.423f,.027f,.423f,
                        (j+m)%2==0?Shade(dye,.82f):bone,Glaze);
            }else if(k!=5&&k!=9){
            BoxH(0,.042f,7.67f,2.21f,.027f,3.316f,dye,Print);
            for(int s=-1;s<=1;s+=2){
                BoxH(0,.058f,7.67f+1.51f*s,2.19f,.014f,.086f,bone,Fabric);
                for(int j=0;j<27;j++)BoxH(-1.049f+j*.08f,.046f,7.67f+s*1.714f,.04f,.023f,.113f,wetRope,Fabric);
            }
            }
            // Doorstep offering and a small shelf for returning deliveries.
            int sign=k%2==1?-1:1;
            BoxH(2.842f*sign,.863f,4.23f,1.769f,.09f,.587f,wood);
            foreach(int s in sides)Stock(A((2.842f+s*.654f)*sign,.41f,4.49f),A((2.842f+s*.654f)*sign,.854f,4.02f),.093f,.086f,wetPine);
            PotPlant(A(3.32f*sign,.92f,4.21f),1.29f,k);
            Jar(A(2.48f*sign,.915f,4.184f),.26f,dye,true);
            // A street-facing rack by the side of each unit.
            foreach(int s in sides){
                float z=7.1f+k%3;
                BoxH(4.257f*s,1.819f,z,.218f,2.31f,2.962f,wood);
                for(int j=0;j<9;j++)BoxH(4.394f*s,.82f+.244f*j,z,.127f,.171f,2.73f,j%2==0?dye:Shade(dye,.891f));
                BoxH(4.44f*s,.65f,z,.616f,.464f,2.935f,wetPine);
                for(int j=-2;j<=2;j++)PotPlant(A(4.47f*s,.862f,z+j*.556f),.91f+.167f*Sin(k+3.7f*j),j+k);
            }
        }
    }
 }
}
