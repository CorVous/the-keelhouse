using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string CrustRoot="Keelhouse - castings and daylight works";
    const string CrustOut=SwiftOut+"/Vault";
    // Ground the secondary frames in the actual shell profile, including the three asymmetric voids.
    void HousePart(string name){
        var m=WorksMesh("Keel "+name);
        var mat=AssetDatabase.LoadAssetAtPath<Material>(SwiftDir+"/Structure/Chalk.mat");
        Mount(root,m,mat,Vector3.zero,true);
    }
    // Open web ribs. Two continuous chords with gusseted joints.
    void VaultWeb(){
        int ix=0;
        foreach(float z in new[]{-2890,-2490,-2092,-1800,-1470,-1110,-696,-295,292,815,1187,1740,2295,2580,2830,3000}){
            var op=Opening(z);float width=z==-2092||z==1187||z==2295?76:32;
            foreach(int s in sides){
                float end=s>0?op.Item1:PI-op.Item2;
                Vector3 At(float t,float d)=>Roof(z,s>0?t*end:PI-t*end,d);
                int n=Max(6,CeilToInt(end*Width(z)/53));
                for(int j=0;j<n;j++){
                    float a=j/(float)n,b=(j+1)/(float)n;
                    var u=At(a,-103);var v=At(b,-103);var key=At((a+b)*.5f,-53);
                    Beam(u,v,width*.46f,5,slate);
                    Beam(u+Y*1.4f,v+Y*1.4f,width*.54f,1.65f,ochre);
                    foreach(int side in sides){
                        var rise=Z*side*width*.199f;
                        Beam(u+rise,key+rise,2.77f,3.27f,copper);
                        Beam(key+rise,v+rise,2.77f,3.27f,copper);
                    }
                    if(j%4==0||j==n-1){
                        var p=At(a,-29);
                        Beam(p,u,9,8,deep);
                        Drum(u-Z*width*.32f,u+Z*width*.32f,6.2f,6.2f,ochre,8);
                    }
                    if(j==n-1)Beam(v,At(1,-46),14,12,slate);
                }
            }
            if(++ix%4==0)HousePart("Arch webs "+ix);
        }
        // Curved strips span between the frames, read as long load paths even from the sea.
        foreach(int s in sides){
            for(int j=0;j<11;j++){
                float a=.255f+j*.123f;
                if(s<0)a=PI-a;
                for(int i=0;i<148;i++){
                    float z=-3276+42*i;
                    bool Gouge(float h){
                        var g=Opening(h);
                        return g.Item2-g.Item1>.003f&&a>g.Item1-.024f&&a<g.Item2+.024f;
                    }
                    if(Gouge(z)||Gouge(z+21)||Gouge(z+42))continue;
                    var r=Roof(z,a,-34);var t=Roof(z+42,a,-34);
                    Beam(r,t,j%3==0?10:6,12,j%3==0?copper:umber);
                    // Shallow weather stops and cap strips on the outside.
                    Beam(Roof(z,a,17),Roof(z+42,a,17),j%3==0?12:6,7,j%3==0?copper:stone);
                }
            }
            HousePart("Shell seams "+(s>0?"east":"west"));
        }
        int number=0;
        foreach(var e in new[]{(-1240f,480f,1.49f,.203f),(238f,872f,1.87f,.616f),(1760f,493f,1.18f,.33f)}){
            Vector3 At(float a,float r,float h){
                float z=e.Item1+(e.Item2+r)*Sin(a),angle=e.Item3+(e.Item4+r/Width(z))*Cos(a);
                return Roof(z,angle,h);
            }
            // The paired lips collect rain. Posts tie them back to the splayed rim of the opening.
            for(int i=0;i<128;i++){
                float a=PI*i/64,b=PI*(i+1)/64;
                var d=At(a,2,-81);var f=At(b,2,-81);var p=At(a,3,-26);var q=At(b,3,-26);
                Beam(d,f,12,9,deep);Beam(d-Y*5,f-Y*5,13,2.4f,ochre);
                Beam(p,q,14,11,slate);
                Beam(At(a,16,36),At(b,16,36),13,13,copper);
                Beam(At(a,42,22),At(b,42,22),14,12,stone);
                if(i%2==0){
                    Beam(d,p,6,7,copper);Beam(At(a,42,20),At(a,15,41),7,8,slate);
                    Beam(p,At(a,16,40),8,8,slate);
                }
                Beam(i%2==0?d:p,i%2==0?q:f,3.1f,3.3f,bronze);
                if(i%8==0){
                    var u=At(a,46,18);
                    Drum(u-Y*17,u+Y*11,16,12,deep,12);
                    Drum(u+Y*11,u+Y*15,13,13,ochre,12);
                }
            }
            HousePart("Oculus "+(++number));
        }
    }
    void BearingSkin(){
        int serial=0;
        foreach(var foot in new[]{(-1,-1860,597,62),(1,-1790,592,57),(-1,-685,714,79),(1,-587,689,96),(-1,670,955,80),(-1,1197,651,101),(1,360,741,138),(1,1130,825,89),(1,2220,680,143)}){
            int side=foot.Item1;float z=foot.Item2,x=foot.Item3,rad=foot.Item4;
            float theta=Acos(Clamp(x/Width(z),.05f,.97f));
            var toe=P(C+side*x,0,z);var cap=Roof(z,side>0?theta:PI-theta,-21);
            Vector3 At(float t)=>Vector3.Lerp(toe,cap,t)+X*(side*rad*.47f*Sin(t*PI));
            float[] levels={-.12f,.036f,.07f,.11f,.17f,.31f,.48f,.62f,.73f,.87f,.94f,1.02f};
            float[] sizes={1.83f,1.64f,1.22f,1.1f,.79f,.56f,.52f,.62f,.83f,1.27f,1.52f,1.7f};
            float Radius(float t,float a){
                int k=1;while(k<levels.Length-1&&t>levels[k])k++;
                return rad*Lerp(sizes[k-1],sizes[k],InverseLerp(levels[k-1],levels[k],t))*(1+.11f*Cos(5*a+.7f+2*t)+.035f*Sin(9*a));
            }
            Vector3 Lobe(float t,float a,float extension){
                var v=At(t)+P(Cos(a),0,-Sin(a)*1.11f)*(Radius(t,a)+extension);
                float u=Clamp((v.x-C)/Width(v.z),-1,1);
                v.y=Min(v.y,Spring(v.z)+Height(v.z)*Sqrt(1-u*u)-28);
                return v;
            }
            // Dress the five original buttress toes. Keep the market entrance clear of the outer flutes.
            for(int leg=0;leg<5;leg++){
                var ray=P(Cos(leg*PI*.4f),0,Sin(leg*PI*.4f));
                var tangent=Vector3.Cross(ray,Y);
                var seed=toe+ray*(rad*2.05f)-Y*14;
                var heel=At(.16f)+ray*rad*.81f;
                var peak=At(.48f)+ray*rad*.31f;
                Vector3 B(float f,float a){
                    bool high=f>1;
                    var start=high?heel:seed;var finish=high?peak:heel;
                    float t=f-(high?1:0);
                    float radius=(high?Lerp(.28f,.17f,t):Lerp(.38f,.28f,t))*rad;
                    var axle=(finish-start).normalized;
                    var lateral=Vector3.ProjectOnPlane(tangent,axle).normalized;
                    var outwards=Vector3.Cross(axle,lateral).normalized;
                    if(Vector3.Dot(outwards,ray)<0)outwards=-outwards;
                    float rib=.53f+.14f*Sin(a*4+z)+.33f*Cos(a*13+.62f*Sin(4*f));
                    var solid=Vector3.Lerp(start,finish,t);
                    return solid+(outwards*Cos(a)+lateral*Sin(a))*radius*(1.034f+.16f*rib);
                }
                if(z==-685&&leg==0)continue;
                foreach(float start in new[]{0f,1.002f}){
                    for(int h=0;h<40;h++){
                        float a=h*PI/20,b=(h+1)*PI/20;
                        var last=B(start,a);var prior=B(start,b);
                        for(int k=1;k<=5;k++){
                            float t=start+.1995f*k;
                            var l=B(t,a);var r=B(t,b);
                            var color=Color.Lerp(H("A18465"),H("FDE8C2"),.55f+.43f*Sin(a*13+.42f*t));
                            if(start==0&&k==1)color=H("7A966D");
                            Face(last,prior,r,l,color);
                            last=l;prior=r;
                        }
                    }
                }
            }
            // Fluted ribs follow the mineral growth, fading out below the upper haunches.
            for(int j=0;j<29;j++){
                float phase=2*PI*j/29,spread=.065f+.025f*Sin(7*j+z);
                var col=Color.Lerp(shell,H("CBA483"),.38f+.32f*Sin(j*4+z));
                var ribs=new List<Vector3[]>();
                foreach(float t in new[]{-.01f,.036f,.058f,.07f,.11f,.17f,.24f,.31f,.4f,.48f,.62f,.73f,.82f,.87f,.94f}){
                    float a=phase-.375f*t+.062f*Sin(t*9+phase*4);
                    float width=rad*(.173f+.067f*Sin(j*7.21f))*(.43f+1.82f*Abs(t-.44f));
                    var r=new Vector3[7];
                    for(int h=0;h<=6;h++){
                        float u=(h-3)/3f;
                        r[h]=Lobe(t,a+spread*u,width*(1-u*u)-1.65f);
                    }
                    if(ribs.Count>0&&!(z==-685&&t<.24f&&Cos(a)>.8f)){
                        var last=ribs.Last();
                        for(int h=0;h<6;h++)
                            Face(last[h],last[h+1],r[h+1],r[h],h==0||h==5?H("AD906F"):h==3?cream:col);
                    }
                    ribs.Add(r);
                }
            }
            // Shell ledges. The edges follow a tidal contour rather than a perfect circle.
            for(int j=0;j<12;j++){
                float y=1+j*3.06f+1.36f*Sin(j*8+z);
                Vector3 Edge(int h,int k){
                    float a=h*PI/64;
                    float rise=1.42f*Cos(6*a+j)+1.31f*Sin(11*a+z)+.42f*Cos(25*a+j);
                    float t=(y+rise+(k==1?2.06f:k==2?3.2f:k==3?4.12f:0))/cap.y;
                    float lip=rad*(.16f+.069f*Sin(j*.64f+5*a)+.042f*Cos(17*a+j*.63f));
                    return Lobe(t,a,k==1?lip:k==2?lip*.87f:-rad*.178f);
                }
                for(int h=0;h<128;h++){
                    if(z==-685&&(h<15||h>112))continue;
                    for(int k=0;k<3;k++){
                        Color c=k==1?chalkS:k==2?(j%3==0?H("DAAC98"):cream):H("8F8576");
                        Face(Edge(h,k),Edge(h+1,k),Edge(h+1,k+1),Edge(h,k+1),c);
                    }
                }
            }
            // The collar carries the heads of the climbing bolts.
            var collar=At(.32f);
            for(int j=0;j<32;j++){
                float a=j*PI/16;var u=P(Cos(a),0,Sin(a));var c=collar+u*(rad*.746f)+Y*6;
                Drum(c-u*3,c+u*2.41f,2.9f,2.11f,ochre,7);
            }
            HousePart("Grown pier "+(++serial));
        }
    }
 }
}
