"""Audit adjacent faces within the modified renderer and its two profiles."""
from pathlib import Path
import numpy as np, csv
from perches import D,basis,sites
def check(row):
 key,count,cut,*rest=row
 with (D/(key+'.next')).open('rb') as f:
  n,k=np.fromfile(f,'i4',2)
  v,r,u,c,t=[np.fromfile(f,dt,n*x if x else k).reshape(-1,x or 3) for x,dt in [(3,'f4'),(3,'f4'),(4,'f4'),(4,'u1'),(0,'i4')]]
 first=int(count)-int(cut)
 P=v.astype(float)[t];lo=P.min(1);hi=P.max(1)
 ids=np.arange(len(t))
 use=(lo<=hi[first:].max(0)+.005).all(1)&(hi>=lo[first:].min(0)-.005).all(1)
 lo,hi,ids=lo[use],hi[use],ids[use]
 pairs=[]
 for j in range(0,len(ids),120):
  sl=slice(j,j+120)
  ok=(ids[sl,None]>ids)&(ids[sl,None]>=first)
  for d in range(3):
   ok&=(lo[sl,None,d]<hi[:,d]+.001)&(hi[sl,None,d]>lo[:,d]-.001)
  x,y=np.nonzero(ok)
  pairs.append(np.stack([ids[x+j],ids[y]],axis=1))
 a,b=np.concatenate(pairs).T
 e=np.roll(P,-1,axis=1)-P
 norm=np.cross(e[:,0],e[:,1])
 size=np.linalg.norm(norm,axis=1)
 assert size[first:].min()>1e-8
 norm/=np.maximum(size[:,None],1e-12)
 def plane(x,y):
  return np.abs(np.einsum('ki,kji->kj',norm[x],P[y]-P[x,0,None,:])).max(1)
 same=(plane(a,b)<.00072)&(plane(b,a)<.00072)&(np.abs(np.sum(norm[a]*norm[b],1))>.99995)
 a,b=a[same],b[same]
 def overlap(x,y):
  side=np.cross(norm[x,None,:],e[x])
  side/=np.maximum(np.linalg.norm(side,axis=2,keepdims=True),1e-12)
  return (np.einsum('kij,klj->kil',side,P[y]-P[x,0,None,:]).max(axis=2)-np.einsum('kij,kij->ki',side,P[x]-P[x,0,None,:])).min(1)
 ok=np.minimum(overlap(a,b),overlap(b,a))>.0003
 return [(key,int(i-first),int(j-first),c[t[i,0]].tobytes().hex(),c[t[j,0]].tobytes().hex(),*P[i].mean(0)) for i,j in zip(a[ok],b[ok])]
def main():
 hits=[]
 for row in csv.reader((D/'Plan.tsv').open(),delimiter='\t'):
  h=check(row)
  print(row[0],len(h))
  hits+=h
 with (D/'Overlap.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(hits)
if __name__=='__main__':main()
