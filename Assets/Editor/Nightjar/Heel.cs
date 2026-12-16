using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // The original blunt drum is the outside of the housing. Machine space is cut
    // inside it so that the service and daylight openings work from either side.
    void HollowHeel(){
        var datum=Pivot(25);
        var volume=new VoidSpace(datum-X*46.2f,datum+X*46.2f,46.2f,30,107);
        volume.cuts.Clear();volume.pivot=datum;
        volume.Plane(Y,107);volume.Plane(-Y,30);
        for(int i=0;i<48;i++)volume.Plane(Rad(PI*i/24),46);
        var through=new VoidSpace(datum+X*34,datum+X*73,3.53f,1.17f,5.98f);
        var sea=new VoidSpace(datum+X*15-Z*31,datum+X*15-Z*70,7.14f,22,69);
        var north=new VoidSpace(datum+X*15+Z*31,datum+X*15+Z*70,7.14f,22,69);
        const string name="09  Tow gate and paired derricks";
        var body=GameObject.Find(Root+"/"+name).GetComponent<MeshFilter>();
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/"+name+".asset");
        BoreBatch(body,source,new List<VoidSpace>{volume,through,sea,north},"West Heel cut housing");
        for(int k=0;k<96;k++){
            float a=k*3.75f,b=a+3.75f;
            Vector3 Pt(float t,float y)=>AtGate(t,43.9f,y);
            foreach(float low in new[]{-5f,9,23,37,51,65,79,93,107,121}){
                Face(Pt(a,low),Pt(b,low),Pt(b,low+14),Pt(a,low+14),Color.Lerp(slate,stone,R(.18f,.46f)));
                Beam(Pt(a,low),Pt(b,low),.64f,.75f,deep);
            }
            if(k%4==0)Beam(AtGate(a,43,-4),AtGate(a,43,131),1.53f,1.66f,gun);
        }
        var metal=WorksMesh("Heel blank");
        var m=Mount(root,metal,FinishMat(1,3),Vector3.zero,true);
        BoreBatch(m.GetComponent<MeshFilter>(),metal,new List<VoidSpace>{through,sea,north},"West Heel drum");
        m.name="West Heel drum";
        for(int j=0;j<24;j++){
            var a=AtGate(15*j,44,129);
            Beam(a,Pivot(126),1.36f,2.03f,gun);
            Beam(a-Y*9,Pivot(119),.81f,.88f,bronze);
        }
        Drum(Pivot(130),Pivot(131),44.7f,44.7f,stone,48);
        foreach(int s in sides){
            Vector3 Pt(float x,float y,float z)=>datum+P(x,y-25,s*z);
            for(int j=0;j<2;j++){
                float x=j==0?7.92f:22.04f;
                var a=Pt(x,3,37.4f);var b=Pt(x,3,j==0?56.9f:52.33f);
                Beam(a+Y*45.5f,b+Y*45.5f,.34f,91,stone);
                Beam(a,a+Y*91,.62f,.73f,bronze);
            }
            foreach(float y in new[]{3f,94}){
                Face(Pt(7.92f,y,37.4f),Pt(7.92f,y,56.9f),Pt(22.04f,y,52.33f),Pt(22.04f,y,37.4f),stone);
            }
            for(int j=0;j<5;j++){
                if(s<0&&j==2)continue;
                float x=9.3f+j*2.83f;
                Beam(Pt(x,3,45.7f),Pt(x,94,45.7f),.16f,.254f,gun);
            }
            for(int j=0;j<14;j++){
                Beam(Pt(7.85f,3.22f+j*6.97f,45.7f),Pt(22.17f,3.22f+j*6.97f,45.7f),.4f,.33f,gun);
            }
        }
        FinishPart("Heel ribs and light slots",1,3);
        // The approach runs below the Lark station. There is a handrail on the open part only.
        Block(datum+P(54.4f,-.416f,0),34.72f,.832f,7.02f,stone);
        foreach(int s in sides){
            var a=datum+X*37+Z*3.47f*s;
            Block(a+X*10.04f+Y*2.925f,20.14f,5.85f,.27f,slate);
            Rail(a+X*20,a+X*34.75f);
            for(int j=0;j<=4;j++){
                var q=a+X*(5*j);
                Beam(q,q+Y*5.5f,.42f,.432f,gun);
                Beam(q+Y*5.5f,q+Y*5.5f-Z*s*3.47f,.44f,.42f,gun);
                if(j%2==0)Lantern(q+Y*2.44f-Z*.34f*s,false);
            }
            Beam(a+X*34.51f-Y*.54f,a+X*19-Y*9,.68f,.82f,slate);
        }
        Block(datum+P(47,5.84f,0),20.26f,.256f,7.2f,bone);
        var plate=datum+P(57.68f,4.26f,0);
        Block(plate,.39f,1.59f,9.1f,deep);
        Lettering("WEST HEEL",plate+X*.221f,Z,.881f,cream);
        foreach(int s in sides)Beam(plate+Z*3.46f*s,plate+Z*3.46f*s-Y*4.33f,.23f,.29f,bronze);
        FinishPart("Heel entrance",2,3);
        // Reinforcing collar carries the cut rim around the towpath opening.
        foreach(int s in sides){
            var p=datum+X*57.25f+Z*4.46f*s;
            Block(p+Y*1.71f,1.12f,13.61f,1.32f,bronze);
            Block(p+Y*.24f,1.71f,2.66f,1.84f,gun);
            Block(p+Y*6.64f,1.71f,1.32f,1.84f,gun);
            Beam(p+Y*8.51f,p+Y*10.81f-Z*4.46f*s,.87f,1.07f,bronze);
            for(int j=0;j<5;j++)Bar(p+X*.52f+Y*(1.93f+j*.81f),p+X*.699f+Y*(1.93f+j*.81f),.146f,gilt,6);
            Lantern(p+X*.86f+Y*3.91f,false);
            Beam(p+Y*4.34f,p+X*.96f+Y*4.34f,.126f,.122f,gun);
            var head=datum+X*66+Z*3.42f*s;
            Bar(head,head+Y*1.56f,.081f,gun);
            Lantern(head+Y*1.74f,false);
        }
        FinishPart("Gatehouse trim",2,3,false);
        routes.Add(("Towpath to canteen",new[]{P(202,25,-3254),P(202,25,-3250),AtGate(0,33)}));
        routes.Add(("Lark station to the hatch",new[]{P(202,33,-3298),P(202,33,-3289),P(204.86f,25.032f,-3254),P(204.86f,25,-3250),AtGate(0,33.39f),AtGate(10,33.39f),AtGate(20,33.39f),AtGate(30,33.39f)}));
    }
    void JournalBearing(){
        var p=Pivot(27.4f);
        const float radius=15.4f;
        Drum(Pivot(-5),Pivot(7.24f),10.18f,8.22f,deep,40);
        Drum(Pivot(7.23f),Pivot(19.89f),9.6f,18.51f,gun,48);
        Drum(Pivot(19.8f),Pivot(23.5f),18.5f,18.2f,bronze,64,false);
        Drum(Pivot(23.5f),Pivot(23.5f)+Y*.015f,18.2f,14.86f,brass,64,false);
        Drum(Pivot(22.7f),Pivot(23.44f),17.53f,17.52f,black,64);
        for(int k=0;k<24;k++){
            float a=15*k;
            Beam(AtGate(a,10.08f,7.37f),AtGate(a,18.43f,20.23f),1.4f,1.28f,slate);
            Beam(AtGate(a,18.59f,19.82f),AtGate(a,18.31f,23.52f),.82f,.39f,ochre);
            foreach(float y in new[]{20.53f,22.64f})Bar(AtGate(a,18.39f,y),AtGate(a,18.98f,y),.252f,iron,6);
        }
        FinishPart("Hinge socket",2,3);
        Vector3 Ball(int k,int j,float size=radius){
            float phi=(j-5)*PI/44;
            return p+size*(Y*Sin(phi)+Rad(k*PI/32)*Cos(phi));
        }
        for(int i=0;i<64;i++)for(int j=0;j<24;j++){
            int start=verts.Count;
            Face(Ball(i,j),Ball(i+1,j),Ball(i+1,j+1),Ball(i,j+1),Color.Lerp(H("393C43"),H("5C5450"),.19f+.12f*(i/4%3)+.08f*(j/6%2)));
            for(int k=start;k<verts.Count;k++)normals[k]=(verts[k]-p).normalized;
            if(j==6||j==12||j==19)Beam(Ball(i,j),Ball(i+1,j),.123f,.11f,bronze);
            if(i%4==0){
                Beam(Ball(i,j),Ball(i,j+1),.091f,.101f,iron);
                if(j%6==1)Bar(Ball(i,j),Ball(i,j,radius+.21f),.183f,brass,9);
            }
        }
        Drum(Pivot(40.23f),Pivot(130),6.34f,6.34f,gun,48);
        for(int j=0;j<24;j++)Beam(AtGate(j*15,6.21f,41),AtGate(j*15,6.21f,130),.52f,.87f,slate);
        foreach(float y in new[]{41f,43,52,77,104,118,123})Drum(Pivot(y),Pivot(y+1.36f),7.31f,7.31f,bronze,40);
        FinishPart("Heel ball and fluted post",2,3);
        Loop("Under the cup","Lower air",Pivot(16),8,54,.24f,.69f);
        Loop("Heel bearing","Cable strain",Pivot(34),3,62,.23f,.63f);
    }
    void ThreeGalleries(){
        foreach(int level in new[]{5,25,45}){
            var path=new List<Vector3>();
            for(int i=0;i<72;i++){
                float a=i*5,b=a+5;
                Vector3 At(float angle,float r)=>AtGate(angle,r,level);
                Vector3[] End(float t)=>new[]{At(t,31)-Y*.48f,At(t,37.4f)-Y*.48f,At(t,37.4f),At(t,31)};
                Join(End(a),End(b),stone,new[]{deep,brass,i%8==0?stone:slate,gun});
                bool transfer=level==25?(i==17||i==53):level==5?i==42:i==6;
                if(!transfer&&!(level==25&&(i==35||i==36)))Rail(At(a,31.18f),At(b,31.18f));
                if(level!=25||i>0&&i<71&&(i<3||i>=9)&&i!=58)Rail(At(a,37.16f),At(b,37.16f));
                if(i%3==0){
                    Beam(At(a,31)-Y*.74f,At(a,44)-Y*.74f,.52f,.551f,gun);
                    Beam(At(a,31)-Y*.71f,At(a,43)-Y*5,.373f,.368f,iron);
                    if(level!=25||i>9){
                        var q=At(a,37.08f);
                        Beam(q,q+Y*3.31f,.11f,.122f,gun);
                        Beam(q+Y*3.21f,q+Y*3.21f-Rad(a*Deg2Rad)*1.42f,.17f,.124f,iron);
                        Lantern(q+Y*2.94f-Rad(a*Deg2Rad)*1.28f,false);
                    }
                }
                path.Add(At(a,33.39f));
            }
            path.Add(path[0]);routes.Add(("Socket "+level,path.ToArray()));FinishPart("Heel deck "+level,2,3);
        }
        foreach(int s in sides){
            float a=s<0?90:270;
            float end=a+120;
            // Radius 26 gives a 1 in 2.72 slope. The outer edge of each end landing meets the ring.
            var path=new List<Vector3>();
            for(int k=-1;k<=25;k++){
                float b=a+k*5,y=25+s*20*Clamp01(k/24f);
                path.Add(AtGate(b,26,y));
            }
            path[0]=AtGate(a-5,26,25);path[26]=AtGate(end+5,26,25+s*20);
            for(int j=1;j<path.Count;j++){
                Vector3[] Deck(int k){
                    var d=Rad((a-5+k*5)*Deg2Rad);
                    var p=path[k];return new[]{p-d*1.55f-Y*.443f,p+d*1.55f-Y*.443f,p+d*1.55f,p-d*1.55f};
                }
                var l=Deck(j-1);var r=Deck(j);
                Join(l,r,wood,new[]{iron,copper,plank,iron});
                Rail(l[3],r[3]);if(j!=1&&j!=26)Rail(l[2],r[2]);
                if(j%4==0){
                    var dir=Rad((a-5+j*5)*Deg2Rad);var v=path[j]-Y*.67f;
                    Beam(v-dir*1.46f,v+dir*1.46f,.246f,.411f,iron);
                    var f=Pivot(-4)+dir*26;
                    Bar(f,v,.298f,gun,10);
                    Beam(v-dir*1.43f,v-Y*3,.193f,.226f,bronze);
                    Beam(v+dir*1.43f,v-Y*3,.193f,.226f,bronze);
                }
            }
            foreach(int j in new[]{0,25}){
                float angle=a-5+j*5;float y=path[j].y;
                Vector3[] End(float t)=>new[]{AtGate(t,27.54f,y)-Y*.451f,AtGate(t,31.12f,y)-Y*.451f,AtGate(t,31.12f,y),AtGate(t,27.54f,y)};
                Join(End(angle),End(angle+5),stone);
                Rail(AtGate(angle,27.54f,y),AtGate(angle,31.12f,y));
                Rail(AtGate(angle+5,27.54f,y),AtGate(angle+5,31.12f,y));
                float t=j==0?angle:angle+5;
                Rail(AtGate(t,24.45f,y),AtGate(t,27.54f,y));
            }
            path[0]=AtGate(a-2.5f,26,25);path[26]=AtGate(end+2.5f,26,25+s*20);
            path.Insert(0,AtGate(a-2.5f,33.39f,25));path.Add(AtGate(end+2.5f,33.39f,25+s*20));
            string title=s<0?"Oil run":"Upper run";routes.Add((title,path.ToArray()));
            FinishPart("Heel "+title,0,3);
        }
    }
 }
}
