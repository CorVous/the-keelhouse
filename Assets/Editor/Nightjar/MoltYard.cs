using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    void MoYard(){
        // The high rack runs with the walk. Two shorter poles step down to
        // hand height on the other side, out of the sightline of the seat.
        SrPair(()=>{
            MoSunRack("Long staple",P(115.25f,8.57f,221.35f),-Z,X,7.35f,4.18f,13);
            MoSunRack("First wash",P(124.3f,8.57f,213.15f),X,Z,4.5f,3.61f,7);
            MoSunRack("Last rinse",P(124.3f,8.57f,217.05f),X,Z,4.5f,2.86f,6);
            MoSunSeat(P(126.5f,8.57f,220.85f));
        });
        routes.Add(("Molt brass crank",new[]{P(121,8.55f,221.35f),P(116.78f,8.55f,221.35f),
            P(116.78f,8.55f,219.93f),P(116.24f,8.55f,219.08f)}));
        routes.Add(("Molt tea break",new[]{P(121,8.55f,222.25f),P(124.4f,8.55f,222.25f),
            P(126.5f,8.55f,222.07f)}));
    }

    void MoSunRack(string name,Vector3 p,Vector3 u,Vector3 front,float span,float height,int count){
        string key="Lace Molt "+name;
        var plum=H("673F4A");
        var gold=H("F3BA63");
        float head=height+1.13f;
        Vector3 Ridge(float t)=>p+u*(t*span)+Y*(head-.63f*Sin(PI*t));
        foreach(int i in new[]{0,1}){
            var foot=p+u*(i*span);
            var outwards=u*(2*i-1);
            var tip=Ridge(i);
            Beam(foot-front*.96f+Y*.097f,foot+front*.96f+Y*.097f,.36f,.195f,srDark);
            Beam(foot,tip+Y*.32f,.247f,.247f,wetPine);
            foreach(int s in sides){
                var toe=foot+front*(s*.81f)+Y*.16f;
                Beam(toe,foot+Y*(i==0?.86f:1.84f),.139f,.172f,srPine);
                if(!srFar)Beam(toe-front*.065f,toe+front*.065f,.387f,.118f,plum);
            }
            Beam(tip-Y*.97f-front*.14f,tip-outwards*.78f-Y*.23f-front*.14f,.154f,.152f,srDark);
            var beak=tip+outwards*.53f+Y*.38f;
            Beam(tip,beak,.231f,.224f,srPine);
            if(!srFar){
                Beam(beak,beak+outwards*.16f+Y*.23f,.155f,.153f,plum);
                Beam(foot+Y*.17f,foot+Y*.39f,.31f,.31f,wetGreen);
                Beam(tip-Y*.217f,tip+Y*.19f,.326f,.326f,wetGreen);
                Beam(tip+Y*.19f,tip+Y*.26f,.34f,.34f,gold);
            }
        }
        int steps=srFar?4:12;
        for(int i=0;i<steps;i++){
            var a=Ridge(i/(float)steps);var b=Ridge((i+1f)/steps);
            Beam(a,b,.207f,.205f,plum);
            if(!srFar)Beam(a+Y*.112f,b+Y*.112f,.232f,.049f,srPine);
        }
        SrPart(key+" trestles",0,true);

        var rail=p+Y*height;
        Bar(rail+u*.15f,rail+u*(span-.15f),.082f,srDark,srFar?5:10);
        WetTag(0);
        foreach(int i in new[]{0,1}){
            var top=Ridge(i);
            var inward=u*(1-2*i);
            var saddle=top+inward*.268f-Y*.145f;
            var hook=rail+u*(span*i)+inward*.268f;
            Bar(hook,saddle,.028f,wetRope,5);
            Bar(hook-inward*.092f,hook+inward*.086f,.126f,gold,8);
            if(srFar)continue;
            Bar(saddle-front*.128f,saddle+front*.128f,.183f,srBlack,10);
            Bar(saddle-front*.152f,saddle+front*.152f,.096f,srGold,8);
            Bar(top-front*.178f,top+front*.178f,.061f,gold,6);
            var returnLine=top-inward*.194f+front*.185f;
            Drum(saddle+Y*.162f+front*.089f,returnLine,.028f,.028f,wetRope,5,false);
            var foot=p+u*(span*i);
            var stop=foot-inward*.17f+front*.185f+Y*(i==0?1.673f:1.24f);
            Drum(returnLine,stop,.026f,.026f,wetRope,5,false);
            if(i==1){
                Drum(stop,stop-Y*.17f,.045f,.135f,srGold,8);
                Drum(stop-Y*.17f,stop-Y*.68f,.135f,.106f,wetGreen,8);
                Bar(stop-Y*.68f,stop-Y*.73f,.121f,gold,8);
            }
        }
        MoSunWinch(p,u,front,gold);
        WetTag(1);
        for(int j=0;j<count;j++){
            float f=j/(count-1f);
            float d=Lerp(.65f,span-.65f,f);
            float wave=.5f+.5f*Cos(f*PI*2.7f+count);
            float drop=(height-.89f)*(.61f+.32f*wave+.07f*Sin(j*8.1f));
            float grade=Clamp01(.18f+.61f*f+.16f*Sin(j*2.6f)+(count==6?.22f:count==7?-.17f:0));
            MoSunHank(rail+u*d,u,front,drop,grade,j);
        }
        SrPart(key+" hanks",4);
    }

    // Two wheels on the face of the post. The small one turns the rope
    // drum behind it. The free wooden grip is offset from the lower hub.
    void MoSunWinch(Vector3 foot,Vector3 u,Vector3 f,Color gilt){
        var hub=foot+Y*1.07f+f*.342f;
        var spindle=hub+Y*.603f;
        if(srFar){
            Bar(hub-f*.25f,hub,.42f,brass,8);
            return;
        }
        void Wheel(Vector3 o,float r,int teeth,float phase){
            int n=teeth*4;
            Vector3 Edge(int j,bool inner,float side){
                float a=PI*2*j/n+phase;
                float radius=inner?r-.068f:r+((j%4)<2?.022f:-.022f);
                return o+(u*Cos(a)+Y*Sin(a))*radius+f*(.043f*side);
            }
            for(int j=0;j<n;j++){
                var a=Edge(j,false,-1);var b=Edge(j+1,false,-1);
                var c=Edge(j+1,true,-1);var d=Edge(j,true,-1);
                var t=f*.086f;
                Face(a+t,b+t,c+t,d+t,gilt);Face(d,c,b,a,brass);
                Face(a,b,b+t,a+t,j%4==0?srGold:brass);
                Face(d+t,c+t,c,d,brass);
            }
            for(int j=0;j<6;j++){
                float a=j*PI/3+phase;
                Beam(o,o+(u*Cos(a)+Y*Sin(a))*(r-.054f),.057f,.054f,brass);
            }
            Bar(o-f*.252f,o+f*.078f,.086f,wetGreen,9);
            Bar(o+f*.078f,o+f*.107f,.057f,gilt,7);
        }
        Wheel(hub,.402f,12,-PI/48);
        Wheel(spindle,.201f,6,-PI/24);
        Bar(spindle-f*.213f,spindle-f*.057f,.153f,brass,10);
        for(int j=0;j<4;j++){
            var a=spindle-f*(.077f+.036f*j);
            Bar(a,a-f*.03f,.17f,wetRope,10);
        }
        var crank=hub+f*.092f;
        var pin=crank+u*.259f-Y*.15f;
        Beam(crank,pin,.054f,.064f,srGold);
        Bar(pin,pin+f*.283f,.031f,brass,7);
        Drum(pin+f*.049f,pin+f*.254f,.044f,.057f,srRust,8);
    }

    // A hank goes over the pole, opens out by a quarter turn, then doubles
    // back under itself. The two limbs share the same small downwind bow.
    void MoSunHank(Vector3 p,Vector3 u,Vector3 f,float drop,float grade,int id){
        var light=Color.Lerp(H("FFC25B"),H("FFF3C8"),grade);
        var dark=Color.Lerp(H("A64519"),H("EEB056"),grade);
        float breeze=.145f+.059f*Sin(1.82f*id);
        var low=p+f*breeze-Y*drop;
        if(srFar){
            Drum(p+Y*.15f,low,.105f,.19f,light,5,false);
            Drum(low,low-Y*.21f,.19f,.069f,dark,5);
            return;
        }
        const int n=20;
        var path=new Vector3[n];
        var roll=new float[n];
        var width=new float[n];
        for(int j=0;j<n;j++){
            if(j<=4){
                float a=PI*j/4;
                path[j]=p+.143f*(Y*Sin(a)-f*Cos(a));
                width[j]=.071f;
            }else if(j>=10&&j<=14){
                float a=PI*(j-10)/4;
                path[j]=low+.144f*(u*Cos(a)-Y*Sin(a));
                roll[j]=PI*.5f;
                width[j]=.078f;
            }else{
                float t=(j<10?j-4:20-j)/6f;
                float s=j<10?1:-1;
                float a=SmoothStep(0,PI*.5f,t);
                var bow=f*(breeze*(t+.72f*Sin(PI*t)))+u*(.038f*Sin(PI*t+id)*Sin(PI*t));
                path[j]=p-Y*(t*drop)+bow+s*.144f*(u*Sin(a)+f*Cos(a));
                roll[j]=a;
                width[j]=.074f+.025f*Sin(PI*t)*(.76f+.24f*Sin(13*t+id));
            }
        }
        var rings=new Vector3[n][];
        for(int j=0;j<n;j++){
            var axis=(path[(j+1)%n]-path[(j+n-1)%n]).normalized;
            var b=Vector3.Cross(axis,u*Cos(roll[j])-f*Sin(roll[j])).normalized;
            var a=Vector3.Cross(b,axis);
            var ring=rings[j]=new Vector3[6];
            for(int k=0;k<6;k++){
                float turn=k*PI/3+Sin(2*PI*j/n+id)*.47f;
                ring[k]=path[j]+width[j]*(a*Cos(turn)+b*Sin(turn));
            }
        }
        for(int j=0;j<n;j++){
            int next=(j+1)%n;
            float depth=Clamp01((p.y-(path[j].y+path[next].y)*.5f)/drop);
            var tone=Color.Lerp(light,dark,depth*depth*.91f);
            for(int k=0;k<6;k++){
                int m=(k+1)%6;
                var tint=k%3==0?Color.Lerp(tone,cream,.23f):Shade(tone,k%3==1?.85f:1);
                Face(rings[j][k],rings[j][m],rings[next][m],rings[next][k],tint);
            }
            // The loose fibres rejoin the bundle as it turns on the pole.
            foreach(int k in new[]{1,4}){
                Vector3 Strand(int i,float offset){
                    float lift=1.03f+.3f*Sin(PI*i/10)*Sin(PI*i/10);
                    return path[i]+(rings[i][k]-path[i])*lift+
                           (rings[i][k+1]-rings[i][k-1])*offset;
                }
                var a=Strand(j,-.055f);var b=Strand(j,.055f);
                var c=Strand(next,.055f);var d=Strand(next,-.055f);
                Face(a,b,c,d,light);Face(d,c,b,a,light);
            }
        }
    }

    void MoSunSeat(Vector3 p){
        var plum=H("703D48");
        var blue=H("226270");
        var tray=p-X*2.06f;
        var top=tray+Y*.691f;
        Block(p+Y*.342f,2.99f,.119f,.738f,srPine);
        foreach(int s in sides){
            var q=p+X*(s*1.374f);
            Block(q+Y*.192f,.164f,.38f,.647f,srDark);
            Block(q+Y*.528f,.091f,.292f,.591f,srDark);
            Block(q+Y*.681f,.217f,.104f,.819f,srPine);
        }
        if(!srFar)Block(p+Y*.169f,2.71f,.113f,.13f,srPine);
        Drum(tray,top-Y*.069f,.265f,.197f,srDark,10);
        Bar(top-Y*.08f,top,.467f,srPine,14);
        WetTag(0);
        foreach(int s in sides){
            var c=p+X*(s*.65f);
            Block(c+Y*.438f,1.291f,.093f,.709f,blue);
            WetTag(4);
            // Two scalloped backs, fanned from the hinge of a pen shell.
            var heel=c+P(0,.381f,-.294f);
            if(srFar){
                Beam(heel,heel+P(0,.813f,-.158f),1.21f,.089f,plum);
                continue;
            }
            for(int j=-6;j<=6;j++){
                float k=j/6f;
                var a=heel+X*(k*.223f);
                var b=heel+P(.59f*k,.925f-.272f*k*k,-.197f+.118f*k*k);
                var normal=P(0,.193f,1).normalized;
                var start=Rect(a,X*.018f,-normal*.044f);
                var end=Rect(b,X*.046f,-normal*.038f);
                var tip=Rect(b+Y*(j%2==0?.054f:.027f),X*.034f,-normal*.031f);
                Join(start,end,j%2==0?plum:srRust);Join(end,tip,srGold);Cap(tip,srGold,true);
                if(j%2==0)Bar(b+normal*.035f,b+normal*.057f,.024f,cream,6);
            }
            WetTag(0);
        }
        SrPart("Lace Molt fan seat",0,true);
        if(srFar){
            Block(p+P(.876f,.497f,.082f),.506f,.028f,.62f,ochre);
            Block(p+P(.876f,.385f,.392f),.506f,.23f,.03f,ochre);
        }else{
            // One striped wrap has slipped over the front of the cushion.
            var edge=p+P(.876f,.494f,.373f);
            Vector3 Shawl(int i,int j){
                float x=(i-9)*.03f,ripple=.007f*Sin(1.8f*i);
                switch(j){
                    case 0:return edge+P(x,.014f+ripple,-.608f+.093f*x);
                    case 1:return edge+P(x,.016f+ripple,-.029f);
                    case 2:return edge+P(x,-.032f,.033f+ripple);
                    default:return edge+P(x,-.274f+.11f*x,.061f+2*ripple);
                }
            }
            for(int i=0;i<18;i++){
                Color tint=i%6==1?plum:i%6==2?cream:i%6==0?srRust:ochre;
                for(int j=0;j<3;j++){
                    var a=Shawl(i,j);var b=Shawl(i+1,j);var c=Shawl(i+1,j+1);var d=Shawl(i,j+1);
                    Face(d,c,b,a,tint);Face(a,b,c,d,tint);
                }
                var fringe=Shawl(i,3);
                Drum(fringe,fringe+P(.016f,-.078f+.021f*Cos(i),.014f),.005f,.011f,tint,4,false);
            }
            WetTag(4);
            Bar(top-Y*.423f,top-Y*.362f,.247f,brass,12);
            Bar(top-Y*.091f,top-Y*.059f,.474f,srGold,14);
            WetTag(1);
            var flask=top+P(.157f,0,-.194f);
            Drum(flask,flask+Y*.247f,.088f,.103f,blue,12);
            Drum(flask+Y*.247f,flask+Y*.321f,.103f,.042f,blue,12);
            Bar(flask+Y*.321f,flask+Y*.368f,.048f,cream,10);
            Bar(flask+Y*.368f,flask+Y*.406f,.036f,wetRope,8);
            foreach(int s in sides){
                var cup=top+P(-.187f+.083f*s,0,-.145f+.059f*s);
                Drum(cup,cup+Y*.105f,.048f,.078f,s==1?blue:plum,12);
                Bar(cup+Y*.098f,cup+Y*.108f,.079f,cream,12);
                Bar(cup+Y*.107f,cup+Y*.109f,.068f,srDark,12);
            }
            WetTag(7);
            // A sample book. Brass pins secure a progression of fibres from
            // rust brown to cream on the left, with tally strokes opposite.
            var book=top+P(.008f,.021f,.176f);
            Block(book,.461f,.041f,.293f,plum);
            foreach(int s in sides)Block(book+P(s*.11f,.029f,0),.211f,.024f,.28f,srCloth);
            for(int j=0;j<6;j++){
                var row=book+P(0,.046f,j*.039f-.097f);
                var dye=Color.Lerp(srRust,ochre,j*.25f);
                if(j>3)dye=Color.Lerp(ochre,cream,(j-3)*.415f);
                Bar(row-X*.173f,row-X*.047f,.009f,dye,5);
                Bar(row-X*.173f,row-X*.173f+Y*.011f,.008f,brass,5);
                for(int k=0;k<1+(j*3)%7;k++){
                    var mark=row+X*(.166f-.018f*k)-Y*.004f;
                    Face(mark-Z*.011f,mark+Z*.011f,mark+Z*.011f+X*.004f,mark-Z*.011f+X*.004f,srDark);
                }
            }
        }
        SrPart("Lace Molt colour samples",4);
    }
 }
}
