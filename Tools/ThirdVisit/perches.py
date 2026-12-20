"""Level rest bays on existing Second Wash bents. Requires the Baluster versions of the timber meshes."""
import csv,sys,collections
from pathlib import Path
import numpy as np
from haltrail import digest,packed
O=Path(__file__).resolve().parent/'Output'
D=O/'Perches'
def read(key):
 with (O/'Perches'/(key+'.bin')).open('rb') as f:
  n,k=np.fromfile(f,'i4',2)
  v,r,u,c,t=[np.fromfile(f,dt,n*x if x else k).reshape(-1,x or 3) for x,dt in [(3,'f4'),(3,'f4'),(4,'f4'),(4,'u1'),(0,'i4')]]
 return v,r,u,c,t
import re
def vec(z):return np.array(list(map(float,re.findall(r'-?\d+\.\d+',z))))
sites=[x.split('\t') for x in (O/'Perches/Sites.tsv').read_text().splitlines()]
def basis(row):
 a,b,center=map(vec,row[4:7])
 out=center-(a+b)/2;out[1]=0;out/=np.linalg.norm(out)
 along=b-a;along[1]=0;length=np.linalg.norm(along);along/=length
 out=np.cross([0,1,0],along)*int(row[2])
 return a,np.array([along,[0,1,0],out]).T,length,(b-a)[1]/length

def railcut(obj,row):
 a,M,L,k=basis(row)
 v,n,u,c,t=obj
 x,y,z=((v-a)@M).T;y-=x*k
 cut=np.zeros(len(t),bool)
 for h,col in [(.095,173),(.52,74),(1.02,173)]:
  ok=(abs(y-h)<.069)&(abs(z)<.054)&(c[:,0]==col)&(u[:,3]==1)
  at=np.where(ok[t].all(1)&(x[t].min(1)<.1)&(x[t].max(1)>L-.1)&(x[t].min(1)>-.04)&(x[t].max(1)<L+.04))[0]
  assert len(at)==8 and at[-1]==at[0]+7,(row[3],h,at)
  s=at[0];end=s+8
  while end<len(t) and ok[t[end]].all() and np.ptp(x[t[end]]) <.1:end+=1
  assert end-s in [12,14,16],(row[3],h,end-s)
  assert sum(x[t[q]].mean()<.05 for q in range(s+8,end)) in (2,4)
  assert sum(x[t[q]].mean()>L-.05 for q in range(s+8,end)) in (2,4)
  cut[s:end]=True
 return cut
def unit(a):return a/np.linalg.norm(a)
def parts(v,c,t):
 links=list(range(len(v)))
 def root(i):
  while links[i]!=i:
   links[i]=links[links[i]]
   i=links[i]
  return i
 point={}
 for i,x in enumerate(v):
  k=(x.tobytes(),c[i].tobytes())
  links[i]=point.setdefault(k,i)
 for a,b,d in t:
  links[root(a)]=root(b)
  links[root(d)]=root(b)
 groups=collections.defaultdict(list)
 for j,(a,b,d) in enumerate(t):groups[root(a)].append(j)
 for ids in groups.values():
  yield ids,np.unique(t[ids])

def bearing(row,origin,M,k,h):
 # Match one physical nine-sided piling under the first post.
 v,r,u,c,t=read('Wash '+row[0]+' legs near')
 candidates=[]
 for ids,I in parts(v,c,t):
  if len(ids)!=36 or c[I[0],0]!=74:continue
  P=(v[I].astype(float)-origin)@M
  end=P[P[:,1]>P[:,1].max()-.13]
  foot=P[P[:,1]<P[:,1].min()+.13]
  A=end.mean(0);B=foot.mean(0)
  if np.linalg.norm(A-[0,-.405-k*h,-.38])>.12:continue
  y=-3.015-k*h
  t0=(y-A[1])/(B[1]-A[1])
  radius=(1-t0)*np.linalg.norm(end-A,axis=1).max()+t0*np.linalg.norm(foot-B,axis=1).max()
  candidates.append((A+t0*(B-A),unit(A-B),radius))
 assert len(candidates)==1,(row[3],len(candidates))
 return candidates[0]
def rgb(c):return [*bytes.fromhex(c),255]
teal='4a847b';bronze='d49d56';iron='324745';rust='97442f';pine='ad7751';dark='684639'
def add_bay(row,level,idx):
 old=read(row[3]+' '+level)
 v,n,u,c,t=old
 far=level=='far'
 cut=railcut(old,row)
 keep=t[~cut]
 I,inv=np.unique(keep.ravel(),return_inverse=True)
 V,N,U,C=[x[I].tolist() for x in old[:4]]
 T=inv.reshape(-1,3).tolist()
 a,M,L,k=basis(row)
 origin=a+np.array([0,k*L*.5+.015,0])
 def pt(x,z):return np.array([x,(x-L/2)*k*(1-smooth(z/2.12)),z])
 def smooth(x):
  x=np.clip(x,0,1)
  return x*x*(3-2*x)
 def emit(pts,tint,normal,uv=None):
  pp=np.asarray(pts)
  ii=len(V);num=len(pts)
  w=origin+pp@M.T
  cr=np.cross(w[1]-w[0],w[2]-w[0])
  sign=np.dot(cr,M@normal)
  assert abs(sign)>1e-10
  V.extend(w.tolist())
  N.extend([list(unit(cr)*np.sign(sign))]*num)
  C.extend([rgb(tint)]*num)
  U.extend(uv if uv is not None else [[0,0,0,1]]*num)
  for j in range(1,num-1):T.append([ii,ii+j,ii+j+1] if sign>0 else [ii,ii+j+1,ii+j])
 X,Y,Z=np.eye(3)
 def beam(p,q,w,h,col,board=-1,axis=Y):
  p,q=np.array(p),np.array(q)
  d=unit(q-p)
  R=unit(np.cross(d,axis))*w*.5
  H=unit(np.cross(R,d))*h*.5
  ring=[-R-H,R-H,R+H,-R+H]
  for j,r0 in enumerate(ring):
   r1=ring[(j+1)%4]
   uv=None
   if board>=0:
    span=np.linalg.norm(q-p)
    uv=[[s,y+board,span,41 if j==2 else 43] for s,y in [(0,.014),(span,.014),(span,.986),(0,.986)]]
   emit([p+r0,q+r0,q+r1,p+r1],col,r0+r1,uv)
  for e,dn in [(p,-d),(q,d)]:emit([e+r for r in ring],col,dn)
 def rail(path,w,h,col):
  # Form one bent strip. Shared mitres have no pair of overlapping end caps.
  lateral=[unit(np.cross(q-p,Y)) for p,q in zip(path,path[1:])]
  rings=[]
  for j,p in enumerate(path):
   a,b=lateral[max(j-1,0)],lateral[min(j,len(lateral)-1)]
   d=unit(a+b);R=d*w*.5/np.dot(a,d);H=Y*(h*.5)
   rings.append([p-R-H,p+R-H,p+R+H,p-R+H])
  for j,(a,b) in enumerate(zip(rings,rings[1:])):
   for k,d in enumerate([-Y,lateral[j],Y,-lateral[j]]):
    m=(k+1)%4
    emit([a[k],b[k],b[m],a[m]],col,d)
  emit(rings[0],col,path[0]-path[1]);emit(rings[-1],col,path[-1]-path[-2])
 def shaft(p,q,rad,col,div=8):
  p,q=np.array(p),np.array(q)
  ax=unit(q-p);x=unit(np.cross(ax,X if abs(ax[0])<.9 else Z));z=np.cross(ax,x)
  ring=[rad*(np.cos(theta)*x+np.sin(theta)*z) for theta in np.arange(div)*(2*np.pi/div)]
  for j,r0 in enumerate(ring):
   r1=ring[(j+1)%len(ring)]
   emit([p+r0,q+r0,q+r1,p+r1],col,r0+r1)
  emit([p+r for r in ring],col,-ax);emit([q+r for r in ring],col,ax)
 # A warped apron meets the slope flush, then unwinds to a horizontal deck.
 # Keep the outer shoulders clear of the rail feet. Each top strip has its own grain.
 depth=4.45
 zs=np.r_[-.058,.083,np.linspace(.083,2.12,9)[1:],np.linspace(2.12,3.99,8)[1:],4.22,depth]
 def inset(z):return max(0,z-3.99)*.94
 def base(x,z):return pt(x,z)-Y*(.011 if z<0 else .195)
 for j,(z0,z1) in enumerate(zip(zs,zs[1:])):
  tint=['a46b45','b77d51','b57c53','ac7852','9c684b'][(idx+j*3+j//3)%5]
  count=5 if z0<2.12 else 1
  def edge(z,f):return inset(z)+(L-2*inset(z))*f
  for m in range(count):
   coords=[(edge(z,f),z) for z,f in [(z0,m/count),(z0,(m+1)/count),(z1,(m+1)/count),(z1,m/count)]]
   verts=[pt(*pair) for pair in coords]
   uv=[[x,j+.006+.988*(z-z0)/(z1-z0),L,41] for x,z in coords]
   for sel in [(0,1,2),(0,2,3)]:
    emit([verts[i] for i in sel],tint,Y,[uv[i] for i in sel])
   emit([base(*pair) for pair in coords],iron,-Y)
  for m in [0,1]:
   x0,x1=edge(z0,m),edge(z1,m)
   emit([pt(x0,z0),pt(x1,z1),base(x1,z1),base(x0,z0)],teal,(2*m-1)*X)
 for z,d in [(zs[0],-Z),(depth,Z)]:
  x0=inset(z)
  emit([pt(x0,z),pt(L-x0,z),base(L-x0,z),base(x0,z)],teal,d)
 # Tapered joint shoe bridges the board ends. Flat underfoot, packed into the sill.
 profile=[(-.176,.0028),(-.144,.006),(-.002,.006),(.028,.0028),(.028,-.008),(-.176,-.008)]
 def lip(x,i):
  z,y=profile[i]
  return np.array([x,k*(x-L/2)+y,z])
 for i in range(6):
  j=(i+1)%6
  z,y=profile[i];z2,y2=profile[j]
  emit([lip(x,n) for x,n in [(.097,i),(L-.097,i),(L-.097,j),(.097,j)]],bronze if i in (0,2) else '98805d',Y*(z2-z)-Z*(y2-y))
 for x,dn in [(.097,-X),(L-.097,X)]:
  emit([lip(x,i) for i in range(6)],bronze,dn)
 # Steel knees return to the same bearing crossbeam and tapered pier.
 for x in [.115,L-.115]:
  breaks=[.08,.65,1.42,2.12,3.93]
  rail([pt(x,z)-Y*.28 for z in breaks],.17,.218,teal)
 for z in [.45,2.13,3.72]:
  beam(pt(.113,z)-Y*.292,pt(L-.113,z)-Y*.292,.177,.19,iron)
 column,axis,R=bearing(row,origin,M,k,L/2)
 assert .18<R<.57
 shaft(column-axis*.236,column+axis*.236,R+.049,iron,12)
 foot=column+Z*(R+.05)
 beam(foot-.32*X,foot+.32*X,.181,.345,teal)
 if not far:
  for sgn in [-1,1]:
   shaft(column+sgn*.175*axis,column+sgn*.208*axis,R+.077,bronze,12)
   shaft(foot+X*(.257*sgn),foot+X*(.257*sgn)+Z*.113,.046,bronze,6)
  shaft(foot-X*.362,foot+X*.362,.052,bronze)

 for x in [.15,L-.15]:
  joint=pt(x,3.72)-Y*.34
  beam(foot+X*(.127 if x>L/2 else -.127),joint,.189,.213,rust)
  beam(pt(x,.18)-Y*.311,pt(x,-.12)-Y*.188,.158,.192,teal)
  if not far:
   beam(joint-X*.096,joint+X*.096,.265,.225,teal)
   shaft(joint-X*.158,joint+X*.158,.066,bronze)
 # Handrail follows both eased shoulders and wraps the two clipped corners.
 path=[pt(0,z) for z in [0,1.04,2.12,3.1,3.99]]+[pt(inset(depth),depth),pt(L/2,depth),pt(L-inset(depth),depth)]+[pt(L,z) for z in [3.99,3.1,2.12,1.04,0]]
 for j,p in enumerate(path):
  if 0<j<len(path)-1:
   if far:beam(p-Y*.15,p+Y*1.081,.105,.105,teal,axis=X)
   else:
    shaft(p-Y*.158,p+Y*1.033,.059,teal)
    shaft(p+Y*.976,p+Y*1.078,.074,bronze,7)
    shaft(p-Y*.025,p+Y*.094,.083,iron)
    if j in (2,10):
     for h in range(int(row[3][-1])-1):
      shaft(p+Y*(.711+h*.056),p+Y*(.731+h*.056),.065,bronze,8)
 for height,width,thick,paint in [(1.005,.084,.081,pine),(.505,.043,.04,teal),(.072,.077,.096,iron)]:
  rail([p+Y*height for p in path],width,thick,paint)
 # Side bench faces across the platform, leaving a clear approach on either climb.
 facing=1 if (idx%3!=1) else -1
 def seat(x,y,z):
  x-=.054
  return np.array([x if facing>0 else L-x,y,z])
 for j in range(3):
  x=.295+.175*j
  beam(seat(x,.435,2.154),seat(x,.435,3.958),.163,.061,['b57140','bd8755','b6774c'][j],28+j)
 for j in range(2):
  y=.678+.171*j
  beam(seat(.212-.026*j,y,2.188),seat(.212-.026*j,y,3.924),.062,.147,'9c5e36',32+j)
 for z in [2.385,3.727]:
  beam(seat(.175,.371,z),seat(.698,.371,z),.088,.083,iron)
  beam(seat(.294,.003,z),seat(.294,.365,z),.086,.114,teal,axis=X)
  beam(seat(.614,.003,z),seat(.614,.365,z),.086,.114,teal,axis=X)
  beam(seat(.261,.13,z),seat(.121,.892,z),.079,.056,teal)
  beam(seat(.213,.038,z),seat(.685,.038,z),.145,.079,iron)
  if not far:
   for j in range(2):
    y=.678+.171*j
    shaft(seat(.19-.026*j,y,z),seat(.257-.026*j,y,z),.024,bronze)
   for x in [.295,.47,.645]:
    shaft(seat(x,.46,z),seat(x,.469,z),.017,bronze)
   beam(seat(.304,.086,z),seat(.61,.323,z),.057,.061,rust)
 # Bolt heads are recessed clear of the through path.
 if not far:
  for x in [.135,L-.135]:
   for z in [2.25,2.78,3.33,3.86]:
    shaft(pt(x,z)-Y*.03,pt(x,z)+Y*.003,.021,bronze,6)
 output=[np.asarray(ar,dt) for ar,dt in zip((V,N,U,C,T),('f4','f4','f4','u1','i4'))]
 assert np.isfinite(output[0]).all() and len(V)<24000
 return output,int(cut.sum()),origin,M,L,k,facing,column,R

def main():
 pilot=sys.argv[1]=='pilot'
 assert pilot or sys.argv[1]=='family'
 cases=[];plan=[]
 for i,sign in enumerate([-1,1,1,-1,-1,-1,-1,1,-1]):
  if pilot and i:break
  row=sites[2*i+int(sign==1)]
  assert int(row[2])==sign and row[7]==''
  for tier in ['near','far']:
   key=row[3]+' '+tier
   old=read(key)
   new,cut,origin,M,L,k,facing,column,R=add_bay(row,tier,i)
   (D/(key+'.next')).write_bytes(packed(new))
   plan.append([key,len(old[-1]),cut,len(new[-1]),digest(old),digest(new)])
  cases.append([row[3],*origin,*M[:,0],*M[:,2],L,k,facing,*(origin+M@column),R])
  print(row[3],round(L,3),round(k,3),len(new[-1]))
 for name,table in [('Plan',plan),('Cases',cases)]:
  with (D/(name+'.tsv')).open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(table)
if __name__=='__main__':main()
