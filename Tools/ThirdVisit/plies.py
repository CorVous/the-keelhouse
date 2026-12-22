"""Read the surveyed walk surfaces and fit the outside boards to their real cut lines."""
from pathlib import Path
import sys
import numpy as np
from collections import Counter, defaultdict
O=Path("Tools/ThirdVisit/Output")
D=O/"PliesData"
D.mkdir(exist_ok=True)
def get(i):
 with open(O/'PliesSite'/f'{i}.bin','rb') as f:
  n,l=np.fromfile(f,'<i4',2)
  a=np.fromfile(f,'<f4',11*n).reshape(-1,11)
  c=a[:,10].copy().view('uint8').reshape(n,4)
  t=np.fromfile(f,'<i4',l).reshape(-1,3)
 return a[:,:3].astype(float),a[:,3:6],a[:,6:10],c,t

def build(i):
 p,n,q,c,t=get(i)
 top=t[(q[t,3]==42).all(1)]
 assert len(top) and (q[top,0] >= -.001).all()
 # Work in geometric space. Normals and imported seams often split the same corner.
 topuv={}
 for k in np.unique(top):
  a=tuple(p[k]);val=(int(q[k,0]>.5*q[k,2]),float(q[k,1]))
  assert topuv.setdefault(a,val)==val,(i,k,val,topuv[a])
 edges=defaultdict(list)
 for tri in top:
  for a,b in zip(tri,np.roll(tri,-1)):
   x,y=tuple(p[a]),tuple(p[b])
   if topuv[x][0]==topuv[y][0]:
    edges[tuple(sorted((x,y)))].append((x,y))
 assert len(edges)==len(top) and all(len(v)==1 for v in edges.values()),(len(edges),len(top))
 select=set()
 strips=[]
 bins=defaultdict(list)
 for fi,face in enumerate(t):
  if q[face[0],3]==42:continue
  for k in face:
   bins[tuple(p[k])].append(fi)
 for a,b in edges:
  if topuv[a][1]>topuv[b][1]:a,b=b,a
  assert topuv[a][1]<topuv[b][1]
  candidates=set(bins[a])&set(bins[b])
  assert len(candidates)==1,(a,b,candidates)
  f1=candidates.pop()
  diagonal=next(tuple(p[k]) for k in t[f1] if tuple(p[k]) not in (a,b))
  alt=sorted(set(bins[diagonal])&(set(bins[a])|set(bins[b]))-{f1})
  def below(u,v):return abs(u[1]-v[1]-.48)<.002 and abs(u[0]-v[0])+abs(u[2]-v[2])<.001
  valid=[]
  for f2 in alt:
   corners={tuple(p[k]) for face in (f1,f2) for k in t[face]}
   if len(corners)==4 and all(any(below(u,v) for v in corners) for u in (a,b)):
    valid.append((f2,corners))
  assert len(valid)==1,(a,b,f1,alt,len(valid))
  f2,corners=valid[0]
  a1,b1=(next(v for v in corners if below(u,v)) for u in (a,b))
  assert not {f1,f2}&select
  select.update((f1,f2))
  strips.append((a,b,a1,b1,f1,f2))
 assert len(select)==len(top)*2
 keep=np.ones(len(t),bool);keep[list(select)]=False
 used,rev=np.unique(t[keep].reshape(-1),return_inverse=True)
 outt=rev.reshape(-1,3).tolist()
 points,normal,coords,color=[list(a[used]) for a in (p,n,q,c)]
 def unit(v):return v/np.linalg.norm(v)
 routes=[]
 for side in (0,1):
  chain=sorted((r for r in strips if topuv[r[0]][0]==side),key=lambda r:topuv[r[0]][1])
  assert all(l[1]==r[0] and l[3]==r[2] for l,r in zip(chain,chain[1:]))
  route=np.array([r[0] for r in chain]+[chain[-1][1]])
  foot=np.array([r[2] for r in chain]+[chain[-1][3]])
  phase=np.array([topuv[tuple(a)][1] for a in route])
  span=np.linalg.norm(np.diff(route,axis=0),axis=1)
  assert np.all(span>.01)
  arc=np.r_[0,np.cumsum(span)]
  basis=[]
  for a,b,a1,b1,f1,f2 in chain:
   axis=np.subtract(b,a)
   outer=unit(np.cross(axis,[0,-1,0]))
   old=t[f1]
   winding=np.cross(p[old[1]]-p[old[0]],p[old[2]]-p[old[0]])
   basis.append((outer,np.dot(winding,outer)>0))
  assert len(set(r[1] for r in basis))==1
  routes.append((route,foot,phase,arc,basis))
 assert len(routes[0][0])==len(routes[1][0])
 sections=[]
 for side,(route,foot,phase,arc,basis) in enumerate(routes):
  ids=[]
  for j,(a,b) in enumerate(zip(route,foot)):
   vec=unit(basis[max(j-1,0)][0]+basis[min(j,len(basis)-1)][0])
   if np.dot(vec,a-routes[1-side][0][j])<0:vec=-vec
   row=[]
   for depth,inset in ((0,0),(.051,0),(.058,.006),(.066,.018),(.48,0)):
    if j==0 or j==len(route)-1:inset=0
    point=a-vec*inset+(b-a)*(depth/.48)
    row.append(len(points))
    points.append(point)
    normal.append(vec)
    coords.append([arc[j],phase[j],depth,-61])
    color.append([191,141,97,255])
   ids.append(row)
   sections.append((side,j,*a,*b,phase[j],arc[j],*vec))
  for j,(aa,bb) in enumerate(zip(ids,ids[1:])):
   for k in range(4):
    a,b,d,e=aa[k],bb[k],bb[k+1],aa[k+1]
    outt.extend([[a,b,d],[a,d,e]] if basis[j][1] else [[a,d,b],[a,e,d]])
 outt=np.array(outt,dtype='<i4')
 points=np.array(points,dtype='<f4')
 assert len(points)<65535,len(points)
 new=np.hstack((points,np.array(normal,'<f4'),np.array(coords,'<f4'),np.array(color,'u1').view('<f4'))).astype('<f4')
 assert np.array_equal(p[t[keep]],points[outt[:keep.sum()]])
 assert np.array_equal(q[t[keep]],new[outt[:keep.sum()],6:10])
 with (D/f"{i}.bin").open("wb") as out:
  out.write(np.array([len(points),outt.size],'<i4').tobytes())
  out.write(new.tobytes())
  out.write(outt.tobytes())
 np.savetxt(D/f"{i}.tsv",sections,delimiter='\t',fmt="%.9g")
 print(i,len(top),len(p),len(points),len(t),len(outt),len(select),round(sum(r[3][-1] for r in routes),3))
for i in range(1 if "pilot" in sys.argv else 8):build(i)
