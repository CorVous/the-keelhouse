using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    static readonly Color fleStem=H("67412C"),fleMilk=H("D8D7B7"),fleAmber=H("F6AB28"),fleCopper=H("AF6237"),fleMast=H("B83F20"),flePipe=H("38A39E"),fleRust=H("873B28"),fleSoil=H("715030"),fleDark=H("344349"),flePale=H("ECD6A5");
    static float FleNoise(int i,int n){
        unchecked{
            uint w=(uint)(i*2654435761L+n*941399L+371459);
            w=(w^(w>>15))*0x2c1b3c6dU;w=(w^(w>>12))*0x297a2d39U;
            return ((w^(w>>15))&0xFFFFFF)/16777216f;
        }
    }
    static Vector3 FleRay(float a)=>X*Cos(a)+Z*Sin(a);
    Mesh FleMesh(string label){
        ByTag(2);var m=WorksMesh("Fleece "+label);
        m.SetUVs(0,byUv);byUv.Clear();EditorUtility.SetDirty(m);return m;
    }
    GameObject FlePair(string name,Action<bool> draw,bool solid,float range=115){
        draw(false);var hi=FleMesh(name);
        draw(true);var lo=FleMesh(name+" far");
        if(ReachCount(lo)>=ReachCount(hi)||ReachCount(lo)<1)throw new Exception(name+" detail levels");
        var go=Mount(root,hi,byCoat,Vector3.zero,solid);
        var g=AddDistant(go.GetComponent<MeshFilter>(),lo);g.RecalculateBounds();
        var levels=g.GetLODs();levels[0].screenRelativeTransitionHeight=Min(.82f,g.size/(1.7f*(range+hi.bounds.extents.magnitude)));
        g.SetLODs(levels);return go;
    }
    static Material FleMaterial(){
        var shader=Shader.Find("Nightjar/Fleece");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Fleece shader");
        string path=FleDir+"/Wet copper.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        mat.shader=shader;var src=AssetDatabase.LoadAssetAtPath<Material>(ByDir+"/Chart brass.mat");
        foreach(var id in new[]{"_MainTex","_Bronze","_Stone","_Salt"})mat.SetTexture(id,src.GetTexture(id));
        EditorUtility.SetDirty(mat);return mat;
    }


    const float FleHalf=144,FleWidth=3.06f;
    static readonly float[] fleAt={6,29,53,77,99,119,139};
    static readonly float[] fleHeights={51,76,63,91,60,78,54};
    static readonly int[] fleGaps={0,18,36,66,90,108,126,144};
    static Vector3 FleIn(float t){
        float a=t*PI/FleHalf;
        return P(Sin(a)*138,0,Cos(a)*264).normalized;
    }
    static Vector3 FleBed(float t,float side=0,float lift=0){
        float a=t*PI/FleHalf;
        float dx=264*Sin(a);
        var p=P(414-dx,0,1242-138*Cos(a));
        float h=FleRoad(p.z,-10).y-4.1f-.066f*dx;
        // A level crossway and a small fall into the southern tank.
        p.y=Lerp(h,927.3f,1-SmoothStep(0,1,InverseLerp(6,21,Abs(t-36))));
        return p+FleIn(t)*side+Y*lift;
    }
    static Vector3 FleBase(int j)=>FleBed(fleAt[j],0,.54f);
    static Vector3 FleVat=>FleBed(34);
    static float FleEdge(int lane)=>lane==0?-19:24;
    static bool FleGap(float t)=>fleGaps.Any(k=>Abs(t-k)<1.04f);
    static float FlePort(int side)=>FleBed(side*144,-19).z;
    static Vector3 FleTongue(int side,float u,float lateral=0,float h=0){
        var a=FleBed(side*144,-19);
        float z=a.z+lateral;var road=FleRoad(z,-8.52f);
        var q=Vector3.Lerp(P(a.x,a.y,z),road,u);
        q.y=Lerp(a.y,road.y,InverseLerp(.03f,side==1?.887f:.93f,u));
        return q+Y*h;
    }
    void FleFloor(string title){
        var deck=Mount(root,FleMesh(title),byCoat,Vector3.zero,true);
        deck.GetComponent<MeshRenderer>().enabled=false;
    }
    // The root mat and the two walks share edges. This maintains full collision across the garden.
    void FleTreads(int start,int end){
        for(int t=start;t<end;t++){
            foreach(var dx in new[]{-22.14f,-16,20.99f}){
                float step=dx< -20?-16:dx<0?20.99f:27.14f;
                Face(FleBed(t,dx),FleBed(t+1,dx),FleBed(t+1,step),FleBed(t,step),fleSoil);
            }
        }
        // Reverse winding on any inward-facing top triangles before cooking the walk mesh.
        FleUp();FleFloor("Tray support "+start);
    }
    void FleUp(){
        for(int i=0;i<indices.Count;i+=3){
            var a=verts[indices[i]];var b=verts[indices[i+1]];var c=verts[indices[i+2]];
            if(Vector3.Cross(b-a,c-a).y>=0)continue;
            int temp=indices[i+1];indices[i+1]=indices[i+2];indices[i+2]=temp;
        }
    }
    void FleBoard(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float warmth){
        ByTag(2);
        Face(a,b,c,d,Shade(wsPlank,warmth));
        ByTag(1,a,(d-a).normalized,(b-a).normalized);
    }
    void FleRail(Vector3 a,Vector3 b,bool far,bool last=false){
        Beam(a+Y*1.09f,b+Y*1.09f,far?.133f:.081f,.092f,fleCopper);
        Beam(a+Y*.46f,b+Y*.46f,.055f,.046f,fleDark);
        if(!far)Bar(a+Y*.758f,b+Y*.758f,.021f,fleRust,4);
        void Post(Vector3 p){
            Bar(p-Y*.21f,p+Y*1.16f,.073f,fleDark,far?4:7);
            if(!far){
                Bar(p,p+Y*.155f,.124f,bronze,8);
                Bar(p+Y*1.024f,p+Y*1.169f,.104f,wsGold,8);
            }
        }
        Post(a);if(last)Post(b);
    }
    void FleWalk(int start,int end,bool far){
        int last=end-1;
        for(int t=start;t<end;t++){
            foreach(int lane in new[]{0,1}){
                float x=FleEdge(lane);int sign=lane==0?-1:1;
                Vector3 V(float k,float w,float h=.046f)=>FleBed(k,x+w*sign,h);
                float len=Vector3.Distance(V(t,0),V(t+1,0));
                int count=far?1:CeilToInt(len/.348f);
                for(int i=0;i<count;i++){
                    float a=t+i/(float)count,b=t+(i+1f)/count;
                    FleBoard(V(a,-FleWidth),V(b,-FleWidth),V(b,FleWidth),V(a,FleWidth),.81f+.21f*FleNoise(t*100+i,23));
                    if(!far)Beam(V(a,-3,.037f),V(a,3,.037f),.011f,.021f,byDark);
                }
                var p=V(t,3,-.27f);var q=V(t+1,3,-.27f);
                Beam(p,q,.28f,.72f,fleCopper);
                if(!far)Beam(p+Y*.306f,q+Y*.306f,.32f,.08f,wsGold);
                int posts=far?1:CeilToInt(len/2.03f);
                for(int i=0;i<posts;i++)FleRail(V(t+i/(float)posts,2.911f),V(t+(i+1f)/posts,2.911f),far,t==143&&i==posts-1);
                var c=V(t,-3);var d=V(t+1,-3);
                if(!FleGap(t+.5f)){
                    Beam(c+Y*.257f,d+Y*.257f,.173f,.63f,fleCopper);
                    if(!far){
                        Beam(c+Y*.558f,d+Y*.558f,.201f,.058f,bronze);
                        for(int i=0;i<posts;i++){
                            var v=Vector3.Lerp(c,d,i/(float)posts)-FleIn(t)*sign*.106f;
                            Bar(v+Y*.164f,v+Y*.377f,.079f,fleDark,6);
                        }
                    }
                }
            }
            var l=FleBed(t,-16,.031f);var r=FleBed(t,21,.031f);
            var ln=FleBed(t+1,-16,.031f);var rn=FleBed(t+1,21,.031f);
            if(FleGap(t+.5f)){
                int m=far?1:10;
                for(int i=0;i<m;i++)FleBoard(Vector3.Lerp(l,r,i/(float)m),Vector3.Lerp(l,r,(i+1f)/m),Vector3.Lerp(ln,rn,(i+1f)/m),Vector3.Lerp(ln,rn,i/(float)m),.99f);
            }else{
                ByTag(2);
                Face(l,ln,rn,r,H("79603B"));ByTag(4);
            }
            foreach(float x in new[]{-21.97f,27}){
                float inward=x<0?2.2f:-2.2f;
                var p=FleBed(t,x,-.42f);var q=FleBed(t+1,x,-.42f);
                var b=FleBed(t,x+inward,-4.12f);var c=FleBed(t+1,x+inward,-4.12f);
                ByTag(2);Face(p,q,c,b,wsPlank);ByTag(1,p,(q-p).normalized,(b-p).normalized);
                Beam(b,c,.67f,.56f,fleRust);
                Beam(p,b,.34f,.55f,fleCopper);
                if(!far)for(int j=0;j<4;j++){
                    var v=Vector3.Lerp(p,b,j*.25f);
                    Bar(v,v-FleIn(t)*Sign(x)*.384f,.132f,bronze,7);
                }
            }
            Face(FleBed(t,-19.77f,-4.12f),FleBed(t+1,-19.77f,-4.12f),FleBed(t+1,24.8f,-4.12f),FleBed(t,24.8f,-4.12f),fleDark);
            Beam(FleBed(t,-20,-4.25f),FleBed(t,25,-4.25f),.53f,.57f,fleDark);
        }
    }

    void FleBridge(int side,bool far){
        int end=side*144;
        Vector3 V(float t,float w,float y=0)=>FleTongue(side,t,w,y);
        int n=far?10:100;
        for(int i=0;i<n;i++){
            float a=i/(float)n,b=(i+1f)/n;
            FleBoard(V(a,-3,.057f),V(b,-3,.057f),V(b,3,.057f),V(a,3,.057f),.85f+.13f*FleNoise(i,side));
        }
        foreach(int sign in sides){
            for(int i=0;i<15;i++){
                float a=i/16f,b=(i+1f)/16;
                var p=V(a,2.908f*sign);var q=V(b,2.908f*sign);
                if(i<14)FleRail(p,q,far,i==13);
                Beam(p-Y*.351f,q-Y*.351f,.306f,.697f,fleRust);
                if(!far)Beam(p-Y*.258f,V(a,-sign*2.908f,-.258f),.265f,.36f,fleDark);
            }
            for(int i=0;i<4;i++){
                var p=V(i*.25f,sign*2.41f,-.51f);var q=V((i+1)*.25f,sign*2.41f,-.51f);
                var m=V((i+.5f)*.25f,sign*2.41f,-3.47f);
                Beam(p,m,.41f,.41f,fleMast);Beam(m,q,.41f,.41f,fleMast);
                Beam(p-Y*2.96f,q-Y*2.96f,.47f,.47f,fleDark);
            }
        }
        // A continuous cap across the exposed tray end, open only into the road bridge.
        for(int i=0;i<18;i++){
            var p=FleBed(end,Lerp(-16,27,i/18f));var q=FleBed(end,Lerp(-16,27,(i+1)/18f));
            FleRail(p,q,far,i==17);
        }
        Face(FleBed(end,-22),FleBed(end,27),FleBed(end,24.8f,-4.15f),FleBed(end,-19.77f,-4.15f),fleDark);
    }
    void FleBridges(){
        for(int side=0;side<2;side++){
            Vector3 V(float t,float w)=>FleTongue(side,t,w);
            for(int j=0;j<32;j++){
                float a=j/32f,b=(j+1f)/32;
                Face(V(a,-3),V(a,3),V(b,3),V(b,-3),fleDark);
            }
            FleUp();FleFloor("Ramp "+side);
            FlePair("Entry "+side,f=>FleBridge(side,f),true,94);
        }
    }
    static List<string> fleFeet;
    static Vector3 FleToe(Vector3 p,bool log){
        var hits=Physics.RaycastAll(p-Y*2,-Y,174,~0,QueryTriggerInteraction.Ignore);
        var ray=hits.Where(h=>h.collider.name.Contains("Daylight vault")||h.collider.name.StartsWith("Keel Oculus")).OrderBy(h=>h.distance).FirstOrDefault();
        if(log)fleFeet.Add($"{p:F2}\t"+(ray.collider?$"{ray.point:F2}\t{ray.collider.name}":"NO ROOF"));
        return ray.collider?ray.point-Y*1.18f:p-Y*5;
    }
    void FleBents(int start,int end,bool far){
        for(int i=start;i<end;i+=6){
            var a=FleBed(i,0,-5.36f);var b=FleBed(i+6,0,-5.36f);
            foreach(int sign in sides){
                float dx=sign*15;
                var c=FleBed(i,dx,-5.36f);var d=FleBed(i+6,dx,-5.36f);
                Beam(c,d,2.08f,1.85f,fleDark);
                Beam(c,d-Y*4.83f,.87f,.91f,fleMast);
                Beam(c-Y*4.83f,d,.87f,.91f,fleMast);
                Beam(c-Y*4.83f,d-Y*4.83f,1.41f,1.36f,fleDark);
                if(i%12!=0&&i!=138)continue;
                var foot=FleToe(c,!far);
                Drum(foot,c,2.48f,1.48f,fleDark,far?6:12);
                Bar(foot,foot+Y*2.16f,3.35f,bronze,far?6:10);
                if(!far){
                    for(int m=1;m<4;m++){
                        var v=Vector3.Lerp(foot,c,m*.25f);
                        Bar(v-Y*.327f,v+Y*.327f,2.81f-.23f*m,fleRust,10);
                    }
                }
                Beam(foot+Y*1.45f,FleBed(i,0,-6.43f),1.12f,1.32f,wsRust);
                Beam(c+Y*.052f,FleBed(i,sign*21,-4.23f),1.25f,1.45f,fleCopper);
            }
            Beam(FleBed(i,-18,-5.36f),FleBed(i,22,-5.36f),1.81f,2.13f,fleDark);
        }
    }
    void FleWater(bool far){
        var tank=FleVat;
        var a=FleHem(1)-Y*.62f;
        var b=tank+Y*6.54f;
        var x=Vector3.Cross(Y,b-a).normalized;
        Beam(a,b,.931f,.311f,bronze);
        foreach(int sign in sides)Beam(a+x*sign*.46f,b+x*sign*.46f,.127f,.724f,flePipe);
        Beam(a+Y*.209f,b+Y*.209f,.81f,.092f,bhSea);
        Bar(b,b-Y*2.42f,.463f,flePipe,far?7:16);
        Bar(b+Y*.31f,b-Y*.41f,.726f,fleCopper,far?7:16);
        Bar(b-Y*1.74f,b-Y*2.03f,.524f,bronze,far?7:16);
        var leg=Vector3.Lerp(a,b,.48f);
        Bar(leg,P(leg.x,tank.y-.5f,leg.z),.229f,fleDark,far?6:12);
        // The overflow passes the tray wall and follows the nearest bent into the hull.
        var p=tank-X*3.13f+Y*.81f;
        var r=FleBed(36,-15,-5.67f);
        var q=new Vector3(p.x,r.y,p.z);
        Bar(p-X*.6f,p+X*.4f,.291f,glaze,far?6:10);
        Bar(p,q,.286f,glaze,far?6:10);Bar(q,r,.286f,glaze,far?6:10);
        var v=r-FleIn(36)*2.72f;Bar(r,v,.366f,glaze,7);
        var w=FleToe(v,false);Bar(v,w,.366f,glaze,7);
        if(!far)for(int i=0;i<=6;i++){
            var u=Vector3.Lerp(a,b,i/6f);
            Beam(u-x*.61f-Y*.24f,u+x*.61f-Y*.24f,.116f,.21f,fleRust);
            var t=Vector3.Lerp(v,w,i/6f);Bar(t-Y*.14f,t+Y*.14f,.537f,fleCopper,8);
        }
    }

    // Folded plate cheeks around actual holes, with bronze lining inside each opening.
    void FleMast(int j,bool far){
        var across=FleIn(fleAt[j]);var along=Vector3.Cross(across,Y);var foot=FleBase(j);float h=fleHeights[j];
        Vector3 P0(float t,float off,float face){
            float u=t*t;
            return foot+Y*(h*t)+across*((.196f*(2*t-u)-.27f*u*u+off*(.125f-.095f*t))*h)+along*face*h*(.037f-.019f*t);
        }
        float[] split={0,.042f,.404f,.451f,.651f,.682f,.803f,.833f,.913f,.995f,1};
        for(int section=0;section<split.Length-1;section++){
            bool hole=(section==1||section==3||section==5||section==7);
            int n=hole?(far?6:14):2;
            float w=section==1?.661f:section==3?.576f:.472f;
            for(int k=0;k<n;k++){
                float T(int m)=>Lerp(split[section],split[section+1],hole?.5f-.5f*Cos(PI*m/n):m/(float)n);
                float W(int m)=>hole?w*Sin(PI*m/n):0;
                var a=T(k);var b=T(k+1);
                foreach(int s in sides){
                    var col=section==0?fleRust:fleMast;
                    Face(P0(a,s,-1),P0(a,s,1),P0(b,s,1),P0(b,s,-1),fleRust);
                    foreach(int f in sides){
                        Face(P0(a,s*W(k),f),P0(a,s,f),P0(b,s,f),P0(b,s*W(k+1),f),col);
                        if(!far&&hole){
                            var c=P0(a,s*W(k),f);var d=P0(b,s*W(k+1),f);
                            Bar(c,d,.0028f*h,fleCopper,5);
                        }
                    }
                    if(hole)Face(P0(a,s*W(k),-1),P0(a,s*W(k),1),P0(b,s*W(k+1),1),P0(b,s*W(k+1),-1),fleRust);
                }
            }
        }
        foreach(float t in new[]{0,1})Face(P0(t,-1,1),P0(t,1,1),P0(t,1,-1),P0(t,-1,-1),fleRust);
        var top=FleCrownPin(j);
        Bar(top-along*h*.044f,top+along*h*.044f,.028f*h,fleDark,far?7:16);
        foreach(int s in sides){
            Bar(top+along*s*h*.032f,top+along*s*h*.047f,.018f*h,wsGold,far?6:12);
            var seat=foot+along*(s*h*.14f);
            Bar(P0(.845f,0,s),seat,.177f,bhRod,far?4:7);
            Beam(foot,seat,1.78f,1.1f,fleDark);
            Beam(foot+across*(s*.122f*h),P0(.19f,s,0),1.76f,1.82f,fleRust);
            Bar(seat-Y*.723f,seat+Y*.82f,.88f,fleCopper,far?6:10);
            if(far)continue;
            var dir=(P0(.845f,0,s)-seat).normalized;
            Bar(seat+dir*1.1f,seat+dir*3.1f,.38f,bronze);
            foreach(float u in new[]{.029f,.419f,.669f,.82f,.946f}){
                var c=P0(u,-1,s);var d=P0(u,1,s);
                Beam(c,d,.23f,.38f,wsRust);
                for(int k=1;k<6;k++){var p=Vector3.Lerp(c,d,k/6f);Bar(p,p+along*.228f*s,.109f,bronze,6);}
            }
        }
        Bar(foot-Y*1.34f,foot+Y*.47f,h*.14f,fleDark,far?10:18);
        Bar(foot+Y*.46f,foot+Y*.93f,h*.142f,fleCopper,far?10:18);
    }
    static Vector3 FleCrownPin(int i)=>FleBase(i)+(Y*.984f-FleIn(fleAt[i])*.058f)*fleHeights[i];
    static Vector3 FleHem(int i)=>FleBase(i)+Y*13-FleIn(fleAt[i])*4.5f;
    static Vector3 FleCloth(int i,float a,float t){
        float span=Vector3.Distance(FleBase(i),FleBase(i+1));
        float v=4*a*(1-a);float w=4*t*(1-t);
        var basePoint=Vector3.Lerp(FleHem(i),FleHem(i+1),a);
        var peak=Vector3.Lerp(FleCrownPin(i),FleCrownPin(i+1),a);
        var p=Vector3.Lerp(basePoint,peak,t);
        p.y-=v*t*Min(20,span*.123f)+w*v*3.74f;
        p.x+=w*(1.4f+v*Min(14,span*.113f))+v*t*3.2f;
        return p;
    }
    void FleScreen(int j,bool far){
        int n=far?14:36,m=far?6:18;
        for(int x=0;x<n;x++)for(int y=0;y<m;y++){
            Vector3 V(int u,int v)=>FleCloth(j,u/(float)n,v/(float)m);
            var a=V(x,y);var b=V(x+1,y);var d=V(x,y+1);
            Face(a,b,V(x+1,y+1),d,flePale);
            // The same warp coordinates reach both ends at both levels of detail.
            float w=Vector3.Distance(FleHem(j),FleHem(j+1))/n;
            var uvs=new[]{new Vector2(x*w,y*3.3f*18/m),new Vector2((x+1)*w,y*3.3f*18/m),new Vector2((x+1)*w,(y+1)*3.3f*18/m),new Vector2(x*w,(y+1)*3.3f*18/m)};
            foreach(var uv in uvs)byUv.Add(uv);
        }
    }
    void FleRig(int j,bool far){
        int n=far?14:36;
        for(int k=0;k<n;k++){
            var a=FleCloth(j,k/(float)n,1);var b=FleCloth(j,(k+1f)/n,1);
            Bar(a,b,.27f,fleCopper,far?4:8);
            if(!far){
                var p=FleCloth(j,k/(float)n,.972f);
                Bar(p,a,.097f,fleRust,6);
                if(k%6==0)for(int m=0;m<12;m++)Bar(FleCloth(j,k/(float)n,m/12f),FleCloth(j,k/(float)n,(m+1f)/12),.087f,flePale,4);
            }
        }
        var u=FleHem(j);var v=FleHem(j+1);
        var side=Vector3.Cross(Y,v-u).normalized;
        Beam(u-Y*.67f,v-Y*.67f,2.12f,.44f,fleCopper);
        foreach(int s in sides)Beam(u+side*s*.91f,v+side*s*.91f,.31f,1.14f,fleRust);
        Beam(u-Y*.275f,v-Y*.275f,1.55f,.211f,flePipe);
        for(int k=0;k<=9;k++){
            var p=Vector3.Lerp(u,v,k/9f);
            Beam(p-Y*.971f-side*1.22f,p-Y*.971f+side*1.22f,far?.26f:.17f,.246f,wsGold);
            foreach(int s in sides)Beam(p-Y*1.04f+side*s*1.116f,p+Y*.507f+side*s*1.116f,.157f,.145f,wsGold);
            if(k%3==0&&k>0&&k<9)Bar(p,FleCloth(j,k/9f,1),far?.119f:.089f,bhRod,far?4:6);
        }
        foreach(int i in j==0?new[]{j,j+1}:new[]{j+1}){
            var p=FleHem(i);var q=FleBase(i);
            Beam(p-Y*.89f,q+Y*12.11f+FleIn(fleAt[i])*5,1.52f,.78f,fleDark);
            Beam(p-Y*1.18f,q+Y*3,1.22f,1.13f,fleRust);
        }
    }

    static Material FleLinen(){
        var shader=Shader.Find("Nightjar/Fleece linen");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Collector cloth shader");
        string path=FleDir+"/Pale flax.mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}
        m.shader=shader;
        m.mainTexture=AssetDatabase.LoadAssetAtPath<Material>(ByDir+"/Chart brass.mat").mainTexture;
        EditorUtility.SetDirty(m);return m;
    }
    void FleNets(){
        var linen=FleLinen();
        for(int i=0;i<fleHeights.Length;i++){
            FlePair("Cutwater "+i,f=>FleMast(i,f),true,249);
            if(i==fleHeights.Length-1)break;
            FlePair("Drain "+i,f=>FleRig(i,f),true,225);
            var cloth=FlePair("Linen "+i,f=>FleScreen(i,f),false,297);
            foreach(var r in cloth.GetComponentsInChildren<MeshRenderer>()){
                r.sharedMaterial=linen;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
    }

    // The gutter enters the tank through a broad downpipe. One rack of seedlings goes out at a time.
    void FleStill(Vector3 c,bool far){
        Vector3 A(float x,float y,float z)=>c+X*x+Y*y+Z*z;
        int n=far?14:36;
        Bar(c-Y*.16f,c+Y*.31f,3.74f,fleDark,n);
        Bar(c+Y*.29f,c+Y*3.39f,3.39f,fleCopper,n);
        Drum(c+Y*3.38f,c+Y*4.01f,3.48f,2.39f,fleDark,n);
        Drum(c+Y*4.01f,c+Y*4.37f,2.39f,.72f,bronze,n);
        Bar(c+Y*4,c+Y*4.59f,.787f,flePipe,n);
        foreach(float v in new[]{.43f,1.94f,3.32f})Bar(c+Y*v,c+Y*(v+.126f),3.48f,fleDark,n);
        for(int i=0;i<(far?9:18);i++){
            var d=FleRay(i*PI/(far?4.5f:9f));var p=c+d*3.399f;
            Beam(p+Y*.36f,p+Y*3.41f,.109f,.085f,flePipe);
            if(far)continue;
            for(int k=0;k<10;k++)Bar(p+Y*(.61f+.266f*k),p+Y*(.61f+.266f*k)+d*.087f,.04f,wsGold,5);
        }
        var neck=c+Z*3.13f+Y*1.28f;var tap=neck+Z*1.17f;
        Bar(neck,tap,.19f,flePipe,n);
        Bar(tap+Y*.35f,tap-Y*.432f,.127f,bronze,9);
        WsRim(tap+Y*.374f,Y,Z,.32f,.047f,.052f,bhRed,far?7:16);
        foreach(var axis in new[]{X,Z})Bar(tap+Y*.374f-axis*.32f,tap+Y*.374f+axis*.32f,.029f,bhRed,5);
        var tray=c+Z*4.39f;
        Drum(tray,tray+Y*.536f,.482f,.72f,glaze,n);
        Bar(tray+Y*.534f,tray+Y*.563f,.604f,bhSea,n);
        var canvas=H("EAB054");
        for(int i=0;i<=4;i++){
            float z=-3.4f+i*1.7f;
            Vector3 RoofPoint(int k,float dz)=>A(4.54f+k*1.43f,2.97f+.55f*(2-Abs(k-2)),z+dz);
            foreach(int k in new[]{0,4}){
                var a=RoofPoint(k,0);
                Bar(A(4.54f+k*1.43f,-.17f,z),a,.074f,bronze,7);
                if(i<4)Beam(a,RoofPoint(k,1.7f),.139f,.124f,fleRust);
            }
            for(int k=0;k<4;k++){
                var p=RoofPoint(k,0);var q=RoofPoint(k+1,0);
                Beam(p,q,.086f,.13f,bronze);
                if(i==4)continue;
                Face(p,q,RoofPoint(k+1,1.7f),RoofPoint(k,1.7f),Shade(canvas,.95f+.04f*(i%2)));
                if(k==0)Face(p,RoofPoint(k,1.7f),RoofPoint(k,1.7f)-Y*.277f,p-Y*.277f,wsGold);
            }
            if(i<4){
                Face(RoofPoint(4,0),RoofPoint(4,1.7f),A(10.26f,.17f,z+1.7f),A(10.26f,.17f,z),wsRust);
                if(i==0)Face(A(4.54f,.14f,z),A(10.26f,.14f,z),RoofPoint(4,0),RoofPoint(0,0),wsSilk);
            }
        }
        foreach(float z in new[]{-2.4f,.18f,2.54f})foreach(float x in new[]{8.35f,9.87f})
            Bar(A(x,-.14f,z),A(x,1.02f,z),.069f,fleDark,7);
        for(int k=0;k<6;k++)ByOak(A(8.24f+.331f*k,1,-2.76f),A(8.24f+.331f*k,1,2.84f),.32f,.126f,wsPlank);
        if(far)return;
        for(int k=0;k<12;k++){
            float z=-2.16f+k*.396f;float x=9.472f-(k%3)*.28f;
            var p=A(x,1.041f,z);
            Drum(p,p+Y*.28f,.11f,.176f,k%3==0?glaze:wsRust,10);
            Bar(p+Y*.277f,p+Y*.29f,.143f,fleSoil,9);
            if(k%4==0)continue;
            for(int j=0;j<8;j++){
                var d=FleRay(j*2.4f);var a=p+Y*.29f;var b=a+Y*(.091f+.028f*j)+d*.194f;
                var u=Vector3.Cross(Y,d);
                Face(a,(a+b)*.5f+u*.047f,b,(a+b)*.5f-u*.047f,H("87AC79"));
            }
        }
        // The first head from a flowering plant is dried under the hood, above its pot.
        ByOak(A(10.04f,2.47f,-3.38f),A(10.04f,2.47f,3.38f),.113f,.158f,wsPlank);
        for(int i=0;i<11;i++){
            if(i==2||i==6||i==7)continue;
            var peg=A(9.96f,2.47f,-2.61f+i*.52f);
            Bar(peg+X*.155f,peg-X*.208f,.026f,bronze,6);
            var tie=peg-X*.156f-Y*(.171f+.213f*FleNoise(i,21));
            Bar(peg-X*.156f,tie,.013f,wsSilk,5);
            for(int j=0;j<8;j++){
                var dir=FleRay(j*2.4f);
                var bud=tie+dir*(.123f*FleNoise(i,j+23))-Y*(.132f+.153f*FleNoise(j,i+31));
                Bar(tie+Y*.06f-dir*.028f,bud,.009f,wsGold,4);
                Drum(bud,bud-Y*.087f,.019f,.043f,H(j%2==0?"D99B33":"F3C961"),6);
                Drum(bud-Y*.087f,bud-Y*.131f,.044f,.013f,wsSilk,6);
            }
            Bar(tie-Y*.024f,tie+Y*.025f,.047f,bhSea,8);
        }
        var can=A(8.64f,1.065f,2.256f);
        Drum(can,can+Y*.34f,.197f,.17f,bhSea,16);
        Bar(can+Y*.342f,can+Y*.35f,.147f,fleDark,16);
        foreach(var level in new[]{.027f,.31f})WsRim(can+Y*level,Y,Z,.198f-.069f*level,.013f,.013f,bronze,16);
        WsRim(can+Y*.33f,X,Y,.147f,.019f,.019f,flePipe,16);
        var nozzle=can-Z*.571f+Y*.396f;
        Drum(can+Y*.021f,nozzle,.071f,.027f,bhSea,9);
        Drum(nozzle,nozzle-Z*.082f+Y*.057f,.028f,.088f,bronze,10);
        for(int i=0;i<3;i++){
            var stick=A(8.393f+.095f*i,1.077f,-.71f-.083f*i);
            Bar(stick,stick+Z*.43f,.011f,wsPlank,5);
            Beam(stick+Z*.37f,stick+Z*.542f,.073f,.019f,i==1?glaze:wsSilk);
        }
        var pot=A(6.7f,2.29f,-.1f);
        Bar(pot,pot+Y*1.69f,.024f,bronze,5);
        Drum(pot,pot+Y*.18f,.254f,.116f,bhSea,12);
        ByTag(2);Bar(pot,pot-Y*.122f,.128f,wsSilk,10);ByTag(6);
    }

    // A single crown carries woolly leaves and its older, folded skirts. Geometry is shared by every planting.
    void FleCrown(int kind,bool far){
        float R(int i,int seed=0)=>FleNoise(i+kind*1144,seed+1);
        if(kind>=4){FleSward(kind,far);return;}
        float h=new[]{1.24f,2.23f,3.36f,4.82f}[kind];
        float r=.88f+kind*.245f;
        var lean=FleRay(.15f+kind*2.17f);
        var foot=-Y*.23f;var middle=Y*h*.57f+lean*(kind*.18f);var crown=Y*h+lean*(kind*.242f);
        Drum(foot,middle,.26f*r,.35f*r,fleStem,far?6:9,false);
        Drum(middle,crown,.355f*r,.47f*r,H("8F653A"),far?7:11,false);
        ByTag(2);
        void Blade(Vector3 start,Vector3 dir,float len,float wide,float rise,float fall,Color c,bool live){
            var side=Vector3.Cross(Y,dir).normalized;
            var face=(dir*(-rise*.35f)+Y*.6f).normalized;
            if(!live)face=dir;
            var a=start;var b=start+dir*len+Y*(rise-fall);
            Vector3 Mid(float v)=>start+dir*(len*v*(1+(live?.09f:.69f)*(1-v)))+Y*(rise*v-fall*v*v);
            var m=Mid(.60f);
            if(far){
                Face(a-side*wide*.21f,m-side*wide,b,m+side*wide,c);
                return;
            }
            var u=Mid(.23f);var v2=Mid(.82f);
            foreach(int sign in sides){
                var x=side*(wide*sign);var col=Shade(c,sign<0?.854f:1.06f);
                var crest=face*(wide*(live?.344f:.23f));
                Face(a,u+crest,u+x*.69f,a+x*.24f,Shade(col,.74f));
                Face(u+crest,m+crest,m+x,u+x*.69f,col);
                Face(m+crest,v2+crest*.58f,v2+x*.678f,m+x,Shade(col,1.1f));
                Face(v2+crest*.58f,b,b,v2+x*.678f,Shade(col,1.16f));
            }
        }
        for(int j=0;j<(far?1:kind+2);j++){
            int n=far?9:14;
            float t=far?.78f:Lerp(.87f,.26f,j/(kind+1f));
            var o=Vector3.Lerp(foot,crown,t);
            for(int i=0;i<n;i++){
                float a=(i+j*.423f)*PI*2/n;
                var ray=FleRay(a);
                var c=Color.Lerp(H("674127"),H("B2844A"),R(i+81*j));
                Blade(o+ray*.258f*r,ray,r*(.292f+.125f*R(i,j)),.187f*r,.13f*r,
                    Min(t*h+.25f,(far?.78f:.335f)*h+.48f*R(i,21)),c,false);
            }
        }
        ByTag(9,crown,Y,lean);
        int leaves=far?14:29;
        var green=Color.Lerp(H("639684"),H("ACB798"),R(34));
        for(int i=0;i<leaves;i++){
            float f=i/(float)leaves;
            var ray=FleRay(i*2.39996f+kind);
            float reach=r*(1.23f-.91f*f)*(.97f+.28f*R(i,11));
            float s=r*(.28f+1.39f*f);
            var c=Color.Lerp(green,fleMilk,.22f+.49f*f);
            Blade(crown+Y*((f-.5f)*.24f*r),ray,reach,(far?.417f:.197f)*r*(1-.4f*f),s,r*Lerp(.57f,.12f,f),Shade(c,.88f+.19f*R(i,12)),true);
            ByTag(8,crown,ray,Vector3.Cross(Y,ray));
        }
        if(kind==1)return;
        for(int b=0;b<(far?2:3);b++){
            var ray=FleRay(kind+b*2.094f);
            var elbow=crown+(Y*.95f+.53f*ray)*r;
            var stem=elbow+Y*(.82f+R(b,43))*r+ray*.277f*r;
            Bar(crown,elbow,r*.046f,green,far?3:5);
            Bar(elbow,stem,r*.033f,fleMilk,far?3:5);
            for(int j=0;j<(far?1:6);j++){
                var end=stem+FleRay(j*2.39996f)*r*(j==0?0:.256f)+Y*r*(.251f+R(j,57)*.3f);
                if(!far)Bar(elbow+(stem-elbow)*.74f,end,.016f*r,fleMilk,4);
                var up=far?Y:(Y+FleRay(j*2.39996f)*.85f).normalized;
                if(far)end=stem;
                Drum(end-up*.067f*r,end+up*.128f*r,(far?.191f:.066f)*r,(far?.245f:.123f)*r,fleAmber,far?5:7);
                if(!far)Bar(end+up*.128f*r,end+up*.167f*r,.068f*r,wsRust,6);
            }
        }
    }
    void FleSward(int kind,bool far){
        int clumps=kind==4?22:16;
        for(int j=0;j<clumps;j++){
            float R(int i,int s)=>FleNoise(kind*102+j*43+i,s+7);
            var pos=FleRay(j*2.4f)*Sqrt(j/(float)clumps)*3.77f-Y*.135f;
            var c=kind==4?Color.Lerp(H("7F8B42"),H("DEAE51"),R(0,5)):Color.Lerp(H("8E3028"),H("CB5037"),R(0,5));
            float h=(.51f+.62f*R(2,1))*(kind==4?1.22f:1);
            for(int i=0;i<(far?3:14);i++){
                var x=FleRay(i*2.4f+R(j,4));var d=Vector3.Cross(Y,x);
                var a=pos+x*(.34f*R(i,7));var m=a+Y*h*.63f+x*.166f;
                var b=m+x*(.26f+.37f*R(i,9))+Y*(h*.38f)+Z*.218f;
                float w=far?.357f:.081f;
                Face(a-d*w,m-d*w,b,m+d*w,Shade(c,.8f+.28f*R(i,2)));
                if(!far)Face(a-d*w,m+d*w,a+d*w,a+d*w,Shade(c,.57f));
            }
        }
        ByTag(9,Vector3.zero,Y,Z);
    }
    readonly Mesh[,] flePlants=new Mesh[6,2];
    void FleStock(){
        for(int i=0;i<6;i++)for(int j=0;j<2;j++){
            FleCrown(i,j==1);
            flePlants[i,j]=FleMesh("Stock "+i+" "+j);
        }
        byCoat.enableInstancing=true;
    }
    void FlePlant(Vector3 p,int type,float scale,float angle){
        var go=Mount(root,flePlants[type,0],byCoat,p,false);
        go.transform.localScale=Vector3.one*scale;
        go.transform.localRotation=Quaternion.Euler(0,angle,0);
        var group=AddDistant(go.GetComponent<MeshFilter>(),flePlants[type,1]);
        group.RecalculateBounds();var levels=group.GetLODs();
        levels[0].screenRelativeTransitionHeight=type>=4?.245f:.132f;
        group.SetLODs(levels);
    }

    static readonly string[] fleKinds={"Seedling","Green crown","Flowering","Elder","Oats","Sorrel"};
    void FlePlanting(){
        var log=new List<string>{"kind\tx\ty\tz\tscale"};
        FleStock();
        var big=new List<(Vector3 p,float r)>();
        int seq=0;
        for(int i=0;i<144;i++)for(int k=0;k<13;k++){
            int id=seq++;
            float R(int n)=>FleNoise(id,n+3433);
            float t=i+R(1);
            bool grass=k<7;
            if(fleGaps.Any(n=>Abs(t-n)<(grass?1.75f:2.05f)))continue;
            if(t>29&&t<37.1f)continue;
            float dx=Lerp(-13.56f,18.12f,((grass?k:k-7)+.14f+.72f*R(2))/(grass?7:6));
            var p=FleBed(t,dx,.057f);
            bool blocked=false;
            for(int j=0;j<fleAt.Length;j++){
                float width=fleHeights[j]*.148f;
                if((p-FleBase(j)).magnitude<width+(grass?.914f:3.38f))blocked=true;
            }
            if(blocked)continue;
            int type;float sc;
            if(grass){
                type=R(3)<.42f+.27f*Sin(t*.14f+dx*.31f)?5:4;
                sc=.63f+.51f*R(4);
            }else{
                float mature=SmoothStep(0,1,InverseLerp(4,53,t))*(1-SmoothStep(0,1,InverseLerp(82,125,t)));
                if(R(3)>.58f+.32f*mature)continue;
                type=Clamp(FloorToInt(R(4)*2.78f+mature*1.56f),0,3);
                sc=(.67f+.64f*R(5))*(1+mature*.93f);
                float radius=(.83f+type*.234f)*sc;
                if(dx+radius*1.53f>21||dx-radius*1.53f< -16)continue;
                if(big.Any(item=>(item.p-p).sqrMagnitude<Pow((radius+item.r)*1.02f,2)))continue;
                big.Add((p,radius));
            }
            FlePlant(p,type,sc,R(6)*360);
            log.Add($"{fleKinds[type]}\t{p.x:F2}\t{p.y:F2}\t{p.z:F2}\t{sc:F2}");
            if(type==2||type==3)Bar(p-Y*.18f,p+Y*sc*(type==2?3.11f:4.35f),sc*(type==2?.54f:.61f),fleStem,6);
        }
        var cores=Mount(root,FleMesh("Root collision"),byCoat,Vector3.zero,true);
        cores.GetComponent<MeshRenderer>().enabled=false;
        File.WriteAllLines(FleOut+"/Planting.tsv",log);
    }
    [MenuItem("Tools/Nightjar/Build Fleece")]
    static void FleBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=FleScene||!File.Exists(FleOut+"/Roof.tsv"))throw new Exception("Survey Fleece first");
        var old=GameObject.Find("/"+FleName);
        if(old){
            File.Copy(FleScene,"Library/NightjarReview/Fleece "+DateTime.UtcNow.Ticks+".unity");
            Object.DestroyImmediate(old);
        }
        var k=new Keelhouse{root=new GameObject(FleName).transform,byCoat=FleMaterial()};
        Physics.SyncTransforms();fleFeet=new List<string>{"cap\tfoot\tseat"};
        for(int i=0;i<144;i+=24){
            k.FleTreads(i,i+24);
            k.FlePair("Terrace "+i,f=>k.FleWalk(i,i+24,f),true,94);
            k.FlePair("Stools "+i,f=>k.FleBents(i,i+24,f),true,148);
        }
        File.WriteAllLines(FleOut+"/Supports.tsv",fleFeet);
        k.FleBridges();
        k.FleNets();
        k.FlePair("Cistern",f=>k.FleStill(FleVat,f),true,84);
        k.FlePair("To the tank",k.FleWater,true,95);
        k.FlePlanting();
        var field=k.SunField(FleDir+"/High sun.asset",2048,2048,-460,-1322,462,416,818,289,new Vector2(1,0));
        k.byCoat.SetTexture("_Field",field);EditorUtility.SetDirty(k.byCoat);
        CheckReachModels(s);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Fleece");
        FleCheck();
    }

    [MenuItem("Tools/Nightjar/Check Fleece")]
    static void FleCheck(){
        HpClean();var s=SceneManager.GetActiveScene();var root=GameObject.Find("/"+FleName);
        if(s.path!=FleScene||!root)throw new Exception("Open Fleece");
        CheckReachModels(s);Physics.SyncTransforms();
        var report=new List<string>();var rows=new List<string>{"route\tlane\tx\ty\tz\tissues"};int bad=0;
        void Route(string title,Func<float,float,Vector3> get,int steps){
            float length=0,maxSlope=0;
            foreach(float lane in new[]{-.63f,0,.63f}){
                var prev=get(0,lane);
                for(int i=0;i<=steps;i++){
                    var p=get(i/(float)steps,lane);
                    var list=new List<string>();
                    var h=Physics.RaycastAll(p+.256f*Y,-Y,.511f,~0,QueryTriggerInteraction.Ignore).Where(t=>t.normal.y>.8f).OrderBy(t=>t.distance).FirstOrDefault();
                    if(!h.collider)list.Add("gap");else{
                        p=h.point;
                        foreach(var shape in Physics.OverlapCapsule(p+Y*.349f,p+Y*1.664f,.239f,~0,QueryTriggerInteraction.Ignore))list.Add(shape.name);
                        if(i>0&&lane==0){
                            float grade=Atan2(Abs(p.y-prev.y),Vector3.ProjectOnPlane(p-prev,Y).magnitude)*Rad2Deg;
                            maxSlope=Max(grade,maxSlope);
                            if(Abs(prev.y-p.y)>.212f)list.Add("step");
                            length+=Vector3.Distance(prev,p);
                        }
                        prev=p;
                    }
                    rows.Add($"{title}\t{lane:F3}\t{p.x:F3}\t{p.y:F3}\t{p.z:F3}\t"+string.Join("|",list));
                    if(list.Count>0)bad++;
                }
            }
            report.Add($"{title}   {length:F2} m   maximum grade {maxSlope:F2} degrees");
        }

        Route("Upper road",(t,l)=>FleRoad(Lerp(1060,1412,t),-6.77f+l),1490);
        for(int j=0;j<2;j++){
            Route(j==0?"Sea walk":"Lee walk",(t,l)=>FleBed(Lerp(j==0?0:.56f,j==0?144:143.44f,t),FleEdge(j)+l),2873);
            Route(j==0?"Low ramp":"High ramp",(t,l)=>FleTongue(j,t,l),160);
            Route(j==0?"Low junction":"High junction",(t,l)=>FleRoad(FlePort(j)+l,Lerp(-9.88f,-6.61f,t)),16);
        }
        foreach(int step in fleGaps){
            float a=Clamp(step,.56f,143.44f);
            Route("Cross "+step,(t,l)=>FleBed(a+l/4.6f,Lerp(-19,24,t)),186);
        }
        var c=FleVat;
        Route("Tank",(t,l)=>Vector3.Lerp(FleBed(36),c+Z*6.25f,t)+Z*l,50);
        Route("Hood",(t,l)=>c+Z*(6.25f+l)+X*(6.4f*t),32);
        Route("Seed table",(t,l)=>c+Z*Lerp(6.25f,.2f,t)+X*(6.4f+l),32);
        File.WriteAllLines(FleOut+"/Treads.tsv",rows);
        report.Add($"{rows.Count-1} samples   {bad} flagged");
        var fs=root.GetComponentsInChildren<MeshFilter>();
        var low=fs.Where(f=>f.name==FarTag).ToArray();var high=fs.Except(low).ToArray();
        report.Add($"{high.Length} near or fixed meshes, {low.Length} distant meshes");
        report.Add($"Near {high.Sum(f=>ReachCount(f.sharedMesh))} triangles, far including fixed {low.Concat(high.Where(f=>!f.GetComponent<LODGroup>())).Sum(f=>ReachCount(f.sharedMesh))}");
        report.Add($"{fs.Select(f=>f.sharedMesh).Distinct().Count()} distinct meshes");
        File.WriteAllLines(FleOut+"/Walk.txt",report);
        var rail=new List<string>();Clearance(SaltLine(),rail);
        File.WriteAllLines(FleOut+"/Track.txt",rail);
        FlePhotos();
    }
    static void FlePhotos(){
        FleCompare("After");
        HazePhotos("Walk",FleOut,s=>{
            void Arc(string name,float a,float x,float b,float u,float h=1.56f,float f=73)=>s(name,FleBed(a,x,1.63f),FleBed(b,u,h),f);
            s("01 Low entrance",FleRoad(1085,-6.38f,1.61f),FleBed(12,-8,7),71);
            s("02 Across the bridge",FleTongue(0,.54f,-.68f,1.61f),FleBed(24,-11,12),75);
            Arc("03 Under flax",3,-18,20,2,32,83);
            Arc("04 The young bed",10,-19,15,-6,2);
            Arc("05 Approaching the cistern",26,-19,34,-2,2.4f);
            var c=FleVat;
            s("06 At the tap",c+Z*6.4f+Y*1.63f,c+Z*4.2f+Y*1.22f,70);
            s("07 Under canvas",c+P(5.6f,1.62f,4.44f),c+P(8.82f,1.21f,-1.2f),70);
            s("08 Nursery stock",c+P(7.46f,1.61f,2.62f),c+P(9.12f,1.52f,1.49f),69);
            s("09 Collector",c+P(-5.66f,1.63f,6.32f),Vector3.Lerp(c+Y*4,FleHem(1),.46f),77);
            Arc("10 The long turn",39,-19,61,-20,6);
            Arc("11 In flower",57,-19,62,-7,4);
            Arc("12 The old bed",65,-13,68,-5,4,81);
            Arc("13 On the edge",79,-20,99,-18,3);
            Arc("14 Between the beds",90,-18,90,24,2);
            Arc("15 The turn uphill",96,-19,113,-12,2);
            Arc("16 Above the pans",120,-19,138,-8,5);
            s("17 The high approach",FleRoad(1399,-7,1.62f),FleBed(128,-13,4),72);
            Arc("18 Back into the wind",141,-19,119,12,22);
            Arc("19 Inside the curve",135,24,112,15,3);
            Arc("20 Silver leaves",102,23,93,17,3);
            Arc("21 The inside corner",72,24,41,13,7);
            Arc("22 Thick stems",60,23,58,14,4);
            Arc("23 The afternoon walk",35,24,19,17,3);
            Arc("24 Exit",12,24,0,22,2);
            s("25 The harvest",P(542,1079,1250),FleBed(78,28,13),76);
            s("26 From seaward",P(-79,999,1199),FleBed(62,0,19),68);
            s("27 The full crescent",P(271,1283,1158),P(282,931,1242),64);
            s("28 A single bay",P(221,947,1081),FleVat+Y*3,72);
        },28);
    }

 }
}
