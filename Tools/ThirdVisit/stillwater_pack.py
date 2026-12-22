"""Collect installed shader images, selection checks and paired route results."""
from pathlib import Path
import shutil, csv, collections
t=Path(__file__).resolve().parent
o=t/'Output'
d=t/'Evidence'/'Stillwater'
def read(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def save(p,rows):
 with p.open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
p=o/'StillwaterSaved'
comp=read(p/'Compare.tsv')
assert len(set(c['site'] for c in comp))==124
for mode in ['Saved','Control']:
 rows=[c for c in comp if c['mode']==mode]
 print(mode,len(rows),'peak',max(int(c['peak']) for c in rows),'sum above 2,8,32',*[sum(int(c[key]) for c in rows) for key in ('over2','over8','over32')])
 print('worst by pixels over 8',sorted([(int(c['over8']),c['site'],c['pose']) for c in rows],reverse=True)[:3])
slots=read(p/'Slots.tsv')
print('selection',collections.Counter((x['shader'],x['rest'],x['persistent']) for x in slots))
guard=read(o/'StillwaterGuard.tsv')
assert len(guard)==36 and all(x['eligible']==x['selected'] and x['restored']=='True' for x in guard)
shutil.copy(o/'StillwaterGuard.tsv',d/'Guard.tsv')
shutil.copy(p.with_suffix('.txt'),d/'SavedRestore.txt')
for name in ('Compare.tsv','Slots.tsv'):shutil.copy(p/name,d/name)
for site in ['Rain','Backwash','Pier','Water_Backwash','ReverseCrest','Arc','Orchard']:
 for variant in ['Base','Saved']:
  f=site+variant+'.jpg'
  shutil.copy(p/f,d/f)
if (d/'StillwaterDAreas.tsv').exists():
 pairs=[]
 for run in ('Net','Stillwater'):
  pairs.append({r['View']:float(r['MeanMs']) for r in read(d.parent/run/(run+'DAreas.tsv'))})
 a,b=pairs
 assert a.keys()==b.keys() and len(a)==124
 matched=[[k,a[k],b[k],round(a[k]-b[k],6),int(b[k]<5)] for k in sorted(b,key=b.get,reverse=True)]
 save(d/'LocationPairs.tsv',[['view','previous','now','gain_ms','under_5']]+matched)
 print('Faster',sum(x[3]>0 for x in matched),'slower by >0.15',sum(x[3]<-.15 for x in matched))
 print('Under target now',sorted(k for k in b if b[k]<5<=a[k]),'over now',sorted(k for k in b if b[k]>=5>a[k]))
again=d.parent/'StillwaterRepeat'/'StillwaterRepeatDAreas.tsv'
if again.exists():
 c={r['View']:float(r['MeanMs']) for r in read(again)}
 assert a.keys()==c.keys()
 paired=[[k,a[k],b[k],c[k],round(a[k]-(b[k]+c[k])/2,6),int(max(b[k],c[k])<5)] for k in sorted(a,key=lambda k:b[k]+c[k],reverse=True)]
 save(d/'TwoRuns.tsv',[['view','previous','first','repeat','average_gain_ms','both_under_5']]+paired)
 print('Below 5 both',sum(v[-1] for v in paired),'faster both',sum(max(x[2:4])<x[1] for x in paired),'slower both',sum(min(x[2:4])>x[1] for x in paired))
 print('Missed either',[(v[0],v[2],v[3]) for v in paired if not v[-1]])
 print('Missed both', [v[0] for v in paired if min(v[2:4])>=5])

