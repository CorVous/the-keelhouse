"""Check the available margin inside existing LOD levels. Temporary diagnostic only."""
from pathlib import Path
import sys,shutil,csv,statistics as st,collections
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'OakRepeatD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
runner=read(t/'BollardRun.cs.txt').replace('Standard','Normal').replace('Repeat','Full')
tag=sys.argv[1]
assert tag in ['Pier','Cross']
sites= ['Pier'] if tag=='Pier' else ['Right','Arc','ReverseHomes','Rain','ReverseBottom','Bank']
names=['Normal','Recompile','Modest','Half','Third','Extreme','Near','Works','Nacre','Fen','Clay','Other','Full']
body=r'''
 var attached=new Dictionary<MeshRenderer,Material[]>();
 var owns=new List<Shader>();var made=new List<Material>();
 var oldAsync=ShaderUtil.allowAsyncCompilation;
 var sites72=new[]{$SITES};int rounds72=6,frames72=36;var capture72=new[]{0,-15,18};
 var names72=new[]{$MODES};
 var changes91=new List<(LODGroup g,LOD[] l,float size,Vector3 pt,string kind,float clearance,float limit)>();
 var detail91=new List<string>{"name\tshader\tfrom\tto\tfaces\tnext\tcenter\tedge\tratio\tkind"};
 Ready("Pier");
 var planes91=GeometryUtility.CalculateFrustumPlanes(cam);
 foreach(var g in scene.GetRootGameObjects().SelectMany(go=>go.GetComponentsInChildren<LODGroup>(true)).Concat(root.GetComponentsInChildren<LODGroup>(true)).Distinct()){
  if(!g.enabled||!g.gameObject.activeInHierarchy||g.lodCount<2)continue;
  var l=g.GetLODs();
  if(l.Any(v=>!v.renderers.Any()||v.renderers.Any(r=>!r||!r.sharedMaterial||r.sharedMaterial.renderQueue>2500||r.forceRenderingOff||!r.enabled||!r.gameObject.activeInHierarchy||!(r is MeshRenderer)||r.GetComponent<MeshFilter>()?.sharedMesh==null)))continue;
  var scales=g.transform.lossyScale;var eye=host.transform.position;
  float span=g.size*Mathf.Max(Mathf.Abs(scales.x),Mathf.Abs(scales.y),Mathf.Abs(scales.z));
  float d=Vector3.Distance(eye,g.transform.TransformPoint(g.localReferencePoint));
  float proj=span*QualitySettings.lodBias/(Mathf.Max(.01f,d)*2*Mathf.Tan(Mathf.Deg2Rad*cam.fieldOfView*.5f));
  int j=Array.FindIndex(l,x=>proj>=x.screenRelativeTransitionHeight);
  if(j<0||j>=l.Length-1||l[j].screenRelativeTransitionHeight<.0001f||!l[j].renderers.Any(r=>GeometryUtility.TestPlanesAABB(planes91,r.bounds)))continue;
  float edge=Mathf.Sqrt(l.SelectMany(k=>k.renderers).Min(r=>r.bounds.SqrDistance(eye)));
  var sh=l[j].renderers.First().sharedMaterial.shader.name;
  string kind=sh=="Nightjar/Outer Works"?"Works":sh=="Nightjar/Bank nacre"?"Nacre":sh=="Nightjar/Red Fen"?"Fen":sh=="Nightjar/Keelhouse Clay"?"Clay":"Other";
  int count91(int ix)=>l[ix].renderers.Sum(r=>{
   var filter=r.GetComponent<MeshFilter>();var geo=filter.sharedMesh;
   return r.isPartOfStaticBatch?(int)geo.GetIndexCount(((MeshRenderer)r).subMeshStartIndex)/3:(int)geo.GetIndexCount(0)/3;
  });
  detail91.Add(string.Join("\t",g.name,sh,j,j+1,count91(j),count91(j+1),d,edge,proj/l[j].screenRelativeTransitionHeight,kind));
  changes91.Add((g,l,g.size,g.localReferencePoint,kind,edge,proj/l[j].screenRelativeTransitionHeight));
 }
 System.IO.File.WriteAllLines(outdir+"Properties.tsv",detail91);
 var modes91=new Dictionary<string,List<LOD[]>>();
 foreach(var n in names72){
  var arrays91=new List<LOD[]>();
  foreach(var entry in changes91){
   var s=entry.l.ToArray();
   float scale=n=="Modest"?1.35f:n=="Half"?2f:n=="Third"?3f:n=="Extreme"||n=="Near"||n==entry.kind?100f:1f;
   if(n!="Near"&&entry.clearance<24)scale=1f;
   for(int j=0;j<s.Length-1;j++)s[j].screenRelativeTransitionHeight=Mathf.Min(.99999f-j*.00001f,s[j].screenRelativeTransitionHeight*scale);
   arrays91.Add(scale==1f?entry.l:s);
  }
  modes91.Add(n,arrays91);
 }
 void Pick72(string name){
  int idx=0;
  foreach(var q in changes91){
   q.g.SetLODs(modes91[name][idx++]);q.g.size=q.size;q.g.localReferencePoint=q.pt;
  }
 }
 try{
  ShaderUtil.allowAsyncCompilation=false;
'''
runner=runner[runner.index('  var differences72='):].replace(' }finally{',' }finally{\n  Pick72("Normal");')
def quote(s):return ','.join('"'+x+'"' for x in s)
s=(head+body.replace('$SITES',quote(sites)).replace('$MODES',quote(names))+runner+'\n'+tail).replace('Tools/Visit/Output/bench/Output/OakRepeatD','Tools/ThirdVisit/Output/Tiers'+tag)
(o/('Tiers'+tag+'.cs.txt')).write_text(s,encoding='utf8')
def audit(tag,sites,runs,n):
 p=o/('Tiers'+tag)
 q=t/'Evidence/Tiers'/tag
 msg=read(p.with_suffix('.txt'))
 assert all(x in msg for x in ['restored = True','same = True','isDirty = False','Count = 1370']),msg
 q.mkdir(parents=True,exist_ok=True)
 shutil.copyfile(p.with_suffix('.txt'),q/'Result.txt')
 for x in ('Visible Frames Probe' if tag in ['Geometry','Court','Seams','Held'] else 'Grid Properties Frames Probe').split(): shutil.copyfile(p/(x+'.tsv'),q/(x+'.tsv'))
 times=collections.defaultdict(list)
 cpu=collections.defaultdict(list)
 names=[]
 for line in read(p/'Probe.tsv').splitlines():
  site,mode,run,num,submit,duration=line.split('\t')
  key=site,mode,int(run)
  assert len(times[key])==int(num)
  times[key].append(float(duration));cpu[key].append(float(submit))
  if mode not in names:names.append(mode)
 assert len(times)==sites*runs*len(names) and all(len(v)==n for v in times.values())
 center={k:st.median(v[3:-2]) for k,v in times.items()}
 full={k:st.mean(v) for k,v in times.items()}
 rows=[['site','mode','central_ms','gain_vs_controls','gain_vs_compile','wins_vs_compile','rounds','inclusive_ms','inclusive_gain_vs_compile','submit_ms']]
 for site in dict.fromkeys(k[0] for k in times):
  for mode in names:
   keys=[(site,mode,i) for i in range(runs)]
   delta=[center[site,'Recompile',i]-center[k] for i,k in enumerate(keys)]
   ctrl=[(center[site,'Normal',i]+center[site,'Full',i])*.5-center[k] for i,k in enumerate(keys)]
   fullgain=[full[site,'Recompile',i]-full[k] for i,k in enumerate(keys)]
   r=[site,mode,st.median(center[k] for k in keys),st.median(ctrl),st.median(delta),sum(v>0 for v in delta),runs,st.mean(full[k] for k in keys),st.median(fullgain),st.median(x for k in keys for x in cpu[k][3:-2])]
   rows.append([round(x,4) if isinstance(x,float) else x for x in r])
   print(*rows[-1])
 with (q/'Cost.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 for view in p.glob('*.jpg'):
  shutil.copyfile(view,q/view.name)
if 'audit' in sys.argv:audit(tag,len(sites),6,36)
