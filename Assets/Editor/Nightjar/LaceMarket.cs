using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Neighbours across the lane share a trade. Visitors can cross between
    // the work and the finished article without passing through a counter.
    void LcMarket(){
        string[] names={
            "Sail patches","Waxed thread","Blue lengths","Dip house",
            "Steeping tea","First breakfast","Blanket ends","Shuttle bench",
            "Orange boats","Jam crocks","Storm lamps","Shade maker",
            "Mooring line","Long splice","Night shift","Tile players",
            "Sunday silk","Darning circle","Buttons","Pattern rolls",
            "White clay","Leaf cuttings","School table","Parcel room",
            "Net repair","Buoy glass","Loose herbs","Copper kettle",
            "Coarse ticking","Winding room","Tally games","Last tea"
        };
        for(int id=0;id<names.Length;id++)new LacePitch(this,id,names[id]).Build();
    }

    sealed class LacePitch {
        readonly Keelhouse w;
        readonly int id,side,hand;
        readonly string name;
        readonly Vector3 origin,F;
        readonly Color dye,contrast;
        readonly List<(Vector3,Vector3)> solids=new List<(Vector3,Vector3)>();
        bool far;
        const int Oak=0,Metal=1,Cloth=4,Light=6,Glaze=7,Shell=10,Matte=12;
        static readonly Color[] swatch={H("CC552E"),H("EBAB44"),H("335183"),H("F9D997"),
            H("24756B"),H("C16647"),H("993E37"),H("648399")};
        public LacePitch(Keelhouse world,int index,string label){
            w=world;id=index;name="Lace Exchange "+label;
            side=id<16?-1:1;hand=(id%2==0?1:-1)*side;
            origin=P(9+side*(id%2==0?14.75f:26.85f),2,211+14*((id/2)%8));
            F=X*hand;
            int lot=(id*5+id/4)%8;
            dye=swatch[lot];contrast=swatch[(lot+3)%8];
        }
        Vector3 A(float x,float h,float z)=>origin+F*x+Y*h+Z*z;
        Color Dye(int i)=>swatch[(id*3+i+80)%8];
        void Solid(Vector3 p,float x,float y,float z){
            if(!far)solids.Add((p,P(x,y,z)));
        }
        public void Build(){
            float stop=id==24?1.142f:id==4||id==15||id==31?.294f:id==7||id==13||id==29?1.436f:2.41f;
            float z=id==4||id==15||id==31?.475f:0;
            w.routes.Add((name,new[]{P(9+side*20.75f,2,origin.z+z),A(stop,0,z)}));
            var near=Draw();
            var obj=Mount(w.root,near,w.srCoat,Vector3.zero);
            foreach(var pair in solids){
                var box=obj.AddComponent<BoxCollider>();box.center=pair.Item1;box.size=pair.Item2;
            }
            far=true;
            var low=Draw();
            if(ReachCount(low)>=ReachCount(near))throw new Exception("Check detail at "+name);
            var group=AddDistant(obj.GetComponent<MeshFilter>(),low);
            var levels=group.GetLODs();
            levels[0].screenRelativeTransitionHeight=group.size/(2.48f*(32+.55f*group.size));
            group.SetLODs(levels);
        }
        Mesh Draw(){
            if(id==4||id==8||id==15||id==21||id==22||id==26||id==30)Umbrella();
            else Canvas();
            switch(id){
                case 0: Sewing(true);break;
                case 1: Thread(false);break;
                case 2: Draper(0);break;
                case 3: Dyer();break;
                case 4: Tea(false,false);break;
                case 5: Kitchen(true);break;
                case 6: Draper(1);break;
                case 7: Loom(false);break;
                case 8: Garden(true,false);break;
                case 9: Crocks(true);break;
                case 10: Lanterns();break;
                case 11: Sewing(false);break;
                case 12: Thread(true);break;
                case 13: Loom(true);break;
                case 14: Kitchen(false);break;
                case 15: Tea(true,false);break;
                case 16: Draper(2);break;
                case 17: Sewing(true);break;
                case 18: Buttons();break;
                case 19: Draper(3);break;
                case 20: Crocks(false);break;
                case 21: Garden(false,false);break;
                case 22: Tea(false,true);break;
                case 23: Parcels();break;
                case 24: Net();break;
                case 25: Floats();break;
                case 26: Garden(false,true);break;
                case 27: Kitchen(true);break;
                case 28: Draper(4);break;
                case 29: Loom(false);break;
                case 30: Tea(true,true);break;
                case 31: Tea(false,false);break;
            }
            if(w.wetUv.Count!=w.verts.Count)throw new Exception("Unfinished surfaces at "+name);
            var mesh=w.WorksMesh(name+(far?" distant":""));
            mesh.SetUVs(3,w.wetUv);w.wetUv.Clear();EditorUtility.SetDirty(mesh);
            return mesh;
        }
        // Closed flat end cuts for timber. Small rods and stitching are open tubes.
        void Bar(Vector3 a,Vector3 b,float width,float depth,Color c,int kind=Oak){
            var axis=(b-a).normalized;
            var r=Abs(axis.y)>.999f?X:Vector3.Cross(Y,axis).normalized;
            var u=Vector3.Cross(axis,r);
            var l=Rect(a,r*width*.5f,u*depth*.5f);var h=Rect(b,r*width*.5f,u*depth*.5f);
            w.Join(l,h,c);w.Face(l[0],l[3],l[2],l[1],c);w.Face(h[0],h[1],h[2],h[3],c);w.WetTag(kind);
        }
        void B(Vector3 p,float x,float y,float z,Color c,int kind=Oak){
            Bar(p-Z*z*.5f,p+Z*z*.5f,x,y,c,kind);
        }
        void Turn(Vector3 a,Vector3 b,float r,float end,Color c,int kind=Metal,int n=8,bool cap=true){
            w.Drum(a,b,r,end,c,far?4:n,cap);w.WetTag(kind);
        }
        void Tie(Vector3 a,Vector3 b,float r,Color c,int kind=Cloth){
            Turn(a,b,r,r,c,kind,5,false);
        }
        void Q(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col,int kind=Cloth){
            w.Face(a,b,c,d,col);w.WetTag(kind);
        }
        void Lamp(Vector3 hook,float drop,float size){
            var p=hook-Y*drop;
            Tie(hook,p,.014f,wetIron,Metal);
            var h=Y*size;
            Turn(p-h*.39f,p,.43f*size,.09f*size,wetGreen);
            Turn(p-h,p-h*.39f,.23f*size,.32f*size,H("FFBE55"),Light);
            if(far)return;
            Turn(p-h*1.1f,p-h,.245f*size,.31f*size,bronze);
            for(int i=0;i<4;i++){
                var v=w.Horiz(i*PI*.5f)*size;
                Tie(p-h+v*.258f,p-h*.39f+v*.33f,.014f,wetIron,Metal);
            }
        }
        void Post(float x,float z,float height){
            var a=A(x,0,z);
            B(a+Y*height*.5f,.132f,height,.132f,srDark);
            Solid(a+Y*height*.5f,.16f,height,.16f);
            if(far)return;
            Turn(a,a+Y*.35f,.142f,.093f,wetGreen);
            Turn(a+Y*(height-.26f),a+Y*(height-.18f),.103f,.112f,srGold);
        }
        // Canvas widths joined over a spar. The third cut pitches from the back,
        // with no ridge in the middle. Each loose gore ends in a scalloped hem.
        void Canvas(){
            int cut=(id+id/6)%3;
            float len=3.52f+.23f*(id%4),back=-2.42f,front=2.68f;
            float peak=4.17f+.157f*(id%4),lip=3.06f+.137f*((id*5)%4);
            float ridge=cut==0?-.49f:cut==1?.57f:back;
            float rear=cut==2?peak:3.11f;
            foreach(int s in sides){
                float z=len*s;
                Post(back,z,rear+.12f);Post(front,z,lip+.11f);
                var top=A(ridge,peak,z);
                if(cut!=2)Bar(A(back,rear,z),top,.106f,.119f,srPine);
                Bar(top,A(front,lip,z),.106f,.119f,srPine);
                if(!far){
                    Bar(A(front,lip-.71f,z),A(front,lip,z-s*.72f),.065f,.076f,srGold);
                    Bar(A(back,rear-.79f,z),A(back,rear,z-s*.84f),.065f,.076f,srGold);
                }
            }
            void Spar(float x,float y)=>B(A(x,y,0),.107f,.122f,len*2+.4f,srDark);
            Spar(front,lip);Spar(back,rear);if(cut!=2)Spar(ridge,peak);
            int panels=id%2==0?10:12,div=far?1:4;
            Vector3 V(float t,float v,bool aft){
                float roll=Sin(v*PI*panels);
                float x=Lerp(ridge,aft?back:front,t);
                float h=Lerp(peak,aft?rear:lip,t)+.076f-Sin(t*PI)*(.31f+.134f*Sin(v*PI)+.036f*roll);
                return A(x,h,(v*2-1)*(len+.12f));
            }
            for(int j=0;j<panels;j++){
                var paint=(j==0||j==panels-1)?contrast:
                    (id%3==1&&j%2==0)||(id%3==0&&(j==2||j==panels-3))?cream:dye;
                float l=j/(float)panels,r=(j+1f)/panels;
                for(int k=0;k<(far?1:2);k++){
                    float u=far?l:Lerp(l,r,k*.5f),v=far?r:Lerp(l,r,(k+1)*.5f);
                    for(int a=0;a<(cut==2?1:2);a++)for(int m=0;m<div;m++){
                        float t=m/(float)div,b=(m+1f)/div;
                        Q(V(t,u,a==1),V(t,v,a==1),V(b,v,a==1),V(b,u,a==1),Shade(paint,k==0?.94f:1));
                    }
                }
                if(far)continue;
                Vector3 Edge(int k,float t){
                    float f=k*.25f;
                    return V(1,Lerp(l,r,f),false)+F*(.082f+.021f*Sin(f*PI))*t-Y*((.207f+.151f*Sin(f*PI))*t);
                }
                for(int k=0;k<4;k++){
                    Q(Edge(k,0),Edge(k+1,0),Edge(k+1,.87f),Edge(k,.87f),paint);
                    Q(Edge(k,.87f),Edge(k+1,.87f),Edge(k+1,1),Edge(k,1),srCloth);
                }
            }
            Lamp(A(front,lip,(id%2==0?1:-1)*(len-.523f)),.24f,.472f);
            Lamp(A(back,rear,-len*.72f),rear-2.56f,.524f);
        }
        // Radial shade on the cafe and produce pitches. The pole sits behind the tables.
        void Umbrella(){
            float top=4.08f+.12f*(id%5);
            Post(-1.24f,0,top+.18f);
            var peak=A(-1.24f,top,0);
            const int count=14;
            Vector3 R(int i,float t,float f){
                float a=(i+f)*2*PI/count;
                var dx=F*(Cos(a)*2.94f)+Z*(Sin(a)*4.13f);
                return peak+F*(1.107f*t)+dx*t-Y*(1.12f*t*t+.19f*t*Sin(f*PI));
            }
            for(int i=0;i<count;i++){
                var col=i%3==0?cream:i%2==0?contrast:dye;
                if(far){Q(peak,R(i,1,0),R(i,1,1),peak,col);continue;}
                for(int j=0;j<4;j++){
                    float t=j*.25f,b=(j+1)*.25f;
                    Tie(R(i,t,0),R(i,b,0),.023f,srDark,Oak);
                    for(int k=0;k<2;k++)Q(R(i,t,k*.5f),R(i,b,k*.5f),R(i,b,(k+1)*.5f),R(i,t,(k+1)*.5f),col);
                }
                for(int k=0;k<2;k++){
                    var l=R(i,1,k*.5f);var r=R(i,1,(k+1)*.5f);
                    Q(l,r,r-Y*.191f,l-Y*.191f,col);
                }
                if(i%2==0)Tie(peak-Y*1.48f,R(i,.5f,0),.034f,wetGreen,Metal);
            }
            foreach(int s in sides)Lamp(R(3*s,.5f,0),top-3.05f,.438f);
        }
        // Joinery and storage. The surfaces have generous knees on both sides.
        void Table(float x,float z,float width,float length,float h,bool closed=false){
            var a=A(x,h,z);
            Solid(a-Y*h*.5f,width,h,length);
            if(far)B(a-Y*.062f,width,.124f,length,srPine);
            else for(int j=0;j<4;j++){
                var v=a+F*(width*(j/4f-.5f));var f=F*(width*.25f-.007f);var d=Z*length*.5f;
                w.WetBoard(v-d,v+d,v+d+f,v-d+f,Shade(srPine,.93f+.054f*j),.083f);
            }
            if(closed){
                B(a-Y*(h*.5f+.01f),width-.13f,h-.086f,length-.18f,srDark);
                if(far)return;
                int n=CeilToInt(length/.67f);
                for(int j=0;j<n;j++){
                    var q=a+F*(width*.5f-.055f)+Z*((j+.5f-n*.5f)*(length-.21f)/n);
                    B(q-Y*h*.53f,.064f,h-.29f,(length-.21f)/n-.028f,j%3==0?dye:Shade(dye,.87f));
                    B(q-Y*.293f+F*.047f,.071f,.057f,.162f,srGold,Metal);
                }
            }else{
                foreach(int i in sides){
                    var q=a+Z*i*(length*.5f-.14f);
                    if(far)B(q-Y*h*.5f,width-.2f,h,.115f,srDark);
                    else{
                        foreach(int k in sides)B(q-Y*h*.5f+F*k*(width*.5f-.099f),.094f,h,.107f,srDark);
                        B(q-Y*h*.69f,width-.135f,.076f,.091f,srPine);
                    }
                }
                if(!far)B(a-Y*h*.69f,.077f,.093f,length-.24f,srPine);
            }
        }
        void Seat(float x,float z){
            var a=A(x,0,z);
            Solid(a+Y*.239f,.495f,.478f,.495f);
            Turn(a+Y*.41f,a+Y*.482f,.29f,.285f,srPine,Oak,10);
            if(far){B(a+Y*.216f,.275f,.432f,.275f,srDark);return;}
            for(int i=0;i<3;i++){
                var d=w.Horiz(i*2.0944f);
                Bar(a+d*.222f+Y*.00632f,a+d*.142f+Y*.425f,.062f,.068f,srDark);
            }
        }
        // The hanging samples are pleated at the rail and open out below.
        void Rail(float x,float z,float half,float h){
            foreach(int s in sides)Post(x,z+half*s,h+.102f);
            B(A(x,h,z),.11f,.106f,half*2+.252f,srDark);
        }
        void Sample(Vector3 a,float width,float len,Color c){
            int n=far?2:12;
            Vector3 V(int i,float t){
                float u=i/(float)n,r=Sin(u*18+t*.64f)+.49f*Sin(u*29-t*.33f);
                return a+Z*((u-.5f)*width*(.929f+.071f*t))+F*(.052f+r*(.026f+t*.051f))
                    -Y*(t*(len+.033f*r+.081f*Sin(u*PI)));
            }
            for(int i=0;i<n;i++){
                if(far){Q(V(i,0),V(i+1,0),V(i+1,1),V(i,1),c);continue;}
                float[] hem={0,.71f,.78f,.91f,.938f,1};
                for(int j=0;j<5;j++){
                    float t=hem[j],b=hem[j+1];
                    var col=j==1||j==3?cream:i==0||i==11?srGold:c;
                    Q(V(i,t),V(i+1,t),V(i+1,b),V(i,b),Shade(col,.94f+.06f*Cos(i*1.57f)));
                }
                if(i%3==1)Tie(V(i,1),V(i,1)-Y*.112f,.014f,srCloth);
            }
        }
        void Samples(int n){
            Rail(-1.844f,0,2.98f,2.68f);
            for(int i=0;i<n;i++)Sample(A(-1.844f,2.729f,((i+.5f)/n-.5f)*5.72f),5.45f/n,1.44f+.494f*Sin(i*1.53f+id),Dye(i));
            Solid(A(-1.84f,1.34f,0),.12f,2.68f,5.77f);
        }
        void Fold(Vector3 p,int n,int seed){
            for(int i=0;i<n;i++){
                var b=p+Y*(.057f+.113f*i)+Z*.029f*Cos(i*3+seed);
                B(b,.879f,.111f,.643f,Dye(seed+i),Cloth);
                if(!far)Turn(b+F*.423f-Z*.321f,b+F*.423f+Z*.321f,.054f,.054f,Dye(seed+i),Cloth);
            }
            if(!far)B(p+Y*(.057f*n),.986f,.115f*n,.041f,wetRope,Cloth);
        }
        void Spool(Vector3 p,float h,float r,Color c){
            var end=p+Y*h;
            Turn(p,end,r,r*.955f,c,Cloth,10);
            if(far)return;
            foreach(var q in new[]{p,end-Y*.026f})Turn(q,q+Y*.026f,r*1.182f,r*1.182f,srPine,Oak);
            Turn(end,end+Y*.023f,r*.32f,r*.32f,srDark,Oak);
            for(int j=1;j<=3;j++){
                var q=p+Y*(h*j*.25f);
                Turn(q,q+Y*.011f,r*1.014f,r*1.014f,Shade(c,.76f),Cloth,8,false);
            }
        }
        void Draper(int cut){
            Samples(cut+3);
            float h=cut==1?.721f:.915f;
            Table(.932f,0,1.26f,5.91f,h,cut%2==0);
            for(int j=-3;j<=3;j++){
                var p=A(.937f,h,j*.798f);
                if(cut==3||j==cut-2){
                    float r=cut==3?.117f:.166f;
                    int m=cut==3?3:2;
                    for(int k=0;k<m;k++){
                        var q=p+Z*((k-(m-1)*.5f)*r*2.1f)+Y*r;
                        var c=cut==3?srCloth:Dye(j+k);
                        Turn(q-F*.513f,q+F*.513f,r,r,c,Cloth,12);
                        if(!far){
                            Turn(q+F*.514f,q+F*.527f,r*.362f,r*.362f,srDark,Oak);
                            Turn(q+F*.271f,q+F*.317f,r*1.032f,r*1.032f,contrast,Cloth);
                        }
                    }
                }else Fold(p,2+(j+3+cut)%4,j+cut);
            }
            Seat(-.42f,cut-2);
        }
        void Sewing(bool sail){
            Samples(sail?3:6);
            Table(.584f,0,1.86f,4.72f,.782f);
            Seat(-.872f,1.1f);Seat(-.891f,-.75f);
            if(id==17){Seat(.48f,-2.98f);Seat(.48f,2.98f);}
            int n=far?6:30;
            Vector3 V(int i,int k){
                float u=i/(float)n,t=k/10f;
                float wave=Cos(u*37+2*t)+.6f*Sin(u*18-t*3);
                return A(.022f+Min(1.57f,t*1.96f)+Max(0,t-.8f)*.084f*wave,
                    .809f+.019f*wave-Max(0,t-.8f)*(2.42f+.297f*wave),(u-.5f)*3.68f+.033f*wave);
            }
            for(int i=0;i<n;i++)for(int k=0;k<10;k++)
                Q(V(i,k),V(i+1,k),V(i+1,k+1),V(i,k+1),k==4||k==8?dye:sail?srCloth:contrast);
            foreach(int s in sides){
                Spool(A(1.18f,.782f,2.116f*s),.203f,.085f,srCloth);
                Spool(A(.821f,.782f,2.08f*s),.253f,.111f,dye);
            }
            if(far)return;
            for(int j=0;j<n;j++){
                var p=V(j,5)+Y*.009f;
                Tie(p-F*.039f,p+F*.043f+Z*.053f,.007f,srDark);
            }
            var stick=A(.908f,.845f,.124f);
            B(stick,.10f,.026f,1.56f,srPine);
            for(int k=-15;k<=15;k++)B(stick+Z*(k*.05f)+Y*.014f,.022f+(k%5==0?.063f:0),.004f,.006f,srDark,Matte);
        }
        void Thread(bool rope){
            Table(.832f,0,1.36f,4.196f,.831f,true);
            Rail(-1.68f,0,2.66f,2.42f);
            for(int k=-2;k<=2;k++){
                Vector3 p=A(-1.68f,2.425f,k*.953f);
                var c=rope?wetRope:Dye(k);
                int n=far?8:16;
                Vector3 Loop(float a)=>p+Z*(.351f*Cos(a))+Y*(.773f*Sin(a)-.702f)+F*.032f*Cos(a*2);
                for(int i=0;i<n;i++)Tie(Loop(2*PI*i/n),Loop(2*PI*(i+1)/n),.083f,c);
                B(p-Y*.714f,.231f,.139f,.85f,contrast,Cloth);
                Spool(A(.583f,.831f,k*.742f),rope?.697f:.476f,.238f,c);
                Spool(A(1.164f,.831f,k*.742f),.31f,.144f,rope?bone:Dye(k+2));
            }
            Seat(-.493f,2.481f);
        }
        void Vat(float x,float z,float r,float h,Color c){
            var p=A(x,0,z);var a=p+Y*h;
            Turn(p,a,r*.787f,r,srPine,Oak,16);
            Solid(p+Y*h*.5f,r*1.807f,h,r*1.807f);
            Turn(a,a+Y*.012f,r*.915f,r*.915f,c,Glaze,16);
            if(far)return;
            for(int j=0;j<3;j++){
                float t=.13f+j*.38f;var q=p+Y*h*t;
                Turn(q,q+Y*.052f,r*(.81f+t*.213f),r*(.82f+t*.213f),gun,Metal,16,false);
            }
            Turn(a,a+Y*.079f,r,r,srDark,Oak,16,false);
        }
        void Dyer(){
            Samples(7);
            for(int i=-1;i<=1;i++){
                float z=i*2.25f;
                Vat(.71f,z,.856f,.867f,i==-1?wetBlue:i==0?srTeal:wetRust);
                var p=A(.71f,.88f,z);
                Bar(p,p+Y*1.18f-F*.491f+Z*.36f,.061f,.066f,srPine);
                var q=p+F*.89f+Y*.073f;
                Q(p+Z*.18f,p-Z*.26f,q-Z*.28f,q+Z*.21f,cream);
                Q(q+Z*.21f,q-Z*.28f,q-Z*.22f-Y*.54f,q+Z*.14f-Y*.599f,Dye(i));
            }
        }
        void Loom(bool line){
            float y=line?1.83f:2.36f;
            Rail(.197f,-.598f,1.869f,y);
            Table(.27f,-.598f,1.048f,3.786f,.607f);
            Seat(-.934f,-.61f);Seat(-.91f,1.006f);
            Table(-.028f,2.44f,1.443f,1.38f,.816f);
            for(int i=0;i<3;i++)Spool(A(.21f,.816f,2.044f+.396f*i),.343f,.158f,Dye(i));
            var a=A(.197f,.874f,-.598f);
            Turn(a-Z*1.81f,a+Z*1.81f,.173f,.173f,line?wetRope:dye,Cloth,12);
            var hub=a+Z*1.979f;
            for(int i=0;i<14;i++){
                Vector3 Rim(float t)=>hub+(F*Cos(t)+Y*Sin(t))*.468f;
                var r=Rim(i*PI/7);Tie(r,Rim((i+1)*PI/7),.043f,srPine,Oak);
                if(i%2==0)Tie(hub,r,.022f,srGold,Metal);
                if(i==2)Tie(r,r+Z*.236f,.04f,srDark,Oak);
            }
            Turn(hub-Z*.222f,hub+Z*.129f,.09f,.084f,bronze);
            int n=far?12:line?24:63;
            for(int i=0;i<n;i++){
                var p=a+Z*((i/(float)n-.5f)*3.216f);
                Tie(p+F*.17f,p+Y*(y-.874f),line?.026f:.011f,i%7==0?dye:srCloth);
            }
            if(!line)for(int i=0;i<10;i++){
                var p=a+Y*(i*.064f)+F*(.181f-i*.007f);
                Q(p-Z*1.631f,p+Z*1.631f,p+Z*1.631f+Y*.064f-F*.007f,p-Z*1.631f+Y*.064f-F*.007f,i%4==0?contrast:dye);
            }
        }
        void Pot(Vector3 p,float h,Color c,bool lid=false){
            var r=h*.471f;var v=Y*h;
            if(far){Turn(p,p+v,r*.8f,r,c,Glaze);return;}
            Turn(p,p+v*.59f,r*.67f,r,c,Glaze,10,false);
            Turn(p+v*.59f,p+v*.832f,r,r*.74f,c,Glaze,10,false);
            Turn(p+v*.832f,p+v,r*.74f,r*.846f,c,Glaze,10);
            if(lid){
                Turn(p+v,p+v*1.118f,r*.92f,r*.24f,srGold);
                Turn(p+v*1.118f,p+v*1.215f,r*.17f,r*.226f,bronze);
            }else Turn(p+v,p+v*1.014f,r*.736f,r*.736f,srDark,Matte,10);
        }
        void Garden(bool orange,bool herb){
            for(int i=-1;i<=1;i++){
                float y=.747f+.151f*Sin(i+id);
                float x=i==0?.757f:-.106f;
                Table(x,i*2.54f,1.568f,1.924f,y);
                for(int j=0;j<4;j++){
                    var p=A(x+.366f*(j%2==0?1:-1),y,i*2.54f+(j<2?.43f:-.43f));
                    if(orange){
                        Turn(p,p+Y*.21f,.269f,.364f,wetRope,Cloth,12);
                        if(!far)for(int m=1;m<=3;m++){
                            var q=p+Y*(m*.065f);
                            Turn(q,q+Y*.021f,.289f+.03f*m,.289f+.03f*m,srDark,Oak,12,false);
                        }
                        int count=far?1:8;
                        for(int m=0;m<count;m++){
                            var q=p+Y*(m==0?.292f:.221f)+w.Horiz(m*2*PI/7)*(m==0?0:.237f);
                            Turn(q,q+Y*.074f,.097f,.071f,m%2==0?ochre:H("F5862F"),Matte,6);
                            Turn(q+Y*.074f,q+Y*.104f,.071f,.018f,ochre,Matte,6,false);
                        }
                    }else{
                        Pot(p,.419f,j%2==1?srRust:srTeal);
                        var q=p+Y*.422f;
                        for(int m=0;m<(far?4:14);m++){
                            var dir=w.Horiz(m*2.4f+i);var d=Vector3.Cross(dir,Y)*(herb?.038f:.089f);
                            var a=q+dir*.156f+Y*(.193f+.127f*Sin(m*4.3f));
                            var b=a+dir*(herb?.104f:.282f)+Y*(herb?.42f:.157f*Sin(i+m));
                            var green=m%3==0?H("ADBB52"):H("568450");
                            Q(q,a-d,b,a+Y*.026f,green,Matte);Q(q,a+Y*.026f,b,a+d,Shade(green,.71f),Matte);
                        }
                    }
                }
            }
        }
        void Crocks(bool jam){
            Table(.93f,0,1.246f,5.525f,.86f,true);
            Table(-1.631f,0,.889f,5.702f,.938f);
            for(int i=0;i<3;i++){
                if(i==2){
                    foreach(int s in sides)Post(-1.631f,s*2.695f,1.89f);
                    B(A(-1.631f,1.634f,0),.874f,.082f,5.661f,srPine);
                }
                for(int j=-4;j<=4;j++){
                    var p=A(i==0?.948f:-1.631f,i==0?.86f:i==1?.938f:1.675f,j*.57f);
                    Pot(p,.417f+.101f*Sin(i*2+j*4),jam?Dye(j):j%3==1?srTeal:salt,jam);
                }
            }
        }
        void Kitchen(bool breakfast){
            Table(.872f,-.261f,1.478f,5.443f,.927f,true);
            Table(-1.653f,-.321f,1.094f,5.175f,.819f);
            Rail(-1.735f,-.321f,2.432f,2.371f);
            for(int j=-3;j<=3;j++){
                Pot(A(.911f,.927f,j*.683f-.245f),breakfast?.243f:.293f,j%2==0?cream:dye);
                if(j%2==0)Pot(A(-1.599f,.819f,j*.613f-.294f),.617f,bronze,true);
                var a=A(-1.735f,2.371f,j*.617f-.293f);
                Tie(a,a-Y*.499f,.029f,srPine,Oak);
                Turn(a-Y*.51f-F*.049f,a-Y*.51f+F*.084f,.171f,.227f,j%2==0?gun:bronze,Metal,12);
            }
            var oven=A(-.482f,0,3.04f);
            Solid(oven+Y*.535f,1.051f,1.07f,1.042f);
            B(oven+Y*.535f,1.051f,1.07f,1.042f,wetIron,Metal);
            B(oven+Y*.574f+F*.541f,.067f,.497f,.721f,bronze,Metal);
            B(oven+Y*.574f+F*.581f,.022f,.376f,.603f,H("FF852F"),Light);
            for(int j=-2;j<=2;j++)B(oven+Y*.574f+F*.601f+Z*j*.113f,.035f,.419f,.024f,gun,Metal);
            Pot(oven+Y*1.07f,.742f,gun,true);
            Seat(-.341f,-1.539f);
        }
        void Tea(bool game,bool longTable){
            int groups=longTable?1:2;
            for(int j=0;j<groups;j++){
                float z=groups==1?0:j==0?-2.043f:2.043f;
                Table(.294f,z,1.289f,groups==1?5.478f:2.096f,.738f);
                foreach(int s in sides){
                    if(groups==1)Table(s==1?1.682f:-1.729f,z,.463f,4.945f,.438f);
                    else foreach(int k in sides)Seat(.294f+1.182f*s,z+k*.536f);
                }
                if(game){
                    var a=A(.294f,.741f,z);
                    B(a,.962f,.03f,.962f,srDark);
                    for(int i=-3;i<=3;i++)for(int k=-3;k<=3;k++){
                        var q=a+F*i*.129f+Z*k*.129f+Y*.018f;
                        if((i+k)%2==0)B(q,.128f,.009f,.128f,srPine);
                        if(!far&&(i*i+k*k+id+j)%5<2)Turn(q+Y*.005f,q+Y*.044f,.048f,.042f,k>0?cream:wetIron,Glaze);
                    }
                }
                for(int i=0;i<(groups==1?6:2);i++){
                    float at=groups==1?(i-2.5f)*.819f:(i==0?-.753f:.753f);
                    var p=A(.294f,.738f,z+at);
                    foreach(int s in sides)Pot(p+F*s*.387f,.136f,s==1?cream:dye);
                    if(!game)Pot(p,.264f,contrast,true);
                }
            }
        }
        void Lanterns(){
            Rail(-1.542f,0,2.852f,2.911f);
            for(int j=-3;j<=3;j++)Lamp(A(-1.542f,2.911f,j*.746f),.551f+.337f*Cos(j*4),.774f);
            Table(.647f,0,1.34f,3.762f,.869f);
            for(int j=-2;j<=2;j++){
                var a=A(.647f,.869f,j*.678f);
                Turn(a,a+Y*.074f,.313f,.31f,bronze);
                Turn(a+Y*.074f,a+Y*.537f,.273f,.181f,Dye(j),Cloth,10);
                Turn(a+Y*.537f,a+Y*.572f,.184f,.186f,bronze);
            }
            Seat(-.563f,1.021f);
        }
        void Buttons(){
            Table(.611f,0,1.699f,4.786f,.873f,true);
            Samples(4);
            for(int j=-3;j<=3;j++)foreach(int s in sides){
                var p=A(.611f+.419f*s,.873f,j*.641f);
                Turn(p,p+Y*.071f,.23f,.267f,srGold,Metal,12);
                for(int m=0;m<(far?1:7);m++){
                    var a=p+Y*.071f+w.Horiz(m*PI/3)*(m==0?0:.158f);
                    Turn(a,a+Y*.021f,.071f,.066f,j%2==0?srCloth:Dye(j),Shell,8);
                    if(!far&&j==0)foreach(int k in sides){
                        var b=a+Y*.021f+Z*k*.022f;
                        Turn(b,b+Y*.003f,.009f,.009f,srDark,Matte,5);
                    }
                }
            }
        }
        void Parcels(){
            for(int i=-1;i<=1;i++){
                float x=i*.902f,z=i*2.36f;
                Table(x,z,1.45f,2.188f,.723f);
                for(int j=-1;j<=1;j++)Fold(A(x,.723f,z+j*.676f),3+i+j,j+3);
            }
            Seat(-1.198f,.531f);
        }
        void Net(){
            Rail(.299f,0,2.898f,2.619f);
            Solid(A(.299f,1.313f,0),.097f,2.626f,5.798f);
            int n=far?12:34;
            Vector3 Knot(int i,int j)=>A(.299f+.257f*Sin(PI*j/11)*Cos(i*PI/n),2.619f-.171f*j-.432f*Sin(PI*i/n),
                5.79f*((i+(j%2)*.5f)/n-.5f));
            int rows=far?4:11;
            for(int i=0;i<n;i++)for(int j=0;j<rows;j++){
                var a=Knot(i,far?j*3:j);var b=Knot(i,far?(j+1)*3:j+1);
                Tie(a,b,.014f,wetRope);
                if(!far&&i>0)Tie(a,Knot(i+(j%2==0?-1:1),j+1),.013f,srCloth);
                if(j==0&&i%3==0)Turn(a-Y*.107f,a,.082f,.068f,wetRust,Glaze);
            }
            Seat(1.496f,.812f);Seat(-.887f,-.392f);
            Table(-1.528f,2.136f,1.182f,1.446f,.731f);
            Spool(A(-1.528f,.731f,2.136f),.628f,.33f,wetRope);
        }
        void Floats(){
            Table(.851f,0,1.336f,5.901f,.662f,true);
            Rail(-1.502f,0,2.939f,2.692f);
            for(int i=-3;i<=3;i++)foreach(int s in sides){
                var q=s==1?A(.851f,.921f,i*.763f):A(-1.502f,1.716f+.454f*Sin(i),i*.763f);
                if(s<0)Tie(q,A(-1.502f,2.692f,i*.763f),.016f,srDark);
                for(int j=0;j<5;j++){
                    float a=(j-2.5f)*.537f,b=a+.537f;
                    Turn(q+Y*(.27f*Sin(a)),q+Y*(.27f*Sin(b)),.289f*Cos(a),.289f*Cos(b),
                        i%2==0?srTeal:wetBlue,Glaze,10,false);
                }
                Turn(q+Y*.26f,q+Y*.331f,.081f,.07f,srPine,Oak);
                if(!far)for(int j=0;j<6;j++){
                    var v=w.Horiz(j*PI/3);
                    Tie(q+Y*.278f,q+v*.291f,.012f,wetRope);
                    Tie(q+v*.291f,q-Y*.268f,.012f,wetRope);
                }
            }
        }
    }
 }
}
