using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    // Works with either the original Wash meshes or copies carrying TEXCOORD3.
    static void BoardTrial(string journal){
        Directory.CreateDirectory(journal);
        Physics.SyncTransforms();
        var report=new List<string>();
        CaptureDistrict(journal,shot=>{
            void InspectBoards(string title,string label,int count,int eyeIndex,int aimIndex,float side,float fov){
                var f=GameObject.Find(label+" boards").GetComponent<MeshFilter>();
                var v=f.sharedMesh.vertices;
                if(v.Length!=4*count)throw new Exception("Unexpected board count on "+label);
                Vector3 Point(int board,int corner)=>f.transform.TransformPoint(v[4*board+corner]);
                Vector3 Edge(int board)=>(Point(board,0)+Point(board,1))*.5f;
                Vector3 Across(int board)=>(Point(board,1)-Point(board,0)).normalized;
                // SaltBridge and LandingWalk put six independent quads on each original road segment.
                // Restore its centreline below the 14 mm surface and include the final joint gap.
                var path=new List<Vector3>();
                for(int i=0;i<count;i+=6)path.Add(Edge(i)-Y*.014f);
                path.Add(Edge(count-1)+(Edge(count-1)-Edge(count-2))-Y*.014f);
                float length=0;
                for(int i=1;i<path.Count;i++)length+=Vector3.Distance(path[i-1],path[i]);
                string outward=Walk(path.ToArray());
                path.Reverse();
                string back=Walk(path.ToArray());
                report.Add($"{title} {length:F1} m outward {outward} return {back}");
                // Look across the board joints from inside the guardrail, clear of the posts.
                var eye=Edge(eyeIndex)+Y*1.57f+Across(eyeIndex)*side;
                var aim=Edge(aimIndex)-Across(aimIndex)*side*.68f;
                shot(title,eye,aim,fov);
            }
            InspectBoards("13 Drain stair","Pans Drain stair",36,23,18,.42f,48);
            InspectBoards("14 Sluice return","Pans Sluice return",258,117,123,-.48f,44);
            InspectBoards("15 Pink shelf","Pans From the pink shelf",12,1,6,.45f,46);
            InspectBoards("16 Players door","Lantern Players door",60,34,28,-.34f,44);
            InspectBoards("17 Upper balcony","Lantern Upper balcony",252,100,106,.49f,47);
        });
        File.WriteAllLines(journal+"/Board trials.txt",report);
    }
 }
}
