import sys
sys.path.insert(0,'Tools/Spatway')
import shop
from shop import *
root=Path('Tools/Holdfast')
D=shop.D=root/'Output'
def table(name):return [row.split('\t')for row in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
data={int(row[0]):row for row in table('Source')}
grid={(int(x),int(z)):float(y)for x,z,y,n in table('Bed')}
def overview():
 print(len(data),len(grid),min(grid.values()),max(grid.values()))
 for i,r in data.items():
  if r[1]=='C' or 'distance' in r[2] or r[2].startswith(('Gossamer','Horizon','Distant')):continue
  if (D/f'{i}.raw').exists():print(i,r[2],r[6])
if __name__=='__main__':overview()
def clusters(i,pred):
 v,t=raw(i)
 keys={j:tuple(round(q[k],3)for k in range(3))for j,q in enumerate(v)if pred(q)}
 groups={p:p for p in keys.values()}
 def leader(p):
  while groups[p]!=p:
   groups[p]=groups[groups[p]]
   p=groups[p]
  return p
 for tri in t:
  a=[keys[j]for j in tri if j in keys]
  for p in a[1:]:groups[leader(p)]=leader(a[0])
 out={}
 for p in groups:out.setdefault(leader(p),[]).append(p)
 return list(out.values())
def bounds(g):
 return [(min(q[k]for q in g),max(q[k]for q in g))for k in range(3)]
def centre(g):
 return V(*((a+b)/2 for a,b in bounds(g)))
def dims(g):return tuple(round(b-a,2)for a,b in bounds(g))
