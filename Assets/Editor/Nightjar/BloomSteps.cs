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
    void GalleryV(int i,bool place){
        var c=BedV(i);
        float a=i==0?.642f:.864f;
        const float r=3.33f,step=.104f,rise=.182f;
        int count=i==0?13:10;
        float Angle(int j)=>a+Min(j,count)*step+Max(j-count,0)*.051f;
        float Level(int j)=>Min(j,count)*rise;
        Vector3 A(float t,float h,float d)=>c+P(Cos(t)*d,h,Sin(t)*d);
        var path=new List<Vector3>{A(a-.188f,0,r),A(a,0,r)};
        for(int j=0;j<=count+5;j++)path.Add(A(Angle(j),Level(j),r));
        routes.Add(("Shell gallery "+(i+1),path.ToArray()));
        if(!place)return;
        for(int j=0;j<count+7;j++){
            float t=Angle(j),u=Angle(j+1),y=Level(j+1);
            float small=j<count?2.62f:2.13f,wide=4.41f;
            var p=A(t,y,small);var q=A(u,y,small);var v=A(t,y,wide);var w=A(u,y,wide);
            float deep=y-.332f,down=j<count?deep-.02f:deep;
            var b=A(t,deep,small);var d=A(u,down,small);var f=A(t,deep,wide);var g=A(u,down,wide);
            Face(p,q,w,v,cream);Face(p,v,f,b,rose);Face(q,p,b,d,bone);Face(v,w,g,f,cream);
            Face(w,q,d,g,bone);Face(d,b,f,g,stone);
            float r1=j<count?2.54f:2.07f,r2=j+1<count?2.54f:2.07f;
            Vector3 lower=A(t,Level(j),r1),upper=A(u,y,r2);
            Beam(lower-Y*.033f,upper-Y*.033f,.155f,.437f,milk);
            Beam(lower+Y*.801f,upper+Y*.801f,.071f,.064f,gilt);
            if(j%2==0||j==count+6)Bar(lower-Y*.13f,lower+Y*.827f,.038f,bronze);
            if(j==count+6){
                Bar(upper-Y*.13f,upper+Y*.82f,.039f,bronze);
                Beam(upper+Y*.801f,w+Y*.801f,.07f,.064f,gilt);
                Bar(w-Y*.1f,w+Y*.81f,.04f,bronze);
            }
            if(j%2==0){
                var leg=A(t,y-.26f,4.16f);
                Beam(leg,A(t,y-1.03f,5.42f),.305f,.28f,bone);
                Beam(leg,A(t,y-.31f,5.49f),.4f,.184f,wax);
            }
            if(j==count||j==count+5)Bar(A(t,-.84f,3.83f),A(t,y-.27f,3.83f),.187f,cream);
        }
        var detail=Mount(root,WorksMesh("Bloom Stair "+(i+1)),shellSteps,Vector3.zero);
        for(int j=0;j<count+7;j++){
            float t=Angle(j),u=Angle(j+1);
            var p=A(t,Level(j),2.56f);var q=A(u,Level(j+1),2.56f);
            var v=A(t,Level(j),4.38f);var w=A(u,Level(j+1),4.38f);
            Face(p,q,w,v,cream);Face(q,p,p-Y*.4f,q-Y*.4f,cream);
            Face(v,w,w-Y*.4f,v-Y*.4f,cream);
            Beam(p+Y*.81f,q+Y*.81f,.093f,.11f,gilt);
            if(j==count+6)Beam(q+Y*.81f,w+Y*.81f,.09f,.11f,gilt);
        }
        detail.AddComponent<MeshCollider>().sharedMesh=WorksMesh("Bloom Stair support "+(i+1));
    }
 }
}
