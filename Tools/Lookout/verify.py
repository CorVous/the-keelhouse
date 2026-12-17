import math,struct
from pathlib import Path
from collections import Counter,defaultdict
D=Path('Tools/Lookout/Output')
def table(name):return [l.split('\t')for l in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
from statistics import median
def times():
 samples=table('Samples')
 for name in dict.fromkeys(x[0]for x in samples):
  a,b=([float(t) for n,j,u,t in samples if n==name and u==side and int(j)>=0]for side in ['0','1'])
  assert len(a)==len(b)==18
  delta=[y-x for x,y in zip(a,b)]
  yield name,round(median(a),3),round(median(b),3),round(median(delta),3),sum(d<0 for d in delta)
def read(tag):
 stock=table(tag+'/Stock')
 views={key:[stock[int(i)]for i in v.split(',')] for key,v in table(tag+'/Visible')}
 for key,count,tris in table(tag+'/Cost'):
  assert len(views[key])==int(count)
  assert sum(int(q[4])for q in views[key])==int(tris)
 return views
before,after=read('Before'),read('After')
assert before.keys()==after.keys()and len(after)==36
near={row[-1]:row[0] for row in table('FineBuffers')}
far={'Lookout' if key=='1' else 'Lookout '+key:key for key in near.values()}
assets={q[0]:q for q in table('Plan')}
out=[]; picked=set();original=set()
for key,new in after.items():
 old=before[key]
 def others(rows):
  return Counter(tuple(r[1:])for r in rows if r[3]not in near and r[3]not in far)
 assert others(old)==others(new),key
 orig=Counter(near[q[3]]for q in old if q[3] in near)
 selected=[near[q[3]]for q in new if q[3] in near]
 cheaper=[far[q[3]]for q in new if q[3] in far]
 assert orig==Counter(selected+cheaper) and all(n==1 for n in orig.values()),key
 a,b=(sum(int(x[4])for x in r)for r in (old,new))
 assert a-b==sum(int(assets[h][1])-int(assets[h][2])for h in cheaper)
 picked.update(cheaper);original.update(selected)
 out.append((key,len(old),a,b,a-b,','.join(sorted(cheaper)),','.join(sorted(selected))))
print(len(out),'views',len(picked),'far',len(original),'near',max(x[4]for x in out),'peak')
print([r[:5]for r in out if r[0]in ('Harp','PHeights','Tide','Lark','Rain','Cape')])
assert picked==original==set(near.values())
for name,rows in [('Counts',out),('Times',times())]:
 (D/(name+'.tsv')).write_text(''.join('\t'.join(map(str,q))+'\n'for q in rows))
