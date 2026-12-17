import math,struct
from pathlib import Path
from collections import Counter,defaultdict
D=Path('Tools/Lookout/Output')
def table(name):return [l.split('\t')for l in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def geo(i):
 b=(D/(str(i)+'.bin')).read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<3f4s',b[8:8+16*n])),list(struct.iter_unpack('<3i',b[8+16*n:]))
def parts(v,t):
 labels={}
 groups=list(range(len(t)))
 def find(i):
  while groups[i]!=i:
   groups[i]=groups[groups[i]]
   i=groups[i]
  return i
 for k,tri in enumerate(t):
  for j in tri:groups[find(k)]=find(labels.setdefault(v[j],k))
 blocks=defaultdict(list)
 for k,tri in enumerate(t):blocks[find(k)].append(tri)
 return list(blocks.values())

import itertools
def dist(p):return math.dist(*[list(map(f,zip(*p)))for f in [min,max]])
def vec(a,b):return tuple(x-y for x,y in zip(a,b))
def cross(a,b):return (a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0])
def dot(a,b):return sum(i*j for i,j in zip(a,b))
def volume(a,b,c,d):return dot(cross(vec(b,a),vec(c,a)),vec(d,a))
summary=[]
for i in (1,2,7,8,9,10):
 v,t=geo(i);q=0;faces=[];small=0;plants=0
 def prism(q,n):
  # Preserve each long side. Replace the two centre fans by convex
  # caps sharing the original rim. Keep their flat face normals.
  faces.extend(t[q:q+2*n])
  for h in [q+2*n,q+3*n]:
   ring=[a[1]for a in t[h:h+n]]
   if v[t[h][2]]!=v[t[h+1][1]]:ring.reverse()
   for j in range(2,n):faces.append((ring[0],ring[j-1],ring[j]))
 for k in range(112):
  assert v[t[q+48][0]][3].hex()=='534233ff'
  # Keep the rectangular coping. For both lower rails use the full lower
  # chord and one upper edge. Close both ends against the post.
  prism(q,4)
  for offset in (16,32):
   row=q+offset
   a,b,c=t[row]
   d=t[row+1][2]
   e=t[row+2][1];f=t[row+2][2]
   faces.extend([(a,b,c),(a,c,d),(b,e,f),(b,f,c),(e,a,d),(e,d,f),(a,e,b),(d,c,f)])
  q+=48
  # Four-sided sections occupy the full original height, with two opposite
  # pairs of vertices on the original hexagon. Retain the open spill slots.
  ids=[q+x*2 for x in [0,1,3,4]]
  for a,b in zip(ids,ids[1:]+ids[:1]):
   u,w=t[a][0],t[a+1][2];h,j=t[b][0],t[b+1][2]
   faces.extend([(u,h,j),(u,j,w)])
  for offset in [12,18]:
   a,b,c,d=[t[q+offset+j][1] for j in (0,1,3,4)]
   if v[t[q+offset][2]]!=v[t[q+offset+1][1]]:a,b,c,d=d,c,b,a
   faces.extend([(a,b,c),(a,c,d)])
  q+=24
  if k>=96:prism(q,4);q+=16
  r,g,b,_=v[t[q][0]][3]
  if g>r and g>b*1.9:
   for j in range(5):
    # Paired strands remain folded from the coping down to their wet tips.
    a,b,c=t[q];d=t[q+1][-1];e=t[q+2][-1]
    faces.extend([(a,b,c),(a,c,e)])
    q+=4;plants+=1
 walls=0
 for block in parts(v,t[q:]):
  points={v[j][:3]:j for tri in block for j in tri}
  if len(block)==8 and v[block[0][0]][3].hex()=='755738ff':walls+=1
  if len(block)<12 or dist(points)>.445:
   faces.extend(block);continue
  # Use actual extremities for a small closed casting. Two anchors along
  # the longest chord, one at greatest depth and one off that plane.
  a,b=max(itertools.combinations(points,2),key=lambda x:math.dist(*x))
  def area(p):
   w=cross(vec(b,a),vec(p,a));return dot(w,w)
  c=max(points,key=area);d=max(points,key=lambda p:abs(volume(a,b,c,p)))
  if abs(volume(a,b,c,d))<1e-8:faces.extend(block);continue
  if volume(a,b,c,d)>0:c,d=d,c
  a,b,c,d=[points[p]for p in (a,b,c,d)]
  faces.extend([(a,b,c),(c,b,d),(d,b,a),(a,c,d)]);small+=1
 assert walls==112
 ids=sorted({j for tri in faces for j in tri})
 bounds=lambda s:tuple(tuple(map(f,zip(*(v[j][:3]for j in s))))for f in [min,max])
 b0=bounds(range(len(v)));b1=bounds(ids)
 assert max(math.dist(u,w)for u,w in zip(b0,b1))<.15,(b0,b1)
 assert len(faces)<len(t)*.74
 with (D/f'{i}.tri').open('wb')as f:
  for tri in faces:f.write(struct.pack('<3i',*tri))
 summary.append((i,len(t),len(faces),len(ids),walls,plants,small))
 print(*summary[-1])
(D/'Plan.tsv').write_text(''.join('\t'.join(map(str,q))+'\n'for q in summary))
