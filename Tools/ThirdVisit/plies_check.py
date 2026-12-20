"""Check the actual triangle corners and material coordinates in the installed timber."""
from pathlib import Path
import numpy as np
from PIL import Image
O=Path("Tools/ThirdVisit/Output")
def get(i,tag):
 with open(O/tag/f'{i}.bin','rb') as f:
  n,l=np.fromfile(f,'<i4',2)
  a=np.fromfile(f,'<f4',11*n).reshape(-1,11)
  c=a[:,10].copy().view('uint8').reshape(n,4)
  t=np.fromfile(f,'<i4',l).reshape(-1,3)
 return a[:,:3].astype(float),a[:,3:6],a[:,6:10],c,t

summary=["site\tedges\tlength_m\tmatched_seams\tretained_faces\tall_faces\tresets_before\tresets_after\tend_min_m\tend_max_m"]
for i in range(8):
 p,n,q,c,t=get(i,'PliesSaved')
 a,b,u,d,old=get(i,'PliesSite')
 surface=t[(q[t,3]==42).all(1)]
 assert np.array_equal(p[surface],a[old[(u[old,3]==42).all(1)]])
 band=t[(q[t,3]==-61).all(1)]
 other=t[~(q[t,3]==-61).all(1)]
 assert len(band)==8*len(surface)
 assert (np.ptp(q[t,3],axis=1)==0).all()
 assert len(other)==len(old)-len(surface)*2
 # Compare untouched triangles, including position, normal, colour and UV, with their exact original data.
 def records(pos,norm,uv,col,ix):
  arr=np.hstack((pos,norm,uv,col)).astype('<f4')[ix]
  return sorted(r.tobytes() for r in arr)
 from collections import Counter
 diff=Counter(records(a,b,u,d,old))
 diff.subtract(records(p,n,q,c,other))
 assert min(diff.values())==0 and sum(diff.values())==2*len(surface)
 top={tuple(p[k]):q[k,1] for k in np.unique(surface)}
 cuts={}
 for k in np.unique(band):
  if q[k,2]==0:
   assert top[tuple(p[k])]==q[k,1]
   assert tuple(p[k]) not in cuts
   cuts[tuple(p[k])]=q[k,0]
 assert cuts.keys()==top.keys()
 reset=0
 for key in cuts:
  ids=np.flatnonzero((a==key).all(1)&(u[:,3]==43))
  if len(ids)>1 and np.ptp(u[ids,0])>.001:reset+=1
 dist=seams=0
 widths=[]
 for face in band:
  at=p[face]
  cross=np.cross(at[1]-at[0],at[2]-at[0])
  assert np.linalg.norm(cross)>1e-6
  line=face[q[face,2]==0]
  if len(line)!=2:continue
  m,l=line; delta=abs(q[m,1]-q[l,1]);length=np.linalg.norm(p[m]-p[l])
  assert delta>0 and abs(length-abs(q[m,0]-q[l,0]))<.00005
  dist+=length;seams+=delta;widths.append(length/delta)
 assert len(widths)==len(surface)
 summary.append("\t".join(map(str,(i,len(widths),round(dist,4),int(seams),len(other),len(t),reset,0,min(widths),max(widths)))))
print(*summary,sep="\n")
dest=O/'PliesSaved'
(dest/'Audit.tsv').write_text("\n".join(summary)+"\n")
shots=[]
for f in sorted(dest.glob("*.jpg")):
 frame=np.asarray(Image.open(f),dtype=int)
 def changed(tag):return np.count_nonzero(np.max(abs(frame-np.asarray(Image.open(O/tag/f.name))),axis=2)>8)
 shots.append((f.stem,changed("PliesBefore"),changed("PliesTrial")))
assert len(shots)==55
(dest/"Views.tsv").write_text("shot\tbefore\ttrial\n"+"".join("%s\t%d\t%d\n"%r for r in shots))
print("Largest differences from trial", sorted(shots,key=lambda r:-r[2])[:4])
print("Min and max difference on end shots",min(r[1] for r in shots if "End" in r[0]),max(r[1] for r in shots if "End" in r[0]))
