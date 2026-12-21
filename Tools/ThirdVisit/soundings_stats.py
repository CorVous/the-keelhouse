"""Rotated tests with two original controls. Keep raw measurements and first waits."""
from pathlib import Path
import csv,collections,sys,shutil,statistics as stats
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence/Soundings'
def rows(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def save(p,table):
 with p.open('w',newline='',encoding='utf8') as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows(table)
def take(k,files):
 p=o/('Soundings'+k)
 d=e/k;d.mkdir(parents=True,exist_ok=True)
 note=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(x in note for x in ['same = True','restored = True','isDirty = False','Count = 1370']),note
 shutil.copyfile(p.with_suffix('.txt'),d/'Result.txt')
 for j in files.split():shutil.copyfile(p/j,d/j)
 return p,d
def measure(p,d,count,rounds,sites):
 vals=collections.defaultdict(list)
 submit=collections.defaultdict(list)
 for line in (p/'Probe.tsv').read_text().splitlines():
  view,mode,q,n,call,ms=line.split('\t')
  key=view,mode,int(q)
  assert int(n)==len(vals[key])
  vals[key].append(float(ms));submit[key].append(float(call))
 assert all(len(v)==count for v in vals.values())
 med={k:stats.median(x[3:-2]) for k,x in vals.items()}
 assert len({k[0] for k in vals})==sites
 summary=[['view','mode','median','gain','wins','rounds','submit','full_mean']]
 for view in dict.fromkeys(k[0] for k in vals):
  for mode in dict.fromkeys(k[1] for k in vals):
   k=[(view,mode,q) for q in range(rounds)]
   changes=[(med[view,'Normal',q]+med[view,'Full',q])*.5-med[view,mode,q] for q in range(rounds)]
   v=[view,mode,round(stats.median(med[j] for j in k),4),round(stats.median(changes),4),sum(g>0 for g in changes),rounds,round(stats.median(z for j in k for z in submit[j][3:-2]),4),round(stats.mean(z for j in k for z in vals[j]),4)]
   summary.append(v);print(*v)
 save(d/'Summary.tsv',summary)
if 'cost' in sys.argv:
 p,d=take('Cost','Probe.tsv Visible.tsv Pier.jpg')
 measure(p,d,36,6,1)
 objects=rows(p/'Visible.tsv')
 for category in ('shader','tier','material'):
  a=collections.defaultdict(list)
  for r in objects:a[r[category]].append(r)
  summary=sorted([[k,len(rr),sum(int(x['faces']) for x in rr),sum(int(x['verts']) for x in rr)] for k,rr in a.items()],key=lambda r:-r[2])
  save(d/(category+'.tsv'),[['name','count','faces','vertices'],*summary])
  print(category,summary[:6])
 print('total',len(objects),sum(int(x['faces']) for x in objects))
 for r in sorted(objects,key=lambda x:-int(x['faces']))[:9]:print(r['name'][:40],r['faces'],r['material'],r['tier'],r['clearance'])
if 'order' in sys.argv:
 p,d=take('Order','Probe.tsv Pixels.tsv')
 measure(p,d,42,6,1)
 for x in rows(p/'Pixels.tsv'):print(x['mode'],x['peak'],x['above8'],x['above32'])
if 'compare' in sys.argv:
 p,d=take('Compare','Probe.tsv Pixels.tsv Materials.tsv RightNormal.jpg RightLayers.jpg PierNormal.jpg PierLayers.jpg Water_DivingNormal.jpg Water_DivingLayers.jpg')
 measure(p,d,42,4,10)
 tests=rows(d/'Summary.tsv')
 images=rows(d/'Pixels.tsv')
 assert len(images)==len(tests)==60
 for mode in ('Clone','Layers','Hull','Early'):
  x=[r for r in tests if r['mode']==mode]
  y=[r for r in images if r['mode']==mode]
  print('Trial',mode,'gains',[float(r['gain']) for r in x], 'mean',round(stats.mean(float(r['gain']) for r in x),4),'wins',sum(int(r['wins']) for r in x),'peak',max(int(r['peak']) for r in y),'above8',sum(int(r['above8']) for r in y))

for key,nsites,nrounds in [('Depth',1,8),('DepthHold',7,4)]:
 if key.lower() in sys.argv:
  p,d=take(key,'Probe.tsv Frames.tsv Grid.tsv Properties.tsv')
  measure(p,d,46,nrounds,nsites)
  for f in rows(p/'Frames.tsv'):
   if nsites==1 or int(f['over8'])>0: print(f['site'],f['mode'],f['peak'],f['over2'],f['over8'])
  for q in p.glob('Pier*.jpg'):shutil.copyfile(q,d/q.name)

if 'depthhold' in sys.argv:
 p=e/'DepthHold'
 data=rows(p/'Summary.tsv')
 assert len(data)==49
 base=[r['view'] for r in data if r['mode']=='Normal']
 def get(view,mode):return next(float(x['gain']) for x in data if x['view']==view and x['mode']==mode)
 out=[['site','variant','vs_control','vs_recompile','vs_inline']]
 for mode in ('Position','Only','Pass'):
  g=[]
  for site in base:
   x=get(site,mode); vals=[x,x-get(site,'Recompile'),x-get(site,'Inline')]
   out.append([site,mode,*[round(z,5) for z in vals]]);g.append(vals)
  print(mode,'averages',[round(stats.mean(seq),5) for seq in zip(*g)],'better than inline',sum(r[2]>0 for r in g),'all', [round(x[2],4) for x in g])
 save(p/'Contrast.tsv',out)
 for mode in ('Normal','Recompile','Inline','Position','Only','Pass','Full'):
  fs=[r for r in rows(p/'Frames.tsv') if r['mode']==mode]
  assert len(fs)==7
  print('RGB',mode,max(int(r['peak']) for r in fs),sum(int(r['over2']) for r in fs),sum(int(r['over8']) for r in fs))

