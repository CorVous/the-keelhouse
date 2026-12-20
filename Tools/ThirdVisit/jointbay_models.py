from pathlib import Path
import numpy as np,csv,sys,hashlib,subprocess
T=Path(__file__).resolve().parent
O=T/'Output'
import csv
def rows(stage,key):return list(csv.reader((O/('JointBay'+stage)/(key+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))

def catalog(stage='Scan'):
 return {r[0]:r for r in rows(stage,'Manifest')}
def geo(key,stage='Scan'):
 p=O/("JointBay"+stage)
 if key=='Collider':p=O/('JointBay'+('Pilot' if stage=='Scan' else stage))/'Collider.bin'
 else:p=p/catalog(stage)[key][1]
 with open(p,'rb') as a:
  n,m=np.fromfile(a,'i',2)
  v,t=np.fromfile(a,'f',n*6).reshape(2,n,3)
  ncol=np.fromfile(a,'i',1)[0]
  color=np.fromfile(a,'B',ncol*4).reshape(-1,4)
  ids=np.fromfile(a,'i',m).reshape(-1,3)
 return v.astype(float),t.astype(float),color,ids

def location(key):
 if key=='Collider':return np.zeros(3)
 return np.array(catalog()[key][15:18],dtype='f').astype(float)

# Reuse the exact ring vertices in scene space. The last 25 cm reaches partway across the next facet.
def fit(key):
 v,n,c,t=geo(key)
 p=location(key)
 ref=geo("Heel deck 25")[0]
 rim=ref[(abs(ref[:,1]-25)<1e-5)&(ref[:,0]>161.8)&(ref[:,0]<162.41)&(abs(ref[:,2]+3250)<6.51)]
 rim=rim[np.hypot(rim[:,0]-125,rim[:,2]+3250).round(3)==37.4]
 rim=np.unique(rim,axis=0)
 assert len(rim)==5
 rim=rim[rim[:,2].argsort()]
 a=ref[:,0]
 z=np.array([-3253.51,rim[1,2],-3250,rim[3,2],-3246.49],dtype='f').astype(float)
 left=np.interp(z,rim[:,2],rim[:,0]).astype('f').astype(float)
 assert abs(left[2]-162.4)<1e-5 and abs(left[0]-162.225)<.002
 right=196.5
 block=v[t]+p
 if key=='Long view 1469':
  # Four thin triangles of the old distant bridge, with a second diagonal.
  cut=np.arange(5,9)
  assert len(t)==2500 and set(t[cut].ravel())=={0,6,7,8}
 else:
  cut=np.arange(16 if key in ('Heel entrance','Collider') else 12)
  assert np.max(abs(block[cut][:,:,2]+3250))<3.52 and np.min(block[cut][:,:,1])>24.13 and block[cut][:,:,1].max()==25
 assert np.ptp(block[cut][:,:,0])>34.5
 out=[];norms=[];ids=[];colors=[]
 def panel(q,want):
  q=np.array(q,float)
  d=np.cross(q[1]-q[0],q[2]-q[0]);d/=np.linalg.norm(d)
  if d@want<0:q=q[::-1];d=-d
  assert d@want>.985
  j=len(v)+len(out)
  ids.extend([[j,j+1,j+2],[j,j+2,j+3]])
  out.extend(q-p);norms.extend([d]*4);colors.extend([[174,171,159,255]]*4)
 def at(i,h,outer=False):return [right if outer else left[i],h,z[i]]
 for i in range(4):
  for h,s in [(25,1),(24.168,-1)]:
   if key=='Collider' and h==25:
    # Short leading triangles keep ray query edge tolerance small on the shared arc.
    q,r=at(i,h),at(i+1,h)
    m,l=[162.76,h,z[i]],[162.76,h,z[i+1]]
    panel([q,r,l,m],[0,s,0])
    panel([m,l,at(i+1,h,True),at(i,h,True)],[0,s,0])
   else:panel([at(i,h),at(i+1,h),at(i+1,h,True),at(i,h,True)],[0,s,0])
  # The ring slab already closes the upper 48 cm of each contact.
  panel([at(i,24.168),at(i,24.52),at(i+1,24.52),at(i+1,24.168)],[-1,0,0])
 for i,s in [(0,-1),(4,1)]:
  panel([at(i,24.168),at(i,25),at(i,25,True),at(i,24.168,True)],[0,0,s])
 t=np.vstack((np.delete(t,cut,axis=0),ids))
 v=np.vstack((v,out));n=np.vstack((n,norms));c=np.vstack((c,colors))
 used,ix=np.unique(t.ravel(),return_inverse=True)
 return v[used].astype('f'),n[used].astype('f'),c[used].astype('B'),ix.reshape(-1,3).astype('i')

def unit(d):return d/np.linalg.norm(d)
Y=np.array([0.,1.,0.])
X=np.array([1.,0.,0.])
class Shape:
 def __init__(self):self.parts=[]
 def take(self,src,tri):
  v,n,c,t=src
  keys,ti=np.unique(t[tri].ravel(),return_inverse=True)
  self.parts.append((v[keys],n[keys],c[keys],ti.reshape(-1,3)))
 def quad(self,a,b,c,d,col):
  pts=np.array([a,b,c,d])
  norm=unit(np.cross(b-a,c-a))
  self.parts.append((pts,np.tile(norm,(4,1)),np.tile(col,(4,1)),np.array([[0,1,2],[0,2,3]])))
 def beam(self,a,b,across,thickness,col,thin=False):
  # Open ends meet the post or the heel. Keep actual width on both axes.
  d=unit(b-a);r=unit(np.cross(d,across))*thickness/2
  x=unit(np.cross(d,r))*thickness/2
  if thin:
   self.quad(a-r,b-r,b+r,a+r,col)
   self.quad(a-x,b-x,b+x,a+x,col)
  else:
   off=[x+r,x-r,-x-r,-x+r]
   for i in range(4):
    h,k=off[i-1],off[i];self.quad(a+h,b+h,b+k,a+k,col)
 def finish(self,key):
  v,n,c,t=[],[],[],[];count=0
  for p,q,l,f in self.parts:
   v.append(p);n.append(q);c.append(l);t.append(f+count);count+=len(p)
  return (np.vstack(v)-location(key)).astype('f'),np.vstack(n).astype('f'),np.vstack(c).astype('B'),np.vstack(t).astype('i')
def clean(v,ix):
 pts=v[ix]
 drop=set()
 if True:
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

 return sorted(drop)

def pier(key):
 v,n,c,t=geo(key);v+=location(key)
 out=Shape()
 close=key.startswith('Bloom')
 far=key.startswith('Long')
 src=geo('Bloom 32 Orchard incline')
 a,b,l,u=src
 if close:
  out.take(src,np.arange(len(u)))
 else:
  cut=np.arange(110,118) if far else np.arange(2477,2678)
  assert not np.intersect1d(t[cut].ravel(),np.delete(t,cut,axis=0).ravel()).size
  assert (v[t[cut],2]>131).all() and (v[t[cut],2]<137).all()
  ix=np.delete(t,cut,axis=0)
  out.take((v,n,c,ix),np.delete(np.arange(len(ix)),clean(v,ix)))
  out.take(src,np.array([104,105,106,267,268,509,510,751,752,905,906,939,940,941]))
 sea=[42,102,97,255];cream=[255,248,219,255]
 oak=[144,103,75,255];brass=[191,121,72,255];iron=[100,66,56,255]
 # Continue the two original rails at the open sockets. Posts start on the stringers.
 for edge in (1,-1):
  j=600 if edge>0 else 720
  w=a[u[j:j+7]].reshape(-1,3)
  start=np.unique(w[w[:,0]>77],axis=0).mean(0)
  assert abs(start[1]-6.17744)<.0001
  if edge>0:
   pts=[[73.,4.999,136.22],[74.078,5.003,136.122],[75.841,5.065,135.982],start-Y*1.02,[79.375,5.268,135.679],[81.133,5.430,135.548],[82.425,5.54,135.425]]
   post=np.array([82.632,6.555,135.341])
  else:
   pts=[[73.,4.999,133.405],[73.984,5.005,133.31],[75.573,5.065,133.178],start-Y*1.02,[79.013,5.263,132.866],[80.778,5.338,132.735],[82.426,5.398,132.64]]
   post=np.array([82.632,6.427,132.899])
  pts=np.array(pts)
  if not close:
   for f,g in zip(pts,pts[1:]):out.beam(f-Y*.191,g-Y*.191,Y,.335,iron,far)
   if not far:
    for r in (pts[0],pts[3]):out.beam(r-Y*.26,np.array([r[0],-3.52,r[2]]),X,.245,oak,True)
  route=np.vstack([pts[3 if close else 1:]+Y*1.02,post])
  for f,g in zip(route,route[1:]):
   out.beam(f,g,Y,.103,oak,not close)
   if not far:out.beam(f-Y*.45,g-Y*.45,Y,.041,brass,not close)
   if close:out.beam(f-Y*.91,g-Y*.91,Y,.093,[213,145,65,255])
  # Return the handrail to the existing pier stanchion at the lower end.
  if not far:
   dock=np.array([72.88,6.035,136.73 if edge>0 else 133.35])
   out.beam(dock,pts[1]+Y*1.02,Y,.1,oak,not close)
   out.beam(dock-Y*.45,pts[1]+Y*.57,Y,.043,brass,not close)
  for p in route[:-1]:
   if close:
    # A slightly wider post hides the join between successive sloped timbers.
    out.beam(p-Y*1.10,p+Y*.066,X,.124,sea)
    out.beam(p+Y*.054,p+Y*.114,X,.148,cream)
    s=.074
    out.quad(*(p+Y*.114+[i*s,0,k*s] for i,k in [(-1,-1),(-1,1),(1,1),(1,-1)]),cream)
   else:out.beam(p-Y*1.14,p+Y*.05,X,.118,sea,True)
 return out.finish(key)
indices=['Bank 519','Bank 520','Camber 107','Long view 968','Gossamer Reach Shift galley','Gossamer Reach Grease cup service','Long view 1182','Long view 547','Gossamer Wash far Lace from cloth wood','Long view 83','Long view 990']
piers=['Bloom 32 Orchard incline','Bank 518','Long view 969']
braces=['Seed chart','Seed chart distant']
def brace(key):
 v,n,c,t=geo(key)
 count=0
 for j in range(12,len(t)-11):
  if c[t[j,0],0]!=183 or c[t[j-1,0],0]!=41:continue
  if not ((c[t[j:j+12,0],0]==183).all() and (c[t[j-12:j,0],0]==41).all()):continue
  part=t[j:j+12];k=np.unique(part.ravel());d=unit(n[t[j,0]])
  a=v[k]@d;b=v[t[j-12:j].ravel()]@d
  assert abs(np.ptp(a)-.23)<.0001 and abs(np.ptp(b)-.23)<.0001 and abs(a.mean()-b.mean())<.0001
  assert not np.intersect1d(np.delete(t,np.arange(j,j+12),axis=0).ravel(),k).size
  v[k]-=np.sign(a-a.mean())[:,None]*.019*d
  count+=1
 assert count==21
 return v.astype('f'),n.astype('f'),c,t
def folded_posts(v,c,t):
 # Each flattened shaft became a pair of opposed trapezoids. Check that
 # either triangulation alone spans the same four exterior corners.
 removed=set()
 p=v[t]
 m=np.where((np.ptp(p[:,:,2],axis=1)<1e-6)&(np.ptp(p[:,:,1],axis=1)>3)&(c[t[:,0],0]==100))[0]
 def extent(q):
  x=p[q,:,:2]
  a=x.reshape(-1,2)
  lo=a[a[:,1]<a[:,1].min()+1e-5];hi=a[a[:,1]>a[:,1].max()-1e-5]
  if len(lo)+len(hi)!=len(a):return
  u=x[:,1]-x[:,0];w=x[:,2]-x[:,0]
  area=u[:,0]*w[:,1]-w[:,0]*u[:,1]
  target=(np.ptp(lo[:,0])+np.ptp(hi[:,0]))*np.ptp(a[:,1])
  if not (target>.05 and abs(abs(sum(area))-target)<.00002 and abs(sum(abs(area))-target)<.00002):return
  return (tuple(np.round([lo[:,0].min(),lo[:,0].max(),hi[:,0].min(),hi[:,0].max(),a[:,1].min(),a[:,1].max()],5)),np.sign(sum(area)))
 for j in m:
  if j in removed or j+5>=len(t):continue
  if not np.isin(np.arange(j,j+6),m).all() or np.ptp(p[j:j+6,:,2])>1e-6:continue
  a=extent(slice(j,j+3));b=extent(slice(j+3,j+6))
  if a and b and a[0]==b[0] and a[1]!=b[1]:removed.update(range(j+3,j+6))
 return np.delete(t,sorted(removed),axis=0)

def make(key):
 if key in braces:return brace(key)
 if key in piers:return pier(key)
 if key in indices:
  v,n,c,t=geo(key)
  drop=clean(v,t)
  assert drop
  ix=np.delete(t,drop,axis=0)
  if key=='Bank 519':ix=folded_posts(v,c,ix)
  return v.astype('f'),n.astype('f'),c,ix
 return fit(key)

def plan(pilot):
 root=O/('JointBaySample' if pilot else 'JointBayParts')
 root.mkdir(exist_ok=True)
 lines=[]
 for key in ['Heel entrance','Collider','Reach Heel entrance','Gossamer Reach Heel entrance','Long view 1469']+piers+indices+braces:
  if pilot and key not in ('Heel entrance','Collider'):continue
  v,n,c,ix=make(key)
  path=rows('Pilot','Contact')[0][3] if key=='Collider' else catalog()[key][5]
  digest=hashlib.sha256(Path(path).read_bytes()).hexdigest()
  assert digest in subprocess.check_output(['git','cat-file','-p','9ac1f8a6:'+path]).decode()
  binary=root/(str(len(lines))+'.bin')
  with binary.open('wb') as wr:
   for a in [np.array([len(v),ix.size],'i'),v,n,c,ix]:a.tofile(wr)
  lines.append([key,path,digest,binary.name,hashlib.sha256(binary.read_bytes()).hexdigest(),len(geo(key)[3]),len(ix),'indices' if key in indices else 'full'])
  print(key,len(ix))
 with (root/'Parts.tsv').open('w',encoding='utf-8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(lines)
if __name__=='__main__':plan(sys.argv[1]=='Fit')

