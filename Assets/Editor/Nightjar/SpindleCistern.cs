using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Washbasin(){
        var p=Sp(30);
        const int sectors=36;
        var cobalt=H("245978");
        var brassEdge=H("C78A51");
        Drum(p,p+Y*.133f,1.44f,1.44f,slate,36);
        for(int j=0;j<sectors;j++){
            var a=Horiz((j+.025f)*2*PI/sectors);
            var b=Horiz((j+.975f)*2*PI/sectors);
            Vector3[] Arch(Vector3 v)=>new[]{p+v*1.26f,p+v*1.69f,p+v*1.676f+Y*.127f,p+v*1.26f+Y*.156f};
            var tone=Color.Lerp(H("914835"),H("CE8160"),R(0,1));
            Join(Arch(b),Arch(a),tone);Cap(Arch(a),tone,true);Cap(Arch(b),tone,false);
            var n=Horiz((j+.5f)*2*PI/sectors);
            var stud=p+n*1.424f+Y*.771f;
            Bar(stud,stud+n*.049f,.038f,gilt,6);
        }
        Batch("Brick apron",4);
        Drum(p+Y*.132f,p+Y*.221f,1.307f,1.273f,stone,36);
        Drum(p+Y*.22f,p+Y*.76f,1.25f,1.402f,cobalt,36,false);
        Drum(p+Y*.857f,p+Y*.523f,1.291f,1.224f,cobalt,36,false);
        RingAt(p+Y*.785f,1.376f,.152f,brassEdge,36);
        RingAt(p+Y*.253f,1.271f,.044f,bronze,36);
        for(int j=0;j<36;j++){
            var u=Horiz(PI*j/18);
            Bar(p+Y*.217f+u*1.25f,p+Y*.767f+u*1.407f,.014f,brass,5);
        }
        Drum(p+Y*.56f,p+Y*1.38f,.326f,.182f,bronze,24);
        RingAt(p+Y*.685f,.324f,.069f,brass,24);
        RingAt(p+Y*1.252f,.221f,.064f,gilt,24);
        Drum(p+Y*1.306f,p+Y*1.56f,.27f,.607f,cobalt,24);
        for(int i=0;i<16;i++){
            var u=Horiz(i*PI/8);
            Bar(p+u*.277f+Y*1.317f,p+u*.609f+Y*1.569f,.024f,brass);
        }
        Drum(p+Y*1.56f,p+Y*1.679f,.64f,.645f,brassEdge,32,false);
        RingAt(p+Y*1.676f,.631f,.036f,gilt,32);
        for(int i=0;i<8;i++){
            var u=Horiz(i*PI/4);
            var q=p+Y*1.607f+u*.61f;
            Drum(q,q+u*.12f,.092f,.06f,bronze,10);
            Drum(q+u*.115f,q+u*.148f,.08f,.075f,gilt,10);
        }
        Batch("Drinking cistern",7);
        // One common dipper on a captive chain.
        var rim=p+X*1.37f+Y*.858f+Z*.19f;
        var cup=rim+X*.196f-Y*.51f-Z*.043f;
        Bar(cup,rim+X*.024f,.028f,gilt);
        Bar(rim-X*.119f,rim+X*.024f,.028f,brass);
        Drum(cup-Y*.055f,cup+X*.07f+Y*.088f,.056f,.141f,brass,16,false);
        Drum(cup+X*.067f+Y*.077f,cup-Y*.055f,.13f,.035f,umber,16);
        Line(cup-X*.021f,rim-Z*.29f,.292f,.013f,bronze);
        Batch("Dipper",7,false);
        // Incompressible jet, gradually narrowing as it falls under gravity.
        var water=H("549B99");water.a=.51f;
        var stream=H("9FC8C6");stream.a=.59f;
        Drum(p+Y*.602f,p+Y*.691f,1.242f,1.279f,water,48);
        Drum(p+Y*1.547f,p+Y*1.652f,.619f,.63f,water,36);
        for(int i=0;i<8;i++){
            var u=Horiz(i*PI/4);
            Vector3 Jet(float t)=>p+u*(.751f+.596f*t)+Y*(1.607f-4.905f*t*t);
            float Radius(float t)=>.044f*Sqrt(.596f/Sqrt(.596f*.596f+9.81f*9.81f*t*t));
            for(int j=0;j<12;j++){
                float a=j*.0365f,b=(j+1)*.0365f;
                Drum(Jet(a),Jet(b),Radius(a),Radius(b),stream,8,false);
            }
        }
        Batch("Overflow",7,false);
        Loop("Filter bowls","Runoff",p+Y*1.3f,1,12,.25f,1.12f);
    }
 }
}
