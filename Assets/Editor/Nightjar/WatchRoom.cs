using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string WtScene="Assets/Scenes/Keelhouse Watch.unity",WtDir=Dir+"/Watch",WtOut=Out+"/Watch",WtRoot="Lockwater night watch";
    static readonly Color wtOak=GcMat("90512E",1),wtInk=GcMat("193635",4),wtMilk=GcMat("FFE3AD",4),wtTin=GcMat("4C696B",2),wtWire=GcMat("B98441",2),wtBlue=GcMat("166D6B",4);
    static Material WtPaint(){
        string p=WtDir+"/Watch.png";
        var imp=(TextureImporter)AssetImporter.GetAtPath(p);
        if(imp==null)throw new Exception("Watch print missing");
        if(!imp.mipmapEnabled||imp.wrapMode!=TextureWrapMode.Clamp||imp.anisoLevel!=7||imp.textureCompression!=TextureImporterCompression.CompressedHQ){
            imp.mipmapEnabled=true;imp.maxTextureSize=2048;imp.wrapMode=TextureWrapMode.Clamp;imp.anisoLevel=7;
            imp.textureCompression=TextureImporterCompression.CompressedHQ;imp.SaveAndReimport();
        }
        var source=AssetDatabase.LoadAssetAtPath<Material>(IpDir+"/Print shop.mat");
        var mat=AssetDatabase.LoadAssetAtPath<Material>(WtDir+"/Watch.mat");
        if(!mat){mat=new Material(source);AssetDatabase.CreateAsset(mat,WtDir+"/Watch.mat");}
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        mat.SetTexture("_Page",tex);mat.SetTexture("_Print",tex);EditorUtility.SetDirty(mat);return mat;
    }
    void WtPrint(Vector3 p,Vector3 r,Vector3 u,int x,int y,int w,int h){
        int i=verts.Count;
        Face(p-r*.5f-u*.5f,p+r*.5f-u*.5f,p+r*.5f+u*.5f,p-r*.5f+u*.5f,GcMat("FFFFFF",10));
        Vector4 uv(float a,float b)=>new Vector4((x+5+a*(w-10))/2048f,1-(y+5+b*(h-10))/2048f,0,0);
        ipUV[i]=uv(0,1);ipUV[i+1]=uv(1,1);ipUV[i+2]=uv(1,0);ipUV[i+3]=uv(0,0);
    }
    void WtLabel(int id,Vector3 p,Vector3 right,float w){
        WtPrint(p,right*w,Y*(w*.26f),512*(id%4),1488+140*(id/4),512,140);
    }
    void WtFrame(Vector3 p,Vector3 right,float w,float h,int x,int y,int width,int height){
        var f=Vector3.Cross(Y,right);
        Beam(p-right*(w*.5f+.059f),p+right*(w*.5f+.059f),.096f,h+.119f,wtOak);
        WtPrint(p+f*.051f,right*w,Y*h,x,y,width,height);
        foreach(int j in sides){
            var a=p+right*(w*.5f+.021f)*j+f*.056f;
            Beam(a-Y*h*.5f,a+Y*h*.5f,.038f,.038f,wtWire);
            Beam(p+Y*(h*.5f+.018f)*j-right*w*.5f+f*.052f,p+Y*(h*.5f+.018f)*j+right*w*.5f+f*.052f,.036f,.033f,wtWire);
            foreach(int k in sides){
                var b=a+Y*(h*.5f+.014f)*k;Drum(b-f*.02f,b+f*.046f,.034f,.024f,wtWire,12);
            }
        }
    }
    void WtJoinery(){
        var rib=GcMat("583723",1);var stain=GcMat("2A5351",1);
        foreach(int e in sides){
            float x=e*4.519f;
            // Wet boots never touch the plaster. Grooved tongue and groove panels cap the lower wall.
            for(int j=0;j<23;j++){
                float z=-11.707f+j*.332f;
                Block(P(x,.451f,z),.081f,.885f,.323f,j%4==0?wtOak:rib);
                Drum(P(x-e*.045f,.78f,z),P(x-e*.05f,.78f,z),.014f,.011f,wtWire,7);
            }
            Block(P(x,.925f,-8),.185f,.109f,7.77f,wtOak);
            Block(P(x-e*.089f,.936f,-8),.024f,.023f,7.73f,wtWire);
            Block(P(x,3.462f,-8),.174f,.148f,7.77f,rib);
            for(int j=0;j<4;j++){
                float z=-11.68f+j*2.477f;
                if(j==0||j==3||e<0&&j==1){
                    Block(P(x,2.249f,z),.127f,2.476f,.128f,rib);
                    Block(P(x,1.078f,z),.158f,.181f,.176f,wtWire);
                }
            }
            Block(P(e*3.22f,.939f,-11.817f),2.65f,.103f,.136f,rib);
            Block(P(e*3.22f,.45f,-11.84f),2.65f,.898f,.102f,wtOak);
            Block(P(e*2.026f,2.24f,-11.81f),.124f,2.62f,.138f,rib);
            // Four brass cowl lamps on the ceiling rails.
            for(int j=0;j<2;j++){
                var q=P(e*2.98f,3.035f,-6.09f-j*4.185f);
                Drum(q+Y*.092f,q+Y*.836f,.019f,.02f,wtWire,10);
                Drum(q+Y*.79f,q+Y*.84f,.105f,.109f,wtInk);
                Drum(q+Y*.24f,q+Y*.32f,.102f,.058f,wtWire,16);
                Drum(q+Y*.09f,q+Y*.243f,.291f,.108f,wtBlue,24);
                GcRing(q+Y*.086f,Y,.302f,.026f,.023f,wtWire,24);
                Drum(q-Y*.066f,q+Y*.098f,.094f,.125f,wtMilk,16);
                Drum(q-Y*.112f,q-Y*.065f,.048f,.095f,ipBone,16);
                GcRing(q-Y*.064f,Y,.115f,.015f,.015f,wtWire,16);
                for(int k=0;k<8;k++){
                    var d=X*Cos(k*PI/4)+Z*Sin(k*PI/4);
                    Beam(q-Y*.092f+d*.093f,q+Y*.082f+d*.155f,.009f,.011f,wtWire);
                }
            }
        }
        // Painted index rings on the original pair of blank meter faces.
        foreach(float x in new[]{-4.1f,-2.56f}){
            var q=P(x,1.22f,-4.959f);
            Drum(q+Z*.013f,q,.202f,.203f,ipPaper,26);
            GcRing(q,-Z,.211f,.028f,.019f,wtWire,26);
            for(int j=0;j<=24;j++){
                float a=(j-12)*PI/19;
                var d=X*Sin(a)+Y*Cos(a);
                Beam(q+d*(j%4==0?.116f:.148f)-Z*.004f,q+d*.177f-Z*.004f,.009f,.009f,j>20?ipWax:wtInk);
            }
            Beam(q-Z*.014f,q+P(x<-3?-.102f:.053f,x<-3?.073f:.126f,-.014f),.009f,.011f,ipWax);
            Drum(q-Z*.018f,q-Z*.024f,.021f,.019f,wtInk,12);
        }
        foreach(float z in new[]{-6.09f,-8.503f,-10.275f}){
            Block(P(0,3.769f,z),9.126f,.147f,.128f,rib);
            foreach(int e in sides)Beam(P(4.419f*e,3.205f,z),P(3.785f*e,3.71f,z),.111f,.117f,wtOak);
        }
        // The bench cushions were cut from different bolts of sailcloth.
        for(int j=0;j<5;j++){
            float z=-9.951f+j*.776f;
            Block(P(3.864f,.545f,z),.586f,.102f,.721f,j%2==0?GcMat("9B481D",7):GcMat("326A62",7));
            foreach(int s in sides){
                Block(P(3.865f,.597f,z+s*.279f),.58f,.005f,.029f,ipBone);
                Block(P(3.568f,.545f,z+s*.279f),.007f,.098f,.029f,ipBone);
            }
        }
        // A narrow pigeonhole rack holds the paper cylinders waiting for a listener.
        Block(P(-3.268f,1.962f,-11.762f),1.94f,1.725f,.203f,rib);
        for(int j=0;j<5;j++)Block(P(-3.268f,1.138f+j*.409f,-11.573f),1.963f,.057f,.453f,wtOak);
        foreach(int e in sides)Block(P(-3.268f+e*.941f,1.953f,-11.565f),.058f,1.699f,.462f,wtOak);
        for(int i=0;i<4;i++)for(int j=0;j<7;j++){
            if((i*4+j*5)%9<2)continue;
            float r=.079f+.023f*Sin(i+j*3);var q=P(-4.027f+.251f*j,1.169f+.409f*i+r,-11.346f-.066f*Cos(j+i));
            Drum(q-Z*.242f,q,r,r,ipPaper,16);
            Drum(q-Z*.113f,q-Z*.054f,r+.004f,r+.004f,i%2==0?wtBlue:ipWax,16);
            GcRing(q,Z,r*.97f,.019f,r*.42f,wtMilk,16);
            Drum(q,q+Z*.005f,r*.46f,r*.46f,rib,12);
        }
        WtLabel(11,P(-3.261f,3.121f,-11.825f),-X,1.535f);
    }
    void WtCabin(){
        WtJoinery();
        WtFrame(P(0,2.21f,-11.69f),-X,3.452f,2.564f,0,0,1280,960);
        WtFrame(P(4.485f,2.294f,-8.311f),-Z,5.624f,1.438f,0,960,2048,528);
        WtFrame(P(-4.487f,2.151f,-7.383f),Z,2.13f,1.244f,1280,512,768,448);
        WtFrame(P(-4.489f,2.063f,-10.231f),Z,1.964f,1.31f,1280,0,768,512);
        WtLabel(3,P(0,3.459f,-4.176f),X,2.058f);
        WtLabel(1,P(0,3.694f,-3.824f),-X,1.125f);
        // Rolls of waxed chart paper, loaded by slipping the axle past the two bronze stops.
        foreach(int side in sides){
            var end=P(-4.328f,1.323f,-7.38f+side*1.07f);
            Beam(end-X*.212f,end+X*.049f,.073f,.103f,wtTin);
            Drum(end-Y*.056f,end+Y*.105f,.056f,.044f,wtWire,12);
        }
        var ax=P(-4.324f,1.415f,-7.38f);
        Drum(ax-Z*1.188f,ax+Z*1.188f,.048f,.048f,wtTin);
        Drum(ax-Z*1.006f,ax+Z*1.006f,.119f,.119f,ipPaper,26);
        WtPrint(ax+X*.048f-Y*.274f,Z*1.985f,-X*.117f+Y*.511f,1280,512,768,200);
        // Ceramics and an open pocket record on the existing table.
        var t=P(2.2f,.784f,-9);
        void Cup(Vector3 p,Color c,float angle){
            var d=X*Cos(angle)+Z*Sin(angle);
            Drum(p,p+Y*.103f,.044f,.057f,c,22,false);
            GcRing(p+Y*.103f,Y,.057f,.006f,.006f,wtMilk,22);
            Drum(p+Y*.059f,p+Y*.087f,.053f,.053f,deep,22);
            Vector3 A(int j)=>p+d*(.05f+.042f*Sin(PI*j/9))+Y*(.058f+.032f*Cos(PI*j/9));
            for(int j=0;j<9;j++)Drum(A(j),A(j+1),.007f,.007f,c,7,false);
        }
        Cup(t+P(-.578f,0,.323f),wtBlue,.06f);Cup(t+P(.44f,0,.289f),wtMilk,-1.1f);
        var flask=t+P(.642f,0,-.346f);
        Drum(flask,flask+.318f*Y,.087f,.089f,wtInk,22);
        for(int k=0;k<5;k++)Drum(flask+Y*(.018f+k*.068f),flask+Y*(.032f+k*.068f),.092f,.092f,wtWire,22);
        Drum(flask+.307f*Y,flask+.38f*Y,.09f,.068f,wtWire,22);
        Drum(flask+.38f*Y,flask+.434f*Y,.065f,.066f,wtMilk,22);
        var book=t+P(.026f,.02f,.037f);
        Block(book,.49f,.034f,.776f,wtInk);
        foreach(int j in sides){
            var leaf=book+P(0,.032f,j*.19f);
            Block(leaf,.464f,.034f,.373f,ipPaper);
            WtPrint(leaf+Y*.018f,Z*.36f,X*.45f,1280,j>0?0:512,768,j>0?512:448);
        }
        Drum(book+P(-.273f,.003f,-.123f),book+P(-.321f,.003f,.198f),.009f,.009f,ipWax,8);
        Drum(book+P(-.321f,.003f,.198f),book+P(-.324f,.003f,.223f),.009f,.001f,ipBone,8);
        // Sounding trumpet, four leather wraps, ear cups and the cable down to the console.
        var c=P(-2.594f,.943f,-4.785f);
        Drum(c,c+Y*.06f,.192f,.164f,wtTin,24);
        Drum(c+Y*.03f,c+Y*.794f,.062f,.058f,wtWire,18);
        var dir=(Y*.45f-Z+X*.24f).normalized;
        var throat=c+Y*.774f+Z*.06f;
        for(int j=0;j<14;j++){
            Vector3 Q(int i)=>throat+dir*i*.049f;
            float R(int i)=>.047f+.291f*Pow(i/14f,3.1f);
            Drum(Q(j),Q(j+1),R(j),R(j+1),j<4?wtTin:wtWire,28,false);
            if(j==13)GcRing(Q(14),dir,R(14),.019f,.026f,wtMilk,28);
        }
        Drum(throat,throat+dir*.077f,.045f,.045f,wtInk,20);
        var peg=P(-4.462f,1.634f,-5.766f);
        Drum(peg-X*.101f,peg+X*.192f,.022f,.022f,wtWire);
        Vector3 Loop(int i)=>peg+X*.132f-Y*.212f+Z*.179f*Cos(PI*i/20)+Y*.239f*Sin(PI*i/20);
        for(int i=0;i<20;i++)Drum(Loop(i),Loop(i+1),.016f,.016f,wtInk,8);
        foreach(int e in sides){
            var ear=Loop(e>0?0:20);
            Drum(ear+Z*e*.018f,ear-Z*e*.025f,.093f,.104f,wtWire,20);
            Drum(ear-Z*e*.025f,ear-Z*e*.063f,.103f,.094f,wtInk,20);
        }
        Vector3 Cable(float s)=>Vector3.Lerp(Loop(0),c+Y*.103f,s)+P(.17f,-.421f,0)*Sin(s*PI);
        for(int j=0;j<22;j++)Drum(Cable(j/22f),Cable((j+1)/22f),.009f,.009f,wtInk,7,false);
    }
    readonly List<string> wtReport=new List<string>{"number\tpost\tbase\tsupport\tfront\tback\tread_out\tread_home"};
    readonly List<(string,Vector3,Vector3)> wtEyes=new List<(string,Vector3,Vector3)>();
    void WtRoute(Material mat){
        int n=0;
        void Signal(string name,Vector3 turn,Vector3 incoming,Vector3 next,float shift,float height=2.39f,int dest=0,int back=1){
            ++n;
            var fwd=(incoming+next).normalized;var across=Vector3.Cross(Y,fwd);
            Vector3 foot=turn+across*shift;string support="";bool valid=false;
            foreach(float correction in new[]{0f,-.134f,.152f,-.246f,.29f,-.362f,.4f,-.617f,.774f,-.795f,.907f,-.891f,1.12f}){
                var q=turn+across*(shift+Sign(shift)*correction);
                if(n==7)q-=Z*2.128f;
                if(!Physics.Raycast(q+Y*.73f,-Y,out var hit,1.533f,~0,QueryTriggerInteraction.Ignore)||hit.normal.y<.8f)continue;
                if(Physics.CheckCapsule(hit.point+Y*.33f,hit.point+Y*(height+.24f),.094f,~0,QueryTriggerInteraction.Ignore))continue;
                valid=true;foot=hit.point;support=hit.collider.name;break;
            }
            if(!valid){wtReport.Add($"{n}\t{name}\t{CxStr(foot)}\tMissing");return;}
            var top=foot+Y*height;
            var panel=top-across*Sign(shift)*.642f;
            Drum(foot-Y*.091f,top+Y*.379f,.047f,.046f,wtInk,12);
            Drum(foot-Y*.024f,foot+Y*.155f,.155f,.129f,wtWire,12);
            foreach(float y in new[]{.27f,.422f,.563f,height-.46f,height+.24f})
                Drum(foot+Y*y,foot+Y*(y+.073f),.051f,.051f,gilt,12);
            Drum(top+Y*.366f,top+Y*.476f,.132f,.027f,wtWire,14);
            Beam(panel-across*1.013f,panel+across*1.013f,.103f,.438f,wtInk);
            Beam(top-Y*.422f,top-across*Sign(shift)*.72f-Y*.221f,.051f,.061f,wtWire);
            foreach(int s in sides){
                var dir=s>0?next:-incoming;var r=across*s;
                var p=panel-fwd*.059f*s;
                WtLabel(s>0?dest:back,p-r*.218f,r,1.523f);
                var arrow=p+r*.766f;
                float turnSign=Vector3.Dot(dir,r);
                var axis=Abs(turnSign)<.25f?Y:r*Sign(turnSign);
                var side=Abs(turnSign)<.25f?r:Y;
                var tip=arrow+axis*.144f;
                if(n==11&&s>0)UArrow(arrow,-r);
                else {
                Beam(arrow-axis*.14f,tip,.046f,.046f,gilt);
                foreach(int e in sides)Beam(tip-axis*.135f+side*(e*.119f),tip,.043f,.043f,gilt);
                }
                // A single brass band below the outward face and a copper one on the return.
                Beam(p-r*.981f-Y*.216f,p+r*.981f-Y*.216f,.038f,.036f,s>0?gilt:ipWax);
            }
            if(n==6||n==11){
                var v=panel-Y*.548f;
                Beam(v-across*1.014f,v+across*1.014f,.103f,.439f,wtInk);
                foreach(int e in sides){
                    var r=across*e;
                    var face=v-fwd*e*.058f;
                    WtLabel(n==6?2:1,face-r*.21f,r,1.513f);
                    var a=face+r*.781f;
                    if(n==11&&e==1)UArrow(a,r);
                    else{
                        var way=n==6?-across:Y;
                        var perp=n==6?Y:across;
                        Beam(a-way*.14f,a+way*.14f,.041f,.041f,gilt);
                        foreach(int d in sides)Beam(a+way*.14f,a+perp*d*.115f,.044f,.044f,gilt);
                    }
                }
            }
            void UArrow(Vector3 a,Vector3 d){
                Beam(a-d*.102f-Y*.137f,a-d*.102f+Y*.056f,.036f,.036f,gilt);
                for(int j=0;j<9;j++){
                    Vector3 Q(int i)=>a-d*.102f*Cos(i*PI/9)+Y*(.056f+.102f*Sin(i*PI/9));
                    Beam(Q(j),Q(j+1),.039f,.039f,gilt);
                }
                var end=a+d*.102f-Y*.121f;
                Beam(a+d*.102f+Y*.057f,end,.039f,.039f,gilt);
                foreach(int e in sides)Beam(end,end+Y*.094f+d*e*.074f,.037f,.037f,gilt);
            }
            var forward=turn-incoming*6.4f+Y*1.61f;
            var reverse=turn+next*6.4f+Y*1.61f;
            if(n==11){forward=P(207,13.31f,59.41f);reverse=P(209.791f,14.137f,59.351f);}
            bool Sight(Vector3 eye)=>!Physics.Linecast(eye,Vector3.MoveTowards(panel,eye,.32f),~0,QueryTriggerInteraction.Ignore);
            wtReport.Add($"{n}\t{name}\t{CxStr(foot)}\t{support}\t{dest}\t{back}\t{Sight(forward)}\t{Sight(reverse)}");
            wtEyes.Add((n.ToString("00")+" "+name,forward,panel));
            wtEyes.Add(((n+20).ToString("00")+" "+name+" return",reverse,panel));
            IpFinish("Sound "+n.ToString("00")+" "+name,foot,mat);
        }
        var diag=(X+Z).normalized;
        Signal("Reeds",P(0,0,17),Z,diag,-1.69f);
        Signal("Turnout",P(9,0,25),diag,X,-1.295f);
        Signal("Grafting",P(48,0,25),X,X,1.218f);
        Signal("Beds",P(87,0,25),X,Z,1.412f);
        Signal("Orchard",P(87,2,68),Z,Z,1.314f);
        Signal("Cloth gate",P(87,5.48f,134),Z,Z,1.538f,3.002f);
        Signal("Seed",P(87,6,160),Z,X,-2.536f,2.811f);
        Signal("Span",P(143,8.27f,160),X,X,-3.627f,2.819f);
        Signal("Gauge",P(207,11,160),X,-Z,-3.411f,2.91f);
        Signal("Footway",P(207,11.39f,103),-Z,-Z,3.819f,2.612f);
        Signal("Platform",P(208.338f,11.72f,52.44f),-Z,-Z,1.804f,2.823f,5,3);
    }
    static void WtPosts(){
        var notes=new List<string>{"station\tmesh\tvertices\tmoved"};
        var decks=Object.FindObjectsOfType<MeshFilter>();
        foreach(var l in File.ReadLines(CxOut+"/Stops.tsv").Skip(1)){
            var fields=l.Split('\t');if(fields[2]!="ramp")continue;
            string title=fields[0].Replace("-street","").Replace("-"," ")+" canopy";
            var point=CxRead(fields[1])+X*1.21f;
            var filter=decks.FirstOrDefault(g=>g.name==title&&g.sharedMesh);
            if(filter==null){notes.Add(title+"\tmissing");continue;}
            var original=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+title+".asset");
            if(!original||filter.sharedMesh.vertexCount!=original.vertexCount){notes.Add(title+"\tcustom");continue;}
            var v=original.vertices;
            var ids=Enumerable.Range(0,v.Length).Where(i=>{
                var d=filter.transform.TransformPoint(v[i])-point;
                return Abs(Abs(d.x)-.066f)<.008f&&Abs(Abs(d.z)-.064f)<.006f&&Abs(d.y-3.532f)<.215f;
            }).ToList();
            var path=WtDir+"/"+title+".asset";
            notes.Add($"{title}\t{path}\t{v.Length}\t{ids.Count}");
            if(ids.Count!=16||ids.Max()-ids.Min()!=44)continue;
            // Stop the post inside the bottom edge of the nameplate. Keep both enamel faces intact.
            foreach(int i in ids)v[i]-=filter.transform.InverseTransformVector(Y*.987f);
            var copy=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!copy){copy=Object.Instantiate(original);copy.name="Watch "+title;AssetDatabase.CreateAsset(copy,path);}
            if(filter.sharedMesh!=original&&filter.sharedMesh!=copy){notes.Add(title+"\texisting override");continue;}
            copy.vertices=v;copy.RecalculateBounds();EditorUtility.SetDirty(copy);
            filter.sharedMesh=copy;EditorUtility.SetDirty(filter);
            foreach(var c in filter.GetComponents<MeshCollider>()){
                if(c.sharedMesh!=original&&c.sharedMesh!=copy)continue;
                c.sharedMesh=copy;EditorUtility.SetDirty(c);
            }
        }
        File.WriteAllLines(WtOut+"/Enamel.tsv",notes);
    }
    void WtPictures(){
        HazePhotos("Room",WtOut,s=>{
            s("01 Arrival",P(0,1.61f,-7),P(0,1.72f,-4.6f),77);
            s("02 Wall chart",P(.1f,1.61f,-8.85f),P(0,2.13f,-11.7f),62);
            s("03 First train",P(.52f,1.6f,-7.14f),P(4.53f,1.91f,-8.275f),63);
            s("04 Watch",P(-1.724f,1.61f,-8.9f),P(-4.587f,1.9f,-8.6f),69);
            s("05 At the receivers",P(-2.2f,1.612f,-6.61f),P(-3.49f,1.323f,-4.834f),65);
            s("06 Handover",P(1.075f,1.563f,-9.28f),P(2.28f,.874f,-9),63);
            s("07 From the window",P(-3.76f,1.58f,-6),P(1.18f,1.54f,-10.27f),74);
            s("08 Coming home",P(.16f,1.603f,2.42f),P(0,1.8f,-4),73);
        },8);
        HazePhotos("Street",WtOut,s=>{foreach(var v in wtEyes)s(v.Item1,v.Item2,v.Item3,59);},wtEyes.Count);
    }
    [MenuItem("Tools/Nightjar/Build Watch")]
    static void WtBuild(){
        HpClean();var scene=SceneManager.GetActiveScene();
        if(scene.path!=QuScene&&scene.path!=CxScene&&scene.path!=WtScene)throw new Exception("Open Trials or Passageways");
        if(scene.path!=WtScene){
            if(File.Exists(WtScene)||!AssetDatabase.CopyAsset(CxScene,WtScene))throw new Exception("Open existing Watch before rebuilding");
            scene=EditorSceneManager.OpenScene(WtScene);
        }else File.Copy(WtScene,"Library/NightjarReview/Watch "+DateTime.UtcNow.Ticks+".unity");
        if(scene.path!=WtScene||!GameObject.Find("/Harbour Arm expansion joint"))throw new Exception("Source scene");
        var previous=GameObject.Find("/"+WtRoot);if(previous)Object.DestroyImmediate(previous);
        var w=new Keelhouse{root=new GameObject(WtRoot).transform};
        WtPosts();var mat=WtPaint();w.WtCabin();w.IpFinish("Night watch instruments",P(0,0,-7),mat);
        Physics.SyncTransforms();w.WtRoute(mat);Physics.SyncTransforms();
        File.WriteAllLines(WtOut+"/Signals.tsv",w.wtReport);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new Exception("Watch save");
        w.WtPictures();CxCheck();
    }
 }
}
