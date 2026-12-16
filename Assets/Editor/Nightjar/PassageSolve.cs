using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    static bool CxFloor(Vector3 p,float y,out Vector3 q){
        q=p;
        if(!Physics.Raycast(P(p.x,y+.315f,p.z),-Y,out var hit,.66f,~0,QueryTriggerInteraction.Ignore)
            ||hit.normal.y<.78f||Abs(y-hit.point.y)>.244f)return false;
        q=hit.point;
        return !Physics.CheckCapsule(q+Y*.363f,q+Y*1.624f,.228f,~0,QueryTriggerInteraction.Ignore);
    }
    static float CxLen(Vector3 a,Vector3 b){a.y=b.y=0;return (a-b).magnitude;}
    static bool CxAround(List<Vector3> path,List<Vector3> guide,int begin,int end,int limit){
        var origin=path[begin];var goal=guide[end];
        var queue=new SortedSet<(float,int)>();var seen=new HashSet<Vector3Int>();
        var pts=new List<Vector3>{origin};var cost=new List<float>{0};var parent=new List<int>{-1};
        queue.Add((0,0));
        const float dx=.121f;
        while(queue.Count>0&&pts.Count<limit){
            var key=queue.Min;queue.Remove(key);int i=key.Item2;Vector3 here=pts[i];
            if(CxLen(here,goal)<.155f && CxFloor(goal,here.y,out var g)
              && (end<guide.Count-1 ? CxFloor(guide[end+1],g.y,out _) : Abs(g.y-goal.y)<.18f)){
                var part=new List<Vector3>{g};
                for(int j=i;j>0;j=parent[j])part.Add(pts[j]);
                part.Reverse();path.RemoveRange(begin+1,path.Count-begin-1);path.AddRange(part);return true;
            }
            for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++){
                if(x==0&&z==0)continue;
                var p=here+P(dx*x,0,dx*z);
                int a=RoundToInt((p.x-origin.x)/dx),b=RoundToInt((p.z-origin.z)/dx);
                if(seen.Contains(new Vector3Int(a,RoundToInt(here.y*3),b)))continue;
                if(!CxFloor(p,here.y,out var on)||!seen.Add(new Vector3Int(a,RoundToInt(on.y*3),b)))continue;
                float c=cost[i]+(here-on).magnitude;
                queue.Add((c+1.38f*CxLen(on,goal),pts.Count));pts.Add(on);cost.Add(c);parent.Add(i);
            }
        }
        return false;
    }
    static void CxReduce(List<Vector3> raw,int a,int b,List<Vector3> dest){
        float e=.019f*.019f;int m=-1;
        var v=raw[b]-raw[a];float d=Max(1e-10f,v.sqrMagnitude);
        for(int i=a+1;i<b;i++){
            var u=raw[i]-raw[a];float sq=(u-v*Clamp01(Vector3.Dot(v,u)/d)).sqrMagnitude;
            if(sq>e){e=sq;m=i;}
        }
        if(m<0){dest.Add(raw[b]);return;}
        CxReduce(raw,a,m,dest);CxReduce(raw,m,b,dest);
    }
    static void CxReach(){
        var programs=QuPrograms(SceneManager.GetActiveScene());
        var fixedInputs=programs.Where(b=>!(b is KeelPassenger)&&b.GetType().GetMethod("Interact").DeclaringType==b.GetType()).OrderBy(b=>QuPath(b.transform)).ToArray();
        var rows=new List<string>{"id\tpoint\tfloor\tdistance\tpath"};
        int index=0;
        foreach(var b in fixedInputs){
            index++;var body=b.GetComponent<Collider>();
            var target=b is KeelhouseHoist ? b.transform.TransformPoint(P(0,0,-1.429f)) : body.bounds.center;
            float range=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(b).proximity;
            for(int i=0;i<36;i++){
                Vector3 side=FleRay(i*PI/18);
                for(float r=.76f;r<range-.04f;r+=.22f){
                    if(!HsFloor(target+side*r,out var hit,.18f,2.47f)||hit.collider==body)continue;
                    var foot=hit.point;
                    if(HsHead(foot,1.61f)!=""||!CxFloor(foot,foot.y,out _))continue;
                    if(!HsLine(foot+Y*1.61f,body,range,out float d,out _,target))continue;
                    rows.Add($"C{index:000}\t{CxStr(foot)}\t{hit.collider.name}\t{d:F3}\t{QuPath(b.transform)}");
                }
            }
        }
        File.WriteAllLines(CxOut+"/Approach.tsv",rows);
    }
    [MenuItem("Tools/Nightjar/Solve Passageways")]
    static void CxSolve(){
        HpClean();if(SceneManager.GetActiveScene().path!=IpScene&&SceneManager.GetActiveScene().path!=CxScene)throw new Exception("Open saved Imprint or Passageways");
        Physics.SyncTransforms();CxReach();
        var node=File.ReadAllLines(CxOut+"/Stops.tsv").Skip(1).Select(l=>l.Split('\t')).ToDictionary(p=>p[0],p=>CxRead(p[1]));
        var ok=new List<string>{"a\tb\tpoints"};
        var bad=new List<string>{"a\tb\tlast\tat\tgoal\tnear"};
        foreach(var line in File.ReadAllLines(CxOut+"/Lane.tsv").Skip(1)){
            var row=line.Split('\t');string name=row[0]+"\t"+row[1]+"\t";
            var points=row[2].Split(' ').Where(t=>t.Length>0).Select(CxRead).ToList();
            points.Insert(0,node[row[0]]);points.Add(node[row[1]]);
            var guide=new List<Vector3>{points[0]};var path=new List<Vector3>();int attempts=0;
            for(int i=1;i<points.Count;i++){
                var a=points[i-1];var b=points[i];int n=Max(1,CeilToInt(CxLen(a,b)/.136f));
                for(int j=1;j<=n;j++)guide.Add(Vector3.Lerp(a,b,j/(float)n));
            }
            bool clear=true;
            for(int i=0;i<guide.Count;i++){
                var tail=path.Count==0?guide[0]:path.Last();
                if(CxFloor(guide[i],tail.y,out var p)&&(i<guide.Count-1||Abs(p.y-guide[i].y)<.19f)){
                    path.Add(p);continue;
                }
                bool found=false;int prev=-1;
                if(path.Count>0&&++attempts<=20)foreach(int n in new[]{8,31,90,218}){
                    int end=Min(guide.Count-1,i+n),start=Max(0,path.Count-1-n/2);
                    if(prev==end&&start==0)continue;
                    prev=end;
                    if(CxAround(path,guide,start,end,n<10?550:n<35?2000:5500)){found=true;i=end;break;}
                }
                if(found)continue;
                var near=Physics.OverlapSphere(tail+Y*.69f,1.04f,~0,QueryTriggerInteraction.Ignore);
                bad.Add(name+CxStr(tail)+"\t"+CxStr(guide[i])+"\t"+CxStr(guide.Last())+"\t"+string.Join("|",near.Select(c=>c.name).Distinct().Take(6)));
                clear=false;break;
            }
            if(clear){
                var ret=new List<Vector3>{path[0]};
                int last=0;
                for(int j=1;j<path.Count;j++){
                    if(path.Count<260||Abs(path[j].y-path[j-1].y)>.078f||j==path.Count-1){
                        CxReduce(path,last,j,ret);last=j;
                    }
                }
                ok.Add(name+string.Join(" ",ret.Select(CxStr)));
            }
        }
        File.WriteAllLines(CxOut+"/Solved.tsv",ok);File.WriteAllLines(CxOut+"/Unsolved.tsv",bad);
        CxLog($"Solved {ok.Count-1} paths, {bad.Count-1} unresolved");
    }
 }
}
