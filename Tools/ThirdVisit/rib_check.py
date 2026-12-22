"""Compare the same views and report regressions including the final disappearance."""
from pathlib import Path
from collections import defaultdict
import sys,csv,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
dest=t/'Evidence'/'Rib'
def rows(path):
 return list(csv.reader(path.open(encoding='utf-8-sig'),delimiter='\t'))
def read(key,name):
 return rows(o/('Rib'+key)/(name+'.tsv'))
def write(name,data):
 dest.mkdir(exist_ok=True,parents=True)
 with (dest/(name+'.tsv')).open('w',newline='',encoding='utf-8') as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
pilots={2650,2344,2509,3101}
def mask(which):
 old={tuple(map(int,r[:3])):r[3:] for r in read('Base','Mask')}
 new={tuple(map(int,r[:3])):r[3:] for r in read(which,'Mask')}
 assert len(old)==205
 assert len(new)==(22 if which=='Test' else 205)
 if which!='Test':assert old.keys()==new.keys()
 data=[['id','step','dir','cohort','cut','was_m','now_m','old_pixels','old_lost','old_extra','new_pixels','new_lost','new_extra','was_xor','now_xor','delta']]
 checks=defaultdict(list)
 for key,v in new.items():
  i,k,a=key
  u=old[key]
  assert u[:2]==v[:2]
  end=(i,k+1,a) not in old
  hold='group' if i not in pilots else 'angle' if a>=2 else 'pilot'
  d1=int(u[5])+int(u[6]);d2=int(v[5])+int(v[6])
  step='end' if end else 'inside'
  data.append([i,k,a,hold,step,u[2],v[2],u[3],u[5],u[6],v[3],v[5],v[6],d1,d2,d2-d1])
  checks[hold,step].append((d1,d2))
 write(which+'Shapes',data)
 for mode,pairs in checks.items():
  print(mode,len(pairs),sum(x for x,y in pairs),sum(y for x,y in pairs),'worse',sum(y>x for x,y in pairs))
 print('Worst changes',[(r[:3],r[4],r[-3:]) for r in sorted(data[1:],key=lambda r:-r[-1])[:4]])
 for i in sorted({k[0] for k in new}):
  q=[r for r in data[1:] if r[0]==i and r[4]=='inside']
  print(i,'sum',sum(r[-3] for r in q),sum(r[-2] for r in q))
def walk(which):
 old={r[0]:r for r in read('Base','Moves')};new={r[0]:r for r in read(which,'Moves')}
 assert len(old)==850 and len(new)==(425 if which=='Test' else 850)
 if which!='Test':assert old.keys()==new.keys()
 data=[['id','prior','saved','delta','restore']]
 for k,v in new.items():
  a,b=int(old[k][1]),int(v[1]);data.append([k,a,b,b-a,int(v[2])])
 write(which+'Route',data)
 for direction in ['W','R']:
  q=[r for r in data[1:] if r[0][0]==direction]
  if not q:continue
  print(direction,len(q),sum(r[1] for r in q),sum(r[2] for r in q),'max restore',max(r[-1] for r in q),'worse>120',sum(r[3]>120 for r in q))
  print('worst',sorted(q,key=lambda r:-r[3])[:4])
  print('better',sorted(q,key=lambda r:r[3])[:4])
def ranges(which):
 a=read('Base','Pool');b=read(which,'Pool')
 assert len(a)==len(b)==4124
 changed=[]
 for x,y in zip(a,b):
  assert x[:4]==y[:4]
  if x!=y:changed.append(x[:2]+[x[-1],y[-1]])
 write(which+'Ranges',[['id','group','old','new']]+changed)
 print('changed',len(changed),[k[0] for k in changed])
if __name__=='__main__':
 for fn in [mask,walk,ranges]:fn(sys.argv[1])

