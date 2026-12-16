using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void StepStreet(Vector3 a,Vector3 b,float width,int steps){
        var dir=FlatDir(b-a);var r=Vector3.Cross(Y,dir);
        Vector3[] End(Vector3 p)=>new[]{p-r*width*.5f-Y*.29f,p+r*width*.5f-Y*.29f,p+r*width*.5f,p-r*width*.5f};
        Join(End(a),End(b),plank);Cap(End(a),wood,false);Cap(End(b),wood,true);
        for(int i=0;i<steps;i++){
            var edge=Vector3.Lerp(a,b,(i+.5f)/steps);
            Beam(edge-r*width*.49f,edge+r*width*.49f,.062f,.052f,i%4==0?brass:bone);
        }
        foreach(int s in sides){
            var off=r*(width*.5f*s);
            Beam(a+off-Y*.23f,b+off-Y*.23f,.17f,.61f,ox);
            Rail(a+off,b+off);
            for(int i=1;i<=3;i++){var leg=Vector3.Lerp(a,b,i/3f)+off;Beam(leg,leg-Y*((b.y-a.y)*i/3),.156f,.16f,wood);}
        }
    }
    void SailPatch(Vector3 c,Vector3 u,Vector3 v,Vector3 normal,float sag,Color col,int pattern){
        Vector3 Node(float a,float b)=>c+a*u+b*v+normal*(sag*(1-a*a)*(1-b*b)+.037f*Sin(14*a+2*b));
        for(int j=0;j<10;j++)for(int k=0;k<8;k++){
            float a=-1+j*.2f,b=-1+k*.25f;
            bool stripe=pattern==1?(j==1||j==8):pattern==2?(Abs(k-3)+Abs(j-4)<=2):pattern==3?(j%2==0):false;
            Face(Node(a,b),Node(a+.2f,b),Node(a+.2f,b+.25f),Node(a,b+.25f),stripe?ochre:col);
            if(k==0||k==7){
                float e=k==0?-1:1;
                Bar(Node(a,e),Node(a+.2f,e),.021f,rope,5);
            }
        }
    }
    partial void LoomHouse(){
        // The upper rooms straddle a double-width net repair floor.
        foreach(int s in sides)for(int j=0;j<2;j++){
            float x=s==1?32:46;
            ShutterBay(Sp(x,0,8+4*j),Z,4,4,pearl,s==1&&j==1);
            ShutterBay(Sp(x,4.2f,8+4*j),Z,4,3.68f,s==1?bone:cream,s==-1&&j==1);
        }
        for(int j=0;j<4;j++){
            float x=33.75f+3.5f*j;
            ShutterBay(Sp(x,0,6),X,3.5f,4,pearl,j==1||j==2);
            ShutterBay(Sp(x,0,14),X,3.5f,4,bone);
        }
        foreach(float x in new[]{35.5f,42.5f}){
            ShutterBay(Sp(x,4.2f,6),X,3,3.68f,cream,true);
            ShutterBay(Sp(x,4.2f,14),X,3,3.68f,shell,x<39);
            foreach(int s in sides)foreach(float z in new[]{6,14})
                ShutterBay(Sp(x+s*2.5f,4.2f,z),X,2,3.68f,shell);
        }
        Block(Sp(39,6.04f,10),.24f,3.68f,8,bone);
        Batch("Gable windows",5);
        Pitch("Loft",32,46,10,4,7.88f,2.69f,deep,6);
        Block(Sp(39,4.049f,9.57f),14.25f,.302f,12.68f,pearl);
        Block(Sp(35.41f,4.049f,17.087f),2.36f,.302f,2.36f,pearl);
        Block(Sp(47.01f,4.049f,9.57f),1.77f,.302f,12.68f,pearl);
        for(int i=0;i<=4;i++){
            float x=new[]{32f,34f,39f,44f,46f}[i];
            Block(Sp(x,3.76f,9.51f),.262f,.298f,12.83f,wood);
            foreach(float z in new[]{5.74f,14.26f}){
                var p=Sp(x,0,z);
                Block(p+Y*3.87f,.26f,7.74f,.312f,wood);
                Block(p+Y*.37f,.41f,.74f,.46f,umber);
                Beam(p+Y*2.31f,p+Y*3.78f+Z*(z<10?-2:1.53f),.19f,.21f,wood);
                foreach(int s in sides)if(i+s>=0&&i+s<=4)Beam(p+Y*2.86f,p+Y*3.79f+X*1.11f*s,.164f,.164f,wood);
            }
        }
        foreach(int s in sides){
            var p=Sp(47.61f,0,9.55f+5.62f*s);
            Beam(p,p+Y*3.97f,.21f,.24f,wood);
            Beam(p+Y*1.76f,p+X*1.73f+Y*3.94f,.18f,.2f,wood);
        }
        StepStreet(Sp(22.79f,0,4.55f),Sp(31.95f,4.2f,4.55f),2.18f,26);
        StepStreet(Sp(45.81f,0,17.1f),Sp(36.54f,4.2f,17.1f),2.15f,26);
        void Fence(float x,float z,float w,float r)=>Rail(Sp(x,4.2f,z),Sp(w,4.2f,r));
        Fence(32,3.37f,47.79f,3.37f);Fence(47.79f,3.37f,47.79f,15.78f);
        Fence(47.79f,15.78f,46.22f,15.78f);Fence(43.42f,15.78f,36.55f,15.78f);Fence(34.32f,15.78f,32,15.78f);
        Fence(32,15.78f,32,5.65f);Fence(34.32f,15.78f,34.32f,18.16f);Fence(34.32f,18.16f,36.6f,18.16f);
        Batch("Twin galleries",0);
        var front=Sp(36.51f,3.42f,5.61f);
        Block(front,4.54f,.72f,.19f,deep);
        Lettering("SOUND SAILS",front-Z*.12f,X,.436f,cream);
        foreach(int s in sides){
            var c=Sp(39+s*3.41f,0,5.31f);
            Warm(c+Y*2.58f);Warm(c+Y*6.56f);
            Block(c+Y*2.95f+Z*.21f,.16f,.12f,.65f,wood);
            Block(c+Y*6.91f+Z*.21f,.16f,.12f,.65f,wood);
        }
        Batch("Chandlery lights",7,false);
        RepairFloor();SailLofts();
        CheckStreet("street to loom",Sp(37,0,1),Sp(37.21f,0,7),Sp(37.21f,0,10.14f),Sp(40.92f,0,10.14f));
        CheckStreet("west workshop door",Sp(29,0,9),Sp(30.62f,0,12),Sp(34,0,12),Sp(34,0,10),Sp(37,0,10));
        CheckStreet("stoop",Sp(21,0,2),Sp(21.7f,0,4.55f),Sp(22.79f,0,4.55f),Sp(31.95f,4.2f,4.55f),Sp(46.99f,4.2f,4.55f));
        CheckStreet("return stair",Sp(46.99f,4.2f,4.55f),Sp(46.99f,4.2f,15),Sp(35.52f,4.2f,15),Sp(35.52f,4.2f,17.1f),Sp(36.54f,4.2f,17.1f),Sp(45.81f,0,17.1f),Sp(47.9f,0,17.1f),Sp(49,0,12),Sp(49,0,0));
        CheckStreet("first flat",Sp(35.5f,4.2f,4.55f),Sp(35.5f,4.2f,15));
        CheckStreet("second flat",Sp(42.5f,4.2f,4.55f),Sp(42.5f,4.2f,11.96f),Sp(47,4.2f,11.96f));
    }
    void RepairFloor(){
        var warp=Sp(39,0,12.45f);
        foreach(int s in sides){
            var post=warp+X*s*3.32f;
            Block(post+Y*1.81f,.286f,3.62f,.29f,wood);
            Block(post+Y*.166f,.49f,.338f,1.94f,umber);
            Beam(post+Y*1.99f,post-Z*.88f+Y*.28f,.13f,.149f,wood);
            var q=warp+Y*(s<0?.51f:3.19f);
            Bar(q-X*3.81f,q+X*3.81f,.112f,wood,16);
            Bar(q-X*3.06f,q+X*3.06f,.201f,shell,20);
            foreach(int k in sides){
                var hub=q+X*k*3.61f;
                Eyelet(hub,.357f,.043f,.06f,brass,18);
                for(int j=0;j<3;j++){
                    var r=(Y*Cos(j*PI/3)+Z*Sin(j*PI/3))*.36f;
                    Bar(hub-r,hub+r,.028f,wood,5);
                }
            }
        }
        WorkTable(Sp(43.73f,0,8.57f),2.52f,1.71f,.912f,plank);
        WorkTable(Sp(43.73f,0,10.04f),2.21f,.46f,.478f,plank);
        WorkTable(Sp(33.69f,0,7.51f),1.67f,1.17f,.921f,wood);
        for(int j=0;j<3;j++)Block(Sp(44.65f,.45f+.79f*j,13.37f),2.25f,.099f,.834f,plank);
        foreach(int s in sides)Block(Sp(44.65f+s*1.09f,1.35f,13.37f),.13f,2.7f,.78f,wood);
        Batch("Handwheels",6);
        SailPatch(warp+Y*1.85f-Z*.206f,X*3,Y*1.37f,-Z,.22f,shell,2);
        for(int s=0;s<2;s++){
            var rod=warp+X*(s==0?-2.3f:2.3f)+Y*2.27f-Z*1.36f;
            Bar(rod,rod+Y*1.67f,.025f,iron);Warm(rod);
        }
        for(int i=0;i<12;i++){
            var q=Sp(43.92f+.488f*(i%4),.71f+.79f*(i/4),13.44f);
            Drum(q-Z*.596f,q+Z*.37f,.219f,.219f,new[]{tide,copper,cream,ochre,ox}[i%5],12);
            Drum(q-Z*.635f,q-Z*.594f,.067f,.067f,wood,8);
        }
        for(int j=0;j<5;j++){
            var p=Sp(33.07f+.306f*j,.921f,7.73f);
            Bar(p,p+Y*.426f,.059f,wood);Bar(p+Y*.032f,p+Y*.32f,.136f,j%2==1?ox:ochre,12);
        }
        for(int i=0;i<10;i++){
            var q=Sp(44.09f,.959f+.067f*i,8.66f);
            Block(q+X*R(-.066f,.091f),1.26f,.073f,.92f,i==7?ox:i<5?pearl:shell);
        }
        for(int i=0;i<4;i++){
            var p=Sp(43,.937f,8.05f+.33f*i);
            RingAt(p,.117f,.026f,brass,14);
        }
        Batch("Torn sun",2,false);
        Loop("Loft creak","Cable strain",warp+Y*2,1,10,.127f,1.36f);
    }
    void SailLofts(){
        // The narrow east flat belongs to a family. The larger beds next door are shared between watches.
        foreach(int i in new[]{0,1,2,3}){
            bool small=i==1;
            var p=Sp(new[]{33.28f,37.77f,40.31f,44.67f}[i],4.2f,new[]{11.91f,12.42f,8.47f,8.47f}[i]);
            float size=small?1.72f:2.47f;
            float w=small?1.17f:1.62f;
            int s=i<2?1:-1;
            Block(p+Y*.265f,w,.385f,size,wood);
            Block(p+Y*.586f,w,.262f,size,cream);
            Block(p+Y*.74f-Z*s*.288f,w+.067f,.17f,size-.54f,i==0?indigo:i==1?ox:tide);
            Block(p+Y*.895f+Z*s*(size*.5f-.316f),w*.741f,.178f,.469f,shell);
            Block(p+Y*.848f+Z*s*(size*.5f-.664f),w+.08f,.079f,.185f,ochre);
            Block(p+Y*.47f+Z*s*size*.5f,w+.121f,.937f,.091f,plank);
        }
        WorkTable(Sp(33.41f,4.2f,7.51f),1.941f,1.191f,.787f,plank);
        WorkTable(Sp(33.43f,4.2f,8.69f),.66f,.54f,.441f,plank);
        WorkTable(Sp(37.96f,4.2f,8.05f),1.02f,3.13f,.922f,wood);
        WorkTable(Sp(42.47f,4.2f,13.35f),4.84f,.89f,.88f,wood);
        Block(Sp(40.21f,4.59f,11.44f),1.36f,.781f,1.271f,deep);
        Block(Sp(40.21f,5,11.44f),1.41f,.097f,1.3f,plank);
        Batch("Watch bunks",0);
        for(int j=0;j<2;j++){
            var q=Sp(35.51f+j*7,6.68f,9.9f);
            Bar(q,q+Y*1.46f,.023f,iron);Warm(q);
            var r=Sp(35.51f+j*7,4.218f,9.93f);
            Block(r,2.37f,.032f,4.34f,j==1?indigo:ox);
            for(int i=-1;i<=1;i+=2)for(int k=0;k<3;k++)Block(r+Y*.018f+Z*i*(2-.15f*k),2.37f,.01f,.071f,k==0?ochre:bone);
        }
        Stoneware(Sp(38,5.122f,8.31f),.421f,blueLamp,false);
        Stoneware(Sp(33.96f,4.99f,7.61f),.119f,ox);
        Warm(Sp(33.13f,5.144f,7.63f));
        for(int j=0;j<13;j++){
            var p=Sp(41.12f+j*.197f,5.08f,13.31f);
            if(j==0||j==12)Stoneware(p,.131f,cream,false);
            else Block(p+Y*.181f,.175f,R(.34f,.52f),.384f,j%3==0?ox:j%3==1?tide:ochre);
        }
        // One kite in the making and a string of paper boats over the child's cot.
        var kite=Sp(37.89f,5.76f,10.2f);
        foreach(int s in sides)Face(kite+Y*.77f,kite+X*s*.566f,kite-Y*1.08f,kite-Y*.06f,s>0?ox:ochre);
        Bar(kite+Y*.77f,kite-Y*1.08f,.029f,wood);Bar(kite-X*.57f,kite+X*.57f,.026f,wood);
        Bar(kite+Y*.77f,kite+Y*2.31f,.009f,rope,5);
        var pivot=Sp(37.7f,6.92f,12.39f);
        Bar(pivot,pivot+Y*1.3f,.016f,wood);
        RingAt(pivot,.63f,.019f,brass,22);
        for(int i=0;i<6;i++){
            var p=pivot+Horiz(i*PI/3)*.63f;var q=p-Y*(.391f+.193f*Sin(i*PI/3));
            Bar(p,q,.008f,rope,5);
            Beam(q-X*.201f,q+X*.201f,.14f,.11f,i%2==0?ox:tide);
            Face(q,q+X*.152f,q+Y*.253f,q+Y*.132f,shell);
        }
        Batch("Kite and cradle",2,false);
    }
 }
}
