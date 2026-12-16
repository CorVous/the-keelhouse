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

        void Pool(){
            // Centre basin. Continuous catch deck under tracks and lift pits.
            Floor(0,0,4.5f,52,21);
            Floor(0,0,-18,52,4);
            foreach(int s in sides)Floor(16.5f*s,0,-11,19,10);
            Floor(0,-5.4f,-11,14,10,green);
            foreach(int s in sides){
                Cub(Q(7.1f*s,-2.7f,-11),P(.2f,5.4f,10),green,true);
                Cub(Q(0,-2.7f,-11+5.1f*s),P(14,5.4f,.2f),green,true);
                Cub(Q(7.13f*s,.01f,-11),P(.19f,.02f,10),amber);
                Cub(Q(0,.01f,-11+5.11f*s),P(14,.02f,.18f),amber);
                Vector3 a=Q(4*s,.02f,-11+5.06f*s),b=Q(4*s,-2.82f,-11-1.1f*s);
                Plank(a-Y*.085f,b-Y*.085f,2.65f,.17f,ivory,true);
                for(int k=0;k<13;k++){
                    Vector3 v=Vector3.Lerp(a,b,k/13f);
                    Plank(v,v+(b-a)*.031f,2.58f,.024f,k%2==0?amber:iron);
                }
                Floor(6.35f*s,-.94f,-11,1.3f,10,ivory);
            }
            var water=Get<KeelTide>();
            foreach(Transform t in water.transform.Cast<Transform>().ToArray())Object.DestroyImmediate(t.gameObject);
            water.transform.SetParent(shed,true);
            var material=AssetDatabase.LoadAssetAtPath<Material>(Dir+"/Lace/Water/Sound.mat");
            if(!material||!material.shader.name.Contains("Water"))throw new Exception("Missing Mochie water");
            water.cornerA=new Vector3[4];water.cornerB=new Vector3[4];water.cornerC=new Vector3[4];
            water.boundsXZ=new Vector4[4];water.face=new[]{0,1,2,3};water.nextNode=new[]{1,2,3,4};
            void Pond(int i,float x,float w,float y){
                var plane=GameObject.CreatePrimitive(PrimitiveType.Plane);Object.DestroyImmediate(plane.GetComponent<Collider>());
                plane.name="Swim basin "+i;plane.transform.SetParent(shed,false);
                plane.transform.position=Q(x,y,-11);plane.transform.localScale=P(.1f*w,1,1);
                string path=QuDir+"/Pool "+i+".mat";
                var copy=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!copy){
                    copy=new Material(material);
                    foreach(string t in new[]{"_WaterMap","_WaterMapMoments","_WaterMapHeights","_WaterMapShoreFix"})if(copy.HasProperty(t))copy.SetTexture(t,null);
                    copy.SetOverrideTag("MochieWaterMap","");
                    AssetDatabase.CreateAsset(copy,path);
                }
                plane.GetComponent<Renderer>().sharedMaterial=copy;
                var a=Q(x-w*.5f,y,-16);var b=a+Z*10;var c=b+X*w;var d=a+X*w;
                water.cornerA[i]=water.cornerA[i+1]=a;
                water.cornerB[i]=b;water.cornerC[i]=water.cornerB[i+1]=c;water.cornerC[i+1]=d;
                water.boundsXZ[i]=water.boundsXZ[i+1]=new Vector4(a.x,a.z,c.x,c.z);
            }
            Pond(0,4.5f,5,-.41f);Pond(2,0,14,-.608f);
            Placard("SWIM   /   HIGH WATER",Q(5.94f,0,-5.7f),180,3.3f);
            Placard("LOW WATER   /   EXIT",Q(-5.96f,0,-16.34f),180,3.2f);
            for(int i=0;i<4;i++){
                bool glass=i>=2;
                var seat=all.OfType<KeelPageant>().Where(t=>t.seat&&t.name.StartsWith(glass?"Manta":"Seat")).Skip(i%2).First();
                var p=glass?Q(-2+i%2*1.35f,.46f,-4.22f):Q(6.4f+i*1.35f,.46f,6.5f);
                Move(seat.transform,p,1,(glass?180:0)-seat.transform.eulerAngles.y);
                seat.seat.stationExitPlayerLocation.position=p-Y*.39f+seat.transform.forward*.98f;
                Cub(p-Y*.135f,P(1.04f,.145f,.73f),amber);
                Cub(p-Y*.32f,P(.65f,.28f,.52f),green);
                Cub(p+Y*.219f-seat.transform.forward*.37f,P(1,.5f,.1f),green);
            }
        }

    }
 }
}
