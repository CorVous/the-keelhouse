"""Test shell and landing detail against the original walk and independent viewing angles."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage='Laneway'
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=(t/'lace.py').read_text(encoding='utf-8-sig').split("code=r'''")[1].split("'''")[0]
ids=[2415,2417,2651,2897,*range(3769,3791)]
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
  for(int j=0;j<25;j++){
   bool near96=j==24;
   float angle=near96?36f:11.5f+15f*j;
   float incline=near96?26f:new[]{1.5f,9f,19f,42f,66f,31f,4f,55f}[(j+j/8)%8];
   float dist96=near96?Mathf.Min(11.149f,range96*.5f):range96;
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
'''
(o/(stage+'.cs.txt')).write_text((s[:a]+ref+s[b:]).replace('WalkProfiles',stage),encoding='utf8')
