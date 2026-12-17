from pathlib import Path
from collections import Counter
from statistics import median
import struct
D=Path('Tools/Soffit/Output')
def tab(s):return [r.split('\t')for r in (D/(s+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def sample(label):
 stock=tab(label+'/Stock');totals=tab(label+'/Cost')
 result={}
 for (k,ids),(key,n,tri) in zip(tab(label+'/Visible'),totals):
  assert key==k
  other=Counter();new={};raw=0
  for i in ids.split(','):
   r=stock[int(i)];raw+=int(r[4])
   if r[6].endswith('/Soffit.asset'):
    name=r[3].removesuffix('C')
    assert name not in new
    new[name]=int(r[4])
   else:other[tuple(r[1:])]+=1
  assert raw==int(tri) and int(n)==sum(other.values())+len(new)
  result[k]=other,new,raw
 return result
old=sample('../../Fanlight/Output/Start');current=sample('After')
assert old.keys()==current.keys() and len(old)==143
for k,(o,v,a)in old.items():
 p,w,b=current[k]
 assert p==o and not v and b-a==sum(w.values()),k
costs=[(k,b,len(w),sum(w.values()))for k,(p,w,b)in current.items()]
for key in ['Harp','PierDusk','FanPiers']:print(next(r for r in costs if r[0]==key))
print('median, maximum',median(r[-1]for r in costs),max(costs,key=lambda r:r[-1]))
for ext in ['', 'C']:
 a=[struct.unpack_from('<ii',(D/(k+ext+'.dat')).read_bytes())for k,name in tab('Parts')]
 print(ext,len(a),sum(n for n,t in a),sum(t//3 for n,t in a))
