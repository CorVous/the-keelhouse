using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // A bay is measured between posts. Sills and crossbars leave the space above them open to air.
    void ShutterBay(Vector3 p,Vector3 u,float span,float h,Color col,bool door=false){
        float opening=door?2.32f:span*.675f;
        float head=door?2.79f:2.67f;
        var l=p-u*opening*.5f;var r=p+u*opening*.5f;
        foreach(int s in sides){
            var jamb=p+s*u*opening*.5f;
            Beam(jamb+Y*head*.5f,p+u*(span*.5f*s)+Y*head*.5f,.31f,head,col);
            Beam(jamb,jamb+Y*head,.148f,.39f,wood);
            var post=p+u*s*span*.5f;
            Beam(post,post+Y*h,.24f,.35f,umber);
        }
        Beam(p-u*span*.5f+Y*(h+head)*.5f,p+u*span*.5f+Y*(h+head)*.5f,.31f,h-head,col);
        Beam(l+Y*head-u*.23f,r+Y*head+u*.23f,.43f,.17f,plank);
        if(door)return;
        Beam(l+Y*.47f,r+Y*.47f,.33f,.94f,stone);
        Beam(l+Y*.95f-u*.14f,r+Y*.95f+u*.14f,.54f,.13f,plank);
        Beam(l+Y*2.25f,r+Y*2.25f,.1f,.081f,wood);
        foreach(int s in sides){
            var mid=p+u*(opening*.177f*s);
            Beam(mid+Y*.96f,mid+Y*head,.078f,.079f,wood);
        }
    }
    void Pitch(string id,float a,float b,float z,float depth,float h,float rise,Color col,int n){
        var ridge=Sp(a,h+rise,z);
        for(int i=0;i<=n;i++){
            var p=Sp(Lerp(a,b,(float)i/n),h,z);
            Beam(p-Z*depth,p+Z*depth,.234f,.272f,wood);
            Beam(p,p+Y*rise,.217f,.254f,wood);
            foreach(int s in sides){
                Beam(p+Y*rise,p+Z*(depth*s),.214f,.248f,wood);
                Beam(p+Y*.08f,p+Z*depth*.48f*s+Y*rise*.51f,.135f,.157f,umber);
                if(i==0||i==n)Face(p,p+Y*rise,p+Z*s*depth*.5f+Y*rise*.5f,p+Z*s*depth,bone);
            }
        }
        Batch(id+" rafters",6);
        foreach(int s in sides){
            float fall=rise/depth;
            var e=ridge+Z*s*(depth+.66f)-Y*(rise+.66f*fall);
            Beam(ridge-X*((b-a)*.5f)+Y*.148f,e-X*((b-a)*.5f)+Y*.148f,b-a+1.05f,.214f,col);
            Beam(e+X*.56f,e-X*(b-a+.56f),.19f,.27f,bronze);
            for(int j=1;j<=6;j++){
                var r=Vector3.Lerp(ridge,e,j/6f)+Y*.272f;
                Beam(r+X*.55f,r-X*(b-a+.55f),.093f,.052f,col);
            }
        }
        Bar(ridge+X*.67f+Y*.31f,ridge-X*(b-a+.67f)+Y*.31f,.185f,copper,10);
        Batch(id+" slate",1);
    }
    void Stoneware(Vector3 p,float size,Color col,bool full=true){
        var q=p+Y*size*.88f;
        Drum(p,q,size*.58f,size,col,14,false);
        Drum(q,q-Y*.059f*size,size,size*.879f,cream,14,false);
        Drum(q-Y*.059f*size,p+Y*.13f*size,size*.879f,size*.48f,col,14,false);
        Drum(p+Y*.1f*size,p+Y*(full?.693f:.13f)*size,size*.45f,size*(full?.771f:.49f),full?copper:bone,14);
        if(full){
            Bar(q+X*size*.22f-Y*.19f*size,q+size*(X*1.55f+Y*.46f),.012f,wood);
            for(int j=0;j<3;j++){
                var b=q-Y*.19f*size+Horiz(2.09f*j)*size*.42f;
                Drum(b,b+Y*size*.066f,size*.12f,size*.1f,j==1?reed:ochre,6);
            }
        }
    }
    void WorkTable(Vector3 p,float w,float d,float h,Color col){
        foreach(int s in sides)foreach(int t in sides){
            var q=p+P((w*.5f-.11f)*s,0,(d*.5f-.11f)*t);
            Block(q+Y*(h*.5f),.117f,h,.12f,wood);
        }
        Block(p+Y*(h-.147f),w-.12f,.16f,d-.12f,umber);
        Block(p+Y*(h-.042f),w,.084f,d,col);
    }
    partial void Kitchens(){
        for(int i=0;i<3;i++){
            ShutterBay(Sp(33+4*i,0,-4.52f),X,4,3.83f,cream,i==1);
            ShutterBay(Sp(33+4*i,0,-13.48f),X,4,3.83f,bone);
        }
        for(int i=0;i<2;i++)ShutterBay(Sp(31,0,-6.76f-4.48f*i),Z,4.48f,3.83f,shell);
        Block(Sp(43,1.915f,-9),.36f,3.83f,9,shell);
        Batch("Mess hall windows",5);
        Pitch("Common hearth",31,43,-9,4.49f,3.82f,2.21f,glaze,4);
        foreach(int s in sides){
            var c=Sp(42.08f,0,-9+2.21f*s);
            Block(c+Y*.4f,1.74f,.8f,3.32f,stone);
            Block(c+Y*1.53f-X*.67f,.39f,1.46f,3.28f,black);
            foreach(int t in sides)Block(c+Y*1.58f+Z*1.44f*t,1.65f,1.62f,.45f,copper);
            Block(c+Y*2.51f,1.85f,.51f,3.42f,copper);
            Block(c+Y*3.04f,1.49f,.59f,2.64f,umber);
            Block(c+Y*5.29f,1.12f,4.32f,1.1f,bone);
            for(int k=0;k<2;k++)Block(c+Y*(6.97f+k*.48f),1.32f,.16f,1.37f,ox);
            Drum(c+Y*7.52f,c+Y*8.14f,.38f,.44f,copper,14,false);
        }
        Batch("Bread ovens",3);
        for(int i=0;i<2;i++){
            var seat=Sp(34,0,-7.08f-4*i);
            WorkTable(seat,3.42f,1.14f,.813f,plank);
            foreach(int s in sides)WorkTable(seat+Z*s*1.01f,3.23f,.41f,.462f,plank);
        }
        WorkTable(Sp(38.68f,0,-12.69f),4.55f,1.05f,.964f,wood);
        WorkTable(Sp(40,0,-6.86f),.94f,3.13f,.94f,plank);
        for(int i=0;i<3;i++)Block(Sp(38.89f,1.41f+.49f*i,-13.09f),3.84f,.081f,.334f,umber);
        Batch("Refectory",6);
        var menu=Sp(37,3.31f,-4.21f);
        Block(menu,4.55f,.791f,.23f,ox);
        Lettering("THE LAST POT",menu+Z*.136f,-X,.413f,cream);
        foreach(int s in sides){
            Warm(Sp(37+1.58f*s,2.33f,-4.11f));
            var centre=Sp(42.08f,0,-9+2.21f*s);
            Bar(centre+Y*2.11f-Z*1.32f,centre+Y*2.11f+Z*1.32f,.068f,black);
            for(int j=0;j<8;j++){
                var ember=centre+P(R(-.17f,.49f),.811f,R(-1.07f,1.07f));
                var hot=ochre;hot.a=0;
                Drum(ember,ember+Y*R(.079f,.214f),.227f,.111f,hot,7);
            }
            firelights.Add(centre+X*.72f+Y*1.26f);
            if(s==1){
                for(int j=-1;j<=1;j++){
                    var tray=centre+Z*.788f*j+Y*1.05f;
                    Block(tray,1.39f,.08f,.722f,gun);
                    for(int k=0;k<3;k++)Drum(tray+X*.423f*(k-1)+Y*.04f,tray+X*.423f*(k-1)+Y*.22f,.187f,.106f,ochre,10);
                }
            }else{
                var q=centre+X*.21f;
                Drum(q+Y*1.02f,q+Y*1.23f,.38f,.69f,black,24);
                Drum(q+Y*1.23f,q+Y*1.71f,.69f,.662f,bronze,24,false);
                RingAt(q+Y*1.71f,.664f,.044f,brass);
                Drum(q+Y*1.45f,q+Y*1.642f,.62f,.655f,copper,24);
                foreach(int t in sides)Bar(q+Z*.657f*t+Y*1.63f,centre+Y*2.116f,.029f,iron);
                Bar(q+X*.55f+Y*1.52f,q+X*1.33f+Y*1.98f,.043f,plank);
            }
        }
        for(int i=0;i<2;i++){
            var p=Sp(34,.813f,-7.08f-4*i);
            foreach(int s in sides)for(int k=-1;k<=1;k++){
                var q=p+Z*.322f*s+X*(k*.979f+R(-.095f,.096f));
                if(i==0&&k==1&&s>0)continue;
                Stoneware(q,.167f,k==1?pearl:cream,i==1||s<0);
                Stoneware(q+X*.284f,.086f,tide,false);
            }
            Bar(p+Y*1.77f,p+Y*4.09f,.029f,bronze);Warm(p+Y*1.62f);
        }
        for(int j=0;j<3;j++)for(int k=0;k<9-j;k++){
            var p=Sp(37.31f+k*.389f,1.451f+.49f*j,-13.051f);
            Stoneware(p,.123f,(k+j)%3==1?glaze:shell,false);
            if(j!=2)Stoneware(p+Y*.066f,.124f,bone,false);
        }
        for(int k=-1;k<2;k++){
            var p=Sp(40,.942f,-6.76f+k*.97f);
            Stoneware(p,.247f,glaze,k<1);
            if(k==0)Warm(p+Y*1.26f);
        }
        Bar(Sp(40,2.32f,-6.76f),Sp(40,3.82f,-6.76f),.02f,black);
        Batch("Night shift service",7,false);
        CheckStreet("supper",Sp(37,0,1),Sp(37,0,-9),Sp(39.21f,0,-9),Sp(39.21f,0,-11.21f));
        CheckStreet("bench aisle",Sp(37,0,-9),Sp(31.9f,0,-9));
        Loop("Stove draw","Lower air",Sp(41.33f,1.6f,-10.9f),1,9,.186f,.76f);
    }
 }
}
