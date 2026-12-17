from pathlib import Path
from collections import Counter,defaultdict
s=Path("Tools/Tenth/Output/Study")
def rows(f):return [r.split('\t')for r in (s/(f+'.tsv')).read_text(encoding='utf8').splitlines()]
stock=rows("Stock")
vis={k:[stock[int(i)]for i in a.split(',')]for k,a in rows('Visible')}
views={r[0]:list(map(float,r[1:4]))for r in [x.split('\t')for x in Path('Tools/Tenth/Traverse.tsv').read_text().splitlines()]}
import math
def dist(k,r):return math.dist(views[k],list(map(float,r[8:11])))
def tally(ls,f,n=12):
 d=Counter();t=Counter()
 for r in ls:d[f(r)]+=1;t[f(r)]+=int(r[4])
 print(' '.join(str(k)+' '+str(d[k])+'/'+str(t[k]//1000)+'k'for k,_ in d.most_common(n)))
 print(' '.join(str(k)+' '+str(d[k])+'/'+str(t[k]//1000)+'k'for k,_ in t.most_common(n)if k not in dict(d.most_common(n))))

from statistics import median
wide=[x.split('\t')for x in(s.parent/'QuartersMeshes.tsv').read_text(encoding='utf8').splitlines()]

levels={r[-1].split('|')[-1].split('=')[1]:r for r in rows('Levels') if '|'in r[-1]}
marg=[];extra=[];spans=[]
for r in wide:
 c=list(map(float,r[7:10]))
 d=float(r[5])
 for i in r[-1].split(','):
  x=stock[int(i)]
  cen=list(map(float,x[8:11]))
  rad=.5*math.hypot(*map(float,x[11:14]))
  marg.append(d-math.dist(c,cen)-rad)
  g=levels.get(i)
  if g:
   groupDist=float(g[5])/float(g[-1].split('|')[-2].split('=')[0])
   extra.append(((d-math.dist(c,list(map(float,g[2:5]))))/groupDist,g[1],i))
   for lod in g[-1].split('|')[:-1]:
    for idx in lod.split('=')[1].split(','):
     n=stock[int(idx)]
     spans.append((d-math.dist(c,list(map(float,n[8:11])))-.5*math.hypot(*map(float,n[11:14])),idx))
print('first entry range',min(marg),min(extra),min(spans))
print('under 1.4',sum(x[0]<1.4 for x in extra),'under 1',sum(x[0]<1 for x in extra))
print('below 600',sum(x[0]<600 for x in spans))
assert min(marg)>909.9 and min(spans)[0]>830 and min(extra)[0]>1
print('bytes minimum',sum(int(x[4])*28+int(x[2])*6 for x in wide))
