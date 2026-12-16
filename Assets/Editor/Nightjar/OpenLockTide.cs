using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class OpenLock
    {
        // A still section through the tide cycle. The drive is external.
        // Stonework is collidable, open water follows the existing sea convention.
        static readonly Color flow=Hue("379CA4"), froth=Hue("BDEBDA"), bronze=Hue("92512D");

        static void Beam(Hull h,Vector3 a,Vector3 b,float width,float depth,Color c,Vector3? face=null)
        {
            Vector3 dir=(b-a).normalized;
            Vector3 reference=face??(Abs(dir.y)>.96f?Vector3.forward:up);
            Vector3 across=Vector3.Cross(reference,dir).normalized*width*.5f;
            Vector3 rise=Vector3.Cross(dir,across).normalized*depth*.5f;
            Vector3[] Rect(Vector3 centre)=>new[]{centre-across-rise,centre-across+rise,centre+across+rise,
                centre+across-rise,centre-across-rise};
            var x=Rect(a); var y=Rect(b);
            for(int i=0;i<4;i++)
                h.Skin(new[]{x[i],y[i]},new[]{x[i+1],y[i+1]},c,c,true);
            h.Cap(x,a,c,-dir);
            h.Cap(y,b,c,dir);
        }
        static void Pier(Hull h,Vector3 top,float r,float baseR,Color color,float bottom=-12)
        {
            Vector3[] Station(float y,float radius)=>Curve(25,i=>V(top.x+radius*Cos(i*PI/12),y,top.z+radius*Sin(i*PI/12)));
            var foot=Station(bottom,baseR);var waist=Station(Lerp(bottom,top.y,.36f),r);
            var cap=Station(top.y,r);
            h.Skin(foot,waist,basalt,color);
            h.Skin(waist,cap,color,color);
            h.Cap(cap,top,color,up);
            h.Cap(foot,V(top.x,bottom,top.z),steel,-up);
        }
        void Wheel()
        {
            var h=new Hull();
            // The race stays fixed. Boxes occupy the seaward face, clear of the
            // access track in the bore and the inspection stay on the crest.
            Vector3 Seat(float a,float r,float z)=>centre+(rim*Cos(a)+up*Sin(a))*r+outward*z;
            Vector3[] Hoop(float r,float z)=>Curve(161,i=>Seat(i*PI/80,r,z));
            h.Skin(Hoop(218,30),Hoop(218,53),steel,bronze);
            h.Skin(Hoop(218,53),Hoop(182,53),bronze,steel);
            h.Skin(Hoop(182,53),Hoop(182,30),shadow,steel);
            const int count=30;
            for(int i=0;i<count;i++)
            {
                float a=(i+.22f)*PI*2/count;
                // Open, raked mouths facing the direction of travel. The outer
                // lip breaks the water at the bottom of the wheel.
                Vector3 A(float da,float r,float z)=>Seat(a+da,r,z);
                var low=A(-.076f,190,53);
                var high=A(-.012f,228,53);
                var lip=A(.084f,224,53);
                var heel=A(.034f,189,53);
                var depth=outward*25;
                var points=new[]{heel,low,high,lip};
                for(int j=0;j<3;j++)
                {
                    var x=points[j];var y=points[j+1];
                    h.Skin(new[]{x,y},new[]{x+depth,y+depth},j==1?brass:bronze,brass);
                    h.Skin(new[]{x,y},new[]{x+depth,y+depth},shadow,steel,true);
                }
                h.Cap(new[]{low+depth,high+depth,lip+depth,heel+depth},(low+high+heel+lip)*.25f+depth,
                    bronze,outward);
                Beam(h,high+depth,lip+depth,2.8f,2.8f,safety,outward);
                Beam(h,lip,lip+depth,3,3,brass);
            }
            // Paired bearings carry the moving rim on a stationary mounting.
            foreach(int k in new[]{-1,1})
            {
                Vector3 at=centre+rim*k*236+outward*18-up*87;
                Pier(h,at,21,58,steel);
                Beam(h,at-outward*46,at+outward*29,42,31,brass);
            }
            h.StoreMesh(root,mat,"27  Lift wheel and scoop belt");
        }

        // Monotonic invert level through every turn, independent of the plan bend.
        static Vector3[] Run(Vector3[] keys)
        {
            var path=Plan(keys);
            int k=0;
            for(int j=0;j<keys.Length-1;j++)
            {
                int steps=Max(4,CeilToInt((keys[j+1]-keys[j]).magnitude/7));
                for(int i=0;i<steps;i++)path[k++].y=Lerp(keys[j].y,keys[j+1].y,i/(float)steps);
            }
            return path;
        }

        static void Channel(Hull stonework,Hull water,Vector3[] keys,float width,float thickness,Color casing,
            bool openBottom=false)
        {
            var p=Run(keys);
            int n=p.Length;
            float r=width/2;
            var side=Curve(n,i=>Vector3.Cross(up,p[Min(n-1,i+1)]-p[Max(0,i-1)]).normalized);
            Vector3[] At(float w,float v)=>Curve(n,i=>p[i]+w*side[i]+v*up);
            void Strip(float a,float b,float slope,Color c,Color d)
            {
                water.Skin(At(a,slope),At(b,slope),c,d,true);
            }
            Strip(-r,-r*.87f,0,froth,flow);
            Strip(-r*.87f,0,0,flow,fresh);
            Strip(0,r*.87f,0,fresh,flow);
            Strip(r*.87f,r,0,flow,froth);
            if(openBottom)return;
            float s=Clamp(width*.095f,1.55f,4.5f);
            foreach(int k in new[]{-1,1})
            {
                var edge=At(k*r,-2);var l=At(k*r,3.5f);var x=At(k*(r+s),3.5f);
                var hem=At(k*(r+s),0);var keel=At(k*(r+s*.55f),-thickness);
                bool turn=k>0;
                stonework.Skin(edge,l,verd,ash,turn);
                stonework.Skin(l,x,brass,safety,turn);
                stonework.Skin(x,hem,casing,casing,turn);
                stonework.Skin(hem,keel,casing,steel,turn);
                foreach(int j in new[]{0,n-1})
                    stonework.Cap(new[]{edge[j],l[j],x[j],hem[j],keel[j]},
                        (x[j]+edge[j])*.5f,bronze,j==0?p[0]-p[1]:p[j]-p[j-1]);
            }
            stonework.Skin(At(-r-s*.55f,-thickness),At(r+s*.55f,-thickness),steel,steel);
            foreach(int j in new[]{0,n-1})
            {
                var a=p[j]-side[j]*r;var b=p[j]+side[j]*r;
                stonework.Cap(new[]{a,b,b-up*thickness,a-up*thickness},p[j]-up*thickness*.5f,verd,j==0?p[0]-p[1]:p[j]-p[j-1]);
            }
        }
        void Distribution()
        {
            var load=new Hull();var water=new Hull();
            // Wheel discharges over the west shoulder. Keep the trough to the
            // north of the inspection route. The east chute ends in the forebay.
            Channel(load,water,new[]{
                V(-545,387,136),V(-515,374,194),V(-496,356,279),V(-454,350,335),
                V(-362,337,337),V(75,286,337),V(640,222,337),V(739,216,352),
                V(828,177,479),V(801,143,607),V(712,121,700),V(637,99,720),V(590,66,727)
            },41,13,chalk);
            var fall=Run(new[]{V(-568,408,143),V(-553,403,137),V(-545,387,136)});
            water.Skin(Curve(fall.Length,i=>fall[i]-rim*11),Curve(fall.Length,i=>fall[i]+rim*11),froth,flow);
            water.Skin(Curve(fall.Length,i=>fall[i]+rim*11),Curve(fall.Length,i=>fall[i]-rim*11),froth,flow);
            // Cantilever the water course off the north edge of the head girder.
            for(int i=0;i<=12;i++)
            {
                float x=-390+i*90f;
                float y=DeckLevel(x);
                Beam(load,V(x,y-19,300),V(x,y+4,341),17,12,ash);
            }
            Pier(load,V(829,169,479),18,50,ash);
            Pier(load,V(801,126,607),16,43,ash);
            Pier(load,V(713,111,700),15,30,basalt);
            Pier(load,V(-525,352,190),23,50,steel);
            Beam(load,V(-557,371,121),V(-508,364,224),46,17,steel);
            // Visible paired pressure mains from the head channel above the
            // crossing into the two covered storage sections.
            foreach(float x in new[]{-170f,328f})
            {
                float y=DeckLevel(x)+22;
                foreach(int s in new[]{-1,1})
                {
                    float u=x+16*s;
                    Beam(load,V(u,y,337),V(u,y,241),21,21,bronze);
                    Beam(load,V(u,y+10,241),V(u,y-39,241),21,21,brass);
                    foreach(int z in new[]{262,319})
                        Beam(load,V(u,y,z-2),V(u,y,z+2),24,24,steel);
                }
            }
            // The oval pool is the low pressure buffer. At its southern
            // outlet a lifted gate feeds the old lock under the north rim.
            Channel(load,water,new[]{
                V(155,55,404),V(152,50,365),V(145,19,281),V(140,2,246),V(140,-.18f,217)
            },80,17,ash);
            foreach(int s in new[]{-1,1})
            {
                float x=155+s*51;
                Pier(load,V(x,133,391),13,24,steel);
                Beam(load,V(x,85,375),V(x,140,375),10,15,bronze);
                Beam(load,V(x,93,366),V(x,139,366),3,3,brass);
            }
            Beam(load,V(93,135,386),V(217,135,386),27,13,basalt);
            Beam(load,V(107,91,384),V(203,91,384),12,49,bronze);
            Beam(load,V(104,67,384),V(206,67,384),18,5,safety);
            for(int i=-2;i<=2;i++)Beam(load,V(155+19*i,68,376),V(155+19*i,115,376),4,6,brass);
            // Two arms collect the organ outlets and taper into the sea mouth.
            foreach(int s in new[]{-1,1})
            {
                Channel(load,water,new[]{V(35+s*64,-.26f,-185),V(35+s*80,-.28f,-276),
                    V(35+s*98,-.33f,-397),V(35+s*74,-.35f,-553),V(18+s*42,-.43f,-725),
                    V(17+s*34,-.68f,-793)},62,6,ash,true);
            }
            // The old pressure wall carries the organ. Leave the perimeter
            // path open underneath the outlet lips and keep both drops clear
            // of the central access. The two tanks discharge on different heads.
            foreach(int k in new[]{-1,1})
            {
                float u=35+k*65, x=35+k*102;
                float foot=k<0?-121:244, seat=k<0?211:194;
                var pivot=V(x,68,-208);
                var inlet=V(foot,seat,-208);
                Pier(load,pivot,12,23,basalt);
                Beam(load,pivot,V(foot+k*57,seat-8,-208),23,30,ash);
                Beam(load,pivot,inlet,23,25,steel);
                Beam(load,pivot-Vector3.forward*18,inlet-Vector3.forward*18,13,15,brass);
                Beam(load,pivot+V(0,-5,-18),pivot+V(-k*31,-5,-18),15,16,bronze);
                Beam(load,inlet+V(0,-3,-18),inlet+V(0,10,-18),19,19,basalt);
                Beam(load,V(u,49,-199),V(u,64,-226),15,14,steel);
                float spill=k<0?32:23;
                foreach(int sign in new[]{-1,1})
                {
                    float xx=u+sign*27;
                    Beam(load,V(xx,56,-175),V(xx,56,-209),12,16,chalk);
                    Beam(load,V(xx,-7,-213),V(xx,64,-206),13,15,ash);
                    Beam(load,V(xx,7,-222),V(xx,57,-214),7,7,bronze);
                }
                Beam(load,V(u-27,58,-202),V(u+27,58,-202),23,13,basalt);
                Beam(load,V(u-23,46,-199),V(u+23,46,-199),12,24,bronze);
                Beam(load,V(u-23,spill+1,-206),V(u+23,spill+1,-206),9,4,safety);
                Channel(load,water,new[]{V(u,spill,-177),V(u,spill,-208),
                    V(u,spill*.72f,-231),V(35+k*79,1,-259),V(35+k*80,-.24f,-278)},42,9,chalk);
            }
            load.StoreMesh(root,mat,"28  Header and sluice");
            water.StoreMesh(root,mat,"29  Stored tide",false);
        }

        static float DeckLevel(float x)=>Lerp(330,196,(x+510-47)/1156);
        const float WestEdge=-25, EastEdge=210;
        const float Transfer=-311;
        void Equaliser()
        {
            var a=V(WestEdge,DeckLevel(WestEdge),Transfer);
            var b=V(EastEdge,DeckLevel(EastEdge),Transfer);
            Reach("32  Equalising bridge",Plan(a,b),10,basalt,chalk,
                t=>.78f+.22f*Arc(t,0,1),t=>8+9*Pow(2*t-1,2),.11f);
            if(survey!=null)return;
            var pipes=new Hull();
            foreach(int k in new[]{-1,1})
            {
                var off=V(0,-39,10*k);
                Beam(pipes,a+off,b+off,12,13,k==1?verd:brass);
                foreach(float t in new[]{.18f,.52f,.84f})
                {
                    var support=Vector3.Lerp(a,b,t);
                    Beam(pipes,support+off-up*8,support+V(0,-13,6*k),4,5,steel);
                }
            }
            pipes.StoreMesh(root,mat,"33  Transfer mains");
        }
        static float Opening(float x)
        {
            float d=Min(Abs(x-WestEdge),Abs(x-EastEdge));
            return SmoothStep(0,1,InverseLerp(7,13,d));
        }

        // The two header tanks project beyond the old harbour at unequal
        // lengths. A binding beam at each end connects the two inspection rims.
        void Vault(int k)
        {
            bool west=k<0;
            float x=west?WestEdge:EastEdge;
            float y=DeckLevel(x);
            float span=west?307:204;
            float outer=x+k*span;
            float near=228, far=west?-774:-471;
            float depth=west?76:65;
            string prefix=west?"30  Long tank":"31  Short tank";
            Vector3 Corner(float u,float z)=>V(u,y,z);
            if(survey!=null)
            {
                survey(prefix+" access",new[]{Corner(x,296),Corner(x,near)});
                survey(prefix+" inner edge",new[]{Corner(x,near),Corner(x,far)});
                survey(prefix+" ocean end",new[]{Corner(x,far),Corner(outer,far)});
                survey(prefix+" outer edge",new[]{Corner(outer,far),Corner(outer,near)});
                survey(prefix+" head",new[]{Corner(outer,near),Corner(x,near)});
                return;
            }
            var body=new Hull();
            var frame=new Hull();
            var water=new Hull();
            float mid=(x+outer)*.5f;
            void Rail(float u,float a,float b)
            {
                void Section(float p,float q)=>Beam(body,V(u,y+.53f,p),V(u,y+.53f,q),.65f,1.06f,bronze);
                if(Abs(u-x)<10)
                {
                    Section(a,Transfer-16);
                    Section(Transfer+16,b);
                }
                else Section(a,b);
            }
            // Short landing follows the crossfall of the aqueduct exactly.
            var a=V(x-6,DeckLevel(x-6)+.018f,296);
            var b=V(x+6,DeckLevel(x+6)+.018f,296);
            var c=V(x-6,y,near);var d=V(x+6,y,near);
            // Split the twisting surface along the run so there is no large
            // diagonal crease between the sloping header and the flat rim.
            body.Skin(Curve(21,i=>Vector3.Lerp(a,c,i/20f)),Curve(21,i=>Vector3.Lerp(b,d,i/20f)),ash,chalk);
            body.Skin(new[]{a,c},new[]{a-up*6,c-up*6},basalt,steel,true);
            body.Skin(new[]{b,d},new[]{b-up*6,d-up*6},basalt,steel);
            body.Skin(new[]{a-up*6,c-up*6},new[]{b-up*6,d-up*6},steel,steel,true);
            // Water seats within the walls. The lower slab spans the
            // branching piers. Leave the whole canyon open down its length.
            Beam(body,V(mid,y-depth+8,far-8),V(mid,y-depth+8,near+8),span+14,16,basalt);
            foreach(float u in new[]{x,outer})
            {
                Beam(body,V(u,y-depth/2,far-9),V(u,y-depth/2,near+9),18,depth,ash);
                Beam(body,V(u,y-7,far-9),V(u,y-7,near+9),21,7,chalk);
                Beam(body,V(u,y-depth+3,far-9),V(u,y-depth+3,near+9),23,10,steel);
                Beam(body,V(u,y+.008f,far),V(u,y+.008f,near),1.24f,.016f,safety);
                Rail(u-8,far+9,near-9);Rail(u+8,far+9,near-9);
            }
            foreach(float v in new[]{far,near})
            {
                Beam(body,V(x+k*9,y-depth/2,v),V(outer-k*9,y-depth/2,v),18,depth,ash);
                Beam(body,V(x+k*9,y-9,v),V(outer-k*9,y-9,v),21,9,lime);
                Beam(body,V(x+k*9,y-depth+1,v),V(outer-k*9,y-depth+1,v),23,7,steel);
                Beam(body,V(x+k*9,y+.012f,v),V(outer-k*9,y+.012f,v),1.23f,.024f,safety);
            }
            float level=y-7;
            var pool=new[]{V(x,level,near),V(outer,level,near),V(outer,level,far),V(x,level,far)};
            water.Cap(pool,V(mid,level,(near+far)/2),fresh,up);
            // The beams span between supports. Pipe pairs deep in the soffit
            // are substantially smaller than the tanks and larger than a street.
            int ribs=west?5:3;
            for(int i=0;i<=ribs;i++)
            {
                float u=Lerp(x,outer,i/(float)ribs);
                float drop=i==0||i==ribs?8:17;
                Beam(frame,V(u,y-depth-drop*.5f,far-9),V(u,y-depth-drop*.5f,near+9),13,drop,steel);
                if(i==ribs)continue;
                float p=u+k*span/ribs*.46f;
                Beam(frame,V(p,y-depth-6,far),V(p,y-depth-6,near),14,14,i==1?brass:verd);
            }
            void Fork(float u,float z,float bearing)
            {
                float h=y-depth;
                float seat=h-71;
                Pier(frame,V(u,seat,z),25,54,basalt);
                Pier(frame,V(u,seat+11,z),29,30,steel,seat-9);
                foreach(float t in new[]{.09f,.91f})
                {
                    float xx=Lerp(x,outer,t);
                    Beam(frame,V(u,seat,z),V(xx,h-15,z+bearing),32,31,ash);
                    Beam(frame,V(xx,h-15,z+bearing),V(xx,h-2,z+bearing),38,42,steel);
                }
                Beam(frame,V(x-k*8,h-12,z+bearing),V(outer+k*8,h-12,z+bearing),41,24,basalt);
            }
            if(west)
            {
                Fork(-297,163,24);
                Fork(-305,-153,14);
                Fork(-206,-477,21);
                Fork(-204,-620,-105);
            }
            else
            {
                Fork(372,167,-5);
                Fork(371,-96,12);
                Fork(298,-421,0);
            }
            // Deep flared end shutters discharge through the tank floor.
            foreach(int i in new[]{-1,1})
            {
                float u=mid+i*span*.22f;
                Beam(frame,V(u,y-depth,far-12),V(u,y+3,far-12),span*.27f,12,steel);
                Beam(frame,V(u,y-depth+7,far-18),V(u,y-6,far-18),span*.22f,7,bronze);
            }
            body.StoreMesh(root,mat,prefix+" shell");
            frame.StoreMesh(root,mat,prefix+" frame");
            water.StoreMesh(root,mat,prefix+" water",false);
        }
    }
}
