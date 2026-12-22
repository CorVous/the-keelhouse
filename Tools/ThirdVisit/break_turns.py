"""Measure paired desktop gains including untouched locations. Do not edit the scene."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
base=(o/'BreakCost.cs.txt').read_text(encoding='utf-8-sig')
mesh=(o/'BreakCheck.cs.txt').read_text(encoding='utf-8-sig')
s=base[:base.index(' var pool=scene.')]+mesh[mesh.index(' var temporary=new List<Mesh>();'):mesh.index(' var all33=')]
s+=r'''
 var table32=new List<string>{"district\tfaces\tcandidate\treference\tvertices\ttrialVertices\tentry\texit"};
 var candidates32=new Dictionary<int,(MeshFilter filter,Mesh full,Mesh test,Mesh reference,Bounds box,float entry,float exit)>();
 var baseline32=new List<string>{"site\tmode\tcount\toriginal\tnow\tpdiff60\tpdiff24\tmax"};
 try{
  for(int i=0;i<live.Count;i++){
   var q=live[i];var f=q.r.GetComponent<MeshFilter>();
   var fine=f.sharedMesh;var simple=driver.distant[i].GetComponent<MeshFilter>().sharedMesh;
   float radius=Vector3.Distance(q.c,q.r.bounds.center)+q.r.bounds.extents.magnitude;
   if(simple==fine||simple.subMeshCount!=1||fine.subMeshCount!=1||simple.GetIndexCount(0)*2>fine.GetIndexCount(0)||fine.GetIndexCount(0)<30000||driver.distant[i].sharedMaterial!=q.r.sharedMaterial)continue;
   var trial=Taper(q.r,fine,.6f);
   float entry=Mathf.Ceil(780+radius),exit=Mathf.Ceil(876+radius);
   candidates32.Add(i,(f,fine,trial,simple,q.r.localBounds,entry,exit));
   table32.Add(string.Join("\t",i,fine.GetIndexCount(0)/3,trial.GetIndexCount(0)/3,simple.GetIndexCount(0)/3,fine.vertexCount,trial.vertexCount,entry,exit));
  }
  if(candidates32.Count!=18)throw new Exception("Wrong inventory");
  System.IO.File.WriteAllLines(outdir+"Inventory.tsv",table32);
  foreach(var site32 in new[]{"Pier","Right","ReverseCrest","Arc","LineSound","Rain","Backwash","ReverseHomes","Rail0_9","Water_Backwash","West","LineReturn","WatchSea","Orchard","WatchDavit","ReverseYard","Harp","WatchRoof"}){
   Ready(site32);
   var trials32=new[]{"Original","Coarse","Tapered","Repeat"};
   int count32=0,old32=0,now32=0;
   void Select32(string kind32){
    count32=old32=now32=0;
    foreach(var kv in candidates32){
     var q=live[kv.Key];var g=kv.Value;
     if(Vector3.Distance(q.c,host.transform.position)<=g.exit)continue;
     if(!q.r.enabled)throw new Exception("Missing district");
     var use=kind32=="Tapered"?g.test:kind32=="Coarse"?g.reference:g.full;
     g.filter.sharedMesh=use;q.r.localBounds=g.box;
     old32+=(int)g.full.GetIndexCount(0)/3;now32+=(int)use.GetIndexCount(0)/3;count32++;
    }
   }
   Color32[] rgb32=null;
   foreach(var kind32 in trials32){
    Select32(kind32);
    SaveFrame(site32+kind32);
    var pixels=pic.GetPixels32();if(rgb32==null)rgb32=pixels;
    int high=0,low=0,peak=0;
    for(int j=0;j<pixels.Length;j++){
     var a=rgb32[j];var b=pixels[j];int diff=Math.Abs(a.r-b.r)+Math.Abs(a.g-b.g)+Math.Abs(a.b-b.b);
     if(diff>60)high++;if(diff>24)low++;if(diff>peak)peak=diff;
    }
    baseline32.Add(string.Join("\t",site32,kind32,count32,old32,now32,high,low,peak));
   }
   for(int k=0;k<4;k++){
    foreach(int j in k==0||k==3?new[]{0,1,2,3}:new[]{0,2,1,3}){
      Select32(trials32[j]);Measure(site32,trials32[j],k,42);
    }
   }
   System.IO.File.WriteAllLines(outdir+"Frames.tsv",baseline32);
   System.IO.File.WriteAllLines(outdir+"Intervals.tsv",results);
  }
 }finally{
   foreach(var kv in candidates32){var g=kv.Value;g.filter.sharedMesh=g.full;live[kv.Key].r.localBounds=g.box;}
   foreach(var m in temporary)UnityEngine.Object.DestroyImmediate(m);
 }
'''
s+=base[base.index(' }finally{scope?.Dispose()'):]
s=s.replace('Output/BreakCost','Output/BreakTurns')
(o/'BreakTurns.cs.txt').write_text(s,encoding='utf8')

