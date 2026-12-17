from pathlib import Path
from statistics import median
root=Path(__file__).resolve().parent
d=root/'Output'
def table(p):
 return [s.split('\t')for s in p.read_text(encoding='utf-8-sig').splitlines()]
def write(p,head,rows):
 (root/p).write_text('\n'.join('\t'.join(map(str,r))for r in [head.split()]+list(rows))+'\n',newline='\n')
keys=[r[0]for r in table(root/'Views.tsv')]
assert len(keys)==len(set(keys))==25
pix=[]
for test in ['Combined','Saved/High','Saved/Night','Wide']:
 rows=table(d/test/'Pixels.tsv')
 if test!='Wide':assert [r[0]for r in rows]==keys
 else:assert len(rows)==5
 for r in rows:
  assert int(r[2])==0 and int(r[1])<=50,(test,r)
  if test.startswith('Saved'):assert int(r[1])==0
  pix.append([test]+r)
write('Pixels.tsv','Test View Above12 Above48 Peak Sum',pix)
times=[];pairs=[]
for run,n in [('Combined',24),('Wide',20)]:
 samples={}
 for key,j,k,t in table(d/run/'Timing.tsv'):
  if int(j)<0:continue
  samples.setdefault(key,{}).setdefault(int(j),{})[int(k)]=float(t)
 ratios=[]
 for key,group in samples.items():
  assert len(group)==n
  x,y=([group[i][k]for i in range(n)] for k in (0,1))
  freq=[100*(1-b/a)for a,b in zip(x,y)]
  times.append([run,key,round(median(x),3),round(median(y),3),round(median(freq),2),sum(f>0 for f in freq),n])
  for i,(a,b) in enumerate(zip(x,y)):pairs.append([run,key,i,a,b])
  ratios.extend(freq)
 assert len(samples)==12
 print(run,len(ratios),round(median(ratios),2),sum(f>0 for f in ratios))
write('Times.tsv','Test View OriginalMs TunedMs PairedGainPercent Faster Pairs',times)
write('Pairs.tsv','Test View Pair OriginalMs TunedMs',pairs)
assert sum(int(r[1])for r in table(root/'Shaders.tsv'))==9795
assert all(int(r[4])==57 for r in table(d/'Saved/State.tsv'))
