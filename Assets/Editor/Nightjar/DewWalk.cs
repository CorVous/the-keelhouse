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
    Material dewSkin;
    bool farDw;
    static readonly Color enamelDw=H("165256"),rimDw=H("D78749"),darkDw=H("293B3C"),potDw=H("BE5F37"),honeyDw=H("FFD988");
    void PartDw(string label,bool solid=false){
        if(verts.Count==0)throw new Exception(label);
        WetTag(0);
        string id="Dew "+label;
        var m=WorksMesh(farDw?"Dew far "+label:id);
        m.SetUVs(3,wetUv);wetUv.Clear();EditorUtility.SetDirty(m);
        if(!farDw)Mount(root,m,dewSkin,Vector3.zero,solid);
        else{
            var f=root.Find(id).GetComponent<MeshFilter>();
            if(ReachCount(f.sharedMesh)<=ReachCount(m))throw new Exception("Detail "+label);
            var group=AddDistant(f,m);
            var l=group.GetLODs();
            l[0].screenRelativeTransitionHeight=Clamp(group.size/(2.42f*(65+.58f*group.size)),.048f,.49f);
            group.SetLODs(l);
        }
    }
    void PairDw(Action draw){draw();farDw=true;draw();farDw=false;}
    static Vector3 FirmDw(float t,float z,float y)=>P(bellowsDw.a.x+t,y,bellowsDw.a.z+z);
    static Vector3 poolDw=>FirmDw(182,26,58);
    static Vector3 nookDw=>FirmDw(182,-13,56.8f);
    static Vector3 nurseryDw=>FirmDw(308,-19,81.4f);
    static Vector3 loftDw=>FirmDw(441,21,101.6f);
    readonly List<(Vector3 a,Vector3 b)> railsDw=new List<(Vector3,Vector3)>();
    readonly List<(Vector3 a,Vector3 d,int k)> stripsDw=new List<(Vector3,Vector3,int)>();
    void PostDw(Vector3 a,bool bright){
        Bar(a-Y*.121f,a+Y*1.135f,.068f,enamelDw,8);
        Bar(a-Y*.06f,a+Y*.113f,.102f,bronze,8);
        Drum(a+Y*1.11f,a+Y*1.197f,.104f,.038f,rimDw,9);
        if(bright){
            Bar(a+Y*1.179f,a+Y*1.346f,.039f,bronze);
            WetTag(1);
            Lantern(a+Y*1.493f,false);WetTag(6);
        }
    }
    void RailingDw(Vector3 a,Vector3 b,bool light=false){
        PostDw(a,light);
        Beam(a+Y*1.042f,b+Y*1.042f,.087f,.093f,wood);
        Beam(a+Y*.846f,b+Y*.846f,.037f,.038f,bronze);
        Beam(a+Y*.193f,b+Y*.193f,.058f,.063f,rimDw);
        Beam(a-Y*.233f,b-Y*.233f,.18f,.561f,enamelDw);
        WetTag(1);
        railsDw.Add((a,b));
    }
    void TrellisDw(string label){
        // Woven inset panels carry a local coordinate frame along the slope.
        foreach(var (a,b) in railsDw){
            float w=(b-a).magnitude;
            int i=verts.Count;
            Face(a+Y*.192f,b+Y*.192f,b+Y*.857f,a+Y*.857f,bronze);
            if(verts.Count==i)continue;
            foreach(var v in new[]{Vector2.zero,new Vector2(w,0),new Vector2(w,.665f),new Vector2(0,.665f)})
                wetUv.Add(new Vector4(v.x,v.y,0,3));
        }
        railsDw.Clear();PartDw(label+" woven rails");
    }
    // The feeder's incline continues across the first boards, then levels across their width.
    void RampDw(string id,Vector3[] keys,bool make,bool fromDeck=false,bool toDeck=false,float width=3.3f){
        var path=Curve(keys);routes.Add((id,path));if(!make)return;
        var side=new Vector3[path.Length];
        for(int k=0;k<path.Length;k++){
            var f=path[Min(k+1,path.Length-1)]-path[Max(0,k-1)];
            if((fromDeck&&k==0)||(toDeck&&k==path.Length-1))f=Z*Sign(f.z);
            side[k]=Vector3.Cross(Y,f).normalized*(width*.5f);
            float slope=fromDeck?Clamp01(1-Abs(path[k].z-path[0].z)/5):toDeck?Clamp01(1-Abs(path[k].z-path.Last().z)/5):0;
            side[k].y=side[k].x*slope*(bellowsDw.b.y-bellowsDw.a.y)/bellowsDw.length;
            if(k%3==2)stripsDw.Add((path[k],side[k].normalized,k));
        }
        for(int k=0;k<path.Length-1;k++){
            var p=path[k];var q=path[k+1];var a=side[k];var b=side[k+1];
            Face(p-a,q-b,q+b,p+a,darkDw);
            Face(p+a-Y*.375f,q+b-Y*.375f,q-b-Y*.375f,p-a-Y*.375f,darkDw);
            foreach(int s in sides){
                var left=p+a*s;var right=q+b*s;
                if((fromDeck&&k==0)||(toDeck&&k==path.Length-2)){
                    var post=(fromDeck?left:right);
                    Beam(post-Y*.026f,post+Y*1.29f,.14f,.14f,enamelDw);
                    Bar(post+Y*1.19f,post+Y*1.32f,.139f,bronze);
                }
                RailingDw(left,right,k%6==2&&s==(k%12==2?1:-1));
                if(k+2==path.Length)PostDw(right,false);
            }
            if(k%2==0)Beam(p-a*1.12f-Y*.48f,p+a*1.12f-Y*.48f,.21f,.298f,gun);
        }
        WetTag(1);PartDw(id+" girders",true);
        for(int k=0;k<path.Length-1;k++){
            var p=path[k];var q=path[k+1];var a=side[k];var b=side[k+1];
            int n=CeilToInt(Vector3.Distance(p,q)/.264f);
            for(int j=0;j<n;j++){
                float l=j/(float)n,r=(j+.974f)/n;
                var u=Vector3.Lerp(p,q,l)+.026f*Y;var v=Vector3.Lerp(p,q,r)+.026f*Y;
                var e=Vector3.Lerp(a,b,l);var f=Vector3.Lerp(a,b,r);
                WetBoard(u-e,u+e,v+f,v-f,Shade(H("B57D50"),.93f+.142f*Sin(16.34f*k+j*8.2f)));
            }
        }
        PartDw(id+" oak");TrellisDw(id);
    }
    void PadDw(string name,Vector3 o,float w,float d,bool ends,bool throat=false){
        Block(o-Y*.26f,2*w,.52f,2*d,gun);
        foreach(int s in sides){
            void Run(Vector3 axis,Vector3 up,float a,float b,bool gate){
                int n=CeilToInt(a/2.34f);
                foreach(int t in sides){
                    var start=o+up*s*b+axis*t*(gate?1.69f:0);
                    var end=o+up*s*b+axis*t*a;
                    for(int j=0;j<n;j++)RailingDw(Vector3.Lerp(start,end,j/(float)n),Vector3.Lerp(start,end,(j+1f)/n),j==n-1&&t==s);
                    PostDw(end,false);
                }
            }
            Run(Z,X,d,w,ends);Run(X,Z,w,d,throat?s<0:!ends&&s>0);
        }
        for(int j=-2;j<=2;j++){
            var c=o+X*(w*.47f*j)-Y*.661f;
            Beam(c-Z*d,c+Z*d,.21f,.401f,enamelDw);
        }
        WetTag(1);PartDw(name,true);TrellisDw(name);
        int m=CeilToInt(2*d/.258f);
        for(int j=0;j<m;j++){
            var a=o+Z*(d*(2f*j/m-1))+Y*.027f;
            var b=a+Z*(1.96f*d/m);
            for(int t=-1;t<1;t++){
                var u=X*(w*t);var v=X*(w*(t+1)-.006f);
                WetBoard(a+u,a+v,b+v,b+u,Shade(plank,.92f+.144f*Cos(2.92f*j+t*6)));
            }
        }
        PartDw(name+" oak");
    }
    void PathsDw(bool make){
        var a=poolDw;var b=nookDw;var c=nurseryDw;var d=loftDw;
        Vector3 G(float t,float z,float y)=>FirmDw(t,z,y);
        Vector3 Gate(float t,int s)=>Dew(t,s*1.82f);
        if(make){
            PadDw("The wash",a,7,4,true,true);PadDw("Below the bellows",b,4,3.5f,false);
            PadDw("Fern nursery",c,9,5,true);PadDw("Drying balcony",d,7,4.5f,true);
        }
        RampDw("To the wash",new[]{Gate(140,1),Dew(140,6),G(141,13,61.7f),G(147,20,60.2f),G(158,23,58.7f),G(168,26,58),a-X*6.94f},make,true);
        RampDw("Return to the wind",new[]{a+X*6.94f,G(195,26,58.28f),G(206,29,60.97f),G(219,27,64.8f),G(226,20,67.57f),G(235,16,70.41f),G(238,10,72.49f),Dew(238,5),Gate(238,1)},make,false,true);
        RampDw("Under the garden",new[]{a-Z*3.94f,G(182,16,58),G(184,8,57.46f),G(183.5f,-2,56.8f),G(182,-6,56.8f),b+Z*3.46f},make,false,false,2.82f);
        RampDw("Receiving pots",new[]{Gate(280,-1),Dew(280,-6),G(282,-13,79.05f),G(288,-17,80.21f),G(294,-19,81.4f),c-X*8.94f},make,true);
        RampDw("Sending pots",new[]{c+X*8.94f,G(323,-19,81.4f),G(332,-16,82.96f),G(336,-10,84.56f),Dew(336,-6),Gate(336,-1)},make,false,true);
        RampDw("Up to the loft",new[]{Gate(420,1),Dew(420,5),G(421,12,96.94f),G(426,19,99.78f),G(431,21,101.45f),d-X*6.94f},make,true);
        RampDw("Last flight",new[]{d+X*6.94f,G(452,21,101.59f),G(459,18,101.15f),G(462,10,100.18f),Dew(462,5),Gate(462,1)},make,false,true);
        if(make){
            // Cover the exposed edge of the inclined wind deck with a graded sill.
            foreach(int t in new[]{140,238,280,336,420,462}){
                int s=t>=280&&t<=336?-1:1;
                Vector3 End(int side,float z,float h)=>Dew(t+side*1.58f,s*z,h);
                var keys=new[]{(1.18f,.003f),(1.77f,.078f),(2.61f,.078f),(3.37f,.009f)};
                for(int i=1;i<keys.Length;i++){
                    var (u,h)=keys[i-1];var (v,j)=keys[i];
                    var cornerA=End(-s,u,h);var cornerB=End(-s,v,j);var cornerC=End(s,v,j);var cornerD=End(s,u,h);
                    Face(cornerA,cornerB,cornerC,cornerD,i==2?bronze:rimDw);
                    Face(cornerB,cornerA,cornerA-Y*.094f,cornerB-Y*.094f,gun);
                    Face(cornerD,cornerC,cornerC-Y*.094f,cornerD-Y*.094f,gun);
                }
            }
            WetTag(1);PartDw("Copper sills",true);
        }
        if(!make){
            WalkDw(this);
            foreach(int s in sides){
                foreach(var (title,o,width) in new[]{("Wash",a,9f),("Nursery",c,11f),("Loft",d,9f)})
                    routes.Add((title+" aisle "+s,new[]{o-X*width,o,o+X*width,o+X*(width-4),o+P(2,0,s*1.16f),o+P(-2,0,s*1.16f),o-X*(width-4)}));
                routes.Add(("Lookout "+s,new[]{a+Z*2,a-Z*4.44f,G(182,16,58),G(184,8,57.46f),G(183.5f,-2,56.8f),G(182,-6,56.8f),b,b+X*s*2}));
            }
            foreach(int t in new[]{140,238,280,336,420,462}){
                int s=t>=280&&t<=336?-1:1;
                routes.Add(("Gate "+t,new[]{Dew(t),Dew(t,s*4.1f)}));
                foreach(int edge in sides)routes.Add(("Shoulder "+t+" "+edge,new[]{Dew(t+edge*.882f),Dew(t+edge*.882f,1.91f*s),Dew(t+edge*.84f,4.06f*s)}));
            }
        }
    }
 }
}
