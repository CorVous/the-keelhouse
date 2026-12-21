"""Draw-order trials on temporary materials. No camera distance or geometry modifications."""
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
names=['Normal','Recompile','ClayLast','WorksFirst','Order','Reverse','LargeLast','LateDistricts','Spatial','Full']
body=r'''
 var sets=new Dictionary<string,Dictionary<MeshRenderer,Material[]>>();
 var attached=allr.Where(r=>r.sharedMaterials.Any(m=>m&&m.renderQueue==2000)).ToDictionary(r=>r,r=>r.sharedMaterials);
 var oldAsync=ShaderUtil.allowAsyncCompilation;
 var owns=new List<Shader>();var made=new List<Material>();
 var table91=new Dictionary<(Material,int),Material>();
 var district91=distant.ToHashSet();
 var report91=new List<string>{"name\tshader\tinstances"};
 foreach(var g in attached.Values.SelectMany(p=>p).Where(m=>m&&m.renderQueue==2000).GroupBy(p=>p))
  report91.Add(string.Join("\t",g.Key.name,g.Key.shader.name,g.Count()));
 System.IO.File.WriteAllLines(outdir+"Properties.tsv",report91);
 var sites72=new[]{$SITES};int rounds72=6,frames72=36;var capture72=new[]{0,-15,18};
 var names72=new[]{$MODES};
 try{
  ShaderUtil.allowAsyncCompilation=false;
  Material material91(Material m,MeshRenderer r,string name91){
   if(!m||m.renderQueue!=2000||name91=="Normal"||name91=="Full")return m;
   string shader91=m.shader.name;
   bool clay91=shader91=="Nightjar/Keelhouse Clay",works91=shader91=="Nightjar/Outer Works";
   int q91=2000;
   if(name91=="ClayLast"&&clay91)q91=2030;
   if(name91=="WorksFirst"&&works91)q91=1990;
   if(name91=="Order"||name91=="Reverse"){
    int o91=clay91?3:shader91=="Nightjar/Keelhouse Rivetwork"?2:works91?-1:0;
    q91+=o91*(name91=="Reverse"?-1:1);
   }
   if(name91=="LargeLast")q91+=(int)Mathf.Clamp(Mathf.Floor(Mathf.Log(Mathf.Max(1,r.bounds.extents.magnitude),2)),0,12);
   if(name91=="LateDistricts"&&district91.Contains(r))q91+=5;
   if(name91=="Spatial")q91+=(int)Mathf.Min(100,Mathf.Sqrt(r.bounds.SqrDistance(host.transform.position))/40);
   if(!table91.TryGetValue((m,q91),out var copy91)){
    copy91=new Material(m){hideFlags=HideFlags.HideAndDontSave,renderQueue=q91};made.Add(copy91);table91.Add((m,q91),copy91);
   }return copy91;
  }
  void Pick72(string n91){
   if(sets.TryGetValue(n91,out var map91)){foreach(var pr91 in map91)pr91.Key.sharedMaterials=pr91.Value;return;}
   map91=new Dictionary<MeshRenderer,Material[]>();
   foreach(var p91 in attached){
    if(n91=="Normal"||n91=="Full"){p91.Key.sharedMaterials=p91.Value;continue;}
    var arr91=(Material[])p91.Value.Clone();
    for(int j=0;j<arr91.Length;j++)arr91[j]=material91(arr91[j],p91.Key,n91);
    p91.Key.sharedMaterials=arr91;map91[p91.Key]=arr91;
   }
   if(map91.Count>0)sets.Add(n91,map91);
  }
'''
runner=runner[runner.index('  var differences72='):].replace('Ready(place72);','Ready(place72);sets.Remove("Spatial");')
def quote(s):return ','.join('"'+x+'"' for x in s)
s=(head+body.replace('$SITES',quote(sites)).replace('$MODES',quote(names))+runner+'\n'+tail).replace('Tools/Visit/Output/bench/Output/OakRepeatD','Tools/ThirdVisit/Output/Order'+tag)
(o/('Order'+tag+'.cs.txt')).write_text(s,encoding='utf8')
def audit(tag,sites,runs,n):
 p=o/('Order'+tag)
 q=t/'Evidence/Order'/tag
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
