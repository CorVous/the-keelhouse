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
    readonly List<string> pileLog=new List<string>();
    void SaltFoundation(){
        Physics.SyncTransforms();
        Vector3 Seat(Vector3 top){
            var from=top-Y*9;
            var hits=Physics.RaycastAll(from,-Y,350,~0,QueryTriggerInteraction.Ignore);
            var roof=hits.Where(h=>h.collider.name.ToLowerInvariant().Contains("vault")).OrderBy(h=>h.distance).ToArray();
            var f=roof.Length>0?roof[0].point:P(top.x,ShellHeight(top.x,top.z),top.z);
            pileLog.Add($"{top:F2} to {f:F2} on "+(roof.Length>0?roof[0].collider.name:"Check roof "+string.Join(", ",hits.Select(h=>h.collider.name))));
            return f;
        }
        // Riveted steel box bents, seated in the crown. Both the lower gallery and the timber store bear on the cap.
        void Bent(Vector3 top,Vector3 axis,float spread){
            var toe=Seat(top);
            var a=toe-Y*2;var b=top;
            int n=CeilToInt((b-a).magnitude/17);
            Vector3 Pt(float t,float k)=>Vector3.Lerp(a,b,t)+axis*(k*spread*Lerp(1.59f,1,t));
            foreach(int s in sides){
                var p=Pt(0,s);
                var seat=Seat(p+Y*(b.y-p.y));
                Drum(seat-Y*3,seat+Y*2.2f,3.33f,2.61f,stone,12);
                Bar(seat+Y*2,seat+Y*2.61f,2.27f,bronze,12);
                Beam(Pt(0,s),Pt(1,s),1.29f,1.28f,slipBlue);
            }
            for(int j=0;j<n;j++){
                float u=(float)j/n,v=(j+1f)/n;
                foreach(int s in sides)Beam(Pt(u,s),Pt(v,-s),.4f,.42f,ox);
                Beam(Pt(v,-1),Pt(v,1),.57f,.67f,gun);
            }
            Beam(b-axis*(spread+.88f),b+axis*(spread+.88f),1.18f,.96f,slipBlue);
        }
        Bent(SB(0,6.83f,-1.45f),X,7.58f);
        Bent(SB(0,-7.5f,-1.45f),X,7.58f);
        foreach(int s in sides){
            Beam(SB(s*7.58f,-7.5f,-.59f),SB(s*7.58f,6.83f,-.59f),.58f,.41f,ox);
            Beam(SB(s*7.88f,-7.5f,-1.4f),SB(s*8.39f,6.83f,-13.61f),.44f,.42f,gun);
            Beam(SB(s*7.88f,6.83f,-1.4f),SB(s*8.39f,-7.5f,-13.61f),.44f,.42f,gun);
        }
        var sections=new[]{SB(9,-4,-.55f),SB(15,-4,-.56f),SB(26,-4,-2.33f),SB(39,-2,-5.57f),SB(49,5,-8.11f),SB(53,17,-10.28f),SB(53,32,-12.17f),SB(53,42,-12.17f)};
        for(int j=0;j<sections.Length;j++){
            var pt=sections[j];var end=sections[Min(j+1,sections.Length-1)];
            if(j==2||j==4||j==6)Bent(pt,Vector3.Cross(Y,end-sections[j-1]).normalized,1.97f);
            if(j>0){
                var prev=sections[j-1];
                Beam(prev,pt,.76f,j==1?.36f:.78f,marine);
                if(j==1)continue;
                Beam(prev,pt-Y*5,.41f,.45f,bronze);
                Beam(prev-Y*5,pt,.42f,.46f,bronze);
                Beam(prev-Y*5,pt-Y*5,.39f,.39f,slipBlue);
            }
        }
        Beam(SB(8.9f,-4,-.51f),SB(7.6f,-7.5f,-1.45f),.66f,.41f,slipBlue);
        Beam(SB(53,41,-12.17f),SB(53,66,-12.17f),.55f,.78f,slipBlue);
        PanPart("Crown piers",1,true);
        // The underside is a place to read the level in the vat and clean its ceramic drain.
        var a=SB(4.32f,.55f,-1.41f);
        Bar(a,a+X*1.4f,.117f,glaze,12);
        Bar(a+X*1.4f,a+X*1.4f-Y*2.46f,.143f,glaze,12);
        foreach(float h in new[]{.07f,.43f,1.15f,1.69f}){
            var p=a+X*1.4f-Y*h;
            Bar(p,p-Y*.082f,.17f,bronze,12);
        }
        Bar(a+X*1.4f-Y*2.46f,SB(7.66f,6.82f,-5),.139f,glaze,12);
        for(int i=0;i<12;i++){
            var p=SB(4.254f,.352f,-1.443f+.103f*i);
            Block(p,i%5==0?.152f:.066f,.018f,.021f,whiteSalt);
        }
        foreach(float x in new[]{2.11f,4.09f}){
            var p=SB(x,.22f,-.58f);
            Beam(p,p+Y*.4f,.051f,.049f,gun);
            Bar(p-Y*.26f,p,.077f,lamp,12);Bar(p,p+Y*.07f,.116f,bronze,12);
            Bar(p-Y*.29f,p-Y*.25f,.092f,bronze,12);
        }
        PanPart("Sight gauge",1);
        Loop("In the stays","High wind",SB(10,-8,-2),4,33,.21f,.81f);
        Loop("Saltern outlet","Runoff",SB(4.61f,.2f,-1.12f),1.43f,11,.14f,.79f);
        Loop("Overhead iron","Lower air",SB(-4,-1,3.4f),3.4f,18,.16f,1.24f);
    }
 }
}
