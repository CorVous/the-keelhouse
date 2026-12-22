"""Trial district frame geometry over fixed first-pass views."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage=sys.argv[1] if len(sys.argv)>1 else 'Spar'
assert stage in ('Spar','SparHigh','SparRange')
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=r'''
 var indices97=new[]{2415,2417,2651,2897};
 var districts97=new HashSet<int>();
 var survey97=new List<string>{"index\trenderer\tdistrict\tcount\tenter\tleave\toffset\tcut\tclearance"};
 var trials97=new List<string>{"key\tdistrict\tangle\tpitch\tboundary\tnearArea\tfarArea\tchange\tpeak\trepeat"};
 foreach(var i in indices97){
  var final97=members[i].Last();
  foreach(var r in final97.renderers){
   var found=Enumerable.Range(0,centers.Length).Where(h=>Enumerable.Range(starts[h],starts[h+1]-starts[h]).Any(j=>details[j]==Shown(r))).ToArray();
   if(found.Length!=1)throw new Exception("District lookup "+i+" "+found.Length);
   int id=found[0];districts97.Add(id);
   float offset=Vector3.Distance(centersLocal[i],centers[id]);
   float cut=sizes[i]/final97.screenRelativeTransitionHeight/(2*Mathf.Tan(Mathf.Deg2Rad*57.5f));
   survey97.Add(string.Join("\t",i,r.name,id,starts[id+1]-starts[id],Mathf.Sqrt(enterSquared[id]),Mathf.Sqrt(leaveSquared[id]),offset,cut,cut-offset-Mathf.Sqrt(leaveSquared[id])));
  }
 }
 System.IO.File.WriteAllLines(outdir+"Survey.tsv",survey97);
 void District97(int id,int mode){
  distant[id].enabled=mode==1;
  for(int j=starts[id];j<starts[id+1];j++)details[j].forceRenderingOff=mode!=0;
 }
 var scales97=new Dictionary<LODGroup,float>();
 try{
 foreach(var g in pool.Concat(mirrors.Values).Distinct()){scales97.Add(g,g.size);g.size/=QualitySettings.lodBias;}
 var tests98=new List<string>{"id\tmode\tmembers\ttris\tcut"};
 var long98=typeof(Nightjar.KeelArrival).Assembly.GetType("Nightjar.KeelDistant").GetMethod("LongMembers",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
 var shapes98=new Dictionary<LODGroup,LOD[]>();
 try{
 foreach(var i in new[]{2650,2651,2652,2653,2415,2417,2897,2899}){
  var group98=pool[i];
  var ll=group98.GetLODs();shapes98[group98]=group98.GetLODs();
  ll[ll.Length-1].screenRelativeTransitionHeight=0;
  group98.SetLODs(ll);
 }
 foreach(int id in districts97){
  var filter98=distant[id].GetComponent<MeshFilter>();
  var start98=filter98.sharedMesh;
  var bounds98=distant[id].localBounds;
  var land98=pool.Where(g=>g.GetLODs().SelectMany(l=>l.renderers).Contains(distant[id])).ToArray();
  string range98=string.Join(" ",land98.Select(g=>g.size*g.transform.lossyScale.x*QualitySettings.lodBias/g.GetLODs()[0].screenRelativeTransitionHeight/(2*Mathf.Tan(57.5f*Mathf.Deg2Rad))));
  var rr98=id==11?new[]{2650,2651,2652,2653}.SelectMany(i=>members[i].Last().renderers).ToArray():
   members[2415][0].renderers.Concat(members[2417][0].renderers).Concat(members[2897][1].renderers).Concat(members[2899][1].renderers).Concat(driver.details.Skip(starts[id]).Take(starts[id+1]-starts[id]).Where(r=>r.name=="Wash Needle stone shoes")).ToArray();
  foreach(float mode98 in new[]{0f,1.5f,3f}){
   var parts98=new List<CombineInstance>();
   var created98=new List<Mesh>();
   try{
    foreach(var r in rr98){
     var old98=r.GetComponent<MeshFilter>().sharedMesh;
     var next98=old98;
     if(mode98>0){
      var indices98=(int[])long98.Invoke(null,new object[]{old98,r.localToWorldMatrix,mode98});
      if(indices98.Length==0)continue;
      next98=UnityEngine.Object.Instantiate(old98);created98.Add(next98);
      next98.SetTriangles(indices98,0);
     }
     parts98.Add(new CombineInstance{mesh=next98,transform=distant[id].worldToLocalMatrix*r.localToWorldMatrix});
    }
    var joined98=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};created98.Add(joined98);
    joined98.CombineMeshes(parts98.ToArray(),true,true);filter98.sharedMesh=joined98;
    distant[id].localBounds=joined98.bounds;
    tests98.Add(string.Join("\t",id,mode98,rr98.Length,joined98.GetIndexCount(0)/3,range98));
    System.IO.File.WriteAllLines(outdir+"Sizes.tsv",tests98);

  for(int edge97=0;edge97<2;edge97++){
   int best=-1;
   for(int j=0;j<24;j++){
    float deg=7.25f+j*15;
    float tilt=new[]{0,4,-4,12,27,1}[(j+j/6)%6];
    var center97=centers[id];float d=Mathf.Sqrt(edge97==0?enterSquared[id]:leaveSquared[id]);
    var v=Quaternion.Euler(-tilt,deg,0)*Vector3.forward;
    var eye97=center97+v*(d+(edge97==0?-.03f:.03f));
    string title="M"+(int)(10*mode98)+"District"+id+"e"+edge97+"v"+j;
    host.transform.position=eye97;host.transform.LookAt(center97);cam.fieldOfView=115;cam.targetTexture=shot;cam.aspect=16f/9;
    District97(id,1-edge97);ready=false;set(eye97,title);
    if(distant[id].enabled!=(edge97==1))throw new Exception("No crossing "+title);
    cam.Render();var after=Snap();
    Color32[] before,off;
    try{
     District97(id,1-edge97);before=Snap();
     District97(id,2);off=Snap();
    }finally{District97(id,edge97);}
    int peak=0;
    for(int k=0;k<after.Length;k++){
     var u=after[k];var w=before[k];
     peak=Mathf.Max(peak,Math.Abs(u.r-w.r)+Math.Abs(u.g-w.g)+Math.Abs(u.b-w.b));
    }
    var on=edge97==0?after:before;var low=edge97==1?after:before;
    int change=Diff(after,before);
    trials97.Add(string.Join("\t",title,id,deg,tilt,edge97,Diff(on,off),Diff(low,off),change,peak,Diff(after,Snap())));
    if(change>best||change>120){
     best=Mathf.Max(change,best);
     Save(on,title+"Near");Save(low,title+"Far");
    }
   }
  }
  System.IO.File.WriteAllLines(outdir+"Trials.tsv",trials97);
 }
   finally{filter98.sharedMesh=start98;distant[id].localBounds=bounds98;foreach(var obj in created98)UnityEngine.Object.DestroyImmediate(obj);}
  }
 }
 }finally{foreach(var kv in shapes98)kv.Key.SetLODs(kv.Value);}
 }finally{foreach(var kv in scales97)kv.Key.size=kv.Value;}
'''
if stage!='Spar':
 ref=ref.replace('g.size/=QualitySettings.lodBias','g.size*=2f/QualitySettings.lodBias').replace('cam.fieldOfView=115','cam.fieldOfView=90')
 if stage=='SparHigh':
  ref=ref.replace('new[]{0f,1.5f,3f}','(id==11?new[]{0f,1.5f}:new[]{3f,5f,8f})')
 else:
  ref=ref.replace('new[]{0f,1.5f,3f}','(id==11?new[]{1.5f,2.25f,3f}:new[]{1.5f,2f,2.5f})')
  ref=ref.replace('  var filter98=', '  if(id==11){enterSquared[id]=300f*300f;leaveSquared[id]=364f*364f;}\n  var filter98=')
(o/(stage+'.cs.txt')).write_text((s[:a]+ref+s[b:]).replace('WalkProfiles',stage),encoding='utf8')
