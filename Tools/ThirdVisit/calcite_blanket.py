"""Rejected initial blanket fit. Recreates loss of banding in the west."""
from span_dups import *
phase=sys.argv[1]
assert phase in ('West','All')
r,p,c=readfile('Source')
assert (r[4][3],r[8][3])==('Market pierced toe','Market Calcite')
q=p[230449:259249].reshape(-1,64,3,3).astype(float)
a=p[140133:155507].astype(float)
shades=c['c'][230449:259249,0].reshape(-1,64)
tri=q[:,[0,63,14],[0,1,2]]
centers=a.mean(1)
ids=np.array([np.linalg.norm(centers-t.mean(0),axis=1).argmin() for t in tri])
base=a[ids]
def unit(x):return x/np.maximum(1e-12,np.linalg.norm(x,axis=-1,keepdims=True))
def normal(v):return unit(np.cross(v[...,1,:]-v[...,0,:],v[...,2,:]-v[...,0,:]))
N=normal(base)
assert len(set(ids))==450 and np.max(np.linalg.norm(tri-base,axis=2))<.25 and (normal(tri)*N).sum(1).min()>.999
end=204 if phase=='West' else 450
assert (base[:204,:,0]<530).all() and (base[204:,:,0]>530).all()
u,iv=np.unique(base[:end].reshape(-1,3),axis=0,return_inverse=True)
# The parent mesh splits a few corners by float roundoff. Only weld within half a mm.
dist=np.linalg.norm(u[:,None]-u[None,:],axis=2)
first=(dist<.0005).argmax(1)
assert np.array_equal(first[first],first)
unique,back=np.unique(first,return_inverse=True)
u=u[unique]
iv=back[iv].reshape(-1,3)
def onpath(x,y):
 v=u[y]-u[x]
 s=(u-u[x])@v/(v@v)
 ds=np.linalg.norm(u-u[x]-v*s[:,None],axis=1)
 return sorted((s[i],i,ds[i]) for i in np.where((s>1e-5)&(s<1-1e-5)&(ds<.001))[0])
# Divide long edges where a neighbouring panel only occupies part of the seam.
stack=[(j,tuple(face)) for j,face in enumerate(iv)][::-1]
out=[]
while stack:
 parent,face=stack.pop()
 for j in range(3):
  x,y,z=face[j:]+face[:j]
  nodes=[x]+[idx for _,idx,_ in onpath(x,y)]+[y]
  if len(nodes)>2:
   stack.extend((parent,(v,w,z)) for v,w in zip(nodes,nodes[1:]))
   break
 else:out.append((parent,face))
 assert len(out)+len(stack)<2*end
parent=np.array([x[0] for x in out])
iv=np.array([x[1] for x in out])
base=u[iv]
end=len(base)
assert (normal(base)*N[parent]).sum(1).min()>.9999
N=normal(base)
q=q[parent];ids=ids[parent];shades=shades[parent]
def axis(normals):
 # Push along the shared corner bisector, including at the steep creases.
 d=unit(normals.mean(0))
 for _ in range(64):
  k=np.argmin(normals@d)
  if normals[k]@d>.36:break
  d=unit(d+normals[k]*(.45-normals[k]@d))
 # In the acute return, take the closest point to the origin on the normal hull.
 if (normals@d).min()<.3:
  from itertools import combinations
  pool=list(normals)+[unit(x+y) for x,y in combinations(normals,2)]
  for x,y,z in combinations(normals,3):
   h=unit(np.cross(x-y,x-z))
   pool.extend([h,-h])
  d=max(pool,key=lambda v:(normals@v).min())
 lower=(normals@d).min()
 assert lower>.06
 return d*min(.17,max(.053,.023/lower))
lift=np.array([axis(N[:end][np.any(iv==i,axis=1)]) for i in range(len(u))])
edge=collections.Counter(tuple(sorted((int(a),int(b)))) for f in iv for a,b in zip(f,np.roll(f,-1)))
assert set(edge)=={key for key,v in edge.items() if v in (1,2,4)}
print("Parent edge uses",collections.Counter(edge.values()))
M=7
P=[];attrs=[];I=[];parts=[];quality=[]
def add(v,col,k,rim):
 v=np.array(v,np.float32);vn=normal(v[:3].astype(float))
 assert np.linalg.norm(vn)>.99
 at=len(P)
 P.extend(v);attrs.extend([(*vn.tolist(),int(col))]*len(v))
 I.append((at,at+1,at+2));parts.append((k,rim))
 if len(v)==4:I.append((at,at+2,at+3));parts.append((k,rim))
for k,face in enumerate(iv):
 t=base[k];grid={};low={}
 breadth=np.linalg.norm(np.cross(t[1]-t[0],t[2]-t[0]))/np.linalg.norm(t-np.roll(t,1,axis=0),axis=1).max()
 for i in range(M+1):
  for j in range(M+1-i):
   w=np.array([M-i-j,i,j])/M
   ref=w@t; offset=w@lift[face]
   # Smooth centimetre-scale accretion, zero at patch edges.
   thick=min(.028,breadth*.004)*27*np.prod(w)*(.65+.35*np.cos(ref@[.38,.64,.31]))
   grid[i,j]=np.float32(ref+offset+N[k]*thick)
   low[i,j]=np.float32(ref-offset*.24)
 orig=q[k].mean(axis=1)
 start=len(I)
 for i in range(M):
  for j in range(M-i):
   v=[grid[i,j],grid[i+1,j]]
   if i+j<M-1:v.append(grid[i+1,j+1])
   v.append(grid[i,j+1])
   col=shades[k,np.linalg.norm(orig-np.mean(v,0),axis=1).argmin()]
   add(v,col,k,0)
 assert len(I)==start+M*M
 field=np.array(list(grid.values())).astype(float)
 old=(q[k]-t[0])@N[k];new=(field-t[0])@N[k]
 quality.append([k,ids[k],old.min(),old.max(),new.min(),new.max()])
 for j,run in enumerate([[(i,0) for i in range(M+1)],[(M-i,i) for i in range(M+1)],[(0,M-i) for i in range(M+1)]]):
  if edge[tuple(sorted([face[j],face[(j+1)%3]]))]!=1:continue
  for b,d in zip(run,run[1:]):
   add([grid[d],grid[b],low[b],low[d]],shades[k,0],k,1)
P=np.asarray(P,'<f4');I=np.asarray(I,'<i4');parts=np.array(parts)
assert len(P)<65535 and np.all(np.isfinite(P))
G=P[I]
faceids=parts[:,0];body=parts[:,1]==0
dot=(normal(G[body].astype(float))*N[faceids[body]]).sum(1)
print(phase,len(P),len(I),'outward',dot.min(),'minmax',np.min(quality,axis=0),np.max(quality,axis=0),'body',body.sum())
assert dot.min()>.97 and np.min(quality,axis=0)[4]>.008
dest=o/phase
dest.mkdir(exist_ok=True)
np.savetxt(dest/'Patches.tsv',quality,delimiter='\t',header='patch\tparent\toldMin\toldMax\tmin\tmax',comments='',fmt=['%d','%d']+['%.7f']*4)
with (dest/'Coat.dat').open('wb') as f:
 np.array([len(P),len(I)],'<i4').tofile(f)
 P.tofile(f)
 np.array(attrs,dtype=[('x','<f4'),('y','<f4'),('z','<f4'),('c','<u4')]).tofile(f)
 I.tofile(f)
np.concatenate([a,G]).astype('<f4').tofile(dest/'Assembly.bin')
np.savetxt(dest/'Parts.tsv',parts,delimiter='\t',fmt='%d')

