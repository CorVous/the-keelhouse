from operculum_report import *
from collections import defaultdict
from statistics import mean, median
d=o/'OperculumCost';e=base/'Cost';e.mkdir(exist_ok=True)
p=o/'OperculumCost.txt'
msg=p.read_text(encoding='utf-8-sig')
assert all(x in msg for x in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370','results = 14592'))
assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',msg)
shutil.copyfile(p,e/p.name)
frames=read(d/'Frames.tsv')
sites=[x['key'] for x in read(o/'OperculumReserve/Sites.tsv') if int(x['triangleDelta'])>0]
assert len(frames)==len(sites)==38 and [x['site'] for x in frames]==sites
timing=defaultdict(dict)
modes=['Control','Long','Repeat']
for line in (d/'Times.tsv').read_text(encoding='utf-8-sig').splitlines():
 key,mode,j,i,submit,interval=line.split('\t')
 index=key,mode,int(j)
 assert int(i) not in timing[index]
 timing[index][int(i)]=float(interval)
assert len(timing)==456 and all(set(x)==set(range(32)) for x in timing.values())
allcost=defaultdict(list)
for key in sites:
 for mode in modes:
  for k in range(4):allcost[mode].extend(timing[key,mode,k].values())
print('inclusive milliseconds',[(k,mean(v)) for k,v in allcost.items()])
results=[]
for key in sites:
 def med(k,m):
  return median(timing[key,m,k][i] for i in range(3,30))
 a,b,c=[[med(k,m) for k in range(4)] for m in modes]
 diff=[y-(x+z)/2 for x,y,z in zip(a,b,c)]
 drift=[z-x for x,z in zip(a,c)]
 results.append([key,*[round(median(v),5) for v in (a,b,c,diff,drift)],sum(d>0 for d in diff)])
print('median paired change',median(x[4] for x in results),'mean',mean(x[4] for x in results),'slower',sum(x[4]>0 for x in results),'typical absolute drift',median(abs(x[5]) for x in results))
print('controls',max(int(x['control']) for x in frames),'visible',sum(int(x['visibleNear'])>0 for x in frames),'worst',max((int(x['changed32']),x['site']) for x in frames))
with (e/'Paired.tsv').open('w',newline='',encoding='utf8') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow('site control long repeat difference drift slowerRounds'.split())
 w.writerows(results)
for p in d.iterdir():
 if p.suffix=='.jpg' or p.name in ('Times.tsv','Frames.tsv'):shutil.copyfile(p,e/p.name)
