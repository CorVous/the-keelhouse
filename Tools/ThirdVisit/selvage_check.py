"""Compare settled Second Wash switches at identical camera positions."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Selvage'
e.mkdir(exist_ok=True)
def table(p):return list(csv.DictReader(p.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def save(name,rows):
 with (e/(name+'.tsv')).open('w',newline='') as f:
  w=csv.DictWriter(f,fieldnames=rows[0].keys(),delimiter='\t',lineterminator='\n')
  w.writeheader();w.writerows(rows)
def read(tag):
 src=o/('Selvage'+tag)
 report=src.with_suffix('.txt')
 assert all(q in report.read_text(encoding='utf-8-sig') for q in ['same = True','isDirty = False','restored = True','built = 2136'])
 dst=e/tag
 dst.mkdir(exist_ok=True)
 shutil.copy(report,dst/'Restore.txt')
 for f in src.glob('*.tsv'):shutil.copy(f,dst/f.name)
 for id in ('805','1383'):
  for bearing in (321,313):
   for mode in ('local','far'):
    f=src/f'{id}_{bearing}_-1{mode}.jpg'
    shutil.copy(f,dst/f.name)
 return table(src/'Steps.tsv')
base=read('Stock');current=read('Saved')
def key(row):return tuple(row[k] for k in ['cohort','code','zone','yaw','height','fov','bias','travel','offset','eye'])
assert len(base)==len(current)==len(set(map(key,base)))==216 and list(map(key,base))==list(map(key,current))
for r in base+current:assert int(r['residual'])==0,r
pairs=[]
for a,b in zip(base,current):
 r={k:v for k,v in b.items() if k in ['cohort','code','zone','yaw','height','fov','bias','travel','offset','eye']}
 for k in ['pop','missing','extra','proxysignal','locsignal']:
  r[k+'_old']=int(a[k])
  r[k+'_new']=int(b[k])
 r['change']=r['pop_new']-r['pop_old']
 pairs.append(r)
save('Pairs',pairs)
for desc in ['First','Hold','New','295','504','all']:
 q=[r for r in pairs if desc=='all' or desc in (r['zone'],r['cohort'])]
 print(desc,len(q),'both visible',sum(min(r['locsignal_new'],r['proxysignal_new'],r['locsignal_old'],r['proxysignal_old'])>0 for r in q),
   'old,new',sum(x['pop_old'] for x in q),sum(x['pop_new'] for x in q),'worse',sum(x['change']>0 for x in q),'max delta',max(x['change'] for x in q))
def report(row):return [row[k] for k in ('cohort','code','yaw','travel','offset','pop_old','pop_new','change')]
print('Worst after', [report(x) for x in sorted(pairs,key=lambda x:-x['pop_new'])[:4]])
print('Increases',[report(x) for x in sorted(pairs,key=lambda x:-x['change'])[:5]])
prior=table(t/'Evidence'/'Warp'/'Regressions.tsv')
again=[x for x in pairs if any(all(q[k]==x[k] for k in ('code','zone','travel','offset','eye')) for q in prior)]
assert len(again)==7
print('Prior regressions',[report(x) for x in again])
save('PriorRegressions',again)
corners=table(e/'Saved'/'Corners.tsv')
buffers=table(e/'Saved'/'Buffers.tsv')
assert len(buffers)==5 and all(x['complete']=='True' for x in buffers)
assert all(float(x['separation_mm'])<=.30 and float(x['normal_error'])<.001 and x['material_equal']=='True' and
 all(int(x[k])==0 for k in ['colour_errors','uv3_errors','outside']) and
 (x['retained']==x['faces'] or x['part'].startswith('Wash Sorting')) for x in corners)
print('Faces tested',sum(int(x['retained']) for x in corners),'max mm',max(float(x['separation_mm']) for x in corners))
print('Buffers',sum(int(x['buffer_bytes']) for x in buffers))

