"""Find individual furniture, edges and supports even inside joined meshes."""
from pathlib import Path
import numpy as np
import json,csv,struct,re,collections
src=Path('Tools/SurfaceReview/Output/current')
to=Path('Tools/Visit/Output')
data={i:m for m in map(json.loads,open(src/'source.jsonl')) for i in m['ids']}
def items():
 with open(src/'source.bin','rb') as f:
  for r in map(json.loads,open(src/'renderers.jsonl')):
   if r['id'] not in data or r['zone']<0 or any(l[1] for l in r['lod']):continue
   s=data[r['id']]
   f.seek(s['offset'])
   k,n,m=struct.unpack('<iii',f.read(12))
   v=np.fromfile(f,'<f4',n*3).reshape(n,3)
   t=np.fromfile(f,'<u4',m).reshape(-1,3)
   mat=np.array(r['matrix']).reshape(3,4)
   yield r,v@mat[:,:3].T+mat[:,3],t
def main():
 w=csv.writer(open(to/'faces.tsv','w',encoding='utf8',newline=''),delimiter='\t',lineterminator='\n')
 w.writerow('id path x y z ax az width depth'.split())
 count=0
 for r,v,t in items():
  name=r['path']
  if any(s in name for s in ['Long views/','Keelhouse - Quarters/','Light Volume',' - shadow','/Cabin/','/Oyster car/','/Tern car/']):continue
  a=v[t]
  h=np.where(np.ptp(a[:,:,1],axis=1)<.00075)[0]
  h=h[h<len(a)-1];q=a[h]
  e=q[:,1]-q[:,0];b=q[:,2]-q[:,1]
  x=np.linalg.norm(e,axis=1);z=np.linalg.norm(b,axis=1)
  ok=(abs((e*b).sum(axis=1))<.002*x*z)&(np.minimum(x,z)>.166)&(np.maximum(x,z)>.46)&(np.minimum(x,z)<1.85)&(np.maximum(x,z)<10)&(np.cross(e,b)[:,1]>0)
  h=h[ok];q=q[ok];e=e[ok];b=b[ok];x=x[ok];z=z[ok]
  tip=q[:,0]+b
  k=np.minimum(np.linalg.norm(tip-a[h+1,2],axis=1),np.linalg.norm(tip-a[h+1,1],axis=1))<.001
  for i in np.where(k)[0]:
   mid=(q[i,0]+q[i,2])*.5
   u,wid,dep=(e[i]/x[i],x[i],z[i]) if x[i]>=z[i] else (b[i]/z[i],z[i],x[i])
   w.writerow([r['id'],name,*[round(n,4) for n in (*mid,u[0],u[2],wid,dep)]])
   count+=1
 print(count)
if __name__=='__main__':main()
