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
    void Playbill(Vector3 p){
        var top=p+Y*3.19f;
        foreach(int s in sides){
            var a=top+Z*(1.798f*s);
            Bar(a,p+Z*(1.798f*s)-Y*.44f,.081f,gun,10);
            Beam(a-Y*.66f,a-Z*.512f*s,.087f,.111f,copper);
            Bar(a,a+Y*.166f,.13f,bronze);
            Bar(a+Y*.16f,a+Y*.37f,.093f,lamp);
            Bar(a+Y*.36f,a+Y*.39f,.13f,gun);
            Beam(a-Y*3.63f,p-Y*.44f,.15f,.167f,gun);
        }
        Block(top,.134f,.746f,3.48f,slipBlue);
        Block(top+Y*.36f,.183f,.053f,3.72f,bronze);
        Block(top-Y*.36f,.183f,.054f,3.52f,bronze);
        Lettering("THE LONG FISH",top-X*.075f,-Z,.299f,whiteSalt);
        Lettering("SALT LINE",top+X*.075f,Z,.31f,cream);
    }
    void PlayhouseRelief(){
        // The theatre's first scenery flat, kept behind the archive. The longitudinal profile, in 1:680.
        Vector3 Map(float z,float h,float d=.13f)=>LC(-.48f+(z+165)/680,-6.94f-d,.782f+h/680);
        Block(LC(-.48f,-6.976f,1.54f),10.09f,2.146f,.079f,slipBlue);
        foreach(float h in new[]{.47f,2.61f})Block(LC(-.48f,-7.05f,h),10.23f,.071f,.133f,bronze);
        Beam(Map(-3350,0),Map(3020,0),.042f,.049f,milk);
        for(int j=0;j<stations.Length-1;j++){
            float z=stations[j],q=stations[j+1];
            Vector3 Crown(float t)=>Map(t,Spring(t)+Height(t),.145f);
            Vector3 Base(float t)=>Map(t,Spring(t),.142f);
            Face(Crown(z),Crown(q),Base(q),Base(z),j%3==1?dryOak:bronze);
            Beam(Crown(z),Crown(q),.034f,.048f,gilt);
            Beam(Base(z),Base(q),.032f,.034f,cream);
            Beam(Base(z),Map(z,1),.044f,.049f,bronze);
            if(j%3==0)Beam(Crown(z),Base(z),.015f,.019f,gun);
        }
        var roads=new Keelhouse();roads.Paths(true);
        foreach(var lane in roads.routes.Where(x=>x.Item1=="Crown incline"||x.Item1=="Upper works"||x.Item1=="Gauge walk"||x.Item1=="West lock"||x.Item1=="Towpath")){
            var path=lane.Item2;
            for(int i=1;i<path.Length;i++){
                var a=path[i-1];var b=path[i];
                Beam(Map(a.z,a.y,.198f),Map(b.z,b.y,.198f),.023f,.028f,ox);
            }
        }
        foreach(var line in Lines())foreach(var stop in line.stops){
            var p=Map(stop.platform.z,stop.platform.y,.221f);
            Bar(p+Z*.043f,p-Z*.02f,.05f,gun,12);
            Bar(p,p-Z*.033f,.032f,stop.name=="LANTERN"?lamp:gilt,12);
            Lettering(stop.name,p+Y*(line.name=="Salt"?.142f:-.153f),X,.063f,cream);
        }
        StagePart("First scenery",1);
    }
 }
}
