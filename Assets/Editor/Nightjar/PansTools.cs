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
    void SaltTools(){
        // Long wooden salt rakes. The blade, socket and ash handle can be read against the shutter.
        for(int j=0;j<3;j++){
            var foot=SB(-5.55f+j*.79f,4.983f,.136f);
            var top=foot+P(.49f,3.19f-j*.33f,-.61f);
            Beam(foot-X*.36f,foot+X*.36f,.065f,.222f,dryOak);
            Beam(foot-X*.36f-Y*.101f,foot+X*.36f-Y*.101f,.073f,.036f,cream);
            Bar(foot,top,.033f,dryOak);
            Bar(foot,Vector3.Lerp(foot,top,.133f),.051f,slipBlue);
            foreach(int s in sides)Bar(foot+X*.29f*s,Vector3.Lerp(foot,top,.137f),.019f,bronze);
            Bar(top,Vector3.Lerp(foot,top,.939f),.039f,tarSalt);
        }
        // Draining basket below the bin.
        foreach(var p in new[]{SB(-2.927f,2.48f),SB(-2.84f,3.46f),SB(4.65f,4.92f)}){
            Drum(p,p+Y*.071f,.3f,.3f,wood,16);
            for(int j=0;j<18;j++){
                var dir=Rad(j*PI/9);
                Beam(p+dir*.263f,p+dir*.365f+Y*.573f,.093f,.042f,j%3==0?rope:dryOak);
            }
            foreach(float h in new[]{.09f,.16f,.38f,.51f,.55f})RingAt(p+Y*h,.284f+h*.178f,.032f,h==.38f?slipBlue:rope,18);
            Drum(p+Y*.1f,p+Y*.453f,.242f,.32f,salt,12);
            Drum(p+Y*.45f,p+Y*.607f,.32f,.051f,whiteSalt,12);
        }
        // The same double notch is on a finished pair and on the big return plaque.
        foreach(float u in new[]{-1,1}){
            var p=SB(u*1.23f,4.54f,4.157f);
            Bar(p,p+Y*1.047f-Z*.464f,.03f,bronze);
        }
        var centre=SB(0,4.531f,4.823f);
        for(int j=0;j<22;j++){
            float x=(j-10.5f)*.123f;
            Block(centre+X*x,.117f,1.44f-.416f*x*x,.108f,slipBlue);
        }
        foreach(int j in new[]{-1,0,1}){
            var p=centre+Z*.067f+X*(.531f*j);
            for(int i=0;i<4;i++){
                Vector3 V(int k)=>p+P(.237f*Cos(k*PI/2),.275f*Sin(k*PI/2),0);
                Beam(V(i),V(i+1),.051f,.041f,j==0?gilt:cream);
            }
        }
        foreach(float y in new[]{-.468f,.468f})Beam(centre+P(-.51f,y,.07f),centre+P(.51f,y,.07f),.04f,.036f,gilt);
        PanPart("Season mark and tools",0);
        // Windbreak under the landing and pool of lamplight at the return.
        foreach(float x in new[]{1.365f,4.8f,8.35f,12.11f}){
            var p=SB(x,-3.49f,-.712f);
            Bar(p,p+Y*.51f,.032f,bronze);
            Bar(p,p-Y*.115f,.166f,lamp,10);
            Drum(p-Y*.039f,p+Y*.104f,.31f,.13f,glaze,12);
        }
        foreach(float z in new[]{-2.75f,-1.52f})
            Bar(SB(1.06f,z,-2.819f),SB(13.88f,z,-2.819f),.019f,bronze);
        for(int i=0;i<12;i++){
            float x=1.52f+i*1.04f;
            Block(SB(x,-2.03f,-2.826f),1.023f,.02f,4.87f,i%2==0?slipBlue:deep);
            Block(SB(x,-2.14f,-2.813f),.25f,.014f,.047f,bone);
        }
        PanPart("Gallery lights",1);
    }
 }
}
