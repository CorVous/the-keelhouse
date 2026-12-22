"""Fit pins below their planks, thread inside wooden ends and sailcloth to the cutting surface."""
from pathlib import Path
import numpy as np, hashlib,subprocess,sys
T=Path(__file__).resolve().parent
O=T/'Output'
import csv
def geo(key,stage="Pilot"):
 p=O/("Bolt"+stage)
 f=next(r[1] for r in csv.reader((p/"Manifest.tsv").open(encoding='utf-8-sig'),delimiter="\t") if r[0]==key)
 with open(p/f,'rb') as a:
  n,m=np.fromfile(a,'i',2)
  v,t=np.fromfile(a,'f',n*6).reshape(2,n,3)
  ncol=np.fromfile(a,'i',1)[0]
  color=np.fromfile(a,'B',ncol*4).reshape(-1,4)
  ids=np.fromfile(a,'i',m).reshape(-1,3)
 return v.astype(float),t.astype(float),color,ids

def topology(v,ix,far):
 pts=v[ix]
 revised=ix.copy()
 hinges=[]
 drop=set()
 # Paired leaf halves originally both use the centre cut through stem and tip.
 for i in np.flatnonzero((pts[:-1]==pts[1:,[0,2,1]]).all((1,2))):
  if i<1 or i+2>=len(ix):continue
  a,b,d=pts[i];u=pts[i-1,1];w=pts[i+2,2]
  if not (np.array_equal(pts[i-1,[0,2]],pts[i,:2]) and np.array_equal(pts[i+2,:2],pts[i,:2])):continue
  if abs(d[1]-u[1]-.026)>.0001 or not np.allclose((u+w)*.5+[0,.026,0],d,atol=.00008,rtol=0):continue
  if min(abs(np.linalg.norm(u-w)-k) for k in [.076,.178])>.0001:continue
  for t in [i-1,i+1]:
   x,y,z=ix[t];p=ix[t+1,2]
   assert np.array_equal(ix[t+1,:2],[x,z])
   revised[t:t+2]=[[x,y,p],[y,z,p]]
  hinges.append(i-1)
 if far:
  seen={};occupied=set()
  for i in range(len(ix)-1):
   if i in drop or i+1 in drop:continue
   union=set(map(tuple,pts[i]))|set(map(tuple,pts[i+1]))
   if len(union)!=4:continue
   q=np.array(sorted(union))
   a,b=[set(map(tuple,t)) for t in pts[i:i+2]]
   if len(a&b)!=2:continue
   r,s=map(np.array,a&b);x,y=map(np.array,a^b)
   d=np.cross(s-r,x-r);e=np.cross(s-r,y-r)
   if d@e>=0 or np.cross(y-x,r-x)@np.cross(y-x,s-x)>=0:continue
   if abs(d@(y-r))>.00015*np.linalg.norm(d):continue
   key=tuple(map(tuple,q))
   if key in seen:
    j=seen[key]
    if j+1<i and not {j,j+1}.intersection(drop) and not {i,i+1}.intersection(occupied):
     occupied.update([j,j+1]);drop.update([i,i+1])
   else:seen[key]=i
  seen_panels=seen
  seen=set()
  for i,t in enumerate(pts):
   if i in drop:continue
   key=tuple(sorted(map(tuple,t)))
   if key in seen:drop.add(i)
   seen.add(key)
  # A collapsed piece can leave just one of the opposite two triangles.
  # Keep the two faces spanning the entire convex panel.
  from itertools import combinations
  owners={tuple(sorted(map(tuple,t))):i for i,t in enumerate(pts) if i not in drop}
  retained=set()
  for quad,j in seen_panels.items():
   if {j,j+1}.intersection(drop):continue
   for key in combinations(quad,3):
    k=owners.get(key)
    if k is None or k in retained or k in (j,j+1) or k in drop:continue
    drop.add(k)
    retained.update((j,j+1))
 return hinges,sorted(drop)
def adjust(name,stage):
 v,n,c,ix=geo(name,stage)
 target=v[:,1].copy()
 pts=v[ix]
 used=set()
 events=[]
 def ids(i,length):return np.unique(ix[i:i+length])
 def bounds(i,length):
  a=pts[i:i+length]
  return a.min((0,1)),a.max((0,1))
 def sety(indices,new):
  assert not used.intersection(indices)
  target[indices]=new
  used.update(indices)
 def near(x,y):return np.allclose(x,y,atol=.00008,rtol=0)
 def box(i):
  a=pts[i:i+12].reshape(-1,3)
  return len(np.unique(a,axis=0))==8 and all(len(np.unique(p))==2 for p in a.T)
 # B() makes the horizontal bottom first. Find legs below the outside plank.
 mins=pts.min(1);maxs=pts.max(1)
 for i in np.flatnonzero((abs(maxs[:,1]-2)<.0001)&(abs(mins[:,1]-2)<.0001)&(np.minimum(abs(maxs[:,2]-mins[:,2]-.107),abs(maxs[:,2]-mins[:,2]-.115))<.0001)):
  if not box(i):continue
  l,h=bounds(i,12)
  close=near((h-l)[[0,2]],[.094,.107])
  if not close and not near(h[2]-l[2],.115):continue
  over=np.flatnonzero((abs(maxs[:,1]-h[1])<.0001)&(abs(mins[:,1]-h[1])<.0001)&(mins[:,0]<l[0]-.001)&(maxs[:,0]>h[0]+.001)&(mins[:,2]<l[2]-.001)&(maxs[:,2]>h[2]+.001))
  if close and not len(over):
   # The narrow benches straddle two boards. Require the joint to be inside the leg.
   a=np.flatnonzero((abs(maxs[:,1]-h[1])<.0001)&(abs(mins[:,1]-h[1])<.0001)&(mins[:,0]<h[0])&(maxs[:,0]>l[0])&(mins[:,2]<l[2])&(maxs[:,2]>h[2]))
   if len(a)==4 and min(mins[a,0])<l[0] and max(maxs[a,0])>h[0] and abs(max(mins[a,0])-min(maxs[a,0])-.007)<.0001:over=a
  if not len(over):continue
  j=over[0]-(0 if close else 4)
  if j<0 or not box(j):continue
  bot,top=bounds(j,12)
  if not near(top[1]-bot[1],.083 if close else .124):continue
  k=ids(i,12);u=k[v[k,1]>2.1]
  assert near(v[u,1],h[1])
  sety(u,bot[1]+.016)
  events.append(('leg' if close else 'end',i,j,len(u)))
 # 10-sided thread core, two 8-sided wooden ends and hub.
 for i in np.flatnonzero((abs(maxs[:,1]-mins[:,1])<.00001)&(mins[:,1]>2.15)&(mins[:,1]<3.28)):
  if i<20 or i+116>len(ix):continue
  if not np.array_equal(pts[i,0],pts[i+9,0]) or not np.array_equal(pts[i,0],pts[i+1,0]):continue
  i-=20
  l,h=bounds(i,40)
  if h[1]-l[1]<.15:continue
  a,b=bounds(i+40,32);e,f=bounds(i+72,32)
  if not near([a[1],b[1],e[1],f[1]],[l[1],l[1]+.026,h[1]-.026,h[1]]):continue
  if not near((b-a)[0],(h-l)[0]*1.182) or not near(a,e-[0,h[1]-l[1]-.026,0]):continue
  k=ids(i,40);ends=v[k,1]
  assert np.all((ends<l[1]+.0001)|(ends>h[1]-.0001)) and len(k)>40
  sety(k,np.where(ends<l[1]+.0001,l[1]+.019,h[1]-.019))
  u=ids(i+104,32);u=u[v[u,1]<h[1]+.01]
  assert len(u)>0 and near(v[u,1],h[1])
  sety(u,h[1]-.008)
  events.append(('spool',i,i+72,len(u)+len(k)))
 if name in ['Lace Exchange Sail patches','Lace Exchange Darning circle','Lace Exchange Shade maker']:
  spool=min(i for role,i,_,_ in events if role=='spool')
  start=spool-600
  assert len(ix)==spool+4*184+300+384
  base=v[ix[start,0],0];side=np.sign(v[ix[start+1,2],0]-base)
  cloth=ids(start,600)
  x=(v[cloth,0]-base)*side
  y=v[cloth,1].copy()
  on=y>2.7
  y[on]=np.maximum(y[on],2.788)
  flat=on&(x>.78)&(x<.984)&(abs(v[cloth,2]-v[ix[start,0],2]-1.84)<1.10)
  y[flat]=2.79
  sety(cloth,y)
  for j in range(30):
   pin=ids(spool+736+j*10,10)
   anchor=ix[start+j*20+10,0]
   assert abs(np.mean(v[pin,1])-v[anchor,1]-.009)<.001
   sety(pin,v[pin,1]+target[anchor]-v[anchor,1]-.002)
  rule=ids(len(ix)-384,384)
  assert near(min(v[rule,1]),2.832)
  sety(rule,v[rule,1]-.042)
  events.append(('sail',start,spool,len(cloth)))
 new=target.astype('f')
 change=np.flatnonzero(new!=v[:,1])
 if len(change):
  assert np.max(abs(new-v[:,1]))<.112
  updated=v.copy();updated[:,1]=new
  def normal(tris):return np.cross(tris[:,1]-tris[:,0],tris[:,2]-tris[:,0])
  orig,now=normal(pts),normal(updated[ix])
  touched=np.any(np.isin(ix,change),1)
  assert (np.sum(orig[touched]*now[touched],1)>0).all()
  assert near(updated.min(0),v.min(0)) and near(updated.max(0),v.max(0))
 return events,change,new
def main(stage):
 lines=[];events=[]
 for row in csv.reader((O/('Bolt'+stage)/'Manifest.tsv').open(encoding='utf-8-sig'),delimiter='\t'):
  name,path=row[0],row[5]
  ops,k,y=adjust(name,stage)
  v,_,_,ix=geo(name,stage)
  hinges,drop=topology(v,ix,name.startswith(('Long view ','Gossamer ')) or name in ['Court 21','Court 28','Court 29'])
  ops+= [('leaf',j,j+3,8) for j in hinges]+[('redundant',i,i,0) for i in drop]
  if not ops:continue
  digest=hashlib.sha256(Path(path).read_bytes()).hexdigest()
  assert digest in subprocess.check_output(['git','cat-file','-p','df55dd17:'+path]).decode()
  events.extend([[name,*op] for op in ops])
  lines.append([name,path,digest,','.join(str(i)+'='+format(y[i],'.9g') for i in k) or '-',','.join(map(str,hinges)) or '-',','.join(map(str,drop)) or '-'])
 for suffix,rows in [('Plan',lines),('Operations',events)]:
  with (T/('Bolt'+stage+suffix+'.tsv')).open('w',encoding='utf-8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 import collections
 print(len(lines),collections.Counter(row[1] for row in events))
if __name__=='__main__':main(sys.argv[1])

