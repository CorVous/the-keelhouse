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
    static void SrRescue(){
        var report=new List<string>();
        const float floorSoil=-1.444f;
        foreach(float z in new[]{-1457,-1409}){
            var p=P(1052.21f,1.966f,z);var f=-X;string title="Slip "+z;
            var side=Vector3.Cross(Y,f);
            Vector3 Ramp(float u)=>p+f*u+Y*(floorSoil-p.y)*InverseLerp(0,9.92f,u);
            foreach(int s in new[]{-1,0,1})foreach(float h in new[]{1.13f,1.85f}){
                var pt=Ramp(12.52f)+side*s*1.243f;
                var g=new GameObject("Wash return trial"){hideFlags=HideFlags.HideAndDontSave};
                g.transform.position=pt+Y*3.52f;var cc=g.AddComponent<CharacterController>();
                cc.radius=h<1.4f?.221f:.33f;cc.height=h;cc.center=Y*h*.5f;
                cc.skinWidth=.025f;cc.minMoveDistance=0;cc.stepOffset=.28f;cc.slopeLimit=40;
                Physics.SyncTransforms();
                try{
                    float vy=0;
                    for(int j=0;j<180;j++){vy+=Physics.gravity.y/90;cc.Move(Y*vy/90);if(cc.isGrounded)break;}
                    var landed=g.transform.position;
                    string result=cc.isGrounded&&Abs(landed.y-floorSoil)<.08f?"pass":"miss";
                    var t=side*(s*.68f);
                    var path=new[]{pt,Ramp(10.2f)+t,Ramp(9.75f)+t,Ramp(.015f)+t,p-f*2+t};
                    for(int j=1;j<path.Length&&result=="pass";j++){
                        int n=CeilToInt((path[j]-path[j-1]).magnitude/.118f);
                        for(int i=1;i<=n;i++){
                            var goal=Vector3.Lerp(path[j-1],path[j],i/(float)n);
                            cc.Move(Vector3.ClampMagnitude(Vector3.ProjectOnPlane(goal-g.transform.position,Y),.142f));cc.Move(-Y*.092f);
                            if(Vector3.Distance(goal,g.transform.position)>.234f){result="stopped "+goal;break;}
                        }
                    }
                    report.Add($"{title} lane {s} body {h:F2} landed {landed:F2} reached {g.transform.position:F2} {result}");
                }finally{Object.DestroyImmediate(g);}
            }
        }
        File.WriteAllLines(SrOut+"/Shallows.txt",report);
    }

 }
}
