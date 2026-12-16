using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class OpenLock
    {
        static readonly Vector3
            W=V(-410,6,-80), E=V(459,18,22), S=V(35,18,-410),
            westTip=V(-64,12,-716), eastTip=V(92,12,-716),
            vane=V(-695,54,-397), salt=V(970,54,-400),
            high=V(-787,422,588), bridge=V(-510,330,296), hook=V(740,196,296),
            inlet=V(80,72,420), elbow=V(1128,118,18), head=V(-510,72,720), toe=V(670,72,720),
            axle=V(-690,78,134), centre=V(-690,221,134);
        static readonly Vector3 rim=V(180,0,162).normalized;
        static readonly Vector3 outward=Vector3.Cross(up,rim);
        static readonly Vector3 crest=centre+up*235+outward*92;
        static Vector3 Q(float x,float z)=>V(x,0,z);
        internal static void Survey(Action<string,Vector3[]> route)=>new OpenLock(null,null,route).Draw();
        void Draw()
        {
            // The existing harbour and its raised paths are the only old geometry.
            // Door centre lines extend back as far as the tested perimeter circuit.
            void Door(string title,Vector3 start,Vector3 exit,Vector3 end,Vector3 bend,Color c)
            {
                survey?.Invoke(title+" sill",new[]{start,exit});
                var a=exit+(exit-start).normalized*25;
                Reach(title,Plan(exit,a,bend,end),6.5f,basalt,c,t=>Arc(t,.18f,.86f),null,.11f,true);
            }
            Door("01  West draft",Q(-215,-42),Q(-218,-42),W,Q(-321,-57),ash);
            Door("02  Salt intake",Q(285,62),Q(288,62),E,Q(392,57),lime);
            Door("03  Seaward tongue",Q(35,-181),Q(35,-184),S,Q(35,-300),ash);
            Door("04  Reservoir ramp",Q(9.5f,212),Q(9.5f,215),inlet,Q(56,337),chalk);
            Reach("05  Western mole",Plan(vane,Q(-476,-580),Q(-253,-687),westTip),11,basalt,chalk,
                t=>.97f*Arc(t,.04f,.96f),t=>Lerp(24,6,t),.32f);
            Reach("06  Eastern mole",Plan(eastTip,Q(379,-681),Q(817,-603),salt),9,ash,lime,
                t=>Max(.92f*Arc(t,.02f,.62f),.89f*Arc(t,.67f,.98f)),t=>Lerp(6,20,t*t),.33f);
            Reach("07  Port fork",Plan(S,Q(-52,-528),Q(-76,-644),westTip),7,steel,ash,
                t=>Arc(t,.14f,.84f));
            Reach("08  Starboard fork",Plan(S,Q(86,-522),Q(103,-640),eastTip),7,steel,ash,
                t=>Arc(t,.14f,.84f));
            Reach("09  Heel of the fin",Plan(W,Q(-545,-189),vane),15,basalt,ash,
                t=>.86f*Arc(t,.1f,.67f));
            // A single continuous climb on the outside. The face flares into
            // a sea wall. The deep cut under the crest admits the axle road.
            Reach("10  Ocean blade",Plan(vane,Q(-973,-244),Q(-1096,39),Q(-1034,341),Q(-904,525),high),
                29,basalt,chalk,t=>.67f*Arc(t,.33f,.71f),t=>17+17*Bell(t,.53f,.5f),.21f);
            Reach("11  Saddle",Plan(high,Q(-669,528),Q(-573,424),bridge),26,steel,ash,
                t=>.82f*Arc(t,.015f,.91f),t=>23+5*Sin(PI*t),.18f);
            // Thin compression stay. Both ends seat into solid shell. Its
            // underside remains above the bore, including at the crown joint.
            Reach("11b  Crown stay",Plan(high,crest),7,steel,ash,
                t=>.962f+.038f*Sin(PI*t),t=>6+4*Pow(2*t-1,2),.19f);
            Reach("12  High aqueduct",Curve(251,i=>Vector3.Lerp(bridge,hook,i/250f)),
                33,chalk,lime,t=>Max(Arc(t,.05f,.835f),.79f*Arc(t,.858f,.991f)),
                t=>23+15*Pow(2*t-1,2),.16f);
            Reach("13  Eastern abutment",Plan(hook,Q(934,231),elbow),
                25,ash,lime,t=>.79f*Arc(t,.06f,.86f),t=>24+12*Cos(t*PI*.55f),.32f);
            var outside=Plan(elbow,Q(1149,-200),Q(1110,-303),salt);
            var curl=Plan(E,Q(597,27),Q(704,-54),Q(675,-153),Q(552,-200),
                Q(535,-301),Q(646,-390),Q(819,-399),salt);
            var sill=Plan(E,Q(610,104),Q(792,99),Q(988,2),elbow);
            Reach("14  White Hook",curl,15,chalk,lime,
                null,t=>13+7*Bell(t,.35f,.23f)+8*Bell(t,.81f,.25f),.29f);
            Reach("14b  Salt pan wall",outside,23,ash,lime,null,t=>26-11*t,.31f);
            Reach("14c  Evaporation sill",sill,10,verd,chalk,null,null,.13f);
            Reach("15  Thrust shoe",Plan(W,Q(-537,0),axle),13,steel,ash,
                t=>.72f*Arc(t,.15f,.64f),t=>11+17*Bell(t,1,.37f),.14f);
            Reach("16  Bearing race",Plan(axle,Q(-819,272),Q(-800,412),Q(-666,615),head),
                14,basalt,ash,t=>.82f*Arc(t,.52f,.92f),t=>13+15*Bell(t,0,.24f),.19f);
            Reach("17  Penstock",Plan(toe,Q(746,622),Q(791,482),hook),20,verd,chalk,
                t=>.58f*Arc(t,.22f,.8f),null,.18f);
            Vector3 Reservoir(float a)=>V(80+590*Cos(a),72,720+300*Sin(a));
            for(int j=0;j<4;j++)
            {
                var run=Curve(97,i=>Reservoir((j-1+i/96f)*PI/2));
                Reach(new[]{"18  Forebay","19  East lip","20  Long return","21  West lip"}[j],
                    run,17,ash,chalk,null,null,.22f);
            }
            Vault(-1);
            Vault(1);
            Equaliser();
            if(survey!=null)return;
            Bearing();
            Water(Reservoir,sill,outside,curl);
            Crowns();
            Wheel();
            Distribution();
        }

        // Centre the race around the walk through the eye. Flanges and a deeply
        // recessed bore are separate turns of the same closed, load-bearing section.
        void Bearing()
        {
            var g=new Hull();
            const int n=161;
            Vector3 Axial(int i,float r,float z)
            {
                float a=i*2*PI/(n-1);
                return centre+(rim*Cos(a)+up*Sin(a))*r+outward*z;
            }
            Vector3[] previous=null;
            void Turn(float radius,float z,Color c,Color? end=null)
            {
                var path=Curve(n,i=>Axial(i,radius,z));
                if(previous!=null) g.Skin(previous,path,c,end??c);
                previous=path;
            }
            Turn(219,-31,steel);
            Turn(219,24,basalt,steel);
            Turn(215,31,brass);
            Turn(210,31,steel);
            Turn(208,26,shadow);
            Turn(187,26,basalt);
            Turn(184,34,brass);
            Turn(176,36,steel);
            Turn(162,36,brass,safety);
            Turn(157,31,brass);
            Turn(157,-30,basalt,shadow);
            Turn(162,-34,brass);
            Turn(181,-34,steel);
            Turn(184,-31,brass);
            Turn(219,-31,basalt);
            g.StoreMesh(root,mat,"22  The great bearing");

            // Two swept horn-shaped saddles keel into the water and cradle the
            // outside of the race. Keep the opening and the road beneath it clear.
            foreach(int k in new[]{-1,1})
            {
                var foot=new Hull();
                var rows=new List<Vector3[]>();
                for(int i=0;i<=36;i++)
                {
                    float t=i/36f;
                    float h=Lerp(-13,k<0?206:281,t);
                    float arc=Sqrt(Max(0,219*219-(221-h)*(221-h)));
                    float inner=Max(48,arc-22);
                    float outer=Max(inner+24,309-78*t+31*Pow(1-t,4));
                    float rz=31+72*Pow(1-t,2);
                    Vector3 C(float x,float z)=>centre+up*(h-centre.y)+rim*(x*k)+outward*z;
                    var next=new[]{C(inner,-rz*.6f),C(outer-13,-rz),C(outer,-rz*.65f),
                        C(outer,rz*.65f),C(outer-13,rz),C(inner,rz*.6f),C(inner,-rz*.6f)};
                    rows.Add(next);
                    if(i==0||i==36)foot.Cap(next,C((inner+outer)*.5f,0),steel,i==0?-up:up);
                }
                for(int i=0;i<6;i++)
                    foot.Skin(Curve(rows.Count,j=>rows[j][i]),Curve(rows.Count,j=>rows[j][i+1]),
                        k<0?basalt:ash,k<0?basalt:chalk,k<0);
                foot.StoreMesh(root,mat,k<0?"23  Rear saddle":"24  Thrust saddle");
            }
        }

        void Water(Func<float,Vector3> reservoir,Vector3[] sill,Vector3[] outside,Vector3[] curl)
        {
            var g=new Hull();
            // Leave the existing marsh surface in place and meet its four edges.
            void Surface(float x,float u,float z,float v)
            {
                var a=V(x,-.65f,z);var b=V(u,-.65f,v);
                g.Cap(new[]{a,V(u,-.65f,z),b,V(x,-.65f,v)},(a+b)/2,deep,up);
            }
            Surface(-12000,-218,-12000,12000);Surface(288,12000,-12000,12000);
            Surface(-218,288,-12000,-184);Surface(-218,288,215,12000);
            var cap=Curve(384,i=>reservoir(i*2*PI/384)-up*6);
            g.Cap(cap,V(80,66,720),fresh,up);
            // Each boundary follows the actual wall centre, so even the
            // concave salt hook meets the water on both sides.
            var pool=new List<Vector3>();
            foreach(var s in new[]{sill,outside})
                for(int i=0;i<s.Length-1;i++)pool.Add(V(s[i].x,-.41f,s[i].z));
            for(int i=curl.Length-1;i>0;i--)pool.Add(V(curl[i].x,-.41f,curl[i].z));
            FillBasin(g,pool);
            g.StoreMesh(root,mat,"25  Water levels",false);
        }

        static void FillBasin(Hull g,List<Vector3> p)
        {
            // Clockwise from above in XZ. Clip consecutive ears, including the cut
            // behind the tongue which is invisible to a simple radial fan.
            float Cross(Vector3 a,Vector3 b,Vector3 c)=>Vector3.Cross(b-a,c-a).y;
            while(p.Count>2)
            {
                int n=p.Count;
                for(int i=0;i<=n;i++)
                {
                    if(i==n)throw new InvalidOperationException("Check the brine sill boundary.");
                    var a=p[(i+n-1)%n];var b=p[i];var c=p[(i+1)%n];
                    if(Cross(a,b,c)<=0)continue;
                    bool inside=false;
                    foreach(var q in p)
                    {
                        if(q==a||q==b||q==c)continue;
                        if(Cross(a,b,q)>=0&&Cross(b,c,q)>=0&&Cross(c,a,q)>=0){inside=true;break;}
                    }
                    if(inside)continue;
                    g.Cap(new[]{a,b,c},(a+b+c)/3,brine,up);
                    p.RemoveAt(i);
                    break;
                }
            }
        }

        void Crowns()
        {
            // Shallow caps protect the overlap between different wall sections.
            // Radii vary with the load carried at each junction.
            var g=new Hull();
            void Apron(Vector3 centre,float r,Color c)
            {
                Vector3[] Ring(float d,float h)=>Curve(65,i=>centre+V(Cos(PI*i/32)*d,h,Sin(PI*i/32)*d));
                var a=Ring(r,-2.6f);var b=Ring(r,.038f);var d=Ring(r-.45f,.038f);
                g.Skin(a,b,steel,steel);
                g.Skin(b,d,brass,brass);
                g.Cap(d,centre+up*.038f,c,up);
                g.Cap(a,centre-up*2.6f,steel,-up);
            }
            Apron(elbow,26,chalk);Apron(W,15,ash);Apron(E,14,lime);Apron(S,10,ash);
            Apron(westTip,9,ash);Apron(eastTip,9,ash);
            Apron(vane,23,chalk);Apron(salt,21,lime);
            Apron(high,28,ash);Apron(crest,12,ash);Apron(hook,38,lime);Apron(bridge,38,ash);
            Apron(head,19,chalk);Apron(toe,21,chalk);Apron(inlet,18,chalk);
            g.StoreMesh(root,mat,"26  Junction castings");
        }
    }
}
