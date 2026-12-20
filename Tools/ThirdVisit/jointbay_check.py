"""Audit the two recorded approaches against the reimport, then archive tabular evidence."""
from jointbay_models import *
import collections,shutil
dest=T/'Evidence'/'JointBay'
def checkmesh():
 old=catalog()
 new=catalog('Check')
 assert set(new)==set(old)
 entries=rows('Parts','Parts')
 assert len(entries)==21 and len({r[1] for r in entries})==15
 mutable={r[0] for r in entries}
 for k,row in new.items():
  assert old[k][4:13]==row[4:13] and old[k][14:]==row[14:],k
  if k not in mutable:
   assert (O/'JointBayCheck'/row[1]).read_bytes()==(O/'JointBayScan'/old[k][1]).read_bytes()
 for k in sorted(mutable):
  got=geo(k,"Check");made=make(k)
  for item,value in zip(got,made):
   assert np.array_equal(item,value),k
  if k in indices:
   v,n,c,t=geo(k)
   assert all(np.array_equal(a,b) for a,b in zip((v,n,c),got[:3]))
   assert not (collections.Counter(map(tuple,got[3]))-collections.Counter(map(tuple,t)))
  assert np.isfinite(got[0]).all() and got[3].max()<len(got[0])
 print('Matched',len(new),'visible meshes and separate collision')
def world(k,stage):
 v,n,c,t=geo(k,stage)
 return (v+location(k)).astype('f').astype(float)[t]
def span(tri,z):
 # Intersect the actual walking faces with a line along x at height 25.
 tri=tri[(abs(tri[:,:,1]-25)<.00005).all(1)]
 spans=[]
 for t in tri:
  if not t[:,2].min()<=z<t[:,2].max():continue
  x=[a[0]+(b[0]-a[0])*(z-a[2])/(b[2]-a[2]) for a,b in zip(t,t[[1,2,0]]) if min(a[2],b[2])<=z<max(a[2],b[2])]
  assert len(x)==2
  if max(x)>159 and min(x)<199:spans.append((min(x),max(x)))
 return sorted(spans)
def joints():
 deck=world('Heel deck 25','Check')
 main=world('Keelson 794','Check')
 lines=[]
 for key in ['Collider','Heel entrance','Reach Heel entrance','Gossamer Reach Heel entrance','Long view 1469']:
  f=world(key,'Check')
  f=f[(f[:,:,0].min(1)>161.99)&(f[:,:,0].max(1)<=196.51)]
  for j in range(257):
   z=-3253.185+6.37*(j+.3)/257
   a=span(deck,z)
   b=span(f,z)
   c=span(main,z)
   assert a and b and c,(key,j)
   diffs=[b[0][0]-a[-1][1],c[0][0]-b[-1][1]]+[y[0]-x[1] for x,y in zip(b,b[1:])]
   assert max(map(abs,diffs))<.00005,(key,j,diffs)
   lines.append([key,z,min(diffs),max(diffs)])
 print('Seam tests, max discrepancy',len(lines),max(max(abs(r[2]),abs(r[3])) for r in lines))
 return lines

def output(name,lines):
 dest.mkdir(exist_ok=True,parents=True)
 with (dest/(name+'.tsv')).open('w',newline='') as fp:csv.writer(fp,delimiter='\t',lineterminator='\n').writerows(lines)

def canal():
 x,z=np.mgrid[73.02:82.48:161j,-.85:.85:11j].reshape(2,-1)
 z+=134.79-.071*(x-73)
 traces=[]
 for key in piers:
  t=world(key,'Check')
  t=t[(t[:,:,0].min(1)>=72.999)&(t[:,:,0].max(1)<=82.501)&(t[:,:,1].min(1)>=4.999)&(t[:,:,1].max(1)<=5.551)]
  y=np.full_like(x,np.nan)
  for a,b,c in t:
   u=b-a;v=c-a
   det=u[0]*v[2]-u[2]*v[0]
   if abs(det)<1e-7:continue
   f=((x-a[0])*v[2]-(z-a[2])*v[0])/det
   g=(u[0]*(z-a[2])-u[2]*(x-a[0]))/det
   mask=(f>=-1e-6)&(g>=-1e-6)&(f+g<=1.000001)
   y[mask]=np.fmax(y[mask],(a[1]+f*u[1]+g*v[1])[mask])
  assert np.isfinite(y).all(),(key,x[np.isnan(y)][:5],z[np.isnan(y)][:5])
  traces.append(y)
 error=np.ptp(traces,axis=0).max()
 print('Canal',len(x),'max height change',error)
 assert error<.00005
 output("Incline",[['x','z']+piers]+list(zip(x,z,*traces)))

def photo():
 for key in 'Shape Shots Views Swaps Levels Groups Support Lanes Rail Spans'.split():
  assert rows('Set',key)==rows('Trial',key)==rows('Check',key),key
 for key in 'Groups Levels Views'.split():assert rows('Check',key)==rows('Before',key)
 a,b=[rows(k,'Shots') for k in ('Before','Check')]
 assert len(a)==len(b)==649 and all(i[:5]==j[:5] for i,j in zip(a,b))
 print('Forced regressions',[(j[0],i[7],j[7]) for i,j in zip(a,b) if int(j[7])>int(i[7])])
 for stage in ['Before','Check']:
  print(stage,np.array([[r[i] for i in (6,7,12)] for r in rows(stage,"Shots")],int).sum(0))
  for k in ('0','3'):
   s=[r for r in rows(stage,'Support') if r[0]==k]
   assert len(s)==8905 and all(int(r[4])>=1 and abs(float(r[5])-25)<.0001 for r in s)
  lane=rows(stage,'Lanes')
  assert len(lane)==1771 and all(int(r[4])==1 and 4.999<float(r[5])<5.551 for r in lane)
  span=rows(stage,'Spans')
  if stage=='Check':assert len(span)==380 and min(int(r[4]) for r in span)>=30
 a,b=[rows(k,'Transitions') for k in ('Range','Saved')]
 assert len(a)==len(b)==814 and all(i[:6]==j[:6] for i,j in zip(a,b))
 assert len(set(r[0] for r in a))==11
 result=[]
 for name in sorted(set(i[0] for i in a)):
  v=[sum(int(r[8])+int(r[9]) for r in data if r[0]==name) for data in [a,b]]
  result.append([name,*v,v[1]-v[0]])
 print('Automatic',result)
 output("RangeSummary",[['group','prior','saved','delta']]+result)
 assert all(r[5] in ('0','-1') for r in b if not r[1].startswith('Edge'))

def archive():
 for stage in 'Find Scan Pilot Sample Fit Floor FloorParts First FirstParts Before Parts Trial Range Set Check Saved'.split():
  folder=O/('JointBay'+stage)
  assert folder.is_dir(),stage
  save=dest/stage
  save.mkdir(exist_ok=True)
  for f in folder.iterdir():
   if f.suffix=='.tsv' or f.suffix=='.jpg' and (stage=='Find' or stage in ('Before','Check') and f.stem in 'Exit Step Under Outside OutsideLow Rail Turn TowardRoad Between Reach ReachBack CanalRail South North Corner'.split()):
    shutil.copyfile(f,save/f.name)
if __name__=='__main__':
 photo();canal();checkmesh()
 output("Profiles",[['part','z','min_dx','max_dx']]+joints())
 archive()

