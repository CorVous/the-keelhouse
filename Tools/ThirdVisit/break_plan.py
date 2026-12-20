"""Evaluate the stored distant meshes against the revised market. Keep study and validation cameras separate."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'LintelEdges.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' var owners22=')]+r'''
 var all33=new List<string>{"district\tmaterial\tmesh\tsource\tfaces\tsimple\tentry\texit\tradius\tvalid"};
 var data33=new List<string>{"district\tdirection\tdistance\tfov\tchange\tcontrol\tcandidate\toriginal\tadded\tlost"};
 for(int i=0;i<live.Count;i++){
  var q=live[i];var f=q.r.GetComponent<MeshFilter>();
  var fine=f.sharedMesh;var simple=driver.distant[i].GetComponent<MeshFilter>().sharedMesh;
  float radius=Vector3.Distance(q.c,q.r.bounds.center)+q.r.bounds.extents.magnitude;
  bool valid=simple!=fine&&simple.subMeshCount==1&&fine.subMeshCount==1&&simple.GetIndexCount(0)<fine.GetIndexCount(0)&&driver.distant[i].sharedMaterial==q.r.sharedMaterial;
  all33.Add(string.Join("\t",i,q.r.sharedMaterial.name,fine.name,simple.name,fine.GetIndexCount(0)/3,simple.GetIndexCount(0)/3,Mathf.Sqrt(enterSquared[i]),Mathf.Sqrt(leaveSquared[i]),radius,valid));
 }
 System.IO.File.WriteAllLines(outdir+"Inventory.tsv",all33);
 foreach(int i in new[]{316,319}){
  var q=live[i];var f=q.r.GetComponent<MeshFilter>();
  var fine=f.sharedMesh;var simple=driver.distant[i].GetComponent<MeshFilter>().sharedMesh;
  var box=q.r.localBounds;
  try{
   for(int j=0;j<6;j++)foreach(float distance in new[]{330f,460f,640f,900f}){
    var offset=Quaternion.Euler(new[]{-1f,-3f,1f,-25f,-39f,-10f}[j],new[]{14,-84,163,101,215,305}[j],0)*Vector3.forward;
    host.transform.position=q.c+distance*offset;host.transform.LookAt(q.c);
    cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=new[]{90f,80f,104f,78f,70f,96f}[j];
    var name="Q"+i+"D"+j+"R"+(int)distance;
    ready=false;set(host.transform.position,name);
    if(!q.r.enabled)throw new Exception("Not far "+name);
    var a=Snap();
    f.sharedMesh=simple;q.r.localBounds=box;
    var b=Snap();
    q.r.forceRenderingOff=true;var blank=Snap();q.r.forceRenderingOff=false;
    f.sharedMesh=fine;q.r.localBounds=box;
    var c=Snap();
    int plus33=0,minus33=0;
    bool distinct33(Color32 x,Color32 y)=>Math.Abs(x.r-y.r)+Math.Abs(x.g-y.g)+Math.Abs(x.b-y.b)>60;
    for(int z=0;z<a.Length;z++){
     bool aa=distinct33(a[z],blank[z]),bb=distinct33(b[z],blank[z]);
     if(aa&&!bb)minus33++;
     if(!aa&&bb)plus33++;
    }
    data33.Add(string.Join("\t",i,j,distance,cam.fieldOfView,Diff(a,b),Diff(a,c),Diff(b,blank),Diff(a,blank),plus33,minus33));
    Save(a,name+"a");Save(b,name+"b");
   }
  }finally{f.sharedMesh=fine;q.r.localBounds=box;q.r.forceRenderingOff=false;}
 }
 System.IO.File.WriteAllLines(outdir+"Results.tsv",data33);
''' + s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
s=s.replace('Output/LintelEdges','Output/BreakPilot')
(o/'BreakPilot.cs.txt').write_text(s,encoding='utf8')

