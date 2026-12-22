"""Check installed geometry, then open the reserved bearings and compare the adjacent quarter."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage='CrossingAudit' if sys.argv[1:]==['initial'] else 'CrossingFinal'
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=r'''
 var survey97=new List<string>{"index\tname\ttriangles\tinbound\toutbound\tgroups\tterminal\tstandalone\tcut\tshader"};
 var trials97=new List<string>{"key\tdistrict\tangle\tpitch\tboundary\tnearArea\tfarArea\tchange\tpeak\trepeat"};
 var parts99=new List<string>{"id\tgroup\tname\ttiers\tend\tstandalone"};
 var ranges99=new List<string>{"id\tname\tcut\tcenter\tradius"};
 int[] district99={11,324,325};
 bool valid99=true;
 foreach(var id in district99){
  var districtSet99=driver.details.Skip(starts[id]).Take(starts[id+1]-starts[id]).ToHashSet();
  var incoming99=distant[id];
  var mesh99=incoming99.GetComponent<MeshFilter>().sharedMesh;
  var set99=Enumerable.Range(0,pool.Length).Where(i=>members[i][0].renderers.Any(districtSet99.Contains)&&members[i].Length>=2).ToArray();
  var single99=districtSet99.Except(set99.SelectMany(i=>members[i]).SelectMany(l=>l.renderers)).ToArray();
  int zero99=set99.Count(i=>members[i].Last().screenRelativeTransitionHeight==0);
  foreach(int i in set99)parts99.Add(string.Join("\t",id,i,members[i][0].renderers[0].name,members[i].Length,members[i].Last().screenRelativeTransitionHeight,false));
  foreach(var x99 in single99)parts99.Add(string.Join("\t",id,-1,x99.name,-1,-1,true));
  var halos99=pool.Concat(shadowRoot.GetComponentsInChildren<LODGroup>(true)).Distinct().Where(g=>g.GetLODs().SelectMany(l=>l.renderers).Contains(incoming99)).ToArray();
  float reach99=-1;
  foreach(var g in halos99){
   var scale99=g.transform.lossyScale;
   var height99=g.GetLODs().Last().screenRelativeTransitionHeight;
   reach99=height99==0?float.PositiveInfinity:g.size*Mathf.Max(scale99.x,scale99.y,scale99.z)/height99/(2*Mathf.Tan(Mathf.Deg2Rad*57.5f));
   ranges99.Add(string.Join("\t",id,g.name,reach99,g.transform.TransformPoint(g.localReferencePoint).ToString("F3"),incoming99.bounds.extents.magnitude));
  }
  var tris99=mesh99.GetIndexCount(0)/3;
  survey97.Add(string.Join("\t",id,mesh99.name,tris99,Mathf.Sqrt(enterSquared[id]),Mathf.Sqrt(leaveSquared[id]),set99.Length,zero99,single99.Length,reach99,incoming99.sharedMaterial.shader.name));
  if(id!=325&&(set99.Length!=4||zero99!=4||tris99!=(id==11?53278:34172)||!mesh99.name.EndsWith(" crossing")))valid99=false;
  if(id!=325&&$FINAL&&!float.IsPositiveInfinity(reach99))valid99=false;
 }
 System.IO.File.WriteAllLines(outdir+"Survey.tsv",survey97);
 System.IO.File.WriteAllLines(outdir+"Parts.tsv",parts99);
 System.IO.File.WriteAllLines(outdir+"Cutoffs.tsv",ranges99);
 if(Mathf.Abs(Mathf.Sqrt(enterSquared[11])-300f)>.01f||Mathf.Abs(Mathf.Sqrt(leaveSquared[11])-364f)>.01f)valid99=false;
 if(valid99){
 void District97(int id,int mode){
  distant[id].enabled=mode==1;
  for(int j=starts[id];j<starts[id+1];j++)details[j].forceRenderingOff=mode!=0;
 }
 int failures99=0;
 foreach(string profile99 in new[]{"Wide","High","Reserve","Deck"}){
  if(profile99=="Reserve"&&failures99!=0)break;
  bool reserve99=profile99=="Reserve",deck99=profile99=="Deck";
  float fov99=reserve99?98f:deck99?106f:profile99=="Wide"?115f:90f;
  float bias99=reserve99?1.5f:profile99=="Wide"?1f:2f;
  int count99=reserve99?32:deck99?16:24;
 var scales97=new Dictionary<LODGroup,float>();
 try{
 foreach(var g in pool.Concat(mirrors.Values).Distinct()){scales97.Add(g,g.size);g.size*=bias99/QualitySettings.lodBias;}
 foreach(int id in district99){
  if(id==325&&!deck99&&!reserve99)continue;
  int slot99=Array.IndexOf(skylineIds99,id);
  var mf99=previewSky.skylineFilters[slot99];
  var close99=previewSky.skylineDetailed[slot99];var far99=previewSky.skylineReduced[slot99];
  if(mf99!=distant[id].GetComponent<MeshFilter>())throw new Exception("District filter mismatch "+id);
  for(int step99=0;step99<($FINAL?4:2);step99++){
   int edge97=step99%2;bool horizon99=step99>=2;
   int best=-1;
   for(int j=0;j<count99;j++){
    float deg=reserve99?11.625f+j*11.25f:deck99?8.75f+22.5f*j:7.25f+j*15;
    float tilt=reserve99?new[]{1,6,16,-2,3,7,23,0}[j%8]:new[]{0,4,-4,12,27,1}[(j+j/6)%6];
    var center97=centers[id];float d=Mathf.Sqrt(edge97==0?enterSquared[id]:leaveSquared[id]);
    if(horizon99)d=Mathf.Sqrt(edge97==0?previewSky.skylineEntry[slot99]:previewSky.skylineExit[slot99]);
    if(deck99)tilt=Mathf.Asin((3f-center97.y)/(d+(edge97==0?-.03f:.03f)))*Mathf.Rad2Deg;
    var v=Quaternion.Euler(-tilt,deg,0)*Vector3.forward;
    var eye97=center97+v*(d+(edge97==0?-.03f:.03f));
    string title=profile99+(horizon99?"Horizon":"District")+id+"e"+edge97+"v"+j;
    host.transform.position=eye97;host.transform.LookAt(center97);cam.fieldOfView=fov99;cam.targetTexture=shot;cam.aspect=16f/9;
    District97(id,horizon99?1:1-edge97);
    if(horizon99)mf99.sharedMesh=edge97==0?far99:close99;
    ready=false;set(eye97,title);
    if(distant[id].enabled!=(horizon99||edge97==1)||mf99.sharedMesh!=(horizon99&&edge97==1?far99:close99))throw new Exception("No crossing "+title);
    cam.Render();var after=Snap();
    Color32[] before,off;
    try{
     if(horizon99)mf99.sharedMesh=edge97==0?far99:close99;
     else District97(id,1-edge97);
     before=Snap();
     District97(id,2);off=Snap();
    }finally{District97(id,horizon99?1:edge97);if(horizon99)mf99.sharedMesh=edge97==0?close99:far99;}
    int peak=0;
    for(int k=0;k<after.Length;k++){
     var u=after[k];var w=before[k];
     peak=Mathf.Max(peak,Math.Abs(u.r-w.r)+Math.Abs(u.g-w.g)+Math.Abs(u.b-w.b));
    }
    var on=edge97==0?after:before;var low=edge97==1?after:before;
    int change=Diff(after,before);
    trials97.Add(string.Join("\t",title,id,deg,tilt,edge97,Diff(on,off),Diff(low,off),change,peak,Diff(after,Snap())));
    if(change>120&&!horizon99)failures99++;
    if(change>best||change>120){
     best=Mathf.Max(change,best);
     Save(on,title+"Near");Save(low,title+"Far");
    }
   }
  }
  System.IO.File.WriteAllLines(outdir+"Trials.tsv",trials97);
 }
 }finally{foreach(var kv in scales97)kv.Key.size=kv.Value;}
 }
 }
'''
from crossing_slots import crossings
ref=ref.replace('$FINAL','true' if stage=='CrossingFinal' else 'false')
(o/(stage+'.cs.txt')).write_text(crossings(s[:a]+ref+s[b:]).replace('WalkProfiles',stage),encoding='utf8')
