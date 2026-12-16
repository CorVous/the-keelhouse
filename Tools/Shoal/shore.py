import sys
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z
from pathlib import Path
import math,struct,collections,csv
from math import sin,cos,tau,pi
D=Path('Tools/Shoal/Output')
def table(name):return [row.split('\t')for row in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
trees=table('Trees')
def raw(i):
 b=(D/f'{i}.raw').read_bytes()
 nv,nt=struct.unpack_from('<2i',b)
 return list(struct.iter_unpack('<3f4s',b[8:8+nv*16])),list(struct.iter_unpack('<3i',b[8+nv*16:]))
import re
def native(name):
 data=(Path('Assets/Nightjar/Keelhouse/Littoral')/(name+'.asset')).read_text()
 a=bytes.fromhex(re.search(r'_typelessdata: ([a-f0-9]+)',data)[1])
 b=bytes.fromhex(re.search(r'm_IndexBuffer: ([a-f0-9]+)',data)[1])
 assert len(a)%36==0 and len(b)%6==0
 return list(struct.iter_unpack('<6f4s2f',a)),list(struct.iter_unpack('<3H',b))
def border(t):
 es=collections.Counter(tuple(sorted(e))for a,b,c in t for e in ((a,b),(b,c),(c,a)))
 return [e for e,v in es.items()if v==1]

def above(a,y):return V(a[0],y,a[2])
def flat(a):return above(a,0)
def axis(a):return V(cos(a),0,sin(a))
def mean(v):return V(*(sum(x)/len(v)for x in zip(*v)))
def lerp(a,b,s):return a+(b-a)*s
def ring(n):return range(n)
def connect(t,upper,lower):
 # Each rim proceeds counterclockwise in the XZ plane.
 n=len(upper);m=len(lower);i=j=0
 while i<n or j<m:
  a,b=upper[i%n],lower[j%m]
  if (i+1)*m<=(j+1)*n and i<n:
   t.append((b,a,upper[(i+1)%n]))
   i+=1
  else:
   t.append((b,a,lower[(j+1)%m]))
   j+=1
def write(key,v,t):
 assert len(v)<65535
 with (D/(key+'.dat')).open('wb')as f:
  f.write(struct.pack('<ii',len(v),len(t)*3))
  for q in v:f.write(struct.pack('<6f4s2f',*q))
  for tri in t:f.write(struct.pack('<3i',*tri))

def refit():
 saved=[]
 for k,record in enumerate(table('Models')):
  name=record[0]
  v,t=native(name)
  original,t0=native(name[:-1]+'0')
  count=(36,18,10)[int(name[-1])]
  if count!=36:
   assert all(q[1]<-.89 for q in v[:count])
   assert all(min(q)>=count for q in t[2*count:])
   newtop=v[count:]
   t=[tuple(i+36-count for i in q)for q in t[2*count:]]
   v=original[:36]+newtop
   connect(t,list(range(36,36+count)),list(range(36)))
  else:
   side=sorted(set(j for e in border(t) for j in e if j>=36 and v[j][1]<0))
   assert len(side)%10==0
   for h in range(0,len(side),10):
    band=side[h:h+10]
    pts=[V(*v[i][:3])for i in band]
    mid=mean(pts)
    radial=flat(mid).unit()
    # Turn the exposed ends inward, swelling at the knuckle and burying
    # the narrow trailing row inside the original trunk.
    for row,(d,r,tilt,lum) in enumerate([(.015,1.04,.08,139),(-.095,1.22,.37,168),(-.32,.72,.72,103),(-.73,.32,.84,90)]):
     center=above(mid+radial*d,[-.72,-.82,-.842,-.82][row])
     ids=[]
     for j,q in enumerate(pts):
      delta=flat(q-mid)
      w=center+(delta*(1-.65*tilt)+radial.cross(Y)*(delta.dot(radial.cross(Y))*.65*tilt)+Y*delta.dot(radial)*tilt)*r
      u=v[side[h+j]]
      ids.append(len(v));v.append((*w,0.,0.,0.,bytes((lum,24,u[6][2],255)),u[7]-.14*(row+1),3.4))
     connect(t,band,ids);band=ids
    for j in range(1,len(band)-1):t.append((band[0],band[j],band[j+1]))
  assert v[:36]==original[:36]
  assert len([e for e in border(t)if max(v[e[0]][1],v[e[1]][1])<0])==36
  key='c%02d'%k
  write(key,v,t);saved.append((key,name))
 (D/'Variants.tsv').write_text(''.join(f'{a}\t{b}\n'for a,b in saved))
 print(len(saved),'coastal meshes with a shared 36 point rim')
