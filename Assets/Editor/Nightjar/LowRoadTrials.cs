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
    void WetTrials(string journal=WetOut){
        var k=this;
        k.SwiftWalk();k.GrovesWalk();k.MarketRetest();
        k.routes.Add(("Cape road",new[]{P(875,25,-3342),P(875,25,-3369),P(882,27,-3396),P(902,29,-3412),P(942,33,-3417),P(1030,41,-3417),P(1120,49,-3417),Horn(0),P(1200,57,-3417),P(1317,64,-3417),P(1350,67,-3400),P(1366,68.5f,-3370),P(1366,68.5f,-3312)}));
        k.routes.Add(("West Heel",new[]{P(202,25,-3254),P(202,25,-3250),AtGate(0,33)}));
        k.routes.Add(("Top crossing",new[]{LP(298,0,4),LP(298),LP(530),LP(822),LP(822,0,4)}));

        routes.Add(("Old walk to Ten",northWet));
        routes.Add(("Old walk to Twenty",southWet));
        routes.Add(("Past the hearth",new[]{FP(8,-3.5f),FP(-8,-3.5f),FP(-13,-3.5f)}));
        routes.Add(("Outer junction",new[]{P(332,1.11f,-2934),P(332,1.11f,-2954)}));
        routes.Add(("Crossing to Twenty",new[]{P(332,1.11f,-2944),southWet[0],southWet[1]}));
        foreach(var g in wetGates)
            routes.Add(("Wet ladder "+g.name,new[]{g.p,g.Top(),g.End,g.At(0,7.73f,WetDeck)}));
        routes.Add(("Low road",Enumerable.Range(0,wetInner.Count-2).Select(j=>WetSpan(j+1,.843f)+Y*.02f).ToArray()));
        routes.Add(("Drying bank",new[]{WL(-.4f,-1),WL(-.4f,2.85f),WL(4.9f,2.85f),WL(4.9f,-1.08f)}));
        GaleChecks(journal);
        var report=new List<string>();
        int[] landings={4,42,66};
        foreach(int start in Enumerable.Range(1,wetInner.Count-2)){
            int gate=landings.OrderBy(gap=>Abs(gap-start)).First();
            int side=start>gate?1:-1;
            if(start==gate)continue;
            var pair=(gate,Array.IndexOf(landings,gate));
            {
                var p=WetSpan(start,.216f);
                foreach(float h in new[]{1.13f,1.85f}){
                    var obj=new GameObject("Wet landing test"){hideFlags=HideFlags.HideAndDontSave};
                    obj.transform.position=p+Y*5.4f;
                    var cc=obj.AddComponent<CharacterController>();cc.radius=h<1.4f?.221f:.33f;cc.height=h;cc.center=Y*h*.5f;
                    cc.skinWidth=.025f;cc.minMoveDistance=0;cc.stepOffset=.28f;cc.slopeLimit=40;
                    Physics.SyncTransforms();
                    string reason="pass";
                    try{
                        float vy=0;
                        for(int j=0;j<190;j++){vy+=Physics.gravity.y/90;cc.Move(Y*vy/90);if(cc.isGrounded)break;}
                        var a=obj.transform.position;
                        if(!cc.isGrounded||Abs(a.y-WetNet)>.070f)reason="miss "+a;
                        var path=new List<Vector3>{p,WetSpan(start,.41f),WetSpan(start,.694f),WetSpan(start,.84f)};
                        for(int i=start-side;i!=gate;i-=side)path.Add(WetSpan(i,.84f));
                        var g=wetGates[pair.Item2];
                        path.Add(g.At(0,7.7f,WetDeck));path.Add(g.End);path.Add(g.Top());path.Add(g.p);
                        for(int j=1;reason=="pass"&&j<path.Count;j++){
                            int steps=CeilToInt(Vector3.Distance(path[j-1],path[j])/.119f);
                            for(int i=1;i<=steps;i++){
                                var aim=Vector3.Lerp(path[j-1],path[j],i/(float)steps);
                                cc.Move(Vector3.ClampMagnitude(Vector3.ProjectOnPlane(aim-obj.transform.position,Y),.142f));
                                cc.Move(-Y*.092f);
                                if(Vector3.Distance(aim,obj.transform.position)>.259f){reason="stopped "+aim+" actual "+obj.transform.position;break;}
                            }
                        }
                        report.Add($"{g.name} row {start} body {h:F2} drop {a:F2} {reason}");
                    }finally{Object.DestroyImmediate(obj);}
                }
            }
        }
        File.WriteAllLines(journal+"/Recovery.txt",report);
    }
 }
}
