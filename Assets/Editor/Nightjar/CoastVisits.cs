using System;
using UnityEngine;

namespace Nightjar
{
    internal sealed partial class District
    {
        internal static void Trails(Action<string,Vector3[]> route)
        {
            void R(string name,params Vector3[] points) => route(name,points);
            Vector3 L(float x,float z) => P(x,0,z);
            Vector3 A(float x,float z) => P(x,22,z);
            Vector3 H(float x,float z) => P(x,132,z);
            R("Relief map",L(0,-7),L(0,-10.54f));
            R("West pier",L(-19,69),L(-20,68),L(-86,68));
            R("Saltmouth",L(-68,-94),L(-68,68),L(-68,115));
            R("Shore birds",L(0,0),L(35,0),L(35,-42),L(35,-113));
            R("Nesting blind",L(35,-41),L(42,-41));
            R("East pier",L(131,7),L(131,-23),L(156,-23));
            R("Kiln ferry",L(87,45.5f),L(87,139));
            foreach(int side in new[]{-1,1})
            {
                string bank=side<0?"West":"East";
                for(int n=0;n<=6;n++)
                {
                    Vector3 Lane(float d,float z) => W(side,n,d,z);
                    R(bank+" towpath "+n,Lane(2,-100),Lane(2,10),Lane(2,122));
                    if(n==6) break;
                    bool up=n%2==0;
                    foreach(int dir in new[]{-1,1})
                    {
                        float a=dir<0?4:16,b=dir<0?-94:116;
                        var low=up?10:End(dir);
                        var high=up?End(dir):10;
                        R(bank+(dir<0?" south lift ":" north lift ")+n,Lane(2,low),Lane(17,low),Lane(17,up?a:b),
                            W(side,n+1,-3,up?b:a),W(side,n+1,-3,high),W(side,n+1,2,high));
                    }
                    const float neg=-42, pos=62;
                    R(bank+" inner gallery "+n,Lane(2,neg),Lane(24,neg),Lane(24,pos),Lane(2,pos));
                    R(bank+" south valve bay "+n,Lane(24,neg),Lane(24,-103));
                    R(bank+" north valve bay "+n,Lane(24,pos),Lane(24,124));
                }
            }
            KeelVisits(route);
            WesternVisits(route);
            EasternVisits(route);
            foreach(int dir in new[]{-1,1})
            {
                float z=End(dir);
                R("Aqueduct "+dir,W(-1,1,2,z),W(1,1,2,z));
                foreach(float x in dir<0?new float[]{-60,35,130}:new float[]{-48,35,118})
                    R("Aqueduct lip "+x+" / "+dir,A(x,z),A(x,dir<0?-113:134));
            }
            OrganVisits(route);
            R("Upper slips",A(-65,139),A(135,139));
            foreach(int dir in new[]{-1,1})
                R("Clay ramp "+dir,A(35+dir*100,139),A(35+dir*100,149.5f),A(35+dir*93,149.5f),L(35+dir*13,149.5f),L(35+dir*10,149.5f),L(35+dir*10,139));
            foreach(float x in new[]{-48,35,118}) R("Pottery link "+x,A(x,134),A(x,139));
            R("Quays",L(-69,139),L(87,139),L(140,139));
            R("Practice mould",L(25,139),L(25,163),L(45,163),L(45,172));
            R("Kiln alley",L(-62,172),L(137,172));
            for(int i=0;i<9;i++) R("Firing "+i,L(-57+23*i,172),L(-57+23*i,189));
            for(int i=0;i<8;i++)
                if(i!=3&&i!=4) R("Exchange "+i,L(-57+26*i,172),L(-57+26*i,159));
            R("Gate catwalk",W(-1,3,2,-100),P(-68,66,-100),P(-68,66,122));
            R("North return",W(-1,3,2,122),W(1,3,2,122));
            R("Swallow walk",W(-1,4,2,-42),W(1,4,2,-42));
            for(int i=0;i<4;i++)
                R("Crown "+i,W(-1,6,2,-42+52*i),W(1,6,2,-42+52*i));
            for(int j=0;j<3;j++)
            {
                float z=-16+52*j;
                foreach(float x in new float[]{-53,123})
                {
                    R("Cross gallery "+x+" / "+j,H(x+8.82f,z-26),H(x+8.82f,z),H(x+8.82f,z+26));
                    R("Keeper "+x+" / "+j,H(x+8.82f,z),H(x-4,z));
                }
                if(j==1)
                {
                    R("Tide hearing",H(35,z-26),H(35,z-8),H(41,z-6),H(41,z+6),H(35,z+8),H(35,z+26));
                    R("Representatives",H(35,z-26),H(50,z-23),H(50,z+2));
                }
                else
                {
                    R("Civic way "+j,H(35,z-26),H(35,z+26));
                    foreach(float x in new[]{17,53}) R("Roost "+j+" / "+x,H(x,z-26),H(x,z+26));
                }
            }
        }
    }
}
