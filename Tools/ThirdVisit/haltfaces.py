"""Compare every board and long rail face against both middle profiles."""
import csv
from pathlib import Path
import numpy as np
from haltrail import read,D,root,digest,parts
def geometry(file):
 with file.open("rb") as f:
  n,k=np.fromfile(f,"i4",2)
  return [np.fromfile(f,t,x*n if x else k).reshape(-1,x or 3) for t,x in [("f4",3),("f4",3),("f4",4),("u1",4),("i4",0)]]
def keys(a,ix):
 v,n,u,c,t=a
 # Same winding, pigment, normal and board UV, irrespective of vertex packing.
 return {b''.join(x[row].tobytes() for x in (v,n,u,c)) for row in t[ix]}
def check():
 bend=[['profile','triangles','x','z','base','top','distance_to_next_m']]
 for tier in ['near','far']:
  v,_,_,c,t=read('Wash South bend 5 '+tier)
  posts=[]
  for triangles,ix in parts(v,c,t):
   x=v[ix]
   if len(triangles) not in (18,28) or np.ptp(x[:,1])<1.15:continue
   if x[:,0].min()<1052.5 or x[:,0].max()>1053.4 or x[:,2].min()<-1469.3 or x[:,2].max()>-1468.:continue
   posts.append([len(triangles),x[:,0].mean(),x[:,2].mean(),x[:,1].min(),x[:,1].max()])
  posts.sort(key=lambda a:a[2])
  assert len(posts)==3
  for i,p in enumerate(posts):
   step=np.linalg.norm(np.subtract(posts[i+1][1:3],p[1:3])) if i<2 else ''
   bend.append([tier,*p,step])
 with (root/'Evidence/HaltRail/Inside.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(bend)
 out=[['walk','surface','distinct_faces','missing_old','missing_saved']]
 saved=root/'Output/HaltSaved/Mesh.tsv'
 ids={row[0]:row[-1] for row in csv.reader(saved.open(),delimiter='\t')}
 assert len(ids)==12
 for name,record in ids.items():
  near=read(name+' near')
  v,n,u,c,t=near
  old=read(name+' far')
  new=geometry(D/(name+'.next'))
  assert digest(new)==record
  base=keys(old,slice(None))
  after=keys(new,slice(None))
  spread=np.ptp(v[t][:,:,[0,2]],axis=1)
  long=np.linalg.norm(spread,axis=1)>.5
  tag=u[t[:,0],3]
  for label,mask in [('oak',tag==41),('timber edges and handrails',long&(tag==1)&(c[t[:,0],0]==173)),('teal beams and rails',long&(tag==1)&(c[t[:,0],0]==74))]:
   ref=keys(near,mask)
   assert len(ref)>0
   out.append([name,label,len(ref),len(ref-base),len(ref-after)])
   assert not ref-after,(name,label,len(ref-after))
 with (root/'Evidence/HaltRail/Surfaces.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(out)
 print('expected, missing old, missing now',np.sum([r[2:] for r in out[1:]],axis=0))
if __name__=='__main__':check()
