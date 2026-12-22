"""Independent geometric check of all four joins using the complete exported triangles."""
from pathlib import Path
import sys
import numpy as np
O=Path(__file__).resolve().parent/'Output'
import struct
d=O/sys.argv[1]
def get(k):
 with (d/(k+'_0.bin')).open('rb') as f:
  n,m=struct.unpack('<ii',f.read(8))
  v=np.fromfile(f,dtype='<f4',count=3*n).reshape(-1,3).astype(float)
  t=np.fromfile(f,dtype='<i4',count=m).reshape(-1,3)
  return v,t
def polar(v):
 x,y,z=(v-[125,0,-3250]).T
 return np.c_[np.rad2deg(np.arctan2(z,x))%360,y,np.hypot(x,z)]

report=[]
for section,a,y in [('Oil',85,25),('Oil',210,5),('Upper',265,25),('Upper',30,45)]:
 ramp,rt=get('Heel'+section+'run')
 deck,dt=get('Heeldeck'+str(y))
 def quads(v,t,side):
  angle,h,r=polar(v).T
  mask=(abs(h-y)<.00001)&(angle>a-.001)&(angle<a+5.001)&(r>24.4)&(r<37.41)
  tr=v[t[mask[t].all(1)]]
  tri=tr[np.linalg.norm(np.cross(tr[:,1]-tr[:,0],tr[:,2]-tr[:,0]),axis=1)>1]
  assert len(tri)==(4 if side else 2)
  return tri
 left=quads(ramp,rt,True)
 right=quads(deck,dt,False)
 def line(tris,radius):
  v=np.unique(tris.reshape(-1,3),axis=0)
  edge=v[np.abs(polar(v)[:,2]-radius)<.001]
  assert len(edge)==2
  return edge
 def check(A,B,r):
  e=line(A,r)
  assert np.array_equal(e,line(B,r))
  def signed(tri):
   return np.cross(e[1]-e[0],tri.reshape(-1,3)-e[0])[:,1]
  u=signed(A);v=signed(B)
  assert ((u>=0).all() and (v<=0).all() or (u<=0).all() and (v>=0).all()) and u.any() and v.any()
  # Each should have one complete edge in the actual index list.
  for tr in [A,B]:
   assert sum(all(any(np.array_equal(point,q) for q in face) for point in e) for face in tr)==1
 check(left[0:2],left[2:4],27.55)
 check(left[2:4],right,31)
 # Two former open sides now have full-height walls.
 a0,h0,r0=polar(ramp).T
 for cut in [a,a+5]:
  vmask=(abs(a0-cut)<.001)&(h0<=y)&(h0>=y-.481)&(r0>27.54)&(r0<31.01)
  tr=ramp[rt[vmask[rt].all(1)]]
  area=np.linalg.norm(np.cross(tr[:,1]-tr[:,0],tr[:,2]-tr[:,0]),axis=1)*.5
  assert abs(area[area>.45].sum()-3.45*(.443+.48)*.5)<.002
 report.append([section,y,'two exact edges','no area overlap','two caps'])
print(report)
(d/'Proof.tsv').write_text(''.join('\t'.join(map(str,r))+'\n' for r in report))

