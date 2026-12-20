"""Coplanar triangle audit in the neighbourhood of the Splice thresholds.
Read the inner surfaces separately from their visible same-direction overlaps.
"""
from pathlib import Path
import sys,csv,collections
import numpy as np
T=Path(__file__).resolve().parent
def clip(a,b):
 # Triangle intersection on dominant projection
 def side(p,q,r):
  return (q[0]-p[0])*(r[1]-p[1])-(q[1]-p[1])*(r[0]-p[0])
 if side(*b)<0:b=b[::-1]
 for p,q in zip(b,b[[1,2,0]]):
  if not len(a):return 0,None
  u=a[-1];s=side(p,q,u)
  keep=[]
  for v in a:
   t=side(p,q,v)
   if (s<0)!=(t<0):keep.append(u+(v-u)*(s/(s-t)))
   if t>=0:keep.append(v)
   u=v;s=t
  a=keep
 if len(a)<3:return 0,None
 return abs(sum(side(a[0],a[j-1],a[j]) for j in range(2,len(a))))*.5,np.mean(a,axis=0)
def scan(folder,side):
 def rows(name):
  return [r[1:] for r in csv.reader((folder/(name+'.tsv')).open(),delimiter='\t') if r[0]==side]
 info={int(r[0]):r for r in rows("Items")}
 raw=np.array(rows("Geometry"),float)
 def layer(r):
  if r[6]=='False':return 0
  if r[1].startswith('Quarter '):return 4
  if r[1].startswith('Long view '):return 2
  if r[1] in ('Horizon detail','Splice - distant strands'):return 2
  if r[1]=='Gossamer long view':return 4
  if r[7]!='-' or r[3] and r[4] in ('Boards','Iron'):return 1
  return 7
 levels=np.array([layer(info[j]) for j in raw[:,0]])
 t=raw[:,2:].reshape(-1,3,3)
 lo=t.min(1);hi=t.max(1)
 normal=np.cross(t[:,1]-t[:,0],t[:,2]-t[:,0])
 norm=np.linalg.norm(normal,axis=1)
 normal/=np.maximum(norm[:,None],1e-12)
 idx=np.argsort(lo[:,0]);ends=np.searchsorted(lo[idx,0],hi[idx,0]+.0004)
 contacts=[]
 for k,i in enumerate(idx):
  if norm[i]<1e-9 or not levels[i]:continue
  js=idx[k+1:ends[k]]
  js=js[(levels[js]&levels[i]!=0)&(lo[js,1]<hi[i,1]+.0004)&(hi[js,1]>lo[i,1]-.0004)&(lo[js,2]<hi[i,2]+.0004)&(hi[js,2]>lo[i,2]-.0004)]
  if not len(js):continue
  js=js[np.abs(normal[js]@normal[i])>.99999]
  if not len(js):continue
  js=js[(abs((t[js]-t[i,0])@normal[i]).max(axis=1)<.00036)&(abs(((t[i]-t[js,0:1])*normal[js,None,:]).sum(-1)).max(axis=1)<.00036)]
  for j in js:
   axis=np.abs(normal[i]).argmax();proj=np.arange(3)!=axis
   area,where=clip(t[i][:,proj],t[j][:,proj])
   area/=abs(normal[i,axis])
   if area<.000001:continue
   center=np.zeros(3);center[proj]=where
   center[axis]=np.dot(t[i,0]-center,normal[i])/normal[i,axis]
   if np.any(center<[-6.5,-.89,-6.5]) or np.any(center>[6.5,2.6,7]):continue
   pair=sorted((tuple(map(int,raw[i,:2])),tuple(map(int,raw[j,:2]))))
   contacts.append((int(np.sign(normal[i]@normal[j])),pair[0][0],pair[1][0],pair[0][1],pair[1][1],area,*center))
 with (folder/(side+'Contacts.tsv')).open('w',newline='') as f:
  csv.writer(f,delimiter='\t').writerows(contacts)
 total=collections.Counter()
 for d,i,j,a,b,area,*p in contacts:total[d,i,j]+=area
 print(side,len(t),len(contacts))
 for (d,i,j),area in total.most_common(20):
  print(d, i, j, round(area,6),info[i][1],info[j][1])
if __name__=='__main__':
 for side in sys.argv[2:]:scan(T/'Output'/('Selvedge'+sys.argv[1]),side)

