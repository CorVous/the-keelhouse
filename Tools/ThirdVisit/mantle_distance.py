"""Use the real shell surfaces to measure camera stand-off at recorded level changes."""
from pathlib import Path
import numpy as np
import math
T=Path(__file__).resolve().parent
O=T/'Output'/'Mantle'
D=T/'Evidence'/'Rigging'
def read(p):
 return [s.split('\t') for s in p.read_text(encoding='utf-8-sig').splitlines()]
def dot(a,b):return (a*b).sum(-1)
def norm2(a):return dot(a,a)
def dist(p,t):
 # Closest point on an edge, or the perpendicular projection inside the triangle.
 best=np.full(len(t),np.inf)
 a,b,c=t.transpose(1,0,2)
 v=np.cross(b-a,c-a)
 vv=norm2(v)
 inside=vv>1.e-16
 for u,w in ((a,b),(b,c),(c,a)):
  e=w-u
  q=p-u
  k=np.clip(dot(q,e)/np.maximum(norm2(e),1.e-24),0.,1.)
  best=np.minimum(best,norm2(q-e*k[:,None]))
  inside &= dot(np.cross(e,q),v)>=0.
 best[inside]=np.minimum(best[inside],dot(p-a,v)[inside]**2/vv[inside])
 return math.sqrt(best.min())
def mesh(row):
 f=O/(row[0]+'.bin')
 with f.open('rb') as h:
  n=int(np.fromfile(h,'<i4',count=1)[0])
  p=np.fromfile(h,'<f4',count=n*3).reshape(-1,3).astype(float)
  normals=np.fromfile(h,'<f4',count=n*3).reshape(-1,3).astype(float)
  i=np.fromfile(h,'<i4').reshape(-1,3)
 assert len(i)==int(row[5]) and len(p)==int(row[4])
 origin=np.array(list(map(float,row[10].strip('()').split(','))))
 t=p[i]
 lo,hi=t.min(1),t.max(1)
 centers=(lo+hi)/2
 # AABB bound for pruning, a vertex for an initial upper bound.
 def distance(x):
  nearest=np.argmin(norm2(centers-x))
  upper=norm2(t[nearest]-x).min()
  take=norm2(np.maximum(np.maximum(lo-x,x-hi),0.))<=upper+1.e-7
  return dist(x,t[take])
 return origin,math.sqrt(norm2(p-origin).max()),distance
if __name__=='__main__':
 assert abs(dist(np.array([.3,.1,4]),np.array([[[0.,0,0],[1,0,0],[0,1,0]]]))-4)<1e-6
 assert abs(dist(np.array([2.,0,0]),np.array([[[0.,0,0],[1,0,0],[0,1,0]]]))-1)<1e-6
 tables=read(O/'Measured.tsv')
 profiles={row[2]:mesh(row) for row in tables}
 for name,(_,radius,_) in profiles.items():print(name,'max radius',round(radius,3))
 rows=[['site','group','from','to','changed','fov','centre_m','max_vertex_radius_m','surface_m','far_surface_m']]
 for prefix in ['RiggingSaved','RiggingOuterSaved']:
  eyes={r[0]:r for r in read(D/prefix/'Eyes.tsv')}
  for key,group,k1,k2,err,change in read(D/prefix/'Events.tsv'):
   if group not in ('Slings Mending shell','Slings Seed case'):continue
   site=key.rsplit('_',1)[0]
   eye=eyes[site]
   x=np.array(list(map(float,eye[1:4])))
   origin,radius,distance=profiles[group]
   far=profiles['Reachline 3537'][2](x) if group=='Slings Mending shell' else None
   row=[site,group,k1,k2,change,eye[7],round(np.linalg.norm(x-origin),3),round(radius,3),round(distance(x),3),round(far,3) if far is not None else '']
   print(*row)
   rows.append(row)
 (O/'Distances.tsv').write_text(''.join('\t'.join(map(str,row))+'\n' for row in rows),encoding='utf8')
