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
using UdonSharpEditor;
using UdonSharp;
using System.Reflection;
using Seat=VRC.SDK3.Components.VRCStation;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    sealed partial class QuYard{

        void Transit(){
            var freight=Get<KeelhouseHoist>();Pack(freight,Q(22.2f,.025f,9));
            float y=freight.stroke;
            Floor(18.26f,y,9,3.9f,8,green);
            Guard(16.41f,y,9,7.9f);
            foreach(int s in sides)Cub(Q(18.24f,y+.95f,9+s*3.94f),P(3.84f,.134f,.094f),amber,true);
            void Guard(float x,float level,float z,float width){
                Cub(Q(x,level+.97f,z),P(.12f,.12f,width),amber,true);
                Cub(Q(x,level+.49f,z),P(.07f,.07f,width),green);
                for(int j=-2;j<=2;j++)Cub(Q(x,level+.48f,z+width*.24f*j),P(.096f,.96f,.096f),green);
            }
            for(int j=1;j<=2;j++){
                Guard(16.15f,8*j,-6.675f,18.84f);
                foreach(int s in sides)Cub(Q(18.08f,8*j+.96f,-6.675f+s*9.4f),P(3.89f,.13f,.14f),amber,true);
            }
            foreach(int s in sides){
                Cub(Q(22.2f,17.7f,9+s*2.17f),P(.25f,35.4f,.25f),red);
                Cub(Q(16.36f,y*.5f,9+3.8f*s),P(.19f,y,.19f),green);
            }
            Cub(Q(24,35.52f,9),P(4.19f,.24f,4.92f),iron);
            Placard("FREIGHT   /   25 M",Q(19.7f,0,6.65f),90,3.17f);
            int ix=0;
            foreach(var lift in all.OfType<KeelCounterlift>().Where(t=>t.name=="Lift 01"||t.name=="Port lift")){
                float z=ix==0?-11.9f:-1.45f;
                var shaft=lift.transform;shaft.SetParent(shed,true);shaft.SetPositionAndRotation(Q(22,.02f,z),Quaternion.identity);
                lift.height=16;lift.travel=6;lift.phase=ix*10;
                for(int i=0;i<2;i++){
                    float lane=(i*2-1)*2.08f;
                    lift.cars[i].localPosition=P(0,i*16,lane);
                    lift.falls[i].localPosition=P(0,24.88f,lane);lift.falls[i].localScale=P(1,21.19f-16*i,1);
                    for(int j=0;j<3;j++)lift.shutters[2*j+i].parent.localPosition=P(-1.897f,8*j,lane);
                }
                lift.sheave.parent.localPosition=Y*24.88f;
                for(int j=1;j<=2;j++){
                    Floor(18.08f,8*j,z,4.07f,8.48f,coal);
                    Cub(Q(19.87f,8*j+.012f,z),P(.28f,.024f,8.42f),amber);
                }
                foreach(int s in sides){
                    Cub(Q(22,12.5f,z+s*4.04f),P(.28f,25,.29f),red);
                    Cub(Q(16.18f,8,z+s*4.04f),P(.24f,16,.24f),green);
                }
                Cub(Q(22,24.52f,z),P(1,.34f,8.43f),iron);
                Label(ix==0?"WHISTLING ROAD":"LONG SPLICE",Q(20.09f,4.15f,z),90,7,.78f);
                Cub(Q(20.18f,2.1f,z),P(.15f,4.2f,.15f),green);
                ix++;
            }
            for(int j=1;j<=2;j++)Floor(18.08f,8*j,-6.675f,4.07f,1.97f,coal);
            Floor(0,0,37,52,44,coal);
            int n=0;
            foreach(var rr in all.OfType<KeelRailway>().OrderBy(t=>t.name)){
                float x=(n-1)*17;
                rr.cars=rr.cars.Take(6).ToArray();rr.passengers=rr.passengers.Take(12).ToArray();
                rr.motor=rr.motor.Take(6).ToArray();rr.gates=rr.gates.Take(6).ToArray();rr.pointers=rr.pointers.Take(6).ToArray();
                var route=new List<Vector3>();var indices=new List<int>();
                const float r=4.6f;
                for(int i=0;i<6;i++){
                    indices.Add(route.Count);
                    int s=i<3?-1:1;float z=24+12*(i<3?i:5-i);
                    var at=Q(x+r*s,.19f,z);
                    foreach(var child in new[]{rr.cars[i],rr.pointers[i]})child.SetParent(shed,true);
                    rr.cars[i].SetPositionAndRotation(at,Quaternion.Euler(0,s<0?0:180,0));
                    rr.pointers[i].SetPositionAndRotation(Q(x+8.13f*s,1.83f,z+2.9f),Quaternion.Euler(0,-s*90,0));
                    Cub(Q(x+8.25f*s,.91f,z+2.9f),P(.14f,1.82f,.15f),iron);
                    Cub(Q(x+8.23f*s,1.83f,z+2.9f),P(.085f,.77f,.77f),ivory);
                    Cub(Q(x+7.69f*s,.191f,z),P(2.54f,.022f,.29f),amber);
                    if(i%3!=2)route.Add(at);
                    else for(int j=0;j<20;j++){
                        float a=PI*j/20;route.Add(Q(x+s*r*Cos(a),.19f,z-s*r*Sin(a)));
                    }
                }
                indices.Add(route.Count);route.Add(route[0]);
                rr.starts=indices.ToArray();rr.route=route.ToArray();rr.clock=Enumerable.Range(0,7).Select(i=>i*23f).ToArray();
                rr.period=138;rr.offset=n*7;rr.stopCount=3;
                for(int i=1;i<route.Count;i++)Plank(route[i-1]-Y*.125f,route[i]-Y*.125f,.23f,.12f,green);
                foreach(int s in sides){
                    Floor(x+7.46f*s,.18f,36,2.08f,31,pale);
                    Cub(Q(x+6.58f*s,.19f,36),P(.15f,.02f,31),amber);
                }
                Placard(rr.name.ToUpperInvariant()+"    /    BOARD",Q(x-7,0,19.89f),0,3.21f);
                foreach(Transform t in rr.transform.Cast<Transform>().ToArray())Object.DestroyImmediate(t.gameObject);
                rr.transform.SetParent(shed,true);
                n++;
            }
        }

    }
 }
}
