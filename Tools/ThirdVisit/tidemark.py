"""Test shell and landing detail against the original walk and independent viewing angles."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage='Tidemark'
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=(t/'lace.py').read_text(encoding='utf-8-sig').split("code=r'''")[1].split("'''")[0]
ids=[3771,3788,3790]
ref=ref.replace('$GROUPS',','.join(map(str,ids))).replace('if(!levels77[0].renderers.Any(r=>r&&r.name.StartsWith("Bloom Lace stair mantle ")))','if(!levels77[0].renderers.Any(r=>r&&(r.name.StartsWith("Wash Needle ")||r.name.StartsWith("Vela - ")||r.name.StartsWith("Mending Spare cloth "))))')
ref=ref.replace(r'group\tview\ttier\tto\tdistance\trgb\tpriorVisible\tnextVisible\tpriorArea\tnextArea\tlost\tadded\trepeat',r'group\tkey\ttier\tdistance\tdegrees\tpitch\tcut\tpeak\tover8\tmask\thalfMask\tnoDraw\thidden\tforcedNearError\tforcedFarError\trepeat')
ref=ref[:ref.index('  void Compare77(')]+r'''
  if(copyGroups[idx].Length!=0)throw new Exception("Unexpected proxy "+idx);
  foreach(var kv in old77)kv.Key.size=kv.Value/QualitySettings.lodBias;
  int last96=levels77.Length-1;
  float nominal96=sizes[idx]/levels77[last96].screenRelativeTransitionHeight;
  float range96=nominal96/(2*Mathf.Tan(57.5f*Mathf.Deg2Rad));
  if(float.IsInfinity(range96))throw new Exception("No cut "+idx);
  int best96=-1;
  for(int j=0;j<49;j++){
   bool near96=j==48;
   float angle=near96?36f:3.25f+7.5f*j;
   float incline=near96?26f:new[]{0.8f,2.2f,5.3f,1.9f,81f,3.8f,6.9f,4.8f}[(j+j/8)%8];
   float dist96=near96?2.6f:range96;
   string label="Cut"+idx+"v"+j;
   var arm96=Quaternion.Euler(-incline,angle,0)*Vector3.forward;
   var eye96=origin77+arm96*dist96;
   host.transform.position=eye96;host.transform.LookAt(origin77);cam.fieldOfView=115;cam.targetTexture=shot;cam.aspect=16f/9;
   ready=false;set(eye96,label);cam.Render();
   var prior96=Snap();
   var raw96=levels77[last96].renderers;
   int blocked96=raw96.Count(r=>!r.enabled||!r.gameObject.activeInHierarchy||r.forceRenderingOff);
   float start96=gr.size;
   Color32[] Sample96(float mul){
    try{gr.size=start96*mul*dist96/range96;return Snap();}finally{gr.size=start96;}
   }
   var a96=Sample96(1.01f);var b96=Sample96(.99f);
   int err96=Diff(Force77(last96),a96),errFar96=Diff(Force77(-1),b96);
   var first96=Mask77(last96);
   int n=0,m=0,peak=0,low=0;
   for(int p=0;p<a96.Length;p++){
    var u=a96[p];var v=b96[p];
    int change=Math.Abs(u.r-v.r)+Math.Abs(u.g-v.g)+Math.Abs(u.b-v.b);
    peak=Mathf.Max(peak,change);if(change>8)low++;
    if(first96[p].r!=0)n++;if(first96[p].r>127)m++;
   }
   int d=Diff(a96,b96);
   scores77.Add(string.Join("\t",idx,label,last96,Vector3.Distance(eye96,origin77),angle,incline,d,peak,low,n,m,blocked96,raw96.Length,err96,errFar96,Diff(prior96,Snap())));
   if(!near96&&d>best96){
    best96=d;Save(a96,"Peak"+idx+"A");Save(b96,"Peak"+idx+"B");Save(first96,"Peak"+idx+"Mask");
   }
   if(d>120||near96){Save(a96,label+"A");Save(b96,label+"B");Save(first96,label+"Mask");}
  }
  System.IO.File.WriteAllLines(outdir+"Models.tsv",sheet77);
  System.IO.File.WriteAllLines(outdir+"Views.tsv",scores77);
 }
 }finally{
  ResetLevels();foreach(var kv in old77)kv.Key.size=kv.Value;
  cb77.Release();UnityEngine.Object.DestroyImmediate(ink77);UnityEngine.Object.DestroyImmediate(shader77);
 }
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
 foreach(int id in districts97){
  for(int edge97=0;edge97<2;edge97++){
   int best=-1;
   for(int j=0;j<24;j++){
    float deg=7.25f+j*15;
    float tilt=new[]{0,4,-4,12,27,1}[(j+j/6)%6];
    var center97=centers[id];float d=Mathf.Sqrt(edge97==0?enterSquared[id]:leaveSquared[id]);
    var v=Quaternion.Euler(-tilt,deg,0)*Vector3.forward;
    var eye97=center97+v*(d+(edge97==0?-.03f:.03f));
    string title="District"+id+"e"+edge97+"v"+j;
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
 }finally{foreach(var kv in scales97)kv.Key.size=kv.Value;}
'''
(o/(stage+'.cs.txt')).write_text((s[:a]+ref+s[b:]).replace('WalkProfiles',stage),encoding='utf8')
