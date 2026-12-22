"""Probe the actual distance version and inspect both sides of every Salt oak strip."""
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
 var sideLog=new List<string>{"Triangle\tSide\tHit\tDelta047\tDelta083\tRepeat"};
 var cover7=distant[48];var packed7=cover7.GetComponent<MeshFilter>().sharedMesh;
 var clone7=EditorUtility.CreateGameObjectWithHideFlags("Salt oak",HideFlags.HideAndDontSave);
 try{
  var occupied7=scene.GetRootGameObjects().SelectMany(z=>z.GetComponentsInChildren<Renderer>(true)).Select(z=>z.gameObject.layer).ToHashSet();
  int empty7=Enumerable.Range(8,24).Reverse().First(z=>!occupied7.Contains(z));
  clone7.layer=empty7;clone7.transform.SetPositionAndRotation(cover7.transform.position,cover7.transform.rotation);clone7.transform.localScale=cover7.transform.lossyScale;
  clone7.AddComponent<MeshFilter>().sharedMesh=packed7;
  clone7.AddComponent<MeshRenderer>().sharedMaterial=cover7.sharedMaterial;
  cam.targetTexture=shot;cam.aspect=16f/9;cam.cullingMask=1<<empty7;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.fieldOfView=81;
  var raw7=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/DepthStudy/RangeExtra/Faces.tsv");
  var cul7=cover7.sharedMaterial.GetFloat("_KeelSolidCull");
  int count7=0;
  foreach(int key7 in Enumerable.Range(0,raw7.Length).Where(x=>x%4==2&&x>=54&&x<=102||x%4==0&&x>=252&&x<=284)){
   var parts7=System.Text.RegularExpressions.Regex.Matches(raw7[key7],@"\(([^)]+)\)");
   Vector3 point7(int at7){var a=parts7[at7*2].Groups[1].Value.Split(',').Select(float.Parse).ToArray();return new Vector3(a[0],a[1],a[2]);}
   var centre7=(point7(0)+point7(1)+point7(2))/3f;
   foreach(int side7 in new[]{1,-1}){
    var eye7=centre7+Vector3.up*1.67f*side7+(point7(0)-point7(1)).normalized*1.61f;
    host.transform.position=eye7;host.transform.LookAt(centre7);
    Color32[] read7(float p7){cam.nearClipPlane=p7;return Snap();}
    cam.Render();var first7=read7(.055f);var next7=read7(.047f);var last7=read7(.083f);var ctrl7=read7(.055f);
    int hits7=first7.Count(p7=>p7.r+p7.g+p7.b>0);
    sideLog.Add(string.Join("\t",key7,side7,hits7,Diff(first7,next7),Diff(first7,last7),Diff(first7,ctrl7)));
    if(key7==276||key7==58||key7==260)Save(first7,"Strip"+key7+(side7==1?"Above":"Below"));
    count7++;
   }
  }
  if(count7!=44)throw new Exception("Missing samples "+count7);
 }finally{UnityEngine.Object.DestroyImmediate(clone7);}
 System.IO.File.WriteAllLines(outdir+"Sides.tsv",sideLog);
'''
s=(s[:i]+body+s[j:]).replace('FarSideWalk','Range'+tag)
(O/('Range'+tag+'.cs.txt')).write_text(s,encoding='utf-8')
