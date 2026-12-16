using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string InlOut=SfOut+"/Inlay", InlRoot="Inlay - the five growing rooms";
    readonly List<string> inlReport=new List<string>{"part\tlevel\tvertices\ttriangles"};
    readonly List<string> inlOld=new List<string>{"gameobject\trenderer\tname\tposition"};
    readonly Color[] inlDyes={GcMat("247A79",4),GcMat("235673",4),GcMat("AC4D31",4),GcMat("247666",4),GcMat("3D6086",4)};
    bool inlFar;
    void InlPair(string label,Vector3 pivot,Action fn,Material coat,float reach=39){
        MeshFilter near=null;
        foreach(bool low in new[]{false,true}){
            inlFar=low;
            fn();
            int n=verts.Count;
            if(n==0||colors.Count!=n||normals.Count!=n)throw new Exception("Empty inlay "+label);
            for(int i=0;i<n;i++)verts[i]-=pivot;
            Mesh m=WorksMesh("Inlay "+(low?"far ":"")+label);
            inlReport.Add($"{label}\t{(low?"far":"near")}\t{n}\t{ReachCount(m)}");
            if(!low)near=Mount(root,m,coat,pivot).GetComponent<MeshFilter>();
            else{
                if(ReachCount(m)>=ReachCount(near.sharedMesh))throw new Exception("No reduction "+label);
                var g=AddDistant(near,m);var l=g.GetLODs();
                l[0].screenRelativeTransitionHeight=Clamp(g.size/(reach*2.2f),.032f,.62f);g.SetLODs(l);
            }
        }
    }
    void InlFlat(Vector3 p,float w,float d,Color tint){
        var x=X*(w*.5f);var z=Z*(d*.5f);
        Face(p-x-z,p-x+z,p+x+z,p+x-z,tint);
    }
    void InlFloor(Transform tr,int id){
        var c=tr.position+Y*tr.lossyScale.y*.5f;
        float w=tr.lossyScale.x,d=tr.lossyScale.z;
        int nx=RoundToInt(w*2),nz=RoundToInt(d*2);
        Color hue=inlDyes[id%5],baseCol=GcMat("CBB69A",4);
        var top=c+Y*.006f;
        if(inlFar){
            InlFlat(top,w,d,baseCol);
            foreach(int s in sides){
                InlFlat(top+X*(s*(w*.5f-.24f))+Y*.009f,.46f,d,hue);
                InlFlat(top+Z*(s*(d*.5f-.24f))+Y*.009f,w-.94f,.46f,hue);
            }
        }else{
            InlFlat(c+Y*.002f,w,d,GcMat("554D42",4));
            for(int j=0;j<nz;j++)for(int i=0;i<nx;i++){
                int edge=Min(Min(i,nx-1-i),Min(j,nz-1-j));
                var p=top+P((i+.5f)*w/nx-w*.5f,0,(j+.5f)*d/nz-d*.5f);
                float f=.53f+.26f*Sin(i*7.36f+j*.83f+id)+.19f*Cos(j*9.42f-i*.15f);
                var col=edge==0?Color.Lerp(hue,wtInk,.4f*f):Color.Lerp(GcMat("AF987E",4),GcMat("E8D7B9",4),f);
                if(edge>0 && ((i+j)&1)==0)col=Color.Lerp(col,baseCol,.35f);
                InlFlat(p,w/nx-.008f,d/nz-.008f,col);
                if(edge!=0)continue;
                float r=(i+j)%2==0?.112f:.064f;
                var q=p+Y*.002f;Face(q-X*r,q+Z*r,q+X*r,q-Z*r,wtMilk);
            }
            foreach(int s in sides){
                InlFlat(top+X*(s*(w*.5f-.50f))+Y*.004f,.037f,d-.97f,ctGold);
                InlFlat(top+Z*(s*(d*.5f-.50f))+Y*.004f,w-.97f,.037f,ctGold);
            }
        }
        // Shell-shaped pavement in a spiral of individually laid faience ribs. Each house adds one count mark.
        if(id>=5)return;
        float radius=id==1?1.37f:1.63f;
        var o=top+Y*.004f;
        int n=inlFar?24:72;
        Vector3 M(int i,float u,float t=0){
            float a=PI*2*(i+t)/n;
            float r=radius*u*(.89f-.095f*Cos(a)+.056f*Sin(a*6));
            return o+(X*Cos(a+id*.63f+u*.47f)+Z*Sin(a+id*.63f+u*.47f))*r;
        }
        for(int j=0;j<n;j++){
            int row=inlFar?1:5;
            for(int k=0;k<row;k++){
                float r=k==0?0:k==1?.24f:k==2?.70f:k==3?.81f:.925f;
                float t=inlFar||k==4?1:k==0?.24f:k==1?.70f:k==2?.81f:.925f;
                Color tint=inlFar?hue:k==4?ctGold:k==3?wtInk:k==2?(j%4==0?hue:wtMilk):k==1?(j%6==0?wtMilk:j%6==1?wtBlue:hue):ctGold;
                Face(M(j,r),M(j+1,r),M(j+1,t),M(j,t),tint);
            }
        }
        if(!inlFar)for(int k=0;k<=id;k++){
            var p=o+X*((k-.5f*id)*.123f)+Y*.0018f;
            InlFlat(p,.068f,.205f,wtInk);
        }
    }
    void InlLight(Vector3 p,bool glass){
        var o=P(p.x,0,p.z);int n=inlFar?6:12;
        if(glass){
            Drum(p-Y*.205f,p+Y*.035f,.092f,.157f,wtMilk,n,false);
            Drum(p+Y*.035f,p+Y*.198f,.157f,.129f,wtMilk,n,false);
            return;
        }
        Drum(o,p-Y*.198f,.067f,.052f,wtInk,n);
        Drum(o,o+Y*.117f,.157f,.121f,ctOld,n);
        Drum(p-Y*.322f,p-Y*.191f,.049f,.121f,ctGold,n);
        Drum(p+Y*.193f,p+Y*.222f,.244f,.242f,wtInk,n);
        Drum(p+Y*.222f,p+Y*.325f,.242f,.075f,ctJade,n);
        Drum(p+Y*.325f,p+Y*.375f,.058f,.032f,ctGold,n);
        if(inlFar)return;
        foreach(float h in new[]{.123f,.21f,p.y-.353f})Drum(o+Y*h,o+Y*(h+.031f),.083f,.082f,ctGold,10);
        GcRing(p+Y*.034f,Y,.17f,.028f,.014f,ctGold,12);
        GcRing(p+Y*.222f,Y,.246f,.018f,.048f,ctGold,12);
        for(int i=0;i<6;i++){
            var a=Horiz(i*PI/3);
            var knee=p+a*.164f+Y*.035f;
            Bar(p-Y*.204f+a*.099f,knee,.012f,wtInk,5);
            Bar(knee,p+Y*.205f+a*.149f,.012f,wtInk,5);
        }
        GcRing(p+Y*.416f,Z,.057f,.022f,.016f,ctGold,10);
    }
    void InlBench(Transform t){
        var c=t.position;float len=t.lossyScale.x;float s=Sign(c.z-1);
        if(inlFar){Block(c,len,.18f,.72f,gcOak);Block(c+P(0,.37f,s*.32f),len,.56f,.12f,wtBlue);return;}
        for(int j=-2;j<=2;j++){
            Block(c+P(0,.044f,j*.142f),len,.091f,.134f,j%2==0?gcOak:gcCedar);
            foreach(int end in sides)Drum(c+P(end*(len*.5f-.27f),.088f,j*.142f),c+P(end*(len*.5f-.27f),.094f,j*.142f),.016f,.016f,ctGold,6);
        }
        foreach(int e in sides){
            Block(c+P(0,-.043f,.295f*e),len,.098f,.08f,gcDark);
            var p=c+P(e*(len*.5f-.27f),0,s*.314f);
            Block(p+Y*.252f,.087f,.86f,.09f,wtInk);
            Drum(p+Y*.678f,p+Y*.734f,.071f,.036f,ctGold,8);
        }
        for(int j=0;j<4;j++)Block(c+P(0,.16f+j*.14f,s*.32f),len,.128f,.097f,j==3?gcOak:wtBlue);
        for(int j=-2;j<=2;j++){
            var q=c+P(j*.27f,.437f,s*.256f);
            GcRing(q,Z,.048f,.021f,.012f,ctGold,10);
        }
    }
    // Two brass sieves nest on a pad. Shallow wells show the change of gauge.
    void InlSieve(Vector3 o,int stack,float size){
        int n=inlFar?8:22;
        Drum(o,o+Y*.018f,size*.87f,size,ctOld,n);
        if(inlFar){Drum(o+Y*.018f,o+Y*(.07f+stack*.031f),size,size,ctGold,n);return;}
        for(int k=0;k<stack;k++){
            var p=o+Y*(.052f+k*.031f);float r=size-k*.009f;
            GcRing(p,Y,r,.073f,.011f,k%2==1?ctOld:ctGold,n);
            GcRing(p+Y*.035f,Y,r+.004f,.011f,.016f,ctIvory,n);
        }
        var floor=o+Y*(.031f*(stack-1)+.031f);
        float a=size-(stack-1)*.009f;
        Drum(floor-Y*.013f,floor,a-.004f,a-.004f,ctOld,n);
        for(int r=1;r<=3;r++){
            int jmax=6*r;
            for(int j=0;j<jmax;j++){
                var p=floor+Horiz(PI*2*(j+.26f*r)/jmax)*a*.244f*r;
                var u=X*(a*.072f);var v=Z*(a*.072f);
                if(r==1&&j%2==1)InlBead(p,a*.096f,wtMilk);
                else{
                    p+=Y*.0018f;
                    Face(p-u,p+v,p+u,p-v,wtInk);
                }
            }
        }
    }
    void InlBead(Vector3 q,float s,Color col){
        Drum(q,q+Y*s,.45f*s,s,col,7,false);
        Drum(q+Y*s,q+Y*(1.74f*s),s,.61f*s,col,7,false);
        Drum(q+Y*(1.74f*s),q+Y*(2*s),.61f*s,.14f*s,wtMilk,7,false);
    }
    void InlScale(Vector3 o,Vector3 outwards){
        Drum(o,o+Y*.064f,.16f,.122f,ctOld,12);
        Bar(o,o+Y*.764f,.023f,ctGold);
        var cross=o+Y*.677f-outwards*.092f;
        Bar(o+Y*.677f,cross,.031f,ctOld);
        Bar(cross-Z*.434f,cross+Z*.434f,.017f,ctGold,6);
        Drum(cross-outwards*.033f,cross+outwards*.029f,.055f,.055f,wtInk,10);
        foreach(int e in sides){
            var q=cross+Z*(e*.34f);var pan=q-Y*.39f;
            Drum(pan-Y*.059f,pan,.077f,.151f,ctGold,14);
            if(inlFar)continue;
            for(int i=0;i<3;i++)Bar(q,pan+Horiz(2*PI*i/3)*.149f,.0048f,ctOld,4);
            if(e==1){
                for(int j=0;j<6;j++)InlBead(pan+Horiz(1.0472f*j)*.062f,.027f,wtMilk);
            }else{
                Drum(pan,pan+Y*.053f,.064f,.055f,ctBlack,8);
                GcRing(pan+Y*.078f,Z,.031f,.012f,.01f,ctGold,10);
            }
        }
    }
    void InlCoil(Vector3 p,float r,Color dye){
        Drum(p,p+Y*.034f,r,r,ctOld,10);
        Drum(p+Y*.034f,p+Y*.199f,.74f*r,.74f*r,dye,12);
        Drum(p+Y*.199f,p+Y*.225f,r,r,gcOak,10);
        if(inlFar)return;
        for(int j=0;j<6;j++)GcRing(p+Y*(.047f+j*.025f),Y,.77f*r,.009f,.009f,wtMilk,10);
        GcRing(p+Y*.245f,Y,r*.294f,.04f,r*.08f,ctOld,8);
    }
    void InlRack(Vector3 c,int id,int sign){
        var x=X*sign;var dye=inlDyes[id];int n=inlFar?6:12;
        Vector3 At(float z,float h,float u=0)=>c+Z*z+Y*h+x*u;
        // Drain lips and slip fronts wrap the old solid bed, clear of the culture cords.
        Block(At(0,.34f),.721f,.68f,6.207f,wtInk);
        Block(At(0,.624f),.776f,.107f,6.245f,ctOld);
        Block(At(0,.104f),.747f,.142f,6.215f,gcDark);
        for(int j=-3;j<=3;j++){
            var p=At(.866f*j,.371f,-.368f);
            Block(p,.032f,.343f,.81f,j==0?gcOak:dye);
            if(inlFar)continue;
            var k=p+Y*.06f-x*.027f;
            Block(k,.031f,.086f,.221f,ctOld);
            Block(k-x*.018f,.016f,.041f,.156f,wtMilk);
            GcRing(k-Y*.106f,x,.049f,.016f,.011f,ctGold,10);
            Drum(k-Y*.064f,k-Y*.064f-x*.039f,.016f,.012f,ctGold,7);
        }
        Block(At(0,.691f),.81f,.028f,6.215f,gcOak);
        // Draw the nursery cloth back from the return landing. The last string stays open below the rail.
        float hoodEnd=id==0?1.24f:2.91f;
        foreach(int e in sides){
            var p=At(2.91f*e,.701f);
            Drum(p,At(2.91f*e,2.996f),.107f,.079f,wtBlue,n);
            Drum(p,p+Y*.137f,.144f,.116f,ctGold,n);
            float post=e<0?-2.91f:hoodEnd;
            if(e==1&&id==0){
                Drum(At(post,2.882f),At(post,3.01f),.131f,.102f,ctGold,n);
                Bar(At(post+.46f,2.88f),At(post,3.305f,-.492f),.033f,ctOld,n);
            }
            Bar(At(post,2.798f),At(post,3.561f,-.74f),.038f,ctOld,n);
            Bar(At(post,2.798f),At(post,3.561f,.62f),.038f,ctOld,n);
        }
        Block(At(0,2.82f),.208f,.19f,5.984f,gcDark);
        Block(At(0,2.84f,-.109f),.027f,.085f,6.021f,ctGold);
        // Striped rain hood, held between two ridge poles. The loose hem follows the timber bay spacing.
        Bar(At(-2.96f,3.567f,-.74f),At(hoodEnd+.05f,3.567f,-.74f),.04f,ctOld,n);
        Bar(At(-2.96f,3.567f,.62f),At(hoodEnd+.05f,3.567f,.62f),.04f,ctOld,n);
        int steps=inlFar?12:36,sideSteps=inlFar?2:6;
        for(int j=0;j<steps;j++){
            float span=hoodEnd+2.91f;
            float a=span*j/steps-2.91f,b=span*(j+1)/steps-2.91f;
            Vector3 Top(float z,float t)=>At(z,3.567f-.305f*Sin(t*PI)-.067f*Cos(.54f*z),-.74f+t*1.36f);
            Color cloth=GcMat(id==2?"BA5728":id==3?"28716D":id==4?"395484":id==0?"317D79":"25628C",7);
            Color paint=(j*12/steps)%4==0?GcMat("E8CD96",7):cloth;
            for(int i=0;i<sideSteps;i++){
                float u=(float)i/sideSteps,v=(i+1f)/sideSteps;
                var f=Top(a,u);var g=Top(b,u);var h=Top(b,v);var l=Top(a,v);
                Face(f,g,h,l,paint);Face(l,h,g,f,paint);
            }
            var m=Top(a,0);var q=Top(b,0);
            Vector3 Hem(float z)=>At(z,3.248f+.061f*Cos((z+2.91f)*(24*PI/span)),-.772f);
            var low=Hem(a);var high=Hem(b);
            Face(m,low,high,q,paint);Face(q,high,low,m,paint);
            if(!inlFar)Bar(low,high,.015f,ctGold,5);
        }
        // Keep items below the lowest young shells. The balance sits in front on a bracket table.
        for(int j=-2;j<=2;j++){
            float z=1.044f*j;var q=At(z,.709f,-.132f);
            if(j==0&&id==3&&sign==1)continue;
            if(id==0||id==2&&j<0){
                Block(q+Y*.026f,.344f,.052f,.746f,gcDark);
                if(!inlFar){
                    foreach(int t in sides)Block(q+x*(t*.169f)+Y*.077f,.025f,.083f,.746f,gcCedar);
                    for(int k=0;k<7;k++)for(int h=0;h<2;h++){
                        var centre=q+Y*.053f+x*(h*.131f-.066f)+Z*((k-3)*.096f+.01f*Sin(k*5+h));
                        InlBead(centre,.019f+.004f*((k+h+8)%5),h==1?ctIvory:wtMilk);
                    }
                }
            }else if(id==1||id==4&&j<1){
                foreach(int t in sides)InlCoil(q+Z*(t*.214f),.134f-.014f*j,t==1?dye:gcBrick);
            }else if(id==3&&sign==1||id==4){
                InlSieve(q,1+(j+3)%3,.213f);
            }else {
                Drum(q,q+Y*.112f,.111f,.149f,dye,10);
                if(!inlFar){
                    GcRing(q+Y*.122f,Y,.151f,.024f,.022f,ctIvory,12);
                    for(int i=0;i<5;i++)Bar(q+Y*.109f,q+Y*(.226f+.01f*i)+Z*((i-2)*.076f)-x*.167f,.013f,gcOak,5);
                }
            }
        }
        if(id==3&&sign==1){
            var o=At(0,.707f,-.607f);
            Block(o,.521f,.068f,1.81f,gcOak);
            foreach(int e in sides)Beam(o+Z*(e*.73f),At(e*.73f,.208f,-.37f),.058f,.058f,ctOld);
            InlScale(o+Y*.034f,x);
            foreach(int e in sides)InlSieve(o+Y*.034f+Z*(.673f*e),e==1?5:1,.19f);
        }
        if(inlFar)return;
        for(int j=-2;j<=2;j++){
            var q=At(1.035f*j,2.82f,-.156f);
            Block(q,.064f,.159f,.57f,wtInk);
            for(int r=0;r<=id;r++)Block(q-x*.036f+Z*((r-id*.5f)*.081f),.018f,.098f,.037f,ctIvory);
        }
    }
    void InlView(string folder){
        HazePhotos(folder,InlOut,shot=>{
            int index=0;
            void V(string name,Vector3 q,Vector3 aim,float f=69)=>shot((++index).ToString("00")+" "+name,q,aim,f);
            V("Causeway",P(19,1.61f,25),P(30,1.45f,25),67);
            V("Glass",P(37.21f,1.43f,25.56f),P(38,1.2f,26.46f),53);
            V("First bed",P(74.86f,1.61f,-7),P(69,1.3f,-7.5f));
            V("Seed",P(69.21f,1.27f,-7.69f),P(68.04f,.74f,-6.83f),59);
            V("Upstairs",P(69.12f,3.96f,-4.05f),P(69.22f,.38f,-7.46f),77);
            V("Cord",P(86,1.61f,6.22f),P(83,1.32f,9.12f));
            V("Fork",P(86,1.61f,7),P(89,1.39f,7),81);
            V("Rinsing",P(97.55f,1.61f,24.91f),P(103.1f,1.4f,25.1f),74);
            V("From the stair",P(99.61f,3.401f,28.06f),P(101,.34f,25),80);
            V("Two tables",P(116,1.61f,-2.28f),P(116,1.17f,-7.38f),83);
            V("Balance",P(116.83f,1.564f,-6.7f),P(118.4f,.987f,-7.06f),56);
            V("Measures",P(117.63f,1.203f,-7.28f),P(118.49f,.869f,-6.48f),54);
            V("Last rack",P(127,1.61f,8.2f),P(128,1.61f,6.3f),74);
            V("The wait",P(131,1.61f,7.35f),P(131.93f,1.04f,12.46f));
            V("From the seat",P(131,1.14f,12.93f),P(131.33f,1.18f,7.2f),79);
            V("Rain",P(131,1.61f,2.34f),P(131,2.68f,9),63);
            V("From above",P(110,18,3),P(99,.4f,10),70);
            V("Sound Line",P(87,2.59f,40.05f),P(86,2.16f,20),64);
        },18);
    }
    void InlInstall(Transform quay,Material coat){
        Transform[] Parts(string label,int count){
            var list=quay.Cast<Transform>().Where(t=>t.name==label&&t.gameObject.activeInHierarchy).OrderBy(t=>t.position.x).ToArray();
            if(list.Length!=count)throw new Exception($"Count {label} {list.Length}");
            return list;
        }
        var hide=new List<MeshRenderer>();
        void Replace(Transform t){
            var r=t.GetComponent<MeshRenderer>();
            if(!r)throw new Exception("No source "+t.name);
            hide.Add(r);
            inlOld.Add($"{GlobalObjectId.GetGlobalObjectIdSlow(t.gameObject).targetObjectId}\t{GlobalObjectId.GetGlobalObjectIdSlow(r).targetObjectId}\t{t.name}\t{CxStr(t.position)}");
        }
        var names=new[]{"Seed nursery","Shell walk","Shell three","Fourth cultivation bed","Last cultivation bed","East turn","South landing","Grafting wharf","Cultivation crossroad","Crane wharf"};
        var floors=names.Select(s=>Parts(s,1).Single()).ToArray();
        for(int i=0;i<5;i++){
            int id=i;
            var t=floors[i];var p=BedV(i);
            if((p-t.position).magnitude>.17f||!t.GetComponent<BoxCollider>())throw new Exception("Bed slab "+i);
            InlPair("Pavement "+(i+1),p,()=>InlFloor(t,id),coat);
        }
        for(int i=5;i<10;i++){
            int id=i;var f=floors[i];
            InlPair("Landing "+(i-4),f.position,()=>InlFloor(f,id),coat);
        }
        foreach(var bed in Parts("Growing bed",6)){
            int id=RoundToInt((bed.position.x-71)/15f);
            var p=BedV(id);var sign=bed.position.x<p.x?-1:1;
            if(Abs(bed.position.z-p.z)>.001f||Abs(bed.position.x-p.x-3.12f*sign)>.001f)throw new Exception("Rack "+id);
            var c=bed.position-Y*bed.position.y;
            InlPair("Rack "+(id+1)+(sign<0?" west":" east"),c,()=>InlRack(c,id,sign),coat);
            Replace(bed);
        }
        foreach(string name in new[]{"Rack upright","Drying frame","Lamp standard","Rain cap","Backrest"})
            foreach(var t in Parts(name,name=="Rack upright"?12:name=="Drying frame"?6:name=="Backrest"?2:15))Replace(t);
        var seats=Parts("Seat",2);
        foreach(var t in seats){
            Replace(t);
            InlPair("Seat "+RoundToInt(t.position.x),t.position,()=>InlBench(t),coat);
        }
        var lamps=Parts("Porcelain shade",15);
        foreach(var t in lamps)Replace(t);
        foreach(var row in lamps.GroupBy(t=>FloorToInt(t.position.x/44))){
            var parts=row.ToArray();var p=parts[0].position;
            var glass=parts[0].GetComponent<MeshRenderer>().sharedMaterial;
            if(parts.Any(t=>t.GetComponent<MeshRenderer>().sharedMaterial!=glass)||!glass)throw new Exception("Lamp materials");
            foreach(bool lit in new[]{false,true}){
                InlPair((lit?"Glass ":"Standard ")+row.Key,p,()=>{foreach(var t in parts)InlLight(t.position,lit);},lit?glass:coat,55);
            }
        }
        if(hide.Count!=73||hide.Distinct().Count()!=73)throw new Exception("Inlay renderer list "+hide.Count);
        foreach(var r in hide)r.enabled=false;
        File.WriteAllLines(InlOut+"/Source.tsv",inlOld);File.WriteAllLines(InlOut+"/Parts.tsv",inlReport);
    }
    [MenuItem("Tools/Nightjar/Fit Inlay")]
    static void InlFit(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=SfScene&&s.path!=QuScene)throw new Exception("Open Trials or Spatfall");
        if(s.path!=SfScene)s=EditorSceneManager.OpenScene(SfScene);
        if(s.path!=SfScene||!GameObject.Find("/"+CtRoot))throw new Exception("Missing Cantor");
        var k=new Keelhouse();
        var quay=GameObject.Find("/Nightjar - Lockwater/Orchard - cultivation walk").transform;
        var coat=AssetDatabase.LoadAssetAtPath<Material>(WtDir+"/Watch.mat");
        if(!coat||!quay)throw new Exception("Missing Watch or quay");
        Directory.CreateDirectory(InlOut);
        string backup="Library/NightjarReview/Spatfall before Inlay "+DateTime.UtcNow.Ticks+".unity";
        File.Copy(SfScene,backup);
        var prior=GameObject.Find("/"+InlRoot);
        if(prior&&File.Exists(InlOut+"/Short hood.txt")&&File.ReadAllText(InlOut+"/Short hood.txt")==File.GetLastWriteTimeUtc(SfScene).Ticks.ToString()){CxLog("Inlay already fitted");return;}
        if(!prior){
            File.WriteAllText(InlOut+"/Original.txt",backup);
            k.InlView("Before");
        }
        CxLog("Inlay baseline");
        k.root=new GameObject(InlRoot).transform;
        try{k.InlInstall(quay,coat);}
        catch{Object.DestroyImmediate(k.root.gameObject);throw;}
        if(prior)Object.DestroyImmediate(prior);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save Inlay");
        CxCheck();k.InlView("After");File.WriteAllText(InlOut+"/Short hood.txt",File.GetLastWriteTimeUtc(SfScene).Ticks.ToString());CxLog("Inlay complete");
    }
 }
}
