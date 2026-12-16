using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    void MoHouse(){
        var floor=P(119.8f,1.27f,279.5f);
        void Visit(string item,float x,float z){
            routes.Add(("Molt "+item,new[]{P(120.2f,1.25f,z),P(x,1.25f,z)}));
        }
        Visit("hackling bench",117.84f,276.8f);
        Visit("warp",121.92f,276.8f);
        Visit("drying silk",117.82f,282.1f);
        SrPair(()=>{
            MoCanopy(floor);
            MoTrusses(floor);
            MoWeaving(floor+P(3.75f,0,-2.7f));
            MoCarding(floor+P(-3.38f,0,-2.7f));
            foreach(int s in sides)MoSkeins(floor+P(s*3.48f,0,2.62f),s);
            SrPart("Lace Molt silk frames",0,true);
            MoHamper(floor+P(-2.64f,0,-4.88f),.44f,1);
            MoHamper(floor+P(-3.79f,0,-5.03f),.54f,2);
            MoHamper(floor+P(3.67f,0,-4.58f),.41f,3);
            foreach(int s in sides)MoHamper(floor+P(3.53f*s,0,5.43f),.50f,s+4);
            SrPart("Lace Molt harvest",0,true);
        });
    }

    // The canvas rides a sagging ridge cable. Four narrow hems turn down
    // at the edges. Use the linen shader's physical weave and stitched seams.
    Vector3 MoSail(Vector3 p,float u,float v){
        float a=Abs(u),b=1-a;
        float folds=.067f*Sin(10*PI*v+3*a)*Sin(PI*a)+.046f*Sin(6*PI*v)*a;
        float y=3.76f+(1.52f+1.18f*v*v)*b*b+.17f*a*v*v+folds;
        return p+P(u*5.52f,y,v*5.45f);
    }
    void MoCanopy(Vector3 o){
        int n=srFar?5:12,m=srFar?10:40;
        for(int i=-n;i<n;i++)for(int j=0;j<m;j++){
            float u=i/(float)n,v=2f*j/m-1,a=(i+1f)/n,b=2f*(j+1)/m-1;
            var dye=Color.Lerp(H("F3A541"),H("FFCF75"),.37f+.24f*Cos(i*1.8f)+.26f*Sin(j*.63f));
            Face(MoSail(o,u,v),MoSail(o,u,b),MoSail(o,a,b),MoSail(o,a,v),dye);
            Vector4 Weave(float x,float z)=>new Vector4(z*5.45f+.2f,x*5.95f+.16f,0,4);
            wetUv.Add(Weave(u,v));wetUv.Add(Weave(u,b));wetUv.Add(Weave(a,b));wetUv.Add(Weave(a,v));
        }
        foreach(int s in sides){
            for(int j=0;j<m;j++){
                float a=2f*j/m-1,b=2f*(j+1)/m-1;
                var l=MoSail(o,s,a);var r=MoSail(o,s,b);
                Face(l,r,r-Y*.097f,l-Y*.097f,H("CC6829"));
                if(srFar)continue;
                Face(l-Y*.097f,r-Y*.097f,r-Y*.13f,l-Y*.13f,H("FFDA8C"));
                if(s>0)Drum(MoSail(o,0,a)-Y*.044f,MoSail(o,0,b)-Y*.044f,.056f,.056f,wetRope,5,false);
            }
            for(int j=-n;j<n;j++){
                var a=MoSail(o,j/(float)n,s);var b=MoSail(o,(j+1f)/n,s);
                Face(a,b,b-Y*.096f,a-Y*.096f,H("D87933"));
                if(!srFar)Face(a-Y*.096f,b-Y*.096f,b-Y*.128f,a-Y*.128f,srCloth);
            }
        }
        SrPart("Lace Molt saffron sail",4);
    }
    void MoTrusses(Vector3 p){
        foreach(int s in sides){
            var rail=p+X*(s*4.97f);
            Beam(rail-Z*5.76f+Y*3.54f,rail+Z*5.76f+Y*3.54f,.19f,.21f,srDark);
            for(int j=-1;j<=1;j++){
                var q=rail+Z*(j*5.45f);
                Beam(q,q+Y*3.78f,.206f,.21f,wetPine);
                foreach(int t in sides)if(j*t<=0)
                    Beam(q+Y*2.47f,q+Y*3.53f+Z*t*.99f,.122f,.133f,srDark);
                Beam(q+Y*2.53f,q-X*s*1.04f+Y*3.54f,.14f,.123f,srDark);
                if(srFar)continue;
                Block(q+Y*.181f,.282f,.362f,.282f,srDark);
                Block(q+Y*3.33f,.34f,.16f,.36f,srPine);WetTag(0);
                foreach(float h in new[]{.36f,2.49f,3.25f}){
                    Block(q+Y*h,.242f,.076f,.244f,srGold);
                    Bar(q-X*.142f+Y*h,q+X*.142f+Y*h,.032f,srBlack,6);
                }
                WetTag(1);
            }
            var end=p+Z*s*5.45f;
            Beam(end-X*5.52f+Y*3.55f,end+X*5.52f+Y*3.55f,.211f,.232f,wetPine);
            Beam(end+Y*3.27f,end+Y*6.69f,.189f,.191f,srDark);
            var peak=end+Y*6.35f;
            Beam(peak-Z*s*.44f,peak+Z*s*.47f,.17f,.155f,srPine);
            foreach(int t in sides){
                // Bent top chord follows the curve of the end of the cloth.
                int steps=srFar?3:6;
                for(int i=0;i<steps;i++){
                    var a=MoSail(p,t*i/(float)steps,s)-Y*.151f;
                    var b=MoSail(p,t*(i+1f)/steps,s)-Y*.151f;
                    Beam(a,b,.124f,.126f,srPine);
                }
                Beam(end+X*t*2.53f+Y*3.56f,end+Y*5.44f,.12f,.14f,srDark);
                if(srFar)continue;
                var joint=MoSail(p,t/3f,s)-Y*.153f;
                Beam(joint,end+X*t*1.84f+Y*3.56f,.128f,.13f,wetPine);
                Beam(end+Y*4.27f,joint,.094f,.1f,srPine);
                var bolt=end+Z*s*.12f+X*t*2.53f+Y*3.56f;
                WetTag(0);
                Bar(bolt-Z*s*.023f,bolt+Z*s*.03f,.086f,srGold,8);WetTag(1);
            }
            if(!srFar){
                Drum(end+Y*6.61f,end+Y*6.93f,.148f,.033f,srGold,8);
                Drum(end+Y*3.17f,end+Y*3.35f,.049f,.142f,srGold,8);WetTag(1);
            }
        }
        Beam(p-X*5.48f+Y*3.55f,p+X*5.48f+Y*3.55f,.19f,.22f,wetPine);
        foreach(int t in sides){
            var a=p+X*t*5.48f+Y*3.64f;
            for(int j=-1;j<=1;j++)Beam(a+Z*j*5.45f,a+Z*j*5.45f+Y*(j==0?.14f:.32f),.12f,.122f,srPine);
        }
        SrPart("Lace Molt bent rafters",0,true);
    }
    void MoWeaving(Vector3 p){
        // Two rollers set forward of the uprights; open shed, a heddle,
        // working cloth, treadles and an offset seat leave the warp visible.
        Vector3 W(float z,float y,float x=0)=>p+P(x,y,z);
        foreach(int s in sides){
            var foot=W(1.11f*s,0);
            Block(foot+Y*.086f,1.57f,.172f,.17f,srDark);
            Block(foot+Y*1.55f,.159f,3.1f,.137f,wetPine);
            Beam(foot-X*.64f+Y*.13f,foot+Y*.76f,.098f,.11f,srPine);
            foreach(float y in new[]{.89f,2.69f})
                Block(foot+Y*y-X*.21f,.73f,.14f,.154f,srDark);
            if(srFar)continue;
            WetTag(0);
            foreach(float h in new[]{.25f,1.02f,2.56f,3.05f}){
                Block(foot+Y*h,.181f,.067f,.16f,srGold);WetTag(1);
            }
            Beam(W(.19f*s,.14f,.32f),W(.19f*s,.07f,-.94f),.14f,.056f,srPine);
        }
        Block(W(0,2.94f),.147f,.167f,2.64f,srDark);
        Block(W(0,.24f),.119f,.14f,2.29f,srDark);
        Bar(W(-1.12f,.142f,.32f),W(1.12f,.142f,.32f),.044f,srDark,6);
        foreach(float y in new[]{.89f,2.69f}){
            Bar(W(-1.32f,y,-.34f),W(1.32f,y,-.34f),.074f,srPine,8);WetTag(0);
            Bar(W(-.85f,y,-.34f),W(.85f,y,-.34f),.134f,H("F4B153"),srFar?6:14);WetTag(4);
        }
        Block(W(0,1.34f,-.448f),.083f,.075f,2.11f,srPine);
        foreach(int s in sides)Beam(W(s*.973f,1.34f,-.448f),W(s*.973f,2.94f),.048f,.045f,srDark);
        WetTag(0);
        int n=srFar?9:58;
        for(int i=0;i<n;i++){
            float a=(i/(float)n-.5f)*1.66f,b=a+1.66f/n;
            var tint=i%5==0?ochre:i%3==0?srCloth:H("FFDB81");
            float x=i%2==0?-.449f:-.37f;
            float c=Lerp(a,b,srFar?.95f:.61f);
            Face(W(a,1.34f,x),W(c,1.34f,x),W(c,2.69f,-.47f),W(a,2.69f,-.47f),tint);
            Face(W(a,1.34f,x),W(c,1.34f,x),W(c,1.18f,-.474f),W(a,1.18f,-.474f),tint);
            Face(W(a,1.18f,-.474f),W(b,1.18f,-.474f),W(b,.89f,-.474f),W(a,.89f,-.474f),
                i%12<2?srRust:tint);
        }
        WetTag(4);
        if(srFar)return;
        Bar(W(-1.29f,.89f,-.34f),W(-1.21f,.89f,-.34f),.189f,srGold,14);
        WetTag(1);
        Beam(W(-1.29f,.89f,-.34f),W(-1.29f,1.19f,-.58f),.041f,.054f,srDark);
        Bar(W(-1.29f,1.19f,-.58f),W(-1.45f,1.19f,-.58f),.039f,srPine);
        var seat=W(.76f,0,-1.07f);
        foreach(int s in sides)Block(seat+Y*.22f+Z*s*.28f,.33f,.44f,.094f,srDark);
        Block(seat+Y*.468f,.416f,.085f,.79f,srPine);WetTag(0);
    }
    void MoCarding(Vector3 p){
        foreach(int s in sides){
            foreach(int t in sides)Block(p+P(t*.394f,.4f,s*1.31f),.133f,.8f,.136f,srDark);
            Block(p+P(0,.266f,s*1.31f),.79f,.105f,.09f,srPine);
        }
        Block(p+Y*.27f,.106f,.093f,2.64f,wetPine);
        for(int j=-1;j<=1;j++){
            var a=p+P(j*.36f-.178f,.87f,-1.53f);
            WetBoard(a,a+Z*3.06f,a+Z*3.06f+X*.356f,a+X*.356f,srPine);
        }
        foreach(int s in sides){
            var at=p+Z*s*.613f;
            Beam(at+P(.26f,.87f,0),at+P(-.351f,1.94f,0),.084f,.092f,srDark);
            Beam(at+P(-.351f,.87f,0),at+P(-.351f,1.94f,0),.075f,.082f,wetPine);
        }
        for(int j=0;j<3;j++)Block(p+P(.23f-j*.274f,.95f+j*.48f,0),.106f,.091f,1.445f,srDark);
        WetTag(0);
        if(srFar)return;
        for(int j=0;j<26;j++){
            float z=(j-12.5f)*.044f;
            Drum(p+P(-.32f,1.91f,z),p+P(-.04f,1.425f,z),.016f,.005f,srGold,5,false);WetTag(1);
            Drum(p+P(-.04f,1.425f,z),p+P(.23f,.949f,z),.014f,.019f,j%3==0?cream:ochre,4,false);WetTag(4);
        }
        for(int j=0;j<2;j++){
            var q=p+P(-.26f+.38f*j,.899f,-1.13f);
            Block(q,.074f,.054f,.34f,srDark);
            Bar(q+Z*.13f,q+Z*.36f,.027f,srPine,6);WetTag(0);
            for(int k=-6;k<=6;k++)Drum(q+Z*.024f*k,q+Z*.024f*k+X*.195f,.009f,.003f,srGold,4,false);
            WetTag(1);
        }
        for(int j=0;j<5;j++){
            var a=p+P(-.361f+j*.183f,.87f,1.13f+.13f*Cos(j*3));
            Bar(a,a+Y*.296f,.039f,srDark,6);WetTag(0);
            Bar(a,a+Y*.245f,.087f,j%2==0?ochre:srCloth,9);WetTag(4);
        }
    }
    void MoSkeins(Vector3 p,int side){
        // The stock hangs in shade order, each hank folded over a pole.
        foreach(int s in sides){
            var foot=p+Z*s*2.04f;
            Block(foot+Y*.07f,1.08f,.14f,.14f,srDark);
            Block(foot+Y*1.42f,.124f,2.84f,.124f,wetPine);
            foreach(int t in sides)Beam(foot+Y*.15f+X*t*.437f,foot+Y*.75f,.078f,.071f,srPine);
        }
        Block(p+Y*.23f,.089f,.109f,4.16f,srDark);
        Bar(p-Z*2.28f+Y*2.61f,p+Z*2.28f+Y*2.61f,.065f,srDark,8);WetTag(0);
        for(int j=0;j<11;j++){
            float drop=1.28f+.15f*Sin(j*4.1f+side);
            var q=p+Z*((j-5)*.341f)+Y*2.61f;
            var color=Color.Lerp(side<0?H("FDCC60"):H("BC5E1D"),side<0?cream:H("FFC149"),j*.1f);
            if(srFar){
                Drum(q-Y*drop,q+Y*.088f,.127f,.105f,color,5);WetTag(4);continue;
            }
            // Rounded ends, long falls and a slight turn through the nip.
            const int n=16,m=7;
            Vector3 Loop(int k,int r){
                float a=k*(2*PI/n),c=Cos(a),s=Sin(a),b=r*(2*PI/m);
                float h=(1-c)*.5f;
                float rad=.12f-.038f*h+.017f*Sin(10*h+j);
                var bend=q+Y*(c*.128f-(drop-.16f)*SmoothStep(0,1,InverseLerp(.12f,.88f,h)))+
                    X*(s*rad+.044f*Sin(h*5+j)*h)+Z*(.056f*Sin(j+h*4)*h);
                var across=(X*(s*3)+Y*c).normalized;
                float twist=b+1.7f*h;
                return bend+across*(.054f*Cos(twist))+Z*(.109f*Sin(twist));
            }
            for(int k=0;k<n;k++)for(int r=0;r<m;r++)
                Face(Loop(k,r),Loop(k+1,r),Loop(k+1,r+1),Loop(k,r+1),Shade(color,r%3==1?1.14f:.94f));
            WetTag(4);
        }
    }
    void MoHamper(Vector3 p,float r,int index){
        var rim=p+Y*r*1.28f;
        Drum(p,rim,r*.68f,r,H("AE703E"),srFar?6:14);WetTag(0);
        if(srFar){Drum(rim,rim+Y*r*.36f,r*.93f,r*.61f,ochre,6);WetTag(4);return;}
        for(int j=0;j<14;j++){
            var d=Rad(j*(2*PI/14));
            Drum(p+d*r*.685f,rim+d*r,r*.034f,r*.034f,wetRope,4,false);
        }
        foreach(float h in new[]{.1f,.38f,.68f,.94f}){
            var q=Vector3.Lerp(p,rim,h);float width=(.72f+.32f*h)*r;
            Drum(q,q+Y*r*.073f,width,width+.02f*r,h>.9f?srGold:srDark,14,false);
        }
        WetTag(0);
        for(int j=0;j<8;j++){
            var q=rim+Rad(j*2.4f+index)*(j==0?0:.59f*r);
            var h=Y*(r*(j==0?.71f:.4f+.099f*Sin(index+j*2.1f)));
            var tint=Color.Lerp(ochre,cream,.46f+.43f*Sin(index*5+j));
            Drum(q-Y*r*.128f,q+h*.59f,r*.24f,r*.335f,tint,7,false);
            Drum(q+h*.59f,q+h,r*.335f,r*.108f,tint,7);
        }
        WetTag(4);
    }
 }
}
