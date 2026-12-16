using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    void LcRooms(Vector3[] homes){
        for(int k=0;k<homes.Length;k++)new LaceRoom(this,homes[k],k).Build();
    }
    sealed partial class LaceRoom {
        // The first bay is the one to walk up to on the survey. Each row is
        // arranged around the walls starting there, leaving the door side free.
        enum Use { Sail,Loom,Stove,Herbs,Books,Organ,Vat,Boat,Garden,Scales,Game,
                   Bunk,Tea,Pantry,Cradle,Settle,Chart,Bells,Cot,Bolts }
        static readonly (string name,Use focus,Use next,Use last)[] plan={
            ("Torn leech",Use.Sail,Use.Stove,Use.Bunk),
            ("Measuring house",Use.Scales,Use.Bolts,Use.Chart),
            ("Early porridge",Use.Stove,Use.Tea,Use.Settle),
            ("Wakeful pair",Use.Cradle,Use.Bunk,Use.Books),
            ("Offcuts",Use.Loom,Use.Bolts,Use.Bunk),
            ("Cistern garden",Use.Garden,Use.Vat,Use.Settle),
            ("Pilots table",Use.Chart,Use.Boat,Use.Tea),
            ("Lessons after work",Use.Organ,Use.Settle,Use.Settle),
            ("Winter store",Use.Pantry,Use.Bunk,Use.Herbs),
            ("Penny library",Use.Books,Use.Books,Use.Settle),
            ("Blue hands",Use.Vat,Use.Loom,Use.Bolts),
            ("Night crossing",Use.Boat,Use.Bunk,Use.Bells),
            ("Two pots",Use.Tea,Use.Stove,Use.Pantry),
            ("Sounding room",Use.Bells,Use.Organ,Use.Bunk),
            ("Children of the quay",Use.Game,Use.Cradle,Use.Bunk),
            ("Tonic seller",Use.Herbs,Use.Scales,Use.Garden),
            ("Hospitality",Use.Cot,Use.Tea,Use.Cot),
            ("Striped lengths",Use.Bolts,Use.Bunk,Use.Sail),
            ("The long game",Use.Game,Use.Game,Use.Tea),
            ("Late watch",Use.Bunk,Use.Bunk,Use.Stove),
            ("Storm warnings",Use.Chart,Use.Bells,Use.Bunk),
            ("Visitors",Use.Settle,Use.Tea,Use.Garden),
            ("Ferry models",Use.Boat,Use.Books,Use.Boat),
            ("Laundry",Use.Vat,Use.Pantry,Use.Sail),
            ("Rag carpet",Use.Loom,Use.Settle,Use.Cradle),
            ("Quiet hour",Use.Books,Use.Cot,Use.Garden),
            ("Song school",Use.Organ,Use.Bells,Use.Books),
            ("Afternoon heat",Use.Garden,Use.Bunk,Use.Garden),
            ("Stitching circle",Use.Sail,Use.Loom,Use.Settle),
            ("Counting pearls",Use.Scales,Use.Bunk,Use.Pantry),
            ("Rest day",Use.Cot,Use.Herbs,Use.Books),
            ("Common meal",Use.Stove,Use.Tea,Use.Tea),
            ("Rooftop seeds",Use.Herbs,Use.Bunk,Use.Vat),
            ("Two new arrivals",Use.Cradle,Use.Cradle,Use.Bunk),
            ("Pattern books",Use.Bolts,Use.Chart,Use.Books),
            ("Home tide",Use.Tea,Use.Game,Use.Bunk)
        };
        static readonly Color[] dyes={H("206177"),H("C35932"),H("698C59"),H("933F43"),H("D99038"),
            H("385084"),H("509C91"),H("A66B7F"),H("8C9F46"),H("654463"),H("2D7566")};
        readonly Keelhouse w;
        readonly Vector3 home,door;
        readonly int id,first;
        readonly Color dye,trim;
        bool far=>w.srFar;
        Vector3 p,u,f;
        public LaceRoom(Keelhouse world,Vector3 origin,int i){
            w=world;home=origin;id=i;door=i%2==0?X:-X;
            first=(i+i/4)%3;dye=dyes[i%dyes.Length];trim=dyes[(i+4+i%4)%dyes.Length];
        }
        public void Build(){
            var row=plan[id];
            string label="Lace "+id.ToString("00")+" "+row.name;
            var bays=new[]{row.focus,row.next,row.last};
            SetFrame(0);
            w.routes.Add((label,new[]{home,p+f*1.64f}));
            w.SrPair(()=>{
                for(int j=0;j<3;j++){SetFrame(j);Furniture(bays[j]);}
                Threshold(true);
                w.SrPart(label+" joinery",0,true);
                for(int j=0;j<3;j++){SetFrame(j);Goods(bays[j]);}
                Threshold(false);
                SetFrame(0);
                Mat();
                w.SrPart(label+" household");
            });
        }
        void SetFrame(int j){
            int location=(first+j)%3;
            f=location==0?door:location==1?Z:-Z;
            u=location==0?Z:door;
            p=home-f*(j==0?3.24f:3.63f);
        }
        Vector3 A(float x,float y,float z=0)=>p+u*x+Y*y+f*z;
        void Box(Vector3 c,float width,float height,float depth,Color tint,int kind=0){
            var a=Rect(c-u*width*.5f,f*depth*.5f,Y*height*.5f);
            var b=Rect(c+u*width*.5f,f*depth*.5f,Y*height*.5f);
            if(Vector3.Dot(Vector3.Cross(f,Y),u)<0){
                System.Array.Reverse(a);System.Array.Reverse(b);
            }
            w.Join(a,b,tint);
            w.Face(a[0],a[3],a[2],a[1],tint);w.Face(b[0],b[1],b[2],b[3],tint);
            w.WetTag(kind);
        }
        void Cone(Vector3 a,Vector3 b,float r,float end,Color tint,int kind=7,int n=8){
            w.Drum(a,b,r,end,tint,far?5:n);w.WetTag(kind);
        }
        void Line(Vector3 a,Vector3 b,float r,Color tint,int kind=1){
            w.Drum(a,b,r,r,tint,5,false);w.WetTag(kind);
        }
        void Bench(float width,float height,float depth,Color tint,float z=0){
            if(far){Box(A(0,height*.5f,z),width,height,depth,tint);return;}
            foreach(int s in sides){
                Box(A(s*(width*.5f-.17f),(height-.1f)*.5f,z),.132f,height-.1f,depth*.82f,srDark);
            }
            Box(A(0,height*.52f,z),width-.31f,.095f,.088f,srPine);
            int boards=depth>.7f?4:2;
            for(int k=0;k<boards;k++){
                float v=z-depth*.5f+k*depth/boards;
                var h=u*width*.5f;var y=f*(depth/boards-.006f);var q=A(0,height,v);
                w.WetBoard(q-h,q+h,q+h+y,q-h+y,tint,.10f);
            }
        }
        void Furniture(Use role){
            switch(role){
                case Use.Bunk:case Use.Cot:case Use.Settle:case Use.Cradle:{
                    bool small=role==Use.Cradle,seat=role==Use.Settle;
                    float len=small?1.36f:seat?3.32f:2.52f,depth=small?.8f:seat?.78f:1.22f;
                    Bench(len,.355f,depth,srPine);
                    Box(A(0,.424f),len-.12f,.145f,depth-.08f,seat?dye:srCloth,4);
                    Box(A(0,.69f,-depth*.47f),len,.69f,.094f,srDark);
                    if(small)Box(A(0,.553f,.36f),len,.42f,.06f,srPine);
                    foreach(int s in sides)Box(A(s*(len*.5f-.047f),.61f),.096f,.56f,depth,srPine);
                    if(role==Use.Bunk){
                        foreach(int s in sides)Box(A(s*1.22f,1.43f,-.53f),.085f,2.84f,.099f,srDark);
                        Box(A(0,2.77f,-.54f),2.63f,.105f,.12f,srPine);
                    }
                    return;
                }
                case Use.Books:case Use.Pantry:case Use.Herbs:case Use.Bolts:{
                    bool low=role==Use.Bolts;
                    float top=low?1.41f:2.42f;
                    if(far){Box(A(0,top/2),2.85f,top,.57f,srDark);return;}
                    foreach(int s in sides)Box(A(s*1.39f,top/2),.1f,top,.62f,srDark);
                    for(int j=0;j<=(low?2:4);j++)Box(A(0,.37f+j*.5f),2.69f,.068f,.62f,srPine);
                    return;
                }
                case Use.Vat:
                    foreach(int s in sides)Cone(A(s*.836f,0),A(s*.836f,.84f),.54f,.673f,srDark,0,14);
                    break;
                case Use.Stove:
                    Box(A(0,.44f),2.96f,.88f,1.06f,srBlack,1);
                    Box(A(-.87f,1.97f,-.29f),.41f,2.18f,.42f,srBlack,1);
                    break;
                case Use.Tea:case Use.Game:case Use.Chart:
                    Bench(3.09f,.78f,1.13f,srPine);
                    foreach(int s in sides){
                        Vector3 q=A(1.085f*s,0,1.125f);
                        Cone(q,q+Y*.458f,.258f,.195f,srDark,0);
                        if(!far)Cone(q+Y*.425f,q+Y*.499f,.304f,.302f,dye,4,12);
                    }
                    break;
                default:Bench(3.15f,.81f,1.08f,srPine);break;
            }
            if(role==Use.Loom||role==Use.Bells||role==Use.Sail||role==Use.Vat){
                foreach(int s in sides)Box(A(s*1.462f,1.858f,-.347f),.097f,2.15f,.099f,srDark);
                Box(A(0,2.873f,-.347f),3.16f,.078f,.092f,srPine);
            }
        }
        // A household's things are set down just inside the door. The hook
        // and oil light face the walk so even the sleeping houses show a light.
        void Threshold(bool solid){
            u=door;f=id%4<2?Z:-Z;
            p=home+door*2.98f-f*2.47f;
            if(solid){
                Bench(1.56f,.494f,.87f,srPine);
                Box(A(.63f,1.545f,-.287f),.121f,2.13f,.116f,srDark);
                Box(A(.314f,2.566f,-.287f),.94f,.102f,.121f,srPine);
                return;
            }
            Lamp(A(.003f,1.748f,-.287f));
            if(far)return;
            Line(A(.003f,2.354f,-.287f),A(.003f,2.556f,-.287f),.024f,srGold);
            Line(A(.63f,2.13f,-.287f),A(.242f,2.556f,-.287f),.036f,srPine,0);
            foreach(float h in new[]{.533f,1.52f,2.38f})
                Cone(A(.63f,h,-.287f),A(.63f,h+.083f,-.287f),.095f,.093f,srGold,1);
            // The basket has a lip woven over the uprights and two handles.
            var b=A(-.293f,.495f);
            Cone(b,b+Y*.365f,.261f,.378f,srPine,0,16);
            Cone(b+Y*.365f,b+Y*.372f,.333f,.333f,srDark,0,16);
            for(int i=0;i<18;i++){
                Vector3 Edge(float a,float t)=>b+Rad(a*PI/9)*(.267f+.118f*t)+Y*(t*.367f);
                Line(Edge(i,0),Edge(i,1),.011f,srGold,0);
                foreach(float h in new[]{.19f,.88f,1f})Line(Edge(i,h),Edge(i+1,h),.011f,bone,0);
            }
            foreach(int s in sides){
                Vector3 Handle(int j)=>b+u*(s*.357f)+f*(.115f*Cos(j*PI/8))+Y*(.365f+.153f*Sin(j*PI/8));
                for(int j=0;j<8;j++)Line(Handle(j),Handle(j+1),.016f,srPine,0);
            }
            for(int j=0;j<9;j++){
                var a=b+Rad(j*2.4f+id)*(.085f*Sqrt(j))+Y*.373f;
                if(id%3==0){
                    var t=a+Y*(.293f+.124f*Cos(j*3.93f))+Rad(j)*.106f;
                    Cone(a,t,.062f,.063f,j%2==0?trim:srCloth,4);
                    Line(t,t+Y*.068f,.03f,srPine,0);
                }else if(id%3==1){
                    Vector3 Crest(int k){
                        float t=k*.18f-.9f;
                        float h=.17f+.045f*Sin(j)+.022f*(k%2);
                        return a+(Rad(j)*Sin(t)+Y*Cos(t)+Rad(j+1.571f)*(.22f+.14f*(k%2)))*h;
                    }
                    for(int k=0;k<10;k++)w.Face(a,Crest(k),Crest(k+1),a,k%2==0?srCloth:bone);
                    w.WetTag(10);
                }else{
                    Cone(a,a+Y*.109f,.086f,.064f,j%2==0?ochre:srRust);
                    Line(a+Y*.109f,a+Y*.139f,.012f,srDark);
                }
            }
            for(int j=0;j<4;j++)Box(A(.359f,.534f+.082f*j,.127f+.025f*Sin(id+j)),.48f,.082f,.438f,j%2==0?dye:bone,4);
            Cloth(A(.359f,.82f,.354f),.483f,.483f,trim);
        }
        void Mat(){
            // Laid flat on the boards with short knotted ends. Keep the
            // inspection path and the full width of the doorway unobstructed.
            if(far)return;
            Vector3 m=home-door*1.03f+Y*.019f;
            for(int j=-10;j<=10;j++){
                var a=m+door*(j*.089f-.0445f);var b=a+door*.089f;
                var c=Z*(1.424f+.023f*Sin(j*3+id));
                w.Face(a-c,b-c,b+c,a+c,Abs(j)==8?srCloth:Abs(j)>=7?trim:dye);
                foreach(int s in sides){
                    var t=a+c*s;
                    w.Face(t,t+door*.061f,t+door*.059f+Z*.13f*s,t+Z*.12f*s,srCloth);
                }
            }
            for(int j=-2;j<=2;j++){
                var h=m+Z*(j*.471f)+Y*.003f;
                foreach(int s in sides){
                    var c=h+door*(s*.303f);
                    var x=door*.27f;
                    var y=Z*.211f;
                    w.Face(c+x,c+y,c-x,c-y,srCloth);
                    c+=Y*.002f;
                    w.Face(c+x*.74f,c+y*.74f,c-x*.74f,c-y*.74f,j%2==0?trim:dye);
                }
            }
            w.WetTag(4);
        }
        void Cloth(Vector3 head,float width,float drop,Color baseColor,float flare=0){
            int n=far?4:18;
            Vector3 L(int x,float h){
                float t=x/(float)n;
                return head+u*(width*(t-.5f)*(1+flare*h))
                  -Y*(h*(drop+.052f*Sin(t*9.7f+id)))+f*(.052f*Cos(31*t+h)+.17f*h*h);
            }
            for(int i=0;i<n;i++){
                void Band(float a,float b,Color col)=>w.Face(L(i,a),L(i+1,a),L(i+1,b),L(i,b),col);
                if(far)Band(0,1,baseColor);
                else{Band(0,.84f,baseColor);Band(.84f,.915f,trim);Band(.915f,1,baseColor);}
            }
            w.WetTag(4);
        }
        void Pot(Vector3 a,float h,Color c){
            var v=Y*h;
            Cone(a,a+v*.74f,.28f*h,.44f*h,c);
            if(far)return;
            Cone(a+v*.74f,a+v,.44f*h,.19f*h,c);
            Cone(a+v,a+v*1.076f,.221f*h,.221f*h,srGold,1);
        }
        void Lamp(Vector3 a){
            Cone(a,a+Y*.456f,.172f,.121f,H("FFD992"),6);
            if(far)return;
            Cone(a+Y*.455f,a+Y*.61f,.308f,.084f,trim,1,12);
            Cone(a,a+Y*.054f,.195f,.19f,srGold,1);
            foreach(int s in sides)Line(a+u*.178f*s,a+u*.178f*s+Y*.46f,.014f,srDark);
        }
        void Shelves(Use role){
            int count=role==Use.Bolts?3:4;
            for(int j=0;j<count;j++){
                int n=role==Use.Books?14:role==Use.Bolts?5:4;
                for(int i=0;i<n;i++){
                    int k=id+j*5+i;
                    if(k%9==1||k%11==3)continue;
                    Color c=dyes[(k*3)%dyes.Length];
                    float dx=2.55f/n,h=.30f+.115f*Cos(k*1.89f);
                    var a=A((i+.5f)*dx-1.275f,.404f+j*.5f,.012f);
                    if(far){if(i%3==0)Box(a+Y*.16f,dx,.32f,.63f,c);continue;}
                    if(role==Use.Books){
                        Box(a+Y*h*.5f,dx-.012f,h,.456f,c,4);
                        Box(a+Y*h*.65f+f*.231f,dx-.015f,.036f,.012f,srGold,1);
                    }else if(role==Use.Bolts){
                        var v=a+Y*.203f;
                        Cone(v-f*.29f,v+f*.35f,.205f,.205f,c,4,10);
                        Cone(v+f*.351f,v+f*.369f,.086f,.086f,srCloth,4);
                    }else if(role==Use.Herbs)Pot(a,h,c);
                    else{
                        Box(a+Y*.15f,dx-.04f,.3f,.47f,bone,4);
                        Box(a+Y*.16f,.096f,.329f,.482f,c,4);
                    }
                }
            }
            if(role!=Use.Bolts)Lamp(A(-.89f,2.405f));
            else Cloth(A(.7f,1.408f,.31f),.94f,1.2f,dye);
        }
        void Goods(Use role){
            switch(role){
                case Use.Bunk:case Use.Cot:case Use.Settle:case Use.Cradle:{
                    if(role==Use.Bunk)Cloth(A(-.66f,2.78f,-.54f),1.18f,1.77f,trim);
                    if(role==Use.Settle){
                        foreach(int s in sides)Box(A(s*1.04f,.724f,-.17f),.55f,.47f,.24f,s<0?trim:bone,4);
                    }else{
                        float t=role==Use.Cradle?.49f:1;
                        Box(A(-.812f*t,.584f),.46f*t,.18f,.78f*t,salt,4);
                        Box(A(.32f*t,.552f),1.52f*t,.118f,1.114f*t,dye,4);
                        if(!far)foreach(int s in sides)Box(A((.65f+s*.117f)*t,.615f),.088f*t,.011f,1.11f*t,srCloth,4);
                    }
                    return;
                }
                case Use.Books:case Use.Pantry:case Use.Bolts:case Use.Herbs:Shelves(role);return;
                case Use.Chart:case Use.Tea:case Use.Game:
                    Table(role);return;
                case Use.Stove:
                    Lamp(A(1.16f,.88f));
                    Cone(A(.18f,.88f),A(.18f,1.32f),.35f,.38f,bronze,1,12);
                    if(far)return;
                    Cone(A(.18f,1.32f),A(.18f,1.42f),.43f,.05f,srGold,1,12);
                    foreach(int s in sides)Box(A(.18f+s*.42f,1.24f),.18f,.07f,.113f,srDark);
                    Box(A(-.66f,.4f,.537f),1.12f,.52f,.04f,bronze,1);
                    Box(A(-.66f,.4f,.57f),.92f,.386f,.04f,H("FF9D37"),6);
                    for(int j=-3;j<=3;j++)Box(A(-.66f+.136f*j,.4f,.6f),.046f,.41f,.049f,srBlack,1);
                    for(int j=0;j<3;j++)Pot(A(.676f+j*.308f,.88f,.34f),.196f+j*.036f,dye);
                    return;
                case Use.Vat:
                    foreach(int s in sides){
                        var q=A(s*.836f,.84f);
                        Cone(q,q+Y*.019f,.636f,.636f,s<0?dye:trim,7,14);
                        if(!far)foreach(float t in new[]{.18f,.74f})
                            Cone(q-Y*t,q+Y*(.057f-t),.694f-.16f*t,.701f-.16f*t,srGold,1,14);
                    }
                    for(int i=-1;i<=1;i++)Cloth(A(i*.918f,2.864f,-.347f),.83f,1.21f+.32f*i,i==0?srCloth:i<0?dye:trim);
                    return;
                case Use.Sail:
                    Cloth(A(-.42f,2.87f,-.347f),1.65f,2,srCloth,.226f);
                    if(!far)for(int j=0;j<7;j++){
                        var a=A(-1.27f+j*.274f,.81f,.214f);
                        Cone(a,a+Y*.276f,.121f,.123f,j%2==0?trim:dye,4);
                        Cone(a+Y*.276f,a+Y*.335f,.055f,.055f,srPine,0);
                    }
                    break;
                case Use.Loom:
                    Cloth(A(-.27f,1.794f,-.24f),1.89f,.962f,dye);
                    Box(A(-.27f,1.79f,-.24f),2.16f,.086f,.12f,srGold);
                    if(!far)for(int i=0;i<34;i++){
                        float t=-1.205f+i*.056f;
                        Line(A(t,1.79f,-.24f),A(t,2.87f,-.34f),.009f,i%5==0?trim:srCloth,4);
                    }
                    break;
                case Use.Organ:case Use.Bells:{
                    bool bell=role==Use.Bells;
                    for(int i=0;i<11;i++){
                        float x=-1.268f+i*.211f;
                        float h=.56f+i*.129f;
                        var a=A(x,.81f,-.21f);
                        if(bell){
                            a+=Y*(1.57f-.408f*Sin(i*.97f+id));
                            Line(a,A(x,2.89f,-.347f),.014f,srDark);
                            Cone(a-Y*.251f,a,.11f,.042f,srGold,1);
                            if(!far)Cone(a-Y*.322f,a-Y*.24f,.036f,.042f,dye);
                        }else{
                            Cone(a,a+Y*h,.098f,.087f,i%2==0?srGold:bronze,1);
                            if(!far){
                                Box(A(x,.863f,.254f),.20f,.102f,.48f,srCloth,7);
                                if(i%3!=0)Box(A(x-.098f,.944f,.115f),.088f,.081f,.217f,srBlack);
                            }
                        }
                    }
                    break;
                }
                case Use.Boat:{
                    Vector3 q=A(-.222f,.828f);
                    Cone(q+Y*.14f,q+Y*1.79f,.046f,.023f,srDark,0);
                    foreach(int s in sides){
                        var v=q+u*s*1.01f+Y*.296f;
                        w.Face(q+Y*(s>0?1.73f:1.33f),v+Y*.155f,q+Y*.416f,q+Y*.416f,s>0?srCloth:dye);
                        w.WetTag(4);
                        foreach(int r in sides){
                            var a=q+f*.264f*r+Y*.29f;
                            w.Face(q+f*.082f*r,a,v,v-Y*.098f,srRust);
                            w.Face(a,a+Y*.065f,v+Y*.118f,v,srGold);
                        }
                    }
                    w.WetTag(0);break;
                }
                case Use.Garden:
                    for(int j=-1;j<=1;j++){
                        var a=A(-.32f+j*.746f,.81f);
                        Pot(a,.666f,j==0?trim:srRust);
                        if(far)continue;
                        var b=a+Y*.728f;
                        for(int k=0;k<14;k++){
                            var d=Rad(k*2.4f+id+j);
                            var v=Vector3.Cross(Y,d)*.108f;
                            var c=b+d*.22f+Y*.436f;
                            var e=c+d*.207f+Y*(.13f+.375f*Cos(k*3.77f));
                            w.Face(b,c+v,e,c,YellowLeaf(k));
                            w.Face(b,c,e,c-v,H("487546"));
                        }
                        w.WetTag(12);
                    }
                    break;
                case Use.Scales:
                    Line(A(-.21f,.81f),A(-.21f,2.38f),.064f,srDark);
                    foreach(int s in sides){
                        var t=A(-.21f+s*.827f,2.22f+s*.129f);
                        Line(A(-.21f,2.22f),t,.037f,srGold);
                        var b=t-Y*.864f;
                        Cone(b-Y*.155f,b,.154f,.377f,bronze,1,12);
                        for(int j=0;j<3;j++)Line(t,b+Rad(j*2.094f)*.36f,.013f,srGold);
                        if(!far)for(int j=0;j<(s<0?4:13);j++){
                            var q=b+Rad(j*2.4f)*(.064f*Sqrt(j));
                            Cone(q,q+Y*.098f,.063f,.042f,s<0?srGold:salt,10,6);
                        }
                    }
                    break;
            }
            Lamp(A(1.238f,.81f,.17f));
        }
        Color YellowLeaf(int k)=>k%4==0?H("BEBC4C"):H("749956");
        void Table(Use role){
            Lamp(A(1.214f,.78f,-.222f));
            if(role==Use.Tea){
                Pot(A(-.11f,.78f),.553f,dye);
                if(far)return;
                Cone(A(.062f,.954f),A(.291f,1.22f),.096f,.042f,dye);
                for(int i=-1;i<=1;i++)foreach(int s in sides){
                    var a=A(i*.78f,.78f,s*.39f);
                    Cone(a,a+Y*.128f,.079f,.106f,srCloth);
                    Cone(a+Y*.128f,a+Y*.132f,.094f,.094f,srDark);
                }
                return;
            }
            bool game=role==Use.Game;
            Box(A(-.22f,.801f),1.88f,.042f,.927f,game?dye:srCloth,4);
            if(far)return;
            if(game){
                for(int i=0;i<10;i++)foreach(int s in sides){
                    float x=-1.06f+i*.186f;
                    var a=A(x,.825f,s*.436f);
                    w.Face(a-u*.089f,a+u*.089f,a-f*.36f*s,a-f*.36f*s,i%2==0?trim:srCloth);
                }
                w.WetTag(4);
            }
            for(int j=0;j<12;j++){
                float x=-1.02f+j*.143f;
                var a=A(x,.827f,.266f*Cos(j*1.63f+id));
                if(game)Cone(a,a+Y*.053f,.069f,.068f,j%2==0?srBlack:ochre);
                else{
                    Cone(a,a+Y*(.068f+.12f*Sin(j*1.45f)*Sin(j*1.45f)),.099f,.02f,srTeal,7,6);
                    if(j>0)Line(a,A(x-.143f,.827f,.266f*Cos((j-1)*1.63f+id)),.008f,srRust);
                }
            }
        }
    }
 }
}
