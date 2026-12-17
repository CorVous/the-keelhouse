from pathlib import Path
import struct,math
D=Path('Tools/Railspan/Output')
def tab(s):return [r.split('\t')for r in (D/(s+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
rows=tab("List")
def src(i):
 a=(D/(str(i)+'.v')).read_bytes();b=(D/(str(i)+'.i')).read_bytes()
 return list(struct.iter_unpack('<6f4s',a)),[v[0]for v in struct.iter_unpack('<H',b)]
from collections import Counter
from statistics import median
cost={r[1]:r for r in tab('Cost')}
def capture(mode):
 stock=tab(mode+'/Stock')
 totals={r[0]:tuple(map(int,r[1:]))for r in tab(mode+'/Cost')}
 result={}
 for k,stamps in tab(mode+'/Visible'):
  other=Counter();sel={};raw=0
  for j in stamps.split(','):
   r=stock[int(j)]
   raw+=int(r[4])
   if r[6].endswith('/Railspan.asset'):
    i=0 if r[3]=="Railspan" else int(r[3].split()[1]);name=rows[i][1];lod=1
   elif r[3]in cost and r[1]in ['Quay railway','Lark - The return watch']:
    name=r[3];lod=0
   else:
    other[tuple(r[1:])]+=1;continue
   assert name not in sel and int(r[4])==int(cost[name][4 if lod else 2])
   sel[name]=lod
  assert (sum(other.values())+len(sel),raw)==totals[k]
  result[k]=other,sel,raw
 return result
prior=capture('Before');prior.update(capture('Closer'))
after=capture('After')
assert prior.keys()==after.keys() and len(after)==131
stats={};near=set();far=set()
for k,(other,sel,total) in prior.items():
 o,up,t=after[k]
 assert other==o,(k,len(other-o),len(o-other))
 assert sel.keys()==up.keys(),(k,sel.keys()-up.keys(),up.keys()-sel.keys())
 def count(seg,rail):return sum(int(cost[name][2+2*n])for name,n in seg.items()if ('conductor' in name)==rail)
 l,a,r,b=count(sel,False),count(up,False),count(sel,True),count(up,True)
 assert total-t==l-a+r-b>=0
 near.update(s for s in up if up[s]==0);far.update(s for s in up if up[s]==1)
 stats[k]=[total,t,total-t,l,a,r,b,len(up),sum(up.values())]
print('near',len(near),'far',len(far),'median',median(r[2]for r in stats.values()),'reduced',sum(r[2]>0 for r in stats.values()))
print('harp',stats["Harp"],'max',max((r[2],k)for k,r in stats.items()),'watch',stats["WatchRoof"])
