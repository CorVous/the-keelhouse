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

    static readonly Color bhRust=H("9E4627"),bhIron=H("214650"),bhSea=H("207873"),bhPale=H("E6C79A"),bhPaint=H("DA7832"),bhRod=H("354850"),bhRed=H("C33525");
    const float BhFloor=372,BhRadius=89,BhDeck=451;
    static readonly int[] bhSteps={360,120,88,80,66};
    static readonly string[] bhWays={"The nursery circle","Archive descent","North draw","South draw","Rain gallery"};
    static Vector3 BhHub(float degrees,float offset=0,float h=0){
        float a=degrees*Deg2Rad;
        return P(72+(BhRadius+offset)*Cos(a),BhFloor+h,-84.5f+(BhRadius+offset)*Sin(a));
    }
    // These are the actual underside nodes of the number two rain collector, not the uncut shell.
    static Vector3 BhPin(int side,float k){
        float a=k*PI/64;
        float z=238-874*Sin(a);
        return Roof(z,1.87f-side*(.616f+2/Width(z))*Cos(a),-81);
    }
    static int BhSide(int i)=>i%2==0?-1:1;
    static float BhAngle(int i)=>i%2==0?180-(4-i/2)*18:(4-i/2)*18;
    static Vector3 BhHanger(int i)=>BhHub(BhAngle(i),0,-10);
    static Vector3 BhCable(int i,float t){
        int side=BhSide(i);float sag=side>0?4:1.5f;
        return Vector3.Lerp(BhHanger(i),BhPin(side,4+i/2),t)-Y*(4*t*(1-t)*sag);
    }
    static Vector3 BhGutter(float k){
        var p=BhPin(-1,k);p.x+=18;p.y=BhDeck;return p;
    }
    static Vector3 BhMiddle(int route,float step){
        if(route==0)return BhHub(step);
        var n=bhSteps[route];float t=step/n;
        if(route==4)return BhGutter(Lerp(5.15f,10.85f,t));
        bool approach=route==1;bool north=route==2;
        var a=approach?ByWalk(-410):BhHub(north?153:207);
        var b=approach?BhHub(270):BhGutter(north?5.5f:10.5f);
        float h=Lerp(a.y,b.y,InverseLerp(2,n-2,step));
        var p=Vector3.Lerp(a,b,t);
        if(approach)p.x=Lerp(a.x,b.x,smoothed(t));
        else{
            float z=north?1:-1;
            p.z=a.z+(b.z-a.z)*smoothed(t)+z*.51f*(a.x-b.x)*t*(1-t)*(1-t)+.21f*(a.x-b.x)*t*t*(1-t);
        }
        p.y=h;return p;
        float smoothed(float u)=>u*u*(3-2*u);
    }
    static Vector3 BhPoint(int route,float step,float side=0,float lift=0){
        var p=BhMiddle(route,step);
        var right=Vector3.Cross(Y,BhMiddle(route,route==0?step+.013f:Min(bhSteps[route],step+.013f))-BhMiddle(route,route==0?step-.013f:Max(0,step-.013f))).normalized;
        if(route==1&&(step<=0||step>=bhSteps[1]))right=X;
        return p+right*side+Y*lift;
    }
    static float BhWidth(int j)=>j==0?3.24f:j==1?2.418f:j==4?3.71f:2.706f;
    static bool BhGate(int j,float k,int s){
        if(j==0)return s>0&&(Abs(k-270)<2||Abs(k-153)<2||Abs(k-207)<2);
        if(j==4)return s<0&&(Abs(k-4)<1||Abs(k-62)<1);
        if(j==1)return k>bhSteps[j]-2;
        return k<1||k>bhSteps[j]-1;
    }
    Mesh BhMesh(string label){
        ByTag(2);var m=WorksMesh("Bridle "+label);
        m.SetUVs(0,byUv);byUv.Clear();EditorUtility.SetDirty(m);return m;
    }
    GameObject BhPair(string name,Action<bool> draw,bool solid,float range=115){
        draw(false);var hi=BhMesh(name);
        draw(true);var lo=BhMesh(name+" far");
        if(ReachCount(lo)>=ReachCount(hi)||ReachCount(lo)<1)throw new Exception(name+" detail levels");
        var go=Mount(root,hi,byCoat,Vector3.zero,solid);
        var g=AddDistant(go.GetComponent<MeshFilter>(),lo);g.RecalculateBounds();
        var levels=g.GetLODs();levels[0].screenRelativeTransitionHeight=Min(.82f,g.size/(1.7f*(range+hi.bounds.extents.magnitude)));
        g.SetLODs(levels);return go;
    }

    static Mesh BhCopy(Mesh src,string label){
        var file=BhDir+"/"+label+".asset";
        var prev=AssetDatabase.LoadAssetAtPath<Mesh>(file);
        var m=Object.Instantiate(src);m.name="Bridle "+label;
        if(!prev)AssetDatabase.CreateAsset(m,file);
        else{EditorUtility.CopySerialized(m,prev);Object.DestroyImmediate(m);m=prev;}
        return m;
    }
    static void BhAdjust(){
        var log=new List<string>();
        foreach(string name in new[]{"10 Pearl arcade","Soundings Rising walk 10 rails"}){
            bool rod=name.StartsWith("10");
            var basis=GameObject.Find(name).GetComponent<MeshFilter>();
            var levels=basis.GetComponentsInChildren<MeshFilter>();
            for(int j=0;j<levels.Length;j++){
                var f=levels[j];var prior=f.sharedMesh;
                string label=(rod?"Arcade":"Archive gate")+" "+j;
                var record=BhOut+"/"+label+".source";
                if(!AssetDatabase.GetAssetPath(prior).StartsWith(BhDir+"/",StringComparison.Ordinal))File.WriteAllText(record,AssetDatabase.GetAssetPath(prior));
                var src=AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(record));
                var m=BhCopy(src,label);var vertices=m.vertices;
                if(rod){
                    var groups=Enumerable.Range(0,18).Select(i=>new List<int>()).ToArray();
                    for(int v=0;v<vertices.Length;v++){
                        var p=f.transform.TransformPoint(vertices[v]);if(p.y<350)continue;
                        int i=RoundToInt((-p.z-25)/7f);if(i<0||i>=18)throw new Exception("Unexpected top");
                        groups[i].Add(v);
                    }
                    for(int i=0;i<18;i++){
                        if(groups[i].Count==0){if(j==0)throw new Exception("No upper point "+i);continue;}
                        var ids=groups[i].ToArray();
                        if(j==0&&ids.Length!=48)throw new Exception("Changed rod count "+i);
                        var centre=ids.Aggregate(Vector3.zero,(a,v)=>a+vertices[v])/ids.Length;
                        foreach(int v in ids)vertices[v]+=BhHanger(i)-centre;
                        log.Add($"{label}  {i}  {ids.Length} vertices  {centre:F2}  to  {BhHanger(i):F2}");
                    }
                    m.vertices=vertices;
                }else{
                    var tri=m.triangles;var kept=new List<int>();
                    bool InBar(int i){
                        var p=f.transform.TransformPoint(vertices[i])-ByWalk(-410);
                        return Abs(p.z)<.047f&&Abs(p.x)>2.405f&&(Abs(p.y-.486f)<.05f||Abs(p.y-1.01f)<.05f);
                    }
                    for(int t=0;t<tri.Length;t+=3){
                        if(InBar(tri[t])&&InBar(tri[t+1])&&InBar(tri[t+2]))continue;
                        kept.Add(tri[t]);kept.Add(tri[t+1]);kept.Add(tri[t+2]);
                    }
                    if(j==0&&tri.Length==kept.Count)throw new Exception("No opening");
                    m.triangles=kept.ToArray();log.Add($"{label}  removed {(tri.Length-kept.Count)/3} crossbar triangles");
                }
                m.RecalculateBounds();EditorUtility.SetDirty(m);f.sharedMesh=m;
                var col=f.GetComponent<MeshCollider>();
                if(col&&col.sharedMesh==prior){col.sharedMesh=null;col.sharedMesh=m;}
            }
            var g=basis.GetComponent<LODGroup>();if(g)g.RecalculateBounds();
        }
        File.WriteAllLines(BhOut+"/Changes.txt",log);
    }

    void BhSurface(int j,int start,int end){
        float w=BhWidth(j);
        Vector3 A(float k,float x)=>BhPoint(j,k,x);
        for(int i=start;i<end;i++)Face(A(i,-w),A(i+1,-w),A(i+1,w),A(i,w),bhIron);
        var floor=Mount(root,BhMesh(bhWays[j]+" tread "+start),byCoat,Vector3.zero,true);
        floor.GetComponent<MeshRenderer>().enabled=false;
    }
    void BhBody(int j,int start,int end,bool far){
        float w=BhWidth(j);bool ring=j==0,gallery=j==4;
        Vector3 A(float k,float x=0,float y=0)=>BhPoint(j,k,x,y);
        for(int i=start;i<end;i++){
            var mid=A(i+.5f);
            float length=Vector3.Distance(A(i),A(i+1));
            int n=far?1:CeilToInt(length/(ring?.434f:.388f));
            for(int m=0;m<n;m++){
                float t=i+m/(float)n,u=i+(m+1f)/n;
                float lift=j==0?.027f:j==4?.033f:.048f;
                var a=A(t,-w,lift);var b=A(u,-w,lift);
                var c=A(u,w,lift);var d=A(t,w,lift);
                ByTag(2);
                Color woodTone=gallery?bhPale:wsPlank;
                Face(a,b,c,d,Shade(woodTone,.88f+.069f*Sin(t*23.4f)));
                ByTag(1,a,(d-a).normalized,(b-a).normalized);
                if(!far){
                    float g=.008f;
                    var dy=Y*.002f;Face(a+dy,d+dy,d+(c-d).normalized*g+dy,a+(b-a).normalized*g+dy,byDark);
                    Face(a-Y*.136f,a,d,d-Y*.136f,byDark);
                }
            }
            if(!far||i%2==0)Beam(A(i,-w,-.235f),A(i,w,-.235f),.264f,.379f,bhIron);
            foreach(int side in sides){
                var p=A(i,side*w,-.36f);var q=A(i+1,side*w,-.36f);
                Beam(p,q,.266f,.734f,ring?bhSea:bhRust);
                if(!far)Beam(p+Y*.345f,q+Y*.345f,.28f,.066f,bhPaint);
            }
        }
        // Open box girders carry the two side walks, a deeper triangular section takes the eighteen sockets.
        int step=ring?3:2;
        float height=ring?9.02f:gallery?4.46f:6.7f;
        for(int i=start;i<end;i+=step){
            float a=i,b=Min(i+step,end),middle=(a+b)*.5f;
            var p=A(a,0,-height);var q=A(b,0,-height);
            Beam(p,q,ring?1.52f:.91f,ring?1.63f:.936f,bhIron);
            foreach(int side in sides){
                var upper=A(a,side*(w-.514f),-.886f);
                var next=A(b,side*(w-.514f),-.886f);
                var top=A(middle,side*(w-.514f),-.886f);
                Beam(upper,next,.726f,.87f,bhIron);
                Beam(p,top,.364f,.468f,bhRust);Beam(q,top,.364f,.468f,bhRust);
                if(far)continue;
                Beam(p,upper,.246f,.312f,bhSea);
                var foot=A(middle,side*(w-.514f),-1.205f);
                Bar(foot-Y*.29f,foot+Y*.33f,.473f,bhPaint,7);
            }
        }
    }
    void BhGuard(int j,int start,int end,bool far){
        float w=BhWidth(j)-.107f;
        Vector3 A(float t,float x,float y=0)=>BhPoint(j,t,x,y);
        foreach(int side in sides){
            for(int i=start;i<end;i++){
                if(BhGate(j,i+.5f,side))continue;
                var p=A(i,w*side);var q=A(i+1,w*side);
                bool striped=j==0&&i%18==0||i==0||BhGate(j,i-.5f,side);
                void Post(Vector3 v){
                    Bar(v-Y*.143f,v+Y*1.147f,far?.067f:.051f,striped?bhPaint:bhIron,far?4:7);
                    if(far)return;
                    Bar(v,v+Y*.18f,.091f,bhIron,7);
                    Bar(v+Y*1.026f,v+Y*1.154f,.086f,striped?cream:wsGold,8);
                    if(striped)for(int k=0;k<3;k++)Bar(v+Y*(.246f+k*.247f),v+Y*(.357f+k*.247f),.054f,cream,7);
                }
                Post(p);
                if(i+1==bhSteps[j]||BhGate(j,i+1.5f,side))Post(q);
                Beam(p+Y*1.09f,q+Y*1.09f,.083f,.086f,wsGold);
                Beam(p+Y*.564f,q+Y*.564f,.048f,.04f,bhIron);
                if(!far)Beam(p+Y*.257f,q+Y*.257f,.034f,.033f,bronze);
            }
        }
        if(j==4)foreach(int t in new[]{0,bhSteps[j]})WsGuard(A(t,-w),A(t,w),far,true);
    }
    void BhWays(){
        for(int j=0;j<5;j++){
            int stride=j==0?60:j==1?40:j==4?66:44;
            for(int start=0;start<bhSteps[j];start+=stride){
                int end=Min(start+stride,bhSteps[j]);
                BhSurface(j,start,end);
                BhPair(bhWays[j]+" floor "+start,f=>BhBody(j,start,end,f),false,81);
                BhPair(bhWays[j]+" rails "+start,f=>BhGuard(j,start,end,f),true,64);
            }
        }
    }

    void BhTie(int i,bool far){
        var a=BhHanger(i);var b=BhCable(i,1);var axis=(b-a).normalized;
        var side=Vector3.Cross(Y,axis).normalized;
        var up=Vector3.Cross(axis,side);
        float length=Vector3.Distance(a,b);
        int n=far?4:CeilToInt(length/27);
        for(int t=0;t<n;t++){
            var p=BhCable(i,t/(float)n);var q=BhCable(i,(t+1f)/n);
            if(far)Bar(p,q,.92f,bhRod,5);
            else{
                foreach(int sign in sides)Bar(p+side*.637f*sign,q+side*.637f*sign,.473f,bhRod,7);
                Bar(p-up*.517f,q-up*.517f,.461f,slate,6);
            }
        }
        foreach(float pos in new[]{.20f,.4f,.60f,.8f}){
            var p=BhCable(i,pos);
            Bar(p-axis*.931f,p+axis*.931f,1.29f,bhRust,far?5:10);
            if(!far)Bar(p-axis*.25f,p+axis*.25f,1.368f,bhPaint,10);
        }
        // Split cheeks seat the two tension bundles on a horizontal axle.
        foreach(int end in new[]{0,1}){
            var v=end==0?a:b;var f=(end==0?1:-1)*axis;
            var tone=(i/2)%3==0?bhPaint:bhRust;
            Bar(v-side*4.6f,v+side*4.6f,2.16f,bhIron,far?7:16);
            foreach(int sign in sides){
                var d=sign*side;
                Bar(v+d*3.45f,v+d*4.27f,2.76f,tone,far?7:16);
                Beam(v+d*2.61f,v+f*7.6f+d*.93f,1.48f,2.73f,tone);
                if(far)continue;
                Bar(v+d*4.54f,v+d*4.89f,1.25f,wsGold,12);
                for(int k=0;k<10;k++){
                    var u=v+d*4.32f+(up*Cos(k*PI/5)+axis*Sin(k*PI/5))*2.312f;
                    Bar(u,u+d*.26f,.14f,bronze,6);
                }
            }
            Drum(v+f*5.9f,v+f*12.4f,2.06f,1.23f,bronze,far?6:12);
            if(!far){
                foreach(float h in new[]{6.6f,8.87f,11.31f})Bar(v+f*h,v+f*(h+.54f),2.98f-h*.121f,wsGold,12);
            }
        }
        // At the high end, a bearer takes the cable load back to the thickened skylight lip.
        var angle=Opening(b.z);
        var bearing=Roof(b.z,BhSide(i)<0?angle.Item2:angle.Item1,-5);
        Beam(b,bearing,6.61f,6.29f,bhIron);
        foreach(int s in sides){
            var land=BhLip(BhSide(i),b.z+17*s,-6);
            Beam(b,land,2.4f,2.76f,bhRust);
            Bar(land-Y*6,land+Y*6,3.92f,bhPaint,far?6:9);
        }
        // The ring carries each pin into the next two lower joints and up to both rails.
        foreach(int s in sides){
            var p=BhHub(BhAngle(i)+s*3,0,-9.02f);
            Beam(a,p,2.45f,2.37f,bhIron);
            Beam(a,BhHub(BhAngle(i)+s*3,2.42f,-1.12f),.98f,1.32f,bhSea);
            Beam(a,BhHub(BhAngle(i)+s*3,-2.42f,-1.12f),.98f,1.32f,bhSea);
        }
        var head=BhFoot(i);
        var down=(head-a).normalized;
        Drum(a+down*1.33f,a+down*6.43f,1.696f,.63f,bhRust,far?6:12);
        Bar(a+down*5.7f,a+down*6.74f,.827f,wsGold,far?6:10);
        var seat=bhSeats[i];var v0=seat-down*2.15f;
        Drum(seat+down*2.12f,v0,3.19f,1.32f,bhSea,far?8:16);
        Bar(seat+down*.72f,seat-down*.12f,2.83f,bhPaint,far?8:16);
        Drum(v0,v0-down*2.87f,1.09f,.55f,bronze,far?6:12);
    }
    static Vector3[] bhFoot;
    static Vector3 BhFoot(int i)=>bhFoot[i];
    static Vector3[] bhSeats;
    static void BhEnds(){
        bhFoot=File.ReadAllLines(BhOut+"/Sockets.tsv").Skip(1).Select(row=>{
            var r=row.Split('\t');
            float C(int i)=>float.Parse(r[i],System.Globalization.CultureInfo.InvariantCulture);
            return P(C(1),C(2),C(3));
        }).ToArray();
        if(bhFoot.Length!=18)throw new Exception("Survey the eighteen bearing centres");
        bhSeats=new Vector3[18];
        for(int i=0;i<18;i++){
            var a=BhHanger(i);var b=BhFoot(i);var hit=Physics.RaycastAll(a,(b-a).normalized,(b-a).magnitude,~0,QueryTriggerInteraction.Ignore)
                .Where(h=>h.collider.name=="Keel Flying arches"||h.collider.name=="Keel Grader arches"||h.collider.name=="Keel Scalloped collection lips").OrderBy(h=>h.distance).FirstOrDefault();
            bhSeats[i]=hit.collider?hit.point:b;
        }
    }

    // Parabolic ribs run on either side of each falling deck. The deck is the tie.
    void BhArches(int j,bool far){
        int n=bhSteps[j];float w=BhWidth(j)+.61f;
        float rise=j==1?31:24;
        Vector3 Rib(float k,int s){
            float t=k/n;return BhPoint(j,k,w*s,-1.16f+4*rise*t*(1-t));
        }
        foreach(int s in sides){
            for(int i=0;i<n;i+=4){
                var p=Rib(i,s);var q=Rib(i+4,s);
                Beam(p,q,.911f,1.142f,bhSea);
                var foot=BhPoint(j,i,s*(w-.675f),-.45f);
                if(i==0)continue;
                if(!far)Beam(p+Y*.568f,q+Y*.568f,.996f,.096f,wsGold);
                Bar(p,foot,far?.151f:.124f,bhRod,far?4:7);
                if(!far){
                    Bar(foot,foot+Y*1.27f,.263f,bhRust,8);
                    Bar(foot+Y*1.19f,foot+Y*1.45f,.318f,wsGold,8);
                }
                if(i%12==0&&i>7&&i<n-7&&s==1){
                    Beam(p,Rib(i,-1),.59f,.71f,bhIron);
                    if(!far)foreach(int r in sides)Beam(Rib(i,r),Rib(i,r)-Y*1.84f,.24f,.36f,bhPaint);
                }
            }
        }
        foreach(int pos in new[]{0,n}){
            var low=BhPoint(j,pos,0,-6.7f);
            foreach(int s in sides)Beam(low,Rib(pos,s),1.18f,1.23f,bhIron);
            Vector3 next=j==1?pos==0?ByWalk(-413,0,-1):BhHub(270,0,-9):pos==0?BhHub(j==2?153:207,0,-9):BhGutter(j==2?5.5f:10.5f)-Y*4.46f;
            Beam(low,next,2.34f,2.05f,bhRust);
        }
    }
    void BhGauges(int i,bool far){
        float angle=BhAngle(i);
        var front=(BhHub(angle,1)-BhHub(angle)).normalized;var side=Vector3.Cross(Y,front);
        var foot=BhHub(angle,-2.46f);
        var p=foot+Y*1.24f;
        var color=i%3==0?bhRust:i%3==1?bhSea:bhIron;
        Bar(foot-Y*.37f,p,.165f,bhIron,8);
        Bar(foot,foot+Y*.19f,.397f,color,8);
        Bar(p-front*.325f,p+front*.121f,.49f,color,far?9:24);
        Bar(p+front*.119f,p+front*.143f,.416f,bhPale,far?9:24);
        Beam(foot-front*.68f-Y*.25f,foot-Y*.25f,.66f,.618f,bhIron);
        foreach(int s in sides){
            var a=foot+side*.572f*s;
            Bar(a-Y*.415f,a+Y*(.68f+i%3*.136f),.095f,bronze,far?5:9);
            Beam(a+Y*.53f,foot+Y*.53f,.153f,.146f,color);
        }
        if(far)return;
        WsRim(p+front*.143f,front,Y,.433f,.077f,.107f,wsGold,28);
        Vector3 Dial(float t)=>side*Sin(t)+Y*Cos(t);
        for(int m=-10;m<=10;m++){
            var d=Dial(m*.223f);var a=p+front*.15f;
            Beam(a+d*(m%5==0?.258f:.321f),a+d*.376f,m%5==0?.031f:.013f,.016f,Abs(m)>=8?bhRed:wsBlack);
        }
        var pivot=p+front*.169f;
        var needle=Dial(.18f+Sin(i*1.32f)*1.12f);
        Bar(pivot-needle*.101f,pivot+needle*.332f,.019f,bhRed,6);
        Bar(pivot-front*.008f,pivot+front*.051f,.05f,bhIron,10);
        for(int j=0;j<=i/2;j++){
            var c=pivot+side*(j-i/4)*.052f-Y*.198f;
            Bar(c-front*.034f,c,.018f,wsBlack,6);
        }
        for(int j=0;j<5;j++)Bar(foot+Y*(.281f+j*.081f),foot+Y*(.314f+j*.081f),.211f,wsGold,10);
    }
    void BhEaves(bool far){
        for(int k=5;k<=11;k++){
            var a=BhPin(-1,k);var b=BhGutter(k)-Y*4.46f;
            var knee=b-X*8.13f;
            Beam(a,knee,1.56f,2.34f,bhIron);
            Beam(knee,BhGutter(Clamp(k,5.15f,10.85f))-Y*4.46f,1.54f,1.61f,bhIron);
            Bar(knee-Z*1.9f,knee+Z*1.9f,1.33f,bhPaint,far?6:12);
            foreach(int s in sides){
                var c=BhGutter(Clamp(k+s*.364f,5.15f,10.85f))-Y*4.46f;
                Beam(knee,c,.902f,1.08f,bhRust);
                Beam(knee+Y*4.45f+Z*s*1.6f,BhGutter(k)-Y*1.16f-X*2.84f+Z*s*1.6f,1.23f,1.06f,bhSea);
                var d=BhGutter(k)+Z*s*1.53f-X*8.13f;
                Bar(a+Z*s*1.53f-X*1.1f,d,.795f,bhSea,far?6:14);
                Bar(d,d-Y*9.32f,.795f,bhSea,far?6:14);
                Bar(d-Y*9,d-Y*9.62f,1.031f,bhPaint,far?6:14);
                if(!far)for(int m=0;m<4;m++)Bar(d-Y*(.73f+1.11f*m),d-Y*(.964f+1.11f*m),.882f,bronze,12);
            }
        }
        for(int n=0;n<16;n++){
            float f=25+n;var a=BhPoint(4,f,2.868f);var b=BhPoint(4,f+1,2.868f);
            var c=BhPoint(4,f,-1.19f,3.473f);var d=BhPoint(4,f+1,-1.19f,3.473f);
            var p=a+Y*2.84f;var q=b+Y*2.84f;
            Beam(a-Y*.41f,p,.133f,.219f,bhRust);Beam(p,c,.117f,.219f,bhRust);
            Beam(a+Y*1.824f,p+(c-p)*.362f,.105f,.101f,wsGold);
            Beam(p,q,.187f,.316f,bhSea);Beam(c,d,.126f,.135f,bhSea);
            Face(p,q,d,c,n%4==0?bhPale:bhIron);
            if(n==15){Beam(b-Y*.41f,q,.133f,.219f,bhRust);Beam(q,d,.117f,.219f,bhRust);}
            if(far||n%3!=0)continue;
            Vector3 V(float t,float x,float y)=>BhPoint(4,f+t,x,y);
            foreach(float t in new[]{.17f,.82f}){
                Beam(V(t,2.21f,-.09f),V(t,2.39f,1.05f),.111f,.124f,bhIron);
                Beam(V(t,2.21f,.359f),V(t,1.671f,.359f),.127f,.113f,bhRust);
            }
            for(int m=0;m<4;m++)ByOak(V(.086f,1.731f+.149f*m,.45f),V(.924f,1.731f+.149f*m,.45f),.14f,.084f,wsPlank);
            for(int m=0;m<3;m++)ByOak(V(.086f,2.211f+.024f*m,.673f+m*.131f),V(.924f,2.211f+.024f*m,.673f+m*.131f),.092f,.116f,wsPlank);
            var l=V(.5f,.47f,2.55f);
            Bar(l,l+Y*.82f,.045f,bronze,6);
            Drum(l,l+Y*.17f,.283f,.093f,bhRust,12);
            ByTag(2);Bar(l,l-Y*.112f,.128f,wsSilk,10);ByTag(6);
        }
    }
    static Material BhMaterial(){
        var shader=Shader.Find("Nightjar/Bridle");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new Exception("Bridle shader");
        string path=BhDir+"/Drawn brass.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        mat.shader=shader;var src=AssetDatabase.LoadAssetAtPath<Material>(ByDir+"/Chart brass.mat");
        foreach(var id in new[]{"_MainTex","_Bronze","_Stone","_Salt"})mat.SetTexture(id,src.GetTexture(id));
        EditorUtility.SetDirty(mat);return mat;
    }

    [MenuItem("Tools/Nightjar/Build Bridle")]
    static void BhBuild(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=BhScene||!File.Exists(BhOut+"/Sockets.tsv"))throw new Exception("Survey Bridle first");
        var old=GameObject.Find("/"+BhName);
        if(old){
            File.Copy(BhScene,"Library/NightjarReview/Bridle "+DateTime.UtcNow.Ticks+".unity");
            Object.DestroyImmediate(old);
        }
        BhAdjust();Physics.SyncTransforms();BhEnds();
        var k=new Keelhouse{root=new GameObject(BhName).transform,byCoat=BhMaterial()};
        k.BhWays();
        for(int i=0;i<18;i++){
            k.BhPair("Fork "+i,f=>k.BhTie(i,f),true,100);
            k.BhPair("Scale "+i,f=>k.BhGauges(i,f),true,45);
        }
        for(int j=1;j<4;j++)k.BhPair("Arch "+j,f=>k.BhArches(j,f),true,105);
        k.BhPair("Rain shelter",k.BhEaves,true,127);
        var field=k.SunField(BhDir+"/Rain light.asset",2048,2048,100,314,640,576,240,440,new Vector2(1,0));
        k.byCoat.SetTexture("_Field",field);EditorUtility.SetDirty(k.byCoat);
        CheckReachModels(s);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Bridle");
        BhCheck();
    }
    [MenuItem("Tools/Nightjar/Check Bridle")]
    static void BhCheck(){
        HpClean();var s=SceneManager.GetActiveScene();var root=GameObject.Find("/"+BhName);
        if(s.path!=BhScene||!root)throw new Exception("Bridle scene");
        CheckReachModels(s);Physics.SyncTransforms();
        var report=new List<string>();var rows=new List<string>{"route\tlane\tx\ty\tz\tissues"};int bad=0,lineBad=0;
        void Route(string title,Func<float,float,Vector3> get,int steps){
            float length=0,maxSlope=0;
            foreach(float lane in new[]{-.68f,0,.68f}){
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

        BhEnds();
        for(int j=0;j<5;j++){
            int n=bhSteps[j];
            // Stop a metre inside the two transverse end rails.
            Route(bhWays[j],(t,l)=>BhPoint(j,j==4?Lerp(.31f,n-.31f,t):n*t,l),n*(j==0?7:15));
        }
        Route("Archive threshold",(t,l)=>t<.5f?ByWalk(-413+6*t,l):BhPoint(1,3*(t-.5f),l),24);
        for(int j=0;j<6;j++){
            float t=25.5f+j*3;
            Route("Seat "+j,(u,l)=>BhPoint(4,t+l*.266f,Lerp(-.06f,1.311f,u)),6);
        }
        File.WriteAllLines(BhOut+"/Treads.tsv",rows);
        report.Add($"{rows.Count-1} samples   {bad} flagged");
        var tips=GameObject.Find("10 Pearl arcade").GetComponent<MeshFilter>().sharedMesh.vertices.Where(v=>v.y>350).ToArray();
        var contacts=new List<string>{"i\trod tip verts\tseat y\trod length\tstay length\trim hits\tlip hits\tcontacts"};
        var routing=new List<string>{"route\tx\ty\tz"};
        for(int i=0;i<18;i++){
            var prev=BhHanger(i);float length=0;var obs=new HashSet<string>();
            int count=tips.Count(v=>Vector3.Distance(v,BhHanger(i))<1.5f);
            for(int m=1;m<=64;m++){
                var p=BhCable(i,m/64f);
                foreach(var c in Physics.OverlapCapsule(prev,p,1.104f,~0,QueryTriggerInteraction.Ignore)){
                    if(!c.transform.IsChildOf(root.transform)&&!(m==1&&c.name=="10 Pearl arcade")&&!(m>=61&&c.name=="Keel Oculus 2"))obs.Add(c.name+" "+m);
                }
                length+=Vector3.Distance(prev,p);prev=p;
            }
            var b=BhLip(BhSide(i),prev.z,-5);
            string Hit(Vector3 p)=>string.Join(",",Physics.OverlapSphere(p,3,~0,QueryTriggerInteraction.Ignore).Where(c=>!c.transform.IsChildOf(root.transform)).Select(c=>c.name).Distinct());
            contacts.Add($"{i}\t{count}\t{bhSeats[i].y:F2}\t{Vector3.Distance(BhHanger(i),BhFoot(i)):F2}\t{length:F2}\t{Hit(prev)}\t{Hit(b)}\t"+string.Join("|",obs));
            foreach(var v in new[]{BhFoot(i),BhHanger(i),prev,b})routing.Add($"{i}\t{v.x:F2}\t{v.y:F2}\t{v.z:F2}");
        }
        File.WriteAllLines(BhOut+"/Pins.tsv",contacts);
        File.WriteAllLines(BhOut+"/Rig.tsv",routing);
        var line=new List<string>{"section\tend x\tend y\tend z\tspan\tlength\tobstructions"};float wire=0;
        for(int j=0;j<5;j++){
            var obs=new HashSet<string>();var prev=WsWire(j,0);float length=0;
            for(int m=1;m<=48;m++){
                var p=WsWire(j,m/48f);
                foreach(var c in Physics.OverlapCapsule(prev,p,.21f,~0,QueryTriggerInteraction.Ignore))
                    if(c.transform.IsChildOf(root.transform))obs.Add(c.name);
                prev=WsWire(j,(m-1)/48f);length+=Vector3.Distance(prev,p);prev=p;
            }
            var ctr=WsWingCentre(j);float r=wsRadii[j];
            foreach(var c in Physics.OverlapSphere(ctr,r*1.04f,~0,QueryTriggerInteraction.Ignore))
                if(c.transform.IsChildOf(root.transform))obs.Add(c.name);
            wire+=length;lineBad+=obs.Count;
            line.Add($"{j+1}\t{prev.x:F2}\t{prev.y:F2}\t{prev.z:F2}\t{r*2:F2}\t{length:F2}\t"+string.Join("|",obs));
        }
        report.Add($"{wire:F2} m of wire   {lineBad} Bridle contacts");
        File.WriteAllLines(BhOut+"/Flight.tsv",line);
        var fs=root.GetComponentsInChildren<MeshFilter>();
        var low=fs.Where(f=>f.name==FarTag).ToArray();var high=fs.Except(low).ToArray();
        report.Add($"{high.Length} near or fixed meshes, {low.Length} distant meshes");
        report.Add($"Near {high.Sum(f=>ReachCount(f.sharedMesh))} triangles, far including fixed {low.Concat(high.Where(f=>!f.GetComponent<LODGroup>())).Sum(f=>ReachCount(f.sharedMesh))}");
        File.WriteAllLines(BhOut+"/Walk.txt",report);
        var rail=new List<string>();Clearance(SaltLine(),rail);
        File.WriteAllLines(BhOut+"/Track.txt",rail);

        BhCompare("After");BhShots();
    }
    static void BhShots(){
        HazePhotos("Walk",BhOut,s=>{
            void V(string name,int j,float x,float z,float u,float v,float y=1.61f,float angle=72)=>s(name,BhPoint(j,x,z,1.61f),BhPoint(j,u,v,y),angle);
            V("01 The threshold",1,.1f,0,25,0,2);
            V("02 Falling road",1,29,1,90,-2);
            V("03 Arrival",1,112,0,120,1,1.5f,87);
            V("04 Eastward",0,281,0,305,-2);
            V("05 The first dial",0,288,.19f,288,-2.46f,1.06f,52);
            V("06 The far side",0,335,-2,170,1,-6,57);
            V("07 Rain gate",0,143,1,163,1,2,80);
            V("08 The north draw",2,2,-.4f,45,0);
            V("09 Beneath the collector",2,80,.71f,88,1,4);
            V("10 Rain gallery",4,17,.5f,33,0);
            V("11 At the bench",4,26,-.91f,31,2,1.75f);
            s("12 Looking out",BhPoint(4,31.5f,-3.02f,1.63f),BhHub(51,1,-14),71);
            V("13 South draw",3,78,.3f,12,0);
            V("14 Under the ribs",3,37,-1,4,0);
            V("15 The brass walk",0,224,1.6f,244,-2,1,61);
            s("16 West in profile",P(-113,437,-296),BhHub(175,2,-4),68);
            s("17 The full bridle",P(142,729,-324),P(4,370,-91),68);
            s("18 Looking through",P(-37,302,-34),BhHub(138,-10,-3),67);
            s("19 A pair of pins",P(32,341,-238),BhHub(240,0,-11),60);
            s("20 Hanger feet",bhSeats[8]+P(-11,7,13),bhSeats[8],64);
            s("21 East fan",P(542,489,-330),BhHub(18,0,-16),74);
            s("22 Under the eaves",P(-189,439,-166),BhGutter(8),74);
            s("23 From the road",ByWalk(-410,0,1.64f),BhPoint(1,48,1,3),75);
            s("24 Inside the circle",BhHub(31,-2.92f,1.63f),P(72,238,-89),83);
        },24);
    }

 }
}
