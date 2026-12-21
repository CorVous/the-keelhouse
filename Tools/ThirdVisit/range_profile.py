"""Repeat original Shoal VOD poses under a small change of the depth projection only."""
from pathlib import Path
import sys
T=Path(__file__).resolve().parent
O=T/'Output'
tag=sys.argv[1]
assert tag in ['Baseline','Recheck']
s=(O/'FarSideWalk.cs.txt').read_text(encoding='utf-8-sig')
i=s.index(' var roster=new List<string>();var cuts=')
j=s.index(' }finally{foreach(var entry7 in restoredLevels)',i)
body=r'''
 var depthLog=new List<string>{"Index\tName\tMesh\tVertices\tCull\tPoint\tRadius\tEye\tAt\tEnabled\tTriangles\tBottom\tTop"};
 var focus=new Vector3(1290.473f,110.11f,-1251.293f);
 foreach(var eye in new[]{focus+new Vector3(1.61f,1.67f,0),focus+new Vector3(250,90,0),focus+new Vector3(950,150,0),focus+new Vector3(2500,-45,0)}){
  host.transform.position=eye;host.transform.LookAt(focus);ready=false;set(eye,eye.ToString());
  for(int j7=0;j7<distant.Length;j7++){
   var r=distant[j7];if(!r||!r.sharedMaterial||!r.GetComponent<MeshFilter>()||!r.bounds.Contains(focus+Vector3.up*.0001f)&&r.bounds.SqrDistance(focus)>1.0f)continue;
   var mat=r.sharedMaterial;var m=r.GetComponent<MeshFilter>().sharedMesh;
   var verts=m.vertices;var ts=m.triangles;
   int top7=0,bottom7=0;
   for(int a=0;a<ts.Length;a+=3){
    Vector3 pt(int k)=>r.transform.TransformPoint(verts[ts[a+k]])-focus;
    var v1=pt(0);var v2=pt(1);var v3=pt(2);
    if(Mathf.Abs(v1.y)+Mathf.Abs(v2.y)+Mathf.Abs(v3.y)>.003f)continue;
    if(Mathf.Min(v1.z,Mathf.Min(v2.z,v3.z))>0||Mathf.Max(v1.z,Mathf.Max(v2.z,v3.z))<0)continue;
    if(Mathf.Min(v1.x,Mathf.Min(v2.x,v3.x))>0||Mathf.Max(v1.x,Mathf.Max(v2.x,v3.x))<0)continue;
    if(Vector3.Cross(v2-v1,v3-v1).y>0)top7++;else bottom7++;
   }
   depthLog.Add(string.Join("\t",j7,r.name,m.name,m.vertexCount,mat.HasProperty("_KeelSolidCull")?mat.GetFloat("_KeelSolidCull"):-1,centers[j7],Mathf.Sqrt(leaveSquared[j7]),eye,Vector3.Distance(eye,centers[j7]),r.enabled,ts.Length/3,bottom7,top7));
  }
 }
 System.IO.File.WriteAllLines(outdir+"Depth.tsv",depthLog);
'''
s=(s[:i]+body+s[j:]).replace('FarSideWalk','Range'+tag)
(O/('Range'+tag+'.cs.txt')).write_text(s,encoding='utf-8')
