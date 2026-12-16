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
    static Vector3 Fan(float r,float u,float h=0)=>LC(r*Sin(u),r*Cos(u),h);

    void PlayhouseSeats(){
        // Three crescents, a full-depth aisle, and two empty companion bays on the back tier.
        int count=0;
        for(int row=0;row<3;row++){
            float r=4.56f+row*2.16f,foot=row*.198f;
            foreach(int s in sides){
                int n=4+row;
                float angle=Asin(1.09f/r);
                float step=(.935f-angle)/n;
                for(int k=0;k<n;k++){
                    float u=s*(angle+step*(k+.5f));
                    bool bay=row==2&&k==2;
                    float seatWidth=step*r;
                    void Slice(float a,float b,float lo,float hi,float width,Color col){
                        Vector3[] End(float t)=>new[]{Fan(b,t,lo),Fan(a,t,lo),Fan(a,t,hi),Fan(b,t,hi)};
                        var start=End(u-width*.5f);var end=End(u+width*.5f);
                        Join(start,end,col,new[]{wood,tileL,col,tileL});
                        Cap(start,col,false);Cap(end,col,true);
                    }
                    if(row>0)Slice(r-1.41f,r+.73f,-.02f,foot,step+.0009f,tileL);
                    if(!bay)Slice(r-.36f,r+.36f,foot,foot+.362f,step-.002f,tileL);
                    if(bay)continue;
                    Slice(r-.382f,r+.382f,foot+.321f,foot+.387f,step-.002f,ochre);
                    var p=Fan(r,u,foot+.459f);
                    var chair=ChildAt(root,"Seat "+(++count),p,180+u*Rad2Deg);
                    var box=chair.gameObject.AddComponent<BoxCollider>();box.size=P(seatWidth*.76f,.22f,.66f);box.isTrigger=true;
                    var station=chair.gameObject.AddComponent<VRC.SDK3.Components.VRCStation>();
                    station.seated=true;station.disableStationExit=false;
                    station.PlayerMobility=VRC.SDK3.Components.VRCStation.Mobility.Immobilize;
                    station.stationEnterPlayerLocation=ChildAt(chair,"Cushion",P(0,.028f,0));
                    station.stationExitPlayerLocation=ChildAt(chair,"Footwell",P(0,-.389f,.983f));
                    var sit=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelPageant>(chair.gameObject);sit.seat=station;
                    UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(sit);
                    var udon=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(sit);
                    udon.proximity=1.78f;udon.interactText="Sit for the shadow play";EditorUtility.SetDirty(udon);
                }
            }
        }
        foreach(int s in sides){
            // A half riser on the inner and outer end of each top-tier footwell.
            Block(LC(s*.77f,7.97f,.098f),.515f,.196f,.877f,tileL);
            var p=Fan(7.98f,.971f*s,.098f);
            Beam(p-P(.4f*s,0,.27f),p+P(.4f*s,0,.27f),.627f,.196f,tileL);
        }
        StagePart("Tile seats",3,true);
        foreach(Transform t in root){
            if(!t.name.StartsWith("Seat "))continue;
            var side=t.right;var front=t.forward;
            float a=t.GetComponent<BoxCollider>().size.x*.59f;
            Color color=Color.Lerp(cushionL,indigo,Flake(0,1));
            // Stuffed cotton, piped around the seam with three tufts along the center.
            Vector3 Point(int i,float h,float k){
                float q=PI*i/10;
                float x=Sign(Cos(q))*Pow(Abs(Cos(q)),.39f),z=Sign(Sin(q))*Pow(Abs(Sin(q)),.39f);
                return t.position+Y*h+side*(a*x*k)+front*(.307f*z*k);
            }
            for(int i=0;i<20;i++){
                Vector3 Q(int j,float h,float k)=>Point(i+j,h,k);
                Face(Q(0,-.075f,.865f),Q(1,-.075f,.865f),Q(1,0,1),Q(0,0,1),color);
                Face(Q(0,0,1),Q(1,0,1),Q(1,.056f,.86f),Q(0,.056f,.86f),color);
                Face(Q(0,.056f,.86f),Q(1,.056f,.86f),t.position+Y*.081f,t.position+Y*.081f,color);
                Beam(Q(0,0,1),Q(1,0,1),.009f,.009f,rope);
            }
            for(int i=-1;i<=1;i++){
                var p=t.position+side*i*a*.54f;
                Bar(p+Y*.054f,p+Y*.082f,.022f,bronze);
            }
        }
        StagePart("Dyed cotton",2);
        routes.Add(("Back row",new[]{LC(10,9),LC(8.77f,9),LC(7.5f,10.76f),LC(0,10.76f),LC(-8.38f,10.76f),LC(-8.91f,4.23f)}));
        routes.Add(("Centre aisle",new[]{LC(0,11),LC(0,6.84f),LC(0,2)}));
        for(int j=0;j<3;j++)foreach(int s in sides){
            float r=3.58f+2.16f*j;
            var walk=new List<Vector3>{Fan(r,0)};
            for(int k=0;k<=15;k++)walk.Add(Fan(r,s*(.115f+k*.055f),k<1?0:.198f*j));
            if(j==2){
                // Cross the half riser from the centre aisle.
                walk.Clear();walk.Add(Fan(r,0));walk.Add(LC(.727f*s,r,.196f));walk.Add(LC(1.24f*s,r,.396f));
                for(int k=0;k<14;k++)walk.Add(Fan(r,s*(.25f+k*.048f),.396f));
                float angle=Asin(1.09f/8.88f);
                float bay=s*(angle+(.935f-angle)*2.5f/6);
                routes.Add(("Companion bay "+s,new[]{Fan(r,bay,.396f),Fan(8.88f,bay,.396f)}));
            }
            routes.Add(("Footwell "+j+" "+s,walk.ToArray()));
        }
    }
 }
}
