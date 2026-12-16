using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    // The outer roof rolls to a low gutter. The western ridge follows the water,
    // the eastern one is sprung well back from it, over the centre aisle.
    static Vector3 LcWing(int s,float d,float z){
        float u=(d-8)/26, b=Clamp01((z-204)/116);
        float crest=s<0 ? 34.4f-21.8f*u+3.7f*Sin(PI*u)-1.25f*Sin(2*PI*u)
                        : 22.7f-10.1f*u+9.55f*Sin(PI*u);
        float bay=Clamp((z-204)/14,0,8);
        float scallop=Sin(PI*(bay-Floor(bay)));
        float tip=Pow(u,6)*scallop;
        float lift=(1-u)*(s<0?-2.32f:1.29f)*Sin(PI*b)+.52f*Sin(3*PI*b+u*2);
        return P(9+s*(d+.82f*tip),crest+lift+.73f*scallop-.49f*tip,z);
    }
    static readonly Color lcEnamel=H("427455"),lcEdge=H("92AA71"),lcPatina=H("254C42"),
        lcGilt=H("E8B75B"),lcOchre=H("A16B32");

    // One loft, two surfaces, shared lead lines. Bow each seam between
    // transverse ribs, then open a pair of long clear lancets in each lobe.
    void LcPleat(int s,int bay,int mode,bool far){
        int count=bay==8?1:4, steps=far?12:24;
        float length=bay==8?4:14;
        for(int lobe=0;lobe<count;lobe++){
            Vector3 At(float u,float v){
                float t=(lobe+v)/count;
                float warp=(.055f*Sin(PI*u)*Sin(2*PI*t)+.047f*Sin(2*PI*u)*Sin(PI*t));
                float z=204+14*bay+length*(t+warp);
                float d=8+26*u;
                return LcWing(s,d,z)+Y*(.175f*Sin(PI*v));
            }
            float Edge(float u,int line){
                if(line==0||line==3)return line/3f;
                float eye=.031f+.156f*Abs(Sin(2*PI*u));
                return .5f+(line==1?-eye:eye)+.081f*Sin(4*PI*u);
            }
            if(mode==2){
                // A raised keel in each flute, two gilt came strips flanking the clear pane.
                int n=far?steps/2:steps;
                for(int line=0;line<=3;line++){
                    if(line==3&&lobe!=count-1)continue;
                    if(line==0&&lobe==0)continue;
                    if(line==3&&bay!=8)continue;
                    bool lead=line==1||line==2;
                    if(far&&lead)continue;
                    float half=lead?.046f:.098f;
                    Vector3 Rib(float u)=>At(u,Edge(u,line));
                    for(int k=0;k<n;k++){
                        var a=Rib((float)k/n);var b=Rib((k+1f)/n);
                        var off=Z*half;
                        var lift=Y*(lead?.054f:.119f);
                        Face(a-off,a+lift,b+lift,b-off,lead?lcGilt:lcEdge);
                        Face(a+lift,a+off,b+off,b+lift,lead?lcOchre:lcEnamel);
                        if(!lead)Face(a-off,a+off,b+off,b-off,lcPatina);
                    }
                }
                continue;
            }
            for(int lane=0;lane<3;lane++){
                if((lane==1)!=(mode==1))continue;
                int rings=far?1:2;
                int first=verts.Count;
                for(int i=0;i<=steps;i++)for(int j=0;j<=rings;j++){
                    float u=(float)i/steps;
                    float v=Lerp(Edge(u,lane),Edge(u,lane+1),(float)j/rings);
                    var p=At(u,v);
                    var normal=Vector3.Cross(At(u,v+.001f)-At(u,v-.001f),
                        At(u+.001f,v)-At(u-.001f,v)).normalized*s;
                    float phase=.52f+.34f*Cos(PI*(lobe+bay)+u*5)+.1f*Sin(v*PI);
                    verts.Add(p);normals.Add(normal);
                    colors.Add(new Color(.942f+.055f*Sin(PI*v),.85f,phase,1));
                    if(mode==0)shellLines.Add(new Vector2(5.3f*u+.64f*Sin(PI*v)+.26f*Sin(9*u+v),1.32f));
                }
                for(int i=0;i<steps;i++)for(int j=0;j<rings;j++){
                    int a=first+i*(rings+1)+j,b=a+1,c=b+rings+1,d=c-1;
                    indices.Add(a);indices.Add(s>0?b:d);indices.Add(c);
                    indices.Add(a);indices.Add(c);indices.Add(s>0?d:b);
                }
            }
        }
    }

    // Cast fillets have a raised arris. The light webs are straps in the
    // plane of the truss, seen against the sky from either bank.
    void LcFillet(Func<float,Vector3> at,int n,Vector3 normal,float half,Color hue,bool heavy=false){
        Vector3 a=at(0),r=Vector3.Cross(normal,at(1f/n)-a).normalized*half;
        for(int i=1;i<=n;i++){
            var b=at((float)i/n);
            var q=Vector3.Cross(normal,at(Min(1,(i+1f)/n))-a).normalized*half;
            if(heavy){
                var depth=normal*half*.74f;
                Face(a-r,a+depth,b+depth,b-q,hue);
                Face(a+depth,a+r,b+q,b+depth,Shade(hue,1.35f));
                Face(a+r,a-depth,b-depth,b+q,hue);
                Face(a-depth,a-r,b-q,b-depth,Shade(hue,.69f));
            }else Face(a-r,a+r,b+q,b-q,hue);
            a=b;r=q;
        }
    }

    // A row of graduated pierced roundels between the load paths.
    // The large eyes at the haunches have six petals and a brass boss.
    void LcSpandrel(Func<float,Vector3> top,float left,float right,int eyes,bool far){
        var normal=Vector3.Cross(top(1)-top(0),Y).normalized;
        float Gap(float t)=>1.36f+(left-1.36f)*Pow(1-t,7)+(right-1.36f)*Pow(t,7);
        float Span(float t)=>.5f-.5f*Cos(PI*t);
        Vector3 Bow(float t)=>top(Span(t))-Y*Gap(t);
        LcFillet(Bow,far?10:24,normal,far?.22f:.186f,lcEnamel,true);
        if(far)return;
        LcFillet(t=>Bow(t)+Y*.236f,24,normal,.043f,lcGilt);
        for(int j=0;j<eyes;j++){
            float mid=(j+.5f)/eyes;
            bool huge=j==0||j==eyes-1;
            // Use the available depth at every point so the tracery follows the bow.
            Vector3 In(float x,float y){
                float h=Clamp01(mid+x*.5f/eyes);
                float t=Lerp(h,Acos(1-2*h)/PI,.63f);
                return top(Span(t))-Y*Lerp(.201f,Gap(t)-.196f,.5f+.5f*y);
            }
            Vector3 Circle(float t)=>In(Cos(2*PI*t),Sin(2*PI*t));
            LcFillet(Circle,huge?20:10,normal,huge?.098f:.064f,lcEnamel);
            if(huge){
                LcFillet(t=>{
                    float a=2*PI*t,r=.699f+.301f*Cos(a*6);
                    return In(r*Cos(a),r*Sin(a));
                },36,normal,.055f,lcEdge);
                for(int h=0;h<6;h++){
                    float a=h*PI/3;
                    LcFillet(t=>In(t*Cos(a),t*Sin(a)),3,normal,.049f,lcEnamel);
                }
                var c=In(0,0);
                Drum(c-normal*.119f,c+normal*.119f,.179f,.179f,lcGilt,8);
            }else{
                var c=In(0,0);
                var rad=Vector3.Cross(Y,normal)*.12f;
                Face(c+Y*.22f,c+rad,c-Y*.22f,c-rad,lcGilt);
                LcFillet(t=>In(t*2-1,0),2,normal,.031f,lcEdge);
            }
        }
    }

    void LcStandard(int s,float d,float z,float rise,bool far){
        var head=LcWing(s,d,z);
        Vector3 Axis(float y)=>P(head.x,y,z);
        float spring=head.y-rise;
        if(far){
            Drum(Axis(1.95f),head,.413f,.304f,lcPatina,6);
            Drum(Axis(spring-.52f),Axis(spring+.26f),.29f,.694f,lcEnamel,6);
            return;
        }
        // Splayed cast foot, alternating flutes and a pair of turned brass collars.
        float last=1.95f,r=.57f;
        void Course(float at,float radius,Color tint){
            Drum(Axis(last),Axis(at),r,radius,tint,12,false);
            last=at;r=radius;
        }
        Course(2.19f,.57f,lcPatina);Course(2.27f,.504f,lcOchre);
        Course(2.91f,.45f,lcEnamel);Course(2.97f,.48f,lcGilt);
        Course(3.03f,.48f,lcGilt);Course(3.23f,.352f,lcPatina);
        Course(spring-.93f,.272f,lcEnamel);
        Course(spring-.811f,.37f,lcGilt);Course(spring-.67f,.334f,lcOchre);
        Course(spring,.524f,lcEnamel);Course(spring+.12f,.54f,lcGilt);
        Course(spring+.34f,.277f,lcPatina);Course(head.y-.51f,.231f,lcEnamel);
        Course(head.y-.26f,.41f,lcGilt);Course(head.y,.35f,lcPatina);
        for(int j=0;j<8;j++){
            float a=PI*j/4;
            var q=X*Cos(a)+Z*Sin(a);
            var w=Vector3.Cross(Y,q);
            Drum(Axis(2.99f)+q*.411f,Axis(spring-.84f)+q*.281f,.063f,.039f,lcPatina,5,false);
            var tip=Axis(spring+.36f)+q*.627f;
            var wide=Axis(spring-.11f)+q*.549f;
            var heel=Axis(spring-1.16f)+q*.284f;
            Face(heel,wide-w*.16f,tip,wide+q*.112f,lcEdge);
            Face(heel,wide+q*.112f,tip,wide+w*.16f,lcEnamel);
            Drum(Axis(2.56f)+q*.41f,Axis(2.56f)+q*.524f,.082f,.052f,lcGilt,6);
        }
        // Finials only on the taller water-side parapet.
        if(d==10){
            Drum(head-Y*.08f,head+Y*.89f,.139f,.072f,lcGilt,8);
            Drum(head+Y*.89f,head+Y*1.22f,.078f,.221f,lcOchre,8);
            Drum(head+Y*1.22f,head+Y*1.95f,.221f,.018f,lcGilt,8);
        }
    }

    void LcIronwork(int s,int j,bool far){
        float z=204+j*14,len=j==8?4:14;
        float rise=s<0?13.12f:9.44f;
        const float foot=5.61f;
        foreach(int d in new[]{10,32}){
            float drop=d==10?rise:foot;
            LcStandard(s,d,z,drop,far);
            Vector3 Along(float t)=>LcWing(s,d,z+len*t);
            LcFillet(Along,far?4:12,X,.242f,lcEnamel,true);
            if(j<8)LcSpandrel(Along,drop,drop,5,far);
            else LcFillet(t=>Along(t)-Y*(1-t)*(1-t)*drop,far?4:10,X,.164f,lcEnamel,true);
        }
        foreach(int d in new[]{8,34}){
            Vector3 Rim(float t)=>LcWing(s,d,z+len*t);
            LcFillet(Rim,far?4:12,X,.192f,lcEnamel,true);
            if(!far)LcFillet(t=>Rim(t)+Y*.17f,12,X,.061f,lcGilt,true);
        }
        Vector3 Truss(float t)=>LcWing(s,10+22*t,z);
        LcSpandrel(Truss,rise,foot,7,far);
        Vector3 Rib(float t)=>LcWing(s,8+26*t,z);
        LcFillet(Rib,far?12:24,Z,.307f,lcEnamel,true);
        if(!far)LcFillet(t=>Rib(t)+Y*.275f,24,Z,.094f,lcGilt,true);
        if(j==8)LcFillet(t=>LcWing(s,8+26*t,320),far?12:24,Z,.206f,lcEnamel,true);
    }

    void LcHall(){
        var glass=AssetDatabase.LoadAssetAtPath<Material>(WorksDir+"/Port glass 0.mat");
        if(!glass||!shellCoat||!srCoat)throw new Exception("Exchange roof materials");
        foreach(int s in sides)for(int section=0;section<4;section++){
            string title="Lace "+(s<0?"Dawn":"Dusk")+" wing "+(section+1);
            int start=section*2,end=section==3?9:start+2;
            Mesh Make(int mode,bool far){
                string name=title+(mode==0?" nacre":mode==1?" lights":" foundry")+(far?" far":"");
                for(int j=start;j<end;j++){
                    LcPleat(s,j,mode,far);
                    if(mode==2){WetTag(13);LcIronwork(s,j,far);WetTag(1);}
                }
                var mesh=WorksMesh(name);
                if(mode==0){mesh.SetUVs(0,shellLines);shellLines.Clear();}
                if(mode==2){mesh.SetUVs(3,wetUv);wetUv.Clear();}
                EditorUtility.SetDirty(mesh);
                return mesh;
            }
            for(int mode=0;mode<3;mode++){
                var hi=Make(mode,false);var lo=Make(mode,true);
                var item=Mount(root,hi,mode==0?shellCoat:mode==1?glass:srCoat,Vector3.zero,mode<2);
                if(mode==1)item.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
                if(mode==2){
                    // Keep struts and pierced trim out of the collision mesh.
                    for(int j=start;j<end;j++)foreach(int d in new[]{10,32}){
                        var p=LcWing(s,d,204+j*14);
                        var c=item.AddComponent<CapsuleCollider>();
                        c.radius=.394f;c.height=p.y-1.56f;c.center=p-Y*(c.height*.5f);
                        var baseCap=item.AddComponent<CapsuleCollider>();
                        baseCap.radius=.542f;baseCap.height=2.13f;baseCap.center=P(p.x,2.14f,p.z);
                    }
                }
                var group=AddDistant(item.GetComponent<MeshFilter>(),lo);
                // The clear and opaque edges share a loft. Swap all three meshes
                // at the same distance so reduced and full seams never meet.
                float extent=section==3?32:28;
                group.localReferencePoint=P(9+s*21,18,204+14*start+extent*.5f);
                group.size=extent;
                var tiers=group.GetLODs();
                tiers[0].screenRelativeTransitionHeight=group.size/195f;
                group.SetLODs(tiers);
            }
        }
    }
 }
}
