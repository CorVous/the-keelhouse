from pathlib import Path
from collections import Counter,defaultdict
import struct,math
out=Path('Tools/Winnow/Output')
def get(name='2057000112-Near'):
 data=(out/(name+'.bin')).read_bytes()
 n,m=struct.unpack_from('ii',data)
 p=list(struct.iter_unpack('fff',data[8:8+12*n]))
 q=list(struct.iter_unpack('iii',data[8+12*n:]))
 assert m==len(q)*3
 return p,q
def components(p,q,scale=5):
 base={}
 links=list(range(len(p)))
 def find(i):
  while i!=links[i]:links[i]=links[links[i]];i=links[i]
  return i
 for i,v in enumerate(p):
  pos=tuple(round(s,scale)for s in v)
  links[i]=base.setdefault(pos,i)
 for i,j,k in q:
  a=find(i);links[find(j)]=a;links[find(k)]=a
 sets=defaultdict(list)
 for h,t in enumerate(q):sets[find(t[0])].append(h)
 return list(sets.values())
def bounds(group):
 return tuple((min(x),max(x))for x in zip(*group))
def dims(ps):
 return tuple(round(b-a,3) for a,b in bounds(ps))

def build(tag,edge,sign):
 p,q=get(tag+'-Near')
 lead,distant=get(tag+'-Far')
 use=[]
 def quad(a,b,c,d):
  use.extend([(a,b,c),(a,c,d)])
 # Distant top panels are tessellated twice with opposite winding.
 # Retain one copy since Last Mat draws both sides. Negative indices
 # address the existing distant vertex buffer (including its UVs).
 for j in range(0,len(distant),4):
  a,b,c,d=distant[j:j+4]
  assert set(lead[v] for t in [a,b]for v in t)==set(lead[v] for t in [c,d]for v in t)
  (x,_,z),(u,_,w),(r,_,s)=[lead[v]for v in a]
  keep=(a,b)if (w-z)*(r-x)-(u-x)*(s-z)>0 else (c,d)
  use.extend(tuple(-v-1 for v in t)for t in keep)
 # Keep the actual outer edges at full thickness.
 x,y,z=bounds(p)
 top=[i for i,tri in enumerate(q)if all(1.927<p[j][1]<2.019 for j in tri)]
 for ax,lo,hi,along in [(0,*bounds(lead)[0],2),(2,*bounds(p)[2],0)]:
  for val in [lo,hi]:
   idx=[j for i in top for j in q[i] if abs(p[j][ax]-val)<.001 and abs(p[j][1]-1.928)<.091 and all(abs(p[k][ax]-val)<.001 for k in q[i]) and max(p[k][1]for k in q[i])-min(p[k][1]for k in q[i])>.08]
   corners=[max(idx,key=lambda j:s*p[j][along]+t*p[j][1]) for s,t in [(1,1),(-1,1),(-1,-1),(1,-1)]]
   assert len(set(corners))==4
   quad(*corners)
 # Walk the actual connected parts in the channel outside the two decks.
 items=[tri for tri in q if all(sign*(p[j][0]-edge)>.002 for j in tri)]
 stats=Counter()
 for group in components(p,items,4):
  t=[items[j]for j in group]
  span=max(dims([p[v]for a in t for v in a]))
  length=len(t)
  if length==2:
   use.extend(t);stats['boards']+=1
  elif length==80:
   def cap(i,j):return t[(i%10)*8+(j%4)*2][0]
   for i in range(0,10,2):
    for j in range(4):
     quad(cap(i,j),cap(i+2,j),cap(i+2,j+1),cap(i,j+1))
  elif length==448:
   assert sorted(group)==list(range(min(group),min(group)+448))
   stats['rings']+=1
   # Preserve the open throat, with fourteen sweeps of four facets.
   def ring(i,j):return t[(i%28)*16+(j%8)*2][0]
   for i in range(0,28,2):
    for j in range(0,8,2):
     quad(ring(i,j),ring(i+2,j),ring(i+2,j+2),ring(i,j+2))
  elif length in (28,32,36) and span>=.18:
   stats['posts']+=1
   n=(length+4)//4
   # Four bearing edges of each cylindrical post or lamp.
   sectors=[round(i*n/4)%n for i in range(5)]
   for i,j in zip(sectors,sectors[1:]):
    a,b,c,d=t[2*i][0],t[2*j][0],t[2*j+1][2],t[2*i+1][2]
    assert p[t[2*i][1]]==p[t[2*((i+1)%n)][0]] or math.dist(p[t[2*i][1]],p[t[2*((i+1)%n)][0]])<.0001
    quad(a,b,c,d)
  elif length in (16,44):
   use.extend(t)
 assert stats['rings']==(4 if sign==1 else 2)
 assert len(use)<len(distant)
 print(tag,len(use),stats)
 with (out/(tag+'-Patch.bin')).open('wb')as h:
  for tri in use:h.write(struct.pack('iii',*tri))
if __name__=='__main__':
 build('2057000112',1,1)
 build('1006587144',17,-1)
